using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

// Schiffe und Krane
public sealed partial class Hafen
{
    /// <summary>Jeder Kranplatz ist ein Liegeplatz.</summary>
    private void Kranschritt(Kran k)
    {
        if (k.Schiff == null && k.Phase == Anlagenphase.Steht && Takt % 20 == 0) HoleSchiff(k);
        if (k.Schiff is { } s)
        {
            if (s.Phase == Schiffsphase.LegtAn && Takt >= s.FertigUm) { s.Phase = Schiffsphase.Entlaedt; (k.ArbeitSchiff, k.WarteSchiff) = (0, 0); ReserviereNeu(); }
            if (s.Phase == Schiffsphase.LegtAb && Takt >= s.FertigUm)
            {
                Schiffe.Remove(s);
                k.Schiff = null;
                Zaehler.Schiffe++;
            }
        }
        Arbeite(k);
        if (k.Schiff is { Phase: Schiffsphase.Entlaedt } t)
        {
            var w = Wartegrund(k.Grund.Art);
            k.Gewartet[(int)w]++;
            k.Arbeit++;
            k.ArbeitSchiff++;
            if (w == Wartet.Fahrzeuge) k.WarteSchiff++;
            if (t.Rest(Stueck(t.Ware)) == 0 && k.Zustand == Kranphase.Frei)
            {
                t.Phase = Schiffsphase.LegtAb;
                t.FertigUm = Takt + Takte(Wert.AblegenSekunden);
                t.Reserviert.Clear();
                k.Schiffe++;
                k.AnteilZuletzt = (int)(k.WarteSchiff * 100 / Math.Max(1, k.ArbeitSchiff));
            }
        }
    }

    private static Wartet Wartegrund(Grundart g) => g switch
    {
        Grundart.KranArbeitet or Grundart.Keiner => Wartet.Nicht,
        Grundart.WartetAufFahrzeug or Grundart.FehltGeraet or Grundart.BodenVoll => Wartet.Fahrzeuge,
        Grundart.KeinKundeDa or Grundart.KranWartetAufKunde => Wartet.Kunde,
        Grundart.AuslegerImWeg => Wartet.Ausleger,
        _ => Wartet.Platz,
    };

    private void HoleSchiff(Kran k)
    {
        foreach (var s in Schiffe)
        {
            if (s.Phase != Schiffsphase.Wartet || Stueck(s.Ware) == k.Greifer || s.Wunsch >= 0 && s.Wunsch != k.Nr) continue;
            (s.Phase, s.Kran, s.FertigUm, k.Schiff) = (Schiffsphase.LegtAn, k.Nr, Takt + Takte(Wert.AnlegenSekunden), s);
            ReserviereNeu();
            return;
        }
    }

    private void Arbeite(Kran k)
    {
        switch (k.Zustand)
        {
            case Kranphase.Frei:
                if (k.Schiff is not { } s) { k.Grund = new(Grundart.KeinSchiff, k.Nr); k.Wahl = default; return; }
                if (s.Phase == Schiffsphase.LegtAn) { k.Grund = new(Grundart.SchiffLegtAn, s.Nr); return; }
                if (s.Phase == Schiffsphase.LegtAb || s.Rest(Stueck(s.Ware)) == 0) { k.Grund = new(Grundart.SchiffLegtAb, s.Nr); return; }
                if (k.Wahl.Art != Wegart.Keiner || k.Wahl.Satz.Leer || Takt % 4 == k.Nr % 4) k.Wahl = Waehle(k, s.Ware);
                if (k.Wahl.Art == Wegart.Keiner) { k.Grund = k.Wahl.Satz; return; }
                Greife(k, s);
                break;
            case Kranphase.Greift:
                k.Grund = new(Grundart.KranArbeitet, k.Nr);
                if (Takt < k.FertigUm) return;
                k.Zustand = Kranphase.Haelt;
                WaehleNeu(k);
                SetzeAb(k);
                break;
            case Kranphase.Haelt:
                if (Takt % 4 != k.Nr % 4) return;
                WaehleNeu(k);
                SetzeAb(k);
                break;
            case Kranphase.SetztAb:
                k.Grund = new(Grundart.KranArbeitet, k.Nr);
                if (Takt < k.FertigUm) return;
                Abgesetzt(k);
                k.Zustand = Kranphase.Frei;
                k.Bewegungen++;
                break;
        }
    }

    private int Spieldauer(Kran k) => Takte(k.Greifer ? Wert.GreiferkranSekunden : Wert.ContainerkranSekunden);

