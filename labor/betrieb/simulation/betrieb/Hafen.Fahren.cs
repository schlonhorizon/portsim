using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

// Losfahren, Reihenfolge und die Sicherung gegen Verkeilen. Übernommen aus Auftrag H, Verfahren 1, und um Geräte ergänzt, die über anderen stehen dürfen.
public sealed partial class Hafen
{
    /// <summary>Plätze, auf denen jemand steht oder auf die jemand zufährt.</summary>
    public Menge Besetzt;
    /// <summary>Plätze, auf denen ein Container am Boden steht.</summary>
    public Menge Boden;
    /// <summary>Alles, wogegen man jetzt fahren könnte. Ändert sich der Stand, hat sich etwas geändert.</summary>
    public List<Rechteck> Feste { get; } = [];
    public int FesteStand { get; private set; }

    private const int Fahrzeugnummern = 4096;
    private readonly Fahrzeug?[] _nach = new Fahrzeug?[Fahrzeugnummern];
    private readonly Wegbauer _bauer;
    private readonly Dictionary<int, int[]> _ruhe = [];
    private readonly Queue<(Route R, int Art)> _alter = new();
    /// <summary>So viele ausgeschriebene Wege werden behalten, je rund 40 KB.</summary>
    private const int Ausgeschrieben = 800;
    private int _naechstes;
    private readonly int[] _kennung = new int[Fahrzeugart.Anzahl];

    /// <summary>In den Feldern steht ein Container am Boden unter dieser Nummer.</summary>
    public static int WerBoden(int platz) => 100_000 + platz;

    public Fahrzeug? Nummer(int nr) => nr is >= 0 and < Fahrzeugnummern ? _nach[nr] : null;
    public Halteplatz PlatzVon(Fahrzeug f) => Flaeche.Platz(f.Ort);

    /// <summary>Zellen, die ein Fahrzeug belegt, solange es auf dem Platz steht. Aufsteigend, jede einmal.</summary>
    internal int[] Ruhe(Fahrzeugart a, int platz)
    {
        int s = platz * (Fahrzeugart.Anzahl + 1) + a.Nummer;
        if (_ruhe.TryGetValue(s, out var z)) return z;
        var liste = new List<int>();
        Flaeche.Raster(a, Flaeche.Platz(platz).Lage(a), Weg.Rand, liste);
        Flaeche.Einmal(liste);
        return _ruhe[s] = liste.ToArray();
    }

    /// <summary>Zellen unter einem Container am Boden.</summary>
    internal int[] Bodenzellen(int platz)
    {
        int s = platz * (Fahrzeugart.Anzahl + 1) + Fahrzeugart.Anzahl;
        if (_ruhe.TryGetValue(s, out var z)) return z;
        var liste = new List<int>();
        var p = Flaeche.Platz(platz);
        Flaeche.Raster(p.X, p.Y, p.Winkel, 6100 + Weg.Rand, 1220 + Weg.Rand, liste);
        Flaeche.Einmal(liste);
        return _ruhe[s] = liste.ToArray();
    }

    private void Vergiss(int platz) { for (int a = 0; a <= Fahrzeugart.Anzahl; a++) _ruhe.Remove(platz * (Fahrzeugart.Anzahl + 1) + a); }

    /// <summary>Schreibt einen Weg mit allen berührten Zellen aus und merkt ihn sich eine Weile.</summary>
    internal Weg Voll(Fahrzeugart a, int von, int nach, Route r)
    {
        if (r.Voll[a.Nummer] is { } w) return w;
        if (_alter.Count >= Ausgeschrieben) { var (alt, art) = _alter.Dequeue(); alt.Voll[art] = null; }
        _alter.Enqueue((r, a.Nummer));
        return r.Voll[a.Nummer] = _bauer.Baue(Flaeche, a, Flaeche.Platz(von), Flaeche.Platz(nach), r);
    }

