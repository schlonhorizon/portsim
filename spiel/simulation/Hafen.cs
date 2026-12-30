using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>
/// Der Betrieb: Schiffe, Kran, Stapler, Lager und die Aufträge der Fahrzeuge.
/// Ein Container wechselt nur über <see cref="Container.Stelle"/> den Ort und verlässt die Karte nur auf einem Lkw.
/// </summary>
public sealed partial class Hafen
{
    // Kran: Höhen über Wasser in mm, Tempo in mm/s, Dauern in ms
    public const int Hakenhoehe = 22_000, Kaihoehe = 4_000, Ladehoehe = 1_300, SchiffBoden = 2_600;
    private const int SenkenLeer = 1_200, HebenVoll = 900, GreifenMs = 8_000, LoesenMs = 8_000, SchwenkenMs = 24_000;
    // Schiff
    private const int SchiffTempo = 3_600, SchiffLangsam = 2_000, SchiffBremse = 30, SchiffSeitlich = 300, LeinenMs = 240_000;
    // Reach Stacker
    private const int BogenMs = 5_500, StaplerLeer = 6_900, StaplerVoll = 5_500, StaplerAnzug = 600, StaplerGriffMs = 12_000, StaplerLageMs = 2_000;

    private readonly Vorgaben _v;
    private Hafenplan _plan;
    private readonly Zufall _zufall;
    private readonly List<Container> _container = new();  // nach Nummer sortiert
    private readonly List<Schiff> _schiffe = new();
    private readonly List<Stapler> _stapler = new();
    private readonly List<Kran> _krane = new();
    private int[][] _stapel;                              // je Block: [Bucht, Reihe, Lage] = Nummer des Containers, 0 ist frei
    private int[] _angekuendigt;                          // je Block: Container, die unterwegs dorthin sind
    private readonly Zufall[] _wetter;                    // je Fahrplan ein eigener Zufall, damit sich Fahrpläne nicht gegenseitig verschieben
    private readonly int[] _fahrten;                      // je Fahrplan: so viele Schiffe kamen schon
    private readonly long[] _naechstes;
    private int _letzterContainer, _regel;
    private long _angekommen, _ausgeliefert, _abgefertigt;

    /// <summary>Ein Betrieb ohne Geräte und ohne Ladung.</summary>
    private Hafen(Hafenplan plan, int startwert)
    {
        _plan = plan;
        _v = plan.Vorgaben;
        _zufall = new Zufall(startwert);
        _fahrten = new int[_v.Linien.Length];
        _naechstes = new long[_v.Linien.Length];
        _wetter = new Zufall[_v.Linien.Length];
        for (int i = 0; i < _wetter.Length; i++)
        {
            _naechstes[i] = _v.Linien[i].Erstes;
            _wetter[i] = _v.Linien[i].Ware == Vorgaben.Container ? _zufall : new Zufall(startwert + 1_000_003L * (i + 1));
        }
        Verkehr = new Verkehr(plan.Netz, _v.Arten);
        _stapel = new int[plan.Bloecke.Length][];
        _angekuendigt = new int[plan.Bloecke.Length];
        for (int b = 0; b < _stapel.Length; b++) _stapel[b] = new int[plan.Bloecke[b].Plaetze];
        for (int i = 0; i < plan.Halden.Length; i++) _halden.Add(new Halde(plan.Halden[i]));
    }

    /// <param name="startwert">Für den Zufall. Derselbe ergibt immer denselben Verlauf.</param>
    internal Hafen(Hafenplan plan, int startwert, Stapelregel regel) : this(plan, startwert)
    {
        _regel = (int)regel;
        foreach (var g in plan.Stapler) _stapler.Add(NeuerStapler(plan, g, _stapler));
        foreach (var p in plan.Krane) _krane.Add(NeuerKran(plan, _krane.Count, _krane));
        for (int i = 0; i < plan.Halden.Length; i++) _lader.Add(NeuerRadlader(plan, i));
        foreach (var g in plan.Zugmaschinen) StelleHin(g);
        Ueberblicke();
    }

    /// <summary>Für diesen Plan die passende Zahl an Geräten, deren Zustand gleich danach geladen wird.</summary>
    internal static Hafen Leer(Hafenplan plan)
    {
        var h = new Hafen(plan, 0);
        foreach (var _ in plan.Stapler) h._stapler.Add(new Stapler());
        foreach (var _ in plan.Krane) h._krane.Add(new Kran());
        foreach (var _ in plan.Halden) h._lader.Add(new Radlader());
        return h;
    }

    /// <summary>Füllt Lager und Halden, nach denselben Regeln wie später im Betrieb.</summary>
    internal void Beginne(int container, int jeHalde)
    {
        for (int i = 0; i < container; i++)
        {
            long termin = _zufall.Zwischen(1_800_000, _v.AbholungBisMs - 4 * 3_600_000) / Uhr.TaktMs;
            var c = Neu(0, termin);
            int block = BesterBlock(c, -1, -1, 0, out _);
            if (block < 0) throw new InvalidOperationException("Der Bestand passt nicht ins Lager");
            var (bucht, reihe) = FreierPlatz(block, _plan.Bloecke[block].BuchtX(_plan.Bloecke[block].Buchten - 1), -1, c, 0);
            int lage = Hoehe(block, bucht, reihe);
            _stapel[block][Index(block, bucht, reihe, lage)] = c._id;
            c.Stelle(Ort.Lager, block, bucht, reihe, lage);
            c.Erreiche(Station.ImLager, 0);
            _angekommen++;
        }
        for (int nr = 0; nr < _halden.Count && jeHalde > 0; nr++)
        {
            NeueLieferung(0, Ort.Lager, nr, jeHalde);
            for (int rest = jeHalde; rest > 0; rest -= 15_000)
            {
                int i = Abwurf(nr, -1);
                if (i < 0) throw new InvalidOperationException("Der Bestand passt nicht auf die Halde");
                _halden[nr].Schuette(i, Grat(_plan.Halden[nr]), Math.Min(rest, 15_000));
            }
        }
    }

    private Kran NeuerKran(Hafenplan plan, int nr, List<Kran> schon)
    {
        var orte = new List<(int, int)>();
        foreach (var a in schon) orte.Add((plan.Krane[a._nr].Bahn, a._x));
        var k = new Kran { _nr = nr, _grund = (int)Grund.AufSchiff };
        k._x = k._zielX = FreieStelle(plan, nr, orte);
        Richte(k, plan);
        return k;
    }

    private Container Neu(int schiff, long termin)
    {
        var c = new Container
        {
            _id = ++_letzterContainer, _farbe = _zufall.Unter(8), _gewicht = _zufall.Zwischen(4_000, 28_000), _schiff = schiff,
            _termin = termin, _abholung = termin + _zufall.Zwischen(-_v.AbweichungMs, _v.AbweichungMs) / Uhr.TaktMs, _ausfahrt = _plan.Ausfahrten[_zufall.Unter(_plan.Ausfahrten.Length)],
        };
        _container.Add(c);
        return c;
    }

    public Hafenplan Plan => _plan;
    public Verkehr Verkehr { get; }
    public Vorgaben Vorgaben => _v;
    public IReadOnlyList<Kran> Krane => _krane;
    public Stapelregel Regel => (Stapelregel)_regel;
    internal void SetzeRegel(Stapelregel regel) => _regel = (int)regel;
    /// <summary>So oft wurde ein Container bewegt, nur weil er im Weg war.</summary>
    public long Umgestapelt
    {
        get
        {
            long n = 0;
            foreach (var s in _stapler) n += s._umgestapelt;
            return n;
        }
    }
    public IReadOnlyList<Container> Container => _container;
    public IReadOnlyList<Schiff> Schiffe => _schiffe;
    public IReadOnlyList<Stapler> Stapler => _stapler;
    /// <summary>Auf die Karte gekommen.</summary>
    public long Angekommen => _angekommen;
    /// <summary>Auf einem Lkw von der Karte gefahren.</summary>
    public long Ausgeliefert => _ausgeliefert;
    /// <summary>Schiffe, die leer wieder abgelegt haben.</summary>
    public long Abgefertigt => _abgefertigt;

