using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <param name="Rand">Hier geht es von der Karte.</param>
public readonly record struct Knoten(int X, int Y, bool Rand = false);

/// <param name="Mitte">Die Mittellinie von Von nach Nach. Null heißt schnurgerade.</param>
/// <param name="Beide">Je eine Spur in beide Richtungen, sonst nur von Von nach Nach.</param>
/// <param name="Tempo">mm/s</param>
/// <param name="Rang">Die höhere Zahl hat an Kreuzungen Vorfahrt. Bei gleichem Rang gilt rechts vor links.</param>
/// <param name="Werk">Nummer des Bauwerks.</param>
/// <param name="Abriss">Vorgemerkt: Hier fährt nur noch, wer nicht anders ans Ziel kommt.</param>
/// <param name="Ab">So viele mm nach dem Anfang des Bauwerks beginnt dieses Stück. Kreuzungen teilen eine Straße in mehrere Stücke.</param>
public readonly record struct Strasse(int Von, int Nach, bool Beide, int Tempo, int Rang, int Werk = 0, Linie? Mitte = null, bool Abriss = false, int Ab = 0);

/// <summary>Woran man ein Stück Fahrbahn nach einem Umbau wiedererkennt: Strecke (Straße, Richtung), Kreuzungsweg (zwei Strecken), Nebenspur (Bauwerk, Nummer).</summary>
public readonly record struct Spurname(int Art, int A, int B, int C = 0, int D = 0);

/// <summary>Ein Stück Fahrbahn in einer Richtung: entweder eine Strecke zwischen zwei Kreuzungen oder ein Weg durch eine Kreuzung.</summary>
public sealed class Spur
{
    public int Id { get; internal init; }
    public Spurname Name { get; internal init; }
    /// <summary>Nummer der Straße im Netz, nur bei Strecken. Sonst -1.</summary>
    public int Strasse { get; internal init; } = -1;
    /// <summary>Läuft die Strecke gegen die Baurichtung ihrer Straße?</summary>
    public bool Gegen { get; internal init; }
    /// <summary>Die Strecke beginnt oder endet am Kartenrand.</summary>
    public bool VomRand { get; internal init; }
    public bool ZumRand { get; internal init; }
    public Linie Linie { get; internal init; } = null!;
    public int Laenge => Linie.Laenge;
    public int Tempo { get; internal init; }
    public int Rang { get; internal init; }

    /// <summary>Die Kreuzung, durch die dieses Stück führt. -1 bei einer Strecke.</summary>
    public int Kreuzung { get; internal init; } = -1;

    /// <summary>Strecke, von der man in die Kreuzung kommt. -1 bei einer Strecke.</summary>
    public int Von { get; internal init; } = -1;

    /// <summary>Dreht auf dieselbe Straße zurück. Nur als Ausweg gedacht.</summary>
    public bool Wende { get; internal init; }
    /// <summary>Die Wende am Ende einer Sackgasse. Hier ist Platz dafür, deshalb kostet sie nur Zeit.</summary>
    public bool Schleife { get; internal init; }

    /// <summary>Was danach kommt: bei Strecken die Wege durch die Kreuzung, bei diesen genau eine Strecke.</summary>
    public int[] Weiter { get; internal set; } = [];

    /// <summary>Wege derselben Kreuzung, die sich mit diesem in die Quere kommen.</summary>
    public int[] Konflikte { get; internal set; } = [];

    /// <summary>Angaben zu einer Nebenspur, sonst null.</summary>
    public Nebenspur? Neben { get; internal set; }
}

