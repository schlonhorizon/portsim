using System;
using System.Collections.Generic;
using System.Linq;

namespace Portsim.Labor.Bauen;

/// <summary>
/// Ein Ort oder eine Richtung in Metern, mit Kommazahlen. Nur für Formen, die aus dem Bauzustand folgen:
/// Der Zustand selbst bleibt in ganzen Millimetern und ändert sich nie durch das, was hier gerechnet wird.
/// </summary>
public readonly record struct V(double X, double Y)
{
    public static V Aus(P p) => new(p.X / 1000.0, p.Y / 1000.0);
    public P Mm => new((int)Math.Round(X * 1000), (int)Math.Round(Y * 1000));

    public static V operator +(V a, V b) => new(a.X + b.X, a.Y + b.Y);
    public static V operator -(V a, V b) => new(a.X - b.X, a.Y - b.Y);
    public static V operator -(V a) => new(-a.X, -a.Y);
    public static V operator *(V a, double f) => new(a.X * f, a.Y * f);
    public static V operator /(V a, double f) => new(a.X / f, a.Y / f);

    public double Mal(V b) => X * b.X + Y * b.Y;
    /// <summary>Positiv, wenn b links von dieser Richtung liegt.</summary>
    public double Kreuz(V b) => X * b.Y - Y * b.X;
    public double Laenge => Math.Sqrt(X * X + Y * Y);
    public V Einheit { get { double l = Laenge; return l < 1e-12 ? this : new V(X / l, Y / l); } }
    /// <summary>Um 90° nach links gedreht.</summary>
    public V Links => new(-Y, X);
    public double Bis(V b) => (b - this).Laenge;
    public V Zu(V b, double anteil) => new(X + (b.X - X) * anteil, Y + (b.Y - Y) * anteil);
    public double Winkel => Math.Atan2(Y, X);
    public static V AusWinkel(double w) => new(Math.Cos(w), Math.Sin(w));
}

/// <summary>Ein Stück Straße, von einem seiner Knoten aus gesehen.</summary>
public sealed class Arm
{
    public required Stueck Stueck { get; init; }
    /// <summary>Der Knoten ist der Anfang des Stücks.</summary>
    public required bool AmAnfang { get; init; }
    /// <summary>Die Richtung, in der das Stück den Knoten verlässt.</summary>
    public required V Richtung { get; init; }
    public required double Halb { get; init; }
    public required double Lang { get; init; }
    /// <summary>Die Mittellinie, vom Knoten weg.</summary>
    public required V[] Linie { get; init; }
    public double Rand => Bauen.Stueck.Rand(Stueck.Typ) / 1000.0;

    /// <summary>So weit würde die Kreuzung in das Stück reichen, wenn es beliebig lang wäre.</summary>
    public double Roh { get; internal set; }
    /// <summary>So weit ist das Stück an diesem Knoten zurückgeschnitten.</summary>
    public double Schnitt { get; internal set; }
    /// <summary>Gehört zur durchgehenden Straße: Wer hier fährt, wartet nicht.</summary>
    public bool Durch { get; internal set; }
    /// <summary>Das Stück liegt zwischen zwei Kreuzungen, die zu einer gemeinsamen Form gehören.</summary>
    public bool Innen { get; internal set; }
    /// <summary>Wer auf diesem Arm ankommt, wartet: Hier liegt eine Haltelinie.</summary>
    public bool Wartet { get; internal set; }

    /// <summary>Ort und Richtung der Mittellinie in diesem Abstand vom Knoten. Bei einer Kurve liegt das neben der Tangente.</summary>
    public (V Ort, V Richtung) Bei(double weg)
    {
        for (int i = 0; i + 1 < Linie.Length; i++)
        {
            double lang = Linie[i].Bis(Linie[i + 1]);
            if (lang < 1e-4) continue;
            V r = (Linie[i + 1] - Linie[i]) / lang;
            if (weg <= lang || i + 2 == Linie.Length) return (Linie[i] + r * weg, r);
            weg -= lang;
        }
        return (Linie[0], Richtung);
    }

    public V Links(double weg) { var (o, r) = Bei(weg); return o + r.Links * Halb; }
    public V Rechts(double weg) { var (o, r) = Bei(weg); return o - r.Links * Halb; }
}

/// <summary>Eine Linie aus Farbe auf einer Kreuzung.</summary>
public readonly record struct Farblinie(V[] Punkte, double Breite, bool Gestrichelt);

/// <summary>Die Form eines Knotens: wie weit seine Arme gekürzt sind, welcher Belag dazwischen liegt und welche Linien darauf.</summary>
public sealed class Knotenform
{
    public required Knoten Knoten { get; init; }
    /// <summary>Gegen den Uhrzeigersinn sortiert.</summary>
    public List<Arm> Arme { get; } = new();
    /// <summary>
    /// Der Belag zwischen den gekürzten Armen, in einfachen Teilen: je Arm das Stück bis zum Knoten, dazu die ausgerundeten Ecken und außen an einem Knick der Bogen.
    /// Jedes Teil lässt sich von seiner ersten Ecke aus als Fächer zeichnen. Leer, wenn die Fahrbahn einfach endet oder gerade durchläuft.
    /// </summary>
    public List<V[]> Teile { get; } = new();
    /// <summary>Randlinien, die über die Kreuzung weiterlaufen, und die unterbrochene Linie vor einem wartenden Arm.</summary>
    public List<Farblinie> Linien { get; } = new();
    /// <summary>Der Rand zwischen je zwei Armen, vom linken Rand des einen zum rechten Rand des nächsten. Leer, wo es keinen sauberen Rand gibt.</summary>
    public List<V[]> Ketten { get; } = new();
    /// <summary>Die Einfahrt, an der dieser Knoten liegt, oder null.</summary>
    public Tor? Tor { get; internal set; }
    /// <summary>An einer Einfahrt: die Mitte der Fahrbahn vom gekürzten Ende der Straße bis in die Einfahrt. Darauf laufen die Mittelstriche weiter.</summary>
    public V[] Achse { get; internal set; } = [];
    internal bool Fertig;
    public bool Kreuzung => Arme.Count >= 3;