    public Container? FindeContainer(int id)
    {
        int a = 0, b = _container.Count - 1;
        while (a <= b)
        {
            int m = (a + b) / 2;
            if (_container[m]._id == id) return _container[m];
            if (_container[m]._id < id) a = m + 1; else b = m - 1;
        }
        return null;
    }

    public Schiff? FindeSchiff(int id)
    {
        foreach (var s in _schiffe) if (s._id == id) return s;
        return null;
    }

    /// <summary>Die Nummer eines Schiffs sagt, zu welchem Fahrplan es gehört und das wievielte es dort ist.</summary>
    public Linienverkehr FahrplanVon(int schiff) => _v.Linien[(schiff - 1) % _v.Linien.Length];

    public string Schiffsname(int id)
    {
        var namen = FahrplanVon(id).Namen;
        return namen[(id - 1) / _v.Linien.Length % namen.Length];
    }

    /// <summary>Stelle und Richtung der Schiffsmitte auf Ein- oder Auslauf. Bis zum Warteplatz fahren alle Schiffe einer Linie auf derselben Geraden.</summary>
    public ((int X, int Y) Ort, (int Dx, int Dy) Richtung) AufSee(Schiff s, int stelle)
    {
        if (Platz(s) is not { } p) return ((FahrplanVon(s._id).ZufahrtX, _v.Schiffsweg.SeeY + stelle), (0, 1000));
        var weg = s.Phase == Schiffsphase.Auslauf ? p.Auslauf : p.Einlauf;
        return (weg.Ort(stelle), weg.Richtung(stelle));
    }

    public int ImStapel(int block, int bucht, int reihe, int lage) => _stapel[block][Index(block, bucht, reihe, lage)];

    public int Hoehe(int block, int bucht, int reihe)
    {
        int h = 0;
        while (h < _plan.Bloecke[block].Lagen && ImStapel(block, bucht, reihe, h) != 0) h++;
        return h;
    }

    private int Index(int block, int bucht, int reihe, int lage) => (bucht * Block.Reihen + reihe) * _plan.Bloecke[block].Lagen + lage;

    private void ZumKran(Fahrzeug z, int kran)
    {
        z._aufgabe = (int)Aufgabe.ZumKran;
        z._kran = kran;
        Verkehr.Schicke(z, Kranspur(kran));
    }

    internal void Schritt(long takt)
    {
        FuehreSchiffe(takt);
        if (takt % 20 == 7) HoleZugmaschinenZurueck();
        if (takt % 20 == 13) StelleAusstehende();
        if (takt % 20 == 1) VerteileKrane();
        BewegeKrane();
        foreach (var k in _krane) FuehreKran(k, takt);
        FuehreFahrzeuge(takt);
        if (_raeumt && takt % 4 == 2) Raeume(takt);
        TeileStaplerEin(takt);
        if (_raeumt && takt % 20 == 3) SchickeStaplerWeg(takt);
        foreach (var s in _stapler) FuehreStapler(s, takt);
        FuehreRadlader(takt);
        Verkehr.Schritt(takt);
    }

    // ---------------------------------------------------------------- Schiffe

    private const int Schiffsabstand = 200_000;

    private void FuehreSchiffe(long takt)
    {
        for (int i = 0; i < _naechstes.Length; i++)
        {
            if (takt < _naechstes[i] || Liegeplaetze(_v.Linien[i].Ware) == 0) continue;
            bool platz = true; // gibt es draußen keinen mehr, kommt das nächste später
            foreach (var s in _schiffe) if (Fahrlinie(s) == i && s.Phase == Schiffsphase.Einlauf && s._s <= 2 * Schiffsabstand) platz = false;
            if (platz) NeuesSchiff(i, takt);
        }
        Span<int> vordermann = stackalloc int[_naechstes.Length]; // je Fahrplan das vorige Schiff, das noch einläuft
        foreach (var s in _schiffe)
        {
            s._ms += Uhr.TaktMs;
            switch (s.Phase)
            {
                case Schiffsphase.Einlauf:
                    Laufe(s, vordermann[Fahrlinie(s)] == 0 ? null : FindeSchiff(vordermann[Fahrlinie(s)]), takt);
                    vordermann[Fahrlinie(s)] = s._id;
                    break;
                case Schiffsphase.Heran:
                    if (s._ms >= SeitwaertsMs) Phase(s, Schiffsphase.Festmachen);
                    break;
                case Schiffsphase.Festmachen:
                    if (s._ms >= LeinenMs) Phase(s, Schiffsphase.Loeschen);
                    break;
                case Schiffsphase.Loeschen:
                    bool jemandDran = false;
                    if (s.Leer) foreach (var k in _krane) jemandDran |= k._schiff == s._id;
                    if (s.Leer && !jemandDran) Phase(s, Schiffsphase.Losmachen);
                    break;
                case Schiffsphase.Losmachen:
                    if (s._ms < LeinenMs) break;
                    s._wartetAuf = ImFahrwasser(s);
                    s._grund = (int)(s._wartetAuf != 0 ? Grund.FahrwasserBesetzt : Grund.Keiner);
                    if (s._wartetAuf == 0) Phase(s, Schiffsphase.Ablegen);
                    break;
                case Schiffsphase.Ablegen:
                    if (s._ms < SeitwaertsMs) break;
                    s._s = s._stelle;
                    _abgefertigt++;
                    Phase(s, Schiffsphase.Auslauf);
                    break;
                case Schiffsphase.Auslauf:
                    Fahre(s, _plan.Kanten[s._platz].Auslauf.Laenge + 1_000_000, 0);
                    break;
            }
        }
        for (int i = _schiffe.Count - 1; i >= 0; i--)
            if (_schiffe[i].Phase == Schiffsphase.Auslauf && _schiffe[i]._s >= _plan.Kanten[_schiffe[i]._platz].Auslauf.Laenge) _schiffe.RemoveAt(i);
    }

    private int Fahrlinie(Schiff s) => (s._id - 1) % _v.Linien.Length;

    /// <summary>Bis zum Warteplatz darf jedes Schiff. Weiter nur mit freiem Liegeplatz und wenn vor dem Kai gerade niemand manövriert.</summary>
    private void Laufe(Schiff s, Schiff? davor, long takt)
    {
        int bis = _v.Warteplatz;
        s._grund = s._wartetAuf = 0;
        if (s._platz >= 0 && s._s <= bis && !Taugt(s._platz, s._stelle)) s._platz = -1; // dort wird gerade umgebaut
        if (s._platz < 0 && (takt % 8 == 0 || s._s == 0) && (davor == null || davor._platz >= 0)) SucheStelle(s);
        int ziel = s._platz >= 0 ? _plan.Kanten[s._platz].Davor + s._stelle : 0;
        if (s._s > _v.Warteplatz) bis = ziel;
        else if (s._platz < 0) s._grund = (int)Grund.LiegeplatzBesetzt;
        else if ((s._wartetAuf = ImFahrwasser(s)) != 0) s._grund = (int)Grund.FahrwasserBesetzt;
        else bis = ziel;
        if (davor != null && davor._s - Schiffsabstand < bis)
        {
            bis = Math.Max(s._s, davor._s - Schiffsabstand);
            s._grund = (int)Grund.Vordermann;
            s._wartetAuf = davor._id;
        }
        Fahre(s, bis, s._platz >= 0 ? _plan.Kanten[s._platz].LangsamAb : _v.Warteplatz + 350_000);
        if (s._s > _v.Warteplatz && s._s >= ziel - 200)
        {
            s._tempo = 0;
            Phase(s, Schiffsphase.Heran);
        }
    }

