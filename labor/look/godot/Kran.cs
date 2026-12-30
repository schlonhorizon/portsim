using System;
using Godot;

namespace Portsim.Look;

/// <summary>Setzt die Containerbrücke aus ihren beweglichen Teilen zusammen und klappt den Ausleger.</summary>
public partial class Kran : Node3D
{
    private Node3D _ausleger = null!, _katze = null!, _greifer = null!;
    private readonly MeshInstance3D[] _glieder = new MeshInstance3D[8];
    private readonly MeshInstance3D[] _seile = new MeshInstance3D[8];
    private float _winkel, _ziel;
    private double _zeit;

    public Node3D Ausleger => _ausleger;
    public Node3D Katze => _katze;
    /// <summary>Höhe der Containerunterkante über dem Boden.</summary>
    public float Last { get; set; } = 6.2f;
    public float KatzeZ { get; set; } = Mass.SpurZ - (Mass.SchieneWasser + Mass.SchieneLand) / 2;
    public bool Oben => _ziel > 1;

    public void Baue(Szene szene)
    {
        const float nah = 150, mittel = 420;
        szene.Stufen(Bruecke.Gestell, Vector3.Zero, "Brücke, Gestell", nah, mittel, an: this);
        _ausleger = szene.Stufen(Bruecke.Ausleger, new Vector3(0, Bruecke.GelenkY, Bruecke.GelenkZ), "Brücke, Ausleger", nah, mittel, an: this);
        _katze = szene.Stufen(Bruecke.Katze, Vector3.Zero, "Brücke, Katze", nah, mittel, an: this);
        _greifer = szene.Stufen(Bruecke.Spreader, Vector3.Zero, "Brücke, Greifrahmen", nah, mittel, an: this);
        var kiste = Containerlager.Einzeln(Containerlager.Typ.Hoch40, 0, 0.23f);
        kiste.Position = new Vector3(0, -Containermodell.Hoch, 0);
        _greifer.AddChild(kiste);
        var glied = Bruecke.Glied().Netz(Stoffe.Lack);
        for (int i = 0; i < 8; i++) AddChild(_glieder[i] = new MeshInstance3D { Mesh = glied });
        var seil = new Werkstueck { Farbe = Farben.StahlDunkel, Stoff = Stoff.Seil };
        seil.Rohr(Vector3.Zero, Vector3.Up, 0.016f, 5, deckel: false);
        var seilnetz = seil.Netz(Stoffe.Lack);
        for (int i = 0; i < 8; i++) AddChild(_seile[i] = new MeshInstance3D { Mesh = seilnetz });
        Setze();
    }

    public void Klappe(bool sofort = false)
    {
        _ziel = _ziel > 1 ? 0 : 78;
        if (sofort) { _winkel = _ziel; Setze(); }
    }

    public override void _Process(double delta)
    {
        if (_ausleger == null) return;
        _zeit += delta;
        if (_winkel != _ziel) _winkel = Mathf.MoveToward(_winkel, _ziel, (float)delta * 6.5f);
        Setze();
    }

    private void Setze()
    {
        float a = Mathf.DegToRad(_winkel);
        _ausleger.Basis = new Basis(Vector3.Right, -a);
        // Abspannung: zwei Glieder je Strang. Beim Klappen knickt das Gelenk nach unten durch.
        int n = 0;
        foreach (int s in new[] { -1, 1 })
            foreach (float z in Bruecke.Abspannung)
            {
                Vector3 oben = new(s * Bruecke.SpitzeX, Bruecke.SpitzeY, Bruecke.SpitzeZ + 0.6f);
                Vector3 Unten(float w) => new Vector3(0, Bruecke.GelenkY, Bruecke.GelenkZ) + new Basis(Vector3.Right, -w) * new Vector3(s * Bruecke.TraegerX, Bruecke.Traegermitte - Bruecke.GelenkY + 1.55f, z);
                float halb = oben.DistanceTo(Unten(0)) / 2;
                var unten = Unten(a);
                var m = (oben + unten) / 2;
                var strecke = unten - oben;
                float quer = Mathf.Sqrt(Mathf.Max(0, halb * halb - strecke.LengthSquared() / 4));
                var weg = (Vector3.Down - strecke.Normalized() * Vector3.Down.Dot(strecke.Normalized()));
                if (weg.LengthSquared() < 0.01f) weg = Vector3.Back;
                var gelenk = m + weg.Normalized() * quer;
                Spanne(_glieder[n++], oben, gelenk);
                Spanne(_glieder[n++], gelenk, unten);
            }
        // Last pendelt kaum sichtbar im Wind
        float pendel = 0.035f * Mathf.Sin((float)_zeit * 0.9f), dreh = 0.006f * Mathf.Sin((float)_zeit * 0.47f);
        const float schiene = Bruecke.Traegermitte - 0.74f;
        _katze.Position = new Vector3(0, schiene, KatzeZ);
        _greifer.Position = new Vector3(pendel * 0.5f, Last + Containermodell.Hoch, KatzeZ + pendel);
        _greifer.Basis = new Basis(Vector3.Up, dreh);
        n = 0;
        foreach (float x in new[] { -1.25f, 1.25f })
            foreach (float z in new[] { -0.72f, 0.72f })
                foreach (float d in new[] { -0.34f, 0.34f })
                {
                    Vector3 u = _greifer.Position + _greifer.Basis * new Vector3(x, 1.62f, z + d), o = _katze.Position + new Vector3(x, 0.25f, Mathf.Sign(z) * 1.25f + d * 1.2f);
                    var richtung = o - u;
                    _seile[n++].Transform = new Transform3D(new Basis(new Quaternion(Vector3.Up, richtung.Normalized())) * Basis.FromScale(new Vector3(1, richtung.Length(), 1)), u);
                }
    }

    private static void Spanne(Node3D glied, Vector3 a, Vector3 b)
    {
        var t = Werkstueck.Zwischen(a, b);
        glied.Transform = new Transform3D(t.Basis * Basis.FromScale(new Vector3(1, 1, a.DistanceTo(b))), a);
    }
}
