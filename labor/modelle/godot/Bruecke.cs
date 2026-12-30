using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using static Portsim.Modelle.Kranmass;

namespace Portsim.Modelle;

/// <summary>
/// Containerbrücke in drei Größen, die sich im Bau unterscheiden: klein mit Fachwerk, mittel mit zwei Kastenträgern, groß mit einem breiten Kasten.
/// Gebaut mit dem Wasser bei +z. Die GLB-Datei dreht das so, dass der Ausleger nach −X zeigt.
/// </summary>
public static class Bruecke
{
    private static readonly Color Lack = Werkstueck.Wahl(1), Haus = Werkstueck.Wahl(2), Gelb = Farben.Gelb, Dunkel = Farben.Rahmen;
    private static readonly int[] PM = { -1, 1 };

    private static readonly Dictionary<string, Modell> _fertig = new();

    public static Modell Modell(Kranmass m)
    {
        if (_fertig.TryGetValue(m.Id, out var schon)) return schon;
        var x = new Modell
        {
            Id = m.Id, Name = m.Name, Klasse = Klasse.Geraet, Kranlack = true, Vorn = Modelle.Modell.PlusZVorn, Grenzen = (170, 460),
            Farben = new[] { m.Art switch { Bauart.Fachwerk => new Color(0.78f, 0.47f, 0.10f), Bauart.Doppelkasten => Farben.KranRot, _ => new Color(0.10f, 0.25f, 0.43f) }, Farben.KranGrau, Farben.Weiss },
        };
        x.Mit("gestell", null, Vector3.Zero, s => Gestell(m, s));
        x.Mit("ausleger", "gestell", m.Gelenk, s => Ausleger(m, s));
        x.Mit("katze", "gestell", new Vector3(0, m.Schiene, 4), s => Katze(m, s));
        x.Mit("greifrahmen", "katze", new Vector3(0, 9 - m.Schiene, 0), Greifrahmen);
        foreach (var st in m.Streben)
        {
            var a = m.Bolzen; var p = m.Unten(st.Ort, 0); var k = a + (p - a).Normalized() * st.L1;
            x.Mit(st.Name + "_oben", "gestell", a, s => Glied(m, st, (p - a).Normalized(), st.L1, true, s));
            x.Mit(st.Name + "_unten", st.Name + "_oben", k - a, s => Glied(m, st, (p - a).Normalized(), st.L2, false, s));
        }
        x.Mit("hubseile", "katze", Vector3.Zero, s => { var w = Seil(); if (s < 2) foreach (var (o, u) in Hubseile(m)) w.Rohr(o, u + new Vector3(0, 9 - m.Schiene, 0), 0.018f, s == 0 ? 5 : 3, deckel: false); return w; });
        x.Mit("klappseile", "gestell", Seilscheibe(m), s => { var w = Seil(); if (s < 2) foreach (float q in Klappseile(m)) w.Rohr(new(q, 0, 0), new Vector3(q, 0, 0) + Seilende(m, 0) - Seilscheibe(m), 0.022f, s == 0 ? 5 : 3, deckel: false); return w; });
        x.Punkt("ladepunkt", "greifrahmen", Vector3.Zero).Punkt("fahrersitz", "katze", Sitz(m));
        x.Punkt("kabelfuehrung", "gestell", new Vector3(KabelX, 0.2f, KabelZ));
        x.Punkt("lampe_vorn_links", "ausleger", new Vector3(-m.TraegerX, m.Oben + 0.3f, m.Ausleger - 0.4f)).Punkt("lampe_vorn_rechts", "ausleger", new Vector3(m.TraegerX, m.Oben + 0.3f, m.Ausleger - 0.4f));
        x.Punkt("lampe_portal_links", "gestell", new Vector3(-m.RadX + 1, m.PortalU - 0.3f, 0)).Punkt("lampe_portal_rechts", "gestell", new Vector3(m.RadX - 1, m.PortalU - 0.3f, 0));
        x.Punkt("hindernisfeuer", "gestell", new Vector3(0, m.Hoch0 - 0.15f, m.SpitzeZ));
        return _fertig[m.Id] = x;
    }

    public static Werkstueck Seil() => new() { Farbe = new Color(0.20f, 0.205f, 0.21f), Stoff = Stoff.Seil, Schmutz = 0.3f };

    // ---------------------------------------------------------------- Seile

    public const float KabelX = 4.92f, KabelZ = HalbSpur + 1.78f;
    /// <summary>Seilscheiben für das Klappseil, vorn oben auf dem Bock.</summary>
    public static Vector3 Seilscheibe(Kranmass m) => new(0, m.SpitzeY + 1.42f, m.SpitzeZ + 0.62f);
    /// <summary>Wo das Klappseil am Ausleger ankommt, beim angegebenen Winkel.</summary>
    public static Vector3 Seilende(Kranmass m, float winkel) => m.Gelenk + new Basis(Vector3.Right, -winkel) * new Vector3(0, m.Oben + 1.05f, m.Seilrolle);
    public static float[] Klappseile(Kranmass m) => m.Art == Bauart.Einkasten ? new[] { -0.75f, -0.62f, -0.49f, -0.36f, 0.36f, 0.49f, 0.62f, 0.75f } : new[] { -1.16f, -1.02f, -0.88f, 0.88f, 1.02f, 1.16f };
    private static float[] Wangen(Kranmass m) { float i = Klappseile(m).Where(q => q > 0).Min() - 0.13f, a = Klappseile(m).Max() + 0.13f; return new[] { -a, -i, i, a }; }
    /// <summary>Acht Stränge von der Katze zum Greifrahmen: oben im Raum der Katze, unten im Raum des Greifrahmens.</summary>
    public static IEnumerable<(Vector3, Vector3)> Hubseile(Kranmass m)
    {
        foreach (int x in PM) foreach (int z in PM) foreach (int d in PM)
            yield return (new(x * 1.30f, 0.25f, z * 1.35f + d * 0.40f), new(x * 1.25f, 1.62f, z * 0.72f + d * 0.34f));
    }
    /// <summary>Katzseile laufen in dieser Höhe über der Katzschiene.</summary>
    public static float LaufseilY(Kranmass m) => m.Art == Bauart.Einkasten ? m.TraegerU - 0.16f : m.Schiene + 1.0f;
    public static readonly float[] LaufseilX = { -1.7f, -1.55f, 1.55f, 1.7f };

    // ---------------------------------------------------------------- Streben

