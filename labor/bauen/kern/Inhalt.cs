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
public readonly record struct Block(string Name, int V0, int Reihen)
{
    /// <summary>Beim Parkplatz: Die Reihe ist nach hinten offen (+1) oder nach vorn (-1). Dort liegt die Fahrgasse.</summary>
    public int Offen { get; init; }
}

/// <summary>Maße eines Stellplatzes je Zweck: Länge, Breite, die Gasse davor und die Breite einer Einfahrt.</summary>
public readonly record struct Stellmass(int Lang, int Breit, int Gasse, int Tor);

/// <summary>
/// Was auf einem Parkstreifen oder einer Abstellfläche liegt. Es folgt allein aus dem Bauwerk selbst.
/// </summary>
public sealed class Stellbild
{
    /// <summary>Der Umriss, gegen den Uhrzeigersinn.</summary>
    public P[] Umriss { get; init; } = [];
    /// <summary>Derselbe Umriss in konvexen Teilen.</summary>
    public IReadOnlyList<P[]> Teile { get; init; } = [];
    /// <summary>Jeder Stellplatz mit seinen vier Ecken. Die ersten beiden liegen an der offenen Seite.</summary>
    public IReadOnlyList<P[]> Plaetze { get; init; } = [];
    /// <summary>Die Linien am Boden.</summary>
    public IReadOnlyList<P[]> Linien { get; init; } = [];
    /// <summary>Fahrgassen innerhalb einer Abstellfläche.</summary>
    public IReadOnlyList<P[]> Gassen { get; init; } = [];
    /// <summary>Wo der Zweck am Boden steht: Mitte, Leserichtung (1.000.000 lang) und Höhe der Buchstaben.</summary>
    public IReadOnlyList<(P Ort, P Richtung, int Hoehe)> Schrift { get; init; } = [];
    public Rahmen Rahmen { get; init; }
    public string Mangel { get; init; } = "";
    public string Kurz { get; init; } = "";
}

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
    /// <summary>Beim großen Parkplatz: die Breite der Umfahrt am Rand. Von ihr gehen die Einfahrten ab.</summary>
    public int Ring { get; init; }
    /// <summary>Leer, wenn alles passt. Sonst steht hier, was fehlt.</summary>
    public string Mangel { get; init; } = "";
    public string Kurz { get; init; } = "";
}

/// <summary>Alles, was sich aus einem Bauwerk allein ableiten lässt.</summary>
public static class Inhalt
{
    public const int ContainerLang = 12_192, ContainerBreit = 2_438, Gasse = 14_000, Lagerrand = 500;
    /// <summary>Ein Knoten liegt an einer Einfahrt, wenn er höchstens so weit von ihrer Mitte entfernt ist.</summary>
    public const int Torfang = 100;
    /// <summary>Platz zwischen einem Parkstreifen und der Fahrbahn daneben.</summary>
    public const int Streifenluft = 150;

