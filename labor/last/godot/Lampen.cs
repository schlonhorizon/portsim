using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Modelle;

/// <summary>Eine Lampe, wie sie im Hafen hängt. Ob sie gerade als echte Lampe gerechnet wird, entscheidet die Verwaltung.</summary>
public sealed class Leuchte
{
    public bool Strahler; public float Weite, Winkel, Abfall = 1, Kraft, Dunst, Glanz = 0.5f, Spiegel; public Color Farbe; public bool Schatten, Mast;
    /// <summary>Lage im Träger. Strahler leuchten nach −z.</summary>
    public Transform3D Lokal; public Node3D? An; public Kranwerk? Katze; public bool Bewegt;
    public Transform3D Fest;
    public Transform3D Welt => !Bewegt ? Fest : (Katze != null ? Katze.Katze : An!.Transform) * Lokal;
}

/// <summary>
/// Verwaltet mehrere tausend Lampen. Die nächsten rechnet Godot als echte Lampen, so viele der Vorrat hergibt. Dahinter kommt das Licht aus einer Karte, die von oben auf den Hafen schaut.
/// Lichtwerte und Orte stammen aus Szene.cs in labor/modelle.
/// </summary>
public partial class Lampen : Node3D
{
    public List<Leuchte> Alle { get; } = new();
    private readonly List<Leuchte> _wasser = new();
    private Hafen _hafen = null!;
    private Wasserlicht _imWasser = null!;
    /// <summary>So viele Lampen dürfen höchstens gleichzeitig echt sein, Scheinwerfer der Fahrzeuge kommen dazu.</summary>
    public int Vorrat { get; set; } = 384;
    /// <summary>Bis zu dieser Entfernung werfen echte Lampen Schatten.</summary>
    public float Schattenweite { get; set; } = 180;
    public bool Schatten { get; set; } = true;
    public bool Sperre { get; set; }
    /// <summary>0 aus, 1 an.</summary>
    public float An { get; private set; }
    public int Echte { get; private set; }
    public int MitSchatten { get; private set; }
    public float Grenze { get; private set; } = 300;
    private float _soll;
    private readonly List<Light3D> _freiS = new(), _freiO = new();
    private readonly Dictionary<Leuchte, Light3D> _belegt = new();
    private readonly List<SpotLight3D> _fahrlicht = new();
    private double _pause;
    /// <summary>Hält den Lichtfleck dauernd im Speicher, damit das Umschalten der Schatten nichts neu lädt.</summary>
    private readonly SpotLight3D _halter = new() { Visible = false };
    private ImageTexture _karte = null!;

