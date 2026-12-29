using System;
using Godot;
using Portsim.Simulation;

namespace Portsim.Bild;

/// <summary>Die Simulation rechnet in Millimetern ab der Südwestecke, das Bild in Metern ab der Kartenmitte. Norden ist -Z.</summary>
internal static class Umrechnung
{
    private const int Kaiplatte = 12_000;

    public static float Halbe(this Karte k) => k.Groesse / 2000f;
    public static Vector3 Ort(this Karte k, long x, long y, float hoehe) => new(x / 1000f - k.Halbe(), hoehe, k.Halbe() - y / 1000f);
    public static Vector3 Ort(this Karte k, (int X, int Y) p, float hoehe) => k.Ort(p.X, p.Y, hoehe);

    /// <summary>Aus dem Bild zurück auf die Karte, in ganzen Millimetern.</summary>
    public static (int X, int Y) Stelle(this Karte k, Vector3 o) => (Mathf.RoundToInt((o.X + k.Halbe()) * 1000), Mathf.RoundToInt((k.Halbe() - o.Z) * 1000));

    /// <summary>Drehung eines Koordinatenkreuzes: Was im Bild nach Osten zeigt, zeigt danach in seine x-Richtung.</summary>
    public static float Winkel(this Achse a) => Mathf.Atan2(a.Ey, a.Ex);
    public static Quaternion Dreh(this Achse a) => new(Vector3.Up, a.Winkel());

    /// <summary>Oberfläche an einer Bildstelle: Land oder Wasserspiegel, auch außerhalb der Karte.</summary>
    public static float Oberflaeche(this Karte k, float x, float z) => Mathf.Max(0, Boden(k, x, z));

    public static float Boden(this Karte k, float x, float z)
    {
        long mx = (long)((x + k.Halbe()) * 1000), my = (long)((k.Halbe() - z) * 1000);
        bool innen = mx >= 0 && my >= 0 && mx <= k.Groesse && my <= k.Groesse;
        return (innen ? k.Hoehe((int)mx, (int)my) : k.NatuerlicheHoehe(mx, my)) / 1000f;
    }

    /// <summary>Worauf man an dieser Stelle steht. Auf der Kaimauer trägt die Platte, darunter fällt das Gelände schon ab.</summary>
    public static Vector3 Grund(this Karte k, Hafenplan plan, long x, long y, float ueber = 0)
    {
        var o = k.Ort(x, y, 0);
        foreach (var kai in plan.Kais)
        {
            var (laengs, quer) = kai.Achse.Hier(x - kai.Von.X, y - kai.Von.Y);
            // Hinter einer Ecke reicht die Platte ein Stück über das Ende hinaus
            int ecke = Array.Exists(plan.Kais, n => n.Werk == kai.Werk && n != kai) ? Math.Min(quer, 5_000) : 0;
            if (laengs >= -ecke && laengs <= kai.Laenge + ecke && quer >= 0 && quer < Kaiplatte) return o with { Y = Hafen.Kaihoehe / 1000f + ueber };
        }
        return o with { Y = k.Boden(o.X, o.Z) + ueber };
    }
}
