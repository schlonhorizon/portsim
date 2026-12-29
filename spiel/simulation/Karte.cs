using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Portsim.Simulation;

/// <summary>
/// Das Gelände in Millimetern: x nach Osten, y nach Norden, Höhe 0 ist der Wasserspiegel.
/// Die Küste steht als Linie in der Kartendatei, daraus entsteht ein Höhenraster. Das Raster ist Teil des Zustands,
/// weil der Spieler es später verändert.
/// </summary>
public sealed class Karte
{
    private readonly (long X, long Y)[][] _land;
    private readonly (int Abstand, int Tiefe)[] _tiefen;
    private readonly int _landhoehe, _ufer;
    private readonly int[] _hoehen;

    public string Name { get; }
    public int Breitengrad { get; }

    /// <summary>Kantenlänge der spielbaren Fläche in mm.</summary>
    public int Groesse { get; }

    /// <summary>Abstand der Rasterpunkte in mm.</summary>
    public int Raster { get; }

    /// <summary>Rasterpunkte je Kante.</summary>
    public int Punkte { get; }

    private Karte(string name, int breitengrad, int groesse, int raster, int landhoehe, int ufer, (int, int)[] tiefen, (long, long)[][] land)
    {
        Name = name;
        Breitengrad = breitengrad;
        Groesse = groesse;
        Raster = raster;
        Punkte = groesse / raster + 1;
        _landhoehe = landhoehe;
        _ufer = ufer;
        _tiefen = tiefen;
        _land = land;
        _hoehen = new int[Punkte * Punkte];
        for (int j = 0; j < Punkte; j++)
            for (int i = 0; i < Punkte; i++)
                _hoehen[j * Punkte + i] = NatuerlicheHoehe((long)i * raster, (long)j * raster);
    }

    public static Karte Lies(string json)
    {
        using var d = JsonDocument.Parse(json);
        var w = d.RootElement;
        int M(string name) => checked(w.GetProperty(name).GetInt32() * 1000);
        var tiefen = w.GetProperty("tiefen").EnumerateArray().Select(t => (t[0].GetInt32() * 1000, t[1].GetInt32() * 1000)).ToArray();
        var land = w.GetProperty("land").EnumerateArray()
            .Select(v => v.EnumerateArray().Select(p => (p[0].GetInt32() * 1000L, p[1].GetInt32() * 1000L)).ToArray()).ToArray();
        if (land.Any(v => v.Length < 3)) throw new InvalidDataException("land: jede Fläche braucht mindestens drei Punkte");
        land = land.Select(v => Runde(Runde(v))).ToArray();
        int groesse = M("groesse"), raster = M("raster"), ufer = M("ufer");
        if (raster < 1000 || groesse < raster || groesse % raster != 0) throw new InvalidDataException("groesse muss ein Vielfaches von raster sein");
        if (ufer < 1) throw new InvalidDataException("ufer muss größer als 0 sein");
        if (tiefen.Length == 0 || tiefen[0].Item1 != 0) throw new InvalidDataException("tiefen muss bei Abstand 0 beginnen");
        for (int i = 1; i < tiefen.Length; i++)
            if (tiefen[i].Item1 <= tiefen[i - 1].Item1) throw new InvalidDataException("tiefen: Abstände müssen wachsen");
        return new Karte(w.GetProperty("name").GetString() ?? "", w.GetProperty("breitengrad").GetInt32(), groesse, raster, M("landhoehe"), ufer, tiefen, land);
    }

    /// <summary>Schneidet jede Ecke bei einem und drei Vierteln der Kanten ab. Zweimal angewandt wirkt die Küste rund.</summary>
    private static (long, long)[] Runde((long X, long Y)[] v)
    {
        var neu = new (long, long)[v.Length * 2];
        for (int i = 0; i < v.Length; i++)
        {
            var a = v[i];
            var b = v[(i + 1) % v.Length];
            neu[2 * i] = ((3 * a.X + b.X) / 4, (3 * a.Y + b.Y) / 4);
            neu[2 * i + 1] = ((a.X + 3 * b.X) / 4, (a.Y + 3 * b.Y) / 4);
        }
        return neu;
    }

    public int Rasterhoehe(int i, int j) => _hoehen[j * Punkte + i];