    private void Greife(Kran k, Schiff s)
    {
        if (Stueck(s.Ware))
        {
            var c = s.Container[^1];
            s.Container.RemoveAt(s.Container.Count - 1);
            (c.Ort, c.Bei, c.Seit, k.Container) = (Ort.Kran, k.Nr, Takt, c);
        }
        else
        {
            // Nie mehr greifen, als am Ziel noch Platz hat
            int kg = Math.Min(W(Wert.GreiferKg), s.Kg);
            if (Anlage(k.Wahl.Ziel) is Halde h) kg = Math.Min(kg, Reserviert(s, h.Nr) + FreiIn(h));
            s.Kg -= kg;
            k.Kg = kg;
        }
        k.Ware = s.Ware;
        Halte(k, 1);
        (k.Zustand, k.FertigUm, k.Grund) = (Kranphase.Greift, Takt + Spieldauer(k) / 2, new(Grundart.KranArbeitet, k.Nr));
    }

    /// <summary>Hält am Ziel Platz für das frei, was am Haken hängt, oder gibt ihn wieder her.</summary>
    private void Halte(Kran k, int vz)
    {
        if (Anlage(k.Wahl.Ziel) is not { } a) return;
        int menge = vz * (k.Container != null ? 1 : k.Kg);
        if (a is Lager l) { l.Unterwegs += menge; k.Container!.Lager = vz > 0 ? l.Nr : -1; }
        else if (a is Halde h) { h.Unterwegs += menge; if (h.Ware < 0 && vz > 0) h.Ware = k.Ware; HaldeLeer(h); }
        if (vz > 0 && k.Schiff is { } s) Reserviere(s, a.Nr, -menge);
    }

    private static void HaldeLeer(Halde h) { if (h.Kg == 0 && h.Unterwegs == 0) h.Ware = -1; }

    /// <summary>Solange die Ladung noch am Haken hängt, darf sich das Ziel ändern: Der Spieler stellt um, ein Kunde kommt oder das Lager wird geräumt.</summary>
    private void WaehleNeu(Kran k)
    {
        var alt = k.Wahl;
        Halte(k, -1);
        var neu = Waehle(k, k.Ware);
        if (k.Kg > 0 && Anlage(neu.Ziel) is Halde h && Reserviert(k.Schiff, h.Nr) + FreiIn(h) < k.Kg) neu = new(Wegart.Keiner, -2, new(Grundart.Voll, h.Nr));
        k.Wahl = neu;
        Halte(k, 1);
        if (alt.Ziel != neu.Ziel) Zaehler.Umgeleitet++;
    }

    private void SetzeAb(Kran k)
    {
        switch (k.Wahl.Art)
        {
            case Wegart.Keiner: k.Grund = k.Wahl.Satz; return;
            case Wegart.Direkt:
                (k.ZielX, k.ZielY) = Abwurf(k, (Halde)Anlage(k.Wahl.Ziel)!);
                (k.ZielFahrzeug, k.ZielPlatz) = (-1, -1);
                break;
            case Wegart.Boden:
                k.ZielPlatz = -1;
                int blockiert = -1;
                bool vorrang = false;
                foreach (var p in k.Plaetze)
                {
                    if (p.Art != Platzart.Boden || _gesperrt.Hat(p.Nummer) || !Erreicht(p, Fahrzeugart.Portal)) continue;
                    // Wartet jemand schon lange darauf, hier vorbeizukommen, stellt der Kran ihm keinen neuen Container in den Weg
                    if (_vorrang >= 0 && _freihalten.Hat(p.Nummer)) { vorrang = true; continue; }
                    if (!Boden.Hat(p.Nummer) && !Besetzt.Hat(p.Nummer) && !p.Konflikt.Trifft(Besetzt) && Felder.Stelle(p.Nummer)) { k.ZielPlatz = p.Nummer; break; }
                    if (blockiert < 0) blockiert = p.Nummer;
                }
                if (k.ZielPlatz < 0 && vorrang && blockiert < 0) { k.Grund = new(Grundart.PlatzFreigehalten, _vorrang); return; }
                if (k.ZielPlatz < 0) { k.Grund = new(Anzahl(Fahrzeugart.Portal) == 0 ? Grundart.FehltGeraet : Grundart.BodenVoll, k.Wahl.Ziel, Fahrzeugart.Portal); return; }
                Boden.Setze(k.ZielPlatz);
                Bodenstand++;
                var b = Flaeche.Platz(k.ZielPlatz);
                (k.ZielX, k.ZielY, k.ZielFahrzeug) = (b.X, b.Y, -1);
                break;
            default:
                var f = k.Wahl.Art == Wegart.Kunde ? KundeAm(k) : FahrzeugAm(k, k.Wahl.Art == Wegart.Mulde ? Fahrzeugart.Mulde : Fahrzeugart.Zug);
                if (f == null)
                {
                    int art = Braucht(k.Wahl.Art);
                    k.Grund = art < 0 ? new(Grundart.KranWartetAufKunde, Abfahrt) : new(Anzahl(art) == 0 ? Grundart.FehltGeraet : Grundart.WartetAufFahrzeug, k.Wahl.Ziel, art);
                    return;
                }
                var o = PlatzVon(f);
                (k.ZielX, k.ZielY, k.ZielFahrzeug, k.ZielPlatz) = (o.X, o.Y, f.Nummer, -1);
                break;
        }
        // Reicht ein anderer Ausleger gerade in denselben Raum, wartet dieser, bis er weggeschwenkt ist
        foreach (var a in Anlagen)
        {
            if (a is not Kran { Zustand: Kranphase.SetztAb } n || n == k || !Nah(k, n)) continue;
            k.Grund = new(Grundart.AuslegerImWeg, n.Nr);
            if (k.Wahl.Art == Wegart.Boden) { Boden.Loesche(k.ZielPlatz); Bodenstand++; Felder.Nimm(k.ZielPlatz); }
            return;
        }
        if (k.ZielFahrzeug >= 0) { var f = Nummer(k.ZielFahrzeug)!; (f.Phase, f.FertigUm) = (Phase.InArbeit, 0); }
        (k.Zustand, k.FertigUm, k.Grund) = (Kranphase.SetztAb, Takt + (Spieldauer(k) + 1) / 2, new(Grundart.KranArbeitet, k.Nr));
    }

