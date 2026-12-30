using System;
using System.Collections.Generic;

namespace Portsim.Fahrversuch;

/// <summary>
/// Sucht einen Weg über die freie Fläche, den das Fahrzeug mit seinem Wendekreis und seinem Anhänger auch fahren kann.
/// Es gibt kein Netz: Aus jeder Stellung wird geradeaus, etwas oder voll eingelenkt weitergesucht, bis eine Kurve genau ins Ziel führt.
/// </summary>
public sealed class Wegsuche
{
    private const int Laenge = 1600, Richtungen = 32, GrenzeKnoten = 60_000;
    /// <summary>So schief darf der Anhänger am Ende höchstens stehen (3 Grad), so weit darf er einknicken (65 Grad).</summary>
    private const int Schief = 546, Knick = 11_833;

    private readonly Flaeche _f;
    private readonly int _gs, _gz;
    private readonly int[] _zu;
    private readonly int[] _frei2;
    private readonly short[] _platz2;
    private int _nr;

    // Knoten der laufenden Suche
    private readonly int[] _x = new int[GrenzeKnoten], _y = new int[GrenzeKnoten], _r = new int[GrenzeKnoten], _h = new int[GrenzeKnoten], _g = new int[GrenzeKnoten], _vor = new int[GrenzeKnoten];
    private readonly sbyte[] _art = new sbyte[GrenzeKnoten];
    private readonly long[] _haufen = new long[GrenzeKnoten + 1];
    private int _anzahl, _hoch;

    private readonly Dictionary<int, ushort[]> _felder = [];
    private readonly Queue<int> _reihenfolge = new();

    /// <summary>Zusätzliche Hindernisse nur für diese Suche: stehende Fahrzeuge.</summary>
    public List<Rechteck> Stehende { get; } = [];

    // Gilt für die laufende Suche: um alle Halteplätze herum, außer um diese
    private bool _umPlaetze;
    private Menge _ohne;
    private bool _durchGassen;
    private int _dicht1, _dicht2;

    private Menge Ohne(Halteplatz p)
    {
        var m = p.Konflikt;
        // In der eigenen Gasse darf man an Arbeitsplätzen vorbei, durch fremde fährt niemand hindurch
        if (p.Art is Platzart.Lager or Platzart.Stapler) m.Vereinige(_f.Gassen[p.Gehoert]);
        if (_durchGassen) m.Vereinige(_f.AlleGassen);
        if (p.Art != Platzart.Ausfahrt) m.Setze(p.Nummer);
        return m;
    }

    /// <summary>Zähler fürs Messen.</summary>
    public long Suchen { get; private set; }
    public long Knoten { get; private set; }
    public int LetzterRest { get; private set; }
    public long Felder { get; private set; }
    public long Vergeblich { get; private set; }

    public Wegsuche(Flaeche f)
    {
        _f = f;
        (_gs, _gz) = (f.GrobSpalten, f.GrobZeilen);
        _zu = new int[_gs * _gz * Richtungen * 2];
        // Je Feld von 2 m zählt die freieste Stelle. Die Schätzung darf zu gut sein, aber keinen möglichen Weg ausschließen.
        _frei2 = new int[Spalten2 * Zeilen2];
        _platz2 = new short[Spalten2 * Zeilen2];
        for (int z = 0; z < Zeilen2; z++)
            for (int k = 0; k < Spalten2; k++) _platz2[z * Spalten2 + k] = (short)f.PlatzBei((4 * z + 2) * f.Spalten + 4 * k + 2, 1600);
        for (int z = 0; z < Zeilen2 * 4; z++)
            for (int k = 0; k < Spalten2 * 4; k++)
            {
                int q = z / 4 * Spalten2 + k / 4;
                _frei2[q] = Math.Max(_frei2[q], f.Frei[z * f.Spalten + k]);
            }
    }

    private int Grob(int x, int y) => (y + Flaeche.Rand) / 1000 * _gs + (x + Flaeche.Rand) / 1000;

