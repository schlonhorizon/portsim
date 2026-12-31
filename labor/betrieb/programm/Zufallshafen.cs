using System;
using System.Collections.Generic;
using System.Linq;

namespace Portsim.Betrieb.Programm;

/// <summary>Ein ausgeloster Hafen: 16 Stunden Betrieb mit Schiffen, Umbauten und Launen des Spielers, danach muss er leer laufen.</summary>
internal sealed class Zufallshafen
{
    public const int Stunden = 16, HoechstensLeeren = 200;
    private readonly Zufall _z;
    private readonly long _nr;
    private readonly Inhalt _inhalt;
    public Spiel Spiel = null!;
    public Pruefer Pruefer = null!;
    public int Versuche, Befehle, Abgelehnt, Umbauten, Zugebaut;
    public string Problem = "";

    public Zufallshafen(long nr, Inhalt inhalt) => (_nr, _inhalt, _z) = (nr, inhalt, new Zufall(nr * 7919 + 13));

    /// <summary>Lost Grundrisse aus, bis einer steht, in dem alles erreichbar ist.</summary>
    public void Baue(ILaeufer laeufer, IHintergrund hintergrund)
    {
        for (Versuche = 1; ; Versuche++)
        {
            if (Grundriss() is not { } start) continue;
            Spiel = new Spiel(start, _inhalt, laeufer, hintergrund);
            if (Unverbunden(Spiel.Hafen) == null) break;
        }
        Pruefer = new Pruefer(Spiel.Hafen);
    }

    private Start? Grundriss()
    {
        int b = _z.Zwischen(28, 42) * 10_000, t = _z.Zwischen(20, 28) * 10_000;
        var teile = new List<Bauteil>();
        int tor = _z.Zwischen(30, b / 1000 - 30) * 1000;
        int[] tore = _z.Unter(4) == 0 && tor < b - 100_000 ? [tor, tor + 70_000] : [tor];
        foreach (int x in tore) teile.Add(new Bauteil(teile.Count + 1, Teilart.Zufahrt, "Tor " + (teile.Count + 1), x, t, 3 * Zahl.Viertel, Muster.Zufahrtbreite, Muster.Zufahrtbreite, 0));
        int krane = b >= 320_000 ? _z.Zwischen(1, 2) : 1, ab = _z.Zwischen(50, 70) * 1000;
        bool container = false, kies = false;
        for (int i = 0; i < krane; i++)
        {
            bool g = _z.Unter(2) == 0;
            (container, kies) = (container || !g, kies || g);
            teile.Add(new Bauteil(teile.Count + 1, g ? Teilart.Greiferkran : Teilart.Containerkran, "Kran " + (i + 1), ab + i * _z.Zwischen(115, 140) * 1000, 0, 0, 14_000, 14_000, 54_000));
        }
        bool Setze(Teilart art, string name, int laenge, int tiefe, int wert)
        {
            for (int v = 0; v < 60; v++)
                if (Platz(b, t, teile, art, laenge, tiefe) is var (x, y, w)) { teile.Add(new Bauteil(teile.Count + 1, art, name, x, y, w, laenge, tiefe, wert)); return true; }
            return false;
        }
        bool portal = false, stapler = false;
        if (container)
        {
            int n = _z.Zwischen(1, 2);
            for (int i = 0; i < n; i++)
            {
                bool p = _z.Unter(2) == 0;
                (portal, stapler) = (portal || p, stapler || !p);
                if (!Setze(p ? Teilart.PortalLager : Teilart.StaplerLager, "Lager " + (i + 1), _z.Zwischen(56, 100) * 1000, p ? _z.Zwischen(50, 70) * 1000 : _z.Zwischen(40, 46) * 1000, _z.Unter(2)) && i == 0) return null;
            }
        }
        if (kies)
        {
            int n = _z.Zwischen(1, 2);
            for (int i = 0; i < n; i++) if (!Setze(Teilart.Halde, "Halde " + (i + 1), _z.Zwischen(42, 80) * 1000, _z.Zwischen(40, 50) * 1000, 0) && i == 0) return null;
        }
        foreach (var (art, noetig, anzahl) in new[] { (Fahrzeugart.Zug, stapler, 6), (Fahrzeugart.Stapler, stapler, 3), (Fahrzeugart.Portal, portal, 5), (Fahrzeugart.Radlader, kies, 2), (Fahrzeugart.Mulde, kies, 4) })
        {
            if (!noetig) continue;
            var (l, tt) = Muster.Parkumriss(art, anzahl);
            if (!Setze(Teilart.Parkplatz, "Plätze " + Fahrzeugart.Alle[art].Name, l, tt, art)) return null;
        }
        if (_z.Unter(2) == 0) { var (l, tt) = Muster.Parkumriss(Fahrzeugart.Lkw, 4); Setze(Teilart.Parkplatz, "Warteplätze", l, tt, Fahrzeugart.Lkw); }
        return new Start("Zufall " + _nr, b, t, tore, [.. teile], _nr);
    }

