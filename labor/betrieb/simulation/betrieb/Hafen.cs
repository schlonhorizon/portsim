using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

/// <summary>
/// Der Betriebskern. Schiffe bringen Ladung, Krane geben sie weiter, Fahrzeuge bringen sie ins Lager, Kunden holen sie ab.
/// Kennt keine Uhr, keine Threads und kein Bild. Gleicher Anfang und gleiche Befehle ergeben dasselbe Ergebnis.
/// Aufgeteilt in: Hafen (Zustand und Takt), Fahren, Umbau, Krane, Wegwahl, Lager, Geraete, Kunden, Bedarf, Warum, Befehle, Summe.
/// </summary>
public sealed partial class Hafen
{
    public const int TaktMs = 500, TakteJeStunde = 7200, TakteJeTag = 172_800;

    public Gelaende Gelaende { get; }
    public Inhalt Inhalt { get; }
    /// <summary>Die Werte, wie der Regler sie zuletzt gestellt hat.</summary>
    public int[] Werte { get; }
    public int W(Wert w) => Werte[(int)w];
    private int Takte(Wert w) => W(w) * 1000 / TaktMs;

    public Flaeche Flaeche { get; private set; }
    public Netz Netz { get; private set; }
    public Felder Felder { get; }
    public long Takt { get; private set; }
    /// <summary>Minuten, um die die Tageszeit verschoben ist.</summary>
    public int Zeitversatz { get; private set; }
    public int Tagesminute => (int)((Takt / 120 + Zeitversatz) % 1440);

    /// <summary>Alles Gebaute und Geplante, nach Nummer.</summary>
    public List<Anlage> Anlagen { get; } = [];
    public List<Fahrzeug> Fahrzeuge { get; } = [];
    public List<Schiff> Schiffe { get; } = [];
    public List<Container> Container { get; } = [];
    public List<Linie> Linien { get; } = [];
    public List<Abholung> Draussen { get; } = [];
    public Zaehler Zaehler { get; } = new();

    // Buch über die Ladung, je Ware in Stück oder kg: was hereinkam, was hinausging, und was das Testwerkzeug dazugab oder wegnahm
    public long[] Angekommen { get; }
    public long[] Abgefahren { get; }
    public long[] VomWerkzeug { get; }

    private readonly ILaeufer _laeufer;
    private readonly IHintergrund _hintergrund;
    private readonly Nummern _nummern = new();
    private readonly Zufall _zufall;
    private int _naechsteAnlage = 1, _naechstesSchiff = 1, _naechsterContainer = 1;

    public Hafen(Gelaende g, IEnumerable<Bauteil> teile, Inhalt inhalt, ILaeufer laeufer, IHintergrund hintergrund, long startwert)
    {
        (Gelaende, Inhalt, _laeufer, _hintergrund) = (g, inhalt, laeufer, hintergrund);
        Werte = (int[])inhalt.Werte.Clone();
        _zufall = new Zufall(startwert);
        int waren = inhalt.Waren.Length;
        (Angekommen, Abgefahren, VomWerkzeug) = (new long[waren], new long[waren], new long[waren]);
        var werke = new List<Bauwerk> { Bauwerk.Hindernis(_nummern.Werk(), g.Rand) };
        foreach (var t in teile)
        {
            if (Muster.Mangel(t) is { } mangel) throw new ArgumentException($"{t.Name}: {mangel}");
            var a = Neu(t);
            a.Werk = Muster.Stelle(t, _nummern.Werk(), _nummern.Platz);
            a.Phase = Anlagenphase.Steht;
            foreach (var w in werke) foreach (var r in a.Werk.Umrisse) foreach (var q in w.Umrisse) if (w != werke[0] && r.Trifft(q, 0)) throw new ArgumentException($"{t.Name} überdeckt etwas");
            werke.Add(a.Werk);
            _naechsteAnlage = Math.Max(_naechsteAnlage, t.Nr + 1);
        }
        Flaeche = Flaeche.Neu(g.Name, g.Breite, g.Hoehe, werke, laeufer);
        Netz = Netz.Baue(Flaeche, laeufer);
        if (Netz.Offen > 0) Netz = Netz.Bessere(laeufer);
        _bauer = new Wegbauer(Flaeche.Spalten * Flaeche.Zeilen);
        Felder = new Felder(this);
        foreach (var w in werke) Feste.AddRange(w.Fest);
        Ordne();
    }

