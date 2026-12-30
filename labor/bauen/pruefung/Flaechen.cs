using System;
using System.Collections.Generic;
using System.Linq;

namespace Portsim.Labor.Bauen.Pruefung;

/// <summary>
/// Vergleicht Flächen statt Nummern: Wo vor einem Eingriff Belag lag und wo danach, und ob die Vorschau genau den Unterschied zeigt.
/// Ein Stück darf seine Nummer verlieren, wenn es mit seinem Nachbarn wieder eins wird. Rot darf es deshalb nicht werden.
/// </summary>
internal static class Flaechen
{
    /// <summary>Unterschiede, die schmaler sind als das, zählen nicht: Dort treffen nur zwei Ränder aufeinander.</summary>
    private const double Saum = 0.6;

    public static long Proben, Rot, Frisch, Verschmolzen;

    private static bool Nahe(Netzform form, V p, double radius)
    {
        if (form.IstStrasse(p)) return true;
        for (int i = 0; i < 8; i++) if (form.IstStrasse(p + V.AusWinkel(i * Math.PI / 4) * radius)) return true;
        return false;
    }

    private static bool NaheAuf(Netzform form, IEnumerable<int> ids, V p, double radius)
    {
        foreach (int id in ids)
        {
            if (form.Auf(id, p)) return true;
            for (int i = 0; i < 8; i++) if (form.Auf(id, p + V.AusWinkel(i * Math.PI / 4) * radius)) return true;
        }
        return false;
    }

    private static string Wer(Zustand z, int id) => z.Finde(id) switch
    {
        Knoten k => $"Knoten {id} mit {z.AnKnoten(id).Count} Armen bei {k.Ort}: " + string.Join(" | ", z.Form.Form(id).Arme.Select(a => $"Stück {a.Stueck.Id} {a.Stueck.Typ} Winkel {a.Richtung.Winkel * 180 / Math.PI:0} lang {a.Lang:0.0} roh {a.Roh:0.0} schnitt {a.Schnitt:0.0}")),
        Stueck s => $"Stück {id} von {s.Von} nach {s.Nach}",
        _ => "nichts",
    };

    /// <summary>Ist die Antwort an dieser Stelle eindeutig, oder liegt sie auf einem Rand?</summary>
    private static bool Eindeutig(Netzform vor, Netzform nach, V p)
    {
        bool a = vor.IstStrasse(p), b = nach.IstStrasse(p);
        for (int i = 0; i < 8; i++)
        {
            V q = p + V.AusWinkel(i * Math.PI / 4) * 0.25;
            if (vor.IstStrasse(q) != a || nach.IstStrasse(q) != b) return false;
        }
        return true;
    }