    /// <summary>Passt das Fahrzeug hierhin, ohne ein festes Hindernis zu berühren?</summary>
    public bool Passt(Fahrzeugart a, int x, int y, int richtung, int hinten)
    {
        int c = Zahl.Cos(richtung), s = Zahl.Sin(richtung), ch = Zahl.Cos(hinten), sh = Zahl.Sin(hinten);
        foreach (var k in a.Kreise)
        {
            var (cc, ss) = k.Anhaenger ? (ch, sh) : (c, s);
            int px = x + (int)(((long)k.Laengs * cc - (long)k.Quer * ss) >> Zahl.Bits), py = y + (int)(((long)k.Laengs * ss + (long)k.Quer * cc) >> Zahl.Bits);
            if (!_f.Drin(px, py)) return false;
            // 360 mm: Der Punkt liegt irgendwo in der Zelle, gemessen wurde aus der Mitte
            if (_f.Frei[_f.ZelleBei(px, py)] < k.Radius + 200 + 360) return false;
            if (_umPlaetze && _f.PlatzNah(px, py, k.Radius + 800, _ohne, _dicht1, _dicht2)) return false;
            foreach (var h in Stehende) if (Math.Abs(h.X - px) < 14_000 && Math.Abs(h.Y - py) < 14_000 && h.Abstand(px, py) < k.Radius + 700) return false;
        }
        return true;
    }

    // Die Schätzung rechnet auf Feldern von 2 m mit 16 Richtungen. Nach jedem Schritt von 4 bis 6 m darf es eine Richtung weiter gehen.
    // Das sind bei Zügen knapp 12 m Radius. Wer dabei einen Anhänger zieht, braucht innen mehr Luft als beim Geradeausfahren.
    private static readonly (int X, int Y)[] Sechzehntel = [(2, 0), (2, 1), (1, 1), (1, 2), (0, 2), (-1, 2), (-1, 1), (-2, 1), (-2, 0), (-2, -1), (-1, -1), (-1, -2), (0, -2), (1, -2), (1, -1), (2, -1)];
    private static readonly int[] Schrittweite = [4000, 4472, 2828, 4472];
    private const ushort Nie = ushort.MaxValue;
    private int Spalten2 => _gs / 2;
    private int Zeilen2 => _gz / 2;
    private readonly List<int>[] _eimer = NeueEimer();

    private static List<int>[] NeueEimer()
    {
        var e = new List<int>[256];
        for (int i = 0; i < e.Length; i++) e[i] = [];
        return e;
    }

    private int Stellung(int x, int y, int r) => ((y + Flaeche.Rand) / 2000 * Spalten2 + (x + Flaeche.Rand) / 2000) * 16 + ((r + 2048 & 65535) >> 12);

