using System;
using System.Collections.Generic;

namespace Portsim.Umbauversuch;

/// <summary>Was ein Fahrzeug gerade will oder tut.</summary>
public enum Phase { WillZumKran, AmKran, WillInsLager, AmLager, WirdBedient, WillHinaus, Bereit, Arbeitet }

public sealed class Fahrzeug
{
    public required int Nummer { get; init; }
    public required Fahrzeugart Art { get; init; }
    public required Zufall Zufall { get; init; }
    /// <summary>Der Halteplatz, auf dem es steht oder auf den es zufährt.</summary>
    public int Ort;
    /// <summary>Der Platz, von dem es zuletzt losfuhr.</summary>
    public int Von;
    public Phase Phase;
    public bool Faehrt, Voll;
    /// <summary>Nummer des Bauwerks, zu dem es soll.</summary>
    public int Soll = -1;
    public int NochFahrten;
    public int Heim = -1;
    /// <summary>Takt, seit dem es ohne Bedienung steht.</summary>
    public long StehtSeit;
    /// <summary>Takt, seit dem es auf seinen nächsten Auftrag oder Platz wartet. Danach richtet sich die Reihenfolge.</summary>
    public long WartetSeit;
    public long FertigUm;
    public int Partner = -1;
    /// <summary>Warum es zuletzt nicht losging: 1 Weg versperrt, 2 könnte jemanden einschließen, 3 erst viel später frei, 4 kein Weg.</summary>
    public int Grund, GrundPlatz;
    /// <summary>Nach einer Absage nicht sofort wieder fragen, sondern mit wachsendem Abstand.</summary>
    public long WiederUm;

    public Weg? Weg;
    public int Schritt, Mm;
    public int Tempo;
    public Lage Lage;

    /// <summary>Zeitplan in Millisekunden ab Beginn.</summary>
    internal long Beginn;
    internal int[] An = [], Ab = [];
    internal byte[] Stufe = [];
}

/// <summary>Zähler für den Bericht. Sie beeinflussen nichts.</summary>
public sealed class Zaehler
{
    public long Umschlag, Fahrten, KeinPlan, Umsonst, Aufgegeben, Abgeschleppt, Zugebaut, Umbauten, Nachgebessert;
}

/// <summary>Rechnet etwas nebenher. Die Simulation kennt keine Threads, das Programm reicht ihr so etwas herein.</summary>
public interface IHintergrund
{
    void Starte(Action arbeit, bool nachbessern = false);
    /// <summary>Kehrt zurück, wenn die Arbeit fertig ist.</summary>
    void Warte();
}

/// <summary>Rechnet sofort. Für Prüfungen.</summary>
public sealed class Sofort : IHintergrund
{
    public void Starte(Action arbeit, bool nachbessern = false) => arbeit();
    public void Warte() { }
}

/// <summary>
/// Ein Umbau im Betrieb. Alle Zeitpunkte sind Takte und hängen nur vom Spielstand ab, nie davon, wie schnell der Rechner ist:
/// Die neuen Wege entstehen nebenher und gelten genau „Vorlauf“ Takte nach dem Beginn.
/// </summary>
public sealed class Baustelle
{
    public required Umbau Umbau { get; init; }
    public required long Seit { get; init; }
    public required int Vorlauf { get; init; }
    /// <summary>Beginn der Rechnung. Beim Abriss erst, wenn alle Fahrzeuge vom Bauwerk herunter sind.</summary>
    public long Los { get; internal set; } = -1;
    /// <summary>Takt, ab dem die Mauern stehen: wenn der Letzte, der dort noch durchfahren wollte, heraus ist.</summary>
    public long FestUm { get; internal set; } = -1;
    public bool Uebernommen { get; internal set; }
    public bool Steht { get; internal set; }
    public long Fertig { get; internal set; } = -1;
    internal Flaeche? Flaeche;
    internal Netz? Netz;
}

/// <summary>
/// Der Betrieb auf einer Fläche, wie in Auftrag B: Krane beladen Zugmaschinen, im Lager wird umgeladen, Lkw kommen und gehen.
/// Neu ist, dass sich die Fläche dabei ändern darf.
/// </summary>
public sealed class Welt
{
    public const int TaktMs = 500, TakteJeTag = 172_800;

    public Flaeche Flaeche { get; private set; }
    public Netz Netz { get; private set; }
    public Felder Felder { get; }
    public List<Fahrzeug> Fahrzeuge { get; } = [];
    public Zaehler Zaehler { get; } = new();
    public long Takt { get; private set; }
    public Baustelle? Baustelle { get; private set; }
    /// <summary>Alles, wogegen man jetzt fahren könnte. Ändert sich der Stand, hat sich etwas geändert.</summary>
    public List<Rechteck> Feste { get; } = [];
    public int FesteStand { get; private set; }

    /// <summary>Plätze, auf denen jemand steht oder auf die jemand zufährt.</summary>
    public Menge Besetzt;
    private Menge _gesperrt;

    private sealed class Kran { public required int Werk; public List<Halteplatz> Plaetze = [], Schlange = []; public int Bedient = -1; }
    private sealed class Lagerhaus { public required Bauwerk Werk; public List<Halteplatz> Plaetze = []; }

