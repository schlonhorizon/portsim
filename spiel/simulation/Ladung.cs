namespace Portsim.Simulation;

/// <summary>Wo Ladung gerade ist. Ein Container ist an genau einem Ort, Schüttgut verteilt sich auf mehrere. Neue Orte nur hinten anfügen.</summary>
public enum Ort { Schiff, Kran, Fahrzeug, Lager, Stapler, Radlader, Weg }

/// <summary>Die Stationen auf dem Weg durch den Hafen, in ihrer Reihenfolge.</summary>
public enum Station { AnBord, AmHaken, AufZugmaschine, ImLager, AufLkw, Weg }

/// <summary>Ein Container ist zugleich die Sendung: Herkunft, Ziel, Zeitpunkt der Abholung und der Ort, an dem er steht.</summary>
public sealed class Container
{
    public const int Laenge = 12_192, Breite = 2_438, Hoehe = 2_591;

    internal int _id, _farbe, _gewicht, _schiff, _ort, _halter, _bucht, _reihe, _lage, _ausfahrt, _lkw, _umgestapelt;
    internal long _termin, _abholung;
    private readonly long[] _stationen = [-1, -1, -1, -1, -1, -1];

    public int Id => _id;
    public int Farbe => _farbe;
    /// <summary>Gewicht in kg.</summary>
    public int Gewicht => _gewicht;
    /// <summary>Nummer des Schiffs, das ihn gebracht hat. 0, wenn er schon zu Beginn im Lager stand.</summary>
    public int Schiff => _schiff;
    public Ort Ort => (Ort)_ort;
    /// <summary>Nummer von Schiff, Fahrzeug, Block oder Stapler, je nach Ort.</summary>
    public int Halter => _halter;
    public int Bucht => _bucht;
    public int Reihe => _reihe;
    public int Lage => _lage;
    /// <summary>Angemeldeter Takt der Abholung. Nur danach darf der Hafen planen.</summary>
    public long Termin => _termin;
    /// <summary>Takt, ab dem der Lkw wirklich losfährt. Das weiß der Hafen vorher nicht.</summary>
    public long Abholung => _abholung;
    /// <summary>Der Lkw, der ihn holt, ist schon unterwegs.</summary>
    public bool Bestellt => _lkw != 0;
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
        a.Wert(ref _termin);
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
    internal int _id, _name, _phase, _s, _tempo, _ms, _grund, _platz = -1, _stelle, _wartetAuf, _menge;
    internal readonly System.Collections.Generic.List<int> _ladung = new(); // der letzte wird zuerst gelöscht

    public int Id => _id;
    /// <summary>Das wievielte Schiff seines Fahrplans.</summary>
    public int Name => _name;
    /// <summary>Schüttgut an Bord in kg.</summary>
    public int Menge => _menge;
    public bool Leer => _ladung.Count == 0 && _menge == 0;
    public Schiffsphase Phase => (Schiffsphase)_phase;
    /// <summary>Stelle auf dem Ein- oder Auslauf.</summary>
    public int Stelle => _s;
    public int Tempo => _tempo;
    /// <summary>Wie lange die Phase schon dauert.</summary>
    public int Ms => _ms;
    public Grund Grund => (Grund)_grund;
    /// <summary>Nummer der Liegekante, -1, solange nirgends Platz war.</summary>
    public int Platz => _platz;
    /// <summary>Wo es an dieser Kante liegt oder liegen wird.</summary>
    public int Liegt => _stelle;
    /// <summary>Nummer des Schiffs, das im Weg ist, sonst 0.</summary>
    public int WartetAuf => _wartetAuf;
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
        a.Wert(ref _platz);
        a.Wert(ref _stelle);
        a.Wert(ref _wartetAuf);
        a.Wert(ref _menge);
        a.Zahlen(_ladung);
    }
}

/// <summary>Wonach der Hafen einen Platz im Stapel aussucht.</summary>
public enum Stapelregel
{
    /// <summary>Der nächste freie Platz, ohne an die Abholung zu denken. Der Maßstab, den die kluge Regel schlagen muss.</summary>
    NaechsterPlatz,
    /// <summary>Was früher abgeholt wird, kommt nach oben.</summary>
    Klug,
}

public enum Kranphase { Bereit, SenkenSchiff, Greifen, HebenSchiff, ZumLand, UeberFahrzeug, SenkenLand, Loesen, HebenLand, ZumSchiff }

/// <summary>Der Mobilkran. Jede Bewegung hat eine Dauer, die sich aus dem Weg des Hakens ergibt.</summary>
public sealed class Kran
{
    internal int _nr, _phase, _ms, _dauer, _container, _menge, _hub, _grund, _fahrzeug, _schiff, _ziel, _bucht = -1, _halde = -1; // auf diese Halde kommt, was im Greifer ist
    internal int _stand = -1, _x, _zielX; // Standplatz, und wo er am Kai gerade ist
    internal int _sx, _sy, _sz, _lx, _ly, _lz; // zwischen diesen beiden Punkten arbeitet er gerade
    internal long _arbeit, _warten;

    public int Nr => _nr;
    /// <summary>Wo er auf seiner Bahn gerade ist, gemessen vom Anfang des Kaistücks.</summary>
    public int X => _x;
    public bool Faehrt => _x != _zielX;

