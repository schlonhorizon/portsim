using System;
using System.Collections.Generic;

namespace Portsim.Umbauversuch;

/// <summary>Ein gedrehtes Rechteck: Mitte, Richtung, halbe Länge, halbe Breite.</summary>
public readonly record struct Rechteck(int X, int Y, int Winkel, int HalbLang, int HalbBreit, string Was)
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

public enum Platzart { Kran, Kranschlange, Lager, Stapler, Stellplatz, Staplerheim, Einfahrt, Ausfahrt }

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
    public Lage Lage(Fahrzeugart a) => new(X + Zahl.Mal(a.VorLadung, Zahl.Cos(Winkel)), Y + Zahl.Mal(a.VorLadung, Zahl.Sin(Winkel)), Winkel & 65535, Winkel & 65535);

    /// <summary>Der Umriss des größten Fahrzeugs, das dort stehen darf.</summary>
    public Rechteck Umriss()
    {
        var (vorn, hinten, halb) = Nimmt(Fahrzeugart.Stapler) ? (4500, -7300, 3025) : Nimmt(Fahrzeugart.Autonom) ? (7400, -7400, 1500) : (10_200, -6300, 1275);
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

public enum Werkart { Lager, Eigenlager, Kran, Parkplatz, Staplerheime, Zufahrt, Hindernis }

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
    /// <summary>Beim Eigenlager: So viele werden zugleich bedient. Reach Stacker braucht es keine.</summary>
    public int Zugleich { get; init; } = 1;
    /// <summary>Die Plätze liegen in einer Spur hintereinander. Wer weiter vorn steht, versperrt sie.</summary>
    public bool Hintereinander { get; init; }
    /// <summary>Nimmt im Eigenlager Fahrzeuge an, die vom Kran kommen, und solche von draußen.</summary>
    public bool VomKran { get; init; } = true;
    public bool VonDraussen { get; init; } = true;

    /// <summary>Dasselbe noch einmal, verschoben und gedreht. Damit lässt sich Abgerissenes wieder hinstellen.</summary>
    public Func<int, Func<int>, int, int, int, Bauwerk>? Nochmal { get; private set; }

    private int _x, _y, _w;
    private Func<int> _nummern = () => throw new InvalidOperationException();

    private (int X, int Y) Welt(int u, int v) => (_x + Zahl.Mal(u, Zahl.Cos(_w)) - Zahl.Mal(v, Zahl.Sin(_w)), _y + Zahl.Mal(u, Zahl.Sin(_w)) + Zahl.Mal(v, Zahl.Cos(_w)));

    private Rechteck Kasten(int u0, int v0, int u1, int v1, string was)
    {
        var (x, y) = Welt((u0 + u1) / 2, (v0 + v1) / 2);
        return new Rechteck(x, y, _w, (u1 - u0) / 2, (v1 - v0) / 2, was);
    }

    /// <summary>
    /// Für Verfahren 2: dasselbe Bauwerk ohne mitgebrachte Wege. Jeder Halteplatz hat dann nur noch sein eigenes Tor, und gesucht wird jeder Weg einzeln von Platz zu Platz.
    /// Rampen, in die man rückwärts einsetzt, behalten ihr Stück.
    /// </summary>
    public Bauwerk Einzeln()
    {
        foreach (var i in Innen) if (i.Rueckwaerts) return this;
        var b = new Bauwerk { Nummer = Nummer, Art = Art, Zugleich = Zugleich, Hintereinander = Hintereinander, VomKran = VomKran, VonDraussen = VonDraussen, Nochmal = Nochmal, _x = _x, _y = _y, _w = _w };
        b.Fest.AddRange(Fest);
        b.Umrisse.AddRange(Umrisse);
        b.Gassen.AddRange(Gassen);
        b.Plaetze.AddRange(Plaetze);
        for (int i = 0; i < Plaetze.Count; i++)
        {
            var p = Plaetze[i];
            b.Direkt(i, p.Nimmt(Fahrzeugart.Stapler) ? Fahrzeugart.KlasseStapler : p.Nimmt(Fahrzeugart.Autonom) ? Fahrzeugart.KlasseAutonom : Fahrzeugart.Gespann, p.Art != Platzart.Ausfahrt, p.Art != Platzart.Einfahrt);
        }
        return b;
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

    private const int NurZug = 1 << Fahrzeugart.Zug, NurLkw = 1 << Fahrzeugart.Lkw, Beide = NurZug | NurLkw, NurStapler = 1 << Fahrzeugart.Stapler, NurAutonom = 1 << Fahrzeugart.Autonom;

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
        b.Nochmal = (n, q, dx, dy, dw) => Lager(n, q, x + dx, y + dy, winkel + dw, laenge, stapel, gasse, plaetze);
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

    /// <summary>Ein Kran am Kai mit Übergabeplätzen darunter und einer Schlange davor. Der Kai liegt oben oder unten.</summary>
    public static Bauwerk Kran(int nr, Func<int> nummern, int x, int y, int winkel, int[] uebergaben, (int U, int V)[] schlange, Rechteck? fuss)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Kran, _x = x, _y = y, _w = winkel, _nummern = nummern };
        if (fuss is Rechteck f) { b.Fest.Add(b.Kasten(f.X - f.HalbLang, f.Y - f.HalbBreit, f.X + f.HalbLang, f.Y + f.HalbBreit, "Kran")); b.Umrisse.Add(b.Fest[0]); }
        int m = 0;
        foreach (int v in uebergaben) m += v / uebergaben.Length;
        int rein = b.NeuesTor(Fahrzeugart.Gespann, true, -38_000, m, 0), raus = b.NeuesTor(Fahrzeugart.Gespann, false, 24_000, m, 0);
        var unter = new List<int>();
        foreach (int v in uebergaben)
        {
            int p = b.Platz(Platzart.Kran, 0, v, 0, NurZug);
            unter.Add(p);
            b.Innen.Add(new(rein, p));
            b.Innen.Add(new(p, raus));
            b.Umrisse.Add(b.Plaetze[p].Umriss());
        }
        if (schlange.Length == 0) return b;
        int ms = 0;
        foreach (var (_, v) in schlange) ms += v / schlange.Length;
        int raus2 = b.NeuesTor(Fahrzeugart.Gespann, false, schlange[0].U + 38_000, ms, 0);
        foreach (var (u, v) in schlange)
        {
            int p = b.Platz(Platzart.Kranschlange, u, v, 0, NurZug);
            b.Direkt(p, Fahrzeugart.Gespann, true, false);
            b.Innen.Add(new(p, raus2));
            foreach (int q in unter) b.Innen.Add(new(p, q));
            b.Umrisse.Add(b.Plaetze[p].Umriss());
        }
        return b;
    }

    /// <summary>Eine Reihe schräger Stellplätze. Hinein geht es von unten, hinaus nach oben, beides von beiden Seiten.</summary>
    public static Bauwerk Parkplatz(int nr, Func<int> nummern, int x, int y, int winkel, int anzahl, int abstand, int unten = 18_000, int oben = 20_000)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Parkplatz, _x = x, _y = y, _w = winkel, _nummern = nummern };
        int schraeg = Zahl.Voll / 6, halb = (anzahl - 1) * abstand / 2;
        b.Umrisse.Add(b.Kasten(-halb - 5500, -6500, halb + 7500, 10_000, "Parkplatz"));
        int links = b.NeuesTor(Fahrzeugart.Gespann, true, -halb - 14_000, -unten, 0), rechts = b.NeuesTor(Fahrzeugart.Gespann, true, halb + 18_000, -unten, Zahl.Halb);
        int raus = b.NeuesTor(Fahrzeugart.Gespann, false, halb + 28_000, oben, 0), zurueck = b.NeuesTor(Fahrzeugart.Gespann, false, -halb - 12_000, oben, Zahl.Halb);
        for (int i = 0; i < anzahl; i++)
        {
            int p = b.Platz(Platzart.Stellplatz, -halb + i * abstand, 0, schraeg, Beide);
            b.Innen.Add(new(links, p));
            b.Innen.Add(new(rechts, p));
            b.Innen.Add(new(p, raus));
            b.Innen.Add(new(p, zurueck));
            b.Direkt(p, Fahrzeugart.Gespann, true, true, true);
        }
        b.Nochmal = (n, q, dx, dy, dw) => Parkplatz(n, q, x + dx, y + dy, winkel + dw, anzahl, abstand, unten, oben);
        return b;
    }

    /// <summary>Stammplätze der Reach Stacker.</summary>
    public static Bauwerk Staplerheime(int nr, Func<int> nummern, IEnumerable<(int X, int Y, int Winkel)> wo)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Staplerheime, _nummern = nummern };
        foreach (var (x, y, w) in wo)
        {
            int p = b.Platz(Platzart.Staplerheim, x, y, w, NurStapler);
            b.Umrisse.Add(b.Plaetze[p].Umriss());
            b.Direkt(p, Fahrzeugart.KlasseStapler, true, true);
        }
        return b;
    }

    /// <summary>Zufahrt von draußen. Der Winkel zeigt auf die Fläche, u = 0 ist der Zaun. Rechtsverkehr.</summary>
    public static Bauwerk Zufahrt(int nr, Func<int> nummern, int x, int y, int winkel, int halb)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Zufahrt, _x = x, _y = y, _w = winkel, _nummern = nummern };
        b.Umrisse.Add(b.Kasten(-Flaeche.Rand - 5000, -halb, 25_000, halb, "Straße"));
        b.Direkt(b.Platz(Platzart.Einfahrt, -13_500, -3200, 0, Beide), Fahrzeugart.Gespann, false, true);
        b.Direkt(b.Platz(Platzart.Ausfahrt, -12_500, 3200, Zahl.Halb, Beide), Fahrzeugart.Gespann, true, false);
        return b;
    }

    public static Bauwerk Hindernis(int nr, params Rechteck[] was)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Hindernis };
        b.Fest.AddRange(was);
        b.Umrisse.AddRange(was);
        b.Nochmal = (n, q, dx, dy, dw) => Hindernis(n, Array.ConvertAll(was, r => r with { X = r.X + dx, Y = r.Y + dy, Winkel = r.Winkel + dw }));
        return b;
    }

    /// <summary>
    /// Ein Block unter einem Reifenportalkran nach R24, Testhafen B. Von unten: Radstreifen, Stapel, Ladespur, Radstreifen, Überholspur.
    /// Der Kran bedient einen nach dem anderen.
    /// </summary>
    public static Bauwerk Portalblock(int nr, Func<int> nummern, int x, int y, int winkel, int laenge, int ladespur, int[] plaetze, bool andersherum = false, bool vomKran = true)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Eigenlager, Hintereinander = true, VomKran = vomKran, _x = x, _y = y, _w = winkel, _nummern = nummern };
        int halb = laenge / 2, spur = 18_940;
        b.Umrisse.Add(b.Kasten(-halb, 0, halb, spur + ladespur + 1900, "Lager"));
        b.Fest.Add(b.Kasten(-halb, 0, halb, spur, "Stapel"));
        b.Fest.Add(b.Kasten(-halb, spur + ladespur, halb, spur + ladespur + 1900, "Kranbahn"));
        b.Gassen.Add(b.Kasten(-halb, spur, halb, spur + ladespur, "Gasse"));
        // Tief genug, dass der Anhänger schon in der Spur steht
        int vz = andersherum ? -1 : 1, w = andersherum ? Zahl.Halb : 0;
        int rein = b.NeuesTor(Fahrzeugart.Gespann, true, vz * (-halb + 20_000), spur + ladespur / 2, w, true), raus = b.NeuesTor(Fahrzeugart.Gespann, false, vz * (halb + 1000), spur + ladespur / 2, w);
        foreach (int u in plaetze)
        {
            int p = b.Platz(Platzart.Lager, vz * u, spur + ladespur / 2, w, Beide);
            b.Innen.Add(new(rein, p));
            b.Innen.Add(new(p, raus));
        }
        b.Nochmal = (n, q, dx, dy, dw) => Portalblock(n, q, x + dx, y + dy, winkel + dw, laenge, ladespur, plaetze, andersherum, vomKran);
        return b;
    }

    /// <summary>
    /// Übergabeplätze, auf die Lkw rückwärts einsetzen, bedient von Portalhubwagen oder Lagerkranen. Die Plätze liegen nebeneinander und öffnen sich nach oben.
    /// Davor verläuft eine Spur in Richtung u: Der Lkw fährt daran vorbei und setzt zurück.
    /// </summary>
    public static void Rampe(Bauwerk b, int u0, int abstand, int anzahl, int v, int spur, int art)
    {
        int raus = 0, rein = 0;
        for (int i = 0; i < anzahl; i++)
        {
            int u = u0 + i * abstand, p = b.Platz(Platzart.Lager, u, v, Zahl.Viertel, art);
            if (art == NurAutonom) { b.Direkt(p, Fahrzeugart.KlasseAutonom, true, true); continue; }
            // Hinaus nach rechts auf die Spur. Derselbe Weg andersherum führt rückwärts hinein.
            // Bis zu fünf Plätze teilen sich ein Tor.
            if (i % 5 == 0)
            {
                int bei = u0 + Math.Min(i + 4, anzahl - 1) * abstand + 33_000;
                (raus, rein) = (b.NeuesTor(Fahrzeugart.Gespann, false, bei, spur, 0), b.NeuesTor(Fahrzeugart.Gespann, true, bei, spur, 0));
            }
            b.Innen.Add(new(p, raus));
            b.Innen.Add(new(rein, p, true));
        }
    }

    /// <summary>Ein automatischer Block nach R24, Testhafen C: unten Übergabe an autonome Fahrzeuge, oben an Lkw. Je Kopf bedient ein Kran.</summary>
    public static (Bauwerk Block, Bauwerk Wasserseite) Blocklager(int nr, int nrWasser, Func<int> nummern, int x, int y, int spur)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Eigenlager, VomKran = false, _x = x, _y = y, _nummern = nummern };
        b.Umrisse.Add(b.Kasten(2000, 25_000, 40_000, 316_000, "Lager"));
        b.Fest.Add(b.Kasten(6500, 25_000, 35_500, 279_600, "Stapel"));
        b.Fest.Add(b.Kasten(2000, 0, 4500, 316_000, "Kranbahn"));
        b.Fest.Add(b.Kasten(37_500, 0, 40_000, 316_000, "Kranbahn"));
        Rampe(b, 10_300, 7150, 4, 290_500, spur, Beide);
        var w = new Bauwerk { Nummer = nrWasser, Art = Werkart.Eigenlager, VonDraussen = false, _x = x, _y = y, _nummern = nummern };
        w.Umrisse.Add(w.Kasten(4600, 0, 37_400, 24_900, "Übergabe"));
        Rampe(w, 10_300, 7150, 4, 12_500, 0, NurAutonom);
        return (b, w);
    }

    /// <summary>Feld für Portalhubwagen mit Übergabe an Lkw. Im Feld selbst fahren nur die Portalhubwagen, hier ist es ein Hindernis.</summary>
    public static Bauwerk Portalfeld(int nr, Func<int> nummern, int x, int y, int winkel, Rechteck[] felder, int u0, int abstand, int anzahl, int v, int spur, int zugleich)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Eigenlager, VomKran = false, Zugleich = zugleich, _x = x, _y = y, _w = winkel, _nummern = nummern };
        foreach (var f in felder) b.Fest.Add(b.Kasten(f.X - f.HalbLang, f.Y - f.HalbBreit, f.X + f.HalbLang, f.Y + f.HalbBreit, "Portalfeld"));
        b.Umrisse.AddRange(b.Fest);
        b.Umrisse.Add(b.Kasten(u0 - 3500, v - 12_500, u0 + (anzahl - 1) * abstand + 3500, v + 12_500, "Übergabe"));
        Rampe(b, u0, abstand, anzahl, v, spur, Beide);
        return b;
    }

    /// <summary>Kran mit Übergabe an autonome Fahrzeuge, die nebeneinander unter ihm halten.</summary>
    public static Bauwerk KranAutonom(int nr, Func<int> nummern, int x, int y, int[] uebergaben, int[] schlange)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Kran, _x = x, _y = y, _nummern = nummern };
        foreach (int v in uebergaben) b.Direkt(b.Platz(Platzart.Kran, 0, v, 0, NurAutonom), Fahrzeugart.KlasseAutonom, true, true);
        foreach (int v in schlange) b.Direkt(b.Platz(Platzart.Kranschlange, -30_000, v, 0, NurAutonom), Fahrzeugart.KlasseAutonom, true, true);
        foreach (var p in b.Plaetze) b.Umrisse.Add(p.Umriss());
        return b;
    }

    /// <summary>Einzelne Stellplätze für Lkw und Zugmaschinen, längs statt schräg.</summary>
    public static Bauwerk Stellplaetze(int nr, Func<int> nummern, IEnumerable<(int X, int Y, int Winkel)> wo)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Parkplatz, _nummern = nummern };
        foreach (var (x, y, w) in wo) b.Direkt(b.Platz(Platzart.Stellplatz, x, y, w, Beide), Fahrzeugart.Gespann, true, true);
        foreach (var p in b.Plaetze) b.Umrisse.Add(p.Umriss());
        return b;
    }

    public static Bauwerk ParkAutonom(int nr, Func<int> nummern, IEnumerable<(int X, int Y, int Winkel)> wo)
    {
        var b = new Bauwerk { Nummer = nr, Art = Werkart.Parkplatz, _nummern = nummern };
        foreach (var (x, y, w) in wo) b.Direkt(b.Platz(Platzart.Stellplatz, x, y, w, NurAutonom), Fahrzeugart.KlasseAutonom, true, true);
        foreach (var p in b.Plaetze) b.Umrisse.Add(p.Umriss());
        return b;
    }
}
