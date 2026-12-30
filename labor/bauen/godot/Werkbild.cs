using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Portsim.Labor.Bauen;

namespace Portsim.Labor.Bild;

/// <summary>
/// Zeichnet, was gebaut ist. Jedes Bauwerk hat einen eigenen Knoten im Bild, der allein aus dem Bauwerk und dem Boden entsteht.
/// Dieselben Funktionen zeichnen auch die Vorschau: Was vor dem Klick zu sehen ist, ist deshalb dieselbe Form wie danach.
/// </summary>
public partial class Werkbild : Node3D
{
    private Haupt _haupt = null!;
    private Karte _karte = null!;
    private readonly Dictionary<int, Node3D> _bilder = new();

    private static ShaderMaterial Belag(int art, float lage)
    {
        var m = new ShaderMaterial { Shader = GD.Load<Shader>("res://shader/flaeche.gdshader") };
        m.SetShaderParameter("art", art);
        m.SetShaderParameter("lage", lage);
        return m;
    }

    private static readonly Lazy<ShaderMaterial> Pflaster = new(() => Belag(1, 1)), Platz = new(() => Belag(0, 2)), Asphalt = new(() => Belag(0, 3)),
        Farbe = new(() => Belag(2, 4)), FarbeUnten = new(() => Belag(2, 2.5f));
    private static readonly Lazy<StandardMaterial3D> Fest = new(() => new StandardMaterial3D { VertexColorUseAsAlbedo = true, VertexColorIsSrgb = true, Roughness = 0.85f, MetallicSpecular = 0.3f });

    private static readonly Color StrasseGrau = new(0.085f, 0.086f, 0.088f), Weiss = new(0.80f, 0.80f, 0.77f), Gelb = new(0.78f, 0.60f, 0.10f),
        Beton = new(0.25f, 0.245f, 0.23f), PlatzGrau = new(0.16f, 0.16f, 0.165f), Mauer = new(0.36f, 0.35f, 0.33f), MauerNass = new(0.17f, 0.18f, 0.16f),
        Gummi = new(0.03f, 0.03f, 0.035f), Stahl = new(0.20f, 0.22f, 0.25f), Kiesfarbe = new(0.42f, 0.40f, 0.36f);
    private static readonly Color[] Containerfarben =
    [
        new(0.55f, 0.13f, 0.10f), new(0.10f, 0.25f, 0.45f), new(0.12f, 0.38f, 0.30f), new(0.62f, 0.38f, 0.08f), new(0.42f, 0.44f, 0.46f),
        new(0.16f, 0.17f, 0.20f), new(0.58f, 0.52f, 0.40f), new(0.36f, 0.12f, 0.28f),
    ];

    /// <summary>Beispielcontainer in den Lagern, damit man die Reihen erkennt. Im Labor gibt es keinen Betrieb.</summary>
    public bool Container { get; private set; } = true;

    public void Beginne(Haupt haupt)
    {
        _haupt = haupt;
        _karte = haupt.Karte;
        // Alle Zeichen der Bodenschrift einmal vorab, tief unter der Karte. Sonst wächst der Zeichenvorrat der Schrift mit jedem neuen Wort,
        // und aus der Ferne sieht ein Buchstabe danach einen Bildpunkt anders aus: Rückgängig wäre im Bild nicht mehr genau
        AddChild(Bodenschrift("ABCDEFGHIJKLMNOPQRSTUVWXYZÄÖÜabcdefghijklmnopqrstuvwxyzäöüß0123456789 ·×,.-–()²:!", new Vector3(0, -500, 0), Vector2.Down, 1f, Colors.White));
    }

    public void SchalteContainer()
    {
        Container = !Container;
        var z = _haupt.Bau.Jetzt;
        foreach (var r in z.Rechtecke.Values.Where(r => r.Art == Rechteckart.Containerlager)) Ersetze(z, r.Id);
    }

    // ------------------------------------------------------------------ Nach einem Befehl

    /// <summary>Welche Bilder neu entstehen müssen, wenn aus dem einen Zustand der andere wird.</summary>
    private HashSet<int> Betroffen(Zustand davor, Zustand danach, Rahmen boden)
    {
        // Straßen und Kreuzungen: genau die, deren Form sich ändert. Dieselbe Liste nimmt die Prüfung, die Flächen vergleicht
        var neu = Netzform.Geaendert(davor, danach);
        foreach (var w in danach.Alle())
        {
            if (ReferenceEquals(davor.Finde(w.Id), w)) continue;
            neu.Add(w.Id);
            if (w is Kai) foreach (var k in danach.Krane.Values.Where(k => k.Kai == w.Id)) neu.Add(k.Id);
        }
        foreach (var w in davor.Alle()) if (danach.Finde(w.Id) == null) neu.Add(w.Id);
        if (!boden.IstLeer)
        {
            foreach (var s in danach.Stuecke.Values)
                if (Rahmen.Um(Inhalt.Linie(s, danach)).Weiter(s.Halbe).Trifft(boden)) { neu.Add(s.Id); neu.Add(s.Von); neu.Add(s.Nach); }
            foreach (var f in danach.Stellflaechen.Values)
                if (Inhalt.Teile(f).Rahmen.Trifft(boden)) neu.Add(f.Id);
            var grund = danach.Boden(_karte);
            foreach (var kai in danach.Kais.Values)
                if (grund.Einfluss(kai.Id).Trifft(boden)) neu.Add(kai.Id);
        }
        return neu;
    }

    /// <summary>Was jedem Bauwerk gerade fehlt, so wie es an ihm steht. Ändert sich das durch einen Bau nebenan, wird sein Schild neu geschrieben.</summary>
    private readonly Dictionary<int, string> _fehlt = new();

    private string Fehlt(Zustand z, int id) => z.Finde(id) is null or Knoten ? "" : string.Join("\n", Regeln.Maengel(_karte, z, id)) + (z.Finde(id) is Kran k && !TraegtSchild(z, k) ? "\n(ohne Schild)" : "");

    /// <summary>
    /// Stehen zwei Krane einander im Wendekreis, trägt nur der ältere das Schild und nennt den anderen: Zwei Schilder übereinander kann niemand lesen.
    /// Fehlt dem jüngeren noch etwas anderes, behält er seines.
    /// </summary>
    private bool TraegtSchild(Zustand z, Kran k)
    {
        var fehlt = Regeln.Maengel(_karte, z, k.Id);
        if (fehlt.Count != 1) return fehlt.Count > 0;
        var eng = Inhalt.ImWendekreis(z, k);
        if (eng.Count == 0 || !eng.All(z.Krane.ContainsKey)) return true;
        foreach (int anderer in eng) if (anderer < k.Id && TraegtSchild(z, z.Krane[anderer])) return false;
        return true;
    }

    /// <param name="boden">Der Bereich, in dem sich der Boden geändert hat. Was dort liegt, bekommt neue Höhen.</param>
    public void Zeige(Zustand davor, Zustand danach, Rahmen boden)
    {
        Vorschau(null);
        var neu = Betroffen(davor, danach, boden);
        foreach (int id in neu) Ersetze(danach, id);
        // Was einem Bauwerk fehlt, kann sich ändern, ohne dass es selbst angefasst wird: Eine Straße schließt an, ein Lager rückt in den Wendekreis
        foreach (var w in danach.Alle())
            if (w is not Knoten && !neu.Contains(w.Id) && Fehlt(danach, w.Id) != _fehlt.GetValueOrDefault(w.Id, "")) Ersetze(danach, w.Id);
    }

    private Node3D? _schau;
    private readonly List<Node3D> _versteckt = new();

    private static readonly Lazy<ShaderMaterial> Fehlrot = new(() =>
    {
        var m = new ShaderMaterial { Shader = GD.Load<Shader>("res://shader/vorschau.gdshader") };
        m.SetShaderParameter("farbe", new Color(1f, 0.16f, 0.10f, 1f));
        // Knapp unter dem Asphalt: Jede Straße, die bleibt oder neu entsteht, deckt das Rot zu
        m.SetShaderParameter("lage", 2.75f);
        return m;
    });

    /// <summary>
    /// Zeigt, was ein Plan bewirken würde: Das Neue und Geänderte steht da wie nach dem Klick, das Alte ist solange ausgeblendet.
    /// Es sind dieselben Bilder wie nach dem Bau. Mit null ist wieder der echte Stand zu sehen.
    /// </summary>
    /// <param name="abriss">
    /// Beim Abreißen bleibt stehen, was wegfällt: Es wird rot getönt, nicht ausgeblendet. Straßen und Kreuzungen sind anders:
    /// Von ihnen steht da, was nach dem Klick dasteht, und darunter liegt rot die Fläche von vorher. Rot ist deshalb genau der Belag, der fehlen wird.
    /// </param>
    public void Vorschau(Plan? plan, Rahmen? boden = null, bool abriss = false)
    {
        if (_schau != null) { RemoveChild(_schau); _schau.QueueFree(); _schau = null; }
        foreach (var v in _versteckt) v.Visible = true;
        _versteckt.Clear();
        if (plan?.Danach == null) return;
        AddChild(_schau = new Node3D());
        var netz = Netzform.Geaendert(plan.Davor, plan.Danach);
        foreach (int id in Betroffen(plan.Davor, plan.Danach, boden ?? Rahmen.Leer))
        {
            var w = plan.Danach.Finde(id);
            if (w == null && abriss && !netz.Contains(id)) continue;
            if (_bilder.TryGetValue(id, out var alt)) { alt.Visible = false; _versteckt.Add(alt); }
            var bild = w == null ? null : Baue(plan.Danach, w, true);
            if (bild != null) _schau.AddChild(bild);
        }
        if (!abriss) return;
        var wechsel = Netzform.Wechsel(plan.Davor, plan.Danach);
        if (wechsel.Alt.Count == 0) return;
        var grund = plan.Davor.Boden(_karte);
        var rot = new Netz();
        foreach (var teil in wechsel.Alt) Flach(rot, grund, teil, Colors.White);
        _schau.AddChild(Knoten3D((rot, Fehlrot.Value)));
    }

    private readonly List<MeshInstance3D> _getoent = new();
    private readonly Dictionary<int, ShaderMaterial> _toene = new();

