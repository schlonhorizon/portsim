using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Portsim.Simulation;

namespace Portsim.Bild;

/// <summary>
/// Alles, was im Hafen fest steht: Kai, Flächen, Straßen, Tore, Gebäude, Masten und Laternen.
/// Ändert sich der Plan, wird nur neu gezeichnet, was sich geändert hat.
/// </summary>
public partial class Hafenbau : Node3D
{
    private const float Masthoehe = 30, Kaitiefe = 14, Kaiueberstand = Hafen.Kaihoehe / 1000f;

    private sealed class Teil(object stand, Node3D knoten)
    {
        public readonly object Stand = stand;
        public readonly Node3D Knoten = knoten;
        public readonly List<(Light3D Licht, float Staerke)> Lichter = new();
        public bool Da = true;
    }

    private sealed record Schranke(int Werk, Node3D Baum) { public float Offen; }

    private Karte _karte;
    private readonly ShaderMaterial _leuchte = null!, _lack = null!, _platte = null!, _asphalt = null!, _spuren = null!, _linien = null!;
    private readonly Dictionary<(Werkart, int), Teil> _teile = new();
    private readonly List<Schranke> _schranken = new();
    private ArrayMesh _mast = null!, _laterne = null!, _tor = null!, _baum = null!, _haus = null!;
    private Hafenplan _plan = null!;
    private int[] _hoehen = [];
    private float _an;

    public Hafenbau() : this(null!, null!) { }

    public Hafenbau(Karte karte, ShaderMaterial leuchte)
    {
        _karte = karte;
        if (karte == null) return;
        _leuchte = leuchte;
        _lack = Stoff("lack");
        _platte = Belag(1, 1);
        _asphalt = Belag(0, 2);
        _spuren = Belag(0, 3);
        _linien = Stoff("marke");
        _linien.SetShaderParameter("stufe", 4f);
        ArrayMesh Netz(Action<Bauer> bau) { var b = new Bauer(); bau(b); return b.Netz(_lack, _leuchte); }
        _mast = Netz(b => Modelle.Lichtmast(b, Masthoehe));
        _laterne = Netz(Modelle.Laterne);
        _tor = Netz(b =>
        {
            Modelle.Tor(b);
            b.Kasten(-4.75f, 0.6f, 5.6f, 0.4f, 1.2f, 0.5f, new Color(0.80f, 0.60f, 0.12f)); // Fuß der Schranke
        });
        _baum = Netz(Modelle.Schranke);
        _haus = Netz(Betriebsgebaeude);
    }

    internal static ShaderMaterial Stoff(string name) => new() { Shader = GD.Load<Shader>($"res://shader/{name}.gdshader") };

    private static ShaderMaterial Belag(int art, float stufe)
    {
        var m = Stoff("belag");
        m.SetShaderParameter("art", art);
        m.SetShaderParameter("stufe", stufe);
        return m;
    }

    // ------------------------------------------------------------ Planwechsel

    /// <summary>Alles wegräumen: Es geht mit einem anderen Hafen weiter, und dort hat dieselbe Nummer ein anderes Bauwerk.</summary>
    public void Wechsle(Karte karte)
    {
        (_karte, _hoehen) = (karte, []);
        foreach (var (schluessel, t) in _teile.ToArray()) Weg(schluessel, t);
    }

