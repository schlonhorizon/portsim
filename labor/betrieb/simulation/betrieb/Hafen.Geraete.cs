using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

// Was Fahrzeuge und Geräte tun
public sealed partial class Hafen
{
    /// <summary>Ein Fahrzeug ist an der Reihe.</summary>
    private void Tu(Fahrzeug f)
    {
        var hier = PlatzVon(f);
        bool raus = _gesperrt.Hat(f.Ort);
        switch (f.Phase)
        {
            case Phase.Frei: Frei(f); break;
            case Phase.Bereit: Bereitschaft(f); break;
            case Phase.ZumKran: ZumKran(f, hier); break;
            case Phase.AmKran: AmKran(f); if (f.Phase != Phase.AmKran) Tu(f); return;
            case Phase.ZumLager: ZumLager(f); break;
            case Phase.ZurLadung: ZurLadung(f); break;
            case Phase.AmLager:
            case Phase.AnLadung:
                Umgeladen(f);
                break;
            case Phase.Hinaus: Hinaus(f); break;
            case Phase.Anfahrt:
                Fahre(f);
                // Kommt es mit seiner Last nicht weiter, wartet es daheim statt mitten im Weg
                if (f is { Faehrt: false, Phase: Phase.Anfahrt } && f.Ort != f.Heim && Takt - f.WartetSeit > 240) { var h = f.Grund; Heim(f); if (!f.Faehrt) f.Grund = h; }
                return;
        }
        if (f.Faehrt || f.Phase is not (Phase.ZumKran or Phase.ZumLager or Phase.ZurLadung or Phase.Hinaus)) return;
        // Wer nicht weiterkommt und dabei Kran, Lager oder Einfahrt versperrt, wartet auf seinem Stellplatz
        if (raus || ImWegStehend(hier) || hier.Art == Platzart.Einfahrt && Takt - f.WartetSeit > 60) { var g = f.Grund; Heim(f); if (!f.Faehrt) f.Grund = g; }
        if (!f.Faehrt && f.Art.Kunde && hier.Art == Platzart.Einfahrt && Takt - f.WartetSeit > 240 && MussHierHinaus(hier.Nummer)) KehrtUm(f);
    }

    private void Frei(Fahrzeug f)
    {
        if (f.Art.Kunde) { SucheHalde(f); return; }
        if (f.Kg == 0) f.Ware = -1;
        // Beladen, aber ohne Ziel: Das Lager gibt es nicht mehr
        if (f.Container != null || f.Kg > 0) { f.Phase = Phase.ZumLager; ZumLager(f); return; }
        if (f.Ort != f.Heim) { Heim(f); if (!f.Faehrt && f.Grund.Leer) f.Grund = new(Grundart.HeimBesetzt); return; }
        f.WartetSeit = Takt;
        f.Grund = new(f.Verkauft ? Grundart.WirdVerkauft : Grundart.KeinAuftrag);
        if (f.Verkauft) { Verlasse(f); return; }
        // Es gäbe Arbeit, aber ein Umbau hat ihm den Rückweg genommen
        foreach (var a in Anlagen) if (a is Kran { Schiff.Phase: Schiffsphase.Entlaedt } k && Braucht(k.Wahl.Art) == f.Art.Nummer && Anlage(k.Wahl.Ziel) is { } z && !KommtHeimVon(f, z)) f.Grund = new(Grundart.HeimwegFehlt, z.Nr);
    }

    /// <summary>Kommt das Fahrzeug von dort zu seinem Stammplatz, auch wenn auf den anderen Stammplätzen jemand steht?</summary>
    private bool KommtHeimVon(Fahrzeug f, Anlage a)
    {
        foreach (var p in a.Plaetze) if (p.Art is Platzart.Lager or Platzart.Uebergabe or Platzart.Abkippen && p.Nimmt(f.Art.Nummer) && Gangbar(p.Nummer, f.Heim, f.Heim)) return true;
        return false;
    }

    /// <summary>Wer nicht heimkommt, fährt nur, wenn es allen so geht. Sonst versperrt er denen den Weg, die es können.</summary>
    private bool Geeignet(Fahrzeug f, int ziel)
    {
        if (Anlage(ziel) is not { } a || KommtHeimVon(f, a)) return true;
        foreach (var g in Fahrzeuge) if (g.Art.Nummer == f.Art.Nummer && KommtHeimVon(g, a)) return false;
        return true;
    }

    private void Bereitschaft(Fahrzeug f)
    {
        if (f.Ort != f.Heim)
        {
            // Der Portalhubwagen gibt die Reihe gleich frei, die anderen warten eine Minute auf den nächsten Auftrag
            f.Grund = new(Grundart.KeinAuftrag);
            if (Takt - f.WartetSeit > (f.Art.Nummer == Fahrzeugart.Portal ? 10 : 120) || _gesperrt.Hat(f.Ort)) { Heim(f); if (f.Faehrt) f.Grund = new(Grundart.FaehrtHeim); else MachPlatz(f); }
            return;
        }
        f.WartetSeit = Takt;
        f.Grund = new(f.Verkauft ? Grundart.WirdVerkauft : Grundart.KeinAuftrag);
        if (f.Verkauft) Verlasse(f);
    }

    /// <summary>Steht der Radlader noch dicht am beladenen Fahrzeug, setzt er zur Halde zurück, damit beide wegkommen.</summary>
    private void MachPlatz(Fahrzeug f)
    {
        if (f.Art.Nummer != Fahrzeugart.Radlader || PlatzVon(f) is not { Art: Platzart.Kippen } hier) return;
        var g = f.Grund;
        if (AnlageAm(hier.Nummer) is { } a && Davor(a, hier) is { } schaufel && !Losfahren(f, schaufel)) f.Grund = g;
    }

    /// <summary>Der Platz, der in der Anlage vor diesem steht. Nummern taugen dafür nicht, nach einem Umbau werden freie neu vergeben.</summary>
    private static Halteplatz? Davor(Anlage a, Halteplatz p)
    {
        for (int i = 1; i < a.Plaetze.Count; i++) if (a.Plaetze[i].Nummer == p.Nummer) return a.Plaetze[i - 1];
        return null;
    }

    private void Verlasse(Fahrzeug f)
    {
        Felder.Verschwinde(f);
        Besetzt.Loesche(f.Ort);
        Entferne(f);
    }

