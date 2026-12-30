using System;
using System.Collections.Generic;
using Godot;
using Portsim.Simulation;
using Container = Portsim.Simulation.Container;

namespace Portsim.Bild;

/// <summary>Ort und Drehung. Zwei davon lassen sich mischen.</summary>
internal readonly record struct Stand(Vector3 Ort, Quaternion Dreh)
{
    public Transform3D Lage => new(new Basis(Dreh), Ort);
    public Stand Mische(Stand zu, float t) => new(Ort.Lerp(zu.Ort, t), Dreh.Slerp(zu.Dreh, t).Normalized());
    public Vector3 Punkt(Vector3 lokal) => Ort + Dreh * lokal;
}

/// <summary>
/// Wo zu einem Takt alles steht, in Metern im Bild. Zwischen zwei solchen Haltungen wird gemischt, damit sich alles flüssig bewegt.
/// Rechnet nur aus der Simulation nach außen, nie zurück.
/// </summary>
internal sealed class Haltung
{
    public const float Kopf = 1.35f; // Containerboden auf dem Fahrzeug über der Straße
    private const float Fahrhoehe = 1.6f, Boden = Hafen.Kaihoehe / 1000f, Hoch = Container.Hoehe / 1000f;

    public readonly Dictionary<int, (Stand Kopf, Stand Anhaenger)> Fahrzeuge = new();
    public readonly Dictionary<int, Stand> Schiffe = new();
    public readonly Dictionary<int, Stand> Kisten = new();
    // Geräte sind unter der Nummer ihres Bauwerks zu finden, der Radlader unter der seiner Halde. Die bleibt beim Umbauen gleich.
    /// <summary>Je Stapler: Stand, Ausladung und Höhe der Unterkante des Containers über dem Boden.</summary>
    public readonly Dictionary<int, (Stand Stand, float Aus, float Hoch)> Stapler = new();
    /// <summary>Winkel gegen die Kaikante (gegen den Uhrzeiger), Ausladung, Höhe der Unterkante der Last über Wasser und wie weit ein Greifer offen ist. Dazu, wo der Kran am Kai gerade steht.</summary>
    public readonly Dictionary<int, (float Winkel, float Aus, float Hoch, float Offen, Vector3 Ort)> Krane = new();
    /// <summary>Je Radlader: Stand, Hub des Arms und Neigung der Schaufel von -1 (angekippt) bis 1 (ausgekippt).</summary>
    public readonly Dictionary<int, (Stand Stand, float Hub, float Kipp)> Lader = new();

    private static Quaternion Blick(Vector3 richtung)
    {
        if (richtung.LengthSquared() < 1e-6f) return Quaternion.Identity;
        return Basis.LookingAt(richtung, Vector3.Up).GetRotationQuaternion();
    }

    private static float Sanft(float von, float bis, float t) => Mathf.SmoothStep(von, bis, t);

    public void Erfasse(Welt welt)
    {
        Fahrzeuge.Clear();
        Schiffe.Clear();
        Kisten.Clear();
        Krane.Clear();
        Stapler.Clear();
        Lader.Clear();
        if (welt.Hafen is not { } h) return;
        var k = welt.Karte;
        foreach (var f in h.Verkehr.Fahrzeuge) Fahrzeuge[f.Id] = Fahrzeug(k, h, f);
        foreach (var s in h.Schiffe) Schiffe[s.Id] = Schiff(k, h, s);
        for (int i = 0; i < h.Krane.Count; i++) Krane[h.Plan.Krane[i].Werk] = Kranhaltung(k, h, h.Krane[i], h.Plan.Krane[i]);
        for (int i = 0; i < h.Radlader.Count; i++) Lader[h.Plan.Halden[i].Werk] = Laderhaltung(k, h.Plan, h.Plan.Halden[i].Achse, h.Radlader[i]);
        for (int i = 0; i < h.Stapler.Count; i++) Stapler[h.Plan.Stapler[i].Werk] = Staplerhaltung(k, h, h.Stapler[i]);

        foreach (var c in h.Container)
        {
            Kisten[c.Id] = c.Ort switch
            {
                Ort.Schiff => AufSchiff(h, Schiffe[c.Halter], c),
                Ort.Kran => AmHaken(h.Plan.Krane[Kranvon(h, c.Id)], Krane[h.Plan.Krane[Kranvon(h, c.Id)].Werk]),
                Ort.Fahrzeug => AufFahrzeug(h, h.Verkehr.Finde(c.Halter)!, Fahrzeuge[c.Halter].Anhaenger),
                Ort.Lager => ImLager(k, h.Plan.Bloecke[c.Halter], c.Bucht, c.Reihe, c.Lage),
                _ => AmGreifer(Stapler[h.Plan.Stapler[c.Halter].Werk]),
            };
        }
        // Beim Aufnehmen hängt er schon am Gerät, bevor die Bewegung zu Ende ist, beim Absetzen steht er schon vorher
        foreach (var s in h.Stapler)
        {
            if (s.Container == 0 || s.Dauer == 0) continue;
            float t = (float)s.Ms / s.Dauer;
            if (s.Phase == Staplerphase.Aufnehmen && t > 0.5f) Kisten[s.Container] = AmGreifer(Stapler[h.Plan.Stapler[s.Nr].Werk]);
            if (s.Phase == Staplerphase.Absetzen && t > 0.5f)
                Kisten[s.Container] = s.Setzt.Bucht >= 0
                    ? ImLager(k, h.Plan.Bloecke[s.Block], s.Setzt.Bucht, s.Setzt.Reihe, h.Hoehe(s.Block, s.Setzt.Bucht, s.Setzt.Reihe))
                    : AufFahrzeug(h, h.Verkehr.Finde(s.Fahrzeug)!, Fahrzeuge[s.Fahrzeug].Anhaenger);
        }
    }

