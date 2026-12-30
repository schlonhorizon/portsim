using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Modelle;

/// <summary>
/// ISO-Container in echten Maßen (R02): Länge 12,19 oder 6,06 m, Breite 2,44 m, Höhe 2,59 oder 2,90 m.
/// Ursprung unten in der Mitte, die Türen zeigen nach +x. Farbe, Reederei und Nummer kommen erst beim Aufstellen dazu.
/// </summary>
public static class Containermodell
{
    public const float L40 = 12.192f, L20 = 6.058f, B = 2.438f, Normal = 2.591f, Hoch = 2.896f;

    public enum Art { Trocken, Kuehl }

    /// <param name="stufe">0 nah (jede Sicke einzeln), 1 mittel (Rahmen und glatte Wand), 2 fern (Kasten).</param>
    public static Werkstueck Baue(float l, float h, int stufe, Art art = Art.Trocken)
    {
        var w = new Werkstueck { Farbe = Colors.White, Stoff = Stoff.Lack, Schmutz = 0.5f };
        float x = l / 2, z = B / 2;
        if (stufe == 2)
        {
            w.Quader(-x, x, 0, h, -z, z, 0);
            return w;
        }
        const float pfosten = 0.13f, ein = 0.012f; // die Wand sitzt etwas hinter dem Rahmen
        float dachHoehe = h - 0.022f;
        bool nah = stufe == 0;
        float fase = nah ? 0.012f : 0;
        // Rahmen
        foreach (int sx in new[] { -1, 1 })
            foreach (int sz in new[] { -1, 1 })
                w.Quader(sx * (x - pfosten), sx * (x - 0.004f), 0.1f, h - 0.1f, sz * (z - 0.10f), sz * (z - 0.004f), fase);
        foreach (int sz in new[] { -1, 1 })
        {
            w.Quader(-x + 0.17f, x - 0.17f, 0.012f, 0.165f, sz * (z - 0.05f), sz * (z - 0.004f), fase);
            w.Quader(-x + 0.17f, x - 0.17f, h - 0.085f, h - 0.010f, sz * (z - 0.06f), sz * (z - 0.004f), fase);
        }
        foreach (int sx in new[] { -1, 1 })
        {
            w.Quader(sx * (x - 0.06f), sx * (x - 0.004f), 0.012f, 0.165f, -z + 0.17f, z - 0.17f, fase);
            w.Quader(sx * (x - 0.10f), sx * (x - 0.004f), h - 0.115f, h - 0.008f, -z + 0.17f, z - 0.17f, fase);
        }
        // Eckbeschläge mit ovalen Löchern
        foreach (int sx in new[] { -1, 1 }) foreach (int sz in new[] { -1, 1 }) foreach (int oben in new[] { 0, 1 })
        {
            float y = oben == 1 ? h - 0.059f : 0.059f;
            var m = new Vector3(sx * (x - 0.089f), y, sz * (z - 0.081f));
            w.Quader(m, new Vector3(0.178f, 0.118f, 0.162f), nah ? 0.010f : 0);
            if (!nah) continue;
            using (w.Aus(Farben.Schwarz, Stoff.Matt, 0))
            {
                Loch(w, m + new Vector3(0, 0, sz * 0.0815f), Vector3.Back * sz, 0.040f, 0.026f);
                Loch(w, m + new Vector3(sx * 0.0895f, 0, 0), Vector3.Right * sx, 0.026f, 0.034f);
                if (oben == 1) Loch(w, m + new Vector3(0, 0.0595f, 0), Vector3.Up, 0.062f, 0.032f);
            }
        }
        float u0 = 0.165f, u1 = h - 0.085f;
        // Seitenwände
        foreach (int sz in new[] { -1, 1 })
        {
            float aussen = sz * (z - ein), innen = sz * (z - ein - (art == Art.Kuehl ? 0.010f : 0.036f));
            var n = Vector3.Back * sz;
            if (!nah) { w.Viereck(new(-x + 0.13f, u0, aussen), new(x - 0.13f, u0, aussen), new(x - 0.13f, u1, aussen), new(-x + 0.13f, u1, aussen), n); continue; }
            Sicken(w, l - 0.26f, art == Art.Kuehl ? 0.60f : 0.278f, art == Art.Kuehl ? 0.9f : 0.5f, p => new Vector3(p.X - x + 0.13f, 0, Mathf.Lerp(aussen, innen, p.Y)), new Vector3(0, u0, 0), new Vector3(0, u1, 0), n);
        }
        // Dach
        if (!nah) w.Viereck(new(-x + 0.1f, dachHoehe, -z + 0.05f), new(x - 0.1f, dachHoehe, -z + 0.05f), new(x - 0.1f, dachHoehe, z - 0.05f), new(-x + 0.1f, dachHoehe, z - 0.05f), Vector3.Up);
        else if (art == Art.Kuehl) w.Quader(-x + 0.1f, x - 0.1f, dachHoehe - 0.02f, dachHoehe, -z + 0.05f, z - 0.05f, 0.005f);
        else
        {
            w.Quader(x - 0.45f, x - 0.1f, dachHoehe - 0.004f, dachHoehe + 0.004f, -z + 0.05f, z - 0.05f, 0);
            w.Quader(-x + 0.1f, -x + 0.45f, dachHoehe - 0.004f, dachHoehe + 0.004f, -z + 0.05f, z - 0.05f, 0);
            Sicken(w, l - 0.9f, 0.209f, 0.5f, p => new Vector3(p.X - x + 0.45f, dachHoehe - 0.018f * p.Y, 0), new Vector3(0, 0, -z + 0.05f), new Vector3(0, 0, z - 0.05f), Vector3.Up);
        }
        // Boden: dunkle Fläche mit Querträgern
        using (w.Aus(new Color(0.16f, 0.14f, 0.12f), Stoff.Matt, 0.3f))
        {
            w.Viereck(new(-x + 0.05f, 0.14f, -z + 0.04f), new(x - 0.05f, 0.14f, -z + 0.04f), new(x - 0.05f, 0.14f, z - 0.04f), new(-x + 0.05f, 0.14f, z - 0.04f), Vector3.Down);
            if (nah) for (float q = -x + 0.45f; q < x - 0.3f; q += 0.6f) w.Quader(q - 0.022f, q + 0.022f, 0.02f, 0.14f, -z + 0.05f, z - 0.05f, 0);
        }
        if (art == Art.Kuehl) Kuehlgeraet(w, -x, h, z, nah);
        else if (!nah) w.Viereck(new(-x + 0.02f, u0, -z + 0.09f), new(-x + 0.02f, u0, z - 0.09f), new(-x + 0.02f, u1, z - 0.09f), new(-x + 0.02f, u1, -z + 0.09f), Vector3.Left);
        else Sicken(w, B - 0.2f, 0.25f, 0.5f, p => new Vector3(-x + 0.012f + 0.045f * p.Y, 0, p.X - z + 0.10f), new Vector3(0, u0, 0), new Vector3(0, u1, 0), Vector3.Left);
        Tueren(w, x, h, z, nah);
        return w;
    }

