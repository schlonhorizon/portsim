using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Portsim.Simulation;

namespace Portsim.Bild;

/// <summary>Sagt in Worten, was mit einer angeklickten Sache los ist: Titel, Zeilen mit Wert und ein Satz zur Lage.</summary>
internal static class Auskunft
{
    /// <summary>So viele Zeilen hat die Wartekette höchstens. Was dazwischen liegt, wird zusammengefasst.</summary>
    public const int Kettenzeilen = 5;

    internal sealed record Text(string Titel, List<(string Was, string Wert, bool Jetzt)> Zeilen, string Lage)
    {
        /// <summary>Wer im Weg ist, der Reihe nach bis zur Ursache. Leer, wenn nichts wartet.</summary>
        public List<(Sache Art, int Id, string Wer, string Was, bool Ursache)> Kette { get; init; } = [];
    }

    private static readonly string[] Stationen = ["Auf dem Schiff", "Am Kran", "Auf der Zugmaschine", "Im Lager", "Auf dem Lkw"];

    public static string Dauer(long takte)
    {
        long s = takte * Uhr.TaktMs / 1000;
        return s < 60 ? $"{s} s" : s < 3600 ? $"{s / 60} min" : $"{s / 3600} h {s / 60 % 60:00} min";
    }

    private static readonly NumberFormatInfo Deutsch = new() { NumberGroupSeparator = ".", NumberDecimalSeparator = "," };
    private static string Kg(long kg) => kg.ToString("#,0", Deutsch) + " kg";

    public static string Nummer(int id) => $"Container {id:0000}";

    public static Text? Zu(Welt welt, (Sache Art, int Id) was, Container? container)
    {
        var h = welt.Hafen!;
        Text? text = was.Art switch
        {
            Sache.Container when container != null => Reise(welt, h, container),
            Sache.Fahrzeug when h.Verkehr.Finde(was.Id) is { } f => Fahrzeug(welt, h, f),
            Sache.Schiff when h.FindeSchiff(was.Id) is { } s => Schiff(h, s),
            Sache.Kran => Kran(h, h.Krane[was.Id]),
            Sache.Stapler => Stapler(h, h.Stapler[was.Id]),
            Sache.Radlader => Radlader(h, h.Radlader[was.Id]),
            Sache.Halde => Halde(h, was.Id),
            _ => null,
        };
        if (text == null || (was.Art == Sache.Container && h.FindeContainer(was.Id) == null)) return text;
        return text with { Kette = Kette(h, Ursachen.Kette(h, was.Art, was.Id)) };
    }

    // ------------------------------------------------------------ Wartekette

    private static List<(Sache, int, string, string, bool)> Kette(Hafen h, List<Glied> kette)
    {
        var aus = new List<(Sache, int, string, string, bool)>();
        int n = kette.Count - 1; // das erste Glied ist das Angeklickte selbst
        // Ein Schiff, dessen Kran arbeitet, wartet nicht
        if (n < 1 || (n == 1 && kette[0].Art == Sache.Schiff && kette[1].Grund == Grund.Arbeitet)) return aus;
        for (int i = 1; i <= n; i++)
        {
            if (n > Kettenzeilen && i == 3)
            {
                int weitere = n - 4;
                aus.Add((Sache.Nichts, 0, $"… {weitere} weitere dazwischen", "", false));
                i += weitere;
            }
            var g = kette[i];
            aus.Add((g.Art, g.Id, Wer(h, g), Was(h, g), i == n));
        }
        return aus;
    }

    private static string Wer(Hafen h, Glied g) => g.Art switch
    {
        Sache.Container => Nummer(g.Id),
        Sache.Fahrzeug => h.Verkehr.Finde(g.Id) is { } f ? Name(h, f) : "Fahrzeug",
        Sache.Schiff => $"„{h.Schiffsname(g.Id)}“",
        Sache.Kran => $"Mobilkran {g.Id + 1}",
        Sache.Radlader => $"Radlader {g.Id + 1}",
        _ => $"Reach Stacker {g.Id + 1}",
    };

    /// <summary>Was ein Fahrzeug oder ein Kran mit Schüttgut bewegt, sonst null.</summary>
    private static string? Gut(Hafen h, Fahrzeug? f) => f is { Nutzlast: > 0 } ? h.Verkehr.Arten[f.Art].Laedt : null;
    private static string? Gut(Hafen h, Kran k) => h.Plan.Krane[k.Nr].Halde >= 0 ? h.Plan.Krane[k.Nr].Ware : null;

