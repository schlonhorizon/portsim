using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>Eine Lage für ein aufgezogenes Lager, eine Halde oder einen Parkplatz, fertig zum Bauen.</summary>
/// <param name="Zahlen">Für <see cref="BefehlArt.Bauen"/>.</param>
/// <param name="Rahmen">Die Ecken der Fläche. Zwischen der ersten und der zweiten ist vorn.</param>
/// <param name="Drehung">Wohin die Vorderseite zeigt: 0 zum Kai, 1 vom Kai weg, 2 nach links, 3 nach rechts, -1 zur Straße.</param>
/// <param name="Stufe">0: genau so aufgezogen. Darüber ist sie zurechtgerückt, damit sie mit ihrem Fahrweg ins Terminal passt.</param>
public sealed record Lage(int[] Zahlen, (int X, int Y)[] Rahmen, int Drehung, int Stufe);

/// <summary>
/// Der Spieler zieht nur ein Rechteck auf. Hier wird daraus, was sich bauen lässt: ganze Buchten, Reihen und Plätze, und vorn der Platz für den Fahrweg.
/// Weil es mehrere Seiten gibt, an denen vorn sein kann, kommt eine Liste heraus. Die erste Lage, gegen die nichts spricht, gilt.
/// </summary>
public static class Flaechen
{
    /// <summary>Von der Mitte des Fahrwegs bis zum Rand der Fläche.</summary>
    public const int Vorn = 4_700;
    /// <summary>So viel Tiefe einer Halde brauchen Kipper und Radlader.</summary>
    public const int Ladezone = 30_000 - Vorn;
    private const int Lagerluft = Netz.Seitenabstand + Netz.Spurversatz - Vorn;

    public static bool Ist(Werkart art) => art is Werkart.Containerlager or Werkart.Halde or Werkart.Parkplatz;

    /// <summary>Rundet ein Rechteck auf das, was es an Buchten, Reihen und Plätzen gibt.</summary>
    /// <returns>Passt heißt: Es wird nicht größer als aufgezogen.</returns>
    public static (int Laenge, int Tiefe, bool Passt, int[] Zahlen) Runde(Werkart art, int laenge, int tiefe, int lagen)
    {
        switch (art)
        {
            case Werkart.Containerlager:
            {
                int l = Math.Max(Hafenplan.KleinstesLager, Math.Min(60, laenge / Block.Buchtbreite)) * Block.Buchtbreite, reihen = Block.Reihen;
                while (reihen + 2 <= Block.MeisteReihen && Lagerluft + Hafenplan.Lagertiefe(reihen + 2) <= tiefe + 3_000 && Hafenplan.Buchten(l, reihen + 2) >= 2) reihen += 2;
                int t = Lagerluft + Hafenplan.Lagertiefe(reihen);
                return (l, t, laenge >= l && tiefe + 3_000 >= t, [lagen, reihen]);
            }
            case Werkart.Halde:
            {
                int l = Math.Clamp(laenge / 2_000 * 2_000, 40_000, 240_000), t = Math.Clamp((tiefe - Ladezone) / 2_000 * 2_000, 26_000, 60_000);
                return (l, t + Ladezone, laenge >= l && tiefe >= t + Ladezone, [t]);
            }
            default:
            {
                int n = Math.Clamp(laenge / Hafenplan.Parkbreite, 1, 40), reihen = Math.Clamp((tiefe + 2 * Vorn + 5_000) / Hafenplan.Parkreihe, 1, 6), t = reihen * Hafenplan.Parkreihe - 2 * Vorn;
                return (n * Hafenplan.Parkbreite, t, tiefe + 5_000 >= t, [n, reihen]);
            }
        }
    }

    /// <summary>Der Platz im Terminal ohne den Streifen, auf dem die Krane fahren, im Koordinatenkreuz am Kai entlang.</summary>
    public static (int X0, int Y0, int X1, int Y1) Innen(Hafenplan plan, int terminal)
    {
        var r = plan.Richtung(terminal);
        int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
        foreach (var e in plan.Terminals[terminal].Rand)
        {
            var (x, y) = r.Hier(e);
            (x0, y0, x1, y1) = (Math.Min(x0, x), Math.Min(y0, y), Math.Max(x1, x), Math.Max(y1, y));
        }
        foreach (var b in plan.Bahnen)
        {
            var k = plan.Kais[b.Kai];
            if (b.Terminal == terminal && k.Achse.Parallel(r)) y0 = Math.Max(y0, r.Hier(k.Achse.Ab(k.Von, 0, Hafenplan.Kranstreifen)).Y);
        }
        return (x0, y0, x1, y1);
    }