    private static void Loch(Werkstueck w, Vector3 m, Vector3 n, float a, float b)
    {
        // Achteck, flach aufgesetzt
        var x = Mathf.Abs(n.Y) > 0.5f ? Vector3.Right : Vector3.Up.Cross(n).Normalized();
        var y = n.Cross(x);
        for (int i = 0; i < 8; i += 2)
        {
            Vector3 P(int k) { float t = Mathf.Tau * (k + 0.5f) / 8; return m + n * 0.0008f + x * Mathf.Cos(t) * a * 1.08f + y * Mathf.Sin(t) * b * 1.08f; }
            w.Viereck(m + n * 0.0008f, P(i), P(i + 1), P(i + 2), n);
        }
    }

    /// <summary>Trapezsicken entlang einer Strecke. „ort“ bekommt (Weg, Tiefe 0 bis 1).</summary>
    private static void Sicken(Werkstueck w, float laenge, float teilung, float anteilAussen, Func<Vector2, Vector3> ort, Vector3 von, Vector3 bis, Vector3 nachAussen)
    {
        int n = Mathf.Max(1, Mathf.RoundToInt(laenge / teilung));
        float t = laenge / n, schraege = Mathf.Min(0.068f, t * 0.24f), flach = (t - 2 * schraege) * anteilAussen, tief = t - 2 * schraege - flach;
        var quer = (bis - von).Normalized();
        void Stueck(Vector2 a, Vector2 b)
        {
            Vector3 p = ort(a), q = ort(b);
            var nn = quer.Cross(q - p).Normalized();
            if (nn.Dot(nachAussen) < 0) nn = -nn;
            w.Viereck(p + von, q + von, q + bis, p + bis, nn);
        }
        for (int i = 0; i < n; i++)
        {
            float a = i * t;
            Stueck(new(a, 0), new(a + flach / 2, 0));
            Stueck(new(a + flach / 2, 0), new(a + flach / 2 + schraege, 1));
            Stueck(new(a + flach / 2 + schraege, 1), new(a + flach / 2 + schraege + tief, 1));
            Stueck(new(a + flach / 2 + schraege + tief, 1), new(a + flach / 2 + 2 * schraege + tief, 0));
            Stueck(new(a + flach / 2 + 2 * schraege + tief, 0), new(a + t, 0));
        }
    }

