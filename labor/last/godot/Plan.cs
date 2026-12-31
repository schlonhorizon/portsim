using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

/// <summary>Was gezeichnet werden soll. Die Zahlen der Stufen 1 bis 4 stehen in docs/NACHT.md, Auftrag S. Stufe 5 ist Stufe 4 mal einem Faktor.</summary>
public sealed record Menge(string Name, int Container, int Fahrzeuge, int Schiffe)
{
    public static Menge Stufe(int n, float faktor = 1) => n switch
    {
        1 => new("1 mittel", 10_000, 300, 10), 2 => new("2 groß", 50_000, 1_000, 25), 3 => new("3 sehr groß", 100_000, 2_000, 50), 4 => new("4 extrem", 100_000, 5_000, 100),
        5 => new($"5 Grenze ×{faktor:0.00}", (int)(100_000 * faktor), (int)(5_000 * faktor), (int)(100 * faktor)),
        _ => throw new ArgumentException("Es gibt die Stufen 1 bis 5."),
    };
}

/// <summary>Geschlossene Bahn: ein Rechteck mit runden Ecken. Alles auf einer Bahn fährt gleich schnell und kann sich deshalb nie einholen.</summary>
public sealed class Bahn
{
    private readonly float _hx, _hz, _r, _gx, _gz, _bogen;
    public readonly Transform3D Ort; public readonly float Laenge, Tempo; public readonly bool Kai;
    public Bahn(Transform3D modul, float x0, float x1, float z0, float z1, float r, float tempo, bool kai)
    {
        _hx = (x1 - x0) / 2; _hz = (z1 - z0) / 2; _r = MathF.Min(r, _hz - 0.01f); _gx = 2 * (_hx - _r); _gz = 2 * (_hz - _r); _bogen = Mathf.Pi / 2 * _r;
        Ort = modul * new Transform3D(Basis.Identity, new Vector3((x0 + x1) / 2, 0, (z0 + z1) / 2)); Laenge = 2 * (_gx + _gz) + 4 * _bogen; Tempo = tempo; Kai = kai;
    }

    /// <summary>Punkt im Raum der Bahn. Vorn (großes z) geht es nach +x, dann nach −z und hinten zurück.</summary>
    public Vector2 Punkt(float s)
    {
        s %= Laenge; if (s < 0) s += Laenge;
        float a = _hx - _r, b = _hz - _r;
        Vector2 Ecke(float mx, float mz, float von) { float w = von + s / _r; return new(mx + MathF.Sin(w) * _r, mz + MathF.Cos(w) * _r); }
        if (s < _gx) return new(-a + s, _hz); s -= _gx;
        if (s < _bogen) return Ecke(a, b, 0); s -= _bogen;
        if (s < _gz) return new(_hx, b - s); s -= _gz;
        if (s < _bogen) return Ecke(a, -b, Mathf.Pi / 2); s -= _bogen;
        if (s < _gx) return new(a - s, -_hz); s -= _gx;
        if (s < _bogen) return Ecke(-a, -b, Mathf.Pi); s -= _bogen;
        if (s < _gz) return new(-_hx, -b + s); s -= _gz;
        return Ecke(-a, b, Mathf.Pi * 1.5f);
    }
}

public enum Art { Terminalzug, Sattelzug, Hubwagen3, Hubwagen4, Stapler, Kipper, Radlader }

/// <summary>Ein Fahrzeug auf seiner Bahn. „Ab“ ist die Stelle zur Zeit 0.</summary>
public sealed class Fahrt
{
    public required Bahn Bahn; public required float Ab; public required Art Art;
    public bool Beladen; public Containerlager.Typ Typ; public Color Lack; public Color Farbe1, Farbe2, Farbe3, Jacke, Helm; public int Haut;
}

public sealed class Modul { public int Nr, Mole, Spalte, Seite; public Transform3D Ort; public bool Belegt; public float X0 = -220, X1 = 220; }

/// <summary>Ein Schiff: am Kai, vor Anker oder unterwegs auf einem Weg.</summary>
public sealed class Schiffsplatz
{
    public required Schiffe.Riss Riss; public required int Variante; public Transform3D Ort; public Modul? Modul; public float MitteX;
    public Bahn? Weg; public float Ab; public Color Rumpf;
    public bool Gross => Riss == Schiffe.Gross;
}