    /// <summary>Gleicht das Bild mit dem Plan ab. Was gleich geblieben ist, bleibt stehen.</summary>
    /// <returns>Hat sich das Gelände geändert?</returns>
    public bool Baue(Hafenplan plan)
    {
        _plan = plan;
        bool gelaende = !_hoehen.AsSpan().SequenceEqual(plan.Hoehen);
        _hoehen = plan.Hoehen;
        foreach (var t in _teile.Values) t.Da = false;
        foreach (var k in plan.Kais)
        {
            var mauer = plan.Kais.Where(b => b.Werk == k.Werk).ToArray();
            if (k != mauer[0]) continue;
            Setze(Werkart.Kaimauer, k.Werk, string.Join(' ', mauer.Select(b => $"{b.Von} {b.Bis}")), t =>
            {
                for (int i = 0; i < mauer.Length; i++)
                {
                    var stueck = new Node3D();
                    t.Knoten.AddChild(stueck);
                    Kai(stueck, mauer[i], i + 1 < mauer.Length ? mauer[i + 1] : null);
                }
            });
        }
        foreach (var f in plan.Terminals) Setze(Werkart.Terminal, f.Werk, f.Werk, t => Flaeche(t.Knoten, f.Rand));
        foreach (var v in plan.Bloecke)
        {
            if (v.Teil != 0) continue;
            var alle = plan.Bloecke.Where(b => b.Werk == v.Werk).ToArray();
            Setze(Werkart.Containerlager, v.Werk, (v.Name, alle.Length), t => { foreach (var b in alle) Block(t.Knoten, b); });
        }
        foreach (var w in plan.Werke)
        {
            if (w.Art == Werkart.Licht) Setze(w.Art, w.Nr, (gelaende ? new object() : 0, w.Laterne), t => Leuchte(t, w));
            if (w.Art == Werkart.Gebaeude) Setze(w.Art, w.Nr, w.Nr, t => t.Knoten.AddChild(new MeshInstance3D { Mesh = _haus, Position = Ort(w.Punkt(0)) }));
        }
        foreach (var tor in plan.Tore) Setze(Werkart.Tor, tor.Werk, tor.Werk, t => Tor(t, tor));
        // Außerhalb der Karte laufen die Straßen kilometerweit weiter. Daran ändert ein Umbau nichts, also ist das ein eigenes Teil.
        int arm = 0;
        foreach (var s in plan.Netz.Strassen)
            foreach (var (rand, andere) in new[] { (s.Von, s.Nach), (s.Nach, s.Von) })
            {
                var k = plan.Netz.Knoten[rand];
                if (!k.Rand) continue;
                var (dx, dy) = s.Mitte is { } m ? m.Richtung(rand == s.Von ? 0 : m.Laenge) : new Linie([(plan.Netz.Knoten[s.Von].X, plan.Netz.Knoten[s.Von].Y), (plan.Netz.Knoten[s.Nach].X, plan.Netz.Knoten[s.Nach].Y)]).Richtung(0);
                if (rand == s.Von) (dx, dy) = (-dx, -dy);
                Setze(Werkart.Strasse, --arm, (k.X, k.Y, dx, dy, s.Beide), t => Draussen(t.Knoten, Meter((k.X, k.Y)), new Vector2(dx, dy) / 1000f, s.Beide));
            }
        // Straßen, Haltebuchten und alles, was darauf gemalt ist, hängen zusammen. Ihr Stand ist eine Zahlenreihe, die sich leicht vergleichen lässt.
        var stand = Strassenstand();
        if (gelaende || !_teile.TryGetValue((Werkart.Strasse, 0), out var alt) || !((int[])alt.Stand).AsSpan().SequenceEqual(stand)) Setze(Werkart.Strasse, 0, stand, t => Strassen(t.Knoten));
        else alt.Da = true;
        foreach (var (schluessel, t) in _teile.Where(t => !t.Value.Da).ToArray()) Weg(schluessel, t);
        return gelaende;
    }

    private void Setze(Werkart art, int nr, object stand, Action<Teil> bau)
    {
        if (_teile.TryGetValue((art, nr), out var alt))
        {
            if (alt.Stand.Equals(stand)) { alt.Da = true; return; }
            Weg((art, nr), alt);
        }
        var t = new Teil(stand, new Node3D());
        AddChild(t.Knoten);
        bau(t);
        foreach (var (licht, staerke) in t.Lichter) Schalte(licht, staerke);
        _teile[(art, nr)] = t;
    }

    private void Weg((Werkart, int Nr) schluessel, Teil t)
    {
        _schranken.RemoveAll(s => s.Werk == schluessel.Nr);
        t.Knoten.QueueFree();
        _teile.Remove(schluessel);
    }

    private int[] Strassenstand()
    {
        var s = new List<int>();
        foreach (var k in _plan.Netz.Knoten) { s.Add(k.X); s.Add(k.Y); }
        foreach (var r in _plan.Netz.Strassen) { s.AddRange([r.Von, r.Nach, r.Beide ? 1 : 0, r.Mitte?.Laenge ?? 0, r.Fahrweg, r.Schleife]); if (r.Mitte is { } m) { var (x, y) = m.Ort(m.Laenge / 3); s.AddRange([x, y]); } }
        foreach (var n in _plan.Netz.Spuren)
        {
            if (n.Neben is not { } neben) continue;
            var ((x0, y0), (x1, y1)) = (n.Linie.Punkt(0), n.Linie.Punkt(n.Linie.Punkte - 1));
            s.AddRange([x0, y0, x1, y1, neben.Halt, n.Laenge]);
        }
        foreach (var p in _plan.Staende) { s.Add(p.Spur); s.Add(p.Uebergabe.X); s.Add(p.Uebergabe.Y); }
        foreach (var a in _plan.Abstellplaetze) s.Add(a.Spur);
        foreach (var t in _plan.Tore) { s.Add(t.Spur); s.Add(t.Halt); }
        foreach (var g in _plan.Gaenge) { s.Add(g.X); s.Add(g.Achse.Ex); }
        foreach (var b in _plan.Bloecke) s.Add(b.GasseY);
        return [.. s];
    }

    // ------------------------------------------------------------ Hilfsmittel

