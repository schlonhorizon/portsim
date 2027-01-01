using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

// Alles, was den Hafen von außen ändert, geht hier hindurch
public sealed partial class Hafen
{
    /// <summary>Was würde der Befehl tun? Ändert nichts, gibt dieselbe Antwort wie der Befehl selbst.</summary>
    public Antwort Vorschau(Befehl b) => Pruefe(b, out _);

    /// <summary>Führt einen Befehl aus. Bei Nein hat sich nichts geändert.</summary>
    public Antwort Tue(Befehl b)
    {
        var a = Pruefe(b, out var tu);
        if (!a.Ja) return a;
        int nr = tu!();
        return a with { Nr = nr };
    }

    private Antwort Pruefe(Befehl b, out Func<int>? tu)
    {
        tu = null;
        var z = b.Zahlen;
        int Z(int i) => i < z.Length ? z[i] : 0;
        static Antwort Nein(string s) => new(false, s);
        var an = b.Art is Befehlsart.Abreissen or Befehlsart.Ersetzen or Befehlsart.Raeumen or Befehlsart.Annahme or Befehlsart.Fuellen or Befehlsart.Leeren ? Anlage(Z(0)) : null;
        switch (b.Art)
        {
            case Befehlsart.Bauen:
            {
                if (z.Length != 7 || !Enum.IsDefined((Teilart)z[0])) return Nein("Unbekanntes Bauwerk");
                var teil = new Bauteil(_naechsteAnlage, (Teilart)z[0], b.Text.Length > 0 ? b.Text : ((Teilart)z[0]) + " " + _naechsteAnlage, z[1], z[2], z[3] & 65535, z[4], z[5], z[6]);
                if (Passt(teil, out _) is { } mangel) return Nein(mangel);
                tu = () => { _naechsteAnlage++; Neu(teil).Phase = Anlagenphase.Geplant; _baufolge.Add(teil.Nr); MessungNeu(); return teil.Nr; };
                return new(true, "");
            }
            case Befehlsart.Abreissen:
            {
                if (an == null) return Nein("Das gibt es nicht");
                if (an.Phase is Anlagenphase.WirdGeraeumt or Anlagenphase.WirdAbgerissen) return Nein("Wird schon abgerissen");
                if (an.Phase != Anlagenphase.Steht) return Nein("Wird noch gebaut");
                if (Wegnehmbar(an) is { Length: > 0 } fehlt) return Nein(fehlt);
                tu = () => { Raeume(an, null); return an.Nr; };
                return new(true, "");
            }
            case Befehlsart.Ersetzen:
            {
                if (an is not Lager l || !((Teilart)Z(1) is Teilart.StaplerLager or Teilart.PortalLager)) return Nein("Nur Containerlager lassen sich umrüsten");
                if (l.Phase != Anlagenphase.Steht) return Nein("Wird schon umgebaut");
                if (l.Teil.Art == (Teilart)Z(1)) return Nein("Ist schon so ein Lager");
                var neu = l.Teil with { Art = (Teilart)Z(1) };
                if (Muster.Mangel(neu) is { } mangel) return Nein(mangel);
                // Umriss und Name bleiben, deshalb kann sich dabei nichts überdecken
                if (Wegnehmbar(an) is { Length: > 0 } fehlt) return Nein(fehlt);
                bool andere = Anlagen.Exists(a => a != l && a is Lager { Steht: true, Annahme: true });
                tu = () => { l.DanachAnnehmen = true; Raeume(l, neu); return l.Nr; };
                return new(true, (andere ? "Nimmt nichts an" : "Kein Platz für Container") + Voraussichtlich(RaeumtMinuten(l)));
            }
            case Befehlsart.Raeumen:
            {
                if (an is not (Lager or Halde)) return Nein("Hier lagert nichts");
                if (an.Phase != Anlagenphase.Steht) return Nein("Wird gerade umgebaut");
                bool ja = Z(1) == 1;
                if (ja && Umzugsplatz(an) is { Ja: false } nein) return nein;
                tu = () => { an.Raeumt = ja; ReserviereNeu(); return an.Nr; };
                return new(true, "");
            }
            case Befehlsart.Annahme:
            {
                bool ja = Z(1) == 1;
                if (an is Lager l) tu = () => { l.Annahme = ja; ReserviereNeu(); return l.Nr; };
                else if (an is Halde h) tu = () => { h.Annahme = ja; ReserviereNeu(); return h.Nr; };
                else return Nein("Hier lagert nichts");
                return new(true, "");
            }
            case Befehlsart.Linie:
            {
                int kran = Z(0), ziel = Z(1);
                if (Kran(kran) == null) return Nein("Den Kran gibt es nicht");
                if (ziel != Abfahrt && Anlage(ziel) is not (Lager or Halde)) return Nein("Das Lager gibt es nicht");
                if (!Enum.IsDefined((Stellung)Z(2))) return Nein("Unbekannte Stellung");
                var st = (Stellung)Z(2);
                tu = () =>
                {
                    Linien.RemoveAll(l => l.Kran == kran && l.Ziel == ziel);
                    // Nur Abweichungen vom Normalfall werden gespeichert, immer in derselben Reihenfolge
                    if (st != Stellung.Erlaubt) { Linien.Add(new(kran, ziel, st)); Linien.Sort((x, y) => x.Kran != y.Kran ? x.Kran - y.Kran : x.Ziel - y.Ziel); }
                    MessungNeu();
                    ReserviereNeu();
                    return kran;
                };
                return new(true, "");
            }
            case Befehlsart.Kaufen:
            {
                int art = Z(0), n = Z(1);
                if (art < 0 || art >= Fahrzeugart.Anzahl || Fahrzeugart.Alle[art].Kunde || n < 1) return Nein("Das lässt sich nicht kaufen");
                int frei = FreieHeime(art).Count;
                if (frei < n) return Nein(frei == 0 ? $"Kein freier Stellplatz für {Mehrzahl(art)}" : $"Nur {Zahlwort(frei)} freie Stellplätze");
                tu = () =>
                {
                    int neu = 0;
                    foreach (var p in FreieHeime(art))
                    {
                        if (neu == n) break;
                        if (NeuesFahrzeug(art, p, true) is not { } f) continue;
                        f.Phase = art is Fahrzeugart.Zug or Fahrzeugart.Mulde ? Phase.Frei : Phase.Bereit;
                        neu++;
                    }
                    MessungNeu();
                    return neu;
                };
                return new(true, "");
            }
            case Befehlsart.Verkaufen:
            {
                int art = Z(0), n = Z(1);
                if (n < 1 || Anzahl(art) < n) return Nein("So viele sind es nicht");
                tu = () =>
                {
                    // Wer auf seinem Platz steht, geht zuerst. Die anderen beenden vorher ihren Auftrag.
                    for (int runde = 0; runde < 2; runde++)
                        for (int i = Fahrzeuge.Count - 1; i >= 0 && n > 0; i--)
                        {
                            var f = Fahrzeuge[i];
                            if (f.Art.Nummer != art || f.Verkauft || runde == 0 && (f.Ort != f.Heim || f.Faehrt || f.Phase is not (Phase.Frei or Phase.Bereit))) continue;
                            f.Verkauft = true;
                            n--;
                        }
                    MessungNeu();
                    return art;
                };
                return new(true, "");
            }
            case Befehlsart.SchiffRufen:
            {
                int ware = Z(0), menge = Z(1), wunsch = z.Length > 2 ? z[2] : -1;
                if (ware < 0 || ware >= Inhalt.Waren.Length || menge < 1) return Nein("Unbekannte Ware");
                if (Stueck(ware) && menge > 5000 || menge > 200_000_000) return Nein("So große Schiffe gibt es nicht");
                if (wunsch >= 0 && (Kran(wunsch) is not { } k || k.Greifer == Stueck(ware))) return Nein("Dieser Kran kann das nicht entladen");
                tu = () =>
                {
                    var s = new Schiff { Nr = _naechstesSchiff, Name = "Schiff " + _naechstesSchiff, Ware = ware, Menge = menge, Wunsch = wunsch, Seit = Takt };
                    _naechstesSchiff++;
                    if (Stueck(ware)) for (int i = 0; i < menge; i++) { var c = NeuerContainer(ware); (c.Ort, c.Bei) = (Ort.Schiff, s.Nr); s.Container.Add(c); }
                    else s.Kg = menge;
                    Angekommen[ware] += menge;
                    Schiffe.Add(s);
                    return s.Nr;
                };
                return new(true, "");
            }
            case Befehlsart.LkwRufen:
            {
                int ware = Z(0), n = Z(1);
                if (ware < 0 || ware >= Inhalt.Waren.Length || n is < 1 or > 200) return Nein("Unbekannte Ware");
                if (_einfahrten.Count == 0) return Nein("Es gibt keine Zufahrt");
                tu = () => { for (int i = 0; i < n; i++) Draussen.Add(new Abholung { Ware = ware, Seit = Takt }); return n; };
                return new(true, "");
            }
            case Befehlsart.Fuellen:
            {
                int ware = Z(1), menge = Z(2);
                if (an is not (Lager or Halde) || !an.Steht || ware < 0 || ware >= Inhalt.Waren.Length || menge < 1) return Nein("Hier lagert nichts");
                if (Aufnahme(an, ware) is { Leer: false } g) return Nein(Text(g));
                // Reservierter Platz bleibt frei, sonst stünde ein Schiff plötzlich ohne da
                int frei = FreiIn(an);
                if (frei == 0) return Nein("Voll");
                // Wo kein Reach Stacker hinkommt, holte den Container niemand mehr ab
                if (an is Lager { Portal: false } sl && !sl.Felder.Exists(Brauchbar)) return Nein(Text(new Grund(Grundart.GeraetKommtNicht, an.Nr, Fahrzeugart.Stapler)));
                menge = Math.Min(menge, frei);
                tu = () =>
                {
                    int rein = 0;
                    if (an is Halde h) { h.Kg += menge; h.Ware = ware; rein = menge; }
                    else
                    {
                        var l = (Lager)an;
                        for (int i = 0; rein < menge && i < l.Hoehe * l.Felder.Count * 40; i++)
                        {
                            var p = l.Felder[i % l.Felder.Count];
                            // Wo gerade jemand abladen will, bleibt eine Lücke
                            if (Freie(l, p.Nummer) <= (Besetzt.Hat(p.Nummer) ? 1 : 0) || !l.Portal && !Brauchbar(p)) continue;
                            var c = NeuerContainer(ware);
                            l.Unterwegs++;
                            Lege(c, l, p.Nummer);
                            rein++;
                        }
                    }
                    VomWerkzeug[ware] += rein;
                    ReserviereNeu();
                    return rein;
                };
                return new(true, "");
            }
            case Befehlsart.Leeren:
            {
                if (an is not (Lager or Halde)) return Nein("Hier lagert nichts");
                tu = () =>
                {
                    if (an is Halde h) { int kg = Math.Max(0, h.Kg - h.Zugesagt); h.Kg -= kg; if (h.Ware >= 0) VomWerkzeug[h.Ware] -= kg; HaldeLeer(h); return kg; }
                    int weg = 0;
                    for (int i = Container.Count - 1; i >= 0; i--)
                    {
                        // Was jemand gerade holt, bleibt
                        var c = Container[i];
                        if (c.Lager != an.Nr || c.Ort != Ort.Stapel || c.Vergeben) continue;
                        NimmAusStapel(c);
                        Container.RemoveAt(i);
                        VomWerkzeug[c.Ware]--;
                        weg++;
                    }
                    return weg;
                };
                return new(true, "");
            }
            case Befehlsart.Regler:
            {
                if (Z(0) < 0 || Z(0) >= Werte.Length || Z(1) < 0) return Nein("Den Regler gibt es nicht");
                if (Z(1) == 0 && !DarfNull((Wert)Z(0))) return Nein("Muss größer als 0 sein");
                tu = () => { Werte[Z(0)] = Z(1); Ordne(); MessungNeu(); return Z(0); };
                return new(true, "");
            }
            case Befehlsart.Tageszeit:
                tu = () => { Zeitversatz = (int)(((Z(0) - Takt / 120) % 1440 + 1440) % 1440); return Z(0); };
                return new(true, "");
            default: return Nein("Unbekannter Befehl");
        }
    }

