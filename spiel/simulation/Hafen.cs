using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>
/// Der Betrieb: Schiffe, Kran, Stapler, Lager und die Aufträge der Fahrzeuge.
/// Ein Container wechselt nur über <see cref="Container.Stelle"/> den Ort und verlässt die Karte nur auf einem Lkw.
/// </summary>
public sealed class Hafen
{
    // Kran: Höhen über Wasser in mm, Tempo in mm/s, Dauern in ms
    public const int Hakenhoehe = 22_000, Kaihoehe = 4_000, Ladehoehe = 1_300, SchiffBoden = 2_600;
    private const int SenkenLeer = 1_200, HebenVoll = 900, GreifenMs = 8_000, LoesenMs = 8_000, SchwenkenMs = 24_000;
    // Schiff
    private const int SchiffTempo = 3_600, SchiffLangsam = 2_000, SchiffBremse = 30, SchiffSeitlich = 300, LeinenMs = 240_000;
    // Reach Stacker
    private const int BogenMs = 5_500, StaplerLeer = 6_900, StaplerVoll = 5_500, StaplerAnzug = 600, StaplerGriffMs = 12_000, StaplerLageMs = 2_000;

    private readonly Hafenplan _plan;
    private readonly Zufall _zufall = new(20261229);
    private readonly List<Container> _container = new();  // nach Nummer sortiert
    private readonly List<Schiff> _schiffe = new();
    private readonly List<Stapler> _stapler = new();
    private readonly int[][] _stapel;                     // je Block: [Bucht, Reihe, Lage] = Nummer des Containers, 0 ist frei
    private readonly int[] _angekuendigt;                 // je Block: Container, die unterwegs dorthin sind
    private int _letztesSchiff, _letzterContainer;
    private long _naechstesSchiff, _angekommen, _ausgeliefert, _abgefertigt;

    public Hafen(Hafenplan plan)
    {
        _plan = plan;
        Verkehr = new Verkehr(plan.Netz, plan.Arten);
        _stapel = new int[plan.Bloecke.Length][];
        _angekuendigt = new int[plan.Bloecke.Length];
        for (int b = 0; b < _stapel.Length; b++)
        {
            _stapel[b] = new int[plan.Bloecke[b].Plaetze];
            _stapler.Add(new Stapler { _block = b, _x = plan.Bloecke[b].BuchtX(plan.Bloecke[b].Buchten - 1), _seite = 1, _grund = (int)Grund.KeineArbeit });
        }
        for (int i = 0; i < plan.Zugmaschinen; i++)
        {
            var z = Verkehr.Setze(Hafenplan.Zugmaschine, plan.KranSpur, Kranhalt - i * (plan.Arten[0].Laenge + Verkehr.Luecke)) ?? throw new InvalidOperationException("Kein Platz für die Zugmaschinen");
            z._aufgabe = (int)Aufgabe.ZumKran;
            Verkehr.Schicke(z, plan.KranSpur, Kranhalt);
        }
    }

    public Hafenplan Plan => _plan;
    public Verkehr Verkehr { get; }
    public Kran Kran { get; } = new();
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

    private int HaltBei(int spur, int x, int art)
    {
        var l = _plan.Netz.Spuren[spur].Linie;
        return Math.Abs(x - l.Ort(0).X) + _plan.Arten[art].Mitte;
    }

    private int Kranhalt => HaltBei(_plan.KranSpur, _plan.KranUebergabe.X, Hafenplan.Zugmaschine);

    internal void Schritt(long takt)
    {
        FuehreSchiffe(takt);
        FuehreKran(takt);
        FuehreFahrzeuge(takt);
        foreach (var s in _stapler) FuehreStapler(s, takt);
        Verkehr.Schritt(takt);
    }

    // ---------------------------------------------------------------- Schiffe