/// <summary>
/// Ein Platz neben der Straße: Haltebucht am Block, Spur unter dem Kran oder Abstellplatz. Man schert an einer Stelle aus,
/// hält abseits und fädelt an einer anderen Stelle wieder ein. Auf der Straße können die anderen derweil vorbei.
/// Stellen mit „Eng“ liegen auf der Straße, alle übrigen auf der Nebenspur.
/// </summary>
public sealed class Nebenspur
{
    public int Von { get; internal init; }
    public int VonStelle { get; internal init; }
    public int Nach { get; internal init; }
    public int NachStelle { get; internal init; }
    /// <summary>Hier steht das vorderste Fahrzeug mit seinem vorderen Ende.</summary>
    public int Halt { get; internal init; }
    /// <summary>So viele Fahrzeuge passen hintereinander darauf.</summary>
    public int Plaetze { get; internal init; }
    /// <summary>Davor schert man aus, dahinter wird gestanden.</summary>
    public int EinBis { get; internal init; }
    /// <summary>Bis zu dieser Stelle der Straße ist ein Ausscherender noch im Weg.</summary>
    public int VonEng { get; internal set; }
    /// <summary>Ab hier ist das Heck von der Straße herunter.</summary>
    public int FreiAb { get; internal set; }
    /// <summary>Bis hierher ragt die Front noch nicht auf die Straße.</summary>
    public int FreiBis { get; internal set; }
    /// <summary>Ab dieser Stelle der Straße kommt ein Einfädelnder in den Weg.</summary>
    public int NachEng { get; internal set; }
    /// <summary>Nebenspuren, deren Aus- oder Einfahrt sich mit der eigenen Ein- und Ausfahrt überschneidet.</summary>
    public (int Spur, bool Aus)[] KonfliktEin { get; internal set; } = [];
    public (int Spur, bool Aus)[] KonfliktAus { get; internal set; } = [];
}

/// <summary>Das Straßennetz. Entsteht aus Kreuzungen und Straßen. Wird gebaut, entsteht ein neues, und der Verkehr zieht um.</summary>
public sealed class Netz
{
    /// <summary>Abstand der Haltelinie von der Mitte der Kreuzung.</summary>
    public const int Kreuzungsradius = 13_000;
    /// <summary>Abstand der Spurmitte von der Straßenmitte, wenn es zwei Richtungen gibt.</summary>
    public const int Spurversatz = 2_000;
    /// <summary>So nah dürfen sich zwei Wege durch eine Kreuzung kommen, bevor nur noch einer fahren darf.</summary>
    public const int Mindestabstand = 3_300;
    /// <summary>Hinter jeder Kreuzung muss das längste Fahrzeug stehen können, ohne sie zu versperren.</summary>
    public const int KuerzesteStrecke = 20_000;
    private const int WendeKosten = 900_000;
    /// <summary>So viel länger wirkt eine Straße, die abgerissen werden soll.</summary>
    public const int AbrissKosten = 100_000_000;
    private const int Unendlich = int.MaxValue;

    private readonly Knoten[] _knoten;
    private readonly Strasse[] _strassen;
    private Spur[] _spuren;
    private readonly int _anzahl; // ohne Nebenspuren, für den Wegweiser
    private readonly int _strecken;
    private readonly int[][] _davor; // je Strecke die Kreuzungswege, die auf sie führen
    // Je Ziel ein Wegweiser, sobald ihn jemand braucht: was als Nächstes kommt und wie lange es dauert
    [NurHilfe] private readonly int[]?[] _naechste, _kosten;

    public IReadOnlyList<Knoten> Knoten => _knoten;
    public IReadOnlyList<Strasse> Strassen => _strassen;
    public IReadOnlyList<Spur> Spuren => _spuren;
    internal Spur[] Feld => _spuren;

