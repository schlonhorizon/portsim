using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Portsim.Simulation;

namespace Portsim.Bild;

/// <summary>Zeichnet über die Landschaft, was beim Bauen wichtig ist: das Vorhaben, was ihm im Weg steht, das Ausgewählte und alles, was zum Abriss vorgemerkt ist.</summary>
public partial class Bauzeichnung : Node3D
{
    /// <param name="Linie">Gesetzte Punkte und der Zeiger.</param>
    /// <param name="Vorschau">Null, solange noch Punkte fehlen oder die Antwort aussteht.</param>
    /// <param name="Reichweiten">Zeigt, wie weit die Greiferkrane reichen.</param>
    /// <param name="Werk">Bauwerk, das hervorgehoben wird: was im Weg ist oder was abgerissen würde.</param>
    /// <param name="Abschnitt">Nur dieses Straßenstück des Bauwerks hervorheben, -1 heißt: alles.</param>
    /// <param name="Hilfen">Hilfslinien: von dem, woran der Zeiger ausgerichtet ist, bis zu ihm.</param>
    public sealed record Entwurf(List<(int X, int Y)> Linie, Vorschau? Vorschau, string Masse, string Fang, bool Gefangen, int Werk, bool Pfeile, bool Reichweiten, int Abschnitt, List<((int X, int Y) Von, (int X, int Y) Bis)> Hilfen);

    private static readonly Color Geht = new(0.55f, 0.82f, 1f), Nicht = new(1f, 0.66f, 0.15f), Ruhig = new(0.92f, 0.94f, 0.95f), Hilfe = new(0.98f, 0.93f, 0.62f);

    private readonly MeshInstance3D _bild = new() { CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
    private readonly StandardMaterial3D _farbe = new()
    {
        VertexColorUseAsAlbedo = true, VertexColorIsSrgb = true, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha, NoDepthTest = true,
        CullMode = BaseMaterial3D.CullModeEnum.Disabled, DisableFog = true, RenderPriority = 10,
    };
    private readonly Label3D _text = new() { Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, FixedSize = true, NoDepthTest = true, FontSize = 34, PixelSize = 0.0005f, Offset = new Vector2(0, 34), OutlineSize = 12, OutlineModulate = new Color(0.05f, 0.07f, 0.09f, 0.95f), VerticalAlignment = VerticalAlignment.Bottom, RenderPriority = 12, OutlineRenderPriority = 11 };
    private readonly List<Vector3> _punkte = new();
    private readonly List<Color> _farben = new();
    private Karte _karte = null!;
    private Hafenplan _plan = null!;
    private Entwurf? _zuletzt;
    private Hafenplan? _planZuletzt;
    private int _ausgewaehlt, _ausgewaehltZuletzt;
    private float _breit, _breitZuletzt;

    public Entwurf? Vorhaben { get; set; }
    /// <summary>Was gerade neben dem Zeiger steht. Für den Selbsttest.</summary>
    public string Text => _text.Visible ? _text.Text : "";

    public override void _Ready()
    {
        AddChild(_bild);
        AddChild(_text);
        _text.Visible = false;
    }

    public void Zeige(Karte karte, Hafenplan plan, int ausgewaehlt, float abstand)
    {
        (_karte, _plan, _ausgewaehlt) = (karte, plan, ausgewaehlt);
        // Linien bleiben auf dem Bildschirm ungefähr gleich breit. In Stufen, damit nicht jede Kamerabewegung alles neu zeichnet.
        _breit = Mathf.Pow(1.25f, Mathf.Round(Mathf.Log(Mathf.Clamp(abstand * 0.0016f, 0.08f, 4)) / Mathf.Log(1.25f)));
        if (plan == _planZuletzt && ausgewaehlt == _ausgewaehltZuletzt && _breit == _breitZuletzt && Gleich(Vorhaben, _zuletzt)) return;
        (_planZuletzt, _ausgewaehltZuletzt, _breitZuletzt, _zuletzt) = (plan, ausgewaehlt, _breit, Vorhaben);
        _punkte.Clear();
        _farben.Clear();
        foreach (var w in plan.Werke) if (w.Abriss) Umriss(plan, w, Nicht, gestrichelt: true);
        if (ausgewaehlt != 0 && Finde(plan, ausgewaehlt) is { } an) Umriss(plan, an, Ruhig);
        _text.Visible = false;
        if (Vorhaben is { } v) Zeichne(v);
        if (_punkte.Count == 0) { _bild.Mesh = null; return; }
        using var a = new Godot.Collections.Array(); // ohne using räumt .NET das Feld manchmal weg, während Godot es noch liest
        a.Resize((int)Mesh.ArrayType.Max);
        a[(int)Mesh.ArrayType.Vertex] = _punkte.ToArray();
        a[(int)Mesh.ArrayType.Color] = _farben.ToArray();
        var netz = new ArrayMesh();
        netz.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, a);
        netz.SurfaceSetMaterial(0, _farbe);
        _bild.Mesh = netz;
    }

