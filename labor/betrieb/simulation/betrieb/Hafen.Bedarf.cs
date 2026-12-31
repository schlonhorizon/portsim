using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

/// <summary>Was einer Kette fehlt oder schlecht läuft. Erscheint an der Linie oder am Bauwerk und verschwindet von selbst.</summary>
public enum Meldung { FehltGeraet, ZuWenige, KeinZiel, KeineAbfahrt, KundenBedarf, WartetAufFahrzeuge, StehtHerum, KeinPlatzFuerSchiff, Quert }

/// <param name="Art">Fahrzeugart, wenn es um eine geht.</param>
public readonly record struct Hinweis(Meldung Was, int Anlage, int Art = -1, int Da = 0, int Soll = 0);

/// <summary>Empfohlene Zahl einer Fahrzeugart für den ganzen Hafen.</summary>
public readonly record struct Bedarf(int Art, int Soll, int Da, int Plaetze);

// Fahrzeugbedarf nach VERFAHREN.md, Abschnitt 5
public sealed partial class Hafen
{
    /// <summary>
    /// Ohne Messung: Fahrten je Stunde × Umlauf ÷ 60, aufgerundet, ab 5 Fahrzeugen mit 15 % Reserve.
    /// Zählt für jeden Kran den Weg, den er als ersten nehmen würde, wenn alle Geräte da wären.
    /// </summary>
    public List<Bedarf> Bedarfe()
    {
        // Gerechnet wird in Tausendstel Fahrzeugen
        Span<long> soll = stackalloc long[Fahrzeugart.Anzahl];
        var imStapler = 0L;
        foreach (var a in Anlagen)
        {
            if (a is not Kran { Steht: true } k) continue;
            // Der übliche Weg. Dazu der eine, den die Ladung am Kai braucht, wenn für sie sonst keiner geht: Kühlcontainer dürfen nicht in jedes Lager.
            var haupt = Hauptziel(k);
            var fehlt = FehlenderWeg(k);
            if (fehlt is { } x && haupt is { } y && Braucht(x.Art) == Braucht(y.Art)) fehlt = null;
            for (int i = 0; i < 2; i++)
            {
                if ((i == 0 ? haupt : fehlt) is not { } w) continue;
                int m = Math.Max(0, w.Meter);
                switch (w.Art)
                {
                    case Wegart.Zugmaschine:
                        soll[Fahrzeugart.Zug] += (long)W(Wert.BedarfContainerJeStunde) * (W(Wert.BedarfZugSekunden) * 1000L + (long)W(Wert.BedarfZugJe100Meter) * m * 10) / 3600;
                        imStapler += W(Wert.BedarfContainerJeStunde) * 1000L;
                        break;
                    case Wegart.Boden: soll[Fahrzeugart.Portal] += (long)W(Wert.BedarfContainerJeStunde) * (W(Wert.BedarfPortalSekunden) * 1000L + (long)W(Wert.BedarfPortalJe100Meter) * m * 10) / 3600; break;
                    case Wegart.Mulde: soll[Fahrzeugart.Mulde] += (long)W(Wert.BedarfTonnenJeStunde) * 1000 / W(Wert.MuldeKg) * (W(Wert.BedarfMuldeSekunden) * 1000L + (long)W(Wert.BedarfMuldeJe100Meter) * m * 10) / 3600; break;
                }
            }
        }
        // Abholung: verteilt auf die Lager, aus denen Kunden etwas bekommen
        int stapler = 0, portal = 0, halden = 0;
        foreach (var a in Anlagen) if (a.Steht) { if (a is Lager l) { if (l.Portal) portal++; else stapler++; } else if (a is Halde) halden++; }
        long abholung = W(Wert.AbholungContainerJeStunde) * 1000L * Krane(false);
        if (stapler > 0) soll[Fahrzeugart.Stapler] = (imStapler + abholung * stapler / (stapler + portal) * W(Wert.BedarfUmstapelnProzent) / 100) / W(Wert.BedarfStaplerJeStunde);
        if (portal > 0) soll[Fahrzeugart.Portal] += abholung * portal / (stapler + portal) * W(Wert.BedarfPortalSekunden) / 3600;
        if (halden > 0) soll[Fahrzeugart.Radlader] = Math.Max(1000L, W(Wert.AbholungTonnenJeStunde) * 1000L * Krane(true) / W(Wert.BedarfRadladerTonnen));
        var alle = new List<Bedarf>();
        for (int art = 0; art < Fahrzeugart.Anzahl; art++)
        {
            if (Fahrzeugart.Alle[art].Kunde) continue;
            long s = soll[art];
            if (s >= W(Wert.BedarfReserveAb) * 1000L) s = s * (100 + W(Wert.BedarfReserveProzent)) / 100;
            int da = Anzahl(art), n = (int)((s + 999) / 1000);
            if (n > 0 || da > 0) alle.Add(new(art, n, da, FreieHeime(art).Count));
        }
        return alle;
    }