    /// <summary>So viele Krane können für diese Ware zugleich arbeiten. Ohne einen kommt kein Schiff, und je mehr es sind, desto öfter kommt eins.</summary>
    private int Liegeplaetze(string ware)
    {
        int n = 0;
        for (int b = 0; b < _plan.Bahnen.Length; b++)
        {
            int krane = 0, plaetze = 0;
            for (int p = 0; p < _krane.Count; p++) if (_bereit[p].Length == 0 && _plan.Krane[p].Ware == ware && _plan.Krane[p].Bahn == b) krane++;
            foreach (int s in _plan.Bahnen[b].Plaetze) if (WasStandFehlt(s, ware != Vorgaben.Container).Length == 0) plaetze++;
            n += Math.Min(krane, plaetze);
        }
        return n;
    }

    /// <summary>
    /// Nummer eines anderen Schiffs, das gerade zwischen Warteplatz und Kai fährt, sonst 0. Ein auslaufendes zählt so lange,
    /// bis es am eigenen Liegeplatz vorbei und weit genug weg ist. Alle Wege hinaus enden an derselben Stelle.
    /// </summary>
    private int ImFahrwasser(Schiff ich)
    {
        int weg = _plan.Kanten[ich._platz].Auslauf.Laenge - ich._stelle - Schiffsabstand;
        foreach (var s in _schiffe)
        {
            if (s == ich) continue;
            if (s.Phase is Schiffsphase.Heran or Schiffsphase.Ablegen || (s.Phase == Schiffsphase.Einlauf && s._s > _v.Warteplatz) || (s.Phase == Schiffsphase.Auslauf && _plan.Kanten[s._platz].Auslauf.Laenge - s._s > weg)) return s._id;
        }
        return 0;
    }

    /// <summary>So lange dauert es quer zwischen Fahrlinie und Kai.</summary>
    public const int SeitwaertsMs = (int)(Hafenplan.Fahrlinie * 1000L / SchiffSeitlich);

    private static void Phase(Schiff s, Schiffsphase p)
    {
        s._phase = (int)p;
        s._ms = 0;
        s._grund = s._wartetAuf = 0;
    }

    private static void Fahre(Schiff s, int bis, int langsamAb)
    {
        long zumBogen = Math.Max(0, langsamAb - s._s), zumHalt = Math.Max(0, bis - s._s);
        long grenze = Karte.Wurzel((long)SchiffLangsam * SchiffLangsam + 2 * SchiffBremse * zumBogen);
        if (langsamAb == 0) grenze = s._s < s._stelle + 500_000 ? SchiffLangsam : SchiffTempo;
        long halt = Karte.Wurzel(2 * SchiffBremse * zumHalt);
        long v = Math.Min(Math.Min(s._tempo + SchiffBremse / 2, SchiffTempo), Math.Min(grenze, Math.Max(halt, zumHalt > 200 ? 100 : 0)));
        s._tempo = (int)v;
        s._s = (int)Math.Min(s._s + v / 2, bis);
    }

    private void NeuesSchiff(int linie, long takt)
    {
        var s = new Schiff { _id = _fahrten[linie] * _v.Linien.Length + linie + 1, _name = _fahrten[linie], _tempo = SchiffTempo };
        _fahrten[linie]++;
        if (takt < 10) s._s = _v.Warteplatz + 100_000; // Das erste ist beim Start schon fast da
        var plan = _v.Linien[linie];
        if (plan.Ware == Vorgaben.Container) BeladeMitContainern(s, takt); else BeladeMitSchuettgut(s, plan, _wetter[linie]);
        _schiffe.Add(s);
        int abstand = plan.JeKranMs / Liegeplaetze(plan.Ware), streuung = (int)((long)abstand * plan.StreuungProzent / 100_000);
        _naechstes[linie] = takt + (abstand + _wetter[linie].Zwischen(-streuung, streuung)) / Uhr.TaktMs;
    }

    private void BeladeMitContainern(Schiff s, long takt)
    {
        int plaetze = _v.SchiffBuchten * _v.SchiffReihen;
        int anzahl = Math.Min(_zufall.Zwischen(_v.ContainerVon, _v.ContainerBis), plaetze * _v.SchiffLagen);
        for (int n = 0; n < anzahl; n++)
        {
            int platz = n % plaetze;
            var c = Neu(s._id, takt + _zufall.Zwischen(_v.AbholungVonMs, _v.AbholungBisMs) / Uhr.TaktMs);
            c.Stelle(Ort.Schiff, s._id, platz % _v.SchiffBuchten, platz / _v.SchiffBuchten, n / plaetze);
            c.Erreiche(Station.AnBord, takt);
        }
        // Bucht für Bucht, darin die obersten zuerst. Gelöscht wird vom Ende der Liste.
        for (int b = _v.SchiffBuchten - 1; b >= 0; b--)
            for (int l = 0; l < _v.SchiffLagen; l++)
                foreach (var c in _container)
                    if (c.Ort == Ort.Schiff && c._halter == s._id && c._bucht == b && c._lage == l) s._ladung.Add(c._id);
        _angekommen += anzahl;
    }

    /// <summary>Unterkante eines Containers auf dem Schiff über Wasser.</summary>
    public static int SchiffLageHoehe(int lage) => SchiffBoden + lage * Portsim.Simulation.Container.Hoehe;

    // ------------------------------------------------------------------- Kran

    /// <summary>
    /// Der Ablauf ist für jede Ware derselbe: über das Schiff, senken, greifen, heben, an Land schwenken, absetzen.
    /// Was dabei greift und wohin es geht, entscheidet die Ware des Liegeplatzes.
    /// </summary>
    private void FuehreKran(Kran k, long takt)
    {
        var schiff = k._schiff != 0 ? FindeSchiff(k._schiff) : null;
        bool liegt = false;
        if (k.Phase == Kranphase.Bereit) foreach (var s in _schiffe) liegt = liegt || s.Phase == Schiffsphase.Loeschen && !s.Leer && Reicht(k._nr, s);
        if (liegt || k.Phase != Kranphase.Bereit)
        {
            if (k.Phase is Kranphase.Bereit or Kranphase.UeberFahrzeug) k._warten++; else k._arbeit++;
        }
        k._ms += Uhr.TaktMs;
        if (k._ms < k._dauer) return;
        switch (k.Phase)
        {
            case Kranphase.Bereit:
                k._ms = k._dauer = 0;
                if (k.Faehrt) { k._grund = (int)Grund.Unterwegs; return; }
                if (!Vorhaben(k, takt, out var warum)) { k._grund = (int)warum; return; }
                k._grund = 0;
                Weiter(k, Kranphase.ZumSchiff, Schwenk(k));
                break;
            case Kranphase.ZumSchiff:
                Weiter(k, Kranphase.SenkenSchiff, Hub(k, k._sz, false));
                break;
            case Kranphase.SenkenSchiff:
                Weiter(k, Kranphase.Greifen, Schuettet(k) ? _v.Greifer.SchliessenMs : GreifenMs);
                break;
            case Kranphase.Greifen when Schuettet(k) && schiff is not { _menge: > 0 }: // der Nachbar hat das Letzte geholt
                Weiter(k, Kranphase.HebenSchiff, Hub(k, k._sz, false));
                break;
            case Kranphase.Greifen:
                if (!(Schuettet(k) ? GreifeSchuettgut(k, schiff!, out var voll) : GreifeContainer(k, schiff!, takt, out voll))) { k._grund = (int)voll; k._ms = k._dauer; k._arbeit--; k._warten++; return; }
                k._grund = 0;
                Weiter(k, Kranphase.HebenSchiff, Hub(k, k._sz, true));
                break;
            case Kranphase.HebenSchiff:
                k._bucht = -1; // jetzt ist über dem Schiff Platz für den nächsten Kran
                Weiter(k, Kranphase.ZumLand, Schwenk(k));
                break;
            case Kranphase.ZumLand when k._container == 0 && k._menge == 0:
                Weiter(k, Kranphase.Bereit, 0);
                break;
            case Kranphase.ZumLand:
            case Kranphase.UeberFahrzeug:
                if (k._halde < 0) k._fahrzeug = AmKran(k)?._id ?? 0;
                if (k._halde < 0 && k._fahrzeug == 0 && Schuettet(k) && ZurHalde(k)) { Weiter(k, Kranphase.ZumLand, Schwenk(k)); return; }
                if (k._halde < 0 && k._fahrzeug == 0)
                {
                    Weiter(k, Kranphase.UeberFahrzeug, 0);
                    k._grund = (int)(Schuettet(k) ? Grund.AufLkw : Grund.AufZugmaschine);
                    k._ms = 0;
                    return;
                }
                k._grund = 0;
                Weiter(k, Kranphase.SenkenLand, Hub(k, k._lz, true));
                break;
            case Kranphase.SenkenLand:
                Weiter(k, Kranphase.Loesen, Schuettet(k) ? _v.Greifer.OeffnenMs : LoesenMs);
                break;
            case Kranphase.Loesen:
                if (Schuettet(k)) Schuette(k); else GibAnFahrzeug(k, takt);
                Weiter(k, Kranphase.HebenLand, Hub(k, k._lz, false));
                break;
            case Kranphase.HebenLand:
                if (k._fahrzeug != 0 && Schuettet(k)) SchickeKipper(k);
                else if (k._fahrzeug != 0) SchickeZumLager(k, takt);
                if (k._menge > 0) { Weiter(k, Kranphase.UeberFahrzeug, 0); break; } // der Rest kommt in den nächsten Kipper
                if (Vorhaben(k, takt, out _)) Weiter(k, Kranphase.ZumSchiff, Schwenk(k));
                else Weiter(k, Kranphase.Bereit, 0);
                break;
        }
    }

