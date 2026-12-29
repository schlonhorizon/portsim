using System;
using System.Collections.Generic;
using Godot;

/// <summary>Baut die Szene. Land liegt bei z &lt; 0, Wasser bei z &gt; 0, Kaikante bei z = 0.</summary>
public sealed class Hafen
{
    public readonly Lkw Lkw;
    readonly float[] _katzen, _seile, _greifer;
    readonly MultiMesh _pKatzen, _pSeile, _pGreifer;
    readonly float[] _kranX;
    public readonly int Schiffe, Krane;
    readonly int _spalten, _reihen;
    readonly float[] _schiffX;
    const int Buchten = 10, Tiefe = 8, Lagen = 5;

    public Hafen(Node3D w, bool gross)
    {
        Stoffe.Anlegen();
        Statistik.Leeren();
        var z = new Random(20261228);

        // Umgebung
        w.AddChild(new WorldEnvironment
        {
            Environment = new Godot.Environment
            {
                BackgroundMode = Godot.Environment.BGMode.Sky,
                Sky = new Sky
                {
                    SkyMaterial = new ProceduralSkyMaterial
                    {
                        SkyTopColor = new("4f7fae"), SkyHorizonColor = new("b9c7d0"),
                        GroundHorizonColor = new("b9c7d0"), GroundBottomColor = new("8f9ba1"), GroundCurve = 0.4f,
                    },
                },
                AmbientLightSource = Godot.Environment.AmbientSource.Sky,
                ReflectedLightSource = Godot.Environment.ReflectionSource.Sky,
                TonemapMode = Godot.Environment.ToneMapper.Filmic,
                TonemapWhite = 4,
                FogEnabled = true, FogLightColor = new("b4c1ca"), FogDensity = 0.00012f, FogSkyAffect = 0,
            },
        });
        w.AddChild(new DirectionalLight3D
        {
            RotationDegrees = new(-42, 38, 0),
            LightColor = new("fff1dc"), LightEnergy = 1.35f,
            ShadowEnabled = true,
            DirectionalShadowMode = DirectionalLight3D.ShadowMode.Parallel4Splits,
            DirectionalShadowMaxDistance = 1500,
            DirectionalShadowSplit1 = 0.05f, DirectionalShadowSplit2 = 0.15f, DirectionalShadowSplit3 = 0.4f,
            DirectionalShadowBlendSplits = false,
        });

        // Lager
        _spalten = gross ? 26 : 8;
        _reihen = gross ? 25 : 8;
        int soll = gross ? 200_000 : 20_000, bloecke = gross ? 640 : 64;
        Stoffe.Boden.SetShaderParameter("halb_x", _spalten * 75f);
        Stoffe.Boden.SetShaderParameter("reihen", (float)_reihen);
        int gesetzt = 0;
        for (int b = 0; b < bloecke; b++)
        {
            int ziel = (int)((long)soll * (b + 1) / bloecke) - gesetzt;
            gesetzt += ziel;
            Stapel.Bauen(w, BlockOrt(b % _spalten, b / _spalten), Verteilen(ziel, z), 12.7f, 2.9f, z);
        }

        // Boden, Wasser, Kaimauer
        Flaeche(w, new(0, 0, -10000), new(40000, 20000), Stoffe.Boden);
        Flaeche(w, new(0, -4, 10000), new(40000, 20000), Stoffe.Wasser);
        var kai = new Netz();
        kai.Quader(new(0, -5.2f, -0.5f), new(40000, 10, 1), new("6f6d66"));
        kai.Quader(new(0, 0.1f, -0.4f), new(4000, 0.25f, 0.8f), new("b89a3a"));
        for (int i = -124; i <= 124; i++)
        {
            kai.Quader(new(i * 16, -2.2f, 0.45f), new(2, 3.2f, 0.9f), new("17191b"));
            kai.Zylinder(new(i * 16 + 8, 0.1f, -1.3f), new(i * 16 + 8, 0.7f, -1.3f), 0.3f, 10, new("2a2d30"));
        }
        w.AddChild(new MeshInstance3D { Mesh = kai.Fertig(Stoffe.Lack), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });

        // Schiffe
        _schiffX = gross ? new[] { -1000f, -225, 225, 1000, 1600 } : new[] { -225f, 225 };
        Schiffe = _schiffX.Length;
        foreach (float x in _schiffX) Schiff.Setzen(w, new(x, -4, 33), z);

        // Containerbrücken im Raster 37,5 m, die Querstraßen bleiben frei
        var kx = new List<float>();
        if (gross)
            for (int i = -50; i < 50; i++) kx.Add(18.75f + 37.5f * i);
        else
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 10; i++) kx.Add(s * 225 - 168.75f + 37.5f * i);
        _kranX = kx.ToArray();
        Krane = _kranX.Length;
        for (int i = 0; i < Krane; i++) Kran.Setzen(w, new(_kranX[i], 0, 0), i / 5 % 2);
        _katzen = new float[Krane * 16]; _seile = new float[Krane * 16]; _greifer = new float[Krane * 16];
        _pKatzen = Paket(w, Kran.Katze()); _pSeile = Paket(w, Kran.Seil()); _pGreifer = Paket(w, Kran.Greifer());

