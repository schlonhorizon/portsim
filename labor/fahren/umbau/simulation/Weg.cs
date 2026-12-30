using System;
using System.Collections.Generic;

namespace Portsim.Umbauversuch;

/// <summary>
/// Ein gefahrener Weg, in Schritten von einem Meter. Zu jeder Zelle steht dabei, in welchen Schritten das Fahrzeug sie berührt.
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
    public required int Freifahrt { get; init; }

    public int Laenge => (Schritte - 1) * Schritt + LetzterSchritt;
    public int SchrittLaenge(int i) => i == Schritte - 1 ? LetzterSchritt : Schritt;

    /// <summary>Millisekunden bis zum Ziel, wenn niemand im Weg ist.</summary>
    internal static int Zeit(byte[] stufe, int schritte, int letzter)
    {
        Span<int> k = schritte < 2000 ? stackalloc int[schritte + 1] : new int[schritte + 1];
        k[0] = 0;
        for (int i = 1; i <= schritte; i++) k[i] = Math.Min(stufe[i], k[i - 1] + 1);
        for (int i = schritte - 1; i >= 0; i--) k[i] = Math.Min(k[i], k[i + 1] + 2);
        int t = 0;
        for (int i = 0; i < schritte; i++) t += Tempo.Zeit(k[i], k[i + 1]) * (i == schritte - 1 ? letzter : Schritt) / Schritt;
        return t;
    }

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

/// <summary>Macht aus Strecken einen Weg. Fährt das Fahrzeug dazu in Zehntelmetern ab, der Anhänger läuft nach.</summary>
public sealed class Wegbauer(int zellen)
{
    private const int Fein = 100;
    private readonly int[] _stempel = new int[zellen], _platz = new int[zellen];
    private int _nr;
    private readonly List<int> _zellen = [], _raster = [];
    private readonly List<ushort> _rein = [], _raus = [];
    private readonly List<(Lage Lage, int Radius, bool Zurueck)> _fein = [];
    private static readonly Stueck[] Vor = [new Stueck(750, 0, false)];

    /// <summary>Von Platz zu Platz.</summary>
    public Weg Baue(Flaeche f, Fahrzeugart art, Halteplatz von, Halteplatz nach, Route r)
    {
        _fein.Clear();
        foreach (var s in r.Strecken)
        {
            // Lkw und Zugmaschine halten mit der Ladung an derselben Stelle, ihr Bezugspunkt liegt aber verschieden weit vorn
            bool platzVorn = s == r.Strecken[0], platzHinten = s == r.Strecken[^1];
            if (s.Rueckwaerts) Rueckwaerts(art, s, nach);
            else
            {
                if (platzVorn && art.Nummer == Fahrzeugart.Zug) Fahre(art, von.Lage(art), s.Von, Vor);
                if (s.Stuecke.Length > 0) Fahre(art, s.Von, s.Nach, s.Stuecke);
                if (platzHinten && art.Nummer == Fahrzeugart.Lkw) Fahre(art, s.Nach, nach.Lage(art), Vor);
            }
        }
        if (_fein.Count == 0) _fein.Add((von.Lage(art), int.MaxValue, false));
        return Fertig(f, art);
    }

    private void Rueckwaerts(Fahrzeugart art, Strecke s, Halteplatz platz)
    {
        // Hinaus abfahren und umdrehen
        int ab = _fein.Count;
        if (art.Nummer == Fahrzeugart.Zug) Fahre(art, platz.Lage(art), s.Von, Vor);
        Fahre(art, s.Von, s.Nach, s.Stuecke);
        _fein.Reverse(ab, _fein.Count - ab);
        for (int i = ab; i < _fein.Count; i++) _fein[i] = _fein[i] with { Zurueck = true };
        if (ab > 0) _fein.RemoveAt(ab);
    }

    /// <summary>Unterwegs auf eine neue Linie: bis zum Schritt „ab“ wie bisher, danach die neuen Stücke.</summary>
    public Weg Anders(Flaeche f, Fahrzeugart art, Weg alt, int ab, Lage nach, IReadOnlyList<Stueck> stuecke)
    {
        _fein.Clear();
        Fahre(art, alt.Lagen[ab], nach, stuecke);
        // Der alte Teil kommt aus seinen Meterpunkten zurück
        var neu = new List<(Lage, int, bool)>(_fein);
        _fein.Clear();
        for (int s = 0; s < ab; s++)
        {
            int l = alt.SchrittLaenge(s), dreh = Math.Abs(Zahl.Diff(alt.Lagen[s + 1].Richtung, alt.Lagen[s].Richtung)), radius = dreh < 20 ? int.MaxValue : (int)(l * Zahl.JeBogenTausend / 1000 / dreh);
            for (int i = 0; i < 10; i++) _fein.Add((alt.Bei(s, l * i / 10), radius, alt.Zurueck[s]));
        }
        _fein.AddRange(neu);
        return Fertig(f, art, alt, ab);
    }

