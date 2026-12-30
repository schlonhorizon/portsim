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
        _lager.Schliesse();
    }

    private Containerlager _lager = null!;

    public Kran Kran { get; private set; } = null!;
    public void AuslegerUm() => Kran.Klappe();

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