    private static bool Gleich(Entwurf? a, Entwurf? b) =>
        a == b || a != null && b != null && a.Vorschau == b.Vorschau && a.Masse == b.Masse && a.Fang == b.Fang && a.Gefangen == b.Gefangen && a.Werk == b.Werk && a.Pfeile == b.Pfeile && a.Reichweiten == b.Reichweiten && a.Abschnitt == b.Abschnitt && a.Hilfen.SequenceEqual(b.Hilfen) && a.Linie.SequenceEqual(b.Linie);

    private static Bauwerk? Finde(Hafenplan plan, int nr)
    {
        foreach (var w in plan.Werke) if (w.Nr == nr) return w;
        return null;
    }

    private void Zeichne(Entwurf v)
    {
        bool schlecht = v.Vorschau is { Grund.Length: > 0 };
        if (v.Reichweiten) foreach (var k in _plan.Krane) if (k.Greifer) Reichweite(k, Ruhig);
        var farbe = schlecht ? Nicht : Geht;
        if (v.Werk != 0 && Finde(_plan, v.Werk) is { } weg) Umriss(_plan, weg, Nicht, gefuellt: true, abschnitt: v.Abschnitt);
        if (v.Vorschau?.Plan is { } plan && Finde(plan, v.Vorschau.Nr) is { } neu) Umriss(plan, neu, farbe, gefuellt: true);
        foreach (var (von, bis) in v.Hilfen)
        {
            Strich(von, bis, Hilfe, 0.55f, gestrichelt: true);
            Ring(von, 5, Hilfe);
        }
        // Geht es nicht, ist die Linie gestrichelt. So sagt es nicht nur die Farbe.
        for (int i = 0; i + 1 < v.Linie.Count; i++)
        {
            Strich(v.Linie[i], v.Linie[i + 1], farbe, 1.3f, schlecht);
            if (v.Pfeile && i + 2 == v.Linie.Count) Pfeile(v.Linie[i], v.Linie[i + 1], farbe);
        }
        for (int i = 0; i < v.Linie.Count; i++) Ring(v.Linie[i], i + 1 == v.Linie.Count && v.Gefangen ? 7 : 4, i + 1 == v.Linie.Count ? farbe : Ruhig);
        if (v.Linie.Count == 0) return;
        string text = string.Join("\n", new[] { v.Masse, v.Fang, schlecht ? "!  " + Umbruch(v.Vorschau!.Grund) : "" }.Where(t => t.Length > 0));
        _text.Visible = text.Length > 0;
        _text.Text = text;
        _text.Modulate = schlecht ? Nicht : Ruhig;
        _text.Position = Ort(v.Linie[^1]);
    }

    private static string Umbruch(string text)
    {
        var zeilen = new List<string> { "" };
        foreach (string wort in text.Split(' '))
            if (zeilen[^1].Length + wort.Length > 44) zeilen.Add(wort);
            else zeilen[^1] = zeilen[^1].Length == 0 ? wort : zeilen[^1] + " " + wort;
        return string.Join("\n", zeilen);
    }

    // --------------------------------------------------------------- Formen

    private Vector3 Ort((int X, int Y) p)
    {
        var o = _karte.Grund(_plan, p.X, p.Y, 0.2f);
        return o with { Y = Mathf.Max(o.Y, 0.2f) };
    }

    private void Dreieck(Vector3 a, Vector3 b, Vector3 c, Color f)
    {
        _punkte.AddRange([a, b, c]);
        _farben.AddRange([f, f, f]);
    }

    private void Strich((int X, int Y) von, (int X, int Y) bis, Color f, float dick = 1, bool gestrichelt = false)
    {
        // Lange Linien folgen dem Gelände in Stücken
        Vector2 a = new(von.X, von.Y), b = new(bis.X, bis.Y);
        float lang = a.DistanceTo(b), stueck = gestrichelt ? _breit * 8_000 : 20_000;
        int n = Mathf.Clamp(Mathf.CeilToInt(lang / stueck), 1, 400);
        for (int i = 0; i < n; i++)
        {
            if (gestrichelt && n > 1 && i % 2 == 1) continue;
            Vector2 p = a.Lerp(b, (float)i / n), q = a.Lerp(b, (float)(i + 1) / n);
            Vector3 u = Ort(((int)p.X, (int)p.Y)), w = Ort(((int)q.X, (int)q.Y)), quer = (w - u).Cross(Vector3.Up).Normalized() * _breit * dick;
            Dreieck(u - quer, u + quer, w + quer, f);
            Dreieck(u - quer, w + quer, w - quer, f);
        }
    }

