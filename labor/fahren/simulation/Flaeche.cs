using System;
using System.Collections.Generic;

namespace Portsim.Fahrversuch;

/// <summary>Ein gedrehtes Rechteck: Mitte, Richtung, halbe Länge, halbe Breite.</summary>
public readonly record struct Rechteck(int X, int Y, int Winkel, int HalbLang, int HalbBreit, string Was)
{
    public static Rechteck Von(int x0, int y0, int x1, int y1, string was) => new((x0 + x1) / 2, (y0 + y1) / 2, 0, (x1 - x0) / 2, (y1 - y0) / 2, was);

    public int Abstand(int px, int py)
    {
        long dx = px - X, dy = py - Y, c = Zahl.Cos(Winkel), s = Zahl.Sin(Winkel);
        long a = Math.Abs((dx * c + dy * s) >> Zahl.Bits) - HalbLang, b = Math.Abs((dy * c - dx * s) >> Zahl.Bits) - HalbBreit;
        if (a <= 0 && b <= 0) return 0;
        if (a <= 0) return (int)b;
        if (b <= 0) return (int)a;
        return (int)Zahl.Wurzel(a * a + b * b);
    }
}

public enum Platzart { Kran, Kranschlange, Lager, Stapler, Stellplatz, Staplerheim, Einfahrt, Ausfahrt }

/// <summary>Ein Ort, an dem ein Fahrzeug stehen darf, solange es will. Punkt und Richtung gelten für die Mitte der Ladung.</summary>
public sealed class Halteplatz
{
    public required int Nummer { get; init; }
    public required Platzart Art { get; init; }
    public required int X { get; init; }
    public required int Y { get; init; }
    public required int Winkel { get; init; }
    /// <summary>Kran oder Lager, zu dem der Platz gehört.</summary>
    public int Gehoert { get; init; } = -1;
    /// <summary>Beim Lagerplatz der Platz des Reach Stackers davor und umgekehrt.</summary>
    public int Partner { get; internal set; } = -1;
    /// <summary>Plätze, die nicht zugleich besetzt sein können, weil sie sich überdecken.</summary>
    public Menge Konflikt;
    /// <summary>Lagerplätze, die dem Reach Stacker hier im Weg wären oder denen er im Weg wäre.</summary>
    public Menge Stoert;

    public bool Nimmt(int art) => Art switch
    {
        Platzart.Kran or Platzart.Kranschlange => art == Fahrzeugart.Zug,
        Platzart.Lager or Platzart.Stellplatz => art != Fahrzeugart.Stapler,
        Platzart.Stapler or Platzart.Staplerheim => art == Fahrzeugart.Stapler,
        Platzart.Einfahrt => art != Fahrzeugart.Stapler,
        _ => true,
    };

    public Lage Lage(Fahrzeugart a) => new(X + Zahl.Mal(a.VorLadung, Zahl.Cos(Winkel)), Y + Zahl.Mal(a.VorLadung, Zahl.Sin(Winkel)), Winkel & 65535, Winkel & 65535);
}

/// <summary>Eine gepflasterte Fläche mit allem, was fest darauf steht. Straßen oder Fahrwege kennt sie nicht.</summary>
public sealed class Flaeche
{
    public const int Zelle = 500, Rand = 45_000;

    public string Name { get; }
    public int Breite { get; }
    public int Hoehe { get; }
    /// <summary>Zellen von je 0,5 m.</summary>
    public int Spalten { get; }
    public int Zeilen { get; }
    public List<Rechteck> Hindernisse { get; } = [];
    /// <summary>Nur zum Zeichnen: Umrisse der Lager und Straßen nach draußen.</summary>
    public List<Rechteck> Umrisse { get; } = [];
    public List<Halteplatz> Plaetze { get; } = [];
    /// <summary>Arbeitsplätze der Reach Stacker je Lager und alle zusammen, dazu ihre Stammplätze.</summary>
    public List<Menge> Gassen { get; } = [];
    public Menge AlleGassen, Heime;
    public int Krane { get; private set; }
    public int Lager { get; private set; }

