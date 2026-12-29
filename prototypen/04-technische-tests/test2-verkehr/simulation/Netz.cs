using System;
using System.Collections.Generic;

namespace Portsim.Test2;

// Alles in ganzen Zahlen: Millimeter, Millisekunden, Tempo in mm/ms (= m/s). In diesem Ordner keine Kommazahlen, Test 3 prüft das.
public enum Art : byte { Strasse, Tor, Lade, Bruecke }

public struct Zufall
{
    public ulong Z;
    public Zufall(ulong start) { Z = start * 0x9E3779B97F4A7C15UL + 0xD1B54A32D192ED03UL; }
    public ulong Roh()
    {
        ulong x = Z += 0x9E3779B97F4A7C15UL;
        x = (x ^ (x >> 30)) * 0xBF58476D1CE4E5B9UL;
        x = (x ^ (x >> 27)) * 0x94D049BB133111EBUL;
        return x ^ (x >> 31);
    }
    public int Bis(int n) => (int)((Roh() >> 33) % (ulong)n);
    public int Zwischen(int a, int b) => a + Bis(b - a + 1);
}

/// Gerichtete Kanten mit einer oder mehreren Spuren. Eine Kante endet an einer Haltelinie vor der Kreuzung.
public sealed class Netz
{
    public const int Kreuzungsweg = 20_000;     // Weg über jede Kreuzung
    public const int VKreuz = 8;                // Tempo auf jeder Kreuzung, 29 km/h
    public const int VTerminal = 8, VHaupt = 14;
    public const int Luecke = 2_500;            // Abstand im Stand
    public const int Reaktion = 1_000;
    public const int Varianten = 4;             // vier leicht verschiedene Wegtabellen, damit nicht alle denselben Weg nehmen
    public const int Gruenzeit = 30_000, Gelbzeit = 3_000;

    public int Knoten, Kanten, Spuren, Ziele;
    public int[] KVon, KNach, KLaenge, KTempo, KSpuren, KErste, KDienstMin, KDienstMax, KPhase, KBezirk, KZiel, KGegen;
    public Art[] KArt;
    public byte[] KWinkelAb, KWinkelAn;
    public string[] KName;
    public int[] SKante, SNr, SLaenge, STempo;
    public int[] NPhasen, NVersatz;
    public int[][] NAb;
    public int[] ZielKante;
    public int[][] BezirkZiele;
    public int[][] Nah;                         // je Ladeplatz die 20 nächsten im selben Bezirk
    public ushort[] Weg;                        // [Variante * Knoten * Ziele] -> nächste Kante
    public int[] Nachbar;                       // Bezirk -> Bezirk auf derselben Uferseite
    public int[] Ufer;                          // Bezirk -> Ufer
    public int Bezirke;
    public int UmlandAb = int.MaxValue;         // ab diesem Bezirk Umland: Dort ist kein Fahrzeug zu Hause
    public int AnteilEigen, AnteilUfer;         // Promille der Fahrten zu nahen Plätzen im eigenen Bezirk und am eigenen Ufer, Rest über die Brücke

    // ---- Aufbau
    readonly List<(int von, int nach, int laenge, int tempo, int spuren, int wAb, int wAn, Art art, int dMin, int dMax, int bezirk, string name)> _k = new();
    readonly List<bool> _ampel = new();
    readonly List<int> _ufer = new();

    int N(bool ampel = false) { _ampel.Add(ampel); return _ampel.Count - 1; }
    void Einbahn(int a, int b, int laenge, int tempo, int spuren, int wAb, int wAn, Art art, int dMin, int dMax, int bezirk, string name)
        => _k.Add((a, b, laenge, tempo, spuren, wAb, wAn, art, dMin, dMax, bezirk, name));
    /// Winkel in Sechzehnteln, gegen den Uhrzeigersinn: 0 Ost, 4 Nord, 8 West, 12 Süd
    void Beide(int a, int b, int laenge, int tempo, int spuren, int winkel, Art art, int bezirk, string name)
    {
        int g = (winkel + 8) & 15;
        Einbahn(a, b, laenge, tempo, spuren, winkel, g, art, 0, 0, bezirk, name + " hin");
        Einbahn(b, a, laenge, tempo, spuren, g, winkel, art, 0, 0, bezirk, name + " zurück");
    }

