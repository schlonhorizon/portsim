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
    FahrwasserBesetzt, AufLkw, AufTermin, Unterwegs, Arbeitet, Wartering, Staplerweg, KeinHalteplatz,
    AufLader, Unfertig, Nachbarkran,
}

/// <summary>Die Maße einer Fahrzeugart in mm und mm/s.</summary>
/// <param name="Mitte">Abstand vom vorderen Ende bis zur Mitte der Ladung.</param>
/// <param name="Eigen">Gehört dem Hafen und bleibt auf der Karte.</param>
/// <param name="Laedt">Container oder der Name eines Schüttguts.</param>
/// <param name="Nutzlast">In kg, nur bei Schüttgut.</param>
public readonly record struct Fahrzeugart(string Name, int Laenge, int Mitte, int Tempo, int Beschleunigung, bool Eigen = false, string Laedt = "", int Nutzlast = 0);

/// <summary>Ein Fahrzeug auf der Straße. Es belegt den Weg vom vorderen Ende bis zum Heck.</summary>
public sealed class Fahrzeug
{
    internal int _id, _art, _tempo, _s, _ziel, _halt, _umweg = -1, _freigabe = -1, _grund, _wartetAuf, _aufgabe, _container, _block, _bestellt, _kran, _stapler = -1, _menge, _nutzlast, _ausfahrt, _werk, _tor;
    internal long _seit, _umwegSperre;
    [NurHilfe] internal int _will; // Stück, für das es in diesem Takt die Freigabe möchte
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
    /// <summary>Nummer des Fahrzeugs, auf das dieses wartet. 0, wenn es kein Fahrzeug ist, unter 0 der Reach Stacker Nummer -1 - n.</summary>
    public int WartetAuf => _wartetAuf;
    /// <summary>Takt, seit dem es steht.</summary>
    public long Seit => _seit;
    public Aufgabe Aufgabe => (Aufgabe)_aufgabe;
    /// <summary>Nummer des geladenen Containers, 0 ist leer.</summary>
    public int Container => _container;
    /// <summary>Geladenes Schüttgut in kg.</summary>
    public int Menge => _menge;
    /// <summary>So viel Schüttgut soll es laden, in kg.</summary>
    public int Nutzlast => _nutzlast;
    /// <summary>Das Lager, zu dem es gehört: ein Block, dahinter durchgezählt die Halden.</summary>
    public int Block => _block;
    /// <summary>Kran, zu dem eine leere Zugmaschine gehört.</summary>
    public int Kran => _kran;
    /// <summary>Reach Stacker, der sich um dieses Fahrzeug kümmern wird. -1, solange keiner eingeteilt ist.</summary>
    public int Stapler => _stapler;
    /// <summary>Bauwerknummer, wenn das Fahrzeug dem Hafen gehört, sonst 0.</summary>
    public int Werk => _werk;
    /// <summary>Bauwerknummer des Tors, durch das es kommt.</summary>
    public int Tor => _tor;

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
        a.Wert(ref _stapler);
        a.Wert(ref _menge);
        a.Wert(ref _nutzlast);
        a.Wert(ref _ausfahrt);
        a.Wert(ref _werk);
        a.Wert(ref _tor);
        a.Wert(ref _seit);
        a.Wert(ref _umwegSperre);
        a.Zahlen(_spuren);
    }
}

/// <summary>Eine Liste, die jeden Takt neu gefüllt wird. Leeren kostet nichts, weil der alte Inhalt einfach überschrieben wird.</summary>
internal sealed class Taktliste<T>
{
    private T[] _inhalt = new T[4];
    public int Count { get; private set; }
    public Span<T> Alle => _inhalt.AsSpan(0, Count);
    public Span<T>.Enumerator GetEnumerator() => Alle.GetEnumerator();
    public void Clear() => Count = 0;

    public void Add(T neu)
    {
        if (Count == _inhalt.Length) Array.Resize(ref _inhalt, Count * 2);
        _inhalt[Count++] = neu;
    }
}