    private static int Kranvon(Hafen h, int container)
    {
        foreach (var k in h.Krane) if (k.Container == container) return k.Nr;
        return 0;
    }

    // ------------------------------------------------------------- Fahrzeuge

    /// <summary>Von der Spitze zur Vorderachse, weiter zur Hinterachse, zum Königszapfen und von dort zur Achse des Anhängers.</summary>
    public static (float Vorn, float Hinten, float Zapfen, float Achse) Masse(Fahrzeugart art) => art.Eigen ? (1.2f, 3.2f, 3.0f, 8.9f) : (1.42f, 3.7f, 3.6f, 8.6f);

    /// <summary>Punkt auf dem gefahrenen Weg, so viele Meter hinter der Spitze.</summary>
    private static Vector3 Dahinter(Karte k, Hafen h, Fahrzeug f, float meter)
    {
        var v = h.Verkehr;
        var (spur, s) = v.Dahinter(f, (int)(meter * 1000));
        var l = v.Netz.Spuren[spur].Linie;
        var (x, y) = l.Ort(Math.Max(0, s));
        if (s < 0) // noch nicht ganz auf der Karte
        {
            var (dx, dy) = l.Richtung(0);
            x += (int)((long)dx * s / 1000);
            y += (int)((long)dy * s / 1000);
        }
        return k.Grund(h.Plan, x, y, 0.05f);
    }

    private static (Stand, Stand) Fahrzeug(Karte k, Hafen h, Fahrzeug f)
    {
        var (vorn, hinten, zapfen, achse) = Masse(h.Verkehr.Arten[f.Art]);
        Vector3 a = Dahinter(k, h, f, vorn), b = Dahinter(k, h, f, vorn + hinten);
        var kopf = new Stand(a, Blick(a - b));
        Vector3 z = kopf.Punkt(new Vector3(0, 0, zapfen)), e = Dahinter(k, h, f, vorn + zapfen + achse);
        return (kopf, new Stand(z, Blick(z - e)));
    }

    /// <summary>Mitte der Ladung hinter dem Königszapfen.</summary>
    public static float Ladung(Hafen h, int art)
    {
        var (vorn, _, zapfen, _) = Masse(h.Verkehr.Arten[art]);
        return h.Verkehr.Arten[art].Mitte / 1000f - vorn - zapfen;
    }

    private static readonly Quaternion Laengs = new(Vector3.Up, Mathf.Pi / 2); // Container liegen längs in X, Fahrzeuge fahren nach -Z

    private static Stand AufFahrzeug(Hafen h, Fahrzeug f, Stand anhaenger) =>
        new(anhaenger.Punkt(new Vector3(0, Kopf - 0.05f + Hoch / 2, Ladung(h, f.Art))), anhaenger.Dreh * Laengs);

    // ---------------------------------------------------------------- Schiff

