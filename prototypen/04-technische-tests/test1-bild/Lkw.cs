using System;
using System.Collections.Generic;
using Godot;

/// <summary>Lkw auf festen Rundkursen. Zwei Pakete: nah genau mit Schatten, fern einfach ohne Schatten.</summary>
public sealed class Lkw
{
    const float Tempo = 30 / 3.6f, Nah = 260, Schritt = 2;

    sealed class Kurs { public Vector2[] Ort; public Vector2[] Richtung; public float Laenge; }

    readonly List<Kurs> _kurse = new();
    readonly int[] _kursVon;
    readonly float[] _start;
    readonly Color[] _farbe;
    readonly float[] _nah, _fern;
    readonly MultiMesh _paketNah, _paketFern;
    public int Anzahl => _start.Length;

    public Lkw(Node3D eltern, int anzahl, List<Rect2> rechtecke, Random zufall)
    {
        float summe = 0;
        foreach (var r in rechtecke) { var k = Runde(r); _kurse.Add(k); summe += k.Laenge; }
        _kursVon = new int[anzahl]; _start = new float[anzahl]; _farbe = new Color[anzahl];
        float abstand = summe / anzahl, s = 0;
        int kurs = 0;
        for (int i = 0; i < anzahl; i++)
        {
            while (s >= _kurse[kurs].Laenge && kurs < _kurse.Count - 1) s -= _kurse[kurs++].Laenge;
            _kursVon[i] = kurs;
            _start[i] = s;
            _farbe[i] = Stapel.Zufallsfarbe(zufall);
            s += abstand;
        }
        _nah = new float[anzahl * 16]; _fern = new float[anzahl * 16];
        _paketNah = Paket(eltern, Bauen(0), anzahl, true);
        _paketFern = Paket(eltern, Bauen(1), anzahl, false);
    }

