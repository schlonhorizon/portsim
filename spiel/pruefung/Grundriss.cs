using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Portsim.Simulation;

namespace Portsim.Pruefung;

/// <summary>
/// Baut einen Hafen aus einer Textdatei, lässt ihn auf Wunsch laufen und schreibt seinen Grundriss zum Zeichnen auf. Keine Prüfung, nur ein Werkzeug zum Nachsehen.
/// Je Zeile: null x y rx ry | art x y x y ... , dazu ... (Punkte in Metern, die Zahlen hinter dem Komma unverändert).
/// </summary>
internal static class Grundriss
{
    internal static int Zeige(string plan, string ziel, int stunden)
    {
        var s = new Bauprobe.Spieler(Programm.Wiese());
        foreach (string roh in File.ReadAllLines(plan))
        {
            string zeile = roh.Split('#')[0].Trim();
            if (zeile.Length == 0) continue;
            var teile = zeile.Split(',');
            var worte = teile[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var p = worte.Skip(1).Select(x => double.Parse(x, CultureInfo.InvariantCulture)).ToArray();
            if (worte[0] == "null")
            {
                s = new Bauprobe.Spieler(s.Welt, ((int)(p[0] * 1000), (int)(p[1] * 1000)), p.Length > 3 ? ((int)(p[2] * 1000), (int)(p[3] * 1000)) : null);
                continue;
            }
            if (char.IsUpper(worte[0][0]))
            {
                // Ganze Zahlen in mm, so wie der Selbsttest „neuling“ seine Häfen aufschreibt
                var welt = s.Welt;
                welt.Gib(new Befehl(BefehlArt.Bauen, (int)Enum.Parse<Werkart>(worte[0]), zahlen: [.. p.Select(x => (int)x)]));
                string nein = "";
                void Merke(Rueckmeldung m) { if (!m.Geklappt) nein = m.Grund; }
                welt.Gemeldet += Merke;
                welt.FuehreAus();
                welt.Gemeldet -= Merke;
                Console.WriteLine($"{(nein == "" ? "gebaut   " : "abgelehnt")} {zeile} {nein}");
                continue;
            }
            if (worte[0] == "stunden")
            {
                for (int i = 0; i < p[0] * 7200; i++) Programm.Schritt(s.Welt);
                continue;
            }
            var punkte = Enumerable.Range(0, p.Length / 2).Select(i => s.P(p[2 * i], p[2 * i + 1])).ToArray();
            int[] dazu = teile.Length > 1 ? [.. teile[1].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse)] : [];
            string grund = worte[0] == "weg" ? s.Gib(BefehlArt.Abreissen, dazu[0]) : s.Baue(Enum.Parse<Werkart>(worte[0], true), punkte, dazu);
            Console.WriteLine($"{(grund == "" ? "gebaut   " : "abgelehnt")} {zeile}{(grund == "" ? "" : ": " + grund)}");
        }
        for (int i = 0; i < stunden * 7200; i++)
        {
            try { Programm.Schritt(s.Welt); }
            catch (InvalidOperationException e) { Console.WriteLine(e.Message); break; }
        }
        var h = s.Welt.Hafen!;
        if (stunden > 0) Console.WriteLine(Bauprobe.Lage(s.Welt));
        for (int i = 0; i < h.Krane.Count; i++) Console.WriteLine($"Kran {i}: {(h.WasFehlt(i) is { Length: > 0 } f ? f : "bereit")}");
        for (int i = 0; i < h.Plan.Staende.Length; i++) Console.WriteLine($"Standplatz {i} auf Bahn {h.Plan.Staende[i].Bahn} bei {h.Plan.Staende[i].X / 1000} m, Spur {h.Plan.Staende[i].Spur}, Halde {h.Plan.Staende[i].Halde}: Container „{h.WasStandFehlt(i, false)}“, Kies „{h.WasStandFehlt(i, true)}“");
        for (int i = 0; i < h.Plan.Bloecke.Length + h.Plan.Halden.Length; i++) Console.WriteLine($"Lager {i}: {(h.WasLagerFehlt(i) is { Length: > 0 } f ? f : "bereit")}");
        Console.WriteLine($"{h.Abgefertigt} Schiffe, {h.Ausgeliefert} abgeholt");
        var aus = new List<string>();
        void Linie(string art, IEnumerable<(int X, int Y)> l) => aus.Add($"{art} {string.Join(' ', l.Select(p => $"{p.X} {p.Y}"))}");
        foreach (var t in h.Plan.Terminals) Linie("terminal", t.Rand);
        foreach (var k in h.Plan.Koerper) Linie($"koerper{(k.Art == Werkart.Strasse && k.Nr >= 0 && h.Plan.Netz.Strassen[k.Nr].Fahrweg > 0 ? "Fahrweg" : k.Art)}", k.Ecken);
        foreach (var k in h.Plan.Kais) Linie("kai", [k.Von, k.Bis]);
        foreach (var x in h.Plan.Netz.Spuren) Linie(x.Neben != null ? "neben" : x.Strasse >= 0 ? "strecke" : x.Wende ? "wende" : "kreuzung", Enumerable.Range(0, x.Linie.Punkte).Select(x.Linie.Punkt));
        if (stunden > 0) foreach (var f in h.Verkehr.Fahrzeuge) Console.WriteLine($"Fahrzeug {f.Id} Art {f.Art}: {f.Aufgabe}, {f.Grund} {f.WartetAuf}, Lager {f.Block}, Spuren {string.Join(' ', f.Spuren.Select(x => $"{x} ({h.Plan.Netz.Spuren[x].Name})"))}, Stelle {f.Stelle}, Tempo {f.Tempo}");
        foreach (var f in h.Verkehr.Fahrzeuge) Linie("fahrzeug", [h.Plan.Netz.Spuren[f.Spuren[0]].Linie.Ort(f.Stelle)]);
        File.WriteAllLines(ziel, aus);
        return 0;
    }
}
