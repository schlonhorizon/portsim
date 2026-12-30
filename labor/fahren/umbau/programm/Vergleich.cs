extern alias alt;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AltFlaeche = alt::Portsim.Fahrversuch.Flaeche;

namespace Portsim.Umbauversuch.Programm;

/// <summary>Sind die zusammengesetzten Wege länger oder unruhiger als die einzeln gesuchten? Verglichen wird jedes Paar von Plätzen, das im Betrieb vorkommt.</summary>
internal static class Vergleich
{
    /// <param name="datei">Vorgerechnete Wege aus Auftrag B, sonst Verfahren 2.</param>
    public static void Miss(string name, string? datei)
    {
        var l = new Mehrkern(Mehrkern.Ueblich);
        var f = Grundriss.Baue(name, new Nummern(), l);
        var n = Netz.Baue(f, l).Bessere(l);
        var b = datei != null ? AusB(name, datei) : null;
        Netz? n2 = null;
        if (b == null) n2 = Netz.Baue(f.AlsEinzeln(l), l);
        var bauer = new Wegbauer(f.Spalten * f.Zeilen);
        var (mein, dein) = (new Mass(), new Mass());
        int nurMein = 0, nurDein = 0, viel = 0, paare = 0, versatz = 0;
        var je = new List<double>();
        var sorten = new SortedDictionary<string, (long, long, int, long, string)>();
        foreach (var x in f.Alle)
            foreach (var y in f.Alle)
            {
                if (!Netz.Gebraucht(x, y)) continue;
                var art = Fahrzeugart.Alle.First(a => x.Nimmt(a.Nummer) && y.Nimmt(a.Nummer));
                var r = n.Hole(x.Nummer, y.Nummer, 0);
                List<Stueck>? s = null;
                if (b != null) b.TryGetValue((art.Nummer, Stelle(x), Stelle(y)), out s);
                else s = n2!.Hole(x.Nummer, y.Nummer, 0) is { } q ? Stuecke(q) : null;
                if (r == null || s == null) { if (r != null) nurMein++; if (s != null) nurDein++; continue; }
                paare++;
                var m = Stuecke(r);
                int lm = b != null ? bauer.Baue(f, art, x, y, r).Laenge : m.Sum(t => t.Laenge), ld = s.Sum(t => t.Laenge);
                mein.Nimm(m, lm);
                foreach (var st in r.Strecken) versatz = Math.Max(versatz, Versatz(art, st));
                dein.Nimm(s, ld);
                je.Add(100.0 * lm / ld - 100);
                string sorte = $"{x.Art}>{y.Art}" + (x.Werk == y.Werk ? " im selben Bauwerk" : "");
                var (sm, sd, sn, sw, swas) = sorten.GetValueOrDefault(sorte);
                sorten[sorte] = (sm + lm, sd + ld, sn + 1, Math.Max(sw, lm - ld), lm - ld > sw ? $"{x.X / 1000}/{x.Y / 1000} > {y.X / 1000}/{y.Y / 1000} {lm / 1000} statt {ld / 1000} m" : swas);
                if (lm > ld * 1.1) viel++;
            }
        je.Sort();
        Console.WriteLine($"{name}, zusammengesetzt gegen {(b != null ? "Wege aus Auftrag B" : "einzeln gesucht")}: {paare} Paare, nur zusammengesetzt {nurMein}, nur einzeln {nurDein}");
        Console.WriteLine($"  Länge im Ganzen {100.0 * mein.Laenge / dein.Laenge - 100:+0.0;-0.0} %, je Paar Mitte {je[je.Count / 2]:+0.0;-0.0} %, 95 % {je[je.Count * 95 / 100]:+0.0;-0.0} %, über 10 % länger {100.0 * viel / paare:0.0} %");
        Console.WriteLine($"  zusammengesetzt: {mein}");
        Console.WriteLine($"  einzeln:         {dein}");
        Console.WriteLine($"  Größter Versatz am Ende eines Wegstücks {versatz} mm");
        foreach (var (s, (m, d, z, _, w)) in sorten.OrderByDescending(p => p.Value.Item1 - p.Value.Item2)) Console.WriteLine($"    {s} {z} Paare: {100.0 * m / d - 100:+0.0;-0.0} %, am schlimmsten {w}");
    }

    /// <summary>So weit endet ein abgefahrenes Wegstück neben seinem Ziel. Muss klein sein, sonst rückt das Fahrzeug am Ende sichtbar zurecht.</summary>
    private static int Versatz(Fahrzeugart a, Strecke s)
    {
        if (s.Stuecke.Length == 0) return 0;
        var (x, y, r, h) = (s.Von.X, s.Von.Y, s.Von.Richtung, s.Von.Hinten);
        foreach (var st in s.Stuecke)
        {
            int n = Math.Max(1, st.Laenge / 1000), l = 0, d = 0;
            for (int i = 1; i <= n; i++)
            {
                int ll = (int)((long)st.Laenge * i / n), dd = (int)((long)st.Drehung * i / n);
                (x, y, r, h) = Suche.Weiter(a, x, y, r, h, new Stueck(ll - l, dd - d, st.Zurueck));
                (l, d) = (ll, dd);
            }
        }
        long dx = x - s.Nach.X, dy = y - s.Nach.Y;
        return (int)Zahl.Wurzel(dx * dx + dy * dy);
    }