    private Vector3 Ort(float x, float y, float ueber = 0) => _karte.Grund(_plan, (long)(x * 1000), (long)(y * 1000), ueber);
    private Vector3 Ort((int X, int Y) p, float ueber = 0) => _karte.Grund(_plan, p.X, p.Y, ueber);

    private static void Zeige(Node3D an, Bauer b, Material m, Material? licht = null, bool schatten = true) =>
        an.AddChild(new MeshInstance3D { Mesh = b.Netz(m, licht), CastShadow = schatten ? GeometryInstance3D.ShadowCastingSetting.On : GeometryInstance3D.ShadowCastingSetting.Off });

    /// <summary>Ein ebenes Band entlang einer Mittellinie. Folgt dem Gelände und ist fein genug geteilt, um mit der Entfernung gleichmäßig zu steigen.</summary>
    private void Band(Bauer b, IReadOnlyList<Vector2> mitte, (float Quer, Color Farbe)[] profil, float schritt = 10)
    {
        var (vorher, jetzt) = (new Vector3[profil.Length], new Vector3[profil.Length]);
        var (ecken, farben) = (new Vector3[4], new Color[4]);
        bool erster = true;
        for (int i = 0; i + 1 < mitte.Count; i++)
        {
            Vector2 a = mitte[i], c = mitte[i + 1];
            int n = Mathf.Max(1, Mathf.CeilToInt((c - a).Length() / schritt));
            var r = (c - a).Normalized();
            // Am Knick zeigt der Rand dorthin, wo sich beide Stücke treffen
            var vor = i > 0 ? (a - mitte[i - 1]).Normalized() : r;
            for (int k = i == 0 ? 0 : 1; k <= n; k++)
            {
                var laengs = k == 0 ? (r + vor).Normalized() : k == n && i + 2 < mitte.Count ? (r + (mitte[i + 2] - c).Normalized()).Normalized() : r;
                Vector2 p = a.Lerp(c, (float)k / n), quer = new(laengs.Y, -laengs.X);
                for (int q = 0; q < profil.Length; q++) { var o = p + quer * profil[q].Quer; jetzt[q] = Ort(o.X, o.Y, 0.03f); }
                if (!erster)
                    for (int q = 0; q + 1 < profil.Length; q++)
                    {
                        (ecken[0], ecken[1], ecken[2], ecken[3]) = (vorher[q], vorher[q + 1], jetzt[q + 1], jetzt[q]);
                        (farben[0], farben[1], farben[2], farben[3]) = (profil[q].Farbe, profil[q + 1].Farbe, profil[q + 1].Farbe, profil[q].Farbe);
                        b.Viereck(ecken, farben);
                    }
                (vorher, jetzt, erster) = (jetzt, vorher, false);
            }
        }
    }

    private static (float, Color)[] Voll(float halb, Color f) => [(-halb, f), (halb, f)];

    private static Vector2 Meter((int X, int Y) p) => new(p.X / 1000f, p.Y / 1000f);
    private static List<Vector2> Punkte(Linie l) => Enumerable.Range(0, l.Punkte).Select(i => Meter(l.Punkt(i))).ToList();

    /// <summary>Ein Stück einer Linie, seitlich versetzt. An einer Geraden sind es zwei Punkte, in einer Kurve viele.</summary>
    private static List<Vector2> Stueck(Linie l, int von, int bis, float quer)
    {
        int teile = l.Punkte > 2 ? Mathf.Max(1, (bis - von) / 4_000) : 1;
        var p = new List<Vector2>(teile + 1);
        for (int i = 0; i <= teile; i++)
        {
            int s = von + (int)((long)(bis - von) * i / teile);
            var (dx, dy) = l.Richtung(s);
            p.Add(Meter(l.Ort(s)) + new Vector2(dy, -dx) / 1000f * quer);
        }
        return p;
    }

    private void Rahmen(Bauer b, Achse a, float x, float y, float hx, float hy, float halb, Color f)
    {
        Vector2 P(float px, float py) => Meter(a.Welt((long)(px * 1000), (long)(py * 1000)));
        foreach (float s in new[] { -1f, 1f })
        {
            Band(b, [P(x - hx, y + s * hy), P(x + hx, y + s * hy)], Voll(halb, f));
            Band(b, [P(x + s * hx, y - hy), P(x + s * hx, y + hy)], Voll(halb, f));
        }
    }

    // ----------------------------------------------------------------- Kaimauer