/// <summary>
/// Rechnet jeden Takt alle Fahrzeuge. Vier Regeln halten den Verkehr heil:
/// Abstand halten, Vorfahrt achten, nur in eine Kreuzung fahren, wenn dahinter Platz ist, und Warteringe auflösen.
/// </summary>
public sealed partial class Verkehr
{
    /// <summary>Abstand im Stand.</summary>
    public const int Luecke = 2_500;
    public const int Bremse = 1_500;     // mm/s²
    private const int Genau = 100;       // so nah am Halt gilt als angekommen
    private const int Geduld = 120;      // nach so vielen Takten nimmt man sich die Vorfahrt
    private const int RingNach = 60;     // so lange muss jemand stehen, bevor nach einem Ring gesucht wird

    private Netz _netz;
    private readonly Fahrzeugart[] _arten;
    private readonly List<Fahrzeug> _fahrzeuge = new();
    private readonly List<int> _sperren = new(); // je vier Zahlen: Strecke, von, bis, Nummer des Reach Stackers, der dort quert
    private int _letzteId, _ringe, _ohneAusweg;

    [NurHilfe] private Taktliste<(Fahrzeug F, int Von, int Bis, bool Fest)>[] _belegt; // Fest: Engstelle, die nicht mitfährt
    [NurHilfe] private Taktliste<Fahrzeug>[] _vorn;    // Fahrzeuge, deren vorderes Ende hier liegt
    [NurHilfe] private readonly List<int> _benutzt = new(); // Strecken, auf denen im letzten Takt etwas eingetragen war
    [NurHilfe] private Spur[] _strecken;
    [NurHilfe] private readonly List<Fahrzeug> _anwaerter = new();
    [NurHilfe] private int[] _neu = new int[32];

    public Verkehr(Netz netz, Fahrzeugart[] arten)
    {
        _netz = netz;
        _arten = arten;
        (_strecken, _belegt, _vorn) = Listen(netz);
    }

    private static (Spur[], Taktliste<(Fahrzeug, int, int, bool)>[], Taktliste<Fahrzeug>[]) Listen(Netz netz)
    {
        var belegt = new Taktliste<(Fahrzeug, int, int, bool)>[netz.Spuren.Count];
        var vorn = new Taktliste<Fahrzeug>[netz.Spuren.Count];
        for (int i = 0; i < belegt.Length; i++) (belegt[i], vorn[i]) = (new(), new());
        return (netz.Feld, belegt, vorn);
    }

    public Netz Netz => _netz;
    public IReadOnlyList<Fahrzeugart> Arten => _arten;
    public IReadOnlyList<Fahrzeug> Fahrzeuge => _fahrzeuge;

    /// <summary>Aufgelöste Warteringe.</summary>
    public int Ringe => _ringe;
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

    internal void Schicke(Fahrzeug f, int spur, int halt)
    {
        f._ziel = spur;
        f._halt = halt;
        f._umweg = -1;
        f._seit = 0;
        if (f._freigabe < 0) return;
        if (f._tempo == 0 || _strecken[f._freigabe].Neben != null) f._freigabe = -1; // galt für den alten Weg
        else if (_strecken[f._freigabe].Kreuzung >= 0) f._umweg = f._freigabe;       // zum Umentscheiden ist es zu spät
    }

    /// <summary>Schickt es zum Halt einer Nebenspur.</summary>
    internal void Schicke(Fahrzeug f, int nebenspur) => Schicke(f, nebenspur, _strecken[nebenspur].Neben!.Halt);

    /// <summary>Fahrzeit in ms bis zu dieser Strecke oder Nebenspur, ohne Wartezeiten.</summary>
    public int Fahrzeit(Fahrzeug f, int ziel)
    {
        int von = f._spuren[0], s = f._s, rest = 0;
        if (von == ziel) return 0;
        if (_strecken[von].Neben is { } n) (rest, von, s) = ((int)((_strecken[von].Laenge - s) * 1000L / _strecken[von].Tempo), n.Nach, n.NachStelle);
        int bis = _strecken[ziel].Laenge;
        if (_strecken[ziel].Neben is { } z) (ziel, bis) = (z.Von, z.VonStelle);
        long tempo = _strecken[ziel].Tempo;
        if (von == ziel && bis >= s) return rest + (int)((bis - s) * 1000L / tempo);
        int runde = _netz.Runde(von, ziel);
        return runde == int.MaxValue ? runde : (int)(rest + (_strecken[von].Laenge - s) * 1000L / _strecken[von].Tempo + runde - (_strecken[ziel].Laenge - bis) * 1000L / tempo);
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
        int rest = _arten[f._art].Laenge;
        for (int i = 0; i < f._spuren.Count && rest > 0; i++)
        {
            var (von, bis) = Stueck(f, i);
            teile.Add((f._spuren[i], Math.Max(von, bis - rest), bis));
            rest -= bis - von;
        }
        return teile;
    }

