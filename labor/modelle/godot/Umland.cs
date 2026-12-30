using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

/// <summary>Einfache Umgebung außerhalb der 150 × 100 m, damit der Blick nicht im Leeren endet. Nutzt dieselben Modelle in ihren fernen Stufen.</summary>
public partial class Umland : Node3D
{
    public static readonly Vector3[] Masten = (from x in new[] { -330f, -230, -130, 130, 215, 300, 390 } from z in new[] { -47f, -128f } select new Vector3(x, 0, z)).ToArray();

    private static MeshInstance3D Fern(Mesh m, Vector3 ort, float drehung = 0) => new() { Mesh = m, Position = ort, RotationDegrees = new Vector3(0, drehung, 0), GIMode = GeometryInstance3D.GIModeEnum.Disabled };

    public void Baue(Szene szene, Containerlager lager)
    {
        var zufall = new Random(77);
        float Z(float a, float b) => a + (b - a) * (float)zufall.NextDouble();
        if (int.TryParse(Haupt.Wert("container"), out int ziel)) Grossplatz(lager, ziel, zufall);
        // Weitere Blöcke am selben Kai
        else
        foreach (var (x0, z0, buchten, reihen) in new[] { (92f, -52f, 9, 6), (92f, -84f, 9, 6), (-8f, -92f, 6, 6), (92f, -116f, 9, 6), (-215f, -52f, 9, 6), (-215f, -84f, 9, 6), (-90f, -92f, 5, 6), (235f, -52f, 9, 6), (235f, -84f, 9, 6), (-360f, -60f, 8, 6) })
            for (int b = 0; b < buchten; b++)
            {
                int stand = zufall.Next(1, 6);
                for (int r = 0; r < reihen; r++)
                {
                    float y = 0;
                    int hoch = Math.Clamp(stand + zufall.Next(-1, 2), 0, 5);
                    for (int l = 0; l < hoch; l++)
                    {
                        lager.Setze(Containerlager.Typ.Hoch40, new Transform3D(Basis.Identity, new Vector3(x0 + b * 12.75f, y, z0 - r * 2.6f)), Gestaltungen.Ziehe(zufall, false), (float)zufall.NextDouble());
                        y += Containermodell.Hoch;
                    }
                }
            }
        // Zwei Schwestern der Brücke, eine davon hochgeklappt, dazu drei am anderen Ufer
        const float kz = (Mass.SchieneWasser + Mass.SchieneLand) / 2;
        void Ferne(Kranmass m, Vector3 ort, float drehung, bool hoch, Color? farbe = null) { var k = Modelle.Kran.Stelle(m, this, ort, drehung, farbe, seile: false); if (hoch) k.Klappe(true); k.ProcessMode = ProcessModeEnum.Disabled; }
        Ferne(Kranmass.Gross, new(212, 0, kz), 0, true);
        Ferne(Kranmass.Gross, new(330, 0, kz), 0, false);
        Ferne(Kranmass.Klein, new(-290, 0, kz), 0, true);
        // Lichtmasten
        var mast = Zubehoer.Mast(2).Netz(Stoffe.Lack);
        foreach (var o in Masten) { var m = Fern(mast, o); m.Layers = Szene.MastEbene; AddChild(m); }
        // Hallen und Bäume hinter dem Terminal
        if (Haupt.Wert("container") == null)
        foreach (var (x, z, l, b, h, f) in new[] { (-60f, -196f, 110f, 42f, 11f, new Color(0.60f, 0.62f, 0.62f)), (90f, -204f, 130f, 46f, 12f, new Color(0.52f, 0.58f, 0.62f)), (240f, -192f, 90f, 40f, 9f, new Color(0.64f, 0.58f, 0.50f)), (-230f, -200f, 120f, 44f, 12f, new Color(0.58f, 0.56f, 0.52f)) })
        {
            var halle = Zubehoer.Halle(l, b, h, f);
            AddChild(Fern(halle.Netz(Stoffe.Lack), new Vector3(x, 0, z)));
            szene.Sicht.Fest(halle, new Transform3D(Basis.Identity, new Vector3(x, 0, z)));
        }
        if (Haupt.Wert("container") == null) Baeume(260, () => new Vector3(Z(-640, 640), 0, Z(-300, -245)), zufall);
        // Das andere Ufer
        const float ufer = 560;
        var land = new PlaneMesh { Size = new Vector2(5000, 1200), Material = new StandardMaterial3D { AlbedoColor = new Color(0.21f, 0.23f, 0.16f), Roughness = 1 } };
        AddChild(Fern(land, new Vector3(0, -1.2f, ufer + 600)));
        var mauer = new Werkstueck { Farbe = Farben.BetonDunkel, Stoff = Stoff.Beton };
        mauer.Quader(-2500, 2500, -5, -1.2f, ufer - 1, ufer, 0);
        AddChild(Fern(mauer.Netz(Stoffe.Lack), Vector3.Zero));
        foreach (float x in new[] { -260f, -150f, 120f }) Ferne(Kranmass.Mittel, new(x, -1.2f, ufer + 22), 180, x < -200, new Color(0.16f, 0.30f, 0.46f));
        var tank = Zubehoer.Tank(17, 15).Netz(Stoffe.Lack);
        foreach (float x in new[] { 260f, 300, 340, 385 }) foreach (float z in new[] { 40f, 84 }) AddChild(Fern(tank, new Vector3(x + Z(-3, 3), -1.2f, ufer + z)));
        foreach (float x in new[] { -420f, -40f, 30f, 520f }) AddChild(Fern(Zubehoer.Halle(80, 36, 14, new Color(0.55f, 0.56f, 0.56f)).Netz(Stoffe.Lack), new Vector3(x, -1.2f, ufer + 70), 180));
        for (int i = 0; i < 9; i++) AddChild(Fern(mast, new Vector3(-420 + i * 105, -1.2f, ufer + 45)));
        Baeume(420, () => new Vector3(Z(-1300, 1300), -1.2f, ufer + Z(120, 260)), zufall);
    }