    /// <summary>Wie weit ist es von jeder Stellung bis zum Ziel, in Dezimetern samt Aufschlägen? Rückwärts vom Ziel aus gerechnet.</summary>
    private ushort[] Feld(Fahrzeugart a, Halteplatz ziel, bool umPlaetze)
    {
        int schluessel = (ziel.Nummer * Fahrzeugart.Anzahl + a.Nummer) * 3 + (umPlaetze ? _durchGassen ? 2 : 1 : 0);
        if (_felder.TryGetValue(schluessel, out var fertig)) return fertig;
        Felder++;
        int mindestens = a.Nummer == Fahrzeugart.Stapler ? 2700 : 2000, s2 = Spalten2, z2 = Zeilen2;
        var d = new ushort[s2 * z2 * 16];
        Array.Fill(d, Nie);
        var l = ziel.Lage(a);
        var ohne = Ohne(ziel);
        if (a.Rueckwaerts && ziel.Partner >= 0) ohne.Setze(ziel.Partner);
        int offen = 0;
        // Schräg auf den Parkplatz braucht ein Zug länger, bis der Anhänger gerade steht
        int anlauf = ziel.Art == Platzart.Stellplatz ? a.Anlauf + 6000 : a.Anlauf, ab = ziel.Art == Platzart.Stellplatz ? 14_000 : a.Anlauf / 2;
        for (int s = 0; s <= anlauf; s += 2000)
        {
            int q = Stellung(l.X - Zahl.Mal(s, Zahl.Cos(l.Richtung)), l.Y - Zahl.Mal(s, Zahl.Sin(l.Richtung)), l.Richtung);
            if (d[q] == Nie) d[q] = (ushort)(s / 100);
            if (s >= ab || s + 2000 > anlauf) { _eimer[d[q] & 255].Add(q); offen++; }
        }
        for (int stand = 0; offen > 0; stand++)
        {
            var e = _eimer[stand & 255];
            for (int i = 0; i < e.Count; i++)
            {
                int q = e[i];
                offen--;
                if (d[q] != stand) continue;
                int feld = q >> 4, nachher = q & 15, z = feld / s2, s = feld % s2;
                int platz = umPlaetze ? _platz2[feld] : -1;
                if (platz >= 0 && ohne.Hat(platz)) platz = -1;
                // Wer mit Richtung „nachher“ hier ankommt, fuhr den letzten Schritt mit einer der drei Nachbarrichtungen
                for (int m = 0; m < (a.Rueckwaerts ? 6 : 3); m++)
                {
                    int r = (nachher + m % 3 + 15) & 15;
                    bool zurueck = m >= 3;
                    var (dx, dy) = Sechzehntel[zurueck ? r + 8 & 15 : r];
                    int lang = Schrittweite[r & 3], luft = mindestens;
                    if (a.Zuglaenge > 0)
                    {
                        if ((r & 3) == 2) (dx, dy, lang) = (2 * dx, 2 * dy, 2 * lang);
                        if (m % 3 != 1 && stand > 300) luft = 3000;
                    }
                    int zz = z - dy, ss = s - dx;
                    if (zz < 0 || ss < 0 || zz >= z2 || ss >= s2) continue;
                    // Von einem Platz herunter geht es immer, über ihn hinweg nicht
                    if (platz >= 0 && _platz2[zz * s2 + ss] != platz) continue;
                    if (_frei2[zz * s2 + ss] < luft || _frei2[(zz + z) / 2 * s2 + (ss + s) / 2] < luft) continue;
                    int grob = (2 * zz * _gs + 2 * ss) * 8, fahrt = zurueck ? r + 8 & 15 : r;
                    int prozent = 100 + (_f.Aufschlag[grob + (fahrt >> 1)] + _f.Aufschlag[grob + (fahrt + 1 >> 1 & 7)]) / 2 + (m % 3 == 1 ? 0 : 12) + (zurueck ? 180 : 0);
                    int neu = stand + lang * prozent / 10_000, v = (zz * s2 + ss) * 16 + r;
                    if (neu >= d[v] || neu >= Nie) continue;
                    d[v] = (ushort)neu;
                    _eimer[neu & 255].Add(v);
                    offen++;
                }
            }
            e.Clear();
        }
        if (_reihenfolge.Count >= 320) _felder.Remove(_reihenfolge.Dequeue());
        _felder[schluessel] = d;
        _reihenfolge.Enqueue(schluessel);
        return d;
    }

    /// <summary>Rest bis zum Ziel in Millimetern. Kennt die Schätzung die Stellung nicht, zählen Nachbarrichtungen und Nachbarfelder.</summary>
    private int Rest(ushort[] feld, int x, int y, int r)
    {
        int q = Stellung(x, y, r);
        if (feld[q] != Nie) return feld[q] * 100;
        int beste = Math.Min(feld[q & ~15 | (q + 1 & 15)], feld[q & ~15 | (q + 15 & 15)]);
        if (beste != Nie) return beste * 100 + 2000;
        int s2 = Spalten2;
        for (int dz = -1; dz <= 1; dz++)
            for (int ds = -1; ds <= 1; ds++)
                for (int dr = 15; dr <= 17; dr++)
                {
                    int v = (q & ~15) + (dz * s2 + ds) * 16 + ((q & 15) + dr & 15);
                    if (v >= 0 && v < feld.Length) beste = Math.Min(beste, feld[v]);
                }
        return beste == Nie ? int.MaxValue : beste * 100 + 4000;
    }

    private void Hinein(int knoten, int f)
    {
        long e = (long)f << 20 | (uint)knoten;
        int i = ++_hoch;
        while (i > 1 && _haufen[i >> 1] > e) { _haufen[i] = _haufen[i >> 1]; i >>= 1; }
        _haufen[i] = e;
    }