    private void ZumKran(Fahrzeug f, Halteplatz hier)
    {
        if (Kran(f.Ziel) is not { Phase: Anlagenphase.Steht } k || k.Schiff is not { Phase: Schiffsphase.Entlaedt or Schiffsphase.LegtAn } s || s.Rest(Stueck(s.Ware)) == 0 && k.Zustand == Kranphase.Frei)
        {
            if (f.Art.Kunde) { SucheHalde(f); return; }
            (f.Phase, f.Ziel, f.WartetSeit) = (Phase.Frei, -1, Takt);
            Heim(f);
            return;
        }
        if (hier.Art == Platzart.Kran && AnlageVon(hier.Werk) == k) { (f.Phase, f.WartetSeit) = (Phase.AmKran, Takt); return; }
        var grund = new Grund(Grundart.KranplatzBesetzt, k.Nr);
        foreach (var p in k.Plaetze) if (p.Art == Platzart.Kran && p.Nimmt(f.Art.Nummer) && HinUndZurueck(f, p)) { if (Losfahren(f, p)) return; if (f.Grund.Art != Grundart.LagerplatzBesetzt) grund = f.Grund; }
        if (hier.Art == Platzart.Kranschlange && AnlageVon(hier.Werk) == k)
        {
            // Stehen zwei in der Schlange einander im Weg, kommt keiner an den Kran. Dann räumt einer den Platz.
            if (f.Heim >= 0 && Takt - f.StehtSeit > 240 && Festgefahren(f, k)) Losfahren(f, Flaeche.Platz(f.Heim));
            // Auch ein Kunde macht nach zehn Minuten Platz und versucht es vom Warteplatz aus. Sonst führen andere den ganzen Tag an ihm vorbei.
            if (f.Art.Kunde && Takt - f.StehtSeit > 1200) Heim(f);
            if (!f.Faehrt && f.Art.Kunde && Takt - f.WartetSeit > TakteJeStunde) { Hinaus(f); if (f.Faehrt) { GibAuf(f); return; } }
            if (!f.Faehrt) f.Grund = grund;
            return;
        }
        // Wer schon vergeblich in der Schlange stand, fährt nur noch direkt unter den Kran
        if (!f.Art.Kunde || Takt - f.WartetSeit < 1200) foreach (var p in k.Plaetze) if (p.Art == Platzart.Kranschlange && p.Nimmt(f.Art.Nummer) && Losfahren(f, p)) return;
        f.Grund = grund;
        if (f.Art.Kunde && Takt - f.WartetSeit > 2 * TakteJeStunde) { Hinaus(f); if (f.Faehrt) GibAuf(f); else f.Grund = grund; }
    }

    /// <summary>Unter dem Kran steht niemand, es ist auch niemand dorthin unterwegs, und in der Schlange wartet noch jemand.</summary>
    private bool Festgefahren(Fahrzeug f, Kran k)
    {
        bool nochEiner = false;
        foreach (var g in Fahrzeuge)
        {
            if (g == f || Flaeche.Platz(g.Ort) is not { } p || AnlageVon(p.Werk) != k) continue;
            if (p.Art == Platzart.Kran) return false;
            nochEiner |= p.Art == Platzart.Kranschlange && !g.Faehrt;
        }
        return nochEiner;
    }

    /// <summary>Beladen ins Lager oder zur Halde.</summary>
    private void ZumLager(Fahrzeug f)
    {
        if (f.Container is { } c)
        {
            if (Anlage(f.Ziel) is not Lager l || !l.Steht || !Aufnahme(l, c.Ware).Leer && l.Phase != Anlagenphase.Steht || c.Lager != l.Nr) { if (!NeuesLager(f, c) && Anlage(f.Ziel) is not Lager { Steht: true }) return; l = (Lager)Anlage(f.Ziel)!; }
            // Das Lager soll weg, und kein Gerät kommt mehr hin. Wartete der Abriss auf diese Ladung und sie auf das Gerät, würde beides nie fertig.
            // Sie bleibt auf dem Fahrzeug, bis es wieder ein Lager gibt, meistens das neue an derselben Stelle.
            if (l.Phase == Anlagenphase.WirdGeraeumt && AnlageAm(f.Ort) != l && !Brauchbar(l, f.Art.Nummer))
            {
                if (NeuesLager(f, c)) return;
                l.Unterwegs--;
                (c.Lager, f.Ziel, f.Grund) = (-1, -1, new(Grundart.KeinLagerFrei, c.Ware));
                return;
            }
            var grund = new Grund(Grundart.LagerplatzBesetzt, l.Nr);
            int genug = Felder.Aufwand + AufwandJeTakt, n = l.Portal ? l.Plaetze.Count : l.Felder.Count, ab = (f.Nummer + (int)(Takt / 4 % 7)) % n;
            for (int k = 0; k < n && Felder.Aufwand < genug; k++)
            {
                var p = l.Portal ? l.Plaetze[(ab + k) % n] : l.Felder[(ab + k) % n];
                if (p.Art is not (Platzart.Lager or Platzart.Uebergabe) || Besetzt.Hat(p.Nummer) || p.Stoert.Trifft(Besetzt)) continue;
                if (!l.Portal && Freie(l, p.Nummer) == 0) { grund = new(Grundart.StapelVoll, l.Nr); continue; }
                if (!KommtGeraetHin(p)) { grund = new(Grundart.LadeplatzBesetzt, l.Nr); continue; }
                if (Losfahren(f, p)) return;
                grund = f.Grund;
            }
            f.Grund = !Brauchbar(l, f.Art.Nummer) ? new(Grundart.GeraetKommtNicht, l.Nr, GeraetVon(l)) : grund.Art == Grundart.WuerdeEinsperren && !KommtHeimVon(f, l) ? new(Grundart.HeimwegFehlt, l.Nr) : grund;
            // Zehn Minuten vergeblich: ein anderes Lager versuchen, falls es eins gibt
            if (Takt - f.WartetSeit > 1200 && Takt / 4 % 60 == f.Nummer % 60) NeuesLager(f, c);
            return;
        }
        if (f.Kg == 0) { (f.Phase, f.Ziel, f.Quelle) = (Phase.Frei, -1, -1); return; }
        if (Anlage(f.Ziel) is not Halde h || !h.Steht || h.Ware != f.Ware)
        {
            if (NeueHalde(f.Ware, f.Kg, null) is not { } neu) { f.Grund = new(Grundart.KeinLagerFrei, f.Ware); return; }
            f.Ziel = neu.Nr;
            neu.Unterwegs += f.Kg;
            neu.Ware = f.Ware;
            h = neu;
        }
        var g2 = new Grund(Grundart.LadeplatzBesetzt, h.Nr);
        foreach (var p in h.Plaetze) if (p.Art == Platzart.Abkippen) { if (Losfahren(f, p)) return; if (f.Grund.Art != Grundart.LagerplatzBesetzt) g2 = f.Grund; }
        f.Grund = g2;
    }

    private bool NeuesLager(Fahrzeug f, Container c)
    {
        Lager? beste = null;
        foreach (var a in Anlagen) if (a is Lager l && l.Nr != f.Ziel && Aufnahme(l, c.Ware).Leer && FreiIn(l, true) > 0 && Erreichbar(f.Ort, l, f.Art.Nummer) && Brauchbar(l, f.Art.Nummer) && (beste == null || FreiIn(l, true) > FreiIn(beste, true))) beste = l;
        if (beste == null) { if (f.Grund.Leer || Anlage(f.Ziel) is not Lager { Steht: true }) f.Grund = new(Grundart.KeinLagerFrei, c.Ware); return false; }
        if (Anlage(c.Lager) is Lager alt) alt.Unterwegs--;
        beste.Unterwegs++;
        (c.Lager, f.Ziel) = (beste.Nr, beste.Nr);
        Zaehler.Umgeleitet++;
        return true;
    }

