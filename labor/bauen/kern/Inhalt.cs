using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Portsim.Labor.Bauen;

/// <summary>Ein gerades Stück einer Kaimauer. Land zeigt von der Kante zum Land und ist 1.000.000 lang.</summary>
public readonly record struct Abschnitt(int Kai, int Nr, string Name, P Von, P Nach, int Laenge, P Land)
{
    public bool Schiff => Laenge + 5 >= Mass.Schiffskante;
    public P Bei(int stelle) => Von + (Nach - Von).Bruch(stelle, Math.Max(1, Laenge));
}

/// <summary>Ein Streifen quer durch ein Rechteck, von V0 bis V1 der Tiefe.</summary>
public readonly record struct Streifen(int V0, int V1);

/// <summary>Reihen eines Lagers oder Parkplatzes, die zusammen an einer Gasse liegen.</summary>
public readonly record struct Block(string Name, int V0, int Reihen);

/// <summary>
/// Was in einem Rechteck liegt. Es folgt allein aus Art, Länge und Tiefe, nie aus der Umgebung, und alles liegt innerhalb der Umrisse.
/// Maße in mm ab der Ecke: u entlang der Länge, v entlang der Tiefe.
/// </summary>
public sealed class Einteilung
{
    public IReadOnlyList<Block> Bloecke { get; init; } = [];
    public IReadOnlyList<Streifen> Gassen { get; init; } = [];
    /// <summary>Plätze je Reihe und wo der erste beginnt.</summary>
    public int Plaetze { get; init; }
    public int U0 { get; init; }
    public int PlatzU { get; init; }
    public int PlatzV { get; init; }
    public int SchrittU { get; init; }
    public int SchrittV { get; init; }
    public int Reihen { get; init; }
    /// <summary>Leer, wenn alles passt. Sonst steht hier, was fehlt.</summary>
    public string Mangel { get; init; } = "";
    public string Kurz { get; init; } = "";
}

/// <summary>Alles, was sich aus einem Bauwerk allein ableiten lässt.</summary>
public static class Inhalt
{
    public const int ContainerLang = 12_192, ContainerBreit = 2_438, Gasse = 14_000, Lagerrand = 500;
    public const int ParkLang = 17_000, ParkBreit = 4_000;
    public const int Haldenwand = 600, Ladezone = 10_000;

    // ------------------------------------------------------------------ Kaimauer

    public static Abschnitt[] Abschnitte(Kai kai)
    {
        var liste = new Abschnitt[kai.Punkte.Length - 1];
        for (int i = 0; i < liste.Length; i++)
        {
            P a = kai.Punkte[i], b = kai.Punkte[i + 1];
            P land = (kai.LandLinks ? (b - a).Links : -(b - a).Links).Auf(Rechteck.Eins);
            liste[i] = new Abschnitt(kai.Id, i, $"{kai.Nummer}{Buchstabe(i)}", a, b, a.Bis(b), land);
        }
        return liste;
    }

    public static string Buchstabe(int nr) => nr < 26 ? ((char)('a' + nr)).ToString() : $"{(char)('a' + nr / 26 - 1)}{(char)('a' + nr % 26)}";

    /// <summary>Die Standfläche eines Krans, gegen den Uhrzeigersinn.</summary>
    public static P[] Kranflaeche(Abschnitt a, int stelle)
    {
        P laengs = (a.Nach - a.Von).Auf(Kran.Breite / 2), mitte = a.Bei(stelle);
        P vorn = a.Land.Bruch(Kran.VonDerKante, Rechteck.Eins), hinten = a.Land.Bruch(Kran.VonDerKante + Kran.Tiefe, Rechteck.Eins);
        return Zahl.GegenUhr([mitte - laengs + vorn, mitte + laengs + vorn, mitte + laengs + hinten, mitte - laengs + hinten]);
    }

    public static P Kranmitte(Abschnitt a, int stelle) => a.Bei(stelle) + a.Land.Bruch(Kran.VonDerKante + Kran.Tiefe / 2, Rechteck.Eins);

