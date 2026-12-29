using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>
/// Reach Stacker können einander so zustellen, dass keiner mehr zu seinem Container kommt, und in vollen Lagern räumt mitunter einer hin, was der nächste
/// wieder zurückstellt. Wartet ein Fahrzeug zu lange, wird deshalb die kürzeste Folge von Zügen gesucht, nach der jemand den Container bewegen kann,
/// wie bei einem Schiebepuzzle. Hilft auch das nicht, geht er von Hand zu Hand.
/// Neues fängt in diesem Lager solange niemand an. Alle anderen Lager arbeiten weiter.
/// </summary>
public sealed partial class Hafen
{
    private const int Geduld = 240, GeduldFlach = 1_200; // so viele Takte wartet ein Fahrzeug, bis für seinen Container aufgeräumt wird, bei mehreren und bei einer Gasse
    private const int MeisteStellungen = 4_000;

    /// <summary>Was frei sein muss, damit ein Container bewegt werden kann: ein Stück Gasse, und wenn er in eine andere soll, dort auch eins.</summary>
    private readonly record struct Bedarf(int Block, int Von, int Bis, int Gang, int Nach, int NachVon, int NachBis);

    [NurHilfe] private readonly List<int> _aufraeumen = new(); // Lager, in denen gerade nur aufgeräumt wird

    private void RaeumeAuf(List<Auftrag> offen, long takt)
    {
        _aufraeumen.Clear();
        for (int v = 0; v < _plan.Bloecke.Length; v++)
        {
            if (_plan.Bloecke[v].Teil != 0) continue;
            int geduld = Gassen(_plan, v) > 1 ? Geduld : GeduldFlach;
            var alt = new List<Auftrag>();
            foreach (var a in offen)
                if (a.Fahrzeug != null && a.Ab == 0 && _plan.Bloecke[a.Block].Vorn == v && takt - a.Fahrzeug._seit > geduld) alt.Add(a);
            if (alt.Count > 0 && Raeume(v, alt, takt)) _aufraeumen.Add(v);
        }
    }

    private bool WirdGeraeumt(int block)
    {
        foreach (int v in _aufraeumen) if (ImLager(_plan, block, v)) return true;
        return false;
    }

    /// <summary>Falsch heißt: Hier ist nichts zu machen, dann gilt die gewöhnliche Verteilung.</summary>
    private bool Raeume(int vorn, List<Auftrag> alt, long takt)
    {
        var wer = new List<Stapler>();
        bool alleFrei = true;
        foreach (var s in _stapler)
        {
            if (!ImLager(_plan, s._block, vorn) && !ImLager(_plan, s._zielBlock, vorn)) continue;
            wer.Add(s);
            alleFrei &= s.Phase == Staplerphase.Bereit && s._ms >= s._dauer;
        }
        if (wer.Count is 0 or > 10) return false;
        if (!alleFrei)
        {
            // Vielleicht geht es schon an dem vorbei, der noch arbeitet
            foreach (var a in alt)
                foreach (var b in Bedarfe(a, takt))
                    foreach (var s in wer)
                        if (s.Phase == Staplerphase.Bereit && s._ms >= s._dauer && GleicheGasse(s._block, a.Block) && Erledige(s, a, b, takt)) return true;
            return true;
        }
        if (takt % 16 != 0) return true;
        foreach (var a in alt) if (Bedarfe(a, takt) is { Count: > 0 } bedarf && Zug(wer, vorn, a, bedarf, takt)) return true;
        foreach (var a in alt) if (Umweg(wer, a, takt)) return true;
        return false;
    }