    private Halde? NeueHalde(int ware, int kg, Anlage? ausser)
    {
        Halde? beste = null;
        foreach (var a in Anlagen) if (a is Halde h && a != ausser && Aufnahme(h, ware).Leer && FreiIn(h, true) >= kg && (beste == null || FreiIn(h, true) > FreiIn(beste, true))) beste = h;
        return beste;
    }

    /// <summary>Gibt es überhaupt einen Weg von hier in dieses Lager?</summary>
    private bool Erreichbar(int von, Anlage a, int art)
    {
        foreach (var p in a.Plaetze) if (p.Nimmt(art) && p.Art is Platzart.Lager or Platzart.Uebergabe or Platzart.Abkippen or Platzart.Laden && Gangbar(von, p.Nummer, -1)) return true;
        return false;
    }

    /// <summary>Leer dorthin, wo beladen wird.</summary>
    private void ZurLadung(Fahrzeug f)
    {
        if (f.Art.Nummer is Fahrzeugart.Kipper or Fahrzeugart.Mulde)
        {
            if (Anlage(f.Quelle) is not Halde { Steht: true } h || h.Kg == 0) { if (f.Art.Kunde) SucheHalde(f); else { Zugesagt(f, -1); (f.Phase, f.Ziel, f.Quelle, f.WartetSeit) = (Phase.Frei, -1, -1, Takt); } return; }
            var grund = new Grund(Grundart.LadeplatzBesetzt, h.Nr);
            for (int i = 0; i < h.Plaetze.Count; i++)
            {
                var p = h.Plaetze[(i + f.Nummer) % h.Plaetze.Count];
                if (p.Art != Platzart.Laden || !p.Nimmt(f.Art.Nummer) || Besetzt.Hat(p.Nummer)) continue;
                if (!KommtGeraetHin(p)) continue;
                if (Losfahren(f, p)) return;
                grund = f.Grund;
            }
            f.Grund = Brauchbar(h, f.Art.Nummer) ? grund : new(Grundart.GeraetKommtNicht, h.Nr, Fahrzeugart.Radlader);
            GibNach(f);
            return;
        }
        if (f.Holt is not { } c) { if (f.Art.Kunde) (f.Phase, f.WartetSeit) = (Phase.Hinaus, Takt); else (f.Phase, f.Ziel, f.Quelle, f.WartetSeit) = (Phase.Frei, -1, -1, Takt); return; }
        // Ein Umzug holt genau diesen Container, ein Kunde nimmt den, an den er am schnellsten herankommt
        if (ZumContainer(f, c)) return;
        var g = f.Grund;
        if (!f.Art.Kunde && Takt - f.WartetSeit <= 600) return;
        int genug = Felder.Aufwand + AufwandJeTakt;
        foreach (var a in Anlagen)
        {
            if (a is not Lager { Steht: true } l || !f.Art.Kunde && a.Nr != f.Quelle) continue;
            if (l.Portal)
            {
                if (l.Nr == c.Lager) continue;
                Container? d = null;
                foreach (var p in l.Felder) if (Bester(l, p.Nummer, c.Ware) is { } e && (d == null || Darueber(e) < Darueber(d))) d = e;
                if (d != null && ZumContainer(f, d)) { Hole(f, d); f.Quelle = l.Nr; return; }
                continue;
            }
            int ab = (f.Nummer + (int)(Takt / 4 % 7)) % l.Felder.Count;
            for (int k = 0; k < l.Felder.Count && Felder.Aufwand < genug; k++)
            {
                var p = l.Felder[(ab + k) % l.Felder.Count];
                if (Besetzt.Hat(p.Nummer) || p.Nummer == c.Bei || Bester(l, p.Nummer, c.Ware) is not { } d) continue;
                if (ZumContainer(f, d)) { Hole(f, d); f.Quelle = l.Nr; return; }
            }
        }
        f.Grund = Brauchbar((Lager)Anlage(c.Lager)!, f.Art.Nummer) ? g : new(Grundart.GeraetKommtNicht, c.Lager, GeraetVon(Anlage(c.Lager)!));
        GibNach(f);
    }

    /// <summary>
    /// Wer leer kommt und nichts bekommt, wartet nicht ewig: Kunden fahren nach zwei Stunden leer hinaus, wie die auf der Straße.
    /// Eigene Fahrzeuge geben den Auftrag nach einer Stunde zurück. Kommt gar kein Gerät hin, gilt das nach zehn Minuten.
    /// </summary>
    private void GibNach(Fahrzeug f)
    {
        long lang = Takt - f.WartetSeit;
        if (lang < (f.Grund.Art == Grundart.GeraetKommtNicht ? 1200 : f.Art.Kunde ? 2 * TakteJeStunde : TakteJeStunde)) return;
        if (f.Art.Kunde) { var g = f.Grund; Hinaus(f); if (f.Faehrt) GibAuf(f); else f.Grund = g; return; }
        if (f.Art.Nummer == Fahrzeugart.Mulde) Zugesagt(f, -1);
        else { Hole(f, null); if (Anlage(f.Ziel) is Lager l) l.Unterwegs--; }
        (f.Phase, f.Ziel, f.Quelle, f.WartetSeit) = (Phase.Frei, -1, -1, Takt);
    }

    private bool ZumContainer(Fahrzeug f, Container c)
    {
        var l = (Lager)Anlage(c.Lager)!;
        if (!l.Steht) { f.Grund = new(Grundart.WirdAbgerissen, l.Nr); return false; }
        f.Grund = new(Grundart.LagerplatzBesetzt, l.Nr);
        if (!l.Portal)
        {
            var p = Flaeche.Platz(c.Bei);
            if (Besetzt.Hat(p.Nummer) || p.Stoert.Trifft(Besetzt)) return false;
            if (!KommtGeraetHin(p)) { f.Grund = new(Grundart.LadeplatzBesetzt, l.Nr); return false; }
            return Losfahren(f, p);
        }
        int n = l.Plaetze.Count, ab = (f.Nummer + (int)(Takt / 4 % 7)) % n;
        for (int k = 0; k < n; k++)
        {
            var p = l.Plaetze[(ab + k) % n];
            if (p.Art != Platzart.Uebergabe || Besetzt.Hat(p.Nummer)) continue;
            if (!KommtGeraetHin(p)) { f.Grund = new(Grundart.LadeplatzBesetzt, l.Nr); continue; }
            if (Losfahren(f, p)) return true;
        }
        return false;
    }