    // ------------------------------------------------------------------ Straße

    private static readonly ConditionalWeakTable<Stueck, P[]> Linien = new();

    /// <summary>Die Mittellinie eines Stücks als Folge von Punkten, vom Knoten Von bis zum Knoten Nach.</summary>
    public static P[] Linie(Stueck s, Zustand z)
    {
        if (Linien.TryGetValue(s, out var fertig)) return fertig;
        P von = z.Knoten[s.Von].Ort, nach = z.Knoten[s.Nach].Ort;
        P[] linie;
        if (s.Form.Gerade) linie = [von, nach];
        else
        {
            int n = Schritte(s);
            linie = new P[n + 1];
            for (int i = 1; i < n; i++) linie[i] = s.Form.Bei(s.T0 + (int)((long)(s.T1 - s.T0) * i / n));
            linie[0] = von;
            linie[n] = nach;
        }
        Linien.Add(s, linie);
        return linie;
    }

    public static int Schritte(Stueck s) => s.Form.Gerade ? 1 : Math.Clamp(s.Form.Ausschnitt(s.T0, s.T1).Laenge / 1_500, 4, 256);

    /// <summary>Wo auf der eigenen Linie der Punkt i der Mittellinie liegt.</summary>
    public static int T(Stueck s, int i) => s.T0 + (int)((long)(s.T1 - s.T0) * i / Schritte(s));

    public static int Laenge(Stueck s, Zustand z)
    {
        var l = Linie(s, z);
        long summe = 0;
        for (int i = 0; i + 1 < l.Length; i++) summe += l[i].Bis(l[i + 1]);
        return (int)summe;
    }

    /// <summary>Nächster Punkt der Mittellinie. t ist die Stelle auf der eigenen Linie des Stücks.</summary>
    public static P Naechster(Stueck s, Zustand z, P p, out int t, out int abstand)
    {
        var l = Linie(s, z);
        P bester = l[0];
        abstand = int.MaxValue;
        t = s.T0;
        for (int i = 0; i + 1 < l.Length; i++)
        {
            P q = Zahl.AufStrecke(l[i], l[i + 1], p, out int anteil);
            int d = q.Bis(p);
            if (d >= abstand) continue;
            abstand = d;
            bester = q;
            int t0 = T(s, i), t1 = T(s, i + 1);
            t = t0 + (int)((long)(t1 - t0) * anteil / 65536);
        }
        return bester;
    }

    /// <summary>Richtung, in der das Stück den Knoten verlässt, 100 m lang.</summary>
    public static P Weg(Stueck s, int knoten)
    {
        P r = s.Von == knoten ? s.Form.Richtung(s.T0) : -s.Form.Richtung(s.T1);
        return r.Auf(100_000);
    }

    // ------------------------------------------------------------------ Körper: was nicht ineinander stehen kann

    /// <summary>Die festen Umrisse eines Bauwerks als konvexe Teile. Kaimauern und Terminals haben keine, auf ihnen wird gebaut.</summary>
    public static List<P[]> Koerper(Zustand z, IWerk werk)
    {
        var teile = new List<P[]>();
        switch (werk)
        {
            case Rechteck r:
                teile.Add(Zahl.GegenUhr(r.Ecken));
                break;
            case Kran k when z.Kais.TryGetValue(k.Kai, out var kai) && k.Abschnitt < kai.Punkte.Length - 1:
                teile.Add(Kranflaeche(Abschnitte(kai)[k.Abschnitt], k.Stelle));
                break;
            case Stueck s:
                var l = Linie(s, z);
                for (int i = 0; i + 1 < l.Length; i++)
                {
                    if (l[i] == l[i + 1]) continue;
                    P quer = (l[i + 1] - l[i]).Links.Auf(s.Halbe);
                    teile.Add([l[i] - quer, l[i + 1] - quer, l[i + 1] + quer, l[i] + quer]);
                }
                break;
        }
        return teile;
    }

    // ------------------------------------------------------------------ Rechtecke

    private static readonly ConditionalWeakTable<Rechteck, Einteilung> Einteilungen = new();

