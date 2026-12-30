using System;
using System.Collections.Generic;
using System.IO;

namespace Portsim.Simulation;

/// <summary>Was ein Bauvorhaben ergäbe.</summary>
/// <param name="Grund">Warum es nicht geht. Leer heißt: Es geht.</param>
/// <param name="ImWeg">Nummer des Bauwerks, an dem es scheitert, sonst 0.</param>
/// <param name="Plan">Der Hafen danach, oder null.</param>
/// <param name="Nr">Die Nummer, die das Bauwerk darin hat.</param>
public sealed record Vorschau(string Grund, int ImWeg, Hafenplan? Plan, int Nr);

/// <summary>
/// Bauen, Abreißen, Umbenennen und Rückgängig. Jeder Schritt ändert nur die Liste der Bauwerke.
/// Daraus entsteht ein neuer Plan, und der Betrieb zieht um. Geht das nicht, bleibt alles beim Alten, und der Spieler erfährt den Grund.
/// </summary>
public sealed partial class Welt
{
    private const int MeisteWerke = 1_500, MeisteSchritte = 50;

    /// <summary>Ein Eingriff des Spielers: welche Bauwerke er betraf und wie sie davor waren. Vorher null heißt: Es gab sie noch nicht.</summary>
    private sealed class Eingriff
    {
        internal readonly List<(int Nr, Bauwerk? Vorher)> Werke = new();

        internal void Zustand(Ablage a)
        {
            int anzahl = Werke.Count;
            a.Wert(ref anzahl);
            if (anzahl is < 0 or > 10_000) throw new InvalidDataException("Eingriff mit unmöglicher Länge");
            if (!a.Laedt)
            {
                foreach (var (nr, vorher) in Werke)
                {
                    int n = nr, gab = vorher == null ? 0 : 1;
                    a.Wert(ref n);
                    a.Wert(ref gab);
                    vorher?.Schreibe(a);
                }
                return;
            }
            Werke.Clear();
            for (int i = 0; i < anzahl; i++)
            {
                int nr = 0, gab = 0;
                a.Wert(ref nr);
                a.Wert(ref gab);
                Werke.Add((nr, gab == 0 ? null : Bauwerk.Lies(a)));
            }
        }
    }

    private readonly List<Eingriff> _eingriffe = new();
    private int _letzteNr;

    /// <summary>Alles Gebaute, nach Nummern sortiert.</summary>
    public IReadOnlyList<Bauwerk> Werke => Hafen?.Plan.Werke ?? [];
    /// <summary>So viele Eingriffe lassen sich noch zurücknehmen.</summary>
    public int Rueckgaengig => _eingriffe.Count;

    public Bauwerk? FindeWerk(int nr)
    {
        foreach (var w in Werke) if (w.Nr == nr) return w;
        return null;
    }

    /// <summary>
    /// Bereitet eine Vorschau vor. Was zurückkommt, rechnet nur noch mit Unveränderlichem. Das Bild darf es deshalb nebenher aufrufen, während der Betrieb weiterläuft.
    /// Ob auch der laufende Betrieb umziehen kann, sagt danach <see cref="Passt"/>.
    /// </summary>
    public Func<Vorschau> Plane(Werkart art, int[] zahlen)
    {
        if (Hafen == null) return static () => new("Hier lässt sich nicht bauen.", 0, null, 0);
        Bauwerk neu;
        try { neu = Neues(art, zahlen, ""); }
        catch (Baufehler e) { var nein = new Vorschau(e.Message, e.Werk, null, 0); return () => nein; }
        var (vorgaben, karte) = (Hafen.Vorgaben, Karte);
        List<Bauwerk> werke = [.. Werke, neu];
        return () =>
        {
            try
            {
                var plan = Hafenplan.Baue(vorgaben, karte, werke);
                PruefeTerminal(plan, neu);
                return new("", 0, plan, neu.Nr);
            }
            catch (Baufehler e) { return new(e.Message, e.Werk == neu.Nr ? 0 : e.Werk, null, 0); }
        };
    }

    public Vorschau Passt(Vorschau v)
    {
        if (v.Plan == null) return v;
        try { Hafen!.Umgezogen(v.Plan); return v; }
        catch (Baufehler e) { return new(e.Message, e.Werk == v.Nr ? 0 : e.Werk, null, 0); }
    }

