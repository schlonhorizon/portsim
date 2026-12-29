using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>Hilfsgröße, die sich jeden Takt neu aus dem Zustand ergibt. Sie gehört nicht in den Spielstand.</summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class NurHilfeAttribute : Attribute;

/// <summary>Warum etwas steht. Neue Gründe nur hinten anfügen.</summary>
public enum Grund
{
    Keiner, Vordermann, Vorfahrt, KreuzungBesetzt, KeinPlatzDahinter,
    AufSchiff, AufKran, AufStapler, AufZugmaschine, AufEinlass, Abfertigung, LagerVoll, KeineArbeit, LiegeplatzBesetzt,
    FahrwasserBesetzt, AufLkw, AufTermin, Unterwegs, Arbeitet, Wartering,
}

/// <summary>Die Maße einer Fahrzeugart in mm und mm/s.</summary>
/// <param name="Mitte">Abstand vom vorderen Ende bis zur Mitte des Containers.</param>
public readonly record struct Fahrzeugart(string Name, int Laenge, int Mitte, int Tempo, int Beschleunigung);

/// <summary>Ein Fahrzeug auf der Straße. Es belegt den Weg vom vorderen Ende bis zum Heck.</summary>
public sealed class Fahrzeug
{
    internal int _id, _art, _tempo, _s, _ziel, _halt, _umweg = -1, _freigabe = -1, _grund, _wartetAuf, _aufgabe, _container, _block, _bestellt, _kran;
    internal long _seit, _umwegSperre;
    internal readonly List<int> _spuren = new(); // vorn das Stück mit dem vorderen Ende, dahinter alles bis zum Heck

    public int Id => _id;
    public int Art => _art;
    public int Tempo => _tempo;
    /// <summary>Stelle des vorderen Endes auf dem vordersten Stück.</summary>
    public int Stelle => _s;
    public IReadOnlyList<int> Spuren => _spuren;
    public int Ziel => _ziel;
    public int Halt => _halt;
    public Grund Grund => (Grund)_grund;
    /// <summary>Nummer des Fahrzeugs, auf das dieses wartet. 0, wenn es kein Fahrzeug ist.</summary>
    public int WartetAuf => _wartetAuf;
    /// <summary>Takt, seit dem es steht.</summary>
    public long Seit => _seit;
    public Aufgabe Aufgabe => (Aufgabe)_aufgabe;
    /// <summary>Nummer des geladenen Containers, 0 ist leer.</summary>
    public int Container => _container;
    public int Block => _block;
    /// <summary>Kran, zu dem eine leere Zugmaschine gehört.</summary>
    public int Kran => _kran;

    internal void Zustand(Ablage a)
    {
        a.Wert(ref _id);
        a.Wert(ref _art);
        a.Wert(ref _tempo);
        a.Wert(ref _s);
        a.Wert(ref _ziel);
        a.Wert(ref _halt);
        a.Wert(ref _umweg);
        a.Wert(ref _freigabe);
        a.Wert(ref _grund);
        a.Wert(ref _wartetAuf);
        a.Wert(ref _aufgabe);
        a.Wert(ref _container);
        a.Wert(ref _block);
        a.Wert(ref _bestellt);
        a.Wert(ref _kran);
        a.Wert(ref _seit);
        a.Wert(ref _umwegSperre);
        a.Zahlen(_spuren);
    }
}

/// <summary>
/// Rechnet jeden Takt alle Fahrzeuge. Vier Regeln halten den Verkehr heil:
/// Abstand halten, Vorfahrt achten, nur in eine Kreuzung fahren, wenn dahinter Platz ist, und Warteringe auflösen.
/// </summary>
public sealed class Verkehr
{
    /// <summary>Abstand im Stand.</summary>
    public const int Luecke = 2_500;
    public const int Bremse = 1_500;     // mm/s²
    private const int Genau = 100;       // so nah am Halt gilt als angekommen
    private const int Geduld = 120;      // nach so vielen Takten nimmt man sich die Vorfahrt
    private const int RingNach = 60;     // so lange muss jemand stehen, bevor nach einem Ring gesucht wird