    /// <summary>Von wo bis wo der Weg des Fahrzeugs über sein i-tes Stück geht. Nur Nebenspuren zweigen mittendrin ab.</summary>
    private (int Von, int Bis) Stueck(Fahrzeug f, int i) => (
        i + 1 < f._spuren.Count && _strecken[f._spuren[i + 1]].Neben is { } n ? n.NachStelle : 0,
        i == 0 ? f._s : _strecken[f._spuren[i - 1]].Neben is { } m ? m.VonStelle : _strecken[f._spuren[i]].Laenge);

    /// <summary>Stelle auf dem gefahrenen Weg, so viele mm hinter dem vorderen Ende. Unter 0 liegt sie noch vor dem ersten Stück.</summary>
    public (int Spur, int Stelle) Dahinter(Fahrzeug f, int weg)
    {
        for (int i = 0; ; i++)
        {
            var (von, bis) = Stueck(f, i);
            if (bis - weg >= von || i + 1 >= f._spuren.Count) return (f._spuren[i], bis - weg);
            weg -= bis - von;
        }
    }

    /// <summary>
    /// Wie es für das Fahrzeug ab der Stelle „ab“ dieses Stücks weitergeht: bis wohin, auf welches Stück und an welche Stelle davon.
    /// </summary>
    /// <param name="weg">So weit ist es noch bis „ab“.</param>
    private (int Ende, int Weiter, int Ab) Folge(Fahrzeug f, int spur, int ab, long weg)
    {
        var hier = _strecken[spur];
        if (hier.Neben is { } n) return (hier.Laenge, n.Nach, n.NachStelle);
        int ziel = f._ziel;
        if (_strecken[ziel].Neben is { } z)
        {
            // Abbiegen kann nur, wer vorher noch halten könnte oder schon darf. Sonst geht es noch einmal herum.
            // Fängt sie genau da an, wo er aus einer anderen herauskommt, fehlt ihm der Platz, um vor ihr zu warten.
            bool eben = weg > 0 && _strecken[f._spuren[0]].Neben is { } aus && aus.Nach == spur && aus.NachStelle == ab && z.VonStelle < ab + Netz.Auslauf;
            bool vorbei = f._umweg >= 0 && spur == f._spuren[0] && f._freigabe != ziel; // er macht gerade jemandem Platz und dreht eine Runde
            if (!eben && !vorbei && z.Von == spur && z.VonStelle >= ab && (f._freigabe == ziel || z.VonStelle - ab + weg >= Bremsweg(f))) return (z.VonStelle, ziel, 0);
            ziel = z.Von;
        }
        return (hier.Laenge, spur == f._spuren[0] && f._umweg >= 0 ? f._umweg : _netz.Naechste(spur, ziel), 0);
    }

    private static long Bremsweg(Fahrzeug f) => (long)f._tempo * f._tempo / (2 * Bremse);

    private static bool HaeltHier(Fahrzeug f, int spur, int s) => spur == f._ziel && s <= f._halt + Genau;

