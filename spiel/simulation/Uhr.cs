namespace Portsim.Simulation;

/// <summary>
/// Zwei Uhren. Die Betriebsuhr zählt Takte und gilt für alles, was sich bewegt.
/// Der Kalender (Sonne, Datum, Fristen) läuft um den Uhrenabstand schneller. Startwert 1, also gleich schnell.
/// </summary>
public sealed class Uhr
{
    public const int TaktMs = 500;
    public const int TagMs = 24 * 60 * 60 * 1000;

    private long _takt;
    private int _tagesMs, _tag, _monat, _jahr, _abstand, _tageJeMonat;

    public Uhr(Einstellungen e)
    {
        _jahr = e.StartJahr;
        _monat = e.StartMonat;
        _tag = 1;
        _tagesMs = e.StartStunde * 60 * 60 * 1000;
        _abstand = e.Uhrenabstand;
        _tageJeMonat = e.TageJeMonat;
    }

    /// <summary>Takte seit Spielbeginn: die Betriebsuhr.</summary>
    public long Takt => _takt;
    public long BetriebMs => _takt * TaktMs;

    /// <summary>Millisekunden seit Mitternacht laut Kalender.</summary>
    public int TagesMs => _tagesMs;
    public int Stunde => _tagesMs / 3_600_000;
    public int Minute => _tagesMs / 60_000 % 60;
    public int Tag => _tag;
    public int Monat => _monat;
    public int Jahr => _jahr;
    public int Abstand => _abstand;
    public int TageJeMonat => _tageJeMonat;

    public static bool AbstandErlaubt(int a) => a is >= 1 and <= 20;
    public static bool MonatErlaubt(int t) => t is >= 1 and <= 31;

    internal void SetzeAbstand(int a) => _abstand = a;
    internal void SetzeTageJeMonat(int t) => _tageJeMonat = t;

    internal void Schritt()
    {
        _takt++;
        _tagesMs += TaktMs * _abstand;
        if (_tagesMs < TagMs) return;
        _tagesMs -= TagMs;
        if (++_tag <= _tageJeMonat) return;
        _tag = 1;
        if (++_monat <= 12) return;
        _monat = 1;
        _jahr++;
    }

    internal void Zustand(Ablage a)
    {
        a.Bereich("Zeit");
        a.Wert(ref _takt);
        a.Wert(ref _tagesMs);
        a.Wert(ref _tag);
        a.Wert(ref _monat);
        a.Wert(ref _jahr);
#if !PROBE_VERGESSEN
        a.Wert(ref _abstand);
#endif
        a.Wert(ref _tageJeMonat);
    }
}
