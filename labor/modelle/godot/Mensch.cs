using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

/// <summary>Eine Haltung. Ziele für Hände und Füße, daraus ergeben sich Ellbogen und Knie. +z ist vorn, +x ist links.</summary>
public sealed record Haltung(string Id, string Name)
{
    public Vector3 Huefte = new(0, 0.94f, 0);
    public float Neigung, Drehung, Kopfdrehung, Kopfneigung;     // Oberkörper und Kopf, im Bogenmaß
    public Vector3 HandL = new(0.27f, 0.90f, 0.07f), HandR = new(-0.27f, 0.90f, 0.07f), FussL = new(0.12f, 0.09f, 0.02f), FussR = new(-0.12f, 0.09f, -0.03f);
    public Vector3 PolL = new(0.5f, -0.4f, -1), PolR = new(-0.5f, -0.4f, -1);   // wohin die Ellbogen zeigen
    public Vector3 KnieL = new(0.15f, 0, 1), KnieR = new(-0.15f, 0, 1);
    public Vector3 SpitzeL = new(0.25f, 0, 1), SpitzeR = new(-0.25f, 0, 1);     // Richtung der Fußspitzen
    public float GriffL = 0.35f, GriffR = 0.35f;                                // 0 offene Hand, 1 Faust
    public Vector3 FlaecheL = new(-1, 0, 0), FlaecheR = new(1, 0, 0);           // wohin die Handflächen zeigen
    public string Beigabe = "";
    public bool Sitzt;
}

/// <summary>
/// Ein Mensch in Arbeitskleidung, 1,80 m, mit Helm 1,86 m. Der Körper ist aus weich verschmolzenen Formen gerechnet, nicht aus Kästen. Jacke, Helm und Haut sind umfärbbar.
/// </summary>
public static class Mensch
{
    public static readonly Haltung[] Haltungen =
    {
        new("mensch-stehend", "Mensch, stehend") { Kopfdrehung = 0.25f, FussL = new(0.13f, 0.09f, 0.05f) },
        new("mensch-gehend", "Mensch, gehend") { Huefte = new(0, 0.915f, 0), Neigung = 0.06f, FussL = new(0.09f, 0.10f, 0.34f), FussR = new(-0.09f, 0.2107f, -0.36f), SpitzeL = new(0.1f, 0.18f, 1), SpitzeR = new(-0.1f, -0.75f, 1), HandL = new(0.26f, 0.98f, -0.20f), HandR = new(-0.24f, 1.04f, 0.27f), GriffL = 0.6f, GriffR = 0.6f },
        new("mensch-einweisend", "Mensch, weist ein") { Kopfneigung = -0.22f, FussL = new(0.19f, 0.09f, 0), FussR = new(-0.17f, 0.09f, 0), HandL = new(0.34f, 1.94f, 0.12f), HandR = new(-0.74f, 1.44f, 0.18f), PolL = new(1, 0.2f, -0.2f), PolR = new(-0.2f, -1, -0.3f), FlaecheL = new(0, 0, 1), FlaecheR = new(0, 0, 1), GriffL = 0.02f, GriffR = 0.02f },
        new("mensch-klemmbrett", "Mensch, schreibt auf ein Klemmbrett") { Neigung = 0.05f, Kopfneigung = 0.42f, HandL = new(0.10f, 1.13f, 0.33f), HandR = new(-0.09f, 1.20f, 0.36f), PolL = new(1, -0.7f, -0.4f), PolR = new(-1, -0.7f, -0.4f), FlaecheL = new(0, 1, 0.1f), FlaecheR = new(0, -1, 0.2f), GriffL = 0.45f, GriffR = 0.8f, Beigabe = "brett" },
        new("mensch-funkgeraet", "Mensch, spricht ins Funkgerät") { Kopfdrehung = -0.35f, Kopfneigung = -0.08f, HandR = new(-0.115f, 1.555f, 0.20f), PolR = new(-0.75f, -1, -0.1f), FlaecheR = new(0.7f, 0, -0.5f), GriffR = 0.85f, HandL = new(0.27f, 0.90f, 0.05f), GriffL = 0.4f, Beigabe = "funk" },
        new("mensch-sitzend-pult", "Mensch, sitzt am Steuerpult") { Sitzt = true, Huefte = new(0, 0.115f, -0.06f), Neigung = 0.10f, Kopfneigung = 0.38f, FussL = new(0.13f, -0.36f, 0.50f), FussR = new(-0.13f, -0.36f, 0.50f), HandL = new(0.41f, 0.31f, 0.27f), HandR = new(-0.41f, 0.31f, 0.27f), PolL = new(0.6f, -0.6f, -1), PolR = new(-0.6f, -0.6f, -1), FlaecheL = new(0, -1, 0), FlaecheR = new(0, -1, 0), GriffL = 0.7f, GriffR = 0.7f },
        new("mensch-sitzend-lenkrad", "Mensch, sitzt am Lenkrad") { Sitzt = true, Huefte = new(0, 0.115f, -0.06f), Neigung = -0.06f, Kopfdrehung = 0.12f, FussL = new(0.13f, -0.32f, 0.52f), FussR = new(-0.13f, -0.32f, 0.52f), HandL = new(0.185f, 0.40f, 0.43f), HandR = new(-0.185f, 0.40f, 0.43f), PolL = new(1, -0.9f, -0.3f), PolR = new(-1, -0.9f, -0.3f), FlaecheL = new(-0.6f, -0.2f, 0.6f), FlaecheR = new(0.6f, -0.2f, 0.6f), GriffL = 0.8f, GriffR = 0.8f },
    };