    /// <summary>
    /// Stellplätze je Zweck. Zugmaschine mit Auflieger 17 × 4 m und Sattelzug 18,5 × 3,5 m an 14 m Gasse (R19, Maße der Fahrzeuge),
    /// Auto 5 × 2,5 m an 6 m Gasse (übliches Maß, geschätzt).
    /// </summary>
    public static Stellmass Platz(Parkzweck zweck) => zweck switch
    {
        Parkzweck.Autos => new(5_000, 2_500, 6_000, 7_000),
        Parkzweck.Lkw => new(18_500, 3_500, 14_000, 10_000),
        _ => new(17_000, 4_000, 14_000, 10_000),
    };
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
            case Stellflaeche f:
                teile.AddRange(Teile(f).Teile);
                break;
            case Kran k when z.Kais.TryGetValue(k.Kai, out var kai) && k.Abschnitt < kai.Punkte.Length - 1:
                teile.Add(Kranflaeche(Abschnitte(kai)[k.Abschnitt], k.Stelle));
                break;
            case Stueck s:
                var l = Linie(s, z);
                // An einer Einfahrt endet die Fahrbahn etwas davor, der Belag dazwischen gehört zur Einfahrt
                int ab = Torkuerzung(z, s, true), bis = Torkuerzung(z, s, false);
                if (ab > 0 || bis > 0) l = Gekuerzt(l, ab, bis);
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
        var neu = Teile(r.Art, r.Laenge, r.Tiefe, r.Zweck);
        Einteilungen.Add(r, neu);
        return neu;
    }

    public static Einteilung Teile(Rechteckart art, int laenge, int tiefe, Parkzweck zweck = Parkzweck.Zugmaschinen) => art switch
    {
        Rechteckart.Containerlager => Lager(laenge, tiefe),
        Rechteckart.Parkplatz => Parkplatz(zweck, laenge, tiefe),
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
    /// Der große Parkplatz: außen herum eine Umfahrt, von der die Einfahrten abgehen, innen Reihen quer zur Länge.
    /// Ein fester Aufbau ab der Vorderkante: Umfahrt, Reihe, Reihe, Gasse, Reihe, Reihe, Gasse und so weiter.
    /// Jede Reihe ist zu einer Gasse oder zur Umfahrt hin offen. Wird der Platz tiefer oder länger, kommt hinten etwas dazu.
    /// </summary>
    private static Einteilung Parkplatz(Parkzweck zweck, int laenge, int tiefe)
    {
        var m = Platz(zweck);
        int ring = m.Gasse, plaetze = Math.Max(0, (laenge - 2 * ring) / m.Breit);
        int v = ring, ende = tiefe - ring;
        var bloecke = new List<Block>();
        var gassen = new List<Streifen>();
        if (plaetze > 0 && ende - v >= m.Lang)
        {
            bloecke.Add(new Block("P1", v, 1) { Offen = -1 });
            v += m.Lang;
            while (ende - v >= m.Lang)
            {
                // Rücken an Rücken mit der Reihe davor, offen nach hinten
                bloecke.Add(new Block($"P{bloecke.Count + 1}", v, 1) { Offen = 1 });
                v += m.Lang;
                if (ende - v < m.Gasse + m.Lang) break;
                gassen.Add(new Streifen(v, v + m.Gasse));
                v += m.Gasse;
                bloecke.Add(new Block($"P{bloecke.Count + 1}", v, 1) { Offen = -1 });
                v += m.Lang;
            }
        }
        if (bloecke.Count == 0)
        {
            int fehltTiefe = 2 * ring + m.Lang - tiefe, fehltLaenge = 2 * ring + m.Breit - laenge;
            string was = fehltTiefe > 0 ? $"Zu schmal für eine Reihe Stellplätze mit Umfahrt: Es fehlen {Meter(fehltTiefe)} m Tiefe." : $"Zu kurz für einen Stellplatz mit Umfahrt: Es fehlen {Meter(fehltLaenge)} m Länge.";
            return new Einteilung { Mangel = was, Kurz = "kein Platz für Stellplätze", Ring = ring };
        }
        int zahl = bloecke.Count * plaetze;
        return new Einteilung
        {
            Bloecke = bloecke, Gassen = gassen, Plaetze = plaetze, Reihen = bloecke.Count, Ring = ring,
            U0 = ring, PlatzU = m.Breit, PlatzV = m.Lang, SchrittU = m.Breit, SchrittV = m.Lang,
            Kurz = $"{zahl} {(zahl == 1 ? "Stellplatz" : "Stellplätze")} für {Stellflaeche.Name(zweck)} in {bloecke.Count} {(bloecke.Count == 1 ? "Reihe" : "Reihen")}",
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

    // ------------------------------------------------------------------ Einfahrten

    private static readonly ConditionalWeakTable<Rechteck, Tor[]> Torlisten = new();

    /// <summary>Wo eine Einfahrt am Rand des Rechtecks liegt und wohin sie zeigt.</summary>
    public static Tor Tor(Rechteck r, Einfahrt e, int breite)
    {
        P laengs = r.Richtung, quer = r.Richtung.Links;
        return (e.Seite & 3) switch
        {
            0 => new Tor(r.Id, r.Ort(e.Stelle, 0), -quer, breite),
            1 => new Tor(r.Id, r.Ort(r.Laenge, e.Stelle), laengs, breite),
            2 => new Tor(r.Id, r.Ort(r.Laenge - e.Stelle, r.Tiefe), quer, breite),
            _ => new Tor(r.Id, r.Ort(0, r.Tiefe - e.Stelle), -laengs, breite),
        };
    }

    /// <summary>
    /// Die Stellen, an denen eine Straße an dieses Bauwerk anschließt: beim Containerlager die beiden Enden jeder Gasse,
    /// beim großen Parkplatz die gesetzten Einfahrten. Parkstreifen und Abstellflächen haben keine, dort fährt man von der Straße oder der Fläche aus hinein.
    /// </summary>
    public static IReadOnlyList<Tor> Tore(IWerk werk)
    {
        if (werk is not Rechteck r || r.Art == Rechteckart.Halde) return [];
        if (Torlisten.TryGetValue(r, out var fertig)) return fertig;
        var liste = new List<Tor>();
        if (r.Art == Rechteckart.Containerlager)
            foreach (var g in Teile(r).Gassen)
            {
                liste.Add(new Tor(r.Id, r.Ort(0, (g.V0 + g.V1) / 2), -r.Richtung, g.V1 - g.V0));
                liste.Add(new Tor(r.Id, r.Ort(r.Laenge, (g.V0 + g.V1) / 2), r.Richtung, g.V1 - g.V0));
            }
        else
            foreach (var e in r.Einfahrten) liste.Add(Tor(r, e, Platz(r.Zweck).Tor));
        var neu = liste.ToArray();
        Torlisten.Add(r, neu);
        return neu;
    }

    /// <summary>Die Einfahrt, auf der dieser Punkt liegt, oder null.</summary>
    public static Tor? TorBei(Zustand z, P ort, int fang = Torfang)
    {
        Tor? beste = null;
        int weit = fang + 1;
        foreach (var r in z.Rechtecke.Values)
        {
            if (r.Art == Rechteckart.Halde || r.Mitte.Bis(ort) > (r.Laenge + r.Tiefe) / 2 + fang + 1_000) continue;
            foreach (var tor in Tore(r))
            {
                int d = tor.Ort.Bis(ort);
                if (d < weit) { weit = d; beste = tor; }
            }
        }
        return beste;
    }

    /// <summary>
    /// So weit vor einer Einfahrt endet die Fahrbahn. Von dort läuft der Belag bis an die Pfosten: bei schräger Ankunft weiter weg,
    /// damit die Ecke der Fahrbahn nicht im Bauwerk steckt. weg ist die Richtung, in der die Straße die Einfahrt verlässt.
    /// </summary>
    public static int Torschnitt(int halb, P weg, Tor tor)
    {
        P w = weg.Auf(1_000);
        long mit = Math.Max(200, w.Mal(tor.Hinaus) / Rechteck.Eins), quer = Math.Abs(w.Kreuz(tor.Hinaus)) / Rechteck.Eins;
        long schraeg = halb * quer / mit + 1_000, breiter = Math.Abs(tor.Breite / 2 - halb) * 12L / 10;
        return (int)Math.Max(3_000, Math.Max(schraeg, breiter));
    }

    /// <summary>
    /// Über diese Strecke vor einer Einfahrt gleicht die Straße ihre Breite an die Gasse an: lang genug, dass kein Trichter zu sehen ist.
    /// Je Meter Unterschied an einer Seite fünf Meter Weg, dazu acht Meter. Nie kürzer als der Schnitt, mit dem die Bauregeln rechnen.
    /// </summary>
    public static int Torlauf(int halb, P weg, Tor tor) =>
        Math.Max(Torschnitt(halb, weg, tor), 8_000 + 5 * Math.Abs(tor.Breite / 2 - halb));

    /// <summary>Liegt dieses Ende des Stücks an einer Einfahrt, dann die Länge, um die seine Fahrbahn dort kürzer ist. Sonst 0.</summary>
    public static int Torkuerzung(Zustand z, Stueck s, bool amAnfang)
    {
        if (s.Von == s.Nach || z.Rechtecke.Count == 0) return 0;
        int knoten = amAnfang ? s.Von : s.Nach;
        // Auch wenn später eine zweite Straße an derselben Einfahrt beginnt, bleibt die erste so kurz, wie sie gebaut wurde
        if (TorBei(z, z.Knoten[knoten].Ort) is not { } tor) return 0;
        // Nicht auf die Länge des Stücks begrenzt: Teilt später eine Querstraße das Stück, bleibt sein Körper vor der Einfahrt derselbe
        return Torschnitt(s.Halbe, Weg(s, knoten), tor);
    }

    private static P[] Gekuerzt(P[] linie, int vorn, int hinten)
    {
        var liste = new List<P>(linie);
        for (int seite = 0; seite < 2; seite++)
        {
            int rest = seite == 0 ? vorn : hinten;
            if (seite == 1) liste.Reverse();
            while (rest > 0 && liste.Count >= 2)
            {
                int lang = liste[0].Bis(liste[1]);
                if (lang > rest) { liste[0] = liste[0] + (liste[1] - liste[0]).Bruch(rest, lang); break; }
                rest -= lang;
                liste.RemoveAt(0);
            }
            if (seite == 1) liste.Reverse();
        }
        return [.. liste];
    }

    // ------------------------------------------------------------------ Parkstreifen und Abstellflächen

    private static readonly ConditionalWeakTable<Stellflaeche, Stellbild> Stellbilder = new();

    public static Stellbild Teile(Stellflaeche f)
    {
        if (Stellbilder.TryGetValue(f, out var fertig)) return fertig;
        var neu = f.Art == Stellart.Streifen ? Streifenbild(f.Zweck, f.Linie, f.Abstand) : Flaechenbild(f.Zweck, f.Punkte);
        Stellbilder.Add(f, neu);
        return neu;
    }

    /// <summary>Tiefe eines Parkstreifens und Länge eines Platzes entlang der Straße. Autos stehen quer, Lkw und Zugmaschinen hintereinander.</summary>
    public static (int Tiefe, int Entlang) Streifenmass(Parkzweck zweck)
    {
        var m = Platz(zweck);
        return zweck == Parkzweck.Autos ? (m.Lang, m.Breit) : (m.Breit, m.Lang + 3_000);
    }

    /// <summary>
    /// Stellplätze an einer Linie entlang, auch in der Kurve. Die Plätze zählen ab dem Anfang der Linie und sind an der engeren Seite genau so breit wie verlangt.
    /// </summary>
    public static Stellbild Streifenbild(Parkzweck zweck, Bogen linie, int abstand)
    {
        var (tiefe, entlang) = Streifenmass(zweck);
        int seite = abstand < 0 ? -1 : 1;
        int n = Math.Clamp(linie.Laenge / 500, 8, 2000);
        P[] vorn = new P[n + 1], hinten = new P[n + 1];
        long[] wegVorn = new long[n + 1], wegHinten = new long[n + 1];
        for (int i = 0; i <= n; i++)
        {
            int t = (int)((long)i * Bogen.Ganz / n);
            P ort = linie.Bei(t), quer = linie.Richtung(t).Links;
            vorn[i] = ort + quer.Auf(abstand);
            hinten[i] = ort + quer.Auf(abstand + seite * tiefe);
            if (i == 0) continue;
            wegVorn[i] = wegVorn[i - 1] + vorn[i - 1].Bis(vorn[i]);
            wegHinten[i] = wegHinten[i - 1] + hinten[i - 1].Bis(hinten[i]);
        }
        // Gemessen wird an der kürzeren Seite, sonst würden die Plätze innen in der Kurve zu schmal
        long[] weg = wegVorn[n] <= wegHinten[n] ? wegVorn : wegHinten;
        int zahl = (int)(weg[n] / entlang);
        if (zahl == 0)
            return new Stellbild { Mangel = $"Zu kurz für einen Stellplatz: Es fehlen {Meter(entlang - weg[n])} m.", Kurz = "kein Platz für Stellplätze" };
        int teile = Math.Max(1, entlang / 2_000);
        var v = new List<P>();
        var h = new List<P>();
        int stelle = 0;
        for (int k = 0; k <= zahl * teile; k++)
        {
            long ziel = (long)k * entlang / teile;
            while (stelle + 1 < n && weg[stelle + 1] < ziel) stelle++;
            long lang = Math.Max(1, weg[stelle + 1] - weg[stelle]), rest = Math.Clamp(ziel - weg[stelle], 0, lang);
            v.Add(vorn[stelle] + (vorn[stelle + 1] - vorn[stelle]).Bruch(rest, lang));
            h.Add(hinten[stelle] + (hinten[stelle + 1] - hinten[stelle]).Bruch(rest, lang));
        }
        var konvex = new List<P[]>();
        for (int k = 0; k + 1 < v.Count; k++) konvex.Add(Zahl.GegenUhr([v[k], v[k + 1], h[k + 1], h[k]]));
        var plaetze = new List<P[]>();
        var linien = new List<P[]> { h.ToArray() };
        var schrift = new List<(P, P, int)>();
        // Wie oft der Zweck am Boden steht: bei Autos in jedem vierten Platz, sonst in jedem zweiten
        int jeder = zweck == Parkzweck.Autos ? 4 : 2;
        for (int k = 0; k <= zahl; k++)
        {
            linien.Add([v[k * teile], h[k * teile]]);
            if (k == zahl) break;
            P a = v[k * teile], b = v[(k + 1) * teile], c = h[(k + 1) * teile], d = h[k * teile];
            plaetze.Add([a, b, c, d]);
            if (k % jeder != (zahl > jeder ? jeder / 2 : 0) % jeder) continue;
            P mitte = new((int)(((long)a.X + b.X + c.X + d.X) / 4), (int)(((long)a.Y + b.Y + c.Y + d.Y) / 4));
            // Autos stehen quer zur Straße, die Schrift liest man von der Straße aus. Sonst steht sie längs im Platz
            P lese = zweck == Parkzweck.Autos ? (seite > 0 ? b - a : a - b) : b - a;
            if (zweck != Parkzweck.Autos && lese.X < 0) lese = -lese;
            schrift.Add((mitte, lese.Auf(Rechteck.Eins), zweck == Parkzweck.Autos ? 1_150 : 1_400));
        }
        var umriss = new List<P>(v);
        for (int k = h.Count - 1; k >= 0; k--) umriss.Add(h[k]);
        var rand = Zahl.GegenUhr(umriss);
        return new Stellbild
        {
            Umriss = rand, Teile = konvex, Plaetze = plaetze, Linien = linien, Schrift = schrift, Rahmen = Rahmen.Um(rand),
            Kurz = $"{zahl} {(zahl == 1 ? "Stellplatz" : "Stellplätze")} für {Stellflaeche.Name(zweck)}",
        };
    }

    /// <summary>
    /// Stellplätze auf einer Fläche mit beliebigen Ecken. Die Reihen liegen entlang der ersten Kante, ab ihr:
    /// Reihe, Gasse, Reihe, Reihe, Gasse, Reihe. Es entstehen nur Plätze, die ganz in der Fläche liegen.
    /// Passt nur eine Reihe hinein, ist sie zur ersten Kante hin offen: Dort fährt man von außen hinein.
    /// </summary>
    public static Stellbild Flaechenbild(Parkzweck zweck, IReadOnlyList<P> ecken)
    {
        var m = Platz(zweck);
        var rand = Zahl.GegenUhr(ecken);
        // Die erste Kante bleibt die erste, auch wenn die Ecken andersherum gesetzt wurden
        P o = ecken[0], e = (ecken[1] - ecken[0]).Auf(Rechteck.Eins), q = e.Links;
        if (Zahl.Flaeche2(ecken) < 0) q = -q;
        int u0 = int.MaxValue, u1 = int.MinValue, v1 = int.MinValue;
        foreach (P p in rand)
        {
            int u = (int)Zahl.Teile((p - o).Mal(e), Rechteck.Eins), v = (int)Zahl.Teile((p - o).Mal(q), Rechteck.Eins);
            u0 = Math.Min(u0, u); u1 = Math.Max(u1, u); v1 = Math.Max(v1, v);
        }
        P Ort(long u, long v) => new(o.X + (int)Zahl.Teile(u * e.X + v * q.X, Rechteck.Eins), o.Y + (int)Zahl.Teile(u * e.Y + v * q.Y, Rechteck.Eins));
        const int luft = 300;
        bool Innen(long ua, long va, long ub, long vb)
        {
            P[] r = [Ort(ua - luft, va - luft), Ort(ub + luft, va - luft), Ort(ub + luft, vb + luft), Ort(ua - luft, vb + luft)];
            foreach (P p in r) if (!Zahl.Enthaelt(rand, p)) return false;
            for (int i = 0; i < rand.Length; i++)
            {
                P a = rand[i], b = rand[(i + 1) % rand.Length];
                for (int k = 0; k < 4; k++) if (Zahl.Kreuzen(a, b, r[k], r[(k + 1) & 3])) return false;
            }
            return true;
        }
        // Die Reihen: wo sie beginnen und zu welcher Seite sie offen sind
        var reihen = new List<(int V, int Offen)>();
        var gassenV = new List<int>();
        int hier = luft, tief = v1 - luft;
        if (tief - hier < m.Lang + m.Gasse) { if (tief - hier >= m.Lang) reihen.Add((hier, -1)); }
        else
            while (tief - hier >= m.Lang + m.Gasse)
            {
                reihen.Add((hier, 1));
                gassenV.Add(hier + m.Lang);
                hier += m.Lang + m.Gasse;
                if (tief - hier < m.Lang) break;
                reihen.Add((hier, -1));
                hier += m.Lang;
            }
        var plaetze = new List<P[]>();
        var linien = new List<P[]>();
        var schrift = new List<(P, P, int)>();
        var laeufe = new List<(int V, int Offen, long Von, long Bis)>();
        long erster = Zahl.Teile((long)u0 - m.Breit + 1, m.Breit) * m.Breit;
        foreach (var (v, offen) in reihen)
        {
            long von = long.MinValue;
            for (long u = erster; u <= u1 + m.Breit; u += m.Breit)
            {
                bool passt = u + m.Breit <= u1 && Innen(u, v, u + m.Breit, v + m.Lang);
                if (passt)
                {
                    long va = offen > 0 ? v + m.Lang : v, vb = offen > 0 ? v : v + m.Lang;
                    plaetze.Add([Ort(u, va), Ort(u + m.Breit, va), Ort(u + m.Breit, vb), Ort(u, vb)]);
                    linien.Add([Ort(u, va), Ort(u, vb), Ort(u + m.Breit, vb), Ort(u + m.Breit, va)]);
                    if (von == long.MinValue) von = u;
                }
                else if (von != long.MinValue) { laeufe.Add((v, offen, von, u)); von = long.MinValue; }
            }
        }
        if (plaetze.Count == 0)
            return new Stellbild { Mangel = $"Zu klein für einen Stellplatz für {Stellflaeche.Name(zweck)}: Er braucht {Meter(m.Lang)} × {Meter(m.Breit)} m, quer zur ersten Kante.", Kurz = "kein Platz für Stellplätze" };
        var gassen = new List<P[]>();
        P lese = e.X < 0 ? -e : e;
        int hoch = zweck == Parkzweck.Autos ? 2_600 : 2_400;
        foreach (int g in gassenV)
        {
            // Die Gasse reicht so weit wie die Reihen an ihren beiden Seiten
            long von = long.MaxValue, bis = long.MinValue;
            foreach (var l in laeufe)
                if ((l.Offen > 0 && l.V + m.Lang == g) || (l.Offen < 0 && l.V == g + m.Gasse)) { von = Math.Min(von, l.Von); bis = Math.Max(bis, l.Bis); }
            if (von >= bis) continue;
            gassen.Add([Ort(von, g), Ort(bis, g), Ort(bis, g + m.Gasse), Ort(von, g + m.Gasse)]);
            schrift.Add((Ort((von + bis) / 2, g + m.Gasse / 2), lese, hoch));
        }
        if (schrift.Count == 0)
        {
            // Ohne Gasse steht der Zweck in den Plätzen selbst
            int jeder = zweck == Parkzweck.Autos ? 4 : 2;
            for (int k = (plaetze.Count > jeder ? jeder / 2 : 0); k < plaetze.Count; k += jeder)
            {
                var r = plaetze[k];
                P mitte = new((int)(((long)r[0].X + r[1].X + r[2].X + r[3].X) / 4), (int)(((long)r[0].Y + r[1].Y + r[2].Y + r[3].Y) / 4));
                schrift.Add((mitte, zweck == Parkzweck.Autos ? lese : (q.X < 0 ? -q : q), zweck == Parkzweck.Autos ? 1_150 : 1_400));
            }
        }
        return new Stellbild
        {
            Umriss = rand, Teile = Zahl.Konvex(rand) ? [rand] : Zahl.Dreiecke(rand), Plaetze = plaetze, Linien = linien, Gassen = gassen, Schrift = schrift, Rahmen = Rahmen.Um(rand),
            Kurz = $"{plaetze.Count} {(plaetze.Count == 1 ? "Stellplatz" : "Stellplätze")} für {Stellflaeche.Name(zweck)}",
        };
    }

    // ------------------------------------------------------------------ Krane: Drehkreis

    /// <summary>
    /// Welche anderen Krane im Drehkreis dieses Krans stehen. Gezählt werden nur Krane: Über Container, Halden und Straßen schwenkt der Ausleger hinweg.
    /// Das ist ein Hinweis, kein Mangel: Gebaut wird trotzdem, und nach dem Bau trägt keiner ein Schild.
    /// </summary>
    public static List<int> ImDrehkreis(Zustand z, Kran kran)
    {
        var liste = new List<int>();
        if (!z.Kais.TryGetValue(kran.Kai, out var kai) || kran.Abschnitt < 0 || kran.Abschnitt >= kai.Punkte.Length - 1) return liste;
        P mitte = Kranmitte(Abschnitte(kai)[kran.Abschnitt], kran.Stelle);
        int radius = Kran.Drehkreis(kran.Art) + Kran.Breite / 2;
        foreach (var o in z.Krane.Values)
        {
            if (o.Id == kran.Id || !z.Kais.TryGetValue(o.Kai, out var ko) || o.Abschnitt < 0 || o.Abschnitt >= ko.Punkte.Length - 1) continue;
            if (Kranmitte(Abschnitte(ko)[o.Abschnitt], o.Stelle).Bis(mitte) < radius) liste.Add(o.Id);
        }
        return liste;
    }
}
