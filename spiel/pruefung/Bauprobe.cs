using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Portsim.Simulation;

namespace Portsim.Pruefung;

/// <summary>Baut wie ein Spieler, auch wie ein ungeschickter und ein böswilliger. Alles läuft über Befehle.</summary>
internal static class Bauprobe
{
    private const int Stunde = 3_600_000 / Uhr.TaktMs;

    /// <summary>Gibt Baubefehle und merkt sich, was daraus wurde. Punkte dürfen in einem gedrehten Koordinatenkreuz stehen.</summary>
    internal sealed class Spieler
    {
        public readonly Welt Welt;
        public readonly List<string> Abgelehnt = [];
        public double Laengster;
        private readonly (int X, int Y) _null;
        private readonly Achse _achse;
        private Rueckmeldung _letzte;

        public Spieler(Welt welt, (int X, int Y) null_ = default, (int X, int Y)? richtung = null)
        {
            Welt = welt;
            _null = null_;
            _achse = richtung is { } r ? Achse.Von(null_, r) : Achse.Osten;
            welt.Gemeldet += r => _letzte = r;
        }

        public (int X, int Y) P(double laengs, double quer) => _achse.Ab(_null, (long)(laengs * 1000), (long)(quer * 1000));

        /// <summary>Führt einen Befehl sofort aus und gibt den Grund zurück, wenn es nicht geht.</summary>
        public string Gib(BefehlArt art, int wert = 0, int[]? zahlen = null, string text = "")
        {
            Welt.Gib(new Befehl(art, wert, text, zahlen: zahlen));
            var uhr = Stopwatch.StartNew();
            Welt.FuehreAus();
            Laengster = Math.Max(Laengster, uhr.Elapsed.TotalMilliseconds);
            if (!_letzte.Geklappt) Abgelehnt.Add($"{art} {(art == BefehlArt.Bauen ? $"{(Werkart)wert} {string.Join(' ', zahlen ?? [])}" : wert)}: {_letzte.Grund}");
            return _letzte.Grund;
        }

        public string Baue(Werkart art, (int X, int Y)[] punkte, params int[] dazu) => Gib(BefehlArt.Bauen, (int)art, [.. punkte.SelectMany(p => new[] { p.X, p.Y }), .. dazu]);
        public string Strasse((int, int) a, (int, int) b, bool einbahn = false) => Baue(Werkart.Strasse, [a, b], einbahn ? 1 : 0, 0, 0, 0);
        public int Letztes => Welt.Werke[^1].Nr;
        public int Nr(string name) => Welt.Werke.First(w => w.Name == name).Nr;
    }

    /// <summary>
    /// Ein vollständiger Hafen, um gut 13 Grad gedreht: schräger Kai mit Containerkran und Greiferkran, Ringstraße mit zwei Blöcken, eigenes Kiesgelände, zwei Tore.
    /// </summary>
    internal static Spieler Schraeg(Welt welt)
    {
        var s = new Spieler(welt, (60_000, 880_000), (400_000, 960_000));
        s.Baue(Werkart.Kaimauer, [s.P(0, 0), s.P(349, 0)]);
        s.Baue(Werkart.Terminal, [s.P(0, 0), s.P(349, 0), s.P(349, 150), s.P(0, 150)]);
        s.Strasse(s.P(20, 32), s.P(330, 32), true);
        s.Strasse(s.P(330, 32), s.P(330, 100), true);
        s.Strasse(s.P(330, 100), s.P(20, 100), true);
        s.Strasse(s.P(20, 100), s.P(20, 32), true);
        s.Strasse(s.P(330, 100), (400_000, 1_300_000));
        s.Baue(Werkart.Kran, [s.P(100, 0)], 0);
        s.Baue(Werkart.Kran, [s.P(230, 0)], 0);
        s.Baue(Werkart.Containerlager, [s.P(60, 100), s.P(290, 100)], 1, 3);
        s.Baue(Werkart.Containerlager, [s.P(60, 100), s.P(290, 100)], -1, 3);
        s.Baue(Werkart.Abstellplatz, [s.P(60, 32), s.P(170, 32)], 1);
        for (int i = 0; i < 4; i++) s.Baue(Werkart.Zugmaschine, [s.P(100 + 5 * i, 40)]);
        s.Baue(Werkart.Stapler, [s.P(100, 115)]);
        s.Baue(Werkart.Stapler, [s.P(200, 85)]);
        s.Baue(Werkart.Tor, [(383_000, 1_200_000)]);
        s.Baue(Werkart.Licht, [s.P(310, 60)], 0);
        return s;
    }
    // ------------------------------------------------------------- schlimme Formen

    /// <summary>Formen, die niemand mit Absicht baut. Ob sie gehen oder nicht, ist hier egal: Das Spiel darf nur nicht aus dem Tritt kommen.</summary>
    private static IEnumerable<(Werkart, int[])> SchlimmeFormen()
    {
        const int m = 1_000;
        int[][] laengen = [[], [0], [0, 0], [1, 2, 3], [int.MinValue, int.MinValue], [int.MaxValue, int.MaxValue, 0], [0, 0, 0, 0], new int[5], new int[6], new int[7], new int[8], new int[12], new int[81], new int[200]];
        foreach (var art in Enum.GetValues<Werkart>().Append((Werkart)0).Append((Werkart)99))
        {
            foreach (var z in laengen) yield return (art, z);
            foreach (int wert in new[] { int.MinValue, int.MaxValue, -1, 1, 4_000 * m, 1_100 * m })
                foreach (int n in new[] { 2, 3, 4, 5, 6, 7, 8, 12 }) yield return (art, Enumerable.Repeat(wert, n).ToArray());
        }
        int[] S(params int[] p) => [p[0] * m, p[1] * m, p[2] * m, p[3] * m, 0, 0, 0, 0, .. p.Skip(4).Select(x => x * m)];
        // Straßen: ohne Länge, übereinander, haarscharf daneben, spitz, ins Wasser, quer über alles, als Schleife
        foreach (int[] p in new int[][] { [600, 1250, 600, 1250], [600, 1250, 601, 1250], [1155, 1300, 1155, 1114], [1156, 1300, 1156, 1114], [1155, 1114, 1155, 1300], [1155, 1300, 1190, 1114], [1155, 1300, 1300, 1290], [500, 1299, 900, 1299], [500, 1290, 900, 1310],
            [600, 1250, 600, 500], [0, 0, 2000, 2000], [2000, 0, 0, 2000], [-500, 1400, 2500, 1401], [600, 1250, -900, 1250], [600, 1400, 600, 1400, 900, 1700, 300, 1700], [600, 1400, 700, 1400, 1500, 1900, -200, 1900], [600, 1400, 610, 1400, 640, 1450, 580, 1450], [700, 1400, 900, 1400, 700, 1400, 900, 1400], [700, 1400, 900, 1400, 900, 1400, 700, 1400] })
            yield return (Werkart.Strasse, S(p));
        // Flächen: Schleife, Stern, Strich, doppelte Ecken, Kamm, nadelspitz, über der ganzen Karte, falsch herum
        int[] F(params int[] p) => p.Select(x => x * m).ToArray();
        yield return (Werkart.Terminal, F(500, 1400, 700, 1600, 700, 1400, 500, 1600));
        yield return (Werkart.Terminal, F(600, 1400, 660, 1580, 500, 1470, 700, 1470, 540, 1580));
        yield return (Werkart.Terminal, F(500, 1400, 700, 1400, 600, 1400));
        yield return (Werkart.Terminal, F(500, 1400, 700, 1400, 700, 1400, 700, 1600, 500, 1600, 500, 1400));
        yield return (Werkart.Terminal, F(500, 1400, 900, 1400, 900, 1600, 860, 1600, 860, 1410, 820, 1410, 820, 1600, 780, 1600, 780, 1410, 740, 1410, 740, 1600, 500, 1600));
        yield return (Werkart.Terminal, F(500, 1400, 1500, 1401, 500, 1402));
        yield return (Werkart.Terminal, F(0, 0, 2000, 0, 2000, 2000, 0, 2000));
        yield return (Werkart.Terminal, F(0, 1400, 2000, 1400, 2000, 2000, 0, 2000));
        yield return (Werkart.Terminal, F(500, 1600, 700, 1600, 700, 1400, 500, 1400));
        yield return (Werkart.Terminal, F(950, 870, 1310, 870, 1310, 1124, 950, 1124));
        // Kaimauern: auf Land, mitten im Wasser, mit dem Wasser auf der falschen Seite, über die alte
        foreach (int[] p in new int[][] { [500, 1500, 900, 1500], [500, 300, 900, 300], [900, 870, 500, 870], [900, 870, 1500, 871], [600, 1100, 1000, 860], [0, 880, 2000, 880], [500, 1000, 500, 1600], [500, 1600, 500, 700], [300, 900, 420, 1000] })
            yield return (Werkart.Kaimauer, F(p));
        foreach (int l in new[] { -5, 0, 1, 5, 6, int.MaxValue / 4 / m })
            foreach (int seite in new[] { -1, 0, 1, 2 })
            {
                yield return (Werkart.Containerlager, [1_250 * m, 1_060 * m, 1_010 * m, 1_060 * m, seite, 3, l]);
                yield return (Werkart.Containerlager, [1_250 * m, 1_060 * m, 1_010 * m, 1_060 * m, seite, l]);
                yield return (Werkart.Containerlager, [1_010 * m, 1_300 * m, 1_110 * m, 1_300 * m, seite, l]);
                yield return (Werkart.Halde, [1_354 * m, 1_114 * m, 1_426 * m, 1_114 * m, seite, l * m]);
                yield return (Werkart.Halde, [1_270 * m, 1_000 * m, 1_270 * m, 1_056 * m, seite, 40 * m]);
            }
        foreach (int seite in new[] { -1, 1 })
        {
            yield return (Werkart.Abstellplatz, [1_155 * m, 1_290 * m, 1_155 * m, 1_120 * m, seite]);
            yield return (Werkart.Abstellplatz, [1_010 * m, 950 * m, 1_140 * m, 950 * m, seite]);
            yield return (Werkart.Abstellplatz, [500 * m, 1_300 * m, 1_100 * m, 1_300 * m, seite]);
        }
        foreach (int n in new[] { -3, 0, 1, 40, 41, int.MaxValue }) yield return (Werkart.Stellplaetze, [1_015_500, 950 * m, 1_015_500, 902 * m, 4_500, 0, n]);
        for (int x = 940; x <= 1_500; x += 20)
            foreach (int greifer in new[] { 0, 1, 7 }) yield return (Werkart.Kran, [x * m, 870 * m, greifer]);
        for (int y = 1_100; y <= 1_310; y += 7) yield return (Werkart.Tor, [1_155 * m, y * m]);
        for (int x = 960; x < 1_500; x += 45)
            for (int y = 875; y < 1_310; y += 23)
                foreach (var art in new[] { Werkart.Zugmaschine, Werkart.Stapler, Werkart.Gebaeude }) yield return (art, [x * m, y * m]);
        for (int x = 960; x < 1_500; x += 67) yield return (Werkart.Licht, [x * m, 1_060 * m, x % 2]);
    }

