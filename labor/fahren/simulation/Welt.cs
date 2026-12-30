using System;
using System.Collections.Generic;

namespace Portsim.Fahrversuch;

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
    /// <summary>Lager oder Kran, zu dem es soll.</summary>
    public int Soll = -1;
    public int NochFahrten;
    public int Heim = -1;
    /// <summary>Takt, seit dem es ohne Bedienung steht.</summary>
    public long StehtSeit;
    /// <summary>Takt, seit dem es auf seinen nächsten Auftrag oder Platz wartet. Danach richtet sich die Reihenfolge.</summary>
    public long WartetSeit;
    public long FertigUm;
    public int Partner = -1;
    /// <summary>Warum es zuletzt nicht losging: 1 Weg versperrt, 2 könnte jemanden einschließen, 3 erst viel später frei, 4 kein Weg. Dazu der Platz, der im Weg war.</summary>
    public int Grund, GrundPlatz;
    public long EigenerUm;
    /// <summary>Nach einer Absage nicht sofort wieder fragen, sondern mit wachsendem Abstand.</summary>
    public long WiederUm;

    // Fahrt
    public Weg? Weg;
    /// <summary>Schritt und Millimeter darin, vom Verfahren gepflegt.</summary>
    public int Schritt, Mm;
    public int Tempo;
    public Lage Lage;

    // Verfahren 1: Zeitplan in Millisekunden ab Beginn
    internal long Beginn;
    internal int[] An = [], Ab = [];
    internal byte[] Stufe = [];

    // Verfahren 2: bis wohin die Fläche vor ihm belegt ist (Schritt und Stelle in den Zelllisten des Weges)
    internal int Vorn, VornBei, HintenBei;
    /// <summary>Wer ihm im Weg ist, seit wann, und bis wann es selbst freiwillig wartet.</summary>
    public int BlockiertVon = -1;
    internal long BlockiertSeit, SperreBis, UmwegUm;
    /// <summary>Setzt gerade zurück, bis zu diesem Schritt.</summary>
    internal int ZurueckBis = -1;
    /// <summary>Bis zu diesem Schritt darf es belegen, um eine Kreuzung freizuhalten.</summary>
    internal int HaltVor = int.MaxValue;
}

public sealed class Kran
{
    public long FreiUm;
    public int Bedient = -1;
}

public abstract class Verfahren(Welt welt)
{
    protected readonly Welt Welt = welt;
    public abstract string Name { get; }
    /// <summary>Schickt ein stehendes Fahrzeug zu einem freien Halteplatz. Falsch, wenn es gerade nicht geht.</summary>
    public abstract bool Fahre(Fahrzeug f, Halteplatz ziel);
    /// <summary>Ein Takt Bewegung. Wer ankommt, wird der Welt gemeldet.</summary>
    public abstract void Takt();
    public abstract bool Erscheine(Fahrzeug f);
    public abstract void Verschwinde(Fahrzeug f);
    public abstract void Zustand(ref Pruefsumme p);

    // ---------------------------------------------------------------- Schließt eine Fahrt jemanden ein? Für beide Verfahren gleich.

    /// <summary>
    /// Käme nach dieser Fahrt noch jeder hinaus? Der Reihe nach darf fahren, wer trotz aller Stehenden einen freien Weg zu einer Ausfahrt hat,
    /// Reach Stacker zu ihrem Stammplatz.
    /// Bleibt am Ende jemand übrig, wäre das eine Falle.
    /// </summary>
    protected bool Sicher(Fahrzeug f, Halteplatz ziel)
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

