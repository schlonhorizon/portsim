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
        Console.OutputEncoding = Encoding.UTF8;
        Auftrag.Kalt = a.Contains("kalt");
        a = a.Where(t => t != "kalt").ToArray();
        switch (a.FirstOrDefault())
        {
            case "sauber": return Sauber();
            case "wege": return Wege(a);
            case "lage": { var e = Laeufer.Laufe(Lies(a, 1)); Console.WriteLine(Laeufer.Bericht(e)); Console.WriteLine(Laeufer.Lagebild(e.W)); return 0; }
            case "vorrechnen": Vorrat.Rechne(a[1]); return 0;
            case "zeit":
            {
                var uhr = Stopwatch.StartNew(); var w = Lies(a, 1).Baue(); var su = w.Wege.Suche;
                void Zeig() => Console.WriteLine($"{uhr.Elapsed.TotalSeconds:0.0} s Takt {w.Takt} Suchen {su.Suchen} vergeblich {su.Vergeblich} Knoten {su.Knoten} Felder {su.Felder} Wege {w.Wege.Anzahl} Fahrten {w.Zaehler.Fahrten} Umschlag {w.Zaehler.Umschlag} eigene {w.Zaehler.Eigene} aus {w.Zaehler.Ausgewichen} zurück {w.Zaehler.Zurueckgesetzt} Ringe {w.Zaehler.Ringe}");
                Zeig();
                while (uhr.Elapsed.TotalSeconds < 40) { w.Schritt(); if (w.Takt % 1200 == 0) Zeig(); if (w.Takt >= int.Parse(a[4]) * 7200) break; }
                Zeig();
                if (a.Contains("lagebild")) Console.WriteLine(Laeufer.Lagebild(w));
                foreach (var g in w.Fahrzeuge.Where(g => a.Contains("lagebild") && !g.Faehrt && g.Phase is Phase.WillHinaus or Phase.Bereit && g.Ort != g.Heim))
                {
                    string t = "";
                    foreach (var q in g.Heim >= 0 ? [w.Flaeche.Plaetze[g.Heim]] : w.Flaeche.Plaetze.Where(q => q.Art == Platzart.Ausfahrt))
                        for (int v = 0; v < 2; v++)
                        {
                            var h = w.Wege.Hole(g.Art, g.Ort, q.Nummer, v); var rest = w.Besetzt; rest.Loesche(g.Ort);
                            t += h == null ? " kein" : " über(" + string.Join(',', w.Flaeche.Plaetze.Where(r => h.Beruehrt.Hat(r.Nummer)).Select(r => r.Nummer + (rest.Hat(r.Nummer) ? "!" : ""))) + ")";
                        }
                    Console.WriteLine($"  -> {g.Art.Name} {g.Nummer} auf {g.Ort}:{t}");
                }
                return 0;
            }
            case "raus":
            {
                var au = Lies(a, 1); var w = au.Baue(); w.Schritt();
                foreach (var g in w.Fahrzeuge)
                {
                    var rest = w.Besetzt; rest.Loesche(g.Ort);
                    var t = "";
                    foreach (var q in w.Flaeche.Plaetze.Where(q => q.Art == Platzart.Ausfahrt))
                        for (int v = 0; v < 2; v++)
                        {
                            var h = w.Wege.Hole(g.Art, g.Ort, q.Nummer, v);
                            t += h == null ? " kein" : h.Beruehrt.Trifft(rest) ? " über(" + string.Join(',', w.Flaeche.Plaetze.Where(r => rest.Hat(r.Nummer) && h.Beruehrt.Hat(r.Nummer)).Select(r => r.Nummer)) + ")" : " frei";
                        }
                    Console.WriteLine($"{g.Art.Name} auf {g.Ort} {w.Flaeche.Plaetze[g.Ort].Art}:{t}");
                }
                return 0;
            }
            case "film": Film.Drehe(Lies([a[0], a[1], a[2], a[3], "0", .. a.Skip(7)], 1), int.Parse(a[4]), int.Parse(a[5]), a[6]); return 0;
            case "messen": Messen.Rechenzeit(a.Length > 1 ? int.Parse(a[1]) : 5, a.Length > 2 ? int.Parse(a[2]) : 100, a.Length > 3 ? int.Parse(a[3]) : 2); return 0;
            case "gegenprobe": return Messen.Gegenprobe();
            case "lauf": Console.WriteLine(Laeufer.Bericht(Laeufer.Laufe(Lies(a, 1)))); return 0;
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

    /// <summary>Fläche, Verfahren, Fahrzeuge, Stunden, Startwert</summary>
    private static Auftrag Lies(string[] a, int ab) => new(a[ab], a[ab + 1].StartsWith('z'), int.Parse(a[ab + 2]), a.Length > ab + 4 ? long.Parse(a[ab + 4]) : 1, int.Parse(a[ab + 3]));

    private static int Wege(string[] a)
    {
        var f = a.Contains("eng") ? Flaeche.Eng() : Flaeche.Normal();
        var suche = new Wegsuche(f);
        var bauer = new Wegbauer(f);
        var z = new StringBuilder();
        z.AppendLine($"F {f.Breite} {f.Hoehe}");
        foreach (var h in f.Umrisse.Concat(f.Hindernisse)) z.AppendLine($"H {h.X} {h.Y} {h.Winkel} {h.HalbLang} {h.HalbBreit} {h.Was}");
        foreach (var p in f.Plaetze) z.AppendLine($"P {p.Nummer} {p.Art} {p.X} {p.Y} {p.Winkel}");
        var zufall = new Zufall(1);
        int nein = 0, n = 0, weich = 0;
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
            long kn = suche.Knoten; var w = suche.Suche(art, x.Lage(art), x.Nummer, y, 0, true); string info = $"Rest {suche.LetzterRest / 1000} Knoten {suche.Knoten - kn}";
            if (w == null) { weich++; w = a.Contains("hart") ? null : suche.Suche(art, x.Lage(art), x.Nummer, y, 0, false); }
            laengste = Math.Max(laengste, Stopwatch.GetTimestamp() - t);
            if (w == null) { nein++; string s = $"{art.Name} {x.Art}>{y.Art}"; fehlt[s] = fehlt.GetValueOrDefault(s) + 1; if (a.Contains("liste")) Console.WriteLine($"kein Weg: {art.Name} {x.Nummer} {x.Art} -> {y.Nummer} {y.Art} {info}"); continue; }
            if (z.Length < 600_000 && i < 90) z.AppendLine($"W {art.Nummer} " + string.Join(' ', bauer.Baue(art, x.Lage(art), y.Lage(art), w).Lagen.Select(l => $"{l.X},{l.Y},{l.Richtung},{l.Hinten}")));
        }
        Console.WriteLine($"{n} Wege, {nein} ohne Ergebnis, {weich} nur über andere Plätze, {uhr.ElapsedMilliseconds / (double)n:0.0} ms je Weg, längste {laengste * 1000.0 / Stopwatch.Frequency:0} ms, {suche.Knoten / n} Knoten je Weg, Plätze {f.Plaetze.Count}");
        foreach (var (s, m) in fehlt.OrderBy(p => p.Key)) Console.WriteLine($"  {m} {s}");
        File.WriteAllText(a[^1], z.ToString());
        return 0;
    }
}
