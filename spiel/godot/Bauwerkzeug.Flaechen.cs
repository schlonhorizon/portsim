using System;
using System.Collections.Generic;
using System.Linq;
using Portsim.Simulation;

namespace Portsim.Bild;

/// <summary>
/// Lager, Halden und Parkplätze zieht man als Rechteck auf. Im Terminal geht das überall, längs oder quer zum Kai. Der Fahrweg davor entsteht von selbst.
/// Fängt man an einer eigenen Straße an, liegt die Fläche neben ihr.
/// </summary>
public partial class Bauwerkzeug
{
    /// <summary>Eine Lage, wie sie gebaut würde, mit dem, was dabei steht. Mangel sagt, was danach nicht mehr zusammenhängt.</summary>
    private sealed record Entwurf(Lage Lage, string Masse, string Text, string Mangel = "")
    {
        internal int[] Zahlen => Lage.Zahlen;
    }

    private const int Vorn = Flaechen.Vorn, AnStrasseBis = 12_000;

    private Entwurf? _entwurf;                   // der Entwurf zur letzten Antwort
    /// <summary>Wohin die Vorderseite fest zeigen soll, -1 heißt: Das Spiel sucht aus, was passt.</summary>
    private int _drehung = -1;

    /// <summary>Dreht die Vorderseite um ein Viertel weiter.</summary>
    public void Drehe()
    {
        if (Gewaehlt == null || !Flaechen.Ist(Gewaehlt.Art)) return;
        int jetzt = _drehung >= 0 ? _drehung : Math.Max(0, _entwurf?.Lage.Drehung ?? 0);
        _drehung = jetzt switch { 0 => 3, 3 => 1, 1 => 2, _ => 0 };
        _gefragt = null;
    }

    /// <summary>Der erste Punkt rastet an einer eigenen Straße ein, sonst in der Flucht von dem, was schon im Terminal steht.</summary>
    private void Anfang(Hafenplan plan, (int X, int Y) m, bool frei)
    {
        if (!frei && Naechste(m, AnStrasseBis) is { } s)
        {
            var l = new Linie([s.A, s.B]);
            int stelle = Math.Clamp(Runde(l.Fuss(m.X, m.Y).Stelle, 1_000), Kreuzung, l.Laenge - Kreuzung);
            (_zeiger, _fang) = (l.Ort(stelle), ("An der Straße", true));
            return;
        }
        int t = plan.TerminalBei(m);
        if (t < 0) { _fang = ("Diese Fläche gehört in ein Terminal", false); return; }
        var r = plan.Richtung(t);
        var (x, y) = r.Hier(m);
        (x, y) = (Runde(x, haupt.Raster ? 5_000 : 1_000), Runde(y, haupt.Raster ? 5_000 : 1_000));
        _zeiger = r.Welt(x, y);
        if (frei) return;
        int nahX = 2 * Reichweite, nahY = nahX;
        var (altX, altY) = r.Hier(m);
        string text = "";
        (int X, int Y)? vonX = null, vonY = null;
        foreach (var (senkrecht, wert, wo, name) in Fluchten(plan, t, r))
        {
            int weit = Math.Abs((senkrecht ? altX : altY) - wert);
            if (weit >= (senkrecht ? nahX : nahY) || Weit(wo, m) > 400_000) continue;
            if (senkrecht) (nahX, x, vonX) = (weit, wert, wo); else (nahY, y, vonY) = (weit, wert, wo);
            text = name;
        }
        if (text.Length == 0) return;
        (_zeiger, _fang) = (r.Welt(x, y), (text, true));
        foreach (var wo in new[] { vonX, vonY }) if (wo is { } o && Weit(o, _zeiger) > 2_000) _hilfen.Add((o, _zeiger));
    }