    /// <summary>Millimeter bis zum nächsten festen Hindernis, je Zelle, vom Mittelpunkt aus.</summary>
    public int[] Frei { get; private set; } = [];
    /// <summary>Raster von 1 m für die Wegsuche.</summary>
    public int GrobSpalten => Spalten / 2;
    public int GrobZeilen => Zeilen / 2;
    /// <summary>Aufschlag in Prozent je grobe Zelle und je Fahrtrichtung in Achteln. Hier steckt „rechts fahren“.</summary>
    public byte[] Aufschlag { get; private set; } = [];
    /// <summary>Hier gilt langsam: Gassen, Krane, Stellplätze.</summary>
    public bool[] Langsam { get; private set; } = [];
    /// <summary>
    /// Je Zelle die sechs nächsten Halteplätze mit Abstand. Wer unterwegs ist, fährt um alle Plätze herum,
    /// auch um leere: Dann ist es egal, ob später jemand darauf steht. Nur der eigene Start und das eigene Ziel zählen nicht.
    /// </summary>
    private const int Nahe = 6;
    private short[] _nah = [], _wer = [];

    /// <summary>Ist ein fremder Halteplatz näher als erlaubt?</summary>
    public bool PlatzNah(int x, int y, int naeher, in Menge ohne, int dicht1, int dicht2)
    {
        int ab = ZelleBei(x, y) * Nahe;
        for (int i = ab; i < ab + Nahe; i++)
        {
            int w = _wer[i], d = _nah[i];
            if (w < 0 || d > naeher + 360) return false;
            if (ohne.Hat(w)) continue;
            if (w == dicht1 || w == dicht2)
            {
                if (_umrisse[w].Abstand(x, y) < naeher - 600) return true;
                continue;
            }
            // Knapp? Dann genau nachmessen statt mit der Zellmitte
            if (d < naeher - 360 || _umrisse[w].Abstand(x, y) < naeher) return true;
        }
        return false;
    }
    private Rechteck[] _umrisse = [];

    /// <summary>Welcher Platz ist hier so nah, dass man ihn beim Darüberfahren berührt? -1 heißt keiner.</summary>
    public int PlatzBei(int zelle, int naeher)
    {
        // Arbeitsplätze der Reach Stacker nur, wenn sonst nichts da ist: Sie liegen in den Gassen und zählen für die, die dort zu tun haben, nicht
        int gefunden = -1;
        for (int i = zelle * Nahe; i < (zelle + 1) * Nahe && _nah[i] < naeher; i++)
        {
            if (Plaetze[_wer[i]].Art != Platzart.Stapler) return _wer[i];
            if (gefunden < 0) gefunden = _wer[i];
        }
        return gefunden;
    }

    /// <summary>Welche Plätze liegen auf der Zelle? Verweis in Zellplaetze, -1 heißt keiner.</summary>
    private int[] _platzkopf = [];
    private readonly List<(int Platz, int Weiter)> _platzkette = [];

    private Flaeche(string name, int breite, int hoehe)
    {
        (Name, Breite, Hoehe) = (name, breite, hoehe);
        Spalten = (breite + 2 * Rand) / Zelle;
        Zeilen = (hoehe + 2 * Rand) / Zelle;
    }

    public int ZelleBei(int x, int y) => (y + Rand) / Zelle * Spalten + (x + Rand) / Zelle;
    public bool Drin(int x, int y) => x > -Rand && y > -Rand && x < Breite + Rand && y < Hoehe + Rand;

    public void Belege(int zelle, ref Menge m)
    {
        for (int k = _platzkopf[zelle]; k >= 0; k = _platzkette[k].Weiter) m.Setze(_platzkette[k].Platz);
    }

    // ---------------------------------------------------------------- Bauen

    private Halteplatz Platz(Platzart art, int x, int y, int winkel, int gehoert = -1)
    {
        var p = new Halteplatz { Nummer = Plaetze.Count, Art = art, X = x, Y = y, Winkel = winkel & 65535, Gehoert = gehoert };
        Plaetze.Add(p);
        return p;
    }

    private static int Grad(int g) => (int)Zahl.Rund((long)g * Zahl.Voll, 360) & 65535;