    /// <summary>Der Umriss als Linienzüge: die Ränder zwischen den Armen und die Kanten, an denen die Arme beginnen.</summary>
    public IEnumerable<V[]> Umriss()
    {
        foreach (var k in Ketten) if (k.Length >= 2) yield return k;
        foreach (var a in Arme) yield return [a.Rechts(a.Schnitt), a.Links(a.Schnitt)];
    }
}

/// <summary>
/// Die Form des Straßennetzes: Kreuzungsflächen, gekürzte Stücke, Haltelinien. Sie folgt allein aus dem Zustand
/// und wird für jeden Knoten nur aus seinen eigenen Stücken und deren fernen Enden gerechnet, nie über das ganze Netz.
/// Verfahren aus R22, Abschnitt 6.4: Arme sortieren, Ränder der Nachbarn schneiden, bis hinter den Schnitt kürzen, Ecken ausrunden.
/// </summary>
public sealed class Netzform
{
    /// <summary>Bleibt zwischen zwei Kreuzungen weniger Straße als das, gehören sie zu einer gemeinsamen Form: ohne Haltelinien und Mittelstriche dazwischen.</summary>
    public const double Zwischenrest = 9;
    /// <summary>Eine Ausrundung verbraucht höchstens so viel Straße, in spitzen Ecken wird der Radius kleiner (R22, 6.4).</summary>
    public const double Rundweg = 18;
    /// <summary>Der Anteil des Eckradius, der in der spitzesten Ecke bleibt.</summary>
    public const double Spitznase = 0.2;

    private readonly Zustand _z;
    private readonly Dictionary<int, Knotenform> _knoten = new();
    private readonly Dictionary<int, List<(V Ort, V Richtung, double Weg)>> _linien = new();
    private readonly Dictionary<int, List<V[]>> _flaechen = new();
    private readonly Dictionary<int, List<int>> _verbund = new();
    private readonly Dictionary<int, HashSet<(int Stueck, bool AmAnfang)>> _durch = new();

    internal Netzform(Zustand z) => _z = z;

    /// <summary>
    /// Eckradius je Straßenart, so klein, wie es ein Sattelzug zulässt (R22, 6.4, eigene Rechnung dort):
    /// zwei Straßen mit je 7 m brauchen 6 m, wenn der Zug vorher ausholt und über beide Spuren schwenkt. Ist eine der beiden 14 m breit, reichen 5 m.
    /// An einer Einbahn kann er nicht ausholen, dort sind es 12 m (R22 nennt 11 m ohne Ausholen, aufgerundet).
    /// </summary>
    public static double Eckradius(Strassentyp a, Strassentyp b) =>
        a == Strassentyp.Einbahn || b == Strassentyp.Einbahn ? 12 : a == Strassentyp.VierSpuren || b == Strassentyp.VierSpuren ? 5 : 6;

    private static double Zwischen(V a, V b)
    {
        double w = Math.Atan2(a.Kreuz(b), a.Mal(b));
        return w <= 0 ? w + Math.Tau : w;
    }

    // ------------------------------------------------------------------ Ein Knoten

    /// <summary>Die Form dieses Knotens mit allem, was dazugehört.</summary>
    public Knotenform Form(int knoten)
    {
        var f = Roh(knoten);
        if (f.Fertig) return f;
        f.Fertig = true;
        int n = f.Arme.Count;
        if (n < 2) return f;
        if (n == 2) f.Arme[0].Durch = f.Arme[1].Durch = true;
        else
        {
            var durch = Durchfahrt(knoten);
            foreach (var a in f.Arme) a.Durch = durch.Contains((a.Stueck.Id, a.AmAnfang));
        }
        foreach (var a in f.Arme)
        {
            a.Innen = n >= 3 && IstInnen(a.Stueck);
            a.Wartet = n >= 3 && !a.Durch && !a.Innen;
        }
        Linien(f);
        return f;
    }

    /// <summary>Liegt dieses Stück zwischen zwei Kreuzungen, die so dicht beieinander sind, dass sie eine gemeinsame Form bilden?</summary>
    public bool IstInnen(Stueck s)
    {
        if (s.Von == s.Nach) return false;
        Knotenform a = Roh(s.Von), b = Roh(s.Nach);
        if (a.Arme.Count < 3 || b.Arme.Count < 3) return false;
        double rohA = 0, rohB = 0, lang = 0;
        foreach (var arm in a.Arme) if (arm.Stueck.Id == s.Id) { rohA = Math.Max(rohA, arm.Roh); lang = arm.Lang; }
        foreach (var arm in b.Arme) if (arm.Stueck.Id == s.Id) rohB = Math.Max(rohB, arm.Roh);
        return lang - rohA - rohB < Zwischenrest;
    }

    /// <summary>Wie weit das Stück an seinem Anfang oder Ende zurückgeschnitten ist.</summary>
    public double Schnitt(Stueck s, bool amAnfang)
    {
        double weit = 0;
        foreach (var a in Roh(amAnfang ? s.Von : s.Nach).Arme) if (a.Stueck.Id == s.Id) weit = Math.Max(weit, a.Schnitt);
        return weit;
    }

    /// <summary>Der Arm, als der dieses Stück an seinem Anfang oder Ende in der Kreuzung steckt.</summary>
    public Arm? ArmVon(Stueck s, bool amAnfang)
    {
        foreach (var a in Form(amAnfang ? s.Von : s.Nach).Arme) if (a.Stueck.Id == s.Id && a.AmAnfang == amAnfang) return a;
        return null;
    }

