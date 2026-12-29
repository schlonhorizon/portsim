#if PROBE_KOMMAZAHL
// Absichtlicher Fehler, nur mit -p:Probe=Kommazahl. Der Bau muss daran scheitern.
namespace Portsim.Simulation;

internal static class Fehlerproben
{
    public static int Bremsweg(int tempo) => (int)(tempo * 0.5 + 1);
}
#endif
