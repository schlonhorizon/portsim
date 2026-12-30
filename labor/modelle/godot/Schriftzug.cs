using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Modelle;

/// <summary>
/// Eine eigene Schriftart aus Balken, Schrägen und gerundeten Ringen. Kein fremder Zeichensatz: Strichstärke, Breite, Rundung und Neigung machen aus demselben Gerüst sehr verschiedene Schriftzüge.
/// Alle Maße gelten für die Buchstabenhöhe 1.
/// </summary>
public sealed record Schriftart(float Strich, float Breite, float Rund, float Neigung = 0, float Abstand = 0.12f, float Schnitt = 0, float Rille = 0)
{
    private const float Weit = 9;
    private static float Kasten(Vector2 p, float x0, float y0, float x1, float y1) => MathF.Max(MathF.Max(x0 - p.X, p.X - x1), MathF.Max(y0 - p.Y, p.Y - y1));
    private float Steg(Vector2 p, float x, float y0 = 0, float y1 = 1) => Kasten(p, x, y0, x + Strich, y1);
    private float Quer(Vector2 p, float y, float x0, float x1) => Kasten(p, x0, y, x1, y + Strich);
    /// <summary>Schräger Strich, oben und unten waagrecht abgeschnitten.</summary>
    private float Schraeg(Vector2 p, float x0, float y0, float x1, float y1)
    {
        float s = (x1 - x0) / (y1 - y0), k = 1 / MathF.Sqrt(1 + s * s);
        return MathF.Max((MathF.Abs(p.X - x0 - (p.Y - y0) * s) - Strich / k / 2) * k, MathF.Max(MathF.Min(y0, y1) - p.Y, p.Y - MathF.Max(y0, y1)));
    }
    private float Dick(float x0, float x1) => Strich * MathF.Sqrt(1 + (x1 - x0) * (x1 - x0));
    /// <summary>Ring aus einem Rechteck mit eigenen Radien links oben, rechts oben, rechts unten, links unten.</summary>
    private float Ring(Vector2 p, float x0, float y0, float x1, float y1, float lo, float ro, float ru, float lu)
    {
        float hx = (x1 - x0) / 2, hy = (y1 - y0) / 2, x = p.X - x0 - hx, y = p.Y - y0 - hy;
        float r = MathF.Min(x > 0 ? (y > 0 ? ro : ru) : (y > 0 ? lo : lu), MathF.Min(hx, hy));
        float qx = MathF.Abs(x) - hx + r, qy = MathF.Abs(y) - hy + r;
        float d = MathF.Min(MathF.Max(qx, qy), 0) + MathF.Sqrt(MathF.Max(qx, 0) * MathF.Max(qx, 0) + MathF.Max(qy, 0) * MathF.Max(qy, 0)) - r;
        return MathF.Max(d, -d - Strich);
    }
    private static float Ohne(float d, float weg) => MathF.Max(d, -weg);

    public float Weite(char c) => c switch { 'I' => Strich, 'M' => Breite * 1.22f, 'W' => Breite * 1.55f, 'Æ' => Breite * 1.55f, 'E' or 'L' or 'T' => Breite * 0.88f, ' ' => Breite * 0.5f, _ => Breite };

