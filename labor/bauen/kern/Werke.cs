using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Portsim.Labor.Bauen;

public enum Strassentyp { Einbahn = 1, ZweiSpuren = 2, VierSpuren = 3 }
public enum Rechteckart { Containerlager = 1, Halde = 2, Parkplatz = 3 }
public enum Kranart { Mobilkran = 1, Greiferkran = 2 }
/// <summary>Wer auf einem Parkplatz steht. Der Zweck bestimmt die Größe der Stellplätze und steht am Boden.</summary>
public enum Parkzweck { Zugmaschinen = 1, Lkw = 2, Autos = 3 }
/// <summary>Stellplätze ohne eigene Einfahrten: ein Streifen an einer Straße entlang oder eine freie Fläche mit beliebigen Ecken.</summary>
public enum Stellart { Streifen = 1, Flaeche = 2 }

/// <summary>Alles Gebaute hat eine Nummer aus einem gemeinsamen Zähler.</summary>
public interface IWerk
{
    int Id { get; }
}

/// <summary>Hier beginnen und enden Straßenstücke.</summary>
public sealed record Knoten(int Id, P Ort) : IWerk;

/// <summary>Eine Linie, wie sie gezogen wurde: gerade oder als Kurve mit einem Leitpunkt.</summary>
public readonly record struct Bogen(P Von, P Mitte, P Nach, bool Gerade)
{
    public const int Ganz = 65536;

    public static Bogen Strecke(P von, P nach) => new(von, new P((int)(((long)von.X + nach.X) / 2), (int)(((long)von.Y + nach.Y) / 2)), nach, true);

    /// <summary>Ort bei t, t läuft von 0 bis <see cref="Ganz"/>.</summary>
    public P Bei(int t)
    {
        if (Gerade) return Von + (Nach - Von).Bruch(t, Ganz);
        long a = Ganz - t, b = t;
        long x = a * a * Von.X + 2 * a * b * Mitte.X + b * b * Nach.X, y = a * a * Von.Y + 2 * a * b * Mitte.Y + b * b * Nach.Y;
        return new P((int)Zahl.Teile(x, (long)Ganz * Ganz), (int)Zahl.Teile(y, (long)Ganz * Ganz));
    }

    /// <summary>Fahrtrichtung bei t, nicht auf eine Länge gebracht.</summary>
    public P Richtung(int t)
    {
        if (Gerade) return Nach - Von;
        P r = (Mitte - Von).Bruch(Ganz - t, Ganz) + (Nach - Mitte).Bruch(t, Ganz);
        return r == default ? Nach - Von : r;
    }

    /// <summary>Der Ausschnitt von t0 bis t1 als eigene Linie.</summary>
    public Bogen Ausschnitt(int t0, int t1)
    {
        P a = Bei(t0), b = Bei(t1);
        if (Gerade) return Strecke(a, b);
        // Leitpunkt des Ausschnitts: der Schnitt der beiden Tangenten
        P m0 = Von + (Mitte - Von).Bruch(t0, Ganz), m1 = Mitte + (Nach - Mitte).Bruch(t0, Ganz);
        P mitte = m0 + (m1 - m0).Bruch(t1, Ganz);
        return new Bogen(a, mitte, b, false);
    }

    public int Laenge
    {
        get
        {
            if (Gerade) return Von.Bis(Nach);
            long l = 0;
            P vor = Von;
            for (int i = 1; i <= 32; i++) { P p = Bei(i * Ganz / 32); l += vor.Bis(p); vor = p; }
            return (int)l;
        }
    }
}

/// <summary>
/// Ein Stück Straße zwischen zwei Knoten. Es ist der Ausschnitt T0 bis T1 der Linie <see cref="Form"/>.
/// Wird ein Stück geteilt, behalten beide Hälften dieselbe Linie, deshalb verläuft danach nichts anders.
/// </summary>
public sealed record Stueck(int Id, int Von, int Nach, Strassentyp Typ, int Kurve, Bogen Form, int T0, int T1) : IWerk
{
    public int Halbe => Breite(Typ) / 2;