    /// <summary>Trägt ein, welches Fahrzeug gerade welches Stück Strecke belegt. Folgt allein aus dem Zustand, gilt also auch gleich nach dem Laden oder einem Umbau.</summary>
    private void Belege()
    {
        foreach (int i in _benutzt)
        {
            _belegt[i].Clear();
            _vorn[i].Clear();
        }
        _benutzt.Clear();
        foreach (var f in _fahrzeuge)
        {
            int rest = _arten[f._art].Laenge;
            for (int i = 0; i < f._spuren.Count && rest > 0; i++)
            {
                var (von, bis) = Stueck(f, i);
                int heck = Math.Max(von, bis - rest);
                Trage(f._spuren[i], f, heck, bis);
                rest -= bis - von;
                if (_strecken[f._spuren[i]].Neben is not { } n) continue;
                if (heck < n.FreiAb) Trage(n.Von, f, n.VonStelle, n.VonEng, true);   // steht noch halb auf der Straße
                if (bis > n.FreiBis) Trage(n.Nach, f, n.NachEng, n.NachStelle, true); // ragt schon wieder hinein
            }
            if (f._freigabe >= 0 && f._spuren[0] != f._freigabe) MerkeVor(f);
            _vorn[f._spuren[0]].Add(f);
        }
        foreach (int i in _benutzt) if (_vorn[i].Count > 1) _vorn[i].Alle.Sort(static (a, b) => a._s != b._s ? b._s.CompareTo(a._s) : a._id.CompareTo(b._id));
    }

    internal void Schritt(long takt)
    {
        Belege();
        Freigeben(takt);

        // Erst alle Geschwindigkeiten aus demselben alten Stand, dann alle bewegen. So zählt die Reihenfolge nicht.
        if (_neu.Length < _fahrzeuge.Count) _neu = new int[_fahrzeuge.Count * 2];
        for (int i = 0; i < _fahrzeuge.Count; i++) _neu[i] = Geschwindigkeit(_fahrzeuge[i]);
        for (int i = 0; i < _fahrzeuge.Count; i++) Bewege(_fahrzeuge[i], _neu[i], takt);
        if (takt % 20 == 0) LoeseRinge(takt);
    }

    private void Trage(int spur, Fahrzeug f, int von, int bis, bool fest = false)
    {
        if (_belegt[spur].Count == 0) _benutzt.Add(spur);
        _belegt[spur].Add((f, von, bis, fest));
    }