    /// <summary>
    /// Tönt die Bilder dieser Bauwerke rot, mit allem, was dazugehört: Haufen, Container, Kran, Mauer.
    /// Mit null ist die Tönung wieder weg. Die Tönung liegt knapp über der Schicht, zu der die Fläche gehört, und damit unter allem, was darauf steht.
    /// </summary>
    public void Toene(IEnumerable<int>? werke)
    {
        foreach (var m in _getoent) if (IsInstanceValid(m)) m.MaterialOverlay = null;
        _getoent.Clear();
        if (werke == null) return;
        foreach (int id in werke)
        {
            if (!_bilder.TryGetValue(id, out var bild)) continue;
            foreach (var m in bild.FindChildren("*", "MeshInstance3D", true, false).OfType<MeshInstance3D>())
            {
                // Flächen am Boden liegen in Schichten übereinander. Die Tönung nimmt die Schicht ihrer Fläche, ein Körper hat keine
                float lage = m.Mesh?.SurfaceGetMaterial(0) is ShaderMaterial flach ? flach.GetShaderParameter("lage").AsSingle() + 0.3f : 0;
                int schluessel = Mathf.RoundToInt(lage * 10);
                if (!_toene.TryGetValue(schluessel, out var ton))
                {
                    ton = new ShaderMaterial { Shader = GD.Load<Shader>("res://shader/vorschau.gdshader") };
                    ton.SetShaderParameter("farbe", new Color(1f, 0.16f, 0.10f, 0.50f));
                    ton.SetShaderParameter("lage", lage);
                    _toene[schluessel] = ton;
                }
                m.MaterialOverlay = ton;
                _getoent.Add(m);
            }
        }
    }

    private void Ersetze(Zustand z, int id)
    {
        if (_bilder.Remove(id, out var alt)) { RemoveChild(alt); alt.QueueFree(); }
        _fehlt.Remove(id);
        var w = z.Finde(id);
        if (w == null) return;
        var bild = Baue(z, w, true);
        if (bild == null) return;
        string fehlt = Fehlt(z, id);
        if (fehlt.Length > 0) _fehlt[id] = fehlt;
        _bilder[id] = bild;
        AddChild(bild);
    }

    // ------------------------------------------------------------------ Ein Bauwerk zeichnen

    /// <param name="schrift">Namen und Hinweise dazu. Die Vorschau zeigt sie selbst am Zeiger.</param>
    public Node3D? Baue(Zustand z, IWerk w, bool schrift) => w switch
    {
        Stueck s => Strasse(z, s, schrift),
        Knoten k => Kreuzung(z, k),
        Kai k => Kaimauer(z, k, schrift),
        Terminal t => Terminalflaeche(z, t, schrift),
        Rechteck r => Rechteckbild(z, r, schrift),
        Stellflaeche f => Stellbild(z, f, schrift),
        Kran k => Kranbild(z, k, schrift),
        _ => null,
    };

    private static Vector2 F(P p) => new(p.X / 1000f, p.Y / 1000f);
    private static Vector2 F(V v) => new((float)v.X, (float)v.Y);
    private static Vector2 Links(Vector2 d) => new(-d.Y, d.X);
    private Vector3 Auf(Boden b, Vector2 p, float ueber = 0) => new(p.X, b.Hoehe(new P(Mathf.RoundToInt(p.X * 1000), Mathf.RoundToInt(p.Y * 1000))) / 1000f + ueber, -p.Y);
    private static Vector3 Eben(Vector2 p, float hoehe) => new(p.X, hoehe, -p.Y);

    private static Node3D Knoten3D(params (Netz Netz, Material Material)[] teile)
    {
        var knoten = new Node3D();
        foreach (var (netz, material) in teile)
        {
            var mesh = netz.Baue(material);
            if (mesh == null) continue;
            knoten.AddChild(new MeshInstance3D { Mesh = mesh, CastShadow = material is ShaderMaterial ? GeometryInstance3D.ShadowCastingSetting.Off : GeometryInstance3D.ShadowCastingSetting.On });
        }
        return knoten;
    }

    /// <summary>Schrift, die flach auf dem Boden liegt. oben ist die Richtung, in die die Buchstaben nach oben zeigen.</summary>
    private static Label3D Bodenschrift(string text, Vector3 ort, Vector2 oben, float hoehe, Color farbe)
    {
        var schrift = new Label3D
        {
            // Der Rand in der Farbe der Schrift macht die Buchstaben kräftiger: Dünne Striche verschwinden aus der Ferne
            Text = text, FontSize = 96, PixelSize = hoehe / 96f, Modulate = farbe, OutlineModulate = farbe, OutlineSize = 7, Shaded = false, DoubleSided = false,
            Position = ort + Vector3.Up * 0.22f, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
            // Aus der Ferne ist die Schrift kleiner als fünf Bildpunkte und nicht mehr zu lesen. Dann entfällt sie, statt zu flimmern
            VisibilityRangeEnd = hoehe * 220,
        };
        // Liegend zeigt die Oberkante der Schrift nach Norden (-Z). Danach um die Hochachse drehen, bis sie nach „oben“ zeigt.
        schrift.Basis = new Basis(Vector3.Up, Mathf.Atan2(-oben.X, oben.Y)) * new Basis(Vector3.Right, -Mathf.Pi / 2);
        return schrift;
    }

    /// <summary>Ein Hinweis, der über dem Bauwerk schwebt und immer zum Betrachter zeigt.</summary>
    private static Label3D Schild(string text, Vector3 ort) => new()
    {
        Text = "!  " + text, FontSize = 30, PixelSize = 0.00052f, FixedSize = true, Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, NoDepthTest = true,
        Modulate = new Color(1, 0.86f, 0.35f), OutlineModulate = new Color(0.08f, 0.06f, 0.02f, 0.95f), OutlineSize = 10, Position = ort, Width = 620,
        AutowrapMode = TextServer.AutowrapMode.WordSmart, RenderPriority = 5,
    };

    // ------------------------------------------------------------------ Straßen

    /// <summary>Ein Dreieck am Boden. Ist es groß, wird es geteilt, damit es dem Boden folgt.</summary>
    private void Flach(Netz netz, Boden boden, Vector2 a, Vector2 b, Vector2 c, Color farbe, int tiefe = 0)
    {
        float ab = a.DistanceSquaredTo(b), bc = b.DistanceSquaredTo(c), ca = c.DistanceSquaredTo(a), lang = Mathf.Max(ab, Mathf.Max(bc, ca));
        if (lang <= 36 || tiefe >= 7) { netz.Dreieck(Auf(boden, a), Auf(boden, b), Auf(boden, c), farbe, Vector3.Up); return; }
        if (lang == ab) { Vector2 m = (a + b) / 2; Flach(netz, boden, a, m, c, farbe, tiefe + 1); Flach(netz, boden, m, b, c, farbe, tiefe + 1); }
        else if (lang == bc) { Vector2 m = (b + c) / 2; Flach(netz, boden, a, b, m, farbe, tiefe + 1); Flach(netz, boden, a, m, c, farbe, tiefe + 1); }
        else { Vector2 m = (c + a) / 2; Flach(netz, boden, a, b, m, farbe, tiefe + 1); Flach(netz, boden, m, b, c, farbe, tiefe + 1); }
    }

    /// <summary>Ein Teil einer Kreuzung oder Straße, als Fächer ab seiner ersten Ecke.</summary>
    private void Flach(Netz netz, Boden boden, V[] teil, Color farbe)
    {
        for (int i = 1; i + 1 < teil.Length; i++) Flach(netz, boden, F(teil[0]), F(teil[i]), F(teil[i + 1]), farbe);
    }

    private void Flach(Netz netz, Boden boden, IReadOnlyList<P> teil, Color farbe)
    {
        for (int i = 1; i + 1 < teil.Count; i++) Flach(netz, boden, F(teil[0]), F(teil[i]), F(teil[i + 1]), farbe);
    }

    /// <summary>Mehrere Teile, die sich überlappen dürfen, als eine Fläche ohne doppelte Stellen. Für durchscheinende Farben, die sonst fleckig würden.</summary>
    private static List<Vector2[]> Vereint(IEnumerable<V[]> teile)
    {
        var fertig = new List<Vector2[]>();
        foreach (var teil in teile)
        {
            var neu = teil.Select(F).ToArray();
            if (neu.Length < 3) continue;
            if (Geometry2D.IsPolygonClockwise(neu)) Array.Reverse(neu);
            for (bool weiter = true; weiter;)
            {
                weiter = false;
                for (int i = fertig.Count - 1; i >= 0; i--)
                {
                    var aussen = Geometry2D.MergePolygons(neu, fertig[i]).Where(v => !Geometry2D.IsPolygonClockwise(v)).ToList();
                    if (aussen.Count != 1) continue;
                    neu = aussen[0];
                    fertig.RemoveAt(i);
                    weiter = true;
                }
            }
            fertig.Add(neu);
        }
        return fertig;
    }

    private void Vereinigt(Netz netz, Boden boden, IEnumerable<V[]> teile, Color farbe)
    {
        foreach (var f in Vereint(teile))
        {
            var d = Geometry2D.TriangulatePolygon(f);
            for (int i = 0; i + 2 < d.Length; i += 3) Flach(netz, boden, f[d[i]], f[d[i + 1]], f[d[i + 2]], farbe);
        }
    }

    /// <summary>Eine Linie aus Farbe am Boden, an Knicken auf Gehrung.</summary>
    private void Strich(Netz netz, Boden boden, IReadOnlyList<Vector2> p, float breite, Color farbe, float strich = 0, float luecke = 0)
    {
        if (p.Count < 2) return;
        var quer = new Vector2[p.Count];
        for (int i = 0; i < p.Count; i++)
        {
            Vector2 r = ((i + 1 < p.Count ? p[i + 1] - p[i] : Vector2.Zero).Normalized() + (i > 0 ? p[i] - p[i - 1] : Vector2.Zero).Normalized()).Normalized();
            if (r == Vector2.Zero) r = (p[Math.Min(i + 1, p.Count - 1)] - p[Math.Max(0, i - 1)]).Normalized();
            quer[i] = Links(r) * breite / 2;
        }
        float weg = 0;
        for (int i = 0; i + 1 < p.Count; i++)
        {
            float lang = p[i].DistanceTo(p[i + 1]);
            if (lang < 0.005f) continue;
            if (strich > 0)
            {
                float takt = strich + luecke;
                for (float anfang = Mathf.Floor(weg / takt) * takt; anfang < weg + lang; anfang += takt)
                {
                    float t0 = (Mathf.Max(anfang, weg) - weg) / lang, t1 = (Mathf.Min(anfang + strich, weg + lang) - weg) / lang;
                    if (t1 - t0 < 0.001f) continue;
                    Vector2 a = p[i].Lerp(p[i + 1], t0), b = p[i].Lerp(p[i + 1], t1), qa = quer[i].Lerp(quer[i + 1], t0), qb = quer[i].Lerp(quer[i + 1], t1);
                    netz.Viereck(Auf(boden, a - qa), Auf(boden, a + qa), Auf(boden, b + qb), Auf(boden, b - qb), farbe, Vector3.Up);
                }
            }
            else
            {
                int teile = Mathf.Clamp(Mathf.CeilToInt(lang / 4), 1, 60);
                for (int t = 0; t < teile; t++)
                {
                    float t0 = t / (float)teile, t1 = (t + 1) / (float)teile;
                    Vector2 a = p[i].Lerp(p[i + 1], t0), b = p[i].Lerp(p[i + 1], t1), qa = quer[i].Lerp(quer[i + 1], t0), qb = quer[i].Lerp(quer[i + 1], t1);
                    netz.Viereck(Auf(boden, a - qa), Auf(boden, a + qa), Auf(boden, b + qb), Auf(boden, b - qb), farbe, Vector3.Up);
                }
            }
            weg += lang;
        }
    }

