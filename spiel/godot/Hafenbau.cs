using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Portsim.Simulation;

namespace Portsim.Bild;

/// <summary>Alles, was im Hafen fest steht: Kai, Flächen, Straßen, Tor, Betriebsgebäude, Masten und Laternen.</summary>
public partial class Hafenbau : Node3D
{
    private readonly Karte _karte;
    private readonly Hafenplan _plan;
    private readonly ShaderMaterial _leuchte;
    private readonly List<Light3D> _lichter = new();
    private readonly List<float> _staerke = new();
    private Node3D _schranke = null!;
    private float _dunkel = -1, _offen;

    public Hafenbau(Karte karte, Hafenplan plan, ShaderMaterial leuchte) => (_karte, _plan, _leuchte) = (karte, plan, leuchte);
    public Hafenbau() : this(null!, null!, null!) { }

    private Vector3 Ort(float x, float y, float ueber = 0)
    {
        var o = _karte.Ort((long)(x * 1000), (long)(y * 1000), 0);
        // Auf der Kaimauer trägt die Platte, darunter fällt das Gelände schon ab
        bool kai = x * 1000 >= _plan.KaiVon.X && x * 1000 <= _plan.KaiBis.X && y * 1000 >= _plan.KaiVon.Y && y * 1000 < _plan.KaiVon.Y + 12_000;
        return o with { Y = (kai ? Hafen.Kaihoehe / 1000f : _karte.Boden(o.X, o.Z)) + ueber };
    }

    public override void _Ready()
    {
        var lack = Stoff("lack");
        Kai(lack);
        Flaechen();
        Bauten(lack);
    }

    internal static ShaderMaterial Stoff(string name) => new() { Shader = GD.Load<Shader>($"res://shader/{name}.gdshader") };

    private static ShaderMaterial Belag(int art, float stufe)
    {
        var m = Stoff("belag");
        m.SetShaderParameter("art", art);
        m.SetShaderParameter("stufe", stufe);
        return m;
    }

    private void Zeige(Bauer b, Material m, Material? licht = null, bool schatten = true) =>
        AddChild(new MeshInstance3D { Mesh = b.Netz(m, licht), CastShadow = schatten ? GeometryInstance3D.ShadowCastingSetting.On : GeometryInstance3D.ShadowCastingSetting.Off });

    private void Kai(Material lack)
    {
        var b = new Bauer();
        float x0 = _plan.KaiVon.X / 1000f, x1 = _plan.KaiBis.X / 1000f, y = _plan.KaiVon.Y / 1000f;
        const float oben = Hafen.Kaihoehe / 1000f;
        Color beton = new(0.60f, 0.59f, 0.55f), wand = new(0.42f, 0.41f, 0.38f), gummi = new(0.12f, 0.12f, 0.12f), stahl = new(0.30f, 0.31f, 0.32f);
        for (float x = x0; x < x1 - 1; x += 10)
        {
            var m = Ort(x + 5, y + 7) with { Y = 0 };
            b.Kasten(m + Vector3.Up * -3.5f, new Vector3(10, 13, 14), wand);
            b.Kasten(m + new Vector3(0, 3.5f, 0.05f), new Vector3(10, 1.02f, 14.1f), beton);
            b.Kasten(m + new Vector3(0, 1.6f, 7.45f), new Vector3(0.7f, 3.6f, 0.9f), gummi); // Fender
        }
        var gelb = new Color(0.80f, 0.60f, 0.12f);
        for (float x = x0 + 7.5f; x < x1; x += 15)
        {
            var p = Ort(x, y + 1.4f) with { Y = oben };
            b.Walze(p, p + Vector3.Up * 0.45f, 0.24f, 0.2f, stahl, 10);
            b.Walze(p + Vector3.Up * 0.45f, p + Vector3.Up * 0.65f, 0.36f, 0.34f, stahl, 10);
        }
        b.Kasten(Ort((x0 + x1) / 2, y + 0.2f) with { Y = oben + 0.1f }, new Vector3(x1 - x0, 0.2f, 0.3f), gelb);
        Zeige(b, lack);
    }

