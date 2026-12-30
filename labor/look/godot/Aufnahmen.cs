using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Look;

/// <summary>Bilder und Messungen per Befehlszeile, damit sich jeder Schritt ohne Mausklick prüfen lässt.</summary>
public static class Aufnahmen
{
    private static async Task Bilder(Haupt h, int n) { for (int i = 0; i < n; i++) await h.ToSignal(h.GetTree(), SceneTree.SignalName.ProcessFrame); }

    /// <summary>--bilder=Ordner [--blick=kai,mauer] [--zeit=tag,abend,nacht] [--freie=name:x,y,z,abstand,gier,neigung;...] [--breite=1920]</summary>
    public static async Task Mache(Haupt h, string ordner)
    {
        Directory.CreateDirectory(ordner);
        string[] zeiten = (Haupt.Wert("zeit") ?? "tag,abend,nacht").Split(',');
        string[]? nur = Haupt.Wert("blick")?.Split(',');
        var blicke = Haupt.Blicke.Where(b => nur == null || nur.Contains(b.Name)).ToList();
        if (Haupt.Wert("freie") is { } freie)
            blicke = freie.Split(';').Select(t =>
            {
                string[] n = t.Split(':');
                float[] f = n[1].Split(',').Select(float.Parse).ToArray();
                return (n[0], new Vector3(f[0], f[1], f[2]), f[3], f[4], f[5]);
            }).ToList();
        DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
        Engine.MaxFps = 0;
        await Bilder(h, 30);
        foreach (string z in zeiten)
        {
            h.Zeit(z == "tag" ? Haupt.Tag : z == "abend" ? Haupt.Abend : z == "nacht" ? Haupt.Nacht : double.Parse(z), true);
            await Bilder(h, 45);
            foreach (var b in blicke)
            {
                h.Kamera.Stelle(b.Blick, b.Abstand, b.Gier, b.Neigung, true);
                await Bilder(h, 40);
                await h.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                var bild = h.GetViewport().GetTexture().GetImage();
                if ((Haupt.Wert("breite") ?? "1280") is { } br) bild.Resize(int.Parse(br), int.Parse(br) * bild.GetHeight() / bild.GetWidth(), Image.Interpolation.Lanczos);
                string datei = Path.Combine(ordner, $"{b.Name}-{z}");
                if (Haupt.Wert("jpg") != null) bild.SaveJpg(datei + ".jpg", 0.88f); else bild.SavePng(datei + ".png");
            }
        }
        GD.Print("Bilder fertig");
    }

    public static Task Miss(Haupt h, string datei) => Task.CompletedTask;
}
