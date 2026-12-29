using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>
/// Formt das natürliche Gelände so um, wie es die Bauwerke brauchen. Es wird jedes Mal von vorn gerechnet:
/// Verschwindet ein Bauwerk, ist auch das Ufer wieder da, wie es war.
/// </summary>
internal sealed class Gelaende(Karte karte)
{
    private const int Oben = 4_000, Tief = -8_000, Kaikante = 4_000, Fuelltiefe = 150_000, Wegbreite = 45_000, Rand = 7_000; // Rand: damit bei schrägen Mauern auch die Ecke Halt hat

    private readonly int[] _h = karte.Natur.ToArray();
    private readonly bool[] _fest = new bool[karte.Punkte * karte.Punkte]; // aufgefüllt oder geebnet

    /// <summary>Ab dieser Länge ist ein Stück Mauer mehr als eine Ecke.</summary>
    internal const int LangesStueck = 60_000;
    private readonly List<(Kaiplatz[] Mauer, bool[] Voll)> _mauern = [];

    internal int[] Hoehen => _h;
    internal int Hoehe(int x, int y) => Karte.Zwischen(_h, karte.Punkte, karte.Raster, x, y);

    /// <summary>Alle Rasterpunkte in diesem Bereich.</summary>
    private void Je(int x0, int y0, int x1, int y1, Action<int, int, int> tu)
    {
        int r = karte.Raster, n = karte.Punkte;
        for (int j = Math.Max(0, y0 / r); j <= Math.Min(n - 1, y1 / r + 1); j++)
            for (int i = Math.Max(0, x0 / r); i <= Math.Min(n - 1, x1 / r + 1); i++) tu(j * n + i, i * r, j * r);
    }

    private void Um((int X, int Y)[] ecken, Action<int, int, int> tu)
    {
        var (x0, y0, x1, y1) = (int.MaxValue, int.MaxValue, int.MinValue, int.MinValue);
        foreach (var (x, y) in ecken) (x0, y0, x1, y1) = (Math.Min(x0, x), Math.Min(y0, y), Math.Max(x1, x), Math.Max(y1, y));
        Je(Math.Max(0, x0), Math.Max(0, y0), Math.Max(0, x1), Math.Max(0, y1), tu);
    }

    private static (int X, int Y)[] Feld(Kaiplatz k, int x0, int y0, int x1, int y1) => [k.Achse.Ab(k.Von, x0, y0), k.Achse.Ab(k.Von, x1, y0), k.Achse.Ab(k.Von, x1, y1), k.Achse.Ab(k.Von, x0, y1)];

    /// <summary>
    /// Wie weit liegt ein Punkt hinter einer Kaimauer mit Ecken? Vor ihr ist die Zahl negativ. „Daneben“ sagt, wie weit er über ihr Ende hinaus liegt.
    /// </summary>
    private static (int Quer, int Daneben) Hinter(Kaiplatz[] mauer, int px, int py)
    {
        long nah = long.MaxValue;
        var ergebnis = (0, 0);
        for (int i = 0; i < mauer.Length; i++)
        {
            var k = mauer[i];
            var (l, q) = k.Achse.Hier((long)px - k.Von.X, (long)py - k.Von.Y);
            long ueber = l < 0 ? -l : Math.Max(0, l - k.Laenge), weit = ueber * ueber + (long)q * q;
            if (weit >= nah) continue;
            nah = weit;
            bool land = q >= 0;
            int nachbar = l < 0 ? i - 1 : l > k.Laenge ? i + 1 : i;
            if (nachbar >= 0 && nachbar < mauer.Length && nachbar != i)
            {
                // Am nächsten ist eine Ecke: Springt das Land vor, muss der Punkt hinter beiden Stücken liegen, sonst genügt eins
                var n = mauer[nachbar];
                bool auch = n.Achse.Hier((long)px - n.Von.X, (long)py - n.Von.Y).Y >= 0;
                land = (nachbar > i ? k.Achse.Quer(n.Achse) : n.Achse.Quer(k.Achse)) > 0 ? land && auch : land || auch;
                ueber = 0;
            }
            int abstand = (int)Karte.Wurzel(weit);
            ergebnis = (ueber > 0 ? q : land ? abstand : -abstand, (int)ueber);
        }
        return ergebnis;
    }