    private Knotenform Roh(int id)
    {
        if (_knoten.TryGetValue(id, out var fertig)) return fertig;
        var k = _z.Knoten[id];
        var f = new Knotenform { Knoten = k };
        _knoten[id] = f;
        V mitte = V.Aus(k.Ort);
        var arme = f.Arme;
        foreach (var s in _z.AnKnoten(id))
        {
            double lang = Inhalt.Laenge(s, _z) / 1000.0;
            var linie = Inhalt.Linie(s, _z).Select(V.Aus).ToArray();
            if (s.Von == id) arme.Add(new Arm { Stueck = s, AmAnfang = true, Richtung = V.Aus(s.Form.Richtung(s.T0)).Einheit, Halb = s.Halbe / 1000.0, Lang = lang, Linie = linie });
            if (s.Nach == id) arme.Add(new Arm { Stueck = s, AmAnfang = false, Richtung = V.Aus(-s.Form.Richtung(s.T1)).Einheit, Halb = s.Halbe / 1000.0, Lang = lang, Linie = [.. linie.Reverse()] });
        }
        int n = arme.Count;
        if (n == 1 && Inhalt.TorBei(_z, k.Ort) is { } tor) { Trichter(f, tor); return f; }
        if (n < 2) return f;
        arme.Sort((a, b) => a.Richtung.Winkel.CompareTo(b.Richtung.Winkel));
        // Zwei Arme fast gerade hintereinander: Die Fahrbahn läuft durch, die Breite geht über eine kurze Strecke ineinander über
        if (n == 2 && arme[0].Stueck.Id != arme[1].Stueck.Id && Math.Abs(Zwischen(arme[0].Richtung, arme[1].Richtung) - Math.PI) < 0.6)
        {
            Durchlauf(f, mitte);
            return f;
        }
        var ecke = new V?[n];
        double[] weit = new double[n], eckA = new double[n], eckB = new double[n], rundA = new double[n], rundB = new double[n];
        for (int i = 0; i < n; i++)
        {
            // Der linke Rand dieses Arms trifft den rechten Rand des nächsten, gegen den Uhrzeigersinn
            int j = (i + 1) % n;
            Arm a = arme[i], b = arme[j];
            double winkel = Zwischen(a.Richtung, b.Richtung);
            if (winkel >= Math.PI - 0.02) continue; // gerade durch oder außen an einem Knick: keine Ecke
            V la = mitte + a.Richtung.Links * a.Halb, rb = mitte - b.Richtung.Links * b.Halb;
            double nenner = a.Richtung.Kreuz(b.Richtung);
            double ta = (rb - la).Kreuz(b.Richtung) / nenner, tb = (rb - la).Kreuz(a.Richtung) / nenner;
            if (ta <= 0 || tb <= 0) continue;
            ecke[i] = la + a.Richtung * ta;
            double halb = Math.Tan(winkel / 2);
            // In einer spitzen Ecke biegt niemand ab: Um mehr als 100 Grad wendet dort kein Sattelzug. Die große Ausrundung wäre nur leerer Asphalt,
            // deshalb schrumpft sie unter 80 Grad und ist bei 30 Grad nur noch eine stumpfe Nase (Auftrag O, Teil 6)
            double spitz = Math.Clamp((winkel - Math.PI / 6) / (Math.PI * 5 / 18), Spitznase, 1);
            double radius = Math.Min(Eckradius(a.Stueck.Typ, b.Stueck.Typ) * spitz, Rundweg * halb), rund = n >= 3 ? radius / halb : 0.5;
            eckA[i] = ta; eckB[i] = tb;
            rundA[i] = ta + rund; rundB[i] = tb + rund;
            weit[i] = Math.Max(weit[i], ta + rund);
            weit[j] = Math.Max(weit[j], tb + rund);
        }
        for (int i = 0; i < n; i++)
        {
            arme[i].Roh = weit[i];
            // Reicht ein Stück nicht für die volle Ausrundung, wird sie hier kleiner. Das Stück selbst bleibt, wie es ist
            weit[i] = Math.Min(weit[i], arme[i].Lang * 0.48);
        }
        // Ein Stück, das mit beiden Enden hier hängt, ist an beiden gleich weit gekürzt
        foreach (var gruppe in Enumerable.Range(0, n).GroupBy(i => arme[i].Stueck.Id))
        {
            double groesste = gruppe.Max(i => weit[i]);
            foreach (int i in gruppe) arme[i].Schnitt = groesste;
        }
        // Je Arm der Belag vom Knoten bis dorthin, wo seine Fahrbahn beginnt. So bleibt nirgends eine Lücke, auch wenn die Arme spitz zusammenlaufen
        foreach (var a in arme)
        {
            if (a.Schnitt < 0.01) continue;
            int teile = Math.Max(1, (int)Math.Ceiling(a.Schnitt / 3));
            for (int t = 0; t < teile; t++)
            {
                double w0 = a.Schnitt * t / teile, w1 = a.Schnitt * (t + 1) / teile;
                f.Teile.Add([a.Rechts(w0), a.Rechts(w1), a.Links(w1), a.Links(w0)]);
            }
        }
        for (int i = 0; i < n; i++)
        {
            int j = (i + 1) % n;
            Arm a = arme[i], b = arme[j];
            V anfang = a.Links(a.Schnitt), ende = b.Rechts(b.Schnitt), la0 = mitte + a.Richtung.Links * a.Halb, rb0 = mitte - b.Richtung.Links * b.Halb;
            var kette = new List<V>();
            if (ecke[i] is { } e)
            {
                // Die Ecke lässt sich nur ausrunden, wenn beide Arme bis hinter sie reichen. Sonst laufen die Fahrbahnen einfach ineinander
                if (a.Schnitt >= eckA[i] - 0.01 && b.Schnitt >= eckB[i] - 0.01)
                {
                    V von = a.Links(Math.Min(a.Schnitt, rundA[i])), nach = b.Rechts(Math.Min(b.Schnitt, rundB[i]));
                    var teil = new List<V> { e };
                    kette.Add(anfang);
                    for (int t = 0; t <= 8; t++)
                    {
                        double anteil = t / 8.0;
                        V p = von.Zu(e, anteil).Zu(e.Zu(nach, anteil), anteil);
                        teil.Add(p);
                        kette.Add(p);
                    }
                    kette.Add(ende);
                    f.Teile.Add([.. teil]);
                }
            }
            else
            {
                double w0 = a.Richtung.Links.Winkel, w1 = (-b.Richtung.Links).Winkel;
                while (w1 < w0 - 0.001) w1 += Math.Tau;
                double weite = w1 - w0;
                if (weite > 0.05 && weite < Math.PI + 0.05 && Zwischen(a.Richtung, b.Richtung) >= Math.PI - 0.02)
                {
                    // Außenseite eines Knicks: zwischen den beiden Rändern ein Bogen um den Knoten, mit der halben Breite
                    var teil = new List<V> { mitte, la0 };
                    kette.Add(anfang);
                    kette.Add(la0);
                    int schritte = Math.Clamp((int)Math.Ceiling(weite / 0.2), 1, 32);
                    for (int t = 1; t < schritte; t++)
                    {
                        double anteil = t / (double)schritte;
                        V p = mitte + V.AusWinkel(w0 + weite * anteil) * (a.Halb + (b.Halb - a.Halb) * anteil);
                        teil.Add(p);
                        kette.Add(p);
                    }
                    teil.Add(rb0);
                    kette.Add(rb0);
                    kette.Add(ende);
                    f.Teile.Add([.. teil]);
                }
                else if (a.Stueck.Id != b.Stueck.Id)
                {
                    // Gerade durch: Der Rand läuft vom einen Arm zum anderen. Sind sie verschieden breit, schräg, ohne Stufe
                    kette.Add(anfang);
                    if (Math.Abs(a.Halb - b.Halb) > 0.01)
                    {
                        if (b.Halb > a.Halb && a.Schnitt > 0.01) { f.Teile.Add([anfang, rb0, la0]); kette.Add(rb0); }
                        else if (a.Halb > b.Halb && b.Schnitt > 0.01) { f.Teile.Add([ende, rb0, la0]); kette.Add(la0); }
                    }
                    kette.Add(ende);
                }
            }
            // Doppelte Punkte heraus, sonst hat die Linie darauf keine Richtung
            var sauber = new List<V>();
            foreach (V p in kette) if (sauber.Count == 0 || sauber[^1].Bis(p) > 0.005) sauber.Add(p);
            f.Ketten.Add(sauber.Count >= 2 ? [.. sauber] : []);
        }
        return f;
    }

