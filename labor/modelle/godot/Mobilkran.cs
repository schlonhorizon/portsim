using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static Portsim.Modelle.Fahrzeugteile;

namespace Portsim.Modelle;

/// <summary>
/// Hafenmobilkran, groß, nach R18, F10: Fahrgestell 20,7 × 6,5 m, Stützbreite 13,5 × 13,5 m, Turm 35,9 m, Ausladung 11 bis 54 m. Arbeitsstellung auf Stützen.
/// Ursprung am Boden in der Drehmitte, der Ausleger zeigt nach +x.
/// </summary>
public static class Mobilkran
{
    public const float Laenge = 20.7f, Breite = 6.5f, Stuetz = 6.75f, Turm = 35.9f, GelenkX = 2.75f, GelenkY = 21.5f, Lang = 51.2f, RuheWinkel = 46f, HakenY = 15.5f;
    private const float RadR = 0.72f, DrehY = 2.62f, TurmX = 0.9f;
    private static readonly float[] Achsen = { -9.35f, -7.95f, -4.75f, -3.25f, -1.75f, 1.75f, 3.25f, 4.75f, 7.95f, 9.35f };
    private static readonly float[] StuetzX = { -Stuetz + 0.35f, Stuetz - 0.35f };
    public static readonly Vector3 Sitz = new(3.05f, 26.15f, -2.55f);
    private static Vector3 Spitze => new(Mathf.Cos(Mathf.DegToRad(RuheWinkel)) * Lang, Mathf.Sin(Mathf.DegToRad(RuheWinkel)) * Lang, 0);
    private static readonly Color Dunkel = new(0.20f, 0.21f, 0.22f), Seilfarbe = new(0.16f, 0.165f, 0.17f);

    private static Modell? _m;
    public static Modell Modell()
    {
        if (_m != null) return _m;
        var m = new Modell { Id = "hafenmobilkran", Name = "Hafenmobilkran, groß", Klasse = Klasse.Geraet, Kranlack = true, Vorn = Modelle.Modell.PlusXVorn, Farben = new[] { new Color(0.90f, 0.56f, 0.06f), Dunkel, Farben.Weiss }, Grenzen = (110, 260), Kleinst = (0.55f, 1.6f) };
        m.Mit("unterwagen", null, Vector3.Zero, Unterwagen);
        for (int i = 0; i < Achsen.Length; i++)
        {
            int k = i;
            m.Mit($"achse_{i + 1:00}", "unterwagen", new Vector3(Achsen[i], RadR, 0), s => Radgruppe(s, k));
        }
        for (int x = 0; x < 2; x++) foreach (int z in PM)
        {
            int q = z; string name = $"{(x == 1 ? "vorn" : "hinten")}_{(z < 0 ? "links" : "rechts")}";
            m.Mit("stuetze_" + name, "unterwagen", new Vector3(StuetzX[x], 1.55f, z * 3.0f), s => Stuetze(s, q));
        }
        m.Mit("oberwagen", null, new Vector3(0, DrehY, 0), Oberwagen);
        var g = new Vector3(GelenkX, GelenkY - DrehY, 0);
        m.Mit("ausleger", "oberwagen", g, Ausleger);
        m.Mit("wippzylinder", "oberwagen", new Vector3(3.0f, 5.2f - DrehY, 0), s => { var w = new Werkstueck(); Hydraulik(w, Vector3.Zero, new Vector3(GelenkX, GelenkY, 0) + Spitze * 0.27f + new Vector3(Spitze.Y, -Spitze.X, 0).Normalized() * 1.62f - new Vector3(3.0f, 5.2f, 0), 0.36f, 0.60f, Werkstueck.Wahl(2), s, 0.24f); return w; });
        m.Mit("halteseile", "oberwagen", new Vector3(TurmX - 0.1f, Turm - 0.75f - DrehY, 0), Halteseile);
        m.Mit("hubseile", "ausleger", Spitze + new Vector3(0.35f, -0.7f, 0), Hubseile);
        m.Mit("greifrahmen", "hubseile", new Vector3(0, HakenY - (GelenkY + Spitze.Y - 0.7f), 0), Haken);
        m.Punkt("ladepunkt", "greifrahmen", new Vector3(0, -3.92f, 0)).Punkt("fahrersitz", "oberwagen", Sitz - new Vector3(0, DrehY, 0));
        m.Paar("lampe_vorn", "unterwagen", new Vector3(Laenge / 2 - 0.02f, 1.55f, 2.6f)).Paar("lampe_hinten", "unterwagen", new Vector3(-Laenge / 2 + 0.02f, 1.55f, 2.6f));
        m.Punkt("hindernisfeuer", "ausleger", Spitze + new Vector3(0, 0.40f, 0)).Punkt("lampe_ausleger", "ausleger", Spitze * 0.62f + new Vector3(0.5f, -1.0f, 0)).Punkt("lampe_turm", "oberwagen", new Vector3(2.3f, 23.0f - DrehY, 0));
        return _m = m;
    }