    /// <summary>Prüft einen ausgeführten Befehl. Liefert, was nicht stimmt.</summary>
    public static IEnumerable<string> Pruefe(Plan plan, Zufall z, int proben = 160)
    {
        Zustand davor = plan.Davor, danach = plan.Danach!;
        Netzform vor = davor.Form, nach = danach.Form;
        var wechsel = Netzform.Wechsel(davor, danach);
        var b = plan.Befehl;
        // Wo geprüft wird: rund um alles, was sich ändert, und rund um das Angefasste
        double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
        var ecken = new List<V>();
        foreach (var f in wechsel.Alt.Concat(wechsel.Neu)) ecken.AddRange(f);
        foreach (int id in plan.Weg.Concat(plan.Geaendert).Concat(plan.Neu))
            foreach (var zustand in new[] { davor, danach })
                if (zustand.Finde(id) is Stueck or Knoten) foreach (var f in zustand.Form.Flaechen(id)) ecken.AddRange(f);
        if (ecken.Count == 0)
        {
            if (davor.Stuecke.Count == 0) yield break;
            foreach (var s in davor.Stuecke.Values.Take(40)) foreach (var f in vor.Flaechen(s.Id)) ecken.AddRange(f);
        }
        foreach (V e in ecken) { x0 = Math.Min(x0, e.X); y0 = Math.Min(y0, e.Y); x1 = Math.Max(x1, e.X); y1 = Math.Max(y1, e.Y); }
        if (x0 > x1) yield break;
        x0 -= 8; y0 -= 8; x1 += 8; y1 += 8;

        // Was der Befehl an Belag wegnehmen darf: das Abgerissene selbst und die Kreuzungen an seinen Enden
        var zone = new HashSet<int>();
        bool reisst = b.Art == BefehlArt.Abreissen, baut = b.Art == BefehlArt.StrasseBauen;
        if (reisst && davor.Finde(b.Wert) is Stueck weg) { zone.Add(weg.Id); zone.Add(weg.Von); zone.Add(weg.Nach); }
        else if (reisst && davor.Finde(b.Wert) is Knoten k)
        {
            zone.Add(k.Id);
            foreach (var arm in davor.AnKnoten(k.Id)) { zone.Add(arm.Id); zone.Add(arm.Von); zone.Add(arm.Nach); }
        }
        bool strasse = reisst && zone.Count > 0 || baut || b.Art is BefehlArt.StrasseTyp or BefehlArt.KnotenVerschieben or BefehlArt.StueckBiegen
            || (b.Art == BefehlArt.Verschieben && davor.Finde(b.Wert) is Knoten);
        // Entsteht oder verschwindet eine Einfahrt, ändert sich das Straßenende an ihr
        var tore = new List<P>();
        foreach (int id in plan.Weg.Concat(plan.Geaendert).Concat(plan.Neu))
            foreach (var zustand in new[] { davor, danach })
                if (zustand.Finde(id) is Rechteck r) foreach (var tor in Inhalt.Tore(r)) tore.Add(tor.Ort);

        int verschmolzen = 0;
        foreach (int id in plan.Weg) if (davor.Finde(id) is Stueck s && !(reisst && (id == b.Wert || (davor.Finde(b.Wert) is Knoten kn && (s.Von == kn.Id || s.Nach == kn.Id))))) verschmolzen++;
        Verschmolzen += verschmolzen;

        for (int i = 0; i < proben; i++)
        {
            // Zwei Drittel der Proben dicht an Ecken der Flächen, dort entscheidet sich, ob etwas zu viel oder zu wenig rot ist
            V p = i % 3 != 0 && ecken.Count > 0
                ? ecken[z.Bis(ecken.Count)] + new V(z.Von(-3000, 3000) / 1000.0, z.Von(-3000, 3000) / 1000.0)
                : new V(x0 + (x1 - x0) * z.Bis(10_001) / 10_000.0, y0 + (y1 - y0) * z.Bis(10_001) / 10_000.0);
            Proben++;
            bool alt = vor.IstStrasse(p), neu = nach.IstStrasse(p);
            bool fehlt = alt && !neu, kommt = neu && !alt;
            bool rot = wechsel.Rot(p), frisch = wechsel.Frisch(p);
            if (rot) Rot++;
            if (frisch) Frisch++;
            if (rot == fehlt && frisch == kommt && !fehlt && !kommt) continue;
            if (!Eindeutig(vor, nach, p)) continue;
            // Die Vorschau zeigt genau den Unterschied
            if (rot != fehlt) { yield return fehlt ? $"Bei {p.Mm} fehlt nach dem Klick Belag, die Vorschau zeigt dort kein Rot" : $"Die Vorschau zeigt bei {p.Mm} Rot, der Belag bleibt aber"; yield break; }
            if (frisch != kommt) { yield return kommt ? $"Bei {p.Mm} entsteht Belag, den die Vorschau nicht zeigt" : $"Die Vorschau zeigt bei {p.Mm} neuen Belag, der nicht entsteht"; yield break; }
            bool amTor = tore.Any(t => V.Aus(t).Bis(p) < 30);
            if (!strasse)
            {
                if ((fehlt || kommt) && !amTor) { yield return $"{b.Art} hat bei {p.Mm} den Belag einer Straße geändert"; yield break; }
                continue;
            }
            // Wo eine Kreuzung ihre Form wechselt, darf an ihr Belag dazukommen: Wird ein Arm länger, passt die volle Ausrundung,
            // und aus drei Armen werden zwei mit einem Bogen außen am Knick. Weiter weg darf nichts entstehen.
            bool anKnoten = false;
            foreach (int id in wechsel.Ids)
            {
                foreach (var zustand in new[] { davor, danach })
                {
                    if (!zustand.Knoten.TryGetValue(id, out var kn)) continue;
                    double weit = 1;
                    foreach (var arm in zustand.Form.Form(id).Arme) weit = Math.Max(weit, arm.Schnitt + arm.Halb * 1.5 + 1);
                    if (V.Aus(kn.Ort).Bis(p) <= weit) anKnoten = true;
                }
                if (anKnoten) break;
            }
            if (reisst)
            {
                if (kommt && !anKnoten && !Nahe(vor, p, Saum)) { yield return $"Abreißen hat bei {p.Mm} Belag gebaut ({Wer(danach, nach.Belag(p))}) VORHER {(danach.Finde(nach.Belag(p)) is Stueck st ? Wer(davor, st.Von) + " // " + Wer(davor, st.Nach) : Wer(davor, nach.Belag(p)))}"; yield break; }
                if (fehlt && !anKnoten && !NaheAuf(vor, zone, p, Saum)) { yield return $"Abreißen hat bei {p.Mm} Belag entfernt, der nicht zum Abgerissenen gehört ({Wer(davor, vor.Belag(p))}) NACHHER {Wer(danach, vor.Belag(p))}"; yield break; }
            }
            if (baut && fehlt && !anKnoten && !Nahe(nach, p, Saum) && !amTor) { yield return $"Straßenbau hat bei {p.Mm} Belag entfernt ({Wer(davor, vor.Belag(p))})"; yield break; }
        }
    }

    // ------------------------------------------------------------------ Tausende zufällige Netze

    /// <summary>
    /// Baut zufällige, dichte Straßennetze und reißt in jedem mehrere Stücke und Kreuzungen ab.
    /// Bei jedem Abriss muss die Vorschau genau den Belag rot zeigen, der danach fehlt.
    /// </summary>
    public static int Laufe(int netze, int start)
    {
        var karte = new Karte();
        int fehler = 0, abrisse = 0, kreuzungen = 0, stuecke = 0;
        Proben = Rot = Frisch = Verschmolzen = 0;
        for (int nr = 0; nr < netze && fehler < 20; nr++)
        {
            var z = new Zufall((ulong)(start + nr) * 7919);
            var bau = new Bau(karte);
            P mitte = default;
            for (int versuch = 0; versuch < 400; versuch++)
            {
                mitte = new P(z.Von(150_000, karte.Breite - 150_000), z.Von(150_000, karte.Hoehe - 150_000));
                if (karte.Natur(mitte) >= Mass.Kaihoehe && karte.Natur(mitte + new P(110_000, 110_000)) >= Mass.Trocken && karte.Natur(mitte - new P(110_000, 110_000)) >= Mass.Trocken) break;
            }
            int weit = z.Von(35_000, 120_000);
            P Punkt()
            {
                var jetzt = bau.Jetzt;
                if (jetzt.Stuecke.Count > 0 && z.Jeder(3))
                {
                    var s = z.Aus(jetzt.Stuecke.Values.ToList());
                    return z.Jeder(3) ? jetzt.Knoten[z.Jeder(2) ? s.Von : s.Nach].Ort : s.Form.Bei(z.Von(s.T0, s.T1));
                }
                return mitte + new P(z.Von(-weit, weit), z.Von(-weit, weit));
            }
            int strassen = z.Von(3, 12);
            for (int i = 0; i < strassen; i++)
            {
                P a = Punkt(), b = Punkt();
                var typ = (Strassentyp)z.Von(1, 3);
                if (z.Jeder(3)) bau.Gib(Befehl.Strasse(typ, new Bogen(a, new P((a.X + b.X) / 2 + z.Von(-40_000, 40_000), (a.Y + b.Y) / 2 + z.Von(-40_000, 40_000)), b, false)));
                else bau.Gib(Befehl.Strasse(typ, Bogen.Strecke(a, b)));
            }
            // Mehrere Abrisse hintereinander: Auch das, was ein Abriss hinterlässt, ist ein Netz
            for (int runde = 0; runde < 4 && bau.Jetzt.Stuecke.Count > 0 && fehler < 20; runde++)
            {
                var jetzt = bau.Jetzt;
                var ziele = jetzt.Stuecke.Keys.Concat(jetzt.Knoten.Keys.Where(k => jetzt.AnKnoten(k).Count >= 3)).ToList();
                // Jedes Mal mehrere Vorschauen, ausgeführt wird nur die letzte
                Plan? plan = null;
                for (int v = 0; v < 3; v++)
                {
                    int id = z.Aus(ziele);
                    plan = bau.Plane(Befehl.Abreissen(id));
                    if (!plan.Geht) { fehler++; Console.WriteLine($"FEHLER Netz {start + nr}: {jetzt.Name(id)} lässt sich nicht abreißen: {plan.Grund}"); continue; }
                    abrisse++;
                    if (jetzt.Finde(id) is Knoten) kreuzungen++; else stuecke++;
                    foreach (string was in Pruefe(plan, z, 260))
                    {
                        fehler++;
                        Console.WriteLine($"FEHLER Netz {start + nr}, Runde {runde}, Abriss von {jetzt.Name(id)} {id}: {was}");
                    }
                    foreach (string was in Nebenbei.Unberuehrt(plan))
                    {
                        fehler++;
                        Console.WriteLine($"FEHLER Netz {start + nr}, Runde {runde}, Abriss von {jetzt.Name(id)} {id}: {was}");
                    }
                }
                if (plan is { Geht: true }) bau.Gib(plan.Befehl);
            }
        }
        Console.WriteLine($"flaechen: {netze} zufällige Netze, {abrisse} Abrisse in der Vorschau ({stuecke} Stücke, {kreuzungen} Kreuzungen), {Proben} Stellen verglichen, {fehler} Abweichungen");
        Console.WriteLine($"  {Rot} Stellen rot und danach wirklich ohne Belag · {Verschmolzen} Stücke haben ihre Nummer verloren, weil sie mit dem Nachbarn wieder eins wurden, keines davon rot");
        return fehler;
    }
}
