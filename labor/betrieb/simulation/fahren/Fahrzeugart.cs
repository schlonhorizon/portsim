using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

/// <summary>Ein Rechteck am Fahrzeug, gemessen vom Bezugspunkt. Der Anhänger dreht sich um denselben Punkt.</summary>
public readonly record struct Teil(bool Anhaenger, int Vorn, int Hinten, int Halb);

/// <summary>Kreis zur schnellen Prüfung gegen feste Hindernisse.</summary>
public readonly record struct Kreis(bool Anhaenger, int Laengs, int Quer, int Radius);

/// <summary>Ein Punkt auf dem Weg: Bezugspunkt, Richtung vorn, Richtung des Anhängers.</summary>
public readonly record struct Lage(int X, int Y, int Richtung, int Hinten);

/// <summary>
/// Maße aus R19 und R13. Bezugspunkt ist die Achse, die nicht lenkt: beim Zug die Hinterachse samt Sattelplatte, beim Reach Stacker die Vorderachse.
/// </summary>
public sealed class Fahrzeugart
{
    public required int Nummer { get; init; }
    public required string Name { get; init; }
    public required Teil[] Teile { get; init; }
    public required Kreis[] Kreise { get; init; }
    /// <summary>Sattelplatte bis Achse des Anhängers. 0 heißt: kein Anhänger.</summary>
    public required int Zuglaenge { get => _zuglaenge; init { _zuglaenge = value; Nachlauf = value == 0 ? 0 : (int)((Zahl.JeBogenTausend << 12) / 1000 / value); } }
    private readonly int _zuglaenge;
    /// <summary>Winkelteile je mm Seitenversatz, mal 4096: wie schnell sich der Anhänger ausrichtet.</summary>
    public int Nachlauf { get; private init; }
    /// <summary>So viel Luft braucht schon der Bezugspunkt allein.</summary>
    public int Mindestfrei => Kreise[0].Radius + 100;
    /// <summary>Engster und normaler Kurvenradius des Bezugspunkts.</summary>
    public required int Eng { get; init; }
    public required int Weit { get; init; }
    public required bool Rueckwaerts { get; init; }
    /// <summary>Höchsttempo als Energiestufe, siehe Tempo.</summary>
    public required int Stufe { get; init; }
    /// <summary>Bezugspunkt vor der Mitte der Ladung.</summary>
    public required int VorLadung { get; init; }
    /// <summary>So weit gerade muss das Fahrzeug auf seinen Platz zurollen, damit der Anhänger gerade steht.</summary>
    public required int Anlauf { get; init; }

    /// <summary>Höchste Stufe rückwärts, und wie viel länger ein Stück rückwärts zählt, in Prozent.</summary>
    public int Rueckstufe { get; init; } = 2;
    public int Rueckaufschlag { get; init; } = 150;

    public const int Zug = 0, Lkw = 1, Stapler = 2, Portal = 3, Radlader = 4, Mulde = 5, Kipper = 6, Anzahl = 7;

    /// <summary>
    /// Fahrzeuge mit gleicher Spur teilen sich die Wegsuche: Zugmaschine und Lkw fahren dieselben Wege, gesucht wird mit einem Gespann, das so lang ist wie der Lkw
    /// und dessen Anhänger so weit nach innen läuft wie der der Zugmaschine.
    /// </summary>
    public const int Gespann = 0, KlasseStapler = 1, KlassePortal = 2, KlasseGelenk = 3, Klassen = 4;
    public int Klasse => KlasseVon(Nummer);
    public static int KlasseVon(int art) => art switch { Stapler => KlasseStapler, Portal => KlassePortal, Radlader or Mulde => KlasseGelenk, _ => Gespann };
    public static readonly Fahrzeugart Sucht, SuchtGelenk;
    public static Fahrzeugart Suchart(int klasse) => klasse switch { Gespann => Sucht, KlasseStapler => Alle[Stapler], KlassePortal => Alle[Portal], _ => SuchtGelenk };
    /// <summary>Wer gehört einem Kunden und kommt von der Straße?</summary>
    public bool Kunde => Nummer is Lkw or Kipper;

    /// <summary>Umkreise für die schnelle Prüfung: vorderer Teil und Anhänger, je Mitte und Radius.</summary>
    public (bool Anhaenger, int Laengs, int Radius, int Ab, int Bis)[] Gruppen { get; private set; } = [];