    private Anlage Neu(Bauteil t)
    {
        Anlage a = t.Art switch
        {
            Teilart.StaplerLager or Teilart.PortalLager => new Lager { Teil = t },
            Teilart.Halde => new Halde { Teil = t },
            Teilart.Containerkran or Teilart.Greiferkran => new Kran { Teil = t, X = t.X - Zahl.Mal(Kranmass.Mitte, Zahl.Sin(t.Richtung)), Y = t.Y + Zahl.Mal(Kranmass.Mitte, Zahl.Cos(t.Richtung)) },
            _ => new Anlage { Teil = t },
        };
        int i = Anlagen.Count;
        while (i > 0 && Anlagen[i - 1].Nr > t.Nr) i--;
        if (i > 0 && Anlagen[i - 1].Nr == t.Nr) throw new ArgumentException("Nummer doppelt: " + t.Nr);
        Anlagen.Insert(i, a);
        return a;
    }

    public Anlage? Anlage(int nr) { foreach (var a in Anlagen) if (a.Nr == nr) return a; return null; }
    public Kran? Kran(int nr) => Anlage(nr) as Kran;
    private Anlage? AnlageVon(int werk) { foreach (var a in Anlagen) if (a.Werk != null && a.Werk.Nummer == werk) return a; return null; }
    /// <summary>Das Bauteil, zu dem ein Halteplatz gehört.</summary>
    public Anlage? AnlageAm(int platz) => AnlageVon(Flaeche.Platz(platz).Werk);
    public Ware Ware(int nr) => Inhalt.Waren[nr];
    public bool Stueck(int ware) => Inhalt.Waren[ware].Stueck;

    /// <summary>Stellt nach jedem Umbau neu zusammen, wer wo halten kann und wie weit es ist.</summary>
    private void Ordne()
    {
        _einfahrten.Clear();
        _ausfahrten.Clear();
        _warteplaetze.Clear();
        foreach (var a in Anlagen)
        {
            a.Plaetze.Clear();
            if (a.Werk == null) continue;
            a.Plaetze.AddRange(a.Werk.Plaetze);
            foreach (var p in a.Plaetze)
                if (p.Art == Platzart.Einfahrt) _einfahrten.Add(p);
                else if (p.Art == Platzart.Ausfahrt) _ausfahrten.Add(p);
                else if (p.Art == Platzart.Stellplatz && p.Nimmt(Fahrzeugart.Lkw)) _warteplaetze.Add(p);
            if (a is Lager l) Richte(l);
            if (a is Halde h) h.Kapazitaet = (int)((long)(h.Teil.Laenge / 100) * ((h.Teil.Tiefe - Muster.Ladeplatz) / 100) / 100 * W(Wert.HaldeKgJeQuadratmeter));
        }
        _entfernung.Clear();
        _machbar.Clear();
        ReserviereNeu();
    }

    private readonly List<Halteplatz> _einfahrten = [], _ausfahrten = [], _warteplaetze = [];

    // ---------------------------------------------------------------- Ein Takt

    /// <summary>Eine halbe Sekunde. Befehle für diesen Takt gehören davor.</summary>
    public void Schritt()
    {
        Takt++;
        Bauarbeit();
        Nachbessern();
        if (Takt % 60 == 0) Schleppe();
        Felder.Takt();
        for (int i = 0; i < Fahrzeuge.Count; i++)
        {
            var f = Fahrzeuge[i];
            if (f.Phase == Phase.Arbeitet && Takt >= f.FertigUm) Fertig(f);
            else if (f.Phase == Phase.InArbeit && f.FertigUm > 0 && Takt >= f.FertigUm) Abgekippt(f);
            if (f.Heim >= 0) { if (!f.Faehrt && f.Ort == f.Heim && f.Phase is Phase.Frei or Phase.Bereit) f.Daheim++; else f.Beschaeftigt++; }
        }
        if (Takt % 20 == 0) ReserviereNeu();
        foreach (var a in Anlagen) if (a is Kran k) Kranschritt(k);
        Kundenschritt();
        if (Takt % 4 == 0 && _stelle >= _reihe.Count) Reihe();
        Verteile();
        if (Takt % 20 == 0) Einlass();
    }
}
