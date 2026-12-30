using System;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

/// <summary>
/// Terminalzugmaschine nach labor/steckbriefe/zugmaschine-mit-containeranhaenger.json (Kalmar TT612d, Buiscar HD65): 5,66 × 2,50 × 3,21 m, Radstand 3,48 m.
/// Die Formen sind in den Maßen aus R19 gezeichnet (Konstanten mit „Alt“) und werden in „Zug“ auf die belegten Maße gerückt.
/// Vorn ist +x, rechts ist +z. Ursprung am Boden in der Mitte des Fahrzeugs. Der Anhänger hat denselben Ursprung, damit beide zusammenpassen.
/// </summary>
public static class Zugmaschine
{
    public const float AchseVorn = 1.55f, AchseHinten = -1.93f, Radius = 0.525f, Sattel = AchseHinten + 0.14f, SattelHoehe = 1.22f, Ladehoehe = 1.42f, Lademitte = -6.72f;
    private const float SattelAlt = -1.45f, ArmAlt = -0.30f;
    /// <summary>Drehpunkt des Hubarms: 2,64 m lange Schwinge, die Sattelplatte sitzt an ihrem Ende.</summary>
    private static readonly Vector3 ArmLager = new(0.36f, 0.88f, 0);

    /// <summary>Rückt einen Punkt der gezeichneten Zugmaschine auf die belegten Maße.</summary>
    private static Vector3 Zug(Vector3 p) => new(
        Werkstueck.Stufe(p.X, (-2.632f, -2.83f), (-2.15f, -2.63f), (-0.72f, -1.20f), (0.05f, 0.10f), (1.50f, AchseVorn), (2.758f, 2.83f)),
        Werkstueck.Stufe(p.Y, (0, 0.02f), (1.0f, 1.02f), (1.05f, 1.068f), (3.35f, 3.21f)),
        p.Z * 0.9804f);
    private static readonly Color Kabine = new(0.86f, 0.865f, 0.85f), Dunkel = Farben.Rahmen;

    private const float ReifenA = 0.478f; // 275/70R22.5
    private static Modell? _zug, _anhaenger;
    public static Modell Modell()
    {
        if (_zug != null) return _zug;
        var m = new Modell { Id = "zugmaschine-terminal", Name = "Terminalzugmaschine", Klasse = Klasse.Fahrzeug, Vorn = Modelle.Modell.PlusXVorn, Farben = new[] { Kabine, Farben.KranRot, Dunkel }, Grenzen = (32, 130), Kleinst = (0.16f, 0.45f) };
        m.Mit("gestell", null, Vector3.Zero, s => Baue(s).Ruecke(Zug)).Lenkachse("gestell", new Vector3(AchseVorn, Radius, 0), Radius, 0.29f, 1.03f);
        m.Radsatz("achse_hinten", "gestell", new Vector3(AchseHinten, Radius, 0), Radius, 0.27f, 1.10f, 0.31f);
        m.Mit("sattelarm", "gestell", ArmLager, Sattelarm);
        m.Punkt("kupplung", "sattelarm", new Vector3(Sattel, SattelHoehe, 0) - ArmLager).Punkt("ladepunkt", "sattelarm", new Vector3(Sattel, SattelHoehe, 0) - ArmLager).Punkt("kupplung_sattelplatte", "sattelarm", new Vector3(Sattel, SattelHoehe, 0) - ArmLager);
        m.Punkt("fahrersitz", "gestell", Zug(new Vector3(1.10f, 1.93f, -0.60f))).Paar("lampe_vorn", "gestell", Zug(new Vector3(2.60f, 0.68f, 0.80f))).Paar("lampe_hinten", "gestell", Zug(new Vector3(-2.60f, 0.71f, 0.97f))).Punkt("rundumlicht", "gestell", Zug(new Vector3(1.30f, 3.29f, -0.55f)));
        return _zug = m;
    }

