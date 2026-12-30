using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Portsim.Labor.Bauen;

namespace Portsim.Labor.Bild;

public enum Werkzeugart { Auswahl, Strasse, Kai, Terminal, Lager, Halde, Parkplatz, Mobilkran, Greiferkran, Verschieben, Abreissen }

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
    /// <summary>Ohne Einrasten bauen. Auch solange Umschalt gedrückt ist.</summary>
    public bool Frei { get; set; }
    /// <summary>Das angeklickte Bauwerk oder 0.</summary>
    public int Gewaehlt { get; private set; }
    /// <summary>Was das Werkzeug als Nächstes erwartet.</summary>
    public string Anleitung { get; private set; } = "";
    /// <summary>Der Text am Zeiger: was entsteht, oder warum es nicht geht.</summary>
    public string Zeigertext { get; private set; } = "";
    public bool ZeigertextRot { get; private set; }
    /// <summary>Wo der Zeiger auf der Karte steht.</summary>
    public Vector3 Zeigerort { get; private set; }
    public bool ZeigerAufKarte { get; private set; }
    /// <summary>Die Maus gehört gerade der Oberfläche. Dann zeigt das Werkzeug nichts.</summary>
    public bool Abgelenkt { get; set; }
    /// <summary>Zählt hoch, wenn sich Werkzeug, Auswahl oder Einstellungen ändern.</summary>
    public int Stand { get; private set; }

    // Zeiger
    private Vector2 _maus;
    private bool _skript, _schmutzig = true;
    private P _roh, _ziel;
    private P? _fang;
    private (P Von, P Nach)? _hilfslinie;

    // Zustand des Werkzeugs
    private readonly List<P> _punkte = new();
    private Vector2? _tangente, _bezug;
    private bool _gewendet;
    private int _traegt;
    private P _griff;
    private int _drehung;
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
        ("fuellung", new Color(0.95f, 0.85f, 0.55f, 0.18f), 5, false),
        ("becken", new Color(0.15f, 0.45f, 0.85f, 0.20f), 5, false),
        ("wahl", new Color(1f, 1f, 1f, 0.30f), 6, false),
        ("zeigen", new Color(1f, 1f, 1f, 0.16f), 6, false),
        ("weg", new Color(1f, 0.16f, 0.10f, 0.50f), 7, false),
        ("schlecht", new Color(1f, 0.20f, 0.12f, 0.50f), 7, false),
        ("schuld", new Color(1f, 0.55f, 0.05f, 0.50f), 7, false),
        ("linie", new Color(1f, 1f, 1f, 0.75f), 8, false),
        ("punkt", new Color(1f, 1f, 1f, 0.95f), 9, true),
        ("fang", new Color(1f, 0.92f, 0.30f, 1f), 9, true),
        ("stoerung", new Color(1f, 0.15f, 0.08f, 1f), 9, true),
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
        Brich();
        if (art != Werkzeugart.Auswahl) Gewaehlt = 0;
        Stand++;
    }

    public void Setze(Strassentyp typ) { Typ = typ; _schmutzig = true; Stand++; }
    public void Setze(Strassenform form) { Form = form; if (_punkte.Count > 1) _punkte.RemoveRange(1, _punkte.Count - 1); _schmutzig = true; Stand++; }

    /// <summary>Einstellungen aus dem Skript.</summary>
    public void Option(string name, string wert)
    {
        switch (name)
        {
            case "typ": Setze(wert switch { "einbahn" => Strassentyp.Einbahn, "vier" => Strassentyp.VierSpuren, _ => Strassentyp.ZweiSpuren }); break;
            case "form": Setze(wert switch { "bogen" => Strassenform.Bogen, "kurve" => Strassenform.Kurve, _ => Strassenform.Gerade }); break;
            case "frei": Frei = wert == "an"; break;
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
            if (Art == Werkzeugart.Strasse) { _punkte.Clear(); _tangente = _bezug = null; }
            else _punkte.RemoveAt(_punkte.Count - 1);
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
                else if (Art == Werkzeugart.Strasse) Setze(Typ switch { Strassentyp.Einbahn => Strassentyp.ZweiSpuren, Strassentyp.ZweiSpuren => Strassentyp.VierSpuren, _ => Strassentyp.Einbahn });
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
            case Key.Key7: Waehle(Werkzeugart.Parkplatz); break;
            case Key.Key8: Waehle(Werkzeugart.Mobilkran); break;
            case Key.Key9: Waehle(Werkzeugart.Greiferkran); break;
            case Key.V: Waehle(Werkzeugart.Verschieben); break;
            case Key.X: Waehle(Werkzeugart.Abreissen); break;
        }
        Stand++;
    }

    public void ReisseAb(int id)
    {
        var plan = Bau.Gib(Befehl.Abreissen(id));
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
                if (taste.CtrlPressed && taste.Keycode == Key.Z) Bau.Gib(taste.ShiftPressed ? Befehl.Vor() : Befehl.Zurueck());
                else if (taste.CtrlPressed && taste.Keycode == Key.Y) Bau.Gib(Befehl.Vor());
                else if (!taste.CtrlPressed) Taste(taste.Keycode);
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
        Finde();
        if (_stoerung is { } s && _zeit > s.Bis) { _stoerung = null; _schmutzig = true; }
        if (_schmutzig) Erneuere();
        // Ruht der Zeiger kurz, zeigt die Vorschau auch den Boden so, wie er nach dem Bau wäre
        if (!_bodenGezeigt && _ruhe > 0.12 && _plan is { Geht: true } plan && Bodenbereich(plan) is { IstLeer: false } bereich)
        {
            var uhr = System.Diagnostics.Stopwatch.StartNew();
            _haupt.Grund.Vorschau(plan.Danach!.Boden(Karte), bereich);
            _haupt.Werke.Vorschau(plan, bereich);
            if (OS.HasEnvironment("LABOR_ZEIT")) GD.Print($"Bodenvorschau {uhr.ElapsedMilliseconds} ms");
            _bodenGezeigt = true;
        }
    }

    private Rahmen Bodenbereich(Plan plan)
    {
        if (plan.Befehl.Art is not (BefehlArt.KaiBauen or BefehlArt.TerminalBauen or BefehlArt.Verschieben)) return Rahmen.Leer;
        var bereich = Rahmen.Leer;
        foreach (int id in plan.Neu.Concat(plan.Geaendert)) if (plan.Danach!.Finde(id) is Kai or Terminal) bereich = bereich.Mit(plan.Danach.Boden(Karte).Einfluss(id));
        foreach (int id in plan.Weg.Concat(plan.Geaendert)) if (plan.Davor.Finde(id) is Kai or Terminal) bereich = bereich.Mit(plan.Davor.Boden(Karte).Einfluss(id));
        return bereich;
    }

    // ------------------------------------------------------------------ Einrasten

    private bool OhneRaster => Frei || (!_skript && Input.IsKeyPressed(Key.Shift));
    /// <summary>Wie nah der Zeiger sein muss, damit er einrastet. Von weit oben mehr, damit man trifft.</summary>
    private int Fangweite => (int)Mathf.Clamp(_haupt.Kamera.Abstand * 14, 1_500, 9_000);

    private static Vector2 D(P p) => new(p.X, p.Y);
    private static P Mm(Vector2 v) => new(Mathf.RoundToInt(v.X), Mathf.RoundToInt(v.Y));

    /// <summary>
    /// Macht aus der Zeigerstelle die Stelle, die gilt. Rastet der Reihe nach ein: an einem Knoten, an einer Ecke, auf einer Straße,
    /// in einem runden Winkel zur Bezugsrichtung. Höchstens eine Hilfslinie entsteht, und nur, solange der Winkel einrastet.
    /// </summary>
    private P Raste(P roh, P? von, Vector2? richtung, bool strassen, bool ecken)
    {
        _fang = null;
        _hilfslinie = null;
        if (OhneRaster) return roh;
        var z = Bau.Jetzt;
        int weite = Fangweite;
        if (strassen)
        {
            Knoten? naechster = null;
            int bester = weite;
            foreach (var k in z.Knoten.Values)
                if (k.Ort.Bis(roh) < bester) { bester = k.Ort.Bis(roh); naechster = k; }
            if (naechster != null) { _fang = naechster.Ort; return naechster.Ort; }
        }
        if (ecken)
        {
            P? ecke = null;
            int bester = weite;
            void Pruefe(P p) { if (p.Bis(roh) < bester) { bester = p.Bis(roh); ecke = p; } }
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
        if (strassen)
        {
            Stueck? stueck = null;
            P auf = default;
            int bester = int.MaxValue;
            foreach (var s in z.Stuecke.Values)
            {
                if (!Rahmen.Um(Inhalt.Linie(s, z)).Weiter(s.Halbe + weite).Enthaelt(roh)) continue;
                P q = Inhalt.Naechster(s, z, roh, out _, out int d);
                if (d <= s.Halbe + weite / 3 && d < bester) { bester = d; stueck = s; auf = q; }
            }
            if (stueck != null)
            {
                // Kommt die neue Straße fast im rechten Winkel an, dann genau im rechten Winkel
                if (von is { } start && stueck.Form.Gerade)
                {
                    P a = z.Knoten[stueck.Von].Ort, b = z.Knoten[stueck.Nach].Ort;
                    P lot = Zahl.AufStrecke(a, b, start, out int anteil);
                    if (anteil is > 0 and < 65536 && lot.Bis(auf) < weite) auf = lot;
                }
                _fang = auf;
                return auf;
            }
        }
        if (von is { } v && v != roh)
        {
            Vector2 weg = D(roh) - D(v);
            float lang = weg.Length();
            if (richtung is { } r)
            {
                float winkel = r.AngleTo(weg), stufe = Mathf.Round(winkel / (Mathf.Pi / 12)) * (Mathf.Pi / 12);
                if (Mathf.Abs(winkel - stufe) < Mathf.DegToRad(4))
                {
                    Vector2 gerade = r.Rotated(stufe).Normalized();
                    float l = Mathf.Max(1000, Mathf.Round(lang / 1000) * 1000);
                    P ziel = Mm(D(v) + gerade * l);
                    // Die Hilfslinie nur nahe am Zeiger
                    _hilfslinie = (Mm(D(v) + gerade * Mathf.Max(0, l - 30_000)), Mm(D(v) + gerade * (l + 30_000)));
                    return ziel;
                }
            }
            return Mm(D(v) + weg / lang * (Mathf.Round(lang / 500) * 500));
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

    private Bogen? Strassenbogen(P von, P nach)
    {
        if (von == nach) return null;
        switch (Form)
        {
            case Strassenform.Kurve when _punkte.Count >= 2:
                return new Bogen(von, _punkte[1], nach, false);
            case Strassenform.Bogen when _tangente is { } t:
                Vector2 weg = D(nach) - D(von);
                float vor = weg.Dot(t), quer = Mathf.Abs(weg.Cross(t));
                if (quer < 300) return Bogen.Strecke(von, nach);
                // Der Leitpunkt liegt auf der Tangente, gleich weit von Anfang und Ende. Liegt das Ziel hinter dem Anfang, wird der Bogen weit.
                float l = vor > weg.Length() * 0.08f ? weg.LengthSquared() / (2 * vor) : weg.Length() * 6;
                return new Bogen(von, Mm(D(von) + t * Mathf.Min(l, weg.Length() * 6)), nach, false);
            default:
                return Bogen.Strecke(von, nach);
        }
    }

    /// <summary>Welche Richtung eine Straße an dieser Stelle vorgibt: am Ende einer Straße deren Fortsetzung, mitten darauf ihre Richtung.</summary>
    private void Strassenanfang(P ort)
    {
        var z = Bau.Jetzt;
        _tangente = _bezug = null;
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
                if (_punkte.Count == 0)
                {
                    _ziel = Raste(_roh, null, null, true, false);
                    Anleitung = "Klick setzt den Anfang der Straße. Auf einer Straße schließt sie dort an.";
                    break;
                }
                bool leit = Form == Strassenform.Kurve && _punkte.Count == 1;
                _ziel = Raste(_roh, leit || Form == Strassenform.Gerade ? _punkte[^1] : null, Form == Strassenform.Bogen ? null : _bezug, !leit, false);
                if (leit)
                {
                    Anleitung = "Klick setzt den Leitpunkt: Dorthin biegt sich die Kurve.";
                    break;
                }
                Anleitung = Form == Strassenform.Bogen && _tangente == null
                    ? "Klick setzt das Ende. Das erste Stück ist gerade, der Bogen folgt ab dem zweiten."
                    : "Klick setzt das Ende, die Straße geht von dort weiter. Rechtsklick hört auf.";
                if (Strassenbogen(_punkte[0], _ziel) is { } form)
                {
                    _befehl = Befehl.Strasse(Typ, form);
                    for (int i = 0; i <= 24; i++) versuch.Add(form.Bei(Bogen.Ganz / 24 * i));
                    versuchBreite = Stueck.Breite(Typ) / 1000f;
                }
                break;

            case Werkzeugart.Kai:
            {
                Vector2? richtung = _punkte.Count >= 2 ? (D(_punkte[^1]) - D(_punkte[^2])).Normalized() : null;
                _ziel = Raste(_roh, _punkte.Count > 0 ? _punkte[^1] : null, richtung, false, _punkte.Count == 0);
                if (_punkte.Count == 0) { Anleitung = "Klick setzt den Anfang der Kaimauer."; break; }
                bool schluss = _punkte.Count >= 2 && _roh.Bis(_punkte[^1]) < Fangweite;
                var punkte = schluss ? _punkte.ToList() : _punkte.Append(_ziel).ToList();
                if (schluss) { _ziel = _punkte[^1]; _fang = _ziel; _hilfslinie = null; }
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

            case Werkzeugart.Terminal:
            {
                Vector2? richtung = _punkte.Count >= 2 ? (D(_punkte[^1]) - D(_punkte[^2])).Normalized() : _punkte.Count == 1 ? Nachbarrichtung(_punkte[0]) : null;
                _ziel = Raste(_roh, _punkte.Count > 0 ? _punkte[^1] : null, richtung, false, true);
                bool schluss = _punkte.Count >= 3 && (_ziel == _punkte[0] || _roh.Bis(_punkte[^1]) < Fangweite);
                var punkte = schluss ? _punkte.ToList() : _punkte.Append(_ziel).ToList();
                if (schluss && _ziel != _punkte[0]) { _ziel = _punkte[^1]; _fang = _ziel; _hilfslinie = null; }
                Anleitung = _punkte.Count switch
                {
                    0 => "Klick setzt die erste Ecke der Terminalfläche.",
                    < 3 => "Klick setzt die nächste Ecke.",
                    _ => "Klick setzt eine weitere Ecke. Klick auf die erste Ecke oder Eingabe baut die Fläche.",
                };
                versuch.AddRange(punkte);
                versuchBreite = 0.6f;
                versuchZu = true;
                if (punkte.Count >= 3) _befehl = Befehl.Terminal(punkte);
                break;
            }

            case Werkzeugart.Lager or Werkzeugart.Halde or Werkzeugart.Parkplatz:
            {
                var art = Art switch { Werkzeugart.Lager => Rechteckart.Containerlager, Werkzeugart.Halde => Rechteckart.Halde, _ => Rechteckart.Parkplatz };
                string name = Rechteck.Name(art);
                if (_punkte.Count == 0)
                {
                    _ziel = Raste(_roh, null, null, false, true);
                    Anleitung = $"{name}: Klick setzt die erste Ecke der Vorderkante.";
                    break;
                }
                if (_punkte.Count == 1)
                {
                    _ziel = Raste(_roh, _punkte[0], Nachbarrichtung(_punkte[0]), false, true);
                    Anleitung = $"{name}: Klick setzt die zweite Ecke. Die Kante darf in jedem Winkel liegen.";
                    versuch.Add(_punkte[0]);
                    versuch.Add(_ziel);
                    versuchBreite = 0.5f;
                    break;
                }
                P a = _punkte[0], b = _punkte[1];
                Vector2 kante = (D(b) - D(a)).Normalized(), quer = new(-kante.Y, kante.X);
                float tiefe = (D(_roh) - D(a)).Dot(quer);
                if (!OhneRaster) tiefe = Mathf.Round(tiefe / 500) * 500;
                bool links = tiefe >= 0;
                int t = Mathf.RoundToInt(Mathf.Abs(tiefe)), l = a.Bis(b);
                // Die gezogene Kante ist die Vorderkante: Von ihr aus liegt das Rechteck zur Seite des Zeigers
                P richtungMm = (links ? b - a : a - b).Auf(Rechteck.Eins);
                Vector2 mitte = (D(a) + D(b)) / 2 + quer * (links ? t : -t) / 2f;
                _ziel = Mm(D(_roh) - quer * ((D(_roh) - D(a)).Dot(quer) - tiefe));
                Anleitung = $"{name}: Klick setzt die Tiefe.";
                _befehl = Befehl.Rechteck(art, Mm(mitte), richtungMm, l, t);
                versuch.AddRange([a, b, Mm(D(b) + quer * tiefe), Mm(D(a) + quer * tiefe)]);
                versuchBreite = 0.5f;
                versuchZu = true;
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
                        _ziel = Raste(_roh, null, null, false, false);
                        Anleitung = "Klick setzt den Knoten. Die Straßen daran folgen.";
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
                    case Kai or Terminal:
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
                Anleitung = "Klick reißt das rot markierte Bauwerk ab. Jedes Straßenstück einzeln.";
                if (Regeln.Treffer(z, _roh) is var id and not 0) _befehl = Befehl.Abreissen(id);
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
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        try { Zeichne(); }
        finally { if (OS.HasEnvironment("LABOR_ZEIT") && uhr.ElapsedMilliseconds > 3) GD.Print($"Vorschau {uhr.ElapsedMilliseconds} ms"); }
    }

    private void Zeichne()
    {
        _netze.Clear();
        _plan = null;
        _fang = null;
        _hilfslinie = null;
        Zeigertext = "";
        ZeigertextRot = false;
        if (_bodenGezeigt) { _haupt.Grund.Vorschau(null, Rahmen.Leer); _bodenGezeigt = false; }
        _ruhe = 0;
        var z = Bau.Jetzt;
        float mass = Mathf.Clamp(_haupt.Kamera.Abstand / 70f, 0.5f, 10f);
        var versuch = new List<P>();
        float versuchBreite = 1;
        bool versuchZu = false;
        bool zeigt = ZeigerAufKarte && !Abgelenkt;
        if (zeigt || _skript) Stelle(versuch, ref versuchBreite, ref versuchZu);
        else Anleitung = "";

        if (_befehl != null && (zeigt || _skript))
        {
            _plan = Bau.Plane(_befehl);
            if (Art == Werkzeugart.Abreissen)
            {
                // Rot ist genau das, was der Klick wegnimmt
                if (_plan.Geht)
                {
                    foreach (int id in _plan.Weg) if (z.Finde(id) is { } w and not Knoten) _haupt.Werke.Umriss(N("weg"), z, w, Colors.White);
                    Zeigertext = z.Name(_plan.Befehl.Wert) + " abreißen" + (_plan.Hinweis.Length > 0 ? ", " + _plan.Hinweis : "");
                }
                else if (z.Finde(_plan.Befehl.Wert) is { } w) _haupt.Werke.Umriss(N("schuld"), z, w, Colors.White);
            }
            else if (_plan.Geht)
            {
                var danach = _plan.Danach!;
                _haupt.Werke.Vorschau(_plan);
                foreach (int id in _plan.Neu.Concat(_plan.Geaendert))
                {
                    var w = danach.Finde(id)!;
                    if (w is Knoten) continue;
                    _haupt.Werke.Umriss(N("neu"), danach, w, Colors.White);
                    if (w is Kai kai) _haupt.Werke.Bodenflaechen(N("fuellung"), N("becken"), kai);
                }
                // Wo das Neue anschließt, leuchtet es vor dem Klick
                foreach (var p in _plan.Anschluesse)
                {
                    Ring(N("fang"), p, 2.6f * Mathf.Max(1, mass), 1.7f * Mathf.Max(1, mass));
                    Ring(N("fang"), p, 0.7f * Mathf.Max(1, mass));
                }
                Zeigertext = _plan.Hinweis;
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
            _haupt.Werke.Vorschau(null);
            // Noch kein Befehl: die Linie bis zum Zeiger zeigt, wo es hingeht
            if (versuch.Count >= 2 && zeigt) Strich(N("linie"), versuch, 0.35f * mass, versuchZu);
        }

        if (zeigt || _skript)
        {
            // Was der Zeiger gerade trifft
            if (Art is Werkzeugart.Auswahl && Regeln.Treffer(z, _roh) is var unter and not 0 && unter != Gewaehlt) _haupt.Werke.Umriss(N("zeigen"), z, z.Finde(unter)!, Colors.White);
            if (Art is Werkzeugart.Verschieben && _traegt == 0 && Regeln.Treffer(z, _roh, true) is var greifbar and not 0)
            {
                var w = z.Finde(greifbar)!;
                _haupt.Werke.Umriss(N("wahl"), z, w, Colors.White);
                Zeigertext = w switch { Knoten => "Knoten verschieben", Stueck => "Straße biegen", Kran => z.Name(greifbar) + " versetzen", _ => z.Name(greifbar) + " verschieben" };
            }
            // Gesetzte Punkte und die Stelle, die gilt
            foreach (var p in _punkte) Ring(N("punkt"), p, 0.55f * mass);
            if (_fang is { } f && (_plan == null || !_plan.Anschluesse.Contains(f)))
            {
                Ring(N("fang"), f, 1.5f * mass, 1.0f * mass);
                Ring(N("fang"), f, 0.4f * mass);
            }
            else if (Art is not (Werkzeugart.Auswahl or Werkzeugart.Abreissen or Werkzeugart.Verschieben or Werkzeugart.Mobilkran or Werkzeugart.Greiferkran) && _fang == null)
                Ring(N("punkt"), _ziel, 0.35f * mass);
            if (_hilfslinie is { } h) Strich(N("linie"), [h.Von, h.Nach], 0.12f * mass);
        }
        if (Gewaehlt != 0 && z.Finde(Gewaehlt) is { } gewaehlt) _haupt.Werke.Umriss(N("wahl"), z, gewaehlt, Colors.White);
        if (_stoerung is { } s) Marke(s.Ort, mass);

        foreach (var (name, bild) in _bilder) bild.Mesh = _netze.TryGetValue(name, out var netz) ? netz.Baue(bild.MaterialOverride) : null;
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
                Gewaehlt = Regeln.Treffer(z, _roh);
                break;

            case Werkzeugart.Strasse:
                if (_punkte.Count == 0)
                {
                    _punkte.Add(_ziel);
                    Strassenanfang(_ziel);
                }
                else if (Form == Strassenform.Kurve && _punkte.Count == 1) _punkte.Add(_ziel);
                else if (_befehl != null)
                {
                    var plan = _plan;
                    P ende = _ziel;
                    Bogen? form = Strassenbogen(_punkte[0], ende);
                    if (!Gib()) break;
                    // Die Straße geht vom Ende weiter, außer sie hat dort angeschlossen
                    bool angeschlossen = plan != null && plan.Anschluesse.Any(p => p.Bis(ende) < 3_000);
                    _punkte.Clear();
                    _tangente = _bezug = null;
                    if (!angeschlossen && form is { } f)
                    {
                        _punkte.Add(ende);
                        var r = f.Richtung(Bogen.Ganz);
                        _tangente = _bezug = new Vector2(r.X, r.Y).Normalized();
                    }
                }
                break;

            case Werkzeugart.Kai:
                if (_punkte.Count >= 2 && _ziel == _punkte[^1]) { Fertig(); break; }
                if (_punkte.Count >= 1 && (_plan == null || !_plan.Geht)) { if (_plan != null) Stoere(_plan); break; }
                _punkte.Add(_ziel);
                break;

            case Werkzeugart.Terminal:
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
    }

    /// <summary>Eingabe oder Klick auf den letzten Punkt: Mauer oder Fläche aus den gesetzten Punkten bauen.</summary>
    public void Fertig()
    {
        Plan? plan = null;
        if (Art == Werkzeugart.Kai && _punkte.Count >= 2) plan = Bau.Gib(Befehl.Kai(_punkte, LandLinks(_punkte)));
        else if (Art == Werkzeugart.Terminal && _punkte.Count >= 3) plan = Bau.Gib(Befehl.Terminal(_punkte));
        if (plan == null) return;
        if (plan.Geht) { _punkte.Clear(); _gewendet = false; }
        else Stoere(plan);
        _schmutzig = true;
        Stand++;
    }
}