    private int Heraus()
    {
        long oben = _haufen[1], e = _haufen[_hoch--];
        int i = 1;
        while (2 * i <= _hoch)
        {
            int k = 2 * i;
            if (k < _hoch && _haufen[k + 1] < _haufen[k]) k++;
            if (_haufen[k] >= e) break;
            _haufen[i] = _haufen[k];
            i = k;
        }
        _haufen[i] = e;
        return (int)(oben & 0xFFFFF);
    }

    private int Streuung(int g, int variante)
    {
        if (variante == 0) return 0;
        // Je Feld von 12 m ein anderer Aufschlag, damit die zweite Möglichkeit wirklich anders verläuft
        long f = (g / _gs / 12 * 1000 + g % _gs / 12) * 7919L + variante * 104_729L;
        ulong z = unchecked((ulong)f * 0x9E3779B97F4A7C15UL);
        return (int)((z ^ (z >> 29)) % 45);
    }

    /// <summary>
    /// Von einer beliebigen Lage bis zu einem Halteplatz. Null, wenn es nicht geht.
    /// </summary>
    /// <param name="start">Platz, von dem es losgeht, oder -1.</param>
    /// <param name="besetzt">Statt um alle nur um diese Plätze herum.</param>
    /// <param name="umPlaetze">Um alle Halteplätze herum, auch um leere?</param>
    public List<Stueck>? Suche(Fahrzeugart a, in Lage von, int start, Halteplatz nach, int variante, bool umPlaetze, int grenze = GrenzeKnoten, Menge? besetzt = null, bool durchGassen = false)
    {
        Suchen++;
        (_umPlaetze, _durchGassen) = (umPlaetze, durchGassen);
        // Plätze, die mit Anfang oder Ziel nie zugleich besetzt sind, stören nicht. 
        // Dicht vor dem Lkw, den er bedient, darf der Reach Stacker stehen, aber ihn nicht streifen.
        _ohne = Ohne(nach);
        if (start >= 0) _ohne.Vereinige(Ohne(_f.Plaetze[start]));
        if (besetzt is Menge b)
        {
            // Nur um die herum, die wirklich besetzt sind
            _umPlaetze = true;
            _ohne.Vereinige(b.Gegenteil());
        }
        (_dicht1, _dicht2) = a.Rueckwaerts ? (start >= 0 ? _f.Plaetze[start].Partner : -1, nach.Partner) : (-1, -1);
        var ziel = nach.Lage(a);
        var feld = Feld(a, nach, umPlaetze);
        _nr++;
        _anzahl = 0;
        _hoch = 0;
        int h0 = Rest(feld, von.X, von.Y, von.Richtung);
        LetzterRest = h0;
        if (h0 == int.MaxValue) h0 = 100_000;
        Neu(von.X, von.Y, von.Richtung, von.Hinten, 0, -1, 0, h0);
        int beste = int.MaxValue, besterKnoten = -1, seit = 0, zaehler = 0;
        List<Stueck>? besterSchluss = null;
        var schluss = new List<Stueck>();
        int arten = a.Rueckwaerts ? 10 : 5;
        while (_hoch > 0)
        {
            int f = (int)(_haufen[1] >> 20), k = Heraus();
            if (besterSchluss != null && ++seit > 300) break;
            bool rueck = _art[k] >= 5;
            int s = (Grob(_x[k], _y[k]) * Richtungen + ((_r[k] + 1024 & 65535) >> 11)) * 2 + (rueck ? 1 : 0);
            if (_zu[s] == _nr) continue;
            _zu[s] = _nr;
            Knoten++;
            zaehler++;
            int bis = (f - _g[k]) * 2 / 3;
            if (zaehler % (bis < 40_000 ? 8 : 40) == 1)
            {
                int kosten = Schluss(a, k, ziel, schluss, besterSchluss == null ? int.MaxValue : beste - _g[k], bis * 2 + 15_000);
                if (kosten < int.MaxValue && _g[k] + kosten < beste)
                {
                    beste = _g[k] + kosten;
                    besterKnoten = k;
                    besterSchluss = [.. schluss];
                    if (kosten <= bis + bis / 8 + 4000) break;
                }
            }
            if (_anzahl + arten >= Math.Min(grenze, GrenzeKnoten)) break;
            for (int m = 0; m < arten; m++)
            {
                var st = Bewegung(a, m);
                var (x, y, r, h) = Weiter(a, _x[k], _y[k], _r[k], _h[k], st);
                if (a.Zuglaenge > 0 && Math.Abs(Zahl.Diff(r, h)) > Knick) continue;
                if (!_f.Drin(x, y)) continue;
                int g = Grob(x, y), rr = (r + 1024 & 65535) >> 11;
                bool zurueck = m >= 5;
                if (_zu[(g * Richtungen + rr) * 2 + (zurueck ? 1 : 0)] == _nr) continue;
                if (!Passt(a, x, y, r, h)) continue;
                if (a.Rueckwaerts && st.Drehung != 0)
                {
                    // Beim engen Drehen schwenkt der Greifrahmen weit aus, deshalb auch unterwegs nachsehen
                    bool frei = true;
                    for (int i = 1; i < 4 && frei; i++)
                    {
                        var (zx, zy, zr, _) = Weiter(a, _x[k], _y[k], _r[k], _h[k], new Stueck(st.Laenge * i / 4, st.Drehung * i / 4, st.Zurueck));
                        frei = Passt(a, zx, zy, zr, zr);
                    }
                    if (!frei) continue;
                }
                int kosten = Kosten(g, r, st, variante);
                if (_vor[k] >= 0 || k != 0)
                {
                    if (zurueck != rueck) kosten += 5000;
                    else if (_art[k] % 5 != m % 5) kosten += 350;
                }
                int rest = Rest(feld, x, y, r);
                if (rest == int.MaxValue) { if (zaehler > 1500) continue; rest = h0; }
                Neu(x, y, r, h, _g[k] + kosten, k, m, rest);
            }
        }
        if (besterSchluss == null) { Vergeblich++; return null; }
        var stuecke = new List<Stueck>();
        for (int k = besterKnoten; _vor[k] >= 0; k = _vor[k]) stuecke.Add(Bewegung(a, _art[k]));
        stuecke.Reverse();
        return Glaette(a, von, stuecke, besterSchluss, variante);
    }

