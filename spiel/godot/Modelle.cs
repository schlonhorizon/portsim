using System.Collections.Generic;
using Godot;

namespace Portsim.Bild;

/// <summary>Alle Modelle des Hafens. Vorläufig einfach gehalten, aber in echten Maßen.</summary>
internal static class Modelle
{
    private static readonly Color Dunkel = new(0.17f, 0.17f, 0.18f), Glas = new(0.10f, 0.14f, 0.17f), Weiss = new(0.86f, 0.86f, 0.83f), Grau = new(0.48f, 0.49f, 0.49f), Stahl = new(0.36f, 0.37f, 0.38f);
    public static readonly Color Lampe = new(1f, 0.90f, 0.72f, 1f), Kaltlicht = new(0.88f, 0.94f, 1f, 1f), Rueck = new(0.95f, 0.08f, 0.05f, 0.45f), Gelblicht = new(1f, 0.62f, 0.10f, 0.7f);

    /// <summary>Kopf der Terminalzugmaschine, Ursprung an der Vorderachse. Kabine für eine Person, links versetzt.</summary>
    public static void Zugmaschine(Bauer b)
    {
        var gelb = new Color(0.88f, 0.62f, 0.12f);
        b.Kasten(0, 0.95f, 1.35f, 1.0f, 0.35f, 5.0f, Dunkel);
        b.Kasten(0, 0.85f, -0.95f, 2.5f, 0.55f, 0.5f, gelb);
        b.Kasten(0.65f, 1.35f, -0.1f, 1.15f, 0.75f, 1.9f, gelb);
        b.Kasten(-0.55f, 2.05f, 0f, 1.35f, 2.2f, 1.65f, gelb);
        b.Kasten(-0.55f, 2.45f, -0.80f, 1.20f, 0.95f, 0.10f, Glas);
        b.Kasten(-0.55f, 2.45f, 0.80f, 1.10f, 0.85f, 0.10f, Glas);
        b.Kasten(-1.21f, 2.45f, 0f, 0.08f, 0.85f, 1.25f, Glas);
        b.Kasten(0.11f, 2.45f, 0f, 0.08f, 0.85f, 1.25f, Glas);
        b.Kasten(-0.55f, 3.2f, 0f, 1.45f, 0.1f, 1.8f, Weiss);
        b.Walze(new Vector3(0.95f, 1.6f, 1.0f), new Vector3(0.95f, 3.0f, 1.0f), 0.09f, 0.09f, Stahl, 8);
        b.Kasten(0, 1.2f, 3.0f, 1.1f, 0.15f, 1.3f, Stahl);
        foreach (float s in new[] { -1f, 1f })
        {
            b.Rad(s * 1.05f, 0, 0.52f, 0.34f);
            b.Rad(s * 0.95f, 3.2f, 0.52f, 0.62f);
            b.Licht(new Vector3(s * 0.95f, 0.95f, -1.21f), new Vector3(0.28f, 0.16f, 0.04f), Lampe);
            b.Licht(new Vector3(s * 0.95f, 1.0f, 3.87f), new Vector3(0.22f, 0.12f, 0.04f), Rueck);
        }
        b.Licht(new Vector3(-0.55f, 3.36f, 0), new Vector3(0.18f, 0.2f, 0.18f), Gelblicht);
    }

    /// <summary>Sattelzugmaschine für die Landstraße, Ursprung an der Vorderachse.</summary>
    public static void LkwKopf(Bauer b, Color lack)
    {
        b.Kasten(0, 0.85f, 1.9f, 1.0f, 0.3f, 5.6f, Dunkel);
        b.Kasten(0, 2.15f, -0.25f, 2.48f, 2.5f, 2.2f, lack);
        b.Kasten(0, 3.6f, 0.05f, 2.35f, 0.5f, 1.6f, lack);
        b.Kasten(0, 0.68f, -1.25f, 2.48f, 0.5f, 0.3f, Dunkel);
        b.Kasten(0, 1.55f, -1.37f, 1.9f, 0.55f, 0.05f, Dunkel);
        b.Kasten(0, 2.6f, -1.37f, 2.25f, 0.95f, 0.06f, Glas);
        foreach (float s in new[] { -1f, 1f })
        {
            b.Kasten(s * 1.245f, 2.6f, -0.65f, 0.03f, 0.8f, 0.95f, Glas);
            b.Kasten(s * 1.42f, 2.6f, -1.25f, 0.12f, 0.7f, 0.25f, Dunkel);
            b.Kasten(s * 1.0f, 0.85f, 1.75f, 0.5f, 0.6f, 1.2f, Grau);
            b.Rad(s * 1.05f, 0, 0.5f, 0.32f);
            b.Rad(s * 0.95f, 3.7f, 0.5f, 0.6f);
            b.Licht(new Vector3(s * 0.95f, 0.78f, -1.41f), new Vector3(0.36f, 0.18f, 0.04f), Lampe);
            b.Licht(new Vector3(s * 0.95f, 0.9f, 4.7f), new Vector3(0.3f, 0.12f, 0.04f), Rueck);
        }
        b.Kasten(0, 1.12f, 3.6f, 0.95f, 0.14f, 1.1f, Stahl);
    }

