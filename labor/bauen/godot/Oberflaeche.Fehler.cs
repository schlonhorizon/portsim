using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Godot;
using Portsim.Labor.Bauen;

namespace Portsim.Labor.Bild;

/// <summary>
/// „Fehler merken“ (Auftrag O, Teil 7): Eine Taste hebt auf, was gerade zu sehen ist, wie es gebaut wurde und was Leon dazu sagt.
/// In einem Ordner neben dem Programm liegen danach das Bild, der Bauzustand, die letzten 200 Befehle und der Satz.
/// Ein Startbefehl lädt genau diesen Zustand wieder: Baulabor.exe -- --fehler=Ordner, oder ein Doppelklick auf „laden“ im Ordner.
/// </summary>
public partial class Oberflaeche
{
    private PanelContainer _fehlerRahmen = null!;
    private Control _fehlerSperre = null!;
    private LineEdit _fehlerSatz = null!;
    private Image? _fehlerBild;

    private void BaueFehlermerker()
    {
        var spalte = new VBoxContainer();
        spalte.AddThemeConstantOverride("separation", 10);
        spalte.AddChild(Text("Fehler merken", 19));
        spalte.AddChild(Text("Was ist hier falsch? Ein Satz genügt.", 15, Dunkel));
        _fehlerSatz = new LineEdit { CustomMinimumSize = new Vector2(560, 0), PlaceholderText = "zum Beispiel: Die Straße schließt nicht an, obwohl der Ring leuchtet" };
        _fehlerSatz.AddThemeFontSizeOverride("font_size", 16);
        _fehlerSatz.TextSubmitted += _ => SchliesseFehler(true);
        spalte.AddChild(_fehlerSatz);
        var zeile = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.End };
        zeile.AddThemeConstantOverride("separation", 8);
        zeile.AddChild(Knopf("Abbrechen", () => SchliesseFehler(false), "Esc"));
        zeile.AddChild(Knopf("Merken", () => SchliesseFehler(true), "Eingabe"));
        spalte.AddChild(zeile);
        // Solange die Frage offen ist, fängt eine Fläche über dem ganzen Bild jeden Klick ab: Daneben wird nichts gebaut
        _fehlerSperre = new ColorRect { Color = new Color(0, 0, 0, 0.35f), MouseFilter = Control.MouseFilterEnum.Stop, Visible = false };
        _fehlerSperre.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        // Ein Klick daneben nimmt dem Feld sonst die Eingabe: Danach tippt man ins Leere
        _fehlerSperre.GuiInput += e => { if (e is InputEventMouseButton { Pressed: true }) { _fehlerSatz.GrabFocus(); _fehlerSatz.Edit(); } };
        _wurzel.AddChild(_fehlerSperre);
        _fehlerRahmen = Feld(spalte);
        _fehlerRahmen.Visible = false;
        _fehlerRahmen.SetAnchorsPreset(Control.LayoutPreset.Center);
        _fehlerRahmen.GrowHorizontal = Control.GrowDirection.Both;
        _fehlerRahmen.GrowVertical = Control.GrowDirection.Both;
        _wurzel.AddChild(_fehlerRahmen);
    }

    /// <summary>Hält das Bild fest, wie es gerade ist, und fragt nach dem Satz. Erst danach wird gespeichert.</summary>
    public void FehlerMerken()
    {
        if (_fehlerRahmen.Visible) return;
        _fehlerBild = GetViewport().GetTexture().GetImage();
        _fehlerSatz.Text = "";
        _fehlerSperre.Visible = true;
        _fehlerRahmen.Visible = true;
        _fehlerSatz.GrabFocus();
        _haupt.Kamera.Gesperrt = true;
    }

    private void SchliesseFehler(bool merken)
    {
        if (!_fehlerRahmen.Visible) return;
        _fehlerRahmen.Visible = false;
        _fehlerSperre.Visible = false;
        _fehlerSatz.ReleaseFocus();
        _haupt.Kamera.Gesperrt = false;
        if (merken && _fehlerBild != null) SpeichereFehler(_fehlerSatz.Text.Trim(), _fehlerBild, Fehlerordner());
        _fehlerBild = null;
    }

    /// <summary>Für das Skript: den Satz so eintragen, als wäre er getippt.</summary>
    public void FehlerSatz(string satz) { if (_fehlerRahmen.Visible) _fehlerSatz.Text = satz; }

    public override void _Input(InputEvent e)
    {
        // Esc schließt die Frage, statt das Werkzeug wegzulegen. Eingabe merkt, auch wenn das Feld gerade nicht schreibt
        if (_fehlerRahmen is { Visible: true } && e is InputEventKey { Pressed: true, Keycode: Key.Escape or Key.Enter or Key.KpEnter } taste)
        {
            SchliesseFehler(taste.Keycode != Key.Escape);
            GetViewport().SetInputAsHandled();
        }
    }

    /// <summary>
    /// Wo die gemerkten Fehler liegen: im Ordner „fehler“ neben dem Programm. Auf dem Mac in „Dokumente/Baulabor-Fehler“,
    /// weil macOS ein Programm aus „Downloads“ von einem schreibgeschützten Ersatzpfad startet. Aus dem Editor im Benutzerordner von Godot.
    /// Mit --fehlerordner=Pfad nach dem „--“ lässt sich der Ort vorgeben.
    /// </summary>
    public static string Fehlerordner()
    {
        string? vorgabe = OS.GetCmdlineUserArgs().FirstOrDefault(a => a.StartsWith("--fehlerordner="))?["--fehlerordner=".Length..];
        if (!string.IsNullOrEmpty(vorgabe)) return vorgabe;
        if (OS.HasFeature("editor")) return ProjectSettings.GlobalizePath("user://fehler");
        if (OS.GetName() == "macOS") return Path.Combine(OS.GetSystemDir(OS.SystemDir.Documents), "Baulabor-Fehler");
        return Path.Combine(Path.GetDirectoryName(OS.GetExecutablePath()) ?? ".", "fehler");
    }

    /// <summary>Alles, was steht, als Text: je Bauwerk eine Zeile. Daran lässt sich nach dem Laden prüfen, ob wirklich derselbe Zustand dasteht.</summary>
    public static string Abdruck(Zustand z)
    {
        var text = new StringBuilder();
        foreach (var w in z.Alle().OrderBy(w => w.Id))
            text.Append(w.Id).Append(' ').Append(w switch
            {
                Knoten k => $"Knoten {k.Ort.X} {k.Ort.Y}",
                Stueck s => $"Straße {s.Typ} von {s.Von} nach {s.Nach}, Linie {s.Form.Von.X} {s.Form.Von.Y} {s.Form.Mitte.X} {s.Form.Mitte.Y} {s.Form.Nach.X} {s.Form.Nach.Y}, {s.T0} bis {s.T1}",
                Kai k => $"{z.Name(k.Id)}: {string.Join(' ', k.Punkte.Select(p => $"{p.X} {p.Y}"))}",
                Terminal t => $"{z.Name(t.Id)}: {string.Join(' ', t.Punkte.Select(p => $"{p.X} {p.Y}"))}",
                Rechteck r => $"{z.Name(r.Id)}: Mitte {r.Mitte.X} {r.Mitte.Y}, Richtung {r.Richtung.X} {r.Richtung.Y}, {r.Laenge} × {r.Tiefe}, {r.Einfahrten.Length} Einfahrten",
                Stellflaeche f => $"{z.Name(f.Id)}: {string.Join(' ', f.Punkte.Select(p => $"{p.X} {p.Y}"))}",
                Kran k => $"{z.Name(k.Id)}: an {k.Kai}, Abschnitt {k.Abschnitt}, Stelle {k.Stelle}",
                _ => z.Name(w.Id),
            }).Append('\n');
        return text.ToString();
    }

    private static string Pruefzahl(string text)
    {
        ulong h = 14695981039346656037UL;
        foreach (byte b in Encoding.UTF8.GetBytes(text)) { h ^= b; h *= 1099511628211UL; }
        return h.ToString("x16");
    }

    /// <summary>Schreibt den Ordner für einen gemerkten Fehler und sagt oben, wo er liegt.</summary>
    public void SpeichereFehler(string satz, Image bild, string basis)
    {
        try
        {
            var jetzt = DateTime.Now;
            string name = jetzt.ToString("yyyy-MM-dd_HH-mm-ss", CultureInfo.InvariantCulture), ordner = Path.Combine(basis, name);
            for (int nr = 2; Directory.Exists(ordner); nr++) ordner = Path.Combine(basis, $"{name}_{nr}");
            Directory.CreateDirectory(ordner);
            bild.SavePng(Path.Combine(ordner, "bild.png"));

            var bau = _haupt.Bau;
            var protokoll = bau.Protokoll;
            // Der Bauzustand: jeder ausgeführte Befehl seit dem leeren Hafen. Wieder eingespielt, steht genau dasselbe da, auch die Schritte für Rückgängig
            var zustand = new List<string> { "# Baulabor, Bauzustand als Folge der ausgeführten Befehle. Je Zeile: Art, Wert, Spieler, Zahlen (Millimeter)." };
            zustand.AddRange(protokoll.Where(p => p.Grund.Length == 0).Select(p => p.Befehl.Zeile));
            File.WriteAllLines(Path.Combine(ordner, "zustand.txt"), zustand);

            // Die letzten 200 Befehle, auch die abgelehnten, mit dem, was daraus wurde
            var letzte = new List<string> { "# Die letzten Befehle, der jüngste unten. Abgelehnte stehen mit ihrem Grund da." };
            int ab = Math.Max(0, protokoll.Count - 200);
            for (int i = ab; i < protokoll.Count; i++)
                letzte.Add($"{i + 1,5}  {protokoll[i].Befehl.Zeile}  ->  {(protokoll[i].Grund.Length == 0 ? "ausgeführt" : "abgelehnt: " + protokoll[i].Grund)}");
            File.WriteAllLines(Path.Combine(ordner, "befehle.txt"), letzte);

            string abdruck = Abdruck(bau.Jetzt);
            File.WriteAllText(Path.Combine(ordner, "stand.txt"), abdruck);
            var k = _haupt.Kamera;
            string F(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);
            File.WriteAllLines(Path.Combine(ordner, "satz.txt"),
            [
                "Satz: " + (satz.Length > 0 ? satz : "(kein Satz)"),
                "Zeit: " + jetzt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                $"Kamera: {F(k.Blick.X)} {F(-k.Blick.Z)} {F(k.Abstand)} {F(k.Gier)} {F(k.Neigung)}",
                "Werkzeug: " + Werkzeug.Art,
                $"Befehle: {protokoll.Count}, davon {protokoll.Count(p => p.Grund.Length == 0)} ausgeführt",
                $"Bauwerke: {bau.Jetzt.Alle().Count(w => w is not Knoten)}",
                "Abdruck: " + Pruefzahl(abdruck),
            ]);

            // Der Startbefehl, als Datei zum Doppelklicken
            if (OS.GetName() == "macOS")
            {
                string programm = OS.GetExecutablePath(), paket = programm.Contains(".app/") ? programm[..(programm.IndexOf(".app/", StringComparison.Ordinal) + 4)] : programm;
                string datei = Path.Combine(ordner, "laden.command");
                File.WriteAllText(datei, "#!/bin/sh\n# Lädt genau diesen Stand im Baulabor.\nopen -n \"" + paket + "\" --args -- \"--fehler=$(cd \"$(dirname \"$0\")\" && pwd)\"\n");
                OS.Execute("chmod", ["+x", datei]);
            }
            else
                File.WriteAllText(Path.Combine(ordner, "laden.cmd"),
                    "@echo off\r\nrem Laedt genau diesen Stand im Baulabor. Der Ordner liegt in \"fehler\" neben Baulabor.exe.\r\nstart \"\" \"%~dp0..\\..\\Baulabor.exe\" -- \"--fehler=%~dp0.\"\r\n");
            Melde($"Gemerkt im Ordner fehler/{Path.GetFileName(ordner)}: Bild, Bauzustand, {protokoll.Count - ab} Befehle und dein Satz.", false);
            GD.Print("Fehler gemerkt: " + ordner);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Melde("Der Fehler ließ sich nicht aufheben: In den Ordner neben dem Programm darf nicht geschrieben werden. Leg das Programm in einen eigenen Ordner, etwa auf den Schreibtisch.", true);
        }
    }

    /// <summary>Lädt einen gemerkten Fehler: spielt seinen Bauzustand ein, stellt die Kamera und sagt den Satz dazu.</summary>
    public void LadeFehler(string ordner)
    {
        ordner = ordner.Trim('"').TrimEnd('.').TrimEnd('\\', '/');
        string datei = Path.Combine(ordner, "zustand.txt");
        if (!File.Exists(datei)) { Melde("Hier liegt kein gemerkter Fehler: Im Ordner fehlt die Datei zustand.txt.", true); return; }
        try
        {
            _haupt.Leere();
            int abgelehnt = 0;
            foreach (string zeile in File.ReadAllLines(datei))
            {
                if (zeile.Length == 0 || zeile.StartsWith('#')) continue;
                if (!_haupt.Bau.Gib(Befehl.AusZeile(zeile)).Geht) abgelehnt++;
            }
            string satz = "", abdruck = "";
            string angaben = Path.Combine(ordner, "satz.txt");
            if (File.Exists(angaben))
                foreach (string zeile in File.ReadAllLines(angaben))
                {
                    if (zeile.StartsWith("Satz: ")) satz = zeile[6..];
                    if (zeile.StartsWith("Abdruck: ")) abdruck = zeile[9..].Trim();
                    if (zeile.StartsWith("Kamera: "))
                    {
                        var w = zeile[8..].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(t => float.Parse(t, CultureInfo.InvariantCulture)).ToArray();
                        if (w.Length == 5)
                        {
                            _haupt.Kamera.Stelle(Lage.V(new P(Mathf.RoundToInt(w[0] * 1000), Mathf.RoundToInt(w[1] * 1000)), 0) with { Y = _haupt.Kamera.Blick.Y }, w[2], w[3], w[4]);
                            _haupt.Kamera.Sofort();
                        }
                    }
                }
            Werkzeug.Waehle(Werkzeugart.Auswahl);
            bool gleich = abdruck.Length == 0 || Pruefzahl(Abdruck(_haupt.Bau.Jetzt)) == abdruck;
            if (gleich && abgelehnt == 0) Melde("Geladen, genau wie gemerkt" + (satz.Length > 0 ? ": „" + satz + "“" : "."), false);
            else Melde($"Geladen, aber nicht genau wie gemerkt: {(abgelehnt > 0 ? $"{abgelehnt} Befehle wurden abgelehnt. " : "")}Diese Fassung baut anders als die, mit der gemerkt wurde. Vergleich mit stand.txt im Ordner.", true);
            _meldungBis = Time.GetTicksMsec() / 1000.0 + 12;
        }
        catch (Exception e) when (e is IOException or FormatException or ArgumentException or UnauthorizedAccessException)
        {
            Melde("Der gemerkte Fehler ließ sich nicht lesen: " + e.Message, true);
        }
    }
}