    private static void Tueren(Werkstueck w, float x, float h, float z, bool nah)
    {
        float u = 0.17f, o = h - 0.12f, breite = z - 0.115f;
        if (!nah)
        {
            w.Viereck(new(x - 0.03f, u, -breite), new(x - 0.03f, u, breite), new(x - 0.03f, o, breite), new(x - 0.03f, o, -breite), Vector3.Right);
            return;
        }
        foreach (int s in new[] { -1, 1 })
        {
            // Türblatt: Rahmen und drei flach eingedrückte Felder
            using (w.Aus(Farben.Schwarz, Stoff.Gummi, 0.2f)) w.Quader(x - 0.080f, x - 0.062f, u - 0.01f, o + 0.01f, s * 0.004f, s * (breite + 0.012f), 0);
            float a = 0.012f, b = breite - 0.004f;
            void Feld(float z0, float z1, float y0, float y1, float tiefe) => w.Quader(x - 0.07f, x - 0.028f - tiefe, y0, y1, s * z0, s * z1, 0.004f);
            Feld(a, b, u, u + 0.12f, 0); Feld(a, b, o - 0.12f, o, 0);
            Feld(a, a + 0.09f, u + 0.12f, o - 0.12f, 0); Feld(b - 0.09f, b, u + 0.12f, o - 0.12f, 0);
            Feld(a + 0.09f, b - 0.09f, u + 0.12f, o - 0.12f, 0.022f);
            float feld = (o - u - 0.24f) / 4;
            for (int i = 0; i < 4; i++) w.Quader(new Vector3(x - 0.047f, u + 0.12f + feld * (i + 0.5f), s * (a + b) / 2), new Vector3(0.022f, feld * 0.62f, b - a - 0.30f), 0.010f);
            // Scharniere
            for (int i = 0; i < 4; i++)
            {
                float y = u + 0.2f + i * (o - u - 0.4f) / 3;
                w.Quader(new Vector3(x - 0.02f, y, s * (breite - 0.005f)), new Vector3(0.022f, 0.12f, 0.14f), 0.004f);
                w.Rohr(new(x - 0.006f, y - 0.07f, s * (breite + 0.035f)), new(x - 0.006f, y + 0.07f, s * (breite + 0.035f)), 0.014f, 8);
            }
            // Verschlussstangen mit Nocken, Führungen und Griffen
            foreach (float r in new[] { 0.27f, 0.86f })
            {
                float zz = s * r;
                using (w.Aus(new Color(0.60f, 0.61f, 0.61f), Stoff.Stahl, 0.35f))
                {
                    w.Rohr(new(x - 0.002f, 0.09f, zz), new(x - 0.002f, h - 0.055f, zz), 0.0165f, 8);
                    foreach (float y in new[] { 0.10f, h - 0.065f }) w.Quader(new Vector3(x - 0.006f, y, zz), new Vector3(0.028f, 0.062f, 0.085f), 0.006f);
                    foreach (float y in new[] { 0.34f, 0.95f, 1.75f, h - 0.32f }) w.Quader(new Vector3(x - 0.010f, y, zz), new Vector3(0.040f, 0.05f, 0.13f), 0.006f);
                    float g = r < 0.5f ? 1.12f : 1.30f;
                    w.Quader(new Vector3(x + 0.002f, g, zz + s * 0.20f), new Vector3(0.012f, 0.036f, 0.44f), 0.004f);
                    w.Quader(new Vector3(x - 0.008f, g, zz + s * 0.36f), new Vector3(0.034f, 0.095f, 0.06f), 0.005f);
                }
            }
        }
        // Zulassungsschild
        using (w.Aus(new Color(0.72f, 0.72f, 0.70f), Stoff.Stahl, 0.1f)) w.Quader(new Vector3(x - 0.024f, 0.72f, -0.56f), new Vector3(0.006f, 0.20f, 0.26f), 0.001f);
    }

