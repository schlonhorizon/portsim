using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Portsim.Labor.Bauen;

/// <summary>
/// Die Bauregeln aus docs/BAUEN.md. Jede Regel bekommt den Zustand davor und liefert den Zustand danach oder einen Grund mit Ort.
/// Kein Befehl ändert etwas anderes als das Bauwerk, das er nennt, und bei Straßen das Stück, an das sie anschließt.
/// </summary>
public static partial class Regeln
{
    private sealed class Lauf(Karte karte, Zustand z)
    {
        public Karte Karte { get; } = karte;
        public Zustand Z { get; } = z;
        public string Grund = "", Hinweis = "";
        public P? Ort;
        public int Schuld;
        public List<P> Anschluesse { get; } = new();

        public Zustand? Nein(string grund, P? ort = null, int schuld = 0)
        {
            Grund = grund; Ort = ort; Schuld = schuld;
            return null;
        }
    }

    public static Plan Plane(Karte karte, Zustand z, Befehl b)
    {
        var l = new Lauf(karte, z);
        Zustand? neu = b.Art switch
        {
            BefehlArt.StrasseBauen => StrasseBauen(l, (Strassentyp)b.Wert, new Bogen(b.Punkt(0), b.Punkt(1), b.Punkt(2), b.Zahlen[6] != 0)),
            BefehlArt.StrasseTyp => StrasseTyp(l, b.Wert, (Strassentyp)b.Zahlen[0]),
            BefehlArt.KaiBauen => KaiBauen(l, new Kai(z.NaechsteId, z.FreieNummer(z.Kais.Values, k => k.Nummer), Punkte(b), b.Wert != 0), z),
            BefehlArt.TerminalBauen => TerminalBauen(l, new Terminal(z.NaechsteId, z.FreieNummer(z.Terminals.Values, t => t.Nummer), Punkte(b)), z),
            BefehlArt.RechteckBauen => RechteckBauen(l, RechteckAus(z.NaechsteId, (Rechteckart)b.Wert, z.FreieNummer(z.Rechtecke.Values.Where(r => r.Art == (Rechteckart)b.Wert), r => r.Nummer), b), z),
            BefehlArt.KranSetzen => KranSetzen(l, new Kran(z.NaechsteId, (Kranart)b.Wert, z.FreieNummer(z.Krane.Values.Where(k => k.Art == (Kranart)b.Wert), k => k.Nummer), b.Zahlen[0], b.Zahlen[1], b.Zahlen[2]), z),
            BefehlArt.Abreissen => Abreissen(l, b.Wert),
            BefehlArt.Verschieben => Verschieben(l, b.Wert, b.Punkt(0)),
            BefehlArt.KnotenVerschieben => KnotenVerschieben(l, b.Wert, b.Punkt(0)),
            BefehlArt.StueckBiegen => StueckBiegen(l, b.Wert, b.Punkt(0)),
            BefehlArt.RechteckLegen => z.Rechtecke.TryGetValue(b.Wert, out var r) ? RechteckBauen(l, Gelegt(r, RechteckAus(r.Id, r.Art, r.Nummer, b)), z.Ohne(r.Id)) : l.Nein("Dieses Bauwerk gibt es nicht mehr."),
            BefehlArt.KranVersetzen => z.Krane.TryGetValue(b.Wert, out var k) ? KranSetzen(l, k with { Kai = b.Zahlen[0], Abschnitt = b.Zahlen[1], Stelle = b.Zahlen[2] }, z.Ohne(k.Id)) : l.Nein("Diesen Kran gibt es nicht mehr."),
            BefehlArt.StreifenBauen => StellflaecheBauen(l, new Stellflaeche(z.NaechsteId, Stellart.Streifen, (Parkzweck)b.Wert, z.FreieNummer(z.Stellflaechen.Values.Where(f => f.Art == Stellart.Streifen), f => f.Nummer),
                [b.Punkt(0), b.Punkt(1), b.Punkt(2)], b.Zahlen[7], b.Zahlen[6] != 0), z),
            BefehlArt.AbstellflaecheBauen => StellflaecheBauen(l, new Stellflaeche(z.NaechsteId, Stellart.Flaeche, (Parkzweck)b.Wert, z.FreieNummer(z.Stellflaechen.Values.Where(f => f.Art == Stellart.Flaeche), f => f.Nummer),
                Punkte(b), 0, false), z),
            BefehlArt.ZweckSetzen => ZweckSetzen(l, b.Wert, (Parkzweck)b.Zahlen[0]),
            BefehlArt.EinfahrtSetzen => EinfahrtSetzen(l, b.Wert, new Einfahrt(b.Zahlen[0], b.Zahlen[1])),
            BefehlArt.EinfahrtEntfernen => EinfahrtEntfernen(l, b.Wert, new Einfahrt(b.Zahlen[0], b.Zahlen[1])),
            _ => l.Nein("Diesen Befehl gibt es nicht."),
        };
        return neu == null ? new Plan(b, z, l.Grund, l.Ort, l.Schuld) : new Plan(b, z, neu) { Hinweis = l.Hinweis, Anschluesse = l.Anschluesse };
    }

    private static ImmutableArray<P> Punkte(Befehl b)
    {
        if (b.Zahlen.Length % 2 != 0) throw new ArgumentException("Punkte brauchen x und y");
        var punkte = ImmutableArray.CreateBuilder<P>();
        for (int i = 0; i < b.Zahlen.Length / 2; i++) punkte.Add(b.Punkt(i));
        return punkte.ToImmutable();
    }

    private static Rechteck RechteckAus(int id, Rechteckart art, int nummer, Befehl b)
    {
        P richtung = b.Punkt(1);
        return new Rechteck(id, art, nummer, b.Punkt(0), richtung == default ? new P(Rechteck.Eins, 0) : richtung.Auf(Rechteck.Eins), b.Zahlen[4], b.Zahlen[5])
        {
            Zweck = art == Rechteckart.Parkplatz && b.Zahlen.Length > 6 ? (Parkzweck)b.Zahlen[6] : Parkzweck.Zugmaschinen,
        };
    }