    private static Stand Schiff(Karte k, Hafen h, Schiff s)
    {
        if (h.Platz(s) is not { } p)
        {
            var (ort, richtung) = h.AufSee(s, s.Stelle);
            return new Stand(k.Ort(ort, 0), Blick(new Vector3(richtung.Dx, 0, -richtung.Dy)));
        }
        var liegt = k.Ort(h.Liegeort(s), 0);
        var bug = Blick(new Vector3(p.Bug.Ex, 0, -p.Bug.Ey));
        if (s.Phase is Schiffsphase.Einlauf or Schiffsphase.Auslauf)
        {
            var l = s.Phase == Schiffsphase.Einlauf ? p.Einlauf : p.Auslauf;
            return new Stand(Auf(k, l, s.Stelle), Blick(Auf(k, l, s.Stelle + 40_000) - Auf(k, l, s.Stelle - 40_000)));
        }
        if (s.Phase is not (Schiffsphase.Heran or Schiffsphase.Ablegen)) return new Stand(liegt, bug);
        var linie = s.Phase == Schiffsphase.Heran ? Auf(k, p.Einlauf, p.Davor + s.Liegt) : Auf(k, p.Auslauf, s.Liegt);
        float t = Sanft(0, 1, (float)s.Ms / Hafen.SeitwaertsMs);
        return new Stand(s.Phase == Schiffsphase.Heran ? linie.Lerp(liegt, t) : liegt.Lerp(linie, t), bug);
    }

    /// <summary>Stelle auf dem Schiffsweg, vor dem Anfang und hinter dem Ende geradeaus weiter.</summary>
    private static Vector3 Auf(Karte k, Linie l, int s)
    {
        var (x, y) = l.Ort(s);
        int zuviel = s < 0 ? s : Math.Max(0, s - l.Laenge);
        if (zuviel == 0) return k.Ort(x, y, 0);
        var (dx, dy) = l.Richtung(s < 0 ? 0 : l.Laenge);
        return k.Ort(x + (long)dx * zuviel / 1000, y + (long)dy * zuviel / 1000, 0);
    }

    private static Vector3 Stellplatz(Hafen h, int bucht, int reihe, int lage) => new(
        (reihe - (h.Vorgaben.SchiffReihen - 1) / 2f) * Hafen.SchiffReihe / 1000f, Hafen.SchiffLageHoehe(lage) / 1000f + Hoch / 2, -(h.Vorgaben.SchiffErsteBucht + bucht * h.Vorgaben.SchiffBuchtabstand) / 1000f);

    private static Stand AufSchiff(Hafen h, Stand schiff, Container c) => new(schiff.Punkt(Stellplatz(h, c.Bucht, c.Reihe, c.Lage)), schiff.Dreh * Laengs);

    // ------------------------------------------------------------------ Kran

    private static (float, float, float, float, Vector3) Kranhaltung(Karte k, Hafen h, Kran kr, Kranplatz p)
    {
        var hier = h.Kranort(kr.Nr);
        (float W, float R) Zu(int x, int y)
        {
            // Gegen die Kaikante gerechnet: Das Land liegt immer links, der Schwenk geht immer vorn herum
            var (hx, hy) = p.Achse.Hier((long)x - hier.X, (long)y - hier.Y);
            float dx = hx / 1000f, dy = hy / 1000f;
            return (Mathf.Atan2(dy, dx), Mathf.Sqrt(dx * dx + dy * dy));
        }
        var land = Zu(kr.Landpunkt.X, kr.Landpunkt.Y);
        var schiff = Zu(kr.Schiffspunkt.X, kr.Schiffspunkt.Y);
        float oben = (Hafen.Hakenhoehe - h.Lasthoehe(kr.Nr)) / 1000f, fahrzeug = p.Greifer ? kr.Landpunkt.Hoehe / 1000f : Boden + Kopf;
        float unten = kr.Schiffspunkt.Hoehe / 1000f - (p.Greifer ? 0.7f : 0), t = kr.Dauer == 0 ? 1 : Sanft(0, 1, Mathf.Clamp((float)kr.Ms / kr.Dauer, 0, 1));
        (float, float, float) Schwenk(float s) => (Mathf.Lerp(land.W, schiff.W, s), Mathf.Lerp(land.R, schiff.R, s), oben);
        float offen = kr.Phase switch { Kranphase.Greifen => 1 - t, Kranphase.Loesen => t, Kranphase.HebenSchiff or Kranphase.ZumLand or Kranphase.UeberFahrzeug or Kranphase.SenkenLand => 0, _ => 1 };
        var (w, r, hoch) = kr.Phase switch
        {
            Kranphase.ZumSchiff => Schwenk(t),
            Kranphase.SenkenSchiff => (schiff.W, schiff.R, Mathf.Lerp(oben, unten, t)),
            Kranphase.Greifen => (schiff.W, schiff.R, unten),
            Kranphase.HebenSchiff => (schiff.W, schiff.R, Mathf.Lerp(unten, oben, t)),
            Kranphase.ZumLand => Schwenk(1 - t),
            Kranphase.SenkenLand => (land.W, land.R, Mathf.Lerp(oben, fahrzeug, t)),
            Kranphase.Loesen => (land.W, land.R, fahrzeug),
            Kranphase.HebenLand => (land.W, land.R, Mathf.Lerp(fahrzeug, oben, t)),
            _ => (land.W, land.R, oben),
        };
        return (w, r, hoch, offen, k.Ort(hier, 0));
    }

