using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

/// <summary>
/// Ein Umbau im Betrieb. Alle Zeitpunkte sind Takte und hängen nur vom Spielstand ab, nie davon, wie schnell der Rechner ist:
/// Die neuen Wege entstehen nebenher und gelten genau „Vorlauf“ Takte nach dem Beginn.
/// </summary>
public sealed class Baustelle
{
    public required Anlage Anlage { get; init; }
    /// <summary>Genau eins von beiden ist gesetzt.</summary>
    public required Bauwerk? Dazu { get; init; }
    public required Bauwerk? Weg { get; init; }
    public required long Seit { get; init; }
    public long Los { get; internal set; } = -1;
    /// <summary>Takt, ab dem die Mauern stehen: wenn der Letzte, der dort noch durchfahren wollte, heraus ist.</summary>
    public long FestUm { get; internal set; } = -1;
    public bool Uebernommen { get; internal set; }
    public bool Steht { get; internal set; }
    internal Flaeche? Flaeche;
    internal Netz? Netz;
}

// Bauen, Räumen, Ersetzen und Abreißen. Das Rechnen der neuen Wege stammt aus Auftrag H.
public sealed partial class Hafen
{
    /// <summary>90 Sekunden Hafenzeit für die neuen Wege, 15 Minuten für das Nachbessern. Bei Faktor 30 sind das 3 und 30 Sekunden.</summary>
    public const int Vorlauf = 180, Nachlauf = 1800;

    public Baustelle? Baustelle { get; private set; }
    private Menge _gesperrt;
    /// <summary>Anlagen, die gebaut oder abgerissen werden sollen, in der Reihenfolge der Befehle.</summary>
    private readonly List<int> _baufolge = [];
    private long _besserUm = -1;
    /// <summary>Weder Baustelle noch Nachbessern: Die Wege bleiben erst einmal so.</summary>
    public bool WegeFertig => _besserUm < 0 && Baustelle == null && Netz.Offen == 0;
    private Netz? _besser;
    private Abbruch? _abbruch;

    /// <summary>Was sich mit nichts überdeckt, geht. Terminalstraßen dürfen über Ladeplätze laufen, sie sind kein Hindernis.</summary>
    private string? Passt(Bauteil t, out Bauwerk? werk)
    {
        werk = null;
        if (Muster.Mangel(t) is { } mangel) return mangel;
        if (t.Kran && t.Y != 0) return "Der Kran muss am Kai stehen";
        if (_nummern.Frei < 170) return "Der Hafen hat schon zu viele Halteplätze";
        var probe = new Nummern();
        var b = Muster.Stelle(t, 0, probe.Platz);
        foreach (var r in b.Umrisse)
        {
            var (hx, hy) = r.Halb();
            bool offen = t.Art == Teilart.Zufahrt;
            // 5 mm Spiel, weil das Drehen rundet: Ein Kran beginnt genau an der Kaikante
            if (!offen && (r.X - hx < -5 || r.Y - hy < -5 || r.X + hx > Gelaende.Breite + 5 || r.Y + hy > Gelaende.Hoehe + 5)) return "Liegt nicht ganz auf der Fläche";
            foreach (var a in Anlagen)
            {
                if (Ueberdeckt(t, b, a.Teil, a.Werk)) return $"Überdeckt {a.Name}";
            }
        }
        werk = b;
        return null;
    }

    private static bool Vertraegt(Bauteil a, Bauteil b) => a.Art == Teilart.Strasse && b.Art is Teilart.Halde or Teilart.Strasse or Teilart.Zufahrt || b.Art == Teilart.Strasse && a.Art is Teilart.Halde or Teilart.Zufahrt;

    private static bool Ueberdeckt(Bauteil a, Bauwerk wa, Bauteil b, Bauwerk? wb)
    {
        wb ??= Muster.Stelle(b, 0, new Nummern().Platz);
        // Eine Straße darf über den Ladeplatz, aber nicht durch die Schüttung
        bool nurFest = Vertraegt(a, b) && (a.Art == Teilart.Halde || b.Art == Teilart.Halde);
        if (Vertraegt(a, b) && !nurFest) return false;
        foreach (var r in nurFest ? wa.Fest : wa.Umrisse) foreach (var q in nurFest ? wb.Fest : wb.Umrisse) if (r.Trifft(q, 0)) return true;
        return false;
    }

