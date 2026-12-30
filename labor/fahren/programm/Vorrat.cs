using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Portsim.Fahrversuch.Programm;

/// <summary>
/// Rechnet alle denkbaren Wege einer Fläche im Voraus auf mehreren Kernen und legt sie in eine Datei. Am Ergebnis eines Laufs ändert das nichts,
/// er spart sich nur die Suche.
/// </summary>
internal static class Vorrat
{
    private static string Datei(Flaeche f) => Path.Combine(Ordner(), $"wege-{f.Name}-{Kennung(f):x16}.bin");
    public static string Ordner()
    {
        var o = new DirectoryInfo(AppContext.BaseDirectory);
        while (o != null && !File.Exists(Path.Combine(o.FullName, "ERGEBNIS.md"))) o = o.Parent;
        return Directory.CreateDirectory(Path.Combine(o?.FullName ?? ".", "ausgabe")).FullName;
    }

    /// <summary>Ändert sich die Fläche, passt die alte Datei nicht mehr.</summary>
    private static ulong Kennung(Flaeche f)
    {
        var p = new Pruefsumme();
        foreach (var h in f.Hindernisse) { p.Wert(h.X); p.Wert(h.Y); p.Wert(h.Winkel); p.Wert(h.HalbLang); p.Wert(h.HalbBreit); }
        foreach (var q in f.Plaetze) { p.Wert((int)q.Art); p.Wert(q.X); p.Wert(q.Y); p.Wert(q.Winkel); }
        return p.Ergebnis;
    }

    public static void Rechne(string name)
    {
        var f = name == "eng" ? Flaeche.Eng() : Flaeche.Normal();
        var auftraege = new List<(int Art, int Von, int Nach, int V)>();
        foreach (var a in Fahrzeugart.Alle)
            foreach (var x in f.Plaetze.Where(p => p.Nimmt(a.Nummer) && p.Art != Platzart.Ausfahrt))
                foreach (var y in f.Plaetze.Where(p => p.Nimmt(a.Nummer) && p != x && p.Art != Platzart.Einfahrt && (p.Art != Platzart.Ausfahrt || a.Nummer != Fahrzeugart.Stapler)))
                {
                    // Was im Betrieb nie vorkommt
                    if (x.Art == Platzart.Stellplatz && y.Art == Platzart.Stellplatz) continue;
                    if (x.Art == Platzart.Staplerheim && y.Art == Platzart.Staplerheim) continue;
                    if (x.Art == Platzart.Kranschlange && y.Art == Platzart.Kranschlange) continue;
                    if (x.Art == Platzart.Kran && y.Art is Platzart.Kran or Platzart.Kranschlange) continue;
                    for (int v = 0; v < Wege.Varianten; v++) auftraege.Add((a.Nummer, x.Nummer, y.Nummer, v));
                }
        var fertig = new Route?[auftraege.Count];
        var uhr = Stopwatch.StartNew();
        // Nach Ziel geordnet, dann wird jede Schätzung nur einmal gerechnet
        var gruppen = Enumerable.Range(0, auftraege.Count).GroupBy(i => auftraege[i].Nach * Fahrzeugart.Anzahl + auftraege[i].Art).OrderByDescending(g => g.Count()).ToArray();
        long knoten = 0, millis = 0;
        Parallel.ForEach(gruppen, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 4) },
            () => new Wege(f), (g, _, w) =>
            {
                long t = Stopwatch.GetTimestamp();
                foreach (int i in g)
                {
                    var (art, von, nach, v) = auftraege[i];
                    fertig[i] = w.Rechne(Fahrzeugart.Alle[art], von, nach, v);
                }
                Interlocked.Add(ref millis, (long)Stopwatch.GetElapsedTime(t).TotalMilliseconds);
                return w;
            }, w => Interlocked.Add(ref knoten, w.Suche.Knoten));
        using (var b = new BinaryWriter(File.Create(Datei(f))))
        {
            b.Write(auftraege.Count);
            for (int i = 0; i < auftraege.Count; i++)
            {
                var (art, von, nach, v) = auftraege[i];
                b.Write(Wege.Schluessel(art, von, nach, v));
                var r = fertig[i];
                b.Write((ushort)(r?.Stuecke.Length ?? 0));
                if (r == null) continue;
                foreach (var s in r.Stuecke) { b.Write(s.Laenge); b.Write(s.Drehung); b.Write(s.Zurueck); }
                b.Write(r.Freifahrt);
                int zahl = Enumerable.Range(0, Menge.Groesse).Count(r.Beruehrt.Hat);
                b.Write((ushort)zahl);
                for (int q = 0; q < Menge.Groesse; q++) if (r.Beruehrt.Hat(q)) b.Write((ushort)q);
            }
        }
        Console.WriteLine($"{name}: {auftraege.Count} Wege, {fertig.Count(r => r == null)} gibt es nicht, {millis / 1000} s Rechenzeit auf einem Kern gerechnet ({millis / (double)auftraege.Count:0.0} ms je Weg), {uhr.Elapsed.TotalSeconds:0} s gewartet, Datei {new FileInfo(Datei(f)).Length / 1_000_000} MB");
    }

    public static Wege? Lies(Flaeche f)
    {
        if (!File.Exists(Datei(f))) return null;
        var w = new Wege(f);
        using var b = new BinaryReader(new MemoryStream(File.ReadAllBytes(Datei(f))));
        for (int n = b.ReadInt32(); n > 0; n--)
        {
            int schluessel = b.ReadInt32(), wieviele = b.ReadUInt16();
            if (wieviele == 0) { w.Lege(schluessel, null); continue; }
            var st = new Stueck[wieviele];
            for (int i = 0; i < wieviele; i++) st[i] = new Stueck(b.ReadInt32(), b.ReadInt32(), b.ReadBoolean());
            int frei = b.ReadInt32();
            var m = new Menge();
            for (int q = b.ReadUInt16(); q > 0; q--) m.Setze(b.ReadUInt16());
            w.Lege(schluessel, new Route { Schluessel = schluessel, Stuecke = st, Beruehrt = m, Freifahrt = frei });
        }
        // Stichprobe: Rechnet die Suche heute noch dasselbe wie damals?
        var probe = new Wege(f);
        var alle = w.Alle.OrderBy(r => r.Key).ToArray();
        for (int i = 1; i <= 40; i++)
        {
            var (s, r) = alle[(int)((long)alle.Length * i / 41)];
            int art = s / Wege.Varianten % Fahrzeugart.Anzahl, paar = s / Wege.Varianten / Fahrzeugart.Anzahl;
            var neu = probe.Rechne(Fahrzeugart.Alle[art], paar / Menge.Groesse, paar % Menge.Groesse, s % Wege.Varianten);
            if (neu == null != (r == null) || neu != null && !neu.Stuecke.SequenceEqual(r!.Stuecke)) throw new InvalidDataException("Die vorgerechneten Wege sind veraltet. Bitte neu vorrechnen.");
        }
        return w;
    }
}