    private static bool DarfNull(Wert w) => w is Wert.AbholungContainerJeStunde or Wert.AbholungTonnenJeStunde or Wert.LkwHoechstens or Wert.AuslegerAbstand or Wert.StaplerUmstapeln or Wert.PortalUmstapeln or Wert.VorrangLkwKunde or Wert.VorrangReichweite
        or Wert.BedarfReserveAb or Wert.BedarfReserveProzent or Wert.WarteanteilMelden or Wert.LeerlaufMelden or Wert.MessenAbSchiff or Wert.AnlegenSekunden or Wert.AblegenSekunden or Wert.BedarfZugJe100Meter or Wert.BedarfPortalJe100Meter or Wert.BedarfMuldeJe100Meter;

    private Container NeuerContainer(int ware)
    {
        var c = new Container { Nr = _naechsterContainer++, Ware = ware, Seit = Takt };
        Container.Add(c);
        return c;
    }

    /// <summary>Darf das weg? Leer heißt ja, sonst steht da, was fehlt.</summary>
    private string Voraussichtlich(long minuten)
    {
        if (minuten < 0) return ", solange niemand etwas abholt";
        if (minuten >= 1440) return $", voraussichtlich {minuten / 60} Stunden lang";
        long um = (Tagesminute + minuten) % 1440;
        return $", voraussichtlich bis {um / 60:00}:{um % 60:00}";
    }

