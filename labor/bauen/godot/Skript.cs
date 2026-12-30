using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.IO;
using Godot;
using Portsim.Labor.Bauen;

namespace Portsim.Labor.Bild;

/// <summary>
/// Bedient das Labor nach einer Textdatei und legt Bilder ab. So entstehen die Bilder für die Abnahme aus dem laufenden Programm.
/// Jede Zeile ist ein Schritt, Orte in Metern ab der Südwestecke der Karte:
/// fenster B H · kamera X Y ABSTAND GIER NEIGUNG · zeit STUNDE · raster an|aus · neu · werkzeug NAME · option NAME WERT ·
/// maus X Y · zeiger weg · klick [X Y] · fertig · zurueck · taste NAME · rueckgaengig · wiederholen · umbauen ART · abreissen ·
/// bild NAME · still an|aus · merke NAME · differenz A B NAME · warte BILDER · ende · lade DATEI ·
/// umwidmen zug|lkw|autos · szene NAME · nah X Y ABSTAND GIER NEIGUNG · weit X Y ABSTAND GIER NEIGUNG · halte a|c|d · vorschau
/// echt maus X Y · echt klick · echt rechts · echt taste NAME: echte Maus- und Tastenereignisse statt direkter Aufrufe
/// „halte“ legt das Werkzeug weg und nimmt die Szene zweimal auf: von oben ohne Oberfläche für den Vergleich, aus der Nähe als Bild.
/// „merke“ hält das Bild ohne Oberfläche fest, „differenz“ legt ein Bild ab, in dem jeder veränderte Bildpunkt grell ist, und nennt ihre Zahl.
/// </summary>
public partial class Skript : Node
{
    private readonly Haupt _haupt;
    private readonly List<string> _zeilen;
    private string _szene = "", _nah = "", _weit = "";
    private Vector2 _echt;
    private readonly string _ordner, _datei;
    private int _zeile, _warten = 20;
    private string? _bild, _merke;
    private readonly Dictionary<string, Image> _gemerkt = new();

    public Skript(Haupt haupt, string datei, string ordner)
    {
        _haupt = haupt;
        _datei = datei;
        _ordner = ordner;
        _zeilen = File.Exists(datei) ? [.. File.ReadAllLines(datei)] : [];
        if (_zeilen.Count == 0) GD.PrintErr($"Skript {datei} fehlt oder ist leer.");
        Directory.CreateDirectory(ordner);
        DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
        DisplayServer.WindowSetSize(new Vector2I(1600, 900));
        haupt.Oberflaeche.Zeiger = true;
    }