    /// <summary>Kann der Kran die Ladung am Kai nirgends hinbringen, und zu einem Lager fehlt nur das Fahrzeug? Dann ist das der Weg dorthin.</summary>
    private Kranweg? FehlenderWeg(Kran k)
    {
        if (k.Schiff is not { Phase: Schiffsphase.LegtAn or Schiffsphase.Entlaedt } s) return null;
        var wege = Wege(k, s.Ware);
        foreach (var w in wege) if (w.Hindernis.Leer) return null;
        foreach (var w in wege) if (w.Hindernis.Art == Grundart.FehltGeraet) return w;
        return null;
    }

    /// <summary>Der erste Weg, den dieser Kran nähme, wenn alle Geräte da wären und Platz ist.</summary>
    private Kranweg? Hauptziel(Kran k)
    {
        Kranweg? beste = null;
        foreach (var a in Anlagen)
        {
            if (a is not (Lager or Halde) || a is Halde != k.Greifer || !a.Steht || StellungVon(k.Nr, a.Nr) is Stellung.Gesperrt || a.Phase != Anlagenphase.Steht) continue;
            var art = Womit(k, a);
            int m = Meter(k, a, art);
            if (m < 0) continue;
            var w = new Kranweg(a.Nr, art, StellungVon(k.Nr, a.Nr), default, m);
            if (beste == null || Rang(w) < Rang(beste.Value) || Rang(w) == Rang(beste.Value) && m < beste.Value.Meter) beste = w;
        }
        return beste;
    }

    /// <summary>Sobald die Schätzung nichts mehr taugt: Anteil der Zeit in Prozent, die der Kran auf Fahrzeuge gewartet hat. -1, solange zu wenige Schiffe da waren.</summary>
    public int Warteanteil(Kran k) => k.Schiffe < W(Wert.MessenAbSchiff) || k.Arbeit == 0 ? -1 : (int)(k.Gewartet[(int)Wartet.Fahrzeuge] * 100 / k.Arbeit);

    /// <summary>Anteil der Zeit in Prozent, die Fahrzeuge dieser Art auf ihrem Stellplatz standen.</summary>
    public int Leerlauf(int art)
    {
        long da = 0, alle = 0;
        foreach (var f in Fahrzeuge) if (f.Art.Nummer == art && f.Heim >= 0) { da += f.Daheim; alle += f.Daheim + f.Beschaeftigt; }
        return alle < TakteJeStunde ? -1 : (int)(da * 100 / alle);
    }

    /// <summary>Beginnt die Messung neu, weil sich an der Kette etwas geändert hat.</summary>
    private void MessungNeu()
    {
        StaemmeNeu();
        foreach (var a in Anlagen) if (a is Kran k) { (k.Arbeit, k.Bewegungen, k.Schiffe) = (0, 0, 0); Array.Clear(k.Gewartet); }
        foreach (var f in Fahrzeuge) (f.Beschaeftigt, f.Daheim) = (0, 0);
    }

