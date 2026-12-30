using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Portsim.Fahrversuch.Programm;

namespace Portsim.Umbauversuch.Programm;

internal static class Messen
{
    private const int Faktor = 30, TakteJeSekunde = Faktor * 1000 / Welt.TaktMs;

    /// <summary>500 Fahrzeuge auf fünf Flächen, ohne Umbau, alles auf einem Kern: Was kostet eine Sekunde echter Zeit bei Faktor 30?</summary>
    public static void Rechenzeit(int jeFlaeche, int stunden)
    {
        Eiche();
        long vorher = GC.GetTotalMemory(true);
        var l = new Mehrkern(Mehrkern.Ueblich);
        var welten = Enumerable.Range(1, 5).Select(i => new Betrieb(new Auftrag("normal", jeFlaeche, i), null, l) { Bauen = false }).ToList();
        // Die kürzeren Wege sofort, damit nur der Betrieb gemessen wird
        foreach (var b in welten) while (b.Welt.Zaehler.Nachgebessert == 0) b.Schritt();
        for (int h = 0; h < stunden; h++)
        {
            var je = new List<double>();
            for (int s = 0; s < 7200 / TakteJeSekunde; s++)
            {
                double t = Gerechnet();
                for (int k = 0; k < TakteJeSekunde; k++) foreach (var b in welten) b.Schritt();
                je.Add(Gerechnet() - t);
            }
            Console.WriteLine($"Spielstunde {h + 1}: {welten.Sum(b => b.Welt.Fahrzeuge.Count)} Fahrzeuge, {welten.Sum(b => b.Welt.Fahrzeuge.Count(f => f.Faehrt))} unterwegs. Von 1000 ms bei Faktor {Faktor}: Mittel {je.Average():0} ms ({je.Average() / 10:0.0} % eines Kerns), Mitte {Laufen.P(je, 50):0} ms, schlechteste Sekunde {je.Max():0} ms");
        }
        Console.WriteLine($"  fünfmal Fläche normal: Speicher {(GC.GetTotalMemory(true) - vorher) / 1_000_000} MB");
        GC.KeepAlive(welten);
    }

    /// <summary>Die fünf verschiedenen Testflächen zugleich, nach einer Stunde Betrieb.</summary>
    public static void Speicher()
    {
        long vorher = GC.GetTotalMemory(true), bisher = vorher;
        var l = new Mehrkern(Mehrkern.Ueblich);
        var welten = new List<Betrieb>();
        foreach (string name in Grundriss.Namen)
        {
            var b = new Betrieb(new Auftrag(name, Auftrag.Ueblich(name), 1), null, l) { Bauen = false };
            for (int i = 0; i < 7200; i++) b.Schritt();
            welten.Add(b);
            long jetzt = GC.GetTotalMemory(true);
            Console.WriteLine($"  {name}: {(jetzt - bisher) / 1_000_000} MB");
            bisher = jetzt;
        }
        Console.WriteLine($"Fünf Testflächen zusammen {(bisher - vorher) / 1_000_000} MB, davon Werkbänke für die Suche {Werkbankgroesse(l)} MB. Ganzes Programm {Process.GetCurrentProcess().PrivateMemorySize64 / 1_000_000} MB");
        GC.KeepAlive(welten);
    }

    private static long Werkbankgroesse(Mehrkern l)
    {
        long mit = GC.GetTotalMemory(true);
        l.Alle_.Clear();
        return (mit - GC.GetTotalMemory(true)) / 1_000_000;
    }

