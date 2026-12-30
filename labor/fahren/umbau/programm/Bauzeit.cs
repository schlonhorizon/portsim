using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Portsim.Umbauversuch.Programm;

/// <summary>Nur die Wege, ohne Verkehr: Wie lange dauert ein Umbau, und ist das Ergebnis so gut wie neu gerechnet?</summary>
internal static class Bauzeit
{
    public static void Miss(string name, int anzahl, int kerne, bool vergleich)
    {
        var l = new Mehrkern(kerne);
        var nr = new Nummern();
        var f = Grundriss.Baue(name, nr, l);
        var n = Netz.Baue(f, l);
        var bau = new Bauzufall(new Zufall(7), nr, f);
        var (zf, zn) = (new List<double>(), new List<double>());
        double schlimmste = 0;
        string was = "";
        for (int i = 0; i < anzahl; i++)
        {
            var u = bau.Naechster(f);
            var uhr = Stopwatch.StartNew();
            var f2 = f.Mit(u.Dazu, u.Weg, l);
            double t1 = uhr.Elapsed.TotalMilliseconds;
            var n2 = Netz.Baue(f2, l, n, u.Dazu, u.Weg);
            double t2 = uhr.Elapsed.TotalMilliseconds;
            if (u.Weg != null) nr.Zurueck(u.Weg);
            zf.Add(t1);
            zn.Add(t2);
            if (t2 > schlimmste) (schlimmste, was) = (t2, $"{i}: {u}, gerechnet {n2.Gerechnet}, unmöglich {n2.Unmoeglich}, übernommen {n2.Uebernommen}");
            if (vergleich && i % 10 == 9)
            {
                var voll = Netz.Baue(f2, l);
                long a = 0, b = 0;
                int fehlt = 0, zuviel = 0;
                foreach (var x in f2.Alle) foreach (var y in f2.Alle)
                    if (x != y && (x.Arten & y.Arten) != 0)
                    {
                        var (r, s) = (n2.Hole(x.Nummer, y.Nummer, 0), voll.Hole(x.Nummer, y.Nummer, 0));
                        if (r == null && s != null) fehlt++;
                        if (r != null && s == null) zuviel++;
                        if (r != null && s != null) { a += r.Kosten; b += s.Kosten; }
                    }
                Console.WriteLine($"  {i} {u}: nachgeführt gegen neu gerechnet: Kosten {100.0 * a / b - 100:+0.00;-0.00} %, fehlt {fehlt}, nur nachgeführt da {zuviel}");
            }
            (f, n) = (f2, n2);
        }
        zf.Sort();
        zn.Sort();
        double P(List<double> z, int p) => z[Math.Min(z.Count - 1, z.Count * p / 100)];
        Console.WriteLine($"{name}: {anzahl} Umbauten, {kerne} Kerne. Fläche und Netz zusammen: Mitte {P(zn, 50):0} ms, 95 % {P(zn, 95):0} ms, längste {zn[^1]:0} ms (nur Fläche: Mitte {P(zf, 50):0}, längste {zf[^1]:0}). Längste {was}");
    }
}
