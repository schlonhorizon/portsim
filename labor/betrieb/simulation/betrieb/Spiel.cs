using System.Collections.Generic;

namespace Portsim.Betrieb;

/// <summary>Eine Ausgangslage. Zusammen mit den Befehlen reicht sie, um jeden späteren Augenblick wieder herzustellen.</summary>
public sealed record Start(string Name, int Breite, int Hoehe, int[] Zufahrten, Bauteil[] Teile, long Startwert);

/// <summary>
/// Ein laufender Hafen mit Protokoll. Laden heißt: von vorn nachspielen. Das ist genau, und eine gemerkte Situation enthält gleich ihren Weg dorthin.
/// </summary>
public sealed class Spiel
{
    public Start Start { get; }
    public Inhalt Inhalt { get; }
    public Hafen Hafen { get; }
    /// <summary>Nur angenommene Befehle. Ein abgelehnter hat nichts geändert.</summary>
    public List<Befehl> Protokoll { get; } = [];

    public Spiel(Start start, Inhalt inhalt, ILaeufer laeufer, IHintergrund hintergrund)
    {
        (Start, Inhalt) = (start, inhalt);
        Hafen = new Hafen(Gelaende.MitKaiUnten(start.Name, start.Breite, start.Hoehe, start.Zufahrten), start.Teile, inhalt, laeufer, hintergrund, start.Startwert);
    }

    /// <summary>Gilt sofort, also vor dem nächsten Takt.</summary>
    public Antwort Tue(Befehlsart art, string text, params int[] zahlen)
    {
        var b = new Befehl(Hafen.Takt, art, zahlen, text);
        var a = Hafen.Tue(b);
        if (a.Ja) Protokoll.Add(b);
        return a;
    }
    public Antwort Tue(Befehlsart art, params int[] zahlen) => Tue(art, "", zahlen);

    public static Spiel Lade(Start start, Inhalt inhalt, IReadOnlyList<Befehl> befehle, long bis, ILaeufer laeufer, IHintergrund hintergrund)
    {
        var s = new Spiel(start, inhalt, laeufer, hintergrund);
        for (int i = 0; ;)
        {
            while (i < befehle.Count && befehle[i].Takt == s.Hafen.Takt) { s.Hafen.Tue(befehle[i]); s.Protokoll.Add(befehle[i++]); }
            if (s.Hafen.Takt >= bis) return s;
            s.Hafen.Schritt();
        }
    }
}
