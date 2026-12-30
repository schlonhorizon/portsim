using System;
using System.Collections.Generic;

namespace Portsim.Labor.Bauen;

/// <summary>Ein Ort oder eine Richtung in ganzen Millimetern. x nach Osten, y nach Norden.</summary>
public readonly record struct P(int X, int Y)
{
    public static P operator +(P a, P b) => new(a.X + b.X, a.Y + b.Y);
    public static P operator -(P a, P b) => new(a.X - b.X, a.Y - b.Y);
    public static P operator -(P a) => new(-a.X, -a.Y);

    /// <summary>Positiv, wenn b links von dieser Richtung liegt.</summary>
    public long Kreuz(P b) => (long)X * b.Y - (long)Y * b.X;
    public long Mal(P b) => (long)X * b.X + (long)Y * b.Y;
    public long Quadrat => (long)X * X + (long)Y * Y;
    public int Laenge => (int)Zahl.Wurzel(Quadrat);

    /// <summary>Um 90° nach links gedreht.</summary>
    public P Links => new(-Y, X);

    /// <summary>Dieselbe Richtung mit der verlangten Länge. Eine Richtung ohne Länge bleibt, wie sie ist.</summary>
    public P Auf(int laenge)
    {
        long l = Zahl.Wurzel(Quadrat);
        return l == 0 ? this : new((int)Zahl.Teile((long)X * laenge, l), (int)Zahl.Teile((long)Y * laenge, l));
    }

    /// <summary>Mit einem Bruch malgenommen.</summary>
    public P Bruch(long zaehler, long nenner) => new((int)Zahl.Teile(X * zaehler, nenner), (int)Zahl.Teile(Y * zaehler, nenner));

    public int Bis(P b) => (b - this).Laenge;
    public override string ToString() => $"({X / 1000.0:0.###} m, {Y / 1000.0:0.###} m)";
}

/// <summary>Rechnen mit ganzen Zahlen: Wurzel, Strecken, Vielecke.</summary>
public static class Zahl
{
    /// <summary>Ganzzahlige Wurzel, abgerundet.</summary>
    public static long Wurzel(long n)
    {
        if (n < 2) return n < 0 ? 0 : n;
        long x = (long)Math.Sqrt(n);
        while (x * x > n) x--;
        while ((x + 1) * (x + 1) <= n) x++;
        return x;
    }

    /// <summary>Teilen mit kaufmännischem Runden.</summary>
    public static long Teile(long zaehler, long nenner)
    {
        if (nenner < 0) { zaehler = -zaehler; nenner = -nenner; }
        return zaehler >= 0 ? (zaehler + nenner / 2) / nenner : -((-zaehler + nenner / 2) / nenner);
    }

    public static long Teile(Int128 zaehler, Int128 nenner)
    {
        if (nenner < 0) { zaehler = -zaehler; nenner = -nenner; }
        return (long)(zaehler >= 0 ? (zaehler + nenner / 2) / nenner : -((-zaehler + nenner / 2) / nenner));
    }

    /// <summary>Nächster Punkt auf der Strecke a b. anteil läuft von 0 bei a bis 65536 bei b.</summary>
    public static P AufStrecke(P a, P b, P p, out int anteil)
    {
        P d = b - a;
        long l2 = d.Quadrat;
        if (l2 == 0) { anteil = 0; return a; }
        long t = Math.Clamp((p - a).Mal(d), 0, l2);
        anteil = (int)Teile((Int128)t * 65536, l2);
        return a + new P((int)Teile((Int128)d.X * t, l2), (int)Teile((Int128)d.Y * t, l2));
    }

    public static int AbstandZurStrecke(P a, P b, P p) => AufStrecke(a, b, p, out _).Bis(p);

    /// <summary>Schneiden sich die Strecken a b und c d? Berührungen an den Enden zählen mit. ta und tb laufen von 0 bis 65536.</summary>
    public static bool Schnitt(P a, P b, P c, P d, out P ort, out int ta, out int tc)
    {
        ort = default; ta = tc = 0;
        P r = b - a, s = d - c;
        long nenner = r.Kreuz(s);
        if (nenner == 0) return false;
        long za = (c - a).Kreuz(s), zc = (c - a).Kreuz(r);
        if (nenner < 0) { nenner = -nenner; za = -za; zc = -zc; }
        if (za < 0 || za > nenner || zc < 0 || zc > nenner) return false;
        ta = (int)Teile((Int128)za * 65536, nenner);
        tc = (int)Teile((Int128)zc * 65536, nenner);
        ort = a + new P((int)Teile((Int128)r.X * za, nenner), (int)Teile((Int128)r.Y * za, nenner));
        return true;
    }

