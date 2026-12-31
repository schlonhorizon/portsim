using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

/// <summary>Ein gedrehtes Rechteck: Mitte, Richtung, halbe Länge, halbe Breite.</summary>
/// <param name="Durch">Auf welchen Karten es kein Hindernis ist, siehe Flaeche.Karte.</param>
public readonly record struct Rechteck(int X, int Y, int Winkel, int HalbLang, int HalbBreit, string Was, int Durch = 0)
{
    public static Rechteck Von(int x0, int y0, int x1, int y1, string was) => new((x0 + x1) / 2, (y0 + y1) / 2, 0, (x1 - x0) / 2, (y1 - y0) / 2, was);

    public int Abstand(int px, int py)
    {
        long dx = px - X, dy = py - Y, c = Zahl.Cos(Winkel), s = Zahl.Sin(Winkel);
        long a = Math.Abs((dx * c + dy * s) >> Zahl.Bits) - HalbLang, b = Math.Abs((dy * c - dx * s) >> Zahl.Bits) - HalbBreit;
        if (a <= 0 && b <= 0) return 0;
        if (a <= 0) return (int)b;
        if (b <= 0) return (int)a;
        return (int)Zahl.Wurzel(a * a + b * b);
    }

    /// <summary>Halbe Ausdehnung in x und y.</summary>
    public (int X, int Y) Halb()
    {
        long c = Math.Abs(Zahl.Cos(Winkel)), s = Math.Abs(Zahl.Sin(Winkel));
        return ((int)((HalbLang * c + HalbBreit * s) >> Zahl.Bits) + 1, (int)((HalbLang * s + HalbBreit * c) >> Zahl.Bits) + 1);
    }

    /// <summary>Überdecken sich zwei Rechtecke, wenn dieses ringsum um rand wächst?</summary>
    public bool Trifft(in Rechteck b, int rand)
    {
        long dx = b.X - X, dy = b.Y - Y, ac = Zahl.Cos(Winkel), az = Zahl.Sin(Winkel), bc = Zahl.Cos(b.Winkel), bs = Zahl.Sin(b.Winkel);
        long cc = Math.Abs(ac * bc + az * bs) >> Zahl.Bits, cs = Math.Abs(az * bc - ac * bs) >> Zahl.Bits, al = HalbLang + rand, ab = HalbBreit + rand;
        if (Math.Abs(dx * ac + dy * az) > (al << Zahl.Bits) + b.HalbLang * cc + b.HalbBreit * cs) return false;
        if (Math.Abs(dy * ac - dx * az) > (ab << Zahl.Bits) + b.HalbLang * cs + b.HalbBreit * cc) return false;
        if (Math.Abs(dx * bc + dy * bs) > ((long)b.HalbLang << Zahl.Bits) + al * cc + ab * cs) return false;
        return Math.Abs(dy * bc - dx * bs) <= ((long)b.HalbBreit << Zahl.Bits) + al * cs + ab * cc;
    }
}

/// <summary>
/// Kran: unter dem Haken. Boden: Container stehen dort auf dem Boden. Lager und Stapler: Lkw und Reach Stacker in der Gasse. Feld: Stapel im Portalhubwagen-Lager.
/// Uebergabe und Ueber: Lkw auf seinem festen Platz und der Portalhubwagen darüber. Laden: Lkw oder Muldenkipper an der Halde. Schaufel und Kippen: Radlader. Abkippen: Muldenkipper.
/// </summary>
public enum Platzart { Kran, Kranschlange, Boden, Lager, Stapler, Feld, Uebergabe, Ueber, Laden, Schaufel, Kippen, Abkippen, Stellplatz, Heim, Einfahrt, Ausfahrt }

/// <summary>Ein Ort, an dem ein Fahrzeug stehen darf, solange es will. Punkt und Richtung gelten für die Mitte der Ladung.</summary>
public sealed class Halteplatz
{
    public required int Nummer { get; init; }
    public required Platzart Art { get; init; }
    public required int X { get; init; }
    public required int Y { get; init; }
    public required int Winkel { get; init; }
    /// <summary>Nummer des Bauwerks, zu dem der Platz gehört.</summary>
    public required int Werk { get; init; }
    /// <summary>Welche Fahrzeugarten hier stehen dürfen, ein Bit je Art.</summary>
    public required int Arten { get; init; }
    /// <summary>Beim Lagerplatz der Platz des Reach Stackers davor und umgekehrt.</summary>
    public int Partner { get; internal set; } = -1;
    /// <summary>Plätze, die nicht zugleich besetzt sein können, weil sie sich überdecken.</summary>
    public Menge Konflikt;
    /// <summary>Lagerplätze, die dem Reach Stacker hier im Weg wären oder denen er im Weg wäre.</summary>
    public Menge Stoert;

