using System;
using Godot;

/// <summary>
/// Containerschiff 400 × 61 m, Längsachse x, Ursprung mittschiffs auf der Wasserlinie.
/// Drei Detailstufen, sechs Materialien.
/// </summary>
public static class Schiff
{
    public const float Laenge = 400, Breite = 61, Tiefgang = 16, Deck = 17;
    public const float Luke = Deck + 2.4f;
    const float BuchtRaster = 15.2f;
    const float BrueckeX = 82, SchornsteinX = -106;

    static readonly ArrayMesh[] Stufe = new ArrayMesh[3];

    /// <summary>Halbe Breite an der Stelle x (Meter) in Höhe y (Meter über Wasser).</summary>
    static float Halb(float x, float y)
    {
        float h = Mathf.Clamp((y + Tiefgang) / (Tiefgang + Deck), 0, 1);
        float w = Mathf.Pow(Mathf.Clamp(h / 0.14f, 0.02f, 1), 0.35f);      // runde Kimm
        if (x > 105)
        {
            float t = Mathf.Min((x - 105) / 95f, 1);
            float unten = 1 - Mathf.Pow(t, 1.7f), oben = 1 - Mathf.Pow(t, 4.0f);
            w *= Mathf.Lerp(unten, oben, h * h);
        }
        else if (x < -110)
        {
            float t = Mathf.Min((-110 - x) / 90f, 1);
            float unten = 1 - Mathf.Pow(t, 1.3f) * 0.96f, oben = 1 - 0.12f * t * t;
            w *= Mathf.Lerp(unten, oben, Mathf.SmoothStep(0.3f, 0.62f, h));
        }
        return Breite / 2 * w;
    }

    static Vector3 Haut(float x, float y, int seite)
    {
        float vor = x > 105 ? Mathf.Pow((x - 105) / 95f, 2) * Mathf.Max(y, 0) * 0.35f : 0;   // Bug neigt sich nach vorn
        return new(x + vor - (x > 105 ? 6f * Mathf.Pow((x - 105) / 95f, 2) : 0), y, seite * Halb(x, y));
    }

    static float DeckX(float x) => Haut(x, Deck, 1).X;

    public static ArrayMesh Netz(int stufe) => Stufe[stufe] ??= Bauen(stufe);