    /// <summary>Rechnet ein Bauvorhaben durch, ohne etwas zu ändern. Am Ende zählt trotzdem, was beim Ausführen des Befehls gilt.</summary>
    public Vorschau Probiere(Werkart art, int[] zahlen) => Passt(Plane(art, zahlen)());

    private static int Laenge(Werkart art) => art switch { Werkart.Strasse => 8, Werkart.Kaimauer => 4, Werkart.Containerlager or Werkart.Halde => 6, Werkart.Abstellplatz => 5, Werkart.Stellplaetze or Werkart.Parkplatz => 7, Werkart.Kran or Werkart.Licht => 3, _ => 2 };

    /// <summary>Prüft die Angaben und ergänzt, was sich von selbst ergibt.</summary>
    private Bauwerk Neues(Werkart art, int[] zahlen, string name)
    {
        if (!Enum.IsDefined(art)) throw new Baufehler("Das lässt sich nicht bauen.");
        if (Werke.Count >= MeisteWerke) throw new Baufehler($"Mehr als {MeisteWerke} Bauwerke gehen nicht.");
        bool passt = art == Werkart.Terminal ? zahlen.Length is >= 6 and <= 80 && zahlen.Length % 2 == 0 : art == Werkart.Kaimauer ? zahlen.Length is >= 4 and <= 80 && zahlen.Length % 2 == 0 : zahlen.Length == Laenge(art) || art == Werkart.Strasse && zahlen.Length == 12 || art == Werkart.Containerlager && zahlen.Length == 7;
        if (!passt) throw new Baufehler("Die Angaben sind unvollständig.");
        int grenze = 2 * Karte.Groesse;
        foreach (int z in zahlen) if (z < -grenze || z > grenze) throw new Baufehler("Das liegt außerhalb der Karte.");
        zahlen = (int[])zahlen.Clone();
        if (art == Werkart.Strasse)
        {
            (zahlen[4], zahlen[5], zahlen[6], zahlen[7]) = (zahlen[4] != 0 ? 1 : 0, Hafen!.Vorgaben.Strassentempo, 1, 0);
            var (a, b) = (Hafen.Plan.Angedockt((zahlen[0], zahlen[1])), Hafen.Plan.Angedockt((zahlen[2], zahlen[3])));
            if (a != b) (zahlen[0], zahlen[1], zahlen[2], zahlen[3]) = (a.X, a.Y, b.X, b.Y);
        }
        if (art is Werkart.Containerlager or Werkart.Halde or Werkart.Abstellplatz or Werkart.Parkplatz && zahlen[4] is not (1 or -1)) throw new Baufehler("Die Seite der Straße fehlt.");
        if (art == Werkart.Stellplaetze && zahlen[6] is < 1 or > 40) throw new Baufehler("Die Zahl der Stellplätze stimmt nicht.");
        if (art == Werkart.Containerlager)
        {
            // Blöcke, die gleich ausgerichtet sind, rechnen im selben Koordinatenkreuz. Nur so können Reach Stacker zwischen ihnen wechseln.
            var achse = Achse.Von((zahlen[0], zahlen[1]), (zahlen[2], zahlen[3])).Nordost;
            foreach (var b in Hafen!.Plan.Bloecke) if (b.Achse.Parallel(achse) && b.Achse.Gleich(achse) > 0) { achse = b.Achse; break; }
            zahlen = [.. zahlen[..6], zahlen.Length > 6 ? zahlen[6] : Block.Reihen, achse.Ex, achse.Ey];
        }
        return new Bauwerk(_letzteNr + 1, art, name.Length > 0 ? name : Bauwerk.FreierName(Werke, art, zahlen), zahlen);
    }

    private static void PruefeTerminal(Hafenplan plan, Bauwerk neu)
    {
        foreach (var t in plan.Terminals) if (t.Abriss && t.Werk != neu.Nr) foreach (int nr in plan.Inhalt(t.Werk)) if (nr == neu.Nr) throw new Baufehler($"{t.Name} wird gerade abgerissen.", t.Werk);
    }

    /// <summary>Zieht in einen Plan aus diesen Bauwerken um. Geht das nicht, ändert sich nichts.</summary>
    private void Uebernimm(IReadOnlyList<Bauwerk> werke) => Uebernimm(Hafenplan.Baue(Hafen!.Vorgaben, Karte, werke));

