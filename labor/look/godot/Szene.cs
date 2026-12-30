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
    }

    public void AuslegerUm() { }

    public void Lampe(Light3D licht, float kraft, Node3D? an = null)
    {
        (an ?? this).AddChild(licht);
        _lampen.Add((licht, kraft));
    }

    public void Lichter(float dunkel)
    {
        float an = Mathf.SmoothStep(0.25f, 0.6f, dunkel);
        foreach (var (l, k) in _lampen) { l.LightEnergy = k * an; l.Visible = an > 0.01f; }
    }
}