    /// <summary>
    /// Der Belag zwischen den gekürzten Straßen und die Linien darauf. Die Form rechnet der Kern (<see cref="Netzform"/>),
    /// damit Bild, Prüfung und Abrissvorschau dieselbe Fläche meinen.
    /// </summary>
    private Node3D? Kreuzung(Zustand z, Knoten k)
    {
        var form = z.Form.Form(k.Id);
        if (form.Teile.Count == 0 && form.Linien.Count == 0) return null;
        var boden = z.Boden(_karte);
        var belag = new Netz();
        var farbe = new Netz();
        foreach (var teil in form.Teile) Flach(belag, boden, teil, StrasseGrau);
        foreach (var linie in z.Form.Sichtlinien(k.Id))
            Strich(farbe, boden, linie.Punkte.Select(F).ToList(), (float)linie.Breite, Weiss, linie.Gestrichelt ? 1.0f : 0, linie.Gestrichelt ? 1.0f : 0);
        return Knoten3D((belag, Asphalt.Value), (farbe, Farbe.Value));
    }

    /// <summary>Ein Band entlang des Verlaufs, von links bis rechts der Mitte (positiv ist links). Mit strich und luecke wird es gestrichelt.</summary>
    private void Band(Netz netz, Boden boden, List<(Vector2 Ort, Vector2 Richtung, float Weg)> verlauf, float von, float bis, Color farbe, float strich = 0, float luecke = 0,
        float endeVon = float.NaN, float endeBis = float.NaN)
    {
        // Wo die Striche enden. Ohne Angabe an den Enden des Verlaufs
        if (float.IsNaN(endeVon)) endeVon = verlauf[0].Weg;
        if (float.IsNaN(endeBis)) endeBis = verlauf[^1].Weg;
        for (int i = 0; i + 1 < verlauf.Count; i++)
        {
            var (p, rp, wp) = verlauf[i];
            var (q, rq, wq) = verlauf[i + 1];
            if (strich > 0)
            {
                // Jeder Strich liegt genau an seiner Stelle des Wegs, gleich wo das Stück beginnt oder wie es unterteilt ist
                float takt = strich + luecke;
                if (wq - wp < 1e-4f) continue;
                for (float anfang = Mathf.Floor(wp / takt) * takt; anfang < wq; anfang += takt)
                {
                    float w0 = Mathf.Max(anfang, wp), w1 = Mathf.Min(anfang + strich, wq);
                    if (w1 - w0 < 0.01f) continue;
                    // Schneidet das Ende des Stücks einen Strich auf weniger als die Hälfte, entfällt er: Vor einer Kreuzung liegt kein Krümel
                    if (Mathf.Min(anfang + strich, endeBis) - Mathf.Max(anfang, endeVon) < strich / 2) continue;
                    float t0 = (w0 - wp) / (wq - wp), t1 = (w1 - wp) / (wq - wp);
                    Vector2 o0 = p.Lerp(q, t0), o1 = p.Lerp(q, t1), l0 = Links(rp.Lerp(rq, t0).Normalized()), l1 = Links(rp.Lerp(rq, t1).Normalized());
                    netz.Viereck(Auf(boden, o0 + l0 * von), Auf(boden, o0 + l0 * bis), Auf(boden, o1 + l1 * bis), Auf(boden, o1 + l1 * von), farbe, Vector3.Up);
                }
                continue;
            }
            Vector2 a = p + Links(rp) * von, b = p + Links(rp) * bis, c = q + Links(rq) * bis, d = q + Links(rq) * von;
            netz.Viereck(Auf(boden, a), Auf(boden, b), Auf(boden, c), Auf(boden, d), farbe, Vector3.Up);
        }
    }

    /// <summary>Die Mittellinie eines Stücks zwischen seinen beiden Kreuzungen.</summary>
    private static List<(Vector2 Ort, Vector2 Richtung, float Weg)> Zwischen(Zustand z, Stueck s) =>
        z.Form.Mittellinie(s).Select(m => (F(m.Ort), F(m.Richtung), (float)m.Weg)).ToList();

    /// <summary>Die Kreuzung, auf deren Fläche dieser Punkt liegt, oder 0. Eine Kreuzung hat mindestens drei Arme.</summary>
    public static int KreuzungBei(Zustand z, P p) => z.Form.KreuzungBei(p);

    private Node3D? Strasse(Zustand z, Stueck s, bool schrift)
    {
        var boden = z.Boden(_karte);
        var verlauf = Zwischen(z, s);
        if (verlauf.Count < 2) return null;
        float halb = s.Halbe / 1000f;
        var belag = new Netz();
        var farbe = new Netz();
        // Fahrbahn in zwei Hälften, damit sie auch quer dem Boden folgt
        Band(belag, boden, verlauf, -halb, 0, StrasseGrau);
        Band(belag, boden, verlauf, 0, halb, StrasseGrau);
        // Für Striche einen feineren Verlauf, sonst passt die Strichlänge nicht
        var fein = new List<(Vector2 Ort, Vector2 Richtung, float Weg)>();
        for (int i = 0; i + 1 < verlauf.Count; i++)
            for (int t = 0; t < 3; t++)
                fein.Add((verlauf[i].Ort.Lerp(verlauf[i + 1].Ort, t / 3f), verlauf[i].Richtung.Lerp(verlauf[i + 1].Richtung, t / 3f).Normalized(), Mathf.Lerp(verlauf[i].Weg, verlauf[i + 1].Weg, t / 3f)));
        fein.Add(verlauf[^1]);
        float rand = Stueck.Rand(s.Typ) / 1000f;
        // Bleibt zwischen zwei Kreuzungen nur ein Stummel, hat er keine eigenen Randlinien: Sie wären Krümel im Belag
        if (verlauf[^1].Weg - verlauf[0].Weg >= 2.5f)
        {
            Band(farbe, boden, verlauf, halb - rand - 0.15f, halb - rand, Weiss);
            Band(farbe, boden, verlauf, -halb + rand, -halb + rand + 0.15f, Weiss);
        }
        // Zwischen zwei Kreuzungen, die zu einer Form gehören, liegt nur Belag: keine Mittelstriche, keine Pfeile, keine Haltelinien
        // Die durchgehende Straße behält ihre Mittelstriche, auch über die Kreuzung hinweg: So bleibt keine große leere Fläche, und man sieht, wer durchfährt
        bool innen = z.Form.IstInnen(s);
        Arm? vorn = z.Form.ArmVon(s, true), hinten = z.Form.ArmVon(s, false);
        bool durchVorn = vorn is { Durch: true } && z.Form.Form(s.Von).Kreuzung, durchHinten = hinten is { Durch: true } && z.Form.Form(s.Nach).Kreuzung;
        switch (innen && !(durchVorn && durchHinten) ? 0 : s.Typ)
        {
            case Strassentyp.ZweiSpuren:
            {
                var striche = fein;
                if (durchVorn || durchHinten)
                {
                    striche = new List<(Vector2 Ort, Vector2 Richtung, float Weg)>();
                    if (durchVorn)
                        for (double w = 0; w < vorn!.Schnitt - 0.05; w += 1)
                        {
                            var (ort, richtung) = vorn.Bei(w);
                            striche.Add((F(ort), F(richtung), verlauf[0].Weg - (float)(vorn.Schnitt - w)));
                        }
                    striche.AddRange(fein);
                    if (durchHinten)
                        for (double w = Math.Ceiling(hinten!.Schnitt - 0.05) - 1; w >= -0.5; w -= 1)
                        {
                            var (ort, richtung) = hinten.Bei(Math.Max(0, w));
                            striche.Add((F(ort), -F(richtung), verlauf[^1].Weg + (float)(hinten.Schnitt - Math.Max(0, w))));
                        }
                }
                Band(farbe, boden, striche, -0.075f, 0.075f, Weiss, 3, 6, durchVorn ? float.NegativeInfinity : verlauf[0].Weg, durchHinten ? float.PositiveInfinity : verlauf[^1].Weg);
                break;
            }
            case Strassentyp.VierSpuren:
                Band(farbe, boden, verlauf, 0.10f, 0.25f, Weiss);
                Band(farbe, boden, verlauf, -0.25f, -0.10f, Weiss);
                Band(farbe, boden, fein, 3.425f, 3.575f, Weiss, 3, 6);
                Band(farbe, boden, fein, -3.575f, -3.425f, Weiss, 3, 6);
                break;
            case Strassentyp.Einbahn:
                // Pfeile in Fahrtrichtung, alle 28 m
                for (float ziel = Mathf.Ceil((verlauf[0].Weg - 11) / 28) * 28 + 14; ziel < verlauf[^1].Weg - 3; ziel += 28)
                {
                    var stelle = verlauf.MinBy(v => Mathf.Abs(v.Weg - ziel));
                    Vector2 r = stelle.Richtung, l = Links(r), o = stelle.Ort + stelle.Richtung * (ziel - stelle.Weg);
                    farbe.Viereck(Auf(boden, o - r * 2 - l * 0.12f), Auf(boden, o - r * 2 + l * 0.12f), Auf(boden, o + r * 0.6f + l * 0.12f), Auf(boden, o + r * 0.6f - l * 0.12f), Weiss, Vector3.Up);
                    farbe.Dreieck(Auf(boden, o + r * 0.6f - l * 0.5f), Auf(boden, o + r * 0.6f + l * 0.5f), Auf(boden, o + r * 2f), Weiss, Vector3.Up);
                }
                break;
        }
        foreach (var (knoten, ende, amAnfang) in new[] { (s.Von, verlauf[0], true), (s.Nach, verlauf[^1], false) })
        {
            var kreuzung = z.Form.Form(knoten);
            Vector2 r = amAnfang ? ende.Richtung : -ende.Richtung, l = Links(ende.Richtung), o = ende.Ort;
            float innenkante = halb - rand;
            if (kreuzung.Arme.Count == 1)
            {
                // Ein offenes Ende bleibt offen: nur ein Querstrich. An einer Einfahrt läuft der Belag weiter, dort liegt nichts quer
                if (kreuzung.Tor == null)
                    farbe.Viereck(Auf(boden, o - l * innenkante), Auf(boden, o + l * innenkante), Auf(boden, o + l * innenkante + r * 0.3f), Auf(boden, o - l * innenkante + r * 0.3f), Weiss, Vector3.Up);
            }
            else if (z.Form.ArmVon(s, amAnfang) is { Wartet: true })
            {
                // Haltelinie nur dort, wo gewartet wird: am gekürzten Ende, auf der Seite, die auf die Kreuzung zufährt
                bool einbahn = s.Typ == Strassentyp.Einbahn;
                if (einbahn && amAnfang) continue;
                float von = einbahn ? -innenkante : amAnfang ? 0.15f : -innenkante, bis = einbahn ? innenkante : amAnfang ? innenkante : -0.15f;
                farbe.Viereck(Auf(boden, o + l * von + r * 0.3f), Auf(boden, o + l * bis + r * 0.3f), Auf(boden, o + l * bis + r * 0.8f), Auf(boden, o + l * von + r * 0.8f), Weiss, Vector3.Up);
            }
        }
        var bild = Knoten3D((belag, Asphalt.Value), (farbe, Farbe.Value));
        if (schrift)
        {
            // Was der Straße fehlt, steht an ihr
            var fehlt = Regeln.Maengel(_karte, z, s.Id);
            if (fehlt.Count > 0) bild.AddChild(Schild(string.Join("\n", fehlt), Auf(boden, verlauf[verlauf.Count / 2].Ort) + Vector3.Up * 7));
        }
        return bild;
    }