    /// <summary>Hat dieser Kran einen Greifer und schüttet auf eine Halde?</summary>
    private bool Schuettet(Kran k) => _plan.Krane[k._nr].Greifer;

    /// <summary>Abstand der Containerreihen an Deck.</summary>
    public const int SchiffReihe = 2_520;

    private bool GreifeContainer(Kran k, Schiff schiff, long takt, out Grund warum)
    {
        var c = FindeContainer(k._ziel)!;
        int block = BesterBlock(c, Kranspur(k._nr), _plan.Krane[k._nr].Terminal, takt, out warum);
        if (block < 0) return false;
        schiff._ladung.Remove(c._id);
        _angekuendigt[block]++;
        k._container = c._id;
        c.Stelle(Ort.Kran, block); // der Halter merkt sich, für welchen Block er bestimmt ist
        c.Erreiche(Station.AmHaken, takt);
        return true;
    }

    private void GibAnFahrzeug(Kran k, long takt)
    {
        var f = Verkehr.Finde(k._fahrzeug)!;
        var c = FindeContainer(k._container)!;
        f._container = c._id;
        f._block = c._halter;
        c.Stelle(Ort.Fahrzeug, f._id);
        c.Erreiche(Station.AufZugmaschine, takt);
        k._container = 0;
    }

    /// <summary>Der Haken ist oben, erst jetzt darf das Fahrzeug los.</summary>
    private void SchickeZumLager(Kran k, long takt)
    {
        var f = Verkehr.Finde(k._fahrzeug)!;
        k._fahrzeug = 0;
        BringeInsLager(f, takt);
    }

    /// <summary>Eine beladene Zugmaschine fährt zu ihrem Block, dorthin, wo der Container voraussichtlich hinkommt.</summary>
    private void BringeInsLager(Fahrzeug f, long takt)
    {
        f._aufgabe = (int)Aufgabe.ZumLager;
        var ziel = _plan.Bloecke[f._block];
        int wunsch = ziel.BuchtX(Math.Max(0, FreierPlatz(f._block, ziel.BuchtX(ziel.Buchten / 2), -1, FindeContainer(f._container)!, takt).Bucht));
        int halt = FreierHalt(ziel.Haltebuchten, ziel.Achse, wunsch);
        Verkehr.Schicke(f, halt >= 0 ? halt : ziel.Haltebuchten[0]);
    }

    private static void Weiter(Kran k, Kranphase p, int dauer)
    {
        if (k.Phase != p) k._ms = Math.Max(0, k._ms - k._dauer); // der angebrochene Takt geht nicht verloren
        k._phase = (int)p;
        k._dauer = dauer;
    }

    /// <summary>Höhe der Last am Haken: der Container unter dem Greifrahmen oder der Greifer selbst.</summary>
    public int Lasthoehe(int kran) => _plan.Krane[kran].Greifer ? _v.Greifer.Hoehe : Portsim.Simulation.Container.Hoehe;

    /// <summary>Dauer für den Haken von ganz oben bis hierher oder zurück.</summary>
    private int Hub(Kran k, int hoehe, bool beladen)
    {
        int tempo = Schuettet(k) ? beladen ? _v.Greifer.HebenTempo : _v.Greifer.SenkenTempo : beladen ? HebenVoll : SenkenLeer;
        return (int)((Hakenhoehe - hoehe - Lasthoehe(k._nr)) * 1000L / tempo) + 2_000;
    }

    private int Schwenk(Kran k)
    {
        var (x, y) = Kranort(k._nr);
        return SchwenkenMs + Math.Abs(_plan.Krane[k._nr].Achse.Hier((long)k._sx - x, (long)k._sy - y).X) * 150 / 1000;
    }

    private Fahrzeug? AmKran(Kran k)
    {
        foreach (var f in Verkehr.Fahrzeuge)
            if (f.Aufgabe is Aufgabe.ZumKran or Aufgabe.LadenAmKran && f._kran == k._nr && f._container == 0 && Verkehr.Angekommen(f)) return f;
        return null;
    }

    // ------------------------------------------------------------------ Lager

    /// <summary>Freie Plätze, abzüglich der angekündigten Container.</summary>
    public int Frei(int block)
    {
        var b = _plan.Bloecke[block];
        int frei = -_angekuendigt[block];
        for (int i = 0; i < b.Buchten; i++)
        {
            int hinten = Hoehe(block, i, 1), vorn = Hoehe(block, i, 0);
            frei += 2 * b.Lagen - vorn - hinten;
        }
        return frei;
    }

