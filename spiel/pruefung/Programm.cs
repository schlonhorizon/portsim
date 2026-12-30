using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Portsim.Simulation;

namespace Portsim.Pruefung;

internal static class Programm
{
    private const int Kalendertage = 400;               // leeres Gelände: mehr als ein Kalenderjahr auch bei Monaten von 31 Tagen
    private const int Betriebstage = 30;                // mit laufendem Hafen
    private const int TakteJeStunde = 3_600_000 / Uhr.TaktMs;
    private static int _fehler;

    private static int Main(string[] a)
    {
        Console.OutputEncoding = new UTF8Encoding(false);
        switch (a.FirstOrDefault())
        {
            case "sauber": return Sauber();
            case "alles": return Alles(a.Length > 1 ? a[1] : "ergebnis");
            case "netz" when a.Length == 2:
                foreach (var (was, gut, mehr) in Hafenpruefung.EngesNetz(int.Parse(a[1]))) Pruefe(was, gut, mehr);
                return Schluss();
            case "zeit": foreach (var (was, gut, mehr) in Hafenpruefung.Rechenzeit()) Pruefe(was, gut, mehr); return Schluss();
            case "eingriff": foreach (var (was, gut, mehr) in Bauprobe.Eingriffszeit()) Pruefe(was, gut, mehr); return Schluss();
            case "wild" when a.Length >= 3: foreach (var (was, gut, mehr) in Bauprobe.WilderUmbau(int.Parse(a[1]), int.Parse(a[2]), a.Length > 3 ? uint.Parse(a[3]) : 1)) Pruefe(was, gut, mehr); return Schluss();
            case "neuling" when a.Length >= 3: foreach (var (was, gut, mehr) in Neuling.Baue(int.Parse(a[1]), int.Parse(a[2]), a.Length > 3)) Pruefe(was, gut, mehr); return Schluss();
            case "laeufe": Laeufe(a.Length > 1 ? a[1] : "ergebnis"); return Schluss();
            case { } teil when Teile.TryGetValue(teil, out var nur): foreach (var (was, gut, mehr) in Sicher(nur)) Pruefe(was, gut, mehr); return Schluss();
            case "grundriss" when a.Length >= 3: return Grundriss.Zeige(a[1], a[2], a.Length > 3 ? int.Parse(a[3]) : 0);
            case "vergleich" when a.Length >= 3: return Vergleich(a.Skip(1).ToArray());
            default:
                Console.WriteLine($"Aufruf: sauber | alles [Ordner] | laeufe [Ordner] | {string.Join(" | ", Teile.Keys)} | wild Läufe Stunden [Startwert] | eingriff | zeit | netz Fahrzeuge | neuling Startwert Häfen [genau] | grundriss Bauplan Ziel [Stunden] | vergleich Ordner Ordner ...");
                return 2;
        }
    }

    internal static void Pruefe(string was, bool gut, string mehr = "")
    {
        if (!gut) _fehler++;
        Console.WriteLine($"{(gut ? "gut   " : "FEHLER")} {was}{(mehr.Length > 0 ? ": " + mehr : "")}");
    }

    private static int Schluss()
    {
        Console.WriteLine(_fehler == 0 ? "ALLES IN ORDNUNG" : $"{_fehler} FEHLER");
        return _fehler == 0 ? 0 : 1;
    }

    private static int Sauber()
    {
        var funde = Waechter.Suche(typeof(Welt).Assembly.GetTypes());
        foreach (string f in funde) Console.WriteLine($"Simulation : error PORTSIM01: {f}");
        if (funde.Count == 0) Console.WriteLine("Simulation sauber: keine Kommazahlen, kein fremder Zufall, keine Uhrzeit des Rechners");
        return funde.Count == 0 ? 0 : 1;
    }

