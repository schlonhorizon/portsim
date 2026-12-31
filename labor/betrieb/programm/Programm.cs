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
            case "bedarf": return Messung.Bedarf();
            case "gegenprobe": return Gegenprobe.Alle();
            case "gleich": return Gleichheit.Pruefe("pruefsummen.txt", a.Contains("--neu"), a.Skip(1).Where(x => !x.StartsWith("--")).ToArray());
            case "lade": return Lade(a[1]);
            case "probe": return Probe(int.Parse(a[1]));
            case "zufall": return Zufaellig(int.Parse(a[1]), int.Parse(a[2]), a.Length > 3 ? int.Parse(a[3]) : 8, a.Contains("--merken"));
            case "szenarien": return Szenen(a.Skip(1).Where(x => !x.StartsWith("--")).ToArray(), a.Contains("--genau"));
            case "ansicht": return Ansicht(a.Length > 1 ? a[1] : "ansicht.html");
            default: Console.WriteLine("szenarien [Name …] | bedarf | gegenprobe | gleich [Name …] | zufall VON ANZAHL KERNE [--merken] | ansicht DATEI | lade ORDNER | probe 1–3 | sauber\n„gleich“ vergleicht mit pruefsummen.txt, mit --neu schreibt es sie"); return 1;
        }
    }

    /// <summary>Spielt Szenarien ab, vier zugleich.</summary>
    private static int Szenen(string[] namen, bool genau)
    {
        var alle = Szenarien.Alle.Where(x => namen.Length == 0 || namen.Contains(x.Kurz)).ToArray();
        var zeilen = new string[alle.Length];
        bool gut = true;
        System.Threading.Tasks.Parallel.For(0, alle.Length, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 4 }, i =>
        {
            var (kurz, titel, tu) = alle[i];
            var a = new Ablauf { Titel = titel };
            long t = Stopwatch.GetTimestamp();
            try { tu(a); } catch (Exception e) { a.Erwarte(false, "Absturz: " + e); }
            string summe = a.Spiel == null ? "" : a.H.Summe().Alles.ToString("x16");
            if (a.Spiel == null) { zeilen[i] = $"FEHLER {titel}: {a.Proben[^1].Was}"; gut = false; return; }
            zeilen[i] = $"{(a.Gut ? "gut   " : "FEHLER")} {titel} ({a.H.Takt / 7200.0:0.0} h Betrieb in {Stopwatch.GetElapsedTime(t).TotalSeconds:0} s)\n" + string.Join("\n", a.Proben.Select(p => (p.Ja ? "   ok   " : "   NEIN ") + p.Was)) + $"\n   Prüfsumme {kurz} {summe}, längster Halt {a.Pruefer.LaengsterHalt / 120} min: {a.Pruefer.LaengsterGrund}";
            if (genau) zeilen[i] += "\n" + string.Join("\n", a.Pruefer.Meldungen);
            gut &= a.Gut;
        });
        foreach (string z in zeilen) Console.WriteLine(z);
        return gut ? 0 : 1;
    }

    /// <summary>Lädt, was „Fehler merken“ abgelegt hat, und spielt es eine Stunde weiter.</summary>
    private static int Lade(string ordner)
    {
        var (s, gleich, stand) = Dateien.Lade(System.IO.Path.Combine(ordner, "stand.json"));
        Console.WriteLine($"„{stand.Satz}“, {s.Hafen.Takt / 7200.0:0.0} h. {(gleich ? "Genau derselbe Stand." : "FEHLER: Es kommt etwas anderes heraus als beim Merken.")}");
        Zeige(s.Hafen);
        var p = new Pruefer(s.Hafen);
        for (int i = 0; i < Hafen.TakteJeStunde; i++) { s.Hafen.Schritt(); p.Takt(); }
        Console.WriteLine($"Eine Stunde später, {p.Fehler} Fehler:");
        foreach (string m in p.Meldungen) Console.WriteLine("  " + m);
        Zeige(s.Hafen);
        return gleich && p.Fehler == 0 ? 0 : 1;
    }

    /// <summary>Nimmt alle Szenarien auf und schreibt eine einzelne HTML-Datei.</summary>
    private static int Ansicht(string datei)
    {
        var filme = new string[Szenarien.Alle.Length];
        bool gut = true;
        System.Threading.Tasks.Parallel.For(0, filme.Length, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 4 }, i =>
        {
            var (_, titel, tu) = Szenarien.Alle[i];
            var a = new Ablauf { Titel = titel, Film = new Film() };
            tu(a);
            gut &= a.Gut;
            filme[i] = a.Film.Daten(titel, a.Proben);
        });
        string vorlage = System.IO.File.ReadAllText(System.IO.Path.Combine(AppContext.BaseDirectory, "vorlage.html"));
        System.IO.File.WriteAllText(datei, vorlage.Replace("/*DATEN*/null", "{\"arten\":" + Film.Arten() + ",\"szenen\":[" + string.Join(",\n", filme) + "]}"));
        Console.WriteLine($"{datei}: {new System.IO.FileInfo(datei).Length / 1024} KB, je Szene {string.Join(", ", filme.Select(f => f.Length / 1024))} KB");
        return gut ? 0 : 1;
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

    /// <summary>Häfen von „von“ an, „anzahl“ Stück, auf so vielen Kernen.</summary>
    private static int Zufaellig(int von, int anzahl, int kerne, bool merken)
    {
        var inhalt = Dateien.Inhalt();
        var t0 = Stopwatch.GetTimestamp();
        var sperre = new object();
        long fehler = 0, probleme = 0, nichtgleich = 0, halt = 0, takte = 0, umbauten = 0, befehle = 0, fahrten = 0, geschleppt = 0, stueck = 0, tonnen = 0, fertig = 0, nachgespielt = 0;
        System.Threading.Tasks.Parallel.For(von, von + anzahl, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = kerne }, nr =>
        {
            var z = new Zufallshafen(nr, inhalt);
            string absturz = "";
            var uhr = new Uhr();
            long t1 = Stopwatch.GetTimestamp(), t2 = t1;
            try { z.Baue(new Einzeln(), uhr); t2 = Stopwatch.GetTimestamp(); z.Laufe(); } catch (Exception e) { absturz = e.ToString(); }
            // Jeden zehnten noch einmal aus dem Protokoll nachspielen, diesmal rechnet der Umbau nebenher auf mehreren Kernen
            bool gleich = true, noch = nr % 10 == 0 && absturz == "";
            if (noch) gleich = Spiel.Lade(z.Spiel.Start, inhalt, z.Spiel.Protokoll, z.Spiel.Hafen.Takt, new Mehrkern(2), new Nebenher()).Hafen.Summe() == z.Spiel.Hafen.Summe();
            lock (sperre)
            {
                fertig++;
                if (noch) nachgespielt++;
                if (absturz != "") { probleme++; Console.WriteLine($"{nr}: ABSTURZ {absturz}"); return; }
                var (h, p) = (z.Spiel.Hafen, z.Pruefer);
                fehler += p.Fehler;
                Console.WriteLine($"{nr}: Anfang {Stopwatch.GetElapsedTime(t1, t2).TotalSeconds:0.0} s in {z.Versuche} Versuchen, Betrieb {Stopwatch.GetElapsedTime(t2).TotalSeconds:0.0} s, davon Netz {uhr.Netz:0.0} s, Nachbessern {uhr.Besser:0.0} s, {h.Takt / 7200} h, {h.Zaehler.Umbauten} Umbauten, zugebaut {z.Zugebaut}");
                if (!gleich) { nichtgleich++; Console.WriteLine($"{nr}: nachgespielt kommt etwas anderes heraus"); }
                if (z.Problem != "") { probleme++; Console.WriteLine($"{nr}: {z.Problem}"); if (anzahl == 1) Zeige(h); }
                // Was auffällt, liegt danach bereit, um es mit „lade“ wieder anzusehen
                if (merken || h.Zaehler.Geschleppt > 0 || p.Fehler > 0 || z.Problem != "" || !gleich) { string ordner = System.IO.Path.Combine("ausgabe", "hafen-" + nr); Merker.Merke(z.Spiel, ordner, $"Zufallshafen {nr}"); Console.WriteLine($"{nr}: gemerkt in {ordner}"); }
                foreach (string m in p.Meldungen.Take(3)) Console.WriteLine($"{nr}: {m}");
                if (h.Zaehler.Geschleppt > 0) Console.WriteLine($"{nr}: {h.Zaehler.Geschleppt}-mal geschleppt, davon {h.Zaehler.Verkeilt}-mal VERKEILT ohne Umbau");
                if (p.LaengsterHalt > halt) { halt = p.LaengsterHalt; Console.WriteLine($"{nr}: längster Halt {halt / 120} min: {p.LaengsterGrund}"); }
                (takte, umbauten, befehle, fahrten, geschleppt) = (takte + h.Takt, umbauten + h.Zaehler.Umbauten, befehle + z.Befehle, fahrten + h.Zaehler.Fahrten, geschleppt + h.Zaehler.Geschleppt);
                for (int w = 0; w < h.Abgefahren.Length; w++) if (h.Stueck(w)) stueck += h.Abgefahren[w]; else tonnen += h.Abgefahren[w] / 1000;
            }
        });
        Console.WriteLine($"{fertig} Häfen in {Stopwatch.GetElapsedTime(t0).TotalSeconds:0} s: {fehler} Fehler, {probleme} laufen nicht leer oder stürzen ab, {nachgespielt} nachgespielt, davon {nichtgleich} anders. {takte / 7200} Stunden, {fahrten} Fahrten, {umbauten} Umbauten, {befehle} Befehle, {stueck} Container, {tonnen} t, {geschleppt} geschleppt, längster Halt {halt / 120} min");
        return fehler + probleme + nichtgleich == 0 ? 0 : 1;
    }
}

internal sealed class Uhr : IHintergrund
{
    public double Netz, Besser;
    public void Starte(Action arbeit, bool nachbessern = false) { long t = Stopwatch.GetTimestamp(); arbeit(); double d = Stopwatch.GetElapsedTime(t).TotalSeconds; if (nachbessern) Besser += d; else Netz += d; }
    public void Warte() { }
}
