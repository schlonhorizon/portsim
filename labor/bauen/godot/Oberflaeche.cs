using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Portsim.Labor.Bauen;

namespace Portsim.Labor.Bild;

/// <summary>Leisten, Auskunft und der Text am Zeiger. Hier steht nichts, was das Bauen entscheidet: Die Knöpfe rufen nur die Werkzeuge.</summary>
public partial class Oberflaeche : CanvasLayer
{
    private Haupt _haupt = null!;
    private Werkzeug Werkzeug => _haupt.Werkzeug;

    /// <summary>Einen Zeiger ins Bild malen. Für Bilder aus dem Skript, dort gibt es keine Maus.</summary>
    public bool Zeiger { get; set; }

    private readonly Dictionary<Werkzeugart, Button> _werkzeuge = new();
    private readonly Dictionary<Strassenform, Button> _formen = new();
    private readonly Dictionary<Strassentyp, Button> _typen = new();
    private readonly Dictionary<Werkzeugart, Button> _parkformen = new();
    private readonly Dictionary<Parkzweck, Button> _zwecke = new();
    private Control _parken = null!, _hilfen = null!, _masseEbene = null!;
    private readonly Dictionary<Hilfe, Button> _hilfeKnoepfe = new();
    private Label _parallel = null!;
    // Hinweise: je Bauwerk, dem etwas fehlt, ein kleines Symbol. Der Satz dazu erscheint beim Draufzeigen und in der Auswahl
    private readonly List<(int Id, P Ort, List<string> Saetze)> _hinweise = new();
    private readonly List<Button> _symbole = new();
    private readonly List<List<int>> _gruppen = new();
    private Control _symbolEbene = null!;
    private PanelContainer _symbolRahmen = null!;
    private Label _symbolText = null!;
    private Button _hinweisKnopf = null!;
    private Zustand? _hinweiseFuer;
    private int _hinweisNr = -1;
    /// <summary>Für Aufnahmen: Der Satz dieses Symbols steht da, als zeigte die Maus darauf. -1 für keinen.</summary>
    public int HinweisZeigen = -1;
    private readonly List<(PanelContainer Rahmen, Label Text)> _masse = new();
    private Control _wurzel = null!, _strasse = null!, _kai = null!, _auskunft = null!, _hilfe = null!, _zeigerbild = null!;
    private VBoxContainer _auskunftInhalt = null!;
    private Label _anleitung = null!, _amZeiger = null!, _meldung = null!;
    private PanelContainer _amZeigerRahmen = null!, _meldungRahmen = null!;
    private Button _zurueck = null!, _vor = null!;
    private double _meldungBis;
    private int _stand = -1;
    private Zustand? _gezeigt;

    private static readonly Color Hell = new(0.93f, 0.94f, 0.95f), Rot = new(1f, 0.56f, 0.50f), Gelb = new(1f, 0.86f, 0.40f);

    private static StyleBoxFlat Kasten(Color farbe, int rand = 10) => new()
    {
        BgColor = farbe, CornerRadiusTopLeft = 6, CornerRadiusTopRight = 6, CornerRadiusBottomLeft = 6, CornerRadiusBottomRight = 6,
        ContentMarginLeft = rand, ContentMarginRight = rand, ContentMarginTop = rand * 0.6f, ContentMarginBottom = rand * 0.6f,
    };

    private static readonly Color Dunkel = new(0.07f, 0.09f, 0.11f, 0.86f);

    private static PanelContainer Feld(Control inhalt, Color? farbe = null)
    {
        var feld = new PanelContainer();
        feld.AddThemeStyleboxOverride("panel", Kasten(farbe ?? Dunkel));
        feld.AddChild(inhalt);
        return feld;
    }

    private static Label Text(string text, int groesse = 15, Color? farbe = null)
    {
        var label = new Label { Text = text };
        label.AddThemeFontSizeOverride("font_size", groesse);
        label.AddThemeColorOverride("font_color", farbe ?? Hell);
        return label;
    }

    private static Button Knopf(string text, Action druck, string hinweis = "")
    {
        var knopf = new Button { Text = text, FocusMode = Control.FocusModeEnum.None, TooltipText = hinweis };
        knopf.AddThemeFontSizeOverride("font_size", 15);
        knopf.AddThemeStyleboxOverride("normal", Kasten(new Color(0.16f, 0.19f, 0.22f, 0.95f), 12));
        knopf.AddThemeStyleboxOverride("hover", Kasten(new Color(0.24f, 0.29f, 0.34f, 0.98f), 12));
        knopf.AddThemeStyleboxOverride("pressed", Kasten(new Color(0.16f, 0.42f, 0.66f, 1f), 12));
        // Ein Schalter, der an ist, bleibt auch unter der Maus blau: Sonst sieht man nach dem Klick nicht, dass er wirkt
        knopf.AddThemeStyleboxOverride("hover_pressed", Kasten(new Color(0.22f, 0.50f, 0.76f, 1f), 12));
        knopf.AddThemeStyleboxOverride("disabled", Kasten(new Color(0.12f, 0.13f, 0.15f, 0.7f), 12));
        knopf.Pressed += druck;
        return knopf;
    }

    private static Button Klein(string text, Action druck, string hinweis)
    {
        var knopf = Knopf(text, druck, hinweis);
        knopf.AddThemeFontSizeOverride("font_size", 13);
        foreach (string zustand in new[] { "normal", "hover", "pressed" })
            knopf.AddThemeStyleboxOverride(zustand, Kasten(zustand == "hover" ? new Color(0.24f, 0.29f, 0.34f, 0.98f) : new Color(0.16f, 0.19f, 0.22f, 0.95f), 8));
        return knopf;
    }