    private readonly ILaeufer _laeufer;
    private readonly IHintergrund _hintergrund;
    private readonly Wegbauer _bauer;
    private readonly Fahrzeug?[] _nach = new Fahrzeug?[4096];
    private readonly Zufall _zufall;
    private readonly int _lkw, _zuege;
    private readonly List<Kran> _krane = [];
    private readonly List<Lagerhaus> _fuerKran = [], _fuerLkw = [];
    private readonly List<Halteplatz> _stellplaetze = [], _einfahrten = [], _ausfahrten = [];
    private readonly Dictionary<int, int[]> _ruhe = [];
    private readonly Queue<(Route R, int Art)> _alter = new();
    /// <summary>So viele ausgeschriebene Wege werden behalten, je rund 40 KB.</summary>
    private const int Ausgeschrieben = 800;
    private int _naechste, _draussenVoll, _draussenLeer;
    private readonly List<Fahrzeug> _reihe = [];

    public Welt(Flaeche f, Netz netz, ILaeufer laeufer, IHintergrund hintergrund, int stapler, int zuege, int lkw, long startwert)
    {
        (Flaeche, Netz, _laeufer, _hintergrund, _zuege, _lkw) = (f, netz, laeufer, hintergrund, zuege, lkw);
        _zufall = new Zufall(startwert);
        _bauer = new Wegbauer(f.Spalten * f.Zeilen);
        foreach (var w in f.Werke) if (w.Art == Werkart.Kran) _krane.Add(new Kran { Werk = w.Nummer });
        Ordne();
        foreach (var w in f.Werke) Feste.AddRange(w.Fest);
        Felder = new Felder(this);
        var (heime, eigene, frei) = (new List<Halteplatz>(), new List<Halteplatz>(), new List<Halteplatz>());
        foreach (var p in f.Alle)
            if (p.Art == Platzart.Staplerheim) heime.Add(p);
            else if (p.Art == Platzart.Stellplatz) (p.Nimmt(Fahrzeugart.Autonom) ? eigene : frei).Add(p);
        bool autonom = eigene.Count > 0;
        var fuerZuege = autonom ? eigene : frei;
        if (stapler > heime.Count || zuege > fuerZuege.Count) throw new InvalidOperationException("Zu wenige Stellplätze für diese Flotte");
        for (int i = 0; i < stapler; i++) Neu(Fahrzeugart.Stapler, heime[i * heime.Count / stapler], Phase.Bereit);
        for (int i = 0; i < zuege; i++) Neu(autonom ? Fahrzeugart.Autonom : Fahrzeugart.Zug, fuerZuege[i * fuerZuege.Count / zuege], Phase.WillZumKran);
    }

    /// <summary>Nur für die Gegenprobe des Prüfers: Mauern ohne Rücksicht.</summary>
    public void Mauere(Rechteck r) { Feste.Add(r); FesteStand++; }

    /// <summary>Wer ist wofür da? Wird nach jedem Umbau neu zusammengestellt.</summary>
    private void Ordne()
    {
        _fuerKran.Clear();
        _fuerLkw.Clear();
        _stellplaetze.Clear();
        _einfahrten.Clear();
        _ausfahrten.Clear();
        foreach (var k in _krane) { k.Plaetze.Clear(); k.Schlange.Clear(); }
        foreach (var p in Flaeche.Alle)
            switch (p.Art)
            {
                case Platzart.Stellplatz when p.Nimmt(Fahrzeugart.Lkw): _stellplaetze.Add(p); break;
                case Platzart.Einfahrt: _einfahrten.Add(p); break;
                case Platzart.Ausfahrt: _ausfahrten.Add(p); break;
                case Platzart.Kran: KranVon(p.Werk).Plaetze.Add(p); break;
                case Platzart.Kranschlange: KranVon(p.Werk).Schlange.Add(p); break;
            }
        foreach (var w in Flaeche.Werke)
        {
            if (w.Art is not (Werkart.Lager or Werkart.Eigenlager)) continue;
            var l = new Lagerhaus { Werk = w };
            foreach (var p in w.Plaetze) if (p.Art == Platzart.Lager && !_gesperrt.Hat(p.Nummer) && Brauchbar(w, p)) l.Plaetze.Add(p);
            if (l.Plaetze.Count == 0) continue;
            if (w.VomKran && _krane.Count > 0) _fuerKran.Add(l);
            if (w.VonDraussen) _fuerLkw.Add(l);
        }
    }

    private Kran KranVon(int werk) { foreach (var k in _krane) if (k.Werk == werk) return k; throw new InvalidOperationException("Kein Kran"); }

    /// <summary>Kommt man auf diesen Lagerplatz und wieder weg, und erreicht ihn ein Reach Stacker?</summary>
    private bool Brauchbar(Bauwerk w, Halteplatz p)
    {
        bool hinein = false, hinaus = false, stapler = p.Partner < 0;
        foreach (var q in Flaeche.Alle)
        {
            if (!hinein && q.Art == (w.VonDraussen ? Platzart.Einfahrt : Platzart.Kran)) hinein = Netz.Hole(q.Nummer, p.Nummer, 0) != null;
            if (!hinaus && q.Art == (w.VonDraussen ? Platzart.Ausfahrt : Platzart.Kran)) hinaus = Netz.Hole(p.Nummer, q.Nummer, 0) != null;
            if (!stapler && q.Art == Platzart.Staplerheim) stapler = Netz.Hole(q.Nummer, p.Partner, 0) != null;
            if (hinein && hinaus && stapler) return true;
        }
        return false;
    }

    public Fahrzeug? Nummer(int nr) => _nach[nr & 4095];
    public Halteplatz Ort(Fahrzeug f) => Flaeche.Platz(f.Ort);
    private static bool FuerKran(Fahrzeug f) => f.Art.Nummer is Fahrzeugart.Zug or Fahrzeugart.Autonom;

