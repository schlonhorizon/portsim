using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

/// <summary>Verteilt Arbeit auf mehrere Kerne. Die Simulation selbst kennt keine Threads, das Programm reicht ihr einen Läufer herein.</summary>
public interface ILaeufer
{
    /// <summary>Ruft tu für jede Nummer von 0 bis anzahl - 1 genau einmal auf. Die Reihenfolge darf keine Rolle spielen.</summary>
    void Alle(int anzahl, Action<int, Werkbank> tu);
}

/// <summary>Alles nacheinander, für Prüfungen.</summary>
public sealed class Einzeln : ILaeufer
{
    private readonly Werkbank _bank = new();
    public void Alle(int anzahl, Action<int, Werkbank> tu) { for (int i = 0; i < anzahl; i++) tu(i, _bank); }
}

/// <summary>
/// Eine gepflasterte Fläche mit allem, was darauf steht. Jeder Umbau ergibt eine neue Fassung, die alte bleibt unverändert.
/// Deshalb kann die neue im Hintergrund entstehen, während auf der alten gefahren wird.
/// </summary>
public sealed class Flaeche
{
    public const int Zelle = 500, Rand = 30_000;
    /// <summary>Weiter wird Abstand nicht gemessen.</summary>
    public const int Weit = 15_000;

    public string Name { get; private init; } = "";
    public int Breite { get; private init; }
    public int Hoehe { get; private init; }
    public int Spalten { get; private init; }
    public int Zeilen { get; private init; }
    public int GrobSpalten => Spalten / 2;
    public int GrobZeilen => Zeilen / 2;
    public List<Bauwerk> Werke { get; } = [];
    /// <summary>Plätze nach Nummer. Ein Umbau ändert keine Nummer eines Platzes, der stehen bleibt.</summary>
    public Halteplatz?[] Plaetze { get; } = new Halteplatz?[Menge.Groesse];
    /// <summary>Dieselben Plätze ohne Lücken, nach Nummer.</summary>
    public List<Halteplatz> Alle { get; } = [];

    /// <summary>Millimeter bis zum nächsten Hindernis, je Zelle ab der Mitte. Im zweiten Feld zählen auch Halteplätze mit, außer denen der Reach Stacker in den Gassen.</summary>
    public ushort[][] Frei { get; private set; } = [];
    public ushort[][] FreiPlatz { get; private set; } = [];
    /// <summary>Dasselbe auf Feldern von 2 m, jeweils die freieste Stelle.</summary>
    public ushort[][] Frei2 { get; private set; } = [];
    public ushort[][] FreiPlatz2 { get; private set; } = [];

    /// <summary>
    /// Nicht jedes Hindernis gilt für jeden. Drei Karten: 0 für alles mit Anhänger, 1 für Geräte, 2 für Portalhubwagen im eigenen Lager.
    /// Die Reihen eines Portalhubwagen-Lagers fehlen in Karte 2, öffentliche Straßen fehlen nur in Karte 0.
    /// </summary>
    public const int Karten = 3, NurStrasse = 1, NurPortal = 4;
    public static int Karte(int klasse, bool imFeld) => klasse == Fahrzeugart.Gespann ? 0 : klasse == Fahrzeugart.KlassePortal && imFeld ? 2 : 1;
    private static ushort[][] Leer(int n) { var a = new ushort[Karten][]; for (int k = 0; k < Karten; k++) a[k] = new ushort[n]; return a; }
    private static ushort[][] Kopie(ushort[][] a) => Array.ConvertAll(a, x => (ushort[])x.Clone());
    /// <summary>Zusammenhängende Gebiete auf den Feldern von 2 m, einmal für Lkw und einmal für die breiteren Reach Stacker. Von einem zum anderen führt kein Weg.</summary>
    public ushort[][] Gebiete { get; private set; } = [];

