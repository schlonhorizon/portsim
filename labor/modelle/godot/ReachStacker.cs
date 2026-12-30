using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static Portsim.Modelle.Fahrzeugteile;

namespace Portsim.Modelle;

/// <summary>
/// Reach Stacker für 45 t nach labor/steckbriefe/reach-stacker-45t.json. Fahrstellung mit eingefahrenem Arm und Greifrahmen auf 20 Fuß.
/// Vorn ist +x. Die äußere Länge geht vom Heck (−5,9) bis zur Vorderkante des Greifrahmens (+5,9).
/// </summary>
public static class ReachStacker
{
    private const float Heck = -5.9f, Vorn = 1.56f, Hinten = Vorn - 6.5f, R = 0.85f, Reifen = 0.53f, Oben = 4.98f, Greif = 4.60f, GreifU = 1.865f, HalbG = 3.025f;
    public static readonly Vector3 Lager = new(-4.50f, 4.32f, 0);
    private static readonly Color Dunkel = new(0.17f, 0.18f, 0.19f);
    public static readonly Vector3 Sitz = new(-0.05f, 2.6f, 0);

    private static Modell? _m;
    public static Modell Modell()
    {
        if (_m != null) return _m;
        var m = new Modell { Id = "reach-stacker-45t", Name = "Reach Stacker, 45 t", Klasse = Klasse.Fahrzeug, Vorn = Modelle.Modell.PlusXVorn, Farben = new[] { new Color(0.80f, 0.13f, 0.08f), Dunkel, Farben.Gelb }, Grenzen = (40, 160), Kleinst = (0.26f, 0.75f) };
        m.Mit("gestell", null, Vector3.Zero, Gestell);
        const float aussen = 3.345f / 2 + (Reifen + 0.04f) / 2, innen = 3.345f / 2 - (Reifen + 0.04f) / 2;
        foreach (int s in PM)
        {
            string seite = s < 0 ? "links" : "rechts";
            var dreh = new Transform3D(new Basis(Vector3.Up, s > 0 ? 0 : Mathf.Pi), Vector3.Zero);
            m.Mit("rad_antrieb_" + seite, "gestell", new Vector3(Vorn, R, s * aussen), k => { var w = new Werkstueck(); w.Setze(Rad(R, Reifen + 0.02f, true, k, Werkstueck.Wahl(3), false, 0.42f), dreh); return w; });
            m.Mit("rad_zwilling_" + seite, "gestell", new Vector3(Vorn, R, s * innen), k => { var w = new Werkstueck(); if (k == 0) w.Setze(Rad(R, Reifen, true, k, null, true), dreh); else if (k == 1) using (w.Bei(new Transform3D(new Basis(Vector3.Right, Mathf.Pi / 2), Vector3.Zero))) using (w.Aus(Farben.Gummi, Stoff.Gummi, 0.7f)) w.Drehteil(new Vector2[] { new(R, -Reifen / 2), new(R, Reifen / 2) }, 10, 50); return w; });
        }
        m.Lenkachse("gestell", new Vector3(Hinten, R, 0), R, 2.98f - 2.437f, 2.437f / 2, Werkstueck.Wahl(3), "rad_hinten", felgenmass: 0.42f);
        m.Mit("arm", "gestell", Lager, Arm);
        m.Mit("teleskop", "arm", new Vector3(5.2f, 0, 0), Teleskop);
        foreach (int s in PM)
        {
            string seite = s < 0 ? "links" : "rechts";
            m.Mit("zylinder_" + seite, "gestell", new Vector3(2.30f, 1.62f, s * 0.80f), k => { var w = new Werkstueck(); Hydraulik(w, Vector3.Zero, new Vector3(-1.62f, 2.42f, -s * 0.12f), 0.17f, 0.62f, Werkstueck.Wahl(2), k, 0.105f); return w; });
        }
        var kopf = new Vector3(Greif, 3.62f, 0) - Lager - new Vector3(5.2f, 0, 0);
        m.Mit("greifrahmen", "teleskop", kopf, Greifrahmen);
        foreach (int s in PM) { int q = s; m.Mit("auszug_" + (s < 0 ? "links" : "rechts"), "greifrahmen", new Vector3(0, GreifU + 0.30f - 3.62f, s * HalbG), k => Auszug(k, q)); }
        m.Punkt("drehachse", "gestell", new Vector3(Vorn, R, 0)).Punkt("ladepunkt", "greifrahmen", new Vector3(0, GreifU - 3.62f, 0)).Punkt("fahrersitz", "gestell", Sitz);
        m.Paar("lampe_vorn", "gestell", new Vector3(2.58f, 1.36f, 1.28f)).Paar("lampe_hinten", "gestell", new Vector3(Heck + 0.02f, 2.10f, 0.88f));
        m.Punkt("arbeitsscheinwerfer_ausleger", "teleskop", new Vector3(-0.2f, -0.52f, 0)).Punkt("arbeitsscheinwerfer_kabine", "gestell", new Vector3(1.05f, 3.98f, 0)).Punkt("rundumlicht", "gestell", new Vector3(-1.62f, 3.30f, 1.20f));
        m.Punkt("kupplung", "gestell", new Vector3(Heck + 0.02f, 1.10f, 0)).Punkt("kupplung_abschlepp_hinten", "gestell", new Vector3(Heck + 0.02f, 1.10f, 0));
        return _m = m;
    }

