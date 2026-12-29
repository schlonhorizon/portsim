using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>
/// Die Reach Stacker. Sie gehören zum ganzen Terminal: Wer am schnellsten da ist, übernimmt den nächsten Auftrag, auch in einem anderen Block.
/// Damit sie sich nie in die Quere kommen, reserviert jeder vor dem Losfahren das Stück Gasse, das er braucht.
/// </summary>
public sealed partial class Hafen
{
    private const int Vorsprung = 240;          // Takte, die eine Zugmaschine einem Lkw voraus ist, weil sonst der Kran steht
    private const int Vorausschau = 90_000;     // so viele ms vor der Ankunft fährt schon jemand zur Haltebucht
    private const int Fahrraum = 12_000;        // so viel Gasse braucht ein fahrender Reach Stacker links und rechts seiner Mitte
    private const int Standraum = 8_000;
    private const int Wechseltempo = 4_200, Wechselbremse = 800, Bereitstand = 25_000, AuftragMs = 70_000;
    private const int JeBlock = 2;              // dann hat jeder in der Gasse immer eine Seite für sich
    private const int Querhalt = 14_900, Querfrei = 13_000, Querbreite = 4_000; // Abstände beim Überqueren einer Lagerstraße

    /// <summary>Was zu tun ist: ein Fahrzeug bedienen, oder einen Container wegräumen, bevor sein Lkw kommt.</summary>
    /// <param name="Ab">In so vielen ms kann es losgehen.</param>
    private readonly record struct Auftrag(Fahrzeug? Fahrzeug, Container? Weg, int Block, int X, int Ab, long Rang);

    [NurHilfe] private readonly List<Auftrag> _offen = new();

    /// <summary>
    /// Verteilt der Reihe nach alle Aufträge auf den, der am frühesten dort sein kann. Wer noch arbeitet, zählt mit,
    /// deshalb fährt niemand quer durchs Terminal, wenn der Nachbar gleich fertig ist.
    /// </summary>
    private void TeileStaplerEin(long takt)
    {
        if (takt % 4 != 0) return;
        bool jemand = false;
        foreach (var s in _stapler) jemand |= s.Phase == Staplerphase.Bereit && s._ms >= s._dauer;
        if (!jemand) return;
        var offen = _offen;
        offen.Clear();
        foreach (var f in Verkehr.Fahrzeuge)
        {
            if (f.Aufgabe is not (Aufgabe.ZumLager or Aufgabe.Holen) || Bedient(f)) continue;
            if (Verkehr.Angekommen(f))
            {
                if (f.Aufgabe == Aufgabe.Holen && FindeContainer(f._bestellt)!.Ort != Ort.Lager) continue; // hat gerade ein Reach Stacker
                offen.Add(new Auftrag(f, null, f._block, FahrzeugX(f), 0, f._seit - (Regel == Stapelregel.Klug && f.Aufgabe == Aufgabe.ZumLager ? Vorsprung : 0)));
            }
            else if (Verkehr.Fahrzeit(f, f._ziel) is < Vorausschau and var bald) offen.Add(new Auftrag(f, null, f._block, HaltX(f._ziel), Math.Max(1, bald), takt + bald)); // nie 0: Solange er rollt, wird nichts angefasst
        }
        if (Regel == Stapelregel.Klug && takt % 12 == 0)
            foreach (var f in Verkehr.Fahrzeuge)
            {
                // Der Lkw ist noch unterwegs, sein Container aber verstellt: Dann jetzt schon freiräumen
                if (Bestellt(f) == 0 || FindeContainer(f._bestellt) is not { Ort: Ort.Lager } c || ImWeg(c) is not { } oben || Hat(oben._id) || Bedient(f)) continue;
                offen.Add(new Auftrag(null, oben, c._halter, _plan.Bloecke[c._halter].BuchtX(c._bucht), 0, long.MaxValue / 2 + f._id));
            }
        if (offen.Count == 0)
        {
            foreach (var s in _stapler) if (s.Phase == Staplerphase.Bereit) (s._grund, s._wartetAuf) = ((int)Grund.KeineArbeit, 0);
            return;
        }
        offen.Sort(static (a, b) => a.Rang != b.Rang ? a.Rang.CompareTo(b.Rang) : (a.Fahrzeug?._id ?? 0).CompareTo(b.Fahrzeug?._id ?? 0));

        Span<int> frei = stackalloc int[_stapler.Count], block = stackalloc int[_stapler.Count], x = stackalloc int[_stapler.Count];
        foreach (var s in _stapler) (frei[s._nr], block[s._nr], x[s._nr]) = Danach(s);
        foreach (var a in offen)
        {
            int beste = -1;
            long bestens = long.MaxValue;
            foreach (var s in _stapler)
            {
                int hin = Anfahrt(block[s._nr], x[s._nr], a.Block, a.X);
                long kosten = Math.Max(frei[s._nr] + hin, a.Ab) + hin / 2; // bei gleicher Zeit lieber der kürzere Weg
                if (kosten >= bestens) continue;
                bestens = kosten;
                beste = s._nr;
            }
            var wer = _stapler[beste];
            if (a.Fahrzeug != null) a.Fahrzeug._stapler = beste;
            if (wer.Phase == Staplerphase.Bereit && frei[beste] == 0 && !Beginne(wer, a, takt) && a.Ab == 0)
            {
                // Er kommt gerade nicht durch. Vielleicht kommt ein anderer hin, der nichts zu tun hat.
                bool klappt = false;
                foreach (var s in _stapler)
                    if (!klappt && s != wer && s.Phase == Staplerphase.Bereit && frei[s._nr] == 0 && Beginne(s, a, takt))
                    {
                        if (a.Fahrzeug != null) a.Fahrzeug._stapler = s._nr;
                        beste = s._nr;
                        klappt = true;
                    }
                // Sonst macht Platz, wer untätig im Weg steht
                if (!klappt && wer._wartetAuf < 0 && _stapler[-1 - wer._wartetAuf] is { Phase: Staplerphase.Bereit } weg && Weiche(weg, takt)) frei[weg._nr] = AuftragMs;
            }
            frei[beste] = Math.Max(frei[beste] + Anfahrt(block[beste], x[beste], a.Block, a.X), a.Ab) + AuftragMs;
            (block[beste], x[beste]) = (a.Block, a.X);
        }
        foreach (var s in _stapler) if (s.Phase == Staplerphase.Bereit && frei[s._nr] == 0) (s._grund, s._wartetAuf) = ((int)Grund.KeineArbeit, 0);
    }

