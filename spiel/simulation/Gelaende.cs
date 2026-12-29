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

    private readonly List<(Kaiplatz Kai, int Tiefe)> _voll = [];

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

    /// <summary>Füllt hinter der Mauer auf, bis dort von Natur aus hohes Land liegt.</summary>
    internal void Fuelle(Kaiplatz k)
    {
        int tiefe = 0;
        for (int x = 0; ; x = Math.Min(x + 10_000, k.Laenge))
        {
            var (vx, vy) = k.Achse.Ab(k.Von, x, -20_000);
            if (Natur(vx, vy) > -500) throw new Baufehler("Vor der Kaimauer ist Land. Das Wasser muss auf ihrer rechten Seite liegen, von Anfang nach Ende gesehen.", k.Werk);
            int y = 0;
            while (y <= Fuelltiefe && Natur(k.Achse.Ab(k.Von, x, y)) < Oben - 200) y += 5_000;
            if (y > Fuelltiefe) throw new Baufehler($"Hinter der Kaimauer kommt auf {Fuelltiefe / 1000} m kein Land.", k.Werk);
            tiefe = Math.Max(tiefe, y);
            if (x == k.Laenge) break;
        }
        _voll.Add((k, tiefe + 10_000));
        Um(Feld(k, -Rand, 0, k.Laenge + Rand, tiefe + 10_000), (n, x, y) =>
        {
            var (laengs, quer) = k.Achse.Hier((long)x - k.Von.X, (long)y - k.Von.Y);
            if (laengs < -Rand || laengs > k.Laenge + Rand || quer < Kaikante || quer > tiefe + 10_000) return;
            _h[n] = Math.Max(_h[n], Oben);
            _fest[n] = true;
        });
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
        foreach (var (k, tiefe) in _voll)
        {
            var (laengs, quer) = k.Achse.Hier((long)x - k.Von.X, (long)y - k.Von.Y);
            if (laengs >= -500 && laengs <= k.Laenge + 500 && quer >= -500 && quer <= tiefe) return true;
        }
        return false;
    }

    internal void BaggereVor(Kaiplatz k) => Um(Feld(k, 0, -90_000, k.Laenge, Kaikante), (n, x, y) =>
    {
        var (laengs, quer) = k.Achse.Hier((long)x - k.Von.X, (long)y - k.Von.Y);
        if (laengs < 0 || laengs > k.Laenge || quer < -90_000 || quer >= Kaikante || (_fest[n] && quer < -20_000)) return;
        _h[n] = Math.Min(_h[n], Tief);
        _fest[n] = false;
    });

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
