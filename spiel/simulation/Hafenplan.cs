using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Portsim.Simulation;

/// <summary>Ein Containerblock neben einer Lagerstraße. Seite 1 heißt nördlich davon, -1 südlich.</summary>
/// <param name="Spur">Die Lagerstraße.</param>
/// <param name="FahrspurY">Mitte der Haltebuchten, in denen Fahrzeuge zum Übergeben stehen.</param>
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

/// <summary>Ein Liegeplatz mit seinem Kran.</summary>
/// <param name="Spur">Nebenspur, auf der die Zugmaschinen unter dem Kran halten.</param>
/// <param name="Einlauf">Weg der Schiffsmitte von der offenen See bis neben den Liegeplatz.</param>
/// <param name="Auslauf">Weg von dort wieder hinaus.</param>
public sealed record Kranplatz((int X, int Y) Ort, int Spur, (int X, int Y) Uebergabe, (int X, int Y) Liegeplatz, Linie Einlauf, Linie Auslauf);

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
    /// <summary>Nebenspuren, auf denen Zugmaschinen ohne Arbeit nebeneinander stehen.</summary>
    public int[] Abstellplaetze { get; private init; } = [];
    /// <summary>Je Block die Haltebuchten neben der Lagerstraße.</summary>
    public int[][] Haltebuchten { get; private init; } = [];
    /// <summary>Wo die Reach Stacker zu Beginn stehen.</summary>
    public (int Block, int X)[] Stapler { get; private init; } = [];
    /// <summary>Quer zu den Blöcken verlaufende Gänge, auf denen Reach Stacker den Block wechseln.</summary>
    public int[] Staplergaenge { get; private init; } = [];
    public int Startwert { get; private init; }
    public Stapelregel Regel { get; private init; }
    /// <summary>So viele Container stehen zu Beginn schon im Lager.</summary>
    public int Bestand { get; private init; }

    public int TorSpur { get; private init; }
    public int TorHalt { get; private init; }
    public int TorMs { get; private init; }
    public int LkwJeBlock { get; private init; }

    public Kranplatz[] Krane { get; private init; } = [];

    public Block[] Bloecke { get; private init; } = [];
    public int Reserve { get; private init; }

    /// <summary>Ab dieser Stelle des Einlaufs gilt langsame Fahrt.</summary>
    public int LangsamAb { get; private init; }
    public int Warteplatz { get; private init; }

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
    /// <summary>Zeit vom Erscheinen des Schiffs bis zum angemeldeten Abholtermin.</summary>
    public int AbholungVonMs { get; private init; }
    public int AbholungBisMs { get; private init; }
    /// <summary>So viel früher oder später als angemeldet fährt der Lkw wirklich los.</summary>
    public int AbweichungMs { get; private init; }

    /// <summary>Straßen ohne Weiterfahrt: Hier kommen Lkw auf die Karte und verlassen sie.</summary>
    public int[] Zufahrten { get; private init; } = [];
    public int[] Ausfahrten { get; private init; } = [];

    /// <param name="startwert">Anderer Anfang für den Zufall, für Vergleiche.</param>
    /// <param name="regel">Andere Stapelregel als in der Datei, für Vergleiche.</param>
    public static Hafenplan Lies(string json, int? startwert = null, Stapelregel? regel = null)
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
            bloecke.Add(new Block(b.GetProperty("name").GetString() ?? "", spur.Id, b.GetProperty("seite").GetInt32(), spur.Linie.Ort(0).Y + b.GetProperty("seite").GetInt32() * Netz.Seitenabstand, Mm(b.GetProperty("erste_bucht_x")), b.GetProperty("buchten").GetInt32(), b.GetProperty("lagen").GetInt32()));
        }

        var kai = w.GetProperty("kai");
        var tor = w.GetProperty("tor");
        var weg = w.GetProperty("schiffsweg");
        var schiff = w.GetProperty("schiff");
        var plan = w.GetProperty("fahrplan");

        var start = Punkt(weg.GetProperty("start"));
        int bogenY = Mm(weg.GetProperty("bogen_ab_y")), linieY = Mm(weg.GetProperty("liegelinie_y")), endeX = Mm(weg.GetProperty("ende_x"));
        int radius = linieY - bogenY;
        (int, int) nord = (0, 1000), ost = (1000, 0), sued = (0, -1000);
        var krane = new List<Kranplatz>();
        foreach (var kran in w.GetProperty("krane").EnumerateArray())
        {
            var platz = Punkt(kran.GetProperty("liegeplatz"));
            var spur = Spur(kran.GetProperty("strasse"));
            if (platz.X < start.X + radius || platz.X > endeX - radius) throw new InvalidDataException("Liegeplatz liegt neben dem geraden Stück des Schiffswegs");
            var ein = new List<(int, int)> { start };
            ein.AddRange(Linie.Bogen((start.X, bogenY), nord, (start.X + radius, linieY), ost, radius * 552 / 1000, 32));
            ein.Add((platz.X, linieY));
            var aus = new List<(int, int)> { (platz.X, linieY) };
            aus.AddRange(Linie.Bogen((endeX - radius, linieY), ost, (endeX, bogenY), sued, radius * 552 / 1000, 32));
            aus.Add((endeX, start.Y));
            // Die Übergabespur liegt zwischen Straße und Kran. Der vorderste Container steht genau vor dem Kran.
            int stand = Mm(kran.GetProperty("stand")), halt = platz.X - spur.Linie.Ort(0).X + arten[Zugmaschine].Mitte;
            var ort = Punkt(kran.GetProperty("ort"));
            var unter = netz.Bucht(spur, halt - stand - 18_000, ort.Y > spur.Linie.Ort(0).Y ? 1 : -1, stand, kran.GetProperty("plaetze").GetInt32(), KmH(w.GetProperty("halteplaetze").GetProperty("tempo")));
            krane.Add(new Kranplatz(ort, unter.Id, (platz.X, unter.Linie.Ort(unter.Neben!.Halt).Y), platz, new Linie(ein), new Linie(aus)));
        }
        var ab = w.GetProperty("abstellplatz");
        var abstell = new List<int>();
        for (int i = 0; i < ab.GetProperty("plaetze").GetInt32(); i++)
        {
            Spur hin = Spur(ab.GetProperty("von")), weg_ = Spur(ab.GetProperty("nach"));
            int x = Mm(ab.GetProperty("erster_x")) + i * Mm(ab.GetProperty("abstand")), radius_ = Mm(ab.GetProperty("radius"));
            abstell.Add(netz.Stellplatz(hin, Math.Abs(x - hin.Linie.Ort(0).X) - radius_, weg_, Math.Abs(x - weg_.Linie.Ort(0).X) + radius_, radius_, KmH(ab.GetProperty("tempo"))).Id);
        }
        int zugmaschinen = w.GetProperty("zugmaschinen").GetInt32();
        if (zugmaschinen > abstell.Count) throw new InvalidDataException("Jede Zugmaschine braucht einen Abstellplatz");
        var hp = w.GetProperty("halteplaetze");
        var buchten = new List<int[]>();
        foreach (var block in bloecke)
        {
            var spur = netz.Spuren[block.Spur];
            var plaetze = new int[hp.GetProperty("anzahl").GetInt32()];
            int links = spur.Linie.Richtung(0).Dx > 0 ? 1 : -1; // Norden liegt bei Fahrt nach Osten links
            for (int i = 0; i < plaetze.Length; i++)
                plaetze[i] = netz.Bucht(spur, Mm(hp.GetProperty("erster")) + i * Mm(hp.GetProperty("abstand")), block.Seite * links, Mm(hp.GetProperty("stand")), 1, KmH(hp.GetProperty("tempo"))).Id;
            buchten.Add(plaetze);
        }
        var stapler = new List<(int, int)>();
        foreach (var s in w.GetProperty("stapler").EnumerateArray())
        {
            string name = s.GetProperty("block").GetString() ?? "";
            int nr = bloecke.FindIndex(x => x.Name == name);
            stapler.Add((nr >= 0 ? nr : throw new InvalidDataException($"Block {name} gibt es nicht"), Mm(s.GetProperty("x"))));
        }
        var gaenge = new List<int>();
        foreach (var g in w.GetProperty("staplergaenge_x").EnumerateArray()) gaenge.Add(Mm(g));

        var zu = new List<int>();
        var raus = new List<int>();
        foreach (var s in netz.Spuren)
        {
            if (s.Kreuzung >= 0 || s.Neben != null) continue;
            if (s.Weiter.Length == 0) raus.Add(s.Id);
            bool erreichbar = false;
            foreach (var v in netz.Spuren) if (Array.IndexOf(v.Weiter, s.Id) >= 0) erreichbar = true;
            if (!erreichbar) zu.Add(s.Id);
        }

        return new Hafenplan
        {
            Gelaende = gelaende, KaiVon = Punkt(kai.GetProperty("von")), KaiBis = Punkt(kai.GetProperty("bis")),
            Netz = netz, Arten = [.. arten], Zugmaschinen = zugmaschinen, Abstellplaetze = [.. abstell], Haltebuchten = [.. buchten], Stapler = [.. stapler], Staplergaenge = [.. gaenge], Bestand = w.GetProperty("bestand").GetInt32(),
            Startwert = startwert ?? w.GetProperty("zufall").GetInt32(),
            Regel = regel ?? (w.GetProperty("stapelregel").GetString() switch { "klug" => Stapelregel.Klug, "naechster_platz" => Stapelregel.NaechsterPlatz, var r => throw new InvalidDataException($"Unbekannte Stapelregel {r}") }),
            TorSpur = Spur(tor.GetProperty("strasse")).Id, TorHalt = Mm(tor.GetProperty("halt")), TorMs = tor.GetProperty("abfertigung_s").GetInt32() * 1000,
            LkwJeBlock = tor.GetProperty("lkw_je_block").GetInt32(),
            Krane = [.. krane],
            Bloecke = [.. bloecke], Reserve = w.GetProperty("umstapelreserve").GetInt32(),
            LangsamAb = bogenY - start.Y, Warteplatz = Mm(weg.GetProperty("warteplatz_y")) - start.Y,
            SchiffLaenge = Mm(schiff.GetProperty("laenge")), SchiffBreite = Mm(schiff.GetProperty("breite")), Tiefgang = Mm(schiff.GetProperty("tiefgang")),
            Schiffsnamen = [.. Namen(schiff.GetProperty("namen"))],
            SchiffBuchten = schiff.GetProperty("buchten").GetInt32(), SchiffReihen = schiff.GetProperty("reihen").GetInt32(), SchiffLagen = schiff.GetProperty("lagen").GetInt32(),
            SchiffErsteBucht = Mm(schiff.GetProperty("erste_bucht")), SchiffBuchtabstand = Mm(schiff.GetProperty("buchtabstand")),
            FahrplanMs = plan.GetProperty("abstand_min").GetInt32() * 60_000, StreuungMs = plan.GetProperty("streuung_min").GetInt32() * 60_000,
            ContainerVon = plan.GetProperty("container_von").GetInt32(), ContainerBis = plan.GetProperty("container_bis").GetInt32(),
            AbholungVonMs = plan.GetProperty("abholung_h_von").GetInt32() * 3_600_000, AbholungBisMs = plan.GetProperty("abholung_h_bis").GetInt32() * 3_600_000,
            AbweichungMs = plan.GetProperty("abweichung_min").GetInt32() * 60_000,
            Zufahrten = [.. zu], Ausfahrten = [.. raus],
        };
    }

    private const int Staplerkurve = 6_000;

    /// <summary>
    /// Weg eines Reach Stackers von einem Block zum anderen: die eigene Gasse entlang, durch den Quergang, in die andere Gasse.
    /// Das Zurücksetzen am Anfang und das Ansetzen am Ende gehören nicht dazu.
    /// </summary>
    public Linie Wechselweg(int vonBlock, int vonX, int nachBlock, int nachX, int gang)
    {
        int g = Staplergaenge[gang], y0 = Bloecke[vonBlock].GasseY, y1 = Bloecke[nachBlock].GasseY;
        int d0 = g > vonX ? 1 : -1, d1 = nachX > g ? 1 : -1, dy = y1 > y0 ? 1 : -1;
        const int r = Staplerkurve, griff = r * 552 / 1000;
        return new Linie([
            (vonX - d0 * Block.Bogen, y0),
            .. Linie.Bogen((g - d0 * r, y0), (d0 * 1000, 0), (g, y0 + dy * r), (0, dy * 1000), griff, 8),
            .. Linie.Bogen((g, y1 - dy * r), (0, dy * 1000), (g + d1 * r, y1), (d1 * 1000, 0), griff, 8),
            (nachX - d1 * Block.Bogen, y1)]);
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
