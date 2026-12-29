using System.Collections.Generic;
using Godot;

namespace Portsim.Bild;

/// <summary>Setzt Modelle aus einfachen Körpern zusammen. Vorn ist -Z, der Boden liegt bei 0, alles in Metern.</summary>
internal sealed class Bauer
{
    private sealed class Teil
    {
        public readonly List<Vector3> Punkte = new(), Normalen = new();
        public readonly List<Color> Farben = new();
        public readonly List<int> Ecken = new();
    }

    private readonly Teil _koerper = new(), _licht = new();
    private bool _leuchtet;

    private Teil Jetzt => _leuchtet ? _licht : _koerper;

    /// <summary>Ein Viereck. Die Reihenfolge der Ecken ist egal, die Vorderseite zeigt in Richtung der Normale.</summary>
    public void Viereck(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normale, Color farbe)
    {
        var t = Jetzt;
        int u = t.Punkte.Count;
        t.Punkte.AddRange([a, b, c, d]);
        for (int i = 0; i < 4; i++) { t.Normalen.Add(normale); t.Farben.Add(farbe); }
        // Godot zeichnet Vorderseiten im Uhrzeigersinn. Beide Dreiecke zählen, denn bei einem Kreisdeckel ist das erste nur ein Strich
        bool drehen = ((b - a).Cross(c - a) + (c - a).Cross(d - a)).Dot(normale) > 0;
        t.Ecken.AddRange(drehen ? [u, u + 2, u + 1, u, u + 3, u + 2] : [u, u + 1, u + 2, u, u + 2, u + 3]);
    }

    /// <summary>Ein Viereck am Boden mit eigener Farbe je Ecke.</summary>
    public void Viereck(Vector3[] p, Color[] farben)
    {
        int s = Jetzt.Farben.Count;
        Viereck(p[0], p[1], p[2], p[3], Vector3.Up, farben[0]);
        for (int i = 0; i < 4; i++) Jetzt.Farben[s + i] = farben[i];
    }

    public void Kasten(Vector3 mitte, Vector3 mass, Color farbe, Basis? dreh = null)
    {
        var b = dreh ?? Basis.Identity;
        Vector3 x = b.X * mass.X / 2, y = b.Y * mass.Y / 2, z = b.Z * mass.Z / 2;
        foreach (var (n, p, q) in new[] { (x, y, z), (-x, y, z), (y, x, z), (-y, x, z), (z, x, y), (-z, x, y) })
            Viereck(mitte + n - p - q, mitte + n + p - q, mitte + n + p + q, mitte + n - p + q, n.Normalized(), farbe);
    }

    public void Kasten(float x, float y, float z, float bx, float by, float bz, Color farbe) => Kasten(new Vector3(x, y, z), new Vector3(bx, by, bz), farbe);

    /// <summary>Ein Balken von a nach b.</summary>
    public void Strebe(Vector3 a, Vector3 b, float dick, Color farbe)
    {
        var l = b - a;
        Kasten((a + b) / 2, new Vector3(dick, dick, l.Length()), farbe, Basis.LookingAt(l, Mathf.Abs(l.Normalized().Y) > 0.95f ? Vector3.Right : Vector3.Up));
    }

    public void Walze(Vector3 a, Vector3 b, float ra, float rb, Color farbe, int n = 12)
    {
        var l = (b - a).Normalized();
        var u = l.Cross(Mathf.Abs(l.Y) > 0.9f ? Vector3.Right : Vector3.Up).Normalized();
        var v = l.Cross(u);
        var t = Jetzt;
        for (int i = 0; i < n; i++)
        {
            float w0 = Mathf.Tau * i / n, w1 = Mathf.Tau * (i + 1) / n;
            Vector3 r0 = u * Mathf.Cos(w0) + v * Mathf.Sin(w0), r1 = u * Mathf.Cos(w1) + v * Mathf.Sin(w1);
            int s = t.Normalen.Count;
            Viereck(a + r0 * ra, a + r1 * ra, b + r1 * rb, b + r0 * rb, (r0 + r1).Normalized(), farbe);
            t.Normalen[s] = t.Normalen[s + 3] = r0; // rund aussehen lassen
            t.Normalen[s + 1] = t.Normalen[s + 2] = r1;
            Viereck(a, a, a + r0 * ra, a + r1 * ra, -l, farbe);
            Viereck(b, b, b + r0 * rb, b + r1 * rb, l, farbe);
        }
    }