    /// <summary>Steht am Lagerplatz und wartet auf ein Gerät.</summary>
    private void Umgeladen(Fahrzeug f)
    {
        if (f.Partner >= 0) { f.Grund = new(Grundart.WartetAufGeraet, f.Partner); return; }
        var hier = PlatzVon(f);
        int art = Geraet(hier);
        f.Grund = new(Grundart.KeinGeraet, AnlageAm(f.Ort)?.Nr ?? -1, art);
        // Kommt auch nach zehn Minuten keins durch, macht das Fahrzeug Platz und versucht es später noch einmal
        bool raus = _gesperrt.Hat(f.Ort) || AnlageAm(f.Ort) is not { Steht: true };
        // Gibt es gar keins mehr, wartet ein Kunde nicht darauf, dass der Spieler eins kauft
        bool umsonst = f.Art.Kunde && f.Kg == 0 && Anzahl(art) == 0;
        if (!raus && (Takt - f.WartetSeit < 1200 || !umsonst && !EinerFrei(art) && Takt - f.WartetSeit < TakteJeStunde)) return;
        umsonst |= f.Art.Kunde && f.Kg == 0 && Takt - f.WartetSeit > 2 * TakteJeStunde;
        if (umsonst) { Hinaus(f); if (f.Faehrt) GibAuf(f); return; }
        if (f.Kg > 0) { Zugesagt(f, -1, f.Zusage - f.Kg); Voll(f); return; }
        var alt = f.Phase;
        f.Phase = f.Phase == Phase.AmLager ? Phase.ZumLager : Phase.ZurLadung;
        Heim(f);
        // Ein Kunde ohne Warteplatz gibt auf, bevor er die Gasse für alle versperrt
        if (!f.Faehrt && f.Art.Kunde && _warteplaetze.Count == 0) { Hinaus(f); if (f.Faehrt) { GibAuf(f); return; } }
        if (!f.Faehrt) f.Phase = alt; else f.WartetSeit = Takt;
    }

    private void GibAuf(Fahrzeug f)
    {
        Zugesagt(f, -1);
        Hole(f, null);
        (f.Phase, f.Ziel, f.Quelle, f.WartetSeit) = (Phase.Hinaus, -1, -1, Takt);
        Zaehler.Leer++;
    }

    /// <summary>Welches Gerät bedient diesen Halteplatz?</summary>
    private static int Geraet(Halteplatz p) => p.Art == Platzart.Lager ? Fahrzeugart.Stapler : p.Art == Platzart.Laden ? Fahrzeugart.Radlader : Fahrzeugart.Portal;

    /// <summary>Welches Gerät hier ein- und auslädt.</summary>
    private static int GeraetVon(Anlage a) => a is Halde ? Fahrzeugart.Radlader : a is Lager { Portal: true } ? Fahrzeugart.Portal : Fahrzeugart.Stapler;

    private bool EinerFrei(int art) { foreach (var f in Fahrzeuge) if (f.Art.Nummer == art && f.Phase == Phase.Bereit && f.Partner < 0 && Takt >= f.PauseBis) return true; return false; }

    /// <summary>Der Platz, an dem das Gerät für diesen Halteplatz arbeitet.</summary>
    private int Arbeitsplatz(Halteplatz p)
    {
        if (p.Art is Platzart.Lager or Platzart.Uebergabe) return p.Partner;
        if (AnlageAm(p.Nummer) is not { } a) return -1;
        // Ladeplätze und Schaufelplätze einer Halde liegen in derselben Reihenfolge
        int stelle = 0;
        foreach (var q in a.Plaetze) { if (q.Nummer == p.Nummer) break; if (q.Art == Platzart.Laden && q.Nimmt(Fahrzeugart.Kipper)) stelle++; }
        if (p.Nimmt(Fahrzeugart.Mulde)) stelle--;
        foreach (var q in a.Plaetze) if (q.Art == Platzart.Schaufel && stelle-- == 0) return q.Nummer;
        return -1;
    }

    private int Kippplatz(Halteplatz laden)
    {
        int s = Arbeitsplatz(laden);
        var a = AnlageAm(laden.Nummer)!;
        for (int i = 0; i < a.Plaetze.Count - 1; i++) if (a.Plaetze[i].Nummer == s) return a.Plaetze[i + 1].Nummer;
        return -1;
    }

    /// <summary>
    /// Käme bei den jetzt besetzten Ladeplätzen ein Gerät bis hierher? Und kämen Geräte auch dann noch zu allen, die schon warten?
    /// Sonst stellen sich in einer Gasse die einen vor die anderen, und niemand wird bedient.
    /// </summary>
    private bool KommtGeraetHin(Halteplatz p)
    {
        int art = Geraet(p);
        var steht = new Menge();
        steht.Setze(p.Nummer);
        if (art != Fahrzeugart.Portal) foreach (var f in Fahrzeuge) if (Ladend(f)) steht.Setze(f.Ort);
        if (!Bedienbar(p, art, steht)) return false;
        if (art == Fahrzeugart.Portal) return true;
        foreach (var f in Fahrzeuge)
            if (Ladend(f) && f.Phase != Phase.InArbeit && Flaeche.Platz(f.Ort).Werk == p.Werk && !Bedienbar(Flaeche.Platz(f.Ort), art, steht)) return false;
        return true;

        bool Ladend(Fahrzeug f) => f.Phase is not (Phase.Bereit or Phase.Anfahrt or Phase.Arbeitet) && Flaeche.Platz(f.Ort).Art is Platzart.Lager or Platzart.Laden;
    }

    private bool Bedienbar(Halteplatz p, int art, in Menge steht)
    {
        int ziel = Arbeitsplatz(p);
        if (ziel < 0) return false;
        bool gibts = false;
        foreach (var f in Fahrzeuge)
        {
            if (f.Art.Nummer != art) continue;
            gibts = true;
            if (!Machbar(p, f.Heim)) continue;
            if (art == Fahrzeugart.Portal) return true;
            // Auch die Stammplätze der anderen sind meistens besetzt
            var weg = _staemme;
            weg.Vereinige(steht);
            weg.Loesche(f.Heim);
            for (int v = 0; v < Netz.Varianten; v++)
            {
                if (Netz.Hole(f.Heim, ziel, v) is not { } w) break;
                if (w.Beruehrt.Trifft(weg)) continue;
                // Es muss auch wieder heimkommen, solange die anderen noch dastehen
                if (KommtZurueck(p, ziel, f.Heim, steht)) return true;
                break;
            }
        }
        // Ohne Gerät darf er trotzdem hin, sonst sähe niemand, dass eins fehlt
        return !gibts;
    }

