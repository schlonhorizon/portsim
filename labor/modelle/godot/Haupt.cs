using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Modelle;

/// <summary>Setzt die Ecke zusammen, stellt Tageszeit und Kamera und bedient die wenigen Tasten.</summary>
public partial class Haupt : Node3D
{
    public Himmel Himmel { get; } = new();
    public Kamera Kamera { get; } = new();
    public Spiegel Spiegel { get; } = new();
    public Szene Szene { get; } = new();
    private Anzeige _anzeige = null!;
    private double _stunde = 14.6, _stundeZiel = 14.6;
    private bool _laeuft, _fertig;

    public const double Tag = 14.6, Abend = 19.35, Nacht = 23.5;

    /// <summary>Blickpunkte, durchzuschalten mit Tab. Name, Blick, Abstand, Gier, Neigung.</summary>
    public static readonly (string Name, Vector3 Blick, float Abstand, float Gier, float Neigung)[] Blicke =
    {
        ("uebersicht", new(6, 8, -24), 128, 32, 21),
        ("kai", new(-12, 6, -8), 52, 58, 7),
        ("zugmaschine", new(-12.5f, 2.0f, -15.2f), 13, 48, 11),
        ("stapel", new(16, 4.5f, -50), 34, 28, 13),
        ("bruecke", new(-14, 27, -10), 82, -38, -3),
        ("mauer", new(-18, -0.8f, 0), 13, 28, 9),
        ("boden", new(16, 0, -24), 24, -30, 32),
        ("oben", new(0, 0, -20), 125, 0, 89),
        // Ab hier je Modell ein Blick, der Name ist die Kennung im Katalog
        ("containerbruecke-40", new(-54, 22, -4), 105, -48, 14),
        ("containerbruecke-55", new(-14, 24, -4), 115, 38, 12),
        ("containerbruecke-70", new(28, 28, 0), 140, 42, 12),
        ("container-40", new(-60, 5, -50), 17, 14, 8),
        ("mensch-klemmbrett", new(-29.4f, 1.1f, -46.8f), 3.8f, 160, 8),
        ("zugmaschine-terminal", new(-9, 1.8f, -14.5f), 14, 40, 9),
        ("sattelzug", new(-20, 2, -43.1f), 17, 122, 10),
        ("reach-stacker-45t", new(-21, 2.4f, -57), 16, -60, 12),
        ("hafenmobilkran", new(-110, 16, -12), 70, 140, 8),
        ("portalhubwagen-3", new(-90, 5.6f, -21.5f), 23, 28, 7),
        ("portalhubwagen-4", new(-82, 7.4f, -38.2f), 27, 20, 9),
        ("radlader", new(-156.5f, 1.9f, -27), 13, -38, 12),
        ("muldenkipper", new(-152.4f, 1.8f, -18.8f), 15, 58, 12),
        ("containerfeeder", new(-95, 8, 14), 190, 45, 10),
        ("a-klasse", new(277, 16, 30), 370, 42, 12),
    };
    public const int Szenenblicke = 8;
    private int _blick;

    public override void _Ready() => _ = Beginne();

    public static string? Wert(string name)
    {
        foreach (string a in OS.GetCmdlineUserArgs()) if (a.StartsWith($"--{name}=")) return a[(name.Length + 3)..];
        return OS.GetCmdlineUserArgs().Contains($"--{name}") ? "" : null;
    }