    /// <summary>Zellen, die ein Fahrzeug belegt, solange es auf dem Platz steht. Aufsteigend, jede einmal.</summary>
    internal int[] Ruhe(Fahrzeugart a, int platz)
    {
        int s = platz * Fahrzeugart.Anzahl + a.Nummer;
        if (_ruhe.TryGetValue(s, out var z)) return z;
        var liste = new List<int>();
        Flaeche.Raster(a, Flaeche.Platz(platz).Lage(a), Weg.Rand, liste);
        Flaeche.Einmal(liste);
        return _ruhe[s] = liste.ToArray();
    }

    /// <summary>Schreibt einen Weg mit allen berührten Zellen aus und merkt ihn sich eine Weile.</summary>
    internal Weg Voll(Fahrzeugart a, int von, int nach, Route r)
    {
        if (r.Voll[a.Nummer] is { } w) return w;
        if (_alter.Count >= Ausgeschrieben) { var (alt, art) = _alter.Dequeue(); alt.Voll[art] = null; }
        _alter.Enqueue((r, a.Nummer));
        return r.Voll[a.Nummer] = _bauer.Baue(Flaeche, a, Flaeche.Platz(von), Flaeche.Platz(nach), r);
    }

    private Fahrzeug? Neu(int art, Halteplatz p, Phase phase)
    {
        var f = new Fahrzeug
        {
            Nummer = _naechste, Art = Fahrzeugart.Alle[art], Zufall = new Zufall(_zufall.Stand * 31 + _naechste * 7919L), Ort = p.Nummer, Phase = phase, StehtSeit = Takt, WartetSeit = Takt,
            Heim = art is Fahrzeugart.Stapler or Fahrzeugart.Autonom ? p.Nummer : -1, Lage = p.Lage(Fahrzeugart.Alle[art]),
        };
        if (!Felder.Erscheine(f)) return null;
        // Nummern laufen durch und werden nach 4.096 wieder verwendet. So viele sind nie zugleich da.
        do _naechste = (_naechste + 1) & 4095; while (_nach[_naechste] != null);
        _nach[f.Nummer] = f;
        Fahrzeuge.Add(f);
        Belege(f, p.Nummer);
        return f;
    }

    private void Belege(Fahrzeug f, int platz)
    {
        f.Ort = platz;
        if (Flaeche.Platz(platz).Art != Platzart.Ausfahrt) Besetzt.Setze(platz);
    }

    /// <summary>Schickt f los, wenn der Platz frei ist und es einen Weg und ein Zeitfenster gibt.</summary>
    private bool Losfahren(Fahrzeug f, Halteplatz ziel)
    {
        int alt = f.Ort;
        if (ziel.Nummer == alt || !ziel.Nimmt(f.Art.Nummer)) return false;
        // Ein gesperrtes Bauwerk nimmt niemanden mehr an. Nur wer dort noch auf den Reach Stacker wartet, bekommt ihn.
        if (_gesperrt.Hat(ziel.Nummer) && ziel.Art != Platzart.Stapler) return false;
        // Für den, der am längsten wartet, bleiben Ziel und Weg frei
        if (_vorrang >= 0 && f.Nummer != _vorrang && ziel.Art is not (Platzart.Ausfahrt or Platzart.Stapler)
            && (_freihalten.Hat(ziel.Nummer) || ziel.Partner >= 0 && _freihalten.Hat(ziel.Partner))) return false;
        Besetzt.Loesche(alt);
        bool gut = (ziel.Art == Platzart.Ausfahrt || !Besetzt.Hat(ziel.Nummer) && !ziel.Konflikt.Trifft(Besetzt)) && Felder.Fahre(f, ziel);
        if (!gut) { Besetzt.Setze(alt); return false; }
        f.Von = alt;
        Belege(f, ziel.Nummer);
        f.Faehrt = true;
        Zaehler.Fahrten++;
        return true;
    }

    // ---------------------------------------------------------------- Umbauen

    /// <summary>Beginnt einen Umbau. Nur einer zur Zeit, falsch heißt: Es läuft noch einer oder die Umrisse überdecken sich.</summary>
    /// <param name="vorlauf">Takte vom Beginn der Rechnung bis zur Übernahme. Gehört zum Befehl und in den Spielstand.</param>
    public bool Baue(Umbau u, int vorlauf)
    {
        if (Baustelle != null || u.Dazu != null && !Bauzufall.Geht(Flaeche, u.Dazu)) return false;
        if (_besserUm >= 0) { _abbruch!.Ja = true; _besserUm = -1; }
        var b = Baustelle = new Baustelle { Umbau = u, Seit = Takt, Vorlauf = vorlauf };
        if (u.Weg != null) foreach (var p in u.Weg.Plaetze) _gesperrt.Setze(p.Nummer);
        if (u.Weg != null) Ordne();
        if (u.Dazu != null)
        {
            b.FestUm = (Felder.Sperre(u.Dazu) + TaktMs - 1) / TaktMs;
            Rechne(b);
        }
        return true;
    }

    private void Rechne(Baustelle b)
    {
        b.Los = Takt;
        var (f, n, u, l) = (Flaeche, Netz, b.Umbau, _laeufer);
        _hintergrund.Starte(() =>
        {
            b.Flaeche = f.Mit(u.Dazu, u.Weg, l);
            b.Netz = Netz.Baue(b.Flaeche, l, n, u.Dazu, u.Weg);
        });
    }

    /// <summary>Takte, nach denen kürzere Wege die ersten zusammengesetzten ablösen: 30 s Echtzeit bei Faktor 30. Gehört in den Spielstand.</summary>
    public int Nachlauf { get; init; } = 1800;
    private long _besserUm = -1;
    private Netz? _besser;
    private Abbruch? _abbruch;

