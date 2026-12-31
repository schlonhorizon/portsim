using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static Portsim.Modelle.Fahrzeugteile;

namespace Portsim.Modelle;

/// <summary>
/// Europäischer Sattelzug mit Containerchassis nach labor/werkstatt/sattelzug.json. Eigene Kabinenform, kein bestimmter Hersteller.
/// Gebaut mit vorn = +x. X(v) rechnet den Abstand von der Stoßstange um, so stehen die Maße im Steckbrief.
/// </summary>
public static class Sattelzug
{
    public const float Laenge = 15.94f, Breite = 2.96f, Kabine = 2.5f, Hoch = 3.504f, Vorderachse = 1.365f, Radstand = 3.5f, Versatz = 0.375f, Aufsattel = 1.13f, Bauhoehe = 0.13f, Zapfen = 0.954f, Aggregat = 8.115f;
    private const float Hinten = Vorderachse + Radstand, Kupplung = Hinten - Versatz, Start = Kupplung - Zapfen, Platte = Aufsattel + Bauhoehe, R = 0.53f, RA = 0.5f;
    private static float X(float v) => Laenge / 2 - v;
    public static readonly Vector3 Sitz = new(X(1.24f), 1.78f, -0.62f);
    public static Vector3 Ladepunkt => new(X(Start + 6.096f), Platte, 0);

    private static Modell? _m;
    public static Modell Modell()
    {
        if (_m != null) return _m;
        var m = new Modell { Id = "sattelzug", Name = "Sattelzug mit Containerchassis", Klasse = Klasse.Fahrzeug, Vorn = Modelle.Modell.PlusXVorn, Farben = new[] { new Color(0.05f, 0.36f, 0.42f), new Color(0.13f, 0.14f, 0.15f), new Color(0.24f, 0.38f, 0.50f) }, Grenzen = (32, 130), Kleinst = (0.22f, 0.5f) };
        m.Mit("zugmaschine", null, Vector3.Zero, Zug);
        m.Lenkachse("zugmaschine", new Vector3(X(Vorderachse), R, 0), R, 0.315f, 1.02f);
        m.Radsatz("achse_antrieb", "zugmaschine", new Vector3(X(Hinten), R, 0), R, 0.29f, 1.03f, 0.33f);
        var k = new Vector3(X(Kupplung), Aufsattel, 0);
        m.Mit("auflieger", null, k, Chassis);
        for (int i = 0; i < 3; i++) m.Radsatz($"achse_auflieger_{i + 1}", "auflieger", new Vector3(X(Kupplung + Aggregat + (i - 1) * (i == 0 ? 1.41f : 1.31f)), RA, 0) - k, RA, 0.385f, 1.015f);
        m.Mit("ladung", "auflieger", Ladepunkt - k, Ladung);
        m.Punkt("drehachse", "zugmaschine", new Vector3(X(Hinten), R, 0)).Punkt("kupplung", "zugmaschine", k).Punkt("ladepunkt", "auflieger", Ladepunkt - k).Punkt("fahrersitz", "zugmaschine", Sitz);
        m.Paar("lampe_vorn", "zugmaschine", new Vector3(X(0.0f), 0.82f, 0.83f)).Paar("lampe_hinten", "auflieger", new Vector3(-Laenge / 2 + 0.02f, 0.50f, 0.95f) - k);
        return _m = m;
    }