public sealed class Kranplatz
{
    public required Kranmass Bau; public required Modul Modul; public required float X; public bool Hoch; public float Fahrweg, Phase, ZLand, ZSchiff, UeberSchiff; public Color Farbe1, Farbe2, Lack;
}

public readonly record struct Kasten(Containerlager.Typ Typ, Transform3D Ort, Color Lack, bool Verdeckt, int Modul, int Block, int Bucht);

/// <summary>
/// Rechnet aus drei Zahlen einen ganzen Hafen: Molen mit Kai auf beiden Seiten, dahinter Blöcke, dazu Schiffe, Krane und Fahrbahnen. Zeichnet nichts und läuft deshalb auch ohne Grafikkarte.
/// Ein Modul ist 440 m Kai mit allem dahinter. Es liegt im eigenen Raum wie die Ecke aus labor/modelle: x am Kai entlang, z zum Wasser, Kaikante bei z = 0.
/// </summary>
public sealed class Plan
{
    public const float Lang = 440, Becken = 440, Zeile = 27, BlockZ = -51.5f, Tief = 15.6f, Bucht = 12.75f, Halbe = 108.5f, Reihe = 2.6f;
    public const int Buchten = 14, Reihen = 6, Lagen = 5, Ladungen = 6;

    public Menge Menge { get; }
    public int Spalten { get; private set; }
    public int Molen { get; private set; }
    public int Zeilen { get; private set; }
    public float Tiefe { get; private set; }
    public float Breite { get; private set; }
    public float Laenge => Spalten * Lang;
    public List<Modul> Module { get; } = new();
    public List<Schiffsplatz> Schiffe_ { get; } = new();
    public List<Kranplatz> Krane { get; } = new();
    public List<Kasten> Lager { get; } = new();
    public List<Bahn> Bahnen { get; } = new();
    public List<Fahrt> Fahrten { get; } = new();
    public List<Vector3> Masten { get; } = new();
    /// <summary>Ladung je Schiffsart und Variante. Schiffe mit derselben Variante teilen sich die Daten auf der Grafikkarte.</summary>
    public Dictionary<(bool Gross, int Variante), Containerlager> Ladung { get; } = new();
    public int AufSchiffen { get; private set; }
    public int Decke { get; private set; }
    public float MolenZ(int p) => (p - (Molen - 1) / 2f) * (Breite + Becken);
    public float Halb => Molen * (Breite + Becken) / 2;

    public Plan(Menge menge)
    {
        Menge = menge;
        var z = new Random(4711 + menge.Container + menge.Fahrzeuge * 3 + menge.Schiffe * 7);
        int gross = Math.Max(1, Mathf.RoundToInt(menge.Schiffe * 0.25f)), klein = menge.Schiffe - gross;
        int fahrend = Math.Max(1, menge.Schiffe / 10), anker = menge.Schiffe / 5;
        int grossDraussen = Mathf.RoundToInt((fahrend + anker) * 0.25f), grossKai = gross - grossDraussen, kleinKai = klein - (fahrend + anker - grossDraussen);
        int liegen = grossKai + (kleinKai + 1) / 2;
        // Möglichst wenig leere Plätze, dabei nicht zu lang und nicht zu breit
        (Spalten, Molen) = (from c in Enumerable.Range(2, 6) let p = (liegen + 2 * c - 1) / (2 * c) orderby 2 * c * p - liegen + 2.5f * MathF.Abs(MathF.Log(c * Lang / (p * (300 + Becken)) / 1.1f)) select (c, p)).First();
        int plaetze = 2 * Spalten * Molen;

        // Schiffe tragen höchstens die Hälfte aller Container. Dafür sinkt notfalls die Stapelhöhe an Deck
        for (Decke = 9; ; Decke--)
        {
            Ladung.Clear();
            for (int v = 0; v < Ladungen; v++) foreach (bool g in new[] { false, true })
            {
                var l = new Containerlager(); int decke = Decke;
                Schiffe.Belade(g ? Schiffe.Gross : Schiffe.Klein, l, Transform3D.Identity, 31 + v * 7, (f, i) => Math.Max(1, decke - (f + v) % 3), g && v % 2 == 0 ? r => r.NextDouble() < 0.5 ? 0 : Gestaltungen.Ziehe(r, false) : null);
                Ladung[(g, v)] = l;
            }
            AufSchiffen = Enumerable.Range(0, gross).Sum(i => Ladung[(true, i % Ladungen)].Anzahl) + Enumerable.Range(0, klein).Sum(i => Ladung[(false, i % Ladungen)].Anzahl);
            if (AufSchiffen <= menge.Container / 2 || Decke == 1) break;
            foreach (var l in Ladung.Values) l.Free();
        }
        int lager = menge.Container - AufSchiffen;
        if (lager < 0) throw new InvalidOperationException("Die Schiffe tragen mehr Container als erlaubt.");
        float jeZeile = 2 * Buchten * Reihen * 3.7f;
        Zeilen = Math.Clamp(Mathf.CeilToInt(lager / (plaetze * jeZeile)), 2, 7);
        Tiefe = -BlockZ + Zeile * (Zeilen - 1) + Tief + 2.85f + 6;
        Breite = Mathf.Ceil((2 * Tiefe + 6) / 110) * 110;

        for (int s = 0; s < Spalten; s++) for (int p = 0; p < Molen; p++) for (int seite = 0; seite < 2; seite++)
        {
            var ort = new Vector3((s + 0.5f) * Lang, 0, MolenZ(p) + (seite == 0 ? Breite / 2 : -Breite / 2));
            Module.Add(new Modul { Nr = Module.Count, Mole = p, Spalte = s, Seite = seite, Ort = new Transform3D(new Basis(Vector3.Up, seite == 0 ? 0 : Mathf.Pi), ort) });
        }
        Schiffe_Setzen(z, gross, klein, grossKai, kleinKai, fahrend);
        Lagern(z, lager);
        Fahren(z);
    }

