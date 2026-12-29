using System;
using System.Collections.Generic;
using Godot;

/// <summary>Kleiner Baukasten für einfache Körper. Die Drehrichtung der Dreiecke wird aus der Normalen bestimmt.</summary>
public sealed class Netz
{
    readonly List<Vector3> _v = new(), _n = new();
    readonly List<Color> _c = new();
    readonly List<Vector2> _u = new(), _u2 = new();
    readonly List<int> _i = new();

    public int Dreiecke => _i.Count / 3;

    int Punkt(Vector3 p, Vector3 n, Color c, Vector2 uv, Vector2 uv2)
    {
        _v.Add(p); _n.Add(n); _c.Add(c); _u.Add(uv); _u2.Add(uv2);
        return _v.Count - 1;
    }

    void Dreieck(int a, int b, int c)
    {
        // Godot: Vorderseite ist im Uhrzeigersinn
        Vector3 kreuz = (_v[b] - _v[a]).Cross(_v[c] - _v[a]);
        Vector3 n = _n[a] + _n[b] + _n[c];
        _i.Add(a);
        if (kreuz.Dot(n) < 0) { _i.Add(b); _i.Add(c); } else { _i.Add(c); _i.Add(b); }
    }

    public void Viereck(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n, Color f, Vector2 mass = default)
    {
        int i = Punkt(a, n, f, new(0, 0), mass);
        Punkt(b, n, f, new(1, 0), mass);
        Punkt(c, n, f, new(1, 1), mass);
        Punkt(d, n, f, new(0, 1), mass);
        Dreieck(i, i + 1, i + 2);
        Dreieck(i, i + 2, i + 3);
    }

    /// <summary>Viereck mit eigenen Normalen und UV je Ecke, für gewölbte Flächen.</summary>
    public void Glatt(ReadOnlySpan<Vector3> p, ReadOnlySpan<Vector3> n, ReadOnlySpan<Vector2> uv, Color f)
    {
        int i = _v.Count;
        for (int k = 0; k < 4; k++) Punkt(p[k], n[k], f, uv[k], default);
        Dreieck(i, i + 1, i + 2);
        Dreieck(i, i + 2, i + 3);
    }

    public void Quader(Vector3 mitte, Vector3 mass, Color f) => Quader(mitte, mass, f, Basis.Identity);

    public void Quader(Vector3 mitte, Vector3 mass, Color f, Basis b)
    {
        Vector3 x = b.X * mass.X / 2, y = b.Y * mass.Y / 2, z = b.Z * mass.Z / 2;
        Seite(mitte, x, y, z, f); Seite(mitte, -x, y, z, f);
        Seite(mitte, y, x, z, f); Seite(mitte, -y, x, z, f);
        Seite(mitte, z, x, y, f); Seite(mitte, -z, x, y, f);
    }

    void Seite(Vector3 m, Vector3 raus, Vector3 a, Vector3 b, Color f)
    {
        Vector3 q = m + raus;
        Viereck(q - a - b, q + a - b, q + a + b, q - a + b, raus.Normalized(), f);
    }

    /// <summary>Balken von a nach b mit rechteckigem Querschnitt.</summary>
    public void Balken(Vector3 a, Vector3 b, float breite, float hoehe, Color f)
    {
        Vector3 r = b - a;
        float l = r.Length();
        if (l < 0.001f) return;
        r /= l;
        Vector3 hilfe = Mathf.Abs(r.Y) > 0.95f ? Vector3.Right : Vector3.Up;
        Vector3 s = r.Cross(hilfe).Normalized();
        Vector3 o = s.Cross(r);
        Quader((a + b) / 2, new(l, hoehe, breite), f, new Basis(r, o, s));
    }

    public void Zylinder(Vector3 a, Vector3 b, float radius, int ecken, Color f)
    {
        Vector3 r = (b - a).Normalized();
        Vector3 hilfe = Mathf.Abs(r.Y) > 0.95f ? Vector3.Right : Vector3.Up;
        Vector3 s = r.Cross(hilfe).Normalized();
        Vector3 o = s.Cross(r);
        for (int k = 0; k < ecken; k++)
        {
            float w0 = Mathf.Tau * k / ecken, w1 = Mathf.Tau * (k + 1) / ecken;
            Vector3 n0 = s * Mathf.Cos(w0) + o * Mathf.Sin(w0), n1 = s * Mathf.Cos(w1) + o * Mathf.Sin(w1);
            Glatt(new[] { a + n0 * radius, b + n0 * radius, b + n1 * radius, a + n1 * radius },
                  new[] { n0, n0, n1, n1 }, new Vector2[4], f);
            Deckel(a, -r, n0, n1, radius, f);
            Deckel(b, r, n0, n1, radius, f);
        }
    }

    void Deckel(Vector3 m, Vector3 n, Vector3 n0, Vector3 n1, float radius, Color f)
    {
        int i = Punkt(m, n, f, default, default);
        Punkt(m + n0 * radius, n, f, default, default);
        Punkt(m + n1 * radius, n, f, default, default);
        Dreieck(i, i + 1, i + 2);
    }

    public void Kugel(Vector3 m, Vector3 radien, int laengs, int quer, Color f)
    {
        Vector3 P(int i, int j)
        {
            float t = Mathf.Pi * i / quer, w = Mathf.Tau * j / laengs;
            return new(Mathf.Cos(t), Mathf.Sin(t) * Mathf.Cos(w), Mathf.Sin(t) * Mathf.Sin(w));
        }
        for (int i = 0; i < quer; i++)
            for (int j = 0; j < laengs; j++)
            {
                Vector3 a = P(i, j), b = P(i + 1, j), c = P(i + 1, j + 1), d = P(i, j + 1);
                Glatt(new[] { m + a * radien, m + b * radien, m + c * radien, m + d * radien },
                      new[] { (a / radien).Normalized(), (b / radien).Normalized(), (c / radien).Normalized(), (d / radien).Normalized() },
                      new Vector2[4], f);
            }
    }

    public void InNetz(ArrayMesh ziel, Material stoff)
    {
        if (_i.Count == 0) return;
        var a = new Godot.Collections.Array();
        a.Resize((int)Mesh.ArrayType.Max);
        a[(int)Mesh.ArrayType.Vertex] = _v.ToArray();
        a[(int)Mesh.ArrayType.Normal] = _n.ToArray();
        a[(int)Mesh.ArrayType.Color] = _c.ToArray();
        a[(int)Mesh.ArrayType.TexUV] = _u.ToArray();
        a[(int)Mesh.ArrayType.TexUV2] = _u2.ToArray();
        a[(int)Mesh.ArrayType.Index] = _i.ToArray();
        ziel.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, a);
        ziel.SurfaceSetMaterial(ziel.GetSurfaceCount() - 1, stoff);
    }

    public ArrayMesh Fertig(Material stoff)
    {
        var m = new ArrayMesh();
        InNetz(m, stoff);
        return m;
    }
}