    /// <summary>Aufschlag in Prozent je Quadratmeter und Fahrtrichtung in Achteln. Hier steckt „rechts fahren“.</summary>
    public byte[] Aufschlag { get; private set; } = [];
    public bool[] Langsam { get; private set; } = [];
    /// <summary>Welche Plätze eine Zelle berührt: 0 keinen, sonst eine Nummer in der Liste.</summary>
    private ushort[] _belegt = [];
    private List<Menge> _belegung = [new Menge()];

    // Rechtecke in der Nähe, je Kachel von 16 m, zum genauen Nachmessen
    private const int Kachel = 16_000;
    private int _kachelSpalten;
    private List<(Rechteck R, int Platz)>[] _nah = [];

    /// <summary>So viel näher als an ein Hindernis darf niemand an einen Halteplatz: Dort steht vielleicht gleich jemand.</summary>
    public const int PlatzLuft = 1000;

    public Halteplatz Platz(int nr) => Plaetze[nr]!;
    public Bauwerk? Werk(int nr) { foreach (var w in Werke) if (w.Nummer == nr) return w; return null; }

    public int ZelleBei(int x, int y) => (y + Rand) / Zelle * Spalten + (x + Rand) / Zelle;
    public bool Drin(int x, int y) => x > -Rand && y > -Rand && x < Breite + Rand && y < Hoehe + Rand;

    public void Belege(int zelle, ref Menge m) { if (_belegt[zelle] is not 0 and var b) m.Vereinige(_belegung[b]); }

    /// <summary>Stehen in der Nähe überhaupt Plätze?</summary>
    public bool PlaetzeNah(int x, int y)
    {
        foreach (var (_, p) in _nah[KachelBei(x, y)]) if (p >= 0) return true;
        return false;
    }

    private int KachelBei(int x, int y) => (y + Rand) / Kachel * _kachelSpalten + (x + Rand) / Kachel;

    /// <summary>Ist auf mindestens so viel Abstand alles frei? Genau gerechnet, für knappe Fälle.</summary>
    /// <param name="ohne">Halteplätze, die nicht zählen.</param>
    /// <param name="dicht">Halteplätze, an die man so nah heran darf wie an ein Hindernis.</param>
    public bool Genau(int karte, int x, int y, int noetig, bool plaetze, in Menge ohne, in Menge dicht)
    {
        foreach (var (r, p) in _nah[KachelBei(x, y)])
            if (p < 0) { if ((r.Durch >> karte & 1) == 0 && r.Abstand(x, y) < noetig) return false; }
            else if (plaetze && !ohne.Hat(p) && r.Abstand(x, y) < noetig + (dicht.Hat(p) ? 0 : PlatzLuft)) return false;
        return true;
    }

    // ---------------------------------------------------------------- Aufbau

    public static Flaeche Neu(string name, int breite, int hoehe, IEnumerable<Bauwerk> werke, ILaeufer l)
    {
        var f = new Flaeche { Name = name, Breite = breite, Hoehe = hoehe, Spalten = (breite + 2 * Rand + 1999) / 2000 * 4, Zeilen = (hoehe + 2 * Rand + 1999) / 2000 * 4 };
        f.Werke.AddRange(werke);
        int n = f.Spalten * f.Zeilen;
        f.Frei = Leer(n);
        f.FreiPlatz = Leer(n);
        f.Frei2 = Leer(n / 16);
        f.FreiPlatz2 = Leer(n / 16);
        f.Aufschlag = new byte[n / 4 * 8];
        f.Langsam = new bool[n / 4];
        f._belegt = new ushort[n];
        f.Ordne();
        foreach (var w in f.Werke) f.Eintragen(w);
        f.Miss(0, 0, f.Spalten - 1, f.Zeilen - 1, l);
        f.Teile(l);
        return f;
    }