    /// Raster aus Fahrgassen, in jedem Feld eine Ladekante mit mehreren Spuren
    int[,] Raster(int zeilen, int spalten, int dx, int dy, int gassenspuren, int ladespuren, int bezirk, string name, int dMin, int dMax)
    {
        var n = new int[zeilen, spalten];
        for (int z = 0; z < zeilen; z++) for (int s = 0; s < spalten; s++) n[z, s] = N();
        for (int z = 0; z < zeilen; z++) for (int s = 0; s < spalten; s++)
        {
            if (s + 1 < spalten) Beide(n[z, s], n[z, s + 1], dx, VTerminal, gassenspuren, 0, Art.Strasse, bezirk, $"{name} Gasse {z}/{s} Ost");
            if (z + 1 < zeilen) Beide(n[z, s], n[z + 1, s], dy, VTerminal, gassenspuren, 4, Art.Strasse, bezirk, $"{name} Gasse {z}/{s} Nord");
            if (s + 1 < spalten && z + 1 < zeilen)
            {   // abwechselnd gerichtet
                if (((z + s) & 1) == 0) Einbahn(n[z, s], n[z + 1, s + 1], dx, VTerminal, ladespuren, 2, 10, Art.Lade, dMin, dMax, bezirk, $"{name} Block {z}/{s}");
                else Einbahn(n[z + 1, s + 1], n[z, s], dx, VTerminal, ladespuren, 10, 2, Art.Lade, dMin, dMax, bezirk, $"{name} Block {z}/{s}");
            }
        }
        return n;
    }

    void Einfahrt(int a, int b, int winkel, int richtung, string name)
    {
        Einbahn(a, b, 200_000, VTerminal, 2, winkel, (richtung + 8) & 15, Art.Strasse, 0, 0, -1, name + " hin");
        Einbahn(b, a, 200_000, VTerminal, 2, (richtung + 8) & 15, winkel, Art.Strasse, 0, 0, -1, name + " zurück");
    }

