using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Portsim.Labor.Bauen;

/// <summary>Neue Arten nur hinten anfügen. Aufbau wie in spiel/simulation, damit der Bauzustand später dorthin passt.</summary>
public enum BefehlArt
{
    /// <summary>Wert ist der <see cref="Strassentyp"/>. Zahlen: Von, Leitpunkt, Nach (je x und y), dann 1 für gerade.</summary>
    StrasseBauen = 1,
    /// <summary>Wert ist die Nummer des Stücks, Zahlen: der neue Typ.</summary>
    StrasseTyp = 2,
    /// <summary>Wert 1: Das Land liegt links der Zugrichtung. Zahlen: die Punkte.</summary>
    KaiBauen = 3,
    /// <summary>Zahlen: die Ecken.</summary>
    TerminalBauen = 4,
    /// <summary>Wert ist die <see cref="Rechteckart"/>. Zahlen: Mitte, Richtung, Länge, Tiefe. Beim Parkplatz dahinter der <see cref="Parkzweck"/>.</summary>
    RechteckBauen = 5,
    /// <summary>Wert ist die <see cref="Kranart"/>. Zahlen: Kaimauer, Abschnitt, Stelle.</summary>
    KranSetzen = 6,
    /// <summary>Wert ist die Nummer des Bauwerks.</summary>
    Abreissen = 7,
    /// <summary>Kaimauer, Terminal oder Rechteck als Ganzes. Wert ist die Nummer, Zahlen: dx, dy.</summary>
    Verschieben = 8,
    /// <summary>Wert ist die Nummer des Knotens, Zahlen: der neue Ort.</summary>
    KnotenVerschieben = 9,
    /// <summary>Wert ist die Nummer des Stücks, Zahlen: der neue Leitpunkt.</summary>
    StueckBiegen = 10,
    /// <summary>Wert ist die Nummer des Rechtecks, Zahlen wie beim Bauen.</summary>
    RechteckLegen = 11,
    /// <summary>Wert ist die Nummer des Krans, Zahlen wie beim Setzen.</summary>
    KranVersetzen = 12,
    Rueckgaengig = 13,
    Wiederholen = 14,
    /// <summary>Parkstreifen an einer Linie entlang. Wert ist der <see cref="Parkzweck"/>. Zahlen: Von, Leitpunkt, Nach (je x und y), 1 für gerade, Abstand der Linie zum vorderen Rand (links positiv).</summary>
    StreifenBauen = 15,
    /// <summary>Abstellfläche mit beliebigen Ecken. Wert ist der <see cref="Parkzweck"/>. Zahlen: die Ecken. Die Reihen liegen entlang der ersten Kante.</summary>
    AbstellflaecheBauen = 16,
    /// <summary>Wert ist die Nummer des Parkplatzes, Parkstreifens oder der Abstellfläche. Zahlen: der neue <see cref="Parkzweck"/>.</summary>
    ZweckSetzen = 17,
    /// <summary>Wert ist die Nummer des Parkplatzes. Zahlen: Seite (0 vorn, dann gegen den Uhrzeigersinn), Stelle entlang der Seite.</summary>
    EinfahrtSetzen = 18,
    /// <summary>Wert ist die Nummer des Parkplatzes. Zahlen: Seite und Stelle der Einfahrt.</summary>
    EinfahrtEntfernen = 19,
}

/// <summary>Jede Änderung am Gebauten ist ein Befehl. Er besteht nur aus ganzen Zahlen.</summary>
public sealed class Befehl
{
    public BefehlArt Art { get; }
    public int Wert { get; }
    public int Spieler { get; }
    public ImmutableArray<int> Zahlen { get; }

    public Befehl(BefehlArt art, int wert = 0, int[]? zahlen = null, int spieler = 0)
    {
        Art = art;
        Wert = wert;
        Spieler = spieler;
        Zahlen = zahlen == null ? ImmutableArray<int>.Empty : [.. zahlen];
    }

    internal P Punkt(int nr) => new(Zahlen[2 * nr], Zahlen[2 * nr + 1]);

    /// <summary>Der Befehl als eine Zeile Text: Art, Wert, Spieler, dann die Zahlen. Zum Aufheben und Wiedereinspielen.</summary>
    public string Zeile => $"{Art} {Wert} {Spieler}" + (Zahlen.Length > 0 ? " " + string.Join(' ', Zahlen) : "");

    /// <summary>Liest, was <see cref="Zeile"/> geschrieben hat.</summary>
    public static Befehl AusZeile(string zeile)
    {
        var w = zeile.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (w.Length < 3) throw new FormatException("Ein Befehl braucht Art, Wert und Spieler.");
        return new Befehl(Enum.Parse<BefehlArt>(w[0]), int.Parse(w[1]), w.Skip(3).Select(int.Parse).ToArray(), int.Parse(w[2]));
    }