    /// <summary>Ein Rechteck, das neu gelegt wird, behält seinen Zweck und die Einfahrten, die an den neuen Rand noch passen.</summary>
    private static Rechteck Gelegt(Rechteck alt, Rechteck neu)
    {
        if (alt.Art != Rechteckart.Parkplatz) return neu;
        neu = neu with { Zweck = alt.Zweck };
        return neu with { Einfahrten = [.. alt.Einfahrten.Where(e => EinfahrtPasst(neu, e))] };
    }

    private static bool EinfahrtPasst(Rechteck r, Einfahrt e)
    {
        int halb = Inhalt.Platz(r.Zweck).Tor / 2 + 1_000;
        return e.Seite is >= 0 and <= 3 && e.Stelle >= halb && e.Stelle <= r.Seitenlaenge(e.Seite) - halb;
    }

    // ------------------------------------------------------------------ Gemeinsame Prüfungen

    /// <summary>Steht eines dieser Bauwerke in einem anderen? Straßen untereinander prüft <see cref="Ueberlagert"/>.</summary>
    private static bool Koerperfrei(Lauf l, Zustand z, IReadOnlyList<int> ids)
    {
        foreach (int id in ids)
        {
            var w = z.Finde(id);
            if (w == null) continue;
            var a = Inhalt.Koerper(z, w);
            if (a.Count == 0) continue;
            var ra = Rahmen.Leer;
            foreach (var teil in a) ra = ra.Mit(Rahmen.Um(teil));
            foreach (var o in z.Alle())
            {
                if (o.Id == id || o is Knoten or Kai or Terminal || (w is Stueck && o is Stueck) || (ids.Contains(o.Id) && o.Id < id)) continue;
                if (o is Stueck so && !Rahmen.Um(Inhalt.Linie(so, z)).Weiter(so.Halbe).Trifft(ra)) continue;
                if (o is Rechteck ro && !Rahmen.Um(ro.Ecken).Trifft(ra)) continue;
                if (o is Stellflaeche fo && !Inhalt.Teile(fo).Rahmen.Trifft(ra)) continue;
                var bTeile = Inhalt.Koerper(z, o);
                if (Zahl.Ueberlappung(a, bTeile, out P mitte) <= 250_000) continue;
                l.Nein(w is Stueck && o is Rechteck { Art: Rechteckart.Containerlager } ? $"Die Straße führt hier durch {Artikel(z, o.Id, true)}. Zieh sie gerade und der Länge nach ganz durch eine Gasse, oder führ sie daran vorbei."
                    : w is Stueck ? $"Die Straße führt hier durch {Artikel(z, o.Id, true)}. Führ sie daran vorbei oder reiß erst ab, was im Weg ist." : $"Hier steht schon {Artikel(z, o.Id)}. Bau daneben oder reiß erst ab, was im Weg ist.", mitte, o.Id);
                return false;
            }
        }
        return true;
    }

    /// <summary>„das Containerlager 2“, „eine Straße“: so, wie es in einem Satz steht.</summary>
    private static string Artikel(Zustand z, int id, bool wen = false) => z.Finde(id) switch
    {
        Stueck => "eine Straße",
        Rechteck { Art: Rechteckart.Halde } r => $"die Halde {r.Nummer}",
        Rechteck { Art: Rechteckart.Parkplatz } r => $"{(wen ? "den" : "der")} Parkplatz {r.Nummer}",
        Rechteck r => $"das Containerlager {r.Nummer}",
        Stellflaeche { Art: Stellart.Streifen } f => $"{(wen ? "den" : "der")} Parkstreifen {f.Nummer}",
        Stellflaeche f => $"die Abstellfläche {f.Nummer}",
        Kran k => $"{(wen ? "den" : "der")} {Kran.Name(k.Art)} {k.Nummer}",
        _ => z.Name(id),
    };

    /// <summary>Trägt der Boden dieses Bauwerk? selbst heißt: Es wird gerade gebaut. Sonst hat sich der Boden unter ihm geändert.</summary>
    private static bool Standfest(Lauf l, Zustand z, IWerk w, bool selbst)
    {
        var boden = z.Boden(l.Karte);
        switch (w)
        {
            case Stueck s:
                foreach (P p in Proben(Inhalt.Linie(s, z)))
                {
                    if (boden.Hoehe(p) >= Mass.Trocken) continue;
                    l.Nein(selbst ? "Hier ist Wasser. Eine Straße braucht festen Boden: erst Kaimauer oder Terminalfläche bauen." : "Dann läge diese Straße im Wasser. Reiß sie zuerst ab oder verleg sie.", p, s.Id);
                    return false;
                }
                return true;
            case Rechteck r:
                int nu = Math.Max(2, r.Laenge / 8_000 + 1), nv = Math.Max(2, r.Tiefe / 8_000 + 1);
                for (int i = 0; i <= nu; i++)
                    for (int j = 0; j <= nv; j++)
                    {
                        P p = r.Ort((int)((long)r.Laenge * i / nu), (int)((long)r.Tiefe * j / nv));
                        if (boden.Eben(p)) continue;
                        l.Nein(selbst ? "Der Boden ist hier nicht eben. Am Ufer erst eine Kaimauer oder Terminalfläche bauen." : $"Dann stünde {Artikel(z, r.Id)} nicht mehr auf ebenem Boden. Reiß {(r.Art == Rechteckart.Containerlager ? "es" : r.Art == Rechteckart.Halde ? "sie" : "ihn")} zuerst ab oder verschieb {(r.Art == Rechteckart.Containerlager ? "es" : r.Art == Rechteckart.Halde ? "sie" : "ihn")}.", p, r.Id);
                        return false;
                    }
                return true;
            case Stellflaeche f:
                foreach (var teil in Inhalt.Teile(f).Teile)
                    foreach (P p in teil.Append(new P((int)teil.Average(x => (long)x.X), (int)teil.Average(x => (long)x.Y))))
                    {
                        if (boden.Hoehe(p) >= Mass.Trocken) continue;
                        l.Nein(selbst ? "Hier ist Wasser. Stellplätze brauchen festen Boden: erst Kaimauer oder Terminalfläche bauen." : $"Dann läge {Artikel(z, f.Id)} im Wasser. Reiß {(f.Art == Stellart.Streifen ? "ihn" : "sie")} zuerst ab.", p, f.Id);
                        return false;
                    }
                return true;
            case Kran k:
                if (!z.Kais.TryGetValue(k.Kai, out var kai) || k.Abschnitt < 0 || k.Abschnitt >= kai.Punkte.Length - 1) { l.Nein("Hier ist keine Kaimauer. Ein Kran steht an der Kante einer Kaimauer.", null, k.Id); return false; }
                foreach (P p in Inhalt.Kranflaeche(Inhalt.Abschnitte(kai)[k.Abschnitt], k.Stelle))
                {
                    if (boden.Eben(p)) continue;
                    l.Nein(selbst ? "Der Boden hinter der Kante ist hier nicht eben. Setz den Kran weiter weg vom Ende der Mauer." : $"Dann stünde {Artikel(z, k.Id)} nicht mehr auf ebenem Boden. Reiß ihn zuerst ab oder versetz ihn.", p, k.Id);
                    return false;
                }
                return true;
        }
        return true;
    }