    private static readonly Color[] Rumpffarben = { new(0.0f, 0.215f, 0.13f), new(0.20f, 0.29f, 0.34f), new(0.10f, 0.48f, 0.46f), new(0.42f, 0.10f, 0.08f), new(0.06f, 0.14f, 0.32f), new(0.16f, 0.17f, 0.18f), new(0.55f, 0.30f, 0.08f) };

    private void Schiffe_Setzen(Random z, int gross, int klein, int grossKai, int kleinKai, int fahrend)
    {
        int ng = 0, nk = 0;
        Schiffsplatz Neu(bool g) { int n = g ? ng++ : nk++; return new Schiffsplatz { Riss = g ? Schiffe.Gross : Schiffe.Klein, Variante = n % Ladungen, Rumpf = Rumpffarben[(n * 3 + (g ? 1 : 2)) % Rumpffarben.Length] }; }
        // Große Schiffe verteilt auf den ganzen Hafen, die Feeder zu zweit auf dem Rest
        var folge = Module.OrderBy(m => (m.Nr * 7 + 3) % Module.Count + m.Nr / 1000f).ToList();
        int kai = 0;
        foreach (var m in folge)
        {
            if (kai < grossKai) { kai++; Anlegen(Neu(true), m, 0); }
            else for (int i = 0; i < 2 && kleinKai > 0; i++) { kleinKai--; Anlegen(Neu(false), m, i == 0 ? -103 : 103); }
        }
        void Anlegen(Schiffsplatz s, Modul m, float x)
        {
            s.Modul = m; s.MitteX = x; m.Belegt = true;
            s.Ort = m.Ort * new Transform3D(Basis.Identity, new Vector3(x, Mass.Wasser - s.Riss.T, (s.Gross ? 2.5f : 2.3f) + s.Riss.B / 2));
            Schiffe_.Add(s);
        }
        // Draußen: ein Teil fährt im Kreis, der Rest liegt innen vor Anker
        int rest = gross - ng + klein - nk, ankern = rest - fahrend, spalten = Math.Max(1, Mathf.CeilToInt(MathF.Sqrt(ankern * 0.6f))), zeilen = Math.Max(1, (ankern + spalten - 1) / spalten);
        float x0 = Laenge + 170, bx = spalten * 520 + 260, bz = MathF.Max(zeilen * 420 + 300, fahrend * 520 - bx);
        var weg = new Bahn(Transform3D.Identity, x0, x0 + bx, -bz / 2, bz / 2, 240, 5.5f, false);
        for (int i = 0; i < rest; i++)
        {
            var s = Neu(gross - ng > 0 && (i % 4 == 1 || klein - nk == 0));
            if (i < fahrend) { s.Weg = weg; s.Ab = weg.Laenge * i / fahrend; }
            else { int k = i - fahrend; s.Ort = new Transform3D(new Basis(Vector3.Up, 0.5f + 0.1f * (float)(z.NextDouble() - 0.5)), new Vector3(x0 + 390 + k % spalten * 520, Mass.Wasser - s.Riss.T, (k / spalten - (zeilen - 1) / 2f) * 420)); }
            Schiffe_.Add(s);
        }
        // Krane: über jedem Schiff am Kai, nie vor Deckshaus oder Schornstein, dort käme der Ausleger zu nah
        foreach (var m in Module)
        {
            var orte = new List<(float X, Schiffsplatz? S)>();
            foreach (var s in Schiffe_.Where(s => s.Modul == m).OrderBy(s => s.MitteX))
            {
                int ziel = s.Gross ? 4 : 2; float vor = -999; int n = 0;
                var felder = s.Riss.Felder.Where(f => MathF.Abs(f - s.Riss.Haus) > 27 && MathF.Abs(f - s.Riss.Kamin) > 24 && MathF.Abs(f + s.MitteX) < 180).OrderBy(f => f).ToArray();
                float abstand = (felder[^1] - felder[0]) / ziel;
                foreach (float f in felder) if (n < ziel && f + s.MitteX - vor > MathF.Max(40, abstand) && (orte.Count == 0 || f + s.MitteX - orte[^1].X > 40)) { vor = f + s.MitteX; orte.Add((vor, s)); n++; }
            }
            if (orte.Count == 0) orte.AddRange(new (float, Schiffsplatz?)[] { (-90, null), (70, null) });
            foreach (var (x, s) in orte)
            {
                int n = Krane.Count; bool hoch = s == null || n % 7 == 5;
                var bau = s is { Gross: true } ? Kranmass.Gross : n % 3 == 0 ? Kranmass.Klein : Kranmass.Mittel;
                float ladung = s == null ? 30 : Mass.Wasser - s.Riss.T + s.Riss.D + s.Riss.Luke + Decke * Containermodell.Hoch;
                Krane.Add(new Kranplatz
                {
                    Bau = bau, Modul = m, X = x, Hoch = hoch, Fahrweg = n % 3 == 1 ? 4 : 0, Phase = (float)z.NextDouble() * 100, ZLand = n % 2 == 0 ? 7.1f : -0.5f,
                    ZSchiff = s == null ? 30 : 18.5f + 2.4f + s.Riss.B * (0.25f + 0.5f * (float)z.NextDouble()), UeberSchiff = MathF.Min(bau.Unter, ladung + 3.4f + Containermodell.Hoch),
                    Farbe1 = m.Mole % 3 == 0 ? new Color(0.72f, 0.07f, 0.045f) : m.Mole % 3 == 1 ? new Color(0.03f, 0.17f, 0.42f) : new Color(0.02f, 0.29f, 0.15f), Farbe2 = new Color(0.84f, 0.85f, 0.84f), Lack = Containerlager.Lack(Gestaltungen.Ziehe(z, false), (float)z.NextDouble()),
                });
            }
        }
        foreach (var m in Module)
        {
            // Am Kopf der Mole beginnt 1,95 m vor der Kante die Mauer
            if (m.Spalte == Spalten - 1) { if (m.Seite == 0) m.X1 = 218.05f; else m.X0 = -218.05f; }
            for (int r = 0; r < Zeilen; r += 2) foreach (float x in new[] { 0f, 220f })
                if (x == 0 || m.Spalte + (m.Seite == 0 ? 1 : -1) is int q && q >= 0 && q < Spalten) Masten.Add(m.Ort * new Vector3(x, 0, BlockZ - 8 - r * Zeile));
        }
    }