    /// <summary>Sucht eine freie Stelle mit Abstand zu allem anderen.</summary>
    private (int X, int Y, int W)? Platz(int b, int t, IEnumerable<Bauteil> andere, Teilart art, int laenge, int tiefe)
    {
        int w = _z.Unter(10) switch { < 4 => 0, < 7 => Zahl.Halb, 7 => Zahl.Viertel, 8 => 3 * Zahl.Viertel, _ => _z.Unter(Zahl.Voll) };
        int x = _z.Zwischen(20, b / 1000 - 20) * 1000, y = _z.Zwischen(50, t / 1000 - 20) * 1000;
        var r = new Rechteck(x, y, w, laenge / 2, tiefe / 2, "");
        var (hx, hy) = r.Halb();
        if (x - hx < 14_000 || y - hy < 34_000 || x + hx > b - 14_000 || y + hy > t - 16_000) return null;
        foreach (var a in andere) foreach (var q in Muster.Stelle(a, 0, new Nummern().Platz).Umrisse) if (r.Trifft(q, 17_000)) return null;
        return (x, y, w);
    }

    /// <summary>Was nicht erreichbar ist. Null heißt: Jede Kette ist geschlossen.</summary>
    public static string? Unverbunden(Hafen h)
    {
        // Der Weg darf über keinen Stammplatz führen: Früher oder später steht dort jemand
        var staemme = new Menge();
        foreach (var a in h.Anlagen) if (a.Steht) foreach (var p in a.Plaetze) if (p.Art == Platzart.Heim || p.Art == Platzart.Stellplatz && p.Nimmt(Fahrzeugart.Zug)) staemme.Setze(p.Nummer);
        bool Weg(int von, int nach) { var m = staemme; m.Loesche(von); m.Loesche(nach); for (int v = 0; v < Netz.Varianten; v++) if (h.Netz.Hole(von, nach, v) is { } r && !r.Beruehrt.Trifft(m)) return true; return false; }
        bool Geht(IEnumerable<Halteplatz> von, IEnumerable<Halteplatz> nach, int art) => von.Any(x => x.Nimmt(art) && nach.Any(y => y.Nimmt(art) && Weg(x.Nummer, y.Nummer)));
        IEnumerable<Halteplatz> Von(Func<Halteplatz, bool> f) => h.Anlagen.Where(a => a.Steht).SelectMany(a => a.Plaetze).Where(f);
        foreach (var a in h.Anlagen)
        {
            if (!a.Steht) continue;
            int kunde = a is Halde ? Fahrzeugart.Kipper : Fahrzeugart.Lkw;
            if (a is Lager or Halde)
            {
                var stellen = a.Plaetze.Where(p => p.Art is Platzart.Lager or Platzart.Uebergabe or Platzart.Laden).ToList();
                foreach (var p in stellen.Where(p => p.Nimmt(kunde)))
                    if (!Geht(Von(q => q.Art == Platzart.Einfahrt), [p], kunde) || !Geht([p], Von(q => q.Art == Platzart.Ausfahrt), kunde)) return $"{a.Name}: Lkw kommt nicht zu Platz {p.Nummer}";
            }
            foreach (var p in a.Plaetze)
            {
                if (p.Art is not (Platzart.Lager or Platzart.Uebergabe or Platzart.Laden)) continue;
                int g = p.Art == Platzart.Lager ? Fahrzeugart.Stapler : p.Art == Platzart.Laden ? Fahrzeugart.Radlader : Fahrzeugart.Portal;
                var heime = Von(q => q.Art == Platzart.Heim && q.Nimmt(g)).ToList();
                if (heime.Count > 0 && !heime.All(x => h.Machbar(p, x.Nummer))) return $"{a.Name}: {Fahrzeugart.Alle[g].Name} kann Platz {p.Nummer} {p.Art} nicht bedienen";
            }
            foreach (var p in a.Plaetze)
            {
                if (p.Art is not (Platzart.Stapler or Platzart.Feld or Platzart.Ueber or Platzart.Schaufel or Platzart.Kippen or Platzart.Boden or Platzart.Abkippen or Platzart.Kran or Platzart.Lager)) continue;
                for (int art = 0; art < Fahrzeugart.Anzahl; art++)
                {
                    if (!p.Nimmt(art) || Fahrzeugart.Alle[art].Kunde && p.Art != Platzart.Kran) continue;
                    bool jeder = !Fahrzeugart.Alle[art].Kunde;
                    var heim = Fahrzeugart.Alle[art].Kunde ? Von(q => q.Art == Platzart.Einfahrt) : Von(q => q.Art is Platzart.Heim or Platzart.Stellplatz && q.Nimmt(art));
                    var weg = Fahrzeugart.Alle[art].Kunde ? Von(q => q.Art == Platzart.Ausfahrt) : heim;
                    if (!heim.Any()) continue;
                    if (jeder ? !heim.All(x => x.Nimmt(art) && Geht([x], [p], art) && Geht([p], [x], art)) : !Geht(heim, [p], art) || !Geht([p], weg, art)) return $"{a.Name}: {Fahrzeugart.Alle[art].Name} kommt nicht zu Platz {p.Nummer} {p.Art}";
                }
            }
        }
        return null;
    }

