using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

/// <summary>Nur die Ebene der Lichtmasten, die Spiegelkamera aus labor/modelle fragt danach.</summary>
public static class Szene { public const uint MastEbene = 1u << 10; }

/// <summary>Stellt den geplanten Hafen auf.</summary>
public partial class Hafen : Node3D
{
    public Plan Plan { get; private set; } = null!;
    public Verkehr Verkehr { get; private set; } = null!;
    public Krane Krane { get; private set; } = null!;
    public Lampen Lampen { get; } = new();
    public List<(Schiffsplatz Platz, Node3D Knoten)> Flotte { get; } = new();
    private readonly Node3D _lager = new() { Name = "container" }, _land = new() { Name = "land" }, _schiffe = new() { Name = "schiffe" };
    private readonly List<Node3D> _ladungen = new();
    private MeshInstance3D _wasser = null!, _see = null!;
    public double Zeit { get; set; }
    public bool Steht { get; set; }
    private ShaderMaterial _hinterland = null!;
    public readonly Blickfeld Blick = new();

    public void Baue(Plan plan)
    {
        Plan = plan;
        AddChild(_land); AddChild(_lager); AddChild(_schiffe);
        Boden(); Kai(); Ufer(); Wasser(); Lager(); Schiffe_();
        Krane = new Krane(this, plan);
        Verkehr = new Verkehr(this, plan);
        AddChild(Lampen);
        Lampen.Baue(this);
    }

    private MeshInstance3D Fest(Node3D an, Mesh m, Transform3D t, float von = 0, float bis = 0, bool schatten = true, uint ebene = 1)
    {
        var k = new MeshInstance3D { Mesh = m, Transform = t, VisibilityRangeBegin = von, VisibilityRangeEnd = bis, Layers = ebene, GIMode = GeometryInstance3D.GIModeEnum.Static, CastShadow = schatten ? GeometryInstance3D.ShadowCastingSetting.On : GeometryInstance3D.ShadowCastingSetting.Off };
        an.AddChild(k); return k;
    }

    private const float Rand = 1.95f; // so weit hinter der Kante beginnt der Asphalt, davor liegt die Kaimauer

    /// <summary>Alle Landflächen als Rechtecke x0, z0, x1, z1.</summary>
    public IEnumerable<Rect2> Land()
    {
        yield return new Rect2(-20000, -20000, 20000, 40000);
        for (int p = 0; p < Plan.Molen; p++) yield return new Rect2(-10, Plan.MolenZ(p) - Plan.Breite / 2, Plan.Laenge + 10, Plan.Breite);
    }

    private void Boden()
    {
        _hinterland = (ShaderMaterial)Stoffe.Boden.Duplicate(); _hinterland.SetShaderParameter("modul", false);
        Stoffe.Boden.SetShaderParameter("modul", true);
        var netze = new Dictionary<(float, float), Mesh>();
        foreach (var m in Plan.Module)
        {
            if (!netze.TryGetValue((m.X0, m.X1), out var n)) netze[(m.X0, m.X1)] = n = Massenstoffe.Flaeche(m.X0, m.X1, -Plan.Tiefe, -Rand, Stoffe.Boden);
            Fest(_land, n, m.Ort, schatten: false);
        }
        Fest(_land, Massenstoffe.Flaeche(-20000, -Rand, -20000, 20000, _hinterland), Transform3D.Identity, schatten: false);
        float mitte = Plan.Breite / 2 - Plan.Tiefe;
        for (int p = 0; p < Plan.Molen; p++)
        {
            float z = Plan.MolenZ(p);
            Fest(_land, Massenstoffe.Flaeche(-Rand, 0, z - Plan.Breite / 2 + Rand, z + Plan.Breite / 2 - Rand, _hinterland), Transform3D.Identity, schatten: false);
            if (mitte > 0.1f) Fest(_land, Massenstoffe.Flaeche(0, Plan.Laenge - Rand, z - mitte, z + mitte, _hinterland), Transform3D.Identity, schatten: false);
        }
    }