    static ArrayMesh Bauen(int stufe)
    {
        Netz rumpf = new(), deck = new(), aufbau = new(), stahl = new(), glas = new(), signal = new();
        int laengs = new[] { 236, 70, 26 }[stufe], ringe = new[] { 48, 14, 6 }[stufe];
        Color blau = new("24476b"), weiss = new("d9d8d0"), grau = new("7d8286"), rot = new("6e3a30"),
              gelb = new("c79a2c"), orange = new("d9601a"), dunkel = new("14202b");

        // Rumpf
        float X(int i) => -Laenge / 2 + Laenge * i / laengs;
        float Y(int j) => -Tiefgang + (Tiefgang + Deck) * j / ringe;
        Vector3 Normale(float x, float y, int s)
        {
            Vector3 a = Haut(Mathf.Min(x + 0.5f, 200), y, s) - Haut(Mathf.Max(x - 0.5f, -200), y, s);
            Vector3 b = Haut(x, Mathf.Min(y + 0.3f, Deck), s) - Haut(x, Mathf.Max(y - 0.3f, -Tiefgang), s);
            Vector3 n = a.Cross(b).Normalized();
            return n.Z * s < 0 ? -n : n;
        }
        foreach (int s in new[] { -1, 1 })
            for (int i = 0; i < laengs; i++)
                for (int j = 0; j < ringe; j++)
                {
                    float x0 = X(i), x1 = X(i + 1), y0 = Y(j), y1 = Y(j + 1);
                    rumpf.Glatt(new[] { Haut(x0, y0, s), Haut(x1, y0, s), Haut(x1, y1, s), Haut(x0, y1, s) },
                        new[] { Normale(x0, y0, s), Normale(x1, y0, s), Normale(x1, y1, s), Normale(x0, y1, s) },
                        new Vector2[] { new(x0, y0), new(x1, y0), new(x1, y1), new(x0, y1) }, blau);
                }
        for (int j = 0; j < ringe; j++)     // Spiegelheck
        {
            float y0 = Y(j), y1 = Y(j + 1);
            Vector3 n = Vector3.Left;
            rumpf.Glatt(new[] { Haut(-200, y0, -1), Haut(-200, y0, 1), Haut(-200, y1, 1), Haut(-200, y1, -1) },
                new[] { n, n, n, n }, new Vector2[] { new(-30, y0), new(30, y0), new(30, y1), new(-30, y1) }, blau);
        }
        for (int i = 0; i < laengs; i++)
            deck.Viereck(Haut(X(i), Deck, -1), Haut(X(i + 1), Deck, -1), Haut(X(i + 1), Deck, 1), Haut(X(i), Deck, 1), Vector3.Up, rot);

        // Schanzkleid und Reling
        foreach (int s in new[] { -1, 1 })
            for (int i = 0; i < laengs; i++)
            {
                Vector3 a = Haut(X(i), Deck, s), b = Haut(X(i + 1), Deck, s);
                if (stufe == 0)
                {
                    stahl.Quader(a + Vector3.Up * 0.55f, new(0.07f, 1.1f, 0.07f), weiss);
                    for (int k = 1; k <= 3; k++)
                        stahl.Balken(a + Vector3.Up * 0.36f * k, b + Vector3.Up * 0.36f * k, 0.05f, 0.05f, weiss);
                }
                else if (stufe == 1)
                    stahl.Balken(a + Vector3.Up * 0.9f, b + Vector3.Up * 0.9f, 0.08f, 0.35f, weiss);
            }

        // Lukendeckel und Laschbrücken
        foreach (var (x, reihen, _) in Buchten())
        {
            float w = reihen * 2.5f;
            if (stufe < 2)
                for (int k = 0; k < 4; k++)
                    deck.Quader(new(x, Deck + 1.2f, (k - 1.5f) * w / 4), new(12.6f, 2.35f, w / 4 - 0.25f), rot);
            else
                deck.Quader(new(x, Deck + 1.2f, 0), new(12.6f, 2.35f, w), rot);

            float lx = x + BuchtRaster / 2;
            if (stufe == 0)
            {
                int stuetzen = reihen / 2;
                for (int k = 0; k <= stuetzen; k++)
                {
                    float z = -w / 2 + k * 5f;
                    stahl.Quader(new(lx - 0.7f, Deck + 5, z), new(0.25f, 10, 0.3f), grau);
                    stahl.Quader(new(lx + 0.7f, Deck + 5, z), new(0.25f, 10, 0.3f), grau);
                    if (k < stuetzen)
                    {
                        stahl.Balken(new(lx, Deck + 2.4f, z), new(lx, Deck + 10, z + 5), 0.12f, 0.12f, grau);
                        stahl.Balken(new(lx, Deck + 10, z), new(lx, Deck + 2.4f, z + 5), 0.12f, 0.12f, grau);
                    }
                }
                for (int e = 1; e <= 4; e++)
                {
                    stahl.Quader(new(lx, Deck + 2.5f * e, 0), new(1.5f, 0.15f, w), grau);
                    stahl.Quader(new(lx - 0.7f, Deck + 2.5f * e + 1, 0), new(0.05f, 0.05f, w), gelb);
                    stahl.Quader(new(lx + 0.7f, Deck + 2.5f * e + 1, 0), new(0.05f, 0.05f, w), gelb);
                }
            }
            else if (stufe == 1)
                for (int e = 1; e <= 4; e++)
                    stahl.Quader(new(lx, Deck + 2.5f * e, 0), new(1.5f, 0.3f, w), grau);
        }

        // Brücke
        Insel(aufbau, glas, stahl, stufe, new(BrueckeX, Deck, 0), 11, 44, 11, weiss, dunkel, grau);
        aufbau.Quader(new(BrueckeX, Deck + 34.6f, 0), new(10, 3.2f, Breite), weiss);
        glas.Quader(new(BrueckeX + 0.3f, Deck + 35.1f, 0), new(10.2f, 1.3f, Breite - 1.5f), dunkel);
        aufbau.Quader(new(BrueckeX, Deck + 36.6f, 0), new(11, 0.5f, 30), weiss);
        // Maschinenhaus mit Schornstein
        Insel(aufbau, glas, stahl, stufe, new(SchornsteinX, Deck, 0), 13, 30, 8, weiss, dunkel, grau);
        signal.Quader(new(SchornsteinX, Deck + 30, 0), new(10, 11, 13), new("8a2a22"));
        signal.Quader(new(SchornsteinX, Deck + 32, 0), new(10.1f, 2.2f, 13.1f), weiss);

        if (stufe < 2)
        {
            int ecken = stufe == 0 ? 20 : 8;
            for (int k = 0; k < 5; k++)
                stahl.Zylinder(new(SchornsteinX - 3 + k * 1.5f, Deck + 35, 0), new(SchornsteinX - 3.4f + k * 1.5f, Deck + 38.5f, 0), 0.5f, ecken, dunkel);
            stahl.Zylinder(new(BrueckeX, Deck + 36, 0), new(BrueckeX, Deck + 43, 0), 0.35f, ecken, weiss);
            stahl.Quader(new(BrueckeX, Deck + 40, 0), new(0.4f, 0.4f, 6), weiss);
            stahl.Zylinder(new(DeckX(188), Deck, 0), new(DeckX(188), Deck + 15, 0), 0.4f, ecken, weiss);
            foreach (int s in new[] { -1, 1 })
            {
                // Rettungsboote mit Aussetzkran
                Vector3 b = new(BrueckeX, Deck + 9, s * 25);
                signal.Kugel(b, new(5.2f, 1.7f, 1.7f), stufe == 0 ? 24 : 8, stufe == 0 ? 20 : 6, orange);
                foreach (int e in new[] { -1, 1 })
                    stahl.Balken(new(BrueckeX + e * 3, Deck + 6, s * 21), new(BrueckeX + e * 3, Deck + 13, s * 26), 0.3f, 0.4f, weiss);
            }
        }
        if (stufe == 0)
        {
            foreach (float x in new[] { -194f, -190f, 176f, 181f })
                foreach (int s in new[] { -1, 1 })
                {
                    float z = s * Halb(x, Deck) * 0.45f;
                    signal.Zylinder(new(DeckX(x), Deck + 1.3f, z - 1.6f), new(DeckX(x), Deck + 1.3f, z + 1.6f), 0.9f, 24, new("3f6b4d"));
                    signal.Quader(new(DeckX(x), Deck + 0.5f, z), new(1.6f, 1, 4.2f), new("3f6b4d"));
                    for (int k = 0; k < 4; k++)
                    {
                        Vector3 p = new(DeckX(x) + 2, Deck, s * Halb(x, Deck) * 0.85f - s * k * 0.9f);
                        stahl.Zylinder(p, p + Vector3.Up * 1.1f, 0.3f, 14, gelb);
                    }
                }
            foreach (int s in new[] { -1, 1 })
                stahl.Quader(Haut(172, Deck - 5, s), new(3, 3, 0.8f), new("1a1d20"));
        }

        var fertig = new ArrayMesh();
        rumpf.InNetz(fertig, Stoffe.Rumpf);
        deck.InNetz(fertig, Stoffe.Deck);
        aufbau.InNetz(fertig, Stoffe.Aufbau);
        stahl.InNetz(fertig, Stoffe.Stahl);
        glas.InNetz(fertig, Stoffe.Glas);
        signal.InNetz(fertig, Stoffe.Signal);
        Statistik.DreieckeSchiff[stufe] = rumpf.Dreiecke + deck.Dreiecke + aufbau.Dreiecke + stahl.Dreiecke + glas.Dreiecke + signal.Dreiecke;
        return fertig;
    }