    /// <summary>Alle Lagen zu einem Rechteck, das von p nach m aufgezogen ist, die beste zuerst.</summary>
    /// <param name="drehung">So soll die Vorderseite liegen. -1 heißt: egal.</param>
    public static List<Lage> Lagen(Hafenplan plan, Werkart art, (int X, int Y) p, (int X, int Y) m, int lagen, int drehung = -1)
    {
        var liste = new List<Lage>();
        int terminal = plan.TerminalBei(p);
        if (terminal < 0) return liste;
        var kai = plan.Richtung(terminal);
        var (dx, dy) = kai.Hier((long)m.X - p.X, (long)m.Y - p.Y);
        int[] laengs = art == Werkart.Halde ? [1, 0] : [0, 1], quer = [2, 3];
        int[] folge = drehung >= 0 ? [drehung] : Math.Abs(dx) >= Math.Abs(dy) ? [.. laengs, .. quer] : [.. quer, .. laengs];
        var (links, unten, rechts, oben) = Innen(plan, terminal);
        var gerueckt = new List<(long Weit, Lage Lage)>();
        var knapp = new List<Lage>();
        for (int stufe = 0; stufe < 3; stufe++)
            foreach (int d in folge)
            {
                // In diesem Koordinatenkreuz liegt die Fläche hinter ihrer Vorderseite, y zeigt nach hinten
                var r = d switch { 0 => kai, 1 => kai.Umgekehrt, 2 => kai.Links.Umgekehrt, _ => kai.Links };
                var (x, y) = r.Hier((long)m.X - p.X, (long)m.Y - p.Y);
                var hier = r.Hier(p);
                // Quer zum Kai beginnt ihr Fahrweg an dem der Krane
                var (e0, e1) = (r.Hier(kai.Welt(links, d < 2 ? unten : unten - Hafenplan.Kranstreifen + Hafenplan.Kaistrasse)), r.Hier(kai.Welt(rechts, oben)));
                // Der freie Platz, von p aus gesehen. Vor der Fläche liegt der Fahrweg, und an beiden Enden ragt er über sie hinaus
                int vonX = Math.Min(e0.X, e1.X) - hier.X, bisX = Math.Max(e0.X, e1.X) - hier.X, vonY = Math.Min(e0.Y, e1.Y) - hier.Y + Vorn + Hafenplan.Strassenhalb + 100 + (d == 1 && drehung < 0 ? Zugang : 0), bisY = Math.Max(e0.Y, e1.Y) - hier.Y - 100;
                if (stufe == 0)
                {
                    var (l, t, passt, zahlen) = Runde(art, Math.Abs(x), Math.Abs(y), lagen);
                    int x0 = x >= 0 ? 0 : -l, y0 = y >= 0 ? 0 : -t, frei = Seitenrand(art, l);
                    // Wo der Fahrweg am Rand des Terminals klemmt, ist ein Stück daneben besser
                    if (passt && x0 >= vonX + frei && x0 + l <= bisX - frei && y0 >= vonY) liste.Add(Mach(l, t, zahlen, x0, y0));
                    else if (passt || knapp.Count == 0) knapp.Add(Mach(l, t, zahlen, x0, y0));
                    continue;
                }
                // Stufe 1: so groß wie aufgezogen, soweit Platz ist. Stufe 2: die kleinste Größe
                int rand = Seitenrand(art, stufe == 1 ? Math.Min(Math.Abs(x), bisX - vonX) : 0);
                var (weit, tief, _, z) = stufe == 1 ? Runde(art, Math.Min(Math.Abs(x), bisX - vonX - 2 * rand), Math.Min(Math.Abs(y), bisY - vonY), lagen) : Runde(art, 0, 0, lagen);
                rand = Seitenrand(art, weit);
                if (weit > bisX - vonX - 2 * rand || tief > bisY - vonY) continue;
                int wunschX = Math.Clamp(x >= 0 ? 0 : -weit, vonX + rand, bisX - rand - weit), wunschY = Math.Clamp(y >= 0 ? 0 : -tief, vonY, bisY - tief);
                foreach (int y0 in Reihen(plan, terminal, r, hier.Y - Vorn, wunschY, vonY, bisY - tief))
                    foreach (int x0 in weit + 2 * rand + 20_000 < bisX - vonX ? new[] { wunschX, vonX + rand, bisX - rand - weit } : [wunschX])
                        gerueckt.Add((Math.Abs((long)x0 - wunschX) + Math.Abs((long)y0 - wunschY) + (stufe - 1) * 40_000L, Mach(weit, tief, z, x0, y0)));

                Lage Mach(int l, int t, int[] zahlen, int x0, int y0)
                {
                    var (a, b) = (r.Ab(p, x0, y0 - Vorn), r.Ab(p, x0 + l, y0 - Vorn));
                    return new([a.X, a.Y, b.X, b.Y, 1, .. zahlen], [r.Ab(p, x0, y0), r.Ab(p, x0 + l, y0), r.Ab(p, x0 + l, y0 + t), r.Ab(p, x0, y0 + t)], d, stufe);
                }
            }
        // Was dem Gewünschten am nächsten kommt, zuerst. Gleich weit Entferntes bleibt in seiner Reihenfolge
        for (int i = 1; i < gerueckt.Count; i++)
            for (int k = i; k > 0 && gerueckt[k].Weit < gerueckt[k - 1].Weit; k--) (gerueckt[k], gerueckt[k - 1]) = (gerueckt[k - 1], gerueckt[k]);
        foreach (var (_, l) in gerueckt)
        {
            bool schon = false;
            foreach (var da in liste) schon |= da.Zahlen.AsSpan().SequenceEqual(l.Zahlen);
            if (!schon && liste.Count < MeisteLagen) liste.Add(l);
        }
        liste.AddRange(knapp);
        return liste;
    }

