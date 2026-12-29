namespace Portsim.Simulation;

/// <summary>Neue Arten nur hinten anfügen: Die Nummern stehen in Spielständen.</summary>
public enum BefehlArt
{
    HafenBenennen = 1,
    UhrenabstandSetzen = 2,
    MonatslaengeSetzen = 3,
    StapelregelSetzen = 4,
}

/// <summary>Jede Änderung am Hafen ist ein Befehl, egal ob von Spieler, Mitspieler oder Automatik.</summary>
public sealed class Befehl
{
    private int _art, _spieler, _wert;
    private long _takt = -1;
    private string _text = "";

    internal Befehl() { }

    public Befehl(BefehlArt art, int wert = 0, string text = "", int spieler = 0)
    {
        _art = (int)art;
        _wert = wert;
        _text = text;
        _spieler = spieler;
    }

    public BefehlArt Art => (BefehlArt)_art;
    public int Spieler => _spieler;
    public int Wert => _wert;
    public string Text => _text;

    /// <summary>Takt, vor dem der Befehl ausgeführt wurde. -1, solange er wartet.</summary>
    public long Takt => _takt;

    internal void Ausgefuehrt(long takt) => _takt = takt;
    public Befehl Kopie() => new(Art, Wert, Text, Spieler);

    internal void Zustand(Ablage a)
    {
        a.Wert(ref _art);
        a.Wert(ref _spieler);
        a.Wert(ref _wert);
        a.Wert(ref _takt);
        a.Text(ref _text);
    }
}

/// <summary>Was aus einem Befehl geworden ist. Grund ist leer, wenn er geklappt hat.</summary>
public readonly record struct Rueckmeldung(Befehl Befehl, string Grund)
{
    public bool Geklappt => Grund.Length == 0;
}
