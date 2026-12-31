using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

/// <summary>Ein möglicher Weg vom Kran zu einem Lager oder zum Lkw des Kunden (-1).</summary>
/// <param name="Hindernis">Leer heißt: Der Weg geht jetzt.</param>
public readonly record struct Kranweg(int Ziel, Wegart Art, Stellung Stellung, Grund Hindernis, int Meter);

// Wegwahl nach VERFAHREN.md, Abschnitt 6
public sealed partial class Hafen
{
    /// <summary>Das Ziel -1 steht für die Abfahrt mit dem Lkw des Kunden.</summary>
    public const int Abfahrt = -1;

    public Stellung StellungVon(int kran, int ziel) { foreach (var l in Linien) if (l.Kran == kran && l.Ziel == ziel) return l.Stellung; return Stellung.Erlaubt; }

    /// <summary>Darf diese Ware überhaupt in dieses Lager, und nimmt es gerade etwas an? Der freie Platz wird extra gezählt.</summary>
    private Grund Aufnahme(Anlage a, int ware)
    {
        var w = Ware(ware);
        if (a is Lager && !w.Stueck) return new(Grundart.NurContainer, a.Nr);
        if (a is Halde && w.Stueck) return new(Grundart.NurSchuettgut, a.Nr);
        if (a is not (Lager or Halde)) return new(Grundart.KeinZiel, a.Nr);
        if (a.Phase is Anlagenphase.Geplant or Anlagenphase.ImBau) return new(Grundart.ImBau, a.Nr);
        if (a.Phase != Anlagenphase.Steht || a.Raeumt) return new(Grundart.WirdGeraeumt, a.Nr);
        if (w.BrauchtStrom && a.Teil.Wert != 1) return new(Grundart.BrauchtStrom, a.Nr, ware);
        if (w.Trocken) return new(Grundart.BrauchtDach, a.Nr, ware);
        if (a is Lager { Annahme: false } or Halde { Annahme: false }) return new(Grundart.NimmtNichts, a.Nr);
        if (a is Halde h && h.Ware >= 0 && h.Ware != ware) return new(Grundart.FalscheSorte, a.Nr, h.Ware);
        if (a is Halde i && i.Ware < 0 && i.ReserviertFuer >= 0 && i.ReserviertFuer != ware) return new(Grundart.FalscheSorte, a.Nr, i.ReserviertFuer);
        return default;
    }

    /// <summary>Freier Platz in Stück oder kg, ohne das, was unterwegs oder für ein Schiff freigehalten ist.</summary>
    /// <param name="umzug">Für den Umzug selbst zählt auch der Platz, der dafür freigehalten ist.</param>
    private int FreiIn(Anlage a, bool umzug = false)
    {
        int frei = a switch { Lager l => l.Kapazitaet - l.Bestand - l.Unterwegs, Halde h => h.Kapazitaet - h.Kg - h.Unterwegs, _ => 0 };
        foreach (var s in Schiffe) foreach (var (lager, menge) in s.Reserviert) if (lager == a.Nr) frei -= menge;
        if (!umzug) foreach (var (lager, menge) in _umzugsplatz) if (lager == a.Nr) frei -= menge;
        return Math.Max(0, frei);
    }

    /// <summary>In anderen Lagern freigehalten für alles, was gerade geräumt wird. Sonst nähme ein Schiff den Platz weg.</summary>
    private readonly List<(int Lager, int Menge)> _umzugsplatz = [];

    /// <summary>Kommt der Ausleger bis zur Schüttung?</summary>
    public bool InReichweite(Kran k, Halde h) => k.Greifer && Abwurf(k, h) is var (x, y) && Quadrat(x - k.X, y - k.Y) <= Quadrat(k.Teil.Wert, 0);
    private static long Quadrat(long dx, long dy) => dx * dx + dy * dy;

