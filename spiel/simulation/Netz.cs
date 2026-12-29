using System;
using System.Collections.Generic;
using System.IO;

namespace Portsim.Simulation;

public readonly record struct Knoten(string Name, int X, int Y);

/// <param name="Beide">Je eine Spur in beide Richtungen, sonst nur von Von nach Nach.</param>
/// <param name="Tempo">mm/s</param>
/// <param name="Rang">Die höhere Zahl hat an Kreuzungen Vorfahrt. Bei gleichem Rang gilt rechts vor links.</param>
public readonly record struct Strasse(int Von, int Nach, bool Beide, int Tempo, int Rang);

/// <summary>Ein Stück Fahrbahn in einer Richtung: entweder eine Strecke zwischen zwei Kreuzungen oder ein Weg durch eine Kreuzung.</summary>
public sealed class Spur
{
    public int Id { get; internal init; }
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

/// <summary>Das Straßennetz. Entsteht aus Kreuzungen und Straßen und steht während des Fahrens fest.</summary>
public sealed class Netz
{
    /// <summary>Abstand der Haltelinie von der Mitte der Kreuzung.</summary>
    public const int Kreuzungsradius = 13_000;
    /// <summary>Abstand der Spurmitte von der Straßenmitte, wenn es zwei Richtungen gibt.</summary>
    public const int Spurversatz = 2_000;
    /// <summary>So nah dürfen sich zwei Wege durch eine Kreuzung kommen, bevor nur noch einer fahren darf.</summary>
    private const int Mindestabstand = 3_300;
    /// <summary>Hinter jeder Kreuzung muss das längste Fahrzeug stehen können, ohne sie zu versperren.</summary>
    public const int KuerzesteStrecke = 20_000;
    private const int WendeKosten = 900_000;

    private readonly Knoten[] _knoten;
    private readonly Strasse[] _strassen;
    private Spur[] _spuren;
    private readonly int _anzahl; // ohne Nebenspuren, für den Wegweiser
    private readonly int[] _naechste; // [von * Anzahl + ziel]
    private readonly int[] _kosten;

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
        var strasse = new List<int>();
        for (int i = 0; i < _strassen.Length; i++)
        {
            var s = _strassen[i];
            Strecke(s.Von, s.Nach);
            if (s.Beide) Strecke(s.Nach, s.Von);
            void Strecke(int von, int nach)
            {
                var (a, b) = (_knoten[von], _knoten[nach]);
                long l = Linie.Abstand(a.X, a.Y, b.X, b.Y);
                int kurzA = grad[von] > 1 ? Kreuzungsradius : 0, kurzB = grad[nach] > 1 ? Kreuzungsradius : 0;
                if (l - kurzA - kurzB < KuerzesteStrecke) throw new InvalidDataException($"Straße {a.Name} bis {b.Name} ist zu kurz: Zwischen zwei Kreuzungen müssen {KuerzesteStrecke / 1000} m frei sein");
                long dx = b.X - a.X, dy = b.Y - a.Y;
                int versatz = s.Beide ? Spurversatz : 0; // rechts der Mitte
                int qx = (int)(dy * versatz / l), qy = (int)(-dx * versatz / l);
                spuren.Add(new Spur
                {
                    Id = spuren.Count, Tempo = s.Tempo, Rang = s.Rang,
                    Linie = new Linie([((int)(a.X + dx * kurzA / l) + qx, (int)(a.Y + dy * kurzA / l) + qy), ((int)(b.X - dx * kurzB / l) + qx, (int)(b.Y - dy * kurzB / l) + qy)]),
                });
                anfang.Add(von);
                ende.Add(nach);
                strasse.Add(i);
            }
        }
        int strecken = spuren.Count;
        for (int e = 0; e < strecken; e++)
        {
            var weiter = new List<int>();
            for (int a = 0; a < strecken; a++)
            {
                if (anfang[a] != ende[e] || grad[ende[e]] == 1) continue; // am offenen Ende geht es von der Karte
                bool wende = strasse[a] == strasse[e];
                var weg = Durchfahrt(spuren[e], spuren[a], wende);
                weiter.Add(spuren.Count);
                spuren.Add(new Spur
                {
                    Id = spuren.Count, Linie = weg.Linie, Tempo = weg.Tempo, Rang = spuren[e].Rang,
                    Kreuzung = ende[e], Von = e, Wende = wende, Weiter = [a],
                });
            }
            spuren[e].Weiter = [.. weiter];
        }
        _spuren = [.. spuren];
        foreach (var a in _spuren)
        {
            if (a.Kreuzung < 0) continue;
            var k = new List<int>();
            foreach (var b in _spuren)
                if (b != a && b.Kreuzung == a.Kreuzung && (b.Von == a.Von || Naehe(a.Linie, b.Linie) < Mindestabstand)) k.Add(b.Id);
            a.Konflikte = [.. k];
        }
        _anzahl = _spuren.Length;
        (_naechste, _kosten) = Wegweiser();
    }