    private static bool Kreuzt(List<((int X, int Y) A, (int X, int Y) B)> grenzen, (int X, int Y) p, (int X, int Y) q)
    {
        foreach (var (a, b) in grenzen) if (Geometrie.Treffen(p, q, a, b)) return true;
        return false;
    }

    /// <summary>Füllt hinter der Mauer auf, bis dort von Natur aus hohes Land liegt. An ihren beiden Enden ist quer zu ihr Schluss.</summary>
    internal void Fuelle(Kaiplatz[] mauer)
    {
        int werk = mauer[0].Werk, proben = 0, anLand = 0;
        const string falsch = "Vor der Kaimauer ist Land. Auf einer Seite muss Wasser liegen.";
        foreach (var k in mauer)
            for (int x = 0; ; x = Math.Min(x + 10_000, k.Laenge))
            {
                var (vx, vy) = k.Achse.Ab(k.Von, x, -20_000);
                proben++;
                if (Natur(vx, vy) > -500)
                {
                    anLand++;
                    if (k.Laenge >= LangesStueck) throw new Baufehler(falsch, werk); // kleine Ecken dürfen ans Ufer stoßen
                }
                if (x == k.Laenge) break;
            }
        if (2 * anLand > proben) throw new Baufehler(falsch, werk);

        var (erste, letzte) = (mauer[0], mauer[^1]);
        var grenzen = new List<((int X, int Y) A, (int X, int Y) B)>();
        foreach (var k in mauer) grenzen.Add((k.Von, k.Bis));
        // Quer zur Mauer als Ganzem: Knickt ein Ende landeinwärts ab, bleibt dahinter trotzdem keine Ecke Wasser stehen
        var ganz = Achse.Von(erste.Von, letzte.Bis);
        grenzen.Add((ganz.Ab(erste.Von, -500, -1_000), ganz.Ab(erste.Von, -500, Fuelltiefe + 30_000)));
        grenzen.Add((ganz.Ab(letzte.Bis, 500, -1_000), ganz.Ab(letzte.Bis, 500, Fuelltiefe + 30_000)));

        // Von der Mauer aus landeinwärts, von Rasterpunkt zu Rasterpunkt, bis überall Land ist
        int n = karte.Punkte, r = karte.Raster;
        var voll = new bool[n * n];
        var dran = new List<int>();
        foreach (var k in mauer)
            Um(Feld(k, 0, 0, k.Laenge, 16_000), (nr, x, y) =>
            {
                var (quer, daneben) = Hinter(mauer, x, y);
                if (voll[nr] || quer is < Kaikante or > 16_000 || daneben > 500) return;
                voll[nr] = true;
                dran.Add(nr);
            });
        for (int i = 0; i < dran.Count; i++)
        {
            int nr = dran[i], x = nr % n * r, y = nr / n * r;
            if (Natur(x, y) >= Oben - 200) continue;
            foreach (var (dx, dy) in (ReadOnlySpan<(int, int)>)[(1, 0), (-1, 0), (0, 1), (0, -1)])
            {
                int wx = x + dx * r, wy = y + dy * r;
                if (wx < 0 || wy < 0 || wx > karte.Groesse || wy > karte.Groesse) continue;
                int dort = wy / r * n + wx / r;
                if (voll[dort] || Kreuzt(grenzen, (x, y), (wx, wy))) continue;
                int quer = Hinter(mauer, wx, wy).Quer;
                if (quer < Kaikante) continue;
                if (quer > Fuelltiefe) throw new Baufehler($"Hinter der Kaimauer kommt auf {Fuelltiefe / 1000} m kein Land.", werk);
                voll[dort] = true;
                dran.Add(dort);
            }
        }
        foreach (int nr in dran)
        {
            _h[nr] = Math.Max(_h[nr], Oben);
            _fest[nr] = true;
            // An den Enden noch ein Stück weiter, damit auch die Ecke Halt hat
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int i = nr % n + dx, j = nr / n + dy;
                    if (i < 0 || j < 0 || i >= n || j >= n || voll[j * n + i]) continue;
                    int links = ganz.Hier((long)i * r - erste.Von.X, (long)j * r - erste.Von.Y) is { Y: >= Kaikante } a ? -a.X : int.MaxValue;
                    int rechts = ganz.Hier((long)i * r - letzte.Bis.X, (long)j * r - letzte.Bis.Y) is { Y: >= Kaikante } b ? b.X : int.MaxValue;
                    if (links is not (> 0 and <= Rand) && rechts is not (> 0 and <= Rand)) continue;
                    _h[j * n + i] = Math.Max(_h[j * n + i], Oben);
                    _fest[j * n + i] = true;
                }
        }
        _mauern.Add((mauer, voll));
    }

    private int Natur((int X, int Y) p) => Natur(p.X, p.Y);
    private int Natur(int x, int y) => (int)karte.NatuerlicheHoehe(x, y);

    /// <summary>Ebnet eine Fläche auf Kaihöhe. Falsch, wenn ein Teil davon im Wasser liegt.</summary>
    internal bool Ebne((int X, int Y)[] rand)
    {
        for (int i = 0; i < rand.Length; i++)
        {
            var (a, b) = (rand[i], rand[(i + 1) % rand.Length]);
            int teile = Math.Max(1, Linie.Abstand(a.X, a.Y, b.X, b.Y) / 10_000);
            for (int k = 0; k < teile; k++)
                if (!Trocken((int)(a.X + ((long)b.X - a.X) * k / teile), (int)(a.Y + ((long)b.Y - a.Y) * k / teile))) return false;
        }
        bool gut = true;
        var innen = new List<int>();
        Um(rand, (n, x, y) =>
        {
            if (!Geometrie.Innen(rand, x, y)) return;
            gut &= Trocken(x, y);
            innen.Add(n);
        });
        if (gut) foreach (int n in innen) (_h[n], _fest[n]) = (Oben, true);
        return gut;
    }

    /// <summary>Land ist, wo der Boden aus dem Wasser ragt, und alles hinter einer Kaimauer.</summary>
    private bool Trocken(int x, int y)
    {
        if (Hoehe(x, y) > 0) return true;
        int n = karte.Punkte, i = Math.Clamp(x / karte.Raster, 0, n - 2), j = Math.Clamp(y / karte.Raster, 0, n - 2);
        foreach (var (mauer, voll) in _mauern)
        {
            var (quer, daneben) = Hinter(mauer, x, y);
            if (quer < -500) continue;
            if (daneben <= 500 && quer <= 20_000 || quer > 20_000 && (voll[j * n + i] || voll[j * n + i + 1] || voll[j * n + n + i] || voll[j * n + n + i + 1])) return true;
        }
        return false;
    }

    /// <summary>Vor langen Stücken so weit, dass Schiffe dort drehen können, vor kleinen Ecken nur bis an die Wand.</summary>
    internal void BaggereVor(Kaiplatz k)
    {
        int weit = k.Laenge >= LangesStueck ? 90_000 : 15_000;
        Um(Feld(k, 0, -weit, k.Laenge, Kaikante), (n, x, y) =>
        {
            var (laengs, quer) = k.Achse.Hier((long)x - k.Von.X, (long)y - k.Von.Y);
            if (laengs < 0 || laengs > k.Laenge || quer < -weit || quer >= Kaikante || (_fest[n] && quer < -20_000)) return;
            foreach (var (mauer, _) in _mauern) if (Hinter(mauer, x, y) is { Quer: >= Kaikante and < Fuelltiefe, Daneben: 0 }) return; // hinter einer anderen Mauer oder Ecke
            _h[n] = Math.Min(_h[n], Tief);
            _fest[n] = false;
        });
    }

    /// <summary>Macht die Fahrrinne tief genug. Wo es das schon ist, ändert sich nichts.</summary>
    internal void BaggereWeg(Linie weg)
    {
        for (int s = 0; s <= weg.Laenge; s += 15_000)
        {
            var (mx, my) = weg.Ort(s);
            if (my < -Wegbreite || mx < 0 || mx > karte.Groesse || my > karte.Groesse) continue;
            Je(Math.Max(0, mx - Wegbreite), Math.Max(0, my - Wegbreite), mx + Wegbreite, Math.Max(0, my + Wegbreite), (n, x, y) =>
            {
                long dx = x - mx, dy = y - my;
                if (_h[n] <= Tief || _h[n] >= 0 || _fest[n] || dx * dx + dy * dy > (long)Wegbreite * Wegbreite) return;
                _h[n] = Tief;
            });
        }
    }
}
