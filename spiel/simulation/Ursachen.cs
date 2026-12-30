using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>Alles im Hafen, was warten kann und sich anklicken lässt.</summary>
public enum Sache { Nichts, Container, Fahrzeug, Schiff, Kran, Stapler, Radlader, Halde, Bauwerk }

/// <summary>Ein Glied der Kette: Wer steht hier, und warum?</summary>
public readonly record struct Glied(Sache Art, int Id, Grund Grund);

/// <summary>
/// Verfolgt eine Wartezeit bis zu ihrer Ursache: Der Lkw wartet auf den Reach Stacker, der gerade für einen anderen arbeitet.
/// Liest den Hafen nur. Das letzte Glied ist die Ursache, es wartet selbst auf niemanden mehr.
/// </summary>
public static class Ursachen
{
    /// <summary>Diese Gründe sind ein Ende. Alle anderen zeigen auf jemanden, der im Weg ist.</summary>
    public static bool IstEnde(Grund g) => g is Grund.Unterwegs or Grund.Arbeitet or Grund.Abfertigung or Grund.AufSchiff or Grund.AufTermin or Grund.KeineArbeit or Grund.LagerVoll or Grund.Wartering or Grund.Unfertig;

    public static List<Glied> Kette(Hafen h, Sache art, int id)
    {
        var kette = new List<Glied>();
        while (art != Sache.Nichts)
        {
            foreach (var g in kette)
                if (g.Art == art && g.Id == id)
                {
                    kette.Add(new Glied(art, id, Grund.Wartering)); // die Kette schließt sich
                    return kette;
                }
            var (grund, naechster, nr) = art switch
            {
                Sache.Container => Container(h, id),
                Sache.Fahrzeug => Fahrzeug(h, id),
                Sache.Schiff => Schiff(h, id),
                Sache.Kran => Kran(h, h.Krane[id]),
                Sache.Stapler => Stapler(h.Stapler[id]),
                Sache.Radlader => Radlader(h.Radlader[id]),
                _ => Ende(Grund.Arbeitet), // eine Halde wartet auf niemanden
            };
            kette.Add(new Glied(art, id, grund));
            (art, id) = (naechster, nr);
        }
        return kette;
    }

    private static (Grund, Sache, int) Ende(Grund g) => (g, Sache.Nichts, 0);

    /// <summary>Im Weg stehen kann ein Fahrzeug oder, mit negativer Nummer, ein Reach Stacker.</summary>
    private static (Grund, Sache, int) Weiter(Grund g, int wer) => wer < 0 ? (g, Sache.Stapler, -1 - wer) : (g, Sache.Fahrzeug, wer);

    private static (Grund, Sache, int) Stapler(Stapler s)
    {
        if (s.WartetAuf != 0) return Weiter(s.Grund, s.WartetAuf);
        return Ende(s.Phase != Staplerphase.Bereit ? Grund.Arbeitet : s.Grund == Grund.Keiner ? Grund.KeineArbeit : s.Grund);
    }

    private static (Grund, Sache, int) Radlader(Radlader r) =>
        r.Grund == Grund.AufLkw ? (Grund.AufLkw, Sache.Fahrzeug, r.Fahrzeug) : Ende(r.Phase == Laderphase.Bereit ? Grund.KeineArbeit : Grund.Arbeitet);

    /// <summary>Wer sich um das Fahrzeug in der Haltebucht kümmert, schon jetzt oder als Nächstes.</summary>
    private static (Grund, Sache, int) Kuemmert(Hafen h, Fahrzeug f)
    {
        foreach (var s in h.Stapler) if (s.Fahrzeug == f.Id) return (Grund.AufStapler, Sache.Stapler, s.Nr);
        if (f.Aufgabe != Aufgabe.ZumLager && h.FindeContainer(Hafen.Bestellt(f)) is { Ort: Ort.Stapler } c) return (Grund.AufStapler, Sache.Stapler, c.Halter);
        return f.Stapler >= 0 ? (Grund.AufStapler, Sache.Stapler, f.Stapler) : Ende(Grund.Unterwegs);
    }

