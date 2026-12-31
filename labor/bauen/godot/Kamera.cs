using System;
using Godot;

namespace Portsim.Labor.Bild;

/// <summary>Freie Kamera um einen Blickpunkt am Boden. Von 3 m Abstand bis zur Übersicht über die ganze Karte. Übernommen aus spiel/godot.</summary>
public partial class Kamera : Camera3D
{
    private const float Naechster = 3, Weitester = 4000, UeberBoden = 1.6f;

    private Func<float, float, float> _boden = (_, _) => 0;
    private Rect2 _karte;
    private Vector3 _blick, _blickZiel, _versatz;
    private float _abstand, _abstandZiel, _gier, _gierZiel, _neigung, _neigungZiel, _neigungDavor = 0.6f;

    /// <summary>Folgt diesem Punkt, bis jemand die Karte schiebt. Muss dafür in jedem Bild neu gesetzt werden.</summary>
    public Vector3? Verfolgt { get; private set; }
    /// <summary>Jemand hat die Karte von Hand geschoben und damit das Verfolgen beendet.</summary>
    public Action? Losgelassen { get; set; }

    /// <summary>Gesperrt, solange das Menü offen ist.</summary>
    public bool Gesperrt { get; set; }
    public Vector3 Blick => _blickZiel;
    /// <summary>Der Punkt, um den sich die Kamera gerade wirklich dreht.</summary>
    public Vector3 Punkt => _blick;
    public float Abstand => _abstandZiel;
    /// <summary>Gier und Neigung in Grad, wie <see cref="Stelle"/> sie nimmt.</summary>
    public float Gier => Mathf.RadToDeg(_gierZiel);
    public float Neigung => Mathf.RadToDeg(_neigungZiel);

    /// <param name="boden">Höhe der Oberfläche an einer Stelle im Bild, Land oder Wasserspiegel.</param>
    /// <param name="karte">Die bebaubare Fläche in x und z.</param>
    public void Beginne(Func<float, float, float> boden, Rect2 karte)
    {
        _boden = boden;
        _karte = karte;
        Fov = 45;
        Uebersicht();
        Sofort();
    }

    /// <summary>Das Ufer von Süden gesehen: vorn Wasser, hinten Land.</summary>
    public void Uebersicht() => Stelle(new Vector3(_karte.GetCenter().X, 0, _karte.GetCenter().Y + 60), 640, 0, 38);

    /// <summary>Gier und Neigung in Grad. Gier 0 blickt nach Norden.</summary>
    public void Stelle(Vector3 blick, float abstand, float gier, float neigung)
    {
        Verfolgt = null;
        _blickZiel = blick;
        _abstandZiel = abstand;
        _gierZiel = Mathf.DegToRad(gier);
        _neigungZiel = Mathf.DegToRad(neigung);
    }

    /// <summary>Senkrecht von oben und mit derselben Taste wieder zurück. Beim Bauen sind Abstände so am besten zu sehen.</summary>
    public void Draufsicht()
    {
        const float oben = 1.55f;
        if (_neigungZiel > oben - 0.02f) { _neigungZiel = _neigungDavor; return; }
        (_neigungDavor, _neigungZiel) = (_neigungZiel, oben);
    }

    /// <summary>Rückt diese Stelle in die Mitte, ohne Abstand und Blickrichtung zu ändern.</summary>
    public void Schaue(Vector3 punkt)
    {
        Verfolge(null);
        _blickZiel = punkt;
    }

    public bool VonOben => _neigungZiel > 1.52f;

    /// <summary>Geht näher heran oder weiter weg, ohne den Blick zu drehen.</summary>
    public void Naehere(float abstand) => _abstandZiel = Mathf.Clamp(abstand, Naechster, Weitester);

    /// <summary>Der Blickpunkt folgt nicht dem Gelände. Für Bilder, die Punkt für Punkt verglichen werden.</summary>
    public bool FesteHoehe { get; set; }

    public void Sofort()
    {
        _blick = _blickZiel;
        _abstand = _abstandZiel;
        _gier = _gierZiel;
        _neigung = _neigungZiel;
        Setze();
    }

    private (ulong Bild, Vector2 Ort, Vector2 Wert)? _geste;

    /// <summary>Jede Geste des Trackpads kommt zweimal direkt nacheinander an (gemessen mit Godot 4.8). Die zweite zählt nicht.</summary>
    private bool Doppelt(InputEvent e)
    {
        if (e is not InputEventGesture g) return false;
        var neu = (Engine.GetProcessFrames(), g.Position, g is InputEventMagnifyGesture m ? new Vector2(m.Factor, 0) : g is InputEventPanGesture w ? w.Delta : Vector2.Zero);
        bool gleich = _geste == neu;
        _geste = gleich ? null : neu;
        return gleich;
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (Gesperrt || Doppelt(e)) return;
        if (e is InputEventMouseButton { Pressed: true } taste)
        {
            if (taste.ButtonIndex == MouseButton.WheelUp) Zoome(1 / 1.18f, taste.Position);
            if (taste.ButtonIndex == MouseButton.WheelDown) Zoome(1.18f, taste.Position);
        }
        // Trackpad am Mac: Kneifen und Wischen mit zwei Fingern zoomen, mit gehaltener Wahltaste verschiebt das Wischen die Karte
        else if (e is InputEventMagnifyGesture kneifen) Zoome(1 / Mathf.Clamp(kneifen.Factor, 0.5f, 2), kneifen.Position);
        else if (e is InputEventPanGesture wisch)
        {
            if (!wisch.AltPressed) Zoome(Mathf.Exp(Mathf.Clamp(wisch.Delta.Y * 0.2f, -0.5f, 0.5f)), wisch.Position);
            else
            {
                // Godot meldet je Fingerpunkt 0,03
                float jePunkt = 2 * _abstandZiel * Mathf.Tan(Mathf.DegToRad(Fov / 2)) / GetViewport().GetVisibleRect().Size.Y * DisplayServer.ScreenGetScale() / 0.03f;
                Schiebe(wisch.Delta.X * jePunkt, -wisch.Delta.Y * jePunkt / Mathf.Max(0.35f, Mathf.Sin(_neigung)));
            }
        }
        else if (e is InputEventMouseMotion zug)
        {
            if (zug.ButtonMask.HasFlag(MouseButtonMask.Right))
            {
                _gierZiel -= zug.Relative.X * 0.005f;
                Neige(zug.Relative.Y * 0.004f);
            }
            else if (zug.ButtonMask.HasFlag(MouseButtonMask.Middle))
            {
                float jePixel = 2 * _abstandZiel * Mathf.Tan(Mathf.DegToRad(Fov / 2)) / GetViewport().GetVisibleRect().Size.Y;
                Schiebe(-zug.Relative.X * jePixel, zug.Relative.Y * jePixel / Mathf.Max(0.35f, Mathf.Sin(_neigung)));
            }
        }
    }