    private static string Was(Hafen h, Glied g) => g.Grund switch
    {
        Grund.Vordermann => g.Art == Sache.Schiff ? "wartet hinter einem anderen Schiff" : "steht hinter einem anderen Fahrzeug",
        Grund.Vorfahrt => "muss Vorfahrt gewähren",
        Grund.KreuzungBesetzt => "die Kreuzung ist noch besetzt",
        Grund.KeinPlatzDahinter => "hinter der Kreuzung ist kein Platz",
        Grund.AufSchiff => g.Art == Sache.Container ? "ist noch auf dem Schiff" : "wartet auf ein Schiff",
        Grund.AufKran => g.Art == Sache.Schiff ? $"wird gelöscht, noch {Bord(h.FindeSchiff(g.Id)!)} an Bord" : "wartet auf den Kran",
        Grund.AufStapler => g.Art == Sache.Stapler ? "ein anderer ist im Weg" : "wartet auf den Reach Stacker",
        Grund.Staplerweg => g.Art == Sache.Stapler ? "lässt ein Fahrzeug vorbei" : "lässt einen Reach Stacker über die Straße",
        Grund.KeinHalteplatz => "am Block ist kein Halteplatz frei",
        Grund.AufZugmaschine => "wartet auf eine Zugmaschine",
        Grund.AufEinlass => Gut(h, h.Verkehr.Finde(g.Id)) != null ? "an der Halde ist kein Platz frei" : "am Block stehen schon genug Lkw",
        Grund.AufLader => "wartet auf den Radlader",
        Grund.LiegeplatzBesetzt => "kein Liegeplatz frei",
        Grund.FahrwasserBesetzt => "das Fahrwasser ist besetzt",
        Grund.LagerVoll => g.Art == Sache.Kran && Gut(h, h.Krane[g.Id]) != null ? "die Halde ist voll" : "das Lager ist voll",
        Grund.AufLkw => "wartet auf den Lkw",
        Grund.AufTermin => "wartet auf die Abholung",
        Grund.Abfertigung => "die Papiere werden geprüft",
        Grund.KeineArbeit => g.Art == Sache.Fahrzeug ? "steht auf dem Abstellplatz" : "hat nichts zu tun",
        Grund.Wartering => "hier schließt sich der Kreis",
        Grund.Arbeitet => g.Art switch
        {
            Sache.Kran when Gut(h, h.Krane[g.Id]) is { } gut => h.Krane[g.Id].Phase is Kranphase.ZumSchiff or Kranphase.SenkenSchiff or Kranphase.Greifen ? $"greift {gut} aus dem Schiff" : $"schüttet {gut} auf die Halde",
            Sache.Radlader => "belädt gerade einen Kipper",
            Sache.Kran => h.Krane[g.Id].Phase is Kranphase.ZumSchiff or Kranphase.SenkenSchiff or Kranphase.Greifen ? "holt den nächsten Container" : "hebt gerade einen Container",
            Sache.Stapler => Arbeit(h, h.Stapler[g.Id]),
            Sache.Schiff => h.FindeSchiff(g.Id)?.Phase == Schiffsphase.Losmachen ? "macht die Leinen los" : "macht gerade fest",
            _ => "wird gerade bewegt",
        },
        _ => g.Art == Sache.Schiff ? h.FindeSchiff(g.Id)?.Phase switch { Schiffsphase.Heran => "legt gerade an", Schiffsphase.Ablegen => "legt gerade ab", Schiffsphase.Auslauf => "fährt gerade hinaus", _ => "läuft gerade ein" }
            : g.Art == Sache.Fahrzeug ? Fahrt(h.Verkehr.Finde(g.Id)) : "ist unterwegs",
    };

    private static string Fahrt(Fahrzeug? f) => f?.Aufgabe switch
    {
        Aufgabe.ZumKran => "fährt gerade zum Kran", Aufgabe.ZumLager => "bringt gerade einen Container ins Lager", Aufgabe.ZumTor => "fährt gerade zum Tor",
        Aufgabe.Holen => "fährt gerade zum Block", Aufgabe.Laden => "fährt gerade zur Halde", Aufgabe.ZumRand => "fährt gerade hinaus", Aufgabe.Abstellen => "fährt zum Abstellplatz", _ => "fährt gerade",
    };

