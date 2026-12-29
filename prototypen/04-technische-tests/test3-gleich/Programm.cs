using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Portsim.Test2;

namespace Portsim.Test3;

static class Programm
{
    const int Fahrzeuge = 2000, Groesse = 2; const ulong Start = 1; const long Minute = 60_000;

    static int Main(string[] a)
    {
        Console.OutputEncoding = Encoding.UTF8;
        string Wert(string name, string sonst) => a.FirstOrDefault(x => x.StartsWith("--" + name + "="))?.Split('=', 2)[1] ?? sonst;
        switch (a.Length > 0 ? a[0] : "")
        {
            case "kommazahlen": return Kommazahlen();
            case "gegenprobe": return Gegenprobe();
            case "laeufe": return Laeufe(int.Parse(Wert("tage", "30")), Wert("art", "AB"), Wert("ausgabe", "ergebnis"), int.Parse(Wert("faeden", Math.Max(1, Math.Min(6, Environment.ProcessorCount)).ToString())));
            case "vergleich": return Vergleich(a.Skip(1).ToArray());
            default: Console.WriteLine("Aufruf: kommazahlen | gegenprobe | laeufe [--tage=30] [--ausgabe=Ordner] | vergleich Ordner Ordner ..."); return 1;
        }
    }

    static int Kommazahlen()
    {
        var f = Waechter.Suche(typeof(Verkehr).Assembly);
        foreach (var x in f) Console.WriteLine($"Simulation : error PORTSIM01: {x}");
        if (f.Count == 0) Console.WriteLine("Simulation geprüft: keine Kommazahlen, kein fremder Zufall, keine Uhr");
        return f.Count == 0 ? 0 : 1;
    }

    static Verkehr Neu(char art, ulong start) { var n = Netz.Hafen(Groesse); return art == 'A' ? new RechnungA(n, Fahrzeuge, start) : new RechnungB(n, Fahrzeuge, start); }
    static ulong Summe(Verkehr w) { var p = new Pruefsumme(); w.Zustand(p); return p.Summe; }
    static ulong NetzSumme()
    {
        var n = Netz.Hafen(Groesse); var p = new Pruefsumme();
        p.Feld(n.Weg); p.Feld(n.KVon); p.Feld(n.KNach); p.Feld(n.KLaenge); p.Feld(n.KPhase); p.Feld(n.KWinkelAb); p.Feld(n.KWinkelAn); foreach (var x in n.Nah) p.Feld(x);
        return p.Summe;
    }

    /// Ein Lauf wie im Spiel: 60 Bilder pro Sekunde, je Bild rückt die Uhr um den Faktor vor. Nur die Bündelung unterscheidet sich.
    static ulong[] Lauf(char art, string was, int minuten, Action<string> melde)
    {
        var w = Neu(art, Start); var s = new ulong[minuten]; long t = 0, bild = 0; int m = 0;
        int faktor = was switch { "Faktor 1" => 1, "Faktor 5" => 5, "Faktor 15" => 15, _ => 30 };
        bool ruckelt = was == "Ruckelnd", laden = was == "Speichern und laden"; var z = new Zufall(77);
        long speichernUm = minuten * Minute / 3 + 12_345; int geladen = 0;
        while (m < minuten)
        {
            bild++;
            // ruckelnd: Bilder von 1 bis 400 ms bei wechselndem Faktor, dazu liest das Bild zwischendurch alle Positionen
            long neu = ruckelt ? t + z.Zwischen(1, 400) * (z.Bis(3) switch { 0 => 1, 1 => 5, _ => 30 }) : bild * faktor * 1000 / 60;
            if (laden && geladen < 2 && neu >= speichernUm * (geladen + 1))
            {
                w.Rechne(speichernUm * (geladen + 1)); var datei = Path.GetTempFileName();
                using (var f = File.Create(datei)) w.Zustand(new Schreiber(f));
                long groesse = new FileInfo(datei).Length;
                var frisch = Neu(art, 999);                         // absichtlich mit anderem Startwert angelegt
                using (var f = File.OpenRead(datei)) { frisch.Zustand(new Leser(f)); if (f.Position != f.Length) throw new Exception("Spielstand nicht ganz gelesen"); }
                File.Delete(datei);
                string rest = Unterschied(w, frisch); if (rest != null) throw new Exception("Nicht im Spielstand: " + rest);
                w = frisch; geladen++; melde($"{art} {was}: Spielstand mit {groesse / 1024} KB geladen");
            }
            while (m < minuten && (m + 1) * Minute <= neu) { w.Rechne(++m * Minute); s[m - 1] = Summe(w); }
            if (m == minuten) break;
            w.Rechne(neu); t = neu;
            if (ruckelt && bild % 50 == 0) for (int f = 0; f < w.Anzahl; f++) w.Position(f);
        }
        melde($"{art} {was}: fertig, {w.Fahrten} Fahrten, {w.Ringe.Count} Ringe, Prüfsumme am Ende {s[^1]:x16}");
        return s;
    }