    private Fahrzeug? NeuesFahrzeug(int art, Halteplatz p, bool gehoertUns)
    {
        while (_nach[_naechstes] != null) _naechstes = (_naechstes + 1) % Fahrzeugnummern;
        var f = new Fahrzeug
        {
            Nummer = _naechstes, Art = Fahrzeugart.Alle[art], Kennung = _kennung[art] + 1, Ort = p.Nummer, Von = p.Nummer, StehtSeit = Takt, WartetSeit = Takt,
            Heim = gehoertUns ? p.Nummer : -1, Lage = p.Lage(Fahrzeugart.Alle[art]), Grund = new(Grundart.KeinAuftrag),
        };
        if (!Felder.Erscheine(f)) return null;
        _kennung[art]++;
        _naechstes = (_naechstes + 1) % Fahrzeugnummern;
        _nach[f.Nummer] = f;
        Fahrzeuge.Add(f);
        Belege(f, p.Nummer);
        return f;
    }

    private void Entferne(Fahrzeug f)
    {
        Fahrzeuge.Remove(f);
        _nach[f.Nummer] = null;
        if (f.Heim >= 0) StaemmeNeu();
    }

    private void Belege(Fahrzeug f, int platz)
    {
        f.Ort = platz;
        if (Flaeche.Platz(platz).Art != Platzart.Ausfahrt) Besetzt.Setze(platz);
    }

    /// <summary>Was auf einem Weg im Weg steht: Fahrzeuge und Container am Boden. Ein Portalhubwagen darf über das Fahrzeug und den Container an Start und Ziel fahren.</summary>
    private Menge ImWeg(in Menge steht, int von, int nach)
    {
        Menge m = steht, dort = steht;
        m.Vereinige(Boden);
        Ohne(von);
        Ohne(nach);
        return m;
        void Ohne(int platz)
        {
            var p = Flaeche.Platz(platz);
            if (p.Art == Platzart.Ueber) m.Loesche(p.Partner);
            if (p.Art == Platzart.Boden && !dort.Hat(platz)) m.Loesche(platz);
        }
    }
    internal Menge ImWeg(Fahrzeug f, Halteplatz ziel) => ImWeg(Besetzt, f.Ort, ziel.Nummer);

    /// <summary>Schickt f los, wenn der Platz frei ist und es einen Weg und ein Zeitfenster gibt. Sonst steht der Grund am Fahrzeug.</summary>
    private bool Losfahren(Fahrzeug f, Halteplatz ziel, int ueber = -1)
    {
        int alt = f.Ort;
        if (ziel.Nummer == alt || !ziel.Nimmt(f.Art.Nummer)) return false;
        // Ein gesperrtes Bauwerk nimmt niemanden mehr an. Nur wer dort noch auf ein Gerät wartet, bekommt es.
        if (_gesperrt.Hat(ziel.Nummer) && ziel.Art is not (Platzart.Stapler or Platzart.Ueber)) { f.Grund = new(Grundart.WirdAbgerissen, AnlageAm(ziel.Nummer)?.Nr ?? -1); return false; }
        // Für den, der am längsten wartet, bleiben Ziel und Weg frei
        if (_vorrang >= 0 && f.Nummer != _vorrang && ziel.Art is not (Platzart.Ausfahrt or Platzart.Boden or Platzart.Stapler or Platzart.Ueber or Platzart.Schaufel or Platzart.Kippen) && f.Heim != ziel.Nummer
            && (_freihalten.Hat(ziel.Nummer) || ziel.Partner >= 0 && _freihalten.Hat(ziel.Partner))) { f.Grund = new(Grundart.PlatzFreigehalten, _vorrang); return false; }
        Besetzt.Loesche(alt);
        var weg = ImWeg(f, ziel);
        (int altVon, int altUeber) = (f.UeberVon, f.Ueber);
        (f.UeberVon, f.Ueber) = (f.Ueber, ueber);
        bool frei = ziel.Art == Platzart.Ausfahrt || !weg.Hat(ziel.Nummer) && !ziel.Konflikt.Trifft(weg);
        if (!frei) f.Grund = new(ziel.Art == Platzart.Ausfahrt ? Grundart.AusfahrtBesetzt : ziel.Nummer == f.Heim ? Grundart.HeimBesetzt : Grundart.LagerplatzBesetzt, AnlageAm(ziel.Nummer)?.Nr ?? -1);
        if (!frei || !Felder.Fahre(f, ziel, weg)) { Besetzt.Setze(alt); (f.UeberVon, f.Ueber) = (altVon, altUeber); return false; }
        f.Von = alt;
        Belege(f, ziel.Nummer);
        f.Faehrt = true;
        f.Grund = default;
        Zaehler.Fahrten++;
        return true;
    }

