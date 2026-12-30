using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

/// <summary>Alle Modelle an einer Stelle, dazu die Selbstprüfung, die ohne Bild läuft.</summary>
public static class Katalog
{
    public static IEnumerable<Modell> Alle()
    {
        foreach (var m in Kranmass.Alle) yield return Bruecke.Modell(m);
        foreach (var t in new[] { Containerlager.Typ.Hoch40, Containerlager.Typ.Normal20, Containerlager.Typ.Kuehl40 }) yield return Containermodell.Modell(t);
        yield return Zugmaschine.Modell();
        yield return Zugmaschine.AnhaengerModell();
        yield return Sattelzug.Modell();
        yield return ReachStacker.Modell();
        yield return Mobilkran.Modell();
        yield return Portalhubwagen.Modell(3);
        yield return Portalhubwagen.Modell(4);
        yield return Baumaschinen.Radlader();
        yield return Baumaschinen.Kipper();
        yield return Schiffe.Modell(Schiffe.Klein);
        yield return Schiffe.Modell(Schiffe.Gross);
        foreach (var h in Mensch.Haltungen) yield return Mensch.Modell(h.Id);
    }

    /// <summary>--pruefen: zählt Dreiecke, misst und klappt alle Brücken. Rückgabe 0 heißt bestanden.</summary>
    public static int Pruefe()
    {
        int fehler = 0;
        string[]? nur = Haupt.Wert("modell")?.Split(',');
        foreach (var m in Alle())
        {
            if (nur != null && !nur.Contains(m.Id)) continue;
            var (a, b, c) = Modell.Grenze(m.Klasse);
            if (m.Nahgrenze > 0) a = m.Nahgrenze;
            int x = m.Dreiecke(0), y = m.Dreiecke(1), z = m.Dreiecke(2);
            var u = m.Umriss(0);
            bool gut = x <= a && y <= b && z <= c;
            if (!gut) fehler++;
            GD.Print($"{(gut ? "gut " : "ZU VIEL ")}{m.Id}: {x}/{a}  {y}/{b}  {z}/{c}, Umriss {u.Position:0.000} bis {u.End:0.000}");
            if (!gut || Haupt.Wert("genau") != null) foreach (var t in m.Teile) if (t.Bau != null) GD.Print($"    {t.Name} z {string.Join(" ", Enumerable.Range(0, 3).Select(s => { var o = m.Weltort(t.Name); var p = m.Stueck(t, s)!.Daten(Blatt.Fest).Punkte; return p.Count == 0 ? "-" : $"{p.Max(q => Mathf.Abs(q.Z + o.Z)):0.000}"; }))}: {m.Stueck(t, 0)!.Dreiecke} / {m.Stueck(t, 1)!.Dreiecke} / {m.Stueck(t, 2)!.Dreiecke}");
        }
        if (Haupt.Wert("genau") != null) foreach (var (n, z) in Werkstueck.Zaehler.OrderByDescending(q => q.Value)) GD.Print($"        {n}: {z}");
        foreach (var k in Kranmass.Alle.Where(k => nur == null || nur.Contains(k.Id))) { var f = Kran.Klapppruefung(k); fehler += f.Count; foreach (string t in f.Take(12)) GD.Print("    " + t); }
        GD.Print(fehler == 0 ? "PRÜFUNG BESTANDEN" : $"PRÜFUNG: {fehler} Fehler");
        return fehler == 0 ? 0 : 1;
    }
}
