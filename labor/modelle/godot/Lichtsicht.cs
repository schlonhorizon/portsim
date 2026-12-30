using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Modelle;

/// <summary>
/// Weiß für jede Lampe, von welchen Stellen des Wassers man sie sieht. Je Lampe entsteht eine kleine Karte: waagrecht die Himmelsrichtung, senkrecht der Abstand.
/// Gefüllt wird sie mit echten Strahlen gegen Krane, Schiffe, Container und Gebäude. Der Wassershader liest je Lampe nur einen Wert, das reicht für mehrere hundert Lampen.
/// Fährt ein Schiff oder ein Kran, entstehen die Karten im Hintergrund neu.
/// </summary>
public partial class Lichtsicht : Node
{
    public const int MaxLampen = 512, Richtungen = 512, Ringe = 128;
    /// <summary>Halbe Karte: Bei diesem Abstand in Metern liegt die mittlere Zeile. Nah bei der Lampe ist die Karte feiner.</summary>
    public const float Halb = 60;

    public sealed record Lampe(Node3D Knoten, Vector3 Versatz, Vector3 Hin, float Kegel, Color Farbe, float Kraft);
    public List<Lampe> Lampen { get; } = new();

    private Node3D _szene = null!;
    private readonly List<(Strahlnetz Netz, Transform3D Ort)> _fest = new();
    private readonly Dictionary<Werkstueck, Strahlnetz?> _netze = new();
    private readonly Dictionary<Containerlager.Typ, Strahlnetz> _kasten = new();
    private Texture2DArray? _bild;
    private byte[][] _karten = Array.Empty<byte[]>();
    private List<(Strahlnetz Netz, Transform3D Ort)> _stand = new();
    private Vector3[] _orte = Array.Empty<Vector3>();
    private Task<byte[][]>? _arbeit;
    private double _pause;
    public double LetzteDauer { get; private set; }
    public bool Fertig => _arbeit == null;

    /// <summary>Etwas Unbewegliches, das Licht aufhält: Gebäude, Boden.</summary>
    public void Fest(Werkstueck w, Transform3D ort) { if (Netz(w) is { } n) _fest.Add((n, ort)); }

    private Strahlnetz? Netz(Werkstueck w)
    {
        if (_netze.TryGetValue(w, out var n)) return n;
        var e = new List<Vector3>(); var d = w.Daten(Blatt.Fest);
        foreach (int i in d.Ecken) e.Add(d.Punkte[i]);
        return _netze[w] = e.Count == 0 ? null : new Strahlnetz(e);
    }

    private Strahlnetz Kasten(Containerlager.Typ t)
    {
        if (_kasten.TryGetValue(t, out var n)) return n;
        var w = new Werkstueck(); w.Quader(-Containerlager.Laenge(t) / 2, Containerlager.Laenge(t) / 2, 0, Containerlager.Hoehe(t), -Containermodell.B / 2, Containermodell.B / 2, 0);
        return _kasten[t] = Netz(w)!;
    }

    public void Baue(Node3D szene)
    {
        _szene = szene;
        var boden = new Werkstueck(); boden.Quader(-1500, 1500, -12, 0, -600, 0, 0);
        Fest(boden, Transform3D.Identity);
        _stand = Sammle(); _orte = Orte();
        _karten = Rechne(_stand, _orte, System.Environment.ProcessorCount);
        Lade();
    }

    /// <summary>Alles, was groß genug ist, eine Lampe zu verdecken. Fahrzeuge und Menschen gehören nicht dazu, Seile auch nicht.</summary>
    private List<(Strahlnetz, Transform3D)> Sammle()
    {
        var l = new List<(Strahlnetz, Transform3D)>(_fest);
        foreach (var k in _szene.FindChildren("*", "Node3D", true, false))
        {
            if (k is Containerlager c && c.IsVisibleInTree()) { var g = c.GlobalTransform; foreach (var (t, ort) in c.Alle) l.Add((Kasten(t), g * ort)); }
            if (k is not Exemplar e || e.Modell.Klasse is Klasse.Fahrzeug or Klasse.Mensch || !e.IsVisibleInTree()) continue;
            foreach (var t in e.Modell.Teile)
                if (!t.Name.Contains("seile") && e.Modell.Stueck(t, 1) is { } w && Netz(w) is { } n) l.Add((n, e.Teile[t.Name].GlobalTransform));
        }
        return l;
    }

    private Vector3[] Orte() { Lampen.RemoveAll(l => !IsInstanceValid(l.Knoten)); return Lampen.Select(l => l.Knoten.GlobalTransform * l.Versatz).ToArray(); }

