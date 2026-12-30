using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace Portsim.Umbauversuch.Programm;

/// <summary>Verteilt die Arbeit auf Kerne. Vier bleiben für das Spiel und alles andere frei.</summary>
internal sealed class Mehrkern(int kerne) : ILaeufer
{
    private readonly ConcurrentBag<Werkbank> _frei = [];
    public ConcurrentBag<Werkbank> Alle_ => _frei;
    public int Kerne => kerne;
    public static int Ueblich => Math.Max(1, Environment.ProcessorCount - 4);

    public void Alle(int anzahl, Action<int, Werkbank> tu)
    {
        if (anzahl == 0) return;
        Parallel.For(0, anzahl, new ParallelOptions { MaxDegreeOfParallelism = kerne }, () => _frei.TryTake(out var b) ? b : new Werkbank(), (i, _, b) => { tu(i, b); return b; }, b => _frei.Add(b));
    }
}