    /// <summary>Eine Haltebucht neben einer geraden Straße. Seite 1 liegt links der Fahrtrichtung, -1 rechts.</summary>
    /// <param name="stand">Länge des Stücks, auf dem gestanden wird. Sein Ende ist der Halt.</param>
    internal Spur Bucht(Spur strasse, int vonStelle, int seite, int stand, int plaetze, int tempo)
    {
        const int schraeg = 18_000;
        var r = strasse.Linie.Richtung(vonStelle);
        (int X, int Y) P(int laengs, int quer)
        {
            var o = strasse.Linie.Ort(vonStelle);
            return ((int)(o.X + ((long)r.Dx * laengs - (long)r.Dy * quer) / 1000), (int)(o.Y + ((long)r.Dy * laengs + (long)r.Dx * quer) / 1000));
        }
        int q = seite * Seitenabstand, ende = 2 * schraeg + stand;
        if (vonStelle < 0 || vonStelle + ende > strasse.Laenge) throw new InvalidDataException("Haltebucht passt nicht neben die Straße");
        var hinein = Linie.Bogen(P(0, 0), r, P(schraeg, q), r, schraeg * 45 / 100);
        var hinaus = Linie.Bogen(P(schraeg + stand, q), r, P(ende, 0), r, schraeg * 45 / 100);
        int ein = new Linie(hinein).Laenge;
        return Dazu(strasse, vonStelle, strasse, vonStelle + ende, new Linie([.. hinein, .. hinaus]), ein, ein + stand, plaetze, tempo);
    }

    /// <summary>Ein Stellplatz quer zwischen zwei Straßen: von der einen hinein, auf die andere hinaus.</summary>
    internal Spur Stellplatz(Spur von, int vonStelle, Spur nach, int nachStelle, int radius, int tempo)
    {
        var (a, b, ra, rb) = (von.Linie.Ort(vonStelle), nach.Linie.Ort(nachStelle), von.Linie.Richtung(vonStelle), nach.Linie.Richtung(nachStelle));
        (int X, int Y) ecke = (a.X + (int)((long)ra.Dx * radius / 1000), a.Y + (int)((long)ra.Dy * radius / 1000)), ecke2 = (b.X - (int)((long)rb.Dx * radius / 1000), b.Y - (int)((long)rb.Dy * radius / 1000));
        var quer = new Linie([ecke, ecke2]);
        var r = quer.Richtung(0);
        var (u, v) = (quer.Ort(radius), quer.Ort(quer.Laenge - radius));
        var hinein = Linie.Bogen(a, ra, u, r, radius * 552 / 1000);
        var hinaus = Linie.Bogen(v, r, b, rb, radius * 552 / 1000);
        int ein = new Linie(hinein).Laenge, stand = quer.Laenge - 2 * radius;
        return Dazu(von, vonStelle, nach, nachStelle, new Linie([.. hinein, .. hinaus]), ein, ein + stand, 1, tempo);
    }

    /// <summary>Seitlicher Abstand einer Haltebucht von der Straße.</summary>
    public const int Seitenabstand = 4_000;

