using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>
/// Eine Lieferung Schüttgut. Sie ist die Sendung, wie es bei Containern jeder einzelne ist, verteilt sich aber auf mehrere Orte:
/// Ein Teil liegt noch im Schiff, einer hängt im Greifer, einer liegt auf der Halde, einer fährt schon weg.
/// </summary>
public sealed class Lieferung
{
    internal sealed class Teil
    {
        internal int _ort, _halter, _kg;

        internal void Zustand(Ablage a)
        {
            a.Wert(ref _ort);
            a.Wert(ref _halter);
            a.Wert(ref _kg);
        }
    }

    internal int _id, _schiff, _menge, _weg;
    internal readonly List<Teil> _teile = new();

    public int Id => _id;
    /// <summary>Nummer des Schiffs, das sie bringt. 0, wenn sie schon zu Beginn hier lag.</summary>
    public int Schiff => _schiff;
    /// <summary>Alles zusammen in kg. Ändert sich nie.</summary>
    public int Menge => _menge;

    /// <summary>So viel davon ist an Orten dieser Art, in kg.</summary>
    public int An(Ort ort)
    {
        if (ort == Ort.Weg) return _weg;
        int kg = 0;
        foreach (var t in _teile) if (t._ort == (int)ort) kg += t._kg;
        return kg;
    }

    /// <summary>So viel davon hat genau dieses Schiff, Fahrzeug, Gerät oder diese Halde.</summary>
    public int Bei(Ort ort, int halter) => Finde(ort, halter)?._kg ?? 0;

    internal Teil? Finde(Ort ort, int halter)
    {
        foreach (var t in _teile) if (t._ort == (int)ort && t._halter == halter) return t;
        return null;
    }

    internal void Zustand(Ablage a)
    {
        a.Wert(ref _id);
        a.Wert(ref _schiff);
        a.Wert(ref _menge);
        a.Wert(ref _weg);
        a.Liste(_teile, static () => new Teil(), static (t, x) => t.Zustand(x));
    }
}

/// <summary>
/// Eine Halde als Raster. Jedes Feld kennt seine Menge in kg, die Höhe folgt daraus. Wird eine Stelle zu steil, rutscht sie nach.
/// Berge, Kegel und Abbruchkanten entstehen so von selbst, und es geht dabei kein Kilogramm verloren.
/// </summary>
public sealed class Halde
{
    private const int Spiel = 60; // mm, um die es zu steil sein darf, bevor etwas rutscht

    internal Haldenplatz _platz;
    private readonly int[] _kg;
    private readonly int _breit, _tief;
    internal long _naechster; // Takt, ab dem der nächste Lkw bestellt wird
    [NurHilfe] private readonly int[] _reihe;
    [NurHilfe] private readonly bool[] _wartet;
    [NurHilfe] private int _anfang, _anzahl;

    internal Halde(Haldenplatz platz)
    {
        _platz = platz;
        (_breit, _tief) = (platz.Breit, platz.Tief);
        _kg = new int[_breit * _tief];
        _reihe = new int[_kg.Length];
        _wartet = new bool[_kg.Length];
    }

    /// <summary>Zählt jede Änderung. Daran erkennt das Bild, ob es neu zeichnen muss.</summary>
    [field: NurHilfe] public int Stand { get; private set; }

    public long Menge
    {
        get
        {
            long kg = 0;
            foreach (int m in _kg) kg += m;
            return kg;
        }
    }

    public int Feld(int i, int j) => _kg[j * _breit + i];
    /// <summary>Höhe eines Felds in mm.</summary>
    public int Hoehe(int i, int j) => (int)(Feld(i, j) * 1000L / JeMeter);
    /// <summary>So viele kg liegen auf einem Feld dieser Höhe.</summary>
    internal int Fuer(int hoehe) => (int)((long)hoehe * JeMeter / 1000);
    /// <summary>kg, die ein Feld um einen Meter erhöhen.</summary>
    private int JeMeter => _platz.Gut.Dichte * (Haldenplatz.Raster / 1000) * (Haldenplatz.Raster / 1000);

    /// <summary>Reicht der Fuß des Bergs in der Nähe dieser Spalte schon bis neben ein Randfeld? Noch eine Ladung könnte bis auf den Rand rutschen.</summary>
    internal bool AmRand(int i, int weit)
    {
        int genug = (int)((long)_platz.Gut.Boeschung * Haldenplatz.Raster / 1000 * JeMeter / 1000) * 3 / 4;
        for (int u = Math.Max(1, i - weit); u <= Math.Min(_breit - 2, i + weit); u++)
        {
            if (Feld(u, 1) > genug || Feld(u, _tief - 2) > genug) return true;
            if (u == 1 || u == _breit - 2) for (int j = 1; j < _tief - 1; j++) if (Feld(u, j) > genug) return true;
        }
        return false;
    }