    /// <summary>Ein ebenes Band entlang einer Mittellinie. Folgt dem Gelände und ist fein genug geteilt, um mit der Entfernung gleichmäßig zu steigen.</summary>
    private void Band(Bauer b, IReadOnlyList<(float X, float Y)> mitte, (float Quer, Color Farbe)[] profil, float schritt = 10)
    {
        var punkte = new List<(Vector2 P, Vector2 Quer)>();
        for (int i = 0; i + 1 < mitte.Count; i++)
        {
            Vector2 a = new(mitte[i].X, mitte[i].Y), c = new(mitte[i + 1].X, mitte[i + 1].Y);
            int n = Mathf.Max(1, Mathf.CeilToInt((c - a).Length() / schritt));
            var r = (c - a).Normalized();
            for (int k = i == 0 ? 0 : 1; k <= n; k++) punkte.Add((a.Lerp(c, (float)k / n), new Vector2(r.Y, -r.X)));
        }
        for (int i = 0; i + 1 < punkte.Count; i++)
            for (int q = 0; q + 1 < profil.Length; q++)
            {
                Vector3 P(int nr, int s) { var o = punkte[nr].P + punkte[nr].Quer * profil[s].Quer; return Ort(o.X, o.Y, 0.03f); }
                b.Viereck([P(i, q), P(i, q + 1), P(i + 1, q + 1), P(i + 1, q)], [profil[q].Farbe, profil[q + 1].Farbe, profil[q + 1].Farbe, profil[q].Farbe]);
            }
    }

    private static (float, Color)[] Voll(float halb, Color f) => [(-halb, f), (halb, f)];

    private static List<(float X, float Y)> Punkte(Linie l) => Enumerable.Range(0, l.Punkte).Select(i => (l.Punkt(i).X / 1000f, l.Punkt(i).Y / 1000f)).ToList();

