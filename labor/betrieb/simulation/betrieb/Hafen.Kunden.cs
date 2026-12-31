using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

// Lkw der Kunden. Sie warten auf der Straße, bis am Ziel Platz für sie ist.
public sealed partial class Hafen
{
    private long _abholStueck, _abholKg;
    private int Krane(bool greifer) { int n = 0; foreach (var a in Anlagen) if (a is Kran k && k.Greifer == greifer) n++; return Math.Max(1, n); }

    /// <summary>Kunden kommen gleichmäßig, solange es etwas abzuholen gibt.</summary>
    private void Kundenschritt()
    {
        if (Takt % 20 != 0) return;
        for (int i = Draussen.Count - 1; i >= 0; i--) if (Takt - Draussen[i].Seit > 2 * TakteJeStunde) { Draussen.RemoveAt(i); Zaehler.Leer++; }
        if (Draussen.Count >= 40) return;
        _abholStueck = Math.Min(2 * TakteJeStunde, _abholStueck + 20L * W(Wert.AbholungContainerJeStunde) * Krane(false));
        _abholKg = Math.Min(2L * TakteJeStunde * W(Wert.KipperKg), _abholKg + 20L * 1000 * TonnenJeStunde());
        while (_abholStueck >= TakteJeStunde) { _abholStueck -= TakteJeStunde; Bestelle(true); }
        while (_abholKg >= (long)TakteJeStunde * W(Wert.KipperKg)) { _abholKg -= (long)TakteJeStunde * W(Wert.KipperKg); Bestelle(false); }
    }

    /// <summary>Wo der Kran den Kunden direkt belädt und keine Halde nehmen kann oder soll, kommen so viele Lkw, wie er braucht.</summary>
    private int TonnenJeStunde()
    {
        int alle = 0;
        foreach (var a in Anlagen) if (a is Kran { Greifer: true } k) alle += NurDirekt(k) ? W(Wert.BedarfTonnenJeStunde) : W(Wert.AbholungTonnenJeStunde);
        return Math.Max(alle, W(Wert.AbholungTonnenJeStunde));
    }

    private bool NurDirekt(Kran k)
    {
        if (k.Schiff is not { Phase: Schiffsphase.Entlaedt } s || !Ware(s.Ware).DirektInLkw || StellungVon(k.Nr, Abfahrt) == Stellung.Gesperrt) return false;
        return StellungVon(k.Nr, Abfahrt) == Stellung.Bevorzugt || s.Reserviert.Count == 0;
    }

    /// <summary>Welche Ware der nächste Kunde will: ausgelost nach dem, was da ist.</summary>
    private void Bestelle(bool stueck)
    {
        Span<int> da = stackalloc int[Inhalt.Waren.Length];
        long summe = 0;
        for (int w = 0; w < da.Length; w++) if (Stueck(w) == stueck) summe += da[w] = (Math.Max(0, Verfuegbar(w) - Bestellt(w)) + (stueck ? 0 : 999)) / (stueck ? 1 : 1000);
        if (summe == 0) return;
        int los = _zufall.Unter((int)Math.Min(int.MaxValue, summe));
        for (int w = 0; w < da.Length; w++)
        {
            los -= da[w];
            if (los >= 0 || da[w] == 0) continue;
            Draussen.Add(new Abholung { Ware = w, Seit = Takt });
            return;
        }
    }

    private int Bestellt(int ware) { int n = 0; foreach (var a in Draussen) if (a.Ware == ware) n++; return Stueck(ware) ? n : n * W(Wert.KipperKg); }

    /// <summary>Im Lager und, wenn der Kran direkt beladen darf, auch das im Schiff.</summary>
    private int Verfuegbar(int ware)
    {
        int n = Abholbar(ware);
        if (Ware(ware).DirektInLkw) foreach (var a in Anlagen) if (a is Kran k && DirektMoeglich(k, ware)) n += k.Schiff!.Kg;
        return n;
    }