    public static Befehl Strasse(Strassentyp typ, Bogen form) =>
        new(BefehlArt.StrasseBauen, (int)typ, [form.Von.X, form.Von.Y, form.Mitte.X, form.Mitte.Y, form.Nach.X, form.Nach.Y, form.Gerade ? 1 : 0]);
    public static Befehl Typ(int stueck, Strassentyp typ) => new(BefehlArt.StrasseTyp, stueck, [(int)typ]);
    public static Befehl Kai(IEnumerable<P> punkte, bool landLinks) => new(BefehlArt.KaiBauen, landLinks ? 1 : 0, punkte.SelectMany(p => new[] { p.X, p.Y }).ToArray());
    public static Befehl Terminal(IEnumerable<P> ecken) => new(BefehlArt.TerminalBauen, 0, ecken.SelectMany(p => new[] { p.X, p.Y }).ToArray());
    public static Befehl Rechteck(Rechteckart art, P mitte, P richtung, int laenge, int tiefe) => new(BefehlArt.RechteckBauen, (int)art, [mitte.X, mitte.Y, richtung.X, richtung.Y, laenge, tiefe]);
    public static Befehl Kran(Kranart art, int kai, int abschnitt, int stelle) => new(BefehlArt.KranSetzen, (int)art, [kai, abschnitt, stelle]);
    public static Befehl Abreissen(int werk) => new(BefehlArt.Abreissen, werk);
    public static Befehl Verschieben(int werk, P um) => new(BefehlArt.Verschieben, werk, [um.X, um.Y]);
    public static Befehl Knoten(int knoten, P ort) => new(BefehlArt.KnotenVerschieben, knoten, [ort.X, ort.Y]);
    public static Befehl Biegen(int stueck, P leitpunkt) => new(BefehlArt.StueckBiegen, stueck, [leitpunkt.X, leitpunkt.Y]);
    public static Befehl Legen(int rechteck, P mitte, P richtung, int laenge, int tiefe) => new(BefehlArt.RechteckLegen, rechteck, [mitte.X, mitte.Y, richtung.X, richtung.Y, laenge, tiefe]);
    public static Befehl Versetzen(int kran, int kai, int abschnitt, int stelle) => new(BefehlArt.KranVersetzen, kran, [kai, abschnitt, stelle]);
    public static Befehl Parkplatz(Parkzweck zweck, P mitte, P richtung, int laenge, int tiefe) => new(BefehlArt.RechteckBauen, (int)Rechteckart.Parkplatz, [mitte.X, mitte.Y, richtung.X, richtung.Y, laenge, tiefe, (int)zweck]);
    public static Befehl Streifen(Parkzweck zweck, Bogen linie, int abstand) =>
        new(BefehlArt.StreifenBauen, (int)zweck, [linie.Von.X, linie.Von.Y, linie.Mitte.X, linie.Mitte.Y, linie.Nach.X, linie.Nach.Y, linie.Gerade ? 1 : 0, abstand]);
    public static Befehl Abstellflaeche(Parkzweck zweck, IEnumerable<P> ecken) => new(BefehlArt.AbstellflaecheBauen, (int)zweck, ecken.SelectMany(p => new[] { p.X, p.Y }).ToArray());
    public static Befehl Zweck(int werk, Parkzweck zweck) => new(BefehlArt.ZweckSetzen, werk, [(int)zweck]);
    public static Befehl Einfahrt(int parkplatz, int seite, int stelle) => new(BefehlArt.EinfahrtSetzen, parkplatz, [seite, stelle]);
    public static Befehl OhneEinfahrt(int parkplatz, int seite, int stelle) => new(BefehlArt.EinfahrtEntfernen, parkplatz, [seite, stelle]);
    public static Befehl Zurueck() => new(BefehlArt.Rueckgaengig);
    public static Befehl Vor() => new(BefehlArt.Wiederholen);
}

/// <summary>
/// Was ein Befehl bewirkt. Derselbe Plan dient als Vorschau und als Ergebnis: Was die Vorschau zeigt, ist <see cref="Danach"/>,
/// und genau das steht nach dem Klick da.
/// </summary>
public sealed class Plan
{
    public Befehl Befehl { get; }
    public Zustand Davor { get; }
    /// <summary>Der Zustand nach dem Befehl. Fehlt, wenn er abgelehnt ist.</summary>
    public Zustand? Danach { get; }
    /// <summary>Warum es nicht geht, mit der Abhilfe. Leer, wenn es geht.</summary>
    public string Grund { get; }
    /// <summary>Die Stelle, an der es klemmt.</summary>
    public P? Ort { get; }
    /// <summary>Das Bauwerk, das im Weg ist, oder 0.</summary>
    public int Schuld { get; }
    /// <summary>Was über das Ergebnis zu sagen ist: Längen, Plätze und was dem Bauwerk noch fehlt.</summary>
    public string Hinweis { get; internal set; } = "";
    /// <summary>Stellen, an denen das Neue an Bestehendes anschließt. Sie leuchten in der Vorschau.</summary>
    public IReadOnlyList<P> Anschluesse { get; internal set; } = [];

