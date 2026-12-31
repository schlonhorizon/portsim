using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

// „Warum?“ für alles, was wartet
public sealed partial class Hafen
{
    /// <summary>Warum steht dieses Fahrzeug? Leer nur, wenn es fährt oder arbeitet.</summary>
    public Grund Warum(Fahrzeug f)
    {
        if (f.Faehrt)
        {
            if (f.Tempo > 0) return default;
            int wer = Felder.Haelt(f);
            return new(Grundart.Vorfahrt, wer);
        }
        switch (f.Phase)
        {
            case Phase.InArbeit: return new(f.FertigUm > 0 ? Grundart.WirdEntladen : f.Container != null ? Grundart.WirdEntladen : Grundart.WirdBeladen);
            case Phase.Arbeitet: return new(Grundart.Arbeitet);
            case Phase.Anfahrt when f.Grund.Leer || f.Grund.Art is Grundart.KeinAuftrag or Grundart.Arbeitet: return new(Grundart.NachbarIstDran, f.Partner);
            case Phase.AmLager or Phase.AnLadung when f.Grund.Leer: return f.Partner >= 0 ? new(Grundart.WartetAufGeraet, f.Partner) : new(Grundart.KeinGeraet, AnlageAm(f.Ort)?.Nr ?? -1, Geraet(PlatzVon(f)));
            case Phase.AmKran when f.Grund.Leer: return new(Grundart.WartetAufKran, f.Ziel);
            // Gerade erst fertig geworden und noch nicht an der Reihe gewesen
            default: return f.Grund.Leer ? new(Grundart.NachbarIstDran, -1) : f.Grund;
        }
    }

    public Grund Warum(Kran k) => k.Phase is Anlagenphase.WirdGeraeumt or Anlagenphase.WirdAbgerissen && k.Schiff == null ? new(Grundart.WirdAbgerissen, k.Nr) : k.Grund;

    public Grund Warum(Schiff s)
    {
        switch (s.Phase)
        {
            case Schiffsphase.LegtAn: return new(Grundart.SchiffLegtAn, s.Nr);
            case Schiffsphase.LegtAb: return new(Grundart.SchiffLegtAb, s.Nr);
            case Schiffsphase.Entlaedt:
                // Weiß der Kran gerade nicht wohin mit der Ladung, wartet das Schiff aus demselben Grund
                var k0 = Kran(s.Kran)!;
                if (k0.Wahl.Art != Wegart.Keiner || k0.Zustand != Kranphase.Frei) return new(Grundart.WirdEntladenVon, s.Kran);
                return s.OhnePlatz > 0 ? new(Grundart.KeinPlatzFuerLadung, s.Ware, s.OhnePlatz) : k0.Wahl.Satz.Leer ? new(Grundart.WirdEntladenVon, s.Kran) : k0.Wahl.Satz;
        }
        bool passt = false;
        foreach (var a in Anlagen) passt |= a is Kran k && k.Greifer != Stueck(s.Ware);
        return new(Grundart.KeinLiegeplatz, passt ? 1 : 0, s.Ware);
    }

    /// <summary>Warum ein Lkw noch auf der Straße steht.</summary>
    public Grund Warum(Abholung a)
    {
        if (_einfahrten.Count == 0 || _ausfahrten.Count == 0) return new(Grundart.KeineZufahrt);
        if (Verfuegbar(a.Ware) == 0) return new(Grundart.NichtsAbzuholen, a.Ware);
        // Liegt die Ware nur dort, wo ein Gerät fehlt?
        int fehlt = -1;
        bool geht = false;
        foreach (var b in Anlagen)
            if (b is Kran k && DirektMoeglich(k, a.Ware)) geht = true;
            else if (b is Lager or Halde && b.Steht && Hat(b, a.Ware, out _)) { if (Anzahl(GeraetVon(b)) == 0) fehlt = b.Nr; else geht = true; }
        if (fehlt >= 0 && !geht) return new(Grundart.KeinGeraet, fehlt, GeraetVon(Anlage(fehlt)!));
        foreach (var e in _einfahrten) if (!Besetzt.Hat(e.Nummer)) return new(LkwZiel(a.Ware, e.Nummer, out _, out _) ? Grundart.EinfahrtBesetzt : Grundart.HofVoll);
        return new(Grundart.EinfahrtBesetzt);
    }