    private void Fahre(Fahrzeugart art, in Lage von, in Lage nach, IReadOnlyList<Stueck> stuecke)
    {
        // 1. Abfahren
        int ab = Math.Max(0, _fein.Count - 1);
        if (_fein.Count == 0) _fein.Add((von, int.MaxValue, stuecke[0].Zurueck));
        else _fein[^1] = _fein[^1] with { Lage = von };
        long x = (long)von.X << 8, y = (long)von.Y << 8, w = (long)von.Richtung << 8, h = (long)von.Hinten << 8;
        for (int q = 0; q < stuecke.Count; q++)
        {
            var st = stuecke[q];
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
        int ex = nach.X - ende.X, ey = nach.Y - ende.Y, er = Zahl.Diff(nach.Richtung, ende.Richtung), eh = Zahl.Diff(nach.Hinten, ende.Hinten), aus = Math.Min(80, alle - ab);
        for (int i = alle - aus; i <= alle; i++)
        {
            int t = i - (alle - aus);
            var (l, r, z) = _fein[i];
            _fein[i] = (new Lage(l.X + ex * t / aus, l.Y + ey * t / aus, (l.Richtung + er * t / aus) & 65535, (l.Hinten + eh * t / aus) & 65535), r, z);
        }
    }

    private Weg Fertig(Flaeche flaeche, Fahrzeugart art, Weg? alt = null, int bisher = 0)
    {
        // 3. Auf Meter bringen
        const int je = Weg.Schritt / Fein;
        int alle = _fein.Count - 1, schritte = Math.Max(1, (alle + je / 2) / je);
        var lagen = new Lage[schritte + 1];
        var stufe = new byte[schritte + 1];
        var zurueck = new bool[schritte];
        for (int i = 0; i <= schritte; i++)
        {
            int p = i == schritte ? alle : i * je;
            lagen[i] = _fein[p].Lage;
            int radius = int.MaxValue;
            for (int q = Math.Max(1, p - je); q <= Math.Min(alle, p + je); q++) radius = Math.Min(radius, _fein[q].Radius);
            if (i < schritte) zurueck[i] = _fein[Math.Min(alle, p + je / 2)].Zurueck;
            int k = radius == int.MaxValue ? art.Stufe : Math.Min(art.Stufe, Tempo.Bis((int)Zahl.Wurzel(1200L * radius)));
            int g = (lagen[i].Y + Flaeche.Rand) / 1000 * flaeche.GrobSpalten + (lagen[i].X + Flaeche.Rand) / 1000;
            if (flaeche.Langsam[g]) k = Math.Min(k, 9);
            if (_fein[p].Zurueck || i < schritte && zurueck[i]) k = Math.Min(k, 2);
            stufe[i] = (byte)Math.Max(1, k);
            if (i == 0 || i == schritte) stufe[i] = 0;
            // Was schon verabredet ist, bleibt erlaubt, auch wenn daneben inzwischen etwas Neues steht
            if (alt != null && i < bisher) stufe[i] = alt.Stufe[i];
        }
        for (int i = 1; i < schritte; i++) if (zurueck[i] != zurueck[i - 1]) stufe[i] = 0;

        // 4. Berührte Zellen
        _nr++;
        _zellen.Clear();
        _rein.Clear();
        _raus.Clear();
        for (int p = 0; p <= alle; p = p == alle ? alle + 1 : Math.Min(alle, p + 5))
        {
            _raster.Clear();
            flaeche.Raster(art, _fein[p].Lage, Weg.Rand, _raster);
            int a = Math.Clamp((p - 1) / je, 0, schritte - 1), b = Math.Clamp(p / je, 0, schritte - 1);
            foreach (int c in _raster)
            {
                if (_stempel[c] != _nr)
                {
                    _stempel[c] = _nr;
                    _platz[c] = _zellen.Count;
                    _zellen.Add(c);
                    _rein.Add((ushort)a);
                    _raus.Add((ushort)b);
                }
                else if (_raus[_platz[c]] < b) _raus[_platz[c]] = (ushort)b;
            }
        }
        int letzter = (alle - (schritte - 1) * je) * Fein;
        return new Weg
        {
            Schritte = schritte, LetzterSchritt = letzter, Lagen = lagen, Zurueck = zurueck, Stufe = stufe,
            Zellen = _zellen.ToArray(), Rein = _rein.ToArray(), Raus = _raus.ToArray(), Freifahrt = Weg.Zeit(stufe, schritte, letzter),
        };
    }
}