    // ------------------------------------------------------------------ Hinweise

    /// <summary>Die Stelle eines Bauwerks, an der sein Symbol sitzt.</summary>
    private static P Anker(Zustand z, IWerk werk)
    {
        static P Mitte(IReadOnlyList<P> punkte)
        {
            long x = 0, y = 0;
            foreach (var p in punkte) { x += p.X; y += p.Y; }
            return new P((int)(x / Math.Max(1, punkte.Count)), (int)(y / Math.Max(1, punkte.Count)));
        }
        switch (werk)
        {
            case Stueck s: return s.Form.Bei((int)(((long)s.T0 + s.T1) / 2));
            case Kai k:
                int i = Math.Max(0, (k.Punkte.Length - 1) / 2);
                return Mitte([k.Punkte[i], k.Punkte[Math.Min(i + 1, k.Punkte.Length - 1)]]);
            case Terminal t: return Mitte(t.Punkte);
            case Rechteck r: return r.Mitte;
            case Stellflaeche f: return Inhalt.Teile(f).Umriss is { Length: > 0 } umriss ? Mitte(umriss) : Mitte(f.Punkte);
            case Kran kran when z.Kais.TryGetValue(kran.Kai, out var kai): return Inhalt.Kranmitte(Inhalt.Abschnitte(kai)[kran.Abschnitt], kran.Stelle);
            default: return default;
        }
    }

    private void SammleHinweise(Zustand z)
    {
        _hinweiseFuer = z;
        _hinweise.Clear();
        foreach (var w in z.Alle())
        {
            if (w is Knoten) continue;
            var saetze = Regeln.Maengel(_haupt.Karte, z, w.Id);
            if (saetze.Count > 0) _hinweise.Add((w.Id, Anker(z, w), saetze));
        }
        _hinweisKnopf.Visible = _hinweise.Count > 0;
        _hinweisKnopf.Text = _hinweise.Count == 1 ? "1 Hinweis" : $"{_hinweise.Count} Hinweise";
        if (_hinweisNr >= _hinweise.Count) _hinweisNr = -1;
    }

    /// <summary>Springt zum nächsten Bauwerk, dem etwas fehlt, und wählt es. Der Satz steht dann rechts in der Auskunft.</summary>
    public void NaechsterHinweis()
    {
        if (_hinweise.Count == 0) return;
        _hinweisNr = (_hinweisNr + 1) % _hinweise.Count;
        var h = _hinweise[_hinweisNr];
        _haupt.Kamera.Schaue(Lage.V(h.Ort, Lage.Kai));
        if (_haupt.Kamera.Abstand > 320) _haupt.Kamera.Naehere(240);
        Werkzeug.Waehle(Werkzeugart.Auswahl);
        Werkzeug.Waehle(h.Id);
    }

    private static readonly StyleBoxFlat Symbolkasten = new()
    {
        BgColor = new Color(1f, 0.80f, 0.20f, 0.97f), BorderColor = new Color(0.20f, 0.14f, 0.02f, 0.9f),
        BorderWidthLeft = 2, BorderWidthRight = 2, BorderWidthTop = 2, BorderWidthBottom = 2,
        CornerRadiusTopLeft = 13, CornerRadiusTopRight = 13, CornerRadiusBottomLeft = 13, CornerRadiusBottomRight = 13,
        ContentMarginLeft = 7, ContentMarginRight = 7, ContentMarginTop = 0, ContentMarginBottom = 0,
    };

