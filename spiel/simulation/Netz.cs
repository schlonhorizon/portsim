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
/// <param name="Fahrweg">Über 0: kein eigenes Bauwerk, sondern ein Fahrweg auf der Fläche eines Terminals. 1 läuft längs, 2 quer.</param>
/// <param name="Schleife">Endet ein Fahrweg blind, ist dort genug Fläche zum Wenden: 1 am Anfang, 2 am Ende, 3 an beiden.</param>
public readonly record struct Strasse(int Von, int Nach, bool Beide, int Tempo, int Rang, int Werk = 0, Linie? Mitte = null, bool Abriss = false, int Ab = 0, int Fahrweg = 0, int Schleife = 0);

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
    /// <summary>Abstand der Haltelinie von der Mitte der Kreuzung. Treffen sich zwei Straßen spitz, liegt sie weiter draußen.</summary>
    public const int Kreuzungsradius = 13_000;
    /// <summary>Abstand der Spurmitte von der Straßenmitte, wenn es zwei Richtungen gibt.</summary>
    public const int Spurversatz = 2_000;
    /// <summary>So nah dürfen sich zwei Wege durch eine Kreuzung kommen, bevor nur noch einer fahren darf.</summary>
    public const int Mindestabstand = 3_300;
    /// <summary>Hinter jeder Kreuzung muss das längste Fahrzeug stehen können, ohne sie zu versperren. Bleibt zwischen zweien weniger, werden sie zu einer.</summary>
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
    private readonly (int Von, int Nach)[] _abstand; // je Straße die Haltelinien an beiden Enden
    private readonly int[] _gruppe;                  // je Knoten die Kreuzung, zu der er gehört
    // Je Ziel ein Wegweiser, sobald ihn jemand braucht: was als Nächstes kommt und wie lange es dauert
    [NurHilfe] private readonly int[]?[] _naechste, _kosten;

    public IReadOnlyList<Knoten> Knoten => _knoten;
    public IReadOnlyList<Strasse> Strassen => _strassen;
    public IReadOnlyList<Spur> Spuren => _spuren;
    internal Spur[] Feld => _spuren;

    /// <summary>So weit vor den beiden Enden dieser Straße wird vor der Kreuzung gehalten.</summary>
    public (int Von, int Nach) Halteabstand(int strasse) => _abstand[strasse];
    /// <summary>Ist dieses Stück so kurz, dass es ganz zu einer Kreuzung gehört?</summary>
    public bool Innen(int strasse) => _gruppe[_strassen[strasse].Von] == _gruppe[_strassen[strasse].Nach] && _strassen[strasse].Von != _strassen[strasse].Nach && Kurz(strasse);
    /// <summary>Kreuzungen, die zusammengewachsen sind, haben dieselbe Nummer.</summary>
    public int Gruppe(int knoten) => _gruppe[knoten];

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
        _abstand = Haltelinien(_knoten, _strassen);
        // Liegen zwei Kreuzungen so nah beieinander, dass dazwischen kein Lkw stehen kann, sind sie eine
        _gruppe = new int[_knoten.Length];
        for (int i = 0; i < _gruppe.Length; i++) _gruppe[i] = i;
        var innen = new List<int>[_knoten.Length]; // je Knoten die kurzen Stücke, die an ihm hängen
        for (int i = 0; i < _strassen.Length; i++)
        {
            if (!Kurz(i)) continue;
            var s = _strassen[i];
            (innen[s.Von] ??= []).Add(i);
            (innen[s.Nach] ??= []).Add(i);
            int g = Math.Min(_gruppe[s.Von], _gruppe[s.Nach]), weg = Math.Max(_gruppe[s.Von], _gruppe[s.Nach]);
            if (g != weg) for (int k = 0; k < _gruppe.Length; k++) if (_gruppe[k] == weg) _gruppe[k] = g;
        }
        var spuren = new List<Spur>();
        var anfang = new List<int>(); // Knoten, an dem die Strecke beginnt
        var ende = new List<int>();
        for (int i = 0; i < _strassen.Length; i++)
        {
            if (Kurz(i)) continue;
            var s = _strassen[i];
            Strecke(s.Von, s.Nach, false);
            if (s.Beide) Strecke(s.Nach, s.Von, true);
            void Strecke(int von, int nach, bool gegen)
            {
                var (a, b) = (_knoten[von], _knoten[nach]);
                long l = Lang(i);
                int kurzA = gegen ? _abstand[i].Nach : _abstand[i].Von, kurzB = gegen ? _abstand[i].Von : _abstand[i].Nach;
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
                spuren.Add(new Spur { Id = spuren.Count, Name = new Spurname(1, s.Werk, 2 * s.Fahrweg + (gegen ? 1 : 0)), Strasse = i, Gegen = gegen, VomRand = a.Rand, ZumRand = b.Rand, Tempo = tempo, Rang = s.Rang, Linie = linie });
                anfang.Add(von);
                ende.Add(nach);
            }
        }
        int strecken = spuren.Count;
        for (int e = 0; e < strecken; e++)
        {
            var weiter = new List<int>();
            var her = _knoten[ende[e]].Rand || innen[ende[e]] == null ? null : Herkunft(ende[e], innen);
            for (int a = 0; a < strecken; a++)
            {
                if (_gruppe[anfang[a]] != _gruppe[ende[e]] || _knoten[ende[e]].Rand) continue;
                bool wende = spuren[a].Strasse == spuren[e].Strasse;
                if (wende && anfang[a] != ende[e]) continue; // dieselbe Straße beginnt und endet hier, zurück kommt man auch anders
                (Linie Linie, int Tempo) weg;
                int blind = spuren[e].Gegen ? 1 : 2;
                bool schleife = wende && grad[ende[e]] == 1 && (_strassen[spuren[e].Strasse].Schleife & blind) != 0;
                if (anfang[a] == ende[e]) weg = schleife ? Wendeplatz(spuren[e], spuren[a]) : Durchfahrt(spuren[e], spuren[a], wende);
                else if (her == null || her[anfang[a]] < 0) continue; // gegen eine Einbahnstraße
                else weg = Hindurch(spuren[e], spuren[a], ende[e], anfang[a], her);
                // Liegen Straßen spitz oder dicht nebeneinander, läuft ein solcher Weg neben sich selbst zurück. Dann gilt er wie jedes Wenden: langsam, und nur, wenn es nicht anders geht
                if (!wende && weg.Linie.Kehre() >= 0) (wende, weg.Tempo) = (true, 1_800);
                weiter.Add(spuren.Count);
                spuren.Add(new Spur
                {
                    Id = spuren.Count, Name = new Spurname(2, spuren[e].Name.A, spuren[e].Name.B, spuren[a].Name.A, spuren[a].Name.B), Linie = weg.Linie, Tempo = weg.Tempo, Rang = spuren[e].Rang,
                    Kreuzung = _gruppe[ende[e]], Von = e, Wende = wende, Schleife = schleife, Weiter = [a],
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

    private int Lang(int strasse)
    {
        var s = _strassen[strasse];
        return s.Mitte?.Laenge ?? Linie.Abstand(_knoten[s.Von].X, _knoten[s.Von].Y, _knoten[s.Nach].X, _knoten[s.Nach].Y);
    }

    private bool Kurz(int strasse) => Lang(strasse) - _abstand[strasse].Von - _abstand[strasse].Nach < KuerzesteStrecke;

    /// <summary>Wo vor einer Kreuzung gehalten wird. Je spitzer sich zwei Straßen treffen, desto länger liegen ihre Fahrbahnen noch aufeinander.</summary>
    private static (int, int)[] Haltelinien(Knoten[] knoten, Strasse[] strassen)
    {
        var arme = new List<(Achse Richtung, int Strasse, bool Hinten)>[knoten.Length];
        var abstand = new (int Von, int Nach)[strassen.Length];
        for (int i = 0; i < strassen.Length; i++)
        {
            var s = strassen[i];
            var (a, b) = Richtungen(knoten, s);
            (arme[s.Von] ??= []).Add((a, i, false));
            (arme[s.Nach] ??= []).Add((b, i, true));
        }
        for (int k = 0; k < arme.Length; k++)
        {
            if (arme[k] == null) continue;
            foreach (var a in arme[k])
            {
                long naechster = -1_000_000;
                foreach (var b in arme[k]) if (b != a) naechster = Math.Max(naechster, a.Richtung.Gleich(b.Richtung));
                naechster = Math.Min(naechster, 970_000);
                int weit = knoten[k].Rand ? 0 : Math.Max(Kreuzungsradius, (int)(Hafenplan.Strassenhalb * Karte.Wurzel((1_000_000 + naechster) * 1_000_000_000_000 / (1_000_000 - naechster)) / 1_000_000));
                if (a.Hinten) abstand[a.Strasse].Nach = weit; else abstand[a.Strasse].Von = weit;
            }
        }
        return abstand;
    }

    /// <summary>In welche Richtung eine Straße ihre beiden Enden verlässt.</summary>
    internal static (Achse Von, Achse Nach) Richtungen(IReadOnlyList<Knoten> knoten, Strasse s)
    {
        (int X, int Y) a = (knoten[s.Von].X, knoten[s.Von].Y), b = (knoten[s.Nach].X, knoten[s.Nach].Y);
        if (s.Mitte is not { } m) return (Achse.Von(a, b), Achse.Von(b, a));
        int weit = Math.Min(Kreuzungsradius, m.Laenge / 2);
        return (Achse.Von(a, m.Ort(weit)), Achse.Von(b, m.Ort(m.Laenge - weit)));
    }

    /// <summary>Kürzeste Wege durch eine zusammengewachsene Kreuzung: je Knoten das Stück, über das man ankommt. -1 heißt: kommt man nicht hin.</summary>
    private int[] Herkunft(int start, List<int>[] innen)
    {
        var weit = new int[_knoten.Length];
        var her = new int[_knoten.Length];
        Array.Fill(weit, Unendlich);
        Array.Fill(her, -1);
        weit[start] = 0;
        var offen = new List<int> { start };
        while (offen.Count > 0)
        {
            int beste = 0;
            for (int i = 1; i < offen.Count; i++) if (weit[offen[i]] < weit[offen[beste]]) beste = i;
            int k = offen[beste];
            offen.RemoveAt(beste);
            foreach (int nr in innen[k])
            {
                var s = _strassen[nr];
                if (s.Nach == k && !s.Beide) continue;
                int dort = s.Von == k ? s.Nach : s.Von, d = weit[k] + Lang(nr);
                if (d >= weit[dort]) continue;
                (weit[dort], her[dort]) = (d, nr);
                offen.Add(dort);
            }
        }
        return her;
    }

    /// <summary>Der Weg durch eine zusammengewachsene Kreuzung, über die kurzen Stücke dazwischen.</summary>
    private (Linie, int) Hindurch(Spur von, Spur nach, int ab, int bis, int[] her)
    {
        var punkte = new List<((int X, int Y) P, (int Dx, int Dy) R)> { (nach.Linie.Ort(0), nach.Linie.Richtung(0)) };
        for (int k = bis; k != ab;)
        {
            var s = _strassen[her[k]];
            bool gegen = s.Von == k;
            var mitte = s.Mitte ?? new Linie([(_knoten[s.Von].X, _knoten[s.Von].Y), (_knoten[s.Nach].X, _knoten[s.Nach].Y)]);
            if (mitte.Laenge >= 16_000)
            {
                var (p, r) = (mitte.Ort(mitte.Laenge / 2), mitte.Richtung(mitte.Laenge / 2));
                if (gegen) r = (-r.Dx, -r.Dy);
                int versatz = s.Beide ? Spurversatz : 0;
                punkte.Add(((p.X + r.Dy * versatz / 1000, p.Y - r.Dx * versatz / 1000), r));
            }
            k = gegen ? s.Nach : s.Von;
        }
        punkte.Add((von.Linie.Ort(von.Laenge), von.Linie.Richtung(von.Laenge)));
        punkte.Reverse();
        var linie = new List<(int, int)>();
        int tempo = Math.Min(von.Tempo, nach.Tempo);
        for (int i = 0; i + 1 < punkte.Count; i++)
        {
            var (teil, hier) = Kurve(punkte[i].P, punkte[i].R, punkte[i + 1].P, punkte[i + 1].R, tempo);
            for (int n = 0; n < teil.Punkte; n++) linie.Add(teil.Punkt(n));
            tempo = Math.Min(tempo, hier);
        }
        return (new Linie(linie), tempo);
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
    /// <summary>So viel Straße bleibt hinter einer Haltebucht mindestens, damit dort jemand vor der Kreuzung warten kann.</summary>
    internal const int Auslauf = 200;

    internal Spur Bucht(Spur strasse, int vonStelle, int seite, int stand, int plaetze, int tempo, int werk = 0, int nummer = 0, int schraeg = 18_000)
    {
        var r = strasse.Linie.Richtung(vonStelle);
        (int X, int Y) P(int laengs, int quer)
        {
            var o = strasse.Linie.Ort(vonStelle);
            return ((int)(o.X + ((long)r.Dx * laengs - (long)r.Dy * quer) / 1000), (int)(o.Y + ((long)r.Dy * laengs + (long)r.Dx * quer) / 1000));
        }
        int q = seite * Seitenabstand, ende = 2 * schraeg + stand;
        if (vonStelle < 0 || vonStelle + ende > strasse.Laenge - Auslauf) throw new Baufehler("Neben der Straße ist kein Platz für die Haltebucht.", werk);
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
        (int X, int Y)[]? steht = null;
        foreach (var alt in _spuren) // erst alles prüfen, dann eintragen: Wer hier scheitert, hinterlässt nichts
        {
            // Der Weg durch eine verwachsene Kreuzung kann weit ausholen. Wer in der Bucht steht, darf ihm nicht im Weg sein
            if (alt.Kreuzung >= 0 && !Weitab(neu, alt) && Nah(steht ??= linie.Proben(einBis, halt, Probe), alt.Linie.Proben(0, alt.Laenge, Probe))) throw new Baufehler("Der Halteplatz liegt zu nah an der Kreuzung.", werk);
            if (alt.Neben is not { } n || Weitab(neu, alt)) continue;
            foreach (bool ich in new[] { false, true })
                if (Beruehrt(neu, ich, alt, n.EinBis, n.Halt) || Beruehrt(alt, ich, neu, einBis, halt)) throw new Baufehler("Hier sind schon andere Halteplätze.", alt.Name.A);
        }
        foreach (var alt in _spuren)
        {
            if (alt.Neben is not { } n || Weitab(neu, alt)) continue;
            foreach (bool ich in new[] { false, true })
            {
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
        var (a, b) = (von.Linie.Ort(von.Laenge), nach.Linie.Ort(0));
        var (da, db) = (von.Linie.Richtung(von.Laenge), nach.Linie.Richtung(0));
        return wende ? (new Linie(Linie.Bogen(a, da, b, db, 13_000)), 1_800) : Kurve(a, da, b, db, Math.Min(von.Tempo, nach.Tempo));
    }

    private static (Linie Linie, int Tempo) Kurve((int X, int Y) a, (int Dx, int Dy) da, (int X, int Y) b, (int Dx, int Dy) db, int tempo)
    {
        int weit = Linie.Abstand(a.X, a.Y, b.X, b.Y);
        long gleich = ((long)da.Dx * db.Dx + (long)da.Dy * db.Dy) / 1000; // 1000 heißt geradeaus
        // Der Griff 0,39 ergibt bei 90 Grad fast genau einen Viertelkreis
        var linie = new Linie(Linie.Bogen(a, da, b, db, weit * 39 / 100));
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
