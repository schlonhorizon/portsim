using System;
using System.Collections.Generic;
using Godot;
using Portsim.Labor.Bauen;

namespace Portsim.Labor.Bild;

/// <summary>
/// Gelände und Wasser. Das Gelände ist ein Netz mit einem Punkt alle 4 m. Wo eine Kaimauer oder ein Terminal den Boden formt,
/// werden die Dreiecke genau an deren Umriss abgeschnitten: Die Mauer steht dann auf einer geraden Kante, egal wie schräg sie läuft,
/// und dahinter liegt eine ebene Fläche bis zur Kante. Nach einem Umbau entstehen nur die Kacheln neu, in denen sich der Boden geändert hat.
/// </summary>
public partial class Grund : Node3D
{
    private const int Kachel = 100_000, Zelle = 4_000;
    private static readonly Color Natur = new(0, 0, 0), Boeschung = new(1, 0, 0), Planum = new(0, 1, 0);

    private Karte _karte = null!;
    private Boden _boden = null!;
    private ShaderMaterial _material = null!, _wasser = null!;
    private MeshInstance3D[] _kacheln = [];
    private MeshInstance3D _flaechen = null!;
    private int _spalten, _zeilen;
    private float _zeit;

    public bool Raster
    {
        get => (bool)_material.GetShaderParameter("raster");
        set => _material.SetShaderParameter("raster", value);
    }

    /// <summary>Höhe der Oberfläche im Bild: Land oder Wasserspiegel.</summary>
    public float Oberflaeche(float x, float z) => Mathf.Max(0, _boden.Hoehe(new P(Mathf.RoundToInt(x * 1000), Mathf.RoundToInt(-z * 1000))) / 1000f);

    public float Hoehe(P p) => _boden.Hoehe(p) / 1000f;

    public void Baue(Karte karte, Boden boden)
    {
        _karte = karte;
        _boden = boden;
        _material = new ShaderMaterial { Shader = GD.Load<Shader>("res://shader/boden.gdshader") };
        _material.SetShaderParameter("raster", false);
        _material.SetShaderParameter("karte", new Vector2(karte.Breite / 1000f, karte.Hoehe / 1000f));
        _spalten = karte.Breite / Kachel;
        _zeilen = karte.Hoehe / Kachel;
        _kacheln = new MeshInstance3D[_spalten * _zeilen];
        for (int i = 0; i < _kacheln.Length; i++)
        {
            AddChild(_kacheln[i] = new MeshInstance3D());
            _kacheln[i].Mesh = Kachelnetz(i % _spalten, i / _spalten);
        }
        AddChild(_flaechen = new MeshInstance3D());
        // Das Umland in drei Ringen, nach außen gröber
        AddChild(new MeshInstance3D { Mesh = Ring(-800_000, -800_000, 3_200_000, 2_800_000, 40_000, new Rahmen(0, 0, karte.Breite, karte.Hoehe)) });
        AddChild(new MeshInstance3D { Mesh = Ring(-12_000_000, -12_000_000, 25_600_000, 25_200_000, 400_000, new Rahmen(-800_000, -800_000, 2_400_000, 2_000_000)) });
        AddChild(new MeshInstance3D { Mesh = Ring(-38_000_000, -38_000_000, 78_000_000, 78_000_000, 2_000_000, new Rahmen(-12_000_000, -12_000_000, 13_600_000, 13_200_000)) });

        _wasser = new ShaderMaterial { Shader = GD.Load<Shader>("res://shader/wasser.gdshader") };
        _wasser.SetShaderParameter("wellen_a", Wellen(11, 0.018f));
        _wasser.SetShaderParameter("wellen_b", Wellen(29, 0.011f));
        AddChild(new MeshInstance3D
        {
            Mesh = new PlaneMesh { Size = new Vector2(150_000, 150_000), Material = _wasser },
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        });
        BaueFlaechen();
    }

    private Rahmen _schau = Rahmen.Leer;

    /// <summary>Nach einem Umbau: Der Boden ist ein anderer, aber nur in diesem Bereich.</summary>
    public void Aendere(Boden boden, Rahmen bereich)
    {
        _boden = boden;
        bereich = bereich.IstLeer ? _schau : _schau.IstLeer ? bereich : bereich.Mit(_schau);
        _schau = Rahmen.Leer;
        if (bereich.IstLeer) return;
        Kacheln(bereich);
    }