    /// <summary>Containerfahrgestell. Ursprung am Königszapfen, die Mitte des Containers liegt „mitte“ dahinter.</summary>
    public static void Fahrgestell(Bauer b, float mitte, float achse, int achsen, Color farbe)
    {
        foreach (float s in new[] { -0.48f, 0.48f }) b.Kasten(s, 1.08f, mitte, 0.16f, 0.34f, 12.1f, farbe);
        foreach (float z in new[] { -5.95f, -2f, 2f, 5.95f }) b.Kasten(0, 1.16f, mitte + z, 2.44f, 0.22f, 0.26f, farbe);
        for (int i = 0; i < achsen; i++)
            foreach (float s in new[] { -1f, 1f }) b.Rad(s * 0.98f, achse + (i - (achsen - 1) / 2f) * 1.31f, 0.49f, 0.5f);
        foreach (float s in new[] { -0.7f, 0.7f }) b.Kasten(s, 0.72f, 2.4f, 0.12f, 0.75f, 0.12f, Stahl);
        b.Kasten(0, 0.75f, mitte + 6.15f, 2.3f, 0.16f, 0.1f, Weiss);
        foreach (float s in new[] { -0.95f, 0.95f }) b.Licht(new Vector3(s, 0.92f, mitte + 6.18f), new Vector3(0.36f, 0.14f, 0.05f), Rueck);
        foreach (float s in new[] { -1.2f, 1.2f }) b.Licht(new Vector3(s, 0.95f, mitte), new Vector3(0.04f, 0.08f, 0.14f), new Color(1f, 0.55f, 0.1f, 0.25f));
    }

    /// <summary>Kippauflieger mit offener Mulde. Ursprung am Königszapfen, die Mitte der Ladung liegt „mitte“ dahinter.</summary>
    public static void Kippmulde(Bauer b, float mitte, float achse)
    {
        Color alu = new(0.62f, 0.63f, 0.62f), rahmen = new(0.24f, 0.25f, 0.27f);
        foreach (float s in new[] { -0.48f, 0.48f }) b.Kasten(s, 1.02f, mitte + 0.4f, 0.16f, 0.3f, Muldenlaenge + 0.6f, rahmen);
        b.Kasten(0, Muldenboden - 0.06f, mitte, 2.5f, 0.12f, Muldenlaenge + 0.2f, alu);
        const float wand = Muldenrand - Muldenboden;
        foreach (float s in new[] { -1f, 1f })
        {
            b.Kasten(s * 1.22f, Muldenboden + wand / 2, mitte, 0.06f, wand, Muldenlaenge + 0.2f, alu);
            b.Kasten(s * 1.25f, Muldenrand, mitte, 0.12f, 0.12f, Muldenlaenge + 0.2f, rahmen);
            for (int i = 0; i <= 6; i++) b.Kasten(s * 1.265f, Muldenboden + wand / 2, mitte + (i / 6f - 0.5f) * Muldenlaenge, 0.05f, wand, 0.1f, rahmen);
            for (int i = -1; i <= 1; i++) b.Rad(s * 0.98f, achse + i * 1.31f, 0.49f, 0.5f);
            b.Kasten(s * 0.7f, 0.72f, 2.4f, 0.12f, 0.75f, 0.12f, Stahl);
            b.Licht(new Vector3(s * 0.95f, 0.92f, mitte + Muldenlaenge / 2 + 0.72f), new Vector3(0.36f, 0.14f, 0.05f), Rueck);
            b.Licht(new Vector3(s * 1.28f, 0.95f, mitte), new Vector3(0.04f, 0.08f, 0.14f), new Color(1f, 0.55f, 0.1f, 0.25f));
            b.Kasten(0, Muldenboden + wand / 2, mitte + s * (Muldenlaenge / 2 + 0.07f), 2.5f, wand, 0.06f, alu);
        }
        b.Walze(new Vector3(0, 1.1f, mitte - Muldenlaenge / 2 - 0.3f), new Vector3(0, Muldenrand - 0.1f, mitte - Muldenlaenge / 2 - 0.3f), 0.14f, 0.14f, Stahl, 10);
    }

