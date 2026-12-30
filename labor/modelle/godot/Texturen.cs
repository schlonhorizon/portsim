using System;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Modelle;

/// <summary>Alle Texturen entstehen beim Start aus Rechenvorschriften. Sie wiederholen sich nahtlos, es gibt keine Bilddateien.</summary>
public static class Texturen
{
    // ---------------------------------------------------------------- Rauschen, das sich nach „periode“ Feldern wiederholt

    private static float Zufall(int x, int y, int saat)
    {
        uint h = (uint)(x * 374761393 + y * 668265263 + saat * 1442695041);
        h = (h ^ h >> 13) * 1274126177;
        h ^= h >> 16;
        return (h & 0xFFFFFF) / 16777216f;
    }

    private static int Rest(int a, int n) { int r = a % n; return r < 0 ? r + n : r; }

    private static float Wert(float x, float y, int px, int py, int saat)
    {
        int ix = (int)MathF.Floor(x), iy = (int)MathF.Floor(y);
        float fx = x - ix, fy = y - iy;
        fx = fx * fx * fx * (fx * (fx * 6 - 15) + 10);
        fy = fy * fy * fy * (fy * (fy * 6 - 15) + 10);
        float Z(int a, int b) => Zufall(Rest(ix + a, px), Rest(iy + b, py), saat);
        float oben = Z(0, 0) + (Z(1, 0) - Z(0, 0)) * fx, unten = Z(0, 1) + (Z(1, 1) - Z(0, 1)) * fx;
        return oben + (unten - oben) * fy;
    }

    /// <param name="u">0 bis 1 über die Kachel.</param>
    private static float Fbm(float u, float v, int periode, int oktaven, int saat, float rau = 0.5f, int periodeY = 0)
    {
        if (periodeY == 0) periodeY = periode;
        float summe = 0, gewicht = 1, alles = 0;
        for (int o = 0; o < oktaven; o++)
        {
            summe += gewicht * Wert(u * periode, v * periodeY, periode, periodeY, saat + o * 17);
            alles += gewicht;
            gewicht *= rau;
            periode *= 2;
            periodeY *= 2;
        }
        return summe / alles;
    }

    /// <summary>Abstand zum nächsten und zweitnächsten Punkt und eine Zufallszahl des nächsten.</summary>
    private static (float, float, float) Zellen(float u, float v, int periode, int saat)
    {
        float x = u * periode, y = v * periode;
        int ix = (int)MathF.Floor(x), iy = (int)MathF.Floor(y);
        float d1 = 9, d2 = 9, wer = 0;
        for (int b = -1; b <= 1; b++)
            for (int a = -1; a <= 1; a++)
            {
                int cx = Rest(ix + a, periode), cy = Rest(iy + b, periode);
                float dx = ix + a + Zufall(cx, cy, saat) - x, dy = iy + b + Zufall(cx, cy, saat + 5) - y;
                float d = MathF.Sqrt(dx * dx + dy * dy);
                if (d < d1) { d2 = d1; d1 = d; wer = Zufall(cx, cy, saat + 9); }
                else if (d < d2) d2 = d;
            }
        return (d1, d2, wer);
    }

    private static float Stufe(float a, float b, float x) { x = Math.Clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }

    private static ImageTexture Male(int n, Func<float, float, (float, float, float, float)> punkt)
    {
        var bytes = new byte[n * n * 4];
        Parallel.For(0, n, y =>
        {
            for (int x = 0; x < n; x++)
            {
                var (r, g, b, a) = punkt((x + 0.5f) / n, (y + 0.5f) / n);
                int i = (y * n + x) * 4;
                bytes[i] = B(r); bytes[i + 1] = B(g); bytes[i + 2] = B(b); bytes[i + 3] = B(a);
            }
        });
        return Fertig(n, bytes);
        static byte B(float f) => (byte)Math.Clamp(f * 255 + 0.5f, 0, 255);
    }

    private static ImageTexture Fertig(int n, byte[] bytes)
    {
        var bild = Image.CreateFromData(n, n, false, Image.Format.Rgba8, bytes);
        bild.GenerateMipmaps();
        return ImageTexture.CreateFromImage(bild);
    }

