using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Portsim.Betrieb.Programm;

/// <summary>Stimmt die empfohlene Zahl? Derselbe Hafen einmal mit einem Fahrzeug weniger, mit der Empfehlung und mit einem mehr.</summary>
internal static class Messung
{
    private sealed record Fall(string Name, int Art, int Ware, Action<Plan> Baue);

    // Weg vom Kran zum Lager: einmal nah, einmal weit
    private static readonly Fall[] Faelle =
    [
        new("Reach-Stacker-Lager nah", Fahrzeugart.Zug, 0, p => Stapler(p, 130, 100)),
        new("Reach-Stacker-Lager weit", Fahrzeugart.Zug, 0, p => Stapler(p, 380, 170)),
        new("Reach-Stacker-Lager nah", Fahrzeugart.Stapler, 0, p => Stapler(p, 130, 100)),
        new("Portalhubwagen-Lager nah", Fahrzeugart.Portal, 0, p => Portal(p, 130, 120)),
        new("Portalhubwagen-Lager weit", Fahrzeugart.Portal, 0, p => Portal(p, 380, 170)),
        new("Halde nah", Fahrzeugart.Mulde, 2, p => Halde(p, 130, 150)),
        new("Halde weit", Fahrzeugart.Mulde, 2, p => Halde(p, 380, 170)),
    ];

    private static void Stapler(Plan p, int x, int y)
    {
        p.Setze(Teilart.Containerkran, "Kran 1", 120, 0, 0, 14, 14, 54_000);
        p.Setze(Teilart.StaplerLager, "Lager 1", x, y, 0, 120, 88);
        p.Park("Plätze Zugmaschinen", Fahrzeugart.Zug, 10, 250, 60);
        p.Park("Plätze Reach Stacker", Fahrzeugart.Stapler, 6, 250, 130);
    }
    private static void Portal(Plan p, int x, int y)
    {
        p.Setze(Teilart.Containerkran, "Kran 1", 120, 0, 0, 14, 14, 54_000);
        p.Setze(Teilart.PortalLager, "Lager 1", x, y, 0, 120, 88);
        p.Park("Plätze Portalhubwagen", Fahrzeugart.Portal, 10, 260, 60);
    }
    private static void Halde(Plan p, int x, int y)
    {
        p.Setze(Teilart.Greiferkran, "Kran 1", 120, 0, 0, 14, 14, 54_000);
        p.Setze(Teilart.Halde, "Halde 1", x, y, 0, 100, 60);
        p.Park("Plätze Radlader", Fahrzeugart.Radlader, 3, 250, 60);
        p.Park("Plätze Muldenkipper", Fahrzeugart.Mulde, 8, 250, 110);
    }

    private const int Stunden = 24;

