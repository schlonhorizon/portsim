using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Godot;

namespace Portsim.Modelle;

/// <summary>Fasst viele Bauteile eines Modells zu einem Netz zusammen. Ein Kran aus 11 Teilen kostet dann einen Zeichenaufruf statt 11.</summary>
public static class Buendel
{
    /// <param name="lage">Andere Lage einzelner Bauteile im Elternteil, sonst gilt die Ruhelage.</param>
    public static Werkstueck Baue(Modell m, int stufe, Func<Teil, bool> dabei, IReadOnlyDictionary<string, Transform3D>? lage = null)
    {
        var w = new Werkstueck();
        foreach (var t in m.Teile) if (t.Bau != null && dabei(t) && m.Stueck(t, stufe) is { } s) w.Setze(s, Welt(m, t.Name, lage));
        return w;
    }

    public static Transform3D Welt(Modell m, string teil, IReadOnlyDictionary<string, Transform3D>? lage = null)
    {
        var t = m.Teile.First(x => x.Name == teil);
        var hier = lage != null && lage.TryGetValue(teil, out var l) ? l : new Transform3D(Basis.Identity, t.Ort);
        return t.Eltern == null ? hier : Welt(m, t.Eltern, lage) * hier;
    }

    /// <summary>Punkt des Modells im Raum des ganzen Modells.</summary>
    public static Vector3 Punkt(Modell m, string name, IReadOnlyDictionary<string, Transform3D>? lage = null) { var p = m.Punkte.First(q => q.Name == name); return Welt(m, p.Eltern, lage) * p.Ort; }
}

/// <summary>Eine Art von Ding, von dem es viele bewegte gibt. Je Detailstufe ein Sammelnetz, das in jedem Bild neu gefüllt wird.</summary>
public sealed class Sorte
{
    private const int Je = 16; // 12 Werte Lage, 4 eigene
    private sealed class Stufe { public Rid Netz; public MultiMeshInstance3D Knoten = null!; public MultiMesh Halter = null!; public float[] Werte = Array.Empty<float>(); public int Zahl, Platz, Alt = -1; public bool Schatten; }
    private readonly Stufe?[] _stufen;
    private readonly float[] _bis;
    public string Name { get; }
    public float Radius { get; }
    private readonly int _hoechstens;
    private readonly long[] _dreiecke;

    /// <param name="netze">Ein Netz je Stufe, null heißt: ab dort unsichtbar.</param>
    /// <param name="bis">Entfernung, bis zu der jede Stufe gilt. Die letzte darf unendlich sein.</param>
    /// <param name="schattenBis">Stufen bis zu dieser Entfernung werfen Schatten.</param>
    public Sorte(Node3D an, string name, int hoechstens, float radius, Mesh?[] netze, float[] bis, float schattenBis, uint ebene = 1)
    {
        Name = name; Radius = radius; _bis = bis; _hoechstens = Math.Max(1, hoechstens); _stufen = new Stufe?[netze.Length];
        _dreiecke = netze.Select(n => n == null ? 0L : Enumerable.Range(0, n.GetSurfaceCount()).Sum(i => (long)(n is ArrayMesh a ? a.SurfaceGetArrayIndexLen(i) / 3 : 2))).ToArray();
        for (int s = 0; s < netze.Length; s++)
        {
            if (netze[s] is not { } n || n.GetSurfaceCount() == 0) continue;
            var mm = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseCustomData = true, Mesh = n, CustomAabb = new Aabb(new Vector3(-20000, -100, -20000), new Vector3(40000, 400, 40000)) };
            var k = new MultiMeshInstance3D { Multimesh = mm, Name = $"{name}-{s}", GIMode = GeometryInstance3D.GIModeEnum.Disabled, Layers = ebene, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            an.AddChild(k);
            _stufen[s] = new Stufe { Netz = mm.GetRid(), Halter = mm, Knoten = k, Schatten = (s == 0 ? 0 : bis[s - 1]) < schattenBis };
        }
    }

    /// <summary>
    /// Fahrzeuge werfen Schatten nur im Sonnenlicht. Bewegte Sammelnetze zwängen sonst jede Lampe im Hafen, ihren Schatten in jedem Bild neu zu rechnen.
    /// </summary>
    public bool Schatten { set { foreach (var s in _stufen) if (s != null) s.Knoten.CastShadow = value && s.Schatten ? GeometryInstance3D.ShadowCastingSetting.On : GeometryInstance3D.ShadowCastingSetting.Off; } }
    public bool Sichtbar { set { foreach (var s in _stufen) if (s != null) s.Knoten.Visible = value; } }
    public int Gezeichnet => _stufen.Sum(s => s?.Alt > 0 ? s.Alt : 0);
    public long Dreiecke { get { long d = 0; for (int i = 0; i < _stufen.Length; i++) if (_stufen[i] is { Alt: > 0 } s) d += s.Alt * _dreiecke[i]; return d; } }

    public void Beginne() { foreach (var s in _stufen) if (s != null) { s.Zahl = 0; if (s.Werte.Length == 0) s.Werte = new float[_hoechstens * Je]; } }