    private static List<Stueck> Stuecke(Route r)
    {
        var liste = new List<Stueck>();
        foreach (var s in r.Strecken) if (s.Rueckwaerts) for (int i = s.Stuecke.Length - 1; i >= 0; i--) liste.Add(s.Stuecke[i] with { Zurueck = true, Drehung = -s.Stuecke[i].Drehung }); else liste.AddRange(s.Stuecke);
        return liste;
    }

    private static (int, int, int) Stelle(Halteplatz p) => (p.X / 100, p.Y / 100, (int)p.Art);

    private static Dictionary<(int, (int, int, int), (int, int, int)), List<Stueck>?> AusB(string name, string datei)
    {
        var f = name == "eng" ? AltFlaeche.Eng() : AltFlaeche.Normal();
        var stelle = f.Plaetze.ToDictionary(p => p.Nummer, p => (p.X / 100, p.Y / 100, (int)Enum.Parse<Platzart>(p.Art.ToString())));
        int arten = alt::Portsim.Fahrversuch.Fahrzeugart.Anzahl, varianten = alt::Portsim.Fahrversuch.Wege.Varianten, plaetze = alt::Portsim.Fahrversuch.Menge.Groesse;
        var d = new Dictionary<(int, (int, int, int), (int, int, int)), List<Stueck>?>();
        using var b = new BinaryReader(new MemoryStream(File.ReadAllBytes(datei)));
        for (int n = b.ReadInt32(); n > 0; n--)
        {
            int s = b.ReadInt32(), wieviele = b.ReadUInt16();
            var st = new List<Stueck>();
            for (int i = 0; i < wieviele; i++) st.Add(new Stueck(b.ReadInt32(), b.ReadInt32(), b.ReadBoolean()));
            if (wieviele > 0) { b.ReadInt32(); for (int q = b.ReadUInt16(); q > 0; q--) b.ReadUInt16(); }
            int paar = s / varianten / arten, art = s / varianten % arten;
            if (s % varianten != 0) continue;
            string an = alt::Portsim.Fahrversuch.Fahrzeugart.Alle[art].Name;
            d[(Fahrzeugart.Alle.First(a => a.Name == an).Nummer, stelle[paar / plaetze], stelle[paar % plaetze])] = wieviele > 0 ? st : null;
        }
        return d;
    }

    /// <summary>Wie ruhig ein Weg ist. Ein Knick ist eine kleine, schnelle Lenkbewegung mitten in der Fahrt: unter 12 Grad auf unter 6 m.</summary>
    private sealed class Mass
    {
        public long Laenge, Wege, Knicke, Schlenker, Drehung, Kurven, Zurueck;

        public void Nimm(List<Stueck> roh, int laenge)
        {
            Wege++;
            Laenge += laenge;
            // Gleiche Einschläge zusammenfassen, winzige Geraden dazwischen zählen nicht
            var s = new List<(int L, int D, bool Z)>();
            foreach (var t in roh)
            {
                if (t.Laenge < 60) continue;
                if (s.Count > 0 && s[^1].Z == t.Zurueck && Math.Sign(s[^1].D) == Math.Sign(t.Drehung)) s[^1] = (s[^1].L + t.Laenge, s[^1].D + t.Drehung, t.Zurueck);
                else s.Add((t.Laenge, t.Drehung, t.Zurueck));
            }
            int letzte = 0;
            for (int i = 0; i < s.Count; i++)
            {
                if (s[i].Z) Zurueck += s[i].L;
                if (s[i].D == 0) continue;
                Kurven++;
                Drehung += Math.Abs(s[i].D);
                if (Math.Abs(s[i].D) < 12 * 65536 / 360 && s[i].L < 6000 && i > 0 && i < s.Count - 1) Knicke++;
                // Schlenker: gleich wieder in die andere Richtung
                if (letzte != 0 && Math.Sign(letzte) != Math.Sign(s[i].D) && Math.Min(Math.Abs(letzte), Math.Abs(s[i].D)) < 20 * 65536 / 360) Schlenker++;
                letzte = s[i].D;
            }
        }

        public override string ToString() => $"je Weg {Laenge / 1000.0 / Wege:0} m, {(double)Kurven / Wege:0.0} Kurven, {(double)Knicke / Wege:0.00} Knicke unter 12 Grad, {(double)Schlenker / Wege:0.00} Schlenker, gedreht {Drehung * 360.0 / 65536 / Wege:0} Grad, rückwärts {Zurueck / 1000.0 / Wege:0.0} m";
    }
}
