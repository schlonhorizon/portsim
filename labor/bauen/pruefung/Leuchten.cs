using System;
using System.Collections.Generic;
using System.Linq;

namespace Portsim.Labor.Bauen.Pruefung;

/// <summary>
/// „Leuchten gleich Verbinden“ aus R22, Abschnitt 11, Prüfung 3, mit der Regel aus Auftrag O:
/// Aus zufälligen Mauswegen, Kameraabständen und Winkeln, besonders 0,1 bis 5 Grad neben einem glatten Winkel, wird gebaut.
/// Was vor dem Klick geleuchtet hat, ist danach verbunden, und nichts anderes. Liegt ein Ziel unter der Maus, bleibt es das Ziel,
/// und die Winkelhilfe schiebt den Punkt nur auf dieser Straße, höchstens 6 m. Ein freies Ende schließt nirgends an.
/// </summary>
internal static class Leuchten
{
    public static int Laufe(int zuege, int start)
    {
        int fehler = 0, gezogen = 0, gebaut = 0, aufStrasse = 0, amKnoten = 0, anEinfahrt = 0, frei = 0, geschoben = 0, glatt = 0, unterMaus = 0, knapp = 0;
        long weitestes = 0;
        var karte = new Karte();
        for (int welt = 0; gezogen < zuege && fehler < 20; welt++)
        {
            var z = new Zufall((ulong)(start + welt) * 7919);
            var bau = new Bau(karte);
            // Eine zufällige Baustelle: Straßen, Lager, Kais, dazu ein paar gerade Straßen, an denen sich gut anschließen lässt
            for (int i = 0; i < 70; i++) bau.Gib(Nebenbei.Erfinde(z, karte, bau.Jetzt));
            for (int i = 0; i < 6; i++)
            {
                P a = new(z.Von(200_000, karte.Breite - 200_000), z.Von(karte.Hoehe / 2, karte.Hoehe - 150_000));
                bau.Gib(Befehl.Strasse((Strassentyp)z.Von(1, 3), Bogen.Strecke(a, a + new P(z.Von(-200_000, 200_000), z.Von(-200_000, 200_000)))));
            }
            var jetzt = bau.Jetzt;
            var stuecke = jetzt.Stuecke.Values.ToList();
            if (stuecke.Count == 0) continue;
            for (int zug = 0; zug < 150 && gezogen < zuege && fehler < 20; zug++)
            {
                gezogen++;
                double jePixel = z.Von(3, 150) / 100.0;
                var typ = (Strassentyp)z.Von(1, 3);
                var hilfen = z.Jeder(8) ? (Hilfe)z.Bis(64) : z.Jeder(6) ? Hilfe.Alle | Hilfe.Parallel : Hilfe.Alle;
                void Fehler(string was)
                {
                    fehler++;
                    Console.WriteLine($"FEHLER Welt {start + welt}, Zug {zug}: {was}");
                }

                // Der Anfang: auf einer Straße, an einem Knoten oder frei
                var ziel = z.Aus(stuecke);
                P auf = ziel.Form.Bei(z.Von(ziel.T0, ziel.T1));
                P anfangRoh = z.Bis(3) switch
                {
                    0 => z.Aus(stuecke).Form.Bei(z.Von(0, Bogen.Ganz)) + new P(z.Von(-5_000, 5_000), z.Von(-5_000, 5_000)),
                    _ => auf + new P(z.Von(-180_000, 180_000), z.Von(-180_000, 180_000)),
                };
                if (!karte.Innen(anfangRoh)) continue;
                var anfang = Einrasten.Suche(jetzt, new Fangfrage { Roh = anfangRoh, JePixel = jePixel, Hilfen = hilfen, Typ = typ });
                P von = anfang.Ort;
                if (von.Bis(auf) < 4_000) continue;

                // Die Maus: neben einem glatten Winkel auf eine Straße, auf einen Knoten oder ins Freie
                P tangente = ziel.Form.Richtung(z.Von(ziel.T0, ziel.T1));
                double neben = z.Von(1, 50) / 10.0 * (z.Jeder(2) ? 1 : -1);
                P roh;
                var bezuege = new List<Bezug>();
                int wie = z.Bis(10);
                if (wie < 4)
                {
                    // 0,1 bis 5 Grad neben dem Lot auf diese Straße
                    P lot = Inhalt.Naechster(ziel, jetzt, von, out _, out int weit);
                    double schub = weit * Math.Tan(neben * Math.PI / 180);
                    roh = lot + tangente.Auf((int)schub) + tangente.Links.Auf(z.Von(-ziel.Halbe - 3_000, ziel.Halbe + 3_000));
                    bezuege.Add(new Bezug(tangente.X, tangente.Y, "der Straße", true));
                }
                else if (wie < 8)
                {
                    // Auf eine Stelle der Straße, 0,1 bis 5 Grad neben einem Vielfachen von 15 Grad zur Bezugsrichtung
                    roh = auf + tangente.Links.Auf(z.Von(-ziel.Halbe - 3_000, ziel.Halbe + 3_000));
                    double winkel = Math.Atan2(auf.Y - von.Y, auf.X - von.X) - (z.Bis(24) * 15 + neben) * Math.PI / 180;
                    bezuege.Add(new Bezug(Math.Cos(winkel), Math.Sin(winkel), "dem vorigen Stück", true));
                    if (z.Jeder(3)) bezuege.Add(new Bezug(tangente.X, tangente.Y, "Kaimauer", false));
                }
                else if (wie < 9)
                {
                    var k = z.Aus(jetzt.Knoten.Values.ToList());
                    roh = k.Ort + new P(z.Von(-7_000, 7_000), z.Von(-7_000, 7_000));
                    bezuege.Add(new Bezug(tangente.X, tangente.Y, "der Straße", true));
                }
                else
                {
                    roh = von + new P(z.Von(-150_000, 150_000), z.Von(-150_000, 150_000));
                    double winkel = z.Bis(360) * Math.PI / 180;
                    bezuege.Add(new Bezug(Math.Cos(winkel), Math.Sin(winkel), "der Straße", true));
                }
                if (!karte.Innen(roh) || roh.Bis(von) < 3_000) continue;

                // Die Maus kommt von irgendwo: Was vorher eingerastet war, wird gehalten, darf aber nichts verfälschen
                Fang? gehalten = null;
                Fang fang = null!;
                P weg = new(z.Von(-9_000, 9_000), z.Von(-9_000, 9_000));
                for (int schritt = 3; schritt >= 0; schritt--)
                {
                    P maus = roh + weg.Bruch(schritt, 3);
                    fang = Einrasten.Suche(jetzt, new Fangfrage { Roh = maus, JePixel = jePixel, Von = von, Bezuege = bezuege, Hilfen = hilfen, Typ = typ, Gehalten = gehalten });
                    gehalten = fang;
                }

                // Was unter der Maus liegt
                var unter = new List<(Stueck S, P Fuss, int D)>();
                foreach (var s in stuecke)
                {
                    P fuss = Inhalt.Naechster(s, jetzt, roh, out _, out int d);
                    if (d <= s.Halbe + 4_500) unter.Add((s, fuss, d));
                }
                int knotenfang = Math.Max(1_500, (int)Math.Clamp(16 * jePixel * 1000, 1_000, 6_000));
                bool knotenNah = jetzt.Knoten.Values.Any(k => k.Ort.Bis(roh) < knotenfang * 3 / 2 + 100);
                var tore = jetzt.Rechtecke.Values.SelectMany(r => Inhalt.Tore(r)).ToList();
                bool torNah = tore.Any(t => t.Ort.Bis(roh) < t.Breite / 2 + 9_000);
                // Die Stellen, auf die die Maus zeigt: sie selbst und ihr Fußpunkt auf jeder Straße unter ihr
                var stellen = unter.Select(u => u.Fuss).Append(roh).ToList();
                // Eine Einfahrt fängt auf ihrer ganzen Breite. Ein Knoten, der in ihr sitzt, auch
                bool AnEinfahrt(P ort) => tore.Any(t => t.Ort.Bis(ort) <= Inhalt.Torfang && stellen.Any(st => st.Bis(t.Ort) <= t.Breite / 2 + 1_100));

                switch (fang.Art)
                {
                    case Zielart.Strasse:
                    {
                        aufStrasse++;
                        if (!jetzt.Stuecke.TryGetValue(fang.Ziel, out var s)) { Fehler($"leuchtet Straße {fang.Ziel}, die es nicht gibt"); break; }
                        P fuss = Inhalt.Naechster(s, jetzt, roh, out _, out int d);
                        long schub = fang.Ort.Bis(fuss);
                        weitestes = Math.Max(weitestes, schub);
                        if (schub > 100) geschoben++;
                        if (schub > Einrasten.Hoechstens) Fehler($"Endpunkt {schub / 1000.0:0.0} m neben der Stelle, auf die die Maus zeigt (Maus {roh})");
                        if (d > s.Halbe + 4_100) Fehler($"leuchtet eine Straße, die {d / 1000.0:0.0} m von der Maus entfernt ist");
                        Inhalt.Naechster(s, jetzt, fang.Ort, out _, out int daneben);
                        if (daneben > 60) Fehler($"der Punkt liegt {daneben} mm neben der Straße, die leuchtet");
                        break;
                    }
                    case Zielart.Knoten:
                        amKnoten++;
                        if (!jetzt.Knoten.TryGetValue(fang.Ziel, out var kn) || kn.Ort != fang.Ort) { Fehler("leuchtet einen Knoten, an dem der Punkt nicht liegt"); break; }
                        // Ein Knoten leuchtet höchstens 6 m neben der Maus, oder er liegt an der Stelle der Straße, auf die sie zeigt
                        if (kn.Ort.Bis(roh) > Einrasten.Hoechstens && !unter.Any(u => kn.Ort.Bis(u.Fuss) <= Regeln.Knotennah) && !AnEinfahrt(kn.Ort))
                            Fehler($"Knoten leuchtet {kn.Ort.Bis(roh) / 1000.0:0.0} m neben der Maus");
                        break;
                    case Zielart.Einfahrt:
                        anEinfahrt++;
                        // Eine Einfahrt fängt auf ihrer ganzen Breite, eine Lagergasse ist 14 m breit
                        if (!AnEinfahrt(fang.Ort)) Fehler($"Einfahrt leuchtet {fang.Ort.Bis(roh) / 1000.0:0.0} m neben der Maus");
                        break;
                    default:
                        frei++;
                        break;
                }

                // Liegt ein Ziel unter der Maus, bleibt es das Ziel
                // Eindeutig ist das nur, wenn die Maus auf einer Fahrbahn steht und keine zweite Straße bis an sie heranreicht
                var fahrbahn = unter.Where(u => u.D <= u.S.Halbe - 200).ToList();
                if (fahrbahn.Count == 1 && unter.Count(u => u.D <= u.S.Halbe + 400) == 1 && !knotenNah && !torNah)
                {
                    unterMaus++;
                    var (s, fuss, _) = fahrbahn[0];
                    // Am Ende des Stücks, oder dicht neben einem fremden Straßenende, ist der Knoten das Ziel
                    bool ende = jetzt.Knoten.Values.Any(k => k.Ort.Bis(fuss) < Regeln.Knotennah + 100);
                    if (!ende && (fang.Art != Zielart.Strasse || fang.Ziel != s.Id))
                        Fehler($"die Maus steht auf Straße {s.Id}, es leuchtet aber {fang.Art} {fang.Ziel} (Maus {roh}, Ziel {fang.Ort})");
                }

                // „90°“ steht nur da, wenn es stimmt
                if (fang.Winkel is { Glatt: true } w && fang.Ort != von)
                {
                    glatt++;
                    double ist = Math.Abs(Math.Atan2(w.BezugX * (fang.Ort.Y - von.Y) - w.BezugY * (fang.Ort.X - von.X), w.BezugX * (fang.Ort.X - von.X) + w.BezugY * (fang.Ort.Y - von.Y))) * 180 / Math.PI;
                    double erlaubt = 0.05 + Math.Atan(2.0 / Math.Max(1, von.Bis(fang.Ort))) * 180 / Math.PI;
                    if (Math.Abs(ist - w.Grad) > erlaubt) Fehler($"am Boden steht {w.Grad:0}°, gebaut wären {ist:0.000}°");
                    if (Math.Abs(neben) < 1) knapp++;
                }

                // Bauen, und nachsehen, woran das Ende hängt
                var plan = Regeln.Plane(karte, jetzt, Befehl.Strasse(typ, Bogen.Strecke(von, fang.Ort)));
                if (!plan.Geht) continue;
                gebaut++;
                var danach = plan.Danach!;
                var alt = jetzt.Stuecke.Values.Select(s => s.Kurve).ToHashSet();
                var neue = plan.Neu.Select(danach.Finde).OfType<Stueck>().Where(s => !alt.Contains(s.Kurve)).ToList();
                var endknoten = danach.Knoten.Values.Where(k => neue.Any(s => s.Von == k.Id || s.Nach == k.Id)).OrderBy(k => k.Ort.Bis(fang.Ort)).FirstOrDefault();
                if (endknoten == null) { Fehler("gebaut, aber ohne Ende"); continue; }
                var fremde = danach.AnKnoten(endknoten.Id).Where(s => !neue.Contains(s)).ToList();
                switch (fang.Art)
                {
                    case Zielart.Frei:
                        if (endknoten.Ort.Bis(fang.Ort) > 60) Fehler($"das freie Ende liegt nach dem Bau woanders: {endknoten.Ort} statt {fang.Ort}");
                        else if (fremde.Count > 0 || jetzt.Knoten.ContainsKey(endknoten.Id)) Fehler($"nichts hat geleuchtet, aber das Ende hängt an {string.Join(", ", fremde.Select(s => s.Id))} (Maus {roh}, Ziel {fang.Ort})");
                        break;
                    case Zielart.Knoten:
                        // Liegt der Knoten am anderen Ende einer Lagergasse, endet das gebaute Stück davor: Die Gasse selbst ist die Straße bis zu ihm
                        if (endknoten.Id != fang.Ziel && !DurchGasse(danach, endknoten.Ort, jetzt.Knoten[fang.Ziel].Ort)) Fehler($"Knoten {fang.Ziel} hat geleuchtet, verbunden ist Knoten {endknoten.Id}");
                        break;
                    case Zielart.Strasse:
                    {
                        var s = jetzt.Stuecke[fang.Ziel];
                        if (jetzt.Knoten.ContainsKey(endknoten.Id)) Fehler($"Straße {s.Id} hat geleuchtet, verbunden ist der alte Knoten {endknoten.Id}");
                        else if (fremde.Count == 0 || fremde.Any(o => o.Kurve != s.Kurve || o.T0 < s.T0 || o.T1 > s.T1)) Fehler($"Straße {s.Id} hat geleuchtet, verbunden ist {string.Join(", ", fremde.Select(o => o.Id))}");
                        break;
                    }
                    case Zielart.Einfahrt:
                        if (endknoten.Ort.Bis(fang.Ort) > Inhalt.Torfang) Fehler("die Einfahrt hat geleuchtet, das Ende liegt woanders");
                        break;
                }
            }
        }
        Console.WriteLine($"leuchten: {gezogen} Züge, {gebaut} gebaut und nachgesehen, {fehler} Abweichungen");
        Console.WriteLine($"  geleuchtet hat: {aufStrasse} mal eine Straße, {amKnoten} mal ein Knoten, {anEinfahrt} mal eine Einfahrt, {frei} mal nichts");
        Console.WriteLine($"  {unterMaus} mal stand die Maus auf genau einer Fahrbahn, und die blieb das Ziel · {geschoben} mal hat die Winkelhilfe den Punkt auf der Straße verschoben, höchstens {weitestes / 1000.0:0.00} m");
        Console.WriteLine($"  {glatt} mal stand ein glatter Winkel am Boden, davon {knapp} mal weniger als 1 Grad neben der Maus, jeder nachgerechnet");
        return fehler;
    }
    /// <summary>Die beiden Punkte sind die zwei Enden derselben Gasse eines Containerlagers.</summary>
    private static bool DurchGasse(Zustand z, P a, P b)
    {
        foreach (var r in z.Rechtecke.Values)
        {
            if (r.Art != Rechteckart.Containerlager) continue;
            var tore = Inhalt.Tore(r);
            for (int i = 0; i + 1 < tore.Count; i += 2)
                if ((a.Bis(tore[i].Ort) <= Inhalt.Torfang && b.Bis(tore[i + 1].Ort) <= Inhalt.Torfang) || (b.Bis(tore[i].Ort) <= Inhalt.Torfang && a.Bis(tore[i + 1].Ort) <= Inhalt.Torfang)) return true;
        }
        return false;
    }
}