    static void Insel(Netz aufbau, Netz glas, Netz stahl, int stufe, Vector3 fuss, float lang, float breit, int decks, Color weiss, Color dunkel, Color grau)
    {
        const float h = 3;
        if (stufe == 2)
        {
            aufbau.Quader(fuss + Vector3.Up * decks * h / 2, new(lang, decks * h, breit), weiss);
            return;
        }
        for (int d = 0; d < decks; d++)
        {
            Vector3 m = fuss + Vector3.Up * (d + 0.5f) * h;
            aufbau.Quader(m, new(lang, h - 0.25f, breit), weiss);
            aufbau.Quader(m + Vector3.Up * h / 2, new(lang + 1.6f, 0.25f, breit + 1.6f), weiss);
            foreach (int s in new[] { -1, 1 })
            {
                if (stufe == 1)
                {
                    glas.Quader(m + new Vector3(s * lang / 2, 0.2f, 0), new(0.08f, 0.9f, breit - 3), dunkel);
                    continue;
                }
                int fenster = (int)(breit / 2.4f);
                for (int k = 0; k < fenster; k++)
                    glas.Quader(m + new Vector3(s * lang / 2, 0.2f, (k - (fenster - 1) / 2f) * 2.4f), new(0.08f, 0.95f, 1.1f), dunkel);
                // Treppe je Deck
                for (int k = 0; k < 9; k++)
                {
                    float t = (k + 0.5f) / 9f;
                    stahl.Quader(m + new Vector3((d % 2 == 0 ? 1 : -1) * (t - 0.5f) * 5, (t - 0.5f) * h, s * (breit / 2 + 0.45f)), new(0.4f, 0.06f, 0.8f), grau);
                }
                stahl.Quader(m + new Vector3(0, -0.4f, s * (breit / 2 + 0.85f)), new(lang + 1.6f, 0.05f, 0.05f), grau);
            }
        }
    }