    private static string Inhalt(string datei) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "inhalte", datei));
    /// <summary>Ein Takt. Sammeln sich Fahrzeuge an, bricht der Lauf ab: Ein Dauerstau löst sich nicht mehr, und jeder Takt dauert länger als der davor.</summary>
    internal static void Schritt(Welt welt)
    {
        welt.Schritt();
        if (welt.Hafen?.Verkehr.Fahrzeuge.Count > 80) throw new InvalidOperationException($"Dauerstau: {welt.Hafen.Verkehr.Fahrzeuge.Count} Fahrzeuge auf der Karte, Takt {welt.Uhr.Takt}");
    }

    private static Welt Baue(string karte, string hafen, int? startwert = null, Stapelregel? regel = null) =>
        new(Einstellungen.Lies(Inhalt("einstellungen.json")), Karte.Lies(Inhalt($"karten/{karte}.json")), Vorgaben.Lies(Inhalt("betrieb.json")), Anfang.Lies(Inhalt($"haefen/{hafen}.json"), startwert, regel));
    internal static Welt Neu(int? startwert, Stapelregel regel) => Baue("demo", "demo", startwert, regel);
    internal static Welt Neu(string karte = "demo") => Baue(karte, "demo");
    /// <summary>Leeres Gelände, auf dem gebaut werden kann.</summary>
    internal static Welt Wiese(string karte = "demo") => Baue(karte, "leer");
    private static Welt Leer(string karte = "demo") => new(Einstellungen.Lies(Inhalt("einstellungen.json")), Karte.Lies(Inhalt($"karten/{karte}.json")));

    /// <summary>Was der Spieler im Probelauf tut, nach Takt sortiert. Auch zwei Befehle im selben Takt und ungültige sind dabei.</summary>
    private static readonly (long Takt, Func<Befehl> Befehl)[] Drehbuch =
    [
        (0, () => new Befehl(BefehlArt.HafenBenennen, text: "Probehafen")),
        (5 * 24 * TakteJeStunde + 17, () => new Befehl(BefehlArt.UhrenabstandSetzen, 3)),
        (5 * 24 * TakteJeStunde + 17, () => new Befehl(BefehlArt.UhrenabstandSetzen, 2)),
        (12 * 24 * TakteJeStunde + 333, () => new Befehl(BefehlArt.StapelregelSetzen, (int)Stapelregel.NaechsterPlatz)),
        (14 * 24 * TakteJeStunde, () => new Befehl(BefehlArt.StapelregelSetzen, (int)Stapelregel.Klug)),
        (40 * 24 * TakteJeStunde + 901, () => new Befehl(BefehlArt.MonatslaengeSetzen, 3)),
        (41 * 24 * TakteJeStunde, () => new Befehl(BefehlArt.UhrenabstandSetzen, 0)),
        (90 * 24 * TakteJeStunde + 5, () => new Befehl(BefehlArt.HafenBenennen, text: "Größerer Hafen", spieler: 2)),
        (200 * 24 * TakteJeStunde + 1, () => new Befehl(BefehlArt.UhrenabstandSetzen, 1)),
    ];

    private sealed record Art(string Name, int Faktor, bool Ruckelt = false, bool Speichert = false);

    private static readonly Art[] Arten =
    [
        new("Stufe 1", 1), new("Stufe 2", 5), new("Stufe 3", 15), new("Stufe 4", 30),
        new("ruckelnd mit wechselnder Stufe", 0, Ruckelt: true), new("mit Speichern und Laden", 30, Speichert: true),
    ];

    private static List<string> Lauf(Art art, int tage, Func<string, Welt> neu)
    {
        var welt = neu("demo");
        var zeit = new Zeitgeber();
        var zeilen = new List<string>();
        long ende = (long)tage * 24 * TakteJeStunde;
        uint wuerfel = 12345;
        int naechster = 0, gespeichert = 0, abstand = tage / 11 + 1; // Tage zwischen zwei Speicherungen
        while (welt.Uhr.Takt < ende)
        {
            // Höchstens bis zur nächsten Stelle rechnen, an der etwas passiert. Eine Stunde ist die längste Strecke.
            long halt = (welt.Uhr.Takt / TakteJeStunde + 1) * TakteJeStunde;
            while (naechster < Drehbuch.Length && Drehbuch[naechster].Takt == welt.Uhr.Takt) welt.Gib(Drehbuch[naechster++].Befehl());
            if (naechster < Drehbuch.Length) halt = Math.Min(halt, Drehbuch[naechster].Takt);
            long start = welt.Uhr.Takt;
            while (welt.Uhr.Takt < halt)
            {
                int faktor = art.Faktor;
                long us = 1_000_000 / 60;
                if (art.Ruckelt)
                {
                    wuerfel = wuerfel * 1664525 + 1013904223;
                    us = 1000 + wuerfel % 400_000;
                    faktor = new[] { 1, 5, 15, 30 }[wuerfel >> 30];
                }
                else us *= 40; // vierzig Bilder zusammen, sonst dauert die Prüfung zu lange
                zeit.Rechne(welt, us, faktor, (int)Math.Min(240, halt - welt.Uhr.Takt));
            }
            if (welt.Uhr.Takt % TakteJeStunde == 0)
            {
                var p = welt.Pruefe();
                zeilen.Add($"{welt.Uhr.Takt / TakteJeStunde} " + string.Join(' ', p.Bereiche.Select(b => $"{b.Name}={b.Summe:x16}")));
            }
            if (art.Speichert && start / (abstand * 24L * TakteJeStunde) >= gespeichert)
            {
                gespeichert++;
                welt.Gib(new Befehl(BefehlArt.UhrenabstandSetzen, -1)); // ein wartender Befehl muss den Weg durch die Datei überstehen
                var alt = welt;
                welt = DurchDieDatei(welt, neu);
                if (Vergleicher.Unterschied(alt, welt) is { } u) throw new InvalidDataException("nicht im Spielstand: " + u);
            }
        }
        return zeilen;
    }

    internal static Welt DurchDieDatei(Welt welt, Func<string, Welt> neu)
    {
        var m = new MemoryStream();
        Spielstand.Schreibe(welt, "demo", m);
        m.Position = 0;
        return Spielstand.Lies(m, neu);
    }

    /// <summary>Prüfteile, die nichts voneinander wissen und deshalb gleichzeitig oder einzeln laufen können.</summary>
    private static readonly SortedDictionary<string, Func<List<(string, bool, string)>>> Teile = new()
    {
        ["monat"] = Hafenpruefung.DreissigTage, ["regel"] = Hafenpruefung.Regelvergleich, ["enge"] = Hafenpruefung.EngesNetz,
        ["kreuzungen"] = Bauprobe.Kreuzungen, ["formen"] = Bauprobe.Formen, ["hand"] = Bauprobe.VonHand, ["abschnitte"] = Bauprobe.Abschnitte, ["tief"] = Bauprobe.TiefesLager, ["ecken"] = Bauprobe.Ecken, ["liegen"] = Bauprobe.Freiliegen, ["umbau"] = () => Bauprobe.WilderUmbau(4, 10),
        ["eigene"] = () => [.. Neuling.Baue(9001, 24)], ["raeumung"] = () => [.. Raeumung.Laeufe(3)],
    };

    /// <summary>Bricht ein Teil ab, ist das ein Fehler wie jeder andere. Die übrigen Teile sollen trotzdem berichten.</summary>
    private static List<(string, bool, string)> Sicher(Func<List<(string, bool, string)>> teil)
    {
        try { return teil(); }
        catch (Exception e)
        {
            var genau = e is AggregateException { InnerException: { } innen } ? innen : e;
            return [("Die Simulation bricht ab", false, $"{genau.GetType().Name}: {genau.Message} {string.Join(" ", genau.StackTrace?.Split('\n').Take(3).Select(z => z.Trim()) ?? [])}")];
        }
    }

    private static int Alles(string ordner)
    {
        Console.WriteLine($"{RuntimeInformation.OSDescription}, {Prozessor()}, .NET {Environment.Version}");
        if (Sauber() != 0) _fehler++;
        Kartenpruefung();
        Befehlspruefung();
        Dateipruefung();
        foreach (var (was, gut, mehr) in Hafenpruefung.Rechenzeit()) Pruefe(was, gut, mehr); // allein, solange sonst nichts rechnet
        foreach (var (was, gut, mehr) in Bauprobe.Eingriffszeit()) Pruefe(was, gut, mehr);
        // Unabhängige Teile gleichzeitig, jeder sammelt seine Zeilen für sich
        var fertig = Teile.Values.Select(t => Task.Run(() => Sicher(t))).ToArray();
        Laeufe(ordner);
        foreach (var t in fertig) foreach (var (was, gut, mehr) in t.Result) Pruefe(was, gut, mehr);
        return Schluss();
    }

    private static void Kartenpruefung()
    {
        var k = Neu().Karte;
        int land = 0, wasser = 0, hoch = int.MinValue, tief = int.MaxValue;
        for (int j = 0; j < k.Punkte; j++)
            for (int i = 0; i < k.Punkte; i++)
            {
                int h = k.Rasterhoehe(i, j);
                if (h > 0) land++; else wasser++;
                hoch = Math.Max(hoch, h);
                tief = Math.Min(tief, h);
            }
        Pruefe("Karte ist 2 × 2 km", k.Groesse == 2_000_000 && k.Punkte == 201);
        Pruefe("Karte hat Land und Wasser", land > 10_000 && wasser > 10_000, $"{100 * land / (land + wasser)} % Land, {tief / 1000} bis {hoch / 1000} m");
        Pruefe("Höhe trifft die Rasterpunkte", Enumerable.Range(0, k.Punkte).All(i => k.Hoehe(i * k.Raster, i * k.Raster) == k.Rasterhoehe(i, i)));
        Pruefe("Wurzel stimmt", Enumerable.Range(0, 200_000).All(n => Karte.Wurzel(n) is var w && w * w <= n && (w + 1) * (w + 1) > n) && Karte.Wurzel(4_000_000_000_000_000_000) == 2_000_000_000);
    }

    private static void Befehlspruefung()
    {
        var welt = Neu();
        var antworten = new List<Rueckmeldung>();
        welt.Gemeldet += antworten.Add;
        ulong vorher = welt.Pruefe().Gesamt;
        welt.Gib(new Befehl(BefehlArt.HafenBenennen, text: "   "));
        welt.Gib(new Befehl(BefehlArt.HafenBenennen, text: new string('x', 41)));
        welt.Gib(new Befehl(BefehlArt.UhrenabstandSetzen, 0));
        welt.Gib(new Befehl(BefehlArt.MonatslaengeSetzen, 32));
        welt.Gib(new Befehl(BefehlArt.StapelregelSetzen, 7));
        welt.Gib(new Befehl((BefehlArt)999));
        welt.FuehreAus();
        Pruefe("Ungültige Befehle ändern nichts und nennen einen Grund", antworten.Count == 6 && antworten.All(r => !r.Geklappt) && welt.Pruefe().Gesamt == vorher);
        welt.Gib(new Befehl(BefehlArt.HafenBenennen, text: " Neuhafen "));
        welt.FuehreAus();
        Pruefe("Befehle wirken auch in der Pause", welt.HafenName == "Neuhafen" && welt.Uhr.Takt == 0);

        // Vom Anfang an nachspielen: Gleicher Anfang und gleiche Befehle ergeben denselben Hafen
        for (int i = 0; i < 50_000; i++)
        {
            if (i == 777) welt.Gib(new Befehl(BefehlArt.UhrenabstandSetzen, 7));
            if (i == 31_000) welt.Gib(new Befehl(BefehlArt.MonatslaengeSetzen, 2));
            Schritt(welt);
        }
        var nach = Neu();
        var offen = new Queue<Befehl>(welt.Verlauf);
        while (nach.Uhr.Takt < welt.Uhr.Takt)
        {
            while (offen.TryPeek(out var b) && b.Takt == nach.Uhr.Takt) nach.Gib(offen.Dequeue().Kopie());
            Schritt(nach);
        }
        Pruefe("Nachspielen aus den Befehlen ergibt denselben Hafen", nach.Pruefe().Gesamt == welt.Pruefe().Gesamt && Vergleicher.Unterschied(welt, nach) is null);
    }

    private static void Dateipruefung()
    {
        var welt = Neu();
        for (int i = 0; i < 1000; i++) Schritt(welt);
        var m = new MemoryStream();
        Spielstand.Schreibe(welt, "demo", m);
        byte[] heil = m.ToArray();

        string? Fehler(byte[] d)
        {
            try { Spielstand.Lies(new MemoryStream(d), Neu); return null; }
            catch (SpielstandFehler e) { return e.Message; }
        }
        Pruefe("Heiler Spielstand lädt", Fehler(heil) is null, $"{heil.Length} Byte");
        Pruefe("Abgeschnittene Spielstände werden abgelehnt", Enumerable.Range(0, 60).All(i => Fehler(heil[..(heil.Length * i / 60)]) is not null));
        int unbemerkt = 0;
        for (int i = 0; i < 400; i++)
        {
            var kaputt = (byte[])heil.Clone();
            kaputt[heil.Length * i / 400] ^= 0x10;
            // Ein gekipptes Bit darf durchgehen, wenn trotzdem genau derselbe Hafen herauskommt, etwa im Kopf der Packung
            try { if (Vergleicher.Unterschied(Spielstand.Lies(new MemoryStream(kaputt), Neu), welt) is not null) unbemerkt++; }
            catch (SpielstandFehler) { }
        }
        Pruefe("Beschädigte Spielstände werden erkannt", unbemerkt == 0, $"{unbemerkt} von 400 unbemerkt");

        string ordner = Directory.CreateTempSubdirectory("portsim").FullName;
        try
        {
            string datei = Path.Combine(ordner, "stand.portsim");
            Spielstand.Schreibe(welt, "demo", datei);
            Schritt(welt);
            Spielstand.Schreibe(welt, "demo", datei);
            using var f = File.OpenRead(datei);
            Pruefe("Überschreiben lässt genau eine Datei zurück", Spielstand.Lies(f, Neu).Uhr.Takt == 1001 && Directory.GetFiles(ordner).Length == 1);
        }
        finally { Directory.Delete(ordner, true); }
    }

    private static void Laeufe(string ordner)
    {
        // Ein Lauf braucht nur einen Kern. Auf GitHub gibt es wenige, deshalb nie mehr gleichzeitig als vorhanden.
        var soll = new List<string>();
        foreach (var (name, tage, neu) in new (string, int, Func<string, Welt>)[] { ("Kalender", Kalendertage, Leer), ("Hafen", Betriebstage, Neu) })
        {
            var ergebnisse = new List<string>?[Arten.Length];
            var gruende = new string[Arten.Length];
            Parallel.For(0, Arten.Length, new ParallelOptions { MaxDegreeOfParallelism = Math.Clamp(Environment.ProcessorCount - 1, 1, 6) }, i =>
            {
                try { ergebnisse[i] = Lauf(Arten[i], tage, neu); }
                catch (Exception e) when (e is InvalidDataException or SpielstandFehler or InvalidOperationException or NullReferenceException) { gruende[i] = e.Message; }
            });
            var erster = ergebnisse[0] ?? [];
            Pruefe($"{name}, {Arten[0].Name}: {tage} Spieltage gerechnet", erster.Count == tage * 24, gruende[0] ?? "");
            for (int i = 1; i < Arten.Length; i++)
            {
                string was = $"{name}, {Arten[i].Name}: gleich wie {Arten[0].Name}";
                if (ergebnisse[i] is not { } ist) { Pruefe(was, false, gruende[i]); continue; }
                Pruefe(was, erster.SequenceEqual(ist), Abweichung(erster, ist) ?? $"{ist.Count} Spielstunden");
            }
            soll.AddRange(erster);
        }
        Directory.CreateDirectory(ordner);
        File.WriteAllText(Path.Combine(ordner, "pruefsummen.txt"), string.Join('\n', soll) + "\n");
        File.WriteAllText(Path.Combine(ordner, "rechner.txt"), $"{RuntimeInformation.OSDescription}, {Prozessor()}, .NET {Environment.Version}\n");
    }

    private static string? Abweichung(IReadOnlyList<string> soll, IReadOnlyList<string> ist)
    {
        for (int i = 0; i < Math.Max(soll.Count, ist.Count); i++)
        {
            if (i >= soll.Count || i >= ist.Count) return $"verschieden lang ab Spielstunde {i + 1}";
            if (soll[i] == ist[i]) continue;
            var bereiche = soll[i].Split(' ').Skip(1).Zip(ist[i].Split(' ').Skip(1)).Where(p => p.First != p.Second).Select(p => p.First.Split('=')[0]);
            return $"ab Spielstunde {i + 1} verschieden in {string.Join(", ", bereiche)}";
        }
        return null;
    }

    private static int Vergleich(string[] ordner)
    {
        string Datei(string o, string name) => Path.Combine(o, name);
        var soll = File.ReadAllLines(Datei(ordner[0], "pruefsummen.txt"));
        foreach (string o in ordner) Console.WriteLine($"{Path.GetFileName(o)}: {File.ReadAllText(Datei(o, "rechner.txt")).Trim()}");
        foreach (string o in ordner.Skip(1))
        {
            var ist = File.ReadAllLines(Datei(o, "pruefsummen.txt"));
            Pruefe($"{Path.GetFileName(ordner[0])} gegen {Path.GetFileName(o)}", soll.Length == (Kalendertage + Betriebstage) * 24 && soll.SequenceEqual(ist), Abweichung(soll, ist) ?? $"{ist.Length} Spielstunden gleich");
        }
        return Schluss();
    }

    private static string Prozessor()
    {
        try
        {
            if (OperatingSystem.IsLinux()) return File.ReadLines("/proc/cpuinfo").First(z => z.StartsWith("model name")).Split(':', 2)[1].Trim();
        }
        catch (Exception e) when (e is IOException or InvalidOperationException) { }
        return Environment.GetEnvironmentVariable("PROZESSOR") ?? Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? "Prozessor unbekannt";
    }
}