    private static (Grund, Sache, int) Container(Hafen h, int id)
    {
        if (h.FindeContainer(id) is not { } c) return Ende(Grund.Unterwegs);
        switch (c.Ort)
        {
            case Ort.Schiff:
                return h.FindeSchiff(c.Halter)!.Phase == Schiffsphase.Loeschen ? (Grund.AufKran, Sache.Kran, h.FindeSchiff(c.Halter)!.Platz) : (Grund.AufSchiff, Sache.Schiff, c.Halter);
            case Ort.Kran:
                foreach (var k in h.Krane) if (k.Container == id) return (Grund.AufKran, Sache.Kran, k.Nr);
                return Ende(Grund.Arbeitet);
            case Ort.Fahrzeug:
                return Fahrzeug(h, c.Halter);
            case Ort.Stapler:
                return Ende(Grund.Arbeitet);
            default:
                foreach (var f in h.Verkehr.Fahrzeuge) if (Hafen.Bestellt(f) == id) return (Grund.AufLkw, Sache.Fahrzeug, f.Id);
                return Ende(Grund.AufTermin);
        }
    }

    private static (Grund, Sache, int) Fahrzeug(Hafen h, int id)
    {
        var f = h.Verkehr.Finde(id);
        if (f == null || f.Tempo > 0) return Ende(Grund.Unterwegs);
        if (f.WartetAuf != 0) return Weiter(f.Grund, f.WartetAuf);
        switch (f.Grund)
        {
            case Grund.AufKran:
                return (Grund.AufKran, Sache.Kran, f.Kran);
            case Grund.AufSchiff:
                return Erwartet(h, f.Kran) is { } s ? (Grund.AufSchiff, Sache.Schiff, s.Id) : Ende(Grund.AufSchiff);
            case Grund.AufStapler:
                return Kuemmert(h, f);
            case Grund.AufLader:
                return (Grund.AufLader, Sache.Radlader, f.Block - h.Plan.Bloecke.Length);
            case Grund.KeineArbeit:
                return Ende(Grund.KeineArbeit);
            case Grund.Abfertigung:
            case Grund.LagerVoll:
            case Grund.Unfertig:
                return Ende(f.Grund);
            case Grund.AufEinlass:
                int lager = f.Block; // beim Kipper steht die Halde schon fest
                if (h.FindeContainer(Hafen.Bestellt(f)) is { } c)
                {
                    if (c.Ort != Ort.Lager) return (Grund.AufStapler, Sache.Stapler, c.Halter); // wird gerade umgestapelt
                    lager = c.Halter;
                }
                if (f.Nutzlast > 0 && f.Block < 0) return (Grund.AufKran, Sache.Kran, f.Kran); // er will direkt neben den Kran
                Fahrzeug? drin = null; // wer am längsten vor dem Block steht
                foreach (var g in h.Verkehr.Fahrzeuge)
                    if (g.Aufgabe is Aufgabe.Holen or Aufgabe.Laden && g.Block == lager && (drin == null || (g.Seit > 0 && (drin.Seit == 0 || g.Seit < drin.Seit)))) drin = g;
                return drin != null ? (Grund.AufEinlass, Sache.Fahrzeug, drin.Id) : Ende(Grund.Unterwegs);
            default:
                return Ende(Grund.Unterwegs); // fährt im nächsten Augenblick an
        }
    }

    /// <summary>Das Schiff, das als Nächstes an diesen Kran kommt.</summary>
    private static Schiff? Erwartet(Hafen h, int kran)
    {
        foreach (var s in h.Schiffe) if (h.Reicht(kran, s) && s.Phase < Schiffsphase.Losmachen) return s;
        return null;
    }

