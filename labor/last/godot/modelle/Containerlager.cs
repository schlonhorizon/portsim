using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

/// <summary>
/// Zeichnet beliebig viele Container. Gleiche Typen einer Gruppe liegen in einem Sammelnetz je Detailstufe, die Grafikkarte wechselt nach Entfernung.
/// </summary>
public partial class Containerlager : Node3D
{
    public enum Typ { Hoch40, Normal40, Normal20, Kuehl40 }

    public static readonly float[] Grenzen = { 42, 170 }; // Meter, bis wohin Stufe 0 und 1 reichen
    private static readonly Dictionary<(Typ, int), Mesh> _netze = new();
    private readonly Dictionary<(Vector3I, Typ), List<(Transform3D, Color)>> _gruppen = new();
    public int Anzahl => Alle.Count;
    /// <summary>Alle Container dieses Lagers, im Raum des Lagers.</summary>
    public List<(Typ Typ, Transform3D Ort)> Alle { get; } = new();

    public static float Hoehe(Typ t) => t is Typ.Hoch40 or Typ.Kuehl40 ? Containermodell.Hoch : Containermodell.Normal;
    public static float Laenge(Typ t) => t == Typ.Normal20 ? Containermodell.L20 : Containermodell.L40;

    public static Mesh Netz(Typ t, int stufe)
    {
        if (_netze.TryGetValue((t, stufe), out var fertig)) return fertig;
        var w = Containermodell.Baue(Laenge(t), Hoehe(t), stufe, t == Typ.Kuehl40 ? Containermodell.Art.Kuehl : Containermodell.Art.Trocken);
        if (stufe == 0) GD.Print($"Container {t}: {w.Dreiecke} Dreiecke nah");
        return _netze[(t, stufe)] = w.Netz(Stoffe.Container(t, stufe > 0));
    }

    /// <param name="lage">Unten in der Mitte.</param>
    public void Setze(Typ t, Transform3D lage, int reederei, float zufall)
    {
        const float feld = 26;
        var o = lage.Origin;
        var gruppe = (new Vector3I(Mathf.FloorToInt(o.X / feld), 0, Mathf.FloorToInt(o.Z / feld)), t);
        if (!_gruppen.TryGetValue(gruppe, out var liste)) _gruppen[gruppe] = liste = new();
        liste.Add((lage, Lack(reederei, zufall)));
        Alle.Add((t, lage));
    }

    /// <summary>Lack mit kleiner Abweichung je Container. Im vierten Wert stecken Reederei und Zufallszahl.</summary>
    public static Color Lack(int reederei, float zufall)
    {
        var c = Gestaltungen.Alle[reederei].Lack;
        float hell = 0.92f + 0.14f * (zufall * 7.31f % 1);
        return new Color(c.R * hell, c.G * hell, c.B * hell, reederei + Mathf.Clamp(zufall, 0.01f, 0.99f));
    }

    public void Schliesse()
    {
        // Steht auf einem Container ein anderer, wird sein Rotwert negativ. Der Shader macht dann das Dach in der Fuge dunkel
        static Vector3I Ort(Vector3 o, float hoch = 0) => new(Mathf.RoundToInt(o.X), Mathf.RoundToInt((o.Y + hoch) * 4), Mathf.RoundToInt(o.Z * 2));
        var belegt = _gruppen.Values.SelectMany(l => l).Select(c => Ort(c.Item1.Origin)).ToHashSet();
        bool Verdeckt(Vector3 o, float hoch) { var k = Ort(o, hoch); for (int x = -1; x < 2; x++) for (int y = -1; y < 2; y++) for (int z = -1; z < 2; z++) if (belegt.Contains(k + new Vector3I(x, y, z))) return true; return false; }
        foreach (var ((feld, t), liste) in _gruppen)
        {
            var mitte = Vector3.Zero;
            foreach (var (l, _) in liste) mitte += l.Origin;
            mitte /= liste.Count;
            for (int stufe = 0; stufe < 3; stufe++)
            {
                var mm = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseCustomData = true, Mesh = Netz(t, stufe), InstanceCount = liste.Count };
                for (int i = 0; i < liste.Count; i++)
                {
                    var l = liste[i].Item1;
                    l.Origin -= mitte;
                    mm.SetInstanceTransform(i, l);
                    var c = liste[i].Item2;
                    mm.SetInstanceCustomData(i, Verdeckt(liste[i].Item1.Origin, Hoehe(t)) ? new Color(-Mathf.Max(c.R, 0.004f), c.G, c.B, c.A) : c);
                }
                AddChild(new MultiMeshInstance3D
                {
                    Multimesh = mm, Position = mitte, GIMode = stufe == 2 ? GeometryInstance3D.GIModeEnum.Static : GeometryInstance3D.GIModeEnum.Disabled,
                    VisibilityRangeBegin = stufe == 0 ? 0 : Grenzen[stufe - 1], VisibilityRangeEnd = stufe == 2 ? 0 : Grenzen[stufe],
                });
            }
        }
        _gruppen.Clear();
    }

    /// <summary>Ein einzelner Container, der sich bewegen lässt.</summary>
    public static Node3D Einzeln(Typ t, int reederei, float zufall)
    {
        var knoten = new Node3D();
        for (int stufe = 0; stufe < 3; stufe++)
        {
            var mm = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseCustomData = true, Mesh = Netz(t, stufe), InstanceCount = 1 };
            mm.SetInstanceTransform(0, Transform3D.Identity);
            mm.SetInstanceCustomData(0, Lack(reederei, zufall));
            knoten.AddChild(new MultiMeshInstance3D { Multimesh = mm, GIMode = GeometryInstance3D.GIModeEnum.Dynamic, VisibilityRangeBegin = stufe == 0 ? 0 : Grenzen[stufe - 1], VisibilityRangeEnd = stufe == 2 ? 0 : Grenzen[stufe] });
        }
        return knoten;
    }
}