    private static string Arbeit(Hafen h, Stapler s) => s.Container == 0 ? s.ZielBlock >= 0 ? $"fährt zu Block {h.Plan.Bloecke[s.ZielBlock].Name}" : "fährt schon zum nächsten Halteplatz"
        : s.Fahrzeug == 0 ? "räumt für den nächsten Lkw frei"
        : s.Setzt.Bucht < 0 ? "belädt gerade einen Lkw" : s.Nimmt.Bucht >= 0 ? "räumt einen Container aus dem Weg" : "lädt eine Zugmaschine ab";

    private static string Bord(Schiff s) => s.Menge > 0 ? Kg(s.Menge) : s.Ladung.Count.ToString();

    private static Text Reise(Welt welt, Hafen h, Container c)
    {
        var zeilen = new List<(string, string, bool)>();
        long jetzt = welt.Uhr.Takt;
        for (int i = 0; i < Stationen.Length; i++)
        {
            long von = c.Erreicht((Station)i), bis = c.Erreicht((Station)(i + 1));
            zeilen.Add((Stationen[i], von < 0 ? "–" : Dauer((bis < 0 ? jetzt : bis) - von), von >= 0 && bis < 0));
        }
        string herkunft = c.Schiff == 0 ? $"{c.Gewicht / 1000} t, stand schon zu Beginn hier" : $"{c.Gewicht / 1000} t, gebracht von der „{h.Schiffsname(c.Schiff)}“";
        return new Text($"{Nummer(c.Id)}\n{herkunft}", zeilen, Lage(jetzt, h, c));
    }

    private static string Lage(long jetzt, Hafen h, Container c)
    {
        if (c.Erreicht(Station.Weg) >= 0) return "Er hat die Karte verlassen.";
        switch (c.Ort)
        {
            case Ort.Schiff:
                var s = h.FindeSchiff(c.Halter)!;
                if (s.Phase != Schiffsphase.Loeschen) return Schiffslage(h, s);
                int davor = s.Ladung.Count - 1;
                for (int i = 0; i < s.Ladung.Count; i++) if (s.Ladung[i] == c.Id) davor = s.Ladung.Count - 1 - i;
                return davor > 1 ? $"Er wartet auf den Kran. Vorher sind noch {davor} andere dran." : davor == 1 ? "Er wartet auf den Kran. Vorher ist noch einer dran." : "Der Kran holt ihn als Nächsten.";
            case Ort.Kran:
                return h.Krane[Kranvon(h, c.Id)].Phase == Kranphase.UeberFahrzeug ? "Der Kran wartet auf eine Zugmaschine." : "Der Kran hebt ihn an Land.";
            case Ort.Fahrzeug:
                return Fahrzeuglage(h, h.Verkehr.Finde(c.Halter)!);
            case Ort.Stapler:
                return "Der Reach Stacker bewegt ihn.";
            default:
                var lkw = Bestellter(h, c.Id);
                if (lkw != null) return lkw.Aufgabe switch
                {
                    Aufgabe.ZumTor => "Der Lkw ist unterwegs zum Tor.",
                    Aufgabe.AmTor => "Der Lkw steht am Tor.",
                    _ when lkw.Tempo > 0 || !Verkehr.Angekommen(lkw) => "Der Lkw fährt zum Block.",
                    _ => "Der Lkw steht am Block und wartet auf den Reach Stacker.",
                };
                return c.Termin > jetzt ? $"Abholung angemeldet in {Dauer(c.Termin - jetzt)}. Das kann sich etwas verschieben." : "Die Abholung ist fällig, der Lkw hat Verspätung.";
        }
    }

    private static int Kranvon(Hafen h, int container)
    {
        foreach (var k in h.Krane) if (k.Container == container) return k.Nr;
        return 0;
    }

    private static Fahrzeug? Bestellter(Hafen h, int container)
    {
        foreach (var f in h.Verkehr.Fahrzeuge) if (Hafen.Bestellt(f) == container) return f;
        return null;
    }

    private static string Name(Hafen h, Fahrzeug f) => $"{h.Verkehr.Arten[f.Art].Name} {f.Id}";