    /// <summary>Das Fahrzeug steht auf seinem Platz.</summary>
    internal void AmPlatz(Fahrzeug f)
    {
        f.Faehrt = false;
        f.Weg = null;
        f.Tempo = 0;
        f.WiederUm = 0;
        f.UeberVon = -1;
        f.StehtSeit = Takt;
        var p = PlatzVon(f);
        f.Lage = p.Lage(f.Art);
        if (p.Art == Platzart.Ausfahrt) { FaehrtAb(f); return; }
        if (f.Phase == Phase.ZumKran && p.Art == Platzart.Kran) (f.Phase, f.WartetSeit) = (Phase.AmKran, Takt);
        else if (f.Phase == Phase.ZumLager && p.Art is Platzart.Lager or Platzart.Uebergabe) (f.Phase, f.WartetSeit) = (Phase.AmLager, Takt);
        else if (f.Phase == Phase.ZumLager && p.Art == Platzart.Abkippen) (f.Phase, f.WartetSeit, f.FertigUm) = (Phase.InArbeit, Takt, Takt + Takte(Wert.AbkippenSekunden));
        else if (f.Phase == Phase.ZurLadung && p.Art is Platzart.Lager or Platzart.Uebergabe or Platzart.Laden) (f.Phase, f.WartetSeit) = (Phase.AnLadung, Takt);
        else if (f.Phase == Phase.Anfahrt && f.Ort != f.Heim) Beginnt(f);
    }

    // ---------------------------------------------------------------- Der Reihe nach

    private readonly List<Fahrzeug> _reihe = [];
    private int _stelle;

    /// <summary>Wer am längsten wartet, kommt zuerst dran. Geräte haben Vorfahrt vor allen anderen (VERFAHREN.md, Härtefall 3).</summary>
    private void Reihe()
    {
        _reihe.Clear();
        foreach (var f in Fahrzeuge) if (!f.Faehrt && f.Phase is not (Phase.InArbeit or Phase.Arbeitet)) _reihe.Add(f);
        // Einfügen nach Wartezeit, bei Gleichstand nach Nummer: Die Reihenfolge hängt damit nur vom Zustand ab
        for (int i = 1; i < _reihe.Count; i++)
        {
            var f = _reihe[i];
            int k = i - 1;
            while (k >= 0 && Vor(f, _reihe[k])) { _reihe[k + 1] = _reihe[k]; k--; }
            _reihe[k + 1] = f;
        }
        Vorrang();
        _stelle = 0;
        Auftraege();

        static bool Vor(Fahrzeug a, Fahrzeug b)
        {
            bool ga = a.Phase == Phase.Anfahrt, gb = b.Phase == Phase.Anfahrt;
            if (ga != gb) return ga;
            return a.WartetSeit != b.WartetSeit ? a.WartetSeit < b.WartetSeit : a.Nummer < b.Nummer;
        }
    }

    /// <summary>So viel wird je Takt höchstens geplant, der Rest kommt im nächsten Takt dran. Sonst stockt das Bild, wenn viele zugleich loswollen.</summary>
    private const int AufwandJeTakt = 12_000;

    private void Verteile()
    {
        Felder.Aufwand = 0;
        while (_stelle < _reihe.Count && Felder.Aufwand < AufwandJeTakt)
        {
            var f = _reihe[_stelle++];
            int stelle = _stelle;
            // Ein Gerät kann in dieser Runde schon gerufen worden sein
            if (f.Faehrt || Takt < f.WiederUm || Nummer(f.Nummer) != f || f.Phase is Phase.InArbeit or Phase.Arbeitet) continue;
            f.WiederUm = Takt + (stelle <= 4 || f.Phase == Phase.Anfahrt || _gesperrt.Hat(f.Ort) ? 4 : Math.Clamp((Takt - f.WartetSeit) / 10, 4, 40));
            Tu(f);
        }
    }