    public static readonly Color Orange = new(0.90f, 0.33f, 0.07f), Gelb = new(0.80f, 0.87f, 0.13f), Rot = new(0.72f, 0.12f, 0.09f), Blau = new(0.13f, 0.24f, 0.40f);
    public static readonly Color HelmWeiss = new(0.90f, 0.90f, 0.88f), HelmGelb = new(0.95f, 0.76f, 0.08f), HelmBlau = new(0.12f, 0.33f, 0.62f), HelmRot = new(0.75f, 0.13f, 0.10f);
    public static readonly Color[] Haut = { new(0.87f, 0.68f, 0.56f), new(0.76f, 0.55f, 0.42f), new(0.55f, 0.37f, 0.26f), new(0.36f, 0.24f, 0.17f) };

    private static readonly Dictionary<string, Modell> _fertig = new();
    public static Modell Modell(string id)
    {
        if (_fertig.TryGetValue(id, out var m)) return m;
        var h = Haltungen.First(x => x.Id == id);
        m = new Modell { Id = h.Id, Name = h.Name, Klasse = Klasse.Mensch, Vorn = Modelle.Modell.PlusZVorn, Farben = new[] { Orange, HelmWeiss, Haut[0] }, Grenzen = (22, 90) };
        // In der Datei stehen auch Sitzende mit den Sohlen auf 0, der Sitz ist ein eigener Punkt
        float sitz = 0;
        foreach (var p in Baue(h, 0).Daten(Blatt.Fest).Punkte) sitz = Mathf.Max(sitz, -p.Y);
        m.Mit("koerper", null, new Vector3(0, h.Sitzt ? sitz : 0, 0), s => Aufstellen(Baue(h, s), h.Sitzt ? sitz : 0));
        if (h.Sitzt) m.Punkt("sitz", "koerper", Vector3.Zero);
        m.Punkt("augen", "koerper", Rahmen(h).Kopf * new Vector3(0, 0.02f, 0.10f));
        return _fertig[id] = m;
    }

    /// <summary>Schiebt den Körper so, dass die tiefste Stelle genau um „tief“ unter dem Ursprung liegt.</summary>
    private static Werkstueck Aufstellen(Werkstueck w, float tief)
    {
        var p = w.Daten(Blatt.Fest).Punkte;
        float y = p.Min(q => q.Y) + tief;
        for (int i = 0; i < p.Count; i++) p[i] -= new Vector3(0, y, 0);
        return w;
    }

    /// <summary>Setzt jemanden auf den Fahrersitz eines Modells. „blick“ ist die Fahrtrichtung im Raum des Bauteils.</summary>
    public static Exemplar Fahrer(Exemplar an, Vector3 blick, bool lenkrad, Color jacke, Color helm, int haut)
    {
        var (_, eltern, ort) = an.Modell.Punkte.First(p => p.Name == "fahrersitz");
        var e = Exemplar.Stelle(Modell(lenkrad ? "mensch-sitzend-lenkrad" : "mensch-sitzend-pult"), an.Teile[eltern], ort, Mathf.RadToDeg(Mathf.Atan2(blick.X, blick.Z)), jacke, helm, Haut[haut], false);
        e.Position = ort - new Vector3(0, e.Modell.Teile[0].Ort.Y, 0);
        return e;
    }

    // ---------------------------------------------------------------- Formen als Abstandsfelder

    private static float Glatt(float a, float b, float k) { float h = MathF.Max(k - MathF.Abs(a - b), 0) / k; return MathF.Min(a, b) - h * h * k * 0.25f; }
    private static float Glatt3(float a, float b, float k) => -Glatt(-a, -b, k); // weicher Schnitt statt Vereinigung
    private static float Kegel(Vector3 p, Vector3 a, Vector3 b, float ra, float rb) { var ab = b - a; float t = Math.Clamp((p - a).Dot(ab) / ab.LengthSquared(), 0, 1); return p.DistanceTo(a + ab * t) - ra - (rb - ra) * t; }
    private static float Ei(Vector3 p, Vector3 m, Vector3 r) { p -= m; float a = (p / r).Length(), b = (p / (r * r)).Length(); return b < 1e-5f ? -MathF.Min(r.X, MathF.Min(r.Y, r.Z)) : a * (a - 1) / b; }
    private static float Klotz(Vector3 p, Vector3 h, float r) { var q = p.Abs() - h + Vector3.One * r; return q.Max(Vector3.Zero).Length() + MathF.Min(MathF.Max(q.X, MathF.Max(q.Y, q.Z)), 0) - r; }

    private sealed record Gelenke(Transform3D Rumpf, Transform3D Kopf, Vector3[] Schulter, Vector3[] Ellbogen, Vector3[] Hand, Vector3[] Huefte, Vector3[] Knie, Vector3[] Fuss);

    private static Vector3 Beuge(Vector3 a, Vector3 b, float l1, float l2, Vector3 pol)
    {
        var d = b - a; float l = MathF.Min(d.Length(), (l1 + l2) * 0.999f); d = d.Normalized();
        float q = (l1 * l1 - l2 * l2 + l * l) / (2 * l), h = MathF.Sqrt(MathF.Max(0, l1 * l1 - q * q));
        return a + d * q + (pol - d * pol.Dot(d)).Normalized() * h;
    }