    private void Kai(Node3D an, Kaiplatz k, Kaiplatz? weiter)
    {
        // Der Knoten liegt am Anfang der Kante: x läuft an ihr entlang, das Land liegt bei -z
        an.Position = _karte.Ort(k.Von, 0);
        an.Quaternion = k.Achse.Dreh();
        var b = new Bauer();
        float lang = k.Laenge / 1000f;
        Color beton = new(0.60f, 0.59f, 0.55f), wand = new(0.42f, 0.41f, 0.38f), gummi = new(0.12f, 0.12f, 0.12f), stahl = new(0.30f, 0.31f, 0.32f), gelb = new(0.80f, 0.60f, 0.12f);
        int teile = Mathf.Max(1, Mathf.RoundToInt(lang / 10));
        float breit = lang / teile;
        for (int i = 0; i < teile; i++)
        {
            float x = (i + 0.5f) * breit;
            b.Kasten(x, -3.5f, -Kaitiefe / 2, breit, 13, Kaitiefe, wand);
            b.Kasten(x, 3.5f, -Kaitiefe / 2 + 0.05f, breit, 1.02f, Kaitiefe + 0.1f, beton);
            b.Kasten(x, 1.6f, 0.45f, 0.7f, 3.6f, 0.9f, gummi); // Fender
        }
        if (weiter != null && k.Achse.Quer(weiter.Achse) < 0)
        {
            // Knickt die Mauer vom Land weg, klafft dahinter ein Keil
            float winkel = (float)(weiter.Achse.Winkel() - k.Achse.Winkel());
            Vector3 ecke = new(lang, Kaiueberstand + 0.01f, 0), a = new(0, 0, -Kaitiefe), c = new(-Mathf.Sin(winkel) * Kaitiefe, 0, -Mathf.Cos(winkel) * Kaitiefe);
            b.Viereck(ecke, ecke + a, ecke + (a + c) / (1 + Mathf.Cos(winkel)), ecke + c, Vector3.Up, beton);
        }
        for (float x = Pollerabstand / 2; x < lang; x += Pollerabstand)
        {
            var p = new Vector3(x, Kaiueberstand, -1.4f);
            b.Walze(p, p + Vector3.Up * 0.45f, 0.24f, 0.2f, stahl, 10);
            b.Walze(p + Vector3.Up * 0.45f, p + Vector3.Up * 0.65f, 0.36f, 0.34f, stahl, 10);
        }
        b.Kasten(lang / 2, Kaiueberstand + 0.1f, -0.2f, lang, 0.2f, 0.3f, gelb);
        Zeige(an, b, _lack);
    }

    /// <summary>Poller stehen in diesem Abstand, der erste einen halben hinter dem Anfang der Mauer.</summary>
    public const float Pollerabstand = 15;

    // ------------------------------------------------------------------ Flächen

    /// <summary>
    /// Betonplatten auf einer beliebig geformten Fläche. Sie wird in Felder geschnitten, damit sie mit der Entfernung gleichmäßig steigt wie die Straßen darauf.
    /// </summary>
    private void Flaeche(Node3D an, (int X, int Y)[] rand)
    {
        const int feld = 10_000;
        var b = new Bauer();
        var form = rand.Select(Meter).ToArray();
        var kanten = rand.Select((p, i) => (A: p, B: rand[(i + 1) % rand.Length])).ToArray();
        int x0 = rand.Min(p => p.X) / feld - 1, x1 = rand.Max(p => p.X) / feld + 1, y0 = rand.Min(p => p.Y) / feld - 1, y1 = rand.Max(p => p.Y) / feld + 1;
        Vector3 P(Vector2 p) => _karte.Ort((long)(p.X * 1000), (long)(p.Y * 1000), Kaiueberstand + 0.03f);
        for (int j = y0; j <= y1; j++)
            for (int i = x0; i <= x1; i++)
            {
                (int X, int Y)[] ecken = [(i * feld, j * feld), ((i + 1) * feld, j * feld), ((i + 1) * feld, (j + 1) * feld), (i * feld, (j + 1) * feld)];
                bool geschnitten = false;
                foreach (var (p, q) in kanten)
                    geschnitten |= Math.Max(p.X, q.X) >= ecken[0].X && Math.Min(p.X, q.X) <= ecken[2].X && Math.Max(p.Y, q.Y) >= ecken[0].Y && Math.Min(p.Y, q.Y) <= ecken[2].Y;
                var quadrat = ecken.Select(Meter).ToArray();
                if (!geschnitten)
                {
                    if (Geometrie.Innen(rand, ecken[0].X, ecken[0].Y)) b.Viereck(P(quadrat[0]), P(quadrat[1]), P(quadrat[2]), P(quadrat[3]), Vector3.Up, Colors.Black);
                    continue;
                }
                foreach (var teil in Geometry2D.IntersectPolygons(quadrat, form))
                {
                    int[] dreiecke = Geometry2D.TriangulatePolygon(teil);
                    for (int d = 0; d + 2 < dreiecke.Length; d += 3)
                    {
                        Vector3 p = P(teil[dreiecke[d]]), q = P(teil[dreiecke[d + 1]]), r = P(teil[dreiecke[d + 2]]);
                        b.Viereck(p, q, r, r, Vector3.Up, Colors.Black);
                    }
                }
            }
        Zeige(an, b, _platte, schatten: false);
    }