    private static bool GleicheWerke(IReadOnlyList<Bauwerk> a, IReadOnlyList<Bauwerk> b) => a.Count == b.Count && a.Zip(b).All(p => p.First.Gleich(p.Second));

    public static List<(string, bool, string)> Formen()
    {
        int gingen = 0, nicht = 0;
        string bruch = "", veraendert = "", vorschau = "", zurueck = "", ohneGrund = "";
        foreach (bool wiese in new[] { false, true })
        {
            var welt = wiese ? Programm.Wiese() : Programm.Neu();
            for (int i = 0; i < 2 * Stunde; i++) Programm.Schritt(welt);
            var s = new Spieler(welt);
            foreach (var (art, zahlen) in SchlimmeFormen())
            {
                string was = $"{art} [{string.Join(", ", zahlen.Take(12))}]";
                try
                {
                    var werke = welt.Werke;
                    ulong vorher = welt.Pruefe().Gesamt;
                    var probe = welt.Probiere(art, zahlen);
                    string grund = s.Gib(BefehlArt.Bauen, (int)art, zahlen);
                    if (probe.Grund != grund && vorschau == "") vorschau = $"{was}: „{probe.Grund}“ gegen „{grund}“";
                    if (grund.Length > 0)
                    {
                        nicht++;
                        if (welt.Pruefe().Gesamt != vorher && veraendert == "") veraendert = was;
                        if (!grund.EndsWith('.') && ohneGrund == "") ohneGrund = was;
                        continue;
                    }
                    gingen++;
                    for (int i = 0; i < 3; i++) Programm.Schritt(welt);
                    string weg = s.Gib(BefehlArt.Rueckgaengig);
                    for (int i = 0; i < 400 && welt.Werke.Count != werke.Count; i++) Programm.Schritt(welt);
                    if ((weg.Length > 0 || !GleicheWerke(werke, welt.Werke)) && zurueck == "") zurueck = $"{was}: {weg}";
                    if (weg.Length > 0 || !GleicheWerke(werke, welt.Werke)) { bruch = $"{was}: bleibt stehen"; break; }
                }
                catch (Exception e) { bruch = $"{was}: {e.GetType().Name} {e.Message} {e.StackTrace?.Split('\n').FirstOrDefault()?.Trim()}"; break; }
            }
        }
        return
        [
            ("Schlimme Formen bringen das Spiel nicht aus dem Tritt", bruch == "" && gingen > 20 && nicht > 200, bruch == "" ? $"{nicht} abgelehnt, {gingen} gebaut" : bruch),
            ("Was abgelehnt wird, ändert nichts", veraendert == "", veraendert),
            ("Die Ablehnung nennt einen Grund", ohneGrund == "", ohneGrund),
            ("Die Vorschau sagt dasselbe wie der Befehl", vorschau == "", vorschau),
            ("Rückgängig stellt den alten Zustand her", zurueck == "", zurueck),
        ];
    }

    // -------------------------------------------------------------- wilder Umbau

