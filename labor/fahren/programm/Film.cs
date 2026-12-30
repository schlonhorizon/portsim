using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Portsim.Fahrversuch.Programm;

/// <summary>Zeichnet einen Ausschnitt eines Laufs auf und legt ihn als eine einzelne HTML-Datei zum Ansehen ab.</summary>
internal static class Film
{
    private sealed class Spur { public int Ab; public required Fahrzeug F; public List<short> Daten = []; }

    public static void Drehe(Auftrag a, int abMinute, int minuten, string datei)
    {
        var w = a.Baue();
        while (w.Takt < abMinute * 120L) w.Schritt();
        var spuren = new Dictionary<Fahrzeug, Spur>();
        int takte = minuten * 120;
        for (int t = 0; t < takte; t++)
        {
            w.Schritt();
            foreach (var f in w.Fahrzeuge)
            {
                if (!spuren.TryGetValue(f, out var s)) spuren[f] = s = new Spur { Ab = t, F = f };
                bool voll = f.Voll || f.Art.Nummer == Fahrzeugart.Lkw && f.NochFahrten % 2 == 1 && f.Phase != Phase.WillHinaus;
                s.Daten.Add((short)(f.Lage.X / 20));
                s.Daten.Add((short)(f.Lage.Y / 20));
                s.Daten.Add(unchecked((short)f.Lage.Richtung));
                s.Daten.Add(unchecked((short)f.Lage.Hinten));
                s.Daten.Add((short)((f.Tempo + 99) / 100 * 16 + (voll ? 1 : 0)));
            }
        }
        string M(int mm) => (mm / 1000.0).ToString("0.##");
        var j = new StringBuilder("{");
        j.Append($"\"titel\":\"{(a.Felder ? "Verfahren 1: Zeitfenster" : "Verfahren 2: Ausweichen")}, Fläche {a.Flaeche}, {a.Fahrzeuge} Fahrzeuge, ab Minute {abMinute}\",");
        j.Append($"\"breite\":{M(w.Flaeche.Breite)},\"hoehe\":{M(w.Flaeche.Hoehe)},\"takte\":{takte},");
        j.Append("\"flaechen\":[" + string.Join(',', w.Flaeche.Umrisse.Concat(w.Flaeche.Hindernisse).Select(h => $"[{M(h.X)},{M(h.Y)},{h.Winkel & 65535},{M(h.HalbLang)},{M(h.HalbBreit)},\"{h.Was}\"]")) + "],");
        j.Append("\"plaetze\":[" + string.Join(',', w.Flaeche.Plaetze.Where(p => p.Art != Platzart.Ausfahrt).Select(Flaeche.Umriss).Select(h => $"[{M(h.X)},{M(h.Y)},{h.Winkel & 65535},{M(h.HalbLang)},{M(h.HalbBreit)}]")) + "],");
        j.Append("\"arten\":[" + string.Join(',', Fahrzeugart.Alle.Select(x => "[" + string.Join(',', x.Teile.Select(t => $"[{(t.Anhaenger ? 1 : 0)},{M(t.Vorn)},{M(t.Hinten)},{M(t.Halb)}]")) + "]")) + "],");
        j.Append("\"fahrzeuge\":[" + string.Join(',', spuren.Values.Select(s =>
        {
            var b = new byte[s.Daten.Count * 2];
            Buffer.BlockCopy(s.Daten.ToArray(), 0, b, 0, b.Length);
            return $"{{\"nr\":{s.F.Nummer},\"art\":{s.F.Art.Nummer},\"ab\":{s.Ab},\"d\":\"{Convert.ToBase64String(b)}\"}}";
        })) + "]}");
        string vorlage = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "vorlage.html"));
        File.WriteAllText(datei, vorlage.Replace("/*DATEN*/null", j.ToString()));
        Console.WriteLine($"{datei}: {new FileInfo(datei).Length / 1000} KB");
    }
}
