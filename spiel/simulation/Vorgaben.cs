using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Portsim.Simulation;

/// <summary>Was man wiegt statt zählt.</summary>
/// <param name="Dichte">kg je m³, lose geschüttet.</param>
/// <param name="Boeschung">So steil bleibt es liegen, in mm Höhe je m Weg.</param>
public sealed record Schuettgut(string Name, int Dichte, int Boeschung);

/// <summary>Der Greifer, den der Mobilkran statt des Greifrahmens am Haken hat.</summary>
/// <param name="Liter">Inhalt, gestrichen voll.</param>
/// <param name="Hoehe">Offen, von den Schneiden bis zum Haken.</param>
/// <param name="Fallhoehe">So hoch über der Halde öffnet er.</param>
public sealed record Greiferdaten(int Liter, int Hoehe, int Fallhoehe, int SchliessenMs, int OeffnenMs, int SenkenTempo, int HebenTempo);

/// <param name="Liter">Inhalt der Schaufel.</param>
/// <param name="Vorn">Mitte des Geräts bis zur Schneide.</param>
public sealed record Radladerdaten(int Liter, int Vorn, int Tempo, int RangierenMs, int AufnehmenMs, int KippenMs);

/// <summary>Eine Art von Schiffen, die regelmäßig kommt, mit eigenem Fahrplan und eigener Zufahrt von See.</summary>
/// <param name="Ware">Passt nur an einen Liegeplatz mit derselben Ware.</param>
/// <param name="JeKranMs">So oft kommt eines, wenn es genau einen passenden Kran gibt.</param>
/// <param name="StreuungProzent">So weit weicht der Abstand nach beiden Seiten ab.</param>
/// <param name="Erstes">Takt, an dem das erste auf der Karte erscheint. Bei 0 ist es zu Beginn schon fast am Kai.</param>
/// <param name="MengeVon">Ladung in kg. 0 bei Containern, die werden gezählt.</param>
public sealed record Linienverkehr(string Ware, int ZufahrtX, int JeKranMs, int StreuungProzent, string[] Namen, int Erstes, int MengeVon, int MengeBis);

/// <summary>Was für jeden Hafen gleich ist: Geräte, Fahrzeuge, Schiffe, Waren und Fahrpläne aus inhalte/betrieb.json. Alles in mm, mm/s, ms und kg.</summary>
public sealed class Vorgaben
{
    public const string Container = "container";

    public Fahrzeugart[] Arten { get; private init; } = [];
    /// <summary>Nummern der Fahrzeugarten, gefunden über das, was sie können: im Hafen Container fahren, Container abholen, Schüttgut abholen.</summary>
    public int Zugmaschine { get; private init; }
    public int Lkw { get; private init; }
    public int Kipper { get; private init; }
    public int TorMs { get; private init; }
    public int LkwJeBlock { get; private init; }
    public int Reserve { get; private init; }
    /// <summary>Tempo auf Halteplätzen und auf dem Abstellplatz.</summary>
    public int Haltetempo { get; private init; }
    public int Abstelltempo { get; private init; }
    /// <summary>Tempo auf Straßen, die der Spieler baut.</summary>
    public int Strassentempo { get; private init; }
    public Schuettgut[] Gueter { get; private init; } = [];
    public Greiferdaten Greifer { get; private init; } = null!;
    public Radladerdaten Radlader { get; private init; } = null!;
    /// <summary>Halde: höchste Höhe beim Abwerfen, Menge, die liegen bleibt, und Abstand der Kipper mit Streuung.</summary>
    public (int Hoechstens, int Grundstock, int AbholungMs, int StreuungMs) Halde { get; private init; }

    /// <summary>Schiffe kommen von SeeY, warten auf der Höhe WarteY und fahren bei AusX wieder hinaus.</summary>
    public (int SeeY, int WarteY, int AusX) Schiffsweg { get; private init; }
    public int Warteplatz => Schiffsweg.WarteY - Schiffsweg.SeeY;
    public int SchiffLaenge { get; private init; }
    public int SchiffBreite { get; private init; }
    public int Tiefgang { get; private init; }
    public int SchiffBuchten { get; private init; }
    public int SchiffReihen { get; private init; }
    public int SchiffLagen { get; private init; }
    public int SchiffErsteBucht { get; private init; }
    public int SchiffBuchtabstand { get; private init; }
    /// <summary>Offener Laderaum für Schüttgut: Mitte gegen die Schiffsmitte, Länge, Breite und Boden über Wasser.</summary>
    public (int Mitte, int Laenge, int Breite, int Boden) Laderaum { get; private init; }