    /// <summary>Baut zufällig in den laufenden Hafen hinein, reißt ab, überlegt es sich anders und lädt zwischendurch. Danach muss jede Kiste noch da sein.</summary>
    private static (SortedDictionary<string, string> Fehler, int Gebaut, int Abgelehnt, Welt Welt) Wild(uint startwert, int stunden)
    {
        var welt = startwert % 2 == 0 ? Programm.Neu() : Programm.Wiese();
        var s = startwert % 2 == 0 ? new Spieler(welt) : Schraeg(welt);
        var fehler = new SortedDictionary<string, string>();
        uint w = startwert * 7919 + 1;
        int Wuerfel(int n) { w = w * 1664525 + 1013904223; return (int)((w >> 8) % (uint)n); }
        int Mal(int n) => (Wuerfel(2 * n + 1) - n) * 1_000;
        string letzter = "";
        void Fehler(string was, string genau) => fehler.TryAdd(was, $"Startwert {startwert}, Takt {welt.Uhr.Takt}, nach {letzter}: {genau}");
        int gebaut = 0, abgelehnt = 0;
        while (welt.Uhr.Takt < stunden * Stunde)
        {
            try
            {
                if (Wuerfel(150) == 0)
                {
                    var werke = welt.Werke;
                    var eins = werke[Wuerfel(werke.Count)];
                    var arten = Enum.GetValues<Werkart>();
                    var (art, wert, zahlen) = (BefehlArt.Bauen, 0, (int[]?)null);
                    int fall = Wuerfel(12);
                    if (fall < 6)
                    {
                        // Ein vorhandenes Bauwerk versetzt noch einmal, oder etwas, das an einer Straße klebt
                        var wo = arten[Wuerfel(arten.Length)];
                        var strassen = werke.Where(x => x.Art == Werkart.Strasse && !x.Fest).ToArray();
                        var (a, b) = strassen.Length > 0 ? (strassen[Wuerfel(strassen.Length)].Punkt(0), strassen[Wuerfel(strassen.Length)].Punkt(1)) : ((900_000, 1_200_000), (900_000, 1_400_000));
                        if (fall < 2) (wert, zahlen) = ((int)eins.Art, eins.Zahlen.Take(eins.Art == Werkart.Containerlager ? 7 : eins.Zahlen.Length).Select((z, i) => z + (Math.Abs(z) > 10_000 ? Mal(fall == 0 ? 8 : 80) : 0)).ToArray());
                        else if (fall < 4) (wert, zahlen) = ((int)Werkart.Strasse, [a.Item1, a.Item2, b.Item1 + Mal(60), b.Item2 + Mal(60), Wuerfel(2), 0, 0, 0]);
                        else
                        {
                            var str = strassen.Length > 0 ? strassen[Wuerfel(strassen.Length)] : null; // ohne Straße an der gedachten entlang
                            ((int X, int Y) p, (int X, int Y) q) = str != null ? (str.Punkt(0), str.Punkt(1)) : (a, b);
                            (int, int) Bei(int proz) => ((int)(p.X + (long)(q.X - p.X) * proz / 100), (int)(p.Y + (long)(q.Y - p.Y) * proz / 100));
                            var ((ax, ay), (bx, by)) = (Bei(Wuerfel(50)), Bei(50 + Wuerfel(50)));
                            int seite = Wuerfel(2) * 2 - 1;
                            (wert, zahlen) = wo switch
                            {
                                Werkart.Containerlager => ((int)wo, [ax, ay, bx, by, seite, 1 + Wuerfel(5), 2 + 2 * Math.Max(0, Wuerfel(8) - 3)]),
                                Werkart.Halde => ((int)wo, [ax, ay, bx, by, seite, 25_000 + Wuerfel(30_000)]),
                                Werkart.Abstellplatz => ((int)wo, [ax, ay, bx, by, seite]),
                                Werkart.Strasse => ((int)wo, [ax, ay, ax + Mal(200), ay + Mal(200), Wuerfel(2), 0, 0, 0]),
                                Werkart.Licht or Werkart.Kran => ((int)wo, [ax + Mal(30), ay + Mal(30), Wuerfel(2)]),
                                _ => ((int)wo, (int[])new[] { ax + (wo == Werkart.Tor ? 0 : Mal(20)), ay + (wo == Werkart.Tor ? 0 : Mal(20)) }),
                            };
                        }
                    }
                    else if (fall < 8)
                    {
                        (art, wert) = (BefehlArt.Abreissen, eins.Nr);
                        // Bei Straßen meist nur ein Abschnitt
                        if (eins.Art == Werkart.Strasse && Wuerfel(4) != 0) zahlen = [(eins.Zahlen[0] + eins.Zahlen[2]) / 2 + Mal(80), (eins.Zahlen[1] + eins.Zahlen[3]) / 2 + Mal(80)];
                    }
                    else if (fall < 10) (art, wert) = (BefehlArt.Behalten, werke.FirstOrDefault(x => x.Abriss)?.Nr ?? 0);
                    else art = BefehlArt.Rueckgaengig;
                    letzter = $"{art} {(art == BefehlArt.Bauen ? $"{(Werkart)wert} [{string.Join(", ", zahlen!)}]" : wert == 0 ? "" : $"{eins.Art} {wert}")}";
                    if (s.Gib(art, wert, zahlen) == "")
                    {
                        gebaut++;
                        if (Hafenpruefung.Knick(welt.Hafen!.Plan.Netz) is { } knick) Fehler("Kein Weg knickt spitz um", knick);
                    }
                }
                Programm.Schritt(welt);
            }
            catch (Exception e) when (e is not OutOfMemoryException) { Fehler("Die Simulation bricht ab", $"{e.GetType().Name} {e.Message} {string.Join(" ", e.StackTrace?.Split('\n').Take(3).Select(z => z.Trim()) ?? [])}"); break; }
            if (welt.Uhr.Takt % 5 != 0) continue;
            var h = welt.Hafen!;
            Hafenpruefung.Bestand(h, Fehler);
            Hafenpruefung.Mengen(h, Fehler);
            Hafenpruefung.Schiffsabstand(h, Fehler);
            Hafenpruefung.Strasse(h.Verkehr, Fehler);
            Hafenpruefung.Stapler(h, Fehler);
            if (welt.Uhr.Takt % (5 * Stunde) == 0) welt.Gemeldet = null;
            if (welt.Uhr.Takt % (5 * Stunde) != 0) continue;
            ulong soll = welt.Pruefe().Gesamt;
            var geladen = Programm.DurchDieDatei(welt, startwert % 2 == 0 ? Programm.Neu : Programm.Wiese);
            if (geladen.Pruefe().Gesamt != soll) Fehler("Geladen ist gleich gespeichert", "anderer Zustand");
            abgelehnt += s.Abgelehnt.Count;
            s = new Spieler(welt = geladen);
        }
        return (fehler, gebaut, abgelehnt + s.Abgelehnt.Count, welt);
    }

    /// <summary>Wer wo steht und worauf er wartet. Hilft, wenn eine Prüfung einen Stau meldet.</summary>
    internal static string Lage(Welt welt)
    {
        var h = welt.Hafen!;
        var zeilen = new List<string> { $"Takt {welt.Uhr.Takt}" };
        foreach (var w in welt.Werke) zeilen.Add($"{w.Nr} {w.Name}{(w.Abriss ? " (Abriss)" : "")}");
        foreach (var k in h.Krane) zeilen.Add($"Kran {k.Nr} {k.Phase} {k.Grund} Container {k.Container}: {h.WasFehlt(k.Nr)}");
        foreach (var s in h.Schiffe) zeilen.Add($"Schiff {s.Id} {s.Phase} {s.Grund} Platz {s.Platz} Stelle {s.Stelle} an Bord {s.Ladung.Count}");
        foreach (var t in h.Stapler) zeilen.Add($"Stapler {t.Nr} {t.Phase} {t.Grund} auf {t.WartetAuf} Block {t.Block} bei {t.Von.X}");
        foreach (var f in h.Verkehr.Fahrzeuge.OrderByDescending(f => f.Seit == 0 ? 0 : welt.Uhr.Takt - f.Seit).Take(44))
        {
            var c = h.FindeContainer(f.Container != 0 ? f.Container : Hafen.Bestellt(f));
            zeilen.Add($"{f.Id} {f.Aufgabe} {f.Grund} auf {f.WartetAuf} Block {f.Block} steht {(f.Seit == 0 ? 0 : welt.Uhr.Takt - f.Seit)} Spur {string.Join(",", f.Spuren.Select(x => $"{x}:{h.Plan.Netz.Spuren[x].Name.Art}/{h.Plan.Netz.Spuren[x].Name.A}/{h.Plan.Netz.Spuren[x].Name.B}"))} bei {f.Stelle / 1000} nach {f.Ziel}, Container {c?.Id} {c?.Ort} {c?.Halter} {c?.Bucht}/{c?.Reihe}/{c?.Lage}");
        }
        for (int b = 0; b < h.Plan.Bloecke.Length; b++)
            zeilen.Add($"Block {b}: " + string.Join(" ", Enumerable.Range(0, h.Plan.Bloecke[b].Buchten).Select(i => string.Concat(Enumerable.Range(0, 2).Select(r => Enumerable.Range(0, h.Plan.Bloecke[b].Lagen).Count(l => h.ImStapel(b, i, r, l) != 0))))));
        return string.Join("\n", zeilen);
    }

    /// <summary>Lässt laufen, bis die Bedingung gilt, und sieht dabei zu. Gibt die Spielstunden zurück, oder -1.</summary>
    private static double Bis(Welt welt, int stunden, Func<bool> fertig, Action<string, string> fehler)
    {
        for (int i = 0; i < stunden * Stunde; i++)
        {
            if (fertig()) return (double)i / Stunde;
            try { Programm.Schritt(welt); }
            catch (InvalidOperationException) { Console.WriteLine(Lage(welt)); throw; }
            if (i % 11 != 0) continue;
            Hafenpruefung.Bestand(welt.Hafen!, fehler);
            Hafenpruefung.Mengen(welt.Hafen!, fehler);
            Hafenpruefung.Strasse(welt.Hafen!.Verkehr, fehler);
        }
        return -1;
    }

