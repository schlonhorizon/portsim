using System;
using System.Collections.Generic;

namespace Portsim.Labor.Bauen;

/// <summary>Ein Stück Boden, das ein Bauwerk auf eine feste Höhe bringt: aufgefüllt bis zur Kaihöhe oder ausgehoben bis zur Sohle.</summary>
public sealed class Flaeche
{
    public int Werk { get; }
    public bool Fuellung { get; }
    /// <summary>Gegen den Uhrzeigersinn.</summary>
    public P[] Ecken { get; }
    public Rahmen Rahmen { get; }
    /// <summary>Dieselbe Fläche in konvexen Teilen.</summary>
    public IReadOnlyList<P[]> Teile { get; }

    public Flaeche(int werk, bool fuellung, IReadOnlyList<P> ecken)
    {
        Werk = werk;
        Fuellung = fuellung;
        Ecken = Zahl.GegenUhr(ecken);
        Rahmen = Rahmen.Um(Ecken);
        Teile = Zahl.Konvex(Ecken) ? [Ecken] : Zahl.Dreiecke(Ecken);
    }
}

/// <summary>
/// Der Boden mit allen Bauwerken. Er folgt allein aus dem natürlichen Gelände und den Flächen von Kaimauern und Terminals:
/// Innerhalb einer Füllung liegt er genau auf Kaihöhe, im Becken genau auf der Sohle, dazwischen steht die Mauer.
/// Neben einer Füllung fällt eine Böschung zum natürlichen Gelände ab. Neben einem Becken steigt der Grund nur unter Wasser
/// als Schräge an, der Strand daneben bleibt unberührt. Weiter als <see cref="Reichweite"/> wirkt kein Bauwerk.
/// </summary>
public sealed class Boden
{
    /// <summary>So weit reicht die längste Böschung über den Rand einer Fläche hinaus.</summary>
    public const int Reichweite = 36_000;
    private const int BeckenReichweite = 2 * (Mass.Kaihoehe + Mass.Sohle);

    private readonly Karte _karte;
    public IReadOnlyList<Flaeche> Fuellungen { get; }
    public IReadOnlyList<Flaeche> Becken { get; }

    public Boden(Karte karte, Zustand z)
    {
        _karte = karte;
        var fuellungen = new List<Flaeche>();
        var becken = new List<Flaeche>();
        foreach (var kai in z.Kais.Values)
        {
            var (f, b) = Kaiflaechen(kai);
            fuellungen.AddRange(f);
            becken.AddRange(b);
        }
        foreach (var t in z.Terminals.Values) fuellungen.Add(new Flaeche(t.Id, true, t.Punkte));
        Fuellungen = fuellungen;
        Becken = becken;
    }

    /// <summary>Die Flächen einer Kaimauer: je Abschnitt ein Streifen Boden dahinter und ein Streifen Becken davor, an Ecken ein Keil.</summary>
    public static (List<Flaeche> Fuellung, List<Flaeche> Becken) Kaiflaechen(Kai kai)
    {
        var fuellung = new List<Flaeche>();
        var becken = new List<Flaeche>();
        var p = kai.Punkte;
        for (int i = 0; i + 1 < p.Length; i++)
        {
            P a = p[i], b = p[i + 1], land = kai.LandLinks ? (b - a).Links : -(b - a).Links;
            P h = land.Auf(Mass.Hinterfuellung), w = (-land).Auf(Mass.Becken);
            fuellung.Add(new Flaeche(kai.Id, true, [a, b, b + h, a + h]));
            becken.Add(new Flaeche(kai.Id, false, [a, b, b + w, a + w]));
        }
        for (int i = 1; i + 1 < p.Length; i++)
        {
            P d1 = p[i] - p[i - 1], d2 = p[i + 1] - p[i];
            long knick = d1.Kreuz(d2);
            if (knick == 0) continue;
            // Außen an der Ecke bleibt zwischen den beiden Streifen ein Keil offen
            bool aussenLand = knick > 0 ? !kai.LandLinks : kai.LandLinks;
            P o1 = knick > 0 ? -d1.Links : d1.Links, o2 = knick > 0 ? -d2.Links : d2.Links;
            int weit = aussenLand ? Mass.Hinterfuellung : Mass.Becken;
            P mitte = (o1.Auf(100_000) + o2.Auf(100_000)).Auf(weit);
            var keil = new Flaeche(kai.Id, aussenLand, [p[i], p[i] + o1.Auf(weit), p[i] + mitte, p[i] + o2.Auf(weit)]);
            (aussenLand ? fuellung : becken).Add(keil);
        }
        return (fuellung, becken);
    }