    /// <summary>
    /// Der Block für einen Container, der bei „von“ auf ein Fahrzeug kommt, oder -1, wenn überall nur noch die Reserve zum Umstapeln oder keine Haltebucht frei ist.
    /// Was abgerissen werden soll, bekommt nur noch etwas, wenn sonst nichts da ist.
    /// Einfach: der leerste. Klug: der mit dem besten Platz, solange dort nicht schon viele anstehen.
    /// </summary>
    private int BesterBlock(Container c, int von, int terminal, long takt, out Grund warum, bool raeumt = false)
    {
        warum = Grund.Unfertig;
        if (terminal >= 0 && von < 0) return -1;
        bool Kommt(int b, int hoechstens) => terminal < 0 || (_plan.Bloecke[b].Terminal == terminal && _versorgt[b] && _plan.Netz.Weg(von, _plan.Bloecke[b].Haltebuchten[0]) < hoechstens);
        bool Gut(int b) => !_plan.Bloecke[b].Abriss && Kommt(b, Netz.AbrissKosten);
        bool bleibt = raeumt;
        for (int b = 0; b < _plan.Bloecke.Length; b++) bleibt |= Gut(b);
        int beste = -1;
        long bestens = long.MaxValue;
        for (int b = 0; b < _plan.Bloecke.Length; b++)
        {
            var ziel = _plan.Bloecke[b];
            if (bleibt ? !Gut(b) : !Kommt(b, int.MaxValue)) continue;
            int frei = Frei(b);
            if (frei <= _v.Reserve) { if (warum == Grund.Unfertig) warum = Grund.LagerVoll; continue; }
            if (Unterwegs(b) >= ziel.Haltebuchten.Length - ziel.Lkw) { warum = Grund.KeinHalteplatz; continue; }
            long kosten = -frei + 4 * ziel.Tief;
            if (Regel == Stapelregel.Klug)
            {
                var block = _plan.Bloecke[b];
                int x = block.BuchtX(block.Buchten / 2);
                var (bucht, reihe) = FreierPlatz(b, x, -1, c, takt);
                kosten = Platzkosten(b, bucht, reihe, x, c, takt) + _angekuendigt[b] * Schlange + ziel.Tief * Tragen;
                foreach (var f in Verkehr.Fahrzeuge) if (f.Aufgabe == Aufgabe.Holen && f._block == b) kosten += Schlange;
            }
            if (kosten >= bestens) continue;
            bestens = kosten;
            beste = b;
        }
        return beste;
    }

    /// <summary>Teilen sich zwei Blöcke die Haltebuchten?</summary>
    private bool GleichesLager(int a, int b) => a >= 0 && b >= 0 && a < _plan.Bloecke.Length && _plan.Bloecke[a].Vorn == _plan.Bloecke[b].Vorn;

    /// <summary>Container am Haken oder auf Zugmaschinen, die an diesem Lager noch eine Haltebucht brauchen.</summary>
    private int Unterwegs(int block)
    {
        int n = 0;
        foreach (var k in _krane) if (k._container != 0 && GleichesLager(FindeContainer(k._container)!._halter, block)) n++;
        foreach (var f in Verkehr.Fahrzeuge) if (f._art == _v.Zugmaschine && f._container != 0 && GleichesLager(f._block, block)) n++;
        return n;
    }

    /// <summary>
    /// Der Platz im Block. Die einfachste Regel nimmt den nächsten freien, hinten zuerst, damit vorn nichts im Weg steht.
    /// Die kluge vergleicht, was jeder Platz später an Umstapeln und Weg kostet.
    /// Für beide gilt: Vorn steht nie mehr als eine Lage höher als hinten. So bleibt jeder freie Platz erreichbar,
    /// und neben der Bucht, die gerade geräumt wird, sind dank der Reserve immer noch mindestens zwei frei.
    /// Ebenfalls für beide: Nichts kommt auf oder vor einen Container, dessen Lkw schon unterwegs ist, solange im Block etwas anderes frei ist.
    /// Sonst stellen zwei Reach Stacker, die im selben Block freiräumen, einander die Container immer wieder davor.
    /// Mit „von“ und „bis“ kommen nur Buchten infrage, die der Reach Stacker gerade erreicht. Bucht -1 heißt: dort ist nichts frei.
    /// </summary>
    private (int Bucht, int Reihe) FreierPlatz(int block, int x, int ohneBucht, Container c, long takt, int von = int.MinValue, int bis = int.MaxValue)
    {
        var b = _plan.Bloecke[block];
        var beste = (Bucht: -1, Reihe: 0);
        long bestens = long.MaxValue;
        bool woanders = false; // außerhalb der Reichweite ginge es, ohne jemanden zu verstellen
        for (int i = 0; i < b.Buchten; i++)
        {
            if (i == ohneBucht) continue;
            bool erreicht = b.BuchtX(i) >= von && b.BuchtX(i) <= bis;
            if (!erreicht && woanders) continue;
            int hinten = Hoehe(block, i, 1), vorn = Hoehe(block, i, 0);
            bool hintenFrei = hinten < b.Lagen, vornFrei = vorn < b.Lagen && vorn <= hinten;
            if (Regel == Stapelregel.Klug)
            {
                for (int r = 0; r < Block.Reihen; r++)
                {
                    if (!(r == 1 ? hintenFrei : vornFrei)) continue;
                    bool stoert = Verstellt(block, i, r);
                    if (!erreicht) { woanders |= !stoert; continue; }
                    long k = Platzkosten(block, i, r, x, c, takt) + (stoert ? Verboten : 0);
                    if (k >= bestens) continue;
                    bestens = k;
                    beste = (i, r);
                }
                continue;
            }
            int reihe = hintenFrei ? 1 : vornFrei ? 0 : -1;
            if (reihe < 0) continue;
            if (Verstellt(block, i, reihe) && reihe == 1 && vornFrei && !Verstellt(block, i, 0)) reihe = 0;
            bool imWeg = Verstellt(block, i, reihe);
            if (!erreicht) { woanders |= !imWeg; continue; }
            long weit = Math.Abs((long)b.BuchtX(i) - x) + (imWeg ? Verboten : 0);
            if (weit >= bestens) continue;
            bestens = weit;
            beste = (i, reihe);
        }
        return bestens >= Verboten && woanders ? (-1, 0) : beste; // lieber warten, bis der andere Platz erreichbar ist
    }

    private const long Verboten = 1_000_000_000;

    /// <summary>Stünde ein weiterer Container hier einem im Weg, dessen Lkw schon kommt?</summary>
    private bool Verstellt(int block, int bucht, int reihe)
    {
        int lage = Hoehe(block, bucht, reihe);
        for (int l = 0; l < lage; l++)
        {
            if (FindeContainer(ImStapel(block, bucht, reihe, l))!._lkw != 0) return true;
            if (reihe == 0 && ImStapel(block, bucht, 1, l) is var h and not 0 && FindeContainer(h)!._lkw != 0) return true;
        }
        return false;
    }

    // Gewichte der klugen Regel. Einheit ist ungefähr eine Minute, die ein Stapel ungünstig steht.
    private const int Umstapeln = 900, Unsicher = 20, Leerplatz = 400, Schlange = 10, Tragen = 150;

    /// <summary>
    /// Was der Platz voraussichtlich kostet. Steht darunter oder dahinter etwas, das früher geholt wird, muss dieser Container
    /// noch einmal weg. Termine stimmen nur ungefähr, deshalb steigt das Risiko, je näher zwei beieinanderliegen.
    /// Sonst gilt: möglichst knapp passend, damit Stapel mit späten Terminen für späte Container frei bleiben.
    /// </summary>
    private long Platzkosten(int block, int bucht, int reihe, int x, Container c, long takt)
    {
        var b = _plan.Bloecke[block];
        int lage = Hoehe(block, bucht, reihe);
        long frueh = long.MaxValue;
        for (int l = 0; l < lage; l++)
        {
            frueh = Math.Min(frueh, Wann(ImStapel(block, bucht, reihe, l)));
            if (reihe == 0 && ImStapel(block, bucht, 1, l) is var h and not 0) frueh = Math.Min(frueh, Wann(h));
        }
        long kosten = Math.Abs((long)b.BuchtX(bucht) - x) / 10_000;
        if (frueh == long.MaxValue) return kosten + Leerplatz;
        const long minute = 60_000 / Uhr.TaktMs;
        long luft = (frueh - (c._lkw != 0 ? 0 : c._termin)) / minute;
        long risiko = Math.Clamp(Unsicher - luft, 0, 2 * Unsicher); // Hälfte bei gleichem Termin, sicher ab der doppelten Spanne
        kosten += Umstapeln * risiko / (2 * Unsicher);
        // Muss er ohnehin noch einmal weg, dann wenigstens spät
        return kosten + (luft >= 0 ? Math.Min(luft / 2, Leerplatz) : Math.Max(0, Leerplatz - (frueh - takt) / minute / 2));
    }

