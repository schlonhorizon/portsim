using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static Portsim.Modelle.Fahrzeugteile;

namespace Portsim.Modelle;

/// <summary>
/// Portalhubwagen für 3 und 4 Lagen nach labor/steckbriefe/portalhubwagen.json (Konecranes Noell NSC 634 E und 644 E). Vorn ist +x.
/// Ruhelage: Greifrahmen auf 20 Fuß, Container eine halbe Mannshöhe über dem Boden. Reifen, Querschnitte und Kabine stehen in keinem Datenblatt und sind geschätzt.
/// </summary>
public static class Portalhubwagen
{
    public const float L = 5.15f, Innen_ = 1.735f, Aussen = 2.435f, Mitte = (Innen_ + Aussen) / 2, R = 0.775f, Reifen = 0.48f, TraegerU = 1.66f, TraegerO = 2.34f, Bein = 3.05f;
    /// <summary>Höhe der Unterkante der Drehzapfen in Ruhe, tiefste Stellung.</summary>
    public const float Ruhe = 3.10f, Tief = 0.30f;
    public static readonly float[] Achsen = { 3.85f, 1.85f, -1.85f, -3.85f };
    public static float Hoehe(int hoch) => hoch == 4 ? 15.7f : 12.5f;
    public static float Hub(int hoch) => hoch == 4 ? 12.0f : 9.1f;
    private static float Deck(int hoch) => Hoehe(hoch) - 1.88f;
    private static float Boden(int hoch) => Hoehe(hoch) - 2.80f; // Kabinenboden
    public static Vector3 Sitz(int hoch) => new(4.28f, Boden(hoch) + 0.62f, 1.86f);
    private static readonly Color Dunkel = new(0.17f, 0.18f, 0.19f), Haupt_ = Werkstueck.Wahl(1), Zweit = Werkstueck.Wahl(2), Gelb = Werkstueck.Wahl(3);
    private const float SeilX = 1.45f, SeilZ = 0.92f, SeilU = 0.86f;

    private static readonly Dictionary<int, Modell> _m = new();
    public static Modell Modell(int hoch)
    {
        if (_m.TryGetValue(hoch, out var fertig)) return fertig;
        var m = new Modell { Id = $"portalhubwagen-{hoch}", Name = $"Portalhubwagen, {hoch}-hoch", Klasse = Klasse.Geraet, Kranlack = true, Nahgrenze = 40000, Vorn = Modelle.Modell.PlusXVorn, Farben = new[] { new Color(0.78f, 0.10f, 0.06f), new Color(0.84f, 0.85f, 0.84f), Farben.Gelb }, Grenzen = (55, 210), Kleinst = (0.13f, 0.42f) };
        float d = Deck(hoch);
        m.Mit("gestell", null, Vector3.Zero, k => Gestell(k, hoch));
        for (int i = 0; i < 4; i++) m.Lenkachse("gestell", new Vector3(Achsen[i], R, 0), R, Reifen, Mitte, Haupt_, $"rad_{i + 1}", $"lenkung_{i + 1}", 0.58f, Gabel);
        m.Mit("hubseile", "gestell", new Vector3(0, d - 0.35f, 0), k => Seile(k, d - 0.35f - Ruhe - SeilU));
        m.Mit("greifrahmen", "gestell", new Vector3(0, Ruhe, 0), Rahmen);
        foreach (int s in PM) { int q = s; m.Mit("auszug_" + (s > 0 ? "vorn" : "hinten"), "greifrahmen", new Vector3(s * 3.03f, 0, 0), k => Auszug(k, q)); }
        m.Punkt("ladepunkt", "greifrahmen", Vector3.Zero).Punkt("fahrersitz", "gestell", Sitz(hoch));
        m.Paar("lampe_vorn", "gestell", new Vector3(L - 0.12f, 2.02f, Mitte)).Paar("lampe_hinten", "gestell", new Vector3(-L + 0.12f, 2.02f, Mitte));
        m.Punkt("arbeitsscheinwerfer_oben_vorn", "gestell", new Vector3(3.62f, d - 0.42f, -0.4f)).Punkt("arbeitsscheinwerfer_oben_hinten", "gestell", new Vector3(-3.62f, d - 0.42f, 0));
        m.Paar("blitzleuchte_vorn", "gestell", new Vector3(3.20f, d + 1.25f, 2.28f)).Paar("blitzleuchte_hinten", "gestell", new Vector3(-3.20f, d + 1.25f, 2.28f));
        return _m[hoch] = m;
    }

    // ---------------------------------------------------------------- Bewegung

    /// <summary>
    /// Stellt Greifrahmen und Räder. „hub“ ist die Höhe unter den Drehzapfen, „fuss“ die Containerlänge, „kurve“ der Abstand des Drehpunkts von der Mitte (0 = geradeaus, + = Linkskurve).
    /// </summary>
    public static void Setze(Exemplar e, int hoch, float hub, int fuss = 20, float kurve = 0, float seite = 0, float grad = 0)
    {
        hub = Mathf.Clamp(hub, Tief, Hub(hoch));
        var g = e.Teile["greifrahmen"];
        g.Position = new Vector3(0, hub, Mathf.Clamp(seite, -0.3f, 0.3f)); g.RotationDegrees = new Vector3(0, Mathf.Clamp(grad, -6, 6), 0);
        float aus = (fuss == 40 ? 12.192f : fuss == 30 ? 9.125f : 6.06f) / 2;
        e.Teile["auszug_vorn"].Position = new Vector3(aus, 0, 0); e.Teile["auszug_hinten"].Position = new Vector3(-aus, 0, 0);
        float o = Deck(hoch) - 0.35f;
        e.Teile["hubseile"].Scale = new Vector3(1, (o - hub - SeilU) / (o - Ruhe - SeilU), 1);
        for (int i = 0; i < 4; i++) foreach (int s in PM)
        {
            float w = Mathf.Abs(kurve) < 0.1f ? 0 : Mathf.Atan(Achsen[i] / (kurve + s * Mitte)); // alle Räder zeigen quer zum selben Drehpunkt
            e.Teile[$"lenkung_{i + 1}_{(s < 0 ? "links" : "rechts")}"].Rotation = new Vector3(0, w, 0);
        }
        e.SchattenNach();
    }

