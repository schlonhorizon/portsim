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

    /// <summary>--finger=Datei: prüft die Gesten des Trackpads mit nachgestellten Ereignissen.</summary>
    public static async Task Finger(Haupt h, string datei)
    {
        var mitte = h.GetViewport().GetVisibleRect().Size / 2;
        async Task Geste(string was, InputEvent e)
        {
            Input.ParseInputEvent(e);
            await h.ToSignal(h.GetTree().CreateTimer(1.5), SceneTreeTimer.SignalName.Timeout);
            // In eine Datei: Beim harten Ende geht gepufferte Ausgabe verloren
            File.AppendAllText(datei, FormattableString.Invariant($"Finger {was}: Abstand {h.Kamera.Abstand:0.0}, {h.Kamera.Wo}\n"));
        }
        await Geste("Anfang", new InputEventMouseMotion { Position = mitte, GlobalPosition = mitte });
        await Geste("auf", new InputEventMagnifyGesture { Position = mitte, Factor = 1.25f });
        await Geste("zu", new InputEventMagnifyGesture { Position = mitte, Factor = 0.8f });
        await Geste("wisch nah", new InputEventPanGesture { Position = mitte, Delta = new Vector2(0, -1) });
        await Geste("wisch weit", new InputEventPanGesture { Position = mitte, Delta = new Vector2(0, 1) });
        await Geste("schieben", new InputEventPanGesture { Position = mitte, Delta = new Vector2(1, 0), AltPressed = true });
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

    /// <summary>
    /// --strahlen=Datei: vergleicht, was der Wassershader über die Sicht auf eine Lampe sagt, mit echten Strahlen der Godot-Physik auf die Netze, die man aus der Nähe sieht.
    /// Der Wert des Shaders wird aus einem Bild gelesen, das die Grafikkarte von oben rechnet. Danach legt der Feeder ab, der Riese ist weg, und alles wird noch einmal geprüft.
    /// </summary>
    public static async Task Strahlen(Haupt h, string datei)
    {
        const int LampenJeLauf = 120, PunkteJeLampe = 20;
        var aus = new System.Text.StringBuilder(); void Zeile(string t) { aus.AppendLine(t); GD.Print(t); }
        h.Zeit(Haupt.Nacht, true);
        var szene = h.Szene; var sicht = szene.Sicht;
        // ---- Die Szene als Dreiecke in der Physik, Glas und Laufroste lassen Licht durch
        var formen = new System.Collections.Generic.Dictionary<Mesh, ConcavePolygonShape3D?>();
        ConcavePolygonShape3D? Form(Mesh m)
        {
            if (formen.TryGetValue(m, out var f)) return f;
            var ecken = new System.Collections.Generic.List<Vector3>();
            for (int s = 0; s < m.GetSurfaceCount(); s++)
            {
                if (m.SurfaceGetMaterial(s) == Stoffe.Glas || m.SurfaceGetMaterial(s) == Stoffe.Gitter) continue;
                var a = m.SurfaceGetArrays(s); var p = a[(int)Mesh.ArrayType.Vertex].AsVector3Array(); var i = a[(int)Mesh.ArrayType.Index].AsInt32Array();
                ecken.AddRange(i.Length > 0 ? i.Select(k => p[k]) : p);
            }
            return formen[m] = ecken.Count == 0 ? null : new ConcavePolygonShape3D { Data = ecken.ToArray(), BackfaceCollision = true };
        }
        var koerper = new StaticBody3D(); szene.AddChild(koerper);
        async Task Physik()
        {
            koerper.QueueFree(); koerper = new StaticBody3D(); szene.AddChild(koerper);
            void Neu(Shape3D f, Transform3D t) => koerper.AddChild(new CollisionShape3D { Shape = f, Transform = t });
            Neu(new BoxShape3D { Size = new Vector3(3000, 12, 600) }, new Transform3D(Basis.Identity, new Vector3(0, -6, -300)));
            foreach (var k in szene.FindChildren("*", "GeometryInstance3D", true, false).OfType<GeometryInstance3D>())
            {
                if (!k.IsVisibleInTree() || k.VisibilityRangeBegin > 0 || k.CastShadow == GeometryInstance3D.ShadowCastingSetting.ShadowsOnly) continue;
                if (k is MeshInstance3D { Mesh: ArrayMesh m } && Form(m) is { } f) Neu(f, k.GlobalTransform);
                if (k is MultiMeshInstance3D mm && mm.Multimesh.Mesh is ArrayMesh n && n.GetSurfaceCount() > 0 && mm.CastShadow != GeometryInstance3D.ShadowCastingSetting.Off && Form(n) is { } g)
                    for (int i = 0; i < mm.Multimesh.InstanceCount; i++) Neu(g, k.GlobalTransform * mm.Multimesh.GetInstanceTransform(i));
            }
            for (int i = 0; i < 4; i++) await h.ToSignal(h.GetTree(), SceneTree.SignalName.PhysicsFrame);
        }
        // ---- Kamera von oben, die nur das Wasser sieht
        var feld = new SubViewport { Size = new Vector2I(1024, 1024), UseHdr2D = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Always, World3D = h.Kamera.GetWorld3D() };
        var oben = new Camera3D { Projection = Camera3D.ProjectionType.Orthogonal, CullMask = Spiegel.NurDirekt, Near = 1, Far = 400, Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = Colors.Black } };
        h.AddChild(feld); feld.AddChild(oben); oben.MakeCurrent();
        var zufall = new Random(20261230);
        async Task Lauf(string name)
        {
            sicht.Sofort(); await Physik();
            var raum = szene.GetWorld3D().DirectSpaceState;
            bool Trifft(Vector3 a, Vector3 b) => raum.IntersectRay(new PhysicsRayQueryParameters3D { From = a, To = b, HitBackFaces = true, HitFromInside = false }).Count > 0;
            int paare = 0, einig = 0, zuHell = 0, zuDunkel = 0, rand = 0, frei = 0, alt = 0, abseits = 0; double fehler = 0;
            var schiffe = new[] { (szene.Feeder!, Schiffe.Klein), (szene.Riese!, Schiffe.Gross) }.Where(s => s.Item1.Visible).ToArray();
            int zahl = sicht.Lampen.Count;
            var liste = Enumerable.Range(0, zahl).OrderBy(_ => zufall.Next()).Take(LampenJeLauf).ToList();
            foreach (int i in liste)
            {
                var l = sicht.Lampen[i]; var o = l.Knoten.GlobalTransform * l.Versatz;
                float weite = i % 3 == 0 ? 120 : i % 3 == 1 ? 300 : 600; // nah, mittel, fern
                var mitte = new Vector3(o.X, 200, Mathf.Max(o.Z, weite * 0.45f));
                oben.Size = weite; oben.LookAtFromPosition(mitte, mitte + Vector3.Down, Vector3.Forward);
                Stoffe.Wasser.SetShaderParameter("pruef_lampe", i);
                await Bilder(h, 2); await h.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                var bild = feld.GetTexture().GetImage();
                for (int k = 0, versuch = 0; k < PunkteJeLampe && versuch < 400; versuch++)
                {
                    int px = zufall.Next(8, 1016), py = zufall.Next(8, 1016);
                    var p = new Vector3(mitte.X + ((px + 0.5f) / 1024 - 0.5f) * weite, Mass.Wasser + 0.02f, mitte.Z + ((py + 0.5f) / 1024 - 0.5f) * weite);
                    if (p.Z < 0.5f || schiffe.Any(s => { var q = s.Item1.GlobalTransform.AffineInverse() * p; return Mathf.Abs(q.X) < s.Item2.L / 2 && Mathf.Abs(q.Z) < Schiffe.Halb(s.Item2, q.X, q.Y) + 0.3f; })) continue;
                    k++; paare++;
                    float shader = bild.GetPixel(px, py).R;
                    // Die Lampe ist eine Scheibe von 70 cm. Frei heißt: Mehr als die Hälfte ist zu sehen
                    var hin = (o - p).Normalized(); var quer = hin.Cross(Vector3.Up).Normalized(); var hoch = quer.Cross(hin); int offen = 0;
                    for (int s = 0; s < 13; s++) { float r = s == 0 ? 0 : s < 5 ? 0.17f : 0.33f, w = s * 2.4f; var ziel = o + (quer * Mathf.Cos(w) + hoch * Mathf.Sin(w)) * r; if (!Trifft(p, ziel - (ziel - p).Normalized() * 0.7f)) offen++; }
                    float wahr = offen / 13f; bool istFrei = wahr > 0.5f, sagtFrei = shader > 0.5f;
                    if (istFrei) frei++;
                    fehler += Mathf.Abs(wahr - shader);
                    if (istFrei == sagtFrei) einig++; else { if (sagtFrei) zuHell++; else zuDunkel++; if (shader is > 0.02f and < 0.98f) rand++; else abseits++; }
                    if (Alt(p, o, schiffe) == istFrei) alt++;
                }
            }
            Zeile($"{name}: {zahl} Lampen im Wasser, Karten in {sicht.LetzteDauer:0.00} s neu gerechnet");
            Zeile($"  {paare} zufällige Paare aus Wasserpunkt und Lampe, davon {frei} frei und {paare - frei} verdeckt");
            Zeile($"  Shader und echter Strahl einig: {100.0 * einig / paare:0.0} %   zu hell {zuHell}, zu dunkel {zuDunkel}. Davon am weichen Rand eines Schattens {rand}, sonst {abseits}");
            Zeile($"  mittlere Abweichung der sichtbaren Lampenfläche {100 * fehler / paare:0.0} %");
            Zeile($"  altes Verfahren aus Auftrag I an denselben Paaren einig: {100.0 * alt / paare:0.0} %");
        }
        // Kasten je Schiff, geprüft am Austritt, wie bisher
        static bool Alt(Vector3 von, Vector3 nach, (Exemplar, Schiffe.Riss)[] schiffe)
        {
            var d = nach - von;
            foreach (var (e, r) in schiffe)
            {
                var o = e.GlobalPosition; float ix = 1 / (d.X + 1e-4f), iz = 1 / (d.Z + 1e-4f);
                float ax = (o.X - r.L * 0.49f - von.X) * ix, bx = (o.X + r.L * 0.46f - von.X) * ix, az = (o.Z - r.B / 2 + 0.5f - von.Z) * iz, bz = (o.Z + r.B / 2 - 0.5f - von.Z) * iz;
                float rein = Mathf.Max(Mathf.Max(Mathf.Min(ax, bx), Mathf.Min(az, bz)), 0), raus = Mathf.Min(Mathf.Min(Mathf.Max(ax, bx), Mathf.Max(az, bz)), 1);
                if (rein < raus && von.Y + d.Y * raus < o.Y + r.D + r.Luke + r.Lage * 2.4f) return false;
            }
            return true;
        }
        Zeile($"Sicht vom Wasser zur Lampe gegen echte Strahlen, {DateTime.Now:yyyy-MM-dd}, {RenderingServer.GetVideoAdapterName()}");
        await Lauf("Szene wie beim Start");
        szene.Feeder!.Position += new Vector3(-35, 0, 22); szene.Feeder.RotationDegrees = new Vector3(0, -9, 0);
        szene.Riese!.Visible = false;
        await Lauf("Feeder legt gerade ab, die A-Klasse ist weg");
        Stoffe.Wasser.SetShaderParameter("pruef_lampe", -1);
        File.WriteAllText(datei, aus.ToString());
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
            GD.Print($"{k}: Stunde {h.Stunde:0.00}, Ausleger {(h.Szene.Kran.Oben ? "hoch" : "flach")}, Kamera {h.Kamera.GlobalPosition:0.0}, Farbe „{h.Farbtext}“, Hub {h.Szene.Hubwagen[0].Teile["greifrahmen"].Position.Y:0.0} m");
        }
        GD.Print($"Anfang: Stunde {h.Stunde:0.00}, Kamera {h.Kamera.GlobalPosition:0.0}");
        foreach (var k in new[] { Key.Key2, Key.Key3, Key.Key1 }) await Taste(k, 3);
        foreach (var k in new[] { Key.T, Key.T, Key.B, Key.B, Key.Tab, Key.Tab, Key.Home, Key.F1, Key.F3, Key.C, Key.C, Key.L, Key.L }) await Taste(k);
        await Taste(Key.H, 4); await Taste(Key.H, 4);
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
