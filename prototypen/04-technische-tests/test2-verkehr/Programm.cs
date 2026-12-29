using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Portsim.Test2;

static class Programm
{
    static readonly (int anzahl, int groesse)[] Stufen = { (500, 1), (2000, 2), (5000, 3), (20000, 4) };
    static string Z(double x, string f = "0.000") => x.ToString(f, CultureInfo.InvariantCulture);
    static Verkehr Neu(char art, Netz n, int anzahl, ulong start = 1) => art == 'A' ? new RechnungA(n, anzahl, start) : new RechnungB(n, anzahl, start);

    static int Main(string[] a)
    {
        Console.OutputEncoding = Encoding.UTF8;
        string Wert(string name, string sonst) => a.FirstOrDefault(x => x.StartsWith("--" + name + "="))?.Split('=', 2)[1] ?? sonst;
        switch (a.Length > 0 ? a[0] : "")
        {
            case "netz": foreach (var g in new[] { 1, 2, 3, 4 }) { var n = Netz.Hafen(g); Console.WriteLine($"Größe {g}: {n.Knoten} Kreuzungen, {n.NPhasen.Count(p => p > 0)} mit Ampel, {n.Kanten} Straßenstücke, {n.Spuren} Spuren, {n.SpurKm()} km Spur, {n.Ziele} Ladeplätze zu je 4 Spuren"); } return 0;
            case "pruefen": return Pruefen(int.Parse(Wert("minuten", "60")), Wert("art", "AB"), Wert("anzahl", ""));
            case "lage": return Wo(int.Parse(Wert("minuten", "60")), Wert("art", "AB"), int.Parse(Wert("anzahl", "2000")));
            case "gegenprobe": return Gegenprobe();
            case "ringe": return Ringe(int.Parse(Wert("tage", "30")), Wert("art", "AB"), Wert("anzahl", "40,60,90").Split(',').Select(int.Parse).ToArray());
            case "dauer": return Dauer(int.Parse(Wert("tage", "30")), Wert("art", "AB"));
            case "messen": return Messen(int.Parse(Wert("laeufe", "3")), Wert("ausgabe", ""));
            default: Console.WriteLine("Aufruf: netz | pruefen | gegenprobe | ringe | dauer | messen"); return 1;
        }
    }

    static int Pruefen(int minuten, string arten, string nur)
    {
        long fehler = 0;
        foreach (var (anzahl, groesse) in Stufen) foreach (char art in arten)
        {
            if (nur != "" && nur != anzahl.ToString()) continue;
            var w = Neu(art, Netz.Hafen(groesse), anzahl); var p = new Pruefer(w); p.Probe(0);
            for (long t = 500; t <= minuten * 60_000L; t += 500) { w.Rechne(t); p.Probe(500); }
            fehler += p.Fehler;
            double st = minuten / 60.0;
            Console.WriteLine($"{art} {anzahl,6}: {w.Fahrten / st:0} Fahrten/h, Brücke {w.Bruecke / st:0}/h, Ringe {w.Ringe.Count} (offen {w.OffeneRinge}), umgeplant {w.Umplanungen}, Tempo {Lage(w)}\n      {p}");
        }
        Console.WriteLine(fehler == 0 ? "ALLES IN ORDNUNG" : $"{fehler} FEHLER");
        return fehler == 0 ? 0 : 1;
    }
    static string Lage(Verkehr w)
    {
        long t = w.Jetzt; var x = new int[w.Anzahl]; var s = new int[w.Anzahl];
        for (int f = 0; f < w.Anzahl; f++) { x[f] = w.Position(f); s[f] = w.Spur[f]; }
        w.Rechne(t + 1000); int steht = 0; long weg = 0;
        for (int f = 0; f < w.Anzahl; f++) { long d = w.Position(f) - x[f]; if (w.Spur[f] != s[f]) d += w.N.SLaenge[s[f]] + Netz.Kreuzungsweg; if (d < 100) steht++; weg += d; }
        return $"Ø {weg * 3.6 / w.Anzahl / 1000:0.0} km/h, {100.0 * steht / w.Anzahl:0} % stehen";
    }

    /// Wo stehen die Fahrzeuge?
    static int Wo(int minuten, string arten, int anzahl)
    {
        foreach (char art in arten)
        {
            var w = Neu(art, Netz.Hafen(Stufen.First(s => s.anzahl >= anzahl).groesse), anzahl);
            for (int m = 1; m <= minuten; m++) { w.Rechne(m * 60_000L); if (m % 15 == 0) Console.Write($"{w.Fahrten} "); }
            Console.WriteLine($"\n{art} {anzahl}: {Lage(w)}, Ringe {w.Ringe.Count}, Brücke {w.Bruecke}, offen {w.OffeneRinge}");
            var je = new System.Collections.Generic.SortedDictionary<string, (int f, long m, int spuren)>();
            for (int s = 0; s < w.N.Spuren; s++)
            {
                int k = w.N.SKante[s]; string name = w.N.KName[k];
                string g = w.N.KArt[k] switch { Art.Bruecke => name, Art.Tor => name.Contains("Ein") ? "Tor Einfahrt" : "Tor Ausfahrt", Art.Lade => "Ladespuren", _ => name.StartsWith("Haupt") ? name : name.StartsWith("Zub") ? name : "Gassen " + name.Split(" Gasse")[0] };
                int c = 0; for (int f = w.Kopf[s]; f >= 0; f = w.Hinter[f]) c++;
                je.TryGetValue(g, out var x); je[g] = (x.f + c, x.m + w.N.SLaenge[s], x.spuren + 1);
            }
            foreach (var (g, x) in je) if (x.f > 0) Console.WriteLine($"   {g,-34} {x.f,5} Fahrzeuge, {x.f * 19_000L * 100 / x.m,3} % voll");
        }
        return 0;
    }