    public static int Bedarf()
    {
        var auftraege = Faelle.SelectMany(f => new[] { -2, -1, 0, 1 }, (f, d) => (f, d)).ToArray();
        var ergebnis = new (int Zahl, int Soll, int Wartet, double JeStunde, double Lkw, int Meter, long Fehler)[auftraege.Length];
        Parallel.For(0, auftraege.Length, new ParallelOptions { MaxDegreeOfParallelism = Mehrkern.Ueblich }, i =>
        {
            var (f, d) = auftraege[i];
            var p = new Plan(f.Name, 460, 280, 380);
            p.Tor("Tor", 380);
            f.Baue(p);
            var s = new Spiel(p.Fertig(), Dateien.Inhalt(), new Einzeln(), new Sofort());
            var h = s.Hafen;
            var k = (Kran)h.Anlagen.First(a => a is Kran);
            // Direkt in den Lkw des Kunden zählte sonst als Fahrt, die kein Muldenkipper macht
            if (k.Greifer) s.Tue(Befehlsart.Linie, k.Nr, -1, (int)Stellung.Gesperrt);
            int soll = 0;
            foreach (var b in h.Bedarfe().ToList())
            {
                int n = b.Soll + (b.Art == f.Art ? d : 0);
                if (n <= 0) return;
                if (b.Art == f.Art) soll = b.Soll;
                s.Tue(Befehlsart.Kaufen, b.Art, n);
            }
            int lager = h.Anlagen.First(a => a is Lager or Portsim.Betrieb.Halde).Nr;
            var pr = new Pruefer(h);
            // Wie lange ein Fahrzeug im Lager im Mittel steht, bis ein Gerät anfängt. Fehlen Geräte, merkt man es hier früher als am Kran.
            long steht = 0, bedient = 0;
            var vorher = new HashSet<int>();
            for (int t = 0; t < Stunden * Hafen.TakteJeStunde; t++)
            {
                if (h.Schiffe.Count < 2) s.Tue(Befehlsart.SchiffRufen, f.Ware, k.Greifer ? 3_000_000 : 120);
                if (k.Greifer && t % Hafen.TakteJeStunde == 0 && ((Portsim.Betrieb.Halde)h.Anlage(lager)!) is { } x && x.Kg > x.Kapazitaet / 2) s.Tue(Befehlsart.Leeren, lager);
                h.Schritt();
                pr.Takt();
                foreach (var g in h.Fahrzeuge)
                    if (g.Phase is Phase.AmLager or Phase.AnLadung) { steht++; vorher.Add(g.Nummer); }
                    else if (vorher.Remove(g.Nummer)) bedient++;
            }
            pr.Bilanz();
            int meter = h.Wege(k, f.Ware).First(w => w.Ziel == lager).Meter;
            // Je Stunde, in der etwas zu entladen war
            ergebnis[i] = (soll + d, soll, (int)(k.Gewartet[(int)Wartet.Fahrzeuge] * 100 / Math.Max(1, k.Arbeit)), k.Bewegungen * 7200.0 / Math.Max(1, k.Arbeit), steht / 120.0 / Math.Max(1, bedient), meter, pr.Fehler);
        });
        bool gut = true;
        Console.WriteLine($"{Stunden} Stunden je Lauf, immer ein Schiff am Kran. Anteil der Zeit, die der Kran auf Fahrzeuge wartet, dahinter Bewegungen je Stunde und wie lange ein Fahrzeug im Lager auf ein Gerät wartet.");
        for (int i = 0; i < Faelle.Length; i++)
        {
            var (v, w, n, m) = (ergebnis[4 * i], ergebnis[4 * i + 1], ergebnis[4 * i + 2], ergebnis[4 * i + 3]);
            // Die Empfehlung stimmt, wenn der Kran damit unter der Meldeschwelle bleibt. Zu hoch ist sie, wenn es mit einem weniger genauso gut ginge.
            bool reicht = n.Wartet < 15, knapp = w.Wartet >= 15 || w.JeStunde < n.JeStunde * 0.97 || w.Lkw > n.Lkw * 1.5 + 1;
            gut &= reicht && v.Fehler + w.Fehler + n.Fehler + m.Fehler == 0;
            Console.WriteLine($"{Faelle[i].Name} ({n.Meter} m), {Fahrzeugart.Alle[Faelle[i].Art].Name}: empfohlen {n.Soll}. " + string.Join(", ", new[] { v, w, n, m }.Where(x => x.Zahl > 0).Select(x => $"mit {x.Zahl}: {x.Wartet} % ({x.JeStunde:0.0}; {x.Lkw:0.0} min)")) + $". {(!reicht ? "ZU WENIG" : knapp ? "passt" : "reicht, weniger ginge auch")}{(v.Fehler + w.Fehler + n.Fehler + m.Fehler > 0 ? " PRÜFER MELDET FEHLER" : "")}");
        }
        return gut ? 0 : 1;
    }
}