    /// <summary>
    /// Der Ablauf, den Leon ausprobieren soll: auf leerer Fläche einen schrägen Hafen bauen, der läuft, ihn umbauen und am Ende alles wieder abreißen.
    /// </summary>
    public static List<(string, bool, string)> VonHand()
    {
        var aus = new List<(string, bool, string)>();
        var fehler = new SortedDictionary<string, string>();
        void Fehler(string was, string genau) => fehler.TryAdd(was, genau);

        var s = Schraeg(Programm.Wiese());
        var welt = s.Welt;
        string fehlt = string.Join(" ", Enumerable.Range(0, welt.Hafen!.Krane.Count).Select(welt.Hafen.WasFehlt)) + string.Join(" ", s.Abgelehnt);
        for (int i = 0; i < 48 * Stunde; i++) Programm.Schritt(welt);
        aus.Add(("Ein von Hand gebauter, schräger Hafen läuft", fehlt.Trim() == "" && welt.Hafen!.Ausgeliefert > 500 && welt.Hafen.Abgefertigt > 15, fehlt.Trim() == "" ? $"{welt.Hafen!.Ausgeliefert} Container abgeholt und {welt.Hafen.Abgefertigt} Schiffe in 2 Tagen" : fehlt));

        // Der zweite Kran geht, sobald sein Schiff fertig ist. Ein Block allein wäre für zwei zu wenig.
        int kran = s.Nr("Mobilkran 2");
        string weg = s.Gib(BefehlArt.Abreissen, kran);
        double kranWeg = Bis(welt, 24, () => welt.FindeWerk(kran) == null, Fehler);
        aus.Add(("Ein Kran verschwindet erst, wenn sein Schiff fertig ist", weg == "" && kranWeg >= 0, $"{weg} nach {kranWeg:0.0} h"));

        // Ein Block weniger: Er wird leer gefahren und verschwindet, der Betrieb geht weiter
        int block = s.Nr("Block A");
        long schiffe = welt.Hafen!.Abgefertigt;
        string grund = s.Gib(BefehlArt.Abreissen, block);
        double block1 = Bis(welt, 48, () => welt.FindeWerk(block) == null, Fehler);
        for (int i = 0; i < 24 * Stunde; i++) Programm.Schritt(welt);
        aus.Add(("Ein voller Block wird geleert und verschwindet dann", grund == "" && block1 > 0 && welt.Hafen!.Abgefertigt > schiffe + 3, $"{grund} nach {block1:0.0} h, danach {welt.Hafen!.Abgefertigt - schiffe} weitere Schiffe"));

        // Rückgängig holt ihn wieder, obwohl er schon weg ist
        grund = s.Gib(BefehlArt.Rueckgaengig);
        aus.Add(("Rückgängig stellt einen abgerissenen Block wieder hin", grund == "" && welt.FindeWerk(block) is { Abriss: false }, grund));

        // Das ganze Terminal: Alles kommt noch weg, dann ist nichts mehr da
        int terminal = welt.Werke.First(w => w.Art == Werkart.Terminal).Nr;
        grund = s.Gib(BefehlArt.Abreissen, terminal);
        double alles = Bis(welt, 72, () => welt.FindeWerk(terminal) == null, Fehler);
        var h = welt.Hafen!;
        aus.Add(("Ein ganzes Terminal im Betrieb wird geleert und verschwindet", grund == "" && alles > 0 && h.Angekommen == h.Ausgeliefert + h.Container.Count, $"{grund} nach {alles:0.0} h, {h.Angekommen} gebracht, {h.Ausgeliefert} abgeholt"));
        foreach (var w in welt.Werke.Where(w => !w.Fest).Reverse().ToArray()) if (welt.FindeWerk(w.Nr) is { Abriss: false }) grund += s.Gib(BefehlArt.Abreissen, w.Nr);
        double leer = Bis(welt, 48, () => welt.Werke.All(w => w.Fest) && h.Verkehr.Fahrzeuge.Count == 0, Fehler);
        aus.Add(("Am Ende ist die Fläche wieder leer", grund == "" && welt.Werke.All(w => w.Fest) && h.Schiffe.All(x => x.Phase == Schiffsphase.Einlauf && x.Platz < 0), $"{grund} {welt.Werke.Count} Bauwerke, {h.Schiffe.Count} Schiffe"));
        aus.Add(("Beim Abreißen verschwindet nichts und stößt nichts zusammen", fehler.Count == 0, string.Join("; ", fehler.Select(f => $"{f.Key}: {f.Value}"))));

        // Alles einzeln zurücknehmen
        s = Schraeg(Programm.Wiese());
        int schritte = 0;
        while (s.Welt.Rueckgaengig > 0 && s.Gib(BefehlArt.Rueckgaengig) == "") schritte++;
        aus.Add(("Schritt für Schritt zurück bis zur leeren Fläche", s.Welt.Rueckgaengig == 0 && s.Welt.Werke.Count == Programm.Wiese().Werke.Count, $"{schritte} Schritte"));
        return aus;
    }

    /// <summary>
    /// Derselbe schräge Hafen mit nur einem Lager, dafür zehn Reihen tief. Die Reach Stacker tragen Container zwischen den Gassen hin und her.
    /// </summary>
    public static List<(string, bool, string)> TiefesLager()
    {
        var aus = new List<(string, bool, string)>();
        var fehler = new SortedDictionary<string, string>();
        void Fehler(string was, string genau) => fehler.TryAdd(was, genau);
        long flach = 0;
        foreach (var (reihen, bis, geraete, nachbar) in new[] { (2, 290, 2, false), (10, 290, 4, false), (6, 155, 1, false), (6, 290, 2, true) })
        {
            var s = new Spieler(Programm.Wiese(), (60_000, 880_000), (400_000, 960_000));
            s.Baue(Werkart.Kaimauer, [s.P(0, 0), s.P(349, 0)]);
            s.Baue(Werkart.Terminal, [s.P(0, 0), s.P(349, 0), s.P(349, 240), s.P(0, 240)]);
            s.Strasse(s.P(20, 32), s.P(330, 32), true);
            s.Strasse(s.P(330, 32), s.P(330, 100), true);
            s.Strasse(s.P(330, 100), s.P(20, 100), true);
            s.Strasse(s.P(20, 100), s.P(20, 32), true);
            s.Strasse(s.P(330, 100), (430_000, 1_300_000));
            s.Baue(Werkart.Kran, [s.P(100, 0)], 0);
            if (nachbar) s.Baue(Werkart.Kran, [s.P(230, 0)], 0);
            s.Baue(Werkart.Containerlager, [s.P(60, 100), s.P(bis, 100)], 1, 3, reihen);
            if (nachbar) s.Baue(Werkart.Containerlager, [s.P(60, 100), s.P(290, 100)], -1, 3);
            s.Baue(Werkart.Abstellplatz, [s.P(60, 32), s.P(170, 32)], 1);
            for (int i = 0; i < 4; i++) s.Baue(Werkart.Zugmaschine, [s.P(100 + 5 * i, 40)]);
            for (int i = 0; i < geraete; i++) s.Baue(Werkart.Stapler, [s.P(i % 2 == 0 ? 95 : bis - 40, nachbar && i == 1 ? 86 : reihen == 2 || i % 4 < geraete / 2 ? 114 : 145)]);
            var oben = s.P(330, 100);
            s.Baue(Werkart.Tor, [((oben.X + 430_000 * 2) / 3, (oben.Y + 1_300_000 * 2) / 3)]);
            var welt = s.Welt;
            var h = welt.Hafen!;
            string fehlt = string.Concat(s.Abgelehnt.Concat(Enumerable.Range(0, h.Krane.Count).Select(h.WasFehlt)));
            int meiste = 0;
            long laengster = 0;
            for (int i = 0; i < 72 * Stunde && fehlt == ""; i++)
            {
                try { Programm.Schritt(welt); }
                catch (InvalidOperationException) { Console.WriteLine(Lage(welt)); throw; }
                if (i % 7 != 0) continue;
                h = welt.Hafen!;
                Hafenpruefung.Bestand(h, Fehler);
                Hafenpruefung.Stapler(h, Fehler);
                meiste = Math.Max(meiste, h.Container.Count(c => c.Ort == Ort.Lager && h.Plan.Bloecke[c.Halter].Tief > 0));
                foreach (var f in h.Verkehr.Fahrzeuge) if (f.Grund == Grund.AufStapler && f.Seit > 0 && welt.Uhr.Takt - f.Seit > laengster) laengster = welt.Uhr.Takt - f.Seit;
            }
            h = welt.Hafen!;
            int plaetze = h.Plan.Bloecke.Sum(b => b.Plaetze);
            // Der Maßstab ist derselbe Hafen mit einem flachen Lager. Mehr, als die Schiffe bringen, kann niemand abholen.
            if (reihen == 2) flach = h.Ausgeliefert;
            aus.Add(($"Ein Lager mit {reihen} Reihen läuft drei Tage", fehlt == "" && h.Ausgeliefert > 300 && h.Ausgeliefert * 100 >= flach * 95 && (reihen == 2 || nachbar || meiste > 20) && laengster * Uhr.TaktMs < 30 * 60_000,
                fehlt != "" ? fehlt : $"{plaetze} Plätze, {h.Ausgeliefert} abgeholt, {h.Abgefertigt} Schiffe, bis zu {meiste} Container in hinteren Gassen, {h.Umgestapelt} umgestapelt, längstes Warten {laengster * Uhr.TaktMs / 60_000.0:0.0} min"));
            if (fehlt != "") continue;
            if (laengster * Uhr.TaktMs >= 30 * 60_000 || h.Ausgeliefert * 100 < flach * 95) Console.WriteLine(Lage(welt));
            if (!nachbar) foreach (var k in welt.Werke.Where(w => w.Art == Werkart.Kran).ToArray()) s.Gib(BefehlArt.Abreissen, k.Nr);
            int lager = s.Nr("Block A");
            string grund = s.Gib(BefehlArt.Abreissen, lager);
            double weg = Bis(welt, 72, () => welt.FindeWerk(lager) == null, Fehler);
            if (weg <= 0) Console.WriteLine(Lage(welt));
            aus.Add(($"Das Lager mit {reihen} Reihen wird leer und verschwindet", grund == "" && weg > 0, $"{grund} nach {weg:0.0} h"));
        }
        aus.Add(("In tiefen Lagern verschwindet nichts, und die Reach Stacker halten Abstand", fehler.Count == 0, string.Join("; ", fehler.Select(f => $"{f.Key}: {f.Value}"))));
        return aus;
    }

