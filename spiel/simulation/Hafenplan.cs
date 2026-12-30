using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>
/// Ein Containerblock neben einer Lagerstraße. x und y gelten in seinem eigenen Koordinatenkreuz, x läuft längs der Straße.
/// Seite 1 heißt: Der Block liegt links dieser x-Richtung.
/// </summary>
/// <param name="Spur">Die Lagerstraße.</param>
/// <param name="FahrspurY">Mitte der Haltebuchten, in denen Fahrzeuge zum Übergeben stehen.</param>
/// <param name="Teil">
/// Ein tiefes Lager besteht aus mehreren Blöcken zu je zwei Reihen. Teil 0 liegt vorn an der Straße. Dahinter kommen Gassen, an denen links und rechts je ein Teil liegt.
/// Bei den hinteren ist die Fahrspur nur gedacht. Übergeben wird immer vorn.
/// </param>
/// <param name="Vorn">Nummer des vorderen Blocks desselben Lagers. Ihm gehören die Haltebuchten.</param>
/// <param name="Gasse">Blöcke mit derselben Nummer liegen in einer Reihe. Ihre Reach Stacker teilen sich eine Gasse.</param>
public readonly record struct Block(int Werk, string Name, int Terminal, Achse Achse, int Spur, int Seite, int FahrspurY, int ErsteBuchtX, int Buchten, int Lagen, int[] Haltebuchten, bool Abriss, int Teil = 0, int Vorn = 0, int Gasse = 0)
{
    /// <summary>Platz je Container längs der Reihe.</summary>
    public const int Buchtbreite = 12_800;
    /// <summary>Mitte des Reach Stackers bis Mitte des Containers in der vorderen Reihe.</summary>
    public const int Ausladung = 6_500;
    /// <summary>Halbmesser des Bogens, mit dem er zurücksetzt und wieder ansetzt.</summary>
    public const int Bogen = 4_700;
    public const int Reihenabstand = 2_750;
    public const int Reihen = 2, MeisteReihen = 14;
    /// <summary>Von einer Gasse zur nächsten, dazwischen stehen vier Reihen Rücken an Rücken.</summary>
    public const int Gassenabstand = 2 * (Ausladung + Bogen) + 3 * Reihenabstand;

    public int BuchtX(int bucht) => ErsteBuchtX + bucht * Buchtbreite;
    public int VonX => ErsteBuchtX - Buchtbreite / 2;
    public int BisX => VonX + Buchten * Buchtbreite;
    /// <summary>Linie, auf der der Reach Stacker zwischen den Buchten fährt.</summary>
    public int GasseY => FahrspurY + Seite * (Ausladung + Bogen);
    public int ReiheY(int reihe) => FahrspurY + Seite * (2 * Ausladung + 2 * Bogen + reihe * Reihenabstand);
    /// <summary>So viele Gassen liegt er hinter der Straße. 0 ist vorn.</summary>
    public int Tief => (Teil + 1) / 2;
    /// <summary>Die wievielte Reihe es von der Straße aus ist, ab 1.</summary>
    public int Reihennummer(int reihe) => 2 * Teil + 1 + (Teil % 2 == 0 ? reihe : 1 - reihe);
    public int Plaetze => Buchten * Reihen * Lagen;
    /// <summary>So viele Lkw dürfen gleichzeitig vor dem Block stehen. Die übrigen Haltebuchten gehören den Zugmaschinen.</summary>
    public int Lkw => Haltebuchten.Length / 2;
}

