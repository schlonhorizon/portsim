using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

/// <summary>Eine aufgestellte Containerbrücke: klappt den Ausleger samt Streben und Seilen und fährt die Katze.</summary>
public partial class Kran : Node3D
{
    public Kranmass Bau { get; private set; } = null!;
    public Exemplar Exemplar { get; private set; } = null!;
    private readonly List<MeshInstance3D> _hub = new(), _klapp = new(), _lauf = new();
    private float _winkel, _ziel, _hoch, _katze;
    private double _zeit;
    /// <summary>Höhe der Unterkante des Greifrahmens über dem Boden.</summary>
    public float Last { get; set; } = 9;
    /// <summary>Wo die Katze stehen soll, z im Raum der Brücke.</summary>
    public float KatzeZ { get; set; } = 4;
    public bool Oben => _ziel > 0.1f;
    public float Winkel => _winkel;
    public Node3D Ausleger => Exemplar.Teile["ausleger"];
    public Node3D Katze => Exemplar.Teile["katze"];
    public Node3D Greifrahmen => Exemplar.Teile["greifrahmen"];

    private static Mesh? _seil;

    public static Kran Stelle(Kranmass m, Node3D an, Vector3 ort, float drehung = 0, Color? farbe = null, Color? haus = null, bool seile = true)
    {
        var k = new Kran { Bau = m, Position = ort, RotationDegrees = new Vector3(0, drehung, 0) };
        an.AddChild(k);
        k.Exemplar = Exemplar.Stelle(Bruecke.Modell(m), k, Vector3.Zero, 0, farbe, haus);
        k.Exemplar.Teile["hubseile"].Visible = k.Exemplar.Teile["klappseile"].Visible = false; // die Ruhelage steht nur in der GLB-Datei
        k._hoch = m.Klappwinkel(k.Exemplar.Modell.Stueck(k.Exemplar.Modell.Teile.First(t => t.Name == "ausleger"), 0)!);
        if (_seil == null) { var w = Bruecke.Seil(); w.Rohr(Vector3.Zero, Vector3.Up, 1, 5, deckel: false); _seil = w.Netz(Stoffe.Lack); }
        if (seile)
        {
            MeshInstance3D Neu() { var s = new MeshInstance3D { Mesh = _seil, VisibilityRangeEnd = 600, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, GIMode = GeometryInstance3D.GIModeEnum.Disabled }; k.AddChild(s); return s; }
            foreach (var _ in Bruecke.Hubseile(m)) k._hub.Add(Neu());
            foreach (var _ in Bruecke.Klappseile(m)) k._klapp.Add(Neu());
            foreach (var _ in Bruecke.LaufseilX) k._lauf.Add(Neu());
        }
        k._katze = k.KatzeZ;
        k.Setze();
        return k;
    }

    public void Klappe(bool sofort = false)
    {
        _ziel = Oben ? 0 : _hoch;
        if (sofort) { _winkel = _ziel; _katze = Oben ? Mathf.Min(KatzeZ, 6) : KatzeZ; Setze(); }
    }

    public void StelleWinkel(float w) { _winkel = _ziel = w; Setze(); }
    public void Sofort() { _katze = KatzeZ; Setze(); }

    public override void _Process(double delta)
    {
        if (Exemplar == null) return;
        _zeit += delta;
        // Erst fährt die Katze vom Ausleger, dann wird geklappt
        float soll = Oben || _winkel > 0.01f ? Mathf.Min(KatzeZ, 6) : KatzeZ;
        _katze = Mathf.MoveToward(_katze, soll, (float)delta * 5);
        if (_winkel != _ziel && (!Oben || _katze < 6.5f)) _winkel = Mathf.MoveToward(_winkel, _ziel, (float)delta * 0.11f);
        Setze();
    }

