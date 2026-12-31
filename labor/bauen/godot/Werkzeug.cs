using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Portsim.Labor.Bauen;

namespace Portsim.Labor.Bild;

public enum Werkzeugart { Auswahl, Strasse, Kai, Terminal, Lager, Halde, Parkplatz, Mobilkran, Greiferkran, Verschieben, Abreissen, Parkstreifen, Abstellflaeche, Einfahrt }

public enum Strassenform { Gerade, Bogen, Kurve }

/// <summary>
/// Die Bauwerkzeuge. Jedes Werkzeug macht aus Zeiger und Klicks einen Befehl. Der Befehl wird bei jeder Bewegung mit <see cref="Bau.Plane"/>
/// durchgerechnet, und was dabei herauskommt, ist die Vorschau. Der Klick gibt denselben Befehl an <see cref="Bau.Gib"/>.
/// Deshalb kann die Vorschau nichts anderes zeigen als das, was danach dasteht.
/// </summary>
public partial class Werkzeug : Node3D
{
    private readonly Haupt _haupt;
    private Bau Bau => _haupt.Bau;
    private Karte Karte => _haupt.Karte;

    public Werkzeugart Art { get; private set; } = Werkzeugart.Auswahl;
    public Strassentyp Typ { get; private set; } = Strassentyp.ZweiSpuren;
    public Strassenform Form { get; private set; } = Strassenform.Gerade;
    /// <summary>Wer auf dem nächsten Parkplatz steht.</summary>
    public Parkzweck Zweck { get; private set; } = Parkzweck.Zugmaschinen;
    /// <summary>Die Art von Parkplatz, die zuletzt gewählt war: Parkstreifen, Abstellfläche, großer Parkplatz oder Einfahrt.</summary>
    public Werkzeugart Parkform { get; private set; } = Werkzeugart.Parkstreifen;
    public static bool Parken(Werkzeugart art) => art is Werkzeugart.Parkstreifen or Werkzeugart.Abstellflaeche or Werkzeugart.Parkplatz or Werkzeugart.Einfahrt;
    /// <summary>Ohne Einrasten bauen. Auch solange Umschalt gedrückt ist.</summary>
    public bool Frei { get; set; }
    /// <summary>Das angeklickte Bauwerk oder 0.</summary>
    public int Gewaehlt { get; private set; }

    /// <summary>Die Art, auf deren Knopf in der Tafel die Maus gerade steht. Die gewählte Straße zeigt dann, wie sie danach aussieht.</summary>
    public Strassentyp? TypVorschau { get => _typVorschau; set { if (_typVorschau != value) { _typVorschau = value; _typVorschauFuer = Gewaehlt; _schmutzig = true; } } }
    private Strassentyp? _typVorschau;
    // Die Vorschau gilt nur für die Straße, die gewählt war, als die Maus auf den Knopf kam
    private int _typVorschauFuer;
    /// <summary>Was das Werkzeug als Nächstes erwartet.</summary>
    public string Anleitung { get; private set; } = "";
    /// <summary>Der Text am Zeiger: was entsteht, oder warum es nicht geht.</summary>
    public string Zeigertext { get; private set; } = "";
    public bool ZeigertextRot { get; private set; }
    /// <summary>Es wird gebaut, aber dem Bauwerk fehlt etwas für den Betrieb.</summary>
    public bool ZeigertextGelb { get; private set; }
    /// <summary>Wo der Zeiger auf der Karte steht.</summary>
    public Vector3 Zeigerort { get; private set; }
    public bool ZeigerAufKarte { get; private set; }
    /// <summary>Die Maus gehört gerade der Oberfläche. Dann zeigt das Werkzeug nichts.</summary>
    /// <summary>Die Maus steht auf einem Knopf oder Feld der Oberfläche. Kommt sie von dort zurück auf die Karte, wird die Vorschau sofort neu gerechnet.</summary>
    public bool Abgelenkt { get => _abgelenkt; set { if (_abgelenkt != value) { _abgelenkt = value; _schmutzig = true; } } }
    private bool _abgelenkt;
    /// <summary>Zählt hoch, wenn sich Werkzeug, Auswahl oder Einstellungen ändern.</summary>
    public int Stand { get; private set; }

    // Zeiger
    private Vector2 _maus;
    private bool _skript, _schmutzig = true, _umschalt, _nachKlick;
    private P _klickRoh;
    private P _roh, _ziel;
    private P? _fang;
    /// <summary>Höchstens zwei: eine für die Richtung, eine quer dazu für die Länge.</summary>
    private readonly List<(P Von, P Nach)> _hilfslinien = new();
    private bool _flucht;

    // Zustand des Werkzeugs
    private readonly List<P> _punkte = new();
    private Vector2? _tangente, _bezug;
    private bool _gewendet;
    private int _traegt;
    private P _griff;
    private int _drehung;
    /// <summary>Beim Aufnehmen einer Fläche: Ist sie an einer hinteren Kante gefasst, wird sie dort größer oder kleiner gezogen.</summary>
    private bool _ziehtLaenge, _ziehtTiefe;
    /// <summary>Der Parkstreifen folgt dieser gezogenen Straße ab dieser Stelle ihrer Linie. 0 heißt: frei gezogen.</summary>
    private (int Kurve, int T) _streifen, _streifenZeig;
    private Befehl? _befehl;
    private Plan? _plan;
    private (P Ort, double Bis)? _stoerung;
    private double _ruhe, _zeit;
    private bool _bodenGezeigt;
    private Vector2 _gedrueckt;
    private Vector2? _rechtsGedrueckt;

    // Zeichnung
    private readonly Dictionary<string, MeshInstance3D> _bilder = new();
    private readonly Dictionary<string, Netz> _netze = new();
    private static readonly (string Name, Color Farbe, float Lage, bool Durch)[] Stile =
    [
        ("neu", new Color(0.35f, 0.78f, 1f, 0.26f), 6, false),
        ("hinweis", new Color(1f, 0.80f, 0.15f, 0.30f), 6, false),
        ("fuellung", new Color(0.95f, 0.85f, 0.55f, 0.18f), 5, false),
        ("becken", new Color(0.15f, 0.45f, 0.85f, 0.20f), 5, false),
        ("wahl", new Color(1f, 1f, 1f, 0.92f), 8, false),
        ("zeigen", new Color(1f, 1f, 1f, 0.14f), 6, false),
        ("weg", new Color(1f, 0.16f, 0.10f, 0.50f), 7, false),
        // Für Boden, der verschwindet: liegt unter allem, was darauf steht und bleibt
        ("wegunten", new Color(1f, 0.16f, 0.10f, 0.50f), 1.5f, false),
        ("schlecht", new Color(1f, 0.20f, 0.12f, 0.50f), 7, false),
        ("schuld", new Color(1f, 0.55f, 0.05f, 0.50f), 7, false),
        ("linie", new Color(1f, 1f, 1f, 0.75f), 8, false),
        ("punkt", new Color(1f, 1f, 1f, 0.95f), 9, true),
        ("fang", new Color(1f, 0.92f, 0.30f, 1f), 9, true),
        // Wendekreis eines Krans: grün, solange nichts darin steht, sonst gelb. Die Reichweite ist die dünne Linie
        ("frei", new Color(0.30f, 0.95f, 0.40f, 0.95f), 8, false),
        ("eng", new Color(1f, 0.84f, 0.12f, 0.95f), 8, false),
        ("reich", new Color(0.78f, 0.90f, 1f, 0.85f), 8.5f, true),
        ("stoerung", new Color(1f, 0.15f, 0.08f, 1f), 9, true),
        // Hilfslinien: kräftig nur die, an der der Zeiger gerade einrastet, die übrigen blass
        ("blass", new Color(1f, 1f, 1f, 0.30f), 8.2f, true),
        ("stark", new Color(0.45f, 0.95f, 1f, 0.95f), 8.6f, true),
        ("raster", new Color(1f, 1f, 1f, 0.55f), 8.4f, true),
        // Winkel am Boden: weiß auf einer glatten Stufe, grün bei genau 90 Grad, gelb bei allem dazwischen
        ("mass", new Color(1f, 1f, 1f, 0.90f), 8.7f, true),
        ("recht", new Color(0.40f, 1f, 0.55f, 1f), 8.8f, true),
        ("krumm", new Color(1f, 0.72f, 0.18f, 1f), 8.8f, true),
    ];