/// <summary>
/// Ein gerades Stück Kaimauer, an dem Schiffe mit einer bestimmten Ware liegen können, jedes dort, wo gerade Platz ist.
/// Alle fahren denselben Weg: von See auf die Fahrlinie neben der Mauer, an ihr entlang und am anderen Ende wieder hinaus. Gezählt wird in Fahrtrichtung.
/// </summary>
/// <param name="Achse">Richtung der Kaikante, das Land liegt links.</param>
/// <param name="Bug">In diese Richtung liegen die Schiffe, also dieselbe oder genau die andere.</param>
/// <param name="Null">Mitte des Schiffs an der ersten möglichen Stelle.</param>
/// <param name="Von">Anfang des möglichen Stücks, gemessen vom Anfang der Mauer.</param>
/// <param name="Laenge">So weit liegt die letzte Stelle hinter der ersten.</param>
/// <param name="Einlauf">Weg von der offenen See bis neben die letzte Stelle.</param>
/// <param name="Davor">So weit ist es bis neben die erste.</param>
/// <param name="Auslauf">Weg von neben der ersten Stelle wieder hinaus.</param>
/// <param name="LangsamAb">Ab dieser Stelle des Einlaufs gilt langsame Fahrt.</param>
public sealed record Liegekante(int Werk, int Kai, string Ware, Achse Achse, Achse Bug, (int X, int Y) Null, int Von, int Laenge, Linie Einlauf, int Davor, Linie Auslauf, int LangsamAb)
{
    public (int X, int Y) Ort(int stelle) => Bug.Ab(Null, stelle, 0);
    /// <summary>Dieselbe Stelle, gemessen vom Anfang der Mauer.</summary>
    public int Laengs(int stelle) => Bug == Achse ? Von + stelle : Von + Laenge - stelle;
    /// <summary>Und umgekehrt.</summary>
    public int Stelle(int laengs) => Bug == Achse ? laengs - Von : Von + Laenge - laengs;
}

/// <summary>Ein Kran an der Kaimauer. Wo er gerade steht, weiß der Betrieb: Er fährt auf seiner Bahn dorthin, wo Arbeit ist.</summary>
/// <param name="Bahn">Der Streifen am Kai, auf dem er fährt.</param>
/// <param name="X">Hier wurde er hingestellt, gemessen vom Anfang des Kaistücks.</param>
/// <param name="Achse">Richtung der Kaikante, das Land liegt links.</param>
/// <param name="Kante">Liegekante, an der er arbeitet, -1, wenn die Mauer hier für ein Schiff zu kurz ist.</param>
public sealed record Kranplatz(int Werk, string Name, int Terminal, int Bahn, int X, (int X, int Y) Ort, Achse Achse, bool Greifer, string Ware, int Kante, bool Abriss);

/// <summary>Ein Streifen hinter der Kaikante, auf dem Krane frei fahren. Gemessen wird vom Anfang des Kaistücks bis zur Mitte des Krans.</summary>
/// <param name="Plaetze">Nummern der Standplätze darauf, der Reihe nach.</param>
public sealed record Kranbahn(int Kai, int Terminal, int Von, int Bis, int[] Plaetze);

/// <summary>Hier kann ein Kran umladen.</summary>
/// <param name="Spur">Haltebucht neben ihm, -1, wenn hier kein Fahrweg vorbeiführt.</param>
/// <param name="Uebergabe">Dort steht die Ladung eines Fahrzeugs in der Bucht.</param>
/// <param name="Halde">Halde, auf die ein Greifer von hier aus schüttet, sonst -1.</param>
/// <param name="Grat">Über dieser Stelle der Halde öffnet er ihn.</param>
public sealed record Standplatz(int Bahn, int Kai, int Terminal, int X, (int X, int Y) Ort, Achse Achse, int Spur, (int X, int Y) Uebergabe, int Halde, (int X, int Y) Grat);