    /// <summary>Befestigte Breite mit Rand. Fahrbahn 4,5 m, 7 m und 14 m, dazu je Seite 0,4 m oder 0,8 m Rand (R22, Abschnitt 8.3).</summary>
    public static int Breite(Strassentyp typ) => typ switch { Strassentyp.Einbahn => 5_300, Strassentyp.ZweiSpuren => 8_600, _ => 15_600 };
    public static int Rand(Strassentyp typ) => typ == Strassentyp.Einbahn ? 400 : 800;
    /// <summary>Kleinster Halbmesser der Mittellinie (R22, Abschnitt 8.3).</summary>
    public static int Radius(Strassentyp typ) => typ == Strassentyp.VierSpuren ? 25_000 : 15_000;
    public static string Name(Strassentyp typ) => typ switch { Strassentyp.Einbahn => "Einbahnstraße", Strassentyp.ZweiSpuren => "Straße mit zwei Spuren", _ => "Straße mit vier Spuren" };
}

/// <summary>Eine Kaimauer mit Ecken. Ein Bauwerk, auch über Ecken hinweg.</summary>
public sealed record Kai(int Id, int Nummer, ImmutableArray<P> Punkte, bool LandLinks) : IWerk
{
    public bool Equals(Kai? o) => o != null && Id == o.Id && Nummer == o.Nummer && LandLinks == o.LandLinks && Punkte.SequenceEqual(o.Punkte);
    public override int GetHashCode() => HashCode.Combine(Id, Nummer, Punkte.Length);
}

/// <summary>Eine gepflasterte Fläche mit beliebig vielen Ecken, gegen den Uhrzeigersinn.</summary>
public sealed record Terminal(int Id, int Nummer, ImmutableArray<P> Punkte) : IWerk
{
    public bool Equals(Terminal? o) => o != null && Id == o.Id && Nummer == o.Nummer && Punkte.SequenceEqual(o.Punkte);
    public override int GetHashCode() => HashCode.Combine(Id, Nummer, Punkte.Length);
}

/// <summary>Eine Einfahrt am Rand eines großen Parkplatzes. Seite 0 ist die Vorderkante, dann gegen den Uhrzeigersinn. Stelle ist der Abstand vom Anfang der Seite bis zur Mitte der Einfahrt.</summary>
public readonly record struct Einfahrt(int Seite, int Stelle);

/// <summary>
/// Eine Stelle am Rand eines Bauwerks, an der eine Straße anschließt: das Ende einer Lagergasse oder die Einfahrt eines Parkplatzes.
/// Hinaus zeigt vom Bauwerk weg und ist 1.000.000 lang.
/// </summary>
public readonly record struct Tor(int Werk, P Ort, P Hinaus, int Breite);

/// <summary>Containerlager, Halde oder großer Parkplatz: ein Rechteck in beliebigem Winkel. Richtung zeigt entlang der Länge und ist 1.000.000 lang.</summary>
public sealed record Rechteck(int Id, Rechteckart Art, int Nummer, P Mitte, P Richtung, int Laenge, int Tiefe) : IWerk
{
    public const int Eins = 1_000_000;

    /// <summary>Nur beim Parkplatz: wer dort steht.</summary>
    public Parkzweck Zweck { get; init; } = Parkzweck.Zugmaschinen;
    /// <summary>Nur beim Parkplatz: die Einfahrten, die der Spieler gesetzt hat.</summary>
    public ImmutableArray<Einfahrt> Einfahrten { get; init; } = ImmutableArray<Einfahrt>.Empty;

    public bool Equals(Rechteck? o) => o != null && Id == o.Id && Art == o.Art && Nummer == o.Nummer && Mitte == o.Mitte && Richtung == o.Richtung && Laenge == o.Laenge && Tiefe == o.Tiefe
        && Zweck == o.Zweck && Einfahrten.SequenceEqual(o.Einfahrten);
    public override int GetHashCode() => HashCode.Combine(Id, Art, Nummer, Mitte, Laenge, Tiefe);