    /// <summary>Abstand zum Rand des Buchstabens, innen negativ. p mit y nach oben, 0 bis 1.</summary>
    private float Abstandsfeld(char c, Vector2 p)
    {
        float w = Strich, W = Weite(c), R = Rund, m = 0.5f - w / 2, e = 0.30f;
        float a, b;
        switch (c)
        {
            case 'S':
                a = Ohne(Ring(p, 0, m, W, 1, R, R, R, R), Kasten(p, W / 2, -1, Weit, 1 - e));
                b = Ohne(Ring(p, 0, 0, W, m + w, R, R, R, R), Kasten(p, -Weit, e, W / 2, 2));
                return MathF.Min(a, b);
            case 'T': return MathF.Min(Steg(p, W / 2 - w / 2), Quer(p, 1 - w, 0, W));
            case 'I': return Steg(p, 0);
            case 'L': return MathF.Min(Steg(p, 0), Quer(p, 0, 0, W));
            case 'E': return MathF.Min(Steg(p, 0), MathF.Min(Quer(p, 0, 0, W), MathF.Min(Quer(p, m, 0, W * 0.9f), Quer(p, 1 - w, 0, W))));
            case 'O': return Ring(p, 0, 0, W, 1, R, R, R, R);
            case 'Q': return MathF.Min(Ring(p, 0, 0, W, 1, R, R, R, R), Schraeg(p, W * 0.56f, 0.34f, W - w * 0.35f, 0));
            case 'G':
                a = Ohne(Ring(p, 0, 0, W, 1, R, R, R * 0.4f, R), Kasten(p, W / 2, m + w, Weit, 1 - e));
                return MathF.Min(a, Quer(p, m, W * 0.5f, W));
            case 'R':
                a = MathF.Min(Ring(p, 0, m - 0.04f, W, 1, 0, R, R, 0), Steg(p, 0));
                float d = Dick(W * 0.5f, W);
                return MathF.Min(a, Schraeg(p, W - d * 0.62f, 0, W * 0.52f, m));
            case 'N': { float k = Dick(0, W); return MathF.Min(MathF.Min(Steg(p, 0), Steg(p, W - w)), Schraeg(p, k * 0.5f, 1, W - k * 0.5f, 0)); }
            case 'M':
            {
                float k = Dick(0, W / 2);
                return MathF.Min(MathF.Min(Steg(p, 0), Steg(p, W - w)), MathF.Min(Schraeg(p, k * 0.5f, 1, W / 2, 0.12f), Schraeg(p, W - k * 0.5f, 1, W / 2, 0.12f)));
            }
            case 'V': { float k = Dick(0, W / 2); return MathF.Min(Schraeg(p, k * 0.5f, 1, W / 2, 0), Schraeg(p, W - k * 0.5f, 1, W / 2, 0)); }
            case 'W':
            {
                float k = Dick(0, W / 4), q = W * 0.27f;
                return MathF.Min(MathF.Min(Schraeg(p, k * 0.5f, 1, q, 0), Schraeg(p, W / 2, 1, q, 0)), MathF.Min(Schraeg(p, W / 2, 1, W - q, 0), Schraeg(p, W - k * 0.5f, 1, W - q, 0)));
            }
            case 'Æ':
            {
                float s = W * 0.50f, k = Dick(0, s);
                a = MathF.Min(Steg(p, s), MathF.Min(Quer(p, 0, s, W), MathF.Min(Quer(p, m, s, W * 0.94f), Quer(p, 1 - w, s - w * 0.4f, W))));
                b = MathF.Min(Schraeg(p, k * 0.5f, 0, s + w * 0.35f, 1), Quer(p, 0.20f, s * 0.42f, s + 0.02f));
                return MathF.Min(a, b);
            }
            default: return Weit;
        }
    }

    public float Laenge(string text) { float l = 0; foreach (char c in text) l += Weite(c) + Abstand; return l - Abstand; }

    /// <summary>Abstand für den ganzen Schriftzug. p in Buchstabenhöhen, links unten ist 0.</summary>
    public float Feld(string text, Vector2 p)
    {
        p.X -= p.Y * Neigung;
        float x = 0, d = Weit;
        foreach (char c in text)
        {
            float b = Weite(c);
            if (p.X > x - 0.4f && p.X < x + b + 0.4f) d = MathF.Min(d, Abstandsfeld(c, new Vector2(p.X - x, p.Y)));
            x += b + Abstand;
        }
        d = MathF.Max(d, MathF.Max(-p.Y, p.Y - 1));
        if (Schnitt > 0) d = Ohne(d, MathF.Abs(p.Y - 0.36f) - Schnitt); // waagrechter Schnitt durch alle Buchstaben
        if (Rille > 0) d = Ohne(d, MathF.Abs(d + Strich / 2) - Rille);  // feine Rille in der Strichmitte
        return d;
    }
}

/// <summary>Zeichenfläche einer Containerseite in Metern, 0 links oben. Rot trägt die Schriftfarbe, Grün die zweite Farbe.</summary>
public sealed class Seite
{
    private readonly int _b, _h;
    private readonly byte[] _daten;
    public readonly float L, H;

    public Seite(float l, float h, int breite, int hoehe) { (L, H, _b, _h) = (l, h, breite, hoehe); _daten = new byte[breite * hoehe * 2]; }

    /// <summary>Füllt alles, wo das Feld (Meter, innen negativ) unter null liegt.</summary>
    public Seite Male(int kanal, float x0, float y0, float x1, float y1, Func<Vector2, float> feld, bool loeschen = false)
    {
        float mx = _b / L, my = _h / H, k = MathF.Min(mx, my);
        int u0 = Math.Max(0, (int)(x0 * mx) - 2), u1 = Math.Min(_b, (int)(x1 * mx) + 3), v0 = Math.Max(0, (int)(y0 * my) - 2), v1 = Math.Min(_h, (int)(y1 * my) + 3);
        Parallel.For(v0, Math.Max(v0, v1), v =>
        {
            for (int u = u0; u < u1; u++)
            {
                float a = Math.Clamp(0.5f - feld(new Vector2((u + 0.5f) / mx, (v + 0.5f) / my)) * k, 0, 1);
                int i = (v * _b + u) * 2 + kanal;
                _daten[i] = loeschen ? (byte)(_daten[i] * (1 - a)) : Math.Max(_daten[i], (byte)(a * 255 + 0.5f));
            }
        });
        return this;
    }