    /// <summary>Wie lange das Räumen und Umrüsten ungefähr dauert, oder -1, wenn niemand abholt.</summary>
    public long RaeumtMinuten(Lager l)
    {
        long heben = Math.Max(1, W(Wert.BedarfStaplerJeStunde) * Math.Max(1, Anzahl(l.Portal ? Fahrzeugart.Portal : Fahrzeugart.Stapler))), umbau = 2 * Vorlauf / 120;
        if (l.Bestand == 0) return umbau;
        long menge = 0;
        if (Umzugsplatz(l).Ja)
        {
            // Umziehen heißt zweimal heben, hier heraus und dort hinein. Was Schiffe bringen, brauchen dieselben Geräte.
            menge = 2L * l.Bestand;
            foreach (var s in Schiffe) if (Stueck(s.Ware)) menge += s.Rest(true);
        }
        else
        {
            // Ohne Platz woanders holen es nur die Kunden ab, und die nehmen aus allen Lagern
            long kunden = W(Wert.AbholungContainerJeStunde) * (long)Krane(false);
            if (kunden <= 0) return -1;
            heben = Math.Min(heben, kunden);
            foreach (var a in Anlagen) if (a is Lager b) menge += b.Bestand;
        }
        return (menge * 60 + heben - 1) / heben + umbau;
    }