    /// <summary>Aus dem eigenen Maß (u entlang der Länge, v entlang der Tiefe, beide ab der Ecke) auf die Karte.</summary>
    public P Ort(int u, int v)
    {
        long a = u - Laenge / 2, b = v - Tiefe / 2;
        return new P(Mitte.X + (int)Zahl.Teile(a * Richtung.X - b * Richtung.Y, Eins), Mitte.Y + (int)Zahl.Teile(a * Richtung.Y + b * Richtung.X, Eins));
    }

    public P[] Ecken => [Ort(0, 0), Ort(Laenge, 0), Ort(Laenge, Tiefe), Ort(0, Tiefe)];

    /// <summary>Länge der Seite, an der eine Einfahrt liegen kann.</summary>
    public int Seitenlaenge(int seite) => seite % 2 == 0 ? Laenge : Tiefe;

    public static string Name(Rechteckart art) => art switch { Rechteckart.Containerlager => "Containerlager", Rechteckart.Halde => "Halde", _ => "Parkplatz" };
}

/// <summary>
/// Stellplätze ohne eigene Einfahrten. Als Streifen liegen sie an einer Straße: Punkte sind dann Anfang, Leitpunkt und Ende der Linie,
/// der sie folgen, und Abstand ist der Abstand dieser Linie zum vorderen Rand, links positiv, rechts negativ.
/// Als freie Fläche sind Punkte die Ecken gegen den Uhrzeigersinn, und die Reihen richten sich nach der ersten Kante.
/// </summary>
public sealed record Stellflaeche(int Id, Stellart Art, Parkzweck Zweck, int Nummer, ImmutableArray<P> Punkte, int Abstand, bool Gerade) : IWerk
{
    public bool Equals(Stellflaeche? o) => o != null && Id == o.Id && Art == o.Art && Zweck == o.Zweck && Nummer == o.Nummer && Abstand == o.Abstand && Gerade == o.Gerade && Punkte.SequenceEqual(o.Punkte);
    public override int GetHashCode() => HashCode.Combine(Id, Art, Zweck, Nummer, Punkte.Length);

    /// <summary>Die Linie, der ein Streifen folgt.</summary>
    public Bogen Linie => new(Punkte[0], Punkte[1], Punkte[2], Gerade);

    public static string Name(Stellart art) => art == Stellart.Streifen ? "Parkstreifen" : "Abstellfläche";
    public static string Name(Parkzweck zweck) => zweck switch { Parkzweck.Zugmaschinen => "Zugmaschinen", Parkzweck.Lkw => "wartende Lkw", _ => "Autos" };
    /// <summary>So steht der Zweck am Boden.</summary>
    public static string Kurz(Parkzweck zweck) => zweck switch { Parkzweck.Zugmaschinen => "ZUGMASCHINEN", Parkzweck.Lkw => "LKW WARTEN", _ => "PKW" };
}

/// <summary>Ein Kran steht an einem geraden Abschnitt einer Kaimauer. Stelle ist der Abstand vom Anfang des Abschnitts bis zur Kranmitte.</summary>
public sealed record Kran(int Id, Kranart Art, int Nummer, int Kai, int Abschnitt, int Stelle) : IWerk
{
    public const int Breite = 10_000, Tiefe = 12_000, VonDerKante = 2_000;
    /// <summary>Der Kreis, den der Kran zum freien Drehen braucht: so weit reicht sein Ausleger (docs/BAUEN.md, Abschnitt 10).</summary>
    public static int Drehkreis(Kranart art) => Reichweite(art);
    /// <summary>So weit reicht der Ausleger ab der Drehachse. Mobilkran 54 m (R18, F10), Greiferkran 40 m (R23, B22: 20 bis 50 m).</summary>
    public static int Reichweite(Kranart art) => art == Kranart.Mobilkran ? 54_000 : 40_000;
    public static string Name(Kranart art) => art == Kranart.Mobilkran ? "Mobilkran" : "Greiferkran";
}