    /// <summary>Nach einem Umbau in Ruhe kürzere Wege suchen. Kommt vorher der nächste Umbau, wird das verworfen und danach mit erledigt.</summary>
    private void Nachbessern()
    {
        if (Takt == _besserUm)
        {
            _hintergrund.Warte();
            Netz = _besser!;
            _besserUm = -1;
            Zaehler.Nachgebessert++;
        }
        if (_besserUm >= 0 || Baustelle != null || Netz.Offen == 0) return;
        _besserUm = Takt + Nachlauf;
        var (n, l, a) = (Netz, _laeufer, _abbruch = new Abbruch());
        _hintergrund.Starte(() => _besser = n.Bessere(l, a), true);
    }

    private void Bauarbeit()
    {
        if (Baustelle is not { } b) return;
        if (b.Umbau.Weg is { } weg && b.Los < 0)
        {
            if (Leer(weg)) Rechne(b);
        }
        if (b.Los >= 0 && !b.Uebernommen && Takt >= b.Los + b.Vorlauf)
        {
            _hintergrund.Warte();
            (Flaeche, Netz) = (b.Flaeche!, b.Netz!);
            if (b.Umbau.Weg is { } w)
            {
                foreach (var p in w.Plaetze) { _gesperrt.Loesche(p.Nummer); for (int a = 0; a < Fahrzeugart.Anzahl; a++) _ruhe.Remove(p.Nummer * Fahrzeugart.Anzahl + a); }
                Felder.Gib(w);
                foreach (var r in w.Fest) Feste.Remove(r);
                FesteStand++;
            }
            Ordne();
            // Die laufende Runde kennt noch die alten Plätze
            _reihe.Clear();
            _stelle = 0;
            b.Uebernommen = true;
        }
        if (b.Umbau.Dazu is { } dazu && !b.Steht && Takt >= b.FestUm)
        {
            Feste.AddRange(dazu.Fest);
            FesteStand++;
            b.Steht = true;
        }
        if (b.Uebernommen && (b.Steht || b.Umbau.Dazu == null))
        {
            b.Fertig = Takt;
            Zaehler.Umbauten++;
            Baustelle = null;
        }
    }

    private bool Leer(Bauwerk w)
    {
        foreach (var f in Fahrzeuge) if (_gesperrt.Hat(f.Ort)) return false;
        return true;
    }

    /// <summary>
    /// Der Abschleppwagen. Nach 20 Minuten holt er, wer in einem gesperrten Bauwerk nicht wegkommt.
    /// Hat ein Umbau jemanden eingeschlossen, sodass er auch dann nicht hinauskäme, wenn alle anderen der Reihe nach wegfahren, holt er den, der am längsten steht.
    /// </summary>
    private void Schleppe()
    {
        Fahrzeug? fest = null;
        foreach (var f in Fahrzeuge) if (Lose(f) && Takt - f.StehtSeit > 2400) { fest = f; break; }
        if (fest != null)
        {
            Gefangene(fest, fest.Ort);
            fest = null;
            foreach (var u in _uebrig) if (Nummer(u.Wer) is { } f && Lose(f) && Takt - f.StehtSeit > 2400 && (fest == null || f.StehtSeit < fest.StehtSeit)) fest = f;
        }
        for (int i = Fahrzeuge.Count - 1; i >= 0; i--)
        {
            var f = Fahrzeuge[i];
            bool raus = Baustelle is { Umbau.Weg: not null } b && _gesperrt.Hat(f.Ort) && Takt - b.Seit > 2400;
            if (!Lose(f) || !raus && f != fest) continue;
            Felder.Verschwinde(f);
            Besetzt.Loesche(f.Ort);
            Fahrzeuge.RemoveAt(i);
            _nach[f.Nummer] = null;
            if (raus) Zaehler.Abgeschleppt++; else Zaehler.Zugebaut++;
            if (f.Art.Nummer == Fahrzeugart.Zug) { if (f.Voll) _draussenVoll++; else _draussenLeer++; }
            else if (f.Heim >= 0) Neu(f.Art.Nummer, Flaeche.Platz(f.Heim), f.Art.Nummer == Fahrzeugart.Stapler ? Phase.Bereit : Phase.WillZumKran);
        }
    }

    /// <summary>Steht und hat gerade mit niemandem zu tun.</summary>
    private static bool Lose(Fahrzeug f) => !f.Faehrt && f.Partner < 0 && f.Phase != Phase.WirdBedient && f.Ort != f.Heim;

    // ---------------------------------------------------------------- Ein Takt

    public void Schritt()
    {
        Takt++;
        Bauarbeit();
        Nachbessern();
        if (Takt % 60 == 0) Schleppe();
        Felder.Takt();
        for (int i = 0; i < Fahrzeuge.Count; i++)
        {
            var f = Fahrzeuge[i];
            if (f.Phase == Phase.WirdBedient && Takt >= f.FertigUm) Bedient(f);
        }
        Kranarbeit();
        if (Takt % 4 == 0 && _stelle >= _reihe.Count) Reihe();
        Verteile();
        if (Takt % 20 == 0) Zufluss();
    }