    private string Wegnehmbar(Anlage a)
    {
        switch (a)
        {
            case Lager { Bestand: 0, Unterwegs: 0 } or Halde { Kg: 0, Unterwegs: 0 }: return "";
            // Ist die Annahme gestoppt, leert es sich über die Abfahrt und wird danach abgerissen
            case Lager { Annahme: false } or Halde { Annahme: false }: return Abfahrbar(a) ? "" : Umzugsplatz(a).Text;
            case Lager or Halde: return Umzugsplatz(a).Text;
            case Kran k: return k.Schiff != null ? "Erst wenn das Schiff abgelegt hat" : "";
        }
        if (a.Teil.Art == Teilart.Zufahrt)
        {
            int n = 0;
            foreach (var b in Anlagen) if (b.Teil.Art == Teilart.Zufahrt && b.Phase == Anlagenphase.Steht) n++;
            return n < 2 ? "Die einzige Zufahrt muss bleiben" : "";
        }
        if (a.Teil.Art == Teilart.Parkplatz)
        {
            int eigene = 0, frei = 0;
            foreach (var p in FreieHeime(a.Teil.Wert)) if (p.Werk != a.Werk!.Nummer) frei++;
            foreach (var f in Fahrzeuge) foreach (var p in a.Plaetze) if (f.Heim == p.Nummer) eigene++;
            return eigene > frei ? $"Es fehlen Stellplätze für {Zahlwort(eigene - frei)} Fahrzeuge" : "";
        }
        return "";
    }

    private void Raeume(Anlage a, Bauteil? danach)
    {
        a.Danach = danach;
        a.Phase = Anlagenphase.WirdGeraeumt;
        if (a.Teil.Art == Teilart.Parkplatz)
        {
            var frei = FreieHeime(a.Teil.Wert);
            int i = 0;
            foreach (var f in Fahrzeuge)
            {
                bool hier = false;
                foreach (var p in a.Plaetze) hier |= p.Nummer == f.Heim;
                if (hier) (f.Heim, f.StehtSeit) = (frei[i++].Nummer, Takt);
            }
        }
        MessungNeu();
        ReserviereNeu();
    }
}
