using System;
using System.Collections.Generic;

namespace Portsim.Labor.Bauen;

/// <summary>Feste Maße des Labors, alle in Millimetern.</summary>
public static class Mass
{
    /// <summary>Höhe des Landes und jeder Kaikante über dem Wasserspiegel.</summary>
    public const int Kaihoehe = 3_000;
    /// <summary>Tiefe des Hafenbeckens vor einer Kaimauer.</summary>
    public const int Sohle = 8_000;
    /// <summary>So weit hinter der Mauer wird der Boden bis zur Kante aufgefüllt.</summary>
    public const int Hinterfuellung = 40_000;
    /// <summary>So breit ist das Becken vor der Mauer.</summary>
    public const int Becken = 50_000;
    /// <summary>Breite des natürlichen Ufers vom Wasser bis auf Landhöhe.</summary>
    public const int Ufer = 24_000;
    /// <summary>Ab dieser Höhe trägt der Boden eine Straße.</summary>
    public const int Trocken = 300;
    /// <summary>Gerade Kante, die ein Schiff zum Anlegen braucht.</summary>
    public const int Schiffskante = 100_000;
    /// <summary>Am Rand der Karte bleibt ein Streifen frei.</summary>
    public const int Rand = 10_000;
}

/// <summary>
/// Das natürliche Gelände: Land im Norden, Wasser im Süden, dazwischen ein schräges Ufer.
/// Es ändert sich nie. Was Bauwerke am Boden ändern, rechnet <see cref="Boden"/> darüber.
/// </summary>
public sealed class Karte
{
    private readonly P[] _land;
    private readonly Rahmen _nah;
    private static readonly (int Abstand, int Tiefe)[] Tiefen = [(0, 0), (Mass.Ufer, 2_500), (80_000, 5_000), (200_000, 8_000), (500_000, 11_000)];

    public int Breite { get; } = 1_600_000;
    public int Hoehe { get; } = 1_200_000;

    /// <summary>Die Uferlinie von West nach Ost, für die Ansicht.</summary>
    public IReadOnlyList<P> Kueste { get; }

    public Karte()
    {
        // Erfundene Küste, in Metern. Von (100, 540) bis (700, 330) läuft sie schräg.
        (int, int)[] m = [(-40000, 700), (-600, 560), (100, 540), (380, 470), (700, 330), (860, 300), (1000, 340), (1150, 470), (1330, 520), (1500, 500), (2200, 540), (40000, 700)];
        var linie = new List<P>();
        foreach (var (x, y) in m) linie.Add(new P(x * 1000, y * 1000));
        linie = Runde(Runde(linie));
        Kueste = linie.ToArray();
        linie.Add(new P(40_000_000, 40_000_000));
        linie.Add(new P(-40_000_000, 40_000_000));
        _land = linie.ToArray();
        _nah = new Rahmen(-700_000, -700_000, Breite + 700_000, Hoehe + 700_000);
    }

    /// <summary>Schneidet jede Ecke bei einem und drei Vierteln ab, die Enden bleiben.</summary>
    private static List<P> Runde(List<P> v)
    {
        var neu = new List<P> { v[0] };
        for (int i = 0; i + 1 < v.Count; i++)
        {
            P a = v[i], b = v[i + 1];
            neu.Add(new P((int)((3L * a.X + b.X) / 4), (int)((3L * a.Y + b.Y) / 4)));
            neu.Add(new P((int)((a.X + 3L * b.X) / 4), (int)((a.Y + 3L * b.Y) / 4)));
        }
        neu.Add(v[^1]);
        return neu;
    }

    public bool Innen(P p, int rand = Mass.Rand) => p.X >= rand && p.Y >= rand && p.X <= Breite - rand && p.Y <= Hoehe - rand;

    /// <summary>Höhe ohne jedes Bauwerk. 0 ist der Wasserspiegel.</summary>
    public int Natur(P p)
    {
        bool land = Zahl.Enthaelt(_land, p);
        long naechster = long.MaxValue;
        // Nur die Uferlinie zählt, nicht die beiden Hilfskanten weit im Norden
        for (int i = 0; i + 1 < Kueste.Count; i++)
        {
            P a = Kueste[i], b = Kueste[i + 1];
            if (_nah.Enthaelt(p) && !new Rahmen(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y)).Weiter(600_000).Enthaelt(p)) continue;
            naechster = Math.Min(naechster, Abstand(a, b, p));
        }
        int abstand = (int)Math.Min(naechster, 100_000_000);
        if (land) return (int)((long)Mass.Kaihoehe * Math.Min(abstand, Mass.Ufer) / Mass.Ufer);
        for (int i = 1; i < Tiefen.Length; i++)
        {
            var (a0, t0) = Tiefen[i - 1];
            var (a1, t1) = Tiefen[i];
            if (abstand < a1) return -(int)(t0 + (long)(t1 - t0) * (abstand - a0) / (a1 - a0));
        }
        return -Tiefen[^1].Tiefe;
    }

    private static long Abstand(P a, P b, P p)
    {
        long dx = b.X - a.X, dy = b.Y - a.Y, l2 = dx * dx + dy * dy;
        long px = (long)p.X - a.X, py = (long)p.Y - a.Y;
        Int128 t = (Int128)px * dx + (Int128)py * dy;
        if (t < 0) t = 0;
        if (t > l2) t = l2;
        long nx = (long)(dx * t / l2), ny = (long)(dy * t / l2);
        return Zahl.Wurzel((px - nx) * (px - nx) + (py - ny) * (py - ny));
    }
}