    /// <summary>Das Fahrzeug steht auf seinem Platz.</summary>
    internal void Angekommen(Fahrzeug f)
    {
        f.Faehrt = false;
        f.Weg = null;
        f.Tempo = 0;
        f.WiederUm = 0;
        f.StehtSeit = Takt;
        var p = Ort(f);
        f.Lage = p.Lage(f.Art);
        switch (p.Art)
        {
            case Platzart.Kran: f.Phase = Phase.AmKran; f.WartetSeit = Takt; break;
            case Platzart.Lager: f.Phase = Phase.AmLager; f.WartetSeit = Takt; break;
            case Platzart.Stapler:
                // Der Partner steht schon da, denn vorher fährt kein Reach Stacker los
                var lkw = Nummer(f.Partner)!;
                f.Phase = Phase.Arbeitet;
                lkw.Phase = Phase.WirdBedient;
                f.FertigUm = lkw.FertigUm = Takt + f.Zufall.Zwischen(180, 300);
                break;
            case Platzart.Ausfahrt:
                if (f.Art.Nummer == Fahrzeugart.Zug) { if (f.Voll) _draussenVoll++; else _draussenLeer++; }
                Fahrzeuge.Remove(f);
                _nach[f.Nummer] = null;
                break;
        }
    }

    private void Bedient(Fahrzeug f)
    {
        f.StehtSeit = f.WartetSeit = Takt;
        f.WiederUm = 0;
        var p = Ort(f);
        if (p.Art == Platzart.Kran)
        {
            f.Voll = true;
            KranVon(p.Werk).Bedient = -1;
            f.Phase = Phase.WillInsLager;
            f.Soll = -1;
            return;
        }
        Zaehler.Umschlag++;
        if (f.Partner >= 0)
        {
            var stapler = Nummer(f.Partner)!;
            stapler.Phase = Phase.Bereit;
            stapler.Partner = f.Partner = -1;
            stapler.StehtSeit = stapler.WartetSeit = Takt;
        }
        f.Soll = -1;
        if (FuerKran(f)) { f.Voll = false; f.Phase = Phase.WillZumKran; }
        else f.Phase = --f.NochFahrten > 0 ? Phase.WillInsLager : Phase.WillHinaus;
    }

    private void Kranarbeit()
    {
        foreach (var k in _krane)
        {
            if (k.Bedient >= 0) continue;
            Fahrzeug? dran = null;
            foreach (var f in Fahrzeuge)
                if (f.Phase == Phase.AmKran && Ort(f).Werk == k.Werk && (dran == null || f.WartetSeit < dran.WartetSeit)) dran = f;
            if (dran == null) continue;
            dran.Phase = Phase.WirdBedient;
            dran.FertigUm = Takt + dran.Zufall.Zwischen(150, 240);
            k.Bedient = dran.Nummer;
        }
    }

    /// <summary>Wer am längsten wartet, kommt zuerst dran.</summary>
    private void Reihe()
    {
        _reihe.Clear();
        foreach (var f in Fahrzeuge) if (!f.Faehrt && f.Phase is not (Phase.AmKran or Phase.WirdBedient or Phase.Arbeitet)) _reihe.Add(f);
        // Einfügen nach Wartezeit, bei Gleichstand nach Nummer: Die Reihenfolge hängt damit nur vom Zustand ab
        for (int i = 1; i < _reihe.Count; i++)
        {
            var f = _reihe[i];
            int k = i - 1;
            while (k >= 0 && (_reihe[k].WartetSeit > f.WartetSeit || _reihe[k].WartetSeit == f.WartetSeit && _reihe[k].Nummer > f.Nummer)) { _reihe[k + 1] = _reihe[k]; k--; }
            _reihe[k + 1] = f;
        }
        Vorrang();
        _stelle = 0;
    }

    /// <summary>So viel wird je Takt höchstens geplant, der Rest kommt im nächsten Takt dran. Sonst stockt das Bild, wenn viele zugleich loswollen.</summary>
    private const int AufwandJeTakt = 12_000;
    private int _stelle;

    private void Verteile()
    {
        Felder.Aufwand = 0;
        while (_stelle < _reihe.Count && Felder.Aufwand < AufwandJeTakt)
        {
            var f = _reihe[_stelle++];
            int stelle = _stelle;
            // Ein Reach Stacker kann in dieser Runde schon gerufen worden sein
            if (f.Faehrt || Takt < f.WiederUm || Nummer(f.Nummer) != f || f.Phase is Phase.AmKran or Phase.WirdBedient or Phase.Arbeitet) continue;
            var hier = Ort(f);
            bool raus = _gesperrt.Hat(f.Ort);
            f.WiederUm = Takt + (stelle <= 4 || raus ? 4 : Math.Clamp((Takt - f.WartetSeit) / 10, 4, 40));
            // Das Bauwerk wird abgerissen: Wer noch nicht bedient wird, sucht sich gleich ein anderes
            if (raus && f.Phase == Phase.AmLager && f.Partner < 0) { f.Phase = Phase.WillInsLager; f.Soll = -1; }
            switch (f.Phase)
            {
                case Phase.WillZumKran: ZumKran(f, hier); break;
                case Phase.WillInsLager: InsLager(f, hier); break;
                case Phase.AmLager:
                    if (f.Partner >= 0) break;
                    if (hier.Partner < 0) { Eigenlager(f, hier); break; }
                    RufeStapler(f, hier);
                    // Kommt auch nach zehn Minuten keiner durch, macht das Fahrzeug Platz und versucht es später noch einmal
                    if (f.Partner < 0 && Takt - f.WartetSeit > 1200 && EinerFrei())
                    {
                        Parke(f, 0);
                        if (f.Faehrt) { f.Phase = Phase.WillInsLager; Zaehler.Umsonst++; }
                    }
                    break;
                case Phase.WillHinaus: Hinaus(f); break;
                case Phase.Bereit when f.Ort != f.Heim && (raus || Takt - f.WartetSeit > 120): Losfahren(f, Flaeche.Platz(f.Heim)); break;
            }
            if (f.Faehrt || f.Phase is not (Phase.WillInsLager or Phase.WillZumKran)) continue;
            if (raus) Parke(f, 0);
            // Wer zehn Minuten keinen nächsten Platz bekommt und dabei im Weg steht, fährt vom Hof und kommt später wieder
            if (f.Faehrt || !raus && !(hier.Art is Platzart.Lager or Platzart.Kran && Takt - f.WartetSeit > 1200)) continue;
            Hinaus(f);
            if (f.Faehrt) Zaehler.Aufgegeben++;
        }
    }