    // ---------------------------------------------------------------- Gestell

    private static Werkstueck Gestell(int stufe, int hoch)
    {
        var w = new Werkstueck { Farbe = Haupt_, Schmutz = 0.5f };
        bool nah = stufe == 0, mittel = stufe < 2;
        float f = nah ? 0.025f : 0, d = Deck(hoch), o = d - 0.62f; // o: Unterkante der oberen Träger
        foreach (int s in PM)
        {
            // Fahrwerksträger, an den Enden abgeschrägt, davor der Rammpuffer
            w.Prisma(new Vector2[] { new(-L + 0.16f, TraegerU + 0.12f), new(-L + 0.42f, TraegerU), new(L - 0.42f, TraegerU), new(L - 0.16f, TraegerU + 0.12f), new(L - 0.16f, TraegerO - 0.16f), new(L - 0.55f, TraegerO), new(-L + 0.55f, TraegerO), new(-L + 0.16f, TraegerO - 0.16f) }, s > 0 ? Innen_ : -Aussen + 0.036f, s > 0 ? Aussen - 0.036f : -Innen_, f);
            w.Quader(-L + 0.5f, L - 0.5f, TraegerO - 0.10f, TraegerO - 0.03f, s * (Aussen - 0.05f), s * Aussen, 0); // Scheuerleiste, breiteste Stelle
            foreach (int e in PM)
            {
                using (w.Aus(Farben.Schwarz, Stoff.Gummi, 0.5f)) w.Quader(e * (L - 0.17f), e * L, TraegerU + 0.16f, TraegerO - 0.20f, s * (Innen_ + 0.05f), s * (Aussen - 0.05f), nah ? 0.03f : 0);
                w.Quader(e * Bein - 0.30f, e * Bein + 0.30f, TraegerO - 0.01f, o + 0.01f, s * (Innen_ + 0.03f), s * (Aussen - 0.07f), f);
                w.Traeger(new(e * (Bein - 0.95f), TraegerO, s * Mitte), new(e * (Bein - 0.28f), TraegerO + 1.05f, s * Mitte), 0.42f, 0.14f, 0);
                // Warnstreifen unten an den Beinen, zum Fahrweg hin
                using (w.Aus(Gelb, Stoff.Warnstreifen, 0.5f)) w.Quader(e * (Bein + 0.30f), e * (Bein + 0.318f), TraegerO + 0.25f, TraegerO + 2.35f, s * (Innen_ + 0.06f), s * (Aussen - 0.10f), 0);
            }
            // Die Seiten sind offen, wie bei den echten. Steif wird der Rahmen durch Vouten an Fuß und Kopf der Beine
            foreach (int e in PM)
            {
                w.Prisma(new Vector2[] { new(e * (Bein - 0.29f), TraegerO - 0.01f), new(e * (Bein - 1.15f), TraegerO - 0.01f), new(e * (Bein - 0.29f), TraegerO + 1.5f) }, s * Mitte - 0.17f, s * Mitte + 0.17f, 0);
                if (mittel) w.Prisma(new Vector2[] { new(e * (Bein - 0.29f), o + 0.01f), new(e * (Bein - 0.85f), o + 0.01f), new(e * (Bein - 0.29f), o - 0.80f) }, s * Mitte - 0.14f, s * Mitte + 0.14f, 0);
                // Gestreiftes Eckblech, reicht bis kurz über den Boden
                using (w.Aus(Gelb, Stoff.Warnstreifen, 0.7f)) w.Quader(e * (L - 0.05f), e * L, 0.42f, TraegerU + 0.17f, s * (Innen_ + 0.02f), s * (Aussen - 0.04f), 0);
                if (mittel) w.Quader(e * (L - 0.30f), e * (L - 0.05f), TraegerU - 0.16f, TraegerU + 0.17f, s * (Innen_ + 0.05f), s * (Aussen - 0.08f), 0);
                if (!nah) continue;
                // Schläuche und Kabel laufen außen am Bein hoch
                using (w.Aus(new Color(0.03f, 0.03f, 0.032f), Stoff.Gummi, 0.3f)) for (int q = 0; q < 3; q++) w.Rohr(new(e * (Bein - 0.33f), TraegerO + 0.2f, s * (Mitte + 0.05f + q * 0.05f)), new(e * (Bein - 0.33f), o, s * (Mitte + 0.05f + q * 0.05f)), 0.020f, 5, deckel: false);
                using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) for (float y = TraegerO + 1.7f; y < o - 0.9f; y += 1.6f) w.Quader(e * (Bein - 0.36f), e * (Bein - 0.29f), y - 0.03f, y + 0.03f, s * (Mitte + 0.10f) - 0.10f, s * (Mitte + 0.10f) + 0.10f, 0);
            }
            // Leitungen und Pumpen auf dem Fahrwerksträger, davor ein Geländer
            if (mittel) using (w.Aus(Farben.Gelb, Stoff.Lack, 0.4f)) w.Gelaender(new Vector3[] { new(-Bein + 1.3f, TraegerO, s * (Aussen - 0.12f)), new(Bein - 1.3f, TraegerO, s * (Aussen - 0.12f)) }, 0.95f, 1.1f, 0.02f, false, nah ? 5 : 3);
            if (nah)
            {
                using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.6f)) { w.Rohr(new(-1.0f, TraegerO + 0.24f, s * (Mitte - 0.08f)), new(-0.35f, TraegerO + 0.24f, s * (Mitte - 0.08f)), 0.19f, 12, fase: 0.02f); w.Rohr(new(-0.35f, TraegerO + 0.24f, s * (Mitte - 0.08f)), new(-0.05f, TraegerO + 0.24f, s * (Mitte - 0.08f)), 0.12f, 10); w.Rohr(new(0.75f, TraegerO, s * (Mitte - 0.05f)), new(0.75f, TraegerO + 0.62f, s * (Mitte - 0.05f)), 0.16f, 12, fase: 0.03f); }
                using (w.Aus(new Color(0.03f, 0.03f, 0.032f), Stoff.Gummi, 0.4f)) for (int q = 0; q < 3; q++) w.Leitung(new Vector3[] { new(-0.05f, TraegerO + 0.24f, s * (Mitte - 0.14f + q * 0.06f)), new(0.35f, TraegerO + 0.42f - q * 0.05f, s * (Mitte - 0.10f + q * 0.05f)), new(0.75f, TraegerO + 0.55f - q * 0.08f, s * (Mitte - 0.05f)), new(1.3f, TraegerO + 0.10f + q * 0.05f, s * (Mitte - 0.10f + q * 0.05f)), new(Bein - 0.36f, TraegerO + 0.12f + q * 0.05f, s * (Mitte + 0.05f + q * 0.05f)) }, 0.022f, 5);
            }
            // Oberer Längsträger
            w.Quader(-L + 1.25f, L - 1.25f, o, d - 0.02f, s * (Innen_ + 0.02f), s * (Aussen - 0.12f), f);
        }
        // Querträger oben, darauf die Bühne
        foreach (float x in new[] { -Bein, 0, Bein }) w.Quader(x - 0.24f, x + 0.24f, o + 0.12f, d - 0.06f, -Innen_ - 0.05f, Innen_ + 0.05f, f);
        if (mittel) foreach (int s in PM) w.Quader(-Bein, Bein, d - 0.38f, d - 0.08f, s * SeilZ - 0.09f, s * SeilZ + 0.09f, 0);
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f)) w.Quader(-L + 1.25f, L - 1.25f, d - 0.05f, d, -Aussen + 0.02f, Aussen - 0.02f, 0);
        w.Miss("PHW Maschinen", () => Maschinen(w, d, stufe));
        w.Miss("PHW Kabine", () => Kabine(w, hoch, stufe));
        w.Miss("PHW Fahrwerk", () => Fahrwerk(w, stufe));
        // Lampen unten und oben, Blitzleuchten an den Ecken
        foreach (int s in PM) foreach (int e in PM)
        {
            Leuchte(w, new Vector3(e * (L - 0.15f), 2.02f, s * (Aussen - 0.14f)) + new Vector3(0, 0.17f, 0), new Vector3(0.05f, 0.13f, 0.20f), e > 0 ? Farben.LichtKalt : Farben.LichtRot, e > 0 ? 1 : 0.7f);
            if (mittel) { w.Rohr(new(e * 3.20f, d, s * 2.28f), new(e * 3.20f, d + 1.16f, s * 2.28f), 0.03f, 6); Rundumlicht(w, new Vector3(e * 3.20f, d + 1.16f, s * 2.28f), nah); }
        }
        foreach (int e in PM) foreach (float z in e > 0 ? new[] { -1.3f, -0.4f } : new[] { -1.0f, 0f, 1.0f }) w.Scheinwerfer(new Vector3(e * 3.44f, d - 0.44f, z), new Vector3(e * 0.55f, -1, 0), 0.38f, 0.28f, Farben.LichtKalt, 1);
        if (mittel)
        {
            float sch = nah ? 0.62f : 0.62f;
            foreach (int s in PM)
            {
                w.Schrift("OSTKAI", Seite(new Vector3(-2.85f, (TraegerO + TraegerU) / 2, s * (Aussen - 0.032f)), s), 0.40f, Zweit);
                if (nah) Kranteile.Tafel(w, Seite(new Vector3(1.75f, (TraegerO + TraegerU) / 2 - 0.03f, s * (Aussen - 0.04f)), s), "SWL 50 t", 0.22f, 1.40f);
                w.Schrift("OSTKAI", Seite(new Vector3(0, (o + d) / 2, s * (Aussen - 0.114f)), s), 0.42f, Zweit);
            }
            foreach (int e in PM) foreach (int s in PM) Kranteile.Tafel(w, new Transform3D(new Basis(Vector3.Up, e * Mathf.Pi / 2), new Vector3(e * (Bein + 0.302f), TraegerO + 2.95f, s * (Mitte - 0.02f))), hoch == 4 ? "41" : "32", 0.42f, 0.56f);
        }
        if (nah) w.Miss("PHW Kleinteile", () => Kleinteile(w, hoch, d, o));
        else if (mittel) foreach (float y in new[] { 0.55f, 1.05f }) using (w.Aus(Farben.Gelb, Stoff.Lack, 0.3f)) { foreach (int s in PM) w.Quader(-L + 1.28f, L - 1.28f, d + y - 0.02f, d + y + 0.02f, s * (Aussen - 0.07f) - 0.02f, s * (Aussen - 0.07f) + 0.02f, 0); w.Quader(-L + 1.28f, -L + 1.32f, d + y - 0.02f, d + y + 0.02f, -Aussen + 0.05f, Aussen - 0.05f, 0); }
        return w;
    }

    /// <summary>Radgabel, dreht beim Lenken mit. Der Arm sitzt innen, außen bleibt das Rad frei.</summary>
    private static Werkstueck Gabel(int stufe, int s)
    {
        var w = new Werkstueck { Farbe = Haupt_, Schmutz = 0.8f, Extra = 0.99f };
        if (stufe == 2) return w;
        w.Quader(-0.24f, 0.24f, 0.785f, 0.83f, -0.30f, 0.27f, 0);
        w.Prisma(new Vector2[] { new(-0.24f, 0.83f), new(0.24f, 0.83f), new(0.13f, -0.14f), new(-0.13f, -0.14f) }, s > 0 ? -0.315f : 0.255f, s > 0 ? -0.255f : 0.315f, 0);
        // Radkasten: ein Bogen dicht über dem Reifen
        int felder = stufe == 0 ? 7 : 4;
        for (int i = 0; i < felder; i++)
        {
            float a0 = Mathf.DegToRad(Mathf.Lerp(20, 160, (float)i / felder)), a1 = Mathf.DegToRad(Mathf.Lerp(20, 160, (i + 1f) / felder)), rr = R + 0.055f;
            w.Traeger(new(Mathf.Cos(a0) * rr, Mathf.Sin(a0) * rr, 0), new(Mathf.Cos(a1) * rr, Mathf.Sin(a1) * rr, 0), 0.56f, 0.02f, 0, new Vector3(Mathf.Cos((a0 + a1) / 2), Mathf.Sin((a0 + a1) / 2), 0));
        }
        if (stufe == 0) using (w.Aus(Farben.Schwarz, Stoff.Gummi, 0.8f)) foreach (int e in PM) { float a = Mathf.DegToRad(e > 0 ? 20 : 160); w.Quader(Mathf.Cos(a) * (R + 0.055f) - 0.01f, Mathf.Cos(a) * (R + 0.055f) + 0.01f, Mathf.Sin(a) * R - 0.34f, Mathf.Sin(a) * R + 0.03f, -0.26f, 0.26f, 0); }
        if (stufe == 0) using (w.Aus(Farben.StahlDunkel, Stoff.Lack, 0.8f, 0.99f)) { w.Rohr(new(0, 0, s * -0.325f), new(0, 0, s * -0.20f), 0.17f, 14); w.Traeger(new(0.30f, 0.62f, s * -0.28f), new(0.08f, 0.05f, s * -0.28f), 0.05f, 0.07f, 0); }
        return w;
    }

    private static void Fahrwerk(Werkstueck w, int stufe)
    {
        bool nah = stufe == 0;
        foreach (int s in PM) for (int i = 0; i < 4; i++)
        {
            float x = Achsen[i];
            if (stufe == 2) continue;
            // Drehkranz unter dem Träger, dazu das Schutzblech. Die Gabel dreht mit dem Rad und steckt im Bauteil des Rads
            using (w.Aus(Farben.StahlDunkel, Stoff.Lack, 0.7f, 0.99f)) w.Rohr(new(x, TraegerU - 0.07f, s * Mitte), new(x, TraegerU + 0.02f, s * Mitte), 0.27f, nah ? 18 : 8);
            if (!nah) continue;
            foreach (int e in PM) w.Traeger(new(x + e * 0.70f, TraegerU - 0.02f, s * Mitte), new(x + e * 0.90f, 1.12f, s * Mitte), 0.52f, 0.025f, 0, Vector3.Right * e);
        }
        foreach (int s in PM)
        {
            // Zwischen den Radpaaren: Tank, Batteriekasten, Druckluft
            using (w.Aus(Zweit, Stoff.Lack, 0.6f, 0.99f)) w.Quader(-0.88f, 0.10f, 0.72f, TraegerU + 0.01f, s * (Innen_ + 0.04f), s * (Aussen - 0.04f), nah ? 0.04f : 0);
            using (w.Aus(Dunkel, Stoff.Lack, 0.6f, 0.99f)) w.Quader(0.18f, 0.88f, 0.84f, TraegerU + 0.01f, s * (Innen_ + 0.06f), s * (Aussen - 0.06f), nah ? 0.03f : 0);
            if (!nah) continue;
            using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.4f)) { for (int i = 0; i < 6; i++) w.Quader(0.26f, 0.80f, 0.95f + i * 0.09f, 0.985f + i * 0.09f, s * (Aussen - 0.06f), s * (Aussen - 0.05f), 0); w.Rohr(new(-0.70f, 1.48f, s * (Aussen - 0.04f)), new(-0.70f, 1.48f, s * (Aussen - 0.01f)), 0.07f, 12); }
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f)) foreach (float x in new[] { -0.75f, -0.05f }) w.Quader(x - 0.025f, x + 0.025f, 0.71f, TraegerU, s * (Innen_ + 0.03f), s * (Aussen - 0.03f), 0);
            // Leitungen und Schalterkasten auf dem Träger
            Kranteile.Schrank(w, Seite(new Vector3(-0.9f, TraegerO, s * (Mitte - 0.12f)), s), 1.1f, 0.75f, 0.32f);
            using (w.Aus(new Color(0.75f, 0.04f, 0.03f), Stoff.Kunststoff, 0.1f)) foreach (int e in PM) w.Rohr(new(e * 4.45f, 2.0f, s * Aussen - s * 0.02f), new(e * 4.45f, 2.0f, s * (Aussen - 0.002f)), 0.06f, 12);
            using (w.Aus(new Color(0.95f, 0.45f, 0.05f), Stoff.Kunststoff, 0.1f)) foreach (float x in new[] { -4.2f, -2.6f, 2.9f, 4.2f }) w.Quader(x - 0.06f, x + 0.06f, 1.74f, 1.79f, s * Aussen - s * 0.02f, s * (Aussen - 0.001f), 0);
        }
    }

    private static void Maschinen(Werkstueck w, float d, int stufe)
    {
        bool nah = stufe == 0, mittel = stufe < 2; float f = nah ? 0.03f : 0;
        // Generator hinten, bestimmt die Gesamthöhe
        using (w.Aus(Zweit, Stoff.Lack, 0.4f, 0.99f))
        {
            w.Quader(-3.55f, -1.15f, d, d + 1.62f, -1.05f, 1.05f, f);
            w.Quader(-3.60f, -1.10f, d + 1.60f, d + 1.66f, -1.10f, 1.10f, 0);
            w.Quader(1.35f, 2.55f, d, d + 1.35f, -1.9f, -0.95f, f);
            w.Quader(1.35f, 2.95f, d, d + 1.25f, -0.55f, 0.35f, f);
        }
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.6f)) w.Rohr(new(-1.55f, d + 1.62f, -0.65f), new(-1.55f, d + 1.88f, -0.65f), 0.09f, nah ? 14 : 6);
        if (stufe == 2) using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.6f)) w.Quader(-1.77f, -1.33f, d + 1.62f, d + 1.88f, -0.87f, -0.43f, 0); // Auspuff, bestimmt die Höhe
        if (mittel) using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.4f))
        {
            foreach (int s in PM) for (int i = 0; i < (nah ? 11 : 1); i++) w.Quader(-3.35f, -2.35f, d + 0.35f + i * 0.09f, d + (nah ? 0.385f + i * 0.09f : 1.3f), s * 1.05f, s * 1.062f, 0);
            for (int i = 0; i < (nah ? 9 : 1); i++) w.Quader(-3.562f, -3.55f, d + 0.35f, d + 1.35f, -0.85f + i * 0.2f, nah ? -0.75f + i * 0.2f : 0.85f, 0);
        }
        // Zwei Seiltrommeln mit Motor und Getriebe
        foreach (int s in PM)
        {
            float z = s * 0.92f;
            using (w.Aus(Farben.StahlDunkel, Stoff.Seil, 0.4f)) w.Rohr(new(-0.75f, d + 0.55f, z), new(0.75f, d + 0.55f, z), 0.34f, nah ? 22 : mittel ? 8 : 5);
            if (!mittel) continue;
            using (w.Aus(Zweit, Stoff.Lack, 0.5f, 0.99f)) foreach (int e in PM) { w.Quader(e * 0.80f - 0.05f, e * 0.80f + 0.05f, d, d + 0.62f, z - 0.32f, z + 0.32f, 0); w.Rohr(new(e * 0.72f, d + 0.55f, z), new(e * 0.76f, d + 0.55f, z), 0.44f, nah ? 24 : 8); }
            using (w.Aus(Dunkel, Stoff.Lack, 0.5f, 0.99f)) { w.Quader(0.86f, 1.22f, d + 0.12f, d + 0.95f, z - 0.30f, z + 0.30f, f); if (nah) { w.Rohr(new(0.45f, d + 0.28f, z + s * 0.62f), new(1.05f, d + 0.28f, z + s * 0.62f), 0.20f, 16); for (int i = 0; i < 7; i++) w.Rohr(new(0.50f + i * 0.07f, d + 0.28f, z + s * 0.62f), new(0.52f + i * 0.07f, d + 0.28f, z + s * 0.62f), 0.225f, 14); } }
        }
        if (!nah) return;
        // Schränke mit Türen, Klimagerät, Hydraulik mit Leitungen
        Kranteile.Schrank(w, Seite(new Vector3(1.95f, d, -2.05f), -1), 1.15f, 1.35f, 0.02f);
        Kranteile.Schrank(w, new Transform3D(new Basis(Vector3.Up, Mathf.Pi / 2), new Vector3(2.95f, d, -0.10f)), 0.86f, 1.22f, 0.03f);
        using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.3f)) foreach (float x in new[] { -3.0f, -2.1f }) w.Rohr(new(x, d + 1.66f, 0.2f), new(x, d + 1.69f, 0.2f), 0.36f, 18);
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) foreach (float x in new[] { -3.0f, -2.1f }) for (int i = 1; i < 4; i++) w.Rohr(new(x, d + 1.69f, 0.2f), new(x, d + 1.70f, 0.2f), 0.36f - i * 0.08f, 14);
        using (w.Aus(Farben.StahlDunkel, Stoff.Lack, 0.4f, 0.99f)) { w.Quader(-0.55f, 0.55f, d, d + 0.62f, -0.30f, 0.30f, 0.02f); w.Rohr(new(-0.3f, d + 0.62f, 0), new(-0.3f, d + 0.95f, 0), 0.10f, 12); w.Rohr(new(0.2f, d + 0.62f, 0), new(0.2f, d + 0.80f, 0), 0.14f, 12); }
        using (w.Aus(Farben.Schwarz, Stoff.Gummi, 0.3f)) for (int i = 0; i < 5; i++) w.Leitung(new Vector3[] { new(0.55f, d + 0.18f + i * 0.08f, -0.2f + i * 0.09f), new(0.8f, d + 0.12f, -0.22f + i * 0.09f), new(1.1f, d + 0.06f, -0.22f + i * 0.09f), new(1.36f, d + 0.20f, -0.22f + i * 0.09f) }, 0.022f, 6);
        // Türen am Generatorhaus
        using (w.Aus(Zweit, Stoff.Lack, 0.4f, 0.99f)) foreach (int s in PM) for (int i = 0; i < 2; i++) w.Quader(-2.25f + i * 0.52f, -1.77f + i * 0.52f, d + 0.10f, d + 1.50f, s * 1.05f, s * 1.07f, 0.005f);
        using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.4f)) foreach (int s in PM) for (int i = 0; i < 2; i++) w.Quader(-1.88f + i * 0.52f, -1.84f + i * 0.52f, d + 0.75f, d + 0.90f, s * 1.07f, s * 1.10f, 0);
    }

    /// <summary>Kabine vorn rechts unter der Bühne. Die Scheiben laufen unten nach innen, damit man den Container sieht. Der Sitz steht quer zur Fahrt.</summary>
    private static void Kabine(Werkstueck w, int hoch, int stufe)
    {
        bool nah = stufe == 0; float u = Boden(hoch), o = u + 2.10f, x0 = 3.46f, x1 = 5.08f, z0 = 0.62f, z1 = 2.40f;
        if (stufe == 2) { using (w.Aus(Zweit, Stoff.Lack, 0.3f)) w.Quader(x0, x1, o - 0.22f, o, z0, z1, 0); using (w.Aus(Scheibe, Stoff.Matt, 0)) w.Quader(x0, x1 - 0.1f, u, o - 0.2f, z0 + 0.1f, z1, 0); return; }
        // Eckpunkte: unten kleiner als oben
        Vector3[] U = { new(x0, u, z1), new(x1 - 0.42f, u, z1), new(x1 - 0.42f, u, z0 + 0.36f), new(x0, u, z0 + 0.36f) }, M = { new(x0, u + 0.80f, z1), new(x1, u + 0.80f, z1), new(x1, u + 0.80f, z0), new(x0, u + 0.80f, z0) }, O = { new(x0, o - 0.2f, z1), new(x1 - 0.06f, o - 0.2f, z1), new(x1 - 0.06f, o - 0.2f, z0 + 0.04f), new(x0, o - 0.2f, z0 + 0.04f) };
        using (w.Aus(Zweit, Stoff.Lack, 0.3f, 0.99f))
        {
            for (int i = 0; i < 4; i++)
            {
                int j = (i + 1) % 4; float r = 0.07f;
                w.Traeger(U[i], M[i], r, r, 0); w.Traeger(M[i], O[i], r, r, 0); w.Traeger(U[i], U[j], r, r, 0); w.Traeger(M[i], M[j], r * 0.8f, r * 0.8f, 0); w.Traeger(O[i], O[j], r, r, 0);
                if (nah && i != 3) w.Traeger(M[i].Lerp(M[j], 0.5f), O[i].Lerp(O[j], 0.5f), 0.045f, 0.045f, 0);
            }
            w.Quader(x0 - 0.02f, x1 + 0.03f, o - 0.18f, o, z0 - 0.02f, z1 + 0.02f, nah ? 0.03f : 0);
            w.Quader(x0 - 0.03f, x0 + 0.03f, u, o - 0.15f, z0 + 0.36f, z1, 0); // Rückwand zum Portal
            w.Quader(x0 + 0.3f, x1 - 0.5f, o, o + 0.24f, z0 + 0.4f, z1 - 0.4f, nah ? 0.03f : 0);
        }
        using (w.Aus(Scheibe, Stoff.Matt, 0, 1, Blatt.Glas))
        {
            var innen = new Vector3((x0 + x1) / 2, (u + o) / 2, (z0 + z1) / 2);
            for (int i = 0; i < 3; i++) { w.Platte(U[i], U[i + 1], M[i + 1], M[i], innen); w.Platte(M[i], M[i + 1], O[i + 1], O[i], innen); }
            w.Platte(U[0], U[1], U[2], U[3], innen);
        }
        using (w.Aus(Innen, Stoff.Matt, 0.2f)) w.Quader(x0 + 0.05f, x1 - 0.9f, u + 0.03f, u + 0.07f, z0 + 1.0f, z1 - 0.06f, 0);
        var sitz = Sitz(hoch); Bruecke.Fahrersitz(w, sitz, Vector3.Forward, nah);
        // Aufhängung an der Bühne
        foreach (float z in new[] { z0 + 0.35f, z1 - 0.2f }) w.Quader(3.0f, 4.1f, o - 0.02f, o + 0.14f, z - 0.07f, z + 0.07f, 0);
        if (!nah) return;
        using (w.Aus(Farben.Schwarz, Stoff.Kunststoff, 0.2f)) { w.Quader(sitz.X - 0.32f, sitz.X + 0.32f, sitz.Y + 0.30f, sitz.Y + 0.62f, z0 + 0.42f, z0 + 0.46f, 0.01f); foreach (int s in PM) w.Traeger(new(x1 - 0.02f, u + 0.95f, 1.5f + s * 0.35f), new(x1 - 0.02f, u + 1.65f, 1.5f + s * 0.05f), 0.02f, 0.03f, 0); }
        using (w.Aus(Farben.LichtWarm, Stoff.Leuchte, 0, 0.5f)) w.Quader(x0 + 0.5f, x0 + 0.8f, o - 0.21f, o - 0.19f, 1.4f, 1.6f, 0);
        // Spiegel und Kamera
        foreach (float z in new[] { z0 + 0.2f, z1 - 0.12f }) { using (w.Aus(Farben.Schwarz, Stoff.Kunststoff, 0.2f)) w.Quader(x1 - 0.06f, x1 + 0.03f, u + 1.95f, u + 2.05f, z - 0.05f, z + 0.05f, 0); }
    }

    private static void Kleinteile(Werkstueck w, int hoch, float d, float o)
    {
        // Geländer rund um die Bühne, vorn frei für die Kabine
        float xa = L - 1.28f, za = Aussen - 0.07f;
        using (w.Aus(Farben.Gelb, Stoff.Lack, 0.3f)) { w.Gelaender(new Vector3[] { new(-xa, d, 1.4f), new(-xa, d, za), new(xa, d, za), new(xa, d, -za), new(-xa, d, -za), new(-xa, d, 0.75f) }, abstand: 1.3f, seiten: 5); }
        // Aufstieg hinten rechts mit Rückenschutz, auf halber Höhe ein Podest
        float x = -Bein - 0.34f, z = Mitte - 0.05f;
        using (w.Aus(Farben.Gelb, Stoff.Lack, 0.3f, 0.99f)) w.Leiter(new Vector3(x - 0.14f, TraegerO, z), d - TraegerO + 0.05f, Vector3.Left, 0.42f, true);
        for (float y = TraegerO + 0.5f; y < o; y += 1.9f) foreach (int s in PM) w.Rohr(new(x + 0.05f, y, z + s * 0.21f), new(x - 0.14f, y, z + s * 0.21f), 0.016f, 5);
        w.Rost(new(-L + 0.30f, TraegerO + 0.02f, z), new(x - 0.15f, TraegerO + 0.02f, z), 0.62f, Haupt_);
        // Tritte vom Boden auf den Träger, zwischen den hinteren Rädern hindurch geht es nicht, also am Ende
        using (w.Aus(Farben.Gelb, Stoff.Lack, 0.4f, 0.99f)) foreach (int s in PM) w.Leiter(new Vector3(-0.39f, 0.45f, s * (Aussen - 0.030f)), TraegerO - 0.60f, Vector3.Back * s, 0.42f);
        // Kabelbahnen an den Beinen, Hebeösen, Führungsschienen für den Greifrahmen
        foreach (int s in PM)
        {
            Kranteile.Kabelbahn(w, new Vector3(Bein - 0.30f, TraegerO + 0.1f, s * Mitte), new Vector3(Bein - 0.30f, o, s * Mitte), Vector3.Left, 0.26f, 4);
            foreach (int e in PM)
            {
                using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) w.Quader(e * Bein - 0.07f, e * Bein + 0.07f, TraegerO + 0.3f, o, s * (Innen_ - 0.01f), s * (Innen_ + 0.05f), 0);
                foreach (float t in new[] { 0.25f, 0.6f, 0.9f }) Kranteile.Oese(w, Kranteile.Wand(new Vector3(e * (Bein + 0.30f), Mathf.Lerp(TraegerO + 1.2f, o, t), s * (Innen_ + 0.12f)), e * 90));
                // Kopfplatte mit Schrauben zwischen Bein und Längsträger
                w.Quader(e * Bein - 0.36f, e * Bein + 0.36f, o - 0.05f, o + 0.05f, s * (Innen_ + 0.01f), s * (Aussen - 0.03f), 0);
                using (w.Aus(Farben.StahlDunkel, Stoff.Lack, 0.5f, 0.99f)) for (int i = 0; i < 5; i++) w.Rohr(new(e * Bein - 0.28f + i * 0.14f, o - 0.09f, s * (Aussen - 0.045f)), new(e * Bein - 0.28f + i * 0.14f, o + 0.09f, s * (Aussen - 0.045f)), 0.022f, 5);
            }
        }
        // Fluter an den Längsträgern, schräg auf den Boden neben den Rädern
        foreach (int s in PM) foreach (float xl in new[] { -1.6f, 1.6f }) w.Scheinwerfer(new Vector3(xl, o - 0.14f, s * (Mitte + 0.05f)), new Vector3(0, -1, s * 0.25f), 0.34f, 0.26f, Farben.LichtKalt, 1);
        // Leitung zum Greifrahmen liegt in einem Korb unter der Bühne
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) w.Rohr(new(0.6f, d - 0.6f, 0), new(0.6f, d - 0.1f, 0), 0.32f, 16, 0.32f);
        using (w.Aus(Farben.Schwarz, Stoff.Kunststoff, 0.1f)) { w.Rohr(new(3.4f, d, -2.2f), new(3.4f, d + 1.7f, -2.2f), 0.012f, 4); w.Rohr(new(2.2f, d + 1.35f, -1.5f), new(2.2f, d + 1.45f, -1.5f), 0.11f, 12); }
        // Knoten am Übergang Bein und Träger
        foreach (int s in PM) foreach (int e in PM) foreach (float q in new[] { -0.2f, 0.2f }) w.Prisma(new Vector2[] { new(0, 0), new(0.55f, 0), new(0.55f, 0.06f), new(0.06f, 0.75f), new(0, 0.75f) }, -0.01f, 0.01f, 0, new Transform3D(new Basis(Vector3.Right * e, Vector3.Up, Vector3.Back * e), new Vector3(e * (Bein + 0.30f), TraegerO, s * Mitte + q)));
    }

    private static Werkstueck Seile(int stufe, float lang)
    {
        var w = new Werkstueck { Farbe = Farben.StahlDunkel, Stoff = Stoff.Seil, Schmutz = 0.3f };
        foreach (int e in PM) foreach (int s in PM)
            if (stufe == 0) foreach (int q in PM) w.Rohr(new(e * SeilX + q * 0.13f, 0, s * SeilZ), new(e * SeilX + q * 0.13f, -lang, s * SeilZ), 0.013f, 5, deckel: false);
            else w.Rohr(new(e * SeilX, 0, s * SeilZ), new(e * SeilX, -lang, s * SeilZ), stufe == 1 ? 0.13f : 0.43f, 3, deckel: false);
        if (stufe == 0) using (w.Aus(Farben.Schwarz, Stoff.Gummi, 0.2f)) w.Rohr(new(0.6f, 0, 0), new(0.6f, -lang - 0.2f, 0), 0.03f, 6, deckel: false);
        return w;
    }

    // ---------------------------------------------------------------- Greifrahmen: y = 0 ist die Unterkante, dort greifen die Drehzapfen

    private static Werkstueck Rahmen(int stufe)
    {
        var w = new Werkstueck { Farbe = Gelb, Schmutz = 0.55f }; bool nah = stufe == 0; float f = nah ? 0.02f : 0;
        if (stufe == 2) { w.Quader(-2.55f, 2.55f, 0.10f, 0.52f, -0.62f, 0.62f, 0); w.Quader(-1.6f, 1.6f, 0.52f, 0.86f, -1.0f, 1.0f, 0); return w; }
        foreach (int s in PM) { w.Quader(-2.55f, 2.55f, 0.12f, 0.50f, s * 0.12f, s * 0.36f, f); w.Quader(-2.4f, 2.4f, 0.14f, 0.48f, s * 0.92f, s * 1.00f, 0); }
        foreach (float x in new[] { -2.35f, -0.8f, 0.8f, 2.35f }) w.Quader(x - 0.10f, x + 0.10f, 0.48f, 0.60f, -1.0f, 1.0f, 0);
        // Oberrahmen mit vier Rollenblöcken, verschiebbar um 30 cm
        using (w.Aus(Haupt_, Stoff.Lack, 0.5f))
        {
            foreach (int s in PM) w.Quader(-1.75f, 1.75f, 0.60f, 0.78f, s * SeilZ - 0.12f, s * SeilZ + 0.12f, f);
            foreach (int e in PM) w.Quader(e * 1.60f - 0.11f, e * 1.60f + 0.11f, 0.61f, 0.77f, -SeilZ, SeilZ, 0);
        }
        foreach (int e in PM) foreach (int s in PM)
        {
            using (w.Aus(Dunkel, Stoff.Lack, 0.5f, 0.99f)) w.Rohr(new(e * SeilX, 0.80f, s * SeilZ - 0.05f), new(e * SeilX, 0.80f, s * SeilZ + 0.05f), 0.145f, nah ? 18 : 6);
            if (nah) foreach (int q in PM) w.Prisma(new Vector2[] { new(-0.16f, 0.76f), new(0.16f, 0.76f), new(0.07f, 0.90f), new(-0.07f, 0.90f) }, s * SeilZ + q * 0.085f - 0.012f, s * SeilZ + q * 0.085f + 0.012f, 0, new Transform3D(Basis.Identity, new Vector3(e * SeilX, 0, 0)));
        }
        if (!nah) return w;
        using (w.Aus(Dunkel, Stoff.Lack, 0.4f, 0.99f)) { w.Quader(-0.55f, 0.55f, 0.52f, 0.84f, -0.30f, 0.30f, 0.02f); w.Quader(-2.2f, -1.9f, 0.50f, 0.80f, -0.25f, 0.25f, 0.02f); }
        foreach (int s in PM) Hydraulik(w, new Vector3(s * 0.7f, 0.66f, s * 0.05f), new Vector3(s * 0.7f, 0.66f, s * 0.80f), 0.055f, 0.6f, Dunkel, 0);
        using (w.Aus(Farben.Schwarz, Stoff.Gummi, 0.3f)) for (int i = 0; i < 4; i++) w.Leitung(new Vector3[] { new(0.5f, 0.80f - i * 0.05f, -0.12f + i * 0.08f), new(1.0f, 0.66f, -0.12f + i * 0.07f), new(1.9f, 0.60f, -0.10f + i * 0.06f), new(2.5f, 0.54f, -0.10f + i * 0.06f) }, 0.018f, 5);
        foreach (int s in PM) w.Schrift("SWL 50 t", Seite(new Vector3(0, 0.31f, s * 1.004f), s), 0.20f, Farben.Schwarz);
        return w;
    }

    /// <summary>Ausziehbares Ende mit Kopfträger, Drehzapfen und Führungsklappen.</summary>
    private static Werkstueck Auszug(int stufe, int s)
    {
        var w = new Werkstueck { Farbe = Gelb, Schmutz = 0.55f }; bool nah = stufe == 0;
        // Die Arme beider Enden laufen aneinander vorbei
        float z = s * 0.10f;
        foreach (int q in PM) w.Quader(s * -3.75f, 0, 0.16f, 0.46f, q * 0.60f + z - 0.085f, q * 0.60f + z + 0.085f, nah ? 0.012f : 0);
        w.Quader(s * -0.17f, s * 0.12f, 0.03f, 0.42f, -1.215f, 1.215f, nah ? 0.02f : 0);
        if (stufe == 2) return w;
        using (w.Aus(Gelb, Stoff.Warnstreifen, 0.4f)) w.Quader(s * 0.12f, s * 0.13f, 0.06f, 0.39f, -1.18f, 1.18f, 0);
        foreach (int q in PM)
        {
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.3f)) w.Rohr(new(s * -0.08f, -0.09f, q * 1.13f), new(s * -0.08f, 0.05f, q * 1.13f), 0.045f, 6);
            w.Traeger(new(s * -0.45f, 0.26f, q * 1.26f), new(s * -0.45f, -0.34f, q * 1.31f), 0.30f, 0.03f, 0, Vector3.Back * q);
            w.Quader(s * -0.60f, s * -0.30f, 0.20f, 0.32f, q * 1.10f, q * 1.27f, 0);
            if (nah) using (w.Aus(Dunkel, Stoff.Lack, 0.4f, 0.99f)) { w.Rohr(new(s * -0.62f, 0.28f, q * 1.24f), new(s * -0.28f, 0.28f, q * 1.24f), 0.07f, 10); w.Quader(s * -0.14f, s * 0.08f, 0.42f, 0.54f, q * 1.0f - 0.12f, q * 1.0f + 0.12f, 0.01f); }
        }
        return w;
    }
}