    /// <summary>Rad mit Achse quer zur Fahrt.</summary>
    public void Rad(float x, float z, float radius, float breit, Color? felge = null)
    {
        float s = Mathf.Sign(x);
        Walze(new Vector3(x - breit / 2, radius, z), new Vector3(x + breit / 2, radius, z), radius, radius, new Color(0.13f, 0.13f, 0.135f), 16);
        Walze(new Vector3(x + s * (breit / 2 - 0.05f), radius, z), new Vector3(x + s * (breit / 2 + 0.012f), radius, z), radius * 0.52f, radius * 0.46f, felge ?? new Color(0.55f, 0.55f, 0.53f), 12);
    }

    /// <summary>Leuchtet nachts. Alpha der Farbe ist die Stärke.</summary>
    public void Licht(Vector3 mitte, Vector3 mass, Color farbe, Basis? dreh = null)
    {
        _leuchtet = true;
        Kasten(mitte, mass, farbe, dreh);
        _leuchtet = false;
    }

    /// <summary>Fachwerkträger von a nach b mit vier Gurten.</summary>
    public void Fachwerk(Vector3 a, Vector3 b, float breitA, float breitB, int felder, float dick, Color farbe)
    {
        var l = (b - a).Normalized();
        var u = l.Cross(Mathf.Abs(l.Y) > 0.95f ? Vector3.Forward : Vector3.Up).Normalized();
        var v = l.Cross(u);
        Vector3 Ecke(int feld, int nr)
        {
            float t = (float)feld / felder, h = Mathf.Lerp(breitA, breitB, t) / 2;
            return a.Lerp(b, t) + u * (nr is 0 or 3 ? h : -h) + v * (nr < 2 ? h : -h);
        }
        for (int nr = 0; nr < 4; nr++)
        {
            Strebe(Ecke(0, nr), Ecke(felder, nr), dick, farbe);
            for (int f = 0; f < felder; f++)
            {
                int nach = (nr + 1) % 4;
                Strebe(Ecke(f, f % 2 == 0 ? nr : nach), Ecke(f + 1, f % 2 == 0 ? nach : nr), dick * 0.55f, farbe);
            }
        }
    }

    /// <summary>Oberfläche eines Haufens in einem Kasten, Unterkante bei 0. Am Rand bleibt „rand“ von der Höhe stehen.</summary>
    public static ArrayMesh Haufen(float breit, float lang, float hoch, float rand, Material stoff)
    {
        const int n = 12, m = 18;
        var b = new Bauer();
        Vector3 P(int i, int j)
        {
            float u = 2f * i / n - 1, v = 2f * j / m - 1, buckel = (1 - u * u) * (1 - v * v * v * v);
            return new Vector3(u * breit / 2, hoch * (rand + (1 - rand) * buckel * (0.9f + 0.1f * Mathf.Sin(i * 2.1f + j * 1.7f))), v * lang / 2);
        }
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
            {
                Vector3 p = P(i, j), q = P(i + 1, j), r = P(i + 1, j + 1), s = P(i, j + 1);
                var norm = (r - p).Cross(s - q).Normalized();
                b.Viereck(p, q, r, s, norm.Y < 0 ? -norm : norm, Colors.White);
            }
        return b.Netz(stoff);
    }

    public ArrayMesh Netz(Material koerper, Material? leuchte = null)
    {
        var netz = new ArrayMesh();
        foreach (var (t, m) in new[] { (_koerper, koerper), (_licht, leuchte) })
        {
            if (t.Punkte.Count == 0) continue;
            using var a = new Godot.Collections.Array(); // ohne using räumt .NET das Feld manchmal weg, während Godot es noch liest
            a.Resize((int)Mesh.ArrayType.Max);
            a[(int)Mesh.ArrayType.Vertex] = t.Punkte.ToArray();
            a[(int)Mesh.ArrayType.Normal] = t.Normalen.ToArray();
            a[(int)Mesh.ArrayType.Color] = t.Farben.ToArray();
            a[(int)Mesh.ArrayType.Index] = t.Ecken.ToArray();
            netz.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, a);
            netz.SurfaceSetMaterial(netz.GetSurfaceCount() - 1, m);
        }
        return netz;
    }
}