    public static Stand AmHaken(Kranplatz p, (float Winkel, float Aus, float Hoch, float Offen, Vector3 Ort) kran)
    {
        float w = kran.Winkel + p.Achse.Winkel();
        return new Stand(kran.Ort + new Vector3(Mathf.Cos(w) * kran.Aus, kran.Hoch + Hoch / 2, -Mathf.Sin(w) * kran.Aus), p.Achse.Dreh());
    }

    // -------------------------------------------------------------- Radlader

    /// <summary>
    /// Zwischen Halde und Lkw fährt er ein V: rückwärts im Bogen weg, vorwärts im Bogen zum Ziel. Im Koordinatenkreuz der Halde liegt der Kies unten, der Lkw steht oben.
    /// </summary>
    private static (Stand, float, float) Laderhaltung(Karte k, Hafenplan plan, Achse achse, Radlader r)
    {
        float t = r.Dauer == 0 ? 1 : Mathf.Clamp((float)r.Ms / r.Dauer, 0, 1);
        Vector2 a = new(r.Von.X / 1000f, r.Von.Y / 1000f), b = new(r.Nach.X / 1000f, r.Nach.Y / 1000f);
        Stand Bild(Vector2 p, Vector2 richtung) => Steht(k, plan, achse, p.X, p.Y, richtung.X, richtung.Y);
        switch (r.Phase)
        {
            case Laderphase.ZurHalde or Laderphase.ZumLkw:
                float hin = r.Phase == Laderphase.ZumLkw ? 1 : -1, quer = b.X >= a.X ? 1 : -1; // hin 1: von der Halde zum Lkw
                bool voll = hin > 0;
                float hub = voll ? Mathf.Lerp(0.12f, 1, Sanft(0.45f, 0.95f, t)) : Mathf.Lerp(1, 0, Sanft(0.05f, 0.6f, t)), kipp = voll ? -1 : Mathf.Lerp(-0.4f, 0, Sanft(0.1f, 0.6f, t));
                float bogen = (b.Y - a.Y) * hin / 2;
                if (bogen < 1) return (Bild(a.Lerp(b, Sanft(0, 1, t)), new Vector2(0, -hin)), 0, 0); // nur ein Stück an der Halde entlang
                float zurueck = bogen * Mathf.Pi / 2, vor = zurueck + Mathf.Abs(b.X - a.X), wende = zurueck / (zurueck + vor);
                if (t < wende)
                {
                    float w = Sanft(0, 1, t / wende) * Mathf.Pi / 2;
                    return (Bild(a + new Vector2(-quer * bogen * (1 - Mathf.Cos(w)), hin * bogen * Mathf.Sin(w)), new Vector2(quer * Mathf.Sin(w), -hin * Mathf.Cos(w))), hub, kipp);
                }
                float weg = Sanft(0, 1, (t - wende) / (1 - wende)) * vor, gerade = vor - zurueck;
                Vector2 ab = a + new Vector2(-quer * bogen, hin * bogen);
                if (weg < gerade) return (Bild(ab + new Vector2(quer * weg, 0), new Vector2(quer, 0)), hub, kipp);
                float v = (weg - gerade) / bogen;
                return (Bild(new Vector2(b.X - quer * bogen * (1 - Mathf.Sin(v)), b.Y - hin * bogen * Mathf.Cos(v)), new Vector2(quer * Mathf.Cos(v), hin * Mathf.Sin(v))), hub, kipp);
            case Laderphase.Aufnehmen:
                float rein = 2.2f * Sanft(0, 0.55f, t) * (1 - Sanft(0.75f, 1, t));
                return (Bild(a - new Vector2(0, rein), new Vector2(0, -1)), 0.12f * Sanft(0.45f, 0.75f, t), -Sanft(0.4f, 0.75f, t));
            case Laderphase.Kippen:
                float ran = 2.2f * Sanft(0, 0.3f, t) * (1 - Sanft(0.72f, 1, t));
                return (Bild(a + new Vector2(0, ran), new Vector2(0, 1)), 1, Mathf.Lerp(-1, 1, Sanft(0.25f, 0.5f, t)) - 1.4f * Sanft(0.68f, 0.95f, t));
            default:
                return (Bild(a, new Vector2(0, 1)), 1, -0.4f);
        }
    }