    private static Werkstueck Radgruppe(int stufe, int nr)
    {
        var w = new Werkstueck();
        if (stufe == 2) { using (w.Aus(Farben.Gummi, Stoff.Gummi, 0.7f)) foreach (int q in PM) if (nr % 2 == 0) w.Quader(new Vector3(nr < 5 ? 0.75f : 0.75f, 0, q * 2.55f), new Vector3(2.6f, 2 * RadR, 1.1f), 0); return w; }
        var a = Rad(RadR, 0.40f, true, stufe == 0 ? 0 : 1, Werkstueck.Wahl(2), false, 0.50f);
        var i = Rad(RadR, 0.40f, true, stufe, null, true);
        foreach (int q in PM)
        {
            var b = new Basis(Vector3.Up, q > 0 ? 0 : Mathf.Pi);
            w.Setze(a, new Transform3D(b, new Vector3(0, 0, q * 2.88f)));
            if (stufe == 0) w.Setze(i, new Transform3D(b, new Vector3(0, 0, q * 2.36f)));
        }
        using (w.Aus(Farben.Rahmen, Stoff.Lack, 0.8f)) w.Rohr(new(0, 0, -2.8f), new(0, 0, 2.8f), 0.14f, 6, deckel: false);
        return w;
    }

    private static Werkstueck Unterwagen(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.5f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        const float l = Laenge / 2;
        if (!mittel) using (w.Aus(Werkstueck.Wahl(2), Stoff.Lack, 0.5f)) w.Quader(-l + 0.001f, l - 0.001f, 1.05f, 2.15f, -1.55f, 1.55f, 0);
        using (w.Aus(Werkstueck.Wahl(2), Stoff.Lack, 0.55f))
        {
            // Längskasten, an den Enden flacher
            if (mittel) w.Prisma(new Vector2[] { new(-l + 0.05f, 1.42f), new(-l + 0.9f, 1.05f), new(l - 0.9f, 1.05f), new(l - 0.05f, 1.42f), new(l - 0.05f, 1.95f), new(3.4f, 2.18f), new(-3.4f, 2.18f), new(-l + 0.05f, 1.95f) }, -1.55f, 1.55f, 0.05f);
            foreach (float x in StuetzX) { w.Quader(x - 0.78f, x + 0.78f, 0.98f, 2.10f, -Breite / 2, Breite / 2, 0.05f); }
            w.Rohr(new(0, 2.15f, 0), new(0, DrehY - 0.14f, 0), 1.95f, nah ? 40 : 14);
        }
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.3f)) if (mittel) w.Rohr(new(0, DrehY - 0.14f, 0), new(0, DrehY, 0), 2.08f, nah ? 44 : 14);
        // Laufflächen über den Rädern, gelbe Geländer
        using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.5f)) foreach (int s in PM)
        {
            w.Quader(-StuetzX[1] + 0.85f, StuetzX[1] - 0.85f, 1.62f, 1.76f, s * 1.5f, s * (Breite / 2), 0.02f);
            foreach (int q in PM) w.Quader(q * (StuetzX[1] + 0.85f), q * (l - 0.04f), 1.62f, 1.76f, s * 1.5f, s * (Breite / 2), 0.02f);
            if (mittel) foreach (float x in new[] { -2.5f, 2.5f }) w.Quader(x - 0.03f, x + 0.03f, 1.0f, 1.64f, s * 1.5f, s * 1.9f, 0);
        }
        if (nah)
        {
            foreach (int s in PM)
            {
                using (w.Aus(Farben.Gelb, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(-5.4f, 1.76f, s * 3.18f), new(-2.6f, 1.76f, s * 3.18f) }, 1.05f, 1.4f, 0.022f, false, 5);
                using (w.Aus(Farben.Gelb, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(2.6f, 1.76f, s * 3.18f), new(5.4f, 1.76f, s * 3.18f) }, 1.05f, 1.4f, 0.022f, false, 5);
                w.Treppe(new Vector3(-0.0f, 0.35f, s * 3.62f), new Vector3(-0.0f, 1.76f, s * 2.95f), 0.8f, Farben.Gelb, 0.24f, false);
            }
            foreach (int e in PM) foreach (int s in PM)
            {
                // Schaltkästen, Batteriekasten und Leitungen auf den Laufflächen
                using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.4f)) { w.Quader(e * 8.45f, e * 9.45f, 1.76f, 2.36f, s * 1.75f, s * 2.35f, 0.02f); w.Quader(e * 8.41f, e * 9.49f, 2.36f, 2.40f, s * 1.71f, s * 2.39f, 0.01f); using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.3f)) { w.Quader(e * 8.945f, e * 8.955f, 1.80f, 2.34f, s * 2.35f, s * 2.354f, 0); foreach (float d in new[] { -0.07f, 0.07f }) w.Quader(e * (8.95f + d) - 0.015f, e * (8.95f + d) + 0.015f, 1.98f, 2.14f, s * 2.35f, s * 2.375f, 0); for (int i = 0; i < 4; i++) w.Quader(e * 8.52f, e * 8.80f, 2.16f + i * 0.04f, 2.175f + i * 0.04f, s * 2.35f, s * 2.354f, 0); } }
                using (w.Aus(Werkstueck.Wahl(2), Stoff.Lack, 0.4f)) w.Quader(e * 7.55f, e * 8.35f, 1.76f, 2.12f, s * 1.72f, s * 2.6f, 0.03f);
                using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.3f)) for (int i = 0; i < 3; i++) w.Rohr(new(e * 2.2f, 2.21f, s * (0.95f + i * 0.09f)), new(e * 8.0f, 2.08f, s * (0.95f + i * 0.09f)), 0.03f, 5, deckel: false);
                using (w.Aus(Farben.Gelb, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(e * 7.4f, 1.76f, s * 3.18f), new(e * (l - 0.1f), 1.76f, s * 3.18f), new(e * (l - 0.1f), 1.76f, s * 1.6f) }, 1.05f, 1.4f, 0.022f, false, 5);
            }
            for (int i = 0; i < 24; i++) { float a = Mathf.Tau * i / 24; using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.3f)) w.Rohr(new(Mathf.Cos(a) * 1.80f, 2.16f, Mathf.Sin(a) * 1.80f), new(Mathf.Cos(a) * 1.80f, 2.24f, Mathf.Sin(a) * 1.80f), 0.045f, 5); }
        }
        if (nah) w.Miss("Unterwagenteile", () => Kranteile.Unterwagen(w, l, Breite, StuetzX));
        foreach (int e in PM)
        {
            using (w.Aus(Farben.Gelb, Stoff.Warnstreifen, 0.5f)) if (mittel) w.Quader(e * (l - 0.05f), e * (l - 0.001f), 1.42f, 1.72f, -1.5f, 1.5f, 0);
            foreach (int s in PM) { using (w.Aus(Werkstueck.Wahl(2), Stoff.Lack, 0.5f)) if (mittel) w.Quader(e * (l - 0.35f), e * (l - 0.03f), 1.38f, 1.72f, s * 2.2f, s * 3.0f, 0.02f); Leuchte(w, new Vector3(e * (l - 0.018f), 1.55f, s * 2.6f), new Vector3(0.03f, 0.20f, 0.55f), e > 0 ? Farben.LichtKalt : Farben.LichtRot, e > 0 ? 0.9f : 0.16f); }
        }
        return w;
    }

    /// <summary>Stütze: Schiebeträger, Zylinder und Teller. Der Ursprung liegt dort, wo der Träger aus dem Fahrgestell kommt.</summary>
    private static Werkstueck Stuetze(int stufe, int s)
    {
        var w = new Werkstueck { Schmutz = 0.5f };
        bool nah = stufe == 0;
        float a = Stuetz - 3.0f;
        using (w.Aus(Farben.Gelb, Stoff.Lack, 0.4f)) { w.Quader(-0.55f, 0.55f, -0.36f, 0.36f, -s * 0.4f, s * (a + 0.35f), 0.03f); }
        using (w.Aus(Farben.Gelb, Stoff.Warnstreifen, 0.4f)) w.Quader(-0.57f, 0.57f, -0.34f, 0.34f, s * (a + 0.30f), s * (a + 0.37f), 0.01f);
        using (w.Aus(Werkstueck.Wahl(2), Stoff.Lack, 0.4f)) w.Rohr(new(0, -0.55f, s * a), new(0, 0.75f, s * a), 0.30f, nah ? 16 : 6, fase: 0.02f);
        using (w.Aus(new Color(0.78f, 0.79f, 0.80f), Stoff.Stahl, 0.1f)) w.Rohr(new(0, -1.25f, s * a), new(0, -0.5f, s * a), 0.19f, nah ? 14 : 5, deckel: false);
        using (w.Aus(Farben.StahlDunkel, Stoff.Lack, 0.7f)) { w.Rohr(new(0, -1.36f, s * a), new(0, -1.15f, s * a), 0.42f, nah ? 16 : 6, 0.24f); w.Quader(-0.95f, 0.95f, -1.55f, -1.36f, s * a - 0.95f, s * a + 0.95f, 0.03f); }
        if (nah) using (w.Aus(Farben.StahlDunkel, Stoff.Lack, 0.7f)) for (int i = 0; i < 4; i++) { float v = Mathf.Pi / 4 + i * Mathf.Pi / 2; w.Traeger(new(Mathf.Cos(v) * 0.25f, -1.28f, s * a + Mathf.Sin(v) * 0.25f), new(Mathf.Cos(v) * 1.1f, -1.34f, s * a + Mathf.Sin(v) * 1.1f), 0.04f, 0.16f, 0); }
        return w;
    }

    private static Werkstueck Oberwagen(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.3f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        using var _ = w.Bei(0, -DrehY, 0);
        Color lack = Werkstueck.Wahl(1), dunkel = Werkstueck.Wahl(2), weiss = Werkstueck.Wahl(3);
        // ---- Drehbühne
        using (w.Aus(dunkel, Stoff.Lack, 0.4f))
        {
            w.Prisma(new Vector2[] { new(-8.9f, 2.95f), new(-3.0f, DrehY + 0.02f), new(2.6f, DrehY + 0.02f), new(3.5f, 2.95f), new(3.5f, 3.35f), new(-8.9f, 3.35f) }, -1.7f, 1.7f, 0.04f);
            w.Quader(-8.8f, 2.4f, 3.22f, 3.35f, -2.95f, 2.95f, 0.02f);
        }
        // ---- Maschinenhaus mit gerundeten Ecken, Lamellen, Türen
        int n = nah ? 4 : 1;
        w.Miss("Haus", () =>
        {
            using (w.Aus(lack, Stoff.Lack, 0.35f))
            {
                (Vector3[], string[]) H(float y, float ein) => Ring(-8.2f + ein, -0.9f - ein, 2.25f - ein, y, 0.32f, 0.32f, n);
                Haut(w, mittel ? new[] { H(3.35f, 0), H(6.45f, 0), H(6.62f, 0.07f), H(6.70f, 0.20f) } : new[] { H(3.35f, 0), H(6.70f, 0) }, (_, _) => 0, 1, true, false);
            }
            foreach (int s in PM)
            {
                using (w.Aus(Farben.Schwarz, Stoff.Kunststoff, 0.3f)) if (mittel) w.Quader(-7.4f, -5.0f, 4.2f, 5.9f, s * 2.245f, s * 2.262f, 0);
                if (nah) using (w.Aus(lack, Stoff.Lack, 0.3f)) for (int i = 0; i < 12; i++) w.Traeger(new(-7.38f, 4.28f + i * 0.14f, s * 2.275f), new(-5.02f, 4.28f + i * 0.14f, s * 2.275f), 0.06f, 0.012f, 0, new Vector3(0, 1, s));
                if (nah) using (w.Aus(weiss, Stoff.Lack, 0.3f)) { w.Quader(-3.6f, -2.75f, 3.45f, 5.45f, s * 2.245f, s * 2.275f, 0.01f); using (w.Aus(Farben.Schwarz, Stoff.Matt)) w.Quader(-2.95f, -2.85f, 4.35f, 4.50f, s * 2.275f, s * 2.31f, 0); }
                if (mittel) w.Schrift("OSTKAI", Seite(new Vector3(-3.6f, 6.0f, s * 2.256f), s), 0.42f, Werkstueck.Wahl(2));
            }
            if (mittel) { using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) { foreach (float z in new[] { -0.8f, 0.8f }) w.Rohr(new(-6.8f, 6.65f, z), new(-6.8f, 7.6f, z), 0.16f, nah ? 12 : 5); w.Quader(-5.6f, -3.4f, 6.68f, 7.05f, -1.2f, 1.2f, 0.04f); } if (nah) foreach (float x in new[] { -5.0f, -4.0f }) using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.2f)) w.Rohr(new(x, 7.04f, 0), new(x, 7.07f, 0), 0.42f, 18); }
        });
        // ---- Gegengewicht
        using (w.Aus(dunkel, Stoff.Lack, 0.4f)) for (int i = 0; i < 3; i++) w.Quader(-9.75f, -8.32f, 2.95f + i * 1.02f, 3.93f + i * 1.02f, -2.6f, 2.6f, 0.07f);
        using (w.Aus(Farben.Gelb, Stoff.Warnstreifen, 0.4f)) if (mittel) foreach (int s in PM) w.Quader(-9.765f, -9.74f, 3.05f, 5.9f, s * 2.1f, s * 2.5f, 0);
        // ---- Turm: Kasten, nach oben schlanker
        w.Miss("Turm", () =>
        {
            using (w.Aus(lack, Stoff.Lack, 0.25f))
            {
                w.Traeger(new(TurmX, 3.3f, 0), new(TurmX, 20.4f, 0), 2.35f, 2.75f, 0.12f, Vector3.Right, 2.0f, 2.35f);
                w.Traeger(new(TurmX, 20.4f, 0), new(TurmX - 0.1f, Turm - 1.5f, 0), 2.0f, 2.35f, 0.10f, Vector3.Right, 1.35f, 1.35f);
                if (mittel) foreach (float y in new[] { 9.2f, 14.8f, 20.4f, 27.5f }) { float t = Mathf.Clamp((y - 3.3f) / 17.1f, 0, 1), q = Mathf.Clamp((y - 20.4f) / (Turm - 21.9f), 0, 1), a = Mathf.Lerp(Mathf.Lerp(2.35f, 2.0f, t), 1.35f, q), b = Mathf.Lerp(Mathf.Lerp(2.75f, 2.35f, t), 1.35f, q); w.Quader(new Vector3(TurmX - 0.1f * q, y, 0), new Vector3(b + 0.14f, 0.13f, a + 0.14f), 0); w.Quader(new Vector3(TurmX - 0.1f * q, y + 0.17f, 0), new Vector3(b + 0.08f, 0.05f, a + 0.08f), 0); } // Flansche
                foreach (int s in PM) w.Prisma(new Vector2[] { new(TurmX - 1.2f, 3.3f), new(3.4f, 3.3f), new(3.35f, 5.4f), new(2.7f, 5.75f), new(TurmX + 1.0f, 8.4f) }, s * 0.60f, s * 0.76f, 0.02f); // Bock für den Wippzylinder
                foreach (int s in PM) w.Prisma(new Vector2[] { new(TurmX + 0.9f, 19.4f), new(TurmX + 0.9f, 23.4f), new(GelenkX + 0.25f, 22.0f), new(GelenkX + 0.35f, 21.2f) }, s * 1.05f, s * 1.20f, 0.02f); // Lager des Auslegers
            }
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.3f)) if (mittel) { w.Rohr(new(GelenkX, GelenkY, -1.5f), new(GelenkX, GelenkY, 1.5f), 0.2f, nah ? 12 : 5); w.Rohr(new(3.0f, 5.2f, -0.8f), new(3.0f, 5.2f, 0.8f), 0.2f, nah ? 12 : 5); }
            // Kopf mit Seilscheiben
            using (w.Aus(dunkel, Stoff.Lack, 0.3f)) foreach (int s in PM) w.Prisma(new Vector2[] { new(TurmX - 0.75f, Turm - 1.6f), new(TurmX + 0.55f, Turm - 1.6f), new(TurmX + 0.35f, Turm - 0.25f), new(TurmX - 0.1f, Turm), new(TurmX - 0.55f, Turm - 0.25f) }, s * 0.52f, s * 0.62f, 0.02f);
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.3f)) if (mittel) foreach (float z in new[] { -0.36f, -0.12f, 0.12f, 0.36f }) w.Rohr(new(TurmX - 0.1f, Turm - 0.75f, z - 0.05f), new(TurmX - 0.1f, Turm - 0.75f, z + 0.05f), 0.55f, nah ? 18 : 6);
        });
        // ---- Aufstieg: Podeste mit Leitern im Wechsel
        if (mittel) w.Miss("Aufstieg", () =>
        {
            float[] hoehe = { 3.35f, 8.4f, 13.4f, 18.4f, 23.9f };
            for (int i = 1; i < hoehe.Length; i++)
            {
                float y = hoehe[i], h = TurmX - 1.35f;
                w.Rost(new(h - 0.65f, y, -1.35f), new(h - 0.65f, y, 1.35f), 1.3f, Farben.Gelb);
                if (!nah) continue;
                using (w.Aus(Farben.Gelb, Stoff.Lack, 0.25f))
                {
                    w.Gelaender(new Vector3[] { new(h, y, -1.35f), new(h - 1.3f, y, -1.35f), new(h - 1.3f, y, 1.35f), new(h, y, 1.35f) }, 1.1f, 1.4f, 0.022f, false, 4);
                    float z = i % 2 == 0 ? -0.85f : 0.85f;
                    w.Leiter(new Vector3(h - 0.12f, hoehe[i - 1], z), y - hoehe[i - 1] + 0.9f, Vector3.Left, 0.45f, false);
                    foreach (float q in new[] { -0.34f, 0f, 0.34f }) w.Rohr(new(h - 0.12f - (q == 0 ? 0.68f : 0.45f), hoehe[i - 1] + 2.3f, z + q), new(h - 0.12f - (q == 0 ? 0.68f : 0.45f), y + 0.9f, z + q), 0.012f, 3, deckel: false);
                    for (float b = hoehe[i - 1] + 2.3f; b < y + 0.9f; b += 1.1f) w.Leitung(new Vector3[] { new(h - 0.12f, b, z - 0.36f), new(h - 0.57f, b, z - 0.34f), new(h - 0.80f, b, z), new(h - 0.57f, b, z + 0.34f), new(h - 0.12f, b, z + 0.36f) }, 0.014f, 3);
                }
            }
            // Steg vom oberen Podest links um den Turm zur Kabine
            w.Rost(new(TurmX - 2.65f, 23.9f, -1.85f), new(2.6f, 23.9f, -1.85f), 1.0f, Farben.Gelb);
            if (nah) using (w.Aus(Farben.Gelb, Stoff.Lack, 0.25f)) w.Gelaender(new Vector3[] { new(TurmX - 2.65f, 23.9f, -1.35f), new(TurmX - 2.65f, 23.9f, -2.35f), new(1.2f, 23.9f, -2.35f) }, 1.1f, 1.4f, 0.022f, false, 4);
            using (w.Aus(Farben.Gelb, Stoff.Lack, 0.3f)) { w.Gelaender(new Vector3[] { new(2.35f, 3.35f, -2.9f), new(-0.7f, 3.35f, -2.9f) }, 1.1f, 1.5f, 0.024f, false, nah ? 5 : 3); w.Gelaender(new Vector3[] { new(2.35f, 3.35f, 2.9f), new(-8.7f, 3.35f, 2.9f) }, 1.1f, 1.8f, 0.024f, false, nah ? 5 : 3); w.Gelaender(new Vector3[] { new(-0.7f, 3.35f, -2.9f), new(-8.7f, 3.35f, -2.9f) }, 1.1f, 1.8f, 0.024f, false, nah ? 5 : 3); }
        });
        // ---- Kabine am Turm, weit nach vorn gebaut, Boden vorn aus Glas
        w.Miss("Kabine", () =>
        {
            using (w.Aus(weiss, Stoff.Lack, 0.2f))
            {
                const float kz = -2.55f, y = 24.0f;
                using var hier = w.Bei(0, 0, kz);
                (Vector3[], string[]) K(float v, float h, float yy, float b) => Ring(h, v, b, yy, 0.14f, 0.10f, nah ? 3 : 1, 3.2f, 2.0f);
                if (mittel) Haut(w, new[] { K(3.75f, 1.55f, y + 1.40f, 0.85f), K(4.10f, 1.55f, y + 2.05f, 0.85f), K(4.18f, 1.55f, y + 2.45f, 0.85f), K(3.98f, 1.55f, y + 3.65f, 0.82f), K(3.95f, 1.57f, y + 3.80f, 0.82f), K(3.80f, 1.65f, y + 3.88f, 0.72f) },
                    (j, was) => j is 0 or 1 or 2 && was is "vorn" or "eckev" or "seite0" && j < 3 ? 1 : j == 2 && was == "seite1" ? 1 : 0, stufe, true, true, true);
                else { w.Quader(1.55f, 3.9f, y + 1.4f, y + 3.88f, -0.85f, 0.85f, 0); }
            }
            using (w.Aus(dunkel, Stoff.Lack, 0.3f)) w.Quader(1.4f, 3.3f, 25.05f, 25.40f, -3.3f, -0.9f, 0.03f);
            // Fenster und Tür hinten und an den Seiten, Sonnenblende
            if (mittel) using (w.Aus(new Color(0.05f, 0.06f, 0.07f), Stoff.Lack, 0.1f, 0.99f))
            {
                foreach (int s in PM) w.Quader(1.80f, 2.75f, 26.35f, 27.45f, -2.55f + s * 0.845f, -2.55f + s * 0.865f, 0);
                w.Quader(1.53f, 1.56f, 26.35f, 27.40f, -3.15f, -1.95f, 0);
                w.Quader(3.70f, 4.35f, 27.82f, 27.88f, -3.35f, -1.75f, 0);
            }
            if (nah) using (w.Aus(Farben.Gelb, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(3.25f, 25.40f, -3.45f), new(1.45f, 25.40f, -3.45f) }, 1.0f, 0.9f, 0.022f, false, 4);
            if (nah) Bruecke.Fahrersitz(w, Sitz, Vector3.Right, true);
        });
        if (mittel) foreach (float z in new[] { -0.75f, 0.75f }) w.Scheinwerfer(new Vector3(TurmX + 1.35f, 23.2f, z), new Vector3(1, -0.9f, 0), 0.5f, 0.4f, Farben.LichtKalt, 1);
        if (mittel) w.Scheinwerfer(new Vector3(2.45f, 4.2f, 2.4f), new Vector3(1, -0.7f, 0.2f), 0.4f, 0.3f, Farben.LichtKalt, 0.8f);
        Leuchte(w, new Vector3(TurmX - 0.1f, Turm - 0.06f, 0), new Vector3(0.11f, 0.11f, 0.11f), Farben.LichtRot, 0.5f);
        if (nah) w.Miss("Oberwagenteile", () => Kranteile.Oberwagen(w, TurmX, Turm));
        // ---- Seile vom Windwerk zum Turmkopf
        if (nah) using (w.Aus(Seilfarbe, Stoff.Seil, 0.2f)) foreach (float z in new[] { -0.36f, -0.12f, 0.12f, 0.36f }) w.Rohr(new(-1.4f, 6.6f, z), new(TurmX - 0.62f, Turm - 0.85f, z), 0.022f, 4, deckel: false);
        return w;
    }

    /// <summary>Gitterausleger aus vier Gurten, am Fuß gegabelt, zur Spitze schlanker.</summary>
    private static Werkstueck Ausleger(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.2f, Farbe = Werkstueck.Wahl(1) };
        bool nah = stufe == 0, mittel = stufe <= 1;
        using var _ = w.Bei(new Transform3D(new Basis(Vector3.Back, Mathf.DegToRad(RuheWinkel)), Vector3.Zero)); // u läuft entlang x, v quer nach oben
        // Stützstellen: Weg, halbe Höhe, halbe Breite
        (float U, float H, float B)[] form = { (0.0f, 0.10f, 1.25f), (5.5f, 1.05f, 1.25f), (14.0f, 1.20f, 1.15f), (34.0f, 0.95f, 0.90f), (Lang - 1.6f, 0.48f, 0.55f), (Lang, 0.34f, 0.50f) };
        (float H, float B) F(float u) { for (int i = 1; i < form.Length; i++) if (u <= form[i].U) { float t = (u - form[i - 1].U) / (form[i].U - form[i - 1].U); return (Mathf.Lerp(form[i - 1].H, form[i].H, t), Mathf.Lerp(form[i - 1].B, form[i].B, t)); } return (form[^1].H, form[^1].B); }
        Vector3 E(float u, int a, int b) { var (h, br) = F(u); return new Vector3(u, a * h, b * br); }
        w.Miss("Gurte", () => { for (int i = 1; i < form.Length; i++) foreach (int a in PM) foreach (int b in PM) w.Rohr(E(form[i - 1].U, a, b), E(form[i].U, a, b), i < 3 ? 0.13f : 0.105f, nah ? 10 : mittel ? 5 : 3, deckel: false); });
        w.Miss("Gitter", () =>
        {
            int felder = mittel ? 19 : 4;
            for (int i = 0; i < felder; i++)
            {
                float u0 = Mathf.Lerp(5.5f, Lang - 1.6f, (float)i / felder), u1 = Mathf.Lerp(5.5f, Lang - 1.6f, (i + 1f) / felder);
                int z = i % 2 == 0 ? 1 : -1; float r = nah ? 0.045f : 0.06f; int n = nah ? 6 : 3;
                foreach (int q in PM) { w.Rohr(E(u0, -z, q), E(u1, z, q), r, n, deckel: false); w.Rohr(E(u0, q, -z), E(u1, q, z), r, n, deckel: false); }
                if (nah) { foreach (int q in PM) { w.Rohr(E(u0, -1, q), E(u0, 1, q), r * 0.9f, 5, deckel: false); w.Rohr(E(u0, q, -1), E(u0, q, 1), r * 0.9f, 5, deckel: false); } }
            }
        });
        // Fuß: Verbindung der Gabel, Anschluss des Wippzylinders, die Wangen sind aus Blech
        if (mittel) foreach (int b in PM) w.Prisma(new Vector2[] { new(-0.15f, -0.20f), new(3.9f, -0.80f), new(4.5f, -0.30f), new(4.5f, 0.30f), new(3.9f, 0.80f), new(-0.15f, 0.20f) }, b * 1.25f - 0.05f, b * 1.25f + 0.05f, 0);
        w.Rohr(E(5.5f, 1, -1), E(5.5f, 1, 1), 0.11f, nah ? 8 : 3); w.Rohr(E(5.5f, -1, -1), E(5.5f, -1, 1), 0.11f, nah ? 8 : 3);
        foreach (int s in PM) if (mittel) { w.Rohr(new(0, 0, s * 1.02f), new(0, 0, s * 1.48f), 0.34f, nah ? 16 : 6); w.Prisma(new Vector2[] { new(Lang * 0.27f - 0.75f, -0.95f), new(Lang * 0.27f + 0.75f, -0.95f), new(Lang * 0.27f + 0.30f, -1.85f), new(Lang * 0.27f - 0.30f, -1.85f) }, s * 0.40f, s * 0.50f, 0.01f); }
        // Querträger mit zwei Laschen, dazwischen sitzt der Zylinderkopf auf seinem Bolzen
        if (mittel) { foreach (int e in PM) w.Rohr(new(Lang * 0.27f + e * 0.62f, -1.0f, -1.1f), new(Lang * 0.27f + e * 0.62f, -1.0f, 1.1f), 0.12f, nah ? 10 : 4); using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) w.Rohr(new(Lang * 0.27f, -1.62f, -0.62f), new(Lang * 0.27f, -1.62f, 0.62f), 0.15f, nah ? 14 : 5); }
        // Laufsteg im Ausleger
        if (nah) { using (w.Aus(new Color(0.46f, 0.48f, 0.49f), Stoff.Stahl, 0.3f, 1, Blatt.Gitter)) w.Viereck(new(6f, -0.62f, -0.32f), new(Lang - 2, -0.42f, -0.28f), new(Lang - 2, -0.42f, 0.28f), new(6f, -0.62f, 0.32f), Vector3.Up); }
        // Spitze: Wangen, Seilscheiben, Warnanstrich, Leuchte
        using (w.Aus(Werkstueck.Wahl(3), Stoff.Lack, 0.2f)) foreach (int s in PM) w.Prisma(new Vector2[] { new(Lang - 1.7f, -0.42f), new(Lang - 0.2f, -1.05f), new(Lang + 0.45f, -0.75f), new(Lang + 0.5f, 0.1f), new(Lang - 0.1f, 0.62f), new(Lang - 1.7f, 0.42f) }, s * 0.50f, s * 0.58f, 0.012f);
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.3f)) if (mittel) foreach (float z in new[] { -0.36f, -0.12f, 0.12f, 0.36f }) w.Rohr(new(Lang + 0.02f, -0.30f, z - 0.05f), new(Lang + 0.02f, -0.30f, z + 0.05f), 0.42f, nah ? 18 : 6);
        Leuchte(w, new Vector3(Lang - 0.1f, 0.53f, 0), new Vector3(0.14f, 0.14f, 0.14f), Farben.LichtRot, 0.5f);
        if (mittel) foreach (float u in new[] { 18f, 32f }) { w.Scheinwerfer(new Vector3(u, -1.25f, 0), new Vector3(-0.55f, -1, 0), 0.55f, 0.42f, Farben.LichtKalt, 1); }
        if (mittel) foreach (int s in PM) using (w.Aus(Farben.Weiss, Stoff.Lack, 0.2f)) { float u = 24; w.Quader(u - 3.2f, u + 3.2f, -0.55f, 0.55f, s * 1.10f, s * 1.13f, 0.005f); w.Schrift("MOBIL 1", Seite(new Vector3(u, 0, s * 1.136f), s), 0.80f, Farben.Schwarz); }
        return w;
    }

    private static Werkstueck Halteseile(int stufe)
    {
        var w = new Werkstueck { Farbe = Seilfarbe, Stoff = Stoff.Seil };
        var ziel = new Vector3(GelenkX, GelenkY, 0) + Spitze + new Vector3(-0.2f, 0.35f, 0) - new Vector3(TurmX - 0.1f, Turm - 0.75f, 0);
        foreach (float z in stufe == 0 ? new[] { -0.72f, -0.60f, -0.24f, -0.08f, 0.08f, 0.24f, 0.60f, 0.72f } : stufe == 1 ? new[] { -0.66f, 0f, 0.66f } : new[] { 0f }) w.Rohr(new(0, 0.5f, z), ziel + Vector3.Back * z * 0.75f, stufe == 0 ? 0.032f : 0.05f, stufe == 0 ? 4 : 3, deckel: false);
        return w;
    }

    private static Werkstueck Hubseile(int stufe)
    {
        var w = new Werkstueck { Farbe = Seilfarbe, Stoff = Stoff.Seil };
        float unten = HakenY - (GelenkY + Spitze.Y - 0.7f);
        foreach (float z in stufe == 0 ? new[] { -0.36f, -0.12f, 0.12f, 0.36f } : new[] { 0f }) w.Rohr(new(0, 0, z), new(0, unten, z * 0.8f), stufe == 0 ? 0.024f : 0.05f, stufe == 0 ? 4 : 3, deckel: false);
        return w;
    }

    /// <summary>Hakenflasche mit Drehwerk und Greifrahmen für 40 Fuß, quer zum Ausleger.</summary>
    private static Werkstueck Haken(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.3f };
        bool nah = stufe == 0;
        using (w.Aus(Farben.Gelb, Stoff.Warnstreifen, 0.3f)) foreach (int s in PM) w.Prisma(new Vector2[] { new(-0.45f, 0.35f), new(0.45f, 0.35f), new(0.55f, -0.35f), new(0.25f, -0.95f), new(-0.25f, -0.95f), new(-0.55f, -0.35f) }, s * 0.44f, s * 0.52f, 0.01f);
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.3f)) { foreach (float z in nah ? new[] { -0.29f, -0.1f, 0.1f, 0.29f } : new[] { 0f }) if (stufe < 2) w.Rohr(new(0, 0, z - 0.05f), new(0, 0, z + 0.05f), 0.40f, nah ? 16 : 6); if (stufe < 2) w.Rohr(new(0, -1.65f, 0), new(0, -0.7f, 0), 0.22f, nah ? 12 : 5); }
        using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.3f)) w.Quader(-0.7f, 0.7f, -2.2f, -1.6f, -0.7f, 0.7f, 0.04f);
        using (w.Bei(new Transform3D(new Basis(Vector3.Up, Mathf.Pi / 2), new Vector3(0, -3.82f, 0)))) { var g = Bruecke.Greifrahmen(stufe == 0 ? 0 : 2); w.Setze(g, Transform3D.Identity); if (!nah) using (w.Aus(Farben.Gelb, Stoff.Lack, 0.4f)) foreach (int q in PM) w.Quader(q * 5.8f, q * 6.1f, 0.02f, 0.40f, -1.3274f, 1.3274f, 0); }
        return w;
    }
}