    private readonly Netz _netz;
    private readonly Fahrzeugart[] _arten;
    private readonly List<Fahrzeug> _fahrzeuge = new();
    private readonly int[] _ringe;
    private int _letzteId, _ohneAusweg;

    [NurHilfe] private readonly List<(Fahrzeug F, int Von)>[] _belegt;
    [NurHilfe] private readonly List<Fahrzeug>[] _vorn;    // Fahrzeuge, deren vorderes Ende hier liegt
    [NurHilfe] private readonly List<int> _benutzt = new(); // Strecken, auf denen im letzten Takt etwas eingetragen war
    [NurHilfe] private readonly Spur[] _strecken;
    [NurHilfe] private readonly List<Fahrzeug> _anwaerter = new();
    [NurHilfe] private int[] _neu = new int[32];

    public Verkehr(Netz netz, Fahrzeugart[] arten)
    {
        _netz = netz;
        _arten = arten;
        _ringe = new int[netz.Knoten.Count];
        _strecken = netz.Feld;
        _belegt = new List<(Fahrzeug, int)>[netz.Spuren.Count];
        _vorn = new List<Fahrzeug>[netz.Spuren.Count];
        for (int i = 0; i < _belegt.Length; i++)
        {
            _belegt[i] = [];
            _vorn[i] = [];
        }
    }

    public Netz Netz => _netz;
    public IReadOnlyList<Fahrzeugart> Arten => _arten;
    public IReadOnlyList<Fahrzeug> Fahrzeuge => _fahrzeuge;

    /// <summary>Aufgelöste Warteringe je Kreuzung. Viele an einer Stelle heißt: Das Straßennetz hat dort eine Schwäche.</summary>
    public IReadOnlyList<int> Ringe => _ringe;
    /// <summary>So oft fand sich für einen Ring im ersten Anlauf kein Ausweg.</summary>
    public int OhneAusweg => _ohneAusweg;

    public Fahrzeug? Finde(int id)
    {
        foreach (var f in _fahrzeuge) if (f._id == id) return f;
        return null;
    }

    public int Laenge(Fahrzeug f) => _arten[f._art].Laenge;

    /// <summary>Steht das Fahrzeug an seinem Ziel?</summary>
    public static bool Angekommen(Fahrzeug f) => f._spuren[0] == f._ziel && f._tempo == 0 && Math.Abs(f._halt - f._s) <= Genau;

    internal static void Schicke(Fahrzeug f, int spur, int halt)
    {
        f._ziel = spur;
        f._halt = halt;
        f._umweg = -1;
        f._seit = 0;
        if (f._tempo == 0) f._freigabe = -1; // galt für den alten Weg
    }

    /// <summary>Setzt ein Fahrzeug mit dem vorderen Ende auf eine Strecke. Null, wenn dort kein Platz ist.</summary>
    internal Fahrzeug? Setze(int art, int spur, int stelle)
    {
        int l = _arten[art].Laenge;
        if (stelle < l || stelle > _strecken[spur].Laenge) return null;
        foreach (var g in _fahrzeuge)
            foreach (var (s, von, bis) in Teile(g))
                if (s == spur && von < stelle + Luecke && bis > stelle - l - Luecke) return null;
        var f = new Fahrzeug { _id = ++_letzteId, _art = art, _s = stelle, _ziel = spur, _halt = stelle };
        f._spuren.Add(spur);
        _fahrzeuge.Add(f);
        return f;
    }

    /// <summary>Für die Prüfung: ein Fahrzeug ohne Betrieb losschicken.</summary>
    public Fahrzeug? Probefahrt(int art, int spur, int stelle) => Setze(art, spur, stelle);
    public void Probeziel(Fahrzeug f, int spur, int halt) => Schicke(f, spur, halt);
    public void Probeschritt(long takt) => Schritt(takt);