    private void Neu(int x, int y, int r, int h, int g, int vor, int art, int rest)
    {
        int k = _anzahl++;
        (_x[k], _y[k], _r[k], _h[k], _g[k], _vor[k], _art[k]) = (x, y, r, h, g, vor, (sbyte)art);
        // Der Rest zählt anderthalbfach: Das macht die Suche zielstrebig, der Weg wird dabei kaum länger
        Hinein(k, g + rest + rest / 2);
    }

    private static Stueck Bewegung(Fahrzeugart a, int m)
    {
        int dreh = (m % 5) switch { 0 => 0, 1 => a.Weit, 2 => -a.Weit, 3 => a.Eng, _ => -a.Eng };
        return new Stueck(Laenge, dreh == 0 ? 0 : (int)(Laenge * Zahl.JeBogenTausend / 1000 / dreh), m >= 5);
    }

    private static (int X, int Y, int R, int H) Weiter(Fahrzeugart a, int x, int y, int r, int h, in Stueck st)
    {
        int m = r + st.Drehung / 2, d = st.Zurueck ? -st.Laenge : st.Laenge;
        // Sehne statt Bogen
        long sehne = st.Drehung == 0 ? d : d - (long)d * st.Drehung / 10430 * st.Drehung / 10430 / 24;
        x += Zahl.Mal(sehne, Zahl.Cos(m));
        y += Zahl.Mal(sehne, Zahl.Sin(m));
        if (a.Zuglaenge > 0)
        {
            const int teile = 4;
            long hh = (long)h << 8;
            for (int i = 0; i < teile; i++)
            {
                long mitte = ((long)r << 8) + ((long)st.Drehung << 8) * (2 * i + 1) / (2 * teile);
                hh += (((long)d << 8) / teile * Zahl.Sin((int)((mitte - hh) >> 8)) >> Zahl.Bits) * a.Nachlauf >> 12;
            }
            h = (int)(hh >> 8) & 65535;
        }
        r = (r + st.Drehung) & 65535;
        return (x, y, r, a.Zuglaenge > 0 ? h : r);
    }

