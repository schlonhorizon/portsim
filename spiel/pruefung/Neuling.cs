using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Portsim.Simulation;

namespace Portsim.Pruefung;

/// <summary>
/// Baut viele Häfen wie jemand, der keine Abstände kennt: ein Kai mit Platz für ein oder zwei Schiffe, dahinter eine Fläche, dann Krane, Lager und eine Straße irgendwohin.
/// Wird etwas abgelehnt, versucht er es ein Stück weiter noch einmal. Danach muss das erste Schiff gelöscht werden und der Hafen eine Weile weiterlaufen, ohne dass sich der Verkehr festfährt.
/// </summary>
internal static class Neuling
{
    internal static IEnumerable<(string, bool, string)> Baue(int von, int zahl, bool genau = false)
    {
        int gut = 0, versuche = 0, staus = 0;
        double laengste = 0;
        var gruende = new Dictionary<string, int>();
        for (int nr = von; nr < von + zahl; nr++)
        {
            var w = new Random(nr * 7919);
            double W(double a, double b) => a + w.NextDouble() * (b - a);
            bool kies = nr % 3 == 0;
            var s = new Bauprobe.Spieler(Programm.Wiese(), (60_000 + w.Next(0, 80_000), 880_000), (400_000, 880_000 + w.Next(0, 90_000)));
            double breit = W(0, 1) < 0.6 ? W(100, 125) : W(215, 260), tief = W(130, 190);
            var gesagt = new List<string>();
            bool Los(string was, Func<string> tu)
            {
                for (int i = 0; i < 8; i++)
                {
                    versuche++;
                    string grund = tu();
                    if (grund == "") return true;
                    gesagt.Add($"{was}: {grund}");
                    gruende[$"{was}: {grund}"] = gruende.GetValueOrDefault($"{was}: {grund}") + 1;
                }
                return false;
            }
            string Flaeche(Werkart art, (int X, int Y) a, (int X, int Y) b)
            {
                var uhr = Stopwatch.StartNew();
                string erster = "Hier ist kein Terminal.";
                var lagen = Flaechen.Lagen(s.Welt.Hafen!.Plan, art, a, b, 3);
                if (lagen.Count > 0)
                {
                    var (wahl, antwort, mangel) = Flaechen.Waehle(s.Welt.Hafen!.Plan, lagen.Count, i => s.Welt.Probiere(art, lagen[i].Zahlen));
                    erster = antwort.Grund;
                    if (genau) Console.WriteLine($"   {nr} Lage {wahl} von {lagen.Count}: {erster}{mangel}");
                    if (mangel != "") gruende["MANGEL " + mangel] = gruende.GetValueOrDefault("MANGEL " + mangel) + 1;
                    // Der Hinweis steht beim Aufziehen an der Maus. Er versucht es dann mit einem anderen Rechteck
                    if (wahl >= 0) erster = mangel != "" ? mangel : s.Gib(BefehlArt.Bauen, (int)art, lagen[wahl].Zahlen);
                }
                laengste = Math.Max(laengste, uhr.Elapsed.TotalMilliseconds);
                return erster;
            }
            var schritte = new List<Func<bool>>
            {
                () => Los("Kai", () =>
                {
                    // Ob ein Schiff hinkommt, steht schon beim Ziehen da. Sonst fängt er ein Stück weiter an
                    var kai = s.Welt.Probiere(Werkart.Kaimauer, [s.P(0, 0).X, s.P(0, 0).Y, s.P(breit, 0).X, s.P(breit, 0).Y]);
                    if (kai.Plan == null || kai.Plan.OhneAnlauf[^1])
                    {
                        s = new Bauprobe.Spieler(Programm.Wiese(), (60_000 + w.Next(0, 160_000), 880_000), (460_000, 880_000 + w.Next(0, 90_000)));
                        return kai.Grund.Length > 0 ? kai.Grund : "Hierher kommt kein Schiff.";
                    }
                    return s.Baue(Werkart.Kaimauer, [s.P(0, 0), s.P(breit, 0)]);
                }),
                () => Los("Terminal", () =>
                {
                    // Beim Ziehen steht dabei, wie viel Tiefe für ein Lager noch fehlt
                    int[] rand = [.. new[] { s.P(0, 0), s.P(breit, 0), s.P(breit, tief), s.P(0, tief) }.SelectMany(p => new[] { p.X, p.Y })];
                    if (!kies && s.Welt.Probiere(Werkart.Terminal, rand).Plan is { } plan) tief += Flaechen.FehltFuerLager(plan, 0);
                    return s.Baue(Werkart.Terminal, [s.P(0, 0), s.P(breit, 0), s.P(breit, tief), s.P(0, tief)]);
                }),
                () => Los("Kran", () => s.Baue(Werkart.Kran, [s.P(W(10, breit - 10), 0)], kies ? 1 : 0)),
            };
            bool Lager() => Los("Lager", () => Flaeche(Werkart.Containerlager, s.P(W(5, breit * 0.5), W(25, tief * 0.6)), s.P(W(breit * 0.55, breit - 2), W(tief * 0.7, tief - 2))));
            bool Halde() => Los("Halde", () => Flaeche(Werkart.Halde, s.P(W(5, breit * 0.4), W(22, 40)), s.P(W(breit * 0.6, breit - 2), W(70, 100))));
            bool Strasse() => Los("Straße", () =>
            {
                var ziel = s.P(W(8, breit - 8), W(0, 1) switch { < 0.3 => tief, < 0.6 => W(tief * 0.5, tief), _ => W(3, tief * 0.6) });
                (int X, int Y) von = (ziel.X + w.Next(-20_000, 20_000), 1_300_000);
                // Reicht der Platz am Ende nicht, steht das beim Ziehen an der Maus
                if (s.Welt.Probiere(Werkart.Strasse, [von.X, von.Y, ziel.X, ziel.Y, 0, 0, 0, 0]) is { Plan: { } plan } v && Flaechen.Strassenende(plan, v.Nr) is { Length: > 0 } hinweis) return hinweis;
                return s.Strasse(von, ziel);
            });
            bool Tor() => Los("Tor", () =>
            {
                var letzte = s.Welt.Werke.Last(b => b is { Art: Werkart.Strasse, Fest: false });
                double wo = W(0.15, 0.6);
                return s.Baue(Werkart.Tor, [((int)(letzte.Punkt(0).X * (1 - wo) + letzte.Punkt(1).X * wo), (int)(letzte.Punkt(0).Y * (1 - wo) + letzte.Punkt(1).Y * wo))]);
            });
            // Die Reihenfolge ist frei, nur das Tor braucht eine Straße
            bool frueh = W(0, 1) < 0.4;
            if (frueh) schritte.AddRange([Strasse, Tor]);
            if (kies) { if (W(0, 1) < 0.5) schritte.Add(Halde); }
            else
            {
                int terminal() => s.Welt.Werke.First(b => b.Art == Werkart.Terminal).Nr;
                schritte.Add(() => Los("Zugmaschine", () => s.Gib(BefehlArt.Kaufen, terminal(), [(int)Werkart.Zugmaschine])));
                schritte.Add(() => Los("Zugmaschine", () => s.Gib(BefehlArt.Kaufen, terminal(), [(int)Werkart.Zugmaschine])));
                schritte.Add(Lager);
                schritte.Add(() => Los("Reach Stacker", () => s.Gib(BefehlArt.Kaufen, terminal(), [(int)Werkart.Stapler])));
            }
            if (!frueh) schritte.AddRange([Strasse, Tor]);
            string ende = "";
            foreach (var tu in schritte) if (!tu()) { ende = gesagt[^1]; break; }
            int takte = 0;
            if (ende == "")
            {
                if (s.Welt.Hafen!.WasFehlt(0) is { Length: > 0 } fehlt) ende = fehlt;
                else
                {
                    while (takte < 36 * 7200 && s.Welt.Hafen!.Abgefertigt == 0) { Programm.Schritt(s.Welt); takte++; }
                    if (s.Welt.Hafen!.Abgefertigt == 0) ende = "Kein Schiff gelöscht";
                    else if (Weiter(s.Welt) is { } stau) (ende, staus) = (stau, staus + 1);
                }
            }
            if (ende == "") gut++;
            else if (ende.StartsWith("Stau")) { gut++; Console.WriteLine($"       Hafen {nr}{(kies ? " (Kies)" : "")}: {ende}"); }
            else
            {
                Console.WriteLine($"       Hafen {nr}{(kies ? " (Kies)" : "")}, Kai {breit:0} m, {tief:0} m tief: {ende}");
                gruende["ENDE " + ende] = gruende.GetValueOrDefault("ENDE " + ende) + 1;
            }
            if (genau) foreach (var b in s.Welt.Werke) if (!b.Fest) Console.WriteLine($"{b.Art} {string.Join(' ', b.Art == Werkart.Containerlager ? b.Zahlen.Take(7) : b.Zahlen)}");
        }
        foreach (var (g, n) in gruende.OrderByDescending(g => g.Value).Take(25)) Console.WriteLine($"       {n} × {g}");
        yield return ("Ohne Vorwissen gebaut: In jedem Hafen wird das erste Schiff gelöscht", gut == zahl, $"{gut} von {zahl}, {versuche / (double)zahl:0.0} Versuche je Hafen, längste Suche nach einer Lage {laengste:0} ms");
        yield return ($"Ohne Vorwissen gebaut: Danach läuft der Hafen {Tage} Tage, ohne dass sich jemand festfährt", staus == 0, $"{zahl - staus} von {zahl}");
    }

