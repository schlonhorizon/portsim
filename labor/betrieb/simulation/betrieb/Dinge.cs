using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

/// <summary>Wo ein Container gerade ist. Immer an genau einem Ort.</summary>
public enum Ort { Schiff, Kran, Boden, Fahrzeug, Stapel }

/// <summary>Ein Container. Er entsteht auf einem Schiff und verlässt den Hafen auf dem Lkw eines Kunden.</summary>
public sealed class Container
{
    public required int Nr { get; init; }
    public required int Ware { get; init; }
    public Ort Ort;
    /// <summary>Nummer des Schiffs, Krans, Fahrzeugs oder Halteplatzes.</summary>
    public int Bei;
    /// <summary>Im Stapel: welche Säule am Halteplatz und die wievielte Lage.</summary>
    public int Saeule, Lage;
    /// <summary>Das Lager, in dem er steht oder für das schon ein Platz freigehalten wird. -1 heißt: noch nicht entschieden.</summary>
    public int Lager = -1;
    /// <summary>Jemand ist schon beauftragt, ihn zu holen.</summary>
    public bool Vergeben;
    /// <summary>Takt, seit dem er an diesem Ort ist.</summary>
    public long Seit;
}

public enum Schiffsphase { Wartet, LegtAn, Entlaedt, LegtAb }

public sealed class Schiff
{
    public required int Nr { get; init; }
    public required string Name { get; init; }
    public required int Ware { get; init; }
    public required int Menge { get; init; }
    /// <summary>Nur dieser Kran, wenn der Spieler es so will.</summary>
    public required int Wunsch { get; init; }
    public required long Seit { get; init; }
    public Schiffsphase Phase;
    public int Kran = -1;
    public long FertigUm;
    /// <summary>Bei Schüttgut, was noch im Laderaum ist, in kg.</summary>
    public int Kg;
    /// <summary>Bei Containern, was noch an Bord ist. Der letzte ist der nächste.</summary>
    public List<Container> Container { get; } = [];
    public int Rest(bool stueck) => stueck ? Container.Count : Kg;
    /// <summary>Freigehaltener Platz je Lager, neu gerechnet, sobald sich etwas ändert.</summary>
    public List<(int Lager, int Menge)> Reserviert { get; } = [];
    /// <summary>So viel findet nirgends Platz.</summary>
    public int OhnePlatz;
}

/// <summary>Zustand eines Bauteils.</summary>
public enum Anlagenphase { Geplant, ImBau, Steht, WirdGeraeumt, WirdAbgerissen }

/// <summary>Ein Bauteil im Betrieb. Die Nummer bleibt auch, wenn das Bauwerk darunter ersetzt wird.</summary>
public class Anlage
{
    public required Bauteil Teil { get; set; }
    public int Nr => Teil.Nr;
    public string Name => Teil.Name;
    public Bauwerk? Werk;
    public Anlagenphase Phase;
    /// <summary>Beim Ersetzen: was danach hier steht.</summary>
    public Bauteil? Danach;
    /// <summary>Alles soll in andere Lager, auch ohne Abriss.</summary>
    public bool Raeumt;
    public bool Steht => Phase is Anlagenphase.Steht or Anlagenphase.WirdGeraeumt && Werk != null;
    /// <summary>Halteplätze nach Art, in der Reihenfolge ihrer Nummern.</summary>
    public List<Halteplatz> Plaetze { get; } = [];
}

/// <summary>Woran ein Kran wartet, für die Messung.</summary>
public enum Wartet { Nicht, Fahrzeuge, Platz, Kunde, Ausleger }

public enum Kranphase { Frei, Greift, Haelt, SetztAb }

/// <summary>Wohin der Kran gerade abgibt.</summary>
public enum Wegart { Keiner, Direkt, Zugmaschine, Boden, Mulde, Kunde }

public sealed class Kran : Anlage
{
    public bool Greifer => Teil.Art == Teilart.Greiferkran;
    public int X, Y;
    public Schiff? Schiff;
    public Kranphase Zustand;
    public long FertigUm;
    /// <summary>Was am Haken hängt.</summary>
    public Container? Container;
    public int Kg, Ware = -1;
    public Wahl Wahl;
    /// <summary>Wohin der Ausleger beim Absetzen zeigt.</summary>
    public int ZielX, ZielY, ZielFahrzeug = -1, ZielPlatz = -1;
    public Grund Grund;
    // Messung, seit dem letzten Umbau an der Kette
    public long Arbeit, Bewegungen, Schiffe;
    public long[] Gewartet { get; } = new long[5];
    /// <summary>Dasselbe nur für das laufende Schiff und das davor.</summary>
    public int AnteilZuletzt = -1;
    public long ArbeitSchiff, WarteSchiff;
}

/// <summary>Containerlager. Jeder Halteplatz hat davor oder darunter seine eigenen Säulen.</summary>
public sealed class Lager : Anlage
{
    public bool Portal => Teil.Art == Teilart.PortalLager;
    public bool Annahme = true;
    /// <summary>Beim Ersetzen: Das neue Lager nimmt wieder an, auch wenn die Annahme vorher gestoppt war.</summary>
    public bool DanachAnnehmen;
    /// <summary>Container im Stapel und solche, für die schon Platz freigehalten wird, weil sie unterwegs sind.</summary>
    public int Bestand, Unterwegs, Kapazitaet, Saeulen;
    public int Hoehe;
    /// <summary>Stapel je Halteplatz: Säule für Säule von unten nach oben.</summary>
    public Dictionary<int, List<Container>[]> Stapel { get; } = [];
    /// <summary>Halteplätze der Stapel in fester Reihenfolge.</summary>
    public List<Halteplatz> Felder { get; } = [];
}

