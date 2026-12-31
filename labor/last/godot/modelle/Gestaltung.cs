using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Modelle;

/// <summary>Eine Containergestaltung: Lack, Schriftfarbe, zweite Farbe und was auf Seite und Tür steht.</summary>
/// <param name="Kuerzel">Vier Buchstaben der Nummer. Ein X an vierter Stelle gibt es bei echten Containern nicht.</param>
/// <param name="Gewicht">Wie oft sie im Lager vorkommt.</param>
/// <param name="Seite">Zeichnet die Längsseite. Rechts oben bleibt Platz für die Nummer.</param>
/// <param name="Tuer">Zeichnet den linken Türflügel, 0,1 bis 1,1 m breit.</param>
public sealed record Gestaltung(string Id, string Kuerzel, string Lackfarbe, string Schriftfarbe, string Zweitfarbe, float Gewicht, bool Kuehl, Action<Seite> Seite, Action<Seite>? Tuer = null)
{
    public Color Lack => new(Lackfarbe);
    public Color Schrift => new(Schriftfarbe);
    public Color Zweit => new(Zweitfarbe);
}

/// <summary>
/// Achtzehn Gestaltungen. Namen und Farben stehen in Leons Sammlung „Reedereien“, die Schriftzüge sind hier selbst gezeichnet. Die Hälfte trägt nur kleine oder gar keine Schrift.
/// </summary>
public static class Gestaltungen
{
    // Vier Schriftzüge, vier Handschriften
    private static readonly Schriftart
        Still = new(0.150f, 0.66f, 0.33f, 0, 0.17f),                 // dünn, ganz rund, luftig
        Zwei = new(0.310f, 0.98f, 0.16f, 0.20f, 0.10f),              // fett, kantig, schräg
        Emvau = new(0.215f, 0.74f, 0.30f, 0, 0.16f, 0.028f),         // kräftig, mit waagrechtem Schnitt
        Mae = new(0.175f, 0.80f, 0.24f, 0, 0.13f),                   // breit und ruhig
        MaeSchmal = new(0.155f, 0.52f, 0.20f, 0, 0.30f),             // schmal, weit gesperrt
        ZweiHohl = new(0.300f, 1.02f, 0.34f, 0, 0.12f, 0, 0.022f);   // rund mit Rille

    private const string Gruen = "#087448", Magenta = "#D00078", Gold = "#D5A445", Hell = "#C5CCCE", Dunkel = "#20272B", Weiss = "#F2F2EE";

