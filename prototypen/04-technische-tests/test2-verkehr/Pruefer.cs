using System;
using System.Collections.Generic;

namespace Portsim.Test2;

/// Unabhängige Kontrolle: sieht nur Positionen und Reihenfolgen, nicht die Buchführung der Rechenarten.
public sealed class Pruefer
{
    readonly Verkehr _w; readonly Netz _n;
    readonly int[] _altSpur, _altPos, _her; readonly long[] _stehtSeit;
    readonly List<int>[] _amKnoten;
    bool _erster = true;
    public long Proben, Sprung, Rueckwaerts, Abstand, Kreuzt, Verloren, FalscherWeg, Rotfahrt, Blockiert;
    public int KleinsterAbstand = int.MaxValue; public long LaengsterHaltAufKreuzung, LaengsterHalt;
    public string Beispiel;
    public long Fehler => Sprung + Rueckwaerts + Abstand + Kreuzt + Verloren + FalscherWeg + Rotfahrt + Blockiert;
    const int Spiel = 20;    // Millimeter Rundung

    public Pruefer(Verkehr w)
    {
        _w = w; _n = w.N; _altSpur = new int[w.Anzahl]; _altPos = new int[w.Anzahl]; _her = new int[w.Anzahl]; _stehtSeit = new long[w.Anzahl]; Array.Fill(_her, -1);
        _amKnoten = new List<int>[_n.Knoten]; for (int i = 0; i < _n.Knoten; i++) _amKnoten[i] = new();
    }
    void Merke(string s) => Beispiel ??= $"{_w.Jetzt} ms: {s}";

    public void Probe(int dt)
    {
        Proben++; int gesehen = 0; long t = _w.Jetzt;
        foreach (var l in _amKnoten) l.Clear();
        for (int s = 0; s < _n.Spuren; s++)
        {
            int vorn = -1, xVorn = 0;
            for (int f = _w.Kopf[s]; f >= 0; f = _w.Hinter[f])
            {
                gesehen++; if (gesehen > _w.Anzahl) break;
                int x = _w.Position(f);
                if (_w.Spur[f] != s || x > _n.SLaenge[s] || x < -Netz.Kreuzungsweg - Spiel) { Verloren++; Merke($"Fahrzeug {f} steht falsch in Spur {s} bei {x}"); }
                if (vorn >= 0) Luecke(xVorn - _w.Laenge[vorn] - x, f, vorn);
                if (!_erster)
                {
                    int weg;
                    if (_altSpur[f] == s) weg = x - _altPos[f];
                    else
                    {
                        int a = _altSpur[f]; weg = _n.SLaenge[a] - _altPos[f] + Netz.Kreuzungsweg + x; _her[f] = a;
                        if (_n.KNach[_n.SKante[a]] != _n.KVon[_n.SKante[s]]) { FalscherWeg++; Merke($"Fahrzeug {f} von {_n.KName[_n.SKante[a]]} nach {_n.KName[_n.SKante[s]]}"); }
                        // Bei Gelb oder kurz danach über die Linie ist erlaubt, tief im Rot nicht
                        bool gruen = false; for (int r = 0; r <= 12_000 && !gruen; r += 500) gruen = _n.Gruen(_n.SKante[a], Math.Max(0, t - r));
                        if (!gruen) { Rotfahrt++; Merke($"Fahrzeug {f} bei Rot"); }
                    }
                    int vMax = Math.Max(_n.STempo[s], _n.STempo[_altSpur[f]]);
                    if (weg > vMax * dt + Spiel) { Sprung++; Merke($"Fahrzeug {f} springt {weg} mm"); }
                    if (weg < -Spiel) { Rueckwaerts++; Merke($"Fahrzeug {f} rückwärts {weg} mm"); }
                    if (weg > Spiel) _stehtSeit[f] = t; else if (t - _stehtSeit[f] > LaengsterHalt) LaengsterHalt = t - _stehtSeit[f];
                }
                if (x < _w.Laenge[f] && _her[f] >= 0)
                {
                    int k = _n.KVon[_n.SKante[s]]; _amKnoten[k].Add(f);
                    if (x > -Netz.Kreuzungsweg + 500) { long halt = t - _stehtSeit[f]; LaengsterHaltAufKreuzung = Math.Max(LaengsterHaltAufKreuzung, halt); if (halt > 5_000) { Blockiert++; Merke($"Fahrzeug {f} blockiert eine Kreuzung"); } }
                }
                _altSpur[f] = s; _altPos[f] = x; vorn = f; xVorn = x;
            }
            // Heck des zuletzt Abgefahrenen gegen das vorderste Fahrzeug
            int l = _w.LetztAb[s], kopf = _w.Kopf[s];
            if (l >= 0 && kopf >= 0 && _her[l] == s && _w.Spur[l] != s && _n.KVon[_n.SKante[_w.Spur[l]]] == _n.KNach[_n.SKante[s]])
                Luecke(_n.SLaenge[s] + Netz.Kreuzungsweg + _w.Position(l) - _w.Laenge[l] - _altPos[kopf], kopf, l);
        }
        if (gesehen != _w.Anzahl) { Verloren++; Merke($"{gesehen} statt {_w.Anzahl} Fahrzeuge"); }
        foreach (var l in _amKnoten) for (int i = 0; i < l.Count; i++) for (int j = i + 1; j < l.Count; j++)
        {
            int a = l[i], b = l[j];
            if (_n.Konflikt(_her[a], _w.Spur[a], _her[b], _w.Spur[b])) { Kreuzt++; Merke($"{a} und {b} zugleich auf der Kreuzung vor {_n.KName[_n.SKante[_w.Spur[a]]]}"); }
        }
        _erster = false;
    }
    void Luecke(int g, int f, int vorn)
    {
        KleinsterAbstand = Math.Min(KleinsterAbstand, g);
        if (g < Netz.Luecke - Spiel) { Abstand++; Merke($"Fahrzeug {f} nur {g} mm hinter {vorn}"); }
    }

    /// Wer sehr lange steht, muss auf einen gemeldeten Ring zurückzuführen sein
    public (int steht, int unerklaert) Dauerhalt(long laenger)
    {
        int steht = 0, un = 0;
        for (int f = 0; f < _w.Anzahl; f++)
        {
            if (_w.Jetzt - _stehtSeit[f] < laenger) continue;
            steht++;
            int s = _w.Spur[f]; bool ring = false;
            for (int i = 0; i < 10_000 && !ring; i++) { ring = _w.RingNr[s] >= 0; if (ring || _w.Warum[s] != Grund.Platz) break; s = _n.KErste[_w.Naechste[_w.Kopf[s]]]; }
            if (!ring) un++;
        }
        return (steht, un);
    }
    public override string ToString() => $"Proben {Proben}, Fehler {Fehler} (Sprung {Sprung}, rückwärts {Rueckwaerts}, Abstand {Abstand}, Kreuzung {Kreuzt}, verloren {Verloren}, falscher Weg {FalscherWeg}, Rot {Rotfahrt}, blockierte Kreuzung {Blockiert}), kleinster Abstand {KleinsterAbstand} mm, längster Halt auf Kreuzung {LaengsterHaltAufKreuzung / 1000} s{(Beispiel != null ? "\n      erstes Beispiel: " + Beispiel : "")}";
}
