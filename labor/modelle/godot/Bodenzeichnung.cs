using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Modelle;

/// <summary>
/// Zeichnet Markierungen und Gebrauchsspuren einmal beim Start in ein großes Bild. Rot: weiße Farbe, Grün: gelbe Farbe, Blau: Gummiabrieb und Öl.
/// </summary>
public partial class Bodenzeichnung : Node2D
{
    public const float X0 = -82, Z0 = -82, Breite = 164, Tiefe = 82;
    private const int Pixel = 8192;
    private static readonly Color W = new(1, 0, 0), G = new(0, 1, 0);
    private readonly Random _zufall = new(4711);

    public static async Task<Texture2D> Male(Node wurzel)
    {
        var feld = new SubViewport { Size = new Vector2I(Pixel, Pixel / 2), RenderTargetUpdateMode = SubViewport.UpdateMode.Once, RenderTargetClearMode = SubViewport.ClearMode.Once, Disable3D = true, Msaa2D = Viewport.Msaa.Msaa4X };
        feld.AddChild(new ColorRect { Color = Colors.Black, Size = new Vector2(Pixel, Pixel / 2) });
        float f = Pixel / Breite;
        feld.AddChild(new Bodenzeichnung { Scale = new Vector2(f, f), Position = new Vector2(-X0 * f, -Z0 * f), Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add } });
        wurzel.AddChild(feld);
        for (int i = 0; i < 3; i++) await wurzel.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        var bild = feld.GetTexture().GetImage();
        feld.QueueFree();
        bild.Convert(Image.Format.Rgb8);
        bild.GenerateMipmaps();
        return ImageTexture.CreateFromImage(bild);
    }

    private float Z(float von, float bis) => von + (bis - von) * (float)_zufall.NextDouble();

    private void Linie(float x0, float z0, float x1, float z1, Color c, float breit = 0.15f) => DrawLine(new(x0, z0), new(x1, z1), c, breit);

    private void Strichel(float x0, float x1, float z, Color c, float strich, float luecke, float breit = 0.15f)
    {
        for (float x = x0; x < x1; x += strich + luecke) Linie(x, z, Math.Min(x + strich, x1), z, c, breit);
    }

    /// <summary>Schrift auf dem Boden. „nach“ in Grad: 0 liest man mit Blick nach Norden.</summary>
    private void Text(string t, float x, float z, float hoehe, Color c, float nach = 0)
    {
        var schrift = ThemeDB.FallbackFont;
        const int gross = 128;
        float f = hoehe / (gross * 0.715f);
        var b = schrift.GetStringSize(t, HorizontalAlignment.Left, -1, gross);
        DrawSetTransform(new(x, z), Mathf.DegToRad(nach), new(f, f));
        DrawString(schrift, new(-b.X / 2, gross * 0.357f), t, HorizontalAlignment.Left, -1, gross, c);
        DrawSetTransform(Vector2.Zero);
    }

    private void Pfeil(float x, float z, float richtung, Color c)
    {
        DrawSetTransform(new(x, z), 0, new(richtung, 1));
        DrawColoredPolygon(new Vector2[] { new(-2.2f, -0.09f), new(0.8f, -0.09f), new(0.8f, -0.42f), new(2.3f, 0), new(0.8f, 0.42f), new(0.8f, 0.09f), new(-2.2f, 0.09f) }, c);
        DrawSetTransform(Vector2.Zero);
    }

    private void Schraffur(Rect2 r, Color c, float abstand = 1.2f, float breit = 0.18f)
    {
        DrawRect(r, c, false, breit);
        for (float d = abstand; d < r.Size.X + r.Size.Y; d += abstand)
        {
            var a = new Vector2(r.Position.X + Math.Min(d, r.Size.X), r.Position.Y + Math.Max(0, d - r.Size.X));
            var b = new Vector2(r.Position.X + Math.Max(0, d - r.Size.Y), r.Position.Y + Math.Min(d, r.Size.Y));
            DrawLine(a, b, c, breit);
        }
    }

    /// <summary>Doppelte Reifenspur entlang eines Weges.</summary>
    private void Spur(IEnumerable<Vector2> weg, float dunkel, float halb = 0.95f, float reifen = 0.52f)
    {
        var p = weg.ToArray();
        foreach (int s in new[] { -1, 1 })
        {
            var q = new Vector2[p.Length];
            for (int i = 0; i < p.Length; i++)
            {
                var t = (p[Math.Min(i + 1, p.Length - 1)] - p[Math.Max(0, i - 1)]).Normalized();
                q[i] = p[i] + new Vector2(-t.Y, t.X) * (s * halb);
            }
            DrawPolyline(q, new Color(0, 0, dunkel), reifen);
            DrawPolyline(q, new Color(0, 0, dunkel * 0.7f), reifen * 0.55f);
        }
    }

    private IEnumerable<Vector2> Bogen(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        for (int i = 0; i <= 40; i++) yield return a.BezierInterpolate(b, c, d, i / 40f);
    }

    public override void _Draw()
    {
        // ---- Kaistreifen: sechs Fahrspuren zwischen den Kranschienen
        float[] spuren = { -5.7f, -9.5f, -13.3f, -17.1f, -20.9f, -24.7f, -28.5f };
        for (int i = 0; i < spuren.Length; i++)
        {
            if (i == 0 || i == spuren.Length - 1) Linie(-82, spuren[i], 82, spuren[i], W, 0.18f);
            else Strichel(-82, 82, spuren[i], W, 3, 4.5f, 0.14f);
            if (i == spuren.Length - 1) break;
            float mitte = (spuren[i] + spuren[i + 1]) / 2;
            foreach (float x in new[] { -58f, 12, 66 }) { Pfeil(x, mitte, 1, W); Text($"{i + 1}", x - 4.2f, mitte, 1.3f, W, 90); }
        }
        foreach (float s in new[] { Mass.SchieneWasser, Mass.SchieneLand })
            foreach (float d in new[] { -1.35f, 1.35f }) Linie(-82, s + d, 82, s + d, G, 0.12f);
        Text("KRANBEREICH", -48, -30.4f, 0.75f, G);
        Text("KRANBEREICH", 40, -30.4f, 0.75f, G);

        // ---- Straße dahinter
        Linie(-82, -36.7f, 82, -36.7f, W, 0.2f);
        Strichel(-82, 82, -41.0f, W, 3, 6, 0.14f);
        Linie(-82, -45.3f, 82, -45.3f, W, 0.2f);
        foreach (float x in new[] { -50f, 8, 56 }) { Pfeil(x, -43.1f, 1, W); Pfeil(x + 9, -38.8f, -1, W); }
        Text("30", -66, -43.1f, 1.9f, W, 90);
        // Fußweg über die Straße zum Treppenaufgang des Krans
        for (float z = -45; z < -36.9f; z += 0.95f) DrawRect(new Rect2(-31.5f, z, 3, 0.5f), W);

        // ---- Stellplätze des Stapels
        for (int b = 0; b < Stapel.Buchten; b++)
        {
            float x0 = Stapel.BuchtX(b) - 6.2f;
            for (int r = 0; r <= Stapel.Reihen; r++) Linie(x0, Mass.StapelZ - r * Stapel.Reihenabstand + 0.06f, x0 + 12.4f, Mass.StapelZ - r * Stapel.Reihenabstand + 0.06f, W, 0.09f);
            Linie(x0, Mass.StapelZ, x0, Mass.StapelZ - Stapel.Reihen * Stapel.Reihenabstand, W, 0.09f);
            Linie(x0 + 12.4f, Mass.StapelZ, x0 + 12.4f, Mass.StapelZ - Stapel.Reihen * Stapel.Reihenabstand, W, 0.09f);
            Text($"C{b * 2 + 21}", x0 + 6.2f, -47.4f, 0.95f, G);
        }

        // ---- Stellfläche für Geschirr und Sperrfläche
        Schraffur(new Rect2(54, -62, 14, 9), G);
        Schraffur(new Rect2(-70, -33.0f, 9, 3.4f), G, 0.9f, 0.14f);
        for (int i = 0; i < 6; i++) Linie(-72 + i * 3.6f, -62, -72 + i * 3.6f, -50, W, 0.1f);
        Text("NUR TERMINALFAHRZEUGE", -63, -48.4f, 0.6f, W);

        // ---- Gebrauch: Reifenspuren dort, wo gefahren wird
        for (int i = 0; i < 6; i++)
        {
            float mitte = (spuren[i] + spuren[i + 1]) / 2;
            int wieOft = i is 1 or 2 or 3 ? 7 : 3;
            for (int k = 0; k < wieOft; k++)
            {
                float v = Z(-0.4f, 0.4f), p1 = Z(0, 6), p2 = Z(0, 6);
                Spur(Enumerable.Range(0, 56).Select(n => new Vector2(-82 + n * 3, mitte + v + 0.16f * MathF.Sin(n * 0.21f + p1) + 0.07f * MathF.Sin(n * 0.63f + p2))), Z(0.025f, 0.060f));
            }
            for (int k = 0; k < 34; k++) DrawCircle(new(Z(-80, 80), mitte + Z(-0.35f, 0.35f)), Z(0.05f, 0.32f), new Color(0, 0, Z(0.05f, 0.28f)));
        }
        foreach (float mitte in new[] { -43.1f, -38.8f })
            for (int k = 0; k < 7; k++)
            {
                float v = Z(-0.4f, 0.4f), p1 = Z(0, 6);
                Spur(Enumerable.Range(0, 56).Select(n => new Vector2(-82 + n * 3, mitte + v + 0.15f * MathF.Sin(n * 0.18f + p1))), Z(0.03f, 0.065f));
            }
        // Ein- und Ausbiegen zwischen Kai und Straße
        for (int k = 0; k < 7; k++)
        {
            float z = -15.2f - 3.8f * _zufall.Next(0, 3) + Z(-0.4f, 0.4f), x = 44 + Z(-3, 5);
            Spur(Bogen(new(x, z), new(x + 13, z), new(x + 17, -26), new(x + 17, -34)).Concat(Bogen(new(x + 17, -34), new(x + 17, -40), new(x + 12, -38.8f), new(x - 6, -38.8f)).Skip(1)), Z(0.04f, 0.10f));
            float x2 = -44 + Z(-5, 4);
            Spur(Bogen(new(x2 + 16, -38.8f), new(x2 - 4, -38.8f), new(x2 - 14, -36), new(x2 - 14, -28)).Concat(Bogen(new(x2 - 14, -28), new(x2 - 14, -18), new(x2 - 6, z), new(x2 + 8, z)).Skip(1)), Z(0.04f, 0.09f));
        }
        // Reach Stacker vor dem Stapel: breite Räder, enge Bögen auf der Stelle
        for (int k = 0; k < 26; k++)
        {
            float x = Stapel.BuchtX(_zufall.Next(0, Stapel.Buchten)) + Z(-2, 2), z = Z(-40.5f, -38), w = Z(-0.9f, 0.9f);
            Spur(Bogen(new(x, -47.0f), new(x, z - 4), new(x + w * 2, z - 1), new(x + w * 9, z + 1)), Z(0.04f, 0.10f), 1.45f, 0.75f);
        }
        for (int k = 0; k < 14; k++)
        {
            var m = new Vector2(Z(0, 46), Z(-46.3f, -44));
            DrawArc(m, Z(0.8f, 2.4f), Z(0, 3), Z(3.4f, 5.5f), 20, new Color(0, 0, Z(0.06f, 0.14f)), 0.7f);
        }
        // Parkende Anhänger hinterlassen Tropfen
        for (int k = 0; k < 60; k++) DrawCircle(new(Z(-72, -52), Z(-61, -50)), Z(0.05f, 0.4f), new Color(0, 0, Z(0.05f, 0.22f)));
        // Bremsspuren
        for (int k = 0; k < 6; k++) { float x = Z(-60, 60), z = Z(-44, -10), l = Z(3, 9); Spur(new Vector2[] { new(x, z), new(x + l, z + Z(-0.2f, 0.2f)) }, Z(0.10f, 0.22f), 0.95f, 0.3f); }
    }
}