    /// <summary>
    /// Wie im Spiel: fünf Flächen mit zusammen 500 Fahrzeugen laufen in Echtzeit mit Faktor 30, auf einer wird ununterbrochen umgebaut, die Wege entstehen nebenher.
    /// Gemessen wird jeder einzelne Takt. Was dabei länger dauert als sonst, sieht der Spieler als Ruckeln.
    /// </summary>
    public static void Echtzeit(string name, int sekunden)
    {
        Eiche();
        var l = new Mehrkern(Mehrkern.Ueblich);
        var welten = Enumerable.Range(1, 5).Select(i => new Betrieb(new Auftrag(i == 1 ? name : "normal", i == 1 ? Math.Max(60, Auftrag.Ueblich(name)) : 110, i), null, l) { Bauen = false }).ToList();
        foreach (var b in welten) while (b.Welt.Zaehler.Nachgebessert == 0) b.Schritt();
        foreach (bool bauen in new[] { false, true })
        {
            welten[0].Bauen = bauen;
            var takte = new List<double>();
            var rechen = new List<double>();
            double gewartet = welten[0].Hintergrund.Gewartet;
            int bauten = welten[0].Fertig.Count;
            int gc = GC.CollectionCount(2);
            var uhr = Stopwatch.StartNew();
            for (long n = 0; n < (long)sekunden * TakteJeSekunde; n++)
            {
                double soll = n * 1000.0 / TakteJeSekunde;
                while (uhr.Elapsed.TotalMilliseconds < soll) Thread.Sleep(1);
                long t = Stopwatch.GetTimestamp();
                double g = Gerechnet();
                foreach (var b in welten) b.Schritt();
                takte.Add(Stopwatch.GetElapsedTime(t).TotalMilliseconds);
                rechen.Add(Gerechnet() - g);
            }
            Console.WriteLine($"{name}, {(bauen ? "mit Umbauten" : "ohne Umbau")}: {sekunden} s in Echtzeit, {welten.Sum(b => b.Welt.Fahrzeuge.Count)} Fahrzeuge. Ein Takt aller fünf Flächen: Mitte {Laufen.P(takte, 50):0.0} ms, 99 % {Laufen.P(takte, 99):0.0} ms, 99,9 % {Laufen.P(takte, 99.9):0.0} ms, längster {takte.Max():0.0} ms, über 50 ms {takte.Count(x => x > 50)}");
            Console.WriteLine($"  davon selbst gerechnet: Mitte {Laufen.P(rechen, 50):0.0} ms, 99 % {Laufen.P(rechen, 99):0.0} ms, längster {rechen.Max():0.0} ms, im Mittel {rechen.Average() * TakteJeSekunde / 10:0.0} % eines Kerns. Der Rest ist fremde Last auf dem Rechner.");
            if (bauen) Console.WriteLine($"  {welten[0].Fertig.Count - bauten} Umbauten, auf Wege gewartet {welten[0].Hintergrund.Gewartet - gewartet:0} ms, Wege wieder da: Mitte {Laufen.P(welten[0].Hintergrund.Dauer, 50):0} ms, längste {Laufen.P(welten[0].Hintergrund.Dauer, 100):0} ms, große Speicherreinigungen {GC.CollectionCount(2) - gc}");
        }
    }

    /// <summary>
    /// Reine Rechenzeit dieses Threads in ms. Die Uhr allein zählt mit, wenn ein fremdes Programm den Kern belegt. Nur unter Windows, sonst die Uhr.
    /// </summary>
    private static double Gerechnet() => OperatingSystem.IsWindows() && QueryThreadCycleTime(GetCurrentThread(), out ulong z) ? z / _jeMs : Stopwatch.GetTimestamp() * 1000.0 / Stopwatch.Frequency;
    [System.Runtime.InteropServices.DllImport("kernel32")] private static extern IntPtr GetCurrentThread();
    [System.Runtime.InteropServices.DllImport("kernel32")] private static extern bool QueryThreadCycleTime(IntPtr t, out ulong takte);
    private static double _jeMs = 1;