    /// <summary>Füllt die Blöcke auf genau die verlangte Zahl. Jede Bucht hat eine Containerart, die Höhen schwanken.</summary>
    private void Lagern(Random z, int ziel)
    {
        int buchten = Module.Count * Zeilen * 2 * Buchten;
        var art = new Containerlager.Typ[buchten]; var hoch = new int[buchten * Reihen];
        double mittel = (double)ziel / (buchten * Reihen); long summe = 0;
        int Zaehlt(int b) => art[b] == Containerlager.Typ.Normal20 ? 2 : 1;
        for (int b = 0; b < buchten; b++)
        {
            int block = b / Buchten;
            art[b] = block % 9 == 4 ? Containerlager.Typ.Kuehl40 : z.Next(12) == 0 ? Containerlager.Typ.Normal20 : z.NextDouble() < 0.62 ? Containerlager.Typ.Hoch40 : Containerlager.Typ.Normal40;
            double stand = mittel + (z.NextDouble() - 0.5) * 3;
            for (int r = 0; r < Reihen; r++) summe += (hoch[b * Reihen + r] = Math.Clamp((int)Math.Round(stand + (z.NextDouble() - 0.5) * 2), 0, Lagen)) * Zaehlt(b);
        }
        if (ziel > (long)buchten * Reihen * Lagen) throw new InvalidOperationException("Der Platz reicht nicht für alle Container.");
        while (summe != ziel)
        {
            int i = z.Next(hoch.Length), b = i / Reihen, j = Zaehlt(b);
            if (summe < ziel && hoch[i] < Lagen && summe + j <= ziel) { hoch[i]++; summe += j; } else if (summe > ziel && hoch[i] > 0) { hoch[i]--; summe -= j; }
        }
        for (int b = 0; b < buchten; b++)
        {
            int block = b / Buchten, spalte = b % Buchten; var m = Module[block / (2 * Zeilen)]; int zeile = block / 2 % Zeilen, haelfte = block % 2;
            float x = (haelfte == 0 ? -Halbe : Halbe) + (spalte - (Buchten - 1) / 2f) * Bucht, h = Containerlager.Hoehe(art[b]); bool kuehl = art[b] == Containerlager.Typ.Kuehl40, kurz = art[b] == Containerlager.Typ.Normal20;
            for (int r = 0; r < Reihen; r++) for (int l = 0; l < hoch[b * Reihen + r]; l++) foreach (float dx in kurz ? new[] { -3.07f, 3.07f } : new[] { 0f })
            {
                // Niemand setzt auf den Millimeter ab
                float dreh = (float)(z.NextDouble() - 0.5) * 0.004f + (kuehl || z.Next(2) == 0 ? Mathf.Pi : 0);
                var ort = new Vector3(x + dx + (float)(z.NextDouble() - 0.5) * 0.05f, l * h, BlockZ - zeile * Zeile - (r + 0.5f) * Reihe + (float)(z.NextDouble() - 0.5) * 0.04f);
                Lager.Add(new(art[b], m.Ort * new Transform3D(new Basis(Vector3.Up, dreh), ort), Containerlager.Lack(Gestaltungen.Ziehe(z, kuehl), (float)z.NextDouble()), l < hoch[b * Reihen + r] - 1, m.Nr, block, spalte));
            }
        }
    }