    /// <summary>Echte Überschneidung zweier Strecken, gemeinsame Endpunkte zählen nicht.</summary>
    public static bool Kreuzen(P a, P b, P c, P d)
    {
        long d1 = (b - a).Kreuz(c - a), d2 = (b - a).Kreuz(d - a), d3 = (d - c).Kreuz(a - c), d4 = (d - c).Kreuz(b - c);
        return ((d1 > 0 && d2 < 0) || (d1 < 0 && d2 > 0)) && ((d3 > 0 && d4 < 0) || (d3 < 0 && d4 > 0));
    }

    // ------------------------------------------------------------------ Vielecke

    /// <summary>Doppelte Fläche mit Vorzeichen. Positiv heißt gegen den Uhrzeigersinn.</summary>
    public static long Flaeche2(IReadOnlyList<P> v)
    {
        long f = 0;
        for (int i = 0, k = v.Count - 1; i < v.Count; k = i++) f += v[k].Kreuz(v[i]);
        return f;
    }

    public static P[] GegenUhr(IReadOnlyList<P> v)
    {
        var neu = new P[v.Count];
        bool drehen = Flaeche2(v) < 0;
        for (int i = 0; i < v.Count; i++) neu[i] = v[drehen ? v.Count - 1 - i : i];
        return neu;
    }

    public static bool Enthaelt(IReadOnlyList<P> v, P p)
    {
        bool innen = false;
        for (int i = 0, k = v.Count - 1; i < v.Count; k = i++)
        {
            P a = v[i], b = v[k];
            if (a.Y > p.Y == b.Y > p.Y) continue;
            long links = (long)(b.X - a.X) * (p.Y - a.Y) - (long)(p.X - a.X) * (b.Y - a.Y);
            if (b.Y > a.Y ? links > 0 : links < 0) innen = !innen;
        }
        return innen;
    }

    /// <summary>Abstand zum Rand des Vielecks, auch von innen.</summary>
    public static int AbstandZumRand(IReadOnlyList<P> v, P p)
    {
        int bester = int.MaxValue;
        for (int i = 0, k = v.Count - 1; i < v.Count; k = i++) bester = Math.Min(bester, AbstandZurStrecke(v[k], v[i], p));
        return bester;
    }

    public static bool Einfach(IReadOnlyList<P> v)
    {
        int n = v.Count;
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
            {
                if (j == i + 1 || (i == 0 && j == n - 1)) continue;
                P a = v[i], b = v[(i + 1) % n], c = v[j], d = v[(j + 1) % n];
                if (Kreuzen(a, b, c, d)) return false;
                if (AbstandZurStrecke(a, b, c) < 20 || AbstandZurStrecke(a, b, d) < 20 || AbstandZurStrecke(c, d, a) < 20 || AbstandZurStrecke(c, d, b) < 20) return false;
            }
        return true;
    }

    public static bool Konvex(IReadOnlyList<P> v)
    {
        int n = v.Count;
        for (int i = 0; i < n; i++)
            if ((v[(i + 1) % n] - v[i]).Kreuz(v[(i + 2) % n] - v[(i + 1) % n]) < 0) return false;
        return true;
    }

    /// <summary>Zerlegt ein einfaches Vieleck (gegen den Uhrzeigersinn) in Dreiecke.</summary>
    public static List<P[]> Dreiecke(IReadOnlyList<P> v)
    {
        var rest = new List<P>(v);
        var teile = new List<P[]>();
        int wache = 0;
        while (rest.Count > 3 && wache++ < 10_000)
        {
            bool gefunden = false;
            for (int i = 0; i < rest.Count; i++)
            {
                P a = rest[(i + rest.Count - 1) % rest.Count], b = rest[i], c = rest[(i + 1) % rest.Count];
                if ((b - a).Kreuz(c - b) <= 0) continue;
                bool frei = true;
                foreach (P p in rest)
                {
                    if (p == a || p == b || p == c) continue;
                    if ((b - a).Kreuz(p - a) >= 0 && (c - b).Kreuz(p - b) >= 0 && (a - c).Kreuz(p - c) >= 0) { frei = false; break; }
                }
                if (!frei) continue;
                teile.Add([a, b, c]);
                rest.RemoveAt(i);
                gefunden = true;
                break;
            }
            if (!gefunden) rest.RemoveAt(0); // entartet: ein Punkt auf einer Kante. Die Fläche dort ist null.
        }
        if (rest.Count == 3 && (rest[1] - rest[0]).Kreuz(rest[2] - rest[1]) > 0) teile.Add([rest[0], rest[1], rest[2]]);
        return teile;
    }