    private static Gelenke Rahmen(Haltung h)
    {
        // Rumpf: Ursprung in der Hüfte. Kopf: Ursprung in der Kopfmitte
        var rumpf = new Transform3D(new Basis(Vector3.Up, h.Drehung) * new Basis(Vector3.Right, h.Neigung), h.Huefte);
        var hals = rumpf * new Vector3(0, 0.605f, -0.005f);
        var kopfdreh = new Basis(Vector3.Up, h.Drehung + h.Kopfdrehung) * new Basis(Vector3.Right, h.Neigung * 0.5f + h.Kopfneigung);
        var kopf = new Transform3D(kopfdreh, hals + kopfdreh * new Vector3(0, 0.125f, 0.022f));
        var schulter = new[] { rumpf * new Vector3(0.182f, 0.515f, -0.01f), rumpf * new Vector3(-0.182f, 0.515f, -0.01f) };
        var hand = new[] { h.HandL, h.HandR };
        for (int i = 0; i < 2; i++) { var d = hand[i] - schulter[i]; if (d.Length() > 0.565f) hand[i] = schulter[i] + d.Normalized() * 0.565f; }
        var huefte = new[] { rumpf.Origin + rumpf.Basis * new Vector3(0.088f, 0, 0), rumpf.Origin + rumpf.Basis * new Vector3(-0.088f, 0, 0) };
        var fuss = new[] { h.FussL, h.FussR };
        return new(rumpf, kopf, schulter, new[] { Beuge(schulter[0], hand[0], 0.295f, 0.275f, h.PolL), Beuge(schulter[1], hand[1], 0.295f, 0.275f, h.PolR) }, hand,
            huefte, new[] { Beuge(huefte[0], fuss[0], 0.43f, 0.425f, h.KnieL), Beuge(huefte[1], fuss[1], 0.43f, 0.425f, h.KnieR) }, fuss);
    }