    private bool DirektMoeglich(Kran k, int ware) => k is { Greifer: true, Phase: Anlagenphase.Steht, Schiff: { Phase: Schiffsphase.Entlaedt } s } && s.Ware == ware && s.Kg > 0 && Ware(ware).DirektInLkw && StellungVon(k.Nr, Abfahrt) != Stellung.Gesperrt
        // Beliefert der Kran gerade ein Ziel, das der Spieler bevorzugt, stünde der Kunde dort nur im Weg
        && !(k.Wahl.Art is not (Wegart.Keiner or Wegart.Kunde) && StellungVon(k.Nr, k.Wahl.Ziel) == Stellung.Bevorzugt && StellungVon(k.Nr, Abfahrt) != Stellung.Bevorzugt);

    /// <summary>Lässt Lkw herein, einen je freier Einfahrt.</summary>
    private void Einlass()
    {
        if (Draussen.Count == 0 || _einfahrten.Count == 0 || _ausfahrten.Count == 0) return;
        int drin = 0;
        foreach (var f in Fahrzeuge) if (f.Art.Kunde) drin++;
        foreach (var e in _einfahrten)
        {
            if (Besetzt.Hat(e.Nummer) || _gesperrt.Hat(e.Nummer) || MussHierHinaus(e.Nummer)) continue;
            for (int i = 0; i < Draussen.Count && drin < W(Wert.LkwHoechstens); i++)
            {
                var a = Draussen[i];
                if (!LkwZiel(a.Ware, e.Nummer, out var ziel, out var c)) continue;
                if (NeuesFahrzeug(Stueck(a.Ware) ? Fahrzeugart.Lkw : Fahrzeugart.Kipper, e, false) is not { } f) break;
                Draussen.RemoveAt(i);
                f.Ware = -1;
                Schicke(f, ziel!, a.Ware, c);
                drin++;
                break;
            }
        }
    }

    /// <summary>Wartet drinnen ein Kunde, dessen Wege hinaus alle über diese Einfahrt führen? Auf einem engen Hof kommt das vor.</summary>
    private bool MussHierHinaus(int einfahrt)
    {
        foreach (var f in Fahrzeuge)
        {
            if (f.Faehrt || f.Ort == einfahrt || !f.Art.Kunde) continue;
            // Wer erst noch laden will, traut sich nicht weiter, wenn er danach hier nicht vorbeikäme
            int ab = f.Phase == Phase.Hinaus ? f.Ort : f.Grund.Art == Grundart.WuerdeEinsperren && Takt - f.WartetSeit > 240 ? Zielplatz(f) : -1;
            if (ab < 0) continue;
            bool andersherum = false, hier = false;
            foreach (var p in _ausfahrten)
                for (int v = 0; v < Netz.Varianten; v++)
                    if (Netz.Hole(ab, p.Nummer, v) is { } r) { if (r.Beruehrt.Hat(einfahrt)) hier = true; else andersherum = true; }
            if (hier && !andersherum) return true;
        }
        return false;
    }

    /// <summary>Steht in der Einfahrt dem im Weg, der hinausmuss, und kommt selbst nicht weiter: Der Kunde fährt wieder auf die Straße und stellt sich dort vorn an.</summary>
    private void KehrtUm(Fahrzeug f)
    {
        int ware = f.Will;
        Zugesagt(f, -1);
        Hole(f, null);
        (f.Ziel, f.Quelle, f.Phase, f.WartetSeit) = (-1, -1, Phase.Hinaus, Takt);
        if (ware >= 0) Draussen.Insert(0, new Abholung { Ware = ware, Seit = Takt });
        Hinaus(f);
    }

    /// <summary>Wohin ein Lkw für diese Ware fahren könnte. Nur, wenn dort nicht schon genug sind.</summary>
    private bool LkwZiel(int ware, int von, out Anlage? ziel, out Container? c)
    {
        (ziel, c) = (null, null);
        int art = Stueck(ware) ? Fahrzeugart.Lkw : Fahrzeugart.Kipper;
        if (Ware(ware).DirektInLkw)
            foreach (var a in Anlagen)
                if (a is Kran k && DirektMoeglich(k, ware) && AnlageAm(von) != k && Dorthin(k.Nr) < Math.Min(4, k.Schiff!.Kg / W(Wert.KipperKg) + 1) && (Abholbar(ware) == 0 || Rang(new(Abfahrt, Wegart.Kunde, StellungVon(k.Nr, Abfahrt), default, 0)) <= 1) && KommtZu(k, von, art)) { ziel = k; return true; }
        int beste = int.MaxValue;
        foreach (var a in Anlagen)
        {
            if (!a.Steht || Anzahl(GeraetVon(a)) == 0 || !Brauchbar(a, art) || !Hat(a, ware, out var d, von)) continue;
            int plaetze = 0;
            foreach (var p in a.Plaetze) if (p.Art is Platzart.Lager or Platzart.Uebergabe or Platzart.Laden && p.Nimmt(art)) plaetze++;
            int grenze = a is Lager { Portal: false } ? Math.Max(1, plaetze * 2 / 3) : plaetze, dort = Dorthin(a.Nr);
            if (dort >= grenze || dort * 100 / grenze >= beste || !Erreichbar(von, a, art)) continue;
            (beste, ziel, c) = (dort * 100 / grenze, a, d);
        }
        return ziel != null;
    }