    /// <summary>Nur für die Messung: ein voller Terminalplatz, 1,2 km lang, Blöcke 28 Buchten × 6 Reihen, drei bis fünf hoch.</summary>
    private static void Grossplatz(Containerlager lager, int ziel, Random zufall)
    {
        for (int zeile = 0; lager.Anzahl < ziel; zeile++)
            foreach (float x0 in new[] { -178f, 215f, -571f })
                for (int b = 0; b < 28; b++)
                    for (int r = 0; r < 6; r++)
                    {
                        var ort = new Vector3(x0 + b * 12.75f, 0, -50.5f - zeile * 27 - r * 2.6f);
                        if (ort.X is > -62 and < 78 && ort.Z > -76) continue; // die ausgearbeitete Ecke
                        int hoch = zufall.Next(3, 6);
                        for (int l = 0; l < hoch && lager.Anzahl < ziel; l++, ort.Y += Containermodell.Hoch)
                            lager.Setze(Containerlager.Typ.Hoch40, new Transform3D(Basis.Identity, ort), Gestaltungen.Ziehe(zufall, false), (float)zufall.NextDouble());
                    }
    }

    private void Baeume(int zahl, Func<Vector3> ort, Random zufall)
    {
        for (int art = 0; art < 3; art++)
        {
            var mm = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, Mesh = Zubehoer.Baum(art + 5).Netz(Stoffe.Lack), InstanceCount = zahl / 3 };
            for (int i = 0; i < zahl / 3; i++)
            {
                float g = 0.8f + (float)zufall.NextDouble() * 0.7f;
                mm.SetInstanceTransform(i, new Transform3D(new Basis(Vector3.Up, (float)zufall.NextDouble() * 6.28f) * Basis.FromScale(new Vector3(g, g, g)), ort()));
            }
            AddChild(new MultiMeshInstance3D { Multimesh = mm, GIMode = GeometryInstance3D.GIModeEnum.Disabled, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
        }
    }
}
