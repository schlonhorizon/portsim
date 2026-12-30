using System;
using System.Collections.Generic;
using Godot;

namespace Portsim.Modelle;

/// <summary>Kaimauer nach R12: unten Stahlspundwand, oben ein Betonbalken. Poller alle 22 m, Leitern alle 30 m, Fender alle 40 m.</summary>
public static class Kaimauer
{
    private const float Holmhoehe = 2.3f;
    public const float RinneVorn = -1.51f, RinneHinten = -1.93f, RinneTief = 0.24f;

    public static Werkstueck Mauer(float x0, float x1, bool nah)
    {
        var w = new Werkstueck();
        // Spundwand: Wannen von 1,2 m, 42 cm tief
        using (w.Aus(Farben.Spundwand, Stoff.Spundwand, 0.4f))
        {
            const float t = 1.2f;
            float oben = -Holmhoehe + 0.1f, unten = -7.5f;
            for (float x = x0; x < x1 - 0.01f; x += t)
            {
                var p = new (float x, float z)[] { (0, -0.62f), (0.21f, -0.62f), (0.36f, -0.20f), (0.84f, -0.20f), (0.99f, -0.62f), (1.2f, -0.62f) };
                for (int i = 0; i < p.Length - 1; i++)
                {
                    Vector3 a = new(x + p[i].x, unten, p[i].z), b = new(x + p[i + 1].x, unten, p[i + 1].z);
                    var n = new Vector3(-(b.Z - a.Z), 0, b.X - a.X).Normalized();
                    if (n.Z < 0) n = -n;
                    w.Viereck(a, b, new(b.X, oben, b.Z), new(a.X, oben, a.Z), n);
                }
                if (nah) w.Rohr(new(x, unten, -0.60f), new(x, oben, -0.60f), 0.035f, 6, deckel: false); // Schloss zwischen zwei Bohlen
            }
        }
        // Betonholm in Abschnitten von 15 m
        for (float x = x0; x < x1 - 0.01f; x += 15)
        {
            float e = Mathf.Min(x + 15, x1);
            using var _ = w.Aus(Farben.Beton, Stoff.Beton, 0.55f);
            // Vorn der Holm, dahinter die Rinne für das Stromkabel: Boden und Rückwand
            w.Quader(x + 0.012f, e - 0.012f, -Holmhoehe, 0, RinneVorn, 0, nah ? 0.05f : 0);
            w.Quader(x + 0.012f, e - 0.012f, -0.6f, -RinneTief, RinneHinten - 0.1f, RinneVorn + 0.01f, 0);
            w.Quader(x + 0.012f, e - 0.012f, -0.6f, 0, RinneHinten - 0.1f, RinneHinten, 0);
            if (!nah) continue;
            // Ankerplatten und Entwässerung
            for (float q = x + 2.5f; q < e; q += 5)
            {
                using (w.Aus(Farben.StahlDunkel, Stoff.Spundwand, 0.3f)) { w.Quader(new Vector3(q, -1.55f, 0.02f), new Vector3(0.34f, 0.34f, 0.05f), 0.01f); w.Rohr(new(q, -1.55f, 0.04f), new(q, -1.55f, 0.12f), 0.05f, 6); }
            }
            using (w.Aus(Farben.StahlDunkel, Stoff.Matt)) w.Rohr(new(x + 7.5f, -1.1f, -0.1f), new(x + 7.5f, -1.1f, 0.07f), 0.09f, 12);
        }
        return w;
    }