    private int Gefangene(Fahrzeug f, int fSteht)
    {
        var steht = Welt.Besetzt;
        if (Welt.Flaeche.Plaetze[fSteht].Art != Platzart.Ausfahrt) steht.Setze(fSteht);
        _uebrig.Clear();
        foreach (var g in Welt.Fahrzeuge)
        {
            int ort = g == f ? fSteht : g.Ort;
            if (Welt.Flaeche.Plaetze[ort].Art != Platzart.Ausfahrt && ort != g.Heim) _uebrig.Add((ort, g.Art.Nummer, g.Heim, g.Nummer));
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

    /// <summary>Wer jetzt festsitzt, zum Nachsehen.</summary>
    public string Fest()
    {
        if (Welt.Fahrzeuge.Count == 0 || Gefangene(Welt.Fahrzeuge[0], Welt.Fahrzeuge[0].Ort) == 0) return "";
        string s = "";
        foreach (var u in _uebrig) s += $" {u.Wer}@{u.Ort}";
        return s;
    }

    protected readonly List<(int Ort, int Art, int Heim, int Wer)> _uebrig = [];

    private bool KommtHinaus(int ort, int art, int heim, in Menge steht)
    {
        if (heim >= 0) return Frei(heim, steht);
        foreach (var p in Welt.Flaeche.Plaetze)
        {
            if (p.Art == Platzart.Ausfahrt && Frei(p.Nummer, steht)) return true;
        }
        return false;

        bool Frei(int nach, in Menge steht)
        {
            for (int v = 0; v < Wege.Varianten; v++)
            {
                var w = Welt.Wege.Hole(Fahrzeugart.Alle[art], ort, nach, v);
                if (w == null) return false;
                if (!w.Beruehrt.Trifft(steht)) return true;
            }
            return false;
        }
    }
}

/// <summary>Zähler für den Bericht. Sie beeinflussen nichts.</summary>
public sealed class Zaehler
{
    public long Umschlag, Fahrten, KeinPlan, Ausgewichen, Zurueckgesetzt, Ringe, Umsonst, Eigene, Aufgegeben;
}

/// <summary>
/// Der Betrieb auf einer Fläche: Krane beladen Zugmaschinen, Reach Stacker laden im Lager ab und beladen Lkw.
/// Wer wann wohin darf, ist für beide Verfahren gleich. Verschieden ist nur, wie gefahren wird.
/// </summary>
public sealed class Welt
{
    public const int TaktMs = 500, TakteJeTag = 172_800;

    public Flaeche Flaeche { get; }
    public Wege Wege { get; }
    public Verfahren Verfahren { get; }
    public List<Fahrzeug> Fahrzeuge { get; } = [];
    public Kran[] Krane { get; }
    public Zaehler Zaehler { get; } = new();
    public long Takt { get; private set; }
    private long _naechsteEinzelsuche;

    /// <summary>Eigene Wege zu suchen ist teuer und klappt selten. Deshalb erst nach vier Minuten, immer seltener, und nie zwei kurz nacheinander.</summary>
    public bool DarfSuchen(Fahrzeug f)
    {
        long wartet = Takt - f.WartetSeit;
        if (f.Grund != 1 || wartet < 480 || Takt < f.EigenerUm || Takt < _naechsteEinzelsuche) return false;
        f.EigenerUm = Takt + Math.Clamp(wartet / 2, 480, 2400);
        _naechsteEinzelsuche = Takt + 60;
        return true;
    }
    /// <summary>Plätze, auf denen jemand steht oder auf die jemand zufährt.</summary>
    public Menge Besetzt;
    /// <summary>Wer steht auf dem Platz oder fährt darauf zu? -1 heißt niemand.</summary>
    public int[] Inhaber { get; }
    private readonly Fahrzeug?[] _nach = new Fahrzeug?[4096];
    private readonly Zufall _zufall;
    private readonly int _lkw;
    private readonly List<Halteplatz>[] _lager;
    private readonly List<Halteplatz> _stellplaetze = [], _einfahrten = [], _ausfahrten = [];
    private int _naechste, _zuege, _draussenVoll, _draussenLeer;
    private readonly List<Fahrzeug> _reihe = [];

    public Welt(Flaeche f, bool felder, int stapler, int zuege, int lkw, long startwert, Wege? wege = null)
    {
        Flaeche = f;
        Wege = wege ?? new Wege(f);
        Krane = new Kran[f.Krane];
        for (int i = 0; i < Krane.Length; i++) Krane[i] = new Kran();
        Inhaber = new int[f.Plaetze.Count];
        Array.Fill(Inhaber, -1);
        _zufall = new Zufall(startwert);
        _lkw = lkw;
        _zuege = zuege;
        _lager = new List<Halteplatz>[f.Lager];
        for (int i = 0; i < _lager.Length; i++) _lager[i] = [];
        var heime = new List<Halteplatz>();
        foreach (var p in f.Plaetze)
            switch (p.Art)
            {
                case Platzart.Lager when Wege.Brauchbar(p): _lager[p.Gehoert].Add(p); break;
                case Platzart.Stellplatz: _stellplaetze.Add(p); break;
                case Platzart.Staplerheim: heime.Add(p); break;
                case Platzart.Einfahrt: _einfahrten.Add(p); break;
                case Platzart.Ausfahrt: _ausfahrten.Add(p); break;
            }
        Verfahren = felder ? new Felder(this) : new Ausweichen(this);
        if (stapler > heime.Count || zuege > _stellplaetze.Count) throw new InvalidOperationException("Zu wenige Stellplätze für diese Flotte");
        for (int i = 0; i < stapler; i++) Neu(Fahrzeugart.Stapler, heime[i * heime.Count / stapler], Phase.Bereit);
        for (int i = 0; i < zuege; i++) Neu(Fahrzeugart.Zug, _stellplaetze[i * _stellplaetze.Count / zuege], Phase.WillZumKran);
    }

    public Fahrzeug Nummer(int nr) => _nach[nr & 4095]!;

    private Fahrzeug? Neu(int art, Halteplatz p, Phase phase)
    {
        var f = new Fahrzeug
        {
            Nummer = _naechste, Art = Fahrzeugart.Alle[art], Zufall = new Zufall(_zufall.Stand * 31 + _naechste * 7919L), Ort = p.Nummer, Phase = phase, StehtSeit = Takt, WartetSeit = Takt,
            Heim = art == Fahrzeugart.Stapler ? p.Nummer : -1, Lage = p.Lage(Fahrzeugart.Alle[art]),
        };
        if (!Verfahren.Erscheine(f)) return null;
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
        if (Flaeche.Plaetze[platz].Art == Platzart.Ausfahrt) return;
        Besetzt.Setze(platz);
        Inhaber[platz] = f.Nummer;
    }

    private void Raeume(int platz)
    {
        if (Flaeche.Plaetze[platz].Art == Platzart.Ausfahrt) return;
        Besetzt.Loesche(platz);
        Inhaber[platz] = -1;
    }

    /// <summary>Schickt f los, wenn der Platz frei ist und das Verfahren einen Weg hat.</summary>
    private bool Losfahren(Fahrzeug f, Halteplatz ziel)
    {
        int alt = f.Ort;
        if (ziel.Nummer == alt) return false;
        // Für den, der am längsten wartet, bleiben Ziel und Weg frei
        if (_vorrang >= 0 && f.Nummer != _vorrang && ziel.Art is not (Platzart.Ausfahrt or Platzart.Stapler)
            && (_freihalten.Hat(ziel.Nummer) || ziel.Partner >= 0 && _freihalten.Hat(ziel.Partner))) return false;
        Besetzt.Loesche(alt);
        bool gut = (ziel.Art == Platzart.Ausfahrt || !ziel.Konflikt.Trifft(Besetzt)) && Verfahren.Fahre(f, ziel);
        if (!gut) { Besetzt.Setze(alt); return false; }
        Raeume(alt);
        f.Von = alt;
        Belege(f, ziel.Nummer);
        f.Faehrt = true;
        Zaehler.Fahrten++;
        return true;
    }

    // ---------------------------------------------------------------- Ein Takt

    public void Schritt()
    {
        Takt++;
        Verfahren.Takt();
        for (int i = 0; i < Fahrzeuge.Count; i++)
        {
            var f = Fahrzeuge[i];
            if (f.Phase == Phase.WirdBedient && Takt >= f.FertigUm) Bedient(f);
        }
        Kranarbeit();
        if (Takt % 4 == 0) Verteile();
        if (Takt % 20 == 0) Zufluss();
    }

    /// <summary>Das Verfahren meldet: Fahrzeug steht auf seinem Platz.</summary>
    internal void Angekommen(Fahrzeug f)
    {
        f.Faehrt = false;
        f.Weg = null;
        f.Tempo = 0;
        f.WiederUm = 0;
        f.StehtSeit = Takt;
        var p = Flaeche.Plaetze[f.Ort];
        f.Lage = p.Lage(f.Art);
        switch (p.Art)
        {
            case Platzart.Kran: f.Phase = Phase.AmKran; f.WartetSeit = Takt; break;
            case Platzart.Lager: f.Phase = Phase.AmLager; f.WartetSeit = Takt; break;
            case Platzart.Stapler:
                // Der Partner steht schon da, denn vorher fährt kein Reach Stacker los
                var lkw = Nummer(f.Partner);
                int dauer = f.Zufall.Zwischen(180, 300);
                f.Phase = Phase.Arbeitet;
                lkw.Phase = Phase.WirdBedient;
                f.FertigUm = lkw.FertigUm = Takt + dauer;
                break;
            case Platzart.Ausfahrt:
                Verfahren.Verschwinde(f);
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
        var p = Flaeche.Plaetze[f.Ort];
        if (p.Art == Platzart.Kran)
        {
            f.Voll = true;
            Krane[p.Gehoert].Bedient = -1;
            f.Phase = Phase.WillInsLager;
            f.Soll = f.Zufall.Unter(_lager.Length);
            return;
        }
        Zaehler.Umschlag++;
        var stapler = Nummer(f.Partner);
        stapler.Phase = Phase.Bereit;
        stapler.Partner = f.Partner = -1;
        stapler.StehtSeit = stapler.WartetSeit = Takt;
        if (f.Art.Nummer == Fahrzeugart.Zug)
        {
            f.Voll = false;
            f.Phase = Phase.WillZumKran;
            f.Soll = -1;
        }
        else if (--f.NochFahrten > 0)
        {
            f.Phase = Phase.WillInsLager;
            f.Soll = (f.Soll + 1 + f.Zufall.Unter(_lager.Length - 1)) % _lager.Length;
        }
        else f.Phase = Phase.WillHinaus;
    }

    private void Kranarbeit()
    {
        for (int k = 0; k < Krane.Length; k++)
        {
            if (Krane[k].Bedient >= 0) continue;
            Fahrzeug? dran = null;
            foreach (var f in Fahrzeuge)
                if (f.Phase == Phase.AmKran && Flaeche.Plaetze[f.Ort].Gehoert == k && (dran == null || f.WartetSeit < dran.WartetSeit)) dran = f;
            if (dran == null) continue;
            dran.Phase = Phase.WirdBedient;
            dran.FertigUm = Takt + dran.Zufall.Zwischen(150, 240);
            Krane[k].Bedient = dran.Nummer;
        }
    }

    /// <summary>Wer am längsten wartet, kommt zuerst dran.</summary>
    private void Verteile()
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
        int stelle = 0;
        foreach (var f in _reihe)
        {
            stelle++;
            // Ein Reach Stacker kann in dieser Runde schon gerufen worden sein
            if (f.Faehrt || Takt < f.WiederUm) continue;
            f.WiederUm = Takt + (stelle <= 4 ? 4 : Math.Clamp((Takt - f.WartetSeit) / 10, 4, 40));
            var hier = Flaeche.Plaetze[f.Ort];
            switch (f.Phase)
            {
                case Phase.WillZumKran: ZumKran(f, hier); break;
                case Phase.WillInsLager: InsLager(f, hier); break;
                case Phase.AmLager:
                    if (f.Partner >= 0) break;
                    RufeStapler(f, hier);
                    // Kommt auch nach zehn Minuten keiner durch, macht das Fahrzeug Platz und versucht es später noch einmal
                    if (f.Partner < 0 && Takt - f.WartetSeit > 1200 && EinerFrei())
                    {
                        Parke(f, 0);
                        if (f.Faehrt) { f.Phase = Phase.WillInsLager; Zaehler.Umsonst++; }
                    }
                    break;
                case Phase.WillHinaus: Hinaus(f); break;
                case Phase.Bereit when f.Ort != f.Heim && Takt - f.WartetSeit > 120: Losfahren(f, Flaeche.Plaetze[f.Heim]); break;
            }
            // Wer zehn Minuten keinen nächsten Platz bekommt und dabei im Weg steht, fährt vom Hof und kommt später wieder
            if (!f.Faehrt && f.Phase is Phase.WillInsLager or Phase.WillZumKran && hier.Art is Platzart.Lager or Platzart.Kran && Takt - f.WartetSeit > 1200 && !f.Faehrt)
            {
                Hinaus(f);
                if (f.Faehrt) Zaehler.Aufgegeben++;
            }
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
                else if (f.Phase == Phase.WillZumKran)
                {
                    foreach (var p in Flaeche.Plaetze) if (nach < 0 && p.Art == Platzart.Kranschlange && p.Gehoert == f.Soll) nach = p.Nummer;
                }
                else if (_lager[f.Soll] is { Count: > 0 } lager) nach = lager[f.Nummer % lager.Count].Nummer;
                if (nach < 0) return;
                _vorrang = f.Nummer;
                _freihalten = Wege.Hole(f.Art, f.Ort, nach, 0)?.Beruehrt ?? default;
                return;
            }
        }

        bool Will(Fahrzeug f, int stufe)
        {
            if (Takt - f.WartetSeit < 1200) return false;
            var hier = Flaeche.Plaetze[f.Ort].Art;
            if (stufe == 0) return hier is Platzart.Lager or Platzart.Kran && f.Phase is Phase.WillHinaus or Phase.WillInsLager or Phase.WillZumKran || hier == Platzart.Stapler && f.Phase == Phase.Bereit;
            return hier == Platzart.Stellplatz && f.Soll >= 0 && f.Phase is Phase.WillInsLager or Phase.WillZumKran;
        }
    }

    private void ZumKran(Fahrzeug f, Halteplatz hier)
    {
        if (f.Soll < 0)
        {
            int beste = int.MaxValue;
            for (int k = 0; k < Krane.Length; k++)
            {
                int dort = 0;
                foreach (var g in Fahrzeuge) if (g.Art.Nummer == Fahrzeugart.Zug && !g.Voll && g != f && g.Soll == k) dort++;
                if (dort < beste) (beste, f.Soll) = (dort, k);
            }
        }
        foreach (var p in Flaeche.Plaetze) if (p.Art == Platzart.Kran && p.Gehoert == f.Soll && Losfahren(f, p)) return;
        if (hier.Art == Platzart.Kranschlange) return;
        foreach (var p in Flaeche.Plaetze) if (p.Art == Platzart.Kranschlange && p.Gehoert == f.Soll && Losfahren(f, p)) return;
        if (hier.Art != Platzart.Stellplatz) Parke(f, 0);
        // Kommt es dort zehn Minuten nicht hin, versucht es den nächsten Kran
        if (!f.Faehrt && Takt - f.WartetSeit > 1200 && Takt / 4 % 60 == f.Nummer % 60) f.Soll = (f.Soll + 1) % Krane.Length;
    }

    private void InsLager(Fahrzeug f, Halteplatz hier)
    {
        // Nach drei Minuten ist jedes Lager recht
        int wieviele = Takt - f.WartetSeit > 360 ? _lager.Length : 1;
        for (int i = 0; i < wieviele; i++)
        {
            var lager = _lager[(f.Soll + i) % _lager.Length];
            int ab = lager.Count == 0 ? 0 : (f.Nummer + (int)(Takt / 4 % 7)) % lager.Count;
            for (int k = 0; k < lager.Count; k++) 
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
        foreach (var f in Fahrzeuge)
        {
            if (f.Heim < 0) continue;
            for (int v = 0; v < Wege.Varianten; v++)
            {
                var w = Wege.Hole(f.Art, f.Heim, p.Partner, v);
                if (w == null) break;
                var weg = w.Beruehrt;
                bool frei = true;
                foreach (var lager in _lager) foreach (var q in lager) frei &= !(Besetzt.Hat(q.Nummer) && weg.Hat(q.Nummer));
                if (frei) return true;
            }
        }
        return false;
    }

    /// <summary>Auf den Parkplatz. Für ein Drittel der Zugmaschinen bleibt dort Platz, damit sie den Kran räumen können.</summary>
    private void Parke(Fahrzeug f, int reserve)
    {
        int frei = 0, eigene = 0;
        foreach (var p in _stellplaetze) if (!Besetzt.Hat(p.Nummer)) frei++;
        if (reserve > 0)
        {
            foreach (var g in Fahrzeuge) if (g.Art.Nummer == Fahrzeugart.Zug && Flaeche.Plaetze[g.Ort].Art == Platzart.Stellplatz) eigene++;
            if (frei <= reserve - eigene) return;
        }
        int ab = (f.Nummer * 7 + (int)(Takt / 4 % 11)) % _stellplaetze.Count, versuche = 0;
        for (int k = 0; k < _stellplaetze.Count && versuche < 6; k++)
        {
            var p = _stellplaetze[(ab + k) % _stellplaetze.Count];
            if (Besetzt.Hat(p.Nummer)) continue;
            versuche++;
            if (Losfahren(f, p)) return;
        }
    }

    private void RufeStapler(Fahrzeug lkw, Halteplatz hier)
    {
        var platz = Flaeche.Plaetze[hier.Partner];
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
            if (_draussenVoll + _draussenLeer > 0 && !Besetzt.Hat(p.Nummer))
            {
                bool voll = _draussenVoll > 0;
                var z = Neu(Fahrzeugart.Zug, p, voll ? Phase.WillInsLager : Phase.WillZumKran);
                if (z == null) continue;
                z.Voll = voll;
                if (voll) { z.Soll = z.Zufall.Unter(_lager.Length); _draussenVoll--; } else _draussenLeer--;
                continue;
            }
            if (da >= _lkw) return;
            if (Besetzt.Hat(p.Nummer)) continue;
            var f = Neu(Fahrzeugart.Lkw, p, Phase.WillInsLager);
            if (f == null) continue;
            f.Soll = f.Zufall.Unter(_lager.Length);
            // Bei großen Flotten schafft die Zufahrt nicht genug Nachschub, dann bleibt jeder für mehrere Fahrten
            f.NochFahrten = _lkw > 40 ? f.Zufall.Zwischen(3, 7) : f.Zufall.Unter(100) < 30 ? 2 : 1;
            da++;
        }
    }

    public ulong Summe()
    {
        var p = new Pruefsumme();
        p.Wert(Takt);
        p.Wert(_zufall.Stand);
        p.Wert(_naechste);
        p.Wert(_naechsteEinzelsuche);
        p.Wert(_draussenVoll * 1000 + _draussenLeer);
        foreach (var k in Krane) p.Wert(k.Bedient);
        foreach (var f in Fahrzeuge)
        {
            p.Wert(f.Nummer);
            p.Wert(f.Ort);
            p.Wert((int)f.Phase * 8 + (f.Faehrt ? 1 : 0) + (f.Voll ? 2 : 0));
            p.Wert(f.Zufall.Stand);
            p.Wert(f.Soll * 16 + f.NochFahrten);
            p.Wert(f.Partner);
            p.Wert(f.WartetSeit);
            p.Wert(f.StehtSeit);
            p.Wert(f.FertigUm);
            p.Wert(f.WiederUm);
            p.Wert(f.EigenerUm);
            p.Wert(f.Schritt);
            p.Wert(f.Mm);
            p.Wert(f.Tempo);
            p.Wert(f.Lage.X);
            p.Wert(f.Lage.Y);
            p.Wert(f.Lage.Richtung * 65536L + f.Lage.Hinten);
        }
        Verfahren.Zustand(ref p);
        return p.Ergebnis;
    }
}

/// <summary>Ein gefundener Weg in Kurzform: nur die Lenkstücke und was zum Entscheiden nötig ist. Rund 1 KB statt 40.</summary>
public sealed class Route
{
    public required int Schluessel { get; init; }
    public required Stueck[] Stuecke { get; init; }
    /// <summary>Halteplätze, die der Weg berührt, auch Anfang und Ziel.</summary>
    public required Menge Beruehrt { get; init; }
    public required int Freifahrt { get; init; }
}

/// <summary>
/// Merkt sich gefundene Wege, solange sich die Fläche nicht ändert. Von A nach B gibt es zwei verschiedene.
/// Ein Weg hängt nur von Fahrzeugart, Anfang und Ziel ab. Wann und wo er gerechnet wurde, ist deshalb egal.
/// </summary>
public sealed class Wege(Flaeche f)
{
    public const int Varianten = 2, Ausgeschrieben = 4000;
    private readonly Dictionary<int, Route?> _routen = [];
    private readonly Dictionary<int, Weg> _voll = [];
    private readonly Queue<int> _alter = new();
    private readonly Dictionary<int, int[]> _ruhe = [];
    private readonly Wegbauer _bauer = new(f);
    public Flaeche Flaeche => f;
    public Wegsuche Suche { get; } = new(f);
    public int Anzahl => _routen.Count;
    public long Gebaut { get; private set; }

