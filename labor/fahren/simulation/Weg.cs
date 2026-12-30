using System;
using System.Collections.Generic;

namespace Portsim.Fahrversuch;

/// <summary>Ein Stück mit gleichem Lenkeinschlag: Länge in mm, Drehung in Winkelteilen, links über 0.</summary>
public readonly record struct Stueck(int Laenge, int Drehung, bool Zurueck);

/// <summary>
/// Ein gefahrener Weg, in Schritten von einem Meter. Zu jeder Zelle steht dabei, in welchen Schritten das Fahrzeug sie berührt.
/// Der Weg gehört einem Fahrzeug mit genau diesem Anfang und Ziel. Niemand sonst muss ihn benutzen.
/// </summary>
public sealed class Weg
{
    /// <summary>Luft ringsum, in der kein anderes Fahrzeug sein darf.</summary>
    public const int Rand = 250;
    public const int Schritt = 1000;

    public required int Schritte { get; init; }
    /// <summary>Der letzte Schritt ist kürzer oder länger als ein Meter.</summary>
    public required int LetzterSchritt { get; init; }
    public required Lage[] Lagen { get; init; }
    public required bool[] Zurueck { get; init; }
    /// <summary>Höchste Tempostufe an jedem Punkt.</summary>
    public required byte[] Stufe { get; init; }
    public required int[] Zellen { get; init; }
    public required ushort[] Rein { get; init; }
    public required ushort[] Raus { get; init; }
    /// <summary>Dieselben Zellen in der Reihenfolge, in der sie frei werden.</summary>
    public int[] NachRaus => _nachRaus ??= Ordne();
    private int[]? _nachRaus;

    private int[] Ordne()
    {
        var nachRaus = new int[Zellen.Length];
        var beginn = new int[Schritte + 1];
        foreach (ushort r in Raus) beginn[r + 1]++;
        for (int i = 1; i <= Schritte; i++) beginn[i] += beginn[i - 1];
        for (int i = 0; i < Raus.Length; i++) nachRaus[beginn[Raus[i]]++] = i;
        return nachRaus;
    }

    /// <summary>Halteplätze, die der Weg berührt, auch Anfang und Ziel.</summary>
    public required Menge Beruehrt { get; init; }

    /// <summary>Höchste Stufe an jedem Punkt, bei der die nächsten Kurven noch rechtzeitig erreicht werden.</summary>
    public byte[] Bremsstufe => _bremsstufe ??= Bremse();
    private byte[]? _bremsstufe;

    private byte[] Bremse()
    {
        var k = (byte[])Stufe.Clone();
        for (int i = Schritte - 1; i > 0; i--) if (k[i] > 0) k[i] = (byte)Math.Min(k[i], k[i + 1] + 2);
        return k;
    }

    private int _freifahrt = -1;
    /// <summary>Millisekunden bis zum Ziel, wenn niemand im Weg ist.</summary>
    public int Freifahrt
    {
        get
        {
            if (_freifahrt >= 0) return _freifahrt;
            var k = new int[Schritte + 1];
            for (int i = 1; i <= Schritte; i++) k[i] = Math.Min(Stufe[i], k[i - 1] + 1);
            for (int i = Schritte - 1; i >= 0; i--) k[i] = Math.Min(k[i], k[i + 1] + 2);
            int t = 0;
            for (int i = 0; i < Schritte; i++) t += Tempo.Zeit(k[i], k[i + 1]) * SchrittLaenge(i) / Schritt;
            return _freifahrt = t;
        }
    }

    public int Laenge => (Schritte - 1) * Schritt + LetzterSchritt;
    public int SchrittLaenge(int i) => i == Schritte - 1 ? LetzterSchritt : Schritt;

    /// <summary>Stelle auf dem Weg, dazwischen gerade verbunden.</summary>
    public Lage Bei(int schritt, int mm)
    {
        if (schritt >= Schritte) return Lagen[Schritte];
        var (a, b) = (Lagen[schritt], Lagen[schritt + 1]);
        int l = SchrittLaenge(schritt);
        return new Lage(a.X + (int)Zahl.Rund((long)(b.X - a.X) * mm, l), a.Y + (int)Zahl.Rund((long)(b.Y - a.Y) * mm, l),
            (a.Richtung + (int)Zahl.Rund((long)Zahl.Diff(b.Richtung, a.Richtung) * mm, l)) & 65535, (a.Hinten + (int)Zahl.Rund((long)Zahl.Diff(b.Hinten, a.Hinten) * mm, l)) & 65535);
    }
}

/// <summary>Macht aus Lenkstücken einen Weg. Fährt das Fahrzeug dazu in Zehntelmetern ab, der Anhänger läuft nach.</summary>
public sealed class Wegbauer(Flaeche flaeche)
{
    private const int Fein = 100;
    private readonly int[] _stempel = new int[flaeche.Spalten * flaeche.Zeilen];
    private readonly int[] _platz = new int[flaeche.Spalten * flaeche.Zeilen];
    private int _nr;
    private readonly List<int> _zellen = [], _raster = [];
    private readonly List<ushort> _rein = [], _raus = [];
    private readonly List<(Lage Lage, int Radius, bool Zurueck)> _fein = [];