    /// <summary>Eine neue Fassung mit einem Bauwerk mehr und einem weniger. Neu gemessen wird nur ringsum.</summary>
    public Flaeche Mit(Bauwerk? dazu, Bauwerk? weg, ILaeufer l)
    {
        var f = new Flaeche
        {
            Name = Name, Breite = Breite, Hoehe = Hoehe, Spalten = Spalten, Zeilen = Zeilen, Frei = Kopie(Frei), FreiPlatz = Kopie(FreiPlatz),
            Frei2 = Kopie(Frei2), FreiPlatz2 = Kopie(FreiPlatz2), Aufschlag = (byte[])Aufschlag.Clone(), Langsam = (bool[])Langsam.Clone(),
            _belegt = (ushort[])_belegt.Clone(), _belegung = [.. _belegung],
        };
        foreach (var w in Werke) if (w != weg) f.Werke.Add(w);
        if (dazu != null) f.Werke.Add(dazu);
        f.Ordne();
        if (_belegung.Count > 4000)
        {
            // Nach vielen Umbauten einmal aufräumen
            f._belegung = [new Menge()];
            Array.Clear(f._belegt);
            foreach (var w in f.Werke) if (w != dazu) f.Belegen(w);
        }
        else if (weg != null) foreach (var p in weg.Plaetze) f.Austragen(p);
        if (dazu != null) f.Eintragen(dazu);
        foreach (var w in new[] { dazu, weg })
        {
            if (w == null) continue;
            var (x0, y0, x1, y1) = Kasten(w);
            f.Miss(f.Spalte(x0 - Weit), f.Zeile(y0 - Weit), f.Spalte(x1 + Weit), f.Zeile(y1 + Weit), l);
        }
        f.Teile(l);
        return f;
    }

    /// <summary>Was das Bauwerk belegt, als Rechteck längs der Achsen.</summary>
    public static (int X0, int Y0, int X1, int Y1) Kasten(Bauwerk w)
    {
        int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
        void Nimm(in Rechteck r)
        {
            var (hx, hy) = r.Halb();
            (x0, y0, x1, y1) = (Math.Min(x0, r.X - hx), Math.Min(y0, r.Y - hy), Math.Max(x1, r.X + hx), Math.Max(y1, r.Y + hy));
        }
        foreach (var r in w.Fest) Nimm(r);
        foreach (var r in w.Umrisse) Nimm(r);
        foreach (var p in w.Plaetze) Nimm(p.Umriss());
        return (x0, y0, x1, y1);
    }

    private int Spalte(int x) => Math.Clamp((int)(((long)x + Rand) / Zelle), 0, Spalten - 1);
    private int Zeile(int y) => Math.Clamp((int)(((long)y + Rand) / Zelle), 0, Zeilen - 1);

    private void Ordne()
    {
        foreach (var w in Werke) foreach (var p in w.Plaetze) Plaetze[p.Nummer] = p;
        foreach (var p in Plaetze) if (p != null) Alle.Add(p);
        _kachelSpalten = Spalten * Zelle / Kachel + 1;
        _nah = new List<(Rechteck, int)>[_kachelSpalten * (Zeilen * Zelle / Kachel + 1)];
        for (int i = 0; i < _nah.Length; i++) _nah[i] = [];
        foreach (var w in Werke)
        {
            foreach (var r in w.Fest) Kacheln(r, -1);
            foreach (var p in w.Plaetze) if (p.Art is not (Platzart.Stapler or Platzart.Ausfahrt or Platzart.Ueber)) Kacheln(p.Umriss(), p.Nummer);
        }
        void Kacheln(in Rechteck r, int platz)
        {
            var (hx, hy) = r.Halb();
            int weit = Weit + (platz >= 0 ? PlatzLuft : 0);
            long rand = Rand, breit = (long)Spalten * Zelle - 1, hoch = (long)Zeilen * Zelle - 1;
            int s0 = (int)(Math.Clamp((long)r.X - hx - weit + rand, 0, breit) / Kachel), s1 = (int)(Math.Clamp((long)r.X + hx + weit + rand, 0, breit) / Kachel);
            int z0 = (int)(Math.Clamp((long)r.Y - hy - weit + rand, 0, hoch) / Kachel), z1 = (int)(Math.Clamp((long)r.Y + hy + weit + rand, 0, hoch) / Kachel);
            for (int z = z0; z <= z1; z++)
                for (int s = s0; s <= s1; s++)
                    if (r.Abstand(s * Kachel + Kachel / 2 - Rand, z * Kachel + Kachel / 2 - Rand) < weit + Kachel * 3 / 4) _nah[z * _kachelSpalten + s].Add((r, platz));
        }
    }