    /// <summary>Kaimauer in Stücken von 110 m, an den Molen, an ihren Köpfen und am Ende der Becken.</summary>
    private void Kai()
    {
        Mesh nah = Kaimauer.Mauer(-55, 55, true).Netz(Stoffe.Kai), fern = Kaimauer.Mauer(-55, 55, false).Netz(Stoffe.Kai), aus = Kaimauer.Ausstattung(-55, 55).Netz(Stoffe.Kai), fender = Kaimauer.Fender().Netz(Stoffe.Kai), gurt = Kaimauer.Gurt(-55, 55).Netz(Stoffe.Kai);
        void Stueck(Transform3D t, bool kran)
        {
            Fest(_land, nah, t, 0, 220); Fest(_land, fern, t, 220, 0);
            if (!kran) return;
            Fest(_land, aus, t, 0, 420, false); Fest(_land, gurt, t, 0, 300, false);
            foreach (float x in new[] { -35f, 5 }) Fest(_land, fender, t * new Transform3D(Basis.Identity, new Vector3(x, 0, 0)), 0, 500, false);
        }
        foreach (var m in Plan.Module) for (int i = 0; i < 4; i++) Stueck(m.Ort * new Transform3D(Basis.Identity, new Vector3(-165 + i * 110, 0, 0)), true);
        var ost = new Basis(Vector3.Up, Mathf.Pi / 2); // z zeigt nach Osten
        for (int p = 0; p < Plan.Molen; p++) for (float z = -Plan.Breite / 2 + 55; z < Plan.Breite / 2; z += 110) Stueck(new Transform3D(ost, new Vector3(Plan.Laenge, 0, Plan.MolenZ(p) + z)), false);
        for (int p = 0; p <= Plan.Molen; p++)
        {
            float von = p == 0 ? -Plan.Halb - 1980 + Plan.Becken / 2 : Plan.MolenZ(p - 1) + Plan.Breite / 2, bis = p == Plan.Molen ? von + 1980 : Plan.MolenZ(p) - Plan.Breite / 2;
            for (float z = von + 55; z < bis; z += 110) Stueck(new Transform3D(ost, new Vector3(0, 0, z)), false);
        }
        // Lichtmasten
        var mast = new Mesh[] { Zubehoer.Mast(0).Netz(Stoffe.Lack), Zubehoer.Mast(1).Netz(Stoffe.Lack), Zubehoer.Mast(2).Netz(Stoffe.Lack) };
        foreach (var o in Plan.Masten) for (int s = 0; s < 3; s++) Fest(_land, mast[s], new Transform3D(Basis.Identity, o), s == 0 ? 0 : s == 1 ? 60 : 200, s == 0 ? 60 : s == 1 ? 200 : 0, true, Szene.MastEbene);
    }

