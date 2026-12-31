using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Modelle;

/// <summary>Standbilder und der Flug über den Hafen.</summary>
public static class Aufnahmen
{
    public static async Task Warte(Haupt h, int bilder) { for (int i = 0; i < bilder; i++) await h.ToSignal(h.GetTree(), SceneTree.SignalName.ProcessFrame); }
    /// <summary>Wartet, bis die Karten der Lampen im Wasser fertig sind, höchstens „sekunden“.</summary>
    public static async Task Ruhig(Haupt h, double sekunden)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew(); await Warte(h, 5);
        while (uhr.Elapsed.TotalSeconds < sekunden && h.Hafen.Lampen.An > 0.01f && !h.Hafen.Lampen.WasserFertig) await Warte(h, 1);
    }

    /// <summary>--bilder=Ordner, dazu --zeit=tag,nacht und --blick=uebersicht,mitte,boden oder --ort=x,y,z,x,y,z für einen eigenen Blick.</summary>
    public static async Task Bilder(Haupt h, string ordner)
    {
        DirAccess.MakeDirRecursiveAbsolute(ordner); h.Kamera.Gesperrt = true;
        var zeiten = (Haupt.Wert("zeit") ?? "tag,nacht").Split(','); var blicke = (Haupt.Wert("blick") ?? string.Join(",", Haupt.Blicknamen)).Split(','); int warte = int.Parse(Haupt.Wert("warte") ?? "70");
        foreach (var (name, stunde) in Haupt.Zeiten.Where(z => zeiten.Contains(z.Name)))
        {
            h.Zeit(stunde);
            foreach (string b in blicke)
            {
                h.Blicke(Array.IndexOf(Haupt.Blicknamen, b) is int i && i >= 0 ? i : 0);
                if (Haupt.Wert("ort") is { } o)
                {
                    float[] z = o.Split(',').Select(float.Parse).ToArray(); var m = Haupt.Wert("welt") != null ? Transform3D.Identity : h.Mitte.Ort; h.Kamera.Frei(m * new Vector3(z[0], z[1], z[2]), m * new Vector3(z[3], z[4], z[5]));
                }
                await Warte(h, warte); await Ruhig(h, 25); await Warte(h, 30);
                await h.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                string pfad = $"{ordner}/{Haupt.Wert("name") ?? $"stufe{Haupt.Wert("stufe") ?? "1"}"}-{b}-{name}.png";
                h.GetViewport().GetTexture().GetImage().SavePng(pfad); GD.Print($"Bild {pfad}: {h.Hafen.Lampen.Echte} echte Lampen, {h.Hafen.Lampen.MitSchatten} mit Schatten, Karte ab {h.Hafen.Lampen.Grenze:0} m");
            }
        }
    }

    /// <summary>Weg der Kamera in Hafenmetern: Sekunde (Anteil), Ort, Blickziel. Erst Tag, dann Abend, am Ende Nacht.</summary>
    private static (float T, Vector3 Ort, Vector3 Ziel)[] Weg(Haupt h)
    {
        // Der Kai am offenen Ende einer Mole, denn nur dort kommt man vom Wasser hinein, ohne Schiffe und Krane zu streifen
        var p = h.Plan; var modul = p.Module.Where(x => x.Belegt && x.Ort.Basis.X.X > 0 && x.Spalte == p.Spalten - 1).OrderBy(x => (p.Schiffe_.Any(s => s.Modul == x && s.Gross) ? 0 : 100) + MathF.Abs(x.Mole - (p.Molen - 1) / 2f)).FirstOrDefault() ?? h.Mitte;
        var m = modul.Ort; var ueber = h.Blickpunkt(0); var start = ueber.Blick + Kamera.Versatz(ueber.Abstand, ueber.Gier, ueber.Neigung);
        Vector3 M(float x, float y, float z) => m * new Vector3(x, y, z);
        // Vom Kai in die Gasse zwischen zwei Kranen abbiegen, dort wo am meisten Platz ist
        float aus = Enumerable.Range(0, 100).Select(i => -60 - i * 1.4f).MaxBy(x => p.Krane.Where(k => k.Modul == modul).Select(k => (k.X, k.Fahrweg)).DefaultIfEmpty((X: 0f, Fahrweg: 0f)).Min(k => MathF.Max(0, MathF.Abs(x - k.X) - k.Fahrweg)));
        return new[]
        {
            (0.00f, start * 0.92f + ueber.Blick * 0.08f, ueber.Blick), (0.10f, start.Lerp(M(160, 190, -160), 0.45f), M(40, 0, -30)), (0.17f, M(230, 190, -30), M(20, 0, -20)), (0.25f, M(300, 95, 170), M(0, 15, 20)),
            (0.33f, M(320, 30, 110), M(20, 24, 10)), (0.39f, M(285, 14, 30), M(90, 14, -10)), (0.44f, M(232, 9.2f, -22), M(60, 9, -22)), (0.48f, M(170, 8.4f, -27), M(20, 9, -21)),
            (0.54f, M(60, 8.2f, -27), M(-90, 9, -20)), (0.62f, M(aus + 45, 8.2f, -26.5f), M(aus - 90, 9, -24)), (0.655f, M(aus + 5, 9, -35), M(aus - 70, 9, -50)), (0.68f, M(aus, 14, -42), M(aus - 60, 9, -90)), (0.705f, M(aus - 3, 28, -48), M(aus - 30, 8, -140)),
            (0.745f, M(aus - 6, 52, -90), M(aus + 30, 0, -230)), (0.83f, M(aus - 40, 170, -105), M(70, 0, -40)), (0.92f, start.Lerp(ueber.Blick, 0.25f), ueber.Blick), (1.0f, start, ueber.Blick),
        };
    }

    /// <summary>Rechnet nach, ob der Flug durch Krane, Schiffe oder Blöcke führt. Geht ohne Bild und damit für alle Stufen.</summary>
    public static int PruefeFlug(Haupt h)
    {
        var orte = Weg(h).Select(w => (w.T, w.Ort)).ToList(); var treffer = new SortedDictionary<string, List<float>>();
        void Merke(string was, float u) { if (!treffer.TryGetValue(was, out var l)) treffer[was] = l = new(); l.Add(u); }
        for (int i = 0; i <= 960; i++)
        {
            float u = i / 960f; var o = Kurve(orte, u); if (o.Y < 3) Merke("zu tief", u);
            foreach (var k in h.Plan.Krane)
            {
                var q = k.Modul.Ort.AffineInverse() * o; float dx = MathF.Abs(q.X - k.X) - k.Fahrweg, z = q.Z + 18.5f; var b = k.Bau; if (dx > 16 || q.Y > (k.Hoch ? b.Schiene + b.Ausleger + 15 : b.Kopf + 40)) continue;
                bool bein = MathF.Abs(MathF.Abs(z) - Kranmass.HalbSpur) < 4, oben = q.Y > b.PortalU - 1.5f && z > b.Hinten - 3 && z < Kranmass.GelenkZ + b.Ausleger + 3;
                if (bein || oben) Merke("Kran", u);
            }
            foreach (var s in h.Plan.Schiffe_) if (s.Weg == null) { var q = s.Ort.AffineInverse() * o; if (MathF.Abs(q.X) < s.Riss.L / 2 + 3 && MathF.Abs(q.Z) < s.Riss.B / 2 + 3 && q.Y < 60) Merke("Schiff", u); }
            foreach (var m in h.Plan.Module) { var q = m.Ort.AffineInverse() * o; if (q.Z < -49 && q.Z > -h.Plan.Breite / 2 && q.X > m.X0 && q.X < m.X1 && q.Y < 22) Merke("Block", u); }
        }
        foreach (var (was, l) in treffer) GD.Print($"  FLUG trifft {was} bei {l.Min():0.000} bis {l.Max():0.000} ({l.Count} Stellen)");
        return treffer.Count;
    }

    private static Vector3 Kurve(IReadOnlyList<(float T, Vector3 W)> k, float t)
    {
        int i = 0; while (i < k.Count - 2 && t > k[i + 1].T) i++;
        var (ta, a) = k[i]; var (tb, b) = k[i + 1]; float d = tb - ta, u = Mathf.Clamp((t - ta) / d, 0, 1);
        // Steigung an den Stützpunkten nach den Zeiten, damit das Tempo nicht springt
        Vector3 S(int j)
        {
            if (j <= 0 || j >= k.Count - 1) return Vector3.Zero;
            float v = k[j].T - k[j - 1].T, n = k[j + 1].T - k[j].T; var a = (k[j].W - k[j - 1].W) / v; var b = (k[j + 1].W - k[j].W) / n;
            // Grenze am langsameren Nachbarstück, sonst schwingt die Bahn vor weiten Strecken über
            return ((a * n + b * v) / (v + n)).LimitLength(1.5f * MathF.Min(a.Length(), b.Length()));
        }
        Vector3 sa = S(i) * d, sb = S(i + 1) * d; float u2 = u * u, u3 = u2 * u;
        return a * (2 * u3 - 3 * u2 + 1) + sa * (u3 - 2 * u2 + u) + b * (3 * u2 - 2 * u3) + sb * (u3 - u2);
    }

    /// <summary>Der Flug. Mit Godots Filmaufnahme (--write-movie) wird daraus ein Video mit fester Bildzahl, egal wie schnell der Rechner ist.</summary>
    public static async Task Flug(Haupt h, float dauer)
    {
        h.Kamera.Gesperrt = true; var weg = Weg(h); var orte = weg.Select(w => (w.T, w.Ort)).ToList(); var ziele = weg.Select(w => (w.T, w.Ziel)).ToList();
        h.Zeit(Haupt.Tag); h.Kamera.Frei(orte[0].Ort, ziele[0].Ziel); double t = -1.0, stunde = Haupt.Tag;
        float bis = float.Parse(Haupt.Wert("bis") ?? "1"); // nur ein Stück, zum Prüfen
        while (t < dauer * bis)
        {
            float u = Mathf.Clamp((float)(t / dauer), 0, 1); h.Kamera.Frei(Kurve(orte, u), Kurve(ziele, u));
            double soll = u < 0.40 ? Haupt.Tag + 1.5 * u : u < 0.60 ? Mathf.Lerp(Haupt.Tag + 0.6, Haupt.Abend, Mathf.SmoothStep(0.40f, 0.60f, u)) : Mathf.Lerp(Haupt.Abend, Haupt.Nacht, Mathf.SmoothStep(0.66f, 0.84f, u));
            if (Math.Abs(soll - stunde) > 0.004) { stunde = soll; h.Zeit(stunde); }
            await h.ToSignal(h.GetTree(), SceneTree.SignalName.ProcessFrame); t += h.GetProcessDeltaTime();
        }
    }
}