    public Netz(IReadOnlyList<Knoten> knoten, IReadOnlyList<Strasse> strassen)
    {
        _knoten = [.. knoten];
        _strassen = [.. strassen];
        var grad = new int[_knoten.Length];
        foreach (var s in _strassen)
        {
            grad[s.Von]++;
            grad[s.Nach]++;
        }
        var spuren = new List<Spur>();
        var anfang = new List<int>(); // Knoten, an dem die Strecke beginnt
        var ende = new List<int>();
        for (int i = 0; i < _strassen.Length; i++)
        {
            var s = _strassen[i];
            Strecke(s.Von, s.Nach, false);
            if (s.Beide) Strecke(s.Nach, s.Von, true);
            void Strecke(int von, int nach, bool gegen)
            {
                var (a, b) = (_knoten[von], _knoten[nach]);
                long l = s.Mitte?.Laenge ?? Linie.Abstand(a.X, a.Y, b.X, b.Y);
                int kurzA = a.Rand ? 0 : Kreuzungsradius, kurzB = b.Rand ? 0 : Kreuzungsradius;
                if (l - kurzA - kurzB < KuerzesteStrecke) throw new Baufehler($"Das Straßenstück ist zu kurz. Zwischen zwei Kreuzungen müssen {KuerzesteStrecke / 1000} m frei bleiben.", s.Werk);
                int versatz = s.Beide ? Spurversatz : 0, tempo = s.Tempo; // rechts der Mitte
                Linie linie;
                if (s.Mitte is { } mitte)
                {
                    linie = (gegen ? mitte.Umgekehrt() : mitte).Teil(kurzA, (int)l - kurzB).Daneben(-versatz);
                    tempo = Math.Min(tempo, (int)Karte.Wurzel(1_200L * linie.EngsterRadius()));
                }
                else
                {
                    long dx = b.X - a.X, dy = b.Y - a.Y;
                    int qx = (int)(dy * versatz / l), qy = (int)(-dx * versatz / l);
                    linie = new Linie([((int)(a.X + dx * kurzA / l) + qx, (int)(a.Y + dy * kurzA / l) + qy), ((int)(b.X - dx * kurzB / l) + qx, (int)(b.Y - dy * kurzB / l) + qy)]);
                }
                spuren.Add(new Spur { Id = spuren.Count, Name = new Spurname(1, s.Werk, gegen ? 1 : 0), Strasse = i, Gegen = gegen, VomRand = a.Rand, ZumRand = b.Rand, Tempo = tempo, Rang = s.Rang, Linie = linie });
                anfang.Add(von);
                ende.Add(nach);
            }
        }
        int strecken = spuren.Count;
        for (int e = 0; e < strecken; e++)
        {
            var weiter = new List<int>();
            for (int a = 0; a < strecken; a++)
            {
                if (anfang[a] != ende[e] || _knoten[ende[e]].Rand) continue;
                bool wende = spuren[a].Strasse == spuren[e].Strasse, schleife = wende && grad[ende[e]] == 1;
                var weg = schleife ? Wendeplatz(spuren[e], spuren[a]) : Durchfahrt(spuren[e], spuren[a], wende);
                weiter.Add(spuren.Count);
                spuren.Add(new Spur
                {
                    Id = spuren.Count, Name = new Spurname(2, spuren[e].Name.A, spuren[e].Name.B, spuren[a].Name.A, spuren[a].Name.B), Linie = weg.Linie, Tempo = weg.Tempo, Rang = spuren[e].Rang,
                    Kreuzung = ende[e], Von = e, Wende = wende, Schleife = schleife, Weiter = [a],
                });
            }
            spuren[e].Weiter = [.. weiter];
        }
        _spuren = [.. spuren];
        // Nur Wege derselben Kreuzung können sich in die Quere kommen
        var proben = new (int X, int Y)[_spuren.Length][];
        var gruppen = new List<int>[_knoten.Length];
        for (int i = 0; i < gruppen.Length; i++) gruppen[i] = [];
        for (int i = strecken; i < _spuren.Length; i++)
        {
            proben[i] = _spuren[i].Linie.Proben(0, _spuren[i].Laenge, Probe);
            gruppen[_spuren[i].Kreuzung].Add(i);
        }
        var konflikte = new List<int>[_spuren.Length];
        foreach (var g in gruppen)
        {
            foreach (int a in g) konflikte[a] = [];
            foreach (int a in g)
                foreach (int b in g)
                    if (a < b && (_spuren[a].Von == _spuren[b].Von || Nah(proben[a], proben[b])))
                    {
                        konflikte[a].Add(b);
                        konflikte[b].Add(a);
                    }
            foreach (int a in g)
            {
                konflikte[a].Sort();
                _spuren[a].Konflikte = [.. konflikte[a]];
            }
        }
        _strecken = strecken;
        _anzahl = _spuren.Length;
        var davor = new List<int>[strecken];
        for (int i = 0; i < strecken; i++) davor[i] = [];
        for (int i = strecken; i < _anzahl; i++) davor[_spuren[i].Weiter[0]].Add(i);
        _davor = new int[strecken][];
        for (int i = 0; i < strecken; i++) _davor[i] = [.. davor[i]];
        (_naechste, _kosten) = (new int[strecken][], new int[strecken][]);
    }