/// <summary>Erkennt der Prüfer Fehler überhaupt? Baut jeden einmal ein und verlangt, dass er gemeldet wird.</summary>
internal static class Gegenprobe
{
    public static int Alle()
    {
        (string Was, Func<Pruefer, long> Zaehler, Action<Hafen, Pruefer> Fehler)[] faelle =
        [
            ("ohne Eingriff bleibt alles still", p => p.Fehler == 0 ? 1 : 0, (h, p) => { }),
            ("Container verschwindet aus dem Stapel", p => p.Ladung, (h, p) => { var l = Lager(h); foreach (var x in l.Felder) foreach (var s in l.Stapel[x.Nummer]) if (s.Count > 0) { h.Container.Remove(s[^1]); s.RemoveAt(s.Count - 1); l.Bestand--; return; } }),
            ("Container steht doppelt", p => p.Ladung, (h, p) => { var l = Lager(h); foreach (var x in l.Felder) foreach (var s in l.Stapel[x.Nummer]) if (s.Count > 0) { s.Add(s[^1]); l.Bestand++; return; } }),
            ("Eine Tonne Kies fehlt", p => p.Ladung, (h, p) => h.Anlagen.OfType<Halde>().First().Kg -= 1000),
            ("Zwei Fahrzeuge stehen ineinander", p => p.Zusammenstoesse, (h, p) => { var z = h.Fahrzeuge.Where(f => !f.Faehrt && f.Heim >= 0).Take(2).ToArray(); z[0].Lage = z[1].Lage; }),
            ("Fahrzeug springt", p => p.Spruenge, (h, p) => { var f = h.Fahrzeuge.First(f => !f.Faehrt && f.Heim >= 0); f.Lage = f.Lage with { X = f.Lage.X + 5000 }; }),
            ("Fahrzeug steht in einem Gebäude", p => p.Hindernis, (h, p) => { var f = h.Fahrzeuge.First(f => !f.Faehrt && f.Heim >= 0); var g = h.Anlagen.First(a => a.Teil.Art == Teilart.Gebaeude).Teil; f.Lage = f.Lage with { X = g.X, Y = g.Y }; }),
            ("Fahrzeug verschwindet", p => p.Verschwunden, (h, p) => h.Fahrzeuge.Remove(h.Fahrzeuge.First(f => f.Faehrt && f.Heim >= 0))),
            ("Fahrzeug steht zu lange", p => p.Ewig, (h, p) => p.Grenze = 10),
            ("Fahrzeug wartet ohne Grund", p => p.OhneGrund, (h, p) => { foreach (var f in h.Fahrzeuge) if (!f.Faehrt) f.Grund = default; }),
        ];
        var gefunden = new bool[faelle.Length];
        Parallel.For(0, faelle.Length, new ParallelOptions { MaxDegreeOfParallelism = 5 }, i =>
        {
            var p = new Plan("Gegenprobe", 460, 280, 380);
            p.Tor("Tor", 380);
            p.Setze(Teilart.Containerkran, "Kran 1", 90, 0, 0, 14, 14, 54_000);
            p.Setze(Teilart.Greiferkran, "Kran 2", 220, 0, 0, 14, 14, 54_000);
            p.Setze(Teilart.StaplerLager, "Lager 1", 110, 130, 0, 110, 88);
            p.Setze(Teilart.Halde, "Halde 1", 235, 62, 0, 70, 45);
            p.Setze(Teilart.Gebaeude, "Büro", 430, 200, 0, 20, 20);
            p.Park("Plätze Zugmaschinen", Fahrzeugart.Zug, 6, 330, 60);
            p.Park("Plätze Reach Stacker", Fahrzeugart.Stapler, 4, 330, 130);
            p.Park("Plätze Radlader", Fahrzeugart.Radlader, 2, 420, 100);
            var s = new Spiel(p.Fertig(), Dateien.Inhalt(), new Einzeln(), new Sofort());
            var h = s.Hafen;
            foreach (var b in h.Bedarfe().ToList()) if (b.Soll > 0) s.Tue(Befehlsart.Kaufen, b.Art, b.Soll);
            s.Tue(Befehlsart.SchiffRufen, 0, 60);
            s.Tue(Befehlsart.SchiffRufen, 2, 1_500_000);
            var pr = new Pruefer(h);
            for (int t = 0; t < 2 * Hafen.TakteJeStunde; t++) { h.Schritt(); pr.Takt(); }
            pr.Bilanz();
            if (pr.Fehler > 0 && i > 0) return;
            // Der Eingriff kommt, sobald es etwas zum Eingreifen gibt
            bool grund = faelle[i].Was.EndsWith("ohne Grund");
            if (!grund) faelle[i].Fehler(h, pr);
            for (int t = 0; t < 1200 && (i == 0 || faelle[i].Zaehler(pr) == 0); t++)
            {
                if (!grund) { try { h.Schritt(); } catch (Exception) { /* Ein kaputter Zustand darf die Simulation umwerfen, der Prüfer muss ihn trotzdem sehen */ } }
                else if (h.Takt % 10 != 9) h.Schritt();
                else { h.Schritt(); faelle[i].Fehler(h, pr); }
                pr.Takt();
                if (t % 60 == 0) pr.Bilanz();
            }
            gefunden[i] = faelle[i].Zaehler(pr) > 0;
        });
        for (int i = 0; i < faelle.Length; i++) Console.WriteLine($"{(gefunden[i] ? "gut   " : "FEHLER")} {faelle[i].Was}{(i > 0 ? gefunden[i] ? ": gemeldet" : ": nicht bemerkt" : "")}");
        return gefunden.All(x => x) ? 0 : 1;
    }

