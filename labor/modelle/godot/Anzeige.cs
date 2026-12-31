using Godot;

namespace Portsim.Modelle;

/// <summary>Kurze Bedienhilfe und auf Wunsch Messwerte. Mehr Oberfläche hat die Probe nicht.</summary>
public partial class Anzeige : CanvasLayer
{
    private Label _hilfe = null!, _werte = null!, _laden = null!;
    private ColorRect _grund = null!;
    private bool _zeigeWerte;

    public override void _Ready()
    {
        _grund = new ColorRect { Color = new Color(0.07f, 0.09f, 0.11f) };
        _grund.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        AddChild(_grund);
        _laden = Text("Modelle und Texturen entstehen gerade …", 22);
        _laden.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.Center);
        _hilfe = Text("1 Tag   2 Abend   3 Nacht   T Zeit läuft   Tab nächstes Modell   C Farben des Terminals oder des gezeigten Modells   L Schriftzüge   B Ausleger   H Portalhubwagen   Ziehen: links schieben, rechts drehen   Rad: Zoom   WASD, QE, RF   F3 Messwerte   F1 Hilfe aus   Esc Ende"
            + (OS.GetName() == "macOS" ? "\nTrackpad: kneifen oder mit zwei Fingern wischen zoomt   Wahltaste und wischen: schieben" : ""), 17);
        _hilfe.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.BottomLeft, margin: 18);
        _hilfe.Visible = false;
        _werte = Text("", 16);
        _werte.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopLeft, margin: 18);
        _werte.Visible = false;
    }

    private Label Text(string t, int groesse)
    {
        var l = new Label { Text = t, MouseFilter = Control.MouseFilterEnum.Ignore };
        l.AddThemeFontSizeOverride("font_size", groesse);
        l.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.8f));
        l.AddThemeConstantOverride("shadow_offset_x", 1);
        l.AddThemeConstantOverride("shadow_offset_y", 1);
        AddChild(l);
        return l;
    }

    private VBoxContainer _regler = null!;

    /// <summary>Schieberegler unten rechts, von „links“ nach „rechts“. Mehrere stehen untereinander. „einheit“ zeigt den Wert als Zahl dahinter.</summary>
    public void Regler(string links, string rechts, float wert, System.Action<float> setze, float von = 0, float bis = 1, float schritt = 0.01f, string? einheit = null)
    {
        if (_regler == null)
        {
            _regler = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, GrowHorizontal = Control.GrowDirection.Begin, GrowVertical = Control.GrowDirection.Begin, Visible = false };
            AddChild(_regler);
            _regler.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.BottomRight, margin: 18);
            _regler.OffsetTop -= 34; _regler.OffsetBottom -= 34;
        }
        var reihe = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, Alignment = BoxContainer.AlignmentMode.End };
        _regler.AddChild(reihe);
        Label Wort(string t) { var l = Text(t, 17); RemoveChild(l); reihe.AddChild(l); return l; }
        Wort(links);
        var s = new HSlider { MinValue = von, MaxValue = bis, Step = schritt, Value = wert, CustomMinimumSize = new Vector2(240, 26), SizeFlagsVertical = Control.SizeFlags.ShrinkCenter, FocusMode = Control.FocusModeEnum.None };
        reihe.AddChild(s);
        string Zahl(double v) => einheit == null ? rechts : $"{v:0} {einheit}";
        var ende = Wort(Zahl(wert));
        s.ValueChanged += v => { setze((float)v); ende.Text = Zahl(v); };
        reihe.AddThemeConstantOverride("separation", 10);
    }

    public void Bereit() { _grund.Visible = _laden.Visible = false; _regler.Visible = _hilfe.Visible = Haupt.Wert("bilder") == null && Haupt.Wert("messen") == null; }
    public void Titel(string t)
    {
        if (_titel == null) { _titel = Text("", 26); _titel.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopRight, margin: 22); _titel.GrowHorizontal = Control.GrowDirection.Begin; }
        _titel.Text = t; _titel.Visible = Haupt.Wert("bilder") == null;
    }
    private Label? _titel;

    private HBoxContainer? _farbe;
    private Label _farbtext = null!;
    private readonly ColorRect[] _felder = new ColorRect[2];
    private Tween? _aus;
    /// <summary>Zeigt oben in der Mitte ein paar Sekunden lang, welche Farben jetzt gelten.</summary>
    public void Farbe(string text, Color[]? farben)
    {
        if (_farbe == null)
        {
            _farbe = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, GrowHorizontal = Control.GrowDirection.Both };
            _farbe.AddThemeConstantOverride("separation", 10);
            AddChild(_farbe);
            _farbe.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.CenterTop, margin: 22);
            for (int i = 0; i < 2; i++) _farbe.AddChild(_felder[i] = new ColorRect { CustomMinimumSize = new Vector2(34, 34), SizeFlagsVertical = Control.SizeFlags.ShrinkCenter, MouseFilter = Control.MouseFilterEnum.Ignore });
            _farbtext = Text("", 24); RemoveChild(_farbtext); _farbe.AddChild(_farbtext);
        }
        _farbtext.Text = text;
        for (int i = 0; i < 2; i++) { _felder[i].Visible = farben != null; if (farben != null) _felder[i].Color = farben[i]; }
        _farbe.Visible = Haupt.Wert("bilder") == null; _farbe.Modulate = Colors.White;
        _aus?.Kill(); _aus = CreateTween(); _aus.TweenInterval(5); _aus.TweenProperty(_farbe, "modulate:a", 0f, 0.6f);
    }
    public string Farbtext => _farbtext?.Text ?? "";

    public void HilfeUm() => _regler.Visible = _hilfe.Visible = !_hilfe.Visible;
    public void WerteUm() => _werte.Visible = _zeigeWerte = !_zeigeWerte;

    public void Zeige(double stunde, Kamera k)
    {
        if (!_zeigeWerte) return;
        var v = GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(v, true);
        _werte.Text = $"{Engine.GetFramesPerSecond():0} Bilder/s   Grafikkarte {RenderingServer.ViewportGetMeasuredRenderTimeGpu(v):0.0} ms ohne Spiegelbild\n"
            + $"{Performance.GetMonitor(Performance.Monitor.RenderTotalPrimitivesInFrame) / 1000:0} Tsd. Dreiecke   {Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame):0} Aufrufe\n"
            + $"{(int)stunde:00}:{(int)(stunde * 60) % 60:00} Sonnenzeit\n{k.Wo}";
    }
}