    private const int MeisteLagen = 24;
    private const int Zugang = 20_000; // so viel Platz braucht eine Straße von draußen, um hinter einem Lager zum Ende seines Fahrwegs abzubiegen

    /// <summary>
    /// Die erste Lage, die sich bauen lässt und bei der danach alles zusammenhängt. Gibt es keine solche, gilt die erste, die sich bauen lässt, und Mangel sagt, was dann fehlt.
    /// Lässt sich keine bauen, ist Nr -1 und Grund der Grund, aus dem die erste nicht geht.
    /// </summary>
    /// <param name="probiere">Rechnet die Lage mit dieser Nummer durch.</param>
    public static (int Nr, Vorschau Antwort, string Mangel) Waehle(Hafenplan jetzt, int zahl, Func<int, Vorschau> probiere)
    {
        (int Nr, Vorschau Antwort, string Mangel)? erste = null, abgelehnt = null;
        for (int i = 0; i < zahl; i++)
        {
            var antwort = probiere(i);
            if (antwort.Plan == null) { abgelehnt ??= (-1, antwort, ""); continue; }
            string mangel = Mangel(jetzt, antwort.Plan);
            if (mangel.Length == 0) return (i, antwort, "");
            erste ??= (i, antwort, mangel);
        }
        return erste ?? abgelehnt ?? throw new ArgumentException("keine Lage");
    }

    /// <summary>Was nach einem Umbau nicht mehr zusammenhängt oder gar nicht erst angeschlossen ist. Leer, wenn alles passt.</summary>
    public static string Mangel(Hafenplan alt, Hafenplan neu)
    {
        for (int b = 0; b < alt.Bahnen.Length && b < neu.Bahnen.Length; b++)
            if (Halt(alt, b) >= 0 && Halt(neu, b) < 0) return "Den Kranen bleibt damit kein Platz für ihren Fahrweg.";
        for (int b = 0; b < neu.Bloecke.Length; b++)
        {
            var block = neu.Bloecke[b];
            int frueher = Array.FindIndex(alt.Bloecke, x => x.Werk == block.Werk && x.Teil == block.Teil);
            if (Verbunden(neu, block.Terminal, block.Haltebuchten[0]) || frueher >= 0 && !Verbunden(alt, block.Terminal, alt.Bloecke[frueher].Haltebuchten[0])) continue;
            return frueher < 0 ? "Von hier führt kein Fahrweg zu den Kranen." : $"Damit führt kein Fahrweg mehr von den Kranen zu {block.Name}.";
        }
        for (int t = 0; t < alt.Terminals.Length && t < neu.Terminals.Length; t++)
            if (Draussen(alt, t) && !Draussen(neu, t)) return "Damit führt kein Fahrweg mehr von den Kranen zur Straße nach draußen.";
        return "";
    }

    /// <summary>Eine Fahrspur, auf der an dieser Kranbahn beladen wird, oder -1.</summary>
    private static int Halt(Hafenplan plan, int bahn)
    {
        foreach (var s in plan.Staende) if (s.Bahn == bahn && s.Spur >= 0) return s.Spur;
        return -1;
    }

