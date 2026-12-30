using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>
/// Wird gebaut, entsteht ein neues Straßennetz mit anderen Nummern. Hier zieht jedes Fahrzeug auf dasselbe Stück Fahrbahn im neuen Netz um.
/// Gesucht wird nach dem Namen der Straße und danach, wo auf der Karte es steht. Eine Straße, die jetzt eine Kreuzung mehr hat, stört deshalb nicht.
/// </summary>
public sealed partial class Verkehr
{
    [NurHilfe] private (int Alt, int Neu)[] _teile = []; // je Paar: Diese neue Straße liegt, wo früher jene war

    private const int Umzugsspiel = 1_000; // so weit darf eine Fahrspur nach dem Umbau daneben liegen

    /// <summary>Wirft einen <see cref="Baufehler"/>, wenn jemand auf einer Straße steht, die es nicht mehr gibt, oder nicht mehr ans Ziel käme.</summary>
    /// <param name="stapler">Alte Nummer eines Reach Stackers zu seiner neuen.</param>
    /// <param name="teile">Straßen, die geteilt oder wieder zusammengesetzt wurden.</param>
    internal void ZieheUm(Hafenplan plan, int[] stapler, (int Alt, int Neu)[] teile)
    {
        _teile = teile;
        var neu = plan.Netz;
        var kam = new List<bool>();
        foreach (var f in _fahrzeuge) kam.Add(Fahrzeit(f, f._ziel) != int.MaxValue);
        var konnte = new List<bool>();
        foreach (var f in _fahrzeuge) konnte.Add(KommtHinaus(_netz, f._ziel));
        // Wer leer auf seinem Stellplatz steht oder dorthin fährt, macht Platz: Er steht danach auf einem anderen
        var weg = new List<Fahrzeug>();
        foreach (var f in _fahrzeuge)
        {
            try { Versetze(f, plan, stapler); }
            catch (Baufehler) when (Parkt(f)) { weg.Add(f); }
        }
        for (int i = 0; i < _sperren.Count; i += 4)
        {
            int mitte = (_sperren[i + 1] + _sperren[i + 2]) / 2, halb = (_sperren[i + 2] - _sperren[i + 1]) / 2;
            if (Wo(neu, _strecken[_sperren[i]], mitte) is not { } p || neu.Spuren[p.Spur].Strasse < 0) throw new Baufehler("Hier fährt gerade ein Reach Stacker.");
            (_sperren[i], _sperren[i + 1], _sperren[i + 2], _sperren[i + 3]) = (p.Spur, p.Stelle - halb, p.Stelle + halb, stapler[_sperren[i + 3]]);
        }
        for (int i = _fahrzeuge.Count - 1; i >= 0; i--)
        {
            if (!weg.Contains(_fahrzeuge[i])) continue;
            _fahrzeuge.RemoveAt(i);
            kam.RemoveAt(i);
            konnte.RemoveAt(i);
        }
        _netz = neu;
        (_strecken, _belegt, _vorn) = Listen(neu);
        _benutzt.Clear();
        weg.Clear();
        for (int i = 0; i < _fahrzeuge.Count; i++)
        {
            var f = _fahrzeuge[i];
            if (kam[i] && Parkt(f) && Fahrzeit(f, f._ziel) == int.MaxValue) { weg.Add(f); continue; }
            if (kam[i] && Fahrzeit(f, f._ziel) == int.MaxValue || !_arten[f._art].Eigen && konnte[i] && !KommtHinaus(neu, f._ziel)) throw new Baufehler("Hier müssen noch Fahrzeuge durch, die keinen anderen Weg haben.");
        }
        foreach (var f in weg) _fahrzeuge.Remove(f);
        // Eine Freigabe galt für das alte Netz. Wer noch vor der Kreuzung halten kann, fragt neu
        foreach (var f in _fahrzeuge)
        {
            if (f._freigabe < 0 || neu.Spuren[f._freigabe].Kreuzung < 0 || Array.IndexOf(neu.Spuren[f._spuren[0]].Weiter, f._freigabe) < 0) continue;
            if (neu.Spuren[f._spuren[0]].Laenge - f._s > Bremsweg(f) + f._tempo) { f._freigabe = f._umweg = -1; continue; }
            // Die anderen fahren durch, auch wenn es jetzt einen kürzeren Weg gäbe. Sonst warten sie auf eine Freigabe, die sie längst haben
            if (neu.Fahrzeit(f._freigabe, neu.Spuren[f._ziel].Neben?.Von ?? f._ziel) == int.MaxValue) throw Belegt();
            if (Folge(f, f._spuren[0], f._s, 0).Weiter != f._freigabe) f._umweg = f._freigabe;
        }
        // Im neuen Netz können sich Wege kreuzen, die es vorher nicht taten
        foreach (var f in _fahrzeuge)
            for (int i = -1; i < f._spuren.Count; i++)
                if ((i < 0 ? f._freigabe : f._spuren[i]) is >= 0 and var hier)
                    foreach (int k in neu.Spuren[hier].Konflikte)
                        foreach (var g in _fahrzeuge) if (g != f && (g._freigabe == k || g._spuren.Contains(k))) throw Belegt();
    }