    /// <summary>Linien, an denen eine neue Fläche gut liegt: Ränder der vorhandenen, neben jedem Fahrweg und hinter den Kranen.</summary>
    private static IEnumerable<(bool Senkrecht, int Wert, (int X, int Y) Wo, string Text)> Fluchten(Hafenplan plan, int t, Achse r)
    {
        foreach (var k in plan.Koerper)
        {
            if (k.Art is not (Werkart.Containerlager or Werkart.Halde or Werkart.Parkplatz) || plan.TerminalBei(k.Ecken[0]) != t) continue;
            var ecken = k.Ecken.Select(r.Hier).ToArray();
            if (Math.Abs(ecken[0].Y - ecken[1].Y) > 300 && Math.Abs(ecken[0].X - ecken[1].X) > 300) continue;
            string name = plan.Werke.First(w => w.Nr == k.Werk).Name;
            for (int i = 0; i < ecken.Length; i++)
            {
                yield return (true, ecken[i].X, k.Ecken[i], $"In einer Flucht mit {name}");
                yield return (false, ecken[i].Y, k.Ecken[i], $"In einer Flucht mit {name}");
            }
        }
        foreach (var s in plan.Netz.Strassen)
        {
            if (s.Fahrweg == 0 || s.Werk != plan.Terminals[t].Werk) continue;
            (int X, int Y) wa = (plan.Netz.Knoten[s.Von].X, plan.Netz.Knoten[s.Von].Y), wb = (plan.Netz.Knoten[s.Nach].X, plan.Netz.Knoten[s.Nach].Y);
            var (a, b) = (r.Hier(wa), r.Hier(wb));
            bool senkrecht = Math.Abs(a.X - b.X) < 300;
            if (!senkrecht && Math.Abs(a.Y - b.Y) >= 300) continue;
            foreach (int neben in new[] { -Vorn, Vorn }) yield return (senkrecht, (senkrecht ? a.X : a.Y) + neben, wa, "Am Fahrweg");
        }
        foreach (var k in plan.Kais)
            if (k.Achse.Parallel(r)) yield return (false, r.Hier(k.Achse.Ab(k.Von, 0, Hafenplan.Kranstreifen)).Y, k.Achse.Ab(k.Von, 0, Hafenplan.Kranstreifen), "Direkt hinter den Kranen");
    }

    /// <summary>Alle Lagen, die zu dieser Mausbewegung passen, die beste zuerst.</summary>
    private List<Lage> Moeglich()
    {
        if (_punkte.Count == 0 || haupt.Bodenstelle(_maus) is not { } maus) return [];
        var art = Gewaehlt!.Art;
        var p = _punkte[0];
        if (_strasse is not { } s) return Flaechen.Lagen(haupt.Welt.Hafen!.Plan, art, p, maus, Lagen, _drehung);
        // An der Straße: Die Maus bestimmt Länge, Tiefe und Seite
        var r = Achse.Von(s.A, s.B);
        int lang = (int)Weit(s.A, s.B), von = r.Hier((long)p.X - s.A.X, (long)p.Y - s.A.Y).X;
        var (bis, quer) = r.Hier((long)maus.X - s.A.X, (long)maus.Y - s.A.Y);
        int seite = quer >= 0 ? 1 : -1, hin = bis >= von ? 1 : -1, platz = hin > 0 ? lang - Kreuzung - von : von - Kreuzung;
        var (weit, tief, _, zahlen) = Flaechen.Runde(art, Math.Min(platz, Math.Abs(bis - von)), Math.Abs(quer) - Vorn, Lagen);
        (int X, int Y) a = r.Ab(s.A, Math.Min(von, von + hin * weit), 0), b = r.Ab(a, weit, 0);
        return [new([.. Flach(a, b), seite, .. zahlen], [r.Ab(a, 0, seite * Vorn), r.Ab(b, 0, seite * Vorn), r.Ab(b, 0, seite * (Vorn + tief)), r.Ab(a, 0, seite * (Vorn + tief))], -1, 0)];
    }