    /// <summary>
    /// Zwei Arme fast gerade hintereinander. Der Belag folgt beiden Linien über den Knoten hinweg,
    /// und die Breite wechselt dabei gleichmäßig von der einen zur anderen.
    /// </summary>
    private static void Durchlauf(Knotenform f, V mitte)
    {
        Arm a = f.Arme[0], b = f.Arme[1];
        double knick = Math.Abs(Zwischen(a.Richtung, b.Richtung) - Math.PI), halbKnick = Math.Tan(knick / 2);
        double gehrung = Math.Max(a.Halb, b.Halb) * halbKnick;
        double weit = Math.Max(Math.Abs(a.Halb - b.Halb) * 3, knick > 0.02 ? gehrung + 0.5 : 0);
        a.Roh = b.Roh = weit;
        a.Schnitt = Math.Min(weit, a.Lang * 0.48);
        b.Schnitt = Math.Min(weit, b.Lang * 0.48);
        f.Ketten.Add([]);
        f.Ketten.Add([]);
        if (a.Schnitt < 0.01 || b.Schnitt < 0.01) return;
        // Querschnitte in Fahrtrichtung von a über den Knoten nach b
        var schnitte = new List<(V Ort, V Richtung, double Halb)>();
        double gesamt = a.Schnitt + b.Schnitt;
        int na = Math.Max(1, (int)Math.Ceiling(a.Schnitt / 3)), nb = Math.Max(1, (int)Math.Ceiling(b.Schnitt / 3));
        for (int t = na; t >= 1; t--)
        {
            double w = a.Schnitt * t / na;
            if (w < gehrung + 0.05 && t != na) continue;
            var (o, r) = a.Bei(w);
            schnitte.Add((o, -r, a.Halb + (b.Halb - a.Halb) * (a.Schnitt - w) / gesamt));
        }
        V durch = (b.Richtung - a.Richtung).Einheit;
        schnitte.Add((mitte, durch, (a.Halb + (b.Halb - a.Halb) * a.Schnitt / gesamt) / Math.Max(0.5, Math.Cos(knick / 2))));
        for (int t = 1; t <= nb; t++)
        {
            double w = b.Schnitt * t / nb;
            if (w < gehrung + 0.05 && t != nb) continue;
            var (o, r) = b.Bei(w);
            schnitte.Add((o, r, a.Halb + (b.Halb - a.Halb) * (a.Schnitt + w) / gesamt));
        }
        var links = schnitte.Select(q => q.Ort + q.Richtung.Links * q.Halb).ToList();
        var rechts = schnitte.Select(q => q.Ort - q.Richtung.Links * q.Halb).ToList();
        for (int i = 0; i + 1 < schnitte.Count; i++) f.Teile.Add([rechts[i], rechts[i + 1], links[i + 1], links[i]]);
        // Links von a, vom Knoten weg gesehen, ist in Fahrtrichtung rechts
        f.Ketten[0] = [.. rechts];
        links.Reverse();
        f.Ketten[1] = [.. links];
    }