    /// <summary>Trägt ein, was für die Freigabe dieses Fahrzeugs frei bleiben muss.</summary>
    private void MerkeVor(Fahrzeug f)
    {
        if (_strecken[f._freigabe].Kreuzung >= 0) Trage(f._freigabe, f, int.MaxValue, int.MaxValue);
        else if (_strecken[f._spuren[0]].Neben is { } n) Trage(n.Nach, f, n.NachEng, n.NachStelle, true);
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
            // Dasselbe wie Sicher(weg) >= v, nur ohne die Wurzel zu ziehen: Die meisten Hindernisse sind weit genug weg
            const long halb = Bremse / 2;
            if (weg + dazu > 0 && v <= 100_000 && halb * halb + 2 * Bremse * (weg + dazu) >= (v + halb) * (v + halb)) return;
            int h = Sicher(weg + dazu);
            if (h >= v) return;
            v = h;
            grund = g;
            auf = wer;
        }
        long bisher = -s; // Weg bis zum Anfang des betrachteten Stücks
        int ab = 0;       // Stelle, an der man auf das betrachtete Stück kommt
        if (_strecken[spur].Neben is { } raus && s < raus.VonEng - raus.VonStelle) // auf der Straße nebenan kann noch jemand im Weg stehen
            foreach (var (g, von, _, _) in _belegt[raus.Von])
                if (g != f && von > raus.VonStelle + s && von < raus.VonEng) Hindernis(von - raus.VonStelle - s - Luecke, 0, Grund.Vordermann, g._id);
        long sicht = (long)f._tempo * f._tempo / (2 * Bremse) + 60_000;
        while (true)
        {
            bool hier = bisher < 0 && spur == f._spuren[0];
            var (endeStelle, weiter, neuAb) = Folge(f, spur, hier ? s : ab, hier ? 0 : bisher + ab);
            int eng = weiter >= 0 && _strecken[weiter].Neben is { } n ? n.VonEng : int.MaxValue; // wer abbiegt, den stört dahinter nichts mehr
            foreach (var (g, von, _, fest) in _belegt[spur])
            {
                if (g == f || von == int.MaxValue || bisher + von < 0 || von < ab || von >= eng) continue;
                Hindernis(bisher + von - Luecke, fest ? 0 : (int)Bremsweg(g), Grund.Vordermann, g._id);
            }
            for (int i = 0; i < _sperren.Count; i += 4)
                if (_sperren[i] == spur && _sperren[i + 1] >= ab && bisher + _sperren[i + 1] >= 0 && _sperren[i + 1] < eng) Hindernis(bisher + _sperren[i + 1] - Luecke, 0, Grund.Staplerweg, -1 - _sperren[i + 3]);
            if (HaeltHier(f, spur, hier ? s : ab))
            {
                Hindernis(bisher + f._halt, 0, Grund.Keiner, 0);
                break;
            }
            long ende = bisher + endeStelle;
            if (ende > sicht) break;
            if (weiter < 0) { Hindernis(ende, 0, Grund.Keiner, 0); break; }
            var neben = _strecken[spur].Neben;
            if ((neben != null || _strecken[weiter].Neben != null || _strecken[weiter].Kreuzung >= 0) && f._freigabe != weiter)
            {
                // Grund und Gegenüber hat die Freigabe schon eingetragen
                // Kommt er hier erst auf ein ganz kurzes Stück, hält er in dessen Mitte
                Hindernis(neben != null ? bisher + neben.Halt : ende - (hier ? 500 : Math.Min(500, (endeStelle - ab) / 2)), 0, f._grund is (int)Grund.Vorfahrt or (int)Grund.KreuzungBesetzt or (int)Grund.KeinPlatzDahinter or (int)Grund.Staplerweg ? (Grund)f._grund : Grund.KreuzungBesetzt, f._wartetAuf);
                break;
            }
            long grenze = _strecken[weiter].Tempo;
            long darf = grenze * grenze + 2 * 1_000 * Math.Max(0, ende - v / 2);
            if ((long)v * v > darf) v = (int)Karte.Wurzel(darf);
            bisher = ende - neuAb;
            ab = neuAb;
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
        if (tempo == 0) return; // wer steht, belegt dasselbe wie vorher
        int ab = f._s;
        f._s += tempo / 2;
        while (true)
        {
            var (ende, weiter, neuAb) = Folge(f, f._spuren[0], ab, 0);
            if (f._s <= ende) break;
            if (weiter < 0) { f._s = ende; break; }
            f._s += neuAb - ende;
            f._spuren.Insert(0, weiter);
            f._umweg = -1;
            if (f._freigabe == weiter) f._freigabe = -1; // ab jetzt belegt es den Platz selbst
            ab = neuAb;
        }
        int rest = _arten[f._art].Laenge, i = 0;
        while (rest > 0 && i < f._spuren.Count)
        {
            var (von, bis) = Stueck(f, i++);
            rest -= bis - von;
        }
        if (i < f._spuren.Count) f._spuren.RemoveRange(i, f._spuren.Count - i);
    }

    private void Freigeben(long takt)
    {
        _anwaerter.Clear();
        foreach (var f in _fahrzeuge)
        {
            int spur = f._spuren[0];
            var hier = _strecken[spur];
            if (f._freigabe >= 0 || HaeltHier(f, spur, f._s)) continue;
            var (ende, weiter, _) = Folge(f, spur, f._s, 0);
            if (hier.Kreuzung >= 0)
            {
                // Zweigt gleich hinter der Kreuzung seine Nebenspur ab, muss er sie jetzt schon anmelden
                var (abzweig, dann, _) = Folge(f, weiter, 0, ende - f._s);
                if (dann < 0 || _strecken[dann].Neben == null) continue;
                (ende, weiter) = (ende + abzweig, dann);
            }
            if (hier.Neben is { } n) ende = n.Halt;
            if (ende - f._s > Bremsweg(f) + f._tempo + 5_000 || weiter < 0) continue;
            _anwaerter.Add(f);
            f._will = weiter;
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
            int weg = f._will;
            var (grund, wer) = _strecken[f._spuren[0]].Neben is { } aus ? HindertAus(f, aus) : _strecken[weg].Neben is { } ein ? HindertEin(f, weg, ein) : Hinderungsgrund(f, weg, takt);
            f._grund = (int)grund;
            f._wartetAuf = wer;
            if (grund != Grund.Keiner) continue;
            f._freigabe = weg;
            MerkeVor(f);
        }
    }