    /// <summary>Hallen, Tanks und Bäume auf dem Festland, Hallen auch auf breiten Molen.</summary>
    private void Ufer()
    {
        var z = new Random(77); float Z(float a, float b) => a + (b - a) * (float)z.NextDouble();
        var farben = new Color[] { new(0.60f, 0.62f, 0.62f), new(0.52f, 0.58f, 0.62f), new(0.64f, 0.58f, 0.50f), new(0.58f, 0.56f, 0.52f) };
        var hallen = farben.Select((f, i) => (Halle(110 + i * 8, 42, 11 + i % 2, f).Netz(Stoffe.Lack), Halle(62, 24, 9, f).Netz(Stoffe.Lack))).ToArray(); int n = 0;
        var quer = new Basis(Vector3.Up, Mathf.Pi / 2);
        float weit = Plan.Halb + 300;
        for (float y = -weit; y < weit; y += 165) foreach (float x in new[] { -70f, -190 }) if (z.Next(6) > 0) { Fest(_land, hallen[n++ % 4].Item1, new Transform3D(quer, new Vector3(x + Z(-8, 8), 0, y + Z(-8, 8)))); }
        if (Plan.Breite / 2 - Plan.Tiefe > 20) for (int p = 0; p < Plan.Molen; p++) for (float x = 80; x < Plan.Laenge - 80; x += 110) if (z.Next(4) > 0) Fest(_land, hallen[n++ % 4].Item2, new Transform3D(Basis.Identity, new Vector3(x, 0, Plan.MolenZ(p))));
        var tank = Zubehoer.Tank(17, 15).Netz(Stoffe.Lack);
        for (int i = 0; i < 10; i++) Fest(_land, tank, new Transform3D(Basis.Identity, new Vector3(-90 - i % 2 * 44, 0, weit + 60 + i / 2 * 44)));
        // Wald in Gruppen, zum Hafen hin mit unregelmäßigem Rand
        var rauschen = new FastNoiseLite { Seed = 5, Frequency = 0.0028f };
        const int felder = 24; float r0 = -weit - 2200, r1 = weit + 2200;
        for (int feld = 0; feld < felder; feld++) for (int art = 0; art < 3; art++)
        {
            const int zahl = 220; var mm = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, Mesh = Zubehoer.Baum(art + 5).Netz(Stoffe.Lack), InstanceCount = zahl };
            for (int i = 0; i < zahl; i++)
            {
                float g = Z(0.8f, 1.6f); Vector3 o = default;
                for (int v = 0; v < 30; v++) { o = new Vector3(-365 - 2200 * MathF.Pow(Z(0, 1), 1.6f), 0, Mathf.Lerp(r0, r1, (feld + Z(0, 1)) / felder)); if (rauschen.GetNoise2D(o.X, o.Z) > 0.06f) break; }
                mm.SetInstanceTransform(i, new Transform3D(new Basis(Vector3.Up, Z(0, 6.28f)) * Basis.FromScale(new Vector3(g, g, g)), o));
            }
            _land.AddChild(new MultiMeshInstance3D { Multimesh = mm, GIMode = GeometryInstance3D.GIModeEnum.Disabled, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
        }
    }

    /// <summary>Wie Zubehoer.Halle, aber mit dem First längs. In labor/modelle liegt das Dach quer zur Halle.</summary>
    private static Werkstueck Halle(float l, float b, float h, Color farbe)
    {
        var w = new Werkstueck { Farbe = farbe, Schmutz = 0.4f };
        w.Quader(-l / 2, l / 2, -0.1f, h, -b / 2, b / 2, 0);
        var dach = new Werkstueck { Farbe = new Color(0.42f, 0.44f, 0.45f), Stoff = Stoff.Matt };
        dach.Prisma(new Vector2[] { new(-b / 2 - 0.4f, h), new(b / 2 + 0.4f, h), new(0, h + b * 0.09f) }, -l / 2, l / 2, 0);
        w.Setze(dach, new Transform3D(new Basis(Vector3.Up, Mathf.Pi / 2), Vector3.Zero));
        using (w.Aus(new Color(0.24f, 0.26f, 0.28f), Stoff.Matt)) for (float x = -l / 2 + 6; x < l / 2 - 4; x += 9) w.Quader(new Vector3(x, 2.4f, b / 2), new Vector3(4.2f, 4.8f, 0.2f), 0);
        using (w.Aus(Farben.LichtWarm, Stoff.Leuchte, 0, 0.5f)) for (float x = -l / 2 + 6; x < l / 2 - 4; x += 18) w.Quader(new Vector3(x, 5.6f, b / 2 + 0.3f), new Vector3(0.8f, 0.3f, 0.3f), 0);
        return w;
    }

    private void Wasser()
    {
                _wasser = new MeshInstance3D { Mesh = new PlaneMesh { Size = new Vector2(24000, 40000), Material = Stoffe.Wasser }, Position = new Vector3(11500, Mass.Wasser, 0), Layers = Spiegel.NurDirekt, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, GIMode = GeometryInstance3D.GIModeEnum.Disabled };
        AddChild(_wasser);
        // Für hohe Wellen ein feines Netz, das der Kamera folgt: innen 1 m, nach außen gröber
        _see = new MeshInstance3D { Mesh = Seenetz(), Position = new Vector3(0, Mass.Wasser, 0), Layers = Spiegel.NurDirekt, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, GIMode = GeometryInstance3D.GIModeEnum.Disabled, CustomAabb = new Aabb(new Vector3(-22000, -3, -22000), new Vector3(44000, 6, 44000)), Visible = false };
        AddChild(_see);
        var land = Land().Select(r => new Vector4(r.GetCenter().X, r.GetCenter().Y, r.Size.X / 2, r.Size.Y / 2)).ToArray();
        Stoffe.Wasser.SetShaderParameter("land", land.Concat(Enumerable.Repeat(new Vector4(1e6f, 1e6f, 0, 0), 24)).Take(24).ToArray());
        Stoffe.Wasser.SetShaderParameter("land_zahl", Math.Min(24, land.Length));
    }

    private static ArrayMesh Seenetz()
    {
        const int ringe = 210, ecken = 288; var p = new List<Vector3> { Vector3.Zero }; var e = new List<int>(); float r = 0;
        for (int i = 0; i < ringe; i++)
        {
            r += MathF.Max(0.9f, r * 0.0305f); if (i == ringe - 1) r = 22000;
            for (int k = 0; k < ecken; k++) { float w = Mathf.Tau * (k + (i & 1) * 0.5f) / ecken; p.Add(new(MathF.Cos(w) * r, 0, MathF.Sin(w) * r)); }
            for (int k = 0; k < ecken; k++)
            {
                int a = 1 + i * ecken + k, b = 1 + i * ecken + (k + 1) % ecken;
                if (i == 0) { e.AddRange(new[] { 0, a, b }); continue; }
                int c = a - ecken, d = b - ecken;
                if ((i & 1) == 1) e.AddRange(new[] { c, a, d, a, b, d }); else e.AddRange(new[] { c, a, b, c, b, d });
            }
        }
        var f = new Godot.Collections.Array(); f.Resize((int)Mesh.ArrayType.Max); f[(int)Mesh.ArrayType.Vertex] = p.ToArray(); f[(int)Mesh.ArrayType.Normal] = p.Select(_ => Vector3.Up).ToArray(); f[(int)Mesh.ArrayType.Index] = e.ToArray();
        var n = new ArrayMesh(); n.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, f); n.SurfaceSetMaterial(0, Stoffe.Wasser); return n;
    }