    private int Tue(Befehlsart art, string text, params int[] zahlen)
    {
        Befehle++;
        var a = Spiel.Tue(art, text, zahlen);
        if (!a.Ja) Abgelehnt++;
        else if (art is Befehlsart.Bauen or Befehlsart.Ersetzen or Befehlsart.Abreissen) Umbauten++;
        return a.Ja ? a.Nr : -1;
    }
    private void Tue(Befehlsart art, params int[] zahlen) => Tue(art, "", zahlen);

    private Hafen H => Spiel.Hafen;
    private void Kaufe()
    {
        foreach (var b in H.Bedarfe())
        {
            int fehlt = Math.Min(b.Plaetze, b.Soll - b.Da);
            if (fehlt > 0) Tue(Befehlsart.Kaufen, b.Art, fehlt);
        }
        if (H.Anlagen.Count(a => a is Halde) > 1 && H.Anzahl(Fahrzeugart.Mulde) == 0) Tue(Befehlsart.Kaufen, Fahrzeugart.Mulde, 2);
    }

    private Anlage? Eine(Func<Anlage, bool> f) { var l = H.Anlagen.Where(f).ToList(); return l.Count == 0 ? null : l[_z.Unter(l.Count)]; }

    private Netz? _geprueft;

    /// <summary>
    /// Hat ein Umbau jemandem den Weg zugebaut, nimmt der Spieler ihn zurück: Das Neueste kommt wieder weg, ein ersetztes Lager wird zurückgetauscht.
    /// Ohne das stünde der Hafen zu Recht still, und die Prüfung sagte nichts über den Betrieb.
    /// </summary>
    private void NimmZurueck()
    {
        // Auch das Nachbessern der Wege ändert, wer wohin kommt
        if (!H.WegeFertig || _geprueft == H.Netz) return;
        _geprueft = H.Netz;
        if (Unverbunden(H) is not { } was) return;
        if (Environment.GetEnvironmentVariable("PLAUDERN") != null) Console.WriteLine($"  Takt {H.Takt}: {was}; Folge {string.Join(" ", _folge)}; {Wege(was)}");
        for (int i = _folge.Count - 1; i >= 0; i--)
        {
            var (nr, zurueck) = _folge[i];
            if (H.Anlage(nr) is not { } a) { _folge.RemoveAt(i); continue; }
            if (a.Phase != Anlagenphase.Steht) return;
            // Nie das Letzte seiner Art, sonst hat die Ladung kein Ziel mehr
            if (zurueck < 0 && (a is Lager && (Steht(b => b is Lager) < 2 || a.Teil.Wert == 1 && Strom < 2) || a is Halde && Steht(b => b is Halde) < 2)) continue;
            if (a is Lager or Halde) { Tue(Befehlsart.Annahme, nr, 0); Tue(Befehlsart.Leeren, nr); }
            // Geht es noch nicht, etwa weil gerade jemand etwas holt, kommt das davor dran, und in einer Minute noch einmal alles
            if ((zurueck < 0 ? Tue(Befehlsart.Abreissen, "", nr) : Tue(Befehlsart.Ersetzen, "", nr, zurueck)) < 0)
            {
                if (a.Teil.Art == Teilart.Parkplatz) Tue(Befehlsart.Verkaufen, a.Teil.Wert, 1);
                _geprueft = null;
                continue;
            }
            _folge.RemoveAt(i);
            Zugebaut++;
            return;
        }
    }

