using System.Collections.Generic;
using System.Linq;
using Portsim.Simulation;

namespace Portsim.Pruefung;

/// <summary>
/// Ein großes volles Lager wird mitten im Betrieb abgerissen. Dann kommen viele Lkw auf einmal, und alle fahren über dieselbe Ringstraße.
/// Der Hafen ist genau der, den der Selbsttest mit der Maus baut.
/// </summary>
internal static class Raeumung
{
    private static Welt Hafen()
    {
        var s = new Bauprobe.Spieler(Programm.Wiese());
        void Baue(Werkart art, params int[] zahlen) => s.Gib(BefehlArt.Bauen, (int)art, zahlen);
        Baue(Werkart.Kaimauer, 59942, 879977, 397050, 970305);
        Baue(Werkart.Terminal, 59942, 879977, 397050, 970305, 350204, 1145138, 13095, 1054811);
        int terminal = s.Letztes;
        Baue(Werkart.Strasse, 70719, 917029, 369190, 997004, 1, 8333, 1, 0);
        Baue(Werkart.Strasse, 369190, 997004, 351590, 1062687, 1, 8333, 1, 0);
        Baue(Werkart.Strasse, 351590, 1062687, 53120, 982711, 1, 8333, 1, 0);
        Baue(Werkart.Strasse, 53120, 982711, 70719, 917029, 1, 8333, 1, 0);
        Baue(Werkart.Strasse, 351590, 1062687, 351590, 1300000, 0, 8333, 1, 0);
        Baue(Werkart.Kran, 156535, 905859, 0);
        Baue(Werkart.Kran, 175853, 911035, 0);
        Baue(Werkart.Kran, 282105, 939506, 0);
        Baue(Werkart.Containerlager, 314306, 1052697, 91757, 993064, -1, 3, 6);
        Baue(Werkart.Containerlager, 314306, 1052697, 91757, 993064, 1, 3, 2);
        for (int i = 0; i < 4; i++) s.Gib(BefehlArt.Kaufen, terminal, [(int)Werkart.Zugmaschine]);
        for (int i = 0; i < 2; i++) s.Gib(BefehlArt.Kaufen, terminal, [(int)Werkart.Stapler]);
        Baue(Werkart.Tor, 351590, 1209687);
        if (s.Abgelehnt.Count > 0) throw new System.InvalidOperationException("Der Hafen lässt sich nicht bauen: " + s.Abgelehnt[0]);
        return s.Welt;
    }

    internal static IEnumerable<(string, bool, string)> Laeufe(int zahl)
    {
        int geraeumt = 0, meiste = 0;
        long laengste = 0;
        string wo = "";
        for (int lauf = 0; lauf < zahl; lauf++)
        {
            var welt = Hafen();
            int start = (30 + lauf * 7) * 7200;
            for (int i = 0; i < start; i++) welt.Schritt();
            int block = welt.Hafen!.Plan.Bloecke[0].Werk, stunden = 0;
            welt.Gib(new Befehl(BefehlArt.Abreissen, block));
            for (; stunden < 48 && welt.FindeWerk(block) != null; stunden++)
                for (int i = 0; i < 7200; i++)
                {
                    welt.Schritt();
                    if (i % 200 != 0) continue;
                    meiste = System.Math.Max(meiste, welt.Hafen!.Verkehr.Fahrzeuge.Count);
                    foreach (var f in welt.Hafen!.Verkehr.Fahrzeuge) if (f.Seit > 0 && f.Aufgabe == Aufgabe.ZumRand) laengste = System.Math.Max(laengste, welt.Uhr.Takt - f.Seit);
                }
            if (welt.FindeWerk(block) == null) geraeumt++;
            else wo += $" Abriss nach {30 + lauf * 7} h: {welt.Hafen!.Container.Count(c => c.Ort == Ort.Lager && welt.Hafen!.Plan.Bloecke[c.Halter].Werk == block)} Container stehen nach 48 h noch da, {welt.Hafen!.Verkehr.Fahrzeuge.Count} Fahrzeuge.";
        }
        yield return ("Ein großes volles Lager ist in zwei Tagen geräumt", geraeumt == zahl, $"{geraeumt} von {zahl}, höchstens {meiste} Fahrzeuge zugleich, niemand stand auf dem Heimweg länger als {laengste / 120} min.{wo}");
    }
}