    internal void Entferne(Fahrzeug f) => _fahrzeuge.Remove(f);

    /// <summary>Welche Stücke das Fahrzeug belegt, jeweils von bis.</summary>
    public List<(int Spur, int Von, int Bis)> Teile(Fahrzeug f)
    {
        var teile = new List<(int, int, int)>();
        int bis = f._s, rest = _arten[f._art].Laenge;
        for (int i = 0; i < f._spuren.Count && rest > 0; i++)
        {
            if (i > 0) bis = _strecken[f._spuren[i]].Laenge; // liegt dahinter und ist bis zu seinem Ende belegt
            teile.Add((f._spuren[i], Math.Max(0, bis - rest), bis));
            rest -= bis;
        }
        return teile;
    }

    private int Weiter(Fahrzeug f, int spur) => spur == f._spuren[0] && f._umweg >= 0 ? f._umweg : _netz.Naechste(spur, f._ziel);

    private static bool HaeltHier(Fahrzeug f, int spur, int s) => spur == f._ziel && s <= f._halt + Genau;

    internal void Schritt(long takt)
    {
        foreach (int i in _benutzt)
        {
            _belegt[i].Clear();
            _vorn[i].Clear();
        }
        _benutzt.Clear();
        foreach (var f in _fahrzeuge)
        {
            int bis = f._s, rest = _arten[f._art].Laenge;
            for (int i = 0; i < f._spuren.Count && rest > 0; i++)
            {
                if (i > 0) bis = _strecken[f._spuren[i]].Laenge;
                Trage(f._spuren[i], f, Math.Max(0, bis - rest));
                rest -= bis;
            }
            if (f._freigabe >= 0 && f._spuren[0] != f._freigabe) Trage(f._freigabe, f, int.MaxValue); // vorgemerkt
            _vorn[f._spuren[0]].Add(f);
        }
        foreach (int i in _benutzt) if (_vorn[i].Count > 1) _vorn[i].Sort(static (a, b) => a._s != b._s ? b._s.CompareTo(a._s) : a._id.CompareTo(b._id));

        Freigeben(takt);

        // Erst alle Geschwindigkeiten aus demselben alten Stand, dann alle bewegen. So zählt die Reihenfolge nicht.
        if (_neu.Length < _fahrzeuge.Count) _neu = new int[_fahrzeuge.Count * 2];
        for (int i = 0; i < _fahrzeuge.Count; i++) _neu[i] = Geschwindigkeit(_fahrzeuge[i]);
        for (int i = 0; i < _fahrzeuge.Count; i++) Bewege(_fahrzeuge[i], _neu[i], takt);
        if (takt % 20 == 0) LoeseRinge(takt);
    }

    private void Trage(int spur, Fahrzeug f, int von)
    {
        if (_belegt[spur].Count == 0) _benutzt.Add(spur);
        _belegt[spur].Add((f, von));
    }

    /// <summary>Höchstes Tempo, bei dem man nach einer weiteren halben Sekunde noch vor dem Hindernis zum Stehen kommt.</summary>
    private static int Sicher(long weg)
    {
        if (weg <= 0) return 0;
        const long halb = Bremse / 2;
        return (int)Math.Min(100_000, Karte.Wurzel(halb * halb + 2 * Bremse * weg) - halb);
    }