    /// <summary>Höhe des Bodens an dieser Stelle, 0 ist der Wasserspiegel.</summary>
    public int Hoehe(P p) => Rechne(p, true, out _);

    /// <summary>
    /// Höhe des Geländes neben den Flächen. Auf dem Rand eines Beckens ist das die Höhe oben an der Wand, nicht die Sohle.
    /// Daraus entsteht das Geländenetz, die Flächen selbst liegen eben darin.
    /// </summary>
    public int Aussen(P p) => Rechne(p, false, out _);

    /// <summary>Wie <see cref="Aussen(P)"/>, dazu die Höhe ohne jedes Bauwerk.</summary>
    public int Aussen(P p, out int natur) => Rechne(p, false, out natur);

    private int Rechne(P p, bool innen, out int natur)
    {
        natur = _karte.Natur(p);
        int zurFuellung = int.MaxValue, zumBecken = int.MaxValue;
        foreach (var f in Fuellungen)
        {
            if (!f.Rahmen.Weiter(Reichweite).Enthaelt(p)) continue;
            if (f.Rahmen.Enthaelt(p) && Zahl.Enthaelt(f.Ecken, p))
            {
                if (innen) return Mass.Kaihoehe;
                zurFuellung = 0;
                break;
            }
            zurFuellung = Math.Min(zurFuellung, Zahl.AbstandZumRand(f.Ecken, p));
        }
        foreach (var b in Becken)
        {
            if (!b.Rahmen.Weiter(BeckenReichweite).Enthaelt(p)) continue;
            if (b.Rahmen.Enthaelt(p) && Zahl.Enthaelt(b.Ecken, p)) { zumBecken = 0; break; }
            zumBecken = Math.Min(zumBecken, Zahl.AbstandZumRand(b.Ecken, p));
        }
        if (zumBecken == 0 && innen) return Math.Min(natur, -Mass.Sohle);
        int h = natur;
        if (zumBecken < BeckenReichweite) h = Abgegraben(h, -Mass.Sohle + zumBecken / 2);
        // Die Böschung einer Füllung liegt auf dem Grund, auch auf dem abgegrabenen: Das Becken schneidet nicht in sie hinein
        if (zurFuellung < Reichweite) h = Math.Max(h, Mass.Kaihoehe - Boeschung(zurFuellung));
        return h;
    }

    /// <summary>Ab dieser Wassertiefe wird der Grund neben einem Becken ganz bis zu dessen Schräge abgegraben.</summary>
    public const int Flachwasser = 4_000;

    /// <summary>
    /// Der Grund neben einem Becken. Nur was schon unter Wasser liegt, fällt zum Becken hin ab, je tiefer, desto mehr.
    /// Strand und Land bleiben stehen, wie sie sind: Dort schneidet nichts in die Küste, am Rand des Beckens hält eine Wand den Boden.
    /// </summary>
    private static int Abgegraben(int h, int schraege)
    {
        if (h <= schraege || h >= 0) return h;
        int nass = Math.Min(-h, Flachwasser);
        return h - (int)((long)(h - schraege) * nass / Flachwasser);
    }

    /// <summary>So viel tiefer liegt die Böschung in diesem Abstand vom Rand: erst flach, unter Wasser steiler.</summary>
    private static int Boeschung(int abstand) => abstand <= 12_000 ? abstand / 6 : 2_000 + (abstand - 12_000) / 2;

    /// <summary>Trägt der Boden hier ein Gebäude? Dafür muss er auf Kaihöhe liegen.</summary>
    public bool Eben(P p) => Hoehe(p) >= Mass.Kaihoehe - 50;

    /// <summary>Der Bereich, in dem dieses Bauwerk den Boden ändert.</summary>
    public Rahmen Einfluss(int werk)
    {
        var r = Rahmen.Leer;
        foreach (var f in Fuellungen) if (f.Werk == werk) r = r.Mit(f.Rahmen);
        foreach (var b in Becken) if (b.Werk == werk) r = r.Mit(b.Rahmen);
        return r.Weiter(Reichweite);
    }
}
