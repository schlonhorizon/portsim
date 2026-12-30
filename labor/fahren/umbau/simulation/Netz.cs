using System;
using System.Collections.Generic;

namespace Portsim.Umbauversuch;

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
    internal bool Gleich(Route r)
    {
        if (r.Strecken.Length != Strecken.Length) return false;
        for (int i = 0; i < Strecken.Length; i++) if (r.Strecken[i].Stuecke != Strecken[i].Stuecke) return false;
        return true;
    }
}

/// <summary>
/// Verfahren 1: Jedes Bauwerk bringt die Wege in seinem Inneren mit. Frei gesucht wird nur von Tor zu Tor.
/// Ein Netz gehört zu einer Fassung der Fläche und ändert sich nicht mehr. Nach einem Umbau entsteht ein neues, das alles übernimmt, was der Eingriff nicht berührt.
/// </summary>
public sealed class Netz
{
    public const int Varianten = 2;
    private const int Grenze = 39_000;
    public Flaeche Flaeche { get; }
    private readonly Dictionary<long, Strecke?> _frei = [];
    /// <summary>Je Bauwerk die Strecken im Inneren, in der Reihenfolge von Bauwerk.Innen.</summary>
    private readonly Dictionary<int, Strecke?[]> _innen = [];
    // Je Platz, wie es hinein und hinaus geht: Tornummer und Strecke
    private readonly List<(int Tor, Strecke S)>?[] _hinein = new List<(int, Strecke)>?[Menge.Groesse], _hinaus = new List<(int, Strecke)>?[Menge.Groesse];
    private readonly Dictionary<int, Strecke> _direkt = [];
    private readonly Dictionary<int, Route?[]> _routen = [];
    private Dictionary<int, Route?[]>? _vorher;

    /// <summary>Bei der Übernahme: Wege, die gleich geblieben sind, müssen nicht noch einmal ausgeschrieben werden.</summary>
    public void Folge(Netz alt) { _vorher = alt._routen; alt._vorher = null; }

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

    private Netz(Flaeche f) => Flaeche = f;

    /// <summary>Lage des gemeinsamen Bezugspunkts auf einem Platz. Hinein zählt die Zugmaschine, hinaus der längere Lkw, der Unterschied sind 75 cm geradeaus.</summary>
    private static Lage Platzlage(Halteplatz p, int klasse, bool hinaus) => p.Lage(klasse != Fahrzeugart.Gespann ? Fahrzeugart.Suchart(klasse) : Fahrzeugart.Alle[hinaus ? Fahrzeugart.Lkw : Fahrzeugart.Zug]);

    private static int Klasse(Halteplatz p) => p.Nimmt(Fahrzeugart.Stapler) ? Fahrzeugart.KlasseStapler : p.Nimmt(Fahrzeugart.Autonom) ? Fahrzeugart.KlasseAutonom : Fahrzeugart.Gespann;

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
            a.Bisher.Add(bisher == null ? null : Ohne(bisher));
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
                    if (!su.Gilt(art, s.Regel, s.Von, s.Stuecke)) continue;
                    // Führt sie jetzt über neue Halteplätze?
                    gilt[i] = dazu!.Plaetze.Count == 0 ? s : s.Mit(Beruehrung(f, art, s, bank));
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

