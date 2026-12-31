using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static Portsim.Modelle.Fahrzeugteile;

namespace Portsim.Modelle;

/// <summary>
/// Containerfeeder nach R16 (187 × 28,7 × 10,4 m) und die 400-Meter-Klasse nach labor/werkstatt/a-klasse.json.
/// Bug ist +x, Steuerbord ist +z, der Kiel liegt auf y = 0. Container gehören nicht zum Modell, die Szene stellt sie über das Containerlager auf die Luken.
/// </summary>
public static class Schiffe
{
    /// <param name="VorX">Wo die Back beginnt.</param>
    /// <param name="Back">Höhe der Back über dem Deck, samt Schanzkleid.</param>
    public sealed record Riss(string Id, string Name, float L, float B, float T, float D, float Kimm, float VorX, float Back, float Rake, float Bugfuelle, float Luke, int Reihen, float Haus, float HausLang, float HausBreit, int Decks, float Kamin, float Oben, float[] Felder, int Lage);

    public static readonly Riss Klein = new("containerfeeder", "Containerfeeder, 1.600 TEU", 187, 28.7f, 10.4f, 16.0f, 2.6f, 71, 4.6f, 7.2f, 0.62f, 2.1f, 11, -68.5f, 12.5f, 20.5f, 7, -77.7f, 46.0f,
        new[] { -86.9f }.Concat(Enumerable.Range(0, 9).Select(i => -53.6f + i * 14.0f)).ToArray(), 5);
    public static readonly Riss Gross = new("a-klasse", "Containerschiff, 400 m", 399.9f, 61.5f, 16.5f, 33.0f, 4.0f, 176.5f, 4.2f, 3.0f, 0.56f, 2.4f, 24, 87.98f, 14.5f, 40f, 11, -121.97f, 76f,
        Enumerable.Range(0, 5).Select(i => -190.05f + i * 13.15f).Concat(Enumerable.Range(0, 14).Select(i => -16.99f + (i - 6.5f) * 13.15f)).Concat(Enumerable.Range(0, 6).Select(i => 102.9f + i * 13.15f)).ToArray(), 9);

    private static readonly Color Rot = new(0.50f, 0.17f, 0.13f), Decksfarbe = new(0.36f, 0.17f, 0.13f), Hell = new(0.90f, 0.90f, 0.87f), Orange = new(0.93f, 0.30f, 0.05f);
    private static readonly Dictionary<string, Modell> _fertig = new();

    public static Modell Modell(Riss r)
    {
        if (_fertig.TryGetValue(r.Id, out var alt)) return alt;
        bool gross = r.L > 300;
        var m = new Modell
        {
            Id = r.Id, Name = r.Name, Klasse = Klasse.Gross, Vorn = Modelle.Modell.PlusXVorn, Grenzen = gross ? (330, 1100) : (210, 700), Kleinst = gross ? (0.9f, 7f) : (0.6f, 4.5f),
            Farben = gross ? new[] { new Color(0.20f, 0.29f, 0.34f), Farben.Weiss, Hell } : new[] { new Color(0.10f, 0.48f, 0.46f), new Color(0.17f, 0.30f, 0.32f), Hell },
        };
        m.Mit("rumpf", null, Vector3.Zero, s => Rumpf(r, s));
        m.Mit("vorschiff", "rumpf", new Vector3(r.VorX, r.D, 0), s => Vorschiff(r, s));
        m.Mit("heck", "rumpf", new Vector3(-r.L / 2 + 4, r.D, 0), s => Heck(r, s));
        m.Mit("deckshaus", "rumpf", new Vector3(r.Haus, r.D, 0), s => Deckshaus(r, s));
        m.Mit("maschinenhaus", "rumpf", new Vector3(r.Kamin, r.D, 0), s => Maschinenhaus(r, s));
        m.Mit("laschbruecken", "rumpf", new Vector3(0, r.D, 0), s => Laschbruecken(r, s));
        for (int i = 0; i < r.Felder.Length; i++) foreach (int s in PM)
        {
            int q = s, k = r.Felder.Length - 1 - i; // Feld 1 liegt vorn
            m.Mit($"luke_{i + 1:00}_{(s < 0 ? "l" : "r")}", "rumpf", new Vector3(r.Felder[k], r.D + r.Luke - 0.75f, s * r.B * 0.25f), t => Luke(r, k, t));
        }
        m.Mit("radar", "deckshaus", new Vector3(0.6f, r.Oben - r.D - 0.45f, 0), s => { var w = new Werkstueck { Farbe = Hell }; w.Quader(-0.22f, 0.22f, -0.15f, 0.25f, gross ? -3.6f : -1.9f, gross ? 3.6f : 1.9f, 0.04f); return w; });
        float hb = Halb(r, r.L / 2 - r.L * 0.055f, r.D + r.Back * 0.9f), hh = Halb(r, -r.L / 2 + 3, r.D);
        m.Paar("festmachen_bug", "vorschiff", new Vector3(r.L / 2 - r.L * 0.055f - r.VorX, r.Back - 0.9f, hb - 0.15f)).Paar("festmachen_heck", "heck", new Vector3(-1, 0.55f, hh - 0.15f));
        m.Punkt("ladepunkt", "rumpf", new Vector3(r.Felder[r.Felder.Length / 2], r.D + r.Luke, 0)).Punkt("wasserlinie", "rumpf", new Vector3(0, r.T, 0));
        m.Paar("lampe_vorn", "deckshaus", new Vector3(0, r.Decks * 2.8f + 3.2f, r.B / 2 - 0.4f)).Punkt("lampe_hinten", "heck", new Vector3(-3.6f, 2.6f, 0)).Punkt("lampe_topp", "vorschiff", new Vector3((r.L / 2 - r.VorX) * 0.35f, r.Back + (gross ? 12.5f : 8.5f), 0));
        return _fertig[r.Id] = m;
    }

    // ---------------------------------------------------------------- Rumpf

