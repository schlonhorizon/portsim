namespace Portsim.Simulation;

/// <summary>Wo ein Container gerade ist. Jeder ist an genau einem Ort.</summary>
public enum Ort { Schiff, Kran, Fahrzeug, Lager, Stapler }

/// <summary>Die Stationen auf dem Weg durch den Hafen, in ihrer Reihenfolge.</summary>
public enum Station { AnBord, AmHaken, AufZugmaschine, ImLager, AufLkw, Weg }

/// <summary>Ein Container ist zugleich die Sendung: Herkunft, Ziel, Zeitpunkt der Abholung und der Ort, an dem er steht.</summary>
public sealed class Container
{
    public const int Laenge = 12_192, Breite = 2_438, Hoehe = 2_591;

    internal int _id, _farbe, _gewicht, _schiff, _ort, _halter, _bucht, _reihe, _lage, _lagerMs, _ausfahrt, _lkw, _umgestapelt;
    internal long _abholung = -1;
    private readonly long[] _stationen = [-1, -1, -1, -1, -1, -1];

    public int Id => _id;
    public int Farbe => _farbe;
    /// <summary>Gewicht in kg.</summary>
    public int Gewicht => _gewicht;
    /// <summary>Nummer des Schiffs, das ihn gebracht hat.</summary>
    public int Schiff => _schiff;
    public Ort Ort => (Ort)_ort;
    /// <summary>Nummer von Schiff, Fahrzeug, Block oder Stapler, je nach Ort.</summary>
    public int Halter => _halter;
    public int Bucht => _bucht;
    public int Reihe => _reihe;
    public int Lage => _lage;
    /// <summary>Takt, ab dem ein Lkw losfährt, um ihn zu holen. -1, solange er nicht im Lager war.</summary>
    public long Abholung => _abholung;
    /// <summary>Straße, über die er die Karte verlässt.</summary>
    public int Ausfahrt => _ausfahrt;
    public int Umgestapelt => _umgestapelt;

    /// <summary>Takt, an dem er die Station zum ersten Mal erreicht hat, sonst -1.</summary>
    public long Erreicht(Station s) => _stationen[(int)s];

    internal void Erreiche(Station s, long takt)
    {
        if (_stationen[(int)s] < 0) _stationen[(int)s] = takt;
    }

    internal void Stelle(Ort ort, int halter, int bucht = 0, int reihe = 0, int lage = 0)
    {
        _ort = (int)ort;
        _halter = halter;
        _bucht = bucht;
        _reihe = reihe;
        _lage = lage;
    }

    internal void Zustand(Ablage a)
    {
        a.Wert(ref _id);
        a.Wert(ref _farbe);
        a.Wert(ref _gewicht);
        a.Wert(ref _schiff);
        a.Wert(ref _ort);
        a.Wert(ref _halter);
        a.Wert(ref _bucht);
        a.Wert(ref _reihe);
        a.Wert(ref _lage);
        a.Wert(ref _lagerMs);
        a.Wert(ref _ausfahrt);
        a.Wert(ref _lkw);
        a.Wert(ref _umgestapelt);
        a.Wert(ref _abholung);
        a.Reihe(_stationen);
    }
}

public enum Schiffsphase { Einlauf, Heran, Festmachen, Loeschen, Losmachen, Ablegen, Auslauf }

public sealed class Schiff
{
    internal int _id, _name, _phase, _s, _tempo, _ms, _grund;
    internal readonly System.Collections.Generic.List<int> _ladung = new(); // der letzte wird zuerst gelöscht

    public int Id => _id;
    public int Name => _name;
    public Schiffsphase Phase => (Schiffsphase)_phase;
    /// <summary>Stelle auf dem Ein- oder Auslauf.</summary>
    public int Stelle => _s;
    public int Tempo => _tempo;
    /// <summary>Wie lange die Phase schon dauert.</summary>
    public int Ms => _ms;
    public Grund Grund => (Grund)_grund;
    public System.Collections.Generic.IReadOnlyList<int> Ladung => _ladung;