    /// <summary>Nur der Bezugspunkt, ohne Anhänger: Ende eines ganzen Bogens.</summary>
    private static (int X, int Y, int R) Vorn(int x, int y, int r, in Stueck st)
    {
        int nach = r + st.Drehung;
        if (st.Drehung == 0) return (x + Zahl.Mal(st.Laenge, Zahl.Cos(r)), y + Zahl.Mal(st.Laenge, Zahl.Sin(r)), r);
        long radius = st.Laenge * Zahl.JeBogenTausend / 1000 / st.Drehung;
        return (x + Zahl.Mal(radius, Zahl.Sin(nach) - Zahl.Sin(r)), y - Zahl.Mal(radius, Zahl.Cos(nach) - Zahl.Cos(r)), nach);
    }

    private int Kosten(int g, int r, in Stueck st, int variante)
    {
        int achtel = ((st.Zurueck ? r + Zahl.Halb : r) + 4096 & 65535) >> 13;
        int prozent = 100 + _f.Aufschlag[g * 8 + achtel] + Streuung(g, variante);
        int dreh = Math.Abs(st.Drehung);
        if (dreh != 0) prozent += (long)dreh * 12_000 > (long)st.Laenge * 10430 ? 25 : 8;
        if (st.Zurueck) prozent += 150;
        return st.Laenge * prozent / 100;
    }

    // ---------------------------------------------------------------- Die letzte Kurve genau ins Ziel

    private readonly List<Stueck> _probe = [];

    private int Schluss(Fahrzeugart a, int k, in Lage ziel, List<Stueck> ergebnis, int hoechstens, int laengstens)
    {
        int beste = hoechstens;
        ergebnis.Clear();
        bool gefunden = false;
        for (int lauf = 0; lauf < 3; lauf++)
        {
            int anlauf = a.Zuglaenge == 0 ? a.Anlauf : a.Anlauf - lauf * 4000;
            if (a.Zuglaenge == 0 && lauf > 0) break;
            int zx = ziel.X - Zahl.Mal(anlauf, Zahl.Cos(ziel.Richtung)), zy = ziel.Y - Zahl.Mal(anlauf, Zahl.Sin(ziel.Richtung));
            for (int rad = 0; rad < 2 && !gefunden; rad++)
            {
                int radius = rad == 0 ? a.Weit : a.Eng;
                for (int aus = 0; aus < (a.Zuglaenge == 0 ? 1 : 3) && !gefunden; aus++)
                    for (int wort = 0; wort < 4; wort++)
                    {
                        // Ausholen: weiter einschlagen als nötig, dann gegenlenken. So steht der Anhänger am Ende gerade.
                        int b = wort is 0 or 3 ? 1 : -1, zuviel = aus * 2731 * b;
                        int vx = zx, vy = zy, vr = ziel.Richtung + zuviel;
                        if (aus > 0)
                        {
                            vx += b * Zahl.Mal(a.Eng, Zahl.Sin(ziel.Richtung) - Zahl.Sin(vr));
                            vy -= b * Zahl.Mal(a.Eng, Zahl.Cos(ziel.Richtung) - Zahl.Cos(vr));
                        }
                        if (!Kurve(_x[k], _y[k], _r[k], vx, vy, vr, radius, wort, _probe)) continue;
                        if (aus > 0) _probe.Add(new Stueck((int)(Math.Abs(zuviel) * (long)a.Eng * 1000 / Zahl.JeBogenTausend), -zuviel, false));
                        _probe.Add(new Stueck(anlauf, 0, false));
                        int lang = 0;
                        foreach (var st in _probe) lang += st.Laenge;
                        if (lang > laengstens) continue;
                        int kosten = Pruefe(a, k, _probe, beste);
                        if (kosten >= beste) continue;
                        beste = kosten;
                        gefunden = true;
                        ergebnis.Clear();
                        ergebnis.AddRange(_probe);
                    }
            }
            if (gefunden) break;
        }
        return gefunden ? beste : int.MaxValue;
    }