/// <summary>Eine Fläche, auf der Schüttgut liegt. Im eigenen Koordinatenkreuz fahren Radlader und Lkw oben, bei großem y.</summary>
/// <param name="GratY">Auf dieser Linie wirft der Kran ab.</param>
/// <param name="LadeY">Hier steht der Radlader, wenn er über die Bordwand kippt.</param>
/// <param name="Hoechstens">Ab dieser Höhe wirft er daneben ab.</param>
/// <param name="Haltebuchten">Nebenspuren, auf denen die Lkw beladen werden.</param>
/// <param name="Grundstock">So viele kg bleiben liegen, dafür kommt kein Lkw.</param>
public sealed record Haldenplatz(int Werk, string Name, int Terminal, Achse Achse, Schuettgut Gut, int X0, int Y0, int X1, int Y1, int GratY, int LadeY, int Hoechstens, int[] Haltebuchten, int Grundstock, int AbholungMs, int StreuungMs, bool Abriss)
{
    /// <summary>Kantenlänge eines Felds. Jedes Feld hat seine eigene Menge.</summary>
    public const int Raster = 2_000;
    public int Breit => (X1 - X0) / Raster;
    public int Tief => (Y1 - Y0) / Raster;
}

/// <param name="Halt">Hier hält der Lkw mit dem vorderen Ende.</param>
public readonly record struct Torplatz(int Werk, string Name, int Spur, int Halt, bool Abriss);

/// <summary>Eine Nebenspur, auf der Zugmaschinen ohne Arbeit stehen, eine oder mehrere hintereinander.</summary>
public readonly record struct Abstellplatz(int Werk, int Terminal, int Spur, int Plaetze, bool Abriss);

/// <param name="Rand">Die Ecken gegen den Uhrzeigersinn.</param>
public sealed record Terminalplatz(int Werk, string Name, (int X, int Y)[] Rand, bool Abriss);

/// <summary>Ein gerades Stück Kaimauer. Eine Mauer mit Ecken besteht aus mehreren, sie haben dieselbe Werknummer.</summary>
/// <param name="Achse">Von Anfang nach Ende, das Land liegt links.</param>
public sealed record Kaiplatz(int Werk, string Name, (int X, int Y) Von, (int X, int Y) Bis, Achse Achse, int Laenge);

/// <summary>Ein Gerät, das sich bewegt. Der Ort sagt nur, wo es gebaut wurde.</summary>
/// <param name="Block">Nur beim Reach Stacker: der Block, in dem er anfängt. -1, wenn es dort keinen mehr gibt.</param>
public readonly record struct Geraet(int Werk, string Name, int Terminal, (int X, int Y) Ort, int Block, bool Abriss);

/// <summary>Ein Gang quer zu den Blöcken, auf dem Reach Stacker die Gasse wechseln. x gilt im Koordinatenkreuz der Blöcke.</summary>
public readonly record struct Quergang(int Terminal, Achse Achse, int X);

/// <summary>Eine Straße, über die ein Quergang führt.</summary>
/// <param name="Y">Straßenmitte.</param>
/// <param name="Halb">So weit liegen die Spuren von der Mitte weg.</param>
/// <param name="Stellen">Je Fahrspur die Strecke und die Stelle, an der er sie kreuzt.</param>
public sealed record Querung(int Y, int Halb, (int Strecke, int Stelle)[] Stellen);

/// <summary>Grundfläche eines Bauwerks, damit sich nichts überlappt. Ohne einspringende Ecken.</summary>
public sealed class Koerper(int werk, Werkart art, (int X, int Y)[] ecken, int nr = -1)
{
    public int Werk => werk;
    public Werkart Art => art;
    /// <summary>Bei Straßen die Nummer des Straßenstücks.</summary>
    public int Nr => nr;
    public (int X, int Y)[] Ecken => ecken;
    public (int X0, int Y0, int X1, int Y1) Rahmen { get; } = Um(ecken);

    private static (int, int, int, int) Um((int X, int Y)[] e)
    {
        var r = (X0: int.MaxValue, Y0: int.MaxValue, X1: int.MinValue, Y1: int.MinValue);
        foreach (var (x, y) in e) r = (Math.Min(r.X0, x), Math.Min(r.Y0, y), Math.Max(r.X1, x), Math.Max(r.Y1, y));
        return r;
    }