    /// <summary>Nach einer Änderung am Boden: Steht alles in diesem Bereich noch?</summary>
    private static bool AllesStandfest(Lauf l, Zustand z, Rahmen bereich)
    {
        foreach (var w in z.Alle())
        {
            bool betroffen = w switch
            {
                Stueck s => Rahmen.Um(Inhalt.Linie(s, z)).Trifft(bereich),
                Rechteck r => Rahmen.Um(r.Ecken).Trifft(bereich),
                Stellflaeche f => Inhalt.Teile(f).Rahmen.Trifft(bereich),
                Kran => true,
                _ => false,
            };
            if (betroffen && !Standfest(l, z, w, false)) return false;
        }
        return true;
    }

    private static bool AufDerKarte(Lauf l, IEnumerable<P> punkte)
    {
        foreach (P p in punkte)
            if (!l.Karte.Innen(p)) { l.Nein("Hier endet die Karte. Setz den Punkt weiter innen.", p); return false; }
        return true;
    }

    // ------------------------------------------------------------------ Kaimauer

    /// <param name="z">Der Zustand ohne diese Mauer.</param>
    private static Zustand? KaiBauen(Lauf l, Kai kai, Zustand z)
    {
        var p = kai.Punkte;
        if (p.Length < 2) return l.Nein("Eine Kaimauer braucht mindestens zwei Punkte. Setz einen weiteren.");
        if (p.Length > 20) return l.Nein("Eine Kaimauer hat höchstens 20 Punkte. Bau die nächste direkt daran an.", p[^1]);
        if (!AufDerKarte(l, p)) return null;
        long gesamt = 0;
        for (int i = 0; i + 1 < p.Length; i++)
        {
            int lang = p[i].Bis(p[i + 1]);
            gesamt += lang;
            if (lang < 5_000) return l.Nein("Zwischen zwei Ecken braucht die Mauer mindestens 5 m. Setz die Ecke weiter weg.", p[i + 1]);
            if (i > 0 && (p[i] - p[i - 1]).Mal(p[i + 1] - p[i]) < 0) return l.Nein("Diese Ecke ist spitzer als 90°. Eine Kaimauer knickt höchstens rechtwinklig ab: Setz den Punkt flacher.", p[i]);
        }
        if (gesamt > 2_000_000) return l.Nein("Eine Kaimauer ist höchstens 2.000 m lang. Schließ sie ab und bau die nächste daran an.", p[^1]);
        for (int i = 0; i + 1 < p.Length; i++)
            for (int j = i + 2; j + 1 < p.Length; j++)
                if (Zahl.Schnitt(p[i], p[i + 1], p[j], p[j + 1], out P ort, out _, out _)) return l.Nein("Die Mauer kreuzt sich hier selbst. Führ sie so, dass sie sich nicht schneidet.", ort);

        var (fuellung, becken) = Boden.Kaiflaechen(kai);
        foreach (var f in fuellung)
            foreach (var b in becken)
                if (f.Rahmen.Trifft(b.Rahmen) && Zahl.Ueberlappung(f.Teile, b.Teile, out P ort) > 2_000_000)
                    return l.Nein($"Die Mauer kommt sich hier selbst zu nah. Zwischen zwei Abschnitten braucht es {Mass.Becken / 1000} m für das Becken und {Mass.Hinterfuellung / 1000} m für den Boden dahinter.", ort);
        var boden = z.Boden(l.Karte);
        foreach (var b in becken)
            foreach (var f in boden.Fuellungen)
                if (f.Rahmen.Trifft(b.Rahmen) && Zahl.Ueberlappung(f.Teile, b.Teile, out P ort) > 2_000_000)
                    return l.Nein(z.Finde(f.Werk) is Terminal ? $"Das Hafenbecken vor dieser Mauer läge auf {z.Name(f.Werk)}. Zieh die Mauer an dessen Rand entlang." : $"Das Hafenbecken vor dieser Mauer läge im Boden hinter {z.Name(f.Werk)}. Halte {Mass.Becken / 1000} m Abstand oder dreh die Landseite um.", ort, f.Werk);
        foreach (var f in fuellung)
            foreach (var b in boden.Becken)
                if (f.Rahmen.Trifft(b.Rahmen) && Zahl.Ueberlappung(f.Teile, b.Teile, out P ort) > 2_000_000)
                    return l.Nein($"Der Boden hinter dieser Mauer läge im Hafenbecken von {z.Name(b.Werk)}. Halte {Mass.Hinterfuellung / 1000} m Abstand oder dreh die Landseite um.", ort, b.Werk);

        var z2 = z.Mit(kai);
        var bereich = z2.Boden(l.Karte).Einfluss(kai.Id);
        if (l.Z.Kais.ContainsKey(kai.Id)) bereich = bereich.Mit(l.Z.Boden(l.Karte).Einfluss(kai.Id));
        if (!AllesStandfest(l, z2, bereich)) return null;
        var krane = z2.Krane.Values.Where(k => k.Kai == kai.Id).Select(k => k.Id).ToList();
        if (krane.Count > 0 && !Koerperfrei(l, z2, krane)) return null;
        l.Hinweis = string.Join(" · ", Inhalt.Abschnitte(kai).Select(a => $"{a.Name}: {Inhalt.Meter(a.Laenge)} m" + (a.Schiff ? "" : $", für ein Schiff fehlen {Inhalt.Meter(Mass.Schiffskante - a.Laenge)} m")));
        return z2;
    }

    // ------------------------------------------------------------------ Terminal