    public static readonly Gestaltung[] Alle =
    {
        // ---- STILLGREEN
        new("stillgreen-gross", "SVQX", Gruen, "#FFFFFF", "#4FA87E", 4, false,
            s => s.WortMitte("STILLGREEN", Still, s.L * 0.5f, s.H * 0.40f, MathF.Min(1.02f, s.L * 0.083f)).Balken(1, 0, s.H - 0.50f, s.L, s.H - 0.40f), s => s.Wort("STILLGREEN", Still, 0.18f, 0.55f, 0.105f)),
        new("stillgreen-klein", "SVQX", Gruen, "#FFFFFF", "#0A5C3B", 3, false,
            s => s.Balken(1, 0, s.H * 0.60f, s.L, s.H).Wort("STILLGREEN", Still, 0.55f, 0.42f, 0.34f), s => s.Balken(1, 0, s.H * 0.60f, 2.5f, s.H).Wort("STILLGREEN", Still, 0.18f, 0.55f, 0.105f)),
        new("stillgreen-kuehl", "SVQX", "#ECEDE8", Gruen, "#8CC9AB", 3, true,
            s => s.Wort("STILLGREEN", Still, 0.75f, 1.30f, MathF.Min(0.72f, s.L * 0.065f)).Balken(1, 0.75f, 2.22f, 0.75f + Still.Laenge("STILLGREEN") * MathF.Min(0.72f, s.L * 0.065f), 2.30f), s => s.Wort("STILLGREEN", Still, 0.18f, 0.55f, 0.105f)),
        // ---- TWO
        new("two-riesig", "TWQX", Magenta, "#FFFFFF", "#A3005E", 4, false,
            s => s.Band(1, s.L * 0.80f, 1.5f, 1.05f).Wort("TWO", Zwei, 0.55f, 0.46f, MathF.Min(1.98f, s.L * 0.21f)), s => s.Wort("TWO", Zwei, 0.20f, 0.45f, 0.26f)),
        new("two-klein", "TWQX", Magenta, "#FFFFFF", "#A3005E", 3, false,
            s => s.WortRechts("TWO", Zwei, s.L - 0.65f, s.H - 0.98f, 0.52f), s => s.Wort("TWO", Zwei, 0.20f, 0.45f, 0.26f)),
        new("two-weiss", "TWQX", "#E9E7E4", Magenta, Magenta, 2, false,
            s => s.Balken(1, 0, s.H - 0.46f, s.L, s.H).WortMitte("TWO", ZweiHohl, s.L * 0.36f, 0.62f, MathF.Min(1.35f, s.L * 0.16f)), s => s.Balken(1, 0, s.H - 0.46f, 2.5f, s.H).Wort("TWO", ZweiHohl, 0.20f, 0.45f, 0.26f)),
        // ---- MVQ
        new("mvq-gross", "MVQX", Gold, "#151515", "#B98A2E", 4, false,
            s => s.WortRechts("MVQ", Emvau, s.L - 1.2f, 1.02f, MathF.Min(1.42f, s.L * 0.16f)), s => s.Wort("MVQ", Emvau, 0.20f, 0.45f, 0.26f)),
        new("mvq-klein", "MVQX", Gold, "#151515", "#151515", 3, false,
            s => s.Wort("MVQ", Emvau, 0.70f, 0.45f, 0.62f).Balken(1, 0.70f, 1.19f, 0.70f + Emvau.Laenge("MVQ") * 0.62f, 1.25f), s => s.Wort("MVQ", Emvau, 0.20f, 0.45f, 0.26f)),
        // ---- MÆRSEN
        new("maersen-gross", "MRYX", Hell, Dunkel, "#50B4D3", 4, false,
            s => { float h = MathF.Min(0.98f, s.L * 0.095f), l = Mae.Laenge("MÆRSEN") * h, x = s.L * 0.44f - l / 2; s.Wort("MÆRSEN", Mae, x, 0.92f, h).Balken(1, x, 0.92f + h + 0.16f, x + l * 0.42f, 0.92f + h + 0.29f); }, s => s.Wort("MÆRSEN", Mae, 0.18f, 0.50f, 0.15f)),
        new("maersen-klein", "MRYX", Hell, Dunkel, "#50B4D3", 3, false,
            s => s.Balken(1, 0, 0, 0.62f, s.H).Wort("MÆRSEN", MaeSchmal, 1.05f, s.H - 0.86f, 0.36f), s => s.Wort("MÆRSEN", MaeSchmal, 0.18f, 0.50f, 0.17f)),
        // ---- Ohne Namen: Leihcontainer und alte Bestände
        new("rostrot", "RNTX", "#7A3B30", "#E9E7DD", "#7A3B30", 7, false, _ => { }),
        new("rostrot-uebermalt", "LSQX", "#884638", "#E9E7DD", "#6A3329", 4, false, s => s.Uebermalt(1, s.L * 0.16f, 0.75f, s.L * 0.66f, 2.0f, 1.3f), s => s.Uebermalt(1, 0.16f, 0.42f, 1.0f, 0.78f, 2)),
        new("schieferblau", "KBTX", "#536F85", "#F0EFEA", "#F0EFEA", 5, false, s => s.Kreis(1, 0.95f, 0.72f, 0.30f, 0.07f).Kreis(1, 1.42f, 0.72f, 0.30f, 0.07f)),
        new("sand", "SNDX", "#B6A17A", "#293B2E", "#8E7B57", 4, false, s => s.Band(1, 0.9f, 0.30f, 0).Band(1, 1.5f, 0.30f, 0).Band(1, 2.1f, 0.30f, 0)),
        new("nachtblau", "NBLX", "#1D3350", "#E8E9E6", "#E8E9E6", 5, false, s => s.Balken(1, 0.45f, 0.42f, 0.52f, 1.62f).Balken(1, 0.62f, 0.42f, 0.69f, 1.32f).Balken(1, 0.79f, 0.42f, 0.86f, 1.02f)),
        new("grau-ersatzfeld", "GRKX", "#7E8483", "#23292B", "#5E3A30", 3, false, s => s.Balken(1, s.L * 0.62f, 1.55f, s.L * 0.62f + 1.39f, s.H - 0.2f)),
        new("kuehl-schlicht", "KLTX", "#E5E5DC", "#262B2E", "#3C6F9C", 4, true, s => s.Balken(1, 0, 0.16f, s.L, 0.24f)),
        new("oxidorange", "OXDX", "#A8512B", "#F0EADC", "#8C3F1F", 3, false, s => s.Band(1, s.L * 0.34f, 2.6f, -1.6f)),
    };