    // ------------------------------------------------------------------ Kaimauer

    /// <summary>Die Mauerlinie, um ein Maß zum Land hin versetzt. An Ecken laufen die Kanten auf Gehrung zusammen.</summary>
    private static List<Vector2> Versetzt(Kai kai, float um)
    {
        var p = kai.Punkte.Select(F).ToList();
        var neu = new List<Vector2>();
        float seite = kai.LandLinks ? 1 : -1;
        for (int i = 0; i < p.Count; i++)
        {
            Vector2 n0 = i > 0 ? Links((p[i] - p[i - 1]).Normalized()) * seite : default, n1 = i + 1 < p.Count ? Links((p[i + 1] - p[i]).Normalized()) * seite : default;
            if (i == 0) neu.Add(p[i] + n1 * um);
            else if (i == p.Count - 1) neu.Add(p[i] + n0 * um);
            else neu.Add(p[i] + (n0 + n1) * um / (1 + n0.Dot(n1)));
        }
        return neu;
    }

    private Node3D Kaimauer(Zustand z, Kai kai, bool schrift)
    {
        var boden = z.Boden(_karte);
        var fest = new Netz();
        var platte = new Netz();
        var farbe = new Netz();
        var linie = Versetzt(kai, 0);
        var kante = Versetzt(kai, 0.5f);
        var hinten = Versetzt(kai, 3.2f);
        var streifenA = Versetzt(kai, 0.75f);
        var streifenB = Versetzt(kai, 1.0f);
        float oben = Lage.Kai, sohle = -Mass.Sohle / 1000f - 1;
        float seite = kai.LandLinks ? 1 : -1;
        for (int i = 0; i + 1 < linie.Count; i++)
        {
            Vector2 a = linie[i], b = linie[i + 1], r = (b - a).Normalized(), wasser = -Links(r) * seite;
            var zumWasser = new Vector3(wasser.X, 0, -wasser.Y);
            // Die Wand: oben trocken, darunter vom Wasser dunkel
            fest.Viereck(Eben(a, oben + 0.3f), Eben(b, oben + 0.3f), Eben(b, 0.6f), Eben(a, 0.6f), Mauer, zumWasser);
            fest.Viereck(Eben(a, 0.6f), Eben(b, 0.6f), Eben(b, sohle), Eben(a, sohle), MauerNass, zumWasser);
            // Die Kante: ein niedriger Bord, 30 cm hoch
            fest.Viereck(Eben(a, oben + 0.3f), Eben(b, oben + 0.3f), Eben(kante[i + 1], oben + 0.3f), Eben(kante[i], oben + 0.3f), Mauer.Lightened(0.12f), Vector3.Up);
            fest.Viereck(Eben(kante[i], oben + 0.3f), Eben(kante[i + 1], oben + 0.3f), Eben(kante[i + 1], oben), Eben(kante[i], oben), Mauer, -zumWasser);
            // Betonplatte hinter der Kante mit gelbem Strich
            platte.Viereck(Eben(kante[i], oben), Eben(kante[i + 1], oben), Eben(hinten[i + 1], oben), Eben(hinten[i], oben), Beton, Vector3.Up);
            farbe.Viereck(Eben(streifenA[i], oben), Eben(streifenA[i + 1], oben), Eben(streifenB[i + 1], oben), Eben(streifenB[i], oben), Gelb, Vector3.Up);
            // Fender an der Wand und Poller auf der Platte
            float lang = a.DistanceTo(b);
            int fender = Mathf.Max(1, Mathf.RoundToInt(lang / 12));
            for (int k = 0; k < fender; k++)
            {
                Vector2 o = a + r * (lang * (k + 0.5f) / fender);
                fest.Quader(Eben(o + wasser * 0.2f, 0.3f), new Vector3(r.X, 0, -r.Y) * 0.35f, zumWasser * 0.22f, 2.2f, Gummi);
            }
            int poller = Mathf.Max(1, Mathf.RoundToInt(lang / 18));
            for (int k = 0; k < poller; k++)
            {
                Vector2 o = a + r * (lang * (k + 0.5f) / poller) - wasser * 1.6f;
                fest.Walze(Eben(o, oben), 0.28f, 0.55f, Stahl, 8);
                fest.Walze(Eben(o, oben + 0.55f), 0.4f, 0.12f, Stahl, 8);
            }
        }
        // An beiden Enden: Wo neben dem ebenen Boden das Becken liegt, hält eine Flügelwand den Boden. Sie läuft aus, wo das Gelände die Kaihöhe erreicht.
        foreach (bool anfang in new[] { true, false })
        {
            Vector2 ende = anfang ? linie[0] : linie[^1], nachbar = anfang ? linie[1] : linie[^2];
            Vector2 hinaus = (ende - nachbar).Normalized(), land = Links((linie[anfang ? 1 : ^1] - linie[anfang ? 0 : ^2]).Normalized()) * seite;
            var nachAussen = new Vector3(hinaus.X, 0, -hinaus.Y);
            float tief = Mass.Hinterfuellung / 1000f;
            float Fuss(float d)
            {
                Vector2 p = ende + land * d + hinaus * 0.15f;
                return boden.Hoehe(new P(Mathf.RoundToInt(p.X * 1000), Mathf.RoundToInt(p.Y * 1000))) / 1000f;
            }
            for (float d = 0; d < tief; d += 1)
            {
                float d1 = Mathf.Min(tief, d + 1), f0 = Fuss(d), f1 = Fuss(d1);
                if (f0 > oben - 0.04f && f1 > oben - 0.04f) continue;
                Vector2 p = ende + land * d, q = ende + land * d1;
                fest.Viereck(Eben(p, oben + 0.3f), Eben(q, oben + 0.3f), Eben(q, Mathf.Min(f1, oben) - 0.6f), Eben(p, Mathf.Min(f0, oben) - 0.6f), f0 < 0.6f ? Mauer.Darkened(0.15f) : Mauer, nachAussen);
                fest.Viereck(Eben(p, oben + 0.3f), Eben(q, oben + 0.3f), Eben(q - hinaus * 0.5f, oben + 0.3f), Eben(p - hinaus * 0.5f, oben + 0.3f), Mauer.Lightened(0.12f), Vector3.Up);
                fest.Viereck(Eben(p - hinaus * 0.5f, oben + 0.3f), Eben(q - hinaus * 0.5f, oben + 0.3f), Eben(q - hinaus * 0.5f, oben), Eben(p - hinaus * 0.5f, oben), Mauer, -nachAussen);
            }
        }
        Beckenwand(fest, boden, kai);
        var bild = Knoten3D((fest, Fest.Value), (platte, Pflaster.Value), (farbe, Farbe.Value));
        if (schrift)
        {
            // Jeder gerade Abschnitt trägt seinen Namen: 1a, 1b und so weiter
            foreach (var a in Inhalt.Abschnitte(kai))
            {
                if (a.Laenge < 6_000) continue;
                // Die Schrift liegt im freien Streifen zwischen dem gelben Strich (bis 1 m) und dem Kran (ab 2 m hinter der Kante), in einer Lücke zwischen zwei Pollern
                Vector2 land = new Vector2(a.Land.X, a.Land.Y).Normalized(), mitte;
                // Bei ungerader Zahl sitzt ein Poller genau in der Mitte. Dann rückt die Schrift in die Lücke daneben
                int poller = Mathf.Max(1, Mathf.RoundToInt(a.Laenge / 18_000f));
                int feld = a.Laenge / poller;
                mitte = F(a.Bei(a.Laenge / 2 - (poller > 1 && poller % 2 == 1 ? feld / 2 : 0))) + land * 1.5f;
                // Kommt kein Schiff hin, steht das am Abschnitt. Die Schrift bleibt auf dem Abschnitt, notfalls kleiner
                string text = $"{a.Name}  ·  {Inhalt.Meter(a.Laenge)} m" + (a.Schiff ? "" : "  ·  kein Schiff");
                float hoch = Mathf.Min(0.9f, (poller > 1 ? feld - 1_200 : a.Laenge) / 1000f / (text.Length * 0.62f));
                bild.AddChild(Bodenschrift(text, Eben(mitte, oben), land, hoch, new Color(0.10f, 0.10f, 0.10f)));
            }
            var fehlt = Regeln.Maengel(_karte, z, kai.Id);
            if (fehlt.Count > 0) bild.AddChild(Schild(string.Join("\n", fehlt), Eben(linie[linie.Count / 2], oben + 9)));
        }
        return bild;
    }

