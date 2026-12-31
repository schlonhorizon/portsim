using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

/// <summary>Dreiecke eines Bauteils in einem Suchbaum. Beantwortet nur eine Frage: Steht zwischen zwei Punkten etwas im Weg?</summary>
public sealed class Strahlnetz
{
    private struct Knoten { public Vector3 Von, Bis; public int Links, Zahl; } // Zahl > 0: Blatt ab „Links“, sonst zwei Kinder ab „Links“
    private readonly Knoten[] _knoten;
    private readonly Vector3[] _a, _u, _v;
    public Aabb Kasten { get; }
    public int Dreiecke => _a.Length;

    public Strahlnetz(IReadOnlyList<Vector3> ecken)
    {
        int n = ecken.Count / 3;
        var mitte = new Vector3[n]; var von = new Vector3[n]; var bis = new Vector3[n]; var folge = new int[n];
        for (int i = 0; i < n; i++)
        {
            Vector3 a = ecken[i * 3], b = ecken[i * 3 + 1], c = ecken[i * 3 + 2];
            von[i] = a.Min(b).Min(c); bis[i] = a.Max(b).Max(c); mitte[i] = (von[i] + bis[i]) / 2; folge[i] = i;
        }
        _knoten = Baum(folge, von, bis, mitte, 4);
        _a = new Vector3[n]; _u = new Vector3[n]; _v = new Vector3[n];
        for (int i = 0; i < n; i++) { int k = folge[i] * 3; _a[i] = ecken[k]; _u[i] = ecken[k + 1] - ecken[k]; _v[i] = ecken[k + 2] - ecken[k]; }
        Kasten = new Aabb(_knoten[0].Von, _knoten[0].Bis - _knoten[0].Von);
    }

    private static Knoten[] Baum(int[] folge, Vector3[] von, Vector3[] bis, Vector3[] mitte, int blatt)
    {
        var k = new List<Knoten> { default };
        var offen = new Stack<(int Knoten, int Ab, int Zahl)>(); offen.Push((0, 0, folge.Length));
        while (offen.Count > 0)
        {
            var (i, ab, zahl) = offen.Pop();
            var a = Vector3.One * float.MaxValue; var b = -a; var ma = a; var mb = b;
            for (int j = ab; j < ab + zahl; j++) { int f = folge[j]; a = a.Min(von[f]); b = b.Max(bis[f]); ma = ma.Min(mitte[f]); mb = mb.Max(mitte[f]); }
            if (zahl <= blatt) { k[i] = new Knoten { Von = a, Bis = b, Links = ab, Zahl = zahl }; continue; }
            var weit = mb - ma; int achse = weit.X > weit.Y && weit.X > weit.Z ? 0 : weit.Y > weit.Z ? 1 : 2;
            Array.Sort(folge, ab, zahl, Comparer<int>.Create((x, y) => mitte[x][achse].CompareTo(mitte[y][achse])));
            int links = k.Count; k.Add(default); k.Add(default);
            k[i] = new Knoten { Von = a, Bis = b, Links = links, Zahl = 0 };
            offen.Push((links, ab, zahl / 2)); offen.Push((links + 1, ab + zahl / 2, zahl - zahl / 2));
        }
        return k.ToArray();
    }

    private static bool Kreuzt(in Knoten k, Vector3 o, Vector3 inv, float t0, float t1)
    {
        float ax = (k.Von.X - o.X) * inv.X, bx = (k.Bis.X - o.X) * inv.X, ay = (k.Von.Y - o.Y) * inv.Y, by = (k.Bis.Y - o.Y) * inv.Y, az = (k.Von.Z - o.Z) * inv.Z, bz = (k.Bis.Z - o.Z) * inv.Z;
        float rein = MathF.Max(MathF.Max(MathF.Min(ax, bx), MathF.Min(ay, by)), MathF.Max(MathF.Min(az, bz), t0));
        float raus = MathF.Min(MathF.Min(MathF.Max(ax, bx), MathF.Max(ay, by)), MathF.Min(MathF.Max(az, bz), t1));
        return rein <= raus;
    }

    private static Vector3 Kehrwert(Vector3 d) => new(1 / (MathF.Abs(d.X) < 1e-9f ? 1e-9f : d.X), 1 / (MathF.Abs(d.Y) < 1e-9f ? 1e-9f : d.Y), 1 / (MathF.Abs(d.Z) < 1e-9f ? 1e-9f : d.Z));

    /// <summary>Trifft der Strahl o + d·t mit t zwischen t0 und t1 irgendein Dreieck?</summary>
    public bool Trifft(Vector3 o, Vector3 d, float t0, float t1)
    {
        var inv = Kehrwert(d);
        Span<int> stapel = stackalloc int[64]; int n = 0; stapel[n++] = 0;
        while (n > 0)
        {
            ref readonly var k = ref _knoten[stapel[--n]];
            if (!Kreuzt(k, o, inv, t0, t1)) continue;
            if (k.Zahl == 0) { stapel[n++] = k.Links; stapel[n++] = k.Links + 1; continue; }
            for (int i = k.Links; i < k.Links + k.Zahl; i++)
            {
                var h = d.Cross(_v[i]); float det = _u[i].Dot(h);
                if (MathF.Abs(det) < 1e-12f) continue;
                float f = 1 / det; var s = o - _a[i]; float u = f * s.Dot(h);
                if (u < 0 || u > 1) continue;
                var q = s.Cross(_u[i]); float v = f * d.Dot(q);
                if (v < 0 || u + v > 1) continue;
                float t = f * _v[i].Dot(q);
                if (t > t0 && t < t1) return true;
            }
        }
        return false;
    }

    /// <summary>Viele Netze an ihren Plätzen, mit einem Suchbaum darüber. Ändert sich ein Platz, wird nur dieser obere Baum neu gebaut.</summary>
    public sealed class Welt
    {
        private readonly Knoten[] _knoten;
        private readonly (Strahlnetz Netz, Transform3D Hinein)[] _platz;

        public Welt(IReadOnlyList<(Strahlnetz Netz, Transform3D Ort)> plaetze)
        {
            int n = plaetze.Count;
            var von = new Vector3[n]; var bis = new Vector3[n]; var mitte = new Vector3[n]; var folge = new int[n];
            for (int i = 0; i < n; i++) { var k = plaetze[i].Ort * plaetze[i].Netz.Kasten; von[i] = k.Position; bis[i] = k.End; mitte[i] = k.GetCenter(); folge[i] = i; }
            _knoten = Baum(folge, von, bis, mitte, 1);
            _platz = folge.Select(i => (plaetze[i].Netz, plaetze[i].Ort.AffineInverse())).ToArray();
        }

        public bool Trifft(Vector3 von, Vector3 nach, float t0, float t1)
        {
            var d = nach - von; var inv = Kehrwert(d);
            Span<int> stapel = stackalloc int[64]; int n = 0; stapel[n++] = 0;
            while (n > 0)
            {
                ref readonly var k = ref _knoten[stapel[--n]];
                if (!Kreuzt(k, von, inv, t0, t1)) continue;
                if (k.Zahl == 0) { stapel[n++] = k.Links; stapel[n++] = k.Links + 1; continue; }
                ref readonly var p = ref _platz[k.Links];
                if (p.Netz.Trifft(p.Hinein * von, p.Hinein.Basis * d, t0, t1)) return true;
            }
            return false;
        }
    }
}
