using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Modelle;

/// <summary>Startet den Belastungstest: plant den Hafen, stellt ihn auf und führt dann Bilder, Flug oder Messung aus. Ohne Auftrag fliegt man frei.</summary>
public partial class Haupt : Node3D
{
    public Himmel Himmel { get; } = new();
    public Kamera Kamera { get; } = new();
    public Spiegel Spiegel { get; } = new();
    public Hafen Hafen { get; } = new();
    public Plan Plan { get; private set; } = null!;
    public const double Tag = 14.6, Abend = 19.35, Nacht = 23.5;
    public static readonly (string Name, double Stunde)[] Zeiten = { ("tag", Tag), ("abend", Abend), ("nacht", Nacht) };
    private double _stunde; private bool _fertig; private int _blick; private Label _text = null!;
    /// <summary>Rechenzeit für Verkehr, Krane und Lampenauswahl im letzten Bild, in Millisekunden.</summary>
    public double Stellzeit { get; private set; }

    public static string? Wert(string name)
    {
        foreach (string a in OS.GetCmdlineUserArgs()) if (a.StartsWith($"--{name}=")) return a[(name.Length + 3)..];
        return OS.GetCmdlineUserArgs().Contains($"--{name}") ? "" : null;
    }

    public override void _Ready() { ProcessPriority = 50; _ = Beginne(); }