    /// <summary>
    /// Kommt das Gerät nach der Arbeit wieder heim? Entweder an dem bedienten Fahrzeug vorbei, oder dieses kann zuerst wegfahren, während das Gerät noch dasteht.
    /// Sonst versperren sich beide gegenseitig den Weg.
    /// </summary>
    private bool KommtZurueck(Halteplatz p, int ziel, int heim, Menge steht)
    {
        steht.Setze(p.Nummer);
        if (Frei(ziel, heim, steht)) return true;
        steht.Loesche(p.Nummer);
        if (!Frei(ziel, heim, steht)) return false;
        steht.Setze(ziel);
        if (p.Nimmt(Fahrzeugart.Zug)) foreach (var f in Fahrzeuge) if (f.Art.Nummer == Fahrzeugart.Zug && f.Heim >= 0 && !Frei(p.Nummer, f.Heim, steht)) return false;
        if (_ausfahrten.Count == 0) return true;
        foreach (var a in _ausfahrten) if (Frei(p.Nummer, a.Nummer, steht)) return true;
        return false;

        bool Frei(int von, int nach, in Menge m)
        {
            // Auf den Stammplätzen steht meistens jemand, der von selbst nicht wegfährt
            var weg = _staemme;
            weg.Vereinige(m);
            weg.Loesche(von);
            weg.Loesche(nach);
            for (int v = 0; v < Netz.Varianten; v++) if (Netz.Hole(von, nach, v) is { } r && !r.Beruehrt.Trifft(weg)) return true;
            return false;
        }
    }

    private readonly Dictionary<(int Platz, int Heim), bool> _machbar = [];

    /// <summary>Schafft ein Gerät von diesem Stammplatz den ganzen Auftrag an diesem Halteplatz, hin, dazwischen und wieder heim? Fragt nur nach Wegen, nicht nach anderen Fahrzeugen.</summary>
    public bool Machbar(Halteplatz p, int heim)
    {
        if (_machbar.TryGetValue((p.Nummer, heim), out bool da)) return da;
        return _machbar[(p.Nummer, heim)] = Pruefe();

        bool Pruefe()
        {
            int ziel = Arbeitsplatz(p);
            if (ziel < 0 || !Gangbar(ziel, heim, heim) || p.Art != Platzart.Uebergabe && !KommtZurueck(p, ziel, heim, default)) return false;
            if (!Gangbar(heim, ziel, heim, p.Art == Platzart.Uebergabe ? -1 : p.Nummer)) return false;
            if (p.Art == Platzart.Laden) return Kippplatz(p) is >= 0 and var k && Gangbar(ziel, k, heim, p.Nummer) && Gangbar(k, ziel, heim, p.Nummer);
            if (p.Art != Platzart.Uebergabe) return true;
            foreach (var q in AnlageAm(p.Nummer)!.Plaetze)
                if (q.Art == Platzart.Feld && Gangbar(heim, q.Nummer, heim) && Gangbar(q.Nummer, ziel, heim) && Gangbar(ziel, q.Nummer, heim) && Gangbar(q.Nummer, heim, heim)) return true;
            return false;
        }
    }

    private Menge _staemme;
    /// <summary>Stammplätze aller eigenen Fahrzeuge. Darauf steht fast immer jemand, also führt darüber auf Dauer kein Weg.</summary>
    private void StaemmeNeu()
    {
        _staemme = new Menge();
        foreach (var f in Fahrzeuge) if (f.Heim >= 0) _staemme.Setze(f.Heim);
        _machbar.Clear();
        _entfernung.Clear();
    }

    /// <summary>Gibt es einen Weg, der über keinen fremden Stammplatz führt und auch „frei“ nicht berührt?</summary>
    public bool Gangbar(int von, int nach, int heim, int frei = -1)
    {
        if (von == nach) return true;
        var weg = _staemme;
        if (heim >= 0) weg.Loesche(heim);
        weg.Loesche(von);
        weg.Loesche(nach);
        if (frei >= 0) weg.Setze(frei);
        for (int v = 0; v < Netz.Varianten; v++) if (Netz.Hole(von, nach, v) is { } r && !r.Beruehrt.Trifft(weg)) return true;
        return false;
    }

    /// <summary>Kommt eins der Fahrzeuge dieser Art von seinem Stammplatz hierher und wieder zurück? Gibt es noch keins, zählen alle freien Stammplätze.</summary>
    public bool Erreicht(Halteplatz p, int art)
    {
        bool gibts = false;
        foreach (var f in Fahrzeuge)
        {
            if (f.Art.Nummer != art || f.Heim < 0 || f.Verkauft) continue;
            gibts = true;
            if (Rundweg(p.Nummer, f.Heim)) return true;
        }
        if (gibts) return false;
        foreach (var h in FreieHeime(art)) { gibts = true; if (Rundweg(p.Nummer, h.Nummer)) return true; }
        return !gibts;
    }

    /// <summary>
    /// Kann hier überhaupt ein vorhandenes Gerät arbeiten? Nach einem Umbau ist der Weg vielleicht zugebaut, dann hilft Warten nicht.
    /// Fehlt das Gerät ganz, gilt der Platz als brauchbar: Der Spieler soll sehen, dass er eins kaufen muss.
    /// </summary>
    public bool Brauchbar(Halteplatz p)
    {
        int art = Geraet(p);
        bool gibts = false;
        foreach (var f in Fahrzeuge)
        {
            if (f.Art.Nummer != art) continue;
            gibts = true;
            if (Machbar(p, f.Heim)) return true;
        }
        return !gibts;
    }

    /// <summary>Gibt es in dieser Anlage einen Halteplatz, an dem diese Fahrzeugart bedient werden kann?</summary>
    public bool Brauchbar(Anlage a, int art)
    {
        foreach (var p in a.Plaetze) if (p.Nimmt(art) && p.Art is Platzart.Lager or Platzart.Uebergabe or Platzart.Laden && p.Nimmt(art) && Brauchbar(p)) return true;
        return false;
    }

    private bool Rundweg(int platz, int heim) => Gangbar(heim, platz, heim) && Gangbar(platz, heim, heim);

    // ---------------------------------------------------------------- Aufträge verteilen

    private readonly record struct Arbeit(int Art, int Platz, int Fahrzeug, int Container, long Seit);

    private void Auftraege()
    {
        Zugauftraege();
        var liste = new List<Arbeit>();
        foreach (var f in Fahrzeuge)
            if (!f.Faehrt && f.Partner < 0 && f.Phase is Phase.AmLager or Phase.AnLadung && !f.Faehrt && f.Partner < 0)
                liste.Add(new(Geraet(PlatzVon(f)), Arbeitsplatz(PlatzVon(f)), f.Nummer, -1, f.WartetSeit));
        foreach (var c in Container)
            // Ein Container am Boden hält den Kran auf, deshalb zählt er wie fünf Minuten älter
            if (c.Ort == Ort.Boden && !c.Vergeben && Anlage(c.Lager) is Lager { Steht: true }) liste.Add(new(Fahrzeugart.Portal, c.Bei, -1, c.Nr, c.Seit - 600));
        liste.Sort((a, b) => a.Seit != b.Seit ? a.Seit.CompareTo(b.Seit) : a.Fahrzeug != b.Fahrzeug ? a.Fahrzeug - b.Fahrzeug : a.Container - b.Container);
        Span<bool> leer = stackalloc bool[Fahrzeugart.Anzahl];
        foreach (var a in liste) if (!leer[a.Art] && !Zurueckgestellt(a) && !Vergib(a)) leer[a.Art] = !EinerFrei(a.Art);
        UmzugPortal();
    }

