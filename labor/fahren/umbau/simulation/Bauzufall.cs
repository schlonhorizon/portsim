using System;
using System.Collections.Generic;

namespace Portsim.Umbauversuch;

/// <summary>Ein Umbau: ein Bauwerk kommt dazu oder eins fällt weg.</summary>
public readonly record struct Umbau(Bauwerk? Dazu, Bauwerk? Weg)
{
    public override string ToString() => Dazu != null ? $"{Dazu.Art} setzen" : $"{Weg?.Art} abreißen";
}

/// <summary>
/// Denkt sich Umbauten aus, wie sie ein Spieler machen könnte: Lager, Hallen und Parkplätze setzen und abreißen, in beliebigem Winkel.
/// Verboten ist nur, was körperlich nicht geht: Umrisse, die sich überdecken.
/// </summary>
public sealed class Bauzufall(Zufall z, Nummern nummern, Flaeche anfang)
{
    private readonly int _lager = Zaehle(anfang, true), _alle = Zaehle(anfang, false);

    private static bool Beweglich(Bauwerk w) => w.Art is Werkart.Lager or Werkart.Parkplatz && w.Tore.Count > 0 && w.Tore[0].Klasse == Fahrzeugart.Gespann || w.Art == Werkart.Eigenlager && w.Hintereinander || w.Art == Werkart.Hindernis && w.Fest.Count == 1;
    private static int Zaehle(Flaeche f, bool nurLager) { int n = 0; foreach (var w in f.Werke) if (Beweglich(w) && (!nurLager || w.Art is Werkart.Lager or Werkart.Eigenlager)) n++; return n; }

    private readonly List<Bauwerk> _abgerissen = [];

    /// <summary>Der nächste Umbau, oder keiner, wenn gerade nichts passt.</summary>
    public Umbau Naechster(Flaeche f)
    {
        var u = Waehle(f);
        if (u.Weg != null) { _abgerissen.Add(u.Weg); if (_abgerissen.Count > 6) _abgerissen.RemoveAt(0); }
        return u;
    }

    /// <summary>Etwas Abgerissenes wieder hinstellen, genau so oder ein Stück versetzt und gedreht.</summary>
    private Bauwerk? Zurueck(Flaeche f)
    {
        if (_abgerissen.Count == 0) return null;
        int i = z.Unter(_abgerissen.Count), nr = nummern.Werk();
        var alt = _abgerissen[i];
        if (alt.Nochmal == null || nummern.Frei < alt.Plaetze.Count + 20) return null;
        for (int versuch = 0; versuch < 20; versuch++)
        {
            int weit = versuch * 1000;
            var b = versuch == 0 && z.Unter(2) == 0 ? alt.Nochmal(nr, nummern.Platz, 0, 0, 0) : alt.Nochmal(nr, nummern.Platz, z.Zwischen(-weit, weit), z.Zwischen(-weit, weit), z.Zwischen(-1500, 1500));
            if (Geht(f, b, 0)) { _abgerissen.RemoveAt(i); return b; }
            nummern.Zurueck(b);
        }
        return null;
    }

    private Umbau Waehle(Flaeche f)
    {
        int lager = Zaehle(f, true), alle = Zaehle(f, false), parkplaetze = 0;
        foreach (var w in f.Werke) if (w.Art == Werkart.Parkplatz) parkplaetze++;
        // Um den Bestand vom Anfang herum pendeln
        if (z.Unter(100) >= 50 + (alle - _alle) * 12)
        {
            if (z.Unter(100) < 60 && Zurueck(f) is { } wieder) return new Umbau(wieder, null);
            for (int versuch = 0; versuch < 3; versuch++)
                if (Setze(f, lager < _lager) is { } neu) return new Umbau(neu, null);
        }
        for (int versuch = 0; versuch < 200; versuch++)
        {
            var w = f.Werke[z.Unter(f.Werke.Count)];
            if (!Beweglich(w)) continue;
            if (w.Art == Werkart.Parkplatz && parkplaetze < 2 || w.Art is Werkart.Lager or Werkart.Eigenlager && (lager - 1) * 2 < _lager) continue;
            return new Umbau(null, w);
        }
        return Setze(f, false) is { } halle ? new Umbau(halle, null) : Zurueck(f) is { } alt ? new Umbau(alt, null) : default;
    }