    /// <summary>Verteilt eine Ladung auf ein Feld und seine acht Nachbarn, so breit öffnet der Greifer.</summary>
    internal void Schuette(int i, int j, int kg)
    {
        int teil = kg / 9;
        for (int v = -1; v <= 1; v++)
            for (int u = -1; u <= 1; u++)
            {
                int n = (j + v) * _breit + i + u;
                _kg[n] += u == 0 && v == 0 ? kg - 8 * teil : teil;
                Merke(n);
            }
        Rutsche();
    }

    /// <summary>Nimmt aus einem Feld höchstens so viel und sagt, wie viel es war. Danach muss einmal <see cref="Rutsche"/> folgen.</summary>
    internal int Nimm(int i, int j, int kg)
    {
        int n = j * _breit + i;
        kg = Math.Min(kg, _kg[n]);
        _kg[n] -= kg;
        for (int v = Math.Max(0, j - 1); v <= Math.Min(_tief - 1, j + 1); v++)
            for (int u = Math.Max(0, i - 1); u <= Math.Min(_breit - 1, i + 1); u++) Merke(v * _breit + u);
        return kg;
    }

    private void Merke(int n)
    {
        if (_wartet[n]) return;
        _wartet[n] = true;
        _reihe[(_anfang + _anzahl++) % _reihe.Length] = n;
    }

    /// <summary>Lässt nachrutschen, bis nirgends mehr etwas steiler liegt als erlaubt. Über den Rand der Fläche fällt nichts.</summary>
    internal void Rutsche()
    {
        Stand++;
        int gerade = (int)((long)_platz.Gut.Boeschung * Haldenplatz.Raster / 1000 * JeMeter / 1000), schraeg = gerade * 1414 / 1000, spiel = Spiel * JeMeter / 1000;
        while (_anzahl > 0)
        {
            int n = _reihe[_anfang];
            _anfang = (_anfang + 1) % _reihe.Length;
            _anzahl--;
            _wartet[n] = false;
            if (_kg[n] <= gerade) continue;
            int i = n % _breit, j = n / _breit, wohin = -1, zuviel = spiel;
            for (int v = Math.Max(0, j - 1); v <= Math.Min(_tief - 1, j + 1); v++)
                for (int u = Math.Max(0, i - 1); u <= Math.Min(_breit - 1, i + 1); u++)
                {
                    int m = v * _breit + u, mehr = _kg[n] - _kg[m] - (u != i && v != j ? schraeg : gerade);
                    if (m == n || mehr <= zuviel) continue;
                    (zuviel, wohin) = (mehr, m);
                }
            if (wohin < 0) continue;
            _kg[n] -= zuviel / 2;
            _kg[wohin] += zuviel / 2;
            Merke(n);
            Merke(wohin);
            // Wer höher liegt, hat jetzt vielleicht keinen Halt mehr
            for (int v = Math.Max(0, j - 1); v <= Math.Min(_tief - 1, j + 1); v++)
                for (int u = Math.Max(0, i - 1); u <= Math.Min(_breit - 1, i + 1); u++)
                    if (_kg[v * _breit + u] > _kg[n] + gerade) Merke(v * _breit + u);
        }
    }

    internal void Zustand(Ablage a)
    {
        a.Reihe(_kg);
        a.Wert(ref _naechster);
    }
}

public enum Laderphase { Bereit, ZurHalde, Aufnehmen, ZumLkw, Kippen }

/// <summary>Der Radlader einer Halde. Fährt zwischen der Böschung und dem Lkw hin und her, bis dessen Nutzlast erreicht ist.</summary>
public sealed class Radlader
{
    internal int _nr, _phase, _ms, _dauer, _fahrzeug, _menge, _grund, _hub;
    internal int _x, _y, _zielX, _zielY, _spalte;
    internal long _arbeit;

    /// <summary>Zugleich die Nummer seiner Halde.</summary>
    public int Nr => _nr;
    public Laderphase Phase => (Laderphase)_phase;
    public int Ms => _ms;
    public int Dauer => _dauer;
    /// <summary>Lkw, den er gerade belädt oder erwartet, sonst 0.</summary>
    public int Fahrzeug => _fahrzeug;
    /// <summary>In der Schaufel, in kg.</summary>
    public int Menge => _menge;
    public Grund Grund => (Grund)_grund;
    /// <summary>Mitte des Geräts im Koordinatenkreuz der Halde. Unterwegs ist es der Ort, an dem er losfuhr.</summary>
    public (int X, int Y) Von => (_x, _y);
    public (int X, int Y) Nach => (_zielX, _zielY);
    /// <summary>So viele Schaufeln hat dieser Lkw schon.</summary>
    public int Schaufeln => _hub;
    public long Arbeit => _arbeit;

    internal void Zustand(Ablage a)
    {
        a.Wert(ref _nr);
        a.Wert(ref _phase);
        a.Wert(ref _ms);
        a.Wert(ref _dauer);
        a.Wert(ref _fahrzeug);
        a.Wert(ref _menge);
        a.Wert(ref _grund);
        a.Wert(ref _hub);
        a.Wert(ref _x);
        a.Wert(ref _y);
        a.Wert(ref _zielX);
        a.Wert(ref _zielY);
        a.Wert(ref _spalte);
        a.Wert(ref _arbeit);
    }
}