    private void Fahren(Random z)
    {
        foreach (var m in Module)
        {
            Bahnen.Add(new Bahn(m.Ort, -210, 210, -43.3f, -11.4f, 11, 7.5f, true));
            Bahnen.Add(new Bahn(m.Ort, -201, 201, -37.6f, -19, 9, 6.5f, true));
            for (int r = 0; r < Zeilen; r++) foreach (int s in new[] { -1, 1 })
            {
                float vorn = BlockZ - r * Zeile + 2.85f, h = Buchten * Bucht / 2 + 9;
                Bahnen.Add(new Bahn(m.Ort, s * Halbe - h, s * Halbe + h, vorn - Tief - 5.7f, vorn, 9, 5.5f, false));
            }
        }
        // Verteilt nach Länge, der Rest geht an die Bahnen mit dem größten Abstand
        float ganz = Bahnen.Sum(b => b.Laenge); var zahl = Bahnen.Select(b => (int)(Menge.Fahrzeuge * b.Laenge / ganz)).ToArray();
        for (int fehlt = Menge.Fahrzeuge - zahl.Sum(); fehlt > 0; fehlt--) { int i = Enumerable.Range(0, zahl.Length).MaxBy(k => Bahnen[k].Laenge / (zahl[k] + 1)); zahl[i]++; }
        var zugfarben = new[] { new Color(0.86f, 0.865f, 0.85f), new Color(0.88f, 0.55f, 0.04f), new Color(0.72f, 0.07f, 0.045f), new Color(0.03f, 0.17f, 0.42f) };
        var kunden = new[] { new Color(0.05f, 0.36f, 0.42f), new Color(0.55f, 0.08f, 0.06f), new Color(0.80f, 0.80f, 0.78f), new Color(0.10f, 0.20f, 0.45f), new Color(0.12f, 0.35f, 0.16f), new Color(0.85f, 0.50f, 0.05f) };
        for (int b = 0; b < Bahnen.Count; b++)
        {
            float ab = (float)z.NextDouble() * 50;
            for (int i = 0; i < zahl[b]; i++)
            {
                double w = z.NextDouble();
                var art = Bahnen[b].Kai ? w < 0.68 ? Art.Terminalzug : w < 0.93 ? Art.Hubwagen3 : w < 0.97 ? Art.Kipper : Art.Radlader : w < 0.42 ? Art.Sattelzug : w < 0.62 ? Art.Terminalzug : w < 0.82 ? Art.Hubwagen4 : Art.Stapler;
                var modell = Fuhrpark.Modell(art); bool traegt = art is Art.Terminalzug or Art.Sattelzug or Art.Hubwagen3 or Art.Hubwagen4;
                Fahrten.Add(new Fahrt
                {
                    Bahn = Bahnen[b], Ab = ab + Bahnen[b].Laenge * i / zahl[b], Art = art, Beladen = traegt && z.NextDouble() < 0.7, Typ = z.NextDouble() < 0.65 ? Containerlager.Typ.Hoch40 : Containerlager.Typ.Normal40,
                    Lack = Containerlager.Lack(Gestaltungen.Ziehe(z, false), (float)z.NextDouble()), Farbe1 = art == Art.Terminalzug ? zugfarben[z.Next(4)] : art == Art.Sattelzug ? kunden[z.Next(6)] : modell.Farben[0], Farbe2 = modell.Farben[1], Farbe3 = modell.Farben[2],
                    Jacke = new[] { Mensch.Orange, Mensch.Gelb, Mensch.Blau, Mensch.Rot }[z.Next(4)], Helm = new[] { Mensch.HelmGelb, Mensch.HelmWeiss, Mensch.HelmBlau }[z.Next(3)], Haut = z.Next(4),
                });
            }
        }
    }

