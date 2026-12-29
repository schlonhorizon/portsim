using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>
/// Ein gedrehtes Koordinatenkreuz mit dem Ursprung der Karte. Lager rechnen darin wie auf Karopapier: x längs der Straße, y quer dazu.
/// So darf alles schräg stehen, ohne dass der Betrieb davon weiß.
/// </summary>
/// <param name="Ex">Richtung von x in Millionsteln, <paramref name="Ey"/> ebenso.</param>
public readonly record struct Achse(int Ex, int Ey)
{
    private const long Eins = 1_000_000;

    public static readonly Achse Osten = new((int)Eins, 0);

    public static Achse Von((int X, int Y) a, (int X, int Y) b)
    {
        long dx = (long)b.X - a.X, dy = (long)b.Y - a.Y, groesser = Math.Max(Math.Abs(dx), Math.Abs(dy));
        if (groesser == 0) throw new Baufehler("Anfang und Ende liegen aufeinander.");
        long mal = Math.Max(1, 1_000_000_000 / groesser);
        long l = Karte.Wurzel(dx * mal * dx * mal + dy * mal * dy * mal);
        return new Achse((int)Rund(dx * mal * Eins, l), (int)Rund(dy * mal * Eins, l));
    }

    /// <summary>Dieselbe Linie, aber immer nach Osten, bei genau senkrechten nach Norden.</summary>
    public Achse Nordost => Ex > 0 || Ex == 0 && Ey > 0 ? this : Umgekehrt;
    public Achse Umgekehrt => new(-Ex, -Ey);
    /// <summary>Eine Vierteldrehung nach links.</summary>
    public Achse Links => new(-Ey, Ex);

    /// <summary>Von hier in Kartenkoordinaten.</summary>
    public (int X, int Y) Welt(long x, long y) => ((int)Rund(Ex * x - Ey * y, Eins), (int)Rund(Ey * x + Ex * y, Eins));
    /// <summary>Aus Kartenkoordinaten hierher.</summary>
    public (int X, int Y) Hier(long x, long y) => ((int)Rund(Ex * x + Ey * y, Eins), (int)Rund(Ex * y - Ey * x, Eins));
    public (int X, int Y) Hier((int X, int Y) p) => Hier(p.X, p.Y);
    /// <summary>Ein Punkt, so weit längs und so weit links von einem anderen.</summary>
    public (int X, int Y) Ab((int X, int Y) p, long laengs, long links)
    {
        var (dx, dy) = Welt(laengs, links);
        return (p.X + dx, p.Y + dy);
    }

    /// <summary>1.000.000 heißt gleiche Richtung, 0 quer.</summary>
    public long Gleich(Achse b) => ((long)Ex * b.Ex + (long)Ey * b.Ey) / Eins;
    /// <summary>Über 0 heißt: b zeigt nach links.</summary>
    public long Quer(Achse b) => ((long)Ex * b.Ey - (long)Ey * b.Ex) / Eins;
    /// <summary>Weichen die Linien um weniger als ein Zwanzigstel Grad ab?</summary>
    public bool Parallel(Achse b) => Math.Abs(Quer(b)) < 900;

    private static long Rund(long a, long b)
    {
        long halb = b / 2;
        return a >= 0 ? (a + halb) / b : -((-a + halb) / b);
    }
}

/// <summary>Flächen und Linien auf der Karte, alles in ganzen Millimetern.</summary>
public static class Geometrie
{
    /// <summary>Doppelte Fläche des Dreiecks. Über 0 heißt: c liegt links von a nach b.</summary>
    public static long Kreuz((int X, int Y) a, (int X, int Y) b, (int X, int Y) c) => ((long)b.X - a.X) * ((long)c.Y - a.Y) - ((long)b.Y - a.Y) * ((long)c.X - a.X);

    /// <summary>Haben die beiden Strecken einen Punkt gemeinsam? Auch bloßes Berühren zählt.</summary>
    public static bool Treffen((int X, int Y) a, (int X, int Y) b, (int X, int Y) c, (int X, int Y) d)
    {
        if (Math.Max(a.X, b.X) < Math.Min(c.X, d.X) || Math.Max(c.X, d.X) < Math.Min(a.X, b.X) || Math.Max(a.Y, b.Y) < Math.Min(c.Y, d.Y) || Math.Max(c.Y, d.Y) < Math.Min(a.Y, b.Y)) return false;
        return Math.Sign(Kreuz(a, b, c)) * Math.Sign(Kreuz(a, b, d)) <= 0 && Math.Sign(Kreuz(c, d, a)) * Math.Sign(Kreuz(c, d, b)) <= 0;
    }

    /// <summary>Schnittpunkt zweier Strecken. Null, wenn sie sich nicht schneiden oder gleich laufen.</summary>
    public static (int X, int Y)? Schnitt((int X, int Y) a, (int X, int Y) b, (int X, int Y) c, (int X, int Y) d)
    {
        if (!Treffen(a, b, c, d)) return null;
        long k1 = Math.Abs(Kreuz(c, d, a)), k2 = Math.Abs(Kreuz(c, d, b));
        if (k1 + k2 == 0) return null;
        long teil = k1 / Math.Max(1, (k1 + k2) / 1_000_000); // Millionstel des Wegs von a nach b
        teil = Math.Min(teil, 1_000_000);
        return ((int)(a.X + ((long)b.X - a.X) * teil / 1_000_000), (int)(a.Y + ((long)b.Y - a.Y) * teil / 1_000_000));
    }