    private const int Probe = 700; // Abstand der Punkte, mit denen Wege verglichen werden

    /// <summary>Kommen sich zwei Punktreihen irgendwo zu nah? Beide haben höchstens <see cref="Probe"/> Abstand von Punkt zu Punkt.</summary>
    private static bool Nah((int X, int Y)[] a, (int X, int Y)[] b)
    {
        for (int i = 0; i < a.Length;)
        {
            int weiter = int.MaxValue;
            for (int k = 0; k < b.Length;)
            {
                long dx = a[i].X - b[k].X, dy = a[i].Y - b[k].Y;
                if (dx * dx + dy * dy < (long)Mindestabstand * Mindestabstand) return true;
                // Den freien Raum teilen sich beide Reihen: Springt jede höchstens die halbe Strecke, kann auch zwischen den Sprüngen nichts zu nah kommen
#if PROBE_ABKUERZUNG
                int sprung = Math.Max(1, ((int)Math.Max(Math.Abs(dx), Math.Abs(dy)) - Mindestabstand) / Probe);
#else
                int sprung = Math.Max(1, ((int)Math.Max(Math.Abs(dx), Math.Abs(dy)) - Mindestabstand) / (2 * Probe));
#endif
                weiter = Math.Min(weiter, sprung);
                k += sprung;
            }
            i += weiter;
        }
        return false;
    }

    /// <summary>Eine Haltebucht neben einer geraden Straße. Seite 1 liegt links der Fahrtrichtung, -1 rechts.</summary>
    /// <param name="stand">Länge des Stücks, auf dem gestanden wird. Sein Ende ist der Halt.</param>
    internal Spur Bucht(Spur strasse, int vonStelle, int seite, int stand, int plaetze, int tempo, int werk = 0, int nummer = 0)
    {
        const int schraeg = 18_000;
        var r = strasse.Linie.Richtung(vonStelle);
        (int X, int Y) P(int laengs, int quer)
        {
            var o = strasse.Linie.Ort(vonStelle);
            return ((int)(o.X + ((long)r.Dx * laengs - (long)r.Dy * quer) / 1000), (int)(o.Y + ((long)r.Dy * laengs + (long)r.Dx * quer) / 1000));
        }
        int q = seite * Seitenabstand, ende = 2 * schraeg + stand;
        if (vonStelle < 0 || vonStelle + ende > strasse.Laenge) throw new Baufehler("Neben der Straße ist kein Platz für die Haltebucht.", werk);
        var hinein = Linie.Bogen(P(0, 0), r, P(schraeg, q), r, schraeg * 45 / 100);
        var hinaus = Linie.Bogen(P(schraeg + stand, q), r, P(ende, 0), r, schraeg * 45 / 100);
        int ein = new Linie(hinein).Laenge;
        return Dazu(strasse, vonStelle, strasse, vonStelle + ende, new Linie([.. hinein, .. hinaus]), ein, ein + stand, plaetze, tempo, werk, nummer);
    }

