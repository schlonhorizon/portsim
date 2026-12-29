using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using Godot;

/// <summary>
/// Freier Flug ohne Angaben. Messung: -- --messen --stufe=A --breite=2560 --hoehe=1440 --laeufe=3 --ausgabe=datei.json
/// Bilder zur Kontrolle: -- --fotos=ordner --stufe=A
/// </summary>
public partial class Main : Node3D
{
    enum Zustand { Frei, Vorlauf, Aufwaermen, Messen, Fotos }

    static string _stufe = "A";
    static bool _geladen;
    static Zustand _zustand = Zustand.Frei;
    static int _laeufe = 3;
    static string _ausgabe = "", _fotos = "";

    Hafen _hafen;
    Camera3D _kamera;
    Label _anzeige;
    Control _tafel;
    double _simzeit;

    // Messung
    readonly float[] _dt = new float[400_000], _t = new float[400_000];
    int _n;
    long _vorher, _anfang;
    double _gpu, _cpu, _auftraege, _dreiecke;
    double _maxAuftraege, _maxDreiecke, _maxVram, _maxRam;
    readonly List<string> _ergebnisse = new();

    // Fliegen
    float _gier, _nick, _tempo = 60;
    bool _gefangen, _fahrtFrei;
    double _fahrtZeit, _anzeigeUhr;
    int _bilder;
    float _laengstes;

    // Fotos
    static readonly float[] FotoZeiten = { 0, 7, 14, 19, 22, 25, 28, 31, 35, 38, 42, 45, 48, 50, 53 };
    int _foto, _warten;

    public override void _Ready()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        if (!_geladen) Angaben();
        _geladen = true;

        var uhr = Stopwatch.StartNew();
        _hafen = new Hafen(this, _stufe == "B");
        _kamera = new Camera3D { Fov = 60, Near = 0.2f, Far = 30000, Current = true };
        AddChild(_kamera);
        Oberflaeche();
        RenderingServer.ViewportSetMeasureRenderTime(GetViewport().GetViewportRid(), true);
        GD.Print($"Stufe {_stufe}: {Bestand()}");
        GD.Print($"Aufbau {uhr.ElapsedMilliseconds} ms, Kamerafahrt {_hafen.FahrtPruefen()}");

