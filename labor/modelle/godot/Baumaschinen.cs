using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static Portsim.Modelle.Fahrzeugteile;

namespace Portsim.Modelle;

/// <summary>
/// Radlader (Liebherr L 586) und Muldenkipper (Volvo A30) nach labor/steckbriefe/. Beide lenken im Knickgelenk, vorn ist +x, der Ursprung liegt am Boden in der Mitte der Länge.
/// Die Formen sind in den runden Maßen aus R19 gezeichnet und werden in „Rueck“ auf die belegten Maße gerückt. Drehpunkte stehen hier schon in den belegten Maßen.
/// </summary>
public static class Baumaschinen
{
    private static readonly Color Dunkel = new(0.19f, 0.195f, 0.20f), Erde = new(0.23f, 0.19f, 0.155f);

    // ================================================================ Radlader, 9,98 × 3,43 × 3,74 m

    private const float RR = 0.93f, RV = 1.30f, RH = -2.50f, Knick = -0.60f, RVn = 1.32f, RHn = -2.58f, Knickn = -0.63f; // n: belegter Radstand 3,90 m, Gelenk genau in der Mitte
    private static float LX(float x) => Werkstueck.Stufe(x, (-5.0f, -4.99f), (-3.6f, -3.68f), (RH, RHn), (Knick, Knickn), (RV, RVn), (3.38f, 3.32f), (5.0f, 4.99f));
    private static Vector3 L(Vector3 p) => new(LX(p.X), p.Y, p.Z);
    /// <summary>Hubarm: 3,15 m zwischen den Bolzen.</summary>
    private static Vector3 LA(Vector3 p) => new(LX(p.X), Werkstueck.Stufe(p.Y, (0.46f, 0.495f), (2.12f, 2.12f)), p.Z);
    private static Func<int, Werkstueck> Rueck(Func<int, Werkstueck> bau, Vector3 alt, Vector3 neu, Func<Vector3, Vector3> wie) => s => bau(s).Ruecke(p => wie(p + alt) - neu);
    private static readonly Vector3 ArmLager = new(0.62f, 2.12f, 0), SchaufelBolzen = new(3.38f, 0.46f, 0), HebelBolzen = new(2.02f, 1.62f, 0);
    public static readonly Vector3 LaderSitz = new(-0.95f, 2.34f, 0), KipperSitz = new(2.55f, 2.10f, 0); // gezeichnete Lage
    private static Modell? _lader, _kipper;

    public static Modell Radlader()
    {
        if (_lader != null) return _lader;
        var m = new Modell { Id = "radlader", Name = "Radlader, groß", Klasse = Klasse.Fahrzeug, Vorn = Modell.PlusXVorn, Farben = new[] { new Color(0.93f, 0.66f, 0.08f), Dunkel, Farben.Weiss }, Grenzen = (36, 140), Kleinst = (0.26f, 0.7f) };
        Vector3 knick = new(Knick, 1.0f, 0), kn = new(Knickn, 1.0f, 0), arm = L(ArmLager), hebel = LA(HebelBolzen), bolzen = LA(SchaufelBolzen);
        m.Mit("hinterwagen", null, Vector3.Zero, Rueck(LaderHinten, Vector3.Zero, Vector3.Zero, L));
        m.Mit("vorderwagen", "hinterwagen", kn, Rueck(s => LaderVorn(s, knick), knick, kn, L));
        m.Radsatz("achse_hinten", "hinterwagen", new Vector3(RHn, RR, 0), RR, 0.81f, 1.22f, 0, Werkstueck.Wahl(1), 0.45f);
        m.Radsatz("achse_vorn", "vorderwagen", new Vector3(RVn, RR, 0) - kn, RR, 0.81f, 1.22f, 0, Werkstueck.Wahl(1), 0.45f);
        m.Mit("hubarm", "vorderwagen", arm - kn, Rueck(LaderArm, ArmLager, arm, LA));
        m.Mit("umlenkhebel", "hubarm", hebel - arm, Rueck(Umlenkhebel, HebelBolzen, hebel, LA));
        m.Mit("schaufel", "hubarm", bolzen - arm, Rueck(Schaufel, SchaufelBolzen, bolzen, p => new(LX(p.X), p.Y, p.Z * 3.43f / 3.4f)));
        foreach (int s in PM) { int q = s; var u = new Vector3(0.40f, 1.12f, s * 0.62f); m.Mit("hubzylinder_" + (s < 0 ? "links" : "rechts"), "vorderwagen", L(u) - kn, k => { var w = new Werkstueck(); Hydraulik(w, Vector3.Zero, LA(u + new Vector3(1.55f, 0.30f, 0)) - L(u), 0.115f, 0.62f, Werkstueck.Wahl(2), k); return w; }); }
        m.Punkt("drehachse", "hinterwagen", kn).Punkt("kupplung", "hinterwagen", new Vector3(-4.95f, 0.92f, 0)).Punkt("kupplung_abschlepp_hinten", "hinterwagen", new Vector3(-4.95f, 0.92f, 0)).Punkt("ladepunkt", "schaufel", new Vector3(4.12f, 0.75f, 0) - bolzen).Punkt("fahrersitz", "hinterwagen", L(LaderSitz));
        m.Paar("lampe_vorn", "vorderwagen", L(new Vector3(1.33f, 2.20f, 1.18f)) - kn).Paar("lampe_hinten", "hinterwagen", new Vector3(-4.96f, 1.27f, 0.92f)).Punkt("rundumlicht", "hinterwagen", L(new Vector3(-2.05f, 2.60f, 0.62f)));
        m.Punkt("arbeitsscheinwerfer_kabine_vorn", "hinterwagen", L(new Vector3(0.05f, 3.55f, 0))).Punkt("arbeitsscheinwerfer_kabine_hinten", "hinterwagen", L(new Vector3(-1.88f, 3.55f, 0)));
        return _lader = m;
    }