    /// <summary>Ein Stellplatz quer zwischen zwei Straßen: von der einen hinein, auf die andere hinaus.</summary>
    internal Spur Stellplatz(Spur von, int vonStelle, Spur nach, int nachStelle, int radius, int tempo, int werk = 0, int nummer = 0)
    {
        var (a, b, ra, rb) = (von.Linie.Ort(vonStelle), nach.Linie.Ort(nachStelle), von.Linie.Richtung(vonStelle), nach.Linie.Richtung(nachStelle));
        (int X, int Y) ecke = (a.X + (int)((long)ra.Dx * radius / 1000), a.Y + (int)((long)ra.Dy * radius / 1000)), ecke2 = (b.X - (int)((long)rb.Dx * radius / 1000), b.Y - (int)((long)rb.Dy * radius / 1000));
        var quer = new Linie([ecke, ecke2]);
        var r = quer.Richtung(0);
        var (u, v) = (quer.Ort(radius), quer.Ort(quer.Laenge - radius));
        var hinein = Linie.Bogen(a, ra, u, r, radius * 552 / 1000);
        var hinaus = Linie.Bogen(v, r, b, rb, radius * 552 / 1000);
        int ein = new Linie(hinein).Laenge, stand = quer.Laenge - 2 * radius;
        return Dazu(von, vonStelle, nach, nachStelle, new Linie([.. hinein, .. hinaus]), ein, ein + stand, 1, tempo, werk, nummer);
    }

    /// <summary>Seitlicher Abstand einer Haltebucht von der Straße.</summary>
    public const int Seitenabstand = 4_000;

    private Spur Dazu(Spur von, int vonStelle, Spur nach, int nachStelle, Linie linie, int einBis, int halt, int plaetze, int tempo, int werk, int nummer)
    {
        int vonEng = vonStelle, freiAb = 0, freiBis = linie.Laenge, nachEng = nachStelle;
        // Wie weit reicht die Engstelle auf der Straße und auf der Nebenspur?
        static bool Eng((int X, int Y) p, (int X, int Y) q) { long dx = p.X - q.X, dy = p.Y - q.Y; return dx * dx + dy * dy < (long)Mindestabstand * Mindestabstand; }
        var (hier, dort) = (linie.Proben(0, einBis, 250), von.Linie.Proben(vonStelle, Math.Min(von.Laenge, vonStelle + einBis + 5_000), 250));
        for (int s = 0; s < hier.Length; s++)
            for (int t = 0; t < dort.Length; t++)
                if (Eng(hier[s], dort[t])) (freiAb, vonEng) = (Math.Max(freiAb, s * 250 + 250), Math.Max(vonEng, vonStelle + t * 250 + 250));
        for (int s = linie.Laenge; s >= halt; s -= 250)
        {
            var p = linie.Ort(s);
            for (int t = nachStelle; t >= Math.Max(0, nachStelle - (linie.Laenge - halt) - 5_000); t -= 250)
                if (Eng(p, nach.Linie.Ort(t))) (freiBis, nachEng) = (Math.Min(freiBis, s - 250), Math.Min(nachEng, t - 250));
        }
        if (freiAb > einBis || freiBis < halt) throw new Baufehler("Der Halteplatz liegt zu nah an der Straße.", werk);
        var neu = new Spur
        {
            Id = _spuren.Length, Name = new Spurname(3, werk, nummer), Linie = linie, Tempo = tempo, Rang = 0, Weiter = [nach.Id],
            Neben = new Nebenspur { Von = von.Id, VonStelle = vonStelle, Nach = nach.Id, NachStelle = nachStelle, EinBis = einBis, Halt = halt, Plaetze = plaetze, VonEng = vonEng, FreiAb = freiAb, FreiBis = freiBis, NachEng = Math.Max(0, nachEng) },
        };
        foreach (var alt in _spuren)
        {
            if (alt.Neben is not { } n || Weitab(neu, alt)) continue;
            foreach (bool ich in new[] { false, true })
            {
                if (Beruehrt(neu, ich, alt, n.EinBis, n.Halt) || Beruehrt(alt, ich, neu, einBis, halt)) throw new Baufehler("Hier sind schon andere Halteplätze.", alt.Name.A);
                foreach (bool er in new[] { false, true })
                {
                    if (!Beruehrt(neu, ich, alt, er ? n.Halt : 0, er ? alt.Laenge : n.EinBis)) continue;
                    if (ich) neu.Neben.KonfliktAus = [.. neu.Neben.KonfliktAus, (alt.Id, er)]; else neu.Neben.KonfliktEin = [.. neu.Neben.KonfliktEin, (alt.Id, er)];
                    if (er) n.KonfliktAus = [.. n.KonfliktAus, (neu.Id, ich)]; else n.KonfliktEin = [.. n.KonfliktEin, (neu.Id, ich)];
                }
            }
        }
        _spuren = [.. _spuren, neu];
        return neu;
    }

