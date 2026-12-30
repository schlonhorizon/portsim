using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

/// <summary>Die Ecke selbst: stellt alle Modelle auf und schaltet die Lampen.</summary>
public partial class Szene : Node3D
{
    private readonly List<Exemplar> _fahrend = new();
    private readonly List<(Light3D Licht, float Kraft)> _lampen = new();
    private Exemplar _mobil = null!;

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
        Stelle(new PlaneMesh { Size = new Vector2(1400, 420), Material = Stoffe.Boden }, new Vector3(0, 0, -210 + Kaimauer.RinneHinten - 0.02f));
        var wasser = Stelle(new PlaneMesh { Size = new Vector2(7000, 3500), Material = Stoffe.Wasser }, new Vector3(0, Mass.Wasser, 1750 - 0.7f), 0, Spiegel.NurDirekt);
        wasser.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
        wasser.GIMode = GeometryInstance3D.GIModeEnum.Disabled;
        Stelle(Kaimauer.Mauer(-81, 81, true).Netz(Stoffe.Kai), Vector3.Zero);
        Stelle(Kaimauer.Mauer(81, 81 + 480, false).Netz(Stoffe.Kai), Vector3.Zero);
        Stelle(Kaimauer.Mauer(-81 - 480, -81, false).Netz(Stoffe.Kai), Vector3.Zero);
        Stelle(Kaimauer.Ausstattung(-81, 81).Netz(Stoffe.Kai), Vector3.Zero);
        var fender = Kaimauer.Fender().Netz(Stoffe.Kai);
        foreach (float x in new[] { -60f, -20, 20, 60 }) Stelle(fender, new Vector3(x, 0, 0));
        const float mitte = (Mass.SchieneWasser + Mass.SchieneLand) / 2;
        for (int i = 0; i < 3; i++) Kraene[i] = Modelle.Kran.Stelle(Kranmass.Alle[i], this, new Vector3(KranX[i], 0, mitte));
        Stelle(Kaimauer.Gurt(-81, 81, KranX.Select(x => (x + Bruecke.KabelX + 0.8f, x + 19.5f)).ToArray()).Netz(Stoffe.Kai), Vector3.Zero);
        _lager = new Containerlager();
        AddChild(_lager);
        Stapel.Fuelle(_lager);
        Stapel.Schauwand(_lager);
        Fahrzeuge(_lager);
        if (Haupt.Wert("ohneschiffe") == null) Flotte();
        var umland = new Umland();
        AddChild(umland);
        umland.Baue(this, _lager);
        Kleinteile();
        Beleuchtung();
        _lager.Schliesse();
        Mehr();
        AddChild(Sicht);
        Sicht.Baue(this);
        GD.Print($"Lampen mit Schatten: {_lampen.Count(l => l.Item1.ShadowEnabled && l.Item1 is SpotLight3D)} Strahler, {_lampen.Count(l => l.Item1.ShadowEnabled && l.Item1 is OmniLight3D)} rundum, ohne: {_lampen.Count(l => !l.Item1.ShadowEnabled)}");
        GD.Print($"Lampen im Wasser: {Sicht.Lampen.Count}, Karten in {Sicht.LetzteDauer:0.00} s");
    }

    /// <summary>Weiß, welche Lampe man von welcher Stelle des Wassers sieht.</summary>
    public Lichtsicht Sicht { get; } = new();

    /// <summary>--lampen=400 füllt mit weiteren Lampen entlang des Kais auf, um die Last zu messen.</summary>
    private void Mehr()
    {
        if (!int.TryParse(Haupt.Wert("lampen"), out int ziel)) return;
        var z = new Random(3);
        for (int i = 0; Sicht.Lampen.Count < Math.Min(ziel, Lichtsicht.MaxLampen); i++) Sicht.Lampen.Add(new(this, new Vector3(-540 + (float)z.NextDouble() * 1080, 8 + (float)z.NextDouble() * 30, -4 - (float)z.NextDouble() * 120), Vector3.Down, -1, i % 3 == 0 ? Farben.LichtWarm : Farben.LichtKalt, 60));
    }

    public Exemplar? Feeder { get; private set; }
    public Exemplar? Riese { get; private set; }

    /// <summary>Der Feeder liegt unter den ersten beiden Brücken und dem Mobilkran, der Riese östlich davon. Bug nach Osten.</summary>
    private void Flotte()
    {
        Feeder = Exemplar.Stelle(Schiffe.Modell(Schiffe.Klein), this, new Vector3(-95, Mass.Wasser - Schiffe.Klein.T, 2.3f + Schiffe.Klein.B / 2));
        Riese = Exemplar.Stelle(Schiffe.Modell(Schiffe.Gross), this, new Vector3(277, Mass.Wasser - Schiffe.Gross.T, 2.5f + Schiffe.Gross.B / 2), 0, new Color(0.0f, 0.215f, 0.13f));
        // Unter der kleinen Brücke wird gerade gelöscht, die Reihen zum Kai hin sind schon leer
        var haken = new Vector3(-97.5f, 0, 21.4f); // hier hängt das Geschirr des Mobilkrans
        bool Frei(int f, int i) => Mathf.Abs(Feeder.Position.X + Schiffe.Klein.Felder[f] - haken.X) < 12 && Mathf.Abs(Feeder.Position.Z + (i - (Schiffe.Breit(Schiffe.Klein, f) - 1) / 2f) * 2.52f - haken.Z) < 7.5f;
        Schiffe.Belade(Schiffe.Klein, Ladung(Feeder), Transform3D.Identity, 7, (f, i) => Frei(f, i) ? 2 : f == 8 ? (i < 5 ? 1 : 4) : f == 7 ? 3 : f == 5 ? 2 : 9);
        Schiffe.Belade(Schiffe.Gross, Ladung(Riese), Transform3D.Identity, 11, (_, _) => 9, z => z.NextDouble() < 0.55 ? 0 : Gestaltungen.Ziehe(z, false));
        foreach (var l in _ladungen) l.Schliesse();
        Leinen(Feeder); Leinen(Riese);
    }

    private readonly List<Containerlager> _ladungen = new();
    /// <summary>Die Ladung hängt am Schiff und fährt mit.</summary>
    private Containerlager Ladung(Exemplar schiff) { var l = new Containerlager { Name = "ladung" }; schiff.AddChild(l); _ladungen.Add(l); return l; }

    /// <summary>Festmacherleinen von den Pflichtpunkten zum Kai, mit etwas Durchhang.</summary>
    private static ImageTexture? _weich;
    /// <summary>Dunkelt den Boden unter einem Fahrzeug ab, dort kommt kaum Himmelslicht hin.</summary>
    private void Kontakt(Exemplar e)
    {
        if (_weich == null)
        {
            var bild = Image.CreateEmpty(64, 64, false, Image.Format.Rgba8);
            for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) { float a = Mathf.Min(1, Mathf.Min(Mathf.Min(x, 63 - x), Mathf.Min(y, 63 - y)) / 13f); bild.SetPixel(x, y, new Color(0, 0, 0, a * a * (3 - 2 * a))); }
            _weich = ImageTexture.CreateFromImage(bild);
        }
        var k = e.Modell.Umriss(1);
        AddChild(new Decal { TextureAlbedo = _weich, Size = new Vector3(k.Size.X * 1.02f, 0.5f, k.Size.Z * 1.12f), AlbedoMix = 0.72f, Transform = new Transform3D(e.GlobalTransform.Basis, e.GlobalTransform * new Vector3(k.GetCenter().X, 0.1f, k.GetCenter().Z)), UpperFade = 0.01f, LowerFade = 0.01f, NormalFade = 0.6f, DistanceFadeEnabled = true, DistanceFadeBegin = 260, DistanceFadeLength = 40, CullMask = 1 });
        // Dicht unter jedem Rad ist es am dunkelsten, sonst scheint das Gerät zu schweben
        foreach (var (name, teil) in e.Teile)
        {
            if (!name.StartsWith("rad") || e.Modell.Teile.First(q => q.Name == name) is not { } q || e.Modell.Stueck(q, 1) is not { } bau) continue;
            var a = Vector3.One * float.MaxValue; var b = -a;
            foreach (Blatt bl in Enum.GetValues<Blatt>()) foreach (int ecke in bau.Daten(bl).Ecken) { a = a.Min(bau.Daten(bl).Punkte[ecke]); b = b.Max(bau.Daten(bl).Punkte[ecke]); }
            var ort = teil.GlobalTransform * ((a + b) / 2);
            AddChild(new Decal { TextureAlbedo = _weich, Size = new Vector3((b.X - a.X) * 0.72f, 0.4f, (b.Z - a.Z) * 1.35f), AlbedoMix = 0.85f, Transform = new Transform3D(e.GlobalTransform.Basis, new Vector3(ort.X, 0.1f, ort.Z)), UpperFade = 0.01f, LowerFade = 0.01f, NormalFade = 0.6f, DistanceFadeEnabled = true, DistanceFadeBegin = 90, DistanceFadeLength = 30 });
        }
    }

    private void Leinen(Exemplar schiff)
    {
        var w = new Werkstueck { Farbe = new Color(0.66f, 0.63f, 0.52f), Stoff = Stoff.Seil, Schmutz = 0.2f };
        var riss = schiff == Riese ? Schiffe.Gross : Schiffe.Klein;
        Vector3 K(bool bug, int i) => schiff.GlobalTransform * (Schiffe.Kluese(riss, bug, i, -1) + new Vector3(0, 0, -0.03f));
        foreach (var (von, dx) in new[] { (K(true, 0), 30f), (K(true, 1), 24f), (K(true, 2), 5f), (K(true, 3), -22f), (K(false, 0), -28f), (K(false, 1), -22f), (K(false, 2), -4f), (K(false, 3), 24f) })
        {
            var nach = new Vector3(Mathf.Clamp(von.X + dx, -540, 540), 0.45f, -0.75f); float l = von.DistanceTo(nach);
            w.Leitung(Enumerable.Range(0, 13).Select(i => { float t = i / 12f; return von.Lerp(nach, t) + Vector3.Down * (l * 0.035f * 4 * t * (1 - t)); }).ToList(), 0.05f, 5);
            using (w.Aus(Farben.Schwarz, Stoff.Lack, 0.6f)) { w.Rohr(nach + Vector3.Down * 0.45f, nach + Vector3.Up * 0.05f, 0.19f, 10); w.Rohr(nach + Vector3.Up * 0.05f, nach + Vector3.Up * 0.17f, 0.30f, 10); }
        }
        AddChild(new MeshInstance3D { Mesh = w.Netz(Stoffe.Lack), VisibilityRangeEnd = 700, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
    }

    private void Fahrzeuge(Containerlager lager)
    {
        _zug = Exemplar.Stelle(Zugmaschine.Modell(), this, new Vector3(Mass.KranX - Zugmaschine.Lademitte, 0, Mass.SpurZ));
        var anh = Exemplar.Stelle(Zugmaschine.AnhaengerModell(), this, new Vector3(Mass.KranX - Zugmaschine.Lademitte, 0, Mass.SpurZ));
        var rs = Exemplar.Stelle(ReachStacker.Modell(), this, new Vector3(-21, 0, -57), -62);
        Mensch.Fahrer(rs, Vector3.Right, true, Mensch.Orange, Mensch.HelmGelb, 2);
        var mk = _mobil = Exemplar.Stelle(Mobilkran.Modell(), this, new Vector3(-112, 0, -14.5f), 0);
        mk.Teile["oberwagen"].RotationDegrees = new Vector3(0, -68, 0);
        Mensch.Fahrer(mk, Vector3.Right, false, Mensch.Gelb, Mensch.HelmWeiss, 3);
        AddChild(new MeshInstance3D { Mesh = Baumaschinen.Halde(11, 6.5f, new Color(0.23f, 0.19f, 0.155f)), Position = new Vector3(-178, 0, -27) });
        // Um die Halde liegt Streu: ein brauner Schleier und einzelne Brocken, sonst endet sie wie ausgeschnitten
        var schleier = Image.CreateEmpty(192, 128, false, Image.Format.Rgba8); var wurf = new Random(5); var rauschen = new FastNoiseLite { Seed = 3, Frequency = 0.07f };
        const float hx = 27, hz = 18;
        for (int y = 0; y < 128; y++) for (int x = 0; x < 192; x++)
        {
            var q = new Vector2((x + 0.5f) / 96 - 1, (y + 0.5f) / 64 - 1) * new Vector2(hx / 1.5f, hz);
            float d = q.Length() / Baumaschinen.Haldenrand(11, q.Angle()) + rauschen.GetNoise2D(x, y) * 0.10f;
            schleier.SetPixel(x, y, new Color(0.21f, 0.175f, 0.14f, (1 - Mathf.SmoothStep(1.0f, 1.20f, d)) * 0.92f));
        }
        AddChild(new Decal { TextureAlbedo = ImageTexture.CreateFromImage(schleier), Size = new Vector3(hx * 2, 0.5f, hz * 2), Position = new Vector3(-178, 0.1f, -27), UpperFade = 0.01f, LowerFade = 0.01f });
        var klumpen = new Werkstueck { Farbe = new Color(0.23f, 0.19f, 0.155f), Stoff = Stoff.Beton, Schmutz = 0.1f }; klumpen.Rohr(new(0, -0.4f, 0), new(0, 0.4f, 0), 0.5f, 6, 0.38f, fase: 0.16f);
        var brocken = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, Mesh = klumpen.Netz(Stoffe.Lack), InstanceCount = 520 };
        for (int i = 0; i < 520; i++)
        {
            float w = (float)wurf.NextDouble() * Mathf.Tau, q = (float)wurf.NextDouble(), g = 0.06f + 0.30f * Mathf.Pow((float)wurf.NextDouble(), 3), r = Baumaschinen.Haldenrand(11, w) * (0.985f + q * q * 0.24f);
            brocken.SetInstanceTransform(i, new Transform3D(Basis.FromEuler(new Vector3(q * 9, w * 5, q * 4)).Scaled(new Vector3(g, g * 0.8f, g)), new Vector3(Mathf.Cos(w) * r * 1.5f, g * 0.2f, Mathf.Sin(w) * r)));
        }
        AddChild(new MultiMeshInstance3D { Multimesh = brocken, Position = new Vector3(-178, 0, -27) });
        var rl = Exemplar.Stelle(Baumaschinen.Radlader(), this, new Vector3(-156.5f, 0, -27), 180);
        rl.Teile["vorderwagen"].RotationDegrees = new Vector3(0, 14, 0);
        Mensch.Fahrer(rl, Vector3.Right, true, Mensch.Orange, Mensch.HelmWeiss, 0);
        var kp = Exemplar.Stelle(Baumaschinen.Kipper(), this, new Vector3(-154, 0, -18.5f), 8);
        Mensch.Fahrer(kp, Vector3.Right, true, Mensch.Gelb, Mensch.HelmGelb, 1);
        var last = Exemplar.Stelle(Sattelzug.Modell(), this, new Vector3(-22, 0, -43.1f));
        last.Teile["ladung"].Visible = false; // im Spiel sitzt dort ein echter Container mit Gestaltung und Nummer
        lager.Setze(Containerlager.Typ.Normal40, new Transform3D(new Basis(Vector3.Up, Mathf.Pi), new Vector3(-22, 0, -43.1f) + Sattelzug.Ladepunkt), 8, 0.37f);
        Mensch.Fahrer(last, Vector3.Right, true, Mensch.Blau, Mensch.HelmWeiss, 1);
        Mensch.Fahrer(_zug, Vector3.Right, true, Mensch.Gelb, Mensch.HelmGelb, 0);
        // Portalhubwagen: der kleine bringt einen Container, der große steht über einer Reihe und setzt die vierte Lage
        var p3 = Exemplar.Stelle(Portalhubwagen.Modell(3), this, new Vector3(-90, 0, -21.5f), 176);
        var p4 = Exemplar.Stelle(Portalhubwagen.Modell(4), this, new Vector3(-82, 0, -38.2f), 0);
        Hubwagen = new[] { p3, p4 };
        Mensch.Fahrer(p3, Vector3.Forward, false, Mensch.Orange, Mensch.HelmGelb, 3); Mensch.Fahrer(p4, Vector3.Forward, false, Mensch.Gelb, Mensch.HelmWeiss, 0);
        foreach (var (reihe, lagen) in new[] { (-38.2f, new[] { 3, 1 }), (-42.0f, new[] { 2, 3 }) }) for (int b = 0; b < 2; b++) for (int l = 0; l < lagen[b]; l++)
            lager.Setze(Containerlager.Typ.Normal40, new Transform3D(new Basis(Vector3.Up, (l + b) % 2 * Mathf.Pi), new Vector3(-82 + b * 12.75f, l * Containerlager.Hoehe(Containerlager.Typ.Normal40), reihe)), (b * 5 + l * 3 + (reihe < -40 ? 2 : 7)) % Gestaltungen.Alle.Length, (l * 0.31f + b * 0.17f) % 1);
        for (int i = 0; i < 2; i++) { var last_ = new Containerlager { Name = "last" }; Hubwagen[i].Teile["greifrahmen"].AddChild(last_); last_.Setze(Containerlager.Typ.Normal40, new Transform3D(Basis.Identity, new Vector3(0, -Containerlager.Hoehe(Containerlager.Typ.Normal40) - 0.01f, 0)), i == 0 ? 3 : 6, 0.4f); last_.Schliesse(); _ladungen.Add(last_); }
        HubwagenUm(true);
        _fahrend.AddRange(new[] { rs, rl, kp, last, p3, p4 });
        Geraete.AddRange(Kraene.Select(k => k.Exemplar).Concat(new[] { _zug, anh, rs, mk, rl, kp, p3, p4 })); // der Sattelzug gehört einem Kunden
        foreach (var e in _fahrend) Kontakt(e);
    }

    /// <summary>Alles, was dem Terminal gehört und seine Farben trägt.</summary>
    public List<Exemplar> Geraete { get; } = new();
    public Exemplar[] Hubwagen { get; private set; } = Array.Empty<Exemplar>();
    private float _hub, _hubZiel;
    /// <summary>Hebt und senkt beide Portalhubwagen und lenkt den kleinen von der einen Kurve in die andere.</summary>
    public void HubwagenUm(bool sofort = false) { if (sofort) { _hub = _hubZiel; Hubwagenlage(); } else _hubZiel = 1 - _hubZiel; }
    private void Hubwagenlage()
    {
        float t = Mathf.SmoothStep(0, 1, _hub), last = Containerlager.Hoehe(Containerlager.Typ.Normal40);
        Portalhubwagen.Setze(Hubwagen[0], 3, Mathf.Lerp(last + 0.45f, 8.2f, t), 40, Mathf.Abs(t - 0.5f) < 0.02f ? 0 : 5.9f / (1 - 2 * t));
        Portalhubwagen.Setze(Hubwagen[1], 4, Mathf.Lerp(11.4f, last * 4 + 0.02f, t), 40);
    }

    private Containerlager _lager = null!;

    public int Container => _lager.Anzahl + _ladungen.Sum(l => l.Anzahl);
    /// <summary>Klein, mittel, groß von West nach Ost.</summary>
    public static readonly float[] KranX = { -54, Mass.KranX, 28 };
    public Kran[] Kraene { get; } = new Kran[3];
    public Kran Kran => Kraene[1];
    public void AuslegerUm(bool sofort = false) { foreach (var k in Kraene) k.Klappe(sofort); }

    /// <summary>
    /// Ein Mast hält einen Kranz von Lampen rund um sich, in der Szene ist es eine einzige. Neben ihr würde er einen Schattenkeil über den halben Platz werfen.
    /// Darum steht er auf einer eigenen Ebene, die das Mastlicht beim Schatten auslässt. Die Sonne wirft seinen Schatten weiter.
    /// </summary>
    public const uint MastEbene = 1u << 10;

    private void Kleinteile()
    {
        foreach (var o in Masten) foreach (var n in Stufen(Zubehoer.Mast, o, "Lichtmast", 60, 200).GetChildren()) if (n is MeshInstance3D m) m.Layers = MastEbene;
        var wand = Zubehoer.Leitwand().Netz(Stoffe.Lack);
        for (int i = 0; i < 5; i++) Stelle(wand, new Vector3(-6.2f, 0, -51.0f - i * 3.06f), 0.6f * (i % 3 - 1));
        for (int i = 0; i < 4; i++) Stelle(wand, new Vector3(69.5f + 0.05f * i, 0, -53.6f - i * 3.05f), 1);
        var kegel = Zubehoer.Leitkegel().Netz(Stoffe.Lack);
        foreach (var (x, z) in new[] { (55.0f, -23.0f), (55.2f, -26.1f), (55.1f, -29.0f), (58.2f, -29.6f), (61.0f, -29.2f), (61.2f, -25.9f), (60.9f, -22.6f), (-24.6f, -36.0f), (-37.9f, -36.1f) }) Stelle(kegel, new Vector3(x, 0, z), x * 37);
        // Ersatzgreifer und Geschirr auf der Sperrfläche
        var bock = new Werkstueck { Farbe = Farben.Rahmen, Schmutz = 0.7f };
        foreach (float x in new[] { -4.5f, 4.5f }) { bock.Quader(x - 0.12f, x + 0.12f, 0.55f, 0.75f, -1.1f, 1.1f, 0.01f); foreach (int s in new[] { -1, 1 }) bock.Traeger(new(x, 0.6f, s * 0.85f), new(x, 0, s * 1.05f), 0.16f, 0.16f, 0.01f); }
        Stelle(bock.Netz(Stoffe.Lack), new Vector3(61.2f, 0, -59.0f), 3);
        Stelle(Bruecke.Greifrahmen(0).Netz(Stoffe.Lack), new Vector3(61.2f, 0.63f, -59.0f), 3);
        Stelle(Zubehoer.Geschirrkiste(new Color(0.20f, 0.33f, 0.45f)).Netz(Stoffe.Lack), new Vector3(57.3f, 0, -54.6f), 4);
        Stelle(Zubehoer.Geschirrkiste(new Color(0.62f, 0.42f, 0.12f)).Netz(Stoffe.Lack), new Vector3(60.4f, 0, -54.4f), -3);
        var trafo = Zubehoer.Trafohaus(); var trafoOrt = new Vector3(-46.5f, 0, -52.5f);
        Stelle(trafo.Netz(Stoffe.Lack), trafoOrt); Sicht.Fest(trafo, new Transform3D(Basis.Identity, trafoOrt));
        // Menschen: alle Haltungen, Jacken und Helme in wechselnden Farben
        void Person(string was, float x, float z, float drehung, Color jacke, Color helm, int haut) => Exemplar.Stelle(Mensch.Modell("mensch-" + was), this, new Vector3(x, 0, z), drehung, jacke, helm, Mensch.Haut[haut]);
        Person("einweisend", -27.6f, -11.4f, 70, Mensch.Orange, Mensch.HelmGelb, 0);
        Person("klemmbrett", -29.8f, -46.4f, 150, Mensch.Gelb, Mensch.HelmWeiss, 2);
        Person("funkgeraet", -29.0f, -47.3f, -30, Mensch.Orange, Mensch.HelmGelb, 1);
        Person("gehend", -33.0f, -40.0f, 95, Mensch.Gelb, Mensch.HelmBlau, 0);
        Person("einweisend", -147.5f, -23.5f, 200, Mensch.Gelb, Mensch.HelmGelb, 2);
        Person("funkgeraet", -25.6f, -52.6f, 40, Mensch.Gelb, Mensch.HelmGelb, 3);
        Person("einweisend", -103.2f, -8.6f, 150, Mensch.Orange, Mensch.HelmWeiss, 0);
        Person("klemmbrett", -44.6f, -7.2f, 60, Mensch.Orange, Mensch.HelmBlau, 1);
        Person("gehend", 40.5f, -7.4f, 170, Mensch.Gelb, Mensch.HelmGelb, 2);
        Person("funkgeraet", -72.0f, -2.6f, 180, Mensch.Rot, Mensch.HelmWeiss, 2);
        Person("stehend", -70.0f, -46.8f, 160, Mensch.Orange, Mensch.HelmGelb, 1);
        Person("funkgeraet", -83.6f, -16.6f, 200, Mensch.Gelb, Mensch.HelmWeiss, 1);
        Person("stehend", -74.4f, -34.0f, 230, Mensch.Orange, Mensch.HelmGelb, 0);
        Person("gehend", 0.5f, -7.6f, 100, Mensch.Blau, Mensch.HelmWeiss, 0);
        Person("einweisend", 66.0f, -4.2f, 100, Mensch.Orange, Mensch.HelmGelb, 3);
        Person("stehend", 236.0f, -2.8f, 180, Mensch.Gelb, Mensch.HelmGelb, 1);
        Person("stehend", 2.5f, -22.6f, 20, Mensch.Rot, Mensch.HelmGelb, 3);
        Person("gehend", 57.0f, -20.5f, -80, Mensch.Orange, Mensch.HelmWeiss, 1);
        Person("stehend", 58.6f, -56.2f, 200, Mensch.Blau, Mensch.HelmRot, 0);
        // In jeder Kabine sitzt jemand
        var helme = new[] { Mensch.HelmGelb, Mensch.HelmWeiss, Mensch.HelmBlau };
        for (int i = 0; i < 3; i++) Mensch.Fahrer(Kraene[i].Exemplar, Vector3.Back, false, i == 1 ? Mensch.Gelb : Mensch.Orange, helme[i], i);
    }

    private static readonly Vector3[] Masten = { new(51.4f, 0, -47.2f), new(-39.5f, 0, -47.6f) };

    private static ImageTexture? _fleck;
    /// <summary>Der Lichtfleck eines Scheinwerfers: in der Mitte gleichmäßig, zum Rand läuft er aus. So hat kein Kegel eine Kante.</summary>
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

    private SpotLight3D Strahler(Vector3 ort, Vector3 nach, float reichweite, float winkel, Color farbe, float kraft, Node3D? an = null, float dunst = 0.3f, float weit = 1.0f, float spiegel = 1)
    {
        var l = new SpotLight3D
        {
            SpotRange = reichweite, SpotAngle = winkel, SpotAttenuation = weit, SpotAngleAttenuation = 0.12f, LightProjector = Fleck, LightColor = farbe, ShadowEnabled = true, LightVolumetricFogEnergy = dunst, LightSize = 0, ShadowBlur = 1.6f,
            ShadowBias = 0.04f, ShadowNormalBias = 1.2f, DistanceFadeEnabled = false, LightBakeMode = Light3D.BakeMode.Disabled,
        };
        l.LookAtFromPosition(ort, nach, Mathf.Abs((nach - ort).Normalized().Y) > 0.99f ? Vector3.Forward : Vector3.Up);
        Lampe(l, kraft, an, spiegel);
        return l;
    }

    private void Beleuchtung()
    {
        // Masten: ein breiter Kegel nach unten, mit wenig Abfall. So liegt neben dem Mast nicht mehr Licht als auf halbem Weg zum nächsten
        foreach (var m in Masten.Concat(Umland.Masten)) Strahler(m + new Vector3(0, Zubehoer.MastHoehe - 0.9f, 0.7f), m + new Vector3(0, 0, 0.71f), 110, 74, Farben.LichtWarm, 7.2f, weit: 0.30f, spiegel: 40, dunst: m.X > -60 && m.X < 80 ? 0.3f : 0).ShadowCasterMask = ~MastEbene;
        foreach (var k in Kraene) Kranlicht(k);
        // Zugmaschine
        var zug = new Vector3(Mass.KranX - Zugmaschine.Lademitte, 0, Mass.SpurZ);
        foreach (int s in new[] { -1, 1 }) Strahler(zug + new Vector3(2.75f, 0.70f, s * 0.8f), zug + new Vector3(9, -0.4f, s * 1.3f), 34, 78, Farben.LichtKalt, 5.5f, dunst: 0.5f, weit: 0.35f);
        foreach (int s in new[] { -1, 1 }) Lampe(new OmniLight3D { Position = zug + new Vector3(Zugmaschine.Lademitte - 6.33f, 0.85f, s * 0.92f), OmniRange = 4, LightColor = Farben.LichtRot }, 0.9f);
        _rundum = new OmniLight3D { Position = zug + new Vector3(1.35f, 3.31f, -0.54f), OmniRange = 11, LightColor = Farben.LichtGelb, OmniAttenuation = 1.4f };
        AddChild(_rundum);
        if (Feeder != null) Schiffslicht(Feeder, Schiffe.Klein);
        if (Riese != null) Schiffslicht(Riese, Schiffe.Gross);
        // Fahrzeuge: je ein Kegel für beide Scheinwerfer
        // Vor jedem Kühler liegt etwas weiches Licht, sonst beginnt der Kegel wie abgeschnitten
        foreach (var e in _fahrend.Append(_zug)) { var p = (e.Punkt("lampe_vorn_links") + e.Punkt("lampe_vorn_rechts")) / 2; var v = e.GlobalTransform.Basis.X; if (e == _zug) p = zug + new Vector3(2.75f, 0.7f, 0); Lampe(new OmniLight3D { Position = p + v * 1.5f + Vector3.Up * 0.4f, OmniRange = 8.5f, OmniAttenuation = 0.7f, LightColor = Farben.LichtKalt, LightVolumetricFogEnergy = 0, LightSpecular = 0.15f }, 0.75f); }
        // Der Portalhubwagen trägt den Container zwischen seinen Lampen. Er bekommt je Seite einen Kegel, sonst säße das Licht im Container
        foreach (var e in _fahrend.Where(e => e.Modell.Id.StartsWith("portalhubwagen"))) foreach (string q in new[] { "links", "rechts" }) { var p = e.Punkt("lampe_vorn_" + q); var v = e.GlobalTransform.Basis.X; Strahler(p + v * 0.35f, p + v * 9 + Vector3.Down * (p.Y + 0.4f), 32, 58, Farben.LichtKalt, 2.6f, dunst: 0.15f, weit: 0.35f); }
        foreach (var e in _fahrend.Where(e => !e.Modell.Id.StartsWith("portalhubwagen"))) { var p = (e.Punkt("lampe_vorn_links") + e.Punkt("lampe_vorn_rechts")) / 2; var v = e.GlobalTransform.Basis.X; p += v * 0.25f + Vector3.Up * (Mathf.Min(p.Y, 0.95f) - p.Y); Strahler(p + v * 0.6f, p + v * 5 + Vector3.Down * (p.Y + 0.6f), 32, 72, Farben.LichtKalt, 4, dunst: 0.2f, weit: 0.35f); }
        Lampe(new OmniLight3D { Position = new Vector3(-47.25f, 2.35f, -50.75f), OmniRange = 7, LightColor = Farben.LichtWarm }, 1.6f);
        Lampe(new OmniLight3D { Position = new Vector3(2.7f, 27.2f - 2.62f, -2.55f), OmniRange = 2.6f, LightColor = Farben.LichtWarm, LightVolumetricFogEnergy = 0 }, 0.7f, _mobil.Teile["oberwagen"]); // Kabine des Mobilkrans
    }

    /// <summary>Flutlicht vom Deckshaus nach vorn und hinten, Licht an den Wohndecks und auf der Back.</summary>
    private void Schiffslicht(Exemplar schiff, Schiffe.Riss r)
    {
        float g = r.L > 300 ? 2.2f : 1, oben = r.D + r.Decks * 2.8f + 3.4f, l = r.HausLang / 2 + 0.6f;
        foreach (int s in new[] { -1, 1 })
        {
            Strahler(new(r.Haus + l, oben, s * r.HausBreit * 0.4f), new(r.Haus + l + 38 * g, r.D + 14 * g, s * r.B * 0.3f), 85 * g, 50, Farben.LichtKalt, 34, schiff, 0.3f);
            Strahler(new(r.Haus - l, oben, s * r.HausBreit * 0.4f), new(r.Haus - l - 26 * g, r.D + 12 * g, s * r.B * 0.3f), 70 * g, 50, Farben.LichtKalt, 26, schiff, 0.3f);
            Lampe(new OmniLight3D { Position = new(r.Haus, r.D + 9, s * (r.B / 2 + 3.5f)), OmniRange = 19 * Mathf.Sqrt(g), OmniAttenuation = 1.1f, LightColor = Farben.LichtWarm, LightVolumetricFogEnergy = 0.2f }, 3.0f * g, schiff);
        }
        float mx = Mathf.Lerp(r.VorX, r.L / 2, 0.35f);
        Strahler(new(mx - 1, r.D + r.Back + 8, 0), new(mx + 5, r.D + r.Back - 1.2f, 0), 26 * g, 62, Farben.LichtWarm, 12, schiff, 0.2f);
        // Lampen an den Laschbrücken, sonst liegt die Ladung nachts im Schwarzen
        for (int f = 1; f < r.Felder.Length; f += g > 2 ? 4 : 2) foreach (int s in new[] { -1, 1 })
            Lampe(new OmniLight3D { Position = new(r.Felder[f] - 6.6f, r.D + r.Luke + (g > 2 ? 9 : 4), s * (r.B / 2 + 2.2f)), OmniRange = g > 2 ? 19.5f : 13, OmniAttenuation = 0.9f, LightColor = f % 8 == 1 ? Farben.LichtWarm : Farben.LichtKalt, LightVolumetricFogEnergy = 0, LightSpecular = 0.2f }, g > 2 ? 1.7f : 1.3f, schiff);
        // Heck: Licht auf dem Festmacherdeck
        Lampe(new OmniLight3D { Position = new(-r.L / 2 - 4.5f, r.D + 2.0f, 0), OmniRange = 11 * g, OmniAttenuation = 1.0f, LightColor = Farben.LichtWarm, LightVolumetricFogEnergy = 0, LightSpecular = 0.2f }, 3.2f * g, schiff, 0.4f);
        if (g < 2) return;
        foreach (float x in new[] { 212f, 330f }) { Lampe(new OmniLight3D { Position = new(x, 17, -18), OmniRange = 46, OmniAttenuation = 0.9f, LightColor = Farben.LichtKalt, LightVolumetricFogEnergy = 0 }, 7); if (x > 300) foreach (float z in new[] { 14f, 46f }) Strahler(new(x, Kranmass.Gross.TraegerU - 1, z), new(x, 0, z + 1), 75, 52, Farben.LichtKalt, 60); }
    }

    /// <summary>Lampen einer Brücke: unter dem Portal, am Ausleger, an der Katze, dazu Licht auf Bock und Beine.</summary>
    private void Kranlicht(Kran k)
    {
        var m = k.Bau;
        float f = m.PortalU / 14.6f, h = m.Schiene / 43f;
        foreach (int s in new[] { -1, 1 })
            foreach (float z in new[] { -8f, 7f }) Strahler(new(s * 8.0f, m.PortalU - 0.4f, z), new(s * 2.5f, 0, z * 0.9f), 32 * f, 60, Farben.LichtKalt, 4.2f * f * f, k, dunst: 0.05f, weit: 0.5f, spiegel: 3.1f);
        for (float z = 10; z < m.Ausleger - 4; z += 20) Strahler(new(0, m.TraegerU - m.GelenkY - 0.5f, z), new(0, -40, z + 1), 66 * h, 44, Farben.LichtKalt, 30 * h * h, k.Ausleger, dunst: 0.10f);
        Strahler(new(0, -0.6f, 1.6f), new(0, -36, 0), 50 * h, 26, Farben.LichtKalt, 34 * h * h, k.Katze, 0.15f);
        Strahler(new(0, m.Kopf + 1.2f, -Kranmass.HalbSpur - 3f), new(0, m.SpitzeY, 10), 60, 40, Farben.LichtWarm, 55, k);
        foreach (int s in new[] { -1, 1 }) Strahler(new(s * 7.5f, m.PortalO + 0.6f, 10), new(s * 9.0f, m.Kopf, 15), 44, 38, Farben.LichtWarm, 18, k, 0.2f);
        // Licht am Laufsteg des Auslegers und unter dem Träger, damit der Ausleger nachts Form behält
        for (float z = 6; z < m.Ausleger; z += 17) foreach (int s in new[] { -1, 1 }) Lampe(new OmniLight3D { Position = new(s * (m.TraegerX + 4.2f), m.Oben + 2.6f, z), OmniRange = 13.5f, OmniAttenuation = 0.8f, LightColor = Farben.LichtWarm, LightVolumetricFogEnergy = 0, LightSpecular = 0.2f }, 1.5f, k.Ausleger);
        foreach (int s in new[] { -1, 1 }) Lampe(new OmniLight3D { Position = new(s * (m.RadX + 4), m.Kopf * 0.62f, -Kranmass.HalbSpur - 3), OmniRange = 19.5f, OmniAttenuation = 0.9f, LightColor = Farben.LichtWarm, LightVolumetricFogEnergy = 0, LightSpecular = 0.2f }, 1.6f, k);
        Lampe(new OmniLight3D { Position = Bruecke.Sitz(m) + new Vector3(0, 1.4f, 0), OmniRange = 3.5f, LightColor = Farben.LichtWarm }, 1.2f, k.Katze);
    }

    private OmniLight3D _rundum = null!;
    private Exemplar _zug = null!;
    private float _dunkel;

    public override void _Process(double delta)
    {
        if (_hub != _hubZiel) { _hub = Mathf.MoveToward(_hub, _hubZiel, (float)delta / 9); Hubwagenlage(); }
        if (_rundum == null) return;
        float t = Time.GetTicksMsec() / 1000f;
        RenderingServer.GlobalShaderParameterSet("uhr", t % 3600);
        _rundum.LightEnergy = (0.25f + 2.2f * _dunkel) * Mathf.SmoothStep(0.80f, 0.95f, Mathf.Sin(t % 3600 * 5.2f + 1.3f));
    }


    public void Lampe(Light3D licht, float kraft, Node3D? an = null, float spiegel = 1)
    {
        // Jede Lampe, die weiter als ein paar Meter reicht, wirft Schatten. Sonst scheint sie durch Container
        if (licht is OmniLight3D { OmniRange: > 9 }) { licht.ShadowEnabled = true; licht.ShadowBias = 0.05f; licht.ShadowNormalBias = 1.5f; }
        (an ?? this).AddChild(licht);
        _lampen.Add((licht, kraft));
        if (licht is OmniLight3D { OmniRange: > 9 } o && kraft >= 1) Sicht.Lampen.Add(new(licht, Vector3.Zero, Vector3.Down, -1, licht.LightColor, kraft * spiegel * 26));
        if (licht is SpotLight3D s && kraft * spiegel > 12) Sicht.Lampen.Add(new(licht, Vector3.Zero, Vector3.Forward, Mathf.Cos(Mathf.DegToRad(s.SpotAngle)), licht.LightColor, kraft * spiegel * 9));
    }

    public void Lichter(float an, float dunkel)
    {
        _dunkel = dunkel; Stoffe.Wasser.SetShaderParameter("lampen_an", an);
        foreach (var (l, k) in _lampen) { l.LightEnergy = k * an; l.Visible = an > 0.01f; }
    }
}