    /// <summary>Alles, was der Hafen gerade meldet. Auf einem leeren Terminal nichts.</summary>
    public List<Hinweis> Hinweise()
    {
        var alle = new List<Hinweis>();
        var bedarf = Bedarfe();
        Bedarf Von(int art) { foreach (var b in bedarf) if (b.Art == art) return b; return new(art, 0, Anzahl(art), 0); }
        void Geraet(int anlage, int art)
        {
            var b = Von(art);
            if (b.Da == 0) alle.Add(new(Meldung.FehltGeraet, anlage, art, 0, Math.Max(1, b.Soll)));
            else if (b.Da < b.Soll) alle.Add(new(Meldung.ZuWenige, anlage, art, b.Da, b.Soll));
        }
        foreach (var a in Anlagen)
        {
            // Beim Umrüsten schon vorher sagen, was das neue Lager braucht (VERFAHREN.md, Härtefall 1)
            if (a.Danach is { Containerlager: true } neu)
            {
                int art = neu.Art == Teilart.PortalLager ? Fahrzeugart.Portal : Fahrzeugart.Stapler;
                if (Anzahl(art) == 0) alle.Add(new(Meldung.FehltGeraet, a.Nr, art, 0, Math.Max(1, Umruestbedarf(art))));
            }
            if (!a.Steht) continue;
            switch (a)
            {
                case Lager l:
                    Geraet(l.Nr, l.Portal ? Fahrzeugart.Portal : Fahrzeugart.Stapler);
                    if (!Abfahrbar(l)) alle.Add(new(Meldung.KeineAbfahrt, l.Nr));
                    break;
                case Halde h:
                    Geraet(h.Nr, Fahrzeugart.Radlader);
                    if (!Abfahrbar(h)) alle.Add(new(Meldung.KeineAbfahrt, h.Nr));
                    foreach (var s in Querungen(h)) alle.Add(new(Meldung.Quert, h.Nr, s, 0, W(Wert.AbholungTonnenJeStunde) * 2000 / W(Wert.SchaufelKg)));
                    break;
                case Kran k:
                    var w = Hauptziel(k);
                    if (w == null)
                    {
                        if (k.Greifer && StellungVon(k.Nr, Abfahrt) != Stellung.Gesperrt && _einfahrten.Count > 0) alle.Add(new(Meldung.KundenBedarf, k.Nr, Fahrzeugart.Kipper, 0, W(Wert.BedarfTonnenJeStunde) * 1000 / W(Wert.KipperKg)));
                        else alle.Add(new(Meldung.KeinZiel, k.Nr));
                    }
                    else if (Braucht(w.Value.Art) is >= 0 and var art && art != Fahrzeugart.Portal) Geraet(k.Nr, art);
                    if (FehlenderWeg(k) is { } fw && (w == null || Braucht(fw.Art) != Braucht(w.Value.Art))) Geraet(k.Nr, Braucht(fw.Art));
                    if (Warteanteil(k) >= W(Wert.WarteanteilMelden)) alle.Add(new(Meldung.WartetAufFahrzeuge, k.Nr, w == null ? -1 : Braucht(w.Value.Art), Warteanteil(k)));
                    if (k.Schiff is { OhnePlatz: > 0, Phase: Schiffsphase.LegtAn or Schiffsphase.Entlaedt } sch && !(w == null && k.Greifer && Ware(sch.Ware).DirektInLkw && StellungVon(k.Nr, Abfahrt) != Stellung.Gesperrt)) alle.Add(new(Meldung.KeinPlatzFuerSchiff, k.Nr, sch.Ware, sch.OhnePlatz));
                    break;
            }
        }
        // Zu viele Fahrzeuge kosten auch. Gemeldet wird erst nach der Messung und nie, solange ein Lager umgerüstet wird.
        if (!Anlagen.Exists(a => a.Danach != null))
            foreach (var b in bedarf) if (b.Da > b.Soll && Leerlauf(b.Art) >= W(Wert.LeerlaufMelden)) alle.Add(new(Meldung.StehtHerum, -1, b.Art, b.Da, b.Soll));
        return alle;
    }

    private int Umruestbedarf(int art)
    {
        long jeStunde = (W(Wert.BedarfContainerJeStunde) + W(Wert.AbholungContainerJeStunde)) * (long)Krane(false);
        return (int)(art == Fahrzeugart.Portal ? (jeStunde * W(Wert.BedarfPortalSekunden) + 3599) / 3600 : (jeStunde + W(Wert.BedarfStaplerJeStunde) - 1) / W(Wert.BedarfStaplerJeStunde));
    }

    /// <summary>Kommt ein Lkw vom Tor hinein und wieder hinaus?</summary>
    private bool Abfahrbar(Anlage a)
    {
        int art = a is Halde ? Fahrzeugart.Kipper : Fahrzeugart.Lkw;
        foreach (var p in a.Plaetze)
        {
            if (!p.Nimmt(art) || p.Art is not (Platzart.Lager or Platzart.Uebergabe or Platzart.Laden) || !Brauchbar(p)) continue;
            bool rein = false, raus = false;
            foreach (var e in _einfahrten) rein |= Gangbar(e.Nummer, p.Nummer, -1);
            foreach (var e in _ausfahrten) raus |= rein && Gangbar(p.Nummer, e.Nummer, -1);
            if (rein && raus) return true;
        }
        return false;
    }

    /// <summary>Terminalstraßen, die der Radlader zwischen Schüttung und Lkw überquert.</summary>
    private List<int> Querungen(Halde h)
    {
        var alle = new List<int>();
        foreach (var a in Anlagen)
        {
            if (a.Teil.Art != Teilart.Strasse || !a.Steht) continue;
            Halteplatz? s = null;
            foreach (var p in h.Plaetze)
            {
                if (p.Art == Platzart.Schaufel) s = p;
                if (p.Art != Platzart.Kippen || s == null) continue;
                int w = Zahl.Winkel(p.X - s.X, p.Y - s.Y), lang = (int)Zahl.Wurzel(Quadrat(p.X - s.X, p.Y - s.Y));
                if (!new Rechteck((p.X + s.X) / 2, (p.Y + s.Y) / 2, w, lang / 2, 1700, "").Trifft(a.Werk!.Fest[0], 0)) continue;
                alle.Add(a.Nr);
                break;
            }
        }
        return alle;
    }

    public List<Halteplatz> FreieHeime(int art)
    {
        var frei = new List<Halteplatz>();
        foreach (var a in Anlagen)
        {
            if (a.Teil.Art != Teilart.Parkplatz || a.Phase != Anlagenphase.Steht || a.Teil.Wert != art) continue;
            foreach (var p in a.Plaetze)
            {
                bool belegt = Besetzt.Hat(p.Nummer);
                foreach (var f in Fahrzeuge) belegt |= f.Heim == p.Nummer;
                if (!belegt) frei.Add(p);
            }
        }
        return frei;
    }
}
