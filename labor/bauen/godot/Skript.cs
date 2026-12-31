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
/// Abläufe für die Abnahme (Auftrag O): ablauf KURZ Titel · absicht Satz · fahre X Y [BILDER] · druecke [was geschehen soll] · rechts [..] ·
/// tippe TASTE [..] · knopf Aufschrift · unten TASTE · oben TASTE. Alles mit echten Maus- und Tastenereignissen; je Schritt ein Bild.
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

    // ---- Abläufe: Bildfolgen mit echten Mausbewegungen
    private sealed record Abbild(string Datei, string Art, string Text, string Meldung, string AmZeiger, int Klicks, int Tasten, double Zeit);
    private string _ablauf = "", _ablaufTitel = "", _ablaufAbsicht = "";
    private readonly List<Abbild> _abbilder = new();
    private (string Art, string Text)? _abbild;
    private int _klicks, _tasten;
    private double _dauer;
    private Vector2? _mausWelt;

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
        // Jedes Ereignis einzeln: Sonst verschmilzt Godot eine Bewegung des Skripts mit einer der echten Maus, und die des Skripts geht verloren
        Input.UseAccumulatedInput = false;
    }

    /// <summary>Kennung der Ereignisse, die das Skript selbst schickt.</summary>
    private const int Geraet = 77;

    /// <summary>
    /// Solange ein Skript läuft, zählen nur seine eigenen Ereignisse. Liegt die Maus des Rechners gerade über dem Fenster
    /// oder tippt jemand, während es den Fokus hat, käme das sonst mitten in die Aufnahme.
    /// </summary>
    public override void _Input(InputEvent e)
    {
        if (e.Device != Geraet && e is InputEventMouse or InputEventKey) GetViewport().SetInputAsHandled();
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
        if (_abbild is { } ab)
        {
            var bild = GetViewport().GetTexture().GetImage();
            bild.Resize(1280, 720, Image.Interpolation.Lanczos);
            string datei = $"{_abbilder.Count + 1:00}.jpg";
            Directory.CreateDirectory(Path.Combine(_ordner, _ablauf));
            bild.SaveJpg(Path.Combine(_ordner, _ablauf, datei), 0.84f);
            _abbilder.Add(new Abbild(datei, ab.Art, ab.Text, _haupt.Oberflaeche.Meldungstext, _haupt.Werkzeug.Zeigertext, _klicks, _tasten, _dauer));
            if (OS.GetCmdlineUserArgs().Contains("--genau")) GD.Print($"Abbild {datei} {ab.Art}: Ort {_haupt.Werkzeug.Zeigerort}, über {(GetViewport().GuiGetHoveredControl() is { } c ? c.GetPath().ToString() : "nichts")}, Zeiger „{_haupt.Werkzeug.Zeigertext}“");
            _abbild = null;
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
        SchliesseAblauf();
        GetTree().Quit();
    }

    private static string J(string s) => "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", " / ") + "\"";

    /// <summary>Schreibt zum Ablauf auf, welche Bilder es gibt, wie viele Klicks es waren und wie lange es etwa dauert.</summary>
    private void SchliesseAblauf()
    {
        if (_ablauf.Length == 0 || _abbilder.Count == 0) return;
        string D(double v) => v.ToString("0.0", CultureInfo.InvariantCulture);
        var zeilen = new List<string>
        {
            "{", $"  \"kurz\": {J(_ablauf)},", $"  \"titel\": {J(_ablaufTitel)},", $"  \"absicht\": {J(_ablaufAbsicht)},",
            $"  \"klicks\": {_klicks},", $"  \"tasten\": {_tasten},", $"  \"dauer\": {D(_dauer)},", "  \"bilder\": [",
        };
        for (int i = 0; i < _abbilder.Count; i++)
        {
            var b = _abbilder[i];
            zeilen.Add($"    {{\"datei\": {J(b.Datei)}, \"art\": {J(b.Art)}, \"text\": {J(b.Text)}, \"meldung\": {J(b.Meldung)}, \"zeiger\": {J(b.AmZeiger)}, \"klicks\": {b.Klicks}, \"tasten\": {b.Tasten}, \"zeit\": {D(b.Zeit)}}}{(i + 1 < _abbilder.Count ? "," : "")}");
        }
        zeilen.Add("  ]");
        zeilen.Add("}");
        File.WriteAllLines(Path.Combine(_ordner, _ablauf, "ablauf.json"), zeilen);
        GD.Print($"Ablauf {_ablauf}: {_abbilder.Count} Bilder, {_klicks} Klicks, {_tasten} Tasten, etwa {D(_dauer)} s");
        _ablauf = "";
        _abbilder.Clear();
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
            {
                // Die Szene liegt neben dem Skript oder einen Ordner darüber
                string hier = Path.GetDirectoryName(_datei) ?? "", datei = Path.Combine(hier, w[1] + ".txt");
                if (!File.Exists(datei)) datei = Path.Combine(hier, "..", w[1] + ".txt");
                _zeilen.InsertRange(_zeile, File.ReadAllLines(datei));
            }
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
            case "ablauf":
                SchliesseAblauf();
                _ablauf = w[1];
                _ablaufTitel = string.Join(' ', w.Skip(2));
                _ablaufAbsicht = "";
                _klicks = _tasten = 0;
                _dauer = 0;
                _mausWelt = null;
                _haupt.Oberflaeche.Melde("", false);
                return true;
            case "fang":
                GD.Print("Fang: " + werkzeug.Fangbericht + " | Zeiger: " + werkzeug.Zeigertext.Replace('\n', '/') + " | über: " + (GetViewport().GuiGetHoveredControl() is { } c ? c.GetPath().ToString() + " " + c.GetType().Name : "nichts") + $" | Ort {werkzeug.Zeigerort}");
                return true;
            case "absicht": _ablaufAbsicht = string.Join(' ', w.Skip(1)); return true;
            case "abbild":
                _abbild = (w[1], string.Join(' ', w.Skip(2)));
                _warten = 10;
                return false;
            case "fahre":
            {
                // Die Maus fährt in gerader Linie zum Ziel. Unterwegs entstehen Bilder, das letzte steht am Ziel: So sieht es vor dem Klick aus
                var ziel = new Vector2(Z(w[1]), Z(w[2]));
                int zwischen = w.Length > 3 ? int.Parse(w[3]) : 1;
                var folge = new List<string>();
                if (_mausWelt is { } von)
                {
                    float px = _haupt.Kamera.UnprojectPosition(Stelle(w[1], w[2])).DistanceTo(_haupt.Kamera.UnprojectPosition(Stelle(von.X.ToString(CultureInfo.InvariantCulture), von.Y.ToString(CultureInfo.InvariantCulture))));
                    // Geschätzt wie bei einer ruhigen Hand: eine halbe Sekunde zum Zielen, dazu der Weg
                    _dauer += 0.5 + px / 1000.0;
                    for (int i = 1; i <= zwischen; i++)
                    {
                        var p = von.Lerp(ziel, i / (zwischen + 1f));
                        folge.Add(string.Create(CultureInfo.InvariantCulture, $"echt maus {p.X:0.###} {p.Y:0.###}"));
                        folge.Add("abbild weg");
                    }
                }
                else _dauer += 0.8;
                folge.Add($"echt maus {w[1]} {w[2]}");
                folge.Add("abbild ziel");
                _mausWelt = ziel;
                _zeilen.InsertRange(_zeile, folge);
                return true;
            }
            case "druecke" or "rechts":
                _klicks++;
                _dauer += 0.25;
                _zeilen.InsertRange(_zeile, [w[0] == "rechts" ? "echt rechts" : "echt klick", "warte 6", $"abbild {(w[0] == "rechts" ? "rechts" : "klick")} {string.Join(' ', w.Skip(1))}"]);
                return true;
            case "tippe":
                _tasten++;
                _dauer += 0.5;
                _zeilen.InsertRange(_zeile, [$"echt taste {w[1]}", "warte 6", $"abbild taste {string.Join(' ', w.Skip(2))}"]);
                return true;
            case "knopf":
                _dauer += 0.9;
                _mausWelt = null;
                _zeilen.InsertRange(_zeile, [$"echt knopf {w[1]}", "abbild ziel"]);
                return true;
            case "unten" or "oben":
            {
                // Eine Taste halten, etwa Umschalt. Die Maus muss sich danach rühren, damit die Vorschau neu rechnet
                var taste = Enum.Parse<Key>(w[1], true);
                werkzeug.Echt();
                Input.ParseInputEvent(new InputEventKey { Device = Geraet, Keycode = taste, PhysicalKeycode = taste, Pressed = w[0] == "unten" });
                if (w[0] == "unten") { _tasten++; _dauer += 0.4; }
                werkzeug.Schmutzig();
                _zeilen.InsertRange(_zeile, ["warte 6", $"abbild {(w[0] == "unten" ? "taste" : "los")} {string.Join(' ', w.Skip(2))}"]);
                return true;
            }
            case "satz": _haupt.Oberflaeche.FehlerSatz(string.Join(' ', w.Skip(1))); return true;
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
                    Input.ParseInputEvent(new InputEventMouseMotion { Device = Geraet, Position = _echt, GlobalPosition = _echt });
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
                    { Device = Geraet, Position = _echt, GlobalPosition = _echt, ButtonIndex = taste, Pressed = unten, ButtonMask = unten ? (taste == MouseButton.Left ? MouseButtonMask.Left : MouseButtonMask.Right) : 0 });
                switch (w[1])
                {
                    case "maus": Input.ParseInputEvent(new InputEventMouseMotion { Device = Geraet, Position = _echt, GlobalPosition = _echt }); break;
                    case "klick": Maus(MouseButton.Left, true); Maus(MouseButton.Left, false); break;
                    case "rechts": Maus(MouseButton.Right, true); Maus(MouseButton.Right, false); break;
                    case "taste":
                        var taste = Enum.Parse<Key>(w[2], true);
                        // Ein Buchstabe trägt auch sein Zeichen, damit er in einem Textfeld ankommt
                        Input.ParseInputEvent(new InputEventKey { Device = Geraet, Keycode = taste, PhysicalKeycode = taste, Pressed = true, Unicode = taste is >= Key.A and <= Key.Z ? (long)taste + 32 : 0 });
                        Input.ParseInputEvent(new InputEventKey { Device = Geraet, Keycode = taste, PhysicalKeycode = taste, Pressed = false });
                        break;
                    // Trackpad: echt kneifen x y Faktor, echt wisch|wischalt x y dx dy
                    case "kneifen": Input.ParseInputEvent(new InputEventMagnifyGesture { Device = Geraet, Position = _echt, Factor = Z(w[4]) }); break;
                    case "wisch" or "wischalt": Input.ParseInputEvent(new InputEventPanGesture { Device = Geraet, Position = _echt, Delta = new Vector2(Z(w[4]), Z(w[5])), AltPressed = w[1] == "wischalt" }); break;
                    default: throw new ArgumentException("echt maus|klick|rechts|taste|knopf|kneifen|wisch|wischalt");
                }
                _warten = 4;
                return false;
            }
            case "wo": GD.Print(FormattableString.Invariant($"wo Abstand {_haupt.Kamera.Abstand:0.0} Blick {_haupt.Kamera.Blick.X:0.0} {_haupt.Kamera.Blick.Z:0.0}")); return true;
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
                        Rechteck r => string.Join(" ", r.Ecken) + " Tore " + string.Join(" ", Inhalt.Tore(r).Select(t => t.Ort)),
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