    public Werkzeug(Haupt haupt)
    {
        _haupt = haupt;
        var shader = GD.Load<Shader>("res://shader/vorschau.gdshader");
        var durch = GD.Load<Shader>("res://shader/marke.gdshader");
        foreach (var (name, farbe, lage, d) in Stile)
        {
            var material = new ShaderMaterial { Shader = d ? durch : shader };
            material.SetShaderParameter("farbe", farbe);
            material.SetShaderParameter("lage", lage);
            var bild = new MeshInstance3D { MaterialOverride = material, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            AddChild(bild);
            _bilder[name] = bild;
        }
        Waehle(Werkzeugart.Auswahl);
    }

    // ------------------------------------------------------------------ Von außen

    public void Waehle(Werkzeugart art)
    {
        Art = art;
        if (Parken(art)) Parkform = art;
        Brich();
        if (art != Werkzeugart.Auswahl) Gewaehlt = 0;
        Stand++;
    }

    public void Setze(Strassentyp typ) { Typ = typ; _schmutzig = true; Stand++; }
    public void Setze(Parkzweck zweck) { Zweck = zweck; _schmutzig = true; Stand++; }
    public void Setze(Strassenform form) { Form = form; if (_punkte.Count > 1) _punkte.RemoveRange(1, _punkte.Count - 1); _schmutzig = true; Stand++; }

    /// <summary>Einstellungen aus dem Skript.</summary>
    public void Option(string name, string wert)
    {
        switch (name)
        {
            case "typ": Setze(wert switch { "einbahn" => Strassentyp.Einbahn, "vier" => Strassentyp.VierSpuren, _ => Strassentyp.ZweiSpuren }); break;
            case "form": Setze(wert switch { "bogen" => Strassenform.Bogen, "kurve" => Strassenform.Kurve, _ => Strassenform.Gerade }); break;
            case "winkel": Schalte(Hilfe.Winkel, wert == "an"); break;
            case "linien": Schalte(Hilfe.Linien, wert == "an"); break;
            case "kanten": Schalte(Hilfe.Kanten, wert == "an"); break;
            case "flucht": Schalte(Hilfe.Flucht, wert == "an"); break;
            case "punkte": Schalte(Hilfe.Raster, wert == "an"); break;
            case "parallel":
                Schalte(Hilfe.Parallel, wert != "aus");
                if (wert != "aus" && wert != "an") SetzeParallel((int)(double.Parse(wert, System.Globalization.CultureInfo.InvariantCulture) * 1000));
                break;
            case "frei": Frei = wert == "an"; break;
            case "zweck": Setze(wert switch { "lkw" => Parkzweck.Lkw, "autos" => Parkzweck.Autos, _ => Parkzweck.Zugmaschinen }); break;
            case "seite": _gewendet = wert == "wenden" ? !_gewendet : wert == "andere"; break;
            case "container": if (_haupt.Werke.Container != (wert == "an")) _haupt.Werke.SchalteContainer(); break;
            default: throw new ArgumentException("unbekannte Einstellung");
        }
        _schmutzig = true;
        Stand++;
    }

    /// <summary>Der Zeiger steht an dieser Stelle der Karte. So bedient das Skript die Werkzeuge.</summary>
    public void Zeige(Vector3 welt)
    {
        _skript = true;
        Zeigerort = welt;
        ZeigerAufKarte = true;
        _roh = Lage.Mm(welt);
        _schmutzig = true;
        _ruhe = 0;
    }

    /// <summary>Ab jetzt gilt wieder die echte Maus. Für Skripte, die Mausereignisse durch denselben Weg schicken wie ein Spieler.</summary>
    public void Echt() => _skript = false;
    /// <summary>Die Vorschau im nächsten Bild neu rechnen, etwa weil eine Taste gedrückt oder losgelassen wurde.</summary>
    public void Schmutzig() { _schmutzig = true; Stand++; }

    /// <summary>Für Aufnahmen mit echten Ereignissen: Nur Mausbewegungen an diese Stelle zählen, die Maus des Rechners nicht.</summary>
    public Vector2? NurMaus;

    /// <summary>Der Zeiger ist nicht über der Karte. Für Bilder ohne Vorschau.</summary>
    public void ZeigerWeg()
    {
        _skript = true;
        ZeigerAufKarte = false;
        _schmutzig = true;
    }

    public void Waehle(int id)
    {
        Gewaehlt = Bau.Jetzt.Finde(id) == null ? 0 : id;
        _schmutzig = true;
        Stand++;
    }

    /// <summary>Nach jedem Befehl, auch nach Rückgängig: Was das Werkzeug gerade hält, kann es nicht mehr geben.</summary>
    public void Ausgefuehrt(Plan plan)
    {
        if (plan.Geht)
        {
            if (Bau.Jetzt.Finde(Gewaehlt) == null) Gewaehlt = 0;
            if (_traegt != 0 && Bau.Jetzt.Finde(_traegt) == null) _traegt = 0;
            _stoerung = null;
        }
        _bodenGezeigt = false;
        _schmutzig = true;
        Stand++;
    }

    /// <summary>Rechtsklick oder Esc: einen Schritt zurück, beim letzten Schritt zum Auswählen.</summary>
    public void Zurueck()
    {
        if (_traegt != 0) _traegt = 0;
        else if (_punkte.Count > 0)
        {
            // Ein Rechtsklick nimmt genau einen Klick zurück. Erst wenn keiner mehr da ist, legt der nächste das Werkzeug weg
            _punkte.RemoveAt(_punkte.Count - 1);
            if (_punkte.Count == 0) _tangente = _bezug = null;
        }
        else if (Gewaehlt != 0) Gewaehlt = 0;
        else if (Art != Werkzeugart.Auswahl) Art = Werkzeugart.Auswahl;
        _stoerung = null;
        _schmutzig = true;
        Stand++;
    }

    private void Brich()
    {
        _punkte.Clear();
        _streifen = _streifenZeig = default;
        _tangente = _bezug = null;
        _gewendet = false;
        _traegt = 0;
        _drehung = 0;
        _stoerung = null;
        _schmutzig = true;
    }

    public void Taste(Key taste)
    {
        switch (taste)
        {
            case Key.Escape: Zurueck(); break;
            case Key.Enter or Key.KpEnter: Fertig(); break;
            case Key.Delete when Gewaehlt != 0: ReisseAb(Gewaehlt); break;
            case Key.Tab:
                if (Art == Werkzeugart.Kai) { _gewendet = !_gewendet; _schmutzig = true; }
                else if (Parken(Art)) Setze(Zweck switch { Parkzweck.Zugmaschinen => Parkzweck.Lkw, Parkzweck.Lkw => Parkzweck.Autos, _ => Parkzweck.Zugmaschinen });
                else if (Art == Werkzeugart.Strasse) Setze(Typ switch { Strassentyp.Einbahn => Strassentyp.ZweiSpuren, Strassentyp.ZweiSpuren => Strassentyp.VierSpuren, _ => Strassentyp.Einbahn });
                break;
            case Key.C when Parken(Art):
                Waehle(Art switch { Werkzeugart.Parkstreifen => Werkzeugart.Abstellflaeche, Werkzeugart.Abstellflaeche => Werkzeugart.Parkplatz, Werkzeugart.Parkplatz => Werkzeugart.Einfahrt, _ => Werkzeugart.Parkstreifen });
                break;
            case Key.C when Art == Werkzeugart.Strasse:
                Setze(Form switch { Strassenform.Gerade => Strassenform.Bogen, Strassenform.Bogen => Strassenform.Kurve, _ => Strassenform.Gerade });
                break;
            case Key.Comma: _drehung -= Input.IsKeyPressed(Key.Shift) ? 1 : 15; _schmutzig = true; break;
            case Key.Period: _drehung += Input.IsKeyPressed(Key.Shift) ? 1 : 15; _schmutzig = true; break;
            case Key.Key1: Waehle(Werkzeugart.Auswahl); break;
            case Key.Key2: Waehle(Werkzeugart.Strasse); break;
            case Key.Key3: Waehle(Werkzeugart.Kai); break;
            case Key.Key4: Waehle(Werkzeugart.Terminal); break;
            case Key.Key5: Waehle(Werkzeugart.Lager); break;
            case Key.Key6: Waehle(Werkzeugart.Halde); break;
            case Key.Key7: Waehle(Parkform); break;
            case Key.Key8: Waehle(Werkzeugart.Mobilkran); break;
            case Key.Key9: Waehle(Werkzeugart.Greiferkran); break;
            case Key.V: Waehle(Werkzeugart.Verschieben); break;
            case Key.P: Pipette(); break;
            case Key.X: Waehle(Werkzeugart.Abreissen); break;
        }
        Stand++;
    }

    public void ReisseAb(int id)
    {
        var plan = Bau.Gib(Befehl.Abreissen(id));
        if (!plan.Geht) Stoere(plan);
    }

    public void AendereZweck(int id, Parkzweck zweck)
    {
        var plan = Bau.Gib(Befehl.Zweck(id, zweck));
        if (!plan.Geht) Stoere(plan);
    }

    public void AendereTyp(int id, Strassentyp typ)
    {
        var plan = Bau.Gib(Befehl.Typ(id, typ));
        if (!plan.Geht) Stoere(plan);
    }

    // ------------------------------------------------------------------ Eingaben

    public override void _UnhandledInput(InputEvent e)
    {
        if (_skript) return;
        switch (e)
        {
            case InputEventMouseMotion bewegung:
                if (NurMaus is { } nur && bewegung.Position.DistanceTo(nur) > 2) break;
                _maus = bewegung.Position;
                _ruhe = 0;
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Left } links:
                _maus = links.Position;
                Finde();
                if (links.Pressed) { _gedrueckt = links.Position; Klicke(); }
                // Ziehen geht auch: drücken, ziehen, loslassen
                else if (_traegt != 0 && links.Position.DistanceTo(_gedrueckt) > 8) Klicke();
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Right } rechts:
                // Rechts ziehen dreht die Kamera. Nur ein Klick ohne Ziehen geht einen Schritt zurück.
                if (rechts.Pressed) _rechtsGedrueckt = rechts.Position;
                else if (_rechtsGedrueckt is { } start && start.DistanceTo(rechts.Position) < 6) Zurueck();
                break;
            case InputEventKey { Pressed: true, Echo: false } taste:
                bool strg = taste.CtrlPressed || taste.MetaPressed; // am Mac die Befehlstaste
                if (strg && taste.Keycode == Key.Z) Bau.Gib(taste.ShiftPressed ? Befehl.Vor() : Befehl.Zurueck());
                else if (strg && taste.Keycode == Key.Y) Bau.Gib(Befehl.Vor());
                else if (!strg) Taste(taste.Keycode);
                break;
        }
    }

    /// <summary>Wo der Mauszeiger auf Land oder Wasser trifft.</summary>
    private void Finde()
    {
        if (_skript) return;
        var kamera = _haupt.Kamera;
        Vector3 von = kamera.ProjectRayOrigin(_maus), richtung = kamera.ProjectRayNormal(_maus);
        float t = 0, schritt = 1;
        bool gefunden = false;
        for (int i = 0; i < 3000 && t < 9000; i++)
        {
            float weiter = t + schritt;
            var q = von + richtung * weiter;
            if (q.Y <= _haupt.Grund.Oberflaeche(q.X, q.Z))
            {
                float a = t, b = weiter;
                for (int k = 0; k < 14; k++)
                {
                    float m = (a + b) / 2;
                    var p = von + richtung * m;
                    if (p.Y <= _haupt.Grund.Oberflaeche(p.X, p.Z)) b = m; else a = m;
                }
                t = b;
                gefunden = true;
                break;
            }
            t = weiter;
            schritt = Mathf.Max(1, t * 0.012f);
        }
        var ort = von + richtung * t;
        var mm = Lage.Mm(ort);
        if (ZeigerAufKarte != gefunden || mm != _roh) _schmutzig = true;
        ZeigerAufKarte = gefunden;
        if (!gefunden) return;
        Zeigerort = ort;
        _roh = mm;
    }

    public override void _Process(double delta)
    {
        _zeit += delta;
        _ruhe += delta;
        // Umschalt gedrückt oder losgelassen: Die Vorschau springt sofort um, auch wenn die Maus stillsteht
        bool umschalt = !_skript && Input.IsKeyPressed(Key.Shift);
        if (umschalt != _umschalt) { _umschalt = umschalt; _schmutzig = true; Stand++; }
        Finde();
        if (_stoerung is { } s && _zeit > s.Bis) { _stoerung = null; _schmutzig = true; }
        if (_schmutzig) Erneuere();
        // Ruht der Zeiger kurz, zeigt die Vorschau auch den Boden so, wie er nach dem Bau wäre
        if (!_bodenGezeigt && _ruhe > 0.12 && _plan is { Geht: true } plan && Bodenbereich(plan) is { IstLeer: false } bereich)
        {
            _haupt.Grund.Vorschau(plan.Danach!.Boden(Karte), bereich);
            _haupt.Werke.Vorschau(plan, bereich, plan.Befehl.Art == BefehlArt.Abreissen);
            _bodenGezeigt = true;
        }
    }

    private Rahmen Bodenbereich(Plan plan)
    {
        if (plan.Befehl.Art is not (BefehlArt.KaiBauen or BefehlArt.TerminalBauen or BefehlArt.Verschieben or BefehlArt.Abreissen)) return Rahmen.Leer;
        var bereich = Rahmen.Leer;
        foreach (int id in plan.Neu.Concat(plan.Geaendert)) if (plan.Danach!.Finde(id) is Kai or Terminal) bereich = bereich.Mit(plan.Danach.Boden(Karte).Einfluss(id));
        foreach (int id in plan.Weg.Concat(plan.Geaendert)) if (plan.Davor.Finde(id) is Kai or Terminal) bereich = bereich.Mit(plan.Davor.Boden(Karte).Einfluss(id));
        return bereich;
    }

    // ------------------------------------------------------------------ Einrasten

    private bool OhneRaster => Frei || (!_skript && Input.IsKeyPressed(Key.Shift));

    /// <summary>Wie viele Meter ein Bildpunkt am Blickpunkt der Kamera breit ist.</summary>
    private float JePixel => 2 * _haupt.Kamera.Abstand * Mathf.Tan(Mathf.DegToRad(_haupt.Kamera.Fov / 2)) / Mathf.Max(1, GetViewport().GetVisibleRect().Size.Y);

    /// <summary>
    /// Fangabstand in Millimetern: so viele Bildpunkte um den Zeiger, aber nie mehr als die Grenze in Metern.
    /// Weit herausgezoomt wird das Fangen deshalb nicht grober (R21, Abschnitt 5, und R22, W6).
    /// </summary>
    private int Fang(float pixel, int hoechstens) => (int)Mathf.Clamp(pixel * JePixel * 1000, 1_000, hoechstens);

    /// <summary>Fangabstand für Ecken, Kanten und Krane: 12 Bildpunkte, höchstens 8 m.</summary>
    private int Fangweite => Fang(12, 8_000);

    private static Vector2 D(P p) => new(p.X, p.Y);
    private static P Mm(Vector2 v) => new(Mathf.RoundToInt(v.X), Mathf.RoundToInt(v.Y));

    /// <summary>Woran der Zeiger zuletzt eingerastet war. Losgelassen wird erst beim Anderthalbfachen des Fangabstands, damit nichts flackert.</summary>
    private P? _gehalten;
    private int Abstand(P kandidat, P roh) => kandidat == _gehalten ? kandidat.Bis(roh) * 2 / 3 : kandidat.Bis(roh);

    /// <summary>
    /// Macht aus der Zeigerstelle die Stelle, die gilt. Fester Rang: Knoten, Ecke, Kante oder Straße, dann Winkel und Länge.
    /// Es gewinnt die höchste Stufe im Fangabstand, nicht der nächste Treffer. Gemessen wird immer vom echten Zeiger.
    /// Winkel und Länge wechseln nie das Ziel: Ist eine Straße getroffen, bleibt es diese Straße.
    /// </summary>
    /// <param name="grad">Wie nah am glatten Winkel die Richtung einrastet. Bei Straßen 2 Grad, sonst 3.</param>
    private P Raste(P roh, P? von, Vector2? richtung, bool strassen, bool ecken, float grad = 3)
    {
        _fang = null;
        _hilfslinien.Clear();
        _flucht = false;
        P ziel = Suche(roh, von, richtung, strassen, ecken, grad);
        _gehalten = _fang;
        return ziel;
    }

    private P Suche(P roh, P? von, Vector2? richtung, bool strassen, bool ecken, float grad)
    {
        var z = Bau.Jetzt;
        if (strassen && !Frei)
        {
            // Ein Knoten ist getroffen ab 16 Bildpunkten, nie mehr als 6 m
            Knoten? naechster = null;
            int bester = Math.Max(1_500, Fang(16, 6_000));
            foreach (var k in z.Knoten.Values)
                if (Abstand(k.Ort, roh) < bester) { bester = Abstand(k.Ort, roh); naechster = k; }
            if (naechster != null) { _fang = naechster.Ort; return naechster.Ort; }
            // Eine Einfahrt fängt die Straße auf ihrer ganzen Breite
            Tor? einfahrt = null;
            int nah = int.MaxValue;
            foreach (var r in z.Rechtecke.Values)
                foreach (var tor in Inhalt.Tore(r))
                {
                    int d = Abstand(tor.Ort, roh);
                    if (d < Math.Max(tor.Breite / 2, Fang(16, 6_000)) && d < nah) { nah = d; einfahrt = tor; }
                }
            if (einfahrt is { } e0) { _fang = e0.Ort; return e0.Ort; }
        }
        if (ecken && !OhneRaster)
        {
            int weite = Fangweite;
            P? ecke = null;
            int bester = weite;
            void Pruefe(P p) { if (Abstand(p, roh) < bester) { bester = Abstand(p, roh); ecke = p; } }
            foreach (var kai in z.Kais.Values) foreach (var p in kai.Punkte) Pruefe(p);
            foreach (var t in z.Terminals.Values) foreach (var p in t.Punkte) Pruefe(p);
            foreach (var r in z.Rechtecke.Values) foreach (var p in r.Ecken) Pruefe(p);
            if (_punkte.Count >= 3) Pruefe(_punkte[0]);
            if (ecke is { } e) { _fang = e; return e; }
            // auf einer Mauerlinie oder Terminalkante
            bester = weite / 2;
            void Kante(P a, P b)
            {
                P q = Zahl.AufStrecke(a, b, roh, out _);
                if (q.Bis(roh) < bester) { bester = q.Bis(roh); ecke = q; }
            }
            foreach (var kai in z.Kais.Values) for (int i = 0; i + 1 < kai.Punkte.Length; i++) Kante(kai.Punkte[i], kai.Punkte[i + 1]);
            foreach (var t in z.Terminals.Values) for (int i = 0; i < t.Punkte.Length; i++) Kante(t.Punkte[i], t.Punkte[(i + 1) % t.Punkte.Length]);
            if (ecke is { } k2) { _fang = k2; return k2; }
        }
        if (strassen && !Frei)
        {
            // Eine Straße ist getroffen, wenn der Zeiger auf ihrer Fahrbahn steht oder höchstens 12 Bildpunkte daneben, nie mehr als 4 m
            int neben = Fang(12, 4_000);
            Stueck? stueck = null, zweites = null;
            P auf = default;
            int bester = int.MaxValue, zweitbester = int.MaxValue;
            foreach (var s in z.Stuecke.Values)
            {
                if (!Rahmen.Um(Inhalt.Linie(s, z)).Weiter(s.Halbe + neben).Enthaelt(roh)) continue;
                P q = Inhalt.Naechster(s, z, roh, out _, out int d);
                int daneben = Math.Max(0, d - s.Halbe);
                if (daneben > neben) continue;
                // Steht der Zeiger auf einer Fahrbahn, gewinnt sie. Sonst die nähere
                int rang = daneben == 0 ? d - 1_000_000 : daneben;
                if (rang < bester) { zweitbester = bester; zweites = stueck; bester = rang; stueck = s; auf = q; }
                else if (rang < zweitbester) { zweitbester = rang; zweites = s; }
            }
            // Zwei Straßen fast gleich weit weg, der Zeiger auf keiner: Dann rastet nichts ein, bis er näher an einer ist
            if (stueck != null && zweites != null && bester >= 0 && zweitbester - bester < 1_000 && zweites.Von != stueck.Von && zweites.Nach != stueck.Nach && zweites.Von != stueck.Nach && zweites.Nach != stueck.Von)
                stueck = null;
            if (stueck != null)
            {
                // Kommt die neue Straße fast im rechten Winkel an, dann genau im rechten Winkel, aber nur auf derselben Straße und höchstens 3 m weiter
                if (!OhneRaster && von is { } start && stueck.Form.Gerade)
                {
                    P a = z.Knoten[stueck.Von].Ort, b = z.Knoten[stueck.Nach].Ort;
                    P lot = Zahl.AufStrecke(a, b, start, out int anteil);
                    if (anteil is > 0 and < 65536 && lot.Bis(auf) < 3_000) { auf = lot; _hilfslinien.Add((start, lot)); }
                }
                _fang = auf;
                return auf;
            }
        }
        if (OhneRaster) return roh;
        if (von is { } v && v != roh)
        {
            Vector2 weg = D(roh) - D(v);
            float lang = weg.Length();
            if (richtung is { } r)
            {
                // Glatte Winkel in Schritten von 15 Grad. Die Hilfe greift nur knapp, und nur, wenn das Ende dadurch höchstens 3 m wandert
                float winkel = r.AngleTo(weg), stufe = Mathf.Round(winkel / (Mathf.Pi / 12)) * (Mathf.Pi / 12), neben = Mathf.Abs(winkel - stufe);
                if (neben < Mathf.DegToRad(grad) && lang * Mathf.Sin(neben) <= 3_000)
                {
                    Vector2 gerade = r.Rotated(stufe).Normalized();
                    float l = Mathf.Max(1000, Mathf.Round(lang / 1000) * 1000);
                    // Flucht mit dem eigenen Anfang: Der Punkt rastet dort ein, wo die Linie quer zum Anfang zurückführt
                    if (_punkte.Count >= 2 && _punkte[0] != v)
                    {
                        float flucht = (D(_punkte[0]) - D(v)).Dot(gerade);
                        if (flucht > 2_000 && Mathf.Abs(flucht - lang) < Fangweite)
                        {
                            l = flucht;
                            _flucht = true;
                            _hilfslinien.Add((_punkte[0], Mm(D(v) + gerade * l)));
                        }
                    }
                    P ziel = Mm(D(v) + gerade * l);
                    // Die Hilfslinie läuft nur vom Zeiger bis zu dem Punkt, von dem sie kommt
                    _hilfslinien.Insert(0, (v, ziel));
                    return ziel;
                }
            }
            return Mm(D(v) + weg / lang * Mathf.Max(1000, Mathf.Round(lang / 1000) * 1000));
        }
        return new P((int)Math.Round(roh.X / 100.0) * 100, (int)Math.Round(roh.Y / 100.0) * 100);
    }

    /// <summary>Die Richtung der nächsten Kante in der Nähe: Straße, Kaimauer, Terminalrand oder Lager. Danach richten sich neue Flächen aus.</summary>
    private Vector2? Nachbarrichtung(P bei, int ohne = 0)
    {
        var z = Bau.Jetzt;
        int bester = 80_000;
        Vector2? richtung = null;
        void Kante(P a, P b)
        {
            if (a == b) return;
            int d = Zahl.AbstandZurStrecke(a, b, bei);
            if (d < bester) { bester = d; richtung = (D(b) - D(a)).Normalized(); }
        }
        foreach (var s in z.Stuecke.Values)
        {
            if (!Rahmen.Um(Inhalt.Linie(s, z)).Weiter(bester).Enthaelt(bei)) continue;
            Inhalt.Naechster(s, z, bei, out int t, out int d);
            if (d < bester) { bester = d; var r = s.Form.Richtung(t); richtung = new Vector2(r.X, r.Y).Normalized(); }
        }
        foreach (var kai in z.Kais.Values) for (int i = 0; i + 1 < kai.Punkte.Length; i++) Kante(kai.Punkte[i], kai.Punkte[i + 1]);
        foreach (var t in z.Terminals.Values) for (int i = 0; i < t.Punkte.Length; i++) Kante(t.Punkte[i], t.Punkte[(i + 1) % t.Punkte.Length]);
        foreach (var r in z.Rechtecke.Values.Where(r => r.Id != ohne)) { var e = r.Ecken; for (int i = 0; i < 4; i++) Kante(e[i], e[(i + 1) % 4]); }
        return richtung;
    }

    // ------------------------------------------------------------------ Aus Zeiger und Klicks wird ein Befehl

    private bool LandLinks(IReadOnlyList<P> punkte)
    {
        var boden = Bau.Jetzt.Boden(Karte);
        long links = 0, rechts = 0;
        for (int i = 0; i + 1 < punkte.Count; i++)
        {
            if (punkte[i] == punkte[i + 1]) continue;
            P mitte = punkte[i] + (punkte[i + 1] - punkte[i]).Bruch(1, 2), quer = (punkte[i + 1] - punkte[i]).Links.Auf(25_000);
            links += boden.Hoehe(mitte + quer);
            rechts += boden.Hoehe(mitte - quer);
        }
        return (links >= rechts) != _gewendet;
    }

    /// <summary>Welche Richtung eine Straße an dieser Stelle vorgibt: am Ende einer Straße deren Fortsetzung, mitten darauf ihre Richtung.</summary>
    private void Strassenanfang(P ort)
    {
        var z = Bau.Jetzt;
        _tangente = _bezug = null;
        _bezugName = "der Straße";
        // An einer Einfahrt geht es gerade hinaus
        if (Inhalt.TorBei(z, ort) is { } tor && !z.Knoten.Values.Any(k => k.Ort.Bis(ort) <= Inhalt.Torfang))
        {
            _tangente = _bezug = new Vector2(tor.Hinaus.X, tor.Hinaus.Y).Normalized();
            _bezugName = "der Einfahrt";
            return;
        }
        var knoten = z.Knoten.Values.FirstOrDefault(k => k.Ort.Bis(ort) < 1_500);
        if (knoten != null)
        {
            var an = z.AnKnoten(knoten.Id);
            if (an.Count == 0) return;
            var weg = Inhalt.Weg(an[0], knoten.Id);
            _bezug = -new Vector2(weg.X, weg.Y).Normalized();
            if (an.Count == 1) _tangente = _bezug;
            return;
        }
        foreach (var s in z.Stuecke.Values)
        {
            Inhalt.Naechster(s, z, ort, out int t, out int d);
            if (d > s.Halbe + 300) continue;
            var r = s.Form.Richtung(t);
            _bezug = new Vector2(r.X, r.Y).Normalized();
            return;
        }
    }

    private (int Kai, int Abschnitt, int Stelle)? Kranplatz(P bei)
    {
        (int, int, int)? platz = null;
        int bester = 45_000;
        foreach (var kai in Bau.Jetzt.Kais.Values)
            foreach (var a in Inhalt.Abschnitte(kai))
            {
                P q = Zahl.AufStrecke(a.Von, a.Nach, bei, out _);
                int d = q.Bis(bei);
                if (d >= bester) continue;
                bester = d;
                int stelle = q.Bis(a.Von);
                if (!OhneRaster) stelle = (int)Math.Round(stelle / 500.0) * 500;
                // Am Ende des Abschnitts bleibt der Kran ganz auf dem Abschnitt, solange der lang genug ist
                if (a.Laenge >= Kran.Breite) stelle = Math.Clamp(stelle, Kran.Breite / 2, a.Laenge - Kran.Breite / 2);
                platz = (kai.Id, a.Nr, stelle);
            }
        return platz;
    }

    /// <summary>Das nächste Straßenstück an dieser Stelle: die Stelle auf seiner Linie, der Punkt dort und auf welcher Seite der Zeiger liegt.</summary>
    /// <param name="kurve">Nur Stücke dieser gezogenen Straße, oder 0 für alle.</param>
    private (Stueck Stueck, int T, P Auf, int Seite)? Strassenrand(P bei, int kurve, int weit)
    {
        var z = Bau.Jetzt;
        (Stueck, int, P, int)? treffer = null;
        int bester = int.MaxValue;
        foreach (var s in z.Stuecke.Values)
        {
            if (kurve != 0 && s.Kurve != kurve) continue;
            if (kurve == 0 && !Rahmen.Um(Inhalt.Linie(s, z)).Weiter(s.Halbe + weit).Enthaelt(bei)) continue;
            P q = Inhalt.Naechster(s, z, bei, out int t, out int d);
            if (d >= bester || (kurve == 0 && d > s.Halbe + weit)) continue;
            bester = d;
            treffer = (s, t, q, s.Form.Richtung(t).Kreuz(bei - q) >= 0 ? 1 : -1);
        }
        return treffer;
    }

    /// <summary>Die Stelle am Rand eines großen Parkplatzes, auf die der Zeiger zeigt: Seite und Abstand von ihrer ersten Ecke.</summary>
    private (Rechteck Platz, int Seite, int Stelle)? Randstelle(P bei)
    {
        (Rechteck, int, int)? treffer = null;
        int bester = Math.Max(10_000, Fangweite * 2);
        foreach (var r in Bau.Jetzt.Rechtecke.Values)
        {
            if (r.Art != Rechteckart.Parkplatz) continue;
            var e = r.Ecken;
            for (int seite = 0; seite < 4; seite++)
            {
                P a = e[seite], b = e[(seite + 1) % 4], q = Zahl.AufStrecke(a, b, bei, out _);
                int d = q.Bis(bei);
                if (d >= bester) continue;
                bester = d;
                int stelle = q.Bis(a), tor = Inhalt.Platz(r.Zweck).Tor;
                if (!OhneRaster) stelle = (int)Math.Round(stelle / 500.0) * 500;
                // Nie über die Ecke: Die Einfahrt rückt so weit herein, wie sie breit ist
                int rand = tor / 2 + 1_000;
                if (r.Seitenlaenge(seite) >= 2 * rand) stelle = Math.Clamp(stelle, rand, r.Seitenlaenge(seite) - rand);
                treffer = (r, seite, stelle);
            }
        }
        return treffer;
    }

    /// <summary>Eine Stelle im eigenen Maß des Rechtecks: u entlang der Vorderkante, v in die Tiefe, beide ab der ersten Ecke.</summary>
    private static (int U, int V) Eigen(Rechteck r, P p)
    {
        P ab = p - r.Ort(0, 0);
        return ((int)(ab.Mal(r.Richtung) / Rechteck.Eins), (int)(ab.Mal(r.Richtung.Links) / Rechteck.Eins));
    }

    /// <summary>Wo eine Fläche gefasst ist: an der hinteren Längskante, an der hinteren Querkante oder mittendrin.</summary>
    private (bool Laenge, bool Tiefe) Kantengriff(Rechteck r, P p)
    {
        var (u, v) = Eigen(r, p);
        int rand = Math.Min(Math.Max(3_000, Fangweite), Math.Min(r.Laenge, r.Tiefe) / 3);
        return (u > r.Laenge - rand, v > r.Tiefe - rand);
    }

    private static P Gedreht(P richtung, int grad)
    {
        var r = new Vector2(richtung.X, richtung.Y).Rotated(Mathf.DegToRad(grad));
        return new P(Mathf.RoundToInt(r.X), Mathf.RoundToInt(r.Y)).Auf(Rechteck.Eins);
    }

    /// <summary>Stellt Ziel, Befehl und Anleitung für den jetzigen Stand zusammen. versuch ist die Form, die rot erscheint, wenn es nicht geht.</summary>
    private void Stelle(List<P> versuch, ref float versuchBreite, ref bool versuchZu)
    {
        var z = Bau.Jetzt;
        _befehl = null;
        _ziel = _roh;
        switch (Art)
        {
            case Werkzeugart.Auswahl:
                Anleitung = Gewaehlt == 0 ? "Klick auf ein Bauwerk zeigt, was es ist." : "Entf reißt das gewählte Bauwerk ab. Rechtsklick hebt die Auswahl auf.";
                break;

            case Werkzeugart.Strasse:
                StelleStrasse(versuch, ref versuchBreite);
                break;

            case Werkzeugart.Kai:
            {
                Vector2? richtung = _punkte.Count >= 2 ? (D(_punkte[^1]) - D(_punkte[^2])).Normalized() : null;
                _ziel = Raste(_roh, _punkte.Count > 0 ? _punkte[^1] : null, richtung, false, _punkte.Count == 0);
                if (_punkte.Count == 0) { Anleitung = "Klick setzt den Anfang der Kaimauer."; break; }
                bool schluss = _punkte.Count >= 2 && _roh.Bis(_punkte[^1]) < Fangweite;
                var punkte = schluss ? _punkte.ToList() : _punkte.Append(_ziel).ToList();
                if (schluss) { _ziel = _punkte[^1]; _fang = _ziel; _hilfslinien.Clear(); }
                Anleitung = _punkte.Count == 1
                    ? "Klick setzt das Ende des ersten Abschnitts. Tab wechselt die Landseite."
                    : "Klick setzt eine weitere Ecke. Klick auf den letzten Punkt oder Eingabe baut die Mauer. Tab wechselt die Landseite.";
                if (punkte.Count >= 2 && punkte[^1] != punkte[^2])
                {
                    _befehl = Befehl.Kai(punkte, LandLinks(punkte));
                    versuch.AddRange(punkte);
                    versuchBreite = 3;
                }
                break;
            }

            case Werkzeugart.Terminal or Werkzeugart.Abstellflaeche:
            {
                bool abstellen = Art == Werkzeugart.Abstellflaeche;
                Vector2? richtung = _punkte.Count >= 2 ? (D(_punkte[^1]) - D(_punkte[^2])).Normalized() : _punkte.Count == 1 ? Nachbarrichtung(_punkte[0]) : null;
                _ziel = Raste(_roh, _punkte.Count > 0 ? _punkte[^1] : null, richtung, false, true);
                bool schluss = _punkte.Count >= 3 && (_ziel == _punkte[0] || _roh.Bis(_punkte[^1]) < Fangweite);
                var punkte = schluss ? _punkte.ToList() : _punkte.Append(_ziel).ToList();
                if (schluss && _ziel != _punkte[0]) { _ziel = _punkte[^1]; _fang = _ziel; _hilfslinien.Clear(); }
                Anleitung = _punkte.Count switch
                {
                    0 => abstellen ? $"Abstellfläche für {Stellflaeche.Name(Zweck)}: Klick setzt die erste Ecke. Tab wechselt den Zweck." : "Klick setzt die erste Ecke der Terminalfläche.",
                    1 when abstellen => "Klick setzt die zweite Ecke. Entlang dieser ersten Kante liegen die Reihen.",
                    < 3 => "Klick setzt die nächste Ecke.",
                    _ => "Klick setzt eine weitere Ecke. Klick auf die erste Ecke oder Eingabe baut die Fläche.",
                };
                versuch.AddRange(punkte);
                versuchBreite = 0.6f;
                versuchZu = true;
                if (punkte.Count >= 3) _befehl = abstellen ? Befehl.Abstellflaeche(Zweck, punkte) : Befehl.Terminal(punkte);
                break;
            }

            case Werkzeugart.Parkstreifen:
            {
                string fuer = Stellflaeche.Name(Zweck);
                if (_punkte.Count == 0)
                {
                    // An einer Straße beginnt der Streifen an ihrem Rand und folgt ihr. Sonst liegt er frei
                    if (!Frei && Strassenrand(_roh, 0, 12_000) is { } an)
                    {
                        _ziel = an.Auf;
                        _fang = an.Auf;
                        _streifenZeig = (an.Stueck.Kurve, an.T);
                    }
                    else
                    {
                        _ziel = Raste(_roh, null, null, false, true);
                        _streifenZeig = default;
                    }
                    Anleitung = $"Parkstreifen für {fuer}: Klick an einer Straße setzt den Anfang. Tab wechselt den Zweck.";
                    break;
                }
                if (_streifen.Kurve != 0 && Strassenrand(_roh, _streifen.Kurve, 0) is { } bis)
                {
                    // Der Streifen folgt der Straße, auch durch die Kurve, auf der Seite des Zeigers
                    _ziel = bis.Auf;
                    Anleitung = "Klick setzt das Ende. Die Stellplätze liegen auf der Seite der Straße, auf der der Zeiger steht.";
                    int t0 = Math.Min(_streifen.T, bis.T), t1 = Math.Max(_streifen.T, bis.T);
                    if (t1 > t0)
                    {
                        var linie = bis.Stueck.Form.Ausschnitt(t0, t1);
                        _befehl = Befehl.Streifen(Zweck, linie, bis.Seite * (bis.Stueck.Halbe + Inhalt.Streifenluft));
                        for (int i = 0; i <= 24; i++) versuch.Add(linie.Bei(Bogen.Ganz / 24 * i) + linie.Richtung(Bogen.Ganz / 24 * i).Links.Auf(bis.Seite * (bis.Stueck.Halbe + 2_000)));
                        versuchBreite = 2;
                    }
                    break;
                }
                _ziel = Raste(_roh, _punkte[0], Nachbarrichtung(_punkte[0]), false, true);
                Anleitung = "Klick setzt das Ende. Die Stellplätze liegen links der gezogenen Linie: Für die andere Seite andersherum ziehen.";
                if (_ziel != _punkte[0])
                {
                    _befehl = Befehl.Streifen(Zweck, Bogen.Strecke(_punkte[0], _ziel), 0);
                    versuch.Add(_punkte[0]);
                    versuch.Add(_ziel);
                    versuchBreite = 2;
                }
                break;
            }

            case Werkzeugart.Einfahrt:
                Anleitung = "Einfahrt: Zeig auf den Rand eines großen Parkplatzes. Klick setzt eine Einfahrt, Klick auf eine Einfahrt nimmt sie weg.";
                if (Randstelle(_roh) is { } stelle)
                {
                    var platz = stelle.Platz;
                    int breit = Inhalt.Platz(platz.Zweck).Tor;
                    // Auf einer vorhandenen Einfahrt nimmt der Klick sie weg
                    Einfahrt? da = null;
                    foreach (var e in platz.Einfahrten) if (e.Seite == stelle.Seite && Math.Abs(e.Stelle - stelle.Stelle) <= breit / 2) da = e;
                    var gilt = da ?? new Einfahrt(stelle.Seite, stelle.Stelle);
                    _befehl = da != null ? Befehl.OhneEinfahrt(platz.Id, gilt.Seite, gilt.Stelle) : Befehl.Einfahrt(platz.Id, gilt.Seite, gilt.Stelle);
                    _ziel = Inhalt.Tor(platz, gilt, breit).Ort;
                }
                break;

            case Werkzeugart.Lager or Werkzeugart.Halde or Werkzeugart.Parkplatz:
            {
                var art = Art switch { Werkzeugart.Lager => Rechteckart.Containerlager, Werkzeugart.Halde => Rechteckart.Halde, _ => Rechteckart.Parkplatz };
                string name = art == Rechteckart.Parkplatz ? $"Großer Parkplatz für {Stellflaeche.Name(Zweck)}" : Rechteck.Name(art);
                _flaechenzahl = null;
                if (_punkte.Count == 0)
                {
                    // Ecken und Kanten fangen zuerst. Sonst rastet die Ecke am Rand einer Straße ein oder in Flucht mit einem Nachbarn
                    _ziel = Raste(_roh, null, null, false, true);
                    if (_fang == null && !OhneRaster) _ziel = Frage(new Fangfrage { Flaeche = true, Ziele = false }).Ort;
                    Anleitung = $"{name}: Klick setzt die erste Ecke der Vorderkante.";
                    break;
                }
                if (_punkte.Count == 1)
                {
                    _ziel = Raste(_roh, _punkte[0], null, false, true);
                    if (_fang == null && !OhneRaster)
                    {
                        // Die Vorderkante rastet parallel oder senkrecht zu Straße, Kai und Nachbarlager ein, ihre Länge auf ganze Stellplätze
                        var frage = new Fangfrage { Flaeche = true, Ziele = false, Von = _punkte[0], Bezuege = Bezuege(_punkte[0], false) };
                        if (art == Rechteckart.Containerlager) (frage.Schritt, frage.SchrittAb, frage.SchrittImmer) = (Inhalt.ContainerLang + 400, 2 * Inhalt.Lagerrand - 400, true);
                        if (art == Rechteckart.Parkplatz) (frage.Schritt, frage.SchrittAb, frage.SchrittImmer) = (Inhalt.Platz(Zweck).Breit, 2 * Inhalt.Platz(Zweck).Gasse, true);
                        _ziel = Frage(frage).Ort;
                    }
                    Anleitung = $"{name}: Klick setzt die zweite Ecke. Die Kante darf in jedem Winkel liegen.";
                    versuch.Add(_punkte[0]);
                    versuch.Add(_ziel);
                    versuchBreite = 0.5f;
                    if (art != Rechteckart.Halde && _ziel != _punkte[0])
                    {
                        // Wie viele Plätze an dieser Kante liegen, steht schon jetzt da. Die Tiefe dafür ist reichlich angenommen
                        int kante0 = _punkte[0].Bis(_ziel), je = Inhalt.Teile(art, kante0, 200_000, Zweck).Plaetze;
                        P neben = (_ziel - _punkte[0]).Links.Auf((int)(3_000 * Mathf.Max(1, JePixel * 8)));
                        _flaechenzahl = (_punkte[0] + (_ziel - _punkte[0]).Bruch(1, 2) + neben, $"{Inhalt.Meter(kante0)} m · {je} {(je == 1 ? "Platz" : "Plätze")} je Reihe");
                    }
                    break;
                }
                P a = _punkte[0], b = _punkte[1];
                Vector2 kante = (D(b) - D(a)).Normalized(), quer = new(-kante.Y, kante.X);
                float tiefe = (D(_roh) - D(a)).Dot(quer);
                bool links = tiefe >= 0;
                int l = a.Bis(b), t = Mathf.RoundToInt(Mathf.Abs(tiefe));
                // Die Tiefe rastet dort ein, wo die Reihen gerade hineinpassen: Dazwischen käme nur leerer Rand dazu
                if (!OhneRaster) t = art == Rechteckart.Halde || !Wirksam.HasFlag(Hilfe.Raster) ? Mathf.RoundToInt(t / 500f) * 500 : Reihentiefe(art, Zweck, l, t);
                tiefe = links ? t : -t;
                // Die gezogene Kante ist die Vorderkante: Von ihr aus liegt das Rechteck zur Seite des Zeigers
                P richtungMm = (links ? b - a : a - b).Auf(Rechteck.Eins);
                Vector2 mitte = (D(a) + D(b)) / 2 + quer * (links ? t : -t) / 2f;
                _ziel = Mm(D(_roh) - quer * ((D(_roh) - D(a)).Dot(quer) - tiefe));
                Anleitung = $"{name}: Klick setzt die Tiefe.";
                _befehl = art == Rechteckart.Parkplatz ? Befehl.Parkplatz(Zweck, Mm(mitte), richtungMm, l, t) : Befehl.Rechteck(art, Mm(mitte), richtungMm, l, t);
                versuch.AddRange([a, b, Mm(D(b) + quer * tiefe), Mm(D(a) + quer * tiefe)]);
                versuchBreite = 0.5f;
                versuchZu = true;
                var passt = Inhalt.Teile(art, l, t, Zweck);
                if (passt.Mangel.Length == 0)
                {
                    int alle = passt.Reihen * passt.Plaetze;
                    string was = art switch
                    {
                        Rechteckart.Containerlager => $"{passt.Reihen} {(passt.Reihen == 1 ? "Reihe" : "Reihen")} · {alle} {(alle == 1 ? "Platz" : "Plätze")}",
                        Rechteckart.Parkplatz => $"{passt.Reihen} {(passt.Reihen == 1 ? "Reihe" : "Reihen")} · {alle} {(alle == 1 ? "Stellplatz" : "Stellplätze")}",
                        _ => passt.Kurz,
                    };
                    _flaechenzahl = (Mm(mitte), was);
                }
                break;
            }

            case Werkzeugart.Mobilkran or Werkzeugart.Greiferkran:
            {
                var art = Art == Werkzeugart.Mobilkran ? Kranart.Mobilkran : Kranart.Greiferkran;
                Anleitung = $"{Kran.Name(art)}: Zeig auf eine Kaimauer. Klick stellt ihn an den Abschnitt.";
                if (Kranplatz(_roh) is { } platz)
                {
                    _befehl = Befehl.Kran(art, platz.Kai, platz.Abschnitt, platz.Stelle);
                    var ab = Inhalt.Abschnitte(z.Kais[platz.Kai])[platz.Abschnitt];
                    versuch.AddRange(Inhalt.Kranflaeche(ab, platz.Stelle));
                    versuchBreite = 0.4f;
                    versuchZu = true;
                }
                break;
            }

            case Werkzeugart.Verschieben:
                if (_traegt == 0)
                {
                    Anleitung = "Klick nimmt ein Bauwerk auf: ein Straßenende, eine Straße zum Biegen, eine Fläche, einen Kran.";
                    break;
                }
                switch (z.Finde(_traegt))
                {
                    case Knoten k:
                        // Ein Straßenende an einer geraden Straße rastet wie beim Ziehen ein: Winkel zur Straße am anderen Ende, Hilfslinien, Rasterpunkte
                        if (Strassenende(z, k) is { } fern)
                        {
                            _endeVon = fern.Ort;
                            // Gleich nach dem Aufnehmen liegt das Ende, wo es lag: Erst die Maus bewegt es
                            _ziel = _nachKlick ? k.Ort : Frage(new Fangfrage { Von = fern.Ort, Bezuege = fern.Bezuege, Ziele = false, OhneKnoten = k.Id }).Ort;
                        }
                        else _ziel = Raste(_roh, null, null, false, false);
                        Anleitung = z.AnKnoten(k.Id).Count >= 3 ? "Klick setzt die Kreuzung. Die Straßen daran folgen." : "Klick setzt das Straßenende. Die Straße folgt.";
                        if (_ziel != k.Ort) _befehl = Befehl.Knoten(k.Id, _ziel);
                        break;
                    case Stueck s:
                    {
                        // Die Straße soll durch die Zeigerstelle laufen: Der Leitpunkt liegt doppelt so weit von der Sehne
                        P von = z.Knoten[s.Von].Ort, nach = z.Knoten[s.Nach].Ort;
                        Vector2 mitte = (D(von) + D(nach)) / 2;
                        Anleitung = "Klick biegt die Straße durch diese Stelle. Auf der geraden Verbindung wird sie wieder gerade.";
                        _befehl = Befehl.Biegen(s.Id, Mm(mitte + (D(_roh) - mitte) * 2));
                        break;
                    }
                    case Rechteck r when _ziehtLaenge || _ziehtTiefe:
                    {
                        // Die Vorderkante und die erste Ecke bleiben liegen. Reihen kommen hinten dazu, was steht, bleibt stehen
                        var (u, v) = Eigen(r, _roh);
                        int laenge = _ziehtLaenge ? Math.Max(4_000, OhneRaster ? u : (int)Math.Round(u / 500.0) * 500) : r.Laenge;
                        int tiefe = _ziehtTiefe ? Math.Max(4_000, OhneRaster ? v : (int)Math.Round(v / 500.0) * 500) : r.Tiefe;
                        P ecke = r.Ort(0, 0), laengs = r.Richtung, quer = r.Richtung.Links;
                        P mitte = ecke + laengs.Bruch(laenge / 2, Rechteck.Eins) + quer.Bruch(tiefe / 2, Rechteck.Eins);
                        Anleitung = "Klick setzt die Kante. Die Vorderkante bleibt liegen, was steht, bleibt stehen.";
                        if (laenge != r.Laenge || tiefe != r.Tiefe) _befehl = Befehl.Legen(r.Id, mitte, r.Richtung, laenge, tiefe);
                        break;
                    }
                    case Rechteck r:
                    {
                        P um = _roh - _griff;
                        if (!OhneRaster) um = new P((int)Math.Round(um.X / 500.0) * 500, (int)Math.Round(um.Y / 500.0) * 500);
                        Anleitung = "Klick setzt die Fläche ab. Komma und Punkt drehen sie um 15 Grad, mit Umschalt um 1 Grad.";
                        if (um != default || _drehung != 0) _befehl = Befehl.Legen(r.Id, r.Mitte + um, _drehung == 0 ? r.Richtung : Gedreht(r.Richtung, _drehung), r.Laenge, r.Tiefe);
                        break;
                    }
                    case Kran kran:
                        Anleitung = "Klick stellt den Kran an diesen Abschnitt.";
                        if (Kranplatz(_roh) is { } neu && (neu.Kai, neu.Abschnitt, neu.Stelle) != (kran.Kai, kran.Abschnitt, kran.Stelle))
                            _befehl = Befehl.Versetzen(kran.Id, neu.Kai, neu.Abschnitt, neu.Stelle);
                        break;
                    case Kai or Terminal or Stellflaeche:
                    {
                        P um = _roh - _griff;
                        if (!OhneRaster) um = new P((int)Math.Round(um.X / 500.0) * 500, (int)Math.Round(um.Y / 500.0) * 500);
                        Anleitung = "Klick setzt das Bauwerk ab.";
                        if (um != default) _befehl = Befehl.Verschieben(_traegt, um);
                        break;
                    }
                }
                break;

            case Werkzeugart.Abreissen:
                Anleitung = "Klick reißt ab. Rot ist genau das, was danach fehlt. Jedes Straßenstück einzeln, eine Kreuzung mit allem, was an ihr endet.";
                if (Unter(z, _roh) is var id and not 0) _befehl = Befehl.Abreissen(id);
                break;
        }
    }

    // ------------------------------------------------------------------ Vorschau

    private Netz N(string name) => _netze.TryGetValue(name, out var n) ? n : _netze[name] = new Netz();

    private float Ueber(P p) => Mathf.Max(0, _haupt.Grund.Hoehe(p));

    /// <summary>Ein Band am Boden entlang einer Linie.</summary>
    private void Strich(Netz netz, IReadOnlyList<P> linie, float breite, bool zu = false)
    {
        int n = linie.Count;
        for (int i = 0; i + 1 < n || (zu && i < n); i++)
        {
            P a = linie[i], b = linie[(i + 1) % n];
            if (a == b) continue;
            Vector2 da = D(a) / 1000, db = D(b) / 1000, quer = new Vector2(-(db - da).Y, (db - da).X).Normalized() * breite / 2;
            int teile = Mathf.Clamp(Mathf.CeilToInt(da.DistanceTo(db) / 5), 1, 80);
            for (int t = 0; t < teile; t++)
            {
                Vector2 p = da.Lerp(db, t / (float)teile), q = da.Lerp(db, (t + 1) / (float)teile);
                float hp = Ueber(Mm(p * 1000)), hq = Ueber(Mm(q * 1000));
                netz.Viereck(new Vector3(p.X - quer.X, hp, -(p.Y - quer.Y)), new Vector3(p.X + quer.X, hp, -(p.Y + quer.Y)),
                    new Vector3(q.X + quer.X, hq, -(q.Y + quer.Y)), new Vector3(q.X - quer.X, hq, -(q.Y - quer.Y)), Colors.White, Vector3.Up);
            }
        }
    }

    private void Ring(Netz netz, P ort, float radius, float innen = 0) => Werkbild.Scheibe(netz, Lage.V(ort, Ueber(ort)), radius, Colors.White, innen);

    private void Erneuere()
    {
        _schmutzig = false;
        Zeichne();
    }

    private void Zeichne()
    {
        _netze.Clear();
        Masse.Clear();
        _kreuzungen.Clear();
        _fangJetzt = null;
        _endeVon = null;
        _plan = null;
        _fang = null;
        _hilfslinien.Clear();
        _flucht = false;
        Zeigertext = "";
        ZeigertextRot = false;
        ZeigertextGelb = false;
        if (_bodenGezeigt) { _haupt.Grund.Vorschau(null, Rahmen.Leer); _bodenGezeigt = false; }
        _haupt.Werke.Toene(null);
        _ruhe = 0;
        var z = Bau.Jetzt;
        float mass = Mathf.Clamp(_haupt.Kamera.Abstand / 70f, 0.5f, 10f);
        var versuch = new List<P>();
        float versuchBreite = 1;
        bool versuchZu = false;
        bool zeigt = _skript ? ZeigerAufKarte : ZeigerAufKarte && !Abgelenkt;
        // Gleich nach einem Klick steht die Maus noch auf dem gesetzten Punkt. Was dort nicht geht, ist kein Fehler des Spielers:
        // Rot und der Satz dazu kommen erst, wenn er die Maus bewegt hat
        if (_nachKlick && _roh.Bis(_klickRoh) > Math.Max(1_000, (int)(8 * JePixel * 1000))) _nachKlick = false;
        if (zeigt) Stelle(versuch, ref versuchBreite, ref versuchZu);
        else { Anleitung = ""; _befehl = null; }
        if (zeigt && _nachKlick && _befehl != null && !Bau.Plane(_befehl).Geht) { _befehl = null; versuch.Clear(); }
        // Gleich nach einem Klick auf der Straße steht die Maus noch auf dem gesetzten Punkt: Ein Stummel von zwei Metern mit Winkel und Länge sagt nichts
        // Beim Bogen bleibt nach dem Richtungspunkt der erste Schenkel stehen
        if (_nachKlick && Art == Werkzeugart.Strasse && _punkte.Count > 0 && !(Form == Strassenform.Bogen && _punkte.Count == 2)) { _befehl = null; versuch.Clear(); _fangJetzt = null; _strassenform = null; }

        // Die Maus steht auf einem Knopf „Einbahn“, „Zwei Spuren“ oder „Vier Spuren“: Die Straße zeigt, was der Klick aus ihr macht
        bool typSchau = false;
        if (TypVorschau is { } neuerTyp && Art == Werkzeugart.Auswahl && _typVorschauFuer == Gewaehlt && z.Finde(Gewaehlt) is Stueck umzubauen && umzubauen.Typ != neuerTyp)
        {
            var umbau = Bau.Plane(Befehl.Typ(Gewaehlt, neuerTyp));
            if (umbau.Geht)
            {
                _haupt.Werke.Vorschau(umbau);
                _haupt.Werke.Umriss(N("neu"), umbau.Danach!, umbau.Danach!.Finde(Gewaehlt)!, Colors.White);
                typSchau = true;
            }
            else
            {
                _haupt.Werke.Umriss(N("schlecht"), z, umzubauen, Colors.White);
                if (umbau.Ort is { } umbauOrt) Marke(umbauOrt, mass);
            }
        }

        if (_befehl != null && zeigt)
        {
            _plan = Bau.Plane(_befehl);
            if (Art == Werkzeugart.Abreissen)
            {
                // Rot ist genau das, was der Klick wegnimmt
                if (_plan.Geht)
                {
                    // Was bleibt, steht da wie nach dem Klick. Was wegfällt, bleibt stehen und ist rot
                    _haupt.Werke.Vorschau(_plan, null, true);
                    // Straßen und Kreuzungen stehen da wie nach dem Klick, und rot liegt darunter die Fläche von vorher: Rot ist, was an Belag fehlen wird.
                    // Alles andere ist selbst rot getönt, mit Haufen, Containern und Kran
                    _haupt.Werke.Toene(_plan.Weg.Where(id => z.Finde(id) is not (Stueck or Knoten)));
                    foreach (int id in _plan.Weg)
                        // Mit der Mauer gehen der Boden dahinter und das Becken davor
                        if (z.Finde(id) is Kai mauer) _haupt.Werke.KaiWeg(N("wegunten"), z, mauer, _plan.Danach);
                    Zeigertext = z.Name(_plan.Befehl.Wert) + " abreißen" + (_plan.Hinweis.Length > 0 ? ", " + _plan.Hinweis : "");
                    // Endet das Stück an einer Kreuzung, ändert die sich mit: Sie ist hell markiert, und der Hinweis sagt, was aus ihr wird
                    if (z.Finde(_plan.Befehl.Wert) is Stueck stueck)
                    {
                        int entfaellt = 0, kleiner = 0;
                        foreach (int ende in new[] { stueck.Von, stueck.Nach }.Distinct())
                        {
                            int arme = z.AnKnoten(ende).Count;
                            if (arme < 3 || !z.Knoten.ContainsKey(ende)) continue;
                            if (arme == 3) entfaellt++; else kleiner++;
                        }
                        if (entfaellt == 2) Zeigertext += "\nBeide Kreuzungen entfallen, die Straßen laufen dort durch.";
                        else if (entfaellt == 1) Zeigertext += "\nDie Kreuzung entfällt, die Straße läuft dort durch.";
                        if (kleiner == 2) Zeigertext += "\nBeide Kreuzungen werden kleiner.";
                        else if (kleiner == 1) Zeigertext += entfaellt == 1 ? "\nDie andere Kreuzung wird kleiner." : "\nDie Kreuzung wird kleiner.";
                    }
                }
                else
                {
                    _haupt.Werke.Vorschau(null);
                    if (z.Finde(_plan.Befehl.Wert) is { } w) _haupt.Werke.Umriss(N("schuld"), z, w, Colors.White);
                }
            }
            else if (_plan.Geht)
            {
                var danach = _plan.Danach!;
                _haupt.Werke.Vorschau(_plan);
                // Drei Stufen (R21, Regel 6): frei ist blau, mit Hinweis gelb, unmöglich rot
                // Eine Straße ohne Anschluss ist beim Ziehen kein Mangel: Das offene Ende zeigt der leere Ring. Gelb und der Satz kommen erst am gebauten Stück
                bool strassenzug = _plan.Befehl.Art == BefehlArt.StrasseBauen;
                ZeigertextGelb = _plan.Neu.Concat(_plan.Geaendert).Any(id => Regeln.Maengel(Karte, danach, id).Any(m => !strassenzug || !m.StartsWith("Kein Anschluss")));
                var alteKurven = z.Stuecke.Values.Select(s => s.Kurve).ToHashSet();
                bool einfahrt = _plan.Befehl.Art is BefehlArt.EinfahrtSetzen or BefehlArt.EinfahrtEntfernen;
                if (einfahrt && z.Finde(_plan.Befehl.Wert) is Rechteck platz)
                {
                    // Nur die Einfahrt selbst ist markiert: blau, wo sie entsteht, rot, wo sie wegfällt
                    var tor = Inhalt.Tor(platz, new Einfahrt(_plan.Befehl.Zahlen[0], _plan.Befehl.Zahlen[1]), Inhalt.Platz(platz.Zweck).Tor);
                    _haupt.Werke.Torbild(N(_plan.Befehl.Art == BefehlArt.EinfahrtSetzen ? "neu" : "weg"), tor, 4);
                }
                foreach (int id in einfahrt ? [] : _plan.Neu.Concat(_plan.Geaendert))
                {
                    var w = danach.Finde(id)!;
                    // Eingefärbt ist nur, was neu entsteht. Ein Stück, das nur geteilt wird, bleibt, wie es aussieht
                    if (w is Knoten || (w is Stueck teil && alteKurven.Contains(teil.Kurve) && _plan.Befehl.Art == BefehlArt.StrasseBauen)) continue;
                    // Ein Stummel zwischen zwei Kreuzungen einer gemeinsamen Form ist Kreuzungsfläche: Als blauer Balken mitten im Belag sähe er aus wie etwas, das es danach nicht gibt
                    if (w is Stueck stummel && danach.Form.IstInnen(stummel)) continue;
                    _haupt.Werke.Umriss(N(ZeigertextGelb ? "hinweis" : "neu"), danach, w, Colors.White);
                    if (w is Kai kai) _haupt.Werke.Bodenflaechen(N("fuellung"), N("becken"), kai);
                }
                // Wo das Neue anschließt, leuchtet es vor dem Klick, und die getroffene Straße ist hervorgehoben
                foreach (var p in _plan.Anschluesse)
                {
                    Ring(N("fang"), p, 2.6f * Mathf.Max(1, mass), 1.7f * Mathf.Max(1, mass));
                    Ring(N("fang"), p, 0.7f * Mathf.Max(1, mass));
                    if (z.Finde(Regeln.Treffer(z, p)) is Stueck partner) _haupt.Werke.Umriss(N("zeigen"), z, partner, Colors.White);
                }
                // Ein Straßenende ohne Anschluss bleibt offen: ein Ring ohne Füllung
                if (_plan.Befehl.Art == BefehlArt.StrasseBauen)
                    foreach (var ende in new[] { _punkte[0], _ziel })
                        if (!_plan.Anschluesse.Any(p => p.Bis(ende) < 3_000)) Ring(N("punkt"), ende, 1.9f * Mathf.Max(1, mass), 1.45f * Mathf.Max(1, mass));
                // Der Winkel gehört zur ersten Zeile, der Hinweis, was fehlt, steht darunter
                var zeilen = _plan.Hinweis.Split('\n', 2);
                // Am Zeiger steht nur das Nötigste: der erste Satz dessen, was fehlt. Der ganze Satz steht nach dem Bau am Symbol
                string fehlt = zeilen.Length > 1 ? KurzerHinweis(zeilen[1]) : "";
                if (strassenzug && fehlt.StartsWith("!  Kein Anschluss")) fehlt = "";
                Zeigertext = zeilen[0] + (fehlt.Length > 0 ? "\n" + fehlt : "");
                if (_plan.Befehl.Art == BefehlArt.StrasseBauen)
                {
                    // Länge und Winkel stehen am Boden. Am Zeiger steht nur, woran es eingerastet ist und was fehlt
                    Kreuzungswinkel(_plan, mass);
                    string wort = _fangJetzt?.Wort ?? "";
                    // Läuft die Straße durch eine Lagergasse, steht das vor dem Klick am Zeiger
                    if (wort.Length == 0 && zeilen[0].Contains("durch die Gasse")) wort = "durch die Gasse";
                    Zeigertext = wort + (fehlt.Length > 0 ? (wort.Length > 0 ? "\n" : "") + fehlt : "");
                }
                if (_plan.Befehl.Art == BefehlArt.EinfahrtSetzen) Zeigertext = "Einfahrt setzen · dann " + zeilen[0];
                if (_plan.Befehl.Art == BefehlArt.EinfahrtEntfernen) Zeigertext = "Einfahrt wegnehmen · dann " + zeilen[0];
                // Der Wendekreis des Krans, den dieser Klick setzt oder versetzt
                foreach (int id in _plan.Neu.Concat(_plan.Geaendert))
                    if (danach.Finde(id) is Kran neuerKran)
                    {
                        var drin = Kranringe(danach, neuerKran, mass);
                        foreach (var anderer in danach.Krane.Values) if (anderer.Id != id) Kranringe(danach, anderer, mass, true);
                        if (drin.Count > 0)
                        {
                            ZeigertextGelb = true;
                            Zeigertext += $"\n!  {danach.Name(drin[0])}{(drin.Count > 1 ? $" und {drin.Count - 1} weitere" : "")} im Drehkreis";
                        }
                    }
            }
            if (!_plan.Geht)
            {
                if (Art != Werkzeugart.Abreissen) _haupt.Werke.Vorschau(null);
                Zeigertext = _plan.Grund;
                ZeigertextRot = true;
                if (versuch.Count >= 2) Strich(N("schlecht"), versuch, Mathf.Max(versuchBreite, 0.5f * mass), versuchZu);
                if (_plan.Schuld != 0 && z.Finde(_plan.Schuld) is { } schuld) _haupt.Werke.Umriss(N("schuld"), z, schuld, Colors.White);
                if (_plan.Ort is { } ort) Marke(ort, mass);
            }
        }
        else
        {
            if (!typSchau) _haupt.Werke.Vorschau(null);
            // Noch kein Befehl: die Linie bis zum Zeiger zeigt, wo es hingeht
            if (versuch.Count >= 2 && zeigt) Strich(N("linie"), versuch, 0.35f * mass, versuchZu);
        }

        if (zeigt)
        {
            // Was der Zeiger gerade trifft
            if (Art is Werkzeugart.Auswahl && Unter(z, _roh) is var unter and not 0 && unter != Gewaehlt) _haupt.Werke.Umriss(N("zeigen"), z, z.Finde(unter)!, Colors.White);
            if (Art is Werkzeugart.Verschieben && _traegt == 0 && Regeln.Treffer(z, _roh, true) is var greifbar and not 0)
            {
                var w = z.Finde(greifbar)!;
                _haupt.Werke.Umrandung(N("wahl"), z, w, 0.35f * Mathf.Max(1, mass));
                Zeigertext = w switch
                {
                    Knoten => z.AnKnoten(greifbar).Count >= 3 ? "Kreuzung verschieben" : "Straßenende verschieben",
                    Stueck => "Straße biegen",
                    Kran => z.Name(greifbar) + " versetzen",
                    Rechteck r when Kantengriff(r, _roh) is { Laenge: true } or { Tiefe: true } => z.Name(greifbar) + " an dieser Kante größer oder kleiner ziehen",
                    _ => z.Name(greifbar) + " verschieben",
                };
            }
            // Gesetzte Punkte und die Stelle, die gilt
            foreach (var p in _punkte) Ring(N("punkt"), p, 0.55f * mass);
            if (_fang is { } f && (_plan == null || !_plan.Anschluesse.Any(p => p.Bis(f) < 3_000)))
            {
                Ring(N("fang"), f, 1.5f * mass, 1.0f * mass);
                Ring(N("fang"), f, 0.4f * mass);
                if (Art == Werkzeugart.Strasse && _plan == null && Inhalt.TorBei(z, f) is { } tor)
                {
                    _haupt.Werke.Torbild(N("zeigen"), tor, 3);
                    if (Zeigertext.Length == 0) Zeigertext = "schließt hier an die Einfahrt von " + z.Name(tor.Werk) + " an";
                }
                else if (Art == Werkzeugart.Strasse && _plan == null && z.Finde(Regeln.Treffer(z, f)) is Stueck partner)
                {
                    _haupt.Werke.Umriss(N("zeigen"), z, partner, Colors.White);
                    if (Zeigertext.Length == 0) Zeigertext = "schließt hier an";
                }
                else if (Art == Werkzeugart.Parkstreifen && _punkte.Count == 0 && Zeigertext.Length == 0 && _streifenZeig.Kurve != 0) Zeigertext = "folgt dieser Straße";
            }
            else if (Art == Werkzeugart.Strasse && _plan == null && _fang == null) Ring(N("punkt"), _ziel, 1.9f * Mathf.Max(1, mass), 1.45f * Mathf.Max(1, mass));
            else if (Art is not (Werkzeugart.Auswahl or Werkzeugart.Strasse or Werkzeugart.Abreissen or Werkzeugart.Verschieben or Werkzeugart.Mobilkran or Werkzeugart.Greiferkran or Werkzeugart.Einfahrt) && _fang == null)
                Ring(N("punkt"), _ziel, 0.35f * mass);
            foreach (var h in _hilfslinien.Take(2)) Strich(N("linie"), [h.Von, h.Nach], 0.12f * mass);
            if (Art == Werkzeugart.Strasse)
            {
                ZeichneStrassenhilfen(mass);
                if (Zeigertext.Length == 0 && _fangJetzt?.Wort is { Length: > 0 } wort) Zeigertext = wort;
                // Umschalt gehalten: Es steht da, warum nichts mehr einrastet
                if (Zeigertext.Length == 0 && _punkte.Count > 0 && Input.IsKeyPressed(Key.Shift)) Zeigertext = "frei, ohne Einrasten";
            }
            if (Art == Werkzeugart.Verschieben && _endeVon is { } endeVon && _fangJetzt is { } endfang)
            {
                ZeichneEndhilfen(endfang, endeVon, mass);
                if (_fangJetzt?.Wort is { Length: > 0 } wie) Zeigertext = wie;
            }
            if (Art is Werkzeugart.Lager or Werkzeugart.Halde or Werkzeugart.Parkplatz)
            {
                ZeichneFlaechenhilfen(mass);
                if (Zeigertext.Length == 0 && _fangJetzt?.Wort is { Length: > 0 } woran) Zeigertext = woran;
            }
            // Beim Straßenbau sind alle Einfahrten zu sehen, an die noch keine Straße führt
            if (Art == Werkzeugart.Strasse)
                foreach (var r in z.Rechtecke.Values)
                    foreach (var tor in Inhalt.Tore(r))
                        if (tor.Ort != _fang && !z.Knoten.Values.Any(k => k.Ort.Bis(tor.Ort) <= Inhalt.Torfang)) _haupt.Werke.Torbild(N("zeigen"), tor, 1.2f);
            // Der Kran, der getragen wird, aber noch nicht woanders steht
            if (Art == Werkzeugart.Verschieben && _plan == null && z.Finde(_traegt) is Kran getragen) Kranringe(z, getragen, mass);
            if (_flucht && !ZeigertextRot) Zeigertext += (Zeigertext.Length > 0 ? " · " : "") + "in Flucht mit dem Anfang";
        }
        if (Gewaehlt != 0 && !typSchau && z.Finde(Gewaehlt) is { } gewaehlt) _haupt.Werke.Umrandung(N("wahl"), z, gewaehlt, 0.35f * Mathf.Max(1, mass));
        if (z.Finde(Gewaehlt) is Kran gewaehlterKran) Kranringe(z, gewaehlterKran, mass);
        if (_stoerung is { } s) Marke(s.Ort, mass);

        foreach (var (name, bild) in _bilder) bild.Mesh = _netze.TryGetValue(name, out var netz) ? netz.Baue(bild.MaterialOverride) : null;
        _fangDavor = _fangJetzt;
    }

    /// <summary>Was an dieser Stelle zu fassen ist: zuerst die Kreuzung, dann jedes Bauwerk, zuletzt sein Becken und seine Böschung.</summary>
    private int Unter(Zustand z, P p)
    {
        int kran = Regeln.Treffer(z, p);
        if (z.Finde(kran) is Kran) return kran;
        if (Werkbild.KreuzungBei(z, p) is var kreuzung and not 0) return kreuzung;
        // Auch der Belag vor einer Einfahrt und der Übergang zwischen zwei Straßen gehört zu einer Straße
        if (z.Finde(kran) is not Stueck && z.Form.Belag(V.Aus(p)) is var belag and not 0)
            return z.Knoten.ContainsKey(belag) ? z.AnKnoten(belag)[0].Id : belag;
        return Regeln.Treffer(z, p, false, Karte);
    }

    /// <summary>
    /// Der Drehkreis eines Krans: der ganze Platz, den der Ausleger beim Schwenken überstreicht. Grün, solange kein anderer Kran darin steht, sonst gelb.
    /// Gelb ist ein Hinweis, gebaut wird trotzdem. Rot wird hier nichts: Rot ist nur der Standplatz, wenn dort schon ein Kran steht.
    /// </summary>
    /// <param name="duenn">Für die übrigen Krane, solange einer gesetzt oder versetzt wird.</param>
    private List<int> Kranringe(Zustand z, Kran kran, float mass, bool duenn = false)
    {
        if (!z.Kais.TryGetValue(kran.Kai, out var kai) || kran.Abschnitt < 0 || kran.Abschnitt >= kai.Punkte.Length - 1) return [];
        P mitte = Inhalt.Kranmitte(Inhalt.Abschnitte(kai)[kran.Abschnitt], kran.Stelle);
        var drin = Inhalt.ImDrehkreis(z, kran);
        float weit = Kran.Drehkreis(kran.Art) / 1000f, dick = (duenn ? 0.14f : 0.34f) * Mathf.Max(1, mass);
        Werkbild.Scheibe(N(duenn ? "blass" : drin.Count == 0 ? "frei" : "eng"), Lage.V(mitte, Lage.Kai), weit + dick / 2, Colors.White, weit - dick / 2, 160);
        if (duenn) return drin;
        // Der Kran, der im Kreis steht, ist gelb umrandet
        foreach (int id in drin)
            if (z.Finde(id) is { } werk) _haupt.Werke.Umrandung(N("eng"), z, werk, dick);
        return drin;
    }

    /// <summary>Die Stelle, an der es klemmt: ein roter Ring mit Kreuz.</summary>
    private void Marke(P ort, float mass)
    {
        var netz = N("stoerung");
        float r = 2.2f * Mathf.Max(1, mass);
        Ring(netz, ort, r, r * 0.72f);
        Vector3 m = Lage.V(ort, Ueber(ort));
        foreach (var d in new[] { new Vector3(1, 0, 1), new Vector3(1, 0, -1) })
        {
            Vector3 l = d.Normalized() * r * 0.55f, q = new Vector3(-d.Z, 0, d.X).Normalized() * r * 0.11f;
            netz.Viereck(m - l - q, m - l + q, m + l + q, m + l - q, Colors.White, Vector3.Up);
        }
    }

    /// <summary>Aus „Wird gebaut, aber: Kein Anschluss an eine andere Straße. Zieh eine Straße bis auf diese.“ wird „!  Kein Anschluss an eine andere Straße“.</summary>
    private static string KurzerHinweis(string zeile)
    {
        string t = zeile.StartsWith("Wird gebaut, aber: ") ? zeile["Wird gebaut, aber: ".Length..] : zeile;
        int ende = t.IndexOfAny(['.', ':']);
        return "!  " + (ende > 0 ? t[..ende] : t);
    }

    /// <summary>Der Spieler zieht gerade etwas. Dann zeigt der Bildschirm nur, was zu diesem Zug gehört.</summary>
    public bool Zieht => _punkte.Count > 0 || _traegt != 0;

    // ------------------------------------------------------------------ Klick

    private void Stoere(Plan plan)
    {
        if (plan.Ort is { } ort) _stoerung = (ort, _zeit + 6);
        _haupt.Oberflaeche.Melde(plan.Grund, true);
        _schmutzig = true;
    }

    /// <summary>Gibt den Befehl der Vorschau. Wahr, wenn er ausgeführt ist.</summary>
    private bool Gib()
    {
        if (_befehl == null) return false;
        var plan = Bau.Gib(_befehl);
        if (!plan.Geht) Stoere(plan);
        return plan.Geht;
    }

    public void Klicke()
    {
        if (!_skript && (!ZeigerAufKarte || Abgelenkt)) return;
        Erneuere();
        var z = Bau.Jetzt;
        switch (Art)
        {
            case Werkzeugart.Auswahl:
                Gewaehlt = Unter(z, _roh);
                break;

            case Werkzeugart.Strasse:
                KlickeStrasse();
                break;

            case Werkzeugart.Kai:
                if (_punkte.Count >= 2 && _ziel == _punkte[^1]) { Fertig(); break; }
                if (_punkte.Count >= 1 && (_plan == null || !_plan.Geht)) { if (_plan != null) Stoere(_plan); break; }
                _punkte.Add(_ziel);
                break;

            case Werkzeugart.Parkstreifen:
                if (_punkte.Count == 0) { _punkte.Add(_ziel); _streifen = _streifenZeig; }
                else if (Gib()) { _punkte.Clear(); _streifen = default; }
                break;

            case Werkzeugart.Einfahrt:
                if (_befehl == null) _haupt.Oberflaeche.Melde("Einfahrten gehören an den Rand eines großen Parkplatzes. Zeig auf seinen Rand.", true);
                else Gib();
                break;

            case Werkzeugart.Terminal or Werkzeugart.Abstellflaeche:
                if (_punkte.Count >= 3 && (_ziel == _punkte[0] || _ziel == _punkte[^1])) { Fertig(); break; }
                if (_punkte.Count >= 2 && (_plan == null || !_plan.Geht)) { if (_plan != null) Stoere(_plan); break; }
                if (_punkte.Count > 0 && _ziel == _punkte[^1]) break;
                _punkte.Add(_ziel);
                break;

            case Werkzeugart.Lager or Werkzeugart.Halde or Werkzeugart.Parkplatz:
                if (_punkte.Count == 0) _punkte.Add(_ziel);
                else if (_punkte.Count == 1) { if (_ziel.Bis(_punkte[0]) >= 1_000) _punkte.Add(_ziel); }
                else if (Gib()) _punkte.Clear();
                break;

            case Werkzeugart.Mobilkran or Werkzeugart.Greiferkran:
                if (_befehl == null) _haupt.Oberflaeche.Melde("Ein Kran steht an einer Kaimauer. Zeig auf eine Mauer.", true);
                else Gib();
                break;

            case Werkzeugart.Verschieben:
                if (_traegt == 0)
                {
                    _traegt = Regeln.Treffer(z, _roh, true);
                    _griff = _roh;
                    _drehung = 0;
                    (_ziehtLaenge, _ziehtTiefe) = z.Finde(_traegt) is Rechteck gefasst ? Kantengriff(gefasst, _roh) : (false, false);
                }
                else if (_befehl == null) _traegt = 0;
                else if (Gib()) _traegt = 0;
                break;

            case Werkzeugart.Abreissen:
                Gib();
                break;
        }
        _schmutzig = true;
        Stand++;
        // Wo geklickt wurde: Solange die Maus dort ruht, bleibt die Vorschau still
        _klickRoh = _roh;
        _nachKlick = true;
    }

    /// <summary>Eingabe oder Klick auf den letzten Punkt: Mauer oder Fläche aus den gesetzten Punkten bauen.</summary>
    public void Fertig()
    {
        Plan? plan = null;
        if (Art == Werkzeugart.Kai && _punkte.Count >= 2) plan = Bau.Gib(Befehl.Kai(_punkte, LandLinks(_punkte)));
        else if (Art == Werkzeugart.Terminal && _punkte.Count >= 3) plan = Bau.Gib(Befehl.Terminal(_punkte));
        else if (Art == Werkzeugart.Abstellflaeche && _punkte.Count >= 3) plan = Bau.Gib(Befehl.Abstellflaeche(Zweck, _punkte));
        if (plan == null) return;
        if (plan.Geht) { _punkte.Clear(); _gewendet = false; }
        else Stoere(plan);
        _schmutzig = true;
        Stand++;
    }
}