    /// <summary>
    /// Wartet jemand schon lange, weil in der Gasse davor ständig andere bedient werden, kommen die erst nach ihm dran.
    /// Wer selbst auf seinem Weg steht, wird trotzdem bedient, sonst führe er nie weg.
    /// </summary>
    private bool Zurueckgestellt(Arbeit a) => _wartetAufGeraet >= 0 && a.Fahrzeug != _wartetAufGeraet && a.Art != Fahrzeugart.Portal && _freihalten.Hat(a.Platz) && Nummer(a.Fahrzeug) is { } f && !_freihalten.Hat(f.Ort);

    /// <summary>Schickt das nächste freie Gerät, das einen freien Weg hat.</summary>
    private bool Vergib(Arbeit a)
    {
        var k = Nummer(a.Fahrzeug);
        var c = a.Container >= 0 ? Finde(a.Container) : k!.Phase == Phase.AmLager ? k.Container : k.Holt;
        int start = a.Platz;
        if (a.Art == Fahrzeugart.Portal && k is { Phase: Phase.AnLadung }) start = c!.Bei;
        // Holt der Portalhubwagen etwas für einen Lkw, muss er danach auch dort hin- und wieder wegkommen
        if (start < 0 || Naechstes(a.Art, start, k?.Ort ?? -1) is not { } g) return false;
        Beauftrage(g, k, c);
        return true;
    }

    private Container? Finde(int nr) { foreach (var c in Container) if (c.Nr == nr) return c; return null; }

    private void Beauftrage(Fahrzeug g, Fahrzeug? kunde, Container? c)
    {
        (g.Phase, g.Schrittnr, g.WartetSeit, g.WiederUm) = (Phase.Anfahrt, 0, Takt, 0);
        g.Partner = kunde?.Nummer ?? -1;
        g.Stelle = kunde?.Ort ?? -1;
        g.Holt = c;
        if (c != null) c.Vergeben = true;
        g.Quelle = c is { Ort: Ort.Stapel } ? c.Lager : -1;
        if (kunde != null) kunde.Partner = g.Nummer;
    }

    private Fahrzeug? Naechstes(int art, int ziel, int kunde = -1)
    {
        Fahrzeug? beste = null;
        int kosten = int.MaxValue;
        foreach (var g in Fahrzeuge)
        {
            if (g.Art.Nummer != art || g.Phase != Phase.Bereit || g.Faehrt || Takt < g.PauseBis || g.Partner >= 0 || g.Verkauft && g.Ort == g.Heim) continue;
            if (kunde >= 0 ? !Machbar(Flaeche.Platz(kunde), g.Heim) : !Gangbar(ziel, g.Heim, g.Heim)) continue;
            if (g.Ort == ziel) return g;
            var weg = ImWeg(Besetzt, g.Ort, ziel);
            weg.Loesche(g.Ort);
            for (int v = 0; v < Netz.Varianten; v++)
            {
                if (Netz.Hole(g.Ort, ziel, v) is not { } r) break;
                if (r.Beruehrt.Trifft(weg) || r.Kosten >= kosten) continue;
                (beste, kosten) = (g, r.Kosten);
            }
        }
        return beste;
    }

    /// <summary>Freie Zugmaschinen und Muldenkipper: zu den Kranen, sonst zum Umzug.</summary>
    private void Zugauftraege()
    {
        for (int art = 0; art < Fahrzeugart.Anzahl; art++)
        {
            if (art is not (Fahrzeugart.Zug or Fahrzeugart.Mulde)) continue;
            foreach (var f in Fahrzeuge)
            {
                if (f.Art.Nummer != art || f.Faehrt || f.Phase != Phase.Frei || f.Container != null || f.Kg > 0 || f.Verkauft) continue;
                Kran? beste = null;
                int dort = int.MaxValue;
                foreach (var a in Anlagen)
                {
                    if (a is not Kran { Phase: Anlagenphase.Steht, Schiff: { Phase: Schiffsphase.Entlaedt } s } k || Braucht(k.Wahl.Art) != art) continue;
                    int n = 0, nutz = art == Fahrzeugart.Zug ? 1 : W(Wert.MuldeKg);
                    foreach (var g in Fahrzeuge) if (g.Art.Nummer == art && g.Ziel == k.Nr && g.Phase is Phase.ZumKran or Phase.AmKran or Phase.InArbeit && g.Art.Nummer == art && g.Ziel == k.Nr) n++;
                    int noch = (s.Rest(Stueck(s.Ware)) + (k.Container != null ? 1 : k.Kg) + nutz - 1) / nutz;
                    if (n >= Math.Min(6, noch) || n >= dort || !ErreichtKran(f, k) || !Geeignet(f, k.Wahl.Ziel)) continue;
                    (beste, dort) = (k, n);
                }
                if (beste != null) { (f.Phase, f.Ziel, f.WartetSeit, f.WiederUm) = (Phase.ZumKran, beste.Nr, Takt, 0); continue; }
                Umzug(f);
            }
        }
    }

    private bool ErreichtKran(Fahrzeug f, Kran k) { foreach (var p in k.Plaetze) if (p.Art == Platzart.Kran && p.Nimmt(f.Art.Nummer) && HinUndZurueck(f, p)) return true; return false; }
    private bool HinUndZurueck(Fahrzeug f, Halteplatz p) => Gangbar(f.Ort, p.Nummer, f.Heim) && (f.Heim < 0 ? KommtHinaus(p.Nummer) : Gangbar(p.Nummer, f.Heim, f.Heim));
    private bool KommtHinaus(int platz) { foreach (var p in _ausfahrten) if (Gangbar(platz, p.Nummer, -1)) return true; return false; }

    private static bool SollLeer(Anlage a) => a.Raeumt && a.Phase == Anlagenphase.Steht || a.Phase == Anlagenphase.WirdGeraeumt;

    /// <summary>Holt etwas aus einem Lager, das geräumt wird.</summary>
    private void Umzug(Fahrzeug f)
    {
        foreach (var a in Anlagen)
        {
            if (!SollLeer(a) || !Erreichbar(f.Ort, a, f.Art.Nummer) || !Brauchbar(a, f.Art.Nummer)) continue;
            if (f.Art.Nummer == Fahrzeugart.Mulde && a is Halde { Ware: >= 0 } h && h.Kg - h.Zugesagt > 0)
            {
                int kg = Math.Min(W(Wert.MuldeKg), h.Kg - h.Zugesagt);
                if (NeueHalde(h.Ware, kg, h) is not { } ziel) continue;
                (f.Phase, f.Quelle, f.Ziel, f.Ware, f.WartetSeit, f.WiederUm) = (Phase.ZurLadung, h.Nr, ziel.Nr, h.Ware, Takt, 0);
                ziel.Unterwegs += kg;
                ziel.Ware = h.Ware;
                h.Zugesagt += kg;
                f.Zusage = kg;
                return;
            }
            if (f.Art.Nummer != Fahrzeugart.Zug || a is not Lager l) continue;
            // Zwischen zwei Portalhubwagen-Lagern fährt der Portalhubwagen selbst
            Container? beste = null;
            foreach (var p in l.Felder) if (!Besetzt.Hat(p.Nummer) && Bester(l, p.Nummer, -1) is { } c && (beste == null || (Darueber(c), c.Nr).CompareTo((Darueber(beste), beste.Nr)) < 0)) beste = c;
            if (beste == null || Umzugsziel(l, beste.Ware, l.Portal) is not { } neu) continue;
            int gleichzeitig = 0;
            foreach (var g in Fahrzeuge) if (g.Quelle == l.Nr && g.Art.Nummer == Fahrzeugart.Zug) gleichzeitig++;
            if (gleichzeitig >= Math.Max(2, l.Felder.Count / 2)) continue;
            Hole(f, beste);
            (f.Phase, f.Quelle, f.Ziel, f.WartetSeit, f.WiederUm) = (Phase.ZurLadung, l.Nr, neu.Nr, Takt, 0);
            neu.Unterwegs++;
            return;
        }
    }