    public static Modell AnhaengerModell()
    {
        if (_anhaenger != null) return _anhaenger;
        var m = new Modell { Id = "containeranhaenger-40", Name = "Containeranhänger", Zweitfarbe = false, Klasse = Klasse.Fahrzeug, Vorn = Modelle.Modell.PlusXVorn, Farben = new[] { new Color(0.20f, 0.27f, 0.33f), Farben.Gelb, Farben.Weiss }, Grenzen = (32, 130), Kleinst = (0.16f, 0.45f) };
        var dreh = new Vector3(Sattel, 0, 0); // Drehpunkt am Königszapfen, dort knickt der Zug
        m.Mit("gestell", null, dreh, s => { var w = new Werkstueck(); w.Setze(Anhaenger(s), new Transform3D(Basis.Identity, -dreh)); return w; });
        for (int i = 0; i < 2; i++) m.Radsatz($"achse_{i + 1}", "gestell", new Vector3(Lademitte - 6.10f + 2.70f - i * 1.35f, ReifenA, 0) - dreh, ReifenA, 0.275f, 1.085f, 0.32f);
        m.Punkt("kupplung", "gestell", new Vector3(Sattel, SattelHoehe, 0) - dreh).Punkt("ladepunkt", "gestell", new Vector3(Lademitte, Ladehoehe, 0) - dreh).Paar("lampe_hinten", "gestell", new Vector3(Lademitte - 6.15f, Ladehoehe - 0.54f, 0.92f) - dreh);
        m.Punkt("kupplung_koenigszapfen", "gestell", new Vector3(Sattel, SattelHoehe, 0) - dreh).Punkt("ladepunkt_40ft", "gestell", new Vector3(Lademitte, Ladehoehe, 0) - dreh);
        foreach (var (n, x) in new[] { ("vorn", 3.067f), ("hinten", -3.067f) }) m.Punkt("ladepunkt_20ft_" + n, "gestell", new Vector3(Lademitte + x, Ladehoehe, 0) - dreh);
        return _anhaenger = m;
    }