    private static float Weich(float a, float b, float x) { float t = Mathf.Clamp((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t); }
    private static float Auf(Riss r, float y) => Mathf.Clamp((y - r.T) / (r.D + r.Back * 0.6f - r.T), 0, 1);
    private static float Steven(Riss r, float y) { float u = Auf(r, y), k = Mathf.Clamp(1 - y / (0.22f * r.T), 0, 1); return r.L / 2 - r.Rake * Mathf.Pow(1 - u, 1.5f) - k * k * 0.03f * r.L; }
    private static float Hinten(Riss r, float y) => -r.L / 2 + 0.05f + 0.055f * r.L * (1 - Weich(0.40f * r.T, 0.78f * r.T, y));
    /// <summary>Halbe Breite des Rumpfs an der Stelle x in der Höhe y.</summary>
    public static float Halb(Riss r, float x, float y)
    {
        float b = r.B / 2 - 0.035f; if (y < r.Kimm) b -= r.Kimm - Mathf.Sqrt(Mathf.Max(0, r.Kimm * r.Kimm - (r.Kimm - y) * (r.Kimm - y)));
        float u = Auf(r, y), vorn = Mathf.Clamp((Steven(r, y) - x) / (r.L * Mathf.Lerp(0.27f, 0.135f, Mathf.Pow(u, 0.7f))), 0, 1);
        b *= Mathf.Pow(Mathf.Sin(Mathf.Pi / 2 * vorn), Mathf.Lerp(1.05f, r.Bugfuelle, u));
        float spiegel = Weich(0.58f * r.T, 1.12f * r.T, y) * 0.90f, hinten = Mathf.Clamp((x - Hinten(r, y)) / (r.L * Mathf.Lerp(0.33f, 0.13f, Weich(0.2f * r.T, 1.1f * r.T, y))), 0, 1);
        b *= spiegel + (1 - spiegel) * Mathf.Sin(Mathf.Pi / 2 * hinten);
        // Über Wasser ist die Kante zum Spiegel gerundet
        float R = (r.L > 300 ? 1.9f : 1.1f) * Weich(0.85f * r.T, 1.15f * r.T, y), d = x - Hinten(r, y);
        if (R > 0.01f && d < R && b > R) { float e = R - Mathf.Clamp(d, 0, R); b -= R - Mathf.Sqrt(R * R - e * e); }
        return b;
    }
    private static readonly float[] KlueseBug = { 0.20f, 0.36f, 0.54f, 0.74f }, KlueseHeck = { 1.4f, 3.4f, 6.2f, 9.0f };
    /// <summary>Klüse Nummer i am Bug oder Heck, im Raum des Schiffs. Durch sie laufen die Festmacher.</summary>
    public static Vector3 Kluese(Riss r, bool bug, int i, int s)
    {
        float x = bug ? r.L / 2 - KlueseBug[i] * (r.L / 2 - r.VorX) : -r.L / 2 + KlueseHeck[i] * (r.L > 300 ? 1.6f : 1), y = bug ? r.D + r.Back - 0.62f : r.D - 1.35f;
        return new Vector3(x, y, s * Halb(r, x, y));
    }
    /// <summary>Lage auf der Bordwand: x nach rechts gelesen, y die Wand hinauf, z hinaus.</summary>
    private static Transform3D Wand(Riss r, float x, float y, int s, float ueber = 0.03f)
    {
        var rechts = (new Vector3(1, 0, s * (Halb(r, x + 0.3f, y) - Halb(r, x - 0.3f, y)) / 0.6f) * s).Normalized();
        var hoch = new Vector3(0, 1, s * (Halb(r, x, y + 0.3f) - Halb(r, x, y - 0.3f)) / 0.6f); hoch = (hoch - rechts * hoch.Dot(rechts)).Normalized();
        var hinaus = rechts.Cross(hoch);
        return new(new Basis(rechts, hoch, hinaus), new Vector3(x, y, s * Halb(r, x, y)) + hinaus * ueber);
    }
    /// <summary>Schrift, die Buchstabe für Buchstabe der Bordwand folgt. Der Feeder trägt keinen Namen, bis Leon einen gewählt hat.</summary>
    private static void Bordschrift(Werkstueck w, Riss r, string text, float x, float y, float hoehe, int s)
    {
        float B(char c) => hoehe * (c switch { 'I' or '1' => 0.42f, '-' or ' ' => 0.48f, 'M' or 'W' => 1.0f, _ => 0.78f });
        float weg = -text.Sum(B) / 2;
        foreach (char c in text) { if (c != ' ') w.Schrift(c.ToString(), Wand(r, x + s * (weg + B(c) / 2), y, s), hoehe, Farben.Weiss); weg += B(c); }
    }
    /// <summary>Ein Feld auf der Bordwand zwischen zwei Längen und zwei Höhen.</summary>
    private static void Feld(Werkstueck w, Riss r, float x0, float x1, float y0, float y1, int s, float ueber)
    {
        Vector3 P(float x, float y) => new(x, y, s * (Halb(r, x, y) + ueber));
        w.Platte(P(x0, y0), P(x1, y0), P(x1, y1), P(x0, y1), new Vector3((x0 + x1) / 2, (y0 + y1) / 2, 0));
    }
    public static float Bord(Riss r, float x) => r.D + r.Back * Weich(r.VorX - 1.5f, r.VorX + 0.5f, x);

    private static Werkstueck Rumpf(Riss r, int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.42f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        // Teilung längs: an den Enden dicht, am Sprung zur Back genau
        int n = nah ? 58 : mittel ? 30 : 13;
        var teil = Enumerable.Range(0, n + 1).Select(i => { float t = (float)i / n * 2 - 1; return 0.5f + 0.5f * (0.45f * t + 0.55f * Mathf.Sign(t) * (1 - Mathf.Pow(1 - Mathf.Abs(t), 2.6f))); }).ToList();
        foreach (float x in new[] { r.VorX - 1.5f, r.VorX + 0.5f }) teil.Add((x - Hinten(r, r.D)) / (Steven(r, r.D) - Hinten(r, r.D)));
        if (mittel) teil.AddRange(nah ? new[] { 0.9995f, 0.9984f, 0.9966f } : new[] { 0.9985f }); // der Steven wird vorn rund
        if (mittel) teil.AddRange((nah ? new[] { 0.10f, 0.35f, 0.75f, 1.25f, 1.95f } : new[] { 0.4f, 1.9f }).Select(q => q * (r.L > 300 ? 1 : 0.58f) / r.L)); // die runde Kante am Heck
        teil.Sort();
        float rot = r.T + (r.L > 300 ? 0.9f : 0.5f);
        float[] unten = nah ? new[] { 0, 0.05f, 0.14f, 0.28f, 0.45f, 0.62f, 0.80f, 1 } : mittel ? new[] { 0, 0.10f, 0.35f, 0.7f, 1 } : new[] { 0, 0.3f, 1 };
        float[] oben = nah ? new[] { 0, 0.18f, 0.36f, 0.54f, 0.72f, 0.88f, 1 } : mittel ? new[] { 0, 0.35f, 0.7f, 1 } : new[] { 0, 1f };
        Vector3 P(float t, float y, int s) { float x = Mathf.Lerp(Hinten(r, y), Steven(r, y), t); return new(x, y, s * Halb(r, x, y)); }
        float h0 = Hinten(r, r.D), h1 = Steven(r, r.D); // der Sprung zur Back liegt auf einer festen Spalte, sonst franst er aus
        Vector3 O(float t, float h, int s) => P(t, Mathf.Lerp(rot, Bord(r, Mathf.Lerp(h0, h1, t)), h), s);
        w.Miss("Haut", () =>
        {
            foreach (int s in PM)
            {
                var u = new Vector3[teil.Count, unten.Length]; var o = new Vector3[teil.Count, oben.Length];
                for (int i = 0; i < teil.Count; i++) { for (int j = 0; j < unten.Length; j++) u[i, j] = P(teil[i], unten[j] * rot, s); for (int j = 0; j < oben.Length; j++) o[i, j] = O(teil[i], oben[j], s); }
                using (w.Aus(Rot, Stoff.Lack, 0.7f)) w.Gewebe(u, p => new Vector3(p.X * 0.9f, Mathf.Max(p.Y, r.Kimm), 0));
                using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.45f)) w.Gewebe(o, p => new Vector3(p.X * 0.9f, p.Y, 0));
            }
            // Spiegel hinten und Boden
            using (w.Aus(Rot, Stoff.Lack, 0.7f))
            {
                for (int j = 0; j + 1 < unten.Length; j++) w.Platte(P(0, unten[j] * rot, -1), P(0, unten[j] * rot, 1), P(0, unten[j + 1] * rot, 1), P(0, unten[j + 1] * rot, -1), new Vector3(0, r.T * 2, 0));
                for (int i = 0; i + 1 < teil.Count; i++) w.Platte(P(teil[i], 0, -1), P(teil[i + 1], 0, -1), P(teil[i + 1], 0, 1), P(teil[i], 0, 1), new Vector3(0, 10, 0));
            }
            using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.45f)) for (int j = 0; j + 1 < oben.Length; j++) w.Platte(O(0, oben[j], -1), O(0, oben[j], 1), O(0, oben[j + 1], 1), O(0, oben[j + 1], -1), new Vector3(0, r.T, 0));
        });
        // ---- Deck, auf der Back 1,2 m unter der Kante, damit ein Schanzkleid stehen bleibt
        using (w.Aus(Decksfarbe, Stoff.Lack, 0.7f))
            for (int i = 0; i + 1 < teil.Count; i++)
            {
                Vector3 K(int k, int s) { var p = O(teil[k], 1, s); float tief = 1.2f * Weich(r.VorX - 1.5f, r.VorX + 0.5f, Mathf.Lerp(h0, h1, teil[k])); return new Vector3(p.X, p.Y - tief, s * Mathf.Max(0, Halb(r, p.X, p.Y - tief) - 0.02f)); }
                w.Platte(K(i, -1), K(i + 1, -1), K(i + 1, 1), K(i, 1), new Vector3(0, 0, 0));
            }
        if (mittel) using (w.Aus(Hell, Stoff.Lack, 0.4f))
            foreach (int s in PM)
            {
                var v = teil.Select(t => O(t, 1, s)).Where(p => p.X > r.VorX - 0.2f).ToArray();
                for (int i = 0; i + 1 < v.Length; i++) { Vector3 a = v[i], b = v[i + 1], t = Vector3.Down * 1.25f, e = new(0, 0, -s * 0.12f); w.Platte(a + e, b + e, b + e + t, a + e + t, (a + b) / 2 + new Vector3(0, 0, s * 20)); if (nah) using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.45f)) w.Platte(a, b, b + e, a + e, a + Vector3.Down * 5); }
            }
        using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.5f)) { float hb = Halb(r, -r.L / 2 + 0.3f, r.D) - 0.1f; w.Quader(-r.L / 2, -r.L / 2 + 0.4f, r.D - 0.45f, r.D + 0.05f, -hb, hb, 0); } // Leiste am Heck
        // ---- Wulst, Schraube, Ruder
        using (w.Aus(Rot, Stoff.Lack, 0.6f))
        {
            float ry = r.T * 0.29f, xb = Steven(r, r.T * 0.5f);
            using (w.Bei(new Transform3D(new Basis(Vector3.Forward, Mathf.Pi / 2), new Vector3(xb - 2, r.T * 0.42f, 0)))) w.Drehteil(Enumerable.Range(0, nah ? 9 : mittel ? 6 : 3).Select(i => { float t = (float)i / ((nah ? 9 : mittel ? 6 : 3) - 1); return new Vector2(ry * 0.72f * Mathf.Sqrt(Mathf.Max(0, 1 - t * t)), -r.L * 0.03f + t * (r.L * 0.03f + r.Rake + 1.2f)); }).Reverse().ToArray(), nah ? 16 : mittel ? 10 : 6, 60);
            if (mittel) w.Quader(-r.L / 2 + 1.0f, -r.L / 2 + 0.022f * r.L, 0.10f * r.T, 0.74f * r.T, -0.35f, 0.35f, 0.1f);
        }
        if (mittel) using (w.Aus(new Color(0.62f, 0.47f, 0.24f), Stoff.Stahl, 0.2f))
        {
            var nabe = new Vector3(-r.L / 2 + 0.036f * r.L, 0.33f * r.T, 0);
            w.Rohr(nabe + Vector3.Right * -1, nabe + Vector3.Right * 7, 0.8f, 10);
            for (int i = 0; i < 5; i++) { float a = Mathf.Tau * i / 5; w.Traeger(nabe, nabe + new Vector3(0, Mathf.Cos(a), Mathf.Sin(a)) * 0.29f * r.T, 1.4f, 0.12f, 0, new Vector3(1, 0.4f * Mathf.Sin(a), -0.4f * Mathf.Cos(a)).Normalized(), 0.9f, 0.05f); }
        }
        // ---- Scheuerleiste, Anker, Tiefgangsmarken
        if (mittel) foreach (int s in PM)
        {
            // Anker in seiner Tasche, hoch unter der Back
            using var _ = w.Bei(Wand(r, r.L / 2 - (r.L > 300 ? 0.050f : 0.074f) * r.L, r.D - (r.L > 300 ? 2.6f : 0.2f), s, 0.05f)); var anker = Vector3.Zero;
            { float t = r.L > 300 ? 2.6f : 1.75f; using (w.Aus(new Color(0.10f, 0.105f, 0.11f), Stoff.Lack, 0.9f)) foreach (int q in PM) { w.Quader(q * t * 0.90f, q * t, -t * 1.05f, t * 1.05f, -0.4f, 0.09f, 0.03f); w.Quader(-t, t, q * t * 0.96f, q * t * 1.05f, -0.4f, 0.09f, 0.03f); } using (w.Aus(Farben.Schwarz, Stoff.Lack, 0.9f)) w.Viereck(new(-t * 0.88f, -t * 0.95f, 0.02f), new(t * 0.88f, -t * 0.95f, 0.02f), new(t * 0.88f, t * 0.95f, 0.02f), new(-t * 0.88f, t * 0.95f, 0.02f), Vector3.Back); }
            anker.Z = 0.14f;
            using (w.Aus(new Color(0.20f, 0.185f, 0.175f), Stoff.Stahl, 0.6f)) { float g = r.L > 300 ? 2.1f : 1.4f; w.Traeger(anker + Vector3.Up * g * 0.9f, anker + Vector3.Down * g * 0.7f, 0.28f * g, 0.3f, 0.02f); w.Traeger(anker + new Vector3(-g * 0.8f, -g * 0.5f, 0), anker + new Vector3(g * 0.8f, -g * 0.5f, 0), 0.5f * g, 0.35f, 0.04f); foreach (int q in PM) w.Traeger(anker + new Vector3(q * g * 0.7f, -g * 0.6f, 0), anker + new Vector3(q * g * 0.62f, g * 0.45f, 0.05f), 0.34f * g, 0.22f, 0.02f, null, 0.08f, 0.1f); }
        }
        if (nah) foreach (int s in PM)
        {
            bool gross = r.L > 300; float mitte = r.VorX - (gross ? 92 : 22), hinten = -r.L * 0.33f;
            // Tiefgangsmarken an Bug, Mitte und Heck
            foreach (float x in new[] { -r.L * 0.44f, gross ? 0f : r.L * 0.115f, r.L * (gross ? 0.27f : 0.355f) }) for (int k = 0; k < (gross ? 12 : 7); k++) { float y = Mathf.Ceil(rot + 0.3f) + k; if (y > r.D - 1.6f) break; w.Schrift($"{y:0}", Wand(r, x, y, s), gross ? 0.60f : 0.45f, Farben.Weiss); }
            // Druckstellen für Schlepper
            foreach (float x in new[] { hinten, mitte }) using (w.Aus(Farben.Weiss, Stoff.Lack, 0.5f)) { using var _ = w.Bei(Wand(r, x, rot + (gross ? 4.2f : 2.0f), s, 0.028f)); float g = gross ? 1.5f : 0.8f; w.Schrift("TUG", new Transform3D(Basis.Identity, new Vector3(0, g * 0.55f, 0)), g * 0.8f, Farben.Weiss); w.Viereck(new(-g * 0.18f, -g * 0.1f, 0), new(g * 0.18f, -g * 0.1f, 0), new(g * 0.18f, -g * 0.7f, 0), new(-g * 0.18f, -g * 0.7f, 0), Vector3.Back); w.Viereck(new(-g * 0.55f, -g * 0.7f, 0), new(g * 0.55f, -g * 0.7f, 0), new(0, -g * 1.3f, 0), new(0, -g * 1.3f, 0), Vector3.Back); }
            // Plattenstöße, Speigatten und die Laufspuren darunter
            using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 1.5f, 1))
            {
                for (float x = hinten; x < mitte; x += gross ? 26.3f : 18.7f) Feld(w, r, x - 0.035f, x + 0.035f, rot + 0.05f, r.D - 0.1f, s, 0.014f);
                foreach (float t in new[] { 0.36f, 0.70f }) { float y = Mathf.Lerp(rot, r.D, t); for (float x = hinten; x < mitte - 5; x += (mitte - hinten) / 6) Feld(w, r, x, x + (mitte - hinten) / 6, y - 0.03f, y + 0.03f, s, 0.012f); }
                for (float x = hinten + 5; x < mitte; x += 13.15f) { float lang = 2.2f + 1.7f * Mathf.Sin(x * 3.7f); Feld(w, r, x - 0.16f, x + 0.16f, r.D - 1.0f - lang * (gross ? 2 : 1), r.D - 1.0f, s, 0.018f); }
            }
            using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.5f)) for (float x = hinten + 5; x < mitte; x += 13.15f) Feld(w, r, x - 0.28f, x + 0.28f, r.D - 1.0f, r.D - 0.72f, s, 0.022f);
            // Lotsenpforte mit Rahmen
            { float x = r.Haus - r.HausLang * 0.9f, y = Mathf.Lerp(rot, r.D, 0.34f); using (w.Aus(Farben.Gelb, Stoff.Lack, 0.5f)) Feld(w, r, x - 1.15f, x + 1.15f, y - 0.12f, y + 2.35f, s, 0.016f); using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.8f)) Feld(w, r, x - 1.0f, x + 1.0f, y, y + 2.2f, s, 0.024f); }
        }
        if (mittel) foreach (int s in PM) for (int i = 0; i < 4; i++) foreach (bool bug in new[] { true, false }) // Klüsen
        {
            var p = Kluese(r, bug, i, s); float g = r.L > 300 ? 1.25f : 1; int ecken = nah ? 12 : 6;
            var hin = Wand(r, p.X, p.Y, s, 0).Basis.Z;
            using (w.Aus(Hell, Stoff.Lack, 0.5f)) w.Rohr(p - hin * 0.30f, p + hin * 0.02f, 0.42f * g, ecken);
            using (w.Aus(Farben.Schwarz, Stoff.Lack, 0.5f)) w.Rohr(p - hin * 0.32f, p + hin * 0.032f, 0.29f * g, ecken);
        }
        if (nah) foreach (int s in PM) // Reling an der Bordwand
            using (w.Aus(Hell, Stoff.Lack, 0.3f))
            {
                float von = -r.L * 0.36f, bis = r.VorX - 2.0f;
                int teile = r.L > 300 ? 28 : 14; w.Gelaender(Enumerable.Range(0, teile + 1).Select(i => { float x = Mathf.Lerp(von, bis, (float)i / teile); return new Vector3(x, r.D, s * (Mathf.Min(r.B / 2, Halb(r, x, r.D)) - 0.12f)); }).ToArray(), 1.1f, r.L > 300 ? 5.2f : 2.6f, 0.03f, false, 3);
            }
        return w;
    }

    // ---------------------------------------------------------------- Luken und Laschbrücken

    private static float LukenHalb(Riss r, int feld) { float x = r.Felder[feld]; return Mathf.Min(r.B / 2 - 0.35f, Mathf.Min(Halb(r, x - 6.2f, r.D), Halb(r, x + 6.2f, r.D)) - 0.35f); }
    /// <summary>Wie viele Container nebeneinander auf ein Feld passen.</summary>
    public static int Breit(Riss r, int feld) => Mathf.Min(r.Reihen, Mathf.FloorToInt(LukenHalb(r, feld) * 2 / 2.52f));

    private static Werkstueck Luke(Riss r, int feld, int stufe)
    {
        var w = new Werkstueck { Farbe = new Color(0.34f, 0.19f, 0.15f), Schmutz = 0.75f };
        float b = LukenHalb(r, feld), q = r.B * 0.25f, a = b - q; // Ursprung in der Mitte der halben Breite
        void Deckel(float z0, float z1) => w.Quader(-6.25f, 6.25f, 0, 0.75f, z0, z1, stufe == 0 ? 0.05f : 0);
        // Beide Hälften sind gespiegelt gleich, deshalb rechnet das Teil um seine eigene Mitte
        Deckel(-Mathf.Min(q - 0.05f, Mathf.Max(a, 0.5f)), Mathf.Min(q - 0.05f, Mathf.Max(a, 0.5f)));
        if (stufe == 0) using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f)) foreach (int x in PM) for (float z = -q + 1.3f; z < Mathf.Min(a, q - 0.5f); z += 2.52f) w.Quader(new Vector3(x * 6.0f, 0.78f, z), new Vector3(0.34f, 0.08f, 0.5f), 0);
        return w;
    }

    private static Werkstueck Laschbruecken(Riss r, int stufe)
    {
        var w = new Werkstueck { Farbe = new Color(0.44f, 0.23f, 0.17f), Schmutz = 0.6f };
        bool nah = stufe == 0, mittel = stufe <= 1, gross = r.L > 300;
        float hoch = gross ? r.Luke + 5.6f : r.Luke + 2.9f, k = r.Luke - 0.75f;
        for (int i = 0; i < r.Felder.Length; i++)
        {
            float x = r.Felder[i], b = LukenHalb(r, i);
            // Lukensüll, zurückgesetzt, dazu Pfosten unter der äußeren Reihe
            w.Quader(x - 5.9f, x + 5.9f, 0, k, -b + 2.55f, b - 2.55f, 0);
            if (nah) foreach (int s in PM) foreach (float d in new[] { -5.9f, 0f, 5.9f }) w.Quader(x + d - 0.18f, x + d + 0.18f, 0, k, s * (b - 0.45f), s * (b - 0.08f), 0);
            // Brücke hinter dem Feld, vor dem ersten auch davor
            if (!mittel) continue;
            bool davor = i + 1 < r.Felder.Length && Mathf.Abs(r.Felder[i + 1] - x) > 15 || i == r.Felder.Length - 1;
            foreach (float bx in davor ? new[] { x - (gross ? 6.57f : 7.0f), x + (gross ? 6.45f : 6.8f) } : new[] { x - (gross ? 6.57f : 7.0f) })
            {
                if (bx < -r.L / 2 + 1) continue;
                int n = Mathf.Max(2, Mathf.RoundToInt(2 * b / (nah ? 5.04f : 10f)));
                for (int j = 0; j <= n; j++) { float z = Mathf.Lerp(-b + 0.1f, b - 0.1f, (float)j / n); w.Quader(bx - 0.14f, bx + 0.14f, 0, hoch, z - 0.16f, z + 0.16f, 0); }
                // Das Geländer der obersten Bühne steht auf eigenen Pfosten, die großen enden darunter
                if (nah) using (w.Aus(Farben.Gelb, Stoff.Lack, 0.3f)) for (int j = 0; j <= n; j++) { float z = Mathf.Lerp(-b + 0.03f, b - 0.03f, (float)j / n), y0 = r.Luke + (gross ? 5.4f : 2.7f); w.Quader(bx - 0.03f, bx + 0.03f, y0, y0 + 1.05f, z - 0.03f, z + 0.03f, 0); }
                foreach (float y in gross ? new[] { r.Luke + 0.1f, r.Luke + 2.75f, r.Luke + 5.4f } : new[] { r.Luke + 0.1f, r.Luke + 2.7f })
                {
                    w.Quader(bx - 0.30f, bx + 0.30f, y - 0.10f, y, -b, b, 0);
                    if (nah) using (w.Aus(Farben.Gelb, Stoff.Lack, 0.3f)) w.Quader(bx - 0.02f, bx + 0.02f, y + 1.0f, y + 1.05f, -b, b, 0);
                }
            }
        }
        return w;
    }

    // ---------------------------------------------------------------- Aufbauten

    /// <summary>Fensterreihe auf einer Wand. „nach“ zeigt aus der Wand heraus.</summary>
    private static void Fenster(Werkstueck w, Vector3 mitte, Vector3 entlang, Vector3 nach, float lang, int anzahl, float breit, float hoch, int saat, bool glas = false)
    {
        for (int i = 0; i < anzahl; i++)
        {
            var m = mitte + entlang * ((i + 0.5f) / anzahl - 0.5f) * lang + nach * 0.03f; var a = entlang * breit / 2; var h = Vector3.Up * hoch / 2;
            bool hell = !glas && (i * 7 + saat * 13) % 5 == 0;
            using (w.Aus(hell ? new Color(0.62f, 0.50f, 0.34f) : new Color(0.075f, 0.10f, 0.12f), hell ? Stoff.Leuchte : Stoff.Kunststoff, 0, hell ? 0.10f : 1)) w.Viereck(m - a - h, m + a - h, m + a + h, m - a + h, nach);
        }
    }

    private static Werkstueck Deckshaus(Riss r, int stufe)
    {
        var w = new Werkstueck { Farbe = Werkstueck.Wahl(3), Schmutz = 0.32f };
        bool nah = stufe == 0, mittel = stufe <= 1, gross = r.L > 300;
        float l = r.HausLang / 2, b = r.HausBreit / 2, h = 2.8f, top = r.Decks * h, bw = r.B / 2, f = nah ? 0.12f : 0;
        // ---- Unten breit bis an die Bordwand, darüber der Turm
        float sockel = h * (gross ? 2 : 1);
        w.Quader(-l, l, 0, sockel, -bw + 0.4f, bw - 0.4f, f);
        w.Quader(-l + 0.3f, l - 0.3f, sockel, top, -b, b, f);
        for (int d = 0; d < r.Decks; d++)
        {
            float y = d * h; bool breit = y < sockel - 0.1f; float hb = breit ? bw - 0.4f : b, hl = breit ? l : l - 0.3f;
            if (mittel && d > 0) w.Quader(-hl - 0.35f, hl + 0.35f, y - 0.07f, y + 0.07f, -(breit ? bw : b + 1.1f), breit ? bw : b + 1.1f, 0);
            if (!mittel) continue;
            int n = Mathf.RoundToInt(hb * 2 / (nah ? 1.75f : 3.5f));
            foreach (int s in PM)
            {
                Fenster(w, new Vector3(s * hl, y + 1.55f, 0), Vector3.Back, Vector3.Right * s, hb * 2 - 1, n, 0.75f, 0.85f, d + s);
                Fenster(w, new Vector3(0, y + 1.55f, s * hb), Vector3.Right, Vector3.Back * s, hl * 2 - 1.5f, nah ? 5 : 3, 0.75f, 0.85f, d * 3 + s);
                if (nah && !breit) { using (w.Aus(Hell, Stoff.Lack, 0.2f)) w.Gelaender(new Vector3[] { new(-hl - 0.3f, y, s * (b + 1.05f)), new(hl + 0.3f, y, s * (b + 1.05f)) }, 1.05f, 2.5f, 0.025f, false, 3); }
            }
            if (nah && d >= 1 && !breit) // Außentreppen achtern, im Wechsel
                foreach (int s in PM) { float z0 = s * (b - 3.6f), z1 = s * (b - 0.6f); if (d % 2 == 0) (z0, z1) = (z1, z0); using (w.Aus(Hell, Stoff.Lack, 0.3f)) { w.Traeger(new(-hl - 0.75f, y, z0), new(-hl - 0.75f, y + h, z1), 0.8f, 0.10f, 0, Vector3.Up); w.Rohr(new(-hl - 1.12f, y + 1, z0), new(-hl - 1.12f, y + h + 1, z1), 0.025f, 3); } w.Quader(-hl - 1.2f, -hl, y - 0.06f, y + 0.06f, s * (b - 4.4f), s * b, 0); }
        }
        // ---- Brücke mit Nocken über die volle Breite
        float by = top, bl = l + 0.4f;
        w.Miss("Bruecke", () =>
        {
            w.Quader(-bl, bl, by, by + 0.35f, -bw, bw, f);
            w.Quader(-bl + 0.6f, bl - 0.25f, by + 0.35f, by + 1.35f, -b - 2, b + 2, f);
            foreach (int s in PM) w.Quader(bl - 3.6f, bl - 0.25f, by + 0.35f, by + 1.35f, s * (b + 2), s * bw, 0);
            using (w.Aus(new Color(0.06f, 0.085f, 0.10f), Stoff.Kunststoff, 0)) { w.Quader(-bl + 0.8f, bl - 0.15f, by + 1.35f, by + 2.55f, -b - 1.9f, b + 1.9f, 0); foreach (int s in PM) w.Quader(bl - 3.4f, bl - 0.35f, by + 1.35f, by + 2.55f, s * (b + 1.9f), s * (bw - 0.1f), 0); }
            w.Quader(-bl + 0.3f, bl + 0.15f, by + 2.55f, by + 3.0f, -b - 2.3f, b + 2.3f, f); foreach (int s in PM) w.Quader(bl - 3.8f, bl + 0.05f, by + 2.55f, by + 2.85f, s * (b + 2.2f), s * bw, 0);
            if (!mittel) return;
            int n = Mathf.RoundToInt(bw * 2 / (nah ? 1.9f : 3.8f));
            for (int i = 0; i <= n; i++) { float z = Mathf.Lerp(-bw + 0.2f, bw - 0.2f, (float)i / n), x = Mathf.Abs(z) < b + 1.9f ? bl - 0.15f : bl - 0.35f; w.Quader(x - 0.02f, x + 0.07f, by + 1.3f, by + 2.6f, z - 0.07f, z + 0.07f, 0); }
            foreach (int s in PM)
            {
                w.Traeger(new(bl - 1.8f, by - 2.8f, s * (b + 0.2f)), new(bl - 1.8f, by + 0.05f, s * (bw - 2.0f)), 0.35f, 0.35f, 0.02f);
                Leuchte(w, new Vector3(bl - 0.5f, by + 3.2f, s * (bw - 0.4f)), new Vector3(0.4f, 0.4f, 0.4f), s < 0 ? Farben.LichtRot : new Color(0.1f, 0.9f, 0.35f), 0.4f);
                if (nah) using (w.Aus(Hell, Stoff.Lack, 0.2f)) w.Gelaender(new Vector3[] { new(-bl + 0.5f, by + 3.0f, s * (b + 2.1f)), new(bl, by + 3.0f, s * (b + 2.1f)), new(bl, by + 3.0f, 0) }, 1.05f, 2.2f, 0.028f, false, 4);
            }
        });
        // ---- Mast, Radarbalken als eigenes Teil, Funkkuppeln
        float mast = r.Oben - r.D;
        w.Traeger(new(0, by + 2.9f, 0), new(0, mast, 0), 1.1f, 1.1f, mittel ? 0.05f : 0, Vector3.Right, 0.5f, 0.5f);
        if (!mittel) w.Quader(-0.2f, 0.2f, mast - 8, mast, -0.2f, 0.2f, 0);
        if (mittel)
        {
            float my = Mathf.Lerp(by + 3, mast, 0.55f);
            w.Quader(-0.9f, 1.2f, my, my + 0.12f, -2.2f, 2.2f, 0); w.Quader(-0.12f, 0.12f, my + 1.6f, my + 1.72f, -2.8f, 2.8f, 0);
            foreach (int s in PM) { w.Rohr(new(0, my + 1.7f, s * 2.6f), new(0, my + 3.1f, s * 2.6f), 0.05f, 4); using (w.Bei(new Transform3D(Basis.Identity, new Vector3(-2.2f, by + 3.0f, s * (b - 1.5f))))) w.Drehteil(new Vector2[] { new(0.35f, 0), new(0.35f, 1.0f), new(0.95f, 1.35f), new(1.0f, 1.9f), new(0.75f, 2.5f), new(0, 2.8f) }, nah ? 14 : 7, 60); }
            foreach (int s in PM) w.Scheinwerfer(new Vector3(bl, by + 3.3f, s * (b - 2)), new Vector3(1, -0.7f, 0), 0.6f, 0.45f, Farben.LichtKalt, 1);
            foreach (int s in PM) w.Scheinwerfer(new Vector3(-bl, by + 3.3f, s * (b - 2)), new Vector3(-1, -0.7f, 0), 0.6f, 0.45f, Farben.LichtKalt, 1);
        }
        // ---- Rettungsboote in ihren Davits
        foreach (int s in PM) Rettungsboot(w, new Vector3(0, sockel + 2.2f, s * Mathf.Min(b + 2.6f, bw - 1.6f)), Mathf.Min(r.HausLang - 2.5f, 10.5f), stufe, s);
        return w;
    }

    private static void Rettungsboot(Werkstueck w, Vector3 ort, float lang, int stufe, int s)
    {
        bool nah = stufe == 0, mittel = stufe <= 1;
        using (w.Aus(Orange, Stoff.Kunststoff, 0.25f))
        {
            if (!mittel) { w.Quader(ort, new Vector3(lang, 2.6f, 2.8f), 0); return; }
            int n = nah ? 10 : 5, k = nah ? 12 : 8;
            var p = new Vector3[n + 1, k + 1];
            for (int i = 0; i <= n; i++) for (int j = 0; j <= k; j++)
            {
                float t = (float)i / n * 2 - 1, a = Mathf.Tau * j / k, d = Mathf.Pow(Mathf.Max(0, 1 - Mathf.Pow(Mathf.Abs(t), 3.2f)), 0.55f);
                p[i, j] = ort + new Vector3(t * lang / 2, Mathf.Sin(a) * 1.35f * (Mathf.Sin(a) > 0 ? d : Mathf.Sqrt(d)), Mathf.Cos(a) * 1.4f * d);
            }
            w.Gewebe(p, q => new Vector3(q.X * 0.8f, ort.Y, ort.Z));
        }
        if (nah) Fenster(w, ort + new Vector3(0, 0.72f, s * 1.22f), Vector3.Right, Vector3.Back * s, lang * 0.6f, 5, 0.5f, 0.28f, 1, true);
        foreach (int x in PM)
        {
            var a = ort + new Vector3(x * lang * 0.36f, -2.1f, -s * 1.7f);
            w.Traeger(a, a + new Vector3(0, 4.0f, 0), 0.30f, 0.35f, 0); w.Traeger(a + new Vector3(0, 3.9f, 0), a + new Vector3(0, 4.4f, s * 2.0f), 0.28f, 0.28f, 0);
            w.Rohr(a + new Vector3(0, 4.3f, s * 1.75f), a + new Vector3(0, 3.0f, s * 1.75f), 0.05f, 4);
        }
    }

    private static Werkstueck Maschinenhaus(Riss r, int stufe)
    {
        var w = new Werkstueck { Farbe = Werkstueck.Wahl(3), Schmutz = 0.4f };
        bool nah = stufe == 0, mittel = stufe <= 1, gross = r.L > 300;
        float l = gross ? 6.4f : 2.8f, b = gross ? 9.5f : 5.0f, h = gross ? 31 : 19.5f, bw = r.B / 2;
        if (gross) w.Quader(-l - 0.6f, l + 0.6f, 0, 5.6f, -bw + 0.4f, bw - 0.4f, nah ? 0.12f : 0);
        w.Quader(-l, l, 0, h * 0.62f, -b, b, nah ? 0.12f : 0);
        // ---- Schornstein mit Farbband
        int n = nah ? 4 : mittel ? 2 : 1;
        (Vector3[], string[]) K(float y, float e = 0) => Ring(-l + 0.3f + e, l - 0.3f - e, b * 0.66f - e, y, l * 0.42f, l * 0.42f, n);
        float a0 = h * 0.62f, a1 = h * 0.70f, a2 = h * 0.86f;
        Haut(w, new[] { K(a0), K(a1) }, (_, _) => 0, 1, false, false);
        using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.35f)) Haut(w, new[] { K(a1), K(a2) }, (_, _) => 0, 1, false, false);
        Haut(w, new[] { K(a2), K(h * 0.95f) }, (_, _) => 0, 1, !mittel, false);
        using (w.Aus(Farben.Schwarz, Stoff.Lack, 0.5f)) Haut(w, new[] { K(h * 0.95f), K(h * 0.985f, 0.05f), K(h, 0.30f) }, (_, _) => 0, 1, true, false);
        if (mittel)
        {
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f)) foreach (var (x, z, q) in new[] { (0f, 0f, 0.75f), (-0.42f, -0.5f, 0.35f), (-0.42f, 0.5f, 0.35f), (0.45f, 0.45f, 0.3f), (0.45f, -0.45f, 0.3f) }) { float g = gross ? 1.5f : 0.8f; w.Rohr(new(x * l, h - 0.2f, z * b * 0.66f), new(x * l - 0.4f, h + 1.6f * g, z * b * 0.66f), q * g, nah ? 12 : 6); }
            foreach (int s in PM)
            {
                using (w.Aus(Farben.Schwarz, Stoff.Kunststoff, 0.4f)) for (int i = 0; i < (nah ? 3 : 1); i++) w.Quader(-l * 0.7f, l * 0.7f, h * (0.22f + i * 0.13f), h * (0.31f + i * 0.13f), s * b, s * (b + 0.05f), 0);
                if (nah) for (int i = 0; i < 3; i++) for (int k = 0; k < 5; k++) w.Quader(-l * 0.7f, l * 0.7f, h * (0.225f + i * 0.13f + k * 0.018f), h * (0.229f + i * 0.13f + k * 0.018f), s * (b + 0.05f), s * (b + 0.12f), 0);
                if (nah) using (w.Aus(Hell, Stoff.Lack, 0.2f)) w.Gelaender(new Vector3[] { new(-l, h * 0.62f, 0), new(-l, h * 0.62f, s * b), new(l, h * 0.62f, s * b), new(l, h * 0.62f, 0) }, 1.05f, 2.2f, 0.028f, false, 4);
                if (gross) { using (w.Aus(Hell, Stoff.Lack, 0.3f)) { w.Quader(-3.5f, 3.5f, 5.6f, 10.5f, s * 14, s * 21, nah ? 0.1f : 0); if (nah) w.Gelaender(new Vector3[] { new(-l, 5.6f, s * (bw - 0.6f)), new(l, 5.6f, s * (bw - 0.6f)) }, 1.05f, 2.2f, 0.028f, false, 4); } Fenster(w, new Vector3(0, 2.0f, s * (bw - 0.4f)), Vector3.Right, Vector3.Back * s, 11, 5, 0.8f, 0.8f, 2); }
            }
        }
        return w;
    }

    private static void Winde(Werkstueck w, Vector3 ort, bool nah, bool quer = false, float g = 1)
    {
        using var _ = w.Bei(new Transform3D(new Basis(Vector3.Up, quer ? Mathf.Pi / 2 : 0).Scaled(Vector3.One * g), ort));
        using (w.Aus(new Color(0.20f, 0.36f, 0.30f), Stoff.Lack, 0.5f))
        {
            w.Quader(-0.9f, 0.9f, 0, 0.25f, -1.9f, 1.9f, 0);
            foreach (float z in new[] { -1.7f, 0f, 1.7f }) w.Quader(-0.5f, 0.5f, 0.2f, 1.4f, z - 0.1f, z + 0.1f, 0.02f);
            w.Rohr(new(0, 1.0f, -1.6f), new(0, 1.0f, -0.1f), 0.55f, nah ? 12 : 6); w.Quader(-0.6f, 0.7f, 0.25f, 1.3f, 1.75f, 2.6f, 0.04f);
        }
        using (w.Aus(new Color(0.62f, 0.58f, 0.46f), Stoff.Seil, 0.2f)) w.Rohr(new(0, 1.0f, 0.12f), new(0, 1.0f, 1.58f), 0.50f, nah ? 12 : 6);
    }

    private static void Poller(Werkstueck w, Vector3 ort, bool nah) { using (w.Aus(Farben.Schwarz, Stoff.Lack, 0.5f)) { w.Quader(ort.X - 0.9f, ort.X + 0.9f, ort.Y, ort.Y + 0.12f, ort.Z - 0.35f, ort.Z + 0.35f, 0); foreach (int q in PM) { w.Rohr(ort + new Vector3(q * 0.55f, 0.1f, 0), ort + new Vector3(q * 0.55f, 0.95f, 0), 0.24f, nah ? 10 : 6); if (nah) w.Rohr(ort + new Vector3(q * 0.55f, 0.95f, 0), ort + new Vector3(q * 0.55f, 1.05f, 0), 0.31f, 10); } } }

    private static Werkstueck Vorschiff(Riss r, int stufe)
    {
        var w = new Werkstueck { Farbe = Hell, Schmutz = 0.5f };
        bool nah = stufe == 0, mittel = stufe <= 1, gross = r.L > 300;
        float deck = r.Back - 1.2f, lang = r.L / 2 - r.VorX;
        // ---- Wellenbrecher vor dem ersten Feld
        float hb = Halb(r, r.VorX + 2, r.D + r.Back) - 1.2f;
        using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.5f)) foreach (int s in PM) { w.Traeger(new(3.4f, deck + 1.7f, 0), new(1.0f, deck + 1.7f, s * hb), 0.15f, gross ? 4.4f : 3.4f, 0); }
        if (nah) using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.6f)) foreach (int s in PM) // Stützen vor und hinter dem Wellenbrecher, oben ein Flansch
        {
            float oben = deck + 1.7f + (gross ? 2.2f : 1.7f);
            for (float z = 1.2f; z < hb - 0.5f; z += 2.4f) { float x = Mathf.Lerp(3.4f, 1.0f, z / hb); w.Traeger(new(x + 1.35f, deck + 0.05f, s * z), new(x + 0.05f, oben - 0.4f, s * z), 0.08f, 0.22f, 0); w.Quader(x + 0.05f, x + 0.20f, deck, oben, s * z - 0.05f, s * z + 0.05f, 0); }
            w.Traeger(new(3.45f, oben, 0), new(1.05f, oben, s * hb), 0.36f, 0.10f, 0);
        }
        if (!mittel) return w;
        // ---- Mast mit Topplicht
        float mx = lang * 0.35f, mh = r.Back + (gross ? 12.5f : 8.5f);
        w.Traeger(new(mx, deck, 0), new(mx, mh, 0), 0.7f, 0.7f, 0.04f, Vector3.Right, 0.35f, 0.35f);
        foreach (int s in PM) w.Rohr(new(mx - 1.8f, deck, s * 1.6f), new(mx, mh * 0.6f, 0), 0.09f, nah ? 6 : 4);
        w.Quader(mx - 0.5f, mx + 0.6f, mh - 2.0f, mh - 1.9f, -1.3f, 1.3f, 0);
        Leuchte(w, new Vector3(mx, mh, 0), new Vector3(0.35f, 0.35f, 0.35f), Farben.LichtKalt, 1);
        foreach (int s in PM) w.Scheinwerfer(new Vector3(mx - 0.4f, mh - 1.7f, s * 1.0f), new Vector3(-0.6f, -1, 0), 0.6f, 0.45f, Farben.LichtKalt, 1);
        // ---- Ankerwinden, Verholwinden, Poller, Klüsen
        float g = gross ? 1.45f : 1.0f;
        foreach (int s in PM)
        {
            Winde(w, new Vector3(lang * 0.46f, deck, s * lang * 0.17f), nah, false, g);
            Winde(w, new Vector3(lang * 0.22f, deck, s * lang * 0.36f), nah, true, g * 0.85f);
            foreach (float t in new[] { 0.30f, 0.62f }) { float x = lang * t; Poller(w, new Vector3(x, deck, s * (Halb(r, r.VorX + x, r.D + deck) - 1.6f)), nah); }
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f)) { var a = new Vector3(lang * 0.46f + 0.6f, deck + 0.9f, s * lang * 0.17f - 0.9f * s); w.Rohr(a, new Vector3(lang * 0.62f, deck + 0.15f, s * lang * 0.13f), 0.13f * g, nah ? 6 : 4); w.Rohr(new(lang * 0.62f, deck, s * lang * 0.13f), new(lang * 0.62f, deck + 0.3f, s * lang * 0.13f), 0.55f * g, nah ? 12 : 6); }
        }
        return w;
    }

    private static Werkstueck Heck(Riss r, int stufe)
    {
        var w = new Werkstueck { Farbe = Hell, Schmutz = 0.5f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        if (!mittel) return w;
        float x0 = -3.8f, b = Halb(r, -r.L / 2 + 0.4f, r.D) - 0.2f;
        w.Gelaender(new Vector3[] { new(x0 + 5, 0, -b - 0.3f), new(x0, 0, -b), new(x0, 0, b), new(x0 + 5, 0, b + 0.3f) }, 1.1f, 2.4f, 0.03f, false, nah ? 4 : 3);
        w.Rohr(new(x0 + 0.2f, 0, 0), new(x0 + 0.2f, 5.6f, -0.0f), 0.06f, 5);
        Leuchte(w, new Vector3(x0 + 0.2f, 2.6f, 0), new Vector3(0.3f, 0.3f, 0.3f), Farben.LichtWarm, 0.8f);
        foreach (int s in PM) Poller(w, new Vector3(-0.2f, 0, s * (b - 1.4f)), nah);
        // Öffnungen des Festmacherdecks im Spiegel, mit Rahmen und Reling
        {
            bool gross = r.L > 300; float hoch = gross ? 2.5f : 1.5f, y1 = gross ? -1.5f : -1.0f, x = -4.0f;
            foreach (float z in gross ? new[] { -17.5f, 0f, 17.5f } : new[] { -9.2f, 9.2f })
            {
                float h = gross ? 6.2f : 1.9f;
                using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.2f)) w.Quader(x + 0.028f, x + 0.3f, y1 - hoch, y1, z - h, z + h, 0);
                using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.8f)) { foreach (int q in PM) w.Quader(x + 0.005f, x + 0.3f, y1 - hoch - 0.12f, y1 + 0.12f, z + q * h - 0.12f, z + q * h + 0.12f, 0); w.Quader(x + 0.005f, x + 0.3f, y1, y1 + 0.12f, z - h, z + h, 0); w.Quader(x + 0.005f, x + 0.3f, y1 - hoch - 0.12f, y1 - hoch, z - h, z + h, 0); }
                // Dahinter das Festmacherdeck: Winden, Spanten und eine Lampe, flach vor dem dunklen Grund
                if (nah)
                {
                    using (w.Aus(new Color(0.16f, 0.20f, 0.17f), Stoff.Matt, 0.4f)) foreach (float q in gross ? new[] { -0.62f, 0.05f, 0.60f } : new[] { 0.1f }) { w.Quader(x + 0.022f, x + 0.027f, y1 - hoch, y1 - hoch * 0.52f, z + q * h - 0.62f, z + q * h + 0.62f, 0); w.Quader(x + 0.020f, x + 0.026f, y1 - hoch, y1 - hoch * 0.38f, z + q * h - 0.20f, z + q * h - 0.08f, 0); w.Quader(x + 0.020f, x + 0.026f, y1 - hoch, y1 - hoch * 0.38f, z + q * h + 0.30f, z + q * h + 0.42f, 0); }
                    using (w.Aus(new Color(0.11f, 0.12f, 0.12f), Stoff.Matt, 0.4f)) for (float q = -0.9f; q < 1; q += gross ? 0.30f : 0.6f) w.Quader(x + 0.024f, x + 0.027f, y1 - hoch, y1, z + q * h - 0.07f, z + q * h + 0.07f, 0);
                    Leuchte(w, new Vector3(x + 0.02f, y1 - 0.28f, z + h * 0.35f), new Vector3(0.02f, 0.12f, 0.5f), Farben.LichtWarm, 0.5f);
                }
                if (nah) for (int i = 1; i < 4; i++) w.Quader(x + 0.012f, x + 0.045f, y1 - hoch + i * 0.35f, y1 - hoch + i * 0.35f + 0.04f, z - h, z + h, 0);
            }
            // Scheuerleiste und Plattenstöße auf dem Spiegel
            if (nah) using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.8f))
            {
                float rand = b - (gross ? 2.2f : 1.4f), tief = r.T + 1.6f - r.D;
                w.Quader(x, x + 0.1f, y1 - hoch - 0.75f, y1 - hoch - 0.50f, -rand, rand, 0.01f);
                for (int k = -3; k <= 3; k++) w.Quader(x + 0.022f, x + 0.1f, tief, y1 - hoch - 0.75f, k * rand / 3.3f - 0.05f, k * rand / 3.3f + 0.05f, 0);
                for (float q = tief + 2.4f; q < y1 - hoch - 1.6f; q += 2.6f) w.Quader(x + 0.026f, x + 0.1f, q - 0.04f, q + 0.04f, -rand, rand, 0);
            }
            if (nah && gross) foreach (int s in PM) for (int k = 0; k < 10; k++) w.Schrift($"{Mathf.Ceil(r.T + 1.2f) + k:0}", NachHinten(new Vector3(-3.985f, Mathf.Ceil(r.T + 1.2f) + k - r.D, s * 9.5f)), 0.60f, Farben.Weiss);
        }
        return w;
    }

    // ---------------------------------------------------------------- Ladung für die Szene

    /// <summary>Stellt Container auf die Luken. Verdeckte Container werden weggelassen, die Stapelhöhen schwanken wie nach ein paar Häfen.</summary>
    public static int Belade(Riss r, Containerlager lager, Transform3D schiff, int saat, Func<int, int, int> hoechstens, Func<Random, int>? wer = null)
    {
        var zufall = new Random(saat); int zahl = 0; var gesetzt = new List<(int F, int L, float Z, bool Frei, Containerlager.Typ Typ, int Firma, float Zufall, bool Um, float Y)>(); var stand = new Dictionary<(int, int), int>();
        for (int f = 0; f < r.Felder.Length; f++)
        {
            int n = Breit(r, f); var hoch = new int[n]; int lagen = Mathf.Max(1, r.Lage - zufall.Next(0, 2));
            for (int i = 0; i < n; i++) hoch[i] = Mathf.Clamp(Mathf.Min(lagen - (zufall.Next(6) == 0 ? 1 : 0) - (i is 0 || i == n - 1 ? zufall.Next(0, 2) : 0), hoechstens(f, i)), 0, 12);
            for (int i = 0; i < n; i++) stand[(f, Mathf.RoundToInt((i - (n - 1) / 2f) * 2))] = hoch[i];
            for (int i = 0; i < n; i++)
            {
                float y = r.D + r.Luke + 0.05f;
                for (int l = 0; l < hoch[i]; l++)
                {
                    bool frei = i == 0 || i == n - 1 || l >= hoch[i] - 1 || l >= hoch[i - 1] || l >= hoch[i + 1] || f == 0 || f == r.Felder.Length - 1 || Mathf.Abs(r.Felder[f] - r.Felder[Math.Max(0, f - 1)]) > 15 || Mathf.Abs(r.Felder[f] - r.Felder[Math.Min(r.Felder.Length - 1, f + 1)]) > 15 || l >= lagen - 2;
                    var typ = zufall.NextDouble() < 0.7 ? Containerlager.Typ.Hoch40 : Containerlager.Typ.Normal40;
                    int firma = wer?.Invoke(zufall) ?? Gestaltungen.Ziehe(zufall, false); float z = (float)zufall.NextDouble(); bool um = zufall.Next(2) == 0;
                    gesetzt.Add((f, l, (i - (n - 1) / 2f) * 2, frei, typ, firma, z, um, y));
                    y += Containerlager.Hoehe(typ);
                }
            }
        }
        // Verdeckt ist ein Container erst, wenn auch die Buchten davor und dahinter dort mindestens so hoch stehen
        int Nachbar(int f, float q) { int h = 99; for (int d = -1; d <= 1; d++) if (stand.TryGetValue((f, Mathf.RoundToInt(q) + d), out int s)) h = Math.Min(h, s); return h == 99 ? 0 : h; }
        foreach (var c in gesetzt)
        {
            if (!c.Frei && Nachbar(c.F - 1, c.Z) > c.L && Nachbar(c.F + 1, c.Z) > c.L) continue;
            lager.Setze(c.Typ, schiff * new Transform3D(new Basis(Vector3.Up, c.Um ? Mathf.Pi : 0), new Vector3(r.Felder[c.F], c.Y, c.Z / 2 * 2.52f)), c.Firma, c.Zufall); zahl++;
        }
        return zahl;
    }
}