    /// <summary>
    /// Der Rand des Beckens: Wo daneben Strand, Land oder eine Böschung höher steht als die Sohle, hält eine Wand den Boden.
    /// Ihre Oberkante folgt dem Gelände. Unter Wasser läuft sie aus, wo der Grund als Schräge zum Becken abfällt.
    /// </summary>
    private void Beckenwand(Netz fest, Boden boden, Kai kai)
    {
        float sohle = -Mass.Sohle / 1000f;
        foreach (var b in boden.Becken)
        {
            if (b.Werk != kai.Id) continue;
            for (int e = 0; e < b.Ecken.Length; e++)
            {
                Vector2 p0 = F(b.Ecken[e]), p1 = F(b.Ecken[(e + 1) % b.Ecken.Length]);
                float lang = p0.DistanceTo(p1);
                if (lang < 0.05f) continue;
                Vector2 r = (p1 - p0) / lang, aussen = -Links(r);
                var hinein = new Vector3(-aussen.X, 0, aussen.Y);
                int n = Mathf.Max(1, Mathf.CeilToInt(lang));
                // Höhe des Geländes gleich neben dem Rand. Liegt dort wieder Becken oder der Boden hinter dieser Mauer, braucht es keine Wand
                float? Hoch(float d)
                {
                    Vector2 q = p0 + r * Mathf.Clamp(d, 0.02f, lang - 0.02f) + aussen * 0.03f;
                    var mm = new P(Mathf.RoundToInt(q.X * 1000), Mathf.RoundToInt(q.Y * 1000));
                    foreach (var anderes in boden.Becken) if (anderes.Rahmen.Enthaelt(mm) && Zahl.Enthaelt(anderes.Ecken, mm)) return null;
                    foreach (var f in boden.Fuellungen) if (f.Werk == kai.Id && f.Rahmen.Enthaelt(mm) && Zahl.Enthaelt(f.Ecken, mm)) return null;
                    return boden.Hoehe(mm) / 1000f;
                }
                float? davor = Hoch(0);
                for (int i = 0; i < n; i++)
                {
                    float d0 = lang * i / n, d1 = lang * (i + 1) / n;
                    float? danach = Hoch(d1);
                    if (davor is { } h0 && danach is { } h1 && Mathf.Max(h0, h1) > sohle + 0.05f)
                    {
                        Vector2 a = p0 + r * d0, c = p0 + r * d1;
                        // Über Wasser ein Bord von 30 cm, wie an der Kaimauer
                        float o0 = h0 > -0.3f ? h0 + 0.3f : h0, o1 = h1 > -0.3f ? h1 + 0.3f : h1;
                        float n0 = Mathf.Min(o0, 0.6f), n1 = Mathf.Min(o1, 0.6f);
                        if (o0 > 0.6f || o1 > 0.6f) fest.Viereck(Eben(a, o0), Eben(c, o1), Eben(c, n1), Eben(a, n0), Mauer, hinein);
                        fest.Viereck(Eben(a, n0), Eben(c, n1), Eben(c, sohle - 1), Eben(a, sohle - 1), MauerNass, hinein);
                        if (h0 > -0.3f || h1 > -0.3f)
                        {
                            Vector2 a2 = a + aussen * 0.5f, c2 = c + aussen * 0.5f;
                            fest.Viereck(Eben(a, o0), Eben(a2, o0), Eben(c2, o1), Eben(c, o1), Mauer.Lightened(0.12f), Vector3.Up);
                            fest.Viereck(Eben(c2, o1), Eben(a2, o0), Eben(a2, h0 - 0.3f), Eben(c2, h1 - 0.3f), Mauer, -hinein);
                        }
                    }
                    davor = danach;
                }
            }
        }
    }

    // ------------------------------------------------------------------ Terminal

    private Node3D Terminalflaeche(Zustand z, Terminal t, bool schrift)
    {
        var netz = new Netz();
        var farbe = new Netz();
        float oben = Lage.Kai;
        foreach (var d in Zahl.Dreiecke(t.Punkte)) netz.Dreieck(Eben(F(d[0]), oben), Eben(F(d[1]), oben), Eben(F(d[2]), oben), Beton, Vector3.Up);
        // Ein gelber Strich innen am Rand zeigt, wo die Fläche endet
        var p = t.Punkte.Select(F).ToList();
        for (int i = 0; i < p.Count; i++)
        {
            Vector2 a = p[i], b = p[(i + 1) % p.Count], r = (b - a).Normalized(), innen = Links(r);
            farbe.Viereck(Eben(a + innen * 0.4f, oben), Eben(b + innen * 0.4f, oben), Eben(b + innen * 0.65f, oben), Eben(a + innen * 0.65f, oben), Gelb, Vector3.Up);
        }
        var bild = Knoten3D((netz, Pflaster.Value), (farbe, FarbeUnten.Value));
        if (schrift)
        {
            // Der Name steht innen an der längsten Kante
            int laengste = Enumerable.Range(0, p.Count).MaxBy(i => p[i].DistanceTo(p[(i + 1) % p.Count]));
            Vector2 a = p[laengste], b = p[(laengste + 1) % p.Count], innen = Links((b - a).Normalized());
            // Von Süden zu lesen, wie alle Schrift am Boden
            bild.AddChild(Bodenschrift($"{z.Name(t.Id)}  ·  {Regeln.Flaechentext(Zahl.Flaeche2(t.Punkte) / 2)}", Eben((a + b) / 2 + innen * 2.6f, oben), innen.Y < -0.01f ? -innen : innen, 2.0f, new Color(0.16f, 0.16f, 0.15f)));
        }
        return bild;
    }

    // ------------------------------------------------------------------ Lager, Halde, Parkplatz

    private static uint Wuerfel(uint a, uint b, uint c)
    {
        uint h = a * 374761393u + b * 668265263u + c * 2246822519u;
        h = (h ^ (h >> 13)) * 1274126177u;
        return h ^ (h >> 16);
    }