    private void Neige(float um) => _neigungZiel = Mathf.Clamp(_neigungZiel + um, Mathf.DegToRad(-25), Mathf.DegToRad(89));

    public void Verfolge(Vector3? punkt)
    {
        if (Verfolgt == null && punkt is { } p) _versatz = _blick - p;
        if (Verfolgt != null && punkt == null) _blickZiel = _blick;
        Verfolgt = punkt;
    }

    private void Schiebe(float rechts, float vor)
    {
        if (Verfolgt != null)
        {
            Verfolge(null);
            Losgelassen?.Invoke();
        }
        var nachVorn = new Vector3(-Mathf.Sin(_gierZiel), 0, -Mathf.Cos(_gierZiel));
        var nachRechts = new Vector3(-nachVorn.Z, 0, nachVorn.X);
        _blickZiel += nachRechts * rechts + nachVorn * vor;
        const float rand = 300;
        _blickZiel = new Vector3(Mathf.Clamp(_blickZiel.X, _karte.Position.X - rand, _karte.End.X + rand), 0, Mathf.Clamp(_blickZiel.Z, _karte.Position.Y - rand, _karte.End.Y + rand));
    }

    /// <summary>Die Stelle unter dem Mauszeiger bleibt beim Zoomen dort, wo sie ist.</summary>
    private void Zoome(float mal, Vector2 maus)
    {
        float neu = Mathf.Clamp(_abstandZiel * mal, Naechster, Weitester);
        float anteil = 1 - neu / _abstandZiel;
        _abstandZiel = neu;
        if (Verfolgt != null) return;
        var richtung = ProjectRayNormal(maus);
        if (richtung.Y > -0.03f) return;
        var treffer = GlobalPosition + richtung * ((_blick.Y - GlobalPosition.Y) / richtung.Y);
        var weg = (treffer - _blickZiel) * anteil;
        if (weg.Length() < _abstandZiel * 2) { _blickZiel += weg with { Y = 0 }; Schiebe(0, 0); }
    }

    public override void _Process(double delta)
    {
        float d = Mathf.Min((float)delta, 0.1f);
        if (!Gesperrt && GetViewport().GuiGetFocusOwner() is not LineEdit)
        {
            float tempo = Mathf.Max(8, _abstandZiel) * 0.9f * d * (Input.IsKeyPressed(Key.Shift) ? 3 : 1);
            float Achse(Key plus, Key minus) => (Input.IsPhysicalKeyPressed(plus) ? 1 : 0) - (Input.IsPhysicalKeyPressed(minus) ? 1 : 0);
            float rechts = Mathf.Clamp(Achse(Key.D, Key.A) + Achse(Key.Right, Key.Left), -1, 1);
            float vor = Mathf.Clamp(Achse(Key.W, Key.S) + Achse(Key.Up, Key.Down), -1, 1);
            if (rechts != 0 || vor != 0) Schiebe(rechts * tempo, vor * tempo);
            _gierZiel += Achse(Key.Q, Key.E) * 1.6f * d;
            Neige(Achse(Key.R, Key.F) * 1.0f * d);
        }
        float g = 1 - Mathf.Exp(-14 * d);
        if (Verfolgt is { } punkt)
        {
            // Der Abstand zum Ziel schmilzt, das Ziel selbst darf beliebig schnell sein
            _versatz *= Mathf.Exp(-5 * d);
            _blickZiel = punkt;
            _blick = punkt + _versatz;
        }
        else
        {
            if (!FesteHoehe) _blickZiel.Y = _boden(_blickZiel.X, _blickZiel.Z);
            _blick = _blick.Lerp(_blickZiel, g);
        }
        _abstand = Mathf.Lerp(_abstand, _abstandZiel, g);
        _gier = Mathf.Lerp(_gier, _gierZiel, g);
        _neigung = Mathf.Lerp(_neigung, _neigungZiel, g);
        Setze();
    }

    private void Setze()
    {
        var drehung = Basis.FromEuler(new Vector3(-_neigung, _gier, 0));
        // Ganz nah schaut man auf Augenhöhe, nicht auf den Boden
        var ort = _blick + Vector3.Up * Mathf.Min(1.5f, _abstand * 0.2f) + drehung.Z * _abstand;
        ort.Y = Mathf.Max(ort.Y, _boden(ort.X, ort.Z) + UeberBoden);
        GlobalTransform = new Transform3D(drehung, ort);
        // Weit weg darf die nahe Grenze größer sein, das hält ferne Flächen ruhig
        Near = Mathf.Clamp(_abstand * 0.02f, 0.1f, 5);
        Far = 70000;
    }
}