        // Lkw
        var rechtecke = new List<Rect2>();
        int halb = _spalten / 2;
        float Gasse(int j) => -78.5f - 43 * j;      // j = 0 ist die Straße hinter dem Kai
        for (int i = 0; i < (gross ? 110 : 26); i++)
        {
            int x0 = z.Next(-halb, halb - 1), x1 = Math.Min(x0 + 1 + z.Next(4), halb);
            bool vomKai = i % 2 == 0;
            int j0 = z.Next(0, _reihen - 1), j1 = Math.Min(j0 + 1 + z.Next(gross ? 8 : 4), _reihen);
            float oben = Gasse(j1), unten = vomKai ? -14 : Gasse(j0);
            rechtecke.Add(new Rect2(x0 * 150, oben, (x1 - x0) * 150, unten - oben));
        }
        Lkw = new Lkw(w, gross ? 2000 : 500, rechtecke, z);
        Bewegen(0, Vector3.Zero);
    }

    Vector3 BlockOrt(int s, int r) => new((s - (_spalten - 1) / 2f) * 150, 0, -100 - 43 * r);

    /// <summary>Verteilt genau n Container auf den Block, höchstens fünf hoch.</summary>
    static int[,] Verteilen(int n, Random z)
    {
        var h = new int[Buchten, Tiefe];
        int grund = Math.Max(n / (Buchten * Tiefe) - 1, 0);
        for (int x = 0; x < Buchten; x++) for (int t = 0; t < Tiefe; t++) h[x, t] = grund;
        for (int rest = n - grund * Buchten * Tiefe; rest > 0;)
        {
            int x = z.Next(Buchten), t = z.Next(Tiefe);
            if (h[x, t] < Lagen) { h[x, t]++; rest--; }
        }
        return h;
    }

    static void Flaeche(Node3D w, Vector3 ort, Vector2 mass, Material stoff) => w.AddChild(new MeshInstance3D
    {
        Mesh = new PlaneMesh { Size = mass, Material = stoff }, Position = ort,
        CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
    });

    MultiMesh Paket(Node3D w, Mesh netz)
    {
        var m = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseColors = true, Mesh = netz, InstanceCount = Krane,
            CustomAabb = new Aabb(new(-2000, 0, -60), new(4000, 60, 130)),
        };
        w.AddChild(new MultiMeshInstance3D { Multimesh = m });
        return m;
    }

    public void Bewegen(double zeit, Vector3 kamera)
    {
        for (int i = 0; i < Krane; i++)
        {
            var (z, y) = Kran.Stellung(zeit, i);
            Setze(_katzen, i, _kranX[i], 48, z, 1, Colors.White);
            Setze(_seile, i, _kranX[i], 47.5f, z, 47.5f - y - 1.2f, Colors.White);
            Setze(_greifer, i, _kranX[i], y, z, 1, Colors.White);
        }
        RenderingServer.MultimeshSetBuffer(_pKatzen.GetRid(), _katzen);
        RenderingServer.MultimeshSetBuffer(_pSeile.GetRid(), _seile);
        RenderingServer.MultimeshSetBuffer(_pGreifer.GetRid(), _greifer);
        Lkw.Bewegen(zeit, kamera);
    }

    static void Setze(float[] p, int i, float x, float y, float z, float streckung, Color c)
    {
        i *= 16;
        p[i] = 1; p[i + 3] = x; p[i + 5] = streckung; p[i + 7] = y; p[i + 10] = 1; p[i + 11] = z;
        p[i + 12] = c.R; p[i + 13] = c.G; p[i + 14] = c.B; p[i + 15] = 1;
    }

    /// <summary>Prüft, ob die Kamerafahrt durch Container, Kai oder Schiff führt.</summary>
    public string FahrtPruefen()
    {
        for (float t = 0; t <= Fahrt.Dauer; t += 0.02f)
        {
            Vector3 p = Fahrt.Bei(t).Ort;
            if (p.Y < (p.Z > 0 ? -3 : 1)) return $"unter dem Boden bei {t:0.0} s";
            if (p.Y < Lagen * Stapel.H + 0.5f)
                for (int r = 0; r < _reihen; r++)
                    for (int s = 0; s < _spalten; s++)
                    {
                        Vector3 d = p - BlockOrt(s, r);
                        if (Mathf.Abs(d.X) < 64.5f && Mathf.Abs(d.Z) < 12.6f) return $"im Block bei {t:0.0} s";
                    }
            if (p.Y < 47)
                foreach (float x in _schiffX)
                    if (Mathf.Abs(p.X - x) < 201 && Mathf.Abs(p.Z - 33) < 32) return $"im Schiff bei {t:0.0} s";
        }
        return "frei";
    }
}