    static Fahrzeugart()
    {
        Sucht = new()
        {
            Nummer = Zug, Name = "Gespann", Zuglaenge = 8200, Eng = 8000, Weit = 16000, Rueckwaerts = false, Stufe = 38, VorLadung = 4950, Anlauf = 12000,
            Teile = [new(false, 4500, -1100, 1275), new(true, 1600, -12000, 1275)],
            Kreise = Zusammen(Reihe(false, 4500, -1100, 1275, 3, 1580), Reihe(true, 1600, -12000, 1275, 7, 1610)),
        };
        // Radlader und Muldenkipper lenken beide mit einem Gelenk in der Mitte. Gesucht wird mit der Hülle um beide.
        SuchtGelenk = new()
        {
            Nummer = Radlader, Name = "Gelenkgerät", Zuglaenge = 0, Eng = 6600, Weit = 12000, Rueckwaerts = true, Rueckstufe = 8, Rueckaufschlag = 60, Stufe = 26, VorLadung = 0, Anlauf = 500,
            Teile = [new(false, 5200, -5200, 1715)], Kreise = Reihe(false, 5200, -5200, 1715, 6, 1925),
        };
        foreach (var a in (Fahrzeugart[])[.. Alle, Sucht, SuchtGelenk])
        {
            var g = new List<(bool, int, int, int, int)>();
            for (int i = 0; i < a.Kreise.Length;)
            {
                int j = i, von = int.MaxValue, bis = int.MinValue, quer = 0;
                for (; j < a.Kreise.Length && a.Kreise[j].Anhaenger == a.Kreise[i].Anhaenger; j++)
                {
                    von = Math.Min(von, a.Kreise[j].Laengs - a.Kreise[j].Radius);
                    bis = Math.Max(bis, a.Kreise[j].Laengs + a.Kreise[j].Radius);
                    quer = Math.Max(quer, Math.Abs(a.Kreise[j].Quer) + a.Kreise[j].Radius);
                }
                g.Add((a.Kreise[i].Anhaenger, (von + bis) / 2, (int)Zahl.Wurzel((long)(bis - von) * (bis - von) / 4 + (long)quer * quer) + 1, i, j));
                i = j;
            }
            a.Gruppen = [.. g];
        }
    }

    private static Kreis[] Reihe(bool anhaenger, int vorn, int hinten, int halb, int anzahl, int radius)
    {
        var k = new Kreis[anzahl];
        for (int i = 0; i < anzahl; i++) k[i] = new Kreis(anhaenger, hinten + (vorn - hinten) * (2 * i + 1) / (2 * anzahl), 0, radius);
        return k;
    }

    private static Kreis[] Seite(int vorn, int hinten, int quer, int anzahl, int radius) => Array.ConvertAll(Reihe(false, vorn, hinten, 0, anzahl, radius), k => k with { Quer = quer });

    private static Kreis[] Zusammen(Kreis[] a, Kreis[] b)
    {
        var k = new Kreis[a.Length + b.Length];
        a.CopyTo(k, 0);
        b.CopyTo(k, a.Length);
        return k;
    }

    public static readonly Fahrzeugart[] Alle =
    [
        // R19: Zugmaschine 5,25 × 2,55 m, mit Anhänger 15,5 m. Radstand, Überhang und Achse des Anhängers sind angenommen.
        new()
        {
            Nummer = Zug, Name = "Zugmaschine", Zuglaenge = 8200, Eng = 7800, Weit = 16000, Rueckwaerts = false, Stufe = 38, VorLadung = 4950, Anlauf = 12000,
            Teile = [new(false, 4250, -1000, 1275), new(true, 1000, -11250, 1275)],
            Kreise = Zusammen(Reihe(false, 4250, -1000, 1275, 3, 1550), Reihe(true, 1000, -11250, 1275, 7, 1550)),
        },
        // R13: Sattelzug 16,5 × 2,55 m. Mit diesen Achsen hält er den vorgeschriebenen Kreis von 12,5 m außen und 5,3 m innen ein.
        new()
        {
            Nummer = Lkw, Name = "Lkw", Zuglaenge = 7700, Eng = 8000, Weit = 16000, Rueckwaerts = false, Stufe = 38, VorLadung = 5700, Anlauf = 12000,
            Teile = [new(false, 4500, -1100, 1275), new(true, 1600, -12000, 1275)],
            Kreise = Zusammen(Reihe(false, 4500, -1100, 1275, 3, 1580), Reihe(true, 1600, -12000, 1275, 7, 1610)),
        },
        // R19: Reach Stacker 11,8 × 4,5 m, Greifrahmen eingefahren 6,05 m breit, Wendekreis außen rund 9 m, leer 25 km/h
        new()
        {
            Nummer = Stapler, Name = "Reach Stacker", Zuglaenge = 0, Eng = 3300, Weit = 9000, Rueckwaerts = true, Stufe = 26, VorLadung = 0, Anlauf = 500,
            Teile = [new(false, 1200, -7300, 2250), new(false, 4500, 1200, 3025)],
            Kreise =
            [
                new(false, -6240, 1125, 1550), new(false, -6240, -1125, 1550), new(false, -4110, 1125, 1550), new(false, -4110, -1125, 1550),
                new(false, -1990, 1125, 1550), new(false, -1990, -1125, 1550), new(false, 140, 1125, 1550), new(false, 140, -1125, 1550),
                new(false, 2025, 1510, 1730), new(false, 2025, -1510, 1730), new(false, 3675, 1510, 1730), new(false, 3675, -1510, 1730),
            ],
        },
        // R19 und Steckbrief: Portalhubwagen 10,3 × 4,87 m, 30 km/h, Wendekreis innen 3,6 m und außen 9,3 bis 9,6 m. Alle Räder lenken, vorwärts wie rückwärts.
        new()
        {
            Nummer = Portal, Name = "Portalhubwagen", Zuglaenge = 0, Eng = 6000, Weit = 12000, Rueckwaerts = true, Rueckstufe = 20, Rueckaufschlag = 20, Stufe = 38, VorLadung = 0, Anlauf = 500,
            Teile = [new(false, 5150, -5150, 2450)],
            Kreise = Zusammen(Seite(5150, -5150, 1225, 6, 1500), Seite(5150, -5150, -1225, 6, 1500)),
        },
        // R19: Radlader 10,0 × 3,43 m mit Schaufel, Radius außen 8,35 m, 33 km/h. Auf dem Ladeplatz höchstens 25 km/h (gesetzt).
        new()
        {
            Nummer = Radlader, Name = "Radlader", Zuglaenge = 0, Eng = 6600, Weit = 12000, Rueckwaerts = true, Rueckstufe = 8, Rueckaufschlag = 60, Stufe = 26, VorLadung = 0, Anlauf = 500,
            Teile = [new(false, 5000, -5000, 1715)], Kreise = Reihe(false, 5000, -5000, 1715, 6, 1910),
        },
        // R19 und Steckbrief: Muldenkipper 10,34 × 2,99 m, 29 t. Im Terminal fährt er höchstens 30 km/h.
        new()
        {
            Nummer = Mulde, Name = "Muldenkipper", Zuglaenge = 0, Eng = 6600, Weit = 12000, Rueckwaerts = true, Rueckstufe = 5, Rueckaufschlag = 100, Stufe = 38, VorLadung = 0, Anlauf = 500,
            Teile = [new(false, 5170, -5170, 1495)], Kreise = Reihe(false, 5170, -5170, 1495, 6, 1730),
        },
        // Steckbrief Kipplastzug: Zugmaschine 6,08 m, Kippauflieger 8,68 m mit 4,8 m bis zur mittleren Achse. Der Bezugspunkt ist wie beim Sattelzug vereinfacht.
        new()
        {
            Nummer = Kipper, Name = "Kipp-Lkw", Zuglaenge = 5200, Eng = 8000, Weit = 16000, Rueckwaerts = false, Stufe = 38, VorLadung = 4950, Anlauf = 12000,
            Teile = [new(false, 4500, -1100, 1255), new(true, 900, -7780, 1255)],
            Kreise = Zusammen(Reihe(false, 4500, -1100, 1255, 3, 1580), Reihe(true, 900, -7780, 1255, 5, 1540)),
        },
    ];