    private void Block(Node3D an, Block b)
    {
        var marke = new Bauer();
        for (int i = 0; i < b.Buchten; i++)
            for (int r = 0; r < Simulation.Block.Reihen; r++)
                Rahmen(marke, b.Achse, b.BuchtX(i) / 1000f, b.ReiheY(r) / 1000f, 6.25f, 1.32f, 0.06f, Weiss);
        Zeige(an, marke, _linien, schatten: false);
        foreach (int ende in new[] { -1, 1 })
        {
            int x = b.BuchtX(ende < 0 ? 0 : b.Buchten - 1) + ende * 9_500, y = (b.ReiheY(0) + b.ReiheY(1)) / 2;
            an.AddChild(new Label3D
            {
                Text = (b.Name.StartsWith("Block ") ? b.Name[6..] : b.Name) + (b.Teil > 0 ? $" {b.Teil + 1}" : ""), FontSize = 256, PixelSize = 0.014f, Position = Ort(b.Achse.Welt(x, y), 0.16f), Rotation = new Vector3(-Mathf.Pi / 2, b.Achse.Winkel(), 0), Shaded = true, DoubleSided = false,
                HorizontalAlignment = ende < 0 ? HorizontalAlignment.Right : HorizontalAlignment.Left, Modulate = new Color(0.62f, 0.62f, 0.58f), OutlineSize = 0,
            });
        }
    }

    // ------------------------------------------------------------------ Straßen

    private static readonly Color Glatt = new(0, 0, 0), Reifen = new(1, 0, 0), Weiss = new(0.80f, 0.80f, 0.76f), Gelb = new(0.86f, 0.66f, 0.18f);
    private static readonly (float, Color)[] Reifenspur = [(-1.9f, Glatt), (-1.35f, Reifen), (-0.75f, Reifen), (-0.2f, Glatt), (0.2f, Glatt), (0.75f, Reifen), (1.35f, Reifen), (1.9f, Glatt)];
    private const float Hinaus = 6000; // so viele Meter läuft eine Straße am Kartenrand noch weiter