    /// <summary>Ist jemand gerade in dieser Ein- oder Ausfahrt, oder darf er gleich hinein?</summary>
    private int? InFahrt(int spur, bool aus, Fahrzeug f)
    {
        var n = _strecken[spur].Neben!;
        foreach (var (g, von, bis, _) in _belegt[spur])
            if (g != f && (aus ? bis > n.Halt + Genau || g._freigabe == n.Nach : von < n.EinBis)) return g._id;
        if (!aus) foreach (var g in _fahrzeuge) if (g != f && g._freigabe == spur) return g._id;
        return null;
    }

    /// <summary>Darf das Fahrzeug von der Straße auf die Nebenspur ausscheren?</summary>
    private (Grund, int) HindertEin(Fahrzeug f, int spur, Nebenspur n)
    {
        int da = 0, letzter = 0;
        int stelle = f._spuren[0] == n.Von ? f._s : -1; // -1: kommt erst noch aus der Kreuzung
        foreach (var g in _vorn[n.Von])
        {
            if (g._s <= stelle || g._s > n.VonStelle) continue;
            if (g._freigabe != spur) return (Grund.Vordermann, g._id);
        }
        foreach (var (g, _, _, _) in _belegt[spur]) (da, letzter) = (da + 1, g._id);
        foreach (var g in _fahrzeuge) if (g != f && g._freigabe == spur) (da, letzter) = (da + 1, g._id);
        if (da >= n.Plaetze) return (Grund.KeinPlatzDahinter, letzter);
        foreach (var (k, aus) in n.KonfliktEin) if (InFahrt(k, aus, f) is { } wer) return (Grund.KreuzungBesetzt, wer);
        return (Grund.Keiner, 0);
    }

    /// <summary>Darf es von der Nebenspur wieder auf die Straße? Nur, wenn niemand dafür scharf bremsen muss.</summary>
    private (Grund, int) HindertAus(Fahrzeug f, Nebenspur n)
    {
        foreach (var g in _vorn[f._spuren[0]]) if (g != f && g._s > f._s) return (Grund.Vordermann, g._id);
        foreach (var (k, aus) in n.KonfliktAus) if (InFahrt(k, aus, f) is { } wer) return (Grund.KreuzungBesetzt, wer);
        if (Haelt(n.Nach, n.NachEng, n.NachStelle, f) is { } halt) return halt;
        long voll = _arten[f._art].Laenge + Luecke;
        int letzter = 0;
        foreach (var g in _fahrzeuge)
        {
            if (g == f || (g._spuren[0] != n.Nach && !KommtAuf(g, n.Nach))) continue;
            voll += _arten[g._art].Laenge + Luecke;
            letzter = g._id;
        }
        return voll > _strecken[n.Nach].Laenge ? (Grund.KeinPlatzDahinter, letzter) : (Grund.Keiner, 0);
    }

    /// <summary>Ist es schon auf dem Weg durch eine Kreuzung oder aus einer Nebenspur auf diese Strecke?</summary>
    private bool KommtAuf(Fahrzeug g, int strecke) =>
        g._freigabe == strecke || (g._freigabe >= 0 ? _strecken[g._freigabe].Kreuzung >= 0 && _strecken[g._freigabe].Weiter[0] == strecke : _strecken[g._spuren[0]].Kreuzung >= 0 && _strecken[g._spuren[0]].Weiter[0] == strecke);