    private void FuehreSchiffe(long takt)
    {
        bool einlaufFrei = true, platzFrei = true;
        foreach (var s in _schiffe)
        {
            if (s.Phase == Schiffsphase.Einlauf) einlaufFrei = false;
            else if (s.Phase != Schiffsphase.Auslauf) platzFrei = false;
        }
        if (takt >= _naechstesSchiff && einlaufFrei) NeuesSchiff(takt);
        for (int i = _schiffe.Count - 1; i >= 0; i--)
        {
            var s = _schiffe[i];
            s._ms += Uhr.TaktMs;
            switch (s.Phase)
            {
                case Schiffsphase.Einlauf:
                    // Ohne freien Liegeplatz geht es nur bis zum Warteplatz
                    int bis = platzFrei || s._s > _plan.Warteplatz ? _plan.Einlauf.Laenge : _plan.Warteplatz;
                    s._grund = (int)(platzFrei ? Grund.Keiner : Grund.LiegeplatzBesetzt);
                    Fahre(s, bis, _plan.LangsamAb);
                    if (s._s >= _plan.Einlauf.Laenge - 200) { s._tempo = 0; Phase(s, Schiffsphase.Heran); }
                    break;
                case Schiffsphase.Heran:
                    if (s._ms >= SeitwaertsMs) Phase(s, Schiffsphase.Festmachen);
                    break;
                case Schiffsphase.Festmachen:
                    if (s._ms >= LeinenMs) Phase(s, Schiffsphase.Loeschen);
                    break;
                case Schiffsphase.Loeschen:
                    if (s._ladung.Count == 0 && Kran.Phase is Kranphase.Bereit) Phase(s, Schiffsphase.Losmachen);
                    break;
                case Schiffsphase.Losmachen:
                    if (s._ms >= LeinenMs) Phase(s, Schiffsphase.Ablegen);
                    break;
                case Schiffsphase.Ablegen:
                    if (s._ms < SeitwaertsMs) break;
                    s._s = 0;
                    _abgefertigt++;
                    Phase(s, Schiffsphase.Auslauf);
                    break;
                case Schiffsphase.Auslauf:
                    Fahre(s, _plan.Auslauf.Laenge + 1_000_000, 0);
                    if (s._s >= _plan.Auslauf.Laenge) _schiffe.RemoveAt(i);
                    break;
            }
        }
    }

    /// <summary>So lange dauert es quer zwischen Fahrlinie und Kai.</summary>
    public int SeitwaertsMs => (int)(Math.Abs(_plan.Liegeplatz.Y - _plan.Einlauf.Ort(_plan.Einlauf.Laenge).Y) * 1000L / SchiffSeitlich);