    /// <summary>
    /// Die Einfahrt in ein Lager oder einen Parkplatz. Die Straße läuft als Ganzes hinein: Über eine längere Strecke davor gehen ihre Ränder
    /// in einem weichen Schwung auf die Breite der Gasse, die Randlinien laufen mit. Kommt die Straße schräg an, biegt sie auf demselben Weg
    /// in die Richtung der Gasse. Am Rand des Bauwerks selbst ändert sich nichts mehr, dort ist kein Trichter (docs/BAUEN.md, Abschnitt 10).
    /// </summary>
    private static void Trichter(Knotenform f, Tor tor)
    {
        var a = f.Arme[0];
        f.Tor = tor;
        V mitte = V.Aus(tor.Ort), hinaus = V.Aus(tor.Hinaus).Einheit;
        double halbTor = tor.Breite / 2000.0, randTor = Stueck.Rand(Strassentyp.ZweiSpuren) / 1000.0;
        double weit = Inhalt.Torlauf(a.Stueck.Halbe, Inhalt.Weg(a.Stueck, f.Knoten.Id), tor) / 1000.0;
        a.Roh = weit;
        a.Schnitt = Math.Min(weit, a.Lang * 0.48);
        // Von der Straße (i = 0) zur Einfahrt (i = n)
        int n = Math.Clamp((int)Math.Ceiling(a.Schnitt / 1.5), 2, 24);
        var achse = new V[n + 1];
        var anteil = new double[n + 1];
        for (int i = 0; i <= n; i++)
        {
            double t = (double)(n - i) / n, w = a.Schnitt * t;
            anteil[i] = t * t * (3 - 2 * t);
            achse[i] = (mitte + hinaus * w).Zu(a.Bei(w).Ort, anteil[i]);
        }
        V[] links = new V[n + 1], rechts = new V[n + 1], linieL = new V[n + 1], linieR = new V[n + 1];
        for (int i = 0; i <= n; i++)
        {
            // Die Richtung vom Knoten weg. An beiden Enden genau die der Straße und die der Einfahrt, damit nichts knickt
            V weg = i == 0 ? a.Bei(a.Schnitt).Richtung : i == n ? hinaus : (achse[i - 1] - achse[i + 1]).Einheit;
            double halb = halbTor + (a.Halb - halbTor) * anteil[i], rand = randTor + (a.Rand - randTor) * anteil[i];
            links[i] = achse[i] + weg.Links * halb;
            rechts[i] = achse[i] - weg.Links * halb;
            linieL[i] = achse[i] + weg.Links * (halb - rand - 0.075);
            linieR[i] = achse[i] - weg.Links * (halb - rand - 0.075);
        }
        for (int i = 0; i < n; i++) f.Teile.Add([rechts[i], links[i], links[i + 1], rechts[i + 1]]);
        f.Ketten.Add(links);
        f.Ketten.Add([.. rechts.Reverse()]);
        f.Linien.Add(new Farblinie(linieL, 0.15, false));
        f.Linien.Add(new Farblinie([.. linieR.Reverse()], 0.15, false));
        f.Achse = achse;
        f.Fertig = true;
    }

    /// <summary>Die Kreuzungen, die mit dieser eine gemeinsame Form bilden, sie selbst eingeschlossen.</summary>
    public IReadOnlyList<int> Verbund(int knoten)
    {
        if (_verbund.TryGetValue(knoten, out var fertig)) return fertig;
        var liste = new List<int> { knoten };
        if (_z.Knoten.ContainsKey(knoten) && Roh(knoten).Arme.Count >= 3)
            for (int i = 0; i < liste.Count; i++)
                foreach (var arm in Roh(liste[i]).Arme)
                {
                    int fern = arm.AmAnfang ? arm.Stueck.Nach : arm.Stueck.Von;
                    if (!liste.Contains(fern) && IstInnen(arm.Stueck)) liste.Add(fern);
                }
        liste.Sort();
        foreach (int k in liste) _verbund[k] = liste;
        return liste;
    }

    /// <summary>
    /// Wer fährt durch, wer wartet? Kreuzungen, die eine gemeinsame Form bilden, zählen dabei als eine: Durch geht ein einziges Paar von Armen,
    /// die aus der Form herausführen, und der Weg zwischen ihnen. Es ist das Paar, das am ehesten eine Straße ist: fast gerade gegenüber und auf einer Achse,
    /// zuerst die breitere Straße, dann die als eine Linie gezogene, dann die geradere, zuletzt die ältere. Alle anderen Arme, die herausführen, warten.
    /// Gibt es kein solches Paar, warten alle.
    /// </summary>
    private HashSet<(int Stueck, bool AmAnfang)> Durchfahrt(int knoten)
    {
        if (_durch.TryGetValue(knoten, out var fertig)) return fertig;
        var durch = new HashSet<(int, bool)>();
        var verbund = Verbund(knoten);
        foreach (int k in verbund) _durch[k] = durch;
        var aussen = new List<(int Knoten, Arm Arm)>();
        foreach (int k in verbund)
            foreach (var arm in Roh(k).Arme)
                if (verbund.Count == 1 || !IstInnen(arm.Stueck)) aussen.Add((k, arm));
        (int Breite, int Alter, int Linie, double Gerade) bestes = default;
        int ai = -1, bi = -1;
        for (int i = 0; i < aussen.Count; i++)
            for (int j = i + 1; j < aussen.Count; j++)
            {
                var (ka, a) = aussen[i];
                var (kb, b) = aussen[j];
                if (a.Stueck.Id == b.Stueck.Id) continue;
                bool eine = a.Stueck.Kurve == b.Stueck.Kurve;
                double gerade = -a.Richtung.Mal(b.Richtung);
                // Mehr als 30 Grad Knick: keine durchgehende Straße. Eine als eine Linie gezogene bleibt es bis 60 Grad
                if (gerade < (eine ? 0.5 : 0.866)) continue;
                if (ka != kb)
                {
                    // Über mehrere Kreuzungen hinweg nur, wenn die eine hinter der anderen auf derselben Achse liegt
                    V weg = V.Aus(_z.Knoten[kb].Ort) - V.Aus(_z.Knoten[ka].Ort);
                    if (weg.Mal(a.Richtung) > 0 || Math.Abs(weg.Kreuz(a.Richtung)) > Math.Max(a.Halb, b.Halb)) continue;
                }
                var wert = (Math.Min(a.Halb, b.Halb) > 0 ? (int)Math.Round(Math.Min(a.Halb, b.Halb) * 1000) : 0,
                    // Die ältere Straße behält die Vorfahrt: Eine neue Querstraße nimmt sie ihr nicht, und einen Arm zu biegen dreht sie nicht um.
                    // Ein gebogenes Stück zählt als neu gezogen, deshalb gilt das ältere der beiden Stücke
                    -Math.Min(a.Stueck.Kurve, b.Stueck.Kurve), eine ? 1 : 0, Math.Round(gerade, 4));
                if (ai >= 0 && wert.CompareTo(bestes) <= 0) continue;
                bestes = wert; ai = i; bi = j;
            }
        if (ai < 0) return durch;
        durch.Add((aussen[ai].Arm.Stueck.Id, aussen[ai].Arm.AmAnfang));
        durch.Add((aussen[bi].Arm.Stueck.Id, aussen[bi].Arm.AmAnfang));
        int start = aussen[ai].Knoten, ziel = aussen[bi].Knoten;
        if (start == ziel) return durch;
        // Der kürzeste Weg durch die Form, über die Stücke zwischen ihren Kreuzungen
        var weit = verbund.ToDictionary(k => k, _ => double.MaxValue);
        var ueber = new Dictionary<int, (int Knoten, Stueck Stueck)>();
        var offen = new HashSet<int>(verbund);
        weit[start] = 0;
        while (offen.Count > 0)
        {
            int hier = offen.MinBy(k => weit[k]);
            offen.Remove(hier);
            if (hier == ziel || weit[hier] == double.MaxValue) break;
            foreach (var arm in Roh(hier).Arme)
            {
                int fern = arm.AmAnfang ? arm.Stueck.Nach : arm.Stueck.Von;
                if (!offen.Contains(fern) || !IstInnen(arm.Stueck) || weit[hier] + arm.Lang >= weit[fern]) continue;
                weit[fern] = weit[hier] + arm.Lang;
                ueber[fern] = (hier, arm.Stueck);
            }
        }
        for (int k = ziel; k != start && ueber.TryGetValue(k, out var schritt); k = schritt.Knoten)
        {
            durch.Add((schritt.Stueck.Id, true));
            durch.Add((schritt.Stueck.Id, false));
        }
        return durch;
    }

