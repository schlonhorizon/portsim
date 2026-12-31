namespace Portsim.Modelle;

/// <summary>Raster des Containerstapels: vier Buchten zu 40 Fuß längs zum Kai, sechs Reihen tief.</summary>
public static partial class Stapel
{
    public const int Buchten = 4, Reihen = 6, Lagen = 5;
    public const float Reihenabstand = 2.60f, Buchtabstand = 12.75f;
    public static float BuchtX(int b) => Mass.StapelX + 6.1f + b * Buchtabstand;
    public static float ReiheZ(int r) => Mass.StapelZ - (r + 0.5f) * Reihenabstand + 0.06f;
}
