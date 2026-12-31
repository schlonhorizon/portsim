using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

/// <summary>Ein Stück mit gleichem Lenkeinschlag: Länge in mm, Drehung in Winkelteilen, links über 0.</summary>
public readonly record struct Stueck(int Laenge, int Drehung, bool Zurueck);

/// <summary>Arbeitsspeicher einer Suche. Je Kern einer, für alle Flächen derselbe.</summary>
public sealed class Werkbank
{
    public const int GrenzeKnoten = 40_000, Tafel = 1 << 17;
    internal readonly int[] X = new int[GrenzeKnoten], Y = new int[GrenzeKnoten], R = new int[GrenzeKnoten], H = new int[GrenzeKnoten], G = new int[GrenzeKnoten], Vor = new int[GrenzeKnoten];
    internal readonly sbyte[] Art = new sbyte[GrenzeKnoten];
    internal readonly long[] Haufen = new long[GrenzeKnoten + 1];
    internal readonly long[] Zu = new long[Tafel];
    internal long Nr;
    internal ushort[] Feld = [];
    internal int[] Sperre2 = [];
    internal int SperreNr;
    internal readonly List<int>[] Eimer = new List<int>[256];
    internal readonly List<Stueck> Probe = [], Schluss = [], Versuch = [], Beste = [];
    internal readonly List<int> Raster = [];
    internal readonly Wegbauer Abfahrt = new(0);
    /// <summary>Zähler fürs Messen.</summary>
    public long Suchen, Knoten, Felder, Stellungen, Vergeblich;
    public Werkbank() { for (int i = 0; i < Eimer.Length; i++) Eimer[i] = []; }
}

/// <summary>Was bei einer Suche im Weg ist.</summary>
/// <param name="Ohne">Plätze, die nicht zählen, etwa Start und Ziel.</param>
/// <param name="Dicht">Plätze, an die man dicht heran darf: Der Reach Stacker steht vor dem Lkw, den er bedient.</param>
/// <param name="Stufe">0 um alle Plätze herum, 1 nur um Stammplätze herum, 2 über alles hinweg.</param>
/// <param name="ImFeld">Portalhubwagen im eigenen Lager: Die Reihen sind dort kein Hindernis.</param>
public readonly record struct Regel(int Stufe, Menge Ohne = default, Menge Dicht = default, int Streuung = 0, bool ImFeld = false)
{
    /// <summary>Um Halteplätze herum? Sonst nur um feste Hindernisse.</summary>
    public bool UmPlaetze => Stufe < 2;
}

/// <summary>Wie das Ziel angefahren wird: gewöhnlich, schräg in eine Parklücke, tief in eine enge Spur hinein.</summary>
public enum Anfahrt { Frei, Schraeg, Spur }

/// <summary>
/// Sucht einen Weg über die freie Fläche, den das Fahrzeug mit seinem Wendekreis und seinem Anhänger auch fahren kann.
/// Verfahren aus Auftrag B: Vom Ziel aus wird einmal grob geschätzt, wie weit es von überall ist. Danach wird von jedem Start aus nur noch der Schätzung nachgefahren.
/// Neu ist, dass eine Schätzung für alle Starts reicht und die Prüfung gegen Hindernisse meist mit einem Blick auskommt.
/// </summary>
public sealed class Suche(Flaeche f, Werkbank b)
{
    private const int Laenge = 1600, Richtungen = 32;
    /// <summary>So schief darf der Anhänger am Ende höchstens stehen (3 Grad), so weit darf er einknicken (65 Grad).</summary>
    public const int Schief = 546, Knick = 11_833;
    public const int Luft = 200;

    private Fahrzeugart _a = Fahrzeugart.Sucht;
    private Regel _r;
    private bool _ausnahmen;
    private ushort[] _frei = [], _frei2 = [], _fest = [], _fest2 = [];
    private int _karte;
    private Lage _ziel;
    private Anfahrt _anfahrt;
    private int _anzahl, _hoch;

    private int Grob(int x, int y) => (y + Flaeche.Rand) / 1000 * f.GrobSpalten + (x + Flaeche.Rand) / 1000;

    /// <summary>Passt das Fahrzeug hierhin, ohne etwas zu berühren?</summary>
    public bool Passt(int x, int y, int richtung, int hinten)
    {
        var frei = _frei;
        foreach (var (anh, laengs, radius, ab, bis) in _a.Gruppen)
        {
            int w = anh ? hinten : richtung;
            long c = Zahl.Cos(w), s = Zahl.Sin(w);
            int mx = x + (int)(laengs * c >> Zahl.Bits), my = y + (int)(laengs * s >> Zahl.Bits);
            if (!f.Drin(mx, my)) return false;
            // 360 mm: Der Punkt liegt irgendwo in der Zelle, gemessen wurde aus der Mitte
            if (frei[f.ZelleBei(mx, my)] >= Math.Min(radius + Luft + 360, Flaeche.Weit)) continue;
            for (int i = ab; i < bis; i++)
            {
                var k = _a.Kreise[i];
                int px = x + (int)((k.Laengs * c - k.Quer * s) >> Zahl.Bits), py = y + (int)((k.Laengs * s + k.Quer * c) >> Zahl.Bits);
                if (!f.Drin(px, py)) return false;
                int zelle = f.ZelleBei(px, py), d = frei[zelle], noetig = k.Radius + Luft;
                if (d >= noetig + 360) continue;
                if ((_ausnahmen ? _fest[zelle] : d) < noetig - 360 || !f.Genau(_karte, px, py, noetig, _r.UmPlaetze, _r.Ohne, _r.Dicht)) return false;
            }
        }
        return true;
    }