    private int Geschwindigkeit(Fahrzeug f)
    {
        if (Angekommen(f)) { f._wartetAuf = 0; return 0; } // den Grund kennt der Betrieb
        var art = _arten[f._art];
        int spur = f._spuren[0], s = f._s;
        int v = Math.Min(f._tempo + art.Beschleunigung / 2, Math.Min(art.Tempo, _strecken[spur].Tempo));
        var grund = Grund.Keiner;
        int auf = 0;
        void Hindernis(long weg, int dazu, Grund g, int wer)
        {
            int h = Sicher(weg + dazu);
            if (h >= v) return;
            v = h;
            grund = g;
            auf = wer;
        }
        long bisher = -s; // Weg bis zum Anfang des betrachteten Stücks
        long sicht = (long)f._tempo * f._tempo / (2 * Bremse) + 60_000;
        while (true)
        {
            foreach (var (g, von) in _belegt[spur])
            {
                if (g == f || von == int.MaxValue || bisher + von < 0) continue;
                Hindernis(bisher + von - Luecke, (int)((long)g._tempo * g._tempo / (2 * Bremse)), Grund.Vordermann, g._id);
            }
            if (HaeltHier(f, spur, bisher < 0 ? s : 0))
            {
                Hindernis(bisher + f._halt, 0, Grund.Keiner, 0);
                break;
            }
            long ende = bisher + _strecken[spur].Laenge;
            if (ende > sicht) break;
            int weiter = Weiter(f, spur);
            if (weiter < 0) { Hindernis(ende, 0, Grund.Keiner, 0); break; }
            if (_strecken[weiter].Kreuzung >= 0 && f._freigabe != weiter)
            {
                // Grund und Gegenüber hat die Freigabe schon eingetragen
                Hindernis(ende - 500, 0, f._grund is (int)Grund.Vorfahrt or (int)Grund.KreuzungBesetzt or (int)Grund.KeinPlatzDahinter ? (Grund)f._grund : Grund.KreuzungBesetzt, f._wartetAuf);
                break;
            }
            long grenze = _strecken[weiter].Tempo;
            v = (int)Math.Min(v, Karte.Wurzel(grenze * grenze + 2 * 1_000 * Math.Max(0, ende - v / 2)));
            bisher = ende;
            spur = weiter;
        }
        f._grund = (int)grund;
        f._wartetAuf = auf;
        return v < 20 ? 0 : v; // Schleichen auf den letzten Millimetern hört hier auf
    }

    private void Bewege(Fahrzeug f, int tempo, long takt)
    {
        if (tempo > 0) f._seit = 0;
        else if (f._seit == 0) f._seit = takt;
        f._tempo = tempo;
        f._s += tempo / 2;
        while (f._s > _strecken[f._spuren[0]].Laenge)
        {
            int weiter = Weiter(f, f._spuren[0]);
            if (weiter < 0) { f._s = _strecken[f._spuren[0]].Laenge; break; }
            f._s -= _strecken[f._spuren[0]].Laenge;
            f._spuren.Insert(0, weiter);
            f._umweg = -1;
            if (f._freigabe == weiter) f._freigabe = -1; // ab jetzt belegt es die Kreuzung selbst
        }
        int rest = _arten[f._art].Laenge - f._s, i = 1;
        while (rest > 0 && i < f._spuren.Count) rest -= _strecken[f._spuren[i++]].Laenge;
        if (i < f._spuren.Count) f._spuren.RemoveRange(i, f._spuren.Count - i);
    }