    private static Werkstueck Gestell(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.45f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        Color lack = Werkstueck.Wahl(1), dunkel = Werkstueck.Wahl(2);
        if (!mittel)
        {
            using (w.Aus(dunkel, Stoff.Lack, 0.7f)) { w.Quader(-5.5f, 2.55f, 0.36f, 1.55f, -0.95f, 0.95f, 0); w.Quader(-0.95f, -4.0f, 0.62f, 1.60f, -1.42f, 1.42f, 0); }
            using (w.Aus(lack, Stoff.Lack, 0.45f))
            {
                w.Quader(-5.9f, -4.6f, 1.55f, 2.50f, -1.45f, 1.45f, 0); w.Quader(-4.65f, -1.5f, 1.6f, 2.42f, -1.1f, 1.1f, 0);
                foreach (int s in PM) { w.Quader(-5.0f, -3.9f, 2.3f, 4.6f, s * 0.76f, s * 0.90f, 0); w.Quader(0.56f, 2.55f, 1.72f, 1.86f, s * 1.10f, s * 2.245f, 0); }
                w.Quader(-0.93f, 1.05f, 3.76f, 3.92f, -0.75f, 0.75f, 0); w.Quader(-0.95f, 1.05f, 1.62f, 2.36f, -0.8f, 0.8f, 0);
            }
            using (w.Aus(Scheibe, Stoff.Matt, 0)) w.Quader(-0.94f, 1.12f, 2.36f, 3.76f, -0.77f, 0.77f, 0);
            Leuchte(w, new Vector3(2.56f, 1.36f, 0), new Vector3(0.05f, 0.18f, 2.5f), Farben.LichtKalt, 0.6f);
            Leuchte(w, new Vector3(Heck + 0.02f, 2.10f, 0), new Vector3(0.03f, 0.13f, 2.2f), Farben.LichtRot, 0.10f);
            return w;
        }
        // ---- Rahmen: zwei hohe Wangen, vorn das Joch für Achse und Hubzylinder
        using (w.Aus(dunkel, Stoff.Lack, 0.7f))
        {
            foreach (int s in PM)
                w.Prisma(new Vector2[] { new(-5.5f, 0.75f), new(-3.9f, 0.42f), new(0.3f, 0.32f), new(2.45f, 0.62f), new(2.60f, 1.0f), new(2.50f, 1.86f), new(2.05f, 1.90f), new(1.30f, 1.55f), new(-3.7f, 1.50f), new(-5.5f, 1.55f) }, s * 0.62f, s * 0.98f, 0.03f);
            w.Quader(2.10f, 2.54f, 0.55f, 1.30f, -0.70f, 0.70f, 0.03f);
            w.Quader(-3.9f, 1.4f, 0.55f, 0.75f, -0.7f, 0.7f, 0);
            w.Rohr(new(Vorn, R, -1.05f), new(Vorn, R, 1.05f), 0.30f, nah ? 14 : 8, deckel: false);
            w.Quader(new Vector3(Hinten, R, 0), new Vector3(0.45f, 0.40f, 1.86f), 0.04f);
            foreach (int s in PM) w.Quader(new Vector3(2.30f, 1.66f, s * 0.80f), new Vector3(0.36f, 0.44f, 0.50f), 0.04f);
        }
        // ---- Lagerbock des Arms, hinten
        using (w.Aus(lack, Stoff.Lack, 0.35f))
            foreach (int s in PM)
                w.Prisma(new Vector2[] { new(-5.45f, 1.5f), new(-3.15f, 1.5f), new(-4.06f, 4.10f), new(-4.18f, 4.60f), new(-4.50f, 4.75f), new(-4.82f, 4.60f), new(-5.0f, 4.10f) }, s * 0.76f, s * 0.90f, 0.02f);
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.3f)) w.Rohr(Lager + Vector3.Back * -0.97f, Lager + Vector3.Back * 0.97f, 0.16f, nah ? 14 : 6);
        // ---- Heckgewicht und Motorhaube: weich gerundet
        int n = nah ? 4 : mittel ? 2 : 1;
        using (w.Aus(lack, Stoff.Lack, 0.45f))
        {
            (Vector3[], string[]) G(float h, float v, float b, float y, float rh) => Ring(h, v, b, y, 0.06f, rh, n);
            var ringe = mittel ? new[] { G(-5.62f, -4.6f, 0.88f, 0.72f, 0.35f), G(-5.88f, -4.6f, 0.92f, 1.0f, 0.45f), G(-5.90f, -4.6f, 0.92f, 1.66f, 0.45f), G(-5.90f, -4.6f, 1.47f, 1.70f, 0.45f), G(-5.86f, -4.6f, 1.45f, 2.30f, 0.45f), G(-5.70f, -4.6f, 1.36f, 2.52f, 0.42f) } : new[] { G(-5.88f, -4.6f, 1.45f, 0.9f, 0.45f), G(-5.90f, -4.6f, 1.47f, 2.50f, 0.45f) };
            Haut(w, ringe, (_, _) => 0, 1, true, false, true);
            w.Quader(-4.65f, -1.50f, 1.72f, 2.42f, -1.10f, 1.10f, 0.08f); // Haube
        }
        using (w.Aus(Farben.Gelb, Stoff.Warnstreifen, 0.4f)) if (mittel) foreach (int s in PM) w.Quader(new Vector3(-5.888f, 1.36f, s * 0.70f), new Vector3(0.024f, 0.42f, 0.50f), 0);
        using (w.Aus(Farben.Schwarz, Stoff.Kunststoff, 0.4f))
        {
            foreach (int s in PM)
            {
                if (mittel) w.Quader(-4.3f, -2.6f, 1.85f, 2.30f, s * 1.095f, s * 1.112f, 0);
                if (nah) for (int i = 0; i < 9; i++) using (w.Aus(new Color(0.32f, 0.33f, 0.34f), Stoff.Lack, 0.3f)) w.Quader(-4.28f, -2.62f, 1.875f + i * 0.048f, 1.888f + i * 0.048f, s * 1.112f, s * 1.122f, 0);
                w.Quader(-0.95f, -4.0f, 0.62f, 1.46f, s * 1.0f, s * 1.42f, 0.05f); // Tank und Kisten zwischen den Achsen
            }
            if (nah) for (int i = 0; i < 6; i++) w.Quader(-5.8995f, -5.88f, 1.72f + i * 0.085f, 1.755f + i * 0.085f, -0.62f, 0.62f, 0);
            w.Rohr(new(-2.0f, 2.40f, -0.82f), new(-2.0f, 3.25f, -0.82f), 0.085f, nah ? 10 : 5); // Auspuff
        }
        // ---- Kotflügel und Laufbühnen
        foreach (int s in PM)
        {
            using (w.Aus(lack, Stoff.Lack, 0.5f))
            {
                Kotfluegel(w, new Vector3(Vorn, R, s * 1.67f), 1.15f, 1.02f, nah ? 9 : mittel ? 5 : 3, 0.16f, 0.86f, mittel ? 0.03f : 0);
                w.Quader(-3.95f, 0.62f, 1.60f, 1.68f, s * 1.08f, s * 1.72f, 0.01f);
            }
            if (mittel) using (w.Aus(dunkel, Stoff.Lack, 0.7f))
            {
                foreach (float x in new[] { -0.75f, -0.20f }) w.Quader(x - 0.02f, x + 0.02f, 0.48f, 1.62f, s * 1.45f, s * 1.76f, 0);
                for (int i = 0; i < 3; i++) w.Quader(-0.75f, -0.20f, 0.50f + i * 0.36f, 0.54f + i * 0.36f, s * 1.45f, s * 1.76f, 0);
            }
            using (w.Aus(Werkstueck.Wahl(3), Stoff.Lack, 0.3f))
                if (mittel) w.Gelaender(new Vector3[] { new(-0.95f, 1.68f, s * 1.68f), new(-3.9f, 1.68f, s * 1.68f), new(-3.9f, 1.68f, s * 1.15f) }, 1.0f, 1.5f, 0.020f, false, nah ? 5 : 3);
            Leuchte(w, new Vector3(2.60f, 1.36f, s * 1.28f), new Vector3(0.05f, 0.18f, 0.26f), Farben.LichtKalt, 0.9f);
            if (mittel) using (w.Aus(dunkel, Stoff.Lack, 0.5f)) w.Quader(2.30f, 2.58f, 1.22f, 1.50f, s * 0.95f, s * 1.45f, 0.02f);
            Leuchte(w, new Vector3(Heck + 0.02f, 2.10f, s * 0.88f), new Vector3(0.03f, 0.13f, 0.30f), Farben.LichtRot, 0.16f);
            if (nah) w.Schrift("45 t", Seite(new Vector3(-1.86f, 2.22f, s * 1.103f), s), 0.20f, Werkstueck.Wahl(2));
        }
        if (nah) w.Schrift("RS 07", NachHinten(new Vector3(-5.872f, 2.36f, 0)), 0.17f, Werkstueck.Wahl(2));
        // ---- Kabine unter dem Arm, rundum verglast
        using (w.Aus(lack, Stoff.Lack, 0.3f))
        {
            (Vector3[], string[]) K(float v, float h, float y, float b) => Ring(h, v, b, y, 0.14f, 0.08f, nah ? 3 : 1, 0.48f, -0.62f);
            w.Quader(-0.95f, 1.0f, 1.62f, 1.95f, -0.80f, 0.80f, 0.03f);
            var ringe = new[] { K(1.02f, -0.95f, 1.95f, 0.80f), K(1.12f, -0.95f, 2.30f, 0.80f), K(1.24f, -0.95f, 2.38f, 0.80f), K(1.06f, -0.93f, 3.74f, 0.76f), K(1.04f, -0.92f, 3.86f, 0.74f), K(0.90f, -0.84f, 3.92f, 0.66f) };
            Haut(w, ringe, (j, was) => j is 0 or 2 && was is "vorn" or "seite0" or "seite1" or "eckev" && j is 0 or 2 ? 1 : j == 2 && was is "seite2" or "hinten" && j == 2 ? 1 : 0, stufe, true, true, true);
        }
        if (mittel) { Lenkplatz(w, Sitz, nah); using (w.Aus(Innen, Stoff.Matt, 0)) { w.Quader(-0.9f, 0.95f, 1.96f, 2.0f, -0.74f, 0.74f, 0); w.Quader(new Vector3(0.78f, 2.52f, 0), new Vector3(0.22f, 0.30f, 0.9f), 0.03f); w.Quader(new Vector3(0.18f, 2.70f, 0.42f), new Vector3(0.55f, 0.12f, 0.20f), 0.03f); } }
        foreach (int s in PM) w.Scheinwerfer(new Vector3(1.06f, 3.98f, s * 0.42f), new Vector3(1, -0.35f, 0), 0.22f, 0.15f, Farben.LichtKalt, 0.8f);
        if (mittel) foreach (int s in PM) { Spiegel(w, new Vector3(0.95f, 3.05f, s * 0.80f), 0.62f, s, 0.42f, nah); }
        w.Rohr(new(-1.62f, 2.40f, 1.0f), new(-1.62f, 3.16f, 1.0f), 0.02f, 4);
        Rundumlicht(w, new Vector3(-1.62f, 3.14f, 1.0f), nah);
        return w;
    }

    private static Werkstueck Arm(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.25f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        using var _ = w.Bei(new Transform3D(Basis.Identity, -Lager));
        using (w.Aus(Werkstueck.Wahl(2), Stoff.Lack, 0.3f))
        {
            if (!mittel) w.Quader(2.18f, 2.50f, 4.08f, 4.98f, -0.56f, 0.56f, 0);
            // Seitenansicht des Außenkastens, die Unterseite steigt vorn an
            w.Prisma(new Vector2[] { new(-5.05f, 4.02f), new(-4.55f, 3.94f), new(-2.6f, 4.02f), new(1.1f, 4.08f), new(2.42f, 4.16f), new(2.42f, 4.90f), new(-4.4f, 4.92f), new(-5.05f, 4.62f) }, -0.50f, 0.50f, mittel ? 0.05f : 0);
            if (mittel)
            {
                w.Quader(2.18f, 2.50f, 4.08f, 4.98f, -0.56f, 0.56f, 0.02f); // Kragen
                foreach (float x in new[] { -3.2f, -1.4f, 0.4f }) foreach (int s in PM) w.Quader(x - 0.03f, x + 0.03f, 4.08f, 4.88f, s * 0.50f, s * 0.525f, 0);
                foreach (int s in PM) w.Prisma(new Vector2[] { new(0.1f, 4.12f), new(1.25f, 4.12f), new(0.92f, 3.86f), new(0.46f, 3.86f) }, s * 0.56f, s * 0.80f, 0.015f); // Lager der Hubzylinder
            }
        }
        if (nah)
        {
            // Schläuche in einer Führung auf dem Arm, Schaltkasten
            for (int i = 0; i < 4; i++) using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.2f)) w.Rohr(new(-4.3f, 4.938f, -0.32f + i * 0.055f), new(2.2f, 4.938f, -0.32f + i * 0.055f), 0.020f, 5);
            for (int i = 0; i < 6; i++) using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.2f)) w.Quader(new Vector3(-4.0f + i * 1.2f, 4.950f, -0.24f), new Vector3(0.05f, 0.06f, 0.28f), 0);
        }
        if (mittel) foreach (int s in PM) { w.Schrift("OSTKAI", Seite(new Vector3(-0.5f, 4.50f, s * 0.503f), s), 0.36f, Werkstueck.Wahl(1)); }
        return w;
    }

    private static Werkstueck Teleskop(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.2f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        using var _ = w.Bei(new Transform3D(Basis.Identity, -Lager - new Vector3(5.2f, 0, 0)));
        using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.25f))
        {
            w.Prisma(new Vector2[] { new(0.7f, 4.22f), new(3.75f, 4.22f), new(4.20f, 4.05f), new(4.35f, 3.70f), new(4.85f, 3.70f), new(4.92f, 4.30f), new(4.55f, 4.80f), new(3.9f, 4.86f), new(0.7f, 4.86f) }, -0.42f, 0.42f, mittel ? 0.04f : 0);
            if (nah) foreach (int s in PM) w.Rohr(new(4.60f, 3.86f, s * 0.42f), new(4.60f, 3.86f, s * 0.52f), 0.17f, 14);
        }
        if (mittel) using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.3f)) w.Rohr(new(4.60f, 3.86f, -0.50f), new(4.60f, 3.86f, 0.50f), 0.09f, nah ? 12 : 5);
        // Pendeldämpfer
        if (mittel) Hydraulik(w, new Vector3(3.55f, 4.18f, 0), new Vector3(4.28f, 3.42f, 0), 0.07f, 0.6f, Werkstueck.Wahl(2), stufe);
        if (mittel) foreach (int s in PM) w.Scheinwerfer(new Vector3(3.3f, 4.13f, s * 0.28f), new Vector3(0.45f, -1, 0), 0.24f, 0.17f, Farben.LichtKalt, 0.9f);
        return w;
    }

    /// <summary>Drehkopf und Mittelteil des Greifrahmens. Ursprung im Drehpunkt unter der Armspitze.</summary>
    private static Werkstueck Greifrahmen(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.3f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        using var _ = w.Bei(0, -3.62f, 0);
        const float b = GreifU + 0.30f; // Mitte der Längsträger
        using (w.Aus(Werkstueck.Wahl(2), Stoff.Lack, 0.4f))
        {
            if (!mittel) w.Quader(-0.5f, 0.5f, 2.5f, 3.9f, -0.5f, 0.5f, 0); else w.Quader(-0.24f, 0.24f, 3.36f, 3.92f, -0.34f, 0.34f, 0.04f);
            if (mittel) { w.Rohr(new(0, 2.98f, 0), new(0, 3.38f, 0), 0.52f, nah ? 24 : 10, 0.44f); w.Rohr(new(0, 2.80f, 0), new(0, 2.98f, 0), 0.72f, nah ? 28 : 10, fase: 0.02f); }
            // Schlitten und Mittelkasten
            w.Quader(-0.95f, 0.95f, 2.52f, 2.80f, -0.85f, 0.85f, 0.04f);
        }
        using (w.Aus(Werkstueck.Wahl(3), Stoff.Lack, 0.45f))
        {
            foreach (int s in PM)
            {
                w.Quader(s * 0.30f, s * 0.66f, b - 0.19f, b + 0.24f, -2.45f, 2.45f, 0.03f);
                if (mittel) w.Traeger(new(s * 0.48f, 2.62f, 0.8f), new(s * 0.48f, b + 0.24f, 2.2f), 0.12f, 0.08f, 0); 
                if (mittel) w.Traeger(new(s * 0.48f, 2.62f, -0.8f), new(s * 0.48f, b + 0.24f, -2.2f), 0.12f, 0.08f, 0);
            }
            if (mittel) foreach (float z in new[] { -1.9f, 0f, 1.9f }) w.Quader(-0.64f, 0.64f, b - 0.08f, b + 0.15f, z - 0.12f, z + 0.12f, 0);
        }
        if (nah)
        {
            w.Schraubenkranz(new Vector3(0, 2.985f, 0), Vector3.Up, 0.62f, 12, 0.03f);
            Hydraulik(w, new Vector3(-0.80f, 2.86f, -0.75f), new Vector3(-0.80f, 2.86f, 0.75f), 0.05f, 0.5f, Farben.StahlDunkel, 0);
            for (int i = 0; i < 3; i++) using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.2f)) w.Leitung(Enumerable.Range(0, 13).Select(k => { float t = k / 12f; return new Vector3(-0.35f - 0.35f * Mathf.Sin(t * Mathf.Pi), Mathf.Lerp(3.9f, 2.80f, t), -0.25f + i * 0.07f); }).ToList(), 0.018f, 5);
            using (w.Aus(Farben.Stahl, Stoff.Lack, 0.3f)) w.Quader(0.68f, 0.92f, 2.80f, 3.12f, -0.55f, 0.05f, 0.02f);
        }
        return w;
    }

    /// <summary>Ausfahrbares Ende mit Drehzapfen und Führungsblechen. Ursprung an der Stirnseite.</summary>
    private static Werkstueck Auszug(int stufe, int s)
    {
        var w = new Werkstueck { Schmutz = 0.4f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        using (w.Aus(Farben.Stahl, Stoff.Lack, 0.4f)) if (mittel) foreach (int q in PM) w.Quader(q * 0.36f, q * 0.60f, -0.13f, 0.17f, -s * 0.9f, -s * 0.2f, 0);
        using (w.Aus(Werkstueck.Wahl(3), Stoff.Lack, 0.45f)) w.Quader(-1.24f, 1.24f, -0.17f, 0.19f, -s * 0.34f, 0, 0.03f);
        using (w.Aus(Farben.Gelb, Stoff.Warnstreifen, 0.3f))
        {
            if (mittel) w.Quader(-1.0f, 1.0f, -0.13f, 0.15f, -s * 0.004f, -s * 0.03f, 0);
            foreach (int q in PM) w.Quader(q * 1.215f, q * 1.30f, -0.20f, 0.22f, -s * 0.36f, -s * 0.0f, 0.01f);
        }
        foreach (int q in PM)
        {
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) { w.Quader(new Vector3(q * (mittel ? 1.13f : 0.90f), -0.223f, -s * 0.17f), new Vector3(mittel ? 0.18f : 0.8f, 0.145f, 0.20f), 0.01f); if (mittel) w.Rohr(new(q * 1.13f, -0.297f, -s * 0.17f), new(q * 1.13f, -0.26f, -s * 0.17f), 0.03f, 8, 0.045f); }
            if (nah) using (w.Aus(Farben.Schwarz, Stoff.Lack, 0.3f)) { w.Quader(new Vector3(q * 1.13f, 0.24f, -s * 0.17f), new Vector3(0.26f, 0.12f, 0.24f), 0.01f); }
        }
        if (mittel && !nah) return w;
        return w;
    }
}