    /// <summary>Steht es dort im Weg, wo andere arbeiten wollen?</summary>
    private bool ImWegStehend(Halteplatz p) => p.Art is not (Platzart.Heim or Platzart.Stellplatz or Platzart.Einfahrt or Platzart.Kranschlange) || _gesperrt.Hat(p.Nummer);

    private void Heim(Fahrzeug f)
    {
        if (f.Heim >= 0) { if (f.Ort != f.Heim) Losfahren(f, Flaeche.Platz(f.Heim)); return; }
        // Kunden: auf einen Warteplatz, falls es einen gibt
        int genug = Felder.Aufwand + AufwandJeTakt;
        for (int k = 0; k < _warteplaetze.Count && Felder.Aufwand < genug; k++)
        {
            var p = _warteplaetze[(f.Nummer + k) % _warteplaetze.Count];
            if (!Besetzt.Hat(p.Nummer) && Losfahren(f, p)) return;
        }
    }

    private void Hinaus(Fahrzeug f)
    {
        if (_ausfahrten.Count == 0) { f.Grund = new(Grundart.KeineZufahrt); return; }
        int ab = f.Nummer % _ausfahrten.Count;
        for (int k = 0; k < _ausfahrten.Count; k++) if (Losfahren(f, _ausfahrten[(ab + k) % _ausfahrten.Count])) return;
    }

    private int _vorrang = -1;
    private Menge _freihalten;
    /// <summary>Wartet der mit dem Vorrecht auf ein Gerät, steht hier, wer es ist.</summary>
    private int _wartetAufGeraet = -1;

    /// <summary>
    /// Kommt jemand zehn Minuten nicht weg, weil ihm andere immer wieder zuvorkommen, darf niemand mehr auf Plätze fahren, die er braucht.
    /// Das gilt immer nur für einen. Zuerst sind die dran, die selbst im Weg stehen. Alle 15 Minuten wandert das Vorrecht weiter.
    /// </summary>
    private void Vorrang()
    {
        _vorrang = _wartetAufGeraet = -1;
        // Wer im Weg steht und wer vergeblich auf ein Gerät wartet, wechseln sich vorn ab
        int vorn = (int)(Takt / 1800 % 2);
        for (int i = 0; i < 3; i++)
        {
            int stufe = i == 2 ? 1 : (i + vorn) % 2 * 2;
            int wieviele = 0;
            foreach (var f in _reihe) if (Will(f, stufe)) wieviele++;
            if (wieviele == 0) continue;
            int dran = (int)(Takt / 1800 % wieviele);
            foreach (var f in _reihe)
            {
                if (!Will(f, stufe) || dran-- > 0) continue;
                if (stufe == 2) { FreiFuerGeraet(f); return; }
                int nach = stufe == 0 ? f.Heim >= 0 ? f.Heim : _ausfahrten.Count > 0 ? _ausfahrten[f.Nummer % _ausfahrten.Count].Nummer : -1 : Zielplatz(f);
                // Wer gar keinen Weg hat, weil er zugebaut ist, hält niemanden auf
                if (nach < 0 || nach == f.Ort || Aussichtsreich(f, nach) is not { } r) return;
                _vorrang = f.Nummer;
                _freihalten = r.Beruehrt;
                if (stufe == 1) AuchZurueck(f, Flaeche.Platz(nach));
                return;
            }
        }

        bool Will(Fahrzeug f, int stufe)
        {
            if (Takt - f.WartetSeit < 1200) return false;
            bool imWeg = ImWegStehend(PlatzVon(f));
            if (stufe == 2) return f.Phase is Phase.AmLager or Phase.AnLadung && Anzahl(Geraet(PlatzVon(f))) > 0;
            if (stufe == 0) return imWeg && f.Phase is Phase.Hinaus or Phase.ZumLager or Phase.ZumKran or Phase.ZurLadung or Phase.Frei or Phase.Bereit && imWeg;
            return !imWeg && f.Phase is Phase.ZumLager or Phase.ZumKran or Phase.ZurLadung && !imWeg;
        }
    }