    private Node3D Rechteckbild(Zustand z, Rechteck r, bool schrift)
    {
        var teile = Inhalt.Teile(r);
        // Solange dem Lager etwas fehlt, steht nichts darin
        bool leer = Regeln.Maengel(_karte, z, r.Id).Count > 0;
        var boden = new Netz();
        var farbe = new Netz();
        var fest = new Netz();
        float oben = Lage.Kai;
        Vector2 laengs = new Vector2(r.Richtung.X, r.Richtung.Y).Normalized(), quer = Links(laengs);
        Vector2 ecke = F(r.Mitte) - laengs * (r.Laenge / 2000f) - quer * (r.Tiefe / 2000f);
        Vector3 O(float u, float v, float h = 0) => Eben(ecke + laengs * u + quer * v, oben + h);
        Vector3 l3 = new(laengs.X, 0, -laengs.Y), q3 = new(quer.X, 0, -quer.Y);
        float L = r.Laenge / 1000f, T = r.Tiefe / 1000f;
        void Feld(Netz netz, float u0, float v0, float u1, float v1, Color c) => netz.Viereck(O(u0, v0), O(u1, v0), O(u1, v1), O(u0, v1), c, Vector3.Up);
        void Rand(float u0, float v0, float u1, float v1, float dick, Color c)
        {
            Feld(farbe, u0, v0, u1, v0 + dick, c);
            Feld(farbe, u0, v1 - dick, u1, v1, c);
            Feld(farbe, u0, v0 + dick, u0 + dick, v1 - dick, c);
            Feld(farbe, u1 - dick, v0 + dick, u1, v1 - dick, c);
        }

        // Der Boden in Streifen, Gassen etwas heller. Nichts liegt doppelt übereinander, sonst flimmert es aus der Ferne
        Color grund = r.Art == Rechteckart.Halde ? Beton.Darkened(0.25f) : PlatzGrau, hellgrau = PlatzGrau.Lightened(0.06f);
        float bisher = 0;
        if (r.Art == Rechteckart.Containerlager)
            foreach (var g in teile.Gassen.OrderBy(g => g.V0))
            {
                float v0 = g.V0 / 1000f, v1 = Mathf.Min(T, g.V1 / 1000f);
                if (v0 > bisher) Feld(boden, 0, bisher, L, v0, grund);
                Feld(boden, 0, v0, L, v1, hellgrau);
                bisher = v1;
            }
        if (r.Art == Rechteckart.Parkplatz && teile.Bloecke.Count > 0)
        {
            // Fahrfläche hell: die Umfahrt am Rand und die Gassen. Dunkel sind nur die Reihen der Stellplätze
            float u0 = teile.U0 / 1000f, u1 = (teile.U0 + teile.Plaetze * teile.SchrittU) / 1000f;
            foreach (var b in teile.Bloecke.OrderBy(b => b.V0))
            {
                float v0 = b.V0 / 1000f, v1 = (b.V0 + teile.PlatzV) / 1000f;
                if (v0 > bisher) Feld(boden, 0, bisher, L, v0, hellgrau);
                Feld(boden, 0, v0, u0, v1, hellgrau);
                Feld(boden, u0, v0, u1, v1, grund);
                Feld(boden, u1, v0, L, v1, hellgrau);
                bisher = v1;
            }
            grund = hellgrau;
        }
        if (bisher < T) Feld(boden, 0, bisher, L, T, grund);

        // Der Rand ist an jeder Ein- und Ausfahrt offen. Dort stehen zwei kurze Balken wie Pfosten, dazwischen ein Pfeil hinein und einer hinaus
        Color randfarbe = r.Art == Rechteckart.Parkplatz ? Weiss : Gelb;
        var tore = Inhalt.Tore(r);
        for (int seite = 0; seite < 4; seite++)
        {
            // Jede Seite läuft von ihrer ersten Ecke gegen den Uhrzeigersinn. Innen liegt links davon
            Vector2 anfang = seite switch { 0 => ecke, 1 => ecke + laengs * L, 2 => ecke + laengs * L + quer * T, _ => ecke + quer * T };
            Vector2 entlang = seite switch { 0 => laengs, 1 => quer, 2 => -laengs, _ => -quer }, hinein = Links(entlang);
            float lang = seite % 2 == 0 ? L : T, dick = 0.25f, ab = seite % 2 == 0 ? 0 : dick;
            void Stueckchen(float s0, float s1, float tief, Color c)
            {
                if (s1 - s0 < 0.01f) return;
                farbe.Viereck(Eben(anfang + entlang * s0, oben), Eben(anfang + entlang * s1, oben), Eben(anfang + entlang * s1 + hinein * tief, oben), Eben(anfang + entlang * s0 + hinein * tief, oben), c, Vector3.Up);
            }
            var luecken = new List<(float Von, float Bis)>();
            foreach (var tor in tore)
            {
                Vector2 hinaus = new Vector2(tor.Hinaus.X, tor.Hinaus.Y).Normalized();
                if (hinaus.Dot(hinein) > -0.7f) continue;
                float stelle = (F(tor.Ort) - anfang).Dot(entlang), halbTor = tor.Breite / 2000f;
                luecken.Add((stelle - halbTor, stelle + halbTor));
                // Pfosten: zwei Balken quer zum Rand, weiß, 2,5 m lang
                float pfosten = Mathf.Min(2.5f, lang * 0.2f);
                Stueckchen(stelle - halbTor - 0.4f, stelle - halbTor, pfosten, Weiss);
                Stueckchen(stelle + halbTor, stelle + halbTor + 0.4f, pfosten, Weiss);
                // Rechts hinein, links hinaus, von außen gesehen
                float pfeil = Mathf.Min(3f, halbTor * 0.55f), breit = pfeil * 0.32f;
                foreach (int richtung in new[] { 1, -1 })
                {
                    // Wer hineinfährt, hat den Rand in Laufrichtung links von sich: Er fährt auf der Seite mit der größeren Stelle
                    Vector2 m = anfang + entlang * (stelle + richtung * halbTor / 2) + hinein * (0.9f + pfeil / 2), spitze = hinein * richtung;
                    farbe.Viereck(Eben(m - spitze * pfeil / 2 - entlang * breit * 0.3f, oben), Eben(m - spitze * pfeil / 2 + entlang * breit * 0.3f, oben),
                        Eben(m + spitze * pfeil * 0.1f + entlang * breit * 0.3f, oben), Eben(m + spitze * pfeil * 0.1f - entlang * breit * 0.3f, oben), Weiss, Vector3.Up);
                    farbe.Dreieck(Eben(m + spitze * pfeil * 0.1f - entlang * breit, oben), Eben(m + spitze * pfeil * 0.1f + entlang * breit, oben), Eben(m + spitze * pfeil / 2, oben), Weiss, Vector3.Up);
                }
            }
            float hier = ab;
            foreach (var (von, bis) in luecken.OrderBy(x => x.Von))
            {
                Stueckchen(hier, Mathf.Min(von, lang - ab), dick, randfarbe);
                hier = Mathf.Max(hier, bis);
            }
            Stueckchen(hier, lang - ab, dick, randfarbe);
        }
        switch (r.Art)
        {
            case Rechteckart.Containerlager:
                foreach (var g in teile.Gassen)
                {
                    // Gasse: mit Mittelstrich
                    float m = (g.V0 + g.V1) / 2000f;
                    for (float u = 6; u + 3 < L - 6; u += 9) Feld(farbe, u, m - 0.08f, u + 3, m + 0.08f, Weiss);
                }
                foreach (var b in teile.Bloecke)
                    for (int reihe = 0; reihe < b.Reihen; reihe++)
                        for (int platz = 0; platz < teile.Plaetze; platz++)
                        {
                            float u = (teile.U0 + platz * teile.SchrittU) / 1000f, v = (b.V0 + reihe * teile.SchrittV) / 1000f;
                            float lang = teile.PlatzU / 1000f, breit = teile.PlatzV / 1000f;
                            Rand(u, v, u + lang, v + breit, 0.10f, Gelb);
                            if (!Container || leer) continue;
                            // Beispielcontainer: je Platz null bis drei, immer dieselben für dasselbe Lager
                            uint w = Wuerfel((uint)r.Id, (uint)(b.V0 + reihe), (uint)platz);
                            int hoch = (int)(w % 100) switch { < 22 => 0, < 50 => 1, < 80 => 2, _ => 3 };
                            for (int lage = 0; lage < hoch; lage++)
                            {
                                var c = Containerfarben[Wuerfel(w, (uint)lage, 7) % (uint)Containerfarben.Length];
                                fest.Quader(O(u + lang / 2, v + breit / 2, lage * 2.6f), l3 * (lang / 2 - 0.02f), q3 * (breit / 2 - 0.02f), 2.59f, c);
                            }
                        }
                break;
            case Rechteckart.Parkplatz:
            {
                float u0 = teile.U0 / 1000f, u1 = (teile.U0 + teile.Plaetze * teile.SchrittU) / 1000f, strich = r.Zweck == Parkzweck.Autos ? 0.10f : 0.14f;
                foreach (var g in teile.Gassen)
                {
                    float m = (g.V0 + g.V1) / 2000f;
                    for (float u = u0 + 2; u + 3 < u1 - 2; u += 9) Feld(farbe, u, m - 0.08f, u + 3, m + 0.08f, Weiss);
                }
                // Jeder Stellplatz ist zur Gasse oder zur Umfahrt hin offen. An der geschlossenen Seite läuft eine Linie durch
                var rueckseiten = new HashSet<int>();
                foreach (var b in teile.Bloecke)
                {
                    float v0 = b.V0 / 1000f, v1 = (b.V0 + teile.PlatzV) / 1000f;
                    for (int platz = 0; platz <= teile.Plaetze; platz++)
                    {
                        float u = (teile.U0 + platz * teile.SchrittU) / 1000f;
                        Feld(farbe, u - strich / 2, v0, u + strich / 2, v1, Weiss);
                    }
                    rueckseiten.Add(b.Offen > 0 ? b.V0 : b.V0 + teile.PlatzV);
                }
                foreach (int v in rueckseiten) Feld(farbe, u0 + strich / 2, v / 1000f - strich / 2, u1 - strich / 2, v / 1000f + strich / 2, Weiss);
                break;
            }
            case Rechteckart.Halde:
                if (teile.Mangel.Length == 0)
                {
                    float wand = Inhalt.Haldenwand / 1000f, zone = Inhalt.Ladezone / 1000f;
                    // Stützwand an drei Seiten, vorn bleibt die Ladezone offen
                    fest.Quader(O(L / 2, T - wand / 2), l3 * (L / 2), q3 * (wand / 2), 3, Mauer);
                    fest.Quader(O(wand / 2, (T + zone) / 2), l3 * (wand / 2), q3 * ((T - zone) / 2), 3, Mauer);
                    fest.Quader(O(L - wand / 2, (T + zone) / 2), l3 * (wand / 2), q3 * ((T - zone) / 2), 3, Mauer);
                    // Ladezone schraffiert
                    for (float u = 1; u + 1.5f < L; u += 4) farbe.Viereck(O(u, 0.6f), O(u + 0.5f, 0.6f), O(u + 1.5f, zone - 0.4f), O(u + 1, zone - 0.4f), Gelb, Vector3.Up);
                    // Ein Beispielhaufen, damit man die Schüttfläche erkennt
                    float u0 = wand + 1.5f, u1 = L - wand - 1.5f, v0 = zone + 1.5f, v1 = T - wand - 0.5f, hoehe = Mathf.Min(6.5f, Mathf.Min(u1 - u0, v1 - v0) * 0.38f);
                    if (hoehe > 0.5f)
                    {
                        float fuss = hoehe / 0.75f;
                        Vector3 a = O(u0, v0), b = O(u1, v0), c = O(u1, v1), d = O(u0, v1);
                        Vector3 e = O(u0 + fuss, v0 + fuss, hoehe), f = O(u1 - fuss, v0 + fuss, hoehe), g = O(u1 - fuss, v1 - fuss * 0.3f, hoehe), h = O(u0 + fuss, v1 - fuss * 0.3f, hoehe);
                        fest.Viereck(a, b, f, e, Kiesfarbe, -q3 + Vector3.Up);
                        fest.Viereck(b, c, g, f, Kiesfarbe.Darkened(0.08f), l3 + Vector3.Up);
                        fest.Viereck(c, d, h, g, Kiesfarbe.Darkened(0.12f), q3 + Vector3.Up);
                        fest.Viereck(d, a, e, h, Kiesfarbe.Darkened(0.05f), -l3 + Vector3.Up);
                        fest.Viereck(e, f, g, h, Kiesfarbe.Lightened(0.05f), Vector3.Up);
                    }
                }
                break;
        }
        var bild = Knoten3D((boden, Platz.Value), (farbe, Farbe.Value), (fest, Fest.Value));
        if (schrift)
        {
            // Alle Schrift liegt innerhalb der Umrisse, am Rand der Vorderkante. Passt sie nicht, wird sie kleiner, dann entfällt sie (R21, Abschnitt 4)
            var hell = new Color(0.86f, 0.86f, 0.82f);
            // Beim Parkplatz steht am Boden, wer hier steht
            string name = z.Name(r.Id) + (r.Art == Rechteckart.Parkplatz ? "  ·  " + Stellflaeche.Kurz(r.Zweck) : "");
            float hoch = Mathf.Min(1.7f, (L - 3) / (name.Length * 0.62f));
            float vorn = r.Art == Rechteckart.Halde ? Inhalt.Ladezone / 2000f : 2.0f;
            // Die Schrift steht so, dass sie von Süden aus zu lesen ist, wie die Kamera beim Start schaut
            var lesbar = quer.Y < -0.01f ? -quer : quer;
            if (hoch >= 0.5f) bild.AddChild(Bodenschrift(name, O(1.5f + name.Length * 0.31f * hoch, Mathf.Min(vorn, T / 2)), lesbar, hoch, hell));
            if (r.Art == Rechteckart.Containerlager && L > 30)
                for (int i = 0; i < teile.Bloecke.Count; i++)
                {
                    // Der Buchstabe liegt in der Gasse vor dem Block
                    var b = teile.Bloecke[i];
                    bild.AddChild(Bodenschrift(b.Name, O(L - 7f, b.V0 / 1000f - 2f), lesbar, 1.6f, hell));
                }
            if (r.Art == Rechteckart.Parkplatz && teile.Bloecke.Count > 0)
            {
                // Der Zweck steht in jeder Gasse und hinten in der Umfahrt, so oft, wie der Platz lang ist
                string zweck = Stellflaeche.Kurz(r.Zweck);
                float gross = Mathf.Min(r.Zweck == Parkzweck.Autos ? 2.2f : 2.4f, (L - 2 * teile.Ring / 1000f) / (zweck.Length * 0.62f));
                int mal = Mathf.Max(1, Mathf.RoundToInt(L / 90));
                // In der Gasse steht die Schrift in einer der beiden Spuren, nicht auf dem Strich dazwischen
                var zeilen = teile.Gassen.Select(g => (g.V0 * 3 + g.V1) / 4000f).Append(T - teile.Ring / 2000f).ToList();
                if (gross >= 0.6f)
                    foreach (float v in zeilen)
                        for (int k = 0; k < mal; k++) bild.AddChild(Bodenschrift(zweck, O(L * (k + 0.5f) / mal, v), lesbar, gross, hell));
            }
            var fehlt = Regeln.Maengel(_karte, z, r.Id);
            if (fehlt.Count > 0) bild.AddChild(Schild(string.Join("\n", fehlt), O(L / 2, T / 2, 10)));
        }
        return bild;
    }

    // ------------------------------------------------------------------ Parkstreifen und Abstellflächen

