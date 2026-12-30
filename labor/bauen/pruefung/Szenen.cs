using System;
using System.Collections.Generic;
using System.Linq;

namespace Portsim.Labor.Bauen.Pruefung;

/// <summary>Absichtlich schlimme Eingaben: Nichts davon darf das Programm abbrechen oder den Zustand ändern, und jede Ablehnung nennt einen Grund.</summary>
internal static class Formen
{
    public static int Laufe()
    {
        int fehler = 0, abgelehnt = 0, gebaut = 0;
        var karte = new Karte();
        var bau = new Bau(karte);
        P M(int x, int y) => new(x * 1000, y * 1000);
        bau.Gib(Befehl.Strasse(Strassentyp.ZweiSpuren, Bogen.Strecke(M(300, 800), M(700, 800))));
        bau.Gib(Befehl.Kai([M(900, 318), M(1010, 345)], true));
        var grund = bau.Jetzt;
        var schlimm = new List<(string Was, Befehl B)>
        {
            ("Straße ohne Länge", Befehl.Strasse(Strassentyp.ZweiSpuren, Bogen.Strecke(M(500, 900), M(500, 900)))),
            ("Straße ins Wasser", Befehl.Strasse(Strassentyp.ZweiSpuren, Bogen.Strecke(M(500, 700), M(500, 100)))),
            ("Straße von der Karte", Befehl.Strasse(Strassentyp.ZweiSpuren, Bogen.Strecke(M(500, 900), M(5000, 900)))),
            ("Straße mit Haarnadel", Befehl.Strasse(Strassentyp.VierSpuren, new Bogen(M(500, 900), M(600, 901), M(501, 902), false))),
            ("Straße auf einer Straße", Befehl.Strasse(Strassentyp.ZweiSpuren, Bogen.Strecke(M(350, 805), M(650, 805)))),
            ("Straße fast parallel angeschlossen", Befehl.Strasse(Strassentyp.ZweiSpuren, Bogen.Strecke(M(400, 800), M(600, 810)))),
            ("unbekannte Straßenart", new Befehl(BefehlArt.StrasseBauen, 9, [0, 0, 0, 0, 0, 0, 1])),
            ("Straße ohne Zahlen", new Befehl(BefehlArt.StrasseBauen, 1)),
            ("Kai mit einem Punkt", Befehl.Kai([M(500, 500)], true)),
            ("Kai mit spitzer Ecke", Befehl.Kai([M(300, 480), M(400, 460), M(310, 470)], true)),
            ("Kai kreuzt sich", Befehl.Kai([M(300, 480), M(400, 480), M(400, 420), M(350, 420), M(350, 520)], true)),
            ("Kai mit Stummel", Befehl.Kai([M(300, 480), M(302, 480), M(400, 480)], true)),
            ("Kai außerhalb", Befehl.Kai([M(-50, 480), M(400, 480)], true)),
            ("Kai mit 25 Punkten", Befehl.Kai(Enumerable.Range(0, 25).Select(i => M(200 + i * 10, 480)), true)),
            ("Kai mit ungerader Zahl", new Befehl(BefehlArt.KaiBauen, 1, [1, 2, 3])),
            ("Kai im Boden hinter einem anderen", Befehl.Kai([M(900, 350), M(1000, 375)], true)),
            ("Kai, der sich zu nah kommt", Befehl.Kai([M(200, 400), M(300, 400), M(300, 420), M(200, 420)], true)),
            ("Terminal mit zwei Ecken", Befehl.Terminal([M(500, 900), M(600, 900)])),
            ("Terminal über Kreuz", Befehl.Terminal([M(500, 900), M(600, 1000), M(600, 900), M(500, 1000)])),
            ("Terminal winzig", Befehl.Terminal([M(500, 900), M(505, 900), M(505, 905)])),
            ("Terminal im Hafenbecken", Befehl.Terminal([M(900, 250), M(1000, 250), M(1000, 330), M(900, 300)])),
            ("Rechteck winzig", Befehl.Rechteck(Rechteckart.Containerlager, M(500, 950), new P(1, 0), 1000, 1000)),
            ("Rechteck riesig", Befehl.Rechteck(Rechteckart.Halde, M(800, 900), new P(1, 0), 900_000, 900_000)),
            ("Rechteck im Wasser", Befehl.Rechteck(Rechteckart.Parkplatz, M(500, 200), new P(1, 1), 60_000, 40_000)),
            ("Rechteck auf der Straße", Befehl.Rechteck(Rechteckart.Containerlager, M(500, 800), new P(1, 0), 60_000, 40_000)),
            ("unbekanntes Rechteck", Befehl.Rechteck((Rechteckart)7, M(500, 950), new P(1, 0), 60_000, 40_000)),
            ("Kran ohne Mauer", Befehl.Kran(Kranart.Mobilkran, 999, 0, 10_000)),
            ("Kran am falschen Abschnitt", Befehl.Kran(Kranart.Mobilkran, grund.Kais.Keys.First(), 5, 10_000)),
            ("Kran über dem Ende", Befehl.Kran(Kranart.Greiferkran, grund.Kais.Keys.First(), 0, 1_000)),
            ("Abreißen von nichts", Befehl.Abreissen(4711)),
            ("Abreißen eines Knotens", Befehl.Abreissen(grund.Knoten.Keys.First())),
            ("Verschieben von nichts", Befehl.Verschieben(4711, M(1, 1))),
            ("Verschieben um nichts", Befehl.Verschieben(grund.Kais.Keys.First(), default)),
            ("Kai von der Karte schieben", Befehl.Verschieben(grund.Kais.Keys.First(), M(4000, 0))),
            ("Knoten ins Wasser", Befehl.Knoten(grund.Knoten.Keys.First(), M(500, 100))),
            ("Straße zur Haarnadel biegen", Befehl.Biegen(grund.Stuecke.Keys.First(), M(500, 5000))),
            ("unbekannter Befehl", new Befehl((BefehlArt)77)),
            ("Typ, den es nicht gibt", Befehl.Typ(grund.Stuecke.Keys.First(), (Strassentyp)12)),
        };
        foreach (var (was, b) in schlimm)
        {
            try
            {
                var plan = bau.Gib(b);
                if (plan.Geht) { fehler++; Console.WriteLine($"FEHLER formen: „{was}“ wurde gebaut"); bau.Gib(Befehl.Zurueck()); }
                else if (plan.Grund.Length < 10) { fehler++; Console.WriteLine($"FEHLER formen: „{was}“ abgelehnt ohne Grund"); }
                else abgelehnt++;
                if (!ReferenceEquals(bau.Jetzt, grund)) { fehler++; Console.WriteLine($"FEHLER formen: „{was}“ hat den Zustand geändert"); }
            }
            catch (Exception e)
            {
                fehler++;
                Console.WriteLine($"FEHLER formen: „{was}“ bricht ab: {e.GetType().Name} {e.Message}");
            }
        }
        // Zufällige Zahlen in jedem Befehl
        var z = new Zufall(99);
        for (int i = 0; i < 6000; i++)
        {
            var zahlen = new int[z.Bis(14)];
            for (int k = 0; k < zahlen.Length; k++) zahlen[k] = z.Jeder(4) ? z.Von(-5, 5) : z.Jeder(6) ? z.Von(int.MinValue / 2, int.MaxValue / 2) : z.Von(-100_000, 1_700_000);
            var b = new Befehl((BefehlArt)z.Von(0, 15), z.Jeder(2) ? z.Von(-2, 40) : z.Von(-1000, 100_000), zahlen);
            try
            {
                var davor = bau.Jetzt;
                var plan = bau.Gib(b);
                if (plan.Geht) { gebaut++; foreach (string was in Nebenbei.Heil(karte, bau.Jetzt)) { fehler++; Console.WriteLine($"FEHLER formen, Zufall {i}: {was}"); } }
                else { abgelehnt++; if (!ReferenceEquals(bau.Jetzt, davor)) { fehler++; Console.WriteLine($"FEHLER formen, Zufall {i}: Zustand geändert"); } }
            }
            catch (Exception e)
            {
                fehler++;
                Console.WriteLine($"FEHLER formen, Zufall {i}: {b.Art} [{string.Join(",", b.Zahlen)}] bricht ab: {e.GetType().Name} {e.Message}");
                if (fehler > 20) break;
            }
        }
        Console.WriteLine($"formen: {abgelehnt} abgelehnt, {gebaut} gebaut, kein Abbruch, {fehler} Fehler");
        return fehler;
    }
}