    private void Ring((int X, int Y) p, float gross, Color f)
    {
        var o = Ort(p);
        const int n = 20;
        for (int i = 0; i < n; i++)
        {
            Vector3 a = Vector3.Right.Rotated(Vector3.Up, Mathf.Tau * i / n), b = Vector3.Right.Rotated(Vector3.Up, Mathf.Tau * (i + 1) / n);
            float aussen = gross * _breit, innen = aussen - 1.6f * _breit;
            Dreieck(o + a * innen, o + a * aussen, o + b * aussen, f);
            Dreieck(o + a * innen, o + b * aussen, o + b * innen, f);
        }
    }

    private void Pfeile((int X, int Y) von, (int X, int Y) bis, Color f)
    {
        Vector3 a = Ort(von), b = Ort(bis), r = (b - a).Normalized(), quer = r.Cross(Vector3.Up).Normalized();
        float lang = a.DistanceTo(b), gross = _breit * 6;
        for (float m = lang / 4; m < lang; m += lang / 4)
        {
            var o = Ort(_karte.Stelle(a.Lerp(b, m / lang)));
            Dreieck(o + r * gross, o - r * gross * 0.6f + quer * gross, o - r * gross * 0.6f - quer * gross, f);
        }
    }

    private void Flaeche(IReadOnlyList<(int X, int Y)> ecken, Color f)
    {
        var p = ecken.Select(e => new Vector2(e.X / 1000f, e.Y / 1000f)).ToArray();
        int[] d = Geometry2D.TriangulatePolygon(p);
        for (int i = 0; i + 2 < d.Length; i += 3) Dreieck(Ort(ecken[d[i]]), Ort(ecken[d[i + 1]]), Ort(ecken[d[i + 2]]), f);
    }

    private void Umriss(Hafenplan plan, Bauwerk w, Color f, bool gefuellt = false, bool gestrichelt = false, int abschnitt = -1)
    {
        var formen = new List<IReadOnlyList<(int X, int Y)>>();
        foreach (var k in plan.Koerper) if (k.Werk == w.Nr && (abschnitt < 0 || k.Nr == abschnitt)) formen.Add(k.Ecken);
        foreach (var t in plan.Terminals) if (t.Werk == w.Nr) formen.Add(t.Rand);
        foreach (var k in plan.Kais) if (k.Werk == w.Nr) formen.Add([k.Von, k.Bis, k.Achse.Ab(k.Bis, 0, 14_000), k.Achse.Ab(k.Von, 0, 14_000)]);
        // Geräte haben keine Grundfläche, sie sind an ihrem Bauplatz zu sehen
        if (formen.Count == 0 && !gestrichelt && w.Art is Werkart.Zugmaschine or Werkart.Stapler)
        {
            var (x, y) = w.Punkt(0);
            formen.Add([(x - 4_000, y - 2_000), (x + 4_000, y - 2_000), (x + 4_000, y + 2_000), (x - 4_000, y + 2_000)]);
        }
        foreach (var form in formen)
        {
            if (gefuellt) Flaeche(form, f with { A = 0.28f });
            for (int i = 0; i < form.Count; i++) Strich(form[i], form[(i + 1) % form.Count], f with { A = 0.9f }, 0.7f, gestrichelt);
        }
        // An der Kaimauer steht, wo Schiffe liegen können, beim Kran, wie weit er am Kai entlang reicht
        foreach (var k in plan.Krane)
        {
            if (k.Werk != w.Nr || gestrichelt) continue;
            int vorn = Hafenplan.LiegeplatzVomKai - plan.Vorgaben.SchiffBreite / 2, hinten = vorn + plan.Vorgaben.SchiffBreite;
            (int X, int Y)[] reich = [k.Achse.Ab(k.Ort, -Hafenplan.Kranreich, -Hafenplan.KranVomKai - vorn), k.Achse.Ab(k.Ort, -Hafenplan.Kranreich, -Hafenplan.KranVomKai - hinten), k.Achse.Ab(k.Ort, Hafenplan.Kranreich, -Hafenplan.KranVomKai - hinten), k.Achse.Ab(k.Ort, Hafenplan.Kranreich, -Hafenplan.KranVomKai - vorn)];
            for (int i = 0; i < reich.Length; i++) Strich(reich[i], reich[(i + 1) % reich.Length], f with { A = 0.7f }, 0.7f);
            if (k.Greifer) Reichweite(k, f);
        }
    }

    private void Reichweite(Kranplatz k, Color f)
    {
        for (int i = 0; i < 36; i += 2)
        {
            (int X, int Y) P(int n) => (k.Ort.X + (int)(Math.Cos(n * Math.PI / 18) * Hafenplan.Greifweite), k.Ort.Y + (int)(Math.Sin(n * Math.PI / 18) * Hafenplan.Greifweite));
            Strich(P(i), P(i + 1), f with { A = 0.6f }, 0.6f);
        }
    }
}