    private int _vorrang = -1;
    private Menge _freihalten;

    /// <summary>
    /// Kommt jemand zehn Minuten nicht weg, weil ihm andere immer wieder zuvorkommen, darf niemand mehr auf Plätze fahren, die er braucht.
    /// Das gilt immer nur für einen. Zuerst sind die dran, die selbst im Weg stehen. Alle 15 Minuten wandert das Vorrecht weiter.
    /// </summary>
    private void Vorrang()
    {
        _vorrang = -1;
        for (int stufe = 0; stufe < 2; stufe++)
        {
            int wieviele = 0;
            foreach (var f in _reihe) if (Will(f, stufe)) wieviele++;
            if (wieviele == 0) continue;
            int dran = (int)(Takt / 1800 % wieviele);
            foreach (var f in _reihe)
            {
                if (!Will(f, stufe) || dran-- > 0) continue;
                int nach = f.Heim;
                if (stufe == 0) { if (nach < 0) nach = _ausfahrten[f.Nummer % _ausfahrten.Count].Nummer; }
                else
                {
                    nach = -1;
                    if (f.Phase == Phase.WillZumKran) { if (KranVon(f.Soll).Schlange is { Count: > 0 } s) nach = s[0].Nummer; }
                    else foreach (var l in Lager(f)) if (l.Werk.Nummer == f.Soll) nach = l.Plaetze[f.Nummer % l.Plaetze.Count].Nummer;
                }
                if (nach < 0) return;
                // Wer gar keinen Weg hat, weil er zugebaut ist, hält niemanden auf
                if (Netz.Hole(f.Ort, nach, 0) is not { } r) return;
                _vorrang = f.Nummer;
                _freihalten = r.Beruehrt;
                return;
            }
        }

        bool Will(Fahrzeug f, int stufe)
        {
            if (Takt - f.WartetSeit < 1200) return false;
            var hier = Ort(f).Art;
            if (stufe == 0) return hier is Platzart.Lager or Platzart.Kran && f.Phase is Phase.WillHinaus or Phase.WillInsLager or Phase.WillZumKran || hier == Platzart.Stapler && f.Phase == Phase.Bereit;
            return hier == Platzart.Stellplatz && f.Soll >= 0 && f.Phase is Phase.WillInsLager or Phase.WillZumKran;
        }
    }

    private void ZumKran(Fahrzeug f, Halteplatz hier)
    {
        if (f.Soll < 0)
        {
            int beste = int.MaxValue;
            foreach (var k in _krane)
            {
                int dort = 0;
                foreach (var g in Fahrzeuge) if (FuerKran(g) && !g.Voll && g != f && g.Soll == k.Werk) dort++;
                if (dort < beste) (beste, f.Soll) = (dort, k.Werk);
            }
        }
        var soll = KranVon(f.Soll);
        foreach (var p in soll.Plaetze) if (Losfahren(f, p)) return;
        if (hier.Art == Platzart.Kranschlange) return;
        foreach (var p in soll.Schlange) if (Losfahren(f, p)) return;
        if (hier.Art != Platzart.Stellplatz) Parke(f, 0);
        // Kommt es dort zehn Minuten nicht hin, versucht es den nächsten Kran
        if (!f.Faehrt && Takt - f.WartetSeit > 1200 && Takt / 4 % 60 == f.Nummer % 60) f.Soll = _krane[(_krane.IndexOf(soll) + 1) % _krane.Count].Werk;
    }

    private List<Lagerhaus> Lager(Fahrzeug f) => FuerKran(f) ? _fuerKran : _fuerLkw;

    private void InsLager(Fahrzeug f, Halteplatz hier)
    {
        var alle = Lager(f);
        int soll = -1;
        for (int i = 0; i < alle.Count; i++) if (alle[i].Werk.Nummer == f.Soll) soll = i;
        // Noch keins, oder es wurde inzwischen abgerissen
        if (soll < 0 && alle.Count > 0) f.Soll = alle[soll = f.Zufall.Unter(alle.Count)].Werk.Nummer;
        // Nach drei Minuten ist jedes Lager recht
        int wieviele = Takt - f.WartetSeit > 360 ? alle.Count : Math.Min(1, alle.Count);
        // Je Takt nur einige Ziele durchrechnen. Der Anfang wandert mit der Zeit, so kommt jedes einmal dran.
        int genug = Felder.Aufwand + AufwandJeTakt, zuerst = (int)(Takt / 28 % Math.Max(1, wieviele));
        for (int i = 0; i < wieviele; i++)
        {
            var lager = alle[(soll + zuerst + i) % alle.Count].Plaetze;
            int ab = (f.Nummer + (int)(Takt / 4 % 7)) % lager.Count;
            for (int k = 0; k < lager.Count && Felder.Aufwand < genug; k++)
            {
                var p = lager[(ab + k) % lager.Count];
                if (!p.Stoert.Trifft(Besetzt) && !Besetzt.Hat(p.Nummer) && StaplerKommtHin(p) && Losfahren(f, p)) return;
            }
        }
        if (hier.Art is Platzart.Stellplatz) return;
        // Kran und Lagerplatz sofort räumen, an der Einfahrt erst etwas warten
        if (hier.Art != Platzart.Einfahrt || Takt - f.WartetSeit > 60) Parke(f, f.Art.Nummer == Fahrzeugart.Lkw ? _zuege / 3 : 0);
    }