    private bool Parkt(Fahrzeug f) => _arten[f._art].Eigen && f.Aufgabe == Aufgabe.Abstellen && f._container == 0;

    private static bool KommtHinaus(Netz netz, int von)
    {
        foreach (var s in netz.Spuren) if (s.ZumRand && netz.Weg(von, s.Id) != int.MaxValue) return true;
        return false;
    }

    private void Versetze(Fahrzeug f, Hafenplan plan, int[] stapler)
    {
        var neu = plan.Netz;
        var vorn = _strecken[f._spuren[0]];
        if (Wo(neu, vorn, f._s) is not { } front) throw Belegt();
        // Vom vorderen Ende bis zum Heck, jeden Meter nachsehen, auf welchem Stück er jetzt liegt
        var kette = new List<int> { front.Spur };
        int rest = _arten[f._art].Laenge;
        for (int i = 0; i < f._spuren.Count && rest > 0; i++)
        {
            var (von, bis) = Stueck(f, i);
            int heck = Math.Max(von, bis - rest);
            for (int s = bis; ; s = Math.Max(heck, s - 1_000))
            {
                if (Wo(neu, _strecken[f._spuren[i]], s) is not { } p) throw Belegt();
                if (p.Spur != kette[^1])
                {
                    var (davor, dahinter) = (neu.Spuren[kette[^1]], neu.Spuren[p.Spur]);
                    if (Array.IndexOf(dahinter.Weiter, davor.Id) < 0 && davor.Neben?.Von != dahinter.Id) throw Belegt();
                    kette.Add(p.Spur);
                }
                if (s <= heck) break;
            }
            rest -= bis - von;
        }

        var ziel = Ziel(f, plan) ?? throw Belegt();
        var hier = neu.Spuren[front.Spur];
        int umweg = f._umweg < 0 ? -1 : Weg(neu, hier, _strecken[f._umweg].Name), freigabe = -1;
        // Endet die Strecke jetzt an einer neuen Kreuzung, vor der er nicht mehr halten kann, darf er noch geradeaus durch
        bool neuesEnde = vorn.Strasse >= 0 && hier.Strasse >= 0 && !Gleich(vorn.Linie.Punkt(vorn.Linie.Punkte - 1), hier.Linie.Punkt(hier.Linie.Punkte - 1));
        if (neuesEnde && !hier.ZumRand)
        {
            if (hier.Laenge - front.Stelle < Bremsweg(f) + f._tempo + 1_000) freigabe = umweg = Weg(neu, hier, new Spurname(2, hier.Name.A, hier.Name.B, hier.Name.A, hier.Name.B));
        }
        else if (f._freigabe >= 0)
        {
            var frei = _strecken[f._freigabe];
            freigabe = frei.Neben != null ? Nebenspur(neu, frei.Name) : vorn.Neben != null ? hier.Neben?.Nach ?? -1 : Weg(neu, hier, frei.Name);
        }
        f._s = front.Stelle;
        f._spuren.Clear();
        f._spuren.AddRange(kette);
        (f._ziel, f._halt) = ziel;
        (f._umweg, f._freigabe) = (umweg, freigabe);
        if (f._wartetAuf < 0) f._wartetAuf = -1 - Math.Max(0, stapler[-1 - f._wartetAuf]);
    }

    private static Baufehler Belegt() => new("Hier ist gerade ein Fahrzeug im Weg. Gleich noch einmal versuchen.");