    private static Zustand? TerminalBauen(Lauf l, Terminal t, Zustand z)
    {
        if (t.Punkte.Length < 3) return l.Nein("Eine Fläche braucht mindestens drei Ecken. Setz eine weitere.");
        if (t.Punkte.Length > 40) return l.Nein("Eine Fläche hat höchstens 40 Ecken. Bau die nächste direkt daran an.", t.Punkte[^1]);
        if (!AufDerKarte(l, t.Punkte)) return null;
        for (int i = 0; i < t.Punkte.Length; i++)
            if (t.Punkte[i].Bis(t.Punkte[(i + 1) % t.Punkte.Length]) < 1_000) return l.Nein("Zwei Ecken liegen fast aufeinander. Setz die Ecke weiter weg.", t.Punkte[i]);
        if (!Zahl.Einfach(t.Punkte)) return l.Nein("Die Fläche überschneidet sich selbst. Setz die Ecken der Reihe nach um die Fläche herum.", t.Punkte[^1]);
        t = t with { Punkte = [.. Zahl.GegenUhr(t.Punkte)] };
        long flaeche = Zahl.Flaeche2(t.Punkte) / 2;
        if (flaeche < 100_000_000) return l.Nein("Die Fläche ist kleiner als 100 m². Zieh sie größer.", t.Punkte[0]);
        var neu = new Flaeche(t.Id, true, t.Punkte);
        foreach (var o in z.Terminals.Values)
        {
            var alt = new Flaeche(o.Id, true, o.Punkte);
            if (alt.Rahmen.Trifft(neu.Rahmen) && Zahl.Ueberlappung(neu.Teile, alt.Teile, out P ort) > 1_000_000)
                return l.Nein($"Hier liegt schon {z.Name(o.Id)}. Lass die neue Fläche an dessen Rand enden.", ort, o.Id);
        }
        foreach (var b in z.Boden(l.Karte).Becken)
            if (b.Rahmen.Trifft(neu.Rahmen) && Zahl.Ueberlappung(neu.Teile, b.Teile, out P ort) > 2_000_000)
                return l.Nein($"Die Fläche läge im Hafenbecken von {z.Name(b.Werk)}. Lass sie an der Kaimauer enden.", ort, b.Werk);
        var z2 = z.Mit(t);
        if (l.Z.Terminals.ContainsKey(t.Id) && !AllesStandfest(l, z2, l.Z.Boden(l.Karte).Einfluss(t.Id))) return null;
        l.Hinweis = Flaechentext(flaeche);
        return z2;
    }

    public static string Flaechentext(long mm2)
    {
        long m2 = mm2 / 1_000_000;
        return m2 >= 10_000 ? $"{Inhalt.Meter(m2 / 10)} ha" : $"{m2} m²";
    }

    // ------------------------------------------------------------------ Lager, Halde, Parkplatz

    private static Zustand? RechteckBauen(Lauf l, Rechteck r, Zustand z)
    {
        if (!Enum.IsDefined(r.Art)) return l.Nein("Dieses Bauwerk gibt es nicht.");
        if (r.Laenge < 4_000 || r.Tiefe < 4_000) return l.Nein("Das ist kleiner als 4 × 4 m. Zieh die Fläche weiter auf.", r.Mitte);
        if (r.Laenge > 600_000 || r.Tiefe > 600_000) return l.Nein("Eine Fläche ist höchstens 600 m lang und tief. Bau zwei nebeneinander.", r.Mitte);
        if (!AufDerKarte(l, r.Ecken)) return null;
        // Unter der Mindestgröße entsteht nichts, und die Meldung nennt das fehlende Maß (R21, Abschnitt 4)
        var teile = Inhalt.Teile(r);
        if (teile.Mangel.Length > 0) return l.Nein(teile.Mangel + " Zieh die Fläche weiter auf.", r.Mitte);
        if (r.Art == Rechteckart.Parkplatz && !Enum.IsDefined(r.Zweck)) return l.Nein("Diesen Zweck gibt es nicht.");
        var z2 = z.Mit(r);
        if (!Standfest(l, z2, r, true) || !Koerperfrei(l, z2, [r.Id])) return null;
        l.Hinweis = $"{Inhalt.Meter(r.Laenge)} × {Inhalt.Meter(r.Tiefe)} m · {teile.Kurz}";
        var fehlt = Maengel(l.Karte, z2, r.Id);
        if (fehlt.Count > 0) l.Hinweis += "\nWird gebaut, aber: " + string.Join(" ", fehlt);
        return z2;
    }

    // ------------------------------------------------------------------ Parkstreifen, Abstellflächen, Zweck und Einfahrten

