using System;
using Godot;

/// <summary>Containerbrücke. Ursprung an der Kaikante in Kranmitte, Ausleger zeigt nach +z (Wasser).</summary>
public static class Kran
{
    const float VornZ = -3, HintenZ = -33, Spur = 9, Traeger = 50;
    static readonly ArrayMesh[,] Fertig = new ArrayMesh[2, 2];

    static ArrayMesh Bauen(int stufe, int farbe)
    {
        var n = new Netz();
        Color f = farbe == 0 ? new("2f6d9c") : new("b5452f"), grau = new("8b9094"), gelb = new("d0a22e"), hell = new("d8d8d2");
        foreach (int s in new[] { -1, 1 })
        {
            float x = s * Spur;
            foreach (float z in new[] { VornZ, HintenZ })
            {
                n.Balken(new(x, 2, z), new(x, Traeger, z), 1.5f, 1.5f, f);
                n.Quader(new(s * 11, 0.9f, z), new(5, 1.4f, 1.2f), grau);
            }
            n.Balken(new(x, 16, VornZ), new(x, 16, HintenZ), 1.2f, 1.8f, f);
            n.Balken(new(x, 16, VornZ), new(x, 48, HintenZ), 0.7f, 0.7f, f);
            n.Balken(new(s * 3.2f, Traeger, -56), new(s * 3.2f, Traeger, 68), 1.0f, 2.4f, f);      // Träger und Ausleger
            n.Balken(new(x, Traeger, VornZ), new(s * 3, 78, -8), 1, 1, f);
            n.Balken(new(s * 3, 78, -8), new(x, Traeger, HintenZ), 0.7f, 0.7f, f);
            n.Balken(new(s * 3, 78, -8), new(s * 3.2f, 51, 34), 0.35f, 0.35f, f);
            n.Balken(new(s * 3, 78, -8), new(s * 3.2f, 51, 64), 0.35f, 0.35f, f);
        }
        foreach (float z in new[] { VornZ, HintenZ })
        {
            n.Balken(new(-Spur - 4, 2.2f, z), new(Spur + 4, 2.2f, z), 1.2f, 1.4f, f);
            n.Balken(new(-Spur, 16, z), new(Spur, 16, z), 1.1f, 1.5f, f);
            n.Balken(new(-Spur, Traeger, z), new(Spur, Traeger, z), 1.1f, 1.8f, f);
        }
        n.Quader(new(0, 78, -8), new(7, 1, 1), f);
        n.Quader(new(0, Traeger + 4.2f, -42), new(8.5f, 5.5f, 15), hell);
        n.Quader(new(0, Traeger, 68), new(7, 1.6f, 1), gelb);

        if (stufe == 0)
        {
            foreach (int s in new[] { -1, 1 })
            {
                foreach (float z in new[] { VornZ, HintenZ })
                    for (int k = 0; k < 4; k++)
                        n.Zylinder(new(s * (9.4f + k * 1.1f), 0.4f, z - 0.35f), new(s * (9.4f + k * 1.1f), 0.4f, z + 0.35f), 0.4f, 12, grau);
                for (int k = 0; k < 40; k++)       // Laufsteg am Ausleger
                {
                    float z = -54 + k * 3.05f;
                    n.Quader(new(s * 4.9f, Traeger + 1.4f, z), new(0.06f, 1.1f, 0.06f), gelb);
                }
                n.Quader(new(s * 4.3f, Traeger + 0.85f, 6), new(1.2f, 0.08f, 122), grau);
                n.Quader(new(s * 4.9f, Traeger + 1.95f, 6), new(0.06f, 0.06f, 122), gelb);
                n.Quader(new(s * 4.9f, Traeger + 1.45f, 6), new(0.06f, 0.06f, 122), gelb);
            }
            for (int k = 0; k < 25; k++)
                n.Quader(new(0, Traeger + 1.3f, -54 + k * 5), new(6, 0.25f, 0.25f), f);
            for (int k = 0; k < 24; k++)           // Fachwerk oben
                n.Balken(new(k % 2 == 0 ? -3 : 3, Traeger + 1.3f, -54 + k * 5), new(k % 2 == 0 ? 3 : -3, Traeger + 1.3f, -49 + k * 5), 0.15f, 0.15f, f);
            for (int e = 0; e < 12; e++)           // Treppenturm
            {
                float y = 2 + e * 4, r = e % 2 == 0 ? 1 : -1;
                n.Quader(new(-Spur - 1.6f, y + 4, HintenZ), new(1.4f, 0.1f, 5.5f), grau);
                for (int k = 0; k < 14; k++)
                    n.Quader(new(-Spur - 1.6f, y + (k + 0.5f) * 4 / 14f, HintenZ + r * (-2 + k * 0.29f)), new(0.9f, 0.05f, 0.27f), grau);
                foreach (int s in new[] { -1, 1 })
                    n.Balken(new(-Spur - 1.6f + s * 0.5f, y + 1, HintenZ - r * 2), new(-Spur - 1.6f + s * 0.5f, y + 5, HintenZ + r * 2), 0.05f, 0.05f, gelb);
            }
        }
        Statistik.DreieckeKran[stufe] = n.Dreiecke;
        return n.Fertig(Stoffe.Lack);
    }

