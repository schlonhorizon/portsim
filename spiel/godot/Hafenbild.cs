using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Portsim.Simulation;
using Container = Portsim.Simulation.Container;

namespace Portsim.Bild;

/// <summary>Zeichnet alles, was sich im Hafen bewegt. Mischt dafür zwischen der Haltung vor und nach dem letzten Takt.</summary>
public partial class Hafenbild : Node3D
{
    private const int Hoechstens = 1024; // Container, die gleichzeitig gezeichnet werden

    private static readonly Color[] Containerfarben =
    [
        new(0.16f, 0.33f, 0.52f), new(0.55f, 0.21f, 0.14f), new(0.60f, 0.61f, 0.59f), new(0.14f, 0.38f, 0.30f),
        new(0.78f, 0.76f, 0.70f), new(0.76f, 0.41f, 0.12f), new(0.13f, 0.20f, 0.32f), new(0.40f, 0.26f, 0.19f),
    ];
    private static readonly Color[] Lkwfarben = [new(0.82f, 0.82f, 0.79f), new(0.20f, 0.34f, 0.52f), new(0.62f, 0.16f, 0.12f), new(0.24f, 0.42f, 0.34f), new(0.72f, 0.56f, 0.20f)];
    private static readonly Color[] Rumpffarben = [new(0.13f, 0.24f, 0.38f), new(0.18f, 0.34f, 0.30f), new(0.42f, 0.18f, 0.14f)];

    private sealed record Wagen(Node3D Kopf, Node3D Anhaenger, SpotLight3D Licht);
    private sealed record Kranbild(Node3D Oben, Node3D Arm, Node3D Rahmen, MeshInstance3D[] Seile, Node3D Leinen);
    private sealed record Geraet(Node3D Wagen, Node3D Aussen, Node3D Innen, Node3D Rahmen, SpotLight3D Licht);

    private readonly Dictionary<int, Wagen> _wagen = new();
    private readonly Dictionary<int, Node3D> _schiffe = new();
    private readonly List<Geraet> _stapler = new();
    private readonly List<(Light3D Licht, float Staerke)> _lampen = new();
    private readonly MultiMesh _container = new() { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseColors = true, UseCustomData = true };
    private Haltung _vorher = new(), _jetzt = new();
    private Hafenbau? _bau;
    private readonly List<Kranbild> _krane = new();
    private Node3D _pfeil = null!;
    private readonly ShaderMaterial _lack = Hafenbau.Stoff("lack"), _leuchte = Hafenbau.Stoff("leuchte");
    private ArrayMesh _zugKopf = null!, _zugHinten = null!, _lkwHinten = null!, _schiffsnetz = null!;
    private ArrayMesh[] _lkwKopf = [], _rumpf = [];
    private Welt _welt = null!;
    private float _anteil, _nacht;

    public (Sache Art, int Id) Gewaehlt { get; set; }

