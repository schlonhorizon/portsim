using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

/// <summary>Ein fertiges Wegstück: im Inneren eines Bauwerks oder von Tor zu Tor. Gilt für alle Fahrzeuge einer Klasse.</summary>
public sealed class Strecke
{
    public required Stueck[] Stuecke { get; init; }
    public required Lage Von { get; init; }
    public required Lage Nach { get; init; }
    /// <summary>Gefahren wird andersherum und rückwärts.</summary>
    public bool Rueckwaerts { get; init; }
    public required int Laenge { get; init; }
    public required int Kosten { get; init; }
    /// <summary>Was die grobe Schätzung für diese Strecke sagte. Sagt sie nach einem Abriss dasselbe, braucht niemand neu zu suchen.</summary>
    public int Schaetzung { get; init; }
    /// <summary>Wonach gesucht wurde. Über Stufe 0 führt sie über Halteplätze, die dann frei sein müssen.</summary>
    public required Regel Regel { get; init; }
    public bool UeberPlaetze => Regel.Stufe > 0;
    public required Menge Beruehrt { get; init; }
    public Strecke Mit(in Menge beruehrt) => new() { Stuecke = Stuecke, Von = Von, Nach = Nach, Rueckwaerts = Rueckwaerts, Laenge = Laenge, Kosten = Kosten, Schaetzung = Schaetzung, Regel = Regel, Beruehrt = beruehrt, Kasten = Kasten };
    /// <summary>Umgebung des Wegs samt Fahrzeug: Nur was hier gebaut wird, kann ihn stören.</summary>
    public required (int X0, int Y0, int X1, int Y1) Kasten { get; init; }
}

/// <summary>Ein ganzer Weg von Platz zu Platz, zusammengesetzt aus höchstens drei Strecken.</summary>
public sealed class Route
{
    public required Strecke[] Strecken { get; init; }
    public required int Kosten { get; init; }
    /// <summary>Halteplätze, die der Weg berührt, auch Anfang und Ziel.</summary>
    public required Menge Beruehrt { get; init; }
    /// <summary>Ausgeschriebene Wege je Fahrzeugart, solange sie jemand braucht.</summary>
    internal readonly Weg?[] Voll = new Weg?[Fahrzeugart.Anzahl];
    internal bool UeberPlaetze { get { foreach (var s in Strecken) if (s.UeberPlaetze) return true; return false; } }
    internal bool Selbe(Route r)
    {
        if (r.Strecken.Length != Strecken.Length) return false;
        for (int i = 0; i < Strecken.Length; i++) if (r.Strecken[i] != Strecken[i]) return false;
        return true;
    }
    internal bool Gleich(Route r)
    {
        if (r.Strecken.Length != Strecken.Length) return false;
        for (int i = 0; i < Strecken.Length; i++) if (r.Strecken[i].Stuecke != Strecken[i].Stuecke) return false;
        return true;
    }
}

/// <summary>Sagt einer Rechnung im Hintergrund, dass niemand mehr auf sie wartet. Ihr Ergebnis wird dann verworfen, deshalb darf es vom Zeitpunkt abhängen.</summary>
public sealed class Abbruch { public volatile bool Ja; }

/// <summary>
/// Verfahren 1: Jedes Bauwerk bringt die Wege in seinem Inneren mit. Frei gesucht wird nur von Tor zu Tor.
/// Ein Netz gehört zu einer Fassung der Fläche und ändert sich nicht mehr. Nach einem Umbau entsteht ein neues, das alles übernimmt, was der Eingriff nicht berührt.
/// </summary>
public sealed class Netz
{
    public const int Varianten = 2;
    private const int Grenze = 39_000;
    public Flaeche Flaeche { get; }
    private Dictionary<long, Strecke?> _frei = [];
    /// <summary>Je Bauwerk die Strecken im Inneren, in der Reihenfolge von Bauwerk.Innen.</summary>
    private readonly Dictionary<int, Strecke?[]> _innen = [];
    // Je Platz, wie es hinein und hinaus geht: Tornummer und Strecke
    private readonly List<(int Tor, Strecke S)>?[] _hinein = new List<(int, Strecke)>?[Menge.Groesse], _hinaus = new List<(int, Strecke)>?[Menge.Groesse];
    private Dictionary<int, Strecke> _direkt = [];
    /// <summary>Alle Wege, die im Betrieb vorkommen. Steht nach dem Bau fest.</summary>
    private Dictionary<int, Route?[]> _routen = [];
    /// <summary>Was darüber hinaus gefragt wird.</summary>
    private readonly Dictionary<int, Route?[]> _seltene = [];
    /// <summary>Paare, für die der Umweg über die Tore zu lang war und die deshalb einen eigenen Weg haben.</summary>
    private Dictionary<int, Strecke> _eigen = [];

    /// <summary>Zähler für den Bericht: neu gerechnete, übernommene und unmögliche Strecken.</summary>
    public int Gerechnet { get; private set; }
    public int Uebernommen { get; private set; }
    public int Unmoeglich { get; private set; }
    public int Geprueft { get; private set; }
    public int Strecken => _frei.Count + Innenstrecken;
    private int Innenstrecken { get { int n = 0; foreach (var w in Flaeche.Werke) n += w.Innen.Count; return n; } }

    /// <summary>Tore haben feste Nummern: Bauwerk mal 256 plus Stelle.</summary>
    private static int Tornummer(Bauwerk w, int tor) => w.Nummer * 256 + tor;
    private static long Schluessel(int von, int nach) => (long)von << 32 | (uint)nach;

    private sealed class Arbeit
    {
        public required Bauwerk Werk;
        /// <summary>Innen: Stelle in Bauwerk.Innen je Start. Außen: Tornummer je Start.</summary>
        public readonly List<int> Starts = [];
        public readonly List<Lage> Lagen = [];
        /// <summary>Was es bisher gab: Nach einem Abriss wird nur gesucht, wenn es kürzer gehen könnte.</summary>
        public readonly List<Strecke?> Bisher = [];
        public Lage Ziel;
        public int Klasse, Zieltor = -1, Zielplatz = -1;
        public bool Innen;
        public Strecke?[] Ergebnis = [];
        public int Aufwand => Lagen.Count + 8;
    }

    private Netz(Flaeche f)
    {
        Flaeche = f;
        foreach (var p in f.Alle) if (Stammplatz(p)) _staemme.Setze(p.Nummer);
    }

    /// <summary>Lage des gemeinsamen Bezugspunkts auf einem Platz. Hinein zählt die Zugmaschine, hinaus der längere Lkw, der Unterschied sind 75 cm geradeaus.</summary>
    private static Lage Platzlage(Halteplatz p, int klasse, bool hinaus) => p.Lage(klasse != Fahrzeugart.Gespann ? Fahrzeugart.Suchart(klasse) : Fahrzeugart.Alle[hinaus ? Fahrzeugart.Lkw : Fahrzeugart.Zug]);