    /// <summary>Bogen, Gerade, Bogen. Wort 0 bis 3: links-links, rechts-rechts, links-rechts, rechts-links.</summary>
    private static bool Kurve(int x0, int y0, int r0, int x1, int y1, int r1, int radius, int wort, List<Stueck> aus)
    {
        aus.Clear();
        int a = wort is 0 or 2 ? 1 : -1, b = wort is 0 or 3 ? 1 : -1;
        long ax = x0 - a * Zahl.Mal(radius, Zahl.Sin(r0)), ay = y0 + a * Zahl.Mal(radius, Zahl.Cos(r0));
        long bx = x1 - b * Zahl.Mal(radius, Zahl.Sin(r1)), by = y1 + b * Zahl.Mal(radius, Zahl.Cos(r1));
        long vx = bx - ax, vy = by - ay, d2 = vx * vx + vy * vy, gerade;
        int richtung = Zahl.Winkel(vx, vy);
        if (a == b) gerade = Zahl.Wurzel(d2);
        else
        {
            long rest = d2 - 4L * radius * radius;
            if (rest < 0) return false;
            gerade = Zahl.Wurzel(rest);
            richtung += a * Zahl.Winkel(gerade, 2L * radius);
        }
        int d0 = (a * (richtung - r0)) & 65535, d1 = (b * (r1 - richtung)) & 65535;
        if (d0 > 65500) d0 = 0;
        if (d1 > 65500) d1 = 0;
        // Mehr als eine Dreivierteldrehung fährt niemand
        if (d0 > 50_000 || d1 > 50_000) return false;
        if (d0 > 20) aus.Add(new Stueck((int)(d0 * (long)radius * 1000 / Zahl.JeBogenTausend), a * d0, false));
        if (gerade > 20) aus.Add(new Stueck((int)gerade, 0, false));
        if (d1 > 20) aus.Add(new Stueck((int)(d1 * (long)radius * 1000 / Zahl.JeBogenTausend), b * d1, false));
        return true;
    }

    private int Pruefe(Fahrzeugart a, int k, List<Stueck> stuecke, int hoechstens)
    {
        int x = _x[k], y = _y[k], r = _r[k], h = _h[k];
        int kosten = Pruefe(a, ref x, ref y, ref r, ref h, stuecke, hoechstens);
        if (kosten == int.MaxValue) return kosten;
        if (_art[k] >= 5) kosten += 5000;
        return a.Zuglaenge == 0 || Math.Abs(Zahl.Diff(r, h)) <= Schief ? kosten : int.MaxValue;
    }

    /// <summary>Fährt die Stücke ab und zählt die Kosten zusammen. Unendlich, wenn etwas im Weg ist.</summary>
    private int Pruefe(Fahrzeugart a, ref int x, ref int y, ref int r, ref int h, List<Stueck> stuecke, int hoechstens)
    {
        int kosten = 0;
        // Zuerst grob: Steht der Zug an den Enden der Stücke in einem Hindernis, ist die Kurve gleich erledigt
        int vx = x, vy = y, vr = r;
        foreach (var st in stuecke)
        {
            int n = Math.Max(1, st.Laenge / 2500);
            for (int i = 1; i <= n; i++)
            {
                var (px, py, _) = Vorn(vx, vy, vr, new Stueck((int)((long)st.Laenge * i / n), (int)((long)st.Drehung * i / n), false));
                if (!_f.Drin(px, py) || _f.Frei[_f.ZelleBei(px, py)] < a.Mindestfrei) return int.MaxValue;
                if (_umPlaetze && _f.PlatzNah(px, py, a.Mindestfrei, _ohne, _dicht1, _dicht2)) return int.MaxValue;
            }
            (vx, vy, vr) = Vorn(vx, vy, vr, st);
        }
        foreach (var st in stuecke)
        {
            int teil0 = a.Rueckwaerts ? 400 : 1000, n = Math.Max(1, (st.Laenge + teil0 / 2) / teil0), gewesen = 0, gedreht = 0;
            for (int i = 1; i <= n; i++)
            {
                int l = (int)((long)st.Laenge * i / n), d = (int)((long)st.Drehung * i / n);
                var teil = new Stueck(l - gewesen, d - gedreht, false);
                (gewesen, gedreht) = (l, d);
                (x, y, r, h) = Weiter(a, x, y, r, h, teil);
                if (a.Zuglaenge > 0 && Math.Abs(Zahl.Diff(r, h)) > Knick || !_f.Drin(x, y) || !Passt(a, x, y, r, h)) return int.MaxValue;
                kosten += Kosten(Grob(x, y), r, teil, 0);
                if (kosten >= hoechstens) return int.MaxValue;
            }
        }
        return kosten;
    }

