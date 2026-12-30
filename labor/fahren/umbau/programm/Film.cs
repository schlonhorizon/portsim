using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Portsim.Umbauversuch.Programm;

/// <summary>Zeichnet einen Ausschnitt mit Umbauten auf und legt ihn als eine einzelne HTML-Datei zum Ansehen ab.</summary>
internal static class Film
{
    private sealed class Spur { public int Ab; public required Fahrzeug F; public List<short> Daten = []; }
    private sealed class Bau { public required Bauwerk W; public int Ab, Steht, Raeumt = int.MaxValue, Weg = int.MaxValue; }

    public static void Drehe(Auftrag a, int abMinute, int minuten, string datei)
    {
        var b = new Betrieb(a);
        var w = b.Welt;
        while (w.Takt < abMinute * 120L) b.Schritt();
        var spuren = new Dictionary<Fahrzeug, Spur>();
        var bauten = w.Flaeche.Werke.Select(x => new Bau { W = x }).ToList();
        var umbauten = new List<(int Ab, int Bis, string Was)>();
        int takte = minuten * 120, je = w.Flaeche.Breite > 600_000 ? 40 : 20;
        Baustelle? vorher = null;
        for (int t = 0; t < takte; t++)
        {
            b.Schritt();
            var jetzt = w.Baustelle;
            if (vorher != null && vorher != jetzt)
            {
                umbauten[^1] = umbauten[^1] with { Bis = t };
                foreach (var x in bauten) { if (x.W == vorher.Umbau.Dazu) x.Steht = Math.Min(x.Steht, t); if (x.W == vorher.Umbau.Weg) x.Weg = t; }
            }
            if (jetzt != null && jetzt != vorher)
            {
                umbauten.Add((t, takte, jetzt.Umbau.ToString()));
                if (jetzt.Umbau.Dazu is { } neu) bauten.Add(new Bau { W = neu, Ab = t, Steht = int.MaxValue });
                foreach (var x in bauten) if (x.W == jetzt.Umbau.Weg) x.Raeumt = t;
            }
            if (jetzt is { Steht: true }) foreach (var x in bauten) if (x.W == jetzt.Umbau.Dazu) x.Steht = Math.Min(x.Steht, t);
            vorher = jetzt;
            foreach (var f in w.Fahrzeuge)
            {
                if (!spuren.TryGetValue(f, out var s)) spuren[f] = s = new Spur { Ab = t, F = f };
                bool voll = f.Voll || f.Art.Nummer == Fahrzeugart.Lkw && f.NochFahrten % 2 == 1 && f.Phase != Phase.WillHinaus;
                s.Daten.Add((short)(f.Lage.X / je));
                s.Daten.Add((short)(f.Lage.Y / je));
                s.Daten.Add(unchecked((short)f.Lage.Richtung));
                s.Daten.Add(unchecked((short)f.Lage.Hinten));
                s.Daten.Add((short)((f.Tempo + 99) / 100 * 16 + (voll ? 1 : 0)));
            }
        }
        string M(int mm) => (mm / 1000.0).ToString("0.##");
        int Z(int t) => Math.Min(t, 1_000_000);
        string K(Rechteck h, Bau x, string? was = null) => $"[{M(h.X)},{M(h.Y)},{h.Winkel & 65535},{M(h.HalbLang)},{M(h.HalbBreit)},\"{was ?? h.Was}\",[{x.Ab},{Z(x.Steht)},{Z(x.Raeumt)},{Z(x.Weg)}]]";
        var j = new StringBuilder("{");
        j.Append($"\"titel\":\"Umbau im Betrieb, Fläche {a.Flaeche}, {a.Fahrzeuge} Fahrzeuge\",\"je\":{je / 1000.0},");
        j.Append($"\"breite\":{M(w.Flaeche.Breite)},\"hoehe\":{M(w.Flaeche.Hoehe)},\"takte\":{takte},");
        j.Append("\"flaechen\":[" + string.Join(',', bauten.SelectMany(x => x.W.Umrisse.Where(h => h.Was is "Lager" or "Parkplatz").Select(h => K(h, x))).Concat(bauten.SelectMany(x => x.W.Fest.Select(h => K(h, x))))) + "],");
        j.Append("\"plaetze\":[" + string.Join(',', bauten.SelectMany(x => x.W.Plaetze.Where(p => p.Art != Platzart.Ausfahrt).Select(p => (h: p.Umriss(), x))).Select(q => $"[{M(q.h.X)},{M(q.h.Y)},{q.h.Winkel & 65535},{M(q.h.HalbLang)},{M(q.h.HalbBreit)},{Z(q.x.Steht)},{Z(q.x.Weg)}]")) + "],");
        j.Append("\"umbauten\":[" + string.Join(',', umbauten.Select(u => $"[{u.Ab},{u.Bis},\"{u.Was}\"]")) + "],");
        j.Append("\"arten\":[" + string.Join(',', Fahrzeugart.Alle.Select(x => "[" + string.Join(',', x.Teile.Select(t => $"[{(t.Anhaenger ? 1 : 0)},{M(t.Vorn)},{M(t.Hinten)},{M(t.Halb)}]")) + "]")) + "],");
        j.Append("\"fahrzeuge\":[" + string.Join(',', spuren.Values.Select(s =>
        {
            var d = new byte[s.Daten.Count * 2];
            Buffer.BlockCopy(s.Daten.ToArray(), 0, d, 0, d.Length);
            return $"{{\"nr\":{s.F.Nummer},\"art\":{s.F.Art.Nummer},\"ab\":{s.Ab},\"d\":\"{Convert.ToBase64String(d)}\"}}";
        })) + "]}");
        File.WriteAllText(datei, File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "vorlage.html")).Replace("/*DATEN*/null", j.ToString()));
        Console.WriteLine($"{datei}: {new FileInfo(datei).Length / 1000} KB, {umbauten.Count} Umbauten: {string.Join(", ", umbauten.Select(u => $"{u.Ab / 120}:{u.Ab / 2 % 60:00} {u.Was}"))}");
    }
}
