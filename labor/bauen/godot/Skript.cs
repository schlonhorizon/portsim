using System;
using System.Collections.Generic;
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
/// bild NAME · still an|aus · merke NAME · differenz A B NAME · warte BILDER · ende
/// „merke“ hält das Bild ohne Oberfläche fest, „differenz“ legt ein Bild ab, in dem jeder veränderte Bildpunkt grell ist, und nennt ihre Zahl.
/// </summary>
public partial class Skript : Node
{
    private readonly Haupt _haupt;
    private readonly string[] _zeilen;
    private readonly string _ordner, _datei;
    private int _zeile, _warten = 20;
    private string? _bild, _merke;
    private readonly Dictionary<string, Image> _gemerkt = new();

    public Skript(Haupt haupt, string datei, string ordner)
    {
        _haupt = haupt;
        _datei = datei;
        _ordner = ordner;
        _zeilen = File.Exists(datei) ? File.ReadAllLines(datei) : [];
        if (_zeilen.Length == 0) GD.PrintErr($"Skript {datei} fehlt oder ist leer.");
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
            _merke = null;
            _warten = 2;
            return;
        }
        while (_zeile < _zeilen.Length)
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
        for (int y = 0; y < hoch; y++)
            for (int x = 0; x < breit; x++)
            {
                Color p = a.GetPixel(x, y), q = b.GetPixel(x, y);
                bool ungleich = Mathf.Abs(p.R - q.R) + Mathf.Abs(p.G - q.G) + Mathf.Abs(p.B - q.B) > 0.03f;
                float grau = 0.25f + 0.45f * q.Luminance;
                bild.SetPixel(x, y, ungleich ? new Color(1, 0.05f, 0.75f) : new Color(grau, grau, grau));
                if (!ungleich) continue;
                anders++;
                x0 = Math.Min(x0, x); y0 = Math.Min(y0, y); x1 = Math.Max(x1, x); y1 = Math.Max(y1, y);
            }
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
                _haupt.Kamera.Stelle(Stelle(w[1], w[2]), Z(w[3]), Z(w[4]), Z(w[5]));
                _haupt.Kamera.Sofort();
                return true;
            case "zeit": _haupt.Stunde = Z(w[1]); return true;
            case "raster": _haupt.Grund.Raster = w[1] == "an"; return true;
            case "neu": _haupt.Leere(); return true;
            case "werkzeug": werkzeug.Waehle(Enum.Parse<Werkzeugart>(w[1], true)); return true;
            case "option": werkzeug.Option(w[1], w[2]); return true;
            case "maus": werkzeug.Zeige(Stelle(w[1], w[2])); return true;
            case "zeiger": werkzeug.ZeigerWeg(); return true;
            case "still": _haupt.Grund.Still = w[1] == "an"; return true;
            case "umbauen":
                werkzeug.AendereTyp(werkzeug.Gewaehlt, w[1] switch { "einbahn" => Strassentyp.Einbahn, "vier" => Strassentyp.VierSpuren, _ => Strassentyp.ZweiSpuren });
                return true;
            case "abreissen": werkzeug.ReisseAb(werkzeug.Gewaehlt); return true;
            case "merke":
                _merke = w[1];
                _haupt.Oberflaeche.Sichtbar = false;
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
                _zeile = _zeilen.Length;
                return true;
            default:
                throw new ArgumentException("unbekannter Schritt");
        }
    }
}