    public IReadOnlyList<int> Neu { get; }
    public IReadOnlyList<int> Geaendert { get; }
    public IReadOnlyList<int> Weg { get; }

    public bool Geht => Danach != null;

    internal Plan(Befehl befehl, Zustand davor, Zustand danach)
    {
        Befehl = befehl; Davor = davor; Danach = danach; Grund = "";
        var neu = new List<int>();
        var anders = new List<int>();
        var weg = new List<int>();
        foreach (var w in danach.Alle())
        {
            var alt = davor.Finde(w.Id);
            if (alt == null) neu.Add(w.Id);
            else if (!ReferenceEquals(alt, w) && !alt.Equals(w)) anders.Add(w.Id);
        }
        foreach (var w in davor.Alle()) if (danach.Finde(w.Id) == null) weg.Add(w.Id);
        Neu = neu; Geaendert = anders; Weg = weg;
    }

    internal Plan(Befehl befehl, Zustand davor, string grund, P? ort, int schuld)
    {
        Befehl = befehl; Davor = davor; Grund = grund; Ort = ort; Schuld = schuld;
        Neu = []; Geaendert = []; Weg = [];
    }
}

/// <summary>Der Bauzustand mit seiner Geschichte. Er ändert sich nur über <see cref="Gib"/>.</summary>
public sealed class Bau
{
    private readonly Stack<Zustand> _zurueck = new(), _vor = new();
    private readonly List<(Befehl Befehl, string Grund)> _protokoll = new();

    /// <summary>
    /// Jeder Befehl seit dem leeren Zustand, in der Reihenfolge, in der er kam. Grund ist leer, wenn er ausgeführt wurde.
    /// Spielt man die ausgeführten der Reihe nach wieder ein, steht genau derselbe Zustand da, mit derselben Geschichte für Rückgängig.
    /// </summary>
    public IReadOnlyList<(Befehl Befehl, string Grund)> Protokoll => _protokoll;

    public Karte Karte { get; }
    public Zustand Jetzt { get; private set; } = Zustand.Leer;
    public int Rueckgaengig => _zurueck.Count;
    public int Wiederholbar => _vor.Count;

    /// <summary>Wird nach jedem Befehl gerufen, ob er geklappt hat oder nicht.</summary>
    public Action<Plan>? Gemeldet { get; set; }

    public Bau(Karte karte) => Karte = karte;

    /// <summary>Rechnet aus, was der Befehl bewirken würde, ohne etwas zu ändern.</summary>
    public Plan Plane(Befehl b)
    {
        switch (b.Art)
        {
            case BefehlArt.Rueckgaengig:
                return _zurueck.Count > 0 ? new Plan(b, Jetzt, _zurueck.Peek()) : new Plan(b, Jetzt, "Es gibt nichts zurückzunehmen.", null, 0);
            case BefehlArt.Wiederholen:
                return _vor.Count > 0 ? new Plan(b, Jetzt, _vor.Peek()) : new Plan(b, Jetzt, "Es gibt nichts zu wiederholen.", null, 0);
            default:
                try { return Regeln.Plane(Karte, Jetzt, b); }
                catch (Exception e) when (e is IndexOutOfRangeException or ArgumentException or KeyNotFoundException or OverflowException or InvalidCastException)
                {
                    return new Plan(b, Jetzt, "Der Befehl ist unvollständig.", null, 0);
                }
        }
    }

    public Plan Gib(Befehl b)
    {
        var plan = Plane(b);
        if (plan.Danach != null)
        {
            switch (b.Art)
            {
                case BefehlArt.Rueckgaengig: _vor.Push(Jetzt); _zurueck.Pop(); break;
                case BefehlArt.Wiederholen: _zurueck.Push(Jetzt); _vor.Pop(); break;
                default: _zurueck.Push(Jetzt); _vor.Clear(); break;
            }
            Jetzt = plan.Danach;
        }
        _protokoll.Add((b, plan.Grund));
        Gemeldet?.Invoke(plan);
        return plan;
    }

    /// <summary>Alles weg, auch die Geschichte.</summary>
    public void Leere()
    {
        _zurueck.Clear();
        _vor.Clear();
        _protokoll.Clear();
        Jetzt = Zustand.Leer;
    }
}