    public Kranphase Phase => (Kranphase)_phase;
    public int Ms => _ms;
    public int Dauer => _dauer;
    public int Container => _container;
    /// <summary>Schüttgut im Greifer in kg.</summary>
    public int Menge => _menge;
    /// <summary>Wo er auf dem Schiff greift. Die Höhe gilt über Wasser, für die Unterkante der Last.</summary>
    public (int X, int Y, int Hoehe) Schiffspunkt => (_sx, _sy, _sz);
    /// <summary>Wo er an Land absetzt: auf ein Fahrzeug oder über der Halde.</summary>
    public (int X, int Y, int Hoehe) Landpunkt => (_lx, _ly, _lz);
    public Grund Grund => (Grund)_grund;
    /// <summary>Nummer des Schiffs, an dem er gerade arbeitet, sonst 0.</summary>
    public int Schiff => _schiff;
    /// <summary>Das Fahrzeug, das er gerade belädt oder für das er schon greift, sonst 0.</summary>
    public int Fahrzeug => _fahrzeug;
    /// <summary>Der Container, den er als Nächstes greift, sonst 0.</summary>
    public int Ziel => Phase is Kranphase.ZumSchiff or Kranphase.SenkenSchiff or Kranphase.Greifen ? _ziel : 0;
    /// <summary>Ladestelle, über der er gerade arbeitet, sonst -1.</summary>
    public int Bucht => _bucht;
    /// <summary>Takte mit Arbeit, und Takte, in denen er bei liegendem Schiff warten musste.</summary>
    public long Arbeit => _arbeit;
    public long Warten => _warten;

    internal void Zustand(Ablage a)
    {
        a.Wert(ref _nr);
        a.Wert(ref _phase);
        a.Wert(ref _ms);
        a.Wert(ref _dauer);
        a.Wert(ref _container);
        a.Wert(ref _menge);
        a.Wert(ref _hub);
        a.Wert(ref _halde);
        a.Wert(ref _schiff);
        a.Wert(ref _ziel);
        a.Wert(ref _bucht);
        a.Wert(ref _stand);
        a.Wert(ref _x);
        a.Wert(ref _zielX);
        a.Wert(ref _sx);
        a.Wert(ref _sy);
        a.Wert(ref _sz);
        a.Wert(ref _lx);
        a.Wert(ref _ly);
        a.Wert(ref _lz);
        a.Wert(ref _grund);
        a.Wert(ref _fahrzeug);
        a.Wert(ref _arbeit);
        a.Wert(ref _warten);
    }
}

/// <summary>Ausrücken, Wechsel und Einrücken führen zu einem anderen Block. Neue Phasen nur hinten anfügen.</summary>
public enum Staplerphase { Bereit, FahrtLeer, Aufnehmen, FahrtVoll, Absetzen, Ausruecken, Wechsel, Einruecken }

/// <summary>Ein Reach Stacker. Er gehört zum ganzen Terminal und steht immer vor einer Bucht oder vor einer Haltebucht.</summary>
public sealed class Stapler
{
    internal int _nr, _block, _phase, _ms, _dauer, _container, _fahrzeug, _grund, _wartetAuf;
    internal int _zielBlock = -1, _gang = -1, _s, _tempo;        // nur beim Wechsel in einen anderen Block
    internal int _lo, _hi, _zielLo, _zielHi = -1;                // so viel Gasse gehört ihm hier und im Zielblock, von x bis x
    internal long _wechsel;
    [NurHilfe] internal Linie? _weg;                             // ergibt sich aus Start, Ziel und Gang
    [NurHilfe] internal (Querung Strasse, int Vor, int Nach)[] _querungen = [];
    internal int _x, _seite, _zielX, _zielSeite;                 // x im Koordinatenkreuz des Blocks, Seite 0 zur Fahrspur, 1 zum Stapel
    internal int _nimmBucht, _nimmReihe, _setzBucht, _setzReihe; // Bucht -1 heißt Fahrzeug
    internal long _arbeit, _umgestapelt;

    public int Nr => _nr;
    public int Block => _block;
    /// <summary>Block, zu dem er gerade fährt, sonst -1.</summary>
    public int ZielBlock => _zielBlock;
    public int Gang => _gang;
    /// <summary>Stelle auf dem <see cref="Hafenplan.Wechselweg"/>.</summary>
    public int Stelle => _s;
    public int Tempo => _tempo;
    /// <summary>So oft hat er den Block gewechselt.</summary>
    public long Wechsel => _wechsel;
    /// <summary>Wer im Weg ist: ein Fahrzeug, unter 0 der Reach Stacker Nummer -1 - n, 0 niemand.</summary>
    public int WartetAuf => _wartetAuf;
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
        a.Wert(ref _nr);
        a.Wert(ref _block);
        a.Wert(ref _phase);
        a.Wert(ref _ms);
        a.Wert(ref _dauer);
        a.Wert(ref _container);
        a.Wert(ref _fahrzeug);
        a.Wert(ref _grund);
        a.Wert(ref _wartetAuf);
        a.Wert(ref _zielBlock);
        a.Wert(ref _gang);
        a.Wert(ref _s);
        a.Wert(ref _tempo);
        a.Wert(ref _lo);
        a.Wert(ref _hi);
        a.Wert(ref _zielLo);
        a.Wert(ref _zielHi);
        a.Wert(ref _wechsel);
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

/// <summary>Neue Aufgaben nur hinten anfügen. Umlagern heißt: Eine Zugmaschine holt einen Container aus einem Block, der abgerissen wird.</summary>
public enum Aufgabe { Keine, ZumKran, ZumLager, ZumTor, AmTor, Holen, ZumRand, Abstellen, Laden, Umlagern, LadenAmKran }