    public static bool Innen(IReadOnlyList<(int X, int Y)> v, long x, long y)
    {
        bool innen = false;
        for (int i = 0, k = v.Count - 1; i < v.Count; k = i++)
        {
            var (xi, yi) = v[i];
            var (xk, yk) = v[k];
            if (yi > y == yk > y) continue;
            long links = ((long)xk - xi) * (y - yi) - (x - xi) * ((long)yk - yi);
            if (yk > yi ? links > 0 : links < 0) innen = !innen;
        }
        return innen;
    }

    /// <summary>Doppelter Flächeninhalt, über 0, wenn die Ecken gegen den Uhrzeigersinn liegen.</summary>
    public static long DoppelteFlaeche(IReadOnlyList<(int X, int Y)> v)
    {
        long f = 0;
        for (int i = 1; i + 1 < v.Count; i++) f += Kreuz(v[0], v[i], v[i + 1]);
        return f;
    }

    /// <summary>Kreuzt oder berührt sich der Rand irgendwo selbst?</summary>
    public static bool Verschlungen(IReadOnlyList<(int X, int Y)> v)
    {
        int n = v.Count;
        for (int i = 0; i < n; i++)
            for (int k = i + 1; k < n; k++)
            {
                var (a, b, c, d) = (v[i], v[(i + 1) % n], v[k], v[(k + 1) % n]);
                if (k == i + 1 || i == 0 && k == n - 1)
                {
                    // Nachbarn teilen sich eine Ecke. Falsch ist es nur, wenn die eine Kante auf der anderen zurückläuft.
                    var (ecke, x, y) = k == i + 1 ? (b, a, d) : (a, b, c);
                    if (Kreuz(ecke, x, y) == 0 && ((long)x.X - ecke.X) * ((long)y.X - ecke.X) + ((long)x.Y - ecke.Y) * ((long)y.Y - ecke.Y) > 0) return true;
                }
                else if (Treffen(a, b, c, d)) return true;
            }
        return false;
    }

    /// <summary>Überdecken sich zwei Flächen, auch wenn eine ganz in der anderen liegt? Ein gemeinsamer Rand allein zählt nicht.</summary>
    public static bool Ueberdeckt(IReadOnlyList<(int X, int Y)> a, IReadOnlyList<(int X, int Y)> b)
    {
        for (int i = 0; i < a.Count; i++)
            for (int k = 0; k < b.Count; k++)
            {
                var (p, q, r, s) = (a[i], a[(i + 1) % a.Count], b[k], b[(k + 1) % b.Count]);
                if (Math.Sign(Kreuz(p, q, r)) * Math.Sign(Kreuz(p, q, s)) < 0 && Math.Sign(Kreuz(r, s, p)) * Math.Sign(Kreuz(r, s, q)) < 0) return true;
            }
        return MitteIn(a, b) || MitteIn(b, a);
    }

    private static bool MitteIn(IReadOnlyList<(int X, int Y)> a, IReadOnlyList<(int X, int Y)> b)
    {
        // Ein Punkt knapp innerhalb jeder Ecke genügt, weil sich die Ränder nicht kreuzen
        long x = 0, y = 0;
        foreach (var p in a) { x += p.X; y += p.Y; }
        if (Innen(a, x / a.Count, y / a.Count) && Innen(b, x / a.Count, y / a.Count)) return true;
        for (int i = 0; i < a.Count; i++)
        {
            var (p, q, r) = (a[i], a[(i + 1) % a.Count], a[(i + 2) % a.Count]);
            var m = ((int)(((long)p.X + q.X * 2L + r.X) / 4), (int)(((long)p.Y + q.Y * 2L + r.Y) / 4));
            if (Innen(a, m.Item1, m.Item2) && Innen(b, m.Item1, m.Item2)) return true;
        }
        return false;
    }

    /// <summary>Überlappen sich zwei Flächen ohne einspringende Ecken um mehr als ein paar Zentimeter?</summary>
    public static bool Stoesst((int X, int Y)[] a, (int X, int Y)[] b) => !Trennt(a, b) && !Trennt(b, a);

    private static bool Trennt((int X, int Y)[] a, (int X, int Y)[] b)
    {
        const long spiel = 30;
        for (int i = 0; i < a.Length; i++)
        {
            var (p, q) = (a[i], a[(i + 1) % a.Length]);
            long nx = (long)q.Y - p.Y, ny = (long)p.X - q.X, l = Karte.Wurzel(nx * nx + ny * ny);
            long a0 = long.MaxValue, a1 = long.MinValue, b0 = long.MaxValue, b1 = long.MinValue;
            foreach (var r in a) { long s = nx * (r.X - p.X) + ny * (r.Y - p.Y); (a0, a1) = (Math.Min(a0, s), Math.Max(a1, s)); }
            foreach (var r in b) { long s = nx * (r.X - p.X) + ny * (r.Y - p.Y); (b0, b1) = (Math.Min(b0, s), Math.Max(b1, s)); }
            if (a1 <= b0 + spiel * l || b1 <= a0 + spiel * l) return true;
        }
        return false;
    }

    /// <summary>Ein Rechteck: von „x0“ bis „x1“ längs und von „y0“ bis „y1“ quer in diesem Koordinatenkreuz.</summary>
    public static (int X, int Y)[] Rechteck(Achse a, int x0, int y0, int x1, int y1) => [a.Welt(x0, y0), a.Welt(x1, y0), a.Welt(x1, y1), a.Welt(x0, y1)];
}