    private void Bauarbeit()
    {
        // Lager und Halden, die weg sollen, sind erst dran, wenn sie leer sind
        foreach (var a in Anlagen)
            if (a.Phase == Anlagenphase.WirdGeraeumt && Geraeumt(a)) { a.Phase = Anlagenphase.WirdAbgerissen; _baufolge.Add(a.Nr); }
        if (Baustelle == null && _baufolge.Count > 0) Beginne();
        if (Baustelle is not { } b) return;
        if (b.Weg != null && b.Los < 0 && Verlassen()) Rechne(b);
        if (b.Los >= 0 && !b.Uebernommen && Takt >= b.Los + Vorlauf)
        {
            _hintergrund.Warte();
            (Flaeche, Netz) = (b.Flaeche!, b.Netz!);
            _wegeSeit = Takt;
            if (b.Weg is { } w)
            {
                foreach (var p in w.Plaetze) { _gesperrt.Loesche(p.Nummer); Vergiss(p.Nummer); }
                _nummern.Zurueck(w);
                Felder.Gib(w);
                foreach (var r in w.Fest) Feste.Remove(r);
                FesteStand++;
                Abgerissen(b.Anlage);
            }
            else b.Anlage.Phase = Anlagenphase.Steht;
            Ordne();
            // Die laufende Runde kennt noch die alten Plätze
            _reihe.Clear();
            _stelle = 0;
            b.Uebernommen = true;
        }
        if (b.Dazu is { } dazu && !b.Steht && Takt >= b.FestUm)
        {
            Feste.AddRange(dazu.Fest);
            FesteStand++;
            b.Steht = true;
        }
        if (b.Uebernommen && (b.Steht || b.Dazu == null)) {
            // Ab jetzt führt kein Weg mehr durch die Mauern. Die Sperre würde nur noch die aufhalten, die dicht davor halten oder darunter hindurchdürfen.
            if (b.Dazu != null) Felder.Gib(b.Dazu);
            Zaehler.Umbauten++;
            Baustelle = null;
        }

        bool Verlassen()
        {
            foreach (var f in Fahrzeuge) if (_gesperrt.Hat(f.Ort) || f.Heim >= 0 && _gesperrt.Hat(f.Heim)) return false;
            return Boden.Leer || !Boden.Trifft(_gesperrt);
        }
    }

    private void Beginne()
    {
        var a = Anlage(_baufolge[0])!;
        _baufolge.RemoveAt(0);
        if (_besserUm >= 0) { _abbruch!.Ja = true; _besserUm = -1; }
        if (a.Phase == Anlagenphase.WirdAbgerissen)
        {
            Baustelle = new Baustelle { Anlage = a, Dazu = null, Weg = a.Werk, Seit = Takt };
            foreach (var p in a.Werk!.Plaetze) _gesperrt.Setze(p.Nummer);
            return;
        }
        a.Werk = Muster.Stelle(a.Teil, _nummern.Werk(), _nummern.Platz);
        a.Phase = Anlagenphase.ImBau;
        Baustelle = new Baustelle { Anlage = a, Dazu = a.Werk, Weg = null, Seit = Takt, FestUm = (Felder.Sperre(a.Werk) + TaktMs - 1) / TaktMs };
        Rechne(Baustelle);
    }

    private void Rechne(Baustelle b)
    {
        b.Los = Takt;
        var (f, n, l) = (Flaeche, Netz, _laeufer);
        _hintergrund.Starte(() =>
        {
            b.Flaeche = f.Mit(b.Dazu, b.Weg, l);
            b.Netz = Netz.Baue(b.Flaeche, l, n, b.Dazu, b.Weg);
        });
    }

