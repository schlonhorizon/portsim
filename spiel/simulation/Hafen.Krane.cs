using System;
using System.Collections.Generic;
using System.Numerics;

namespace Portsim.Simulation;

/// <summary>
/// Krane fahren am Kai dorthin, wo ein Schiff liegt. Jeder arbeitet an einem Standplatz, und keiner überholt einen anderen.
/// Wer nichts zu tun hat, rückt so weit zur Seite, dass die anderen Platz haben.
/// </summary>
public sealed partial class Hafen
{
    private const int KranWeg = 500;               // mm je Takt, also 1 m/s
    private const int Lohnt = 4;                   // so viele Hübe müssen je Kran noch übrig sein, damit ein weiterer dazukommt

    [NurHilfe] private string[] _staendeFehlt = []; // je Standplatz erst für Container, dann für Schüttgut: was dort fehlt
    [NurHilfe] private int[][] _direkt = [];       // je Standplatz: Zufahrten, von denen ein Kipper bis neben den Kran und wieder hinaus kommt

    /// <summary>Der Standplatz, an dem der Kran arbeitet oder zu dem er gerade fährt, sonst null.</summary>
    public Standplatz? Stand(int kran) => _krane[kran]._stand >= 0 ? _plan.Staende[_krane[kran]._stand] : null;

    /// <summary>Wo der Kran gerade ist.</summary>
    public (int X, int Y) Kranort(int kran)
    {
        var kai = _plan.Kais[_plan.Bahnen[_plan.Krane[kran].Bahn].Kai];
        return kai.Achse.Ab(kai.Von, _krane[kran]._x, Hafenplan.KranVomKai);
    }

    /// <summary>Steht er an seinem Standplatz?</summary>
    private bool Da(Kran k) => k._stand >= 0 && k._x == _plan.Staende[k._stand].X;

    private int Kranspur(int kran) => _krane[kran]._stand >= 0 ? _plan.Staende[_krane[kran]._stand].Spur : -1;

    private bool Kannweg(Kran k) => k.Phase == Kranphase.Bereit && k._container == 0 && k._menge == 0 && k._fahrzeug == 0;

    // ------------------------------------------------------------ Was fehlt?

    private void UeberblickeStaende()
    {
        var netz = _plan.Netz;
        _direkt = new int[_plan.Staende.Length][];
        _staendeFehlt = new string[2 * _direkt.Length];
        for (int s = 0; s < _direkt.Length; s++)
        {
            var p = _plan.Staende[s];
            var gut = new List<int>();
            bool raus = false;
            if (p.Spur >= 0)
            {
                foreach (int a in _plan.Ausfahrten) raus |= netz.Erreichbar(p.Spur, a);
                foreach (int z in _plan.Zufahrten)
                {
                    bool fuehrt = false;
                    foreach (var t in _plan.Tore) fuehrt |= !t.Abriss && netz.Erreichbar(z, t.Spur) && netz.Erreichbar(t.Spur, p.Spur);
                    if (raus && fuehrt) gut.Add(z);
                }
            }
            _direkt[s] = [.. gut];
            _staendeFehlt[2 * s] = FehltFuerContainer(p);
            _staendeFehlt[2 * s + 1] = p.Halde >= 0 && !_plan.Halden[p.Halde].Abriss && WasLagerFehlt(_plan.Lager(p.Halde)) is var fehlt
                ? _direkt[s].Length > 0 ? "" : fehlt
                : _direkt[s].Length > 0 ? "" : p.Spur >= 0 ? "Kipper finden von der Landstraße keinen Weg durch ein Tor bis neben den Kran und wieder hinaus." : $"Der Greifer braucht einen Fahrweg neben sich oder eine Halde. Er reicht {Hafenplan.Greifweite / 1000} m weit.";
        }
    }