    /// <summary>Größe und Inhalt einer Lage in Worten.</summary>
    private Entwurf Beschreibe(Lage l, string mangel = "")
    {
        int laenge = (int)Math.Round(Weit(l.Rahmen[0], l.Rahmen[1]) / 100.0) * 100, tiefe = (int)Math.Round(Weit(l.Rahmen[1], l.Rahmen[2]) / 100.0) * 100;
        int[] z = l.Zahlen[5..];
        var v = haupt.Welt.Hafen!.Vorgaben;
        string text = Gewaehlt!.Art switch
        {
            Werkart.Containerlager => $"{z[1]} Reihen, Platz für {Hafenplan.Buchten(laenge + 50, z[1]) * z[1] * z[0]} Container. Ein Schiff bringt {v.ContainerVon} bis {v.ContainerBis}.",
            Werkart.Halde => $"Der Kies liegt auf {Auskunft.Meter(laenge)} × {Auskunft.Meter(z[0])}. Davor fahren Kipper und Radlader.",
            _ => z[0] * z[1] == 1 ? "1 Stellplatz" : z[1] == 1 ? $"{z[0]} Stellplätze" : $"{z[0] * z[1]} Stellplätze in {z[1]} Reihen",
        };
        return new(l, $"{Auskunft.Meter(laenge)} × {Auskunft.Meter(tiefe)}", text, mangel);
    }

    /// <summary>Was gegen jede einzelne Lage spricht. Für den Selbsttest.</summary>
    public string Gruende() => string.Join("; ", Moeglich().Select(l => $"{l.Drehung}/{l.Stufe} {Beschreibe(l).Masse}: {haupt.Welt.Probiere(Gewaehlt!.Art, l.Zahlen).Grund}"));

    // ---------------------------------------------------------- Schiffe am Kai

    /// <summary>Umrisse der Schiffe, die an einer geraden Kante nebeneinander Platz haben, vom Anfang des Ziehens an gezählt.</summary>
    /// <param name="a">Hier fängt das erste Schiff an.</param>
    /// <param name="r">Richtung der Kante. Das Wasser liegt auf der Seite, in die „hinaus“ zeigt.</param>
    /// <returns>Dazu als letztes das nächste Schiff, für das der Platz noch nicht reicht.</returns>
    private (List<(int X, int Y)[]> Passen, (int X, int Y)[] Naechstes, int Fehlt) Schiffe((int X, int Y) a, (int X, int Y) b, int hinaus)
    {
        var v = haupt.Welt.Hafen!.Vorgaben;
        var r = Achse.Von(a, b);
        int lang = (int)Weit(a, b), schritt = v.SchiffLaenge + Hafen.Liegeabstand, zahl = (lang + 500 + Hafen.Liegeabstand) / schritt;
        (int X, int Y)[] Umriss(int n)
        {
            int von = n * schritt, bis = von + v.SchiffLaenge, innen = Hafenplan.LiegeplatzVomKai - v.SchiffBreite / 2, aussen = innen + v.SchiffBreite, bug = v.SchiffBreite;
            return [r.Ab(a, von, hinaus * innen), r.Ab(a, bis - bug, hinaus * innen), r.Ab(a, bis, hinaus * (innen + aussen) / 2), r.Ab(a, bis - bug, hinaus * aussen), r.Ab(a, von, hinaus * aussen)];
        }
        var liste = new List<(int X, int Y)[]>();
        for (int i = 0; i < Math.Min(zahl, 30); i++) liste.Add(Umriss(i));
        return (liste, Umriss(zahl), zahl * schritt + v.SchiffLaenge - lang);
    }