public sealed class Halde : Anlage
{
    public bool Annahme = true;
    public int Ware = -1;
    /// <summary>In kg. Unterwegs ist, was Fahrzeuge schon für diese Halde geladen haben. Zugesagt ist, was Kunden abholen kommen.</summary>
    public int Kg, Unterwegs, Zugesagt, Kapazitaet;
    /// <summary>Für dieses Gut wird gerade Platz freigehalten.</summary>
    public int ReserviertFuer = -1;
}

/// <summary>Das Ergebnis der Wegwahl für einen Kran, mit einem Satz als Begründung.</summary>
public readonly record struct Wahl(Wegart Art, int Ziel, Grund Satz);

public readonly record struct Linie(int Kran, int Ziel, Stellung Stellung);

/// <summary>Ein Kunde, dessen Lkw noch auf der Straße steht.</summary>
public sealed class Abholung
{
    public required int Ware { get; init; }
    public required long Seit { get; init; }
}

public enum Phase
{
    Frei,
    /// <summary>Leer zum Kran und dort auf Ladung warten.</summary>
    ZumKran, AmKran,
    /// <summary>Beladen zum Lager und dort aufs Abladen warten.</summary>
    ZumLager, AmLager,
    /// <summary>Leer zum Lager oder zur Halde und dort aufs Beladen warten.</summary>
    ZurLadung, AnLadung,
    /// <summary>Ein Kran oder Gerät arbeitet gerade an ihm.</summary>
    InArbeit,
    Hinaus,
    // Geräte
    Anfahrt, Arbeitet, Bereit,
}

public sealed class Fahrzeug
{
    public required int Nummer { get; init; }
    public required Fahrzeugart Art { get; init; }
    /// <summary>Die wievielte ihrer Art, für den Namen.</summary>
    public required int Kennung { get; init; }
    public string Name => Art.Name + " " + Kennung;
    /// <summary>Der Halteplatz, auf dem es steht oder auf den es zufährt.</summary>
    public int Ort;
    public int Von;
    public Phase Phase;
    public bool Faehrt;
    /// <summary>Stammplatz. Kunden haben keinen.</summary>
    public int Heim = -1;
    /// <summary>Soll verkauft werden, sobald es frei auf seinem Stammplatz steht.</summary>
    public bool Verkauft;

    // Ladung und Auftrag
    public Container? Container;
    /// <summary>Diesen Container soll es holen.</summary>
    public Container? Holt;
    public int Kg, Ware = -1;
    /// <summary>Kunden: was sie abholen wollen. Und wie viel Schüttgut an der Halde für dieses Fahrzeug zugesagt ist.</summary>
    public int Will = -1, Zusage;
    /// <summary>Kran oder Lager, zu dem es soll. Beim Räumen steht in Quelle, woher.</summary>
    public int Ziel = -1, Quelle = -1;
    /// <summary>Geräte: das bediente Fahrzeug. Fahrzeuge: das Gerät, das kommt.</summary>
    public int Partner = -1;
    /// <summary>Geräte: der wievielte Schritt des Auftrags. Beim Radlader auch die Ladestelle.</summary>
    public int Schrittnr, Stelle;
    /// <summary>Portalhubwagen: Darüber darf er fahren. Ein Fahrzeug oder ein Container am Boden.</summary>
    public int Ueber = -1;
    /// <summary>Dasselbe für den Platz, von dem es gerade kommt.</summary>
    public int UeberVon = -1;

    /// <summary>Takt, seit dem es ohne Bedienung steht.</summary>
    public long StehtSeit;
    /// <summary>Seit wann es ohne Unterbrechung eingeschlossen ist. -1, wenn es wegkommt.</summary>
    public long FestSeit = -1;
    /// <summary>Takt, seit dem es auf seinen nächsten Auftrag oder Platz wartet. Danach richtet sich die Reihenfolge.</summary>
    public long WartetSeit;
    public long FertigUm, WiederUm;
    /// <summary>Geräte: Bis dahin gibt es keinen neuen Auftrag, damit es erst einmal den Weg frei macht.</summary>
    public long PauseBis;
    /// <summary>Warum es zuletzt nicht losging.</summary>
    public Grund Grund;

    public Weg? Weg;
    public int Schritt, Mm, Tempo;
    public Lage Lage;
    internal long Beginn;
    internal int[] An = [], Ab = [];
    internal byte[] Stufe = [];
    /// <summary>Für die Aufzeichnung: Zeitplan und Beginn der laufenden Fahrt.</summary>
    public (long Beginn, int[] An, int[] Ab, byte[] Stufe) Plan => (Beginn, An, Ab, Stufe);

    // Messung: Takte mit und ohne Auftrag
    public long Beschaeftigt, Daheim;
}

/// <summary>Zähler für den Bericht. Sie beeinflussen nichts.</summary>
public sealed class Zaehler
{
    public long Fahrten, KeinPlan, Geschleppt, Umbauten, Nachgebessert, Umgestapelt, Schiffe, LkwBeladen, Leer, Umgeleitet, Schaufeln, Verkeilt;
}

/// <summary>Rechnet etwas nebenher. Die Simulation kennt keine Threads, das Programm reicht ihr so etwas herein.</summary>
public interface IHintergrund
{
    void Starte(Action arbeit, bool nachbessern = false);
    /// <summary>Kehrt zurück, wenn die Arbeit fertig ist.</summary>
    void Warte();
}

/// <summary>Rechnet sofort. Für Prüfungen.</summary>
public sealed class Sofort : IHintergrund
{
    public void Starte(Action arbeit, bool nachbessern = false) => arbeit();
    public void Warte() { }
}