    public static int Schluessel(int art, int von, int nach, int variante) => ((von * Menge.Groesse + nach) * Fahrzeugart.Anzahl + art) * Varianten + variante;

    public Route? Hole(Fahrzeugart a, int von, int nach, int variante)
    {
        int s = Schluessel(a.Nummer, von, nach, variante);
        if (_routen.TryGetValue(s, out var r)) return r;
        r = Rechne(a, von, nach, variante);
        _routen[s] = r;
        return r;
    }

    public IReadOnlyDictionary<int, Route?> Alle => _routen;

    /// <summary>Für vorgerechnete Wege.</summary>
    public void Lege(int schluessel, Route? r) => _routen[schluessel] = r;

    /// <summary>Am besten um alle Plätze und fremden Gassen herum, sonst durch eine Gasse, sonst auch über Plätze, die dann frei sein müssen.</summary>
    public Route? Rechne(Fahrzeugart a, int von, int nach, int variante)
    {
        var ab = f.Plaetze[von].Lage(a);
        var ziel = f.Plaetze[nach];
        var st = Suche.Suche(a, ab, von, ziel, variante, true, 30_000)
            ?? Suche.Suche(a, ab, von, ziel, variante, true, 30_000, null, true)
            ?? Suche.Suche(a, ab, von, ziel, variante, false, 60_000, f.Heime);
        if (st == null) return null;
        var w = _bauer.Baue(a, ab, f.Plaetze[nach].Lage(a), st);
        return new Route { Schluessel = Schluessel(a.Nummer, von, nach, variante), Stuecke = st.ToArray(), Beruehrt = w.Beruehrt, Freifahrt = w.Freifahrt };
    }