    /// Hafen mit vier Terminals an zwei Ufern, zwei Umlandgebieten, Toren, Ampeln und einer Brücke. Größe 1 bis 4 vergrößert die Terminals.
    static Netz Bauen(int groesse)
    {
        var h = new Netz();
        int G(int a, int b, int c, int d) => groesse switch { 1 => a, 2 => b, 3 => c, _ => d };
        int zeilen = G(5, 8, 11, 22), spalten = G(6, 9, 13, 26), tore = G(1, 2, 3, 6), hauptspuren = G(3, 4, 5, 6), brueckenspuren = G(1, 1, 2, 3);
        int uz = G(3, 4, 6, 8), us = G(5, 7, 9, 12);
        string[] ufername = { "Nordufer", "Südufer" };
        int jeTerminal = tore * 2;                             // Hauptknoten je Terminal: Einfahrt und Ausfahrt
        int laenge = 2 * jeTerminal + 1;                       // in der Mitte die Brücke
        var haupt = new int[2, laenge];
        for (int u = 0; u < 2; u++)
        {
            for (int i = 0; i < laenge; i++) haupt[u, i] = h.N(true);
            for (int i = 0; i + 1 < laenge; i++) h.Beide(haupt[u, i], haupt[u, i + 1], 400_000, VHaupt, hauptspuren, 0, Art.Strasse, -1, $"Hauptstraße {ufername[u]} {i}");
        }
        h.Beide(haupt[0, jeTerminal], haupt[1, jeTerminal], 600_000, VHaupt, brueckenspuren, 12, Art.Bruecke, -1, "Brücke");
        for (int b = 0; b < 4; b++)
        {
            int u = b / 2, seite = b % 2, start = seite == 0 ? 0 : jeTerminal + 1;
            var n = h.Raster(zeilen, spalten, 200_000, 150_000, 2, 4, b, $"Terminal {b + 1}", 30_000, 90_000);
            h._ufer.Add(u);
            // Nordufer: Terminal liegt nördlich der Hauptstraße (Zeile 0 unten), Südufer: südlich (oberste Zeile)
            int zeile = u == 0 ? 0 : zeilen - 1, hin = u == 0 ? 4 : 12, an = u == 0 ? 12 : 4;
            for (int t = 0; t < tore; t++)
            {
                int sEin = (2 * t) * (spalten - 1) / (2 * tore - 1), sAus = (2 * t + 1) * (spalten - 1) / (2 * tore - 1);
                h.Einbahn(haupt[u, start + 2 * t], n[zeile, sEin], 150_000, VTerminal, 8, hin, an, Art.Tor, 10_000, 20_000, -1, $"Terminal {b + 1} Tor {t + 1} Einfahrt");
                int faedeln = h.N();                       // acht Torspuren fädeln ein, bevor die Ampel kommt
                h.Einbahn(n[zeile, sAus], faedeln, 100_000, VTerminal, 8, an, hin, Art.Tor, 5_000, 12_000, -1, $"Terminal {b + 1} Tor {t + 1} Ausfahrt");
                h.Einbahn(faedeln, haupt[u, start + 2 * t + 1], 150_000, VTerminal, hauptspuren, an, hin, Art.Strasse, 0, 0, -1, $"Terminal {b + 1} Tor {t + 1} Zufahrt zur Hauptstraße");
            }
        }
        for (int u = 0; u < 2; u++)
        {
            var n = h.Raster(uz, us, 200_000, 150_000, 2, 4, 4 + u, u == 0 ? "Umland West" : "Umland Ost", 30_000, 90_000);
            h._ufer.Add(u);
            // Verteiler ohne Ampel, von dort drei Einfahrten ins Umland
            int verteiler = h.N(), west = u == 0 ? 1 : 0; string name = u == 0 ? "West" : "Ost";
            h.Beide(u == 0 ? haupt[0, 0] : haupt[1, laenge - 1], verteiler, 500_000, VHaupt, hauptspuren, 8 * west, Art.Strasse, -1, $"Zubringer {name}");
            for (int i = 0; i < 3; i++)
                h.Einfahrt(verteiler, n[i * (uz - 1) / 2, west * (us - 1)], west == 1 ? 8 - i : i, 8 * west, $"Umlandzufahrt {name} {i + 1}");
        }
        h.AnteilEigen = G(910, 978, 986, 994); h.AnteilUfer = G(75, 17, 12, 5); h.UmlandAb = 4;
        h.Fertig();
        return h;
    }

    /// Absichtlich schlecht: ein enges Raster mit kurzen Gassen, je eine Spur, keine Ampeln, viel zu viele Fahrzeuge
    public static Netz Schlecht()
    {
        var h = new Netz();
        h.Raster(4, 4, 80_000, 60_000, 1, 1, 0, "Enges Terminal", 20_000, 60_000);
        h._ufer.Add(0);
        h.AnteilEigen = 1000; h.AnteilUfer = 0;
        h.Fertig();
        return h;
    }