    /// <summary>
    /// Ein Symbol je Bauwerk, dem etwas fehlt. Symbole, die im Bild zusammenrücken, werden eines mit Zahl: So überdecken sie sich nie.
    /// Solange der Spieler etwas zieht, sind sie weg: Dann steht nur da, was zu diesem Zug gehört.
    /// </summary>
    private void ZeigeSymbole()
    {
        const float Nah = 36;
        _gruppen.Clear();
        var orte = new List<Vector2>();
        var bild = new Rect2(Vector2.Zero, GetViewport().GetVisibleRect().Size).Grow(-8);
        if (!Werkzeug.Zieht)
            for (int i = 0; i < _hinweise.Count; i++)
            {
                Vector3 welt = Lage.V(_hinweise[i].Ort, Mathf.Max(0, _haupt.Grund.Hoehe(_hinweise[i].Ort)) + 1.5f);
                if (_haupt.Kamera.IsPositionBehind(welt)) continue;
                Vector2 ort = _haupt.Kamera.UnprojectPosition(welt);
                if (!bild.HasPoint(ort)) continue;
                int gruppe = orte.FindIndex(o => o.DistanceTo(ort) < Nah);
                if (gruppe < 0) { orte.Add(ort); _gruppen.Add([i]); }
                else _gruppen[gruppe].Add(i);
            }
        var gezeigt = GetViewport().GuiGetHoveredControl();
        int zeige = HinweisZeigen;
        for (int g = 0; g < Math.Max(_gruppen.Count, _symbole.Count); g++)
        {
            if (g >= _symbole.Count)
            {
                int nr = g;
                var knopf = new Button { FocusMode = Control.FocusModeEnum.None, CustomMinimumSize = new Vector2(26, 26) };
                knopf.AddThemeFontSizeOverride("font_size", 16);
                foreach (string farbe in new[] { "font_color", "font_hover_color", "font_pressed_color" }) knopf.AddThemeColorOverride(farbe, new Color(0.16f, 0.11f, 0.02f));
                foreach (string zustand in new[] { "normal", "hover", "pressed" }) knopf.AddThemeStyleboxOverride(zustand, Symbolkasten);
                knopf.Pressed += () =>
                {
                    if (nr >= _gruppen.Count) return;
                    Werkzeug.Waehle(Werkzeugart.Auswahl);
                    Werkzeug.Waehle(_hinweise[_gruppen[nr][0]].Id);
                };
                _symbolEbene.AddChild(knopf);
                _symbole.Add(knopf);
            }
            var symbol = _symbole[g];
            symbol.Visible = g < _gruppen.Count;
            if (g >= _gruppen.Count) continue;
            string text = _gruppen[g].Count == 1 ? "!" : _gruppen[g].Count.ToString();
            if (symbol.Text != text) { symbol.Text = text; symbol.ResetSize(); }
            symbol.Position = (orte[g] - symbol.Size / 2).Round();
            if (ReferenceEquals(gezeigt, symbol)) zeige = g;
        }
        _symbolRahmen.Visible = zeige >= 0 && zeige < _gruppen.Count;
        if (!_symbolRahmen.Visible) return;
        // Der Satz erscheint beim Draufzeigen: wem etwas fehlt, und was
        var z = _haupt.Bau.Jetzt;
        var zeilen = new List<string>();
        foreach (int i in _gruppen[zeige].Take(3))
            zeilen.Add(z.Name(_hinweise[i].Id) + ": " + string.Join(" ", _hinweise[i].Saetze));
        if (_gruppen[zeige].Count > 3) zeilen.Add($"und {_gruppen[zeige].Count - 3} weitere. Näher heran zeigt sie einzeln.");
        string satz = string.Join("\n", zeilen);
        if (_symbolText.Text != satz) { _symbolText.Text = satz; _symbolRahmen.ResetSize(); }
        Vector2 groesse = GetViewport().GetVisibleRect().Size, platz = orte[zeige] + new Vector2(20, -10);
        if (platz.X + _symbolRahmen.Size.X > groesse.X - 10) platz.X = orte[zeige].X - _symbolRahmen.Size.X - 20;
        platz.Y = Mathf.Clamp(platz.Y, 60, Mathf.Max(60, groesse.Y - 130 - _symbolRahmen.Size.Y));
        _symbolRahmen.Position = platz;
    }

    private static void Klein(Button knopf, bool an)
    {
        knopf.AddThemeStyleboxOverride("normal", Kasten(an ? new Color(0.16f, 0.42f, 0.66f, 1f) : new Color(0.16f, 0.19f, 0.22f, 0.95f), 8));
        // Auch unter der Maus bleibt blau, was an ist: Sonst sieht man nach dem Klick nicht, dass der Schalter wirkt
        knopf.AddThemeStyleboxOverride("hover", Kasten(an ? new Color(0.22f, 0.50f, 0.76f, 1f) : new Color(0.24f, 0.29f, 0.34f, 0.98f), 8));
    }

    private static readonly Color[] Massfarbe = [Hell, new(0.55f, 1f, 0.65f), new(1f, 0.80f, 0.35f), new(0.70f, 0.88f, 1f)];
    private static readonly Color[] Massgrund = [new(0.07f, 0.09f, 0.11f, 0.88f), new(0.05f, 0.22f, 0.10f, 0.92f), new(0.26f, 0.17f, 0.03f, 0.92f), new(0.06f, 0.13f, 0.22f, 0.88f)];

    /// <summary>Schreibt die Zahlen des Werkzeugs an ihre Stellen am Boden. Zwei Zahlen liegen nie übereinander.</summary>
    private void ZeigeMasse()
    {
        var masse = Werkzeug.Masse;
        var belegt = new List<Rect2>();
        for (int i = 0; i < Math.Max(masse.Count, _masse.Count); i++)
        {
            if (i >= _masse.Count)
            {
                var text = Text("", 15);
                var rahmen = Feld(text);
                rahmen.MouseFilter = Control.MouseFilterEnum.Ignore;
                text.MouseFilter = Control.MouseFilterEnum.Ignore;
                _masseEbene.AddChild(rahmen);
                _masse.Add((rahmen, text));
            }
            var (feld, label) = _masse[i];
            if (i >= masse.Count || _haupt.Kamera.IsPositionBehind(masse[i].Ort)) { feld.Visible = false; continue; }
            var m = masse[i];
            if (label.Text != m.Text) { label.Text = m.Text; feld.ResetSize(); }
            label.AddThemeColorOverride("font_color", Massfarbe[m.Art]);
            feld.AddThemeStyleboxOverride("panel", Kasten(Massgrund[m.Art], 7));
            feld.Visible = true;
            Vector2 g = feld.Size, ort = _haupt.Kamera.UnprojectPosition(m.Ort) - g / 2;
            var platz = new Rect2(ort, g);
            for (int versuch = 0; versuch < 6 && belegt.Any(b => b.Intersects(platz)); versuch++) platz.Position += new Vector2(0, g.Y + 3);
            belegt.Add(platz);
            feld.Position = platz.Position;
        }
    }

    private static void Markiere(Button knopf, bool an)
    {
        knopf.AddThemeStyleboxOverride("normal", Kasten(an ? new Color(0.16f, 0.42f, 0.66f, 1f) : new Color(0.16f, 0.19f, 0.22f, 0.95f), 12));
        knopf.AddThemeStyleboxOverride("hover", Kasten(an ? new Color(0.22f, 0.50f, 0.76f, 1f) : new Color(0.24f, 0.29f, 0.34f, 0.98f), 12));
    }

