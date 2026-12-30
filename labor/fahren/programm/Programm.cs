using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Portsim.Fahrversuch.Programm;

internal static class Programm
{
    private static int Main(string[] a)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        switch (a.FirstOrDefault())
        {
            case "sauber": return Sauber();
            case "wege": return Wege(a);
            default: Console.WriteLine("Aufruf: siehe ERGEBNIS.md"); return 2;
        }
    }

    private static int Sauber()
    {
        var funde = Waechter.Suche(typeof(Welt0).Assembly.GetTypes());
        foreach (string f in funde) Console.WriteLine("FEHLER " + f);
        if (funde.Count == 0) Console.WriteLine("Simulation sauber: keine Kommazahlen, kein fremder Zufall, keine Uhrzeit des Rechners");
        return funde.Count == 0 ? 0 : 1;
    }

    private static int Wege(string[] a)
    {
        var f = a.Contains("eng") ? Flaeche.Eng() : Flaeche.Normal();
        var suche = new Wegsuche(f);
        var z = new StringBuilder();
        z.AppendLine($"F {f.Breite} {f.Hoehe}");
        foreach (var h in f.Umrisse.Concat(f.Hindernisse)) z.AppendLine($"H {h.X} {h.Y} {h.Winkel} {h.HalbLang} {h.HalbBreit} {h.Was}");
        foreach (var p in f.Plaetze) z.AppendLine($"P {p.Nummer} {p.Art} {p.X} {p.Y} {p.Winkel}");
        var zufall = new Zufall(1);
        int nein = 0, n = 0;
        var fehlt = new Dictionary<string, int>();
        long laengste = 0;
        var uhr = Stopwatch.StartNew();
        for (int i = 0; i < 250; i++)
        {
            var art = Fahrzeugart.Alle[zufall.Unter(3)];
            var von = f.Plaetze.Where(p => p.Nimmt(art.Nummer) && p.Art != Platzart.Ausfahrt).ToArray();
            var nach = f.Plaetze.Where(p => p.Nimmt(art.Nummer) && p.Art != Platzart.Einfahrt && (p.Art != Platzart.Ausfahrt || art.Nummer == 1)).ToArray();
            var x = von[zufall.Unter(von.Length)];
            var y = nach[zufall.Unter(nach.Length)];
            if (x == y) continue;
            n++;
            long t = Stopwatch.GetTimestamp();
            var w = suche.Suche(art, x.Lage(art), y, 0);
            laengste = Math.Max(laengste, Stopwatch.GetTimestamp() - t);
            if (w == null) { nein++; string s = $"{art.Name} {x.Art}>{y.Art}"; fehlt[s] = fehlt.GetValueOrDefault(s) + 1; if (nein < 12) Console.WriteLine($"kein Weg: {art.Name} {x.Nummer} {x.Art} -> {y.Nummer} {y.Art}"); continue; }
            if (i < 60) z.AppendLine($"W {art.Nummer} " + string.Join(' ', w.Lagen.Select(l => $"{l.X},{l.Y},{l.Richtung},{l.Hinten}")));
        }
        Console.WriteLine($"{n} Wege, {nein} ohne Ergebnis, {uhr.ElapsedMilliseconds / (double)n:0.0} ms je Weg, längste {laengste * 1000.0 / Stopwatch.Frequency:0} ms, {suche.Knoten / n} Knoten je Weg, Plätze {f.Plaetze.Count}");
        foreach (var (s, m) in fehlt.OrderByDescending(p => p.Value)) Console.WriteLine($"  {m} {s}");
        File.WriteAllText(a[^1], z.ToString());
        return 0;
    }
}