    public bool Stoesst(Koerper b) =>
        Rahmen.X0 < b.Rahmen.X1 && b.Rahmen.X0 < Rahmen.X1 && Rahmen.Y0 < b.Rahmen.Y1 && b.Rahmen.Y0 < Rahmen.Y1 && Geometrie.Stoesst(ecken, b.Ecken);
}

/// <summary>
/// Der Hafen, wie er gerade gebaut ist, fertig ausgerechnet aus den Bauwerken: Fahrspuren, Buchten, Liegeplätze, Schiffswege, Gelände.
/// Steht fest. Wird gebaut, entsteht ein neuer, und der Betrieb zieht um.
/// </summary>
public sealed partial class Hafenplan
{
    public Vorgaben Vorgaben { get; private init; } = null!;
    public IReadOnlyList<Bauwerk> Werke { get; private init; } = [];
    /// <summary>Höhe je Rasterpunkt der Karte.</summary>
    public int[] Hoehen { get; private init; } = [];
    public Netz Netz { get; private init; } = null!;
    public Kaiplatz[] Kais { get; private init; } = [];
    /// <summary>Je Kaikante: Sie ist lang genug für ein Schiff, aber es kommt keines hin.</summary>
    public bool[] OhneAnlauf { get; private init; } = [];
    public Terminalplatz[] Terminals { get; private init; } = [];
    public Block[] Bloecke { get; private init; } = [];
    public Haldenplatz[] Halden { get; private init; } = [];
    public Kranplatz[] Krane { get; private init; } = [];
    public Liegekante[] Kanten { get; private init; } = [];
    public Kranbahn[] Bahnen { get; private init; } = [];
    public Standplatz[] Staende { get; private init; } = [];

    /// <summary>An so vielen Stellen hintereinander wird ein Schiff mit dieser Ware gelöscht: bei Containern je Bucht eine.</summary>
    public int Ladepunkte(string ware) => ware == Vorgaben.Container ? Vorgaben.SchiffBuchten : 5;
    /// <summary>So weit liegt eine davon vor der Schiffsmitte.</summary>
    public int Ladepunkt(string ware, int i) => ware == Vorgaben.Container ? Vorgaben.SchiffErsteBucht + i * Vorgaben.SchiffBuchtabstand : Vorgaben.Laderaum.Mitte + (i - 2) * Vorgaben.Laderaum.Laenge / 6;

    /// <summary>Erreicht ein Kran von diesem Standplatz aus diese Ladestelle, wenn das Schiff dort liegt?</summary>
    public bool Reicht(int stand, int kante, int stelle, int punkt) =>
        Staende[stand].Kai == Kanten[kante].Kai && Math.Abs(stelle + Ladepunkt(Kanten[kante].Ware, punkt) - Kanten[kante].Stelle(Staende[stand].X)) <= Kranreich;

    /// <summary>Erreicht er wenigstens eine?</summary>
    public bool ReichtAn(int stand, int kante, int stelle)
    {
        var k = Kanten[kante];
        if (Staende[stand].Kai != k.Kai) return false;
        // Wird in jedem Takt für jeden Kran gefragt, deshalb steht alles Gleichbleibende vor der Schleife
        int weit = stelle - k.Stelle(Staende[stand].X), erster = Ladepunkt(k.Ware, 0), zahl = Ladepunkte(k.Ware);
        if (Math.Abs(weit + erster) <= Kranreich) return true;
        for (int i = 1; i < zahl; i++) if (Math.Abs(weit + Ladepunkt(k.Ware, i)) <= Kranreich) return true;
        return false;
    }
    public Abstellplatz[] Abstellplaetze { get; private init; } = [];
    public Torplatz[] Tore { get; private init; } = [];
    public Geraet[] Stapler { get; private init; } = [];
    public Geraet[] Zugmaschinen { get; private init; } = [];
    public Quergang[] Gaenge { get; private init; } = [];
    public IReadOnlyList<Koerper> Koerper { get; private init; } = [];
    private (int Gang, Querung[] Querungen)[][] _verbindungen = []; // je Paar von Blöcken