    /// Schlägt der Prüfer an, wenn man die Regeln absichtlich abschaltet?
    static int Gegenprobe()
    {
        bool gut = true;
        foreach (char art in "AB") foreach (string was in new[] { "ohne Vorfahrt", "ohne Platzregel" })
        {
            var w = Neu(art, Netz.Hafen(2), 2000); w.OhneVorfahrt = was == "ohne Vorfahrt"; w.OhnePlatz = !w.OhneVorfahrt;
            var p = new Pruefer(w); p.Probe(0);
            try { for (long t = 500; t <= 30 * 60_000L; t += 500) { w.Rechne(t); p.Probe(500); } } catch (Exception e) { Console.WriteLine($"{art} {was}: Abbruch {e.Message}"); }
            bool schlaegtAn = p.Fehler > 0;
            gut &= schlaegtAn; Console.WriteLine($"{art} {was}: {(schlaegtAn ? "Prüfer schlägt an" : "PRÜFER MERKT NICHTS")}\n      {p}");
        }
        return gut ? 0 : 1;
    }

    static int Ringe(int tage, string arten, int[] mengen)
    {
        bool gut = true;
        foreach (int anzahl in mengen) foreach (char art in arten) foreach (bool loesen in new[] { false, true })
        {
            var w = Neu(art, Netz.Schlecht(), anzahl); w.RingeLoesen = loesen; var p = new Pruefer(w); p.Probe(0);
            long ende = tage * 86_400_000L, unerkl = 0; var uhr = Stopwatch.StartNew();
            for (long t = 500; t <= ende; t += 500)
            {
                w.Rechne(t); p.Probe(500);
                if (!loesen && t % 3_600_000 == 0) unerkl = Math.Max(unerkl, p.Dauerhalt(1_800_000).unerklaert);
            }
            var (steht, _) = p.Dauerhalt(1_800_000);
            Console.WriteLine($"{art} schlechtes Netz, {anzahl} Fahrzeuge, {tage} Tage, Auflösen {(loesen ? "an" : "aus")}: Ringe {w.Ringe.Count}, gelöst durch anderen Weg {w.Umplanungen}, durch Wenden {w.Wenden}, am Ende offen {w.OffeneRinge}, Fahrten {w.Fahrten}, am Ende länger als 30 min stehend {steht}, {(loesen ? $"längster Halt {p.LaengsterHalt / 60000} min" : $"davon ohne gemeldeten Ring {unerkl}")}, {uhr.Elapsed.TotalSeconds:0} s\n      {p}");
            foreach (var r in w.Ringe.Take(2)) Console.WriteLine($"      Meldung nach {r.Zeit / 60000} min: {r.Fahrzeuge} Fahrzeuge warten im Kreis: {string.Join(" > ", r.Spuren.Select(s => w.N.KName[w.N.SKante[s]].Replace("Enges Terminal ", "")))}{(r.GeloestUm >= 0 ? $", gelöst nach {(r.GeloestUm - r.Zeit) / 1000} s" : "")}");
            gut &= p.Fehler == 0 && unerkl == 0 && (!loesen || steht == 0);
        }
        Console.WriteLine(gut ? "ALLES IN ORDNUNG" : "FEHLER");
        return gut ? 0 : 1;
    }

    static int Dauer(int tage, string arten)
    {
        bool gut = true;
        foreach (char art in arten)
        {
            var w = Neu(art, Netz.Hafen(2), 2000); var p = new Pruefer(w); var uhr = Stopwatch.StartNew(); long letzte = 0; var tag = new StringBuilder();
            for (int d = 0; d < tage; d++)
            {
                for (int h = 0; h < 24; h++)
                {   // jede Stunde eine Minute lang genau hinsehen
                    long t0 = (d * 24L + h) * 3_600_000; var q = new Pruefer(w); q.Probe(0);
                    for (int i = 1; i <= 120; i++) { w.Rechne(t0 + i * 500); q.Probe(500); }
                    if (q.Fehler > 0) { gut = false; Console.WriteLine(q); }
                    w.Rechne(t0 + 3_600_000);
                }
                tag.Append((w.Fahrten - letzte) / 24).Append(' '); letzte = w.Fahrten;
            }
            Console.WriteLine($"{art} 2000 Fahrzeuge, {tage} Tage in {uhr.Elapsed.TotalSeconds:0} s: Ringe {w.Ringe.Count}, offen {w.OffeneRinge}, umgeplant {w.Umplanungen}, Fahrten/h je Tag: {tag}");
        }
        Console.WriteLine(gut ? "ALLES IN ORDNUNG" : "FEHLER");
        return gut ? 0 : 1;
    }