    /// <summary>Was oben auf dem Holm steht: Schrammbord, Kantenschutz, Poller, Leitern, Kabelkanal.</summary>
    public static Werkstueck Ausstattung(float x0, float x1)
    {
        var w = new Werkstueck();
        var poller = new List<float>();
        for (float x = -66; x <= x1; x += 22) if (x >= x0) poller.Add(x);
        var leitern = new List<float>();
        for (float x = -57; x <= x1; x += 30) if (x >= x0) leitern.Add(x);
        // Schrammbord: Stahlrohr auf Stützen, an Pollern und Leitern unterbrochen
        float von = x0;
        var luecken = new List<(float, float)>();
        foreach (float p in poller) luecken.Add((p - 1.3f, p + 1.3f));
        foreach (float l in leitern) luecken.Add((l - 0.6f, l + 0.6f));
        luecken.Sort();
        luecken.Add((x1, x1));
        foreach (var (a, b) in luecken)
        {
            if (a - von > 0.5f)
                using (w.Aus(Farben.Gelb, Stoff.Lack, 0.6f))
                {
                    w.Quader(von, a, 0.0f, 0.20f, -0.34f, -0.06f, 0.05f);
                }
            von = Mathf.Max(von, b);
        }
        // Kantenschutz aus Stahl
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.6f)) w.Quader(x0, x1, -0.16f, 0.012f, -0.05f, 0.015f, 0.012f);
        foreach (float p in poller) w.Setze(Doppelpoller(), p, 0, -0.80f);
        foreach (float l in leitern)
        {
            using (w.Aus(Farben.Gelb, Stoff.Lack, 0.5f))
            {
                w.Leiter(new(l, -5.2f, 0.10f), 5.1f, Vector3.Back, 0.45f);
                foreach (int s in new[] { -1, 1 })
                    w.Leitung(new Vector3[] { new(l + s * 0.3f, 0, -0.75f), new(l + s * 0.3f, 0.75f, -0.75f), new(l + s * 0.3f, 0.95f, -0.6f), new(l + s * 0.3f, 0.95f, -0.25f), new(l + s * 0.3f, 0.75f, -0.08f), new(l + s * 0.3f, 0, -0.08f) }, 0.024f, 8);
            }
        }
        // Meterzahlen an der Stirnseite des Holms
        for (int m = 0; m <= 150; m += 10)
        {
            float x = Mass.West + m;
            if (x < x0 || x > x1) continue;
            w.Schrift($"{m}", new Transform3D(Basis.Identity, new Vector3(x + 0.02f, -0.75f, 0.006f)), 0.34f, Farben.Weiss);
            using (w.Aus(Farben.Weiss, Stoff.Matt, 0.3f)) w.Quader(new Vector3(x, -0.36f, 0.004f), new Vector3(0.05f, 0.28f, 0.004f), 0);
        }
        // Schienen, bündig eingelassen
        foreach (float z in new[] { Mass.SchieneWasser, Mass.SchieneLand })
        {
            using (w.Aus(new Color(0.10f, 0.095f, 0.09f), Stoff.Matt, 0.9f)) w.Quader(x0, x1, -0.03f, 0.004f, z - 0.13f, z + 0.13f, 0);
            using (w.Aus(new Color(0.60f, 0.61f, 0.62f), Stoff.Stahl, 0)) w.Quader(x0, x1, -0.03f, 0.018f, z - 0.05f, z + 0.05f, 0.008f);
        }
        return w;
    }

    /// <summary>
    /// Gummigurt über der Rinne. An jeder Brücke hebt der Rollenbogen ihn an wie eine Klappe, dort läuft das Kabel hinein. „kabel“ sind die Stellen, an denen das Kabel den Bogen verlässt.
    /// </summary>
    public static Werkstueck Gurt(float x0, float x1, params (float X, float Einspeisung)[] kabel)
    {
        var w = new Werkstueck { Farbe = new Color(0.17f, 0.17f, 0.175f), Stoff = Stoff.Gummi, Schmutz = 0.15f };
        var xs = new List<float> { x0, x1 };
        foreach (var (x, _) in kabel) for (int i = -14; i <= 14; i++) xs.Add(x + i * 0.3f);
        for (float x = x0; x < x1; x += 15) xs.Add(x);
        xs.RemoveAll(x => x < x0 || x > x1);
        xs.Sort();
        const float breit = 0.46f;
        for (int lage = 0; lage < 2; lage++)
        {
            var p = new Vector3[xs.Count, 6];
            for (int i = 0; i < xs.Count; i++)
            {
                float hub = 0;
                foreach (var (x, _) in kabel) { float t = Mathf.Clamp(1 - Mathf.Abs(xs[i] - x + 0.5f) / 3.6f, 0, 1); hub = Mathf.Max(hub, t * t * (3 - 2 * t)); }
                for (int j = 0; j < 6; j++)
                {
                    float s = j / 5f, a = hub * 1.35f * Mathf.Sqrt(s); // die Kante hebt sich stärker als die Mitte
                    p[i, j] = new Vector3(xs[i], (lage == 0 ? 0.016f : 0.002f) + s * breit * Mathf.Sin(a), RinneVorn + 0.015f - s * breit * Mathf.Cos(a));
                }
            }
            int oben = lage == 0 ? -1 : 1;
            w.Gewebe(p, m => m + new Vector3(0, oben, -oben * 0.3f));
        }
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.7f)) w.Quader(x0, x1, 0, 0.022f, RinneVorn, RinneVorn + 0.07f, 0); // Klemmleiste
        foreach (var (x, ende) in kabel)
        {
            float r = Mathf.Sign(ende - x);
            using (w.Aus(Farben.Schwarz, Stoff.Gummi, 0.3f))
            {
                var weg = new List<Vector3>();
                for (int i = 0; i <= 10; i++) { float t = i / 10f; weg.Add(new(x + r * t * 2.0f, Mathf.Lerp(0.2f, -RinneTief + 0.045f, t * t * (3 - 2 * t)), -1.72f)); }
                for (int i = 1; i <= 6; i++) weg.Add(new(Mathf.Lerp(x + r * 2, ende, i / 6f), -RinneTief + 0.045f, -1.72f + 0.05f * Mathf.Sin(i * 2.1f) * (i < 6 ? 1 : 0)));
                w.Leitung(weg, Bruecke.Kabelradius, 8);
            }
            // Einspeisung: Schacht mit Riffeldeckel und gelbem Rahmen
            using (w.Aus(Farben.Gelb, Stoff.Lack, 0.6f)) w.Quader(ende - 0.62f, ende + 0.62f, 0, 0.026f, -2.34f, -1.46f, 0);
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.7f)) { w.Quader(ende - 0.55f, ende + 0.55f, 0, 0.034f, -2.27f, -1.53f, 0); for (int i = 0; i < 9; i++) for (int j = 0; j < 6; j++) w.Quader(new Vector3(ende - 0.48f + i * 0.12f, 0.035f, -2.2f + j * 0.12f), new Vector3(0.07f, 0.008f, 0.02f), 0); }
        }
        return w;
    }

    private static Werkstueck? _poller;
    private static Werkstueck Doppelpoller()
    {
        if (_poller != null) return _poller;
        var w = _poller = new Werkstueck();
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.7f)) w.Quader(new Vector3(0, 0.02f, 0), new Vector3(1.9f, 0.06f, 0.82f), 0.012f);
        foreach (int s in new[] { -1, 1 })
            using (w.Bei(new Transform3D(new Basis(Vector3.Back, s * -0.14f), new Vector3(s * 0.48f, 0.04f, 0))))
            {
                using (w.Aus(Farben.Schwarz, Stoff.Lack, 0.7f))
                    w.Drehteil(new Vector2[] { new(0.34f, 0), new(0.34f, 0.05f), new(0.25f, 0.13f), new(0.215f, 0.30f), new(0.215f, 0.46f), new(0.25f, 0.56f), new(0.33f, 0.62f) }, 28, 60);
                using (w.Aus(Farben.Gelb, Stoff.Lack, 0.8f))
                    w.Drehteil(new Vector2[] { new(0.33f, 0.62f), new(0.355f, 0.66f), new(0.355f, 0.72f), new(0.32f, 0.77f), new(0.20f, 0.80f), new(0, 0.81f) }, 28, 60);
            }
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.7f))
            foreach (float x in new[] { -0.86f, -0.05f, 0.05f, 0.86f })
                foreach (float z in new[] { -0.32f, 0.32f }) w.Rohr(new(x, 0.05f, z), new(x, 0.10f, z), 0.035f, 6);
        return w;
    }

    /// <summary>Kegelfender mit Stahltafel, Gleitplatten und Ketten.</summary>
    public static Werkstueck Fender()
    {
        var w = new Werkstueck();
        using (w.Aus(Farben.Gummi, Stoff.Gummi, 0.5f))
            foreach (float y in new[] { -1.1f })
                using (w.Bei(new Transform3D(new Basis(Vector3.Right, Mathf.Pi / 2), new Vector3(0, y, 0))))
                    w.Drehteil(new Vector2[] { new(0.72f, 0), new(0.72f, 0.07f), new(0.60f, 0.12f), new(0.42f, 0.78f), new(0.52f, 0.86f), new(0.52f, 0.94f) }, 32, 50);
        using (w.Aus(Farben.Schwarz, Stoff.Lack, 0.6f))
        {
            w.Quader(new Vector3(0, -1.55f, 1.06f), new Vector3(2.3f, 3.5f, 0.24f), 0.05f);
            foreach (float x in new[] { -0.8f, 0, 0.8f }) w.Quader(new Vector3(x, -1.55f, 0.90f), new Vector3(0.05f, 3.3f, 0.14f), 0.01f);
        }
        // Gleitplatten mit versenkten Schrauben, die unteren sind abgewetzt
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 4; j++)
            {
                var m = new Vector3((i - 1) * 0.755f, -0.26f - j * 0.86f, 1.20f);
                using (w.Aus(j == 0 ? Farben.Gelb : new Color(0.30f, 0.33f, 0.36f).Lerp(new Color(0.42f, 0.44f, 0.45f), (i * 7 + j * 3) % 5 / 5f), Stoff.Kunststoff, 0.5f)) w.Quader(m, new Vector3(0.735f, 0.84f, 0.05f), 0.02f);
                using (w.Aus(Farben.Schwarz, Stoff.Matt))
                    foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) w.Rohr(m + new Vector3(a * 0.24f, b * 0.28f, 0.02f), m + new Vector3(a * 0.24f, b * 0.28f, 0.027f), 0.035f, 8);
            }
        using (w.Aus(Farben.StahlDunkel, Stoff.Seil, 0.5f))
            foreach (int s in new[] { -1, 1 })
            {
                w.Rohr(new(s * 1.0f, -0.15f, 0.03f), new(s * 0.95f, -0.95f, 0.95f), 0.028f, 6);
                w.Rohr(new(s * 1.65f, -1.2f, 0.03f), new(s * 1.05f, -1.2f, 0.95f), 0.028f, 6);
                w.Quader(new Vector3(s * 1.0f, -0.13f, 0.03f), new Vector3(0.22f, 0.22f, 0.05f), 0.01f);
                w.Quader(new Vector3(s * 1.65f, -1.2f, 0.03f), new Vector3(0.22f, 0.22f, 0.05f), 0.01f);
            }
        return w;
    }
}