    private float _seegang; private bool _wasserAn = true;
    /// <summary>0 ruhig wie in labor/modelle, 1 hohe Wellen bis rund 1,3 m über und unter dem Mittel.</summary>
    public float Seegang { get => _seegang; set { _seegang = value; Stoffe.Wasser.SetShaderParameter("seegang", value); WasserAn = _wasserAn; } }
    public bool WasserAn { get => _wasserAn; set { _wasserAn = value; _wasser.Visible = value && _seegang <= 0; _see.Visible = value && _seegang > 0; } }

    // ---------------------------------------------------------------- Container

    /// <summary>Baut die Sammelnetze: nah je zwei Buchten in drei Stufen, ab 700 m je Block eines. Sonst kostete jeder ferne Block sieben Aufrufe.</summary>
    private void Lager()
    {
        foreach (var g in Plan.Lager.GroupBy(k => (k.Block, k.Bucht / 2, k.Typ))) Feld(_lager, g.Key.Typ, g.Select(k => (k.Ort, Farbe(k.Lack, k.Verdeckt))).ToList(), 0, 800);
        foreach (var g in Plan.Lager.GroupBy(k => (k.Block, k.Typ))) Feld(_lager, g.Key.Typ, g.Select(k => (k.Ort, Farbe(k.Lack, k.Verdeckt))).ToList(), 700, 0);
    }

    private static Color Farbe(Color c, bool verdeckt) => verdeckt ? new Color(-Mathf.Max(c.R, 0.004f), c.G, c.B, c.A) : c;

