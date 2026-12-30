using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Modelle;

/// <summary>
/// ISO-Container in echten Maßen (R02): Länge 12,19 oder 6,06 m, Breite 2,44 m, Höhe 2,59 oder 2,90 m.
/// Ursprung unten in der Mitte, die Türen zeigen nach +x. Farbe, Reederei und Nummer kommen erst beim Aufstellen dazu.
/// </summary>
public static class Containermodell
{
    public const float L40 = 12.192f, L20 = 6.058f, B = 2.438f, Normal = 2.591f, Hoch = 2.896f;

    public enum Art { Trocken, Kuehl }

    /// <param name="stufe">0 nah (jede Sicke einzeln), 1 mittel (Rahmen und glatte Wand), 2 fern (Kasten).</param>
    public static Werkstueck Baue(float l, float h, int stufe, Art art = Art.Trocken)
    {
        var w = new Werkstueck { Farbe = Werkstueck.Wahl(1), Stoff = Stoff.Lack, Schmutz = 0.5f };
        float x = l / 2, z = B / 2;
        if (stufe == 2)
        {
            w.Quader(-x, x, 0, h, -z, z, 0);
            return w;
        }
        const float pfosten = 0.13f, ein = 0.012f; // die Wand sitzt etwas hinter dem Rahmen
        float dachHoehe = h - 0.022f;
        bool nah = stufe == 0;
        float fase = nah ? 0.012f : 0;
        // Rahmen
        foreach (int sx in new[] { -1, 1 })
            foreach (int sz in new[] { -1, 1 })
                w.Quader(sx * (x - pfosten), sx * (x - 0.004f), 0.1f, h - 0.1f, sz * (z - 0.10f), sz * (z - 0.004f), fase);
        foreach (int sz in new[] { -1, 1 })
        {
            w.Quader(-x + 0.17f, x - 0.17f, 0.012f, 0.165f, sz * (z - 0.05f), sz * (z - 0.004f), fase);
            w.Quader(-x + 0.17f, x - 0.17f, h - 0.085f, h - 0.010f, sz * (z - 0.06f), sz * (z - 0.004f), fase);
        }
        foreach (int sx in new[] { -1, 1 })
        {
            w.Quader(sx * (x - 0.06f), sx * (x - 0.004f), 0.012f, 0.165f, -z + 0.17f, z - 0.17f, fase);
            w.Quader(sx * (x - 0.10f), sx * (x - 0.004f), h - 0.115f, h - 0.008f, -z + 0.17f, z - 0.17f, fase);
        }
        // Eckbeschläge mit ovalen Löchern
        foreach (int sx in new[] { -1, 1 }) foreach (int sz in new[] { -1, 1 }) foreach (int oben in new[] { 0, 1 })
        {
            float y = oben == 1 ? h - 0.059f : 0.059f;
            var m = new Vector3(sx * (x - 0.089f), y, sz * (z - 0.081f));
            w.Quader(m, new Vector3(0.178f, 0.118f, 0.162f) - Vector3.One * (nah ? 0.002f : 0), nah ? 0.010f : 0);
            if (!nah) continue;
            using (w.Aus(Farben.Schwarz, Stoff.Matt, 0))
            {
                Loch(w, m + new Vector3(0, 0, sz * 0.0800f), Vector3.Back * sz, 0.040f, 0.026f);
                Loch(w, m + new Vector3(sx * 0.0880f, 0, 0), Vector3.Right * sx, 0.026f, 0.034f);
                if (oben == 1) Loch(w, m + new Vector3(0, 0.0580f, 0), Vector3.Up, 0.062f, 0.032f);
            }
        }
        float u0 = 0.165f, u1 = h - 0.085f;
        // Seitenwände
        foreach (int sz in new[] { -1, 1 })
        {
            float aussen = sz * (z - ein), innen = sz * (z - ein - (art == Art.Kuehl ? 0.010f : 0.036f));
            var n = Vector3.Back * sz;
            if (!nah) { w.Viereck(new(-x + 0.13f, u0, aussen), new(x - 0.13f, u0, aussen), new(x - 0.13f, u1, aussen), new(-x + 0.13f, u1, aussen), n); continue; }
            Sicken(w, l - 0.26f, art == Art.Kuehl ? 0.60f : 0.278f, art == Art.Kuehl ? 0.9f : 0.5f, p => new Vector3(p.X - x + 0.13f, 0, Mathf.Lerp(aussen, innen, p.Y)), new Vector3(0, u0, 0), new Vector3(0, u1, 0), n);
        }
        // Dach
        if (!nah) w.Viereck(new(-x + 0.1f, dachHoehe, -z + 0.05f), new(x - 0.1f, dachHoehe, -z + 0.05f), new(x - 0.1f, dachHoehe, z - 0.05f), new(-x + 0.1f, dachHoehe, z - 0.05f), Vector3.Up);
        else if (art == Art.Kuehl) w.Quader(-x + 0.1f, x - 0.1f, dachHoehe - 0.02f, dachHoehe, -z + 0.05f, z - 0.05f, 0.005f);
        else
        {
            w.Quader(x - 0.45f, x - 0.1f, dachHoehe - 0.004f, dachHoehe + 0.004f, -z + 0.05f, z - 0.05f, 0);
            w.Quader(-x + 0.1f, -x + 0.45f, dachHoehe - 0.004f, dachHoehe + 0.004f, -z + 0.05f, z - 0.05f, 0);
            Sicken(w, l - 0.9f, 0.209f, 0.5f, p => new Vector3(p.X - x + 0.45f, dachHoehe - 0.018f * p.Y, 0), new Vector3(0, 0, -z + 0.05f), new Vector3(0, 0, z - 0.05f), Vector3.Up);
        }
        // Boden: dunkle Fläche mit Querträgern
        using (w.Aus(new Color(0.16f, 0.14f, 0.12f), Stoff.Matt, 0.3f))
        {
            w.Viereck(new(-x + 0.05f, 0.14f, -z + 0.04f), new(x - 0.05f, 0.14f, -z + 0.04f), new(x - 0.05f, 0.14f, z - 0.04f), new(-x + 0.05f, 0.14f, z - 0.04f), Vector3.Down);
            if (nah) for (float q = -x + 0.45f; q < x - 0.3f; q += 0.6f) w.Quader(q - 0.022f, q + 0.022f, 0.02f, 0.14f, -z + 0.05f, z - 0.05f, 0);
        }
        if (art == Art.Kuehl) Kuehlgeraet(w, -x, h, z, nah);
        else if (!nah) w.Viereck(new(-x + 0.02f, u0, -z + 0.09f), new(-x + 0.02f, u0, z - 0.09f), new(-x + 0.02f, u1, z - 0.09f), new(-x + 0.02f, u1, -z + 0.09f), Vector3.Left);
        else Sicken(w, B - 0.2f, 0.25f, 0.5f, p => new Vector3(-x + 0.012f + 0.045f * p.Y, 0, p.X - z + 0.10f), new Vector3(0, u0, 0), new Vector3(0, u1, 0), Vector3.Left);
        Tueren(w, x - 0.016f, h, z, nah);
        return w;
    }