    private static void Phase(Schiff s, Schiffsphase p)
    {
        s._phase = (int)p;
        s._ms = 0;
        s._grund = 0;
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
            var c = new Container
            {
                _id = ++_letzterContainer, _farbe = _zufall.Unter(8), _gewicht = _zufall.Zwischen(4_000, 28_000), _schiff = s._id,
                _lagerMs = _zufall.Zwischen(_plan.LagerVonMs, _plan.LagerBisMs), _ausfahrt = _plan.Ausfahrten[_zufall.Unter(_plan.Ausfahrten.Length)],
            };
            c.Stelle(Ort.Schiff, s._id, platz % _plan.SchiffBuchten, platz / _plan.SchiffBuchten, n / plaetze);
            c.Erreiche(Station.AnBord, takt);
            _container.Add(c);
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

    private void FuehreKran(long takt)
    {
        var k = Kran;
        Schiff? schiff = null;
        foreach (var s in _schiffe) if (s.Phase == Schiffsphase.Loeschen) schiff = s;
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
                if (BesterBlock() < 0) { k._grund = (int)Grund.LagerVoll; return; }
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
                int block = BesterBlock();
                if (block < 0) { k._grund = (int)Grund.LagerVoll; k._ms = k._dauer; k._arbeit--; k._warten++; return; }
                k._grund = 0;
                var c = FindeContainer(schiff!._ladung[^1])!;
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
                var z = AmKran();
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
                Verkehr.Schicke(g, ziel.Spur, HaltBei(ziel.Spur, ziel.BuchtX(FreierPlatz(g._block, ziel.BuchtX(ziel.Buchten - 1), -1).Bucht), g._art));
                if (schiff != null && schiff._ladung.Count > 0 && BesterBlock() >= 0)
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

    private Fahrzeug? AmKran()
    {
        foreach (var f in Verkehr.Fahrzeuge)
            if (f.Aufgabe == Aufgabe.ZumKran && f._container == 0 && Verkehr.Angekommen(f)) return f;
        return null;
    }

    // ------------------------------------------------------------------ Lager

    /// <summary>Freie Plätze, die sich auch wirklich erreichen lassen, abzüglich der angekündigten Container.</summary>
    public int Frei(int block)
    {
        var b = _plan.Bloecke[block];
        int frei = -_angekuendigt[block];
        for (int i = 0; i < b.Buchten; i++)
        {
            int hinten = Hoehe(block, i, 1), vorn = Hoehe(block, i, 0);
            frei += b.Lagen - vorn + (vorn <= hinten + 1 ? b.Lagen - hinten : 0);
        }
        return frei;
    }

    /// <summary>Der leerere Block, oder -1, wenn überall nur noch die Reserve zum Umstapeln frei ist.</summary>
    private int BesterBlock()
    {
        int beste = -1, bestens = _plan.Reserve;
        for (int b = 0; b < _plan.Bloecke.Length; b++)
        {
            int frei = Frei(b);
            if (frei <= bestens) continue;
            bestens = frei;
            beste = b;
        }
        return beste;
    }

    /// <summary>
    /// Die einfachste Regel: der nächste freie Platz. Hinten zuerst, damit vorn nichts im Weg steht.
    /// Kluge Planung kommt in Etappe 3 und wird an dieser Regel gemessen.
    /// </summary>
    private (int Bucht, int Reihe) FreierPlatz(int block, int x, int ohneBucht)
    {
        var b = _plan.Bloecke[block];
        var beste = (Bucht: -1, Reihe: 0);
        long bestens = long.MaxValue;
        for (int i = 0; i < b.Buchten; i++)
        {
            if (i == ohneBucht) continue;
            int hinten = Hoehe(block, i, 1), vorn = Hoehe(block, i, 0);
            int reihe = hinten < b.Lagen && vorn <= hinten + 1 ? 1 : vorn < b.Lagen ? 0 : -1;
            if (reihe < 0) continue;
            long weit = Math.Abs((long)b.BuchtX(i) - x);
            if (weit >= bestens) continue;
            bestens = weit;
            beste = (i, reihe);
        }
        return beste.Bucht >= 0 ? beste : throw new InvalidOperationException("Kein Platz im Block, obwohl einer angekündigt war");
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

    // ---------------------------------------------------------------- Stapler

    private void FuehreStapler(Stapler s, long takt)
    {
        var b = _plan.Bloecke[s._block];
        if (s.Phase != Staplerphase.Bereit) s._arbeit++;
        s._ms += Uhr.TaktMs;
        if (s._ms < s._dauer) return;
        switch (s.Phase)
        {
            case Staplerphase.Bereit:
                s._ms = s._dauer = 0;
                if (!SucheArbeit(s)) { s._grund = (int)Grund.KeineArbeit; return; }
                s._grund = 0;
                var (nx, ns) = Stand(s, s._nimmBucht);
                Losfahren(s, Staplerphase.FahrtLeer, nx, ns, StaplerLeer);
                break;
            case Staplerphase.FahrtLeer:
                (s._x, s._seite) = (s._zielX, s._zielSeite);
                Weiter(s, Staplerphase.Aufnehmen, Griff(s, s._nimmBucht, s._nimmReihe, -1));
                break;
            case Staplerphase.Aufnehmen:
                var c = FindeContainer(s._container)!;
                if (s._nimmBucht < 0) Verkehr.Finde(s._fahrzeug)!._container = 0;
                else _stapel[s._block][Index(s._block, c._bucht, c._reihe, c._lage)] = 0;
#if PROBE_VERSCHWINDEN
                if (c._id == 777) { _container.Remove(c); s._phase = 0; return; } // absichtlicher Fehler: Einer fällt vom Haken
#endif
                c.Stelle(Ort.Stapler, s._block);
                if (s._nimmBucht < 0) { Abgeladen(s); }
                var (zx, zs) = Stand(s, s._setzBucht);
                Losfahren(s, Staplerphase.FahrtVoll, zx, zs, StaplerVoll);
                break;
            case Staplerphase.FahrtVoll:
                (s._x, s._seite) = (s._zielX, s._zielSeite);
                Weiter(s, Staplerphase.Absetzen, Griff(s, s._setzBucht, s._setzReihe, 0));
                break;
            case Staplerphase.Absetzen:
                var d = FindeContainer(s._container)!;
                if (s._setzBucht < 0)
                {
                    var lkw = Verkehr.Finde(s._fahrzeug)!;
                    lkw._container = d._id;
                    d.Stelle(Ort.Fahrzeug, lkw._id);
                    d.Erreiche(Station.AufLkw, takt);
                    lkw._aufgabe = (int)Aufgabe.ZumRand;
                    Verkehr.Schicke(lkw, d._ausfahrt, _plan.Netz.Spuren[d._ausfahrt].Laenge);
                }
                else
                {
                    int lage = Hoehe(s._block, s._setzBucht, s._setzReihe);
                    _stapel[s._block][Index(s._block, s._setzBucht, s._setzReihe, lage)] = d._id;
                    d.Stelle(Ort.Lager, s._block, s._setzBucht, s._setzReihe, lage);
                    if (d._abholung < 0)
                    {
                        d._abholung = takt + d._lagerMs / Uhr.TaktMs;
                        _angekuendigt[s._block]--;
                    }
                    else
                    {
                        d._umgestapelt++;
                        s._umgestapelt++;
                    }
                    d.Erreiche(Station.ImLager, takt);
                }
                s._container = s._fahrzeug = 0;
                Weiter(s, Staplerphase.Bereit, 0);
                break;
        }
    }

    /// <summary>Wer am längsten wartet, kommt zuerst dran.</summary>
    private bool SucheArbeit(Stapler s)
    {
        var b = _plan.Bloecke[s._block];
        Fahrzeug? wer = null;
        foreach (var f in Verkehr.Fahrzeuge)
        {
            if (f._block != s._block || f.Aufgabe is not (Aufgabe.ZumLager or Aufgabe.Holen) || !Verkehr.Angekommen(f)) continue;
            if (wer == null || f._seit < wer._seit || (f._seit == wer._seit && f._id < wer._id)) wer = f;
        }
        if (wer == null) return false;
        s._fahrzeug = wer._id;
        if (wer.Aufgabe == Aufgabe.ZumLager)
        {
            s._container = wer._container;
            (s._nimmBucht, s._nimmReihe) = (-1, 0);
            (s._setzBucht, s._setzReihe) = FreierPlatz(s._block, FahrzeugX(wer), -1);
            return true;
        }
        var c = FindeContainer(wer._bestellt)!;
        if (ImWeg(c) is { } oben)
        {
            s._container = oben._id;
            (s._nimmBucht, s._nimmReihe) = (oben._bucht, oben._reihe);
            (s._setzBucht, s._setzReihe) = FreierPlatz(s._block, b.BuchtX(oben._bucht), c._bucht);
            return true;
        }
        s._container = c._id;
        (s._nimmBucht, s._nimmReihe) = (c._bucht, c._reihe);
        (s._setzBucht, s._setzReihe) = (-1, 0);
        return true;
    }

    /// <summary>X der Containermitte eines Fahrzeugs, das auf der Fahrspur eines Blocks steht.</summary>
    private int FahrzeugX(Fahrzeug f) => _plan.Netz.Spuren[f._spuren[0]].Linie.Ort(f._s - _plan.Arten[f._art].Mitte).X;

    private (int X, int Seite) Stand(Stapler s, int bucht) => bucht < 0 ? (FahrzeugX(Verkehr.Finde(s._fahrzeug)!), 0) : (_plan.Bloecke[s._block].BuchtX(bucht), 1);

    private int Griff(Stapler s, int bucht, int reihe, int dazu) =>
        StaplerGriffMs + (bucht < 0 ? 0 : (Hoehe(s._block, bucht, reihe) + dazu + reihe) * StaplerLageMs);

    private static void Losfahren(Stapler s, Staplerphase p, int x, int seite, int tempo)
    {
        (s._zielX, s._zielSeite) = (x, seite);
        int dauer = 0;
        if (x != s._x || seite != s._seite) dauer = 2 * BogenMs + GeradeMs(Math.Abs(x - s._x), tempo);
        Weiter(s, p, dauer);
    }

    /// <summary>Dauer der geraden Fahrt zwischen den beiden Bögen, mit Anfahren und Bremsen.</summary>
    private static int GeradeMs(long weg, int tempo) =>
        weg < (long)tempo * tempo / StaplerAnzug ? (int)(2 * Karte.Wurzel(weg * 1_000_000 / StaplerAnzug)) : (int)(weg * 1000 / tempo + tempo * 1000L / StaplerAnzug);

    public const int StaplerBogenMs = BogenMs;

    private static void Weiter(Stapler s, Staplerphase p, int dauer)
    {
        s._ms = Math.Max(0, s._ms - s._dauer);
        s._phase = (int)p;
        s._dauer = dauer;
    }

    /// <summary>Die Zugmaschine ist leer und fährt zurück zum Kran.</summary>
    private void Abgeladen(Stapler s)
    {
        var z = Verkehr.Finde(s._fahrzeug)!;
        z._aufgabe = (int)Aufgabe.ZumKran;
        Verkehr.Schicke(z, _plan.KranSpur, Kranhalt);
        s._fahrzeug = 0;
    }

    // -------------------------------------------------------------- Fahrzeuge

    private void FuehreFahrzeuge(long takt)
    {
        BestelleLkw(takt);
        for (int i = Verkehr.Fahrzeuge.Count - 1; i >= 0; i--)
        {
            var f = Verkehr.Fahrzeuge[i];
            if (!Verkehr.Angekommen(f)) continue;
            switch (f.Aufgabe)
            {
                case Aufgabe.ZumKran:
                    f._grund = (int)(Kran.Phase == Kranphase.Bereit ? Grund.AufSchiff : Grund.AufKran);
                    break;
                case Aufgabe.ZumTor:
                    f._aufgabe = (int)Aufgabe.AmTor;
                    f._seit = takt;
                    f._grund = (int)Grund.Abfertigung;
                    break;
                case Aufgabe.AmTor:
                    f._grund = (int)Grund.Abfertigung;
                    if ((takt - f._seit) * Uhr.TaktMs < _plan.TorMs) break;
                    f._grund = (int)Grund.AufEinlass;
                    var c = FindeContainer(f._bestellt)!;
                    if (c.Ort != Ort.Lager) break; // wird gerade umgestapelt
                    int drin = 0;
                    foreach (var g in Verkehr.Fahrzeuge) if (g.Aufgabe == Aufgabe.Holen && g._block == c._halter) drin++;
                    if (drin >= _plan.LkwJeBlock) break;
                    f._block = c._halter;
                    f._aufgabe = (int)Aufgabe.Holen;
                    var b = _plan.Bloecke[f._block];
                    Verkehr.Schicke(f, b.Spur, HaltBei(b.Spur, b.BuchtX(c._bucht), f._art));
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
            if (c._lkw == 0 && c._abholung >= 0 && c._abholung <= takt && (faellig == null || c._abholung < faellig._abholung)) faellig = c;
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
        Kran.Zustand(a);
        foreach (var s in _stapler) s.Zustand(a);

        Verkehr.Zustand(a);
    }
}