    // ---------------------------------------------------------------- In Worten

    private static string Zahlwort(int n) => n.ToString();
    private static string Tonnen(int kg) { long t = ((long)kg + 999) / 1000; return (t >= 10_000 ? t / 1000 + "." + (t % 1000).ToString("000") : t.ToString()) + " t"; }
    public static string Mehrzahl(int art) => art switch { Fahrzeugart.Zug => "Zugmaschinen", Fahrzeugart.Portal => "Portalhubwagen", _ => Fahrzeugart.Alle[art].Name };
    private string Name(int nr) => nr == Abfahrt ? "Kunden-Lkw" : Anlage(nr)?.Name ?? "?";
    private string Wer(int nr) => nr >= 100_000 ? "ein Container am Boden" : Nummer(nr)?.Name ?? "ein anderes Fahrzeug";

    /// <summary>Wer steht auf diesem Halteplatz im Weg?</summary>
    private string WerSteht(int platz)
    {
        foreach (var f in Fahrzeuge) if (f.Ort == platz) return f.Name;
        return Boden.Hat(platz) ? "Ein Container am Boden" : AnlageAm(platz)?.Name ?? "Etwas";
    }

    /// <summary>Der Grund als kurzer Satz.</summary>
    public string Text(Grund g)
    {
        switch (g.Art)
        {
            case Grundart.Keiner: return "";
            case Grundart.KeinAuftrag: return "Kein Auftrag";
            case Grundart.FaehrtHeim: return "Fährt zum Stellplatz";
            case Grundart.WirdBeladen: return "Wird beladen";
            case Grundart.WirdEntladen: return "Wird entladen";
            case Grundart.Arbeitet: return "Arbeitet";
            case Grundart.WirdVerkauft: return "Wird verkauft";
            case Grundart.WartetAufKran: return $"Wartet auf {Name(g.A)}";
            case Grundart.KranHatNichts: return $"{Name(g.A)} hat gerade nichts dafür";
            case Grundart.KranplatzBesetzt: return $"Unter {Name(g.A)} ist kein Platz frei";
            case Grundart.LagerplatzBesetzt: return $"Kein freier Halteplatz an {Name(g.A)}";
            case Grundart.LadeplatzBesetzt: return $"Kein erreichbarer Halteplatz an {Name(g.A)}";
            case Grundart.StapelVoll: return $"Freie Stapel in {Name(g.A)} sind gerade besetzt";
            case Grundart.WartetAufGeraet: return $"Wartet auf {Wer(g.A)}";
            case Grundart.KeinGeraet: return g.B >= 0 && Anzahl(g.B) == 0 ? $"Es fehlt ein {Fahrzeugart.Alle[g.B].Name}" : $"Kein {Fahrzeugart.Alle[Math.Max(0, g.B)].Name} frei";
            case Grundart.WegVersperrt: return $"{WerSteht(g.A)} versperrt den Weg";
            case Grundart.WuerdeEinsperren: return $"Würde {Wer(g.A)} einsperren";
            case Grundart.SpaeterFrei: return "Der Weg ist erst später frei";
            case Grundart.KeinWeg: return $"Kein Weg dorthin";
            case Grundart.PlatzFreigehalten: return $"Lässt {Wer(g.A)} vor";
            case Grundart.Vorfahrt: return g.A >= 0 ? $"{Wer(g.A)} hat Vorfahrt" : "Lässt andere vorbei";
            case Grundart.KeinLagerFrei: return $"Kein Lager hat Platz für {Ware(g.A).Name}";
            case Grundart.HeimBesetzt: return "Der eigene Stellplatz ist noch nicht frei";
            case Grundart.AusfahrtBesetzt: return "Die Ausfahrt ist nicht frei";
            case Grundart.NachbarIstDran: return "Fährt gleich los";
            case Grundart.HeimwegFehlt: return $"Kommt von {Name(g.A)} nicht zurück zum Stellplatz";
            case Grundart.GeraetKommtNicht: return $"{Mehrzahl(g.B)} kommen nicht zu {Name(g.A)}";
            case Grundart.KeinSchiff: return "Kein Schiff da";
            case Grundart.SchiffLegtAn: return "Das Schiff legt an";
            case Grundart.SchiffLegtAb: return "Das Schiff legt ab";
            case Grundart.KranArbeitet: return "Entlädt";
            case Grundart.WartetAufFahrzeug: return $"Wartet auf {Fahrzeugart.Alle[g.B].Name}";
            case Grundart.BodenVoll: return "Wartet auf Portalhubwagen, alle Plätze am Boden sind voll";
            case Grundart.KranWartetAufKunde: case Grundart.KeinKundeDa: return "Wartet auf den Lkw eines Kunden";
            case Grundart.AuslegerImWeg: return $"Wartet, bis der Ausleger von {Name(g.A)} weg ist";
            case Grundart.KeinZiel: return "Kein Ziel in der Nähe";
            case Grundart.WirdAbgerissen: return $"{Name(g.A)} wird abgerissen";
            case Grundart.Gesperrt: return g.A == -2 ? "Alle Wege sind gesperrt" : "Gesperrt";
            case Grundart.FalscheSorte: return $"{Name(g.A)} ist {Ware(g.B).Name}";
            case Grundart.BrauchtStrom: return $"{Name(g.A)} hat keinen Strom für {Ware(g.B).Name}";
            case Grundart.BrauchtDach: return $"{Ware(g.B).Name} muss trocken liegen";
            case Grundart.NimmtNichts: return $"{Name(g.A)} nimmt nichts an";
            case Grundart.WirdGeraeumt: return $"{Name(g.A)} wird geräumt";
            case Grundart.ImBau: return $"{Name(g.A)} ist noch im Bau";
            case Grundart.Voll: return $"{Name(g.A)} ist voll";
            case Grundart.FehltGeraet: return $"Braucht {Mehrzahl(g.B)}";
            case Grundart.FehltGeraetFuer: return $"Für {Name(g.A)} fehlen {Mehrzahl(g.B)}";
            case Grundart.PasstNicht: return $"{Name(g.A)} geht dafür nicht";
            case Grundart.NichtDirekt: return $"{Ware(g.B).Name} geht immer ins Lager";
            case Grundart.NurContainer: return $"{Name(g.A)} ist nur für Container";
            case Grundart.NurSchuettgut: return $"{Name(g.A)} ist nur für Schüttgut";
            case Grundart.Bevorzugt: return $"{Name(g.A)}, vom Spieler bevorzugt";
            case Grundart.KundeWartet: return "Direkt in den Lkw, der Kunde wartet schon";
            case Grundart.InReichweite: return $"{Name(g.A)} liegt in Reichweite";
            case Grundart.KuerzesterWeg: return $"{Name(g.A)} hat den kürzesten Weg";
            case Grundart.EinzigerWeg: return g.A == Abfahrt ? "Nur direkt in den Lkw des Kunden" : $"Nur {Name(g.A)} kommt infrage";
            case Grundart.Stattdessen: return $"{Text(Ursache(g))}, deshalb {Name(g.A)}";
            case Grundart.KeinLiegeplatz: return g.A == 1 ? "Kein Liegeplatz frei" : $"Kein Kran für {Ware(g.B).Name}";
            case Grundart.WirdEntladenVon: return $"Wird von {Name(g.A)} entladen";
            case Grundart.KeinPlatzFuerLadung: return $"Kein Platz für {(Stueck(g.A) ? g.B + " Container" : Tonnen(g.B))}";
            case Grundart.NichtsAbzuholen: return $"Nichts abzuholen: {Ware(g.A).Name}";
            case Grundart.HofVoll: return "Am Ziel ist noch kein Platz";
            case Grundart.EinfahrtBesetzt: return "Die Einfahrt ist besetzt";
            case Grundart.KeineZufahrt: return "Es gibt keine Zufahrt";
            default: return g.Art.ToString();
        }
    }