    private void Flaechen()
    {
        Bauer platte = new(), asphalt = new(), spuren = new(), marke = new();
        Color glatt = new(0, 0, 0), spur = new(1, 0, 0), weiss = new(0.80f, 0.80f, 0.76f), gelb = new(0.86f, 0.66f, 0.18f);
        (float, Color)[] reifen = [(-1.9f, glatt), (-1.35f, spur), (-0.75f, spur), (-0.2f, glatt), (0.2f, glatt), (0.75f, spur), (1.35f, spur), (1.9f, glatt)];
        foreach (var f in _plan.Gelaende.Where(f => !f.Baggern))
        {
            // Grenzt links eine andere Fläche an, geht der Beton ohne Lücke weiter
            float x0 = f.X0 / 1000f + (_plan.Gelaende.Any(g => !g.Baggern && g.X1 == f.X0) ? -1 : 1), x1 = f.X1 / 1000f - 1, y0 = _plan.KaiVon.Y / 1000f + 0.4f, y1 = f.Y1 / 1000f - 1;
            for (float y = y0; y < y1; y += 10)
                Band(platte, [(x0, Mathf.Min(y + 5, (y + y1) / 2)), (x1, Mathf.Min(y + 5, (y + y1) / 2))], Voll(Mathf.Min(5, (y1 - y) / 2), glatt));
        }
        foreach (var s in _plan.Netz.Strassen)
        {
            var (a, c) = (_plan.Netz.Knoten[s.Von], _plan.Netz.Knoten[s.Nach]);
            Vector2 p = new(a.X / 1000f, a.Y / 1000f), q = new(c.X / 1000f, c.Y / 1000f), r = (q - p).Normalized();
            float halb = s.Beide ? 4.3f : 2.6f;
            // Ränder und Mitte, nur auf dem freien Stück zwischen den Kreuzungen. Am offenen Ende läuft die Straße weit über die Karte hinaus
            const float frei = Netz.Kreuzungsradius / 1000f, weiter = 6000;
            int armeP = Arme(s.Von), armeQ = Arme(s.Nach);
            Vector2 von = armeP > 1 ? p + r * frei : p - r * weiter, bis = armeQ > 1 ? q - r * frei : q + r * weiter;
            // In einer einfachen Ecke liegt nur die Kurve, in einer Kreuzung geht der Belag bis zur Mitte
            Vector2 va = armeP > 2 ? p : von, vb = armeQ > 2 ? q : bis;
            Band(asphalt, [(va.X, va.Y), (vb.X, vb.Y)], Voll(halb, glatt));
            foreach (float rand in new[] { -halb + 0.25f, halb - 0.25f })
            {
                var quer = new Vector2(r.Y, -r.X) * rand;
                Randlinie(marke, von + quer, bis + quer, weiss);
            }
            if (s.Beide)
                for (float m = 0; m + 4 < (bis - von).Length(); m += 12)
                {
                    Vector2 u = von + r * m, v = u + r * 4;
                    Band(marke, [(u.X, u.Y), (v.X, v.Y)], Voll(0.07f, weiss));
                }
        }
        foreach (var s in _plan.Netz.Spuren)
        {
            if (s.Neben is { } neben)
            {
                Band(asphalt, Punkte(s.Linie), Voll(2.1f, glatt), 3);
                if (neben.Von != neben.Nach) Band(spuren, Punkte(s.Linie), reifen, 3); // neben der Straße zeichnet unten ein durchgehender Streifen
                if (_plan.Krane.Any(k => k.Spur == s.Id)) continue;
                // Links und rechts vom Stellplatz eine Linie
                var ((ax, ay), (cx, cy)) = (s.Linie.Ort(neben.Halt + 700), s.Linie.Ort(neben.Halt - 17_000));
                Vector2 vorn = new(ax / 1000f, ay / 1000f), hinten = new(cx / 1000f, cy / 1000f), seite = (vorn - hinten).Normalized();
                seite = new Vector2(seite.Y, -seite.X) * 1.95f;
                foreach (float q in new[] { -1f, 1f }) Band(marke, [(vorn.X + seite.X * q, vorn.Y + seite.Y * q), (hinten.X + seite.X * q, hinten.Y + seite.Y * q)], Voll(0.07f, weiss));
                continue;
            }
            if (s.Kreuzung >= 0) { if (!s.Wende) Band(asphalt, Punkte(s.Linie), Voll(2.4f, glatt), 3); continue; }
            // Dunkle Streifen, wo die Reifen laufen
            var weg = Punkte(s.Linie);
            Vector2 ra = new Vector2(weg[^1].X - weg[0].X, weg[^1].Y - weg[0].Y).Normalized() * 6000;
            if (s.Weiter.Length == 0) weg.Add((weg[^1].X + ra.X, weg[^1].Y + ra.Y));
            if (Array.IndexOf(_plan.Zufahrten, s.Id) >= 0) weg.Insert(0, (weg[0].X - ra.X, weg[0].Y - ra.Y));
            Band(spuren, weg, reifen);
        }
        // Haltebuchten liegen auf einem durchgehenden Streifen neben der Straße
        foreach (var reihe in _plan.Haltebuchten.Concat(_plan.Halden.Select(h => h.Haltebuchten)).Concat(_plan.Krane.Where(k => k.Spur >= 0).Select(k => new[] { k.Spur })))
        {
            Spur erste = _plan.Netz.Spuren[reihe[0]], letzte = _plan.Netz.Spuren[reihe[^1]];
            var ((ax, ay), (cx, cy)) = (erste.Linie.Ort(erste.Neben!.EinBis), letzte.Linie.Ort(letzte.Neben!.FreiBis));
            (float, float)[] streifen = [(ax / 1000f, ay / 1000f), (cx / 1000f, cy / 1000f)];
            Band(asphalt, streifen, Voll(2.1f, glatt));
            Band(spuren, streifen, reifen);
        }
        foreach (var b in _plan.Bloecke)
            for (int i = 0; i < b.Buchten; i++)
                for (int r = 0; r < Block.Reihen; r++)
                {
                    float x = b.BuchtX(i) / 1000f, y = b.ReiheY(r) / 1000f;
                    Rahmen(marke, x, y, 6.25f, 1.32f, 0.06f, weiss);
                }
        foreach (var k in _plan.Krane.Where(k => k.Spur >= 0)) Rahmen(marke, k.Uebergabe.X / 1000f, k.Uebergabe.Y / 1000f, 8.5f, 2.3f, 0.12f, gelb);
        // Quergänge der Reach Stacker, mit Lücken an den Lagerstraßen
        int gasseVon = _plan.Bloecke.Min(b => b.GasseY), gasseBis = _plan.Bloecke.Max(b => b.GasseY);
        foreach (int g in _plan.Staplergaenge)
            foreach (float seite in new[] { -6.4f, 6.4f })
                for (float y = gasseVon / 1000f + 7; y + 2 < gasseBis / 1000f - 7; y += 5)
                    if (_plan.Bloecke.All(b => Mathf.Abs(_plan.Netz.Spuren[b.Spur].Linie.Ort(0).Y / 1000f - y - 1) > 8))
                        Band(marke, [(g / 1000f + seite, y), (g / 1000f + seite, y + 2)], Voll(0.08f, gelb));
        var tor = _plan.Netz.Spuren[_plan.TorSpur].Linie.Ort(_plan.TorHalt);
        Band(marke, [(tor.X / 1000f - 1.8f, tor.Y / 1000f - 0.5f), (tor.X / 1000f + 1.8f, tor.Y / 1000f - 0.5f)], Voll(0.25f, weiss));

        Zeige(platte, Belag(1, 1), schatten: false);
        Zeige(asphalt, Belag(0, 2), schatten: false);
        Zeige(spuren, Belag(0, 3), schatten: false);
        var linien = Stoff("marke");
        linien.SetShaderParameter("stufe", 4f);
        Zeige(marke, linien, schatten: false);
        foreach (var b in _plan.Bloecke)
            foreach (int ende in new[] { -1, 1 })
            {
                float x = b.BuchtX(ende < 0 ? 0 : b.Buchten - 1) / 1000f + ende * 9.5f, y = (b.ReiheY(0) + b.ReiheY(1)) / 2000f;
                AddChild(new Label3D
                {
                    Text = b.Name, FontSize = 256, PixelSize = 0.014f, Position = Ort(x, y, 0.16f), RotationDegrees = new Vector3(-90, 0, 0), Shaded = true, DoubleSided = false,
                    Modulate = new Color(0.62f, 0.62f, 0.58f), OutlineSize = 0,
                });
            }
    }