    void Fertig()
    {
        Knoten = _ampel.Count; Kanten = _k.Count; Bezirke = _ufer.Count; Ufer = _ufer.ToArray();
        KVon = new int[Kanten]; KNach = new int[Kanten]; KLaenge = new int[Kanten]; KTempo = new int[Kanten]; KSpuren = new int[Kanten]; KErste = new int[Kanten];
        KDienstMin = new int[Kanten]; KDienstMax = new int[Kanten]; KPhase = new int[Kanten]; KBezirk = new int[Kanten]; KZiel = new int[Kanten]; KGegen = new int[Kanten];
        KArt = new Art[Kanten]; KWinkelAb = new byte[Kanten]; KWinkelAn = new byte[Kanten]; KName = new string[Kanten];
        NPhasen = new int[Knoten]; NVersatz = new int[Knoten]; NAb = new int[Knoten][];
        var ab = new List<int>[Knoten]; for (int i = 0; i < Knoten; i++) ab[i] = new();
        var punkte = new HashSet<int>();
        var ziele = new List<int>(); var bz = new List<int>[Bezirke]; for (int i = 0; i < Bezirke; i++) bz[i] = new();
        for (int k = 0; k < Kanten; k++)
        {
            var e = _k[k];
            KVon[k] = e.von; KNach[k] = e.nach; KLaenge[k] = e.laenge; KTempo[k] = e.tempo; KSpuren[k] = e.spuren; KErste[k] = Spuren; Spuren += e.spuren;
            KDienstMin[k] = e.dMin; KDienstMax[k] = e.dMax; KArt[k] = e.art; KBezirk[k] = e.bezirk; KName[k] = e.name;
            KWinkelAb[k] = (byte)(2 * e.wAb); KWinkelAn[k] = (byte)(2 * e.wAn + 1);   // Punkte auf dem Kreis um die Kreuzung, Rechtsverkehr
            if (!punkte.Add(e.von * 64 + KWinkelAb[k]) || !punkte.Add(e.nach * 64 + KWinkelAn[k])) throw new Exception("Zwei Kanten am selben Punkt: " + e.name);
            KZiel[k] = -1; KGegen[k] = -1;
            ab[e.von].Add(k);
            if (_ampel[e.nach]) KPhase[k] = NPhasen[e.nach]++;
            if (e.art == Art.Lade) { KZiel[k] = ziele.Count; ziele.Add(k); bz[e.bezirk].Add(ziele.Count - 1); }
        }
        for (int a = 0; a < Kanten; a++) foreach (int b in ab[KNach[a]]) if (KNach[b] == KVon[a] && KWinkelAb[b] == KWinkelAn[a] - 1) KGegen[a] = b;
        for (int i = 0; i < Knoten; i++) { NAb[i] = ab[i].ToArray(); NVersatz[i] = i * 7_000; if (NPhasen[i] < 2) NPhasen[i] = 0; }
        SKante = new int[Spuren]; SNr = new int[Spuren]; SLaenge = new int[Spuren]; STempo = new int[Spuren];
        for (int k = 0; k < Kanten; k++) for (int i = 0; i < KSpuren[k]; i++) { int s = KErste[k] + i; SKante[s] = k; SNr[s] = i; SLaenge[s] = KLaenge[k]; STempo[s] = KTempo[k]; }
        ZielKante = ziele.ToArray(); Ziele = ziele.Count;
        BezirkZiele = new int[Bezirke][]; for (int i = 0; i < Bezirke; i++) BezirkZiele[i] = bz[i].ToArray();
        Wege();
    }