    /// <summary>Trägt ein Stück ein. Darf aus mehreren Fäden zugleich gerufen werden.</summary>
    public void Zeige(in Transform3D t, float weit, float a, float b = 0, float c = 0, float d = 0)
    {
        int s = 0; while (s < _bis.Length && weit > _bis[s]) s++;
        if (s >= _stufen.Length || _stufen[s] is not { } z) return;
        int i = (Interlocked.Increment(ref z.Zahl) - 1) * Je; if (i >= z.Werte.Length) return;
        var w = z.Werte; var x = t.Basis;
        w[i] = x.X.X; w[i + 1] = x.Y.X; w[i + 2] = x.Z.X; w[i + 3] = t.Origin.X;
        w[i + 4] = x.X.Y; w[i + 5] = x.Y.Y; w[i + 6] = x.Z.Y; w[i + 7] = t.Origin.Y;
        w[i + 8] = x.X.Z; w[i + 9] = x.Y.Z; w[i + 10] = x.Z.Z; w[i + 11] = t.Origin.Z;
        w[i + 12] = a; w[i + 13] = b; w[i + 14] = c; w[i + 15] = d;
    }

    public void Schliesse()
    {
        foreach (var s in _stufen)
        {
            if (s == null) continue;
            int n = Math.Min(s.Zahl, _hoechstens);
            // Der Platz auf der Grafikkarte wächst und schrumpft in Zweierschritten, damit nicht in jedem Bild alles hochgeladen wird
            if (n > s.Platz || s.Platz > 64 && n < s.Platz / 4)
            {
                s.Platz = Math.Min(_hoechstens, (int)System.Numerics.BitOperations.RoundUpToPowerOf2((uint)Math.Max(n, 16)));
                s.Halter.VisibleInstanceCount = -1; s.Halter.InstanceCount = s.Platz; s.Alt = -1;
            }
            if (n > 0) RenderingServer.MultimeshSetBuffer(s.Netz, s.Werte.AsSpan(0, s.Platz * Je));
            if (n != s.Alt) { s.Halter.VisibleInstanceCount = n; s.Alt = n; }
        }
    }
}

/// <summary>Materialien für Sammelnetze. Die drei Grundfarben stehen gepackt in den Werten des einzelnen Stücks.</summary>
public static class Massenstoffe
{
    public static ShaderMaterial Lack = null!, Kran = null!, Kontakt = null!, Kegel = null!;
    public static void Lade(Texture2D muster)
    {
        ShaderMaterial Neu(string n) => new() { Shader = GD.Load<Shader>($"res://shader/{n}.gdshader") };
        Lack = Neu("lack_masse"); Lack.SetShaderParameter("muster", muster);
        Kran = Neu("kran_masse"); Kran.SetShaderParameter("muster", muster); Kran.SetShaderParameter("staubhoehe", 2.6f);
        Kontakt = Neu("kontakt"); Kegel = Neu("kegel");
    }

    public static float Packe(Color c) => (int)(Mathf.Clamp(c.R, 0, 1) * 255 + 0.5f) << 16 | (int)(Mathf.Clamp(c.G, 0, 1) * 255 + 0.5f) << 8 | (int)(Mathf.Clamp(c.B, 0, 1) * 255 + 0.5f);

    public static ArrayMesh Netz(Werkstueck w, bool kran = false) { var l = kran ? Kran : Lack; return w.Netz(l, Stoffe.Glas, Stoffe.Gitter, l); }
    /// <summary>Für ferne Stufen: ohne Schriftzüge.</summary>
    public static ArrayMesh OhneSchrift(Werkstueck w, bool kran = false) => w.Netz(kran ? Kran : Lack, Stoffe.Glas, Stoffe.Gitter);

    /// <summary>Liegende Fläche, u läuft mit x, v mit z.</summary>
    public static ArrayMesh Flaeche(float x0, float x1, float z0, float z1, Material stoff)
    {
        var a = new Godot.Collections.Array(); a.Resize((int)Mesh.ArrayType.Max);
        a[(int)Mesh.ArrayType.Vertex] = new Vector3[] { new(x0, 0, z0), new(x1, 0, z0), new(x1, 0, z1), new(x0, 0, z1) };
        a[(int)Mesh.ArrayType.Normal] = new[] { Vector3.Up, Vector3.Up, Vector3.Up, Vector3.Up };
        a[(int)Mesh.ArrayType.TexUV] = new Vector2[] { new(0, 0), new(1, 0), new(1, 1), new(0, 1) };
        a[(int)Mesh.ArrayType.Index] = new[] { 0, 1, 2, 0, 2, 3 };
        var n = new ArrayMesh(); n.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, a); n.SurfaceSetMaterial(0, stoff);
        return n;
    }
}

/// <summary>Was die Kamera sieht, in jedem Bild einmal gerechnet.</summary>
public sealed class Blickfeld
{
    private Plane[] _ebenen = Array.Empty<Plane>();
    public Vector3 Auge { get; private set; }
    public void Neu(Camera3D k) { _ebenen = k.GetFrustum().ToArray(); Auge = k.GlobalPosition; }
    /// <summary>Kugel im Bild? „rand“ gibt Luft für Schatten und Spiegelbilder.</summary>
    public bool Sieht(Vector3 o, float radius, float rand = 0) { foreach (var e in _ebenen) if (e.DistanceTo(o) > radius + rand) return false; return true; }
}