    /// <summary>Schreibt einen Weg mit allen berührten Zellen aus.</summary>
    public Weg Voll(Fahrzeugart a, int von, int nach, Route r)
    {
        if (_voll.TryGetValue(r.Schluessel, out var w)) return w;
        Gebaut++;
        w = _bauer.Baue(a, f.Plaetze[von].Lage(a), f.Plaetze[nach].Lage(a), r.Stuecke);
        if (_alter.Count >= Ausgeschrieben) _voll.Remove(_alter.Dequeue());
        _alter.Enqueue(r.Schluessel);
        return _voll[r.Schluessel] = w;
    }

    /// <summary>Ein eigener Weg um die herum, die gerade irgendwo stehen. Wird nicht gemerkt.</summary>
    public Weg? Eigener(Fahrzeugart a, in Lage ab, int von, int nach, in Menge besetzt, int grenze)
    {
        var st = Suche.Suche(a, ab, von, f.Plaetze[nach], 0, false, grenze, besetzt);
        return st == null ? null : _bauer.Baue(a, ab, f.Plaetze[nach].Lage(a), st);
    }

    /// <summary>Unterwegs eine neue Linie: um besetzte Plätze und um alle herum, die gerade irgendwo stehen.</summary>
    public Weg? Umweg(Fahrzeugart a, in Lage ab, int nach, in Menge besetzt, List<Rechteck> stehende, int grenze)
    {
        Suche.Stehende.AddRange(stehende);
        var st = Suche.Suche(a, ab, -1, f.Plaetze[nach], 0, false, grenze, besetzt);
        Suche.Stehende.Clear();
        return st == null ? null : _bauer.Baue(a, ab, f.Plaetze[nach].Lage(a), st);
    }

