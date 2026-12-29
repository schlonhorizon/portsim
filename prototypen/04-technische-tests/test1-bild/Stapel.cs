using System;
using System.Collections.Generic;
using Godot;

/// <summary>
/// Ein Containerblock (im Lager oder auf dem Schiff) mit eigener Detailstufe:
/// nah einzelne Container als Paket, fern ein einziger Körper mit Muster.
/// </summary>
public static class Stapel
{
    public const float L = 12.19f, B = 2.44f, H = 2.59f;
    public const float Umschaltung = 170f;   // Meter bis zur Blockmitte

    static readonly Color[] Farben =
    {
        new("8c2f23"), new("a8452c"), new("1f4e79"), new("2b6ea3"), new("2f6b46"), new("c9782b"),
        new("8a8f94"), new("d3d2cc"), new("4a5560"), new("6b2436"), new("c2a23a"), new("37776f"),
    };

    static ArrayMesh _einzeln;

    public static Color Zufallsfarbe(Random z)
    {
        Color c = Farben[z.Next(Farben.Length)];
        float h = 0.85f + 0.3f * (float)z.NextDouble();
        return new Color(Mathf.Min(c.R * h, 1), Mathf.Min(c.G * h, 1), Mathf.Min(c.B * h, 1));
    }

    /// <summary>Container mit gewelltem Blech, Rahmen und Türstangen. Ursprung unten in der Mitte.</summary>
    public static void Container(Netz n, Vector3 o, Color f)
    {
        Color rahmen = new(f.R * 0.75f, f.G * 0.75f, f.B * 0.75f);
        const int wellen = 18;
        float x0 = -L / 2 + 0.15f, schritt = (L - 0.3f) / wellen;
        const float t = 0.05f;
        foreach (int s in new[] { -1, 1 })
        {
            float za = s * (B / 2 - 0.02f), zi = s * (B / 2 - 0.02f - t);
            Vector3 raus = new(0, 0, s);
            for (int i = 0; i < wellen; i++)
            {
                float a = x0 + i * schritt;
                float[] x = { a, a + schritt * 0.35f, a + schritt * 0.5f, a + schritt * 0.85f, a + schritt };
                float[] z = { za, za, zi, zi, za };
                for (int k = 0; k < 4; k++)
                {
                    Vector3 r = new(x[k + 1] - x[k], 0, z[k + 1] - z[k]);
                    Vector3 nn = new Vector3(-r.Z, 0, r.X).Normalized();
                    if (nn.Dot(raus) < 0) nn = -nn;
                    n.Viereck(o + new Vector3(x[k], 0.1f, z[k]), o + new Vector3(x[k + 1], 0.1f, z[k + 1]),
                              o + new Vector3(x[k + 1], H - 0.1f, z[k + 1]), o + new Vector3(x[k], H - 0.1f, z[k]), nn, f);
                }
            }
            n.Quader(o + new Vector3(0, 0.08f, s * (B / 2 - 0.05f)), new(L, 0.16f, 0.1f), rahmen);
            n.Quader(o + new Vector3(0, H - 0.06f, s * (B / 2 - 0.05f)), new(L, 0.12f, 0.1f), rahmen);
            foreach (int e in new[] { -1, 1 })
                n.Quader(o + new Vector3(e * (L / 2 - 0.08f), H / 2, s * (B / 2 - 0.08f)), new(0.16f, H, 0.16f), rahmen);
        }
        n.Viereck(o + new Vector3(-L / 2, H - 0.03f, -B / 2), o + new Vector3(L / 2, H - 0.03f, -B / 2),
                  o + new Vector3(L / 2, H - 0.03f, B / 2), o + new Vector3(-L / 2, H - 0.03f, B / 2), Vector3.Up, f);
        foreach (int e in new[] { -1, 1 })
        {
            float x = e * (L / 2 - 0.04f);
            n.Viereck(o + new Vector3(x, 0, -B / 2), o + new Vector3(x, 0, B / 2), o + new Vector3(x, H, B / 2),
                      o + new Vector3(x, H, -B / 2), new(e, 0, 0), f);
        }
        foreach (float z in new[] { -0.85f, -0.35f, 0.35f, 0.85f })
            n.Quader(o + new Vector3(L / 2 - 0.01f, H / 2, z), new(0.05f, H - 0.3f, 0.05f), new(0.75f, 0.75f, 0.75f));
    }

    static ArrayMesh Einzeln()
    {
        if (_einzeln != null) return _einzeln;
        var n = new Netz();
        Container(n, Vector3.Zero, Colors.White);
        Statistik.DreieckeContainer = n.Dreiecke;
        return _einzeln = n.Fertig(Stoffe.Lack);
    }