    private static void Kuehlgeraet(Werkstueck w, float x, float h, float z, bool nah)
    {
        float v = x + 0.05f;
        w.Viereck(new(v, 0.16f, -z + 0.1f), new(v, 0.16f, z - 0.1f), new(v, h - 0.1f, z - 0.1f), new(v, h - 0.1f, -z + 0.1f), Vector3.Left);
        if (!nah) return;
        // Oben zwei Klappen, darunter Verflüssiger mit Gitter und Lüfter, unten Verdichter und Kabelfach
        w.Quader(x + 0.03f, x + 0.06f, h - 0.62f, h - 0.16f, -1.02f, -0.02f, 0.01f);
        w.Quader(x + 0.03f, x + 0.06f, h - 0.62f, h - 0.16f, 0.02f, 1.02f, 0.01f);
        using (w.Aus(new Color(0.20f, 0.21f, 0.22f), Stoff.Matt)) { w.Quader(x + 0.045f, x + 0.06f, h - 1.62f, h - 0.68f, -1.0f, 0.42f, 0.004f); w.Quader(x + 0.045f, x + 0.06f, 0.24f, 0.86f, -1.0f, 0.55f, 0.004f); }
        using (w.Aus(new Color(0.78f, 0.79f, 0.79f), Stoff.Stahl, 0.2f))
        {
            for (int i = 0; i < 16; i++) w.Quader(new Vector3(x + 0.040f, h - 0.73f - i * 0.055f, -0.29f), new Vector3(0.012f, 0.010f, 1.40f), 0);
            for (int i = 0; i < 9; i++) w.Quader(new Vector3(x + 0.040f, 0.29f + i * 0.065f, -0.22f), new Vector3(0.012f, 0.010f, 1.52f), 0);
            for (int i = 0; i < 4; i++) w.Leitung(Enumerable.Range(0, 25).Select(k => new Vector3(x + 0.034f, h - 1.15f + Mathf.Sin(k * Mathf.Tau / 24) * (0.10f + i * 0.09f), -0.29f + Mathf.Cos(k * Mathf.Tau / 24) * (0.10f + i * 0.09f))).ToList(), 0.005f, 4);
        }
        w.Quader(x + 0.028f, x + 0.06f, h - 1.62f, h - 0.68f, 0.48f, 1.02f, 0.012f);
        using (w.Aus(new Color(0.10f, 0.22f, 0.12f), Stoff.Leuchte, 0, 0.12f)) w.Quader(new Vector3(x + 0.026f, h - 0.95f, 0.75f), new Vector3(0.006f, 0.07f, 0.24f), 0);
        using (w.Aus(Farben.StahlDunkel, Stoff.Matt)) { w.Quader(new Vector3(x + 0.026f, h - 1.2f, 0.75f), new Vector3(0.006f, 0.22f, 0.30f), 0.002f); w.Quader(x + 0.03f, x + 0.06f, 0.24f, 0.86f, 0.60f, 1.02f, 0.01f); }
    }
}

/// <summary>Erfundene Reedereien. Der vierte Buchstabe X kommt in echten Containernummern nicht vor.</summary>
public static class Reedereien
{
    public record Reederei(string Name, string Kuerzel, Color Lack, Color Schrift, float Gewicht);

    public static readonly Reederei[] Alle =
    {
        new("TARNHOLM", "TNHX", new(0.110f, 0.195f, 0.320f), new(0.90f, 0.91f, 0.90f), 5),
        new("KORVANT", "KRVX", new(0.500f, 0.165f, 0.125f), new(0.92f, 0.90f, 0.86f), 5),
        new("ELVARO", "ELVX", new(0.130f, 0.370f, 0.355f), new(0.92f, 0.93f, 0.90f), 4),
        new("MIRANTO", "MRTX", new(0.760f, 0.350f, 0.130f), new(0.95f, 0.94f, 0.90f), 3),
        new("SUNDERLY", "SDLX", new(0.690f, 0.705f, 0.705f), new(0.10f, 0.20f, 0.42f), 3),
        new("OSTRAVIN", "OSVX", new(0.130f, 0.280f, 0.180f), new(0.93f, 0.86f, 0.55f), 3),
        new("", "CTLX", new(0.420f, 0.175f, 0.120f), new(0.88f, 0.87f, 0.84f), 5),
        new("", "UBLX", new(0.360f, 0.435f, 0.490f), new(0.90f, 0.90f, 0.88f), 3),
        new("NORDFRISCH", "NFKX", new(0.860f, 0.870f, 0.865f), new(0.05f, 0.30f, 0.45f), 0),
    };