    /// <summary>Zum Nachsehen: Welche Wege zum genannten Platz fehlen, im Netz des Spiels und in einem, das ganz neu gerechnet ist.</summary>
    private string Wege(string was)
    {
        int nr = int.Parse(was[(was.IndexOf("Platz ") + 6)..].Split(' ')[0]);
        var p = H.Flaeche.Platz(nr);
        var frisch = Netz.Baue(H.Flaeche, new Einzeln());
        var fein = frisch.Bessere(new Einzeln());
        string s = "";
        var (da, soll) = (H.Netz.Liste(), fein.Liste());
        for (int i = 0; i < soll.Count; i++) if (da[i].S == null && soll[i].S != null) s += $"\n     fehlt: {soll[i].Was} {soll[i].Sorte} {soll[i].S!.Laenge / 1000} m Stufe {soll[i].S!.Regel.Stufe}";
        foreach (var q in H.Flaeche.Alle)
        {
            if (q.Art is not (Platzart.Heim or Platzart.Stellplatz) || (q.Arten & p.Arten) == 0) continue;
            string Eins(Netz n, int a, int b) => string.Join("/", Enumerable.Range(0, 2).Select(v => n.Hole(a, b, v) is { } r ? (r.Kosten / 1000) + "m" + string.Concat(H.Flaeche.Alle.Where(x => x.Nummer != a && x.Nummer != b && x.Art is Platzart.Heim or Platzart.Stellplatz && x.Nummer != a && x.Nummer != b && r.Beruehrt.Hat(x.Nummer)).Select(x => "!" + x.Nummer)) : "-"));
            s += $"\n     {q.Nummer} hin {Eins(H.Netz, q.Nummer, nr)} neu {Eins(frisch, q.Nummer, nr)} fein {Eins(fein, q.Nummer, nr)}; zurück {Eins(H.Netz, nr, q.Nummer)} neu {Eins(frisch, nr, q.Nummer)} fein {Eins(fein, nr, q.Nummer)}";
        }
        return s;
    }

    /// <summary>Was seit dem Anfang gebaut oder ersetzt wurde. Beim Ersetzen steht dabei, was vorher dort war.</summary>
    private readonly List<(int Nr, int Zurueck)> _folge = [];