    private static Werkstueck Baue(Haltung h, int stufe)
    {
        var w = new Werkstueck { Farbe = Werkstueck.Wahl(1), Stoff = Stoff.Matt, Schmutz = 0.12f };
        var g = Rahmen(h);
        Color jacke = Werkstueck.Wahl(1), helm = Werkstueck.Wahl(2), haut = Werkstueck.Wahl(3), hose = new(0.10f, 0.125f, 0.175f), stiefel = new(0.075f, 0.070f, 0.066f), handschuh = new(0.30f, 0.31f, 0.31f), streifen = new(0.80f, 0.82f, 0.82f);
        if (stufe == 2)
        {
            w.Traeger(g.Rumpf * new Vector3(0, -0.06f, 0), g.Rumpf * new Vector3(0, 0.55f, 0), 0.36f, 0.22f, 0, g.Rumpf.Basis.Z);
            for (int i = 0; i < 2; i++)
            {
                w.Rohr(g.Schulter[i], g.Ellbogen[i], 0.06f, 4, 0.05f); w.Rohr(g.Ellbogen[i], g.Hand[i] + (g.Hand[i] - g.Ellbogen[i]).Normalized() * 0.14f, 0.05f, 4, 0.03f);
                using (w.Aus(hose, Stoff.Matt, 0.1f)) { w.Rohr(g.Huefte[i], g.Knie[i], 0.09f, 4, 0.065f); w.Rohr(g.Knie[i], g.Fuss[i], 0.065f, 4, 0.055f); }
                var v = (i == 0 ? h.SpitzeL : h.SpitzeR).Normalized(); var q = Vector3.Up.Cross(v).Normalized();
                using (w.Aus(stiefel, Stoff.Matt, 0.1f)) using (w.Bei(new Transform3D(new Basis(q, v.Cross(q), v), g.Fuss[i]))) w.Quader(new Vector3(0, -0.045f, 0.068f), new Vector3(0.095f, 0.09f, 0.296f), 0);
            }
            if (h.Beigabe == "brett") using (w.Aus(Farben.Weiss, Stoff.Matt, 0)) using (w.Bei(new Transform3D(new Basis(Vector3.Right, 0.45f), g.Hand[0] + (g.Hand[0] - g.Ellbogen[0]).Normalized() * 0.07f + new Vector3(-0.09f, 0.030f, 0.05f)))) w.Quader(Vector3.Zero, new Vector3(0.235f, 0.008f, 0.32f), 0);
            using (w.Aus(haut, Stoff.Matt, 0)) w.Rohr(g.Kopf * new Vector3(0, -0.13f, 0), g.Kopf * new Vector3(0, 0.06f, 0), 0.085f, 6);
            using (w.Aus(helm, Stoff.Kunststoff, 0)) w.Rohr(g.Kopf * new Vector3(0, 0.03f, 0), g.Kopf * new Vector3(0, 0.155f, 0), 0.13f, 6, 0.07f);
            return w;
        }
        float fein = stufe == 0 ? 1 : 2.3f;
        var zurueck = g.Rumpf.AffineInverse();

        // ---- Jacke: Rumpf und Ärmel
        float Rumpf(Vector3 q)
        {
            float d = Glatt(Ei(q, new(0, 0.40f, 0.004f), new(0.188f, 0.235f, 0.128f)), Ei(q, new(0, 0.06f, 0.010f), new(0.176f, 0.36f, 0.134f)), 0.12f);
            d = Glatt(d, MathF.Max((MathF.Sqrt(q.X * q.X / (0.198f * 0.198f) + q.Z * q.Z / (0.138f * 0.138f)) - 1) * 0.138f, MathF.Abs(q.Y + 0.05f) - 0.15f), 0.07f); // Schoß
            d = Glatt(d, Kegel(q, new(-0.155f, 0.525f, -0.012f), new(0.155f, 0.525f, -0.012f), 0.062f, 0.062f), 0.10f);
            d = Glatt(d, Kegel(q, new(0, 0.52f, -0.012f), new(0, 0.585f, -0.008f), 0.080f, 0.063f), 0.05f);
            return d;
        }
        float saum = h.Sitzt ? -0.02f : -0.13f;
        w.Farbe = jacke;
        var alle = new List<Vector3>(g.Schulter.Concat(g.Ellbogen).Concat(g.Hand)) { g.Rumpf * new Vector3(0, saum, 0), g.Rumpf * new Vector3(0, 0.66f, 0) };
        float Jacke(Vector3 p)
        {
            var q = zurueck * p;
            float d = Rumpf(q);
            for (int i = 0; i < 2; i++) d = Glatt(d, Kegel(p, g.Huefte[i], g.Huefte[i].Lerp(g.Knie[i], 0.22f), 0.108f, 0.103f), 0.03f); // der Schoß folgt den Beinen
            for (int i = 0; i < 2; i++)
            {
                var puls = g.Hand[i];
                float a = Kegel(p, g.Schulter[i], g.Ellbogen[i], 0.071f, 0.055f), b = Kegel(p, g.Ellbogen[i], puls, 0.057f, 0.043f);
                float arm = Glatt(a, b, 0.02f);
                float nah = MathF.Max(0, 1 - p.DistanceTo(g.Ellbogen[i]) / 0.13f); // am Ellbogen staut sich der Stoff
                arm += 0.0045f * nah * MathF.Sin((p - g.Ellbogen[i]).Dot((puls - g.Schulter[i]).Normalized()) * 150);
                d = Glatt(d, arm, 0.045f);
            }
            // Falten im Stoff
            return d + 0.0035f * MathF.Sin(p.Y * 37 + p.X * 11) * MathF.Sin(p.X * 19 + p.Z * 23 + p.Y * 7);
        }
        var schnitte = new List<(Vector3, Vector3, float)> { (g.Rumpf * new Vector3(0, saum, 0), -g.Rumpf.Basis.Y, 9) };
        for (int i = 0; i < 2; i++) { var r = (g.Hand[i] - g.Ellbogen[i]).Normalized(); schnitte.Add((g.Hand[i] + r * 0.004f, r, 0.10f)); }
        Haut3(w, Jacke, alle, 0.17f, 0.0392f * fein, schnitte);
        // Für die Streifen: der Rumpf mit Falten, Arme tragen höchstens 2 cm auf
        float Bauch(Vector3 p) { float d = Rumpf(zurueck * p); for (int i = 0; i < 2; i++) d = Glatt(d, Kegel(p, g.Huefte[i], g.Huefte[i].Lerp(g.Knie[i], 0.22f), 0.108f, 0.103f), 0.03f); return MathF.Max(Jacke(p), d - 0.02f); }

        // ---- Hose
        w.Farbe = hose;
        Haut3(w, p =>
        {
            var q = zurueck * p;
            float d = Ei(q, new(0, -0.015f, 0.0f), new(0.160f, 0.135f, 0.118f));
            for (int i = 0; i < 2; i++)
            {
                float a = Kegel(p, g.Huefte[i], g.Knie[i], 0.092f, 0.067f), b = Kegel(p, g.Knie[i], g.Fuss[i] + (g.Knie[i] - g.Fuss[i]).Normalized() * 0.09f, 0.067f, 0.060f);
                d = Glatt(d, Glatt(a, b, 0.03f), 0.035f);
            }
            return d + 0.0035f * MathF.Sin(p.Y * 41 + p.Z * 9) * MathF.Sin(p.X * 21 + p.Z * 27);
        }, new List<Vector3>(g.Huefte.Concat(g.Knie).Concat(g.Fuss)), 0.17f, 0.044f * fein);

        for (int i = 0; i < 2; i++)
        {
            // ---- Stiefel
            var vorn = (i == 0 ? h.SpitzeL : h.SpitzeR).Normalized();
            var quer = Vector3.Up.Cross(vorn).Normalized();
            var fuss = new Transform3D(new Basis(quer, vorn.Cross(quer), vorn), g.Fuss[i]);
            var fz = fuss.AffineInverse(); var schaft = (g.Knie[i] - g.Fuss[i]).Normalized();
            float Stiefel(Vector3 p)
            {
                var q = fz * p;
                float d = Glatt(Ei(q, new(0, -0.030f, 0.115f), new(0.049f, 0.050f, 0.098f)), Ei(q, new(0, -0.022f, -0.015f), new(0.044f, 0.066f, 0.066f)), 0.05f);
                float rand = Kegel(new(q.X, 0, q.Z), new(0, 0, -0.034f), new(0, 0, 0.162f), 0.041f, 0.049f); // unten so breit wie die Sohle
                d = Glatt(d, Glatt3(rand, MathF.Abs(q.Y + 0.066f) - 0.026f, 0.02f), 0.035f);
                d = Glatt(d, Kegel(p, g.Fuss[i], g.Fuss[i] + schaft * 0.13f, 0.047f, 0.052f), 0.04f);
                return MathF.Max(d, -0.076f - q.Y);
            }
            w.Farbe = stiefel;
            Haut3(w, Stiefel, new[] { fuss * new Vector3(0, -0.07f, -0.06f), fuss * new Vector3(0, -0.07f, 0.20f), g.Fuss[i] + schaft * 0.13f }, 0.075f, 0.030f * fein);
            using (w.Aus(new Color(0.16f, 0.155f, 0.15f), Stoff.Gummi, 0.3f)) // Sohle
                using (w.Bei(fuss * new Transform3D(new Basis(Vector3.Right, Mathf.Pi / 2), Vector3.Zero)))
                {
                    int n = stufe == 0 ? 16 : 8;
                    w.Prisma(Enumerable.Range(0, n).Select(k => { float a = Mathf.Tau * k / n, z = Mathf.Cos(a), x = Mathf.Sin(a); return z > 0 ? new Vector2(x * 0.053f, 0.163f + z * 0.053f) : new Vector2(x * 0.045f, -0.035f + z * 0.045f); }).ToArray(), 0.070f, 0.090f, 0);
                }

            // ---- Hände in Handschuhen
            var arm = (g.Hand[i] - g.Ellbogen[i]).Normalized();
            var flaeche = i == 0 ? h.FlaecheL : h.FlaecheR; flaeche = (flaeche - arm * flaeche.Dot(arm)).Normalized();
            var seite = arm.Cross(flaeche); // zum Daumen oder weg davon
            float daumen = seite.Dot(i == 0 ? h.FlaecheL.Cross(Vector3.Down) : Vector3.Down.Cross(h.FlaecheR)) >= 0 ? 1 : -1;
            if (h.Sitzt || h.Beigabe != "") daumen = i == 0 ? -1 : 1;
            float griff = i == 0 ? h.GriffL : h.GriffR;
            var puls2 = g.Hand[i];
            var ballen = puls2 + arm * 0.055f;
            var handdreh = new Basis(seite, arm, flaeche).Orthonormalized().Transposed();
            Vector3 Knick(float w1, float l) => (arm * MathF.Cos(w1) + flaeche * MathF.Sin(w1)) * l;
            var finger = new List<(Vector3, Vector3, Vector3)>();
            for (int f = 0; f < 4; f++)
            {
                float s = (f - 1.5f) * 0.0205f, l = f is 1 or 2 ? 1 : 0.87f;
                var a = puls2 + arm * 0.088f + seite * s; var b = a + Knick(griff * 1.5f + 0.08f, 0.042f * l); var c = b + Knick(griff * 3.0f + 0.16f, 0.038f * l);
                finger.Add((a, b, c));
            }
            { var a = puls2 + arm * 0.030f + seite * daumen * 0.028f; var b = a + (arm * 0.7f + seite * daumen * 0.8f + flaeche * griff * 0.8f).Normalized() * 0.038f; finger.Add((a, b, b + (arm * 0.9f + seite * daumen * (0.5f - griff) + flaeche * griff).Normalized() * 0.032f)); }
            w.Farbe = handschuh;
            Haut3(w, p =>
            {
                float d = Ei(handdreh * (p - ballen), Vector3.Zero, new(0.042f, 0.052f, 0.021f));
                d = Glatt(d, Kegel(p, puls2 - arm * 0.03f, puls2 + arm * 0.02f, 0.034f, 0.028f), 0.03f);
                foreach (var (a, b, c) in finger) d = Glatt(d, MathF.Min(Kegel(p, a, b, 0.0115f, 0.0105f), Kegel(p, b, c, 0.0105f, 0.0090f)), 0.010f);
                return d;
            }, finger.SelectMany(f => new[] { f.Item1, f.Item2, f.Item3 }).Append(puls2).ToArray(), 0.05f, 0.0150f * fein * (stufe == 1 ? 1.3f : 1));
        }

        // ---- Kopf
        var kz = g.Kopf.AffineInverse();
        w.Farbe = haut;
        Haut3(w, p =>
        {
            var q = kz * p; var s = new Vector3(MathF.Abs(q.X), q.Y, q.Z);
            float d = Glatt(Ei(q, new(0, 0.030f, -0.012f), new(0.076f, 0.092f, 0.095f)), Ei(q, new(0, -0.040f, 0.022f), new(0.058f, 0.075f, 0.068f)), 0.05f); // Schädel, Kiefer
            d = Glatt(d, Ei(q, new(0, -0.092f, 0.066f), new(0.026f, 0.020f, 0.022f)), 0.03f);                                // Kinn
            d = Glatt(d, Kegel(q, new(0, 0.022f, 0.082f), new(0, -0.018f, 0.104f), 0.009f, 0.0125f), 0.016f);                 // Nase
            d = Glatt(d, Kegel(s, new(0.014f, 0.032f, 0.080f), new(0.044f, 0.030f, 0.068f), 0.010f, 0.008f), 0.016f);        // Brauen
            d = Glatt(d, Ei(s, new(0.034f, -0.022f, 0.066f), new(0.022f, 0.018f, 0.016f)), 0.02f);                           // Wangen
            d = Glatt(d, Kegel(s, new(0.004f, -0.054f, 0.083f), new(0.018f, -0.056f, 0.076f), 0.0075f, 0.005f), 0.008f);     // Lippen
            d = MathF.Min(d, Ei(s, new(0.080f, 0.002f, -0.012f), new(0.010f, 0.030f, 0.019f)));                              // Ohren
            return Glatt(d, Kegel(q, new(0, -0.06f, -0.018f), new(0, -0.165f, -0.030f), 0.052f, 0.056f), 0.025f);            // Hals
        }, new[] { g.Kopf * new Vector3(0, 0.12f, 0), g.Kopf * new Vector3(0, -0.18f, -0.03f), g.Kopf * new Vector3(0, 0, 0.07f), g.Kopf * new Vector3(0.05f, 0, 0), g.Kopf * new Vector3(-0.05f, 0, 0), g.Kopf * new Vector3(0, 0, -0.07f) }, 0.055f, 0.0165f * fein);
        // Haare unter dem Helm
        w.Farbe = new Color(0.14f, 0.10f, 0.075f);
        Haut3(w, p => { var q = kz * p; return MathF.Max(MathF.Max(Ei(q, new(0, 0.026f, -0.016f), new(0.082f, 0.098f, 0.101f)), q.Z - 0.022f - MathF.Max(0, q.Y) * 0.4f), -0.055f - q.Y + MathF.Max(0, q.Z) * 1.8f); },
            new[] { g.Kopf * new Vector3(0, 0.08f, -0.03f), g.Kopf * new Vector3(0, -0.04f, -0.06f) }, 0.095f, 0.021f * fein);
        // Schutzbrille mit Bügeln, darunter bleiben die Augen verborgen
        using (w.Bei(g.Kopf))
        {
            using (w.Aus(new Color(0.045f, 0.05f, 0.055f), Stoff.Kunststoff, 0))
            {
                int n = stufe == 0 ? 12 : 6;
                Vector3 B(int k, float y) { float a = Mathf.Lerp(-1.15f, 1.15f, (float)k / n); float hoch = y > 0 ? 0.026f : 0.006f - 0.006f * Mathf.Cos(a * 2.6f); return new Vector3(Mathf.Sin(a) * 0.079f, y > 0 ? hoch : -0.004f - hoch, 0.006f + Mathf.Cos(a) * 0.090f); }
                for (int k = 0; k < n; k++) w.Platte(B(k, -1), B(k + 1, -1), B(k + 1, 1), B(k, 1), new Vector3(0, 0, -0.02f));
                foreach (int s in new[] { -1, 1 }) w.Rohr(new(s * 0.074f, 0.022f, 0.040f), new(s * 0.081f, 0.014f, -0.030f), 0.0035f, 4);
            }
            if (stufe == 0) using (w.Aus(new Color(0.12f, 0.12f, 0.12f), Stoff.Matt, 0)) foreach (int s in new[] { -1, 1 }) // Kinnriemen
                w.Leitung(new List<Vector3> { new(s * 0.088f, 0.045f, 0.010f), new(s * 0.080f, -0.035f, 0.030f), new(s * 0.050f, -0.095f, 0.050f), new(0, -0.114f, 0.064f) }, 0.0035f, 4);
        }
        // ---- Helm: Schale, Rippen, Schirm
        using (w.Aus(helm, Stoff.Kunststoff, 0.05f))
        {
            using var _ = w.Bei(g.Kopf * new Transform3D(new Basis(Vector3.Right, -0.07f), new Vector3(0, 0.045f, -0.006f)));
            int n = stufe == 0 ? 28 : 12, z = stufe == 0 ? 7 : 3;
            var p = new Vector3[n + 1, z + 5];
            for (int i = 0; i <= n; i++)
            {
                float a = Mathf.Tau * i / n, sx = Mathf.Sin(a), sz = Mathf.Cos(a), vorn = Mathf.Max(0, sz) * Mathf.Max(0, sz);
                Vector3 Rand(float weit, float y) => new(sx * (0.106f + weit), y, sz * (0.130f + weit));
                for (int j = 0; j <= z; j++) { float t = Mathf.Pi / 2 * j / z; p[i, j] = new Vector3(sx * 0.106f * Mathf.Sin(t), 0.108f * Mathf.Cos(t), sz * 0.130f * Mathf.Sin(t)); }
                float schirm = 0.010f + 0.036f * vorn, tief = 0.010f * vorn;
                p[i, z + 1] = Rand(schirm, -0.003f - tief); p[i, z + 2] = Rand(schirm + 0.002f, -0.008f - tief); p[i, z + 3] = Rand(schirm - 0.003f, -0.012f - tief); p[i, z + 4] = Rand(-0.014f, -0.006f);
            }
            w.Gewebe(p, m => new Vector3(0, 0.0f, 0), true);
            foreach (float x in new[] { -0.040f, 0, 0.040f }) // Rippen
            {
                float hoch = 0.108f * Mathf.Sqrt(1 - x * x / (0.106f * 0.106f)), lang = 0.130f * Mathf.Sqrt(1 - x * x / (0.106f * 0.106f)), dick = x == 0 ? 0.0125f : 0.0090f;
                int k = stufe == 0 ? 9 : 4;
                w.Leitung(Enumerable.Range(0, k).Select(i => { float t = Mathf.Lerp(-1.12f, 1.12f, (float)i / (k - 1)); return new Vector3(x, Mathf.Cos(t) * (hoch - 0.002f), Mathf.Sin(t) * (lang - 0.002f)); }).ToList(), dick, stufe == 0 ? 6 : 4);
            }
        }

        // ---- Reflexstreifen: Bänder, die auf der Oberfläche liegen
        using (w.Aus(streifen, Stoff.Kunststoff, 0.05f))
        {
            int n = stufe == 0 ? 28 : 12;
            foreach (float y in new[] { 0.10f, 0.27f }) Band(w, n, 0.05f, a => (g.Rumpf * new Vector3(0, y, 0), g.Rumpf.Basis * new Vector3(MathF.Sin(a), 0, MathF.Cos(a)), g.Rumpf.Basis.Y), Bauch, 0.0105f);
            if (stufe == 0) using (w.Aus(new Color(0.10f, 0.10f, 0.11f), Stoff.Matt, 0)) Band(w, 14, 0.011f, a => (g.Rumpf * new Vector3(0, a, 0), g.Rumpf.Basis.Z, g.Rumpf.Basis.X), Bauch, 0.0080f, saum + 0.02f, 0.50f); // Reißverschluss
            foreach (int s in new[] { -1, 1 }) // über die Schultern
                Band(w, n / 2 + 2, 0.045f, a => (g.Rumpf * new Vector3(s * 0.098f, 0.32f, 0), g.Rumpf.Basis * new Vector3(0, MathF.Cos(a), MathF.Sin(a)), g.Rumpf.Basis.X), Jacke, 0.0085f, -1.75f, 1.75f);
            for (int i = 0; i < 2; i++)
            {
                var a0 = g.Ellbogen[i]; var b0 = g.Hand[i]; var c0 = g.Schulter[i];
                Ringe(w, n / 2, 0.045f, a0.Lerp(b0, 0.45f), (b0 - a0).Normalized(), 0.0555f); Ringe(w, n / 2, 0.045f, c0.Lerp(a0, 0.60f), (a0 - c0).Normalized(), 0.0665f);
                var k0 = g.Knie[i]; var f0 = g.Fuss[i];
                foreach (float t in new[] { 0.28f, 0.48f }) Ringe(w, n / 2, 0.045f, k0.Lerp(f0, t), (f0 - k0).Normalized(), 0.0700f);
            }
        }
        // ---- Beigaben
        var hr = g.Hand[1] + (g.Hand[1] - g.Ellbogen[1]).Normalized() * 0.07f; var hl = g.Hand[0] + (g.Hand[0] - g.Ellbogen[0]).Normalized() * 0.07f;
        if (h.Beigabe == "brett")
        {
            using var _ = w.Bei(new Transform3D(new Basis(Vector3.Right, 0.45f), hl + new Vector3(-0.09f, 0.030f, 0.05f)));
            using (w.Aus(new Color(0.42f, 0.29f, 0.17f), Stoff.Matt, 0.1f)) w.Quader(new Vector3(0, 0, 0), new Vector3(0.235f, 0.006f, 0.32f), 0.002f);
            using (w.Aus(Farben.Weiss, Stoff.Matt, 0)) w.Quader(new Vector3(0, 0.004f, -0.008f), new Vector3(0.21f, 0.002f, 0.29f), 0);
            using (w.Aus(Farben.Stahl, Stoff.Stahl, 0)) w.Quader(new Vector3(0, 0.008f, 0.145f), new Vector3(0.10f, 0.012f, 0.03f), 0.003f);
            using (w.Aus(Farben.Schwarz, Stoff.Matt, 0)) for (int i = 0; i < 7; i++) w.Quader(new Vector3(-0.02f, 0.0053f, 0.09f - i * 0.028f), new Vector3(0.14f, 0.0006f, 0.004f), 0);
        }
        if (h.Beigabe == "funk") using (w.Aus(Farben.Schwarz, Stoff.Kunststoff, 0))
        {
            var o = hr + new Vector3(0.012f, 0.0f, 0.004f);
            w.Quader(o, new Vector3(0.036f, 0.125f, 0.058f), 0.006f); w.Rohr(o + new Vector3(0, 0.06f, -0.018f), o + new Vector3(0, 0.20f, -0.018f), 0.006f, 6);
        }
        return w;
    }

