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

    private Random? _zufall;
    private int _schritte;

    private void Zufallsschritt(Random zufall)
    {
        var werkzeug = _haupt.Werkzeug;
        var z = _haupt.Bau.Jetzt;
        _schritte++;
        P Irgendwo()
        {
            // Meist dicht an etwas Gebautem: Dort liegen die schwierigen Fälle
            var orte = new List<P>();
            foreach (var k in z.Knoten.Values) orte.Add(k.Ort);
            foreach (var r in z.Rechtecke.Values) { orte.AddRange(r.Ecken); orte.Add(r.Mitte); foreach (var t in Inhalt.Tore(r)) orte.Add(t.Ort); }
            foreach (var k in z.Kais.Values) orte.AddRange(k.Punkte);
            foreach (var t in z.Terminals.Values) orte.AddRange(t.Punkte);
            foreach (var f in z.Stellflaechen.Values) orte.AddRange(Inhalt.Teile(f).Umriss);
            foreach (var s in z.Stuecke.Values) orte.Add(s.Form.Bei(s.Form.Laenge / 2));
            if (orte.Count == 0 || zufall.Next(4) == 0) return new P(zufall.Next(420_000, 1_250_000), zufall.Next(260_000, 880_000));
            int weit = zufall.Next(3) == 0 ? 400 : zufall.Next(2) == 0 ? 8_000 : 60_000;
            return orte[zufall.Next(orte.Count)] + new P(zufall.Next(-weit, weit + 1), zufall.Next(-weit, weit + 1));
        }
        var arten = Enum.GetValues<Werkzeugart>();
        string was;
        // Von 40 Schritten: 2 Werkzeugwechsel, 2 Einstellungen, 3 mal fertig, 1 zurück, 2 Tasten, selten Rückgängig, 1 Knopf der Auskunft, 12 mal zeigen, 16 Klicks
        int wurf = zufall.Next(40);
        switch (wurf < 2 ? 0 : wurf < 4 ? 1 : wurf < 7 ? 2 : wurf < 8 ? 3 : wurf < 10 ? 4 : wurf < 11 ? (zufall.Next(5) == 0 ? 5 : 7) : wurf < 12 ? 6 : wurf < 24 ? 7 : 13)
        {
            case 0:
                var art = arten[zufall.Next(arten.Length)];
                // Abreißen seltener, sonst steht bald nichts mehr
                if (art == Werkzeugart.Abreissen && zufall.Next(3) > 0) art = Werkzeugart.Strasse;
                was = $"werkzeug {art}";
                werkzeug.Waehle(art);
                break;
            case 1:
                (string name, string[] werte) = zufall.Next(5) switch
                {
                    0 => ("typ", new[] { "einbahn", "vier", "zwei" }),
                    1 => ("form", new[] { "bogen", "kurve", "gerade" }),
                    2 => ("frei", new[] { "an", "aus" }),
                    3 => ("zweck", new[] { "lkw", "autos", "zug" }),
                    _ => ("seite", new[] { "wenden", "andere", "eine" }),
                };
                string wert = werte[zufall.Next(werte.Length)];
                was = $"option {name} {wert}";
                werkzeug.Option(name, wert);
                break;
            case 2: was = "fertig"; werkzeug.Fertig(); break;
            case 3: was = "zurueck"; werkzeug.Zurueck(); break;
            case 4:
                var taste = new[] { Key.Tab, Key.C, Key.Comma, Key.Period, Key.Delete, Key.Enter, Key.Escape, Key.Key7 }[zufall.Next(8)];
                was = $"taste {taste}";
                werkzeug.Taste(taste);
                break;
            case 5:
                bool vor = zufall.Next(3) == 0;
                was = vor ? "wiederholen" : "rueckgaengig";
                _haupt.Bau.Gib(vor ? Befehl.Vor() : Befehl.Zurueck());
                break;
            case 6 when werkzeug.Gewaehlt != 0:
                switch (zufall.Next(3))
                {
                    case 0: was = "abreissen"; werkzeug.ReisseAb(werkzeug.Gewaehlt); break;
                    case 1: was = "umbauen"; werkzeug.AendereTyp(werkzeug.Gewaehlt, (Strassentyp)zufall.Next(3)); break;
                    default: was = "umwidmen"; werkzeug.AendereZweck(werkzeug.Gewaehlt, (Parkzweck)zufall.Next(3)); break;
                }
                break;
            case <= 12:
            {
                P p = Irgendwo();
                was = $"maus {p.X / 1000f:0.###} {p.Y / 1000f:0.###}".Replace(',', '.');
                werkzeug.Zeige(Lage.V(p, Mathf.Max(0, _haupt.Grund.Hoehe(p))));
                break;
            }
            default:
            {
                P p = Irgendwo();
                was = $"klick {p.X / 1000f:0.###} {p.Y / 1000f:0.###}".Replace(',', '.');
                werkzeug.Zeige(Lage.V(p, Mathf.Max(0, _haupt.Grund.Hoehe(p))));
                werkzeug.Klicke();
                break;
            }
        }
        z = _haupt.Bau.Jetzt;
        GD.Print($"zufall {_schritte}: {was}   [{z.Stuecke.Count} Straßen, {z.Kais.Count} Kais, {z.Terminals.Count} Terminals, {z.Rechtecke.Count} Lager, {z.Stellflaechen.Count} Stellflächen, {z.Krane.Count} Krane]");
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
            // „fehler Ein Satz“ hebt den Stand auf wie die Taste „Fehler merken“, in den Ordner „fehler“ bei den Bildern
            case "fehler":
                _haupt.Oberflaeche.SpeichereFehler(string.Join(' ', w.Skip(1)), GetViewport().GetTexture().GetImage(), Path.Combine(_ordner, "fehler"));
                return true;
            // Hinweise: „hinweis 0“ zeigt den Satz des ersten Symbols, „hinweis aus“ keinen, „hinweis weiter“ drückt den Zähler oben
            case "hinweis":
                if (w[1] == "weiter") _haupt.Oberflaeche.NaechsterHinweis();
                else _haupt.Oberflaeche.HinweisZeigen = w[1] == "aus" ? -1 : int.Parse(w[1]);
                return true;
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
                    werkzeug.NurMaus = knopf.GetGlobalRect().GetCenter();
                    _haupt.Oberflaeche.ZeigerFest = werkzeug.NurMaus;
                    _echt = GetViewport().GetFinalTransform() * knopf.GetGlobalRect().GetCenter();
                    Input.ParseInputEvent(new InputEventMouseMotion { Position = _echt, GlobalPosition = _echt });
                    _warten = 4;
                    return false;
                }
                if (w.Length >= 4)
                {
                    // Nur diese Stelle gilt: Liegt die Maus des Rechners gerade über dem Fenster, verschöbe sie sonst den Zeiger mitten in der Aufnahme
                    werkzeug.NurMaus = _haupt.Kamera.UnprojectPosition(Stelle(w[2], w[3]));
                    _haupt.Oberflaeche.ZeigerFest = null;
                    _echt = GetViewport().GetFinalTransform() * werkzeug.NurMaus.Value;
                }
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
            case "liste":
            {
                // Alles, was steht, mit Lage und Mängeln. Zum Nachsehen nach einem Zufallslauf
                var z = _haupt.Bau.Jetzt;
                foreach (var werk in z.Alle())
                {
                    if (werk is Knoten) continue;
                    string lage = werk switch
                    {
                        Stueck st => $"{st.Typ} {st.Form.Von} {st.Form.Mitte} {st.Form.Nach} Kurve {st.Kurve}",
                        Kai k => string.Join(" ", k.Punkte),
                        Terminal t => string.Join(" ", t.Punkte),
                        Rechteck r => string.Join(" ", r.Ecken),
                        Stellflaeche f => $"{f.Art} {f.Zweck} Abstand {f.Abstand}: {string.Join(" ", f.Punkte)} Umriss {string.Join(" ", Inhalt.Teile(f).Umriss)}",
                        _ => "",
                    };
                    GD.Print($"liste {werk.Id} {z.Name(werk.Id)}: {lage} | {string.Join(" / ", Regeln.Maengel(_haupt.Karte, z, werk.Id))}");
                }
                return true;
            }
            case "zufall":
            {
                // Wie jemand, der das Spiel zum ersten Mal öffnet: irgendein Werkzeug, irgendwohin zeigen, klicken. Ein Schritt je Bild, damit auch jede Vorschau gezeichnet wird
                int rest = int.Parse(w[1]);
                _zufall ??= new Random(w.Length > 2 ? int.Parse(w[2]) : 1);
                if (rest > 1) _zeilen.Insert(_zeile, $"zufall {rest - 1}");
                Zufallsschritt(_zufall);
                _warten = 1;
                return false;
            }
            case "ende":
                _zeile = _zeilen.Count;
                return true;
            default:
                throw new ArgumentException("unbekannter Schritt");
        }
    }
}