    private static Text Fahrzeug(Welt welt, Hafen h, Fahrzeug f)
    {
        var z = new List<(string, string, bool)>
        {
            ("Aufgabe", f.Aufgabe switch
            {
                Aufgabe.ZumKran => "Zum Kran", Aufgabe.ZumLager => $"Zum Block {h.Plan.Bloecke[f.Block].Name}", Aufgabe.ZumTor => "Zum Tor", Aufgabe.AmTor => "Am Tor",
                Aufgabe.Holen => $"Container holen, Block {h.Plan.Bloecke[f.Block].Name}", Aufgabe.Laden => $"{Gut(h, f)} holen", Aufgabe.ZumRand => $"{Gut(h, f) ?? "Container"} wegbringen", Aufgabe.Abstellen => "Zum Abstellplatz", _ => "Keine",
            }, false),
            ("Ladung", f.Container != 0 ? Nummer(f.Container) : f.Menge > 0 ? Kg(f.Menge) : "Leer", false),
            ("Tempo", $"{(f.Tempo * 36 + 5_000) / 10_000} km/h", false),
            ("Steht seit", f.Tempo == 0 && f.Seit > 0 ? Dauer(welt.Uhr.Takt - f.Seit) : "–", false),
        };
        if (f.Nutzlast > 0) z.Insert(2, ("Voll bei", Kg(f.Nutzlast), false));
        return new Text(Name(h, f), z, Fahrzeuglage(h, f));
    }

    private static string Fahrzeuglage(Hafen h, Fahrzeug f)
    {
        if (f.Tempo > 0) return Gut(h, f) is { } gut ? f.Menge > 0 ? $"Der Kipper bringt den {gut} von der Karte." : "Der Kipper fährt." : f.Aufgabe == Aufgabe.ZumRand ? "Der Lkw bringt ihn von der Karte." : f.Art == h.Plan.Zugmaschine ? "Die Zugmaschine fährt." : "Der Lkw fährt.";
        string wer = f.WartetAuf != 0 && h.Verkehr.Finde(f.WartetAuf) is { } g ? Name(h, g) : "ein anderes Fahrzeug";
        return f.Grund switch
        {
            Grund.Staplerweg when f.WartetAuf < 0 => $"Reach Stacker {-f.WartetAuf} fährt gerade über die Straße.",
            Grund.KeineArbeit => "Steht auf dem Abstellplatz, bis ein Kran sie braucht.",
            Grund.AufStapler when f.Stapler >= 0 => $"Wartet auf Reach Stacker {f.Stapler + 1}.",
            Grund.Vordermann => $"Vor ihm steht: {wer}.",
            Grund.Vorfahrt => $"Vorfahrt hat: {wer}.",
            Grund.KreuzungBesetzt => $"In der Kreuzung ist noch: {wer}.",
            Grund.KeinPlatzDahinter => $"Hinter der Kreuzung ist kein Platz. Dort steht: {wer}.",
            Grund.AufSchiff => "Gerade gibt es kein Schiff zu löschen.",
            Grund.AufKran => "Wartet auf den Kran.",
            Grund.AufStapler => "Wartet auf den Reach Stacker.",
            Grund.AufEinlass => f.Nutzlast > 0 ? "An der Halde ist kein Platz frei." : "Am Block stehen schon genug Lkw.",
            Grund.AufLader when h.Radlader[f.Block - h.Plan.Bloecke.Length].Fahrzeug == f.Id => "Der Radlader belädt ihn.",
            Grund.AufLader => "Wartet auf den Radlader.",
            Grund.Abfertigung => "Die Papiere werden geprüft.",
            _ => "Fährt gleich los.",
        };
    }

    private static Text Schiff(Hafen h, Schiff s)
    {
        if (h.FahrplanVon(s.Id).Ware != Hafenplan.Container)
        {
            var teile = new List<(string, string, bool)> { ("Tempo", $"{(s.Tempo * 36 + 5_000) / 10_000} km/h", false) };
            if (h.Lieferungen.FirstOrDefault(l => l.Schiff == s.Id) is { } l) teile.AddRange(Verteilung(l));
            else teile.Add(("Noch an Bord", "Nichts", false));
            return new Text($"„{h.Schiffsname(s.Id)}“", teile, Schiffslage(h, s));
        }
        var z = new List<(string, string, bool)> { ("Noch an Bord", s.Ladung.Count == 1 ? "1 Container" : $"{s.Ladung.Count} Container", false), ("Tempo", $"{(s.Tempo * 36 + 5_000) / 10_000} km/h", false) };
        return new Text($"„{h.Schiffsname(s.Id)}“", z, Schiffslage(h, s));
    }