    /// <summary>Schlichter Container für die Datei, in der dritten Farbe. Im Spiel steht dort ein echter mit Gestaltung und Nummer.</summary>
    private static Werkstueck Ladung(int stufe)
    {
        var w = new Werkstueck();
        using (w.Aus(Werkstueck.Wahl(3), Stoff.Lack, 0.5f))
        {
            w.Setze(Containermodell.Baue(Containermodell.L40, Containermodell.Normal, stufe == 0 ? 1 : 2), Transform3D.Identity);
            var f = w.Daten(Blatt.Fest).Farben; var eins = Werkstueck.Wahl(1); var drei = Werkstueck.Wahl(3);
            for (int i = 0; i < f.Count; i++) if (Mathf.Abs(f[i].A - eins.A) < 0.01f) f[i] = new Color(f[i].R, f[i].G, f[i].B, drei.A);
            if (stufe > 0) return w;
            // Sicken als eine gefaltete Bahn je Wand
            float l = Containermodell.L40 / 2 - 0.15f, z = Containermodell.B / 2 - 0.004f, o = Containermodell.Normal - 0.10f;
            const int n = 42;
            foreach (int s in PM)
                for (int i = 0; i < n; i++)
                {
                    float b = 2 * l / n, x = -l + i * b;
                    var q = new[] { new Vector2(x, 0.002f), new(x + b * 0.30f, 0.002f), new(x + b * 0.45f, 0.030f), new(x + b * 0.85f, 0.030f), new(x + b, 0.002f) };
                    for (int k = 0; k < 4; k++) { Vector3 P(Vector2 p, float y) => new(p.X, y, s * (z - 0.034f + p.Y)); w.Platte(P(q[k], 0.17f), P(q[k + 1], 0.17f), P(q[k + 1], o), P(q[k], o), new Vector3(x + b / 2, 1.3f, 0)); }
                }
        }
        // Türen: vier Stangen mit Griffen
        using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.4f)) foreach (float z in new[] { -0.90f, -0.32f, 0.32f, 0.90f }) { w.Rohr(new(-6.080f, 0.10f, z), new(-6.080f, 2.48f, z), 0.014f, 5); w.Quader(new Vector3(-6.085f, 1.05f, z + 0.12f), new Vector3(0.015f, 0.03f, 0.30f), 0); }
        return w;
    }

    private static Werkstueck Zug(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.30f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        Color lack = Werkstueck.Wahl(1), dunkel = Werkstueck.Wahl(2);
        int n = nah ? 4 : mittel ? 2 : 1;
        // ---- Kabine: Ringe von unten nach oben. Marke „seite1“ ist das Türfenster, „vorn“ und „eckev“ die Frontscheibe
        (Vector3[], string[]) K(float vorn, float hinten, float y, float breit, float rv = 0.26f) => Ring(X(hinten), X(vorn + 0.03f), breit / 2, y, rv, 0.10f, n, X(0.62f), X(1.55f));
        w.Miss("Kabine", () =>
        {
            using (w.Aus(lack, Stoff.Lack, 0.25f))
            {
                var r = new[] { K(0.03f, 2.30f, 1.12f, 2.46f), K(0.005f, 2.30f, 1.50f, 2.5f), K(0.03f, 2.30f, 2.02f, 2.5f), K(0.17f, 2.30f, 2.98f, 2.44f), K(0.24f, 2.30f, 3.16f, 2.42f), K(0.46f, 2.30f, 3.42f, 2.30f, 0.34f), K(0.72f, 2.26f, Hoch, 2.10f, 0.36f) };
                if (!mittel) r = new[] { r[0], r[2], r[3], r[6] };
                int fenster = mittel ? 2 : 1;
                Haut(w, r, (j, was) => j == fenster && was is "vorn" or "eckev" && j == fenster ? 1 : j == fenster && was == "seite1" ? 1 : 0, stufe, boden: mittel);
                if (!mittel) using (w.Aus(Farben.Schwarz, Stoff.Kunststoff, 0.2f)) w.Quader(X(0.62f), X(0.50f), 2.0f, 2.6f, -1.48f, 1.48f, 0); // beide Spiegel, der Rest steckt in der Kabine
            }
            // Untere Schürze und Stoßstange, seitlich für das Rad ausgeschnitten
            using (w.Aus(lack, Stoff.Lack, 0.55f))
            {
                (Vector3[], string[]) S(float vorn, float y) => Ring(X(0.74f), X(vorn + 0.03f), 1.25f, y, 0.26f, 0.02f, n);
                if (!mittel) w.Quader(X(0.74f), X(0.0f), 0.33f, 1.12f, -1.25f, 1.25f, 0);
                else Haut(w, new[] { S(0.10f, 0.33f), S(0.02f, 0.44f), S(0.0f, 0.72f), S(0.02f, 1.12f) }, (_, _) => 0, 1, false, false, true);
            }
        });
        if (mittel)
        {
            // Innenraum
            using (w.Aus(Innen, Stoff.Matt, 0.1f))
            {
                w.Quader(X(2.25f), X(0.2f), 1.30f, 1.36f, -1.18f, 1.18f, 0);
                w.Quader(new Vector3(X(0.52f), 1.90f, 0), new Vector3(0.52f, 0.26f, 2.25f), nah ? 0.05f : 0);
                w.Quader(X(2.25f), X(1.82f), 1.46f, 2.0f, -1.15f, 1.15f, 0); // Liege
                w.Quader(Sitz + new Vector3(0.02f, -0.07f, 1.24f), new Vector3(0.5f, 0.13f, 0.5f), 0); w.Quader(Sitz + new Vector3(-0.3f, 0.32f, 1.24f), new Vector3(0.12f, 0.75f, 0.48f), 0);
            }
            Lenkplatz(w, Sitz, nah);
        }
        // ---- Front: dunkles Feld mit Lamellen, Leuchten in V-Form, Sonnenblende
        using (w.Aus(dunkel, Stoff.Kunststoff, 0.35f))
        {
            using (w.Bei(NachVorn(Vector3.Zero)))
            {
                // Umriss in z und y, von vorn gesehen. Das Feld liegt fast bündig, der Rahmen in Wagenfarbe steht davor
                Vector2[] halb = { new(0.44f, 0.47f), new(0.53f, 0.54f), new(0.57f, 1.00f), new(0.64f, 1.52f), new(0.60f, 1.61f), new(0.52f, 1.64f) };
                var u = halb.Concat(halb.Reverse().Select(p => new Vector2(-p.X, p.Y))).ToArray();
                w.Prisma(mittel ? u : new[] { halb[0], halb[3], halb[5], u[6], u[8], u[11] }, X(0.08f), X(0.026f), 0);
                if (nah)
                {
                    using (w.Aus(lack, Stoff.Lack, 0.3f)) for (int i = 0; i < u.Length; i++) { var a = u[i]; var b = u[(i + 1) % u.Length]; w.Traeger(new(a.X, a.Y, X(0.026f)), new(b.X, b.Y, X(0.026f)), 0.045f, 0.026f, 0, Vector3.Back); }
                    using (w.Aus(new Color(0.30f, 0.31f, 0.32f), Stoff.Kunststoff, 0.3f)) for (int i = 0; i < 7; i++) { float y = 0.60f + i * 0.15f, h = Mathf.Lerp(0.53f, 0.64f, (y - 0.54f) / 0.98f); w.Traeger(new(-h + 0.03f, y, X(0.024f)), new(h - 0.03f, y, X(0.024f)), 0.03f, 0.018f, 0); }
                }
            }
            if (mittel) { w.Traeger(new(X(0.20f), 3.08f, -1.02f), new(X(0.20f), 3.08f, 1.02f), 0.02f, 0.10f, 0, new Vector3(-0.75f, 1, 0).Normalized()); w.Quader(X(0.30f), X(0.16f), 0.36f, 0.42f, -1.0f, 1.0f, 0.01f); }
        }
        foreach (int s in PM)
        {
            Leuchte(w, new Vector3(X(0.026f), 0.82f, s * 0.83f), new Vector3(0.05f, 0.13f, 0.26f), Farben.LichtKalt, 0.9f);
            if (!mittel) continue;
            using (w.Aus(Farben.Schwarz, Stoff.Kunststoff, 0.2f)) w.Quader(new Vector3(X(0.026f), 0.83f, s * 0.83f), new Vector3(0.04f, 0.34f, 0.36f), 0.012f);
            using (w.Aus(Farben.LichtKalt, Stoff.Leuchte, 0, 0.35f)) w.Traeger(new(X(0.020f), 0.975f, s * 0.99f), new(X(0.020f), 0.93f, s * 0.67f), 0.025f, 0.02f, 0, Vector3.Right);
            Leuchte(w, new Vector3(X(0.026f), 0.70f, s * 0.83f), new Vector3(0.05f, 0.04f, 0.26f), Farben.LichtGelb, 0.10f);
            // Spiegel, Türgriff, Türfuge, Stufen
            Spiegel(w, new Vector3(X(0.50f), 2.52f, s * 1.22f), Breite / 2 - 1.22f - 0.10f, s, 0.62f, nah);
            if (nah) using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.2f))
            {
                w.Quader(new Vector3(X(1.44f), 1.72f, s * 1.252f), new Vector3(0.22f, 0.045f, 0.016f), 0);
                foreach (float v in new[] { 0.56f, 1.62f }) w.Quader(new Vector3(X(v), 1.58f, s * 1.2495f), new Vector3(0.010f, 0.90f, 0.006f), 0);
                w.Rohr(new(X(0.050f), 2.08f, s * 0.75f), new(X(0.12f), 2.45f, s * 0.15f), 0.009f, 4);
            }
            using (w.Aus(dunkel, Stoff.Kunststoff, 0.6f))
            {
                foreach (float y in new[] { 0.42f, 0.72f, 1.01f }) w.Quader(X(0.75f), X(0.43f), y, y + 0.05f, s * 1.0f, s * 1.30f, 0);
                Kotfluegel(w, new Vector3(X(Vorderachse), R, s * 1.05f), 0.42f, 0.60f, nah ? 10 : 5, 0.0f, 0.95f);
            }
        }
        if (nah)
        {
            w.Schrift("NORDSPUR", NachVorn(new Vector3(X(0.030f), 1.84f, 0)), 0.13f, Farben.Weiss);
            foreach (int s in PM) w.Schrift("NORDSPUR", Seite(new Vector3(X(0.94f), 1.86f, s * 1.2525f), s), 0.085f, Farben.Weiss);
        }
        // ---- Dachspoiler
        using (w.Aus(lack, Stoff.Lack, 0.2f))
            if (mittel) w.Prisma(new Vector2[] { new(X(2.28f), Hoch - 0.02f), new(X(1.00f), Hoch - 0.02f), new(X(1.35f), Hoch + 0.12f), new(X(1.80f), Hoch + 0.255f), new(X(2.28f), Hoch + 0.30f) }, -0.98f, 0.98f, 0.05f);
        if (mittel) foreach (int s in PM) using (w.Aus(lack, Stoff.Lack, 0.3f)) // Seitenflügel, setzt die Kabinenwand ohne Stufe fort und läuft hinten ein
        {
            var hoch = new[] { (1.13f, 1.23f), (1.50f, 1.25f), (2.02f, 1.25f), (2.98f, 1.22f), (3.16f, 1.21f), (3.38f, 1.165f) }; var weg = new[] { (2.20f, 0.0f), (2.52f, 0.006f), (2.76f, 0.05f), (2.80f, 0.075f) };
            foreach (int seite in PM)
            {
                var p = new Vector3[hoch.Length, weg.Length];
                for (int j = 0; j < hoch.Length; j++) for (int i = 0; i < weg.Length; i++) p[j, i] = new Vector3(X(weg[i].Item1 - (j == hoch.Length - 1 ? 0.12f * i / 3 : 0)), hoch[j].Item1, s * (hoch[j].Item2 + 0.002f - weg[i].Item2 - (seite < 0 ? 0.035f : 0)));
                w.Gewebe(p, q => new Vector3(q.X, q.Y, seite > 0 ? 0 : s * 5));
            }
            using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.2f)) if (nah) { foreach (float v in new[] { 1.72f, 2.12f }) w.Quader(new Vector3(X(v), 1.42f, s * 1.2495f), new Vector3(0.008f, 0.42f, 0.006f), 0); foreach (float y in new[] { 1.21f, 1.63f }) w.Quader(new Vector3(X(1.92f), y, s * 1.2495f), new Vector3(0.40f, 0.008f, 0.006f), 0); w.Quader(new Vector3(X(1.92f), 1.56f, s * 1.2535f), new Vector3(0.10f, 0.03f, 0.008f), 0); w.Quader(X(0.76f), X(0.42f), 0.40f, 1.06f, s * 1.247f, s * 1.254f, 0); }
        }
        // ---- Rahmen, Tanks, Verkleidung
        using (w.Aus(Farben.Rahmen, Stoff.Lack, 0.8f))
        {
            if (mittel) foreach (int s in PM) w.Quader(X(5.72f), X(0.9f), 0.66f, 0.93f, s * 0.36f, s * 0.44f, 0);
            if (mittel) foreach (float v in new[] { 2.7f, 3.7f, 5.68f }) w.Quader(X(v) - 0.05f, X(v) + 0.05f, 0.68f, 0.90f, -0.36f, 0.36f, 0);
        }
        foreach (int s in PM)
        {
            using (w.Aus(new Color(0.66f, 0.67f, 0.68f), Stoff.Stahl, 0.5f)) if (s < 0 || !mittel) w.Quader(X(4.10f), X(2.42f), 0.40f, 0.98f, s * 0.62f, s * 1.20f, mittel ? 0.09f : 0);
            if (s > 0 && mittel) using (w.Aus(lack, Stoff.Lack, 0.5f)) { w.Quader(X(4.10f), X(2.42f), 0.36f, 1.02f, 0.62f, 1.22f, 0.05f); if (nah) for (int i = 0; i < 3; i++) using (w.Aus(dunkel, Stoff.Kunststoff, 0.5f)) w.Quader(X(3.98f), X(2.54f), 0.48f + i * 0.17f, 0.50f + i * 0.17f, 1.21f, 1.226f, 0); }
            if (nah && s < 0) using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) foreach (float v in new[] { 2.75f, 3.25f, 3.77f }) w.Quader(X(v) - 0.03f, X(v) + 0.03f, 0.395f, 0.985f, -1.206f, -0.614f, 0.09f);
            if (mittel) using (w.Aus(dunkel, Stoff.Kunststoff, 0.7f)) { Kotfluegel(w, new Vector3(X(Hinten), R, s * 0.88f), 0.66f, 0.60f, nah ? 8 : 4, 0.05f, 0.95f); w.Quader(X(5.52f), X(5.50f), 0.24f, 0.72f, s * 0.58f, s * 1.20f, 0); }
            if (mittel) Leuchte(w, new Vector3(X(5.74f), 0.78f, s * 0.85f), new Vector3(0.03f, 0.10f, 0.34f), Farben.LichtRot, 0.12f);
        }
        // ---- Sattelplatte
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.7f))
        {
            w.Quader(X(Kupplung) - 0.42f, X(Kupplung) + 0.36f, Aufsattel - 0.10f, Aufsattel - 0.005f, -0.45f, 0.45f, mittel ? 0.02f : 0);
            if (mittel) foreach (int s in PM) w.Quader(X(Kupplung) - 0.14f, X(Kupplung) + 0.14f, 0.90f, 1.05f, s * 0.30f, s * 0.46f, 0);
        }
        if (nah) // Leitungen hinter der Kabine
        {
            Color[] f = { new(0.60f, 0.08f, 0.06f), new(0.80f, 0.62f, 0.06f), Farben.Schwarz };
            for (int i = 0; i < 3; i++) using (w.Aus(f[i], Stoff.Matt, 0.2f))
                w.Leitung(Enumerable.Range(0, 49).Select(k => { float t = k / 48f, a = t * Mathf.Tau * 7; return new Vector3(X(2.32f), 2.05f, -0.2f + i * 0.2f).Lerp(new Vector3(X(Start + 0.02f), 1.35f, -0.18f + i * 0.18f), t) + new Vector3(0, -0.5f * t * (1 - t) + Mathf.Cos(a) * 0.035f, Mathf.Sin(a) * 0.035f); }).ToList(), 0.008f, 3);
        }
        return w;
    }

    private static Werkstueck Chassis(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.65f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        using var _ = w.Bei(-X(Kupplung), -Aufsattel, 0);
        var lack = Werkstueck.Wahl(2);
        float vorn = X(Start), hinten = -Laenge / 2, o = Platte;
        using (w.Aus(lack, Stoff.Lack, 0.6f))
        {
            foreach (int s in PM)
            {
                float z = s * 0.47f;
                if (!mittel) { w.Quader(hinten + 0.05f, vorn, 0.85f, o - 0.01f, z - 0.07f, z + 0.07f, 0); continue; }
                float knick = vorn - 2.75f;
                w.DoppelT(new(vorn, o - 0.065f, z), new(knick, o - 0.065f, z), 0.14f, 0.13f, 0.016f);
                w.Prisma(new Vector2[] { new(knick, o), new(knick, o - 0.13f), new(knick - 0.55f, o - 0.40f), new(knick - 0.55f, o) }, z - 0.01f, z + 0.01f, 0);
                w.DoppelT(new(knick - 0.53f, o - 0.20f, z), new(hinten + 0.1f, o - 0.20f, z), 0.14f, 0.40f, 0.016f);
                w.Traeger(new(knick, o - 0.13f, z), new(knick - 0.55f, o - 0.40f, z), 0.14f, 0.016f, 0);
                // Stützen
                w.Quader(X(Start + 3.75f), X(Start + 3.61f), 0.40f, o - 0.12f, s * 0.80f, s * 0.94f, 0.01f); w.Quader(X(Start + 3.80f), X(Start + 3.56f), 0.34f, 0.39f, s * 0.75f, s * 0.99f, 0);
                if (nah) w.Traeger(new(X(Start + 3.68f), 0.62f, s * 0.86f), new(X(Start + 4.5f), 0.95f, s * 0.50f), 0.05f, 0.05f, 0);
                // Unterfahrschutz an der Seite, dahinter Staukiste
                using (w.Aus(new Color(0.70f, 0.71f, 0.72f), Stoff.Stahl, 0.6f)) foreach (float y in new[] { 0.50f, 0.78f }) w.Quader(X(Start + 7.05f), X(Start + 4.10f), y, y + 0.10f, s * 1.18f, s * 1.205f, 0);
                foreach (float v in new[] { 4.4f, 5.6f, 6.75f }) w.Traeger(new(X(Start + v), 0.52f, s * 1.17f), new(X(Start + v), o - 0.16f, s * 0.95f), 0.05f, 0.05f, 0);
            }
            foreach (float v in new[] { 0.10f, 12.09f }) w.Quader(X(Start + v) - 0.10f, X(Start + v) + 0.10f, o - 0.15f, o - 0.002f, -1.20f, 1.20f, mittel ? 0.012f : 0);
            if (mittel) for (int i = 0; i < 7; i++) { float x = X(Start + 1.2f + i * 1.55f); w.Quader(x - 0.03f, x + 0.03f, o - 0.14f, o - 0.05f, -1.12f, 1.12f, 0); }
            if (mittel) { w.Quader(X(Kupplung) - 0.55f, X(Kupplung) + 0.6f, o - 0.128f, o - 0.115f, -0.5f, 0.5f, 0); w.Rohr(new(X(Start + 3.68f), 0.86f, -0.8f), new(X(Start + 3.68f), 0.86f, 0.8f), 0.025f, 6); }
        }
        for (int i = 0; i < 3 && mittel; i++) // Achsträger, Luftbälge, Kotflügel
        {
            float x = X(Kupplung + Aggregat + (i - 1) * (i == 0 ? 1.41f : 1.31f));
            foreach (int s in PM)
            {
                using (w.Aus(Farben.Schwarz, Stoff.Kunststoff, 0.7f)) Kotfluegel(w, new Vector3(x, RA, s * 1.0f), 0.42f, 0.56f, nah ? 6 : 3, 0.18f, 0.82f, nah ? 0.02f : 0);
                using (w.Aus(Farben.Rahmen, Stoff.Lack, 0.7f)) { w.Traeger(new(x + 0.50f, 0.72f, s * 0.47f), new(x - 0.38f, 0.44f, s * 0.47f), 0.08f, 0.07f, 0); if (nah) w.Quader(new Vector3(x + 0.5f, 0.80f, s * 0.47f), new Vector3(0.12f, 0.25f, 0.13f), 0); }
                if (nah) using (w.Aus(Farben.Gummi, Stoff.Gummi, 0.6f)) w.Rohr(new(x - 0.36f, 0.48f, s * 0.47f), new(x - 0.36f, 0.86f, s * 0.47f), 0.12f, 10, fase: 0.03f);
            }
        }
        // ---- Heck
        using (w.Aus(lack, Stoff.Lack, 0.7f)) w.Quader(hinten + 0.02f, hinten + 0.13f, 0.40f, 0.60f, -1.22f, 1.22f, mittel ? 0.01f : 0);
        if (mittel) using (w.Aus(lack, Stoff.Lack, 0.7f)) foreach (int s in PM) w.Quader(hinten + 0.04f, hinten + 0.14f, 0.58f, o - 0.14f, s * 0.62f, s * 0.74f, 0);
        if (nah) using (w.Aus(Farben.Weiss, Stoff.Lack, 0.4f)) w.Quader(hinten + 0.006f, hinten + 0.02f, 0.44f, 0.56f, -0.26f, 0.26f, 0);
        foreach (int s in PM)
        {
            Leuchte(w, new Vector3(hinten + 0.015f, 0.50f, s * 0.95f), new Vector3(0.03f, 0.13f, 0.42f), Farben.LichtRot, 0.16f);
            if (nah) { Leuchte(w, new Vector3(hinten + 0.012f, 0.50f, s * 0.78f), new Vector3(0.024f, 0.10f, 0.09f), Farben.LichtGelb, 0.06f); for (int i = 0; i < 5; i++) Leuchte(w, new Vector3(vorn - 1.2f - i * 2.5f, o - 0.09f, s * 1.13f), new Vector3(0.10f, 0.04f, 0.03f), Farben.LichtGelb, 0.06f); }
            // Verriegelung für den Container
            if (nah) using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f)) foreach (float v in new[] { 0.10f, 12.09f }) w.Quader(new Vector3(X(Start + v), o - 0.08f, s * 1.205f), new Vector3(0.14f, 0.14f, 0.03f), 0);
        }
        return w;
    }
}