    /// <summary>Randlinie einer Straße. Wo eine Nebenspur anschließt, ist sie gestrichelt.</summary>
    private void Randlinie(Bauer marke, Vector2 von, Vector2 bis, Color farbe)
    {
        const float schritt = 2;
        var neben = _plan.Netz.Spuren.Where(s => s.Neben != null).Select(s => Punkte(s.Linie)).ToList();
        var r = (bis - von).Normalized();
        float lang = (bis - von).Length(), ab = 0;
        bool Offen(Vector2 p) => neben.Any(l => l.Zip(l.Skip(1)).Any(t => Geometry2D.GetClosestPointToSegment(p, new(t.First.X, t.First.Y), new(t.Second.X, t.Second.Y)).DistanceSquaredTo(p) < 2.1f * 2.1f));
        void Strich(float a, float b) { if (b - a > 0.1f) Band(marke, [((von + r * a).X, (von + r * a).Y), ((von + r * b).X, (von + r * b).Y)], Voll(0.07f, farbe)); }
        if (lang < 1000) // Hafenstraßen. An der langen Straße über die Karte liegt keine Nebenspur
            for (int i = 0; i * schritt < lang; i++)
            {
                if (!Offen(von + r * (i * schritt + schritt / 2))) continue;
                if (i % 2 == 0) Strich(ab, (i + 1) * schritt); else Strich(ab, i * schritt);
                ab = (i + 1) * schritt;
            }
        Strich(ab, lang);
    }