    private bool Bedient(Fahrzeug f)
    {
        foreach (var s in _stapler) if (s._fahrzeug == f._id) return true;
        return false;
    }

    private bool Hat(int container)
    {
        foreach (var s in _stapler) if (s._container == container) return true;
        return false;
    }

    /// <summary>Wann und wo er voraussichtlich mit dem fertig ist, was er gerade tut.</summary>
    private (int Ms, int Block, int X) Danach(Stapler s)
    {
        if (s.Phase == Staplerphase.Bereit) return (Math.Max(0, s._dauer - s._ms), s._block, s._x);
        int block = s._zielBlock >= 0 ? s._zielBlock : s._block, rest = Math.Max(0, s._dauer - s._ms);
        if (s._container == 0) return (rest + 10_000, block, s._zielX); // fährt nur schon einmal hin
        int x = s._setzBucht >= 0 ? _plan.Bloecke[block].BuchtX(s._setzBucht) : s._zielX;
        rest += s.Phase switch { Staplerphase.Absetzen => 0, Staplerphase.FahrtVoll => 20_000, Staplerphase.Aufnehmen => 45_000, Staplerphase.FahrtLeer or Staplerphase.Einruecken => 65_000, _ => 90_000 };
        return (rest, block, x);
    }

    private int Anfahrt(int block, int x, int nach, int nachX)
    {
        if (block == nach) return Math.Abs(x - nachX) < 1_000 ? 0 : 2 * BogenMs + (int)(Math.Abs((long)x - nachX) * 1000 / StaplerLeer);
        long beste = long.MaxValue;
        foreach (int g in _plan.Staplergaenge) beste = Math.Min(beste, Math.Abs((long)x - g) + Math.Abs((long)nachX - g));
        beste += Math.Abs(_plan.Bloecke[block].GasseY - _plan.Bloecke[nach].GasseY);
        return 2 * BogenMs + 10_000 + (int)(beste * 1000 / Wechseltempo);
    }

