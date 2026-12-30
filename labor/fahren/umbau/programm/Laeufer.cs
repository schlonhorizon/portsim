using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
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
        Parallel.For(0, anzahl, new ParallelOptions { MaxDegreeOfParallelism = kerne }, () =>
        {
            // Die Simulation geht vor
            if (Thread.CurrentThread.IsThreadPoolThread && Thread.CurrentThread.Priority == ThreadPriority.Normal) Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
            return _frei.TryTake(out var b) ? b : new Werkbank();
        }, (i, _, b) => { tu(i, b); return b; }, b => { _frei.Add(b); if (Thread.CurrentThread.Priority == ThreadPriority.BelowNormal) Thread.CurrentThread.Priority = ThreadPriority.Normal; });
    }
}

/// <summary>Rechnet auf einem eigenen Thread und merkt sich, wie lange es dauerte.</summary>
internal sealed class Nebenher : IHintergrund
{
    private Task _arbeit = Task.CompletedTask;
    public readonly List<double> Dauer = [], Nachbessern = [];
    /// <summary>So lange stand die Simulation, weil die Wege noch nicht fertig waren.</summary>
    public double Gewartet;

    public void Starte(Action arbeit, bool nachbessern)
    {
        // Eine abgebrochene Rechnung läuft noch kurz aus. Das zählt zur Dauer der nächsten dazu.
        var (vorher, t) = (_arbeit, Stopwatch.GetTimestamp());
        _arbeit = Task.Factory.StartNew(() =>
        {
            vorher.GetAwaiter().GetResult();
            arbeit();
            (nachbessern ? Nachbessern : Dauer).Add(Stopwatch.GetElapsedTime(t).TotalMilliseconds);
        }, TaskCreationOptions.LongRunning);
    }

    public void Warte()
    {
        long t = Stopwatch.GetTimestamp();
        _arbeit.GetAwaiter().GetResult();
        Gewartet += Stopwatch.GetElapsedTime(t).TotalMilliseconds;
    }
}