    /// <param name="z">Der Zustand ohne diese Fläche.</param>
    private static Zustand? StellflaecheBauen(Lauf l, Stellflaeche f, Zustand z)
    {
        if (!Enum.IsDefined(f.Zweck)) return l.Nein("Diesen Zweck gibt es nicht.");
        if (f.Art == Stellart.Streifen)
        {
            var linie = f.Linie;
            if (linie.Gerade) f = f with { Punkte = [linie.Von, Bogen.Strecke(linie.Von, linie.Nach).Mitte, linie.Nach] };
            if (linie.Von.Bis(linie.Nach) < 2_000) return l.Nein("Der Parkstreifen ist kürzer als 2 m. Zieh ihn weiter an der Straße entlang.", linie.Nach);
            if (linie.Laenge > 600_000) return l.Nein("Ein Parkstreifen ist höchstens 600 m lang. Bau zwei hintereinander.", linie.Nach);
            if (Math.Abs(f.Abstand) > 30_000) return l.Nein("Der Parkstreifen liegt zu weit von seiner Linie. Zieh ihn direkt an der Straße entlang.", linie.Von);
            // In einer engen Kurve liefen die Plätze innen ineinander, und ein langer Platz stünde mit der Mitte neben dem Streifen:
            // Er darf sich auf seiner Länge höchstens einen halben Meter von der Kurve entfernen
            var (tiefe, entlang) = Inhalt.Streifenmass(f.Zweck);
            int noetig = Math.Max(Math.Max(15_000, Math.Abs(f.Abstand) + tiefe + 2_000), (int)((long)entlang * entlang / 4_000));
            if (!linie.Gerade && Engstelle(Abtasten(linie, 1_000, 3000), noetig) is { } eng)
                return l.Nein($"Die Kurve ist für Stellplätze zu eng, sie braucht {Inhalt.Meter(noetig)} m Halbmesser. Leg den Streifen an ein geraderes Stück.", eng);
        }
        else
        {
            var p = f.Punkte;
            if (p.Length < 3) return l.Nein("Eine Abstellfläche braucht mindestens drei Ecken. Setz eine weitere.");
            if (p.Length > 20) return l.Nein("Eine Abstellfläche hat höchstens 20 Ecken. Bau die nächste direkt daneben.", p[^1]);
            for (int i = 0; i < p.Length; i++)
                if (p[i].Bis(p[(i + 1) % p.Length]) < 1_000) return l.Nein("Zwei Ecken liegen fast aufeinander. Setz die Ecke weiter weg.", p[i]);
            if (!Zahl.Einfach(p)) return l.Nein("Die Fläche überschneidet sich selbst. Setz die Ecken der Reihe nach um die Fläche herum.", p[^1]);
            var rahmen = Rahmen.Um(p);
            if (rahmen.X1 - rahmen.X0 > 400_000 || rahmen.Y1 - rahmen.Y0 > 400_000) return l.Nein("Eine Abstellfläche ist höchstens 400 m groß. Bau zwei nebeneinander.", p[^1]);
        }
        var bild = Inhalt.Teile(f);
        if (bild.Mangel.Length > 0) return l.Nein(bild.Mangel + (f.Art == Stellart.Streifen ? " Zieh den Streifen weiter." : " Zieh die Fläche größer."), f.Punkte[^1]);
        if (!AufDerKarte(l, bild.Umriss)) return null;
        if (f.Art == Stellart.Streifen && !Zahl.Einfach(bild.Umriss)) return l.Nein("Die Kurve ist für Stellplätze an dieser Seite zu eng. Leg den Streifen an die Außenseite oder an ein geraderes Stück.", f.Punkte[1]);
        var z2 = z.Mit(f);
        if (!Standfest(l, z2, f, true) || !Koerperfrei(l, z2, [f.Id])) return null;
        l.Hinweis = bild.Kurz;
        var fehlt = Maengel(l.Karte, z2, f.Id);
        if (fehlt.Count > 0) l.Hinweis += "\nWird gebaut, aber: " + string.Join(" ", fehlt);
        return z2;
    }

    private static Zustand? ZweckSetzen(Lauf l, int id, Parkzweck zweck)
    {
        var z = l.Z;
        if (!Enum.IsDefined(zweck)) return l.Nein("Diesen Zweck gibt es nicht.");
        switch (z.Finde(id))
        {
            case Rechteck { Art: Rechteckart.Parkplatz } r:
                if (r.Zweck == zweck) return l.Nein($"Hier stehen schon {Stellflaeche.Name(zweck)}.", r.Mitte);
                // Die Einfahrten sind je Zweck verschieden breit. Was nicht mehr an den Rand passt, fällt weg
                var neu = r with { Zweck = zweck };
                neu = neu with { Einfahrten = [.. neu.Einfahrten.Where(e => EinfahrtPasst(neu, e))] };
                return RechteckBauen(l, neu, z.Ohne(id));
            case Stellflaeche f:
                if (f.Zweck == zweck) return l.Nein($"Hier stehen schon {Stellflaeche.Name(zweck)}.", f.Punkte[0]);
                return StellflaecheBauen(l, f with { Zweck = zweck }, z.Ohne(id));
            default:
                return l.Nein("Einen Zweck haben nur Parkplätze, Parkstreifen und Abstellflächen.");
        }
    }

    private static Zustand? EinfahrtSetzen(Lauf l, int id, Einfahrt e)
    {
        var z = l.Z;
        if (!z.Rechtecke.TryGetValue(id, out var r) || r.Art != Rechteckart.Parkplatz) return l.Nein("Einfahrten setzt man an den Rand eines großen Parkplatzes.", (z.Finde(id) as Rechteck)?.Mitte);
        if (e.Seite is < 0 or > 3) return l.Nein("Diese Seite gibt es nicht.", r.Mitte);
        int breit = Inhalt.Platz(r.Zweck).Tor, lang = r.Seitenlaenge(e.Seite);
        if (lang < breit + 2_000) return l.Nein($"Diese Seite ist zu kurz für eine Einfahrt: Sie braucht {Inhalt.Meter(breit + 2_000)} m.", r.Mitte);
        P ort = Inhalt.Tor(r, e with { Stelle = Math.Clamp(e.Stelle, 0, lang) }, breit).Ort;
        if (!EinfahrtPasst(r, e)) return l.Nein($"Die Einfahrt läge über der Ecke. Rück sie {Inhalt.Meter(breit / 2 + 1_000)} m von der Ecke weg.", ort);
        if (r.Einfahrten.Length >= 8) return l.Nein("Ein Parkplatz hat höchstens 8 Einfahrten. Nimm zuerst eine weg.", ort);
        foreach (var o in r.Einfahrten)
            if (o.Seite == e.Seite && Math.Abs(o.Stelle - e.Stelle) < breit + 2_000) return l.Nein("Hier ist schon eine Einfahrt. Setz die neue ein Stück daneben.", Inhalt.Tor(r, o, breit).Ort, id);
        var neu = r with { Einfahrten = [.. r.Einfahrten.Append(e).OrderBy(x => x.Seite).ThenBy(x => x.Stelle)] };
        var z2 = z.Mit(neu);
        l.Anschluesse.Add(ort);
        l.Hinweis = neu.Einfahrten.Length == 1 ? "1 Einfahrt" : $"{neu.Einfahrten.Length} Einfahrten";
        return z2;
    }

    private static Zustand? EinfahrtEntfernen(Lauf l, int id, Einfahrt e)
    {
        var z = l.Z;
        if (!z.Rechtecke.TryGetValue(id, out var r) || r.Art != Rechteckart.Parkplatz) return l.Nein("Diesen Parkplatz gibt es nicht mehr.");
        if (!r.Einfahrten.Contains(e)) return l.Nein("Hier ist keine Einfahrt.", r.Mitte);
        // Solange eine Straße an der Einfahrt endet, bleibt sie: Die Straße reicht bis in den Rand des Parkplatzes, ohne Einfahrt stünden beide ineinander.
        // Versucht und verworfen: Mit Erlaubnis meldet die Prüfung „Straße und Parkplatz stehen ineinander“
        P ort = Inhalt.Tor(r, e, Inhalt.Platz(r.Zweck).Tor).Ort;
        foreach (var k in z.Knoten.Values)
            if (k.Ort.Bis(ort) <= Inhalt.Torfang) return l.Nein("An dieser Einfahrt endet eine Straße, ohne Einfahrt stünde sie im Rand des Parkplatzes. Reiß zuerst die Straße ab.", ort, z.AnKnoten(k.Id)[0].Id);
        var neu = r with { Einfahrten = r.Einfahrten.Remove(e) };
        l.Hinweis = neu.Einfahrten.Length == 0 ? "keine Einfahrt mehr" : neu.Einfahrten.Length == 1 ? "noch 1 Einfahrt" : $"noch {neu.Einfahrten.Length} Einfahrten";
        return z.Mit(neu);
    }