    /// <summary>Lager werden durchgezählt: erst die Blöcke, dann die Halden.</summary>
    public int Lager(int halde) => Bloecke.Length + halde;

    /// <summary>Strecken vom Kartenrand und zum Kartenrand: Hier kommen Lkw auf die Karte und verlassen sie.</summary>
    public int[] Zufahrten { get; private init; } = [];
    public int[] Ausfahrten { get; private init; } = [];

    /// <summary>Gänge, durch die ein Reach Stacker von einem Block in den anderen kommt, mit den Straßen dazwischen.</summary>
    public (int Gang, Querung[] Querungen)[] Verbindungen(int vonBlock, int nachBlock) => _verbindungen[vonBlock * Bloecke.Length + nachBlock];

    /// <summary>Kommt er überhaupt dorthin?</summary>
    public bool Erreicht(int vonBlock, int nachBlock) => Bloecke[vonBlock].Gasse == Bloecke[nachBlock].Gasse || Verbindungen(vonBlock, nachBlock).Length > 0;

    /// <summary>
    /// Der nächste Block auf dem Weg eines Reach Stackers zu diesem Ziel, oder -1, wenn er nie dorthin kommt.
    /// Meist ist es das Ziel selbst. Führt kein Quergang direkt hin, geht es über andere Blöcke.
    /// </summary>
    public int Schritt(int vonBlock, int nachBlock)
    {
        if (Erreicht(vonBlock, nachBlock)) return nachBlock;
        // Vom Ziel aus rückwärts suchen
        var dran = new List<int> { nachBlock };
        for (int i = 0; i < dran.Count; i++)
            for (int b = 0; b < Bloecke.Length; b++)
            {
                if (dran.Contains(b) || !Erreicht(b, dran[i])) continue;
                if (b == vonBlock) return dran[i];
                dran.Add(b);
            }
        return -1;
    }

    private const int Staplerkurve = 6_000;

    /// <summary>
    /// Weg eines Reach Stackers von einem Block zum anderen, im Koordinatenkreuz der Blöcke: die eigene Gasse entlang, durch den Quergang, in die andere Gasse.
    /// Das Zurücksetzen am Anfang und das Ansetzen am Ende gehören nicht dazu.
    /// </summary>
    public Linie Wechselweg(int vonBlock, int vonX, int nachBlock, int nachX, int gang)
    {
        int g = Gaenge[gang].X, y0 = Bloecke[vonBlock].GasseY, y1 = Bloecke[nachBlock].GasseY;
        int d0 = g > vonX ? 1 : -1, d1 = nachX > g ? 1 : -1, dy = y1 > y0 ? 1 : -1;
        const int r = Staplerkurve, griff = r * 552 / 1000;
        return new Linie([
            (vonX - d0 * Block.Bogen, y0),
            .. Linie.Bogen((g - d0 * r, y0), (d0 * 1000, 0), (g, y0 + dy * r), (0, dy * 1000), griff, 8),
            .. Linie.Bogen((g, y1 - dy * r), (0, dy * 1000), (g + d1 * r, y1), (d1 * 1000, 0), griff, 8),
            (nachX - d1 * Block.Bogen, y1)]);
    }

    /// <summary>Alle Lager, Geräte, Abstellplätze und Krane in diesem Terminal, nach ihren Nummern. Straßen, Tore und Licht gehören nicht dazu.</summary>
    public List<int> Inhalt(int terminal)
    {
        var werke = new List<int>();
        void Dazu(int t, int werk) { if (t >= 0 && Terminals[t].Werk == terminal && !werke.Contains(werk)) werke.Add(werk); }
        foreach (var b in Bloecke) Dazu(b.Terminal, b.Werk);
        foreach (var h in Halden) Dazu(h.Terminal, h.Werk);
        foreach (var k in Krane) Dazu(k.Terminal, k.Werk);
        foreach (var a in Abstellplaetze) Dazu(a.Terminal, a.Werk);
        foreach (var g in Stapler) Dazu(g.Terminal, g.Werk);
        foreach (var g in Zugmaschinen) Dazu(g.Terminal, g.Werk);
        return werke;
    }

