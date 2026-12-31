using System;

namespace Portsim.Betrieb;

/// <summary>Winkel und Wurzeln ohne Kommazahlen. Eine volle Drehung sind 65.536 Teile, Strecken sind Millimeter.</summary>
public static class Zahl
{
    public const int Voll = 65536, Halb = 32768, Viertel = 16384;
    /// <summary>1,0 bei Sinus und Kosinus.</summary>
    public const int Bits = 20;
    /// <summary>Winkelteile je Bogenmaß 1, mal 1.000.</summary>
    public const long JeBogenTausend = 10_430_378;

    private static readonly int[] Tafel = Baue();

    private static int[] Baue()
    {
        // Pi mit 61 Stellen hinter dem Komma, Sinus als Reihe
        Int128 pi = 0x6487ED5110B4611AL;
        var t = new int[Voll];
        for (int i = 0; i <= Viertel; i++)
        {
            Int128 x = pi * i / Halb, x2 = x * x >> 61, glied = x, summe = x;
            for (int k = 1; k < 14; k++)
            {
                glied = -(glied * x2 >> 61) / (2 * k * (2 * k + 1));
                summe += glied;
            }
            int s = (int)((summe + ((Int128)1 << 40)) >> 41);
            t[i] = s;
            t[Halb - i] = s;
            t[(Halb + i) % Voll] = -s;
            t[(Voll - i) % Voll] = -s;
        }
        return t;
    }

    public static int Sin(int w) => Tafel[w & 65535];
    public static int Cos(int w) => Tafel[(w + Viertel) & 65535];

    /// <summary>Strecke mal Sinus oder Kosinus, gerundet.</summary>
    public static int Mal(long strecke, int f) => (int)((strecke * f + (1L << (Bits - 1))) >> Bits);

    /// <summary>Kürzester Unterschied zweier Winkel, von -32.768 bis 32.767.</summary>
    public static int Diff(int a, int b) => (short)(a - b);

    public static long Wurzel(long n)
    {
        if (n <= 0) return 0;
        ulong z = (ulong)n, r = 0, bit = 1UL << 62;
        while (bit > z) bit >>= 2;
        while (bit != 0)
        {
            if (z >= r + bit) { z -= r + bit; r = (r >> 1) + bit; }
            else r >>= 1;
            bit >>= 2;
        }
        return (long)r;
    }

    /// <summary>Richtung eines Pfeils.</summary>
    public static int Winkel(long dx, long dy)
    {
        long ax = Math.Abs(dx), ay = Math.Abs(dy);
        if (ax == 0 && ay == 0) return 0;
        int von = 0, bis = Viertel;
        while (von < bis)
        {
            int m = (von + bis + 1) >> 1;
            if (ax * Tafel[m] <= ay * Tafel[Viertel - m]) von = m; else bis = m - 1;
        }
        if (von < Viertel)
        {
            // Der nähere der beiden Nachbarn
            long unten = ay * Tafel[Viertel - von] - ax * Tafel[von], oben = ax * Tafel[von + 1] - ay * Tafel[Viertel - von - 1];
            if (oben < unten) von++;
        }
        if (dx < 0) von = Halb - von;
        if (dy < 0) von = -von;
        return von & 65535;
    }

    public static long Rund(long a, long b) => a >= 0 ? (a + b / 2) / b : -((-a + b / 2) / b);
}

/// <summary>Eigener Zufall mit festem Startwert.</summary>
public sealed class Zufall(long startwert)
{
    private long _stand = startwert;
    public long Stand => _stand;

    public int Unter(int grenze)
    {
        ulong z = unchecked((ulong)(_stand += unchecked((long)0x9E3779B97F4A7C15UL)));
        z = unchecked((z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL);
        z = unchecked((z ^ (z >> 27)) * 0x94D049BB133111EBUL);
        return (int)((z ^ (z >> 31)) % (ulong)grenze);
    }

    public int Zwischen(int von, int bis) => von + Unter(bis - von + 1);
}

/// <summary>Prüfsumme über den Zustand, Wert für Wert.</summary>
public struct Pruefsumme
{
    private ulong _h;
    public Pruefsumme() => _h = 14695981039346656037UL;
    public void Wert(long w)
    {
        unchecked
        {
            _h = (_h ^ (ulong)w) * 1099511628211UL;
            _h ^= _h >> 29;
        }
    }
    public readonly ulong Ergebnis => _h;
}

[System.Runtime.CompilerServices.InlineArray(8)]
public struct Worte { private ulong _erstes; }

/// <summary>Bis zu 512 Halteplätze als Bitfeld.</summary>
public struct Menge
{
    public const int Groesse = 512, Teile = Groesse / 64;
    private Worte _w;
    public void Setze(int i) => _w[i >> 6] |= 1UL << (i & 63);
    public void Loesche(int i) => _w[i >> 6] &= ~(1UL << (i & 63));
    public readonly bool Hat(int i) => (_w[i >> 6] >> (i & 63) & 1) != 0;
    /// <summary>Die kleinste gemeinsame Nummer, -1 wenn es keine gibt.</summary>
    public readonly int Gemeinsam(in Menge m)
    {
        for (int k = 0; k < Teile; k++) if ((_w[k] & m._w[k]) is not 0 and var b) return k * 64 + System.Numerics.BitOperations.TrailingZeroCount(b);
        return -1;
    }
    public void Vereinige(in Menge m) { for (int k = 0; k < Teile; k++) _w[k] |= m._w[k]; }
    public readonly bool Trifft(in Menge m)
    {
        for (int k = 0; k < Teile; k++) if ((_w[k] & m._w[k]) != 0) return true;
        return false;
    }
    /// <summary>Wie viele Nummern in beiden stehen.</summary>
    public readonly int Gemeinsame(in Menge m)
    {
        int n = 0;
        for (int k = 0; k < Teile; k++) n += System.Numerics.BitOperations.PopCount(_w[k] & m._w[k]);
        return n;
    }
    public readonly ulong Teil(int k) => _w[k];
    public readonly bool Leer { get { for (int k = 0; k < Teile; k++) if (_w[k] != 0) return false; return true; } }
}
