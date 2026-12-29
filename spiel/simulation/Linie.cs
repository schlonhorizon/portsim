using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>Ein Weg aus kurzen geraden Stücken, in Millimetern. Stellen darauf werden als Strecke vom Anfang angegeben.</summary>
public sealed class Linie
{
    private readonly int[] _x, _y, _s;

    public Linie(IReadOnlyList<(int X, int Y)> punkte)
    {
        var x = new List<int>();
        var y = new List<int>();
        var s = new List<int>();
        foreach (var (px, py) in punkte)
        {
            int weiter = x.Count == 0 ? 0 : Abstand(x[^1], y[^1], px, py);
            if (x.Count > 0 && weiter == 0) continue;
            s.Add(x.Count == 0 ? 0 : s[^1] + weiter);
            x.Add(px);
            y.Add(py);
        }
        if (x.Count < 2) throw new ArgumentException("Ein Weg braucht zwei verschiedene Punkte");
        _x = x.ToArray();
        _y = y.ToArray();
        _s = s.ToArray();
    }

    public int Laenge => _s[^1];
    public int Punkte => _x.Length;
    public (int X, int Y) Punkt(int i) => (_x[i], _y[i]);

    public (int X, int Y) Ort(int s)
    {
        int i = Stueck(s);
        long l = _s[i + 1] - _s[i], u = Math.Clamp(s, 0, Laenge) - _s[i];
        return ((int)(_x[i] + (_x[i + 1] - _x[i]) * u / l), (int)(_y[i] + (_y[i + 1] - _y[i]) * u / l));
    }

    /// <summary>Richtung an dieser Stelle, Länge 1000.</summary>
    public (int Dx, int Dy) Richtung(int s)
    {
        int i = Stueck(s);
        long l = _s[i + 1] - _s[i];
        return ((int)((_x[i + 1] - _x[i]) * 1000L / l), (int)((_y[i + 1] - _y[i]) * 1000L / l));
    }

    private int Stueck(int s)
    {
        int i = 0;
        while (i < _s.Length - 2 && s >= _s[i + 1]) i++;
        return i;
    }

    public static int Abstand(long ax, long ay, long bx, long by) => (int)Karte.Wurzel((ax - bx) * (ax - bx) + (ay - by) * (ay - by));

    /// <summary>Kurve von a nach b, die in Richtung da losgeht und in Richtung db ankommt (Richtungen mit Länge 1000).</summary>
    public static List<(int, int)> Bogen((int X, int Y) a, (int Dx, int Dy) da, (int X, int Y) b, (int Dx, int Dy) db, int griff, int teile = 16)
    {
        long ax = a.X + (long)da.Dx * griff / 1000, ay = a.Y + (long)da.Dy * griff / 1000;
        long bx = b.X - (long)db.Dx * griff / 1000, by = b.Y - (long)db.Dy * griff / 1000;
        var p = new List<(int, int)>();
        long n3 = (long)teile * teile * teile;
        for (long i = 0; i <= teile; i++)
        {
            long r = teile - i;
            long k0 = r * r * r, k1 = 3 * r * r * i, k2 = 3 * r * i * i, k3 = i * i * i;
            p.Add(((int)((k0 * a.X + k1 * ax + k2 * bx + k3 * b.X) / n3), (int)((k0 * a.Y + k1 * ay + k2 * by + k3 * b.Y) / n3)));
        }
        return p;
    }
}