    private (int Spur, int Halt)? Ziel(Fahrzeug f, Hafenplan plan)
    {
        var neu = plan.Netz;
        var z = _strecken[f._ziel];
        if (f.Aufgabe is Aufgabe.ZumTor or Aufgabe.AmTor)
        {
            foreach (var t in plan.Tore) if (t.Werk == f._tor) return (t.Spur, t.Halt);
            return null;
        }
        if (z.Neben is { } n)
        {
            int nr = Nebenspur(neu, z.Name);
            return nr < 0 ? null : (nr, f._halt == n.Halt ? neu.Spuren[nr].Neben!.Halt : f._halt);
        }
        if (!z.ZumRand || f._halt != z.Laenge) return Wo(neu, z, f._halt);
        int raus = Ausfahrt(neu, z.Name, _teile);
        return raus < 0 ? null : (raus, neu.Spuren[raus].Laenge);
    }

    /// <summary>Das letzte Stück dieser Straße vor dem Kartenrand, oder -1.</summary>
    internal static int Ausfahrt(Netz neu, Spurname name, (int Alt, int Neu)[] teile)
    {
        foreach (var s in neu.Spuren) if (s.ZumRand && Verwandt(name, s.Name, teile)) return s.Id;
        return -1;
    }

    /// <summary>Derselbe Name, oder nur deshalb ein anderer, weil die Straße inzwischen geteilt oder zusammengesetzt wurde?</summary>
    private static bool Verwandt(Spurname alt, Spurname neu, (int Alt, int Neu)[] teile)
    {
        if (alt.Art != neu.Art || alt.B != neu.B || alt.D != neu.D) return false;
        return alt == neu || alt.Art != 3 && Dasselbe(alt.A, neu.A, teile) && (alt.Art == 1 || Dasselbe(alt.C, neu.C, teile));
    }

    private static bool Dasselbe(int alt, int neu, (int Alt, int Neu)[] teile) => alt == neu || Array.IndexOf(teile, (alt, neu)) >= 0;

    private static int Nebenspur(Netz neu, Spurname name)
    {
        foreach (var s in neu.Spuren) if (s.Neben != null && s.Name == name) return s.Id;
        return -1;
    }

    private int Weg(Netz neu, Spur von, Spurname name)
    {
        foreach (int w in von.Weiter) if (Verwandt(name, neu.Spuren[w].Name, _teile)) return w;
        return -1;
    }

    private static bool Gleich((int X, int Y) a, (int X, int Y) b) => Linie.Abstand(a.X, a.Y, b.X, b.Y) < Umzugsspiel;

    /// <summary>Wo diese Stelle im neuen Netz liegt. Null, wenn es dort diese Fahrbahn nicht mehr gibt.</summary>
    private (int Spur, int Stelle)? Wo(Netz neu, Spur alt, int stelle)
    {
        var p = alt.Linie.Ort(stelle);
        (int, int)? beste = null;
        int nah = Umzugsspiel;
        foreach (var s in neu.Spuren)
        {
            if (!Passt(alt.Name, s.Name, _teile)) continue;
            if (s.Name == alt.Name && s.Laenge == alt.Laenge && s.Linie.Punkt(0) == alt.Linie.Punkt(0) && s.Linie.Punkt(s.Linie.Punkte - 1) == alt.Linie.Punkt(alt.Linie.Punkte - 1)) return (s.Id, stelle);
            var (hier, weit) = s.Linie.Fuss(p.X, p.Y);
            if (weit >= nah) continue;
            (nah, beste) = (weit, (s.Id, hier));
        }
        return beste;
    }

    /// <summary>Dieselbe Fahrbahn? Geradeaus durch eine Kreuzung gehört zur Straße, denn die Kreuzung kann neu sein oder verschwinden.</summary>
    private static bool Passt(Spurname a, Spurname b, (int Alt, int Neu)[] teile)
    {
        if (Verwandt(a, b, teile)) return true;
        static bool Geradeaus(Spurname n) => n.Art == 2 && n.A == n.C && n.B == n.D;
        return Dasselbe(a.A, b.A, teile) && a.B == b.B && (a.Art == 1 && Geradeaus(b) || b.Art == 1 && Geradeaus(a));
    }

    /// <summary>Fährt oder steht jemand auf diesem Bauwerk, oder ist er schon dorthin unterwegs?</summary>
    internal bool Benutzt(int werk)
    {
        bool Gehoert(int spur) => spur >= 0 && _strecken[spur].Name is var n && (n.A == werk || n.Art == 2 && n.C == werk);
        foreach (var f in _fahrzeuge)
        {
            if (Gehoert(f._freigabe) || Gehoert(f._umweg) || Gehoert(f._ziel)) return true;
            foreach (int s in f._spuren) if (Gehoert(s)) return true;
        }
        for (int i = 0; i < _sperren.Count; i += 4) if (Gehoert(_sperren[i])) return true;
        return false;
    }
}