    private string FehltFuerContainer(Standplatz p)
    {
        if (p.Spur < 0) return "Hinter dem Kran ist kein Platz für einen Fahrweg.";
        bool zug = false, weg = false;
        foreach (var z in _plan.Zugmaschinen) zug |= z.Terminal == p.Terminal && !z.Abriss;
        string grund = "Im Terminal fehlt ein Containerlager.";
        for (int b = 0; b < _plan.Bloecke.Length; b++)
        {
            var block = _plan.Bloecke[b];
            if (block.Terminal != p.Terminal || block.Abriss) continue;
            if (!zug) return "Im Terminal fehlt eine Zugmaschine.";
            int halt = block.Haltebuchten[0];
            if (!_plan.Netz.Erreichbar(p.Spur, halt) || !_plan.Netz.Erreichbar(halt, p.Spur)) { grund = "Vom Kran zum Lager und zurück führt kein Weg."; continue; }
            weg = false;
            foreach (var a in _plan.Abstellplaetze) weg |= a.Terminal == p.Terminal && !a.Abriss && _plan.Netz.Erreichbar(a.Spur, p.Spur) && _plan.Netz.Erreichbar(halt, a.Spur);
            if (!weg) { grund = "Die Zugmaschinen haben keinen Stellplatz, von dem sie zum Kran kommen."; continue; }
            grund = WasLagerFehlt(b);
            if (grund.Length == 0) return "";
        }
        return grund;
    }

    /// <summary>Was an diesem Standplatz noch fehlt, damit ein Kran dort arbeiten kann. Leer, wenn alles da ist.</summary>
    public string WasStandFehlt(int stand, bool greifer) => _staendeFehlt[2 * stand + (greifer ? 1 : 0)];

    private string Fehlt(Kranplatz p)
    {
        if (p.Abriss) return "Er wird abgerissen, sobald kein Schiff mehr hier liegt.";
        if (p.Kante < 0) return $"Die Kaimauer ist hier zu kurz für ein Schiff. Es braucht {_v.SchiffLaenge / 1000} m gerade Kante.";
        string grund = p.Greifer ? $"Der Greifer braucht einen Fahrweg neben sich oder eine Halde. Er reicht {Hafenplan.Greifweite / 1000} m weit." : "Hinter der Kaikante ist kein Platz für einen Fahrweg.";
        bool erster = true;
        foreach (int s in _plan.Bahnen[p.Bahn].Plaetze)
        {
            string hier = WasStandFehlt(s, p.Greifer);
            if (hier.Length == 0) return "";
            if (erster) grund = hier;
            erster = false;
        }
        return grund;
    }

    /// <summary>Kann ein Kran hier umladen? Zur Not zählt auch, was abgerissen werden soll: Ein Schiff, das schon liegt, wird noch fertig.</summary>
    private static bool Taugt(Hafenplan plan, Standplatz p, bool greifer)
    {
        if (greifer)
        {
            if (p.Halde >= 0) return true;
            if (p.Spur < 0) return false;
            foreach (int a in plan.Ausfahrten) if (plan.Netz.Weg(p.Spur, a) != int.MaxValue) return true;
            return false;
        }
        if (p.Spur < 0) return false;
        foreach (var b in plan.Bloecke)
            if (b.Terminal == p.Terminal && plan.Netz.Weg(p.Spur, b.Haltebuchten[0]) != int.MaxValue && plan.Netz.Weg(b.Haltebuchten[0], p.Spur) != int.MaxValue) return true;
        return false;
    }

    /// <summary>Kommen Krane von brauchbaren Standplätzen aus an jede Ladestelle eines Schiffs, das hier liegt?</summary>
    private static bool Deckt(Hafenplan plan, int kante, int stelle, Func<int, bool> brauchbar)
    {
        for (int i = 0; i < plan.Ladepunkte(plan.Kanten[kante].Ware); i++)
        {
            bool gut = false;
            for (int s = 0; s < plan.Staende.Length && !gut; s++) gut = plan.Reicht(s, kante, stelle, i) && brauchbar(s);
            if (!gut) return false;
        }
        return true;
    }