    /// Rechenzeit je Spielsekunde auf einem Kern. Fester Kern, hohe Priorität, eine Spielstunde Vorlauf, danach die Messung.
    static int Messen(int laeufe, string ausgabe)
    {
        var pr = Process.GetCurrentProcess();
        if (OperatingSystem.IsWindows()) { pr.ProcessorAffinity = (IntPtr)(1 << 4); pr.PriorityClass = ProcessPriorityClass.High; }
        var sb = new StringBuilder("{\n  \"laeufe\": [\n"); bool erst = true;
        foreach (var (anzahl, groesse) in Stufen) foreach (char art in "AB") for (int l = 1; l <= laeufe; l++)
        {
            var w = Neu(art, Netz.Hafen(groesse), anzahl);
            w.Rechne(3_600_000);                                      // Vorlauf, der Verkehr hat sich eingespielt
            int stunden = anzahl >= 20000 ? 3 : anzahl >= 5000 ? 8 : 24;
            long fahrten = w.Fahrten, bruecke = w.Bruecke, ereig = (w as RechnungB)?.Ereignisse ?? 0;
            // je Spielsekunde einzeln, damit auch Spitzen sichtbar sind
            int n = stunden * 3600; var zeit = new long[n]; long t = w.Jetzt; int gc = GC.CollectionCount(0);
            var cpu0 = pr.TotalProcessorTime; long start = Stopwatch.GetTimestamp();
            for (int i = 0; i < n; i++) { long s0 = Stopwatch.GetTimestamp(); w.Rechne(t += 1000); zeit[i] = Stopwatch.GetTimestamp() - s0; }
            double ges = Stopwatch.GetElapsedTime(start).TotalMilliseconds; pr.Refresh(); double cpu = (pr.TotalProcessorTime - cpu0).TotalMilliseconds; gc = GC.CollectionCount(0) - gc;
            Array.Sort(zeit); double f = 1000.0 / Stopwatch.Frequency, mittel = ges / n, p99 = zeit[n * 99 / 100] * f, max = zeit[^1] * f;
            // Positionen aller Fahrzeuge einmal abfragen, wie es das Bild je Bild täte
            long summe = 0; long b0 = Stopwatch.GetTimestamp(); for (int k = 0; k < 200; k++) for (int v = 0; v < anzahl; v++) summe += w.Position(v); double bild = Stopwatch.GetElapsedTime(b0).TotalMilliseconds / 200;
            GC.KeepAlive(summe);
            double ereigS = ((w as RechnungB)?.Ereignisse - ereig ?? 0) / (double)n;
            string lage = Lage(w);
            Console.WriteLine($"{art} {anzahl,6} Lauf {l}: {Z(mittel, "0.0000")} ms je Spielsekunde, bei Faktor 30 {Z(mittel * 3, "0.00")} % eines Kerns, höchster Faktor {1000 / mittel:0}, p99 {Z(p99)}, längste {Z(max)}, Prozessorzeit {Z(cpu / ges * 100, "0")} %, Positionen {Z(bild)} ms, Fahrten/h {(w.Fahrten - fahrten) / stunden}, Brücke/h {(w.Bruecke - bruecke) / stunden}, Ereignisse/s {ereigS:0}, Ringe {w.Ringe.Count}/{w.OffeneRinge} offen, {lage}, GC {gc}");
            if (!erst) sb.Append(",\n"); erst = false;
            sb.Append($"    {{\"art\": \"{art}\", \"fahrzeuge\": {anzahl}, \"netzgroesse\": {groesse}, \"lauf\": {l}, \"spielstunden\": {stunden}, \"ms_je_spielsekunde\": {Z(mittel, "0.00000")}, \"prozent_kern_bei_30\": {Z(mittel * 3, "0.0000")}, \"hoechster_faktor\": {1000 / mittel:0}, \"p99_ms\": {Z(p99, "0.0000")}, \"laengste_ms\": {Z(max, "0.0000")}, \"prozessorzeit_prozent\": {Z(cpu / ges * 100, "0")}, \"positionen_ms\": {Z(bild, "0.0000")}, \"fahrten_je_stunde\": {(w.Fahrten - fahrten) / stunden}, \"bruecke_je_stunde\": {(w.Bruecke - bruecke) / stunden}, \"ereignisse_je_spielsekunde\": {ereigS:0}, \"ringe\": {w.Ringe.Count}, \"ringe_offen\": {w.OffeneRinge}}}");
        }
        sb.Append("\n  ]\n}\n");
        if (ausgabe != "") { Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ausgabe))); File.WriteAllText(ausgabe, sb.ToString()); }
        return 0;
    }
}