    /// <summary>Höhenfeld zu Neigung (r, g), dazu zwei freie Kanäle.</summary>
    private static ImageTexture Relief(int n, float staerke, Func<float, float, (float hoehe, float b, float a)> punkt)
    {
        var h = new float[n * n];
        var bytes = new byte[n * n * 4];
        Parallel.For(0, n, y =>
        {
            for (int x = 0; x < n; x++)
            {
                var (hoehe, b, a) = punkt((x + 0.5f) / n, (y + 0.5f) / n);
                h[y * n + x] = hoehe;
                bytes[(y * n + x) * 4 + 2] = (byte)Math.Clamp(b * 255 + 0.5f, 0, 255);
                bytes[(y * n + x) * 4 + 3] = (byte)Math.Clamp(a * 255 + 0.5f, 0, 255);
            }
        });
        Parallel.For(0, n, y =>
        {
            for (int x = 0; x < n; x++)
            {
                float dx = h[y * n + (x + 1) % n] - h[y * n + (x + n - 1) % n], dy = h[(y + 1) % n * n + x] - h[(y + n - 1) % n * n + x];
                bytes[(y * n + x) * 4] = (byte)Math.Clamp(127.5f - dx * staerke * 127.5f, 0, 255);
                bytes[(y * n + x) * 4 + 1] = (byte)Math.Clamp(127.5f - dy * staerke * 127.5f, 0, 255);
            }
        });
        return Fertig(n, bytes);
    }

    // ---------------------------------------------------------------- Die einzelnen Texturen

    /// <summary>Allzweck: große Flecken, feine Flecken, Kratzer und Abplatzer, senkrechte Läufer.</summary>
    public static ImageTexture Muster() => Male(1024, (u, v) =>
    {
        float gross = Stufe(0.25f, 0.75f, Fbm(u, v, 4, 5, 3));
        float fein = Fbm(u, v, 28, 4, 71, 0.6f);
        // Abplatzer: ausgefranste Flecken in sehr verschiedenen Größen, die meisten Felder bleiben leer
        float wx = u + 0.030f * (Fbm(u, v, 40, 4, 7, 0.65f) - 0.5f), wy = v + 0.030f * (Fbm(u, v, 40, 4, 8, 0.65f) - 0.5f);
        var (d, _, wer) = Zellen(wx, wy, 22, 31);
        float gross2 = wer > 0.70f ? (wer - 0.70f) / 0.30f : 0;
        float platz = gross2 > 0 ? 1 - Stufe(0.03f + 0.22f * gross2 * gross2, 0.14f + 0.42f * gross2, d) : 0;
        platz = Math.Max(platz * (0.55f + 0.6f * fein), 0.75f * Stufe(0.60f, 0.78f, Fbm(u, v, 70, 3, 91, 0.6f)) * Stufe(0.45f, 0.7f, gross));
        float laeufer = Fbm(u, v, 48, 3, 55, 0.55f, 2) * 0.7f + Fbm(u, v, 9, 3, 56, 0.5f, 2) * 0.3f;
        return (gross, fein, platz, Stufe(0.3f, 0.72f, laeufer));
    });

    /// <summary>Asphalt: Splitt in dunklem Bitumen. b Helligkeit, a Höhe.</summary>
    public static ImageTexture Asphalt() => Relief(1024, 2.6f, (u, v) =>
    {
        var (d, d2, wer) = Zellen(u, v, 92, 11);
        var (e, _, wer2) = Zellen(u, v, 170, 23);
        float stein = Stufe(0.0f, 0.34f, d2 - d) * (0.45f + 0.55f * wer);
        float klein = (1 - Stufe(0.1f, 0.5f, e)) * wer2;
        float grund = Fbm(u, v, 40, 4, 41);
        float hoehe = 0.62f * stein + 0.2f * klein + 0.3f * grund;
        float hell = 0.30f + 0.34f * stein * (0.35f + wer * 0.9f) + 0.16f * klein + 0.22f * grund;
        return (hoehe, hell, hoehe);
    });

