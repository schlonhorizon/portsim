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
        // Jeder holt sich die nächste einzelne Aufgabe. In Paketen verteilt, warten am Ende alle auf den mit den langen Aufgaben.
        int naechste = -1;
        Parallel.For(0, Math.Min(kerne, anzahl), new ParallelOptions { MaxDegreeOfParallelism = kerne }, _ =>
        {
            // Die Simulation geht vor
            var t = Thread.CurrentThread;
            bool leiser = t.IsThreadPoolThread && t.Priority == ThreadPriority.Normal;
            if (leiser) t.Priority = ThreadPriority.BelowNormal;
            var b = _frei.TryTake(out var frei) ? frei : new Werkbank();
            for (int i; (i = Interlocked.Increment(ref naechste)) < anzahl;) tu(i, b);
            _frei.Add(b);
            if (leiser) t.Priority = ThreadPriority.Normal;
        });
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