    public const float Muldenlaenge = 9.8f, Muldenboden = 1.3f, Muldenrand = 2.7f;

    /// <summary>Radlader ohne Arm und Schaufel, Ursprung in der Mitte des Geräts, vorn ist -Z.</summary>
    public static void Radlader(Bauer b)
    {
        Color gelb = new(0.86f, 0.62f, 0.12f), felge = new(0.80f, 0.60f, 0.16f);
        b.Kasten(0, 1.75f, 3.0f, 2.3f, 1.4f, 3.0f, gelb);
        b.Kasten(0, 1.25f, 4.35f, 2.9f, 1.0f, 0.5f, Dunkel);
        b.Kasten(0, 1.8f, 4.52f, 1.7f, 0.9f, 0.06f, Dunkel);
        b.Kasten(0, 1.35f, 0.6f, 1.3f, 0.8f, 2.6f, gelb);
        b.Kasten(0, 1.55f, -1.2f, 1.25f, 1.7f, 1.7f, gelb);
        b.Kasten(0, 2.65f, 0.85f, 1.65f, 1.75f, 1.6f, gelb);
        b.Kasten(0, 2.85f, 0.03f, 1.5f, 1.3f, 0.06f, Glas);
        b.Kasten(0, 3.6f, 0.85f, 1.8f, 0.12f, 1.8f, Weiss);
        b.Walze(new Vector3(0.7f, 2.4f, 2.6f), new Vector3(0.7f, 3.3f, 2.6f), 0.1f, 0.09f, Stahl, 8);
        foreach (float s in new[] { -1f, 1f })
        {
            b.Kasten(s * 0.84f, 2.85f, 0.8f, 0.05f, 1.2f, 1.3f, Glas);
            b.Kasten(s * 1.3f, 1.7f, 2.1f, 0.7f, 0.1f, 2.0f, Dunkel);
            b.Rad(s * 1.28f, -1.65f, 0.93f, 0.75f, felge);
            b.Rad(s * 1.28f, 2.1f, 0.93f, 0.75f, felge);
            b.Licht(new Vector3(s * 0.6f, 3.75f, 0f), new Vector3(0.3f, 0.18f, 0.08f), Kaltlicht);
            b.Licht(new Vector3(s * 1.1f, 1.95f, 4.55f), new Vector3(0.26f, 0.16f, 0.05f), Rueck);
        }
        b.Licht(new Vector3(0, 3.78f, 1.5f), new Vector3(0.2f, 0.22f, 0.2f), Gelblicht);
    }

    /// <summary>Drehpunkt des Laderarms und seine Länge bis zum Bolzen der Schaufel.</summary>
    public static readonly Vector3 Laderarm = new(0, 2.2f, -0.9f);
    public const float Laderarmlaenge = 3.2f, Schaufeltiefe = 1.75f;

    public static void LaderArm(Bauer b)
    {
        var gelb = new Color(0.86f, 0.62f, 0.12f);
        foreach (float s in new[] { -0.62f, 0.62f }) b.Kasten(s, 0, -Laderarmlaenge / 2, 0.18f, 0.42f, Laderarmlaenge, gelb);
        b.Kasten(0, 0, -Laderarmlaenge * 0.72f, 1.2f, 0.3f, 0.3f, gelb);
        b.Kasten(0, 0.42f, -Laderarmlaenge * 0.55f, 0.2f, 0.2f, 2.0f, Stahl);
    }

    /// <summary>Schaufel, Ursprung am Bolzen hinten unten, die Schneide zeigt nach -Z.</summary>
    public static void Schaufel(Bauer b)
    {
        Color blech = new(0.44f, 0.40f, 0.33f);
        b.Kasten(0, -0.30f, -Schaufeltiefe / 2, 3.4f, 0.1f, Schaufeltiefe, blech);
        b.Kasten(0, 0.42f, -0.12f, 3.4f, 1.5f, 0.1f, blech);
        foreach (float s in new[] { -1.67f, 1.67f })
        {
            b.Kasten(s, 0.10f, -0.75f, 0.07f, 0.8f, 1.3f, blech);
            b.Kasten(s, 0.72f, -0.45f, 0.07f, 0.6f, 0.7f, blech);
        }
        b.Kasten(0, -0.31f, -Schaufeltiefe, 3.4f, 0.06f, 0.2f, Stahl);
    }