    /// <summary>Kaimauern mit Ecken: welche gehen, und ob dahinter wirklich Land und davor wirklich Wasser ist.</summary>
    public static List<(string, bool, string)> Ecken()
    {
        var aus = new List<(string, bool, string)>();
        var p = new Spieler(Programm.Wiese(), (60_000, 880_000), (400_000, 960_000));
        int gerade = 0; // niedrigste Stelle hinter der Platte einer geraden Mauer, der Maßstab für die anderen
        foreach (var (was, geht, punkte) in new (string, bool, (double L, double Q)[])[]
        {
            ("ohne Ecken", true, [(0, 0), (349, 0)]),
            ("mit einem kleinen Vorsprung", true, [(0, 0), (120, 0), (132, -14), (180, -14), (192, 0), (349, 0)]),
            ("mit einer Nische", true, [(0, 0), (120, 0), (120, 14), (180, 14), (180, 0), (349, 0)]),
            ("mit leichten Knicken", true, [(0, 0), (110, 8), (230, 4), (349, -12)]),
            ("mit abgewinkelten Enden", true, [(-20, 25), (0, 0), (349, 0), (369, 25)]),
            ("nur 20 m lang", true, [(100, 0), (120, 0)]),
            ("mit einem Stück von 5 m", false, [(0, 0), (120, 0), (120, -5), (349, -5)]),
            ("mit einer Spitze", false, [(0, 0), (150, 0), (20, -30)]),
            ("die sich selbst kreuzt", false, [(0, 0), (150, 0), (150, 40), (100, 40), (100, -40)]),
        })
        {
            var s = new Spieler(Programm.Wiese(), (60_000, 880_000), (400_000, 960_000));
            string grund = s.Baue(Werkart.Kaimauer, [.. punkte.Select(q => ((int X, int Y))p.P(q.L, q.Q))]), schlecht = "";
            var plan = s.Welt.Hafen!.Plan;
            // Bis 14 m trägt die Platte der Mauer, dahinter muss das Gelände selbst tragen. Davor braucht es Wasser
            int land = int.MaxValue, wasser = int.MinValue, tief = int.MinValue;
            foreach (var k in plan.Kais)
                for (int x = 0; x <= k.Laenge; x += 1_000)
                    foreach (int quer in new[] { 14_000, 17_000, 25_000, -5_000, -20_000, -60_000 })
                    {
                        var (wx, wy) = k.Achse.Ab(k.Von, x, quer);
                        if (plan.Kais.Any(n => n != k && new Linie([n.Von, n.Bis]).Fuss(wx, wy).Abstand < Math.Min(14_000, Math.Abs(quer)))) continue; // gehört zum Nachbarstück
                        if (quer < 0 && Math.Min(x, k.Laenge - x) < 10_000) continue;
                        int hoch = s.Welt.Karte.Hoehe(wx, wy);
                        if (quer > 0) land = Math.Min(land, hoch);
                        else if (quer == -5_000) wasser = Math.Max(wasser, hoch);
                        else if (k.Laenge >= 60_000) tief = Math.Max(tief, hoch);
                    }
            if (gerade == 0) gerade = land;
            if (geht && (land < Math.Min(gerade, 3_500) - 300 || wasser > -1_000 || tief > -7_500 && tief != int.MinValue)) schlecht = "Falsche Höhe: ";
            if (geht) schlecht += $"Land ab {land / 1000.0:0.0} m" + (wasser == int.MinValue ? "" : $", Wasser an der Wand bis {wasser / 1000.0:0.0} m");
            aus.Add(($"Eine Kaimauer {was} {(geht ? "steht" : "wird abgelehnt")}", geht ? grund == "" && !schlecht.StartsWith("Falsch") : grund != "", (grund + " " + schlecht)[..Math.Min(300, (grund + " " + schlecht).Length)]));
        }
        return aus;
    }