    private void Eintragen(Bauwerk w)
    {
        // Welche Plätze eines Bauwerks sich überdecken, hängt nur von ihm ab. Verschiedene Bauwerke überdecken sich nie.
        var zellen = new List<int>();
        var je = new Dictionary<int, Menge>();
        foreach (var p in w.Plaetze)
        {
            if (p.Art == Platzart.Ausfahrt) continue;
            Ruhezellen(p, zellen);
            foreach (int c in zellen)
            {
                je.TryGetValue(c, out var m);
                p.Konflikt.Vereinige(m);
                m.Setze(p.Nummer);
                je[c] = m;
            }
        }
        foreach (var p in w.Plaetze)
            foreach (var q in w.Plaetze)
                if (p.Konflikt.Hat(q.Nummer)) q.Konflikt.Setze(p.Nummer);
        foreach (var p in w.Plaetze)
        {
            p.Konflikt.Loesche(p.Nummer);
            if (p.Partner < 0 || p.Art != Platzart.Lager) continue;
            foreach (var q in w.Plaetze)
                if (p != q && q.Art == Platzart.Lager && (Nr(p.Partner).Konflikt.Hat(q.Nummer) || Nr(q.Partner).Konflikt.Hat(p.Nummer))) p.Stoert.Setze(q.Nummer);
        }
        Belegen(w);
        Halteplatz Nr(int nr) { foreach (var p in w.Plaetze) if (p.Nummer == nr) return p; throw new InvalidOperationException(); }
    }

    private void Belegen(Bauwerk w)
    {
        var zellen = new List<int>();
        foreach (var p in w.Plaetze)
        {
            if (p.Art == Platzart.Ausfahrt) continue;
            Ruhezellen(p, zellen);
            foreach (int c in zellen)
            {
                var m = _belegung[_belegt[c]];
                m.Setze(p.Nummer);
                _belegt[c] = Belegnummer(m);
            }
        }
    }

    private void Austragen(Halteplatz p)
    {
        if (p.Art == Platzart.Ausfahrt) return;
        var zellen = new List<int>();
        Ruhezellen(p, zellen);
        foreach (int c in zellen)
        {
            var m = _belegung[_belegt[c]];
            m.Loesche(p.Nummer);
            _belegt[c] = Belegnummer(m);
        }
    }

    private int _zuletzt;
    private ushort Belegnummer(in Menge m)
    {
        if (m.Leer) return 0;
        if (Gleich(_belegung[_zuletzt], m)) return (ushort)_zuletzt;
        for (int i = 0; i < _belegung.Count; i++) if (Gleich(_belegung[i], m)) { _zuletzt = i; return (ushort)i; }
        if (_belegung.Count >= ushort.MaxValue) throw new InvalidOperationException("Zu viele Belegungen");
        _belegung.Add(m);
        return (ushort)(_zuletzt = _belegung.Count - 1);
    }

    internal static bool Gleich(in Menge a, in Menge b)
    {
        for (int i = 0; i < Menge.Groesse; i += 64) if (a.Teil(i >> 6) != b.Teil(i >> 6)) return false;
        return true;
    }

    private void Ruhezellen(Halteplatz p, List<int> zellen)
    {
        zellen.Clear();
        foreach (var a in Fahrzeugart.Alle) if (p.Nimmt(a.Nummer)) Raster(a, p.Lage(a), Weg.Rand, zellen);
        Einmal(zellen);
    }