    private void Laune()
    {
        int was = _z.Unter(100);
        switch (was)
        {
            case < 22:
                if (Eine(a => a is Kran) is Kran k) Tue(Befehlsart.SchiffRufen, k.Greifer ? 2 + _z.Unter(2) : _z.Unter(5) == 0 && Strom > 0 ? 1 : 0, k.Greifer ? _z.Zwischen(20, 90) * 10_000 + _z.Unter(5000) : _z.Zwischen(8, 40), _z.Unter(2) == 0 ? k.Nr : -1);
                break;
            case < 28: Tue(Befehlsart.LkwRufen, _z.Unter(4), _z.Zwischen(1, 4)); break;
            case < 38:
                if (Eine(a => a is Kran) is { } kr) Tue(Befehlsart.Linie, kr.Nr, _z.Unter(3) == 0 ? -1 : Eine(a => a is Lager or Halde)?.Nr ?? -1, _z.Unter(3));
                break;
            case < 43: if (Eine(a => a is Lager or Halde) is { } an) Tue(Befehlsart.Annahme, an.Nr, _z.Unter(2)); break;
            case < 49: if (Eine(a => a is Lager or Halde) is { } ra) Tue(Befehlsart.Raeumen, ra.Nr, _z.Unter(3) == 0 ? 0 : 1); break;
            case < 57:
                if (Eine(a => a is Lager) is Lager e)
                {
                    int art = e.Portal ? Fahrzeugart.Stapler : Fahrzeugart.Portal;
                    if (!H.Anlagen.Any(a => a.Teil.Art == Teilart.Parkplatz && a.Teil.Wert == art)) { Neubau(Teilart.Parkplatz, art); if (art == Fahrzeugart.Stapler && !H.Anlagen.Any(a => a.Teil.Art == Teilart.Parkplatz && a.Teil.Wert == Fahrzeugart.Zug)) Neubau(Teilart.Parkplatz, Fahrzeugart.Zug); }
                    else { var vorher = e.Teil.Art; if (Tue(Befehlsart.Ersetzen, "", e.Nr, (int)(e.Portal ? Teilart.StaplerLager : Teilart.PortalLager)) >= 0) _folge.Add((e.Nr, (int)vorher)); }
                }
                break;
            case < 65:
                // Nie das Letzte seiner Art, sonst hat der Hafen kein Ziel mehr. Und nichts, solange das Neue noch zugebaut ist, sonst bliebe nur das übrig.
                if (!H.WegeFertig || Unverbunden(H) != null) break;
                if (Eine(a => a is Lager && Steht(b => b is Lager) > 1 && (a.Teil.Wert == 0 || Strom > 1) || a is Halde && Steht(b => b is Halde) > 1 || a.Teil.Art == Teilart.Gebaeude || a.Teil.Art == Teilart.Parkplatz && Steht(b => b.Teil.Art == Teilart.Parkplatz && b.Teil.Wert == a.Teil.Wert) > 1) is { } ab) Tue(Befehlsart.Abreissen, ab.Nr);
                break;
            case < 76: Neubau(_z.Unter(5) switch { 0 => Teilart.StaplerLager, 1 => Teilart.PortalLager, 2 => Teilart.Halde, 3 => Teilart.Parkplatz, _ => Teilart.Gebaeude }, _z.Unter(6)); break;
            case < 84: Kaufe(); break;
            case < 89: Tue(Befehlsart.Verkaufen, _z.Unter(6), 1); break;
            case < 94: if (Eine(a => a is Lager or Halde) is { } fu) Tue(Befehlsart.Fuellen, fu.Nr, fu is Halde ? 2 + _z.Unter(2) : _z.Unter(2), fu is Halde ? _z.Zwischen(1, 60) * 10_000 : _z.Zwischen(1, 60)); break;
            case < 96: if (Eine(a => a is Lager or Halde) is { } le) Tue(Befehlsart.Leeren, le.Nr); break;
            case < 98: Tue(Befehlsart.Regler, (int)(_z.Unter(2) == 0 ? Wert.VorrangLkwKunde : Wert.VorrangReichweite), _z.Unter(2)); break;
            default: Tue(Befehlsart.Tageszeit, _z.Unter(1440)); break;
        }
    }