    /// <summary>Eine Lieferung liegt an mehreren Orten zugleich. Zusammen ergibt es immer die ganze Menge.</summary>
    private static List<(string, string, bool)> Verteilung(Lieferung l) =>
    [
        ("Geliefert", Kg(l.Menge), false),
        ("Noch an Bord", Kg(l.An(Ort.Schiff)), false),
        ("Auf der Halde", Kg(l.An(Ort.Lager)), false),
        ("Am Kran und im Radlader", Kg(l.An(Ort.Kran) + l.An(Ort.Radlader)), false),
        ("Auf Kippern", Kg(l.An(Ort.Fahrzeug)), false),
        ("Schon abgefahren", Kg(l.An(Ort.Weg)), false),
    ];

    private static Text Halde(Hafen h, int nr)
    {
        var (halde, p) = (h.Halden[nr], h.Plan.Halden[nr]);
        int hoch = 0;
        for (int j = 0; j < p.Tief; j++) for (int i = 0; i < p.Breit; i++) hoch = Math.Max(hoch, halde.Hoehe(i, j));
        var zeilen = new List<(string, string, bool)> { ("Liegt hier", Kg(halde.Menge), false), ("Höchste Stelle", $"{hoch / 1000},{hoch % 1000 / 100} m", false) };
        // Woher es stammt, die älteste Lieferung zuerst. Sie wird auch zuerst abgefahren.
        foreach (var l in h.Lieferungen.Where(l => l.Bei(Ort.Lager, nr) > 0))
            zeilen.Add((l.Schiff == 0 ? "Anfangsbestand" : $"Von der „{h.Schiffsname(l.Schiff)}“", Kg(l.Bei(Ort.Lager, nr)), false));
        int kipper = h.Verkehr.Fahrzeuge.Count(f => f.Nutzlast > 0 && f.Aufgabe is Aufgabe.ZumTor or Aufgabe.AmTor or Aufgabe.Laden && f.Block == h.Plan.Lager(nr));
        string lage = halde.Menge <= p.Grundstock + h.Verkehr.Arten[h.Plan.Kipper].Nutzlast ? $"Es ist fast nichts mehr da. Bis zum nächsten Schiff kommen keine Kipper." : kipper == 0 ? "Der nächste Kipper ist noch nicht bestellt." : kipper == 1 ? "Ein Kipper ist hierher unterwegs oder wird beladen." : $"{kipper} Kipper sind hierher unterwegs oder werden beladen.";
        return new Text(p.Name, zeilen, lage);
    }

    private static Text Radlader(Hafen h, Radlader r)
    {
        string lage = r.Grund == Grund.AufLkw ? "Er wartet mit voller Schaufel auf den Kipper." : r.Phase switch
        {
            Laderphase.Bereit => "Gerade ist kein Kipper da.",
            Laderphase.ZurHalde => "Er fährt zur Halde.",
            Laderphase.Aufnehmen => "Er füllt die Schaufel.",
            Laderphase.ZumLkw => "Er fährt zum Kipper.",
            _ => "Er kippt die Schaufel aus.",
        };
        return new Text($"Radlader {r.Nr + 1}", [("In der Schaufel", r.Menge > 0 ? Kg(r.Menge) : "Nichts", false), ("Belädt", h.Verkehr.Finde(r.Fahrzeug) is { } f ? Name(h, f) : "Niemanden", false), ("Schaufeln für ihn", r.Fahrzeug != 0 ? r.Schaufeln.ToString() : "–", false)], lage);
    }

    private static string Schiffslage(Hafen h, Schiff s) => s.Phase switch
    {
        Schiffsphase.Einlauf when s.Grund == Grund.LiegeplatzBesetzt => h.Plan.Krane.Count(k => k.Ware == h.FahrplanVon(s.Id).Ware) == 1 ? "Der Liegeplatz ist noch besetzt." : "Beide Liegeplätze sind noch besetzt.",
        Schiffsphase.Einlauf or Schiffsphase.Losmachen when s.Grund == Grund.FahrwasserBesetzt => $"Vor dem Kai fährt gerade die „{h.Schiffsname(s.WartetAuf)}“.",
        Schiffsphase.Einlauf when s.Grund == Grund.Vordermann && s.Tempo == 0 => $"Davor wartet die „{h.Schiffsname(s.WartetAuf)}“.",
        Schiffsphase.Einlauf => "Das Schiff läuft ein.",
        Schiffsphase.Heran => "Das Schiff legt an.",
        Schiffsphase.Festmachen => "Das Schiff macht fest.",
        Schiffsphase.Loeschen => "Das Schiff wird gelöscht.",
        Schiffsphase.Losmachen => "Das Schiff macht die Leinen los.",
        Schiffsphase.Ablegen => "Das Schiff legt ab.",
        _ => "Das Schiff fährt leer hinaus.",
    };

