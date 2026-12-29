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
    private const long Weiterreichen = -1, Weglegen = -2; // Rang eines Auftrags, der nur hilft, damit ein anderer Reach Stacker weiterkommt
    private const int JeBlock = 2;              // dann hat jeder in der Gasse immer eine Seite für sich
    private const int Querhalt = 14_900, Querfrei = 13_000, Querbreite = 4_000; // Abstände beim Überqueren einer Lagerstraße

    /// <summary>Was zu tun ist: ein Fahrzeug bedienen, oder einen Container wegräumen, bevor sein Lkw kommt.</summary>
    /// <param name="Block">Hier wird der Container aufgenommen.</param>
    /// <param name="Ab">In so vielen ms kann es losgehen.</param>
    /// <param name="Nach">Der Block, in den er ihn trägt, wenn das Lager mehrere Gassen hat. Sonst -1.</param>
    private readonly record struct Auftrag(Fahrzeug? Fahrzeug, Container? Weg, int Block, int X, int Ab, long Rang, int Nach = -1);

    /// <summary>
    /// Ein Fahrzeug bedienen. Steht der Container hinten im Lager oder soll er dorthin, liegen Aufnehmen und Absetzen in verschiedenen Gassen.
    /// </summary>
    private Auftrag Bediene(Fahrzeug f, int x, int ab, long rang)
    {
        int vorn = _plan.Bloecke[f._block].Vorn;
        if (vorn == f._block) return new(f, null, f._block, x, ab, rang);
        if (f.Aufgabe == Aufgabe.ZumLager) return new(f, null, vorn, x, ab, rang, f._block);
        var c = FindeContainer(f._bestellt)!;
        return new(f, null, f._block, _plan.Bloecke[f._block].BuchtX(c._bucht), ab, rang, vorn);
    }

    [NurHilfe] private readonly List<Auftrag> _offen = new();
    private const int Geduld = 240; // so viele Takte wartet ein Fahrzeug, bis alle anderen für seinen Container den Weg frei machen

    /// <summary>
    /// So viele Reach Stacker passen in ein Lager mit mehreren Gassen. Einer trägt, und für ihn muss sich immer eine Gasse ganz und eine zum Teil räumen lassen.
    /// Liegt nur an einem Ende ein Quergang, müssen beide Gassen leer sein.
    /// </summary>
    internal static int Hoechstens(Hafenplan plan, int vorn)
    {
        int gassen = 1;
        while (vorn + 2 * gassen - 1 < plan.Bloecke.Length && plan.Bloecke[vorn + 2 * gassen - 1].Vorn == vorn) gassen++;
        if (gassen == 1) return int.MaxValue;
        bool davor = false, dahinter = false;
        foreach (var (g, _) in plan.Verbindungen(vorn, vorn + 1)) { davor |= plan.Gaenge[g].X < plan.Bloecke[vorn].VonX; dahinter |= plan.Gaenge[g].X > plan.Bloecke[vorn].BisX; }
        return davor && dahinter ? 2 * gassen - 2 : gassen - 1;
    }

    /// <summary>Liegt dieser Block an einer Gasse des Lagers?</summary>
    private static bool ImLager(Hafenplan plan, int block, int vorn)
    {
        if (block < 0) return false;
        for (int b = vorn; b < plan.Bloecke.Length && plan.Bloecke[b].Vorn == vorn; b++) if (plan.Bloecke[b].Gasse == plan.Bloecke[block].Gasse) return true;
        return false;
    }

    /// <summary>Passt noch einer in alle Lager, an deren Gassen dieser Block liegt?</summary>
    private static bool PasstHinein(Hafenplan plan, IReadOnlyList<Stapler> alle, int block, int von)
    {
        for (int v = 0; v < plan.Bloecke.Length; v++)
        {
            if (plan.Bloecke[v].Teil != 0 || !ImLager(plan, block, v) || ImLager(plan, von, v)) continue;
            int da = 0;
            foreach (var t in alle) if (ImLager(plan, t._block, v) || ImLager(plan, t._zielBlock, v)) da++;
            if (da >= Hoechstens(plan, v)) return false;
        }
        return true;
    }

    /// <summary>
    /// Ein Fahrzeug wartet schon lange auf einen Container aus einer anderen Gasse. Dann hilft jeder, der nichts trägt: Einer übernimmt, die anderen räumen die beiden Gassen.
    /// Neues fängt solange niemand an, sonst schickt ein Auftrag den Reach Stacker dorthin zurück, wo ihn der andere gerade weghaben will.
    /// </summary>
    private void Vorrang(Auftrag a, long takt)
    {
        // Der Quergang, bei dem am wenigsten Gasse frei sein muss
        var c = FindeContainer(a.Fahrzeug!.Aufgabe == Aufgabe.ZumLager ? a.Fahrzeug._container : a.Fahrzeug._bestellt)!;
        long kurz = long.MaxValue;
        int gx = 0, ab = 0;
        bool davor = false, dahinter = false;
        foreach (var (g, _) in _plan.Verbindungen(a.Block, a.Nach))
        {
            davor |= _plan.Gaenge[g].X < _plan.Bloecke[a.Block].VonX;
            dahinter |= _plan.Gaenge[g].X > _plan.Bloecke[a.Block].BisX;
            int x = _plan.Gaenge[g].X, dort = FahrzeugX(a.Fahrzeug);
            if (a.Fahrzeug.Aufgabe == Aufgabe.ZumLager) dort = FreierPlatz(a.Nach, x, -1, c, takt, int.MinValue, int.MaxValue) is { Item1: >= 0 } platz ? _plan.Bloecke[a.Nach].BuchtX(platz.Item1) : x;
            long weg = Math.Min(Math.Abs((long)a.X - x), Math.Abs((long)dort - x)); // in der anderen Gasse hat dann noch jemand Platz
            if (weg < kurz) (kurz, gx, ab) = (weg, x, dort);
        }
        if (kurz == long.MaxValue) return;

        // Es übernimmt, wer dem Quergang am nächsten ist, dann kommen die anderen am anderen Ende hinaus. Gibt es dort keinen, übernimmt der hinterste
        Stapler? wer = null;
        long bestens = long.MaxValue;
        foreach (var s in _stapler)
        {
            if (s.Phase != Staplerphase.Bereit || s._dauer > 0 || _plan.Schritt(s._block, a.Block) < 0) continue;
            long weit = Math.Abs((long)s._x - gx), rang = davor && dahinter ? weit : -weit;
            if (GleicheGasse(s._block, a.Nach)) rang += 1L << 40;
            else if (!GleicheGasse(s._block, a.Block))
            {
                // Aus einer anderen Gasse zählt der wirkliche Weg: Dem Nächsten steht auf seinem Quergang niemand davor
                bool gleich = _plan.Erreicht(s._block, a.Block);
                rang = (gleich ? 1L << 41 : 1L << 42) + Anfahrt(s._block, s._x, gleich ? a.Block : _plan.Schritt(s._block, a.Block), gx);
            }
            if (rang < bestens) (bestens, wer) = (rang, s);
        }
        if (wer == null) return;
        a.Fahrzeug._stapler = wer._nr;
        if (_plan.Erreicht(wer._block, a.Block)) { if (Beginne(wer, a, takt)) return; }
        else
        {
            // Dorthin geht es nur über eine andere Gasse
            int ueber = _plan.Schritt(wer._block, a.Block);
            if (Beginne(wer, new Auftrag(null, null, ueber, Math.Clamp(gx, _plan.Bloecke[ueber].VonX, _plan.Bloecke[ueber].BisX), 1, 0), takt)) return;
        }
        foreach (var s in _stapler)
        {
            if (s == wer || s.Phase != Staplerphase.Bereit || s._dauer > 0) continue;
            bool hier = GleicheGasse(s._block, a.Block);
            if (!hier && !GleicheGasse(s._block, a.Nach)) continue;
            var (lo, hi) = hier ? (Math.Min(a.X, gx), Math.Max(a.X, gx)) : (Math.Min(ab, gx), Math.Max(ab, gx));
            int zusammen = 0;
            foreach (var t in _stapler) if (GleicheGasse(t._block, s._block) || GleicheGasse(t._zielBlock, s._block)) zusammen++;
            bool steht = s._x + Standraum <= lo - Fahrraum || s._x - Standraum >= hi + Fahrraum;
            if (steht && (hier || zusammen < JeBlock)) continue;
            if (!RaeumeGasse(s, a, takt) && !steht) MachPlatz(s, gx, takt);
        }
    }

    /// <summary>Fährt in irgendeine Gasse, die für den Vorrang nicht gebraucht wird und noch Platz hat, am liebsten in die nächste.</summary>
    private bool RaeumeGasse(Stapler s, Auftrag a, long takt)
    {
        var geprueft = new List<(int Weit, int Block)>();
        for (int b = 0; b < _plan.Bloecke.Length; b++)
            if (!GleicheGasse(b, a.Block) && !GleicheGasse(b, a.Nach) && Anfahrt(s._block, s._x, b, s._x) is < int.MaxValue and var weit) geprueft.Add((weit, b));
        geprueft.Sort();
        foreach (var (_, b) in geprueft)
            foreach (int x in (ReadOnlySpan<int>)[_plan.Bloecke[b].VonX, _plan.Bloecke[b].BisX])
                if (Beginne(s, new Auftrag(null, null, b, x, 1, 0), takt)) return true;
        return false;
    }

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
            if (f.Aufgabe is not (Aufgabe.ZumLager or Aufgabe.Holen or Aufgabe.Umlagern) || (f.Aufgabe == Aufgabe.Umlagern && f._container != 0) || Bedient(f)) continue;
            if (Verkehr.Angekommen(f))
            {
                if (f.Aufgabe != Aufgabe.ZumLager && FindeContainer(f._bestellt)!.Ort != Ort.Lager) continue; // hat gerade ein Reach Stacker
                offen.Add(Bediene(f, FahrzeugX(f), 0, f._seit - (Regel == Stapelregel.Klug && f.Aufgabe == Aufgabe.ZumLager ? Vorsprung : 0)));
            }
            else if (Verkehr.Fahrzeit(f, f._ziel) is < Vorausschau and var bald) offen.Add(Bediene(f, HaltX(f._ziel, _plan.Bloecke[f._block].Achse, _v.Lkw), Math.Max(1, bald), takt + bald)); // nie 0: Solange er rollt, wird nichts angefasst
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

        foreach (var a in offen)
            if (a.Nach >= 0 && a.Ab == 0 && takt - a.Fahrzeug!._seit > Geduld && (a.Fahrzeug.Aufgabe == Aufgabe.ZumLager || ImWeg(FindeContainer(a.Fahrzeug._bestellt)!) == null)) { Vorrang(a, takt); return; }

        Span<int> frei = stackalloc int[_stapler.Count], block = stackalloc int[_stapler.Count], x = stackalloc int[_stapler.Count];
        foreach (var s in _stapler) (frei[s._nr], block[s._nr], x[s._nr]) = Danach(s);
        foreach (var a in offen)
        {
            int beste = -1;
            long bestens = long.MaxValue;
            foreach (var s in _stapler)
            {
                if (Vorgemerkt(s)) continue;
                int hin = Anfahrt(block[s._nr], x[s._nr], a.Block, a.X);
                if (hin == int.MaxValue) continue; // gehört nicht hierher
                long kosten = Math.Max(frei[s._nr] + hin, a.Ab) + hin / 2; // bei gleicher Zeit lieber der kürzere Weg
                if (kosten >= bestens) continue;
                bestens = kosten;
                beste = s._nr;
            }
            if (beste < 0)
            {
                // Niemand kommt direkt hin. Vielleicht über einen anderen Block.
                foreach (var s in _stapler)
                    if (s.Phase == Staplerphase.Bereit && frei[s._nr] == 0 && _plan.Schritt(s._block, a.Block) is >= 0 and var ueber && Beginne(s, new Auftrag(null, null, ueber, Math.Clamp(s._x, _plan.Bloecke[ueber].VonX, _plan.Bloecke[ueber].BisX), 1, 0), takt)) { frei[s._nr] = AuftragMs; break; }
                continue;
            }
            var wer = _stapler[beste];
            if (a.Fahrzeug != null) a.Fahrzeug._stapler = beste;
            if (wer.Phase == Staplerphase.Bereit && frei[beste] == 0 && !Beginne(wer, a, takt) && a.Ab == 0)
            {
                // Er kommt gerade nicht durch. Vielleicht kommt ein anderer hin, der nichts zu tun hat.
                bool klappt = false;
                foreach (var s in _stapler)
                    if (!klappt && s != wer && s.Phase == Staplerphase.Bereit && frei[s._nr] == 0 && _plan.Erreicht(s._block, a.Block) && Beginne(s, a, takt))
                    {
                        if (a.Fahrzeug != null) a.Fahrzeug._stapler = s._nr;
                        beste = s._nr;
                        klappt = true;
                    }
                // Sonst macht Platz, wer untätig im Weg steht
                if (!klappt && wer._wartetAuf < 0 && _stapler[-1 - wer._wartetAuf] is { Phase: Staplerphase.Bereit } weg)
                {
                    if (Weiche(weg, takt) || MachPlatz(weg, GleicheGasse(wer._block, weg._block) ? wer._x : a.X, takt)) frei[weg._nr] = AuftragMs;
                    else if (GleicheGasse(wer._block, weg._block) && MachPlatz(wer, weg._x, takt)) frei[beste] = AuftragMs; // dann kommt gleich der andere hin
                    else if (a.Fahrzeug is { Aufgabe: Aufgabe.Holen or Aufgabe.Umlagern } f)
                    {
                        // Hilft auch das nicht, ist er frei für den nächsten Auftrag. Danach sieht es hier vielleicht anders aus.
                        if (Reiche(f, frei, takt) is >= 0 and var reicht) frei[reicht] = AuftragMs;
                        continue;
                    }
                }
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
        int x = s._setzBucht >= 0 ? _plan.Bloecke[block].BuchtX(s._setzBucht) : s._gang >= 0 && Verkehr.Finde(s._fahrzeug) is { } wartet ? FahrzeugX(wartet) : s._zielX;
        if (s._gang >= 0) rest += Traegt(s) ? 0 : 40_000;
        rest += s.Phase switch { Staplerphase.Ausruecken or Staplerphase.Wechsel or Staplerphase.Einruecken when Traegt(s) => 45_000, Staplerphase.Absetzen => 0, Staplerphase.FahrtVoll => 20_000, Staplerphase.Aufnehmen => 45_000, Staplerphase.FahrtLeer or Staplerphase.Einruecken => 65_000, _ => 90_000 };
        return (rest, block, x);
    }

    private int Anfahrt(int block, int x, int nach, int nachX)
    {
        if (_plan.Bloecke[block].Gasse == _plan.Bloecke[nach].Gasse) return Math.Abs(x - nachX) < 1_000 ? 0 : 2 * BogenMs + (int)(Math.Abs((long)x - nachX) * 1000 / StaplerLeer);
        long beste = long.MaxValue;
        foreach (var (g, _) in _plan.Verbindungen(block, nach)) beste = Math.Min(beste, Math.Abs((long)x - _plan.Gaenge[g].X) + Math.Abs((long)nachX - _plan.Gaenge[g].X));
        if (beste == long.MaxValue) return int.MaxValue;
        beste += Math.Abs(_plan.Bloecke[block].GasseY - _plan.Bloecke[nach].GasseY);
        return 2 * BogenMs + 10_000 + (int)(beste * 1000 / Wechseltempo);
    }

    /// <summary>Liegen zwei Blöcke an derselben Gasse?</summary>
    private bool GleicheGasse(int a, int b) => a >= 0 && b >= 0 && _plan.Bloecke[a].Gasse == _plan.Bloecke[b].Gasse;

    /// <summary>Kämen sich zwei Reach Stacker in diesen Quergängen in die Quere?</summary>
    private bool GleicherGang(int a, int b)
    {
        if (a < 0 || b < 0) return false;
        var (g, h) = (_plan.Gaenge[a], _plan.Gaenge[b]);
        return a == b || (g.Terminal == h.Terminal && g.Achse == h.Achse && Math.Abs(g.X - h.X) < 14_000);
    }

    /// <summary>Ein neu gekaufter. Er steht dort, wo der Spieler geklickt hat, oder am nächsten freien Platz derselben Gasse.</summary>
    private static Stapler NeuerStapler(Hafenplan plan, Geraet g, List<Stapler> andere)
    {
        if (g.Block < 0) throw new Baufehler("Ein Reach Stacker gehört vor ein Containerlager.", g.Werk);
        var b = plan.Bloecke[g.Block];
        int wunsch = Math.Clamp(b.Achse.Hier(g.Ort).X, b.VonX, b.BisX), dort = 0;
        foreach (var t in andere) if (plan.Bloecke[t._block].Gasse == b.Gasse || (t._zielBlock >= 0 && plan.Bloecke[t._zielBlock].Gasse == b.Gasse)) dort++;
        if (dort >= JeBlock) throw new Baufehler($"In einer Gasse arbeiten höchstens {JeBlock} Reach Stacker.", b.Werk);
        for (int v = 0; v < plan.Bloecke.Length; v++)
            if (plan.Bloecke[v].Teil == 0 && ImLager(plan, g.Block, v) && !PasstHinein(plan, andere, plan.Bloecke[v].Vorn, -1))
                throw new Baufehler(Hoechstens(plan, v) == 1 ? "In diesem Lager kann nur ein Reach Stacker arbeiten, sonst versperren sie einander die Gassen." : $"In diesem Lager arbeiten höchstens {Hoechstens(plan, v)} Reach Stacker, sonst versperren sie einander die Gassen.", b.Werk);
        int von = b.VonX, bis = b.BisX;
        foreach (var c in plan.Bloecke) if (c.Gasse == b.Gasse) (von, bis) = (Math.Min(von, c.VonX), Math.Max(bis, c.BisX));
        if (dort > 0 && bis - von < 100_000) throw new Baufehler("Für zwei Reach Stacker ist diese Gasse zu kurz. Dafür braucht sie 100 m.", b.Werk);
        for (int weit = 0; weit <= b.BisX - b.VonX; weit += 1_000)
            foreach (int x in (ReadOnlySpan<int>)[wunsch + weit, wunsch - weit])
            {
                if (x < b.VonX || x > b.BisX) continue;
                bool frei = true;
                foreach (var t in andere)
                {
                    if (plan.Bloecke[t._block].Gasse == b.Gasse && t._lo <= t._hi) frei &= t._lo >= x + Fahrraum || t._hi <= x - Fahrraum;
                    if (t._zielBlock >= 0 && plan.Bloecke[t._zielBlock].Gasse == b.Gasse) frei &= t._zielLo >= x + Fahrraum || t._zielHi <= x - Fahrraum;
                }
                if (!frei) continue;
                var s = new Stapler { _nr = andere.Count, _block = g.Block, _x = x, _seite = 0, _grund = (int)Grund.KeineArbeit };
                Schrumpfe(s);
                return s;
            }
        throw new Baufehler("Hier ist gerade kein Platz für einen Reach Stacker.", b.Werk);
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
                if (!GleicheGasse(b, block) || lo > hi) continue;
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
        if (a.Nach >= 0 && a.Ab == 0 && (a.Fahrzeug!.Aufgabe == Aufgabe.ZumLager || ImWeg(FindeContainer(a.Fahrzeug._bestellt)!) == null))
        {
            if (GleicheGasse(s._block, a.Block))
            {
                var gaenge = _plan.Verbindungen(a.Block, a.Nach);
                int nah = 0;
                for (int g = 1; g < gaenge.Length; g++) if (Math.Abs(_plan.Gaenge[gaenge[g].Gang].X - a.X) < Math.Abs(_plan.Gaenge[gaenge[nah].Gang].X - a.X)) nah = g;
                for (int n = 0; n < gaenge.Length; n++) if (Trage(s, a, gaenge[(nah + n) % gaenge.Length].Gang, takt)) return true;
                return false;
            }
            a = a with { Ab = 1 }; // erst einmal hinfahren
        }
        if (a.Ab > 0 && GleicheGasse(s._block, a.Block) && Math.Abs(s._x - a.X) < Bereitstand) { (s._grund, s._wartetAuf) = ((int)Grund.KeineArbeit, 0); return true; } // steht schon nah genug
        if (GleicheGasse(s._block, a.Block)) return Plane(s, a, -1, takt);
        // Quergang suchen: erst den kürzeren Weg, dann die anderen
        var wege = _plan.Verbindungen(s._block, a.Block);
        int erster = 0;
        long kurz = long.MaxValue;
        for (int g = 0; g < wege.Length; g++)
        {
            int gx = _plan.Gaenge[wege[g].Gang].X;
            long weg = Math.Abs((long)s._x - gx) + Math.Abs((long)a.X - gx);
            if (weg < kurz) (kurz, erster) = (weg, g);
        }
        for (int n = 0; n < wege.Length; n++) if (Plane(s, a, wege[(erster + n) % wege.Length].Gang, takt)) return true;
        return false;
    }

    /// <summary>Wer nichts zu tun hat und im Weg steht, fährt in einen Block, in dem gerade niemand ist.</summary>
    private bool Weiche(Stapler s, long takt)
    {
        int beste = -1, kurz = int.MaxValue;
        for (int b = 0; b < _plan.Bloecke.Length; b++)
        {
            bool leer = true;
            foreach (var t in _stapler) leer &= !GleicheGasse(t._block, b) && !GleicheGasse(t._zielBlock, b);
            int weg = leer ? Anfahrt(s._block, s._x, b, s._x) : int.MaxValue;
            if (weg < kurz) (kurz, beste) = (weg, b);
        }
        return beste >= 0 && Beginne(s, new Auftrag(null, null, beste, s._x, 1, 0), takt);
    }

    /// <summary>
    /// Der Container steht am einen Ende der Gasse, das Fahrzeug am anderen, und zwei Reach Stacker versperren einander den Weg.
    /// Dann stellt der eine ihn dorthin um, wo auch der andere hinkommt. Ist dort alles voll, räumt er vorher etwas anderes an sein Ende.
    /// Gibt seine Nummer zurück, oder -1.
    /// </summary>
    private int Reiche(Fahrzeug f, Span<int> frei, long takt)
    {
        if (FindeContainer(f._bestellt) is not { Ort: Ort.Lager } c) return -1;
        var was = ImWeg(c) ?? c;
        foreach (var s in _stapler)
            if (s.Phase == Staplerphase.Bereit && frei[s._nr] == 0 && GleicheGasse(s._block, c._halter) && Beginne(s, new Auftrag(null, was, c._halter, _plan.Bloecke[c._halter].BuchtX(c._bucht), 0, Weiterreichen), takt)) return s._nr;
        foreach (var s in _stapler)
        {
            if (s.Phase != Staplerphase.Bereit || frei[s._nr] != 0 || !GleicheGasse(s._block, c._halter)) continue;
            foreach (var d in _container)
                if (d.Ort == Ort.Lager && d._halter == s._block && !Verstellt(d._halter, d._bucht, 0) && ImWeg(d) == null && !Hat(d._id) && InDerMitte(_plan.Bloecke[s._block], d._bucht)
                    && Beginne(s, new Auftrag(null, d, s._block, _plan.Bloecke[s._block].BuchtX(d._bucht), 0, Weglegen), takt)) return s._nr;
        }
        return -1;
    }

    /// <summary>Kommt man an diese Bucht auch dann, wenn am Ende des Blocks jemand steht?</summary>
    private static bool InDerMitte(Block b, int bucht) => b.BuchtX(bucht) >= b.VonX + Fahrraum + Standraum && b.BuchtX(bucht) <= b.BisX - Fahrraum - Standraum;

    /// <summary>Gibt es keinen leeren Block, rückt er in seiner Gasse so weit weg wie möglich.</summary>
    private bool MachPlatz(Stapler s, int vor, long takt)
    {
        if (Spielraum(s, s._block, s._x, out _) is not { } raum) return false;
        int ziel = s._x, block = s._block;
        for (int b = 0; b < _plan.Bloecke.Length; b++)
        {
            if (!GleicheGasse(b, s._block)) continue;
            int x = s._x >= vor ? Math.Min(_plan.Bloecke[b].BisX, raum.Bis) : Math.Max(_plan.Bloecke[b].VonX, raum.Von);
            if (s._x >= vor ? x > ziel : x < ziel) (ziel, block) = (x, b);
        }
        return Math.Abs(ziel - s._x) > 2_000 && Plane(s, new Auftrag(null, null, block, ziel, 1, 0), -1, takt);
    }

    /// <summary>Hat er den Container schon am Greifer?</summary>
    private bool Traegt(Stapler s) => s._container != 0 && FindeContainer(s._container)!.Ort == Ort.Stapler;

    /// <summary>Gegenüber an derselben Gasse liegt der Stapel auf der anderen Seite. Er selbst rührt sich dabei nicht.</summary>
    private void Wechsle(Stapler s, int block)
    {
        if (_plan.Bloecke[s._block].Seite != _plan.Bloecke[block].Seite) s._seite = 1 - s._seite;
        s._block = block;
    }

    /// <summary>
    /// Trägt einen Container in eine andere Gasse desselben Lagers. Er reserviert gleich zu Beginn beide Gassen und den Quergang dazwischen.
    /// So steht er nie mit Last vor einer Gasse, in die er nicht hineinkommt.
    /// </summary>
    private bool Trage(Stapler s, Auftrag a, int gang, long takt)
    {
        bool Nein(int wer) { (s._grund, s._wartetAuf) = ((int)Grund.AufStapler, -1 - wer); return false; }
        int gx = _plan.Gaenge[gang].X, dort = 0;
        foreach (var t in _stapler)
        {
            if (t == s) continue;
            if (GleicherGang(t._gang, gang)) return Nein(t._nr);
            if (GleicheGasse(t._block, a.Nach) || GleicheGasse(t._zielBlock, a.Nach)) dort++;
        }
        if (dort >= JeBlock) return Nein(Naechster(s, a.Nach, gx));
        if (Spielraum(s, a.Block, s._x, out int wer) is not { } hier) return Nein(wer);
        int lo = Math.Min(Math.Min(s._x, a.X), gx), hi = Math.Max(Math.Max(s._x, a.X), gx);
        if (lo < hier.Von || hi > hier.Bis) return Nein(Naechster(s, a.Block, lo < hier.Von ? lo : hi));
        if (Spielraum(s, a.Nach, gx, out wer) is not { } drueben) return Nein(wer);
        bool hinein = a.Fahrzeug!.Aufgabe == Aufgabe.ZumLager;
        var c = FindeContainer(hinein ? a.Fahrzeug._container : a.Fahrzeug._bestellt)!;
        var (setz, setzReihe) = hinein ? FreierPlatz(a.Nach, gx, -1, c, takt, drueben.Von, drueben.Bis) : (-1, 0);
        if (hinein && setz < 0) return Nein(Naechster(s, a.Nach, gx));
        int ab = setz >= 0 ? _plan.Bloecke[a.Nach].BuchtX(setz) : FahrzeugX(a.Fahrzeug);
        if (ab < drueben.Von || ab > drueben.Bis) return Nein(Naechster(s, a.Nach, ab));

        s._grund = s._wartetAuf = 0;
        Wechsle(s, a.Block);
        (s._container, s._fahrzeug) = (c._id, a.Fahrzeug._id);
        (s._nimmBucht, s._nimmReihe, s._setzBucht, s._setzReihe) = (hinein ? -1 : c._bucht, hinein ? 0 : c._reihe, setz, setzReihe);
        (s._lo, s._hi) = (lo - Fahrraum, hi + Fahrraum);
        (s._zielBlock, s._zielLo, s._zielHi, s._gang) = (a.Nach, Math.Min(gx, ab) - Fahrraum, Math.Max(gx, ab) + Fahrraum, gang);
        Losfahren(s, Staplerphase.FahrtLeer, a.X, hinein ? 0 : 1, StaplerLeer);
        return true;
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
                if (GleicherGang(t._gang, gang)) return Nein(t._nr);
                if (GleicheGasse(t._block, a.Block) || GleicheGasse(t._zielBlock, a.Block)) dort++;
            }
            if (dort >= JeBlock || !PasstHinein(_plan, _stapler, a.Block, s._block)) return Nein(Naechster(s, a.Block, a.X));
            start = _plan.Gaenge[gang].X;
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
                    var (von, bis) = raum;
                    if (a.Rang == Weiterreichen) (von, bis) = (Math.Max(von, b.VonX + Fahrraum + Standraum), Math.Min(bis, b.BisX - Fahrraum - Standraum)); // siehe Reiche
                    if (a.Rang == Weglegen && s._x < b.VonX / 2 + b.BisX / 2) bis = Math.Min(bis, b.VonX + Fahrraum + Standraum);
                    else if (a.Rang == Weglegen) von = Math.Max(von, b.BisX - Fahrraum - Standraum);
                    (setz, setzReihe) = FreierPlatz(a.Block, b.BuchtX(ohne), ohne, c, takt, von, bis);
                    // Wer nur aushilft, stellt nichts dorthin, wo es den nächsten aufhält. Sonst räumen zwei Aufträge einander hin und her.
                    if (setz < 0 || a.Rang < 0 && a.Fahrzeug == null && Verstellt(a.Block, setz, setzReihe)) return Nein(Naechster(s, a.Block, b.BuchtX(ohne)));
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
            Wechsle(s, a.Block);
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
            if (t == s || (!GleicheGasse(t._block, block) && !GleicheGasse(t._zielBlock, block))) continue;
            long weit = Math.Abs((long)(GleicheGasse(t._block, block) ? t._x : t._zielX) - x);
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
                if (Traegt(s)) goto case Staplerphase.FahrtVoll;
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
                if (s._gang >= 0)
                {
                    // Mit Last in die andere Gasse
                    (s._zielX, s._zielSeite) = s._setzBucht < 0 ? (FahrzeugX(Verkehr.Finde(s._fahrzeug)!), 0) : (_plan.Bloecke[s._zielBlock].BuchtX(s._setzBucht), 1);
                    (s._s, s._tempo, s._weg) = (0, 0, null);
                    s._wechsel++;
                    Weiter(s, Staplerphase.Ausruecken, BogenMs);
                    break;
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
                    if (lkw._art == _v.Lkw) d.Erreiche(Station.AufLkw, takt);
                    if (lkw.Aufgabe == Aufgabe.Umlagern) d._lkw = 0; // bleibt im Hafen, der Block steht gleich fest
                    else VonDerKarte(lkw, d._ausfahrt);
                }
                else
                {
                    int lage = Hoehe(s._block, s._setzBucht, s._setzReihe);
                    _stapel[s._block][Index(s._block, s._setzBucht, s._setzReihe, lage)] = d._id;
                    d.Stelle(Ort.Lager, s._block, s._setzBucht, s._setzReihe, lage);
                    if (s._nimmBucht < 0) _angekuendigt[s._block]--;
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
        int gx = _plan.Gaenge[s._gang].X, halt = weg.Laenge;
        (s._grund, s._wartetAuf) = (0, 0);
        foreach (var (quer, vor, nach) in s._querungen)
        {
            if (s._s > nach) { foreach (var (strecke, _) in quer.Stellen) Verkehr.Oeffne(s._nr, strecke); continue; }
            if (s._s > vor || Verkehr.Gesperrt(s._nr, quer.Stellen[0].Strecke)) continue;
            if (vor - s._s < 12_000)
            {
                if (Verkehr.Sperre(quer.Stellen, Querbreite, s._nr) is not { } grund) continue;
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
        var quer = new List<(Querung, int, int)>();
        foreach (var (gang, querungen) in _plan.Verbindungen(s._block, s._zielBlock))
            if (gang == s._gang) foreach (var q in querungen)
            {
                var (vor, nach) = Ueber(s._weg, q);
                quer.Add((q, vor, nach));
            }
        s._querungen = [.. quer];
        return s._weg;
    }

    /// <summary>Wo er auf seinem Weg vor dieser Straße halten muss, und ab wo er sie wieder verlassen hat.</summary>
    private static (int Vor, int Nach) Ueber(Linie weg, Querung q)
    {
        int vor = 0, s = 0, strasseY = q.Y;
        while (s < weg.Laenge && Math.Abs(weg.Ort(s).Y - strasseY) >= Querhalt + q.Halb)
        {
            vor = s;
            s += 500;
        }
        bool nord = weg.Ort(0).Y < strasseY;
        while (s < weg.Laenge && (nord ? weg.Ort(s).Y - strasseY : strasseY - weg.Ort(s).Y) < Querfrei + q.Halb) s += 500;
        return (vor, Math.Min(s, weg.Laenge));
    }

    /// <summary>x der Containermitte im Koordinatenkreuz seines Blocks, bei einem Fahrzeugs, das in einer Haltebucht steht.</summary>
    private int FahrzeugX(Fahrzeug f) => _plan.Bloecke[f._block].Achse.Hier(_plan.Netz.Spuren[f._spuren[0]].Linie.Ort(f._s - _v.Arten[f._art].Mitte)).X;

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