    /// <summary>Zählt, wie oft ein Container auf den Boden kam oder wegkam. Für Prüfung und Ansicht.</summary>
    public int Bodenstand { get; private set; }

    /// <summary>Kommen sich zwei Ausleger beim Absetzen zu nahe? Gerechnet wird mit den Strecken vom Kran zum Ziel.</summary>
    private bool Nah(Kran a, Kran b)
    {
        long d = W(Wert.AuslegerAbstand);
        // Beide Strecken in 2-m-Schritten abzugehen reicht bei höchstens 54 m und bleibt ganzzahlig
        for (int i = 0; i <= 27; i++)
            for (int j = 0; j <= 27; j++)
            {
                long dx = a.X + (long)(a.ZielX - a.X) * i / 27 - b.X - (long)(b.ZielX - b.X) * j / 27, dy = a.Y + (long)(a.ZielY - a.Y) * i / 27 - b.Y - (long)(b.ZielY - b.Y) * j / 27;
                if (dx * dx + dy * dy < d * d) return true;
            }
        return false;
    }

    private void Abgesetzt(Kran k)
    {
        switch (k.Wahl.Art)
        {
            case Wegart.Direkt:
                var h = (Halde)Anlage(k.Wahl.Ziel)!;
                h.Unterwegs -= k.Kg;
                h.Kg += k.Kg;
                h.Ware = k.Ware;
                break;
            case Wegart.Boden:
                var c = k.Container!;
                (c.Ort, c.Bei, c.Seit) = (Ort.Boden, k.ZielPlatz, Takt);
                break;
            default:
                var f = Nummer(k.ZielFahrzeug)!;
                if (k.Container is { } d)
                {
                    (d.Ort, d.Bei, d.Seit, f.Container, f.Ziel) = (Ort.Fahrzeug, f.Nummer, Takt, d, d.Lager);
                    (f.Phase, f.WartetSeit) = (Phase.ZumLager, Takt);
                    break;
                }
                f.Kg += k.Kg;
                f.Ware = k.Ware;
                if (k.Wahl.Art == Wegart.Mulde) f.Quelle = k.Wahl.Ziel;
                (f.Phase, f.WartetSeit) = (Phase.AmKran, Takt);
                if (f.Kg >= Nutzlast(f)) Voll(f);
                break;
        }
        (k.Container, k.Kg, k.ZielFahrzeug) = (null, 0, -1);
    }

    private int Nutzlast(Fahrzeug f) => W(f.Art.Nummer == Fahrzeugart.Mulde ? Wert.MuldeKg : Wert.KipperKg);