    private static ImageTexture? _fleck;
    /// <summary>Der Lichtfleck eines Scheinwerfers: in der Mitte gleichmäßig, zum Rand läuft er aus. Gleiche Kurve wie in Szene.cs.</summary>
    private static ImageTexture Fleck
    {
        get
        {
            if (_fleck != null) return _fleck;
            const int n = 256; var b = new byte[n * n * 4];
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float r = new Vector2((x + 0.5f) / n * 2 - 1, (y + 0.5f) / n * 2 - 1).Length(), f = 1 - Mathf.SmoothStep(0.12f, 0.97f, r);
                int i = (y * n + x) * 4; b[i] = b[i + 1] = b[i + 2] = (byte)(Mathf.Pow(f, 1 / 2.2f) * 255 + 0.5f); b[i + 3] = 255;
            }
            return _fleck = ImageTexture.CreateFromImage(Image.CreateFromData(n, n, false, Image.Format.Rgba8, b));
        }
    }

    private Leuchte Neu(Leuchte l, Node3D an, Kranwerk? katze, bool bewegt)
    {
        l.An = an; l.Katze = katze; l.Bewegt = bewegt || katze != null; l.Fest = (katze != null ? katze.Katze : an.Transform) * l.Lokal; Alle.Add(l);
        if (l.Spiegel > 0) _wasser.Add(l);
        return l;
    }

    private void Strahler(Node3D an, Vector3 ort, Vector3 nach, float weite, float winkel, Color farbe, float kraft, float dunst = 0.3f, float weit = 1, float spiegel = 1, Kranwerk? katze = null, bool bewegt = false, bool mast = false)
    {
        var d = (nach - ort).Normalized();
        Neu(new Leuchte { Strahler = true, Weite = weite, Winkel = winkel, Abfall = weit, Kraft = kraft, Dunst = dunst, Farbe = farbe, Schatten = true, Mast = mast, Spiegel = kraft * spiegel > 12 ? kraft * spiegel * 9 : 0, Lokal = new Transform3D(Basis.LookingAt(d, MathF.Abs(d.Y) > 0.99f ? Vector3.Forward : Vector3.Up), ort) }, an, katze, bewegt);
    }

    private void Rund(Node3D an, Vector3 ort, float weite, Color farbe, float kraft, float abfall = 1, float dunst = 0, float glanz = 0.5f, float spiegel = 1, Kranwerk? katze = null, bool bewegt = false) =>
        Neu(new Leuchte { Weite = weite, Abfall = abfall, Kraft = kraft, Dunst = dunst, Glanz = glanz, Farbe = farbe, Schatten = weite > 9, Spiegel = weite > 9 && kraft >= 1 ? kraft * spiegel * 26 : 0, Lokal = new Transform3D(Basis.Identity, ort) }, an, katze, bewegt);

    public void Baue(Hafen h)
    {
        _hafen = h;
        foreach (var m in h.Plan.Masten) Strahler(h, m + new Vector3(0, Zubehoer.MastHoehe - 0.9f, 0.7f), m + new Vector3(0, 0, 0.71f), 110, 74, Farben.LichtWarm, 7.2f, weit: 0.30f, spiegel: 40, dunst: 0.15f, mast: true);
        foreach (var k in h.Krane.Alle) Kranlicht(k);
        foreach (var (s, k) in h.Flotte) Schiffslicht(k, s.Riss, s.Weg != null);
        Karte(); _halter.LightProjector = Fleck; AddChild(_halter);
        _imWasser = new Wasserlicht(h, _wasser);
        for (int i = 0; i < 24; i++) { var l = new SpotLight3D { SpotRange = 32, SpotAngle = 72, SpotAttenuation = 0.35f, LightColor = Farben.LichtKalt, LightVolumetricFogEnergy = 0.2f, LightSize = 0, ShadowBlur = 1.6f, ShadowBias = 0.04f, ShadowNormalBias = 1.2f, LightBakeMode = Light3D.BakeMode.Disabled, Visible = false }; Kegel(l, false); AddChild(l); _fahrlicht.Add(l); }
        GD.Print($"Lampen: {Alle.Count}, davon im Wasser zu sehen {_wasser.Count}");
    }

    /// <summary>Lampen einer Brücke wie in labor/modelle. Am hochgeklappten Ausleger sind sie aus.</summary>
    private void Kranlicht(Kranwerk k)
    {
        var m = k.Platz.Bau; bool faehrt = k.Platz.Fahrweg > 0; float f = m.PortalU / 14.6f, h = m.Schiene / 43f; var g = m.Gelenk;
        foreach (int s in new[] { -1, 1 }) foreach (float z in new[] { -8f, 7f }) Strahler(k.Koerper, new(s * 8.0f, m.PortalU - 0.4f, z), new(s * 2.5f, 0, z * 0.9f), 32 * f, 60, Farben.LichtKalt, 4.2f * f * f, 0.05f, 0.5f, 3.1f, bewegt: faehrt);
        if (!k.Platz.Hoch)
        {
            for (float z = 10; z < m.Ausleger - 4; z += 20) Strahler(k.Koerper, g + new Vector3(0, m.TraegerU - m.GelenkY - 0.5f, z), g + new Vector3(0, -40, z + 1), 66 * h, 44, Farben.LichtKalt, 30 * h * h, 0.10f, bewegt: faehrt);
            for (float z = 6; z < m.Ausleger; z += 17) foreach (int s in new[] { -1, 1 }) Rund(k.Koerper, g + new Vector3(s * (m.TraegerX + 4.2f), m.Oben + 2.6f, z), 13.5f, Farben.LichtWarm, 1.5f, 0.8f, 0, 0.2f, bewegt: faehrt);
        }
        Strahler(k.Koerper, new(0, -0.6f, 1.6f), new(0, -36, 0), 50 * h, 26, Farben.LichtKalt, 34 * h * h, 0.15f, katze: k);
        Strahler(k.Koerper, new(0, m.Kopf + 1.2f, -Kranmass.HalbSpur - 3f), new(0, m.SpitzeY, 10), 60, 40, Farben.LichtWarm, 55, bewegt: faehrt);
        foreach (int s in new[] { -1, 1 })
        {
            Strahler(k.Koerper, new(s * 7.5f, m.PortalO + 0.6f, 10), new(s * 9.0f, m.Kopf, 15), 44, 38, Farben.LichtWarm, 18, 0.2f, bewegt: faehrt);
            Rund(k.Koerper, new(s * (m.RadX + 4), m.Kopf * 0.62f, -Kranmass.HalbSpur - 3), 19.5f, Farben.LichtWarm, 1.6f, 0.9f, 0, 0.2f, bewegt: faehrt);
        }
        Rund(k.Koerper, Bruecke.Sitz(m) + new Vector3(0, 1.4f, 0), 3.5f, Farben.LichtWarm, 1.2f, katze: k);
    }

    private void Schiffslicht(Node3D schiff, Schiffe.Riss r, bool faehrt)
    {
        float g = r.L > 300 ? 2.2f : 1, oben = r.D + r.Decks * 2.8f + 3.4f, l = r.HausLang / 2 + 0.6f;
        foreach (int s in new[] { -1, 1 })
        {
            Strahler(schiff, new(r.Haus + l, oben, s * r.HausBreit * 0.4f), new(r.Haus + l + 38 * g, r.D + 14 * g, s * r.B * 0.3f), 85 * g, 50, Farben.LichtKalt, 34, bewegt: faehrt);
            Strahler(schiff, new(r.Haus - l, oben, s * r.HausBreit * 0.4f), new(r.Haus - l - 26 * g, r.D + 12 * g, s * r.B * 0.3f), 70 * g, 50, Farben.LichtKalt, 26, bewegt: faehrt);
            Rund(schiff, new(r.Haus, r.D + 9, s * (r.B / 2 + 3.5f)), 19 * Mathf.Sqrt(g), Farben.LichtWarm, 3.0f * g, 1.1f, 0.2f, bewegt: faehrt);
        }
        float mx = Mathf.Lerp(r.VorX, r.L / 2, 0.35f);
        Strahler(schiff, new(mx - 1, r.D + r.Back + 8, 0), new(mx + 5, r.D + r.Back - 1.2f, 0), 26 * g, 62, Farben.LichtWarm, 12, 0.2f, bewegt: faehrt);
        for (int f = 1; f < r.Felder.Length; f += g > 2 ? 4 : 2) foreach (int s in new[] { -1, 1 })
            Rund(schiff, new(r.Felder[f] - 6.6f, r.D + r.Luke + (g > 2 ? 9 : 4), s * (r.B / 2 + 2.2f)), g > 2 ? 19.5f : 13, f % 8 == 1 ? Farben.LichtWarm : Farben.LichtKalt, g > 2 ? 1.7f : 1.3f, 0.9f, 0, 0.2f, bewegt: faehrt);
        Rund(schiff, new(-r.L / 2 - 4.5f, r.D + 2.0f, 0), 11 * g, Farben.LichtWarm, 3.2f * g, 1, 0, 0.2f, 0.4f, bewegt: faehrt);
    }

    // ---------------------------------------------------------------- Karte für das ferne Licht

    /// <summary>Rechnet für jede Stelle des Hafens, wie hell alle festen Lampen den Boden beleuchten. Ohne Schatten, dafür nur einmal beim Start.</summary>
    private void Karte()
    {
        var p = _hafen.Plan; float x0 = -420, x1 = p.Laenge + 160, z0 = -p.Halb - 40, z1 = p.Halb + 40, schritt = MathF.Max(1.5f, MathF.Max(x1 - x0, z1 - z0) / 2048);
        int nx = (int)((x1 - x0) / schritt), nz = (int)((z1 - z0) / schritt); var bild = new Vector3[nx * nz];
        var fest = Alle.Where(l => l.An is not null && !(l.Bewegt && l.Katze == null && l.Kraft == 0)).Select(l => (L: l, T: l.Welt)).Where(l => l.T.Origin.X - l.L.Weite < x1).ToArray();
        const int band = 32;
        Parallel.For(0, (nz + band - 1) / band, b =>
        {
            int von = b * band, bis = Math.Min(nz, von + band); float zv = z0 + von * schritt, zb = z0 + bis * schritt;
            foreach (var (l, t) in fest)
            {
                var o = t.Origin; if (o.Z + l.Weite < zv || o.Z - l.Weite > zb || o.Y > l.Weite) continue;
                var hin = -t.Basis.Z; float grenze = MathF.Tan(Mathf.DegToRad(MathF.Min(l.Winkel, 89))); var c = l.Farbe.SrgbToLinear(); var farbe = new Vector3(c.R, c.G, c.B) * l.Kraft;
                float rest = MathF.Sqrt(l.Weite * l.Weite - o.Y * o.Y);
                int xa = Math.Max(0, (int)((o.X - rest - x0) / schritt)), xb = Math.Min(nx - 1, (int)((o.X + rest - x0) / schritt)), ya = Math.Max(von, (int)((o.Z - rest - z0) / schritt)), yb = Math.Min(bis - 1, (int)((o.Z + rest - z0) / schritt));
                for (int y = ya; y <= yb; y++) for (int x = xa; x <= xb; x++)
                {
                    var d = new Vector3(x0 + (x + 0.5f) * schritt, 0, z0 + (y + 0.5f) * schritt) - o; float w = d.Length(); if (w >= l.Weite || w < 0.1f) continue;
                    float n = w / l.Weite; n *= n; n *= n; float a = (1 - n) * (1 - n) * MathF.Pow(w, -l.Abfall) * (o.Y / w);
                    if (l.Strahler)
                    {
                        float vor = d.Dot(hin); if (vor <= 0.01f) continue;
                        a *= 1 - Mathf.SmoothStep(0.12f, 0.97f, MathF.Sqrt(MathF.Max(0, w * w - vor * vor)) / vor / grenze); if (a <= 0) continue;
                    }
                    bild[y * nx + x] += farbe * a;
                }
            }
        });
        var bytes = new byte[nx * nz * 8]; var halb = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, Half>(bytes.AsSpan());
        for (int i = 0; i < bild.Length; i++) { halb[i * 4] = (Half)MathF.Min(bild[i].X, 60); halb[i * 4 + 1] = (Half)MathF.Min(bild[i].Y, 60); halb[i * 4 + 2] = (Half)MathF.Min(bild[i].Z, 60); halb[i * 4 + 3] = (Half)1f; }
        // Der Rand muss schwarz sein, sonst zöge sich sein Licht endlos über Land und Meer
        for (int i = 0; i < nx * nz; i++) { int x = i % nx, y = i / nx; if (x == 0 || y == 0 || x == nx - 1 || y == nz - 1) halb[i * 4] = halb[i * 4 + 1] = halb[i * 4 + 2] = (Half)0f; }
        _karte = ImageTexture.CreateFromImage(Image.CreateFromData(nx, nz, false, Image.Format.Rgbah, bytes));
        RenderingServer.GlobalShaderParameterSet("lichtkarte", _karte.GetRid());
        RenderingServer.GlobalShaderParameterSet("lichtfeld", new Vector4(x0, z0, 1 / (nx * schritt), 1 / (nz * schritt)));
    }

    // ---------------------------------------------------------------- Auswahl

    public void Stelle(float an) { An = an; _pause = 0; }

    private static readonly Comparison<(float W, int I)> Nach = (a, b) => a.W.CompareTo(b.W);
    private readonly List<(float W, int I)> _folge = new();

    public void Stelle(Camera3D auge)
    {
        float an = Sperre ? 0 : An;
        RenderingServer.GlobalShaderParameterSet("lichtkraft", an);
        Stoffe.Wasser.SetShaderParameter("lampen_an", an);
        if (an < 0.01f) { if (_belegt.Count > 0) { foreach (var l in _belegt.Keys.ToList()) Gib(l); foreach (var l in _fahrlicht) l.Visible = false; } Echte = MitSchatten = 0; return; }
        var o = auge.GlobalPosition; double delta = GetProcessDeltaTime();
        if ((_pause -= delta) <= 0) { _pause = 0.12; Waehle(o); }
        Grenze = _soll > 0 && MathF.Abs(Grenze - _soll) > _soll * 0.5f ? _soll : Mathf.Lerp(Grenze, _soll, (float)Math.Min(1, delta * 4));
        RenderingServer.GlobalShaderParameterSet("lichtab", Grenze);
        MitSchatten = 0;
        foreach (var (l, k) in _belegt)
        {
            if (l.Bewegt) k.Transform = l.Welt;
            float weit = MathF.Max(0, k.Position.DistanceTo(o) - l.Weite);
            k.LightEnergy = l.Kraft * an; k.DistanceFadeBegin = Grenze * 0.72f + l.Weite; k.DistanceFadeLength = Grenze * 0.28f;
            bool s = Schatten && l.Schatten && weit < (k.ShadowEnabled ? Schattenweite * 1.1f : Schattenweite); if (s != k.ShadowEnabled) { k.ShadowEnabled = s; if (k is SpotLight3D sp) Kegel(sp, s); } if (s) MitSchatten++;
        }
        Echte = _belegt.Count;
        Fahrlicht(o, an);
        _imWasser.Stelle(o, delta);
    }

    private void Waehle(Vector3 o)
    {
        _folge.Clear();
        for (int i = 0; i < Alle.Count; i++)
        {
            var l = Alle[i]; var ort = l.Bewegt ? l.Welt.Origin : l.Fest.Origin; float d = MathF.Max(0, o.DistanceTo(ort) - l.Weite); if (d > 900) continue;
            if (!_hafen.Blick.Sieht(ort, l.Weite, 12 + d * 0.15f)) continue;
            _folge.Add((d, i));
        }
        _folge.Sort(Nach);
        int n = Math.Min(Vorrat, _folge.Count);
        // Reicht der Vorrat nicht, rückt die Grenze zur Karte näher heran
        _soll = n == 0 ? 1 : _folge.Count > Vorrat ? MathF.Max(40, _folge[n - 1].W) : 900;
        var will = new HashSet<Leuchte>(n); for (int i = 0; i < n; i++) will.Add(Alle[_folge[i].I]);
        foreach (var l in _belegt.Keys.Where(l => !will.Contains(l)).ToList()) Gib(l);
        foreach (var l in will) if (!_belegt.ContainsKey(l)) Nimm(l);
    }

    /// <summary>
    /// Godot rechnet das Lichtbild einer Lampe nur, wenn sie Schatten wirft. Ohne Schatten bliebe sie dunkel.
    /// Dann ahmt die eingebaute Kegelkurve den Fleck nach, abgestimmt auf halben Abstand zum Rand.
    /// </summary>
    private static void Kegel(SpotLight3D l, bool bild)
    {
        l.LightProjector = bild ? Fleck : null; float k = Mathf.DegToRad(MathF.Min(l.SpotAngle, 89)), w = MathF.Atan(MathF.Tan(k) / 2);
        l.SpotAngleAttenuation = bild ? 0.12f : MathF.Log((1 - MathF.Cos(w)) / (1 - MathF.Cos(k))) / MathF.Log(0.42f);
    }

    private void Gib(Leuchte l) { var k = _belegt[l]; k.Visible = false; (l.Strahler ? _freiS : _freiO).Add(k); _belegt.Remove(l); }

    private void Nimm(Leuchte l)
    {
        var frei = l.Strahler ? _freiS : _freiO; Light3D k;
        if (frei.Count > 0) { k = frei[^1]; frei.RemoveAt(frei.Count - 1); }
        else { k = l.Strahler ? new SpotLight3D { ShadowBlur = 1.6f } : new OmniLight3D(); k.LightBakeMode = Light3D.BakeMode.Disabled; k.LightSize = 0; k.DistanceFadeEnabled = true; k.DistanceFadeShadow = 1e5f; AddChild(k); }
        if (k is SpotLight3D s) { s.SpotRange = l.Weite; s.SpotAngle = l.Winkel; s.SpotAttenuation = l.Abfall; Kegel(s, false); s.ShadowBias = 0.04f; s.ShadowNormalBias = 1.2f; } else if (k is OmniLight3D r) { r.OmniRange = l.Weite; r.OmniAttenuation = l.Abfall; r.ShadowBias = 0.05f; r.ShadowNormalBias = 1.5f; }
        k.LightColor = l.Farbe; k.LightVolumetricFogEnergy = l.Dunst; k.LightSpecular = l.Glanz; k.ShadowEnabled = false; k.ShadowCasterMask = l.Mast ? ~Szene.MastEbene : uint.MaxValue; k.Transform = l.Welt; k.Visible = true;
        _belegt[l] = k;
    }

    private readonly List<(float W, int I)> _wagen = new();
    /// <summary>Die nächsten Fahrzeuge bekommen echte Scheinwerfer. Weiter weg liegt ein gemalter Lichtkegel auf dem Boden.</summary>
    private void Fahrlicht(Vector3 o, float an)
    {
        _wagen.Clear(); var v = _hafen.Verkehr; int n = v.Lage.Length;
        for (int i = 0; i < n; i++) { float w = v.Lage[i].Origin.DistanceTo(o); if (w < 90 && _hafen.Blick.Sieht(v.Lage[i].Origin, 34)) _wagen.Add((w, i)); }
        _wagen.Sort(Nach);
        for (int i = 0; i < _fahrlicht.Count; i++)
        {
            var l = _fahrlicht[i]; bool da = i < _wagen.Count && FahrzeugeAn; l.Visible = da; if (!da) continue;
            var (w, k) = _wagen[i]; var p = v.Lampe(k); var t = v.Lage[k]; var ort = t * new Vector3(p.X + 0.85f, MathF.Min(p.Y, 0.95f), 0); var nach = ort + t.Basis.X * 5 + Vector3.Down * 1.35f;
            l.LookAtFromPosition(ort, nach); l.LightEnergy = 4 * an * (1 - Mathf.SmoothStep(65, 90, w)); bool s = Schatten && i < 8; if (s != l.ShadowEnabled) { l.ShadowEnabled = s; Kegel(l, s); }
        }
    }
    public bool FahrzeugeAn { get; set; } = true;
    public bool WasserFertig => _imWasser.Fertig;
}