    public Weg Baue(Fahrzeugart art, in Lage von, in Lage nach, IReadOnlyList<Stueck> stuecke)
    {
        // 1. Abfahren
        _fein.Clear();
        _fein.Add((von, int.MaxValue, stuecke[0].Zurueck));
        long x = (long)von.X << 8, y = (long)von.Y << 8, w = (long)von.Richtung << 8, h = (long)von.Hinten << 8;
        foreach (var st in stuecke)
        {
            int n = Math.Max(1, (st.Laenge + Fein / 2) / Fein);
            int radius = st.Drehung == 0 ? int.MaxValue : (int)(st.Laenge * Zahl.JeBogenTausend / 1000 / Math.Abs(st.Drehung));
            long w0 = w;
            for (int i = 1; i <= n; i++)
            {
                long d = ((long)st.Laenge * i << 8) / n - ((long)st.Laenge * (i - 1) << 8) / n;
                if (st.Zurueck) d = -d;
                long neu = w0 + ((long)st.Drehung << 8) * i / n;
                int m = (int)((w + neu) / 2 >> 8);
                x += d * Zahl.Cos(m) >> Zahl.Bits;
                y += d * Zahl.Sin(m) >> Zahl.Bits;
                w = neu;
                if (art.Zuglaenge > 0) h += (d * Zahl.Sin((int)((w - h) >> 8)) >> Zahl.Bits) * Zahl.JeBogenTausend / 1000 / art.Zuglaenge;
                else h = w;
                _fein.Add((new Lage((int)(x >> 8), (int)(y >> 8), (int)(w >> 8) & 65535, (int)(h >> 8) & 65535), radius, st.Zurueck));
            }
        }

        // 2. Die letzten Millimeter bis zum Ziel auf das Ende verteilen
        int alle = _fein.Count - 1;
        var ende = _fein[alle].Lage;
        int ex = nach.X - ende.X, ey = nach.Y - ende.Y, er = Zahl.Diff(nach.Richtung, ende.Richtung), eh = Zahl.Diff(nach.Hinten, ende.Hinten), aus = Math.Min(80, alle);
        for (int i = alle - aus; i <= alle; i++)
        {
            int t = i - (alle - aus);
            var (l, r, z) = _fein[i];
            _fein[i] = (new Lage(l.X + ex * t / aus, l.Y + ey * t / aus, (l.Richtung + er * t / aus) & 65535, (l.Hinten + eh * t / aus) & 65535), r, z);
        }

        // 3. Auf Meter bringen
        const int je = Weg.Schritt / Fein;
        int schritte = Math.Max(1, (alle + je / 2) / je);
        var lagen = new Lage[schritte + 1];
        var stufe = new byte[schritte + 1];
        var zurueck = new bool[schritte];
        for (int i = 0; i <= schritte; i++)
        {
            int f = i == schritte ? alle : i * je;
            lagen[i] = _fein[f].Lage;
            int radius = int.MaxValue;
            bool wechsel = false;
            for (int q = Math.Max(1, f - je); q <= Math.Min(alle, f + je); q++)
            {
                radius = Math.Min(radius, _fein[q].Radius);
                wechsel |= q > 1 && _fein[q].Zurueck != _fein[q - 1].Zurueck;
            }
            if (i < schritte) zurueck[i] = _fein[Math.Min(alle, f + je / 2)].Zurueck;
            int k = radius == int.MaxValue ? art.Stufe : Math.Min(art.Stufe, Tempo.Bis((int)Zahl.Wurzel(1200L * radius)));
            int g = (lagen[i].Y + Flaeche.Rand) / 1000 * flaeche.GrobSpalten + (lagen[i].X + Flaeche.Rand) / 1000;
            if (flaeche.Langsam[g]) k = Math.Min(k, 9);
            if (_fein[f].Zurueck || i < schritte && zurueck[i]) k = Math.Min(k, 2);
            stufe[i] = (byte)Math.Max(1, k);
            if (i == 0 || i == schritte) stufe[i] = 0;
        }
        for (int i = 1; i < schritte; i++) if (zurueck[i] != zurueck[i - 1]) stufe[i] = 0;

        // 4. Berührte Zellen
        _nr++;
        _zellen.Clear();
        _rein.Clear();
        _raus.Clear();
        var beruehrt = new Menge();
        for (int f = 0; f <= alle; f = f == alle ? alle + 1 : Math.Min(alle, f + 5))
        {
            _raster.Clear();
            flaeche.Raster(art, _fein[f].Lage, Weg.Rand, _raster);
            int a = Math.Clamp((f - 1) / je, 0, schritte - 1), b = Math.Clamp(f / je, 0, schritte - 1);
            foreach (int c in _raster)
            {
                if (_stempel[c] != _nr)
                {
                    _stempel[c] = _nr;
                    _platz[c] = _zellen.Count;
                    _zellen.Add(c);
                    _rein.Add((ushort)a);
                    _raus.Add((ushort)b);
                    flaeche.Belege(c, ref beruehrt);
                }
                else _raus[_platz[c]] = (ushort)Math.Max(_raus[_platz[c]], b);
            }
        }
        return new Weg
        {
            Schritte = schritte, LetzterSchritt = (alle - (schritte - 1) * je) * Fein, Lagen = lagen, Zurueck = zurueck, Stufe = stufe,
            Zellen = _zellen.ToArray(), Rein = _rein.ToArray(), Raus = _raus.ToArray(), Beruehrt = beruehrt,
        };
    }
}