    /// <summary>Aufsteigend ordnen, jede Zelle einmal.</summary>
    public static void Einmal(List<int> liste)
    {
        liste.Sort();
        int n = 0;
        for (int i = 0; i < liste.Count; i++) if (i == 0 || liste[i] != liste[i - 1]) liste[n++] = liste[i];
        liste.RemoveRange(n, liste.Count - n);
    }

    // ---------------------------------------------------------------- Gebiete

    /// <summary>So viel Luft braucht die Mitte eines Fahrzeugs mindestens.</summary>
    public static int Mindestens(int klasse) => klasse == Fahrzeugart.KlasseStapler ? 2700 : klasse == Fahrzeugart.KlassePortal ? 2400 : 2000;

    private void Teile(ILaeufer l)
    {
        Gebiete = new ushort[Fahrzeugart.Klassen][];
        l.Alle(Fahrzeugart.Klassen, (i, _) =>
        {
            var (frei, luft) = (Frei2[Karte(i, false)], Mindestens(i));
            int s2 = Spalten / 4;
            var g = new ushort[frei.Length];
            var offen = new Stack<int>();
            ushort nr = 0;
            for (int a = 0; a < g.Length; a++)
            {
                if (g[a] != 0 || frei[a] < luft) continue;
                g[a] = ++nr;
                offen.Push(a);
                while (offen.TryPop(out int c))
                {
                    int s = c % s2;
                    for (int dz = -1; dz <= 1; dz++)
                        for (int ds = -1; ds <= 1; ds++)
                        {
                            int d = c + dz * s2 + ds;
                            if (d < 0 || d >= g.Length || s + ds < 0 || s + ds >= s2 || g[d] != 0 || frei[d] < luft) continue;
                            g[d] = nr;
                            offen.Push(d);
                        }
                }
            }
            Gebiete[i] = g;
        });
    }

    /// <summary>Liegen zwei Punkte im selben Gebiet? Falsch heißt sicher: Da kommt niemand hin.</summary>
    public bool Verbunden(int klasse, int x0, int y0, int x1, int y1)
    {
        var g = Gebiete[klasse];
        int a = g[(y0 + Rand) / 2000 * (Spalten / 4) + (x0 + Rand) / 2000], b = g[(y1 + Rand) / 2000 * (Spalten / 4) + (x1 + Rand) / 2000];
        return a == 0 || b == 0 || a == b;
    }

    // ---------------------------------------------------------------- Messen