    /// <summary>Käme bei den jetzt besetzten Lagerplätzen ein Reach Stacker von irgendeinem Stammplatz bis hierher?</summary>
    private bool StaplerKommtHin(Halteplatz p)
    {
        if (p.Partner < 0) return true;
        foreach (var f in Fahrzeuge)
        {
            if (f.Art.Nummer != Fahrzeugart.Stapler) continue;
            for (int v = 0; v < Netz.Varianten; v++)
            {
                var w = Netz.Hole(f.Heim, p.Partner, v);
                if (w == null) break;
                var weg = w.Beruehrt;
                bool frei = true;
                foreach (var lager in _fuerLkw) foreach (var q in lager.Plaetze) frei &= !(Besetzt.Hat(q.Nummer) && weg.Hat(q.Nummer));
                if (frei) return true;
            }
        }
        return false;
    }

    /// <summary>Auf den Parkplatz. Für ein Drittel der Zugmaschinen bleibt dort Platz, damit sie den Kran räumen können.</summary>
    private void Parke(Fahrzeug f, int reserve)
    {
        if (f.Heim >= 0) { Losfahren(f, Flaeche.Platz(f.Heim)); return; }
        if (_stellplaetze.Count == 0) return;
        int frei = 0, eigene = 0;
        foreach (var p in _stellplaetze) if (!Besetzt.Hat(p.Nummer)) frei++;
        if (reserve > 0)
        {
            foreach (var g in Fahrzeuge) if (g.Art.Nummer == Fahrzeugart.Zug && Ort(g).Art == Platzart.Stellplatz) eigene++;
            if (frei <= reserve - eigene) return;
        }
        int ab = (f.Nummer * 7 + (int)(Takt / 4 % 11)) % _stellplaetze.Count, versuche = 0, genug = Felder.Aufwand + AufwandJeTakt;
        for (int k = 0; k < _stellplaetze.Count && versuche < 6 && Felder.Aufwand < genug; k++)
        {
            var p = _stellplaetze[(ab + k) % _stellplaetze.Count];
            if (Besetzt.Hat(p.Nummer) || _gesperrt.Hat(p.Nummer)) continue;
            versuche++;
            if (Losfahren(f, p)) return;
        }
    }

    /// <summary>Lager mit eigenen Kranen: Einer nach dem anderen, bei Portalhubwagen mehrere zugleich.</summary>
    private void Eigenlager(Fahrzeug f, Halteplatz hier)
    {
        int schon = 0;
        foreach (var g in Fahrzeuge) if (g.Phase == Phase.WirdBedient && Ort(g).Werk == hier.Werk) schon++;
        if (schon >= Flaeche.Werk(hier.Werk)!.Zugleich) return;
        f.Phase = Phase.WirdBedient;
        f.FertigUm = Takt + f.Zufall.Zwischen(180, 300);
    }

    private void RufeStapler(Fahrzeug lkw, Halteplatz hier)
    {
        var platz = Flaeche.Platz(hier.Partner);
        // Der nächste freie zuerst, höchstens drei Versuche
        Fahrzeug? a = null, b = null, c = null;
        long da = long.MaxValue, db = long.MaxValue, dc = long.MaxValue;
        foreach (var f in Fahrzeuge)
        {
            if (f.Phase != Phase.Bereit || f.Faehrt) continue;
            long dx = f.Lage.X - platz.X, dy = f.Lage.Y - platz.Y, d = dx * dx + dy * dy;
            if (d < da) (c, dc, b, db, a, da) = (b, db, a, da, f, d);
            else if (d < db) (c, dc, b, db) = (b, db, f, d);
            else if (d < dc) (c, dc) = (f, d);
        }
        if (!Rufe(a) && !Rufe(b)) Rufe(c);

        bool Rufe(Fahrzeug? f)
        {
            if (f == null) return false;
            if (f.Ort == platz.Nummer)
            {
                f.Partner = lkw.Nummer;
                lkw.Partner = f.Nummer;
                Angekommen(f);
                return true;
            }
            if (!Losfahren(f, platz)) return false;
            f.Partner = lkw.Nummer;
            lkw.Partner = f.Nummer;
            return true;
        }
    }

    private bool EinerFrei()
    {
        foreach (var f in Fahrzeuge) if (f.Phase == Phase.Bereit) return true;
        return false;
    }

    private void Hinaus(Fahrzeug f)
    {
        int ab = f.Nummer % _ausfahrten.Count;
        for (int k = 0; k < _ausfahrten.Count; k++) if (Losfahren(f, _ausfahrten[(ab + k) % _ausfahrten.Count])) return;
    }

    /// <summary>Draußen steht immer der nächste Lkw bereit. So bleibt die Zahl der Fahrzeuge auf der Fläche gleich.</summary>
    private void Zufluss()
    {
        int da = 0;
        foreach (var f in Fahrzeuge) if (f.Art.Nummer == Fahrzeugart.Lkw) da++;
        foreach (var p in _einfahrten)
        {
            if (Besetzt.Hat(p.Nummer)) continue;
            if (_draussenVoll + _draussenLeer > 0)
            {
                bool voll = _draussenVoll > 0;
                var z = Neu(Fahrzeugart.Zug, p, voll ? Phase.WillInsLager : Phase.WillZumKran);
                if (z == null) continue;
                z.Voll = voll;
                if (voll) _draussenVoll--; else _draussenLeer--;
                continue;
            }
            if (da >= _lkw) return;
            var f = Neu(Fahrzeugart.Lkw, p, Phase.WillInsLager);
            if (f == null) continue;
            // Bei großen Flotten schafft die Zufahrt nicht genug Nachschub, dann bleibt jeder für mehrere Fahrten
            f.NochFahrten = _lkw > 40 ? f.Zufall.Zwischen(3, 7) : f.Zufall.Unter(100) < 30 ? 2 : 1;
            da++;
        }
    }

