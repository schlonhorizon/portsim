using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

/// <summary>Kleine und große Dinge drumherum. Kleines neben Großem macht den Maßstab sichtbar.</summary>
public static class Zubehoer
{
    public const float MastHoehe = 30;

    /// <summary>Lichtmast mit Ring aus acht Flutern, 30 m hoch.</summary>
    public static Werkstueck Mast(int stufe)
    {
        var w = new Werkstueck();
        bool nah = stufe == 0;
        int n = nah ? 16 : stufe == 1 ? 8 : 5;
        using (w.Aus(Farben.Beton, Stoff.Beton, 0.6f)) w.Quader(-0.9f, 0.9f, -0.1f, 0.45f, -0.9f, 0.9f, 0.05f);
        using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.3f))
        {
            w.Rohr(new(0, 0.45f, 0), new(0, 11, 0), 0.34f, n, 0.27f);
            w.Rohr(new(0, 11, 0), new(0, 21, 0), 0.255f, n, 0.19f);
            w.Rohr(new(0, 21, 0), new(0, MastHoehe, 0), 0.175f, n, 0.11f);
            if (nah)
            {
                w.Rohr(new(0, 0.45f, 0), new(0, 0.50f, 0), 0.52f, 20);
                w.Schraubenkranz(new Vector3(0, 0.50f, 0), Vector3.Up, 0.44f, 12, 0.03f);
                w.Leitung(Enumerable.Range(0, 25).Select(i => new Vector3(Mathf.Cos(i * Mathf.Tau / 24) * 1.15f, MastHoehe - 0.6f, Mathf.Sin(i * Mathf.Tau / 24) * 1.15f)).ToList(), 0.04f, 6);
                for (int i = 0; i < 4; i++) { float a = i * Mathf.Pi / 2; w.Rohr(new(0, MastHoehe - 0.6f, 0), new(Mathf.Cos(a) * 1.15f, MastHoehe - 0.6f, Mathf.Sin(a) * 1.15f), 0.03f, 6); }
            }
        }
        using (w.Aus(Farben.StahlDunkel, Stoff.Matt)) if (nah) w.Quader(0.24f, 0.36f, 1.0f, 1.9f, -0.13f, 0.13f, 0.01f);
        int fluter = stufe == 2 ? 3 : 8;
        for (int i = 0; i < fluter; i++)
        {
            float a = Mathf.Tau * (i + 0.5f) / fluter;
            var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            w.Scheinwerfer(d * 1.22f + Vector3.Up * (MastHoehe - 0.68f), d * 0.75f + Vector3.Down, 0.62f, 0.42f, Farben.LichtKalt, 1);
        }
        if (stufe == 2) return w;
        // Anfahrschutz
        using (w.Aus(Farben.Gelb, Stoff.Warnstreifen, 0.6f))
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) w.Rohr(new(x * 1.35f, -0.05f, z * 1.35f), new(x * 1.35f, 1.05f, z * 1.35f), 0.11f, nah ? 16 : 8, fase: 0.03f);
        return w;
    }

    public static Werkstueck Leitwand()
    {
        var w = new Werkstueck { Farbe = Farben.Beton, Stoff = Stoff.Beton, Schmutz = 0.7f };
        w.Prisma(new Vector2[] { new(-0.30f, 0), new(0.30f, 0), new(0.30f, 0.08f), new(0.14f, 0.32f), new(0.09f, 0.82f), new(-0.09f, 0.82f), new(-0.14f, 0.32f), new(-0.30f, 0.08f) }, -1.5f, 1.5f, 0.02f);
        using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.4f)) foreach (float z in new[] { -0.75f, 0.75f }) foreach (int s in new[] { -1, 1 }) w.Quader(new Vector3(s * 0.299f, 0.045f, z), new Vector3(0.01f, 0.09f, 0.35f), 0);
        return w;
    }

    public static Werkstueck Leitkegel()
    {
        var w = new Werkstueck();
        using (w.Aus(Farben.Schwarz, Stoff.Gummi, 0.5f)) w.Quader(new Vector3(0, 0.02f, 0), new Vector3(0.38f, 0.04f, 0.38f), 0.01f);
        var orange = new Color(0.86f, 0.27f, 0.06f);
        using (w.Aus(orange, Stoff.Kunststoff, 0.4f)) { w.Rohr(new(0, 0.04f, 0), new(0, 0.24f, 0), 0.14f, 18, 0.108f, false); w.Rohr(new(0, 0.38f, 0), new(0, 0.48f, 0), 0.084f, 18, 0.068f, false); w.Rohr(new(0, 0.60f, 0), new(0, 0.74f, 0), 0.048f, 18, 0.026f); }
        using (w.Aus(Farben.Weiss, Stoff.Kunststoff, 0.4f)) { w.Rohr(new(0, 0.24f, 0), new(0, 0.38f, 0), 0.109f, 18, 0.085f, false); w.Rohr(new(0, 0.48f, 0), new(0, 0.60f, 0), 0.069f, 18, 0.049f, false); }
        return w;
    }

    /// <summary>Offene Stahlkiste für Drehzapfen und Laschstangen.</summary>
    public static Werkstueck Geschirrkiste(Color farbe)
    {
        var w = new Werkstueck { Farbe = farbe, Schmutz = 0.8f };
        const float x = 1.2f, z = 0.6f, h = 0.95f;
        foreach (int s in new[] { -1, 1 })
        {
            w.Quader(-x, x, 0.14f, h, s * z - 0.02f, s * z + 0.02f, 0.004f);
            w.Quader(s * x - 0.02f, s * x + 0.02f, 0.14f, h, -z, z, 0.004f);
            w.Quader(-x - 0.03f, x + 0.03f, h - 0.05f, h + 0.03f, s * z - 0.04f, s * z + 0.04f, 0.01f);
            w.Quader(s * x - 0.04f, s * x + 0.04f, h - 0.05f, h + 0.03f, -z, z, 0.01f);
            foreach (float q in new[] { -0.8f, -0.27f, 0.27f, 0.8f }) w.Quader(q - 0.03f, q + 0.03f, 0.14f, h, s * (z + 0.02f), s * (z + 0.06f), 0.005f);
            w.Quader(-x, x, 0, 0.14f, s * 0.42f - 0.06f, s * 0.42f + 0.06f, 0.005f);
        }
        w.Quader(-x, x, 0.12f, 0.16f, -z, z, 0);
        var zufall = new Random(3);
        using (w.Aus(new Color(0.40f, 0.36f, 0.32f), Stoff.Stahl, 0.5f))
            for (int i = 0; i < 70; i++)
            {
                var p = new Vector3((float)zufall.NextDouble() * 2.1f - 1.05f, 0.52f + 0.22f * (float)zufall.NextDouble(), (float)zufall.NextDouble() * 1.0f - 0.5f);
                var d = new Vector3((float)zufall.NextDouble() - 0.5f, (float)zufall.NextDouble() * 0.5f, (float)zufall.NextDouble() - 0.5f).Normalized() * 0.11f;
                w.Rohr(p - d, p + d, 0.045f, 6); w.Rohr(p - d * 0.2f, p + d * 0.2f, 0.075f, 6);
            }
        return w;
    }

    /// <summary>Trafohaus aus Beton, steht hinter dem Kai und versorgt die Brücke.</summary>
    public static Werkstueck Trafohaus()
    {
        var w = new Werkstueck { Farbe = new Color(0.70f, 0.69f, 0.65f), Stoff = Stoff.Beton, Schmutz = 0.6f };
        w.Quader(-2.6f, 2.6f, -0.05f, 2.7f, -1.4f, 1.4f, 0.03f);
        using (w.Aus(Farben.BetonDunkel, Stoff.Beton, 0.5f)) w.Quader(-2.75f, 2.75f, 2.7f, 2.88f, -1.55f, 1.55f, 0.03f);
        using (w.Aus(new Color(0.22f, 0.32f, 0.28f), Stoff.Lack, 0.5f)) foreach (float x in new[] { -1.6f, 0.1f }) { w.Quader(x - 0.72f, x - 0.02f, 0.08f, 2.3f, 1.38f, 1.43f, 0.01f); w.Quader(x + 0.02f, x + 0.72f, 0.08f, 2.3f, 1.38f, 1.43f, 0.01f); }
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f))
        {
            foreach (float x in new[] { -1.98f, -1.24f, -0.28f, 0.46f }) for (int i = 0; i < 8; i++) w.Quader(new Vector3(x, 1.75f + i * 0.055f, 1.435f), new Vector3(0.5f, 0.02f, 0.02f), 0);
            for (int i = 0; i < 12; i++) w.Quader(new Vector3(1.75f, 0.6f + i * 0.12f, 1.41f), new Vector3(1.1f, 0.05f, 0.04f), 0);
        }
        using (w.Aus(Farben.Gelb, Stoff.Matt, 0.2f)) w.Prisma(new Vector2[] { new(0.30f, 1.25f), new(0.58f, 1.25f), new(0.44f, 1.50f) }, 1.43f, 1.437f, 0);
        w.Schrift("TS 3", new Transform3D(Basis.Identity, new Vector3(1.75f, 2.35f, 1.405f)), 0.22f, Farben.Schwarz);
        using (w.Aus(Farben.LichtWarm, Stoff.Leuchte, 0, 0.35f)) w.Quader(-0.95f, -0.55f, 2.45f, 2.56f, 1.40f, 1.50f, 0.01f);
        return w;
    }

    /// <summary>Ein Mensch in Warnkleidung, 1,80 m. Bewusst schlicht, er ist nur für den Maßstab da.</summary>
    public static Werkstueck Mensch(Color jacke, float armLinks = 0.12f, float armRechts = 0.12f)
    {
        var w = new Werkstueck { Stoff = Stoff.Matt, Schmutz = 0.15f };
        var hose = new Color(0.12f, 0.15f, 0.22f);
        var reflex = new Color(0.82f, 0.83f, 0.80f);
        foreach (int s in new[] { -1, 1 })
        {
            using (w.Aus(new Color(0.10f, 0.09f, 0.08f), Stoff.Gummi, 0.4f)) w.Quader(new Vector3(0.04f, 0.055f, s * 0.105f), new Vector3(0.28f, 0.11f, 0.105f), 0.035f);
            using (w.Aus(hose, Stoff.Matt, 0.2f)) { w.Rohr(new(-0.02f, 0.09f, s * 0.10f), new(0.0f, 0.48f, s * 0.095f), 0.062f, 12, 0.070f); w.Rohr(new(0.0f, 0.47f, s * 0.095f), new(0.0f, 0.90f, s * 0.08f), 0.072f, 12, 0.092f); }
            using (w.Aus(reflex, Stoff.Matt, 0)) w.Rohr(new(-0.008f, 0.30f, s * 0.0975f), new(-0.005f, 0.35f, s * 0.0965f), 0.070f, 12, 0.071f);
            float a = s < 0 ? armLinks : armRechts;
            var schulter = new Vector3(0, 1.43f, s * 0.20f);
            var ellbogen = schulter + new Vector3(0.05f + 0.10f * a, -Mathf.Cos(a) * 0.29f, s * Mathf.Sin(a) * 0.29f);
            var hand = ellbogen + new Vector3(0.10f, -Mathf.Cos(a * 1.5f) * 0.25f, s * Mathf.Sin(a * 1.5f) * 0.25f);
            using (w.Aus(jacke, Stoff.Matt, 0.15f)) { w.Rohr(schulter + new Vector3(0, 0.02f, -s * 0.02f), ellbogen, 0.066f, 12, 0.052f); w.Rohr(ellbogen, hand, 0.052f, 12, 0.042f); }
            using (w.Aus(reflex, Stoff.Matt, 0)) w.Rohr(ellbogen.Lerp(hand, 0.35f), ellbogen.Lerp(hand, 0.55f), 0.052f, 12, 0.050f);
            using (w.Aus(Farben.Schwarz, Stoff.Matt)) w.Rohr(hand, hand + (hand - ellbogen).Normalized() * 0.11f, 0.040f, 10, 0.030f);
        }
        // Rumpf als gestauchter Drehkörper
        using (w.Bei(new Transform3D(Basis.FromScale(new Vector3(0.66f, 1, 1)), Vector3.Zero)))
        {
            using (w.Aus(jacke, Stoff.Matt, 0.15f)) w.Drehteil(new Vector2[] { new(0.185f, 0.80f), new(0.19f, 0.95f), new(0.185f, 1.10f), new(0.215f, 1.32f), new(0.20f, 1.43f), new(0.12f, 1.50f), new(0.06f, 1.53f) }, 20, 80);
            using (w.Aus(reflex, Stoff.Matt, 0)) foreach (float y in new[] { 0.93f, 1.12f }) w.Drehteil(new Vector2[] { new(0.194f, y), new(0.196f, y + 0.055f) }, 20, 80);
        }
        using (w.Aus(new Color(0.72f, 0.53f, 0.42f), Stoff.Matt, 0)) { w.Rohr(new(0.0f, 1.49f, 0), new(0.01f, 1.58f, 0), 0.052f, 12); w.Drehteil(new Vector2[] { new(0.03f, 1.545f), new(0.066f, 1.575f), new(0.083f, 1.64f), new(0.083f, 1.70f) }, 16, 80); }
        using (w.Aus(Farben.Weiss, Stoff.Kunststoff, 0.2f)) { w.Drehteil(new Vector2[] { new(0.128f, 1.688f), new(0.130f, 1.698f), new(0.105f, 1.706f), new(0.100f, 1.745f), new(0.078f, 1.785f), new(0.04f, 1.805f), new(0, 1.81f) }, 20, 70); w.Quader(new Vector3(0.115f, 1.692f, 0), new Vector3(0.09f, 0.012f, 0.14f), 0.004f); }
        return w;
    }

    // ---------------------------------------------------------------- Umland: nur Umriss, immer weit weg

    public static Werkstueck Halle(float l, float b, float h, Color farbe)
    {
        var w = new Werkstueck { Farbe = farbe, Schmutz = 0.4f };
        w.Quader(-l / 2, l / 2, -0.1f, h, -b / 2, b / 2, 0);
        using (w.Aus(new Color(0.42f, 0.44f, 0.45f), Stoff.Matt)) w.Prisma(new Vector2[] { new(-b / 2 - 0.4f, h), new(b / 2 + 0.4f, h), new(0, h + b * 0.09f) }, -l / 2, l / 2, 0);
        using (w.Aus(new Color(0.24f, 0.26f, 0.28f), Stoff.Matt)) for (float x = -l / 2 + 6; x < l / 2 - 4; x += 9) w.Quader(new Vector3(x, 2.4f, b / 2), new Vector3(4.2f, 4.8f, 0.2f), 0);
        using (w.Aus(Farben.LichtWarm, Stoff.Leuchte, 0, 0.5f)) for (float x = -l / 2 + 6; x < l / 2 - 4; x += 18) w.Quader(new Vector3(x, 5.6f, b / 2 + 0.3f), new Vector3(0.8f, 0.3f, 0.3f), 0);
        return w;
    }

    public static Werkstueck Tank(float r, float h)
    {
        var w = new Werkstueck { Farbe = new Color(0.74f, 0.74f, 0.71f), Schmutz = 0.4f };
        w.Rohr(Vector3.Zero, new(0, h, 0), r, 28);
        w.Rohr(new(0, h, 0), new(0, h + r * 0.14f, 0), r, 28, 0.3f);
        return w;
    }

    public static Werkstueck Baum(int saat)
    {
        var z = new Random(saat);
        var w = new Werkstueck { Stoff = Stoff.Matt, Schmutz = 0 };
        using (w.Aus(new Color(0.24f, 0.20f, 0.16f), Stoff.Matt)) w.Rohr(Vector3.Zero, new(0, 4, 0), 0.25f, 5, 0.15f);
        for (int i = 0; i < 7; i++)
        {
            float g = 0.8f + (float)z.NextDouble() * 0.35f, r = 1.8f + (float)z.NextDouble() * 1.5f;
            using var _ = w.Aus(new Color(0.20f * g, 0.27f * g, 0.13f * g), Stoff.Matt, 0);
            using var ort = w.Bei((float)(z.NextDouble() - 0.5) * 4, 3.5f + (float)z.NextDouble() * 5, (float)(z.NextDouble() - 0.5) * 4);
            w.Drehteil(new Vector2[] { new(0, -r * 0.85f), new(r * 0.7f, -r * 0.6f), new(r, 0), new(r * 0.75f, r * 0.6f), new(0, r * 0.9f) }, 7, 80);
        }
        return w;
    }
}
