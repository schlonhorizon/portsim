using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Portsim.Simulation;

namespace Portsim.Pruefung;

/// <summary>Sieht dem Hafen von außen zu. Rechnet mit Absicht eigene Wege nach, statt der Simulation zu glauben.</summary>
internal static class Hafenpruefung
{
    private const int Stunde = 3_600_000 / Uhr.TaktMs;

    /// <summary>30 Spieltage ohne Eingriff: Jeder Container kommt an, nichts verschwindet, niemand fährt ineinander.</summary>
    public static List<(string, bool, string)> DreissigTage()
    {
        var aus = new List<(string, bool, string)>();
        var welt = Programm.Neu();
        var h = welt.Hafen!;
        var plan = h.Plan;

        int zuFlach = 0;
        foreach (var weg in plan.Kanten.SelectMany(k => new[] { k.Einlauf, k.Auslauf }))
            for (int s = 0; s < weg.Laenge; s += 5_000)
            {
                var (x, y) = weg.Ort(s);
                if (x >= 0 && y >= 0 && x <= welt.Karte.Groesse && y <= welt.Karte.Groesse && -welt.Karte.Hoehe(x, y) < plan.Vorgaben.Tiefgang + 500) zuFlach++;
            }
        aus.Add(("Das Schiff hat überall genug Wasser unter dem Kiel", zuFlach == 0, $"{zuFlach} Stellen zu flach"));

        var fehler = new SortedDictionary<string, (int Zahl, string Erster)>();
        void Fehler(string was, string genau) => fehler[was] = fehler.TryGetValue(was, out var f) ? (f.Zahl + 1, f.Erster) : (1, $"Takt {welt.Uhr.Takt}: {genau}");

        var angekommen = new SortedDictionary<int, long>();
        long laengsterStand = 0, laengsterWeg = 0, laengsterHalt = 0;
        double summeWeg = 0;
        long meisteAufHalde = 0;
        int raus = 0, meisteFahrzeuge = 0, meisteImLager = 0;
        string standort = "";
        var zuletztFrei = new Dictionary<int, long>(); // bis wann ein Fahrzeug zuletzt fuhr oder zu Recht auf ein Schiff wartete
        var ursachen = new SortedDictionary<string, long>();
        int laengsteKette = 0;
        string beispiel = "";
        const long ende = 30L * 24 * Stunde;
        while (welt.Uhr.Takt < ende)
        {
            try { Programm.Schritt(welt); }
            catch (Exception e) when (e is InvalidOperationException or NullReferenceException) { Fehler("Die Simulation bricht ab", e.Message); break; }
            // Drei Tage lang genau hinsehen, danach in größeren Abständen mit ungerader Schrittweite
            if (welt.Uhr.Takt % (welt.Uhr.Takt < 3 * 24 * Stunde ? 3 : 61) != 0 && welt.Uhr.Takt < ende) continue; // am Ende noch einmal, sonst fehlt, was zuletzt abfuhr
            Bestand(h, Fehler);
            Mengen(h, Fehler);
            meisteAufHalde = Math.Max(meisteAufHalde, h.Halden[0].Menge);
            Schiffsabstand(h, Fehler);
            Strasse(h.Verkehr, Fehler);
            Stapler(h, Fehler);
            meisteFahrzeuge = Math.Max(meisteFahrzeuge, h.Verkehr.Fahrzeuge.Count);
            meisteImLager = Math.Max(meisteImLager, h.Container.Count(c => c.Ort == Ort.Lager));
            foreach (var f in h.Verkehr.Fahrzeuge)
            {
                // Was Leon am 2026-12-29 beim Zusehen dumm fand
                if (h.Krane.FirstOrDefault(k => h.Stand(k.Nr)?.Spur == f.Spuren[0]) is { } dort && f.Container == 0 && f.Tempo == 0
                    && !h.Schiffe.Any(s => h.Reicht(dort.Nr, s) && s.Phase is Schiffsphase.Heran or Schiffsphase.Festmachen or Schiffsphase.Loeschen) && dort.Phase == Kranphase.Bereit) Fehler("Niemand wartet unter einem Kran ohne Schiff", $"Fahrzeug {f.Id}, Kran {dort.Nr}");
                if (f.Tempo > 0 || f.Seit == 0) continue;
                if (plan.Bloecke.Any(b => b.Spur == f.Spuren[0])) laengsterHalt = Math.Max(laengsterHalt, welt.Uhr.Takt - f.Seit);
                if (f.Aufgabe == Aufgabe.Abstellen && Verkehr.Angekommen(f)) continue; // steht auf seinem Abstellplatz
                if (f.Grund == Grund.Keiner && welt.Uhr.Takt - f.Seit > 4) Fehler("Jede Wartezeit hat einen Grund", $"Fahrzeug {f.Id}, Aufgabe {f.Aufgabe}");
                if (Kette(Sache.Fahrzeug, f.Id) is { Art: Sache.Schiff } or { Grund: Grund.AufSchiff }) zuletztFrei[f.Id] = welt.Uhr.Takt; // ohne Schiff wartet eine Zugmaschine zu Recht
                long steht = welt.Uhr.Takt - Math.Max(f.Seit, zuletztFrei.GetValueOrDefault(f.Id));
                if (steht <= laengsterStand) continue;
                laengsterStand = steht;
                standort = $"{f.Aufgabe}, {f.Grund}";
            }
            foreach (var k in h.Krane) if (k.Phase is Kranphase.Bereit or Kranphase.UeberFahrzeug || k.Grund != Grund.Keiner) Kette(Sache.Kran, k.Nr);
            foreach (var s in h.Schiffe) if (s.Grund != Grund.Keiner || s.Phase == Schiffsphase.Loeschen) Kette(Sache.Schiff, s.Id);
            foreach (var c in h.Container) if (c.Ort != Ort.Lager || c.Bestellt) Kette(Sache.Container, c.Id);
            foreach (var c in h.Container) angekommen.TryAdd(c.Id, Math.Max(0, c.Erreicht(Station.AnBord)));
            foreach (int id in angekommen.Keys.Where(i => h.FindeContainer(i) == null).ToArray())
            {
                long weg = welt.Uhr.Takt - angekommen[id];
                laengsterWeg = Math.Max(laengsterWeg, weg);
                summeWeg += weg;
                raus++;
                angekommen.Remove(id);
            }
        }

        foreach (string was in new[] { "Die Simulation bricht ab", "Kein Container verschwindet oder verdoppelt sich", "Jeder Container ist genau dort, wo er sein soll", "Nur der oberste wird bewegt, keine Lücke im Stapel", "Schüttgut stimmt aufs Kilogramm", "Die Halde bleibt auf ihrer Fläche und nirgends zu steil", "Fahrzeuge halten Abstand", "Fahrzeuge berühren sich auch nach Maßband nicht", "Nie zwei auf Wegen, die sich kreuzen", "Schiffe halten Abstand", "Jede Wartezeit hat einen Grund", "Jede Kette führt bis zu einer Ursache" })
            if (was != "Die Simulation bricht ab" || fehler.ContainsKey(was))
                aus.Add((was, !fehler.ContainsKey(was), fehler.TryGetValue(was, out var f) ? $"{f.Zahl}-mal, zuerst {f.Erster}" : ""));

        aus.Add(("Niemand wartet unter einem Kran ohne Schiff", !fehler.ContainsKey("Niemand wartet unter einem Kran ohne Schiff"), fehler.TryGetValue("Niemand wartet unter einem Kran ohne Schiff", out var leer) ? $"{leer.Zahl}-mal, zuerst {leer.Erster}" : ""));
        aus.Add(("Reach Stacker halten Abstand, auch beim Überqueren der Straße", !fehler.ContainsKey("Reach Stacker halten Abstand"), fehler.TryGetValue("Reach Stacker halten Abstand", out var nah) ? $"{nah.Zahl}-mal, zuerst {nah.Erster}" : ""));
        aus.Add(("Auf den Lagerstraßen steht niemand länger als 3 Minuten", laengsterHalt * Uhr.TaktMs < 180_000, $"{laengsterHalt * Uhr.TaktMs / 60_000.0:0.0} min"));
        aus.Add(("Jeder Reach Stacker arbeitet im ganzen Terminal", h.Stapler.All(s => s.Wechsel >= 30), $"Blockwechsel in 30 Tagen: {string.Join(", ", h.Stapler.Select(s => s.Wechsel))}; Arbeitszeit {string.Join(", ", h.Stapler.Select(s => $"{100.0 * s.Arbeit / welt.Uhr.Takt:0} %"))}"));

        long zuAlt = angekommen.Values.Count(t => welt.Uhr.Takt - t > 30 * Stunde); // spätester Termin 26 h nach dem Erscheinen, dazu Abweichung, Anfahrt und Abfahrt
        aus.Add(("Jeder Container kommt an", h.Ausgeliefert > 3_000 && h.Ausgeliefert == raus && zuAlt == 0 && h.Angekommen == h.Ausgeliefert + h.Container.Count,
            $"{h.Angekommen} gebracht, {h.Ausgeliefert} abgeholt, {h.Container.Count} noch unterwegs, keiner länger als {(double)laengsterWeg / Stunde:0.0} h, im Mittel {summeWeg / Math.Max(1, raus) / Stunde:0.0} h"));
        long kies = h.Lieferungen.Sum(l => (long)l.Menge - l.An(Ort.Weg));
        aus.Add(("Kies: gebracht ist gleich abgeholt und noch da", h.MengeAbgeholt > 100_000_000 && h.MengeGebracht == h.MengeAbgeholt + kies,
            $"{h.MengeGebracht:#,0} kg gebracht, {h.MengeAbgeholt:#,0} kg abgeholt, {kies:#,0} kg noch da, höchstens {meisteAufHalde / 1000} t auf der Halde, Radlader arbeitet {100.0 * h.Radlader[0].Arbeit / welt.Uhr.Takt:0} % der Zeit"));
        aus.Add(("Niemand steht länger als 20 Minuten im Verkehr oder am Block", laengsterStand * Uhr.TaktMs / 60_000 < 20, $"{laengsterStand * Uhr.TaktMs / 60_000.0:0.0} min ({standort})"));
        aus.Add(("Woran es am Ende liegt", ursachen.Count > 3, $"{string.Join(", ", ursachen.OrderByDescending(u => u.Value).Take(8).Select(u => $"{u.Key} {100.0 * u.Value / ursachen.Values.Sum():0.#} %"))}; längste Kette {laengsteKette}: {beispiel}"));
        aus.Add(("Schiffe legen wieder ab", h.Abgefertigt > 100, $"{h.Abgefertigt} Schiffe, die Kräne warten {100.0 * h.Krane.Sum(k => k.Warten) / h.Krane.Sum(k => k.Warten + k.Arbeit):0} % der Liegezeit, {h.Umgestapelt}-mal umgestapelt, höchstens {meisteImLager} im Lager und {meisteFahrzeuge} Fahrzeuge, {h.Verkehr.Ringe} Ringe"));
        return aus;

        // Sein Container wurde eben fertig umgestapelt und am Block ist Platz: Dann fährt der Lkw im nächsten Takt los
        bool DarfGleichRein(Fahrzeug f) => f.Nutzlast > 0 && f.Grund == Grund.AufEinlass && h.Verkehr.Fahrzeuge.Count(g => g.Aufgabe == Aufgabe.Laden) < plan.Halden[0].Haltebuchten.Length || f.Grund == Grund.AufEinlass && h.FindeContainer(Hafen.Bestellt(f)) is { Ort: Ort.Lager } c
            && h.Verkehr.Fahrzeuge.Count(g => g.Aufgabe == Aufgabe.Holen && plan.Bloecke[g.Block].Vorn == plan.Bloecke[c.Halter].Vorn) < plan.Bloecke[c.Halter].Lkw;

        // Folgt der Wartekette und prüft, dass am Ende eine echte Ursache steht
        Glied Kette(Sache art, int id)
        {
            var kette = Ursachen.Kette(h, art, id);
            string Text() => string.Join(" > ", kette.Select(g => $"{g.Art} {g.Id} {g.Grund}"));
            var ende = kette[^1];
            if (!Ursachen.IstEnde(ende.Grund) || kette.SkipLast(1).Any(g => g.Grund == Grund.Keiner)) Fehler("Jede Kette führt bis zu einer Ursache", Text());
            // „Unterwegs“ darf nur sein, wer auch wirklich fährt oder im nächsten Augenblick anfährt
            if (ende is { Art: Sache.Fahrzeug, Grund: Grund.Unterwegs } && h.Verkehr.Finde(ende.Id) is { Tempo: 0, Seit: > 0 } f && welt.Uhr.Takt - f.Seit > 4 && !DarfGleichRein(f)) Fehler("Jede Kette führt bis zu einer Ursache", Text() + " steht aber");
            string was = $"{ende.Art} {ende.Grund}";
            ursachen[was] = ursachen.GetValueOrDefault(was) + 1;
            if (kette.Count > laengsteKette) (laengsteKette, beispiel) = (kette.Count, Text());
            return ende;
        }
    }

    /// <summary>
    /// Rechenzeit eines Spieltags mit vollem Betrieb. Grenze aus Etappe 2, seitdem unverändert. Warmgelaufen wird seit 2026-12-29 fünf Tage statt zwölf Stunden:
    /// Vorher steckte in der Messung noch die Zeit, in der .NET das Programm übersetzt, und die wächst mit der Menge an Code.
    /// </summary>
    public static List<(string, bool, string)> Rechenzeit()
    {
        var welt = Programm.Neu();
        const int tage = 8;
        var uhr = new Stopwatch();
        try
        {
            for (int i = 0; i < 5 * 24 * Stunde; i++) Programm.Schritt(welt); // warmlaufen
            uhr.Start();
            for (int i = 0; i < tage * 24 * Stunde; i++) Programm.Schritt(welt);
        }
        catch (Exception e) when (e is InvalidOperationException or NullReferenceException) { return [("Rechenzeit lässt sich messen", false, e.Message)]; }
        double ms = uhr.Elapsed.TotalMilliseconds / tage;
        // Auf GitHub teilen sich fremde Aufträge den Prozessor, dort wird die Zeit nur mitgeschrieben. Auch die Proben laufen nebeneinander.
        bool geteilt = Environment.GetEnvironmentVariable("GITHUB_ACTIONS") != null || Environment.GetEnvironmentVariable("PROBELAUF") != null;
        return [(geteilt ? "Rechenzeit je Spieltag (nur mitgeschrieben)" : "Rechenzeit unter 200 ms je Spieltag", geteilt || ms < 200, $"{ms:0} ms, auf Stufe 4 {ms / (86_400.0 / 30) / 10:0.000} % eines Kerns")];
    }

    /// <summary>
    /// Die kluge Regel gegen „nächster freier Platz“, mit denselben Schiffen und denselben Terminen. Verlangt sind 30 % weniger
    /// (docs/DEMO.md), und zwar bei jedem Startwert. Eingestellt wurden die Gewichte mit 1 bis 8, geprüft wird mit anderen.
    /// </summary>
    public static List<(string, bool, string)> Regelvergleich()
    {
        const int tage = 15;
        var werte = new int?[] { null, 11, 12, 13 };
        var laeufe = werte.SelectMany(w => new[] { Stapelregel.NaechsterPlatz, Stapelregel.Klug }.Select(r => (w, r))).ToArray();
        var ergebnis = new (long Um, long Raus)[laeufe.Length];
        var falsch = new string?[laeufe.Length];
        System.Threading.Tasks.Parallel.For(0, laeufe.Length, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = Math.Clamp(Environment.ProcessorCount / 3, 1, 4) }, i =>
        {
            var welt = Programm.Neu(laeufe[i].w, laeufe[i].r);
            try
            {
                for (int t = 0; t < tage * 24 * Stunde; t++)
                {
                    Programm.Schritt(welt);
                    if (t % 487 == 0) Bestand(welt.Hafen!, (was, genau) => falsch[i] ??= $"{laeufe[i].r}, Startwert {laeufe[i].w}, Takt {welt.Uhr.Takt}: {was}, {genau}");
                }
            }
            catch (Exception e) when (e is InvalidOperationException or NullReferenceException) { falsch[i] ??= $"{laeufe[i].r}, Startwert {laeufe[i].w}: {e.Message}"; return; } // null Container heißt durchgefallen
            ergebnis[i] = (welt.Hafen!.Umgestapelt, welt.Hafen.Ausgeliefert);
        });
        var aus = new List<(string, bool, string)> { ("Beide Stapelregeln: Bestand stimmt, kein Dauerstau", falsch.All(f => f == null), falsch.FirstOrDefault(f => f != null) ?? $"{laeufe.Length} Läufe über {tage} Tage") };
        for (int i = 0; i < werte.Length; i++)
        {
            var (einfach, klug) = (ergebnis[2 * i], ergebnis[2 * i + 1]);
            double a = (double)einfach.Um / Math.Max(1, einfach.Raus), b = (double)klug.Um / Math.Max(1, klug.Raus), weniger = 100 * (1 - b / Math.Max(0.001, a));
            aus.Add(($"Klug stapelt mindestens 30 % weniger um, {(werte[i] is { } w ? $"Startwert {w}" : "Demohafen")}", einfach.Raus > 5_000 && klug.Raus > 5_000 && weniger >= 30,
                $"{weniger:0} % weniger, {einfach.Um} gegen {klug.Um} bei {klug.Raus} abgeholten in {tage} Tagen"));
        }
        return aus;
    }

    /// <summary>Zwischen den Rümpfen zweier Schiffe liegen immer mindestens 10 m Wasser, längsseits wie hintereinander.</summary>
    internal static void Schiffsabstand(Hafen h, Action<string, string> fehler)
    {
        var rumpf = h.Schiffe.Select(s => Rumpf(h, s)).ToArray();
        for (int i = 0; i < rumpf.Length; i++)
            for (int k = i + 1; k < rumpf.Length; k++)
                if (Wasser(rumpf[i], rumpf[k]) is < 10 and var wasser) fehler("Schiffe halten Abstand", $"{Wo(h, h.Schiffe[i])} und {Wo(h, h.Schiffe[k])}, {wasser:0.0} m");
    }

    /// <summary>Kleinster Abstand zweier Rechtecke in m, 0, wenn sie sich überdecken.</summary>
    private static double Wasser((double X, double Y)[] a, (double X, double Y)[] b)
    {
        if (!Getrennt(a, b) && !Getrennt(b, a)) return 0;
        double nah = double.MaxValue;
        for (int i = 0; i < 4; i++) for (int k = 0; k < 4; k++) nah = Math.Min(nah, Math.Min(Bis(a[i], b[k], b[(k + 1) % 4]), Bis(b[i], a[k], a[(k + 1) % 4])));
        return nah;

        static double Bis((double X, double Y) p, (double X, double Y) u, (double X, double Y) v)
        {
            double dx = v.X - u.X, dy = v.Y - u.Y, t = Math.Clamp(((p.X - u.X) * dx + (p.Y - u.Y) * dy) / (dx * dx + dy * dy), 0, 1);
            return Math.Sqrt(Math.Pow(p.X - u.X - t * dx, 2) + Math.Pow(p.Y - u.Y - t * dy, 2));
        }
        // Gibt es eine Seite von a, hinter der b ganz liegt?
        static bool Getrennt((double X, double Y)[] a, (double X, double Y)[] b)
        {
            for (int i = 0; i < 4; i++)
            {
                var (u, v, innen) = (a[i], a[(i + 1) % 4], a[(i + 2) % 4]);
                double Seite((double X, double Y) p) => (v.X - u.X) * (p.Y - u.Y) - (v.Y - u.Y) * (p.X - u.X);
                if (b.All(p => Seite(p) * Seite(innen) < 0)) return true;
            }
            return false;
        }
    }

    private static string Wo(Hafen h, Schiff s) => $"{s.Id} {s.Phase} bei {(s.Phase is Schiffsphase.Einlauf or Schiffsphase.Auslauf ? s.Stelle : s.Liegt) / 1000} m, {h.Platz(s)?.Ware ?? "ohne Platz"}";

    private static (double X, double Y)[] Rumpf(Hafen h, Schiff s)
    {
        double x, y, dx, dy;
        if (s.Phase is Schiffsphase.Einlauf or Schiffsphase.Auslauf)
        {
            var ((ox, oy), (rx, ry)) = h.AufSee(s, s.Stelle);
            (x, y, dx, dy) = (ox / 1000.0, oy / 1000.0, rx / 1000.0, ry / 1000.0);
        }
        else
        {
            var platz = h.Platz(s)!;
            double t = s.Phase switch { Schiffsphase.Heran => (double)s.Ms / Hafen.SeitwaertsMs, Schiffsphase.Ablegen => 1 - (double)s.Ms / Hafen.SeitwaertsMs, _ => 1 };
            var (draussen, liegt) = (platz.Auslauf.Ort(s.Liegt), h.Liegeort(s));
            t = Math.Clamp(t, 0, 1);
            (x, y) = ((draussen.X + (liegt.X - draussen.X) * t) / 1000.0, (draussen.Y + (liegt.Y - draussen.Y) * t) / 1000.0);
            (dx, dy) = (platz.Bug.Ex / 1e6, platz.Bug.Ey / 1e6);
        }
        double lang = h.Vorgaben.SchiffLaenge / 2000.0, breit = h.Vorgaben.SchiffBreite / 2000.0, n = Math.Sqrt(dx * dx + dy * dy);
        (dx, dy) = (dx / n, dy / n);
        (double, double) P(double l, double q) => (x + dx * l - dy * q, y + dy * l + dx * q);
        return [P(-lang, -breit), P(lang, -breit), P(lang, breit), P(-lang, breit)];
    }

    /// <summary>Mitte und Blickrichtung eines Reach Stackers in m. Auf gerader Strecke in der Gasse genügt die ungefähre Stelle.</summary>
    private static (double X, double Y, double Dx, double Dy) Staplerort(Hafen h, Stapler s)
    {
        var b = h.Plan.Bloecke[s.Block];
        if (s.Phase is Staplerphase.Wechsel or Staplerphase.Einruecken)
        {
            var weg = h.Plan.Wechselweg(s.Block, s.Von.X, s.ZielBlock, s.Nach.X, s.Gang);
            int stelle = s.Phase == Staplerphase.Wechsel ? s.Stelle : weg.Laenge;
            var (x, y) = weg.Ort(stelle);
            var (dx, dy) = weg.Richtung(stelle);
            return Gedreht(b.Achse, x / 1000.0, y / 1000.0, dx / 1000.0, dy / 1000.0);
        }
        bool faehrt = s.Phase is Staplerphase.FahrtLeer or Staplerphase.FahrtVoll && s.Dauer > 0;
        double t = faehrt ? Math.Clamp((double)s.Ms / s.Dauer, 0, 1) : 0;
        return Gedreht(b.Achse, (s.Von.X + (s.Nach.X - s.Von.X) * t) / 1000.0, b.GasseY / 1000.0, faehrt ? 1 : 0, faehrt ? 0 : 1);
    }

    /// <summary>Haben zwei Reach Stacker in derselben Gasse zu tun?</summary>
    private static bool Beieinander(Hafen h, Stapler a, Stapler b)
    {
        bool Gleich(int x, int y) => x >= 0 && y >= 0 && h.Plan.Bloecke[x].Gasse == h.Plan.Bloecke[y].Gasse;
        return Gleich(a.Block, b.Block) || Gleich(a.ZielBlock, b.Block) || Gleich(a.Block, b.ZielBlock) || Gleich(a.ZielBlock, b.ZielBlock);
    }

    private static (double, double, double, double) Gedreht(Achse a, double x, double y, double dx, double dy)
    {
        double ex = a.Ex / 1e6, ey = a.Ey / 1e6;
        return (ex * x - ey * y, ey * x + ex * y, ex * dx - ey * dy, ey * dx + ex * dy);
    }

    /// <summary>Reach Stacker untereinander mindestens 15 m von Mitte zu Mitte, und beim Queren nie näher als 3,3 m an einem Fahrzeug.</summary>
    internal static void Stapler(Hafen h, Action<string, string> fehler)
    {
        var orte = h.Stapler.Select(s => Staplerort(h, s)).ToArray();
        for (int i = 0; i < orte.Length; i++)
        {
            for (int k = i + 1; k < orte.Length; k++)
            {
                double dx = orte[i].X - orte[k].X, dy = orte[i].Y - orte[k].Y;
                // Fährt einer quer an der Gasse eines anderen vorbei, zählt, ob sich die Geräte selbst nahe kommen: 4,2 m breit, 11 m lang
                if ((h.Stapler[i].Phase == Staplerphase.Wechsel || h.Stapler[k].Phase == Staplerphase.Wechsel) && !Beieinander(h, h.Stapler[i], h.Stapler[k]))
                {
                    if (Enumerable.Range(-4, 9).Any(m => Enumerable.Range(-4, 9).Any(n => Math.Pow(dx + orte[i].Dx * m - orte[k].Dx * n, 2) + Math.Pow(dy + orte[i].Dy * m - orte[k].Dy * n, 2) < 4.5 * 4.5))) fehler("Reach Stacker halten Abstand", $"{i} fährt an {k} vorbei bei {orte[i].X:0}, {orte[i].Y:0}");
                    continue;
                }
                if (dx * dx + dy * dy < 15 * 15) fehler("Reach Stacker halten Abstand", $"{i} und {k} bei {orte[i].X:0}, {orte[i].Y:0}, {h.Stapler[i].Phase} und {h.Stapler[k].Phase} bei {orte[k].X:0}, {orte[k].Y:0}");
            }
            if (h.Stapler[i].Phase != Staplerphase.Wechsel) continue;
            var o = orte[i];
            foreach (var f in h.Verkehr.Fahrzeuge)
                foreach (var (x, y) in Punkte(h.Verkehr, f))
                    for (int m = -5; m <= 5; m += 2)
                    {
                        double dx = o.X + o.Dx * m - x / 1000.0, dy = o.Y + o.Dy * m - y / 1000.0;
                        if (dx * dx + dy * dy < 3.3 * 3.3) { fehler("Reach Stacker halten Abstand", $"Stapler {i} und Fahrzeug {f.Id} bei {o.X:0}, {o.Y:0}"); goto naechstes; }
                    }
            naechstes:;
        }
    }

    internal static void Bestand(Hafen h, Action<string, string> fehler)
    {
        if (h.Angekommen != h.Ausgeliefert + h.Container.Count) fehler("Kein Container verschwindet oder verdoppelt sich", $"{h.Angekommen} gebracht, {h.Ausgeliefert} abgeholt, {h.Container.Count} da");
        int vorige = 0;
        foreach (var c in h.Container)
        {
            if (c.Id <= vorige) fehler("Kein Container verschwindet oder verdoppelt sich", $"Container {c.Id} doppelt");
            vorige = c.Id;
            // Jeder mögliche Halter wird gefragt, genau einer darf ihn haben
            int halter = 0;
            foreach (var s in h.Schiffe) halter += s.Ladung.Count(l => l == c.Id);
            halter += h.Krane.Count(k => k.Container == c.Id);
            halter += h.Verkehr.Fahrzeuge.Count(f => f.Container == c.Id);
            foreach (var s in h.Stapler) if (s.Container == c.Id && (s.Phase is Staplerphase.FahrtVoll or Staplerphase.Absetzen || c.Ort == Ort.Stapler && s.Phase is (Staplerphase.Ausruecken or Staplerphase.Wechsel or Staplerphase.Einruecken))) halter++;
            bool stimmt = c.Ort switch
            {
                Ort.Schiff => h.FindeSchiff(c.Halter)?.Ladung.Contains(c.Id) == true,
                Ort.Kran => h.Krane.Any(k => k.Container == c.Id),
                Ort.Fahrzeug => h.Verkehr.Finde(c.Halter)?.Container == c.Id,
                Ort.Stapler => h.Stapler[c.Halter].Container == c.Id,
                _ => h.ImStapel(c.Halter, c.Bucht, c.Reihe, c.Lage) == c.Id,
            };
            if (c.Ort == Ort.Lager) halter++;
            if (!stimmt || halter != 1) fehler("Jeder Container ist genau dort, wo er sein soll", $"Container {c.Id} an {c.Ort}, {halter} Halter");
        }
        int gestapelt = 0;
        for (int b = 0; b < h.Plan.Bloecke.Length; b++)
            for (int i = 0; i < h.Plan.Bloecke[b].Buchten; i++)
                for (int r = 0; r < Block.Reihen; r++)
                {
                    bool luecke = false;
                    for (int l = 0; l < h.Plan.Bloecke[b].Lagen; l++)
                    {
                        int id = h.ImStapel(b, i, r, l);
                        if (id == 0) luecke = true;
                        else if (luecke) fehler("Nur der oberste wird bewegt, keine Lücke im Stapel", $"Block {b}, Bucht {i}");
                        if (id != 0) gestapelt++;
                    }
                }
        if (gestapelt != h.Container.Count(c => c.Ort == Ort.Lager)) fehler("Jeder Container ist genau dort, wo er sein soll", $"{gestapelt} in den Stapeln");
    }

    /// <summary>
    /// Doppelte Buchführung: Was die Lieferungen über ihre Orte sagen, muss zu dem passen, was Schiffe, Kräne, Halden, Radlader und Kipper
    /// wirklich haben, und zwar jedes einzelne Kilogramm.
    /// </summary>
    internal static void Mengen(Hafen h, Action<string, string> fehler)
    {
        const string was = "Schüttgut stimmt aufs Kilogramm";
        long Laut(Ort ort, int halter) => h.Lieferungen.Sum(l => (long)l.Bei(ort, halter));
        void Gleich(Ort ort, int halter, long ist)
        {
            if (Laut(ort, halter) != ist) fehler(was, $"{ort} {halter}: laut Lieferungen {Laut(ort, halter)} kg, wirklich {ist} kg");
        }
        foreach (var s in h.Schiffe) Gleich(Ort.Schiff, s.Id, s.Menge);
        foreach (var k in h.Krane) Gleich(Ort.Kran, k.Nr, k.Menge);
        foreach (var r in h.Radlader) Gleich(Ort.Radlader, r.Nr, r.Menge);
        foreach (var f in h.Verkehr.Fahrzeuge)
        {
            Gleich(Ort.Fahrzeug, f.Id, f.Menge);
            if (f.Menge > f.Nutzlast || f.Menge > 0 && f.Container != 0) fehler(was, $"Fahrzeug {f.Id} ist überladen");
        }
        for (int n = 0; n < h.Halden.Count; n++) Gleich(Ort.Lager, n, h.Halden[n].Menge);
        long wirklich = h.Schiffe.Sum(s => (long)s.Menge) + h.Krane.Sum(k => (long)k.Menge) + h.Halden.Sum(x => x.Menge) + h.Radlader.Sum(r => (long)r.Menge) + h.Verkehr.Fahrzeuge.Sum(f => (long)f.Menge);
        if (h.MengeGebracht != h.MengeAbgeholt + wirklich) fehler(was, $"{h.MengeGebracht} kg gebracht, {h.MengeAbgeholt} kg abgeholt, {wirklich} kg da");
        foreach (var l in h.Lieferungen)
            if (Enum.GetValues<Ort>().Sum(o => (long)l.An(o)) != l.Menge) fehler(was, $"Lieferung {l.Id}");

        for (int n = 0; n < h.Halden.Count; n++)
        {
            var (halde, p) = (h.Halden[n], h.Plan.Halden[n]);
            double steil = Math.Tan(41.5 * Math.PI / 180); // 40° laut Research (R03) und etwas Spiel
            for (int j = 0; j < p.Tief; j++)
                for (int i = 0; i < p.Breit; i++)
                {
                    bool rand = i == 0 || j == 0 || i == p.Breit - 1 || j == p.Tief - 1;
                    if (halde.Feld(i, j) < 0 || rand && halde.Feld(i, j) != 0) fehler("Die Halde bleibt auf ihrer Fläche und nirgends zu steil", $"{halde.Feld(i, j)} kg auf Feld {i}, {j}");
                    if (i > 0 && Math.Abs(halde.Hoehe(i, j) - halde.Hoehe(i - 1, j)) > steil * Haldenplatz.Raster || j > 0 && Math.Abs(halde.Hoehe(i, j) - halde.Hoehe(i, j - 1)) > steil * Haldenplatz.Raster)
                        fehler("Die Halde bleibt auf ihrer Fläche und nirgends zu steil", $"zu steil bei {i}, {j}");
                }
        }
    }

    /// <summary>Eine Stelle, an der ein Weg so eng umbiegt, dass er neben sich selbst zurückläuft. Gewendet wird nur, wo es dafür einen eigenen Weg gibt.</summary>
    public static string? Knick(Netz netz)
    {
        foreach (var s in netz.Spuren)
        {
            if (s.Wende) continue;
            if (s.Linie.Kehre() is >= 0 and var ab) return $"{s.Name} nach {ab / 1000} m bei {s.Linie.Ort(ab).X / 1000}, {s.Linie.Ort(ab).Y / 1000}";
        }
        return null;
    }

    public static void Strasse(Verkehr v, Action<string, string> fehler)
    {
        var teile = v.Fahrzeuge.Select(f => (F: f, T: v.Teile(f))).ToArray();
        var koerper = v.Fahrzeuge.Select(f => Punkte(v, f)).ToArray();
        for (int i = 0; i < teile.Length; i++)
            for (int k = i + 1; k < teile.Length; k++)
            {
                foreach (var a in teile[i].T)
                    foreach (var b in teile[k].T)
                    {
                        if (a.Spur == b.Spur && a.Von < b.Bis + 1_000 && b.Von < a.Bis + 1_000) fehler("Fahrzeuge halten Abstand", $"{teile[i].F.Id} und {teile[k].F.Id}");
                        if (v.Netz.Spuren[a.Spur].Konflikte.Contains(b.Spur)) fehler("Nie zwei auf Wegen, die sich kreuzen", $"{teile[i].F.Id} und {teile[k].F.Id}");
                    }
                // Unabhängig vom Netz: Kreise von 1,3 m entlang beider Fahrzeuge dürfen sich nicht überschneiden
                if (Math.Abs(koerper[i][0].X - koerper[k][0].X) > 60_000 || Math.Abs(koerper[i][0].Y - koerper[k][0].Y) > 60_000) continue;
                foreach (var p in koerper[i])
                    foreach (var q in koerper[k])
                    {
                        double dx = p.X - q.X, dy = p.Y - q.Y;
                        if (dx * dx + dy * dy >= 2_600.0 * 2_600.0) continue;
                        fehler("Fahrzeuge berühren sich auch nach Maßband nicht", $"{teile[i].F.Id} und {teile[k].F.Id} bei {p.X / 1000}, {p.Y / 1000}");
                        goto naechstes;
                    }
                naechstes:;
            }
    }

    private static List<(int X, int Y)> Punkte(Verkehr v, Fahrzeug f)
    {
        var p = new List<(int, int)>();
        // Die Kreise ragen über Front und Heck hinaus. Im Stand halten Fahrzeuge 2,5 m Abstand, zwei Kreise brauchen 2,6 m. Deshalb zählen die äußersten 10 cm nicht mit.
        var teile = v.Teile(f).ToList();
        for (int i = 0; i < teile.Count; i++)
        {
            var (spur, von, bis) = teile[i];
            if (i == 0) bis -= 100;
            if (i == teile.Count - 1) von += 100;
            for (int s = bis; s > von; s -= 1_300) p.Add(v.Netz.Spuren[spur].Linie.Ort(s));
        }
        return p;
    }

    /// <summary>
    /// Absichtlich schlechtes Netz: ein enges Gitter mit viel zu vielen Fahrzeugen. Hier müssen Warteringe entstehen,
    /// und trotzdem darf niemand für immer stehen bleiben.
    /// </summary>
    public static List<(string, bool, string)> EngesNetz() => EngesNetz(28);

    public static List<(string, bool, string)> EngesNetz(int fahrzeuge)
    {
        const int breit = 4, hoch = 3;
        var knoten = new List<Knoten>();
        var strassen = new List<Strasse>();
        for (int y = 0; y < hoch; y++)
            for (int x = 0; x < breit; x++)
            {
                knoten.Add(new Knoten(x * 52_000, y * 52_000));
                if (x > 0) strassen.Add(new Strasse(y * breit + x - 1, y * breit + x, true, 8_333, 1));
                if (y > 0) strassen.Add(new Strasse((y - 1) * breit + x, y * breit + x, true, 8_333, 1));
            }
        var netz = new Netz(knoten, strassen);
        var v = new Verkehr(netz, [new Fahrzeugart("Lkw", 16_500, 10_000, 8_333, 800)]);
        var strecken = netz.Spuren.Where(s => s.Kreuzung < 0).ToArray();
        uint w = 99;
        int Wuerfel(int n) { w = w * 1664525 + 1013904223; return (int)((w >> 8) % n); }
        void NeuesZiel(Fahrzeug f)
        {
            var s = strecken[Wuerfel(strecken.Length)];
            v.Probeziel(f, s.Id, s.Laenge - 1_000);
        }
        for (int i = 0, n = 0; n < fahrzeuge && i < strecken.Length * 2; i++)
            if (v.Probefahrt(0, strecken[i % strecken.Length].Id, 17_500) is { } f) { NeuesZiel(f); n++; }

        var fehler = new SortedDictionary<string, string>();
        long fahrten = 0, laengster = 0;
        var letzteAnkunft = new SortedDictionary<int, long>();
        foreach (var f in v.Fahrzeuge) letzteAnkunft[f.Id] = 0;
        const long ende = 10L * 24 * Stunde;
        for (long t = 1; t <= ende; t++)
        {
            v.Probeschritt(t);
            foreach (var f in v.Fahrzeuge)
            {
                laengster = Math.Max(laengster, t - letzteAnkunft[f.Id]);
                if (!Verkehr.Angekommen(f)) continue;
                fahrten++;
                letzteAnkunft[f.Id] = t;
                NeuesZiel(f);
            }
            if (t % 97 == 0) Strasse(v, (was, genau) => fehler.TryAdd(was, $"Takt {t}: {genau}"));
        }
        return
        [
            ("Enges Netz: alle Fahrzeuge sind noch da", v.Fahrzeuge.Count == fahrzeuge, $"{v.Fahrzeuge.Count} Fahrzeuge, {fahrten} Fahrten in 10 Tagen auf {strecken.Length} Plätzen"),
            ("Enges Netz: Warteringe entstehen und werden gelöst", v.Ringe > 0, $"{v.Ringe} gelöst, {v.OhneAusweg}-mal nicht im ersten Anlauf"),
            ("Enges Netz: niemand bleibt für immer stehen", laengster < 3 * Stunde, $"längste Zeit bis zum Ziel {laengster * Uhr.TaktMs / 60_000.0:0} min"),
            ("Enges Netz: kein Zusammenstoß", fehler.Count == 0, string.Join("; ", fehler.Select(f => $"{f.Key}: {f.Value}"))),
        ];
    }
}