    private void Freigeben(long takt)
    {
        _anwaerter.Clear();
        foreach (var f in _fahrzeuge)
        {
            int spur = f._spuren[0];
            var hier = _strecken[spur];
            if (hier.Kreuzung >= 0 || f._freigabe >= 0 || HaeltHier(f, spur, f._s)) continue;
            long bremsweg = (long)f._tempo * f._tempo / (2 * Bremse) + f._tempo + 5_000;
            if (hier.Laenge - f._s > bremsweg || Weiter(f, spur) < 0) continue;
            _anwaerter.Add(f);
        }
        if (_anwaerter.Count > 1)
            _anwaerter.Sort((a, b) =>
            {
                bool ga = Ungeduldig(a, takt), gb = Ungeduldig(b, takt);
                if (ga != gb) return ga ? -1 : 1;
                int ra = _strecken[a._spuren[0]].Rang, rb = _strecken[b._spuren[0]].Rang;
                if (ra != rb) return rb.CompareTo(ra);
                long wa = a._seit == 0 ? long.MaxValue : a._seit, wb = b._seit == 0 ? long.MaxValue : b._seit;
                return wa != wb ? wa.CompareTo(wb) : a._id.CompareTo(b._id);
            });
        foreach (var f in _anwaerter)
        {
            var (grund, wer) = Hinderungsgrund(f, Weiter(f, f._spuren[0]), takt);
            f._grund = (int)grund;
            f._wartetAuf = wer;
            if (grund != Grund.Keiner) continue;
            f._freigabe = Weiter(f, f._spuren[0]);
            Trage(f._freigabe, f, int.MaxValue);
        }
    }

    private static bool Ungeduldig(Fahrzeug f, long takt) => f._seit > 0 && takt - f._seit > Geduld;

    private (Grund, int) Hinderungsgrund(Fahrzeug f, int weg, long takt)
    {
        int spur = f._spuren[0];
        foreach (var g in _vorn[spur])
        {
            if (g == f) break;
            if (g._freigabe < 0) return (Grund.Vordermann, g._id);
        }
        var durch = _strecken[weg];
#if !PROBE_KREUZUNG
        foreach (int k in durch.Konflikte)
            if (_belegt[k].Count > 0 && Anderer(_belegt[k], f) is { } g) return (Grund.KreuzungBesetzt, g);
#endif
        if (Platz(durch.Weiter[0], f) is { } voll) return (Grund.KeinPlatzDahinter, voll);
        if (Ungeduldig(f, takt)) return (Grund.Keiner, 0);
        // Wie lange brauche ich, bis ich ganz durch bin?
        long strecke = _strecken[spur].Laenge - f._s + durch.Laenge + _arten[f._art].Laenge;
        long brauche = strecke * 1000 / Math.Max(f._tempo, 3_500) + 2_000;
        foreach (int k in durch.Konflikte)
        {
            int her = _strecken[k].Von;
            if (her == spur || !MussWarten(durch, _strecken[k])) continue;
            foreach (var g in _vorn[her])
            {
                if (g._tempo < 1_000 || HaeltHier(g, her, g._s) || Weiter(g, her) != k) continue;
                if ((_strecken[her].Laenge - g._s) * 1000L / g._tempo < brauche) return (Grund.Vorfahrt, g._id);
            }
        }
        return (Grund.Keiner, 0);
    }

    private static int? Anderer(List<(Fahrzeug F, int Von)> liste, Fahrzeug f)
    {
        foreach (var (g, _) in liste) if (g != f) return g._id;
        return null;
    }

    /// <summary>Höherer Rang fährt zuerst, sonst rechts vor links. Wer links abbiegt, lässt den Gegenverkehr durch.</summary>
    private bool MussWarten(Spur ich, Spur anderer)
    {
        if (ich.Rang != anderer.Rang) return anderer.Rang > ich.Rang;
        var a = ich.Linie.Richtung(0);
        var b = anderer.Linie.Richtung(0);
        long quer = ((long)a.Dx * b.Dy - (long)a.Dy * b.Dx) / 1000, gleich = ((long)a.Dx * b.Dx + (long)a.Dy * b.Dy) / 1000;
        if (gleich > -700) return quer > 500;
        var za = ich.Linie.Richtung(ich.Laenge);
        var zb = anderer.Linie.Richtung(anderer.Laenge);
        bool ichLinks = (long)a.Dx * za.Dy - (long)a.Dy * za.Dx > 500_000, erLinks = (long)b.Dx * zb.Dy - (long)b.Dy * zb.Dx > 500_000;
        return ichLinks && !erLinks;
    }