    private static bool Weitab(Spur a, Spur b)
    {
        // Eine Nebenspur bleibt in dem Kreis um ihre Mitte, der ihre Enden berührt
        var (p, q) = (a.Linie.Ort(a.Laenge / 2), b.Linie.Ort(b.Laenge / 2));
        long dx = p.X - q.X, dy = p.Y - q.Y, weit = (a.Laenge + b.Laenge) / 2 + Mindestabstand;
        return dx * dx + dy * dy > weit * weit;
    }

    /// <summary>Kommt die Ein- oder Ausfahrt der einen Nebenspur diesem Stück der anderen zu nah?</summary>
    private static bool Beruehrt(Spur a, bool aus, Spur b, int von, int bis)
    {
        var (p, q) = (a.Linie.Proben(aus ? a.Neben!.Halt : 0, aus ? a.Laenge : a.Neben!.EinBis, Probe), b.Linie.Proben(von, bis, Probe));
        return Nah(p, q);
    }

    /// <summary>Am Ende einer Sackgasse ist ein runder Platz: erst nach rechts ausholen, dann links herum.</summary>
    private static (Linie Linie, int Tempo) Wendeplatz(Spur von, Spur nach)
    {
        const int r = 9_000, k = r * 552 / 1000;
        var a = von.Linie.Ort(von.Laenge);
        var vor = von.Linie.Richtung(von.Laenge);
        var b = nach.Linie.Ort(0);
        var zurueck = nach.Linie.Richtung(0);
        (int Dx, int Dy) links = (-vor.Dy, vor.Dx);
        (int X, int Y) P(int laengs, int quer) => ((int)(a.X + ((long)vor.Dx * laengs + (long)links.Dx * quer) / 1000), (int)(a.Y + ((long)vor.Dy * laengs + (long)links.Dy * quer) / 1000));
        var (unten, vorn, oben) = (P(r + 4_000, 2_000 - r), P(2 * r + 4_000, 2_000), P(r + 4_000, 2_000 + r));
        (int, int) gegen = (-vor.Dx, -vor.Dy);
        return (new Linie([.. Linie.Bogen(a, vor, unten, vor, 6_000), .. Linie.Bogen(unten, vor, vorn, links, k), .. Linie.Bogen(vorn, links, oben, gegen, k), .. Linie.Bogen(oben, gegen, b, zurueck, 6_000)]), 2_800);
    }

    private static (Linie Linie, int Tempo) Durchfahrt(Spur von, Spur nach, bool wende)
    {
        var a = von.Linie.Ort(von.Laenge);
        var b = nach.Linie.Ort(0);
        var da = von.Linie.Richtung(von.Laenge);
        var db = nach.Linie.Richtung(0);
        int weit = Linie.Abstand(a.X, a.Y, b.X, b.Y);
        long gleich = ((long)da.Dx * db.Dx + (long)da.Dy * db.Dy) / 1000; // 1000 heißt geradeaus
        // Der Griff 0,39 ergibt bei 90 Grad fast genau einen Viertelkreis
        var linie = new Linie(Linie.Bogen(a, da, b, db, wende ? 13_000 : weit * 39 / 100));
        int tempo = Math.Min(von.Tempo, nach.Tempo);
        if (wende) return (linie, 1_800);
        if (gleich > 970) return (linie, tempo);
        // In der Kurve höchstens 1,2 m/s² nach außen
        long radius = gleich > 500 ? linie.Laenge * 2L : linie.Laenge * 637L / 1000;
        return (linie, Math.Min(tempo, (int)Karte.Wurzel(1_200 * radius)));
    }