    private static Werkstueck Glied(Kranmass m, Strebe st, Vector3 richtung, float lang, bool oben, int stufe)
    {
        var w = new Werkstueck { Farbe = Lack, Schmutz = 0.3f };
        float hoch = m.Art == Bauart.Fachwerk ? 0.24f : m.Art == Bauart.Doppelkasten ? 0.34f : 0.44f, dick = m.Art == Bauart.Einkasten ? 0.05f : 0.035f;
        foreach (int s in PM)
        {
            float x = s * (m.TraegerX + st.Versatz);
            var a = new Vector3(x, 0, 0); var b = a + richtung * lang;
            // Oben zwei Laschen, unten eine. So greifen sie am Knick ineinander und können aneinander vorbeischwenken
            foreach (float d in oben && stufe < 2 ? new[] { -0.075f, 0.075f } : new[] { 0f }) w.Traeger(a + new Vector3(d, 0, 0), b + new Vector3(d, 0, 0), oben ? dick : dick * 1.6f, hoch, 0);
            if (stufe > 0) continue;
            int n = Mathf.RoundToInt(lang / 11);
            if (oben) for (int i = 1; i <= n; i++) w.Traeger(a + richtung * (lang * i / (n + 1) - 0.18f), a + richtung * (lang * i / (n + 1) + 0.18f), 0.11f, hoch * 1.35f, 0);
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f))
                foreach (var q in oben ? new[] { a, b } : new[] { b }) w.Rohr(q - new Vector3(0.17f, 0, 0), q + new Vector3(0.17f, 0, 0), hoch * 0.42f, stufe == 0 ? 12 : 6);
        }
        return w;
    }

    // ---------------------------------------------------------------- Gestell

    public static Werkstueck Gestell(Kranmass m, int stufe)
    {
        var w = new Werkstueck { Farbe = Lack, Schmutz = 0.35f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        float R = m.RadX, H = HalbSpur, bx = m.BeinX, bz = m.BeinZ;
        var ecke = Fahrwerk(m, stufe);
        w.Miss($"Fahrwerk {stufe}", () => { foreach (int sx in PM) foreach (int sz in PM) w.Setze(ecke, new Transform3D(Basis.FromScale(new Vector3(sx, 1, sz)), new Vector3(sx * R, 0, sz * H))); });
        float fase = nah ? 0.04f : 0;
        foreach (int sz in PM)
        {
            // Sockelträger, Enden mit Warnstreifen
            w.Quader(-R - bx * 0.95f, R + bx * 0.95f, m.SockelU, m.SockelO, sz * H - bz * 0.36f, sz * H + bz * 0.36f, fase);
            if (!mittel) continue;
            using (w.Aus(Gelb, Stoff.Warnstreifen, 0.4f))
                foreach (int sx in PM) w.Quader(sx * (R + bx * 0.95f - 0.6f), sx * (R + bx * 0.95f + 0.02f), m.SockelU + 0.02f, m.SockelO - 0.02f, sz * H - bz * 0.36f - 0.015f, sz * H + bz * 0.36f + 0.015f, 0);
        }
        // ---- Beine mit Stoßlaschen
        foreach (int sx in PM) foreach (int sz in PM)
        {
            w.Traeger(new(sx * R, m.SockelO - 0.02f, sz * H), new(sx * R, m.PortalO, sz * H), bx, bz, fase, Vector3.Back);
            w.Traeger(new(sx * R, m.PortalO - 0.02f, sz * H), new(sx * R, m.Kopf, sz * H), bx, bz, fase, Vector3.Back, bx * 0.86f, bz * 0.78f);
            if (nah)
                foreach (float t in new[] { 0.12f, 0.45f, 0.8f })
                {
                    float y = Mathf.Lerp(m.PortalO, m.Kopf, t), a = Mathf.Lerp(1, 0.86f, t), b = Mathf.Lerp(1, 0.78f, t);
                    w.Quader(new Vector3(sx * R, y, sz * H), new Vector3(bx * a + 0.06f, 0.10f, bz * b + 0.06f), 0);
                }
            if (nah) // unteres Bein: Flansche, Mannloch mit Deckel, Kabelkanal
            {
                foreach (float t in new[] { 0.10f, 0.52f, 0.93f }) { float y = Mathf.Lerp(m.SockelO, m.PortalU, t); w.Quader(new Vector3(sx * R, y, sz * H), new Vector3(bx + 0.12f, 0.12f, bz + 0.12f), 0); w.Quader(new Vector3(sx * R, y + 0.15f, sz * H), new Vector3(bx + 0.06f, 0.04f, bz + 0.06f), 0); }
                float my = Mathf.Lerp(m.SockelO, m.PortalU, 0.24f), wand = sz * (H - bz * 0.5f);
                using (w.Bei(new Transform3D(new Basis(Vector3.Right, sz > 0 ? Mathf.Pi : 0), new Vector3(sx * R, my, wand)))) { w.Prisma(Enumerable.Range(0, 12).Select(i => new Vector2(Mathf.Cos(Mathf.Tau * i / 12) * 0.30f, Mathf.Sin(Mathf.Tau * i / 12) * 0.45f)).ToArray(), 0, 0.05f, 0); using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f)) w.Quader(new Vector3(0, 0, 0.07f), new Vector3(0.30f, 0.05f, 0.04f), 0); }
                using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.4f)) { w.Quader(new Vector3(sx * (R - bx * 0.22f), (m.SockelO + m.PortalU) / 2, sz * (H - bz * 0.5f - 0.05f)), new Vector3(0.22f, m.PortalU - m.SockelO, 0.10f), 0); }
            }
            // Wartungsleiter am wasserseitigen Bein, vom Portal bis oben
            if (nah && sz > 0 && sx > 0) using (w.Aus(Gelb, Stoff.Lack, 0.3f)) w.Leiter(new(sx * R, m.PortalO + 0.1f, sz * H - bz * 0.5f - 0.18f), m.Kopf - m.PortalO - 1, Vector3.Forward);
        }
        // ---- Portal, Diagonalen
        foreach (int sx in PM)
        {
            float px = bx * 0.36f;
            w.Quader(sx * R - px, sx * R + px, m.PortalU, m.PortalO, -H + bz * 0.45f, H - bz * 0.45f, fase);
            int n = nah ? 18 : mittel ? 8 : 4;
            Vector3 lu = new(sx * R, m.PortalO + 0.15f, -H + 1), wu = new(sx * R, m.PortalO + 0.15f, H - 1), lo = new(sx * R, m.Kopf - 3.0f, -H + 0.7f), wo = new(sx * R, m.Kopf - 3.0f, H - 0.7f);
            switch (m.Art)
            {
                case Bauart.Fachwerk: // schlankes Kreuz, in der Mitte mit Knotenblech
                    w.Rohr(lu, wo, 0.19f, n, deckel: false); w.Rohr(wu, lo, 0.19f, n, deckel: false);
                    if (mittel) w.Traeger((lu + wo) / 2 - Vector3.Up * 0.55f, (lu + wo) / 2 + Vector3.Up * 0.55f, 0.06f, 1.1f, 0, Vector3.Back);
                    w.Rohr(new(sx * R, 24.6f, -H + 0.5f), new(sx * R, 24.6f, H - 0.5f), 0.15f, n, deckel: false);
                    break;
                case Bauart.Doppelkasten: // ein dickes Rohr je Seite
                    w.Rohr(lu, wo, 0.42f, n, deckel: false);
                    break;
                default: // zwei Kastenstreben, die sich unten in der Mitte treffen
                    foreach (var o in new[] { lo, wo }) w.Traeger(new(sx * R, m.PortalO - 0.05f, o.Z * 0.06f), o, 0.95f, 1.15f, fase, Vector3.Right);
                    if (mittel) w.Quader(sx * R - 0.55f, sx * R + 0.55f, m.PortalO - 0.02f, m.PortalO + 1.3f, -2.0f, 2.0f, 0);
                    break;
            }
            if (mittel) foreach (int sz in PM) // Kopfbänder unter dem Portal
                w.Traeger(new(sx * R, m.PortalU - 1.6f, sz * (H - bz * 0.45f)), new(sx * R, m.PortalU + 0.05f, sz * (H - bz * 0.45f - 1.6f)), bx * 0.4f, bx * 0.4f, 0);
        }
        w.Quader(-R + bx * 0.45f, R - bx * 0.45f, m.PortalU, m.PortalO, -H - bz * 0.27f, -H + bz * 0.27f, fase);
        // Kopfbalken quer über dem Träger, dazu Aufhängung
        foreach (int sz in PM)
        {
            float u = m.TraegerO + 0.30f;
            w.Quader(-R + bx * 0.4f, R - bx * 0.4f, u, m.Kopf, sz * H - bz * 0.35f, sz * H + bz * 0.35f, fase);
            foreach (int sx in PM)
            {
                if (mittel) w.Quader(sx * m.TraegerX - 0.6f, sx * m.TraegerX + 0.6f, m.TraegerO, u + 0.02f, sz * H - bz * 0.45f, sz * H + bz * 0.45f, 0);
                if (mittel) w.Traeger(new(sx * (R - 0.3f), u - (m.Kopf - u) * 1.3f, sz * H), new(sx * (R - 3.4f), u + 0.1f, sz * H), bx * 0.4f, bz * 0.34f, 0);
            }
        }
        // ---- Träger
        w.Miss($"Traeger {stufe}", () => Traeger(w, m, m.Hinten, GelenkZ - 0.35f, 0, false, stufe));
        // Gelenk: Laschen und Bolzen
        foreach (int sx in PM)
        {
            float x = sx * m.TraegerX;
            if (stufe == 2) continue;
            foreach (float d in new[] { -0.45f, 0.45f }) w.Quader(x + d - 0.06f, x + d + 0.06f, m.GelenkY - 0.7f, m.GelenkY + 0.4f, GelenkZ - 0.7f, GelenkZ + 0.32f, 0);
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) w.Rohr(new(x - 0.62f, m.GelenkY, GelenkZ), new(x + 0.62f, m.GelenkY, GelenkZ), 0.18f, nah ? 14 : 6);
        }
        w.Miss($"Bock {stufe}", () => Bock(w, m, stufe));
        w.Miss($"Maschinenhaus {stufe}", () => Maschinenhaus(w, m, stufe));
        if (mittel)
        {
            w.Miss($"Treppenhaus {stufe}", () => Treppenhaus(w, m, nah));
            if (m.Art != Bauart.Fachwerk) w.Miss($"Aufzug {stufe}", () => Aufzug(w, m, nah));
            w.Miss($"Kabeltrommel {stufe}", () => Kabeltrommel(w, m, nah));
            using (w.Aus(Gelb, Stoff.Lack, 0.3f)) foreach (int s in PM) w.Gelaender(new Vector3[] { new(s * (R + bx * 0.32f), m.PortalO, -H + bz * 0.6f), new(s * (R + bx * 0.32f), m.PortalO, H - bz * 0.6f) }, seiten: 4, abstand: nah ? 2 : 5, fussblech: false);
        }
        // ---- Schaltschrankhaus auf dem Portalriegel
        float hl = m.Art == Bauart.Fachwerk ? 3.4f : 5.0f;
        using (w.Aus(Haus, Stoff.Lack, 0.35f)) w.Quader(0.6f, 0.6f + hl, m.PortalO + 0.05f, m.PortalO + 2.6f, -H - 1.2f, -H + 1.2f, fase);
        if (mittel)
        {
            using (w.Aus(Farben.StahlDunkel, Stoff.Matt)) { w.Quader(1.0f, 1.9f, m.PortalO + 0.15f, m.PortalO + 2.2f, -H + 1.19f, -H + 1.22f, 0); for (float x = 2.4f; x < hl; x += 1.3f) w.Quader(x, x + 0.8f, m.PortalO + 1.3f, m.PortalO + 2.1f, -H + 1.19f, -H + 1.23f, 0); }
            w.Rost(new(-R + bx * 0.55f, m.PortalO + 0.04f, -H - 1.65f), new(R - bx * 0.55f, m.PortalO + 0.04f, -H - 1.65f), 0.9f, Lack);
            using (w.Aus(Gelb, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(-R + bx * 0.55f, m.PortalO + 0.04f, -H - 2.08f), new(R - bx * 0.55f, m.PortalO + 0.04f, -H - 2.08f) }, seiten: 4, abstand: 2, fussblech: false);
        }
        // ---- Schilder
        var hin = Basis.Identity; var her = new Basis(Vector3.Up, Mathf.Pi);
        float sm = (m.SockelU + m.SockelO) / 2, sz0 = H + bz * 0.36f;
        string nr = m.Art == Bauart.Fachwerk ? "1" : m.Art == Bauart.Doppelkasten ? "2" : "3";
        if (mittel) using (w.Aus(Farben.Weiss, Stoff.Lack, 0.3f)) foreach (int sz in PM) w.Quader(-0.95f, 0.95f, sm - 0.55f, sm + 0.55f, sz * sz0, sz * (sz0 + 0.03f), 0);
        if (mittel) w.Schrift(nr, new Transform3D(hin, new Vector3(0, sm, sz0 + 0.034f)), 0.85f, Farben.Schwarz);
        if (mittel) w.Schrift(nr, new Transform3D(her, new Vector3(0, sm, -sz0 - 0.034f)), 0.85f, Farben.Schwarz);
        if (mittel)
        {
            if (nah) { string last = m.Art == Bauart.Fachwerk ? "40 t UNTER SPREADER" : m.Art == Bauart.Doppelkasten ? "50 t UNTER SPREADER" : "65 t UNTER SPREADER";
            w.Schrift(last, new Transform3D(hin, new Vector3(-4.25f, sm, sz0 + 0.006f)), 0.29f, Werkstueck.Wahl(2));
            w.Schrift(last, new Transform3D(her, new Vector3(4.25f, sm, -sz0 - 0.006f)), 0.29f, Werkstueck.Wahl(2)); }
        }
        foreach (int sx in PM)
            foreach (float z in new[] { -9f, 0f, 9f }) if (nah || mittel && z == 0) w.Scheinwerfer(new Vector3(sx * (R - bx * 0.45f), m.PortalU - 0.1f, z), new Vector3(-sx * 0.35f, -1, 0), 0.5f, 0.35f, Farben.LichtKalt, 1);
        if (nah) Kranteile.Gestell(w, m);
        // Laufseile vom Maschinenhaus bis zum Gelenk
        if (nah) using (w.Aus(new Color(0.20f, 0.205f, 0.21f), Stoff.Seil, 0.3f)) foreach (float x in LaufseilX) w.Rohr(new(x, LaufseilY(m), m.Hinten + 1.2f), new(x, LaufseilY(m), GelenkZ - 0.8f), 0.02f, nah ? 5 : 3, deckel: false);
        return w;
    }

    /// <summary>Katzträger von z0 bis z1. Dieselbe Bauart für das feste Stück und den Ausleger.</summary>
    private static void Traeger(Werkstueck w, Kranmass m, float z0, float z1, float y0, bool ausleger, int stufe)
    {
        bool nah = stufe == 0, mittel = stufe <= 1;
        float u = m.TraegerU - y0, o = m.TraegerO - y0, schiene = m.Schiene - y0, l = z1 - z0;
        Color Farbig(float z) => ausleger && z > z1 - 15.55f ? Mathf.FloorToInt((z1 - z) / 2.6f) % 2 == 0 ? new Color(0.72f, 0.10f, 0.07f) : Farben.Weiss : w.Farbe; // Rippen in der Farbe der Warnspitze
        if (m.Art == Bauart.Einkasten)
        {
            float b = m.TraegerX;
            w.Quader(-b, b, u, o, z0, z1, nah ? 0.05f : 0);
            if (nah) foreach (int s in PM)
            {
                // Kabelbahn auf halber Höhe mit Klemmkästen und Leuchten darunter
                float yk = Mathf.Lerp(u, o, 0.60f), bis = ausleger ? z1 - 16.2f : z1 - 0.4f;
                using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.4f)) { w.Quader(s * (b + 0.09f), s * (b + 0.36f), yk - 0.03f, yk, z0 + 0.4f, bis, 0); w.Quader(s * (b + 0.34f), s * (b + 0.36f), yk, yk + 0.09f, z0 + 0.4f, bis, 0); }
                using (w.Aus(new Color(0.03f, 0.03f, 0.032f), Stoff.Gummi, 0.3f)) w.Quader(s * (b + 0.12f), s * (b + 0.30f), yk, yk + 0.06f, z0 + 0.4f, bis, 0);
                for (float z = z0 + 5; z < bis - 1; z += 11)
                {
                    using (w.Aus(Farben.Stahl, Stoff.Lack, 0.4f)) w.Quader(s * (b + 0.09f), s * (b + 0.30f), yk + 0.14f, yk + 0.74f, z - 0.25f, z + 0.25f, 0);
                    using (w.Aus(Farben.StahlDunkel, Stoff.Matt, 0.4f)) w.Quader(s * (b + 0.36f), s * (b + 0.60f), yk - 0.16f, yk - 0.05f, z + 0.9f, z + 1.4f, 0);
                }
            }
            // Schienenleisten außen am Untergurt
            foreach (int s in PM)
            {
                w.Quader(s * b, s * (b + 0.62f), u + 0.02f, u + 0.12f, z0, z1, 0);
                if (!mittel) continue;
                using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.2f)) w.Quader(s * (b + 0.42f), s * (b + 0.52f), u + 0.12f, u + 0.24f, z0, z1, 0);
                int n = Mathf.RoundToInt(l / (nah ? 3.4f : 8));
                for (int i = 0; i <= n; i++)
                {
                    float z = Mathf.Lerp(z0 + 0.1f, z1 - 0.1f, (float)i / n);
                    using (w.Aus(Farbig(z), Stoff.Lack, 0.3f)) w.Quader(s * b, s * (b + 0.09f), u + 0.12f, o, z - 0.03f, z + 0.03f, 0);
                    if (nah) using (w.Aus(Farbig(z + 0.82f), Stoff.Lack, 0.3f)) w.Prisma(new Vector2[] { new(s * b, u + 0.1f), new(s * (b + 0.55f), u + 0.1f), new(s * b, u + 0.75f) }, z + 0.8f, z + 0.84f, 0);
                }
                if (!nah) continue;
                float y = (u + o) / 2, bis = ausleger ? z1 - 15.6f : z1;
                w.Quader(s * b, s * (b + 0.07f), y - 0.05f, y + 0.05f, z0, bis, 0);
                for (int i = 0; ausleger && i < 6; i++) using (w.Aus(Farbig(z1 - i * 2.6f - 1), Stoff.Lack, 0.3f)) w.Quader(s * b, s * (b + 0.07f), y - 0.05f, y + 0.05f, z1 - (i + 1) * 2.6f, z1 - i * 2.6f, 0);
            }
            if (mittel) Laufsteg(w, m, ausleger ? z0 + 1.3f : z0, ausleger ? z1 : z1 - 2.2f, o + 0.03f, 0, nah, 2);
            return;
        }
        foreach (int s in PM)
        {
            float x = s * m.TraegerX; int innen = -s;
            if (m.Art == Bauart.Fachwerk)
            {
                w.Quader(x - 0.17f, x + 0.17f, o - 0.34f, o, z0, z1, 0);
                w.Quader(x - 0.20f, x + 0.20f, u, u + 0.42f, z0, z1, 0);
                int n = Mathf.Max(2, Mathf.RoundToInt(l / (stufe == 2 ? 14f : nah ? 2.7f : 5.4f)));
                for (int i = 0; i < n; i++)
                {
                    float a = Mathf.Lerp(z0 + 0.15f, z1 - 0.15f, (float)i / n), b = Mathf.Lerp(z0 + 0.15f, z1 - 0.15f, (float)(i + 1) / n);
                    bool auf = i % 2 == 0;
                    w.Rohr(new(x, auf ? u + 0.4f : o - 0.3f, a), new(x, auf ? o - 0.3f : u + 0.4f, b), 0.085f, nah ? 8 : stufe == 1 ? 5 : 3, deckel: false);
                    if (nah) w.Rohr(new(x, u + 0.4f, a), new(x, o - 0.3f, a), 0.07f, 7, deckel: false);
                    if (nah && i > 0) w.Quader(x - 0.03f, x + 0.03f, auf ? u + 0.38f : o - 0.75f, auf ? u + 0.8f : o - 0.32f, a - 0.32f, a + 0.32f, 0);
                }
            }
            else
            {
                w.Quader(x - 0.50f, x + 0.50f, u, o, z0, z1, nah ? 0.02f : 0);
                if (mittel)
                {
                    w.Quader(x - 0.60f, x + 0.60f, o - 0.01f, o + 0.04f, z0, z1, 0);
                    w.Quader(x - 0.60f, x + 0.60f, u - 0.04f, u + 0.01f, z0, z1, 0);
                    int n = Mathf.RoundToInt(l / (nah ? 3.05f : 9));
                    for (int i = 0; i <= n; i++)
                    {
                        float z = Mathf.Lerp(z0 + 0.05f, z1 - 0.05f, (float)i / n);
                        using (w.Aus(Farbig(z), Stoff.Lack, 0.3f)) w.Quader(new Vector3(x - innen * 0.545f, (u + o) / 2, z), new Vector3(0.09f, o - u, i % 4 == 0 ? 0.07f : 0.025f), 0);
                        if (nah) w.Quader(new Vector3(x + innen * 0.66f, u + 0.12f, z), new Vector3(0.32f, 0.16f, 0.02f), 0);
                    }
                }
            }
            if (!mittel) continue;
            // Katzschiene innen auf einer Konsole
            using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.2f)) w.Quader(x + innen * 0.68f, x + innen * 0.76f, schiene - 0.12f, schiene, z0, z1, 0);
            w.Quader(x + innen * 0.18f, x + innen * 0.86f, schiene - 0.19f, schiene - 0.12f, z0, z1, 0);
            if (m.Art == Bauart.Doppelkasten || s > 0) Laufsteg(w, m, z0, z1, m.Art == Bauart.Doppelkasten ? u + 0.45f : u + 0.05f, s * (m.TraegerX + (m.Art == Bauart.Doppelkasten ? 1.12f : 0.80f)), nah, s);
        }
        // Verbände zwischen den Trägern, oberhalb der Katze und schmaler als die Streben
        float q = m.TraegerX - 0.42f, yq = o - 0.16f;
        int felder = Mathf.Max(1, Mathf.RoundToInt(l / (stufe == 2 ? 24 : m.Art == Bauart.Fachwerk && nah ? 5.4f : 9.5f)));
        for (int i = 0; i <= felder; i++)
        {
            float z = Mathf.Lerp(z0 + 0.35f, z1 - 0.35f, (float)i / felder);
            float d = m.Art == Bauart.Fachwerk ? 0.13f : 0.24f;
            w.Quader(-m.TraegerX, m.TraegerX, yq - d, yq + d * 0.6f, z - d, z + d, 0);
            if (!mittel || i == felder) continue;
            float z2 = Mathf.Lerp(z0 + 0.35f, z1 - 0.35f, (float)(i + 1) / felder);
            w.Rohr(new(i % 2 == 0 ? -q : q, yq, z + 0.2f), new(i % 2 == 0 ? q : -q, yq, z2 - 0.2f), 0.07f, nah ? 8 : 4, deckel: false);
        }
    }

    private static void Laufsteg(Werkstueck w, Kranmass m, float z0, float z1, float y, float x, bool nah, int seite)
    {
        if (seite == 2)
        {
            // Auf dem breiten Kasten: der Kasten selbst ist der Weg, die Geländer stehen auf Randstreifen außerhalb der Streben
            foreach (int s in PM) { if (nah) w.Rost(new(s * (m.TraegerX + 0.38f), y - 0.02f, z0), new(s * (m.TraegerX + 0.38f), y - 0.02f, z1), 0.76f, Lack); if (nah) for (float z = z0 + 1; z < z1; z += 3.4f) w.Traeger(new(s * m.TraegerX, y - 0.55f, z), new(s * (m.TraegerX + 0.7f), y - 0.06f, z), 0.05f, 0.08f, 0); }
            using (w.Aus(Gelb, Stoff.Lack, 0.3f)) foreach (int s in PM) w.Gelaender(new Vector3[] { new(s * (m.TraegerX + 0.74f), y, z0 + 0.3f), new(s * (m.TraegerX + 0.74f), y, z1 - 0.3f) }, seiten: 4, abstand: nah ? 1.9f : 9, fussblech: false);
            return;
        }
        w.Rost(new(x, y, z0 + 0.6f), new(x, y, z1), 0.9f, Lack);
        using (w.Aus(Gelb, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(x + seite * 0.44f, y, z0 + 0.6f), new(x + seite * 0.44f, y, z1) }, seiten: 4, abstand: nah ? 1.9f : 9, fussblech: nah);
        if (!nah) return;
        for (float z = z0 + 1; z < z1 - 0.2f; z += 3.05f) w.Traeger(new(x - seite * 0.6f, y - 0.42f, z), new(x + seite * 0.42f, y - 0.06f, z), 0.05f, 0.09f, 0);
        using (w.Aus(Farben.LichtKalt, Stoff.Leuchte, 0, 0.22f)) for (float z = z0 + 2.5f; z < z1 - 1; z += 6.1f) w.Quader(new Vector3(x + seite * 0.44f, y + 1.16f, z), new Vector3(0.05f, 0.06f, 0.55f), 0);
    }

    /// <summary>Eine Ecke des Fahrwerks. +x zeigt nach außen, dort sitzt der Puffer.</summary>
    private static Werkstueck Fahrwerk(Kranmass m, int stufe)
    {
        var w = new Werkstueck { Farbe = Lack, Schmutz = 0.6f };
        bool nah = stufe == 0;
        int n = m.Raeder;
        float halb = HalbBreite - 0.40f - m.RadX, teil = halb * 2 / n, r = Mathf.Min(0.40f, teil * 0.41f);
        float y1 = r * 2 + 0.28f;              // Oberkante der Radschwingen
        if (stufe == 2) { w.Quader(-halb, HalbBreite - m.RadX, 0, y1, -0.3f, 0.3f, 0); w.Quader(-halb * 0.6f, halb * 0.6f, y1, m.SockelU, -0.3f, 0.3f, 0); return w; }
        using (w.Aus(m.Art == Bauart.Einkasten ? new Color(0.30f, 0.32f, 0.34f) : Lack, Stoff.Lack, 0.7f))
            for (int i = 0; i < n / 2; i++)
            {
                float x = -halb + teil * (2 * i + 1);
                if (!nah) { w.Quader(x - teil * 0.93f, x + teil * 0.93f, r * 1.2f, y1, -0.24f, 0.24f, 0); continue; }
                foreach (int z in PM) w.Quader(x - teil * 0.95f, x + teil * 0.95f, r * 1.05f, y1 - 0.06f, z * 0.17f, z * 0.24f, 0);
                w.Quader(x - teil * 0.93f, x + teil * 0.93f, y1 - 0.12f, y1, -0.24f, 0.24f, 0);
                w.Quader(new Vector3(x, y1 + 0.08f, 0), new Vector3(0.36f, 0.3f, 0.56f), 0);
            }
        for (int i = 0; i < n; i++)
        {
            float x = -halb + teil * (i + 0.5f);
            // Laufrad mit Spurkränzen, steht auf der Schiene
            using (w.Aus(new Color(0.55f, 0.53f, 0.50f), Stoff.Stahl, 0.2f))
                using (w.Bei(new Transform3D(new Basis(Vector3.Right, Mathf.Pi / 2), new Vector3(x, r, 0))))
                    w.Drehteil(nah ? new Vector2[] { new(0.05f, -0.1f), new(r, -0.1f), new(r, 0.1f), new(r * 0.80f, 0.1f), new(r * 0.70f, 0.045f), new(0.05f, 0.045f) } : new Vector2[] { new(r, -0.1f), new(r, 0.1f) }, nah ? 16 : 8, 30);
            if (nah) using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f)) foreach (int z in PM) w.Rohr(new(x, r, z * 0.23f), new(x, r, z * 0.30f), 0.14f, 10);
            if (i % 2 == 0 || !nah) continue;
            using (w.Aus(new Color(0.20f, 0.33f, 0.45f), Stoff.Lack, 0.6f)) // Fahrmotor außen
            {
                w.Quader(new Vector3(x, r + 0.22f, 0.42f), new Vector3(0.32f, 0.44f, 0.24f), 0);
                w.Rohr(new(x, r + 0.30f, 0.54f), new(x, r + 0.30f, 0.98f), 0.14f, 10);
            }
            // Leitung vom Sockel über die Schwinge bis in den Klemmkasten des Motors, zwei Schellen halten sie
            using (w.Aus(new Color(0.03f, 0.03f, 0.032f), Stoff.Gummi, 0.3f)) w.Leitung(new Vector3[] { new(x * 0.45f, m.SockelU + 0.05f, 0.36f), new(x * 0.62f, Mathf.Lerp(y1, m.SockelU, 0.62f), 0.40f), new(x * 0.90f, y1 + 0.22f, 0.38f), new(x, y1 - 0.02f, 0.34f), new(x, r + 0.46f, 0.42f) }, 0.022f, 4);
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f)) { w.Quader(new Vector3(x * 0.62f, Mathf.Lerp(y1, m.SockelU, 0.62f), 0.34f), new Vector3(0.10f, 0.05f, 0.16f), 0); w.Quader(new Vector3(x * 0.90f, y1 + 0.22f, 0.33f), new Vector3(0.10f, 0.05f, 0.14f), 0); w.Quader(new Vector3(x, r + 0.49f, 0.42f), new Vector3(0.16f, 0.12f, 0.16f), 0); }
        }
        // Ausgleichsträger in ein oder zwei Stufen
        void Schwinge(float x, float weit, float u, float o, float dick) =>
            w.Prisma(new Vector2[] { new(x - weit, u), new(x + weit, u), new(x + weit, u + (o - u) * 0.42f), new(x + weit * 0.36f, o), new(x - weit * 0.36f, o), new(x - weit, u + (o - u) * 0.42f) }, -dick, dick, nah ? 0.02f : 0);
        float oben = m.SockelU - 0.42f;
        if (n == 4) Schwinge(0, halb * 0.72f, y1 + 0.18f, oben, 0.30f);
        else
        {
            float mitte = Mathf.Lerp(y1 + 0.2f, oben, 0.5f);
            foreach (int s in PM)
            {
                Schwinge(s * halb / 2, halb * 0.33f, y1 + 0.18f, mitte - 0.06f, 0.28f);
                w.Quader(new Vector3(s * halb / 2, mitte, 0), new Vector3(0.44f, 0.36f, 0.66f), 0);
                using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f)) w.Rohr(new(s * halb / 2, mitte, -0.40f), new(s * halb / 2, mitte, 0.40f), 0.12f, nah ? 12 : 6);
            }
            Schwinge(0, halb * 0.62f, mitte + 0.10f, oben, 0.32f);
        }
        w.Quader(-0.85f, 0.85f, oben - 0.02f, m.SockelU + 0.03f, -0.42f, 0.42f, 0);
        // Puffer und Schienenräumer. Die Pufferspitze ist die äußerste Stelle der Brücke
        float ende = HalbBreite - m.RadX;
        using (w.Aus(Gelb, Stoff.Warnstreifen, 0.5f)) w.Quader(ende - 0.46f, ende - 0.34f, 0.10f, 1.05f, -0.30f, 0.30f, 0);
        using (w.Aus(Farben.Schwarz, Stoff.Gummi, 0.4f)) w.Rohr(new(ende - 0.35f, 0.72f, 0), new(ende, 0.72f, 0), 0.15f, nah ? 14 : 6);
        if (nah) using (w.Aus(Farben.LichtGelb, Stoff.Leuchte, 0, 0)) w.Rohr(new(ende - 0.40f, 1.05f, 0), new(ende - 0.40f, 1.22f, 0), 0.07f, 10);
        return w;
    }

    /// <summary>Der Bock über dem Gelenk. Seine Beine stehen weiter außen als die Streben, so klappen diese frei zwischen ihnen hindurch.</summary>
    private static void Bock(Werkstueck w, Kranmass m, int stufe)
    {
        bool nah = stufe == 0, mittel = stufe <= 1;
        int n = nah ? 16 : mittel ? 8 : 4;
        float H = HalbSpur, fuss = m.Art == Bauart.Einkasten ? m.RadX * 0.72f : m.RadX - 0.2f, dick = m.Art switch { Bauart.Fachwerk => 0.30f, Bauart.Doppelkasten => 0.48f, _ => 0.62f };
        foreach (int s in PM)
        {
            Vector3 spitze = new(s * m.SpitzeX, m.SpitzeY, m.SpitzeZ), unten = new(s * fuss, m.Kopf - 0.1f, H);
            if (m.Art == Bauart.Fachwerk) w.Rohr(unten, spitze, dick, n, dick * 0.8f);
            else w.Traeger(unten, spitze, dick * 2, dick * 2, nah ? 0.04f : 0, Vector3.Back, dick * 1.6f, dick * 1.6f);
            // Hintere Beine auf den landseitigen Kopfbalken
            w.Rohr(new(s * (m.Art == Bauart.Einkasten ? fuss : m.RadX - 0.4f), m.Kopf - 0.1f, -H), spitze + new Vector3(0, -0.4f, -0.4f), dick * 0.72f, n);
            // Abspannung zum Ende des Rückauslegers, neben dem Maschinenhaus vorbei
            float ax = s * m.TraegerX;
            var hinten = new Vector3(ax, m.TraegerO + 0.5f, HausVorn(m) + 1.1f);
            foreach (float d in mittel ? new[] { -0.09f, 0.09f } : new[] { 0f }) w.Traeger(new Vector3(ax + d, m.SpitzeY, m.SpitzeZ - 0.5f), hinten + new Vector3(d, 0, 0), 0.04f, m.Art == Bauart.Einkasten ? 0.42f : 0.28f, 0);
            if (mittel) w.Quader(hinten - new Vector3(0, 0.15f, 0), new Vector3(0.26f, 0.9f, 0.9f), 0);
            // Laschen für die Streben
            foreach (var (_, _, versatz) in m.Halt) foreach (float d in new[] { -0.13f, 0.13f }) if (nah) w.Quader(s * (m.TraegerX + versatz) + d - 0.02f, s * (m.TraegerX + versatz) + d + 0.02f, m.SpitzeY - 0.1f, m.Bolzen.Y + 0.28f, m.SpitzeZ + 0.45f, m.Bolzen.Z + 0.28f, 0);
        }
        // Querriegel zwischen den vorderen Beinen, zurückgesetzt
        float hoch = Mathf.Lerp(m.Kopf, m.SpitzeY, 0.5f), rx = Mathf.Lerp(fuss, m.SpitzeX, 0.5f), rz = Mathf.Lerp(H, m.SpitzeZ, 0.5f);
        w.Quader(-rx, rx, hoch - dick * 0.6f, hoch + dick * 0.6f, rz - dick * 0.6f, rz + dick * 0.6f, 0);
        // Querbalken oben
        float b = m.SpitzeX + dick * 1.1f;
        w.Quader(-b, b, m.SpitzeY - 0.55f, m.SpitzeY + 0.55f, m.SpitzeZ - 0.65f, m.SpitzeZ + 0.65f, nah ? 0.05f : 0);
        var rolle = Seilscheibe(m);
        const float rr = 0.52f;
        // Seil vom Maschinenhaus herauf, dahinter um die Scheibe
        if (mittel) using (w.Aus(new Color(0.20f, 0.205f, 0.21f), Stoff.Seil, 0.3f)) foreach (float x in Klappseile(m)) w.Rohr(new(x, HausOben(m) + 0.1f, HausVorn(m) - 3.0f), new(x, rolle.Y + 0.06f, rolle.Z - rr - 0.30f), 0.022f, nah ? 5 : 3, deckel: false);
        if (mittel)
        {
            using (w.Aus(Dunkel, Stoff.Lack, 0.4f)) if (nah) foreach (float x in Klappseile(m)) w.Rohr(new(x - 0.045f, rolle.Y - rr * 0.35f, rolle.Z - rr * 0.95f), new(x + 0.045f, rolle.Y - rr * 0.35f, rolle.Z - rr * 0.95f), rr, nah ? 20 : 8);
            if (nah) foreach (float x in Wangen(m)) w.Quader(x - 0.03f, x + 0.03f, m.SpitzeY + 0.5f, rolle.Y + 0.1f, rolle.Z - 0.95f, rolle.Z - 0.05f, 0);
            // Arbeitsbühne hinter dem Balken und Steigleiter
            w.Rost(new(-b, m.SpitzeY - 0.5f, m.SpitzeZ - 1.15f), new(b, m.SpitzeY - 0.5f, m.SpitzeZ - 1.15f), 0.9f, Lack);
            using (w.Aus(Gelb, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(-b, m.SpitzeY - 0.5f, m.SpitzeZ - 0.7f), new(-b, m.SpitzeY - 0.5f, m.SpitzeZ - 1.6f), new(b, m.SpitzeY - 0.5f, m.SpitzeZ - 1.6f), new(b, m.SpitzeY - 0.5f, m.SpitzeZ - 0.7f) }, seiten: 4, abstand: 2, fussblech: false);
        }
        // Mast mit Hindernisfeuer, seine Spitze ist die Gesamthöhe
        w.Rohr(new(0, m.SpitzeY + 0.5f, m.SpitzeZ - 0.2f), new(0, m.Hoch0 - 0.3f, m.SpitzeZ - 0.2f), 0.05f, mittel ? 6 : 3, deckel: false);
        using (w.Aus(Farben.LichtRot, Stoff.Leuchte, 0, 0.55f)) w.Rohr(new(0, m.Hoch0 - 0.3f, m.SpitzeZ - 0.2f), new(0, m.Hoch0, m.SpitzeZ - 0.2f), 0.12f, mittel ? 10 : 4);
    }

    private static float HausTiefe(Kranmass m) => m.Art switch { Bauart.Fachwerk => 8.5f, Bauart.Doppelkasten => 13.6f, _ => 19 };
    private static float HausHoch(Kranmass m) => m.Art switch { Bauart.Fachwerk => 3.2f, Bauart.Doppelkasten => 4.9f, _ => 6.4f };
    private static float HausVorn(Kranmass m) => m.Hinten + 0.9f + HausTiefe(m);
    private static float HausOben(Kranmass m) => m.TraegerO + 0.45f + HausHoch(m);

    private static void Maschinenhaus(Werkstueck w, Kranmass m, int stufe)
    {
        bool nah = stufe == 0, mittel = stufe <= 1;
        float x = m.Art switch { Bauart.Fachwerk => 3.3f, Bauart.Doppelkasten => 4.3f, _ => 4.9f }, u = m.TraegerO + 0.45f, o = HausOben(m), z0 = m.Hinten + 0.9f, z1 = HausVorn(m);
        using (w.Aus(Haus, Stoff.Lack, 0.08f))
        {
            w.Quader(-x, x, u, o, z0, z1, nah ? 0.03f : 0);
            if (mittel) w.Quader(-x - 0.12f, x + 0.12f, o - 0.02f, o + 0.16f, z0 - 0.12f, z1 + 0.12f, 0);
            if (nah) // Trapezblech
            {
                for (float z = z0 + 0.3f; z < z1 - 0.1f; z += 0.5f) foreach (int s in PM) w.Quader(s * x, s * (x + 0.04f), u + 0.7f, o - 0.05f, z - 0.12f, z + 0.12f, 0);
                for (float q = -x + 0.3f; q < x - 0.1f; q += 0.5f) { w.Quader(q - 0.12f, q + 0.12f, u + 0.7f, o - 0.05f, z0 - 0.04f, z0, 0); w.Quader(q - 0.12f, q + 0.12f, u + 0.7f, o - 0.05f, z1, z1 + 0.04f, 0); }
            }
        }
        w.Quader(-x - 0.05f, x + 0.05f, u + 0.02f, u + 0.72f, z0 - 0.05f, z1 + 0.05f, 0);
        // Unterzüge tragen das Haus auf dem Träger
        for (int i = 0; i < 4; i += mittel ? 1 : 3) { float z = Mathf.Lerp(z0 + 0.3f, z1 - 0.3f, i / 3f); w.Quader(-x, x, m.TraegerO - 0.02f, u + 0.02f, z - 0.16f, z + 0.16f, 0); }
        if (!mittel) return;
        float mz = (z0 + z1) / 2;
        using (w.Aus(Farben.StahlDunkel, Stoff.Matt, 0.3f))
            foreach (int s in PM)
            {
                foreach (float z in new[] { z0 + 1.6f, z1 - 1.6f }) w.Quader(s * (x + 0.03f), s * (x + 0.07f), o - 1.6f, o - 0.5f, z - 0.8f, z + 0.8f, 0);
                w.Quader(s * (x + 0.03f), s * (x + 0.07f), u + 0.1f, u + 2.1f, z1 - 3.6f, z1 - 2.7f, 0);
            }
        if (nah) using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.4f)) foreach (int s in PM) foreach (float z in new[] { z0 + 1.6f, z1 - 1.6f }) for (int i = 0; i < 7; i++) w.Quader(new Vector3(s * (x + 0.08f), o - 1.5f + i * 0.15f, z), new Vector3(0.05f, 0.03f, 1.55f), 0);
        // Glattes Feld für den Betreiber
        float fl = Mathf.Min(HausTiefe(m) - 6.2f, 8), fh = fl / 4.4f;
        if (fl > 2) foreach (int s in PM)
        {
            float y = u + 0.72f + (o - u - 0.72f) * 0.5f;
            using (w.Aus(Haus, Stoff.Lack, 0.2f)) w.Quader(s * (x + 0.03f), s * (x + 0.055f), y - fh * 0.8f, y + fh * 0.8f, mz - fl / 2, mz + fl / 2, 0);
            w.Schrift("OSTKAI", new Transform3D(new Basis(Vector3.Up, s * Mathf.Pi / 2), new Vector3(s * (x + 0.06f), y, mz - (m.Art == Bauart.Einkasten ? 0 : 0.8f))), fh * (m.Art == Bauart.Doppelkasten ? 0.70f : 0.92f), Lack);
        }
        if (nah) w.Miss("Hausteile", () => Kranteile.Haus_(w, x, u, o, z0, z1));
        // Umlauf, Dachgeländer, Wartungskran, Lüfter
        foreach (int s in PM)
        {
            float gx = s * (x + 0.55f);
            w.Rost(new(gx, u - 0.02f, z0 - 0.7f), new(gx, u - 0.02f, z1 + 1.2f), 0.95f, Lack);
            using (w.Aus(Gelb, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(gx + s * 0.46f, u - 0.02f, z0 - 0.7f), new(gx + s * 0.46f, u - 0.02f, z1 + 1.2f) }, seiten: 4, abstand: nah ? 1.8f : 5, fussblech: false);
        }
        int luefter = !nah ? 0 : m.Art == Bauart.Fachwerk ? 1 : m.Art == Bauart.Doppelkasten ? 3 : 4;
        using (w.Aus(Farben.StahlDunkel, Stoff.Lack, 0.4f)) for (int i = 0; i < luefter; i++) { float z = Mathf.Lerp(z0 + 2, z1 - 5, luefter == 1 ? 0.3f : (float)i / (luefter - 1)); w.Rohr(new(x * 0.62f, o + 0.1f, z), new(x * 0.62f, o + 0.75f, z), 0.45f, nah ? 14 : 5); if (nah) w.Rohr(new(x * 0.62f, o + 0.75f, z), new(x * 0.62f, o + 0.95f, z), 0.60f, 14, 0.2f); }
        if (nah) using (w.Aus(Gelb, Stoff.Lack, 0.4f)) { w.Rohr(new(-x * 0.7f, o, z0 + 1), new(-x * 0.7f, o + 2.4f, z0 + 1), 0.14f, 8); w.Traeger(new(-x * 0.7f, o + 2.3f, z0 + 1.4f), new(-x * 0.7f, o + 2.3f, z0 - 0.8f), 0.18f, 0.28f, 0); }
        using (w.Aus(Gelb, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(-x, o + 0.16f, z0), new(x, o + 0.16f, z0), new(x, o + 0.16f, z1), new(-x, o + 0.16f, z1), new(-x, o + 0.16f, z0) }, seiten: 4, abstand: nah ? 2 : 6, fussblech: false);
        // Schlitz im Dach, aus dem das Klappseil kommt
        using (w.Aus(Farben.Schwarz, Stoff.Matt)) { float b = Klappseile(m).Max() + 0.25f; w.Quader(-b, b, o + 0.14f, o + 0.20f, HausVorn(m) - 3.8f, HausVorn(m) - 2.4f, 0); }
    }

    private static void Treppenhaus(Werkstueck w, Kranmass m, bool nah)
    {
        float x = -m.RadX - m.BeinX * 0.5f - 0.75f, z = -HalbSpur, ziel = m.TraegerO + 0.42f;
        const float halb = 2.0f, breit = 0.72f;
        float y = m.SockelO;
        void Lauf(Vector3 a, Vector3 b)
        {
            if (nah)
            {
                w.Treppe(a, b, breit, Gelb, 0.24f, false);
                using (w.Aus(Gelb, Stoff.Lack, 0.3f)) foreach (int s in PM) foreach (float h in new[] { 1.0f, 0.5f }) { var v = new Vector3(s * breit / 2, h, 0); w.Rohr(a + v, b + v, 0.02f, 4, deckel: false); }
            }
            else using (w.Aus(Gelb, Stoff.Lack, 0.3f)) w.Traeger(a, b, breit, 0.16f, 0);
        }
        Lauf(new(x - 0.4f, 0.14f, z + 3.4f), new(x - 0.4f, m.SockelO, z - halb + 0.1f));
        int n = Mathf.RoundToInt((ziel - m.SockelO) / 3.8f);
        float hub = (ziel - m.SockelO) / n;
        for (int i = 0; i <= n; i++)
        {
            float s = i % 2 == 0 ? -1 : 1;
            var p = new Vector3(x, y, z + s * (halb + 0.45f));
            using (w.Bei(new Transform3D(Basis.Identity, p)))
            {
                w.Rost(new(-0.80f, 0, 0), new(0.80f, 0, 0), 0.95f, Gelb);
                if (nah) using (w.Aus(Gelb, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(-0.80f, 0, -s * 0.45f), new(-0.80f, 0, s * 0.45f), new(0.80f, 0, s * 0.45f) }, seiten: 4, fussblech: false);
                w.Traeger(new(0.80f, -0.08f, 0), new(1.35f, -0.08f, -s * 1.1f), 0.10f, 0.14f, 0);
            }
            if (i < n) { float lx = x + (i % 2 == 0 ? -0.40f : 0.40f); Lauf(new(lx, y, z + s * halb), new(lx, y + hub, z - s * halb)); }
            y += hub;
        }
        using (w.Aus(Gelb, Stoff.Lack, 0.3f)) foreach (float a in new[] { -0.82f, 0.82f }) foreach (int s in PM) w.Rohr(new(x + a, m.SockelO, z + s * (halb + 0.92f)), new(x + a, ziel + 1, z + s * (halb + 0.92f)), 0.05f, nah ? 6 : 3, deckel: false);
        // Steg hinüber zum Träger
        float s2 = n % 2 == 0 ? -1 : 1, zz = z + s2 * 2.45f, bis = -(m.Art == Bauart.Einkasten ? m.TraegerX : m.TraegerX + 0.5f);
        w.Rost(new(x + 0.4f, ziel, zz), new(bis, ziel, zz), 0.95f, Lack);
        using (w.Aus(Gelb, Stoff.Lack, 0.3f)) foreach (int d in PM) w.Gelaender(new Vector3[] { new(x + 0.85f, ziel, zz + d * 0.47f), new(bis - 0.05f, ziel, zz + d * 0.47f) }, seiten: 4, fussblech: false);
    }

    private static void Aufzug(Werkstueck w, Kranmass m, bool nah)
    {
        float x = m.RadX + m.BeinX * 0.5f + 0.45f, z = -HalbSpur, o = m.TraegerO + 1.5f;
        const float b = 0.33f;
        using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.3f))
        {
            foreach (int a in PM) foreach (int c in PM) w.Rohr(new(x + a * b, m.SockelO * 0.1f, z + c * b), new(x + a * b, o, z + c * b), 0.038f, nah ? 5 : 3, deckel: false);
            float teil = nah ? 1.5f : 4;
            int i = 0;
            for (float y = 0.4f; nah && y < o - teil * 0.5f; y += teil, i++)
            {
                float s = i % 2 == 0 ? -1 : 1, e = Mathf.Min(y + teil, o);
                foreach (int c in PM) { w.Rohr(new(x + s * b, y, z + c * b), new(x - s * b, e, z + c * b), 0.02f, 3, deckel: false); if (nah) w.Rohr(new(x + c * b, y, z + s * b), new(x + c * b, e, z - s * b), 0.02f, 3, deckel: false); }
            }
            for (float y = 8; y < o; y += nah ? 8 : 16) w.Quader(x - 0.75f, x, y - 0.06f, y + 0.06f, z - 0.06f, z + 0.06f, 0);
        }
        using (w.Aus(Gelb, Stoff.Lack, 0.4f)) { w.Quader(x + 0.42f, x + 1.72f, 0.45f, 2.75f, z - 0.75f, z + 0.75f, nah ? 0.03f : 0); w.Quader(x + 0.38f, x + 1.76f, 2.75f, 2.85f, z - 0.8f, z + 0.8f, 0); }
        using (w.Aus(Farben.StahlDunkel, Stoff.Matt)) { foreach (int s in PM) w.Quader(x + 0.62f, x + 1.52f, 1.3f, 2.45f, z + s * 0.745f, z + s * 0.765f, 0); w.Quader(x + 1.71f, x + 1.735f, 1.3f, 2.45f, z - 0.5f, z + 0.5f, 0); }
    }

    /// <summary>Stromkabel: Trommel am wasserseitigen Sockel. Das Kabel läuft über einen Rollenbogen in die Rinne an der Kaikante.</summary>
    private static void Kabeltrommel(Werkstueck w, Kranmass m, bool nah)
    {
        float r = m.Art == Bauart.Fachwerk ? 1.7f : m.Art == Bauart.Doppelkasten ? 2.3f : 2.8f, wickel = r * 0.74f, x = KabelX - wickel, y = m.SockelO + r * 0.55f + 0.6f, z = KabelZ;
        using (w.Aus(Farben.StahlDunkel, Stoff.Lack, 0.4f))
        {
            int n = nah ? 32 : 12;
            foreach (float d in nah ? new[] { -0.09f, 0.09f } : new[] { 0f })
            {
                w.Leitung(Enumerable.Range(0, n + 1).Select(i => new Vector3(x + Mathf.Cos(i * Mathf.Tau / n) * r, y + Mathf.Sin(i * Mathf.Tau / n) * r, z + d)).ToList(), 0.045f, nah ? 5 : 3);
                for (int i = 0; i < 12; i += nah ? 1 : 2) { float a = Mathf.Tau * i / 12; w.Rohr(new(x, y, z + d), new(x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r, z + d), 0.025f, nah ? 4 : 3, deckel: false); }
            }
            w.Rohr(new(x, y, HalbSpur + 0.5f), new(x, y, z + 0.25f), 0.22f, nah ? 14 : 6);
            w.Quader(x - 0.42f, x + 0.42f, y - 0.45f, y + 0.45f, HalbSpur + 0.3f, z - 0.25f, 0);
            w.Traeger(new(x, m.SockelO - 0.4f, HalbSpur + 0.3f), new(x, y + 0.3f, HalbSpur + 0.75f), 0.5f, 0.35f, 0);
        }
        using (w.Aus(Farben.Schwarz, Stoff.Gummi, 0.2f))
        {
            w.Drehteil2(new Vector3(x, y, z), r * 0.45f, wickel, 0.065f, nah ? 32 : 12);
            // Von der Trommel senkrecht herab, dann im Bogen nach +x
            var weg = new List<Vector3> { new(KabelX, y, z), new(KabelX, 1.0f, z) };
            for (int i = 1; i <= 8; i++) { float a = Mathf.Pi / 2 * i / 8; weg.Add(new(KabelX + 0.8f * (1 - Mathf.Cos(a)), 1.0f - 0.8f * Mathf.Sin(a), z)); }
            w.Leitung(weg, Kabelradius, nah ? 8 : 4);
        }
        if (!nah) return;
        // Rollenbogen, gehalten von einem Arm am Sockelträger
        using (w.Aus(Gelb, Stoff.Lack, 0.5f))
        {
            foreach (int s in PM) for (int i = 0; i < 6; i++)
            {
                float a = Mathf.Pi / 2 * i / 6, b = Mathf.Pi / 2 * (i + 1) / 6;
                w.Traeger(new(KabelX + 0.8f - 0.62f * Mathf.Cos(a), 1.0f - 0.62f * Mathf.Sin(a), z + s * 0.12f), new(KabelX + 0.8f - 0.62f * Mathf.Cos(b), 1.0f - 0.62f * Mathf.Sin(b), z + s * 0.12f), 0.02f, 0.22f, 0);
            }
            w.Traeger(new(KabelX + 0.24f, 0.80f, z - 0.16f), new(KabelX + 0.3f, m.SockelU + 0.3f, HalbSpur + 0.5f), 0.14f, 0.14f, 0);
        }
        if (nah) using (w.Aus(Farben.Stahl, Stoff.Stahl, 0.4f))
            for (int i = 0; i < 6; i++) { float a = Mathf.Pi / 2 * (i + 0.5f) / 6; var p = new Vector3(KabelX + 0.8f - 0.715f * Mathf.Cos(a), 1.0f - 0.715f * Mathf.Sin(a), z); w.Rohr(p - Vector3.Back * 0.12f, p + Vector3.Back * 0.12f, 0.045f, 8); }
    }
    public const float Kabelradius = 0.034f;

    // ---------------------------------------------------------------- Ausleger, Katze, Greifrahmen

    /// <summary>Der klappbare Teil. Ursprung im Gelenk, liegt waagrecht nach +z.</summary>
    public static Werkstueck Ausleger(Kranmass m, int stufe)
    {
        var w = new Werkstueck { Farbe = Lack, Schmutz = 0.3f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        float L = m.Ausleger, u = m.TraegerU - m.GelenkY, o = m.Oben;
        Traeger(w, m, 0.35f, L, m.GelenkY, true, stufe);
        foreach (int s in PM)
        {
            float x = s * m.TraegerX;
            if (stufe == 2) continue;
            foreach (float d in new[] { -0.28f, 0.28f }) w.Quader(x + d - 0.06f, x + d + 0.06f, -0.45f, 0.32f, -0.28f, 0.6f, 0);
            // Laschen der Streben
            foreach (var st in m.Streben) foreach (float d in new[] { -0.10f, 0.10f })
                w.Prisma(new Vector2[] { new(-(st.Ort - 0.55f), o - 0.02f), new(-(st.Ort + 0.55f), o - 0.02f), new(-(st.Ort + 0.2f), o + Haken + 0.2f), new(-(st.Ort - 0.2f), o + Haken + 0.2f) }, 0, 0.03f, 0, new Transform3D(new Basis(Vector3.Up, Mathf.Pi / 2), new Vector3(x + st.Versatz + d - 0.015f, 0, 0)));
        }
        // Endträger mit Bühne und Feuern
        float bx = m.Art == Bauart.Einkasten ? m.TraegerX + 0.7f : m.TraegerX + 0.55f;
        w.Quader(-bx + 0.05f, bx - 0.05f, u + 0.1f, o - 0.05f, L - 0.75f, L, nah ? 0.03f : 0);
        if (!mittel) w.Quader(-bx, bx, u + 0.35f, u + 0.45f, L, L + 0.922f, 0);
        // Rot-weiße Spitze als Flugwarnung
        if (m.Art != Bauart.Fachwerk)
        {
            float d = 0.012f, breit = m.Art == Bauart.Einkasten ? m.TraegerX : 0;
            for (int i = 0; i < (mittel ? 6 : 4); i++)
                using (w.Aus(i % 2 == 0 ? new Color(0.72f, 0.10f, 0.07f) : Farben.Weiss, Stoff.Lack, 0.25f))
                {
                    float z1 = L - i * 2.6f, z0 = z1 - 2.6f;
                    if (m.Art == Bauart.Einkasten) w.Quader(-breit - d, breit + d, u + 0.13f, o + d, z0, z1 + (i == 0 ? d : 0), 0);
                    else foreach (int s in PM) w.Quader(s * m.TraegerX - 0.5f - d, s * m.TraegerX + 0.5f + d, u + 0.02f, o - 0.012f, z0, z1 + (i == 0 ? d : 0), 0);
                }
        }
        using (w.Aus(Farben.LichtRot, Stoff.Leuchte, 0, 0.55f)) foreach (int s in PM) w.Rohr(new(s * m.TraegerX, o, L - 0.4f), new(s * m.TraegerX, o + 0.3f, L - 0.4f), 0.12f, mittel ? 10 : 3);
        if (nah) w.Miss("Auslegerteile", () => Kranteile.Ausleger(w, m, L, u, o));
        // Rollenblock für das Klappseil auf einem Querbalken
        float zr = m.Seilrolle, br = Klappseile(m).Max() + 0.25f;
        if (mittel) w.Quader(-(m.Art == Bauart.Einkasten ? br : m.TraegerX - 0.42f), m.Art == Bauart.Einkasten ? br : m.TraegerX - 0.42f, o - 0.3f, o + 0.14f, zr - 0.3f, zr + 0.3f, 0);
        if (mittel)
        {
            if (nah) using (w.Aus(Dunkel, Stoff.Lack, 0.4f)) foreach (float x in Klappseile(m)) w.Rohr(new(x - 0.045f, o + 0.70f, zr + 0.18f), new(x + 0.045f, o + 0.70f, zr + 0.18f), 0.42f, 18);
            if (nah) foreach (float x in Wangen(m)) w.Quader(x - 0.03f, x + 0.03f, o + 0.1f, o + 0.95f, zr - 0.15f, zr + 0.5f, 0);
            w.Rost(new(-bx - 0.8f, u + 0.45f, L + 0.45f), new(bx + 0.8f, u + 0.45f, L + 0.45f), 0.9f, Lack);
            using (w.Aus(Gelb, Stoff.Lack, 0.3f)) w.Gelaender(new Vector3[] { new(-bx - 0.8f, u + 0.45f, L), new(-bx - 0.8f, u + 0.45f, L + 0.9f), new(bx + 0.8f, u + 0.45f, L + 0.9f), new(bx + 0.8f, u + 0.45f, L) }, seiten: 4);
            foreach (int s in PM) for (float z = 9; z < L - 3; z += nah ? 13 : 26) w.Scheinwerfer(new Vector3(s * (m.TraegerX + (m.Art == Bauart.Einkasten ? 0.5f : 0.75f)), u - 0.12f, z), new Vector3(-s * 0.15f, -1, 0), 0.6f, 0.4f, Farben.LichtKalt, 1);
            if (nah) using (w.Aus(new Color(0.20f, 0.205f, 0.21f), Stoff.Seil, 0.3f)) foreach (float x in LaufseilX) w.Rohr(new(x, LaufseilY(m) - m.GelenkY, 0.8f), new(x, LaufseilY(m) - m.GelenkY, L - 0.7f), 0.02f, nah ? 5 : 3, deckel: false);
        }
        return w;
    }

    public static Vector3 Sitz(Kranmass m) => new(1.25f, KabineY(m) + 0.60f, -4.62f);
    private static float KabineY(Kranmass m) => m.Art == Bauart.Einkasten ? -3.9f : -3.55f;

    /// <summary>Laufkatze mit Fahrerkabine. Ursprung auf Höhe der Katzschiene in der Mitte.</summary>
    public static Werkstueck Katze(Kranmass m, int stufe)
    {
        var w = new Werkstueck { Farbe = Gelb, Schmutz = 0.4f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        if (m.Art == Bauart.Einkasten)
        {
            // Die Katze umgreift den Kasten: oben Räder auf den Leisten, darunter die Bühne
            float rx = m.TraegerX + 0.47f, ry = m.TraegerU + 0.24f - m.Schiene;
            foreach (int s in PM)
            {
                w.Quader(s * (rx + 0.24f), s * (rx + 0.50f), -0.35f, ry + 0.75f, -2.9f, 2.9f, nah ? 0.03f : 0);
                if (nah) using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) foreach (float z in new[] { -2.5f, -1.7f, 1.7f, 2.5f }) w.Rohr(new(s * (rx - 0.05f), ry + 0.30f, z), new(s * (rx + 0.25f), ry + 0.30f, z), 0.30f, nah ? 16 : 8);
                w.Quader(-rx - 0.4f, rx + 0.4f, -0.38f, 0.10f, s * 2.1f - 0.24f, s * 2.1f + 0.24f, 0);
                if (mittel) w.Quader(-rx - 0.4f, rx + 0.4f, -0.30f, 0.05f, s * 0.75f - 0.13f, s * 0.75f + 0.13f, 0);
            }
        }
        else
        {
            float gx = m.TraegerX - 0.72f;
            foreach (int s in PM)
            {
                w.Quader(s * (gx - 0.55f), s * (gx - 0.15f), -0.25f, 0.45f, -3.1f, 3.1f, nah ? 0.03f : 0);
                w.Quader(-gx + 0.4f, gx - 0.4f, -0.15f, 0.40f, s * 2.0f - 0.22f, s * 2.0f + 0.22f, 0);
                if (mittel) w.Quader(-gx + 0.4f, gx - 0.4f, -0.05f, 0.30f, s * 0.75f - 0.12f, s * 0.75f + 0.12f, 0);
                if (nah) using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) foreach (float z in new[] { -2.7f, -1.9f, 1.9f, 2.7f }) w.Rohr(new(s * gx - 0.05f, 0.30f, z), new(s * gx + 0.05f, 0.30f, z), 0.30f, nah ? 16 : 8);
            }
        }
        if (mittel)
        {
            using (w.Aus(Dunkel, Stoff.Lack, 0.4f)) foreach (int s in PM) foreach (float x in new[] { -1.30f, 1.30f }) w.Rohr(new(x - 0.07f, 0.22f, s * 1.35f), new(x + 0.07f, 0.22f, s * 1.35f), 0.42f, nah ? 18 : 6);
            if (m.Art != Bauart.Einkasten) w.Rost(new(0, 0.46f, -3.0f), new(0, 0.46f, 3.0f), 1.5f, Gelb);
        }
        // Kabine hängt landseitig darunter, Blick nach unten durch schräge Scheiben
        const float kx = 1.25f, z0 = -6.0f, z1 = -3.5f, kb = 1.0f;
        float ky = KabineY(m);
        if (stufe == 2) { using (w.Aus(Haus, Stoff.Lack, 0.3f)) w.Quader(kx - kb, kx + kb, ky, 0, z0, z1 - 0.5f, 0); return w; }
        foreach (int s in PM) foreach (float z in new[] { z0 + 0.3f, z1 - 0.3f }) if (nah) w.Quader(kx + s * 0.8f - 0.05f, kx + s * 0.8f + 0.05f, ky + 2.4f, 0.0f, z - 0.05f, z + 0.05f, 0);
        w.Quader(kx - 1.0f, kx + 1.0f, -0.1f, 0.1f, z0, -2.0f, 0);
        using (w.Aus(Haus, Stoff.Lack, 0.3f))
        {
            float f = nah ? 0.03f : 0;
            w.Quader(kx - kb, kx + kb, ky + 2.32f, ky + 2.45f, z0, z1 + 0.05f, f);
            w.Quader(kx - kb, kx + kb, ky, ky + 2.35f, z0, z0 + 0.7f, f);
            w.Quader(kx - kb, kx + kb, ky, ky + 0.12f, z0 + 0.6f, z1 - 0.9f, 0);
            if (mittel) foreach (int s in PM)
            {
                float x = kx + s * (kb - 0.04f);
                w.Traeger(new(x, ky + 0.06f, z1 - 0.92f), new(x, ky + 0.95f, z1 - 0.05f), 0.08f, 0.08f, 0);
                w.Quader(x - 0.04f, x + 0.04f, ky + 0.92f, ky + 2.35f, z1 - 0.09f, z1 - 0.01f, 0);
                w.Quader(x - 0.04f, x + 0.04f, ky + 0.88f, ky + 0.96f, z0 + 0.6f, z1 - 0.05f, 0);
                w.Quader(x - 0.04f, x + 0.04f, ky + 0.92f, ky + 2.35f, -4.95f, -4.89f, 0);
            }
            w.Quader(kx - kb, kx + kb, ky + 0.90f, ky + 0.96f, z1 - 0.08f, z1 - 0.02f, 0);
        }
        using (w.Aus(new Color(0.40f, 0.50f, 0.52f), Stoff.Matt, 0, 1, stufe == 2 ? Blatt.Fest : Blatt.Glas))
        {
            var mitte = new Vector3(kx, ky + 1.3f, (z0 + z1) / 2);
            w.Platte(new(kx - kb, ky + 0.95f, z1 - 0.03f), new(kx + kb, ky + 0.95f, z1 - 0.03f), new(kx + kb, ky + 2.33f, z1 - 0.03f), new(kx - kb, ky + 2.33f, z1 - 0.03f), mitte);
            w.Platte(new(kx - kb, ky + 0.06f, z1 - 0.90f), new(kx + kb, ky + 0.06f, z1 - 0.90f), new(kx + kb, ky + 0.93f, z1 - 0.04f), new(kx - kb, ky + 0.93f, z1 - 0.04f), mitte);
            foreach (int s in PM)
            {
                float x = kx + s * (kb - 0.02f);
                w.Platte(new(x, ky + 0.95f, z0 + 0.7f), new(x, ky + 0.95f, z1 - 0.05f), new(x, ky + 2.33f, z1 - 0.05f), new(x, ky + 2.33f, z0 + 0.7f), mitte);
                w.Platte(new(x, ky + 0.10f, z0 + 0.7f), new(x, ky + 0.10f, z1 - 0.90f), new(x, ky + 0.90f, z1 - 0.08f), new(x, ky + 0.90f, z0 + 0.7f), mitte);
            }
        }
        // Tür und Fenster hinten, dunkle Dichtungen um die Scheiben
        using (w.Aus(new Color(0.075f, 0.075f, 0.065f), Stoff.Leuchte, 0.1f, 0.22f))
        {
            w.Quader(kx - 0.05f, kx + 0.78f, ky + 1.15f, ky + 2.15f, z0 - 0.012f, z0, 0);
            if (nah) w.Quader(kx - 0.72f, kx - 0.22f, ky + 1.15f, ky + 2.05f, z0 - 0.022f, z0, 0);
            foreach (int s in PM) w.Quader(kx + s * kb, kx + s * (kb + 0.012f), ky + 1.0f, ky + 2.2f, z0 + 0.10f, z0 + 0.60f, 0);
            if (nah) foreach (int s in PM) foreach (float q in new[] { ky + 0.955f, ky + 2.32f }) w.Quader(kx + s * (kb - 0.005f), kx + s * (kb + 0.008f), q - 0.02f, q + 0.02f, z0 + 0.6f, z1 - 0.05f, 0);
        }
        if (nah) using (w.Aus(Farben.StahlDunkel, Stoff.Matt, 0.3f, 0.99f)) { foreach (float q in new[] { -0.80f, -0.14f }) w.Quader(kx + q - 0.012f, kx + q + 0.012f, ky + 0.1f, ky + 2.2f, z0 - 0.02f, z0, 0); w.Quader(kx - 0.80f, kx - 0.14f, ky + 2.19f, ky + 2.215f, z0 - 0.02f, z0, 0); w.Rohr(new(kx - 0.24f, ky + 0.85f, z0 - 0.06f), new(kx - 0.24f, ky + 1.10f, z0 - 0.06f), 0.018f, 5); }
        if (nah)
        {
            Fahrersitz(w, new Vector3(kx, ky + 0.60f, -4.62f), Vector3.Back, nah);
            // Leitungsbündel vom Rahmen zur Kabine, mit Schellen, dazu Klemmkasten und Klimagerät
            float bx = kx + kb + 0.10f, dach = ky + 2.45f;
            for (int k = 0; k < 6; k++) using (w.Aus(k == 4 ? Farben.Rahmen : new Color(0.03f, 0.03f, 0.032f), Stoff.Gummi, 0.2f))
            {
                float o = k % 3 * 0.055f, t = k / 3 * 0.06f, tief = 0.42f + 0.04f * k;
                var a = new Vector3(bx + o, -0.12f, -4.05f - t); var b = new Vector3(bx + o, dach - 0.35f, z0 + 0.42f + t);
                w.Leitung(Enumerable.Range(0, 13).Select(j => { float u = j / 12f; return a.Lerp(b, u) + Vector3.Down * tief * 4 * u * (1 - u); }).ToList(), 0.022f, 5);
            }
            w.Quader(new Vector3(bx + 0.02f, dach - 0.50f, z0 + 0.45f), new Vector3(0.24f, 0.50f, 0.40f), 0.02f);
            using (w.Aus(Farben.Stahl, Stoff.Lack, 0.35f)) w.Quader(new Vector3(kx - 0.25f, dach + 0.17f, z0 + 0.75f), new Vector3(1.1f, 0.34f, 0.80f), 0.03f);
            using (w.Aus(Dunkel, Stoff.Matt, 0.4f)) for (int k = 0; k < 5; k++) w.Quader(new Vector3(kx - 0.25f, dach + 0.07f + k * 0.05f, z0 + 0.345f), new Vector3(0.9f, 0.02f, 0.02f), 0);
            w.Rost(new(kx - kb - 0.45f, ky + 0.05f, z0), new(kx - kb - 0.45f, ky + 0.05f, z1 - 0.9f), 0.85f, Gelb);
            using (w.Aus(Gelb, Stoff.Lack, 0.3f)) { w.Gelaender(new Vector3[] { new(kx - kb - 0.05f, ky + 0.05f, z0), new(kx - kb - 0.86f, ky + 0.05f, z0), new(kx - kb - 0.86f, ky + 0.05f, z1 - 0.9f) }, seiten: 4); if (nah) w.Leiter(new Vector3(kx - kb - 0.45f, ky + 0.05f, z0 + 0.05f), 3.4f, Vector3.Forward); }
        }
        if (nah)
        {
            // Bühne und Geländer um die Kabine, Streben zwischen den Hängern, Rammschutz mit Warnstreifen
            w.Rost(new(kx - kb - 0.88f, ky + 0.05f, z0 - 0.45f), new(kx + kb + 0.1f, ky + 0.05f, z0 - 0.45f), 0.85f, Gelb);
            using (w.Aus(Gelb, Stoff.Lack, 0.3f))
            {
                w.Gelaender(new Vector3[] { new(kx - kb - 0.86f, ky + 0.05f, z0), new(kx - kb - 0.86f, ky + 0.05f, z0 - 0.86f), new(kx + kb + 0.08f, ky + 0.05f, z0 - 0.86f), new(kx + kb + 0.08f, ky + 0.05f, z0) }, seiten: 4);
                foreach (int s in PM) { w.Rohr(new(kx + s * 0.8f, ky + 2.45f, z0 + 0.3f), new(kx + s * 0.8f, -0.05f, z1 - 0.3f), 0.035f, 5); w.Rohr(new(kx + s * 0.8f, ky + 2.45f, z1 - 0.3f), new(kx + s * 0.8f, -0.05f, z0 + 0.3f), 0.035f, 5); }
                foreach (int s in PM) w.Quader(kx + s * (kb + 0.02f), kx + s * (kb + 0.10f), ky + 0.86f, ky + 0.95f, z0 + 0.6f, z1 + 0.10f, 0);
            }
            using (w.Aus(Gelb, Stoff.Warnstreifen, 0.4f)) w.Quader(kx - kb - 0.10f, kx + kb + 0.10f, ky + 0.82f, ky + 0.99f, z1 + 0.02f, z1 + 0.10f, 0);
            // Auf und unter dem Rahmen: Schaltschränke, Spannzylinder der Seile, Puffer, Lampenleiste
            float seite = m.Art == Bauart.Einkasten ? m.TraegerX + 0.90f : m.TraegerX - 1.75f, hoch = m.Art == Bauart.Einkasten ? -1.20f : 0.42f;
            foreach (int s in PM)
            {
                using (w.Aus(Haus, Stoff.Lack, 0.4f)) { w.Quader(s * seite - 0.28f, s * seite + 0.28f, hoch, hoch + 0.95f, -0.55f, 0.55f, 0); w.Quader(s * seite - 0.24f, s * seite + 0.24f, hoch, hoch + 0.60f, 0.75f, 1.35f, 0); }
                using (w.Aus(Dunkel, Stoff.Matt, 0.4f)) for (int k = 0; k < 3; k++) w.Quader(s * (seite + 0.28f), s * (seite + 0.295f), hoch + 0.55f + k * 0.10f, hoch + 0.60f + k * 0.10f, -0.42f, 0.42f, 0);
                using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.5f)) { w.Rohr(new(s * 0.62f, -0.22f, -2.6f), new(s * 0.62f, -0.22f, -0.2f), 0.10f, 8); w.Rohr(new(s * 0.62f, -0.22f, -0.2f), new(s * 0.62f, -0.22f, 1.3f), 0.055f, 6); }
                foreach (int e in PM) { using (w.Aus(Gelb, Stoff.Warnstreifen, 0.4f)) w.Quader(s * 1.9f - 0.35f, s * 1.9f + 0.35f, -0.16f, 0.36f, e * 2.225f, e * 2.24f, 0); }
                using (w.Aus(new Color(0.03f, 0.03f, 0.032f), Stoff.Gummi, 0.3f)) for (int k = 0; k < 3; k++) w.Leitung(new Vector3[] { new(s * (seite - 0.1f + k * 0.09f), hoch + 0.05f, 0.5f), new(s * (seite - 0.1f + k * 0.09f), -0.30f, 0.7f), new(s * (1.0f + k * 0.08f), -0.42f, -0.6f), new(s * (0.9f + k * 0.08f), -0.20f, -2.4f) }, 0.024f, 4);
            }
            w.Quader(-2.1f, 2.1f, -0.42f, -0.34f, 1.86f, 1.94f, 0);
        }
        if (mittel) foreach (int s in PM) w.Scheinwerfer(new Vector3(s * 1.9f, -0.45f, 1.9f), Vector3.Down, 0.45f, 0.35f, Farben.LichtKalt, 1);
        return w;
    }

    /// <summary>Sitz mit Lehne und zwei Steuerpulten. „ort“ ist die Mitte der Sitzfläche, „blick“ die Fahrtrichtung.</summary>
    public static void Fahrersitz(Werkstueck w, Vector3 ort, Vector3 blick, bool nah)
    {
        using var _ = w.Bei(new Transform3D(Basis.LookingAt(-blick, Vector3.Up), ort)); // z zeigt nach vorn
        using var __ = w.Aus(new Color(0.13f, 0.135f, 0.145f), Stoff.Matt, 0.1f);
        float f = nah ? 0.03f : 0;
        w.Quader(new Vector3(0, -0.07f, 0.02f), new Vector3(0.50f, 0.13f, 0.50f), f);
        w.Traeger(new(0, -0.05f, -0.25f), new(0, 0.58f, -0.36f), 0.48f, 0.11f, f, Vector3.Forward);
        w.Quader(new Vector3(0, 0.70f, -0.38f), new Vector3(0.26f, 0.18f, 0.09f), f);
        w.Quader(new Vector3(0, -0.32f, 0), new Vector3(0.28f, 0.40f, 0.28f), 0);
        foreach (int s in PM) { w.Quader(new Vector3(s * 0.42f, 0.12f, 0.12f), new Vector3(0.20f, 0.12f, 0.52f), f); if (nah) w.Rohr(new(s * 0.42f, 0.16f, 0.28f), new(s * 0.42f, 0.30f, 0.30f), 0.018f, 6); }
    }

    /// <summary>Greifrahmen für 40 Fuß mit Seilflasche. Ursprung unten an den Drehzapfen.</summary>
    public static Werkstueck Greifrahmen(int stufe)
    {
        var w = new Werkstueck { Farbe = Gelb, Schmutz = 0.55f };
        bool nah = stufe == 0, mittel = nah;
        if (stufe == 2) { w.Quader(-6.1f, 6.1f, 0.0f, 0.55f, -0.75f, 0.75f, 0); w.Quader(-1.5f, 1.5f, 0.55f, 1.9f, -0.8f, 0.8f, 0); return w; }
        foreach (int s in PM) w.Quader(-2.4f, 2.4f, 0.12f, 0.62f, s * 0.40f, s * 0.80f, nah ? 0.02f : 0);
        if (mittel) foreach (float x in new[] { -2.2f, -0.8f, 0.8f, 2.2f }) w.Quader(x - 0.12f, x + 0.12f, 0.16f, 0.58f, -0.45f, 0.45f, 0);
        foreach (int s in PM)
        {
            foreach (float z in new[] { -0.6f, 0.6f }) w.Quader(s * 2.0f, s * 5.95f, 0.20f, 0.52f, z - 0.14f, z + 0.14f, 0);
            w.Quader(s * 5.80f, s * 6.10f, 0.02f, 0.40f, -1.22f, 1.22f, nah ? 0.02f : 0);
            if (!mittel) continue;
            using (w.Aus(Gelb, Stoff.Warnstreifen, 0.4f)) w.Quader(s * 6.09f, s * 6.11f, 0.05f, 0.37f, -1.18f, 1.18f, 0);
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.3f)) foreach (int z in PM) w.Rohr(new(s * 5.99f, -0.10f, z * 1.13f), new(s * 5.99f, 0.05f, z * 1.13f), 0.04f, 6);
            foreach (int z in PM) // Klappen an den Ecken weisen den Rahmen ein
            {
                w.Traeger(new(s * 5.6f, 0.22f, z * 1.26f), new(s * 5.6f, -0.42f, z * 1.31f), 0.34f, 0.035f, 0, Vector3.Back * z);
                w.Traeger(new(s * 6.14f, 0.22f, z * 0.80f), new(s * 6.19f, -0.42f, z * 0.80f), 0.34f, 0.035f, 0, Vector3.Right * s);
                if (nah) using (w.Aus(Dunkel, Stoff.Lack, 0.4f)) w.Rohr(new(s * 5.4f, 0.26f, z * 1.24f), new(s * 5.8f, 0.26f, z * 1.24f), 0.08f, 8);
            }
        }
        if (mittel) using (w.Aus(Dunkel, Stoff.Matt, 0.3f)) { w.Quader(-1.6f, -0.95f, 0.62f, 0.94f, -0.35f, 0.35f, 0); w.Quader(0.95f, 1.6f, 0.62f, 0.88f, -0.35f, 0.35f, 0); }
        // Seilflasche mit vier Rollen
        using (w.Aus(Lack, Stoff.Lack, 0.4f))
        {
            foreach (int z in PM) w.Quader(-1.55f, 1.55f, 0.95f, 1.35f, z * 0.72f - 0.10f, z * 0.72f + 0.10f, nah ? 0.02f : 0);
            if (mittel) foreach (float x in new[] { -1.45f, -0.5f, 0.5f, 1.45f }) w.Quader(x - 0.1f, x + 0.1f, 0.98f, 1.32f, -0.7f, 0.7f, 0);
            foreach (int x in PM) foreach (int z in PM) w.Quader(x * 1.45f - 0.09f, x * 1.45f + 0.09f, 0.55f, 1.0f, z * 0.6f - 0.09f, z * 0.6f + 0.09f, 0);
        }
        if (mittel) foreach (int x in PM) foreach (int z in PM)
        {
            var o = new Vector3(x * 1.25f, 1.62f, z * 0.72f);
            void Ring(float a, float b, float r, int n) => w.Rohr(o + Vector3.Right * a, o + Vector3.Right * b, r, n);
            if (!nah) { using (w.Aus(Dunkel, Stoff.Lack, 0.4f)) Ring(-0.05f, 0.05f, 0.36f, 8); continue; }
            using (w.Aus(new Color(0.34f, 0.35f, 0.36f), Stoff.Stahl, 0.5f)) { Ring(-0.055f, -0.028f, 0.36f, 18); Ring(-0.03f, 0.03f, 0.305f, 14); Ring(0.028f, 0.055f, 0.36f, 18); }
            using (w.Aus(Farben.Gelb, Stoff.Lack, 0.4f)) Ring(-0.062f, 0.062f, 0.19f, 12); // Scheibe in Farbe, darin die Nabe
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.3f)) Ring(-0.12f, 0.12f, 0.07f, 8);
            foreach (int s in PM) w.Prisma(new Vector2[] { new(-0.24f, 1.20f), new(0.24f, 1.20f), new(0.09f, 1.72f), new(-0.09f, 1.72f) }, -0.012f, 0.012f, 0, new Transform3D(new Basis(Vector3.Up, Mathf.Pi / 2), new Vector3(o.X + s * 0.095f, 0, o.Z)));
        }
        return w;
    }
}