    private void Setze()
    {
        var m = Bau;
        Ausleger.Basis = new Basis(Vector3.Right, -_winkel);
        foreach (var st in m.Streben)
        {
            var a = m.Bolzen; var p0 = m.Unten(st.Ort, 0); var p = m.Unten(st.Ort, _winkel);
            var k = _winkel < 0.002f ? a + (p0 - a).Normalized() * st.L1 : Kranmass.Knick(a, p, st.L1, st.L2, m.Gelenk);
            static float W(Vector3 v) => Mathf.Atan2(-v.Y, v.Z); // Drehung um x, die +z nach v bringt
            float ruhe = W(p0 - a), w1 = W(k - a) - ruhe, w2 = W(p - k) - ruhe;
            Exemplar.Teile[st.Name + "_oben"].Rotation = new Vector3(w1, 0, 0);
            Exemplar.Teile[st.Name + "_unten"].Rotation = new Vector3(w2 - w1, 0, 0);
        }
        float pendel = 0.035f * Mathf.Sin((float)_zeit * 0.9f), dreh = 0.006f * Mathf.Sin((float)_zeit * 0.47f);
        Katze.Position = new Vector3(0, m.Schiene, _katze);
        Greifrahmen.Position = new Vector3(pendel * 0.5f, Last - m.Schiene, pendel);
        Greifrahmen.Basis = new Basis(Vector3.Up, dreh);
        Exemplar.SchattenNach();
        if (_hub.Count == 0) return;
        int n = 0;
        foreach (var (o, u) in Bruecke.Hubseile(m)) Spanne(_hub[n++], Katze.Position + Greifrahmen.Position + Greifrahmen.Basis * u, Katze.Position + o, 0.017f);
        n = 0;
        foreach (float x in Bruecke.Klappseile(m)) Spanne(_klapp[n++], Bruecke.Seilscheibe(m) + new Vector3(x, 0, 0), Bruecke.Seilende(m, _winkel) + new Vector3(x, 0, 0), 0.021f);
        n = 0;
        foreach (float x in Bruecke.LaufseilX)
            Spanne(_lauf[n++], new Vector3(x, Bruecke.LaufseilY(m), Kranmass.GelenkZ - 0.8f), m.Gelenk + Ausleger.Basis * new Vector3(x, Bruecke.LaufseilY(m) - m.GelenkY, 0.8f), 0.02f);
    }

    private static void Spanne(Node3D seil, Vector3 a, Vector3 b, float r)
    {
        var d = b - a; float l = d.Length();
        seil.Transform = new Transform3D(new Basis(new Quaternion(Vector3.Up, d / l)) * Basis.FromScale(new Vector3(r, l, r)), a);
    }

    // ---------------------------------------------------------------- Selbstprüfung