    private static Lager Lager(Hafen h) => h.Anlagen.OfType<Lager>().First();
}

/// <summary>Kommt überall dasselbe heraus? Alle Szenarien und zwei Zufallshäfen mit verschiedenen Kernzahlen, sofort und nebenher gerechnet, gegen die Datei mit den Prüfsummen.</summary>
internal static class Gleichheit
{
    private static readonly int[] Haefen = [42, 47];

    public static int Pruefe(string datei, bool neu, string[] nur)
    {
        (string Name, Func<ILaeufer> L, Func<IHintergrund> H)[] arten =
        [
            ("1 Kern, sofort", () => new Einzeln(), () => new Sofort()),
            ("3 Kerne, nebenher", () => new Mehrkern(3), () => new Nebenher()),
            ("7 Kerne, nebenher", () => new Mehrkern(7), () => new Nebenher()),
        ];
        int n = Szenarien.Alle.Length + Haefen.Length;
        // Mit Namen rechnet es nur diese Abläufe, so lässt sich die Prüfung auf mehrere Aufrufe verteilen
        bool Dran(int i) => nur.Length == 0 || nur.Contains(Name(i));
        var summen = new string[n * arten.Length];
        Parallel.For(0, summen.Length, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(2, Environment.ProcessorCount / 2) }, i =>
        {
            var (was, art) = (i / arten.Length, arten[i % arten.Length]);
            if (!Dran(was)) return;
            if (was < Szenarien.Alle.Length)
            {
                var a = new Ablauf { Laeufer = art.L, Hintergrund = art.H };
                Szenarien.Alle[was].Tu(a);
                summen[i] = a.H.Summe().Alles.ToString("x16");
                return;
            }
            var z = new Zufallshafen(Haefen[was - Szenarien.Alle.Length], Dateien.Inhalt());
            z.Baue(art.L(), art.H());
            z.Laufe();
            summen[i] = z.Spiel.Hafen.Summe().Alles.ToString("x16");
        });
        string Name(int i) => i < Szenarien.Alle.Length ? Szenarien.Alle[i].Kurz : "hafen" + Haefen[i - Szenarien.Alle.Length];
        var zeilen = new List<string>();
        bool gut = true;
        for (int i = 0; i < n; i++)
        {
            if (!Dran(i)) continue;
            var s = summen.Skip(i * arten.Length).Take(arten.Length).ToArray();
            bool gleich = s.Distinct().Count() == 1;
            gut &= gleich;
            zeilen.Add($"{Name(i)} {s[0]}");
            if (!gleich) Console.WriteLine($"FEHLER {Name(i)}: " + string.Join(", ", s.Zip(arten, (x, a) => $"{a.Name} {x}")));
        }
        Console.WriteLine(gut ? $"gut    {zeilen.Count} Abläufe, je {arten.Length}-mal gerechnet ({string.Join(" | ", arten.Select(a => a.Name))}), jedes Mal gleich" : "FEHLER: nicht überall gleich");
        if (neu && nur.Length == 0) { File.WriteAllLines(datei, zeilen); Console.WriteLine("geschrieben: " + datei); return gut ? 0 : 1; }
        if (!File.Exists(datei)) { Console.WriteLine("FEHLER keine gespeicherten Prüfsummen: " + datei); return 1; }
        var alt = File.ReadAllLines(datei).Where(x => x != "" && (nur.Length == 0 || nur.Contains(x.Split(' ')[0]))).ToArray();
        foreach (var (a, b) in zeilen.Zip(alt)) if (a != b) { gut = false; Console.WriteLine($"FEHLER gerechnet {a}, gespeichert {b}"); }
        gut &= alt.Length == zeilen.Count;
        Console.WriteLine(gut ? "gut    stimmt mit den gespeicherten Prüfsummen überein" : "FEHLER weicht von den gespeicherten Prüfsummen ab");
        return gut ? 0 : 1;
    }
}