    /// <summary>Wann er geht, soweit der Hafen es weiß: sofort, wenn sein Lkw schon unterwegs ist, sonst zum Termin.</summary>
    private long Wann(int id)
    {
        var c = FindeContainer(id)!;
#if PROBE_PLANUNG
        return c._id; // absichtlicher Fehler: Die Regel sieht die Termine nicht mehr
#else
        return c._lkw != 0 ? 0 : c._termin;
#endif
    }

    /// <summary>Was steht über oder vor diesem Container im Weg? Null, wenn er frei steht.</summary>
    private Container? ImWeg(Container c)
    {
        int block = c._halter, oben = Hoehe(block, c._bucht, c._reihe) - 1;
        if (c._reihe == 1)
        {
            int vorn = Hoehe(block, c._bucht, 0);
            // Über die vordere Reihe greift er nur hinweg, wenn sie höchstens eine Lage höher ist als sein Ziel
            if (vorn > oben + 1) return FindeContainer(ImStapel(block, c._bucht, 0, vorn - 1));
            if (oben == c._lage) return null;
        }
        return oben > c._lage ? FindeContainer(ImStapel(block, c._bucht, c._reihe, oben)) : null;
    }

    // ----------------------------------------------------------- Zugmaschinen

    /// <summary>Container, die der Kran noch an Land bringen muss, sobald oder während sein Schiff liegt. Gezählt wird nur, bis genug beisammen sind.</summary>
    private int Rest(int kran, int genug)
    {
        int n = _krane[kran]._container != 0 ? 1 : 0;
        foreach (var s in _schiffe)
        {
            if (n >= genug) return genug;
            if (s.Leer || s.Phase is not (Schiffsphase.Heran or Schiffsphase.Festmachen or Schiffsphase.Loeschen) || !Reicht(kran, s)) continue;
            int seine = 0, krane = 0;
            for (int k = 0; k < _krane.Count; k++) if (Reicht(k, s)) krane++;
            for (int i = 0; i < s._ladung.Count && seine < (genug - n) * krane; i++) if (_plan.Reicht(_krane[kran]._stand, s._platz, s._stelle, FindeContainer(s._ladung[i])!._bucht)) seine++;
            n += (seine + krane - 1) / krane;
        }
        return Math.Min(n, genug);
    }

    /// <summary>Hat ein anderer Kran den letzten Container geholt, wartet hier keine Zugmaschine auf ein Schiff, das noch gar nicht da ist.</summary>
    private void HoleZugmaschinenZurueck()
    {
        foreach (var f in Verkehr.Fahrzeuge)
            if (f.Aufgabe == Aufgabe.ZumKran && f._container == 0 && _krane[f._kran] is { _schiff: 0, _container: 0, _fahrzeug: 0 } && Rest(f._kran, 1) == 0) NaechstesZiel(f);
    }

    private int Zugeteilt(int kran, Fahrzeug ohne)
    {
        int n = 0;
        foreach (var f in Verkehr.Fahrzeuge) if (f != ohne && f.Aufgabe == Aufgabe.ZumKran && f._kran == kran) n++;
        return n;
    }

    /// <summary>Solange das Lager voll ist, hebt der Kran nichts mehr vom Schiff und braucht auch keine Zugmaschine.</summary>
    private bool Stockt(int kran) => _krane[kran]._grund == (int)Grund.LagerVoll && _krane[kran]._container == 0;

    /// <summary>Der Kran, der noch eine Zugmaschine brauchen kann, oder -1. Unter dem Kran steht eine, dahinter wartet höchstens die nächste.</summary>
    private int WaehleKran(Fahrzeug z)
    {
        int beste = -1;
        long bestens = long.MaxValue;
        for (int k = 0; k < _krane.Count; k++)
        {
            if (Kranspur(k) < 0 || _plan.Krane[k].Terminal != TerminalVon(z)) continue; // schlägt nicht auf Fahrzeuge um oder gehört zu einem anderen Terminal
            if (Stockt(k)) continue;
            var spur = _plan.Netz.Spuren[Kranspur(k)];
            int da = Zugeteilt(k, z);
            if (da >= spur.Neben!.Plaetze || Rest(k, da + 1) <= da) continue;
            int hin = Verkehr.Fahrzeit(z, spur.Id);
            long kosten = da * 100_000_000_000L + hin;
            if (kosten >= bestens || hin == int.MaxValue) continue;
            bestens = kosten;
            beste = k;
        }
        return beste;
    }

    /// <summary>Eine leere Zugmaschine fährt zum Kran, wenn dort eine fehlt, sonst auf einen freien Abstellplatz.</summary>
    private void NaechstesZiel(Fahrzeug z)
    {
        z._stapler = -1;
        int k = Vorgemerkt(z) ? -1 : WaehleKran(z);
#if PROBE_ABSTELLEN
        for (int i = 0; i < _krane.Count && k < 0; i++) if (Kranspur(i) is >= 0 and var spur && Verkehr.Fahrzeit(z, spur) != int.MaxValue) k = i; // absichtlicher Fehler: Sie warten wieder unter dem Kran, auch ohne Schiff
#endif
        if (k >= 0) { ZumKran(z, k); return; }
        z._aufgabe = (int)Aufgabe.Abstellen;
        if (FreierAbstellplatz(z) is >= 0 and var platz) Verkehr.Schicke(z, platz);
    }

    /// <summary>Ein Abstellplatz im eigenen Terminal, möglichst nah am ersten Block. Steht dort noch jemand, dann nur zur Not. -1 heißt: alle vergeben.</summary>
    private int FreierAbstellplatz(Fahrzeug z)
    {
        int beste = -1, terminal = TerminalVon(z);
        long bestens = long.MaxValue;
        (int X, int Y)? block = null;
        foreach (var b in _plan.Bloecke) if (block == null && b.Terminal == terminal) block = b.Achse.Welt(b.ErsteBuchtX, b.FahrspurY);
        foreach (var a in _plan.Abstellplaetze)
        {
            if (a.Terminal != terminal) continue;
            int vergeben = 0;
            bool besetzt = false;
            foreach (var f in Verkehr.Fahrzeuge)
            {
                if (f != z && f._ziel == a.Spur) vergeben++;
                besetzt |= f != z && f._spuren.Contains(a.Spur);
            }
            int hin = Verkehr.Fahrzeit(z, a.Spur);
            if (vergeben >= a.Plaetze || hin == int.MaxValue) continue;
            var ort = Ladungsort(a.Spur, _v.Lkw);
            long kosten = (block is { } p ? Portsim.Simulation.Linie.Abstand(ort.X, ort.Y, p.X, p.Y) : hin) + (besetzt ? 1_000_000 : 0) + (hin >= Netz.AbrissKosten || a.Abriss ? 10_000_000 : 0); // was weg soll, nur wenn es nichts anderes gibt
            if (kosten >= bestens) continue;
            bestens = kosten;
            beste = a.Spur;
        }
        return beste;
    }

    /// <summary>Braucht ein Kran Nachschub, kommt vom Abstellplatz, wer dort am längsten steht. Sonst dreht um, wer erst auf dem Weg dorthin ist.</summary>
    private void RufeAb()
    {
        for (int t = 0; t < _plan.Terminals.Length; t++) if (Freie(t) is { } wer && WaehleKran(wer) is >= 0 and var k) ZumKran(wer, k);
    }

    /// <summary>Die Zugmaschine eines Terminals, die als Nächste losfahren kann, oder null.</summary>
    private Fahrzeug? Freie(int terminal, bool nurStehende = false)
    {
        Fahrzeug? wer = null;
        long bestens = long.MaxValue;
        foreach (var f in Verkehr.Fahrzeuge)
        {
            if (f.Aufgabe != Aufgabe.Abstellen || TerminalVon(f) != terminal || Vorgemerkt(f)) continue;
            bool da = Verkehr.Angekommen(f);
            if (!da && (nurStehende || Dahinter(f))) continue;
            long rang = da ? f._seit : long.MaxValue / 2 + Verkehr.Fahrzeit(f, f._ziel);
            if (rang >= bestens) continue;
            bestens = rang;
            wer = f;
        }
        return wer;
    }