    /// <param name="hoehen">Lagen je Stellplatz [Bucht, Reihe]</param>
    public static void Bauen(Node3D eltern, Vector3 ort, int[,] hoehen, float rasterX, float rasterZ, Random zufall)
    {
        int nx = hoehen.GetLength(0), nz = hoehen.GetLength(1);
        int Hoehe(int x, int z) => x < 0 || z < 0 || x >= nx || z >= nz ? 0 : hoehen[x, z];
        var huelle = new Netz();
        var puffer = new List<float>();
        int gezeichnet = 0;
        for (int x = 0; x < nx; x++)
            for (int z = 0; z < nz; z++)
            {
                float mx = (x - (nx - 1) / 2f) * rasterX, mz = (z - (nz - 1) / 2f) * rasterZ;
                for (int y = 0; y < hoehen[x, z]; y++)
                {
                    Statistik.Container++;
                    Color f = Zufallsfarbe(zufall);
                    float u = y * H, o = u + H;
                    float xa = mx - L / 2, xb = mx + L / 2, za = mz - rasterZ / 2, zb = mz + rasterZ / 2;
                    bool frei = false;
                    if (y == hoehen[x, z] - 1)
                    {
                        frei = true;
                        huelle.Viereck(new(xa, o, za), new(xb, o, za), new(xb, o, zb), new(xa, o, zb), Vector3.Up, f, new(L, rasterZ));
                    }
                    if (y >= Hoehe(x, z - 1))
                    {
                        frei = true;
                        huelle.Viereck(new(xa, u, za), new(xb, u, za), new(xb, o, za), new(xa, o, za), Vector3.Forward, f, new(L, H));
                    }
                    if (y >= Hoehe(x, z + 1))
                    {
                        frei = true;
                        huelle.Viereck(new(xa, u, zb), new(xb, u, zb), new(xb, o, zb), new(xa, o, zb), Vector3.Back, f, new(L, H));
                    }
                    if (y >= Hoehe(x - 1, z))
                    {
                        frei = true;
                        huelle.Viereck(new(xa, u, za), new(xa, u, zb), new(xa, o, zb), new(xa, o, za), Vector3.Left, f, new(rasterZ, H));
                    }
                    if (y >= Hoehe(x + 1, z))
                    {
                        frei = true;
                        huelle.Viereck(new(xb, u, za), new(xb, u, zb), new(xb, o, zb), new(xb, o, za), Vector3.Right, f, new(rasterZ, H));
                    }
                    if (!frei) continue;   // rundum verdeckt, wird nie gesehen
                    gezeichnet++;
                    puffer.AddRange(new[] { 1f, 0, 0, mx, 0, 1f, 0, u, 0, 0, 1f, mz, f.R, f.G, f.B, 1f });
                }
            }
        if (gezeichnet == 0) return;
        Statistik.ContainerSichtbar += gezeichnet;
        Statistik.DreieckeHuellen += huelle.Dreiecke;

        var paket = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            UseColors = true,
            Mesh = Einzeln(),
            InstanceCount = gezeichnet,
        };
        paket.Buffer = puffer.ToArray();
        eltern.AddChild(new MultiMeshInstance3D
        {
            Multimesh = paket,
            Position = ort,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            VisibilityRangeEnd = Umschaltung,
        });
        Stufen(eltern, huelle.Fertig(Stoffe.Huelle), ort, Umschaltung);
    }

    /// <summary>Einfache Fassung: fern sichtbar mit Schatten, nah nur noch als Schattenkörper.</summary>
    public static void Stufen(Node3D eltern, Mesh netz, Vector3 ort, float ab, float bis = 0)
    {
        eltern.AddChild(new MeshInstance3D { Mesh = netz, Position = ort, VisibilityRangeBegin = ab, VisibilityRangeEnd = bis });
        eltern.AddChild(new MeshInstance3D
        {
            Mesh = netz,
            Position = ort,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.ShadowsOnly,
            VisibilityRangeEnd = ab,
        });
    }
}

public static class Statistik
{
    public static int Container, ContainerSichtbar, DreieckeContainer, DreieckeHuellen;
    public static int[] DreieckeSchiff = new int[3];
    public static int[] DreieckeKran = new int[2];
    public static int[] DreieckeLkw = new int[2];
    public static int ContainerSchiffe;
    public static void Leeren() => Container = ContainerSichtbar = DreieckeHuellen = ContainerSchiffe = 0;
}

public static class Stoffe
{
    public static StandardMaterial3D Lack, Deck, Aufbau, Stahl, Glas, Signal;
    public static ShaderMaterial Huelle, Rumpf, Boden, Wasser;

    static StandardMaterial3D Neu(float rau, float metall = 0) => new()
    {
        VertexColorUseAsAlbedo = true,
        VertexColorIsSrgb = true,
        Roughness = rau,
        Metallic = metall,
    };

    static ShaderMaterial Lade(string name) => new() { Shader = GD.Load<Shader>($"res://shader/{name}.gdshader") };

    public static void Anlegen()
    {
        if (Lack != null) return;
        Lack = Neu(0.6f);
        Deck = Neu(0.85f);
        Aufbau = Neu(0.5f);
        Stahl = Neu(0.65f, 0.2f);
        Glas = Neu(0.08f, 0.3f);
        Signal = Neu(0.45f);
        Huelle = Lade("huelle");
        Rumpf = Lade("rumpf");
        Boden = Lade("boden");
        Wasser = Lade("wasser");
    }
}