    private bool KommtZu(Kran k, int von, int art) { foreach (var p in k.Plaetze) if (p.Art == Platzart.Kran && p.Nimmt(art) && Gangbar(von, p.Nummer, -1) && KommtHinaus(p.Nummer)) return true; return false; }

    /// <summary>Hat die Anlage etwas von dieser Ware? Mit „von“ zählt nur, was ein Lkw von dort aus erreicht und wo ihn ein Gerät bedienen kann.</summary>
    private bool Hat(Anlage a, int ware, out Container? c, int von = -1)
    {
        c = null;
        if (a is Halde h) return h.Ware == ware && h.Kg - h.Zugesagt > 0;
        if (a is not Lager l || l.Bestand == 0) return false;
        bool frei = false;
        foreach (var p in l.Felder)
        {
            if (Bester(l, p.Nummer, ware) is not { } d) continue;
            if (von >= 0 && !l.Portal && !(Gangbar(von, p.Nummer, -1) && KommtHinaus(p.Nummer) && Brauchbar(p))) continue;
            bool f = l.Portal || !Besetzt.Hat(p.Nummer);
            if (c == null || f && !frei || f == frei && (Darueber(d), d.Seit, d.Nr).CompareTo((Darueber(c), c.Seit, c.Nr)) < 0) (c, frei) = (d, f);
        }
        return c != null;
    }

    private int Dorthin(int nr) { int n = 0; foreach (var f in Fahrzeuge) if (f.Art.Kunde && f.Phase != Phase.Hinaus && (f.Quelle == nr || f.Ziel == nr)) n++; return n; }

    private void Schicke(Fahrzeug f, Anlage a, int ware, Container? c)
    {
        (f.WartetSeit, f.WiederUm, f.Will) = (Takt, 0, ware);
        if (a is Kran) { (f.Phase, f.Ziel) = (Phase.ZumKran, a.Nr); return; }
        (f.Phase, f.Quelle, f.Ziel) = (Phase.ZurLadung, a.Nr, -1);
        if (c != null) { Hole(f, c); return; }
        var h = (Halde)a;
        f.Zusage = Math.Min(W(Wert.KipperKg), h.Kg - h.Zugesagt);
        h.Zugesagt += f.Zusage;
    }

    /// <summary>Der Kunde bekommt am bisherigen Ziel nichts: woanders laden, sonst leer hinaus.</summary>
    private void SucheHalde(Fahrzeug f)
    {
        Zugesagt(f, -1);
        Hole(f, null);
        (f.Ziel, f.Quelle) = (-1, -1);
        if (f.Will >= 0 && LkwZiel(f.Will, f.Ort, out var a, out var c)) { Schicke(f, a!, f.Will, c); return; }
        (f.Phase, f.WartetSeit) = (Phase.Hinaus, Takt);
        Zaehler.Leer++;
    }

    /// <summary>Der Lkw ist zum Tor hinaus.</summary>
    private void FaehrtAb(Fahrzeug f)
    {
        if (f.Container is { } c) { Abgefahren[c.Ware]++; Container.Remove(c); Zaehler.LkwBeladen++; }
        if (f.Kg > 0) { Abgefahren[f.Ware] += f.Kg; Zaehler.LkwBeladen++; }
        Zugesagt(f, -1, Math.Max(0, f.Zusage - f.Kg));
        Hole(f, null);
        Entferne(f);
    }
}
