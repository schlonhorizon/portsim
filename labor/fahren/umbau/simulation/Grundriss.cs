using System;
using System.Collections.Generic;

namespace Portsim.Umbauversuch;

/// <summary>Vergibt Nummern für Bauwerke und Halteplätze. Freie Platznummern werden wieder verwendet, die kleinste zuerst.</summary>
public sealed class Nummern
{
    private readonly bool[] _belegt = new bool[Menge.Groesse];
    private int _werk = 1;
    public int Werk() => _werk++;
    public int Platz()
    {
        for (int i = 0; i < _belegt.Length; i++) if (!_belegt[i]) { _belegt[i] = true; return i; }
        throw new InvalidOperationException("Zu viele Halteplätze");
    }
    public int Frei { get { int n = 0; foreach (bool b in _belegt) if (!b) n++; return n; } }
    public void Zurueck(Bauwerk w) { foreach (var p in w.Plaetze) _belegt[p.Nummer] = false; }
}

/// <summary>Die fünf Testflächen: zwei aus Auftrag B, drei aus R24, Abschnitt 8.</summary>
public static class Grundriss
{
    public static readonly string[] Namen = ["normal", "eng", "hafen-a", "hafen-b", "hafen-c"];
    public static int Grad(int g) => (int)Zahl.Rund((long)g * Zahl.Voll, 360) & 65535;

    public static Flaeche Baue(string name, Nummern n, ILaeufer l) => name switch
    {
        "normal" => Normal(n, l), "eng" => Eng(n, l), "hafen-a" => HafenA(n, l), "hafen-b" => HafenB(n, l), "hafen-c" => HafenC(n, l),
        _ => throw new ArgumentException("Fläche " + name),
    };

    /// <summary>Alles rechts der Linie ist gesperrt, bis auf die Lücken.</summary>
    private static void Zaun(List<Rechteck> r, int x0, int y0, int x1, int y1, string was, params (int Mitte, int Halb)[] luecken)
    {
        const int weit = Flaeche.Rand + 10_000;
        long dx = x1 - x0, dy = y1 - y0;
        int lang = (int)Zahl.Wurzel(dx * dx + dy * dy), w = Zahl.Winkel(dx, dy), ab = -weit;
        foreach (var (mitte, halb) in luecken) { Stueck(ab, mitte - halb); ab = mitte + halb; }
        Stueck(ab, lang + weit);
        void Stueck(int a, int b)
        {
            int u = (a + b) / 2, v = -weit / 2;
            r.Add(new Rechteck(x0 + Zahl.Mal(u, Zahl.Cos(w)) - Zahl.Mal(v, Zahl.Sin(w)), y0 + Zahl.Mal(u, Zahl.Sin(w)) + Zahl.Mal(v, Zahl.Cos(w)), w, (b - a) / 2, weit / 2, was));
        }
    }

    private static Flaeche Normal(Nummern n, ILaeufer l)
    {
        const int breite = 400_000, hoehe = 300_000;
        var w = new List<Bauwerk>();
        int[] plaetze = [-32_000, 0, 32_000];
        foreach (int y in new[] { 100_000, 198_000 })
            foreach (int x in new[] { 74_000, 200_000, 326_000 })
                if (y > 150_000 || x < 300_000) w.Add(Bauwerk.Lager(n.Werk(), n.Platz, x, y, 0, 108_000, [7000, 8000, 7000], 27_000, plaetze));
        w.Add(Bauwerk.Lager(n.Werk(), n.Platz, 322_000, 100_000, Grad(12), 92_000, [8000, 8000], 27_000, [-24_000, 5_000]));
        foreach (int x in new[] { 90_000, 200_000, 310_000 })
            w.Add(Bauwerk.Kran(n.Werk(), n.Platz, x, 300_000, 0, [-19_000, -23_500], [(-50_000, -32_000), (-50_000, -36_500), (-50_000, -41_000), (-50_000, -45_500)], new Rechteck(0, -9000, 0, 7000, 7000, "")));
        for (int i = 0; i < 3; i++) w.Add(Bauwerk.Parkplatz(n.Werk(), n.Platz, 79_000 + i * 113_000, 30_000, 0, 19, 5000));
        var heime = new List<(int, int, int)>();
        foreach (int y in new[] { 42_000, 66_000, 90_000, 114_000, 186_000, 210_000, 234_000, 258_000 }) heime.Add((5000, y, -Zahl.Viertel));
        foreach (int y in new[] { 80_000, 104_000, 128_000, 152_000, 176_000, 200_000, 224_000, 248_000 }) heime.Add((395_000, y, Zahl.Viertel));
        w.Add(Bauwerk.Staplerheime(n.Werk(), n.Platz, heime));
        w.Add(Bauwerk.Zufahrt(n.Werk(), n.Platz, 0, 149_000, 0, 7000));
        w.Add(Bauwerk.Zufahrt(n.Werk(), n.Platz, breite, 50_000, Zahl.Halb, 7000));
        w.Add(Rechteckzaun(n, breite, hoehe, [(149_000, 7000)], [(50_000, 7000)]));
        return Flaeche.Neu("normal", breite, hoehe, w, l);
    }