    /// <summary>
    /// Ein Containerlager als Rechteck in beliebigem Winkel. Von unten nach oben wechseln sich Stapel und Gassen ab.
    /// In jeder Gasse wird an beiden Seiten umgeladen, das Lager liegt immer rechts vom Lkw.
    /// </summary>
    private void NeuesLager(int cx, int cy, int grad, int laenge, int[] stapelbreiten, int gasse, int[] plaetze)
    {
        int w = Grad(grad), nr = Lager++, gesamt = gasse * (stapelbreiten.Length - 1);
        foreach (int b in stapelbreiten) gesamt += b;
        (int X, int Y) Welt(int u, int v) => (cx + Zahl.Mal(u, Zahl.Cos(w)) - Zahl.Mal(v, Zahl.Sin(w)), cy + Zahl.Mal(u, Zahl.Sin(w)) + Zahl.Mal(v, Zahl.Cos(w)));
        Umrisse.Add(new Rechteck(cx, cy, w, laenge / 2, gesamt / 2, "Lager"));
        int unterkante = -gesamt / 2;
        for (int i = 0; i < stapelbreiten.Length; i++)
        {
            var (sx, sy) = Welt(0, unterkante + stapelbreiten[i] / 2);
            Hindernisse.Add(new Rechteck(sx, sy, w, laenge / 2 - 3000, stapelbreiten[i] / 2, "Stapel"));
            unterkante += stapelbreiten[i];
            if (i == stapelbreiten.Length - 1) break;
            const int spur = 1200 + 1275, stapler = spur + 1275 + 1200 + 4500;
            foreach (int u in plaetze) Paar(Welt(u, unterkante + spur), w, Welt(u, unterkante + stapler), w - Zahl.Viertel, nr);
            foreach (int u in plaetze) Paar(Welt(-u, unterkante + gasse - spur), w + Zahl.Halb, Welt(-u, unterkante + gasse - stapler), w + Zahl.Viertel, nr);
            unterkante += gasse;
        }
    }

    private void Paar((int X, int Y) lkw, int wl, (int X, int Y) stapler, int ws, int lager)
    {
        var a = Platz(Platzart.Lager, lkw.X, lkw.Y, wl, lager);
        var b = Platz(Platzart.Stapler, stapler.X, stapler.Y, ws, lager);
        a.Partner = b.Nummer;
        b.Partner = a.Nummer;
    }

    private void NeuerKran(int x, int kai, int[] uebergaben, (int Dx, int Y)[] schlange)
    {
        int nr = Krane++;
        Hindernisse.Add(Rechteck.Von(x - 7000, kai - 16000, x + 7000, kai - 2000, "Kran"));
        foreach (int y in uebergaben) Platz(Platzart.Kran, x, y, 0, nr);
        foreach (var (dx, y) in schlange) Platz(Platzart.Kranschlange, x + dx, y, 0, nr);
    }

    /// <summary>Alles außerhalb der Fläche ist gesperrt, nur die Zufahrten nicht.</summary>
    private void Einzaeunen(int[] westen, int[] osten)
    {
        const int weit = Rand + 5000, halb = 7000;
        Hindernisse.Add(Rechteck.Von(-weit, -weit, Breite + weit, 0, "Zaun"));
        Hindernisse.Add(Rechteck.Von(-weit, Hoehe, Breite + weit, Hoehe + weit, "Wasser"));
        Seite(westen, -weit, 0);
        Seite(osten, Breite, Breite + weit);
        void Seite(int[] tore, int x0, int x1)
        {
            int y = 0;
            foreach (int t in tore)
            {
                Hindernisse.Add(Rechteck.Von(x0, y, x1, t - halb, "Zaun"));
                Umrisse.Add(Rechteck.Von(x0, t - halb, x1, t + halb, "Straße"));
                y = t + halb;
            }
            Hindernisse.Add(Rechteck.Von(x0, y, x1, Hoehe, "Zaun"));
        }
        // Rechtsverkehr: hinein auf der rechten Spur
        foreach (int t in westen)
        {
            Platz(Platzart.Einfahrt, -13500, t - 3200, 0);
            Platz(Platzart.Ausfahrt, -12500, t + 3200, Zahl.Halb);
        }
        foreach (int t in osten)
        {
            Platz(Platzart.Einfahrt, Breite + 13500, t + 3200, Zahl.Halb);
            Platz(Platzart.Ausfahrt, Breite + 12500, t - 3200, 0);
        }
    }

