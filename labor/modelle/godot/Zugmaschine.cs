using System;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

/// <summary>
/// Terminalzugmaschine nach R19: 5,25 × 2,55 × 3,35 m, halbe Kabine links, Motorhaube rechts, hebbare Sattelplatte.
/// Vorn ist +x, rechts ist +z. Ursprung am Boden in der Mitte des Fahrzeugs. Der Anhänger hat denselben Ursprung, damit beide zusammenpassen.
/// </summary>
public static class Zugmaschine
{
    public const float Sattel = -1.45f, SattelHoehe = 1.22f, Ladehoehe = 1.42f, Lademitte = -6.62f;
    private static readonly Color Kabine = new(0.86f, 0.865f, 0.85f), Streifen = Farben.KranRot, Dunkel = Farben.Rahmen;

    /// <summary>Rad mit Achse in z, Außenseite nach +z. „tief“ für die äußere Felge bei Zwillingsreifen.</summary>
    public static Werkstueck Rad(float r, float breite, bool tief, int stufe)
    {
        var w = new Werkstueck();
        int seiten = stufe == 0 ? 40 : stufe == 1 ? 16 : 10;
        float b = breite / 2;
        using var _ = w.Bei(new Transform3D(new Basis(Vector3.Right, Mathf.Pi / 2), Vector3.Zero));
        using (w.Aus(Farben.Gummi, Stoff.Gummi, 0.8f))
        {
            if (stufe == 0)
            {
                var p = new System.Collections.Generic.List<Vector2> { new(r * 0.57f, -b * 0.85f), new(r * 0.66f, -b * 0.98f), new(r * 0.86f, -b), new(r * 0.965f, -b * 0.86f), new(r * 0.99f, -b * 0.72f) };
                foreach (float g in new[] { -0.42f, 0f, 0.42f }) { p.Add(new(r, b * (g - 0.09f))); p.Add(new(r * 0.972f, b * (g - 0.055f))); p.Add(new(r * 0.972f, b * (g + 0.055f))); p.Add(new(r, b * (g + 0.09f))); }
                p.AddRange(new Vector2[] { new(r * 0.99f, b * 0.72f), new(r * 0.965f, b * 0.86f), new(r * 0.86f, b), new(r * 0.66f, b * 0.98f), new(r * 0.57f, b * 0.85f) });
                w.Drehteil(p, seiten, 40);
                // Schulterstollen
                for (int i = 0; i < 40; i++)
                    foreach (int s in new[] { -1, 1 })
                        using (w.Bei(new Transform3D(new Basis(Vector3.Up, Mathf.Tau * (i + (s > 0 ? 0.5f : 0)) / 40), Vector3.Zero))) w.Quader(new Vector3(r * 0.983f, s * b * 0.83f, 0), new Vector3(r * 0.035f, b * 0.26f, r * 0.085f), 0);
            }
            else w.Drehteil(new Vector2[] { new(r * 0.57f, -b * 0.9f), new(r * 0.86f, -b), new(r, -b * 0.7f), new(r, b * 0.7f), new(r * 0.86f, b), new(r * 0.57f, b * 0.9f) }, seiten, 50);
        }
        using (w.Aus(new Color(0.74f, 0.75f, 0.74f), Stoff.Lack, 0.9f))
        {
            var felge = tief
                ? new Vector2[] { new(0, -b * 0.05f), new(r * 0.40f, -b * 0.05f), new(r * 0.47f, b * 0.05f), new(r * 0.52f, b * 0.55f), new(r * 0.545f, b * 0.86f), new(r * 0.58f, b * 0.88f) }
                : new Vector2[] { new(0, b * 0.95f), new(r * 0.30f, b * 0.92f), new(r * 0.38f, b * 0.60f), new(r * 0.47f, b * 0.42f), new(r * 0.53f, b * 0.60f), new(r * 0.545f, b * 0.86f), new(r * 0.58f, b * 0.88f) };
            w.Drehteil(felge.Reverse().ToArray(), seiten, 40);
        }
        if (stufe > 0) return w;
        using (w.Aus(Dunkel, Stoff.Lack, 0.8f)) w.Drehteil(new Vector2[] { new(r * 0.24f, -b * 0.1f), new(r * 0.24f, b * (tief ? 0.75f : 1.0f)), new(r * 0.20f, b * (tief ? 0.85f : 1.12f)), new(0, b * (tief ? 0.88f : 1.15f)) }, 20, 30);
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.6f)) w.Schraubenkranz(new Vector3(0, tief ? -b * 0.05f : b * 0.80f, 0), Vector3.Up, r * 0.335f, 10, 0.020f);
        using (w.Aus(Farben.Schwarz, Stoff.Matt))
            for (int i = 0; i < 8; i++)
            {
                float a = Mathf.Tau * (i + 0.5f) / 8;
                var m = new Vector3(Mathf.Cos(a) * r * 0.425f, tief ? b * 0.03f : b * 0.56f, Mathf.Sin(a) * r * 0.425f);
                w.Rohr(m - Vector3.Up * 0.01f, m + Vector3.Up * 0.012f, r * 0.045f, 10);
            }
        return w;
    }

    public static Werkstueck Baue(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.45f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        // ---- Räder: vorn einzeln, hinten Zwillinge
        var vorn = Rad(0.505f, 0.30f, false, stufe);
        var hinten = Rad(0.505f, 0.27f, true, stufe);
        var um = new Basis(Vector3.Up, Mathf.Pi);
        foreach (int s in new[] { -1, 1 })
        {
            var b = s > 0 ? Basis.Identity : um;
            w.Setze(vorn, new Transform3D(b, new Vector3(1.50f, 0.505f, s * 1.03f)));
            w.Setze(hinten, new Transform3D(b, new Vector3(Sattel, 0.505f, s * 1.13f)));
            w.Setze(hinten, new Transform3D(b, new Vector3(Sattel, 0.505f, s * 0.82f)));
        }
        // ---- Rahmen
        using (w.Aus(Dunkel, Stoff.Lack, 0.8f))
        {
            foreach (int s in new[] { -1, 1 }) w.Quader(-2.52f, 2.40f, 0.60f, 0.86f, s * 0.38f, s * 0.47f, 0.01f);
            w.Rohr(new(1.50f, 0.505f, -0.9f), new(1.50f, 0.505f, 0.9f), 0.07f, 10);
            w.Rohr(new(Sattel, 0.505f, -0.75f), new(Sattel, 0.505f, 0.75f), 0.10f, 12);
            if (mittel)
            {
                using (w.Bei(new Transform3D(new Basis(Vector3.Forward, Mathf.Pi / 2), new Vector3(Sattel, 0.505f, 0)))) w.Drehteil(new Vector2[] { new(0, -0.24f), new(0.16f, -0.2f), new(0.24f, -0.05f), new(0.24f, 0.05f), new(0.16f, 0.2f), new(0, 0.24f) }, 16, 60);
                w.Rohr(new(0.6f, 0.62f, 0), new(Sattel, 0.53f, 0), 0.055f, 8);
                foreach (float x in new[] { -2.4f, -0.75f, 0.3f, 1.05f }) w.Quader(x - 0.05f, x + 0.05f, 0.62f, 0.82f, -0.38f, 0.38f, 0.01f);
                foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) w.Quader(new Vector3(1.50f, 0.62f + i * 0.022f, s * 0.43f), new Vector3(0.95f - i * 0.17f, 0.018f, 0.08f), 0);
            }
            // Stoßstange vorn mit abgeschrägten Ecken
            using (w.Bei(new Transform3D(new Basis(Vector3.Right, Mathf.Pi / 2), new Vector3(0, 0.86f, 0))))
                w.Prisma(new Vector2[] { new(2.28f, -1.24f), new(2.46f, -1.24f), new(2.62f, -1.02f), new(2.62f, 1.02f), new(2.46f, 1.24f), new(2.28f, 1.24f) }, 0, 0.46f, 0.02f);
        }
        using (w.Aus(Farben.Gelb, Stoff.Warnstreifen, 0.5f)) w.Quader(2.60f, 2.628f, 0.42f, 0.54f, -0.98f, 0.98f, 0.004f);
        foreach (int s in new[] { -1, 1 })
        {
            w.Scheinwerfer(new Vector3(2.585f, 0.68f, s * 0.80f), Vector3.Right, 0.30f, 0.15f, Farben.LichtKalt, 0.9f);
            if (mittel) w.Scheinwerfer(new Vector3(2.585f, 0.68f, s * 0.565f), Vector3.Right, 0.10f, 0.10f, Farben.LichtGelb, 0.12f);
        }
        if (nah)
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) foreach (int s in new[] { -1, 1 }) w.Leitung(new Vector3[] { new(2.60f, 0.62f, s * 0.36f), new(2.70f, 0.62f, s * 0.36f), new(2.74f, 0.62f, s * 0.30f), new(2.70f, 0.62f, s * 0.24f), new(2.60f, 0.62f, s * 0.24f) }, 0.018f, 8);

        // ---- Kabine links: unten geschlossen, darüber Säulen und Glas
        const float zl = -1.25f, zr = 0.10f, boden = 1.05f, bruestung = 1.92f, dach = 3.06f;
        using (w.Aus(Kabine, Stoff.Lack, 0.35f))
        {
            w.Prisma(new Vector2[] { new(0.55f, boden), new(2.12f, boden), new(2.20f, 1.25f), new(2.20f, bruestung), new(0.55f, bruestung) }, zl, zr, 0.035f);
            Vector3 vu = new(2.17f, bruestung - 0.02f, 0), vo = new(1.97f, dach, 0), hu = new(0.585f, bruestung - 0.02f, 0), ho = new(0.615f, dach, 0);
            foreach (float z in new[] { zl + 0.04f, zr - 0.04f })
            {
                var v = Vector3.Back * z;
                w.Traeger(vu + v, vo + v, 0.075f, 0.075f, 0.015f);
                w.Traeger(hu + v, ho + v, 0.075f, 0.075f, 0.015f);
                w.Traeger(new Vector3(1.24f, bruestung - 0.02f, z), new Vector3(1.24f, dach, z), 0.06f, 0.05f, 0.01f);
                w.Quader(0.60f, 2.0f, dach - 0.06f, dach + 0.01f, z - 0.035f, z + 0.035f, 0.01f);
            }
            w.Prisma(new Vector2[] { new(0.47f, 3.04f), new(2.10f, 3.04f), new(2.14f, 3.09f), new(2.02f, 3.19f), new(0.62f, 3.21f), new(0.47f, 3.13f) }, zl - 0.045f, zr + 0.045f, 0.025f);
        }
        using (w.Aus(Streifen, Stoff.Lack, 0.35f))
        {
            w.Quader(0.545f, 2.205f, 1.60f, 1.78f, zl - 0.004f, zl + 0.02f, 0.002f);
            w.Quader(2.18f, 2.207f, 1.60f, 1.78f, zl + 0.03f, zr - 0.03f, 0.002f);
        }
        using (w.Aus(new Color(0.42f, 0.50f, 0.50f), Stoff.Matt, 0, 1, stufe == 2 ? Blatt.Fest : Blatt.Glas))
        {
            Vector3 P(float x, float y, float z) => new(x, y, z);
            float VX(float y) => Mathf.Lerp(2.195f, 1.99f, (y - bruestung) / (dach - bruestung));
            float o = dach - 0.03f, u = bruestung;
            w.Platte(P(VX(u), u, zl + 0.05f), P(VX(u), u, zr - 0.05f), P(VX(o), o, zr - 0.05f), P(VX(o), o, zl + 0.05f), new(1.3f, 2.4f, -0.5f));
            foreach (float z in new[] { zl + 0.02f, zr - 0.02f })
            {
                w.Platte(P(1.26f, u, z), P(VX(u) - 0.05f, u, z), P(VX(o) - 0.05f, o, z), P(1.26f, o, z), new(1.3f, 2.4f, -0.5f));
                w.Platte(P(0.62f, u, z), P(1.22f, u, z), P(1.22f, o, z), P(0.64f, o, z), new(1.3f, 2.4f, -0.5f));
            }
            w.Platte(P(0.565f, u, zl + 0.05f), P(0.565f, u, zr - 0.05f), P(0.60f, o, zr - 0.05f), P(0.60f, o, zl + 0.05f), new(1.3f, 2.4f, -0.5f));
        }
        if (mittel)
        {
            // Sitz, Lenkrad und Armaturen, so weit man sie durchs Glas sieht
            using (w.Aus(new Color(0.14f, 0.145f, 0.155f), Stoff.Matt, 0.2f))
            {
                w.Quader(new Vector3(1.15f, 2.02f, -0.60f), new Vector3(0.50f, 0.14f, 0.50f), 0.05f);
                w.Traeger(new(0.93f, 2.05f, -0.60f), new(0.84f, 2.62f, -0.60f), 0.46f, 0.12f, 0.05f, Vector3.Right);
                w.Quader(new Vector3(0.83f, 2.74f, -0.60f), new Vector3(0.09f, 0.18f, 0.26f), 0.04f);
                w.Quader(new Vector3(1.98f, 1.97f, -0.58f), new Vector3(0.30f, 0.16f, 1.15f), 0.05f);
                w.Rohr(new(1.86f, 1.95f, -0.60f), new(1.67f, 2.16f, -0.60f), 0.03f, 8);
                using (w.Bei(new Transform3D(new Basis(Vector3.Forward, -0.72f), new Vector3(1.66f, 2.17f, -0.60f))))
                    w.Leitung(Enumerable.Range(0, 21).Select(i => new Vector3(Mathf.Cos(i * Mathf.Tau / 20) * 0.20f, 0, Mathf.Sin(i * Mathf.Tau / 20) * 0.20f)).ToList(), 0.016f, 6);
                w.Quader(new Vector3(1.88f, 2.14f, -0.12f), new Vector3(0.03f, 0.17f, 0.24f), 0.01f);
            }
            // Schiebetür hinten, Griffe, Spiegel, Wischer
            using (w.Aus(Farben.StahlDunkel, Stoff.Matt, 0.3f))
            {
                w.Quader(0.525f, 0.545f, 1.90f, 1.935f, zl, zr, 0);
                w.Quader(0.50f, 0.55f, 3.00f, 3.04f, zl - 0.02f, zr + 0.02f, 0.004f);
                w.Quader(0.52f, 0.55f, 1.12f, 3.0f, -0.93f, -0.91f, 0);
                w.Quader(0.52f, 0.55f, 1.12f, 3.0f, -0.24f, -0.22f, 0);
                foreach (int s in new[] { -1, 1 })
                {
                    float z = s < 0 ? zl : zr;
                    w.Leitung(new Vector3[] { new(2.02f, 2.92f, z), new(2.24f, 2.92f, z + s * 0.26f), new(2.24f, 2.25f, z + s * 0.26f), new(2.12f, 2.2f, z) }, 0.014f, 6);
                    w.Quader(new Vector3(2.24f, 2.62f, z + s * 0.27f), new Vector3(0.07f, 0.40f, 0.22f), 0.03f);
                    w.Quader(new Vector3(2.24f, 2.32f, z + s * 0.27f), new Vector3(0.07f, 0.16f, 0.22f), 0.03f);
                }
                foreach (float z in new[] { -0.98f, -0.42f }) w.Rohr(new(2.21f, 1.95f, z), new(2.10f, 2.55f, z + 0.28f), 0.009f, 4);
            }
            using (w.Aus(new Color(0.55f, 0.60f, 0.64f), Stoff.Stahl, 0))
                foreach (int s in new[] { -1, 1 }) { float z = (s < 0 ? zl : zr) + s * 0.27f; w.Quader(new Vector3(2.203f, 2.62f, z), new Vector3(0.004f, 0.36f, 0.18f), 0); }
            using (w.Aus(Farben.Gelb, Stoff.Lack, 0.4f))
            {
                foreach (float z in new[] { zl - 0.03f, zr + 0.03f }) w.Leitung(new Vector3[] { new(0.50f, 1.25f, z), new(0.43f, 1.30f, z), new(0.43f, 2.45f, z), new(0.50f, 2.50f, z) }, 0.017f, 6);
            }
        }
        // Beschriftung
        if (mittel)
        {
            var links = new Basis(Vector3.Up, Mathf.Pi);
            w.Schrift("T 14", new Transform3D(links, new Vector3(1.05f, 1.36f, zl - 0.004f)), 0.24f, Farben.Schwarz);
            w.Schrift("OSTKAI", new Transform3D(links, new Vector3(1.72f, 1.69f, zl - 0.006f)), 0.09f, Farben.Weiss);
            w.Schrift("T 14", new Transform3D(new Basis(Vector3.Up, Mathf.Pi / 2), new Vector3(2.204f, 1.36f, -0.58f)), 0.20f, Farben.Schwarz);
            w.Schrift("T 14", new Transform3D(new Basis(Vector3.Up, -Mathf.Pi / 2), new Vector3(0.548f, 1.5f, -0.58f)), 0.18f, Farben.Schwarz);
        }

        // ---- Motorhaube rechts
        using (w.Aus(Kabine, Stoff.Lack, 0.45f))
            w.Prisma(new Vector2[] { new(0.62f, 0.98f), new(2.30f, 0.98f), new(2.36f, 1.10f), new(2.28f, 1.50f), new(2.05f, 1.62f), new(0.62f, 1.68f) }, 0.17f, 1.22f, 0.04f);
        if (mittel)
        {
            using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.4f))
            {
                w.Traeger(new(2.352f, 1.12f, 0.70f), new(2.292f, 1.47f, 0.70f), 0.82f, 0.02f, 0.004f, Vector3.Right);
                for (int i = 0; i < 6; i++) w.Quader(new Vector3(1.0f + i * 0.11f, 1.36f, 1.222f), new Vector3(0.05f, 0.28f, 0.012f), 0.003f);
            }
            if (nah) using (w.Aus(new Color(0.55f, 0.56f, 0.57f), Stoff.Stahl, 0.4f)) for (int i = 0; i < 7; i++) { float t = (i + 0.5f) / 7; w.Quader(new Vector3(Mathf.Lerp(2.368f, 2.306f, t), Mathf.Lerp(1.12f, 1.47f, t), 0.70f), new Vector3(0.012f, 0.014f, 0.80f), 0); }
            using (w.Aus(Farben.StahlDunkel, Stoff.Matt)) foreach (float x in new[] { 0.95f, 1.85f }) w.Quader(new Vector3(x, 1.57f, 1.225f), new Vector3(0.10f, 0.03f, 0.02f), 0.004f);
        }
        // Auspuff mit Hitzeschutz, Luftfilter
        using (w.Aus(new Color(0.50f, 0.50f, 0.49f), Stoff.Stahl, 0.5f))
        {
            w.Rohr(new(0.42f, 1.0f, 0.36f), new(0.42f, 2.95f, 0.36f), 0.055f, 12);
            w.Rohr(new(0.42f, 2.94f, 0.36f), new(0.33f, 3.12f, 0.36f), 0.055f, 12);
            if (mittel) w.Rohr(new(0.42f, 1.35f, 0.36f), new(0.42f, 2.45f, 0.36f), 0.095f, 14, fase: 0.01f);
        }
        using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.5f))
        {
            w.Rohr(new(0.40f, 1.32f, 0.86f), new(0.40f, 1.86f, 0.86f), 0.15f, 16, fase: 0.02f);
            if (nah) { for (int i = 0; i < 12; i++) w.Quader(new Vector3(0.42f + 0.096f * Mathf.Cos(-1.2f), 1.42f + i * 0.085f, 0.36f + 0.0f), new Vector3(0.14f, 0.03f, 0.10f), 0.004f); w.Rohr(new(0.40f, 1.86f, 0.86f), new(0.40f, 1.98f, 0.86f), 0.09f, 12); }
        }
        // ---- Tank rechts, Batteriekasten und Stufen links, Podest hinter der Kabine
        using (w.Aus(new Color(0.62f, 0.63f, 0.63f), Stoff.Stahl, 0.7f)) w.Rohr(new(-0.62f, 0.70f, 0.90f), new(0.62f, 0.70f, 0.90f), 0.275f, 24, fase: 0.03f);
        using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.5f)) if (mittel) foreach (float x in new[] { -0.40f, 0.40f }) w.Rohr(new(x - 0.025f, 0.70f, 0.90f), new(x + 0.025f, 0.70f, 0.90f), 0.282f, 24);
        using (w.Aus(Dunkel, Stoff.Lack, 0.8f))
        {
            w.Quader(-0.60f, 0.10f, 0.45f, 0.90f, -1.18f, -0.62f, 0.02f);
            if (mittel)
            {
                w.Quader(0.16f, 0.72f, 0.42f, 0.46f, -1.22f, -0.86f, 0.006f);
                w.Quader(0.16f, 0.72f, 0.72f, 0.76f, -1.22f, -0.82f, 0.006f);
                foreach (float x in new[] { 0.16f, 0.72f }) w.Quader(x - 0.02f, x + 0.02f, 0.42f, 1.0f, -1.20f, -0.88f, 0.004f);
            }
            // Kotflügel vorn und hinten
            foreach (int s in new[] { -1, 1 })
            {
                Kotfluegel(w, 1.50f, s * 1.05f, 0.40f, 0.57f, mittel ? 10 : 4, 0.12f, 0.88f);
                if (mittel) w.Quader(Sattel - 0.70f, Sattel - 0.68f, 0.28f, 0.92f, s * 0.68f, s * 1.26f, 0.003f);
            }
        }
        if (mittel) w.Rost(new(-0.55f, 1.0f, -0.55f), new(0.52f, 1.0f, -0.55f), 1.32f, Dunkel); else using (w.Aus(Dunkel)) w.Quader(-0.55f, 0.52f, 0.95f, 1.0f, -1.2f, 0.1f, 0);
        // ---- Sattelplatte auf Hubarm
        using (w.Aus(Dunkel, Stoff.Lack, 0.8f))
        {
            foreach (int s in new[] { -1, 1 }) w.Traeger(new(-0.30f, 0.86f, s * 0.30f), new(Sattel, 1.05f, s * 0.30f), 0.10f, 0.16f, 0.015f);
            w.Quader(new Vector3(Sattel, 1.08f, 0), new Vector3(0.30f, 0.10f, 0.86f), 0.02f);
        }
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.7f))
        {
            using (w.Bei(new Transform3D(new Basis(Vector3.Right, -Mathf.Pi / 2), new Vector3(0, SattelHoehe - 0.055f, 0))))
                w.Prisma(new Vector2[] { new(Sattel + 0.42f, -0.22f), new(Sattel + 0.42f, 0.22f), new(Sattel + 0.26f, 0.42f), new(Sattel - 0.15f, 0.46f), new(Sattel - 0.60f, 0.38f), new(Sattel - 0.64f, 0.28f), new(Sattel - 0.05f, 0.045f), new(Sattel - 0.05f, -0.045f), new(Sattel - 0.64f, -0.28f), new(Sattel - 0.60f, -0.38f), new(Sattel - 0.15f, -0.46f), new(Sattel + 0.26f, -0.42f) }, 0, 0.05f, 0.012f);
            if (mittel) foreach (int s in new[] { -1, 1 }) { w.Rohr(new(-0.75f, 0.72f, s * 0.20f), new(-1.10f, 0.98f, s * 0.20f), 0.03f, 10); }
        }
        if (mittel)
        {
            using (w.Aus(Farben.Gelb, Stoff.Lack, 0.6f)) foreach (int s in new[] { -1, 1 }) w.Rohr(new(-0.45f, 0.50f, s * 0.20f), new(-0.80f, 0.76f, s * 0.20f), 0.05f, 12);
            // Luft- und Stromleitungen zum Anhänger
            Color[] farben = { new(0.60f, 0.08f, 0.06f), new(0.80f, 0.62f, 0.06f), Farben.Schwarz };
            for (int i = 0; i < 3; i++)
                using (w.Aus(farben[i], Stoff.Matt, 0.2f))
                {
                    int punkte = nah ? 150 : 20;
                    w.Leitung(Enumerable.Range(0, punkte + 1).Select(k =>
                    {
                        float t = k / (float)punkte;
                        var p = new Vector3(0.50f, 1.72f, -0.10f + i * 0.09f).Lerp(new Vector3(-0.42f, 1.36f, -0.20f + i * 0.20f), t) + Vector3.Down * (0.36f * 4 * t * (1 - t));
                        float a = nah ? t * Mathf.Tau * 16 : 0, r = nah ? 0.032f * Mathf.Min(1, 8 * Mathf.Min(t, 1 - t)) : 0;
                        return p + new Vector3(0, Mathf.Cos(a) * r, Mathf.Sin(a) * r);
                    }).ToList(), nah ? 0.007f : 0.012f, 4);
                }
        }
        // ---- Heck: Warnstreifen und Rückleuchten
        using (w.Aus(Dunkel, Stoff.Lack, 0.8f)) w.Quader(-2.62f, -2.50f, 0.58f, 0.84f, -1.22f, 1.22f, 0.02f);
        using (w.Aus(Farben.Gelb, Stoff.Warnstreifen, 0.5f)) w.Quader(-2.628f, -2.61f, 0.61f, 0.81f, -0.72f, 0.72f, 0.003f);
        foreach (int s in new[] { -1, 1 }) using (w.Aus(Farben.LichtRot, Stoff.Leuchte, 0, 0.16f)) w.Quader(-2.632f, -2.61f, 0.65f, 0.77f, s * 0.80f, s * 1.14f, 0.006f);
        // ---- Dach: Rundumleuchte, Arbeitsscheinwerfer nach hinten
        using (w.Aus(Farben.Schwarz, Stoff.Matt)) w.Rohr(new(1.30f, 3.19f, -0.55f), new(1.30f, 3.23f, -0.55f), 0.075f, 12);
        using (w.Aus(Farben.LichtGelb, Stoff.Leuchte, 0, 0)) w.Rohr(new(1.30f, 3.23f, -0.55f), new(1.30f, 3.35f, -0.55f), 0.058f, 14, 0.045f, fase: 0.012f);
        foreach (float z in new[] { -1.05f, -0.10f }) w.Scheinwerfer(new Vector3(0.52f, 3.27f, z), new Vector3(-1, -0.55f, 0), 0.16f, 0.12f, Farben.LichtKalt, 0.7f);
        return w;
    }

    private static void Kotfluegel(Werkstueck w, float x, float z, float breite, float r, int n, float von, float bis)
    {
        for (int i = 0; i < n; i++)
        {
            float a = Mathf.Pi * Mathf.Lerp(von, bis, (float)i / n), b = Mathf.Pi * Mathf.Lerp(von, bis, (float)(i + 1) / n);
            w.Traeger(new(x + Mathf.Cos(a) * r, 0.505f + Mathf.Sin(a) * r, z), new(x + Mathf.Cos(b) * r, 0.505f + Mathf.Sin(b) * r, z), breite, 0.014f, 0, new Vector3(Mathf.Cos((a + b) / 2), Mathf.Sin((a + b) / 2), 0));
        }
    }

    /// <summary>Containeranhänger für 40 Fuß, zwei Achsen, mit schrägen Führungen, die den Container beim Absetzen einweisen.</summary>
    public static Werkstueck Anhaenger(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.7f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        var lack = new Color(0.20f, 0.27f, 0.33f);
        float vorn = Lademitte + 6.10f, hinten = Lademitte - 6.10f, o = Ladehoehe;
        using (w.Aus(lack, Stoff.Lack, 0.7f))
        {
            foreach (int s in new[] { -1, 1 })
            {
                float z = s * 0.47f;
                if (!mittel) { w.Quader(hinten, vorn, 1.0f, o - 0.02f, z - 0.09f, z + 0.09f, 0); continue; }
                w.DoppelT(new(vorn, o - 0.11f, z), new(-2.75f, o - 0.11f, z), 0.17f, 0.18f, 0.02f);
                w.Prisma(new Vector2[] { new(-2.72f, o - 0.02f), new(-2.72f, o - 0.20f), new(-3.35f, o - 0.44f), new(-3.35f, o - 0.02f) }, z - 0.012f, z + 0.012f, 0);
                w.DoppelT(new(-3.33f, o - 0.23f, z), new(hinten, o - 0.23f, z), 0.18f, 0.42f, 0.02f);
                w.Traeger(new(-2.72f, o - 0.20f, z), new(-3.35f, o - 0.44f, z), 0.17f, 0.02f, 0);
            }
            // Querträger mit Auslegern
            int n = mittel ? 9 : 0;
            for (int i = 1; i < n; i++)
            {
                float x = Mathf.Lerp(vorn, hinten, (float)i / n);
                w.Quader(x - 0.04f, x + 0.04f, o - 0.15f, o - 0.04f, -1.17f, 1.17f, 0.006f);
            }
            foreach (float x in new[] { vorn - 0.10f, hinten + 0.10f }) w.Quader(x - 0.12f, x + 0.12f, o - 0.18f, o, -1.23f, 1.23f, 0.015f);
            foreach (int s in new[] { -1, 1 }) w.Quader(hinten + 0.2f, vorn - 0.2f, o - 0.15f, o - 0.05f, s * 1.17f, s * 1.21f, 0.006f);
            w.Quader(Sattel - 0.5f, Sattel + 0.55f, o - 0.205f, o - 0.185f, -0.5f, 0.5f, 0.004f); // Aufliegeplatte
            // Stützen
            foreach (int s in new[] { -1, 1 })
            {
                w.Quader(-3.75f, -3.60f, 0.42f, o - 0.18f, s * 0.80f, s * 0.95f, 0.012f);
                if (mittel) { w.Quader(-3.80f, -3.55f, 0.36f, 0.42f, s * 0.75f, s * 1.0f, 0.01f); w.Traeger(new(-3.67f, 0.65f, s * 0.87f), new(-4.6f, o - 0.40f, s * 0.50f), 0.06f, 0.06f, 0.006f); }
            }
            if (mittel) w.Rohr(new(-3.67f, 0.95f, -0.8f), new(-3.67f, 0.95f, 0.8f), 0.03f, 8);
        }
        // Führungen: außen nach oben aufgeweitet, gelb, damit der Kranfahrer sie sieht
        using (w.Aus(Farben.Gelb, Stoff.Lack, 0.7f))
        {
            foreach (int s in new[] { -1, 1 })
                foreach (float x in new[] { vorn - 0.55f, Lademitte + 1.6f, Lademitte - 1.6f, hinten + 0.55f })
                {
                    w.Quader(x - 0.16f, x + 0.16f, o - 0.15f, o + 0.10f, s * 1.245f, s * 1.265f, 0.004f);
                    w.Traeger(new(x, o + 0.09f, s * 1.255f), new(x, o + 0.34f, s * 1.40f), 0.32f, 0.018f, 0.003f, Vector3.Back * s);
                    if (nah) foreach (float d in new[] { -0.13f, 0.13f }) w.Traeger(new(x + d, o - 0.06f, s * 1.28f), new(x + d, o + 0.28f, s * 1.385f), 0.012f, 0.05f, 0, Vector3.Back * s);
                }
            foreach (float x in new[] { vorn + 0.03f, hinten - 0.03f })
                foreach (int s in new[] { -1, 1 })
                {
                    float a = x > Lademitte ? 1 : -1;
                    w.Quader(x - 0.012f, x + 0.012f, o - 0.12f, o + 0.10f, s * 0.62f, s * 0.98f, 0.004f);
                    w.Traeger(new(x, o + 0.09f, s * 0.80f), new(x + a * 0.13f, o + 0.32f, s * 0.80f), 0.36f, 0.018f, 0.003f, Vector3.Right * a);
                }
        }
        // Achsen
        var rad = Rad(0.505f, 0.27f, true, stufe);
        var um = new Basis(Vector3.Up, Mathf.Pi);
        foreach (float x in new[] { hinten + 1.35f, hinten + 2.70f })
        {
            foreach (int s in new[] { -1, 1 })
            {
                var b = s > 0 ? Basis.Identity : um;
                w.Setze(rad, new Transform3D(b, new Vector3(x, 0.505f, s * 1.11f)));
                w.Setze(rad, new Transform3D(b, new Vector3(x, 0.505f, s * 0.80f)));
                if (!mittel) continue;
                using (w.Aus(Farben.Schwarz, Stoff.Lack, 0.8f))
                {
                    for (int i = 0; i < 4; i++) w.Quader(new Vector3(x, 0.66f + i * 0.02f, s * 0.47f), new Vector3(1.05f - i * 0.2f, 0.017f, 0.09f), 0);
                    foreach (float d in new[] { -0.55f, 0.55f }) w.Quader(new Vector3(x + d, 0.83f, s * 0.47f), new Vector3(0.10f, 0.30f, 0.12f), 0.01f);
                }
            }
            using (w.Aus(Farben.Schwarz, Stoff.Lack, 0.8f)) { w.Quader(new Vector3(x, 0.505f, 0), new Vector3(0.13f, 0.13f, 1.5f), 0.01f); if (mittel) w.Rohr(new(x + 0.22f, 0.72f, 0.2f), new(x + 0.42f, 0.72f, 0.2f), 0.09f, 12); }
        }
        // Heck: Querbalken, Leuchten, Warntafel, Nummer
        using (w.Aus(Farben.Gelb, Stoff.Warnstreifen, 0.5f)) w.Quader(hinten - 0.05f, hinten - 0.02f, o - 0.44f, o - 0.24f, -1.2f, 1.2f, 0.004f);
        using (w.Aus(lack, Stoff.Lack, 0.7f)) w.Quader(hinten - 0.02f, hinten + 0.08f, o - 0.46f, o - 0.18f, -1.22f, 1.22f, 0.01f);
        foreach (int s in new[] { -1, 1 })
        {
            using (w.Aus(Farben.LichtRot, Stoff.Leuchte, 0, 0.16f)) w.Quader(hinten - 0.06f, hinten - 0.03f, o - 0.60f, o - 0.48f, s * 0.75f, s * 1.10f, 0.006f);
            if (mittel) using (w.Aus(Farben.LichtGelb, Stoff.Leuchte, 0, 0.06f)) for (float x = vorn - 1.5f; x > hinten + 1; x -= 2.4f) w.Quader(new Vector3(x, o - 0.10f, s * 1.215f), new Vector3(0.10f, 0.045f, 0.012f), 0.003f);
        }
        if (mittel)
            foreach (int s in new[] { -1, 1 }) w.Schrift("A 207", new Transform3D(new Basis(Vector3.Up, s > 0 ? 0 : Mathf.Pi), new Vector3(Lademitte, o - 0.23f, s * 0.57f)), 0.22f, Farben.Weiss);
        // Twistlocks
        if (nah) using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) w.Rohr(new(Lademitte + a * 5.99f, o, b * 1.13f), new(Lademitte + a * 5.99f, o + 0.05f, b * 1.13f), 0.035f, 8, 0.02f);
        return w;
    }
}