    /// <summary>Was dagegen spricht, dass sich jemand auf dieses Stück der Strecke stellt. Null, wenn es frei ist und alle Kommenden halten können.</summary>
    /// <param name="ich">Wer schon mit der Front hineinragt, steht sich nicht selbst im Weg.</param>
    private (Grund, int)? Haelt(int strecke, int von, int bis, Fahrzeug? ich = null)
    {
        foreach (var (g, a, b, _) in _belegt[strecke]) if (g != ich && a != int.MaxValue && b > von - 500 && a < bis + 1_000) return (Grund.Vorfahrt, g._id);
        for (int i = 0; i < _sperren.Count; i += 4) if (_sperren[i] == strecke && _sperren[i + 2] > von - 500 && _sperren[i + 1] < bis + 1_000) return (Grund.Staplerweg, -1 - _sperren[i + 3]);
        foreach (var g in _fahrzeuge)
        {
            if (g == ich) continue;
            long weg = von - Luecke;
            int spur = g._spuren[0];
            if (spur == strecke)
            {
                if (g._s > von && g._s - _arten[g._art].Laenge < bis + 1_000) return (Grund.Vorfahrt, g._id); // steht mit dem Heck noch darauf
                if (g._s > von || (HaeltHier(g, strecke, g._s) && g._halt < von) || Folge(g, strecke, g._s, 0).Ende < von) continue;
                weg -= g._s;
            }
            else if (_strecken[spur].Neben is { } m)
            {
                if (g._freigabe != strecke || m.NachStelle > von) continue;
                weg += _strecken[spur].Laenge - g._s - m.NachStelle;
            }
            else if (KommtAuf(g, strecke)) weg += _strecken[spur].Laenge - g._s + (g._freigabe >= 0 ? _strecken[g._freigabe].Laenge : 0);
            else continue;
            if (g._tempo > 0 && weg < Bremsweg(g) + g._tempo) return (Grund.Vorfahrt, g._id);
        }
        return null;
    }

    /// <summary>Ein Reach Stacker will hier über die Straße. Null heißt: Alle Fahrspuren sind jetzt für ihn gesperrt. Sonst der Grund und wer im Weg ist.</summary>
    internal (Grund Grund, int Wer)? Sperre((int Strecke, int Stelle)[] stellen, int breite, int stapler)
    {
        Belege();
        foreach (var (strecke, stelle) in stellen) if (Haelt(strecke, stelle - breite, stelle + breite) is { } halt) return halt;
        foreach (var (strecke, stelle) in stellen) _sperren.AddRange([strecke, stelle - breite, stelle + breite, stapler]);
        return null;
    }

    /// <summary>
    /// Ein Reach Stacker kommt nicht über die Straße, weil dieses Fahrzeug dort steht. Wartet es selbst auf eine besetzte Haltebucht oder steht hinter so einem,
    /// fährt der Vorderste weiter und dreht eine Runde. Sonst wartet am Ende der in der Bucht auf den Reach Stacker, und alle stehen für immer.
    /// </summary>
    internal void MachPlatz(int wer, long takt)
    {
        var f = Finde(wer);
        for (int i = 0; f != null && (Grund)f._grund == Grund.Vordermann && f._wartetAuf > 0 && i < _fahrzeuge.Count; i++) f = Finde(f._wartetAuf);
        if (f == null || f._tempo > 0 || f._seit == 0 || takt - f._seit < 2 * RingNach || takt < f._umwegSperre || f._freigabe >= 0 || (Grund)f._grund != Grund.KeinPlatzDahinter) return;
        int spur = f._spuren[0];
        if (_strecken[spur].Kreuzung >= 0 || _strecken[f._ziel].Neben is not { } z || z.Von != spur || z.VonStelle < f._s || _netz.Runde(spur, spur) == int.MaxValue) return;
        f._umweg = _netz.Runde(spur, spur) < Netz.AbrissKosten ? _netz.Naechste(spur, spur) : -1;
        f._umwegSperre = takt + 240;
        if (f._umweg >= 0) _ringe++;
    }

    internal bool Gesperrt(int stapler, int strecke)
    {
        for (int i = 0; i < _sperren.Count; i += 4) if (_sperren[i] == strecke && _sperren[i + 3] == stapler) return true;
        return false;
    }