    /// <summary>Die vier Ecken jedes Rechtecks, auf Wunsch ringsum vergrößert.</summary>
    public static void Ecken(in Teil t, in Lage l, int rand, Span<int> x, Span<int> y)
    {
        int w = t.Anhaenger ? l.Hinten : l.Richtung;
        long c = Zahl.Cos(w), s = Zahl.Sin(w);
        const long halb = 1L << (Zahl.Bits - 1);
        for (int i = 0; i < 4; i++)
        {
            long a = i is 0 or 3 ? t.Vorn + rand : t.Hinten - rand, b = i < 2 ? t.Halb + rand : -t.Halb - rand;
            x[i] = l.X + (int)((a * c - b * s + halb) >> Zahl.Bits);
            y[i] = l.Y + (int)((a * s + b * c + halb) >> Zahl.Bits);
        }
    }
}

/// <summary>
/// Tempo in Energiestufen: Auf jedem Meter geht es höchstens eine Stufe hinauf (0,9 m/s²) oder zwei hinunter (1,8 m/s²).
/// Stufe k fährt Wurzel(1,8 · k) m/s, Stufe 38 sind 29,8 km/h.
/// </summary>
public static class Tempo
{
    public const int Hoechste = 38;
    /// <summary>mm/s je Stufe.</summary>
    public static readonly int[] V = Baue();
    /// <summary>Millisekunden für einen Meter von Stufe a nach Stufe b. Von 0 nach 0 heißt: anfahren und gleich wieder halten. Aufgerundet, sonst fährt es einen Hauch zu schnell.</summary>
    public static readonly int[] Dauer = BaueDauer();

    private static int[] Baue()
    {
        var v = new int[Hoechste + 1];
        for (int k = 0; k <= Hoechste; k++) v[k] = (int)Zahl.Wurzel(1_800_000L * k);
        return v;
    }

    private static int[] BaueDauer()
    {
        var d = new int[(Hoechste + 1) * (Hoechste + 1)];
        for (int a = 0; a <= Hoechste; a++)
            for (int b = 0; b <= Hoechste; b++) d[a * (Hoechste + 1) + b] = a + b == 0 ? 2100 : (2_000_000 + V[a] + V[b] - 1) / (V[a] + V[b]);
        return d;
    }

    public static int Zeit(int a, int b) => Dauer[a * (Hoechste + 1) + b];

    /// <summary>Größte Stufe, die nicht schneller ist.</summary>
    public static int Bis(int mmJeSekunde) => (int)Math.Min(Hoechste, (long)mmJeSekunde * mmJeSekunde / 1_800_000);
}