    private static Bauwerk Rechteckzaun(Nummern n, int breite, int hoehe, (int, int)[] westen, (int, int)[] osten)
    {
        var z = new List<Rechteck>();
        Zaun(z, 0, 0, breite, 0, "Zaun");
        Zaun(z, breite, 0, breite, hoehe, "Zaun", osten);
        Zaun(z, breite, hoehe, 0, hoehe, "Wasser");
        var w = new (int, int)[westen.Length];
        for (int i = 0; i < w.Length; i++) w[i] = (hoehe - westen[westen.Length - 1 - i].Item1, westen[westen.Length - 1 - i].Item2);
        Zaun(z, 0, hoehe, 0, 0, "Zaun", w);
        return Bauwerk.Hindernis(n.Werk(), [.. z]);
    }

    private static Flaeche Eng(Nummern n, ILaeufer l)
    {
        const int breite = 220_000, hoehe = 150_000;
        var w = new List<Bauwerk>();
        int[] plaetze = [-14_000, 14_000];
        w.Add(Bauwerk.Lager(n.Werk(), n.Platz, 56_000, 97_500, 0, 76_000, [6000, 9000], 20_000, plaetze));
        w.Add(Bauwerk.Lager(n.Werk(), n.Platz, 149_000, 97_500, 0, 76_000, [6000, 9000], 20_000, plaetze));
        w.Add(Bauwerk.Lager(n.Werk(), n.Platz, 56_000, 57_000, 0, 76_000, [9000, 6000], 20_000, plaetze));
        w.Add(Bauwerk.Lager(n.Werk(), n.Platz, 149_000, 57_000, 0, 76_000, [9000, 6000], 20_000, plaetze));
        w.Add(Bauwerk.Hindernis(n.Werk(), Rechteck.Von(188_000, 44_000, 206_000, 70_000, "Halle")));
        foreach (int x in new[] { 70_000, 150_000 }) w.Add(Bauwerk.Kran(n.Werk(), n.Platz, x, hoehe, 0, [-19_000], [(-34_000, -23_500)], new Rechteck(0, -9000, 0, 7000, 7000, "")));
        w.Add(Bauwerk.Parkplatz(n.Werk(), n.Platz, 85_400, 17_500, 0, 20, 5200, 12_000, 15_500));
        var heime = new List<(int, int, int)>();
        for (int i = 0; i < 6; i++) heime.Add((158_000 + i * 7500, 12_000, -Zahl.Viertel));
        w.Add(Bauwerk.Staplerheime(n.Werk(), n.Platz, heime));
        w.Add(Bauwerk.Zufahrt(n.Werk(), n.Platz, breite, 33_000, Zahl.Halb, 7000));
        w.Add(Rechteckzaun(n, breite, hoehe, [], [(33_000, 7000)]));
        return Flaeche.Neu("eng", breite, hoehe, w, l);
    }