    /// <summary>
    /// Der Container steht am einen Ende der Gasse, und Platz ist nur am anderen, wo der hiesige Reach Stacker nicht hinkommt. Dann stellt er ihn in die Mitte,
    /// und ist dort alles voll, holt der andere vorher etwas aus der Mitte an sein Ende.
    /// </summary>
    private bool Umweg(List<Stapler> alle, Auftrag a, long takt)
    {
        var wer = alle.FindAll(s => GleicheGasse(s._block, a.Block) && !Vorgemerkt(s));
        if (wer.Count < 2 || a.Nach >= 0 && a.Fahrzeug!.Aufgabe == Aufgabe.ZumLager) return false;
        var b = _plan.Bloecke[a.Block];
        if (a.Fahrzeug!.Aufgabe != Aufgabe.ZumLager)
        {
            var c = FindeContainer(a.Fahrzeug._bestellt)!;
            var was = ImWeg(c) ?? c;
            foreach (long rang in (ReadOnlySpan<long>)[Weiterreichen, Durchreichen])
                foreach (var s in wer) if (Plane(s, new Auftrag(null, was, a.Block, b.BuchtX(was._bucht), 0, rang), -1, takt)) return true;
        }
        // Erst stellen sich beide an ihre Enden, dann ist in der Mitte am meisten Platz
        wer.Sort(static (s, t) => s._x != t._x ? s._x.CompareTo(t._x) : s._nr.CompareTo(t._nr));
        if (wer[0]._x > b.VonX + 1_000 && Plane(wer[0], new Auftrag(null, null, a.Block, b.VonX, 1, 0), -1, takt)) return true;
        if (wer[^1]._x < b.BisX - 1_000 && Plane(wer[^1], new Auftrag(null, null, a.Block, b.BisX, 1, 0), -1, takt)) return true;
        foreach (long rang in (ReadOnlySpan<long>)[Weglegen, Wegraeumen])
            foreach (var s in wer)
            {
                // Notfalls auch dorthin, wo bald ein anderer etwas braucht, nur nicht an das Ende, an dem dieser Container steht
                if (rang == Wegraeumen && a.Fahrzeug.Aufgabe != Aufgabe.ZumLager && (s == wer[0]) == (b.BuchtX(FindeContainer(a.Fahrzeug._bestellt)!._bucht) < b.VonX / 2 + b.BisX / 2)) continue;
                foreach (var d in _container)
                    if (d.Ort == Ort.Lager && d._halter == a.Block && d._id != a.Fahrzeug._bestellt && ImWeg(d) == null && InDerMitte(b, d._bucht)
                        && Plane(s, new Auftrag(null, d, a.Block, b.BuchtX(d._bucht), 0, rang), -1, takt)) return true;
            }
        return false;
    }

    private bool Erledige(Stapler s, Auftrag a, Bedarf b, long takt)
    {
        if (Vorgemerkt(s) || !(b.Gang >= 0 ? Trage(s, a, b.Gang, takt) : Plane(s, a, -1, takt))) return false;
        a.Fahrzeug!._stapler = s._nr;
        return true;
    }

    private List<Bedarf> Bedarfe(Auftrag a, long takt)
    {
        var aus = new List<Bedarf>();
        bool hinein = a.Fahrzeug!.Aufgabe == Aufgabe.ZumLager;
        var c = FindeContainer(hinein ? a.Fahrzeug._container : a.Fahrzeug._bestellt)!;
        var weg = hinein ? null : ImWeg(c);
        if (a.Nach >= 0 && weg == null)
        {
            foreach (var (g, _) in _plan.Verbindungen(a.Block, a.Nach))
            {
                int gx = _plan.Gaenge[g].X, dort = hinein ? NaheStelle(a.Nach, gx, -1, c, takt) : FahrzeugX(a.Fahrzeug);
                if (dort != int.MinValue) aus.Add(new(a.Block, Math.Min(a.X, gx), Math.Max(a.X, gx), g, a.Nach, Math.Min(gx, dort), Math.Max(gx, dort)));
            }
            return aus;
        }
        var b = _plan.Bloecke[a.Block];
        int nimm = hinein ? a.X : b.BuchtX((weg ?? c)._bucht), setz = hinein ? NaheStelle(a.Block, a.X, -1, c, takt) : weg != null ? NaheStelle(a.Block, nimm, weg._bucht, weg, takt) : a.X;
        if (setz != int.MinValue) aus.Add(new(a.Block, Math.Min(a.X, Math.Min(nimm, setz)), Math.Max(a.X, Math.Max(nimm, setz)), -1, -1, 0, 0));
        return aus;
    }

    /// <summary>x der nächsten Bucht, in die dieser Container passt.</summary>
    private int NaheStelle(int block, int x, int ohne, Container c, long takt)
    {
        var b = _plan.Bloecke[block];
        int beste = int.MinValue;
        for (int i = 0; i < b.Buchten; i++)
        {
            int hier = b.BuchtX(i);
            if (beste != int.MinValue && Math.Abs(hier - x) >= Math.Abs(beste - x)) continue;
            if (FreierPlatz(block, x, ohne, c, takt, hier, hier).Item1 >= 0) beste = hier;
        }
        return beste;
    }