    /// <summary>
    /// Bis wohin er in dieser Gasse von x aus nach beiden Seiten fahren kann, ohne einem anderen ins Gehege zu kommen.
    /// Null, wenn schon bei x jemand ist, dann steht in „wer“ seine Nummer.
    /// </summary>
    private (int Von, int Bis)? Spielraum(Stapler s, int block, int x, out int wer)
    {
        int von = int.MinValue, bis = int.MaxValue;
        wer = -1;
        foreach (var t in _stapler)
        {
            if (t == s) continue;
            for (int i = 0; i < 2; i++)
            {
                var (b, lo, hi) = i == 0 ? (t._block, t._lo, t._hi) : (t._zielBlock, t._zielLo, t._zielHi);
                if (b != block || lo > hi) continue;
                if (lo < x + Fahrraum && hi > x - Fahrraum) { wer = t._nr; return null; }
                if (hi <= x) von = Math.Max(von, hi + Fahrraum); else bis = Math.Min(bis, lo - Fahrraum);
            }
        }
        return (von, bis);
    }

    private static void Schrumpfe(Stapler s) => (s._lo, s._hi) = (s._x - Standraum, s._x + Standraum);

    /// <summary>Versucht, den Auftrag anzufangen. Geht es gerade nicht, steht am Reach Stacker, wer im Weg ist.</summary>
    private bool Beginne(Stapler s, Auftrag a, long takt)
    {
        if (a.Ab > 0 && s._block == a.Block && Math.Abs(s._x - a.X) < Bereitstand) { (s._grund, s._wartetAuf) = ((int)Grund.KeineArbeit, 0); return true; } // steht schon nah genug
        if (s._block == a.Block) return Plane(s, a, -1, takt);
        // Quergang suchen: erst den kürzeren Weg, dann den anderen
        int erster = 0;
        long kurz = long.MaxValue;
        for (int g = 0; g < _plan.Staplergaenge.Length; g++)
        {
            long weg = Math.Abs((long)s._x - _plan.Staplergaenge[g]) + Math.Abs((long)a.X - _plan.Staplergaenge[g]);
            if (weg < kurz) (kurz, erster) = (weg, g);
        }
        for (int n = 0; n < _plan.Staplergaenge.Length; n++) if (Plane(s, a, (erster + n) % _plan.Staplergaenge.Length, takt)) return true;
        return false;
    }

    /// <summary>Wer nichts zu tun hat und im Weg steht, fährt in einen Block, in dem gerade niemand ist.</summary>
    private bool Weiche(Stapler s, long takt)
    {
        int beste = -1, kurz = int.MaxValue;
        for (int b = 0; b < _plan.Bloecke.Length; b++)
        {
            bool leer = true;
            foreach (var t in _stapler) leer &= t._block != b && t._zielBlock != b;
            int weg = leer ? Anfahrt(s._block, s._x, b, s._x) : int.MaxValue;
            if (weg < kurz) (kurz, beste) = (weg, b);
        }
        return beste >= 0 && Beginne(s, new Auftrag(null, null, beste, s._x, 1, 0), takt);
    }

