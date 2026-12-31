using System;
using System.Collections.Generic;

namespace Portsim.Betrieb.Programm;

/// <summary>Setzt Bauteile in Metern zusammen.</summary>
internal sealed class Plan(string name, int breite, int hoehe, params int[] zufahrten)
{
    public readonly List<Bauteil> Teile = [];
    public int Setze(Teilart art, string was, int x, int y, int grad, int laenge, int tiefe, int wert = 0)
    {
        Teile.Add(new Bauteil(Teile.Count + 1, art, was, x * 1000, y * 1000, (int)((long)grad * Zahl.Voll / 360) & 65535, laenge * 1000, tiefe * 1000, wert));
        return Teile.Count;
    }
    public int Park(string was, int art, int anzahl, int x, int y, int grad = 0)
    {
        var (l, t) = Muster.Parkumriss(art, anzahl);
        Teile.Add(new Bauteil(Teile.Count + 1, Teilart.Parkplatz, was, x * 1000, y * 1000, (int)((long)grad * Zahl.Voll / 360) & 65535, l, t, art));
        return Teile.Count;
    }
    public int Tor(string was, int x) => Setze(Teilart.Zufahrt, was, x, hoehe, 270, 14, 14);
    public Start Fertig(long startwert = 1) => new(name, breite * 1000, hoehe * 1000, Array.ConvertAll(zufahrten, x => x * 1000), [.. Teile], startwert);
}