    /// <summary>Gibt es auf der Bahn dieses Standplatzes einen Kran für diese Ware?</summary>
    private static bool HatKran(Hafenplan plan, int stand, string ware)
    {
        foreach (var k in plan.Krane) if (k.Bahn == plan.Staende[stand].Bahn && k.Ware == ware) return true;
        return false;
    }

    private static bool WirdFertig(Hafenplan plan, int kante, int stelle)
    {
        string ware = plan.Kanten[kante].Ware;
        return Deckt(plan, kante, stelle, s => Taugt(plan, plan.Staende[s], ware != Vorgaben.Container) && HatKran(plan, s, ware));
    }

    // ------------------------------------------------------------- Verteilen

    /// <summary>Die Ladestellen dieses Schiffs, an die man von diesem Standplatz kommt und an denen noch etwas liegt.</summary>
    private ulong Arbeit(int stand, Schiff s, ulong belegt)
    {
        ulong dort = 0;
        if (belegt == 0 || _plan.Staende[stand].Kai != _plan.Kanten[s._platz].Kai) return 0;
        int zahl = _plan.Ladepunkte(_plan.Kanten[s._platz].Ware);
        for (int i = 0; i < zahl; i++) if ((belegt >> i & 1) != 0 && _plan.Reicht(stand, s._platz, s._stelle, i)) dort |= 1UL << i;
        return dort;
    }

    private bool Erwartet(Schiff s) => s._platz >= 0 && !s.Leer && s.Phase < Schiffsphase.Losmachen;

    private void VerteileKrane()
    {
        for (int bahn = 0; bahn < _plan.Bahnen.Length; bahn++)
        {
            var hier = new List<Kran>();
            foreach (var k in _krane) if (_plan.Krane[k._nr].Bahn == bahn) hier.Add(k);
            bool frei = false; // Solange alle umladen, gibt es nichts zu verteilen
            foreach (var k in hier) frei |= Kannweg(k);
            if (!frei) continue;
            hier.Sort(static (a, b) => a._x != b._x ? a._x.CompareTo(b._x) : a._nr.CompareTo(b._nr));
            VerteileKrane(_plan.Bahnen[bahn], hier);
        }
    }