    /// <summary>Weshalb das bessere Ziel nicht ging, mit der Sorte, die dort liegt.</summary>
    private Grund Ursache(Grund g)
    {
        var art = (Grundart)g.C;
        int b = -1;
        if (Anlage(g.B) is { } a)
        {
            if (art == Grundart.FalscheSorte && a is Halde h) b = h.Ware >= 0 ? h.Ware : h.ReserviertFuer;
            // Der Satz bleibt stehen, auch wenn die Halde inzwischen leer ist
            if (art == Grundart.FalscheSorte && b < 0) return new(Grundart.NimmtNichts, g.B);
            if (art == Grundart.FehltGeraet) return new(Grundart.FehltGeraetFuer, g.B, a is Lager { Portal: true } ? Fahrzeugart.Portal : a is Lager ? Fahrzeugart.Zug : Fahrzeugart.Mulde);
            if (art == Grundart.BrauchtStrom || art == Grundart.BrauchtDach) return new(Grundart.PasstNicht, g.B);
            if (art == Grundart.KeinWeg) return new(Grundart.PasstNicht, g.B);
        }
        return new(art, g.B, b);
    }

    public string Text(Hinweis h) => h.Was switch
    {
        Meldung.FehltGeraet => $"Braucht {Mehrzahl(h.Art)}, 0 von {h.Soll}",
        Meldung.ZuWenige => $"{h.Da} von {h.Soll} {Mehrzahl(h.Art)}",
        Meldung.KeinZiel => "Kein Ziel in der Nähe",
        Meldung.KeineAbfahrt => "Die Ladung kommt nicht weg",
        Meldung.KundenBedarf => $"Braucht {h.Soll} Lkw je Stunde",
        Meldung.WartetAufFahrzeuge => $"Wartet {h.Da} % der Zeit auf Fahrzeuge",
        Meldung.StehtHerum => $"{h.Da} {Mehrzahl(h.Art)}, {h.Soll} reichen",
        Meldung.KeinPlatzFuerSchiff => $"Kein Platz für {(Stueck(h.Art) ? h.Da + " Container" : Tonnen(h.Da))}",
        _ => $"Radlader quert {Name(h.Art)}, etwa {h.Soll}-mal je Stunde",
    };

