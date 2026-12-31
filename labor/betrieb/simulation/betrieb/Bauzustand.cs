using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

// ============================================================================================
// Die Schnittstelle zum Bauen. Mehr als diese Datei muss das Baulabor vom Betrieb nicht kennen.
//
//   Bauen  -> Betrieb:  Gelaende (Fläche, Wasser und Zaun) und je Bauwerk ein Bauteil
//   Betrieb -> Bauen:   Muster (Gassen, Reihen, Stellplätze, Halteplätze, Anschlüsse) für denselben Umriss
//
// Maße in Millimetern, Winkel in 65.536 Teilen je Drehung. Das Baulabor rechnet Richtungen als Pfeil mit Länge 1.000.000,
// Umrechnung: Zahl.Winkel(rx, ry).
// ============================================================================================

/// <summary>Was der Betrieb unterscheiden muss. Alles andere ist für ihn ein Gebäude, das im Weg steht.</summary>
public enum Teilart { Gebaeude, Strasse, Zufahrt, StaplerLager, PortalLager, Halde, Containerkran, Greiferkran, Parkplatz }

/// <summary>Ein Bauwerk, wie das Bauen es liefert.</summary>
/// <param name="Nr">Bleibt für immer. Linien und Befehle meinen diese Nummer, auch nach dem Umrüsten.</param>
/// <param name="X">Mitte des Umrisses. Beim Kran die Stelle an der Kaikante, bei der Zufahrt die Stelle im Zaun.</param>
/// <param name="Richtung">Längs des Umrisses. Links davon, bei Richtung 0 also oben, liegt die Landseite: Lkw-Plätze, Ladeplatz der Halde.
/// Bei der Zufahrt zeigt sie auf die Fläche.</param>
/// <param name="Wert">Kran: Reichweite. Parkplatz: Fahrzeugart. Lager: 1, wenn es Strom für Kühlcontainer hat. Straße: 1, wenn sie öffentlich ist.</param>
public sealed record Bauteil(int Nr, Teilart Art, string Name, int X, int Y, int Richtung, int Laenge, int Tiefe, int Wert)
{
    public bool Kran => Art is Teilart.Containerkran or Teilart.Greiferkran;
    public bool Containerlager => Art is Teilart.StaplerLager or Teilart.PortalLager;
}

/// <summary>Die Terminalfläche: x läuft am Kai entlang, y vom Wasser ins Land. Rand sind Wasser und Zaun, mit Lücken an den Zufahrten.</summary>
public sealed record Gelaende(string Name, int Breite, int Hoehe, Rechteck[] Rand)
{
    /// <summary>Kai unten, Zaun an den anderen Seiten, Lücken im oberen Zaun.</summary>
    public static Gelaende MitKaiUnten(string name, int breite, int hoehe, params int[] zufahrten)
    {
        var r = new List<Rechteck>();
        const int weit = Flaeche.Rand + 10_000;
        r.Add(Rechteck.Von(-weit, -weit, breite + weit, 0, "Wasser"));
        r.Add(Rechteck.Von(-weit, 0, 0, hoehe, "Zaun"));
        r.Add(Rechteck.Von(breite, 0, breite + weit, hoehe, "Zaun"));
        int ab = -weit;
        foreach (int x in zufahrten) { r.Add(Rechteck.Von(ab, hoehe, x - Muster.Zufahrtbreite / 2, hoehe + weit, "Zaun")); ab = x + Muster.Zufahrtbreite / 2; }
        r.Add(Rechteck.Von(ab, hoehe, breite + weit, hoehe + weit, "Zaun"));
        return new Gelaende(name, breite, hoehe, [.. r]);
    }
}

/// <summary>
/// Füllt einen Umriss mit dem, was der Betrieb darin braucht. Derselbe Umriss kann jedes Lagersystem aufnehmen, deshalb lässt sich ein Lager ersetzen,
/// ohne dass sich Umriss oder Name ändern.
/// </summary>
public static class Muster
{
    /// <summary>40-Fuß-Container 12,192 × 2,438 m mit 40 cm Abstand längs (wie im Baulabor). Reihenabstand der Portalhubwagen 4 m (R24).</summary>
    public const int Bucht = 12_600, Reihe = 4000, StapelReihe = 2738;
    /// <summary>Tiefe des Ladeplatzes vor einer Halde und Breite einer Ladestelle. Ergibt sich aus dem Wendekreis des Radladers.</summary>
    public const int Ladeplatz = 29_000, Ladestelle = 26_000;
    public const int Schraegplatz = 6000, Heimtiefe = 12_400, Zufahrtbreite = 14_000;
    public const int ReihenJeSeite = 3;
    /// <summary>Schmaler geht eine Gasse nicht, solange darin ein Lkw hält und ein Reach Stacker arbeitet (Auftrag H: 16,3 m reichen nicht).</summary>
    public const int GasseMin = 20_000, GasseMax = 27_000;
    private const int Rand = ReihenJeSeite * StapelReihe + 186;

    public static int Heimabstand(int art) => art switch { Fahrzeugart.Stapler => 7500, Fahrzeugart.Portal => 6500, _ => 5000 };

    public readonly record struct Gassen(int Anzahl, int Breite, int[] Stapel, int[] Plaetze, int BuchtenJePlatz);