    private void Uebernimm(Hafenplan plan, (int Alt, int Neu)[]? teile = null)
    {
        Hafen = Hafen!.Umgezogen(plan, teile);
        Karte.Setze(plan.Hoehen);
        _abrissPause = 0; // jetzt ist etwas anders, vielleicht geht nun auch der Rest weg
    }

    private void Merke(Eingriff e)
    {
        _eingriffe.Add(e);
        if (_eingriffe.Count > MeisteSchritte) _eingriffe.RemoveAt(0);
    }

    private string Versuche(Action was)
    {
        if (Hafen == null) return "Hier lässt sich nicht bauen.";
        try { was(); return ""; }
        catch (Baufehler e) { return e.Message; }
    }

    private void Baue(Befehl b)
    {
        string name = b.Text.Trim();
        if (name.Length > NameLaenge) throw new Baufehler($"Der Name ist länger als {NameLaenge} Zeichen.");
        Baue((Werkart)b.Wert, [.. b.Zahlen], name);
    }

    private void Baue(Werkart art, int[] zahlen, string name = "")
    {
        var neu = Neues(art, zahlen, name);
        var plan = Hafenplan.Baue(Hafen!.Vorgaben, Karte, [.. Werke, neu]);
        PruefeTerminal(plan, neu);
        Uebernimm(plan);
        _letzteNr = neu.Nr;
        var e = new Eingriff();
        e.Werke.Add((neu.Nr, null));
        Merke(e);
    }

    private (int Terminal, Werkart Art) Geraet(Befehl b)
    {
        if (b.Zahlen.Count != 1 || (Werkart)b.Zahlen[0] is not (Werkart.Zugmaschine or Werkart.Stapler)) throw new Baufehler("Die Angaben sind unvollständig.");
        int t = Array.FindIndex(Hafen!.Plan.Terminals, t => t.Werk == b.Wert);
        return t >= 0 ? (t, (Werkart)b.Zahlen[0]) : throw new Baufehler("Dieses Terminal gibt es nicht mehr.");
    }

    private void Kaufe(Befehl b)
    {
        var (t, art) = Geraet(b);
        var plan = Hafen!.Plan;
        if (art == Werkart.Zugmaschine)
        {
            var p = plan.Mittendrin(t);
            Baue(art, [p.X, p.Y]);
            return;
        }
        // Dorthin, wo bisher die wenigsten arbeiten
        var gassen = new List<(int Schon, int Block)>();
        for (int i = 0; i < plan.Bloecke.Length; i++)
        {
            if (plan.Bloecke[i].Terminal != t || plan.Bloecke[i].Abriss) continue;
            int schon = 0;
            foreach (var g in Hafen.Stapler) if (plan.Schritt(g.ZielBlock >= 0 ? g.ZielBlock : g.Block, i) >= 0) schon += plan.Bloecke[g.Block].Gasse == plan.Bloecke[i].Gasse ? 100 : 1;
            gassen.Add((schon, i));
        }
        if (gassen.Count == 0) throw new Baufehler("Ein Reach Stacker arbeitet in einem Containerlager. In diesem Terminal steht noch keins.");
        gassen.Sort();
        for (int i = 0; ; i++)
        {
            var hier = plan.Bloecke[gassen[i].Block];
            var p = hier.Achse.Welt((hier.VonX + hier.BisX) / 2, hier.GasseY);
            try { Baue(art, [p.X, p.Y]); return; }
            catch (Baufehler) when (i + 1 < gassen.Count) { }
        }
    }

    private void Verkaufe(Befehl b)
    {
        var (t, art) = Geraet(b);
        int nr = 0;
        foreach (var g in art == Werkart.Stapler ? Hafen!.Plan.Stapler : Hafen!.Plan.Zugmaschinen) if (g.Terminal == t && !g.Abriss) nr = Math.Max(nr, g.Werk);
        if (nr == 0) throw new Baufehler("In diesem Terminal gibt es keins mehr.");
        Reisse(nr);
    }

    private void Benenne(Befehl b)
    {
        string name = b.Text.Trim();
        if (name.Length == 0) throw new Baufehler("Der Name ist leer.");
        if (name.Length > NameLaenge) throw new Baufehler($"Der Name ist länger als {NameLaenge} Zeichen.");
        var w = FindeWerk(b.Wert) ?? throw new Baufehler("Das gibt es nicht mehr.");
        Ersetze([w with { Name = name }]);
    }