    /// <summary>Ein Band, das vom Inneren nach außen bis zur Oberfläche gesucht wird. „strahl“ gibt je Winkel Anfang, Richtung und Breitenachse.</summary>
    private static void Band(Werkstueck w, int n, float breit, Func<float, (Vector3 Von, Vector3 Hin, Vector3 Quer)> strahl, Func<Vector3, float> feld, float ueber, float a0 = 0, float a1 = Mathf.Tau)
    {
        var p = new Vector3[(n + 1) * 2]; var m = new Vector3[(n + 1) * 2]; var ecken = new List<int>();
        for (int i = 0; i <= n; i++) for (int s = 0; s < 2; s++)
        {
            var (von, hin, quer) = strahl(Mathf.Lerp(a0, a1, (float)i / n));
            von += quer * (s - 0.5f) * breit;
            float t = 0;
            while (t < 0.4f && feld(von + hin * (t + 0.008f)) < 0) t += 0.008f; // erster Austritt, dann einkreisen
            float u = t, o = t + 0.008f;
            for (int k = 0; k < 8; k++) { t = (u + o) / 2; if (feld(von + hin * t) < 0) u = t; else o = t; }
            p[i * 2 + s] = von + hin * (t + ueber); m[i * 2 + s] = Gefaelle(feld, von + hin * t);
        }
        for (int i = 0; i < n; i++) Viereck(p, m, ecken, i * 2, i * 2 + 1, i * 2 + 3, i * 2 + 2);
        w.Netzstueck(p, m, ecken);
    }
    private static void Ringe(Werkstueck w, int n, float breit, Vector3 mitte, Vector3 achse, float r)
    {
        var x = achse.Cross(Mathf.Abs(achse.Y) > 0.8f ? Vector3.Right : Vector3.Up).Normalized(); var y = achse.Cross(x);
        Band(w, n, breit, a => (mitte, x * MathF.Cos(a) + y * MathF.Sin(a), achse), p => (p - mitte - achse * (p - mitte).Dot(achse)).Length() - r, 0);
    }

