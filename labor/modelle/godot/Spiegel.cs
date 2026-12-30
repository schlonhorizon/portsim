using Godot;

namespace Portsim.Modelle;

/// <summary>Zweite Kamera unter der Wasserfläche. Ihr Bild ist das, was sich im Wasser spiegelt.</summary>
public partial class Spiegel : Node
{
    private SubViewport _feld = null!;
    private Camera3D _kamera = null!, _auge = null!;
    public Godot.Environment Umgebung { get; private set; } = null!;
    public float Anteil { get; set; } = 0.5f;
    /// <summary>Hält die Wellen an, für den Flackertest.</summary>
    public bool WellenStehen { get; set; }
    private double _zeit = 40;
    public bool An { get; set; } = true;

    /// <summary>Was sich nicht spiegeln soll, liegt nur auf Ebene 2 (Wasser, Grund, Kleinkram).</summary>
    public const uint NurDirekt = 2;

    public void Baue(Camera3D auge, Godot.Environment luft)
    {
        _auge = auge;
        Umgebung = luft;
        _feld = new SubViewport { RenderTargetUpdateMode = SubViewport.UpdateMode.Always, UseHdr2D = true, Msaa3D = Haupt.Wert("probe") != null ? Viewport.Msaa.Disabled : Viewport.Msaa.Msaa4X, PositionalShadowAtlasSize = 0, UseOcclusionCulling = false, Size = new Vector2I(960, 540), MeshLodThreshold = 4 };
        _kamera = new Camera3D { Environment = luft, CullMask = 1 | Szene.MastEbene, Near = 0.3f, Far = 4000 };
        AddChild(_feld);
        _feld.AddChild(_kamera);
        _feld.World3D = auge.GetWorld3D();
        _kamera.MakeCurrent();
        Stoffe.Wasser.SetShaderParameter("spiegel", _feld.GetTexture());
        ProcessPriority = 100; // nach der Kamera
    }

    public override void _Process(double delta)
    {
        if (_feld == null) return;
        if (!WellenStehen) _zeit += delta;
        Stoffe.Wasser.SetShaderParameter("zeit", (float)(_zeit % 7200));
        var gross = GetViewport().GetVisibleRect().Size;
        if (GetWindow() is { } f) gross = f.Size;
        var soll = new Vector2I((int)(gross.X * Anteil), (int)(gross.Y * Anteil));
        if (_feld.Size != soll) _feld.Size = soll;
        _feld.RenderTargetUpdateMode = An ? SubViewport.UpdateMode.Always : SubViewport.UpdateMode.Disabled;
        var t = _auge.GlobalTransform;
        static Vector3 S(Vector3 v) => new(v.X, -v.Y, v.Z);
        var ort = t.Origin;
        ort.Y = 2 * Mass.Wasser - ort.Y;
        _kamera.Fov = _auge.Fov;
        _kamera.GlobalTransform = new Transform3D(new Basis(S(t.Basis.X), -S(t.Basis.Y), S(t.Basis.Z)), ort);
    }
}