    private int Dauer(Spur s) => (int)(s.Laenge * 1000L / s.Tempo) + (s.Wende && !s.Schleife ? WendeKosten : 0) + (s.Strasse >= 0 && _strassen[s.Strasse].Abriss ? AbrissKosten : 0);

    /// <summary>Für jedes Stück der Weg zu diesem Ziel: Was kommt als Nächstes, und wie lange dauert es?</summary>
    private void Suche(int ziel)
    {
        var naechste = new int[_anzahl];
        var kosten = new int[_anzahl];
        Array.Fill(naechste, -1);
        Array.Fill(kosten, Unendlich);
        // Von hinten her: dist ist die Zeit vom Ende einer Strecke bis zum Ende des Ziels
        var dist = new int[_strecken];
        Array.Fill(dist, Unendlich);
        dist[ziel] = 0;
        var offen = new PriorityQueue<int, long>();
        offen.Enqueue(ziel, ziel);
        static int Plus(int a, int b) => a == Unendlich ? a : (int)Math.Min((long)a + b, Unendlich - 1);
        while (offen.TryDequeue(out int u, out long rang))
        {
            if (rang >> 24 != dist[u]) continue; // inzwischen gibt es einen kürzeren Weg
            foreach (int p in _davor[u])
            {
                int v = _spuren[p].Von, d = Plus(Plus(dist[u], Dauer(_spuren[u])), Dauer(_spuren[p]));
                if (d >= dist[v]) continue;
                dist[v] = d;
                offen.Enqueue(v, ((long)d << 24) + v);
            }
        }
        for (int i = 0; i < _anzahl; i++)
        {
            foreach (int w in _spuren[i].Weiter)
            {
                // Auch vom Ziel zu sich selbst: einmal herum
                int nach = w < _strecken ? w : _spuren[w].Weiter[0], d = Plus(dist[nach], Dauer(_spuren[nach]));
                if (w >= _strecken) d = Plus(d, Dauer(_spuren[w]));
                if (d >= kosten[i]) continue;
                (kosten[i], naechste[i]) = (d, w);
            }
        }
        (_naechste[ziel], _kosten[ziel]) = (naechste, kosten);
    }

    /// <summary>Das nächste Stück auf dem schnellsten Weg, oder -1, wenn kein Weg hinführt.</summary>
    public int Naechste(int von, int ziel)
    {
        if (_naechste[ziel] == null) Suche(ziel);
        return _naechste[ziel]![von];
    }

    /// <summary>Fahrzeit in ms ab dem Ende von „von“ bis zum Ende von „ziel“.</summary>
    public int Fahrzeit(int von, int ziel) => von == ziel ? 0 : Runde(von, ziel);

    /// <summary>Wie <see cref="Fahrzeit"/>, aber von einer Strecke zu sich selbst einmal herum.</summary>
    public int Runde(int von, int ziel)
    {
        if (_kosten[ziel] == null) Suche(ziel);
        return _kosten[ziel]![von];
    }

    /// <summary>Kommt man von einem Halt auf der einen Strecke oder Nebenspur zum Halt auf der anderen? Ohne Straßen, die abgerissen werden sollen.</summary>
    public bool Erreichbar(int von, int ziel) => Weg(von, ziel) < AbrissKosten;

    /// <summary>Fahrzeit in ms von Halt zu Halt, grob. <see cref="int.MaxValue"/>, wenn kein Weg hinführt.</summary>
    public int Weg(int von, int ziel)
    {
        int ab = 0, bis = Unendlich;
        if (_spuren[von].Neben is { } n) (von, ab) = (n.Nach, n.NachStelle);
        if (_spuren[ziel].Neben is { } z) (ziel, bis) = (z.Von, z.VonStelle);
        return von == ziel && ab <= bis ? (_strassen[_spuren[von].Strasse].Abriss ? AbrissKosten : 0) : Runde(von, ziel);
    }
}
