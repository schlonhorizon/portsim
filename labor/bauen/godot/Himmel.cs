using System;
using Godot;

namespace Portsim.Labor.Bild;

/// <summary>Sonne, Mond, Himmel und Dunst. Alles folgt aus Monat, Uhrzeit und Breitengrad. Übernommen aus spiel/godot.</summary>
public partial class Himmel : Node3D
{
    private DirectionalLight3D _sonne = null!, _mond = null!;
    private ProceduralSkyMaterial _luft = null!;
    private Godot.Environment _umgebung = null!;
    private int _letzteMinute = -1;

    /// <summary>0 am Tag, 1 in der Nacht.</summary>
    public float Dunkelheit { get; private set; }

    public override void _Ready()
    {
        _sonne = new DirectionalLight3D
        {
            ShadowEnabled = true, DirectionalShadowMode = DirectionalLight3D.ShadowMode.Parallel4Splits, DirectionalShadowMaxDistance = 900,
            DirectionalShadowBlendSplits = true, LightAngularDistance = 0.5f, ShadowBias = 0.05f, ShadowNormalBias = 1.2f,
        };
        _mond = new DirectionalLight3D { LightColor = new Color(0.62f, 0.72f, 1f), SkyMode = DirectionalLight3D.SkyModeEnum.LightAndSky, ShadowEnabled = false };
        AddChild(_sonne);
        AddChild(_mond);
        _luft = new ProceduralSkyMaterial { SunAngleMax = 6, SunCurve = 0.12f, UseDebanding = true };
        _umgebung = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Sky,
            Sky = new Sky { SkyMaterial = _luft, ProcessMode = Sky.ProcessModeEnum.Incremental, RadianceSize = Sky.RadianceSizeEnum.Size128 },
            AmbientLightSource = Godot.Environment.AmbientSource.Sky,
            TonemapMode = Godot.Environment.ToneMapper.Agx,
            TonemapExposure = 1.15f,
            FogEnabled = true, FogMode = Godot.Environment.FogModeEnum.Exponential, FogDensity = 0.00016f, FogSkyAffect = 0, FogAerialPerspective = 0.6f,
            GlowEnabled = true, GlowIntensity = 0.5f, GlowStrength = 0.9f, GlowBloom = 0, GlowHdrThreshold = 2.2f, GlowBlendMode = Godot.Environment.GlowBlendModeEnum.Additive,
            SsaoEnabled = true, SsaoRadius = 1.5f, SsaoIntensity = 1.4f,
        };
        AddChild(new WorldEnvironment { Environment = _umgebung });
    }

    /// <summary>Aus der Höhe wird der Dunst dünner, sonst verschwindet die Karte.</summary>
    public void Sichtweite(float kameraAbstand) => _umgebung.FogDensity = 0.00016f / (1 + kameraAbstand / 700);

    /// <param name="stunde">Uhrzeit mit Nachkommastellen, 0 bis 24.</param>
    public void Stelle(int monat, double stunde, int breitengrad)
    {
        double breite = breitengrad * Math.PI / 180;
        double tagImJahr = (monat - 0.5) * 30.4;
        double neigung = -23.44 * Math.PI / 180 * Math.Cos(2 * Math.PI * (tagImJahr + 10) / 365);
        double winkel = (stunde - 12) * Math.PI / 12;
        // Richtung zur Sonne: x nach Osten, y nach oben, z nach Süden
        var zurSonne = new Vector3(
            (float)(-Math.Cos(neigung) * Math.Sin(winkel)),
            (float)(Math.Sin(breite) * Math.Sin(neigung) + Math.Cos(breite) * Math.Cos(neigung) * Math.Cos(winkel)),
            (float)(Math.Sin(breite) * Math.Cos(neigung) * Math.Cos(winkel) - Math.Cos(breite) * Math.Sin(neigung))).Normalized();
        float hoch = zurSonne.Y;
        Richte(_sonne, zurSonne);
        Richte(_mond, new Vector3(-zurSonne.X, Mathf.Max(0.45f, -hoch), -zurSonne.Z).Normalized());

        float tag = Mathf.SmoothStep(-0.16f, 0.16f, hoch);       // Helligkeit des Himmels
        float rot = 1 - Mathf.SmoothStep(0.02f, 0.42f, hoch);    // warmes Licht bei tiefer Sonne
        Dunkelheit = 1 - Mathf.SmoothStep(-0.12f, 0.06f, hoch);
        _sonne.LightEnergy = 1.75f * Mathf.SmoothStep(-0.02f, 0.12f, hoch);
        _sonne.Visible = hoch > -0.015f;
        _sonne.LightColor = new Color(1, 0.965f, 0.90f).Lerp(new Color(1, 0.56f, 0.28f), rot * 0.85f);
        _mond.LightEnergy = 0.34f * Dunkelheit;
        _mond.Visible = Dunkelheit > 0.01f;

        // Der Himmel selbst ist teuer und ändert sich langsam: einmal je Spielminute reicht
        int minute = monat * 1440 + (int)(stunde * 60);
        if (minute == _letzteMinute) return;
        _letzteMinute = minute;
        var nachtOben = new Color(0.016f, 0.024f, 0.050f);
        var nachtRand = new Color(0.045f, 0.060f, 0.095f);
        var daemmer = new Color(1.00f, 0.58f, 0.34f);
        float glut = Mathf.SmoothStep(-0.16f, 0.0f, hoch) * (1 - Mathf.SmoothStep(0.02f, 0.30f, hoch));
        var rand = nachtRand.Lerp(new Color(0.60f, 0.67f, 0.72f), tag).Lerp(daemmer, glut * 0.50f);
        _luft.SkyTopColor = nachtOben.Lerp(new Color(0.16f, 0.30f, 0.50f), tag);
        _luft.SkyHorizonColor = rand;
        _luft.SkyCurve = 0.13f;
        _luft.GroundHorizonColor = rand;
        _luft.GroundBottomColor = nachtOben.Lerp(new Color(0.10f, 0.13f, 0.14f), tag);
        _umgebung.TonemapExposure = 1.15f + 0.9f * glut + 0.6f * Dunkelheit; // wie ein Auge, das sich ans Dunkle gewöhnt
        _umgebung.FogLightColor = rand;
        _umgebung.FogLightEnergy = 1;
        _umgebung.AmbientLightEnergy = Mathf.Lerp(2.8f, 1.5f, tag) + glut * 0.9f; // nachts und in der Dämmerung etwas heller als in echt, sonst sieht man nichts
    }

    private static void Richte(Node3D licht, Vector3 zurQuelle) =>
        licht.Basis = Basis.LookingAt(-zurQuelle, Mathf.Abs(zurQuelle.Y) > 0.99f ? Vector3.Forward : Vector3.Up);
}
