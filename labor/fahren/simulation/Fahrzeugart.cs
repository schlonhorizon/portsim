using System;

namespace Portsim.Fahrversuch;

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

    public const int Zug = 0, Lkw = 1, Stapler = 2, Anzahl = 3;

    private static Kreis[] Reihe(bool anhaenger, int vorn, int hinten, int halb, int anzahl, int radius)
    {
        var k = new Kreis[anzahl];
        for (int i = 0; i < anzahl; i++) k[i] = new Kreis(anhaenger, hinten + (vorn - hinten) * (2 * i + 1) / (2 * anzahl), 0, radius);
        return k;
    }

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
    /// <summary>Millisekunden für einen Meter von Stufe a nach Stufe b. Von 0 nach 0 heißt: anfahren und gleich wieder halten.</summary>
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
            for (int b = 0; b <= Hoechste; b++) d[a * (Hoechste + 1) + b] = a + b == 0 ? 2100 : 2_000_000 / (V[a] + V[b]);
        return d;
    }

    public static int Zeit(int a, int b) => Dauer[a * (Hoechste + 1) + b];

    /// <summary>Größte Stufe, die nicht schneller ist.</summary>
    public static int Bis(int mmJeSekunde) => (int)Math.Min(Hoechste, (long)mmJeSekunde * mmJeSekunde / 1_800_000);
}