        if (_zustand == Zustand.Frei)
        {
            _tafel.Visible = true;
            _kamera.Position = new(-420, 130, 330);
            _kamera.LookAt(new(0, 0, -120));
            _gier = _kamera.Rotation.Y; _nick = _kamera.Rotation.X;
        }
        _anfang = Stopwatch.GetTimestamp();
        _vorher = _anfang;
    }

    static void Angaben()
    {
        int b = 0, h = 0;
        foreach (string a in OS.GetCmdlineUserArgs())
        {
            string[] t = a.Split('=', 2);
            string w = t.Length > 1 ? t[1] : "";
            switch (t[0])
            {
                case "--messen": _zustand = Zustand.Vorlauf; break;
                case "--stufe": _stufe = w.ToUpperInvariant() == "B" ? "B" : "A"; break;
                case "--breite": b = int.Parse(w); break;
                case "--hoehe": h = int.Parse(w); break;
                case "--laeufe": _laeufe = int.Parse(w); break;
                case "--ausgabe": _ausgabe = w; break;
                case "--fotos": _fotos = w; _zustand = Zustand.Fotos; break;
            }
        }
        DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
        Engine.MaxFps = 0;
        Vector2I schirm = DisplayServer.ScreenGetSize();
        if (b == 0) { b = schirm.X; h = schirm.Y; }
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, true);
        DisplayServer.WindowSetSize(new(b, h));
        DisplayServer.WindowSetPosition(DisplayServer.ScreenGetPosition());
    }

    string Bestand() =>
        $"{Statistik.Container - Statistik.ContainerSchiffe} Container im Lager, {Statistik.ContainerSchiffe} auf {_hafen.Schiffe} Schiffen, " +
        $"davon einzeln zeichenbar {Statistik.ContainerSichtbar}, {_hafen.Krane} Brücken, {_hafen.Lkw.Anzahl} Lkw. " +
        $"Dreiecke: Schiff {string.Join("/", Statistik.DreieckeSchiff)}, Kran {string.Join("/", Statistik.DreieckeKran)}, " +
        $"Lkw {string.Join("/", Statistik.DreieckeLkw)}, Container {Statistik.DreieckeContainer}, alle Blockkörper {Statistik.DreieckeHuellen}";

    void Oberflaeche()
    {
        var ebene = new CanvasLayer();
        AddChild(ebene);
        var p = new PanelContainer { Position = new(16, 16), Visible = false, MouseFilter = Control.MouseFilterEnum.Ignore };
        var stil = new StyleBoxFlat { BgColor = new(0.05f, 0.07f, 0.09f, 0.78f) };
        stil.SetContentMarginAll(14);
        stil.SetCornerRadiusAll(6);
        p.AddThemeStyleboxOverride("panel", stil);
        _anzeige = new Label();
        _anzeige.AddThemeFontSizeOverride("font_size", 20);
        p.AddChild(_anzeige);
        ebene.AddChild(p);
        _tafel = p;
    }

    void Kamera(float t)
    {
        var (ort, blick) = Fahrt.Bei(t);
        _kamera.Position = ort;
        _kamera.LookAt(blick);
    }

    public override void _Process(double delta)
    {
        long jetzt = Stopwatch.GetTimestamp();
        float dt = (float)((jetzt - _vorher) * 1000.0 / Stopwatch.Frequency);
        double seit = (jetzt - _anfang) / (double)Stopwatch.Frequency;
        _vorher = jetzt;

        switch (_zustand)
        {
            case Zustand.Frei:
                Fliegen((float)delta);
                Anzeigen(delta, dt);
                break;
            case Zustand.Vorlauf:       // zwei Sekunden, bis alles geladen ist
                Kamera(0);
                if (seit > 2) Neu(Zustand.Aufwaermen);
                break;
            case Zustand.Aufwaermen:    // die ganze Fahrt einmal in 20 Sekunden, ohne Wertung
                _simzeit = seit;
                Kamera((float)seit * 3);
                if (seit * 3 >= Fahrt.Dauer) Neu(Zustand.Messen);
                break;
            case Zustand.Messen:
                if (seit >= Fahrt.Dauer) { Auswerten(); return; }
                if (_n < 0) _n = 0;     // das erste Bild enthält das Umschalten
                else { _dt[_n] = dt; _t[_n] = (float)seit; _n++; Zaehlen(); }
                _simzeit = seit;
                Kamera((float)seit);
                break;
            case Zustand.Fotos:
                Fotografieren();
                break;
        }
        _hafen.Bewegen(_simzeit, _kamera.Position);
    }

    void Neu(Zustand z)
    {
        _zustand = z;
        _n = -1;
        _gpu = _cpu = _auftraege = _dreiecke = _maxAuftraege = _maxDreiecke = _maxVram = _maxRam = 0;
        GC.Collect();
        _anfang = Stopwatch.GetTimestamp();
        _vorher = _anfang;
    }

    static double Wert(Performance.Monitor m) => Performance.GetMonitor(m);

    void Zaehlen()
    {
        Rid v = GetViewport().GetViewportRid();
        _gpu += RenderingServer.ViewportGetMeasuredRenderTimeGpu(v);
        _cpu += RenderingServer.ViewportGetMeasuredRenderTimeCpu(v) + RenderingServer.GetFrameSetupTimeCpu();
        double a = Wert(Performance.Monitor.RenderTotalDrawCallsInFrame), d = Wert(Performance.Monitor.RenderTotalPrimitivesInFrame);
        _auftraege += a; _dreiecke += d;
        _maxAuftraege = Math.Max(_maxAuftraege, a);
        _maxDreiecke = Math.Max(_maxDreiecke, d);
        _maxVram = Math.Max(_maxVram, Wert(Performance.Monitor.RenderVideoMemUsed));
    }

    static string Z(double w, string f = "0.000") => w.ToString(f, CultureInfo.InvariantCulture);

    void Auswerten()
    {
        using (var p = Process.GetCurrentProcess()) _maxRam = p.WorkingSet64;
        var dt = _dt.AsSpan(0, _n).ToArray();
        double mittel = dt.Average(d => (double)d);
        var sortiert = dt.OrderByDescending(d => d).ToArray();
        int prozent = Math.Max(1, (int)Math.Ceiling(_n * 0.01));
        double langsam = sortiert.Take(prozent).Average(d => (double)d);
        double grenze = sortiert[prozent - 1];
        var teile = Fahrt.Abschnitte.Select(a =>
        {
            var w = Enumerable.Range(0, _n).Where(i => _t[i] >= a.Von && _t[i] < a.Bis).Select(i => (double)_dt[i]).ToArray();
            return $"\"{a.Name}\": {Z(w.Length > 0 ? w.Average() : 0)}";
        });
        int laengstes = Array.IndexOf(dt, sortiert[0]);
        _ergebnisse.Add("    {" +
            $"\"bilder\": {_n}, \"mittel_ms\": {Z(mittel)}, \"langsamstes_prozent_ms\": {Z(langsam)}, \"perzentil_99_ms\": {Z(grenze)}, " +
            $"\"verhaeltnis\": {Z(langsam / mittel, "0.00")}, \"laengstes_ms\": {Z(sortiert[0])}, \"laengstes_bei_s\": {Z(_t[laengstes], "0.0")}, " +
            $"\"grafikkarte_ms\": {Z(_gpu / _n)}, \"zeichnen_prozessor_ms\": {Z(_cpu / _n)}, " +
            $"\"auftraege_mittel\": {Z(_auftraege / _n, "0")}, \"auftraege_max\": {Z(_maxAuftraege, "0")}, " +
            $"\"dreiecke_mittel\": {Z(_dreiecke / _n, "0")}, \"dreiecke_max\": {Z(_maxDreiecke, "0")}, " +
            $"\"grafikspeicher_godot_mb\": {Z(_maxVram / 1048576, "0")}, \"arbeitsspeicher_mb\": {Z(_maxRam / 1048576, "0")}, " +
            $"\"abschnitte_ms\": {{{string.Join(", ", teile)}}}}}");
        GD.Print(_ergebnisse[^1]);
        if (_ergebnisse.Count < _laeufe) { Neu(Zustand.Messen); return; }

        Vector2I g = (Vector2I)GetViewport().GetVisibleRect().Size;
        var s = new StringBuilder("{\n");
        s.Append($"  \"stufe\": \"{_stufe}\",\n  \"aufloesung\": \"{g.X}x{g.Y}\",\n");
        s.Append($"  \"godot\": \"{Engine.GetVersionInfo()["string"]}\",\n  \"fertige_fassung\": {(OS.HasFeature("template_release") ? "true" : "false")},\n");
        s.Append($"  \"grafikkarte\": \"{RenderingServer.GetVideoAdapterName()}\",\n  \"schnittstelle\": \"{RenderingServer.GetCurrentRenderingDriverName()} {RenderingServer.GetVideoAdapterApiVersion()}\",\n");
        s.Append($"  \"prozessor\": \"{OS.GetProcessorName().Trim()}\",\n  \"bestand\": \"{Bestand()}\",\n");
        s.Append($"  \"laeufe\": [\n{string.Join(",\n", _ergebnisse)}\n  ]\n}}\n");
        if (_ausgabe != "") System.IO.File.WriteAllText(_ausgabe, s.ToString());
        SetProcess(false);
        GetTree().Quit();
    }

    void Fotografieren()
    {
        if (_foto >= FotoZeiten.Length) { GetTree().Quit(); return; }
        _simzeit = FotoZeiten[_foto];
        Kamera(FotoZeiten[_foto]);
        if (++_warten < 12) return;
        string name = $"{_stufe}-{FotoZeiten[_foto]:00}.png";
        GetViewport().GetTexture().GetImage().SavePng(System.IO.Path.Combine(_fotos, name));
        GD.Print($"{name}: {Wert(Performance.Monitor.RenderTotalDrawCallsInFrame):0} Aufträge, {Wert(Performance.Monitor.RenderTotalPrimitivesInFrame) / 1e6:0.00} Mio. Dreiecke, " +
                 $"{RenderingServer.ViewportGetMeasuredRenderTimeGpu(GetViewport().GetViewportRid()):0.00} ms Grafikkarte");
        Rid v = GetViewport().GetViewportRid();
        int I(RenderingServer.ViewportRenderInfoType t, RenderingServer.ViewportRenderInfo i) => RenderingServer.ViewportGetRenderInfo(v, t, i);
        GD.Print($"    davon sichtbar {I(RenderingServer.ViewportRenderInfoType.Visible, RenderingServer.ViewportRenderInfo.DrawCallsInFrame)}, Schatten {I(RenderingServer.ViewportRenderInfoType.Shadow, RenderingServer.ViewportRenderInfo.DrawCallsInFrame)}");
        _foto++;
        _warten = 0;
    }

    void Fliegen(float d)
    {
        _simzeit += d;
        if (_fahrtFrei)
        {
            _fahrtZeit += d;
            Kamera((float)(_fahrtZeit % Fahrt.Dauer));
            _gier = _kamera.Rotation.Y; _nick = _kamera.Rotation.X;
            return;
        }
        static float T(Key a, Key b) => (Input.IsPhysicalKeyPressed(a) ? 1 : 0) - (Input.IsPhysicalKeyPressed(b) ? 1 : 0);
        _kamera.Rotation = new(_nick, _gier, 0);
        Basis b = _kamera.Basis;
        Vector3 r = b.X * T(Key.D, Key.A) - b.Z * T(Key.W, Key.S) + Vector3.Up * T(Key.E, Key.Q);
        if (r.LengthSquared() > 0)
            _kamera.Position += r.Normalized() * _tempo * (Input.IsPhysicalKeyPressed(Key.Shift) ? 5 : 1) * d;
        Vector3 p = _kamera.Position;
        _kamera.Position = new(Mathf.Clamp(p.X, -4000, 4000), Mathf.Clamp(p.Y, p.Z > 0 ? -3 : 1, 3000), Mathf.Clamp(p.Z, -4000, 4000));
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (_zustand != Zustand.Frei) return;
        if (e is InputEventMouseMotion m && _gefangen)
        {
            _gier -= m.Relative.X * 0.0022f;
            _nick = Mathf.Clamp(_nick - m.Relative.Y * 0.0022f, -1.55f, 1.55f);
        }
        else if (e is InputEventMouseButton { Pressed: true } k)
        {
            if (k.ButtonIndex == MouseButton.WheelUp) _tempo = Mathf.Min(_tempo * 1.25f, 800);
            else if (k.ButtonIndex == MouseButton.WheelDown) _tempo = Mathf.Max(_tempo / 1.25f, 2);
            else Fangen(true);
        }
        else if (e is InputEventKey { Pressed: true, Echo: false } t)
            switch (t.PhysicalKeycode)
            {
                case Key.Escape: if (_gefangen) Fangen(false); else GetTree().Quit(); break;
                case Key.F1: _tafel.Visible = !_tafel.Visible; break;
                case Key.F2: _fahrtFrei = !_fahrtFrei; _fahrtZeit = 0; break;
                case Key.F3:
                    bool an = DisplayServer.WindowGetVsyncMode() == DisplayServer.VSyncMode.Disabled;
                    DisplayServer.WindowSetVsyncMode(an ? DisplayServer.VSyncMode.Enabled : DisplayServer.VSyncMode.Disabled);
                    break;
                case Key.Key1: Wechseln("A"); break;
                case Key.Key2: Wechseln("B"); break;
            }
    }

    void Fangen(bool an)
    {
        _gefangen = an;
        Input.MouseMode = an ? Input.MouseModeEnum.Captured : Input.MouseModeEnum.Visible;
    }

    void Wechseln(string stufe)
    {
        if (stufe == _stufe) return;
        _stufe = stufe;
        Fangen(false);
        GetTree().ReloadCurrentScene();
    }

    void Anzeigen(double delta, float dt)
    {
        _anzeigeUhr += delta;
        _bilder++;
        _laengstes = Math.Max(_laengstes, dt);
        if (_anzeigeUhr < 0.5) return;
        Rid v = GetViewport().GetViewportRid();
        double ms = _anzeigeUhr * 1000 / _bilder;
        _anzeige.Text =
            $"Stufe {_stufe}\n" +
            $"Bildzeit            {ms:0.0} ms  ({1000 / ms:0} Bilder/s), längstes {_laengstes:0.0} ms\n" +
            $"davon Grafikkarte   {RenderingServer.ViewportGetMeasuredRenderTimeGpu(v):0.0} ms\n" +
            $"Zeichenaufträge     {Wert(Performance.Monitor.RenderTotalDrawCallsInFrame):0}\n" +
            $"Dreiecke            {Wert(Performance.Monitor.RenderTotalPrimitivesInFrame) / 1e6:0.0} Mio.\n" +
            $"Grafikspeicher      {Wert(Performance.Monitor.RenderVideoMemUsed) / 1048576:0} MB\n" +
            $"Bildsynchronisation {(DisplayServer.WindowGetVsyncMode() == DisplayServer.VSyncMode.Disabled ? "aus" : "an")}\n\n" +
            $"Klick: umsehen   WASD: fliegen   E/Q: hoch/runter\nShift: schnell   Mausrad: Tempo ({_tempo:0} m/s)\n" +
            "1/2: Stufe A/B   F1: Anzeige   F2: Kamerafahrt\nF3: Bildsynchronisation   Esc: Maus frei, dann beenden";
        _anzeigeUhr = 0; _bilder = 0; _laengstes = 0;
    }
}