    private int Arme(int knoten) => _plan.Netz.Strassen.Count(s => s.Von == knoten || s.Nach == knoten);

    private void Rahmen(Bauer b, float x, float y, float hx, float hy, float halb, Color f)
    {
        foreach (float s in new[] { -1f, 1f })
        {
            Band(b, [(x - hx, y + s * hy), (x + hx, y + s * hy)], Voll(halb, f));
            Band(b, [(x + s * hx, y - hy), (x + s * hx, y + hy)], Voll(halb, f));
        }
    }

    private void Bauten(Material lack)
    {
        // Masten in den Zwischenräumen, wo niemand fährt
        const float hoch = 30;
        var mast = new Bauer();
        Modelle.Lichtmast(mast, hoch);
        var netz = mast.Netz(lack, _leuchte);
        float mitte = _plan.Netz.Spuren[_plan.TorSpur].Linie.Ort(_plan.TorHalt).X / 1000f + Netz.Spurversatz / 1000f; // Mitte der Zufahrt
        // Am Kai stehen sie außerhalb der Reichweite der Ausleger
        foreach (var (x, y) in new[] { (1027f, 889f), (1160f, 889f), (1293f, 889f), (1070f, 926f), (1237f, 926f), (1085f, 960f), (1165f, 960f), (1008f, 1029f), (1250f, 1029f), (1085f, 1101f), (1215f, 1101f), (1332f, 940f), (1448f, 940f) })
        {
            var o = Ort(x, y);
            AddChild(new MeshInstance3D { Mesh = netz, Position = o });
            Licht(new SpotLight3D
            {
                Position = o + Vector3.Up * (hoch - 1.2f), RotationDegrees = new Vector3(-90, 0, 0), SpotRange = 110, SpotAngle = 72, SpotAngleAttenuation = 0.35f, SpotAttenuation = 0.45f,
                LightColor = new Color(1f, 0.90f, 0.74f), ShadowEnabled = true, ShadowBias = 0.06f, ShadowNormalBias = 1.5f,
                DistanceFadeEnabled = true, DistanceFadeBegin = 2200, DistanceFadeLength = 600, DistanceFadeShadow = 450, LightVolumetricFogEnergy = 0,
            }, 7);
        }

        // Laternen an der Zufahrt und an der Einmündung
        var arm = new Bauer();
        Modelle.Laterne(arm);
        var laterne = arm.Netz(lack, _leuchte);
        void Laterne(float x, float y, float gier)
        {
            var o = Ort(x, y);
            var k = new Node3D { Position = o, RotationDegrees = new Vector3(0, gier, 0) };
            AddChild(k);
            k.AddChild(new MeshInstance3D { Mesh = laterne });
            var l = new SpotLight3D
            {
                Position = new Vector3(0, 9.2f, -2.5f), RotationDegrees = new Vector3(-90, 0, 0), SpotRange = 34, SpotAngle = 68, SpotAngleAttenuation = 0.6f, SpotAttenuation = 0.9f,
                LightColor = new Color(1f, 0.86f, 0.66f), DistanceFadeEnabled = true, DistanceFadeBegin = 900, DistanceFadeLength = 300, LightVolumetricFogEnergy = 0,
            };
            k.AddChild(l);
            Merke(l, 7);
        }
        for (int i = 0; i < 6; i++) Laterne(mitte + 6.2f, 1136 + i * 30, 90);
        foreach (float x in new[] { -160f, -100, -40, 40, 100, 160 }) Laterne(mitte + x, 1306.2f, 0);

        var tor = _plan.Netz.Spuren[_plan.TorSpur].Linie.Ort(_plan.TorHalt);
        var t = new Bauer();
        Modelle.Tor(t);
        AddChild(new MeshInstance3D { Mesh = t.Netz(lack, _leuchte), Position = Ort(mitte, tor.Y / 1000f + 4) });
        Licht(new SpotLight3D
        {
            Position = Ort(mitte, tor.Y / 1000f + 4, 5.4f), RotationDegrees = new Vector3(-90, 0, 0), SpotRange = 16, SpotAngle = 75, SpotAttenuation = 0.8f, LightColor = new Color(0.88f, 0.94f, 1f),
            DistanceFadeEnabled = true, DistanceFadeBegin = 700, DistanceFadeLength = 200,
        }, 4);
        var s = new Bauer();
        Modelle.Schranke(s);
        _schranke = new MeshInstance3D { Mesh = s.Netz(lack), Position = Ort(mitte - 4.5f, tor.Y / 1000f - 1.6f, 1.05f) };
        AddChild(_schranke);
        var haus = new Bauer();
        haus.Kasten(Ort(mitte - 4.75f, tor.Y / 1000f - 1.6f, 0.6f), new Vector3(0.4f, 1.2f, 0.5f), new Color(0.80f, 0.60f, 0.12f));

        // Betriebsgebäude: zwei Geschosse, abends brennt in einigen Fenstern Licht
        var h = Ort(mitte - 41, 1132);
        Color putz = new(0.70f, 0.68f, 0.62f), dach = new(0.30f, 0.31f, 0.32f), glas = new(0.10f, 0.14f, 0.17f);
        haus.Kasten(h + Vector3.Up * 3.5f, new Vector3(34, 7, 11), putz);
        haus.Kasten(h + Vector3.Up * 7.15f, new Vector3(34.6f, 0.3f, 11.6f), dach);
        haus.Kasten(h + new Vector3(-9, 8.1f, 0), new Vector3(3, 1.6f, 3), dach);
        for (int i = 0; i < 11; i++)
            foreach (float z in new[] { -5.53f, 5.53f })
                foreach (float y in new[] { 1.9f, 5.2f })
                {
                    var p = h + new Vector3(-15 + i * 3, y, z);
                    if ((i * 5 + (int)y * 3 + (z > 0 ? 1 : 0)) % 4 == 0) haus.Licht(p, new Vector3(1.9f, 1.4f, 0.06f), Modelle.Lampe with { A = 0.22f });
                    else haus.Kasten(p, new Vector3(1.9f, 1.4f, 0.06f), glas);
                }
        Zeige(haus, lack, _leuchte);
    }

    private void Licht(Light3D l, float staerke)
    {
        AddChild(l);
        Merke(l, staerke);
    }

    private void Merke(Light3D l, float staerke)
    {
        l.LightEnergy = 0;
        l.Visible = false;
        _lichter.Add(l);
        _staerke.Add(staerke);
    }

    /// <param name="schrankeAuf">Gerade fährt jemand durch die Einfahrt.</param>
    public void Zeige(float dunkelheit, bool schrankeAuf, float delta)
    {
        _offen = Mathf.MoveToward(_offen, schrankeAuf ? 1 : 0, delta * 1.5f);
        _schranke.Rotation = new Vector3(0, 0, Mathf.SmoothStep(0, 1, _offen) * 1.4f);
        if (Mathf.Abs(dunkelheit - _dunkel) < 0.002f) return;
        _dunkel = dunkelheit;
        float an = Mathf.SmoothStep(0.15f, 0.7f, dunkelheit);
        for (int i = 0; i < _lichter.Count; i++)
        {
            _lichter[i].Visible = an > 0.01f;
            _lichter[i].LightEnergy = _staerke[i] * an;
        }
    }
}