    /// Vergleicht alle Felder zweier Stände, auch solche, die jemand beim Speichern vergessen hat
    static readonly HashSet<string> Ablage = new() { "_vorVon", "_vorNach", "_gibVon", "_besucht", "_stapel", "_stempel", "_h", "Ringe", "_offen", "N" };
    static string Unterschied(Verkehr a, Verkehr b)
    {
        for (var t = a.GetType(); t != typeof(object); t = t.BaseType)
            foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            {
                if (Ablage.Contains(f.Name)) continue;
                object x = f.GetValue(a), y = f.GetValue(b);
                bool gleich = x is Array p && y is Array q ? p.Length == q.Length && p.Cast<object>().SequenceEqual(q.Cast<object>()) : Equals(x, y);
                if (!gleich) return f.Name;
            }
        return Summe(a) == Summe(b) ? null : "Ringe oder Ereignisse";
    }

    static readonly string[] Arten = { "Faktor 1", "Faktor 5", "Faktor 15", "Faktor 30", "Ruckelnd", "Speichern und laden" };

    static int Laeufe(int tage, string arten, string ordner, int faeden)
    {
        int minuten = tage * 1440; Directory.CreateDirectory(ordner); bool gut = true; var uhr = System.Diagnostics.Stopwatch.StartNew();
        ulong netz = NetzSumme(); var alle = new Dictionary<string, ulong[]>(); var schloss = new object();
        Console.WriteLine($"{RuntimeInformation.OSDescription}, {RuntimeInformation.ProcessArchitecture}, .NET {Environment.Version}, Netz {netz:x16}");
        var auftraege = arten.SelectMany(x => Arten.Select(y => (art: x, was: y))).ToList();
        Parallel.ForEach(System.Collections.Concurrent.Partitioner.Create(auftraege, System.Collections.Concurrent.EnumerablePartitionerOptions.NoBuffering), new ParallelOptions { MaxDegreeOfParallelism = faeden }, l =>
        {
            var s = Lauf(l.art, l.was, minuten, x => { lock (schloss) Console.WriteLine($"[{uhr.Elapsed.TotalSeconds,5:0} s] {x}"); });
            lock (schloss) alle[l.art + " " + l.was] = s;
        });
        foreach (char art in arten)
        {
            var soll = alle[art + " Faktor 1"];
            foreach (var was in Arten.Skip(1))
            {
                int k = Erste(soll, alle[art + " " + was]); gut &= k < 0;
                Console.WriteLine($"{art} {was,-20} gegen Faktor 1: {(k < 0 ? $"alle {minuten} Spielminuten gleich" : $"ABWEICHUNG ab Spielminute {k + 1}")}");
            }
            var b = new StringBuilder($"netz {netz:x16}\n"); for (int i = 0; i < minuten; i++) b.Append(i + 1).Append(' ').Append(soll[i].ToString("x16")).Append('\n');
            byte[] roh = Encoding.ASCII.GetBytes(b.ToString()); File.WriteAllBytes(Path.Combine(ordner, $"pruefsummen-{art}.txt"), roh);
            Console.WriteLine($"{art} Fingerabdruck über alle Prüfsummen: {Convert.ToHexString(SHA256.HashData(roh))[..32].ToLowerInvariant()}");
        }
        Console.WriteLine(gut ? "ALLES GLEICH" : "NICHT GLEICH"); return gut ? 0 : 1;
    }
    static int Erste(ulong[] a, ulong[] b) { for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return i; return -1; }