    public void Baue(Welt welt)
    {
        _welt = welt;
        var h = welt.Hafen!;
        _bau = new Hafenbau(welt.Karte, h.Plan, _leuchte);
        AddChild(_bau);

        _container.Mesh = new BoxMesh { Size = new Vector3(Container.Laenge, Container.Hoehe, Container.Breite) / 1000f, Material = Hafenbau.Stoff("container") };
        _container.InstanceCount = Hoechstens;
        _container.VisibleInstanceCount = 0;
        _container.CustomAabb = new Aabb(new Vector3(-6000, -20, -6000), new Vector3(12000, 80, 12000));
        AddChild(new MultiMeshInstance3D { Multimesh = _container });

        _zugKopf = Netz(Modelle.Zugmaschine);
        _zugHinten = Netz(b => Modelle.Fahrgestell(b, Haltung.Ladung(h, Hafenplan.Zugmaschine), Haltung.Masse(Hafenplan.Zugmaschine).Achse, 2, new Color(0.80f, 0.60f, 0.14f)));
        _lkwHinten = Netz(b => Modelle.Fahrgestell(b, Haltung.Ladung(h, Hafenplan.Lkw), Haltung.Masse(Hafenplan.Lkw).Achse, 3, new Color(0.24f, 0.25f, 0.27f)));
        _lkwKopf = Lkwfarben.Select(f => Netz(b => Modelle.LkwKopf(b, f))).ToArray();
        _rumpf = Rumpffarben.Select(f => Netz(b => Modelle.Schiff(b, h.Plan.SchiffLaenge / 1000f, h.Plan.SchiffBreite / 1000f, f))).ToArray();
        _schiffsnetz = Netz(Modelle.Greifrahmen);

        ArrayMesh kranUnten = Netz(Modelle.KranUnten), kranOben = Netz(Modelle.KranOben), kranArm = Netz(Modelle.KranAuslegerNetz);
        foreach (var platz in h.Plan.Krane) _krane.Add(BaueKran(welt, h, platz, kranUnten, kranOben, kranArm));

        foreach (var _ in h.Stapler)
        {
            var wagen = Teil(Netz(Modelle.Stapler));
            AddChild(wagen);
            Node3D aussen = Teil(Netz(b => Modelle.StaplerArm(b, false))), innen = Teil(Netz(b => Modelle.StaplerArm(b, true))), rahmen = Teil(_schiffsnetz);
            foreach (var t in new[] { aussen, innen, rahmen }) wagen.AddChild(t);
            _stapler.Add(new Geraet(wagen, aussen, innen, rahmen, Lampe(wagen, new Vector3(0, 4.2f, -0.6f), -24, 40, 42, 9)));
        }

        // Zeiger über dem Angeklickten
        var pfeil = new Bauer();
        pfeil.Walze(Vector3.Zero, new Vector3(0, 1.5f, 0), 0f, 0.62f, new Color(0.95f, 0.72f, 0.24f), 4);
        AddChild(_pfeil = new MeshInstance3D
        {
            Mesh = pfeil.Netz(new StandardMaterial3D { VertexColorUseAsAlbedo = true, VertexColorIsSrgb = true, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, NoDepthTest = true }),
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Visible = false,
        });
        Springe(welt);
    }

    private Kranbild BaueKran(Welt welt, Hafen h, Kranplatz p, Mesh unten, Mesh oben, Mesh arm)
    {
        var fuss = new Node3D { Position = Haltung.Aussen(welt.Karte, p.Ort.X, p.Ort.Y) with { Y = Hafen.Kaihoehe / 1000f + 0.02f } };
        AddChild(fuss);
        fuss.AddChild(Teil(unten));
        Node3D o = Teil(oben), a = Teil(arm), rahmen = Teil(_schiffsnetz);
        fuss.AddChild(o);
        o.AddChild(a);
        a.Position = new Vector3(0, Modelle.KranDrehpunkt, 0);
        AddChild(rahmen);
        var seile = Enumerable.Range(0, 3).Select(i => new MeshInstance3D { Mesh = new BoxMesh { Size = new Vector3(0.07f, 0.07f, 1) }, MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color(0.05f, 0.05f, 0.05f), Roughness = 0.8f } }).ToArray();
        foreach (var s in seile) AddChild(s);
        // Ein Strahler am Turm auf die Übergabe, einer am Ausleger auf das Schiff
        Lampe(o, new Vector3(0, 18.2f, -1.4f), -52, 70, 34, 22);