    private static int Klasse(Halteplatz p) => p.Klasse;

    /// <summary>Von Stellplatz zu Stellplatz fährt niemand.</summary>
    public static bool Gebraucht(Halteplatz x, Halteplatz y) => x != y && (x.Arten & y.Arten) != 0 && x.Art != Platzart.Ausfahrt && y.Art != Platzart.Einfahrt
        && !(x.Art == y.Art && x.Art is Platzart.Stellplatz or Platzart.Heim or Platzart.Kranschlange or Platzart.Kran) && !(x.Art == Platzart.Kran && y.Art == Platzart.Kranschlange);

    /// <param name="alt">Netz der Fassung davor. Ohne wird alles gerechnet.</param>
    public static Netz Baue(Flaeche f, ILaeufer laeufer, Netz? alt = null, Bauwerk? dazu = null, Bauwerk? weg = null)
    {
        var n = new Netz(f);
        var arbeiten = new List<Arbeit>();
        var zuPruefen = new List<(Strecke S, int Klasse, Bauwerk? Werk, int I, long Schluessel)>();
        var hier = dazu != null ? Flaeche.Kasten(dazu) : default;
        var dort = weg != null ? Flaeche.Kasten(weg) : default;
        var wegPlaetze = new Menge();
        if (weg != null) foreach (var p in weg.Plaetze) wegPlaetze.Setze(p.Nummer);

        // 1. Im Inneren der Bauwerke
        foreach (var w in f.Werke)
        {
            var neu = new Strecke?[w.Innen.Count];
            n._innen[w.Nummer] = neu;
            Strecke?[]? bisher = null;
            if (alt != null && w != dazu) alt._innen.TryGetValue(w.Nummer, out bisher);
            var gruppen = new Dictionary<int, Arbeit>();
            for (int i = 0; i < w.Innen.Count; i++)
            {
                var weg1 = w.Innen[i];
                if (bisher != null && (weg == null || (bisher[i] is { } x ? !Lohnt(x, dort) : !Nahe(w, dort))))
                {
                    neu[i] = bisher[i];
                    if (neu[i] is { } s && weg != null) neu[i] = Ohne(s);
                    else if (neu[i] is { } s2 && dazu != null && Trifft(s2.Kasten, hier)) { zuPruefen.Add((s2, KlasseVon(w, weg1), w, i, 0)); continue; }
                    n.Uebernommen++;
                    continue;
                }
                Innenarbeit(w, i, gruppen, arbeiten, bisher?[i]);
            }
        }

        // 2. Von Tor zu Tor
        var aussen = new Dictionary<int, Arbeit>();
        var (rein, raus) = (new List<(Bauwerk W, int Tor, Tor T)>(), new List<(Bauwerk W, int Tor, Tor T)>());
        foreach (var w in f.Werke) for (int i = 0; i < w.Tore.Count; i++) if (!w.Tore[i].Reserve) (w.Tore[i].Hinein ? rein : raus).Add((w, i, w.Tore[i]));
        Verbinde(raus, rein);
        Erledige();

        // 3. Wer über die gewöhnlichen Tore nicht zu erreichen ist, bekommt eigene Wege bis vor seinen Platz
        var (rein2, raus2) = (new List<(Bauwerk W, int Tor, Tor T)>(), new List<(Bauwerk W, int Tor, Tor T)>());
        n.Reserven(raus, rein, raus2, rein2);
        if (rein2.Count + raus2.Count > 0)
        {
            Verbinde(raus, rein2);
            rein.AddRange(rein2);
            Verbinde(raus2, rein);
            Erledige();
        }
        n.Verknuepfe();
        n.Setze1(laeufer, alt, dazu, weg, hier, dort, Ohne);
        return n;

        void Verbinde(List<(Bauwerk W, int Tor, Tor T)> vonTore, List<(Bauwerk W, int Tor, Tor T)> nachTore)
        {
            foreach (var (wz, iz, tz) in nachTore)
            {
                int nach = Tornummer(wz, iz);
                foreach (var (wv, iv, tv) in vonTore)
                {
                    if (tv.Klasse != tz.Klasse) continue;
                    long s = Schluessel(Tornummer(wv, iv), nach);
                    Strecke? da = null;
                    if (alt != null && alt._frei.TryGetValue(s, out da) && (weg == null || da != null && !Lohnt(da, dort)))
                    {
                        n._frei[s] = weg != null ? Ohne(da!) : da;
                        if (da != null && dazu != null && Trifft(da.Kasten, hier)) zuPruefen.Add((da, tz.Klasse, null, 0, s)); else n.Uebernommen++;
                        continue;
                    }
                    Aussenarbeit(s, tz.Klasse, tv.Lage, tz.Lage, da);
                }
            }
        }

        void Aussenarbeit(long s, int klasse, in Lage von, in Lage nach, Strecke? bisher)
        {
            int tor = (int)(s & 0xFFFFFFFF);
            if (!aussen.TryGetValue(tor, out var a))
            {
                aussen[tor] = a = new Arbeit { Werk = f.Werk(tor / 256)!, Klasse = klasse, Zieltor = tor, Ziel = nach };
                arbeiten.Add(a);
            }
            a.Starts.Add((int)(s >> 32));
            a.Lagen.Add(von);
            // Kommt zugleich etwas Neues dazu, das er kreuzt, gilt der alte Weg nicht mehr
            a.Bisher.Add(bisher == null || dazu != null && Trifft(bisher.Kasten, hier) ? null : Ohne(bisher));
        }

        // Platznummern werden wieder vergeben. Wer die alten Plätze berührt hat, darf sich nicht an die Nummern erinnern.
        Strecke Ohne(Strecke s)
        {
            if (!s.Beruehrt.Trifft(wegPlaetze)) return s;
            var m = s.Beruehrt;
            foreach (var p in weg!.Plaetze) m.Loesche(p.Nummer);
            return s.Mit(m);
        }

        void Erledige()
        {
            // Was in der Nähe des Neuen liegt, einmal abfahren. Gilt es nicht mehr, kommt es zur Arbeit dazu.
            var gilt = new Strecke?[zuPruefen.Count];
            const int je = 32;
            laeufer.Alle((zuPruefen.Count + je - 1) / je, (k, bank) =>
            {
                var su = new Suche(f, bank);
                for (int i = k * je; i < Math.Min(zuPruefen.Count, (k + 1) * je); i++)
                {
                    var (s, klasse, _, _, _) = zuPruefen[i];
                    var art = Fahrzeugart.Suchart(klasse);
                    if (!su.Gilt(art, s.Regel, s.Von, s.Stuecke, hier)) continue;
                    // Führt sie jetzt über neue Halteplätze?
                    gilt[i] = dazu!.Plaetze.Count == 0 ? s : MitNeuen(f, art, s, hier, bank);
                }
            });
            n.Geprueft += zuPruefen.Count;
            var gruppen = new Dictionary<int, Arbeit>();
            for (int i = 0; i < zuPruefen.Count; i++)
            {
                var (s, klasse, w, stelle, schluessel) = zuPruefen[i];
                if (gilt[i] is { } gut)
                {
                    n.Uebernommen++;
                    if (w != null) n._innen[w.Nummer][stelle] = gut; else n._frei[schluessel] = gut;
                    continue;
                }
                if (w != null) { n._innen[w.Nummer][stelle] = null; Innenarbeit(w, stelle, gruppen, arbeiten, null); }
                else Aussenarbeit(schluessel, klasse, s.Von, s.Nach, null);
            }
            // Rechnen, das Aufwendigste zuerst
            arbeiten.Sort((a, b) => a.Aufwand != b.Aufwand ? b.Aufwand.CompareTo(a.Aufwand) : a.Innen != b.Innen ? a.Innen.CompareTo(b.Innen) : Ordnung(a).CompareTo(Ordnung(b)));
            laeufer.Alle(arbeiten.Count, (i, bank) => Rechne(f, arbeiten[i], bank));
            foreach (var a in arbeiten)
                for (int i = 0; i < a.Starts.Count; i++)
                {
                    n.Gerechnet++;
                    if (a.Ergebnis[i] == null) n.Unmoeglich++;
                    if (a.Innen) n._innen[a.Werk.Nummer][a.Starts[i]] = a.Ergebnis[i]; else n._frei[Schluessel(a.Starts[i], a.Zieltor)] = a.Ergebnis[i];
                }
            arbeiten.Clear();
            aussen.Clear();
            zuPruefen.Clear();
        }

        static long Ordnung(Arbeit a) => (long)a.Werk.Nummer << 32 | (uint)(a.Zieltor >= 0 ? a.Zieltor : 1_000_000 + a.Zielplatz);
    }