    private Spur Dazu(Spur von, int vonStelle, Spur nach, int nachStelle, Linie linie, int einBis, int halt, int plaetze, int tempo)
    {
        int vonEng = vonStelle, freiAb = 0, freiBis = linie.Laenge, nachEng = nachStelle;
        bool Nah(Linie l, int s, Linie m, int t) { var (p, q) = (l.Ort(s), m.Ort(t)); return Linie.Abstand(p.X, p.Y, q.X, q.Y) < Mindestabstand; }
        // Wie weit reicht die Engstelle auf der Straße und auf der Nebenspur?
        for (int s = 0; s <= einBis; s += 250)
            for (int t = vonStelle; t <= Math.Min(von.Laenge, vonStelle + einBis + 5_000); t += 250)
                if (Nah(linie, s, von.Linie, t)) (freiAb, vonEng) = (Math.Max(freiAb, s + 250), Math.Max(vonEng, t + 250));
        for (int s = linie.Laenge; s >= halt; s -= 250)
            for (int t = nachStelle; t >= Math.Max(0, nachStelle - (linie.Laenge - halt) - 5_000); t -= 250)
                if (Nah(linie, s, nach.Linie, t)) (freiBis, nachEng) = (Math.Min(freiBis, s - 250), Math.Min(nachEng, t - 250));
        if (freiAb > einBis || freiBis < halt) throw new InvalidDataException("Nebenspur liegt zu nah an der Straße");
        var neu = new Spur
        {
            Id = _spuren.Length, Linie = linie, Tempo = tempo, Rang = 0, Weiter = [nach.Id],
            Neben = new Nebenspur { Von = von.Id, VonStelle = vonStelle, Nach = nach.Id, NachStelle = nachStelle, EinBis = einBis, Halt = halt, Plaetze = plaetze, VonEng = vonEng, FreiAb = freiAb, FreiBis = freiBis, NachEng = Math.Max(0, nachEng) },
        };
        foreach (var alt in _spuren)
        {
            if (alt.Neben is not { } n) continue;
            foreach (bool ich in new[] { false, true })
            {
                if (Beruehrt(neu, ich, alt, n.EinBis, n.Halt) || Beruehrt(alt, ich, neu, einBis, halt)) throw new InvalidDataException("Zwei Nebenspuren liegen zu nah beieinander");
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

    /// <summary>Kommt die Ein- oder Ausfahrt der einen Nebenspur diesem Stück der anderen zu nah?</summary>
    private static bool Beruehrt(Spur a, bool aus, Spur b, int von, int bis)
    {
        for (int s = aus ? a.Neben!.Halt : 0; s <= (aus ? a.Laenge : a.Neben!.EinBis); s += 700)
            for (int t = von; t <= bis; t += 700)
            {
                var (p, q) = (a.Linie.Ort(s), b.Linie.Ort(t));
                if (Linie.Abstand(p.X, p.Y, q.X, q.Y) < Mindestabstand) return true;
            }
        return false;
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

    private static int Naehe(Linie a, Linie b)
    {
        int naechste = int.MaxValue;
        for (int s = 0; s <= a.Laenge; s += 700)
        {
            var p = a.Ort(s);
            for (int t = 0; t <= b.Laenge; t += 700)
            {
                var q = b.Ort(t);
                naechste = Math.Min(naechste, Linie.Abstand(p.X, p.Y, q.X, q.Y));
            }
        }
        return naechste;
    }

    private int Dauer(Spur s) => (int)(s.Laenge * 1000L / s.Tempo) + (s.Wende ? WendeKosten : 0);

    /// <summary>Für jedes Paar aus Stück und Ziel: Was kommt als Nächstes, und wie lange dauert es?</summary>
    private (int[], int[]) Wegweiser()
    {
        int n = _spuren.Length;
        var naechste = new int[n * n];
        var kosten = new int[n * n];
        Array.Fill(naechste, -1);
        Array.Fill(kosten, int.MaxValue);
        var davor = new List<int>[n];
        for (int i = 0; i < n; i++) davor[i] = [];
        foreach (var s in _spuren) foreach (int w in s.Weiter) davor[w].Add(s.Id);
        var dist = new int[n];
        var fertig = new bool[n];
        for (int ziel = 0; ziel < n; ziel++)
        {
            Array.Fill(dist, int.MaxValue);
            Array.Fill(fertig, false);
            dist[ziel] = 0;
            while (true)
            {
                int u = -1;
                for (int i = 0; i < n; i++) if (!fertig[i] && dist[i] < int.MaxValue && (u < 0 || dist[i] < dist[u])) u = i;
                if (u < 0) break;
                fertig[u] = true;
                foreach (int v in davor[u])
                {
                    int d = dist[u] + Dauer(_spuren[u]);
                    if (d < dist[v]) dist[v] = d;
                }
            }
            for (int von = 0; von < n; von++)
            {
                // Auch vom Ziel zu sich selbst: einmal herum
                int beste = int.MaxValue;
                foreach (int w in _spuren[von].Weiter)
                {
                    if (dist[w] == int.MaxValue) continue;
                    int d = dist[w] + Dauer(_spuren[w]);
                    if (d >= beste) continue;
                    beste = d;
                    naechste[von * n + ziel] = w;
                }
                kosten[von * n + ziel] = beste;
            }
        }
        return (naechste, kosten);
    }

    /// <summary>Das nächste Stück auf dem schnellsten Weg, oder -1, wenn kein Weg hinführt.</summary>
    public int Naechste(int von, int ziel) => _naechste[von * _anzahl + ziel];

    /// <summary>Fahrzeit in ms ab dem Ende von „von“ bis zum Ende von „ziel“.</summary>
    public int Fahrzeit(int von, int ziel) => von == ziel ? 0 : Runde(von, ziel);

    /// <summary>Wie <see cref="Fahrzeit"/>, aber von einer Strecke zu sich selbst einmal herum.</summary>
    public int Runde(int von, int ziel) => _kosten[von * _anzahl + ziel];

    /// <summary>Die Strecke zwischen zwei Kreuzungen in dieser Richtung.</summary>
    public Spur Strecke(string von, string nach)
    {
        int nr = 0;
        foreach (var s in _strassen)
        {
            string a = _knoten[s.Von].Name, b = _knoten[s.Nach].Name;
            if (a == von && b == nach) return _spuren[nr];
            nr++;
            if (!s.Beide) continue;
            if (b == von && a == nach) return _spuren[nr];
            nr++;
        }
        throw new InvalidDataException($"Es gibt keine Straße von {von} nach {nach}");
    }
}