    /// <summary>Sucht die Ersatztore aller Plätze, zu denen oder von denen über die gewöhnlichen Tore kein Weg führt.</summary>
    private void Reserven(List<(Bauwerk W, int Tor, Tor T)> raus, List<(Bauwerk W, int Tor, Tor T)> rein, List<(Bauwerk W, int Tor, Tor T)> raus2, List<(Bauwerk W, int Tor, Tor T)> rein2)
    {
        var offen = new HashSet<int>();
        foreach (var (wz, iz, tz) in rein)
            foreach (var (wv, iv, tv) in raus)
                if (wz != wv && tv.Klasse == tz.Klasse && _frei[Schluessel(Tornummer(wv, iv), Tornummer(wz, iz))] != null) { offen.Add(Tornummer(wz, iz)); offen.Add(Tornummer(wv, iv)); }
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
        int umsonst = 0;
        Menge ausserHeimen = default;
        bool heime = false;
        foreach (var p in f.Alle) if (p.Art == Platzart.Staplerheim || p.Art == Platzart.Stellplatz && p.Nimmt(Fahrzeugart.Autonom)) heime = true; else ausserHeimen.Setze(p.Nummer);
        for (int stufe = 0; stufe < 3 && offen.Count > 0; stufe++)
        {
            if (stufe == 1 && !heime) continue;
            var regeln = new Regel[offen.Count];
            var alle = new Regel(stufe);
            var lagen = new Lage[offen.Count];
            for (int i = 0; i < lagen.Length; i++)
            {
                lagen[i] = a.Lagen[offen[i]];
                regeln[i] = stufe < 2 ? Ausnahmen(f, a, offen[i], ziel.Platz) : alle;
                if (stufe == 1) { var auch = regeln[i].Ohne; auch.Vereinige(ausserHeimen); regeln[i] = regeln[i] with { Stufe = 1, Ohne = auch }; }
                var (o, d) = (alle.Ohne, alle.Dicht);
                o.Vereinige(regeln[i].Ohne);
                d.Vereinige(regeln[i].Dicht);
                alle = alle with { Ohne = o, Dicht = d };
            }
            su.Stelle(art, regeln[0]);
            if (!su.Offen(a.Ziel)) continue;
            su.Zu(art, a.Ziel, anfahrt, alle, lagen);
            int uebrig = 0;
            // Waren schon beim ersten Mal alle vergeblich, reicht beim zweiten ein Versuch
            umsonst = umsonst >= 3 ? 2 : 0;
            for (int q = 0; q < lagen.Length; q++)
            {
                int i = offen[q];
                su.Stelle(art, regeln[q]);
                // Wird es durch den Abriss nicht kürzer, bleibt alles beim Alten
                if (a.Bisher[i] is { } b && b.Regel.Stufe == stufe && su.Rest(lagen[q].X, lagen[q].Y, lagen[q].Richtung) >= b.Schaetzung - b.Schaetzung / 50 - 1000) { a.Ergebnis[i] = b; continue; }
                // Kommt keiner von mehreren Seiten an, ist das Ziel zugebaut
                var st = umsonst >= 3 || !su.Passt(a.Lagen[i].X, a.Lagen[i].Y, a.Lagen[i].Richtung, a.Lagen[i].Hinten) ? null : su.Von(a.Lagen[i], Grenze, umsonst > 0 ? 4000 : 14_000);
                if (st == null) { offen[uebrig++] = i; if (su.Aufgegeben && umsonst >= 0) umsonst++; continue; }
                umsonst = -1000;
                a.Ergebnis[i] = Fertig(f, art, a.Lagen[i], a.Ziel, st, a.Innen && a.Werk.Innen[a.Starts[i]].Rueckwaerts, regeln[q], bank, su.Rest(lagen[q].X, lagen[q].Y, lagen[q].Richtung));
            }
            offen.RemoveRange(uebrig, offen.Count - uebrig);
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
            ohne.Setze(nr);
            ohne.Vereinige(p.Konflikt);
            if (p.Art == Platzart.Stapler) dicht.Setze(p.Partner);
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
        return new Regel(0, ohne, dicht);
    }

    private static Strecke Fertig(Flaeche f, Fahrzeugart a, in Lage von, in Lage nach, List<Stueck> stuecke, bool rueckwaerts, Regel regel, Werkbank bank, int schaetzung = 0)
    {
        int x = von.X, y = von.Y, r = von.Richtung, h = von.Hinten, lang = 0, kosten = 0, x0 = x, x1 = x, y0 = y, y1 = y;
        var beruehrt = new Menge();
        Belege(new Lage(x, y, r, h));
        foreach (var st in stuecke)
        {
            int n = Math.Max(1, st.Laenge / 500), gewesen = 0, gedreht = 0;
            for (int i = 1; i <= n; i++)
            {
                int l = (int)((long)st.Laenge * i / n), d = (int)((long)st.Drehung * i / n);
                (x, y, r, h) = Suche.Weiter(a, x, y, r, h, new Stueck(l - gewesen, d - gedreht, st.Zurueck));
                int achtel = (r + 4096 & 65535) >> 13, g = (y + Flaeche.Rand) / 1000 * f.GrobSpalten + (x + Flaeche.Rand) / 1000;
                kosten += (l - gewesen) * (100 + f.Aufschlag[g * 8 + achtel] + (st.Zurueck ? 150 : 0)) / 100;
                (gewesen, gedreht) = (l, d);
                (x0, x1, y0, y1) = (Math.Min(x0, x), Math.Max(x1, x), Math.Min(y0, y), Math.Max(y1, y));
                Belege(new Lage(x, y, r, h));
            }
            lang += st.Laenge;
        }
        const int um = 15_000;
        return new Strecke
        {
            Stuecke = stuecke.ToArray(), Von = von, Nach = nach, Rueckwaerts = rueckwaerts, Laenge = lang, Kosten = rueckwaerts ? kosten * 3 + 5000 : kosten, Regel = regel, Schaetzung = schaetzung,
            Beruehrt = beruehrt, Kasten = (x0 - um, y0 - um, x1 + um, y1 + um),
        };

        void Belege(in Lage l)
        {
            if (!f.PlaetzeNah(l.X, l.Y)) return;
            bank.Raster.Clear();
            f.Raster(a, l, Weg.Rand, bank.Raster);
            foreach (int c in bank.Raster) f.Belege(c, ref beruehrt);
        }
    }

    private static Menge Beruehrung(Flaeche f, Fahrzeugart art, Strecke s, Werkbank bank) => Fertig(f, art, s.Von, s.Nach, [.. s.Stuecke], s.Rueckwaerts, s.Regel, bank).Beruehrt;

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
        if (!_routen.TryGetValue(s, out var r)) 
        {
            _routen[s] = r = Setze(von, nach);
            if (_vorher != null && _vorher.TryGetValue(s, out var alt))
                foreach (var neu in r) foreach (var a in alt) if (neu != null && a != null && neu.Gleich(a)) Array.Copy(a.Voll, neu.Voll, neu.Voll.Length);
        }
        return r[variante];
    }

    private Route?[] Setze(int von, int nach)
    {
        var r = new Route?[Varianten];
        if (_direkt.TryGetValue(von * Menge.Groesse + nach, out var d)) r[0] = Aus(d);
        if (_hinaus[von] is not { } hinaus || _hinein[nach] is not { } hinein) return r;
        foreach (var (t1, a) in hinaus)
            foreach (var (t2, c) in hinein)
            {
                if (!_frei.TryGetValue(Schluessel(t1, t2), out var b) || b == null) continue;
                int kosten = a.Kosten + b.Kosten + c.Kosten;
                if (r[0] == null || kosten < r[0]!.Kosten) (r[1], r[0]) = (r[0], Aus(a, b, c));
                else if (r[1] == null || kosten < r[1]!.Kosten) r[1] = Aus(a, b, c);
            }
        // Ein Umweg auf mehr als das Doppelte ist keine zweite Möglichkeit
        if (r[1] != null && r[1]!.Kosten > 2 * r[0]!.Kosten + 50_000) r[1] = null;
        return r;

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