    // ------------------------------------------------------------------ Krane

    private static Zustand? KranSetzen(Lauf l, Kran k, Zustand z)
    {
        if (!Enum.IsDefined(k.Art)) return l.Nein("Diesen Kran gibt es nicht.");
        if (!z.Kais.TryGetValue(k.Kai, out var kai)) return l.Nein("Ein Kran steht an einer Kaimauer. Hier ist keine: Bau erst eine Kaimauer.");
        if (k.Abschnitt < 0 || k.Abschnitt >= kai.Punkte.Length - 1) return l.Nein("Diesen Abschnitt gibt es nicht.");
        var a = Inhalt.Abschnitte(kai)[k.Abschnitt];
        if (a.Laenge < Kran.Breite) return l.Nein($"Abschnitt {a.Name} ist nur {Inhalt.Meter(a.Laenge)} m lang. Ein Kran braucht {Kran.Breite / 1000} m gerade Kante. Setz ihn an einen längeren Abschnitt.", a.Bei(a.Laenge / 2));
        if (k.Stelle < Kran.Breite / 2 || k.Stelle > a.Laenge - Kran.Breite / 2) return l.Nein($"Der Kran stünde über das Ende von Abschnitt {a.Name} hinaus. Rück ihn {Kran.Breite / 2000} m vom Ende weg.", a.Bei(Math.Clamp(k.Stelle, 0, a.Laenge)));
        var z2 = z.Mit(k);
        if (!Standfest(l, z2, k, true) || !Koerperfrei(l, z2, [k.Id])) return null;
        l.Hinweis = $"Abschnitt {a.Name}, {Inhalt.Meter(a.Laenge)} m gerade Kante";
        var fehlt = Maengel(l.Karte, z2, k.Id);
        if (fehlt.Count > 0) l.Hinweis += "\nWird gebaut, aber: " + string.Join(" ", fehlt);
        return z2;
    }

    // ------------------------------------------------------------------ Abreißen und Verschieben

    private static Zustand? Abreissen(Lauf l, int id)
    {
        var z = l.Z;
        switch (z.Finde(id))
        {
            case Stueck s:
                return OhneStueck(z, s);
            case Kai kai:
            {
                // Krane stehen auf der Mauer und gehen mit ihr
                var z2 = z.Ohne(id);
                foreach (var k in z.Krane.Values.Where(k => k.Kai == id)) z2 = z2.Ohne(k.Id);
                if (!AllesStandfest(l, z2, z.Boden(l.Karte).Einfluss(id))) return null;
                int krane = z.Krane.Values.Count(k => k.Kai == id);
                l.Hinweis = krane == 0 ? "" : krane == 1 ? "mit 1 Kran" : $"mit {krane} Kranen";
                return z2;
            }
            case Terminal:
            {
                var z2 = z.Ohne(id);
                return AllesStandfest(l, z2, z.Boden(l.Karte).Einfluss(id)) ? z2 : null;
            }
            case Rechteck or Kran or Stellflaeche:
                return z.Ohne(id);
            case Knoten k:
            {
                // Eine Kreuzung geht mit allen Stücken, die an ihr enden. Was an deren anderem Ende liegt, bleibt
                var an = z.AnKnoten(k.Id);
                if (an.Count < 3) return l.Nein("Hier ist keine Kreuzung. Klick die Straße an und reiß sie ab.", k.Ort);
                var z2 = z;
                foreach (var s in an) z2 = z2.Ohne(s.Id);
                z2 = Aufraeumen(z2, k.Id);
                foreach (var s in an)
                {
                    if (s.Von != k.Id) z2 = Aufraeumen(z2, s.Von);
                    if (s.Nach != k.Id) z2 = Aufraeumen(z2, s.Nach);
                }
                l.Hinweis = $"mit {an.Count} Straßenstücken";
                return z2;
            }
            default:
                return l.Nein("Das gibt es nicht mehr.");
        }
    }

    private static Zustand? Verschieben(Lauf l, int id, P um)
    {
        var z = l.Z;
        if (um == default) return l.Nein("Das steht schon dort.");
        switch (z.Finde(id))
        {
            case Kai kai:
                return KaiBauen(l, kai with { Punkte = [.. kai.Punkte.Select(p => p + um)] }, z.Ohne(id));
            case Terminal t:
                return TerminalBauen(l, t with { Punkte = [.. t.Punkte.Select(p => p + um)] }, z.Ohne(id));
            case Rechteck r:
                return RechteckBauen(l, r with { Mitte = r.Mitte + um }, z.Ohne(id));
            case Stellflaeche f:
                return StellflaecheBauen(l, f with { Punkte = [.. f.Punkte.Select(p => p + um)] }, z.Ohne(id));
            case Knoten k:
                return KnotenVerschieben(l, id, k.Ort + um);
            case Kran:
                return l.Nein("Ein Kran wird an der Kaimauer versetzt.");
            case Stueck:
                return l.Nein("Eine Straße verschiebt man an ihren Knoten.");
            default:
                return l.Nein("Das gibt es nicht mehr.");
        }
    }

    // ------------------------------------------------------------------ Auskunft