    /// <summary>Das Fahrzeug mit Schüttgut ist fertig beladen und fährt zur Halde oder zum Tor.</summary>
    private void Voll(Fahrzeug f)
    {
        f.WartetSeit = Takt;
        if (f.Art.Kunde) { f.Phase = Phase.Hinaus; f.Ziel = f.Quelle = -1; return; }
        // Am Kran steht in Quelle die Halde, für die geladen wurde
        if (Anlage(f.Ziel) is Kran) { f.Ziel = f.Quelle; f.Quelle = -1; }
        f.Phase = Phase.ZumLager;
    }

    /// <summary>Ein Fahrzeug dieser Art, das unter dem Kran steht und noch Platz hat. Das schon angefangene zuerst.</summary>
    private Fahrzeug? FahrzeugAm(Kran k, int art)
    {
        Fahrzeug? beste = null;
        foreach (var f in Fahrzeuge)
        {
            if (f.Phase != Phase.AmKran || f.Faehrt || f.Art.Nummer != art || f.Ziel != k.Nr || f.Container != null) continue;
            if (f.Kg > 0 && (f.Ware != k.Ware || art == Fahrzeugart.Mulde && f.Quelle != k.Wahl.Ziel || f.Kg + k.Kg > Nutzlast(f))) continue;
            if (beste == null || f.Kg > beste.Kg || f.Kg == beste.Kg && (f.WartetSeit, f.Nummer).CompareTo((beste.WartetSeit, beste.Nummer)) < 0) beste = f;
        }
        return beste;
    }

    /// <summary>Der Kunde, der unter dem Kran auf Schüttgut wartet.</summary>
    private Fahrzeug? KundeAm(Kran k)
    {
        Fahrzeug? beste = null;
        foreach (var f in Fahrzeuge)
        {
            if (f.Art.Nummer != Fahrzeugart.Kipper || f.Ziel != k.Nr || f.Faehrt || f.Phase is not (Phase.AmKran or Phase.InArbeit)) continue;
            if (f.Phase == Phase.InArbeit) { if (k.Zustand != Kranphase.SetztAb) continue; }
            if (f.Ware >= 0 && k.Schiff != null && f.Ware != k.Schiff.Ware || f.Kg + Math.Max(k.Kg, 1) > Nutzlast(f)) continue;
            if (beste == null || f.Kg > beste.Kg || f.Kg == beste.Kg && (f.WartetSeit, f.Nummer).CompareTo((beste.WartetSeit, beste.Nummer)) < 0) beste = f;
        }
        return beste;
    }

    /// <summary>Wer angefangen wurde und nicht mehr drankommt, fährt mit dem, was er hat.</summary>
    private void AmKran(Fahrzeug f)
    {
        var k = Kran(f.Ziel);
        bool nochmal = k is { Schiff.Phase: Schiffsphase.Entlaedt } && (k.Zustand != Kranphase.Frei || k.Schiff!.Rest(Stueck(k.Schiff.Ware)) > 0) && k.Phase == Anlagenphase.Steht;
        bool passt = nochmal && (f.Ware < 0 || f.Ware == k!.Schiff!.Ware);
        int braucht = k == null ? -1 : k.Wahl.Art == Wegart.Kunde ? Fahrzeugart.Kipper : Braucht(k.Wahl.Art);
        // Drei Minuten lang hat der Kran nichts für diese Fahrzeugart, oder das Ziel ist ein anderes geworden
        bool vergeblich = !passt || Takt - f.WartetSeit > 360 && braucht != f.Art.Nummer || f.Kg > 0 && f.Art.Nummer == Fahrzeugart.Mulde && f.Quelle != k!.Wahl.Ziel
            // Der nächste Griff passt nicht mehr hinein. Bliebe er stehen, warteten Kran und Fahrzeug aufeinander.
            || f.Kg > 0 && k!.Kg > 0 && f.Kg + k.Kg > Nutzlast(f);
        // Ein Kunde wartet leer höchstens eine Stunde unter dem Kran
        if (Takt - f.WartetSeit > TakteJeStunde) { vergeblich = true; if (f.Kg == 0) f.Will = -1; }
        if (f.Kg > 0 && vergeblich) { Voll(f); return; }
        if (!vergeblich) { f.Grund = k!.Wahl.Art == Wegart.Keiner ? new(Grundart.KranHatNichts, k.Nr) : new(Grundart.WartetAufKran, k.Nr); return; }
        if (f.Art.Kunde) { SucheHalde(f); return; }
        (f.Phase, f.Ziel, f.Quelle, f.WartetSeit) = (Phase.Frei, -1, -1, Takt);
    }
}