    private void Halt()
    {
        if (Environment.GetEnvironmentVariable("HALT") is { } halt && H.Takt >= long.Parse(halt) && H.Takt < long.Parse(halt) + 28800 && H.Takt % 7200 == 0) { foreach (var f in H.Fahrzeuge) if (!f.Art.Kunde || f.Phase != Phase.Hinaus) Console.WriteLine($"{f.Name} {f.Phase} Ort {f.Ort} {H.Flaeche.Platz(f.Ort).Art} Heim {f.Heim} Partner {f.Partner} {f.Lage.X/1000}/{f.Lage.Y/1000} Quelle {f.Quelle} Ziel {f.Ziel} Kg {f.Kg} Ware {f.Ware} Will {f.Will} wartet {H.Takt - f.WartetSeit} wieder {f.WiederUm - H.Takt} {H.Text(f.Grund)}"); foreach (var k in H.Anlagen.OfType<Kran>()) Console.WriteLine($"{k.Name} {k.Zustand} Kg {k.Kg} {k.Ware} Schiff {k.Schiff?.Ware} {k.Schiff?.Kg} {k.Schiff?.Phase} {k.Phase} Wahl {k.Wahl.Art} {k.Wahl.Ziel} {H.Text(k.Wahl.Satz)} Grund {H.Text(k.Grund)}"); }
    }
    private int Steht(Func<Anlage, bool> f) => H.Anlagen.Count(a => a.Phase == Anlagenphase.Steht && a.Danach == null && f(a));
    private int Strom => Steht(a => a is Lager && a.Teil.Wert == 1);
    private bool Parkt(int art) => H.Anlagen.Any(a => a.Teil.Art == Teilart.Parkplatz && a.Teil.Wert == art);

    private void Neubau(Teilart art, int wert)
    {
        // Ohne Stellplatz lässt sich das Gerät für das neue Lager nicht kaufen
        foreach (int noetig in art switch { Teilart.StaplerLager => [Fahrzeugart.Stapler, Fahrzeugart.Zug], Teilart.PortalLager => [Fahrzeugart.Portal], Teilart.Halde => [Fahrzeugart.Radlader], _ => (int[])[] })
            if (!Parkt(noetig)) { Neubau(Teilart.Parkplatz, noetig); return; }
        if (art == Teilart.Parkplatz && wert == Fahrzeugart.Lkw + 5) return;
        var (l, t) = art switch
        {
            Teilart.StaplerLager => (_z.Zwischen(56, 80) * 1000, 42_000), Teilart.PortalLager => (_z.Zwischen(50, 80) * 1000, 54_000), Teilart.Halde => (_z.Zwischen(42, 60) * 1000, 41_000),
            Teilart.Parkplatz => Muster.Parkumriss(wert, wert == Fahrzeugart.Stapler ? 3 : 4), _ => (_z.Zwischen(8, 30) * 1000, _z.Zwischen(8, 20) * 1000),
        };
        for (int v = 0; v < 40; v++)
            if (Platz(H.Gelaende.Breite, H.Gelaende.Hoehe, H.Anlagen.Select(a => a.Teil), art, l, t) is var (x, y, w)) { int neu = Tue(Befehlsart.Bauen, art + " " + H.Takt, (int)art, x, y, w, l, t, art == Teilart.Parkplatz ? wert : 0); if (neu >= 0) _folge.Add((neu, -1)); return; }
    }

