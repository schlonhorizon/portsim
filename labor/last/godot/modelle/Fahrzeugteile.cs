using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

/// <summary>Bausteine, die sich alle Fahrzeuge teilen: Räder, Achsen, gerundete Kabinen, Kotflügel, Leuchten. Vorn ist +x, rechts ist +z.</summary>
public static class Fahrzeugteile
{
    public static readonly int[] PM = { -1, 1 };
    public static readonly Color Scheibe = new(0.42f, 0.50f, 0.50f), Felge = new(0.74f, 0.75f, 0.74f), Innen = new(0.14f, 0.145f, 0.155f);
    /// <summary>Kennzahl für die Lauffläche: Der Shader zeichnet dort Stollen um die Achse des Bauteils.</summary>
    private const float Profil = 0.3f;

    /// <summary>Rad mit Achse in z, Außenseite nach +z. „tief“ für die äußere Felge bei Zwillingsreifen, „innen“ für den verdeckten Reifen dahinter.</summary>
    public static Werkstueck Rad(float r, float breite, bool tief, int stufe, Color? felge = null, bool innen = false, float felgenmass = 0.56f)
    {
        var w = new Werkstueck();
        int n = stufe == 0 ? (r > 0.7f ? 28 : 20) : stufe == 1 ? 12 : 8;
        float b = breite / 2, f = felgenmass;
        using var _ = w.Bei(new Transform3D(new Basis(Vector3.Right, Mathf.Pi / 2), Vector3.Zero));
        using (w.Aus(Farben.Gummi, Stoff.Gummi, 0.7f, Profil))
        {
            if (stufe == 0) w.Drehteil(innen
                ? new Vector2[] { new(r * 0.93f, -b), new(r, -b * 0.78f), new(r, b * 0.78f), new(r * 0.93f, b) }
                : new Vector2[] { new(r * 0.80f, -b), new(r * 0.96f, -b * 0.92f), new(r, -b * 0.74f), new(r, b * 0.74f), new(r * 0.96f, b * 0.92f), new(r * 0.80f, b), new(r * (f + 0.03f), b * 0.90f) }, n, 40);
            else if (stufe == 1) w.Drehteil(innen ? new Vector2[] { new(r, -b), new(r, b) } : new Vector2[] { new(r, -b), new(r, b * 0.8f), new(r * 0.88f, b), new(r * f, b * 0.88f) }, n, 50);
            else if (!innen) w.Drehteil(new Vector2[] { new(r, -b), new(r, b) }, n, 60);
        }
        if (innen) { using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.8f)) if (stufe == 0) w.Drehteil(new Vector2[] { new(0, -b * 0.35f), new(r * 0.55f, -b * 0.35f), new(r * 0.93f, -b * 0.95f) }, n, 40); return w; }
        bool flach = felge != null; // Baumaschinen: Nabe liegt innerhalb der Reifenbreite
        using (w.Aus(felge ?? Felge, Stoff.Lack, 0.7f))
        {
            float a = r * f;
            if (stufe == 2) { using (w.Aus(felge == null ? new Color(0.42f, 0.42f, 0.42f) : felge.Value.Lerp(Farben.Gummi, 0.4f), Stoff.Lack, 0.7f)) w.Drehteil(new Vector2[] { new(r, b), new(0, b) }, n, 60); return w; }
            var p = tief
                ? new Vector2[] { new(a * 1.06f, b * 0.90f), new(a * 0.96f, b * 0.84f), new(a * 0.90f, b * 0.25f), new(a * 0.76f, -b * 0.05f), new(a * 0.40f, -b * 0.05f) }
                : new Vector2[] { new(a * 1.06f, b * 0.90f), new(a * 0.97f, b * 0.84f), new(a * 0.86f, b * 0.42f), new(a * 0.68f, b * (flach ? 0.34f : 0.60f)), new(a * 0.44f, b * (flach ? 0.45f : 0.90f)) };
            if (stufe == 1) p = new[] { p[0], p[2], p[4] with { X = 0 } };
            w.Drehteil(p, n, 40);
            if (stufe > 0) return w;
        }
        float nabe = tief ? -b * 0.05f : b * (flach ? 0.45f : 0.90f), na = r * f * 0.42f;
        using (w.Aus(Farben.Rahmen, Stoff.Lack, 0.7f)) w.Drehteil(new Vector2[] { new(na, nabe - 0.02f), new(na, nabe + b * 0.35f), new(na * 0.75f, nabe + b * 0.45f), new(0, nabe + b * 0.48f) }, 12, 30);
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f))
            for (int i = 0; i < 8; i++)
            {
                float w1 = Mathf.Tau * i / 8, q = r * f * 0.58f;
                w.Rohr(new(Mathf.Cos(w1) * q, tief ? -b * 0.08f : b * (flach ? 0.30f : 0.66f), Mathf.Sin(w1) * q), new(Mathf.Cos(w1) * q, tief ? b * 0.03f : b * (flach ? 0.47f : 0.86f), Mathf.Sin(w1) * q), r * 0.030f, 4);
            }
        return w;
    }

    private static readonly Basis Um = new(Vector3.Up, Mathf.Pi);

    /// <summary>Radsatz als eigenes Bauteil: beide Seiten drehen gemeinsam um die Achse. „spur“ ist der Abstand der äußeren Reifenmitte von der Fahrzeugmitte.</summary>
    public static Modell Radsatz(this Modell m, string name, string eltern, Vector3 ort, float r, float breite, float spur, float zwilling = 0, Color? felge = null, float felgenmass = 0.56f) => m.Mit(name, eltern, ort, s =>
    {
        var w = new Werkstueck();
        var aussen = Rad(r, breite, zwilling > 0, s, felge, false, felgenmass);
        var innen = zwilling > 0 && s < 1 ? Rad(r, breite, true, s, felge, true) : null;
        foreach (int q in PM)
        {
            var b = q > 0 ? Basis.Identity : Um;
            w.Setze(aussen, new Transform3D(b, new Vector3(0, 0, q * spur)));
            if (innen != null) w.Setze(innen, new Transform3D(b, new Vector3(0, 0, q * (spur - zwilling))));
        }
        if (s < 2) using (w.Aus(Farben.Rahmen, Stoff.Lack, 0.8f)) w.Rohr(new(0, 0, -spur + zwilling), new(0, 0, spur - zwilling), r * 0.16f, 8, deckel: false);
        return w;
    });

    /// <summary>Gelenktes Vorderradpaar: je Seite ein Lenkpunkt und darin das drehende Rad.</summary>
    public static Modell Lenkachse(this Modell m, string eltern, Vector3 ort, float r, float breite, float spur, Color? felge = null, string rad = "rad_vorn", string lenkung = "lenkung", float felgenmass = 0.56f, Func<int, int, Werkstueck>? gabel = null)
    {
        foreach (int q in PM)
        {
            string seite = q < 0 ? "links" : "rechts";
            m.Mit($"{lenkung}_{seite}", eltern, ort + new Vector3(0, 0, q * spur), gabel == null ? null : s => gabel(s, q));
            m.Mit($"{rad}_{seite}", $"{lenkung}_{seite}", Vector3.Zero, s => { var w = new Werkstueck(); w.Setze(Rad(r, breite, false, s, felge, false, felgenmass), new Transform3D(q > 0 ? Basis.Identity : Um, Vector3.Zero)); return w; });
        }
        return m;
    }

    /// <summary>Punkte für Leuchten links und rechts.</summary>
    public static Modell Paar(this Modell m, string name, string eltern, Vector3 rechts) => m.Punkt(name + "_links", eltern, rechts * new Vector3(1, 1, -1)).Punkt(name + "_rechts", eltern, rechts);

    /// <summary>Gebogener Kotflügel über einem Rad. Winkel als Anteil von 180 Grad, 0 ist vorn.</summary>
    public static void Kotfluegel(Werkstueck w, Vector3 mitte, float breite, float r, int n, float von, float bis, float dick = 0.03f)
    {
        var p = new Vector3[n + 1, 4];
        for (int i = 0; i <= n; i++)
        {
            float a = Mathf.Pi * Mathf.Lerp(von, bis, (float)i / n);
            Vector3 P(float q, float z) => mitte + new Vector3(Mathf.Cos(a) * q, Mathf.Sin(a) * q, z);
            p[i, 0] = P(r - dick, -breite / 2); p[i, 1] = P(r, -breite / 2); p[i, 2] = P(r, breite / 2); p[i, 3] = P(r - dick, breite / 2);
        }
        w.Gewebe(p, _ => mitte);
        if (dick > 0) for (int i = 0; i < n; i++) w.Platte(p[i, 0], p[i + 1, 0], p[i + 1, 3], p[i, 3], p[i, 0] + (p[i, 0] - mitte));
    }

    // ---------------------------------------------------------------- Gerundete Körper aus Ringen

    /// <summary>Waagrechter Ring mit gerundeten Ecken. „seiten“ sind Teilungen der Seitenwände in x, von vorn nach hinten. Die Marken sagen, was zwischen zwei Punkten liegt.</summary>
    public static (Vector3[] P, string[] Marke) Ring(float hinten, float vorn, float halb, float y, float rv, float rh, int n, params float[] seiten)
    {
        var p = new List<Vector3>(); var m = new List<string>();
        for (int i = 0; i <= n; i++) { float a = Mathf.Pi / 2 * i / n; p.Add(new(vorn - rv + rv * Mathf.Cos(a), y, halb - rv + rv * Mathf.Sin(a))); m.Add(i < n ? "eckev" : "seite0"); }
        for (int i = 0; i < seiten.Length; i++) { p.Add(new(seiten[i], y, halb)); m.Add($"seite{i + 1}"); }
        for (int i = 0; i <= n; i++) { float a = Mathf.Pi / 2 * (1 + (float)i / n); p.Add(new(hinten + rh + rh * Mathf.Cos(a), y, halb - rh + rh * Mathf.Sin(a))); m.Add(i < n ? "eckeh" : "hinten"); }
        int k = p.Count;
        for (int i = k - 1; i >= 0; i--) p.Add(p[i] * new Vector3(1, 1, -1));
        for (int i = k - 2; i >= 0; i--) m.Add(m[i]);
        m.Add("vorn");
        return (p.ToArray(), m.ToArray());
    }

    /// <summary>Spannt eine Haut über Ringe, von unten nach oben. „wahl“ gibt je Höhenlage und Marke: 0 Fläche, 1 Glas, 2 offen, 3 dunkle Fläche.</summary>
    public static void Haut(Werkstueck w, IReadOnlyList<(Vector3[] P, string[] Marke)> ringe, Func<int, string, int> wahl, int stufe, bool deckel = true, bool futter = true, bool boden = false)
    {
        int n = ringe[0].P.Length, h = ringe.Count;
        var fl = new Vector3[h - 1, n];
        for (int j = 0; j < h - 1; j++) for (int i = 0; i < n; i++)
        {
            int k = (i + 1) % n;
            Vector3 a = ringe[j].P[i], b = ringe[j].P[k], c = ringe[j + 1].P[k], d = ringe[j + 1].P[i];
            fl[j, i] = (c - a).Cross(d - b).Normalized();
            if (fl[j, i].Dot((a + b + c + d) / 4 - Mitte(j)) < 0) fl[j, i] = -fl[j, i];
        }
        Vector3 Mitte(int j) { Vector3 s = Vector3.Zero; foreach (var q in ringe[j].P) s += q; foreach (var q in ringe[j + 1].P) s += q; return s / (2 * n); }
        Vector3 N(int j, int i, int ej, int ei) // Normale der Ecke (ej, ei) aus Sicht der Fläche (j, i)
        {
            var s = Vector3.Zero;
            for (int dj = -1; dj <= 0; dj++) for (int di = -1; di <= 0; di++)
            {
                int q = ej + dj; if (q < 0 || q >= h - 1) continue;
                var f = fl[q, (ei + di + n) % n];
                if (f.Dot(fl[j, i]) > 0.80f) s += f;
            }
            return s.LengthSquared() > 1e-6f ? s.Normalized() : fl[j, i];
        }
        for (int j = 0; j < h - 1; j++) for (int i = 0; i < n; i++)
        {
            int art = wahl(j, ringe[j].Marke[i]);
            if (art == 2) continue;
            int k = (i + 1) % n;
            Vector3 a = ringe[j].P[i], b = ringe[j].P[k], c = ringe[j + 1].P[k], d = ringe[j + 1].P[i];
            void Flaeche() => w.Viereck(a, b, c, d, N(j, i, j, i), N(j, i, j, k), N(j, i, j + 1, k), N(j, i, j + 1, i));
            if (art == 1) using (w.Aus(Scheibe, Stoff.Matt, 0, 1, stufe == 2 ? Blatt.Fest : Blatt.Glas)) Flaeche();
            else if (art == 3) using (w.Aus(Farben.Schwarz, Stoff.Kunststoff, 0.3f)) Flaeche();
            else Flaeche();
            if (art != 1 && futter && stufe == 0)
                using (w.Aus(new Color(0.24f, 0.245f, 0.25f), Stoff.Matt, 0)) { var o = fl[j, i] * -0.035f; w.Viereck(a + o, b + o, c + o, d + o, -fl[j, i]); }
        }
        void Kappe(Vector3[] p, Vector3 nach) { var m = p.Aggregate(Vector3.Zero, (x, y) => x + y) / n; for (int i = 0; i < n; i += 2) w.Viereck(m, p[i], p[(i + 1) % n], p[(i + 2) % n], nach); }
        if (deckel) Kappe(ringe[h - 1].P, Vector3.Up);
        if (boden) Kappe(ringe[0].P, Vector3.Down);
    }

    /// <summary>Sitz mit Lenkrad davor. Passt zur Haltung „mensch-sitzend-lenkrad“.</summary>
    public static void Lenkplatz(Werkstueck w, Vector3 sitz, bool nah)
    {
        using var _ = w.Aus(Innen, Stoff.Matt, 0.1f);
        float f = nah ? 0.03f : 0;
        w.Quader(sitz + new Vector3(0.02f, -0.07f, 0), new Vector3(0.50f, 0.13f, 0.50f), f);
        w.Traeger(sitz + new Vector3(-0.25f, -0.05f, 0), sitz + new Vector3(-0.36f, 0.58f, 0), 0.48f, 0.11f, f, Vector3.Left);
        w.Quader(sitz + new Vector3(-0.38f, 0.70f, 0), new Vector3(0.09f, 0.18f, 0.26f), f);
        w.Quader(sitz + new Vector3(0, -0.30f, 0), new Vector3(0.30f, 0.34f, 0.30f), 0);
        var m = sitz + new Vector3(0.50f, 0.36f, 0);
        w.Rohr(sitz + new Vector3(0.78f, -0.1f, 0), m, 0.03f, 6);
        if (nah) using (w.Bei(new Transform3D(new Basis(Vector3.Forward, -0.62f), m))) w.Leitung(Enumerable.Range(0, 17).Select(i => new Vector3(Mathf.Cos(i * Mathf.Tau / 16) * 0.21f, 0, Mathf.Sin(i * Mathf.Tau / 16) * 0.21f)).ToList(), 0.015f, 5);
    }

    /// <summary>Außenspiegel an einem Bügel. „s“ ist die Seite.</summary>
    public static void Spiegel(Werkstueck w, Vector3 an, float weit, int s, float hoch = 0.42f, bool nah = true)
    {
        using (w.Aus(Farben.Schwarz, Stoff.Kunststoff, 0.2f))
        {
            var m = an + new Vector3(0.10f, 0, s * weit);
            w.Quader(m, new Vector3(0.10f, hoch, 0.20f), nah ? 0.03f : 0);
            foreach (float y in nah ? new[] { hoch * 0.42f, -hoch * 0.42f } : new[] { 0f }) w.Rohr(an + new Vector3(0, y, 0), m + new Vector3(0, y, -s * 0.08f), 0.014f, 5);
            if (nah) using (w.Aus(new Color(0.55f, 0.60f, 0.64f), Stoff.Stahl, 0)) w.Quader(m + new Vector3(-0.052f, 0, 0), new Vector3(0.004f, hoch * 0.86f, 0.16f), 0);
        }
    }

    public static void Rundumlicht(Werkstueck w, Vector3 fuss, bool nah)
    {
        using (w.Aus(Farben.Schwarz, Stoff.Matt)) w.Rohr(fuss, fuss + Vector3.Up * 0.04f, 0.075f, nah ? 10 : 6);
        using (w.Aus(Farben.LichtGelb, Stoff.Leuchte, 0, 0)) w.Rohr(fuss + Vector3.Up * 0.04f, fuss + Vector3.Up * 0.16f, 0.058f, nah ? 12 : 6, 0.045f);
    }

    /// <summary>Leuchte als flacher Körper auf einer Fläche, die nach vorn oder hinten zeigt.</summary>
    public static void Leuchte(Werkstueck w, Vector3 mitte, Vector3 groesse, Color farbe, float staerke) { using (w.Aus(farbe, Stoff.Leuchte, 0, staerke)) w.Quader(mitte, groesse, 0); }

    /// <summary>Zylinder und Kolbenstange zwischen zwei Punkten.</summary>
    public static void Hydraulik(Werkstueck w, Vector3 von, Vector3 nach, float r, float teil, Color farbe, int stufe, float rs = 0)
    {
        int n = stufe == 0 ? 12 : stufe == 1 ? 7 : 4;
        var m = von.Lerp(nach, teil);
        using (w.Aus(farbe, Stoff.Lack, 0.5f)) w.Rohr(von, m, r, n);
        using (w.Aus(new Color(0.78f, 0.79f, 0.80f), Stoff.Stahl, 0.05f)) w.Rohr(m, nach, rs > 0 ? rs : r * 0.6f, n, deckel: false);
        if (stufe == 0) using (w.Aus(farbe, Stoff.Lack, 0.5f)) { var d = (nach - von).Normalized(); w.Rohr(m - d * 0.03f, m + d * 0.03f, r * 1.12f, n); }
    }

    public static Transform3D Seite(Vector3 ort, int s) => new(new Basis(Vector3.Up, s > 0 ? 0 : Mathf.Pi), ort);
    public static Transform3D NachVorn(Vector3 ort) => new(new Basis(Vector3.Up, Mathf.Pi / 2), ort);
    public static Transform3D NachHinten(Vector3 ort) => new(new Basis(Vector3.Up, -Mathf.Pi / 2), ort);
}
