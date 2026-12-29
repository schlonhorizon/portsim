using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>
/// Wo Schiffe liegen und welcher Kran sie löscht. Es gibt keine festen Liegeplätze: Ein Schiff legt an, wo genug Kante frei ist und Krane jede Stelle
/// seiner Ladung erreichen. Mehrere Krane arbeiten zugleich an einem Schiff.
/// </summary>
public sealed partial class Hafen
{
    private const int Liegeabstand = 15_000, Liegeraster = 5_000; // zwischen zwei Schiffen am selben Kai, und in diesen Schritten rücken sie zusammen
    private const int Buchtabstand = 2;                          // so viele Ladestellen bleiben zwischen zwei Kranen am selben Schiff

    [NurHilfe] private int[][] _stellen = []; // je Liegekante: wo ein Schiff liegen kann, weil fertige Krane alles erreichen

    /// <summary>Die Kante, an der ein Schiff liegt oder liegen wird, oder null, solange es keine hat.</summary>
    public Liegekante? Platz(Schiff s) => s._platz >= 0 ? _plan.Kanten[s._platz] : null;

    /// <summary>Mitte des Schiffs am Kai.</summary>
    public (int X, int Y) Liegeort(Schiff s) => _plan.Kanten[s._platz].Ort(s._stelle);

    /// <summary>Kommt dieser Kran an die Ladung dieses Schiffs?</summary>
    public bool Reicht(int kran, Schiff s) => s._platz >= 0 && _plan.Krane[kran].Kante == s._platz && _plan.ReichtAn(_plan.Krane[kran], s._stelle);

    /// <summary>Der Kran, der gerade an diesem Schiff arbeitet oder als Erster an der Reihe ist, sonst -1.</summary>
    public int KranFuer(Schiff s)
    {
        foreach (var k in _krane) if (k._schiff == s._id) return k._nr;
        foreach (var k in _krane) if (Reicht(k._nr, s)) return k._nr;
        return -1;
    }

    /// <summary>Liegt es schon oder ist es über den Warteplatz hinaus? Dann bleibt es bei seiner Stelle.</summary>
    private bool Unterwegs(Schiff s) => s._platz >= 0 && (s.Phase != Schiffsphase.Einlauf || s._s > _v.Warteplatz);

    private void UeberblickeKanten()
    {
        _stellen = new int[_plan.Kanten.Length][];
        for (bool nochmal = true; nochmal;)
        {
            nochmal = false;
            for (int k = 0; k < _stellen.Length; k++)
            {
                var gut = new List<int>();
                var kante = _plan.Kanten[k];
                for (int s = 0; ; s = Math.Min(s + Liegeraster, kante.Laenge))
                {
                    if (Taugt(k, s)) gut.Add(s);
                    if (s == kante.Laenge) break;
                }
                _stellen[k] = [.. gut];
            }
            for (int p = 0; p < _bereit.Length; p++)
            {
                if (_bereit[p].Length > 0) continue;
                bool dabei = false;
                foreach (int s in _stellen[_plan.Krane[p].Kante]) dabei |= _plan.ReichtAn(_plan.Krane[p], s);
                if (dabei) continue;
                _bereit[p] = "Kein Schiff kann hier so liegen, dass er alles erreicht. Er muss weiter weg vom Ende der Mauer stehen, oder ein zweiter Kran hilft ihm.";
                nochmal = true;
            }
        }
    }

    /// <summary>Erreichen fertige Krane jede Ladestelle eines Schiffs, das hier liegt?</summary>
    private bool Taugt(int kante, int stelle)
    {
        for (int i = 0; i < _plan.Ladepunkte(_plan.Kanten[kante].Ware); i++)
        {
            bool gut = false;
            for (int p = 0; p < _bereit.Length && !gut; p++) gut = _bereit[p].Length == 0 && _plan.Krane[p].Kante == kante && _plan.Reicht(_plan.Krane[p], stelle, i);
            if (!gut) return false;
        }
        return true;
    }