    /// <summary>Nach dem Abriss: Entweder ist die Fläche frei, oder am selben Platz entsteht unter derselben Nummer das Neue.</summary>
    private void Abgerissen(Anlage alt)
    {
        int i = Anlagen.IndexOf(alt);
        Anlagen.RemoveAt(i);
        if (alt.Danach is not { } neu) { Linien.RemoveAll(l => l.Kran == alt.Nr || l.Ziel == alt.Nr); return; }
        var a = Neu(neu);
        a.Phase = Anlagenphase.Geplant;
        if (a is Lager l && alt is Lager vorher) l.Annahme = vorher.Annahme || vorher.DanachAnnehmen;
        _baufolge.Insert(0, a.Nr);
    }

    /// <summary>Seit wann die Wege so sind, wie sie sind.</summary>
    private long _wegeSeit;

    /// <summary>Nach einem Umbau in Ruhe kürzere Wege suchen. Kommt vorher der nächste Umbau, wird das verworfen und danach mit erledigt.</summary>
    private void Nachbessern()
    {
        if (Takt == _besserUm)
        {
            _hintergrund.Warte();
            Netz = _besser!;
            _wegeSeit = Takt;
            _besserUm = -1;
            StaemmeNeu();
            Zaehler.Nachgebessert++;
        }
        if (_besserUm >= 0 || Baustelle != null || Netz.Offen == 0) return;
        _besserUm = Takt + Nachlauf;
        var (n, l, a) = (Netz, _laeufer, _abbruch = new Abbruch());
        _hintergrund.Starte(() => _besser = n.Bessere(l, a), true);
    }

    // ---------------------------------------------------------------- Räumen

    /// <summary>Leer, und niemand ist mehr dorthin oder von dort unterwegs?</summary>
    private bool Geraeumt(Anlage a)
    {
        if (a is Kran k) return k.Schiff == null && k.Zustand == Kranphase.Frei && !Boden.Trifft(Alle(a)) && !Unterwegs(a.Nr);
        if (a is Lager l) return l.Bestand == 0 && l.Unterwegs == 0 && !Unterwegs(a.Nr);
        if (a is Halde h) return h.Kg == 0 && h.Unterwegs == 0 && !Unterwegs(a.Nr);
        return true;
    }

    private static Menge Alle(Anlage a) { var m = new Menge(); foreach (var p in a.Plaetze) m.Setze(p.Nummer); return m; }

    private bool Unterwegs(int nr)
    {
        foreach (var f in Fahrzeuge) if (f.Ziel == nr || f.Quelle == nr) return true;
        return false;
    }

    /// <summary>Wie viel aus diesem Lager woanders unterkäme. Platz, den Schiffe schon freigehalten haben, zählt nicht mit.</summary>
    private int PlatzWoanders(Anlage weg, int ware)
    {
        int frei = 0;
        foreach (var a in Anlagen) if (a != weg && Aufnahme(a, ware) is var g && g.Leer) frei += FreiIn(a);
        return frei;
    }

    /// <summary>Was fehlt, damit alles umziehen kann. Null heißt: Es passt.</summary>
    private Antwort Umzugsplatz(Anlage a)
    {
        if (a is Lager l)
        {
            // Kühlcontainer brauchen Strom und zuerst ihren Platz, der Rest passt überall
            int mitStrom = 0, alle = l.Bestand + l.Unterwegs;
            foreach (var c in Container) if (c.Lager == a.Nr && Ware(c.Ware).BrauchtStrom) mitStrom++;
            int freiStrom = 0, frei = 0;
            foreach (var b in Anlagen) if (b != a && b is Lager { Steht: true, Annahme: true, Raeumt: false, Phase: Anlagenphase.Steht } z) { frei += FreiIn(z); if (z.Teil.Wert == 1) freiStrom += FreiIn(z); }
            int fehlt = Math.Max(alle - frei, mitStrom - freiStrom);
            return fehlt > 0 ? new(false, $"Es fehlt Platz für {Zahlwort(fehlt)} Container") : new(true, "");
        }
        if (a is Halde { Ware: >= 0 } h)
        {
            int fehlt = h.Kg + h.Unterwegs - PlatzWoanders(h, h.Ware);
            return fehlt > 0 ? new(false, $"Es fehlt Platz für {Tonnen(fehlt)} {Ware(h.Ware).Name}") : new(true, "");
        }
        return new(true, "");
    }
}
