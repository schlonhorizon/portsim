using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Portsim.Look;

/// <summary>
/// Containerbrücke der Klasse Post-Panamax nach R02: Spurweite 30,48 m, Radabstand 18,2 m, Auslage 44 m, Hubhöhe 32 m, Durchfahrt 14,6 m.
/// x läuft an der Schiene entlang, +z zeigt zum Wasser, Ursprung am Boden mitten zwischen den Schienen.
/// </summary>
public static class Bruecke
{
    public const float HalbSpur = Mass.Spur / 2, HalbRad = 9.1f;
    public const float Traegermitte = 36.0f, TraegerX = 3.5f, GelenkZ = 17.6f, GelenkY = 36.9f, AuslegerLaenge = 42.2f;
    public const float SpitzeY = 61.8f, SpitzeZ = 14.0f, SpitzeX = 1.6f, Hinten = -32.2f;
    public static readonly float[] Abspannung = { 18.2f, 38.0f };
    private const float SockelU = 3.5f, SockelO = 5.1f, PortalU = 14.6f, PortalO = 16.6f, Kopf = 39.4f;
    private static readonly Color Lack = Farben.KranRot, Gelaender = Farben.Gelb, Haus = Farben.KranGrau, Dunkel = Farben.Rahmen;

    public static Werkstueck Gestell(int stufe)
    {
        var w = new Werkstueck { Farbe = Lack, Schmutz = 0.35f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        // ---- Fahrwerke
        var ecke = Fahrwerk(stufe);
        foreach (int sx in new[] { -1, 1 })
            foreach (int sz in new[] { -1, 1 })
                w.Setze(ecke, new Transform3D(Basis.FromScale(new Vector3(sx, 1, sz)), new Vector3(sx * HalbRad, 0, sz * HalbSpur)));
        foreach (int sz in new[] { -1, 1 })
        {
            // Sockelträger mit Warnstreifen an den Enden
            w.Quader(-HalbRad - 1.6f, HalbRad + 1.6f, SockelU, SockelO, sz * HalbSpur - 0.65f, sz * HalbSpur + 0.65f, 0.04f);
            using (w.Aus(Farben.Gelb, Stoff.Warnstreifen, 0.4f))
                foreach (int sx in new[] { -1, 1 }) w.Quader(sx * (HalbRad + 1.0f), sx * (HalbRad + 1.64f), SockelU + 0.02f, SockelO - 0.02f, sz * HalbSpur - 0.665f, sz * HalbSpur + 0.665f, 0.02f);
            if (mittel) for (float x = -7; x <= 7; x += 2.8f) foreach (int s in new[] { -1, 1 }) w.Quader(new Vector3(x, (SockelU + SockelO) / 2, sz * HalbSpur + s * 0.655f), new Vector3(0.03f, SockelO - SockelU, 0.05f), 0);
        }
        // ---- Beine, oben schlanker, mit Stoßlaschen
        foreach (int sx in new[] { -1, 1 })
            foreach (int sz in new[] { -1, 1 })
            {
                w.Traeger(new(sx * HalbRad, SockelO - 0.02f, sz * HalbSpur), new(sx * HalbRad, PortalO, sz * HalbSpur), 1.5f, 1.9f, 0.05f, Vector3.Back);
                w.Traeger(new(sx * HalbRad, PortalO - 0.02f, sz * HalbSpur), new(sx * HalbRad, Kopf, sz * HalbSpur), 1.5f, 1.9f, 0.05f, Vector3.Back, 1.3f, 1.5f);
                if (!mittel) continue;
                foreach (float y in new[] { 10f, 22.4f, 30f })
                {
                    float t = Mathf.Clamp((y - PortalO) / (Kopf - PortalO), 0, 1), bx = Mathf.Lerp(1.5f, 1.3f, t), bz = Mathf.Lerp(1.9f, 1.5f, t);
                    w.Quader(new Vector3(sx * HalbRad, y, sz * HalbSpur), new Vector3(bx + 0.05f, 0.10f, bz + 0.05f), 0.01f);
                    if (nah) using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.3f))
                        for (int i = 0; i < 7; i++) foreach (int s in new[] { -1, 1 }) w.Quader(new Vector3(sx * HalbRad + (i - 3) * 0.19f, y, sz * HalbSpur + s * (bz / 2 + 0.03f)), new Vector3(0.035f, 0.06f, 0.03f), 0);
                }
            }
        // ---- Portalträger quer zum Kai, Riegel an der Landseite, Diagonalen
        foreach (int sx in new[] { -1, 1 })
        {
            w.Quader(sx * HalbRad - 0.55f, sx * HalbRad + 0.55f, PortalU, PortalO, -HalbSpur + 0.9f, HalbSpur - 0.9f, 0.04f);
            w.Rohr(new(sx * HalbRad, PortalO + 0.2f, -HalbSpur + 1.1f), new(sx * HalbRad, Kopf - 3.4f, HalbSpur - 0.8f), 0.40f, mittel ? 20 : 8);
            if (mittel)
                foreach (int sz in new[] { -1, 1 })
                    w.Prisma(new Vector2[] { new(0, 0), new(1.6f * sz, 0), new(0, sz < 0 ? 0.01f : -1.6f), new(-0.01f * sz, -0.4f) }, sx * HalbRad - 0.03f, sx * HalbRad + 0.03f, 0);
        }
        w.Quader(-HalbRad + 0.7f, HalbRad - 0.7f, PortalU, PortalO, -HalbSpur - 0.5f, -HalbSpur + 0.5f, 0.04f);
        foreach (int sz in new[] { -1, 1 })
        {
            w.Quader(-HalbRad + 0.6f, HalbRad - 0.6f, 37.15f, Kopf, sz * HalbSpur - 0.65f, sz * HalbSpur + 0.65f, 0.04f);
            if (mittel) foreach (int sx in new[] { -1, 1 }) w.Traeger(new(sx * (HalbRad - 0.4f), 34.4f, sz * HalbSpur), new(sx * (TraegerX + 1.6f), 37.3f, sz * HalbSpur), 0.5f, 0.5f, 0.03f);
        }
        // ---- Brückenträger: zwei Kästen, dazwischen läuft die Katze
        foreach (int sx in new[] { -1, 1 })
        {
            Kasten(w, sx * TraegerX, Traegermitte, Hinten, GelenkZ - 0.35f, stufe);
            foreach (int sz in new[] { -1, 1 }) w.Quader(sx * TraegerX - 0.62f, sx * TraegerX + 0.62f, 37.0f, 37.3f, sz * HalbSpur - 0.9f, sz * HalbSpur + 0.9f, 0.02f);
            // Gelenk
            foreach (float d in new[] { -0.45f, 0.45f }) w.Quader(sx * TraegerX + d - 0.06f, sx * TraegerX + d + 0.06f, GelenkY - 0.7f, GelenkY + 0.45f, GelenkZ - 0.6f, GelenkZ + 0.35f, 0.02f);
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) w.Rohr(new(sx * TraegerX - 0.72f, GelenkY, GelenkZ), new(sx * TraegerX + 0.72f, GelenkY, GelenkZ), 0.20f, 16);
        }
        w.Quader(-TraegerX, TraegerX, 35.1f, 36.6f, Hinten - 0.05f, Hinten + 0.75f, 0.03f);
        foreach (float z in new[] { -24f, -8f, 4f }) w.Quader(-TraegerX, TraegerX, 36.85f, 37.25f, z - 0.25f, z + 0.25f, 0.02f);
        // ---- Turm: vorn zwei Beine, nach hinten zwei Streben
        foreach (int sx in new[] { -1, 1 })
        {
            Vector3 spitze = new(sx * SpitzeX, SpitzeY, SpitzeZ), mitte = new Vector3(sx * (HalbRad - 0.1f), Kopf, HalbSpur).Lerp(spitze, 0.5f);
            w.Traeger(new(sx * (HalbRad - 0.1f), Kopf - 0.1f, HalbSpur), spitze, 0.95f, 0.95f, 0.04f, Vector3.Back, 0.75f, 0.75f);
            w.Rohr(new(sx * (HalbRad - 0.3f), Kopf - 0.1f, -HalbSpur), spitze + new Vector3(0, -0.6f, -0.5f), 0.36f, mittel ? 18 : 8);
            if (sx > 0) w.Quader(-mitte.X, mitte.X, mitte.Y - 0.35f, mitte.Y + 0.35f, mitte.Z - 0.3f, mitte.Z + 0.3f, 0.03f);
            // hintere Abspannung zum Trägerende
            foreach (float d in new[] { -0.16f, 0.16f }) w.Traeger(spitze + new Vector3(d, 0, -0.6f), new Vector3(sx * TraegerX + d, 37.2f, -27.5f), 0.05f, 0.34f, 0);
            if (mittel) w.Quader(new Vector3(sx * TraegerX, 37.3f, -27.5f), new Vector3(0.24f, 0.8f, 0.9f), 0.03f);
        }
        w.Quader(-SpitzeX - 0.55f, SpitzeX + 0.55f, SpitzeY - 0.55f, SpitzeY + 0.55f, SpitzeZ - 0.7f, SpitzeZ + 0.7f, 0.05f);
        // Mast mit Hindernisfeuer, Seilscheiben
        w.Rohr(new(0, SpitzeY + 0.5f, SpitzeZ), new(0, SpitzeY + 4.2f, SpitzeZ), 0.06f, 8);
        using (w.Aus(Farben.LichtRot, Stoff.Leuchte, 0, 0.55f)) { w.Rohr(new(0, SpitzeY + 4.2f, SpitzeZ), new(0, SpitzeY + 4.5f, SpitzeZ), 0.12f, 10); foreach (int s in new[] { -1, 1 }) w.Rohr(new(s * 2.0f, SpitzeY + 0.6f, SpitzeZ), new(s * 2.0f, SpitzeY + 0.9f, SpitzeZ), 0.12f, 10); }
        if (mittel) using (w.Aus(Dunkel, Stoff.Lack, 0.4f)) foreach (float x in new[] { -1.0f, -0.6f, 0.6f, 1.0f }) w.Rohr(new(x - 0.05f, SpitzeY + 0.75f, SpitzeZ + 0.3f), new(x + 0.05f, SpitzeY + 0.75f, SpitzeZ + 0.3f), 0.55f, 20);
        Maschinenhaus(w, stufe);
        if (mittel)
        {
            Laufstege(w, nah);
            Treppenhaus(w, nah);
            Aufzug(w, nah);
            Kabeltrommel(w, nah);
        }
        // ---- Schaltschrankhaus auf dem Portalriegel
        using (w.Aus(Haus, Stoff.Lack, 0.35f)) w.Quader(1.0f, 6.0f, PortalO + 0.05f, PortalO + 2.7f, -HalbSpur - 1.25f, -HalbSpur + 1.25f, 0.04f);
        if (mittel)
        {
            using (w.Aus(Farben.StahlDunkel, Stoff.Matt)) { w.Quader(1.5f, 2.4f, PortalO + 0.15f, PortalO + 2.2f, -HalbSpur + 1.24f, -HalbSpur + 1.275f, 0.01f); foreach (float x in new[] { 3.4f, 4.8f }) w.Quader(x, x + 0.8f, PortalO + 1.3f, PortalO + 2.1f, -HalbSpur + 1.24f, -HalbSpur + 1.28f, 0.01f); }
            w.Rost(new(-HalbRad + 0.8f, PortalO + 0.04f, -HalbSpur - 1.7f), new(HalbRad - 0.8f, PortalO + 0.04f, -HalbSpur - 1.7f), 0.9f, Lack);
            using (w.Aus(Gelaender, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(-HalbRad + 0.8f, PortalO + 0.04f, -HalbSpur - 2.13f), new(HalbRad - 0.8f, PortalO + 0.04f, -HalbSpur - 2.13f) }, seiten: nah ? 6 : 4);
        }
        // ---- Schilder und Scheinwerfer
        var hin = Basis.Identity; var her = new Basis(Vector3.Up, Mathf.Pi);
        using (w.Aus(Farben.Weiss, Stoff.Lack, 0.3f))
            foreach (int sz in new[] { -1, 1 }) w.Quader(-1.1f, 1.1f, SockelU + 0.12f, SockelO - 0.12f, sz * (HalbSpur + 0.655f), sz * (HalbSpur + 0.68f), 0.01f);
        w.Schrift("3", new Transform3D(hin, new Vector3(0, SockelU + 0.80f, HalbSpur + 0.684f)), 1.05f, Farben.Schwarz);
        w.Schrift("3", new Transform3D(her, new Vector3(0, SockelU + 0.80f, -HalbSpur - 0.684f)), 1.05f, Farben.Schwarz);
        if (mittel)
        {
            // Glattes Blech vor den Rippen, sonst verschwinden Buchstaben dahinter
            foreach (int sz in new[] { -1, 1 }) { float m = sz * 4.6f; w.Quader(-m - 2.35f, -m + 2.35f, SockelU + 0.52f, SockelU + 1.08f, sz * (HalbSpur + 0.66f), sz * (HalbSpur + 0.69f), 0.005f); }
            w.Schrift("41 t UNTER SPREADER", new Transform3D(hin, new Vector3(-4.6f, SockelU + 0.80f, HalbSpur + 0.694f)), 0.30f, Farben.Weiss);
            w.Schrift("41 t UNTER SPREADER", new Transform3D(her, new Vector3(4.6f, SockelU + 0.80f, -HalbSpur - 0.694f)), 0.30f, Farben.Weiss);
        }
        foreach (int sx in new[] { -1, 1 })
            foreach (float z in new[] { -9f, 0f, 9f }) w.Scheinwerfer(new Vector3(sx * (HalbRad - 0.65f), PortalU - 0.1f, z), new Vector3(-sx * 0.35f, -1, 0), 0.5f, 0.35f, Farben.LichtKalt, 1);
        foreach (int sx in new[] { -1, 1 }) w.Scheinwerfer(new Vector3(sx * 6.5f, 37.0f, HalbSpur + 0.9f), new Vector3(0, -1, 0.45f), 0.7f, 0.4f, Farben.LichtKalt, 1);
        return w;
    }

    /// <summary>Hohlkasten mit sichtbaren Flanschen, Rippen und Katzschiene.</summary>
    private static void Kasten(Werkstueck w, float x, float y, float z0, float z1, int stufe)
    {
        w.Quader(x - 0.50f, x + 0.50f, y - 1.05f, y + 1.05f, z0, z1, 0.02f);
        if (stufe == 2) return;
        w.Quader(x - 0.60f, x + 0.60f, y + 1.04f, y + 1.09f, z0, z1, 0.006f);
        w.Quader(x - 0.60f, x + 0.60f, y - 1.09f, y - 1.04f, z0, z1, 0.006f);
        int innen = x > 0 ? -1 : 1;
        using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.2f)) w.Quader(x + innen * 0.72f - 0.04f, x + innen * 0.72f + 0.04f, y - 0.86f, y - 0.74f, z0, z1, 0.01f);
        w.Quader(x + innen * 0.50f, x + innen * 0.84f, y - 0.92f, y - 0.86f, z0, z1, 0.006f);
        int n = Mathf.RoundToInt(Mathf.Abs(z1 - z0) / 3.05f);
        for (int i = 0; i <= n; i++)
        {
            float z = Mathf.Lerp(z0 + 0.05f, z1 - 0.05f, (float)i / n);
            w.Quader(new Vector3(x - innen * 0.545f, y, z), new Vector3(0.09f, 2.08f, i % 4 == 0 ? 0.06f : 0.02f), 0);
            if (stufe == 0) w.Quader(new Vector3(x + innen * 0.66f, y - 1.0f, z), new Vector3(0.32f, 0.16f, 0.02f), 0);
        }
    }

    private static Werkstueck Fahrwerk(int stufe)
    {
        // Eine Ecke: acht Räder unter zwei Stufen von Ausgleichsträgern. +x zeigt nach außen, +z nach außen.
        var w = new Werkstueck { Farbe = Lack, Schmutz = 0.6f };
        bool nah = stufe == 0;
        w.Quader(-1.15f, 1.15f, 2.95f, SockelU + 0.05f, -0.42f, 0.42f, 0.03f);
        w.Prisma(new Vector2[] { new(-2.35f, 2.15f), new(2.35f, 2.15f), new(2.35f, 2.55f), new(0.75f, 3.05f), new(-0.75f, 3.05f), new(-2.35f, 2.55f) }, -0.33f, 0.33f, 0.03f);
        foreach (int s in new[] { -1, 1 })
        {
            float x = s * 1.95f;
            w.Prisma(new Vector2[] { new(x - 1.35f, 1.12f), new(x + 1.35f, 1.12f), new(x + 1.35f, 1.45f), new(x + 0.5f, 1.95f), new(x - 0.5f, 1.95f), new(x - 1.35f, 1.45f) }, -0.28f, 0.28f, 0.025f);
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f)) w.Rohr(new(x, 2.05f, -0.42f), new(x, 2.05f, 0.42f), 0.13f, 14);
            w.Quader(new Vector3(x, 2.05f, 0), new Vector3(0.44f, 0.5f, 0.74f), 0.03f);
            foreach (int t in new[] { -1, 1 })
            {
                float m = x + t * 0.975f;
                using (w.Aus(Dunkel, Stoff.Lack, 0.7f))
                {
                    foreach (int z in new[] { -1, 1 }) w.Quader(m - 0.90f, m + 0.90f, 0.22f, 0.86f, z * 0.17f, z * 0.24f, 0.02f);
                    w.Quader(m - 0.88f, m + 0.88f, 0.80f, 0.90f, -0.24f, 0.24f, 0.01f);
                    w.Quader(new Vector3(m, 1.0f, 0), new Vector3(0.36f, 0.34f, 0.62f), 0.02f);
                }
                if (stufe == 2) continue;
                foreach (int r in new[] { -1, 1 })
                {
                    float rx = m + r * 0.47f;
                    using (w.Aus(new Color(0.42f, 0.42f, 0.42f), Stoff.Stahl, 0.3f)) { w.Rohr(new(rx, 0.39f, -0.075f), new(rx, 0.39f, 0.075f), 0.37f, 24, fase: 0.02f); foreach (int z in new[] { -1, 1 }) w.Rohr(new(rx, 0.39f, z * 0.075f), new(rx, 0.39f, z * 0.10f), 0.42f, 24); }
                    using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f)) foreach (int z in new[] { -1, 1 }) { w.Rohr(new(rx, 0.39f, z * 0.23f), new(rx, 0.39f, z * 0.30f), 0.13f, 14, fase: 0.015f); if (nah) w.Schraubenkranz(new Vector3(rx, 0.39f, z * 0.30f), Vector3.Back * z, 0.09f, 6, 0.014f); }
                }
                // Fahrmotor außen
                using (w.Aus(new Color(0.20f, 0.33f, 0.45f), Stoff.Lack, 0.6f))
                {
                    w.Quader(new Vector3(m + 0.47f, 0.62f, 0.42f), new Vector3(0.34f, 0.46f, 0.26f), 0.03f);
                    w.Rohr(new(m + 0.47f, 0.70f, 0.55f), new(m + 0.47f, 0.70f, 1.02f), 0.15f, 16, fase: 0.02f);
                }
                if (nah) using (w.Aus(Dunkel, Stoff.Matt)) for (int i = 0; i < 6; i++) w.Rohr(new(m + 0.47f, 0.70f, 0.62f + i * 0.055f), new(m + 0.47f, 0.70f, 0.635f + i * 0.055f), 0.165f, 16);
            }
        }
        // Puffer, Räumer, Hupe und Warnlicht
        using (w.Aus(Farben.Gelb, Stoff.Lack, 0.5f)) w.Quader(3.80f, 3.95f, 0.10f, 1.10f, -0.30f, 0.30f, 0.02f);
        using (w.Aus(Farben.Schwarz, Stoff.Gummi, 0.4f)) w.Rohr(new(3.94f, 0.75f, 0), new(4.35f, 0.75f, 0), 0.16f, 16, fase: 0.04f);
        if (stufe < 2) using (w.Aus(Farben.LichtGelb, Stoff.Leuchte, 0, 0)) w.Rohr(new(3.87f, 1.10f, 0), new(3.87f, 1.27f, 0), 0.07f, 12);
        return w;
    }

    private static void Maschinenhaus(Werkstueck w, int stufe)
    {
        const float x = 4.3f, u = 37.45f, o = 42.4f, z0 = -31.4f, z1 = -17.8f;
        bool nah = stufe == 0, mittel = stufe <= 1;
        using (w.Aus(Haus, Stoff.Lack, 0.30f))
        {
            w.Quader(-x, x, u, o, z0, z1, 0.03f);
            w.Quader(-x - 0.12f, x + 0.12f, o - 0.02f, o + 0.16f, z0 - 0.12f, z1 + 0.12f, 0.03f);
            if (nah)
            {
                // Trapezblech
                for (float z = z0 + 0.2f; z < z1 - 0.1f; z += 0.32f) foreach (int s in new[] { -1, 1 }) w.Quader(new Vector3(s * (x + 0.018f), (u + o) / 2, z), new Vector3(0.036f, o - u - 0.1f, 0.13f), 0.012f);
                for (float q = -x + 0.2f; q < x - 0.1f; q += 0.32f) foreach (float z in new[] { z0 - 0.018f, z1 + 0.018f }) w.Quader(new Vector3(q, (u + o) / 2, z), new Vector3(0.13f, o - u - 0.1f, 0.036f), 0.012f);
            }
        }
        using (w.Aus(Lack, Stoff.Lack, 0.3f)) w.Quader(-x - 0.045f, x + 0.045f, u + 0.02f, u + 0.75f, z0 - 0.045f, z1 + 0.045f, 0.01f);
        if (!mittel) return;
        using (w.Aus(Farben.StahlDunkel, Stoff.Matt, 0.3f))
            foreach (int s in new[] { -1, 1 })
            {
                foreach (float z in new[] { -29.5f, -20.6f }) { w.Quader(s * (x + 0.02f), s * (x + 0.07f), o - 1.9f, o - 0.6f, z - 0.8f, z + 0.8f, 0.01f); }
                w.Quader(s * (x + 0.02f), s * (x + 0.07f), u + 0.1f, u + 2.2f, -18.95f, -18.05f, 0.01f);
            }
        if (nah) using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.4f)) foreach (int s in new[] { -1, 1 }) foreach (float z in new[] { -29.5f, -20.6f }) for (int i = 0; i < 9; i++) w.Quader(new Vector3(s * (x + 0.08f), o - 1.82f + i * 0.14f, z), new Vector3(0.05f, 0.03f, 1.55f), 0);
        foreach (int s in new[] { -1, 1 })
        {
            var b = new Basis(Vector3.Up, s * Mathf.Pi / 2);
            using (w.Aus(Haus, Stoff.Lack, 0.25f)) w.Quader(s * (x + 0.02f), s * (x + 0.055f), u + 2.05f, o - 0.55f, -28.0f, -22.0f, 0.005f);
            w.Schrift("OSTKAI", new Transform3D(b, new Vector3(s * (x + 0.06f), u + 3.22f, -25.0f)), 1.45f, Lack);
        }
        // Wartungskran, Lüfter und Geländer auf dem Dach
        using (w.Aus(Farben.StahlDunkel, Stoff.Lack, 0.4f)) foreach (float z in new[] { -28f, -24.5f, -21f }) { w.Rohr(new(1.8f, o + 0.1f, z), new(1.8f, o + 0.75f, z), 0.45f, 16); w.Rohr(new(1.8f, o + 0.75f, z), new(1.8f, o + 0.95f, z), 0.60f, 16, 0.2f); }
        using (w.Aus(Farben.Gelb, Stoff.Lack, 0.4f)) { w.Rohr(new(-2.8f, o, -30.2f), new(-2.8f, o + 2.6f, -30.2f), 0.14f, 12); w.Traeger(new(-2.8f, o + 2.5f, -30.7f), new(-2.8f, o + 2.5f, -34.2f), 0.18f, 0.28f, 0.01f); }
        using (w.Aus(Gelaender, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(-x, o + 0.16f, z0), new(x, o + 0.16f, z0), new(x, o + 0.16f, z1), new(-x, o + 0.16f, z1), new(-x, o + 0.16f, z0) }, seiten: nah ? 5 : 4, abstand: nah ? 1.5f : 3, fussblech: false);
    }

    private static void Laufstege(Werkstueck w, bool nah)
    {
        const float y = 35.3f;
        foreach (int s in new[] { -1, 1 })
        {
            float x = s * (TraegerX + 1.12f);
            w.Rost(new(x, y, Hinten), new(x, y, GelenkZ - 0.6f), 0.95f, Lack);
            using (w.Aus(Gelaender, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(x + s * 0.46f, y, Hinten), new(x + s * 0.46f, y, GelenkZ - 0.6f) }, seiten: nah ? 5 : 4, abstand: nah ? 1.5f : 3);
            for (float z = Hinten + 1; z < GelenkZ - 1; z += 3.05f) w.Traeger(new(s * (TraegerX + 0.5f), y - 0.5f, z), new(x + s * 0.45f, y - 0.06f, z), 0.05f, 0.09f, 0);
            if (!nah) continue;
            using (w.Aus(Farben.LichtKalt, Stoff.Leuchte, 0, 0.25f)) for (float z = Hinten + 2; z < GelenkZ - 1; z += 6.1f) w.Quader(new Vector3(s * (TraegerX + 0.56f), y + 1.2f, z), new Vector3(0.05f, 0.08f, 0.6f), 0.01f);
        }
        // Umlauf um das Maschinenhaus
        foreach (int s in new[] { -1, 1 })
        {
            float x = s * 4.85f;
            w.Rost(new(x, 37.42f, -32.2f), new(x, 37.42f, -16.6f), 1.0f, Lack);
            using (w.Aus(Gelaender, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(x + s * 0.48f, 37.42f, -32.2f), new(x + s * 0.48f, 37.42f, -16.6f) }, seiten: nah ? 5 : 4, abstand: nah ? 1.5f : 3);
        }
        // Umlauf auf dem Portalträger
        foreach (int s in new[] { -1, 1 })
            using (w.Aus(Gelaender, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(s * (HalbRad + 0.5f), PortalO, -HalbSpur + 1.1f), new(s * (HalbRad + 0.5f), PortalO, HalbSpur - 1.1f) }, seiten: nah ? 5 : 4, abstand: nah ? 1.6f : 3.2f);
    }

    private static void Treppenhaus(Werkstueck w, bool nah)
    {
        // Zickzack außen am landseitigen Bein
        float x = -HalbRad - 1.45f, z = -HalbSpur;
        const float halb = 2.0f, breit = 0.75f, hub = 3.6f;
        float y = SockelO;
        w.Treppe(new(x - 0.45f, 0.05f, z + 3.6f), new(x - 0.45f, SockelO, z - halb + 0.1f), breit, Gelaender);
        int n = Mathf.RoundToInt((37.42f - SockelO) / hub);
        float h = (37.42f - SockelO) / n;
        for (int i = 0; i <= n; i++)
        {
            float s = i % 2 == 0 ? -1 : 1;
            var p = new Vector3(x, y, z + s * (halb + 0.45f));
            using (w.Bei(new Transform3D(Basis.Identity, p)))
            {
                w.Rost(new(-0.85f, 0, 0), new(0.85f, 0, 0), 0.95f, Gelaender);
                using (w.Aus(Gelaender, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(-0.85f, 0, -s * 0.45f), new(-0.85f, 0, s * 0.45f), new(0.85f, 0, s * 0.45f) }, seiten: nah ? 5 : 4, fussblech: nah);
                w.Traeger(new(0.85f, -0.08f, 0), new(1.45f, -0.08f, -s * 1.2f), 0.10f, 0.14f, 0.005f);
            }
            if (i < n)
            {
                float lx = x + (i % 2 == 0 ? -0.43f : 0.43f);
                w.Treppe(new(lx, y, z + s * halb), new(lx, y + h, z - s * halb), breit, Gelaender);
            }
            y += h;
        }
        foreach (float a in new[] { -0.87f, 0.87f }) foreach (int s in new[] { -1, 1 }) w.Rohr(new(x + a, SockelO, z + s * (halb + 0.92f)), new(x + a, 38.4f, z + s * (halb + 0.92f)), 0.05f, nah ? 8 : 5);
        // Verbindung zum Laufsteg
        w.Rost(new(x + 0.4f, 37.42f, z - 2.45f), new(-5.3f, 37.42f, z - 2.45f), 0.95f, Lack);
        using (w.Aus(Gelaender, Stoff.Lack, 0.3f)) foreach (float d in new[] { -0.47f, 0.47f }) w.Gelaender(new Vector3[] { new(x + 0.9f, 37.42f, z - 2.45f + d), new(-5.35f, 37.42f, z - 2.45f + d) }, seiten: nah ? 5 : 4);
    }

    private static void Aufzug(Werkstueck w, bool nah)
    {
        float x = HalbRad + 1.25f, z = -HalbSpur;
        const float b = 0.33f;
        using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.3f))
        {
            foreach (int a in new[] { -1, 1 }) foreach (int c in new[] { -1, 1 }) w.Rohr(new(x + a * b, 0.2f, z + c * b), new(x + a * b, 38.2f, z + c * b), 0.038f, nah ? 6 : 4);
            float teil = nah ? 0.75f : 1.5f;
            int i = 0;
            for (float y = 0.4f; y < 37.6f; y += teil, i++)
            {
                float s = i % 2 == 0 ? -1 : 1;
                foreach (int c in new[] { -1, 1 }) { w.Rohr(new(x + s * b, y, z + c * b), new(x - s * b, y + teil, z + c * b), 0.018f, 4, deckel: false); w.Rohr(new(x + c * b, y, z + s * b), new(x + c * b, y + teil, z - s * b), 0.018f, 4, deckel: false); }
            }
            foreach (float y in new[] { 8f, 15.6f, 24f, 32f }) w.Quader(x - 0.75f, x, y - 0.06f, y + 0.06f, z - 0.06f, z + 0.06f, 0);
        }
        // Kabine unten geparkt
        using (w.Aus(Farben.Gelb, Stoff.Lack, 0.4f)) { w.Quader(x + 0.42f, x + 1.72f, 0.45f, 2.75f, z - 0.75f, z + 0.75f, 0.03f); w.Quader(x + 0.38f, x + 1.76f, 2.75f, 2.85f, z - 0.8f, z + 0.8f, 0.02f); }
        using (w.Aus(Farben.StahlDunkel, Stoff.Matt)) { foreach (int s in new[] { -1, 1 }) w.Quader(x + 0.62f, x + 1.52f, 1.3f, 2.45f, z + s * 0.745f, z + s * 0.765f, 0.005f); w.Quader(x + 1.71f, x + 1.735f, 1.3f, 2.45f, z - 0.5f, z + 0.5f, 0.005f); }
    }

    private static void Kabeltrommel(Werkstueck w, bool nah)
    {
        // Stromkabel: Trommel am wasserseitigen Sockel, Kabel läuft in den Kanal an der Kaikante
        const float r = 2.35f, y = 7.6f, x = 3.2f;
        float z = -1.72f + (-Mass.SchieneWasser + HalbSpur);
        using (w.Aus(Farben.StahlDunkel, Stoff.Lack, 0.4f))
        {
            foreach (float d in new[] { -0.09f, 0.09f })
            {
                w.Leitung(Enumerable.Range(0, 49).Select(i => new Vector3(x + Mathf.Cos(i * Mathf.Tau / 48) * r, y + Mathf.Sin(i * Mathf.Tau / 48) * r, z + d)).ToList(), 0.045f, 6);
                w.Leitung(Enumerable.Range(0, 33).Select(i => new Vector3(x + Mathf.Cos(i * Mathf.Tau / 32) * 1.05f, y + Mathf.Sin(i * Mathf.Tau / 32) * 1.05f, z + d)).ToList(), 0.035f, 5);
                for (int i = 0; i < 16; i++) { float a = Mathf.Tau * i / 16; w.Rohr(new(x, y, z + d), new(x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r, z + d), 0.025f, nah ? 6 : 4, deckel: false); }
            }
            w.Rohr(new(x, y, HalbSpur + 0.5f), new(x, y, z + 0.25f), 0.24f, 16);
            w.Quader(x - 0.45f, x + 0.45f, y - 0.5f, y + 0.5f, HalbSpur + 0.35f, HalbSpur + 1.2f, 0.04f);
            w.Traeger(new(x, SockelO, HalbSpur + 0.3f), new(x, y + 0.3f, HalbSpur + 0.75f), 0.5f, 0.35f, 0.03f);
        }
        using (w.Aus(Farben.Schwarz, Stoff.Gummi, 0.2f))
        {
            w.Drehteil2(new Vector3(x, y, z), 1.08f, 1.75f, 0.065f, nah ? 48 : 20);
            w.Rohr(new(x + 1.72f, y, z), new(x + 1.72f, 0.0f, z), 0.028f, 6);
        }
        using (w.Aus(Farben.Gelb, Stoff.Lack, 0.5f)) { w.Quader(x + 1.42f, x + 2.02f, 1.35f, 1.55f, z - 0.16f, z + 0.16f, 0.02f); w.Traeger(new(x + 1.72f, 1.45f, z - 0.1f), new(x + 1.72f, SockelU + 0.2f, HalbSpur + 0.5f), 0.12f, 0.12f, 0.01f); }
    }

    /// <summary>Der klappbare Teil. Ursprung im Gelenk, liegt waagrecht nach +z.</summary>
    public static Werkstueck Ausleger(int stufe)
    {
        var w = new Werkstueck { Farbe = Lack, Schmutz = 0.3f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        float y = Traegermitte - GelenkY;
        foreach (int s in new[] { -1, 1 })
        {
            Kasten(w, s * TraegerX, y, 0.30f, AuslegerLaenge, stufe);
            foreach (float d in new[] { -0.28f, 0.28f }) w.Quader(s * TraegerX + d - 0.06f, s * TraegerX + d + 0.06f, -0.45f, 0.35f, -0.3f, 0.5f, 0.02f);
            foreach (float z in Abspannung) w.Quader(s * TraegerX - 0.12f, s * TraegerX + 0.12f, y + 1.05f, y + 1.75f, z - 0.45f, z + 0.45f, 0.03f);
            if (!mittel) continue;
            float gx = s * (TraegerX + 1.12f), gy = y - 0.7f;
            w.Rost(new(gx, gy, 0.9f), new(gx, gy, AuslegerLaenge), 0.95f, Lack);
            using (w.Aus(Gelaender, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(gx + s * 0.46f, gy, 0.9f), new(gx + s * 0.46f, gy, AuslegerLaenge) }, seiten: nah ? 5 : 4, abstand: nah ? 1.5f : 3);
            for (float z = 1.5f; z < AuslegerLaenge; z += 3.05f) w.Traeger(new(s * (TraegerX + 0.5f), gy - 0.5f, z), new(gx + s * 0.45f, gy - 0.06f, z), 0.05f, 0.09f, 0);
            if (nah) using (w.Aus(Farben.LichtKalt, Stoff.Leuchte, 0, 0.25f)) for (float z = 3f; z < AuslegerLaenge - 1; z += 6.1f) w.Quader(new Vector3(s * (TraegerX + 0.56f), gy + 1.2f, z), new Vector3(0.05f, 0.08f, 0.6f), 0.01f);
        }
        // Querverbindungen: Endträger und Bügel über der Katze
        w.Quader(-TraegerX, TraegerX, y - 0.75f, y + 0.95f, AuslegerLaenge - 0.8f, AuslegerLaenge, 0.03f);
        foreach (float z in new[] { 9f, 18.2f, 28f, 38f }) w.Quader(-TraegerX, TraegerX, y + 0.95f, y + 1.35f, z - 0.22f, z + 0.22f, 0.02f);
        if (mittel)
            for (int i = 0; i < 4; i++) { float a = 0.8f + i * 9.6f; w.Rohr(new(-TraegerX + 0.4f, y + 1.15f, a), new(TraegerX - 0.4f, y + 1.15f, a + 8.4f), 0.07f, 8); }
        w.Rost(new(-TraegerX - 1.5f, y - 0.7f, AuslegerLaenge + 0.5f), new(TraegerX + 1.5f, y - 0.7f, AuslegerLaenge + 0.5f), 1.0f, Lack);
        if (mittel) using (w.Aus(Gelaender, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(-TraegerX - 1.58f, y - 0.7f, AuslegerLaenge), new(-TraegerX - 1.58f, y - 0.7f, AuslegerLaenge + 1), new(TraegerX + 1.58f, y - 0.7f, AuslegerLaenge + 1), new(TraegerX + 1.58f, y - 0.7f, AuslegerLaenge) }, seiten: nah ? 5 : 4);
        using (w.Aus(Farben.LichtRot, Stoff.Leuchte, 0, 0.55f)) foreach (int s in new[] { -1, 1 }) w.Rohr(new(s * TraegerX, y + 1.09f, AuslegerLaenge - 0.3f), new(s * TraegerX, y + 1.4f, AuslegerLaenge - 0.3f), 0.12f, 10);
        foreach (int s in new[] { -1, 1 }) foreach (float z in new[] { 10f, 22f, 34f }) w.Scheinwerfer(new Vector3(s * (TraegerX + 0.8f), y - 1.2f, z), new Vector3(-s * 0.15f, -1, 0), 0.6f, 0.4f, Farben.LichtKalt, 1);
        return w;
    }

    /// <summary>Ein Glied der Abspannung, 1 m lang entlang z. Wird beim Klappen gestreckt.</summary>
    public static Werkstueck Glied()
    {
        var w = new Werkstueck { Farbe = Lack, Schmutz = 0.3f };
        foreach (float d in new[] { -0.15f, 0.15f }) w.Quader(d - 0.025f, d + 0.025f, -0.17f, 0.17f, 0, 1, 0);
        return w;
    }

    /// <summary>Laufkatze mit Fahrerkabine. Ursprung auf Höhe der Katzschiene in der Mitte.</summary>
    public static Werkstueck Katze(int stufe)
    {
        var w = new Werkstueck { Farbe = Farben.Gelb, Schmutz = 0.4f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        const float gx = TraegerX - 0.72f;
        foreach (int s in new[] { -1, 1 })
        {
            w.Quader(s * (gx - 0.35f) - 0.2f, s * (gx - 0.35f) + 0.2f, -0.25f, 0.45f, -3.1f, 3.1f, 0.03f);
            w.Quader(-gx + 0.4f, gx - 0.4f, -0.15f, 0.40f, s * 2.0f - 0.22f, s * 2.0f + 0.22f, 0.03f);
            w.Quader(-gx + 0.4f, gx - 0.4f, -0.05f, 0.30f, s * 0.75f - 0.12f, s * 0.75f + 0.12f, 0.02f);
            if (!mittel) continue;
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) foreach (float z in new[] { -2.7f, -1.9f, 1.9f, 2.7f }) w.Rohr(new(s * gx - 0.05f, 0.30f, z), new(s * gx + 0.05f, 0.30f, z), 0.30f, 20, fase: 0.015f);
            using (w.Aus(Dunkel, Stoff.Lack, 0.4f)) foreach (float x in new[] { -1.35f, -1.15f, 1.15f, 1.35f }) w.Rohr(new(x - 0.04f, 0.25f, s * 1.25f), new(x + 0.04f, 0.25f, s * 1.25f), 0.42f, 20, fase: 0.02f);
        }
        if (mittel) w.Rost(new(0, 0.46f, -3.0f), new(0, 0.46f, 3.0f), 1.5f, Farben.Gelb);
        // Kabine hängt landseitig darunter, Blick nach unten durch schräge Scheiben
        const float kx = 1.25f, z0 = -6.0f, z1 = -3.5f, ky = -3.55f, kb = 1.0f;
        foreach (int s in new[] { -1, 1 }) foreach (float z in new[] { z0 + 0.3f, z1 - 0.3f }) w.Quader(kx + s * 0.8f - 0.05f, kx + s * 0.8f + 0.05f, ky + 2.4f, 0.1f, z - 0.05f, z + 0.05f, 0.01f);
        w.Quader(kx - 1.0f, kx + 1.0f, 0.0f, 0.2f, z0, -2.0f, 0.02f);
        using (w.Aus(Haus, Stoff.Lack, 0.3f))
        {
            w.Quader(kx - kb, kx + kb, ky + 2.32f, ky + 2.45f, z0, z1 + 0.05f, 0.03f);
            w.Quader(kx - kb, kx + kb, ky, ky + 2.35f, z0, z0 + 0.7f, 0.03f);
            w.Quader(kx - kb, kx + kb, ky, ky + 0.12f, z0 + 0.6f, z1 - 0.9f, 0.02f);
            foreach (int s in new[] { -1, 1 })
            {
                w.Traeger(new(kx + s * (kb - 0.04f), ky + 0.06f, z1 - 0.92f), new(kx + s * (kb - 0.04f), ky + 0.95f, z1 - 0.05f), 0.08f, 0.08f, 0.01f);
                w.Quader(kx + s * (kb - 0.04f) - 0.04f, kx + s * (kb - 0.04f) + 0.04f, ky + 0.92f, ky + 2.35f, z1 - 0.09f, z1 - 0.01f, 0.01f);
                w.Quader(kx + s * (kb - 0.04f) - 0.04f, kx + s * (kb - 0.04f) + 0.04f, ky + 0.88f, ky + 0.96f, z0 + 0.6f, z1 - 0.05f, 0.01f);
            }
            w.Quader(kx - kb, kx + kb, ky + 0.90f, ky + 0.96f, z1 - 0.08f, z1 - 0.02f, 0.01f);
        }
        using (w.Aus(new Color(0.40f, 0.50f, 0.52f), Stoff.Matt, 0, 1, stufe == 2 ? Blatt.Fest : Blatt.Glas))
        {
            var mitte = new Vector3(kx, ky + 1.3f, (z0 + z1) / 2);
            w.Platte(new(kx - kb, ky + 0.95f, z1 - 0.03f), new(kx + kb, ky + 0.95f, z1 - 0.03f), new(kx + kb, ky + 2.33f, z1 - 0.03f), new(kx - kb, ky + 2.33f, z1 - 0.03f), mitte);
            w.Platte(new(kx - kb, ky + 0.06f, z1 - 0.90f), new(kx + kb, ky + 0.06f, z1 - 0.90f), new(kx + kb, ky + 0.93f, z1 - 0.04f), new(kx - kb, ky + 0.93f, z1 - 0.04f), mitte);
            foreach (int s in new[] { -1, 1 })
            {
                float x = kx + s * (kb - 0.02f);
                w.Platte(new(x, ky + 0.95f, z0 + 0.7f), new(x, ky + 0.95f, z1 - 0.05f), new(x, ky + 2.33f, z1 - 0.05f), new(x, ky + 2.33f, z0 + 0.7f), mitte);
                w.Platte(new(x, ky + 0.10f, z0 + 0.7f), new(x, ky + 0.10f, z1 - 0.90f), new(x, ky + 0.90f, z1 - 0.08f), new(x, ky + 0.90f, z0 + 0.7f), mitte);
            }
        }
        if (mittel)
        {
            using (w.Aus(new Color(0.13f, 0.135f, 0.145f), Stoff.Matt, 0.1f))
            {
                w.Quader(new Vector3(kx, ky + 0.62f, z1 - 1.05f), new Vector3(0.55f, 0.14f, 0.52f), 0.04f);
                w.Quader(new Vector3(kx, ky + 1.05f, z1 - 1.32f), new Vector3(0.50f, 0.8f, 0.12f), 0.04f);
                w.Quader(new Vector3(kx, ky + 0.3f, z1 - 1.1f), new Vector3(0.3f, 0.5f, 0.3f), 0.02f);
                foreach (int s in new[] { -1, 1 }) w.Quader(new Vector3(kx + s * 0.46f, ky + 0.80f, z1 - 0.92f), new Vector3(0.24f, 0.16f, 0.6f), 0.03f);
            }
            w.Rost(new(kx - kb - 0.45f, ky + 0.05f, z0), new(kx - kb - 0.45f, ky + 0.05f, z1 - 0.9f), 0.85f, Farben.Gelb);
            using (w.Aus(Gelaender, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(kx - kb - 0.05f, ky + 0.05f, z0), new(kx - kb - 0.86f, ky + 0.05f, z0), new(kx - kb - 0.86f, ky + 0.05f, z1 - 0.9f) }, seiten: 5);
            w.Leiter(new Vector3(kx - kb - 0.45f, ky + 0.05f, z0 + 0.05f), 3.5f, Vector3.Forward);
        }
        foreach (int s in new[] { -1, 1 }) w.Scheinwerfer(new Vector3(s * 1.9f, -0.35f, 1.9f), new Vector3(0, -1, 0), 0.45f, 0.35f, Farben.LichtKalt, 1);
        return w;
    }

    /// <summary>Greifrahmen für 40 Fuß mit Seilflasche. Ursprung unten an den Drehzapfen.</summary>
    public static Werkstueck Spreader(int stufe)
    {
        var w = new Werkstueck { Farbe = Farben.Gelb, Schmutz = 0.55f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        w.Quader(-2.4f, 2.4f, 0.12f, 0.62f, -0.80f, -0.40f, 0.02f);
        w.Quader(-2.4f, 2.4f, 0.12f, 0.62f, 0.40f, 0.80f, 0.02f);
        foreach (float x in new[] { -2.2f, -0.8f, 0.8f, 2.2f }) w.Quader(x - 0.12f, x + 0.12f, 0.16f, 0.58f, -0.45f, 0.45f, 0.01f);
        foreach (int s in new[] { -1, 1 })
        {
            foreach (float z in new[] { -0.6f, 0.6f }) w.Quader(s * 2.0f, s * 5.95f, 0.20f, 0.52f, z - 0.14f, z + 0.14f, 0.015f);
            w.Quader(s * 5.80f, s * 6.10f, 0.02f, 0.40f, -1.22f, 1.22f, 0.02f);
            using (w.Aus(Farben.Gelb, Stoff.Warnstreifen, 0.4f)) w.Quader(s * 6.09f, s * 6.11f, 0.05f, 0.37f, -1.18f, 1.18f, 0.003f);
            if (!mittel) continue;
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.3f)) foreach (int z in new[] { -1, 1 }) w.Rohr(new(s * 5.99f, -0.10f, z * 1.13f), new(s * 5.99f, 0.05f, z * 1.13f), 0.04f, 8);
            // Klappen an den Ecken weisen den Rahmen ein, hier nach unten
            foreach (int z in new[] { -1, 1 })
            {
                w.Traeger(new(s * 5.6f, 0.22f, z * 1.26f), new(s * 5.6f, -0.42f, z * 1.31f), 0.34f, 0.035f, 0.006f, Vector3.Back * z);
                w.Traeger(new(s * 6.14f, 0.22f, z * 0.80f), new(s * 6.19f, -0.42f, z * 0.80f), 0.34f, 0.035f, 0.006f, Vector3.Right * s);
                using (w.Aus(Dunkel, Stoff.Lack, 0.4f)) w.Rohr(new(s * 5.4f, 0.26f, z * 1.24f), new(s * 5.8f, 0.26f, z * 1.24f), 0.08f, 10);
            }
        }
        if (mittel)
        {
            using (w.Aus(Dunkel, Stoff.Matt, 0.3f)) { w.Quader(-1.6f, -0.95f, 0.62f, 0.98f, -0.35f, 0.35f, 0.03f); w.Quader(0.95f, 1.6f, 0.62f, 0.90f, -0.35f, 0.35f, 0.03f); }
            if (nah) using (w.Aus(Farben.Schwarz, Stoff.Matt)) foreach (float z in new[] { -0.36f, 0.36f }) w.Leitung(Enumerable.Range(0, 20).Select(i => new Vector3(-3.5f + i * 0.37f, 0.66f + 0.04f * Mathf.Sin(i * 1.3f), z)).ToList(), 0.018f, 5);
        }
        // Seilflasche
        using (w.Aus(Lack, Stoff.Lack, 0.4f))
        {
            foreach (int z in new[] { -1, 1 }) w.Quader(-1.55f, 1.55f, 0.95f, 1.35f, z * 0.72f - 0.10f, z * 0.72f + 0.10f, 0.02f);
            foreach (float x in new[] { -1.45f, -0.5f, 0.5f, 1.45f }) w.Quader(x - 0.1f, x + 0.1f, 0.98f, 1.32f, -0.7f, 0.7f, 0.01f);
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) w.Quader(x * 1.45f - 0.09f, x * 1.45f + 0.09f, 0.55f, 1.0f, z * 0.6f - 0.09f, z * 0.6f + 0.09f, 0.01f);
        }
        using (w.Aus(Dunkel, Stoff.Lack, 0.4f)) if (mittel) foreach (float x in new[] { -1.25f, 1.25f }) foreach (float z in new[] { -0.72f, 0.72f }) w.Rohr(new(x - 0.05f, 1.62f, z), new(x + 0.05f, 1.62f, z), 0.36f, 20, fase: 0.02f);
        return w;
    }
}