    /// <summary>Eine Linie, um ein Maß nach links versetzt, das vom Anfang zum Ende gleichmäßig wechselt.</summary>
    private static V[] Versetzt(IReadOnlyList<V> kette, double vonMass, double bisMass, V? anfang = null, V? ende = null)
    {
        var neu = new V[kette.Count];
        for (int k = 0; k < kette.Count; k++)
        {
            V r = k == 0 ? anfang ?? kette[1] - kette[0] : k == kette.Count - 1 ? ende ?? kette[k] - kette[k - 1] : kette[k + 1] - kette[k - 1];
            double mass = vonMass + (bisMass - vonMass) * k / Math.Max(1, kette.Count - 1) + 0.075;
            neu[k] = kette[k] + r.Einheit.Links * mass;
        }
        return neu;
    }

    /// <summary>Wo die Randlinie eines Arms an der Kreuzung endet, links oder rechts vom Knoten weg gesehen.</summary>
    private static V Randpunkt(Arm a, bool links)
    {
        var (ort, richtung) = a.Bei(a.Schnitt);
        return ort + richtung.Links * ((links ? 1 : -1) * (a.Halb - a.Rand - 0.075));
    }

    private static void Linien(Knotenform f)
    {
        var arme = f.Arme;
        int n = arme.Count;
        var innen = new V[n][];
        for (int i = 0; i < n; i++)
        {
            Arm a = arme[i], b = arme[(i + 1) % n];
            var kette = f.Ketten[i];
            if (kette.Length < 2) { innen[i] = []; continue; }
            // Die Randlinie läuft am Rand der Fläche weiter, vom einen Arm zum nächsten
            innen[i] = Versetzt(kette, a.Rand, b.Rand, -a.Bei(a.Schnitt).Richtung, b.Bei(b.Schnitt).Richtung);
            f.Linien.Add(new Farblinie(innen[i], 0.15, false));
        }
        if (n < 3) return;
        for (int j = 0; j < n; j++)
        {
            // Vor jedem Arm, der in die durchgehende Straße mündet, läuft ihr Rand unterbrochen weiter
            int i = (j + n - 1) % n, k = (j + 1) % n;
            if (arme[j].Durch || !arme[i].Durch || !arme[k].Durch) continue;
            // Fehlt der Rand an einer Seite, weil die Nachbarkreuzung ihn verschluckt, beginnt die Linie an der Randlinie des durchgehenden Arms
            V von = innen[i].Length >= 2 ? innen[i][0] : Randpunkt(arme[i], true), bis = innen[j].Length >= 2 ? innen[j][^1] : Randpunkt(arme[k], false);
            if (von.Bis(bis) > 0.5) f.Linien.Add(new Farblinie([von, bis], 0.25, true));
        }
    }

    // ------------------------------------------------------------------ Ein Stück

    /// <summary>Die Mittellinie zwischen den Rückschnitten, mit einem Punkt höchstens alle 3 m: Ort, Fahrtrichtung, Weg ab dem Anfang der gezogenen Straße.</summary>
    public List<(V Ort, V Richtung, double Weg)> Mittellinie(Stueck s)
    {
        if (_linien.TryGetValue(s.Id, out var fertig)) return fertig;
        var linie = Inhalt.Linie(s, _z).Select(V.Aus).ToList();
        var verlauf = new List<(V, V, double)>();
        _linien[s.Id] = verlauf;
        double gesamt = 0;
        for (int i = 0; i + 1 < linie.Count; i++) gesamt += linie[i].Bis(linie[i + 1]);
        double von = Schnitt(s, true), bis = gesamt - Schnitt(s, false), weg = 0;
        if (bis - von < 0.05) return verlauf;
        // Der Weg zählt ab dem Anfang der gezogenen Straße, nicht ab dem Stück. Wird sie geteilt, bleiben Striche und Pfeile, wo sie sind
        double basis = s.T0 == 0 ? 0 : s.Form.Ausschnitt(0, s.T0).Laenge / 1000.0;
        // Auf einer geraden Straße zählt der Ort ab ihrem Anfang, nicht ab dem Stück: So ist er vor und nach einer Teilung derselbe
        bool gerade = s.Form.Gerade && linie.Count == 2;
        V anfang = V.Aus(s.Form.Von), achse = (V.Aus(s.Form.Nach) - anfang).Einheit;
        for (int i = 0; i + 1 < linie.Count; i++)
        {
            double lang = linie[i].Bis(linie[i + 1]);
            if (lang < 1e-4) continue;
            V richtung = (linie[i + 1] - linie[i]) / lang;
            double a = Math.Max(von, weg), b = Math.Min(bis, weg + lang);
            if (b > a)
            {
                // Punkte an festen Stellen des Wegs, alle 3 m ab dem Anfang der gezogenen Straße, dazu die beiden Enden.
                // Wird eine Straße geteilt, liegen die Punkte ihrer Stücke deshalb, wo sie vorher lagen, und fern der Teilung ändert sich im Bild nichts
                if (verlauf.Count == 0) verlauf.Add((linie[i] + richtung * (a - weg), richtung, basis + a));
                for (double stelle = Math.Ceiling((basis + a) / 3) * 3; stelle < basis + b - 0.05; stelle += 3)
                {
                    if (stelle < basis + a + 0.05) continue;
                    V ort = gerade ? anfang + achse * stelle : linie[i] + richtung * (stelle - basis - weg);
                    verlauf.Add((ort, richtung, stelle));
                }
                verlauf.Add((linie[i] + richtung * (b - weg), richtung, basis + b));
            }
            weg += lang;
        }
        // An Knicken der Mittellinie die Richtung mitteln, sonst klaffen die Ränder
        for (int i = 1; i + 1 < verlauf.Count; i++)
        {
            V r = (verlauf[i + 1].Item1 - verlauf[i - 1].Item1).Einheit;
            verlauf[i] = (verlauf[i].Item1, r, verlauf[i].Item3);
        }
        return verlauf;
    }