/// <summary>
/// Alles, was gebaut ist. Unveränderlich: Jeder Befehl macht einen neuen Zustand, der alte bleibt für „Rückgängig“ erhalten.
/// </summary>
public sealed class Zustand
{
    public static readonly Zustand Leer = new();

    public ImmutableSortedDictionary<int, Knoten> Knoten { get; private init; } = ImmutableSortedDictionary<int, Knoten>.Empty;
    public ImmutableSortedDictionary<int, Stueck> Stuecke { get; private init; } = ImmutableSortedDictionary<int, Stueck>.Empty;
    public ImmutableSortedDictionary<int, Kai> Kais { get; private init; } = ImmutableSortedDictionary<int, Kai>.Empty;
    public ImmutableSortedDictionary<int, Terminal> Terminals { get; private init; } = ImmutableSortedDictionary<int, Terminal>.Empty;
    public ImmutableSortedDictionary<int, Rechteck> Rechtecke { get; private init; } = ImmutableSortedDictionary<int, Rechteck>.Empty;
    public ImmutableSortedDictionary<int, Stellflaeche> Stellflaechen { get; private init; } = ImmutableSortedDictionary<int, Stellflaeche>.Empty;
    public ImmutableSortedDictionary<int, Kran> Krane { get; private init; } = ImmutableSortedDictionary<int, Kran>.Empty;
    public int NaechsteId { get; private init; } = 1;
    public int NaechsteKurve { get; private init; } = 1;

    private Boden? _boden;
    private Netzform? _form;
    private Dictionary<int, List<Stueck>>? _anKnoten;

    private Zustand() { }

    /// <summary>Dasselbe Gebaute noch einmal, ohne das, was daraus schon gerechnet wurde.</summary>
    private Zustand(Zustand o)
    {
        Knoten = o.Knoten; Stuecke = o.Stuecke; Kais = o.Kais; Terminals = o.Terminals; Rechtecke = o.Rechtecke; Stellflaechen = o.Stellflaechen; Krane = o.Krane;
        NaechsteId = o.NaechsteId; NaechsteKurve = o.NaechsteKurve;
    }

    /// <summary>Der Boden, wie er mit allen Bauwerken dieses Zustands ist.</summary>
    public Boden Boden(Karte karte) => _boden ??= new Boden(karte, this);

    /// <summary>Die Form des Straßennetzes in diesem Zustand: Kreuzungen, gekürzte Stücke, Haltelinien.</summary>
    public Netzform Form => _form ??= new Netzform(this);

    public IReadOnlyList<Stueck> AnKnoten(int knoten)
    {
        if (_anKnoten == null)
        {
            var neu = new Dictionary<int, List<Stueck>>();
            foreach (var s in Stuecke.Values)
            {
                if (!neu.TryGetValue(s.Von, out var a)) neu[s.Von] = a = new();
                a.Add(s);
                if (s.Nach == s.Von) continue;
                if (!neu.TryGetValue(s.Nach, out var b)) neu[s.Nach] = b = new();
                b.Add(s);
            }
            _anKnoten = neu;
        }
        return _anKnoten.TryGetValue(knoten, out var liste) ? liste : [];
    }

    public IWerk? Finde(int id) =>
        Stuecke.TryGetValue(id, out var s) ? s : Kais.TryGetValue(id, out var k) ? k : Terminals.TryGetValue(id, out var t) ? t :
        Rechtecke.TryGetValue(id, out var r) ? r : Stellflaechen.TryGetValue(id, out var f) ? f : Krane.TryGetValue(id, out var c) ? c : Knoten.TryGetValue(id, out var n) ? n : null;