    public Linienverkehr[] Linien { get; private init; } = [];
    public int ContainerVon { get; private init; }
    public int ContainerBis { get; private init; }
    /// <summary>Zeit vom Erscheinen des Schiffs bis zum angemeldeten Abholtermin.</summary>
    public int AbholungVonMs { get; private init; }
    public int AbholungBisMs { get; private init; }
    /// <summary>So viel früher oder später als angemeldet fährt der Lkw wirklich los.</summary>
    public int AbweichungMs { get; private init; }

    public static Vorgaben Lies(string json)
    {
        using var d = JsonDocument.Parse(json);
        var w = d.RootElement;
        var arten = new List<Fahrzeugart>();
        foreach (var f in w.GetProperty("fahrzeugarten").EnumerateArray())
            arten.Add(new Fahrzeugart(f.GetProperty("name").GetString() ?? "", Mm(f.GetProperty("laenge")), Mm(f.GetProperty("ladungsmitte")), KmH(f.GetProperty("tempo")), Mm(f.GetProperty("beschleunigung")),
                f.GetProperty("gehoert").GetString() == "hafen", f.GetProperty("laedt").GetString() ?? "", f.TryGetProperty("nutzlast_t", out var last) ? Mm(last) : 0));
        int Art(string was, Predicate<Fahrzeugart> passt) => arten.FindIndex(passt) is >= 0 and var nr ? nr : throw new InvalidDataException($"fahrzeugarten: Es fehlt eine Art {was}");
        var gueter = new List<Schuettgut>();
        foreach (var g in w.GetProperty("schuettgueter").EnumerateArray()) gueter.Add(new Schuettgut(g.GetProperty("name").GetString() ?? "", g.GetProperty("dichte_kg_m3").GetInt32(), g.GetProperty("boeschung_mm_m").GetInt32()));
        var linien = new List<Linienverkehr>();
        foreach (var f in w.GetProperty("fahrplaene").EnumerateObject())
        {
            var t = f.Value;
            var namen = new List<string>();
            foreach (var n in t.GetProperty("namen").EnumerateArray()) namen.Add(n.GetString() ?? "");
            linien.Add(new Linienverkehr(f.Name, Mm(t.GetProperty("zufahrt_x")), t.GetProperty("je_kran_min").GetInt32() * 60_000, Mm(t.GetProperty("streuung_prozent")), [.. namen], t.GetProperty("erstes_min").GetInt32() * 60_000 / Uhr.TaktMs,
                t.TryGetProperty("menge_t_von", out var mv) ? Mm(mv) : 0, t.TryGetProperty("menge_t_bis", out var mb) ? Mm(mb) : 0));
        }
        JsonElement tor = w.GetProperty("tor"), schiff = w.GetProperty("schiff"), greifer = w.GetProperty("greifer"), lader = w.GetProperty("radlader"), raum = schiff.GetProperty("laderaum"), weg = w.GetProperty("schiffsweg"), halde = w.GetProperty("halde"), tempo = w.GetProperty("tempo"), abholung = w.GetProperty("containerverkehr");
        return new Vorgaben
        {
            Arten = [.. arten], Zugmaschine = Art("für Container im Hafen", a => a.Eigen && a.Laedt == Container), Lkw = Art("für Container von außerhalb", a => !a.Eigen && a.Laedt == Container), Kipper = Art("für Schüttgut", a => a.Laedt == gueter[0].Name),
            TorMs = tor.GetProperty("abfertigung_s").GetInt32() * 1000, LkwJeBlock = tor.GetProperty("lkw_je_block").GetInt32(), Reserve = w.GetProperty("umstapelreserve").GetInt32(),
            Haltetempo = KmH(tempo.GetProperty("halteplatz")), Abstelltempo = KmH(tempo.GetProperty("abstellplatz")), Strassentempo = KmH(tempo.GetProperty("strasse")),
            Gueter = [.. gueter],
            Greifer = new Greiferdaten(Mm(greifer.GetProperty("m3")), Mm(greifer.GetProperty("hoehe")), Mm(greifer.GetProperty("fallhoehe")), Mm(greifer.GetProperty("schliessen_s")), Mm(greifer.GetProperty("oeffnen_s")), Mm(greifer.GetProperty("senken_m_s")), Mm(greifer.GetProperty("heben_m_s"))),
            Radlader = new Radladerdaten(Mm(lader.GetProperty("m3")), Mm(lader.GetProperty("vorn")), KmH(lader.GetProperty("tempo")), Mm(lader.GetProperty("rangieren_s")), Mm(lader.GetProperty("aufnehmen_s")), Mm(lader.GetProperty("kippen_s"))),
            Halde = (Mm(halde.GetProperty("hoechstens")), Mm(halde.GetProperty("grundstock_t")), Mm(halde.GetProperty("abholung_s")), Mm(halde.GetProperty("streuung_s"))),
            Schiffsweg = (Mm(weg.GetProperty("see_y")), Mm(weg.GetProperty("warteplatz_y")), Mm(weg.GetProperty("ausfahrt_x"))),
            SchiffLaenge = Mm(schiff.GetProperty("laenge")), SchiffBreite = Mm(schiff.GetProperty("breite")), Tiefgang = Mm(schiff.GetProperty("tiefgang")),
            SchiffBuchten = schiff.GetProperty("buchten").GetInt32(), SchiffReihen = schiff.GetProperty("reihen").GetInt32(), SchiffLagen = schiff.GetProperty("lagen").GetInt32(),
            SchiffErsteBucht = Mm(schiff.GetProperty("erste_bucht")), SchiffBuchtabstand = Mm(schiff.GetProperty("buchtabstand")),
            Laderaum = (Mm(raum.GetProperty("mitte")), Mm(raum.GetProperty("laenge")), Mm(raum.GetProperty("breite")), Mm(raum.GetProperty("boden"))),
            Linien = [.. linien], ContainerVon = abholung.GetProperty("je_schiff_von").GetInt32(), ContainerBis = abholung.GetProperty("je_schiff_bis").GetInt32(),
            AbholungVonMs = abholung.GetProperty("abholung_h_von").GetInt32() * 3_600_000, AbholungBisMs = abholung.GetProperty("abholung_h_bis").GetInt32() * 3_600_000, AbweichungMs = abholung.GetProperty("abweichung_min").GetInt32() * 60_000,
        };
    }