    void Wege()
    {
        Weg = new ushort[Varianten * Knoten * Ziele];
        Array.Fill(Weg, ushort.MaxValue);
        var an = new List<int>[Knoten]; for (int i = 0; i < Knoten; i++) an[i] = new();
        for (int k = 0; k < Kanten; k++) if (KArt[k] != Art.Lade) an[KNach[k]].Add(k);
        var dauer = new long[Knoten]; var reihe = new PriorityQueue<int, (long, int)>();
        var fern = new long[Ziele, Ziele];
        for (int v = 0; v < Varianten; v++)
        {
            var kosten = new long[Kanten]; var z = new Zufall((ulong)(1000 + v));
            for (int k = 0; k < Kanten; k++) kosten[k] = (long)KLaenge[k] / KTempo[k] * z.Zwischen(80, 120) / 100 + 8_000 + (KArt[k] == Art.Tor ? 300_000 : 0);
            for (int ziel = 0; ziel < Ziele; ziel++)
            {
                int ende = KVon[ZielKante[ziel]], basis = (v * Knoten) * Ziele + ziel;
                Array.Fill(dauer, long.MaxValue); dauer[ende] = 0; reihe.Clear(); reihe.Enqueue(ende, (0, ende));
                Weg[basis + ende * Ziele] = (ushort)ZielKante[ziel];
                while (reihe.TryDequeue(out int n, out var p))
                {
                    if (p.Item1 > dauer[n]) continue;
                    foreach (int k in an[n])
                    {
                        long d = dauer[n] + kosten[k]; int q = KVon[k];
                        if (d < dauer[q]) { dauer[q] = d; Weg[basis + q * Ziele] = (ushort)k; reihe.Enqueue(q, (d, q)); }
                    }
                }
                for (int n = 0; n < Knoten; n++) if (dauer[n] == long.MaxValue) throw new Exception("Ziel nicht erreichbar");
                if (v == 0) for (int a = 0; a < Ziele; a++) fern[a, ziel] = dauer[KNach[ZielKante[a]]];
            }
        }
        Nahziele(fern);
    }

    static readonly Dictionary<int, Netz> _fertig = new();
    public static Netz Hafen(int groesse) { if (!_fertig.TryGetValue(groesse, out var n)) _fertig[groesse] = n = Bauen(groesse); return n; }

    void Nahziele(long[,] fern)
    {
        Nah = new int[Ziele][];
        for (int a = 0; a < Ziele; a++)
        {
            var l = new List<int>(BezirkZiele[KBezirk[ZielKante[a]]]); l.Remove(a); int von = a;
            l.Sort((x, y) => fern[von, x] != fern[von, y] ? fern[von, x].CompareTo(fern[von, y]) : x.CompareTo(y));
            Nah[a] = l.GetRange(0, Math.Min(20, l.Count)).ToArray();
        }
    }

    public long SpurKm() { long s = 0; for (int i = 0; i < Spuren; i++) s += SLaenge[i]; return s / 1_000_000; }

    public bool Gruen(int kante, long t)
    {
        int n = KNach[kante], p = NPhasen[n]; if (p == 0) return true;
        long x = (t + NVersatz[n]) % (p * Gruenzeit);
        return x / Gruenzeit == KPhase[kante] && x % Gruenzeit < Gruenzeit - Gelbzeit;
    }
    public long NaechstesGruen(int kante, long t)
    {
        int n = KNach[kante], p = NPhasen[n]; long um = p * Gruenzeit, x = (t + NVersatz[n]) % um, start = (long)KPhase[kante] * Gruenzeit;
        long d = start - x; if (d <= 0) d += um; return t + d;
    }

    /// Schneiden sich zwei Wege über die Kreuzung? Von Spur a nach b, von Spur c nach d.
    public bool Konflikt(int a, int b, int c, int d)
    {
        if (a == c) return false;                       // hintereinander, Abstand regelt das Folgen
        if (b == d) return true;
        int ka = SKante[a], kb = SKante[b], kc = SKante[c], kd = SKante[d];
        if (ka != kc && kb == kd) return true;
        int start = KWinkelAn[ka];
        int ob = (KWinkelAb[kb] - start) & 31, od = (KWinkelAb[kd] - start) & 31;
        if (ka == kc)
        {   // nebeneinander: Spur 0 ist rechts. Rechts startend darf nicht weiter links herauskommen
            int links = SNr[a] - SNr[c], ziel = ob != od ? ob - od : SNr[b] - SNr[d];
            return (links > 0) != (ziel > 0);
        }
        int oc = (KWinkelAn[kc] - start) & 31;
        return (oc < ob) != (od < ob);
    }
}
