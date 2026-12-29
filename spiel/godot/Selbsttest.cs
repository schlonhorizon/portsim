using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Bild;

/// <summary>
/// Bedient das Spiel von selbst über echte Tasten und Mausklicks und macht Bilder. Start mit: PORTSIM.exe -- --test=Ordner
/// Alles landet in diesem Ordner, eigene Spielstände bleiben unberührt.
/// </summary>
public partial class Selbsttest(Haupt haupt) : Node
{
    private int _fehler;

    public Selbsttest() : this(null!) { }

    public override void _Ready() => _ = Laufe();

    private void Pruefe(string was, bool gut, string mehr = "")
    {
        if (!gut) _fehler++;
        GD.Print($"{(gut ? "gut   " : "FEHLER")} {was}{(mehr.Length > 0 ? ": " + mehr : "")}");
    }

    private async Task Bilder(int n) { for (int i = 0; i < n; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private async Task Sekunden(double s) => await ToSignal(GetTree().CreateTimer(s), SceneTreeTimer.SignalName.Timeout);

    private async Task Taste(Key k, double halten = 0)
    {
        void Sende(bool an) => Input.ParseInputEvent(new InputEventKey { Keycode = k, PhysicalKeycode = k, Pressed = an });
        Sende(true);
        if (halten > 0) await Sekunden(halten); else await Bilder(2);
        Sende(false);
        await Bilder(2);
    }

    private async Task Klick(string text)
    {
        var knopf = haupt.Oberflaeche.FindChildren("*", "Button", true, false).Cast<Button>().FirstOrDefault(b => b.IsVisibleInTree() && b.Text.StartsWith(text));
        if (knopf == null) { Pruefe($"Knopf „{text}“ ist da", false); return; }
        var ort = knopf.GetGlobalTransformWithCanvas() * (knopf.Size / 2) * GetWindow().ContentScaleFactor;
        foreach (bool an in new[] { true, false })
        {
            Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = an, Position = ort, GlobalPosition = ort });
            await Bilder(2);
        }
    }

    private async Task Bild(string name)
    {
        await Bilder(12);
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng(Path.Combine(haupt.Ordner, name + ".png"));
    }

    private async Task Laufe()
    {
        try
        {
            Directory.CreateDirectory(haupt.Ordner);
            await Bilder(60);
            await Bedienung();
            await Ansichten();
            await Bildzeit();
        }
        catch (Exception e) { Pruefe("Selbsttest läuft durch", false, e.ToString()); }
        GD.Print(_fehler == 0 ? "SELBSTTEST BESTANDEN" : $"SELBSTTEST: {_fehler} FEHLER");
        GetTree().Quit(_fehler == 0 ? 0 : 1);
    }