    private static Text Kran(Hafen h, Kran k)
    {
        if (Gut(h, k) is { } gut)
        {
            string tut = k.Phase switch
            {
                Kranphase.Bereit or Kranphase.Greifen when k.Grund == Grund.LagerVoll => "Die Halde ist voll. Er wartet, bis Kipper etwas abgefahren haben.",
                Kranphase.Bereit => "Gerade gibt es kein Schiff zu löschen.",
                Kranphase.ZumSchiff or Kranphase.SenkenSchiff or Kranphase.Greifen => $"Er holt {gut} aus dem Schiff.",
                Kranphase.HebenLand => "Er hebt den leeren Greifer.",
                Kranphase.Loesen => $"Er schüttet {gut} auf die Halde.",
                _ => $"Er bringt {gut} zur Halde.",
            };
            return new Text($"Mobilkran {k.Nr + 1}", [("Im Greifer", k.Menge > 0 ? Kg(k.Menge) : "Leer", false)], tut);
        }
        string lage = k.Phase switch
        {
            Kranphase.UeberFahrzeug => "Er wartet auf eine Zugmaschine.",
            Kranphase.Bereit or Kranphase.Greifen when k.Grund == Grund.LagerVoll => $"Das Lager ist voll. {h.Plan.Reserve} Plätze je Block bleiben frei, damit umgestapelt werden kann.",
            Kranphase.Bereit or Kranphase.Greifen when k.Grund == Grund.KeinHalteplatz => "Am Block ist kein Halteplatz frei.",
            Kranphase.Bereit => "Gerade gibt es kein Schiff zu löschen.",
            Kranphase.ZumSchiff or Kranphase.SenkenSchiff or Kranphase.Greifen => "Er holt den nächsten Container.",
            Kranphase.HebenLand => "Er hebt den leeren Greifer.",
            _ => "Er hebt einen Container an Land.",
        };
        return new Text($"Mobilkran {k.Nr + 1}", [("Am Haken", k.Container != 0 ? Nummer(k.Container) : "Leer", false)], lage);
    }

    private static Text Stapler(Hafen h, Stapler s)
    {
        string lage = s.WartetAuf < 0 ? $"Reach Stacker {-s.WartetAuf} ist ihm im Weg."
            : s.WartetAuf > 0 && h.Verkehr.Finde(s.WartetAuf) is { } vor ? $"Er will über die Straße und wartet auf: {Name(h, vor)}."
            : s.Phase == Staplerphase.Bereit ? "Gerade gibt es nichts zu stapeln."
            : s.Container == 0 ? s.ZielBlock >= 0 ? $"Er fährt zu Block {h.Plan.Bloecke[s.ZielBlock].Name}." : "Er fährt schon zum nächsten Halteplatz."
            : s.Fahrzeug == 0 ? "Er räumt schon frei, was der nächste Lkw abholt."
            : s.Setzt.Bucht < 0 ? "Er belädt einen Lkw."
            : s.Nimmt.Bucht >= 0 ? "Er räumt einen Container aus dem Weg."
            : "Er bringt einen Container ins Lager.";
        bool hat = s.Phase is Staplerphase.FahrtVoll or Staplerphase.Absetzen;
        string wo = s.ZielBlock >= 0 ? $"{h.Plan.Bloecke[s.Block].Name} nach {h.Plan.Bloecke[s.ZielBlock].Name}" : h.Plan.Bloecke[s.Block].Name;
        return new Text($"Reach Stacker {s.Nr + 1}", [("Block", wo, false), ("Hält", hat ? Nummer(s.Container) : "Nichts", false), ("Umgestapelt", $"{s.Umgestapelt}-mal", false)], lage);
    }
}