    private static Werkstueck LaderHinten(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.6f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        int n = nah ? 4 : mittel ? 2 : 1;
        Color lack = Werkstueck.Wahl(1), dunkel = Werkstueck.Wahl(2);
        using (w.Aus(dunkel, Stoff.Lack, 0.8f))
        {
            w.Prisma(new Vector2[] { new(-4.85f, 0.80f), new(-3.7f, 0.60f), new(-3.0f, 0.575f), new(-0.95f, 0.575f), new(-0.72f, 0.85f), new(-0.72f, 1.55f), new(-4.85f, 1.45f) }, -0.62f, 0.62f, 0.03f);
            w.Rohr(new(RH, RR, -0.95f), new(RH, RR, 0.95f), 0.22f, nah ? 12 : 5, deckel: false);
            if (mittel) foreach (float y in new[] { 0.72f, 1.30f }) w.Rohr(new(Knick, y - 0.06f, 0), new(Knick, y + 0.06f, 0), 0.30f, nah ? 16 : 7);
        }
        // Motorhaube: nach hinten abfallend, Kanten weich
        using (w.Aus(lack, Stoff.Lack, 0.45f))
        {
            (Vector3[], string[]) H(float h, float v, float b, float y, float r) => Ring(h, v, b, y, 0.08f, r, n);
            Haut(w, mittel ? new[] { H(-4.90f, -1.75f, 1.02f, 1.38f, 0.30f), H(-4.92f, -1.75f, 1.04f, 2.05f, 0.30f), H(-4.80f, -1.75f, 1.02f, 2.36f, 0.30f), H(-4.55f, -1.75f, 0.90f, 2.52f, 0.28f) } : new[] { H(-4.92f, -1.75f, 1.04f, 1.38f, 0.30f), H(-4.60f, -1.75f, 0.95f, 2.50f, 0.28f) }, (_, _) => 0, 1, true, false);
        }
        using (w.Aus(dunkel, Stoff.Lack, 0.6f)) w.Prisma(new Vector2[] { new(-5.0f, 0.75f), new(-4.35f, 0.62f), new(-4.35f, 1.40f), new(-5.0f, 1.42f) }, -1.18f, 1.18f, 0.06f); // Gegengewicht
        if (mittel) using (w.Aus(Farben.Schwarz, Stoff.Kunststoff, 0.4f))
        {
            w.Quader(-4.935f, -4.90f, 1.50f, 2.06f, -0.72f, 0.72f, 0);
            foreach (int s in PM) w.Quader(-4.25f, -3.0f, 1.55f, 2.10f, s * 1.035f, s * 1.052f, 0);
            w.Rohr(new(-2.9f, 2.48f, 0.42f), new(-2.9f, 3.30f, 0.42f), 0.08f, nah ? 12 : 6);
            w.Rohr(new(-3.5f, 2.48f, -0.35f), new(-3.5f, 2.78f, -0.35f), 0.15f, nah ? 14 : 6);
        }
        if (nah) using (w.Aus(lack, Stoff.Lack, 0.4f))
        {
            for (int i = 0; i < 7; i++) w.Quader(-4.948f, -4.93f, 1.54f + i * 0.075f, 1.555f + i * 0.075f, -0.70f, 0.70f, 0);
            foreach (int s in PM) for (int i = 0; i < 7; i++) w.Quader(-4.23f, -3.02f, 1.59f + i * 0.072f, 1.602f + i * 0.072f, s * 1.05f, s * 1.062f, 0);
        }
        foreach (int s in PM)
        {
            Leuchte(w, new Vector3(-4.975f, 1.27f, s * 0.92f), new Vector3(0.05f, 0.12f, 0.30f), Farben.LichtRot, 0.16f);
            using (w.Aus(dunkel, Stoff.Kunststoff, 0.6f)) Kotfluegel(w, new Vector3(RH, RR, s * 1.24f), 0.76f, 1.10f, nah ? 9 : mittel ? 5 : 3, 0.16f, 0.88f, mittel ? 0.03f : 0);
            if (!mittel) continue;
            using (w.Aus(dunkel, Stoff.Lack, 0.7f)) // Aufstieg
            {
                w.Quader(-1.55f, -0.75f, 1.48f, 1.56f, s * 0.70f, s * 1.45f, 0.01f);
                foreach (float x in new[] { -1.50f, -1.00f }) w.Traeger(new(x, 0.50f, s * 1.50f), new(x, 1.50f, s * 1.40f), 0.05f, 0.05f, 0);
                for (int i = 0; i < 3; i++) w.Quader(-1.50f, -1.00f, 0.50f + i * 0.33f, 0.54f + i * 0.33f, s * 1.34f, s * 1.56f, 0);
            }
            using (w.Aus(Farben.Gelb, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(-1.72f, 1.56f, s * 1.42f), new(-1.55f, 1.56f, s * 1.42f) }, 1.0f, 1, 0.02f, false, nah ? 6 : 3);
            if (nah) w.Schrift("L 22", Seite(new Vector3(-4.47f, 1.62f, s * 1.045f), s), 0.13f, Werkstueck.Wahl(2));
        }
        Kabine(w, stufe, -1.78f, -0.02f, 0.80f, 1.56f, 3.74f, lack, LaderSitz, 0.10f);
        if (mittel) Rundumlicht(w, new Vector3(-2.05f, 2.50f, 0.62f), nah);
        return w;
    }