    private bool Plane(Stapler s, Auftrag a, int gang, long takt)
    {
        bool Nein(int wer) { (s._grund, s._wartetAuf) = ((int)Grund.AufStapler, -1 - wer); return false; }
        int start = s._x;
        if (gang >= 0)
        {
            int dort = 0;
            foreach (var t in _stapler)
            {
                if (t._gang == gang) return Nein(t._nr);
                if (t._block == a.Block || t._zielBlock == a.Block) dort++;
            }
            if (dort >= JeBlock) return Nein(Naechster(s, a.Block, a.X));
            start = _plan.Staplergaenge[gang];
            if (Spielraum(s, s._block, s._x, out int hier) is not { } raus) return Nein(hier);
            if (start < raus.Von || start > raus.Bis) return Nein(Naechster(s, s._block, start));
        }
        if (Spielraum(s, a.Block, start, out int wer) is not { } raum) return Nein(wer);

        // Was wird genommen, und wohin kommt es?
        var b = _plan.Bloecke[a.Block];
        int container = 0, nimm = -1, nimmReihe = 0, setz = -1, setzReihe = 0, lo = Math.Min(start, a.X), hi = Math.Max(start, a.X);
        if (lo < raum.Von || hi > raum.Bis) return Nein(Naechster(s, a.Block, a.X));
        if (a.Ab == 0)
        {
            var weg = a.Weg;
            int ohne = -1;
            if (a.Fahrzeug is { Aufgabe: Aufgabe.ZumLager } z)
            {
                container = z._container;
                (setz, setzReihe) = FreierPlatz(a.Block, a.X, -1, FindeContainer(container)!, takt, raum.Von, raum.Bis);
                if (setz < 0) return Nein(Naechster(s, a.Block, a.X));
            }
            else
            {
                var ziel = weg ?? FindeContainer(a.Fahrzeug!._bestellt)!;
                weg ??= ImWeg(ziel);
                var c = weg ?? ziel;
                (container, nimm, nimmReihe) = (c._id, c._bucht, c._reihe);
                if (weg != null)
                {
                    ohne = c._bucht;
                    (setz, setzReihe) = FreierPlatz(a.Block, b.BuchtX(ohne), ohne, c, takt, raum.Von, raum.Bis);
                    if (setz < 0) return Nein(Naechster(s, a.Block, b.BuchtX(ohne)));
                }
            }
            foreach (int bucht in new[] { nimm, setz })
                if (bucht >= 0) (lo, hi) = (Math.Min(lo, b.BuchtX(bucht)), Math.Max(hi, b.BuchtX(bucht)));
            if (lo < raum.Von || hi > raum.Bis) return Nein(Naechster(s, a.Block, lo < raum.Von ? lo : hi));
        }

        s._grund = s._wartetAuf = 0;
        s._container = container;
        s._fahrzeug = a.Ab == 0 ? a.Fahrzeug?._id ?? 0 : 0;
        (s._nimmBucht, s._nimmReihe, s._setzBucht, s._setzReihe) = (nimm, nimmReihe, setz, setzReihe);
        var (zielX, seite) = nimm >= 0 ? (b.BuchtX(nimm), 1) : (a.X, 0);
        if (gang < 0)
        {
            (s._lo, s._hi) = (lo - Fahrraum, hi + Fahrraum);
            Losfahren(s, Staplerphase.FahrtLeer, zielX, seite, StaplerLeer);
            return true;
        }
        (s._lo, s._hi) = (Math.Min(s._x, start) - Fahrraum, Math.Max(s._x, start) + Fahrraum);
        (s._zielBlock, s._zielLo, s._zielHi) = (a.Block, lo - Fahrraum, hi + Fahrraum);
        (s._zielX, s._zielSeite, s._gang, s._s, s._tempo) = (zielX, seite, gang, 0, 0);
        s._wechsel++;
        s._weg = null;
        Weiter(s, Staplerphase.Ausruecken, BogenMs);
        return true;
    }

    /// <summary>Der andere Reach Stacker, der in dieser Gasse am nächsten zu x ist.</summary>
    private int Naechster(Stapler s, int block, int x)
    {
        int wer = s._nr == 0 ? 1 : 0;
        long nah = long.MaxValue;
        foreach (var t in _stapler)
        {
            if (t == s || (t._block != block && t._zielBlock != block)) continue;
            long weit = Math.Abs((long)(t._block == block ? t._x : t._zielX) - x);
            if (weit < nah) (nah, wer) = (weit, t._nr);
        }
        return wer;
    }

