using System;

namespace Portsim.Betrieb;

/// <summary>Vergibt Nummern für Bauwerke und Halteplätze. Freie Platznummern werden wieder verwendet, die kleinste zuerst.</summary>
public sealed class Nummern
{
    private readonly bool[] _belegt = new bool[Menge.Groesse];
    private int _werk = 1;
    public int Werk() => _werk++;
    public int Platz()
    {
        for (int i = 0; i < _belegt.Length; i++) if (!_belegt[i]) { _belegt[i] = true; return i; }
        throw new InvalidOperationException("Zu viele Halteplätze");
    }
    public int Frei { get { int n = 0; foreach (bool b in _belegt) if (!b) n++; return n; } }
    public void Zurueck(Bauwerk w) { foreach (var p in w.Plaetze) _belegt[p.Nummer] = false; }
}