    /// <summary>Sucht die Ersatztore aller Plätze, zu denen oder von denen über die gewöhnlichen Tore nicht jeder kommt.</summary>
    private void Reserven(List<(Bauwerk W, int Tor, Tor T)> raus, List<(Bauwerk W, int Tor, Tor T)> rein, List<(Bauwerk W, int Tor, Tor T)> raus2, List<(Bauwerk W, int Tor, Tor T)> rein2)
    {
        var offen = new HashSet<int>();
        foreach (var (wz, iz, tz) in rein)
            foreach (var (wv, iv, tv) in raus)
                if (wz != wv && tv.Klasse == tz.Klasse && _frei[Schluessel(Tornummer(wv, iv), Tornummer(wz, iz))] != null) { offen.Add(Tornummer(wz, iz)); offen.Add(Tornummer(wv, iv)); }
        // Es reicht nicht, dass irgendwer hinkommt. Fehlt auch nur einer, der anderswo hinkommt, braucht der Platz sein Ersatztor.
        var halb = new List<int>();
        foreach (var (wz, iz, tz) in rein)
            foreach (var (wv, iv, tv) in raus)
                if (wz != wv && tv.Klasse == tz.Klasse && offen.Contains(Tornummer(wz, iz)) && offen.Contains(Tornummer(wv, iv)) && _frei[Schluessel(Tornummer(wv, iv), Tornummer(wz, iz))] == null) { halb.Add(Tornummer(wz, iz)); halb.Add(Tornummer(wv, iv)); }
        foreach (int t in halb) offen.Remove(t);
        foreach (var w in Flaeche.Werke)
        {
            var innen = _innen[w.Nummer];
            for (int t = 0; t < w.Tore.Count; t++)
            {
                if (!w.Tore[t].Reserve) continue;
                bool geht = false;
                for (int i = 0; i < innen.Length && !geht; i++)
                {
                    var iw = w.Innen[i];
                    var (tor, platz) = w.Tore[t].Hinein ? (iw.Von, iw.Nach) : (iw.Nach, iw.Von);
                    geht = innen[i] != null && tor < 0 && platz >= 0 && w.Plaetze[platz].Nummer == w.Tore[t].Platz && offen.Contains(Tornummer(w, -tor - 1));
                }
                if (!geht) (w.Tore[t].Hinein ? rein2 : raus2).Add((w, t, w.Tore[t]));
            }
        }
    }

    private static int KlasseVon(Bauwerk w, Innenweg i) => i.Von < 0 ? w.Tore[-i.Von - 1].Klasse : Klasse(w.Plaetze[i.Von]);

    private static void Innenarbeit(Bauwerk w, int stelle, Dictionary<int, Arbeit> gruppen, List<Arbeit> arbeiten, Strecke? bisher)
    {
        var iw = w.Innen[stelle];
        // Rückwärts einsetzen heißt: den Weg hinaus rechnen und umdrehen
        var (von, nach) = iw.Rueckwaerts ? (iw.Nach, iw.Von) : (iw.Von, iw.Nach);
        int klasse = KlasseVon(w, iw), k = w.Nummer * 1024 + nach + 512;
        if (!gruppen.TryGetValue(k, out var a))
        {
            gruppen[k] = a = new Arbeit { Werk = w, Innen = true, Klasse = klasse, Zielplatz = nach < 0 ? nach : w.Plaetze[nach].Nummer, Ziel = nach < 0 ? w.Tore[-nach - 1].Lage : Platzlage(w.Plaetze[nach], klasse, false) };
            arbeiten.Add(a);
        }
        a.Starts.Add(stelle);
        a.Bisher.Add(bisher);
        a.Lagen.Add(von < 0 ? w.Tore[-von - 1].Lage : Platzlage(w.Plaetze[von], klasse, true));
    }

    private static bool Trifft(in (int X0, int Y0, int X1, int Y1) a, in (int X0, int Y0, int X1, int Y1) b) => a.X0 < b.X1 && b.X0 < a.X1 && a.Y0 < b.Y1 && b.Y0 < a.Y1;

    /// <summary>Könnte der Weg kürzer werden, wenn er durch das frei gewordene Stück ginge? Gerechnet mit Luftlinien, also nie zu knapp.</summary>
    private static bool Lohnt(Strecke s, in (int X0, int Y0, int X1, int Y1) k)
    {
        return s.UeberPlaetze && Trifft(s.Kasten, k) || Weit(s.Von, k) + Weit(s.Nach, k) < s.Laenge;
        static long Weit(in Lage l, in (int X0, int Y0, int X1, int Y1) k)
        {
            long dx = Math.Max(0, Math.Max(k.X0 - l.X, l.X - k.X1)), dy = Math.Max(0, Math.Max(k.Y0 - l.Y, l.Y - k.Y1));
            return Zahl.Wurzel(dx * dx + dy * dy);
        }
    }

    private static bool Nahe(Bauwerk w, in (int X0, int Y0, int X1, int Y1) k)
    {
        var (x0, y0, x1, y1) = Flaeche.Kasten(w);
        return Trifft((x0 - 40_000, y0 - 40_000, x1 + 40_000, y1 + 40_000), k);
    }