    /// <summary>Kommt ein Lkw von der Einfahrt auf diesen Lagerplatz und wieder hinaus, und erreicht ihn ein Reach Stacker?</summary>
    public bool Brauchbar(Halteplatz p)
    {
        var lkw = Fahrzeugart.Alle[Fahrzeugart.Lkw];
        bool hinein = false, hinaus = false, stapler = false;
        foreach (var q in f.Plaetze)
        {
            if (q.Art == Platzart.Einfahrt && !hinein) hinein = Hole(lkw, q.Nummer, p.Nummer, 0) != null;
            if (q.Art == Platzart.Ausfahrt && !hinaus) hinaus = Hole(lkw, p.Nummer, q.Nummer, 0) != null;
            if (q.Art == Platzart.Staplerheim && !stapler) stapler = Hole(Fahrzeugart.Alle[Fahrzeugart.Stapler], q.Nummer, p.Partner, 0) != null;
            if (hinein && hinaus && stapler) return true;
        }
        return false;
    }

    /// <summary>Zellen, die ein Fahrzeug belegt, solange es auf dem Platz steht. Aufsteigend, jede einmal.</summary>
    public int[] Ruhe(Fahrzeugart a, int platz)
    {
        int s = platz * Fahrzeugart.Anzahl + a.Nummer;
        if (_ruhe.TryGetValue(s, out var z)) return z;
        var liste = new List<int>();
        f.Raster(a, f.Plaetze[platz].Lage(a), Weg.Rand, liste);
        liste.Sort();
        int n = 0;
        for (int i = 0; i < liste.Count; i++) if (i == 0 || liste[i] != liste[i - 1]) liste[n++] = liste[i];
        liste.RemoveRange(n, liste.Count - n);
        return _ruhe[s] = liste.ToArray();
    }
}
