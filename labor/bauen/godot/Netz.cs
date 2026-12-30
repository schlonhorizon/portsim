using System;
using System.Collections.Generic;
using Godot;
using Portsim.Labor.Bauen;

namespace Portsim.Labor.Bild;

/// <summary>Der Bauzustand rechnet in Millimetern (x Ost, y Nord), das Bild in Metern. Norden ist -Z, die Südwestecke der Karte liegt im Ursprung.</summary>
internal static class Lage
{
    public static Vector3 V(P p, float hoehe = 0) => new(p.X / 1000f, hoehe, -p.Y / 1000f);
    public static Vector3 V(double xMm, double yMm, float hoehe) => new((float)(xMm / 1000), hoehe, (float)(-yMm / 1000));
    public static P Mm(Vector3 v) => new(Mathf.RoundToInt(v.X * 1000), Mathf.RoundToInt(-v.Z * 1000));
    public static Vector2 Flach(P p) => new(p.X / 1000f, -p.Y / 1000f);
    public const float Kai = Mass.Kaihoehe / 1000f;
}

/// <summary>Sammelt Dreiecke mit Farbe und macht daraus ein Netz. Die sichtbare Seite ergibt sich aus der Richtung, in die die Fläche zeigen soll.</summary>
public sealed class Netz
{
    private readonly List<Vector3> _punkte = new(), _normalen = new();
    private readonly List<Color> _farben = new();

    public int Dreiecke => _punkte.Count / 3;

    /// <param name="nach">Ungefähr die Richtung, aus der man die Fläche sieht.</param>
    public void Dreieck(Vector3 a, Vector3 b, Vector3 c, Color farbe, Vector3 nach)
    {
        var n = (c - a).Cross(b - a);
        if (n.Dot(nach) < 0) { (b, c) = (c, b); n = -n; }
        n = n.LengthSquared() > 1e-12f ? n.Normalized() : nach.Normalized();
        _punkte.Add(a); _punkte.Add(b); _punkte.Add(c);
        _normalen.Add(n); _normalen.Add(n); _normalen.Add(n);
        _farben.Add(farbe); _farben.Add(farbe); _farben.Add(farbe);
    }

    /// <summary>Mit eigener Normale je Ecke, für glattes Gelände.</summary>
    public void Dreieck(Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc, Color fa, Color fb, Color fc)
    {
        if ((c - a).Cross(b - a).Dot(na + nb + nc) < 0) { (b, c) = (c, b); (nb, nc) = (nc, nb); (fb, fc) = (fc, fb); }
        _punkte.Add(a); _punkte.Add(b); _punkte.Add(c);
        _normalen.Add(na); _normalen.Add(nb); _normalen.Add(nc);
        _farben.Add(fa); _farben.Add(fb); _farben.Add(fc);
    }

    public void Viereck(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color farbe, Vector3 nach)
    {
        Dreieck(a, b, c, farbe, nach);
        Dreieck(a, c, d, farbe, nach);
    }

    /// <summary>Ein konvexes Vieleck als Fächer.</summary>
    public void Vieleck(IReadOnlyList<Vector3> ecken, Color farbe, Vector3 nach)
    {
        for (int i = 1; i + 1 < ecken.Count; i++) Dreieck(ecken[0], ecken[i], ecken[i + 1], farbe, nach);
    }

    /// <summary>Ein Quader, dessen Grundfläche beliebig gedreht ist. laengs und quer sind die halben Kanten am Boden.</summary>
    public void Quader(Vector3 mitteUnten, Vector3 laengs, Vector3 quer, float hoch, Color farbe)
    {
        Vector3 o = Vector3.Up * hoch;
        Vector3 a = mitteUnten - laengs - quer, b = mitteUnten + laengs - quer, c = mitteUnten + laengs + quer, d = mitteUnten - laengs + quer;
        Viereck(a + o, b + o, c + o, d + o, farbe, Vector3.Up);
        Viereck(a, b, b + o, a + o, farbe, -quer);
        Viereck(c, d, d + o, c + o, farbe, quer);
        Viereck(b, c, c + o, b + o, farbe, laengs);
        Viereck(d, a, a + o, d + o, farbe, -laengs);
    }

    /// <summary>Ein Balken zwischen zwei Punkten mit quadratischem Querschnitt.</summary>
    public void Balken(Vector3 von, Vector3 nach, float dick, Color farbe)
    {
        Vector3 r = nach - von;
        if (r.LengthSquared() < 1e-8f) return;
        Vector3 seite = r.Cross(Mathf.Abs(r.Normalized().Y) > 0.95f ? Vector3.Right : Vector3.Up).Normalized() * dick / 2, hoch = r.Cross(seite).Normalized() * dick / 2;
        Vector3 a = von - seite - hoch, b = von + seite - hoch, c = von + seite + hoch, d = von - seite + hoch;
        Viereck(a, b, b + r, a + r, farbe, -hoch);
        Viereck(b, c, c + r, b + r, farbe, seite);
        Viereck(c, d, d + r, c + r, farbe, hoch);
        Viereck(d, a, a + r, d + r, farbe, -seite);
        Viereck(a, b, c, d, farbe, -r);
        Viereck(a + r, b + r, c + r, d + r, farbe, r);
    }

    /// <summary>Eine stehende Walze mit n Seiten.</summary>
    public void Walze(Vector3 mitteUnten, float radius, float hoch, Color farbe, int seiten = 10)
    {
        for (int i = 0; i < seiten; i++)
        {
            float w0 = Mathf.Tau * i / seiten, w1 = Mathf.Tau * (i + 1) / seiten;
            Vector3 a = mitteUnten + new Vector3(Mathf.Cos(w0), 0, Mathf.Sin(w0)) * radius, b = mitteUnten + new Vector3(Mathf.Cos(w1), 0, Mathf.Sin(w1)) * radius, o = Vector3.Up * hoch;
            Viereck(a, b, b + o, a + o, farbe, (a + b) / 2 - mitteUnten);
            Dreieck(mitteUnten + o, a + o, b + o, farbe, Vector3.Up);
        }
    }

    public ArrayMesh? Baue(Material material)
    {
        if (_punkte.Count == 0) return null;
        using var teile = new Godot.Collections.Array(); // ohne using räumt .NET das Feld manchmal weg, während Godot es noch liest
        teile.Resize((int)Mesh.ArrayType.Max);
        teile[(int)Mesh.ArrayType.Vertex] = _punkte.ToArray();
        teile[(int)Mesh.ArrayType.Normal] = _normalen.ToArray();
        teile[(int)Mesh.ArrayType.Color] = _farben.ToArray();
        var netz = new ArrayMesh();
        netz.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, teile);
        netz.SurfaceSetMaterial(0, material);
        return netz;
    }
}
