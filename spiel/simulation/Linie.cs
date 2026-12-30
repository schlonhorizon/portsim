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

    /// <summary>Das Stück von „von“ bis „bis“.</summary>
    public Linie Teil(int von, int bis)
    {
        var p = new List<(int, int)> { Ort(von) };
        for (int i = 0; i < _s.Length; i++) if (_s[i] > von + 20 && _s[i] < bis - 20) p.Add((_x[i], _y[i]));
        p.Add(Ort(bis));
        return new Linie(p);
    }

    public Linie Umgekehrt()
    {
        var p = new List<(int, int)>();
        for (int i = _s.Length - 1; i >= 0; i--) p.Add((_x[i], _y[i]));
        return new Linie(p);
    }

    /// <summary>Halbmesser der engsten Stelle, geschätzt aus je drei aufeinanderfolgenden Punkten.</summary>
    public int EngsterRadius()
    {
        long eng = 10_000_000;
        for (int i = 1; i + 1 < _s.Length; i++)
        {
            var (a, b) = (Richtung(_s[i] - 1), Richtung(_s[i]));
            long dreht = Math.Abs((long)a.Dx * b.Dy - (long)a.Dy * b.Dx) / 1000; // Tausendstel, bei kleinen Winkeln der Winkel selbst
            if (dreht > 0) eng = Math.Min(eng, (_s[i + 1] - _s[i - 1]) / 2 * 1000L / dreht);
        }
        return (int)eng;
    }

    /// <summary>Eine Linie, die überall so weit links daneben verläuft. Unter 0 heißt rechts.</summary>
    public Linie Daneben(int links)
    {
        var p = new List<(int, int)>();
        for (int i = 0; i < _s.Length; i++)
        {
            var (a, b) = (Richtung(Math.Max(0, _s[i] - 1)), Richtung(_s[i]));
            long dx = a.Dx + b.Dx, dy = a.Dy + b.Dy, l = Math.Max(1, Karte.Wurzel(dx * dx + dy * dy));
            p.Add(((int)(_x[i] - dy * links / l), (int)(_y[i] + dx * links / l)));
        }
        return new Linie(p);
    }

    /// <summary>Alle „schritt“ mm ein Punkt, der letzte nur, wenn er genau darauf fällt.</summary>
    public (int X, int Y)[] Proben(int von, int bis, int schritt)
    {
        if (bis < von) return [];
        var p = new (int, int)[(bis - von) / schritt + 1];
        for (int i = 0; i < p.Length; i++) p[i] = Ort(von + i * schritt);
        return p;
    }

    /// <summary>Die Stelle, die diesem Punkt am nächsten ist, und wie weit er entfernt ist.</summary>
    public (int Stelle, int Abstand) Fuss(long x, long y)
    {
        long bestens = long.MaxValue;
        int stelle = 0;
        for (int i = 0; i + 1 < _s.Length; i++)
        {
            long dx = _x[i + 1] - _x[i], dy = _y[i + 1] - _y[i], l = _s[i + 1] - _s[i];
            long t = Math.Clamp(((x - _x[i]) * dx + (y - _y[i]) * dy) / l, 0, l);
            long fx = _x[i] + dx * t / l - x, fy = _y[i] + dy * t / l - y, d = fx * fx + fy * fy;
            if (d >= bestens) continue;
            (bestens, stelle) = (d, _s[i] + (int)t);
        }
        return (stelle, (int)Karte.Wurzel(bestens));
    }

    /// <summary>Die erste Stelle, an der es so eng umbiegt, dass man 3 m weiter keine 2 m weit gekommen ist, sonst -1.</summary>
    public int Kehre()
    {
        for (int s = 0; s + 3_000 <= Laenge; s += 1_000)
        {
            var (p, q) = (Ort(s), Ort(s + 3_000));
            if (Abstand(p.X, p.Y, q.X, q.Y) < 2_000) return s;
        }
        return -1;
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