    /// <summary>
    /// R24, Testhafen A: klein, Reach Stacker, rechts ein schräger Rand. Der Kai liegt unten.
    /// Die Gassen sind 20 statt 16,3 m breit und die Stapel dafür schmaler: 16,3 m reichen dem Reach Stacker nur, wenn neben ihm kein Lkw hält.
    /// </summary>
    private static Flaeche HafenA(Nummern n, ILaeufer l)
    {
        const int breite = 240_000, hoehe = 126_000, gasse = 20_000;
        var w = new List<Bauwerk>();
        int[] plaetze = [-60_000, -34_000, -8_000, 18_000, 44_000];
        // Die Blöcke B und C werden von beiden Seiten bedient und gehören deshalb je zur Hälfte zu zwei Gassen
        w.Add(Bauwerk.Lager(n.Werk(), n.Platz, 105_850, 42_300, 0, 173_700, [8400, 4200], gasse, plaetze));
        w.Add(Bauwerk.Lager(n.Werk(), n.Platz, 99_400, 72_800, 0, 160_800, [4200, 4200], gasse, plaetze));
        w.Add(Bauwerk.Lager(n.Werk(), n.Platz, 99_400, 99_100, 0, 160_800, [4200, 0], gasse, plaetze));
        w.Add(Bauwerk.Hindernis(n.Werk(), Rechteck.Von(193_700, 26_000, 206_000, 34_400, "Stapel"), Rechteck.Von(180_800, 58_600, 189_700, 62_800, "Stapel"),
            Rechteck.Von(60_000, 111_200, 126_000, 118_900, "Stapel"), Rechteck.Von(8_000, 108_000, 10_500, 120_000, "Tor"), Rechteck.Von(24_000, 111_000, 36_000, 125_000, "Büro"), Rechteck.Von(38_000, 111_000, 54_000, 125_000, "Werkstatt")));
        w.Add(Bauwerk.Kran(n.Werk(), n.Platz, 110_000, 0, 0, [17_500], [(-36_000, 21_700)], new Rechteck(0, 8000, 0, 7000, 5000, "")));
        w.Add(Bauwerk.Stellplaetze(n.Werk(), n.Platz, [(152_000, 112_900, Zahl.Halb), (152_000, 116_900, Zahl.Halb), (170_000, 112_900, Zahl.Halb), (170_000, 116_900, Zahl.Halb), (44_000, 4000, 0), (44_000, 8000, 0), (66_000, 4000, 0), (66_000, 8000, 0)]));
        w.Add(Bauwerk.Staplerheime(n.Werk(), n.Platz, [(150_000, 5000, 0), (168_000, 5000, 0), (186_000, 5000, 0), (204_000, 5000, 0)]));
        w.Add(Bauwerk.Zufahrt(n.Werk(), n.Platz, 9000, hoehe, -Zahl.Viertel, 8500));
        var z = new List<Rechteck>();
        Zaun(z, 0, 0, breite, 0, "Wasser");
        Zaun(z, breite, 0, 191_540, hoehe, "Zaun");
        Zaun(z, breite, hoehe, 0, hoehe, "Zaun", (breite - 9000, 8500));
        Zaun(z, 0, hoehe, 0, 0, "Zaun");
        w.Add(Bauwerk.Hindernis(n.Werk(), [.. z]));
        return Flaeche.Neu("hafen-a", breite, hoehe, w, l);
    }

    /// <summary>R24, Testhafen B: mittel, Reifenportalkrane und Zugmaschinen. Ladespur 5 statt 4,66 m, wie dort für einfache Kollision empfohlen.</summary>
    private static Flaeche HafenB(Nummern n, ILaeufer l)
    {
        const int breite = 450_000, hoehe = 330_000;
        var w = new List<Bauwerk>();
        for (int k = 0; k < 6; k++)
            foreach (int x in new[] { 115_300, 333_900 })
                w.Add(Bauwerk.Portalblock(n.Werk(), n.Platz, x, 65_000 + 30_000 * k, 0, 180_600, 5000, [-46_000, -22_000, 2_000, 26_000, 50_000], k % 2 == 1));
        foreach (int x in new[] { 95_000, 200_000, 305_000, 410_000 })
            w.Add(Bauwerk.Kran(n.Werk(), n.Platz, x, 0, 0, [12_000, 16_500], [(-50_000, 21_500), (-50_000, 26_000)], new Rechteck(0, 4500, 0, 8000, 2000, "")));
        w.Add(Bauwerk.Hindernis(n.Werk(), Rechteck.Von(25_000, 285_000, 65_000, 305_000, "Büro"), Rechteck.Von(80_000, 280_000, 130_000, 305_000, "Werkstatt")));
        w.Add(Bauwerk.Parkplatz(n.Werk(), n.Platz, 220_000, 295_000, 0, 24, 5000));
        w.Add(Bauwerk.Parkplatz(n.Werk(), n.Platz, 382_000, 295_000, 0, 9, 5000));
        w.Add(Bauwerk.Zufahrt(n.Werk(), n.Platz, 315_000, hoehe, -Zahl.Viertel, 7000));
        w.Add(Bauwerk.Zufahrt(n.Werk(), n.Platz, 345_000, hoehe, -Zahl.Viertel, 7000));
        var z = new List<Rechteck>();
        Zaun(z, 0, 0, breite, 0, "Wasser");
        Zaun(z, breite, 0, breite, hoehe, "Zaun");
        Zaun(z, breite, hoehe, 0, hoehe, "Zaun", (breite - 345_000, 7000), (breite - 315_000, 7000));
        Zaun(z, 0, hoehe, 0, 0, "Zaun");
        w.Add(Bauwerk.Hindernis(n.Werk(), [.. z]));
        return Flaeche.Neu("hafen-b", breite, hoehe, w, l);
    }

