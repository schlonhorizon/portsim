using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Portsim.Umbauversuch.Programm;

/// <summary>Nur die Wege, ohne Verkehr: Wie lange dauert ein Umbau, und ist das Ergebnis so gut wie neu gerechnet?</summary>
internal static class Bauzeit
{
    public static void Miss(string name, int anzahl, int kerne, bool vergleich, bool einzeln = false, bool liste = false)
    {
        var l = new Mehrkern(kerne);
        var nr = new Nummern();
        var f = Grundriss.Baue(name, nr, l);
        if (einzeln) f = f.AlsEinzeln(l);
        var ganz = Stopwatch.StartNew();
        var n = Netz.Baue(f, l);
        double t0 = ganz.Elapsed.TotalMilliseconds;
        if (!einzeln) n = n.Bessere(l);
        Console.WriteLine($"{name}{(einzeln ? " Verfahren 2" : "")}: alles neu {t0:0} ms, nachgebessert nach {ganz.Elapsed.TotalMilliseconds:0} ms, {n.Strecken} Strecken, nachgesehen {n.Verdaechtig}, eigener Weg {n.Eigene}");
        var bau = new Bauzufall(new Zufall(7), nr, f);
        var (zf, zn, zb) = (new List<double>(), new List<double>(), new List<double> { 0 });
        double schlimmste = 0;
        string was = "";
        for (int i = 0; i < anzahl; i++)
        {
            var u = bau.Naechster(f);
            if (u == default) continue;
            if (einzeln && u.Dazu != null) u = u with { Dazu = u.Dazu.Einzeln() };
            var uhr = Stopwatch.StartNew();
            var f2 = f.Mit(u.Dazu, u.Weg, l);
            double t1 = uhr.Elapsed.TotalMilliseconds;
            var n2 = Netz.Baue(f2, l, n, u.Dazu, u.Weg);
            double t2 = uhr.Elapsed.TotalMilliseconds;
            if (!einzeln) { n2 = n2.Bessere(l); zb.Add(uhr.Elapsed.TotalMilliseconds - t2); }
            if (u.Weg != null) nr.Zurueck(u.Weg);
            zf.Add(t1);
            if (liste) Console.WriteLine($"  {i} {u}: {t2:0} ms, davon Fläche {t1:0}, gerechnet {n2.Gerechnet}, übernommen {n2.Uebernommen}, geprüft {n2.Geprueft}");
            zn.Add(t2);
            if (t2 > schlimmste) (schlimmste, was) = (t2, $"{i}: {u}, gerechnet {n2.Gerechnet}, unmöglich {n2.Unmoeglich}, übernommen {n2.Uebernommen}, nachgesehen {n2.Verdaechtig}, gebessert {n2.Gebessert}");
            if (vergleich && i % 10 == 9)
            {
                var voll = Netz.Baue(f2, l).Bessere(l);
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
        zb.Sort();
        double P(List<double> z, int p) => z[Math.Min(z.Count - 1, z.Count * p / 100)];
        Console.WriteLine($"{name}: {anzahl} Umbauten, {kerne} Kerne. Fläche und Netz zusammen: Mitte {P(zn, 50):0} ms, 95 % {P(zn, 95):0} ms, längste {zn[^1]:0} ms (nur Fläche: Mitte {P(zf, 50):0}, längste {zf[^1]:0}) Nachbessern: Mitte {P(zb, 50):0}, längstes {zb[^1]:0} ms. Längste {was}");
    }
}
