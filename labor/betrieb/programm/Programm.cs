using System;
using System.Diagnostics;
using System.Linq;

namespace Portsim.Betrieb.Programm;

internal static class Programm
{
    private static int Main(string[] a)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        switch (a.Length > 0 ? a[0] : "")
        {
            case "sauber":
                var funde = Waechter.Suche(typeof(Hafen).Assembly.GetTypes());
                foreach (string f in funde) Console.Error.WriteLine("Nicht erlaubt in der Simulation: " + f);
                return funde.Count == 0 ? 0 : 1;
            case "probe": return Probe(int.Parse(a[1]));
            default: Console.WriteLine("probe"); return 1;
        }
    }

    public static void Zeige(Hafen h)
    {
        foreach (var f in h.Fahrzeuge) Console.WriteLine($"  {f.Name,-18} {f.Phase,-9} {(f.Faehrt ? "fährt" : "steht")} Platz {f.Ort,3} {h.PlatzVon(f).Art,-12} {f.Lage.X / 1000,4}/{f.Lage.Y / 1000,-4} seit {(h.Takt - f.WartetSeit) / 120,4} min  {h.Auftrag(f)} | {h.Text(h.Warum(f))}");
    }

    private static readonly System.Collections.Generic.Dictionary<(Platzart, Platzart, int, int, int), int> Fehlt = [];
    private static int Probe(int welche)
    {
        var p = new Plan("Probe", 460, 280, 380);
        p.Tor("Tor", 380);
        if (welche == 1)
        {
            p.Setze(Teilart.Containerkran, "Kran 1", 120, 0, 0, 14, 14, 54000);
            p.Setze(Teilart.StaplerLager, "Lager 1", 130, 120, 0, 120, 88);
            p.Park("Zugmaschinen", Fahrzeugart.Zug, 8, 300, 60);
            p.Park("Reach Stacker", Fahrzeugart.Stapler, 4, 300, 130);
        }
        if (welche == 2)
        {
            p.Setze(Teilart.Containerkran, "Kran 1", 120, 0, 0, 14, 14, 54000);
            p.Setze(Teilart.PortalLager, "Lager 1", 130, 120, 0, 120, 88);
            p.Park("Portalhubwagen", Fahrzeugart.Portal, 6, 300, 60);
        }
        if (welche == 3)
        {
            p.Setze(Teilart.Greiferkran, "Kran 1", 120, 0, 0, 14, 14, 54000);
            p.Setze(Teilart.Halde, "Halde 1", 125, 60, 0, 90, 45);
            p.Setze(Teilart.Halde, "Halde 2", 140, 160, 0, 120, 60);
            p.Park("Radlader", Fahrzeugart.Radlader, 3, 300, 60);
            p.Park("Muldenkipper", Fahrzeugart.Mulde, 6, 300, 110);
        }
        var t0 = Stopwatch.GetTimestamp();
        var s = new Spiel(p.Fertig(), Dateien.Inhalt(), new Mehrkern(Mehrkern.Ueblich), new Sofort());
        var h = s.Hafen;
        Console.WriteLine($"Netz in {Stopwatch.GetElapsedTime(t0).TotalMilliseconds:0} ms, {h.Netz.Unmoeglich} unmöglich, Plätze {h.Flaeche.Alle.Count}");
        foreach (var x in h.Hinweise()) Console.WriteLine("  " + (h.Anlage(x.Anlage)?.Name ?? "") + ": " + h.Text(x));
        foreach (var b in h.Bedarfe()) { Console.WriteLine($"  {Fahrzeugart.Alle[b.Art].Name}: {b.Da} von {b.Soll}, frei {b.Plaetze}"); if (b.Soll > 0) Console.WriteLine(s.Tue(Befehlsart.Kaufen, b.Art, b.Soll)); }
        if (welche == 3) { Console.WriteLine(s.Tue(Befehlsart.Kaufen, Fahrzeugart.Mulde, 3)); Console.WriteLine(s.Tue(Befehlsart.SchiffRufen, 2, 8_000_000)); s.Tue(Befehlsart.SchiffRufen, 3, 3_000_000); }
        else Console.WriteLine(s.Tue(Befehlsart.SchiffRufen, 0, 100));
        foreach (var x in h.Flaeche.Alle) foreach (var y in h.Flaeche.Alle)
            if (Netz.Gebraucht(x, y) && h.Netz.Hole(x.Nummer, y.Nummer, 0) == null && Fehlt.TryAdd((x.Art, y.Art, x.Klasse, h.AnlageAm(x.Nummer)!.Nr, h.AnlageAm(y.Nummer)!.Nr), 0)) Console.WriteLine($"KEIN WEG {h.AnlageAm(x.Nummer)!.Name} {x.Art} {x.Nummer} -> {h.AnlageAm(y.Nummer)!.Name} {y.Art} {y.Nummer} Klasse {x.Klasse}");
        foreach (var q in h.Netz.Liste()) if (q.S == null) Console.WriteLine("  fehlt: " + q.Sorte + " " + q.Was);
        var pr = new Pruefer(h);
        t0 = Stopwatch.GetTimestamp();
        var k = (Kran)h.Anlagen.First(a => a is Kran);
        for (int i = 0; i < 24 * 7200; i++)
        {
            h.Schritt();
            pr.Takt();
            if (i % 3600 != 0) continue;
            Console.WriteLine($"{h.Takt / 7200.0:0.0} h {string.Join(" ", h.Anlagen.Select(a => a is Lager l ? $"{l.Name} {l.Bestand}/{l.Kapazitaet}" : a is Halde x ? $"{x.Name} {x.Kg / 1000}/{x.Kapazitaet / 1000} t {x.Ware}" : ""))} Kran {k.Bewegungen} {h.Text(k.Grund)} ({h.Text(k.Wahl.Satz)}) wartet Fahrzeuge {k.Gewartet[1] * 100 / Math.Max(1, k.Arbeit)} % Platz {k.Gewartet[2] * 100 / Math.Max(1, k.Arbeit)} %, draußen {h.Draussen.Count}, Fahrzeuge {h.Fahrzeuge.Count}");
        }
        Console.WriteLine($"{Stopwatch.GetElapsedTime(t0).TotalMilliseconds:0} ms, Fehler {pr.Fehler}, längster Halt {pr.LaengsterHalt} {pr.LaengsterGrund}, abgefahren {string.Join(" ", h.Abgefahren)}, leer {h.Zaehler.Leer}, geschleppt {h.Zaehler.Geschleppt}, {h.Summe().Alles:x16}");
        foreach (string m in pr.Meldungen) Console.WriteLine("  " + m);
        Zeige(h);
        return 0;
    }
}