    /// <summary>Verglaste Kabine beider Maschinen. Das Dach reicht genau bis „oben“.</summary>
    private static void Kabine(Werkstueck w, int stufe, float hinten, float vorn, float halb, float unten, float oben, Color lack, Vector3 sitz, float neigung, float spiegel = 0.42f)
    {
        bool nah = stufe == 0, mittel = stufe <= 1;
        w.Miss("Kabine", () =>
        {
            float teil = Mathf.Lerp(hinten, vorn, 0.36f);
            (Vector3[], string[]) K(float v, float h, float y, float b) => Ring(h, v, b, y, 0.16f, 0.09f, nah ? 3 : 1, vorn - 0.10f, teil);
            float brust = unten + 0.42f;
            if (mittel)
            {
                using (w.Aus(Werkstueck.Wahl(2), Stoff.Lack, 0.3f))
                    Haut(w, new[] { K(vorn, hinten, unten, halb), K(vorn, hinten, brust, halb), K(vorn, hinten, brust + 0.08f, halb), K(vorn - neigung, hinten + 0.04f, oben - 0.22f, halb - 0.05f) },
                        (j, was) => j == 0 && was is "vorn" ? 1 : j == 2 && was is not "eckeh" && was != "seite0" ? 1 : 0, stufe, false, true, true);
                using (w.Aus(lack, Stoff.Lack, 0.3f))
                    Haut(w, new[] { K(vorn - neigung + 0.10f, hinten - 0.02f, oben - 0.22f, halb + 0.02f), K(vorn - neigung + 0.12f, hinten - 0.03f, oben - 0.12f, halb + 0.03f), K(vorn - neigung - 0.02f, hinten + 0.08f, oben, halb - 0.10f) }, (_, _) => 0, 1, true, false, true);
                Lenkplatz(w, sitz, nah);
                using (w.Aus(Innen, Stoff.Matt, 0.1f)) { w.Quader(hinten + 0.05f, vorn - 0.06f, unten + 0.01f, unten + 0.05f, -halb + 0.05f, halb - 0.05f, 0); w.Quader(new Vector3(sitz.X + 0.15f, sitz.Y + 0.14f, 0.42f), new Vector3(0.55f, 0.10f, 0.18f), 0.03f); if (nah) w.Rohr(new(sitz.X + 0.38f, sitz.Y + 0.18f, 0.42f), new(sitz.X + 0.36f, sitz.Y + 0.33f, 0.42f), 0.022f, 6); }
                foreach (int s in PM) { Spiegel(w, new Vector3(vorn - neigung - 0.05f, oben - 0.75f, s * (halb - 0.04f)), spiegel, s, 0.46f, nah); }
            }
            else
            {
                using (w.Aus(Scheibe, Stoff.Matt, 0)) w.Quader(hinten, vorn, unten, oben - 0.2f, -halb, halb, 0);
                using (w.Aus(lack, Stoff.Lack, 0.3f)) w.Quader(hinten - 0.03f, vorn, oben - 0.2f, oben, -halb - 0.03f, halb + 0.03f, 0);
            }
            if (mittel && neigung < 0.2f) foreach (int s in PM) w.Scheinwerfer(new Vector3(hinten - 0.06f, oben - 0.16f, s * (halb - 0.22f)), new Vector3(-1, -0.35f, 0), 0.18f, 0.12f, Farben.LichtKalt, 0.7f);
            foreach (int s in PM) if (mittel) w.Scheinwerfer(new Vector3(vorn - neigung + 0.13f, oben - 0.16f, s * (halb - 0.26f)), new Vector3(1, -0.3f, 0), 0.20f, 0.13f, Farben.LichtKalt, 0.8f);
        });
    }