    private async Task Bedienung()
    {
        var k = haupt.Kamera;
        await Bild("01-start");
        foreach (var (stufe, faktor) in new[] { (1, 1), (2, 5), (3, 15), (4, 30) })
        {
            await Taste(Key.Key0 + stufe);
            long takt = haupt.Welt.Uhr.Takt;
            ulong ab = Time.GetTicksUsec();
            await Sekunden(2);
            double soll = (Time.GetTicksUsec() - ab) / 1e6 * 2 * faktor, ist = haupt.Welt.Uhr.Takt - takt;
            Pruefe($"Taste {stufe} läuft {faktor}-fach", haupt.Stufe == stufe && Math.Abs(ist - soll) <= 1.5 + soll * 0.03, $"{ist} Takte, erwartet {soll:0.0}");
        }
        await Taste(Key.Space);
        long halt = haupt.Welt.Uhr.Takt;
        await Sekunden(0.5);
        Pruefe("Leertaste hält an", haupt.Stufe == 0 && haupt.Welt.Uhr.Takt == halt);
        await Taste(Key.Space);
        Pruefe("Leertaste läuft mit alter Stufe weiter", haupt.Stufe == 4);
        await Klick("2");
        Pruefe("Klick auf Stufe 2", haupt.Stufe == 2);

        var blick = k.Blick;
        await Taste(Key.W, 0.5);
        Pruefe("W fährt nach vorn", k.Blick.Z < blick.Z - 50, $"{blick.Z - k.Blick.Z:0} m");
        float abstand = k.Abstand;
        var mitte = GetWindow().Size / 2;
        for (int i = 0; i < 40; i++) Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.WheelUp, Pressed = true, Position = mitte, GlobalPosition = mitte });
        await Sekunden(1);
        Pruefe("Mausrad zoomt bis ganz nah", k.Abstand < abstand && k.Abstand is >= 3 and < 4, $"{k.Abstand:0.0} m");
        Pruefe("Kamera bleibt über dem Boden", k.GlobalPosition.Y >= haupt.Welt.Karte.Oberflaeche(k.GlobalPosition.X, k.GlobalPosition.Z) + 1.5f);
        for (int i = 0; i < 60; i++) Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.WheelDown, Pressed = true, Position = mitte, GlobalPosition = mitte });
        await Sekunden(1);
        Pruefe("Mausrad zoomt bis ganz weit", k.Abstand > 3900);
        await Bild("02-ganz-weit");
        await Taste(Key.Home);
        await Sekunden(0.6);
        Pruefe("Pos1 zeigt die Übersicht", Math.Abs(k.Abstand - 620) < 1);

        // Speichern, etwas ändern, laden
        await Taste(Key.Space);
        await Taste(Key.F5);
        var gespeichert = haupt.Welt.Pruefe().Gesamt;
        await Taste(Key.T);
        Pruefe("T rechnet eine Stunde weiter", haupt.Welt.Pruefe().Gesamt != gespeichert);
        await Taste(Key.F9);
        Pruefe("F5 und F9 bringen denselben Stand zurück", haupt.Welt.Pruefe().Gesamt == gespeichert);

        await Taste(Key.Escape);
        Pruefe("Esc öffnet das Menü", haupt.Oberflaeche.MenueOffen);
        await Bild("03-menue");
        await Klick("Einstellungen");
        await Bild("04-einstellungen");
        haupt.Oberflaeche.FindChildren("*", "LineEdit", true, false).Cast<LineEdit>().First(l => l.IsVisibleInTree()).Text = "Nordhafen";
        await Klick("Zurück");
        await Bilder(3);
        Pruefe("Der Hafen lässt sich umbenennen", haupt.Welt.HafenName == "Nordhafen", haupt.Welt.HafenName);
        await Klick("Speichern");
        await Bilder(3);
        Pruefe("Speichern im Menü", haupt.Spielstaende().Count == 2 && !haupt.Oberflaeche.MenueOffen, string.Join(" | ", haupt.Spielstaende().Select(s => s.Name)));
        await Taste(Key.Escape);
        await Klick("Laden");
        await Bild("05-laden");
        await Klick("Schnellstand");
        Pruefe("Laden im Menü", haupt.Welt.HafenName != "Nordhafen" && !haupt.Oberflaeche.MenueOffen);

        // Ein beschädigter Stand darf den laufenden Hafen nicht anrühren
        string kaputt = Path.Combine(haupt.Ordner, "spielstaende", "Kaputt.portsim");
        var daten = File.ReadAllBytes(haupt.Spielstaende()[0].Datei);
        daten[daten.Length / 2] ^= 0xFF;
        File.WriteAllBytes(kaputt, daten);
        var vorher = haupt.Welt;
        Pruefe("Beschädigter Stand wird abgelehnt", !haupt.Lade(kaputt) && haupt.Welt == vorher);
        await Bild("06-meldung");
        await Taste(Key.F1);
        Pruefe("F1 blendet die Hilfe aus", !haupt.Oberflaeche.HilfeOffen);
    }

    /// <summary>Kamerafahrt über die ganze Karte auf höchster Stufe, ohne Bildsynchronisation. Grenzen vor der Messung festgelegt.</summary>
    private async Task Bildzeit()
    {
        while (haupt.Welt.Uhr.Stunde != 12) haupt.EineStunde();
        haupt.Raster = false;
        haupt.Synchron = false;
        haupt.Stufe = 4;
        await Sekunden(2);
        var zeiten = new List<double>();
        ulong start = Time.GetTicksUsec(), letzte = start;
        while (letzte - start < 12_000_000)
        {
            float t = (letzte - start) / 12_000_000f;
            haupt.Kamera.Stelle(new Vector3(Mathf.Sin(t * Mathf.Tau) * 800, 0, Mathf.Cos(t * Mathf.Tau) * 300), Mathf.Lerp(1500, 20, Mathf.Sin(t * Mathf.Pi)), t * 360, 12 + 30 * (1 - Mathf.Sin(t * Mathf.Pi)));
            haupt.Kamera.Sofort();
            await Bilder(1);
            ulong jetzt = Time.GetTicksUsec();
            zeiten.Add((jetzt - letzte) / 1000.0);
            letzte = jetzt;
        }
        zeiten.Sort();
        double mittel = zeiten.Average(), langsam = zeiten.Skip(zeiten.Count * 99 / 100).Average();
        haupt.Synchron = true;
        Pruefe("Bildzeit im Mittel höchstens 6 ms", mittel <= 6, $"{mittel:0.00} ms bei {GetWindow().Size.X} × {GetWindow().Size.Y}, langsamstes Prozent {langsam:0.00} ms, längstes {zeiten[^1]:0.0} ms");
        Pruefe("Langsamstes Prozent höchstens 12 ms", langsam <= 12);
    }

    private async Task Ansichten()
    {
        var k = haupt.Kamera;
        haupt.Stufe = 0;
        await Taste(Key.F3);
        async Task Um(int stunde) { while (haupt.Welt.Uhr.Stunde != stunde) haupt.EineStunde(); await Bilder(30); }
        var ansichten = new List<(string Name, int Stunde, Vector3 Blick, float Abstand, float Gier, float Neigung, bool Raster)>
        {
            ("10-mittag-uebersicht", 13, new(0, 0, 20), 620, 12, 24, false),
            ("11-mittag-oben", 13, new(0, 0, 0), 2300, 0, 80, true),
            ("12-lkw", 13, new(4, 0, 25), 32, 35, 14, false),
            ("13-augenhoehe", 13, new(3, 0, 60), 60, 5, 1, false),
            ("14-abend", 18, new(0, 0, 60), 500, 60, 9, false),
            ("15-nacht", 23, new(0, 0, 300), 700, 0, 22, false),
            ("16-morgen", 6, new(200, 0, 60), 420, -60, 8, false),
        };
        foreach (var a in ansichten)
        {
            await Um(a.Stunde);
            haupt.Raster = a.Raster;
            k.Stelle(a.Blick, a.Abstand, a.Gier, a.Neigung);
            k.Sofort();
            await Bilder(40);
            await Bild(a.Name);
        }
    }
}