    /// <summary>Reach-Stacker-Lager: am Rand drei Reihen, dazwischen Gassen und doppelte Stapel. Null Gassen heißt: Der Umriss ist zu klein.</summary>
    public static Gassen Stapler(int laenge, int tiefe)
    {
        int n = tiefe / (GasseMin + 2 * Rand), mund = laenge / 2 - 3000;
        if (n == 0 || mund < 24_000) return new(0, 0, [], [], 0);
        int gasse = Math.Min(GasseMax, tiefe / n - 2 * Rand);
        var stapel = new int[n + 1];
        for (int i = 0; i <= n; i++) stapel[i] = i == 0 || i == n ? Rand : 2 * Rand;
        int weit = 2 * Math.Max(0, mund - 20_000), anzahl = 1 + weit / 28_000;
        var plaetze = new int[anzahl];
        for (int i = 0; i < anzahl; i++) plaetze[i] = anzahl == 1 ? 0 : -weit / 2 + weit / (anzahl - 1) * i;
        return new(n, gasse, stapel, plaetze, Math.Max(1, 2 * mund / Bucht / anzahl));
    }

    /// <summary>Portalhubwagen-Lager: Reihen, Buchten je Reihe, feste Lkw-Plätze.</summary>
    public static (int Reihen, int Buchten, int Uebergaben) Portal(int laenge, int tiefe)
    {
        int reihen = Math.Min(16, (tiefe - 38_000) / Reihe), buchten = Math.Min(12, (laenge - 14_000) / Bucht);
        return reihen < 2 || buchten < 2 ? (0, 0, 0) : (reihen, buchten, Math.Clamp((laenge - 20_000) / 22_000, 2, 6));
    }

    public static int Ladestellen(int laenge) => Math.Max(0, (laenge - 40_000) / Ladestelle + 1);

    /// <summary>Umriss eines Bauteils, ohne es aufzustellen.</summary>
    public static string? Mangel(Bauteil b) => b.Art switch
    {
        Teilart.StaplerLager when Stapler(b.Laenge, b.Tiefe).Anzahl == 0 => "Zu klein: mindestens 54 × 37 m",
        Teilart.PortalLager when Portal(b.Laenge, b.Tiefe).Reihen == 0 => "Zu klein: mindestens 40 × 46 m",
        Teilart.Halde when b.Laenge < 40_000 || b.Tiefe < Ladeplatz + 10_000 => "Zu klein: mindestens 40 × 39 m",
        Teilart.Parkplatz when b.Wert is Fahrzeugart.Kipper or < 0 or >= Fahrzeugart.Anzahl => "Diese Fahrzeugart gibt es nicht",
        _ => null,
    };

    /// <summary>Macht aus dem Bauteil ein Bauwerk mit Hindernissen, Halteplätzen und Toren.</summary>
    public static Bauwerk Stelle(Bauteil b, int werk, Func<int> platz)
    {
        switch (b.Art)
        {
            case Teilart.StaplerLager:
                var g = Stapler(b.Laenge, b.Tiefe);
                return Bauwerk.Lager(werk, platz, b.X, b.Y, b.Richtung, b.Laenge, g.Stapel, g.Breite, g.Plaetze);
            case Teilart.PortalLager:
                var (reihen, buchten, uebergaben) = Portal(b.Laenge, b.Tiefe);
                return Bauwerk.Portallager(werk, platz, b.X, b.Y, b.Richtung, b.Laenge, b.Tiefe, reihen, buchten, uebergaben);
            case Teilart.Halde: return Bauwerk.Halde(werk, platz, b.X, b.Y, b.Richtung, b.Laenge, b.Tiefe, Ladestellen(b.Laenge));
            case Teilart.Containerkran: return Bauwerk.Kran(werk, platz, b.X, b.Y, b.Richtung, false);
            case Teilart.Greiferkran: return Bauwerk.Kran(werk, platz, b.X, b.Y, b.Richtung, true);
            case Teilart.Zufahrt: return Bauwerk.Zufahrt(werk, platz, b.X, b.Y, b.Richtung, Zufahrtbreite / 2);
            case Teilart.Parkplatz when b.Wert is Fahrzeugart.Zug or Fahrzeugart.Lkw:
                return Bauwerk.Parkplatz(werk, platz, b.X, b.Y, b.Richtung, Stellplaetze(b), b.Wert == Fahrzeugart.Zug ? 1 << Fahrzeugart.Zug : 1 << Fahrzeugart.Lkw | 1 << Fahrzeugart.Kipper);
            case Teilart.Parkplatz: return Bauwerk.Heime(werk, platz, b.X, b.Y, b.Richtung, Stellplaetze(b), b.Wert);
            case Teilart.Strasse: return Bauwerk.Hindernis(werk, new Rechteck(b.X, b.Y, b.Richtung, b.Laenge / 2, b.Tiefe / 2, "Straße", b.Wert == 1 ? Flaeche.NurStrasse : 7));
            default: return Bauwerk.Hindernis(werk, new Rechteck(b.X, b.Y, b.Richtung, b.Laenge / 2, b.Tiefe / 2, b.Name));
        }
    }

    public static int Stellplaetze(Bauteil b) => b.Wert is Fahrzeugart.Zug or Fahrzeugart.Lkw ? Math.Max(1, (b.Laenge - 13_000) / Schraegplatz + 1) : Math.Max(1, b.Laenge / Heimabstand(b.Wert));
    /// <summary>Umriss eines Parkplatzes mit so vielen Stellplätzen.</summary>
    public static (int Laenge, int Tiefe) Parkumriss(int art, int anzahl) => art is Fahrzeugart.Zug or Fahrzeugart.Lkw ? (13_000 + (anzahl - 1) * Schraegplatz, 16_500) : (anzahl * Heimabstand(art), Heimtiefe);
}