    /// <summary>400 × 300 m, sechs Lager, drei Krane, ein Parkplatz, zwei Zufahrten. Ein Lager steht schräg.</summary>
    public static Flaeche Normal()
    {
        var f = new Flaeche("normal", 400_000, 300_000);
        int[] plaetze = [-32_000, 0, 32_000];
        foreach (int y in new[] { 100_000, 198_000 })
            foreach (int x in new[] { 74_000, 200_000, 326_000 })
                if (y > 150_000 || x < 300_000) f.NeuesLager(x, y, 0, 108_000, [7000, 8000, 7000], 27_000, plaetze);
        f.NeuesLager(322_000, 100_000, 12, 92_000, [8000, 8000], 27_000, [-24_000, 5_000]);
        foreach (int x in new[] { 90_000, 200_000, 310_000 })
            f.NeuerKran(x, 300_000, [281_000, 276_500], [(-50_000, 268_000), (-50_000, 263_500), (-50_000, 259_000), (-50_000, 254_500)]);
        // Drei Reihen zu 19 mit Durchfahrten dazwischen
        for (int i = 0; i < 57; i++) f.Platz(Platzart.Stellplatz, 34_000 + i * 5000 + i / 19 * 18_000, 30_000, Grad(60));
        // Reach Stacker stehen längs am Rand, mit genug Lücke zum Ein- und Ausfahren
        foreach (int y in new[] { 42_000, 66_000, 90_000, 114_000, 186_000, 210_000, 234_000, 258_000 }) f.Platz(Platzart.Staplerheim, 5000, y, -Zahl.Viertel);
        foreach (int y in new[] { 80_000, 104_000, 128_000, 152_000, 176_000, 200_000, 224_000, 248_000 }) f.Platz(Platzart.Staplerheim, 395_000, y, Zahl.Viertel);
        f.Einzaeunen([149_000], [50_000]);
        f.Fertig();
        return f;
    }

    /// <summary>
    /// 220 × 150 m, absichtlich schlecht gebaut: Gassen, in denen ein arbeitender Reach Stacker alles versperrt, 5,5 m zwischen den Lagern,
    /// eine Gasse mit zugebautem Ende, der Parkplatz direkt vor der einzigen Zufahrt.
    /// </summary>
    public static Flaeche Eng()
    {
        var f = new Flaeche("eng", 220_000, 150_000);
        int[] plaetze = [-14_000, 14_000];
        f.NeuesLager(56_000, 97_500, 0, 76_000, [6000, 9000], 20_000, plaetze);
        f.NeuesLager(149_000, 97_500, 0, 76_000, [6000, 9000], 20_000, plaetze);
        f.NeuesLager(56_000, 57_000, 0, 76_000, [9000, 6000], 20_000, plaetze);
        f.NeuesLager(149_000, 57_000, 0, 76_000, [9000, 6000], 20_000, plaetze);
        f.Hindernisse.Add(Rechteck.Von(188_000, 44_000, 206_000, 70_000, "Halle"));
        foreach (int x in new[] { 70_000, 150_000 }) f.NeuerKran(x, 150_000, [131_000], [(-34_000, 126_500)]);
        for (int i = 0; i < 20; i++) f.Platz(Platzart.Stellplatz, 36_000 + i * 5200, 17_500, Grad(60));
        for (int i = 0; i < 6; i++) f.Platz(Platzart.Staplerheim, 158_000 + i * 7500, 12_000, -Zahl.Viertel);
        f.Einzaeunen([], [33_000]);
        f.Fertig();
        return f;
    }

    // ---------------------------------------------------------------- Raster