    /// <summary>Rahmen und Seilscheiben des Greifers. Unterkante der geschlossenen Schalen bei 0, die Schalen hängen am Drehpunkt.</summary>
    public static void Greiferkopf(Bauer b)
    {
        var gelb = new Color(0.80f, 0.56f, 0.12f);
        b.Kasten(0, 4.05f, 0, 1.9f, 0.7f, 1.1f, gelb);
        b.Kasten(0, Greiferachse + 0.1f, 0, 3.5f, 0.45f, 0.5f, Dunkel);
        foreach (float x in new[] { -0.75f, 0.75f })
            foreach (float z in new[] { -1f, 1f }) b.Strebe(new Vector3(x, 3.9f, z * 0.35f), new Vector3(x * 1.6f, Greiferachse + 0.15f, z * 0.2f), 0.16f, gelb);
    }

    public const float Greiferachse = 1.75f, Greiferbreite = 3.4f;

    /// <summary>Eine Greiferschale: ein Viertelkreis nach -Z, Ursprung am Drehpunkt.</summary>
    public static void Greiferschale(Bauer b)
    {
        Color blech = new(0.40f, 0.36f, 0.30f), innen = new(0.24f, 0.22f, 0.19f);
        const float r = Greiferachse, h = Greiferbreite / 2;
        const int n = 7;
        Vector3 P(int i, float x) { float w = i * Mathf.Pi / 2 / n; return new Vector3(x, -r * Mathf.Cos(w), -r * Mathf.Sin(w)); }
        for (int i = 0; i < n; i++)
        {
            Vector3 aussen = ((P(i, 0) + P(i + 1, 0)) / 2).Normalized();
            b.Viereck(P(i, -h), P(i, h), P(i + 1, h), P(i + 1, -h), aussen, blech);
            b.Viereck(P(i, -h) * 0.97f, P(i, h) * 0.97f, P(i + 1, h) * 0.97f, P(i + 1, -h) * 0.97f, -aussen, innen);
            foreach (float s in new[] { -1f, 1f })
            {
                var m = new Vector3(s * h, 0, 0);
                b.Viereck(m, m, P(i, s * h), P(i + 1, s * h), Vector3.Right * s, blech);
                b.Viereck(m, m, P(i, s * h), P(i + 1, s * h), Vector3.Left * s, innen);
            }
        }
        foreach (float s in new[] { -1f, 1f }) b.Kasten(s * h, 0, -r / 2, 0.14f, 0.2f, r, Stahl);
        b.Kasten(0, -0.04f, -r, Greiferbreite, 0.2f, 0.12f, Stahl);
    }

    /// <summary>Reach Stacker ohne Arm, Ursprung in der Mitte zwischen den Achsen.</summary>
    public static void Stapler(Bauer b)
    {
        var rot = new Color(0.66f, 0.16f, 0.10f);
        b.Kasten(0, 1.35f, 0.4f, 2.5f, 0.9f, 7.6f, rot);
        b.Kasten(0, 1.95f, 3.5f, 3.3f, 1.9f, 1.8f, Dunkel);
        b.Kasten(0, 1.2f, -3.0f, 3.6f, 0.8f, 1.0f, rot);
        b.Kasten(0, 2.75f, 0.75f, 1.7f, 1.9f, 1.8f, rot);
        b.Kasten(0, 2.95f, -0.18f, 1.5f, 1.25f, 0.06f, Glas);
        foreach (float s in new[] { -1f, 1f }) b.Kasten(s * 0.87f, 2.95f, 0.65f, 0.05f, 1.15f, 1.35f, Glas);
        b.Kasten(0, 3.75f, 0.75f, 1.8f, 0.1f, 1.95f, Weiss);
        foreach (float s in new[] { -1f, 1f })
        {
            b.Kasten(s * 1.35f, 1.9f, 1.4f, 0.5f, 0.12f, 3.2f, Stahl);
            b.Rad(s * 1.72f, -3.1f, 0.88f, 1.1f, new Color(0.75f, 0.72f, 0.62f));
            b.Rad(s * 1.45f, 3.0f, 0.82f, 0.62f, new Color(0.75f, 0.72f, 0.62f));
            b.Kasten(s * 0.45f, 3.2f, 3.6f, 0.22f, 1.7f, 0.9f, rot);
            b.Licht(new Vector3(s * 0.75f, 3.9f, -0.2f), new Vector3(0.3f, 0.18f, 0.08f), Kaltlicht);
            b.Licht(new Vector3(s * 1.3f, 2.2f, 4.42f), new Vector3(0.3f, 0.16f, 0.04f), Rueck);
        }
        b.Licht(new Vector3(0, 3.9f, 1.5f), new Vector3(0.2f, 0.22f, 0.2f), Gelblicht);
    }