    // ---------------------------------------------------------------- Eine Arbeit: ein Ziel, mehrere Starts

    /// <summary>Hier steht ein eigenes Fahrzeug, wenn es nichts zu tun hat.</summary>
    private static bool Stammplatz(Halteplatz p) => p.Art == Platzart.Heim || p.Art == Platzart.Stellplatz && p.Nimmt(Fahrzeugart.Zug);

    private static void Rechne(Flaeche f, Arbeit a, Werkbank bank)
    {
        var art = Fahrzeugart.Suchart(a.Klasse);
        var su = new Suche(f, bank);
        a.Ergebnis = new Strecke?[a.Lagen.Count];
        var offen = new List<int>();
        for (int i = 0; i < a.Lagen.Count; i++)
        {
            // Steht der Start schon genau vor dem Ziel, geht es einfach geradeaus
            var (v, z) = (a.Lagen[i], a.Ziel);
            long dx = z.X - v.X, dy = z.Y - v.Y, c = Zahl.Cos(v.Richtung), s = Zahl.Sin(v.Richtung);
            int laengs = (int)(dx * c + dy * s >> Zahl.Bits), quer = (int)(dy * c - dx * s >> Zahl.Bits);
            if (a.Innen && v.Richtung == z.Richtung && Math.Abs(quer) < 5 && laengs is >= -760 and < 1000) a.Ergebnis[i] = Fertig(f, art, v, z, laengs > 20 ? [new Stueck(laengs, 0, false)] : [], false, Ausnahmen(f, a, i, -1), bank);
            else if (f.Verbunden(a.Klasse, v.X, v.Y, z.X, z.Y)) offen.Add(i);
        }
        var ziel = a.Innen ? new Tor(a.Klasse, true, 0, 0, 0) : f.Werk(a.Zieltor / 256)!.Tore[a.Zieltor % 256];
        var anfahrt = a.Innen && a.Werk.Art == Werkart.Parkplatz && a.Zielplatz >= 0 || ziel.Platz >= 0 && f.Platz(ziel.Platz).Art == Platzart.Stellplatz ? Anfahrt.Schraeg : ziel.Spur ? Anfahrt.Spur : Anfahrt.Frei;
        // Zuerst um alle Plätze herum, sonst über sie hinweg: Dann müssen sie frei sein, wenn jemand vorbeiwill.
        // Stammplätze sind fast immer besetzt, über sie geht es nur, wenn gar nichts anderes bleibt.
        int umsonst = 0, fehl = 0;
        Menge ausserHeimen = default;
        bool heime = false;
        foreach (var p in f.Alle) if (Stammplatz(p)) heime = true; else ausserHeimen.Setze(p.Nummer);
        for (int runde = 0; runde < 6 && offen.Count > 0; runde++)
        {
            // Hat die Suche nur aufgegeben, bekommt sie am Ende noch einmal alle Zeit. Sonst fehlte ein Weg, den es gibt.
            int stufe = runde < 3 ? runde : runde - 3;
            bool geduldig = runde >= 3;
            if (geduldig) { if (a.Innen || fehl == 0) break; umsonst = 0; }
            if (stufe == 1 && !heime) continue;
            var regeln = new Regel[offen.Count];
            var alle = new Regel(stufe);
            var lagen = new Lage[offen.Count];
            for (int i = 0; i < lagen.Length; i++)
            {
                lagen[i] = a.Lagen[offen[i]];
                regeln[i] = stufe < 2 ? Ausnahmen(f, a, offen[i], ziel.Platz) : alle;
                if (stufe < 2 && a.Innen && a.Klasse == Fahrzeugart.KlassePortal) regeln[i] = regeln[i] with { ImFeld = true };
                if (stufe == 1)
                {
                    var auch = regeln[i].Ohne;
                    auch.Vereinige(ausserHeimen);
                    // Über das, was er gleich holt oder gerade gebracht hat, kommt der Portalhubwagen draußen nicht hinweg
                    if (!a.Innen) { Unter(f, a.Zieltor, ref auch); Unter(f, a.Starts[offen[i]], ref auch); }
                    regeln[i] = regeln[i] with { Stufe = 1, Ohne = auch };
                }
                var (o, d) = (alle.Ohne, alle.Dicht);
                o.Vereinige(regeln[i].Ohne);
                d.Vereinige(regeln[i].Dicht);
                alle = alle with { Ohne = o, Dicht = d, ImFeld = a.Innen && a.Klasse == Fahrzeugart.KlassePortal };
            }
            if (stufe == 2) for (int i = 0; i < regeln.Length; i++) regeln[i] = regeln[i] with { ImFeld = alle.ImFeld };
            su.Stelle(art, regeln[0]);
            if (!su.Offen(a.Ziel)) continue;
            su.Zu(art, a.Ziel, anfahrt, alle, lagen);
            int uebrig = 0;
            // Waren schon beim ersten Mal alle vergeblich, reicht beim zweiten ein Versuch
            if (!geduldig) umsonst = umsonst >= 3 ? 2 : 0;
            for (int q = 0; q < lagen.Length; q++)
            {
                int i = offen[q];
                su.Stelle(art, regeln[q]);
                // Wird es durch den Abriss nicht kürzer, bleibt alles beim Alten
                if (a.Bisher[i] is { } b && b.Regel.Stufe == stufe && su.Rest(lagen[q].X, lagen[q].Y, lagen[q].Richtung) >= b.Schaetzung - b.Schaetzung / 50 - 1000) { a.Ergebnis[i] = b; continue; }
                // Kommt keiner von mehreren Seiten an, ist das Ziel zugebaut
                var st = umsonst >= 3 || !su.Passt(a.Lagen[i].X, a.Lagen[i].Y, a.Lagen[i].Richtung, a.Lagen[i].Hinten) ? null : su.Von(a.Lagen[i], Grenze, geduldig ? 40_000 : umsonst > 0 || fehl >= 3 ? 4000 : 14_000);
                // Nach drei Fehlschlägen weniger Geduld, auch wenn andere ankamen. Sonst hält ein halb zugebautes Ziel alles auf.
                // Der alte Weg gilt noch. Ein kürzerer in einer schlechteren Stufe führt über Plätze, auf denen jemand steht.
                if (st == null && a.Bisher[i] is { } alt && alt.Regel.Stufe <= stufe) { a.Ergebnis[i] = alt; continue; }
                if (st == null) { offen[uebrig++] = i; if (su.Aufgegeben) fehl++; if (su.Aufgegeben && umsonst >= 0) umsonst++; continue; }
                umsonst = -1000;
                a.Ergebnis[i] = Fertig(f, art, a.Lagen[i], a.Ziel, st, a.Innen && a.Werk.Innen[a.Starts[i]].Rueckwaerts, regeln[q], bank, su.Rest(lagen[q].X, lagen[q].Y, lagen[q].Richtung));
            }
            offen.RemoveRange(uebrig, offen.Count - uebrig);
        }
    }