    private const int Tage = 5;

    /// <summary>Lässt den Hafen weiterlaufen. Null, wenn dabei niemand zwei Stunden lang im Verkehr festsitzt und auch am Ende noch Schiffe abgefertigt werden.</summary>
    private static string? Weiter(Welt welt)
    {
        long vorher = 0;
        for (int takt = 0; takt < Tage * 24 * 7200; takt++)
        {
            welt.Schritt();
            if (takt == (Tage - 2) * 24 * 7200) vorher = welt.Hafen!.Abgefertigt;
            if (takt % 600 != 0) continue;
            foreach (var f in welt.Hafen!.Verkehr.Fahrzeuge)
                if (f.Seit > 0 && f.Grund is Grund.KeinPlatzDahinter or Grund.KreuzungBesetzt or Grund.Vorfahrt or Grund.Wartering && welt.Uhr.Takt - f.Seit > 2 * 7200)
                    return $"Stau nach {takt / 7200} h: {f.Aufgabe} steht seit 2 h, {f.Grund}, {welt.Hafen.Verkehr.Fahrzeuge.Count} Fahrzeuge";
        }
        return welt.Hafen!.Abgefertigt > vorher ? null : $"Stau: In den letzten zwei Tagen kein Schiff fertig, {welt.Hafen.Verkehr.Fahrzeuge.Count} Fahrzeuge";
    }
}
