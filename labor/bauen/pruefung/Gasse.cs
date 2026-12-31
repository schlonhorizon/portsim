using System;
using System.Collections.Generic;
using System.Linq;

namespace Portsim.Labor.Bauen.Pruefung;

/// <summary>
/// Die Straße durch die Lagergasse (Auftrag O, Teil 4): Wird eine gerade Straße der Länge nach durch eine Gasse gezogen, ist die Gasse die Straße.
/// Gebaut wird nur davor und dahinter, beide Teile enden genau an den Enden der Gasse, im Lager liegt keine neue Straße,
/// das Lager bleibt dasselbe, und Rückgängig stellt den Zustand davor wieder her.
/// </summary>
internal static class Gasse
{
    public static int Laufe(int faelle, int start)
    {
        int fehler = 0, gebaut = 0, abgelehnt = 0, vomEnde = 0;
        var karte = new Karte();
        var z = new Zufall((ulong)start * 104_729);
        for (int fall = 0; fall < faelle && fehler < 20; fall++)
        {
            void Fehler(string was) { fehler++; Console.WriteLine($"FEHLER Gasse, Fall {fall}: {was}"); }
            var bau = new Bau(karte);
            P mitte = new(z.Von(400_000, karte.Breite - 400_000), z.Von(karte.Hoehe / 2 + 150_000, karte.Hoehe - 300_000));
            var richtung = new P(z.Von(-1000, 1000), z.Von(-1000, 1000));
            if (richtung == default) richtung = new P(1000, 0);
            if (!bau.Gib(Befehl.Rechteck(Rechteckart.Containerlager, mitte, richtung, z.Von(30_000, 160_000), z.Von(20_000, 110_000))).Geht) { abgelehnt++; continue; }
            var lager = bau.Jetzt.Rechtecke.Values.First();
            var tore = Inhalt.Tore(lager);
            if (tore.Count < 2) { abgelehnt++; continue; }
            int gasse = z.Bis(tore.Count / 2) * 2;
            Tor a = tore[gasse], b = tore[gasse + 1];
            P laengs = (b.Ort - a.Ort).Auf(1_000), quer = laengs.Links;
            // Von vor dem Lager bis dahinter, bis zu 1 m neben der Mitte der Gasse, mindestens 10 m davor: Näher rastet das Ende ohnehin auf die Einfahrt. Jeder vierte Zug beginnt genau am Ende der Gasse
            bool amTor = z.Jeder(4);
            P von = amTor ? a.Ort : a.Ort - laengs.Auf(z.Von(10_000, 60_000)) + quer.Bruch(z.Von(-1000, 1000), 1000);
            P nach = b.Ort + laengs.Auf(z.Von(10_000, 60_000)) + quer.Bruch(z.Von(-1000, 1000), 1000);
            if (z.Jeder(2) && !amTor) (von, nach) = (nach, von);
            var davor = bau.Jetzt;
            var plan = bau.Gib(Befehl.Strasse((Strassentyp)z.Von(1, 3), Bogen.Strecke(von, nach)));
            if (!plan.Geht) { abgelehnt++; continue; }
            gebaut++;
            if (amTor) vomEnde++;
            var jetzt = bau.Jetzt;
            var neue = jetzt.Stuecke.Values.ToList();
            if (neue.Count != (amTor ? 1 : 2)) Fehler($"{neue.Count} neue Stücke statt {(amTor ? 1 : 2)}");
            if (!ReferenceEquals(jetzt.Rechtecke[lager.Id], lager)) Fehler("das Lager ist nicht mehr dasselbe");
            foreach (var s in neue)
            {
                P p0 = jetzt.Knoten[s.Von].Ort, p1 = jetzt.Knoten[s.Nach].Ort;
                if (Math.Min(Math.Min(p0.Bis(a.Ort), p1.Bis(a.Ort)), Math.Min(p0.Bis(b.Ort), p1.Bis(b.Ort))) > Inhalt.Torfang) Fehler($"Stück {s.Id} endet nicht an einem Ende der Gasse");
                // Kein Punkt der neuen Straße liegt im Lager
                foreach (P p in Inhalt.Linie(s, jetzt))
                    if (Zahl.Enthaelt(lager.Ecken, p) && Zahl.AbstandZumRand(lager.Ecken, p) > 200) { Fehler($"Stück {s.Id} liegt im Lager"); break; }
            }
            // Beide Enden der Gasse sind angeschlossen, außer der Zug begann an einem von ihnen: Dann ist es dieses und das andere
            foreach (var tor in new[] { a, b })
                if (!jetzt.Knoten.Values.Any(k => k.Ort.Bis(tor.Ort) <= Inhalt.Torfang)) Fehler("an einem Ende der Gasse liegt kein Knoten");
            bau.Gib(Befehl.Zurueck());
            if (!ReferenceEquals(bau.Jetzt, davor) && (bau.Jetzt.Stuecke.Count != 0 || bau.Jetzt.Knoten.Count != 0)) Fehler("Rückgängig stellt den Zustand davor nicht wieder her");
        }
        Console.WriteLine($"gasse: {faelle} Lager, {gebaut} mal eine Straße der Länge nach durch die Gasse gezogen (davon {vomEnde} mal vom Ende der Gasse aus), {abgelehnt} abgelehnt, {fehler} Fehler");
        if (gebaut < faelle / 3) { Console.WriteLine("FEHLER Gasse: zu wenige Fälle gebaut, die Prüfung sagt nichts"); fehler++; }
        return fehler;
    }
}