    /// <summary>Gemeinsame Fläche zweier konvexer Vielecke (beide gegen den Uhrzeigersinn) in mm², dazu ihr Schwerpunkt.</summary>
    public static long Ueberlappung(IReadOnlyList<P> a, IReadOnlyList<P> b, out P mitte)
    {
        var jetzt = new List<P>(a);
        var neu = new List<P>();
        for (int i = 0; i < b.Count && jetzt.Count > 0; i++)
        {
            P e0 = b[i], e1 = b[(i + 1) % b.Count], kante = e1 - e0;
            neu.Clear();
            for (int j = 0; j < jetzt.Count; j++)
            {
                P p = jetzt[j], q = jetzt[(j + 1) % jetzt.Count];
                long sp = kante.Kreuz(p - e0), sq = kante.Kreuz(q - e0);
                if (sp >= 0) neu.Add(p);
                if ((sp > 0 && sq < 0) || (sp < 0 && sq > 0))
                    neu.Add(p + new P((int)Teile((Int128)(q.X - p.X) * sp, sp - sq), (int)Teile((Int128)(q.Y - p.Y) * sp, sp - sq)));
            }
            (jetzt, neu) = (neu, jetzt);
        }
        mitte = default;
        if (jetzt.Count < 3) return 0;
        long f = Flaeche2(jetzt), sx = 0, sy = 0;
        foreach (P p in jetzt) { sx += p.X; sy += p.Y; }
        mitte = new P((int)(sx / jetzt.Count), (int)(sy / jetzt.Count));
        return Math.Max(0, f / 2);
    }

    /// <summary>Gemeinsame Fläche zweier Sätze konvexer Teile.</summary>
    public static long Ueberlappung(IReadOnlyList<P[]> a, IReadOnlyList<P[]> b, out P mitte)
    {
        long summe = 0, groesste = 0;
        mitte = default;
        foreach (var x in a)
            foreach (var y in b)
            {
                if (!Rahmen.Um(x).Trifft(Rahmen.Um(y))) continue;
                long f = Ueberlappung(x, y, out P m);
                summe += f;
                if (f > groesste) { groesste = f; mitte = m; }
            }
        return summe;
    }
}

/// <summary>Ein achsparalleler Rahmen um etwas herum.</summary>
public readonly record struct Rahmen(int X0, int Y0, int X1, int Y1)
{
    public static readonly Rahmen Leer = new(int.MaxValue, int.MaxValue, int.MinValue, int.MinValue);
    public bool IstLeer => X0 > X1;

    public static Rahmen Um(IReadOnlyList<P> v)
    {
        var r = Leer;
        foreach (P p in v) r = r.Mit(p);
        return r;
    }

    public Rahmen Mit(P p) => new(Math.Min(X0, p.X), Math.Min(Y0, p.Y), Math.Max(X1, p.X), Math.Max(Y1, p.Y));
    public Rahmen Mit(Rahmen r) => r.IstLeer ? this : IstLeer ? r : new(Math.Min(X0, r.X0), Math.Min(Y0, r.Y0), Math.Max(X1, r.X1), Math.Max(Y1, r.Y1));
    public Rahmen Weiter(int um) => IstLeer ? this : new(X0 - um, Y0 - um, X1 + um, Y1 + um);
    public bool Trifft(Rahmen r) => !IstLeer && !r.IstLeer && X0 <= r.X1 && r.X0 <= X1 && Y0 <= r.Y1 && r.Y0 <= Y1;
    public bool Enthaelt(P p) => p.X >= X0 && p.X <= X1 && p.Y >= Y0 && p.Y <= Y1;
}