    /// <summary>Nimmt die Plätze wieder heraus, über denen der Portalhubwagen steht, wenn er durch dieses Tor hinein- oder herausgefahren ist.</summary>
    private static void Unter(Flaeche f, int tornummer, ref Menge ohne)
    {
        var w = f.Werk(tornummer / 256)!;
        int tor = -(tornummer % 256) - 1;
        foreach (var iw in w.Innen)
        {
            int platz = iw.Von == tor ? iw.Nach : iw.Nach == tor ? iw.Von : -1;
            if (platz < 0) continue;
            var p = w.Plaetze[platz];
            if (p.Art == Platzart.Ueber) ohne.Loesche(p.Partner); else if (p.Art == Platzart.Boden) ohne.Loesche(p.Nummer);
        }
    }

    /// <summary>
    /// Um diese Plätze muss ein Weg nicht herum: um Start und Ziel und um alle, die nie zugleich mit ihnen besetzt sind.
    /// In einer engen Spur, in der die Plätze hintereinander liegen, geht es nur über die anderen.
    /// </summary>
    private static Regel Ausnahmen(Flaeche f, Arbeit a, int stelle, int zielplatz)
    {
        Menge ohne = default, dicht = default;
        void Eigen(int nr)
        {
            var p = f.Platz(nr);
            // Draußen muss der Portalhubwagen um das herum, was er gleich abholt. Darüber geht es erst auf den letzten geraden Metern.
            if (!a.Innen && p.Art is Platzart.Ueber or Platzart.Boden && !a.Innen) return;
            ohne.Setze(nr);
            ohne.Vereinige(p.Konflikt);
            Arbeitsplaetze(f, p, ref ohne);
            if (p.Art == Platzart.Stapler) dicht.Setze(p.Partner);
            if (p.Art == Platzart.Ueber) ohne.Setze(p.Partner);
        }
        if (zielplatz >= 0) Eigen(zielplatz);
        if (a.Innen)
        {
            var iw = a.Werk.Innen[a.Starts[stelle]];
            if (iw.Von >= 0) Eigen(a.Werk.Plaetze[iw.Von].Nummer);
            if (iw.Nach >= 0) Eigen(a.Werk.Plaetze[iw.Nach].Nummer);
            if (a.Werk.Hintereinander) foreach (var p in a.Werk.Plaetze) ohne.Setze(p.Nummer);
        }
        else if (f.Werk(a.Starts[stelle] / 256)!.Tore[a.Starts[stelle] % 256] is { Platz: >= 0 } start) Eigen(start.Platz);
        return new Regel(0, ohne, dicht, ImFeld: a.Innen && a.Klasse == Fahrzeugart.KlassePortal);
    }

    /// <summary>
    /// Die Plätze des Radladers an einer Halde liegen dicht beieinander, er wechselt zwischen ihnen hin und her.
    /// Zählten sie als Hindernis, fände sich nur ein Weg über alles hinweg, auch über die Ladeplätze der Lkw.
    /// </summary>
    private static void Arbeitsplaetze(Flaeche f, Halteplatz p, ref Menge ohne)
    {
        if (p.Art is Platzart.Schaufel or Platzart.Kippen) foreach (var q in f.Werk(p.Werk)!.Plaetze) if (q.Art is Platzart.Schaufel or Platzart.Kippen) ohne.Setze(q.Nummer);
    }

    /// <summary>
    /// Über welche Plätze führt die Strecke? Abgefahren wird sie mit derselben Rechnung wie die Fahrt selbst und mit jedem Fahrzeug, das sie benutzt:
    /// Ihre Anhänger sind verschieden lang und schwenken verschieden weit. Fehlte hier ein Platz, den eins davon am Rand streift,
    /// dann hielte niemand ihn frei, und der Weg wäre trotzdem versperrt.
    /// </summary>
    /// <param name="kasten">Nur hier nachsehen, null heißt überall.</param>
    private static void Beruehre(Flaeche f, Fahrzeugart a, in Lage von, in Lage nach, IReadOnlyList<Stueck> stuecke, (int X0, int Y0, int X1, int Y1)? kasten, Werkbank bank, ref Menge beruehrt)
    {
        const int je = 3, zugabe = 20;
        foreach (var art in Fahrzeugart.Alle)
        {
            if (art.Klasse != a.Klasse) continue;
            var lagen = bank.Abfahrt.Abfahren(art, von, nach, stuecke);
            for (int i = 0; i < lagen.Count; i = i == lagen.Count - 1 ? lagen.Count : Math.Min(lagen.Count - 1, i + je))
            {
                var l = lagen[i].Lage;
                if (kasten is { } k && (l.X < k.X0 || l.X > k.X1 || l.Y < k.Y0 || l.Y > k.Y1) || !f.PlaetzeNah(l.X, l.Y)) continue;
                bank.Raster.Clear();
                f.Raster(art, l, Weg.Rand + zugabe, bank.Raster);
                foreach (int c in bank.Raster) f.Belege(c, ref beruehrt);
            }
        }
    }

    private static Strecke Fertig(Flaeche f, Fahrzeugart a, in Lage von, in Lage nach, List<Stueck> stuecke, bool rueckwaerts, Regel regel, Werkbank bank, int schaetzung = 0)
    {
        int x = von.X, y = von.Y, r = von.Richtung, h = von.Hinten, lang = 0, kosten = 0, x0 = x, x1 = x, y0 = y, y1 = y;
        var beruehrt = new Menge();
        Beruehre(f, a, von, nach, stuecke, null, bank, ref beruehrt);
        foreach (var st in stuecke)
        {
            int n = Math.Max(1, st.Laenge / 500), gewesen = 0, gedreht = 0;
            for (int i = 1; i <= n; i++)
            {
                int l = (int)((long)st.Laenge * i / n), d = (int)((long)st.Drehung * i / n);
                (x, y, r, h) = Suche.Weiter(a, x, y, r, h, new Stueck(l - gewesen, d - gedreht, st.Zurueck));
                int achtel = (r + 4096 & 65535) >> 13, g = (y + Flaeche.Rand) / 1000 * f.GrobSpalten + (x + Flaeche.Rand) / 1000;
                kosten += (l - gewesen) * (100 + f.Aufschlag[g * 8 + achtel] + (st.Zurueck ? a.Rueckaufschlag : 0)) / 100;
                (gewesen, gedreht) = (l, d);
                (x0, x1, y0, y1) = (Math.Min(x0, x), Math.Max(x1, x), Math.Min(y0, y), Math.Max(y1, y));
            }
            lang += st.Laenge;
        }
        const int um = 15_000;
        return new Strecke
        {
            Stuecke = stuecke.ToArray(), Von = von, Nach = nach, Rueckwaerts = rueckwaerts, Laenge = lang, Kosten = rueckwaerts ? kosten * 3 + 5000 : kosten, Regel = regel, Schaetzung = schaetzung,
            Beruehrt = beruehrt, Kasten = (x0 - um, y0 - um, x1 + um, y1 + um),
        };
    }