    // ------------------------------------------------------------------ Flächen

    /// <summary>Der Belag dieses Stücks oder dieser Kreuzung als Vielecke. Ein Stück reicht von Kreuzung zu Kreuzung.</summary>
    public IReadOnlyList<V[]> Flaechen(int id)
    {
        if (_flaechen.TryGetValue(id, out var fertig)) return fertig;
        var teile = new List<V[]>();
        _flaechen[id] = teile;
        if (_z.Stuecke.TryGetValue(id, out var s))
        {
            var m = Mittellinie(s);
            double halb = s.Halbe / 1000.0;
            for (int i = 0; i + 1 < m.Count; i++)
            {
                V l0 = m[i].Richtung.Links * halb, l1 = m[i + 1].Richtung.Links * halb;
                teile.Add([m[i].Ort - l0, m[i + 1].Ort - l1, m[i + 1].Ort + l1, m[i].Ort + l0]);
            }
        }
        else if (_z.Knoten.ContainsKey(id)) teile.AddRange(Form(id).Teile);
        return teile;
    }

    public static bool Enthaelt(V[] v, V p)
    {
        bool innen = false;
        for (int i = 0, k = v.Length - 1; i < v.Length; k = i++)
        {
            V a = v[i], b = v[k];
            if (a.Y > p.Y == b.Y > p.Y) continue;
            if (p.X < a.X + (b.X - a.X) * (p.Y - a.Y) / (b.Y - a.Y)) innen = !innen;
        }
        return innen;
    }

    /// <summary>Liegt dieser Punkt auf dem Belag dieses Stücks oder dieser Kreuzung?</summary>
    public bool Auf(int id, V p)
    {
        foreach (var teil in Flaechen(id)) if (Enthaelt(teil, p)) return true;
        return false;
    }

    private List<(int Id, double X0, double Y0, double X1, double Y1)>? _rahmen;

    /// <summary>Das Stück oder die Kreuzung, auf deren Belag dieser Punkt liegt, oder 0. Kreuzungen zuerst.</summary>
    /// <param name="ohne">Diese Stücke und Kreuzungen zählen nicht mit.</param>
    public int Belag(V p, HashSet<int>? ohne = null)
    {
        if (_rahmen == null)
        {
            _rahmen = new();
            foreach (int id in _z.Knoten.Keys.Concat(_z.Stuecke.Keys))
            {
                double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
                foreach (var teil in Flaechen(id))
                    foreach (V q in teil) { x0 = Math.Min(x0, q.X); y0 = Math.Min(y0, q.Y); x1 = Math.Max(x1, q.X); y1 = Math.Max(y1, q.Y); }
                if (x0 <= x1) _rahmen.Add((id, x0, y0, x1, y1));
            }
        }
        foreach (var (id, x0, y0, x1, y1) in _rahmen)
            if (p.X >= x0 && p.X <= x1 && p.Y >= y0 && p.Y <= y1 && (ohne == null || !ohne.Contains(id)) && Auf(id, p)) return id;
        return 0;
    }

    public bool IstStrasse(V p) => Belag(p) != 0;

    private readonly Dictionary<int, List<Farblinie>> _sichtlinien = new();

    /// <summary>
    /// Die Linien einer Kreuzung, wie sie zu sehen sind. Eine Randlinie hat auf einer Seite Belag und auf der anderen keinen.
    /// Wo dicht beieinander liegende Kreuzungen zu einer Form werden, läge manche Eckrundung mitten im Belag: Dieser Teil entfällt.
    /// Gezählt wird nur der Belag der Kreuzung selbst, ihrer Stücke und der Nachbarkreuzungen.
    /// </summary>
    public IReadOnlyList<Farblinie> Sichtlinien(int knoten)
    {
        if (_sichtlinien.TryGetValue(knoten, out var fertig)) return fertig;
        var f = Form(knoten);
        var linien = new List<Farblinie>();
        _sichtlinien[knoten] = linien;
        var nah = new HashSet<int> { knoten };
        foreach (var arm in f.Arme) { nah.Add(arm.Stueck.Id); nah.Add(arm.Stueck.Von); nah.Add(arm.Stueck.Nach); }
        bool Belegt(V p) { foreach (int id in nah) if (Auf(id, p)) return true; return false; }
        foreach (var linie in f.Linien)
        {
            if (linie.Gestrichelt || nah.Count <= 1 + f.Arme.Count) { linien.Add(linie); continue; }
            var lauf = new List<V>();
            V? zuletzt = null;
            void Schluss()
            {
                if (lauf.Count > 0 && zuletzt is { } z && z != lauf[^1]) lauf.Add(z);
                // Ein Rest unter 2,5 m ist kein Rand mehr, nur ein Krümel zwischen zwei Rundungen
                double lang = 0;
                for (int i = 0; i + 1 < lauf.Count; i++) lang += lauf[i].Bis(lauf[i + 1]);
                if (lang >= 2.5) linien.Add(linie with { Punkte = lauf.ToArray() });
                lauf = new List<V>();
                zuletzt = null;
            }
            for (int i = 0; i + 1 < linie.Punkte.Length; i++)
            {
                V a = linie.Punkte[i], b = linie.Punkte[i + 1];
                double lang = a.Bis(b);
                if (lang < 1e-6) continue;
                V quer = (b - a).Einheit.Links * 1.0;
                int n = Math.Max(1, (int)Math.Ceiling(lang / 0.5));
                for (int k = i == 0 ? 0 : 1; k <= n; k++)
                {
                    V p = a.Zu(b, (double)k / n);
                    if (Belegt(p + quer) && Belegt(p - quer)) { Schluss(); continue; }
                    if (k == 0 || k == n || lauf.Count == 0) lauf.Add(p);
                    zuletzt = p;
                }
            }
            Schluss();
        }
        return linien;
    }

