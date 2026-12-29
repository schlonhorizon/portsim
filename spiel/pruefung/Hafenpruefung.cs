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
        foreach (var weg in new[] { plan.Einlauf, plan.Auslauf })
            for (int s = 0; s < weg.Laenge; s += 5_000)
            {
                var (x, y) = weg.Ort(s);
                if (x >= 0 && y >= 0 && x <= welt.Karte.Groesse && y <= welt.Karte.Groesse && -welt.Karte.Hoehe(x, y) < plan.Tiefgang + 500) zuFlach++;
            }
        aus.Add(("Das Schiff hat überall genug Wasser unter dem Kiel", zuFlach == 0, $"{zuFlach} Stellen zu flach"));

        var fehler = new SortedDictionary<string, (int Zahl, string Erster)>();
        void Fehler(string was, string genau) => fehler[was] = fehler.TryGetValue(was, out var f) ? (f.Zahl + 1, f.Erster) : (1, $"Takt {welt.Uhr.Takt}: {genau}");

        var angekommen = new SortedDictionary<int, long>();
        long laengsterStand = 0, laengsterWeg = 0;
        double summeWeg = 0;
        int raus = 0, meisteFahrzeuge = 0, meisteImLager = 0;
        string standort = "";
        var uhr = Stopwatch.StartNew();
        var pruefzeit = new Stopwatch();
        const long ende = 30L * 24 * Stunde;
        while (welt.Uhr.Takt < ende)
        {
            try { welt.Schritt(); }
            catch (Exception e) when (e is InvalidOperationException or NullReferenceException) { Fehler("Die Simulation bricht ab", e.Message); break; }
            // Drei Tage lang genau hinsehen, danach in größeren Abständen mit ungerader Schrittweite
            if (welt.Uhr.Takt % (welt.Uhr.Takt < 3 * 24 * Stunde ? 3 : 61) != 0) continue;
            pruefzeit.Start();
            Bestand(h, Fehler);
            Strasse(h.Verkehr, Fehler);
            meisteFahrzeuge = Math.Max(meisteFahrzeuge, h.Verkehr.Fahrzeuge.Count);
            meisteImLager = Math.Max(meisteImLager, h.Container.Count(c => c.Ort == Ort.Lager));
            foreach (var f in h.Verkehr.Fahrzeuge)
            {
                if (f.Tempo > 0 || f.Seit == 0) continue;
                if (f.Grund == Grund.Keiner && welt.Uhr.Takt - f.Seit > 4) Fehler("Jede Wartezeit hat einen Grund", $"Fahrzeug {f.Id}, Aufgabe {f.Aufgabe}");
                bool amKran = f.Aufgabe == Aufgabe.ZumKran && f.Spuren[0] == plan.KranSpur; // dort warten sie auch ohne Schiff
                if (amKran || welt.Uhr.Takt - f.Seit <= laengsterStand) continue;
                laengsterStand = welt.Uhr.Takt - f.Seit;
                standort = $"{f.Aufgabe}, {f.Grund}";
            }
            foreach (var c in h.Container) angekommen.TryAdd(c.Id, c.Erreicht(Station.AnBord));
            foreach (int id in angekommen.Keys.Where(i => h.FindeContainer(i) == null).ToArray())
            {
                long weg = welt.Uhr.Takt - angekommen[id];
                laengsterWeg = Math.Max(laengsterWeg, weg);
                summeWeg += weg;
                raus++;
                angekommen.Remove(id);
            }
            pruefzeit.Stop();
        }
        uhr.Stop();
        double msJeTag = (uhr.Elapsed - pruefzeit.Elapsed).TotalMilliseconds / 30;

        foreach (string was in new[] { "Die Simulation bricht ab", "Kein Container verschwindet oder verdoppelt sich", "Jeder Container ist genau dort, wo er sein soll", "Nur der oberste wird bewegt, keine Lücke im Stapel", "Fahrzeuge halten Abstand", "Fahrzeuge berühren sich auch nach Maßband nicht", "Nie zwei auf Wegen, die sich kreuzen", "Jede Wartezeit hat einen Grund" })
            if (was != "Die Simulation bricht ab" || fehler.ContainsKey(was))
                aus.Add((was, !fehler.ContainsKey(was), fehler.TryGetValue(was, out var f) ? $"{f.Zahl}-mal, zuerst {f.Erster}" : ""));

        long zuAlt = angekommen.Values.Count(t => welt.Uhr.Takt - t > 24 * Stunde);
        aus.Add(("Jeder Container kommt an", h.Ausgeliefert > 3_000 && h.Ausgeliefert == raus && zuAlt == 0 && h.Angekommen == h.Ausgeliefert + h.Container.Count,
            $"{h.Angekommen} gebracht, {h.Ausgeliefert} abgeholt, {h.Container.Count} noch unterwegs, keiner länger als {(double)laengsterWeg / Stunde:0.0} h, im Mittel {summeWeg / Math.Max(1, raus) / Stunde:0.0} h"));
        aus.Add(("Niemand steht länger als 20 Minuten im Verkehr oder am Block", laengsterStand * Uhr.TaktMs / 60_000 < 20, $"{laengsterStand * Uhr.TaktMs / 60_000.0:0.0} min ({standort})"));
        // Auf GitHub teilen sich fremde Aufträge den Prozessor, dort wird die Zeit nur mitgeschrieben
        bool geteilt = Environment.GetEnvironmentVariable("GITHUB_ACTIONS") != null;
        aus.Add((geteilt ? "Rechenzeit je Spieltag (nur mitgeschrieben)" : "Rechenzeit unter 200 ms je Spieltag", geteilt || msJeTag < 200, $"{msJeTag:0} ms, auf Stufe 4 {msJeTag / (86_400.0 / 30) / 10:0.000} % eines Kerns"));
        aus.Add(("Schiffe legen wieder ab", h.Abgefertigt > 100, $"{h.Abgefertigt} Schiffe, Kran wartet {100.0 * h.Kran.Warten / (h.Kran.Warten + h.Kran.Arbeit):0} % der Liegezeit, {h.Stapler.Sum(s => s.Umgestapelt)}-mal umgestapelt, höchstens {meisteImLager} im Lager und {meisteFahrzeuge} Fahrzeuge, {h.Verkehr.Ringe.Sum()} Ringe"));
        return aus;
    }

    private static void Bestand(Hafen h, Action<string, string> fehler)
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
            if (h.Kran.Container == c.Id) halter++;
            halter += h.Verkehr.Fahrzeuge.Count(f => f.Container == c.Id);
            foreach (var s in h.Stapler) if (s.Container == c.Id && s.Phase is Staplerphase.FahrtVoll or Staplerphase.Absetzen && s.Container == c.Id) halter++;
            bool stimmt = c.Ort switch
            {
                Ort.Schiff => h.FindeSchiff(c.Halter)?.Ladung.Contains(c.Id) == true,
                Ort.Kran => h.Kran.Container == c.Id,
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
        foreach (var (spur, von, bis) in v.Teile(f))
            for (int s = bis; s > von; s -= 1_300) p.Add(v.Netz.Spuren[spur].Linie.Ort(s));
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
                knoten.Add(new Knoten($"{x},{y}", x * 52_000, y * 52_000));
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
            ("Enges Netz: Warteringe entstehen und werden gelöst", v.Ringe.Sum() > 0, $"{v.Ringe.Sum()} gelöst, {v.OhneAusweg}-mal nicht im ersten Anlauf"),
            ("Enges Netz: niemand bleibt für immer stehen", laengster < 3 * Stunde, $"längste Zeit bis zum Ziel {laengster * Uhr.TaktMs / 60_000.0:0} min"),
            ("Enges Netz: kein Zusammenstoß", fehler.Count == 0, string.Join("; ", fehler.Select(f => $"{f.Key}: {f.Value}"))),
        ];
    }
}