    public IEnumerable<IWerk> Alle()
    {
        foreach (var x in Knoten.Values) yield return x;
        foreach (var x in Stuecke.Values) yield return x;
        foreach (var x in Kais.Values) yield return x;
        foreach (var x in Terminals.Values) yield return x;
        foreach (var x in Rechtecke.Values) yield return x;
        foreach (var x in Stellflaechen.Values) yield return x;
        foreach (var x in Krane.Values) yield return x;
    }

    /// <summary>Gleich heißt: dieselben Bauwerke mit denselben Werten. Die Zähler zählen nicht mit.</summary>
    public bool GleichGebaut(Zustand o) =>
        Knoten.Values.SequenceEqual(o.Knoten.Values) && Stuecke.Values.SequenceEqual(o.Stuecke.Values) && Kais.Values.SequenceEqual(o.Kais.Values) &&
        Terminals.Values.SequenceEqual(o.Terminals.Values) && Rechtecke.Values.SequenceEqual(o.Rechtecke.Values) && Stellflaechen.Values.SequenceEqual(o.Stellflaechen.Values) && Krane.Values.SequenceEqual(o.Krane.Values);

    // ------------------------------------------------------------------ Ändern, jeweils als neuer Zustand

    internal Zustand Mit(Knoten k) => new(this) { Knoten = Knoten.SetItem(k.Id, k), NaechsteId = Math.Max(NaechsteId, k.Id + 1) };
    internal Zustand Mit(Stueck s) => new(this) { Stuecke = Stuecke.SetItem(s.Id, s), NaechsteId = Math.Max(NaechsteId, s.Id + 1), NaechsteKurve = Math.Max(NaechsteKurve, s.Kurve + 1) };
    internal Zustand Mit(Kai k) => new(this) { Kais = Kais.SetItem(k.Id, k), NaechsteId = Math.Max(NaechsteId, k.Id + 1) };
    internal Zustand Mit(Terminal t) => new(this) { Terminals = Terminals.SetItem(t.Id, t), NaechsteId = Math.Max(NaechsteId, t.Id + 1) };
    internal Zustand Mit(Rechteck r) => new(this) { Rechtecke = Rechtecke.SetItem(r.Id, r), NaechsteId = Math.Max(NaechsteId, r.Id + 1) };
    internal Zustand Mit(Stellflaeche f) => new(this) { Stellflaechen = Stellflaechen.SetItem(f.Id, f), NaechsteId = Math.Max(NaechsteId, f.Id + 1) };
    internal Zustand Mit(Kran k) => new(this) { Krane = Krane.SetItem(k.Id, k), NaechsteId = Math.Max(NaechsteId, k.Id + 1) };
    internal Zustand MitKurve() => new(this) { NaechsteKurve = NaechsteKurve + 1 };

    internal Zustand Ohne(int id) => new(this)
    {
        Knoten = Knoten.Remove(id), Stuecke = Stuecke.Remove(id), Kais = Kais.Remove(id), Terminals = Terminals.Remove(id),
        Rechtecke = Rechtecke.Remove(id), Stellflaechen = Stellflaechen.Remove(id), Krane = Krane.Remove(id),
    };

    // ------------------------------------------------------------------ Namen

    internal int FreieNummer<T>(IEnumerable<T> werke, Func<T, int> nummer)
    {
        var belegt = new HashSet<int>(werke.Select(nummer));
        int n = 1;
        while (belegt.Contains(n)) n++;
        return n;
    }

    public string Name(int id) => Finde(id) switch
    {
        Kai k => $"Kaimauer {k.Nummer}",
        Terminal t => $"Terminal {t.Nummer}",
        Rechteck r => $"{Rechteck.Name(r.Art)} {r.Nummer}",
        Stellflaeche f => $"{Stellflaeche.Name(f.Art)} {f.Nummer}",
        Kran k => $"{Kran.Name(k.Art)} {k.Nummer}",
        Stueck s => Stueck.Name(s.Typ),
        Bauen.Knoten k => AnKnoten(k.Id).Count >= 3 ? "Kreuzung" : "Straßenknoten",
        _ => "",
    };
}
