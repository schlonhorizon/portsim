using System;
using System.Collections.Generic;
using System.Linq;
using Portsim.Simulation;

namespace Portsim.Bild;

/// <summary>Der Weg einer Ware vom Schiff bis zum Tor, Schritt für Schritt, und was davon schon steht. So ist von Anfang an zu sehen, was ein Hafen braucht.</summary>
/// <param name="Ware">Überschrift.</param>
/// <param name="Offen">Gehört aufgeklappt: Hier baut gerade jemand, oder es gibt noch gar nichts.</param>
/// <param name="Hindernis">Alles steht, und trotzdem geht es nicht: der Grund. Sonst leer.</param>
public sealed record Ladungsweg(string Ware, List<Ladungsweg.Schritt> Schritte, bool Offen, string Hindernis, int HindernisWerk)
{
    /// <param name="Text">Was zu tun ist oder woran es liegt. Steht nur da, wenn etwas fehlt.</param>
    /// <param name="Werkzeug">Damit baut man es. Null heißt: Es wird im Terminal gekauft.</param>
    /// <param name="Werk">Bauwerk, zu dem ein Klick führt, wenn es kein Werkzeug gibt.</param>
    /// <param name="Freiwillig">Geht auch ohne.</param>
    public sealed record Schritt(string Name, bool Da, string Text, Werkzeug? Werkzeug = null, int Werk = 0, bool Freiwillig = false);

    public bool Fertig => Hindernis.Length == 0 && Schritte.All(s => s.Da || s.Freiwillig);

    public static List<Ladungsweg> Alle(Hafen h)
    {
        var container = Fuer(h, false);
        var kies = Fuer(h, true);
        bool ohne = !h.Plan.Krane.Any(k => !k.Abriss);
        // Beide sind offen, solange noch nichts entschieden ist. Danach nur der, an dem gebaut wird
        return [container with { Offen = !container.Fertig && (ohne || Hat(h, false)) }, kies with { Offen = !kies.Fertig && (ohne || Hat(h, true)) }];
    }

    private static bool Hat(Hafen h, bool greifer) => h.Plan.Krane.Any(k => k.Greifer == greifer && !k.Abriss);

    private static Ladungsweg Fuer(Hafen h, bool greifer)
    {
        Ladungsweg? bester = null;
        int terminals = Math.Max(1, h.Plan.Terminals.Length);
        for (int t = 0; t < terminals; t++)
        {
            var weg = Fuer(h, greifer, h.Plan.Terminals.Length == 0 ? -1 : t);
            if (bester == null || weg.Schritte.Count(s => s.Da) > bester.Schritte.Count(s => s.Da)) bester = weg;
        }
        return bester!;
    }

    private static Werkzeug Mit(Werkart art, int zusatz = 0) => Bauwerkzeug.Alle.First(w => w.Art == art && w.Zusatz == zusatz);

    private static Ladungsweg Fuer(Hafen h, bool greifer, int t)
    {
        var plan = h.Plan;
        var schritte = new List<Schritt>();
        int schiff = h.Vorgaben.SchiffLaenge, laengste = plan.Kais.Length == 0 ? 0 : plan.Kais.Max(k => k.Laenge), terminal = t < 0 ? 0 : plan.Terminals[t].Werk;
        schritte.Add(new("Kaimauer", laengste >= schiff, plan.Kais.Length == 0 ? $"Zieh sie am Ufer entlang, mindestens {schiff / 1000} m gerade." : $"Für ein Schiff fehlen {Math.Max(1, (schiff - laengste + 999) / 1000)} m gerade Kante.", Mit(Werkart.Kaimauer)));
        bool amKai = plan.Bahnen.Any(b => b.Terminal == t && plan.Kais[b.Kai].Laenge >= schiff);
        schritte.Add(new("Terminal", amKai, t < 0 ? "Eine Fläche direkt hinter der Kaimauer." : "Es muss direkt an die Kaimauer grenzen.", Mit(Werkart.Terminal)));
        bool kran = plan.Krane.Any(k => k.Terminal == t && k.Greifer == greifer && !k.Abriss);
        schritte.Add(new(greifer ? "Greiferkran" : "Mobilkran", kran, "Er steht auf der Kaimauer und fährt zum Schiff.", Mit(Werkart.Kran, greifer ? 1 : 0)));
        if (greifer) schritte.Add(new("Halde", plan.Halden.Any(p => p.Terminal == t && !p.Abriss), "Ohne sie wartet der Kran, bis der nächste Kipper da ist.", Mit(Werkart.Halde), Freiwillig: true));
        else
        {
            schritte.Add(new("Zugmaschine", plan.Zugmaschinen.Any(g => g.Terminal == t && !g.Abriss), t < 0 ? "Du kaufst sie im Terminal, sobald es steht." : "Klicke hier und kaufe sie im Menü des Terminals.", null, terminal));
            schritte.Add(new("Containerlager", plan.Bloecke.Any(b => b.Terminal == t && !b.Abriss), "Es liegt irgendwo im Terminal.", Mit(Werkart.Containerlager)));
            schritte.Add(new("Reach Stacker", plan.Stapler.Any(g => g.Terminal == t && !g.Abriss), t < 0 ? "Du kaufst ihn im Terminal, sobald ein Containerlager steht." : "Er belädt Lkw. Klicke hier und kaufe ihn im Menü des Terminals.", null, terminal));
        }
        var netz = plan.Netz;
        // Stellen im Terminal, an die Lkw müssen
        var ziele = new List<int>();
        if (t >= 0)
        {
            ziele.AddRange(plan.Staende.Where(s => s.Terminal == t && s.Spur >= 0).Select(s => s.Spur));
            ziele.AddRange(plan.Bloecke.Where(b => b.Terminal == t).Select(b => b.Haltebuchten[0]));
            if (ziele.Count == 0) ziele.AddRange(netz.Spuren.Where(s => s.Strasse >= 0 && netz.Strassen[s.Strasse] is { Fahrweg: not 0 } f && f.Werk == terminal).Take(2).Select(s => s.Id));
        }
        bool strasse = ziele.Any(z => plan.Zufahrten.Any(a => netz.Erreichbar(a, z)) && plan.Ausfahrten.Any(a => netz.Erreichbar(z, a)));
        bool tor = plan.Tore.Any(p => !p.Abriss && ziele.Any(z => netz.Erreichbar(p.Spur, z)) && plan.Zufahrten.Any(a => netz.Erreichbar(a, p.Spur)));
        schritte.Add(new("Straße nach draußen", strasse, "Sie verbindet das Terminal mit der Landstraße.", Mit(Werkart.Strasse)));
        schritte.Add(new("Tor", tor, plan.Tore.Any(p => !p.Abriss) && strasse ? "Es muss auf der Straße stehen, über die Lkw ins Terminal kommen." : "Es steht auf der Straße zwischen Terminal und Landstraße.", Mit(Werkart.Tor)));

        string hindernis = "";
        int werk = 0;
        if (schritte.All(s => s.Da || s.Freiwillig))
        {
            var krane = Enumerable.Range(0, plan.Krane.Length).Where(i => plan.Krane[i].Terminal == t && plan.Krane[i].Greifer == greifer && !plan.Krane[i].Abriss).ToArray();
            if (krane.All(i => h.WasFehlt(i).Length > 0)) (hindernis, werk) = (h.WasFehlt(krane[0]), plan.Krane[krane[0]].Werk);
        }
        return new(greifer ? h.Vorgaben.Gueter[0].Name : "Container", schritte, false, hindernis, werk);
    }
}