    /// <summary>Wohin ein Container beim Räumen kommt: das nächste freie Lager, das ihn nimmt.</summary>
    private Lager? Umzugsziel(Lager weg, int ware, bool keinPortal)
    {
        Lager? beste = null;
        long d = 0;
        foreach (var a in Anlagen)
        {
            if (a is not Lager l || l == weg || !Aufnahme(l, ware).Leer || FreiIn(l, true) == 0 || keinPortal && l.Portal) continue;
            long e = Quadrat(l.Teil.X - weg.Teil.X, l.Teil.Y - weg.Teil.Y);
            if (beste == null || e < d) (beste, d) = (l, e);
        }
        return beste;
    }

    private void UmzugPortal()
    {
        foreach (var a in Anlagen)
        {
            if (a is not Lager { Portal: true } l || !SollLeer(a) || !EinerFrei(Fahrzeugart.Portal)) continue;
            foreach (var p in l.Felder)
            {
                if (Besetzt.Hat(p.Nummer) || Bester(l, p.Nummer, -1) is not { } c || Umzugsziel(l, c.Ware, false) is not { Portal: true } ziel) continue;
                if (Naechstes(Fahrzeugart.Portal, p.Nummer) is not { } g) continue;
                Beauftrage(g, null, c);
                ziel.Unterwegs++;
                g.Ziel = ziel.Nr;
                break;
            }
        }
    }

    // ---------------------------------------------------------------- Geräte bei der Arbeit

    /// <summary>Bringt das Gerät zum nächsten Halt seines Auftrags.</summary>
    private void Fahre(Fahrzeug g)
    {
        var kunde = Nummer(g.Partner);
        int ziel = -1, ueber = -1;
        switch (g.Art.Nummer)
        {
            case Fahrzeugart.Stapler: ziel = Flaeche.Platz(g.Stelle).Partner; break;
            case Fahrzeugart.Radlader: ziel = g.Schrittnr % 2 == 0 ? Arbeitsplatz(Flaeche.Platz(g.Stelle)) : Kippplatz(Flaeche.Platz(g.Stelle)); break;
            case Fahrzeugart.Portal:
                if (g.Schrittnr == 0)
                {
                    var c = g.Holt!;
                    if (c.Ort == Ort.Fahrzeug) (ziel, ueber) = (Flaeche.Platz(g.Stelle).Partner, kunde!.Nummer);
                    else (ziel, ueber) = (c.Bei, c.Ort == Ort.Boden ? WerBoden(c.Bei) : -1);
                }
                else if (kunde != null && kunde.Phase == Phase.AnLadung) (ziel, ueber) = (Flaeche.Platz(g.Stelle).Partner, kunde.Nummer);
                else { InsFeld(g); return; }
                break;
        }
        if (g.Ort == ziel) { Beginnt(g); return; }
        if (Losfahren(g, Flaeche.Platz(ziel), ueber)) return;
        // Kommt es nicht hin und hat noch nichts geladen, darf ein anderes ran
        if (g.Schrittnr == 0 && g.Kg == 0 && Takt - g.WartetSeit > 240) Gib(g);
    }

    /// <summary>Gibt einen Auftrag zurück, der noch nicht begonnen hat.</summary>
    private void Gib(Fahrzeug g)
    {
        if (Nummer(g.Partner) is { } k) k.Partner = -1;
        else if (g.Holt != null) g.Holt.Vergeben = false;
        if (Anlage(g.Ziel) is Lager ziel) ziel.Unterwegs--;
        (g.Partner, g.Holt, g.Ziel, g.Quelle, g.Phase, g.WartetSeit, g.WiederUm, g.PauseBis) = (-1, null, -1, -1, Phase.Bereit, Takt - 121, 0, Takt + 120);
    }

    /// <summary>Der Portalhubwagen sucht sich in den Reihen einen Platz.</summary>
    private void InsFeld(Fahrzeug g)
    {
        var c = g.Container!;
        if (Anlage(c.Lager) is not Lager { Portal: true, Steht: true } l || !Aufnahme(l, c.Ware).Leer && l.Phase != Anlagenphase.Steht)
        {
            Lager? neu = null;
            foreach (var a in Anlagen) if (a is Lager { Portal: true } b && b.Nr != c.Lager && Aufnahme(b, c.Ware).Leer && FreiIn(b) > 0) { neu = b; break; }
            // Gibt es kein anderes, kommt er doch noch in das alte. Geräumt wird es erst, wenn niemand mehr dorthin unterwegs ist.
            if (neu == null) { if (Anlage(c.Lager) is not Lager { Steht: true } bleibt) { g.Grund = new(Grundart.KeinLagerFrei, c.Ware); return; } neu = bleibt; }
            if (neu.Nr != c.Lager) { if (Anlage(c.Lager) is Lager alt) alt.Unterwegs--; neu.Unterwegs++; c.Lager = neu.Nr; }
            l = neu;
        }
        int genug = Felder.Aufwand + AufwandJeTakt, n = l.Felder.Count, ab = (int)((c.Nr * 7L + Takt / 4) % n);
        var grund = new Grund(Grundart.StapelVoll, l.Nr);
        // Erst die niedrigen Stapel, das spart später das Umstapeln
        for (int hoehe = l.Hoehe; hoehe > 0; hoehe--)
            for (int k = 0; k < n && Felder.Aufwand < genug; k++)
            {
                var p = l.Felder[(ab + k) % n];
                if (Freie(l, p.Nummer) != hoehe || Besetzt.Hat(p.Nummer) || p.Stoert.Trifft(Besetzt)) continue;
                if (g.Ort == p.Nummer) { Beginnt(g); return; }
                if (Losfahren(g, p)) return;
                grund = g.Grund;
            }
        g.Grund = grund;
    }