    /// <summary>„fernAb“ über 0: nur die ferne Stufe ab dieser Entfernung. Sonst alle drei, die letzte bis „bis“.</summary>
    private static void Feld(Node3D an, Containerlager.Typ t, List<(Transform3D Ort, Color Farbe)> liste, float fernAb, float bis)
    {
        var mitte = liste.Aggregate(Vector3.Zero, (a, k) => a + k.Ort.Origin) / liste.Count;
        var werte = new float[liste.Count * 16]; int i = 0;
        foreach (var (o, c) in liste)
        {
            var b = o.Basis; var p = o.Origin - mitte;
            foreach (float w in new[] { b.X.X, b.Y.X, b.Z.X, p.X, b.X.Y, b.Y.Y, b.Z.Y, p.Y, b.X.Z, b.Y.Z, b.Z.Z, p.Z, c.R, c.G, c.B, c.A }) werte[i++] = w;
        }
        for (int s = fernAb > 0 ? 2 : 0; s < 3; s++)
        {
            var mm = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseCustomData = true, Mesh = Containerlager.Netz(t, s), InstanceCount = liste.Count, Buffer = werte };
            an.AddChild(new MultiMeshInstance3D
            {
                Multimesh = mm, Position = mitte, GIMode = s == 2 && fernAb <= 0 ? GeometryInstance3D.GIModeEnum.Static : GeometryInstance3D.GIModeEnum.Disabled,
                VisibilityRangeBegin = fernAb > 0 ? fernAb : s == 0 ? 0 : Containerlager.Grenzen[s - 1], VisibilityRangeEnd = fernAb > 0 ? 0 : s == 2 ? bis : Containerlager.Grenzen[s],
            });
        }
    }

    // ---------------------------------------------------------------- Schiffe

    private void Schiffe_()
    {
        var netze = new Dictionary<bool, (Mesh[] Stufen, Mesh[] Schrift, Mesh Leinen)>();
        foreach (bool g in new[] { false, true })
        {
            var r = g ? Schiffe.Gross : Schiffe.Klein; var m = Schiffe.Modell(r); var st = new Mesh[3]; var sc = new Mesh[2];
            for (int s = 0; s < 3; s++) { var w = Buendel.Baue(m, s, _ => true); st[s] = w.Netz(Stoffe.Lack, Stoffe.Glas, Stoffe.Gitter); if (s < 2) sc[s] = w.Schriftnetz(Stoffe.Lack); }
            netze[g] = (st, sc, Leinen(r, g).Netz(Stoffe.Lack));
        }
        var muster = new Dictionary<(bool, int), Node3D>();
        foreach (var (k, l) in Plan.Ladung)
        {
            // Dieselben Felder wie im Lager: je 26 m drei Stufen, ab 900 m das ganze Schiff in einem
            var n = new Node3D { Name = "ladung" };
            l.Schliesse(); var fern = new Dictionary<Mesh, List<(Transform3D, Color)>>();
            foreach (var kind in l.GetChildren().OfType<MultiMeshInstance3D>().ToList())
            {
                l.RemoveChild(kind); n.AddChild(kind);
                if (kind.VisibilityRangeEnd != 0) continue;
                kind.VisibilityRangeEnd = k.Gross ? 1100 : 900;
                var mm = kind.Multimesh; if (!fern.TryGetValue(mm.Mesh, out var liste)) fern[mm.Mesh] = liste = new();
                for (int i = 0; i < mm.InstanceCount; i++) { var t = mm.GetInstanceTransform(i); t.Origin += kind.Position; liste.Add((t, mm.GetInstanceCustomData(i))); }
            }
            foreach (var (netz, liste) in fern) Feld(n, Enum.GetValues<Containerlager.Typ>().First(t => Containerlager.Netz(t, 2) == netz), liste, k.Gross ? 880 : 790, 0);
            muster[k] = n;
        }
        foreach (var s in Plan.Schiffe_)
        {
            var k = new Node3D { Transform = s.Ort }; _schiffe.AddChild(k);
            var m = Schiffe.Modell(s.Riss); var (st, sc, leinen) = netze[s.Gross];
            Grosskoerper.Stelle(k, st, sc, m.Grenzen, s.Rumpf, m.Farben[1], m.Farben[2]);
            var ladung = new Node3D { Name = "ladung" }; k.AddChild(ladung); _ladungen.Add(ladung);
            foreach (var q in muster[(s.Gross, s.Variante)].GetChildren().OfType<MultiMeshInstance3D>()) ladung.AddChild(new MultiMeshInstance3D { Multimesh = q.Multimesh, Position = q.Position, VisibilityRangeBegin = q.VisibilityRangeBegin, VisibilityRangeEnd = q.VisibilityRangeEnd, GIMode = s.Modul == null ? GeometryInstance3D.GIModeEnum.Disabled : q.GIMode });
            if (s.Modul != null) Fest(_schiffe, leinen, s.Modul.Ort * new Transform3D(Basis.Identity, new Vector3(s.MitteX, 0, 0)), 0, 600, false);
            Flotte.Add((s, k));
        }
        foreach (var n in muster.Values) n.Free();
    }

    /// <summary>Festmacherleinen wie in labor/modelle, das Schiff liegt mittig bei x = 0.</summary>
    private static Werkstueck Leinen(Schiffe.Riss r, bool gross)
    {
        var w = new Werkstueck { Farbe = new Color(0.66f, 0.63f, 0.52f), Stoff = Stoff.Seil, Schmutz = 0.2f };
        var lage = new Vector3(0, Mass.Wasser - r.T, (gross ? 2.5f : 2.3f) + r.B / 2);
        Vector3 K(bool bug, int i) => lage + Schiffe.Kluese(r, bug, i, -1) + new Vector3(0, 0, -0.03f);
        // Nachbarn teilen sich den Kai, deshalb laufen die äußeren Leinen kürzer
        foreach (var (von, dx) in new[] { (K(true, 0), 12f), (K(true, 1), 8f), (K(true, 2), 3f), (K(true, 3), -22f), (K(false, 0), -11f), (K(false, 1), -8f), (K(false, 2), -3f), (K(false, 3), 24f) })
        {
            var nach = new Vector3(von.X + dx, 0.45f, -0.75f); float l = von.DistanceTo(nach);
            w.Leitung(Enumerable.Range(0, 13).Select(i => { float t = i / 12f; return von.Lerp(nach, t) + Vector3.Down * (l * 0.14f * t * (1 - t)); }).ToList(), 0.05f, 5);
            using (w.Aus(Farben.Schwarz, Stoff.Lack, 0.6f)) { w.Rohr(nach + Vector3.Down * 0.45f, nach + Vector3.Up * 0.05f, 0.19f, 10); w.Rohr(nach + Vector3.Up * 0.05f, nach + Vector3.Up * 0.17f, 0.30f, 10); }
        }
        return w;
    }

    // ---------------------------------------------------------------- Bewegung und Schalter

    public override void _Process(double delta) { if (Verkehr != null && !Steht) Zeit += Math.Min(delta, 0.1); }

    /// <summary>Stellt alles auf die Zeit „Zeit“. Läuft nach der Kamera, damit die Auswahl zum Bild passt.</summary>
    public void Stelle(Camera3D auge)
    {
        Blick.Neu(auge); RenderingServer.GlobalShaderParameterSet("uhr", (float)(Zeit % 3600));
        foreach (var (p, k) in Flotte) if (p.Weg is { } w)
        {
            float s = (float)((p.Ab + Zeit * w.Tempo) % w.Laenge); Vector2 a = w.Punkt(s + 60), b = w.Punkt(s - 60), d = (a - b).Normalized(), o = (a + b) / 2;
            k.Transform = w.Ort * new Transform3D(new Basis(new Vector3(d.X, 0, d.Y), Vector3.Up, new Vector3(-d.Y, 0, d.X)), new Vector3(o.X, Mass.Wasser - p.Riss.T, o.Y));
        }
        Krane.Stelle(Zeit, Blick);
        Verkehr.Stelle(Zeit, Blick, Lampen.An > 0.01f);
        _see.Position = new Vector3(Mathf.Snapped(auge.GlobalPosition.X, 0.9f), Mass.Wasser, Mathf.Snapped(auge.GlobalPosition.Z, 0.9f));
        Lampen.Stelle(auge);
    }

    public bool ContainerAn { set { _lager.Visible = value; foreach (var l in _ladungen) l.Visible = value; } }
    public bool SchiffeAn { set => _schiffe.Visible = value; }
}