    /// <summary>
    /// Der Weg, der frei werden kann. Steht auf dem ersten jemand, der selbst nur an diesem Fahrzeug vorbei wegkäme, warten beide aufeinander:
    /// Dann hilft es nur, den zweiten freizuhalten.
    /// </summary>
    private Route? Aussichtsreich(Fahrzeug f, int nach)
    {
        for (int v = 0; v < Netz.Varianten; v++)
        {
            if (Netz.Hole(f.Ort, nach, v) is not { } r) break;
            bool geht = true;
            foreach (var g in Fahrzeuge)
            {
                if (!geht) break;
                if (g == f || g.Faehrt || g.Ort == g.Heim || !r.Beruehrt.Hat(g.Ort)) continue;
                int heim = g.Heim >= 0 ? g.Heim : _ausfahrten.Count > 0 ? _ausfahrten[g.Nummer % _ausfahrten.Count].Nummer : -1;
                if (heim < 0) continue;
                geht = false;
                for (int u = 0; u < Netz.Varianten && !geht; u++) geht = Netz.Hole(g.Ort, heim, u) is { } w && !w.Beruehrt.Hat(f.Ort);
            }
            if (geht) return r;
        }
        return Netz.Hole(f.Ort, nach, 0);
    }

    /// <summary>Hält den Weg des Geräts frei, das dieses Fahrzeug bedient oder bedienen könnte.</summary>
    private void FreiFuerGeraet(Fahrzeug f)
    {
        var p = PlatzVon(f);
        int ziel = Arbeitsplatz(p);
        Fahrzeug? g = Nummer(f.Partner);
        if (g == null) foreach (var x in Fahrzeuge) if (x.Art.Nummer == Geraet(p) && x.Phase == Phase.Bereit && Machbar(p, x.Heim)) { g = x; break; }
        if (ziel < 0 || g == null || g.Faehrt || g.Ort == ziel || Netz.Hole(g.Ort, ziel, 0) is not { } r) return;
        _vorrang = g.Nummer;
        _wartetAufGeraet = f.Nummer;
        _freihalten = r.Beruehrt;
        AuchZurueck(f, p);
        if (Netz.Hole(ziel, g.Heim, 0) is { } h) _freihalten.Vereinige(h.Beruehrt);
    }

    /// <summary>
    /// Hält auch frei, was das Fahrzeug für den Weg zurück braucht. Zwei Aufträge in einer Gasse können sich gegenseitig einsperren.
    /// Dann darf der zweite nie anfangen, und solange beim ersten immer neue Fahrzeuge nachrücken, bliebe das so.
    /// </summary>
    private void AuchZurueck(Fahrzeug f, Halteplatz p)
    {
        int nach = f.Heim >= 0 ? f.Heim : _ausfahrten.Count > 0 ? _ausfahrten[f.Nummer % _ausfahrten.Count].Nummer : -1;
        if (nach >= 0 && nach != p.Nummer && Netz.Hole(p.Nummer, nach, 0) is { } r) _freihalten.Vereinige(r.Beruehrt);
    }

    /// <summary>Irgendein Platz, zu dem das Fahrzeug gerade will.</summary>
    private int Zielplatz(Fahrzeug f)
    {
        if (f.Phase == Phase.ZurLadung && f.Holt is { Ort: Ort.Stapel } c && Anlage(c.Lager) is Lager { Portal: false }) return c.Bei;
        int nr = f.Phase == Phase.ZurLadung ? f.Quelle : f.Ziel;
        if (Anlage(nr) is not { Steht: true } a) return -1;
        int beste = -1, wieviele = 0;
        foreach (var p in a.Plaetze)
            if (p.Nimmt(f.Art.Nummer) && (f.Phase == Phase.ZumKran ? p.Art == Platzart.Kran : f.Phase == Phase.ZumLager ? p.Art is Platzart.Lager or Platzart.Uebergabe or Platzart.Abkippen : p.Art is Platzart.Uebergabe or Platzart.Laden))
                if (wieviele++ == f.Nummer % 3 || beste < 0) beste = p.Nummer;
        return beste;
    }

    // ---------------------------------------------------------------- Schließt eine Fahrt jemanden ein?

