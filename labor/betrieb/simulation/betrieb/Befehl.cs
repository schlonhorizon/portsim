using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

/// <summary>
/// Alles, was den Hafen ändert. Spiel und Testwerkzeug benutzen dieselben Befehle, sonst lässt sich eine gemerkte Situation nicht nachspielen.
/// In Klammern die Zahlen in ihrer Reihenfolge.
/// </summary>
public enum Befehlsart
{
    /// <summary>(Art, X, Y, Richtung, Laenge, Tiefe, Wert), Text ist der Name.</summary>
    Bauen,
    /// <summary>(Nr) Räumt vorher.</summary>
    Abreissen,
    /// <summary>(Nr, neue Art) Umriss, Name und Nummer bleiben.</summary>
    Ersetzen,
    /// <summary>(Nr, 1 an oder 0 aus) Alles in andere Lager bringen.</summary>
    Raeumen,
    /// <summary>(Nr, 1 nimmt an oder 0 stoppt)</summary>
    Annahme,
    /// <summary>(Kran, Lager oder -1 für den Lkw des Kunden, Stellung)</summary>
    Linie,
    /// <summary>(Fahrzeugart, Anzahl) Auch zum Geben im Testwerkzeug.</summary>
    Kaufen,
    /// <summary>(Fahrzeugart, Anzahl) Auch zum Wegnehmen im Testwerkzeug.</summary>
    Verkaufen,
    /// <summary>(Ware, Menge in Stück oder kg, Kran oder -1)</summary>
    SchiffRufen,
    /// <summary>(Ware, Anzahl)</summary>
    LkwRufen,
    /// <summary>(Lager, Ware, Menge)</summary>
    Fuellen,
    /// <summary>(Lager)</summary>
    Leeren,
    /// <summary>(Wert, Zahl)</summary>
    Regler,
    /// <summary>(Minuten seit Mitternacht)</summary>
    Tageszeit,
}

/// <summary>Eine Stellung der Linie zwischen Kran und Lager. Erlaubt ist der Normalfall und steht nirgends dran.</summary>
public enum Stellung { Erlaubt, Bevorzugt, Gesperrt }

/// <summary>Ein Befehl gilt am Anfang des Takts, in dem er steht.</summary>
public sealed record Befehl(long Takt, Befehlsart Art, int[] Zahlen, string Text = "");

/// <summary>Was aus einem Befehl wurde. Bei Nein steht im Text, was fehlt.</summary>
public readonly record struct Antwort(bool Ja, string Text, int Nr = -1);
