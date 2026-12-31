using System;
using Godot;

namespace Portsim.Modelle;

/// <summary>Freie Kamera um einen Blickpunkt, bedient sich wie im Spiel.</summary>
public partial class Kamera : Camera3D
{
    private Vector3 _blick, _blickZiel;
    private float _abstand, _abstandZiel, _gier, _gierZiel, _neigung, _neigungZiel;

    public float Abstand => _abstand;
    public bool Gesperrt { get; set; }
    /// <summary>So schnell schieben die Tasten mindestens, in Metern je Sekunde, auch ganz nah am Boden.</summary>
    public float MindestTempo { get; set; } = 40;

    public override void _Ready()
    {
        Fov = 45;
        Near = 0.15f;
        Far = 6000;
    }

    /// <summary>Gier und Neigung in Grad. Gier 0 blickt nach Norden, also vom Wasser aufs Land.</summary>
    public void Stelle(Vector3 blick, float abstand, float gier, float neigung, bool sofort)
    {
        (_blickZiel, _abstandZiel, _neigungZiel) = (blick, abstand, Mathf.DegToRad(neigung));
        float g = Mathf.DegToRad(gier);
        _gierZiel = _gier + Mathf.Wrap(g - _gier, -Mathf.Pi, Mathf.Pi);
        if (!sofort) return;
        (_blick, _abstand, _gier, _neigung) = (_blickZiel, _abstandZiel, _gierZiel, _neigungZiel);
        Setze();
    }

    public string Wo => $"new({_blickZiel.X:0.0}f, {_blickZiel.Y:0.0}f, {_blickZiel.Z:0.0}f), {_abstandZiel:0.0}f, {Mathf.RadToDeg(_gierZiel):0}, {Mathf.RadToDeg(_neigungZiel):0}";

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
            if (taste.ButtonIndex == MouseButton.WheelUp) Zoome(1 / 1.15f, taste.Position);
            if (taste.ButtonIndex == MouseButton.WheelDown) Zoome(1.15f, taste.Position);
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
            if ((zug.ButtonMask & MouseButtonMask.Right) != 0)
            {
                _gierZiel -= zug.Relative.X * 0.005f;
                _neigungZiel = Mathf.Clamp(_neigungZiel + zug.Relative.Y * 0.004f, -0.5f, 1.54f);
            }
            else if ((zug.ButtonMask & (MouseButtonMask.Middle | MouseButtonMask.Left)) != 0)
            {
                float jePixel = 2 * _abstandZiel * Mathf.Tan(Mathf.DegToRad(Fov / 2)) / GetViewport().GetVisibleRect().Size.Y;
                Schiebe(-zug.Relative.X * jePixel, zug.Relative.Y * jePixel / Mathf.Max(0.35f, Mathf.Sin(_neigung)));
            }
        }
    }

    private void Zoome(float faktor, Vector2 zeiger)
    {
        float neu = Mathf.Clamp(_abstandZiel * faktor, 2.2f, 750);
        faktor = neu / _abstandZiel;
        // Auf die Stelle unter dem Zeiger zu
        Vector3 von = ProjectRayOrigin(zeiger), nach = ProjectRayNormal(zeiger);
        if (nach.Y < -0.05f)
        {
            float t = (_blickZiel.Y - von.Y) / nach.Y;
            if (t > 0 && t < 900) _blickZiel += (von + nach * t - _blickZiel) * (1 - faktor);
        }
        _abstandZiel = neu;
        Begrenze();
    }

    private void Schiebe(float rechts, float vor)
    {
        var r = new Vector3(Mathf.Cos(_gierZiel), 0, -Mathf.Sin(_gierZiel));
        var v = new Vector3(-Mathf.Sin(_gierZiel), 0, -Mathf.Cos(_gierZiel));
        _blickZiel += r * rechts + v * vor;
        Begrenze();
    }

    private void Begrenze() => _blickZiel = new Vector3(Mathf.Clamp(_blickZiel.X, -190, 420), Mathf.Clamp(_blickZiel.Y, 0, 90), Mathf.Clamp(_blickZiel.Z, -120, 90));

    public override void _Process(double delta)
    {
        float d = Mathf.Min((float)delta, 0.1f);
        if (!Gesperrt)
        {
            float Taste(Key a, Key b) => (Input.IsPhysicalKeyPressed(a) || Input.IsPhysicalKeyPressed(b)) ? 1 : 0;
            float schnell = d * (Input.IsKeyPressed(Key.Shift) ? 2.5f : 1), tempo = Mathf.Max(MindestTempo, _abstandZiel * 0.9f) * schnell;
            float rechts = Taste(Key.D, Key.Right) - Taste(Key.A, Key.Left), vor = Taste(Key.W, Key.Up) - Taste(Key.S, Key.Down);
            if (rechts != 0 || vor != 0) Schiebe(rechts * tempo, vor * tempo);
            _gierZiel += (Taste(Key.Q, Key.Q) - Taste(Key.E, Key.E)) * 1.4f * d;
            _neigungZiel = Mathf.Clamp(_neigungZiel + (Taste(Key.R, Key.R) - Taste(Key.F, Key.F)) * 1.0f * d, -0.5f, 1.54f);
            float hoch = Taste(Key.Pageup, Key.Y) - Taste(Key.Pagedown, Key.X);
            if (hoch != 0) { _blickZiel.Y += hoch * _abstandZiel * 0.54f * schnell; Begrenze(); }
        }
        float k = 1 - Mathf.Exp(-12 * d);
        _blick = _blick.Lerp(_blickZiel, k);
        _abstand = Mathf.Lerp(_abstand, _abstandZiel, k);
        _gier = Mathf.Lerp(_gier, _gierZiel, k);
        _neigung = Mathf.Lerp(_neigung, _neigungZiel, k);
        Setze();
    }

    private void Setze()
    {
        var weg = new Vector3(Mathf.Sin(_gier) * Mathf.Cos(_neigung), Mathf.Sin(_neigung), Mathf.Cos(_gier) * Mathf.Cos(_neigung));
        var ort = _blick + weg * _abstand;
        // Nicht unter den Boden und nicht unter Wasser
        float grund = ort.Z > 0.5f ? Mass.Wasser + 0.8f : 0.35f;
        if (ort.Y < grund) ort.Y = grund;
        LookAtFromPosition(ort, _blick, Vector3.Up);
    }
}