    private Node3D Stellbild(Zustand z, Stellflaeche f, bool schrift)
    {
        var teile = Inhalt.Teile(f);
        var grund = z.Boden(_karte);
        var boden = new Netz();
        var farbe = new Netz();
        foreach (var teil in teile.Teile) Flach(boden, grund, teil, PlatzGrau);
        float strich = f.Zweck == Parkzweck.Autos ? 0.10f : 0.14f;
        foreach (var linie in teile.Linien) Strich(farbe, grund, linie.Select(F).ToList(), strich, Weiss);
        if (f.Art == Stellart.Flaeche)
        {
            // Der Rand der Fläche, innen entlang
            var rand = teile.Umriss.Select(F).ToList();
            for (int i = 0; i < rand.Count; i++)
            {
                Vector2 a = rand[i], b = rand[(i + 1) % rand.Count], innen = Links((b - a).Normalized()) * 0.2f;
                Strich(farbe, grund, [a + innen, b + innen], 0.2f, Weiss);
            }
        }
        var bild = Knoten3D((boden, Platz.Value), (farbe, Farbe.Value));
        if (!schrift) return bild;
        // Wer hier steht, steht am Boden
        var hell = new Color(0.86f, 0.86f, 0.82f);
        foreach (var (ort, richtung, hoehe) in teile.Schrift)
            bild.AddChild(Bodenschrift(Stellflaeche.Kurz(f.Zweck), Auf(grund, F(ort)), Links(new Vector2(richtung.X, richtung.Y).Normalized()), hoehe / 1000f, hell));
        var fehlt = Regeln.Maengel(_karte, z, f.Id);
        if (fehlt.Count > 0 && teile.Umriss.Length > 0)
        {
            Vector2 mitte = Vector2.Zero;
            foreach (var p in teile.Umriss) mitte += F(p);
            bild.AddChild(Schild(string.Join("\n", fehlt), Auf(grund, mitte / teile.Umriss.Length, 8)));
        }
        return bild;
    }

    // ------------------------------------------------------------------ Krane

    private Node3D? Kranbild(Zustand z, Kran k, bool schrift)
    {
        if (!z.Kais.TryGetValue(k.Kai, out var kai) || k.Abschnitt >= kai.Punkte.Length - 1) return null;
        var a = Inhalt.Abschnitte(kai)[k.Abschnitt];
        Vector2 land = new Vector2(a.Land.X, a.Land.Y).Normalized(), laengs = (F(a.Nach) - F(a.Von)).Normalized(), mitte = F(Inhalt.Kranmitte(a, k.Stelle));
        float oben = Lage.Kai;
        Vector3 m = Eben(mitte, oben), l3 = new(laengs.X, 0, -laengs.Y), w3 = new(-land.X, 0, land.Y); // w3 zeigt zum Wasser
        bool greifer = k.Art == Kranart.Greiferkran;
        Color lack = greifer ? new Color(0.70f, 0.34f, 0.06f) : new Color(0.12f, 0.27f, 0.42f), hell = new Color(0.72f, 0.72f, 0.68f), dunkel = new Color(0.10f, 0.11f, 0.12f);
        var fest = new Netz();
        var farbe = new Netz();
        // Standfläche am Boden
        var flaeche = Inhalt.Kranflaeche(a, k.Stelle).Select(F).ToList();
        for (int i = 0; i < 4; i++)
        {
            Vector2 p = flaeche[i], q = flaeche[(i + 1) % 4], innen = Links((q - p).Normalized());
            farbe.Viereck(Eben(p, oben), Eben(q, oben), Eben(q + innen * 0.2f, oben), Eben(p + innen * 0.2f, oben), Gelb, Vector3.Up);
        }
        // Unterwagen mit vier Stützen
        fest.Quader(m + Vector3.Up * 0.9f, l3 * 4.2f, w3 * 3.6f, 1.6f, lack);
        foreach (int sl in new[] { -1, 1 })
            foreach (int sw in new[] { -1, 1 })
            {
                fest.Quader(m + l3 * (4.4f * sl) + w3 * (5.0f * sw), l3 * 0.7f, w3 * 0.7f, 0.25f, dunkel);
                fest.Balken(m + l3 * (3.6f * sl) + w3 * (3.0f * sw) + Vector3.Up * 1.4f, m + l3 * (4.4f * sl) + w3 * (5.0f * sw) + Vector3.Up * 0.3f, 0.5f, lack);
                fest.Walze(m + l3 * (2.6f * sl) + w3 * (2.9f * sw) + Vector3.Up * 0.05f, 0.75f, 0.9f, dunkel, 10);
            }
        // Drehbühne, Turm, Kabine, Gegengewicht
        fest.Walze(m + Vector3.Up * 2.5f, 2.6f, 0.7f, dunkel, 14);
        fest.Quader(m + Vector3.Up * 3.2f - w3 * 1.2f, l3 * 2.4f, w3 * 3.8f, 2.6f, lack);
        fest.Quader(m + Vector3.Up * 3.2f - w3 * 5.6f, l3 * 2.2f, w3 * 0.9f, 3.0f, dunkel);
        fest.Walze(m + Vector3.Up * 5.8f, 1.25f, 17f, hell, 10);
        fest.Quader(m + Vector3.Up * 15.5f + w3 * 2.0f + l3 * 0.9f, l3 * 1.0f, w3 * 1.2f, 2.3f, lack);
        fest.Quader(m + Vector3.Up * 16.1f + w3 * 3.25f + l3 * 0.9f, l3 * 0.9f, w3 * 0.06f, 1.3f, new Color(0.08f, 0.14f, 0.18f));
        // Ausleger zum Wasser hin, an der Turmspitze gehalten
        Vector3 fuss = m + Vector3.Up * 20f + w3 * 1.2f, spitze = m + Vector3.Up * 41f + w3 * 27f, kopf = m + Vector3.Up * 24.5f;
        fest.Walze(m + Vector3.Up * 22.8f, 0.9f, 1.8f, lack, 8);
        fest.Balken(fuss + l3 * 0.8f, spitze + l3 * 0.3f, 0.55f, lack);
        fest.Balken(fuss - l3 * 0.8f, spitze - l3 * 0.3f, 0.55f, lack);
        for (int i = 1; i < 10; i++)
        {
            Vector3 p = fuss.Lerp(spitze, i / 10f), q = fuss.Lerp(spitze, (i + 0.5f) / 10f);
            float breit = Mathf.Lerp(0.8f, 0.3f, i / 10f);
            fest.Balken(p + l3 * breit, q - l3 * breit, 0.18f, lack);
            fest.Balken(q - l3 * breit, fuss.Lerp(spitze, (i + 1) / 10f) + l3 * breit, 0.18f, lack);
        }
        fest.Balken(kopf, fuss.Lerp(spitze, 0.55f), 0.16f, dunkel);
        fest.Balken(kopf, m + Vector3.Up * 6f - w3 * 5.2f, 0.16f, dunkel);
        // Seil und Lastaufnahme: Spreader für Container oder Greifer für Schüttgut
        Vector3 last = new(spitze.X, oben + 9f, spitze.Z);
        fest.Balken(spitze, last + Vector3.Up * 1.5f, 0.10f, dunkel);
        if (greifer)
        {
            fest.Quader(last + Vector3.Up * 0.9f, l3 * 0.5f, w3 * 0.5f, 0.9f, dunkel);
            fest.Viereck(last + Vector3.Up * 1.0f + l3 * 1.3f, last + Vector3.Up * 1.0f - l3 * 1.3f, last - Vector3.Up * 1.6f - l3 * 1.3f + w3 * 1.5f, last - Vector3.Up * 1.6f + l3 * 1.3f + w3 * 1.5f, lack.Darkened(0.2f), w3 + Vector3.Up);
            fest.Viereck(last + Vector3.Up * 1.0f + l3 * 1.3f, last + Vector3.Up * 1.0f - l3 * 1.3f, last - Vector3.Up * 1.6f - l3 * 1.3f - w3 * 1.5f, last - Vector3.Up * 1.6f + l3 * 1.3f - w3 * 1.5f, lack.Darkened(0.2f), -w3 + Vector3.Up);
            fest.Viereck(last + Vector3.Up * 1.0f + l3 * 1.3f, last - Vector3.Up * 1.6f + l3 * 1.3f + w3 * 1.5f, last - Vector3.Up * 1.6f + l3 * 1.3f - w3 * 1.5f, last + Vector3.Up * 1.0f + l3 * 1.3f, lack.Darkened(0.3f), l3);
            fest.Viereck(last + Vector3.Up * 1.0f - l3 * 1.3f, last - Vector3.Up * 1.6f - l3 * 1.3f + w3 * 1.5f, last - Vector3.Up * 1.6f - l3 * 1.3f - w3 * 1.5f, last + Vector3.Up * 1.0f - l3 * 1.3f, lack.Darkened(0.3f), -l3);
        }
        else
        {
            fest.Quader(last + Vector3.Up * 0.6f, l3 * 6.1f, w3 * 1.22f, 0.45f, new Color(0.75f, 0.62f, 0.08f));
            fest.Balken(last + Vector3.Up * 1.5f, last + Vector3.Up * 1.0f + l3 * 3f, 0.08f, dunkel);
            fest.Balken(last + Vector3.Up * 1.5f, last + Vector3.Up * 1.0f - l3 * 3f, 0.08f, dunkel);
        }
        var bild = Knoten3D((fest, Fest.Value), (farbe, Farbe.Value));
        if (schrift)
        {
            bild.AddChild(Bodenschrift(z.Name(k.Id), Eben(mitte + land * (Kran.Tiefe / 2000f + 1.4f), oben), land, 1.1f, new Color(0.10f, 0.10f, 0.10f)));
            var fehlt = Regeln.Maengel(_karte, z, k.Id);
            if (fehlt.Count > 0 && TraegtSchild(z, k))
            {
                string text = string.Join("\n", fehlt);
                // Stehen nur Krane einander im Weg, nennt das eine Schild alle beim Namen: So ist klar, dass es für jeden von ihnen gilt
                var eng = Inhalt.ImWendekreis(z, k);
                if (fehlt.Count == 1 && eng.Count > 0 && eng.All(z.Krane.ContainsKey))
                    text = $"{z.Name(k.Id)} und {string.Join(" und ", eng.Select(z.Name))} stehen einander im Wendekreis und können sich nicht frei drehen. Rück einen weg: Um jede Mitte müssen {Kran.Wenderadius(k.Art) / 1000} m frei bleiben.";
                bild.AddChild(Schild(text, m + Vector3.Up * 46));
            }
        }
        return bild;
    }

    // ------------------------------------------------------------------ Umrisse für Vorschau und Hervorhebung

