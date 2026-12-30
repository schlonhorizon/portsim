using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

/// <summary>Größenklassen und Dreiecksgrenzen nach docs/MODELLE.md. Mensch und Container stehen dort nicht, ihre Werte sind ein Vorschlag.</summary>
public enum Klasse { Fahrzeug, Geraet, Klein, Gross, Mensch }

/// <summary>Ein Bauteil mit eigenem Drehpunkt. „ort“ ist der Drehpunkt im Elternteil, die Geometrie ist um ihn herum gebaut.</summary>
public sealed record Teil(string Name, string? Eltern, Vector3 Ort, Func<int, Werkstueck>? Bau);

/// <summary>
/// Beschreibung eines Modells: Bauteile, Drehpunkte, Pflichtpunkte und Grundfarben. Daraus entstehen das Bild in Godot, die GLB-Dateien und die Prüfwerte.
/// </summary>
public sealed class Modell
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required Klasse Klasse { get; init; }
    /// <summary>Dreht die Achsen des Baus so, dass vorn in der GLB-Datei bei −X liegt.</summary>
    public Basis Vorn { get; init; } = Basis.Identity;
    public Color[] Farben { get; init; } = { Modelle.Farben.KranRot, Modelle.Farben.KranGrau, Modelle.Farben.Weiss };
    /// <summary>Bis zu diesen Entfernungen gelten Stufe 0 und 1.</summary>
    public (float Nah, float Mittel) Grenzen { get; init; } = (45, 190);
    /// <summary>Kleinste Teile in Metern, die Stufe 1 und Stufe 2 noch zeigen. Ohne Angabe baut jede Stufe genau das, was der Plan sagt.</summary>
    public (float Mitte, float Fern)? Kleinst { get; init; }
    /// <summary>Kranlack: Blechstöße, Beulen, Rost und Ausbleichen nach dem Regler „Geräte neu–alt“.</summary>
    public bool Kranlack { get; init; }
    /// <summary>Falsch, wenn Farbe 2 Warnfarbe ist und nicht zum Terminal gehört.</summary>
    public bool Zweitfarbe { get; init; } = true;
    /// <summary>Eigene, engere Grenze der nahen Stufe. 0 heißt: die der Klasse.</summary>
    public int Nahgrenze { get; init; }
    public List<Teil> Teile { get; } = new();
    public List<(string Name, string Eltern, Vector3 Ort)> Punkte { get; } = new();

    private readonly Dictionary<(string, int), Werkstueck> _stuecke = new();
    private readonly Dictionary<(string, int), (Mesh Netz, Mesh? Schrift)> _netze = new();

    public static readonly Basis PlusXVorn = new(Vector3.Up, Mathf.Pi);          // gebaut mit vorn = +x
    public static readonly Basis PlusZVorn = new(Vector3.Up, -Mathf.Pi / 2);     // gebaut mit vorn = +z

    public Modell Mit(string name, string? eltern, Vector3 ort, Func<int, Werkstueck>? bau) { Teile.Add(new(name, eltern, ort, bau)); return this; }
    public Modell Punkt(string name, string eltern, Vector3 ort) { Punkte.Add((name, eltern, ort)); return this; }

    public Werkstueck? Stueck(Teil t, int stufe)
    {
        if (t.Bau == null) return null;
        if (!_stuecke.TryGetValue((t.Name, stufe), out var w)) 
        {
            if (stufe > 0 && Kleinst is { } k) Werkstueck.Grob = stufe == 1 ? (k.Mitte, 6) : (k.Fern, 4);
            try { _stuecke[(t.Name, stufe)] = w = t.Bau(stufe); } finally { Werkstueck.Grob = null; }
        }
        return w;
    }

    public (Mesh Netz, Mesh? Schrift) Netz(Teil t, int stufe)
    {
        if (_netze.TryGetValue((t.Name, stufe), out var n)) return n;
        var w = Stueck(t, stufe)!;
        return _netze[(t.Name, stufe)] = (w.Netz(Kranlack ? Stoffe.Kran : Stoffe.Lack, Stoffe.Glas, Stoffe.Gitter), w.Hat(Blatt.Schrift) ? w.Schriftnetz(Kranlack ? Stoffe.Kran : Stoffe.Lack) : null);
    }

    public int Dreiecke(int stufe) => Teile.Sum(t => Stueck(t, stufe)?.Dreiecke ?? 0);

    public static (int, int, int) Grenze(Klasse k) => k switch
    {
        Klasse.Fahrzeug => (15000, 3000, 500), Klasse.Geraet => (80000, 8000, 1000), Klasse.Klein => (30000, 6000, 800), Klasse.Gross => (80000, 15000, 2000), _ => (10000, 2200, 300),
    };

    public Vector3 Weltort(string teil)
    {
        var t = Teile.First(x => x.Name == teil);
        return t.Ort + (t.Eltern == null ? Vector3.Zero : Weltort(t.Eltern));
    }

    /// <summary>Äußere Maße in Ruhe, in den Achsen des Baus.</summary>
    public Aabb Umriss(int stufe)
    {
        var a = Vector3.One * float.MaxValue; var b = -a;
        foreach (var t in Teile)
        {
            var o = Weltort(t.Name);
            if (Stueck(t, stufe) is not { } w) continue;
            foreach (Blatt bl in Enum.GetValues<Blatt>()) foreach (int e in w.Daten(bl).Ecken) { var p = w.Daten(bl).Punkte[e] + o; a = a.Min(p); b = b.Max(p); }
        }
        return new Aabb(a, b - a);
    }
}