    /// <summary>Freie Liegeplätze: Ein Kran löscht ein Schiff allein, drei zusammen sind schneller, und die Schiffe liegen nicht immer an derselben Stelle.</summary>
    public static List<(string, bool, string)> Freiliegen()
    {
        var aus = new List<(string, bool, string)>();
        var laeufe = new (string Name, double[] Krane, bool Ecken)[] { ("einem Kran", [130], false), ("zwei Kranen nebeneinander", [100, 172], false), ("drei Kranen an gerader Mauer", [86, 158, 302], false), ("zwei Kranen am Kai mit Ecken", [78, 280], true) };
        var berichte = new (string Fehlt, string Fehler, double Stunden, int Stellen, int Zugleich, int Schiffe, int Gemeinsam, long Weg)[laeufe.Length];
        System.Threading.Tasks.Parallel.For(0, laeufe.Length, nr =>
        {
            var s = new Spieler(Programm.Wiese(), (60_000, 880_000), (400_000, 960_000));
            Uferhafen(s, laeufe[nr].Ecken);
            foreach (double x in laeufe[nr].Krane) s.Baue(Werkart.Kran, [s.P(x, x > 173 && laeufe[nr].Ecken ? 10 : 0)], 0);
            for (int i = 0; i < 7; i++) s.Baue(Werkart.Zugmaschine, [s.P(100 + 5 * i, 55)]);
            foreach (var (x, y) in new[] { (95, 124), (240, 124), (95, 176), (240, 176), (95, 204), (240, 204), (95, 96), (150, 96) }) s.Baue(Werkart.Stapler, [s.P(x, y)]);
            var h = s.Welt.Hafen!;
            string fehlt = string.Join(" ", s.Abgelehnt.Concat(Enumerable.Range(0, h.Krane.Count).Select(h.WasFehlt)).Where(f => f != "")), fehler = "";
            void Fehler(string was, string genau) { if (!fehler.Contains(was)) fehler += $"{was}: {genau}; "; }
            var (stellen, seit) = (new HashSet<(int, int)>(), new Dictionary<int, long>());
            var dauer = new List<long>();
            int zugleich = 0, gemeinsam = 0;
            for (int i = 0; i < 72 * Stunde && fehlt == ""; i++)
            {
                try { Programm.Schritt(s.Welt); }
                catch (InvalidOperationException e) { Fehler("Abbruch", e.Message); lock (aus) Console.WriteLine(Lage(s.Welt)); break; }
                if (i % 5 != 0) continue;
                h = s.Welt.Hafen!;
                Hafenpruefung.Bestand(h, Fehler);
                Hafenpruefung.Schiffsabstand(h, Fehler);
                Krane(h, Fehler);
                foreach (var schiff in h.Schiffe)
                {
                    if (schiff.Phase == Schiffsphase.Loeschen) { stellen.Add((schiff.Platz, schiff.Liegt)); seit.TryAdd(schiff.Id, s.Welt.Uhr.Takt); if (h.Krane.Count(k => k.Schiff == schiff.Id) > 1) gemeinsam++; }
                    else if (schiff.Phase == Schiffsphase.Losmachen && seit.Remove(schiff.Id, out long ab)) dauer.Add(s.Welt.Uhr.Takt - ab);
                }
                zugleich = Math.Max(zugleich, h.Schiffe.Count(x => x.Phase == Schiffsphase.Loeschen));
            }
            berichte[nr] = (fehlt, fehler, dauer.Count < 3 ? 0 : dauer.Take(3).Average() / Stunde, stellen.Count, zugleich, (int)h.Abgefertigt, gemeinsam, h.Ausgeliefert);
            if (h.Abgefertigt < 5 && fehlt == "") lock (aus) Console.WriteLine(Lage(s.Welt));
        });
        for (int i = 0; i < laeufe.Length; i++)
        {
            var b = berichte[i];
            aus.Add(($"Ein Hafen mit {laeufe[i].Name} läuft drei Tage", b.Fehlt == "" && b.Fehler == "" && b.Schiffe >= 10, $"{b.Fehlt}{b.Fehler}{b.Schiffe} Schiffe, die ersten je {b.Stunden:0.00} h gelöscht, {b.Stellen} verschiedene Stellen, bis zu {b.Zugleich} zugleich, {b.Weg} abgeholt"));
        }
        aus.Add(("Bremst das Lager nicht, löschen zwei Krane ein Schiff mindestens ein Drittel schneller als einer", berichte[1].Gemeinsam > 0 && berichte[1].Stunden > 0 && berichte[1].Stunden * 3 <= berichte[0].Stunden * 2, $"{berichte[1].Stunden:0.00} h statt {berichte[0].Stunden:0.00} h"));
        aus.Add(("Schiffe liegen dort, wo Platz ist, auch mehrere zugleich", berichte[2].Zugleich >= 2 && berichte[2].Stellen >= 2 && berichte[3].Zugleich >= 2, $"{berichte[2].Stellen} Stellen, {berichte[2].Zugleich} zugleich, mit Ecken {berichte[3].Zugleich}"));

        // Ein Kran ganz am Ende der Mauer fährt selbst dorthin, wo das Schiff liegt
        var e = new Spieler(Programm.Wiese(), (60_000, 880_000), (400_000, 960_000));
        Uferhafen(e, false, 29.5);
        e.Baue(Werkart.Kran, [e.P(42, 0)], 0);
        e.Baue(Werkart.Zugmaschine, [e.P(120, 55)]);
        foreach (int y in new[] { 124, 204 }) e.Baue(Werkart.Stapler, [e.P(120, y)]);
        string allein = string.Join(" ", e.Abgelehnt.Concat(Enumerable.Range(0, e.Welt.Hafen!.Krane.Count).Select(e.Welt.Hafen.WasFehlt)).Where(f => f != ""));
        int start = e.Welt.Hafen!.Krane[0].X;
        for (int i = 0; i < 24 * Stunde && e.Welt.Hafen!.Abgefertigt < 1; i++) Programm.Schritt(e.Welt);
        aus.Add(("Ein Kran am Rand fährt zum Schiff und löscht es allein", allein == "" && e.Welt.Hafen!.Abgefertigt == 1 && e.Welt.Hafen.Krane[0].X != start, $"{allein} von {start / 1000} m nach {e.Welt.Hafen!.Krane[0].X / 1000} m"));

        // Krane kauft man, so viele nebeneinander passen. Sind es mehr als Arbeit, stehen sie einander nicht im Weg.
        int gekauft = 1;
        while (gekauft < 40 && e.Gib(BefehlArt.Bauen, (int)Werkart.Kran, [.. new[] { e.P(60 + gekauft * 16, 0) }.SelectMany(p => new[] { p.Item1, p.Item2 }), 0]) == "") gekauft++;
        string eng = "";
        long vorher = e.Welt.Hafen!.Abgefertigt;
        for (int i = 0; i < 48 * Stunde; i++) { Programm.Schritt(e.Welt); if (i % 5 == 0) Krane(e.Welt.Hafen!, (was, genau) => { if (eng == "") eng = $"{was}: {genau}"; }); }
        aus.Add(("Viele Krane am selben Kai stehen einander nicht im Weg", gekauft >= 12 && eng == "" && e.Welt.Hafen!.Abgefertigt - vorher >= 5, $"{gekauft} Krane, {e.Welt.Hafen!.Abgefertigt - vorher} Schiffe in zwei Tagen {eng}"));
        return aus;
    }

    /// <summary>Alles außer Kranen und Geräten für die Läufe mit freien Liegeplätzen.</summary>
    private static void Uferhafen(Spieler s, bool ecken, double ab = 0)
    {
        s.Baue(Werkart.Kaimauer, ecken ? [s.P(-15, 15), s.P(0, 0), s.P(163, 0), s.P(173, 10), s.P(338, 10), s.P(349, 24)] : [s.P(ab, 0), s.P(349, 0)]);
        s.Baue(Werkart.Terminal, ecken ? [s.P(0, 0), s.P(163, 0), s.P(173, 10), s.P(338, 10), s.P(349, 24), s.P(349, 260), s.P(0, 260)] : [s.P(ab, 0), s.P(349, 0), s.P(349, 260), s.P(ab, 260)]);
        double hinten = ecken ? 42 : 32;
        if (ecken)
        {
            s.Strasse(s.P(5, 32), s.P(130, 32), true);
            s.Strasse(s.P(130, 32), s.P(180, 42), true);
            s.Strasse(s.P(180, 42), s.P(344, 42), true);
        }
        else Ring((5, 32), (344, 32));
        Ring((344, hinten), (344, 110));
        Ring((344, 110), (5, 110));
        Ring((5, 110), (5, 32));
        void Ring((double L, double Q) a, (double L, double Q) b) => _ = ab > 0 ? s.Strasse(s.P(b.L, b.Q), s.P(a.L, a.Q), true) : s.Strasse(s.P(a.L, a.Q), s.P(b.L, b.Q), true); // herum geht es auch andersherum
        s.Strasse(s.P(344, 190), (430_000, 1_300_000));
        // Zweite Lagerstraße: Ein einziges tiefes Lager schafft höchstens, was zwei Krane bringen
        Ring((344, 110), (344, 190));
        Ring((344, 190), (5, 190));
        Ring((5, 190), (5, 110));
        foreach (var (y, seite) in new[] { (110, 1), (190, -1), (190, 1) }) s.Baue(Werkart.Containerlager, [s.P(40 + ab, y), s.P(300, y)], seite, 3);
        s.Baue(Werkart.Containerlager, [s.P(40 + ab, 110), s.P(180, 110)], -1, 3);
        s.Baue(Werkart.Abstellplatz, [s.P(195, 110), s.P(315, 110)], -1);
        s.Baue(Werkart.Abstellplatz, [s.P(210, hinten), s.P(312, hinten)], 1);
        var oben = s.P(344, 190);
        s.Baue(Werkart.Tor, [((oben.X + 430_000 * 2) / 3, (oben.Y + 1_300_000 * 2) / 3)]);
    }