    /// <summary>Was diesem Bauwerk für den Betrieb fehlt. Es steht trotzdem, das hier ist nur der Hinweis daran.</summary>
    public static List<string> Maengel(Karte karte, Zustand z, int id)
    {
        var liste = new List<string>();
        switch (z.Finde(id))
        {
            case Rechteck r:
                var teile = Inhalt.Teile(r);
                if (teile.Mangel.Length > 0) liste.Add(teile.Mangel);
                if (r.Art == Rechteckart.Parkplatz && r.Einfahrten.Length == 0) liste.Add("Keine Einfahrt. Wähl unter Parken die Art „Einfahrt“ und klick auf den Rand.");
                // Eine Einfahrt, die weder auf eine Terminalfläche noch auf eine Straße führt, erreicht niemand
                else if (r.Art == Rechteckart.Parkplatz && !Inhalt.Tore(r).Any(tor => z.Terminals.Values.Any(t => Zahl.Enthaelt(t.Punkte, tor.Ort)) || z.Knoten.Values.Any(k => k.Ort.Bis(tor.Ort) <= Inhalt.Torfang)))
                    liste.Add("An keiner Einfahrt endet eine Straße. Zieh eine Straße bis an eine Einfahrt.");
                if (r.Art != Rechteckart.Parkplatz)
                {
                    P[] proben = [r.Mitte, r.Ort(r.Laenge / 10, r.Tiefe / 10), r.Ort(r.Laenge * 9 / 10, r.Tiefe / 10), r.Ort(r.Laenge * 9 / 10, r.Tiefe * 9 / 10), r.Ort(r.Laenge / 10, r.Tiefe * 9 / 10)];
                    if (!proben.All(p => z.Terminals.Values.Any(t => Zahl.Enthaelt(t.Punkte, p)))) liste.Add("Liegt nicht ganz auf einer Terminalfläche. Bau eine Terminalfläche darunter oder schieb es ganz auf eine.");
                }
                break;
            case Stellflaeche { Art: Stellart.Streifen } f:
                if (!AnStrasse(z, f)) liste.Add("Liegt nicht an einer Straße. Zieh eine Straße an der offenen Seite entlang.");
                break;
            case Stellflaeche flaeche:
                // Eine Abstellfläche erreicht man über die Terminalfläche, auf der sie liegt, oder von einer Straße an ihrem Rand
                var umriss = Inhalt.Teile(flaeche).Umriss;
                if (umriss.Length >= 3 && !umriss.Any(p => z.Terminals.Values.Any(t => Zahl.Enthaelt(t.Punkte, p))) && !AmRand(z, umriss))
                    liste.Add("Keine Zufahrt: Die Fläche liegt weder auf einer Terminalfläche noch an einer Straße. Zieh eine Straße an ihren Rand.");
                break;
            case Kran k when z.Kais.TryGetValue(k.Kai, out var kai):
                var a = Inhalt.Abschnitte(kai)[k.Abschnitt];
                if (!a.Schiff) liste.Add($"An Abschnitt {a.Name} legt kein Schiff an: {Inhalt.Meter(a.Laenge)} m gerade Kante, gebraucht werden {Mass.Schiffskante / 1000} m.");
                break;
            case Stueck s:
                // Eine Straße, die an beiden Enden offen ist, erreicht kein Fahrzeug. Eine Einfahrt zählt als Anschluss
                if (z.AnKnoten(s.Von).Count == 1 && z.AnKnoten(s.Nach).Count == 1 && Inhalt.TorBei(z, z.Knoten[s.Von].Ort) == null && Inhalt.TorBei(z, z.Knoten[s.Nach].Ort) == null)
                    liste.Add("Kein Anschluss an eine andere Straße. Zieh eine Straße bis auf diese.");
                break;
            case Kai kai:
                if (!Inhalt.Abschnitte(kai).Any(x => x.Schiff)) liste.Add($"Kein Abschnitt ist lang genug für ein Schiff ({Mass.Schiffskante / 1000} m gerade Kante).");
                break;
        }
        return liste;
    }

    /// <summary>Liegt vor der offenen Seite des Parkstreifens überall eine Fahrbahn?</summary>
    /// <summary>Läuft eine Straße an diesem Umriss entlang oder endet an ihm, höchstens 3 m daneben?</summary>
    private static bool AmRand(Zustand z, P[] umriss)
    {
        var rahmen = Rahmen.Um(umriss).Weiter(3_000);
        foreach (var s in z.Stuecke.Values)
        {
            if (!Rahmen.Um(Inhalt.Linie(s, z)).Weiter(s.Halbe).Trifft(rahmen)) continue;
            for (int i = 0; i < umriss.Length; i++)
            {
                P a = umriss[i], b = umriss[(i + 1) % umriss.Length];
                int schritte = Math.Max(1, a.Bis(b) / 4_000);
                for (int k = 0; k <= schritte; k++)
                {
                    Inhalt.Naechster(s, z, a + (b - a).Bruch(k, schritte), out _, out int d);
                    if (d <= s.Halbe + 3_000) return true;
                }
            }
        }
        return false;
    }

    private static bool AnStrasse(Zustand z, Stellflaeche f)
    {
        var linie = f.Linie;
        int seite = f.Abstand < 0 ? -1 : 1;
        for (int i = 1; i < 8; i++)
        {
            int t = i * Bogen.Ganz / 8;
            // Ein Punkt einen Meter vor dem vorderen Rand, zur Linie hin
            P p = linie.Bei(t) + linie.Richtung(t).Links.Auf(f.Abstand - seite * 1_000);
            bool gefunden = false;
            foreach (var s in z.Stuecke.Values)
            {
                if (!Rahmen.Um(Inhalt.Linie(s, z)).Weiter(s.Halbe).Enthaelt(p)) continue;
                Inhalt.Naechster(s, z, p, out _, out int d);
                if (d <= s.Halbe) { gefunden = true; break; }
            }
            if (!gefunden) return false;
        }
        return true;
    }