    /// <summary>
    /// Käme nach dieser Fahrt noch jeder weg? Der Reihe nach darf fahren, wer trotz aller Stehenden einen freien Weg hat: Kunden zu einer Ausfahrt, eigene Fahrzeuge zu ihrem Stammplatz.
    /// Bleibt am Ende jemand übrig, wäre das eine Falle.
    /// </summary>
    internal bool Sicher(Fahrzeug f, Halteplatz ziel)
    {
        // Der Radlader pendelt vor der Halde zwischen Schaufel und Mulde, von dort kommt er immer zurück
        if (f.Art.Nummer == Fahrzeugart.Radlader && ziel.Art is Platzart.Schaufel or Platzart.Kippen && PlatzVon(f) is { Art: Platzart.Schaufel or Platzart.Kippen } hier && AnlageAm(ziel.Nummer) is { } halde && (Davor(halde, ziel) == hier || Davor(halde, hier) == ziel)) return true;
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
            if (!schon) { ErsterGefangener = n; return false; }
        }
        return true;
    }

    private readonly List<int> _nachher = [];
    private readonly List<(int Ort, int Art, int Heim, int Wer)> _uebrig = [];
    internal int ErsterGefangener { get; private set; } = -1;

    private int Gefangene(Fahrzeug f, int fSteht)
    {
        var steht = Besetzt;
        if (Flaeche.Platz(fSteht).Art != Platzart.Ausfahrt) steht.Setze(fSteht);
        _uebrig.Clear();
        foreach (var g in Fahrzeuge)
        {
            int ort = g == f ? fSteht : g.Ort;
            // Ein Kunde, der auf seine Ladung wartet, fährt nicht hinaus, nur weil er jemandem im Weg steht. Er bleibt stehen und sitzt auch nicht fest.
            if (g.Art.Kunde && g.Phase != Phase.Hinaus && Flaeche.Platz(ort).Art is (Platzart.Stellplatz or Platzart.Kranschlange or Platzart.Einfahrt)) continue;
            if (Flaeche.Platz(ort).Art != Platzart.Ausfahrt && ort != g.Heim) _uebrig.Add((ort, g.Art.Nummer, g.Heim, g.Nummer));
        }
        // Eigene Fahrzeuge kommen erst dran, wenn kein Kunde mehr hinauskann. Sonst stünden sie daheim womöglich im Weg.
        for (int runde = 0; runde < 2 && _uebrig.Count > 0;)
        {
            bool weiter = false;
            int n = 0;
            for (int i = 0; i < _uebrig.Count; i++)
            {
                var (ort, art, heim, wer) = _uebrig[i];
                steht.Loesche(ort);
                if ((runde == 1 || heim < 0) && !(weiter && heim >= 0) && KommtWeg(ort, heim, steht) && WirdBedient(Nummer(wer)!, ort, steht))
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

    /// <summary>
    /// Wer am Lager oder an der Halde noch auf ein Gerät wartet, fährt erst weg, wenn es da war. Kommt keins mehr hin, bleibt er stehen.
    /// Der Portalhubwagen fährt über alle hinweg, für ihn gilt das nicht.
    /// </summary>
    private bool WirdBedient(Fahrzeug f, int ort, Menge steht)
    {
        var p = Flaeche.Platz(ort);
        if (f.Phase is not (Phase.AnLadung or Phase.AmLager or Phase.ZurLadung or Phase.ZumLager) || p.Art is not (Platzart.Lager or Platzart.Laden)) return true;
        int art = Geraet(p), dort = Arbeitsplatz(p);
        // Steht das Gerät schon daneben oder fährt gerade diese Fahrt dorthin, ist für ihn gesorgt
        if (dort < 0 || steht.Hat(dort)) return true;
        steht.Setze(ort);
        bool gibts = false;
        foreach (var g in Fahrzeuge)
        {
            if (g.Art.Nummer != art) continue;
            gibts = true;
            foreach (int von in (ReadOnlySpan<int>)[g.Ort, g.Heim])
            {
                var weg = steht;
                weg.Loesche(von);
                weg.Loesche(g.Ort);
                for (int v = 0; v < Netz.Varianten; v++) if (Netz.Hole(von, dort, v) is { } r && !r.Beruehrt.Trifft(weg)) return true;
            }
        }
        return !gibts;
    }

    private bool KommtWeg(int ort, int heim, in Menge steht)
    {
        if (heim >= 0) return Frei(heim, steht);
        foreach (var p in _ausfahrten) if (Frei(p.Nummer, steht)) return true;
        return false;

        bool Frei(int nach, in Menge steht)
        {
            var weg = ImWeg(steht, ort, nach);
            for (int v = 0; v < Netz.Varianten; v++)
            {
                var w = Netz.Hole(ort, nach, v);
                if (w == null) return false;
                if (!w.Beruehrt.Trifft(weg)) return true;
            }
            return false;
        }
    }

    // ---------------------------------------------------------------- Abschleppwagen

    /// <summary>
    /// Hat ein Umbau jemanden eingeschlossen, sodass er auch dann nicht wegkäme, wenn alle anderen der Reihe nach fahren, holt ihn nach 20 Minuten der Abschleppwagen.
    /// Eigene Fahrzeuge kommen mit ihrer Ladung auf den Stammplatz, Kunden auf die Straße.
    /// </summary>
    private void Schleppe()
    {
        Fahrzeug? fest = null;
        foreach (var f in Fahrzeuge) if (Lose(f) && Takt - f.StehtSeit > 2400) { fest = f; break; }
        if (fest != null)
        {
            Gefangene(fest, fest.Ort);
            fest = null;
            // Ein Container am Boden oder ein Gerät bei der Arbeit versperrt den Weg nur kurz. Eingeschlossen ist, wer es zehn Minuten am Stück bleibt.
            foreach (var f in Fahrzeuge) if (!_uebrig.Exists(u => u.Wer == f.Nummer)) f.FestSeit = -1; else if (f.FestSeit < 0) f.FestSeit = Takt;
            foreach (var u in _uebrig) if (Nummer(u.Wer) is { } f && Lose(f) && Takt - f.StehtSeit > 2400 && Takt - f.FestSeit > 1200 && (fest == null || f.StehtSeit < fest.StehtSeit)) fest = f;
        }
        else foreach (var f in Fahrzeuge) f.FestSeit = -1;
        if (fest == null)
        {
            // Letzte Sicherung: Vier in einer Gasse, die alle aufeinander warten. Nach einer Stunde kommt der Wagen auch für sie.
            foreach (var f in Fahrzeuge) if (Lose(f) && ImWegStehend(PlatzVon(f)) && f.Grund.Art is Grundart.WegVersperrt or Grundart.SpaeterFrei or Grundart.WuerdeEinsperren && Lose(f) && ImWegStehend(PlatzVon(f)) && f.Phase != Phase.AmKran && Takt - f.StehtSeit > TakteJeStunde && f.Container == null && f.Kg == 0 && (fest == null || f.StehtSeit < fest.StehtSeit)) fest = f;
        }
        // Auch in einem Bauwerk, das abgerissen wird, darf niemand ewig stehen
        if (fest == null && Baustelle is { Weg: not null } b && Takt - b.Seit > 2400) foreach (var f in Fahrzeuge) if (Lose(f) && _gesperrt.Hat(f.Ort)) { fest = f; break; }
        if (fest == null || fest.Heim >= 0 && Besetzt.Hat(fest.Heim)) return;
        Felder.Verschwinde(fest);
        Besetzt.Loesche(fest.Ort);
        Zaehler.Geschleppt++;
        // Hat sich am Hafen nichts geändert, seit er steht, war es kein Umbau
        if (_wegeSeit <= fest.StehtSeit && !_gesperrt.Hat(fest.Ort)) Zaehler.Verkeilt++;
        if (fest.Heim < 0) { FaehrtAb(fest); return; }
        fest.Lage = Flaeche.Platz(fest.Heim).Lage(fest.Art);
        Belege(fest, fest.Heim);
        fest.StehtSeit = fest.WartetSeit = Takt;
        fest.FestSeit = -1;
        fest.Phase = fest.Phase switch { Phase.AnLadung => Phase.ZurLadung, Phase.AmLager => Phase.ZumLager, Phase.AmKran => fest.Kg > 0 || fest.Container != null ? Phase.ZumLager : Phase.ZumKran, var p => p };
        Felder.Setze(fest);
    }

    /// <summary>Steht und hat gerade mit niemandem zu tun.</summary>
    private static bool Lose(Fahrzeug f) => !f.Faehrt && f.Partner < 0 && f.Phase is not (Phase.InArbeit or Phase.Arbeitet) && f.Ort != f.Heim;
}
