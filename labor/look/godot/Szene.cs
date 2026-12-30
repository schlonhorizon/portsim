using System;
using System.Collections.Generic;
using Godot;

namespace Portsim.Look;

/// <summary>Die Ecke selbst: stellt alle Modelle auf und schaltet die Lampen.</summary>
public partial class Szene : Node3D
{
    private readonly List<(Light3D Licht, float Kraft)> _lampen = new();

    public MeshInstance3D Stelle(Mesh netz, Vector3 ort, float drehung = 0, uint ebene = 1)
    {
        var m = new MeshInstance3D { Mesh = netz, Position = ort, RotationDegrees = new Vector3(0, drehung, 0), Layers = ebene, GIMode = GeometryInstance3D.GIModeEnum.Static };
        AddChild(m);
        return m;
    }

    /// <summary>Stellt ein Modell in drei Detailstufen auf.</summary>
    public Node3D Stufen(Func<int, Werkstueck> bau, Vector3 ort, string name, float nah = 45, float mittel = 190, float drehung = 0, Node3D? an = null)
    {
        var knoten = new Node3D { Position = ort, RotationDegrees = new Vector3(0, drehung, 0), Name = name };
        (an ?? this).AddChild(knoten);
        var zahlen = new int[3];
        for (int k = 0; k < 3; k++)
        {
            var w = bau(k);
            zahlen[k] = w.Dreiecke;
            knoten.AddChild(new MeshInstance3D { Mesh = w.Netz(Stoffe.Lack, Stoffe.Glas, Stoffe.Gitter), VisibilityRangeBegin = k == 0 ? 0 : k == 1 ? nah : mittel, VisibilityRangeEnd = k == 0 ? nah : k == 1 ? mittel : 0, GIMode = GeometryInstance3D.GIModeEnum.Static });
        }
        GD.Print($"{name}: {string.Join(" / ", zahlen)} Dreiecke");
        return knoten;
    }

    public void Baue(Texture2D muster)
    {
        Stelle(new PlaneMesh { Size = new Vector2(1400, 420), Material = Stoffe.Boden }, new Vector3(0, 0, -210 - 1.4f));
        var wasser = Stelle(new PlaneMesh { Size = new Vector2(7000, 3500), Material = Stoffe.Wasser }, new Vector3(0, Mass.Wasser, 1750 - 0.7f), 0, Spiegel.NurDirekt);
        wasser.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
        wasser.GIMode = GeometryInstance3D.GIModeEnum.Disabled;
        Stelle(Kaimauer.Mauer(-81, 81, true).Netz(Stoffe.Kai), Vector3.Zero);
        Stelle(Kaimauer.Mauer(81, 81 + 480, false).Netz(Stoffe.Kai), Vector3.Zero);
        Stelle(Kaimauer.Mauer(-81 - 480, -81, false).Netz(Stoffe.Kai), Vector3.Zero);
        Stelle(Kaimauer.Ausstattung(-81, 81).Netz(Stoffe.Kai), Vector3.Zero);
        var fender = Kaimauer.Fender().Netz(Stoffe.Kai);
        foreach (float x in new[] { -60f, -20, 20, 60 }) Stelle(fender, new Vector3(x, 0, 0));
        Stufen(k => Zugmaschine.Baue(k), new Vector3(Mass.KranX - Zugmaschine.Lademitte, 0, Mass.SpurZ), "Zugmaschine");
        Stufen(k => Zugmaschine.Anhaenger(k), new Vector3(Mass.KranX - Zugmaschine.Lademitte, 0, Mass.SpurZ), "Anhänger");
        Kran = new Kran { Position = new Vector3(Mass.KranX, 0, (Mass.SchieneWasser + Mass.SchieneLand) / 2) };
        AddChild(Kran);
        Kran.Baue(this);
        _lager = new Containerlager();
        AddChild(_lager);
        Stapel.Fuelle(_lager);
        var umland = new Umland();
        AddChild(umland);
        umland.Baue(this, _lager);
        Kleinteile();
        Beleuchtung();
        _lager.Schliesse();
    }

    private Containerlager _lager = null!;