/// <summary>Leons vier Szenen aus docs/BAUEN.md, Abschnitt 8, am Bauzustand nachgerechnet. Die Bilder dazu macht das Programm selbst.</summary>
internal static class Szenen
{
    private static int _fehler;
    private static P M(int x, int y) => new(x * 1000, y * 1000);

    private static void Soll(bool gut, string was)
    {
        if (gut) return;
        _fehler++;
        Console.WriteLine($"FEHLER szenen: {was}");
    }

    private static Plan Muss(Bau bau, Befehl b, string was)
    {
        var plan = bau.Gib(b);
        Soll(plan.Geht, $"{was} geht nicht: {plan.Grund}");
        return plan;
    }

    /// <summary>Alles außer dem Neuen ist nach dem Befehl dasselbe Objekt wie vorher.</summary>
    private static bool RestGleich(Plan plan, params int[] erlaubt) =>
        plan.Geht && plan.Geaendert.All(erlaubt.Contains) && plan.Weg.Count == 0 && plan.Davor.Alle().Where(w => !erlaubt.Contains(w.Id)).All(w => ReferenceEquals(w, plan.Danach!.Finde(w.Id)));

    public static int Laufe()
    {
        _fehler = 0;
        var karte = new Karte();
        string kueste = "";

        // 1. Eine schräge Straße links ins Terminal ziehen
        {
            var bau = new Bau(karte);
            Muss(bau, Befehl.Terminal([M(250, 620), M(900, 620), M(900, 900), M(250, 900)]), "Terminal");
            Muss(bau, Befehl.Strasse(Strassentyp.ZweiSpuren, Bogen.Strecke(M(760, 640), M(760, 1000))), "Straße rechts");
            Muss(bau, Befehl.Strasse(Strassentyp.ZweiSpuren, Bogen.Strecke(M(820, 660), M(820, 1000))), "zweite Straße rechts");
            Muss(bau, Befehl.Strasse(Strassentyp.Einbahn, Bogen.Strecke(M(760, 700), M(820, 700))), "Querstraße rechts");
            Muss(bau, Befehl.Rechteck(Rechteckart.Containerlager, M(520, 760), new P(1, 0), 120_000, 60_000), "Lager");
            int stuecke = bau.Jetzt.Stuecke.Count;
            var plan = Muss(bau, Befehl.Strasse(Strassentyp.ZweiSpuren, Bogen.Strecke(M(120, 960), M(330, 880))), "schräge Straße links");
            Soll(RestGleich(plan), "Szene 1: Die Straße links hat rechts etwas verändert");
            Soll(bau.Jetzt.Stuecke.Count == stuecke + 1 && plan.Neu.Count == 3, $"Szene 1: Es entstand mehr als eine Straße mit zwei Knoten ({plan.Neu.Count} neue Teile)");
            Soll(plan.Anschluesse.Count == 0, "Szene 1: Die Straße hat ungefragt irgendwo angeschlossen");
            // Die leicht schräge Straße führt zur zweiten von zwei nahen Straßen und schließt genau dort an
            var ziel = bau.Jetzt.Stuecke.Values.Where(s => s.Form.Von.X == 820_000 || s.Form.Nach.X == 820_000).ToList();
            var zur = Muss(bau, Befehl.Strasse(Strassentyp.Einbahn, Bogen.Strecke(M(880, 950), M(820, 940))), "Straße zur rechten Nachbarin");
            Soll(zur.Anschluesse.Count == 1 && zur.Anschluesse[0].Bis(M(820, 940)) < 100, "Szene 1: Der Anschluss liegt nicht dort, wohin die Straße führt");
            Soll(zur.Geaendert.Count == 1 && bau.Jetzt.Stuecke.Values.Where(s => s.Form.Von.X == 760_000 && s.Form.Nach.X == 760_000).All(s => ReferenceEquals(s, zur.Davor.Finde(s.Id))), "Szene 1: Die andere Straße wurde angefasst");
        }

        // 2. Ein Containerlager neben eine Straße setzen
        {
            var bau = new Bau(karte);
            Muss(bau, Befehl.Terminal([M(250, 620), M(900, 620), M(900, 900), M(250, 900)]), "Terminal");
            Muss(bau, Befehl.Strasse(Strassentyp.ZweiSpuren, Bogen.Strecke(M(300, 700), M(800, 760))), "Straße");
            var plan = Muss(bau, Befehl.Rechteck(Rechteckart.Containerlager, M(520, 790), new P(500, 60), 160_000, 70_000), "Lager neben der Straße");
            Soll(RestGleich(plan) && plan.Neu.Count == 1, "Szene 2: Das Lager hat etwas anderes verändert oder mitgebaut");
            Soll(bau.Jetzt.Stuecke.Count == 1 && bau.Jetzt.Knoten.Count == 2, "Szene 2: Um das Lager sind Straßen entstanden");
            var lager = bau.Jetzt.Rechtecke.Values.Single();
            var teile = Inhalt.Teile(lager);
            Soll(teile.Mangel.Length == 0 && teile.Reihen >= 6 && teile.Gassen.Count >= 2, $"Szene 2: Das Lager hat sich nicht mit Reihen gefüllt ({teile.Kurz})");
            // Alles, was das Lager mitbringt, liegt innerhalb seiner Umrisse
            bool innen = teile.Gassen.All(g => g.V0 >= 0 && g.V1 <= lager.Tiefe) && teile.Bloecke.All(b => b.V0 >= Inhalt.Lagerrand / 2 && b.V0 + b.Reihen * teile.SchrittV <= lager.Tiefe)
                && teile.U0 >= Inhalt.Lagerrand && teile.U0 + teile.Plaetze * teile.SchrittU <= lager.Laenge;
            Soll(innen, "Szene 2: Reihen oder Gassen ragen über die Umrisse des Lagers");
            Soll(Regeln.Maengel(karte, bau.Jetzt, lager.Id).Count == 0, "Szene 2: Dem Lager fehlt etwas, obwohl es auf dem Terminal liegt");
            // Dasselbe Lager woanders hat dieselbe Einteilung: Sie hängt nicht an der Umgebung
            var allein = Inhalt.Teile(Rechteckart.Containerlager, lager.Laenge, lager.Tiefe);
            Soll(allein.Kurz == teile.Kurz && allein.U0 == teile.U0, "Szene 2: Die Einteilung hängt von der Umgebung ab");
        }

        // 3. Einen Greiferkran an eine geknickte Mauer stellen
        {
            var bau = new Bau(karte);
            var kai = Muss(bau, Befehl.Kai([M(900, 318), M(1010, 345), M(1060, 395), M(1067, 398)], true), "geknickte Kaimauer");
            int id = kai.Neu[0];
            var abschnitte = Inhalt.Abschnitte(bau.Jetzt.Kais[id]);
            Soll(abschnitte.Select(a => a.Name).SequenceEqual(["1a", "1b", "1c"]), $"Szene 3: Die Abschnitte heißen {string.Join(", ", abschnitte.Select(a => a.Name))}");
            for (int i = 0; i < 2; i++)
            {
                var plan = Muss(bau, Befehl.Kran(Kranart.Greiferkran, id, i, abschnitte[i].Laenge / 2), $"Greiferkran an Abschnitt {abschnitte[i].Name}");
                Soll(RestGleich(plan) && plan.Neu.Count == 1, "Szene 3: Der Kran hat etwas anderes verändert");
                if (!plan.Geht) continue;
                var fehlt = Regeln.Maengel(karte, bau.Jetzt, plan.Neu[0]);
                Soll(abschnitte[i].Schiff == (fehlt.Count == 0), $"Szene 3: Hinweis am Kran an {abschnitte[i].Name} passt nicht zur Länge");
                Soll(fehlt.All(f => f.Contains(abschnitte[i].Name)), $"Szene 3: Der Hinweis nennt den Abschnitt nicht: {string.Join(" ", fehlt)}");
            }
            // Am kurzen Stummel passt kein Kran. Die Ablehnung nennt den Abschnitt und die fehlende Länge
            var kurz = bau.Gib(Befehl.Kran(Kranart.Greiferkran, id, 2, abschnitte[2].Laenge / 2));
            Soll(abschnitte[2].Laenge >= Kran.Breite || (!kurz.Geht && kurz.Grund.Contains("1c") && kurz.Ort != null), $"Szene 3: Ablehnung am Stummel ist unklar: {kurz.Grund}");
            Soll(bau.Jetzt.Krane.Count == 2, "Szene 3: Ein Kran an einem Abschnitt hat den anderen gesperrt");
        }

        // 4. Eine schräge Kaimauer am Naturufer ziehen
        {
            var bau = new Bau(karte);
            P a = M(200, 512), b = M(600, 374);
            var natur = bau.Jetzt.Boden(karte);
            var plan = Muss(bau, Befehl.Kai([a, b], true), "schräge Kaimauer am Ufer");
            var boden = bau.Jetzt.Boden(karte);
            P laengs = b - a, land = laengs.Links;
            int stufen = 0, altesUfer = 0;
            for (int i = 1; i < 200; i++)
            {
                P auf = a + laengs.Bruch(i, 200);
                foreach (int d in new[] { 200, 1_000, 5_000, 15_000, 30_000, 39_500 })
                {
                    if (boden.Hoehe(auf + land.Auf(d)) != Mass.Kaihoehe) stufen++;
                    if (natur.Hoehe(auf + land.Auf(d)) != Mass.Kaihoehe) altesUfer++;
                }
                foreach (int d in new[] { 200, 1_000, 10_000, 30_000, 49_500 })
                    if (boden.Hoehe(auf - land.Auf(d)) > -Mass.Sohle) stufen++;
            }
            Soll(altesUfer > 100, "Szene 4: Die Mauer liegt gar nicht am Ufer, die Probe prüft nichts");
            Soll(stufen == 0, $"Szene 4: An {stufen} Stellen hinter oder vor der Mauer ist noch altes Ufer");
            // An den Enden: Neben der Mauer fällt das Gelände stetig, ohne Sprung, zum natürlichen Ufer ab
            int spruenge = 0;
            foreach (P ende in new[] { a, b })
            {
                P hinaus = (ende == a ? -laengs : laengs).Auf(1_000);
                for (int quer = -80; quer <= 80; quer += 2)
                    for (int weit = 1; weit < 70; weit++)
                    {
                        P p = ende + hinaus.Bruch(weit, 1) + land.Auf(1_000).Bruch(quer, 1);
                        if (Math.Abs(boden.Aussen(p) - boden.Aussen(p + hinaus)) > 600 || Math.Abs(boden.Aussen(p) - boden.Aussen(p + land.Auf(1_000))) > 600) spruenge++;
                    }
            }
            Soll(spruenge == 0, $"Szene 4: Neben den Mauerenden springt das Gelände an {spruenge} Stellen");
            // Abreißen bringt das Ufer genau zurück
            bau.Gib(Befehl.Abreissen(plan.Neu[0]));
            var wieder = bau.Jetzt.Boden(karte);
            bool gleich = true;
            for (int x = 100; x < 800; x += 7) for (int y = 250; y < 650; y += 7) gleich &= wieder.Hoehe(M(x, y)) == natur.Hoehe(M(x, y));
            Soll(gleich, "Szene 4: Nach dem Abreißen ist das Ufer nicht wie vorher");
        }

        // Küste neben dem Kai (Abschnitt 9): Neben dem Becken wird kein Strand abgegraben, an beiden Enden und bei jeder Schräge der Mauer
        {
            var zufall = new Random(11);
            int gebaut = 0, schnitte = 0, spruenge = 0, strand = 0;
            for (int n = 0; n < 600; n++)
            {
                var bau = new Bau(karte);
                P ufer = karte.Kueste[zufall.Next(karte.Kueste.Count)];
                if (ufer.X < 150_000 || ufer.X > 1_450_000) continue;
                P a = ufer + new P(zufall.Next(-25_000, 25_000), zufall.Next(-25_000, 25_000));
                double winkel = (zufall.NextDouble() - 0.5) * 2.2;
                int lang = zufall.Next(60_000, 320_000);
                P b = a + new P((int)(Math.Cos(winkel) * lang), (int)(Math.Sin(winkel) * lang));
                if (!bau.Gib(Befehl.Kai([a, b], true)).Geht) continue;
                gebaut++;
                var boden = bau.Jetzt.Boden(karte);
                bool Frei(P p)
                {
                    foreach (var f in boden.Becken) if (Zahl.Enthaelt(f.Ecken, p) || Zahl.AbstandZumRand(f.Ecken, p) < 50) return false;
                    foreach (var f in boden.Fuellungen) if (Zahl.Enthaelt(f.Ecken, p) || Zahl.AbstandZumRand(f.Ecken, p) < 50) return false;
                    return true;
                }
                var um = Rahmen.Um([a, b]).Weiter(90_000);
                for (int x = um.X0; x <= um.X1; x += 3_700)
                    for (int y = um.Y0; y <= um.Y1; y += 3_700)
                    {
                        P p = new(x, y);
                        if (!Frei(p)) continue;
                        int natur = karte.Natur(p), h = boden.Aussen(p);
                        if (natur >= 0) { strand++; if (h < natur || boden.Hoehe(p) < natur) schnitte++; }
                        foreach (P q in new[] { p + new P(1_000, 0), p + new P(0, 1_000) })
                            if (Frei(q) && Frei(new P((p.X + q.X) / 2, (p.Y + q.Y) / 2)) && Math.Abs(boden.Aussen(q) - h) > 600) spruenge++;
                    }
            }
            Soll(gebaut > 150 && strand > 50_000, $"Küste: Nur {gebaut} Mauern und {strand} Stellen an Land, die Probe prüft zu wenig");
            Soll(schnitte == 0, $"Küste: An {schnitte} Stellen neben einer Mauer ist Strand oder Land abgegraben");
            Soll(spruenge == 0, $"Küste: Neben einer Mauer springt das Gelände an {spruenge} Stellen");
            kueste = $"{gebaut} zufällige Mauern am Ufer mit {strand} Stellen an Land daneben, keine abgegraben";
        }

        // Ein Lager, das größer gezogen wird: Was steht, bleibt stehen, Neues kommt hinten dazu (R21, Regel 21)
        foreach (var art in new[] { Rechteckart.Containerlager, Rechteckart.Parkplatz })
        {
            List<int> Reihen(Einteilung e) => e.Bloecke.SelectMany(b => Enumerable.Range(0, b.Reihen).Select(i => b.V0 + i * e.SchrittV)).ToList();
            var davor = new List<int>();
            int u0 = -1, plaetze = 0;
            for (int tiefe = 10_000; tiefe <= 260_000; tiefe += 250)
            {
                var teile = Inhalt.Teile(art, 120_000, tiefe);
                var reihen = Reihen(teile);
                Soll(reihen.Count >= davor.Count && davor.SequenceEqual(reihen.Take(davor.Count)), $"{art} mit {tiefe} mm Tiefe: Reihen sind gesprungen");
                Soll(teile.Bloecke.All(b => b.V0 + b.Reihen * teile.SchrittV <= tiefe) && teile.Gassen.All(g => g.V0 >= 0 && g.V1 <= tiefe), $"{art} mit {tiefe} mm Tiefe: etwas ragt hinaus");
                // Jede Reihe liegt höchstens drei Reihen von einer Gasse des Lagers entfernt
                if (art == Rechteckart.Containerlager)
                    Soll(reihen.All(v => teile.Gassen.Any(g => (v >= g.V1 ? v - g.V1 : g.V0 - v - teile.PlatzV) < Inhalt.ReihenJeSeite * teile.SchrittV)), $"Lager mit {tiefe} mm Tiefe: eine Reihe ist von keiner Gasse aus erreichbar");
                davor = reihen;
            }
            for (int laenge = 5_000; laenge <= 300_000; laenge += 250)
            {
                var teile = Inhalt.Teile(art, laenge, 60_000);
                if (teile.Plaetze == 0) continue;
                Soll(u0 < 0 || (teile.U0 == u0 && teile.Plaetze >= plaetze), $"{art} mit {laenge} mm Länge: Plätze sind gesprungen");
                Soll(teile.U0 + teile.Plaetze * teile.SchrittU - (teile.SchrittU - teile.PlatzU) <= laenge, $"{art} mit {laenge} mm Länge: ein Platz ragt hinaus");
                u0 = teile.U0;
                plaetze = teile.Plaetze;
            }
        }
        Console.WriteLine($"szenen: Leons vier Szenen nachgerechnet, Lager beim Größerziehen geprüft, {kueste}, {_fehler} Fehler");
        return _fehler;
    }
}
