using System;
using System.Collections.Generic;
using System.IO;

namespace Portsim.Simulation;

/// <summary>Der ganze Hafen. Weiß nichts von Bild, Kamera oder Tempostufe und kennt nur Takte und Befehle.</summary>
public sealed class Welt
{
    public const int NameLaenge = 40;

    private readonly Queue<Befehl> _wartend = new();
    private readonly List<Befehl> _verlauf = new();
    private string _hafenName;

    public Welt(Einstellungen einstellungen, Karte karte)
    {
        Uhr = new Uhr(einstellungen);
        Karte = karte;
        _hafenName = karte.Name;
    }

    public Uhr Uhr { get; }
    public Karte Karte { get; }
    public string HafenName => _hafenName;

    /// <summary>Alle ausgeführten Befehle in ihrer Reihenfolge. Damit lässt sich ein Spiel vom Anfang an nachspielen.</summary>
    public IReadOnlyList<Befehl> Verlauf => _verlauf;

    /// <summary>Meldet das Ergebnis jedes Befehls. Nur für die Oberfläche, ändert nichts am Hafen.</summary>
    public Action<Rueckmeldung>? Gemeldet { get; set; }

    public void Gib(Befehl b) => _wartend.Enqueue(b);

    /// <summary>Führt wartende Befehle aus, ohne dass Zeit vergeht. So kann man auch in der Pause bauen.</summary>
    public void FuehreAus()
    {
        while (_wartend.TryDequeue(out var b))
        {
            string grund = Wende(b);
            if (grund.Length == 0)
            {
                b.Ausgefuehrt(Uhr.Takt);
                _verlauf.Add(b);
            }
            Gemeldet?.Invoke(new Rueckmeldung(b, grund));
        }
    }

    /// <summary>Ein Takt: eine halbe Sekunde im Hafen.</summary>
    public void Schritt()
    {
        FuehreAus();
        Uhr.Schritt();
    }

    private string Wende(Befehl b)
    {
        switch (b.Art)
        {
            case BefehlArt.HafenBenennen:
                string name = b.Text.Trim();
                if (name.Length == 0) return "Der Name ist leer.";
                if (name.Length > NameLaenge) return $"Der Name ist länger als {NameLaenge} Zeichen.";
                _hafenName = name;
                return "";
            case BefehlArt.UhrenabstandSetzen:
                if (!Uhr.AbstandErlaubt(b.Wert)) return "Diesen Uhrenabstand gibt es nicht.";
                Uhr.SetzeAbstand(b.Wert);
                return "";
            case BefehlArt.MonatslaengeSetzen:
                if (!Uhr.MonatErlaubt(b.Wert)) return "Ein Monat hat 1 bis 31 Tage.";
                Uhr.SetzeTageJeMonat(b.Wert);
                return "";
            default:
                return "Unbekannter Befehl.";
        }
    }

    /// <summary>Die eine Liste des gesamten Zustands.</summary>
    public void Zustand(Ablage a)
    {
        Uhr.Zustand(a);
        Karte.Zustand(a);

        a.Bereich("Hafen");
        a.Text(ref _hafenName);

        a.Bereich("Befehle");
        var wartend = new List<Befehl>(_wartend);
        Liste(a, wartend);
        if (a.Laedt)
        {
            _wartend.Clear();
            foreach (var b in wartend) _wartend.Enqueue(b);
        }
        Liste(a, _verlauf);
    }

    private static void Liste(Ablage a, List<Befehl> liste)
    {
        int anzahl = liste.Count;
        a.Wert(ref anzahl);
        if (anzahl < 0) throw new InvalidDataException("Liste mit unmöglicher Länge");
        if (a.Laedt)
        {
            liste.Clear();
            for (int i = 0; i < anzahl; i++)
            {
                var b = new Befehl();
                b.Zustand(a);
                liste.Add(b);
            }
        }
        else foreach (var b in liste) b.Zustand(a);
    }

    public Pruefsumme Pruefe()
    {
        var p = new Pruefsumme();
        Zustand(p);
        return p;
    }
}