/// <summary>
/// Lampen im Wasser. Der Shader rechnet höchstens 512, deshalb wechseln sie mit der Kamera. Zu jeder gehört eine Karte, von wo auf dem Wasser man sie sieht. Verfahren wie Lichtsicht.cs in labor/modelle, nur gröber und in Häppchen im Hintergrund.
/// </summary>
public sealed class Wasserlicht
{
    public const int Plaetze = 512, Richtungen = 256, Ringe = 64; private const float Halb = 60;
    private readonly List<Leuchte> _alle; private readonly Leuchte?[] _platz = new Leuchte?[Plaetze]; private readonly float[] _da = new float[Plaetze]; private readonly bool[] _bereit = new bool[Plaetze];
    private readonly Strahlnetz.Welt _welt; private readonly Rect2[] _land; private readonly Texture2DArray _bild = new(); private Task<List<(int, Leuchte, byte[])>>? _arbeit; private double _pause;
    private readonly Vector4[] _ort = new Vector4[Plaetze], _hin = new Vector4[Plaetze]; private readonly Vector3[] _farbe = new Vector3[Plaetze]; private bool _neu = true;
    public bool Fertig { get; private set; }

    public Wasserlicht(Hafen h, List<Leuchte> alle)
    {
        _alle = alle; _land = h.Land().ToArray(); var stand = new List<(Strahlnetz, Transform3D)>();
        Strahlnetz Kiste(Vector3 a, Vector3 b) { var w = new Werkstueck(); w.Quader(a.X, b.X, a.Y, b.Y, a.Z, b.Z, 0); return Netz(w); }
        Strahlnetz Netz(Werkstueck w) { var d = w.Daten(Blatt.Fest); return new Strahlnetz(d.Ecken.Select(i => d.Punkte[i]).ToList()); }
        foreach (var r in _land) stand.Add((Kiste(new(r.Position.X, -20, r.Position.Y), new(r.End.X, 0, r.End.Y)), Transform3D.Identity));
        // Blöcke zählen je Bucht als eine Kiste, Ladung je Feld des Schiffs. Für die Sicht auf das Wasser reicht das
        foreach (var g in h.Plan.Lager.GroupBy(k => (k.Block, k.Bucht))) { var a = Vector3.One * 1e9f; var b = -a; foreach (var k in g) { var o = k.Ort.Origin; float l = Containerlager.Laenge(k.Typ) / 2; a = a.Min(new Vector3(o.X - l, 0, o.Z - 1.22f)); b = b.Max(new Vector3(o.X + l, o.Y + Containerlager.Hoehe(k.Typ), o.Z + 1.22f)); } stand.Add((Kiste(a, b), Transform3D.Identity)); }
        var ladung = h.Plan.Ladung.ToDictionary(l => l.Key, l => l.Value.Alle.GroupBy(c => Mathf.RoundToInt(c.Ort.Origin.X)).Select(g => Kiste(new(g.Min(c => c.Ort.Origin.X) - 6.1f, (l.Key.Gross ? Schiffe.Gross : Schiffe.Klein).D, g.Min(c => c.Ort.Origin.Z) - 1.2f), new(g.Max(c => c.Ort.Origin.X) + 6.1f, g.Max(c => c.Ort.Origin.Y) + 2.6f, g.Max(c => c.Ort.Origin.Z) + 1.2f))).ToList());
        var rumpf = new Dictionary<bool, Strahlnetz>();
        foreach (var s in h.Plan.Schiffe_.Where(s => s.Weg == null)) { if (!rumpf.TryGetValue(s.Gross, out var n)) rumpf[s.Gross] = n = Netz(Buendel.Baue(Schiffe.Modell(s.Riss), 2, _ => true)); stand.Add((n, s.Ort)); foreach (var k in ladung[(s.Gross, s.Variante)]) stand.Add((k, s.Ort)); }
        _welt = new Strahlnetz.Welt(stand);
        var leer = Image.CreateEmpty(Richtungen, Ringe, false, Image.Format.R8); _bild.CreateFromImages(new Godot.Collections.Array<Image>(Enumerable.Repeat(leer, Plaetze)));
        Stoffe.Wasser.SetShaderParameter("sicht", _bild);
    }