    /// <summary>Das Stück dieser Straße zwischen zwei Kreuzungen, das dem Punkt am nächsten liegt: seine Nummer im Netz, oder -1.</summary>
    public int Abschnitt(int werk, (int X, int Y) p)
    {
        int beste = -1, nah = int.MaxValue;
        for (int i = 0; i < Netz.Strassen.Count; i++)
        {
            if (Netz.Strassen[i].Werk != werk) continue;
            int weit = Mittellinie(i).Fuss(p.X, p.Y).Abstand;
            if (weit < nah) (nah, beste) = (weit, i);
        }
        return beste;
    }

    /// <summary>So nah muss eine Straße an einer anderen enden, damit sie von selbst anschließt.</summary>
    public const int Andockweite = 9_000;

    /// <summary>Endet eine neue Straße knapp neben einer Kreuzung oder einer anderen Straße, schließt sie dort an. Fahrwege zählen nicht: Die richten sich nach den Straßen, nicht umgekehrt.</summary>
    internal (int X, int Y) Angedockt((int X, int Y) p)
    {
        int nah = Andockweite;
        var ziel = p;
        var fest = new bool[Netz.Knoten.Count];
        foreach (var s in Netz.Strassen) if (s.Fahrweg == 0) fest[s.Von] = fest[s.Nach] = true;
        for (int i = 0; i < fest.Length; i++)
        {
            var k = Netz.Knoten[i];
            if (!fest[i] || Math.Abs((long)k.X - p.X) > nah || Math.Abs((long)k.Y - p.Y) > nah || k.Rand) continue;
            int weit = Linie.Abstand(k.X, k.Y, p.X, p.Y);
            if (weit < nah) (nah, ziel) = (weit, (k.X, k.Y));
        }
        if (nah < Andockweite) return ziel;
        for (int i = 0; i < Netz.Strassen.Count; i++)
        {
            if (Netz.Strassen[i].Fahrweg > 0) continue;
            var mitte = Mittellinie(i);
            var (stelle, weit) = mitte.Fuss(p.X, p.Y);
            if (weit < nah) (nah, ziel) = (weit, mitte.Ort(stelle));
        }
        return ziel;
    }

    private Linie Mittellinie(int strasse)
    {
        var s = Netz.Strassen[strasse];
        return s.Mitte ?? new Linie([(Netz.Knoten[s.Von].X, Netz.Knoten[s.Von].Y), (Netz.Knoten[s.Nach].X, Netz.Knoten[s.Nach].Y)]);
    }

    /// <summary>
    /// Teilt eine Straße an den Enden dieses Abschnitts: was davor liegt, der Abschnitt selbst, was danach kommt. Davor und danach sind null, wo die Straße ohnehin endet.
    /// </summary>
    internal (int[]? Davor, int[] Selbst, int[]? Danach) Teile(int strasse)
    {
        var s = Netz.Strassen[strasse];
        var w = Array.Find([.. Werke], w => w.Nr == s.Werk)!;
        bool erstes = true, letztes = true;
        foreach (var t in Netz.Strassen) if (t.Werk == s.Werk) (erstes, letztes) = (erstes && t.Ab >= s.Ab, letztes && t.Ab <= s.Ab);
        (int X, int Y) a = (Netz.Knoten[s.Von].X, Netz.Knoten[s.Von].Y), b = (Netz.Knoten[s.Nach].X, Netz.Knoten[s.Nach].Y);
        if (!w.Kurve)
        {
            int[] Gerade((int X, int Y) p, (int X, int Y) q) => [p.X, p.Y, q.X, q.Y, .. w.Zahlen[4..8]];
            return (erstes ? null : Gerade(w.Punkt(0), a), Gerade(erstes ? w.Punkt(0) : a, letztes ? w.Punkt(1) : b), letztes ? null : Gerade(b, w.Punkt(1)));
        }
        var kurve = new Linie(Kurvenpunkte(w));
        int t0 = erstes ? 0 : Anteil(kurve, a), t1 = letztes ? Ganz : Anteil(kurve, b);
        return (erstes ? null : Teilkurve(w, 0, t0, w.Punkt(0), a), Teilkurve(w, t0, t1, erstes ? w.Punkt(0) : a, letztes ? w.Punkt(1) : b), letztes ? null : Teilkurve(w, t1, Ganz, b, w.Punkt(1)));
    }