    /// <summary>Was ein Fahrzeug gerade vorhat, als kurzer Satz.</summary>
    public string Auftrag(Fahrzeug f)
    {
        string ladung = f.Container is { } c ? $"Container {c.Nr}" : f.Kg > 0 && f.Ware >= 0 ? $"{Tonnen(f.Kg)} {Ware(f.Ware).Name}" : "";
        return f.Phase switch
        {
            Phase.ZumKran or Phase.AmKran => $"Holt Ladung bei {Name(f.Ziel)}",
            Phase.ZumLager or Phase.AmLager => $"Bringt {ladung} zu {Name(f.Ziel)}",
            Phase.ZurLadung or Phase.AnLadung when f.Holt != null => $"Holt Container {f.Holt.Nr} aus {Name(f.Holt.Lager)}",
            Phase.ZurLadung or Phase.AnLadung => $"Holt Ladung bei {Name(f.Quelle)}",
            Phase.InArbeit => f.FertigUm > 0 || f.Container != null ? "Wird entladen" : "Wird beladen",
            Phase.Hinaus => ladung.Length > 0 ? $"Fährt mit {ladung} hinaus" : "Fährt leer hinaus",
            Phase.Anfahrt or Phase.Arbeitet => Nummer(f.Partner) is { } k ? $"Bedient {k.Name}" : f.Container != null ? $"Bringt {ladung} zu {Name(f.Container.Lager)}" : f.Holt != null ? $"Holt Container {f.Holt.Nr}" : "Arbeitet",
            _ => f.Faehrt ? "Fährt zum Stellplatz" : "Kein Auftrag",
        };
    }
}