    public void Laufe()
    {
        Kaufe();
        long naechste = 60;
        for (int i = 0; i < Stunden * Hafen.TakteJeStunde; i++)
        {
            if (H.Takt == naechste) { Laune(); naechste = H.Takt + _z.Zwischen(300, 2400); }
            if (H.Takt % 120 == 0) NimmZurueck();
            H.Schritt();
            Halt();
            Pruefer.Takt();
        }
        // Der Spieler räumt auf: alles wieder erlauben, fehlende Geräte kaufen. Danach muss alles hinaus.
        long ende = H.Takt + (long)HoechstensLeeren * Hafen.TakteJeStunde;
        for (int runde = 0; H.Takt < ende; runde++)
        {
            foreach (var l in H.Linien.ToList()) Tue(Befehlsart.Linie, l.Kran, l.Ziel, 0);
            foreach (var a in H.Anlagen.ToList()) if (a is Lager { Annahme: false } or Halde { Annahme: false }) Tue(Befehlsart.Annahme, a.Nr, 1);
            foreach (var a in H.Anlagen.ToList()) if (a.Raeumt) Tue(Befehlsart.Raeumen, a.Nr, 0);
            if (runde == 0) { Tue(Befehlsart.Regler, (int)Wert.AbholungContainerJeStunde, 15); Tue(Befehlsart.Regler, (int)Wert.AbholungTonnenJeStunde, 250); }
            foreach (int art in new[] { Fahrzeugart.Stapler, Fahrzeugart.Portal, Fahrzeugart.Zug, Fahrzeugart.Radlader })
                if (!Parkt(art) && H.Anlagen.Any(a => art switch { Fahrzeugart.Portal => a is Lager { Portal: true }, Fahrzeugart.Radlader => a is Halde, _ => a is Lager { Portal: false } })) Neubau(Teilart.Parkplatz, art);
            Kaufe();
            for (int i = 0; i < Hafen.TakteJeStunde; i++) { if (H.Takt % 120 == 0) NimmZurueck(); H.Schritt(); Halt(); Pruefer.Takt(); }
            if (Leer() || Pruefer.Ewig > 20) break;
        }
        Pruefer.Bilanz();
        if (!Leer()) Problem = "läuft nicht leer: " + Rest();
        if (Pruefer.Ewig > 0) Problem += string.Concat(H.Fahrzeuge.Where(f => f.Heim >= 0).Select(f => $"\n        {f.Name} {f.Phase} Platz {f.Ort} {H.PlatzVon(f).Art}, Partner {f.Partner}, {H.Text(H.Warum(f))}"));
    }

    private static bool h1(Fahrzeug f) => !f.Faehrt && f.Grund.Art is Grundart.SpaeterFrei or Grundart.WegVersperrt or Grundart.WuerdeEinsperren && f.Grund.B >= 0 && !f.Faehrt;
    private bool Leer() => H.Schiffe.Count == 0 && H.Container.Count == 0 && H.Anlagen.All(a => a is not Halde { Kg: > 0 }) && H.Fahrzeuge.All(f => f.Kg == 0 && !f.Art.Kunde) && H.Baustelle == null;

    private string Rest() => string.Join("; ", H.Schiffe.Where(s => s.Phase != Schiffsphase.Wartet).Select(s => $"{s.Name} {s.Phase} {H.Ware(s.Ware).Name}: {H.Text(H.Warum(s))}").Concat(H.Anlagen.Where(a => a is Lager { Bestand: > 0 } or Halde { Kg: > 0 }).Select(a => $"{a.Name} {(a is Lager l ? l.Bestand : ((Halde)a).Kg)}"))
        .Concat(H.Fahrzeuge.Where(f => f.Kg > 0 || f.Container != null || f.Art.Kunde).Take(4).Select(f => $"{f.Name} {f.Phase}: {H.Text(H.Warum(f))}")).Concat(H.Hinweise().Select(x => H.Text(x))).Concat(H.Baustelle == null ? [] : [$"Baustelle {H.Baustelle.Anlage.Name} {H.Baustelle.Anlage.Phase}"])) + string.Concat(H.Fahrzeuge.Where(f => h1(f)).Take(4).Select(f => $"\n      {f.Name} Platz {f.Ort} {H.PlatzVon(f).Art} > {f.Grund.B}: {H.Felder.Dauerhaft(f, f.Grund.B)}")) + (Unverbunden(H) is { } u ? " | UNVERBUNDEN " + u : "") + string.Concat(H.Anlagen.Select(a => $"\n      {a.Name} {a.Teil.Art} {a.Phase} Wert {a.Teil.Wert} {(a is Kran k ? H.Text(H.Warum(k)) + ", " + k.Zustand + ", " + H.Text(k.Wahl.Satz) : "")}"));
}