/// <summary>Ein aufgestelltes Modell. Bauteile sind einzeln drehbar, Farben je Exemplar.</summary>
public partial class Exemplar : Node3D
{
    public Modell Modell { get; private set; } = null!;
    public Dictionary<string, Node3D> Teile { get; } = new();
    private readonly List<GeometryInstance3D> _flaechen = new();
    private readonly List<GeometryInstance3D> _schriften = new();

    public static Exemplar Stelle(Modell m, Node3D an, Vector3 ort, float drehung = 0, Color? farbe1 = null, Color? farbe2 = null, Color? farbe3 = null, bool still = true)
    {
        var e = new Exemplar { Modell = m, Position = ort, RotationDegrees = new Vector3(0, drehung, 0), Name = m.Id };
        foreach (var t in m.Teile)
        {
            var k = new Node3D { Name = t.Name, Position = t.Ort };
            (t.Eltern == null ? e : e.Teile[t.Eltern]).AddChild(k);
            e.Teile[t.Name] = k;
            if (t.Bau == null) continue;
            for (int s = 0; s < 3; s++)
            {
                var (netz, schrift) = m.Netz(t, s);
                foreach (var (n, liste) in new[] { (netz, e._flaechen), (schrift!, e._schriften) })
                {
                    if (n == null || n.GetSurfaceCount() == 0) continue;
                    var g = new MeshInstance3D
                    {
                        Mesh = n, VisibilityRangeBegin = s == 0 ? 0 : s == 1 ? m.Grenzen.Nah : m.Grenzen.Mittel, VisibilityRangeEnd = s == 0 ? m.Grenzen.Nah : s == 1 ? m.Grenzen.Mittel : 0,
                        GIMode = still ? GeometryInstance3D.GIModeEnum.Static : GeometryInstance3D.GIModeEnum.Disabled,
                    };
                    // Bei Kränen und Schiffen wirft bis zur mittleren Grenze die ferne Stufe den Schatten. Geländer und Seile wären sonst Punktlinien auf dem Boden
                    bool grob = m.Klasse is Klasse.Geraet or Klasse.Klein or Klasse.Gross;
                    if (liste == e._schriften || t.Name.EndsWith("seile") || grob && s < 2) g.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
                    else if (grob)
                    {
                        // Was am Seil pendelt, würde sonst jede Lampe zwingen, ihren Schatten in jedem Bild neu zu rechnen. Sein Schatten folgt deshalb in kleinen Schritten
                        bool pendelt = t.Name == "greifrahmen";
                        var schatten = new MeshInstance3D { Mesh = n, VisibilityRangeEnd = pendelt ? 0 : m.Grenzen.Mittel, CastShadow = GeometryInstance3D.ShadowCastingSetting.ShadowsOnly, GIMode = GeometryInstance3D.GIModeEnum.Disabled, TopLevel = pendelt };
                        if (pendelt) { g.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off; e._pendel.Add((schatten, k)); }
                        k.AddChild(schatten);
                    }
                    k.AddChild(g);
                    liste.Add(g);
                }
            }
        }
        e.Faerbe(farbe1 ?? m.Farben[0], farbe2 ?? m.Farben[1], farbe3 ?? m.Farben[2]);
        e.Eigen = e.Farben;
        an.AddChild(e);
        return e;
    }

    private readonly List<(MeshInstance3D Schatten, Node3D Teil)> _pendel = new();
    /// <summary>Setzt den Schatten pendelnder Teile nach, sobald sie sich um mehr als eine Handbreit bewegt haben.</summary>
    public void SchattenNach()
    {
        foreach (var (s, t) in _pendel) if (t.IsInsideTree() && s.GlobalPosition.DistanceSquaredTo(t.GlobalPosition) > 0.015f) s.GlobalTransform = t.GlobalTransform;
    }

    public Color[] Farben { get; private set; } = Array.Empty<Color>();
    /// <summary>Die Farben beim Aufstellen.</summary>
    public Color[] Eigen { get; private set; } = Array.Empty<Color>();

    public void Faerbe(Color a, Color b, Color c)
    {
        Farben = new[] { a, b, c };
        foreach (var g in _flaechen.Concat(_schriften))
            for (int i = 0; i < 3; i++) g.SetInstanceShaderParameter($"farbe{i + 1}", new Vector3(Farben[i].R, Farben[i].G, Farben[i].B));
    }

    public bool Schrift { set { foreach (var g in _schriften) g.Visible = value; } }

    public Vector3 Punkt(string name) { var (_, eltern, ort) = Modell.Punkte.First(p => p.Name == name); return Teile[eltern].GlobalTransform * ort; }
}
