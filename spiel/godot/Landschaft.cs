using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Portsim.Simulation;

namespace Portsim.Bild;

/// <summary>Boden, Wasser, Umland und die Bojen der Fahrrinne. Liest die Karte nur.</summary>
public partial class Landschaft : Node3D
{
    private ShaderMaterial _boden = null!, _wasser = null!;
    private readonly List<(Node3D Boje, OmniLight3D Licht, float Versatz)> _bojen = new();
    private readonly List<(MultiMesh Feld, int Nr, Transform3D Lage)> _baeume = new();
    private readonly HashSet<int> _gefaellt = new();
    private const int Kachel = 200;              // Meter. Nach einem Umbau werden nur die Kacheln neu gebaut, in denen sich etwas geändert hat.
    private MeshInstance3D[] _kacheln = [];
    private int[] _hoehen = [];
    private float _zeit;

    public bool Raster
    {
        get => (bool)_boden.GetShaderParameter("raster");
        set => _boden.SetShaderParameter("raster", value);
    }

    /// <summary>0 am Tag, 1 in der Nacht. Schaltet die Lichter der Bojen.</summary>
    public float Dunkelheit { get; set; }

    public void Baue(Karte karte)
    {
        _boden = new ShaderMaterial { Shader = GD.Load<Shader>("res://shader/boden.gdshader") };
        _boden.SetShaderParameter("raster", false);
        _boden.SetShaderParameter("halbe_karte", karte.Halbe());
        int g = karte.Groesse / 1000;
        // Vier Lagen, nach außen gröber. Jede spart die innere aus.
        _kacheln = new MeshInstance3D[(g / Kachel) * (g / Kachel)];
        for (int i = 0; i < _kacheln.Length; i++) AddChild(_kacheln[i] = new MeshInstance3D());
        foreach (var netz in new[] { Lage(karte, -1000, -1000, g + 2000, 20, 0, g), Lage(karte, -8000, -8000, 18000, 100, -1000, g + 1000), Lage(karte, -34000, -34000, 70000, 1000, -8000, 10000) })
            AddChild(new MeshInstance3D { Mesh = netz });

        _wasser = new ShaderMaterial { Shader = GD.Load<Shader>("res://shader/wasser.gdshader") };
        _wasser.SetShaderParameter("wellen_a", Wellen(11, 0.018f));
        _wasser.SetShaderParameter("wellen_b", Wellen(29, 0.011f));
        AddChild(new MeshInstance3D
        {
            Mesh = new PlaneMesh { Size = new Vector2(140000, 140000), Material = _wasser },
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        });

        Baeume(karte);
        for (int i = 0; i < 6; i++)
        {
            // Die Bojen stehen neben den Schiffswegen aus der Hafendatei: hinein bei 760 und 840 m, hinaus bei 1650 m.
            // Eine Rinne zum Einlaufen im Westen, eine zum Auslaufen im Osten. Von See kommend liegt Rot links, also im Westen
            long x = i < 3 ? 800_000 : 1_650_000, halb = i < 3 ? 110_000 : 70_000, y = 60_000 + i % 3 * 230_000;
            Boje(karte, x - halb, y, true, i * 0.7f);
            Boje(karte, x + halb, y, false, i * 0.7f + 0.3f);
        }
    }

