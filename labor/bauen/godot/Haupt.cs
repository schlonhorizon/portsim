using System;
using System.Linq;
using Godot;
using Portsim.Labor.Bauen;

namespace Portsim.Labor.Bild;

/// <summary>
/// Das Baulabor: nur bauen, sonst nichts. Der Bauzustand liegt in <see cref="Bau"/> und ändert sich nur über Befehle.
/// Das Bild liest ihn und zeichnet nach jedem Befehl genau das neu, was sich geändert hat.
/// Start mit Bildern per Befehlszeile: Baulabor.exe -- --skript=Datei --bilder=Ordner
/// Start mit einem gemerkten Fehler: Baulabor.exe -- --fehler=Ordner
/// </summary>
public partial class Haupt : Node3D
{
    private readonly Himmel _himmel = new();

    public Karte Karte { get; } = new();
    public Bau Bau { get; private set; } = null!;
    public Grund Grund { get; } = new();
    public Kamera Kamera { get; } = new();
    public Werkbild Werke { get; } = new();
    public Werkzeug Werkzeug { get; private set; } = null!;
    public Oberflaeche Oberflaeche { get; } = new();

    /// <summary>Uhrzeit für das Licht, 0 bis 24. Im Labor steht die Zeit.</summary>
    public double Stunde { get; set; } = 14.5;

    public override void _Ready()
    {
        Bau = new Bau(Karte);
        AddChild(_himmel);
        AddChild(Grund);
        AddChild(Werke);
        AddChild(Kamera);
        Grund.Baue(Karte, Bau.Jetzt.Boden(Karte));
        Werke.Beginne(this);
        Kamera.Beginne(Grund.Oberflaeche, new Rect2(0, -Karte.Hoehe / 1000f, Karte.Breite / 1000f, Karte.Hoehe / 1000f));
        Kamera.MakeCurrent();
        AddChild(Werkzeug = new Werkzeug(this));
        AddChild(Oberflaeche);
        Oberflaeche.Baue(this);
        Bau.Gemeldet = Gemeldet;
        GetWindow().SizeChanged += PasseGroesseAn;
        PasseGroesseAn();

        var angaben = OS.GetCmdlineUserArgs();
        string? skript = angaben.FirstOrDefault(a => a.StartsWith("--skript="))?["--skript=".Length..];
        string? bilder = angaben.FirstOrDefault(a => a.StartsWith("--bilder="))?["--bilder=".Length..];
        // Ein gemerkter Fehler: genau dieser Bauzustand, dieselbe Kamera
        string? fehler = angaben.FirstOrDefault(a => a.StartsWith("--fehler="))?["--fehler=".Length..];
        if (fehler != null) Oberflaeche.LadeFehler(fehler);
        if (skript != null) AddChild(new Skript(this, skript, bilder ?? "."));
    }

    /// <summary>Die Oberfläche ist für 1080 Zeilen gezeichnet und passt sich dem Bildschirm an.</summary>
    private void PasseGroesseAn() => GetWindow().ContentScaleFactor = Mathf.Clamp(GetWindow().Size.Y / 1080f, 0.6f, 2.5f);

    /// <summary>Nach jedem Befehl: neu zeichnen, was sich geändert hat, und sagen, was daraus wurde.</summary>
    private void Gemeldet(Plan plan)
    {
        if (plan.Geht)
        {
            var vor = plan.Davor.Boden(Karte);
            var nach = plan.Danach!.Boden(Karte);
            var bereich = Rahmen.Leer;
            foreach (int id in plan.Neu.Concat(plan.Geaendert)) if (plan.Danach.Finde(id) is Kai or Terminal) bereich = bereich.Mit(nach.Einfluss(id));
            foreach (int id in plan.Weg.Concat(plan.Geaendert)) if (plan.Davor.Finde(id) is Kai or Terminal) bereich = bereich.Mit(vor.Einfluss(id));
            Grund.Aendere(nach, bereich);
            Werke.Zeige(plan.Davor, plan.Danach, bereich);
        }
        Werkzeug.Ausgefuehrt(plan);
        Oberflaeche.Ausgefuehrt(plan);
    }

    /// <summary>Alles weg, für eine neue Szene.</summary>
    public void Leere()
    {
        var davor = Bau.Jetzt;
        Bau.Leere();
        var alles = new Rahmen(0, 0, Karte.Breite, Karte.Hoehe);
        Grund.Aendere(Bau.Jetzt.Boden(Karte), davor.Kais.Count + davor.Terminals.Count > 0 ? alles : Rahmen.Leer);
        Werke.Zeige(davor, Bau.Jetzt, alles);
        Werkzeug.Waehle(Werkzeugart.Auswahl);
    }

    public override void _Process(double delta)
    {
        _himmel.Stelle(6, Stunde, 54);
        _himmel.Sichtweite(Kamera.Abstand);
    }

    public bool Vollbild
    {
        get => DisplayServer.WindowGetMode() is DisplayServer.WindowMode.Fullscreen or DisplayServer.WindowMode.ExclusiveFullscreen;
        set => DisplayServer.WindowSetMode(value ? DisplayServer.WindowMode.Fullscreen : DisplayServer.WindowMode.Maximized);
    }
}