    public bool Nimmt(int art) => (Arten >> art & 1) != 0;
    /// <summary>Alle Arten eines Platzes gehören zur selben Klasse. Für zwei Klassen an einer Stelle gibt es zwei Plätze.</summary>
    public int Klasse => Fahrzeugart.KlasseVon(System.Numerics.BitOperations.TrailingZeroCount(Arten));
    public Lage Lage(Fahrzeugart a) => new(X + Zahl.Mal(a.VorLadung, Zahl.Cos(Winkel)), Y + Zahl.Mal(a.VorLadung, Zahl.Sin(Winkel)), Winkel & 65535, Winkel & 65535);

    /// <summary>Der Umriss des größten Fahrzeugs, das dort stehen darf.</summary>
    public Rechteck Umriss()
    {
        var (vorn, hinten, halb) = Klasse switch
        {
            Fahrzeugart.KlasseStapler => (4500, -7300, 3025), Fahrzeugart.KlassePortal => (5150, -5150, 2450), Fahrzeugart.KlasseGelenk => (5200, -5200, 1715), _ => (10_200, -6300, 1275),
        };
        int m = (vorn + hinten) / 2;
        return new Rechteck(X + Zahl.Mal(m, Zahl.Cos(Winkel)), Y + Zahl.Mal(m, Zahl.Sin(Winkel)), Winkel, (vorn - hinten) / 2, halb, "Platz");
    }
}

/// <summary>
/// Hier geht der Weg eines Bauwerks in die freie Fläche über. Der Punkt gilt für den Bezugspunkt des Fahrzeugs, der Anhänger steht gerade.
/// Hinein heißt: Von außen kommt man hier an.
/// </summary>
/// <param name="Platz">Liegt das Tor direkt auf einem Halteplatz, dessen Nummer.</param>
/// <param name="Spur">Liegt tief in einer engen Spur.</param>
/// <param name="Reserve">Zählt nur, wenn der Platz über die gewöhnlichen Tore nicht zu erreichen ist.</param>
public readonly record struct Tor(int Klasse, bool Hinein, int X, int Y, int Winkel, int Platz = -1, bool Spur = false, bool Reserve = false)
{
    public Lage Lage => new(X, Y, Winkel & 65535, Winkel & 65535);
}

/// <summary>Ein Wegstück, das ein Bauwerk selbst mitbringt. Zahlen ab 0 sind Plätze, darunter Tore: -1 ist Tor 0.</summary>
/// <param name="Rueckwaerts">Rückwärts einsetzen: Gerechnet wird der Weg hinaus, gefahren wird er andersherum.</param>
public readonly record struct Innenweg(int Von, int Nach, bool Rueckwaerts = false);

public enum Werkart { Lager, Portallager, Halde, Kran, Parkplatz, Heime, Zufahrt, Hindernis }

/// <summary>
/// Ein Bauwerk mit allem, was es mitbringt: Hindernisse, Halteplätze, Tore und welche Wegstücke es im Inneren braucht.
/// Es weiß nichts von seiner Umgebung.
/// </summary>
public sealed class Bauwerk
{
    public required int Nummer { get; init; }
    public required Werkart Art { get; init; }
    public List<Rechteck> Fest { get; } = [];
    /// <summary>Was das Bauwerk für sich beansprucht. Andere dürfen hier nicht bauen.</summary>
    public List<Rechteck> Umrisse { get; } = [];
    public List<Halteplatz> Plaetze { get; } = [];
    public List<Tor> Tore { get; } = [];
    public List<Innenweg> Innen { get; } = [];
    /// <summary>In diesen Flächen fährt niemand hindurch, der hier nichts zu tun hat.</summary>
    public List<Rechteck> Gassen { get; } = [];
    /// <summary>Die Plätze liegen in einer Spur hintereinander. Wer weiter vorn steht, versperrt sie.</summary>
    public bool Hintereinander { get; init; }
    private int _x, _y, _w;
    private Func<int> _nummern = () => throw new InvalidOperationException();