    private void Strassen(Node3D an)
    {
        Bauer asphalt = new(), spuren = new(), marke = new();
        var netz = _plan.Netz;
        var arme = new int[netz.Knoten.Count];
        var eigene = new bool[netz.Knoten.Count];      // hier treffen sich nur Fahrwege im Terminal, dort liegt schon Belag
        Array.Fill(eigene, true);
        for (int nr = 0; nr < netz.Strassen.Count; nr++)
        {
            var s = netz.Strassen[nr];
            foreach (int k in new[] { s.Von, s.Nach })
            {
                arme[k] += netz.Innen(nr) ? 10 : 1;
                if (s.Fahrweg == 0) for (int o = 0; o < eigene.Length; o++) if (netz.Gruppe(o) == netz.Gruppe(k)) eigene[o] = false;
            }
        }
        var neben = new List<List<Vector2>>[netz.Strassen.Count];
        foreach (var s in netz.Spuren)
            if (s.Neben is { } n)
                foreach (int an_ in new[] { n.Von, n.Nach }) (neben[netz.Spuren[an_].Strasse] ??= []).Add(Punkte(s.Linie));

        for (int nr = 0; nr < netz.Strassen.Count; nr++)
        {
            var s = netz.Strassen[nr];
            var (von, nach) = (netz.Knoten[s.Von], netz.Knoten[s.Nach]);
            var mitte = s.Mitte ?? new Linie([(von.X, von.Y), (nach.X, nach.Y)]);
            float halb = s.Beide ? Hafenplan.Strassenhalb / 1000f : Hafenplan.Einbahnhalb / 1000f;
            var (vorn, hinten) = netz.Halteabstand(nr);
            // In einer einfachen Ecke liegt nur die Kurve, in einer Kreuzung geht der Belag bis zur Mitte
            if (s.Fahrweg == 0) Band(asphalt, Stueck(mitte, arme[s.Von] == 2 ? vorn : 0, mitte.Laenge - (arme[s.Nach] == 2 ? hinten : 0), 0), Voll(halb, Glatt));
            if (netz.Innen(nr)) continue; // gehört ganz zur Kreuzung
            int ab = von.Rand ? 0 : vorn, bis = mitte.Laenge - (nach.Rand ? 0 : hinten);
            if (bis - ab < 500) continue;
            foreach (float rand in new[] { -halb + 0.25f, halb - 0.25f }) Randlinie(marke, mitte, ab, bis, rand, neben[nr]);
            if (!s.Beide) continue;
            for (int m = ab; m + 4_000 < bis; m += 12_000) Band(marke, Stueck(mitte, m, m + 4_000, 0), Voll(0.07f, Weiss));
        }
        foreach (var s in netz.Spuren)
        {
            if (s.Neben is { } n)
            {
                if (netz.Strassen[netz.Spuren[n.Von].Strasse].Fahrweg == 0) Band(asphalt, Punkte(s.Linie), Voll(2.1f, Glatt), 3);
                if (n.Von != n.Nach) Band(spuren, Punkte(s.Linie), Reifenspur, 3); // neben der Straße zeichnet unten ein durchgehender Streifen
                if (_plan.Staende.Any(p => p.Spur == s.Id)) continue;
                // Links und rechts vom Stellplatz eine Linie
                foreach (float q in new[] { -1.95f, 1.95f }) Band(marke, Stueck(s.Linie, n.Halt - 17_000 - (n.Plaetze - 1) * 18_000, n.Halt + 700, q), Voll(0.07f, Weiss));
                continue;
            }
            if (s.Kreuzung >= 0)
            {
                if (s.Wende && !s.Schleife) continue;
                if (!eigene[s.Kreuzung]) Band(asphalt, Punkte(s.Linie), Voll(2.4f, Glatt), 3);
                else Band(spuren, Punkte(s.Linie), Reifenspur, 3); // auf der freien Fläche zeigen die Reifenspuren, wo es langgeht
                continue;
            }
            // Dunkle Streifen, wo die Reifen laufen
            Band(spuren, Punkte(s.Linie), Reifenspur);
        }
        // Haltebuchten liegen auf einem durchgehenden Streifen neben der Straße
        foreach (var reihe in _plan.Bloecke.Select(b => b.Haltebuchten).Concat(_plan.Halden.Select(h => h.Haltebuchten)).Concat(_plan.Staende.Where(p => p.Spur >= 0).Select(p => new[] { p.Spur }))
                     .Concat(_plan.Abstellplaetze.Where(a => netz.Spuren[a.Spur].Neben is { } n && n.Von == n.Nach).Select(a => new[] { a.Spur })))
        {
            Spur erste = netz.Spuren[reihe[0]], letzte = netz.Spuren[reihe[^1]];
            Vector2[] streifen = [Meter(erste.Linie.Ort(erste.Neben!.EinBis)), Meter(letzte.Linie.Ort(letzte.Neben!.FreiBis))];
            if (netz.Strassen[netz.Spuren[erste.Neben.Von].Strasse].Fahrweg == 0) Band(asphalt, streifen, Voll(2.1f, Glatt));
            Band(spuren, streifen, Reifenspur);
        }
        foreach (var k in _plan.Staende)
        {
            if (k.Spur < 0) continue;
            var a = Achse.Von(netz.Spuren[netz.Spuren[k.Spur].Neben!.Von].Linie.Punkt(0), netz.Spuren[netz.Spuren[k.Spur].Neben!.Von].Linie.Punkt(1));
            var (x, y) = a.Hier(k.Uebergabe);
            Rahmen(marke, a, x / 1000f, y / 1000f, 8.5f, 2.3f, 0.12f, Gelb);
        }
        Quergaenge(marke);
        foreach (var t in _plan.Tore) Band(marke, [Quer(t, -1.8f), Quer(t, 1.8f)], Voll(0.25f, Weiss));

        Zeige(an, asphalt, _asphalt, schatten: false);
        Zeige(an, spuren, _spuren, schatten: false);
        Zeige(an, marke, _linien, schatten: false);
    }

    /// <summary>Die Straße hinter dem Kartenrand.</summary>
    private void Draussen(Node3D an, Vector2 ab, Vector2 r, bool beide)
    {
        Bauer asphalt = new(), spuren = new(), marke = new();
        float halb = (beide ? Hafenplan.Strassenhalb : Hafenplan.Einbahnhalb) / 1000f;
        var quer = new Vector2(r.Y, -r.X);
        List<Vector2> Entlang(float q) => [ab + quer * q, ab + quer * q + r * Hinaus];
        Band(asphalt, Entlang(0), Voll(halb, Glatt));
        foreach (float q in new[] { -halb + 0.25f, halb - 0.25f }) Band(marke, Entlang(q), Voll(0.07f, Weiss));
        foreach (float q in beide ? new[] { -Netz.Spurversatz / 1000f, Netz.Spurversatz / 1000f } : [0f]) Band(spuren, Entlang(q), Reifenspur);
        if (beide) for (float m = 8; m < Hinaus; m += 12) Band(marke, [ab + r * m, ab + r * (m + 4)], Voll(0.07f, Weiss));
        Zeige(an, asphalt, _asphalt, schatten: false);
        Zeige(an, spuren, _spuren, schatten: false);
        Zeige(an, marke, _linien, schatten: false);
    }