    private static Vector3 Gefaelle(Func<Vector3, float> f, Vector3 p)
    {
        const float e = 0.003f;
        return new Vector3(f(p + new Vector3(e, 0, 0)) - f(p - new Vector3(e, 0, 0)), f(p + new Vector3(0, e, 0)) - f(p - new Vector3(0, e, 0)), f(p + new Vector3(0, 0, e)) - f(p - new Vector3(0, 0, e))).Normalized();
    }

    /// <summary>Zwei Dreiecke, so herum, dass sie zur Normale passen.</summary>
    private static void Viereck(IReadOnlyList<Vector3> p, IReadOnlyList<Vector3> n, List<int> aus, int a, int b, int c, int d)
    {
        void Drei(int i, int j, int k)
        {
            var q = (p[k] - p[i]).Cross(p[j] - p[i]); // Godot: vorn ist im Uhrzeigersinn
            if (q.LengthSquared() < 1e-14f) return;
            if (q.Dot(n[i] + n[j] + n[k]) >= 0) { aus.Add(i); aus.Add(j); aus.Add(k); } else { aus.Add(i); aus.Add(k); aus.Add(j); }
        }
        // Die kürzere Diagonale gibt die ruhigere Fläche
        if (p[a].DistanceSquaredTo(p[c]) <= p[b].DistanceSquaredTo(p[d])) { Drei(a, b, c); Drei(a, c, d); } else { Drei(a, b, d); Drei(b, c, d); }
    }

