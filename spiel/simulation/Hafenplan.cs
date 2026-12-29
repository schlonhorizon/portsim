using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Portsim.Simulation;

/// <summary>Ein Containerblock neben einer Fahrspur. Seite 1 heißt nördlich davon, -1 südlich.</summary>
/// <param name="FahrspurY">Mitte der Fahrspur, auf der Fahrzeuge zum Übergeben halten.</param>
public readonly record struct Block(string Name, int Spur, int Seite, int FahrspurY, int ErsteBuchtX, int Buchten, int Lagen)
{
    /// <summary>Platz je Container längs der Reihe.</summary>
    public const int Buchtbreite = 12_800;
    /// <summary>Mitte des Reach Stackers bis Mitte des Containers in der vorderen Reihe.</summary>
    public const int Ausladung = 6_500;
    /// <summary>Halbmesser des Bogens, mit dem er zurücksetzt und wieder ansetzt.</summary>
    public const int Bogen = 4_700;
    public const int Reihenabstand = 2_750;
    public const int Reihen = 2;

    public int BuchtX(int bucht) => ErsteBuchtX + bucht * Buchtbreite;
    /// <summary>Linie, auf der der Reach Stacker zwischen den Buchten fährt.</summary>
    public int GasseY => FahrspurY + Seite * (Ausladung + Bogen);
    public int ReiheY(int reihe) => FahrspurY + Seite * (2 * Ausladung + 2 * Bogen + reihe * Reihenabstand);
    public int Plaetze => Buchten * Reihen * Lagen;
}

/// <summary>Der fertige Hafen aus inhalte/haefen. Alles in mm, mm/s und ms. Steht während des Spiels fest.</summary>
public sealed class Hafenplan
{
    public const int Zugmaschine = 0, Lkw = 1;

    public sealed record Flaeche(int X0, int Y0, int X1, int Y1, int Hoehe, bool Baggern);

    public IReadOnlyList<Flaeche> Gelaende { get; private init; } = [];
    public (int X, int Y) KaiVon { get; private init; }
    public (int X, int Y) KaiBis { get; private init; }
    public Netz Netz { get; private init; } = null!;
    public Fahrzeugart[] Arten { get; private init; } = [];
    public int Zugmaschinen { get; private init; }

    public int TorSpur { get; private init; }
    public int TorHalt { get; private init; }
    public int TorMs { get; private init; }
    public int LkwJeBlock { get; private init; }

    public (int X, int Y) Kran { get; private init; }
    public int KranSpur { get; private init; }
    public (int X, int Y) KranUebergabe { get; private init; }

    public Block[] Bloecke { get; private init; } = [];
    public int Reserve { get; private init; }

    /// <summary>Weg der Schiffsmitte von der offenen See bis neben den Liegeplatz und von dort wieder hinaus.</summary>
    public Linie Einlauf { get; private init; } = null!;
    public Linie Auslauf { get; private init; } = null!;
    /// <summary>Ab dieser Stelle des Einlaufs gilt langsame Fahrt.</summary>
    public int LangsamAb { get; private init; }
    public int Warteplatz { get; private init; }
    public (int X, int Y) Liegeplatz { get; private init; }

    public int SchiffLaenge { get; private init; }
    public int SchiffBreite { get; private init; }
    public int Tiefgang { get; private init; }
    public string[] Schiffsnamen { get; private init; } = [];
    public int SchiffBuchten { get; private init; }
    public int SchiffReihen { get; private init; }
    public int SchiffLagen { get; private init; }
    public int SchiffErsteBucht { get; private init; }
    public int SchiffBuchtabstand { get; private init; }

    public int FahrplanMs { get; private init; }
    public int StreuungMs { get; private init; }
    public int ContainerVon { get; private init; }
    public int ContainerBis { get; private init; }
    public int LagerVonMs { get; private init; }
    public int LagerBisMs { get; private init; }