    /// <summary>
    /// Zeigt den Boden, wie er nach einem Bau wäre, ohne dass sich etwas ändert. Mit null ist wieder der echte Boden zu sehen.
    /// Abfragen der Höhe liefern weiter den echten Boden, damit der Zeiger nicht springt.
    /// </summary>
    public void Vorschau(Boden? boden, Rahmen bereich)
    {
        if (boden == null && _schau.IstLeer) return;
        var echt = _boden;
        var alles = boden == null ? _schau : _schau.IstLeer ? bereich : bereich.Mit(_schau);
        _boden = boden ?? echt;
        Kacheln(alles);
        _boden = echt;
        _schau = boden == null ? Rahmen.Leer : bereich;
    }

    private void Kacheln(Rahmen bereich)
    {
        for (int i = 0; i < _kacheln.Length; i++)
        {
            int kx = i % _spalten, ky = i / _spalten;
            if (new Rahmen(kx * Kachel, ky * Kachel, (kx + 1) * Kachel, (ky + 1) * Kachel).Trifft(bereich)) _kacheln[i].Mesh = Kachelnetz(kx, ky);
        }
        BaueFlaechen();
    }

    /// <summary>Wellen anhalten. Für Bilder, die Punkt für Punkt verglichen werden.</summary>
    public bool Still { get; set; }

    public override void _Process(double delta)
    {
        if (!Still) _zeit += (float)delta;
        _wasser?.SetShaderParameter("zeit", _zeit);
    }

    private static NoiseTexture2D Wellen(int startwert, float dichte) => new()
    {
        Width = 512, Height = 512, Seamless = true, AsNormalMap = true, BumpStrength = 5, GenerateMipmaps = true,
        Noise = new FastNoiseLite { Seed = startwert, Frequency = dichte, FractalOctaves = 4 },
    };

    // ------------------------------------------------------------------ Die ebenen Flächen der Bauwerke

    private void BaueFlaechen()
    {
        var netz = new Netz();
        foreach (var f in _boden.Fuellungen)
            foreach (var teil in f.Teile) netz.Vieleck(Ecken(teil, Lage.Kai), Planum, Vector3.Up);
        foreach (var b in _boden.Becken)
            foreach (var teil in b.Teile) netz.Vieleck(Ecken(teil, -Mass.Sohle / 1000f), Natur, Vector3.Up);
        _flaechen.Mesh = netz.Baue(_material);
    }

    private static Vector3[] Ecken(P[] teil, float hoehe)
    {
        var ecken = new Vector3[teil.Length];
        for (int i = 0; i < teil.Length; i++) ecken[i] = Lage.V(teil[i], hoehe);
        return ecken;
    }

    // ------------------------------------------------------------------ Eine Kachel

    private readonly record struct D2(double X, double Y);