    /// <summary>
    /// Macht aus einem Abstandsfeld ein Netz: je Gitterzelle auf der Oberfläche ein Punkt, danach an die Oberfläche geschoben. „umgebung“ spannt den Bereich auf.
    /// </summary>
    private static void Haut3(Werkstueck w, Func<Vector3, float> f, IReadOnlyList<Vector3> umgebung, float rand, float zelle, IReadOnlyList<(Vector3 Ort, Vector3 Weg, float Weit)>? schnitte = null)
    {
        var u = umgebung[0]; var o = u;
        foreach (var q in umgebung) { u = u.Min(q); o = o.Max(q); }
        u -= Vector3.One * (rand + zelle); o += Vector3.One * (rand + zelle);
        int nx = (int)MathF.Ceiling((o.X - u.X) / zelle) + 1, ny = (int)MathF.Ceiling((o.Y - u.Y) / zelle) + 1, nz = (int)MathF.Ceiling((o.Z - u.Z) / zelle) + 1;
        var wert = new float[nx * ny * nz];
        int I(int x, int y, int z) => (z * ny + y) * nx + x;
        System.Threading.Tasks.Parallel.For(0, nz, z => { for (int y = 0; y < ny; y++) for (int x = 0; x < nx; x++) wert[I(x, y, z)] = f(u + new Vector3(x, y, z) * zelle); });
        var punkte = new List<Vector3>(); var normalen = new List<Vector3>(); var nummer = new int[nx * ny * nz];
        for (int z = 0; z < nz - 1; z++) for (int y = 0; y < ny - 1; y++) for (int x = 0; x < nx - 1; x++)
        {
            var summe = Vector3.Zero; int zahl = 0;
            void Kante(int x0, int y0, int z0, int x1, int y1, int z1)
            {
                float a = wert[I(x + x0, y + y0, z + z0)], b = wert[I(x + x1, y + y1, z + z1)];
                if (a < 0 == b < 0) return;
                summe += new Vector3(x0, y0, z0).Lerp(new Vector3(x1, y1, z1), a / (a - b)); zahl++;
            }
            for (int a = 0; a < 2; a++) for (int b = 0; b < 2; b++) { Kante(0, a, b, 1, a, b); Kante(a, 0, b, a, 1, b); Kante(a, b, 0, a, b, 1); }
            nummer[I(x, y, z)] = -1;
            if (zahl == 0) continue;
            var p = u + (new Vector3(x, y, z) + summe / zahl) * zelle;
            Vector3 n = Gefaelle(f, p);
            for (int k = 0; k < 3; k++) { float d = f(p); p -= n * Math.Clamp(d, -zelle * 0.5f, zelle * 0.5f) * 0.9f; n = Gefaelle(f, p); }
            nummer[I(x, y, z)] = punkte.Count;
            punkte.Add(p); normalen.Add(n);
        }
        var ecken = new List<int>();
        for (int z = 1; z < nz - 1; z++) for (int y = 1; y < ny - 1; y++) for (int x = 1; x < nx - 1; x++)
        {
            bool hier = wert[I(x, y, z)] < 0;
            if (hier != wert[I(x + 1, y, z)] < 0) Viereck(punkte, normalen, ecken, nummer[I(x, y - 1, z - 1)], nummer[I(x, y, z - 1)], nummer[I(x, y, z)], nummer[I(x, y - 1, z)]);
            if (hier != wert[I(x, y + 1, z)] < 0) Viereck(punkte, normalen, ecken, nummer[I(x - 1, y, z - 1)], nummer[I(x, y, z - 1)], nummer[I(x, y, z)], nummer[I(x - 1, y, z)]);
            if (hier != wert[I(x, y, z + 1)] < 0) Viereck(punkte, normalen, ecken, nummer[I(x - 1, y - 1, z)], nummer[I(x, y - 1, z)], nummer[I(x, y, z)], nummer[I(x - 1, y, z)]);
        }
        foreach (var (ort, weg, weit) in schnitte ?? Array.Empty<(Vector3, Vector3, float)>()) ecken = Schneide(punkte, normalen, ecken, ort, weg, weit);
        w.Netzstueck(punkte, normalen, ecken);
    }