    private const int Kurventeile = 24, Ganz = Kurventeile * 1_000; // So fein wird gemessen, wo auf einer Kurve eine Kreuzung liegt

    /// <summary>Punkte auf der Mitte einer kurvigen Straße.</summary>
    private static List<(int X, int Y)> Kurvenpunkte(Bauwerk w)
    {
        (int X, int Y) a = w.Punkt(0), b = w.Punkt(1), g = w.Punkt(4), h = w.Punkt(5);
        var punkte = new List<(int X, int Y)>();
        const long n = Kurventeile;
        for (long i = 0; i <= n; i++)
        {
            long r = n - i, k0 = r * r * r, k1 = 3 * r * r * i, k2 = 3 * r * i * i, k3 = i * i * i;
            punkte.Add(((int)((k0 * a.X + k1 * g.X + k2 * h.X + k3 * b.X) / (n * n * n)), (int)((k0 * a.Y + k1 * g.Y + k2 * h.Y + k3 * b.Y) / (n * n * n))));
        }
        return punkte;
    }

    private static int Anteil(Linie kurve, (int X, int Y) p)
    {
        long bestens = long.MaxValue;
        int teil = 0;
        for (int i = 0; i + 1 < kurve.Punkte; i++)
        {
            var stueck = new Linie([kurve.Punkt(i), kurve.Punkt(i + 1)]);
            var (stelle, weit) = stueck.Fuss(p.X, p.Y);
            if (weit < bestens) (bestens, teil) = (weit, i * 1_000 + (int)(stelle * 1_000L / stueck.Laenge));
        }
        return teil;
    }

    /// <summary>Das Stück einer Kurve zwischen zwei Anteilen ist wieder eine Kurve mit zwei Griffen (Verfahren von de Casteljau).</summary>
    private static int[] Teilkurve(Bauwerk w, int t0, int t1, (int X, int Y) von, (int X, int Y) bis)
    {
        (int X, int Y)[] p = [w.Punkt(0), w.Punkt(4), w.Punkt(5), w.Punkt(1)];
        (int X, int Y) Misch(int a, int b, int c)
        {
            var q = ((int X, int Y)[])p.Clone();
            int[] t = [a, b, c];
            for (int stufe = 0; stufe < 3; stufe++)
                for (int i = 0; i + stufe < 3; i++) q[i] = ((int)(q[i].X + ((long)q[i + 1].X - q[i].X) * t[stufe] / Ganz), (int)(q[i].Y + ((long)q[i + 1].Y - q[i].Y) * t[stufe] / Ganz));
            return q[0];
        }
        var (g, h) = (Misch(t0, t0, t1), Misch(t0, t1, t1));
        return [von.X, von.Y, bis.X, bis.Y, .. w.Zahlen[4..8], g.X, g.Y, h.X, h.Y];
    }

    /// <summary>Das Terminal, in dem dieser Punkt liegt, oder -1.</summary>
    public int TerminalAn((int X, int Y) p)
    {
        for (int i = 0; i < Terminals.Length; i++) if (Geometrie.Innen(Terminals[i].Rand, p.X, p.Y)) return i;
        return -1;
    }
}