    /// <summary>
    /// Sucht in der Breite: Jeder darf an die Enden und in die Mitte jeder Gasse fahren, wenn auf dem Weg niemand steht. Ausgeführt wird nur der erste Zug,
    /// danach wird neu gesucht. Weil es immer die kürzeste Folge ist, fehlt mit jedem Zug einer weniger.
    /// </summary>
    private bool Zug(List<Stapler> wer, int vorn, Auftrag a, List<Bedarf> bedarf, long takt)
    {
        var orte = new List<(int Block, int X)>();
        for (int b = vorn; b < _plan.Bloecke.Length && _plan.Bloecke[b].Vorn == vorn; b++)
        {
            if (orte.Exists(o => GleicheGasse(o.Block, b))) continue;
            var k = _plan.Bloecke[b];
            orte.Add((b, k.VonX));
            orte.Add((b, k.BisX));
            orte.Add((b, k.VonX / 2 + k.BisX / 2));
        }
        // Ausweichen darf er auch in ein anderes Lager, in dem gerade niemand ist
        for (int b = 0; b < _plan.Bloecke.Length && orte.Count < 40; b++)
        {
            if (orte.Exists(o => GleicheGasse(o.Block, b)) || !_plan.Erreicht(vorn, b) || _stapler.Exists(s => GleicheGasse(s._block, b) || GleicheGasse(s._zielBlock, b))) continue;
            orte.Add((b, _plan.Bloecke[b].VonX));
            orte.Add((b, _plan.Bloecke[b].BisX));
        }
        int feste = orte.Count;
        long anfang = 0;
        for (int i = 0; i < wer.Count; i++)
        {
            orte.Add((wer[i]._block, wer[i]._x));
            anfang |= (long)(feste + i) << 6 * i;
        }
        if (orte.Count > 64) return false;
        (int Block, int X) Ort(long stellung, int i) => orte[(int)(stellung >> 6 * i & 63)];
        bool Frei(long stellung, int ich, int block, int lo, int hi)
        {
            for (int i = 0; i < wer.Count; i++)
                if (i != ich && Ort(stellung, i) is var o && GleicheGasse(o.Block, block) && o.X > lo - Standraum - Fahrraum && o.X < hi + Standraum + Fahrraum) return false;
            return true;
        }
        int Dort(long stellung, int ich, int block)
        {
            int n = 0;
            for (int i = 0; i < wer.Count; i++) if (i != ich && GleicheGasse(Ort(stellung, i).Block, block)) n++;
            return n;
        }

        var dran = new List<(long Stellung, int Vorher, int Wer, int Ort, int Gang)> { (anfang, -1, 0, 0, 0) };
        var schon = new HashSet<long> { anfang };
        for (int n = 0; n < dran.Count; n++)
        {
            long hier = dran[n].Stellung;
            foreach (var b in bedarf)
                for (int i = 0; i < wer.Count; i++)
                {
                    var o = Ort(hier, i);
                    if (Vorgemerkt(wer[i]) || !GleicheGasse(o.Block, b.Block) || !Frei(hier, i, b.Block, Math.Min(o.X, b.Von), Math.Max(o.X, b.Bis))) continue;
                    if (b.Gang >= 0 && (Dort(hier, i, b.Nach) >= JeBlock || !Frei(hier, i, b.Nach, b.NachVon, b.NachBis))) continue;
                    if (n == 0) { if (Erledige(wer[i], a, b, takt)) return true; continue; }
                    int erster = n;
                    while (dran[erster].Vorher != 0) erster = dran[erster].Vorher;
                    var zug = dran[erster];
                    return Plane(wer[zug.Wer], new Auftrag(null, null, orte[zug.Ort].Block, orte[zug.Ort].X, 1, 0), zug.Gang, takt);
                }
            if (dran.Count > MeisteStellungen) continue;
            for (int i = 0; i < wer.Count; i++)
            {
                var o = Ort(hier, i);
                for (int p = 0; p < feste; p++)
                {
                    var (block, x) = orte[p];
                    long neu = hier & ~(63L << 6 * i) | (long)p << 6 * i;
                    if (block == o.Block && x == o.X || schon.Contains(neu)) continue;
                    int gang = -1;
                    if (GleicheGasse(block, o.Block)) { if (!Frei(hier, i, block, Math.Min(x, o.X), Math.Max(x, o.X))) continue; }
                    else
                    {
                        if (Dort(hier, i, block) >= JeBlock) continue;
                        foreach (var (g, _) in _plan.Verbindungen(o.Block, block))
                        {
                            int gx = _plan.Gaenge[g].X;
                            if (Frei(hier, i, o.Block, Math.Min(o.X, gx), Math.Max(o.X, gx)) && Frei(hier, i, block, Math.Min(x, gx), Math.Max(x, gx))) { gang = g; break; }
                        }
                        if (gang < 0) continue;
                    }
                    schon.Add(neu);
                    dran.Add((neu, n, i, p, gang));
                }
            }
        }
        return false;
    }
}