    /// <summary>Äußerer Kasten des Arms, vom Drehpunkt nach vorn. Der innere fährt daraus aus.</summary>
    public static void StaplerArm(Bauer b, bool innen)
    {
        if (innen) b.Kasten(0, 0, -4.2f, 0.62f, 0.66f, 8.4f, new Color(0.80f, 0.78f, 0.72f));
        else b.Kasten(0, 0, -3.6f, 0.86f, 0.92f, 7.6f, new Color(0.66f, 0.16f, 0.10f));
    }

    /// <summary>Greifrahmen, Unterkante bei 0, längs in X.</summary>
    public static void Greifrahmen(Bauer b)
    {
        var gelb = new Color(0.86f, 0.60f, 0.12f);
        b.Kasten(0, 0.42f, 0, 6.2f, 0.42f, 0.9f, gelb);
        foreach (float s in new[] { -1f, 1f })
        {
            b.Kasten(0, 0.30f, s * 0.32f, 12.0f, 0.26f, 0.2f, gelb);
            b.Kasten(s * 5.98f, 0.18f, 0, 0.24f, 0.34f, 2.42f, gelb);
        }
        b.Kasten(0, 0.85f, 0, 1.5f, 0.5f, 1.2f, Dunkel);
    }

    /// <summary>Unterwagen des Mobilkrans mit Abstützung, dreht sich nicht. Längs in X.</summary>
    public static void KranUnten(Bauer b)
    {
        var blau = new Color(0.20f, 0.33f, 0.46f);
        b.Kasten(0, 1.9f, 0, 15.5f, 1.3f, 4.2f, blau);
        for (int i = 0; i < 7; i++)
            foreach (float s in new[] { -1f, 1f })
                b.Walze(new Vector3(-6.3f + i * 2.1f, 0.75f, s * 1.5f), new Vector3(-6.3f + i * 2.1f, 0.75f, s * 2.35f), 0.75f, 0.75f, new Color(0.13f, 0.13f, 0.135f), 14);
        foreach (float x in new[] { -5.8f, 5.8f })
        {
            b.Kasten(x, 1.7f, 0, 1.0f, 0.7f, 12.0f, blau);
            foreach (float z in new[] { -6f, 6f })
            {
                b.Kasten(x, 0.95f, z, 0.6f, 1.5f, 0.6f, Stahl);
                b.Kasten(x, 0.14f, z, 2.4f, 0.28f, 1.6f, Dunkel);
            }
        }
        b.Walze(new Vector3(0, 2.5f, 0), new Vector3(0, 3.3f, 0), 2.1f, 2.1f, Dunkel, 24);
    }

    /// <summary>Drehteil des Krans. Der Ausleger zeigt nach -Z und sitzt am eigenen Knoten.</summary>
    public static void KranOben(Bauer b)
    {
        var blau = new Color(0.20f, 0.33f, 0.46f);
        b.Kasten(0, 4.5f, 2.6f, 4.4f, 2.4f, 9.6f, blau);
        b.Kasten(0, 4.3f, 7.6f, 4.8f, 3.0f, 2.0f, Dunkel);
        b.Kasten(0, 11.5f, 0, 2.2f, 13.0f, 2.2f, blau);
        b.Kasten(0, 22.0f, 0.5f, 0.7f, 8.4f, 0.7f, blau);
        b.Strebe(new Vector3(0, 25.8f, 0.5f), new Vector3(0, 5.8f, 6.6f), 0.4f, blau);
        b.Kasten(-1.9f, 15.2f, -0.6f, 1.7f, 2.2f, 2.3f, Weiss);
        b.Kasten(-1.9f, 15.3f, -1.78f, 1.5f, 1.7f, 0.08f, Glas);
        b.Kasten(-2.78f, 15.3f, -0.7f, 0.06f, 1.6f, 1.8f, Glas);
        for (int i = 0; i < 9; i++) b.Kasten(1.25f, 5.6f + i * 1.15f, 0.6f, 0.4f, 0.08f, 1.4f, Stahl);
        b.Licht(new Vector3(0, 26.3f, 0.5f), new Vector3(0.35f, 0.35f, 0.35f), Rueck with { A = 1 });
        foreach (float s in new[] { -0.8f, 0.8f }) b.Licht(new Vector3(s, 18.2f, -1.2f), new Vector3(0.5f, 0.35f, 0.15f), Kaltlicht);
    }

    public const float KranDrehpunkt = 14.5f, KranAusleger = 45f;