    // ---------------------------------------------------------------- Schließt eine Fahrt jemanden ein?

    /// <summary>
    /// Käme nach dieser Fahrt noch jeder hinaus? Der Reihe nach darf fahren, wer trotz aller Stehenden einen freien Weg zu einer Ausfahrt hat,
    /// Reach Stacker und autonome Fahrzeuge zu ihrem Stammplatz. Bleibt am Ende jemand übrig, wäre das eine Falle.
    /// </summary>
    internal bool Sicher(Fahrzeug f, Halteplatz ziel)
    {
        // Wer die Fläche verlässt, schließt niemanden ein
        if (ziel.Art == Platzart.Ausfahrt || Gefangene(f, ziel.Nummer) == 0) return true;
        // Steckt schon vorher jemand fest, darf die Fahrt es wenigstens nicht schlimmer machen
        _nachher.Clear();
        foreach (var u in _uebrig) _nachher.Add(u.Wer);
        Gefangene(f, f.Ort);
        foreach (int n in _nachher)
        {
            bool schon = false;
            foreach (var u in _uebrig) schon |= u.Wer == n;
            if (!schon) return false;
        }
        return true;
    }

    private readonly List<int> _nachher = [];
    private readonly List<(int Ort, int Art, int Heim, int Wer)> _uebrig = [];
    internal int ErsterGefangener => _uebrig.Count > 0 ? _uebrig[0].Ort : -1;

    private int Gefangene(Fahrzeug f, int fSteht)
    {
        var steht = Besetzt;
        if (Flaeche.Platz(fSteht).Art != Platzart.Ausfahrt) steht.Setze(fSteht);
        _uebrig.Clear();
        foreach (var g in Fahrzeuge)
        {
            int ort = g == f ? fSteht : g.Ort;
            if (Flaeche.Platz(ort).Art != Platzart.Ausfahrt && ort != g.Heim) _uebrig.Add((ort, g.Art.Nummer, g.Heim, g.Nummer));
        }
        // Reach Stacker kommen erst dran, wenn kein anderer mehr hinauskann. Sonst stünden sie daheim womöglich im Weg.
        for (int runde = 0; runde < 2 && _uebrig.Count > 0;)
        {
            bool weiter = false;
            int n = 0;
            for (int i = 0; i < _uebrig.Count; i++)
            {
                var (ort, art, heim, wer) = _uebrig[i];
                steht.Loesche(ort);
                if ((runde == 1 || heim < 0) && !(weiter && heim >= 0) && KommtHinaus(ort, art, heim, steht))
                {
                    weiter = true;
                    if (heim >= 0) steht.Setze(heim);
                }
                else { steht.Setze(ort); _uebrig[n++] = (ort, art, heim, wer); }
            }
            _uebrig.RemoveRange(n, _uebrig.Count - n);
            runde = weiter ? 0 : runde + 1;
        }
        return _uebrig.Count;
    }

    private bool KommtHinaus(int ort, int art, int heim, in Menge steht)
    {
        if (heim >= 0) return Frei(heim, steht);
        foreach (var p in _ausfahrten) if (Frei(p.Nummer, steht)) return true;
        return false;

        bool Frei(int nach, in Menge steht)
        {
            for (int v = 0; v < Netz.Varianten; v++)
            {
                var w = Netz.Hole(ort, nach, v);
                if (w == null) return false;
                if (!w.Beruehrt.Trifft(steht)) return true;
            }
            return false;
        }
    }

    // ---------------------------------------------------------------- Prüfsumme

    public ulong Summe()
    {
        var p = new Pruefsumme();
        p.Wert(Takt);
        p.Wert(_zufall.Stand);
        p.Wert(_naechste);
        p.Wert(_draussenVoll * 1000 + _draussenLeer);
        p.Wert(_reihe.Count - _stelle);
        p.Wert(Feste.Count);
        p.Wert((long)Netz.Summe());
        if (Baustelle is { } b) { p.Wert(b.Seit); p.Wert(b.Los); p.Wert(b.FestUm); }
        foreach (var k in _krane) p.Wert(k.Bedient);
        foreach (var f in Fahrzeuge)
        {
            p.Wert(f.Nummer);
            p.Wert(f.Ort);
            p.Wert((int)f.Phase * 8 + (f.Faehrt ? 1 : 0) + (f.Voll ? 2 : 0));
            p.Wert(f.Zufall.Stand);
            p.Wert(f.Soll * 16L + f.NochFahrten);
            p.Wert(f.Partner);
            p.Wert(f.WartetSeit);
            p.Wert(f.StehtSeit);
            p.Wert(f.FertigUm);
            p.Wert(f.WiederUm);
            p.Wert(f.Schritt);
            p.Wert(f.Mm);
            p.Wert(f.Tempo);
            p.Wert(f.Lage.X);
            p.Wert(f.Lage.Y);
            p.Wert(f.Lage.Richtung * 65536L + f.Lage.Hinten);
        }
        Felder.Zustand(ref p);
        return p.Ergebnis;
    }
}