    private static bool Verbunden(Hafenplan plan, int terminal, int spur)
    {
        bool einer = false;
        foreach (var s in plan.Staende)
        {
            if (s.Terminal != terminal || s.Spur < 0) continue;
            einer = true;
            if (plan.Netz.Erreichbar(s.Spur, spur) && plan.Netz.Erreichbar(spur, s.Spur)) return true;
        }
        return !einer; // ohne Kai gibt es nichts anzuschließen
    }

    private static bool Draussen(Hafenplan plan, int terminal)
    {
        foreach (var s in plan.Staende) if (s.Terminal == terminal && s.Spur >= 0) foreach (int a in plan.Ausfahrten) if (plan.Netz.Erreichbar(s.Spur, a)) return true;
        return false;
    }

    /// <summary>Kommt von dieser Straße niemand zu den Kranen, obwohl sie bis ins Terminal reicht? Dann steht hier, woran es liegt. Sonst leer.</summary>
    public static string Strassenende(Hafenplan plan, int werk)
    {
        foreach (var w in plan.Werke)
        {
            if (w.Nr != werk || w.Art != Werkart.Strasse) continue;
            foreach (var (p, vor) in new[] { (w.Punkt(0), w.Punkt(1)), (w.Punkt(1), w.Punkt(0)) })
            {
                int t = plan.TerminalBei(p);
                if (t < 0) t = plan.TerminalBei(Achse.Von(vor, p).Ab(p, 5_000, 0)); // sie endet genau am Rand
                if (t < 0 || Draussen(plan, t)) continue;
                bool raus = false, halt = false;
                foreach (var s in plan.Netz.Spuren) if (s.Strasse >= 0 && s.Name.A == werk) foreach (int a in plan.Ausfahrten) raus |= plan.Netz.Erreichbar(s.Id, a);
                foreach (var s in plan.Staende) halt |= s.Terminal == t && s.Spur >= 0;
                if (raus && halt) return "Vor dem Ende dieser Straße ist kein Platz für einen Fahrweg. So kommt niemand zu den Kranen.";
            }
        }
        return "";
    }

    /// <summary>So viele Meter ist ein Terminal zu flach für ein Containerlager. 0 heißt: Es passt eins hinein.</summary>
    public static int FehltFuerLager(Hafenplan plan, int terminal)
    {
        var (x0, y0, x1, y1) = Innen(plan, terminal);
        const int lang = Hafenplan.KuerzesterLagerweg + 9_000;
        // Entweder steht es quer am Weg der Krane, oder längs dahinter
        int fehlt = Hafenplan.Kaistrasse - Hafenplan.Kranstreifen + lang - (y1 - y0);
        if (x1 - x0 >= lang) fehlt = Math.Min(fehlt, 60_000 - (y1 - y0));
        return Math.Max(0, (fehlt + 999) / 1000);
    }

    /// <summary>So weit bleibt eine Fläche vom Rand weg, damit ihr Fahrweg an beiden Enden noch abbiegen kann. Vor einem kurzen Lager ist er länger als das Lager selbst.</summary>
    private static int Seitenrand(Werkart art, int laenge) => 4_500 + (art == Werkart.Containerlager ? Math.Max(Hafenplan.Wegende + 6_000, (Hafenplan.KuerzesterLagerweg - laenge + 1) / 2) : art == Werkart.Halde ? Hafenplan.Wegende + 6_000 : Hafenplan.Wegende + 10_000);

    /// <summary>Wie weit hinten die Fläche liegen kann: am liebsten dort, wo sie soll, sonst so, dass ihr Fahrweg auf einem vorhandenen liegt.</summary>
    /// <param name="weg">Hier läge der Fahrweg, wenn die Fläche bei 0 anfinge.</param>
    private static List<int> Reihen(Hafenplan plan, int terminal, Achse r, int weg, int wunsch, int von, int bis)
    {
        var liste = new List<int> { wunsch };
        foreach (var s in plan.Netz.Strassen)
        {
            if (s.Mitte != null) continue;
            (int X, int Y) wa = (plan.Netz.Knoten[s.Von].X, plan.Netz.Knoten[s.Von].Y), wb = (plan.Netz.Knoten[s.Nach].X, plan.Netz.Knoten[s.Nach].Y);
            if (plan.TerminalBei(((wa.X + wb.X) / 2, (wa.Y + wb.Y) / 2)) != terminal) continue;
            var (a, b) = (r.Hier(wa), r.Hier(wb));
            if (Math.Abs(a.Y - b.Y) > 300) continue;
            int hier = a.Y - weg;
            if (hier >= von && hier <= bis && liste.IndexOf(hier) < 0) liste.Add(hier);
        }
        foreach (int y in new[] { von, bis }) if (liste.IndexOf(y) < 0) liste.Add(y);
        return liste;
    }
}