    private (int X, int Y) Welt(int u, int v) => (_x + Zahl.Mal(u, Zahl.Cos(_w)) - Zahl.Mal(v, Zahl.Sin(_w)), _y + Zahl.Mal(u, Zahl.Sin(_w)) + Zahl.Mal(v, Zahl.Cos(_w)));

    private Rechteck Kasten(int u0, int v0, int u1, int v1, string was, int durch = 0)
    {
        var (x, y) = Welt((u0 + u1) / 2, (v0 + v1) / 2);
        return new Rechteck(x, y, _w, (u1 - u0) / 2, (v1 - v0) / 2, was, durch);
    }

    private int Platz(Platzart art, int u, int v, int winkel, int arten)
    {
        var (x, y) = Welt(u, v);
        Plaetze.Add(new Halteplatz { Nummer = _nummern(), Art = art, X = x, Y = y, Winkel = _w + winkel & 65535, Werk = Nummer, Arten = arten });
        return Plaetze.Count - 1;
    }

    private int NeuesTor(int klasse, bool hinein, int u, int v, int winkel, bool spur = false)
    {
        var (x, y) = Welt(u, v);
        Tore.Add(new Tor(klasse, hinein, x, y, _w + winkel & 65535, -1, spur));
        return -Tore.Count;
    }

    /// <summary>Tor direkt am Platz, für alle ohne eigenes Tor: Der Weg im Inneren ist dann nur noch geradeaus.</summary>
    private void Direkt(int platz, int klasse, bool hinein, bool hinaus, bool reserve = false)
    {
        var p = Plaetze[platz];
        // Der Lkw rollt 0,75 m weiter vor als die Zugmaschine. Hinein endet der gemeinsame Weg bei der Zugmaschine, hinaus beginnt er beim Lkw.
        if (hinein) { Tore.Add(TorAn(p, klasse, true, klasse == Fahrzeugart.Gespann ? 4950 : 0) with { Reserve = reserve }); Innen.Add(new(-Tore.Count, platz)); }
        if (hinaus) { Tore.Add(TorAn(p, klasse, false, klasse == Fahrzeugart.Gespann ? 5700 : 0) with { Reserve = reserve }); Innen.Add(new(platz, -Tore.Count)); }
        static Tor TorAn(Halteplatz p, int klasse, bool hinein, int vor) => new(klasse, hinein, p.X + Zahl.Mal(vor, Zahl.Cos(p.Winkel)), p.Y + Zahl.Mal(vor, Zahl.Sin(p.Winkel)), p.Winkel, p.Nummer);
    }

    private const int NurZug = 1 << Fahrzeugart.Zug, NurLkw = 1 << Fahrzeugart.Lkw, Beide = NurZug | NurLkw, NurStapler = 1 << Fahrzeugart.Stapler, NurPortal = 1 << Fahrzeugart.Portal,
        NurKipper = 1 << Fahrzeugart.Kipper, NurMulde = 1 << Fahrzeugart.Mulde, NurRadlader = 1 << Fahrzeugart.Radlader;