    private void VerteileKrane(Kranbahn bahn, List<Kran> hier)
    {
        var ziel = new int[hier.Count];    // Standplatz oder -1
        var schiffe = new List<Schiff>();
        foreach (var s in _schiffe) if (Erwartet(s) && _plan.Kanten[s._platz].Kai == bahn.Kai) schiffe.Add(s);
        var (belegt, versorgt, helfer) = (new ulong[schiffe.Count], new ulong[schiffe.Count], new int[schiffe.Count]);
        for (int n = 0; n < schiffe.Count; n++) belegt[n] = Belegt(schiffe[n]);
        bool Passt(int i, int n) => _plan.Krane[hier[i]._nr].Kante == schiffe[n]._platz;
        void Zaehle(int i)
        {
            for (int n = 0; n < schiffe.Count; n++)
            {
                if (!Passt(i, n) || Arbeit(ziel[i], schiffe[n], belegt[n]) is not (> 0 and var dort)) continue;
                versorgt[n] |= dort;
                helfer[n]++;
            }
        }
        for (int i = 0; i < ziel.Length; i++)
        {
            ziel[i] = hier[i]._stand;
            if (ziel[i] >= 0 && Kannweg(hier[i]))
            {
                bool arbeit = false;
                for (int n = 0; n < schiffe.Count; n++) arbeit |= Passt(i, n) && Arbeit(ziel[i], schiffe[n], belegt[n]) != 0;
                if (!arbeit || _plan.Krane[hier[i]._nr].Abriss && Ersatz(hier[i]._nr) || !Taugt(_plan, _plan.Staende[ziel[i]], _plan.Krane[hier[i]._nr].Greifer)) ziel[i] = -1;
            }
            if (ziel[i] >= 0) Zaehle(i);
        }
        // Was von welchem Standplatz aus zu tun ist, hängt nicht vom Kran ab. Einmal nachsehen reicht, und nur, wenn einer frei ist
        bool frei = false;
        for (int i = 0; i < ziel.Length; i++) frei |= ziel[i] < 0 && Kannweg(hier[i]);
        var zutun = frei ? new ulong[bahn.Plaetze.Length * schiffe.Count] : [];
        for (int i = 0; i < zutun.Length; i++) zutun[i] = Arbeit(bahn.Plaetze[i / schiffe.Count], schiffe[i % schiffe.Count], belegt[i % schiffe.Count]);
        for (int runde = 0; frei && schiffe.Count > 0 && runde < hier.Count; runde++)
        {
            int beste = -1, wo = -1;
            long bestens = 0;
            for (int i = 0; i < ziel.Length; i++)
            {
                var p = _plan.Krane[hier[i]._nr];
                if (ziel[i] >= 0 || !Kannweg(hier[i]) || p.Abriss && Ersatz(hier[i]._nr)) continue;
                for (int platz = 0; platz < bahn.Plaetze.Length; platz++)
                {
                    int s = bahn.Plaetze[platz];
                    if (Array.IndexOf(ziel, s) >= 0) continue;
                    for (int n = 0; n < schiffe.Count; n++)
                    {
                        if (!Passt(i, n) || zutun[platz * schiffe.Count + n] is not (> 0 and var dort) || !Taugt(_plan, _plan.Staende[s], p.Greifer)) continue;
                        int neu = BitOperations.PopCount(dort & ~versorgt[n]);
                        if (neu == 0 && (helfer[n] >= Hafenplan.HoechstensAmSchiff || Huebe(schiffe[n]) < Lohnt * (helfer[n] + 1) || BitOperations.PopCount(dort) < 2)) continue;
                        long wert = 10_000_000 + (neu > 0 ? 50_000_000 + neu * 5_000_000L : -helfer[n] * 2_000_000L) + (schiffe[n].Phase == Schiffsphase.Loeschen ? 20_000_000 : 0) - Math.Abs(_plan.Staende[s].X - hier[i]._x);
                        if (wert <= bestens) continue;
                        ziel[i] = s;
                        bool geht = Stelle(bahn, hier, ziel) != null;
                        ziel[i] = -1;
                        if (geht) (bestens, beste, wo) = (wert, i, s);
                    }
                }
            }
            if (beste < 0) break;
            ziel[beste] = wo;
            Zaehle(beste);
        }
        if (Stelle(bahn, hier, ziel) is not { } orte) return; // nach einem Umbau kann es kurz eng sein
        for (int i = 0; i < ziel.Length; i++)
        {
            var k = hier[i];
            k._zielX = orte[i];
            if (k._stand == ziel[i]) continue;
            k._stand = ziel[i];
            // Wer schon zu ihm unterwegs war, kommt mit
            foreach (var f in Verkehr.Fahrzeuge)
            {
                if (f._kran != k._nr) continue;
                if (f.Aufgabe == Aufgabe.ZumKran && f._container == 0) { if (Kranspur(k._nr) >= 0) ZumKran(f, k._nr); else NaechstesZiel(f); }
                else if (f.Aufgabe == Aufgabe.LadenAmKran && Kranspur(k._nr) >= 0) Verkehr.Schicke(f, Kranspur(k._nr));
            }
        }
    }

    private int Huebe(Schiff s) => s._menge > 0 ? s._menge / 15_000 : s._ladung.Count;

    /// <summary>Gibt es auf derselben Bahn einen anderen Kran, der dasselbe kann und bleibt?</summary>
    private bool Ersatz(int kran)
    {
        var p = _plan.Krane[kran];
        foreach (var a in _plan.Krane) if (a != p && a.Bahn == p.Bahn && a.Ware == p.Ware && !a.Abriss) return true;
        return false;
    }