    public static void KranAuslegerNetz(Bauer b)
    {
        var blau = new Color(0.20f, 0.33f, 0.46f);
        b.Fachwerk(new Vector3(0, 0, -1), new Vector3(0, 0, -10), 1.0f, 2.2f, 4, 0.24f, blau);
        b.Fachwerk(new Vector3(0, 0, -10), new Vector3(0, 0, -KranAusleger + 1), 2.2f, 0.9f, 16, 0.22f, blau);
        b.Kasten(0, 0, -KranAusleger + 0.4f, 1.1f, 1.2f, 1.4f, Dunkel);
        b.Licht(new Vector3(0, 0.75f, -KranAusleger + 0.4f), new Vector3(0.3f, 0.3f, 0.3f), Rueck with { A = 1 });
        for (int i = 1; i < 4; i++) b.Licht(new Vector3(0, -0.9f, -i * 11f), new Vector3(0.5f, 0.14f, 0.3f), Kaltlicht);
    }

    /// <summary>Küstenfrachter, Mitte bei 0, Bug nach -Z, Wasserlinie bei 0.</summary>
    /// <param name="raum">Offener Laderaum für Schüttgut: Mitte (nach vorn), Länge, Breite und Boden. Ohne ihn liegen Lukendeckel an Deck.</param>
    public static void Schiff(Bauer b, float laenge, float breite, Color rumpf, (float Mitte, float Laenge, float Breite, float Boden)? raum = null)
    {
        float l = laenge / 2, h = breite / 2;
        const int n = 40;
        float[] hoehen = [-5.2f, -4.4f, -2.5f, 0.0f, 0.35f, 1.2f, 2.1f];
        var rost = new Color(0.42f, 0.16f, 0.12f);
        float Deck(float t) => t > 0.86f ? Mathf.Lerp(2.1f, 5.6f, Mathf.SmoothStep(0.86f, 0.90f, t)) + (t - 0.9f) * 6 : t < 0.12f ? 3.2f : 2.1f;
        Vector3 P(int i, int k, float s)
        {
            float t = (float)i / n, hoch = k == hoehen.Length ? Deck(t) : Mathf.Min(hoehen[k], Deck(t));
            float tief = Mathf.InverseLerp(-5.2f, 2.1f, hoch); // unten schlanker, am Bug mit Ausfall nach oben
            float bug = Mathf.Clamp((t - 0.74f) / 0.26f, 0, 1), heck = Mathf.Clamp((0.10f - t) / 0.10f, 0, 1);
            float voll = 1 - Mathf.Pow(bug, Mathf.Lerp(1.5f, 2.6f, Mathf.Clamp(tief, 0, 1.4f))), hinten = 1 - heck * heck * Mathf.Lerp(0.95f, 0.10f, Mathf.Clamp(tief * 1.3f, 0, 1));
            float kimm = hoch < -4.3f ? 0.80f : 1f;
            float laengs = -l + laenge * t + bug * Mathf.Max(0, hoch) * 0.35f - bug * bug * Mathf.Clamp(-hoch, 0, 5) * 0.5f;
            return new Vector3(s * h * Mathf.Max(0, voll) * hinten * kimm, hoch, -laengs);
        }
        foreach (float s in new[] { -1f, 1f })
            for (int i = 0; i < n; i++)
                for (int k = 0; k < hoehen.Length; k++)
                {
                    Vector3 p = P(i, k, s), q = P(i + 1, k, s), r = P(i + 1, k + 1, s), u = P(i, k + 1, s);
                    var norm = (r - p).Cross(u - q);
                    if (norm.LengthSquared() < 1e-6f) continue;
                    norm = norm.Normalized();
                    if (norm.X * s < 0) norm = -norm;
                    b.Viereck(p, q, r, u, norm, k < 3 ? rost : k == 3 ? Weiss : rumpf);
                }
        var deck = new Color(0.38f, 0.22f, 0.18f);
        for (int i = 0; i < n; i++)
        {
            float laengs = -l + laenge * (i + 0.5f) / n;
            if (raum is not { } r || Mathf.Abs(laengs - r.Mitte) > r.Laenge / 2)
            {
                b.Viereck(P(i, 7, -1), P(i, 7, 1), P(i + 1, 7, 1), P(i + 1, 7, -1), Vector3.Up, deck);
                continue;
            }
            foreach (float s in new[] { -1f, 1f })
            {
                Vector3 p = P(i, 7, s), q = P(i + 1, 7, s);
                b.Viereck(p, q, q with { X = s * r.Breite / 2 }, p with { X = s * r.Breite / 2 }, Vector3.Up, deck);
            }
        }
        for (int k = 0; k < hoehen.Length; k++) b.Viereck(P(0, k, -1), P(0, k, 1), P(0, k + 1, 1), P(0, k + 1, -1), Vector3.Back, k < 3 ? rost : rumpf);

        // Luken, darauf stehen die Container
        if (raum is { } o)
        {
            // Wände des Laderaums, oben als Lukensüll über das Deck gezogen
            Color wand = new(0.36f, 0.30f, 0.25f), suell = new(0.34f, 0.40f, 0.38f);
            b.Kasten(0, o.Boden - 0.05f, -o.Mitte, o.Breite, 0.1f, o.Laenge, wand);
            float tief = 2.1f - o.Boden;
            foreach (float s in new[] { -1f, 1f })
            {
                b.Kasten(s * (o.Breite / 2 + 0.06f), o.Boden + tief / 2, -o.Mitte, 0.12f, tief, o.Laenge, wand);
                b.Kasten(0, o.Boden + tief / 2, -o.Mitte + s * (o.Laenge / 2 + 0.06f), o.Breite, tief, 0.12f, wand);
                b.Kasten(s * (o.Breite / 2 + 0.1f), 2.9f, -o.Mitte, 0.2f, 1.6f, o.Laenge + 0.4f, suell);
                b.Kasten(0, 2.9f, -o.Mitte + s * (o.Laenge / 2 + 0.1f), o.Breite + 0.4f, 1.6f, 0.2f, suell);
            }
        }
        else for (int i = 0; i < 5; i++) b.Kasten(0, 2.33f, -(-18.4f + i * 13.2f), breite - 3f, 0.5f, 12.6f, new Color(0.34f, 0.40f, 0.38f));
        foreach (float s in new[] { -1f, 1f })
        {
            b.Strebe(new Vector3(s * (h - 0.15f), 3.1f, 27), new Vector3(s * (h - 0.15f), 3.1f, -l * 0.52f), 0.06f, Weiss);
            for (float z = -26; z <= 27; z += 2.65f) b.Kasten(s * (h - 0.15f), 2.6f, z, 0.05f, 1.0f, 0.05f, Weiss);
        }
        // Aufbau achtern
        float a = l - 9.5f;
        b.Kasten(0, 4.0f, a, breite - 1.2f, 4.2f, 12.5f, Weiss);
        b.Kasten(0, 7.5f, a - 1f, breite - 3f, 2.8f, 9.5f, Weiss);
        b.Kasten(0, 10.3f, a - 1.5f, breite - 4.4f, 2.8f, 8f, Weiss);
        b.Kasten(0, 13.0f, a - 2f, breite + 0.4f, 0.25f, 5.5f, Grau);
        b.Kasten(0, 14.4f, a - 2f, breite - 4.4f, 2.6f, 5.2f, Weiss);
        b.Kasten(0, 14.8f, a - 4.63f, breite - 4.8f, 1.1f, 0.06f, Glas);
        foreach (float s in new[] { -1f, 1f }) b.Kasten(s * (h - 2.19f), 14.8f, a - 2f, 0.06f, 1.1f, 4.6f, Glas);
        for (int d = 0; d < 3; d++)
            for (int i = 0; i < 5; i++)
                foreach (float s in new[] { -1f, 1f })
                {
                    float x = s * ((d == 0 ? h - 0.6f : d == 1 ? h - 1.5f : h - 2.2f) + 0.01f);
                    b.Licht(new Vector3(x, 4.9f + d * 2.85f, a - 4f + i * 1.7f), new Vector3(0.04f, 0.6f, 0.6f), Lampe with { A = (i * 7 + d * 3) % 4 == 0 ? 0.02f : 0.35f });
                }
        b.Kasten(0, 12.0f, a + 4.6f, 3.0f, 6.5f, 2.8f, rumpf);
        b.Kasten(0, 15.5f, a + 4.6f, 2.6f, 0.6f, 2.4f, Dunkel);
        b.Walze(new Vector3(0, 15.7f, a - 1), new Vector3(0, 21.5f, a - 1), 0.2f, 0.12f, Weiss, 8);
        b.Kasten(0, 19.0f, a - 1, 3.4f, 0.2f, 0.3f, Weiss);
        b.Kasten(h - 1.4f, 7.2f, a + 2.5f, 1.5f, 1.3f, 5.2f, new Color(0.87f, 0.38f, 0.10f));
        b.Kasten(-h + 1.4f, 7.2f, a + 2.5f, 1.5f, 1.3f, 5.2f, new Color(0.87f, 0.38f, 0.10f));
        // Vormast, Ankerwinde, Positionslichter: Rot links, Grün rechts
        b.Walze(new Vector3(0, 6f, -l + 6), new Vector3(0, 14f, -l + 6), 0.18f, 0.1f, Weiss, 8);
        b.Kasten(0, 6.4f, -l + 9, 2.6f, 0.9f, 1.4f, Stahl);
        b.Licht(new Vector3(0, 14.1f, -l + 6), new Vector3(0.3f, 0.3f, 0.3f), Kaltlicht);
        b.Licht(new Vector3(0, 21.6f, a - 1), new Vector3(0.3f, 0.3f, 0.3f), Kaltlicht);
        b.Licht(new Vector3(-h - 0.1f, 13.5f, a - 4.4f), new Vector3(0.3f, 0.3f, 0.5f), new Color(1, 0.06f, 0.04f, 1));
        b.Licht(new Vector3(h + 0.1f, 13.5f, a - 4.4f), new Vector3(0.3f, 0.3f, 0.5f), new Color(0.06f, 1, 0.3f, 1));
        foreach (float s in new[] { -1f, 1f }) b.Licht(new Vector3(s * (h - 3), 13.2f, a - 4.9f), new Vector3(0.7f, 0.35f, 0.2f), Kaltlicht);
    }