    /// <summary>Führt eine Strecke jetzt über neue Halteplätze? Nachgesehen wird nur im Kasten des Neuen.</summary>
    private static Strecke MitNeuen(Flaeche f, Fahrzeugart a, Strecke s, in (int X0, int Y0, int X1, int Y1) k, Werkbank bank)
    {
        const int um = 16_000;
        var beruehrt = s.Beruehrt;
        Beruehre(f, a, s.Von, s.Nach, s.Stuecke, (k.X0 - um, k.Y0 - um, k.X1 + um, k.Y1 + um), bank, ref beruehrt);
        return Flaeche.Gleich(beruehrt, s.Beruehrt) ? s : s.Mit(beruehrt);
    }

    // ---------------------------------------------------------------- Nachbessern

    /// <summary>Setzt alle Wege zusammen und merkt sich, bei welchen Paaren es vielleicht deutlich kürzer ginge.</summary>
    private void Setze1(ILaeufer laeufer, Netz? alt, Bauwerk? dazu, Bauwerk? weg, (int X0, int Y0, int X1, int Y1) hier, (int X0, int Y0, int X1, int Y1) dort, Func<Strecke, Strecke> ohne)
    {
        var f = Flaeche;
        // 1. Was es schon gab, bleibt, soweit es noch gilt
        if (alt != null)
        {
            var pruefen = new List<(int S, Strecke W, int Klasse)>();
            foreach (var x in f.Alle)
                foreach (var y in f.Alle)
                {
                    int s = x.Nummer * Menge.Groesse + y.Nummer;
                    if (dazu != null && (x.Werk == dazu.Nummer || y.Werk == dazu.Nummer) || !alt._eigen.TryGetValue(s, out var w)) continue;
                    if (dazu != null && Trifft(w.Kasten, hier)) pruefen.Add((s, w, Klasse(x))); else _eigen[s] = weg != null ? ohne(w) : w;
                }
            var gut = new Strecke?[pruefen.Count];
            const int je = 16;
            laeufer.Alle((pruefen.Count + je - 1) / je, (k, bank) =>
            {
                var su = new Suche(f, bank);
                for (int i = k * je; i < Math.Min(pruefen.Count, (k + 1) * je); i++)
                {
                    var (_, w, klasse) = pruefen[i];
                    var art = Fahrzeugart.Suchart(klasse);
                    if (su.Gilt(art, w.Regel, w.Von, w.Stuecke, hier)) gut[i] = dazu!.Plaetze.Count == 0 ? w : MitNeuen(f, art, w, hier, bank);
                }
            });
            for (int i = 0; i < gut.Length; i++) if (gut[i] is { } g) _eigen[pruefen[i].S] = g;
        }

        // 2. Zusammensetzen und verdächtige Paare sammeln. Nach einem Umbau sind das die, deren Weg sich geändert hat oder kürzer werden könnte,
        // und alle, bei denen zum Nachbessern noch keine Zeit war.
        var offenAlt = new HashSet<int>();
        if (alt != null) foreach (var a in alt._offen) foreach (var (s, _, _) in a.Paare) offenAlt.Add(s);
        var alle = new (int S, Route?[] R)[f.Alle.Count][];
        var listen = new List<(int, Halteplatz, int)>?[f.Alle.Count * Fahrzeugart.Klassen];
        laeufer.Alle(f.Alle.Count, (i, _) =>
        {
            var y = f.Alle[i];
            var hin = new List<(int, Route?[])>();
            foreach (var x in f.Alle)
            {
                if (!Gebraucht(x, y)) continue;
                int s = x.Nummer * Menge.Groesse + y.Nummer;
                var r = Setze(x.Nummer, y.Nummer);
                // Unveränderte Wege behalten ihr Objekt und damit alles, was schon ausgeschrieben ist
                Route?[]? bisher = null;
                if (alt != null && alt._routen.TryGetValue(s, out bisher)) for (int v = 0; v < Varianten; v++) if (r[v] != null && bisher[v] != null && r[v]!.Selbe(bisher[v]!)) r[v] = bisher[v];
                hin.Add((s, r));
                bool neu = bisher == null || dazu != null && (x.Werk == dazu.Nummer || y.Werk == dazu.Nummer) || offenAlt.Contains(s) || r[0] == null != (bisher[0] == null) || r[0] != null && !r[0]!.Gleich(bisher[0]!);
                // Über Stapel, Container am Boden und Lkw führen nur die mitgebrachten geraden Wege
                if (x.Art is Platzart.Feld or Platzart.Boden or Platzart.Ueber || y.Art is Platzart.Feld or Platzart.Boden or Platzart.Ueber) continue;
                if (r[0] is not { } da) { if (!neu && weg == null) continue; }
                else
                {
                    int lang = 0;
                    foreach (var t in da.Strecken) lang += t.Laenge;
                    if (!neu && (weg == null || Weit(x, dort) + Weit(y, dort) >= lang)) continue;
                    long dx = x.X - y.X, dy = x.Y - y.Y;
                    if (!da.UeberPlaetze && Zahl.Wurzel(dx * dx + dy * dy) * 108 / 100 + 10_000 > lang) continue;
                }
                int klasse = Klasse(x);
                if (f.Verbunden(klasse, x.X, x.Y, y.X, y.Y)) (listen[i * Fahrzeugart.Klassen + klasse] ??= []).Add((s, x, r[0]?.Kosten ?? int.MaxValue));
            }
            alle[i] = hin.ToArray();
        });
        for (int i = 0; i < alle.Length; i++)
        {
            foreach (var (s, r) in alle[i]) _routen[s] = r;
            for (int k = 0; k < Fahrzeugart.Klassen; k++) if (listen[i * Fahrzeugart.Klassen + k] is { } liste) _offen.Add((f.Alle[i], k, liste));
        }

        static long Weit(Halteplatz p, in (int X0, int Y0, int X1, int Y1) k)
        {
            long dx = Math.Max(0, Math.Max(k.X0 - p.X, p.X - k.X1)), dy = Math.Max(0, Math.Max(k.Y0 - p.Y, p.Y - k.Y1));
            return Zahl.Wurzel(dx * dx + dy * dy);
        }
    }

    private readonly List<(Halteplatz Nach, int Klasse, List<(int S, Halteplatz Von, int Kosten)> Paare)> _offen = [];
    /// <summary>So viele Paare könnten kürzere Wege bekommen.</summary>
    public int Offen { get { int n = 0; foreach (var a in _offen) n += a.Paare.Count; return n; } }

