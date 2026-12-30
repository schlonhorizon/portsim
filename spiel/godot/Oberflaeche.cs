using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Portsim.Simulation;

namespace Portsim.Bild;

/// <summary>Informationen oben, Bauen unten, Meldungen rechts, Hilfe und Menü. Gestaltung vorläufig, der richtige Entwurf kommt in Etappe 8.</summary>
public partial class Oberflaeche : CanvasLayer
{
    private static readonly string[] Monate = ["Januar", "Februar", "März", "April", "Mai", "Juni", "Juli", "August", "September", "Oktober", "November", "Dezember"];
    private static readonly Color Flaeche = new(0.075f, 0.095f, 0.115f, 0.93f), Rand = new(0.24f, 0.29f, 0.33f), Schrift = new(0.90f, 0.92f, 0.92f), Leise = new(0.62f, 0.67f, 0.70f), Akzent = new(0.93f, 0.70f, 0.24f);

    private readonly List<Button> _stufen = new();
    private Control _wurzel = null!, _menue = null!, _hilfe = null!;
    private PanelContainer _messKasten = null!;
    private PanelContainer _auskunft = null!;
    private Label _titel = null!, _unter = null!, _lage = null!;
    private GridContainer _zeilen = null!;
    private Button _folgen = null!;
    private VBoxContainer _kette = null!;
    private readonly List<Button> _glieder = new();
    private readonly List<(Sache Art, int Id)> _ziele = new();
    private Label _name = null!, _datum = null!, _uhrzeit = null!, _messung = null!, _langsam = null!;
    private VBoxContainer _meldungen = null!, _seite = null!, _links = null!, _maengel = null!;
    private PanelContainer _maengelkasten = null!, _baukasten = null!;
    private readonly List<Button> _werkzeuge = new();
    private readonly Dictionary<string, bool> _geklappt = new(); // was der Spieler selbst auf- oder zugeklappt hat
    private Label _bautitel = null!, _bauhinweis = null!, _zahl = null!;
    private Button _raster = null!, _winkel = null!, _einrasten = null!, _oben = null!, _einbahn = null!, _kurve = null!, _zurueck = null!, _umbenennen = null!, _abreissen = null!, _drehen = null!;
    private HBoxContainer _zahlwahl = null!;
    private GridContainer _kauf = null!;
    private readonly List<(Werkart Art, Button Weniger, Label Zahl, Button Mehr)> _geraete = new();
    private LineEdit _neuerName = null!;
    private Hafenplan? _gemaengelt;
    private const int Leistenhoehe = 76;
    private Haupt _haupt = null!;

    public bool MenueOffen => _menue.Visible;
    public bool HilfeOffen { get => _hilfe.Visible; set => _hilfe.Visible = value; }
    public bool MessungOffen { get => _messKasten.Visible; set => _messKasten.Visible = value; }

    public void Baue(Haupt haupt, int[] tempostufen)
    {
        _haupt = haupt;
        _wurzel = new Control { Theme = Gestalt(), MouseFilter = Control.MouseFilterEnum.Ignore };
        _wurzel.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        AddChild(_wurzel);
        Leiste(tempostufen);

        _meldungen = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, Alignment = BoxContainer.AlignmentMode.End };
        Verankere(_meldungen, Control.LayoutPreset.BottomRight, 16, Leistenhoehe + 150);
        _meldungen.AddThemeConstantOverride("separation", 6);

        _hilfe = Kasten(Control.LayoutPreset.BottomLeft, Hilfetext(), 15);
        _messung = new Label();
        _messung.AddThemeFontSizeOverride("font_size", 14);
        _messKasten = new PanelContainer { Visible = false };
        _messKasten.AddChild(_messung);
        _links = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        _links.AddThemeConstantOverride("separation", 10);
        Verankere(_links, Control.LayoutPreset.TopLeft, 16);
        Maengelkasten();
        _links.AddChild(_messKasten);
        Bauleiste();

