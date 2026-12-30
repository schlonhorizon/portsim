using System;
using System.IO;

namespace Portsim.Simulation;

/// <summary>Was sich bauen lässt. Neue Arten nur hinten anfügen: Die Nummern stehen in Spielständen.</summary>
public enum Werkart { Strasse = 1, Kaimauer, Terminal, Containerlager, Halde, Abstellplatz, Stellplaetze, Kran, Zugmaschine, Stapler, Tor, Licht, Gebaeude, Parkplatz }

/// <summary>Das Gebaute passt nicht hierhin. Die Meldung ist für den Spieler gedacht.</summary>
public sealed class Baufehler(string grund, int werk = 0) : Exception(grund)
{
    /// <summary>Nummer des Bauwerks, das im Weg ist, sonst 0.</summary>
    public int Werk => werk;
}

/// <summary>
/// Ein einzelnes Bauwerk, so wie es gebaut wurde. Alles andere, etwa Fahrspuren, Buchten und Halteplätze, leitet der <see cref="Hafenplan"/> daraus ab.
/// Ändert sich etwas, entsteht ein neues mit derselben Nummer.
/// </summary>
/// <param name="Nr">Bleibt gleich, solange es steht, und wird nie wieder vergeben.</param>
/// <param name="Zahlen">
/// Punkte und Angaben in mm. Bei Straße: Anfang, Ende, Einbahn, Tempo, Rang, fest vorgegeben, dazu bei Kurven zwei Griffe.
/// Kaimauer: Anfang, Ecken, Ende, das Wasser liegt rechts. Terminal: die Ecken gegen den Uhrzeigersinn.
/// Containerlager, Halde und Abstellplatz: Anfang und Ende auf der Straßenmitte, Seite (1 links, -1 rechts), dahinter Lagen und Reihen, Tiefe oder nichts. Beim Containerlager kommt zuletzt noch sein Koordinatenkreuz.
/// Parkplatz: Anfang und Ende auf dem Fahrweg davor, Seite, Plätze je Reihe, Reihen.
/// Stellplätze: der erste von Straße zu Straße, Schritt zum nächsten, Anzahl. Kran: Punkt auf der Kaikante, 1 für Greifer. Licht: Punkt, 1 für Laterne statt Mast. Alles andere: ein Punkt.
/// </param>
/// <param name="Abriss">Vorgemerkt: Es wird geleert und verschwindet dann.</param>
public sealed record Bauwerk(int Nr, Werkart Art, string Name, int[] Zahlen, bool Abriss = false)
{
    public (int X, int Y) Punkt(int i) => (Zahlen[2 * i], Zahlen[2 * i + 1]);

    public bool Gleich(Bauwerk b) => Nr == b.Nr && Art == b.Art && Name == b.Name && Abriss == b.Abriss && Zahlen.AsSpan().SequenceEqual(b.Zahlen);

    // Straße
    public bool Einbahn => Zahlen[4] != 0;
    public int Tempo => Zahlen[5];
    public int Rang => Zahlen[6];
    /// <summary>Gehört zur Karte und lässt sich nicht abreißen.</summary>
    public bool Fest => Art == Werkart.Strasse && Zahlen[7] != 0;
    public bool Kurve => Zahlen.Length > 8;

    // Lager und Abstellplatz
    public int Seite => Zahlen[4];
    public int Lagen => Zahlen[5];
    public int Tiefe => Zahlen[5];
    /// <summary>Containerreihen von der Straße nach hinten.</summary>
    public int Reihen => Zahlen.Length > 6 ? Zahlen[6] : Block.Reihen;

    /// <summary>Stellplätze nebeneinander und Reihen hintereinander.</summary>
    public int Parkplaetze => Zahlen[5];
    public int Parkreihen => Zahlen[6];

    public bool Greifer => Zahlen[2] != 0;
    public bool Laterne => Zahlen[2] != 0;

    /// <summary>Solange der Spieler keinen eigenen Namen vergibt, wird durchgezählt. Lagerblöcke bekommen Buchstaben.</summary>
    internal static string FreierName(System.Collections.Generic.IReadOnlyList<Bauwerk> werke, Werkart art, int[] zahlen)
    {
        for (int n = 1; ; n++)
        {
            string buchstabe = n <= 26 ? ((char)('A' + n - 1)).ToString() : $"{(char)('A' + (n - 1) / 26 - 1)}{(char)('A' + (n - 1) % 26)}";
            string name = art switch
            {
                Werkart.Strasse => $"Straße {n}", Werkart.Kaimauer => $"Kai {n}", Werkart.Terminal => $"Terminal {n}", Werkart.Containerlager => $"Block {buchstabe}", Werkart.Halde => $"Halde {n}",
                Werkart.Abstellplatz or Werkart.Stellplaetze => $"Abstellplatz {n}", Werkart.Kran => zahlen[2] != 0 ? $"Greiferkran {n}" : $"Mobilkran {n}", Werkart.Zugmaschine => $"Zugmaschine {n}", Werkart.Stapler => $"Reach Stacker {n}", Werkart.Tor => $"Tor {n}",
                Werkart.Parkplatz => $"Parkplatz {n}",
                Werkart.Licht => zahlen[2] != 0 ? $"Laterne {n}" : $"Lichtmast {n}", _ => $"Gebäude {n}",
            };
            bool frei = true;
            foreach (var b in werke) frei &= b.Name != name;
            if (frei) return name;
        }
    }

    internal static Bauwerk Lies(Ablage a)
    {
        int nr = 0, art = 0, abriss = 0;
        string name = "";
        var zahlen = new System.Collections.Generic.List<int>();
        a.Wert(ref nr);
        a.Wert(ref art);
        a.Text(ref name);
        a.Wert(ref abriss);
        a.Zahlen(zahlen);
        if (!Enum.IsDefined((Werkart)art)) throw new InvalidDataException("Unbekanntes Bauwerk");
        return new Bauwerk(nr, (Werkart)art, name, [.. zahlen], abriss != 0);
    }

    internal void Schreibe(Ablage a)
    {
        int nr = Nr, art = (int)Art, abriss = Abriss ? 1 : 0;
        string name = Name;
        a.Wert(ref nr);
        a.Wert(ref art);
        a.Text(ref name);
        a.Wert(ref abriss);
        a.Zahlen([.. Zahlen]);
    }
}
