using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Portsim.Umbauversuch.Programm;

/// <summary>
/// Reine Rechenzeit dieses Threads. Eine normale Uhr zählt mit, wenn ein fremdes Programm den Kern belegt. Nur unter Windows, sonst die normale Uhr.
/// </summary>
internal static class Rechenuhr
{
    private static readonly double _jeMs = Eiche();

    /// <summary>Millisekunden, sinnvoll nur als Unterschied zweier Abfragen auf demselben Thread.</summary>
    public static double Jetzt() => Zaehler() / _jeMs;

    private static double Zaehler() => OperatingSystem.IsWindows() && QueryThreadCycleTime(GetCurrentThread(), out ulong z) ? z : Stopwatch.GetTimestamp();

    [DllImport("kernel32")] private static extern IntPtr GetCurrentThread();
    [DllImport("kernel32")] private static extern bool QueryThreadCycleTime(IntPtr t, out ulong takte);

    private static double Eiche()
    {
        // Das größte Verhältnis aus vielen kurzen Proben ist das ungestörte
        double beste = 0;
        for (int i = 0; i < 100; i++)
        {
            double a = Zaehler();
            long t = Stopwatch.GetTimestamp();
            while (Stopwatch.GetElapsedTime(t).TotalMilliseconds < 1) { }
            beste = Math.Max(beste, (Zaehler() - a) / Stopwatch.GetElapsedTime(t).TotalMilliseconds);
        }
        return beste;
    }
}