    /// <summary>Zwei Krane kommen sich nie zu nah: am selben Schiff zwei Ladestellen Abstand, und keiner greift über den anderen hinweg.</summary>
    private static void Krane(Hafen h, Action<string, string> fehler)
    {
        foreach (var a in h.Krane)
        {
            foreach (var b in h.Krane)
            {
                if (a.Nr >= b.Nr) continue;
                if (h.Plan.Krane[a.Nr].Bahn == h.Plan.Krane[b.Nr].Bahn && Math.Abs(a.X - b.X) < Hafenplan.Kranbreite) fehler("Krane stoßen nicht zusammen", $"{h.Plan.Krane[a.Nr].Name} und {h.Plan.Krane[b.Nr].Name} bei {a.X / 1000} und {b.X / 1000} m");
                if (a.Schiff == 0 || a.Schiff != b.Schiff || a.Bucht < 0 || b.Bucht < 0) continue;
                var kante = h.Plan.Kanten[h.Plan.Krane[a.Nr].Kante];
                if (Math.Abs(a.Bucht - b.Bucht) < 2 || kante.Stelle(a.X) < kante.Stelle(b.X) != a.Bucht < b.Bucht) fehler("Krane kommen sich nicht in die Quere", $"{a.Bucht} und {b.Bucht} an Schiff {a.Schiff}");
            }
            if (a.Faehrt && (a.Phase != Kranphase.Bereit || a.Container != 0 || a.Menge != 0)) fehler("Ein Kran fährt nur ohne Last", $"{h.Plan.Krane[a.Nr].Name} {a.Phase}");
        }
    }

    /// <summary>Eine lange Straße wird nur zwischen zwei Kreuzungen abgerissen, gerade oder als Kurve, auf freiem Feld und mitten im Verkehr.</summary>
    public static List<(string, bool, string)> Abschnitte()
    {
        var aus = new List<(string, bool, string)>();
        foreach (bool kurve in new[] { false, true })
        {
            var s = new Spieler(Programm.Wiese());
            int[] lang = kurve ? [500_000, 1_400_000, 1_300_000, 1_400_000, 0, 0, 0, 0, 800_000, 1_600_000, 1_000_000, 1_600_000] : [500_000, 1_400_000, 1_300_000, 1_400_000, 0, 0, 0, 0];
            s.Gib(BefehlArt.Bauen, (int)Werkart.Strasse, lang);
            int nr = s.Letztes;
            foreach (int x in new[] { 700_000, 900_000, 1_100_000 }) s.Strasse((x, 1_350_000), (x, 1_750_000));
            var vorher = s.Welt.Werke;
            string schlecht = string.Join(" ", s.Abgelehnt);
            // Jeder der vier Abschnitte einzeln, danach wieder zurück
            foreach (int x in new[] { 600_000, 800_000, 1_000_000, 1_200_000 })
            {
                var plan = s.Welt.Hafen!.Plan;
                (int, int) p = (x, kurve ? 1_520_000 : 1_400_000);
                var weg = plan.Netz.Strassen[plan.Abschnitt(nr, p)];
                int Lang(Hafenplan q) => q.Netz.Strassen.Sum(t => t.Mitte?.Laenge ?? Linie.Abstand(q.Netz.Knoten[t.Von].X, q.Netz.Knoten[t.Von].Y, q.Netz.Knoten[t.Nach].X, q.Netz.Knoten[t.Nach].Y));
                int davor = Lang(plan), stueck = weg.Mitte?.Laenge ?? 200_000;
                schlecht += s.Gib(BefehlArt.Abreissen, nr, [p.Item1, p.Item2]);
                int danach = Lang(s.Welt.Hafen!.Plan), enden = x is 600_000 or 1_200_000 ? 1 : 2;
                if (Math.Abs(davor - stueck - danach) > 300) schlecht += $"bei {x / 1000}: {davor / 1000} m minus {stueck / 1000} m sind nicht {danach / 1000} m; ";
                if (s.Welt.Werke.Count != vorher.Count + enden - 1) schlecht += $"bei {x / 1000}: {s.Welt.Werke.Count} Bauwerke statt {vorher.Count + enden - 1}; ";
                if (s.Welt.FindeWerk(nr) == null) schlecht += "die Straße hat ihren Namen verloren; ";
                schlecht += s.Gib(BefehlArt.Rueckgaengig);
                if (!GleicheWerke(vorher, s.Welt.Werke)) schlecht += $"bei {x / 1000}: Rückgängig ergibt etwas anderes; ";
            }
            aus.Add((kurve ? "Aus einer Kurve lässt sich jeder Abschnitt einzeln abreißen" : "Aus einer langen Straße lässt sich jeder Abschnitt einzeln abreißen", schlecht == "", schlecht));
        }

        // Im laufenden Hafen jede Straße, jeder Abschnitt
        var fehler = new SortedDictionary<string, string>();
        void Fehler(string was, string genau) => fehler.TryAdd(was, genau);
        int gingen = 0, nicht = 0;
        string zurueck = "";
        var h = new Spieler(Programm.Neu());
        for (int i = 0; i < 6 * Stunde; i++) Programm.Schritt(h.Welt);
        var alles = h.Welt.Werke;
        foreach (var t in h.Welt.Hafen!.Plan.Netz.Strassen.ToArray())
        {
            if (h.Welt.FindeWerk(t.Werk) is not { Fest: false }) continue;
            var netz = h.Welt.Hafen!.Plan.Netz;
            var (a, b) = (netz.Knoten[t.Von], netz.Knoten[t.Nach]);
            string grund = h.Gib(BefehlArt.Abreissen, t.Werk, [(a.X + b.X) / 2, (a.Y + b.Y) / 2]);
            if (grund != "") { nicht++; continue; }
            gingen++;
            Bis(h.Welt, 1, () => false, Fehler);
            grund = h.Gib(BefehlArt.Rueckgaengig);
            for (int i = 0; i < 40 && grund != ""; i++) { for (int k = 0; k < 20; k++) Programm.Schritt(h.Welt); grund = h.Gib(BefehlArt.Rueckgaengig); }
            if (grund != "" || !GleicheWerke(alles, h.Welt.Werke)) { zurueck = $"{t.Werk}: {grund}"; break; }
        }
        aus.Add(("Abschnitte im laufenden Hafen: nichts verschwindet und stößt zusammen", fehler.Count == 0 && gingen > 0, fehler.Count == 0 ? $"{gingen} abgerissen, {nicht} abgelehnt" : string.Join("; ", fehler.Select(f => $"{f.Key}: {f.Value}"))));
        aus.Add(("Rückgängig setzt eine geteilte Straße mitten im Verkehr wieder zusammen", zurueck == "", zurueck));
        return aus;
    }