    /// <summary>Der nächste Punkt auf der Halde, 5 m innerhalb der Schüttung.</summary>
    private static (int X, int Y) Abwurf(Kran k, Halde h)
    {
        var t = h.Teil;
        long dx = k.X - t.X, dy = k.Y - t.Y;
        int cos = Zahl.Cos(t.Richtung), sin = Zahl.Sin(t.Richtung);
        int u = Zahl.Mal(dx, cos) + Zahl.Mal(dy, sin), v = Zahl.Mal(dy, cos) - Zahl.Mal(dx, sin);
        u = Math.Clamp(u, -t.Laenge / 2 + 5000, t.Laenge / 2 - 5000);
        v = Math.Clamp(v, -t.Tiefe / 2 + 5000, t.Tiefe / 2 - Muster.Ladeplatz - 5000);
        return (t.X + Zahl.Mal(u, cos) - Zahl.Mal(v, sin), t.Y + Zahl.Mal(u, sin) + Zahl.Mal(v, cos));
    }

    private Wegart Womit(Kran k, Anlage a) => a switch { Lager { Portal: true } => Wegart.Boden, Lager => Wegart.Zugmaschine, Halde h => InReichweite(k, h) ? Wegart.Direkt : Wegart.Mulde, _ => Wegart.Keiner };

    /// <summary>Fahrzeugart, ohne die der Weg nicht geht. -1, wenn der Kran allein auskommt.</summary>
    public static int Braucht(Wegart w) => w switch { Wegart.Zugmaschine => Fahrzeugart.Zug, Wegart.Boden => Fahrzeugart.Portal, Wegart.Mulde => Fahrzeugart.Mulde, _ => -1 };

    public int Anzahl(int art) { int n = 0; foreach (var f in Fahrzeuge) if (f.Art.Nummer == art && !f.Verkauft) n++; return n; }

    private readonly Dictionary<(int, int), int> _entfernung = [];

    /// <summary>Mittlere Fahrstrecke in Metern zwischen Kranplatz und nächstem passenden Halteplatz, hin und zurück halbiert. -1 ohne Weg.</summary>
    public int Meter(Kran k, Anlage a, Wegart w)
    {
        if (w == Wegart.Direkt) { var (x, y) = Abwurf(k, (Halde)a); return (int)(Zahl.Wurzel(Quadrat(x - k.X, y - k.Y)) / 1000); }
        if (_entfernung.TryGetValue((k.Nr, a.Nr), out int m)) return m;
        int hin = -1, her = -1, art = Braucht(w);
        if (art >= 0)
            foreach (var p in k.Plaetze)
            {
                if (!p.Nimmt(art) || p.Art is not (Platzart.Kran or Platzart.Boden) || !Erreicht(p, art)) continue;
                foreach (var q in a.Plaetze)
                {
                    if (!q.Nimmt(art) || q.Art is not (Platzart.Lager or Platzart.Feld or Platzart.Abkippen)) continue;
                    Kuerzer(Netz.Hole(p.Nummer, q.Nummer, 0), ref hin);
                    Kuerzer(Netz.Hole(q.Nummer, p.Nummer, 0), ref her);
                }
            }
        return _entfernung[(k.Nr, a.Nr)] = hin < 0 || her < 0 ? -1 : (hin + her) / 2000;

        static void Kuerzer(Route? r, ref int beste)
        {
            if (r == null) return;
            int lang = 0;
            foreach (var s in r.Strecken) lang += s.Laenge;
            if (beste < 0 || lang < beste) beste = lang;
        }
    }