    /// <summary>Zieht eine Gestaltung nach Häufigkeit. Kühlcontainer sind immer weiß oder grau.</summary>
    public static int Ziehe(Random zufall, bool kuehl)
    {
        double w = zufall.NextDouble() * Alle.Where(g => g.Kuehl == kuehl).Sum(g => g.Gewicht);
        for (int i = 0; i < Alle.Length; i++) { if (Alle[i].Kuehl != kuehl) continue; w -= Alle[i].Gewicht; if (w < 0) return i; }
        return Array.FindIndex(Alle, g => g.Kuehl == kuehl);
    }

    public static Seite Zeichne(Gestaltung g, float l, int breite, int hoehe) { var s = new Seite(l, Containermodell.Hoch, breite, hoehe); g.Seite(s); return s; }

    /// <summary>Bilder für alle Container: Seiten für 40 und 20 Fuß, Türen, Zeichen für die Nummern und die Tafel mit den Gewichten.</summary>
    public sealed record Bilder(Texture2DArray Lang, Texture2DArray Kurz, Texture2DArray Tueren, Texture2D Zeichen, Texture2D[] Tafeln);

    public static async Task<Bilder> Male(Node wurzel)
    {
        var lang = new Image[Alle.Length]; var kurz = new Image[Alle.Length]; var tuer = new Image[Alle.Length];
        for (int i = 0; i < Alle.Length; i++)
        {
            lang[i] = Zeichne(Alle[i], Containermodell.L40, 2048, 512).Bild();
            kurz[i] = Zeichne(Alle[i], Containermodell.L20, 1024, 512).Bild();
            var t = new Seite(2.9f, 2.9f, 512, 512);
            Alle[i].Tuer?.Invoke(t);
            tuer[i] = t.Bild();
        }
        static Texture2DArray Feld(Image[] b) { var a = new Texture2DArray(); a.CreateFromImages(new Godot.Collections.Array<Image>(b)); return a; }

        var schrift = ThemeDB.FallbackFont; // mit Godot mitgeliefert, nur für die genormten Angaben
        void Text(CanvasItem c, string t, float x, float y, float hoehe, bool mittig = false)
        {
            int g = Mathf.RoundToInt(hoehe / 0.715f);
            float b = mittig ? schrift.GetStringSize(t, HorizontalAlignment.Left, -1, g).X / 2 : 0;
            c.DrawString(schrift, new(x - b, y + hoehe), t, HorizontalAlignment.Left, -1, g, Colors.White);
        }
        const string alle = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        var z = await Zeichenfeld.Male(wurzel, new Vector2I(36 * 48, 64), c => { for (int i = 0; i < alle.Length; i++) Text(c, alle[i].ToString(), i * 48 + 24, 9, 46, true); });
        z.Convert(Image.Format.R8);
        z.GenerateMipmaps();
        // Gewichtstafeln: 40 Fuß hoch, 40 Fuß normal, 20 Fuß, Kühlcontainer
        var werte = new[] { ("32.500", "3.900", "28.600", "76,3", true), ("32.500", "3.700", "28.800", "67,7", false), ("30.480", "2.200", "28.280", "33,2", false), ("34.000", "4.600", "29.400", "67,5", true) };
        var tafeln = new List<Texture2D>();
        foreach (var (voll, leer, last, raum, hoch) in werte)
        {
            var t = await Zeichenfeld.Male(wurzel, new Vector2I(1024, 1024), c =>
            {
                const float q = 1024 / 2.9f, x = 1.61f;
                var zeilen = new[] { ("MAX. GROSS", voll, "KG"), ("TARE", leer, "KG"), ("NET", last, "KG"), ("CU. CAP.", raum, "CBM") };
                for (int i = 0; i < zeilen.Length; i++)
                {
                    float y = (1.02f + i * 0.13f) * q;
                    Text(c, zeilen[i].Item1, x * q, y, 0.052f * q); Text(c, zeilen[i].Item2, (x + 0.40f) * q, y, 0.052f * q); Text(c, zeilen[i].Item3, (x + 0.64f) * q, y, 0.052f * q);
                }
                if (!hoch) return;
                c.DrawRect(new Rect2(0.50f * q, 1.95f * q, 0.5f * q, 0.16f * q), Colors.White, false, 5);
                Text(c, "VORSICHT 2,9 m HOCH", 0.53f * q, 2.0f * q, 0.035f * q);
            });
            t.Convert(Image.Format.R8);
            t.GenerateMipmaps();
            tafeln.Add(ImageTexture.CreateFromImage(t));
        }
        return new Bilder(Feld(lang), Feld(kurz), Feld(tuer), ImageTexture.CreateFromImage(z), tafeln.ToArray());
    }
}
