using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Portsim.Fahrversuch.Programm;

internal static class Messen
{
    /// <summary>
    /// 500 Fahrzeuge auf fünf Flächen, alles auf einem Kern. Gemessen wird, wie viel Rechenzeit eine Sekunde echter Zeit bei Faktor 30 kostet.
    /// Kalt: Kein Weg ist bekannt, jede Suche zählt mit. Warm: Alle Wege sind vorgerechnet.
    /// </summary>
    public static void Rechenzeit(int flaechen, int jeFlaeche, int stunden)
    {
        const int faktor = 30, takteJeSekunde = faktor * 1000 / Welt.TaktMs;
        foreach (bool kalt in new[] { false, true })
        {
            Auftrag.Kalt = kalt;
            long vorher = GC.GetTotalMemory(true);
            var welten = new List<Welt>();
            var uhr = Stopwatch.StartNew();
            for (int i = 0; i < flaechen; i++) welten.Add(new Auftrag("normal", true, jeFlaeche, i + 1, 0).Baue());
            double bau = uhr.Elapsed.TotalSeconds;
            for (int h = 0; h < stunden; h++)
            {
                var je = new List<double>();
                long cpu0 = Environment.CpuUsage.TotalTime.Ticks;
                for (int s = 0; s < 7200 / takteJeSekunde; s++)
                {
                    long t = Stopwatch.GetTimestamp();
                    for (int k = 0; k < takteJeSekunde; k++) foreach (var w in welten) w.Schritt();
                    je.Add(Stopwatch.GetElapsedTime(t).TotalMilliseconds);
                }
                double cpu = TimeSpan.FromTicks(Environment.CpuUsage.TotalTime.Ticks - cpu0).TotalMilliseconds / je.Count;
                je.Sort();
                Console.WriteLine($"{(kalt ? "kalt" : "warm")}, Spielstunde {h + 1}: {welten.Sum(w => w.Fahrzeuge.Count)} Fahrzeuge, {welten.Sum(w => w.Fahrzeuge.Count(f => f.Faehrt))} unterwegs. "
                    + $"Von 1000 ms bei Faktor {faktor}: Mittel {je.Average():0} ms ({je.Average() / 10:0.0} % eines Kerns), mittlere {je[je.Count / 2]:0} ms, schlechteste Sekunde {je[^1]:0} ms, alle Kerne zusammen {cpu:0} ms, neue Suchen {welten.Sum(w => w.Wege.Suche.Suchen)}");
            }
            Console.WriteLine($"  Aufbau {bau:0.0} s, Speicher {(GC.GetTotalMemory(true) - vorher) / 1_000_000} MB, bekannte Wege {welten.Sum(w => w.Wege.Anzahl)}");
        }
    }

    private sealed class MitKommazahl { public double Wert(int x) => x * 0.5; }

    /// <summary>Baut absichtlich Fehler ein. Jeder muss auffallen.</summary>
    public static int Gegenprobe()
    {
        int schlecht = 0;
        void Pruefe(string was, bool gefunden) { Console.WriteLine($"{(gefunden ? "gefunden" : "NICHT GEFUNDEN")}: {was}"); if (!gefunden) schlecht++; }
        (Welt W, Pruefer P) Neu()
        {
            var w = new Auftrag("eng", true, 20, 1, 0).Baue();
            var p = new Pruefer(w);
            for (int i = 0; i < 2000; i++) { w.Schritt(); p.Takt(); }
            return (w, p);
        }
        var (w, p) = Neu();
        Pruefe("vorher ist alles in Ordnung", p.Zusammenstoesse + p.Hindernis + p.Spruenge + p.ZuSchnell + p.Aufgetaucht + p.Verschwunden == 0);
        var a = w.Fahrzeuge.First(f => f.Art.Nummer == Fahrzeugart.Lkw);
        var b = w.Fahrzeuge.First(f => f.Art.Nummer == Fahrzeugart.Zug);
        var echt = a.Lage;
        a.Lage = b.Lage with { X = b.Lage.X + 2000, Y = b.Lage.Y + 1500 };
        p.Takt();
        Pruefe("Lkw steht in einer Zugmaschine", p.Zusammenstoesse > 0);
        Pruefe("Lkw ist gesprungen", p.Spruenge > 0);
        var stapel = w.Flaeche.Hindernisse.First(h => h.Was == "Stapel");
        a.Lage = new Lage(stapel.X, stapel.Y, 0, 0);
        p.Takt();
        Pruefe("Lkw steht im Containerstapel", p.Hindernis > 0);
        a.Lage = echt;
        (w, p) = Neu();
        a = w.Fahrzeuge.First(f => f.Art.Nummer == Fahrzeugart.Lkw && f.Lage.X < 200_000);
        a.Lage = a.Lage with { X = a.Lage.X + 5000 };
        p.Takt();
        Pruefe("Lkw fährt 36 km/h", p.ZuSchnell > 0);
        w.Fahrzeuge.Remove(a);
        w.Schritt();
        p.Takt();
        Pruefe("Lkw verschwindet mitten auf der Fläche", p.Verschwunden > 0);
        Pruefe("Kommazahl in der Simulation", Waechter.Suche([typeof(MitKommazahl)]).Count > 0);
        ulong s1 = new Auftrag("eng", true, 20, 1, 0).Baue().Summe(), s2 = new Auftrag("eng", true, 20, 2, 0).Baue().Summe();
        Pruefe("anderer Startwert ändert die Prüfsumme", s1 != s2);
        return schlecht == 0 ? 0 : 1;
    }
}
