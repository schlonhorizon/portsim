using System;
using Godot;
using Portsim.Simulation;

namespace Portsim.Bild;

/// <summary>Zeichnet eine Halde. Die Höhen kommen Feld für Feld aus der Simulation und folgen ihr weich, damit nichts springt.</summary>
public partial class Haldenbild : Node3D
{
    private const float Punktabstand = 0.5f;

    private readonly float[] _ist, _soll;
    private readonly byte[] _daten;
    private readonly int _breit, _tief;
    private readonly ShaderMaterial _kies = Hafenbau.Stoff("kies");
    private readonly ImageTexture _textur;
    private int _stand = -1;
    private bool _ruht;

    public Haldenbild() : this(null!, null!) { }

    public Haldenbild(Karte karte, Haldenplatz p)
    {
        if (p == null) { (_ist, _soll, _daten, _textur) = ([], [], [], null!); return; }
        (_breit, _tief) = (p.Breit, p.Tief);
        _ist = new float[_breit * _tief];
        _soll = new float[_ist.Length];
        _daten = new byte[_ist.Length * 4];
        _textur = ImageTexture.CreateFromImage(Image.CreateEmpty(_breit, _tief, false, Image.Format.Rf));
        var masse = new Vector2(p.X1 - p.X0, p.Y1 - p.Y0) / 1000f;
        _kies.SetShaderParameter("halde", true);
        _kies.SetShaderParameter("hoehen", _textur);
        _kies.SetShaderParameter("flaeche", masse);
        _kies.SetShaderParameter("raster", Haldenplatz.Raster / 1000f);
        Position = karte.Ort(p.Achse.Welt((p.X0 + p.X1) / 2, (p.Y0 + p.Y1) / 2), Hafen.Kaihoehe / 1000f);
        Quaternion = p.Achse.Dreh();
        AddChild(new MeshInstance3D
        {
            Mesh = new PlaneMesh { Size = masse, SubdivideWidth = (int)(masse.X / Punktabstand) - 1, SubdivideDepth = (int)(masse.Y / Punktabstand) - 1, Material = _kies },
            CustomAabb = new Aabb(new Vector3(-masse.X / 2, -1, -masse.Y / 2), new Vector3(masse.X, p.Hoechstens / 1000f + 3, masse.Y)),
        });
    }

    /// <summary>Kasten um alles, was höher als ein halber Meter liegt. Null, wenn dort nichts Nennenswertes liegt.</summary>
    public (Transform3D Lage, Vector3 Halb)? Umriss { get; private set; }

    /// <param name="sofort">Ohne Übergang, nach dem Laden oder Vorspulen.</param>
    public void Zeige(Halde h, float zeit, bool sofort)
    {
        if (h.Stand != _stand || sofort)
        {
            _stand = h.Stand;
            _ruht = false;
            float oben = 0;
            int i0 = _breit, i1 = -1, j0 = _tief, j1 = -1;
            for (int j = 0; j < _tief; j++)
                for (int i = 0; i < _breit; i++)
                {
                    // Die erste Zeile der Textur liegt an der Straße
                    float hoch = _soll[(_tief - 1 - j) * _breit + i] = h.Hoehe(i, j) / 1000f;
                    oben = Mathf.Max(oben, hoch);
                    if (hoch < 0.5f) continue;
                    (i0, i1, j0, j1) = (Math.Min(i0, i), Math.Max(i1, i), Math.Min(j0, j), Math.Max(j1, j));
                }
            const float m = Haldenplatz.Raster / 1000f;
            Umriss = i1 < 0 ? null : (Transform.TranslatedLocal(new Vector3(((i0 + i1 + 1) / 2f - _breit / 2f) * m, oben / 2, (_tief / 2f - (j0 + j1 + 1) / 2f) * m)), new Vector3((i1 - i0 + 1) * m, oben, (j1 - j0 + 1) * m) / 2);
        }
        if (_ruht) return;
        float t = sofort ? 1 : 1 - Mathf.Exp(-zeit * 1.2f);
        _ruht = true;
        for (int i = 0; i < _ist.Length; i++)
        {
            float d = _soll[i] - _ist[i];
            if (Mathf.Abs(d) < 0.003f) { _ist[i] = _soll[i]; continue; }
            _ist[i] += d * t;
            _ruht &= sofort;
        }
        Buffer.BlockCopy(_ist, 0, _daten, 0, _daten.Length);
        _textur.Update(Image.CreateFromData(_breit, _tief, false, Image.Format.Rf, _daten));
    }

    /// <summary>Höhe der gezeichneten Oberfläche an einer Stelle im Bild, über dem Boden.</summary>
    public float Hoehe(Vector3 ort)
    {
        const float m = Haldenplatz.Raster / 1000f;
        var o = Transform.AffineInverse() * ort;
        int i = (int)MathF.Floor(o.X / m + _breit / 2f), z = (int)MathF.Floor(o.Z / m + _tief / 2f);
        return i < 0 || z < 0 || i >= _breit || z >= _tief ? 0 : _ist[z * _breit + i];
    }
}