    /// <summary>Aufschriften aller Reedereien, eine Ebene je Reederei, dazu Zeichen für die Nummern und Schilder für die Tür.</summary>
    public static async Task<(Texture2DArray Seiten, Texture2D Zeichen, Texture2D Tuer)> Male(Node wurzel)
    {
        var schrift = ThemeDB.FallbackFont;
        var breit = new FontVariation { BaseFont = schrift, VariationEmbolden = 1.1f, SpacingGlyph = 6 };
        void Text(CanvasItem c, Font f, string t, float x, float y, float hoehe, HorizontalAlignment wie = HorizontalAlignment.Left)
        {
            int g = Mathf.RoundToInt(hoehe / 0.715f);
            float b = f.GetStringSize(t, HorizontalAlignment.Left, -1, g).X;
            c.DrawString(f, new(wie == HorizontalAlignment.Right ? x - b : wie == HorizontalAlignment.Center ? x - b / 2 : x, y + hoehe), t, HorizontalAlignment.Left, -1, g, Colors.White);
        }
        const float m = 2048 / Containermodell.L40; // Pixel je Meter
        var bilder = new Godot.Collections.Array<Image>();
        for (int i = 0; i < Alle.Length; i++)
        {
            int nr = i;
            var r = Alle[i];
            bilder.Add(await Zeichenfeld.Male(wurzel, new Vector2I(2048, 512), c =>
            {
                if (r.Name.Length > 0)
                {
                    float h = r.Name.Length > 8 ? 0.95f : 1.18f;
                    float bb = breit.GetStringSize(r.Name, HorizontalAlignment.Left, -1, Mathf.RoundToInt(h * m / 0.715f)).X / m;
                    float x0 = 1.9f + (nr % 3) * 0.4f;
                    // Lange Namen kleiner und weiter links, damit sie aufs Blech passen
                    if (x0 + 1.05f + bb > 11.4f) { x0 = 1.1f; float eng = Mathf.Min(1, (11.4f - x0 - 1.05f) / bb); h *= eng; bb *= eng; }
                    Zeichen(c, nr, new Vector2(x0 * m, 1.42f * m), 0.62f * m);
                    Text(c, breit, r.Name, (x0 + 1.05f) * m, (1.42f - h / 2) * m, h * m);
                    if (nr == 1) c.DrawRect(new Rect2((x0 + 1.05f) * m, 2.18f * m, bb * m, 0.07f * m), Colors.White);
                }
                else Text(c, breit, nr == 6 ? "CTL" : "UNIBLOCK", 0.75f * m, 0.35f * m, (nr == 6 ? 0.42f : 0.26f) * m);
                Text(c, schrift, nr == 8 ? "45R1" : "45G1", 11.25f * m, 0.63f * m, 0.11f * m, HorizontalAlignment.Right);
                Text(c, schrift, "9'6\"  2,9 m", 11.25f * m, 2.35f * m, 0.09f * m, HorizontalAlignment.Right);
            }));
        }
        var seiten = new Texture2DArray();
        foreach (var b in bilder) { b.Convert(Image.Format.R8); b.GenerateMipmaps(); }
        seiten.CreateFromImages(bilder);
        // 36 Zeichen nebeneinander
        const string alle = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        var z = await Zeichenfeld.Male(wurzel, new Vector2I(36 * 48, 64), c =>
        {
            for (int i = 0; i < alle.Length; i++) Text(c, schrift, alle[i].ToString(), i * 48 + 24, 9, 46, HorizontalAlignment.Center);
        });
        z.Convert(Image.Format.R8);
        z.GenerateMipmaps();
        var t = await Zeichenfeld.Male(wurzel, new Vector2I(1024, 1024), c =>
        {
            const float q = 1024 / 2.9f;
            string[] zeilen = { "MAX. GROSS   32.500 KG", "                      71.650 LB", "TARE               3.900 KG", "                       8.600 LB", "NET               28.600 KG", "CU. CAP.          76,3 CBM" };
            for (int i = 0; i < zeilen.Length; i++) Text(c, schrift, zeilen[i], (1.45f + 0.16f) * q, (1.02f + i * 0.105f) * q, 0.052f * q);
            Text(c, schrift, "45G1", (1.45f + 0.62f) * q, 0.62f * q, 0.10f * q);
            c.DrawRect(new Rect2((1.45f - 0.95f) * q, 1.95f * q, 0.5f * q, 0.16f * q), Colors.White, false, 5);
            Text(c, schrift, "VORSICHT 2,9 m HOCH", (1.45f - 0.92f) * q, 2.0f * q, 0.035f * q);
        });
        t.Convert(Image.Format.R8);
        t.GenerateMipmaps();
        return (seiten, ImageTexture.CreateFromImage(z), ImageTexture.CreateFromImage(t));
    }

