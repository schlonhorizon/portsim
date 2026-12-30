using Godot;

namespace Portsim.Modelle;

/// <summary>Alle Farben an einem Ort, als sRGB. Marken und Betreiber sind erfunden.</summary>
public static class Farben
{
    public static readonly Color Beton = new(0.66f, 0.65f, 0.62f);
    public static readonly Color BetonDunkel = new(0.52f, 0.51f, 0.48f);
    public static readonly Color Stahl = new(0.62f, 0.64f, 0.66f);
    public static readonly Color StahlDunkel = new(0.27f, 0.28f, 0.29f);
    public static readonly Color Gummi = new(0.13f, 0.13f, 0.135f);
    public static readonly Color Spundwand = new(0.36f, 0.31f, 0.27f);
    public static readonly Color Gelb = new(0.93f, 0.68f, 0.10f);
    public static readonly Color Weiss = new(0.88f, 0.89f, 0.88f);
    public static readonly Color Schwarz = new(0.085f, 0.09f, 0.095f);
    public static readonly Color KranRot = new(0.575f, 0.150f, 0.115f);
    public static readonly Color KranGrau = new(0.80f, 0.81f, 0.80f);
    public static readonly Color Rahmen = new(0.15f, 0.16f, 0.17f);
    public static readonly Color LichtWarm = new(1.0f, 0.915f, 0.79f);
    public static readonly Color LichtKalt = new(0.93f, 0.97f, 1.0f);
    public static readonly Color LichtRot = new(1.0f, 0.10f, 0.05f);
    public static readonly Color LichtGelb = new(1.0f, 0.55f, 0.06f);
}

/// <summary>Die wenigen Materialien, aus denen alles besteht.</summary>
public static class Stoffe
{
    public static ShaderMaterial Lack = null!, Kran = null!, Fahrzeug = null!, Kai = null!, Glas = null!, Gitter = null!, Boden = null!, Wasser = null!;
    private static Texture2D _muster = null!;
    private static Gestaltungen.Bilder _bilder = null!;

    private static ShaderMaterial Neu(string name, params (string, Variant)[] werte)
    {
        var m = new ShaderMaterial { Shader = GD.Load<Shader>($"res://shader/{name}.gdshader") };
        foreach (var (k, w) in werte) m.SetShaderParameter(k, w);
        return m;
    }

    /// <summary>Material für Container einer Größe.</summary>
    public static ShaderMaterial Container(Containerlager.Typ typ, bool glatt)
    {
        float laenge = Containerlager.Laenge(typ), hoehe = Containerlager.Hoehe(typ);
        bool lang = laenge > 7;
        var m = Neu("container", ("muster", _muster), ("staubhoehe", 0.35f), ("seiten", lang ? _bilder.Lang : _bilder.Kurz), ("tueren", _bilder.Tueren), ("zeichen", _bilder.Zeichen), ("tuerschild", _bilder.Tafeln[(int)typ]), ("halb", new Vector3(laenge / 2, hoehe, Containermodell.B / 2)), ("glatt", glatt));
        m.SetShaderParameter("schriftfarbe", System.Array.ConvertAll(Gestaltungen.Alle, r => r.Schrift));
        m.SetShaderParameter("zweitfarbe", System.Array.ConvertAll(Gestaltungen.Alle, r => r.Zweit));
        string art = typ switch { Containerlager.Typ.Hoch40 => "45G1", Containerlager.Typ.Normal40 => "42G1", Containerlager.Typ.Normal20 => "22G1", _ => "45R1" };
        m.SetShaderParameter("art", System.Array.ConvertAll(art.ToCharArray(), c => c <= '9' ? c - '0' : c - 'A' + 10));
        var k = new System.Collections.Generic.List<int>();
        foreach (var r in Gestaltungen.Alle) foreach (char c in r.Kuerzel) k.Add(c - 'A' + 10);
        m.SetShaderParameter("kuerzel", k.ToArray());
        return m;
    }

    public static void Lade(Texture2D muster, Texture2D zeichnung, Gestaltungen.Bilder bilder)
    {
        _muster = muster;
        _bilder = bilder;
        Lack = Neu("lack", ("muster", muster));
        Kran = Neu("kran", ("muster", muster), ("staubhoehe", 2.6f));
        Fahrzeug = Neu("lack", ("muster", muster), ("staubhoehe", 1.0f));
        Kai = Neu("kai", ("muster", muster), ("staubhoehe", 0.0f), ("wasserhoehe", Mass.Wasser));
        Glas = Neu("glas");
        Gitter = Neu("gitter");
        Boden = Neu("boden", ("asphalt", Texturen.Asphalt()), ("beton", Texturen.Beton()), ("muster", Texturen.Bodenmuster()), ("zeichnung", zeichnung),
            ("schiene_a", Mass.SchieneWasser), ("schiene_b", Mass.SchieneLand), ("feld", new Vector4(Bodenzeichnung.X0, Bodenzeichnung.Z0, Bodenzeichnung.Breite, Bodenzeichnung.Tiefe)));
        var flicken = new Vector4[] { new(-41, -20, 3.2f, 1.3f), new(-37.2f, -18.2f, 1.1f, 2.6f), new(22, -10.2f, 5.5f, 0.9f), new(31, -39.5f, 2.1f, 1.7f), new(-55, -41, 6.5f, 1.1f), new(4, -27.5f, 1.6f, 1.6f), new(58, -26, 2.6f, 3.4f), new(-24, -53, 3.4f, 2.0f), new(61.5f, -43, 0.7f, 6.5f), new(-62, -9, 1.4f, 2.0f) };
        Boden.SetShaderParameter("flicken", flicken);
        Boden.SetShaderParameter("flicken_seit", new[] { 0.30f, 0.72f, 0.48f, 0.62f, 0.84f, 0.42f, 0.92f, 0.55f, 0.78f, 0.67f });
        Wasser = Neu(Haupt.Wert("probe") != null ? "wasser_probe" : "wasser", ("wellen_a", Texturen.Wellen(5, 90, 3, 60, 0.7f)), ("wellen_b", Texturen.Wellen(9, 110, 4, 90, 0.4f)));
    }
}