    /// <summary>
    /// Liegen die Tore ungünstig, etwa dicht am Zaun, macht der zusammengesetzte Weg Schleifen.
    /// Wo die Schätzung sagt, dass es deutlich kürzer geht, wird das Paar zusätzlich einzeln gesucht. Ergebnis ist ein neues Netz, das alte bleibt, wie es ist.
    /// </summary>
    public Netz Bessere(ILaeufer laeufer, Abbruch? abbruch = null)
    {
        var n = new Netz(Flaeche) { Gerechnet = Gerechnet, Uebernommen = Uebernommen, Unmoeglich = Unmoeglich, Geprueft = Geprueft };
        foreach (var w in Flaeche.Werke) n._innen[w.Nummer] = _innen[w.Nummer];
        n._frei = _frei;
        n._direkt = _direkt;
        Array.Copy(_hinein, n._hinein, _hinein.Length);
        Array.Copy(_hinaus, n._hinaus, _hinaus.Length);
        n._eigen = new Dictionary<int, Strecke>(_eigen);
        n._routen = new Dictionary<int, Route?[]>(_routen);
        n.Bessere1(laeufer, _offen, abbruch);
        return n;
    }

    private void Bessere1(ILaeufer laeufer, List<(Halteplatz Nach, int Klasse, List<(int S, Halteplatz Von, int Kosten)> Paare)> offen, Abbruch? abbruch)
    {
        var f = Flaeche;
        var arbeiten = new List<(Halteplatz Nach, int Klasse, List<(int S, Halteplatz Von, int Kosten)> Paare)>(offen);
        arbeiten.Sort((a, b) => a.Paare.Count != b.Paare.Count ? b.Paare.Count.CompareTo(a.Paare.Count) : a.Nach.Nummer != b.Nach.Nummer ? a.Nach.Nummer.CompareTo(b.Nach.Nummer) : a.Klasse.CompareTo(b.Klasse));

        var fertig = new List<(int S, Strecke W)>[arbeiten.Count];
        laeufer.Alle(arbeiten.Count, (i, bank) => fertig[i] = Suche1(f, arbeiten[i].Nach, arbeiten[i].Klasse, arbeiten[i].Paare, bank, abbruch));
        foreach (var a in arbeiten) Verdaechtig += a.Paare.Count;
        foreach (var liste in fertig)
            foreach (var (s, w) in liste)
            {
                _eigen[s] = w;
                _routen[s] = Setze(s / Menge.Groesse, s % Menge.Groesse);
                Gebessert++;
            }
    }

    /// <summary>Zähler für den Bericht: Paare, bei denen nachgesehen wurde, und solche, die einen eigenen Weg bekamen.</summary>
    public int Verdaechtig { get; private set; }
    public int Gebessert { get; private set; }
    public int Eigene => _eigen.Count;

    private static List<(int S, Strecke W)> Suche1(Flaeche f, Halteplatz nach, int klasse, List<(int S, Halteplatz Von, int Kosten)> paare, Werkbank bank, Abbruch? abbruch)
    {
        if (abbruch?.Ja == true) return [];
        var ergebnis = new List<(int, Strecke)>();
        var (art, su, ziel) = (Fahrzeugart.Suchart(klasse), new Suche(f, bank), Platzlage(nach, klasse, false));
        var (regeln, lagen, alle) = (new Regel[paare.Count], new Lage[paare.Count], new Regel(0));
        for (int i = 0; i < lagen.Length; i++)
        {
            lagen[i] = Platzlage(paare[i].Von, klasse, true);
            Menge o = default, d = default;
            foreach (var p in new[] { paare[i].Von, nach })
            {
                o.Setze(p.Nummer);
                o.Vereinige(p.Konflikt);
                Arbeitsplaetze(f, p, ref o);
                // Im eigenen Lager darf es an anderen Arbeitsplätzen vorbeigehen. Sind sie besetzt, bleibt der Weg über die Tore.
                if (p.Art is Platzart.Lager or Platzart.Stapler) foreach (var q in f.Werk(p.Werk)!.Plaetze) o.Setze(q.Nummer);
                if (p.Art == Platzart.Stapler) d.Setze(p.Partner);
            }
            foreach (var p in new[] { paare[i].Von, nach }) if (p.Art == Platzart.Stapler) o.Loesche(p.Partner);
            regeln[i] = new Regel(0, o, d);
            var (ao, ad) = (alle.Ohne, alle.Dicht);
            ao.Vereinige(o);
            ad.Vereinige(d);
            alle = alle with { Ohne = ao, Dicht = ad };
        }
        su.Stelle(art, regeln[0]);
        if (!su.Offen(ziel)) return ergebnis;
        su.Zu(art, ziel, nach.Art == Platzart.Stellplatz ? Anfahrt.Schraeg : Anfahrt.Frei, alle, lagen);
        int umsonst = 0, vergebens = 0;
        for (int i = 0; i < lagen.Length && umsonst < 3 && abbruch?.Ja != true; i++)
        {
            var l = lagen[i];
            su.Stelle(art, regeln[i]);
            int rest = su.Rest(l.X, l.Y, l.Richtung);
            if (rest == int.MaxValue || paare[i].Kosten != int.MaxValue && (long)rest * 112 / 100 + 8000 > paare[i].Kosten) continue;
            var st = su.Passt(l.X, l.Y, l.Richtung, l.Hinten) ? su.Von(l, Grenze, vergebens > 2 ? 3000 : paare[i].Kosten / 3 * 2 > rest ? 30_000 : 14_000) : null;
            if (st == null) { if (su.Aufgegeben) { umsonst++; vergebens++; } continue; }
            umsonst = -1000;
            var w = Fertig(f, art, l, ziel, st, false, regeln[i], bank, rest);
            if (paare[i].Kosten == int.MaxValue || (long)w.Kosten * 106 / 100 < paare[i].Kosten) ergebnis.Add((paare[i].S, w));
        }
        return ergebnis;
    }

    // ---------------------------------------------------------------- Zusammensetzen

    private void Verknuepfe()
    {
        foreach (var w in Flaeche.Werke)
        {
            var innen = _innen[w.Nummer];
            for (int i = 0; i < innen.Length; i++)
            {
                if (innen[i] is not { } s) continue;
                var iw = w.Innen[i];
                if (iw.Von >= 0 && iw.Nach >= 0) _direkt[w.Plaetze[iw.Von].Nummer * Menge.Groesse + w.Plaetze[iw.Nach].Nummer] = s;
                else if (iw.Von >= 0) (_hinaus[w.Plaetze[iw.Von].Nummer] ??= []).Add((Tornummer(w, -iw.Nach - 1), s));
                else (_hinein[w.Plaetze[iw.Nach].Nummer] ??= []).Add((Tornummer(w, -iw.Von - 1), s));
            }
        }
    }