    // ---------------------------------------------------------------- Schätzung vom Ziel aus

    // Gerechnet wird auf Feldern von 2 m mit 16 Richtungen. Nach jedem Schritt von 4 bis 6 m darf es eine Richtung weiter gehen.
    // Das sind bei Zügen knapp 12 m Radius. Wer dabei einen Anhänger zieht, braucht innen mehr Luft als beim Geradeausfahren.
    private static readonly (int X, int Y)[] Sechzehntel = [(2, 0), (2, 1), (1, 1), (1, 2), (0, 2), (-1, 2), (-1, 1), (-2, 1), (-2, 0), (-2, -1), (-1, -1), (-1, -2), (0, -2), (1, -2), (1, -1), (2, -1)];
    private static readonly int[] Schrittweite = [4000, 4472, 2828, 4472];
    private const ushort Nie = ushort.MaxValue;
    private int Spalten2 => f.Spalten / 4;
    private int Zeilen2 => f.Zeilen / 4;

    private int Stellung(int x, int y, int r) => ((y + Flaeche.Rand) / 2000 * Spalten2 + (x + Flaeche.Rand) / 2000) * 16 + ((r + 2048 & 65535) >> 12);

    /// <summary>
    /// Bereitet Suchen zu einem Ziel vor: Wie weit ist es von jeder Stellung dorthin, in Dezimetern samt Aufschlägen?
    /// Hört auf, sobald alle Starts erreicht sind.
    /// </summary>
    public void Zu(Fahrzeugart a, in Lage ziel, Anfahrt anfahrt, Regel regel, ReadOnlySpan<Lage> starts)
    {
        _ziel = ziel;
        _anfahrt = anfahrt;
        Stelle(a, regel);
        Anlaeufe();
        b.Felder++;
        int s2 = Spalten2, z2 = Zeilen2, gs = f.GrobSpalten, mindestens = Flaeche.Mindestens(a.Klasse);
        if (b.Feld.Length < s2 * z2 * 16) { b.Feld = new ushort[s2 * z2 * 16]; b.Sperre2 = new int[s2 * z2]; }
        var d = b.Feld;
        Array.Fill(d, Nie, 0, s2 * z2 * 16);
        b.SperreNr++;
        // Rings um die eigenen Plätze zählen nur feste Hindernisse
        if (_ausnahmen)
            foreach (var p in f.Alle)
            {
                if (!regel.Ohne.Hat(p.Nummer) && !regel.Dicht.Hat(p.Nummer)) continue;
                var u = p.Umriss();
                var (hx, hy) = u.Halb();
                int um = 5000, ax = Math.Max(0, (u.X - hx - um + Flaeche.Rand) / 2000), ex = Math.Min(s2 - 1, (u.X + hx + um + Flaeche.Rand) / 2000);
                int ay = Math.Max(0, (u.Y - hy - um + Flaeche.Rand) / 2000), ey = Math.Min(z2 - 1, (u.Y + hy + um + Flaeche.Rand) / 2000);
                for (int z = ay; z <= ey; z++) for (int s = ax; s <= ex; s++) if (u.Abstand(s * 2000 + 1000 - Flaeche.Rand, z * 2000 + 1000 - Flaeche.Rand) < um) b.Sperre2[z * s2 + s] = b.SperreNr;
            }
        int offen = 0, wartend = starts.Length, schlussBei = int.MaxValue;
        Span<int> start = starts.Length <= 256 ? stackalloc int[starts.Length] : new int[starts.Length];
        for (int i = 0; i < starts.Length; i++) start[i] = Stellung(starts[i].X, starts[i].Y, starts[i].Richtung);
        // Schräg auf den Parkplatz braucht ein Zug länger, bis der Anhänger gerade steht
        int anlauf = anfahrt switch { Anfahrt.Schraeg => a.Anlauf + 6000, Anfahrt.Spur => 30_000, _ => a.Anlauf }, ab = anfahrt switch { Anfahrt.Schraeg => 14_000, Anfahrt.Spur => 20_000, _ => a.Anlauf / 2 };
        for (int s = 0; s <= anlauf; s += 2000)
        {
            int x = ziel.X - Zahl.Mal(s, Zahl.Cos(ziel.Richtung)), y = ziel.Y - Zahl.Mal(s, Zahl.Sin(ziel.Richtung));
            if (!f.Drin(x, y)) break;
            int q = Stellung(x, y, ziel.Richtung);
            if (d[q] == Nie) d[q] = (ushort)(s / 100);
            if (s >= ab || s + 2000 > anlauf) { b.Eimer[d[q] & 255].Add(q); offen++; }
        }
        byte[] aufschlag = f.Aufschlag;
        for (int stand = 0; offen > 0; stand++)
        {
            var e = b.Eimer[stand & 255];
            if (stand > schlussBei) { offen -= e.Count; e.Clear(); continue; }
            for (int i = 0; i < e.Count; i++)
            {
                int q = e[i];
                offen--;
                if (d[q] != stand) continue;
                b.Stellungen++;
                int feld = q >> 4, nachher = q & 15, z = feld / s2, s = feld - z * s2;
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
                    if (!Weit2(zz * s2 + ss, luft) || !Weit2((zz + z) / 2 * s2 + (ss + s) / 2, luft)) continue;
                    int grob = (2 * zz * gs + 2 * ss) * 8, fahrt = zurueck ? r + 8 & 15 : r;
                    int prozent = 100 + (aufschlag[grob + (fahrt >> 1)] + aufschlag[grob + (fahrt + 1 >> 1 & 7)]) / 2 + (m % 3 == 1 ? 0 : 12) + (zurueck ? a.Rueckaufschlag * 6 / 5 : 0);
                    int neu = stand + lang * prozent / 10_000, v = (zz * s2 + ss) * 16 + r;
                    if (neu >= d[v] || neu >= Nie) continue;
                    d[v] = (ushort)neu;
                    b.Eimer[neu & 255].Add(v);
                    offen++;
                }
            }
            e.Clear();
            if ((stand & 31) != 31 || schlussBei != int.MaxValue) continue;
            wartend = 0;
            foreach (int q in start) if (d[q] > stand && d[q & ~15 | (q + 1 & 15)] > stand && d[q & ~15 | (q + 15 & 15)] > stand) wartend++;
            // Etwas weiter rechnen, denn der Weg darf von der Schätzung abweichen
            if (wartend == 0) schlussBei = stand + 150;
        }
    }

    private bool Weit2(int feld, int luft) => _frei2[feld] >= luft || _ausnahmen && b.Sperre2[feld] == b.SperreNr && _fest2[feld] >= luft;

    // Welche Anläufe zum Ziel überhaupt frei sind, je Lauf, Ausholen und Seite. Gilt für alle Starts.
    private readonly bool[] _anlaufFrei = new bool[5 * 3 * 2];

    private int Anlauf(int lauf) => _a.Zuglaenge == 0 ? _a.Anlauf : _anfahrt == Anfahrt.Spur ? 26_000 + lauf * 4000 : lauf < 3 ? _a.Anlauf - lauf * 4000 : _a.Anlauf + (lauf - 2) * 8000;

    /// <summary>Punkt, an dem Kurve und Gerade in den Anlauf übergehen. Ausholen: weiter einschlagen als nötig, dann gegenlenken. So steht der Anhänger am Ende gerade.</summary>
    private (int X, int Y, int R) Beginn(int lauf, int aus, int z)
    {
        int anlauf = Anlauf(lauf), r = _ziel.Richtung, vr = r + aus * 2731 * z;
        int x = _ziel.X - Zahl.Mal(anlauf, Zahl.Cos(r)), y = _ziel.Y - Zahl.Mal(anlauf, Zahl.Sin(r));
        if (aus == 0) return (x, y, r);
        return (x + z * Zahl.Mal(_a.Eng, Zahl.Sin(r) - Zahl.Sin(vr)), y - z * Zahl.Mal(_a.Eng, Zahl.Cos(r) - Zahl.Cos(vr)), vr);
    }

    private void Anlaeufe()
    {
        var f1 = _ausnahmen ? _fest : _frei;
        for (int lauf = 0; lauf < 5; lauf++)
        {
            bool gerade = true;
            for (int s = 0; s <= Anlauf(lauf) && gerade; s += 1000) gerade = Frei1(_ziel.X - Zahl.Mal(s, Zahl.Cos(_ziel.Richtung)), _ziel.Y - Zahl.Mal(s, Zahl.Sin(_ziel.Richtung)));
            for (int aus = 0; aus < 3; aus++)
                for (int z = 0; z < 2; z++)
                {
                    var (x, y, _) = Beginn(lauf, aus, z == 0 ? -1 : 1);
                    _anlaufFrei[(lauf * 3 + aus) * 2 + z] = gerade && Frei1(x, y);
                }
        }
        bool Frei1(int x, int y) => f.Drin(x, y) && f1[f.ZelleBei(x, y)] >= _a.Mindestfrei - 400;
    }

    /// <summary>Andere Ausnahmen für den nächsten Start. Die Schätzung bleibt.</summary>
    public void Stelle(Fahrzeugart a, Regel regel)
    {
        (_a, _r) = (a, regel);
        _karte = Flaeche.Karte(a.Klasse, regel.ImFeld);
        (_fest, _fest2) = (f.Frei[_karte], f.Frei2[_karte]);
        (_frei, _frei2) = regel.UmPlaetze ? (f.FreiPlatz[_karte], f.FreiPlatz2[_karte]) : (_fest, _fest2);
        _ausnahmen = regel.UmPlaetze && !(regel.Ohne.Leer && regel.Dicht.Leer);
    }

    /// <summary>Steht das Ziel selbst frei, samt den letzten Metern davor? Sonst braucht niemand zu suchen.</summary>
    public bool Offen(in Lage ziel)
    {
        for (int s = 0; s <= (_a.Zuglaenge > 0 ? 4000 : 0); s += 1000)
            if (!Passt(ziel.X - Zahl.Mal(s, Zahl.Cos(ziel.Richtung)), ziel.Y - Zahl.Mal(s, Zahl.Sin(ziel.Richtung)), ziel.Richtung, ziel.Hinten)) return false;
        return true;
    }

    /// <summary>Hat die letzte Suche aufgegeben, obwohl sie noch weitergekonnt hätte?</summary>
    public bool Aufgegeben { get; private set; }

    /// <summary>Rest bis zum Ziel in Millimetern. Kennt die Schätzung die Stellung nicht, zählen Nachbarrichtungen und Nachbarfelder.</summary>
    public int Rest(int x, int y, int r)
    {
        var feld = b.Feld;
        int q = Stellung(x, y, r);
        if (feld[q] != Nie) return feld[q] * 100;
        int beste = Math.Min(feld[q & ~15 | (q + 1 & 15)], feld[q & ~15 | (q + 15 & 15)]);
        if (beste != Nie) return beste * 100 + 2000;
        int s2 = Spalten2, alle = s2 * Zeilen2 * 16;
        for (int dz = -1; dz <= 1; dz++)
            for (int ds = -1; ds <= 1; ds++)
                for (int dr = 15; dr <= 17; dr++)
                {
                    int v = (q & ~15) + (dz * s2 + ds) * 16 + ((q & 15) + dr & 15);
                    if (v >= 0 && v < alle) beste = Math.Min(beste, feld[v]);
                }
        return beste == Nie ? int.MaxValue : beste * 100 + 4000;
    }

    // ---------------------------------------------------------------- Suche von einem Start aus

    private void Hinein(int knoten, int w)
    {
        var haufen = b.Haufen;
        long e = (long)w << 20 | (uint)knoten;
        int i = ++_hoch;
        while (i > 1 && haufen[i >> 1] > e) { haufen[i] = haufen[i >> 1]; i >>= 1; }
        haufen[i] = e;
    }

    private int Heraus()
    {
        var haufen = b.Haufen;
        long oben = haufen[1], e = haufen[_hoch--];
        int i = 1;
        while (2 * i <= _hoch)
        {
            int k = 2 * i;
            if (k < _hoch && haufen[k + 1] < haufen[k]) k++;
            if (haufen[k] >= e) break;
            haufen[i] = haufen[k];
            i = k;
        }
        haufen[i] = e;
        return (int)(oben & 0xFFFFF);
    }

    /// <summary>War diese Stellung in dieser Suche schon dran? Merkt sie sich auf Wunsch.</summary>
    private bool Schon(int schluessel, bool merken)
    {
        long e = b.Nr << 28 | (uint)schluessel;
        for (int i = (int)((uint)schluessel * 2654435761u >> 15); ; i = i + 1 & Werkbank.Tafel - 1)
        {
            long da = b.Zu[i];
            if (da == e) return true;
            if (da >> 28 == b.Nr) continue;
            if (merken) b.Zu[i] = e;
            return false;
        }
    }

    private int Streuung(int g)
    {
        if (_r.Streuung == 0) return 0;
        // Je Feld von 12 m ein anderer Aufschlag, damit die zweite Möglichkeit wirklich anders verläuft
        long q = (g / f.GrobSpalten / 12 * 1000 + g % f.GrobSpalten / 12) * 7919L + _r.Streuung * 104_729L;
        ulong z = unchecked((ulong)q * 0x9E3779B97F4A7C15UL);
        return (int)((z ^ (z >> 29)) % 45);
    }

    /// <summary>Von einer Lage bis zum vorbereiteten Ziel. Null, wenn es nicht geht.</summary>
    public List<Stueck>? Von(in Lage von, int grenze = Werkbank.GrenzeKnoten, int stillstand = 14_000)
    {
        b.Suchen++;
        b.Nr++;
        Aufgegeben = false;
        _anzahl = 0;
        _hoch = 0;
        var a = _a;
        int h0 = Rest(von.X, von.Y, von.Richtung);
        // Die Schätzung ist großzügiger als jedes Fahrzeug: Führt schon sie nicht hin, gibt es keinen Weg
        if (h0 == int.MaxValue) { b.Vergeblich++; return null; }
        Neu(von.X, von.Y, von.Richtung, von.Hinten, 0, -1, 0, h0);
        int beste = int.MaxValue, besterKnoten = -1, seit = 0, zaehler = 0, naechster = h0, ohneFortschritt = 0;
        List<Stueck>? besterSchluss = null;
        var schluss = b.Schluss;
        int arten = a.Rueckwaerts ? 10 : 5;
        while (_hoch > 0)
        {
            int w = (int)(b.Haufen[1] >> 20), k = Heraus();
            if (besterSchluss != null && ++seit > 60) break;
            bool rueck = b.Art[k] >= 5;
            if (Schon((Grob(b.X[k], b.Y[k]) * Richtungen + ((b.R[k] + 1024 & 65535) >> 11)) * 2 + (rueck ? 1 : 0), true)) continue;
            b.Knoten++;
            zaehler++;
            // Kommt die Suche lange nicht näher heran, steckt sie fest
            int restHier = (w - b.G[k]) * 2 / 3;
            if (restHier < naechster - 500) (naechster, ohneFortschritt) = (restHier, 0);
            else if (++ohneFortschritt > stillstand) { Aufgegeben = true; break; }
            int bis = (w - b.G[k]) * 2 / 3;
            if (zaehler % (bis < 40_000 ? 8 : 40) == 1)
            {
                int kosten = Schluss(k, schluss, besterSchluss == null ? int.MaxValue : beste - b.G[k], bis * 2 + 15_000);
                if (kosten < int.MaxValue && b.G[k] + kosten < beste)
                {
                    beste = b.G[k] + kosten;
                    besterKnoten = k;
                    besterSchluss = [.. schluss];
                    if (kosten <= bis + bis / 8 + 4000) break;
                }
            }
            if (_anzahl + arten >= Math.Min(grenze, Werkbank.GrenzeKnoten)) { Aufgegeben = true; break; }
            for (int m = 0; m < arten; m++)
            {
                var st = Bewegung(a, m);
                var (x, y, r, h) = Weiter(a, b.X[k], b.Y[k], b.R[k], b.H[k], st);
                if (a.Zuglaenge > 0 && Math.Abs(Zahl.Diff(r, h)) > Knick) continue;
                if (!f.Drin(x, y)) continue;
                int g = Grob(x, y), rr = (r + 1024 & 65535) >> 11;
                bool zurueck = m >= 5;
                if (Schon((g * Richtungen + rr) * 2 + (zurueck ? 1 : 0), false)) continue;
                if (!Passt(x, y, r, h)) continue;
                if (a.Rueckwaerts && st.Drehung != 0)
                {
                    // Beim engen Drehen schwenkt der Greifrahmen weit aus, deshalb auch unterwegs nachsehen
                    bool frei = true;
                    for (int i = 1; i < 4 && frei; i++)
                    {
                        var (zx, zy, zr, _) = Weiter(a, b.X[k], b.Y[k], b.R[k], b.H[k], new Stueck(st.Laenge * i / 4, st.Drehung * i / 4, st.Zurueck));
                        frei = Passt(zx, zy, zr, zr);
                    }
                    if (!frei) continue;
                }
                int kosten = Kosten(g, r, st);
                if (k != 0)
                {
                    if (zurueck != rueck) kosten += 5000;
                    else if (b.Art[k] % 5 != m % 5) kosten += 350;
                }
                int rest = Rest(x, y, r);
                if (rest == int.MaxValue) { if (zaehler > 1500) continue; rest = h0; }
                Neu(x, y, r, h, b.G[k] + kosten, k, m, rest);
            }
        }
        if (besterSchluss == null)
        {
            // Ein großes abgeschlossenes Gebiet zählt wie aufgegeben: Dem Nächsten ginge es genauso
            Aufgegeben |= zaehler > 2000;
            b.Vergeblich++;
            return null;
        }
        var stuecke = new List<Stueck>();
        for (int k = besterKnoten; b.Vor[k] >= 0; k = b.Vor[k]) stuecke.Add(Bewegung(a, b.Art[k]));
        stuecke.Reverse();
        return Beruhige(von, Glaette(von, stuecke, besterSchluss));
    }

    private void Neu(int x, int y, int r, int h, int g, int vor, int art, int rest)
    {
        int k = _anzahl++;
        (b.X[k], b.Y[k], b.R[k], b.H[k], b.G[k], b.Vor[k], b.Art[k]) = (x, y, r, h, g, vor, (sbyte)art);
        // Der Rest zählt anderthalbfach: Das macht die Suche zielstrebig, der Weg wird dabei kaum länger
        Hinein(k, g + rest + rest / 2);
    }

    private static Stueck Bewegung(Fahrzeugart a, int m)
    {
        int dreh = (m % 5) switch { 0 => 0, 1 => a.Weit, 2 => -a.Weit, 3 => a.Eng, _ => -a.Eng };
        return new Stueck(Laenge, dreh == 0 ? 0 : (int)(Laenge * Zahl.JeBogenTausend / 1000 / dreh), m >= 5);
    }

    public static (int X, int Y, int R, int H) Weiter(Fahrzeugart a, int x, int y, int r, int h, in Stueck st)
    {
        int m = r + st.Drehung / 2, d = st.Zurueck ? -st.Laenge : st.Laenge;
        // Sehne statt Bogen
        long sehne = st.Drehung == 0 ? d : d - (long)d * st.Drehung / 10430 * st.Drehung / 10430 / 24;
        x += Zahl.Mal(sehne, Zahl.Cos(m));
        y += Zahl.Mal(sehne, Zahl.Sin(m));
        if (a.Zuglaenge > 0)
        {
            int teile = st.Laenge > 1000 ? 4 : 2;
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
    public static (int X, int Y, int R) Vorn(int x, int y, int r, in Stueck st)
    {
        int nach = r + st.Drehung, v = st.Zurueck ? -1 : 1;
        if (st.Drehung == 0) return (x + v * Zahl.Mal(st.Laenge, Zahl.Cos(r)), y + v * Zahl.Mal(st.Laenge, Zahl.Sin(r)), r);
        long radius = v * st.Laenge * Zahl.JeBogenTausend / 1000 / st.Drehung;
        return (x + Zahl.Mal(radius, Zahl.Sin(nach) - Zahl.Sin(r)), y - Zahl.Mal(radius, Zahl.Cos(nach) - Zahl.Cos(r)), nach);
    }

    private int Kosten(int g, int r, in Stueck st)
    {
        int achtel = ((st.Zurueck ? r + Zahl.Halb : r) + 4096 & 65535) >> 13;
        int prozent = 100 + f.Aufschlag[g * 8 + achtel] + Streuung(g);
        int dreh = Math.Abs(st.Drehung);
        if (dreh != 0) prozent += (long)dreh * 12_000 > (long)st.Laenge * 10430 ? 25 : 8;
        if (st.Zurueck) prozent += _a.Rueckaufschlag;
        return st.Laenge * prozent / 100;
    }

    // ---------------------------------------------------------------- Die letzte Kurve genau ins Ziel

    private int Schluss(int k, List<Stueck> ergebnis, int hoechstens, int laengstens)
    {
        var (a, ziel, probe) = (_a, _ziel, b.Probe);
        int beste = hoechstens;
        ergebnis.Clear();
        bool gefunden = false;
        for (int lauf = 0; lauf < 5; lauf++)
        {
            // In eine enge Spur biegt man schon davor ab, sonst schneidet der Anhänger die Ecke
            int anlauf = Anlauf(lauf);
            if (a.Zuglaenge == 0 && lauf > 0 || _anfahrt == Anfahrt.Spur && lauf > 2) break;
            for (int rad = 0; rad < 2 && !gefunden; rad++)
            {
                int radius = rad == 0 ? a.Weit : a.Eng;
                for (int aus = 0; aus < (a.Zuglaenge == 0 ? 1 : 3) && !gefunden; aus++)
                    for (int wort = 0; wort < 4; wort++)
                    {
                        int z = wort is 0 or 3 ? 1 : -1, zuviel = aus * 2731 * z;
                        if (!_anlaufFrei[(lauf * 3 + aus) * 2 + (z > 0 ? 1 : 0)]) continue;
                        var (vx, vy, vr) = Beginn(lauf, aus, z);
                        if (!Kurve(b.X[k], b.Y[k], b.R[k], vx, vy, vr, radius, wort, probe)) continue;
                        if (aus > 0) probe.Add(new Stueck((int)(Math.Abs(zuviel) * (long)a.Eng * 1000 / Zahl.JeBogenTausend), -zuviel, false));
                        probe.Add(new Stueck(anlauf, 0, false));
                        int lang = 0;
                        foreach (var st in probe) lang += st.Laenge;
                        if (lang > laengstens) continue;
                        int kosten = Pruefe(k, probe, beste);
                        if (kosten >= beste) continue;
                        beste = kosten;
                        gefunden = true;
                        ergebnis.Clear();
                        ergebnis.AddRange(probe);
                    }
            }
            if (gefunden) break;
        }
        return gefunden ? beste : int.MaxValue;
    }

    /// <summary>Bogen, Gerade, Bogen. Wort 0 bis 3: links-links, rechts-rechts, links-rechts, rechts-links.</summary>
    private static bool Kurve(int x0, int y0, int r0, int x1, int y1, int r1, int radius, int wort, List<Stueck> aus) => Kurve(x0, y0, r0, x1, y1, r1, radius, radius, wort, aus);

    private const int Rundung = 3;

    private static bool Kurve(int x0, int y0, int r0, int x1, int y1, int r1, int ra, int rb, int wort, List<Stueck> aus)
    {
        aus.Clear();
        int a = wort is 0 or 2 ? 1 : -1, b = wort is 0 or 3 ? 1 : -1;
        long ax = x0 - a * Zahl.Mal(ra, Zahl.Sin(r0)), ay = y0 + a * Zahl.Mal(ra, Zahl.Cos(r0));
        long bx = x1 - b * Zahl.Mal(rb, Zahl.Sin(r1)), by = y1 + b * Zahl.Mal(rb, Zahl.Cos(r1));
        // Die Gerade berührt beide Kreise. Versatz ist der Unterschied der Kreise quer zur Fahrt.
        long vx = bx - ax, vy = by - ay, d2 = vx * vx + vy * vy, quer = a == b ? ra - rb : ra + rb, rest = d2 - quer * quer;
        if (rest < 0) return false;
        long gerade = Zahl.Wurzel(rest);
        int richtung = Zahl.Winkel(vx, vy) + a * (quer == 0 ? 0 : quer > 0 ? Zahl.Winkel(gerade, quer) : -Zahl.Winkel(gerade, -quer));
        int d0 = (a * (richtung - r0)) & 65535, d1 = (b * (r1 - richtung)) & 65535;
        // Nur den Rest vom Runden weglassen. Schon ein Zehntelgrad führt auf einer langen Geraden sichtbar daneben.
        const int rest1 = 65536 - Rundung;
        if (d0 >= rest1) d0 = 0;
        if (d1 >= rest1) d1 = 0;
        // Mehr als eine Dreivierteldrehung fährt niemand
        if (d0 > 50_000 || d1 > 50_000) return false;
        int l0 = (int)(d0 * (long)ra * 1000 / Zahl.JeBogenTausend), l1 = (int)(d1 * (long)rb * 1000 / Zahl.JeBogenTausend);
        if (d0 > Rundung) aus.Add(new Stueck(Math.Max(1, l0), a * d0, false));
        if (gerade > 5) aus.Add(new Stueck((int)gerade, 0, false));
        if (d1 > Rundung) aus.Add(new Stueck(Math.Max(1, l1), b * d1, false));
        return true;
    }

    private int Pruefe(int k, List<Stueck> stuecke, int hoechstens)
    {
        int x = b.X[k], y = b.Y[k], r = b.R[k], h = b.H[k];
        int kosten = Fahre(ref x, ref y, ref r, ref h, stuecke, hoechstens);
        if (kosten == int.MaxValue) return kosten;
        if (b.Art[k] >= 5) kosten += 5000;
        return _a.Zuglaenge == 0 || Math.Abs(Zahl.Diff(r, h)) <= Schief ? kosten : int.MaxValue;
    }

    /// <summary>Gilt ein fertiges Stück noch, nachdem im Kasten etwas gebaut wurde? Nur dort wird nachgemessen, sonst hat sich nichts geändert.</summary>
    public bool Gilt(Fahrzeugart a, Regel regel, Lage von, IReadOnlyList<Stueck> stuecke, in (int X0, int Y0, int X1, int Y1) k)
    {
        const int um = 16_000;
        Stelle(a, regel);
        int x = von.X, y = von.Y, r = von.Richtung, h = von.Hinten;
        foreach (var st in stuecke)
        {
            int teil = a.Rueckwaerts ? 400 : 1000, n = Math.Max(1, (st.Laenge + teil / 2) / teil), gewesen = 0, gedreht = 0;
            for (int i = 1; i <= n; i++)
            {
                int l = (int)((long)st.Laenge * i / n), d = (int)((long)st.Drehung * i / n);
                (x, y, r, h) = Weiter(a, x, y, r, h, new Stueck(l - gewesen, d - gedreht, st.Zurueck));
                (gewesen, gedreht) = (l, d);
                if (x > k.X0 - um && x < k.X1 + um && y > k.Y0 - um && y < k.Y1 + um && !Passt(x, y, r, h)) return false;
            }
        }
        return true;
    }

    /// <summary>Fährt die Stücke ab und zählt die Kosten zusammen. Unendlich, wenn etwas im Weg ist.</summary>
    private int Fahre(ref int x, ref int y, ref int r, ref int h, IReadOnlyList<Stueck> stuecke, int hoechstens)
    {
        var a = _a;
        int kosten = 0;
        // Zuerst grob: Steht der Zug an den Enden der Stücke in einem Hindernis, ist die Kurve gleich erledigt
        int vx = x, vy = y, vr = r;
        for (int q = 0; q < stuecke.Count; q++)
        {
            var st = stuecke[q];
            int n = Math.Max(1, st.Laenge / 2500);
            for (int i = 1; i <= n; i++)
            {
                var (px, py, _) = Vorn(vx, vy, vr, new Stueck((int)((long)st.Laenge * i / n), (int)((long)st.Drehung * i / n), st.Zurueck));
                if (!f.Drin(px, py) || (_ausnahmen ? _fest : _frei)[f.ZelleBei(px, py)] < a.Mindestfrei - 400) return int.MaxValue;
            }
            (vx, vy, vr) = Vorn(vx, vy, vr, st);
        }
        for (int q = 0; q < stuecke.Count; q++)
        {
            var st = stuecke[q];
            int teil0 = a.Rueckwaerts ? 400 : 1000, n = Math.Max(1, (st.Laenge + teil0 / 2) / teil0), gewesen = 0, gedreht = 0;
            for (int i = 1; i <= n; i++)
            {
                int l = (int)((long)st.Laenge * i / n), d = (int)((long)st.Drehung * i / n);
                var teil = new Stueck(l - gewesen, d - gedreht, st.Zurueck);
                (gewesen, gedreht) = (l, d);
                (x, y, r, h) = Weiter(a, x, y, r, h, teil);
                if (a.Zuglaenge > 0 && Math.Abs(Zahl.Diff(r, h)) > Knick || !f.Drin(x, y) || !Passt(x, y, r, h)) return int.MaxValue;
                kosten += Kosten(Grob(x, y), r, teil);
                if (kosten >= hoechstens) return int.MaxValue;
            }
        }
        return kosten;
    }

    // ---------------------------------------------------------------- Ruhig fahren statt schlängeln

    /// <summary>
    /// Die Suche lenkt in kleinen Schritten und schlängelt dabei. Wo eine einfache Kurve dieselbe Strecke genauso gut schafft, ersetzt sie die vielen Stücke.
    /// Die Zwischenpunkte bleiben, nur der Anhänger läuft etwas anders nach. Passt es damit irgendwo nicht mehr, bleibt der alte Weg.
    /// </summary>
    private List<Stueck> Glaette(in Lage von, List<Stueck> vorn, List<Stueck> schluss)
    {
        var a = _a;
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
            bisher[i + 1] = bisher[i] + Kosten(Grob(x, y), r, vorn[i]) + (i > 0 && vorn[i].Drehung != vorn[i - 1].Drehung ? 400 : 0);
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
                        if (!Kurve(x, y, r, punkte[j].X, punkte[j].Y, punkte[j].R, radius, wort, b.Versuch)) continue;
                        int lang = 0;
                        foreach (var st in b.Versuch) lang += st.Laenge;
                        if (lang > (j - i) * Laenge * 11 / 10) continue;
                        int xx = x, yy = y, rr = r, hh = h, kosten = Fahre(ref xx, ref yy, ref rr, ref hh, b.Versuch, beste);
                        if (kosten >= beste) continue;
                        (beste, weiter, nachH) = (kosten, j, hh);
                        b.Beste.Clear();
                        b.Beste.AddRange(b.Versuch);
                    }
            }
            if (weiter > 0)
            {
                neu.AddRange(b.Beste);
                h = nachH;
                i = weiter;
                continue;
            }
            var (nx, ny, nr, nh) = Weiter(a, x, y, r, h, vorn[i]);
            if (!Passt(nx, ny, nr, nh)) return alt;
            neu.Add(vorn[i]);
            h = nh;
            i++;
        }
        (x, y, r) = punkte[n];
        if (Fahre(ref x, ref y, ref r, ref h, schluss, int.MaxValue) == int.MaxValue || a.Zuglaenge > 0 && Math.Abs(Zahl.Diff(r, h)) > Schief) return alt;
        neu.AddRange(schluss);
        return neu.Count == 0 ? alt : neu;
    }

    /// <summary>
    /// Nimmt die Knicke heraus, die an den Nahtstellen des Glättens bleiben: Von der Mitte einer Geraden zur Mitte einer späteren Geraden führt eine einzige weite Kurve,
    /// wenn dort Platz ist und der Weg kaum länger wird. Jede Lenkbewegung zählt, eine kleine und enge doppelt.
    /// </summary>
    private List<Stueck> Beruhige(in Lage von, List<Stueck> alt)
    {
        var a = _a;
        // Knoten: Anfang, Mitten der Geraden, Ende
        var s = new List<Stueck>();
        var knoten = new List<int> { 0 };
        foreach (var st in alt)
        {
            if (st.Drehung != 0 || st.Zurueck || st.Laenge < 2000) { s.Add(st); if (st.Zurueck) knoten.Add(-s.Count); continue; }
            s.Add(st with { Laenge = st.Laenge / 2 });
            knoten.Add(s.Count);
            s.Add(st with { Laenge = st.Laenge - st.Laenge / 2 });
        }
        knoten.Add(s.Count);
        var lage = new (int X, int Y, int R)[s.Count + 1];
        lage[0] = (von.X, von.Y, von.Richtung);
        for (int i = 0; i < s.Count; i++) lage[i + 1] = Vorn(lage[i].X, lage[i].Y, lage[i].R, s[i]);
        var neu = new List<Stueck>();
        var (versuch, beste) = (b.Versuch, new List<Stueck>());
        int h = von.Hinten;
        for (int k = 0; k < knoten.Count - 1;)
        {
            int ab = knoten[k];
            if (ab < 0) { k++; continue; }
            var (x, y, r) = lage[ab];
            int weiter = -1, nachH = h;
            for (int j = Math.Min(knoten.Count - 1, k + 7); j > k && weiter < 0; j--)
            {
                int bis = knoten[j];
                bool rueckwaerts = bis < 0;
                for (int q = k; q <= j; q++) rueckwaerts |= knoten[q] < 0;
                if (rueckwaerts) continue;
                int laenge = 0, unruhe = Unruhe(s, ab, bis);
                for (int q = ab; q < bis; q++) laenge += s[q].Laenge;
                int xx = x, yy = y, rr = r, hh = h, bisher = Fahre(ref xx, ref yy, ref rr, ref hh, s.GetRange(ab, bis - ab), int.MaxValue);
                if (bisher == int.MaxValue) continue;
                int ziel = bisher + unruhe;
                if (j == k + 1 && unruhe == 0) break;
                for (int mal = 12; mal >= 1; mal = mal > 3 ? mal / 2 : mal - 1)
                    for (int wort = 0; wort < 4; wort++)
                    {
                        if (!Kurve(x, y, r, lage[bis].X, lage[bis].Y, lage[bis].R, a.Weit * mal, wort, versuch)) continue;
                        int lang = 0;
                        foreach (var st in versuch) lang += st.Laenge;
                        if (lang > laenge + laenge / 50 + 500) continue;
                        int u = Unruhe(versuch, 0, versuch.Count);
                        if (u >= ziel) continue;
                        (xx, yy, rr, hh) = (x, y, r, h);
                        int kosten = Fahre(ref xx, ref yy, ref rr, ref hh, versuch, ziel - u);
                        if (kosten == int.MaxValue || a.Zuglaenge > 0 && Math.Abs(Zahl.Diff(rr, hh)) > (bis == s.Count ? Schief : 2000)) continue;
                        ziel = kosten + u;
                        (weiter, nachH) = (j, hh);
                        beste.Clear();
                        beste.AddRange(versuch);
                    }
            }
            if (weiter > 0)
            {
                neu.AddRange(beste);
                (k, h) = (weiter, nachH);
                continue;
            }
            int e = k + 1;
            while (knoten[e] < 0) e++;
            for (int q = ab; q < knoten[e]; q++)
            {
                (x, y, r, h) = Weiter(a, x, y, r, h, s[q]);
                neu.Add(s[q]);
            }
            k = e;
        }
        // Geraden wieder zusammenlegen
        for (int i = neu.Count - 1; i > 0; i--)
            if (neu[i].Drehung == 0 && neu[i - 1].Drehung == 0 && neu[i].Zurueck == neu[i - 1].Zurueck) { neu[i - 1] = neu[i - 1] with { Laenge = neu[i - 1].Laenge + neu[i].Laenge }; neu.RemoveAt(i); }
        // Der Anhänger läuft jetzt anders nach. Passt es irgendwo nicht mehr, bleibt der alte Weg.
        var (px, py, pr, ph) = (von.X, von.Y, von.Richtung, von.Hinten);
        return Fahre(ref px, ref py, ref pr, ref ph, neu, int.MaxValue) == int.MaxValue || a.Zuglaenge > 0 && Math.Abs(Zahl.Diff(pr, ph)) > Schief ? alt : neu;

        static int Unruhe(List<Stueck> s, int ab, int bis)
        {
            int u = 0;
            for (int i = ab; i < bis; i++) if (s[i].Drehung != 0) u += Math.Abs(s[i].Drehung) < 2200 && s[i].Laenge < 5000 ? 3000 : 1500;
            return u;
        }
    }
}