    /// <summary>Nach einem Umbau: neues Gelände auf der Karte, und außerhalb machen die Bäume den Straßen Platz.</summary>
    public void Baue(Karte karte, Hafenplan plan, bool gelaende)
    {
        if (gelaende)
        {
            int jeSeite = karte.Groesse / 1000 / Kachel, felder = Kachel * 1000 / karte.Raster;
            for (int i = 0; i < _kacheln.Length; i++)
            {
                int kx = i % jeSeite, ky = i / jeSeite;
                if (Anders(kx * felder - 1, ky * felder - 1, felder + 3)) _kacheln[i].Mesh = Lage(karte, kx * Kachel, ky * Kachel, Kachel, karte.Raster / 1000, 0, 0);
            }
            _hoehen = plan.Hoehen;
        }
        // Mit einem Rand von einem Rasterpunkt, denn die Neigung am Kachelrand hängt vom Nachbarn ab
        bool Anders(int x, int y, int breit)
        {
            if (_hoehen.Length != plan.Hoehen.Length) return true;
            int von = Math.Max(0, x), lang = Math.Min(karte.Punkte, x + breit) - von;
            for (int j = Math.Max(0, y); j < Math.Min(karte.Punkte, y + breit); j++)
                if (!_hoehen.AsSpan(j * karte.Punkte + von, lang).SequenceEqual(plan.Hoehen.AsSpan(j * karte.Punkte + von, lang))) return true;
            return false;
        }
        var wege = new List<(Vector2 Von, Vector2 Bis)>();
        foreach (var s in plan.Netz.Strassen)
            foreach (var (rand, andere) in new[] { (s.Von, s.Nach), (s.Nach, s.Von) })
            {
                if (!plan.Netz.Knoten[rand].Rand) continue;
                Vector3 a = karte.Ort(plan.Netz.Knoten[andere].X, plan.Netz.Knoten[andere].Y, 0), b = karte.Ort(plan.Netz.Knoten[rand].X, plan.Netz.Knoten[rand].Y, 0);
                wege.Add((new(a.X, a.Z), new Vector2(b.X, b.Z) + new Vector2(b.X - a.X, b.Z - a.Z).Normalized() * 6000));
            }
        for (int i = 0; i < _baeume.Count; i++)
        {
            var (feld, nr, lage) = _baeume[i];
            var p = new Vector2(lage.Origin.X, lage.Origin.Z);
            bool weg = false;
            foreach (var (von, bis) in wege) weg |= Geometry2D.GetClosestPointToSegment(p, von, bis).DistanceSquaredTo(p) < 16 * 16;
            if (weg ? _gefaellt.Add(i) : _gefaellt.Remove(i)) feld.SetInstanceTransform(nr, weg ? lage.ScaledLocal(Vector3.One * 0.001f) : lage);
        }
    }

    public override void _Process(double delta)
    {
        _zeit += (float)delta;
        _wasser?.SetShaderParameter("zeit", _zeit);
        foreach (var (boje, licht, versatz) in _bojen)
        {
            boje.Rotation = new Vector3(Mathf.Sin(_zeit * 1.1f + versatz * 5) * 0.05f, 0, Mathf.Cos(_zeit * 0.9f + versatz * 3) * 0.06f);
            boje.Position = boje.Position with { Y = Mathf.Sin(_zeit * 0.8f + versatz * 4) * 0.12f };
            bool an = Dunkelheit > 0.3f && Mathf.PosMod(_zeit + versatz, 3f) < 0.5f;
            licht.Visible = an;
            ((StandardMaterial3D)boje.GetChild<MeshInstance3D>(2).MaterialOverride).EmissionEnergyMultiplier = an ? 12 : 0;
        }
    }