    /// <summary>Straßen ohne Weiterfahrt: Hier kommen Lkw auf die Karte und verlassen sie.</summary>
    public int[] Zufahrten { get; private init; } = [];
    public int[] Ausfahrten { get; private init; } = [];

    public static Hafenplan Lies(string json)
    {
        using var d = JsonDocument.Parse(json);
        var w = d.RootElement;
        var knoten = new List<Knoten>();
        foreach (var k in w.GetProperty("knoten").EnumerateObject()) knoten.Add(new Knoten(k.Name, Mm(k.Value[0]), Mm(k.Value[1])));
        int Nr(JsonElement name)
        {
            string gesucht = name.GetString() ?? "";
            int nr = knoten.FindIndex(k => k.Name == gesucht);
            return nr >= 0 ? nr : throw new InvalidDataException($"Knoten {gesucht} gibt es nicht");
        }
        var strassen = new List<Strasse>();
        foreach (var s in w.GetProperty("strassen").EnumerateArray())
            strassen.Add(new Strasse(Nr(s.GetProperty("von")), Nr(s.GetProperty("nach")), !(s.TryGetProperty("einbahn", out var e) && e.GetBoolean()), KmH(s.GetProperty("tempo")), s.GetProperty("rang").GetInt32()));
        var netz = new Netz(knoten, strassen);
        Spur Spur(JsonElement paar) => netz.Strecke(paar[0].GetString() ?? "", paar[1].GetString() ?? "");

        var arten = new List<Fahrzeugart>();
        foreach (var f in w.GetProperty("fahrzeugarten").EnumerateArray())
            arten.Add(new Fahrzeugart(f.GetProperty("name").GetString() ?? "", Mm(f.GetProperty("laenge")), Mm(f.GetProperty("containermitte")), KmH(f.GetProperty("tempo")), Mm(f.GetProperty("beschleunigung"))));
        if (arten.Count != 2) throw new InvalidDataException("fahrzeugarten: genau Zugmaschine und Lkw");

        var gelaende = new List<Flaeche>();
        foreach (var g in w.GetProperty("gelaende").EnumerateArray())
            gelaende.Add(new Flaeche(Mm(g.GetProperty("von")[0]), Mm(g.GetProperty("von")[1]), Mm(g.GetProperty("bis")[0]), Mm(g.GetProperty("bis")[1]), Mm(g.GetProperty("hoehe")), g.TryGetProperty("art", out var a) && a.GetString() == "baggern"));

        var bloecke = new List<Block>();
        foreach (var b in w.GetProperty("bloecke").EnumerateArray())
        {
            var spur = Spur(b.GetProperty("strasse"));
            bloecke.Add(new Block(b.GetProperty("name").GetString() ?? "", spur.Id, b.GetProperty("seite").GetInt32(), spur.Linie.Ort(0).Y, Mm(b.GetProperty("erste_bucht_x")), b.GetProperty("buchten").GetInt32(), b.GetProperty("lagen").GetInt32()));
        }

        var kai = w.GetProperty("kai");
        var tor = w.GetProperty("tor");
        var kran = w.GetProperty("kran");
        var weg = w.GetProperty("schiffsweg");
        var schiff = w.GetProperty("schiff");
        var plan = w.GetProperty("fahrplan");
        var kranSpur = Spur(kran.GetProperty("strasse"));

        var start = Punkt(weg.GetProperty("start"));
        var platz = Punkt(weg.GetProperty("liegeplatz"));
        int bogenY = Mm(weg.GetProperty("bogen_ab_y")), linieY = Mm(weg.GetProperty("liegelinie_y")), endeX = Mm(weg.GetProperty("ende_x"));
        int radius = linieY - bogenY;
        (int, int) nord = (0, 1000), ost = (1000, 0), sued = (0, -1000);
        var ein = new List<(int, int)> { start };
        ein.AddRange(Linie.Bogen((start.X, bogenY), nord, (start.X + radius, linieY), ost, radius * 552 / 1000, 32));
        ein.Add((platz.X, linieY));
        var aus = new List<(int, int)> { (platz.X, linieY) };
        aus.AddRange(Linie.Bogen((endeX - radius, linieY), ost, (endeX, bogenY), sued, radius * 552 / 1000, 32));
        aus.Add((endeX, start.Y));

        var zu = new List<int>();
        var raus = new List<int>();
        foreach (var s in netz.Spuren)
        {
            if (s.Kreuzung >= 0) continue;
            if (s.Weiter.Length == 0) raus.Add(s.Id);
            bool erreichbar = false;
            foreach (var v in netz.Spuren) if (Array.IndexOf(v.Weiter, s.Id) >= 0) erreichbar = true;
            if (!erreichbar) zu.Add(s.Id);
        }

        return new Hafenplan
        {
            Gelaende = gelaende, KaiVon = Punkt(kai.GetProperty("von")), KaiBis = Punkt(kai.GetProperty("bis")),
            Netz = netz, Arten = [.. arten], Zugmaschinen = w.GetProperty("zugmaschinen").GetInt32(),
            TorSpur = Spur(tor.GetProperty("strasse")).Id, TorHalt = Mm(tor.GetProperty("halt")), TorMs = tor.GetProperty("abfertigung_s").GetInt32() * 1000,
            LkwJeBlock = tor.GetProperty("lkw_je_block").GetInt32(),
            Kran = Punkt(kran.GetProperty("ort")), KranSpur = kranSpur.Id, KranUebergabe = (Mm(kran.GetProperty("uebergabe_x")), kranSpur.Linie.Ort(0).Y),
            Bloecke = [.. bloecke], Reserve = w.GetProperty("umstapelreserve").GetInt32(),
            Einlauf = new Linie(ein), Auslauf = new Linie(aus), LangsamAb = bogenY - start.Y, Warteplatz = Mm(weg.GetProperty("warteplatz_y")) - start.Y, Liegeplatz = platz,
            SchiffLaenge = Mm(schiff.GetProperty("laenge")), SchiffBreite = Mm(schiff.GetProperty("breite")), Tiefgang = Mm(schiff.GetProperty("tiefgang")),
            Schiffsnamen = [.. Namen(schiff.GetProperty("namen"))],
            SchiffBuchten = schiff.GetProperty("buchten").GetInt32(), SchiffReihen = schiff.GetProperty("reihen").GetInt32(), SchiffLagen = schiff.GetProperty("lagen").GetInt32(),
            SchiffErsteBucht = Mm(schiff.GetProperty("erste_bucht")), SchiffBuchtabstand = Mm(schiff.GetProperty("buchtabstand")),
            FahrplanMs = plan.GetProperty("abstand_h").GetInt32() * 3_600_000, StreuungMs = plan.GetProperty("streuung_min").GetInt32() * 60_000,
            ContainerVon = plan.GetProperty("container_von").GetInt32(), ContainerBis = plan.GetProperty("container_bis").GetInt32(),
            LagerVonMs = plan.GetProperty("lagerdauer_h_von").GetInt32() * 3_600_000, LagerBisMs = plan.GetProperty("lagerdauer_h_bis").GetInt32() * 3_600_000,
            Zufahrten = [.. zu], Ausfahrten = [.. raus],
        };
    }

    private static List<string> Namen(JsonElement e)
    {
        var l = new List<string>();
        foreach (var n in e.EnumerateArray()) l.Add(n.GetString() ?? "");
        return l;
    }

    private static (int X, int Y) Punkt(JsonElement e) => (Mm(e[0]), Mm(e[1]));

    private static int KmH(JsonElement e) => (int)(Mm(e) * 10L / 36);

    /// <summary>Liest „15.5“ als 15500, ohne je mit Kommazahlen zu rechnen.</summary>
    private static int Mm(JsonElement e)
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