public static partial class Stapel
{
    public const float WandX = -94, WandZ = -52;
    /// <summary>Eine Reihe, in der jede Gestaltung einmal steht, dazu vier kurze Container. Vorn ist die Seite zum Kai.</summary>
    public static void Schauwand(Containerlager lager)
    {
        for (int i = 0; i < Gestaltungen.Alle.Length + 2; i++)
        {
            var ort = new Vector3(WandX + i % 4 * 12.75f, i / 4 * Containermodell.Hoch, WandZ);
            if (i < Gestaltungen.Alle.Length)
                lager.Setze(Gestaltungen.Alle[i].Kuehl ? Containerlager.Typ.Kuehl40 : Containerlager.Typ.Hoch40, new Transform3D(Basis.Identity, ort), i, (i * 0.377f + 0.21f) % 1);
            else foreach (int s in new[] { -1, 1 })
                lager.Setze(Containerlager.Typ.Normal20, new Transform3D(new Basis(Vector3.Up, s < 0 ? Mathf.Pi : 0), ort + new Vector3(s * 3.07f, 0, 0)), i % 2 == 0 ? (s < 0 ? 0 : 3) : (s < 0 ? 6 : 8), 0.4f + 0.1f * s);
        }
    }

    /// <summary>Füllt den Block unterschiedlich hoch, wie nach ein paar Tagen Betrieb.</summary>
    public static void Fuelle(Containerlager lager)
    {
        int[,] hoch = { { 3, 4, 4, 5, 5, 4 }, { 4, 5, 5, 5, 4, 5 }, { 2, 3, 5, 5, 5, 5 }, { 2, 3, 3, 4, 4, 3 } };
        var zufall = new Random(20261230);
        for (int b = 0; b < Buchten; b++)
            for (int r = 0; r < Reihen; r++)
            {
                float y = 0;
                bool kurz = b == 0 && r is 0 or 2 && b == 0;
                for (int l = 0; l < hoch[b, r]; l++)
                {
                    bool kuehl = b == 3;
                    var typ = kuehl ? Containerlager.Typ.Kuehl40 : kurz ? Containerlager.Typ.Normal20 : zufall.NextDouble() < 0.62 ? Containerlager.Typ.Hoch40 : Containerlager.Typ.Normal40;
                    int wer = Gestaltungen.Ziehe(zufall, kuehl);
                    foreach (float dx in kurz ? new[] { -3.07f, 3.07f } : new[] { 0f })
                    {
                        // Niemand setzt auf den Millimeter ab
                        float dreh = (float)(zufall.NextDouble() - 0.5) * 0.004f + (kuehl ? Mathf.Pi : zufall.NextDouble() < 0.5 ? Mathf.Pi : 0);
                        var ort = new Vector3(BuchtX(b) + dx + (float)(zufall.NextDouble() - 0.5) * 0.05f, y, ReiheZ(r) + (float)(zufall.NextDouble() - 0.5) * 0.04f);
                        lager.Setze(typ, new Transform3D(new Basis(Vector3.Up, dreh), ort), kurz ? Gestaltungen.Ziehe(zufall, false) : wer, (float)zufall.NextDouble());
                    }
                    y += Containerlager.Hoehe(typ);
                }
            }
    }
}