    private void Miss(int s0, int z0, int s1, int z1, ILaeufer l)
    {
        const int Streifen = 32;
        l.Alle((z1 / 4 - z0 / 4) / (Streifen / 4) + 1, (i, _) =>
        {
            int ab = z0 / 4 * 4 + i * Streifen, bis = Math.Min(z1 / 4 * 4 + 3, ab + Streifen - 1);
            for (int z = ab; z <= bis; z++)
                for (int s = s0 / 4 * 4; s <= (s1 / 4 * 4 + 3); s++)
                {
                    int x = s * Zelle + Zelle / 2 - Rand, y = z * Zelle + Zelle / 2 - Rand, f0 = Weit, f1 = Weit, f2 = Weit, platz = Weit;
                    foreach (var (r, p) in _nah[KachelBei(x, y)])
                        {
                        int d = r.Abstand(x, y);
                        if (p >= 0) { platz = Math.Min(platz, d - PlatzLuft); continue; }
                        if ((r.Durch & 1) == 0) f0 = Math.Min(f0, d);
                        if ((r.Durch & 2) == 0) f1 = Math.Min(f1, d);
                        if ((r.Durch & 4) == 0) f2 = Math.Min(f2, d);
                    }
                    int c = z * Spalten + s;
                    (Frei[0][c], Frei[1][c], Frei[2][c]) = ((ushort)f0, (ushort)f1, (ushort)f2);
                    platz = Math.Max(0, platz);
                    (FreiPlatz[0][c], FreiPlatz[1][c], FreiPlatz[2][c]) = ((ushort)Math.Min(f0, platz), (ushort)Math.Min(f1, platz), (ushort)Math.Min(f2, platz));
                }
            for (int z = ab / 4; z <= bis / 4; z++)
                for (int s = s0 / 4; s <= s1 / 4; s++)
                    for (int karte = 0; karte < Karten; karte++)
                {
                    int a = 0, b = 0;
                    for (int k = 0; k < 16; k++)
                    {
                        int c = (z * 4 + (k >> 2)) * Spalten + s * 4 + (k & 3);
                        a = Math.Max(a, Frei[karte][c]);
                        b = Math.Max(b, FreiPlatz[karte][c]);
                    }
                    Frei2[karte][z * (Spalten / 4) + s] = (ushort)a;
                    FreiPlatz2[karte][z * (Spalten / 4) + s] = (ushort)b;
                }
        });
        // Der Aufschlag schaut bis zu 20 m weit nach den Seiten
        int gs0 = Math.Max(0, s0 / 2 - 21), gs1 = Math.Min(GrobSpalten - 1, s1 / 2 + 21), gz0 = Math.Max(0, z0 / 2 - 21), gz1 = Math.Min(GrobZeilen - 1, z1 / 2 + 21);
        l.Alle((gz1 - gz0) / 8 + 1, (i, _) => { for (int z = gz0 + i * 8; z <= Math.Min(gz1, gz0 + i * 8 + 7); z++) Aufschlaege(z, gs0, gs1); });
    }

    public static readonly (int X, int Y)[] Achtel = [(1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1), (0, -1), (1, -1)];

    /// <summary>
    /// Die unsichtbaren Vorzugsrichtungen aus Auftrag B. Aus jeder Zelle wird nach rechts und links gemessen, wie weit es bis zum nächsten Hindernis ist.
    /// Wer den Platz rechts von sich leer lässt, zahlt dafür. So ordnet sich Gegenverkehr in jeder Lücke von selbst rechts ein.
    /// </summary>
    private void Aufschlaege(int z, int s0, int s1)
    {
        int gs = GrobSpalten, gz = GrobZeilen;
        Span<int> strahl = stackalloc int[8];
        for (int s = s0; s <= s1; s++)
        {
            int g = z * gs + s, frei = Grob(s, z);
            if (frei < 500) { Aufschlag.AsSpan(g * 8, 8).Clear(); Langsam[g] = false; continue; }
            int x = s * 1000 + 500 - Rand, y = z * 1000 + 500 - Rand;
            // Zur Seite: in eine fremde Gasse hinein zahlt man, über einen Platz erst recht
            bool gasse = false, nah = false, auf = false;
            foreach (var (r, p) in _nah[KachelBei(x, y)])
            {
                if (p < 0) continue;
                int d = r.Abstand(x, y);
                nah |= d < 4500;
                auf |= d < 500;
            }
            foreach (var w in Werke) foreach (var r in w.Gassen) gasse |= r.Abstand(x, y) == 0;
            Langsam[g] = nah || gasse || frei < 4000;
            int grund = (auf || gasse ? 200 : 0) + (frei < 3000 ? 25 : 0);
            for (int r = 0; r < 8; r++) strahl[r] = Strahl(s, z, r);
            for (int r = 0; r < 8; r++)
            {
                int rechts = strahl[(r + 6) & 7], links = strahl[(r + 2) & 7];
                int falsch = rechts >= 20_000 && links >= 20_000 ? 0 : Math.Clamp((rechts + 4000 - links) / 100, 0, 100);
                if (rechts >= 20_000 && links < 20_000) falsch = Math.Max(falsch, 60);
                Aufschlag[g * 8 + r] = (byte)Math.Min(250, grund + falsch);
            }
        }

        int Grob(int s, int z) => Frei[0][2 * z * Spalten + 2 * s];
        int Strahl(int s, int z, int richtung)
        {
            var (dx, dy) = Achtel[richtung];
            int schritt = dx != 0 && dy != 0 ? 1414 : 1000, weit = 0;
            while (weit < 20_000)
            {
                s += dx;
                z += dy;
                if (s < 0 || z < 0 || s >= gs || z >= gz) return weit;
                int f = Grob(s, z);
                if (f < 400) return weit;
                weit += schritt;
            }
            return 20_000;
        }
    }