    /// <summary>
    /// Wohin alle Krane einer Bahn fahren, wenn diese Standplätze vergeben sind. Wer keinen hat, bleibt stehen oder rückt nur so weit wie nötig.
    /// Null, wenn sie dafür nicht genug Platz haben, denn überholen können sie einander nicht.
    /// </summary>
    private int[]? Stelle(Kranbahn bahn, List<Kran> hier, int[] ziel)
    {
        int n = hier.Count;
        var (lo, hi) = (new int[n], new int[n]);
        int? Fest(int i) => ziel[i] >= 0 ? _plan.Staende[ziel[i]].X : Kannweg(hier[i]) ? null : hier[i]._x;
        for (int i = 0; i < n; i++)
        {
            lo[i] = i == 0 ? bahn.Von : lo[i - 1] + Hafenplan.Kranbreite;
            if (Fest(i) is not { } x) continue;
            if (x < lo[i]) return null;
            lo[i] = x;
        }
        for (int i = n - 1; i >= 0; i--)
        {
            hi[i] = i == n - 1 ? bahn.Bis : hi[i + 1] - Hafenplan.Kranbreite;
            if (Fest(i) is { } x) { if (x > hi[i]) return null; hi[i] = x; }
            if (lo[i] > hi[i]) return null;
        }
        var orte = new int[n];
        for (int i = 0; i < n; i++) orte[i] = Math.Clamp(hier[i]._x, i == 0 ? lo[i] : Math.Max(lo[i], orte[i - 1] + Hafenplan.Kranbreite), hi[i]);
        return orte;
    }

    private void BewegeKrane()
    {
        foreach (var k in _krane)
        {
            if (k._x == k._zielX || !Kannweg(k)) continue;
            k._x += Math.Clamp(k._zielX - k._x, -KranWeg, KranWeg);
            if (k._x == k._zielX) Richte(k, _plan);
        }
    }

    /// <summary>Der Ausleger zeigt in Ruhe dorthin, wo als Nächstes umgeladen wird.</summary>
    private void Richte(Kran k, Hafenplan plan)
    {
        var kai = plan.Kais[plan.Bahnen[plan.Krane[k._nr].Bahn].Kai];
        (k._sx, k._sy) = kai.Achse.Ab(kai.Von, k._x, -Hafenplan.LiegeplatzVomKai);
        (k._lx, k._ly) = kai.Achse.Ab(kai.Von, k._x, Hafenplan.KranVomKai + 14_000);
        (k._sz, k._lz) = (Kaihoehe, Kaihoehe + Ladehoehe);
        if (k._stand >= 0 && plan.Staende[k._stand] is { } p && p.X == k._x) (k._lx, k._ly) = p.Halde >= 0 && p.Spur < 0 ? p.Grat : p.Uebergabe;
    }

    /// <summary>Stellt einen neuen Kran auf seine Bahn, möglichst dorthin, wo er gekauft wurde.</summary>
    private static int FreieStelle(Hafenplan plan, int nr, List<(int Bahn, int X)> schon)
    {
        var p = plan.Krane[nr];
        var bahn = plan.Bahnen[p.Bahn];
        for (int weit = 0; weit <= bahn.Bis - bahn.Von; weit += 1_000)
            foreach (int x in (ReadOnlySpan<int>)[p.X + weit, p.X - weit])
            {
                bool frei = x >= bahn.Von && x <= bahn.Bis;
                foreach (var (b, dort) in schon) frei &= b != p.Bahn || Math.Abs(dort - x) >= Hafenplan.Kranbreite;
                if (frei) return x;
            }
        throw new Baufehler("Zwischen den Kranen ist gerade keine Lücke für einen weiteren.", p.Werk);
    }
}