    /// <summary>Alle Wege dieses Krans für diese Ware, der beste zuerst. Die möglichen stehen vor denen, die gerade nicht gehen.</summary>
    public List<Kranweg> Wege(Kran k, int ware)
    {
        var alle = new List<Kranweg>();
        var w = Ware(ware);
        foreach (var a in Anlagen)
        {
            if (a is not (Lager or Halde) || a is Lager != w.Stueck) continue;
            var st = StellungVon(k.Nr, a.Nr);
            var art = Womit(k, a);
            var g = Aufnahme(a, ware);
            int m = a.Steht ? Meter(k, a, art) : -1;
            if (st == Stellung.Gesperrt) g = new(Grundart.Gesperrt, a.Nr);
            else if (g.Leer && m < 0) g = new(Grundart.KeinWeg, a.Nr);
            else if (g.Leer && Reserviert(k.Schiff, a.Nr) + FreiIn(a) == 0) g = new(Grundart.Voll, a.Nr);
            else if (g.Leer && Braucht(art) is >= 0 and var noetig && Anzahl(noetig) == 0) g = new(Grundart.FehltGeraet, a.Nr, noetig);
            alle.Add(new(a.Nr, art, st, g, m));
        }
        if (w.DirektInLkw)
        {
            var st = StellungVon(k.Nr, Abfahrt);
            var g = st == Stellung.Gesperrt ? new(Grundart.Gesperrt, Abfahrt) : KundeAm(k) == null ? new Grund(Grundart.KeinKundeDa, Abfahrt) : default;
            alle.Add(new(Abfahrt, Wegart.Kunde, st, g, 0));
        }
        else if (w.Stueck) alle.Add(new(Abfahrt, Wegart.Kunde, StellungVon(k.Nr, Abfahrt), new(Grundart.NichtDirekt, Abfahrt, ware), 0));
        alle.Sort((a, b) =>
        {
            bool ga = a.Hindernis.Leer, gb = b.Hindernis.Leer;
            if (ga != gb) return ga ? -1 : 1;
            int ra = Rang(a), rb = Rang(b);
            if (ra != rb) return ra - rb;
            return a.Meter != b.Meter ? a.Meter.CompareTo(b.Meter) : a.Ziel.CompareTo(b.Ziel);
        });
        return alle;
    }

    /// <summary>Bevorzugt, dann der Lkw des Kunden, dann in Reichweite, dann alles mit Fahrzeug. Danach zählt die Strecke.</summary>
    private int Rang(Kranweg w) => w.Stellung == Stellung.Bevorzugt ? 0 : w.Art == Wegart.Kunde && W(Wert.VorrangLkwKunde) > 0 ? 1 : w.Art == Wegart.Direkt && W(Wert.VorrangReichweite) > 0 ? 2 : 3;

    /// <summary>Entscheidet für den Kran und begründet es mit einem Satz.</summary>
    public Wahl Waehle(Kran k, int ware)
    {
        var alle = Wege(k, ware);
        if (alle.Count == 0) return new(Wegart.Keiner, -2, new(Grundart.KeinZiel, k.Nr));
        var w = alle[0];
        // Was wäre besser gewesen, ging aber nicht? Danach fragt der Spieler zuerst.
        Kranweg? besser = null, machbar = null;
        int moeglich = 0;
        foreach (var b in alle)
        {
            if (b.Hindernis.Leer) { moeglich++; continue; }
            if (b.Hindernis.Art is Grundart.KeinKundeDa or Grundart.NichtDirekt or Grundart.Gesperrt) continue;
            if (besser == null || Rang(b) < Rang(besser.Value) || Rang(b) == Rang(besser.Value) && b.Meter >= 0 && b.Meter < besser.Value.Meter) besser = b;
            // Ein Lager, das diese Ware nie nimmt, ist kein guter Grund, solange es bei einem anderen nur gerade hakt
            if (b.Hindernis.Art is not (Grundart.BrauchtStrom or Grundart.BrauchtDach)) machbar ??= b;
        }
        if (moeglich == 0) return new(Wegart.Keiner, -2, (machbar ?? besser)?.Hindernis ?? (alle.Exists(x => x.Hindernis.Art == Grundart.KeinKundeDa) ? new(Grundart.KeinKundeDa, Abfahrt) : alle.Exists(x => x.Hindernis.Art == Grundart.Gesperrt) ? new(Grundart.Gesperrt, -2) : new(Grundart.KeinZiel, k.Nr)));
        Grund satz;
        if (besser is { } v && (Rang(v) < Rang(w) || Rang(v) == Rang(w) && v.Meter >= 0 && v.Meter < w.Meter)) satz = new(Grundart.Stattdessen, w.Ziel, v.Ziel, (int)v.Hindernis.Art);
        else if (w.Stellung == Stellung.Bevorzugt) satz = new(Grundart.Bevorzugt, w.Ziel);
        else if (w.Art == Wegart.Kunde) satz = new(Grundart.KundeWartet, w.Ziel);
        else if (moeglich == 1) satz = new(Grundart.EinzigerWeg, w.Ziel);
        else satz = new(w.Art == Wegart.Direkt ? Grundart.InReichweite : Grundart.KuerzesterWeg, w.Ziel);
        return new(w.Art, w.Ziel, satz);
    }

