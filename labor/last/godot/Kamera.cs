using System;
using Godot;

namespace Portsim.Modelle;

/// <summary>Freie Kamera über dem ganzen Hafen. Blickpunkt, Abstand, Gier und Neigung in Grad wie in labor/modelle.</summary>
public partial class Kamera : Camera3D
{
    public Vector3 Blick; public float Abstand = 500, Gier = 30, Neigung = 25;
    /// <summary>Während Messung und Flug stellt das Programm die Kamera, dann reagiert sie auf nichts.</summary>
    public bool Gesperrt;

    public override void _Ready() { Fov = 50; Near = 0.3f; Far = 24000; }

    public void Stelle(Vector3 blick, float abstand, float gier, float neigung) { (Blick, Abstand, Gier, Neigung) = (blick, abstand, gier, neigung); Setze(); }

    public static Vector3 Versatz(float abstand, float gier, float neigung) { float g = Mathf.DegToRad(gier), n = Mathf.DegToRad(neigung); return new Vector3(MathF.Sin(g) * MathF.Cos(n), MathF.Sin(n), MathF.Cos(g) * MathF.Cos(n)) * abstand; }

    private void Setze()
    {
        var o = Blick + Versatz(Abstand, Gier, Neigung); o.Y = MathF.Max(o.Y, 1.6f);
        LookAtFromPosition(o, Blick, MathF.Abs(Neigung) > 88 ? new Vector3(-MathF.Sin(Mathf.DegToRad(Gier)), 0, -MathF.Cos(Mathf.DegToRad(Gier))) : Vector3.Up);
        Near = Mathf.Clamp(o.Y / 60, 0.3f, 4);
    }

    /// <summary>Frei gesetzt, für den Flug.</summary>
    public void Frei(Vector3 ort, Vector3 nach) { LookAtFromPosition(ort, nach, Vector3.Up); Near = Mathf.Clamp(ort.Y / 60, 0.3f, 4); }

    public override void _Process(double delta)
    {
        if (Gesperrt) return;
        var w = Vector2.Zero;
        if (Input.IsPhysicalKeyPressed(Key.W)) w.Y -= 1; if (Input.IsPhysicalKeyPressed(Key.S)) w.Y += 1; if (Input.IsPhysicalKeyPressed(Key.A)) w.X -= 1; if (Input.IsPhysicalKeyPressed(Key.D)) w.X += 1;
        if (w == Vector2.Zero && !_dreht) return;
        float g = Mathf.DegToRad(Gier), v = MathF.Max(12, Abstand * 0.9f) * (float)delta;
        Blick += (new Vector3(MathF.Cos(g), 0, -MathF.Sin(g)) * w.X + new Vector3(MathF.Sin(g), 0, MathF.Cos(g)) * w.Y) * v; Setze();
    }

    private bool _dreht;
    public override void _UnhandledInput(InputEvent e)
    {
        if (Gesperrt) return;
        if (e is InputEventMouseButton b)
        {
            if (b.ButtonIndex == MouseButton.Right) _dreht = b.Pressed;
            if (b.Pressed && b.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown) { Abstand = Mathf.Clamp(Abstand * (b.ButtonIndex == MouseButton.WheelUp ? 0.88f : 1.14f), 4, 5000); Setze(); }
        }
        if (e is InputEventMouseMotion m && _dreht) { Gier -= m.Relative.X * 0.22f; Neigung = Mathf.Clamp(Neigung + m.Relative.Y * 0.18f, 1, 89); Setze(); }
    }
}