    public static Einteilung Teile(Rechteck r)
    {
        if (Einteilungen.TryGetValue(r, out var fertig)) return fertig;
        var neu = Teile(r.Art, r.Laenge, r.Tiefe);
        Einteilungen.Add(r, neu);
        return neu;
    }

    public static Einteilung Teile(Rechteckart art, int laenge, int tiefe) => art switch
    {
        Rechteckart.Containerlager => Lager(laenge, tiefe),
        Rechteckart.Parkplatz => Parkplatz(laenge, tiefe),
        _ => Halde(laenge, tiefe),
    };

    /// <summary>Millimeter als Meter mit einer Stelle hinter dem Komma, wie man es auf Deutsch schreibt.</summary>
    public static string Meter(long mm)
    {
        long zehntel = Zahl.Teile(Math.Abs(mm), 100);
        return (mm < 0 ? "-" : "") + (zehntel / 10) + (zehntel % 10 != 0 ? "," + zehntel % 10 : "");
    }

    /// <summary>Reihen, die ein Reach Stacker von einer Gasse aus erreicht (R21, Abschnitt 4, und R02).</summary>
    public const int ReihenJeSeite = 3;

    /// <summary>
    /// Reihen von 40-Fuß-Plätzen parallel zur Vorderkante. Der Aufbau ist immer gleich und beginnt an der Vorderkante:
    /// Gasse, drei Reihen, drei Reihen, Gasse, drei Reihen und so weiter. Jede Reihe steht höchstens drei Reihen von einer Gasse entfernt.
    /// Wird das Lager tiefer oder länger, kommt hinten etwas dazu. Was steht, bleibt stehen (R21, Abschnitt 4).
    /// </summary>
    private static Einteilung Lager(int laenge, int tiefe)
    {
        const int schrittU = ContainerLang + 400, schrittV = ContainerBreit + 300;
        int plaetze = Math.Max(0, (laenge - 2 * Lagerrand + 400) / schrittU);
        int v = Lagerrand, ende = tiefe - Lagerrand, reihen = 0;
        var bloecke = new List<Block>();
        var gassen = new List<Streifen>();
        if (ende - v >= Gasse + ContainerBreit && plaetze > 0)
        {
            gassen.Add(new Streifen(v, v + Gasse));
            v += Gasse;
            while (true)
            {
                // Vorn drei Reihen an der Gasse davor. Mehr nur, wenn dahinter noch eine Gasse Platz hat
                int vorn = Math.Min(ReihenJeSeite, (ende - v + 300) / schrittV), hinten = 0;
                if (vorn == 0) break;
                if (vorn == ReihenJeSeite)
                    for (hinten = ReihenJeSeite; hinten > 0 && v + (vorn + hinten) * schrittV + Gasse > ende; hinten--) { }
                bloecke.Add(new Block(Buchstabe(bloecke.Count).ToUpperInvariant(), v, vorn + hinten));
                reihen += vorn + hinten;
                v += (vorn + hinten) * schrittV;
                if (hinten == 0) break;
                gassen.Add(new Streifen(v, v + Gasse));
                v += Gasse;
                // Der nächste Block beginnt erst, wenn dieser voll ist. Sonst müsste er später nach hinten rücken
                if (hinten < ReihenJeSeite) break;
            }
        }
        if (reihen == 0)
        {
            int fehltTiefe = 2 * Lagerrand + Gasse + ContainerBreit - tiefe, fehltLaenge = 2 * Lagerrand + ContainerLang - laenge;
            string was = fehltTiefe > 0 ? $"Zu schmal für eine Reihe mit Gasse: Es fehlen {Meter(fehltTiefe)} m Tiefe." : $"Zu kurz für einen Container: Es fehlen {Meter(fehltLaenge)} m Länge.";
            return new Einteilung { Mangel = was, Kurz = "kein Platz für Container" };
        }
        return new Einteilung
        {
            Bloecke = bloecke, Gassen = gassen, Plaetze = plaetze, Reihen = reihen,
            U0 = Lagerrand, PlatzU = ContainerLang, PlatzV = ContainerBreit, SchrittU = schrittU, SchrittV = schrittV,
            Kurz = $"{bloecke.Count} {(bloecke.Count == 1 ? "Block" : "Blöcke")} · {reihen * plaetze} {(reihen * plaetze == 1 ? "Platz" : "Plätze")}",
        };
    }