    public void Baue(Haupt haupt)
    {
        _haupt = haupt;
        AddChild(_wurzel = new Control { MouseFilter = Control.MouseFilterEnum.Ignore });
        _wurzel.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        // Oben links: was das Werkzeug als Nächstes erwartet
        _anleitung = Text("", 16);
        var oben = Feld(_anleitung);
        oben.Position = new Vector2(14, 14);
        _wurzel.AddChild(oben);

        // Oben rechts: Rückgängig und Ansicht
        var rechts = new HBoxContainer();
        rechts.AddThemeConstantOverride("separation", 6);
        rechts.AddChild(_hinweisKnopf = Knopf("0 Hinweise", NaechsterHinweis, "Springt von einem Hinweis zum nächsten und wählt das Bauwerk"));
        _hinweisKnopf.AddThemeColorOverride("font_color", Gelb);
        _hinweisKnopf.AddThemeColorOverride("font_hover_color", Gelb);
        rechts.AddChild(_zurueck = Knopf("Rückgängig", () => _haupt.Bau.Gib(Befehl.Zurueck()), "Strg+Z"));
        rechts.AddChild(_vor = Knopf("Wiederholen", () => _haupt.Bau.Gib(Befehl.Vor()), "Strg+Y"));
        rechts.AddChild(Knopf("Raster", () => _haupt.Grund.Raster = !_haupt.Grund.Raster, "G"));
        rechts.AddChild(Knopf("Tageszeit", Tageszeit, "L"));
        rechts.AddChild(Knopf("Container", () => _haupt.Werke.SchalteContainer(), "B: Beispielcontainer in den Lagern zeigen"));
        rechts.AddChild(Knopf("Von oben", () => _haupt.Kamera.Draufsicht(), "T"));
        rechts.AddChild(Knopf("Fehler merken", FehlerMerken, "F9: hebt Bild, Bauzustand und die letzten Befehle auf, mit einem Satz von dir"));
        rechts.AddChild(Knopf("Hilfe", () => _hilfe.Visible = !_hilfe.Visible, "F1"));
        var rechtsFeld = Feld(rechts);
        _wurzel.AddChild(rechtsFeld);
        rechtsFeld.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopRight, Control.LayoutPresetMode.Minsize, 14);
        rechtsFeld.GrowHorizontal = Control.GrowDirection.Begin;

