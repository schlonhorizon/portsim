using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Modelle;

/// <summary>
/// Zeichnung eines Kaiabschnitts von 110 m, die sich am Kai wiederholt. Das Malwerkzeug stammt aus labor/modelle, die Linien folgen den Bahnen in Plan.cs.
/// Hinter z = −49 wiederholt der Shader die Strecke bis −76 für jede Blockreihe.
/// Zeichnet Markierungen und Gebrauchsspuren einmal beim Start in ein großes Bild. Rot: weiße Farbe, Grün: gelbe Farbe, Blau: Gummiabrieb und Öl.
/// </summary>
public partial class Bodenzeichnung : Node2D
{
    public const float X0 = -55, Z0 = -82, Breite = 110, Tiefe = 82;
    private const int Pixel = 6144, Hoch = 4580;
    private static readonly Color W = new(1, 0, 0), G = new(0, 1, 0);
    private readonly Random _zufall = new(4711);

    public static async Task<Texture2D> Male(Node wurzel)
    {
        var feld = new SubViewport { Size = new Vector2I(Pixel, Hoch), RenderTargetUpdateMode = SubViewport.UpdateMode.Once, RenderTargetClearMode = SubViewport.ClearMode.Once, Disable3D = true, Msaa2D = Viewport.Msaa.Msaa4X };
        feld.AddChild(new ColorRect { Color = Colors.Black, Size = new Vector2(Pixel, Hoch) });
        float f = Pixel / Breite;
        feld.AddChild(new Bodenzeichnung { Scale = new Vector2(f, Hoch / Tiefe), Position = new Vector2(-X0 * f, -Z0 * Hoch / Tiefe), Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add } });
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

    /// <summary>Weg am Kai entlang. Er schwankt so, dass Anfang und Ende zusammenpassen.</summary>
    private IEnumerable<Vector2> Entlang(float mitte, float v, float p1, float p2) => Enumerable.Range(0, 45).Select(n => { float w = Mathf.Tau * (n - 2) / 40; return new Vector2(-55 + (n - 2) * 2.75f, mitte + v + 0.16f * MathF.Sin(w * 3 + p1) + 0.07f * MathF.Sin(w * 7 + p2)); });

    public override void _Draw()
    {
        // ---- Kaistreifen zwischen den Kranschienen: zwei Fahrbahnen, dazwischen Platz für Lukendeckel
        foreach (float z in new[] { -8.0f, -14.8f, -15.8f, -22.4f }) Linie(-56, z, 56, z, W, 0.18f);
        foreach (float z in new[] { -11.4f, -19.0f }) foreach (float x in new[] { -30f, 25 }) Pfeil(x, z, 1, W);
        foreach (float s in new[] { Mass.SchieneWasser, Mass.SchieneLand }) foreach (float d in new[] { -1.35f, 1.35f }) Linie(-56, s + d, 56, s + d, G, 0.12f);
        Text("KRANBEREICH", -48, -30.4f, 0.75f, G); Text("KRANBEREICH", 12, -30.4f, 0.75f, G);
        // ---- Straße dahinter
        Linie(-56, -35.2f, 56, -35.2f, W, 0.2f); Strichel(-55, 55, -40.45f, W, 3.5f, 7.5f, 0.14f); Linie(-56, -46.0f, 56, -46.0f, W, 0.2f);
        foreach (float x in new[] { -38f, 18 }) { Pfeil(x, -37.6f, -1, W); Pfeil(x, -43.3f, -1, W); }
        Text("30", 2, -37.6f, 1.9f, W, -90);
        // ---- Blockreihe: Stellplätze und die beiden Fahrspuren daneben. Wiederholt sich alle 27 m
        for (int r = 0; r <= 6; r++) Linie(-56, -51.5f - r * 2.6f, 56, -51.5f - r * 2.6f, W, 0.09f);
        foreach (float z in new[] { -51.5f + 5.7f - 27, -51.5f - 15.6f - 5.7f }) Strichel(-55, 55, z, W, 3.5f, 7.5f, 0.12f);
        foreach (float x in new[] { -25f, 30 }) { Pfeil(x, -69.95f, -1, W); Pfeil(x, -75.65f, 1, W); }

        // ---- Gebrauch: Reifenspuren genau auf den Bahnen
        foreach (var (z, mal) in new[] { (-11.4f, 9), (-19f, 8), (-37.6f, 8), (-43.3f, 9), (-69.95f, 8), (-75.65f, 8), (-48.65f, 8) })
        {
            for (int k = 0; k < mal; k++) Spur(Entlang(z, Z(-0.4f, 0.4f), Z(0, 6), Z(0, 6)), Z(0.03f, 0.065f));
            for (int k = 0; k < 26; k++) DrawCircle(new(Z(-53, 53), z + Z(-0.35f, 0.35f)), Z(0.05f, 0.32f), new Color(0, 0, Z(0.05f, 0.28f)));
        }
        for (int k = 0; k < 14; k++) DrawArc(new Vector2(Z(-48, 48), Z(-31, -25)), Z(0.8f, 2.4f), Z(0, 3), Z(3.4f, 5.5f), 20, new Color(0, 0, Z(0.05f, 0.12f)), 0.7f);
        for (int k = 0; k < 6; k++) { float x = Z(-45, 38), z = new[] { -11.4f, -19, -37.6f, -43.3f }[_zufall.Next(4)], l = Z(3, 9); Spur(new Vector2[] { new(x, z), new(x + l, z + Z(-0.2f, 0.2f)) }, Z(0.10f, 0.22f), 0.95f, 0.3f); }
    }
}
