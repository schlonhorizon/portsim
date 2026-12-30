using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Modelle;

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
                if (b.Name.LastIndexOf('@') is var at and > 0) h.Bodenalter = float.Parse(b.Name[(at + 1)..]) / 100;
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

    /// <summary>--flackern=Ordner [--probe]: dreht die Kamera nachts am Fleck, je Bild um einen Bildpunkt. Die Wellen stehen dabei still. pruefung/flackern.py wertet aus.</summary>
    public static async Task Flackern(Haupt h, string ordner)
    {
        Directory.CreateDirectory(ordner);
        DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
        Engine.MaxFps = 0;
        RenderingServer.GlobalShaderParameterSet("spiegelgrenze", Haupt.Wert("probe") != null ? 1000f : 0.15f);
        h.Zeit(Haupt.Nacht, true);
        await Bilder(h, 60);
        h.Spiegel.WellenStehen = true;
        foreach (var k in h.GetChildren()) if (k is CanvasLayer c) c.Visible = false;
        float schritt = Mathf.Atan(1f / (h.GetViewport().GetVisibleRect().Size.Y / 2 / Mathf.Tan(Mathf.DegToRad(22.5f))));
        var zeilen = new System.Collections.Generic.List<string>();
        foreach (var (name, blick, abstand, gier, neigung) in new[] { ("nah", new Vector3(-20, 2, 6), 55f, 12f, 14f), ("weit", new Vector3(0, 0, 20), 190f, -20f, 18f) })
        {
            h.Kamera.ProcessMode = Node.ProcessModeEnum.Disabled;
            h.Kamera.Stelle(blick, abstand, gier, neigung, true);
            var t = h.Kamera.GlobalTransform;
            await Bilder(h, 30);
            for (int i = 0; i < 32; i++)
            {
                h.Kamera.GlobalTransform = new Transform3D(new Basis(Vector3.Up, schritt * i) * t.Basis, t.Origin);
                await Bilder(h, 3);
                await h.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                h.GetViewport().GetTexture().GetImage().SaveJpg($"{ordner}/{name}-{i:00}.jpg", 0.97f);
            }
            var b = t.Basis;
            zeilen.Add($"{name};{schritt};{b.X.X};{b.X.Y};{b.X.Z};{b.Y.X};{b.Y.Y};{b.Y.Z};{b.Z.X};{b.Z.Y};{b.Z.Z};{t.Origin.X};{t.Origin.Y};{t.Origin.Z}");
        }
        File.WriteAllLines($"{ordner}/kamera.csv", zeilen);
        GD.Print("Flackern fertig");
    }

    private static readonly (string, Vector3, float, float, float)[] Fern =
    {
        ("platz", new(0, 0, -90), 420, 32, 26),
        ("alles", new(0, 0, -150), 900, 20, 35),
        ("gasse", new(120, 3, -120), 60, 80, 8),
    };

    /// <summary>--messen=Datei [--zeit=..] [--container=20000] [--flug]: Bildzeiten ohne Bildsperre je Blick, danach ein Flug mit Bildsperre.</summary>
    public static async Task Miss(Haupt h, string datei)
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        var aus = new System.Text.StringBuilder();
        void Zeile(string t) { aus.AppendLine(t); GD.Print(t); }
        var feld = h.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(feld, true);
        Zeile($"{h.GetWindow().Size.X}x{h.GetWindow().Size.Y}, Container {h.Szene.Container}, {RenderingServer.GetVideoAdapterName()}, Bildspeicher {RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.VideoMemUsed) / 1048576} MB");
        Zeile("Zeit;Blick;Bilder/s;Mittel ms;langsamstes % ms;GPU ms (Hauptbild);Zeichenaufrufe;Dreiecke Mio");
        var blicke = Haupt.Blicke.Take(Haupt.Szenenblicke).ToList();
        if (Haupt.Wert("container") != null) blicke = blicke.Take(4).Concat(Fern.Select(f => (f.Item1, f.Item2, f.Item3, f.Item4, f.Item5))).ToList();
        async Task<System.Collections.Generic.List<double>> Bildzeiten(double sekunden, Action<double>? je = null)
        {
            var liste = new System.Collections.Generic.List<double>();
            double start = uhr.Elapsed.TotalMilliseconds, vor = start;
            while (vor - start < sekunden * 1000)
            {
                await h.ToSignal(h.GetTree(), SceneTree.SignalName.ProcessFrame);
                double jetzt = uhr.Elapsed.TotalMilliseconds;
                liste.Add(jetzt - vor);
                vor = jetzt;
                je?.Invoke((jetzt - start) / 1000);
            }
            return liste;
        }
        string[] zeiten = (Haupt.Wert("zeit") ?? "tag,abend,nacht").Split(',');
        double Stunde(string z) => z == "tag" ? Haupt.Tag : z == "abend" ? Haupt.Abend : Haupt.Nacht;
        if (Haupt.Wert("flug") == null)
        {
            DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
            Engine.MaxFps = 0;
            foreach (string z in zeiten)
            {
                h.Zeit(Stunde(z), true);
                await Bildzeiten(1);
                foreach (var b in blicke)
                {
                    h.Kamera.Stelle(b.Item2, b.Item3, b.Item4, b.Item5, true);
                    await Bildzeiten(0.6);
                    double gpu = 0; int n = 0;
                    var t = await Bildzeiten(1.8, _ => { gpu += RenderingServer.ViewportGetMeasuredRenderTimeGpu(feld); n++; });
                    t.Sort();
                    var langsam = t.Skip((int)(t.Count * 0.99)).ToList();
                    Zeile($"{z};{b.Item1};{1000 / t.Average():0};{t.Average():0.00};{langsam.Average():0.00};{gpu / n:0.00};{RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame)};{RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame) / 1e6:0.00}");
                }
            }
        }
        else
        {
            DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Enabled);
            foreach (string z in zeiten)
            {
                h.Zeit(Stunde(z), true);
                h.Kamera.Stelle(blicke[0].Item2, blicke[0].Item3, 0, 20, true);
                await Bildzeiten(1.5);
                // Einmal herum, dabei von 130 m auf 12 m heran und zurück
                var t = await Bildzeiten(14, s =>
                {
                    float w = (float)(s / 14), nah = Mathf.Sin(w * Mathf.Pi);
                    h.Kamera.Stelle(new Vector3(6, 8, -24).Lerp(new Vector3(-12.5f, 2, -15.2f), nah), Mathf.Lerp(130, 12, nah), w * 360, Mathf.Lerp(22, 10, nah), true);
                });
                t.RemoveAt(0);
                Zeile($"Flug {z}: {t.Count} Bilder in 14 s, Mittel {t.Average():0.00} ms, längstes {t.Max():0.0} ms, über 20 ms: {t.Count(x => x > 20)}, über 34 ms: {t.Count(x => x > 34)}");
            }
        }
        if (datei != "") File.WriteAllText(datei, aus.ToString());
    }

    /// <summary>--tasten: schickt echte Eingaben und meldet, was sich dadurch ändert.</summary>
    public static async Task Tasten(Haupt h)
    {
        async Task Taste(Key k, double warte = 1.5)
        {
            foreach (bool unten in new[] { true, false }) { Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = k, Keycode = k, Pressed = unten }); await Bilder(h, 2); }
            await h.ToSignal(h.GetTree().CreateTimer(warte), SceneTreeTimer.SignalName.Timeout);
            GD.Print($"{k}: Stunde {h.Stunde:0.00}, Ausleger {(h.Szene.Kran.Oben ? "hoch" : "flach")}, Kamera {h.Kamera.GlobalPosition:0.0}");
        }
        GD.Print($"Anfang: Stunde {h.Stunde:0.00}, Kamera {h.Kamera.GlobalPosition:0.0}");
        foreach (var k in new[] { Key.Key2, Key.Key3, Key.Key1 }) await Taste(k, 3);
        foreach (var k in new[] { Key.T, Key.T, Key.B, Key.B, Key.Tab, Key.Tab, Key.Home, Key.F1, Key.F3, Key.C, Key.L, Key.L }) await Taste(k);
        for (int i = 0; i < 15; i++) await Taste(Key.Tab, 0.1);
        await Taste(Key.C); await Taste(Key.C, 3); await Taste(Key.F1); // Hilfe samt Reglern im Bild
        if (Haupt.Wert("tasten") is { Length: > 0 } bild) h.GetViewport().GetTexture().GetImage().SaveJpg(bild, 0.88f);
        var mitte = h.GetViewport().GetVisibleRect().Size / 2;
        async Task Maus(string was, MouseButton knopf, Vector2 weg)
        {
            Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = knopf, Pressed = true, Position = mitte, GlobalPosition = mitte });
            for (int i = 0; i < 10; i++) { await Bilder(h, 1); Input.ParseInputEvent(new InputEventMouseMotion { Relative = weg / 10, Position = mitte + weg * i / 10, GlobalPosition = mitte + weg * i / 10, ButtonMask = knopf is MouseButton.Left ? MouseButtonMask.Left : knopf is MouseButton.Right ? MouseButtonMask.Right : knopf is MouseButton.Middle ? MouseButtonMask.Middle : 0 }); }
            Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = knopf, Pressed = false, Position = mitte + weg, GlobalPosition = mitte + weg });
            await h.ToSignal(h.GetTree().CreateTimer(1), SceneTreeTimer.SignalName.Timeout);
            GD.Print($"{was}: Kamera {h.Kamera.GlobalPosition:0.0}");
        }
        await Maus("Rad hoch", MouseButton.WheelUp, Vector2.Zero);
        await Maus("Links ziehen", MouseButton.Left, new Vector2(200, 60));
        await Maus("Rechts ziehen", MouseButton.Right, new Vector2(200, 60));
        await Maus("Mitte ziehen", MouseButton.Middle, new Vector2(200, 60));
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = Key.W, Keycode = Key.W, Pressed = true });
        await h.ToSignal(h.GetTree().CreateTimer(1), SceneTreeTimer.SignalName.Timeout);
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = Key.W, Keycode = Key.W, Pressed = false });
        GD.Print($"W eine Sekunde: Kamera {h.Kamera.GlobalPosition:0.0}");
        // Ganz nah am Boden darf es nicht langsamer als 40 m/s werden, auch mit verstelltem Regler
        foreach (float tempo in new[] { 40f, 100f })
        {
            h.Kamera.MindestTempo = tempo;
            h.Kamera.Stelle(new Vector3(-100, 1, -20), 3, 90, 20, true);
            var von = h.Kamera.GlobalPosition; ulong start = Time.GetTicksUsec();
            Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = Key.D, Keycode = Key.D, Pressed = true });
            await h.ToSignal(h.GetTree().CreateTimer(0.6), SceneTreeTimer.SignalName.Timeout);
            Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = Key.D, Keycode = Key.D, Pressed = false });
            float dauer = (Time.GetTicksUsec() - start) / 1e6f;
            await h.ToSignal(h.GetTree().CreateTimer(0.8), SceneTreeTimer.SignalName.Timeout);
            GD.Print($"Kamera 3 m nah, Regler {tempo:0}: {h.Kamera.GlobalPosition.DistanceTo(von) / dauer:0.0} m/s");
        }
    }
}