    /// <summary>Die Kreuzung, auf deren Fläche dieser Punkt liegt, oder 0. Eine Kreuzung hat mindestens drei Arme.</summary>
    public int KreuzungBei(P p)
    {
        V ort = V.Aus(p);
        foreach (var k in _z.Knoten.Values)
        {
            if (k.Ort.Bis(p) > 80_000 || _z.AnKnoten(k.Id).Count < 3) continue;
            if (Auf(k.Id, ort)) return k.Id;
        }
        return 0;
    }

    /// <summary>
    /// Was die Vorschau eines Eingriffs am Straßennetz zeigt: die alten Flächen von allem, was danach anders aussieht, und darüber die neuen.
    /// Rot ist, was alt ist und nicht von Neuem verdeckt wird. Also genau der Belag, der nach dem Klick fehlt.
    /// </summary>
    public static Netzwechsel Wechsel(Zustand davor, Zustand danach)
    {
        var ids = Geaendert(davor, danach);
        var w = new Netzwechsel { Ids = ids, Davor = davor.Form };
        foreach (int id in ids.OrderBy(x => x))
        {
            if (davor.Knoten.ContainsKey(id) || davor.Stuecke.ContainsKey(id)) w.Alt.AddRange(davor.Form.Flaechen(id));
            if (danach.Knoten.ContainsKey(id) || danach.Stuecke.ContainsKey(id)) w.Neu.AddRange(danach.Form.Flaechen(id));
        }
        return w;
    }

    /// <summary>
    /// Welche Stücke und Knoten anders aussehen, wenn aus dem einen Zustand der andere wird. Die Form eines Knotens hängt an seinen Stücken,
    /// die eines Stücks an seinen beiden Knoten. Mehr ändert sich nie, deshalb reicht es, genau diese neu zu zeichnen.
    /// </summary>
    public static HashSet<int> Geaendert(Zustand davor, Zustand danach)
    {
        var neu = new HashSet<int>();
        var knoten = new HashSet<int>();
        foreach (var s in danach.Stuecke.Values)
            if (!davor.Stuecke.TryGetValue(s.Id, out var alt) || !ReferenceEquals(alt, s)) { neu.Add(s.Id); knoten.Add(s.Von); knoten.Add(s.Nach); if (alt != null) { knoten.Add(alt.Von); knoten.Add(alt.Nach); } }
        foreach (var s in davor.Stuecke.Values)
            if (!danach.Stuecke.ContainsKey(s.Id)) { neu.Add(s.Id); knoten.Add(s.Von); knoten.Add(s.Nach); }
        foreach (var k in danach.Knoten.Values)
            if (!davor.Knoten.TryGetValue(k.Id, out var alt) || !ReferenceEquals(alt, k)) knoten.Add(k.Id);
        foreach (var k in davor.Knoten.Values)
            if (!danach.Knoten.ContainsKey(k.Id)) knoten.Add(k.Id);
        // Eine Einfahrt, die entsteht, verschwindet oder wandert, ändert die Form des Straßenendes an ihr
        foreach (var (alt, jetzt) in new[] { (davor, danach), (danach, davor) })
            foreach (var w in alt.Alle())
            {
                if (w is not (Rechteck or Stellflaeche) || ReferenceEquals(jetzt.Finde(w.Id), w)) continue;
                foreach (var tor in Inhalt.Tore(w))
                    foreach (var z in new[] { davor, danach })
                        foreach (var k in z.Knoten.Values)
                            if (k.Ort.Bis(tor.Ort) <= Inhalt.Torfang) knoten.Add(k.Id);
            }
        // Kreuzungen in einer gemeinsamen Form teilen sich die Vorfahrt: Ändert sich eine, kann an jeder eine Haltelinie wechseln
        foreach (var z in new[] { davor, danach })
            foreach (int k in knoten.ToList())
                if (z.Knoten.ContainsKey(k)) foreach (int nachbar in z.Form.Verbund(k)) knoten.Add(nachbar);
        // An einer Kreuzung hängt die Form jedes Arms von den anderen ab
        foreach (int k in knoten)
        {
            neu.Add(k);
            foreach (var z in new[] { davor, danach })
                foreach (var s in z.AnKnoten(k)) { neu.Add(s.Id); neu.Add(s.Von); neu.Add(s.Nach); }
        }
        return neu;
    }
}

/// <summary>Die Flächen des Straßennetzes vor und nach einem Eingriff, nur für das, was sich dabei ändert.</summary>
public sealed class Netzwechsel
{
    public HashSet<int> Ids { get; init; } = new();
    public required Netzform Davor { get; init; }
    public List<V[]> Alt { get; } = new();
    public List<V[]> Neu { get; } = new();

    public bool WarBelag(V p) { foreach (var f in Alt) if (Netzform.Enthaelt(f, p)) return true; return false; }
    public bool IstBelag(V p) { foreach (var f in Neu) if (Netzform.Enthaelt(f, p)) return true; return false; }
    /// <summary>Hier liegt der Belag einer Straße, die bleibt, wie sie ist. Ihr Bild bleibt stehen und verdeckt, was darunter rot wäre.</summary>
    public bool Bleibt(V p) => Davor.Belag(p, Ids) != 0;
    /// <summary>Hier zeigt die Vorschau Rot: Belag, der verschwindet.</summary>
    public bool Rot(V p) => WarBelag(p) && !IstBelag(p) && !Bleibt(p);
    /// <summary>Hier zeigt die Vorschau neuen Belag.</summary>
    public bool Frisch(V p) => IstBelag(p) && !WarBelag(p) && !Bleibt(p);
}
