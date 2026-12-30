using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static Portsim.Modelle.Kranmass;

namespace Portsim.Modelle;

/// <summary>
/// Was echte Krane aus der Nähe ausmacht: Schilder, Luken, Hebeösen, Schaltschränke, Kabelbahnen, Leitungsgirlanden, Lampenreihen, Podeste, Knotenbleche.
/// Liste und Fundstellen stehen in KRANE.md. Alles hier gibt es nur in der nahen Stufe.
/// </summary>
public static class Kranteile
{
    private static readonly int[] PM = { -1, 1 };
    private static readonly Color Lack = Werkstueck.Wahl(1), Haus = Werkstueck.Wahl(2), Gelb = Farben.Gelb, Grau = new(0.62f, 0.64f, 0.65f), Kabel = new(0.035f, 0.036f, 0.038f);

    /// <summary>Lage, deren +z in der Ebene um den Winkel (Grad um die Hochachse) gedreht nach außen zeigt.</summary>
    public static Transform3D Wand(Vector3 ort, float grad) => new(new Basis(Vector3.Up, Mathf.DegToRad(grad)), ort);

    /// <summary>Schaltschrank mit Türen, Griffen, Lüftung und Warnzeichen. Steht auf y = 0 der Lage, die Tür zeigt nach +z.</summary>
    public static void Schrank(Werkstueck w, Transform3D lage, float b, float h, float t, int tueren = 2, Color? farbe = null)
    {
        using var _ = w.Bei(lage);
        using (w.Aus(farbe ?? Grau, Stoff.Lack, 0.35f, 0.99f))
        {
            w.Quader(-b / 2, b / 2, 0.08f, h, 0, t, 0.012f);
            w.Quader(-b / 2 - 0.03f, b / 2 + 0.03f, h, h + 0.03f, -0.01f, t + 0.06f, 0.005f);
            for (int i = 0; i < tueren; i++) { float x0 = -b / 2 + b * i / tueren + 0.02f, x1 = -b / 2 + b * (i + 1) / tueren - 0.02f; w.Quader(x0, x1, 0.14f, h - 0.05f, t, t + 0.016f, 0.004f); }
        }
        using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.3f))
        {
            w.Quader(-b / 2 + 0.03f, b / 2 - 0.03f, 0, 0.08f, 0.04f, t - 0.04f, 0);
            for (int i = 0; i < tueren; i++)
            {
                float x1 = -b / 2 + b * (i + 1) / tueren - 0.08f, xm = -b / 2 + b * (i + 0.5f) / tueren;
                w.Quader(x1 - 0.012f, x1 + 0.012f, h * 0.50f, h * 0.50f + 0.14f, t + 0.016f, t + 0.045f, 0);
                for (int k = 0; k < 3; k++) w.Quader(xm - b / tueren * 0.22f, xm + b / tueren * 0.22f, 0.24f + k * 0.045f, 0.262f + k * 0.045f, t + 0.016f, t + 0.02f, 0);
            }
        }
        using (w.Aus(Gelb, Stoff.Matt, 0.2f)) w.Prisma(new Vector2[] { new(-b / 2 + 0.10f, h * 0.74f), new(-b / 2 + 0.26f, h * 0.74f), new(-b / 2 + 0.18f, h * 0.74f + 0.14f) }, t + 0.016f, t + 0.020f, 0);
    }

    /// <summary>Ovale Luke mit Rahmen, Deckel, Griff und Schrauben. Zeigt nach +z.</summary>
    public static void Luke(Werkstueck w, Transform3D lage, float breit = 0.30f, float hoch = 0.45f)
    {
        using var _ = w.Bei(lage);
        Vector2[] O(float f) => Enumerable.Range(0, 16).Select(i => new Vector2(Mathf.Cos(Mathf.Tau * i / 16) * breit * f, Mathf.Sin(Mathf.Tau * i / 16) * hoch * f)).ToArray();
        w.Prisma(O(1.16f), 0, 0.03f, 0); w.Prisma(O(1), 0.03f, 0.055f, 0);
        using var __ = w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f);
        w.Quader(new Vector3(0, 0, 0.085f), new Vector3(breit * 0.8f, 0.035f, 0.03f), 0);
        for (int i = 0; i < 10; i++) { float a = Mathf.Tau * i / 10; var p = new Vector3(Mathf.Cos(a) * breit * 1.07f, Mathf.Sin(a) * hoch * 1.07f, 0.03f); w.Rohr(p, p + Vector3.Back * 0.018f, 0.018f, 5); }
    }

    /// <summary>Angeschweißte Hebeöse, steht nach +z ab.</summary>
    public static void Oese(Werkstueck w, Transform3D lage)
    {
        using var _ = w.Bei(lage);
        w.Prisma(new Vector2[] { new(0, -0.13f), new(0.10f, -0.09f), new(0.15f, 0), new(0.10f, 0.09f), new(0, 0.13f) }, -0.014f, 0.014f, 0, new Transform3D(new Basis(Vector3.Up, -Mathf.Pi / 2), Vector3.Zero));
    }

    /// <summary>Kabelbahn von a nach b: Rinne mit Leitungen, „aussen“ zeigt von der Wand weg.</summary>
    public static void Kabelbahn(Werkstueck w, Vector3 a, Vector3 b, Vector3 aussen, float breit = 0.34f, int leitungen = 4)
    {
        var quer = (b - a).Normalized().Cross(aussen).Normalized(); float l = a.DistanceTo(b);
        using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.35f))
        {
            foreach (int s in PM) w.Traeger(a + quer * s * breit / 2 + aussen * 0.09f, b + quer * s * breit / 2 + aussen * 0.09f, 0.09f, 0.018f, 0, quer);
            for (float t = 0.3f; t < l; t += 1.2f) { var p = a.Lerp(b, t / l); w.Traeger(p - quer * breit / 2 + aussen * 0.055f, p + quer * breit / 2 + aussen * 0.055f, 0.05f, 0.02f, 0, aussen); w.Traeger(p, p + aussen * 0.06f, 0.05f, 0.05f, 0); }
        }
        using (w.Aus(Kabel, Stoff.Kunststoff, 0.3f)) for (int i = 0; i < leitungen; i++) { var v = quer * (((i + 0.5f) / leitungen - 0.5f) * breit * 0.82f) + aussen * 0.092f; w.Rohr(a + v, b + v, i % 3 == 0 ? 0.030f : 0.021f, 5, deckel: false); }
    }

    /// <summary>Hängelampe an einem Rohr, wie sie unter den Riegeln hängen.</summary>
    public static void Haengelampe(Werkstueck w, Vector3 ort, float lang)
    {
        using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.4f)) w.Rohr(ort, ort - Vector3.Up * lang, 0.022f, 5, deckel: false);
        using (w.Bei(ort.X, ort.Y - lang, ort.Z))
        {
            using (w.Aus(Farben.StahlDunkel, Stoff.Lack, 0.3f, 0.99f)) { w.Rohr(new(0, -0.16f, 0), new(0, 0.02f, 0), 0.10f, 10, 0.07f); w.Rohr(new(0, -0.40f, 0), new(0, -0.16f, 0), 0.25f, 12, 0.10f, deckel: false); }
            using (w.Aus(Farben.LichtKalt, Stoff.Leuchte, 0, 1)) w.Rohr(new(0, -0.385f, 0), new(0, -0.37f, 0), 0.225f, 12);
        }
    }

    /// <summary>Reihe von Flutern an einer Stange, die Lampen zeigen nach „nach“.</summary>
    public static void Lampenreihe(Werkstueck w, Vector3 a, Vector3 b, Vector3 nach, int zahl)
    {
        using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.35f)) w.Rohr(a, b, 0.035f, 6);
        for (int i = 0; i < zahl; i++) { var p = a.Lerp(b, (i + 0.5f) / zahl) + Vector3.Down * 0.20f + nach.Normalized() * 0.05f; w.Scheinwerfer(p, nach, 0.42f, 0.32f, Farben.LichtKalt, 1); using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.3f)) foreach (int s in PM) w.Quader(p + (b - a).Normalized() * s * 0.23f + Vector3.Up * 0.08f, new Vector3(0.05f, 0.26f, 0.05f), 0); }
    }

    /// <summary>Leitungsgirlande: Schiene von a nach b, daran Laufwagen mit durchhängenden Kabeln.</summary>
    public static void Girlande(Werkstueck w, Vector3 a, Vector3 b, float teilung, float durchhang, Vector3 arm)
    {
        float l = a.DistanceTo(b); int n = Mathf.Max(2, Mathf.RoundToInt(l / teilung)); var quer = (b - a).Normalized().Cross(Vector3.Up);
        w.Traeger(a, b, 0.10f, 0.14f, 0);
        for (int i = 0; i <= n; i += 2) { var p = a.Lerp(b, (float)i / n); w.Traeger(p, p + arm, 0.07f, 0.09f, 0); }
        for (int i = 0; i <= n; i++)
        {
            var p = a.Lerp(b, (float)i / n);
            using (w.Aus(new Color(0.85f, 0.32f, 0.05f), Stoff.Lack, 0.4f, 0.99f)) { w.Quader(p + Vector3.Down * 0.16f, new Vector3(0.20f, 0.14f, 0.24f), 0); foreach (int s in PM) w.Rohr(p + new Vector3(0, -0.02f, 0) + quer * s * 0.05f, p + new Vector3(0, -0.02f, 0) + quer * s * 0.12f, 0.055f, 6); }
            if (i == n) break;
            var q = a.Lerp(b, (i + 1f) / n);
            using (w.Aus(Kabel, Stoff.Gummi, 0.2f)) for (int k = 0; k < 4; k++)
            {
                float tief = durchhang * (0.80f + 0.09f * k), seit = (k - 1.5f) * 0.055f;
                w.Leitung(Enumerable.Range(0, 11).Select(j => { float t = j / 10f, u = 2 * t - 1; return p.Lerp(q, 0.5f + 0.5f * Mathf.Sin(u * Mathf.Pi / 2) * (1 - 0.06f * k)) + quer * seit + Vector3.Down * (0.22f + tief * (1 - u * u * u * u * 0.35f - u * u * 0.65f)); }).ToList(), k == 0 ? 0.034f : 0.024f, 5);
            }
        }
    }

    /// <summary>Weiße Tafel mit schwarzer Schrift, zeigt nach +z der Lage.</summary>
    public static void Tafel(Werkstueck w, Transform3D lage, string text, float hoehe, float breit, Color? grund = null, Color? schrift = null)
    {
        using var _ = w.Bei(lage);
        using (w.Aus(grund ?? Farben.Weiss, Stoff.Lack, 0.2f, 0.99f)) w.Quader(-breit / 2, breit / 2, -hoehe * 0.78f, hoehe * 0.78f, 0, 0.03f, 0.004f);
        w.Schrift(text, new Transform3D(Basis.Identity, new Vector3(0, 0, 0.036f)), hoehe, schrift ?? Farben.Schwarz);
    }

    // ---------------------------------------------------------------- Containerbrücken

    public static string Nummer(Kranmass m) => m.Art == Bauart.Fachwerk ? "1" : m.Art == Bauart.Doppelkasten ? "2" : "3";
    private static string Last(Kranmass m) => m.Art == Bauart.Fachwerk ? "40 t" : m.Art == Bauart.Doppelkasten ? "50 t" : "65 t";

    /// <summary>Alles am festen Gestell.</summary>
    public static void Gestell(Werkstueck w, Kranmass m)
    {
        float R = m.RadX, H = HalbSpur, bx = m.BeinX, bz = m.BeinZ, px = bx * 0.36f, portal = m.PortalO - m.PortalU, pm = (m.PortalO + m.PortalU) / 2;
        (float X, float Z) Bein(float y) { float t = Mathf.Clamp((y - m.PortalO) / (m.Kopf - m.PortalO), 0, 1); return (bx * Mathf.Lerp(1, 0.86f, t) / 2, bz * Mathf.Lerp(1, 0.78f, t) / 2); }

        w.Miss("Schilder", () =>
        {
            foreach (int sx in PM)
            {
                // Portalriegel: Betreiber und Traglast, von beiden Seiten
                foreach (int seite in PM)
                {
                    float x = sx * R + seite * px;
                    w.Schrift("OSTKAI", Wand(new Vector3(x + seite * 0.006f, pm, seite * 6.2f), seite * 90), portal * 0.62f, Farben.Weiss);
                    Tafel(w, Wand(new Vector3(x, pm, seite * -5.2f), seite * 90), "SWL " + Last(m), portal * 0.30f, portal * 1.75f);
                }
                foreach (int sz in PM)
                {
                    // Große Krannummer an jedem Bein, nach außen und zur Fahrspur hin lesbar
                    float y = m.PortalU - bx * 1.25f; var (hx, hz) = Bein(y);
                    float h = Mathf.Min(bx, bz) * 0.95f;
                    Tafel(w, Wand(new Vector3(sx * R, y, sz * (H + hz + 0.002f)), sz > 0 ? 0 : 180), Nummer(m), h, bx * 0.86f);
                    Tafel(w, Wand(new Vector3(sx * (R + hx + 0.002f), y - 0.2f, sz * H), sx * 90), Nummer(m), h, bz * 0.66f);
                    // Warnaufkleber in Augenhöhe über dem Sockel
                    float ya = m.SockelO + 1.75f; (hx, hz) = Bein(ya);
                    using (w.Aus(Gelb, Stoff.Matt, 0.2f)) w.Quader(sx * R - 0.18f, sx * R + 0.18f, ya, ya + 0.36f, sz * (H + hz), sz * (H + hz + 0.012f), 0);
                    using (w.Aus(Farben.Weiss, Stoff.Matt, 0.2f)) w.Quader(sx * R - 0.18f, sx * R + 0.18f, ya - 0.30f, ya - 0.02f, sz * (H + hz), sz * (H + hz + 0.012f), 0);
                    using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.2f)) { w.Prisma(new Vector2[] { new(sx * R - 0.02f, ya + 0.06f), new(sx * R + 0.05f, ya + 0.18f), new(sx * R, ya + 0.18f), new(sx * R + 0.03f, ya + 0.31f), new(sx * R - 0.06f, ya + 0.16f), new(sx * R, ya + 0.16f) }, sz * (H + hz + 0.013f), sz * (H + hz + 0.016f), 0); for (int i = 0; i < 4; i++) w.Quader(sx * R - 0.13f, sx * R + 0.13f - i * 0.03f, ya - 0.10f - i * 0.05f, ya - 0.08f - i * 0.05f, sz * (H + hz + 0.012f), sz * (H + hz + 0.015f), 0); }
                }
            }
        });
        w.Miss("Luken und Oesen", () =>
        {
            foreach (int sx in PM) foreach (int sz in PM)
            {
                foreach (float t in new[] { 0.10f, 0.52f }) { float y = Mathf.Lerp(m.PortalO, m.Kopf, t) + 1.2f; var (hx, hz) = Bein(y); Luke(w, Wand(new Vector3(sx * R, y, sz * (H + hz)), sz > 0 ? 0 : 180), Mathf.Min(0.30f, hx * 0.5f), 0.45f); }
                foreach (float t in new[] { 0.05f, 0.30f, 0.55f, 0.80f }) { float y = Mathf.Lerp(m.PortalO, m.Kopf, t); var (hx, hz) = Bein(y); foreach (int q in PM) { Oese(w, Wand(new Vector3(sx * R + q * hx * 0.55f, y, sz * (H + hz)), sz > 0 ? 0 : 180)); Oese(w, Wand(new Vector3(sx * (R + hx), y, sz * H + q * hz * 0.55f), sx * 90)); } }
            }
            foreach (int sx in PM) foreach (float z in new[] { -H * 0.78f, H * 0.80f }) { Luke(w, Wand(new Vector3(sx * (R + px), pm, z), sx * 90), 0.26f, Mathf.Min(0.40f, portal * 0.30f)); foreach (int q in PM) Oese(w, new Transform3D(new Basis(Vector3.Right, -Mathf.Pi / 2), new Vector3(sx * R + q * px * 0.5f, m.PortalO, z + 1.4f))); }
            // Verschraubte Stöße unter dem Portal
            using (w.Aus(Farben.StahlDunkel, Stoff.Lack, 0.5f, 0.99f)) foreach (int sx in PM) foreach (int sz in PM)
            {
                float y = Mathf.Lerp(m.SockelO, m.PortalU, 0.52f);
                foreach (int o in PM) for (int i = 0; i < 6; i++) { float q = (i + 0.5f) / 6 - 0.5f; w.Rohr(new(sx * R + q * bx, y + o * 0.06f, sz * (H + bz / 2 + 0.035f)), new(sx * R + q * bx, y + o * 0.105f, sz * (H + bz / 2 + 0.035f)), 0.026f, 5); w.Rohr(new(sx * (R + bx / 2 + 0.035f), y + o * 0.06f, sz * H + q * bz), new(sx * (R + bx / 2 + 0.035f), y + o * 0.105f, sz * H + q * bz), 0.026f, 5); }
            }
        });
        w.Miss("Schraenke und Kabel", () =>
        {
            // Am Fuß: Schaltschrank und Notaus an jedem Sockel, außen erreichbar
            foreach (int sz in PM)
            {
                float z = sz * (H + bz * 0.36f);
                Schrank(w, Wand(new Vector3(R - bx - 1.4f, m.SockelO + 0.02f, sz * H - 0.02f), sz > 0 ? 0 : 180), 1.5f, 1.7f, bz * 0.32f);
                Schrank(w, Wand(new Vector3(-R + bx + 1.2f, m.SockelU + 0.10f, z), sz > 0 ? 0 : 180), 0.8f, m.SockelO - m.SockelU - 0.25f, 0.30f, 1);
                using (w.Aus(Gelb, Stoff.Lack, 0.3f, 0.99f)) w.Quader(R - 0.2f, R + 0.2f, m.SockelU + 0.15f, m.SockelU + 0.60f, z, z + sz * 0.16f, 0.01f);
                using (w.Aus(new Color(0.75f, 0.04f, 0.03f), Stoff.Kunststoff, 0.1f)) w.Rohr(new(R, m.SockelU + 0.40f, z + sz * 0.16f), new(R, m.SockelU + 0.40f, z + sz * 0.22f), 0.09f, 12);
                Kabelbahn(w, new Vector3(-R + bx * 0.6f, m.SockelO - 0.25f, z), new Vector3(R - bx * 0.6f, m.SockelO - 0.25f, z), Vector3.Back * sz, 0.24f, 3);
            }
            // Kabelbahnen: am landseitigen Bein hinauf, über beide Riegel, am Träger entlang
            foreach (int sx in PM)
            {
                var (hx, hz) = Bein(m.Kopf);
                float z = -H + bz * 0.5f + 0.02f;
                Kabelbahn(w, new Vector3(sx * (R - bx * 0.10f), m.PortalO + 0.2f, z), new Vector3(sx * (R - bx * 0.10f), m.Kopf - 1.2f, -H + hz + 0.02f), Vector3.Back, 0.40f, 5);
                Kabelbahn(w, new Vector3(sx * (R - px), m.PortalO - 0.28f, -H + bz * 0.6f), new Vector3(sx * (R - px), m.PortalO - 0.28f, H - bz * 0.6f), Vector3.Left * sx, 0.30f, 4);
            }
            // Schränke auf dem landseitigen Riegel neben dem Schalthaus, dahinter das Klimagerät
            float hl = m.Art == Bauart.Fachwerk ? 3.4f : 5.0f;
            for (int i = 0; i < (m.Art == Bauart.Fachwerk ? 1 : 2); i++) Schrank(w, Wand(new Vector3(-1.4f - i * 1.7f, m.PortalO + 0.05f, -H + 0.35f), 180), 1.5f, 1.9f, 0.6f);
            using (w.Aus(Farben.Weiss, Stoff.Lack, 0.4f, 0.99f)) w.Quader(0.8f, 1.9f, m.PortalO + 2.6f, m.PortalO + 3.3f, -H - 0.8f, -H + 0.3f, 0.02f);
            using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.4f)) w.Rohr(new(1.35f, m.PortalO + 3.3f, -H - 0.25f), new(1.35f, m.PortalO + 3.33f, -H - 0.25f), 0.40f, 18);
            using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.4f)) for (int i = 0; i < 9; i++) w.Quader(0.84f + i * 0.125f, 0.86f + i * 0.125f, m.PortalO + 2.68f, m.PortalO + 3.22f, -H + 0.3f, -H + 0.33f, 0);
            w.Rohr(new(hl, m.PortalO + 2.6f, -H), new(hl, m.PortalO + 4.4f, -H), 0.03f, 6);
        });
        w.Miss("Girlande", () =>
        {
            // Stromzuführung der Katze am festen Träger, außen an der Seite −x
            float x = -(m.TraegerX + (m.Art == Bauart.Fachwerk ? 0.95f : m.Art == Bauart.Doppelkasten ? 1.95f : 1.55f)), y = m.Art == Bauart.Einkasten ? m.TraegerO - 0.95f : m.TraegerU + 0.12f;
            var arm = m.Art == Bauart.Einkasten ? new Vector3(0.85f, 0.85f, 0) : new Vector3(m.Art == Bauart.Fachwerk ? 0.80f : 1.45f, 0.02f, 0);
            Girlande(w, new Vector3(x, y, -H + bz * 0.6f + 2.6f), new Vector3(x, y, GelenkZ - 2.4f), 2.15f, 1.75f, arm);
            Girlande(w, new Vector3(x, y, HintenVon(m)), new Vector3(x, y, -H - bz * 0.6f - 2.6f), 1.5f, 1.9f, arm);
        });
        w.Miss("Lampen", () =>
        {
            foreach (int sx in PM) foreach (float z in new[] { -H * 0.72f, -H * 0.28f, H * 0.28f, H * 0.72f }) foreach (int q in PM) Haengelampe(w, new Vector3(sx * R + q * px * 0.7f, m.PortalU, z + q * 0.35f), 0.75f + 0.35f * (q + 1) / 2);
            // Fluterreihen an den Kopfbalken, zum Wasser und zum Lager
            foreach (int sz in PM) foreach (int sx in PM) { float z = sz * (H + bz * 0.35f + 0.28f), y = m.TraegerO + 0.35f, x = sx * (m.TraegerX + 2.3f); Lampenreihe(w, new Vector3(x - 1.1f, y, z), new Vector3(x + 1.1f, y, z), new Vector3(0, -1, sz * 0.75f), 4); foreach (int q in PM) w.Traeger(new Vector3(x + q * 0.8f, y, z), new Vector3(x + q * 0.8f, y + 0.15f, sz * (H + bz * 0.33f)), 0.06f, 0.06f, 0); }
        });
        w.Miss("Podeste", () =>
        {
            // Umlauf um jedes wasserseitige Bein auf halber Höhe und unter dem Kopfbalken
            foreach (int sx in PM) foreach (float t in m.Art == Bauart.Fachwerk ? new[] { 0.62f } : new[] { 0.34f, 0.72f })
            {
                float y = Mathf.Lerp(m.PortalO, m.Kopf, t); var (hx, hz) = Bein(y); float xa = sx * (R + hx + 0.45f), za = H + hz + 0.45f;
                w.Rost(new(xa, y, H - hz - 0.2f), new(xa, y, za + 0.42f), 0.85f, Lack);
                w.Rost(new(sx * (R - hx), y, za), new(xa - sx * 0.42f, y, za), 0.85f, Lack);
                foreach (float z in new[] { H - hz * 0.7f, H + hz * 0.7f }) w.Traeger(new(sx * (R + hx), y - 0.75f, z), new(sx * (R + hx + 0.8f), y - 0.06f, z), 0.07f, 0.10f, 0);
                using (w.Aus(Gelb, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(sx * (R + hx), y, H - hz - 0.2f), new(sx * (R + hx + 0.87f), y, H - hz - 0.2f), new(sx * (R + hx + 0.87f), y, za + 0.42f), new(sx * (R - hx), y, za + 0.42f), new(sx * (R - hx), y, H + hz) }, seiten: 4, abstand: 1.4f);
            }
            // Steigleiter mit Rückenschutz am Bock, dazu ein Ruhepodest
            float fuss = m.Art == Bauart.Einkasten ? R * 0.72f : R - 0.2f, dick = m.Art switch { Bauart.Fachwerk => 0.30f, Bauart.Doppelkasten => 0.48f, _ => 0.62f };
            Vector3 u = new(-fuss, m.Kopf, H), o = new(-m.SpitzeX, m.SpitzeY - 0.6f, m.SpitzeZ); float l = (o - u).Length(); var d = (o - u) / l;
            var ab = Vector3.Left; // die Leiter liegt außen auf dem Bein
            foreach (int s in PM) using (w.Aus(Gelb, Stoff.Lack, 0.3f, 0.99f)) w.Traeger(u + ab * (dick + 0.22f) + Vector3.Back * s * 0.23f, o + ab * (dick * 0.8f + 0.22f) + Vector3.Back * s * 0.23f, 0.06f, 0.025f, 0);
            using (w.Aus(Gelb, Stoff.Lack, 0.3f, 0.99f))
            {
                for (float t = 0.3f; t < l; t += 0.32f) { var p = u.Lerp(o, t / l) + ab * (Mathf.Lerp(dick, dick * 0.8f, t / l) + 0.22f); w.Rohr(p - Vector3.Back * 0.23f, p + Vector3.Back * 0.23f, 0.013f, 4, deckel: false); }
                for (float t = 2.4f; t < l; t += 1.0f) { var p = u.Lerp(o, t / l) + ab * (Mathf.Lerp(dick, dick * 0.8f, t / l) + 0.22f); w.Leitung(Enumerable.Range(0, 7).Select(i => { float a = Mathf.Pi * i / 6; return p + Vector3.Back * Mathf.Cos(a) * 0.36f + ab * Mathf.Sin(a) * 0.62f; }).ToList(), 0.014f, 3); }
                foreach (float a in new[] { 0.5f, 1.05f, 1.57f, 2.09f, 2.64f }) { Vector3 V(float t) => u.Lerp(o, t) + ab * (Mathf.Lerp(dick, dick * 0.8f, t) + 0.22f + Mathf.Sin(a) * 0.62f) + Vector3.Back * Mathf.Cos(a) * 0.36f; w.Rohr(V(2.4f / l), V(1), 0.010f, 3, deckel: false); }
            }
        });
        w.Miss("Knoten", () =>
        {
            foreach (int sx in PM)
            {
                Vector3 lu = new(sx * R, m.PortalO + 0.15f, -H + 1), wo = new(sx * R, m.Kopf - 3.0f, H - 0.7f);
                if (m.Art == Bauart.Doppelkasten)
                {
                    var d = (wo - lu).Normalized(); float l = lu.DistanceTo(wo);
                    for (float t = 6; t < l - 3; t += 6.1f) w.Rohr(lu + d * t, lu + d * (t + 0.05f), 0.445f, 18); // Rundnähte
                    foreach (var (p, v) in new[] { (lu, 1f), (wo, -1f) }) w.Traeger(p - d * v * 0.3f, p + d * v * 2.3f, 0.07f, 1.7f, 0, Vector3.Right.Cross(d));
                }
                else if (m.Art == Bauart.Fachwerk)
                    foreach (var p in new[] { lu, wo, new Vector3(sx * R, m.PortalO + 0.15f, H - 1), new Vector3(sx * R, m.Kopf - 3.0f, -H + 0.7f) }) { var d = (new Vector3(sx * R, (lu.Y + wo.Y) / 2, 0) - p).Normalized(); w.Traeger(p - d * 0.3f, p + d * 1.5f, 0.05f, 0.9f, 0, Vector3.Right.Cross(d)); }
                // Aussteifung im Knick zwischen Bein und Riegel
                foreach (int sz in PM) foreach (float q in new[] { -0.35f, 0.35f })
                    w.Prisma(new Vector2[] { new(0, 0), new(1.5f, 0), new(1.5f, 0.12f), new(0.12f, 1.5f), new(0, 1.5f) }, -0.012f, 0.012f, 0, new Transform3D(new Basis(new Vector3(0, 0, -sz), Vector3.Up, new Vector3(sz, 0, 0)), new Vector3(sx * R + q * bx * 0.7f, m.PortalO, sz * (H - bz / 2))));
            }
        });
        w.Miss("Fahrwerksteile", () =>
        {
            float y = m.SockelU;
            foreach (int sx in PM) foreach (int sz in PM)
            {
                // Sturmverankerung: Spannstange vom Sockel zum Bodenanker, daneben der Bolzen zum Arretieren
                float x = sx * (R - bx - 3.1f), z = sz * (H + bz * 0.36f + 0.12f);
                w.Quader(x - 0.20f, x + 0.20f, y - 0.05f, y + 0.55f, sz * (H + bz * 0.36f - 0.02f), sz * (H + bz * 0.36f + 0.22f), 0.01f);
                using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.5f)) { w.Rohr(new(x, 0.75f, z), new(x, y, z), 0.035f, 8); w.Rohr(new(x, y * 0.42f, z), new(x, y * 0.62f, z), 0.075f, 8); }
                using (w.Aus(Gelb, Stoff.Warnstreifen, 0.5f)) w.Quader(x + sx * 0.8f - 0.16f, x + sx * 0.8f + 0.16f, y - 0.75f, y + 0.02f, z - 0.10f, z + 0.10f, 0.01f);
                using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f)) w.Rohr(new(x + sx * 0.8f, y - 1.15f, z), new(x + sx * 0.8f, y - 0.7f, z), 0.07f, 10);
                // Leitungen zu den Fahrmotoren
                using (w.Aus(Kabel, Stoff.Gummi, 0.3f)) for (int i = 0; i < 4; i++) { float a = sx * (R - 1.3f + i * 0.85f); w.Leitung(new Vector3[] { new(a, y + 0.05f, sz * (H + bz * 0.36f + 0.03f)), new(a, y - 0.5f, sz * (H + 0.75f)), new(a + sx * 0.1f, 1.2f, sz * (H + 0.72f)), new(a + sx * 0.15f, 0.72f, sz * (H + 0.70f)) }, 0.022f, 5); }
            }
        });
        w.Miss("Mast und Wetter", () =>
        {
            float b = m.SpitzeX, y = m.SpitzeY + 0.55f, z = m.SpitzeZ - 0.35f;
            foreach (int s in PM) { w.Rohr(new(s * b, y, z), new(s * b, y + 1.7f, z), 0.028f, 6, deckel: false); }
            using (w.Aus(Farben.Schwarz, Stoff.Kunststoff, 0.1f)) for (int i = 0; i < 3; i++) { float a = Mathf.Tau * i / 3; var p = new Vector3(b + Mathf.Cos(a) * 0.20f, y + 1.68f, z + Mathf.Sin(a) * 0.20f); w.Rohr(new(b, y + 1.68f, z), p, 0.008f, 3, deckel: false); w.Rohr(p, p + Vector3.Up * 0.07f, 0.05f, 6, 0.02f); }
            Schrank(w, Wand(new Vector3(-b * 0.4f, m.SpitzeY + 0.55f, m.SpitzeZ - 0.55f), 180), 0.7f, 0.8f, 0.3f, 1);
        });
    }

    // ---------------------------------------------------------------- Hafenmobilkran

    /// <summary>Am Unterwagen: Schläuche zu den Stützen, Werkzeugkästen, Leitern, Warnstreifen, Rückstrahler, Schleppkabeltrommel, Traglasttafel.</summary>
    public static void Unterwagen(Werkstueck w, float l, float breite, float[] stuetzX)
    {
        foreach (int s in PM)
        {
            float z = s * breite / 2;
            foreach (float x in stuetzX)
            {
                using (w.Aus(Gelb, Stoff.Warnstreifen, 0.4f)) foreach (int e in PM) w.Quader(x + e * 0.62f - 0.12f, x + e * 0.62f + 0.12f, 1.02f, 2.06f, z, z + s * 0.012f, 0);
                using (w.Aus(Kabel, Stoff.Gummi, 0.3f)) for (int i = 0; i < 3; i++) w.Leitung(new Vector3[] { new(x - 0.5f + i * 0.09f, 2.08f, s * 1.3f), new(x - 0.55f + i * 0.09f, 2.32f, s * 2.0f), new(x - 0.52f + i * 0.09f, 2.22f, s * 2.9f), new(x - 0.35f + i * 0.09f, 1.98f, s * 3.4f) }, 0.024f, 6);
                w.Schrift("MAX 90 t", Wand(new Vector3(x, 1.55f, z + s * 0.004f), s > 0 ? 0 : 180), 0.20f, Farben.Weiss);
                Oese(w, new Transform3D(new Basis(Vector3.Right, -Mathf.Pi / 2), new Vector3(x + 0.6f, 2.10f, s * 2.6f)));
            }
            // Werkzeugkästen zwischen den Rädern, Kabelbahn am Längsträger
            foreach (float x in new[] { -0.55f, 0.55f }) Schrank(w, Wand(new Vector3(x * 1.9f, 0.95f, s * 1.72f), s > 0 ? 0 : 180), 0.85f, 0.62f, 0.55f, 1, Lack);
            Kabelbahn(w, new Vector3(-5.6f, 1.62f, s * 1.56f), new Vector3(5.6f, 1.62f, s * 1.56f), Vector3.Back * s, 0.22f, 4);
            using (w.Aus(new Color(0.95f, 0.45f, 0.05f), Stoff.Kunststoff, 0.1f)) for (float x = -8.8f; x < 9; x += 2.2f) w.Quader(x - 0.06f, x + 0.06f, 1.66f, 1.72f, z, z + s * 0.012f, 0);
            foreach (int e in PM) using (w.Aus(Gelb, Stoff.Lack, 0.3f, 0.99f)) w.Leiter(new Vector3(e * (l - 0.5f), 0.45f, z + s * 0.10f), 1.30f, Vector3.Back * s, 0.42f);
        }
        // Trommel für den Landstrom hinten
        using (w.Aus(Farben.StahlDunkel, Stoff.Lack, 0.4f, 0.99f)) foreach (int s in PM) w.Rohr(new(-l + 1.35f, 2.62f, s * 0.42f), new(-l + 1.35f, 2.62f, s * 0.47f), 0.62f, 24);
        using (w.Aus(Kabel, Stoff.Gummi, 0.3f)) for (int i = 0; i < 9; i++) w.Rohr(new(-l + 1.35f, 2.62f, -0.41f + i * 0.092f), new(-l + 1.35f, 2.62f, -0.41f + i * 0.092f + 0.088f), 0.46f + 0.012f * (i % 2), 18, deckel: false);
        foreach (int s in PM) w.Traeger(new(-l + 1.35f, 1.9f, s * 0.55f), new(-l + 1.35f, 2.68f, s * 0.55f), 0.10f, 0.22f, 0);
        // Lenkzylinder und Achsaufhängung über den Rädern
        using (w.Aus(Farben.StahlDunkel, Stoff.Lack, 0.6f, 0.99f)) foreach (float x in new[] { -8.65f, -3.25f, 3.25f, 8.65f }) foreach (int s in PM) { w.Quader(x - 0.9f, x + 0.9f, 1.18f, 1.50f, s * 1.8f, s * 2.25f, 0.03f); w.Rohr(new(x - 0.6f, 1.0f, s * 1.75f), new(x + 0.6f, 1.05f, s * 1.75f), 0.07f, 10); }
    }

    /// <summary>Am Oberwagen: Schraubenkränze, Kabelbahn, Nummern, Warnstreifen, Bühne am Turmkopf, Lampen, Kästen.</summary>
    public static void Oberwagen(Werkstueck w, float turmX, float turm)
    {
        (float A, float B, float X) Turm(float y) { float t = Mathf.Clamp((y - 3.3f) / 17.1f, 0, 1), q = Mathf.Clamp((y - 20.4f) / (turm - 21.9f), 0, 1); return (Mathf.Lerp(Mathf.Lerp(2.35f, 2.0f, t), 1.35f, q) / 2, Mathf.Lerp(Mathf.Lerp(2.75f, 2.35f, t), 1.35f, q) / 2, turmX - 0.1f * q); }
        using (w.Aus(Farben.StahlDunkel, Stoff.Lack, 0.4f, 0.99f)) foreach (float y in new[] { 9.2f, 14.8f, 20.4f, 27.5f })
        {
            var (a, b, x) = Turm(y);
            foreach (int s in PM) for (int i = 0; i < 9; i++) { float q = (i + 0.5f) / 9 * 2 - 1; w.Rohr(new(x + q * b * 0.94f, y + 0.06f, s * (a + 0.035f)), new(x + q * b * 0.94f, y + 0.12f, s * (a + 0.035f)), 0.030f, 6); w.Rohr(new(x + s * (b + 0.035f), y + 0.06f, q * a * 0.94f), new(x + s * (b + 0.035f), y + 0.12f, q * a * 0.94f), 0.030f, 6); }
        }
        foreach (int s in PM)
        {
            // Nummer hoch am Turm, Traglast in Augenhöhe
            var (a, _, x) = Turm(25.8f);
            w.Schrift("OSTKAI", new Transform3D(new Basis(Vector3.Up, s > 0 ? 0 : Mathf.Pi) * new Basis(Vector3.Back, Mathf.Pi / 2), new Vector3(x, 30.2f, s * (Turm(28).A + 0.015f))), 0.72f, Farben.Weiss);
            (a, _, x) = Turm(12.0f); Tafel(w, Wand(new Vector3(x, 12.0f, s * (a + 0.02f)), s > 0 ? 0 : 180), "M1", 1.05f, 1.75f);
            (a, _, x) = Turm(7.4f); Tafel(w, Wand(new Vector3(x - 0.25f, 7.5f, s * (a + 0.03f)), s > 0 ? 0 : 180), "SWL 104 t", 0.26f, 1.55f);
            foreach (float y in new[] { 6.0f, 11.0f, 16.5f, 23.0f, 29.5f }) { (a, _, x) = Turm(y); foreach (int q in PM) Oese(w, Wand(new Vector3(x + q * 0.6f, y + 1.1f, s * a), s > 0 ? 0 : 180)); }
            (a, _, x) = Turm(17.4f); Luke(w, Wand(new Vector3(x, 17.4f, s * a), s > 0 ? 0 : 180));
            // Warnstreifen am Drehkörper und am Gegengewicht
            using (w.Aus(Gelb, Stoff.Warnstreifen, 0.4f)) { w.Quader(-8.8f, -7.4f, 3.23f, 3.35f, s * 2.95f, s * 2.965f, 0); w.Quader(0.8f, 2.4f, 3.23f, 3.35f, s * 2.95f, s * 2.965f, 0); w.Quader(-9.6f, -8.45f, 3.05f, 3.45f, s * 2.6f, s * 2.612f, 0); }
            // Klappen und Griffe am Maschinenhaus
            using (w.Aus(Lack, Stoff.Lack, 0.3f, 0.99f)) foreach (float x0 in new[] { -7.4f, -6.2f }) w.Quader(x0, x0 + 1.1f, 3.5f, 4.1f, s * 2.245f, s * 2.268f, 0.006f);
            using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.3f)) foreach (float x0 in new[] { -7.4f, -6.2f }) w.Quader(x0 + 0.48f, x0 + 0.62f, 3.95f, 3.99f, s * 2.268f, s * 2.30f, 0);
            using (w.Aus(Lack, Stoff.Lack, 0.3f, 0.99f)) for (float x1 = -7.9f; x1 < -1; x1 += 1.15f) w.Rohr(new(x1, 6.52f, s * 2.25f), new(x1, 6.52f, s * 2.29f), 0.035f, 8);
        }
        // Kabel und Hydraulik die Rückseite hinauf
        Kabelbahn(w, new Vector3(turmX - Turm(4).B, 3.6f, 0), new Vector3(turmX - Turm(20.4f).B, 20.3f, 0), Vector3.Left, 0.44f, 6);
        Kabelbahn(w, new Vector3(turmX - Turm(20.6f).B, 20.6f, 0), new Vector3(turmX - 0.1f - Turm(33.6f).B, 33.6f, 0), Vector3.Left, 0.34f, 4);
        using (w.Aus(Kabel, Stoff.Gummi, 0.3f)) for (int i = 0; i < 5; i++) w.Leitung(new Vector3[] { new(1.5f, 3.4f, -0.4f + i * 0.2f), new(2.0f, 3.95f, -0.4f + i * 0.2f), new(2.55f, 4.0f, -0.36f + i * 0.18f), new(2.95f, 4.6f, -0.3f + i * 0.15f) }, 0.034f, 7);
        // Bühne rund um den Turmkopf, wie auf den Fotos
        float yb = turm - 2.1f; var (ka, kb, kx) = Turm(yb);
        foreach (int s in PM) { w.Rost(new(kx - kb - 0.75f, yb, s * (ka + 0.40f)), new(kx + kb + 0.25f, yb, s * (ka + 0.40f)), 0.75f, Gelb); w.Traeger(new(kx, yb - 0.8f, s * ka), new(kx, yb - 0.05f, s * (ka + 0.7f)), 0.07f, 0.12f, 0); }
        w.Rost(new(kx - kb - 0.40f, yb, -ka), new(kx - kb - 0.40f, yb, ka), 0.72f, Gelb);
        using (w.Aus(Gelb, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(kx + kb + 0.25f, yb, -ka - 0.05f), new(kx + kb + 0.25f, yb, -ka - 0.77f), new(kx - kb - 0.76f, yb, -ka - 0.77f), new(kx - kb - 0.76f, yb, ka + 0.77f), new(kx + kb + 0.25f, yb, ka + 0.77f), new(kx + kb + 0.25f, yb, ka + 0.05f) }, seiten: 5, abstand: 1.0f);
        using (w.Aus(Gelb, Stoff.Lack, 0.25f)) w.Leiter(new Vector3(kx - kb - 0.10f, 23.9f, 0.55f), yb - 23.0f, Vector3.Left, 0.45f, true);
        // Schränke und Lampen auf der Drehbühne
        Schrank(w, Wand(new Vector3(-0.35f, 3.36f, 2.05f), 0), 0.9f, 1.75f, 0.55f, 1);
        Schrank(w, Wand(new Vector3(-0.35f, 3.36f, -2.05f), 180), 0.9f, 1.75f, 0.55f, 1);
        Lampenreihe(w, new Vector3(2.38f, 23.05f, -1.3f), new Vector3(2.38f, 23.05f, -0.3f), new Vector3(1, -0.8f, 0), 2);
        foreach (int s in PM) w.Scheinwerfer(new Vector3(-8.6f, 6.85f, s * 1.9f), new Vector3(-1, -0.6f, 0), 0.40f, 0.30f, Farben.LichtKalt, 0.9f);
        foreach (int s in PM) { w.Rohr(new(-7.9f, 6.68f, s * 1.9f), new(-7.9f, 7.75f, s * 1.9f), 0.022f, 5); w.Rohr(new(-7.9f, 7.72f, s * 1.9f), new(-1.2f, 7.72f, s * 1.9f), 0.022f, 5); for (float x = -6.8f; x < -1; x += 1.1f) w.Rohr(new(x, 6.68f, s * 1.9f), new(x, 7.72f, s * 1.9f), 0.016f, 4, deckel: false); }
        // Lamellen des Kühlers hinten über dem Gegengewicht
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) for (int i = 0; i < 9; i++) w.Quader(-8.24f, -8.20f, 6.05f - i * 0.01f + 0.0f, 6.07f - i * 0.01f, -1.6f + i * 0.4f - 0.15f, -1.6f + i * 0.4f + 0.15f, 0);
    }

    private static float HintenVon(Kranmass m) => m.Hinten + 1.2f;

    /// <summary>Am Maschinenhaus: Tür mit Lampe, Fallrohre, Hauben, Fenster, Klimageräte.</summary>
    public static void Haus_(Werkstueck w, float x, float u, float o, float z0, float z1)
    {
        foreach (int s in PM)
        {
            // Türrahmen, Griff und Lampe darüber. Die dunkle Tür sitzt bei z1 − 3,6 bis z1 − 2,7
            float a = s * (x + 0.07f);
            using (w.Aus(Haus, Stoff.Lack, 0.3f, 0.99f)) { w.Quader(a, a + s * 0.05f, u + 0.05f, u + 2.18f, z1 - 3.70f, z1 - 3.61f, 0); w.Quader(a, a + s * 0.05f, u + 0.05f, u + 2.18f, z1 - 2.69f, z1 - 2.60f, 0); w.Quader(a, a + s * 0.30f, u + 2.16f, u + 2.24f, z1 - 3.9f, z1 - 2.4f, 0); }
            using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.2f)) w.Quader(a, a + s * 0.07f, u + 1.0f, u + 1.18f, z1 - 2.85f, z1 - 2.80f, 0);
            using (w.Aus(Farben.LichtWarm, Stoff.Leuchte, 0, 0.6f)) w.Quader(a, a + s * 0.12f, u + 2.32f, u + 2.46f, z1 - 3.28f, z1 - 3.02f, 0.02f);
            // Fallrohre an den Ecken
            using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.3f)) foreach (float z in new[] { z0 + 0.25f, z1 - 0.25f }) { w.Rohr(new(s * (x + 0.13f), u - 0.3f, z), new(s * (x + 0.13f), o, z), 0.05f, 7); foreach (float t in new[] { 0.2f, 0.75f }) w.Quader(new Vector3(s * (x + 0.10f), Mathf.Lerp(u, o, t), z), new Vector3(0.10f, 0.04f, 0.16f), 0); }
            // Gebogene Lüfterhauben an der Rückwand
            using (w.Aus(Haus, Stoff.Lack, 0.4f, 0.99f)) w.Leitung(Enumerable.Range(0, 7).Select(i => { float b = Mathf.Pi / 2 * i / 6; return new Vector3(s * x * 0.55f, o - 1.15f - (1 - Mathf.Cos(b)) * 0.7f, z0 + 0.05f - Mathf.Sin(b) * 0.40f); }).ToList(), 0.42f, 12);
        }
        // Klimageräte und Dachluke
        for (int i = 0; i < 2; i++)
        {
            float z = Mathf.Lerp(z0, z1, 0.25f + 0.3f * i), a = -x * 0.35f;
            using (w.Aus(Grau, Stoff.Lack, 0.4f, 0.99f)) w.Quader(a - 0.7f, a + 0.7f, o + 0.22f, o + 1.05f, z - 0.5f, z + 0.5f, 0.02f);
            using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.3f)) { foreach (int s in PM) w.Rohr(new(a + s * 0.34f, o + 1.05f, z), new(a + s * 0.34f, o + 1.075f, z), 0.27f, 14); w.Quader(a - 0.62f, a + 0.62f, o + 0.34f, o + 0.92f, z + 0.5f, z + 0.505f, 0); }
        }
    }

    /// <summary>Am Ausleger: Schriftzug, Traglast, Luken, Lampenarme, Geber an der Spitze.</summary>
    public static void Ausleger(Werkstueck w, Kranmass m, float L, float u, float o)
    {
        float wand = m.Art == Bauart.Einkasten ? m.TraegerX : m.TraegerX + 0.5f, mitte = (u + o) / 2;
        foreach (int s in PM)
        {
            if (m.Art != Bauart.Fachwerk)
            {
                float h = (o - u) * (m.Art == Bauart.Einkasten ? 0.46f : 0.30f), y = m.Art == Bauart.Einkasten ? mitte + 0.45f : o - 0.42f;
                w.Schrift("OSTKAI", Wand(new Vector3(s * (wand + 0.10f), y, L * 0.42f), s * 90), h, Farben.Weiss);
            }
            else Tafel(w, Wand(new Vector3(s * (m.TraegerX + 0.20f), mitte, L * 0.45f), s * 90), "OSTKAI", 1.0f, 5.2f, Lack, Farben.Weiss);
            for (float z = 4; z < L - 18; z += 9.3f) Oese(w, new Transform3D(new Basis(Vector3.Right, -Mathf.Pi / 2), new Vector3(s * (m.TraegerX - 0.25f), o, z)));
        }
        // Geber und Leuchte an der Spitze
        using (w.Aus(Grau, Stoff.Lack, 0.3f, 0.99f)) w.Quader(-0.35f, 0.35f, o - 0.05f, o + 0.55f, L - 1.4f, L - 1.0f, 0.01f);
        w.Rohr(new(0.6f, o, L - 0.5f), new(0.6f, o + 1.5f, L - 0.5f), 0.025f, 5);
        using (w.Aus(Farben.Schwarz, Stoff.Gummi, 0.3f)) foreach (int s in PM) w.Quader(s * (m.TraegerX - 0.9f) - 0.18f, s * (m.TraegerX - 0.9f) + 0.18f, u + 0.55f, u + 0.95f, L - 1.05f, L - 0.74f, 0.03f);
    }
}
