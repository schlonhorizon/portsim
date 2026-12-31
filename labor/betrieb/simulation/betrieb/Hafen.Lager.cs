using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

// Stapel in den Containerlagern
public sealed partial class Hafen
{
    /// <summary>Richtet die Säulen nach einem Umbau ein. Was schon steht, bleibt.</summary>
    private void Richte(Lager l)
    {
        l.Hoehe = W(l.Portal ? Wert.StapelhoehePortal : Wert.StapelhoeheStapler);
        l.Felder.Clear();
        int je = l.Portal ? 1 : Muster.ReihenJeSeite * Muster.Stapler(l.Teil.Laenge, l.Teil.Tiefe).BuchtenJePlatz;
        foreach (var p in l.Plaetze)
        {
            if (p.Art != (l.Portal ? Platzart.Feld : Platzart.Lager)) continue;
            l.Felder.Add(p);
            if (l.Stapel.ContainsKey(p.Nummer)) continue;
            var s = new List<Container>[je];
            for (int i = 0; i < je; i++) s[i] = [];
            l.Stapel[p.Nummer] = s;
        }
        l.Saeulen = l.Felder.Count * je;
        l.Kapazitaet = l.Saeulen * l.Hoehe * W(Wert.FuellgradProzent) / 100;
    }

    private static int Freie(Lager l, int platz)
    {
        int n = 0;
        foreach (var s in l.Stapel[platz]) n += Math.Max(0, l.Hoehe - s.Count);
        return n;
    }

    /// <summary>Legt den Container auf die niedrigste Säule.</summary>
    private void Lege(Container c, Lager l, int platz)
    {
        var alle = l.Stapel[platz];
        int beste = 0;
        for (int i = 1; i < alle.Length; i++) if (alle[i].Count < alle[beste].Count) beste = i;
        (c.Ort, c.Bei, c.Saeule, c.Lage, c.Lager, c.Seit, c.Vergeben) = (Ort.Stapel, platz, beste, alle[beste].Count, l.Nr, Takt, false);
        alle[beste].Add(c);
        l.Unterwegs--;
        l.Bestand++;
    }

    /// <summary>Wie viele Container vorher zur Seite müssen.</summary>
    private int Darueber(Container c) => ((Lager)Anlage(c.Lager)!).Stapel[c.Bei][c.Saeule].Count - 1 - c.Lage;

    private void NimmAusStapel(Container c)
    {
        var l = (Lager)Anlage(c.Lager)!;
        var s = l.Stapel[c.Bei][c.Saeule];
        s.RemoveAt(c.Lage);
        for (int i = c.Lage; i < s.Count; i++) s[i].Lage = i;
        l.Bestand--;
    }

    /// <summary>Den besten Container dieser Ware an einem Halteplatz: möglichst wenig umstapeln, dann der älteste.</summary>
    private static Container? Bester(Lager l, int platz, int ware)
    {
        Container? beste = null;
        int b = 0;
        foreach (var s in l.Stapel[platz])
            for (int i = s.Count - 1; i >= 0; i--)
            {
                var c = s[i];
                if (c.Ware != ware && ware >= 0 || c.Vergeben) continue;
                int d = s.Count - 1 - i;
                if (beste == null || d < b || d == b && (c.Seit, c.Nr).CompareTo((beste.Seit, beste.Nr)) < 0) (beste, b) = (c, d);
                break;
            }
        return beste;
    }

    /// <summary>Gibt dem Fahrzeug einen Container zum Abholen und den vorigen wieder frei.</summary>
    private static void Hole(Fahrzeug f, Container? c)
    {
        if (f.Holt == c) return;
        if (f.Holt != null) f.Holt.Vergeben = false;
        f.Holt = c;
        if (c != null) c.Vergeben = true;
    }

    /// <summary>Freie Container je Ware, die ein Kunde abholen könnte.</summary>
    private int Abholbar(int ware)
    {
        int n = 0;
        if (Stueck(ware))
        {
            foreach (var a in Anlagen)
                if (a is Lager { Steht: true, Bestand: > 0 } l && Brauchbar(l, Fahrzeugart.Lkw))
                    foreach (var p in l.Felder) foreach (var s in l.Stapel[p.Nummer]) foreach (var c in s) if (c.Ware == ware && !c.Vergeben) n++;
        }
        else foreach (var a in Anlagen) if (a is Halde { Steht: true } h && h.Ware == ware && Brauchbar(h, Fahrzeugart.Kipper)) n += Math.Max(0, h.Kg - h.Zugesagt);
        return n;
    }
}