    /// <summary>Was die Kaimauer kann, die gerade gezogen wird.</summary>
    private (List<(int X, int Y)[]> Schiffe, (int X, int Y)[]? Naechstes, string Text) Kaivorschau(int[]? zahlen)
    {
        var alle = new List<(int X, int Y)[]>();
        if (zahlen == null) return (alle, null, "");
        var ecken = new List<(int X, int Y)>();
        for (int i = 0; i + 1 < zahlen.Length; i += 2) ecken.Add((zahlen[i], zahlen[i + 1]));
        // Das Wasser liegt rechts der gebauten Richtung. Gezogen wird vielleicht andersherum
        bool umgekehrt = ecken[0] != _punkte[0];
        if (umgekehrt) ecken.Reverse();
        int hinaus = umgekehrt ? 1 : -1, fehlt = 0;
        (int X, int Y)[]? naechstes = null;
        for (int i = 0; i + 1 < ecken.Count; i++)
        {
            var (passen, danach, rest) = Schiffe(ecken[i], ecken[i + 1], hinaus);
            alle.AddRange(passen);
            if (i + 2 == ecken.Count) (naechstes, fehlt) = (danach, rest);
        }
        string mehr = $"es fehlen {Math.Max(1, (fehlt + 999) / 1000)} m";
        return (alle, naechstes, alle.Count == 0 ? $"Noch zu kurz für ein Schiff, {mehr}" : $"{(alle.Count == 1 ? "Platz für 1 Schiff" : $"Platz für {alle.Count} Schiffe")}. Bis zum nächsten: {mehr}");
    }

    /// <summary>Was das Bauwerk bringt, das gerade unter dem Zeiger entsteht. Steht mit am Zeiger, bevor jemand klickt.</summary>
    private static string Folge(Vorschau v)
    {
        if (v.Plan is not { } plan) return "";
        var w = plan.Werke.FirstOrDefault(w => w.Nr == v.Nr);
        switch (w?.Art)
        {
            case Werkart.Kaimauer:
                for (int i = 0; i < plan.Kais.Length; i++) if (plan.Kais[i].Werk == w.Nr && plan.OhneAnlauf[i]) return "Hierher kommt kein Schiff. Es braucht davor und daneben tiefes Wasser zum Eindrehen, auch am Rand der Karte.";
                return "";
            case Werkart.Kran:
                var k = plan.Krane.First(k => k.Werk == w.Nr);
                if (k.Kante < 0) return $"Hier kann kein Schiff anlegen. Dafür braucht der Kai {plan.Vorgaben.SchiffLaenge / 1000} m gerade Kante.";
                int schon = plan.Krane.Count(a => a.Bahn == k.Bahn), viele = plan.AmSchiff(k.Bahn, k.Ware);
                string schiff = viele switch
                {
                    0 => "Noch fehlt der Fahrweg hinter ihm. Er entsteht, sobald dort 40 m frei sind.",
                    1 => "An einem Schiff hat hier 1 Kran Platz zum Arbeiten.",
                    _ => $"An einem Schiff arbeiten hier bis zu {viele} Krane zugleich.",
                };
                return $"Kran {schon} von höchstens {plan.Kranzahl(k.Bahn)} an diesem Kai\n{schiff}";
            case Werkart.Terminal:
                int t = Array.FindIndex(plan.Terminals, t => t.Werk == w.Nr);
                if (!plan.Bahnen.Any(b => b.Terminal == t)) return "";
                int fehlt = Flaechen.FehltFuerLager(plan, t);
                return fehlt == 0 ? "Hinter den Kranen ist Platz für ein Containerlager" : $"Für ein Containerlager fehlen noch {fehlt} m Tiefe";
            case Werkart.Halde:
                int h = Array.FindIndex(plan.Halden, h => h.Werk == w.Nr);
                return plan.Staende.Any(s => s.Halde == h) ? "Ein Greiferkran am Kai reicht bis hierher" : $"Zu weit weg: Ein Greiferkran reicht nur {(Hafenplan.KranVomKai + Hafenplan.Greifweite) / 1000} m vom Kai ins Land";
            case Werkart.Strasse: return Flaechen.Strassenende(plan, w.Nr);
            default: return "";
        }
    }
}