    private static Werkstueck LaderVorn(int stufe, Vector3 knick)
    {
        var w = new Werkstueck { Schmutz = 0.7f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        using var _ = w.Bei(-knick.X, -knick.Y, 0);
        using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.55f))
        {
            foreach (int s in PM) w.Prisma(new Vector2[] { new(-0.25f, 0.60f), new(1.75f, 0.60f), new(1.95f, 0.85f), new(1.80f, 1.20f), new(1.10f, 1.45f), new(0.88f, 2.20f), new(0.62f, 2.36f), new(0.38f, 2.24f), new(0.05f, 1.45f), new(-0.25f, 1.30f) }, s * 0.42f, s * 0.54f, mittel ? 0.02f : 0);
            w.Quader(-0.42f, 1.7f, 0.60f, 1.15f, -0.43f, 0.43f, mittel ? 0.03f : 0);
        }
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) { w.Rohr(ArmLager + Vector3.Back * -0.72f, ArmLager + Vector3.Back * 0.72f, 0.09f, nah ? 12 : 5); w.Rohr(new(RV, RR, -0.95f), new(RV, RR, 0.95f), 0.22f, nah ? 12 : 5, deckel: false); }
        if (mittel) Hydraulik(w, new Vector3(0.45f, 1.72f, 0), HebelBolzen + new Vector3(-0.10f, 0.66f, 0), 0.13f, 0.62f, Werkstueck.Wahl(2), stufe);
        foreach (int s in PM)
        {
            using (w.Aus(Werkstueck.Wahl(2), Stoff.Kunststoff, 0.7f)) Kotfluegel(w, new Vector3(RV, RR, s * 1.235f), 0.77f, 1.08f, nah ? 8 : mittel ? 4 : 2, 0.36f, 0.90f, mittel ? 0.03f : 0);
            if (mittel) using (w.Aus(Werkstueck.Wahl(2), Stoff.Lack, 0.5f)) { w.Traeger(new(1.0f, 1.35f, s * 0.54f), new(1.2f, 2.10f, s * 1.10f), 0.07f, 0.07f, 0); w.Quader(new Vector3(1.24f, 2.20f, s * 1.18f), new Vector3(0.16f, 0.30f, 0.34f), 0.03f); }
            Leuchte(w, new Vector3(1.33f, 2.20f, s * 1.18f), new Vector3(0.03f, 0.18f, 0.24f), Farben.LichtKalt, 0.9f);
            if (nah) using (w.Aus(Farben.LichtGelb, Stoff.Leuchte, 0, 0.12f)) w.Quader(new Vector3(1.30f, 2.20f, s * 1.36f), new Vector3(0.06f, 0.16f, 0.03f), 0);
        }
        if (nah) for (int i = 0; i < 3; i++) using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.3f)) w.Leitung(Enumerable.Range(0, 9).Select(k => { float t = k / 8f; return new Vector3(Mathf.Lerp(-0.55f, 0.35f, t), 1.30f + 0.28f * Mathf.Sin(t * Mathf.Pi), -0.2f + i * 0.09f); }).ToList(), 0.022f, 5);
        return w;
    }

    private static Werkstueck LaderArm(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.5f, Farbe = Werkstueck.Wahl(1) };
        bool nah = stufe == 0, mittel = stufe <= 1;
        using var _ = w.Bei(new Transform3D(Basis.Identity, -ArmLager));
        if (!mittel) { foreach (int s in PM) w.Prisma(new Vector2[] { new(0.5f, 2.2f), new(2.45f, 1.62f), new(3.5f, 0.4f), new(1.95f, 1.20f) }, s * 0.58f, s * 0.70f, 0); return w; }
        foreach (int s in PM) w.Prisma(new Vector2[] { new(0.44f, 2.10f), new(0.60f, 2.29f), new(0.85f, 2.26f), new(1.75f, 1.90f), new(2.45f, 1.62f), new(3.10f, 0.95f), new(3.52f, 0.52f), new(3.44f, 0.31f), new(3.24f, 0.34f), new(2.70f, 0.78f), new(1.95f, 1.20f), new(1.2f, 1.72f), new(0.60f, 1.96f) }, s * 0.58f, s * 0.70f, mittel ? 0.02f : 0);
        w.Rohr(new(2.16f, 1.38f, -0.60f), new(2.16f, 1.38f, 0.60f), 0.17f, nah ? 14 : 5);
        if (mittel) foreach (int s in PM) w.Prisma(new Vector2[] { new(1.90f, 1.30f), new(2.35f, 1.30f), new(2.12f, 1.74f), new(1.92f, 1.74f) }, s * 0.16f, s * 0.22f, 0.01f);
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.3f)) foreach (int s in PM) if (nah) { w.Rohr(new(3.38f, 0.46f, s * 0.56f), new(3.38f, 0.46f, s * 0.74f), 0.085f, 10); w.Rohr(ArmLager + Vector3.Back * s * 0.69f, ArmLager + Vector3.Back * s * 0.73f, 0.14f, 14); }
        return w;
    }

    private static Werkstueck Umlenkhebel(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.5f, Farbe = Werkstueck.Wahl(1) };
        if (stufe == 2) { w.Quader(new Vector3(0.05f, 0, 0), new Vector3(0.24f, 1.3f, 0.24f), 0); return w; }
        w.Prisma(new Vector2[] { new(-0.22f, 0.70f), new(-0.10f, 0.80f), new(0.04f, 0.70f), new(0.20f, 0.05f), new(0.34f, -0.62f), new(0.24f, -0.74f), new(0.12f, -0.66f), new(-0.15f, -0.05f) }, -0.12f, 0.12f, 0.02f);
        w.Traeger(new(0.23f, -0.62f, 0), new Vector3(3.44f, 1.02f, 0) - HebelBolzen, 0.12f, 0.12f, 0.02f);
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.3f)) if (stufe == 0) w.Rohr(new(0, 0, -0.26f), new(0, 0, 0.26f), 0.09f, 12);
        return w;
    }

    private static Werkstueck Schaufel(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.95f, Farbe = Dunkel };
        bool nah = stufe == 0, mittel = stufe <= 1;
        using var _ = w.Bei(new Transform3D(Basis.Identity, -SchaufelBolzen));
        const float b = 1.70f;
        var aussen = mittel ? new Vector2[] { new(4.94f, 0.0f), new(4.0f, 0.0f), new(3.70f, 0.09f), new(3.52f, 0.30f), new(3.48f, 0.66f), new(3.55f, 1.12f), new(3.82f, 1.58f) } : new Vector2[] { new(4.94f, 0), new(3.66f, 0), new(3.48f, 0.66f), new(3.82f, 1.58f) };
        Vector3 P(Vector2 p, float z) => new(p.X, p.Y, z);
        for (int i = 0; i + 1 < aussen.Length; i++)
        {
            Vector2 a = aussen[i], c = aussen[i + 1], q = (c - a).Orthogonal().Normalized() * 0.05f;
            var mitte = new Vector3(4.3f, 0.9f, 0);
            var innen = new Vector2(4.3f, 0.9f);
            if ((innen - a).Dot(q) < 0) q = -q;
            w.Platte(P(a, -b), P(c, -b), P(c, b), P(a, b), mitte);
            using (w.Aus(new Color(0.42f, 0.42f, 0.43f), Stoff.Stahl, 0.7f)) w.Platte(P(a + q, -b), P(c + q, -b), P(c + q, b), P(a + q, b), mitte + (P(a, 0) - mitte) * 4);
        }
        foreach (int s in PM) w.Prisma(aussen.Append(new Vector2(4.02f, 1.52f)).Append(new Vector2(4.72f, 0.42f)).ToArray(), s * (b - 0.05f), s * b, 0);
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.6f))
        {
            w.Quader(4.78f, 5.0f, 0.0f, 0.045f, -b, b, 0);
            if (nah) for (int i = 0; i < 9; i++) { float z = -b + 0.12f + i * (2 * b - 0.24f) / 8; w.Traeger(new(4.70f, 0.055f, z), new(4.999f, 0.02f, z), 0.13f, 0.07f, 0, Vector3.Up, 0.07f, 0.02f); }
        }
        w.Quader(3.74f, 3.90f, 1.54f, 1.62f, -b, b, mittel ? 0.01f : 0);
        if (mittel) foreach (float z in new[] { -0.74f, -0.54f, -0.12f, 0.12f, 0.54f, 0.74f }) w.Prisma(new Vector2[] { new(3.60f, 0.24f), new(3.34f, 0.34f), new(3.30f, 0.52f), new(3.36f, 1.10f), new(3.58f, 1.20f) }, z - 0.025f, z + 0.025f, 0);
        return w;
    }

    // ================================================================ Muldenkipper, 10,34 × 2,99 × 3,41 m

    private const float KR = 0.81f, KV = 2.95f, KH1 = -1.25f, KH2 = -2.93f, KKnick = 1.62f;
    private const float KVn = 2.41f, KKnickn = 1.20f, KH1n = -1.854f, KH2n = -3.544f, KRn = 0.805f; // n: belegte Lage
    private static float KX(float x) => Werkstueck.Stufe(x, (-5.0967f, -5.172f), (-3.75f, -4.16f), (KH2, KH2n), (KH1, KH1n), (KKnick, KKnickn), (2.20f, 1.66f), (3.70f, 3.16f), (5.10f, 5.172f));
    private static Vector3 K(Vector3 p) => new(KX(p.X), Werkstueck.Stufe(p.Y, (3.0f, 3.0f), (3.40f, 3.406f)), p.Z);
    /// <summary>Mulde: 5,382 m lang, 2,81 m breit.</summary>
    private static Vector3 KM(Vector3 p) => new(Werkstueck.Stufe(p.X, (-5.0967f, -5.1695f), (-3.75f, -4.16f), (1.28f, 0.21f), (1.80f, 0.86f)), p.Y, p.Z * 2.81f / 2.90f);
    private static readonly Vector3 KippLager = new(-3.75f, 1.42f, 0), KippLagern = new(-4.16f, 1.42f, 0);

    public static Modell Kipper()
    {
        if (_kipper != null) return _kipper;
        var m = new Modell { Id = "muldenkipper", Name = "Muldenkipper", Klasse = Klasse.Fahrzeug, Vorn = Modell.PlusXVorn, Farben = new[] { new Color(0.93f, 0.66f, 0.08f), Dunkel, Farben.Weiss }, Grenzen = (36, 140), Kleinst = (0.26f, 0.7f) };
        Vector3 knick = new(KKnick, 1.0f, 0), kn = new(KKnickn, 1.0f, 0);
        m.Mit("vorderwagen", null, Vector3.Zero, Rueck(KipperVorn, Vector3.Zero, Vector3.Zero, K));
        m.Mit("hinterwagen", "vorderwagen", kn, Rueck(s => KipperHinten(s, knick), knick, kn, K));
        foreach (var (name, an, x) in new[] { ("achse_vorn", "vorderwagen", KVn), ("achse_hinten_1", "hinterwagen", KH1n), ("achse_hinten_2", "hinterwagen", KH2n) })
            m.Radsatz(name, an, new Vector3(x, KRn, 0) - (an == "hinterwagen" ? kn : Vector3.Zero), KRn, 0.775f, 1.108f, 0, Werkstueck.Wahl(1), 0.45f);
        m.Mit("mulde", "hinterwagen", KippLagern - kn, Rueck(Mulde, KippLager, KippLagern, KM));
        m.Mit("ladung", "mulde", Vector3.Zero, Rueck(Ladung, KippLager, KippLagern, KM));
        foreach (int s in PM) { var u = new Vector3(0.05f, 0.98f, s * 0.66f); m.Mit("kippzylinder_" + (s < 0 ? "links" : "rechts"), "hinterwagen", K(u) - kn, k => { var w = new Werkstueck(); Hydraulik(w, Vector3.Zero, KM(u + new Vector3(-1.45f, 0.62f, 0)) - K(u), 0.10f, 0.7f, Werkstueck.Wahl(2), k); return w; }); }
        m.Punkt("drehachse", "vorderwagen", kn).Punkt("kupplung", "hinterwagen", K(new Vector3(-4.0f, 0.95f, 0)) - kn).Punkt("ladepunkt", "mulde", KM(new Vector3(-1.7f, 1.62f, 0)) - KippLagern).Punkt("fahrersitz", "vorderwagen", K(KipperSitz));
        m.Punkt("kupplung_abschlepp_vorn", "vorderwagen", new Vector3(5.12f, 0.90f, 0)).Punkt("arbeitsscheinwerfer_kabine", "vorderwagen", K(new Vector3(3.41f, 3.22f, 0))).Punkt("rundumlicht", "vorderwagen", K(new Vector3(1.98f, 2.70f, -0.62f)));
        m.Paar("lampe_vorn", "vorderwagen", K(new Vector3(5.06f, 1.42f, 0.78f))).Paar("lampe_hinten", "hinterwagen", K(new Vector3(-4.12f, 1.12f, 0.95f)) - kn);
        return _kipper = m;
    }

    private static Werkstueck KipperVorn(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.6f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        int n = nah ? 4 : mittel ? 2 : 1;
        Color lack = Werkstueck.Wahl(1), dunkel = Werkstueck.Wahl(2);
        using (w.Aus(dunkel, Stoff.Lack, 0.8f))
        {
            w.Prisma(new Vector2[] { new(1.75f, 0.70f), new(4.4f, 0.70f), new(4.9f, 0.92f), new(4.9f, 1.25f), new(1.75f, 1.40f) }, -0.55f, 0.55f, 0.03f);
            w.Rohr(new(KV, KR, -0.9f), new(KV, KR, 0.9f), 0.20f, nah ? 12 : 5, deckel: false);
            if (mittel) w.Quader(KV - 0.24f, KV + 0.24f, 0.475f, 1.05f, -0.24f, 0.24f, 0.08f); // Ausgleichsgetriebe, tiefste Stelle
            if (mittel) foreach (float y in new[] { 0.75f, 1.25f }) w.Rohr(new(KKnick, y - 0.06f, 0), new(KKnick, y + 0.06f, 0), 0.28f, nah ? 16 : 7);
            w.Prisma(new Vector2[] { new(4.55f, 0.72f), new(4.95f, 0.80f), new(5.08f, 1.0f), new(5.08f, 1.16f), new(4.55f, 1.16f) }, -1.20f, 1.20f, 0.04f); // Stoßstange
        }
        // Haube, vorn abfallend
        using (w.Aus(lack, Stoff.Lack, 0.4f))
        {
            (Vector3[], string[]) H(float v, float b, float y) => Ring(3.45f, v, b, y, 0.28f, 0.05f, n);
            Haut(w, mittel ? new[] { H(5.09f, 1.10f, 1.12f), H(5.10f, 1.12f, 1.62f), H(4.98f, 1.10f, 1.90f), H(4.60f, 1.02f, 2.12f), H(4.10f, 0.96f, 2.24f) } : new[] { H(5.10f, 1.12f, 1.12f), H(5.02f, 1.10f, 1.80f), H(4.2f, 0.98f, 2.24f) }, (_, _) => 0, 1, true, false);
            foreach (int s in PM) Kotfluegel(w, new Vector3(KV, KR, s * 1.2155f), 0.56f, 1.02f, nah ? 9 : mittel ? 5 : 3, 0.06f, 0.94f, mittel ? 0.04f : 0);
        }
        if (mittel) using (w.Aus(Farben.Schwarz, Stoff.Kunststoff, 0.3f)) w.Quader(5.08f, 5.10f, 1.22f, 1.66f, -0.52f, 0.52f, 0);
        if (mittel) using (w.Aus(lack, Stoff.Lack, 0.3f)) w.Prisma(new Vector2[] { new(3.52f, 2.18f), new(4.62f, 2.09f), new(4.50f, 2.20f), new(4.20f, 2.31f), new(3.52f, 2.36f) }, -0.42f, 0.42f, 0.03f); // Buckel über dem Motor
        if (nah) using (w.Aus(new Color(0.45f, 0.46f, 0.47f), Stoff.Lack, 0.3f)) for (int i = 0; i < 6; i++) w.Quader(5.085f, 5.10f, 1.26f + i * 0.07f, 1.275f + i * 0.07f, -0.50f, 0.50f, 0);
        foreach (int s in PM)
        {
            Leuchte(w, new Vector3(5.084f, 1.42f, s * 0.70f), new Vector3(0.03f, 0.13f, 0.19f), Farben.LichtKalt, 0.9f);
            if (!mittel) continue;
            using (w.Aus(Farben.Schwarz, Stoff.Kunststoff, 0.3f)) { w.Quader(5.075f, 5.092f, 1.30f, 1.54f, s * 0.55f, s * 0.85f, 0); if (nah) for (int i = 0; i < 4; i++) w.Quader(3.70f, 4.45f - i * 0.03f, 1.74f + i * 0.055f, 1.765f + i * 0.055f, s * 1.08f, s * 1.117f, 0); }
            using (w.Aus(dunkel, Stoff.Lack, 0.7f))
            {
                for (int i = 0; i < 4; i++) w.Quader(1.72f, 2.08f, 0.45f + i * 0.33f, 0.49f + i * 0.33f, s * 0.92f, s * 1.34f, 0);
                foreach (float x in new[] { 1.72f, 2.06f }) w.Quader(x - 0.02f, x + 0.02f, 0.45f, 1.55f, s * 0.90f, s * 0.95f, 0);
            }
            using (w.Aus(Farben.Gelb, Stoff.Lack, 0.3f)) w.Leitung(new Vector3[] { new(3.55f, 1.86f, s * 1.36f), new(3.55f, 2.60f, s * 1.36f), new(4.25f, 2.55f, s * 1.10f), new(4.5f, 2.12f, s * 1.0f) }, 0.02f, nah ? 6 : 3);
            if (nah) w.Schrift("K 30", Seite(new Vector3(4.42f, 1.50f, s * 1.122f), s), 0.24f, Werkstueck.Wahl(2));
        }
        if (mittel) using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f)) w.Rohr(new(3.62f, 1.9f, 0.98f), new(3.62f, 3.05f, 0.98f), 0.075f, nah ? 12 : 5);
        Kabine(w, stufe, 1.88f, 3.50f, 0.8795f, 1.36f, 3.40f, lack, KipperSitz, 0.22f, 0.789f);
        if (!mittel) using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.3f)) w.Quader(3.30f, 3.42f, 2.50f, 2.80f, -1.7285f, 1.7285f, 0); // Spiegel samt Armen, von fern ein Strich hinter der Scheibe
        if (mittel) { using (w.Aus(dunkel, Stoff.Lack, 0.5f)) w.Quader(1.80f, 2.10f, 2.50f, 2.54f, -0.95f, -0.55f, 0); Rundumlicht(w, new Vector3(1.86f, 2.54f, -0.86f), nah); using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) foreach (int s in PM) w.Rohr(new(5.0f, 0.92f, s * 0.30f), new(5.09f, 0.92f, s * 0.30f), 0.07f, nah ? 12 : 5); }
        return w;
    }

    private static Werkstueck KipperHinten(int stufe, Vector3 knick)
    {
        var w = new Werkstueck { Schmutz = 0.9f, Farbe = Werkstueck.Wahl(2) };
        bool nah = stufe == 0, mittel = stufe <= 1;
        using var _ = w.Bei(-knick.X, -knick.Y, 0);
        foreach (int s in PM) w.Prisma(new Vector2[] { new(1.35f, 0.78f), new(0.6f, 0.95f), new(-4.1f, 0.95f), new(-4.1f, 1.32f), new(1.35f, 1.32f) }, s * 0.36f, s * 0.52f, mittel ? 0.02f : 0);
        w.Quader(1.0f, 1.50f, 0.78f, 1.28f, -0.52f, 0.52f, mittel ? 0.03f : 0);
        w.Quader(-4.12f, -3.9f, 0.90f, 1.30f, -1.15f, 1.15f, mittel ? 0.02f : 0);
        foreach (float x in new[] { KH1, KH2 }) { w.Rohr(new(x, KR, -0.9f), new(x, KR, 0.9f), 0.19f, nah ? 12 : 5, deckel: false); if (mittel) w.Quader(x - 0.24f, x + 0.24f, 0.475f, 1.05f, -0.24f, 0.24f, 0.08f); }
        if (mittel) foreach (int s in PM) { w.Traeger(new(KH1, 0.98f, s * 0.62f), new(KH2, 0.98f, s * 0.62f), 0.12f, 0.22f, 0.02f); w.Rohr(new((KH1 + KH2) / 2, 1.0f, s * 0.5f), new((KH1 + KH2) / 2, 1.0f, s * 0.72f), 0.14f, nah ? 12 : 5); }
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) if (mittel) w.Rohr(KippLager + Vector3.Back * -0.7f, KippLager + Vector3.Back * 0.7f, 0.09f, nah ? 12 : 5);
        foreach (int s in PM) Leuchte(w, new Vector3(-4.125f, 1.12f, s * 0.95f), new Vector3(0.02f, 0.12f, 0.30f), Farben.LichtRot, 0.16f);
        if (mittel) foreach (int s in PM) using (w.Aus(Farben.Schwarz, Stoff.Gummi, 0.8f)) w.Quader(-3.96f, -3.92f, 0.32f, 1.0f, s * 0.88f, s * 1.40f, 0);
        return w;
    }

    // Querschnitte der Mulde: x, Boden, Knick, Oberkante
    private static readonly (float X, float Boden, float Knick, float Oben)[] Form = { (1.28f, 1.72f, 2.15f, 2.92f), (0.70f, 1.52f, 2.02f, 2.906f), (-3.30f, 1.46f, 1.98f, 2.74f), (-5.0967f, 2.10f, 2.42f, 2.62f) };

    private static Werkstueck Mulde(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.8f, Farbe = Werkstueck.Wahl(1) };
        bool nah = stufe == 0, mittel = stufe <= 1;
        using var _ = w.Bei(new Transform3D(Basis.Identity, -KippLager));
        // Schale aus außen und innen liegenden Tafeln
        Vector3[] Q(int i, float d) { var f = Form[i]; return new Vector3[] { new(f.X, f.Oben, -1.45f + d), new(f.X, f.Knick, -1.36f + d), new(f.X, f.Boden + d, -0.80f + d * 0.4f), new(f.X, f.Boden + d, 0.80f - d * 0.4f), new(f.X, f.Knick, 1.36f - d), new(f.X, f.Oben, 1.45f - d) }; }
        for (int i = 0; i + 1 < Form.Length; i++)
        {
            Vector3[] a = Q(i, 0), b = Q(i + 1, 0), c = Q(i, 0.06f), d = Q(i + 1, 0.06f);
            var mitte = new Vector3((Form[i].X + Form[i + 1].X) / 2, 2.6f, 0);
            for (int k = 0; k < 5; k++)
            {
                w.Platte(a[k], b[k], b[k + 1], a[k + 1], mitte);
                if (mittel) using (w.Aus(new Color(0.40f, 0.40f, 0.41f), Stoff.Stahl, 0.9f)) { var n = (d[k] - c[k]).Cross(c[k + 1] - c[k]).Normalized(); if (n.Dot(mitte - c[k]) < 0) n = -n; w.Viereck(c[k], d[k], d[k + 1], c[k + 1], n); }
            }
        }
        // Stirnwand mit Schutzdach zur Kabine
        { var a = Q(0, 0); var n = Vector3.Right; w.Viereck(a[0], a[1], a[4], a[5], n); w.Viereck(a[1], a[2], a[3], a[4], n); if (mittel) { w.Viereck(a[0], a[1], a[4], a[5], -n); w.Viereck(a[1], a[2], a[3], a[4], -n); } }
        foreach (int s in PM)
        {
            for (int i = 0; i + 1 < Form.Length; i++) w.Traeger(new(Form[i].X, Form[i].Oben - 0.04f, s * 1.40f), new(Form[i + 1].X, Form[i + 1].Oben - 0.04f, s * 1.40f), 0.10f, 0.10f, 0);
            if (mittel) foreach (float x in new[] { 0.3f, -0.9f, -2.1f, -3.2f }) { float t = Mathf.InverseLerp(0.7f, -3.3f, x), o = Mathf.Lerp(2.906f, 2.74f, t), k = Mathf.Lerp(2.02f, 1.98f, t); w.Traeger(new(x, k, s * 1.38f), new(x, o - 0.05f, s * 1.425f), 0.14f, 0.05f, 0, Vector3.Back * s); w.Traeger(new(x, 1.52f, s * 0.84f), new(x, k, s * 1.38f), 0.14f, 0.05f, 0, Vector3.Back * s); }
            if (mittel) w.Quader(-4.1f, -2.8f, 1.30f, 1.50f, s * 0.54f, s * 0.68f, 0.02f);
        }
        w.Traeger(new(1.25f, 2.88f, -1.4f), new(1.25f, 2.88f, 1.4f), 0.10f, 0.10f, 0);
        if (mittel) { using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.5f)) w.Prisma(new Vector2[] { new(1.22f, 2.92f), new(1.80f, 3.10f), new(1.80f, 3.05f), new(1.22f, 2.82f) }, -1.2f, 1.2f, 0); }
        if (nah) foreach (int s in PM) w.Schrift("OSTKAI", Seite(new Vector3(-1.5f, 2.42f, s * 1.4498f), s), 0.22f, Werkstueck.Wahl(2));
        return w;
    }

    private static Werkstueck Ladung(int stufe)
    {
        var w = new Werkstueck { Farbe = Erde, Stoff = Stoff.Beton, Schmutz = 0.2f };
        using var _ = w.Bei(new Transform3D(Basis.Identity, -KippLager));
        int nx = stufe == 0 ? 20 : stufe == 1 ? 6 : 2, nz = stufe == 0 ? 12 : stufe == 1 ? 4 : 2;
        var p = new Vector3[nx + 1, nz + 1];
        for (int i = 0; i <= nx; i++) for (int k = 0; k <= nz; k++)
        {
            float u = (float)i / nx, v = (float)k / nz * 2 - 1, x = Mathf.Lerp(1.22f, -4.3f, u), rand = Mathf.Lerp(2.80f, 2.52f, u);
            float haufen = 0.62f * (1 - v * v) * Mathf.Sin(Mathf.Pi * Mathf.Clamp(u * 1.02f, 0, 1));
            float zufall = i is 0 || i == nx || k == 0 || k == nz ? 0 : 0.055f * Mathf.Sin(x * 3.1f + v * 2.2f) + 0.035f * Mathf.Sin(x * 5.2f - v * 5.0f);
            float ab = Mathf.SmoothStep(0.80f, 1.0f, u); // hinten läuft die Ladung zur Klappe hin aus
            p[i, k] = new Vector3(x, rand - 0.12f + haufen * 0.8f + zufall - ab * 0.55f, v * 1.39f);
        }
        w.Gewebe(p, _ => new Vector3(-1.5f, -20, 0));
        return w;
    }

    /// <summary>Fuß der Halde in Richtung a, vor der Streckung um 1,5 entlang der Kaikante.</summary>
    public static float Haldenrand(float r, float a) => r * (1 + 0.16f * Mathf.Sin(a * 2 + 1) + 0.07f * Mathf.Sin(a * 5));

    /// <summary>Schüttguthalde für die Szene, kein Modell mit Steckbrief.</summary>
    public static Mesh Halde(float r, float h, Color farbe)
    {
        var w = new Werkstueck { Farbe = farbe, Stoff = Stoff.Beton, Schmutz = 0.1f };
        const int nr = 26, na = 72;
        var rauschen = new FastNoiseLite { Seed = 5, Frequency = 0.16f, FractalOctaves = 5 };
        var p = new Vector3[nr + 1, na + 1];
        for (int i = 0; i <= nr; i++) for (int k = 0; k <= na; k++)
        {
            float a = Mathf.Tau * (k % na) / na, q = (float)i / nr, rr = q * Haldenrand(r, a);
            float y = h * Mathf.Min(1.0f - q, 0.88f - 0.25f * q * q) / 0.88f, x = Mathf.Cos(a) * rr, z = Mathf.Sin(a) * rr;
            p[i, k] = new Vector3(x * 1.5f, i == nr ? -0.02f : Mathf.Max(0.0f, y + rauschen.GetNoise2D(x * 3, z * 3) * 0.55f * Mathf.Min(1, (1 - q) * 5)), z);
        }
        w.Gewebe(p, _ => new Vector3(0, -40, 0));
        return w.Netz(Stoffe.Lack);
    }
}