    static MultiMesh Paket(Node3D eltern, Mesh netz, int anzahl, bool schatten)
    {
        var m = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseColors = true, Mesh = netz,
            InstanceCount = anzahl, VisibleInstanceCount = 0,
            CustomAabb = new Aabb(new(-2100, 0, -2100), new(4200, 6, 2200)),
        };
        eltern.AddChild(new MultiMeshInstance3D
        {
            Multimesh = m,
            CastShadow = schatten ? GeometryInstance3D.ShadowCastingSetting.On : GeometryInstance3D.ShadowCastingSetting.Off,
        });
        return m;
    }

    /// <summary>Rechteck im Uhrzeigersinn mit runden Ecken. Rechts ist innen, also Rechtsverkehr.</summary>
    static Kurs Runde(Rect2 r)
    {
        const float rand = 4, bogen = 9;
        float x0 = r.Position.X + rand, x1 = r.End.X - rand, z0 = r.Position.Y + rand, z1 = r.End.Y - rand;
        var p = new List<Vector2>();
        void Bogen(float mx, float mz, float von)
        {
            for (int k = 0; k <= 8; k++)
            {
                float w = von + Mathf.Pi / 2 * k / 8;
                p.Add(new(mx + bogen * Mathf.Cos(w), mz + bogen * Mathf.Sin(w)));
            }
        }
        Bogen(x1 - bogen, z0 + bogen, -Mathf.Pi / 2);
        Bogen(x1 - bogen, z1 - bogen, 0);
        Bogen(x0 + bogen, z1 - bogen, Mathf.Pi / 2);
        Bogen(x0 + bogen, z0 + bogen, Mathf.Pi);
        p.Add(p[0]);
        var ort = new List<Vector2>();
        float rest = 0, gesamt = 0;
        for (int i = 0; i + 1 < p.Count; i++)
        {
            float l = p[i].DistanceTo(p[i + 1]);
            for (; rest < l; rest += Schritt) ort.Add(p[i].Lerp(p[i + 1], rest / l));
            rest -= l;
            gesamt += l;
        }
        var ri = new Vector2[ort.Count];
        for (int i = 0; i < ri.Length; i++)
            ri[i] = (ort[(i + 2) % ri.Length] - ort[(i - 2 + ri.Length) % ri.Length]).Normalized();
        return new Kurs { Ort = ort.ToArray(), Richtung = ri, Laenge = ort.Count * Schritt };
    }

    public void Bewegen(double zeit, Vector3 kamera)
    {
        int n = 0, f = 0;
        float weg = (float)(zeit * Tempo);
        for (int i = 0; i < _start.Length; i++)
        {
            Kurs k = _kurse[_kursVon[i]];
            float s = ((_start[i] + weg) % k.Laenge) / Schritt;
            int a = Math.Min((int)s, k.Ort.Length - 1), b = (a + 1) % k.Ort.Length;
            float t = s - a;
            Vector2 o = k.Ort[a].Lerp(k.Ort[b], t), r = k.Richtung[a].Lerp(k.Richtung[b], t).Normalized();
            float dx = o.X - kamera.X, dz = o.Y - kamera.Z;
            bool nah = dx * dx + dz * dz + kamera.Y * kamera.Y < Nah * Nah;
            Color c = _farbe[i];
            if (nah) Schreibe(_nah, n++ * 16, o, r, c); else Schreibe(_fern, f++ * 16, o, r, c);
        }
        RenderingServer.MultimeshSetBuffer(_paketNah.GetRid(), _nah);
        RenderingServer.MultimeshSetBuffer(_paketFern.GetRid(), _fern);
        _paketNah.VisibleInstanceCount = n;
        _paketFern.VisibleInstanceCount = f;
    }

    static void Schreibe(float[] p, int i, Vector2 o, Vector2 r, Color c)
    {
        // Fahrtrichtung = +x des Modells
        p[i] = r.X; p[i + 1] = 0; p[i + 2] = -r.Y; p[i + 3] = o.X;
        p[i + 4] = 0; p[i + 5] = 1; p[i + 6] = 0; p[i + 7] = 0;
        p[i + 8] = r.Y; p[i + 9] = 0; p[i + 10] = r.X; p[i + 11] = o.Y;
        p[i + 12] = c.R; p[i + 13] = c.G; p[i + 14] = c.B; p[i + 15] = 1;
    }

    static ArrayMesh Bauen(int stufe)
    {
        var n = new Netz();
        Color kabine = new("e8e6df"), dunkel = new("22262a"), glas = new("10181f"), reifen = new("141414");
        if (stufe == 1)
        {
            n.Quader(new(-1.6f, 2.75f, 0), new(Stapel.L, Stapel.H, Stapel.B), Colors.White);
            n.Quader(new(6.6f, 2, 0), new(2.3f, 2.8f, 2.4f), kabine);
            n.Quader(new(-0.3f, 0.9f, 0), new(15.5f, 0.9f, 2.2f), dunkel);
        }
        else
        {
            Stapel.Container(n, new(-1.6f, 1.45f, 0), Colors.White);
            n.Quader(new(6.7f, 2.0f, 0), new(2.2f, 2.5f, 2.45f), kabine);
            n.Quader(new(6.6f, 3.4f, 0), new(1.9f, 0.3f, 2.2f), kabine);
            n.Quader(new(7.82f, 2.5f, 0), new(0.05f, 0.95f, 2.2f), glas);
            foreach (int s in new[] { -1, 1 })
            {
                n.Quader(new(7, 2.45f, s * 1.235f), new(1, 0.8f, 0.04f), glas);
                n.Quader(new(7.7f, 2.5f, s * 1.45f), new(0.15f, 0.7f, 0.3f), dunkel);
                n.Quader(new(-1.6f, 1.25f, s * 0.5f), new(12.6f, 0.35f, 0.15f), dunkel);
                n.Quader(new(3.4f, 0.8f, s * 0.95f), new(1.6f, 0.6f, 0.5f), new("9a9fa3"));
                foreach (float x in new[] { 6.6f, 2.0f, -3.9f, -5.2f, -6.5f })
                {
                    n.Zylinder(new(x, 0.5f, s * 0.75f), new(x, 0.5f, s * 1.22f), 0.5f, 14, reifen);
                    n.Zylinder(new(x, 0.5f, s * 1.2f), new(x, 0.5f, s * 1.24f), 0.27f, 8, new("a8a8a8"));
                }
            }
            n.Quader(new(4.8f, 0.85f, 0), new(6.4f, 0.3f, 0.9f), dunkel);
            n.Quader(new(7.85f, 0.7f, 0), new(0.15f, 0.5f, 2.4f), dunkel);
        }
        Statistik.DreieckeLkw[stufe] = n.Dreiecke;
        return n.Fertig(Stoffe.Lack);
    }
}