        Auskunftskasten();
        _menue = new ColorRect { Color = new Color(0, 0, 0, 0.45f), Visible = false };
        _menue.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        _wurzel.AddChild(_menue);
        var mitte = new CenterContainer();
        mitte.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        _menue.AddChild(mitte);
        var kasten = new PanelContainer { CustomMinimumSize = new Vector2(520, 0) };
        mitte.AddChild(kasten);
        _seite = new VBoxContainer();
        _seite.AddThemeConstantOverride("separation", 10);
        kasten.AddChild(_seite);
    }

    private static string Hilfetext() =>
        "Bewegen            W A S D oder Pfeile, mittlere Maustaste ziehen\n" +
        "Drehen, neigen     rechte Maustaste ziehen, Q E und R F\n" +
        "Zoomen             Mausrad\n" +
        "Übersicht          Pos1\n" +
        "Anklicken          linke Maustaste\n" +
        "Angeklicktem folgen  V\n" +
        "Container folgen   N nimmt den nächsten vom Schiff\n" +
        "Tempo              1 2 3 4, Leertaste für Pause\n" +
        "Bauen              Werkzeug unten wählen, linke Maustaste\n" +
        "Ein Schritt zurück   rechte Maustaste oder Esc\n" +
        "Nicht einrasten    Strg halten\n" +
        "Rückgängig         Strg Z\n" +
        "Ausgewähltes abreißen   Entf\n" +
        "Vorderseite drehen  X\n" +
        "Draufsicht         O\n" +
        "Raster             G\n" +
        "Schnell speichern  F5, laden F9\n" +
        "Messwerte          F3\n" +
        "Menü               Esc\n" +
        "Diese Hilfe        F1\n\n" +
        "Zum Testen: T rechnet eine Stunde weiter";

    private void Leiste(int[] tempostufen)
    {
        var leiste = new PanelContainer();
        Verankere(leiste, Control.LayoutPreset.CenterTop, 0);
        var reihe = new HBoxContainer();
        reihe.AddThemeConstantOverride("separation", 10);
        leiste.AddChild(reihe);
        _name = new Label { CustomMinimumSize = new Vector2(220, 0), ClipText = true, TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis };
        _name.AddThemeColorOverride("font_color", Leise);
        reihe.AddChild(_name);
        // Feste Breiten: Nichts springt, wenn sich eine Zahl ändert
        _datum = new Label { CustomMinimumSize = new Vector2(190, 0), HorizontalAlignment = HorizontalAlignment.Right };
        _uhrzeit = new Label { CustomMinimumSize = new Vector2(96, 0), HorizontalAlignment = HorizontalAlignment.Right };
        reihe.AddChild(_datum);
        reihe.AddChild(_uhrzeit);
        reihe.AddChild(new Control { CustomMinimumSize = new Vector2(8, 0) });
        for (int i = 0; i <= tempostufen.Length; i++)
        {
            int stufe = i;
            var k = new Button
            {
                Text = i == 0 ? "Pause" : i.ToString(), ToggleMode = true, FocusMode = Control.FocusModeEnum.None, CustomMinimumSize = new Vector2(i == 0 ? 76 : 42, 36),
                TooltipText = i == 0 ? "Anhalten (Leertaste)" : tempostufen[i - 1] == 1 ? "So schnell wie in echt (Taste 1)" : $"{tempostufen[i - 1]}-mal so schnell wie in echt (Taste {i})",
            };
            k.Pressed += () => _haupt.Stufe = stufe;
            _stufen.Add(k);
            reihe.AddChild(k);
        }
        var menue = new Button { Text = "Menü", FocusMode = Control.FocusModeEnum.None, CustomMinimumSize = new Vector2(76, 36), TooltipText = "Speichern, Laden, Einstellungen (Esc)" };
        menue.Pressed += OeffneMenue;
        reihe.AddChild(menue);
        _langsam = new Label { Visible = false, HorizontalAlignment = HorizontalAlignment.Center };
        _langsam.AddThemeColorOverride("font_color", Akzent);
        Verankere(_langsam, Control.LayoutPreset.CenterTop, 62);
    }

    public void Zeige(Welt welt, int stufe, string messung, int echterFaktor, int faktor)
    {
        var u = welt.Uhr;
        _name.Text = welt.HafenName;
        _datum.Text = u.TageJeMonat == 1 ? $"{Monate[u.Monat - 1]}, Jahr {u.Jahr}" : $"{u.Tag}. {Monate[u.Monat - 1]}, Jahr {u.Jahr}";
        _uhrzeit.Text = $"{u.Stunde:00}:{u.Minute:00} Uhr";
        for (int i = 0; i < _stufen.Count; i++) _stufen[i].SetPressedNoSignal(i == stufe);
        if (_messKasten.Visible) _messung.Text = messung;
        _langsam.Visible = echterFaktor < faktor;
        if (_langsam.Visible) _langsam.Text = $"Der Rechner schafft gerade nur {echterFaktor}-fach statt {faktor}-fach";
    }

    private void Auskunftskasten()
    {
        _auskunft = new PanelContainer { Visible = false, CustomMinimumSize = new Vector2(400, 0) };
        Verankere(_auskunft, Control.LayoutPreset.TopRight, 16);
        var spalte = new VBoxContainer();
        spalte.AddThemeConstantOverride("separation", 8);
        _auskunft.AddChild(spalte);
        _titel = new Label();
        _titel.AddThemeFontSizeOverride("font_size", 22);
        spalte.AddChild(_titel);
        _unter = new Label();
        _unter.AddThemeColorOverride("font_color", Leise);
        spalte.AddChild(_unter);
        _zeilen = new GridContainer { Columns = 2 };
        _zeilen.AddThemeConstantOverride("h_separation", 16);
        spalte.AddChild(_zeilen);
        // Platz für zwei Zeilen, damit der Kasten beim Wechsel nicht springt
        _lage = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart, CustomMinimumSize = new Vector2(368, 56), VerticalAlignment = VerticalAlignment.Center };
        spalte.AddChild(_lage);
        _neuerName = new LineEdit { MaxLength = Welt.NameLaenge, Visible = false, CustomMinimumSize = new Vector2(368, 40), PlaceholderText = "Neuer Name" };
        _neuerName.TextSubmitted += name => { _haupt.Benenne(name); _neuerName.Visible = false; };
        _neuerName.FocusExited += () => _neuerName.Visible = false;
        spalte.AddChild(_neuerName);
        spalte.MoveChild(_neuerName, 1);
        var bau = new HBoxContainer();
        bau.AddThemeConstantOverride("separation", 8);
        spalte.AddChild(bau);
        _umbenennen = Schmal("Umbenennen", "Einen eigenen Namen vergeben", () => { _neuerName.Text = _titel.Text; _neuerName.Visible = true; _neuerName.GrabFocus(); _neuerName.SelectAll(); }, bau);
        _abreissen = Schmal("Abreißen", "Leeres verschwindet sofort, alles andere wird erst geleert (Entf)", () => _haupt.ReisseGewaehltes(), bau);
        foreach (var k in new[] { _umbenennen, _abreissen }) k.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        var reihe = new HBoxContainer();
        reihe.AddThemeConstantOverride("separation", 8);
        spalte.AddChild(reihe);
        _folgen = new Button { Text = "Folgen", ToggleMode = true, FocusMode = Control.FocusModeEnum.None, CustomMinimumSize = new Vector2(0, 38), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, TooltipText = "Die Kamera bleibt dabei (Taste V)" };
        _folgen.Pressed += () => _haupt.Folgt = _folgen.ButtonPressed;
        reihe.AddChild(_folgen);
        var zu = new Button { Text = "Schließen", FocusMode = Control.FocusModeEnum.None, CustomMinimumSize = new Vector2(0, 38), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, TooltipText = "Esc" };
        zu.Pressed += () => _haupt.Waehle(default);
        reihe.AddChild(zu);
        _kauf = new GridContainer { Columns = 4 };
        _kauf.AddThemeConstantOverride("h_separation", 8);
        spalte.AddChild(_kauf);
        spalte.MoveChild(_kauf, _lage.GetIndex() + 1);
        foreach (var (art, name, hilfe) in new[] { (Werkart.Zugmaschine, "Zugmaschinen", "Bringen Container vom Kran ins Lager. Zwei bis drei je Mobilkran halten ihn gut in Arbeit"), (Werkart.Stapler, "Reach Stacker", "Stapeln Container und beladen Lkw. Je Containerlager braucht es mindestens einen") })
        {
            _kauf.AddChild(new Label { Text = name, CustomMinimumSize = new Vector2(196, 0), TooltipText = hilfe, MouseFilter = Control.MouseFilterEnum.Stop });
            var weniger = Schmal("−", "Eins abgeben. Es verschwindet, sobald es leer ist", () => _haupt.Kaufe(art, -1), _kauf);
            var zahl = new Label { CustomMinimumSize = new Vector2(56, 0), HorizontalAlignment = HorizontalAlignment.Center };
            _kauf.AddChild(zahl);
            var mehr = Schmal("+", "Eins kaufen", () => _haupt.Kaufe(art, 1), _kauf);
            weniger.CustomMinimumSize = mehr.CustomMinimumSize = new Vector2(44, 38);
            _geraete.Add((art, weniger, zahl, mehr));
        }
        // Die Wartekette steht ganz unten: Wird sie länger oder kürzer, bleibt darüber alles an seinem Platz
        _kette = new VBoxContainer();
        _kette.AddThemeConstantOverride("separation", 4);
        spalte.AddChild(_kette);
        var kopf = new Label { Text = "Woran es liegt" };
        kopf.AddThemeColorOverride("font_color", Leise);
        _kette.AddChild(kopf);
        for (int i = 0; i < Auskunft.Kettenzeilen; i++)
        {
            int nr = i;
            var k = new Button { FocusMode = Control.FocusModeEnum.None, CustomMinimumSize = new Vector2(368, 56), Alignment = HorizontalAlignment.Left, ClipText = true };
            k.Pressed += () => { if (_ziele[nr].Art != Sache.Nichts) _haupt.GeheZu(_ziele[nr]); };
            _glieder.Add(k);
            _ziele.Add(default);
            _kette.AddChild(k);
        }
    }

    /// <param name="werk">Das Bauwerk dahinter, wenn es eins gibt.</param>
    internal void ZeigeAuskunft(Auskunft.Text? a, bool folgt, bool da, Bauwerk? werk)
    {
        _auskunft.Visible = a != null;
        if (a == null) { _neuerName.Visible = false; return; }
        _umbenennen.Visible = werk != null;
        _abreissen.Visible = werk is { Fest: false };
        _folgen.Visible = _haupt.Gewaehlt.Art != Sache.Bauwerk; // Gebautes läuft nicht weg
        if (werk != null) _abreissen.Text = werk.Abriss ? "Doch behalten" : "Abreißen";
        _kauf.Visible = werk is { Art: Werkart.Terminal, Abriss: false };
        if (_kauf.Visible)
            foreach (var (art, weniger, zahl, mehr) in _geraete)
            {
                int gekauft = _haupt.Geraete(werk!.Nr, art);
                zahl.Text = gekauft.ToString();
                weniger.Disabled = gekauft == 0;
                mehr.Disabled = art == Werkart.Stapler && !_haupt.HatLager(werk.Nr);
                mehr.TooltipText = mehr.Disabled ? "Dafür braucht das Terminal zuerst ein Containerlager" : "Eins kaufen";
            }
        var titel = a.Titel.Split('\n');
        _titel.Text = titel[0];
        _unter.Text = titel.Length > 1 ? titel[1] : "";
        _unter.Visible = titel.Length > 1;
        while (_zeilen.GetChildCount() < a.Zeilen.Count * 2)
            _zeilen.AddChild(new Label { CustomMinimumSize = new Vector2(_zeilen.GetChildCount() % 2 == 0 ? 210 : 142, 0) });
        for (int i = 0; i < _zeilen.GetChildCount(); i++)
        {
            var l = _zeilen.GetChild<Label>(i);
            l.Visible = i < a.Zeilen.Count * 2;
            if (!l.Visible) continue;
            var (was, wert, jetzt) = a.Zeilen[i / 2];
            // Die laufende Station ist am Zeichen zu erkennen, nicht nur an der Farbe
            l.Text = i % 2 == 0 ? (jetzt ? "▸ " : "") + was : wert;
            l.AddThemeColorOverride("font_color", jetzt ? Akzent : i % 2 == 0 ? Leise : Schrift);
        }
        _lage.Text = a.Lage;
        _lage.Visible = a.Lage.Length > 0;
        _kette.Visible = a.Kette.Count > 0;
        for (int i = 0; i < _glieder.Count; i++)
        {
            var k = _glieder[i];
            k.Visible = i < a.Kette.Count;
            if (!k.Visible) continue;
            var (art, id, wer, was, ursache) = a.Kette[i];
            _ziele[i] = (art, id);
            k.Disabled = art == Sache.Nichts;
            k.CustomMinimumSize = new Vector2(368, art == Sache.Nichts ? 34 : 56);
            string text = art == Sache.Nichts ? wer : $"{(ursache ? "▸ Ursache: " : "")}{wer}\n{was}";
            if (k.Text != text) k.Text = text;
            k.TooltipText = art == Sache.Nichts ? "" : "Dorthin springen";
            k.AddThemeColorOverride("font_color", ursache ? Akzent : Schrift);
            k.AddThemeColorOverride("font_hover_color", ursache ? Akzent : Schrift);
        }
        _folgen.SetPressedNoSignal(folgt);
        _folgen.Disabled = !da;
        _auskunft.Size = _auskunft.Size with { Y = 0 };
    }

    public void Melde(string text, bool problem = false)
    {
        var kasten = new PanelContainer { SizeFlagsHorizontal = Control.SizeFlags.ShrinkEnd, MouseFilter = Control.MouseFilterEnum.Ignore };
        var zeile = new Label { Text = problem ? "!  " + text : text };
        if (problem) zeile.AddThemeColorOverride("font_color", Akzent);
        kasten.AddChild(zeile);
        _meldungen.AddChild(kasten);
        while (_meldungen.GetChildCount() > 5) { var alt = _meldungen.GetChild(0); _meldungen.RemoveChild(alt); alt.QueueFree(); }
        var ablauf = kasten.CreateTween();
        ablauf.TweenInterval(problem ? 9 : 4);
        ablauf.TweenProperty(kasten, "modulate:a", 0f, 0.5f);
        ablauf.TweenCallback(Callable.From(kasten.QueueFree));
    }

    public void OeffneMenue()
    {
        _menue.Visible = true;
        Hauptseite();
    }

    public void SchliesseMenue()
    {
        _menue.Visible = false;
        GetViewport().GuiReleaseFocus();
    }

    private void Leere(string titel)
    {
        foreach (var kind in _seite.GetChildren()) { _seite.RemoveChild(kind); kind.QueueFree(); }
        var t = new Label { Text = titel };
        t.AddThemeFontSizeOverride("font_size", 24);
        _seite.AddChild(t);
    }

    private Button Knopf(string text, Action tu, Godot.Container? wohin = null)
    {
        var k = new Button { Text = text, CustomMinimumSize = new Vector2(0, 42), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, Alignment = HorizontalAlignment.Left, ClipText = true };
        k.Pressed += tu;
        (wohin ?? _seite).AddChild(k);
        return k;
    }

    private void Hauptseite()
    {
        Leere("PORTSIM");
        Knopf("Weiterspielen", SchliesseMenue);
        Knopf("Speichern", () => { if (_haupt.Speichere()) SchliesseMenue(); });
        Knopf("Laden", Ladeseite);
        Knopf("Einstellungen", Einstellungsseite);
        Knopf("Neuer Hafen", Neuseite);
        Knopf("Spiel beenden", () => Rueckfrage("Spiel beenden?", "Was du seit dem letzten Speichern gemacht hast, geht verloren.", "Beenden", () => GetTree().Quit()));
    }

    private void Neuseite()
    {
        Leere("Neuer Hafen");
        _seite.AddChild(new Label { Text = "Was du seit dem letzten Speichern gemacht hast, geht verloren.", AutowrapMode = TextServer.AutowrapMode.WordSmart });
        Knopf("Leeres Gelände: alles selbst bauen", () => { _haupt.Neu(leer: true); SchliesseMenue(); });
        Knopf("Fertiger Hafen: ansehen und umbauen", () => { _haupt.Neu(leer: false); SchliesseMenue(); });
        Knopf("Zurück", Hauptseite);
    }

    private void Rueckfrage(string titel, string text, string ja, Action tu)
    {
        Leere(titel);
        _seite.AddChild(new Label { Text = text, AutowrapMode = TextServer.AutowrapMode.WordSmart });
        Knopf(ja, tu);
        Knopf("Zurück", Hauptseite);
    }

    private void Ladeseite()
    {
        Leere("Laden");
        var liste = _haupt.Spielstaende();
        if (liste.Count == 0) _seite.AddChild(new Label { Text = "Noch nichts gespeichert." });
        var rolle = new ScrollContainer { CustomMinimumSize = new Vector2(0, Mathf.Min(8, liste.Count) * 48), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var spalte = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        rolle.AddChild(spalte);
        _seite.AddChild(rolle);
        foreach (var (datei, name) in liste) Knopf(name, () => { if (_haupt.Lade(datei)) SchliesseMenue(); }, spalte);
        Knopf("Zurück", Hauptseite);
    }

    private void Einstellungsseite()
    {
        Leere("Einstellungen");
        var uhr = _haupt.Welt.Uhr;

        _seite.AddChild(new Label { Text = "Name des Hafens" });
        var name = new LineEdit { Text = _haupt.Welt.HafenName, MaxLength = Welt.NameLaenge, CustomMinimumSize = new Vector2(0, 40) };
        void Benenne() { if (name.Text != _haupt.Welt.HafenName) _haupt.Welt.Gib(new Befehl(BefehlArt.HafenBenennen, text: name.Text)); }
        name.TextSubmitted += _ => { Benenne(); name.ReleaseFocus(); };
        name.FocusExited += Benenne;
        _seite.AddChild(name);

        Auswahl("Sonne und Kalender laufen", [("so schnell wie der Betrieb", 1), ("2-mal so schnell", 2), ("3-mal so schnell", 3)], uhr.Abstand, w => _haupt.Welt.Gib(new Befehl(BefehlArt.UhrenabstandSetzen, w)));
        Auswahl("Ein Monat dauert", [("1 Tag", 1), ("2 Tage", 2), ("3 Tage", 3), ("30 Tage", 30)], uhr.TageJeMonat, w => _haupt.Welt.Gib(new Befehl(BefehlArt.MonatslaengeSetzen, w)));
        if (_haupt.Welt.Hafen is { } hafen)
            Auswahl("Container stapeln", [("klug, nach Abholzeit", (int)Stapelregel.Klug), ("zum Vergleich: nächster freier Platz", (int)Stapelregel.NaechsterPlatz)], (int)hafen.Regel, w => _haupt.Welt.Gib(new Befehl(BefehlArt.StapelregelSetzen, w)));
        Schalter("Vollbild", _haupt.Vollbild, an => _haupt.Vollbild = an);
        Schalter("Bildsynchronisation", _haupt.Synchron, an => _haupt.Synchron = an);
        Knopf("Zurück", () => { Benenne(); Hauptseite(); });
    }

    private void Auswahl(string titel, (string Text, int Wert)[] werte, int jetzt, Action<int> tu)
    {
        _seite.AddChild(new Label { Text = titel });
        var feld = new OptionButton { CustomMinimumSize = new Vector2(0, 40) };
        foreach (var (text, wert) in werte) feld.AddItem(text, wert);
        if (feld.GetItemIndex(jetzt) < 0) feld.AddItem(jetzt.ToString(), jetzt);
        feld.Select(feld.GetItemIndex(jetzt));
        feld.ItemSelected += i => tu(feld.GetItemId((int)i));
        _seite.AddChild(feld);
    }

    private void Schalter(string titel, bool an, Action<bool> tu)
    {
        var s = new CheckButton { Text = titel, ButtonPressed = an };
        s.Toggled += x => tu(x);
        _seite.AddChild(s);
    }

    // ------------------------------------------------------------- Bauleiste

    private Button Schmal(string text, string hilfe, Action tu, Control wohin, bool schalter = false)
    {
        var k = new Button { Text = text, TooltipText = hilfe, ToggleMode = schalter, FocusMode = Control.FocusModeEnum.None, CustomMinimumSize = new Vector2(0, 38) };
        k.Pressed += tu;
        wohin.AddChild(k);
        return k;
    }

    private void Bauleiste()
    {
        var spalte = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore, Alignment = BoxContainer.AlignmentMode.End };
        spalte.AddThemeConstantOverride("separation", 8);
        Verankere(spalte, Control.LayoutPreset.CenterBottom, 10);

        // Der Kasten zum Werkzeug steht über der Leiste und ist nur beim Bauen zu sehen
        _baukasten = new PanelContainer { Visible = false, SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter, CustomMinimumSize = new Vector2(940, 0) };
        spalte.AddChild(_baukasten);
        var innen = new VBoxContainer();
        innen.AddThemeConstantOverride("separation", 6);
        _baukasten.AddChild(innen);
        _bauhinweis = new Label();
        innen.AddChild(_bauhinweis);
        _bautitel = new Label();
        _bautitel.AddThemeColorOverride("font_color", Leise);
        _bautitel.AddThemeFontSizeOverride("font_size", 16);
        innen.AddChild(_bautitel);
        var wahl = new HBoxContainer();
        wahl.AddThemeConstantOverride("separation", 8);
        innen.AddChild(wahl);
        var bau = _haupt.Bau;
        _einrasten = Schmal("Einrasten", "Straßen, Kaikanten, Ecken und gleiche Abstände ziehen den Zeiger an. Strg hält es kurz an.", () => bau.Einrasten = !bau.Einrasten, wahl, true);
        _winkel = Schmal("Winkel", "Alle 15 Grad rastet die Richtung ein", () => bau.WinkelFest = !bau.WinkelFest, wahl, true);
        _raster = Schmal("Raster", "Punkte liegen auf einem Raster von 5 m (Taste G)", () => _haupt.Raster = !_haupt.Raster, wahl, true);
        _oben = Schmal("Draufsicht", "Senkrecht von oben und wieder zurück (Taste O)", () => _haupt.Kamera.Draufsicht(), wahl, true);
        wahl.AddChild(new Control { CustomMinimumSize = new Vector2(16, 0) });
        _einbahn = Schmal("Einbahnstraße", "In der Richtung, in der du ziehst", () => bau.Einbahn = !bau.Einbahn, wahl, true);
        _kurve = Schmal("Kurve", "Drei Klicks: Anfang, wohin der Bogen zieht, Ende", () => bau.Kurve = !bau.Kurve, wahl, true);
        _drehen = Schmal("Vorderseite drehen", "Ein Viertel weiter (Taste X). Vorn fahren die Lkw vor", bau.Drehe, wahl);
        _zahlwahl = new HBoxContainer();
        _zahlwahl.AddThemeConstantOverride("separation", 6);
        wahl.AddChild(_zahlwahl);
        void Aendere(int um) => bau.Lagen = Math.Clamp(bau.Lagen + um, 1, 5);
        Schmal("−", "Weniger", () => Aendere(-1), _zahlwahl).CustomMinimumSize = new Vector2(38, 38);
        _zahl = new Label { CustomMinimumSize = new Vector2(120, 0), HorizontalAlignment = HorizontalAlignment.Center };
        _zahlwahl.AddChild(_zahl);
        Schmal("+", "Mehr", () => Aendere(1), _zahlwahl).CustomMinimumSize = new Vector2(38, 38);

        var leiste = new PanelContainer { SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter };
        leiste.AddThemeStyleboxOverride("panel", Form(Flaeche, Rand, 8, 7));
        spalte.AddChild(leiste);
        var reihe = new HBoxContainer();
        reihe.AddThemeConstantOverride("separation", 5);
        leiste.AddChild(reihe);
        foreach (var w in Bauwerkzeug.Alle)
        {
            if (w.Art == 0) reihe.AddChild(new Control { CustomMinimumSize = new Vector2(10, 0) });
            var k = Schmal(w.Name, w.Erklaerung, () => bau.Nimm(w), reihe, true);
            k.AddThemeFontSizeOverride("font_size", 16);
            _werkzeuge.Add(k);
        }
        _zurueck = Schmal("Rückgängig", "Den letzten Bauschritt zurücknehmen (Strg Z)", () => _haupt.NimmZurueck(), reihe);
        _zurueck.AddThemeFontSizeOverride("font_size", 16);
    }

    public void ZeigeBauleiste()
    {
        var bau = _haupt.Bau;
        var w = bau.Gewaehlt;
        for (int i = 0; i < _werkzeuge.Count; i++) _werkzeuge[i].SetPressedNoSignal(Bauwerkzeug.Alle[i] == w);
        _zurueck.Disabled = _haupt.Welt.Rueckgaengig == 0;
        _baukasten.Visible = w != null;
        if (w == null) return;
        _bauhinweis.Text = bau.Hinweis;
        _bautitel.Text = w.Erklaerung;
        _einrasten.Visible = _winkel.Visible = _raster.Visible = w.Art != 0;
        _einrasten.SetPressedNoSignal(bau.Einrasten);
        _winkel.SetPressedNoSignal(bau.WinkelFest);
        _raster.SetPressedNoSignal(_haupt.Raster);
        _oben.SetPressedNoSignal(_haupt.Kamera.VonOben);
        _einbahn.Visible = _kurve.Visible = w.Art == Werkart.Strasse;
        _einbahn.SetPressedNoSignal(bau.Einbahn);
        _kurve.SetPressedNoSignal(bau.Kurve);
        _zahlwahl.Visible = w.Art == Werkart.Containerlager;
        _drehen.Visible = w.Art is Werkart.Containerlager or Werkart.Halde or Werkart.Parkplatz;
        _winkel.Visible &= w.Art is Werkart.Strasse or Werkart.Kaimauer or Werkart.Terminal;
        _zahl.Text = bau.Lagen == 1 ? "1 Lage" : $"{bau.Lagen} Lagen";
    }

    // ------------------------------------------------------- Weg der Ladung

    private void Maengelkasten()
    {
        _maengelkasten = new PanelContainer { Visible = false, SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin };
        _links.AddChild(_maengelkasten);
        _maengel = new VBoxContainer();
        _maengel.AddThemeConstantOverride("separation", 3);
        _maengelkasten.AddChild(_maengel);
    }

    /// <summary>Was auf dem Weg vom Schiff bis zum Tor schon steht und was noch fehlt. Ändert sich nur, wenn gebaut wird.</summary>
    public void ZeigeMaengel(Hafen h)
    {
        if (h.Plan == _gemaengelt) return;
        _gemaengelt = h.Plan;
        foreach (var kind in _maengel.GetChildren()) { _maengel.RemoveChild(kind); kind.QueueFree(); }
        var kopf = new Label { Text = "Vom Schiff bis zum Tor" };
        kopf.AddThemeColorOverride("font_color", Leise);
        _maengel.AddChild(kopf);
        foreach (var weg in Ladungsweg.Alle(h))
        {
            bool offen = _geklappt.TryGetValue(weg.Ware, out bool so) && !weg.Fertig ? so : weg.Offen;
            int da = weg.Schritte.Count(s => s.Da && !s.Freiwillig), alle = weg.Schritte.Count(s => !s.Freiwillig);
            string stand = weg.Fertig ? "vollständig" : weg.Hindernis.Length > 0 ? "noch nicht in Betrieb" : $"{da} von {alle}";
            Zeile($"{(weg.Fertig ? "✓" : offen ? "▾" : "▸")}  {weg.Ware}: {stand}", weg.Fertig ? "Der Weg ist frei, Schiffe kommen von selbst" : "Auf- und zuklappen", weg.Fertig ? null : () => { _geklappt[weg.Ware] = !offen; _gemaengelt = null; });
            if (!offen || weg.Fertig) continue;
            var naechster = weg.Schritte.Find(s => !s.Da && !s.Freiwillig);
            foreach (var s in weg.Schritte)
            {
                // Erklärt wird nur der nächste Schritt. Zu den anderen steht es in der Hilfe an der Zeile
                bool dran = s == naechster;
                var k = Zeile($"     {(s.Da ? "✓" : s.Freiwillig ? "–" : "○")}  {s.Name}{(s.Freiwillig ? " (freiwillig)" : "")}{(dran ? "\n" + Umbruch(s.Text, "          ") : "")}", (s.Da ? "" : s.Text + "\n") + (s.Werkzeug != null ? "Klick nimmt das Werkzeug" : s.Werk != 0 ? "Klick öffnet das Terminal" : ""),
                    s.Werkzeug is { } w ? () => { if (_haupt.Bau.Gewaehlt != w) _haupt.Bau.Nimm(w); } : s.Werk != 0 ? () => { _haupt.Bau.Nimm(null); _haupt.Waehle((Sache.Bauwerk, s.Werk)); } : null);
                k.AddThemeFontSizeOverride("font_size", 16);
                foreach (string farbe in new[] { "font_color", "font_hover_color", "font_disabled_color" }) k.AddThemeColorOverride(farbe, dran ? Schrift : Leise);
            }
            if (weg.Hindernis.Length > 0) Zeile($"     !  {Umbruch(weg.Hindernis)}", "Dorthin springen", () => _haupt.GeheZuWerk(weg.HindernisWerk));
        }
        // Einzelne Bauwerke, denen etwas fehlt, obwohl der Weg sonst steht
        var maengel = Auskunft.Maengel(h);
        for (int i = 0; i < Math.Min(4, maengel.Count); i++)
        {
            var (werk, text) = maengel[i];
            Zeile(i == 3 && maengel.Count > 4 ? $"… und {maengel.Count - 3} weitere" : $"!  {Umbruch(text)}", "Dorthin springen", () => _haupt.GeheZuWerk(werk));
        }
        _maengelkasten.Visible = true;
        _maengelkasten.Size = Vector2.Zero;

        Button Zeile(string text, string hilfe, Action? tu)
        {
            var k = Schmal(text, hilfe, tu ?? (() => { }), _maengel);
            k.Alignment = HorizontalAlignment.Left;
            k.CustomMinimumSize = new Vector2(400, 0);
            foreach (string form in new[] { "normal", "disabled" }) k.AddThemeStyleboxOverride(form, Form(new Color(0, 0, 0, 0), new Color(0, 0, 0, 0), 8, 1));
            k.Flat = true;
            k.Disabled = tu == null;
            k.AddThemeColorOverride("font_disabled_color", Schrift);
            return k;
        }
    }

    private static string Umbruch(string text, string einzug = "")
    {
        string zeile = "", alles = einzug;
        foreach (string wort in text.Split(' '))
        {
            if (zeile.Length + wort.Length > 44) { alles += zeile + "\n          "; zeile = ""; }
            zeile += (zeile.Length > 0 ? " " : "") + wort;
        }
        return alles + zeile;
    }

    /// <summary>Was in der Liste steht. Für den Selbsttest.</summary>
    public string Ladungsliste => string.Join("\n", _maengel.GetChildren().OfType<Button>().Select(k => k.Text));

    /// <param name="hoeher">So viel höher als sonst, damit die Bauleiste frei bleibt.</param>
    private void Verankere(Control c, Control.LayoutPreset wo, int abstand, int hoeher = 0)
    {
        _wurzel.AddChild(c);
        c.SetAnchorsAndOffsetsPreset(wo, Control.LayoutPresetMode.Minsize, abstand);
        c.OffsetTop -= hoeher;
        c.OffsetBottom -= hoeher;
        c.GrowHorizontal = wo is Control.LayoutPreset.CenterTop or Control.LayoutPreset.CenterBottom ? Control.GrowDirection.Both : wo is Control.LayoutPreset.BottomRight or Control.LayoutPreset.TopRight ? Control.GrowDirection.Begin : Control.GrowDirection.End;
        c.GrowVertical = wo is Control.LayoutPreset.BottomLeft or Control.LayoutPreset.BottomRight or Control.LayoutPreset.CenterBottom ? Control.GrowDirection.Begin : Control.GrowDirection.End;
    }

    private PanelContainer Kasten(Control.LayoutPreset wo, string text, int groesse)
    {
        var k = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        var gitter = new GridContainer { Columns = 2, MouseFilter = Control.MouseFilterEnum.Ignore };
        gitter.AddThemeConstantOverride("h_separation", 24);
        gitter.AddThemeConstantOverride("v_separation", 3);
        foreach (string zeile in text.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            int trenn = zeile.IndexOf("  ", StringComparison.Ordinal);
            string links = trenn > 0 ? zeile[..trenn] : zeile.Split(": ")[0], rechts = trenn > 0 ? zeile[trenn..].Trim() : zeile.Split(": ")[^1];
            foreach (var (t, farbe) in new[] { (links, Leise), (rechts, Schrift) })
            {
                var l = new Label { Text = t };
                l.AddThemeFontSizeOverride("font_size", groesse);
                l.AddThemeColorOverride("font_color", farbe);
                gitter.AddChild(l);
            }
        }
        k.AddChild(gitter);
        Verankere(k, wo, 16, Leistenhoehe);
        return k;
    }

    private static StyleBoxFlat Form(Color flaeche, Color rand, int seite, int oben, int unten = 1) => new()
    {
        BgColor = flaeche, BorderColor = rand, BorderWidthLeft = 1, BorderWidthRight = 1, BorderWidthTop = 1, BorderWidthBottom = unten,
        CornerRadiusBottomLeft = 4, CornerRadiusBottomRight = 4, CornerRadiusTopLeft = 4, CornerRadiusTopRight = 4,
        ContentMarginLeft = seite, ContentMarginRight = seite, ContentMarginTop = oben, ContentMarginBottom = oben,
    };

    private static Theme Gestalt()
    {
        var t = new Theme { DefaultFontSize = 18 };
        t.SetStylebox("panel", "PanelContainer", Form(Flaeche, Rand, 16, 10));
        t.SetStylebox("panel", "TooltipPanel", Form(Flaeche, Rand, 10, 6));
        t.SetFontSize("font_size", "TooltipLabel", 15);
        t.SetColor("font_color", "Label", Schrift);
        var knopf = new Color(0.14f, 0.175f, 0.205f);
        foreach (string art in new[] { "Button", "OptionButton", "LineEdit" })
        {
            t.SetStylebox("normal", art, Form(knopf, Rand, 12, 5));
            t.SetStylebox("hover", art, Form(knopf.Lightened(0.08f), Rand.Lightened(0.2f), 12, 5));
            // Gedrückt ist nicht nur eine andere Farbe, sondern hat auch einen Strich unten
            t.SetStylebox("pressed", art, Form(knopf.Lightened(0.14f), Akzent, 12, 5, 4));
            t.SetStylebox("hover_pressed", art, Form(knopf.Lightened(0.18f), Akzent, 12, 5, 4));
            t.SetStylebox("focus", art, Form(Colors.Transparent, Akzent, 12, 5));
            foreach (string farbe in new[] { "font_color", "font_hover_color", "font_pressed_color", "font_hover_pressed_color", "font_focus_color" }) t.SetColor(farbe, art, Schrift);
        }
        t.SetStylebox("focus", "CheckButton", Form(Colors.Transparent, Akzent, 4, 2));
        return t;
    }
}