        // Unten: die Werkzeuge
        var unten = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.End };
        unten.AddThemeConstantOverride("separation", 6);
        unten.MouseFilter = Control.MouseFilterEnum.Ignore;
        _wurzel.AddChild(unten);
        unten.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.BottomWide, Control.LayoutPresetMode.Minsize, 14);
        unten.GrowVertical = Control.GrowDirection.Begin;

        // Die Hilfen beim Ziehen, jede einzeln zu schalten. Umschalt setzt alle aus, solange die Taste gedrückt ist
        var hilfen = new HBoxContainer();
        hilfen.AddThemeConstantOverride("separation", 4);
        hilfen.AddChild(Text("Hilfen", 13));
        foreach (var (hilfe, name, hinweis) in new[]
                 {
                     (Hilfe.Winkel, "Winkel", "Einrasten auf 90, 45 und 15 Grad"), (Hilfe.Linien, "Linien", "Verlängerung und Senkrechte vorhandener Straßen"),
                     (Hilfe.Kanten, "Kanten", "Kai- und Lagerkanten"), (Hilfe.Flucht, "Flucht", "Gleiche Flucht mit nahen Endpunkten"),
                     (Hilfe.Raster, "Punkte", "Rasterpunkte alle 10 m entlang der Linie"), (Hilfe.Parallel, "Parallel", "Linie in festem Abstand neben einer geraden Straße"),
                 })
            hilfen.AddChild(_hilfeKnoepfe[hilfe] = Klein(name, () => Werkzeug.Schalte(hilfe), hinweis + " · Umschalt halten setzt alle Hilfen aus"));
        hilfen.AddChild(Klein("−", () => Werkzeug.SetzeParallel(Werkzeug.ParallelAbstand - 5_000), "Abstand der Parallele kleiner"));
        hilfen.AddChild(_parallel = Text("40 m", 13));
        hilfen.AddChild(Klein("+", () => Werkzeug.SetzeParallel(Werkzeug.ParallelAbstand + 5_000), "Abstand der Parallele größer"));
        _hilfen = Mittig(Feld(hilfen));
        unten.AddChild(_hilfen);

        var strasse = new HBoxContainer();
        strasse.AddThemeConstantOverride("separation", 6);
        strasse.AddChild(Text("Form"));
        foreach (var (form, name) in new[] { (Strassenform.Gerade, "Gerade"), (Strassenform.Bogen, "Bogen"), (Strassenform.Kurve, "Freie Kurve") })
            strasse.AddChild(_formen[form] = Knopf(name, () => Werkzeug.Setze(form), "C wechselt die Form"));
        strasse.AddChild(Text("    Art"));
        foreach (var (typ, name) in new[] { (Strassentyp.Einbahn, "Einbahn"), (Strassentyp.ZweiSpuren, "Zwei Spuren"), (Strassentyp.VierSpuren, "Vier Spuren") })
            strasse.AddChild(_typen[typ] = Knopf(name, () => Werkzeug.Setze(typ), "Tab wechselt die Art"));
        _strasse = Mittig(Feld(strasse));
        unten.AddChild(_strasse);

        var kai = new HBoxContainer();
        kai.AddThemeConstantOverride("separation", 6);
        kai.AddChild(Knopf("Landseite wechseln", () => Werkzeug.Taste(Key.Tab), "Tab"));
        kai.AddChild(Knopf("Mauer bauen", () => Werkzeug.Fertig(), "Eingabe oder Klick auf den letzten Punkt"));
        _kai = Mittig(Feld(kai));
        unten.AddChild(_kai);

        var parken = new HBoxContainer();
        parken.AddThemeConstantOverride("separation", 6);
        parken.AddChild(Text("Art"));
        foreach (var (art, name, hinweis) in new[]
                 {
                     (Werkzeugart.Parkstreifen, "Parkstreifen", "Stellplätze an einer Straße entlangziehen"), (Werkzeugart.Abstellflaeche, "Abstellfläche", "Freie Fläche mit beliebigen Ecken"),
                     (Werkzeugart.Parkplatz, "Großer Parkplatz", "Rechteck mit Umfahrt und eigenen Einfahrten"), (Werkzeugart.Einfahrt, "Einfahrt", "Einfahrt an den Rand eines großen Parkplatzes setzen oder wegnehmen"),
                 })
            parken.AddChild(_parkformen[art] = Knopf(name, () => Werkzeug.Waehle(art), hinweis + " · C wechselt die Art"));
        parken.AddChild(Text("    Für"));
        foreach (var (zweck, name) in new[] { (Parkzweck.Zugmaschinen, "Zugmaschinen"), (Parkzweck.Lkw, "Wartende Lkw"), (Parkzweck.Autos, "Autos") })
            parken.AddChild(_zwecke[zweck] = Knopf(name, () => Werkzeug.Setze(zweck), "Tab wechselt den Zweck"));
        _parken = Mittig(Feld(parken));
        unten.AddChild(_parken);

        var leiste = new HBoxContainer();
        leiste.AddThemeConstantOverride("separation", 6);
        foreach (var (art, name) in new[]
                 {
                     (Werkzeugart.Auswahl, "1  Auswahl"), (Werkzeugart.Strasse, "2  Straße"), (Werkzeugart.Kai, "3  Kaimauer"), (Werkzeugart.Terminal, "4  Terminal"),
                     (Werkzeugart.Lager, "5  Containerlager"), (Werkzeugart.Halde, "6  Halde"), (Werkzeugart.Parkplatz, "7  Parken"),
                     (Werkzeugart.Mobilkran, "8  Mobilkran"), (Werkzeugart.Greiferkran, "9  Greiferkran"), (Werkzeugart.Verschieben, "V  Verschieben"), (Werkzeugart.Abreissen, "X  Abreißen"),
                 })
            leiste.AddChild(_werkzeuge[art] = Knopf(name, () => Werkzeug.Waehle(art == Werkzeugart.Parkplatz ? Werkzeug.Parkform : art)));
        unten.AddChild(Mittig(Feld(leiste)));

        // Rechts: Auskunft zum gewählten Bauwerk
        _auskunftInhalt = new VBoxContainer { CustomMinimumSize = new Vector2(300, 0) };
        _auskunftInhalt.AddThemeConstantOverride("separation", 6);
        _auskunft = Feld(_auskunftInhalt);
        _wurzel.AddChild(_auskunft);
        _auskunft.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopRight, Control.LayoutPresetMode.Minsize, 14);
        _auskunft.GrowHorizontal = Control.GrowDirection.Begin;
        _auskunft.OffsetTop = 78;

        // Meldung oben in der Mitte
        _meldung = Text("", 17);
        _meldung.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _meldung.CustomMinimumSize = new Vector2(560, 0);
        _meldung.HorizontalAlignment = HorizontalAlignment.Center;
        _meldungRahmen = Feld(_meldung);
        _meldungRahmen.Visible = false;
        _meldungRahmen.MouseFilter = Control.MouseFilterEnum.Ignore;
        _wurzel.AddChild(_meldungRahmen);
        _meldungRahmen.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.CenterTop, Control.LayoutPresetMode.Minsize, 14);
        _meldungRahmen.GrowHorizontal = Control.GrowDirection.Both;
        _meldungRahmen.OffsetTop = 78;

        // Symbole an den Bauwerken, denen etwas fehlt
        _symbolEbene = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        _wurzel.AddChild(_symbolEbene);
        _symbolText = Text("", 15, Gelb);
        _symbolText.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _symbolText.CustomMinimumSize = new Vector2(340, 0);
        _symbolText.MouseFilter = Control.MouseFilterEnum.Ignore;
        _symbolRahmen = Feld(_symbolText);
        _symbolRahmen.MouseFilter = Control.MouseFilterEnum.Ignore;
        _symbolRahmen.Visible = false;

        // Zahlen am Boden: Winkel, Längen, Halbmesser
        _masseEbene = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        _wurzel.AddChild(_masseEbene);

        // Text am Zeiger
        _amZeiger = Text("", 15);
        _amZeiger.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _amZeiger.CustomMinimumSize = new Vector2(330, 0);
        _amZeigerRahmen = Feld(_amZeiger);
        _amZeigerRahmen.MouseFilter = Control.MouseFilterEnum.Ignore;
        _amZeiger.MouseFilter = Control.MouseFilterEnum.Ignore;
        _wurzel.AddChild(_amZeigerRahmen);

        Vector2[] pfeil = [new(0, 0), new(0, 21), new(5, 16.5f), new(9, 25), new(12.5f, 23.5f), new(8.5f, 15), new(15, 15)];
        _zeigerbild = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        _zeigerbild.AddChild(new Polygon2D { Polygon = pfeil, Color = Colors.White });
        _zeigerbild.AddChild(new Line2D { Points = [.. pfeil, pfeil[0]], Width = 1.4f, DefaultColor = Colors.Black });
        _wurzel.AddChild(_symbolRahmen);
        _wurzel.AddChild(_zeigerbild);
        BaueFehlermerker();

        BaueHilfe();
    }

    private static Control Mittig(Control inhalt)
    {
        var zeile = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center, MouseFilter = Control.MouseFilterEnum.Ignore };
        zeile.AddChild(inhalt);
        return zeile;
    }

    private void BaueHilfe()
    {
        var text = Text(
            "Kamera\n" +
            "  W A S D oder Pfeile: schieben     Q E: drehen     R F: neigen     Mausrad: nah und fern\n" +
            "  Rechte Maustaste ziehen: drehen und neigen     Mittlere Maustaste ziehen: schieben     T: von oben\n" +
            (OS.GetName() == "macOS" ? "  Trackpad: kneifen oder mit zwei Fingern wischen zoomt     Wahltaste und wischen: schieben     Befehl Z: rückgängig\n\n" : "\n") +
            "Bauen\n" +
            "  Linksklick setzt, Rechtsklick oder Esc nimmt einen Klick zurück. Erst wenn keiner mehr da ist, legt er das Werkzeug weg.\n" +
            "  Was blau erscheint, steht nach dem Klick genau so da. Gelb heißt: wird gebaut, aber es fehlt noch etwas.\n" +
            "  Rot heißt: geht nicht, der Grund steht am Zeiger.\n" +
            "  Ein gelber Ring zeigt, wo das Neue anschließt. Ein leerer Ring ist ein offenes Ende.\n" +
            "  Straße: C wechselt Gerade, Bogen (Anfang, Richtungspunkt, Ende), Freie Kurve (jeder Klick baut weiter). Tab wechselt die Art.\n" +
            "  Winkel, Länge und Halbmesser stehen am Boden. Grün ist genau 90 Grad, gelb ein krummer Winkel.\n" +
            "  Die Leiste „Hilfen“ schaltet jede Hilfe einzeln. Umschalt halten setzt alle aus. P ist die Pipette.\n" +
            "  Ein gelbes Symbol heißt: Dem Bauwerk fehlt etwas. Draufzeigen nennt es, „Hinweise“ oben springt von einem zum nächsten.\n" +
            "  Kaimauer: Ecken klicken, Klick auf den letzten Punkt oder Eingabe baut. Tab wechselt die Landseite.\n" +
            "  Terminal: Ecken klicken, Klick auf die erste Ecke oder Eingabe baut.\n" +
            "  Lager, Halde: zwei Klicks für die Vorderkante in beliebigem Winkel, ein Klick für die Tiefe.\n" +
            "  Parkplatz: C wechselt Parkstreifen, Abstellfläche, Großer Parkplatz, Einfahrt. Tab wechselt, wer dort steht.\n" +
            "  Parkstreifen: Klick an einer Straße, Klick am Ende. Abstellfläche: Ecken klicken wie beim Terminal.\n" +
            "  Eine gerade Straße lässt sich der Länge nach durch die Gasse eines Containerlagers ziehen, am Zeiger steht dann „durch die Gasse“.\n" +
            "  An den Einfahrten großer Parkplätze rasten Straßen ein.\n" +
            "  Krane: Der Kreis ist der ganze Platz zum Drehen. Grün ist frei, gelb heißt: Ein anderer Kran steht darin.\n" +
            "  Verschieben: Klick nimmt auf, Klick setzt ab. Ein Straßenende rastet dabei ein wie beim Ziehen. Komma und Punkt drehen eine Fläche.\n" +
            "  Ein Lager an der hinteren oder rechten Kante gefasst wird größer oder kleiner, was steht, bleibt stehen.\n" +
            "  Abreißen: Rot ist genau das, was nach dem Klick fehlt. Entf reißt das gewählte ab.\n" +
            "  Eine Kreuzung geht mit allen Straßenstücken, die an ihr enden.\n\n" +
            "Sonst\n" +
            "  Strg+Z zurück, Strg+Y wiederholen     G Raster     L Tageszeit     B Beispielcontainer     F11 Vollbild     F1 diese Hilfe\n" +
            "  F9 Fehler merken: hebt Bild, Bauzustand und die letzten Befehle auf, mit einem Satz von dir", 15);
        _hilfe = Feld(text, new Color(0.05f, 0.07f, 0.09f, 0.94f));
        _hilfe.Visible = false;
        _wurzel.AddChild(_hilfe);
        _hilfe.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.Center, Control.LayoutPresetMode.Minsize);
        _hilfe.GrowHorizontal = Control.GrowDirection.Both;
        _hilfe.GrowVertical = Control.GrowDirection.Both;
    }

    private void Tageszeit() => _haupt.Stunde = _haupt.Stunde switch { < 9 => 14.5, < 16 => 19.6, < 21 => 22.5, _ => 7.2 };

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is not InputEventKey { Pressed: true, Echo: false, CtrlPressed: false } taste) return;
        switch (taste.Keycode)
        {
            case Key.G: _haupt.Grund.Raster = !_haupt.Grund.Raster; break;
            case Key.L: Tageszeit(); break;
            case Key.B: _haupt.Werke.SchalteContainer(); break;
            case Key.T: _haupt.Kamera.Draufsicht(); break;
            case Key.F1: _hilfe.Visible = !_hilfe.Visible; break;
            case Key.F9: FehlerMerken(); break;
            case Key.F11: _haupt.Vollbild = !_haupt.Vollbild; break;
        }
    }

    /// <summary>Alles ausblenden, für Bilder, die nur die Karte zeigen.</summary>
    public bool Sichtbar { get => _wurzel.Visible; set => _wurzel.Visible = value; }
    /// <summary>Was oben gerade als Meldung steht, sonst leer.</summary>
    public string Meldungstext => _meldungRahmen.Visible ? _meldung.Text.Replace('\u00a0', ' ') : "";

    public void Melde(string text, bool rot)
    {
        // Zahl und Einheit bleiben in einer Zeile
        _meldung.Text = System.Text.RegularExpressions.Regex.Replace(text, @"(\d) (m|ha|Spuren)\b", "$1\u00a0$2");
        _meldung.AddThemeColorOverride("font_color", rot ? Rot : Hell);
        _meldungRahmen.Visible = text.Length > 0;
        _meldungRahmen.Size = Vector2.Zero;
        // Was nicht geht, bleibt länger stehen als die Bestätigung nach einem Bau
        _meldungBis = Time.GetTicksMsec() / 1000.0 + (rot ? 6 : 2.5);
    }

    public void Ausgefuehrt(Plan plan)
    {
        var art = plan.Befehl.Art;
        if (!plan.Geht)
        {
            if (art is BefehlArt.Rueckgaengig or BefehlArt.Wiederholen) Melde(plan.Grund, true);
            return;
        }
        // Nur die erste Zeile: Was dem Bauwerk fehlt, steht als Symbol an ihm
        string dazu = plan.Hinweis.Length > 0 ? ": " + plan.Hinweis.Split('\n')[0] : "";
        Melde(art switch
        {
            BefehlArt.Rueckgaengig => "Zurückgenommen",
            BefehlArt.Wiederholen => "Wiederholt",
            BefehlArt.Abreissen => plan.Davor.Name(plan.Befehl.Wert) + " abgerissen" + (plan.Hinweis.Length > 0 ? ", " + plan.Hinweis : ""),
            BefehlArt.StrasseBauen => "Straße gebaut" + dazu,
            BefehlArt.StrasseTyp => "Jetzt " + plan.Hinweis,
            BefehlArt.KaiBauen => "Kaimauer gebaut" + dazu,
            BefehlArt.TerminalBauen => "Terminalfläche gebaut" + dazu,
            BefehlArt.ZweckSetzen => plan.Danach!.Name(plan.Befehl.Wert) + " ist jetzt für " + Stellflaeche.Name((Parkzweck)plan.Befehl.Zahlen[0]) + dazu,
            BefehlArt.EinfahrtSetzen => "Einfahrt gesetzt" + dazu,
            BefehlArt.EinfahrtEntfernen => "Einfahrt weggenommen" + dazu,
            BefehlArt.RechteckBauen or BefehlArt.KranSetzen or BefehlArt.StreifenBauen or BefehlArt.AbstellflaecheBauen => (plan.Neu.Count > 0 ? plan.Danach!.Name(plan.Neu[0]) : "Bauwerk") + " gebaut" + dazu,
            BefehlArt.StueckBiegen => "Straße gebogen" + dazu,
            BefehlArt.RechteckLegen => plan.Danach!.Name(plan.Befehl.Wert) + " jetzt" + dazu,
            BefehlArt.KranVersetzen => plan.Danach!.Name(plan.Befehl.Wert) + " versetzt" + dazu,
            _ => "Verschoben" + dazu,
        }, false);
    }

    /// <summary>Für Aufnahmen: Der gezeichnete Zeiger steht an dieser Stelle der Oberfläche, etwa auf einem Knopf.</summary>
    public Vector2? ZeigerFest;

    public override void _Process(double delta)
    {
        if (_haupt == null) return;
        var bau = _haupt.Bau;
        Werkzeug.Abgelenkt = GetViewport().GuiGetHoveredControl() != null;
        _anleitung.Text = Werkzeug.Anleitung.Length > 0 ? Werkzeug.Anleitung : "Wähl unten ein Werkzeug. F1 zeigt die Bedienung.";
        ((Control)_anleitung.GetParent()).ResetSize();
        if (_meldungRahmen.Visible && Time.GetTicksMsec() / 1000.0 > _meldungBis) _meldungRahmen.Visible = false;

        if (_stand != Werkzeug.Stand || !ReferenceEquals(_gezeigt, bau.Jetzt))
        {
            _stand = Werkzeug.Stand;
            _gezeigt = bau.Jetzt;
            foreach (var (art, knopf) in _werkzeuge) Markiere(knopf, art == Werkzeug.Art || (art == Werkzeugart.Parkplatz && Werkzeug.Parken(Werkzeug.Art)));
            foreach (var (art, knopf) in _parkformen) Markiere(knopf, art == Werkzeug.Art);
            foreach (var (zweck, knopf) in _zwecke) Markiere(knopf, zweck == Werkzeug.Zweck);
            _parken.Visible = Werkzeug.Parken(Werkzeug.Art);
            foreach (var (form, knopf) in _formen) Markiere(knopf, form == Werkzeug.Form);
            foreach (var (typ, knopf) in _typen) Markiere(knopf, typ == Werkzeug.Typ);
            _strasse.Visible = Werkzeug.Art == Werkzeugart.Strasse;
            _hilfen.Visible = Werkzeug.Art is Werkzeugart.Strasse or Werkzeugart.Lager or Werkzeugart.Halde or Werkzeugart.Parkplatz;
            foreach (var (hilfe, knopf) in _hilfeKnoepfe) Klein(knopf, Werkzeug.Hilfen.HasFlag(hilfe));
            _parallel.Text = $"{Werkzeug.ParallelAbstand / 1000} m";
            _kai.Visible = Werkzeug.Art == Werkzeugart.Kai;
            _zurueck.Disabled = bau.Rueckgaengig == 0;
            _vor.Disabled = bau.Wiederholbar == 0;
            ZeigeAuskunft();
        }

        if (!ReferenceEquals(_hinweiseFuer, bau.Jetzt)) SammleHinweise(bau.Jetzt);
        ZeigeSymbole();
        ZeigeMasse();
        // Der Text steht neben dem Zeiger und bleibt im Bild
        Vector2 groesse = GetViewport().GetVisibleRect().Size;
        Vector2 maus = ZeigerFest ?? (Zeiger ? _haupt.Kamera.UnprojectPosition(Werkzeug.Zeigerort) : GetViewport().GetMousePosition());
        _zeigerbild.Visible = Zeiger && Werkzeug.ZeigerAufKarte;
        _zeigerbild.Position = maus;
        bool text = Werkzeug.Zeigertext.Length > 0 && Werkzeug.ZeigerAufKarte && !Werkzeug.Abgelenkt;
        _amZeigerRahmen.Visible = text;
        if (text)
        {
            if (_amZeiger.Text != Werkzeug.Zeigertext)
            {
                _amZeiger.Text = Werkzeug.Zeigertext;
                _amZeiger.CustomMinimumSize = new Vector2(Mathf.Min(360, 30 + Werkzeug.Zeigertext.Split('\n').Max(z => z.Length) * 8.2f), 0);
                _amZeigerRahmen.ResetSize();
            }
            _amZeiger.AddThemeColorOverride("font_color", Werkzeug.ZeigertextRot ? Rot : Werkzeug.ZeigertextGelb ? Gelb : Hell);
            Vector2 g = _amZeigerRahmen.Size, ort = maus + new Vector2(22, 26);
            if (ort.X + g.X > groesse.X - 10) ort.X = maus.X - g.X - 16;
            if (ort.Y + g.Y > groesse.Y - 120) ort.Y = maus.Y - g.Y - 14;
            // Immer ganz im Bild und nie über der Werkzeugleiste
            ort.X = Mathf.Clamp(ort.X, 10, Mathf.Max(10, groesse.X - g.X - 10));
            ort.Y = Mathf.Clamp(ort.Y, 60, Mathf.Max(60, groesse.Y - 120 - g.Y));
            _amZeigerRahmen.Position = ort;
        }
    }

    private void ZeigeAuskunft()
    {
        foreach (var kind in _auskunftInhalt.GetChildren()) { _auskunftInhalt.RemoveChild(kind); kind.QueueFree(); }
        int id = Werkzeug.Gewaehlt;
        var z = _haupt.Bau.Jetzt;
        var werk = z.Finde(id);
        _auskunft.Visible = werk != null;
        if (werk == null) return;
        _auskunftInhalt.AddChild(Text(z.Name(id), 19));
        foreach (string zeile in Regeln.Auskunft(_haupt.Karte, z, id)) _auskunftInhalt.AddChild(Text(zeile));
        foreach (string mangel in Regeln.Maengel(_haupt.Karte, z, id))
        {
            var label = Text("!  " + mangel, 15, Gelb);
            label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            label.CustomMinimumSize = new Vector2(300, 0);
            _auskunftInhalt.AddChild(label);
        }
        if (werk is Stueck s)
        {
            var zeile = new HBoxContainer();
            zeile.AddThemeConstantOverride("separation", 6);
            foreach (var (typ, name) in new[] { (Strassentyp.Einbahn, "Einbahn"), (Strassentyp.ZweiSpuren, "Zwei Spuren"), (Strassentyp.VierSpuren, "Vier Spuren") })
            {
                var knopf = Knopf(name, () => Werkzeug.AendereTyp(id, typ), "Diese Straße umbauen");
                Markiere(knopf, s.Typ == typ);
                // Schon beim Zeigen auf den Knopf ist zu sehen, wie die Straße danach aussieht
                knopf.MouseEntered += () => Werkzeug.TypVorschau = typ;
                knopf.MouseExited += () => { if (Werkzeug.TypVorschau == typ) Werkzeug.TypVorschau = null; };
                zeile.AddChild(knopf);
            }
            _auskunftInhalt.AddChild(zeile);
        }
        if (werk is Stellflaeche || werk is Rechteck { Art: Rechteckart.Parkplatz })
        {
            // Wer hier steht, lässt sich nachträglich ändern
            var jetzt = werk is Stellflaeche f ? f.Zweck : ((Rechteck)werk).Zweck;
            var zeile = new HBoxContainer();
            zeile.AddThemeConstantOverride("separation", 6);
            foreach (var (zweck, name) in new[] { (Parkzweck.Zugmaschinen, "Zugmaschinen"), (Parkzweck.Lkw, "Wartende Lkw"), (Parkzweck.Autos, "Autos") })
            {
                var knopf = Knopf(name, () => Werkzeug.AendereZweck(id, zweck), "Diesen Platz umwidmen");
                Markiere(knopf, jetzt == zweck);
                zeile.AddChild(knopf);
            }
            _auskunftInhalt.AddChild(zeile);
        }
        var unten = new HBoxContainer();
        unten.AddThemeConstantOverride("separation", 6);
        if (werk is Rechteck { Art: Rechteckart.Parkplatz }) unten.AddChild(Knopf("Einfahrt setzen", () => Werkzeug.Waehle(Werkzeugart.Einfahrt), "Dann auf den Rand zeigen"));
        unten.AddChild(Knopf("Abreißen", () => Werkzeug.ReisseAb(id), "Entf"));
        _auskunftInhalt.AddChild(unten);
        _auskunft.Size = Vector2.Zero;
    }
}