    /// <summary>
    /// Ein Containerlager für Reach Stacker, in beliebigem Winkel. Von unten nach oben wechseln sich Stapel und Gassen ab.
    /// In jeder Gasse wird an beiden Seiten umgeladen, das Lager liegt immer rechts vom Lkw.
    /// Ist die Breite eines Stapels 0, fehlt er: Dann wird die Gasse nur von einer Seite bedient.
    /// </summary>
    public static Bauwerk Lager(int nr, Func<int> nummern, int x, int y, int winkel, int laenge, int[] stapel, int gasse, int[] plaetze)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Lager, _x = x, _y = y, _w = winkel, _nummern = nummern };
        int gesamt = gasse * (stapel.Length - 1), mund = laenge / 2 - 3000;
        foreach (int s in stapel) gesamt += s;
        b.Umrisse.Add(b.Kasten(-laenge / 2, -gesamt / 2, laenge / 2, gesamt / 2, "Lager"));
        int v = -gesamt / 2;
        for (int i = 0; i < stapel.Length; i++)
        {
            if (stapel[i] > 0) b.Fest.Add(b.Kasten(-mund, v, mund, v + stapel[i], "Stapel"));
            v += stapel[i];
            if (i == stapel.Length - 1) break;
            b.Gassen.Add(b.Kasten(-mund, v, mund, v + gasse, "Gasse"));
            b.Gasse(v, gasse, mund, plaetze, stapel[i] > 0, stapel[i + 1] > 0);
            v += gasse;
        }
        return b;
    }

    private void Gasse(int v0, int gasse, int mund, int[] plaetze, bool unten, bool oben)
    {
        const int spur = 1200 + 1275, stapler = spur + 1275 + 1200 + 4500;
        int mitte = Math.Min(7000, gasse / 2);
        var arbeit = new List<int>();
        for (int seite = 0; seite < 2; seite++)
        {
            if (seite == 0 ? !unten : !oben) continue;
            int vz = seite == 0 ? 1 : -1, w = seite == 0 ? 0 : Zahl.Halb;
            int V(int d) => seite == 0 ? v0 + d : v0 + gasse - d;
            // So tief in der Gasse steht der Anhänger nach dem Einbiegen wieder gerade. Weiter hinten liegende Plätze erreicht man von hier.
            int tief = -mund + 20_000, hinein = 0;
            int hinaus = NeuesTor(Fahrzeugart.Gespann, false, vz * (mund + 6000), V(mitte), w);
            foreach (int u in plaetze)
            {
                int a = Platz(Platzart.Lager, vz * u, V(spur), w, Beide), s = Platz(Platzart.Stapler, vz * u, V(stapler), seite == 0 ? -Zahl.Viertel : Zahl.Viertel, NurStapler);
                (Plaetze[a].Partner, Plaetze[s].Partner) = (Plaetze[s].Nummer, Plaetze[a].Nummer);
                arbeit.Add(s);
                if (u + 4950 < tief + 18_000) Direkt(a, Fahrzeugart.Gespann, true, false);
                else
                {
                    if (hinein == 0) hinein = NeuesTor(Fahrzeugart.Gespann, true, vz * tief, V(mitte), w);
                    Innen.Add(new(hinein, a));
                    Direkt(a, Fahrzeugart.Gespann, true, false, true);
                }
                // Kurz vor dem Ende reicht der Platz nicht mehr, um erst zur Mitte zu ziehen
                if (u + 5700 > mund - 30_000) Direkt(a, Fahrzeugart.Gespann, false, true); else { Innen.Add(new(a, hinaus)); Direkt(a, Fahrzeugart.Gespann, false, true, true); }
            }
        }
        foreach (int ende in new[] { -1, 1 })
        {
            int w = ende < 0 ? 0 : Zahl.Halb;
            int rein = NeuesTor(Fahrzeugart.KlasseStapler, true, ende * (mund + 4000), v0 + gasse / 2, w), raus = NeuesTor(Fahrzeugart.KlasseStapler, false, ende * (mund + 6000), v0 + gasse / 2, w + Zahl.Halb);
            foreach (int s in arbeit) { Innen.Add(new(rein, s)); Innen.Add(new(s, raus)); }
        }
        foreach (int s in arbeit) foreach (int t in arbeit) if (s != t) Innen.Add(new(s, t));
    }

    /// <summary>
    /// Kranplatz am Kai. u läuft am Kai entlang, v vom Wasser ins Land, v = 0 ist die Kaikante. Der Kran steht auf seinen Stützen, dahinter liegen zwei Ladespuren.
    /// Der Containerkran hat dahinter noch drei Plätze, auf denen er Container für Portalhubwagen auf den Boden stellt.
    /// Beim Greiferkran nimmt jede Spur einen Kipp-Lkw oder einen Muldenkipper, aber nie beide zugleich.
    /// </summary>
    public static Bauwerk Kran(int nr, Func<int> nummern, int x, int y, int winkel, bool greifer)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Kran, _x = x, _y = y, _w = winkel, _nummern = nummern };
        b.Fest.Add(b.Kasten(-Kranmass.Halb, Kranmass.Vorn, Kranmass.Halb, Kranmass.Vorn + 2 * Kranmass.Halb, "Kran"));
        b.Umrisse.Add(b.Kasten(-38_000, 0, 14_000, 29_000, "Kranplatz"));
        int[] spuren = [Kranmass.Spur1, Kranmass.Spur2];
        int zug = greifer ? NurKipper : NurZug;
        // Jede Spur hat eigene Tore. Mit gemeinsamen müsste, wer vorn herausfährt, vor dem Nachbarn vorbei.
        foreach (int v in spuren)
        {
            int rein = b.NeuesTor(Fahrzeugart.Gespann, true, -38_000, v, 0), raus = b.NeuesTor(Fahrzeugart.Gespann, false, 22_000, v, 0);
            int p = b.Platz(Platzart.Kran, 0, v, 0, zug), q = b.Platz(Platzart.Kranschlange, -28_000, v, 0, zug);
            b.Innen.Add(new(rein, p));
            b.Innen.Add(new(rein, q));
            b.Innen.Add(new(q, p));
            b.Innen.Add(new(p, raus));
            b.Innen.Add(new(q, raus));
            b.Direkt(p, Fahrzeugart.Gespann, true, true, true);
            if (!greifer) continue;
            int m = b.Platz(Platzart.Kran, 2000, v, 0, NurMulde), n = b.Platz(Platzart.Kranschlange, -26_000, v, 0, NurMulde);
            int rein2 = b.NeuesTor(Fahrzeugart.KlasseGelenk, true, -34_000, v, 0), raus2 = b.NeuesTor(Fahrzeugart.KlasseGelenk, false, 16_000, v, 0);
            b.Innen.Add(new(rein2, m));
            b.Innen.Add(new(rein2, n));
            b.Innen.Add(new(n, m));
            b.Innen.Add(new(m, raus2));
            b.Innen.Add(new(n, raus2));
        }
        if (greifer) return b;
        for (int i = -1; i <= 1; i++) b.Gerade(b.Platz(Platzart.Boden, i * 6500, Kranmass.Boden, -Zahl.Viertel, NurPortal), i * 6500, Kranmass.Boden, -Zahl.Viertel, 14_000);
        b.Umrisse.Add(b.Kasten(-9500, 29_000, 9500, Kranmass.Boden + 6000, "Übergabe"));
        return b;
    }

    /// <summary>Geräte fahren gerade auf ihren Platz und rückwärts auf derselben Linie wieder weg.</summary>
    private void Gerade(int platz, int u, int v, int winkel, int weit)
    {
        int klasse = Plaetze[platz].Klasse, tu = u - Zahl.Mal(weit, Zahl.Cos(winkel)), tv = v - Zahl.Mal(weit, Zahl.Sin(winkel));
        int rein = NeuesTor(klasse, true, tu, tv, winkel), raus = NeuesTor(klasse, false, tu, tv, winkel);
        Innen.Add(new(rein, platz));
        Innen.Add(new(platz, raus, true));
    }

    /// <summary>
    /// Portalhubwagen-Lager nach R24, Testhafen C. Unten liegen die Reihen im Abstand von 4 m, jede ist zugleich eine Spur in eine Richtung.
    /// Oben setzen Lkw rückwärts auf feste Plätze, der Portalhubwagen kommt von den Reihen her und fährt über den Auflieger.
    /// </summary>
    public static Bauwerk Portallager(int nr, Func<int> nummern, int x, int y, int winkel, int laenge, int tiefe, int reihen, int buchten, int uebergaben)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Portallager, Hintereinander = true, _x = x, _y = y, _w = winkel, _nummern = nummern };
        b.Umrisse.Add(b.Kasten(-laenge / 2, -tiefe / 2, laenge / 2, tiefe / 2, "Lager"));
        int halb = buchten * Muster.Bucht / 2, unten = -tiefe / 2 + 1000;
        b.Fest.Add(b.Kasten(-halb, unten, halb, unten + reihen * Muster.Reihe + 900, "Reihen", Flaeche.NurPortal));
        for (int r = 0; r < reihen; r++)
        {
            int v = unten + 2450 + r * Muster.Reihe, vz = r % 2 == 0 ? 1 : -1, w = vz > 0 ? 0 : Zahl.Halb;
            int rein = b.NeuesTor(Fahrzeugart.KlassePortal, true, -vz * (halb + 6500), v, w), raus = b.NeuesTor(Fahrzeugart.KlassePortal, false, vz * (halb + 6500), v, w);
            for (int i = 0; i < buchten; i++)
            {
                int p = b.Platz(Platzart.Feld, -halb + Muster.Bucht / 2 + i * Muster.Bucht, v, w, NurPortal);
                b.Innen.Add(new(rein, p));
                b.Innen.Add(new(p, raus));
            }
        }
        int c = tiefe / 2 - 11_500, u0 = -(uebergaben - 1) * 7000 / 2, spur = c + 26_000;
        var tore = new (int Raus, int Rein)[] {
            (b.NeuesTor(Fahrzeugart.Gespann, false, -u0 + 33_000, spur, 0), b.NeuesTor(Fahrzeugart.Gespann, true, -u0 + 33_000, spur, 0)),
            (b.NeuesTor(Fahrzeugart.Gespann, false, u0 - 33_000, spur, Zahl.Halb), b.NeuesTor(Fahrzeugart.Gespann, true, u0 - 33_000, spur, Zahl.Halb)) };
        for (int i = 0; i < uebergaben; i++)
        {
            int u = u0 + i * 7000, p = b.Platz(Platzart.Uebergabe, u, c, Zahl.Viertel, Beide), q = b.Platz(Platzart.Ueber, u, c, Zahl.Viertel, NurPortal);
            (b.Plaetze[p].Partner, b.Plaetze[q].Partner) = (b.Plaetze[q].Nummer, b.Plaetze[p].Nummer);
            foreach (var (raus, rein) in tore) { b.Innen.Add(new(p, raus)); b.Innen.Add(new(rein, p, true)); }
            b.Gerade(q, u, c, Zahl.Viertel, 14_000);
        }
        return b;
    }

    /// <summary>
    /// Halde mit Ladeplatz davor. v = 0 ist die offene Vorderkante der Schüttung, dahinter die Stützwand, davor arbeiten Radlader und halten Fahrzeuge.
    /// Der Lkw kommt zur Halde, nicht der Radlader zum Lkw. Links kippen Muldenkipper ab.
    /// </summary>
    public static Bauwerk Halde(int nr, Func<int> nummern, int x, int y, int winkel, int laenge, int tiefe, int stellen)
    {
        int schuettung = tiefe - Muster.Ladeplatz, vorn = tiefe / 2 - Muster.Ladeplatz;
        // Ab hier zählt v ab der Vorderkante der Schüttung
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Halde, _x = x - Zahl.Mal(vorn, Zahl.Sin(winkel)), _y = y + Zahl.Mal(vorn, Zahl.Cos(winkel)), _w = winkel, _nummern = nummern };
        b.Umrisse.Add(b.Kasten(-laenge / 2, -schuettung, laenge / 2, Muster.Ladeplatz, "Halde"));
        b.Fest.Add(b.Kasten(-laenge / 2, -schuettung, laenge / 2, 0, "Schüttung"));
        int d = b.Platz(Platzart.Abkippen, -laenge / 2 + 6000, 6500, Zahl.Viertel, NurMulde);
        int rein = b.NeuesTor(Fahrzeugart.KlasseGelenk, true, -laenge / 2 + 6000, 13_000, Zahl.Viertel), raus = b.NeuesTor(Fahrzeugart.KlasseGelenk, false, -laenge / 2 + 6000, 13_000, Zahl.Viertel);
        b.Innen.Add(new(rein, d, true));
        b.Innen.Add(new(d, raus));
        for (int i = 0; i < stellen; i++)
        {
            int u = -laenge / 2 + 26_000 + i * Muster.Ladestelle;
            int s = b.Platz(Platzart.Schaufel, u, 6500, -Zahl.Viertel, NurRadlader), k = b.Platz(Platzart.Kippen, u + 1500, 17_300, Zahl.Viertel, NurRadlader);
            b.Direkt(s, Fahrzeugart.KlasseGelenk, true, true);
            b.Direkt(k, Fahrzeugart.KlasseGelenk, true, true);
            b.Innen.Add(new(s, k));
            b.Innen.Add(new(k, s));
            int l = b.Platz(Platzart.Laden, u, 26_300, 0, NurKipper), m = b.Platz(Platzart.Laden, u + 1500, 26_500, 0, NurMulde);
            b.Direkt(l, Fahrzeugart.Gespann, true, true);
            b.Direkt(m, Fahrzeugart.KlasseGelenk, true, true);
        }
        return b;
    }

    /// <summary>Eine Reihe schräger Stellplätze. Hinein geht es von unten, hinaus nach oben, beides von beiden Seiten.</summary>
    public static Bauwerk Parkplatz(int nr, Func<int> nummern, int x, int y, int winkel, int anzahl, int arten)
    {
        const int abstand = Muster.Schraegplatz, unten = 18_000, oben = 20_000;
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Parkplatz, _x = x - Zahl.Mal(1000, Zahl.Cos(winkel)) + Zahl.Mal(1750, Zahl.Sin(winkel)), _y = y - Zahl.Mal(1000, Zahl.Sin(winkel)) - Zahl.Mal(1750, Zahl.Cos(winkel)), _w = winkel, _nummern = nummern };
        int schraeg = Zahl.Voll / 6, halb = (anzahl - 1) * abstand / 2;
        b.Umrisse.Add(b.Kasten(-halb - 5500, -6500, halb + 7500, 10_000, "Parkplatz"));
        int links = b.NeuesTor(Fahrzeugart.Gespann, true, -halb - 14_000, -unten, 0), rechts = b.NeuesTor(Fahrzeugart.Gespann, true, halb + 18_000, -unten, Zahl.Halb);
        int raus = b.NeuesTor(Fahrzeugart.Gespann, false, halb + 28_000, oben, 0), zurueck = b.NeuesTor(Fahrzeugart.Gespann, false, -halb - 12_000, oben, Zahl.Halb);
        for (int i = 0; i < anzahl; i++)
        {
            int p = b.Platz(Platzart.Stellplatz, -halb + i * abstand, 0, schraeg, arten);
            b.Innen.Add(new(links, p));
            b.Innen.Add(new(rechts, p));
            b.Innen.Add(new(p, raus));
            b.Innen.Add(new(p, zurueck));
            b.Direkt(p, Fahrzeugart.Gespann, true, true, true);
        }
        return b;
    }

    /// <summary>Stammplätze der Geräte nebeneinander. Hinein geht es vorwärts, hinaus rückwärts.</summary>
    public static Bauwerk Heime(int nr, Func<int> nummern, int x, int y, int winkel, int anzahl, int art)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Heime, _x = x, _y = y, _w = winkel, _nummern = nummern };
        int abstand = Muster.Heimabstand(art), vor = art == Fahrzeugart.Stapler ? -1400 : 0;
        b.Umrisse.Add(b.Kasten(-anzahl * abstand / 2, -Muster.Heimtiefe / 2, anzahl * abstand / 2, Muster.Heimtiefe / 2, "Stellplätze"));
        // Das Tor liegt so weit draußen, dass dort schon Abstand zu allen besetzten Stellplätzen ist. Der Reach Stacker braucht dafür mehr als die anderen.
        int weit = art == Fahrzeugart.Stapler ? 14_800 : 13_000;
        for (int i = 0; i < anzahl; i++)
        {
            int u = -(anzahl - 1) * abstand / 2 + i * abstand;
            b.Gerade(b.Platz(Platzart.Heim, u, vor, -Zahl.Viertel, 1 << art), u, vor, -Zahl.Viertel, weit);
        }
        return b;
    }

    /// <summary>Zufahrt von draußen. Der Winkel zeigt auf die Fläche, u = 0 ist der Zaun. Rechtsverkehr.</summary>
    public static Bauwerk Zufahrt(int nr, Func<int> nummern, int x, int y, int winkel, int halb)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Zufahrt, _x = x, _y = y, _w = winkel, _nummern = nummern };
        b.Umrisse.Add(b.Kasten(-Flaeche.Rand - 5000, -halb, 25_000, halb, "Straße"));
        b.Direkt(b.Platz(Platzart.Einfahrt, -13_500, -3200, 0, NurLkw | NurKipper), Fahrzeugart.Gespann, false, true);
        b.Direkt(b.Platz(Platzart.Ausfahrt, -12_500, 3200, Zahl.Halb, NurLkw | NurKipper), Fahrzeugart.Gespann, true, false);
        return b;
    }

    public static Bauwerk Hindernis(int nr, params Rechteck[] was)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Hindernis };
        b.Fest.AddRange(was);
        b.Umrisse.AddRange(was);
        return b;
    }
}

/// <summary>Maße am Kranplatz, gemessen von der Kaikante. Der Kran ist ein LHM 550: Stützen 13,5 × 13,5 m (Steckbrief).</summary>
public static class Kranmass
{
    public const int Vorn = 2500, Halb = 6750, Spur1 = 20_000, Spur2 = 25_000, Boden = 36_000;
    /// <summary>Drehpunkt des Krans.</summary>
    public const int Mitte = Vorn + Halb;
}
