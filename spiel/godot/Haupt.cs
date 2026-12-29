using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Godot;
using Portsim.Simulation;
using Container = Portsim.Simulation.Container;

namespace Portsim.Bild;

/// <summary>Verbindet Simulation, Bild und Bedienung. Das Bild liest den Hafen nur, jede Änderung geht als Befehl hinein.</summary>
public partial class Haupt : Node3D
{
    private const string KartenName = "demo", HafenName = "demo", Schnellstand = "Schnellstand", Endung = ".portsim";

    private readonly Zeitgeber _zeit = new();
    private readonly Landschaft _landschaft = new();
    private readonly Himmel _himmel = new();
    private readonly Messwerte _messwerte = new();
    private readonly Hafenbild _hafen = new();
    private Container? _container; // bleibt nach der Abfahrt bekannt, damit die Reise bis zum Ende zu sehen ist
    private bool _folgt;
    private Einstellungen _einstellungen = null!;
    private int _stufe = 1, _letzteStufe = 1;
    private long _verlorenZuletzt, _echtUs, _echtMs;
    private int _echterFaktor = int.MaxValue;

    public Welt Welt { get; private set; } = null!;
    public Kamera Kamera { get; } = new();
    public Oberflaeche Oberflaeche { get; } = new();
    public string Ordner { get; private set; } = "";

    /// <summary>0 ist Pause, sonst die Nummer der Tempostufe.</summary>
    public int Stufe
    {
        get => _stufe;
        set
        {
            _stufe = Mathf.Clamp(value, 0, _einstellungen.Tempostufen.Length);
            if (_stufe > 0) _letzteStufe = _stufe;
        }
    }

    public bool Vollbild
    {
        get => DisplayServer.WindowGetMode() is DisplayServer.WindowMode.Fullscreen or DisplayServer.WindowMode.ExclusiveFullscreen;
        set => DisplayServer.WindowSetMode(value ? DisplayServer.WindowMode.Fullscreen : DisplayServer.WindowMode.Maximized);
    }

    public bool Synchron
    {
        get => DisplayServer.WindowGetVsyncMode() != DisplayServer.VSyncMode.Disabled;
        set => DisplayServer.WindowSetVsyncMode(value ? DisplayServer.VSyncMode.Enabled : DisplayServer.VSyncMode.Disabled);
    }

    public bool Raster { get => _landschaft.Raster; set => _landschaft.Raster = value; }

    public override void _Ready()
    {
        var angaben = OS.GetCmdlineUserArgs();
        string? test = angaben.FirstOrDefault(a => a.StartsWith("--test="))?["--test=".Length..];
        Ordner = test ?? ProjectSettings.GlobalizePath("user://");
        try
        {
            _einstellungen = Einstellungen.Lies(Inhalt("einstellungen.json"));
            Welt = Frisch(KartenName);
        }
        catch (Exception e) when (e is IOException or InvalidDataException or System.Text.Json.JsonException or KeyNotFoundException or InvalidOperationException)
        {
            GD.PushError(e.ToString());
            OS.Alert($"Die Dateien im Ordner „inhalte“ fehlen oder sind fehlerhaft.\n\n{e.Message}", "PORTSIM kann nicht starten");
            GetTree().Quit(1);
            SetProcess(false);
            SetProcessUnhandledInput(false);
            return;
        }
        GetWindow().SizeChanged += PasseGroesseAn;
        PasseGroesseAn();
        AddChild(_himmel);
        AddChild(_landschaft);
        AddChild(Kamera);
        AddChild(Oberflaeche);
        AddChild(_messwerte);
        AddChild(_hafen);
        _landschaft.Baue(Welt.Karte);
        _hafen.Baue(Welt);
        Kamera.Beginne(Welt.Karte);
        Kamera.MakeCurrent();
        Kamera.Losgelassen = () => _folgt = false;
        Oberflaeche.Baue(this, _einstellungen.Tempostufen);
        _messwerte.Beginne(Path.Combine(Ordner, "messwerte"));
        if (test != null) AddChild(new Selbsttest(this));
    }

    /// <summary>Die Oberfläche ist für 1440 Zeilen gezeichnet und passt sich dem Bildschirm an.</summary>
    private void PasseGroesseAn() => GetWindow().ContentScaleFactor = Mathf.Clamp(GetWindow().Size.Y / 1440f * 1.1f, 0.75f, 2.5f);

    private static string Inhalt(string datei)
    {
        string ordner = OS.HasFeature("editor") ? ProjectSettings.GlobalizePath("res://../inhalte") : Path.Combine(Path.GetDirectoryName(OS.GetExecutablePath())!, "inhalte");
        return File.ReadAllText(Path.Combine(ordner, datei));
    }