    // ---------------------------------------------------------------- Prüfung ohne Bild

    /// <summary>Zählt nach und sucht Überschneidungen. Gibt die Zahl der Fehler zurück.</summary>
    public int Pruefe(Action<string> sage)
    {
        int fehler = 0; void Muss(bool gut, string was) { if (!gut) { fehler++; sage("FEHLER " + was); } }
        int auf = Schiffe_.Sum(s => Ladung[(s.Gross, s.Variante)].Anzahl);
        Muss(Lager.Count + auf == Menge.Container, $"Container {Lager.Count + auf} statt {Menge.Container}");
        Muss(Schiffe_.Count == Menge.Schiffe, $"Schiffe {Schiffe_.Count} statt {Menge.Schiffe}");
        Muss(Fahrten.Count == Menge.Fahrzeuge, $"Fahrzeuge {Fahrten.Count} statt {Menge.Fahrzeuge}");
        // Container: keine zwei am selben Platz, keiner in der Luft
        var plaetze = Lager.Select(k => (Mathf.RoundToInt(k.Ort.Origin.X * 2), Mathf.RoundToInt(k.Ort.Origin.Y * 10), Mathf.RoundToInt(k.Ort.Origin.Z))).ToHashSet();
        Muss(plaetze.Count == Lager.Count, $"{Lager.Count - plaetze.Count} Container am selben Platz");
        // Abstand auf einer Bahn: Mitte zu Mitte, der längste Zug misst rund 17 m
        float eng = Fahrten.GroupBy(f => f.Bahn).Min(g => g.Count() < 2 ? 999 : g.Key.Laenge / g.Count());
        Muss(eng > 21, $"Fahrzeuge nur {eng:0.0} m auseinander");
        // Bahnen gegen Bahnen, Masten, Kranbeine und Blöcke, für ein Modul mit den Nachbarn
        var erstes = Module.First(m => m.Spalte == 0 && m.Seite == 0); var nah = new List<(Vector2 P, int B)>(); var hinein = erstes.Ort.AffineInverse(); int nr = 0;
        foreach (var b in Bahnen) { nr++; if ((hinein * b.Ort.Origin).Length() > 900) continue; for (float s = 0; s < b.Laenge; s += 2) { var p = hinein * (b.Ort * new Vector3(b.Punkt(s).X, 0, b.Punkt(s).Y)); nah.Add((new(p.X, p.Z), nr)); } }
        float bahn = 99; foreach (var (p, a) in nah) if (MathF.Abs(p.X) < 230 && p.Y > -Tiefe) foreach (var (q, c) in nah) if (a != c) bahn = MathF.Min(bahn, p.DistanceTo(q));
        Muss(bahn > 5.2f, $"zwei Bahnen nur {bahn:0.0} m auseinander");
        foreach (var o in Masten) { var p = hinein * o; float d = nah.Min(n => n.P.DistanceTo(new(p.X, p.Z))); Muss(d > 4.2f, $"Mast nur {d:0.0} m neben einer Bahn"); }
        foreach (var (p, _) in nah) for (int r = 0; r < Zeilen; r++) foreach (int s in new[] { -1, 1 })
        {
            float dx = MathF.Abs(p.X - s * Halbe) - Buchten * Bucht / 2, dz = MathF.Abs(p.Y - (BlockZ - r * Zeile - Tief / 2)) - Tief / 2;
            if (MathF.Sqrt(MathF.Pow(MathF.Max(dx, 0), 2) + MathF.Pow(MathF.Max(dz, 0), 2)) < 2.7f) { Muss(false, "eine Bahn streift einen Block"); goto weiter; }
        }
        weiter:
        foreach (var g in Krane.GroupBy(k => k.Modul)) { var x = g.OrderBy(k => k.X).ToList(); for (int i = 1; i < x.Count; i++) Muss(x[i].X - x[i - 1].X - x[i].Fahrweg - x[i - 1].Fahrweg > 2 * Kranmass.HalbBreite + 1, $"zwei Krane nur {x[i].X - x[i - 1].X:0.0} m auseinander"); foreach (var k in x) Muss(MathF.Abs(k.X) + k.Fahrweg + Kranmass.HalbBreite < 198, "ein Kran steht in der Wende"); }
        // Schiffe gegeneinander, an allen Stellen des Wegs
        var kreise = new List<(Vector2 A, Vector2 B, float R)>();
        foreach (var s in Schiffe_.Where(s => s.Weg == null)) { var v = s.Ort.Basis.X * (s.Riss.L / 2 - s.Riss.B / 2); var o = s.Ort.Origin; kreise.Add((new(o.X - v.X, o.Z - v.Z), new(o.X + v.X, o.Z + v.Z), s.Riss.B / 2)); }
        static float Strecken(Vector2 a, Vector2 b, Vector2 c, Vector2 d) { float m = 1e9f; for (int i = 0; i <= 20; i++) { var p = a.Lerp(b, i / 20f); m = MathF.Min(m, p.DistanceTo(Geometry2D.GetClosestPointToSegment(p, c, d))); p = c.Lerp(d, i / 20f); m = MathF.Min(m, p.DistanceTo(Geometry2D.GetClosestPointToSegment(p, a, b))); } return m; }
        for (int i = 0; i < kreise.Count; i++) for (int j = 0; j < i; j++) { float d = Strecken(kreise[i].A, kreise[i].B, kreise[j].A, kreise[j].B) - kreise[i].R - kreise[j].R; Muss(d > 5, $"zwei Schiffe nur {d:0} m auseinander"); }
        var faehrt = Schiffe_.Where(s => s.Weg != null).ToList();
        if (faehrt.Count > 0)
        {
            var w = faehrt[0].Weg!; if (faehrt.Count > 1) Muss(w.Laenge / faehrt.Count > 430, $"fahrende Schiffe nur {w.Laenge / faehrt.Count:0} m auseinander");
            for (float s = 0; s < w.Laenge; s += 25) { var p = w.Punkt(s) + new Vector2(w.Ort.Origin.X, w.Ort.Origin.Z); foreach (var k in kreise) { float d = p.DistanceTo(Geometry2D.GetClosestPointToSegment(p, k.A, k.B)) - k.R; Muss(d > 60, $"der Weg der Schiffe führt {d:0} m an einem anderen vorbei"); } }
        }
        sage($"{Menge.Name}: {Lager.Count} Container im Lager, {auf} auf Schiffen, {Fahrten.Count} Fahrzeuge auf {Bahnen.Count} Bahnen (mindestens {eng:0} m Abstand), {Schiffe_.Count} Schiffe ({Schiffe_.Count(s => s.Gross)} große, {Schiffe_.Count(s => s.Modul != null)} am Kai, {faehrt.Count} fahren), {Krane.Count} Krane, {Module.Count} Kaiabschnitte, {Molen} Molen {Laenge:0} × {Breite:0} m, Fehler: {fehler}");
        return fehler;
    }
}