    private static (Grund, Sache, int) Schiff(Hafen h, int id)
    {
        if (h.FindeSchiff(id) is not { } s) return Ende(Grund.Unterwegs);
        if (s.Phase == Schiffsphase.Loeschen) return h.KranFuer(s) is >= 0 and var loescht ? (Grund.AufKran, Sache.Kran, loescht) : Ende(Grund.Unfertig);
        if (s.WartetAuf != 0) return (s.Grund, Sache.Schiff, s.WartetAuf);
        if (s.Grund == Grund.LiegeplatzBesetzt)
        {
            Schiff? bald = null; // das am Kai, das voraussichtlich zuerst fertig ist
            foreach (var g in h.Schiffe)
                if (g.Platz >= 0 && h.FahrplanVon(g.Id).Ware == h.FahrplanVon(s.Id).Ware && g.Phase != Schiffsphase.Auslauf && (bald == null || g.Phase > bald.Phase || (g.Phase == bald.Phase && g.Ladung.Count < bald.Ladung.Count))) bald = g;
            if (bald != null) return (Grund.LiegeplatzBesetzt, Sache.Schiff, bald.Id);
            return Ende(Grund.Unfertig); // es gibt keinen fertigen Liegeplatz mehr
        }
        return Ende(s.Phase is Schiffsphase.Festmachen or Schiffsphase.Losmachen ? Grund.Arbeitet : Grund.Unterwegs);
    }

    private static (Grund, Sache, int) Kran(Hafen h, Kran k)
    {
        if (k.Grund is Grund.LagerVoll or Grund.Unfertig || k.Faehrt) return Ende(k.Faehrt ? Grund.Unterwegs : k.Grund);
        if (k.Grund == Grund.KeinHalteplatz)
        {
            Fahrzeug? steht = null; // wer schon am längsten in einer Haltebucht steht
            foreach (var f in h.Verkehr.Fahrzeuge)
                if (f.Aufgabe == Aufgabe.ZumLager && (steht == null || (f.Seit > 0 && (steht.Seit == 0 || f.Seit < steht.Seit)))) steht = f;
            return steht != null ? (Grund.KeinHalteplatz, Sache.Fahrzeug, steht.Id) : Ende(Grund.Arbeitet);
        }
        if (k.Grund == Grund.Nachbarkran)
            foreach (var t in h.Krane) if (t != k && t.Bucht >= 0 && h.Plan.Krane[t.Nr].Kante == h.Plan.Krane[k.Nr].Kante) return (Grund.Nachbarkran, Sache.Kran, t.Nr);
        if (k.Phase == Kranphase.Bereit) return Erwartet(h, k.Nr) is { Phase: not Schiffsphase.Loeschen } s ? (Grund.AufSchiff, Sache.Schiff, s.Id) : Ende(Grund.AufSchiff);
        if (k.Phase != Kranphase.UeberFahrzeug) return Ende(Grund.Arbeitet);
        // Die nächste leere Zugmaschine. Ist keine zugeteilt, dann die, die am längsten noch beladen steht.
        Fahrzeug? z = null;
        long weit = long.MaxValue;
        foreach (var f in h.Verkehr.Fahrzeuge)
        {
            if (f.Aufgabe is not (Aufgabe.ZumKran or Aufgabe.LadenAmKran) || f.Kran != k.Nr) continue;
            long w = h.Verkehr.Fahrzeit(f, h.Stand(k.Nr)?.Spur ?? h.Plan.Ausfahrten[0]);
            if (w < weit) (weit, z) = (w, f);
        }
        if (z == null)
            foreach (var f in h.Verkehr.Fahrzeuge)
                if (f.Aufgabe == Aufgabe.ZumLager && (z == null || (f.Seit > 0 && (z.Seit == 0 || f.Seit < z.Seit)))) z = f;
        if (h.Plan.Krane[k.Nr].Greifer) return z != null ? (Grund.AufLkw, Sache.Fahrzeug, z.Id) : Ende(Grund.AufLkw);
        return z != null ? (Grund.AufZugmaschine, Sache.Fahrzeug, z.Id) : Ende(Grund.Unterwegs);
    }
}
