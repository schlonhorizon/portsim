using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Portsim.Betrieb.Programm;

/// <summary>Liest Inhalte und Spielstände. Die Simulation selbst kennt keine Dateien.</summary>
internal static class Dateien
{
    private static readonly JsonSerializerOptions Form = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, IncludeFields = true };
    public static string Ordner => Path.Combine(AppContext.BaseDirectory, "inhalte");

    public static Inhalt Inhalt()
    {
        using var w = JsonDocument.Parse(File.ReadAllText(Path.Combine(Ordner, "werte.json")));
        using var g = JsonDocument.Parse(File.ReadAllText(Path.Combine(Ordner, "waren.json")));
        var werte = w.RootElement.GetProperty("werte");
        var alle = Enum.GetValues<Wert>().Select(x => werte.GetProperty(x.ToString()).GetProperty("wert").GetInt32()).ToArray();
        var waren = g.RootElement.GetProperty("waren").EnumerateArray().Select(x => new Ware(x.GetProperty("name").GetString()!, x.GetProperty("stück").GetBoolean(), x.GetProperty("strom").GetBoolean(), x.GetProperty("trocken").GetBoolean(), x.GetProperty("direktInLkw").GetBoolean())).ToArray();
        return new Inhalt(alle, waren);
    }

    public sealed record Stand(Start Start, int[] Werte, Ware[] Waren, List<Befehl> Befehle, long Takt, string Pruefsumme, string Satz);

    public static void Speichere(Spiel s, string datei, string satz = "")
    {
        var st = new Stand(s.Start, s.Inhalt.Werte, s.Inhalt.Waren, s.Protokoll, s.Hafen.Takt, s.Hafen.Summe().Alles.ToString("x16"), satz);
        File.WriteAllText(datei, JsonSerializer.Serialize(st, Form));
    }

    /// <summary>Spielt den Stand nach und prüft, ob genau dasselbe herauskommt.</summary>
    public static (Spiel Spiel, bool Gleich, Stand Stand) Lade(string datei)
    {
        var st = JsonSerializer.Deserialize<Stand>(File.ReadAllText(datei), Form)!;
        var s = Spiel.Lade(st.Start, new Inhalt(st.Werte, st.Waren), st.Befehle, st.Takt, new Einzeln(), new Sofort());
        return (s, s.Hafen.Summe().Alles.ToString("x16") == st.Pruefsumme, st);
    }

    public static string Text(object o) => JsonSerializer.Serialize(o, Form);
}
