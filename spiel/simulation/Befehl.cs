using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>Neue Arten nur hinten anfügen: Die Nummern stehen in Spielständen.</summary>
public enum BefehlArt
{
    HafenBenennen = 1,
    UhrenabstandSetzen = 2,
    MonatslaengeSetzen = 3,
    StapelregelSetzen = 4,
    /// <summary>Wert ist die <see cref="Werkart"/>, Zahlen wie bei <see cref="Bauwerk"/>, Text ein eigener Name oder leer.</summary>
    Bauen = 5,
    /// <summary>Wert ist die Nummer des Bauwerks, ebenso bei den nächsten beiden. Stehen in den Zahlen x und y, geht von einer Straße nur der Abschnitt zwischen den Kreuzungen dort weg.</summary>
    Abreissen = 6,
    /// <summary>Doch nicht abreißen.</summary>
    Behalten = 7,
    Umbenennen = 8,
    Rueckgaengig = 9,
    /// <summary>Eine Zugmaschine oder ein Reach Stacker für ein Terminal. Wert ist die Nummer des Terminals, in den Zahlen steht die <see cref="Werkart"/>. Einen Platz sucht sich das Gerät selbst.</summary>
    Kaufen = 10,
    /// <summary>Gibt das zuletzt gekaufte Gerät dieser Art wieder ab, sobald es nichts mehr zu tun hat. Angaben wie beim Kaufen.</summary>
    Verkaufen = 11,
}

/// <summary>Jede Änderung am Hafen ist ein Befehl, egal ob von Spieler, Mitspieler oder Automatik.</summary>
public sealed class Befehl
{
    private int _art, _spieler, _wert;
    private long _takt = -1;
    private string _text = "";
    private readonly List<int> _zahlen = new();

    internal Befehl() { }

    public Befehl(BefehlArt art, int wert = 0, string text = "", int spieler = 0, int[]? zahlen = null)
    {
        _art = (int)art;
        _wert = wert;
        _text = text;
        _spieler = spieler;
        if (zahlen != null) _zahlen.AddRange(zahlen);
    }

    public BefehlArt Art => (BefehlArt)_art;
    public int Spieler => _spieler;
    public int Wert => _wert;
    public string Text => _text;
    public IReadOnlyList<int> Zahlen => _zahlen;

    /// <summary>Takt, vor dem der Befehl ausgeführt wurde. -1, solange er wartet.</summary>
    public long Takt => _takt;

    internal void Ausgefuehrt(long takt) => _takt = takt;
    public Befehl Kopie() => new(Art, Wert, Text, Spieler, [.. _zahlen]);

    internal void Zustand(Ablage a)
    {
        a.Wert(ref _art);
        a.Wert(ref _spieler);
        a.Wert(ref _wert);
        a.Wert(ref _takt);
        a.Text(ref _text);
        a.Zahlen(_zahlen);
    }
}

/// <summary>Was aus einem Befehl geworden ist. Grund ist leer, wenn er geklappt hat.</summary>
public readonly record struct Rueckmeldung(Befehl Befehl, string Grund)
{
    public bool Geklappt => Grund.Length == 0;
}
