namespace Portsim.Modelle;

/// <summary>
/// Maße der Ecke in Metern. x läuft am Kai entlang nach Osten, z zeigt zum Wasser nach Süden. Die Kaikante liegt bei z = 0, der Boden bei y = 0.
/// </summary>
public static class Mass
{
    public const float West = -75, Ost = 75, Land = -65, WasserEnde = 35;   // 150 x 100 m
    public const float Wasser = -3.6f;            // R12: an der Columbuskaje liegen 3,0 bis 6,8 m Wand frei
    public const float Sohle = -17;
    public const float SchieneWasser = -3.5f;     // R12: mindestens 2,5 m bis zur Kante
    public const float Spur = 30.0f;              // R23, Abschnitt 4: dieselbe Spur für alle drei Brücken
    public const float SchieneLand = SchieneWasser - Spur;
    public const float KranX = -14;
    public const float SpurZ = -15.2f;            // Fahrspur, auf der die Zugmaschine steht
    public const float StapelX = -3, StapelZ = -49.2f; // vordere linke Ecke des Stapels
}