    /// <summary>
    /// Passt das Fahrzeug ganz auf diese Strecke, auch wenn dort alle zum Stehen kommen? Null heißt ja,
    /// sonst die Nummer des letzten Fahrzeugs, das im Weg ist.
    /// </summary>
    private int? Platz(int strecke, Fahrzeug f)
    {
        long frei = _strecken[strecke].Laenge;
        int letzter = 0;
        foreach (var g in _vorn[strecke])
        {
            if (g == f || g._freigabe >= 0) continue; // wer schon weiterdarf, räumt die Strecke
            long steht = Math.Min(frei, HaeltHier(g, strecke, g._s) ? g._halt : _strecken[strecke].Laenge);
            frei = Math.Max(g._s, steht) - _arten[g._art].Laenge - Luecke;
            letzter = g._id;
        }
        foreach (var g in _fahrzeuge) // unterwegs hierher
        {
            if (g == f) continue;
            int durch = g._freigabe >= 0 ? g._freigabe : _strecken[g._spuren[0]].Kreuzung >= 0 ? g._spuren[0] : -1;
            if (durch < 0 || _strecken[durch].Weiter[0] != strecke) continue;
            frei -= _arten[g._art].Laenge + Luecke;
            letzter = g._id;
        }
        return frei >= _arten[f._art].Laenge ? null : letzter;
    }

    /// <summary>A wartet auf B, B auf C, C auf A: Dann nimmt einer davon einen anderen Weg, notfalls wendet er.</summary>
    private void LoeseRinge(long takt)
    {
        foreach (var f in _fahrzeuge)
        {
            if (f._seit == 0 || takt - f._seit < RingNach || f._wartetAuf == 0) continue;
            var g = Finde(f._wartetAuf);
            int schritte = 0;
            while (g != null && g != f && g._tempo == 0 && g._wartetAuf != 0 && schritte++ < _fahrzeuge.Count) g = Finde(g._wartetAuf);
            if (g != f) continue;
            // f gehört zu einem Ring. Der Reihe nach fragen, wer ausweichen kann.
            var ring = new List<Fahrzeug>();
            do
            {
                ring.Add(g!);
                g = Finde(g!._wartetAuf);
            } while (g != null && g != f);
            foreach (var r in ring) if (Weicht(r, takt)) return;
            // Im Ring selbst ist alles zu. Vielleicht macht jemand Platz, der von außen davor wartet.
            foreach (var r in _fahrzeuge) if (r._seit > 0 && takt - r._seit >= RingNach && r._wartetAuf != 0 && Weicht(r, takt)) return;
            _ohneAusweg++;
            return;
        }
    }

    private bool Weicht(Fahrzeug f, long takt)
    {
        int spur = f._spuren[0];
        if (_strecken[spur].Kreuzung >= 0 || f._freigabe >= 0 || takt < f._umwegSperre || (Grund)f._grund == Grund.Vordermann) return false;
        int jetzt = Weiter(f, spur), beste = -1;
        long bestens = long.MaxValue;
        foreach (int w in _strecken[spur].Weiter)
        {
            if (w == jetzt || _netz.Fahrzeit(w, f._ziel) == int.MaxValue || Platz(_strecken[w].Weiter[0], f) is not null) continue;
            long kosten = _netz.Fahrzeit(w, f._ziel) + (_strecken[w].Wende ? 10_000_000L : 0);
            if (kosten >= bestens) continue;
            bestens = kosten;
            beste = w;
        }
        if (beste < 0) return false;
        f._umweg = beste;
        f._umwegSperre = takt + 240;
        _ringe[_strecken[beste].Kreuzung]++;
        return true;
    }

    internal void Zustand(Ablage a)
    {
        a.Bereich("Verkehr");
        a.Wert(ref _letzteId);
        a.Wert(ref _ohneAusweg);
        a.Reihe(_ringe);
        a.Liste(_fahrzeuge, static () => new Fahrzeug(), static (f, x) => f.Zustand(x));
    }
}