    internal static int KmH(JsonElement e) => (int)(Mm(e) * 10L / 36);

    /// <summary>Liest „15.5“ als 15500, ohne je mit Kommazahlen zu rechnen.</summary>
    internal static int Mm(JsonElement e)
    {
        string t = e.GetRawText();
        bool minus = t.StartsWith('-');
        if (minus) t = t[1..];
        int punkt = t.IndexOf('.');
        string ganz = punkt < 0 ? t : t[..punkt], rest = punkt < 0 ? "" : t[(punkt + 1)..];
        if (rest.Length > 3 || !long.TryParse(ganz + rest.PadRight(3, '0'), out long wert) || wert > int.MaxValue) throw new InvalidDataException($"Keine brauchbare Zahl: {t}");
        return (int)(minus ? -wert : wert);
    }
}

/// <summary>Womit ein Hafen beginnt: was schon steht, was darin liegt, und der Startwert für den Zufall. Aus inhalte/haefen.</summary>
public sealed class Anfang
{
    public IReadOnlyList<Bauwerk> Werke { get; private init; } = [];
    /// <summary>So viele Container stehen zu Beginn schon im Lager.</summary>
    public int Container { get; private init; }
    /// <summary>So viele kg liegen zu Beginn auf jeder Halde.</summary>
    public int JeHalde { get; private init; }
    public int Startwert { get; private init; }
    public Stapelregel Regel { get; private init; }

