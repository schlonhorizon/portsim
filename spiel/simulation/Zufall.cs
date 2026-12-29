namespace Portsim.Simulation;

/// <summary>Eigener Zufall mit festem Startwert. Steht im Zustand, deshalb ergibt derselbe Anfang immer dieselbe Folge.</summary>
public sealed class Zufall
{
    private long _stand;

    internal Zufall(long startwert) => _stand = startwert;

    /// <summary>Eine ganze Zahl von 0 bis unter grenze.</summary>
    internal int Unter(int grenze)
    {
        ulong z = unchecked((ulong)(_stand += unchecked((long)0x9E3779B97F4A7C15UL)));
        z = unchecked((z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL);
        z = unchecked((z ^ (z >> 27)) * 0x94D049BB133111EBUL);
        return (int)((z ^ (z >> 31)) % (ulong)grenze);
    }

    internal int Zwischen(int von, int bis) => von + Unter(bis - von + 1);

    internal void Zustand(Ablage a) => a.Wert(ref _stand);
}