    /// <summary>Der Grundriss eines Bauwerks als Fläche knapp über dem Boden, in einer Farbe. Daraus entstehen Vorschau, Hervorhebung und Abrissmarke.</summary>
    public void Umriss(Netz netz, Zustand z, IWerk w, Color farbe)
    {
        var boden = z.Boden(_karte);
        switch (w)
        {
            case Stueck s:
                // Das Stück reicht von Kreuzung zu Kreuzung. Die Kreuzung selbst ist ein eigenes Ding
                var verlauf = Zwischen(z, s);
                Band(netz, boden, verlauf, -s.Halbe / 1000f, s.Halbe / 1000f, farbe);
                // Was an einem Ende ohne Kreuzung liegt, gehört zur Straße: der Übergang zur nächsten oder der Belag bis zur Einfahrt
                foreach (int ende in new[] { s.Von, s.Nach }.Distinct())
                    if (z.AnKnoten(ende).Count < 3) Vereinigt(netz, boden, z.Form.Form(ende).Teile, farbe);
                break;
            case Knoten k:
                var teile = z.Form.Form(k.Id).Teile;
                if (teile.Count == 0) { Scheibe(netz, Auf(boden, F(k.Ort)), 2.2f, farbe); break; }
                Vereinigt(netz, boden, teile, farbe);
                break;
            case Stellflaeche stell:
                foreach (var teil in Inhalt.Teile(stell).Teile) Flach(netz, boden, teil, farbe);
                break;
            case Kai kai:
                var vorn = Versetzt(kai, -0.6f);
                var hinten = Versetzt(kai, 3.2f);
                for (int i = 0; i + 1 < vorn.Count; i++) netz.Viereck(Eben(vorn[i], Lage.Kai + 0.32f), Eben(vorn[i + 1], Lage.Kai + 0.32f), Eben(hinten[i + 1], Lage.Kai + 0.32f), Eben(hinten[i], Lage.Kai + 0.32f), farbe, Vector3.Up);
                break;
            case Terminal t:
                foreach (var d in Zahl.Dreiecke(t.Punkte)) netz.Dreieck(Eben(F(d[0]), Lage.Kai), Eben(F(d[1]), Lage.Kai), Eben(F(d[2]), Lage.Kai), farbe, Vector3.Up);
                break;
            case Rechteck r:
                var e = r.Ecken.Select(F).ToList();
                netz.Viereck(Eben(e[0], Lage.Kai), Eben(e[1], Lage.Kai), Eben(e[2], Lage.Kai), Eben(e[3], Lage.Kai), farbe, Vector3.Up);
                break;
            case Kran kran when z.Kais.TryGetValue(kran.Kai, out var mauer) && kran.Abschnitt < mauer.Punkte.Length - 1:
                var f = Inhalt.Kranflaeche(Inhalt.Abschnitte(mauer)[kran.Abschnitt], kran.Stelle).Select(F).ToList();
                netz.Viereck(Eben(f[0], Lage.Kai), Eben(f[1], Lage.Kai), Eben(f[2], Lage.Kai), Eben(f[3], Lage.Kai), farbe, Vector3.Up);
                break;
        }
    }

    /// <summary>Nur der Rand des Grundrisses, als Band nach innen. Für Auswahl und Zeigen: Das Bauwerk bleibt zu sehen, wie es ist.</summary>
    public void Umrandung(Netz netz, Zustand z, IWerk w, float breite)
    {
        var boden = z.Boden(_karte);
        List<Vector2> ecken;
        switch (w)
        {
            case Stueck s:
                var verlauf = Zwischen(z, s);
                if (verlauf.Count < 2) return;
                float halb = s.Halbe / 1000f;
                Band(netz, boden, verlauf, halb - breite, halb, Colors.White);
                Band(netz, boden, verlauf, -halb, -halb + breite, Colors.White);
                foreach (var (ende, r) in new[] { (verlauf[0], verlauf[0].Richtung), (verlauf[^1], -verlauf[^1].Richtung) })
                {
                    Vector2 l = Links(r) * halb;
                    netz.Viereck(Auf(boden, ende.Ort - l), Auf(boden, ende.Ort + l), Auf(boden, ende.Ort + l + r * breite), Auf(boden, ende.Ort - l + r * breite), Colors.White, Vector3.Up);
                }
                return;
            case Knoten k:
                var flaechen = Vereint(z.Form.Form(k.Id).Teile);
                if (flaechen.Count == 0) { Scheibe(netz, Auf(boden, F(k.Ort)), 2.2f + breite, Colors.White, 2.2f); return; }
                foreach (var flaeche in flaechen) Strich(netz, boden, [.. flaeche, flaeche[0]], breite, Colors.White);
                return;
            case Stellflaeche stell:
                var rand = Inhalt.Teile(stell).Umriss.Select(F).ToList();
                if (rand.Count >= 3) Strich(netz, boden, [.. rand, rand[0]], breite, Colors.White);
                return;
            case Kai kai:
                ecken = Versetzt(kai, -0.6f);
                ecken.AddRange(Enumerable.Reverse(Versetzt(kai, 3.2f)));
                break;
            case Terminal t: ecken = t.Punkte.Select(F).ToList(); break;
            case Rechteck r: ecken = r.Ecken.Select(F).ToList(); break;
            case Kran kran when z.Kais.TryGetValue(kran.Kai, out var mauer) && kran.Abschnitt < mauer.Punkte.Length - 1:
                ecken = Inhalt.Kranflaeche(Inhalt.Abschnitte(mauer)[kran.Abschnitt], kran.Stelle).Select(F).ToList();
                break;
            default: return;
        }
        float hoehe = Lage.Kai + (w is Kai ? 0.32f : 0);
        for (int i = 0; i < ecken.Count; i++)
        {
            Vector2 a = ecken[i], b = ecken[(i + 1) % ecken.Count];
            if (a.DistanceTo(b) < 0.01f) continue;
            Vector2 quer = Links((b - a).Normalized()) * breite / 2;
            netz.Viereck(Eben(a - quer, hoehe), Eben(a + quer, hoehe), Eben(b + quer, hoehe), Eben(b - quer, hoehe), Colors.White, Vector3.Up);
        }
    }

    /// <summary>Die Einfahrt als Fläche: von Pfosten zu Pfosten, ein Stück in das Bauwerk hinein.</summary>
    public void Torbild(Netz netz, Tor tor, float tief)
    {
        Vector2 mitte = F(tor.Ort), hinaus = new Vector2(tor.Hinaus.X, tor.Hinaus.Y).Normalized(), quer = Links(hinaus) * tor.Breite / 2000f;
        netz.Viereck(Eben(mitte - quer, Lage.Kai), Eben(mitte + quer, Lage.Kai), Eben(mitte + quer - hinaus * tief, Lage.Kai), Eben(mitte - quer - hinaus * tief, Lage.Kai), Colors.White, Vector3.Up);
    }

    public static void Scheibe(Netz netz, Vector3 mitte, float radius, Color farbe, float innen = 0, int n = 28)
    {
        for (int i = 0; i < n; i++)
        {
            float w0 = Mathf.Tau * i / n, w1 = Mathf.Tau * (i + 1) / n;
            Vector3 a = new(Mathf.Cos(w0), 0, Mathf.Sin(w0)), b = new(Mathf.Cos(w1), 0, Mathf.Sin(w1));
            if (innen <= 0) netz.Dreieck(mitte, mitte + a * radius, mitte + b * radius, farbe, Vector3.Up);
            else netz.Viereck(mitte + a * innen, mitte + b * innen, mitte + b * radius, mitte + a * radius, farbe, Vector3.Up);
        }
    }

    /// <summary>Die Flächen, mit denen eine Kaimauer den Boden formt: dahinter aufgefüllt, davor das Becken. Für die Vorschau.</summary>
    /// <summary>Was mit einer Mauer verschwindet: der Boden dahinter, soweit keine Terminalfläche ihn hält, und das Becken davor.</summary>
    public void KaiWeg(Netz netz, Zustand z, Kai kai, Zustand? danach = null)
    {
        var (f, b) = Boden.Kaiflaechen(kai);
        foreach (var x in f)
        {
            var reste = new List<Vector2[]> { x.Ecken.Select(F).ToArray() };
            foreach (var t in z.Terminals.Values)
            {
                var terminal = t.Punkte.Select(F).ToArray();
                reste = reste.SelectMany(r => Geometry2D.ClipPolygons(r, terminal)).Where(r => r.Length >= 3 && !Geometry2D.IsPolygonClockwise(r)).ToList();
            }
            foreach (var r in reste)
            {
                var d = Geometry2D.TriangulatePolygon(r);
                for (int i = 0; i + 2 < d.Length; i += 3) netz.Dreieck(Eben(r[d[i]], Lage.Kai), Eben(r[d[i + 1]], Lage.Kai), Eben(r[d[i + 2]], Lage.Kai), Colors.White, Vector3.Up);
            }
        }
        foreach (var x in b) foreach (var teil in x.Teile) netz.Vieleck(teil.Select(p => Eben(F(p), 0.05f)).ToList(), Colors.White, Vector3.Up);
        if (danach == null) return;
        // Auch die Steinschüttung an den Mauerenden und der Hang hinter der Auffüllung fallen weg: überall dort, wo der Boden danach anders liegt.
        // Die Fläche liegt auf dem Boden von vorher, über Wasser
        Boden vorher = z.Boden(_karte), nachher = danach.Boden(_karte);
        var rahmen = Rahmen.Leer;
        foreach (var x in f.Concat(b)) rahmen = rahmen.Mit(Rahmen.Um(x.Ecken));
        rahmen = rahmen.Weiter(Boden.Reichweite + 4_000);
        const int zelle = 2_000;
        // Wo aus dem Becken wieder Land wird, zeigt der Boden schon den Stand danach: Das Rot liegt auf dem höheren von beiden
        float Hoch(P p) => Mathf.Max(Mathf.Max(vorher.Hoehe(p), nachher.Hoehe(p)), 0) / 1000f + 0.15f;
        for (int y = rahmen.Y0 / zelle * zelle; y < rahmen.Y1; y += zelle)
            for (int x0 = rahmen.X0 / zelle * zelle; x0 < rahmen.X1; x0 += zelle)
            {
                P mitte = new(x0 + zelle / 2, y + zelle / 2);
                int alt = vorher.Hoehe(mitte), neu = nachher.Hoehe(mitte);
                if (Math.Abs(alt - neu) < 200 || (alt <= 0 && neu <= 0)) continue;
                // Die Auffüllung und das Becken, soweit es Wasser bleibt, sind oben schon als Fläche rot
                if (f.Any(x => x.Teile.Any(teil => Zahl.Enthaelt(teil, mitte)))) continue;
                if (neu <= 0 && b.Any(x => x.Teile.Any(teil => Zahl.Enthaelt(teil, mitte)))) continue;
                P p0 = new(x0, y), p1 = new(x0 + zelle, y), p2 = new(x0 + zelle, y + zelle), p3 = new(x0, y + zelle);
                netz.Viereck(Eben(F(p0), Hoch(p0)), Eben(F(p1), Hoch(p1)), Eben(F(p2), Hoch(p2)), Eben(F(p3), Hoch(p3)), Colors.White, Vector3.Up);
            }
    }

    public void Bodenflaechen(Netz fuellung, Netz becken, Kai kai)
    {
        var (f, b) = Boden.Kaiflaechen(kai);
        foreach (var x in f) foreach (var teil in x.Teile) fuellung.Vieleck(teil.Select(p => Eben(F(p), Lage.Kai)).ToList(), Colors.White, Vector3.Up);
        foreach (var x in b) foreach (var teil in x.Teile) becken.Vieleck(teil.Select(p => Eben(F(p), 0.05f)).ToList(), Colors.White, Vector3.Up);
    }
}