    // --------------------------------------------------------------- Stapler

    /// <summary>Ein Gerät am Boden, Ort und Blickrichtung in Metern im gedrehten Koordinatenkreuz.</summary>
    private static Stand Steht(Karte k, Hafenplan plan, Achse a, float x, float y, float rx, float ry)
    {
        var (wx, wy) = a.Welt((long)(x * 1000), (long)(y * 1000));
        return new Stand(k.Grund(plan, wx, wy, 0.05f), a.Dreh() * Blick(new Vector3(rx, 0, -ry)));
    }

    private static Stand ImLager(Karte k, Block b, int bucht, int reihe, int lage) =>
        new(k.Ort(b.Achse.Welt(b.BuchtX(bucht), b.ReiheY(reihe)), Boden + 0.06f + lage * Hoch + Hoch / 2), b.Achse.Dreh());

    /// <summary>Der Container liegt quer vor dem Gerät.</summary>
    public static Stand AmGreifer((Stand Stand, float Aus, float Hoch) s) => new(s.Stand.Punkt(new Vector3(0, s.Hoch + Hoch / 2, -s.Aus)), s.Stand.Dreh);

    private static (Stand, float, float) Staplerhaltung(Karte k, Hafen h, Stapler s)
    {
        var b = h.Plan.Bloecke[s.Block];
        const float nah = Block.Ausladung / 1000f, bogen = Block.Bogen / 1000f;
        float gasse = b.GasseY / 1000f, ms = s.Ms, dauer = s.Dauer;
        // Vor dem Stapel steht der Greifer immer über der höchsten Lage, vor der Fahrspur knapp über dem Fahrzeug
        float Hoehe(int seite) => seite == 1 ? b.Lagen * Hoch + 0.4f : Fahrhoehe;
        // Richtung im Koordinatenkreuz des Blocks: Seite 0 blickt zur Fahrspur, Seite 1 zum Stapel
        float Quer(int seite) => (seite == 1 ? 1 : -1) * b.Seite;
        Stand Bild(float x, float y, float rx, float ry) => Steht(k, h.Plan, b.Achse, x, y, rx, ry);
        if (s.Phase == Staplerphase.Ausruecken)
        {
            // Rückwärts aus der Lücke in die Gasse, mit der Nase zum Quergang
            float x0 = s.Von.X / 1000f, d = h.Plan.Gaenge[s.Gang].X > s.Von.X ? 1 : -1, q = Quer(s.Von.Seite), w = Sanft(0, 1, ms / dauer) * Mathf.Pi / 2;
            return (Bild(x0 - d * bogen * (1 - Mathf.Cos(w)), gasse + q * bogen * (1 - Mathf.Sin(w)), d * Mathf.Sin(w), q * Mathf.Cos(w)), nah, Mathf.Lerp(Hoehe(s.Von.Seite), Fahrhoehe, Sanft(0.2f, 1, ms / dauer)));
        }
        if (s.Phase == Staplerphase.Wechsel)
        {
            var weg = h.Plan.Wechselweg(s.Block, s.Von.X, s.ZielBlock, s.Nach.X, s.Gang);
            // Die Räder folgen der Linie, das Gerät schaut dorthin, wo es gleich ist
            var ((x, y), (hx, hy), (vx, vy)) = (weg.Ort(s.Stelle), weg.Ort(Math.Max(0, s.Stelle - 2_500)), weg.Ort(Math.Min(weg.Laenge, s.Stelle + 2_500)));
            return (Bild(x / 1000f, y / 1000f, vx - hx, vy - hy), nah, Fahrhoehe);
        }
        if (s.Phase == Staplerphase.Einruecken)
        {
            var dort = h.Plan.Bloecke[s.ZielBlock];
            float x1 = s.Nach.X / 1000f, d = s.Nach.X > h.Plan.Gaenge[s.Gang].X ? 1 : -1, q = (s.Nach.Seite == 1 ? 1 : -1) * dort.Seite, w = Sanft(0, 1, ms / dauer) * Mathf.Pi / 2;
            return (Bild(x1 - d * bogen * (1 - Mathf.Sin(w)), dort.GasseY / 1000f + q * bogen * (1 - Mathf.Cos(w)), d * Mathf.Cos(w), q * Mathf.Sin(w)), nah, Mathf.Lerp(Fahrhoehe, s.Nach.Seite == 1 ? dort.Lagen * Hoch + 0.4f : Fahrhoehe, Sanft(0, 0.8f, ms / dauer)));
        }
        if (s.Phase is Staplerphase.FahrtLeer or Staplerphase.FahrtVoll && dauer > 0)
        {
            float x0 = s.Von.X / 1000f, x1 = s.Nach.X / 1000f, d = x1 >= x0 ? 1 : -1, q0 = Quer(s.Von.Seite), q1 = Quer(s.Nach.Seite);
            const float bogenMs = Hafen.StaplerBogenMs;
            float gerade = dauer - 2 * bogenMs;
            float hoch = Mathf.Max(Mathf.Lerp(Hoehe(s.Von.Seite), Fahrhoehe, Sanft(1000, 6500, ms)), Mathf.Lerp(Fahrhoehe, Hoehe(s.Nach.Seite), Sanft(dauer - 7500, dauer - 2500, ms)));
            Stand ort;
            if (ms < bogenMs || gerade <= 0 && ms < dauer / 2)
            {
                // Rückwärts: vom Ende des Bogens her gerechnet, w ist der Winkel, der noch fehlt
                float w = Sanft(0, 1, Mathf.Min(1, ms / bogenMs)) * Mathf.Pi / 2;
                ort = Bild(x0 - d * bogen * (1 - Mathf.Cos(w)), gasse + q0 * bogen * (1 - Mathf.Sin(w)), d * Mathf.Sin(w), q0 * Mathf.Cos(w));
            }
            else if (ms < bogenMs + gerade)
                ort = Bild(Mathf.Lerp(x0, x1, Fahranteil(ms - bogenMs, gerade)) - d * bogen, gasse, d, 0);
            else
            {
                float w = Sanft(0, 1, (ms - bogenMs - gerade) / bogenMs) * Mathf.Pi / 2;
                ort = Bild(x1 - d * bogen * (1 - Mathf.Sin(w)), gasse + q1 * bogen * (1 - Mathf.Cos(w)), d * Mathf.Cos(w), q1 * Mathf.Sin(w));
            }
            return (ort, nah, hoch);
        }

        var (bucht, reihe) = s.Phase == Staplerphase.Absetzen ? s.Setzt : s.Nimmt;
        float quer = Quer(s.Von.Seite), stehend = Hoehe(s.Von.Seite);
        var steht = Bild(s.Von.X / 1000f, gasse + quer * bogen, 0, quer);
        if (s.Phase == Staplerphase.Bereit || dauer <= 0) return (steht, nah, stehend);

        float t = Mathf.Clamp(ms / dauer, 0, 1), ziel;
        if (bucht < 0) (ziel, reihe) = (Kopf, 0);
        else
        {
            int lage = s.Phase == Staplerphase.Absetzen ? h.Hoehe(s.Block, bucht, reihe) : h.FindeContainer(s.Container)?.Lage ?? 0;
            ziel = lage * Hoch + 0.01f;
        }
        float hin = Sanft(0.02f, 0.20f, t) * (1 - Sanft(0.80f, 0.98f, t)), tief = Sanft(0.16f, 0.45f, t) * (1 - Sanft(0.55f, 0.84f, t));
        return (steht, nah + hin * reihe * Block.Reihenabstand / 1000f, Mathf.Lerp(stehend, ziel, tief));
    }

    /// <summary>Anteil des Wegs bei Fahrt mit Anfahren und Bremsen.</summary>
    private static float Fahranteil(float ms, float dauer)
    {
        if (dauer <= 0) return 1;
        float t = Mathf.Clamp(ms / dauer, 0, 1), an = Mathf.Min(0.5f, 10_000 / dauer), v = 1 / (1 - an);
        return t < an ? v * t * t / (2 * an) : t > 1 - an ? 1 - v * (1 - t) * (1 - t) / (2 * an) : v * (t - an / 2);
    }
}