    /// <summary>Als Modell für die GLB-Ausgabe. Aufschriften liegen als eigene Bilder daneben.</summary>
    public static Modell Modell(Containerlager.Typ typ)
    {
        float l = Containerlager.Laenge(typ), h = Containerlager.Hoehe(typ);
        bool kuehl = typ == Containerlager.Typ.Kuehl40;
        var m = new Modell { Id = l < 7 ? "container-20" : kuehl ? "container-40-kuehl" : "container-40", Name = l < 7 ? "Container 20 Fuß" : kuehl ? "Kühlcontainer 40 Fuß" : "Container 40 Fuß, hoch", Klasse = Klasse.Fahrzeug, Farben = new[] { Gestaltungen.Alle[kuehl ? 16 : 0].Lack, Farben.Weiss, Farben.Weiss } };
        m.Mit("kasten", null, Vector3.Zero, s => Baue(l, h, s, kuehl ? Art.Kuehl : Art.Trocken));
        m.Punkt("ladepunkt", "kasten", new Vector3(0, h, 0));
        foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) m.Punkt($"ecke_{(x < 0 ? "stirn" : "tuer")}_{(z < 0 ? "rechts" : "links")}", "kasten", new Vector3(x * (l / 2 - 0.089f), h, z * (B / 2 - 0.081f)));
        return m;
    }

    private static void Loch(Werkstueck w, Vector3 m, Vector3 n, float a, float b)
    {
        // Achteck, flach aufgesetzt
        var x = Mathf.Abs(n.Y) > 0.5f ? Vector3.Right : Vector3.Up.Cross(n).Normalized();
        var y = n.Cross(x);
        for (int i = 0; i < 8; i += 2)
        {
            Vector3 P(int k) { float t = Mathf.Tau * (k + 0.5f) / 8; return m + n * 0.0008f + x * Mathf.Cos(t) * a * 1.08f + y * Mathf.Sin(t) * b * 1.08f; }
            w.Viereck(m + n * 0.0008f, P(i), P(i + 1), P(i + 2), n);
        }
    }

    /// <summary>Trapezsicken entlang einer Strecke. „ort“ bekommt (Weg, Tiefe 0 bis 1).</summary>
    private static void Sicken(Werkstueck w, float laenge, float teilung, float anteilAussen, Func<Vector2, Vector3> ort, Vector3 von, Vector3 bis, Vector3 nachAussen)
    {
        int n = Mathf.Max(1, Mathf.RoundToInt(laenge / teilung));
        float t = laenge / n, schraege = Mathf.Min(0.068f, t * 0.24f), flach = (t - 2 * schraege) * anteilAussen, tief = t - 2 * schraege - flach;
        var quer = (bis - von).Normalized();
        void Stueck(Vector2 a, Vector2 b)
        {
            Vector3 p = ort(a), q = ort(b);
            var nn = quer.Cross(q - p).Normalized();
            if (nn.Dot(nachAussen) < 0) nn = -nn;
            w.Viereck(p + von, q + von, q + bis, p + bis, nn);
        }
        for (int i = 0; i < n; i++)
        {
            float a = i * t;
            Stueck(new(a, 0), new(a + flach / 2, 0));
            Stueck(new(a + flach / 2, 0), new(a + flach / 2 + schraege, 1));
            Stueck(new(a + flach / 2 + schraege, 1), new(a + flach / 2 + schraege + tief, 1));
            Stueck(new(a + flach / 2 + schraege + tief, 1), new(a + flach / 2 + 2 * schraege + tief, 0));
            Stueck(new(a + flach / 2 + 2 * schraege + tief, 0), new(a + t, 0));
        }
    }

    private static void Tueren(Werkstueck w, float x, float h, float z, bool nah)
    {
        float u = 0.17f, o = h - 0.12f, breite = z - 0.115f;
        if (!nah)
        {
            w.Viereck(new(x - 0.03f, u, -breite), new(x - 0.03f, u, breite), new(x - 0.03f, o, breite), new(x - 0.03f, o, -breite), Vector3.Right);
            return;
        }
        foreach (int s in new[] { -1, 1 })
        {
            // Türblatt: Rahmen und drei flach eingedrückte Felder
            using (w.Aus(Farben.Schwarz, Stoff.Gummi, 0.2f)) w.Quader(x - 0.080f, x - 0.062f, u - 0.01f, o + 0.01f, s * 0.004f, s * (breite + 0.012f), 0);
            float a = 0.012f, b = breite - 0.004f;
            void Feld(float z0, float z1, float y0, float y1, float tiefe) => w.Quader(x - 0.07f, x - 0.028f - tiefe, y0, y1, s * z0, s * z1, 0.004f);
            Feld(a, b, u, u + 0.12f, 0); Feld(a, b, o - 0.12f, o, 0);
            Feld(a, a + 0.09f, u + 0.12f, o - 0.12f, 0); Feld(b - 0.09f, b, u + 0.12f, o - 0.12f, 0);
            Feld(a + 0.09f, b - 0.09f, u + 0.12f, o - 0.12f, 0.022f);
            float feld = (o - u - 0.24f) / 4;
            for (int i = 0; i < 4; i++) w.Quader(new Vector3(x - 0.047f, u + 0.12f + feld * (i + 0.5f), s * (a + b) / 2), new Vector3(0.022f, feld * 0.62f, b - a - 0.30f), 0.010f);
            // Scharniere
            for (int i = 0; i < 4; i++)
            {
                float y = u + 0.2f + i * (o - u - 0.4f) / 3;
                w.Quader(new Vector3(x - 0.02f, y, s * (breite - 0.005f)), new Vector3(0.022f, 0.12f, 0.14f), 0.004f);
                w.Rohr(new(x - 0.006f, y - 0.07f, s * (breite + 0.035f)), new(x - 0.006f, y + 0.07f, s * (breite + 0.035f)), 0.014f, 8);
            }
            // Verschlussstangen mit Nocken, Führungen und Griffen
            foreach (float r in new[] { 0.27f, 0.86f })
            {
                float zz = s * r;
                using (w.Aus(new Color(0.60f, 0.61f, 0.61f), Stoff.Stahl, 0.35f))
                {
                    w.Rohr(new(x - 0.002f, 0.09f, zz), new(x - 0.002f, h - 0.055f, zz), 0.0165f, 8);
                    foreach (float y in new[] { 0.10f, h - 0.065f }) w.Quader(new Vector3(x - 0.006f, y, zz), new Vector3(0.028f, 0.062f, 0.085f), 0.006f);
                    foreach (float y in new[] { 0.34f, 0.95f, 1.75f, h - 0.32f }) w.Quader(new Vector3(x - 0.010f, y, zz), new Vector3(0.040f, 0.05f, 0.13f), 0.006f);
                    float g = r < 0.5f ? 1.12f : 1.30f;
                    float zg = r < 0.5f ? s : -s; // Griffe liegen zur Türmitte hin
                    w.Quader(new Vector3(x + 0.002f, g, zz + zg * 0.20f), new Vector3(0.012f, 0.036f, 0.44f), 0.004f);
                    w.Quader(new Vector3(x - 0.008f, g, zz + zg * 0.36f), new Vector3(0.034f, 0.095f, 0.06f), 0.005f);
                }
            }
        }
        // Zulassungsschild
        using (w.Aus(new Color(0.72f, 0.72f, 0.70f), Stoff.Stahl, 0.1f)) w.Quader(new Vector3(x - 0.024f, 0.72f, -0.56f), new Vector3(0.006f, 0.20f, 0.26f), 0.001f);
    }

    private static void Kuehlgeraet(Werkstueck w, float x, float h, float z, bool nah)
    {
        float v = x + 0.05f;
        w.Viereck(new(v, 0.16f, -z + 0.1f), new(v, 0.16f, z - 0.1f), new(v, h - 0.1f, z - 0.1f), new(v, h - 0.1f, -z + 0.1f), Vector3.Left);
        if (!nah) return;
        // Oben zwei Klappen, darunter Verflüssiger mit Gitter und Lüfter, unten Verdichter und Kabelfach
        w.Quader(x + 0.03f, x + 0.06f, h - 0.62f, h - 0.16f, -1.02f, -0.02f, 0.01f);
        w.Quader(x + 0.03f, x + 0.06f, h - 0.62f, h - 0.16f, 0.02f, 1.02f, 0.01f);
        using (w.Aus(new Color(0.20f, 0.21f, 0.22f), Stoff.Matt)) { w.Quader(x + 0.045f, x + 0.06f, h - 1.62f, h - 0.68f, -1.0f, 0.42f, 0.004f); w.Quader(x + 0.045f, x + 0.06f, 0.24f, 0.86f, -1.0f, 0.55f, 0.004f); }
        using (w.Aus(new Color(0.78f, 0.79f, 0.79f), Stoff.Stahl, 0.2f))
        {
            for (int i = 0; i < 16; i++) w.Quader(new Vector3(x + 0.040f, h - 0.73f - i * 0.055f, -0.29f), new Vector3(0.012f, 0.010f, 1.40f), 0);
            for (int i = 0; i < 9; i++) w.Quader(new Vector3(x + 0.040f, 0.29f + i * 0.065f, -0.22f), new Vector3(0.012f, 0.010f, 1.52f), 0);
            for (int i = 0; i < 4; i++) w.Leitung(Enumerable.Range(0, 25).Select(k => new Vector3(x + 0.034f, h - 1.15f + Mathf.Sin(k * Mathf.Tau / 24) * (0.10f + i * 0.09f), -0.29f + Mathf.Cos(k * Mathf.Tau / 24) * (0.10f + i * 0.09f))).ToList(), 0.005f, 4);
        }
        w.Quader(x + 0.028f, x + 0.06f, h - 1.62f, h - 0.68f, 0.48f, 1.02f, 0.012f);
        using (w.Aus(new Color(0.10f, 0.22f, 0.12f), Stoff.Leuchte, 0, 0.12f)) w.Quader(new Vector3(x + 0.026f, h - 0.95f, 0.75f), new Vector3(0.006f, 0.07f, 0.24f), 0);
        using (w.Aus(Farben.StahlDunkel, Stoff.Matt)) { w.Quader(new Vector3(x + 0.026f, h - 1.2f, 0.75f), new Vector3(0.006f, 0.22f, 0.30f), 0.002f); w.Quader(x + 0.03f, x + 0.06f, 0.24f, 0.86f, 0.60f, 1.02f, 0.01f); }
    }
}

/// <summary>Zeichnet einmal in ein Bild außerhalb des Fensters.</summary>
public partial class Zeichenfeld : Node2D
{
    private Action<CanvasItem> _tu = _ => { };
    public override void _Draw() => _tu(this);

    public static async Task<Image> Male(Node wurzel, Vector2I groesse, Action<CanvasItem> tu)
    {
        var feld = new SubViewport { Size = groesse, RenderTargetUpdateMode = SubViewport.UpdateMode.Once, Disable3D = true, Msaa2D = Viewport.Msaa.Msaa4X };
        feld.AddChild(new ColorRect { Color = Colors.Black, Size = groesse });
        feld.AddChild(new Zeichenfeld { _tu = tu });
        wurzel.AddChild(feld);
        for (int i = 0; i < 2; i++) await wurzel.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        var bild = feld.GetTexture().GetImage();
        feld.QueueFree();
        return bild;
    }
}