    /// <summary>Er ist drüben. Strecke -1 heißt: überall.</summary>
    internal void Oeffne(int stapler, int strecke)
    {
        for (int i = _sperren.Count - 4; i >= 0; i -= 4) if (_sperren[i + 3] == stapler && (strecke < 0 || _sperren[i] == strecke)) _sperren.RemoveRange(i, 4);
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
        // Liegt seine Haltebucht gleich dahinter und ist besetzt, bliebe er mit dem Heck in der Kreuzung stehen
        var (abzweig, dann, _) = Folge(f, durch.Weiter[0], 0, 1_000_000);
        if (dann >= 0 && _strecken[dann].Neben is { } bucht && abzweig < _arten[f._art].Laenge + Luecke)
        {
            int da = 0, letzter = 0;
            foreach (var g in _fahrzeuge) if (g != f && (g._freigabe == dann || g._spuren.Contains(dann))) (da, letzter) = (da + 1, g._id);
            if (da >= bucht.Plaetze) return (Grund.KeinPlatzDahinter, letzter);
        }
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
                if (g._tempo < 1_000 || HaeltHier(g, her, g._s) || Folge(g, her, g._s, 0).Weiter != k) continue;
                if ((_strecken[her].Laenge - g._s) * 1000L / g._tempo < brauche) return (Grund.Vorfahrt, g._id);
            }
        }
        return (Grund.Keiner, 0);
    }

    private static int? Anderer(Taktliste<(Fahrzeug F, int Von, int Bis, bool Fest)> liste, Fahrzeug f)
    {
        foreach (var (g, _, _, _) in liste) if (g != f) return g._id;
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
            if (g == f || (g._freigabe >= 0 && _strecken[g._freigabe].Neben == null)) continue; // wer schon weiterdarf, räumt die Strecke
            long steht = Math.Min(frei, HaeltHier(g, strecke, g._s) ? g._halt : Folge(g, strecke, g._s, 0).Ende);
            frei = Math.Max(g._s, steht) - _arten[g._art].Laenge - Luecke;
            letzter = g._id;
        }
        foreach (var g in _fahrzeuge) // unterwegs hierher
        {
            if (g == f || !KommtAuf(g, strecke)) continue;
            frei -= _arten[g._art].Laenge + Luecke;
            letzter = g._id;
        }
        return frei >= _arten[f._art].Laenge ? null : letzter;
    }

    /// <summary>Kommt jemand, der schon drinnen war oder hinein darf, seit Minuten nicht an ihm vorbei? Dann wartet er am Tor auf Platz, den er selbst versperrt.</summary>
    internal bool Versperrt(Fahrzeug amTor, long takt)
    {
        foreach (var f in _fahrzeuge)
        {
            if (f.Aufgabe is Aufgabe.ZumTor or Aufgabe.AmTor || f._seit == 0 || takt - f._seit < RingNach) continue;
            var g = f;
            for (int i = 0; g != null && g != amTor && g._tempo == 0 && g._wartetAuf > 0 && i < _fahrzeuge.Count; i++) g = Finde(g._wartetAuf);
            if (g == amTor) return true;
        }
        return false;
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
            foreach (var r in _fahrzeuge) if (r._seit > 0 && takt - r._seit >= RingNach && r._wartetAuf > 0 && Weicht(r, takt)) return;
            _ohneAusweg++;
            return;
        }
    }

    private bool Weicht(Fahrzeug f, long takt)
    {
        int spur = f._spuren[0];
        if (_strecken[spur].Kreuzung >= 0 || f._freigabe >= 0 || takt < f._umwegSperre || (Grund)f._grund == Grund.Vordermann) return false;
        int jetzt = Folge(f, spur, f._s, 0).Weiter, beste = -1, ziel = _strecken[f._ziel].Neben?.Von ?? f._ziel;
        if (jetzt < 0 || _strecken[jetzt].Kreuzung < 0) return false;
        long bestens = long.MaxValue;
        foreach (int w in _strecken[spur].Weiter)
        {
            if (w == jetzt || _netz.Fahrzeit(w, ziel) == int.MaxValue || Platz(_strecken[w].Weiter[0], f) is not null) continue;
            long kosten = _netz.Fahrzeit(w, ziel) + (_strecken[w].Wende ? 10_000_000L : 0);
            if (kosten >= bestens) continue;
            bestens = kosten;
            beste = w;
        }
        if (beste < 0) return false;
        f._umweg = beste;
        f._umwegSperre = takt + 240;
        _ringe++;
        return true;
    }

    internal void Zustand(Ablage a)
    {
        a.Bereich("Verkehr");
        a.Wert(ref _letzteId);
        a.Wert(ref _ohneAusweg);
        a.Wert(ref _ringe);
        a.Zahlen(_sperren);
        a.Liste(_fahrzeuge, static () => new Fahrzeug(), static (f, x) => f.Zustand(x));
    }
}