    private ArrayMesh? Kachelnetz(int kx, int ky)
    {
        int n = Kachel / Zelle, breit = n + 3;
        int x0 = kx * Kachel, y0 = ky * Kachel;
        // Höhen mit einem Punkt Rand, für die Neigung an der Kachelkante
        var hoch = new float[breit * breit];
        var kunst = new float[breit * breit];
        for (int j = 0; j < breit; j++)
            for (int i = 0; i < breit; i++)
            {
                int h = _boden.Aussen(new P(x0 + (i - 1) * Zelle, y0 + (j - 1) * Zelle), out int natur);
                hoch[j * breit + i] = h / 1000f;
                // Je höher aufgeschüttet oder tiefer abgegraben, desto mehr Stein. So gibt es am Rand keine Stufen im Bild
                kunst[j * breit + i] = Mathf.Clamp(Mathf.Abs(h - natur) / 700f, 0, 1);
            }
        var schnitte = new List<P[]>();
        var rahmen = new Rahmen(x0, y0, x0 + Kachel, y0 + Kachel);
        foreach (var f in _boden.Fuellungen) if (f.Rahmen.Trifft(rahmen)) schnitte.AddRange(f.Teile);
        foreach (var b in _boden.Becken) if (b.Rahmen.Trifft(rahmen)) schnitte.AddRange(b.Teile);
        var schnittRahmen = schnitte.ConvertAll(Rahmen.Um);

        var netz = new Netz();
        Vector3 Punkt(int i, int j) => new((x0 + i * Zelle) / 1000f, hoch[(j + 1) * breit + i + 1], -(y0 + j * Zelle) / 1000f);
        Vector3 Normale(int i, int j)
        {
            int m = (j + 1) * breit + i + 1;
            return new Vector3(hoch[m - 1] - hoch[m + 1], 2 * Zelle / 1000f, hoch[m + breit] - hoch[m - breit]).Normalized();
        }
        Color Farbe(int i, int j) => Natur.Lerp(Boeschung, kunst[(j + 1) * breit + i + 1]);

        var stuecke = new List<List<D2>>();
        var naechste = new List<List<D2>>();
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                var zelle = new Rahmen(x0 + i * Zelle, y0 + j * Zelle, x0 + (i + 1) * Zelle, y0 + (j + 1) * Zelle);
                bool geschnitten = false;
                foreach (var r in schnittRahmen) geschnitten |= r.Trifft(zelle);
                if (!geschnitten)
                {
                    netz.Dreieck(Punkt(i, j), Punkt(i + 1, j), Punkt(i + 1, j + 1), Normale(i, j), Normale(i + 1, j), Normale(i + 1, j + 1), Farbe(i, j), Farbe(i + 1, j), Farbe(i + 1, j + 1));
                    netz.Dreieck(Punkt(i, j), Punkt(i + 1, j + 1), Punkt(i, j + 1), Normale(i, j), Normale(i + 1, j + 1), Normale(i, j + 1), Farbe(i, j), Farbe(i + 1, j + 1), Farbe(i, j + 1));
                    continue;
                }
                // Hier formt ein Bauwerk den Boden: alles wegschneiden, was in seinen Flächen liegt
                stuecke.Clear();
                stuecke.Add([new(zelle.X0, zelle.Y0), new(zelle.X1, zelle.Y0), new(zelle.X1, zelle.Y1)]);
                stuecke.Add([new(zelle.X0, zelle.Y0), new(zelle.X1, zelle.Y1), new(zelle.X0, zelle.Y1)]);
                for (int s = 0; s < schnitte.Count && stuecke.Count > 0; s++)
                {
                    if (!schnittRahmen[s].Trifft(zelle)) continue;
                    naechste.Clear();
                    foreach (var stueck in stuecke) Ohne(stueck, schnitte[s], naechste);
                    (stuecke, naechste) = (naechste, stuecke);
                }
                foreach (var stueck in stuecke)
                {
                    if (stueck.Count < 3) continue;
                    var ecken = new Vector3[stueck.Count];
                    var normalen = new Vector3[stueck.Count];
                    var farben = new Color[stueck.Count];
                    for (int k = 0; k < stueck.Count; k++) (ecken[k], normalen[k], farben[k]) = Genau(stueck[k]);
                    for (int k = 1; k + 1 < stueck.Count; k++)
                        netz.Dreieck(ecken[0], ecken[k], ecken[k + 1], normalen[0], normalen[k], normalen[k + 1], farben[0], farben[k], farben[k + 1]);
                }
            }
        return netz.Baue(_material);
    }

    /// <summary>Ein Punkt an beliebiger Stelle, mit Höhe und Neigung direkt aus dem Boden gerechnet.</summary>
    private (Vector3, Vector3, Color) Genau(D2 p)
    {
        var mm = new P((int)Math.Round(p.X), (int)Math.Round(p.Y));
        int h = _boden.Aussen(mm, out int natur);
        const int d = 1_000;
        var n = new Vector3(_boden.Aussen(mm + new P(-d, 0)) - _boden.Aussen(mm + new P(d, 0)), 2 * d, _boden.Aussen(mm + new P(0, d)) - _boden.Aussen(mm + new P(0, -d))).Normalized();
        return (Lage.V(p.X, p.Y, h / 1000f), n, Natur.Lerp(Boeschung, Mathf.Clamp(Mathf.Abs(h - natur) / 700f, 0, 1)));
    }

    /// <summary>Was von einem konvexen Stück außerhalb der konvexen Fläche (gegen den Uhrzeigersinn) liegt, in konvexen Teilen.</summary>
    private static void Ohne(List<D2> stueck, P[] flaeche, List<List<D2>> ergebnis)
    {
        var innen = stueck;
        for (int e = 0; e < flaeche.Length && innen.Count >= 3; e++)
        {
            P a = flaeche[e], b = flaeche[(e + 1) % flaeche.Length];
            double kx = b.X - a.X, ky = b.Y - a.Y;
            var links = new List<D2>();
            var rechts = new List<D2>();
            for (int i = 0; i < innen.Count; i++)
            {
                D2 p = innen[i], q = innen[(i + 1) % innen.Count];
                double sp = kx * (p.Y - a.Y) - ky * (p.X - a.X), sq = kx * (q.Y - a.Y) - ky * (q.X - a.X);
                if (sp >= 0) links.Add(p);
                if (sp <= 0) rechts.Add(p);
                if ((sp > 0 && sq < 0) || (sp < 0 && sq > 0))
                {
                    double t = sp / (sp - sq);
                    var s = new D2(p.X + (q.X - p.X) * t, p.Y + (q.Y - p.Y) * t);
                    links.Add(s);
                    rechts.Add(s);
                }
            }
            if (Gross(rechts)) ergebnis.Add(rechts);
            innen = links;
        }
        // Was am Ende übrig ist, liegt in der Fläche und fällt weg
    }

    private static bool Gross(List<D2> v)
    {
        if (v.Count < 3) return false;
        double f = 0;
        for (int i = 0, k = v.Count - 1; i < v.Count; k = i++) f += v[k].X * v[i].Y - v[k].Y * v[i].X;
        return Math.Abs(f) > 200; // mm², darunter ist es ein Splitter
    }

    // ------------------------------------------------------------------ Umland

    private ArrayMesh? Ring(int x0, int y0, int breite, int hoehe, int schritt, Rahmen loch)
    {
        int nx = breite / schritt, ny = hoehe / schritt;
        float H(int i, int j) => _karte.Natur(new P(x0 + i * schritt, y0 + j * schritt)) / 1000f;
        var hoch = new float[(nx + 1) * (ny + 1)];
        for (int j = 0; j <= ny; j++) for (int i = 0; i <= nx; i++) hoch[j * (nx + 1) + i] = H(i, j);
        Vector3 Punkt(int i, int j) => new((x0 + i * schritt) / 1000f, hoch[j * (nx + 1) + i], -(y0 + j * schritt) / 1000f);
        bool Loch(int i, int j) => i >= 0 && j >= 0 && i < nx && j < ny && x0 + i * schritt >= loch.X0 && y0 + j * schritt >= loch.Y0 && x0 + (i + 1) * schritt <= loch.X1 && y0 + (j + 1) * schritt <= loch.Y1;
        var netz = new Netz();
        for (int j = 0; j < ny; j++)
            for (int i = 0; i < nx; i++)
            {
                if (Loch(i, j)) continue;
                Vector3 a = Punkt(i, j), b = Punkt(i + 1, j), c = Punkt(i + 1, j + 1), d = Punkt(i, j + 1);
                netz.Dreieck(a, b, c, Vector3.Up, Vector3.Up, Vector3.Up, Natur, Natur, Natur);
                netz.Dreieck(a, c, d, Vector3.Up, Vector3.Up, Vector3.Up, Natur, Natur, Natur);
                // Eine Schürze nach unten an jedem Rand, damit zwischen den Ringen keine Ritzen bleiben
                if (i == 0 || Loch(i - 1, j)) Schuerze(netz, d, a);
                if (i == nx - 1 || Loch(i + 1, j)) Schuerze(netz, b, c);
                if (j == 0 || Loch(i, j - 1)) Schuerze(netz, a, b);
                if (j == ny - 1 || Loch(i, j + 1)) Schuerze(netz, c, d);
            }
        return netz.Baue(_material);
    }

    private static void Schuerze(Netz netz, Vector3 p, Vector3 q)
    {
        Vector3 u = Vector3.Down * 3;
        netz.Dreieck(p, q, q + u, Vector3.Up, Vector3.Up, Vector3.Up, Natur, Natur, Natur);
        netz.Dreieck(p, q + u, p + u, Vector3.Up, Vector3.Up, Vector3.Up, Natur, Natur, Natur);
        netz.Dreieck(q, p, p + u, Vector3.Up, Vector3.Up, Vector3.Up, Natur, Natur, Natur);
        netz.Dreieck(q, p + u, q + u, Vector3.Up, Vector3.Up, Vector3.Up, Natur, Natur, Natur);
    }
}