    /// <summary>Einfache Bildzeichen aus Kreisen und Flächen.</summary>
    private static void Zeichen(CanvasItem c, int nr, Vector2 m, float r)
    {
        Vector2 P(float x, float y) => m + new Vector2(x, y) * r;
        switch (nr)
        {
            case 0: // zwei Segel
                c.DrawColoredPolygon(new[] { P(-0.05f, -0.95f), P(-0.05f, 0.45f), P(-0.8f, 0.45f) }, Colors.White);
                c.DrawColoredPolygon(new[] { P(0.08f, -0.6f), P(0.75f, 0.45f), P(0.08f, 0.45f) }, Colors.White);
                c.DrawRect(new Rect2(P(-0.85f, 0.58f), new Vector2(1.7f, 0.18f) * r), Colors.White);
                break;
            case 1: // Winkel
                foreach (float y in new[] { -0.75f, -0.2f, 0.35f }) c.DrawColoredPolygon(new[] { P(-0.8f, y + 0.35f), P(0, y - 0.1f), P(0.8f, y + 0.35f), P(0.8f, y + 0.65f), P(0, y + 0.2f), P(-0.8f, y + 0.65f) }, Colors.White);
                break;
            case 2: // Ring mit Welle
                c.DrawArc(m, r * 0.78f, 0, Mathf.Tau, 64, Colors.White, r * 0.2f, true);
                c.DrawPolyline(Enumerable.Range(0, 30).Select(i => P(-0.7f + i * 1.4f / 29, 0.18f * Mathf.Sin(i * 0.43f))).ToArray(), Colors.White, r * 0.2f, true);
                break;
            case 3: // halbe Sonne
                c.DrawColoredPolygon(Enumerable.Range(0, 33).Select(i => P(-Mathf.Cos(i * Mathf.Pi / 32) * 0.55f, 0.35f - Mathf.Sin(i * Mathf.Pi / 32) * 0.55f)).ToArray(), Colors.White);
                for (int i = 0; i < 7; i++) { float a = Mathf.Pi * (i + 0.5f) / 7; c.DrawLine(P(-Mathf.Cos(a) * 0.68f, 0.35f - Mathf.Sin(a) * 0.68f), P(-Mathf.Cos(a) * 0.95f, 0.35f - Mathf.Sin(a) * 0.95f), Colors.White, r * 0.11f, true); }
                c.DrawRect(new Rect2(P(-0.95f, 0.5f), new Vector2(1.9f, 0.14f) * r), Colors.White);
                break;
            case 4: // Raute
                c.DrawColoredPolygon(new[] { P(0, -0.95f), P(0.7f, 0), P(0, 0.95f), P(-0.7f, 0) }, Colors.White);
                break;
            case 5: // drei Balken
                for (int i = 0; i < 3; i++) c.DrawColoredPolygon(new[] { P(-0.8f + i * 0.55f, 0.8f), P(-0.45f + i * 0.55f, 0.8f), P(-0.15f + i * 0.55f, -0.8f), P(-0.5f + i * 0.55f, -0.8f) }, Colors.White);
                break;
            default: // Eiskristall
                for (int i = 0; i < 3; i++) { var d = Vector2.Right.Rotated(i * Mathf.Pi / 3 + 0.5236f) * r * 0.9f; c.DrawLine(m - d, m + d, Colors.White, r * 0.16f, true); }
                break;
        }
    }
}

/// <summary>Zeichnet einmal in ein Bild außerhalb des Fensters.</summary>
public partial class Zeichenfeld : Node2D
{
    private Action<CanvasItem> _tu = _ => { };
    public override void _Draw() => _tu(this);

    public static async Task<Image> Male(Node wurzel, Vector2I groesse, Action<CanvasItem> tu)
    {
        var feld = new SubViewport { Size = groesse, RenderTargetUpdateMode = SubViewport.UpdateMode.Once, Disable3D = true, Msaa2D = Viewport.Msaa.Msaa4X };
        feld.AddChild(new ColorRect { Color = Colors.Black, Size = groesse });
        feld.AddChild(new Zeichenfeld { _tu = tu });
        wurzel.AddChild(feld);
        for (int i = 0; i < 2; i++) await wurzel.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        var bild = feld.GetTexture().GetImage();
        feld.QueueFree();
        return bild;
    }
}