    internal void Zustand(Ablage a)
    {
        a.Wert(ref _id);
        a.Wert(ref _name);
        a.Wert(ref _phase);
        a.Wert(ref _s);
        a.Wert(ref _tempo);
        a.Wert(ref _ms);
        a.Wert(ref _grund);
        a.Zahlen(_ladung);
    }
}

public enum Kranphase { Bereit, SenkenSchiff, Greifen, HebenSchiff, ZumLand, UeberFahrzeug, SenkenLand, Loesen, HebenLand, ZumSchiff }

/// <summary>Der Mobilkran. Jede Bewegung hat eine Dauer, die sich aus dem Weg des Hakens ergibt.</summary>
public sealed class Kran
{
    internal int _phase, _ms, _dauer, _container, _bucht, _reihe, _lage, _grund, _fahrzeug;
    internal long _arbeit, _warten;

    public Kranphase Phase => (Kranphase)_phase;
    public int Ms => _ms;
    public int Dauer => _dauer;
    public int Container => _container;
    /// <summary>Stellplatz auf dem Schiff, an dem er arbeitet.</summary>
    public (int Bucht, int Reihe, int Lage) Stellplatz => (_bucht, _reihe, _lage);
    public Grund Grund => (Grund)_grund;
    /// <summary>Takte mit Arbeit, und Takte, in denen er bei liegendem Schiff warten musste.</summary>
    public long Arbeit => _arbeit;
    public long Warten => _warten;

    internal void Zustand(Ablage a)
    {
        a.Wert(ref _phase);
        a.Wert(ref _ms);
        a.Wert(ref _dauer);
        a.Wert(ref _container);
        a.Wert(ref _bucht);
        a.Wert(ref _reihe);
        a.Wert(ref _lage);
        a.Wert(ref _grund);
        a.Wert(ref _fahrzeug);
        a.Wert(ref _arbeit);
        a.Wert(ref _warten);
    }
}

public enum Staplerphase { Bereit, FahrtLeer, Aufnehmen, FahrtVoll, Absetzen }

/// <summary>Ein Reach Stacker. Er arbeitet nur in seinem Block und steht immer vor einer Bucht oder vor der Fahrspur.</summary>
public sealed class Stapler
{
    internal int _block, _phase, _ms, _dauer, _container, _fahrzeug, _grund;
    internal int _x, _seite, _zielX, _zielSeite;                 // Seite 0 zur Fahrspur, 1 zum Stapel
    internal int _nimmBucht, _nimmReihe, _setzBucht, _setzReihe; // Bucht -1 heißt Fahrzeug
    internal long _arbeit, _umgestapelt;

    public int Block => _block;
    public Staplerphase Phase => (Staplerphase)_phase;
    public int Ms => _ms;
    public int Dauer => _dauer;
    public int Container => _container;
    public int Fahrzeug => _fahrzeug;
    public Grund Grund => (Grund)_grund;
    public (int X, int Seite) Von => (_x, _seite);
    public (int X, int Seite) Nach => (_zielX, _zielSeite);
    public (int Bucht, int Reihe) Nimmt => (_nimmBucht, _nimmReihe);
    public (int Bucht, int Reihe) Setzt => (_setzBucht, _setzReihe);
    public long Arbeit => _arbeit;
    public long Umgestapelt => _umgestapelt;

    internal void Zustand(Ablage a)
    {
        a.Wert(ref _block);
        a.Wert(ref _phase);
        a.Wert(ref _ms);
        a.Wert(ref _dauer);
        a.Wert(ref _container);
        a.Wert(ref _fahrzeug);
        a.Wert(ref _grund);
        a.Wert(ref _x);
        a.Wert(ref _seite);
        a.Wert(ref _zielX);
        a.Wert(ref _zielSeite);
        a.Wert(ref _nimmBucht);
        a.Wert(ref _nimmReihe);
        a.Wert(ref _setzBucht);
        a.Wert(ref _setzReihe);
        a.Wert(ref _arbeit);
        a.Wert(ref _umgestapelt);
    }
}

public enum Aufgabe { Keine, ZumKran, ZumLager, ZumTor, AmTor, Holen, ZumRand }