    // ---------------------------------------------------------------- Zellen unter einem Fahrzeug

    /// <summary>Alle Zellen, die das Fahrzeug an dieser Stelle berührt, ringsum mit etwas Rand. Zellen können doppelt vorkommen.</summary>
    public void Raster(Fahrzeugart art, in Lage l, int rand, List<int> ziel)
    {
        foreach (var t in art.Teile)
        {
            int w = t.Anhaenger ? l.Hinten : l.Richtung, m = (t.Vorn + t.Hinten) / 2;
            Raster(l.X + Zahl.Mal(m, Zahl.Cos(w)), l.Y + Zahl.Mal(m, Zahl.Sin(w)), w, (t.Vorn - t.Hinten) / 2 + rand, t.Halb + rand, ziel);
        }
    }

    public void Raster(int cx, int cy, int w, int hl, int hb, List<int> ziel)
    {
        long c = Zahl.Cos(w), s = Zahl.Sin(w), ac = Math.Abs(c), sn = Math.Abs(s);
        int bx = (int)((hl * ac + hb * sn) >> Zahl.Bits) + 1, by = (int)((hl * sn + hb * ac) >> Zahl.Bits) + 1;
        int e = (int)((ac + sn) * (Zelle / 2) >> Zahl.Bits) + 1;
        int s0 = Math.Max(0, (cx - bx + Rand) / Zelle), s1 = Math.Min(Spalten - 1, (cx + bx + Rand) / Zelle);
        int z0 = Math.Max(0, (cy - by + Rand) / Zelle), z1 = Math.Min(Zeilen - 1, (cy + by + Rand) / Zelle);
        // Je Zeile gleich ausrechnen, von welcher bis zu welcher Spalte das Rechteck reicht
        long u1 = -((long)(hl + e) << Zahl.Bits), g1 = (hl + e + 1L << Zahl.Bits) - 1, u2 = -((long)(hb + e) << Zahl.Bits), g2 = (hb + e + 1L << Zahl.Bits) - 1;
        for (int z = z0; z <= z1; z++)
        {
            long dy = z * Zelle + Zelle / 2 - Rand - cy, von = s0 * Zelle + Zelle / 2 - Rand - cx, bis = s1 * Zelle + Zelle / 2 - Rand - cx;
            Enger(c, dy * s, u1, g1, ref von, ref bis);
            Enger(-s, dy * c, u2, g2, ref von, ref bis);
            if (von > bis) continue;
            int q0 = (int)((von + cx + Rand - Zelle / 2 + Zelle - 1) / Zelle), q1 = (int)((bis + cx + Rand - Zelle / 2) / Zelle);
            for (int q = q0; q <= q1; q++) ziel.Add(z * Spalten + q);
        }
    }

    /// <summary>Engt x so ein, dass a · x + b zwischen u und g liegt.</summary>
    private static void Enger(long a, long b, long u, long g, ref long von, ref long bis)
    {
        if (a == 0) { if (b < u || b > g) bis = von - 1; return; }
        if (a < 0) (a, b, u, g) = (-a, -b, -g, -u);
        von = Math.Max(von, Auf(u - b, a));
        bis = Math.Min(bis, -Auf(b - g, a));

        static long Auf(long x, long y) => x >= 0 ? (x + y - 1) / y : -(-x / y);
    }
}