    /// <summary>Schriftzug mit linker oberer Ecke (x, y) und Höhe h.</summary>
    public Seite Wort(string text, Schriftart s, float x, float y, float h, int kanal = 0)
    {
        float l = s.Laenge(text) * h, n = Math.Abs(s.Neigung) * h;
        return Male(kanal, x - n, y, x + l + n, y + h, p => s.Feld(text, new Vector2((p.X - x) / h, 1 - (p.Y - y) / h)) * h);
    }
    /// <summary>Schriftzug, der bei x endet.</summary>
    public Seite WortRechts(string text, Schriftart s, float x, float y, float h, int kanal = 0) => Wort(text, s, x - s.Laenge(text) * h, y, h, kanal);
    public Seite WortMitte(string text, Schriftart s, float x, float y, float h, int kanal = 0) => Wort(text, s, x - s.Laenge(text) * h / 2, y, h, kanal);

    public Seite Balken(int kanal, float x0, float y0, float x1, float y1) => Male(kanal, x0, y0, x1, y1, p => MathF.Max(MathF.Max(x0 - p.X, p.X - x1), MathF.Max(y0 - p.Y, p.Y - y1)));
    /// <summary>Schräges Band: unten bei x, oben um „schub“ versetzt.</summary>
    public Seite Band(int kanal, float x, float breite, float schub) =>
        Male(kanal, MathF.Min(x, x + schub) - breite, 0, MathF.Max(x, x + schub) + breite, H, p => { float t = 1 - p.Y / H, k = 1 / MathF.Sqrt(1 + schub * schub / (H * H)); return (MathF.Abs(p.X - x - schub * t) - breite / 2) * k; });
    public Seite Rahmen(int kanal, float x0, float y0, float x1, float y1, float dick) =>
        Male(kanal, x0, y0, x1, y1, p => { float d = MathF.Max(MathF.Max(x0 - p.X, p.X - x1), MathF.Max(y0 - p.Y, p.Y - y1)); return MathF.Max(d, -d - dick); });
    public Seite Kreis(int kanal, float x, float y, float r, float dick = 0) => Male(kanal, x - r, y - r, x + r, y + r, p => { float d = p.DistanceTo(new Vector2(x, y)) - r; return dick > 0 ? MathF.Max(d, -d - dick) : d; });
    /// <summary>Unregelmäßig übermalter Fleck: ein Rechteck mit ausgefranstem Rand.</summary>
    public Seite Uebermalt(int kanal, float x0, float y0, float x1, float y1, float zahl) =>
        Male(kanal, x0 - 0.1f, y0 - 0.1f, x1 + 0.1f, y1 + 0.1f, p => MathF.Max(MathF.Max(x0 - p.X, p.X - x1), MathF.Max(y0 - p.Y, p.Y - y1)) + 0.035f * MathF.Sin(p.X * 9.1f + zahl) * MathF.Sin(p.Y * 7.3f + zahl * 2) + 0.02f * MathF.Sin(p.X * 23 + p.Y * 17));

    public Image Bild() { var b = Image.CreateFromData(_b, _h, false, Image.Format.Rg8, _daten); b.GenerateMipmaps(); return b; }
    /// <summary>Als Bild mit Durchsicht in echten Farben, für die Ausgabe neben den GLB-Dateien.</summary>
    public Image Farbbild(Color schrift, Color zweit)
    {
        var aus = new byte[_b * _h * 4];
        for (int i = 0; i < _b * _h; i++)
        {
            float a = _daten[i * 2] / 255f, z = _daten[i * 2 + 1] / 255f, d = a + z * (1 - a);
            var c = d > 0 ? new Color((schrift.R * a + zweit.R * z * (1 - a)) / d, (schrift.G * a + zweit.G * z * (1 - a)) / d, (schrift.B * a + zweit.B * z * (1 - a)) / d) : schrift;
            aus[i * 4] = (byte)(c.R * 255); aus[i * 4 + 1] = (byte)(c.G * 255); aus[i * 4 + 2] = (byte)(c.B * 255); aus[i * 4 + 3] = (byte)(d * 255);
        }
        return Image.CreateFromData(_b, _h, false, Image.Format.Rgba8, aus);
    }
}