    /// <summary>Beton: Besenstrich, Poren, Wolken.</summary>
    public static ImageTexture Beton() => Relief(1024, 3.2f, (u, v) =>
    {
        float strich = Fbm(u, v, 170, 2, 13, 0.5f, 5);
        float wolke = Fbm(u, v, 5, 6, 19, 0.55f);
        var (d, _, wer) = Zellen(u, v, 60, 29);
        float pore = wer > 0.80f ? 1 - Stufe(0.05f, 0.16f + 0.1f * wer, d) : 0;
        float korn = Fbm(u, v, 200, 2, 37);
        return (0.35f * strich + 0.15f * korn - 0.7f * pore, 0.30f + 0.32f * wolke + 0.16f * strich + 0.14f * korn - 0.30f * pore, 1 - pore);
    });

    /// <summary>Große Muster für den Boden: Risse, Flicken, Mulden für Pfützen, Bewuchs.</summary>
    public static ImageTexture Bodenmuster() => Male(2048, (u, v) =>
    {
        float wx = u + 0.030f * (Fbm(u, v, 14, 5, 101) - 0.5f), wy = v + 0.030f * (Fbm(u, v, 14, 5, 103) - 0.5f);
        var (d, d2, _) = Zellen(wx, wy, 7, 107);
        float da = Stufe(0.50f, 0.62f, Fbm(u, v, 6, 3, 109));
        float riss = (1 - Stufe(0.004f, 0.022f, d2 - d)) * da;
        float mulde = Fbm(u, v, 5, 5, 113, 0.48f);
        float wolke = Fbm(u, v, 9, 5, 127, 0.55f);
        float gras = Stufe(0.52f, 0.70f, Fbm(u, v, 60, 3, 131, 0.6f));
        return (riss, wolke, mulde, gras);
    });

    /// <summary>Wasser: Summe vieler Wellenzüge mit ganzzahliger Wellenzahl. r und g Neigung, b Höhe.</summary>
    public static ImageTexture Wellen(int saat, int wellen, int kleinste, int groesste, float wind)
    {
        const int n = 1024;
        var zufall = new Random(saat);
        var zug = new (int kx, int ky, float weite, float phase)[wellen];
        for (int i = 0; i < wellen; i++)
        {
            float k = kleinste * MathF.Pow((float)groesste / kleinste, (float)zufall.NextDouble());
            float w = wind + (float)(zufall.NextDouble() + zufall.NextDouble() - 1) * 1.5f;
            zug[i] = ((int)MathF.Round(k * MathF.Cos(w)), (int)MathF.Round(k * MathF.Sin(w)), MathF.Pow(k, -1.55f), (float)zufall.NextDouble() * MathF.Tau);
        }
        // Sinus aus einer Tabelle: die Phase ist immer ein ganzer Teil von n
        var hoehe = new float[n * n]; var sx = new float[n * n]; var sy = new float[n * n];
        Parallel.For(0, n, y =>
        {
            foreach (var (kx, ky, weite, phase) in zug)
            {
                float c = MathF.Cos(MathF.Tau * kx / n), s = MathF.Sin(MathF.Tau * kx / n);
                float p = phase + MathF.Tau * (ky * y % n) / n;
                float co = MathF.Cos(p), si = MathF.Sin(p);
                for (int x = 0; x < n; x++)
                {
                    int i = y * n + x;
                    hoehe[i] += weite * si; sx[i] += weite * kx * co; sy[i] += weite * ky * co;
                    (co, si) = (co * c - si * s, si * c + co * s);
                }
            }
        });
        double q = 0, qh = 0;
        for (int i = 0; i < n * n; i++) { q += sx[i] * sx[i] + sy[i] * sy[i]; qh += hoehe[i] * hoehe[i]; }
        float f = 0.30f / (float)Math.Sqrt(q / (2.0 * n * n)), fh = 0.18f / (float)Math.Sqrt(qh / (n * n));
        return Male(n, (u, v) =>
        {
            int i = (int)(v * n) * n + (int)(u * n);
            return (0.5f + 0.5f * sx[i] * f, 0.5f + 0.5f * sy[i] * f, 0.5f + hoehe[i] * fh, 1);
        });
    }
}
