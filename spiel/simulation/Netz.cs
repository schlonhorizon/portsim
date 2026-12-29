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
    private readonly Spur[] _spuren;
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
        (_naechste, _kosten) = Wegweiser();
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
    public int Naechste(int von, int ziel) => _naechste[von * _spuren.Length + ziel];

    /// <summary>Fahrzeit in ms ab dem Ende von „von“ bis zum Ende von „ziel“.</summary>
    public int Fahrzeit(int von, int ziel) => von == ziel ? 0 : _kosten[von * _spuren.Length + ziel];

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