    /// <summary>Tauscht Bauwerke gegen ihre neue Fassung und merkt sich die alte.</summary>
    private void Ersetze(List<Bauwerk> neue)
    {
        var e = new Eingriff();
        var liste = new List<Bauwerk>(Werke);
        foreach (var n in neue)
        {
            int i = liste.FindIndex(w => w.Nr == n.Nr);
            e.Werke.Add((n.Nr, liste[i]));
            liste[i] = n;
        }
        Uebernimm(liste);
        Merke(e);
    }

    /// <summary>
    /// Baut in dieser Welt ein paarmal etwas hin und wieder weg. Beim allerersten Mal übersetzt der Rechner den Code dafür noch, und das dauert.
    /// Gedacht für eine Welt, die danach weggeworfen wird, während das Spiel lädt.
    /// </summary>
    public void Warmlaufen()
    {
        for (int i = 0; i < 15; i++)
        {
            Gib(new Befehl(BefehlArt.Bauen, (int)Werkart.Strasse, zahlen: [600_000, 1_400_000, 800_000, 1_500_000 + i * 1_000, 0, 0, 0, 0]));
            for (int k = 0; k < 4; k++) Schritt();
            Gib(new Befehl(BefehlArt.Abreissen, _letzteNr + 1));
            for (int k = 0; k < 4; k++) Schritt();
            Gib(new Befehl(BefehlArt.Rueckgaengig));
            Gib(new Befehl(BefehlArt.Rueckgaengig));
            Schritt();
        }
    }

    // ----------------------------------------------------------------- Abriss

    private void Reisse(Befehl b)
    {
        if (b.Zahlen.Count != 0 && b.Zahlen.Count != 2) throw new Baufehler("Die Angaben sind unvollständig.");
        if (b.Zahlen.Count == 2 && FindeWerk(b.Wert) is { Art: Werkart.Strasse, Fest: false, Abriss: false } w && ReisseAbschnitt(w, (b.Zahlen[0], b.Zahlen[1]))) return;
        Reisse(b.Wert);
    }

    /// <summary>
    /// Reißt nur das Stück einer Straße zwischen zwei Kreuzungen ab. Die Straße wird dafür geteilt: Das erste Stück, das bleibt, behält Nummer und Namen.
    /// Falsch, wenn sie nur aus diesem einen Abschnitt besteht.
    /// </summary>
    private bool ReisseAbschnitt(Bauwerk w, (int X, int Y) p)
    {
        int grenze = 2 * Karte.Groesse;
        if (Math.Abs((long)p.X) > grenze || Math.Abs((long)p.Y) > grenze) throw new Baufehler("Das liegt außerhalb der Karte.");
        var (davor, selbst, danach) = Hafen!.Plan.Teile(Hafen.Plan.Abschnitt(w.Nr, p));
        if (davor == null && danach == null) return false;
        if (Werke.Count + 2 > MeisteWerke) throw new Baufehler($"Mehr als {MeisteWerke} Bauwerke gehen nicht.");
        var rest = new List<Bauwerk>(Werke);
        int i = rest.IndexOf(w), nr = _letzteNr;
        rest[i] = w with { Zahlen = davor ?? danach! };
        var weg = new Bauwerk(++nr, Werkart.Strasse, w.Name, selbst, true);
        List<Bauwerk> alle = [.. rest, weg];
        List<(int, int)> teile = [(w.Nr, weg.Nr)];
        if (davor != null && danach != null)
        {
            var hinten = new Bauwerk(++nr, Werkart.Strasse, Bauwerk.FreierName(Werke, Werkart.Strasse, danach), danach);
            rest.Add(hinten);
            alle.Add(hinten);
            teile.Add((w.Nr, hinten.Nr));
        }
        Hafenplan ohne;
        try { ohne = Hafenplan.Baue(Hafen.Vorgaben, Karte, [.. rest.FindAll(b => !b.Abriss)]); }
        catch (Baufehler e) when (e.Werk != 0) { throw new Baufehler($"Daran hängt noch {FindeWerk(e.Werk)?.Name ?? "etwas"}. Das muss zuerst weg.", e.Werk); }
        Uebernimm(Hafenplan.Baue(Hafen.Vorgaben, Karte, alle), [.. teile]);
        _letzteNr = nr;
        var eingriff = new Eingriff();
        eingriff.Werke.Add((w.Nr, w));
        foreach (var (_, neu) in teile) eingriff.Werke.Add((neu, null));
        Merke(eingriff);
        RaeumeAb(ohne);
        return true;
    }