    /// <summary>Der beste oder zweitbeste Weg von Platz zu Platz. Hängt nur vom Netz ab, wann er gefragt wird, ist egal.</summary>
    public Route? Hole(int von, int nach, int variante)
    {
        int s = von * Menge.Groesse + nach;
        if (!_routen.TryGetValue(s, out var r) && !_seltene.TryGetValue(s, out r)) _seltene[s] = r = Setze(von, nach);
        return r[variante];
    }

    private const int Notweg = 100_000_000;
    private readonly Menge _staemme;

    private Route?[] Setze(int von, int nach)
    {
        var r = new Route?[Varianten];
        // Auf den Stammplätzen steht fast immer jemand. Ein Weg darüber kommt nur dran, wenn es keinen anderen gibt.
        var staemme = _staemme;
        staemme.Loesche(von);
        staemme.Loesche(nach);
        // Was der Portalhubwagen gerade holt oder bringt, steht noch da. Führt der Weg draußen noch einmal darüber, ist es keiner.
        int nichtUeber1 = Unten(von), nichtUeber2 = Unten(nach);
        var alle = new List<(Strecke? A, Strecke B, Strecke? C)>();
        if (_eigen.TryGetValue(von * Menge.Groesse + nach, out var e)) alle.Add((null, e, null));
        if (_direkt.TryGetValue(von * Menge.Groesse + nach, out var d)) alle.Add((null, d, null));
        if (_hinaus[von] is { } hinaus && _hinein[nach] is { } hinein)
            foreach (var (t1, a) in hinaus)
                foreach (var (t2, c) in hinein)
                {
                    if (!_frei.TryGetValue(Schluessel(t1, t2), out var b) || b == null) continue;
                    if (nichtUeber1 >= 0 && b.Beruehrt.Hat(nichtUeber1) || nichtUeber2 >= 0 && b.Beruehrt.Hat(nichtUeber2)) continue;
                    alle.Add((a, b, c));
                }
        int erster = -1, zweiter = -1;
        long rang = long.MaxValue;
        for (int i = 0; i < alle.Count; i++) if (Rang(i) < rang) (erster, rang) = (i, Rang(i));
        if (erster < 0) return r;
        r[0] = Fuege(alle[erster]);
        // Der zweite Weg soll helfen, wenn der erste versperrt ist. Er führt deshalb über möglichst wenige Plätze, über die auch der erste führt.
        var fremd = r[0]!.Beruehrt;
        fremd.Loesche(von);
        fremd.Loesche(nach);
        rang = long.MaxValue;
        for (int i = 0; i < alle.Count; i++)
        {
            // Ein Umweg auf mehr als das Doppelte ist keine zweite Möglichkeit
            if (i == erster || Kosten(i) > 2 * r[0]!.Kosten + 50_000) continue;
            long k = Rang(i) + (long)Notweg * 10 * Beruehrt(i).Gemeinsame(fremd);
            if (k < rang) (zweiter, rang) = (i, k);
        }
        if (zweiter >= 0) r[1] = Fuege(alle[zweiter]);
        return r;

        int Kosten(int i) => (alle[i].A?.Kosten ?? 0) + alle[i].B.Kosten + (alle[i].C?.Kosten ?? 0);
        Menge Beruehrt(int i)
        {
            var m = alle[i].B.Beruehrt;
            if (alle[i].A is { } a) m.Vereinige(a.Beruehrt);
            if (alle[i].C is { } c) m.Vereinige(c.Beruehrt);
            return m;
        }
        // Ein Weg über Stammplätze kommt nur dran, wenn es sonst keinen gibt
        long Rang(int i) => Kosten(i) + (Beruehrt(i).Trifft(staemme) ? (long)Notweg * 10_000 : 0);
        static Route Fuege((Strecke? A, Strecke B, Strecke? C) w) => w.A == null ? Aus(w.B) : Aus(w.A, w.B, w.C!);
        int Unten(int platz) => Flaeche.Platz(platz) is var p && p.Art == Platzart.Ueber ? p.Partner : p.Art == Platzart.Boden ? platz : -1;
        static Route Aus(params Strecke[] s)
        {
            var m = new Menge();
            int k = 0;
            foreach (var t in s) { m.Vereinige(t.Beruehrt); k += t.Kosten; }
            return new Route { Strecken = s, Kosten = k, Beruehrt = m };
        }
    }

    /// <summary>Zum Nachsehen: jede Strecke mit einem Namen für ihre Sorte.</summary>
    public List<(string Sorte, string Was, Strecke? S)> Liste()
    {
        var liste = new List<(string, string, Strecke?)>();
        foreach (var w in Flaeche.Werke)
            for (int i = 0; i < w.Innen.Count; i++)
            {
                var iw = w.Innen[i];
                string E(int e) => e < 0 ? $"Tor{-e - 1}" : w.Plaetze[e].Art.ToString();
                liste.Add(($"{w.Art} innen {(iw.Von < 0 ? "Tor" : w.Plaetze[iw.Von].Art)}>{(iw.Nach < 0 ? "Tor" : w.Plaetze[iw.Nach].Art)} K{KlasseVon(w, iw)}", $"{w.Nummer}: {iw.Von}{E(iw.Von)} > {iw.Nach}{E(iw.Nach)}", _innen[w.Nummer][i]));
            }
        foreach (var w in Flaeche.Werke)
            for (int i = 0; i < w.Tore.Count; i++)
                foreach (var v in Flaeche.Werke)
                    for (int k = 0; k < v.Tore.Count; k++)
                        if (_frei.TryGetValue(Schluessel(Tornummer(v, k), Tornummer(w, i)), out var s))
                            liste.Add(($"{v.Art}>{w.Art} K{w.Tore[i].Klasse}", $"{v.Nummer} Tor{k} {v.Tore[k].X / 1000}/{v.Tore[k].Y / 1000} > {w.Nummer} Tor{i} {w.Tore[i].X / 1000}/{w.Tore[i].Y / 1000}", s));
        return liste;
    }

    /// <summary>Für Vergleiche: alle Strecken in fester Reihenfolge.</summary>
    public ulong Summe()
    {
        var p = new Pruefsumme();
        void Nimm(Strecke? s)
        {
            if (s == null) { p.Wert(-1); return; }
            foreach (var st in s.Stuecke) { p.Wert(st.Laenge); p.Wert(st.Drehung); p.Wert(st.Zurueck ? 1 : 0); }
            p.Wert(s.Kosten);
        }
        foreach (var w in Flaeche.Werke) foreach (var s in _innen[w.Nummer]) Nimm(s);
        foreach (var w in Flaeche.Werke)
            for (int i = 0; i < w.Tore.Count; i++)
                foreach (var v in Flaeche.Werke)
                    for (int k = 0; k < v.Tore.Count; k++)
                        if (_frei.TryGetValue(Schluessel(Tornummer(v, k), Tornummer(w, i)), out var s)) Nimm(s);
        return p.Ergebnis;
    }
}