    /// <summary>
    /// Klappt die Brücke in halben Grad von flach bis hoch und sucht Durchdringungen: Streben und Seile gegen Gestell und Ausleger, dazu den Ausleger gegen das Gestell am Gelenk.
    /// </summary>
    public static List<string> Klapppruefung(Kranmass m)
    {
        var modell = Bruecke.Modell(m);
        Werkstueck Teil(string n) => modell.Stueck(modell.Teile.First(t => t.Name == n), 0)!;
        List<(Vector3, Vector3, Vector3)> Netz(Werkstueck w) { var l = new List<(Vector3, Vector3, Vector3)>(); w.Verbinde((a, b, c) => l.Add((a, b, c))); return l; }
        var gestell = Netz(Teil("gestell")); var ausleger = Netz(Teil("ausleger"));
        float hoch = m.Klappwinkel(Teil("ausleger"));
        var funde = new List<string>();
        var oberhalb = gestell.Where(d => Mathf.Max(d.Item1.Y, Mathf.Max(d.Item2.Y, d.Item3.Y)) > m.TraegerU - 1).ToList();
        var amGelenk = gestell.Where(d => Mathf.Max(d.Item1.Z, Mathf.Max(d.Item2.Z, d.Item3.Z)) > Kranmass.GelenkZ - 4 && Mathf.Max(d.Item1.Y, Mathf.Max(d.Item2.Y, d.Item3.Y)) > m.TraegerU - 2).ToList();
        var fuss = ausleger.Where(d => Mathf.Min(d.Item1.Z, Mathf.Min(d.Item2.Z, d.Item3.Z)) < 6).ToList();
        void Suche(string was, float grad, IEnumerable<(Vector3, Vector3)> linien, List<(Vector3, Vector3, Vector3)> netz, string gegen)
        {
            foreach (var (a, b) in linien)
                foreach (var (p, q, r) in netz)
                    if (Trifft(a, b, p, q, r, out var wo)) { funde.Add($"{m.Id} bei {grad:0.0} Grad: {was} durch {gegen} bei {wo:0.00}"); return; }
        }
        float eng = 99;
        for (float g = 0; g <= Mathf.RadToDeg(hoch) + 0.01f; g += 0.5f)
        {
            float w = Mathf.DegToRad(g);
            var inAusleger = new Transform3D(new Basis(Vector3.Right, -w), m.Gelenk).AffineInverse();
            foreach (var st in m.Streben)
            {
                var a = m.Bolzen; var p = m.Unten(st.Ort, w);
                var k = g == 0 ? a + (p - a).Normalized() * st.L1 : Kranmass.Knick(a, p, st.L1, st.L2, m.Gelenk);
                foreach (var (v, n, teil) in new[] { (a, k, "oben"), (k, p, "unten") })
                {
                    var r = (n - v).Normalized(); var quer = new Vector3(0, -r.Z, r.Y);
                    var linien = new List<(Vector3, Vector3)>();
                    foreach (int s in new[] { -1, 1 }) foreach (float dx in new[] { -0.1f, 0.1f }) foreach (float dq in new[] { -0.23f, 0.23f })
                    {
                        var o = new Vector3(s * (m.TraegerX + st.Versatz) + dx, 0, 0) + quer * dq;
                        linien.Add((v + o + r * 0.75f, n + o - r * 0.75f)); // die Bolzen selbst dürfen sich berühren
                    }
                    Suche($"{st.Name}_{teil}", g, linien, oberhalb, "Gestell");
                    Suche($"{st.Name}_{teil}", g, linien.Select(l => (inAusleger * l.Item1, inAusleger * l.Item2)), ausleger, "Ausleger");
                }
                if (g > 2) eng = Mathf.Min(eng, (inAusleger * k).Y - m.Oben);
            }
            var seile = Bruecke.Klappseile(m).Select(x => { var o = new Vector3(x, 0, 0); Vector3 a = Bruecke.Seilscheibe(m) + o, b = Bruecke.Seilende(m, w) + o, r = (b - a).Normalized(); return (a + r * 0.8f, b - r * 0.9f); }).ToList();
            Suche("Klappseil", g, seile, oberhalb, "Gestell");
            Suche("Klappseil", g, seile.Select(l => (inAusleger * l.Item1, inAusleger * l.Item2)), ausleger, "Ausleger");
            if (g % 2 == 0 && g >= 4)
            {
                var heraus = inAusleger.AffineInverse();
                var kanten = fuss.Where(d => Mathf.Min(Mathf.Abs(d.Item1.Y), Mathf.Abs(d.Item1.Z)) > 0.5f).SelectMany(d => new[] { (d.Item1, d.Item2), (d.Item2, d.Item3) }).Select(l => (heraus * l.Item1, heraus * l.Item2));
                Suche("Auslegerfuß", g, kanten, amGelenk.Where(d => (d.Item1 - m.Gelenk with { X = d.Item1.X }).Length() > 0.8f).ToList(), "Gestell");
            }
        }
        GD.Print($"{m.Id}: Klappwinkel {Mathf.RadToDeg(hoch):0.0} Grad, Streben {string.Join(", ", m.Streben.Select(s => $"{s.Name} {s.L1:0.0}+{s.L2:0.0} m, Luft {s.Abstand:0.00} m"))}, Knick mindestens {eng:0.00} m über dem Ausleger, Durchdringungen: {funde.Count}");
        return funde;
    }

    private static bool Trifft(Vector3 a, Vector3 b, Vector3 p, Vector3 q, Vector3 r, out Vector3 wo)
    {
        wo = default;
        Vector3 d = b - a, e1 = q - p, e2 = r - p, h = d.Cross(e2);
        float det = e1.Dot(h);
        if (Mathf.Abs(det) < 1e-9f) return false;
        float f = 1 / det; var s = a - p; float u = f * s.Dot(h);
        if (u < 0 || u > 1) return false;
        var k = s.Cross(e1); float v = f * d.Dot(k);
        if (v < 0 || u + v > 1) return false;
        float t = f * e2.Dot(k);
        if (t < 0 || t > 1) return false;
        wo = a + d * t;
        return true;
    }
}