    private void FuehreStapler(Stapler s, long takt)
    {
        if (s.Phase != Staplerphase.Bereit) s._arbeit++;
        s._ms += Uhr.TaktMs;
        if (s.Phase == Staplerphase.Wechsel) { FahreWechsel(s); return; }
        if (s._ms < s._dauer) return;
        switch (s.Phase)
        {
            case Staplerphase.Bereit:
                s._ms = s._dauer = 0;
                break;
            case Staplerphase.Ausruecken:
                Weiter(s, Staplerphase.Wechsel, 0);
                break;
            case Staplerphase.Einruecken:
                (s._block, s._lo, s._hi, s._zielBlock, s._zielLo, s._zielHi, s._gang) = (s._zielBlock, s._zielLo, s._zielHi, -1, 0, -1, -1);
                goto case Staplerphase.FahrtLeer;
            case Staplerphase.FahrtLeer:
                (s._x, s._seite) = (s._zielX, s._zielSeite);
                if (s._container != 0) { Weiter(s, Staplerphase.Aufnehmen, Griff(s, s._nimmBucht, s._nimmReihe, -1)); break; }
                Schrumpfe(s); // er wartet hier auf das Fahrzeug
                Weiter(s, Staplerphase.Bereit, 0);
                break;
            case Staplerphase.Aufnehmen:
                var c = FindeContainer(s._container)!;
                if (s._nimmBucht < 0) Verkehr.Finde(s._fahrzeug)!._container = 0;
                else _stapel[s._block][Index(s._block, c._bucht, c._reihe, c._lage)] = 0;
#if PROBE_VERSCHWINDEN
                if (c._id == 777) { _container.Remove(c); s._phase = 0; return; } // absichtlicher Fehler: Einer fällt vom Haken
#endif
                c.Stelle(Ort.Stapler, s._nr);
                if (s._nimmBucht < 0)
                {
                    NaechstesZiel(Verkehr.Finde(s._fahrzeug)!);
                    s._fahrzeug = 0;
                }
                var (zx, zs) = Stand(s, s._setzBucht);
                Losfahren(s, Staplerphase.FahrtVoll, zx, zs, StaplerVoll);
                break;
            case Staplerphase.FahrtVoll:
                (s._x, s._seite) = (s._zielX, s._zielSeite);
                Weiter(s, Staplerphase.Absetzen, Griff(s, s._setzBucht, s._setzReihe, 0));
                break;
            case Staplerphase.Absetzen:
                var d = FindeContainer(s._container)!;
                if (s._setzBucht < 0)
                {
                    var lkw = Verkehr.Finde(s._fahrzeug)!;
                    lkw._container = d._id;
                    lkw._stapler = -1;
                    d.Stelle(Ort.Fahrzeug, lkw._id);
                    d.Erreiche(Station.AufLkw, takt);
                    lkw._aufgabe = (int)Aufgabe.ZumRand;
                    Verkehr.Schicke(lkw, d._ausfahrt, _plan.Netz.Spuren[d._ausfahrt].Laenge);
                }
                else
                {
                    int lage = Hoehe(s._block, s._setzBucht, s._setzReihe);
                    _stapel[s._block][Index(s._block, s._setzBucht, s._setzReihe, lage)] = d._id;
                    d.Stelle(Ort.Lager, s._block, s._setzBucht, s._setzReihe, lage);
                    if (d.Erreicht(Station.ImLager) < 0) _angekuendigt[s._block]--;
                    else
                    {
                        d._umgestapelt++;
                        s._umgestapelt++;
                    }
                    d.Erreiche(Station.ImLager, takt);
                }
                s._container = s._fahrzeug = 0;
                Schrumpfe(s);
                Weiter(s, Staplerphase.Bereit, 0);
                break;
        }
    }

    /// <summary>Fahrt durch den Quergang. Vor jeder Lagerstraße hält er, bis sie für ihn frei ist. Danach warten die anderen auf ihn.</summary>
    private void FahreWechsel(Stapler s)
    {
        var weg = s._weg ?? BereiteWechsel(s);
        int gx = _plan.Staplergaenge[s._gang], halt = weg.Laenge;
        (s._grund, s._wartetAuf) = (0, 0);
        foreach (var (nr, vor, nach) in s._querungen)
        {
            var strasse = _plan.Netz.Spuren[nr];
            if (s._s > nach) { Verkehr.Oeffne(s._nr, strasse.Id); continue; }
            if (s._s > vor || Verkehr.Gesperrt(s._nr, strasse.Id)) continue;
            if (vor - s._s < 12_000)
            {
                int stelle = Math.Abs(gx - strasse.Linie.Ort(0).X);
                if (Verkehr.Sperre(strasse.Id, stelle - Querbreite, stelle + Querbreite, s._nr) is not { } grund) continue;
                (s._grund, s._wartetAuf) = ((int)grund.Grund, grund.Wer);
            }
            halt = Math.Min(halt, vor);
        }
        if (weg.Ort(s._s).X == gx) (s._lo, s._hi) = (0, -1); // aus der alten Gasse heraus
        long bremsen = Karte.Wurzel(2L * Wechselbremse * Math.Max(0, halt - s._s));
        s._tempo = (int)Math.Min(Math.Min(s._tempo + StaplerAnzug / 2, Wechseltempo), Math.Max(bremsen, halt - s._s > 200 ? 200 : 0));
        s._s = Math.Min(s._s + s._tempo / 2, halt);
        if (s._s > 0 && s._tempo > 0) (s._grund, s._wartetAuf) = (0, 0);
        if (s._s < weg.Laenge) return;
        Verkehr.Oeffne(s._nr, -1);
        s._tempo = s._ms = s._dauer = 0;
        Weiter(s, Staplerphase.Einruecken, BogenMs);
    }