    /// <summary>Grenze aus docs/DEMO.md: Jeder Eingriff bleibt unter 100 ms, während Verkehr läuft. Gemessen im fertigen Hafen und mit doppelt so viel darin.</summary>
    public static List<(string, bool, string)> Eingriffszeit()
    {
        Programm.Neu().Warmlaufen(); // macht das Spiel beim Laden auch
        System.Threading.Thread.Sleep(300);
        var s = new Spieler(Programm.Neu());
        for (int i = 0; i < 12 * Stunde; i++) Programm.Schritt(s.Welt);
        // Viele zusätzliche Straßen und Masten auf der freien Fläche im Norden und Westen
        for (int i = 0; i < 8; i++) s.Strasse((150_000 + i * 80_000, 1_400_000), (150_000 + i * 80_000, 1_900_000));
        for (int i = 0; i < 6; i++) s.Strasse((100_000, 1_450_000 + i * 80_000), (900_000, 1_450_000 + i * 80_000));
        int gebaut = s.Welt.Werke.Count;
        s.Laengster = 0;
        var zeiten = new List<double>();
        void Gib(BefehlArt art, int wert = 0, int[]? zahlen = null)
        {
            for (int i = 0; i < 40; i++) Programm.Schritt(s.Welt);
            var uhr = Stopwatch.StartNew();
            s.Gib(art, wert, zahlen);
            zeiten.Add(uhr.Elapsed.TotalMilliseconds);
        }
        for (int runde = 0; runde < 12; runde++)
        {
            Gib(BefehlArt.Bauen, (int)Werkart.Licht, [1_010_000 + runde * 9_000, 1_190_000, 0]);
            Gib(BefehlArt.Bauen, (int)Werkart.Strasse, [1_155_000, 1_200_000, 1_300_000, 1_200_000 + runde * 1_000, 0, 0, 0, 0]);
            Gib(BefehlArt.Abreissen, s.Letztes);
            Gib(BefehlArt.Rueckgaengig);
            Gib(BefehlArt.Rueckgaengig);
        }
        zeiten.Sort();
        bool geteilt = Environment.GetEnvironmentVariable("GITHUB_ACTIONS") != null || Environment.GetEnvironmentVariable("PROBELAUF") != null;
        return [(geteilt ? "Eingriff im laufenden Betrieb (nur mitgeschrieben)" : "Jeder Eingriff im laufenden Betrieb unter 100 ms", geteilt || zeiten[^1] < 100, $"im Mittel {zeiten.Average():0} ms, längster {zeiten[^1]:0} ms, {zeiten.Count} Eingriffe bei {gebaut} Bauwerken")];
    }

    /// <summary>
    /// Die Simulation sucht mit Abkürzungen, welche Wege sich in einer Kreuzung zu nah kommen. Hier wird es ohne jede Abkürzung nachgerechnet, in vielen zufälligen Straßennetzen.
    /// </summary>
    public static List<(string, bool, string)> Kreuzungen()
    {
        var teile = System.Linq.Enumerable.Range(1, 12).AsParallel().WithDegreeOfParallelism(Math.Clamp(Environment.ProcessorCount / 3, 1, 4)).Select(lauf =>
        {
            int netze = 0, enge = 0, fehlt = 0;
            string erster = "";
            uint z = (uint)lauf * 7919;
            int Wuerfel(int n) { z = z * 1664525 + 1013904223; return (int)((z >> 8) % (uint)n); }
            var s = new Spieler(lauf % 2 == 0 ? Schraeg(Programm.Wiese()).Welt : Programm.Neu());
            for (int i = 0; i < 30; i++)
            {
                var strassen = s.Welt.Werke.Where(w => w.Art == Werkart.Strasse).ToArray();
                var a = strassen[Wuerfel(strassen.Length)].Punkt(Wuerfel(2));
                if (s.Strasse(a, (a.X + (Wuerfel(501) - 250) * 1_000, a.Y + (Wuerfel(501) - 250) * 1_000), Wuerfel(3) == 0) != "") continue;
                netze++;
                var wege = s.Welt.Hafen!.Plan.Netz.Spuren.Where(w => w.Name.Art == 2).ToArray();
                var punkte = wege.Select(w => w.Linie.Proben(0, w.Laenge, 700)).ToArray();
                for (int p = 0; p < wege.Length; p++)
                    for (int q = p + 1; q < wege.Length; q++)
                    {
                        if (Math.Abs(punkte[p][0].X - punkte[q][0].X) > 60_000 || Math.Abs(punkte[p][0].Y - punkte[q][0].Y) > 60_000) continue;
                        if (!punkte[p].Any(u => punkte[q].Any(v => { long dx = u.X - v.X, dy = u.Y - v.Y; return dx * dx + dy * dy < (long)Netz.Mindestabstand * Netz.Mindestabstand; }))) continue;
                        enge++;
                        if (wege[p].Konflikte.Contains(wege[q].Id)) continue;
                        if (fehlt++ == 0) erster = $"Lauf {lauf}: {wege[p].Name} und {wege[q].Name}";
                    }
            }
            return (netze, enge, fehlt, erster);
        }).ToArray();
        // Eine gerade Straße geht in derselben Richtung weiter, auch wenn die Punkte auf Millimeter gerundet sind
        int versuche = 0;
        string flucht = "";
        for (int grad = 0; grad < 180; grad += 7)
            foreach (bool her in new[] { false, true })
            {
                var s = new Spieler(Programm.Wiese());
                (int X, int Y) P(double weit) => ((int)Math.Round(800_000 + Math.Cos(grad * Math.PI / 180) * weit * 1000), (int)Math.Round(1_400_000 + Math.Sin(grad * Math.PI / 180) * weit * 1000));
                versuche++;
                string grund = s.Strasse(P(0), P(78.3), true) + s.Strasse(her ? P(157.9) : P(78.3), her ? P(78.3) : P(157.9), true) + s.Strasse(P(157.9), P(230.1));
                if (grund != "") flucht += $"{grad}°: {grund} ";
            }
        return [("Eine gerade Straße lässt sich in jeder Richtung verlängern", flucht == "", flucht == "" ? $"{versuche} Versuche" : flucht),
            ("Wege, die sich in einer Kreuzung zu nah kommen, sind alle erkannt", teile.Sum(t => t.fehlt) == 0 && teile.Sum(t => t.enge) > 1_000, $"{teile.Sum(t => t.netze)} Netze, {teile.Sum(t => t.enge)} enge Paare, {teile.Sum(t => t.fehlt)} übersehen {teile.FirstOrDefault(t => t.fehlt > 0).erster}")];
    }

    public static List<(string, bool, string)> WilderUmbau(int laeufe, int stunden, uint erster = 1)
    {
        var ergebnis = new (SortedDictionary<string, string> Fehler, int Gebaut, int Abgelehnt, Welt Welt)[laeufe];
        var gleich = new bool[laeufe];
        System.Threading.Tasks.Parallel.For(0, laeufe, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = Math.Clamp(Environment.ProcessorCount / 3, 1, 4) }, i =>
        {
            uint startwert = erster + (uint)i;
            ergebnis[i] = Wild(startwert, stunden);
            // Dieselben Befehle zu denselben Zeiten müssen denselben Hafen ergeben, auch wenn dazwischen niemand gespeichert hat
            var (soll, neu) = (ergebnis[i].Welt, startwert % 2 == 0 ? Programm.Neu() : Programm.Wiese());
            if (ergebnis[i].Fehler.Count > 0) return;
            int n = 0;
            while (neu.Uhr.Takt < soll.Uhr.Takt)
            {
                for (; n < soll.Verlauf.Count && soll.Verlauf[n].Takt == neu.Uhr.Takt; n++) { var b = soll.Verlauf[n]; neu.Gib(new Befehl(b.Art, b.Wert, b.Text, b.Spieler, [.. b.Zahlen])); }
                Programm.Schritt(neu);
            }
            gleich[i] = neu.Pruefe().Gesamt == soll.Pruefe().Gesamt;
        });
        var fehler = ergebnis.SelectMany(e => e.Fehler).GroupBy(f => f.Key).Select(g => $"{g.Key} ({g.Count()} Läufe): {g.First().Value}").ToList();
        return
        [
            ("Wilder Umbau: nichts verschwindet, nichts stößt zusammen, nichts bricht ab", fehler.Count == 0 && ergebnis.Sum(e => e.Gebaut) > 100, fehler.Count == 0 ? $"{laeufe} Läufe über {stunden} h, {ergebnis.Sum(e => e.Gebaut)} Eingriffe, {ergebnis.Sum(e => e.Abgelehnt)} abgelehnt" : string.Join("\n         ", fehler)),
            ("Wilder Umbau lässt sich genau nachspielen", gleich.All(g => g), $"{gleich.Count(g => g)} von {laeufe}"),
        ];
    }
}