    private void Fertig()
    {
        if (Plaetze.Count > Menge.Groesse) throw new InvalidOperationException("Zu viele Halteplätze");
        Frei = new int[Spalten * Zeilen];
        for (int z = 0; z < Zeilen; z++)
            for (int s = 0; s < Spalten; s++)
            {
                int x = s * Zelle + Zelle / 2 - Rand, y = z * Zelle + Zelle / 2 - Rand, frei = 60_000;
                foreach (var h in Hindernisse) frei = Math.Min(frei, h.Abstand(x, y));
                Frei[z * Spalten + s] = frei;
            }
        PlaetzeEintragen();
        foreach (var p in Plaetze)
            foreach (var q in Plaetze)
                if (p != q && p.Art == Platzart.Lager && q.Art == Platzart.Lager && (Plaetze[p.Partner].Konflikt.Hat(q.Nummer) || Plaetze[q.Partner].Konflikt.Hat(p.Nummer))) p.Stoert.Setze(q.Nummer);
        NahePlaetze();
        for (int i = 0; i < Lager; i++) Gassen.Add(new Menge());
        foreach (var p in Plaetze)
        {
            if (p.Art == Platzart.Staplerheim) Heime.Setze(p.Nummer);
            if (p.Art != Platzart.Stapler) continue;
            var m = Gassen[p.Gehoert];
            m.Setze(p.Nummer);
            Gassen[p.Gehoert] = m;
            AlleGassen.Setze(p.Nummer);
        }
        Aufschlaege();
    }

    private void NahePlaetze()
    {
        _nah = new short[Spalten * Zeilen * Nahe];
        _wer = new short[Spalten * Zeilen * Nahe];
        Array.Fill(_nah, (short)10_000);
        Array.Fill(_wer, (short)-1);
        _umrisse = new Rechteck[Plaetze.Count];
        foreach (var p in Plaetze)
        {
            var r = _umrisse[p.Nummer] = Umriss(p);
            if (p.Art == Platzart.Ausfahrt) continue;
            int s0 = Math.Max(0, (p.X + Rand - 21_000) / Zelle), s1 = Math.Min(Spalten - 1, (p.X + Rand + 21_000) / Zelle);
            int z0 = Math.Max(0, (p.Y + Rand - 21_000) / Zelle), z1 = Math.Min(Zeilen - 1, (p.Y + Rand + 21_000) / Zelle);
            for (int z = z0; z <= z1; z++)
                for (int s = s0; s <= s1; s++)
                {
                    int c = (z * Spalten + s) * Nahe, d = r.Abstand(s * Zelle + Zelle / 2 - Rand, z * Zelle + Zelle / 2 - Rand);
                    if (d >= _nah[c + Nahe - 1]) continue;
                    int i = c + Nahe - 1;
                    for (; i > c && _nah[i - 1] > d; i--) (_nah[i], _wer[i]) = (_nah[i - 1], _wer[i - 1]);
                    (_nah[i], _wer[i]) = ((short)d, (short)p.Nummer);
                }
        }
    }

    /// <summary>Der Umriss des größten Fahrzeugs, das dort stehen darf.</summary>
    public static Rechteck Umriss(Halteplatz p)
    {
        bool stapler = p.Art is Platzart.Stapler or Platzart.Staplerheim;
        int vorn = stapler ? 4500 : 10_200, hinten = stapler ? -7300 : -6300, m = (vorn + hinten) / 2;
        return new Rechteck(p.X + Zahl.Mal(m, Zahl.Cos(p.Winkel)), p.Y + Zahl.Mal(m, Zahl.Sin(p.Winkel)), p.Winkel, (vorn - hinten) / 2, stapler ? 3025 : 1275, "Platz");
    }

    private void PlaetzeEintragen()
    {
        _platzkopf = new int[Spalten * Zeilen];
        Array.Fill(_platzkopf, -1);
        var zellen = new List<int>();
        foreach (var p in Plaetze)
        {
            if (p.Art == Platzart.Ausfahrt) continue;
            zellen.Clear();
            foreach (var a in Fahrzeugart.Alle) if (p.Nimmt(a.Nummer)) Raster(a, p.Lage(a), Weg.Rand, zellen);
            zellen.Sort();
            int davor = -1;
            foreach (int c in zellen)
            {
                if (c == davor) continue;
                davor = c;
                Belege(c, ref p.Konflikt);
                for (int k = _platzkopf[c]; k >= 0; k = _platzkette[k].Weiter) Plaetze[_platzkette[k].Platz].Konflikt.Setze(p.Nummer);
                _platzkette.Add((p.Nummer, _platzkopf[c]));
                _platzkopf[c] = _platzkette.Count - 1;
            }
        }
    }