    /// <summary>Hoher Lichtmast mit Flutern in alle Richtungen.</summary>
    public static void Lichtmast(Bauer b, float hoch)
    {
        b.Kasten(0, 0.5f, 0, 1.4f, 1.0f, 1.4f, new Color(0.62f, 0.61f, 0.57f));
        b.Walze(new Vector3(0, 1, 0), new Vector3(0, hoch, 0), 0.38f, 0.18f, Grau, 12);
        b.Walze(new Vector3(0, hoch - 0.4f, 0), new Vector3(0, hoch - 0.1f, 0), 1.5f, 1.5f, Stahl, 16);
        for (int i = 0; i < 6; i++)
        {
            var d = new Basis(Vector3.Up, i * Mathf.Tau / 6);
            b.Kasten(d * new Vector3(0, hoch - 0.75f, -1.5f), new Vector3(0.75f, 0.5f, 0.3f), Dunkel, d);
            b.Licht(d * new Vector3(0, hoch - 0.95f, -1.58f), new Vector3(0.66f, 0.32f, 0.22f), Lampe, d * new Basis(Vector3.Right, 0.6f));
        }
    }

    /// <summary>Straßenlaterne. Der Arm zeigt nach -Z über die Fahrbahn.</summary>
    public static void Laterne(Bauer b)
    {
        b.Walze(Vector3.Zero, new Vector3(0, 9f, 0), 0.12f, 0.07f, Grau, 8);
        b.Strebe(new Vector3(0, 9f, 0), new Vector3(0, 9.4f, -2.2f), 0.09f, Grau);
        b.Kasten(0, 9.42f, -2.5f, 0.32f, 0.14f, 0.85f, Stahl);
        b.Licht(new Vector3(0, 9.33f, -2.5f), new Vector3(0.24f, 0.05f, 0.66f), Lampe);
    }