        // Vier Leinen vom Schiff zu den Pollern
        var l = new Bauer();
        float halb = h.Plan.SchiffLaenge / 2000f, seite = h.Plan.SchiffBreite / 2000f;
        Vector3 platz = welt.Karte.Ort(p.Liegeplatz.X, p.Liegeplatz.Y, 0), kai = welt.Karte.Ort(h.Plan.KaiVon.X, h.Plan.KaiVon.Y + 1400, Hafen.Kaihoehe / 1000f + 0.5f);
        foreach (var (von, poller, hoch) in new[] { (halb - 7, 4.5f, 5.0f), (halb - 9, -13f, 4.6f), (-halb + 3, -4f, 3.2f), (-halb + 5, 14f, 3.2f) })
        {
            float ziel = kai.X + 7.5f + Mathf.Round((platz.X + von + poller - kai.X - 7.5f) / 15) * 15;
            l.Strebe(new Vector3(platz.X + von, hoch, platz.Z - seite * (von > 0 ? 0.55f : 0.8f)), new Vector3(ziel, kai.Y, kai.Z), 0.08f, new Color(0.72f, 0.69f, 0.58f));
        }
        var leinen = Teil(l.Netz(_lack));
        AddChild(leinen);
        return new Kranbild(o, a, rahmen, seile, leinen);
    }

    private ArrayMesh Netz(Action<Bauer> bau)
    {
        var b = new Bauer();
        bau(b);
        return b.Netz(_lack, _leuchte);
    }

    private static MeshInstance3D Teil(Mesh m) => new() { Mesh = m };

    private SpotLight3D Lampe(Node3D an, Vector3 ort, float neigung, float weite, float winkel, float staerke)
    {
        var l = new SpotLight3D
        {
            Position = ort, RotationDegrees = new Vector3(neigung, 0, 0), SpotRange = weite, SpotAngle = winkel, SpotAttenuation = 0.9f, LightColor = new Color(1f, 0.94f, 0.82f), LightEnergy = 0, Visible = false,
            DistanceFadeEnabled = true, DistanceFadeBegin = 600, DistanceFadeLength = 200,
        };
        an.AddChild(l);
        _lampen.Add((l, staerke));
        return l;
    }

    /// <summary>Vor jedem Takt: Was eben noch neu war, ist jetzt der Ausgangspunkt.</summary>
    public void VorTakt() => _vorher.Erfasse(_welt);

    /// <summary>Nach Laden, Neubeginn oder Vorspulen gibt es nichts, wovon aus man mischen könnte.</summary>
    public void Springe(Welt welt)
    {
        _welt = welt;
        _vorher.Erfasse(welt);
        _jetzt.Erfasse(welt);
    }

    /// <param name="gerechnet">Seit dem letzten Bild lief mindestens ein Takt.</param>
    public void Zeige(bool gerechnet, float anteil, float dunkelheit, Vector3 kamera, float delta)
    {
        if (gerechnet) _jetzt.Erfasse(_welt);
        _anteil = anteil;
        var h = _welt.Hafen!;
        if (Mathf.Abs(dunkelheit - _nacht) > 0.002f)
        {
            _nacht = dunkelheit;
            _leuchte.SetShaderParameter("nacht", Mathf.SmoothStep(0.15f, 0.7f, _nacht));
        }
        foreach (var (l, staerke) in _lampen)
        {
            l.Visible = _nacht > 0.2f;
            l.LightEnergy = staerke * Mathf.SmoothStep(0.15f, 0.7f, _nacht);
        }
        ZeigeContainer(h);
        ZeigeFahrzeuge(h);
        ZeigeSchiffe(h);
        for (int i = 0; i < _krane.Count; i++) ZeigeKran(h, i);
        for (int i = 0; i < _stapler.Count; i++) ZeigeStapler(i);
        int torSpur = h.Plan.TorSpur, halt = h.Plan.TorHalt;
        bool auf = h.Verkehr.Fahrzeuge.Any(f => f.Tempo > 0 && (f.Spuren[0] == torSpur && f.Stelle > halt + 50 && f.Stelle < halt + 19_000));
        _bau!.Zeige(_nacht, auf, delta);
        ZeigePfeil(kamera);
    }

    private Stand Mische(Dictionary<int, Stand> a, int id, Stand b) => a.TryGetValue(id, out var v) ? v.Mische(b, _anteil) : b;

    private void ZeigeContainer(Hafen h)
    {
        int n = 0;
        foreach (var c in h.Container)
        {
            if (n >= Hoechstens) break;
            _container.SetInstanceTransform(n, Mische(_vorher.Kisten, c.Id, _jetzt.Kisten[c.Id]).Lage);
            _container.SetInstanceColor(n, Containerfarben[c.Farbe % Containerfarben.Length]);
            _container.SetInstanceCustomData(n, new Color((c.Id * 37 % 101) / 100f, 0, 0, 0));
            n++;
        }
        _container.VisibleInstanceCount = n;
    }

    private void ZeigeFahrzeuge(Hafen h)
    {
        foreach (int id in _wagen.Keys.Where(i => !_jetzt.Fahrzeuge.ContainsKey(i)).ToArray())
        {
            _lampen.RemoveAll(l => l.Licht == _wagen[id].Licht);
            _wagen[id].Kopf.QueueFree();
            _wagen[id].Anhaenger.QueueFree();
            _wagen.Remove(id);
        }
        foreach (var f in h.Verkehr.Fahrzeuge)
        {
            if (!_wagen.TryGetValue(f.Id, out var w))
            {
                bool zug = f.Art == Hafenplan.Zugmaschine;
                var kopf = Teil(zug ? _zugKopf : _lkwKopf[f.Id % _lkwKopf.Length]);
                var hinten = Teil(zug ? _zugHinten : _lkwHinten);
                AddChild(kopf);
                AddChild(hinten);
                _wagen[f.Id] = w = new Wagen(kopf, hinten, Lampe(kopf, new Vector3(0, 1.1f, -1.5f), -7, 48, 32, 6));
            }
            var b = _jetzt.Fahrzeuge[f.Id];
            var a = _vorher.Fahrzeuge.TryGetValue(f.Id, out var v) ? v : b;
            w.Kopf.Transform = a.Kopf.Mische(b.Kopf, _anteil).Lage;
            w.Anhaenger.Transform = a.Anhaenger.Mische(b.Anhaenger, _anteil).Lage;
        }
    }

    private void ZeigeSchiffe(Hafen h)
    {
        foreach (int id in _schiffe.Keys.Where(i => !_jetzt.Schiffe.ContainsKey(i)).ToArray())
        {
            _lampen.RemoveAll(l => l.Licht.GetParent() == _schiffe[id]);
            _schiffe[id].QueueFree();
            _schiffe.Remove(id);
        }
        foreach (var k in _krane) k.Leinen.Visible = false;
        foreach (var s in h.Schiffe)
        {
            if (!_schiffe.TryGetValue(s.Id, out var k))
            {
                AddChild(_schiffe[s.Id] = k = Teil(_rumpf[s.Name % _rumpf.Length]));
                // Der Strahler auf der Brücke beleuchtet das Deck
                Lampe(k, new Vector3(0, 15.5f, h.Plan.SchiffLaenge / 2000f - 17), -17, 85, 38, 9);
            }
            k.Transform = Mische(_vorher.Schiffe, s.Id, _jetzt.Schiffe[s.Id]).Lage;
            if (s.Phase is Schiffsphase.Loeschen || s.Phase == Schiffsphase.Festmachen && s.Ms > 120_000 || s.Phase == Schiffsphase.Losmachen && s.Ms < 120_000) _krane[s.Platz].Leinen.Visible = true;
        }
    }

    private void ZeigeKran(Hafen h, int nr)
    {
        var bild = _krane[nr];
        var (a, b) = (_vorher.Krane[nr], _jetzt.Krane[nr]);
        var k = (Winkel: Mathf.Lerp(a.Winkel, b.Winkel, _anteil), Aus: Mathf.Lerp(a.Aus, b.Aus, _anteil), Hoch: Mathf.Lerp(a.Hoch, b.Hoch, _anteil));
        bild.Oben.Rotation = new Vector3(0, k.Winkel - Mathf.Pi / 2, 0);
        float neigung = Mathf.Acos(Mathf.Clamp(k.Aus / Modelle.KranAusleger, 0, 0.999f));
        bild.Arm.Rotation = new Vector3(neigung, 0, 0);
        var last = Haltung.AmHaken(_welt.Karte, h.Plan.Krane[nr], k);
        var rahmen = last.Ort + Vector3.Up * (Container.Hoehe / 2000f);
        bild.Rahmen.Position = rahmen;
        var spitze = bild.Arm.GlobalTransform * new Vector3(0, -0.5f, -Modelle.KranAusleger);
        var turm = bild.Oben.GlobalTransform * new Vector3(0, 25.8f, 0.5f);
        Spanne(bild.Seile[0], spitze + Vector3.Right * 0.4f, rahmen + new Vector3(0.6f, 1.05f, 0));
        Spanne(bild.Seile[1], spitze + Vector3.Left * 0.4f, rahmen + new Vector3(-0.6f, 1.05f, 0));
        Spanne(bild.Seile[2], turm, bild.Arm.GlobalTransform * new Vector3(0, 0.6f, -Modelle.KranAusleger * 0.72f));
    }

    private static void Spanne(Node3D seil, Vector3 a, Vector3 b)
    {
        var l = b - a;
        float lang = Mathf.Max(0.01f, l.Length());
        seil.Transform = new Transform3D(Basis.LookingAt(l / lang, Mathf.Abs(l.Y / lang) > 0.95f ? Vector3.Right : Vector3.Up).ScaledLocal(new Vector3(1, 1, lang)), (a + b) / 2);
    }

    private void ZeigeStapler(int i)
    {
        var g = _stapler[i];
        var (a, b) = (_vorher.Stapler[i], _jetzt.Stapler[i]);
        g.Wagen.Transform = a.Stand.Mische(b.Stand, _anteil).Lage;
        float aus = Mathf.Lerp(a.Aus, b.Aus, _anteil), hoch = Mathf.Lerp(a.Hoch, b.Hoch, _anteil) + Container.Hoehe / 1000f;
        g.Rahmen.Position = new Vector3(0, hoch, -aus);
        Vector3 dreh = new(0, 4.1f, 3.6f), kopf = new(0, hoch + 1.05f, -aus);
        var l = kopf - dreh;
        var basis = Basis.LookingAt(l, Vector3.Up);
        g.Aussen.Transform = new Transform3D(basis, dreh);
        g.Innen.Transform = new Transform3D(basis, dreh + l.Normalized() * (l.Length() - 8.4f));
    }

    // -------------------------------------------------------------- Anklicken

    /// <summary>Wo die Sache gerade gezeichnet ist, samt halber Größe. Null, wenn es sie nicht mehr gibt.</summary>
    public (Transform3D Lage, Vector3 Halb)? Wo((Sache Art, int Id) was)
    {
        switch (was.Art)
        {
            case Sache.Container when _jetzt.Kisten.TryGetValue(was.Id, out var c):
                return (Mische(_vorher.Kisten, was.Id, c).Lage, new Vector3(Container.Laenge, Container.Hoehe, Container.Breite) / 2000f);
            case Sache.Fahrzeug when _wagen.TryGetValue(was.Id, out var w):
                return (w.Kopf.Transform.TranslatedLocal(new Vector3(0, 1.9f, 1.2f)), new Vector3(1.3f, 1.9f, 2.7f));
            case Sache.Schiff when _schiffe.TryGetValue(was.Id, out var s):
                return (s.Transform.TranslatedLocal(new Vector3(0, 4, 0)), new Vector3(_welt.Hafen!.Plan.SchiffBreite / 2000f, 5, _welt.Hafen.Plan.SchiffLaenge / 2000f));
            case Sache.Kran when was.Id < _krane.Count:
                return (_krane[was.Id].Oben.GlobalTransform.TranslatedLocal(new Vector3(0, 11, 2)), new Vector3(3.5f, 13, 6));
            case Sache.Stapler when was.Id < _stapler.Count:
                return (_stapler[was.Id].Wagen.Transform.TranslatedLocal(new Vector3(0, 2.2f, 0.2f)), new Vector3(2.2f, 2.2f, 4.6f));
            default:
                return null;
        }
    }

    private IEnumerable<(Sache, int)> Alles()
    {
        var h = _welt.Hafen!;
        foreach (var c in h.Container) yield return (Sache.Container, c.Id);
        foreach (var f in h.Verkehr.Fahrzeuge) yield return (Sache.Fahrzeug, f.Id);
        for (int i = 0; i < _stapler.Count; i++) yield return (Sache.Stapler, i);
        for (int i = 0; i < _krane.Count; i++) yield return (Sache.Kran, i);
        foreach (var s in h.Schiffe) yield return (Sache.Schiff, s.Id);
    }

    public Dictionary<(Sache Art, int Id), Vector3> Orte()
    {
        var orte = new Dictionary<(Sache, int), Vector3>();
        foreach (var was in Alles()) if (Wo(was) is { } o) orte[was] = o.Lage.Origin;
        return orte;
    }

    /// <summary>Was unter dem Zeiger liegt. Aus der Ferne zählt auch ein knapp daneben gesetzter Klick.</summary>
    public (Sache Art, int Id) Triff(Camera3D kamera, Vector2 maus)
    {
        Vector3 von = kamera.ProjectRayOrigin(maus), richtung = kamera.ProjectRayNormal(maus);
        (Sache, int) treffer = default, nah = default;
        float weit = float.MaxValue, pixel = 16;
        foreach (var was in Alles())
        {
            if (Wo(was) is not { } o) continue;
            var um = o.Lage.AffineInverse();
            if (Schnitt(um * von, um.Basis * richtung, o.Halb) is { } t && t < weit) (weit, treffer) = (t, was);
            if (kamera.IsPositionBehind(o.Lage.Origin)) continue;
            float d = kamera.UnprojectPosition(o.Lage.Origin).DistanceTo(maus);
            if (d < pixel) (pixel, nah) = (d, was);
        }
        return treffer.Item1 != Sache.Nichts ? treffer : nah;
    }

    /// <summary>Entfernung, in der ein Strahl einen Kasten um den Ursprung trifft.</summary>
    private static float? Schnitt(Vector3 von, Vector3 richtung, Vector3 halb)
    {
        float rein = 0, raus = float.MaxValue;
        for (int i = 0; i < 3; i++)
        {
            if (Mathf.Abs(richtung[i]) < 1e-7f) { if (Mathf.Abs(von[i]) > halb[i]) return null; continue; }
            float a = (-halb[i] - von[i]) / richtung[i], b = (halb[i] - von[i]) / richtung[i];
            rein = Mathf.Max(rein, Mathf.Min(a, b));
            raus = Mathf.Min(raus, Mathf.Max(a, b));
        }
        return rein <= raus ? rein : null;
    }

    private void ZeigePfeil(Vector3 kamera)
    {
        var o = Wo(Gewaehlt);
        _pfeil.Visible = o != null;
        if (o is not { } w) return;
        // In der Drehlage der höchste Punkt des Kastens
        float oben = Mathf.Abs(w.Lage.Basis.X.Y) * w.Halb.X + Mathf.Abs(w.Lage.Basis.Y.Y) * w.Halb.Y + Mathf.Abs(w.Lage.Basis.Z.Y) * w.Halb.Z;
        float mass = Mathf.Max(0.6f, kamera.DistanceTo(w.Lage.Origin) * 0.012f);
        _pfeil.Transform = new Transform3D(Basis.Identity.Scaled(Vector3.One * mass), w.Lage.Origin + Vector3.Up * (oben + mass * 0.4f));
    }
}