    /// <summary>
    /// Sucht eine Stelle am Kai: am liebsten dort, wo sich die Ladung am besten auf Krane verteilt, die Zeit haben, und dann so nah am Nachbarn oder am Ende der Mauer wie möglich.
    /// So bleibt keine Lücke, in die kein Schiff mehr passt.
    /// </summary>
    private bool SucheStelle(Schiff ich)
    {
        string ware = FahrplanVon(ich._id).Ware;
        int beste = -1, wo = 0;
        var helfer = new List<int>();
        long bestens = long.MaxValue;
        for (int k = 0; k < _stellen.Length; k++)
        {
            var kante = _plan.Kanten[k];
            if (kante.Ware != ware) continue;
            foreach (int stelle in _stellen[k])
            {
                int x = kante.Laengs(stelle), davor = x - kante.Von, dahinter = kante.Von + kante.Laenge - x;
                bool frei = true;
                foreach (var s in _schiffe)
                {
                    if (s == ich || s._platz < 0 || s.Phase == Schiffsphase.Auslauf) continue;
                    var seine = _plan.Kanten[s._platz];
                    if (seine.Kai != kante.Kai) { frei &= !Geometrie.Stoesst(Umriss(kante, stelle), Umriss(seine, s._stelle)); continue; }
                    int weit = seine.Laengs(s._stelle) - x, luecke = Math.Abs(weit) - _v.SchiffLaenge - Liegeabstand;
                    frei &= luecke >= 0;
                    if (weit < 0) davor = Math.Min(davor, luecke); else dahinter = Math.Min(dahinter, luecke);
                }
                if (!frei) continue;
                helfer.Clear();
                for (int p = 0; p < _krane.Count; p++)
                {
                    if (_bereit[p].Length > 0 || _plan.Krane[p].Kante != k || !_plan.ReichtAn(_plan.Krane[p], stelle)) continue;
                    bool hatZeit = true;
                    foreach (var s in _schiffe) hatZeit &= s == ich || s.Phase >= Schiffsphase.Losmachen || !Reicht(p, s);
                    if (hatZeit) helfer.Add(p);
                }
                if (helfer.Count == 0) continue;
                long kosten = 10_000_000L * Laengste(helfer, ware, stelle) + Math.Min(davor, dahinter);
                if (kosten >= bestens) continue;
                (bestens, beste, wo) = (kosten, k, stelle);
            }
        }
        if (beste < 0) return false;
        (ich._platz, ich._stelle) = (beste, wo);
        return true;
    }

    /// <summary>So viele Ladestellen muss der Kran mit der meisten Arbeit mindestens räumen, wenn sich diese Krane das Schiff teilen.</summary>
    private int Laengste(List<int> krane, string ware, int stelle)
    {
        int alle = _plan.Ladepunkte(ware), meiste = 0;
        Span<int> allein = stackalloc int[krane.Count];
        for (int i = 0; i < alle; i++)
        {
            int einer = -1, zahl = 0;
            for (int n = 0; n < krane.Count; n++) if (_plan.Reicht(_plan.Krane[krane[n]], stelle, i)) (einer, zahl) = (n, zahl + 1);
            if (zahl == 1) allein[einer]++;
        }
        foreach (int n in allein) meiste = Math.Max(meiste, n);
        return Math.Max(meiste, (alle + krane.Count - 1) / krane.Count);
    }

    /// <summary>Was ein Schiff vor der Mauer belegt, mit etwas Abstand ringsum.</summary>
    private (int X, int Y)[] Umriss(Liegekante k, int stelle)
    {
        var o = k.Ort(stelle);
        int halb = _v.SchiffLaenge / 2 + Liegeabstand / 2, seite = _v.SchiffBreite / 2 + 5_000;
        return [k.Achse.Ab(o, -halb, -seite), k.Achse.Ab(o, halb, -seite), k.Achse.Ab(o, halb, seite), k.Achse.Ab(o, -halb, seite)];
    }

    // ------------------------------------------------------ Wer löscht was?

    /// <summary>Gibt es an diesem Schiff eine Ladestelle, die nur dieser Kran erreicht?</summary>
    private bool NurEr(int kran, Schiff s)
    {
        for (int i = 0; i < _plan.Ladepunkte(_plan.Krane[kran].Ware); i++)
        {
            if (!_plan.Reicht(_plan.Krane[kran], s._stelle, i)) continue;
            bool andere = false;
            for (int p = 0; p < _plan.Krane.Length; p++) andere |= p != kran && _bereit[p].Length == 0 && _plan.Krane[p].Kante == s._platz && _plan.Reicht(_plan.Krane[p], s._stelle, i);
            if (!andere) return true;
        }
        return false;
    }

    /// <summary>Die Ladestellen, an denen noch etwas liegt, je eine Stelle im Muster.</summary>
    private ulong Belegt(Schiff s)
    {
        if (s._menge > 0) return ulong.MaxValue; // Schüttgut liegt überall gleich hoch
        ulong dort = 0;
        foreach (int c in s._ladung) dort |= 1UL << FindeContainer(c)!._bucht;
        return dort;
    }