    /// <summary>Ein quadratisches Stück Boden. Alle Angaben in Metern ab der Südwestecke der Karte.</summary>
    private ArrayMesh Lage(Karte karte, int x0, int y0, int kante, int schritt, int lochVon, int lochBis)
    {
        int n = kante / schritt;
        var punkte = new List<Vector3>();
        var normalen = new List<Vector3>();
        var ecken = new List<int>();
        var nummer = new int[(n + 1) * (n + 1)];
        System.Array.Fill(nummer, -1);
        float Hoehe(int x, int y) => (x >= 0 && y >= 0 && x * 1000 <= karte.Groesse && y * 1000 <= karte.Groesse
            ? karte.Hoehe(x * 1000, y * 1000) : karte.NatuerlicheHoehe(x * 1000L, y * 1000L)) / 1000f;
        int Punkt(int i, int j)
        {
            ref int nr = ref nummer[j * (n + 1) + i];
            if (nr >= 0) return nr;
            int x = x0 + i * schritt, y = y0 + j * schritt;
            punkte.Add(karte.Ort(x * 1000L, y * 1000L, Hoehe(x, y)));
            normalen.Add(new Vector3(Hoehe(x - 10, y) - Hoehe(x + 10, y), 20, Hoehe(x, y + 10) - Hoehe(x, y - 10)).Normalized());
            return nr = punkte.Count - 1;
        }
        bool Loch(int i, int j)
        {
            int x = x0 + i * schritt, y = y0 + j * schritt;
            return x >= lochVon && y >= lochVon && x < lochBis && y < lochBis;
        }
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                if (Loch(i, j)) continue;
                int a = Punkt(i, j), b = Punkt(i + 1, j), c = Punkt(i + 1, j + 1), d = Punkt(i, j + 1);
                ecken.AddRange([a, d, c, a, c, b]);
                // Schürze nach unten an jedem Rand, damit zwischen den Lagen keine Ritzen bleiben
                if (i == 0 || Loch(i - 1, j)) Schuerze(d, a);
                if (i == n - 1 || Loch(i + 1, j)) Schuerze(b, c);
                if (j == 0 || Loch(i, j - 1)) Schuerze(a, b);
                if (j == n - 1 || Loch(i, j + 1)) Schuerze(c, d);
            }
        void Schuerze(int p, int q)
        {
            int u = punkte.Count;
            punkte.Add(punkte[p] + Vector3.Down * 2);
            punkte.Add(punkte[q] + Vector3.Down * 2);
            normalen.Add(normalen[p]);
            normalen.Add(normalen[q]);
            ecken.AddRange([p, q, u + 1, p, u + 1, u, p, u + 1, q, p, u, u + 1]);
        }
        using var teile = new Godot.Collections.Array(); // ohne using räumt .NET das Feld manchmal weg, während Godot es noch liest
        teile.Resize((int)Mesh.ArrayType.Max);
        teile[(int)Mesh.ArrayType.Vertex] = punkte.ToArray();
        teile[(int)Mesh.ArrayType.Normal] = normalen.ToArray();
        teile[(int)Mesh.ArrayType.Index] = ecken.ToArray();
        var netz = new ArrayMesh();
        netz.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, teile);
        netz.SurfaceSetMaterial(0, _boden);
        return netz;
    }

    private static NoiseTexture2D Wellen(int startwert, float dichte) => new()
    {
        Width = 512, Height = 512, Seamless = true, AsNormalMap = true, BumpStrength = 5, GenerateMipmaps = true,
        Noise = new FastNoiseLite { Seed = startwert, Frequency = dichte, FractalOctaves = 4 },
    };

    private void Baeume(Karte karte)
    {
        var wuerfel = new RandomNumberGenerator { Seed = 4711 };
        var wald = new FastNoiseLite { Seed = 5, Frequency = 0.0022f };
        var stellen = new List<Transform3D>();
        var farben = new List<Color>();
        for (int versuch = 0; versuch < 90_000 && stellen.Count < 14_000; versuch++)
        {
            float x = wuerfel.RandfRange(-4500, 4500), z = wuerfel.RandfRange(-4500, 2500);
            float rand = karte.Halbe() + 15;
            if (Mathf.Abs(x) < rand && Mathf.Abs(z) < rand) continue; // die Karte selbst bleibt leer
            if (Mathf.Abs(z + 300) < 22) continue; // hier verläuft die Landstraße
            if (wald.GetNoise2D(x, z) < 0.08f + wuerfel.Randf() * 0.25f || karte.Boden(x, z) < 3.6f) continue;
            float hoch = wuerfel.RandfRange(7, 15), breit = hoch * wuerfel.RandfRange(0.75f, 1.05f);
            stellen.Add(new Transform3D(new Basis(Vector3.Up, wuerfel.Randf() * Mathf.Tau).Scaled(new Vector3(breit, hoch, breit)), new Vector3(x, karte.Boden(x, z) - 0.2f, z)));
            farben.Add(new Color(1, 1, 1) * wuerfel.RandfRange(0.7f, 1.2f));
        }
        // In Felder geteilt, damit nur gezeichnet wird und Schatten wirft, was in der Nähe des Bildes liegt
        var baum = Baum();
        foreach (var feld in Enumerable.Range(0, stellen.Count).GroupBy(i => (Mathf.FloorToInt(stellen[i].Origin.X / 750), Mathf.FloorToInt(stellen[i].Origin.Z / 750))))
        {
            var nummern = feld.ToArray();
            var netz = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseColors = true, Mesh = baum, InstanceCount = nummern.Length };
            for (int i = 0; i < nummern.Length; i++)
            {
                netz.SetInstanceTransform(i, stellen[nummern[i]]);
                _baeume.Add((netz, i, stellen[nummern[i]]));
                netz.SetInstanceColor(i, farben[nummern[i]]);
            }
            AddChild(new MultiMeshInstance3D { Multimesh = netz });
        }
    }

    /// <summary>Ein Laubbaum mit Höhe 1: Stamm und drei versetzte, eingedellte Kugeln.</summary>
    private static ArrayMesh Baum()
    {
        var w = new RandomNumberGenerator { Seed = 3 };
        var s = new SurfaceTool();
        s.Begin(Mesh.PrimitiveType.Triangles);
        void Teil(Mesh m, Vector3 ort, Vector3 mass, Color farbe, float beule)
        {
            var a = m.SurfaceGetArrays(0);
            var v = (Vector3[])a[(int)Mesh.ArrayType.Vertex];
            var ecken = (int[])a[(int)Mesh.ArrayType.Index];
            var verschoben = new Dictionary<Vector3I, float>();
            Vector3 P(int i)
            {
                var k = new Vector3I(Mathf.RoundToInt(v[i].X * 500), Mathf.RoundToInt(v[i].Y * 500), Mathf.RoundToInt(v[i].Z * 500));
                if (!verschoben.TryGetValue(k, out float f)) verschoben[k] = f = 1 + w.RandfRange(-beule, beule);
                return v[i] * f * mass + ort;
            }
            for (int i = 0; i < ecken.Length; i += 3)
                for (int e = 0; e < 3; e++)
                {
                    s.SetColor(farbe);
                    s.AddVertex(P(ecken[i + e]));
                }
        }
        Teil(new CylinderMesh { TopRadius = 0.5f, BottomRadius = 0.7f, Height = 1, RadialSegments = 5, Rings = 0 }, new Vector3(0, 0.18f, 0), new Vector3(0.05f, 0.36f, 0.05f), new Color(0.12f, 0.09f, 0.06f), 0);
        var kugel = new SphereMesh { Radius = 0.5f, Height = 1, RadialSegments = 7, Rings = 4 };
        Teil(kugel, new Vector3(0, 0.62f, 0), new Vector3(0.62f, 0.62f, 0.62f), new Color(0.075f, 0.115f, 0.045f), 0.16f);
        Teil(kugel, new Vector3(0.2f, 0.5f, 0.08f), new Vector3(0.42f, 0.40f, 0.42f), new Color(0.065f, 0.100f, 0.040f), 0.16f);
        Teil(kugel, new Vector3(-0.17f, 0.54f, -0.12f), new Vector3(0.44f, 0.42f, 0.44f), new Color(0.085f, 0.125f, 0.050f), 0.16f);
        s.GenerateNormals();
        var netz = s.Commit();
        netz.SurfaceSetMaterial(0, new StandardMaterial3D { VertexColorUseAsAlbedo = true, Roughness = 1, MetallicSpecular = 0.1f });
        return netz;
    }

    private static MeshInstance3D Walze(float unten, float oben, float hoch, Vector3 ort, Color farbe) =>
        new() { Mesh = new CylinderMesh { BottomRadius = unten, TopRadius = oben, Height = hoch, RadialSegments = 20 }, Position = ort, MaterialOverride = new StandardMaterial3D { AlbedoColor = farbe, Roughness = 0.6f } };

    private void Boje(Karte karte, long x, long y, bool rot, float versatz)
    {
        var farbe = rot ? new Color(0.50f, 0.03f, 0.025f) : new Color(0.02f, 0.26f, 0.10f);
        var licht = rot ? new Color(1, 0.12f, 0.08f) : new Color(0.15f, 1, 0.35f);
        var boje = new Node3D { Position = karte.Ort(x, y, 0) };
        boje.AddChild(Walze(1.3f, 1.3f, 1.4f, new Vector3(0, 0.3f, 0), farbe));
        // Rot ist stumpf, Grün ist spitz: Die Form sagt dasselbe wie die Farbe
        boje.AddChild(Walze(rot ? 0.75f : 1.1f, rot ? 0.75f : 0.15f, 3f, new Vector3(0, 2.5f, 0), farbe));
        boje.AddChild(new MeshInstance3D
        {
            Mesh = new SphereMesh { Radius = 0.22f, Height = 0.44f }, Position = new Vector3(0, 4.3f, 0),
            MaterialOverride = new StandardMaterial3D { AlbedoColor = farbe, EmissionEnabled = true, Emission = licht, EmissionEnergyMultiplier = 0 },
        });
        var schein = new OmniLight3D { Position = new Vector3(0, 4.8f, 0), LightColor = licht, LightEnergy = 5, OmniRange = 22, Visible = false };
        boje.AddChild(schein);
        AddChild(boje);
        _bojen.Add((boje, schein, versatz));
    }
}