    public int Container => _lager.Anzahl;
    public Kran Kran { get; private set; } = null!;
    public void AuslegerUm() => Kran.Klappe();

    private void Kleinteile()
    {
        foreach (var o in Masten) Stufen(Zubehoer.Mast, o, "Lichtmast", 60, 200);
        var wand = Zubehoer.Leitwand().Netz(Stoffe.Lack);
        for (int i = 0; i < 5; i++) Stelle(wand, new Vector3(-6.2f, 0, -51.0f - i * 3.06f), 0.6f * (i % 3 - 1));
        for (int i = 0; i < 4; i++) Stelle(wand, new Vector3(69.5f + 0.05f * i, 0, -53.6f - i * 3.05f), 1);
        var kegel = Zubehoer.Leitkegel().Netz(Stoffe.Lack);
        foreach (var (x, z) in new[] { (55.0f, -23.0f), (55.2f, -26.1f), (55.1f, -29.0f), (58.2f, -29.6f), (61.0f, -29.2f), (61.2f, -25.9f), (60.9f, -22.6f), (-24.6f, -36.0f), (-37.9f, -36.1f) }) Stelle(kegel, new Vector3(x, 0, z), x * 37);
        // Ersatzgreifer und Geschirr auf der Sperrfläche
        var bock = new Werkstueck { Farbe = Farben.Rahmen, Schmutz = 0.7f };
        foreach (float x in new[] { -4.5f, 4.5f }) { bock.Quader(x - 0.12f, x + 0.12f, 0.55f, 0.75f, -1.1f, 1.1f, 0.01f); foreach (int s in new[] { -1, 1 }) bock.Traeger(new(x, 0.6f, s * 0.85f), new(x, 0, s * 1.05f), 0.16f, 0.16f, 0.01f); }
        Stelle(bock.Netz(Stoffe.Lack), new Vector3(61.2f, 0, -59.0f), 3);
        Stelle(Bruecke.Spreader(0).Netz(Stoffe.Lack), new Vector3(61.2f, 0.63f, -59.0f), 3);
        Stelle(Zubehoer.Geschirrkiste(new Color(0.20f, 0.33f, 0.45f)).Netz(Stoffe.Lack), new Vector3(57.3f, 0, -54.6f), 4);
        Stelle(Zubehoer.Geschirrkiste(new Color(0.62f, 0.42f, 0.12f)).Netz(Stoffe.Lack), new Vector3(60.4f, 0, -54.4f), -3);
        Stelle(Zubehoer.Trafohaus().Netz(Stoffe.Lack), new Vector3(-46.5f, 0, -52.5f));
        var orange = new Color(0.90f, 0.33f, 0.07f); var gelb = new Color(0.78f, 0.86f, 0.12f);
        Stelle(Zubehoer.Mensch(orange, 0.10f, 0.9f).Netz(Stoffe.Lack), new Vector3(-27.6f, 0, -11.4f), -20);
        Stelle(Zubehoer.Mensch(gelb).Netz(Stoffe.Lack), new Vector3(-29.8f, 0, -46.4f), -80);
        Stelle(Zubehoer.Mensch(orange, 0.2f, 0.15f).Netz(Stoffe.Lack), new Vector3(-29.0f, 0, -47.3f), 120);
    }

    private static readonly Vector3[] Masten = { new(51.4f, 0, -47.2f), new(-39.5f, 0, -47.6f) };

    private SpotLight3D Strahler(Vector3 ort, Vector3 nach, float reichweite, float winkel, Color farbe, float kraft, bool schatten, Node3D? an = null, float dunst = 0.6f)
    {
        var l = new SpotLight3D
        {
            SpotRange = reichweite, SpotAngle = winkel, SpotAttenuation = 1.0f, SpotAngleAttenuation = 0.7f, LightColor = farbe, ShadowEnabled = schatten, LightVolumetricFogEnergy = dunst, LightSize = 0.25f,
            ShadowBias = 0.04f, ShadowNormalBias = 1.2f, DistanceFadeEnabled = false, LightBakeMode = Light3D.BakeMode.Disabled,
        };
        l.LookAtFromPosition(ort, nach, Mathf.Abs((nach - ort).Normalized().Y) > 0.99f ? Vector3.Forward : Vector3.Up);
        Lampe(l, kraft, an);
        return l;
    }