    /// <summary>Zeilen für die Auskunft, wenn ein Bauwerk angeklickt ist.</summary>
    public static List<string> Auskunft(Karte karte, Zustand z, int id)
    {
        var zeilen = new List<string>();
        switch (z.Finde(id))
        {
            case Stueck s:
                zeilen.Add($"{Inhalt.Meter(Inhalt.Laenge(s, z))} m lang, {Inhalt.Meter(Stueck.Breite(s.Typ))} m breit");
                zeilen.Add(s.Form.Gerade ? "gerade" : "Kurve");
                break;
            case Kai kai:
                foreach (var a in Inhalt.Abschnitte(kai))
                    zeilen.Add($"Abschnitt {a.Name}: {Inhalt.Meter(a.Laenge)} m" + (a.Schiff ? $", Platz für {a.Laenge / Mass.Schiffskante} {(a.Laenge / Mass.Schiffskante == 1 ? "Schiff" : "Schiffe")}" : $", für ein Schiff fehlen {Inhalt.Meter(Mass.Schiffskante - a.Laenge)} m"));
                int krane = z.Krane.Values.Count(k => k.Kai == id);
                zeilen.Add(krane == 0 ? "kein Kran" : krane == 1 ? "1 Kran" : $"{krane} Krane");
                zeilen.Add($"Becken davor: {Mass.Sohle / 1000} m tief");
                break;
            case Knoten k:
                var arme = z.AnKnoten(k.Id);
                var form = z.Form.Form(k.Id);
                zeilen.Add($"{arme.Count} Arme");
                int warten = form.Arme.Count(a => a.Wartet);
                zeilen.Add(warten == form.Arme.Count ? "Alle warten: Keine Straße geht gerade durch." : warten == 0 ? "Niemand wartet." : $"Vorfahrt hat die durchgehende Straße, {warten} {(warten == 1 ? "Arm wartet" : "Arme warten")}.");
                zeilen.Add("Abreißen nimmt alle Stücke mit, die hier enden.");
                zeilen.Add("Ein einzelnes Stück: anklicken und abreißen.");
                break;
            case Terminal t:
                zeilen.Add(Flaechentext(Zahl.Flaeche2(t.Punkte) / 2) + $", {t.Punkte.Length} Ecken");
                break;
            case Rechteck r:
                zeilen.Add($"{Inhalt.Meter(r.Laenge)} × {Inhalt.Meter(r.Tiefe)} m");
                zeilen.Add(Inhalt.Teile(r).Kurz);
                if (r.Art == Rechteckart.Parkplatz) zeilen.Add(r.Einfahrten.Length == 0 ? "keine Einfahrt" : r.Einfahrten.Length == 1 ? "1 Einfahrt" : $"{r.Einfahrten.Length} Einfahrten");
                if (r.Art == Rechteckart.Containerlager) zeilen.Add("Straßen schließen an den Enden der Gassen an.");
                break;
            case Stellflaeche f:
                zeilen.Add(Inhalt.Teile(f).Kurz);
                zeilen.Add(f.Art == Stellart.Streifen ? "Einfahrt direkt von der Straße" : "Einfahrt über die Fläche oder eine Straße daneben");
                break;
            case Kran k when z.Kais.TryGetValue(k.Kai, out var kai):
                var ab = Inhalt.Abschnitte(kai)[k.Abschnitt];
                zeilen.Add($"an Abschnitt {ab.Name}, {Inhalt.Meter(k.Stelle)} m vom Anfang");
                zeilen.Add($"Drehkreis {Kran.Drehkreis(k.Art) / 1000} m: so weit reicht der Ausleger");
                var drin = Inhalt.ImDrehkreis(z, k);
                if (drin.Count > 0) zeilen.Add($"Im Drehkreis steht {string.Join(" und ", drin.Take(3).Select(z.Name))}. Beide Krane arbeiten, schwenken aber nicht gleichzeitig dorthin.");
                break;
        }
        return zeilen;
    }

    /// <summary>Das oberste Bauwerk an dieser Stelle. Alles Sichtbare lässt sich so treffen.</summary>
    public static int Treffer(Zustand z, P p, bool mitKnoten = false, Karte? karte = null)
    {
        foreach (var k in z.Krane.Values)
            if (z.Kais.TryGetValue(k.Kai, out var kai) && Zahl.Enthaelt(Inhalt.Kranflaeche(Inhalt.Abschnitte(kai)[k.Abschnitt], k.Stelle), p)) return k.Id;
        if (mitKnoten)
        {
            int bester = 4_000, knoten = 0;
            foreach (var k in z.Knoten.Values)
                if (k.Ort.Bis(p) < bester) { bester = k.Ort.Bis(p); knoten = k.Id; }
            if (knoten != 0) return knoten;
        }
        int naechstes = 0, abstand = int.MaxValue;
        foreach (var s in z.Stuecke.Values)
        {
            if (!Rahmen.Um(Inhalt.Linie(s, z)).Weiter(s.Halbe).Enthaelt(p)) continue;
            Inhalt.Naechster(s, z, p, out _, out int d);
            if (d <= s.Halbe && d < abstand) { abstand = d; naechstes = s.Id; }
        }
        if (naechstes != 0) return naechstes;
        foreach (var kai in z.Kais.Values)
            for (int i = 0; i + 1 < kai.Punkte.Length; i++)
                if (Zahl.AbstandZurStrecke(kai.Punkte[i], kai.Punkte[i + 1], p) <= 2_500) return kai.Id;
        foreach (var f in z.Stellflaechen.Values.Reverse())
            if (Inhalt.Teile(f).Rahmen.Enthaelt(p) && Zahl.Enthaelt(Inhalt.Teile(f).Umriss, p)) return f.Id;
        foreach (var r in z.Rechtecke.Values.Reverse())
            if (Zahl.Enthaelt(r.Ecken, p)) return r.Id;
        foreach (var t in z.Terminals.Values.Reverse())
            if (Zahl.Enthaelt(t.Punkte, p)) return t.Id;
        // Der Boden hinter einer Mauer gehört zur Mauer: Auch dort ist sie zu fassen, solange nichts anderes darauf liegt
        foreach (var kai in z.Kais.Values.Reverse())
            foreach (var f in Boden.Kaiflaechen(kai).Fuellung)
                if (Zahl.Enthaelt(f.Ecken, p)) return kai.Id;
        if (karte == null) return 0;
        // Auch das Becken vor der Mauer und die Böschung neben einer Fläche gehören zu ihrem Bauwerk
        var boden = z.Boden(karte);
        foreach (var b in boden.Becken.Reverse())
            if (Zahl.Enthaelt(b.Ecken, p)) return b.Werk;
        if (boden.Aussen(p, out int natur) == natur) return 0;
        int naechste = 0, weit = int.MaxValue;
        foreach (var f in boden.Fuellungen.Concat(boden.Becken))
        {
            if (!f.Rahmen.Weiter(Boden.Reichweite).Enthaelt(p)) continue;
            int d = Zahl.AbstandZumRand(f.Ecken, p);
            if (d < weit) { weit = d; naechste = f.Werk; }
        }
        return naechste;
    }
}