    private static float Z(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    public override void _Process(double delta)
    {
        if (_warten > 0) { _warten--; return; }
        if (_bild != null)
        {
            GetViewport().GetTexture().GetImage().SaveJpg(Path.Combine(_ordner, _bild + ".jpg"), 0.88f);
            GD.Print($"Bild {_bild}");
            _bild = null;
        }
        if (_merke != null)
        {
            _gemerkt[_merke] = GetViewport().GetTexture().GetImage();
            _haupt.Oberflaeche.Sichtbar = true;
            _haupt.Werkzeug.Visible = true;
            _merke = null;
            _warten = 2;
            return;
        }
        while (_zeile < _zeilen.Count)
        {
            string zeile = _zeilen[_zeile++].Trim();
            if (zeile.Length == 0 || zeile.StartsWith('#')) continue;
            var w = zeile.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            try
            {
                if (!Fuehre(w)) return;
            }
            catch (Exception e) when (e is FormatException or IndexOutOfRangeException or ArgumentException)
            {
                GD.PrintErr($"{_datei}, Zeile {_zeile}: „{zeile}“ verstehe ich nicht ({e.Message})");
                GetTree().Quit(1);
                return;
            }
        }
        GetTree().Quit();
    }

    private Vector3 Stelle(string x, string y)
    {
        var p = new P(Mathf.RoundToInt(Z(x) * 1000), Mathf.RoundToInt(Z(y) * 1000));
        return Lage.V(p, Mathf.Max(0, _haupt.Grund.Hoehe(p)));
    }

    /// <summary>Legt ein graues Bild ab, in dem jeder Bildpunkt grell ist, der sich zwischen a und b geändert hat.</summary>
    private void Differenz(Image a, Image b, string name)
    {
        int breit = Math.Min(a.GetWidth(), b.GetWidth()), hoch = Math.Min(a.GetHeight(), b.GetHeight()), anders = 0;
        var bild = Image.CreateEmpty(breit, hoch, false, Image.Format.Rgb8);
        int x0 = breit, y0 = hoch, x1 = -1, y1 = -1;
        var geaendert = new List<(int X, int Y)>();
        for (int y = 0; y < hoch; y++)
            for (int x = 0; x < breit; x++)
            {
                Color p = a.GetPixel(x, y), q = b.GetPixel(x, y);
                bool ungleich = Mathf.Abs(p.R - q.R) + Mathf.Abs(p.G - q.G) + Mathf.Abs(p.B - q.B) > 0.03f;
                float grau = 0.25f + 0.45f * q.Luminance;
                bild.SetPixel(x, y, new Color(grau, grau, grau));
                if (!ungleich) continue;
                anders++;
                geaendert.Add((x, y));
                x0 = Math.Min(x0, x); y0 = Math.Min(y0, y); x1 = Math.Max(x1, x); y1 = Math.Max(y1, y);
            }
        // Jeder geänderte Bildpunkt wird als Fleck von 5 × 5 gezeichnet. Ein einzelner ginge beim Speichern als JPG unter
        var rosa = new Color(1, 0.05f, 0.75f);
        foreach (var (x, y) in geaendert)
            for (int v = Math.Max(0, y - 2); v <= Math.Min(hoch - 1, y + 2); v++)
                for (int u = Math.Max(0, x - 2); u <= Math.Min(breit - 1, x + 2); u++)
                    bild.SetPixel(u, v, rosa);
        bild.SaveJpg(Path.Combine(_ordner, name + ".jpg"), 0.9f);
        GD.Print(anders == 0 ? $"Differenz {name}: 0 Bildpunkte" : $"Differenz {name}: {anders} Bildpunkte, zwischen ({x0},{y0}) und ({x1},{y1})");
    }

    /// <summary>Führt einen Schritt aus. Falsch heißt: erst im nächsten Bild weitermachen.</summary>
    private bool Fuehre(string[] w)
    {
        var werkzeug = _haupt.Werkzeug;
        switch (w[0])
        {
            case "fenster":
                DisplayServer.WindowSetSize(new Vector2I(int.Parse(w[1]), int.Parse(w[2])));
                _warten = 5;
                return false;
            case "kamera":
                // Der Blickpunkt liegt immer auf Landhöhe, nicht auf dem Gelände: Sonst verrutscht das Bild, sobald dort gebaut wird
                _haupt.Kamera.Stelle(Lage.V(new P(Mathf.RoundToInt(Z(w[1]) * 1000), Mathf.RoundToInt(Z(w[2]) * 1000)), Lage.Kai), Z(w[3]), Z(w[4]), Z(w[5]));
                _haupt.Kamera.FesteHoehe = true;
                _haupt.Kamera.Sofort();
                return true;
            case "zeit": _haupt.Stunde = Z(w[1]); return true;
            case "lade":
                _zeilen.InsertRange(_zeile, File.ReadAllLines(Path.Combine(Path.GetDirectoryName(_datei) ?? "", w[1] + ".txt")));
                return true;
            case "szene":
                _szene = w[1];
                _gemerkt.Clear();
                GD.Print($"Szene {_szene}");
                return true;
            case "nah":
                _nah = string.Join(' ', w[1..]);
                _zeilen.Insert(_zeile, "kamera " + _nah);
                return true;
            case "weit": _weit = string.Join(' ', w[1..]); return true;
            case "vorschau": _zeilen.Insert(_zeile, $"bild {_szene}-b"); return true;
            case "halte":
            {
                // Werkzeug weglegen, von oben ohne Oberfläche festhalten, dann das Bild aus der Nähe. Ab dem zweiten Mal mit Differenz zum ersten
                werkzeug.Waehle(Werkzeugart.Auswahl);
                werkzeug.Waehle(0);
                werkzeug.ZeigerWeg();
                var folge = new List<string> { "kamera " + _weit, "merke " + w[1], "kamera " + _nah, $"bild {_szene}-{w[1]}" };
                if (w[1] != "a") folge.Add($"differenz a {w[1]} {_szene}-diff-a{w[1]}");
                _zeilen.InsertRange(_zeile, folge);
                return true;
            }
            case "raster": _haupt.Grund.Raster = w[1] == "an"; return true;
            case "neu": _haupt.Leere(); return true;
            case "werkzeug": werkzeug.Waehle(Enum.Parse<Werkzeugart>(w[1], true)); return true;
            case "option": werkzeug.Option(w[1], w[2]); return true;
            case "maus": werkzeug.Zeige(Stelle(w[1], w[2])); return true;
            case "zeiger": werkzeug.ZeigerWeg(); return true;
            case "echt":
            {
                // Dieselben Ereignisse, die eine echte Maus und Tastatur schicken: durch die Oberfläche bis zum Werkzeug
                werkzeug.Echt();
                // Ereignisse kommen in Bildpunkten des Fensters an, die Kamera rechnet in Einheiten der Oberfläche
                if (w[1] == "knopf")
                {
                    // Die Maus auf einen Knopf der Oberfläche stellen, gefunden an seiner Aufschrift (Unterstrich statt Leerzeichen)
                    string aufschrift = w[2].Replace('_', ' ');
                    var knopf = GetTree().Root.FindChildren("*", "Button", true, false).OfType<Button>().FirstOrDefault(b => b.Text == aufschrift && b.IsVisibleInTree())
                        ?? throw new ArgumentException("kein Knopf mit dieser Aufschrift");
                    _echt = GetViewport().GetFinalTransform() * knopf.GetGlobalRect().GetCenter();
                    Input.ParseInputEvent(new InputEventMouseMotion { Position = _echt, GlobalPosition = _echt });
                    _warten = 4;
                    return false;
                }
                if (w.Length >= 4) _echt = GetViewport().GetFinalTransform() * _haupt.Kamera.UnprojectPosition(Stelle(w[2], w[3]));
                void Maus(MouseButton taste, bool unten) => Input.ParseInputEvent(new InputEventMouseButton
                    { Position = _echt, GlobalPosition = _echt, ButtonIndex = taste, Pressed = unten, ButtonMask = unten ? (taste == MouseButton.Left ? MouseButtonMask.Left : MouseButtonMask.Right) : 0 });
                switch (w[1])
                {
                    case "maus": Input.ParseInputEvent(new InputEventMouseMotion { Position = _echt, GlobalPosition = _echt }); break;
                    case "klick": Maus(MouseButton.Left, true); Maus(MouseButton.Left, false); break;
                    case "rechts": Maus(MouseButton.Right, true); Maus(MouseButton.Right, false); break;
                    case "taste":
                        var taste = Enum.Parse<Key>(w[2], true);
                        Input.ParseInputEvent(new InputEventKey { Keycode = taste, PhysicalKeycode = taste, Pressed = true });
                        Input.ParseInputEvent(new InputEventKey { Keycode = taste, PhysicalKeycode = taste, Pressed = false });
                        break;
                    default: throw new ArgumentException("echt maus|klick|rechts|taste|knopf");
                }
                _warten = 4;
                return false;
            }
            case "still": _haupt.Grund.Still = w[1] == "an"; return true;
            case "typvorschau":
                werkzeug.TypVorschau = w[1] switch { "einbahn" => Strassentyp.Einbahn, "vier" => Strassentyp.VierSpuren, "zwei" => Strassentyp.ZweiSpuren, _ => null };
                return true;
            case "umbauen":
                werkzeug.AendereTyp(werkzeug.Gewaehlt, w[1] switch { "einbahn" => Strassentyp.Einbahn, "vier" => Strassentyp.VierSpuren, _ => Strassentyp.ZweiSpuren });
                return true;
            case "abreissen": werkzeug.ReisseAb(werkzeug.Gewaehlt); return true;
            case "umwidmen":
                werkzeug.AendereZweck(werkzeug.Gewaehlt, w[1] switch { "lkw" => Parkzweck.Lkw, "autos" => Parkzweck.Autos, _ => Parkzweck.Zugmaschinen });
                return true;
            case "merke":
                _merke = w[1];
                _haupt.Oberflaeche.Sichtbar = false;
                _haupt.Werkzeug.Visible = false;
                _warten = 16;
                return false;
            case "differenz":
                Differenz(_gemerkt[w[1]], _gemerkt[w[2]], w[3]);
                return true;
            case "klick":
                if (w.Length >= 3) werkzeug.Zeige(Stelle(w[1], w[2]));
                werkzeug.Klicke();
                return true;
            case "fertig": werkzeug.Fertig(); return true;
            case "zurueck": werkzeug.Zurueck(); return true;
            case "taste": werkzeug.Taste(Enum.Parse<Key>(w[1], true)); return true;
            case "rueckgaengig": _haupt.Bau.Gib(Befehl.Zurueck()); return true;
            case "wiederholen": _haupt.Bau.Gib(Befehl.Vor()); return true;
            case "bild":
                _bild = w[1];
                _warten = 16;
                return false;
            case "warte":
                _warten = int.Parse(w[1]);
                return false;
            case "ende":
                _zeile = _zeilen.Count;
                return true;
            default:
                throw new ArgumentException("unbekannter Schritt");
        }
    }
}