    /// <summary>Steht sie auf dem Abstellplatz in der Reihe hinter einer anderen?</summary>
    private bool Dahinter(Fahrzeug z)
    {
        foreach (var f in Verkehr.Fahrzeuge) if (f != z && z._spuren[0] == z._ziel && f._spuren[0] == z._ziel && f._s > z._s) return true;
        return false;
    }

    private const int GeduldMs = 300_000; // so lange wartet eine Zugmaschine unter dem Kran, wenn das Lager voll ist, danach macht sie Platz

    /// <summary>Unter diesen Nebenspuren die nächste zu x in diesem Koordinatenkreuz, die noch niemandem versprochen ist. Steht dort noch jemand, dann nur zur Not. -1 heißt: alle vergeben.</summary>
    private int FreierHalt(int[] auswahl, Achse achse, int x)
    {
        int beste = -1;
        long bestens = long.MaxValue;
        foreach (int nr in auswahl)
        {
            bool vergeben = false, besetzt = false;
            foreach (var f in Verkehr.Fahrzeuge)
            {
                vergeben |= f._ziel == nr;
                besetzt |= f._spuren.Contains(nr);
            }
            if (vergeben) continue;
            long kosten = Math.Abs((long)HaltX(nr, achse, _v.Lkw) - x) + (besetzt ? 1_000_000 : 0);
            if (kosten >= bestens) continue;
            bestens = kosten;
            beste = nr;
        }
        return beste;
    }

    /// <summary>Mitte der Ladung, wenn ein Fahrzeug dieser Art auf dem vordersten Halt einer Nebenspur steht.</summary>
    private (int X, int Y) Ladungsort(int nebenspur, int art)
    {
        var s = _plan.Netz.Spuren[nebenspur];
        return s.Linie.Ort(s.Neben!.Halt - _v.Arten[art].Mitte);
    }

    private int HaltX(int nebenspur, Achse achse, int art) => achse.Hier(Ladungsort(nebenspur, art)).X;

    // ---------------------------------------------------------------- Räumen

    /// <summary>
    /// Ein Block, der abgerissen werden soll, wird leer gefahren: Wer gerade nichts zu tun hat, bringt Container von dort in einen anderen Block.
    /// Was ohnehin bald abgeholt wird, bleibt stehen.
    /// </summary>
    private void Raeume(long takt)
    {
        for (int b = 0; b < _plan.Bloecke.Length; b++)
        {
            var block = _plan.Bloecke[b];
            if (!block.Abriss || !_versorgt[b]) continue;
            int unterwegs = 0;
            foreach (var f in Verkehr.Fahrzeuge) if (f.Aufgabe == Aufgabe.Umlagern && GleichesLager(f._block, b)) unterwegs++;
            if (unterwegs >= block.Haltebuchten.Length - block.Lkw || Freie(block.Terminal, true) is not { } z || WaehleKran(z) >= 0) continue;
            int halt = FreierHalt(block.Haltebuchten, block.Achse, block.BuchtX(block.Buchten / 2));
            if (halt < 0 || Verkehr.Fahrzeit(z, halt) >= Netz.AbrissKosten) continue;
            foreach (var c in _container)
            {
                if (c.Ort != Ort.Lager || c._halter != b || c._lkw != 0 || c._abholung <= takt + 2_400 || ImWeg(c) != null || Hat(c._id) || BesterBlock(c, halt, block.Terminal, takt, out _, true) < 0) continue;
                (z._bestellt, z._block, z._aufgabe, c._lkw) = (c._id, b, (int)Aufgabe.Umlagern, z._id);
                Verkehr.Schicke(z, FreierHalt(block.Haltebuchten, block.Achse, block.BuchtX(c._bucht)));
                break;
            }
        }
    }

    // -------------------------------------------------------------- Fahrzeuge

    private void FuehreFahrzeuge(long takt)
    {
        if (takt % 10 == 0)
        {
            BestelleLkw(takt);
            BestelleKipper(takt);
            BestelleFuerKrane(takt);
        }
        if (takt % 4 == 0) RufeAb();
        for (int i = Verkehr.Fahrzeuge.Count - 1; i >= 0; i--)
        {
            var f = Verkehr.Fahrzeuge[i];
            if (!Verkehr.Angekommen(f)) continue;
            switch (f.Aufgabe)
            {
                case Aufgabe.ZumKran:
                    if (_plan.Krane[f._kran].Abriss && Rest(f._kran, 1) == 0) { NaechstesZiel(f); break; }
                    if (Stockt(f._kran) && (takt - f._seit) * Uhr.TaktMs > GeduldMs) { NaechstesZiel(f); break; }
                    f._grund = (int)(_krane[f._kran].Phase != Kranphase.Bereit ? Grund.AufKran : _krane[f._kran].Grund is Grund.LagerVoll or Grund.KeinHalteplatz ? Grund.AufKran : Grund.AufSchiff);
                    break;
                case Aufgabe.ZumTor:
                    f._aufgabe = (int)Aufgabe.AmTor;
                    f._seit = takt;
                    f._grund = (int)Grund.Abfertigung;
                    break;
                case Aufgabe.AmTor:
                    f._grund = (int)Grund.Abfertigung;
                    if ((takt - f._seit) * Uhr.TaktMs < _v.TorMs) break;
#if PROBE_GRUND
                    f._grund = 0; // absichtlicher Fehler: Er wartet, sagt aber nicht warum
#else
                    f._grund = (int)Grund.AufEinlass;
#endif
                    if ((takt - f._seit) * Uhr.TaktMs > GeduldMs && takt % 40 == 0 && Verkehr.Versperrt(f, takt)) { SchickeHeim(f); break; }
                    if (f._nutzlast > 0) { LassEin(f); break; }
                    var c = FindeContainer(f._bestellt)!;
                    if (c.Ort != Ort.Lager) break; // wird gerade umgestapelt
                    int drin = 0;
                    foreach (var g in Verkehr.Fahrzeuge) if (g.Aufgabe == Aufgabe.Holen && GleichesLager(g._block, c._halter)) drin++;
                    var lager = _plan.Bloecke[c._halter];
                    if (drin >= lager.Lkw) break;
                    int platz = FreierHalt(lager.Haltebuchten, lager.Achse, lager.BuchtX(c._bucht));
                    if (platz < 0) break;
                    if (Verkehr.Fahrzeit(f, platz) == int.MaxValue) { SchickeHeim(f); break; }
                    f._block = c._halter;
                    f._aufgabe = (int)Aufgabe.Holen;
                    Verkehr.Schicke(f, platz);
                    break;
                case Aufgabe.Abstellen:
                    f._grund = (int)Grund.KeineArbeit;
                    if (takt % 40 == 0 && _plan.Netz.Spuren[f._ziel].Neben != null && !IstAbstellplatz(f._ziel) && FreierAbstellplatz(f) is >= 0 and var besser) Verkehr.Schicke(f, besser);
                    break;
                case Aufgabe.Umlagern when f._container != 0:
                    f._grund = (int)Grund.LagerVoll;
                    int neu = BesterBlock(FindeContainer(f._container)!, f._ziel, TerminalVon(f), takt, out _);
                    if (neu < 0) break;
                    _angekuendigt[neu]++;
                    f._block = neu;
                    BringeInsLager(f, takt);
                    break;
                case Aufgabe.ZumLager:
                case Aufgabe.Umlagern:
                case Aufgabe.Holen:
                    f._grund = (int)Grund.AufStapler;
                    break;
                case Aufgabe.LadenAmKran:
                    f._grund = (int)Grund.AufKran;
                    break;
                case Aufgabe.Laden:
                    f._grund = (int)Grund.AufLader;
                    break;
                case Aufgabe.ZumRand:
                    if (f._menge > 0)
                    {
                        Verschiebe(Ort.Fahrzeug, f._id, Ort.Weg, 0, f._menge);
                        Verkehr.Entferne(f);
                        break;
                    }
                    if (f._container == 0) { Verkehr.Entferne(f); break; } // kam nicht bis zu seinem Lager
                    var raus = FindeContainer(f._container)!;
                    raus.Erreiche(Station.Weg, takt);
                    _container.Remove(raus);
                    _ausgeliefert++;
                    Verkehr.Entferne(f);
                    break;
            }
        }
    }