    /// <summary>Lage der Buchten auf Deck: Mitte x, Containerreihen quer, höchste Lage.</summary>
    static (float X, int Reihen, int Lagen)[] Buchten()
    {
        var l = new System.Collections.Generic.List<(float, int, int)>();
        for (int k = 0; k < 5; k++) l.Add((-184 + k * BuchtRaster, k == 0 ? 20 : 24, 8 + Math.Min(k, 1)));
        for (int k = 0; k < 11; k++) l.Add((-88 + k * BuchtRaster, 24, 10));
        l.Add((98, 24, 8)); l.Add((98 + BuchtRaster, 24, 7)); l.Add((98 + 2 * BuchtRaster, 22, 7)); l.Add((98 + 3 * BuchtRaster, 20, 6));
        return l.ToArray();
    }

    public static void Setzen(Node3D eltern, Vector3 ort, Random zufall)
    {
        const float nah = 450, mittel = 1400;
        eltern.AddChild(new MeshInstance3D
        {
            Mesh = Netz(0), Position = ort, VisibilityRangeEnd = nah,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        });
        Stapel.Stufen(eltern, Netz(1), ort, nah, mittel);
        eltern.AddChild(new MeshInstance3D { Mesh = Netz(2), Position = ort, VisibilityRangeBegin = mittel });

        int vorher = Statistik.Container;
        foreach (var (x, reihen, lagen) in Buchten())
        {
            var h = new int[1, reihen];
            for (int r = 0; r < reihen; r++) h[0, r] = lagen - (zufall.Next(4) == 0 ? 1 : 0);
            Stapel.Bauen(eltern, ort + new Vector3(x, Luke, 0), h, 12.7f, 2.5f, zufall);
        }
        Statistik.ContainerSchiffe += Statistik.Container - vorher;
    }
}
