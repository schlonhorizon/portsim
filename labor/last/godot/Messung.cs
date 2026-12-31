using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Modelle;

/// <summary>
/// Misst eine Stufe und schreibt eine Tabelle. Reihen: „grund“ (drei Tageszeiten, drei Blicke), „wellen“, „ohne“ (je ein Teil abgeschaltet), „lampen“ (wachsender Vorrat). Stufe 5 misst nur „grund“.
/// Die Auswertung über alle Stufen macht auswerten.py.
/// </summary>
public static class Messung
{
    private const string Kopf = "reihe;fall;zeit;blick;container;fahrzeuge;schiffe;breite;hoehe;bilder;fps;mittel_ms;langsamstes_prozent_ms;gpu_ms;gpu_spiegel_ms;cpu_zeichnen_ms;cpu_stellen_ms;aufrufe;dreiecke;objekte;bildspeicher_mb;lampen_echt;lampen_schatten;lampen_gesamt";

    public static async Task Laufe(Haupt h, string datei, int stufe)
    {
        var aus = new StringBuilder(); var haupt = h.GetViewport().GetViewportRid(); var spiegel = h.Spiegel.GetChild<SubViewport>(0).GetViewportRid(); var plan = h.Hafen.Plan; var l = h.Hafen.Lampen;
        RenderingServer.ViewportSetMeasureRenderTime(haupt, true); RenderingServer.ViewportSetMeasureRenderTime(spiegel, true);
        DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled); Engine.MaxFps = 0; h.Kamera.Gesperrt = true;
        // „kurz“ prüft nur den Ablauf, seine Zahlen taugen nichts
        bool kurz = Haupt.Wert("kurz") != null; double dauer = kurz ? 0.3 : 4, dauerKlein = kurz ? 0.2 : 2.5, ruhe = kurz ? 0.3 : 1.5; int mindestens = kurz ? 5 : 100;
        aus.AppendLine(Kopf);
        var uhr = System.Diagnostics.Stopwatch.StartNew();

        async Task<double> Miss(string reihe, string fall, string zeit, int blick, double sekunden)
        {
            double a = uhr.Elapsed.TotalSeconds; while (uhr.Elapsed.TotalSeconds - a < ruhe) await Aufnahmen.Warte(h, 1);
            var t = new List<double>(); double gpu = 0, gs = 0, cpu = 0, st = 0, aufrufe = 0, dreiecke = 0, objekte = 0, start = uhr.Elapsed.TotalMilliseconds, vor = start;
            while ((vor - start < sekunden * 1000 || t.Count < mindestens) && vor - start < sekunden * 4000)
            {
                await h.ToSignal(h.GetTree(), SceneTree.SignalName.ProcessFrame);
                double jetzt = uhr.Elapsed.TotalMilliseconds; t.Add(jetzt - vor); vor = jetzt;
                gpu += RenderingServer.ViewportGetMeasuredRenderTimeGpu(haupt); if (h.Spiegel.An) gs += RenderingServer.ViewportGetMeasuredRenderTimeGpu(spiegel);
                cpu += RenderingServer.ViewportGetMeasuredRenderTimeCpu(haupt) + RenderingServer.GetFrameSetupTimeCpu(); st += h.Stellzeit;
                aufrufe += RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame); dreiecke += RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame); objekte += RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalObjectsInFrame);
            }
            int n = t.Count; double mittel = t.Average(), lang = t.OrderDescending().Take(Math.Max(1, n / 100)).Average(); var f = h.GetWindow().Size;
            aus.AppendLine(string.Join(';', reihe, fall, zeit, Haupt.Blicknamen[blick], plan.Menge.Container, plan.Menge.Fahrzeuge, plan.Menge.Schiffe, f.X, f.Y, n, $"{1000 / mittel:0.0}", $"{mittel:0.00}", $"{lang:0.00}", $"{gpu / n:0.00}", $"{gs / n:0.00}", $"{cpu / n:0.00}", $"{st / n:0.00}", $"{aufrufe / n:0}", $"{dreiecke / n:0}", $"{objekte / n:0}",
                RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.VideoMemUsed) / 1048576, l.Echte, l.MitSchatten, l.Alle.Count));
            GD.Print($"{reihe} {fall} {zeit} {Haupt.Blicknamen[blick]} gemessen");
            return 1000 / mittel;
        }

        double schlecht = 1e9;
        foreach (var (zeit, stunde) in Haupt.Zeiten)
        {
            h.Zeit(stunde);
            for (int b = 0; b < 3; b++) { h.Blicke(b); await Aufnahmen.Ruhig(h, kurz ? 2 : 20); schlecht = Math.Min(schlecht, await Miss("grund", "alles", zeit, b, dauer)); }
        }
        if (stufe < 5)
        {
            h.Hafen.Seegang = 1;
            foreach (var (zeit, stunde) in Haupt.Zeiten.Where(z => z.Name != "abend")) { h.Zeit(stunde); foreach (int b in new[] { 1, 2 }) { h.Blicke(b); await Aufnahmen.Ruhig(h, 10); await Miss("wellen", "hoch", zeit, b, dauerKlein); } }
            h.Hafen.Seegang = 0;
            var u = h.Himmel.Umgebung;
            var teile = new (string Name, Action<bool> An)[]
            {
                ("alles", _ => { }), ("lampen", an => l.Sperre = !an), ("schatten", h.Schatten), ("wasser", an => { h.Hafen.WasserAn = an; h.Spiegel.An = an; }), ("spiegelbild", an => h.Spiegel.An = an),
                ("container", an => h.Hafen.ContainerAn = an), ("fahrzeuge", an => { h.Hafen.Verkehr.Sichtbar = an; l.FahrzeugeAn = an; }), ("krane", an => h.Hafen.Krane.Sichtbar = an), ("schiffe", an => h.Hafen.SchiffeAn = an),
                ("indirektes licht", an => h.Himmel.Indirekt = an), ("effekte", an => { u.SsaoEnabled = u.SsrEnabled = u.GlowEnabled = an; u.VolumetricFogEnabled = an && l.An > 0.3f; }), ("alles danach", _ => { }),
            };
            foreach (var (zeit, stunde) in Haupt.Zeiten.Where(z => z.Name != "abend"))
            {
                h.Zeit(stunde);
                for (int b = 0; b < 3; b++) { h.Blicke(b); await Aufnahmen.Ruhig(h, kurz ? 2 : 20); foreach (var (name, an) in teile) { an(false); await Miss("ohne", name, zeit, b, dauerKlein); an(true); } }
            }
            int vorrat = l.Vorrat; h.Zeit(Haupt.Nacht);
            foreach (int b in new[] { 1, 2 }) { h.Blicke(b); foreach (int n in new[] { 0, 64, 128, 256, 512, 1024 }) { l.Vorrat = n; await Miss("lampen", n.ToString(), "nacht", b, dauerKlein); } }
            l.Vorrat = vorrat;
        }
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(datei))!);
        File.WriteAllText(datei + ".teil", aus.ToString()); File.Move(datei + ".teil", datei, true); // nur vollständige Messungen liegen unter dem richtigen Namen
        GD.Print($"MINDESTENS {schlecht:0.0}");
    }
}