    public static Werkstueck Baue(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.45f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        if (!mittel) return Fern(w);
        // ---- Rahmen
        using (w.Aus(Dunkel, Stoff.Lack, 0.8f))
        {
            foreach (int s in new[] { -1, 1 }) w.Quader(-2.52f, 2.40f, 0.60f, 0.86f, s * 0.38f, s * 0.47f, 0.01f);
            w.Rohr(new(1.50f, 0.505f, -0.9f), new(1.50f, 0.505f, 0.9f), 0.07f, 10);
            w.Rohr(new(SattelAlt, 0.505f, -0.75f), new(SattelAlt, 0.505f, 0.75f), 0.10f, 12);
            if (mittel)
            {
                using (w.Bei(new Transform3D(new Basis(Vector3.Forward, Mathf.Pi / 2), new Vector3(SattelAlt, 0.505f, 0)))) w.Drehteil(new Vector2[] { new(0, -0.24f), new(0.16f, -0.2f), new(0.24f, -0.05f), new(0.24f, 0.05f), new(0.16f, 0.2f), new(0, 0.24f) }, 16, 60);
                w.Rohr(new(0.6f, 0.62f, 0), new(SattelAlt, 0.53f, 0), 0.055f, 8);
                foreach (float x in new[] { -2.4f, -0.75f, 0.3f, 1.05f }) w.Quader(x - 0.05f, x + 0.05f, 0.62f, 0.82f, -0.38f, 0.38f, 0.01f);
                foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) w.Quader(new Vector3(1.50f, 0.62f + i * 0.022f, s * 0.43f), new Vector3(0.95f - i * 0.17f, 0.018f, 0.08f), 0);
            }
            // Stoßstange vorn mit abgeschrägten Ecken
            using (w.Bei(new Transform3D(new Basis(Vector3.Right, Mathf.Pi / 2), new Vector3(0, 0.86f, 0))))
                w.Prisma(new Vector2[] { new(2.28f, -1.24f), new(2.46f, -1.24f), new(2.62f, -1.02f), new(2.62f, 1.02f), new(2.46f, 1.24f), new(2.28f, 1.24f) }, 0, 0.46f, 0.02f);
        }
        using (w.Aus(Farben.Gelb, Stoff.Warnstreifen, 0.5f)) w.Quader(2.60f, 2.628f, 0.42f, 0.54f, -0.98f, 0.98f, 0.004f);
        foreach (int s in new[] { -1, 1 })
        {
            w.Scheinwerfer(new Vector3(2.585f, 0.68f, s * 0.80f), Vector3.Right, 0.30f, 0.15f, Farben.LichtKalt, 0.9f);
            if (mittel) w.Scheinwerfer(new Vector3(2.585f, 0.68f, s * 0.565f), Vector3.Right, 0.10f, 0.10f, Farben.LichtGelb, 0.12f);
        }
        if (!nah) using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) w.Quader(2.60f, 2.758f, 0.60f, 0.64f, -0.36f, 0.36f, 0);
        if (nah)
            using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) foreach (int s in new[] { -1, 1 }) w.Leitung(new Vector3[] { new(2.60f, 0.62f, s * 0.36f), new(2.70f, 0.62f, s * 0.36f), new(2.74f, 0.62f, s * 0.30f), new(2.70f, 0.62f, s * 0.24f), new(2.60f, 0.62f, s * 0.24f) }, 0.018f, 8);

        // ---- Kabine links: unten geschlossen, darüber Säulen und Glas
        const float zl = -1.25f, zr = 0.10f, boden = 1.05f, bruestung = 1.92f, dach = 3.06f;
        using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.35f))
        {
            w.Prisma(new Vector2[] { new(0.55f, boden), new(2.12f, boden), new(2.20f, 1.25f), new(2.20f, bruestung), new(0.55f, bruestung) }, zl, zr, 0.035f);
            Vector3 vu = new(2.17f, bruestung - 0.02f, 0), vo = new(1.97f, dach, 0), hu = new(0.585f, bruestung - 0.02f, 0), ho = new(0.615f, dach, 0);
            foreach (float z in new[] { zl + 0.04f, zr - 0.04f })
            {
                var v = Vector3.Back * z;
                w.Traeger(vu + v, vo + v, 0.075f, 0.075f, 0.015f);
                w.Traeger(hu + v, ho + v, 0.075f, 0.075f, 0.015f);
                w.Traeger(new Vector3(1.24f, bruestung - 0.02f, z), new Vector3(1.24f, dach, z), 0.06f, 0.05f, 0.01f);
                w.Quader(0.60f, 2.0f, dach - 0.06f, dach + 0.01f, z - 0.035f, z + 0.035f, 0.01f);
            }
            w.Prisma(new Vector2[] { new(0.47f, 3.04f), new(2.10f, 3.04f), new(2.14f, 3.09f), new(2.02f, 3.19f), new(0.62f, 3.21f), new(0.47f, 3.13f) }, zl - 0.045f, zr + 0.045f, 0.025f);
        }
        using (w.Aus(Werkstueck.Wahl(2), Stoff.Lack, 0.35f))
        {
            w.Quader(0.545f, 2.205f, 1.60f, 1.78f, zl - 0.004f, zl + 0.02f, 0.002f);
            w.Quader(2.18f, 2.207f, 1.60f, 1.78f, zl + 0.03f, zr - 0.03f, 0.002f);
        }
        using (w.Aus(new Color(0.42f, 0.50f, 0.50f), Stoff.Matt, 0, 1, stufe == 2 ? Blatt.Fest : Blatt.Glas))
        {
            Vector3 P(float x, float y, float z) => new(x, y, z);
            float VX(float y) => Mathf.Lerp(2.195f, 1.99f, (y - bruestung) / (dach - bruestung));
            float o = dach - 0.03f, u = bruestung;
            w.Platte(P(VX(u), u, zl + 0.05f), P(VX(u), u, zr - 0.05f), P(VX(o), o, zr - 0.05f), P(VX(o), o, zl + 0.05f), new(1.3f, 2.4f, -0.5f));
            foreach (float z in new[] { zl + 0.02f, zr - 0.02f })
            {
                w.Platte(P(1.26f, u, z), P(VX(u) - 0.05f, u, z), P(VX(o) - 0.05f, o, z), P(1.26f, o, z), new(1.3f, 2.4f, -0.5f));
                w.Platte(P(0.62f, u, z), P(1.22f, u, z), P(1.22f, o, z), P(0.64f, o, z), new(1.3f, 2.4f, -0.5f));
            }
            w.Platte(P(0.565f, u, zl + 0.05f), P(0.565f, u, zr - 0.05f), P(0.60f, o, zr - 0.05f), P(0.60f, o, zl + 0.05f), new(1.3f, 2.4f, -0.5f));
        }
        if (mittel)
        {
            // Sitz, Lenkrad und Armaturen, so weit man sie durchs Glas sieht
            using (w.Aus(new Color(0.14f, 0.145f, 0.155f), Stoff.Matt, 0.2f))
            {
                Fahrzeugteile.Lenkplatz(w, new Vector3(1.10f, 1.93f, -0.60f), nah);
                w.Quader(new Vector3(1.98f, 1.97f, -0.58f), new Vector3(0.30f, 0.16f, 1.15f), 0);
                w.Quader(new Vector3(1.88f, 2.14f, -0.12f), new Vector3(0.03f, 0.17f, 0.24f), 0.01f);
            }
            // Schiebetür hinten, Griffe, Spiegel, Wischer
            using (w.Aus(Farben.StahlDunkel, Stoff.Matt, 0.3f))
            {
                w.Quader(0.525f, 0.545f, 1.90f, 1.935f, zl, zr, 0);
                w.Quader(0.50f, 0.55f, 3.00f, 3.04f, zl - 0.02f, zr + 0.02f, 0.004f);
                w.Quader(0.52f, 0.55f, 1.12f, 3.0f, -0.93f, -0.91f, 0);
                w.Quader(0.52f, 0.55f, 1.12f, 3.0f, -0.24f, -0.22f, 0);
                foreach (int s in new[] { -1, 1 })
                {
                    float z = s < 0 ? zl : zr;
                    w.Leitung(new Vector3[] { new(2.02f, 2.92f, z), new(2.24f, 2.92f, z + s * 0.26f), new(2.24f, 2.25f, z + s * 0.26f), new(2.12f, 2.2f, z) }, 0.014f, 6);
                    w.Quader(new Vector3(2.24f, 2.62f, z + s * 0.27f), new Vector3(0.07f, 0.40f, 0.22f), 0.03f);
                    w.Quader(new Vector3(2.24f, 2.32f, z + s * 0.27f), new Vector3(0.07f, 0.16f, 0.22f), 0.03f);
                }
                foreach (float z in new[] { -0.98f, -0.42f }) w.Rohr(new(2.21f, 1.95f, z), new(2.10f, 2.55f, z + 0.28f), 0.009f, 4);
            }
            using (w.Aus(new Color(0.55f, 0.60f, 0.64f), Stoff.Stahl, 0))
                foreach (int s in new[] { -1, 1 }) { float z = (s < 0 ? zl : zr) + s * 0.27f; w.Quader(new Vector3(2.203f, 2.62f, z), new Vector3(0.004f, 0.36f, 0.18f), 0); }
            using (w.Aus(Farben.Gelb, Stoff.Lack, 0.4f))
            {
                foreach (float z in new[] { zl - 0.022f, zr + 0.03f }) w.Leitung(new Vector3[] { new(0.50f, 1.25f, z), new(0.43f, 1.30f, z), new(0.43f, 2.45f, z), new(0.50f, 2.50f, z) }, 0.017f, 6);
            }
        }
        // Beschriftung
        if (mittel)
        {
            var links = new Basis(Vector3.Up, Mathf.Pi);
            w.Schrift("T 14", new Transform3D(links, new Vector3(1.05f, 1.36f, zl - 0.004f)), 0.24f, Werkstueck.Wahl(2));
            w.Schrift("OSTKAI", new Transform3D(links, new Vector3(1.72f, 1.69f, zl - 0.006f)), 0.09f, Werkstueck.Wahl(1));
            w.Schrift("T 14", new Transform3D(new Basis(Vector3.Up, Mathf.Pi / 2), new Vector3(2.204f, 1.36f, -0.58f)), 0.20f, Werkstueck.Wahl(2));
            w.Schrift("T 14", new Transform3D(new Basis(Vector3.Up, -Mathf.Pi / 2), new Vector3(0.548f, 1.5f, -0.58f)), 0.18f, Werkstueck.Wahl(2));
        }

        // ---- Motorhaube rechts
        using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.45f))
            w.Prisma(new Vector2[] { new(0.62f, 0.98f), new(2.30f, 0.98f), new(2.36f, 1.10f), new(2.28f, 1.50f), new(2.05f, 1.62f), new(0.62f, 1.68f) }, 0.17f, 1.22f, 0.04f);
        if (mittel)
        {
            using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.4f))
            {
                w.Traeger(new(2.352f, 1.12f, 0.70f), new(2.292f, 1.47f, 0.70f), 0.82f, 0.02f, 0.004f, Vector3.Right);
                for (int i = 0; i < 6; i++) w.Quader(new Vector3(1.0f + i * 0.11f, 1.36f, 1.222f), new Vector3(0.05f, 0.28f, 0.012f), 0.003f);
            }
            if (nah) using (w.Aus(new Color(0.55f, 0.56f, 0.57f), Stoff.Stahl, 0.4f)) for (int i = 0; i < 7; i++) { float t = (i + 0.5f) / 7; w.Quader(new Vector3(Mathf.Lerp(2.368f, 2.306f, t), Mathf.Lerp(1.12f, 1.47f, t), 0.70f), new Vector3(0.012f, 0.014f, 0.80f), 0); }
            using (w.Aus(Farben.StahlDunkel, Stoff.Matt)) foreach (float x in new[] { 0.95f, 1.85f }) w.Quader(new Vector3(x, 1.57f, 1.225f), new Vector3(0.10f, 0.03f, 0.02f), 0.004f);
        }
        // Auspuff mit Hitzeschutz, Luftfilter
        using (w.Aus(new Color(0.50f, 0.50f, 0.49f), Stoff.Stahl, 0.5f))
        {
            w.Rohr(new(0.42f, 1.0f, 0.36f), new(0.42f, 2.95f, 0.36f), 0.055f, 12);
            w.Rohr(new(0.42f, 2.94f, 0.36f), new(0.33f, 3.12f, 0.36f), 0.055f, 12);
            if (mittel) w.Rohr(new(0.42f, 1.35f, 0.36f), new(0.42f, 2.45f, 0.36f), 0.095f, 14, fase: 0.01f);
        }
        using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.5f))
        {
            w.Rohr(new(0.40f, 1.32f, 0.86f), new(0.40f, 1.86f, 0.86f), 0.15f, 16, fase: 0.02f);
            if (nah) { for (int i = 0; i < 12; i++) w.Quader(new Vector3(0.42f + 0.096f * Mathf.Cos(-1.2f), 1.42f + i * 0.085f, 0.36f + 0.0f), new Vector3(0.14f, 0.03f, 0.10f), 0.004f); w.Rohr(new(0.40f, 1.86f, 0.86f), new(0.40f, 1.98f, 0.86f), 0.09f, 12); }
        }
        // ---- Tank rechts, Batteriekasten und Stufen links, Podest hinter der Kabine
        using (w.Aus(new Color(0.62f, 0.63f, 0.63f), Stoff.Stahl, 0.7f)) w.Rohr(new(-0.62f, 0.70f, 0.90f), new(0.62f, 0.70f, 0.90f), 0.275f, 24, fase: 0.03f);
        using (w.Aus(Farben.Schwarz, Stoff.Matt, 0.5f)) if (mittel) foreach (float x in new[] { -0.40f, 0.40f }) w.Rohr(new(x - 0.025f, 0.70f, 0.90f), new(x + 0.025f, 0.70f, 0.90f), 0.282f, 24);
        using (w.Aus(Dunkel, Stoff.Lack, 0.8f))
        {
            w.Quader(-0.60f, 0.10f, 0.45f, 0.90f, -1.18f, -0.62f, 0.02f);
            if (mittel)
            {
                w.Quader(0.16f, 0.72f, 0.42f, 0.46f, -1.22f, -0.86f, 0.006f);
                w.Quader(0.16f, 0.72f, 0.72f, 0.76f, -1.22f, -0.82f, 0.006f);
                foreach (float x in new[] { 0.16f, 0.72f }) w.Quader(x - 0.02f, x + 0.02f, 0.42f, 1.0f, -1.20f, -0.88f, 0.004f);
            }
            // Kotflügel vorn und hinten
            foreach (int s in new[] { -1, 1 })
            {
                Fahrzeugteile.Kotfluegel(w, new Vector3(1.50f, 0.505f, s * 1.05f), 0.40f, 0.57f, nah ? 10 : mittel ? 5 : 3, 0.12f, 0.88f);
                if (mittel) w.Quader(SattelAlt - 0.70f, SattelAlt - 0.68f, 0.28f, 0.92f, s * 0.68f, s * 1.26f, 0.003f);
            }
        }
        using (w.Aus(Dunkel)) w.Quader(-0.55f, 0.52f, 0.95f, 1.0f, -1.2f, 0.1f, 0);
        if (mittel)
        {
            using (w.Aus(Farben.Gelb, Stoff.Lack, 0.6f)) foreach (int s in new[] { -1, 1 }) w.Rohr(new(-0.45f, 0.50f, s * 0.20f), new(-0.80f, 0.76f, s * 0.20f), 0.05f, 12);
            // Luft- und Stromleitungen zum Anhänger
            Color[] farben = { new(0.60f, 0.08f, 0.06f), new(0.80f, 0.62f, 0.06f), Farben.Schwarz };
            for (int i = 0; i < 3; i++)
                using (w.Aus(farben[i], Stoff.Matt, 0.2f))
                {
                    int punkte = nah ? 64 : 6;
                    w.Leitung(Enumerable.Range(0, punkte + 1).Select(k =>
                    {
                        float t = k / (float)punkte;
                        var p = new Vector3(0.50f, 1.72f, -0.10f + i * 0.09f).Lerp(new Vector3(-0.42f, 1.36f, -0.20f + i * 0.20f), t) + Vector3.Down * (0.36f * 4 * t * (1 - t));
                        float a = nah ? t * Mathf.Tau * 9 : 0, r = nah ? 0.032f * Mathf.Min(1, 8 * Mathf.Min(t, 1 - t)) : 0;
                        return p + new Vector3(0, Mathf.Cos(a) * r, Mathf.Sin(a) * r);
                    }).ToList(), nah ? 0.008f : 0.012f, 3);
                }
        }
        // ---- Heck: Warnstreifen und Rückleuchten
        using (w.Aus(Dunkel, Stoff.Lack, 0.8f)) w.Quader(-2.62f, -2.50f, 0.58f, 0.84f, -1.22f, 1.22f, 0.02f);
        using (w.Aus(Farben.Gelb, Stoff.Warnstreifen, 0.5f)) w.Quader(-2.628f, -2.61f, 0.61f, 0.81f, -0.72f, 0.72f, 0.003f);
        foreach (int s in new[] { -1, 1 }) using (w.Aus(Farben.LichtRot, Stoff.Leuchte, 0, 0.16f)) w.Quader(-2.632f, -2.61f, 0.65f, 0.77f, s * 0.80f, s * 1.14f, 0.006f);
        // ---- Dach: Rundumleuchte, Arbeitsscheinwerfer nach hinten
        using (w.Aus(Farben.Schwarz, Stoff.Matt)) w.Rohr(new(1.30f, 3.19f, -0.55f), new(1.30f, 3.23f, -0.55f), 0.075f, 12);
        using (w.Aus(Farben.LichtGelb, Stoff.Leuchte, 0, 0)) w.Rohr(new(1.30f, 3.23f, -0.55f), new(1.30f, 3.35f, -0.55f), 0.058f, 14, 0.045f);
        foreach (float z in new[] { -1.05f, -0.10f }) w.Scheinwerfer(new Vector3(0.52f, 3.27f, z), new Vector3(-1, -0.55f, 0), 0.16f, 0.12f, Farben.LichtKalt, 0.7f);
        return w;
    }

    private static Werkstueck Fern(Werkstueck w)
    {
        using (w.Aus(Dunkel, Stoff.Lack, 0.8f))
        {
            w.Quader(-2.52f, 2.40f, 0.60f, 0.86f, -0.45f, 0.45f, 0);
            w.Quader(2.28f, 2.62f, 0.40f, 0.86f, -1.24f, 1.24f, 0);
            w.Quader(-0.60f, 0.52f, 0.45f, 1.0f, -1.18f, 1.17f, 0);
            foreach (int s in new[] { -1, 1 }) { float z = s < 0 ? -1.25f : 0.10f; w.Quader(new Vector3(2.24f, 2.50f, z + s * 0.27f), new Vector3(0.07f, 0.60f, 0.22f), 0); }
        }
        using (w.Aus(Werkstueck.Wahl(1), Stoff.Lack, 0.4f))
        {
            w.Quader(0.55f, 2.20f, 1.05f, 1.92f, -1.25f, 0.10f, 0); w.Quader(0.62f, 2.30f, 0.98f, 1.62f, 0.17f, 1.22f, 0);
            w.Quader(0.47f, 2.14f, 3.04f, 3.20f, -1.295f, 0.145f, 0);
        }
        using (w.Aus(Fahrzeugteile.Scheibe, Stoff.Matt, 0)) w.Prisma(new Vector2[] { new(0.58f, 1.92f), new(2.17f, 1.92f), new(1.98f, 3.04f), new(0.61f, 3.04f) }, -1.22f, 0.07f, 0);
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) w.Quader(0.33f, 0.47f, 1.0f, 3.1f, 0.30f, 0.42f, 0);
        foreach (int s in new[] { -1, 1 }) { Fahrzeugteile.Leuchte(w, new Vector3(2.60f, 0.68f, s * 0.80f), new Vector3(0.05f, 0.15f, 0.30f), Farben.LichtKalt, 0.9f); Fahrzeugteile.Leuchte(w, new Vector3(-2.60f, 0.71f, s * 0.97f), new Vector3(0.05f, 0.12f, 0.34f), Farben.LichtRot, 0.16f); }
        using (w.Aus(Farben.LichtGelb, Stoff.Leuchte, 0, 0)) w.Quader(new Vector3(1.30f, 3.27f, -0.55f), new Vector3(0.12f, 0.16f, 0.46f), 0);
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) { w.Quader(2.60f, 2.758f, 0.60f, 0.64f, -0.36f, 0.36f, 0); w.Quader(-2.632f, -2.50f, 0.62f, 0.80f, -0.45f, 0.45f, 0); }
        return w;
    }

    /// <summary>Hebbare Sattelplatte. Drehpunkt ist die Lagerung des Hubarms am Rahmen.</summary>
    private static Werkstueck Sattelarm(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.45f };
        bool mittel = stufe <= 1;
        using var _ = w.Bei(-ArmLager.X, -ArmLager.Y, 0);
        using (w.Aus(Dunkel, Stoff.Lack, 0.8f))
        {
            foreach (int s in new[] { -1, 1 }) w.Traeger(new(ArmLager.X, ArmLager.Y, s * 0.30f), new(Sattel, 1.05f, s * 0.30f), 0.10f, 0.16f, 0.015f);
            w.Quader(new Vector3(Sattel, 1.08f, 0), new Vector3(0.30f, 0.10f, 0.86f), 0.02f);
            if (mittel) w.Quader(new Vector3(-0.70f, 0.97f, 0), new Vector3(0.12f, 0.12f, 0.55f), 0.01f);
        }
        using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.7f))
        {
            const float q = 1.05f / 0.92f; // Plattenbreite 1,05 m
            using (w.Bei(new Transform3D(new Basis(Vector3.Right, -Mathf.Pi / 2), new Vector3(0, SattelHoehe - 0.055f, 0))))
                w.Prisma(new Vector2[] { new(Sattel + 0.42f, -0.22f * q), new(Sattel + 0.42f, 0.22f * q), new(Sattel + 0.26f, 0.42f * q), new(Sattel - 0.15f, 0.46f * q), new(Sattel - 0.60f, 0.38f * q), new(Sattel - 0.64f, 0.28f * q), new(Sattel - 0.05f, 0.045f), new(Sattel - 0.05f, -0.045f), new(Sattel - 0.64f, -0.28f * q), new(Sattel - 0.60f, -0.38f * q), new(Sattel - 0.15f, -0.46f * q), new(Sattel + 0.26f, -0.42f * q) }, 0, 0.05f, 0.012f);
            if (mittel) foreach (int s in new[] { -1, 1 }) w.Rohr(new(-0.78f, 0.74f, s * 0.20f), new(-1.36f, 1.01f, s * 0.20f), 0.03f, 10);
        }
        return w;
    }

    /// <summary>Containeranhänger für 40 Fuß, zwei Achsen, mit schrägen Führungen, die den Container beim Absetzen einweisen.</summary>
    public static Werkstueck Anhaenger(int stufe)
    {
        var w = new Werkstueck { Schmutz = 0.7f };
        bool nah = stufe == 0, mittel = stufe <= 1;
        var lack = Werkstueck.Wahl(1);
        float vorn = Lademitte + 6.10f, hinten = Lademitte - 6.10f, o = Ladehoehe;
        using (w.Aus(lack, Stoff.Lack, 0.7f))
        {
            foreach (int s in new[] { -1, 1 })
            {
                float z = s * 0.85f; // Hauptträger 1,70 m auseinander
                if (!mittel) { w.Quader(hinten, vorn, 1.03f, o - 0.02f, z - 0.09f, z + 0.09f, 0); continue; }
                w.DoppelT(new(vorn, o - 0.11f, z), new(-2.75f, o - 0.11f, z), 0.17f, 0.18f, 0.02f);
                w.Prisma(new Vector2[] { new(-2.72f, o - 0.02f), new(-2.72f, o - 0.20f), new(-3.35f, o - 0.40f), new(-3.35f, o - 0.02f) }, z - 0.012f, z + 0.012f, 0);
                w.DoppelT(new(-3.33f, o - 0.21f, z), new(hinten, o - 0.21f, z), 0.18f, 0.38f, 0.02f);
                w.Traeger(new(-2.72f, o - 0.20f, z), new(-3.35f, o - 0.40f, z), 0.17f, 0.02f, 0);
            }
            // Querträger mit Auslegern
            int n = mittel ? 9 : 0;
            for (int i = 1; i < n; i++)
            {
                float x = Mathf.Lerp(vorn, hinten, (float)i / n);
                w.Quader(x - 0.04f, x + 0.04f, o - 0.15f, o - 0.04f, -1.17f, 1.17f, 0.006f);
            }
            foreach (float x in new[] { vorn - 0.10f, hinten + 0.10f }) w.Quader(x - 0.12f, x + 0.12f, o - 0.18f, o, -1.225f, 1.225f, 0.015f);
            foreach (int s in new[] { -1, 1 }) w.Quader(hinten + 0.2f, vorn - 0.2f, o - 0.15f, o - 0.05f, s * 1.17f, s * 1.21f, 0.006f);
            w.Quader(Sattel - 0.5f, Sattel + 0.55f, o - 0.205f, o - 0.185f, -0.85f, 0.85f, 0.004f); // Aufliegeplatte
            // Starre V-Stützen: Abgesenkt steht der Anhänger darauf, angehoben sind die Füße 13 cm frei
            foreach (int s in new[] { -1, 1 })
            {
                foreach (float x in new[] { -3.10f, -4.10f }) w.Traeger(new(x, o - 0.36f, s * 0.85f), new(-3.60f, 0.17f, s * 0.85f), 0.13f, 0.13f, mittel ? 0.01f : 0);
                w.Quader(-3.80f, -3.40f, 0.13f, 0.17f, s * 0.70f, s * 1.0f, mittel ? 0.008f : 0);
                if (mittel) w.Traeger(new(-3.60f, 0.42f, s * 0.80f), new(-3.60f, o - 0.14f, 0), 0.08f, 0.08f, 0.006f);
            }
        }
        // Führungen: außen nach oben aufgeweitet, gelb, damit der Kranfahrer sie sieht
        using (w.Aus(Farben.Gelb, Stoff.Lack, 0.7f))
        {
            if (!mittel) foreach (int s in new[] { -1, 1 }) foreach (float x in new[] { vorn - 0.55f, hinten + 0.55f }) w.Traeger(new(x, o + 0.09f, s * 1.255f), new(x, o + 0.34f, s * 1.40f), 0.60f, 0.018f, 0, Vector3.Back * s);
            if (!mittel) foreach (int s in new[] { -1, 1 }) foreach (int a in new[] { -1, 1 }) { float x = a > 0 ? vorn + 0.03f : hinten - 0.03f; w.Traeger(new(x, o + 0.09f, s * 0.80f), new(x + a * 0.112f, o + 0.32f, s * 0.80f), 0.60f, 0.018f, 0, Vector3.Right * a); }
            if (mittel) foreach (int s in new[] { -1, 1 })
                foreach (float x in new[] { vorn - 0.55f, Lademitte + 1.6f, Lademitte - 1.6f, hinten + 0.55f })
                {
                    w.Quader(x - 0.16f, x + 0.16f, o - 0.15f, o + 0.10f, s * 1.245f, s * 1.265f, 0.004f);
                    w.Traeger(new(x, o + 0.09f, s * 1.255f), new(x, o + 0.34f, s * 1.40f), 0.32f, 0.018f, 0, Vector3.Back * s);
                    if (nah) foreach (float d in new[] { -0.13f, 0.13f }) w.Traeger(new(x + d, o - 0.06f, s * 1.28f), new(x + d, o + 0.28f, s * 1.385f), 0.012f, 0.05f, 0, Vector3.Back * s);
                }
            if (mittel) foreach (float x in new[] { vorn + 0.03f, hinten - 0.03f })
                foreach (int s in new[] { -1, 1 })
                {
                    float a = x > Lademitte ? 1 : -1;
                    w.Quader(x - 0.012f, x + 0.012f, o - 0.12f, o + 0.10f, s * 0.62f, s * 0.98f, 0.004f);
                    w.Traeger(new(x, o + 0.09f, s * 0.80f), new(x + a * 0.112f, o + 0.32f, s * 0.80f), 0.36f, 0.018f, 0, Vector3.Right * a);
                }
        }
        // Achsen
        foreach (float x in new[] { hinten + 1.35f, hinten + 2.70f })
            if (mittel) using (w.Aus(Farben.Schwarz, Stoff.Lack, 0.8f)) foreach (int s in new[] { -1, 1 })
            {
                for (int i = 0; i < (nah ? 4 : 1); i++) w.Quader(new Vector3(x, 0.62f + i * 0.02f, s * 0.47f), new Vector3(1.05f - i * 0.2f, 0.017f, 0.09f), 0);
                foreach (float d in new[] { -0.55f, 0.55f }) w.Quader(new Vector3(x + d, 0.90f, s * 0.49f), new Vector3(0.10f, 0.52f, 0.12f), 0);
                if (nah) w.Rohr(new(x + 0.22f, 0.72f, 0.2f), new(x + 0.42f, 0.72f, 0.2f), 0.09f, 10);
            }
        // Heck: Querbalken, Leuchten, Warntafel, Nummer
        using (w.Aus(Farben.Gelb, Stoff.Warnstreifen, 0.5f)) w.Quader(hinten - 0.05f, hinten - 0.02f, o - 0.44f, o - 0.24f, -1.2f, 1.2f, 0.004f);
        using (w.Aus(lack, Stoff.Lack, 0.7f)) w.Quader(hinten - 0.02f, hinten + 0.08f, o - 0.46f, o - 0.18f, -1.22f, 1.22f, 0.01f);
        foreach (int s in new[] { -1, 1 })
        {
            using (w.Aus(Farben.LichtRot, Stoff.Leuchte, 0, 0.16f)) w.Quader(hinten - 0.06f, hinten - 0.03f, o - 0.60f, o - 0.48f, s * 0.75f, s * 1.10f, 0.006f);
            if (mittel) using (w.Aus(Farben.LichtGelb, Stoff.Leuchte, 0, 0.06f)) for (float x = vorn - 1.5f; x > hinten + 1; x -= 2.4f) w.Quader(new Vector3(x, o - 0.10f, s * 1.215f), new Vector3(0.10f, 0.045f, 0.012f), 0.003f);
        }
        if (mittel)
            foreach (int s in new[] { -1, 1 }) w.Schrift("A 207", new Transform3D(new Basis(Vector3.Up, s > 0 ? 0 : Mathf.Pi), new Vector3(Lademitte, o - 0.23f, s * 0.95f)), 0.22f, Farben.Weiss);
        // Twistlocks
        if (nah) using (w.Aus(Farben.StahlDunkel, Stoff.Stahl, 0.4f)) foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) w.Rohr(new(Lademitte + a * 5.99f, o, b * 1.13f), new(Lademitte + a * 5.99f, o + 0.05f, b * 1.13f), 0.035f, 8, 0.02f);
        return w;
    }
}