    /// <summary>Das Gerät ist da und fängt an.</summary>
    private void Beginnt(Fahrzeug g)
    {
        var kunde = Nummer(g.Partner);
        long dauer;
        switch (g.Art.Nummer)
        {
            case Fahrzeugart.Stapler:
                dauer = Takte(Wert.StaplerSekunden);
                if (kunde!.Phase == Phase.AnLadung) dauer += Darueber(kunde.Holt!) * (long)Takte(Wert.StaplerUmstapeln);
                (kunde.Phase, kunde.FertigUm, g.Schrittnr) = (Phase.InArbeit, 0, kunde.Phase == Phase.AnLadung ? 1 : 0);
                break;
            case Fahrzeugart.Radlader:
                dauer = Takte(g.Schrittnr % 2 == 0 ? Wert.SchaufelnSekunden : Wert.KippenSekunden);
                break;
            default:
                dauer = Takte(g.Schrittnr == 0 ? Wert.PortalGreifen : Wert.PortalAbsetzen);
                if (g.Schrittnr == 0 && g.Holt!.Ort == Ort.Stapel) dauer += Darueber(g.Holt) * (long)Takte(Wert.PortalUmstapeln);
                break;
        }
        (g.Phase, g.FertigUm, g.Grund) = (Phase.Arbeitet, Takt + dauer, new(Grundart.Arbeitet));
    }

    private void Fertig(Fahrzeug g)
    {
        var kunde = Nummer(g.Partner);
        switch (g.Art.Nummer)
        {
            case Fahrzeugart.Stapler:
                if (g.Schrittnr == 0) { Lege(kunde!.Container!, (Lager)Anlage(kunde.Container!.Lager)!, kunde.Ort); kunde.Container = null; Entladen(kunde); }
                else { var c = kunde!.Holt!; Zaehler.Umgestapelt += Darueber(c); Nimm(c); Beladen(kunde, c); }
                Erledigt(g);
                break;
            case Fahrzeugart.Radlader: Schaufel(g, kunde!); break;
            default: Portal(g, kunde); break;
        }

        void Nimm(Container c) => NimmAusStapel(c);
    }

    /// <summary>Auftrag erledigt, bereit für den nächsten.</summary>
    private void Erledigt(Fahrzeug g)
    {
        if (Nummer(g.Partner) is { } k && k.Partner == g.Nummer) k.Partner = -1;
        (g.Partner, g.Holt, g.Ziel, g.Quelle, g.Phase, g.WartetSeit, g.StehtSeit, g.WiederUm, g.Grund) = (-1, null, -1, -1, Phase.Bereit, Takt, Takt, 0, new(Grundart.KeinAuftrag));
    }

    /// <summary>Der Container ist abgeladen, das Fahrzeug ist wieder frei.</summary>
    private void Entladen(Fahrzeug f) => (f.Phase, f.Ziel, f.Quelle, f.Partner, f.WartetSeit, f.StehtSeit, f.WiederUm) = (Phase.Frei, -1, -1, -1, Takt, Takt, 0);

    /// <summary>Der Container liegt auf dem Fahrzeug: Kunden fahren hinaus, Zugmaschinen beim Räumen ins neue Lager.</summary>
    private void Beladen(Fahrzeug f, Container c)
    {
        (c.Ort, c.Bei, c.Seit, c.Vergeben, f.Container, f.Holt, f.Partner) = (Ort.Fahrzeug, f.Nummer, Takt, false, c, null, -1);
        (f.WartetSeit, f.StehtSeit, f.WiederUm, f.Quelle) = (Takt, Takt, 0, -1);
        if (f.Art.Kunde) { (f.Phase, f.Ziel, c.Lager) = (Phase.Hinaus, -1, -1); return; }
        c.Lager = f.Ziel;
        f.Phase = Phase.ZumLager;
    }

    private void Portal(Fahrzeug g, Fahrzeug? kunde)
    {
        if (g.Schrittnr == 0)
        {
            var c = g.Holt!;
            if (c.Ort == Ort.Boden)
            {
                Boden.Loesche(c.Bei);
                Bodenstand++;
                Felder.Nimm(c.Bei);
                g.Ueber = -1;
            }
            else if (c.Ort == Ort.Stapel)
            {
                Zaehler.Umgestapelt += Darueber(c);
                NimmAusStapel(c);
                c.Lager = kunde == null ? g.Ziel : -1;
            }
            else { kunde!.Container = null; kunde.Partner = -1; g.Partner = -1; Entladen(kunde); }
            (c.Ort, c.Bei, c.Seit, g.Container, g.Holt, g.Quelle) = (Ort.Fahrzeug, g.Nummer, Takt, c, null, -1);
            (g.Phase, g.Schrittnr, g.WartetSeit, g.StehtSeit, g.WiederUm) = (Phase.Anfahrt, 1, Takt, Takt, 0);
            return;
        }
        var d = g.Container!;
        g.Container = null;
        if (kunde != null) Beladen(kunde, d); else Lege(d, (Lager)Anlage(d.Lager)!, g.Ort);
        Erledigt(g);
    }

    private void Schaufel(Fahrzeug g, Fahrzeug kunde)
    {
        var h = (Halde)AnlageAm(g.Stelle)!;
        (g.Phase, g.WartetSeit, g.StehtSeit, g.WiederUm) = (Phase.Anfahrt, Takt, Takt, 0);
        if (g.Schrittnr++ % 2 == 0)
        {
            int kg = Math.Min(Math.Min(W(Wert.SchaufelKg), h.Kg), Math.Min(Nutzlast(kunde), kunde.Zusage) - kunde.Kg);
            h.Kg -= kg;
            h.Zugesagt -= kg;
            (g.Kg, g.Ware) = (kg, h.Ware);
            HaldeLeer(h);
            Zaehler.Schaufeln++;
            return;
        }
        kunde.Kg += g.Kg;
        kunde.Ware = g.Ware;
        (g.Kg, g.Ware) = (0, -1);
        if (kunde.Kg < Math.Min(Nutzlast(kunde), kunde.Zusage) && h.Kg > 0) return;
        Zugesagt(kunde, -1, kunde.Zusage - kunde.Kg);
        Erledigt(g);
        kunde.StehtSeit = Takt;
        if (kunde.Art.Kunde) { Voll(kunde); return; }
        kunde.Quelle = -1;
        Voll(kunde);
    }

    /// <summary>Gibt den Rest einer Zusage zurück, wenn nicht alles geladen wurde.</summary>
    private void Zugesagt(Fahrzeug f, int vz, int menge = -1)
    {
        int rest = menge >= 0 ? menge : f.Zusage;
        if (rest > 0)
        {
            if (Anlage(f.Quelle) is Halde h) h.Zugesagt += vz * rest;
            if (!f.Art.Kunde && Anlage(f.Ziel) is Halde z) { z.Unterwegs += vz * rest; HaldeLeer(z); }
        }
        f.Zusage = 0;
    }

    /// <summary>Der Muldenkipper hat abgekippt.</summary>
    private void Abgekippt(Fahrzeug f)
    {
        var h = (Halde)Anlage(f.Ziel)!;
        h.Unterwegs -= f.Kg;
        h.Kg += f.Kg;
        h.Ware = f.Ware;
        (f.Kg, f.Ware, f.FertigUm) = (0, -1, 0);
        Entladen(f);
    }
}