    private Linie BereiteWechsel(Stapler s)
    {
        s._weg = _plan.Wechselweg(s._block, s._x, s._zielBlock, s._zielX, s._gang);
        int y0 = _plan.Bloecke[s._block].GasseY, y1 = _plan.Bloecke[s._zielBlock].GasseY;
        var quer = new List<(int, int, int)>();
        foreach (var b in _plan.Bloecke)
        {
            int y = _plan.Netz.Spuren[b.Spur].Linie.Ort(0).Y;
            if (y < Math.Min(y0, y1) || y > Math.Max(y0, y1) || (quer.Count > 0 && quer[^1].Item1 == b.Spur)) continue; // zwei Blöcke teilen sich eine Straße
            var (vor, nach) = Querung(s._weg, y);
            quer.Add((b.Spur, vor, nach));
        }
        s._querungen = [.. quer];
        return s._weg;
    }

    /// <summary>Wo er auf seinem Weg vor dieser Straße halten muss, und ab wo er sie wieder verlassen hat.</summary>
    private static (int Vor, int Nach) Querung(Linie weg, int strasseY)
    {
        int vor = 0, s = 0;
        while (s < weg.Laenge && Math.Abs(weg.Ort(s).Y - strasseY) >= Querhalt)
        {
            vor = s;
            s += 500;
        }
        bool nord = weg.Ort(0).Y < strasseY;
        while (s < weg.Laenge && (nord ? weg.Ort(s).Y - strasseY : strasseY - weg.Ort(s).Y) < Querfrei) s += 500;
        return (vor, Math.Min(s, weg.Laenge));
    }

    /// <summary>X der Containermitte eines Fahrzeugs, das in einer Haltebucht steht.</summary>
    private int FahrzeugX(Fahrzeug f) => _plan.Netz.Spuren[f._spuren[0]].Linie.Ort(f._s - _plan.Arten[f._art].Mitte).X;

    private (int X, int Seite) Stand(Stapler s, int bucht) => bucht < 0 ? (FahrzeugX(Verkehr.Finde(s._fahrzeug)!), 0) : (_plan.Bloecke[s._block].BuchtX(bucht), 1);

    private int Griff(Stapler s, int bucht, int reihe, int dazu) =>
        StaplerGriffMs + (bucht < 0 ? 0 : (Hoehe(s._block, bucht, reihe) + dazu + reihe) * StaplerLageMs);

    private static void Losfahren(Stapler s, Staplerphase p, int x, int seite, int tempo)
    {
        (s._zielX, s._zielSeite) = (x, seite);
        int dauer = 0;
        if (x != s._x || seite != s._seite) dauer = 2 * BogenMs + GeradeMs(Math.Abs(x - s._x), tempo);
        Weiter(s, p, dauer);
    }

    /// <summary>Dauer der geraden Fahrt zwischen den beiden Bögen, mit Anfahren und Bremsen.</summary>
    private static int GeradeMs(long weg, int tempo) =>
        weg < (long)tempo * tempo / StaplerAnzug ? (int)(2 * Karte.Wurzel(weg * 1_000_000 / StaplerAnzug)) : (int)(weg * 1000 / tempo + tempo * 1000L / StaplerAnzug);

    public const int StaplerBogenMs = BogenMs;

    private static void Weiter(Stapler s, Staplerphase p, int dauer)
    {
        s._ms = Math.Max(0, s._ms - s._dauer);
        s._phase = (int)p;
        s._dauer = dauer;
    }
}
