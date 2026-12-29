using System;

namespace Portsim.Simulation;

/// <summary>
/// Macht aus vergangener echter Zeit und Tempostufe ganze Takte. Der Rest bleibt für das nächste Bild stehen.
/// Die Tempostufe ändert nur, wie viele Takte pro Sekunde laufen, nie deren Inhalt.
/// </summary>
public sealed class Zeitgeber
{
    private const long TaktUs = Uhr.TaktMs * 1000L;
    private long _offenUs;

    /// <summary>Wie weit der nächste Takt schon ist, in Tausendsteln. Nur für flüssige Bewegung im Bild.</summary>
    public int Anteil => (int)(_offenUs * 1000 / TaktUs);

    /// <summary>Zeit, die wegen Überlastung nicht gerechnet wurde. Steigt der Wert, ist der Rechner zu langsam.</summary>
    public long VerlorenUs { get; private set; }

    /// <param name="grenze">So viele Takte höchstens auf einmal, damit ein langsamer Rechner nicht stehen bleibt.</param>
    /// <param name="vorTakt">Wird vor jedem Takt gerufen. Das Bild merkt sich dabei, wo alles stand, und zeichnet die Bewegung dazwischen.</param>
    public int Rechne(Welt welt, long vergangenUs, int faktor, int grenze = 240, Action? vorTakt = null)
    {
        _offenUs += vergangenUs * faktor;
        int takte = 0;
        while (_offenUs >= TaktUs && takte < grenze)
        {
            vorTakt?.Invoke();
            welt.Schritt();
            _offenUs -= TaktUs;
            takte++;
        }
#if PROBE_TEMPO
        // Absichtlicher Fehler: Auf hohen Stufen rutscht ab und zu ein Takt durch
        if (faktor > 5 && takte > 0 && welt.Uhr.Takt % 100_000 < takte) welt.Schritt();
#endif
        if (_offenUs >= TaktUs)
        {
            long rest = _offenUs % TaktUs;
            VerlorenUs += _offenUs - rest;
            _offenUs = rest;
        }
        return takte;
    }
}