    /// <summary>Merkt ein Bauwerk zum Abriss vor, eine Fläche mit allem, was darin steht. Was leer ist, verschwindet sofort.</summary>
    private void Reisse(int nr)
    {
        var w = FindeWerk(nr) ?? throw new Baufehler("Das gibt es nicht mehr.");
        if (w.Fest) throw new Baufehler("Die Landstraße gehört zur Karte.");
        if (w.Abriss) throw new Baufehler("Das ist schon vorgemerkt.");
        var weg = Betroffen(w);
        // Steht noch etwas darauf oder daran, muss das zuerst weg
        var ohne = new List<Bauwerk>();
        foreach (var b in Werke) if (!b.Abriss && !weg.Contains(b.Nr)) ohne.Add(b);
        Hafenplan danach;
        try { danach = Hafenplan.Baue(Hafen!.Vorgaben, Karte, ohne); }
        catch (Baufehler e) when (e.Werk != 0) { throw new Baufehler($"Daran hängt noch {FindeWerk(e.Werk)?.Name ?? "etwas"}. Das muss zuerst weg.", e.Werk); }
        var neue = new List<Bauwerk>();
        foreach (var b in Werke) if (weg.Contains(b.Nr) && !b.Abriss) neue.Add(b with { Abriss = true });
        Ersetze(neue);
        RaeumeAb(danach);
    }

    /// <summary>Was mit diesem Bauwerk zusammen weg muss.</summary>
    private List<int> Betroffen(Bauwerk w)
    {
        var plan = Hafen!.Plan;
        var weg = new List<int> { w.Nr };
        if (w.Art == Werkart.Terminal) weg.AddRange(plan.Inhalt(w.Nr));
        if (w.Art != Werkart.Containerlager) return weg;
        // Ein Reach Stacker, für den danach kein Block mehr übrig ist, geht mit
        for (int s = 0; s < plan.Stapler.Length; s++)
        {
            bool bleibt = false;
            for (int b = 0; b < plan.Bloecke.Length; b++) bleibt |= plan.Bloecke[b].Werk != w.Nr && !plan.Bloecke[b].Abriss && plan.Schritt(Hafen.Stapler[s].Block, b) >= 0;
            if (!bleibt && plan.Schritt(Hafen.Stapler[s].Block, Array.FindIndex(plan.Bloecke, b => b.Werk == w.Nr)) >= 0) weg.Add(plan.Stapler[s].Werk);
        }
        return weg;
    }

    /// <summary>Nimmt leere, vorgemerkte Bauwerke weg. Klappt es nicht mit allen zusammen, dann der Reihe nach einzeln.</summary>
    /// <param name="danach">Ein Plan, der schon gerechnet ist und passen könnte.</param>
    private void RaeumeAb(Hafenplan? danach = null)
    {
        bool etwas = false;
        foreach (var w in Werke) etwas |= w.Abriss;
        if (!etwas) { _abrissPause = 0; return; }
        for (int mal = 0; mal < 4; mal++) // ist das eine weg, geht vielleicht auch das nächste
        {
            var weg = Hafen!.Abreissbar();
            if (weg.Count == 0) return;
            if (Weg(weg, danach) || weg.Count > 1 && Weg([weg[_abrissRunde++ % weg.Count]])) { _abrissPause = 0; continue; }
            // Jeder Versuch plant den ganzen Hafen neu. Solange es nicht klappt, wird er seltener
            _abrissPause = Math.Min(240, Math.Max(20, 2 * _abrissPause));
            _abrissAb = Uhr.Takt + _abrissPause;
            return;
        }
    }

    private int _abrissPause, _abrissRunde;
    private long _abrissAb;

    private bool Weg(List<int> nummern, Hafenplan? danach = null)
    {
        var rest = new List<Bauwerk>();
        foreach (var w in Werke) if (!nummern.Contains(w.Nr)) rest.Add(w);
        try
        {
            bool passt = danach != null && danach.Werke.Count == rest.Count;
            for (int i = 0; passt && i < rest.Count; i++) passt = danach!.Werke[i] == rest[i];
            if (passt) Uebernimm(danach!); else Uebernimm(rest);
            _abrissGrund = "";
            return true;
        }
        catch (Baufehler f) { _abrissGrund = f.Message; return false; }
    }