    private void Beleuchtung()
    {
        // Masten: je drei breite Kegel
        foreach (var m in Masten)
            foreach (var (dx, dz) in new[] { (0f, 1f), (0.9f, -0.35f), (-0.9f, -0.35f) })
                Strahler(m + new Vector3(dx, Zubehoer.MastHoehe - 0.9f, dz), m + new Vector3(dx * 17, 0, dz * 17), 75, 62, Farben.LichtWarm, 80, dz > 0.5f);
        // Brücke: unter dem Portal, am Ausleger, an der Katze
        foreach (int s in new[] { -1, 1 })
            foreach (float z in new[] { -8f, 7f }) Strahler(new(s * 8.3f, 14.2f, z), new(s * 2.5f, 0, z * 0.9f), 32, 60, Farben.LichtKalt, 13, s < 0 && z > 0, Kran);
        foreach (float z in new[] { 10f, 30f }) Strahler(new(0, -2.3f, z), new(0, -40, z + 1), 62, 44, Farben.LichtKalt, 30, false, Kran.Ausleger);
        Strahler(new(0, -0.6f, 1.6f), new(0, -36, 0), 48, 26, Farben.LichtKalt, 34, true, Kran.Katze, 1.2f);
        Strahler(new(0, 40.6f, -Bruecke.HalbSpur - 3f), new(0, 62, 10), 60, 40, Farben.LichtWarm, 55, false, Kran);
        foreach (int s in new[] { -1, 1 }) Strahler(new(s * 7.5f, 17.2f, 10), new(s * 9.0f, 38, 15), 40, 38, Farben.LichtWarm, 16, false, Kran, 0.2f);
        foreach (var o in Umland.Masten) Lampe(new OmniLight3D { Position = o + Vector3.Up * 24, OmniRange = 62, OmniAttenuation = 0.8f, LightColor = Farben.LichtWarm, LightVolumetricFogEnergy = 0 }, 14);
        // Kabinenlicht
        Lampe(new OmniLight3D { Position = new Vector3(1.25f, -1.6f, -4.6f), OmniRange = 3.5f, LightColor = Farben.LichtWarm }, 1.2f, Kran.Katze);
        // Zugmaschine
        var zug = new Vector3(Mass.KranX - Zugmaschine.Lademitte, 0, Mass.SpurZ);
        foreach (int s in new[] { -1, 1 }) Strahler(zug + new Vector3(2.75f, 0.70f, s * 0.8f), zug + new Vector3(16, 0.05f, s * 1.3f), 34, 27, Farben.LichtKalt, 18, s > 0, dunst: 1.5f);
        foreach (int s in new[] { -1, 1 }) Lampe(new OmniLight3D { Position = zug + new Vector3(-12.95f, 0.85f, s * 0.92f), OmniRange = 4, LightColor = Farben.LichtRot }, 0.9f);
        _rundum = new OmniLight3D { Position = zug + new Vector3(1.30f, 3.45f, -0.55f), OmniRange = 11, LightColor = Farben.LichtGelb, OmniAttenuation = 1.4f };
        AddChild(_rundum);
        Lampe(new OmniLight3D { Position = new Vector3(-47.25f, 2.35f, -50.75f), OmniRange = 7, LightColor = Farben.LichtWarm }, 1.6f);
    }

    private OmniLight3D _rundum = null!;
    private float _dunkel;

    public override void _Process(double delta)
    {
        if (_rundum == null) return;
        float t = Time.GetTicksMsec() / 1000f;
        _rundum.LightEnergy = (0.25f + 2.2f * _dunkel) * Mathf.SmoothStep(0.80f, 0.95f, Mathf.Sin(t * 5.2f + 1.3f));
    }

    public void Lampe(Light3D licht, float kraft, Node3D? an = null)
    {
        (an ?? this).AddChild(licht);
        _lampen.Add((licht, kraft));
    }

    public void Lichter(float an, float dunkel)
    {
        _dunkel = dunkel;
        foreach (var (l, k) in _lampen) { l.LightEnergy = k * an; l.Visible = an > 0.01f; }
    }
}