    private Bauwerk? Setze(Flaeche f, bool lager)
    {
        int was = z.Unter(100), nr = nummern.Werk(), frei = nummern.Frei;
        bool portal = f.Name is "hafen-b" or "hafen-c", weit = f.Name == "normal";
        // Meist gerade zum Raster, manchmal quer, manchmal beliebig schräg
        int w = z.Unter(100) switch { < 45 => 0, < 60 => Zahl.Halb, < 75 => Zahl.Viertel, < 85 => 3 * Zahl.Viertel, _ => z.Unter(Zahl.Voll) };
        Func<int, int, Bauwerk> baue;
        if (lager || was < 45)
        {
            if (frei < 60) return null;
            if (portal)
            {
                int teile = z.Zwischen(3, 5), laenge = 60_000 + teile * 24_000;
                var plaetze = new int[teile];
                for (int i = 0; i < teile; i++) plaetze[i] = laenge / 2 - 40_000 - (teile - 1 - i) * 24_000;
                bool kran = f.Name == "hafen-b";
                baue = (x, y) => Bauwerk.Portalblock(nr, nummern.Platz, x, y, w, laenge, 5000, plaetze, false, kran);
            }
            else if (weit)
            {
                int[] plaetze = z.Unter(2) == 0 ? [-32_000, 0, 32_000] : [-16_000, 16_000], stapel = z.Unter(3) switch { 0 => [7000, 8000, 7000], 1 => [8000, 8000], _ => [8000, 0] };
                baue = (x, y) => Bauwerk.Lager(nr, nummern.Platz, x, y, w, plaetze.Length == 3 ? 108_000 : 76_000, stapel, 27_000, plaetze);
            }
            else
            {
                int[] stapel = z.Unter(2) == 0 ? [6000, 9000] : [6000, 0];
                baue = (x, y) => Bauwerk.Lager(nr, nummern.Platz, x, y, w, 76_000, stapel, 20_000, [-14_000, 14_000]);
            }
        }
        else if (was < 65)
        {
            int anzahl = z.Zwischen(5, 12);
            if (frei < 30) return null;
            baue = (x, y) => Bauwerk.Parkplatz(nr, nummern.Platz, x, y, w, anzahl, 5000);
        }
        else
        {
            // Auf engen Flächen eher ein Container oder Schuppen als eine Halle
            int hl = weit || portal ? z.Zwischen(6, 25) * 1000 : z.Zwischen(3, 14) * 1000, hb = weit || portal ? z.Zwischen(5, 15) * 1000 : z.Zwischen(1, 7) * 1000;
            baue = (x, y) => Bauwerk.Hindernis(nr, new Rechteck(x, y, w, hl, hb, "Halle"));
        }
        // Meist lässt der Spieler Platz zum Fahren, manchmal baut er dicht an dicht
        int rand = z.Unter(100) < 75 ? 14_000 : 1000;
        for (int versuch = 0; versuch < 150; versuch++)
        {
            var b = baue(z.Unter(f.Breite), z.Unter(f.Hoehe));
            if (Geht(f, b, rand)) return b;
            nummern.Zurueck(b);
        }
        return null;
    }

    /// <summary>Körperlich möglich ist, was sich mit nichts überdeckt.</summary>
    public static bool Geht(Flaeche f, Bauwerk b, int rand = 0)
    {
        foreach (var r in b.Umrisse)
        {
            var (hx, hy) = r.Halb();
            if (r.X - hx < 0 || r.Y - hy < 0 || r.X + hx > f.Breite || r.Y + hy > f.Hoehe) return false;
            foreach (var w in f.Werke) foreach (var q in w.Umrisse) if (r.Trifft(q, rand)) return false;
        }
        return true;
    }
}