    /// <summary>Tor: Dach über der Einfahrt, Häuschen und Schrankensockel. Einfahrt nach -Z versetzt es der Aufrufer.</summary>
    public static void Tor(Bauer b)
    {
        foreach (float x in new[] { -5.2f, 5.2f })
            foreach (float z in new[] { -4f, 4f }) b.Kasten(x, 2.9f, z, 0.35f, 5.8f, 0.35f, Grau);
        b.Kasten(0, 6.05f, 0, 12f, 0.5f, 10f, new Color(0.24f, 0.36f, 0.46f));
        b.Kasten(0, 5.7f, 0, 11.6f, 0.2f, 9.6f, Weiss);
        foreach (float x in new[] { -2f, 2f }) b.Licht(new Vector3(x, 5.55f, 0), new Vector3(0.3f, 0.08f, 6f), Kaltlicht with { A = 0.6f });
        b.Kasten(-6.4f, 1.5f, 0.5f, 2.0f, 3.0f, 3.6f, Weiss);
        b.Kasten(-6.4f, 3.1f, 0.5f, 2.4f, 0.2f, 4.0f, Dunkel);
        b.Licht(new Vector3(-5.38f, 1.8f, 0.5f), new Vector3(0.05f, 1.0f, 2.4f), Lampe with { A = 0.25f });
        b.Licht(new Vector3(-6.4f, 1.8f, -1.31f), new Vector3(1.3f, 1.0f, 0.05f), Lampe with { A = 0.25f });
    }

    public static void Schranke(Bauer b)
    {
        for (int i = 0; i < 8; i++) b.Kasten(0.27f + i * 0.5f, 0, 0, 0.5f, 0.12f, 0.07f, i % 2 == 0 ? new Color(0.75f, 0.10f, 0.08f) : Weiss);
    }
}
