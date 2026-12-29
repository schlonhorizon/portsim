using System;
using System.Collections.Generic;
using Portsim.Simulation;

namespace Portsim.Bild;

/// <summary>Sagt in Worten, was mit einer angeklickten Sache los ist: Titel, Zeilen mit Wert und ein Satz zur Lage.</summary>
internal static class Auskunft
{
    internal sealed record Text(string Titel, List<(string Was, string Wert, bool Jetzt)> Zeilen, string Lage);

    private static readonly string[] Stationen = ["Auf dem Schiff", "Am Kran", "Auf der Zugmaschine", "Im Lager", "Auf dem Lkw"];

    public static string Dauer(long takte)
    {
        long s = takte * Uhr.TaktMs / 1000;
        return s < 60 ? $"{s} s" : s < 3600 ? $"{s / 60} min" : $"{s / 3600} h {s / 60 % 60:00} min";
    }

    public static string Nummer(int id) => $"Container {id:0000}";

    public static Text? Zu(Welt welt, (Sache Art, int Id) was, Container? container)
    {
        var h = welt.Hafen!;
        return was.Art switch
        {
            Sache.Container when container != null => Reise(welt, h, container),
            Sache.Fahrzeug when h.Verkehr.Finde(was.Id) is { } f => Fahrzeug(welt, h, f),
            Sache.Schiff when h.FindeSchiff(was.Id) is { } s => Schiff(h, s),
            Sache.Kran => Kran(h),
            Sache.Stapler => Stapler(h, h.Stapler[was.Id]),
            _ => null,
        };
    }

    private static Text Reise(Welt welt, Hafen h, Container c)
    {
        var zeilen = new List<(string, string, bool)>();
        long jetzt = welt.Uhr.Takt;
        for (int i = 0; i < Stationen.Length; i++)
        {
            long von = c.Erreicht((Station)i), bis = c.Erreicht((Station)(i + 1));
            zeilen.Add((Stationen[i], von < 0 ? "–" : Dauer((bis < 0 ? jetzt : bis) - von), von >= 0 && bis < 0));
        }
        string herkunft = $"{c.Gewicht / 1000} t, gebracht von der „{h.Schiffsname(c.Schiff)}“";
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
                return h.Kran.Phase == Kranphase.UeberFahrzeug ? "Der Kran wartet auf eine Zugmaschine." : "Der Kran hebt ihn an Land.";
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
                return c.Abholung > jetzt ? $"Der Lkw fährt in {Dauer(c.Abholung - jetzt)} los." : "Der Lkw kommt, sobald die Straße frei ist.";
        }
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
                Aufgabe.Holen => $"Container holen, Block {h.Plan.Bloecke[f.Block].Name}", Aufgabe.ZumRand => "Container wegbringen", _ => "Keine",
            }, false),
            ("Ladung", f.Container != 0 ? Nummer(f.Container) : "Leer", false),
            ("Tempo", $"{(f.Tempo * 36 + 5_000) / 10_000} km/h", false),
            ("Steht seit", f.Tempo == 0 && f.Seit > 0 ? Dauer(welt.Uhr.Takt - f.Seit) : "–", false),
        };
        return new Text(Name(h, f), z, Fahrzeuglage(h, f));
    }

    private static string Fahrzeuglage(Hafen h, Fahrzeug f)
    {
        if (f.Tempo > 0) return f.Aufgabe == Aufgabe.ZumRand ? "Der Lkw bringt ihn von der Karte." : f.Art == Hafenplan.Zugmaschine ? "Die Zugmaschine fährt." : "Der Lkw fährt.";
        string wer = f.WartetAuf != 0 && h.Verkehr.Finde(f.WartetAuf) is { } g ? Name(h, g) : "ein anderes Fahrzeug";
        return f.Grund switch
        {
            Grund.Vordermann => $"Vor ihm steht: {wer}.",
            Grund.Vorfahrt => $"Vorfahrt hat: {wer}.",
            Grund.KreuzungBesetzt => $"In der Kreuzung ist noch: {wer}.",
            Grund.KeinPlatzDahinter => "Hinter der Kreuzung ist kein Platz.",
            Grund.AufSchiff => "Gerade gibt es kein Schiff zu löschen.",
            Grund.AufKran => "Wartet auf den Kran.",
            Grund.AufStapler => "Wartet auf den Reach Stacker.",
            Grund.AufEinlass => "Am Block stehen schon genug Lkw.",
            Grund.Abfertigung => "Die Papiere werden geprüft.",
            _ => "Fährt gleich los.",
        };
    }

    private static Text Schiff(Hafen h, Schiff s)
    {
        var z = new List<(string, string, bool)> { ("Noch an Bord", s.Ladung.Count == 1 ? "1 Container" : $"{s.Ladung.Count} Container", false), ("Tempo", $"{(s.Tempo * 36 + 5_000) / 10_000} km/h", false) };
        return new Text($"„{h.Schiffsname(s.Id)}“", z, Schiffslage(h, s));
    }

    private static string Schiffslage(Hafen h, Schiff s) => s.Phase switch
    {
        Schiffsphase.Einlauf when s.Grund == Grund.LiegeplatzBesetzt => "Der Liegeplatz ist noch besetzt.",
        Schiffsphase.Einlauf => "Das Schiff läuft ein.",
        Schiffsphase.Heran => "Das Schiff legt an.",
        Schiffsphase.Festmachen => "Das Schiff macht fest.",
        Schiffsphase.Loeschen => "Das Schiff wird gelöscht.",
        Schiffsphase.Losmachen => "Das Schiff macht die Leinen los.",
        Schiffsphase.Ablegen => "Das Schiff legt ab.",
        _ => "Das Schiff fährt leer hinaus.",
    };

    private static Text Kran(Hafen h)
    {
        var k = h.Kran;
        string lage = k.Phase switch
        {
            Kranphase.UeberFahrzeug => "Er wartet auf eine Zugmaschine.",
            Kranphase.Bereit or Kranphase.Greifen when k.Grund == Grund.LagerVoll => "Das Lager ist voll.",
            Kranphase.Bereit => "Gerade gibt es kein Schiff zu löschen.",
            Kranphase.ZumSchiff or Kranphase.SenkenSchiff or Kranphase.Greifen => "Er holt den nächsten Container.",
            Kranphase.HebenLand => "Er hebt den leeren Greifer.",
            _ => "Er hebt einen Container an Land.",
        };
        return new Text("Mobilkran", [("Am Haken", k.Container != 0 ? Nummer(k.Container) : "Leer", false)], lage);
    }

    private static Text Stapler(Hafen h, Stapler s)
    {
        string lage = s.Phase == Staplerphase.Bereit ? "Gerade gibt es nichts zu stapeln."
            : s.Fahrzeug == 0 ? "Er stapelt einen Container um."
            : s.Setzt.Bucht < 0 ? "Er belädt einen Lkw."
            : s.Nimmt.Bucht >= 0 ? "Er räumt einen Container aus dem Weg."
            : "Er bringt einen Container ins Lager.";
        bool hat = s.Phase is Staplerphase.FahrtVoll or Staplerphase.Absetzen;
        return new Text($"Reach Stacker, Block {h.Plan.Bloecke[s.Block].Name}", [("Hält", hat ? Nummer(s.Container) : "Nichts", false), ("Umgestapelt", $"{s.Umgestapelt}-mal", false)], lage);
    }
}