    private int ErsteWare(Anlage weg) { foreach (var c in Container) if (c.Lager == weg.Nr) return c.Ware; return 0; }

    private static int Reserviert(Schiff? s, int lager)
    {
        if (s != null) foreach (var (l, m) in s.Reserviert) if (l == lager) return m;
        return 0;
    }

    private static void Reserviere(Schiff s, int lager, int menge)
    {
        for (int i = 0; i < s.Reserviert.Count; i++)
        {
            if (s.Reserviert[i].Lager != lager) continue;
            s.Reserviert[i] = (lager, Math.Max(0, s.Reserviert[i].Menge + menge));
            return;
        }
        if (menge > 0) s.Reserviert.Add((lager, menge));
    }

    /// <summary>
    /// Jedes angelegte Schiff hält Platz für seine Ladung frei, in der Reihenfolge der Ankunft. Reicht der Platz nicht, weiß es das sofort (VERFAHREN.md, Härtefall 2).
    /// Wird immer wieder neu verteilt, weil Kunden abholen und der Spieler Linien ändert.
    /// </summary>
    private void ReserviereNeu()
    {
        foreach (var s in Schiffe) { s.Reserviert.Clear(); s.OhnePlatz = 0; }
        foreach (var a in Anlagen) if (a is Halde h) h.ReserviertFuer = -1;
        _umzugsplatz.Clear();
        foreach (var weg in Anlagen)
        {
            if (!SollLeer(weg)) continue;
            int rest = weg is Lager l ? l.Bestand : weg is Halde h ? h.Kg : 0;
            foreach (var a in Anlagen)
            {
                if (rest == 0) break;
                if (a == weg || a is Lager != weg is Lager || a is not (Lager or Halde) || !Aufnahme(a, weg is Halde { Ware: >= 0 } i ? i.Ware : ErsteWare(weg)).Leer) continue;
                int m = Math.Min(rest, FreiIn(a));
                if (m <= 0) continue;
                _umzugsplatz.Add((a.Nr, m));
                rest -= m;
            }
        }
        foreach (var s in Schiffe)
        {
            if (s.Phase is not (Schiffsphase.LegtAn or Schiffsphase.Entlaedt) || Kran(s.Kran) is not { } k) continue;
            bool stueck = Stueck(s.Ware);
            int rest = s.Rest(stueck);
            var wege = new List<Kranweg>();
            foreach (var a in Anlagen)
            {
                var st = StellungVon(k.Nr, a.Nr);
                if (st == Stellung.Gesperrt || !Aufnahme(a, s.Ware).Leer) continue;
                var art = Womit(k, a);
                int m = Meter(k, a, art);
                if (m < 0) continue;
                // Ohne passendes Gerät nur, wenn sonst nichts bleibt
                wege.Add(new(a.Nr, art, st, Braucht(art) is >= 0 and var noetig && Anzahl(noetig) == 0 ? new(Grundart.FehltGeraet) : default, m));
            }
            wege.Sort((a, b) => a.Hindernis.Leer != b.Hindernis.Leer ? a.Hindernis.Leer ? -1 : 1 : Rang(a) != Rang(b) ? Rang(a) - Rang(b) : a.Meter != b.Meter ? a.Meter - b.Meter : a.Ziel - b.Ziel);
            foreach (var w in wege)
            {
                if (rest == 0) break;
                var a = Anlage(w.Ziel)!;
                int m = Math.Min(rest, FreiIn(a));
                if (m <= 0) continue;
                s.Reserviert.Add((a.Nr, m));
                if (a is Halde h) h.ReserviertFuer = s.Ware;
                rest -= m;
            }
            s.OhnePlatz = rest;
        }
    }
}