    [NurHilfe] private string _abrissGrund = "";
    /// <summary>Warum dieses Bauwerk noch steht, obwohl es niemand mehr benutzt. Leer, wenn es noch gebraucht wird oder gar nicht weg soll.</summary>
    public string WasHaelt(int werk) => FindeWerk(werk) is { Abriss: true } && Hafen!.Abreissbar().Contains(werk) ? _abrissGrund : "";

    private void Behalte(int nr)
    {
        var w = FindeWerk(nr) ?? throw new Baufehler("Das gibt es nicht mehr.");
        if (!w.Abriss) throw new Baufehler("Das ist nicht vorgemerkt.");
        var neue = new List<Bauwerk>();
        var alle = w.Art == Werkart.Terminal ? Betroffen(w) : [nr];
        foreach (var b in Werke) if (b.Abriss && (alle.Contains(b.Nr) || b.Art == Werkart.Terminal && Hafen!.Plan.Inhalt(b.Nr).Contains(nr))) neue.Add(b with { Abriss = false });
        Ersetze(neue);
    }

    // -------------------------------------------------------------- Rückgängig

    /// <summary>Nimmt den letzten Eingriff zurück. Was inzwischen benutzt wird, verschwindet nicht einfach, sondern wird vorgemerkt und geleert.</summary>
    private void NimmZurueck()
    {
        if (_eingriffe.Count == 0) throw new Baufehler("Es gibt nichts, was sich zurücknehmen ließe.");
        var e = _eingriffe[^1];
        int anzahl = _eingriffe.Count - 1;
        var liste = new List<Bauwerk>(Werke);
        int abreissen = 0;
        bool geteilt = e.Werke.Exists(static w => w.Vorher == null) && e.Werke.Exists(static w => w.Vorher != null);
        if (geteilt)
        {
            // Eine geteilte Straße wird wieder eine. Wer auf einem der Teile fährt, merkt davon nichts.
            var teile = new List<(int, int)>();
            foreach (var (nr, vorher) in e.Werke) if (vorher == null) teile.Add((nr, e.Werke[0].Nr));
            liste.RemoveAll(w => e.Werke.Exists(x => x.Nr == w.Nr));
            int platz = liste.FindIndex(w => w.Nr > e.Werke[0].Nr);
            liste.Insert(platz < 0 ? liste.Count : platz, e.Werke[0].Vorher!);
            Uebernimm(Hafenplan.Baue(Hafen!.Vorgaben, Karte, liste), [.. teile]);
            _eingriffe.RemoveAt(anzahl);
            return;
        }
        foreach (var (nr, vorher) in e.Werke)
        {
            int i = liste.FindIndex(w => w.Nr == nr);
            if (vorher == null) { if (i >= 0 && !liste[i].Abriss) abreissen = nr; continue; }
            if (i >= 0) { liste[i] = vorher; continue; }
            int platz = liste.FindIndex(w => w.Nr > nr);
            liste.Insert(platz < 0 ? liste.Count : platz, vorher);
        }
        if (abreissen != 0) Reisse(abreissen); else Uebernimm(liste);
        _eingriffe.RemoveRange(anzahl, _eingriffe.Count - anzahl);
    }

    private void BauZustand(Ablage a)
    {
        a.Bereich("Bauwerke");
        a.Wert(ref _letzteNr);
        a.Wert(ref _abrissPause);
        a.Wert(ref _abrissRunde);
        a.Wert(ref _abrissAb);
        int anzahl = Werke.Count;
        a.Wert(ref anzahl);
        if (anzahl is < 0 or > 10_000) throw new InvalidDataException("Zu viele Bauwerke");
        if (!a.Laedt) foreach (var w in Werke) w.Schreibe(a);
        else
        {
            var werke = new List<Bauwerk>();
            for (int i = 0; i < anzahl; i++) werke.Add(Bauwerk.Lies(a));
            try
            {
                var plan = Hafenplan.Baue(Hafen!.Vorgaben, Karte, werke);
                Hafen = Hafen.Leer(plan);
            }
            catch (Exception e) when (e is Baufehler or IndexOutOfRangeException) { throw new InvalidDataException("Die Bauwerke im Spielstand passen nicht zusammen"); }
        }
        a.Liste(_eingriffe, static () => new Eingriff(), static (e, x) => e.Zustand(x));
    }
}