    public void Stelle(Vector3 auge, double delta)
    {
        if (_arbeit is { IsCompleted: true })
        {
            foreach (var (i, l, karte) in _arbeit.Result) if (_platz[i] == l) { _bild.UpdateLayer(Image.CreateFromData(Richtungen, Ringe, false, Image.Format.R8, karte), i); _bereit[i] = true; }
            _arbeit = null;
        }
        if ((_pause -= delta) <= 0) { _pause = 0.5; Waehle(auge); }
        if (_arbeit == null)
        {
            var offen = Enumerable.Range(0, Plaetze).Where(i => _platz[i] != null && !_bereit[i]).Take(32).Select(i => (i, _platz[i]!, _platz[i]!.Welt.Origin)).ToList(); Fertig = offen.Count == 0;
            if (offen.Count > 0) _arbeit = Task.Run(() => { var e = new (int, Leuchte, byte[])[offen.Count]; Parallel.For(0, offen.Count, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, System.Environment.ProcessorCount / 3) }, k => e[k] = (offen[k].i, offen[k].Item2, offen[k].Item2.Bewegt && offen[k].Item2.Katze == null && offen[k].Item2.An != null && offen[k].Item3.Y < 90 && Ueber(offen[k].Item3) ? Frei() : Karte(offen[k].Item3))); return e.ToList(); });
        }
        for (int i = 0; i < Plaetze; i++)
        {
            var l = _platz[i]; if (l == null) continue;
            float soll = _bereit[i] ? 1 : 0; if (_da[i] != soll) { _da[i] = Mathf.MoveToward(_da[i], soll, (float)delta * 2.5f); _neu = true; }
            if (!l.Bewegt && !_neu) continue;
            var t = l.Welt; var h = -t.Basis.Z; _ort[i] = new(t.Origin.X, t.Origin.Y, t.Origin.Z, l.Strahler ? MathF.Cos(Mathf.DegToRad(l.Winkel)) : -1);
            _hin[i] = l.Strahler ? new(h.X, h.Y, h.Z, l.Spiegel * _da[i]) : new(0, -1, 0, l.Spiegel * _da[i]); _farbe[i] = new(l.Farbe.R, l.Farbe.G, l.Farbe.B); if (l.Bewegt) _neu = true;
        }
        if (!_neu) return;
        _neu = false; int zahl = Plaetze; while (zahl > 0 && _platz[zahl - 1] == null) zahl--;
        Stoffe.Wasser.SetShaderParameter("lampen_zahl", zahl); Stoffe.Wasser.SetShaderParameter("lampen_ort", _ort); Stoffe.Wasser.SetShaderParameter("lampen_hin", _hin); Stoffe.Wasser.SetShaderParameter("lampen_farbe", _farbe);
    }

    private void Waehle(Vector3 auge)
    {
        if (_alle.Count <= Plaetze && _platz[0] != null) return;
        var folge = _alle.Select(l => (L: l, W: l.Spiegel / MathF.Pow(MathF.Max(40, l.Welt.Origin.DistanceTo(auge)), 2))).OrderByDescending(l => l.W).Select(l => l.L).ToList();
        var bleibt = folge.Take(Plaetze + 60).ToHashSet(); var frei = new Queue<int>(); var da = new HashSet<Leuchte>();
        for (int i = 0; i < Plaetze; i++) if (_platz[i] is { } l && bleibt.Contains(l)) da.Add(l); else { if (_platz[i] != null) { _platz[i] = null; _hin[i] = default; _neu = true; } _bereit[i] = false; _da[i] = 0; frei.Enqueue(i); }
        foreach (var l in folge.Take(Plaetze)) if (!da.Contains(l)) { if (frei.Count == 0) break; _platz[frei.Dequeue()] = l; _neu = true; }
    }

    private bool Ueber(Vector3 o) => !_land.Any(r => r.HasPoint(new Vector2(o.X, o.Z)));
    /// <summary>Fahrende Schiffe sind draußen auf freiem Wasser, dort verdeckt nichts.</summary>
    private static byte[] Frei() { var b = new byte[Richtungen * Ringe]; Array.Fill(b, (byte)255); return b; }

    private byte[] Karte(Vector3 lampe)
    {
        var b = new byte[Richtungen * Ringe];
        for (int y = 0; y < Ringe; y++)
        {
            float v = (y + 0.5f) / Ringe, r = Halb * v / (1 - v);
            for (int x = 0; x < Richtungen; x++)
            {
                float w = Mathf.Tau * (x + 0.5f) / Richtungen; var p = new Vector3(lampe.X + MathF.Cos(w) * r, Mass.Wasser + 0.02f, lampe.Z + MathF.Sin(w) * r); var q = new Vector2(p.X, p.Z); bool land = false;
                foreach (var f in _land) if (f.HasPoint(q)) { land = true; break; }
                if (land) continue;
                float l = lampe.DistanceTo(p); b[y * Richtungen + x] = _welt.Trifft(lampe, p, MathF.Min(0.7f / l, 0.5f), 0.9995f) ? (byte)0 : (byte)255;
            }
        }
        return b;
    }
}