    /// <summary>
    /// R24, Testhafen C: 50,9 ha, zwölf automatische Blöcke, Portalhubwagenfeld, Kai mit Knick. Alle y-Werte liegen 93 m höher als dort.
    /// Die Portalhubwagen selbst fahren hier nicht, ihre Übergabeplätze bedient eine Uhr.
    /// </summary>
    private static Flaeche HafenC(Nummern n, ILaeufer l)
    {
        const int breite = 928_000, hoehe = 643_000, oy = 93_000;
        var w = new List<Bauwerk>();
        for (int i = 0; i < 12; i++)
        {
            var (block, wasser) = Bauwerk.Blocklager(n.Werk(), n.Werk(), n.Platz, 18_000 + 42_000 * i, 120_000 + oy, 329_000);
            w.Add(block);
            w.Add(wasser);
        }
        w.Add(Bauwerk.Portalfeld(n.Werk(), n.Platz, 540_000, oy, -Grad(18), [Rechteck.Von(20_000, 60_000, 135_200, 201_840, ""), Rechteck.Von(155_200, 60_000, 270_400, 201_840, "")], 48_500, 7000, 30, 238_000, 276_000, 8));
        for (int i = 0; i < 5; i++) w.Add(Bauwerk.KranAutonom(n.Werk(), n.Platz, 90_000 + i * 90_000, oy, [12_000, 17_000], [23_000, 28_000]));
        var ruhe = new List<(int, int, int)>();
        for (int i = 0; i < 24; i++) ruhe.Add((100_000 + i * 15_000 / 2 * 2, 65_000 + oy, Zahl.Viertel));
        w.Add(Bauwerk.ParkAutonom(n.Werk(), n.Platz, ruhe));
        var fest = new List<Rechteck> { Rechteck.Von(539_000, 2000 + oy, 539_800, 436_000 + oy, "Zaun"), Rechteck.Von(0, 488_000 + oy, 540_000, 533_000 + oy, "Bahnhof"),
            Rechteck.Von(640_000, 500_000 + oy, 720_000, 520_000 + oy, "Büro"), Rechteck.Von(740_000, 500_000 + oy, 800_000, 530_000 + oy, "Werkstatt") };
        for (int k = 0; k < 4; k++) fest.Add(Rechteck.Von(35_000 + 126_000 * k, 463_000 + oy, 131_000 + 126_000 * k, 470_000 + oy, "Insel"));
        for (int k = 0; k < 3; k++) fest.Add(Rechteck.Von(760_000, 446_500 + 12_000 * k + oy, 766_000, 447_500 + 12_000 * k + oy, "Tor"));
        w.Add(Bauwerk.Hindernis(n.Werk(), [.. fest]));
        w.Add(Bauwerk.Parkplatz(n.Werk(), n.Platz, 592_000, 505_000 + oy, 0, 14, 5000));
        var z = new List<Rechteck>();
        Zaun(z, 0, oy, 540_000, oy, "Wasser");
        Zaun(z, 540_000, oy, 825_300, 300, "Wasser");
        Zaun(z, 825_300, 300, 927_300, 221_100 + oy, "Zaun");
        // Zwei Zufahrten in der schrägen Ostseite, Abstand längs des Zauns
        Zaun(z, 927_300, 221_100 + oy, 880_000, hoehe, "Zaun", (230_000, 7000), (252_000, 7000));
        Zaun(z, 880_000, hoehe, 0, hoehe, "Zaun");
        Zaun(z, 0, hoehe, 0, oy, "Zaun");
        // Die lange Wasserlinie ragt sonst über den Knick hinaus
        z[0] = Rechteck.Von(-Flaeche.Rand - 10_000, oy - 40_000, 540_000, oy, "Wasser");
        z.Add(Rechteck.Von(-Flaeche.Rand - 10_000, -Flaeche.Rand - 10_000, 540_000, oy - 40_000, "Wasser"));
        z.Add(Rechteck.Von(540_000, -Flaeche.Rand - 10_000, 700_000, oy - 92_700, "Wasser"));
        w.Add(Bauwerk.Hindernis(n.Werk(), [.. z]));
        int quer = Zahl.Winkel(-47_300, 328_900);
        foreach (int t in new[] { 230_000, 252_000 })
            w.Add(Bauwerk.Zufahrt(n.Werk(), n.Platz, 927_300 + Zahl.Mal(t, Zahl.Cos(quer)), 221_100 + oy + Zahl.Mal(t, Zahl.Sin(quer)), quer + Zahl.Viertel, 7000));
        return Flaeche.Neu("hafen-c", breite, hoehe, w, l);
    }
}