    /// <param name="startwert">Anderer Anfang für den Zufall, für Vergleiche.</param>
    /// <param name="regel">Andere Stapelregel als in der Datei, für Vergleiche.</param>
    public static Anfang Lies(string json, int? startwert = null, Stapelregel? regel = null)
    {
        using var d = JsonDocument.Parse(json);
        var w = d.RootElement;
        var werke = new List<Bauwerk>();
        foreach (var b in w.GetProperty("bauwerke").EnumerateArray())
        {
            var zahlen = new List<int>();
            void P(string name) { foreach (var z in b.GetProperty(name).EnumerateArray()) zahlen.Add(Vorgaben.Mm(z)); }
            int Zahl(string name, int sonst) => b.TryGetProperty(name, out var e) ? e.GetInt32() : sonst;
            bool Ja(string name) => b.TryGetProperty(name, out var e) && e.GetBoolean();
            string art = b.GetProperty("art").GetString() ?? "";
            var werk = art switch
            {
                "strasse" => Werkart.Strasse, "kaimauer" => Werkart.Kaimauer, "terminal" => Werkart.Terminal, "containerlager" => Werkart.Containerlager, "halde" => Werkart.Halde, "abstellplatz" => Werkart.Abstellplatz, "stellplaetze" => Werkart.Stellplaetze, "parkplatz" => Werkart.Parkplatz,
                "kran" => Werkart.Kran, "zugmaschine" => Werkart.Zugmaschine, "reachstacker" => Werkart.Stapler, "tor" => Werkart.Tor, "licht" => Werkart.Licht, "gebaeude" => Werkart.Gebaeude, _ => throw new InvalidDataException($"Bauwerk {art} gibt es nicht"),
            };
            if (werk == Werkart.Terminal) foreach (var e in b.GetProperty("ecken").EnumerateArray()) foreach (var z in e.EnumerateArray()) zahlen.Add(Vorgaben.Mm(z));
            else if (b.TryGetProperty("ort", out _)) P("ort");
            else { P("von"); P("bis"); }
            switch (werk)
            {
                case Werkart.Strasse: zahlen.AddRange([Ja("einbahn") ? 1 : 0, Vorgaben.KmH(b.GetProperty("tempo")), Zahl("rang", 1), Ja("fest") ? 1 : 0]); break;
                case Werkart.Containerlager: zahlen.AddRange([Zahl("seite", 1), Zahl("lagen", 3), Zahl("reihen", Block.Reihen)]); break;
                case Werkart.Halde: zahlen.AddRange([Zahl("seite", 1), Vorgaben.Mm(b.GetProperty("tiefe"))]); break;
                case Werkart.Abstellplatz: zahlen.Add(Zahl("seite", 1)); break;
                case Werkart.Parkplatz: zahlen.AddRange([Zahl("seite", 1), Zahl("plaetze", 1), Zahl("reihen", 1)]); break;
                case Werkart.Stellplaetze: P("schritt"); zahlen.Add(Zahl("anzahl", 1)); break;
                case Werkart.Kran: zahlen.Add(Ja("greifer") ? 1 : 0); break;
                case Werkart.Licht: zahlen.Add(Ja("laterne") ? 1 : 0); break;
            }
            werke.Add(new Bauwerk(werke.Count + 1, werk, b.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "", [.. zahlen]));
        }
        for (int i = 0; i < werke.Count; i++) if (werke[i].Name.Length == 0) werke[i] = werke[i] with { Name = Bauwerk.FreierName(werke, werke[i].Art, werke[i].Zahlen) };
        return new Anfang
        {
            Werke = werke, Container = w.GetProperty("container").GetInt32(), JeHalde = Vorgaben.Mm(w.GetProperty("je_halde_t")), Startwert = startwert ?? w.GetProperty("zufall").GetInt32(),
            Regel = regel ?? (w.GetProperty("stapelregel").GetString() switch { "klug" => Stapelregel.Klug, "naechster_platz" => Stapelregel.NaechsterPlatz, var r => throw new InvalidDataException($"Unbekannte Stapelregel {r}") }),
        };
    }
}