    private static void Eiche()
    {
        // Das größte Verhältnis aus vielen kurzen Proben ist das ungestörte
        double beste = 0;
        for (int i = 0; i < 200; i++)
        {
            double a = Gerechnet();
            long t = Stopwatch.GetTimestamp();
            while (Stopwatch.GetElapsedTime(t).TotalMilliseconds < 1) { }
            beste = Math.Max(beste, (Gerechnet() - a) / Stopwatch.GetElapsedTime(t).TotalMilliseconds);
        }
        _jeMs = beste;
    }

    private sealed class MitKommazahl { public double Wert(int x) => x * 0.5; }

    /// <summary>Baut absichtlich Fehler ein. Jeder muss auffallen.</summary>
    public static int Gegenprobe()
    {
        int schlecht = 0;
        void Pruefe(string was, bool gefunden) { Console.WriteLine($"{(gefunden ? "gefunden" : "NICHT GEFUNDEN")}: {was}"); if (!gefunden) schlecht++; }
        (Betrieb B, Pruefer P) Neu(long start = 1)
        {
            var b = new Betrieb(new Auftrag("eng", 20, start)) { Bauen = false };
            var p = new Pruefer(b.Welt);
            for (int i = 0; i < 1500; i++) { b.Schritt(); p.Takt(); }
            return (b, p);
        }
        var (b, p) = Neu();
        var w = b.Welt;
        Pruefe("vorher ist alles in Ordnung", p.Zusammenstoesse + p.Hindernis + p.Spruenge + p.ZuSchnell + p.Aufgetaucht + p.Verschwunden == 0);
        var a = w.Fahrzeuge.First(f => f.Art.Nummer == Fahrzeugart.Lkw);
        var c = w.Fahrzeuge.First(f => f.Art.Nummer == Fahrzeugart.Zug);
        a.Lage = c.Lage with { X = c.Lage.X + 2000, Y = c.Lage.Y + 1500 };
        p.Takt();
        Pruefe("Lkw steht in einer Zugmaschine", p.Zusammenstoesse > 0);
        Pruefe("Lkw ist gesprungen", p.Spruenge > 0);
        var stapel = w.Feste.First(h => h.Was == "Stapel");
        a.Lage = new Lage(stapel.X, stapel.Y, 0, 0);
        p.Takt();
        Pruefe("Lkw steht im Containerstapel", p.Hindernis > 0);

        // Neue Mauern genau auf ein stehendes Fahrzeug
        (b, p) = Neu();
        a = b.Welt.Fahrzeuge.First(f => !f.Faehrt);
        b.Welt.Mauere(new Rechteck(a.Lage.X, a.Lage.Y, 0, 2000, 2000, "Halle"));
        p.Takt();
        Pruefe("neue Halle steht auf einem parkenden Fahrzeug", p.Hindernis > 0);

        (b, p) = Neu();
        w = b.Welt;
        a = w.Fahrzeuge.First(f => f.Art.Nummer == Fahrzeugart.Lkw && f.Lage.X < 200_000);
        a.Lage = a.Lage with { X = a.Lage.X + 5000 };
        p.Takt();
        Pruefe("Lkw fährt 36 km/h", p.ZuSchnell > 0);
        w.Fahrzeuge.Remove(a);
        b.Schritt();
        p.Takt();
        Pruefe("Lkw verschwindet mitten auf der Fläche", p.Verschwunden > 0);
        Pruefe("Kommazahl in der Simulation", Waechter.Suche([typeof(MitKommazahl)]).Count > 0);
        Pruefe("anderer Startwert ändert die Prüfsumme", Neu(1).B.Welt.Summe() != Neu(2).B.Welt.Summe());
        Pruefe("andere Kernzahl ändert die Prüfsumme nicht", Mit(1) == Mit(4));
        return schlecht == 0 ? 0 : 1;

        static ulong Mit(int kerne)
        {
            var b = new Betrieb(new Auftrag("eng", 20, 5) { Kerne = kerne, Nachlauf = 200 });
            while (b.Fertig.Count < 3) b.Schritt();
            return b.Welt.Summe();
        }
    }
}
