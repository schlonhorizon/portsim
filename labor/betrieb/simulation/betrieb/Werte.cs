using System;

namespace Portsim.Betrieb;

/// <summary>Alle Zahlen des Betriebs. Sie stehen mit Quelle in inhalte/werte.json und lassen sich beim Spielen über den Regler ändern.</summary>
public enum Wert
{
    // Kran
    ContainerkranSekunden, GreiferkranSekunden, GreiferKg, AnlegenSekunden, AblegenSekunden, AuslegerAbstand,
    // Lager
    StapelhoeheStapler, StapelhoehePortal, FuellgradProzent, HaldeKgJeQuadratmeter,
    // Geräte
    StaplerSekunden, StaplerUmstapeln, PortalGreifen, PortalAbsetzen, PortalUmstapeln,
    SchaufelKg, SchaufelnSekunden, KippenSekunden, MuldeKg, AbkippenSekunden, KipperKg,
    // Kunden
    AbholungContainerJeStunde, AbholungTonnenJeStunde, LkwHoechstens,
    // Bedarf nach VERFAHREN.md, Abschnitt 5
    BedarfContainerJeStunde, BedarfTonnenJeStunde, BedarfZugSekunden, BedarfZugJe100Meter, BedarfStaplerJeStunde, BedarfUmstapelnProzent,
    BedarfPortalSekunden, BedarfPortalJe100Meter, BedarfMuldeSekunden, BedarfMuldeJe100Meter, BedarfRadladerTonnen, BedarfReserveAb, BedarfReserveProzent,
    // Meldungen
    MessenAbSchiff, WarteanteilMelden, LeerlaufMelden,
    // Wegwahl
    VorrangLkwKunde, VorrangReichweite,
}

/// <summary>Was eine Ware von einem Lager verlangt. Neue Waren sind nur neue Zeilen in inhalte/waren.json.</summary>
public sealed record Ware(string Name, bool Stueck, bool BrauchtStrom, bool Trocken, bool DirektInLkw);

/// <summary>Zahlen und Waren aus den Dateien. Die Simulation liest selbst keine Dateien.</summary>
public sealed class Inhalt(int[] werte, Ware[] waren)
{
    public int[] Werte { get; } = werte.Length == Enum.GetValues<Wert>().Length ? werte : throw new ArgumentException("Es fehlen Werte");
    public Ware[] Waren { get; } = waren;
}
