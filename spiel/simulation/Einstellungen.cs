using System.IO;
using System.Linq;
using System.Text.Json;

namespace Portsim.Simulation;

/// <summary>Startwerte aus inhalte/einstellungen.json.</summary>
public sealed class Einstellungen
{
    public int[] Tempostufen { get; private init; } = [];
    public int Uhrenabstand { get; private init; }
    public int TageJeMonat { get; private init; }
    public int StartJahr { get; private init; }
    public int StartMonat { get; private init; }
    public int StartStunde { get; private init; }

    public static Einstellungen Lies(string json)
    {
        using var d = JsonDocument.Parse(json);
        var w = d.RootElement;
        var start = w.GetProperty("start");
        var e = new Einstellungen
        {
            Tempostufen = w.GetProperty("tempostufen").EnumerateArray().Select(x => x.GetInt32()).ToArray(),
            Uhrenabstand = w.GetProperty("uhrenabstand").GetInt32(),
            TageJeMonat = w.GetProperty("tage_je_monat").GetInt32(),
            StartJahr = start.GetProperty("jahr").GetInt32(),
            StartMonat = start.GetProperty("monat").GetInt32(),
            StartStunde = start.GetProperty("stunde").GetInt32(),
        };
        if (e.Tempostufen.Length == 0 || e.Tempostufen.Any(t => t < 1)) throw new InvalidDataException("tempostufen: mindestens eine, alle ab 1");
        if (!Uhr.AbstandErlaubt(e.Uhrenabstand)) throw new InvalidDataException("uhrenabstand außerhalb des Erlaubten");
        if (!Uhr.MonatErlaubt(e.TageJeMonat)) throw new InvalidDataException("tage_je_monat außerhalb des Erlaubten");
        if (e.StartMonat is < 1 or > 12 || e.StartStunde is < 0 or > 23 || e.StartJahr < 1) throw new InvalidDataException("start: kein gültiges Datum");
        return e;
    }
}