    /// <summary>Höhe an einer beliebigen Stelle der spielbaren Fläche, zwischen den Rasterpunkten ausgemittelt.</summary>
    public int Hoehe(int x, int y)
    {
        x = Math.Clamp(x, 0, Groesse);
        y = Math.Clamp(y, 0, Groesse);
        int i = Math.Min(x / Raster, Punkte - 2), j = Math.Min(y / Raster, Punkte - 2);
        long u = x - (long)i * Raster, v = y - (long)j * Raster, r = Raster;
        long unten = Rasterhoehe(i, j) * (r - u) + Rasterhoehe(i + 1, j) * u;
        long oben = Rasterhoehe(i, j + 1) * (r - u) + Rasterhoehe(i + 1, j + 1) * u;
        return (int)((unten * (r - v) + oben * v) / (r * r));
    }

    /// <summary>Höhe laut Kartendatei, ohne Umbauten. Gilt auch weit außerhalb der spielbaren Fläche.</summary>
    public int NatuerlicheHoehe(long x, long y)
    {
        bool land = false;
        long naechster = long.MaxValue;
        foreach (var v in _land)
        {
            land ^= Innen(v, x, y);
            for (int i = 0, k = v.Length - 1; i < v.Length; k = i++) naechster = Math.Min(naechster, AbstandQuadrat(v[k], v[i], x, y));
        }
        int abstand = (int)Math.Min(int.MaxValue, Wurzel(naechster));
        if (land) return (int)((long)_landhoehe * Math.Min(abstand, _ufer) / _ufer);
        for (int i = 1; i < _tiefen.Length; i++)
        {
            var (a0, t0) = _tiefen[i - 1];
            var (a1, t1) = _tiefen[i];
            if (abstand < a1) return -(int)(t0 + (long)(t1 - t0) * (abstand - a0) / (a1 - a0));
        }
        return -_tiefen[^1].Tiefe;
    }

    private static bool Innen((long X, long Y)[] v, long x, long y)
    {
        bool innen = false;
        for (int i = 0, k = v.Length - 1; i < v.Length; k = i++)
        {
            var (xi, yi) = v[i];
            var (xk, yk) = v[k];
            if (yi > y == yk > y) continue;
            // Liegt der Punkt links der Kante? Ohne Division, damit nichts gerundet wird
            long links = (xk - xi) * (y - yi) - (x - xi) * (yk - yi);
            if (yk > yi ? links > 0 : links < 0) innen = !innen;
        }
        return innen;
    }

    private static long AbstandQuadrat((long X, long Y) a, (long X, long Y) b, long x, long y)
    {
        long dx = b.X - a.X, dy = b.Y - a.Y, l2 = dx * dx + dy * dy;
        long nx = a.X, ny = a.Y;
        if (l2 > 0)
        {
            long t = Math.Clamp((x - a.X) * dx + (y - a.Y) * dy, 0, l2);
            // t/l2 in Tausendsteln eines Millimeters je Meter, das bleibt sicher im Zahlenbereich
            long anteil = t / Math.Max(1, l2 / 1_000_000);
            anteil = Math.Min(anteil, 1_000_000);
            nx += dx * anteil / 1_000_000;
            ny += dy * anteil / 1_000_000;
        }
        return (x - nx) * (x - nx) + (y - ny) * (y - ny);
    }

    /// <summary>Ganzzahlige Wurzel, abgerundet.</summary>
    public static long Wurzel(long n)
    {
        if (n < 2) return n;
        long x = 1L << ((64 - System.Numerics.BitOperations.LeadingZeroCount((ulong)n) + 1) / 2);
        while (true)
        {
            long y = (x + n / x) / 2;
            if (y >= x) return x;
            x = y;
        }
    }

    /// <summary>Hebt ein Rechteck auf eine Höhe an oder baggert es so tief aus. Baggern macht nie flacher.</summary>
    internal void Forme(Hafenplan.Flaeche f)
    {
        for (int j = Math.Max(0, (f.Y0 + Raster - 1) / Raster); j <= Math.Min(Punkte - 1, f.Y1 / Raster); j++)
            for (int i = Math.Max(0, (f.X0 + Raster - 1) / Raster); i <= Math.Min(Punkte - 1, f.X1 / Raster); i++)
            {
                ref int h = ref _hoehen[j * Punkte + i];
                h = f.Baggern ? Math.Min(h, f.Hoehe) : f.Hoehe;
            }
    }

    internal void Zustand(Ablage a)
    {
        a.Bereich("Gelände");
        a.Reihe(_hoehen);
    }
}