    // ---------------------------------------------------------------- Ruhig fahren statt schlängeln

    private readonly List<Stueck> _versuch = [], _beste = [];

    /// <summary>
    /// Die Suche lenkt in kleinen Schritten und schlängelt dabei. Wo eine einfache Kurve dieselbe Strecke genauso gut schafft, ersetzt sie die vielen Stücke.
    /// Die Zwischenpunkte bleiben, nur der Anhänger läuft etwas anders nach. Passt es damit irgendwo nicht mehr, bleibt der alte Weg.
    /// </summary>
    private List<Stueck> Glaette(Fahrzeugart a, in Lage von, List<Stueck> vorn, List<Stueck> schluss, int variante)
    {
        var alt = new List<Stueck>(vorn);
        alt.AddRange(schluss);
        int n = vorn.Count;
        var punkte = new (int X, int Y, int R)[n + 1];
        var bisher = new int[n + 1];
        int x = von.X, y = von.Y, r = von.Richtung, h = von.Hinten;
        punkte[0] = (x, y, r);
        for (int i = 0; i < n; i++)
        {
            (x, y, r, h) = Weiter(a, x, y, r, h, vorn[i]);
            punkte[i + 1] = (x, y, r);
            // Jeder Wechsel des Einschlags zählt etwas, sonst lohnt sich das Glätten nie
            bisher[i + 1] = bisher[i] + Kosten(Grob(x, y), r, vorn[i], variante) + (i > 0 && vorn[i].Drehung != vorn[i - 1].Drehung ? 400 : 0);
        }
        var neu = new List<Stueck>();
        h = von.Hinten;
        for (int i = 0; i < n;)
        {
            (x, y, r) = punkte[i];
            int weiter = -1, nachH = h;
            for (int j = Math.Min(n, i + 44); j >= i + 3 && weiter < 0; j -= j - i > 16 ? 4 : 2)
            {
                bool rueckwaerts = false;
                for (int q = i; q < j; q++) rueckwaerts |= vorn[q].Zurueck;
                if (rueckwaerts) continue;
                int beste = bisher[j] - bisher[i];
                for (int radius = a.Weit * 2; radius >= a.Weit; radius -= a.Weit)
                    for (int wort = 0; wort < 4; wort++)
                    {
                        if (!Kurve(x, y, r, punkte[j].X, punkte[j].Y, punkte[j].R, radius, wort, _versuch)) continue;
                        int lang = 0;
                        foreach (var st in _versuch) lang += st.Laenge;
                        if (lang > (j - i) * Laenge * 11 / 10) continue;
                        int xx = x, yy = y, rr = r, hh = h, kosten = Pruefe(a, ref xx, ref yy, ref rr, ref hh, _versuch, beste);
                        if (kosten >= beste) continue;
                        (beste, weiter, nachH) = (kosten, j, hh);
                        _beste.Clear();
                        _beste.AddRange(_versuch);
                    }
            }
            if (weiter > 0)
            {
                neu.AddRange(_beste);
                h = nachH;
                i = weiter;
                continue;
            }
            var (nx, ny, nr, nh) = Weiter(a, x, y, r, h, vorn[i]);
            if (!Passt(a, nx, ny, nr, nh)) return alt;
            neu.Add(vorn[i]);
            h = nh;
            i++;
        }
        (x, y, r) = punkte[n];
        if (Pruefe(a, ref x, ref y, ref r, ref h, schluss, int.MaxValue) == int.MaxValue || a.Zuglaenge > 0 && Math.Abs(Zahl.Diff(r, h)) > Schief) return alt;
        neu.AddRange(schluss);
        return neu.Count == 0 ? alt : neu;
    }
}