    private Vector2 Quer(Torplatz t, float quer)
    {
        var l = _plan.Netz.Spuren[t.Spur].Linie;
        var (dx, dy) = l.Richtung(t.Halt);
        return Meter(l.Ort(t.Halt)) + new Vector2(dy, -dx) / 1000f * quer + new Vector2(dx, dy) / 1000f * 0.5f;
    }

    /// <summary>Gestrichelte Wege, auf denen Reach Stacker die Gasse wechseln, mit Lücken an den Straßen dazwischen.</summary>
    private void Quergaenge(Bauer marke)
    {
        for (int g = 0; g < _plan.Gaenge.Length; g++)
        {
            int von = int.MaxValue, bis = int.MinValue;
            var strassen = new List<Querung>();
            for (int a = 0; a < _plan.Bloecke.Length; a++)
                for (int b = 0; b < _plan.Bloecke.Length; b++)
                    foreach (var (gang, querungen) in _plan.Verbindungen(a, b))
                    {
                        if (gang != g) continue;
                        (von, bis) = (Math.Min(von, _plan.Bloecke[a].GasseY), Math.Max(bis, _plan.Bloecke[a].GasseY));
                        strassen.AddRange(querungen);
                    }
            if (von > bis) continue; // Er verbindet noch keine zwei Gassen, also gibt es nichts zu malen
            var platz = _plan.Gaenge[g];
            foreach (int seite in new[] { -6_400, 6_400 })
                for (int y = von + 7_000; y + 2_000 < bis - 7_000; y += 5_000)
                    if (strassen.All(q => Math.Abs(q.Y - y - 1_000) > 8_000))
                        Band(marke, [Meter(platz.Achse.Welt(platz.X + seite, y)), Meter(platz.Achse.Welt(platz.X + seite, y + 2_000))], Voll(0.08f, Gelb));
        }
    }

    /// <summary>Randlinie einer Straße. Wo eine Nebenspur anschließt, ist sie gestrichelt.</summary>
    private void Randlinie(Bauer marke, Linie mitte, int von, int bis, float quer, List<List<Vector2>>? neben)
    {
        const int schritt = 2_000;
        int ab = von;
        void Strich(int a, int b)
        {
            if (b - a < 100) return;
            Band(marke, Stueck(mitte, a, b, quer), Voll(0.07f, Weiss));
        }
        bool Offen(Vector2 p)
        {
            foreach (var l in neben!)
                for (int i = 0; i + 1 < l.Count; i++)
                    if (Geometry2D.GetClosestPointToSegment(p, l[i], l[i + 1]).DistanceSquaredTo(p) < 2.1f * 2.1f) return true;
            return false;
        }
        if (neben != null)
            for (int i = 0; von + i * schritt < bis; i++)
            {
                int hier = von + i * schritt, weiter = Math.Min(bis, hier + schritt);
                if (!Offen(Stueck(mitte, hier, Math.Min(bis, hier + schritt), quer)[0])) continue;
                Strich(ab, i % 2 == 0 ? weiter : hier);
                ab = weiter;
            }
        Strich(ab, bis);
    }

    // ------------------------------------------------------------ Tore, Licht, Haus

    private void Tor(Teil t, Torplatz tor)
    {
        // Der Knoten liegt auf der Straßenmitte, wer hereinkommt, fährt nach +z
        var l = _plan.Netz.Spuren[tor.Spur].Linie;
        var (dx, dy) = l.Richtung(tor.Halt);
        var p = Meter(l.Ort(tor.Halt)) + new Vector2(-dy, dx) / 1000f * (Netz.Spurversatz / 1000f);
        t.Knoten.Position = Ort(p.X, p.Y);
        t.Knoten.Rotation = new Vector3(0, Mathf.Atan2(dx, -dy), 0);
        t.Knoten.AddChild(new MeshInstance3D { Mesh = _tor, Position = new Vector3(0, 0, -4) });
        Licht(t, t.Knoten, new SpotLight3D
        {
            Position = new Vector3(0, 5.4f, -4), RotationDegrees = new Vector3(-90, 0, 0), SpotRange = 16, SpotAngle = 75, SpotAttenuation = 0.8f, LightColor = new Color(0.88f, 0.94f, 1f),
            DistanceFadeEnabled = true, DistanceFadeBegin = 700, DistanceFadeLength = 200,
        }, 4);
        var baum = new MeshInstance3D { Mesh = _baum, Position = new Vector3(-4.5f, 1.05f, 1.6f) };
        t.Knoten.AddChild(baum);
        _schranken.Add(new Schranke(tor.Werk, baum));
    }