    /// Vergleicht die Prüfsummen verschiedener Rechner Zeile für Zeile
    static int Vergleich(string[] ordner)
    {
        if (ordner.Length < 2) { Console.WriteLine("Mindestens zwei Ordner angeben"); return 1; }
        bool gut = true;
        foreach (char art in "AB")
        {
            var soll = File.ReadAllLines(Path.Combine(ordner[0], $"pruefsummen-{art}.txt"));
            foreach (var o in ordner.Skip(1))
            {
                var ist = File.ReadAllLines(Path.Combine(o, $"pruefsummen-{art}.txt")); int k = 0; while (k < soll.Length && k < ist.Length && soll[k] == ist[k]) k++;
                bool gleich = k == soll.Length && k == ist.Length; gut &= gleich;
                Console.WriteLine($"{art} {Path.GetFileName(ordner[0])} gegen {Path.GetFileName(o)}: {(gleich ? $"Netz und alle {k - 1} Spielminuten gleich" : k == 0 ? "ABWEICHUNG schon im Netz" : $"ABWEICHUNG ab Spielminute {k}")}");
            }
        }
        Console.WriteLine(gut ? "ALLES GLEICH" : "NICHT GLEICH"); return gut ? 0 : 1;
    }

    /// Merkt der Test überhaupt etwas? Jede dieser Störungen muss auffallen.
    static int Gegenprobe()
    {
        bool gut = true;
        void Sag(string was, bool bemerkt) { gut &= bemerkt; Console.WriteLine($"{was}: {(bemerkt ? "bemerkt" : "NICHT BEMERKT")}"); }
        const int stunde = 60;
        foreach (char art in "AB")
        {
            var soll = new ulong[4 * stunde]; var w = Neu(art, Start); for (int m = 0; m < soll.Length; m++) { w.Rechne((m + 1) * Minute); soll[m] = Summe(w); }
            ulong[] Mit(Func<Verkehr, Verkehr> stoerung, ulong start = Start)
            {
                var s = new ulong[soll.Length]; var v = Neu(art, start);
                try { for (int m = 0; m < s.Length; m++) { v.Rechne((m + 1) * Minute); if (m == stunde) v = stoerung(v); s[m] = Summe(v); } }
                catch (Exception e) when (e is IndexOutOfRangeException or NullReferenceException || e.Message.StartsWith("Kreuzung")) { }   // abgestürzt: ab hier 0, zählt als Abweichung
                return s;
            }
            Sag($"{art} ohne Störung bleibt gleich", Erste(soll, Mit(v => v)) < 0);
            Sag($"{art} anderer Startwert", Erste(soll, Mit(v => v, 2)) == 0);
            string feld = art == 'A' ? "_pos" : "_ein";
            Sag($"{art} ein Fahrzeug um 1 mm oder 1 ms verschoben", Erste(soll, Mit(v => { var f = (Array)Feld(v, feld).GetValue(v); f.SetValue(f is int[] ? (object)((int)f.GetValue(5) + 1) : (long)f.GetValue(5) + 1, 5); return v; })) == stunde);
            Sag($"{art} ein Würfel weitergedreht", Erste(soll, Mit(v => { v.Wuerfel[7].Roh(); return v; })) == stunde);
            // Spielstand, in dem ein Feld fehlt: nach dem Laden steht dort noch der Wert des neu angelegten Hafens
            foreach (string fehlt in art == 'A' ? new[] { "_v", "Wuerfel", "_wart" } : new[] { "_abZeit", "Wuerfel", "_kommt" })
                Sag($"{art} Feld {fehlt} beim Speichern vergessen", Erste(soll, Mit(v =>
                {
                    var neu = Neu(art, 999); var alt = ((Array)Feld(neu, fehlt).GetValue(neu)).Clone();
                    var m = new MemoryStream(); v.Zustand(new Schreiber(m)); m.Position = 0; neu.Zustand(new Leser(m));
                    Array.Copy((Array)alt, (Array)Feld(neu, fehlt).GetValue(neu), ((Array)alt).Length); return neu;
                })) >= 0);
        }
        Sag("Kommazahl im Prüfprogramm selbst (Wächter findet sie)", Waechter.Suche(typeof(Koeder).Assembly).Any(x => x.StartsWith("Koeder.")));
        Console.WriteLine(gut ? "GEGENPROBE BESTANDEN" : "GEGENPROBE GESCHEITERT"); return gut ? 0 : 1;
    }
    static FieldInfo Feld(object o, string name)
    {
        for (var t = o.GetType(); t != null; t = t.BaseType) { var f = t.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly); if (f != null) return f; }
        throw new Exception("Feld fehlt: " + name);
    }
    static class Koeder { public static int Halb(int x) => (int)Math.Round(x * 0.5f); }
}