    /// <summary>Schneidet das Netz an einer Ebene glatt ab und schlägt den Rand 2 cm nach innen um. „weit“ begrenzt den Schnitt auf die Nähe des Orts.</summary>
    private static List<int> Schneide(List<Vector3> p, List<Vector3> n, List<int> ecken, Vector3 ort, Vector3 weg, float weit)
    {
        var neu = new List<int>();
        var schon = new Dictionary<(int, int), int>();
        float H(int i) => (p[i] - ort).Dot(weg);
        int Neu(Vector3 q, Vector3 m) { p.Add(q); n.Add(m); return p.Count - 1; }
        int Mitte(int a, int b)
        {
            var k = a < b ? (a, b) : (b, a);
            if (schon.TryGetValue(k, out int i)) return i;
            float t = H(a) / (H(a) - H(b));
            return schon[k] = Neu(p[a].Lerp(p[b], t), n[a].Lerp(n[b], t).Normalized());
        }
        for (int e = 0; e < ecken.Count; e += 3)
        {
            int[] d = { ecken[e], ecken[e + 1], ecken[e + 2] };
            if (d.Any(i => p[i].DistanceTo(ort) > weit) || d.All(i => H(i) <= 0)) { neu.AddRange(d); continue; }
            if (d.All(i => H(i) > 0)) continue;
            var viel = new List<int>(); var rand = new List<int>();
            for (int i = 0; i < 3; i++)
            {
                int a = d[i], b = d[(i + 1) % 3];
                if (H(a) <= 0) viel.Add(a);
                if (H(a) <= 0 != H(b) <= 0) { int m = Mitte(a, b); viel.Add(m); rand.Add(m); }
            }
            for (int i = 1; i + 1 < viel.Count; i++) { neu.Add(viel[0]); neu.Add(viel[i]); neu.Add(viel[i + 1]); }
            if (rand.Count < 2) continue;
            Vector3 Innen(int i) => p[i] - (n[i] - weg * n[i].Dot(weg)).Normalized() * 0.02f;
            int q0 = Neu(p[rand[0]], weg), q1 = Neu(p[rand[1]], weg), q2 = Neu(Innen(rand[1]), weg), q3 = Neu(Innen(rand[0]), weg);
            Viereck(p, n, neu, q0, q1, q2, q3);
        }
        return neu;
    }
}
