using System;
using Godot;

namespace Portsim.Modelle;

/// <summary>Sonne, Mond, Himmel, Dunst und Belichtung. Alles folgt aus der Uhrzeit (Sonnenzeit, Mitte Mai, 53,5° Nord).</summary>
public partial class Himmel : Node3D
{
    private DirectionalLight3D _sonne = null!, _mond = null!, _streu = null!, _wasserseite = null!;
    private ShaderMaterial _bild = null!;
    private Godot.Environment _umgebung = null!;

    /// <summary>0 am Tag, 1 in der Nacht.</summary>
    public float Dunkelheit { get; private set; }
    /// <summary>0 Lampen aus, 1 an. Sie gehen schon kurz vor Sonnenuntergang an.</summary>
    public float Lampen { get; private set; }
    /// <summary>Wie hell der Himmel auf waagrechte Flächen scheint, für das Wasser.</summary>
    public Vector3 Himmelslicht { get; private set; }
    public Godot.Environment Umgebung => _umgebung;
    public DirectionalLight3D Sonne => _sonne;

    public void Baue(Texture2D muster)
    {
        _sonne = new DirectionalLight3D
        {
            ShadowEnabled = true, DirectionalShadowMode = DirectionalLight3D.ShadowMode.Parallel4Splits, DirectionalShadowMaxDistance = 320,
            DirectionalShadowSplit1 = 0.07f, DirectionalShadowSplit2 = 0.18f, DirectionalShadowSplit3 = 0.45f,
            DirectionalShadowBlendSplits = true, LightAngularDistance = 0f, LightVolumetricFogEnergy = 0.12f, ShadowBias = 0.10f, ShadowNormalBias = 2.5f, ShadowBlur = 1.2f,
        };
        _mond = new DirectionalLight3D { LightColor = new Color(0.60f, 0.72f, 1f), ShadowEnabled = false, SkyMode = DirectionalLight3D.SkyModeEnum.LightOnly };
        AddChild(_sonne);
        AddChild(_mond);
        // Nachts wirft der Dunst über dem Hafen etwas Licht zurück, sonst sind abgewandte Seiten schwarz
        _streu = new DirectionalLight3D { LightColor = new Color(1f, 0.84f, 0.68f), ShadowEnabled = false, LightCullMask = ~Spiegel.NurDirekt /* spiegelte sich sonst als goldene Bahn ohne Lampe */, LightSpecular = 0.1f, LightVolumetricFogEnergy = 0, SkyMode = DirectionalLight3D.SkyModeEnum.LightOnly };
        AddChild(_streu); Richte(_streu, new Vector3(-0.40f, 0.42f, -0.80f).Normalized());
        // Vom anderen Ufer und vom Wasser kommt auch etwas zurück, sonst ist jede Bordwand schwarz. Das Wasser selbst bekommt davon nichts ab
        _wasserseite = new DirectionalLight3D { LightColor = new Color(0.72f, 0.80f, 1f), ShadowEnabled = false, LightSpecular = 0.1f, LightVolumetricFogEnergy = 0, SkyMode = DirectionalLight3D.SkyModeEnum.LightOnly, LightCullMask = ~Spiegel.NurDirekt };
        AddChild(_wasserseite); Richte(_wasserseite, new Vector3(-0.62f, 0.16f, 0.77f).Normalized());
        _bild = new ShaderMaterial { Shader = GD.Load<Shader>("res://shader/himmel.gdshader") };
        _bild.SetShaderParameter("muster", muster);
        _umgebung = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Sky,
            Sky = new Sky { SkyMaterial = _bild, ProcessMode = Sky.ProcessModeEnum.Incremental, RadianceSize = Sky.RadianceSizeEnum.Size256 },
            AmbientLightSource = Godot.Environment.AmbientSource.Sky,
            ReflectedLightSource = Godot.Environment.ReflectionSource.Sky,
            TonemapMode = Godot.Environment.ToneMapper.Agx,
            FogEnabled = true, FogMode = Godot.Environment.FogModeEnum.Exponential, FogDensity = 0.0006f, FogAerialPerspective = 0.7f, FogSkyAffect = 0, FogSunScatter = 0.12f,
            GlowEnabled = true, GlowIntensity = 0.55f, GlowStrength = 1.0f, GlowBloom = 0.0f, GlowHdrThreshold = 1.6f, GlowBlendMode = Godot.Environment.GlowBlendModeEnum.Softlight,
            SsaoEnabled = true, SsaoRadius = 1.6f, SsaoIntensity = 1.6f, SsaoPower = 1.5f, SsaoLightAffect = 0.08f,
            SsrEnabled = true, SsrMaxSteps = 48, SsrFadeIn = 0.1f, SsrFadeOut = 2, SsrDepthTolerance = 0.4f,
            SdfgiEnabled = true, SdfgiCascades = 4, SdfgiMinCellSize = 0.35f, SdfgiUseOcclusion = true, SdfgiReadSkyLight = true, SdfgiBounceFeedback = 0.4f, SdfgiEnergy = 1.75f,
            VolumetricFogEnabled = false, VolumetricFogDensity = 0.0016f, VolumetricFogAlbedo = new Color(0.9f, 0.93f, 1f), VolumetricFogLength = 160, VolumetricFogDetailSpread = 1.6f, VolumetricFogAmbientInject = 0, VolumetricFogGIInject = 0, VolumetricFogSkyAffect = 0, VolumetricFogAnisotropy = 0.35f, VolumetricFogTemporalReprojectionEnabled = true,
            AdjustmentEnabled = true, AdjustmentContrast = 1.11f, AdjustmentSaturation = 1.18f,
        };
        AddChild(new WorldEnvironment { Environment = _umgebung });
    }

    /// <summary>Indirektes Licht (SDFGI). Teuer, und ältere Apple-Grafik kann es gar nicht.</summary>
    public bool Indirekt { get => _umgebung.SdfgiEnabled; set => _umgebung.SdfgiEnabled = value; }

    /// <summary>Dieselbe Luft ohne teure Effekte, für die Spiegelkamera. Ohne Tonwertkurve, die kommt erst im fertigen Bild.</summary>
    public Godot.Environment FuerSpiegel() => new()
    {
        BackgroundMode = Godot.Environment.BGMode.Sky, Sky = _umgebung.Sky,
        AmbientLightSource = Godot.Environment.AmbientSource.Sky, ReflectedLightSource = Godot.Environment.ReflectionSource.Sky,
        TonemapMode = Godot.Environment.ToneMapper.Linear,
        FogEnabled = true, FogMode = Godot.Environment.FogModeEnum.Exponential, FogDensity = 0.0006f, FogAerialPerspective = 0.7f, FogSkyAffect = 0,
    };

    public void Stelle(double stunde, Godot.Environment? spiegel)
    {
        const double breite = 53.5 * Math.PI / 180, neigung = 19 * Math.PI / 180;
        double winkel = (stunde - 12) * Math.PI / 12;
        var zurSonne = new Vector3(
            (float)(-Math.Cos(neigung) * Math.Sin(winkel)),
            (float)(Math.Sin(breite) * Math.Sin(neigung) + Math.Cos(breite) * Math.Cos(neigung) * Math.Cos(winkel)),
            (float)(Math.Sin(breite) * Math.Cos(neigung) * Math.Cos(winkel) - Math.Cos(breite) * Math.Sin(neigung))).Normalized();
        float hoch = zurSonne.Y;
        Richte(_sonne, hoch > -0.05f ? zurSonne : new Vector3(zurSonne.X, 0.02f, zurSonne.Z).Normalized());
        Richte(_mond, new Vector3(0.35f, 0.62f, 0.70f).Normalized());

        float tag = Mathf.SmoothStep(-0.14f, 0.20f, hoch);
        float warm = 1 - Mathf.SmoothStep(0.03f, 0.45f, hoch);
        float glut = Mathf.SmoothStep(-0.20f, 0.0f, hoch) * (1 - Mathf.SmoothStep(0.05f, 0.35f, hoch));
        Dunkelheit = 1 - Mathf.SmoothStep(-0.14f, 0.05f, hoch);

        Lampen = 1 - Mathf.SmoothStep(0.03f, 0.10f, hoch);

        _sonne.LightEnergy = 2.8f * Mathf.SmoothStep(-0.02f, 0.22f, hoch);
        _sonne.Visible = hoch > -0.015f;
        _sonne.LightColor = new Color(1, 0.955f, 0.885f).Lerp(new Color(1, 0.50f, 0.22f), warm * 0.85f);
        _mond.LightEnergy = 0.13f * Dunkelheit;
        _mond.Visible = Dunkelheit > 0.01f;
        _streu.LightEnergy = 0.24f * Dunkelheit;
        _streu.Visible = _wasserseite.Visible = Dunkelheit > 0.01f;
        _wasserseite.LightEnergy = 0.28f * Dunkelheit;

        var zenit = new Color(0.052f, 0.076f, 0.150f).Lerp(new Color(0.200f, 0.400f, 0.680f), tag);
        var rand = new Color(0.100f, 0.112f, 0.150f).Lerp(new Color(0.700f, 0.800f, 0.885f), tag);
        var rot = new Color(0.98f, 0.60f, 0.36f);
        float kraft = _sonne.LightEnergy / 2.8f;
        var licht = new Vector3(_sonne.LightColor.R, _sonne.LightColor.G * _sonne.LightColor.G, _sonne.LightColor.B * _sonne.LightColor.B) * Mathf.Max(kraft, 0.35f * glut) * 1.25f;
        var schatten = new Vector3(0.30f, 0.345f, 0.41f) * Mathf.Lerp(0.035f, 1, tag) + new Vector3(0.085f, 0.060f, 0.075f) * glut;
        _bild.SetShaderParameter("sonne", zurSonne);
        _bild.SetShaderParameter("zenit", zenit);
        _bild.SetShaderParameter("rand", rand);
        _bild.SetShaderParameter("abendrot", rot);
        _bild.SetShaderParameter("sonnenlicht", licht);
        _bild.SetShaderParameter("wolkenschatten", schatten);
        _bild.SetShaderParameter("glut", glut);
        _bild.SetShaderParameter("nacht", Dunkelheit);
        _bild.SetShaderParameter("bedeckung", 0.50f);

        _umgebung.TonemapExposure = 0.98f + 0.66f * glut + 0.75f * Dunkelheit;
        _umgebung.AmbientLightEnergy = 1;
        _umgebung.SdfgiEnergy = Mathf.Lerp(1.7f, 2.4f, tag); // hellt Schatten auf, nachts das Streulicht über dem Hafen
        _umgebung.VolumetricFogEnabled = Lampen > 0.3f;
        var nebel = rand.Lerp(rot, glut * 0.25f);
        foreach (var u in new[] { _umgebung, spiegel })
        {
            if (u == null) continue;
            u.FogLightColor = nebel;
            u.FogLightEnergy = Mathf.Lerp(0.25f, 0.8f, tag);
        }
        var l = rand.SrgbToLinear().Lerp(zenit.SrgbToLinear(), 0.4f);
        Himmelslicht = new Vector3(l.R, l.G, l.B) * 2.2f + licht * 0.5f * Mathf.Max(0, hoch);
        RenderingServer.GlobalShaderParameterSet("nacht", Lampen * Mathf.Lerp(0.62f, 1, Dunkelheit));
    }

    private static void Richte(Node3D licht, Vector3 zurQuelle) =>
        licht.Basis = Basis.LookingAt(-zurQuelle, Mathf.Abs(zurQuelle.Y) > 0.99f ? Vector3.Forward : Vector3.Up);
}