    private byte[][] Rechne(List<(Strahlnetz Netz, Transform3D Ort)> stand, Vector3[] orte, int kerne)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        var welt = new Strahlnetz.Welt(stand);
        var karten = new byte[orte.Length][];
        Parallel.For(0, orte.Length, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, kerne) }, i => karten[i] = Karte(welt, orte[i]));
        LetzteDauer = uhr.Elapsed.TotalSeconds;
        return karten;
    }

    private static byte[] Karte(Strahlnetz.Welt welt, Vector3 lampe)
    {
        var b = new byte[Richtungen * Ringe];
        for (int y = 0; y < Ringe; y++)
        {
            float v = (y + 0.5f) / Ringe, r = Halb * v / (1 - v);
            for (int x = 0; x < Richtungen; x++)
            {
                float w = Mathf.Tau * (x + 0.5f) / Richtungen;
                var p = new Vector3(lampe.X + MathF.Cos(w) * r, Mass.Wasser + 0.02f, lampe.Z + MathF.Sin(w) * r);
                if (p.Z < 0) continue; // da ist Land
                float l = lampe.DistanceTo(p);
                b[y * Richtungen + x] = welt.Trifft(lampe, p, MathF.Min(0.7f / l, 0.5f), 0.9995f) ? (byte)0 : (byte)255;
            }
        }
        return b;
    }

    /// <summary>Was die Karte für eine Stelle des Wassers sagt. Rechnet genau wie der Shader, für die Prüfung.</summary>
    public float Frei(int lampe, Vector3 wasser)
    {
        var d = wasser - _orte[lampe]; float r = MathF.Sqrt(d.X * d.X + d.Z * d.Z);
        float u = MathF.Atan2(d.Z, d.X) / Mathf.Tau * Richtungen - 0.5f, v = Math.Clamp(r / (r + Halb) * Ringe - 0.5f, 0, Ringe - 1.001f);
        int x = (int)MathF.Floor(u), y = (int)v; float fx = u - x, fy = v - y;
        float P(int a, int b) => _karten[lampe][b * Richtungen + ((a % Richtungen) + Richtungen) % Richtungen] / 255f;
        return Mathf.Lerp(Mathf.Lerp(P(x, y), P(x + 1, y), fx), Mathf.Lerp(P(x, y + 1), P(x + 1, y + 1), fx), fy);
    }

    private static Image Bild(byte[] b) => Image.CreateFromData(Richtungen, Ringe, false, Image.Format.R8, b);

    private void Lade()
    {
        int n = _karten.Length;
        if (n == 0) return;
        if (_bild == null || _bild.GetLayers() != n)
        {
            _bild = new Texture2DArray();
            _bild.CreateFromImages(new Godot.Collections.Array<Image>(_karten.Select(Bild)));
            Stoffe.Wasser.SetShaderParameter("sicht", _bild);
        }
        else for (int i = 0; i < n; i++) _bild.UpdateLayer(Bild(_karten[i]), i);
    }

    /// <summary>Lichtmenge der Lampen beim letzten Hochladen, damit nur bei Bewegung etwas zur Grafikkarte geht.</summary>
    private Vector4[] _alt = Array.Empty<Vector4>();
    private void Hoch()
    {
        int n = Math.Min(_karten.Length, Math.Min(Lampen.Count, MaxLampen));
        var ort = new Vector4[MaxLampen];
        for (int i = 0; i < n; i++) { var o = Lampen[i].Knoten.GlobalTransform * Lampen[i].Versatz; ort[i] = new(o.X, o.Y, o.Z, Lampen[i].Kegel); }
        if (_alt.AsSpan().SequenceEqual(ort)) return;
        _alt = ort;
        var hin = new Vector4[MaxLampen]; var farbe = new Vector3[MaxLampen];
        for (int i = 0; i < n; i++)
        {
            var l = Lampen[i]; var r = (l.Knoten.GlobalTransform.Basis * l.Hin).Normalized();
            float k = l.Knoten.IsVisibleInTree() || l.Knoten is Light3D && l.Knoten.GetParentNode3D().IsVisibleInTree() ? l.Kraft : 0;
            hin[i] = new(r.X, r.Y, r.Z, k); farbe[i] = new(l.Farbe.R, l.Farbe.G, l.Farbe.B);
        }
        Stoffe.Wasser.SetShaderParameter("lampen_zahl", n);
        Stoffe.Wasser.SetShaderParameter("lampen_ort", ort); Stoffe.Wasser.SetShaderParameter("lampen_hin", hin); Stoffe.Wasser.SetShaderParameter("lampen_farbe", farbe);
    }

    private bool Bewegt()
    {
        var neu = Sammle(); var orte = Orte();
        bool gleich = neu.Count == _stand.Count && orte.Length == _orte.Length;
        for (int i = 0; gleich && i < neu.Count; i++) gleich = ReferenceEquals(neu[i].Item1, _stand[i].Netz) && neu[i].Item2.Origin.DistanceSquaredTo(_stand[i].Ort.Origin) < 0.04f && neu[i].Item2.Basis.Z.DistanceSquaredTo(_stand[i].Ort.Basis.Z) < 1e-4f && neu[i].Item2.Basis.X.DistanceSquaredTo(_stand[i].Ort.Basis.X) < 1e-4f;
        for (int i = 0; gleich && i < orte.Length; i++) gleich = orte[i].DistanceSquaredTo(_orte[i]) < 0.09f;
        if (gleich) return false;
        _stand = neu; _orte = orte;
        return true;
    }

    /// <summary>Rechnet sofort neu, falls sich etwas bewegt hat. Für Bilder und Prüfungen.</summary>
    public void Sofort()
    {
        _arbeit?.Wait(); _arbeit = null;
        Bewegt(); _karten = Rechne(_stand, _orte, System.Environment.ProcessorCount); Lade(); _alt = Array.Empty<Vector4>(); Hoch();
    }

    public override void _Process(double delta)
    {
        if (_szene == null) return;
        if (_arbeit is { IsCompleted: true }) { _karten = _arbeit.Result; _arbeit = null; Lade(); }
        Hoch();
        if (_arbeit != null || (_pause -= delta) > 0) return;
        _pause = 0.4;
        if (!Bewegt()) return;
        var (stand, orte) = (_stand, _orte);
        _arbeit = Task.Run(() => Rechne(stand, orte, System.Environment.ProcessorCount / 2)); // die andere Hälfte bleibt für das Spiel
    }
}