    /// <summary>
    /// Stellplätze für Zugmaschinen mit Auflieger, quer zur Gasse. Derselbe feste Aufbau ab der Vorderkante:
    /// Gasse, Reihe, Reihe, Gasse, Reihe, Reihe. Jede Reihe liegt an einer Gasse.
    /// </summary>
    private static Einteilung Parkplatz(int laenge, int tiefe)
    {
        int plaetze = Math.Max(0, (laenge - 2 * Lagerrand) / ParkBreit);
        int v = Lagerrand, ende = tiefe - Lagerrand;
        var bloecke = new List<Block>();
        var gassen = new List<Streifen>();
        if (ende - v >= Gasse + ParkLang && plaetze > 0)
        {
            gassen.Add(new Streifen(v, v + Gasse));
            v += Gasse;
            while (ende - v >= ParkLang)
            {
                bloecke.Add(new Block($"P{bloecke.Count + 1}", v, 1));
                v += ParkLang;
                // Die nächste Reihe braucht eine eigene Gasse dahinter
                if (ende - v < ParkLang + Gasse) break;
                bloecke.Add(new Block($"P{bloecke.Count + 1}", v, 1));
                v += ParkLang;
                gassen.Add(new Streifen(v, v + Gasse));
                v += Gasse;
            }
        }
        if (bloecke.Count == 0)
        {
            int fehltTiefe = 2 * Lagerrand + Gasse + ParkLang - tiefe, fehltLaenge = 2 * Lagerrand + ParkBreit - laenge;
            string was = fehltTiefe > 0 ? $"Zu schmal für eine Reihe Stellplätze mit Gasse: Es fehlen {Meter(fehltTiefe)} m Tiefe." : $"Zu kurz für einen Stellplatz: Es fehlen {Meter(fehltLaenge)} m Länge.";
            return new Einteilung { Mangel = was, Kurz = "kein Platz für Stellplätze" };
        }
        return new Einteilung
        {
            Bloecke = bloecke, Gassen = gassen, Plaetze = plaetze, Reihen = bloecke.Count,
            U0 = Lagerrand, PlatzU = ParkBreit, PlatzV = ParkLang, SchrittU = ParkBreit, SchrittV = ParkLang,
            Kurz = $"{bloecke.Count * plaetze} Stellplätze in {bloecke.Count} {(bloecke.Count == 1 ? "Reihe" : "Reihen")}",
        };
    }

    /// <summary>Eine Schüttfläche mit Stützwand an drei Seiten. Vorn, innerhalb der Umrisse, bleibt die Ladezone für den Radlader frei.</summary>
    private static Einteilung Halde(int laenge, int tiefe)
    {
        int fehltTiefe = Ladezone + 6_000 - tiefe, fehltLaenge = 10_000 - laenge;
        if (fehltTiefe > 0 || fehltLaenge > 0)
        {
            string was = fehltTiefe > 0 ? $"Zu schmal für Schüttfläche und Ladezone: Es fehlen {Meter(fehltTiefe)} m Tiefe." : $"Zu kurz für eine Schüttfläche: Es fehlen {Meter(fehltLaenge)} m Länge.";
            return new Einteilung { Mangel = was, Kurz = "kein Platz zum Schütten" };
        }
        long flaeche = (long)(laenge - 2 * Haldenwand) * (tiefe - Ladezone - Haldenwand) / 1_000_000;
        return new Einteilung
        {
            Gassen = [new Streifen(0, Ladezone)], Bloecke = [new Block("", Ladezone, 1)],
            Kurz = $"{flaeche:N0} m² Schüttfläche, {Meter(Ladezone)} m Ladezone".Replace(',', '.'),
        };
    }
}