    private Welt Frisch(string karte)
    {
        if (karte.Length == 0 || karte.Any(z => !char.IsAsciiLetterOrDigit(z) && z is not ('-' or '_'))) throw new InvalidDataException("Unerlaubter Kartenname");
        return new Welt(_einstellungen, Karte.Lies(Inhalt($"karten/{karte}.json")), Hafenplan.Lies(Inhalt($"haefen/{HafenName}.json"))) { Gemeldet = Zurueck };
    }

    private void Zurueck(Rueckmeldung r)
    {
        if (!r.Geklappt) Oberflaeche.Melde(r.Grund, problem: true);
    }

    public override void _Process(double delta)
    {
        bool pause = _stufe == 0 || Oberflaeche.MenueOffen;
        Kamera.Gesperrt = Oberflaeche.MenueOffen;
        int faktor = pause ? 0 : _einstellungen.Tempostufen[_stufe - 1];
        ulong vorher = Time.GetTicksUsec();
        Welt.FuehreAus();
        int takte = pause ? 0 : _zeit.Rechne(Welt, (long)(delta * 1_000_000), faktor, vorTakt: _hafen.VorTakt);
        _messwerte.Simulation((Time.GetTicksUsec() - vorher) / 1000.0, takte);

        // Schafft der Rechner das Tempo nicht, sagt das Spiel es ehrlich
        _echtUs += (long)(delta * 1_000_000) * faktor;
        _echtMs += (long)(delta * 1_000_000);
        if (_echtMs > 1_000_000)
        {
            long verloren = _zeit.VerlorenUs - _verlorenZuletzt;
            _echterFaktor = verloren > _echtUs / 20 ? (int)((_echtUs - verloren) / _echtMs) : int.MaxValue;
            _verlorenZuletzt = _zeit.VerlorenUs;
            _echtUs = _echtMs = 0;
        }

        var u = Welt.Uhr;
        double stunde = (u.TagesMs + (pause ? 0 : _zeit.Anteil * Uhr.TaktMs * (double)u.Abstand / 1000)) / 3_600_000.0;
        _himmel.Stelle(u.Monat, stunde, Welt.Karte.Breitengrad);
        _himmel.Sichtweite(Kamera.Abstand);
        _landschaft.Dunkelheit = _himmel.Dunkelheit;
        ulong bild = Time.GetTicksUsec();
        _hafen.Zeige(takte > 0, _zeit.Anteil / 1000f, _himmel.Dunkelheit, Kamera.GlobalPosition, (float)delta, (float)delta * faktor);
        Folge();
        _messwerte.Hafenbild((Time.GetTicksUsec() - bild) / 1000.0);
        Oberflaeche.Zeige(Welt, _stufe, _messwerte.Anzeige, _echterFaktor, faktor);
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } klick && !Oberflaeche.MenueOffen)
        {
            Waehle(_hafen.Triff(Kamera, klick.Position));
            return;
        }
        if (e is not InputEventKey { Pressed: true, Echo: false } taste) return;
        if (taste.Keycode == Key.Escape)
        {
            if (Oberflaeche.MenueOffen) Oberflaeche.SchliesseMenue();
            else if (Gewaehlt.Art != Sache.Nichts) Waehle(default);
            else Oberflaeche.OeffneMenue();
            return;
        }
        if (Oberflaeche.MenueOffen) return;
        switch (taste.Keycode)
        {
            case Key.Space: Stufe = _stufe == 0 ? _letzteStufe : 0; break;
            case >= Key.Key1 and <= Key.Key9 when taste.Keycode - Key.Key0 <= _einstellungen.Tempostufen.Length: Stufe = (int)(taste.Keycode - Key.Key0); break;
            case Key.Home: _folgt = false; Kamera.Uebersicht(); break;
            case Key.V: Folgt = !Folgt; break;
            case Key.N: NaechsterContainer(); break;
            case Key.G: Raster = !Raster; break;
            case Key.F1: Oberflaeche.HilfeOffen = !Oberflaeche.HilfeOffen; break;
            case Key.F3: Oberflaeche.MessungOffen = !Oberflaeche.MessungOffen; break;
            case Key.F5: Speichere(Schnellstand); break;
            case Key.F9: Lade(Pfad(Schnellstand)); break;
            case Key.T: EineStunde(); break;
        }
    }

    /// <summary>Nur zum Testen: rechnet eine Stunde Betrieb am Stück, mit denselben Takten wie sonst.</summary>
    public void EineStunde() => Vorspulen(3_600_000 / Uhr.TaktMs);

    public void Vorspulen(int takte)
    {
        for (int i = 0; i < takte; i++) Welt.Schritt();
        _hafen.Springe(Welt);
    }

    /// <summary>Für den Selbsttest: wo alles Bewegliche gerade gezeichnet ist, und welcher Zeitpunkt das ist.</summary>
    public Dictionary<(Sache Art, int Id), Vector3> Orte() => _hafen.Orte();
    public double GezeichneteSekunden => (Welt.Uhr.Takt + _zeit.Anteil / 1000.0) * Uhr.TaktMs / 1000;

    public (Sache Art, int Id) Gewaehlt => _hafen.Gewaehlt;

    /// <summary>Die Kamera folgt dem Angeklickten.</summary>
    public bool Folgt
    {
        get => _folgt;
        set
        {
            _folgt = value && _hafen.Wo(Gewaehlt) != null;
            if (!_folgt) Kamera.Verfolge(null);
        }
    }

    /// <summary>Wählt etwas aus und zeigt, was damit los ist. Ein neues Ziel beendet das Verfolgen.</summary>
    public void Waehle((Sache Art, int Id) was)
    {
        if (was == Gewaehlt) return;
        Folgt = false;
        _hafen.Gewaehlt = was;
        _container = was.Art == Sache.Container ? Welt.Hafen!.FindeContainer(was.Id) : null;
    }

    /// <summary>Sucht den Container, den der Kran als Nächstes vom Schiff holt, und folgt ihm.</summary>
    public void NaechsterContainer()
    {
        var schiff = Welt.Hafen!.Schiffe.Where(s => s.Ladung.Count > 0).MinBy(s => s.Phase == Schiffsphase.Loeschen ? 0 : 1);
        if (schiff == null) { Oberflaeche.Melde("Gerade ist kein beladenes Schiff da."); return; }
        Waehle((Sache.Container, schiff.Ladung[^1]));
        Folgt = true;
        if (Kamera.Abstand > 150) Kamera.Naehere(90);
    }

    /// <summary>Aus der Wartekette angeklickt: hinsehen und dabeibleiben.</summary>
    public void GeheZu((Sache Art, int Id) was)
    {
        Waehle(was);
        Folgt = true;
    }

    private void Folge()
    {
        if (_folgt)
        {
            if (_hafen.Wo(Gewaehlt) is { } o) Kamera.Verfolge(o.Lage.Origin);
            else Folgt = false;
        }
        Oberflaeche.ZeigeAuskunft(Auskunft.Zu(Welt, Gewaehlt, _container), _folgt, _hafen.Wo(Gewaehlt) != null);
    }

    /// <summary>Nach Laden oder Neubeginn: Was ausgewählt war, gibt es so nicht mehr.</summary>
    private void NeueWelt()
    {
        Waehle(default);
        _hafen.Springe(Welt);
    }

    private string Pfad(string name) => Path.Combine(Ordner, "spielstaende", name + Endung);

    public bool Speichere(string? name = null)
    {
        try
        {
            if (name == null)
            {
                string sauber = string.Concat(Welt.HafenName.Select(z => char.IsLetterOrDigit(z) || z is ' ' or '-' ? z : '-')).Trim();
                name = $"{sauber} {DateTime.Now:yyyy-MM-dd HH-mm-ss}";
            }
            Directory.CreateDirectory(Path.Combine(Ordner, "spielstaende"));
            Welt.FuehreAus();
            Spielstand.Schreibe(Welt, KartenName, Pfad(name));
            Oberflaeche.Melde("Gespeichert");
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            GD.PushError(e.ToString());
            Oberflaeche.Melde("Speichern hat nicht geklappt. Ist die Festplatte voll oder der Ordner gesperrt?", problem: true);
            return false;
        }
    }

    public bool Lade(string datei)
    {
        try
        {
            if (!File.Exists(datei)) { Oberflaeche.Melde("Noch nichts gespeichert.", problem: true); return false; }
            using var f = File.OpenRead(datei);
            Welt = Spielstand.Lies(f, Frisch);
            NeueWelt();
            Oberflaeche.Melde("Geladen");
            return true;
        }
        catch (SpielstandFehler e) { Oberflaeche.Melde(e.Message, problem: true); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            GD.PushError(e.ToString());
            Oberflaeche.Melde("Der Spielstand lässt sich nicht öffnen.", problem: true);
        }
        return false;
    }

    public void Neu()
    {
        Welt = Frisch(KartenName);
        NeueWelt();
        Stufe = 1;
        Kamera.Uebersicht();
    }

    /// <summary>Alle Spielstände, der neueste zuerst.</summary>
    public List<(string Datei, string Name)> Spielstaende()
    {
        string ordner = Path.Combine(Ordner, "spielstaende");
        if (!Directory.Exists(ordner)) return [];
        return new DirectoryInfo(ordner).GetFiles("*" + Endung).OrderByDescending(f => f.LastWriteTime)
            .Select(f => (f.FullName, $"{NameAus(f)}  ·  {f.LastWriteTime:yyyy-MM-dd HH:mm}")).ToList();
    }

    private static string NameAus(FileInfo f)
    {
        string n = Path.GetFileNameWithoutExtension(f.Name);
        return n.Length > 20 && char.IsAsciiDigit(n[^1]) ? n[..^20] : n;
    }
}