    /// <summary>Kommt er an dieser Ladestelle einem anderen Kran in die Quere? Zwischen zweien bleibt Abstand, und sie überholen einander nie.</summary>
    private bool ImWegVon(Kran k, Schiff s, int punkt)
    {
        foreach (var t in _krane)
        {
            if (t == k || t._schiff != s._id || t._bucht < 0) continue;
            int weit = punkt - t._bucht;
            if (Math.Abs(weit) < Buchtabstand || _plan.Krane[k._nr].Laengs < _plan.Krane[t._nr].Laengs != weit < 0) return true;
        }
        return false;
    }

    /// <summary>Sucht aus, an welchem Schiff und was er als Nächstes greift. Falsch, wenn es nichts gibt oder an Land gerade kein Platz dafür ist.</summary>
    private bool Vorhaben(Kran k, long takt, out Grund warum)
    {
        var p = _plan.Krane[k._nr];
        (k._schiff, k._bucht, k._ziel) = (0, -1, 0);
        warum = Grund.AufSchiff;
        Schiff? bestes = null;
        int stelle = -1, helfer = int.MaxValue;
        foreach (var s in _schiffe)
        {
            if (s.Phase != Schiffsphase.Loeschen || !Reicht(k._nr, s)) continue;
            if (warum == Grund.AufSchiff) warum = Grund.KeineArbeit;
            if (s.Leer || p.Abriss && !NurEr(k._nr, s)) continue;
            int da = 0, punkt = Ladestelle(k, s, out bool nachbar);
            if (nachbar && stelle < 0) warum = Grund.Nachbarkran;
            foreach (var t in _krane) if (t != k && t._schiff == s._id) da++;
            if (punkt < 0 || da >= helfer) continue;
            (bestes, stelle, helfer) = (s, punkt, da);
        }
        if (bestes == null) return false;
        if (p.Greifer ? !SchuettgutVor(k, bestes, stelle, out warum) : !ContainerVor(k, bestes, stelle, takt, out warum)) return false;
        (k._schiff, k._bucht) = (bestes._id, stelle);
        return true;
    }

    /// <summary>Die Stelle im Schiff, an der dieser Kran als Nächstes arbeiten kann, oder -1.</summary>
    private int Ladestelle(Kran k, Schiff s, out bool nachbar)
    {
        var p = _plan.Krane[k._nr];
        int punkt = -1, nah = int.MaxValue;
        ulong dort = Belegt(s);
        nachbar = false;
        for (int i = 0; i < _plan.Ladepunkte(p.Ware); i++)
        {
            if ((dort >> i & 1) == 0 || !_plan.Reicht(p, s._stelle, i)) continue;
            if (ImWegVon(k, s, i)) { nachbar = true; continue; }
            int weit = Math.Abs(s._stelle + _plan.Ladepunkt(p.Ware, i) - p.Laengs);
            if (p.Greifer) weit = Math.Abs(i - k._hub * 2 % 5); // gleichmäßig über den Laderaum, damit die Ladung überall gleich hoch bleibt
            if (weit < nah) (nah, punkt) = (weit, i);
        }
        return punkt;
    }

    /// <summary>Der oberste Container in dieser Bucht. Gelöscht wird vom Ende der Liste.</summary>
    private Container? Oberster(Schiff s, int bucht)
    {
        for (int i = s._ladung.Count - 1; i >= 0; i--) if (FindeContainer(s._ladung[i]) is { } c && c._bucht == bucht) return c;
        return null;
    }

    /// <summary>Der Container, den ein Kran als Nächstes von diesem Schiff holt, zum Ansehen. 0, wenn das noch nicht feststeht.</summary>
    public int NaechsterVon(Schiff s)
    {
        foreach (var k in _krane) if (k._schiff == s._id && FindeContainer(k._ziel) is { Ort: Ort.Schiff }) return k._ziel;
        foreach (var k in _krane)
            if (!_plan.Krane[k._nr].Greifer && Reicht(k._nr, s) && Ladestelle(k, s, out _) is >= 0 and var bucht && Oberster(s, bucht) is { } c) return c._id;
        return 0;
    }

    private bool ContainerVor(Kran k, Schiff s, int bucht, long takt, out Grund warum)
    {
        var p = _plan.Krane[k._nr];
        var c = Oberster(s, bucht);
        if (BesterBlock(c!, p.Spur, p.Terminal, takt, out warum) < 0) return false;
        (k._sx, k._sy) = p.Bug.Ab(Liegeort(s), _plan.Ladepunkt(p.Ware, bucht), -(2 * c!._reihe - _v.SchiffReihen + 1) * SchiffReihe / 2);
        k._sz = SchiffLageHoehe(c._lage);
        k._ziel = c._id;
        return true;
    }
}
