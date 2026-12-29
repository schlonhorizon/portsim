using Godot;
using Portsim.Simulation;

namespace Portsim.Bild;

/// <summary>Die Simulation rechnet in Millimetern ab der Südwestecke, das Bild in Metern ab der Kartenmitte. Norden ist -Z.</summary>
internal static class Umrechnung
{
    public static float Halbe(this Karte k) => k.Groesse / 2000f;
    public static Vector3 Ort(this Karte k, long x, long y, float hoehe) => new(x / 1000f - k.Halbe(), hoehe, k.Halbe() - y / 1000f);

    /// <summary>Oberfläche an einer Bildstelle: Land oder Wasserspiegel, auch außerhalb der Karte.</summary>
    public static float Oberflaeche(this Karte k, float x, float z) => Mathf.Max(0, Boden(k, x, z));

    public static float Boden(this Karte k, float x, float z)
    {
        long mx = (long)((x + k.Halbe()) * 1000), my = (long)((k.Halbe() - z) * 1000);
        bool innen = mx >= 0 && my >= 0 && mx <= k.Groesse && my <= k.Groesse;
        return (innen ? k.Hoehe((int)mx, (int)my) : k.NatuerlicheHoehe(mx, my)) / 1000f;
    }
}