    /// <summary>Alle Zellen, die das Fahrzeug an dieser Stelle berührt, ringsum mit etwas Rand. Zellen können doppelt vorkommen.</summary>
    public void Raster(Fahrzeugart art, in Lage l, int rand, List<int> ziel)
    {
        foreach (var t in art.Teile)
        {
            int w = t.Anhaenger ? l.Hinten : l.Richtung;
            long c = Zahl.Cos(w), s = Zahl.Sin(w), ac = Math.Abs(c), sn = Math.Abs(s);
            int hl = (t.Vorn - t.Hinten) / 2 + rand, hb = t.Halb + rand, m = (t.Vorn + t.Hinten) / 2;
            int cx = l.X + Zahl.Mal(m, (int)c), cy = l.Y + Zahl.Mal(m, (int)s);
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

    public static readonly (int X, int Y)[] Achtel = [(1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1), (0, -1), (1, -1)];

    /// <summary>
    /// Die unsichtbaren Vorzugsrichtungen. Aus jeder Zelle wird nach rechts und links gemessen, wie weit es bis zum nächsten Hindernis ist.
    /// Wer den Platz rechts von sich leer lässt, zahlt dafür. So ordnet sich Gegenverkehr in jeder Lücke von selbst rechts ein.
    /// </summary>
    private void Aufschlaege()
    {
        int gs = GrobSpalten, gz = GrobZeilen;
        Aufschlag = new byte[gs * gz * 8];
        Langsam = new bool[gs * gz];
        var platz = new bool[gs * gz];
        for (int z = 0; z < gz; z++)
            for (int s = 0; s < gs; s++)
                for (int k = 0; k < 4 && !platz[z * gs + s]; k++) platz[z * gs + s] = _platzkopf[(2 * z + (k >> 1)) * Spalten + 2 * s + (k & 1)] >= 0;
        for (int z = 0; z < gz; z++)
            for (int s = 0; s < gs; s++)
            {
                int g = z * gs + s, frei = Grob(s, z);
                if (frei < 500) continue;
                bool nahePlatz = false;
                for (int dz = -4; dz <= 4 && !nahePlatz; dz++)
                    for (int ds = -4; ds <= 4 && !nahePlatz; ds++)
                        nahePlatz = z + dz >= 0 && z + dz < gz && s + ds >= 0 && s + ds < gs && platz[(z + dz) * gs + s + ds];
                Langsam[g] = nahePlatz || frei < 4000;
                int grund = (platz[g] ? 200 : 0) + (frei < 3000 ? 25 : 0);
                for (int r = 0; r < 8; r++)
                {
                    int rechts = Strahl(s, z, (r + 6) & 7), links = Strahl(s, z, (r + 2) & 7);
                    int falsch = rechts >= 20_000 && links >= 20_000 ? 0 : Math.Clamp((rechts + 4000 - links) / 100, 0, 100);
                    if (rechts >= 20_000 && links < 20_000) falsch = Math.Max(falsch, 60);
                    Aufschlag[g * 8 + r] = (byte)Math.Min(250, grund + falsch);
                }
            }

        int Grob(int s, int z) => Frei[2 * z * Spalten + 2 * s];
        int Strahl(int s, int z, int richtung)
        {
            var (dx, dy) = Achtel[richtung];
            int schritt = dx != 0 && dy != 0 ? 1414 : 1000, weit = 0;
            while (weit < 20_000)
            {
                s += dx;
                z += dy;
                if (s < 0 || z < 0 || s >= gs || z >= gz || Grob(s, z) < 400) return weit;
                weit += schritt;
            }
            return 20_000;
        }
    }
}