    private async Task Beginne()
    {
        try
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            if (Wert("pruefen") != null) { GetTree().Quit(Pruefe()); return; }
            var uhr = System.Diagnostics.Stopwatch.StartNew();
            int stufe = int.Parse(Wert("stufe") ?? "1"); var menge = Menge.Stufe(stufe, float.Parse(Wert("faktor") ?? "1"));
            Fenster();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            var muster = Texturen.Muster(); var zeichnung = await Bodenzeichnung.Male(this);
            Stoffe.Lade(muster, zeichnung, await Gestaltungen.Male(this)); Massenstoffe.Lade(muster);
            RenderingServer.GlobalShaderParameterSet("alter", 0.35f); RenderingServer.GlobalShaderParameterSet("kranalter", 0.5f);
            GD.Print($"Texturen nach {uhr.ElapsedMilliseconds} ms");
            var plan = new Plan(menge); if (plan.Pruefe(GD.Print) > 0) throw new InvalidOperationException("Der Plan hat Fehler."); Plan = plan;
            GD.Print($"Plan nach {uhr.ElapsedMilliseconds} ms");
            Himmel.Baue(muster); AddChild(Himmel);
            AddChild(Hafen); Hafen.Baue(plan);
            AddChild(Kamera); Kamera.MakeCurrent();
            AddChild(Spiegel); Spiegel.Baue(Kamera, Himmel.FuerSpiegel());
            if (Wert("wellen") != null) Hafen.Seegang = 1;
            Zeit(Tag); Blicke(0);
            if (Wert("lampen") is { } la) Hafen.Lampen.Vorrat = int.Parse(la);
            GD.Print($"Bereit nach {uhr.ElapsedMilliseconds} ms");
            _text = new Label { Position = new Vector2(16, 12), Visible = false }; _text.AddThemeColorOverride("font_shadow_color", Colors.Black); AddChild(_text);
            if (Wert("fern") is { } fe) Kamera.Far = float.Parse(fe);
            _fertig = true;
            if (Wert("bilder") is { } ordner) { await Aufnahmen.Bilder(this, ordner); Ende(); }
            else if (Wert("messen") is { } ziel) { await Messung.Laufe(this, ziel, stufe); Ende(); }
            else if (Wert("flug") is { } f) { await Aufnahmen.Flug(this, f == "" ? 48 : float.Parse(f)); GetTree().Quit(); }
            else { _text.Visible = true; }
        }
        catch (Exception e) { GD.PrintErr(e.ToString()); OS.Kill(OS.GetProcessId()); }
    }

    /// <summary>Normal läuft der Test im Vollbild. Mit --still=1280x720 bleibt das Fenster außerhalb des Bildschirms und nimmt niemandem die Tastatur weg.</summary>
    private void Fenster()
    {
        var f = GetWindow();
        if (Wert("still") is { } s) { var g = s.Split('x'); f.Size = g.Length == 2 ? new Vector2I(int.Parse(g[0]), int.Parse(g[1])) : new Vector2I(1280, 720); return; }
        f.SetFlag(Window.Flags.NoFocus, false); f.Position = DisplayServer.ScreenGetPosition(DisplayServer.GetPrimaryScreen()); f.Mode = Window.ModeEnum.Fullscreen; f.GrabFocus();
    }

    /// <summary>Bildläufe beenden sich hart. Das normale Aufräumen der Grafik hängt manchmal minutenlang.</summary>
    private static void Ende() { GD.Print("ENDE"); OS.Kill(OS.GetProcessId()); }

    /// <summary>Prüft die Pläne aller Stufen, ohne etwas zu zeichnen. Von Stufe 5 mehrere Schritte.</summary>
    private int Pruefe()
    {
        int fehler = 0; var folge = new List<Menge> { Menge.Stufe(1), Menge.Stufe(2), Menge.Stufe(3), Menge.Stufe(4) };
        float f = 1; for (int i = 0; i < 6; i++) folge.Add(Menge.Stufe(5, f *= 1.25f));
        foreach (var m in folge) { try { var p = new Plan(m); fehler += p.Pruefe(GD.Print); Plan = p; fehler += Aufnahmen.PruefeFlug(this); } catch (Exception e) { fehler++; GD.PrintErr($"{m.Name}: {e}"); } }
        GD.Print(fehler == 0 ? "Alle Pläne in Ordnung" : $"{fehler} Fehler"); return fehler == 0 ? 0 : 1;
    }

    public double Stunde => _stunde;
    public void Zeit(double stunde)
    {
        _stunde = stunde; Himmel.Stelle(stunde, Spiegel.Umgebung);
        Hafen.Lampen.Stelle(Himmel.Lampen); Stoffe.Wasser.SetShaderParameter("himmelslicht", Himmel.Himmelslicht);
        // Schatten bewegter Dinge nur, solange die Lampen aus sind. Grund steht bei Sorte.Schatten
        _bewegteSchatten = Himmel.Lampen < 0.01f; Schatten(SchattenAn);
    }

    private bool _bewegteSchatten;
    public bool SchattenAn { get; private set; } = true;
    public void Schatten(bool an) { SchattenAn = an; Himmel.Sonne.ShadowEnabled = an; Hafen.Lampen.Schatten = an; Hafen.Verkehr.Schatten = an && _bewegteSchatten; Hafen.Krane.Schatten = an && _bewegteSchatten; }

    // ---------------------------------------------------------------- Blicke

    /// <summary>Kaiabschnitt für die nahen Blicke: ein großes Schiff liegt da, die Sonne steht davor, möglichst in der Mitte.</summary>
    public Modul Mitte => Plan.Module.Where(m => Plan.Schiffe_.Any(s => s.Modul == m && s.Gross)).OrderBy(m => (m.Seite == 0 ? 0 : 3) + MathF.Abs(m.Spalte - (Plan.Spalten - 1) / 2f) + MathF.Abs(m.Mole - (Plan.Molen - 1) / 2f)).First();

    public static readonly string[] Blicknamen = { "uebersicht", "mitte", "boden" };
    public (Vector3 Blick, float Abstand, float Gier, float Neigung) Blickpunkt(int i)
    {
        var p = Plan; var m = Mitte.Ort; float dreh = Mathf.RadToDeg(m.Basis.GetEuler().Y);
        if (i == 0)
        {
            // Der ganze Hafen von Südosten: so nah heran, dass alle Molen mit etwas Rand im Bild sind
            float g = 48, n = 33, hz = p.Halb - Plan.Becken / 2; var ecken = new[] { new Vector3(-120, 0, -hz), new(-120, 0, hz + 60), new(p.Laenge, 95, -hz), new(p.Laenge, 0, -hz - 60), new(p.Laenge + 8, 0, hz + 8), new(p.Laenge - 25, 30, hz + 62) };
            var f = GetWindow().Size; float hoch = MathF.Tan(Mathf.DegToRad(Kamera.Fov / 2)) * 0.93f, breit = hoch * f.X / MathF.Max(1, f.Y);
            var basis = Basis.LookingAt(-Kamera.Versatz(1, g, n), Vector3.Up); float r = -1e9f, l = -1e9f, o = -1e9f, u = -1e9f;
            foreach (var e in ecken) { var q = basis.Inverse() * e; r = MathF.Max(r, q.X + breit * q.Z); l = MathF.Max(l, -q.X + breit * q.Z); o = MathF.Max(o, q.Y + hoch * q.Z); u = MathF.Max(u, -q.Y + hoch * q.Z); }
            float fern = MathF.Max((r + l) / 2 / breit, (o + u) / 2 / hoch);
            // Links und rechts, oben und unten gleich viel Rand im Bild
            float Mitte(int achse) { float a = -20000, b = 20000; for (int k = 0; k < 40; k++) { float m = (a + b) / 2, gr = -1e9f, kl = 1e9f; foreach (var e in ecken) { var q = basis.Inverse() * e; float w = (q[achse] - m) / (fern - q.Z); gr = MathF.Max(gr, w); kl = MathF.Min(kl, w); } if (gr + kl > 0) a = m; else b = m; } return a; }
            var ort = basis * new Vector3(Mitte(0), Mitte(1), fern);
            float weit = ort.Y / MathF.Sin(Mathf.DegToRad(n)); var blick = ort - Kamera.Versatz(weit, g, n);
            return (blick, weit, g, n);
        }
        if (i == 1) return (m * new Vector3(20, 10, -30), 330, 35 + dreh, 24);
        return (m * new Vector3(-30, 9, -9), 70, 96 + dreh, 0);
    }
    public void Blicke(int i) { _blick = (i % 3 + 3) % 3; var b = Blickpunkt(_blick); if (_blick == 2) { var o = Mitte.Ort; Kamera.Frei(o * new Vector3(46, 2.6f, -27.2f), o * new Vector3(-60, 13, -8)); Kamera.Blick = o * new Vector3(6, 4, -18); Kamera.Abstand = 42; Kamera.Gier = 70; Kamera.Neigung = 4; } else Kamera.Stelle(b.Blick, b.Abstand, b.Gier, b.Neigung); }

    // ---------------------------------------------------------------- Je Bild

    public override void _Process(double delta)
    {
        if (!_fertig) return;
        // Aus großer Höhe wäre der Hafen im Dunst aus labor/modelle nicht zu sehen, und die Sonnenschatten endeten nach 320 m
        float hoch = Kamera.GlobalPosition.Y, dunst = Mathf.Lerp(0.0006f, 0.00013f, Mathf.SmoothStep(40, 500, hoch));
        Himmel.Umgebung.FogDensity = dunst; Spiegel.Umgebung.FogDensity = dunst;
        Himmel.Sonne.DirectionalShadowMaxDistance = Mathf.Clamp(hoch * 3.2f, 320, 5200);
        var uhr = System.Diagnostics.Stopwatch.StartNew(); Hafen.Stelle(Kamera); Stellzeit = uhr.Elapsed.TotalMilliseconds;
        if (_text.Visible) _text.Text = $"{Engine.GetFramesPerSecond()} Bilder/s   {Hafen.Plan.Menge.Name}: {Hafen.Plan.Menge.Container} Container, {Hafen.Plan.Menge.Fahrzeuge} Fahrzeuge, {Hafen.Plan.Menge.Schiffe} Schiffe\nLampen {Hafen.Lampen.Echte} von {Hafen.Lampen.Alle.Count}\nWASD und Mausrad fliegen, rechte Maustaste drehen, Tab Blick, 1 2 3 Tag Abend Nacht, H hohe Wellen, F1 Text weg, Esc Ende";
    }

    public override void _UnhandledKeyInput(InputEvent e)
    {
        if (!_fertig || Kamera.Gesperrt || e is not InputEventKey { Pressed: true, Echo: false } k) return;
        switch (k.PhysicalKeycode)
        {
            case Key.Key1: Zeit(Tag); break; case Key.Key2: Zeit(Abend); break; case Key.Key3: Zeit(Nacht); break;
            case Key.Tab: Blicke(_blick + 1); break; case Key.H: Hafen.Seegang = Hafen.Seegang > 0 ? 0 : 1; break;
            case Key.F1: _text.Visible = !_text.Visible; break; case Key.Escape: Ende(); break;
        }
    }
}