    private void Leuchte(Teil t, Bauwerk w)
    {
        t.Knoten.Position = Ort(w.Punkt(0));
        if (!w.Laterne)
        {
            t.Knoten.AddChild(new MeshInstance3D { Mesh = _mast });
            Licht(t, t.Knoten, new SpotLight3D
            {
                Position = Vector3.Up * (Masthoehe - 1.2f), RotationDegrees = new Vector3(-90, 0, 0), SpotRange = 110, SpotAngle = 72, SpotAngleAttenuation = 0.35f, SpotAttenuation = 0.45f,
                LightColor = new Color(1f, 0.90f, 0.74f), ShadowEnabled = true, ShadowBias = 0.06f, ShadowNormalBias = 1.5f,
                DistanceFadeEnabled = true, DistanceFadeBegin = 2200, DistanceFadeLength = 600, DistanceFadeShadow = 450, LightVolumetricFogEnergy = 0,
            }, 7);
            return;
        }
        t.Knoten.AddChild(new MeshInstance3D { Mesh = _laterne });
        // Der Arm zeigt zur nächsten Straße
        var (px, py) = w.Punkt(0);
        int nah = int.MaxValue;
        foreach (var s in _plan.Netz.Strassen)
        {
            var (von, nach) = (_plan.Netz.Knoten[s.Von], _plan.Netz.Knoten[s.Nach]);
            var mitte = s.Mitte ?? new Linie([(von.X, von.Y), (nach.X, nach.Y)]);
            var (stelle, weit) = mitte.Fuss(px, py);
            if (weit >= nah || weit == 0) continue;
            nah = weit;
            var (fx, fy) = mitte.Ort(stelle);
            t.Knoten.Rotation = new Vector3(0, Mathf.Atan2(px - fx, fy - py), 0);
        }
        Licht(t, t.Knoten, new SpotLight3D
        {
            Position = new Vector3(0, 9.2f, -2.5f), RotationDegrees = new Vector3(-90, 0, 0), SpotRange = 34, SpotAngle = 68, SpotAngleAttenuation = 0.6f, SpotAttenuation = 0.9f,
            LightColor = new Color(1f, 0.86f, 0.66f), DistanceFadeEnabled = true, DistanceFadeBegin = 900, DistanceFadeLength = 300, LightVolumetricFogEnergy = 0,
        }, 7);
    }

    /// <summary>Zwei Geschosse, abends brennt in einigen Fenstern Licht.</summary>
    private static void Betriebsgebaeude(Bauer haus)
    {
        Color putz = new(0.70f, 0.68f, 0.62f), dach = new(0.30f, 0.31f, 0.32f), glas = new(0.10f, 0.14f, 0.17f);
        haus.Kasten(0, 3.5f, 0, 34, 7, 11, putz);
        haus.Kasten(0, 7.15f, 0, 34.6f, 0.3f, 11.6f, dach);
        haus.Kasten(-9, 8.1f, 0, 3, 1.6f, 3, dach);
        for (int i = 0; i < 11; i++)
            foreach (float z in new[] { -5.53f, 5.53f })
                foreach (float y in new[] { 1.9f, 5.2f })
                {
                    var p = new Vector3(-15 + i * 3, y, z);
                    if ((i * 5 + (int)y * 3 + (z > 0 ? 1 : 0)) % 4 == 0) haus.Licht(p, new Vector3(1.9f, 1.4f, 0.06f), Modelle.Lampe with { A = 0.22f });
                    else haus.Kasten(p, new Vector3(1.9f, 1.4f, 0.06f), glas);
                }
    }

    private static void Licht(Teil t, Node3D an, Light3D l, float staerke)
    {
        an.AddChild(l);
        t.Lichter.Add((l, staerke));
    }

    private void Schalte(Light3D l, float staerke)
    {
        l.Visible = _an > 0.01f;
        l.LightEnergy = staerke * _an;
    }

    public void Zeige(float dunkelheit, Verkehr verkehr, float delta)
    {
        foreach (var s in _schranken)
        {
            var tor = Array.Find(_plan.Tore, t => t.Werk == s.Werk);
            bool auf = false; // gerade fährt jemand durch die Einfahrt
            foreach (var f in verkehr.Fahrzeuge) auf |= f.Tempo > 0 && f.Spuren[0] == tor.Spur && f.Stelle > tor.Halt + 50 && f.Stelle < tor.Halt + 19_000;
            s.Offen = Mathf.MoveToward(s.Offen, auf ? 1 : 0, delta * 1.5f);
            s.Baum.Rotation = new Vector3(0, 0, Mathf.SmoothStep(0, 1, s.Offen) * 1.4f);
        }
        float an = Mathf.SmoothStep(0.15f, 0.7f, dunkelheit);
        if (Mathf.Abs(an - _an) < 0.002f && (an > 0) == (_an > 0)) return;
        _an = an;
        foreach (var t in _teile.Values) foreach (var (licht, staerke) in t.Lichter) Schalte(licht, staerke);
    }
}
