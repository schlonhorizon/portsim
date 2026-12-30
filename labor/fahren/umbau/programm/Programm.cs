using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Portsim.Fahrversuch.Programm;

namespace Portsim.Umbauversuch.Programm;

internal static class Programm
{
    private static int Main(string[] a)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.OutputEncoding = Encoding.UTF8;
        switch (a.FirstOrDefault())
        {
            case "sauber": return Sauber();
            case "netz": Netzprobe(a.Skip(1).ToArray()); return 0;
            // Fläche, Umbauten, Startwert, Kerne
            case "umbau": return Laufen.Laufe(new Auftrag(a[1], Auftrag.Ueblich(a[1]), a.Length > 3 ? long.Parse(a[3]) : 1) { Kerne = a.Length > 4 && int.TryParse(a[4], out int k) ? k : Mehrkern.Ueblich, Nachlauf = 200 }, int.Parse(a[2]), 0, a.Contains("lagebild"));
            // Fläche, Fahrzeuge, Stunden, Startwert
            case "lauf": return Laufen.Laufe(new Auftrag(a[1], int.Parse(a[2]), a.Length > 4 ? long.Parse(a[4]) : 1), 0, double.Parse(a[3]), a.Contains("lagebild"));
            // Fahrzeuge je Fläche, Spielstunden
            case "rechenzeit": Messen.Rechenzeit(int.Parse(a[1]), int.Parse(a[2])); return 0;
            case "speicher": Messen.Speicher(); return 0;
            // Fläche, Sekunden
            case "echtzeit": Messen.Echtzeit(a[1], int.Parse(a[2])); return 0;
            case "gegenprobe": return Messen.Gegenprobe();
            // Fläche, ab Minute, Minuten, Datei, Startwert
            case "film": Film.Drehe(new Auftrag(a[1], Auftrag.Ueblich(a[1]), a.Length > 5 ? long.Parse(a[5]) : 1) { Nachlauf = 200 }, int.Parse(a[2]), int.Parse(a[3]), a[4]); return 0;
            // Fläche, Datei mit den Wegen aus Auftrag B
            case "laenge": Vergleich.Miss(a[1], a.Length > 2 ? a[2] : null); return 0;
            case "bauzeit": Bauzeit.Miss(a[1], int.Parse(a[2]), a.Length > 3 ? int.Parse(a[3]) : Mehrkern.Ueblich, a.Contains("vergleich"), a.Contains("einzeln"), a.Contains("liste")); return 0;
            default: Console.WriteLine("Aufruf: siehe ERGEBNIS.md"); return 2;
        }
    }

    private static int Sauber()
    {
        var funde = Waechter.Suche(typeof(Flaeche).Assembly.GetTypes());
        foreach (string f in funde) Console.WriteLine("FEHLER " + f);
        if (funde.Count == 0) Console.WriteLine("Simulation sauber: keine Kommazahlen, kein fremder Zufall, keine Uhrzeit des Rechners");
        return funde.Count == 0 ? 0 : 1;
    }

    private static void Netzprobe(string[] a)
    {
        var l = new Mehrkern(Mehrkern.Ueblich);
        foreach (string name in a.Length > 0 && a[0] != "alle" ? [a[0]] : Grundriss.Namen)
        {
            for (int runde = 0; runde < 2; runde++)
            {
                var uhr = Stopwatch.StartNew();
                long cpu = Environment.CpuUsage.TotalTime.Ticks;
                var f = Grundriss.Baue(name, new Nummern(), l);
                double t1 = uhr.Elapsed.TotalMilliseconds;
                foreach (var b in l.Alle_) (b.Suchen, b.Knoten, b.Felder, b.Vergeblich, b.Stellungen) = (0, 0, 0, 0, 0);
                var n = Netz.Baue(f, l);
                double t2 = uhr.Elapsed.TotalMilliseconds;
                cpu = Environment.CpuUsage.TotalTime.Ticks - cpu;
                Console.WriteLine($"{name}: Fläche {t1:0} ms, Netz {t2 - t1:0} ms, alle Kerne zusammen {cpu / 10_000} ms. Plätze {f.Alle.Count}, Strecken {n.Strecken}, unmöglich {n.Unmoeglich}, Suchen {l.Alle_.Sum(b => b.Suchen)}, vergeblich {l.Alle_.Sum(b => b.Vergeblich)}, Knoten je Suche {l.Alle_.Sum(b => b.Knoten) / Math.Max(1, l.Alle_.Sum(b => b.Suchen))}, Schätzungen {l.Alle_.Sum(b => b.Felder)}, Stellungen je Schätzung {l.Alle_.Sum(b => b.Stellungen) / Math.Max(1, l.Alle_.Sum(b => b.Felder))}");
                if (runde == 0) continue;
                Fehlende(f, n, a.Contains("liste"));
                foreach (var g in n.Liste().GroupBy(t => t.Sorte)) Console.WriteLine($"    {g.Key}: {g.Count()}, fehlt {g.Count(t => t.S == null)}, über Plätze {g.Count(t => t.S?.UeberPlaetze == true)}" + (a.Contains("beruehrt") ? " | " + string.Join(" | ", g.Where(t => t.S?.UeberPlaetze == true).Take(12).Select(t => $"{t.Was} über " + string.Join(",", f.Alle.Where(p => t.S!.Beruehrt.Hat(p.Nummer)).Select(p => $"{p.Art}{f.Werk(p.Werk)!.Plaetze.IndexOf(p)}")))) : a.Contains("tore") ? " | " + string.Join(" | ", g.Where(t => t.S == null).Take(6).Select(t => t.Was)) : ""));
            }
        }
    }

    /// <summary>Welche Paare von Plätzen haben keinen Weg?</summary>
    private static void Fehlende(Flaeche f, Netz n, bool liste)
    {
        var fehlt = new SortedDictionary<string, int>();
        int alle = 0, ueber = 0;
        foreach (var x in f.Alle)
            foreach (var y in f.Alle)
            {
                if (x == y || (x.Arten & y.Arten) == 0 || x.Art == Platzart.Ausfahrt || y.Art == Platzart.Einfahrt || x.Art == y.Art && x.Art is Platzart.Stellplatz or Platzart.Staplerheim or Platzart.Kranschlange or Platzart.Kran) continue;
                if (x.Art == Platzart.Kran && y.Art == Platzart.Kranschlange) continue;
                alle++;
                var r = n.Hole(x.Nummer, y.Nummer, 0);
                if (r == null) { string s = $"{x.Art}>{y.Art}"; fehlt[s] = fehlt.GetValueOrDefault(s) + 1; if (liste) Console.WriteLine($"  kein Weg {x.Art} {x.X / 1000}/{x.Y / 1000} > {y.Art} {y.X / 1000}/{y.Y / 1000}"); }
                else if (r.Strecken.Any(q => q.UeberPlaetze)) ueber++;
            }
        Console.WriteLine($"  {alle} Paare, {fehlt.Values.Sum()} ohne Weg, {ueber} über Plätze. " + string.Join(", ", fehlt.Select(p => $"{p.Key} {p.Value}")));
    }
}