    public static void Setzen(Node3D eltern, Vector3 ort, int farbe)
    {
        const float nah = 450;
        Mesh a = Fertig[0, farbe] ??= Bauen(0, farbe), b = Fertig[1, farbe] ??= Bauen(1, farbe);
        eltern.AddChild(new MeshInstance3D
        {
            Mesh = a, Position = ort, VisibilityRangeEnd = nah,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        });
        Stapel.Stufen(eltern, b, ort, nah);
    }

    public static ArrayMesh Katze()
    {
        var n = new Netz();
        n.Quader(new(0, 0, 0), new(8, 1.2f, 6), new("d0a22e"));
        n.Quader(new(2.2f, -2, 4.2f), new(2.2f, 2.6f, 2.4f), new("d8d8d2"));
        n.Quader(new(2.2f, -2.2f, 5.42f), new(2, 1.6f, 0.05f), new("14202b"));
        return n.Fertig(Stoffe.Lack);
    }

    public static ArrayMesh Seil()
    {
        var n = new Netz();     // Höhe 1, wird gestreckt
        foreach (int x in new[] { -1, 1 })
            foreach (int z in new[] { -1, 1 })
                n.Quader(new(x * 2.5f, -0.5f, z), new(0.06f, 1, 0.06f), new("202020"));
        return n.Fertig(Stoffe.Lack);
    }

    public static ArrayMesh Greifer()
    {
        var n = new Netz();
        n.Quader(new(0, 0.3f, 0), new(12.2f, 0.5f, 0.9f), new("e0b030"));
        n.Quader(new(0, 0.9f, 0), new(5.5f, 0.8f, 2.2f), new("e0b030"));
        foreach (int e in new[] { -1, 1 }) n.Quader(new(e * 6, 0.2f, 0), new(0.4f, 0.5f, 2.44f), new("e0b030"));
        Stapel.Container(n, new(0, -Stapel.H, 0), Colors.White);
        return n.Fertig(Stoffe.Lack);
    }

    /// <summary>Stellung der Katze: (z der Katze, Höhe des Greifers) zur Zeit t.</summary>
    public static (float Z, float Y) Stellung(double t, int nummer)
    {
        double p = (t / 80.0 + nummer * 0.381966) % 1.0;
        float land = -18, schiff = 8 + nummer * 7 % 50;
        const float oben = 45.5f;
        static float Hub(double q) => Mathf.SmoothStep(0, 1, 1 - Mathf.Abs((float)q * 2 - 1));
        if (p < 0.3) return (land, Mathf.Lerp(oben, 5.5f, Hub(p / 0.3)));
        if (p < 0.5) return (Mathf.Lerp(land, schiff, Mathf.SmoothStep(0, 1, (float)((p - 0.3) / 0.2))), oben);
        if (p < 0.8) return (schiff, Mathf.Lerp(oben, 43.5f, Hub((p - 0.5) / 0.3)));
        return (Mathf.Lerp(schiff, land, Mathf.SmoothStep(0, 1, (float)((p - 0.8) / 0.2))), oben);
    }
}
