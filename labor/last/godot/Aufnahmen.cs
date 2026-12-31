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
        var p = h.Hafen.Plan; var m = h.Mitte.Ort; var ueber = h.Blickpunkt(0); var start = ueber.Blick + Kamera.Versatz(ueber.Abstand, ueber.Gier, ueber.Neigung);
        Vector3 M(float x, float y, float z) => m * new Vector3(x, y, z);
        return new[]
        {
            (0.00f, start * 0.92f, ueber.Blick), (0.10f, start * 0.62f + M(0, 0, 0) * 0.38f, M(40, 0, 0)),
            (0.21f, M(330, 62, 190), M(0, 15, 20)), (0.33f, M(215, 26, 120), M(20, 22, 20)), (0.39f, M(212, 24, 30), M(80, 12, -14)),
            (0.44f, M(176, 9.5f, -27.4f), M(60, 9, -22)), (0.52f, M(60, 8.2f, -27.4f), M(-60, 9, -20)), (0.62f, M(-110, 8.2f, -27.4f), M(-215, 10, -24)), (0.67f, M(-180, 11, -27.4f), M(-300, 14, -40)),
            (0.74f, M(-250, 48, -40), M(-180, 10, -110)), (0.83f, M(-120, 150, -330), M(60, 0, -20)), (0.92f, start.Lerp(ueber.Blick, 0.25f), ueber.Blick), (1.0f, start, ueber.Blick),
        };
    }

    private static Vector3 Kurve(IReadOnlyList<(float T, Vector3 W)> k, float t)
    {
        int i = 0; while (i < k.Count - 2 && t > k[i + 1].T) i++;
        var (ta, a) = k[i]; var (tb, b) = k[i + 1]; float d = tb - ta, u = Mathf.Clamp((t - ta) / d, 0, 1);
        // Steigung an den Stützpunkten nach den Zeiten, damit das Tempo nicht springt
        Vector3 S(int j) => j <= 0 || j >= k.Count - 1 ? Vector3.Zero : (k[j + 1].W - k[j - 1].W) / (k[j + 1].T - k[j - 1].T);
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