    private async Task Beginne()
    {
        try
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            var uhr = System.Diagnostics.Stopwatch.StartNew();
            if (Wert("glb") is { } glb) { Glb.Alle(glb, Katalog.Alle()); GetTree().Quit(); return; }
            if (Wert("pruefen") != null) { GetTree().Quit(Katalog.Pruefe()); return; }
            _anzeige = new Anzeige();
            AddChild(_anzeige);
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            var muster = Texturen.Muster();
            var zeichnung = await Bodenzeichnung.Male(this);
            Stoffe.Lade(muster, zeichnung, await Gestaltungen.Male(this));
            GD.Print($"Texturen {uhr.ElapsedMilliseconds} ms");
            Himmel.Baue(muster);
            AddChild(Himmel);
            AddChild(Szene);
            Szene.Baue(muster);
            AddChild(Kamera);
            Kamera.MakeCurrent();
            AddChild(Spiegel);
            Spiegel.Baue(Kamera, Himmel.FuerSpiegel());
            Zeit(Tag, true);
            if (Wert("alter") is { } al) Bodenalter = float.Parse(al);
            _anzeige.Regler("Boden neu", "alt", Bodenalter, v => Bodenalter = v);
            if (Wert("kranalter") is { } ka) Kranalter = float.Parse(ka);
            _anzeige.Regler("Krane neu", "alt", Kranalter, v => Kranalter = v);
            _anzeige.Regler("Kamera mindestens", "", Kamera.MindestTempo, v => Kamera.MindestTempo = v, 40, 200, 5, "m/s");
            // Der Mac hat deutlich weniger Grafikleistung: 3D-Bild kleiner rechnen und hochskalieren. Der Regler ändert es im Programm
            if (OS.GetName() == "macOS")
            {
                var fenster = GetWindow();
                fenster.Scaling3DMode = Viewport.Scaling3DModeEnum.Fsr;
                fenster.Scaling3DScale = 0.5f;
                fenster.Msaa3D = Viewport.Msaa.Msaa2X;
                _anzeige.Regler("Bildschärfe", "", 50, v => fenster.Scaling3DScale = v / 100, 35, 100, 5, "%");
                if (Wert("direkt") != null) Himmel.Indirekt = false;
                _anzeige.Regler("Indirektes Licht aus", "an", Himmel.Indirekt ? 1 : 0, v => Himmel.Indirekt = v > 0.5f, 0, 1, 1);
            }
            Blicke_(0, true);
            GD.Print($"Bereit nach {uhr.ElapsedMilliseconds} ms");
            if (Wert("oben") != null) Szene.AuslegerUm(true);
            if (Wert("farbe") is { } fa) Terminalfarbe(int.Parse(fa));
            if (Wert("hubwagen") != null) { Szene.HubwagenUm(); }
            _fertig = true;
            _anzeige.Bereit();
            if (Wert("katze") is { } kat) { float[] kz = kat.Split(',').Select(float.Parse).ToArray(); for (int i = 0; i < 3; i++) { Szene.Kraene[i].KatzeZ = kz[i]; Szene.Kraene[i].Sofort(); } }
            if (Wert("flackern") is { } fl) { await Aufnahmen.Flackern(this, fl); Ende(); }
            else if (Wert("bilder") is { } ordner) { await Aufnahmen.Mache(this, ordner); Ende(); }
            else if (Wert("tasten") != null) { await Aufnahmen.Tasten(this); Ende(); }
            else if (Wert("finger") is { Length: > 0 } fi) { await Aufnahmen.Finger(this, fi); Ende(); }
            else if (Wert("strahlen") is { } st) { await Aufnahmen.Strahlen(this, st); Ende(); }
            else if (Wert("messen") is { } datei) { await Aufnahmen.Miss(this, datei); Ende(); }
        }
        catch (Exception e)
        {
            GD.PrintErr(e.ToString());
            Ende(); // das normale Aufräumen kann nach einem Fehler minutenlang hängen
        }
    }

    /// <summary>Alter des Bodens, 0 frisch asphaltiert bis 1 sehr alt.</summary>
    public float Bodenalter { get => _bodenalter; set { _bodenalter = Mathf.Clamp(value, 0, 1); RenderingServer.GlobalShaderParameterSet("alter", _bodenalter); } }
    private float _bodenalter = 0.35f;

    /// <summary>Zustand der Krane, 0 frisch lackiert bis 1 ausgeblichen und rostig.</summary>
    public float Kranalter { get => _kranalter; set { _kranalter = Mathf.Clamp(value, 0, 1); RenderingServer.GlobalShaderParameterSet("kranalter", _kranalter); } }
    private float _kranalter = 0.5f;

    public double Stunde => _stunde;

    public void Zeit(double stunde, bool sofort)
    {
        _stundeZiel = stunde;
        if (sofort) { _stunde = stunde; Setze(); }
    }

    /// <summary>Bildläufe beenden sich hart. Das normale Aufräumen der Grafik hängt manchmal minutenlang.</summary>
    private static void Ende() => OS.Kill(OS.GetProcessId());

    public void Blicke_(int i, bool sofort)
    {
        _blick = (i % Blicke.Length + Blicke.Length) % Blicke.Length;
        var b = Blicke[_blick];
        Kamera.Stelle(b.Blick, b.Abstand, b.Gier, b.Neigung, sofort);
        _anzeige.Titel(_blick < Szenenblicke ? "" : Katalog.Alle().FirstOrDefault(m => m.Id == b.Name)?.Name ?? b.Name);
    }

    /// <summary>Haupt- und Zweitfarbe. Taste C geht sie der Reihe nach durch.</summary>
    public static readonly (string Name, Color Haupt, Color Zweit)[] Paare =
    {
        ("Rot und Weiß", new(0.72f, 0.07f, 0.045f), new(0.84f, 0.85f, 0.84f)), ("Blau und Weiß", new(0.03f, 0.17f, 0.42f), new(0.84f, 0.85f, 0.84f)), ("Gelb und Anthrazit", new(0.88f, 0.55f, 0.04f), new(0.13f, 0.14f, 0.15f)),
        ("Grün und Weiß", new(0.02f, 0.29f, 0.15f), new(0.84f, 0.85f, 0.84f)), ("Weiß und Blau", new(0.82f, 0.83f, 0.82f), new(0.04f, 0.20f, 0.46f)), ("Magenta und Grau", new(0.52f, 0.015f, 0.24f), new(0.40f, 0.42f, 0.44f)),
    };
    private int _farbe = -1;
    private readonly System.Collections.Generic.Dictionary<string, int> _einzeln = new();
    private bool _schrift = true;

    /// <summary>
    /// In den Szenen bekommen alle Geräte des Terminals das nächste Farbpaar. Zeigt der Blick ein einzelnes Modell, weicht nur dieses ab.
    /// Nach dem letzten Paar kommt wieder die Werksfarbe, beim einzelnen Modell wieder die des Terminals. Fahrzeuge von Kunden behalten in den Szenen ihre Farbe.
    /// </summary>
    private void Umfaerben()
    {
        string id = _blick < Szenenblicke ? "" : Blicke[_blick].Name;
        if (id == "") Terminalfarbe(_farbe + 1 >= Paare.Length ? -1 : _farbe + 1);
        else
        {
            int n = _einzeln.GetValueOrDefault(id, -1) + 1; if (n >= Paare.Length) n = -1;
            if (n < 0) _einzeln.Remove(id); else _einzeln[id] = n;
            var alle = Exemplare().Where(e => e.Modell.Id == id).ToList();
            foreach (var e in alle) Faerbe(e);
            _anzeige.Farbe(alle.Count == 0 ? "Hier gibt es nichts zu färben" : n >= 0 ? Paare[n].Name : Szene.Geraete.Contains(alle[0]) ? "wie das Terminal" : "eigene Farbe", alle.Count == 0 ? null : alle[0].Farben);
        }
    }

    /// <summary>Farbpaar für alle Geräte des Terminals, −1 ist die Werksfarbe. Geräte mit eigener Farbe bleiben, wie sie sind.</summary>
    public void Terminalfarbe(int n)
    {
        _farbe = n;
        foreach (var e in Szene.Geraete) Faerbe(e);
        int eigen = Szene.Geraete.Count(e => _einzeln.ContainsKey(e.Modell.Id));
        _anzeige.Farbe("Terminal: " + (n < 0 ? "Werksfarben" : Paare[n].Name) + (eigen > 0 ? $", {eigen} {(eigen == 1 ? "Gerät weicht" : "Geräte weichen")} ab" : ""), n < 0 ? null : new[] { Paare[n].Haupt, Paare[n].Zweit });
    }

    private void Faerbe(Exemplar e)
    {
        int n = _einzeln.GetValueOrDefault(e.Modell.Id, Szene.Geraete.Contains(e) ? _farbe : -1);
        e.Faerbe(n < 0 ? e.Eigen[0] : Paare[n].Haupt, n < 0 || !e.Modell.Zweitfarbe ? e.Eigen[1] : Paare[n].Zweit, e.Eigen[2]);
    }
    public string Farbtext => _anzeige.Farbtext;
    private System.Collections.Generic.IEnumerable<Exemplar> Exemplare() => Szene.FindChildren("*", "Node3D", true, false).OfType<Exemplar>();

    private void Setze()
    {
        Himmel.Stelle(_stunde, Spiegel.Umgebung);
        Szene.Lichter(Himmel.Lampen, Himmel.Dunkelheit);
        Stoffe.Wasser.SetShaderParameter("himmelslicht", Himmel.Himmelslicht);
    }

    public override void _Process(double delta)
    {
        if (!_fertig) return;
        if (_laeuft) _stundeZiel = _stunde = (_stunde + delta * 0.25) % 24;
        else if (Math.Abs(_stunde - _stundeZiel) > 0.002)
        {
            double weg = _stundeZiel - _stunde;
            if (weg > 12) weg -= 24;
            if (weg < -12) weg += 24;
            _stunde = (_stunde + weg * Math.Min(1, delta * 2.2) + 24) % 24;
            if (Math.Abs(_stunde - _stundeZiel) < 0.01) _stunde = _stundeZiel;
        }
        else { _anzeige.Zeige(_stunde, Kamera); return; }
        Setze();
        _anzeige.Zeige(_stunde, Kamera);
    }

    public override void _UnhandledKeyInput(InputEvent e)
    {
        if (!_fertig || e is not InputEventKey { Pressed: true, Echo: false } k) return;
        switch (k.PhysicalKeycode)
        {
            case Key.Key1: _laeuft = false; Zeit(Tag, false); break;
            case Key.Key2: _laeuft = false; Zeit(Abend, false); break;
            case Key.Key3: _laeuft = false; Zeit(Nacht, false); break;
            case Key.T: _laeuft = !_laeuft; break;
            case Key.B: Szene.AuslegerUm(); break;
            case Key.H: Szene.HubwagenUm(); break;
            case Key.Tab: Blicke_(_blick + (k.ShiftPressed ? -1 : 1), false); break;
            case Key.Home: Blicke_(0, false); break;
            case Key.C: Umfaerben(); break;
            case Key.L: _schrift = !_schrift; foreach (var x in Exemplare()) x.Schrift = _schrift; break;
            case Key.F1: _anzeige.HilfeUm(); break;
            case Key.F3: _anzeige.WerteUm(); break;
            case Key.F12:
                string ordner = OS.GetUserDataDir() + "/bilder";
                DirAccess.MakeDirRecursiveAbsolute(ordner);
                GetViewport().GetTexture().GetImage().SavePng($"{ordner}/look-{DateTime.Now:yyyy-MM-dd-HHmmss}.png");
                break;
            case Key.Escape: GetTree().Quit(); break;
        }
    }
}
