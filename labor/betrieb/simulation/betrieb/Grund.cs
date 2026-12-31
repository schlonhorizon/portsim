namespace Portsim.Betrieb;

/// <summary>Weshalb jemand wartet oder ein Weg nicht geht. A, B und C sind Nummern, der Satz dazu entsteht erst beim Fragen (Hafen.Text).</summary>
public enum Grundart
{
    Keiner,
    // Fahrzeuge
    KeinAuftrag, FaehrtHeim, WirdBeladen, WirdEntladen, WartetAufKran, KranplatzBesetzt, KranHatNichts, LagerplatzBesetzt, LadeplatzBesetzt, StapelVoll,
    WartetAufGeraet, KeinGeraet, WegVersperrt, WuerdeEinsperren, SpaeterFrei, KeinWeg, PlatzFreigehalten, Vorfahrt, KeinLagerFrei, HeimBesetzt, AusfahrtBesetzt, Arbeitet, WirdVerkauft, NachbarIstDran, GeraetKommtNicht, HeimwegFehlt,
    // Krane
    KeinSchiff, SchiffLegtAn, SchiffLegtAb, KranArbeitet, WartetAufFahrzeug, BodenVoll, KranWartetAufKunde, AuslegerImWeg, KeinZiel, WirdAbgerissen,
    // Wege vom Kran, erst weshalb sie nicht gehen
    Gesperrt, FalscheSorte, BrauchtStrom, BrauchtDach, NimmtNichts, WirdGeraeumt, ImBau, Voll, FehltGeraet, FehltGeraetFuer, PasstNicht, KeinKundeDa, NichtDirekt, NurContainer, NurSchuettgut,
    // dann weshalb einer gewählt wurde
    Bevorzugt, KundeWartet, InReichweite, KuerzesterWeg, EinzigerWeg, Stattdessen,
    // Schiffe und Kunden
    KeinLiegeplatz, WirdEntladenVon, KeinPlatzFuerLadung, NichtsAbzuholen, HofVoll, EinfahrtBesetzt, KeineZufahrt,
}

public readonly record struct Grund(Grundart Art, int A = -1, int B = -1, int C = -1)
{
    public bool Leer => Art == Grundart.Keiner;
}
