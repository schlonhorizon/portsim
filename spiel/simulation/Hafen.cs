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

    private readonly Hafenplan _plan;
    private readonly Zufall _zufall;
    private readonly List<Container> _container = new();  // nach Nummer sortiert
    private readonly List<Schiff> _schiffe = new();
    private readonly List<Stapler> _stapler = new();
    private readonly List<Kran> _krane = new();
    private readonly int[][] _stapel;                     // je Block: [Bucht, Reihe, Lage] = Nummer des Containers, 0 ist frei
    private readonly int[] _angekuendigt;                 // je Block: Container, die unterwegs dorthin sind
    private int _letztesSchiff, _letzterContainer, _regel;
    private long _naechstesSchiff, _angekommen, _ausgeliefert, _abgefertigt;

    public Hafen(Hafenplan plan)
    {
        _plan = plan;
        _zufall = new Zufall(plan.Startwert);
        _regel = (int)plan.Regel;
        Verkehr = new Verkehr(plan.Netz, plan.Arten);
        _stapel = new int[plan.Bloecke.Length][];
        _angekuendigt = new int[plan.Bloecke.Length];
        for (int b = 0; b < _stapel.Length; b++)
        {
            _stapel[b] = new int[plan.Bloecke[b].Plaetze];
        }
        foreach (var (block, x) in plan.Stapler)
        {
            var s = new Stapler { _nr = _stapler.Count, _block = block, _x = x, _seite = 0, _grund = (int)Grund.KeineArbeit };
            Schrumpfe(s);
            _stapler.Add(s);
        }
        for (int i = 0; i < plan.Krane.Length; i++) _krane.Add(new Kran { _nr = i, _grund = (int)Grund.AufSchiff });
        for (int i = 0; i < plan.Zugmaschinen; i++)
        {
            int platz = plan.Abstellplaetze[i];
            var z = Verkehr.Setze(Hafenplan.Zugmaschine, platz, plan.Netz.Spuren[platz].Neben!.Halt) ?? throw new InvalidOperationException("Kein Platz für die Zugmaschinen");
            z._aufgabe = (int)Aufgabe.Abstellen;
        }
        // Das Lager ist zu Beginn schon gefüllt, nach derselben Regel wie später
        for (int i = 0; i < plan.Bestand; i++)
        {
            long termin = _zufall.Zwischen(1_800_000, plan.AbholungBisMs - 4 * 3_600_000) / Uhr.TaktMs;
            var c = Neu(0, termin);
            int block = BesterBlock(c, 0, out _);
            if (block < 0) throw new InvalidOperationException("Der Bestand passt nicht ins Lager");
            var (bucht, reihe) = FreierPlatz(block, plan.Bloecke[block].BuchtX(plan.Bloecke[block].Buchten - 1), -1, c, 0);
            int lage = Hoehe(block, bucht, reihe);
            _stapel[block][Index(block, bucht, reihe, lage)] = c._id;
            c.Stelle(Ort.Lager, block, bucht, reihe, lage);
            c.Erreiche(Station.ImLager, 0);
            _angekommen++;
        }
    }

    private Container Neu(int schiff, long termin)
    {
        var c = new Container
        {
            _id = ++_letzterContainer, _farbe = _zufall.Unter(8), _gewicht = _zufall.Zwischen(4_000, 28_000), _schiff = schiff,
            _termin = termin, _abholung = termin + _zufall.Zwischen(-_plan.AbweichungMs, _plan.AbweichungMs) / Uhr.TaktMs, _ausfahrt = _plan.Ausfahrten[_zufall.Unter(_plan.Ausfahrten.Length)],
        };
        _container.Add(c);
        return c;
    }

    public Hafenplan Plan => _plan;
    public Verkehr Verkehr { get; }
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
    /// <summary>Takt, an dem das nächste Schiff auf die Karte kommt.</summary>
    public long NaechstesSchiff => _naechstesSchiff;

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

    public string Schiffsname(int id) => _plan.Schiffsnamen[(id - 1) % _plan.Schiffsnamen.Length];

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
        Verkehr.Schicke(z, _plan.Krane[kran].Spur);
    }

    internal void Schritt(long takt)
    {
        FuehreSchiffe(takt);
        foreach (var k in _krane) FuehreKran(k, takt);
        FuehreFahrzeuge(takt);
        TeileStaplerEin(takt);
        foreach (var s in _stapler) FuehreStapler(s, takt);
        Verkehr.Schritt(takt);
    }

    // ---------------------------------------------------------------- Schiffe

    private const int Schiffsabstand = 200_000;

    private void FuehreSchiffe(long takt)
    {
        // Gibt es draußen keinen Platz mehr, kommt das nächste später
        if (takt >= _naechstesSchiff && (_schiffe.Count == 0 || _schiffe[^1].Phase != Schiffsphase.Einlauf || _schiffe[^1]._s > 2 * Schiffsabstand)) NeuesSchiff(takt);
        Schiff? davor = null; // das vorige, das noch einläuft
        foreach (var s in _schiffe)
        {
            s._ms += Uhr.TaktMs;
            switch (s.Phase)
            {
                case Schiffsphase.Einlauf:
                    Laufe(s, davor);
                    davor = s;
                    break;
                case Schiffsphase.Heran:
                    if (s._ms >= SeitwaertsMs) Phase(s, Schiffsphase.Festmachen);
                    break;
                case Schiffsphase.Festmachen:
                    if (s._ms >= LeinenMs) Phase(s, Schiffsphase.Loeschen);
                    break;
                case Schiffsphase.Loeschen:
                    if (s._ladung.Count == 0 && _krane[s._platz].Phase is Kranphase.Bereit) Phase(s, Schiffsphase.Losmachen);
                    break;
                case Schiffsphase.Losmachen:
                    if (s._ms < LeinenMs) break;
                    s._wartetAuf = ImFahrwasser(s);
                    s._grund = (int)(s._wartetAuf != 0 ? Grund.FahrwasserBesetzt : Grund.Keiner);
                    if (s._wartetAuf == 0) Phase(s, Schiffsphase.Ablegen);
                    break;
                case Schiffsphase.Ablegen:
                    if (s._ms < SeitwaertsMs) break;
                    s._s = 0;
                    _abgefertigt++;
                    Phase(s, Schiffsphase.Auslauf);
                    break;
                case Schiffsphase.Auslauf:
                    Fahre(s, _plan.Krane[s._platz].Auslauf.Laenge + 1_000_000, 0);
                    break;
            }
        }
        for (int i = _schiffe.Count - 1; i >= 0; i--)
            if (_schiffe[i].Phase == Schiffsphase.Auslauf && _schiffe[i]._s >= _plan.Krane[_schiffe[i]._platz].Auslauf.Laenge) _schiffe.RemoveAt(i);
    }

    /// <summary>Bis zum Warteplatz darf jedes Schiff. Weiter nur mit freiem Liegeplatz und wenn vor dem Kai gerade niemand manövriert.</summary>
    private void Laufe(Schiff s, Schiff? davor)
    {
        int bis = _plan.Warteplatz;
        s._grund = s._wartetAuf = 0;
        if (s._platz < 0 && (davor == null || davor._platz >= 0)) s._platz = FreierLiegeplatz();
        if (s._s > _plan.Warteplatz) bis = _plan.Krane[s._platz].Einlauf.Laenge;
        else if (s._platz < 0) s._grund = (int)Grund.LiegeplatzBesetzt;
        else if ((s._wartetAuf = ImFahrwasser(s)) != 0) s._grund = (int)Grund.FahrwasserBesetzt;
        else bis = _plan.Krane[s._platz].Einlauf.Laenge;
        if (davor != null && davor._s - Schiffsabstand < bis)
        {
            bis = Math.Max(s._s, davor._s - Schiffsabstand);
            s._grund = (int)Grund.Vordermann;
            s._wartetAuf = davor._id;
        }
        Fahre(s, bis, _plan.LangsamAb);
        if (s._s > _plan.Warteplatz && s._s >= _plan.Krane[s._platz].Einlauf.Laenge - 200)
        {
            s._tempo = 0;
            Phase(s, Schiffsphase.Heran);
        }
    }

    private int FreierLiegeplatz()
    {
        for (int p = 0; p < _krane.Count; p++)
        {
            bool frei = true;
            foreach (var s in _schiffe) if (s._platz == p && s.Phase != Schiffsphase.Auslauf) frei = false;
            if (frei) return p;
        }
        return -1;
    }

    /// <summary>Nummer eines anderen Schiffs, das gerade zwischen Warteplatz und Kai fährt, sonst 0.</summary>
    private int ImFahrwasser(Schiff ich)
    {
        foreach (var s in _schiffe)
        {
            if (s == ich) continue;
            if (s.Phase is Schiffsphase.Heran or Schiffsphase.Ablegen || (s.Phase == Schiffsphase.Einlauf && s._s > _plan.Warteplatz) || (s.Phase == Schiffsphase.Auslauf && s._s < Schiffsabstand)) return s._id;
        }
        return 0;
    }

    /// <summary>So lange dauert es quer zwischen Fahrlinie und Kai.</summary>
    public int SeitwaertsMs => (int)(Math.Abs(_plan.Krane[0].Liegeplatz.Y - _plan.Krane[0].Auslauf.Ort(0).Y) * 1000L / SchiffSeitlich);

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
        if (langsamAb == 0) grenze = s._s < 500_000 ? SchiffLangsam : SchiffTempo;
        long halt = Karte.Wurzel(2 * SchiffBremse * zumHalt);
        long v = Math.Min(Math.Min(s._tempo + SchiffBremse / 2, SchiffTempo), Math.Min(grenze, Math.Max(halt, zumHalt > 200 ? 100 : 0)));
        s._tempo = (int)v;
        s._s = (int)Math.Min(s._s + v / 2, bis);
    }

    private void NeuesSchiff(long takt)
    {
        var s = new Schiff { _id = ++_letztesSchiff, _tempo = SchiffTempo };
        s._name = (s._id - 1) % _plan.Schiffsnamen.Length;
        if (s._id == 1) s._s = _plan.Warteplatz + 100_000; // Das erste ist beim Start schon fast da
        int plaetze = _plan.SchiffBuchten * _plan.SchiffReihen;
        int anzahl = Math.Min(_zufall.Zwischen(_plan.ContainerVon, _plan.ContainerBis), plaetze * _plan.SchiffLagen);
        for (int n = 0; n < anzahl; n++)
        {
            int platz = n % plaetze;
            var c = Neu(s._id, takt + _zufall.Zwischen(_plan.AbholungVonMs, _plan.AbholungBisMs) / Uhr.TaktMs);
            c.Stelle(Ort.Schiff, s._id, platz % _plan.SchiffBuchten, platz / _plan.SchiffBuchten, n / plaetze);
            c.Erreiche(Station.AnBord, takt);
        }
        // Bucht für Bucht, darin die obersten zuerst. Gelöscht wird vom Ende der Liste.
        for (int b = _plan.SchiffBuchten - 1; b >= 0; b--)
            for (int l = 0; l < _plan.SchiffLagen; l++)
                foreach (var c in _container)
                    if (c.Ort == Ort.Schiff && c._halter == s._id && c._bucht == b && c._lage == l) s._ladung.Add(c._id);
        _angekommen += anzahl;
        _schiffe.Add(s);
        _naechstesSchiff = takt + (_plan.FahrplanMs + _zufall.Zwischen(-_plan.StreuungMs, _plan.StreuungMs)) / Uhr.TaktMs;
    }

    /// <summary>Unterkante eines Containers auf dem Schiff über Wasser.</summary>
    public static int SchiffLageHoehe(int lage) => SchiffBoden + lage * Portsim.Simulation.Container.Hoehe;

    // ------------------------------------------------------------------- Kran

    private void FuehreKran(Kran k, long takt)
    {
        Schiff? schiff = null;
        foreach (var s in _schiffe) if (s.Phase == Schiffsphase.Loeschen && s._platz == k._nr) schiff = s;
        if (schiff != null || k.Phase != Kranphase.Bereit)
        {
            if (k.Phase is Kranphase.Bereit or Kranphase.UeberFahrzeug) k._warten++; else k._arbeit++;
        }
        k._ms += Uhr.TaktMs;
        if (k._ms < k._dauer) return;
        switch (k.Phase)
        {
            case Kranphase.Bereit:
                k._ms = k._dauer = 0;
                if (schiff == null) { k._grund = (int)Grund.AufSchiff; return; }
                if (schiff._ladung.Count == 0) { k._grund = (int)Grund.KeineArbeit; return; }
                if (BesterBlock(FindeContainer(schiff._ladung[^1])!, takt, out var warum) < 0) { k._grund = (int)warum; return; }
                k._grund = 0;
                NimmVor(k, FindeContainer(schiff._ladung[^1])!);
                Weiter(k, Kranphase.ZumSchiff, Schwenk(k._bucht));
                break;
            case Kranphase.ZumSchiff:
                Weiter(k, Kranphase.SenkenSchiff, Hub(SchiffLageHoehe(k._lage), SenkenLeer));
                break;
            case Kranphase.SenkenSchiff:
                Weiter(k, Kranphase.Greifen, GreifenMs);
                break;
            case Kranphase.Greifen:
                var c = FindeContainer(schiff!._ladung[^1])!;
                int block = BesterBlock(c, takt, out var voll);
                if (block < 0) { k._grund = (int)voll; k._ms = k._dauer; k._arbeit--; k._warten++; return; }
                k._grund = 0;
                schiff._ladung.RemoveAt(schiff._ladung.Count - 1);
                _angekuendigt[block]++;
                k._container = c._id;
                c.Stelle(Ort.Kran, block); // der Halter merkt sich, für welchen Block er bestimmt ist
                c.Erreiche(Station.AmHaken, takt);
                Weiter(k, Kranphase.HebenSchiff, Hub(SchiffLageHoehe(k._lage), HebenVoll));
                break;
            case Kranphase.HebenSchiff:
                Weiter(k, Kranphase.ZumLand, Schwenk(k._bucht));
                break;
            case Kranphase.ZumLand:
            case Kranphase.UeberFahrzeug:
                var z = AmKran(k);
                if (z == null)
                {
                    Weiter(k, Kranphase.UeberFahrzeug, 0);
                    k._grund = (int)Grund.AufZugmaschine;
                    k._ms = 0;
                    return;
                }
                k._grund = 0;
                k._fahrzeug = z._id;
                Weiter(k, Kranphase.SenkenLand, Hub(Kaihoehe + Ladehoehe, HebenVoll));
                break;
            case Kranphase.SenkenLand:
                Weiter(k, Kranphase.Loesen, LoesenMs);
                break;
            case Kranphase.Loesen:
                var f = Verkehr.Finde(k._fahrzeug)!;
                var d = FindeContainer(k._container)!;
                f._container = d._id;
                f._block = d._halter;
                d.Stelle(Ort.Fahrzeug, f._id);
                d.Erreiche(Station.AufZugmaschine, takt);
                k._container = 0;
                Weiter(k, Kranphase.HebenLand, Hub(Kaihoehe + Ladehoehe, SenkenLeer));
                break;
            case Kranphase.HebenLand:
                // Der Haken ist oben, erst jetzt darf das Fahrzeug los
                var g = Verkehr.Finde(k._fahrzeug)!;
                k._fahrzeug = 0;
                g._aufgabe = (int)Aufgabe.ZumLager;
                var ziel = _plan.Bloecke[g._block];
                int wunsch = ziel.BuchtX(Math.Max(0, FreierPlatz(g._block, ziel.BuchtX(ziel.Buchten / 2), -1, FindeContainer(g._container)!, takt).Bucht));
                Verkehr.Schicke(g, FreierHalt(_plan.Haltebuchten[g._block], wunsch));
                if (schiff != null && schiff._ladung.Count > 0 && BesterBlock(FindeContainer(schiff._ladung[^1])!, takt, out _) >= 0)
                {
                    NimmVor(k, FindeContainer(schiff._ladung[^1])!);
                    Weiter(k, Kranphase.ZumSchiff, Schwenk(k._bucht));
                }
                else Weiter(k, Kranphase.Bereit, 0);
                break;
        }
    }

    private static void NimmVor(Kran k, Container c) => (k._bucht, k._reihe, k._lage) = (c._bucht, c._reihe, c._lage);

    private static void Weiter(Kran k, Kranphase p, int dauer)
    {
        if (k.Phase != p) k._ms = Math.Max(0, k._ms - k._dauer); // der angebrochene Takt geht nicht verloren
        k._phase = (int)p;
        k._dauer = dauer;
    }

    private static int Hub(int hoehe, int tempo) => (int)((Hakenhoehe - hoehe - Portsim.Simulation.Container.Hoehe) * 1000L / tempo) + 2_000;

    private int Schwenk(int bucht) => SchwenkenMs + Math.Abs(_plan.SchiffErsteBucht + bucht * _plan.SchiffBuchtabstand) * 150 / 1000;

    private Fahrzeug? AmKran(Kran k)
    {
        foreach (var f in Verkehr.Fahrzeuge)
            if (f.Aufgabe == Aufgabe.ZumKran && f._kran == k._nr && f._container == 0 && Verkehr.Angekommen(f)) return f;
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
    /// Der Block für einen neuen Container, oder -1, wenn überall nur noch die Reserve zum Umstapeln oder keine Haltebucht frei ist.
    /// Einfach: der leerste. Klug: der mit dem besten Platz, solange dort nicht schon viele anstehen.
    /// </summary>
    private int BesterBlock(Container c, long takt, out Grund warum)
    {
        warum = Grund.LagerVoll;
        int beste = -1;
        long bestens = long.MaxValue;
        for (int b = 0; b < _plan.Bloecke.Length; b++)
        {
            int frei = Frei(b);
            if (frei <= _plan.Reserve) continue;
            if (Unterwegs(b) >= _plan.Haltebuchten[b].Length - _plan.LkwJeBlock) { warum = Grund.KeinHalteplatz; continue; }
            long kosten = -frei;
            if (Regel == Stapelregel.Klug)
            {
                var block = _plan.Bloecke[b];
                int x = block.BuchtX(block.Buchten / 2);
                var (bucht, reihe) = FreierPlatz(b, x, -1, c, takt);
                kosten = Platzkosten(b, bucht, reihe, x, c, takt) + _angekuendigt[b] * Schlange;
                foreach (var f in Verkehr.Fahrzeuge) if (f.Aufgabe == Aufgabe.Holen && f._block == b) kosten += Schlange;
            }
            if (kosten >= bestens) continue;
            bestens = kosten;
            beste = b;
        }
        return beste;
    }

    /// <summary>Container am Haken oder auf Zugmaschinen, die in diesem Block noch eine Haltebucht brauchen.</summary>
    private int Unterwegs(int block)
    {
        int n = 0;
        foreach (var k in _krane) if (k._container != 0 && FindeContainer(k._container)!._halter == block) n++;
        foreach (var f in Verkehr.Fahrzeuge) if (f._art == Hafenplan.Zugmaschine && f._container != 0 && f._block == block) n++;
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
    private const int Umstapeln = 900, Unsicher = 20, Leerplatz = 400, Schlange = 10;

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

    /// <summary>Container, die der Kran noch an Land bringen muss, sobald oder während sein Schiff liegt.</summary>
    private int Rest(int kran)
    {
        int n = _krane[kran]._container != 0 ? 1 : 0;
        foreach (var s in _schiffe) if (s._platz == kran && s.Phase is Schiffsphase.Heran or Schiffsphase.Festmachen or Schiffsphase.Loeschen) n += s._ladung.Count;
        return n;
    }

    private int Zugeteilt(int kran, Fahrzeug ohne)
    {
        int n = 0;
        foreach (var f in Verkehr.Fahrzeuge) if (f != ohne && f.Aufgabe == Aufgabe.ZumKran && f._kran == kran) n++;
        return n;
    }

    /// <summary>Der Kran, der noch eine Zugmaschine brauchen kann, oder -1. Unter dem Kran steht eine, dahinter wartet höchstens die nächste.</summary>
    private int WaehleKran(Fahrzeug z)
    {
        int beste = -1;
        long bestens = long.MaxValue;
        for (int k = 0; k < _krane.Count; k++)
        {
            var spur = _plan.Netz.Spuren[_plan.Krane[k].Spur];
            int da = Zugeteilt(k, z);
            if (da >= Math.Min(Rest(k), spur.Neben!.Plaetze)) continue;
            long kosten = da * 100_000_000L + Verkehr.Fahrzeit(z, spur.Id);
            if (kosten >= bestens) continue;
            bestens = kosten;
            beste = k;
        }
        return beste;
    }

    /// <summary>Eine leere Zugmaschine fährt zum Kran, wenn dort eine fehlt, sonst auf einen freien Abstellplatz.</summary>
    private void NaechstesZiel(Fahrzeug z)
    {
        z._stapler = -1;
        int k = WaehleKran(z);
#if PROBE_ABSTELLEN
        if (k < 0) k = 0; // absichtlicher Fehler: Sie warten wieder unter dem Kran, auch ohne Schiff
#endif
        if (k >= 0) { ZumKran(z, k); return; }
        z._aufgabe = (int)Aufgabe.Abstellen;
        Verkehr.Schicke(z, FreierHalt(_plan.Abstellplaetze, _plan.Bloecke[0].ErsteBuchtX));
    }

    /// <summary>Braucht ein Kran Nachschub, kommt vom Abstellplatz, wer dort am längsten steht. Sonst dreht um, wer erst auf dem Weg dorthin ist.</summary>
    private void RufeAb()
    {
        Fahrzeug? wer = null;
        long bestens = long.MaxValue;
        foreach (var f in Verkehr.Fahrzeuge)
        {
            if (f.Aufgabe != Aufgabe.Abstellen) continue;
            long rang = Verkehr.Angekommen(f) ? f._seit : long.MaxValue / 2 + Verkehr.Fahrzeit(f, f._ziel);
            if (rang >= bestens) continue;
            bestens = rang;
            wer = f;
        }
        if (wer != null && WaehleKran(wer) is >= 0 and var k) ZumKran(wer, k);
    }

    /// <summary>Unter diesen Nebenspuren die nächste zu x, die noch niemandem versprochen ist. Steht dort noch jemand, dann nur zur Not. -1 heißt: alle vergeben.</summary>
    private int FreierHalt(int[] auswahl, int x)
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
            long kosten = Math.Abs((long)HaltX(nr) - x) + (besetzt ? 1_000_000 : 0);
            if (kosten >= bestens) continue;
            bestens = kosten;
            beste = nr;
        }
        return beste;
    }

    /// <summary>X der Containermitte auf dem vordersten Halt einer Nebenspur.</summary>
    private int HaltX(int nebenspur)
    {
        var s = _plan.Netz.Spuren[nebenspur];
        return s.Linie.Ort(s.Neben!.Halt - _plan.Arten[Hafenplan.Lkw].Mitte).X;
    }

    // -------------------------------------------------------------- Fahrzeuge

    private void FuehreFahrzeuge(long takt)
    {
        if (takt % 10 == 0) BestelleLkw(takt);
        if (takt % 4 == 0) RufeAb();
        for (int i = Verkehr.Fahrzeuge.Count - 1; i >= 0; i--)
        {
            var f = Verkehr.Fahrzeuge[i];
            if (!Verkehr.Angekommen(f)) continue;
            switch (f.Aufgabe)
            {
                case Aufgabe.ZumKran:
                    f._grund = (int)(_krane[f._kran].Phase != Kranphase.Bereit ? Grund.AufKran : _krane[f._kran].Grund is Grund.LagerVoll or Grund.KeinHalteplatz ? Grund.AufKran : Grund.AufSchiff);
                    break;
                case Aufgabe.ZumTor:
                    f._aufgabe = (int)Aufgabe.AmTor;
                    f._seit = takt;
                    f._grund = (int)Grund.Abfertigung;
                    break;
                case Aufgabe.AmTor:
                    f._grund = (int)Grund.Abfertigung;
                    if ((takt - f._seit) * Uhr.TaktMs < _plan.TorMs) break;
#if PROBE_GRUND
                    f._grund = 0; // absichtlicher Fehler: Er wartet, sagt aber nicht warum
#else
                    f._grund = (int)Grund.AufEinlass;
#endif
                    var c = FindeContainer(f._bestellt)!;
                    if (c.Ort != Ort.Lager) break; // wird gerade umgestapelt
                    int drin = 0;
                    foreach (var g in Verkehr.Fahrzeuge) if (g.Aufgabe == Aufgabe.Holen && g._block == c._halter) drin++;
                    if (drin >= _plan.LkwJeBlock) break;
                    int platz = FreierHalt(_plan.Haltebuchten[c._halter], _plan.Bloecke[c._halter].BuchtX(c._bucht));
                    if (platz < 0) break;
                    f._block = c._halter;
                    f._aufgabe = (int)Aufgabe.Holen;
                    Verkehr.Schicke(f, platz);
                    break;
                case Aufgabe.Abstellen:
                    f._grund = (int)Grund.KeineArbeit;
                    break;
                case Aufgabe.ZumLager:
                case Aufgabe.Holen:
                    f._grund = (int)Grund.AufStapler;
                    break;
                case Aufgabe.ZumRand:
                    var raus = FindeContainer(f._container)!;
                    raus.Erreiche(Station.Weg, takt);
                    _container.Remove(raus);
                    _ausgeliefert++;
                    Verkehr.Entferne(f);
                    break;
            }
        }
    }

    /// <summary>Ist ein Container fällig, kommt am Kartenrand ein leerer Lkw auf die Straße.</summary>
    private void BestelleLkw(long takt)
    {
        Container? faellig = null;
        foreach (var c in _container)
            if (c._lkw == 0 && c._abholung <= takt && c.Ort == Ort.Lager && (faellig == null || c._abholung < faellig._abholung)) faellig = c;
        if (faellig == null) return;
        int zufahrt = _plan.Zufahrten[faellig._id % _plan.Zufahrten.Length];
        if (Verkehr.Setze(Hafenplan.Lkw, zufahrt, _plan.Arten[Hafenplan.Lkw].Laenge) is not { } f) return; // Zufahrt gerade belegt
        f._tempo = Math.Min(_plan.Arten[f._art].Tempo, _plan.Netz.Spuren[zufahrt].Tempo) / 2;
        f._bestellt = faellig._id;
        f._aufgabe = (int)Aufgabe.ZumTor;
        faellig._lkw = f._id;
        Verkehr.Schicke(f, _plan.TorSpur, _plan.TorHalt);
    }

    /// <summary>Nummer des Containers, den dieser Lkw holen soll, sonst 0.</summary>
    public static int Bestellt(Fahrzeug f) => f.Aufgabe is Aufgabe.ZumTor or Aufgabe.AmTor or Aufgabe.Holen ? f._bestellt : 0;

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

        a.Bereich("Schiffe");
        _zufall.Zustand(a);
        a.Wert(ref _letztesSchiff);
        a.Wert(ref _naechstesSchiff);
        a.Wert(ref _abgefertigt);
        a.Liste(_schiffe, static () => new Schiff(), static (s, x) => s.Zustand(x));

        a.Bereich("Geräte");
        foreach (var k in _krane) k.Zustand(a);
        foreach (var s in _stapler) s.Zustand(a);

        Verkehr.Zustand(a);
    }
}