    /// <summary>Steht er auf einem Platz, der auch weiter einer ist?</summary>
    private bool IstAbstellplatz(int spur)
    {
        foreach (var a in _plan.Abstellplaetze) if (a.Spur == spur) return !a.Abriss;
        return false;
    }

    private const int LkwImAnmarsch = 6; // je Lkw-Platz am Lager. Mehr bekommen keinen Termin, sonst reicht die Schlange bis zum Kartenrand

    /// <summary>
    /// Ist ein Container fällig, kommt am Kartenrand ein leerer Lkw auf die Straße. Kommt das Lager nicht hinterher, wird sein Termin verschoben.
    /// </summary>
    private void BestelleLkw(long takt)
    {
        Span<int> wartet = stackalloc int[_plan.Bloecke.Length]; // je Block am ersten seines Lagers
        foreach (var g in Verkehr.Fahrzeuge)
            if (g._bestellt != 0 && g.Aufgabe is Aufgabe.ZumTor or Aufgabe.AmTor && FindeContainer(g._bestellt) is { Ort: Ort.Lager } b) wartet[_plan.Bloecke[b._halter].Vorn]++;
        Container? faellig = null;
        foreach (var c in _container)
            if (c.Ort == Ort.Lager && wartet[_plan.Bloecke[c._halter].Vorn] >= LkwImAnmarsch * _plan.Bloecke[c._halter].Lkw) continue;
            else if (c._lkw == 0 && c._abholung <= takt && c.Ort == Ort.Lager && _zugang[c._halter].Length > 0 && (faellig == null || c._abholung < faellig._abholung)) faellig = c;
        if (faellig == null) return;
        var zufahrten = _zugang[faellig._halter];
        int zufahrt = zufahrten[faellig._id % zufahrten.Length];
        if (Verkehr.Setze(_v.Lkw, zufahrt, _v.Arten[_v.Lkw].Laenge) is not { } f) return; // Zufahrt gerade belegt
        f._bestellt = faellig._id;
        faellig._lkw = f._id;
        ZumTor(f, zufahrt, faellig._halter);
    }

    /// <summary>Schickt einen Lkw von der Landstraße zu dem Tor, durch das er am schnellsten zu seinem Lager kommt. Wartende vor einem Tor zählen mit.</summary>
    private void ZumTor(Fahrzeug f, int zufahrt, int lager) => ZumTorVor(f, zufahrt, Haltebuchten(lager)[0]);

    private void ZumTorVor(Fahrzeug f, int zufahrt, int ziel)
    {
        Torplatz? beste = null;
        long bestens = long.MaxValue;
        foreach (var t in _plan.Tore)
        {
            if (t.Abriss || !_plan.Netz.Erreichbar(zufahrt, t.Spur) || !_plan.Netz.Erreichbar(t.Spur, ziel)) continue;
            long kosten = (long)_plan.Netz.Weg(zufahrt, t.Spur) + _plan.Netz.Weg(t.Spur, ziel);
            foreach (var g in Verkehr.Fahrzeuge) if (g != f && g._tor == t.Werk && g.Aufgabe is Aufgabe.ZumTor or Aufgabe.AmTor) kosten += _v.TorMs;
            if (kosten >= bestens) continue;
            bestens = kosten;
            beste = t;
        }
        f._tempo = Math.Min(_v.Arten[f._art].Tempo, _plan.Netz.Spuren[zufahrt].Tempo) / 2;
        f._aufgabe = (int)Aufgabe.ZumTor;
        f._tor = beste!.Value.Werk;
        Verkehr.Schicke(f, beste.Value.Spur, beste.Value.Halt);
    }

    /// <summary>Zu seinem Lager führt kein Weg mehr. Er fährt leer zurück, und ein anderer kommt, sobald es wieder geht.</summary>
    private void SchickeHeim(Fahrzeug f)
    {
        int ausfahrt = _plan.Ausfahrten[f._id % _plan.Ausfahrten.Length];
        if (FindeContainer(f._bestellt) is { } c) (c._lkw, ausfahrt) = (0, c._ausfahrt);
        (f._bestellt, f._nutzlast) = (0, 0);
        VonDerKarte(f, ausfahrt);
    }

    private int[] Haltebuchten(int lager) => lager < _plan.Bloecke.Length ? _plan.Bloecke[lager].Haltebuchten : _plan.Halden[lager - _plan.Bloecke.Length].Haltebuchten;

    /// <summary>Kommt man von dieser Zufahrt durch dieses Tor zu diesem Lager?</summary>
    private bool Fuehrt(int zufahrt, Torplatz t, int lager) => !t.Abriss && _plan.Netz.Erreichbar(zufahrt, t.Spur) && _plan.Netz.Erreichbar(t.Spur, Haltebuchten(lager)[0]);

    /// <summary>Schickt ein beladenes Fahrzeug von der Karte. Führt zur gewünschten Ausfahrt kein Weg mehr, nimmt es die nächste.</summary>
    private void VonDerKarte(Fahrzeug f, int wunsch)
    {
        int ziel = wunsch, kurz = Verkehr.Fahrzeit(f, wunsch);
        if (kurz >= Netz.AbrissKosten)
            foreach (int a in _plan.Ausfahrten) if (Verkehr.Fahrzeit(f, a) is var weit && weit < kurz) (ziel, kurz) = (a, weit);
        f._aufgabe = (int)Aufgabe.ZumRand;
        Verkehr.Schicke(f, ziel, _plan.Netz.Spuren[ziel].Laenge);
    }

    /// <summary>Nummer des Containers, den dieses Fahrzeug aus dem Lager holen soll, sonst 0. Ein Kipper holt keinen.</summary>
    public static int Bestellt(Fahrzeug f) => f.Aufgabe is Aufgabe.ZumTor or Aufgabe.AmTor or Aufgabe.Holen || (f.Aufgabe == Aufgabe.Umlagern && f._container == 0) ? f._bestellt : 0;

    internal void Zustand(Ablage a)
    {
        a.Bereich("Lager");
        a.Wert(ref _letzterContainer);
        a.Wert(ref _angekommen);
        a.Wert(ref _ausgeliefert);
        a.Wert(ref _regel);
        a.Liste(_container, static () => new Container(), static (c, x) => c.Zustand(x));
        foreach (var b in _stapel) a.Reihe(b);
        a.Reihe(_angekuendigt);

        a.Bereich("Schüttgut");
        HaldenZustand(a);

        a.Bereich("Schiffe");
        _zufall.Zustand(a);
        foreach (var w in _wetter) if (w != _zufall) w.Zustand(a);
        a.Reihe(_fahrten);
        a.Reihe(_naechstes);
        a.Wert(ref _abgefertigt);
        a.Liste(_schiffe, static () => new Schiff(), static (s, x) => s.Zustand(x));

        a.Bereich("Geräte");
        foreach (var k in _krane) k.Zustand(a);
        foreach (var s in _stapler) s.Zustand(a);

        Verkehr.Zustand(a);
        if (a.Laedt) Ueberblicke();
    }
}
