using System;
using System.Collections.Generic;
using System.IO;

namespace Portsim.Simulation;

/// <summary>
/// Der laufende Betrieb zieht in einen neuen Plan um. Nichts hält dafür an: Fahrzeuge, Schiffe, Geräte und Ladung bleiben, wo sie sind,
/// nur die Nummern, unter denen sie einander kennen, ändern sich.
/// </summary>
public sealed partial class Hafen
{
    [NurHilfe] private string[] _bereit = [];   // je Kran: was ihm zum Arbeiten fehlt, leer heißt nichts
    [NurHilfe] private int[][] _zugang = [];    // je Lager: Zufahrten, von denen ein Lkw hin und wieder hinaus kommt
    [NurHilfe] private bool _raeumt;             // ist irgendetwas zum Abriss vorgemerkt?
    [NurHilfe] private bool[] _versorgt = [];   // je Block: Kommt ein Reach Stacker hin?

    /// <summary>Was einem Kran noch fehlt, bevor ein Schiff kommt. Leer, wenn alles da ist.</summary>
    public string WasFehlt(int kran) => _bereit[kran];

    /// <summary>Was einem Lager noch fehlt, damit jemand etwas abholen kann. Leer, wenn alles da ist.</summary>
    public string WasLagerFehlt(int lager)
    {
        if (lager < _plan.Bloecke.Length && !_versorgt[lager]) return "Hier fehlt ein Reach Stacker.";
        return _zugang[lager].Length == 0 ? "Lkw finden von der Landstraße keinen Weg durch ein Tor hierher und wieder hinaus." : "";
    }

    private void Ueberblicke()
    {
        _raeumt = false;
        foreach (var w in _plan.Werke) _raeumt |= w.Abriss;
        var netz = _plan.Netz;
        _versorgt = new bool[_plan.Bloecke.Length];
        for (int b = 0; b < _versorgt.Length; b++) foreach (var s in _stapler) _versorgt[b] |= _plan.Schritt(s._zielBlock >= 0 ? s._zielBlock : s._block, b) >= 0;
        _zugang = new int[_plan.Bloecke.Length + _plan.Halden.Length][];
        for (int l = 0; l < _zugang.Length; l++)
        {
            var gut = new List<int>();
            bool raus = false;
            foreach (int a in _plan.Ausfahrten) raus |= netz.Erreichbar(Haltebuchten(l)[0], a);
            foreach (int z in _plan.Zufahrten)
            {
                bool fuehrt = false;
                foreach (var t in _plan.Tore) fuehrt |= Fuehrt(z, t, l);
                if (raus && fuehrt) gut.Add(z);
            }
            _zugang[l] = [.. gut];
        }
        _bereit = new string[_plan.Krane.Length];
        for (int k = 0; k < _bereit.Length; k++) _bereit[k] = Fehlt(_plan.Krane[k]);
        UeberblickeKanten();
    }

    private string Fehlt(Kranplatz p)
    {
        if (p.Abriss) return "Er wird abgerissen, sobald kein Schiff mehr hier liegt.";
        if (p.Kante < 0) return $"Die Kaimauer ist hier zu kurz für ein Schiff. Es braucht {_v.SchiffLaenge / 1000} m gerade Kante.";
        if (p.Greifer)
        {
            if (p.Halde < 0) return $"In Reichweite fehlt eine Halde. Der Greifer reicht {Hafenplan.Greifweite / 1000} m weit.";
            return _plan.Halden[p.Halde].Abriss ? "Seine Halde wird abgerissen." : WasLagerFehlt(_plan.Lager(p.Halde));
        }
        if (p.Spur < 0) return "Neben ihm fehlt eine gerade Straße, die am Kai entlangführt.";
        if (_plan.Netz.Strassen[_plan.Netz.Spuren[_plan.Netz.Spuren[p.Spur].Neben!.Von].Strasse].Abriss) return "Die Straße unter ihm wird abgerissen.";
        bool zug = false, weg = false;
        foreach (var z in _plan.Zugmaschinen) zug |= z.Terminal == p.Terminal && !z.Abriss;
        if (!zug) return "Im Terminal fehlt eine Zugmaschine.";
        foreach (var a in _plan.Abstellplaetze) weg |= a.Terminal == p.Terminal && !a.Abriss && _plan.Netz.Erreichbar(a.Spur, p.Spur);
        if (!weg) return "Vom Abstellplatz führt kein Weg zum Kran.";
        string grund = "Im Terminal fehlt ein Containerlager.";
        for (int b = 0; b < _plan.Bloecke.Length; b++)
        {
            var block = _plan.Bloecke[b];
            if (block.Terminal != p.Terminal || block.Abriss) continue;
            int halt = block.Haltebuchten[0];
            bool zurueck = false;
            foreach (var a in _plan.Abstellplaetze) zurueck |= a.Terminal == p.Terminal && !a.Abriss && _plan.Netz.Erreichbar(halt, a.Spur);
            if (!_plan.Netz.Erreichbar(p.Spur, halt) || !zurueck || !_plan.Netz.Erreichbar(halt, p.Spur)) { grund = "Vom Kran zum Lager und zurück führt kein Weg."; continue; }
            grund = WasLagerFehlt(b);
            if (grund.Length == 0) return "";
        }
        return grund;
    }

    // ------------------------------------------------------------- Zugmaschinen

    private int TerminalVon(Fahrzeug z)
    {
        foreach (var g in _plan.Zugmaschinen) if (g.Werk == z._werk) return g.Terminal;
        return -1;
    }

    /// <summary>Soll sie abgerissen werden, und gibt es im Terminal andere, die weitermachen? Dann nimmt sie keinen Auftrag mehr an.</summary>
    private bool Vorgemerkt(Fahrzeug z)
    {
        if (!_raeumt) return false;
        bool sie = false, andere = false;
        int terminal = TerminalVon(z);
        foreach (var g in _plan.Zugmaschinen)
        {
            if (g.Werk == z._werk) sie = g.Abriss;
            else andere |= g.Terminal == terminal && !g.Abriss;
        }
        return sie && andere;
    }

    /// <summary>Soll er abgerissen werden, und gibt es andere, die alle seine Blöcke erreichen?</summary>
    private bool Vorgemerkt(Stapler s)
    {
        if (!_raeumt || !_plan.Stapler[s._nr].Abriss) return false;
        foreach (var t in _stapler) if (!_plan.Stapler[t._nr].Abriss && _plan.Schritt(t._block, s._block) >= 0) return true;
        return false;
    }

    /// <summary>Stellt eine neue Zugmaschine auf den Abstellplatz, der dem Ort am nächsten liegt.</summary>
    private void StelleHin(Geraet g)
    {
        var plaetze = new List<(int Weit, int Nr)>();
        for (int i = 0; i < _plan.Abstellplaetze.Length; i++)
        {
            var a = _plan.Abstellplaetze[i];
            if (a.Terminal != g.Terminal || a.Abriss) continue;
            var p = _plan.Netz.Spuren[a.Spur].Linie.Ort(_plan.Netz.Spuren[a.Spur].Laenge / 2);
            plaetze.Add((Portsim.Simulation.Linie.Abstand(p.X, p.Y, g.Ort.X, g.Ort.Y), i));
        }
        plaetze.Sort();
        foreach (var (_, nr) in plaetze)
        {
            var a = _plan.Abstellplaetze[nr];
            int vergeben = 0, halt = _plan.Netz.Spuren[a.Spur].Neben!.Halt;
            foreach (var f in Verkehr.Fahrzeuge) if (f._ziel == a.Spur) vergeben++;
            for (int n = 0; vergeben < a.Plaetze && n < a.Plaetze; n++)
            {
                if (Verkehr.Setze(_v.Zugmaschine, a.Spur, halt - n * Hafenplan.Abstelllaenge) is not { } z) continue;
                (z._aufgabe, z._werk, z._halt) = ((int)Aufgabe.Abstellen, g.Werk, halt);
                return;
            }
        }
        throw new Baufehler("Auf den Abstellplätzen dieses Terminals ist gerade nichts frei.", g.Werk);
    }

    // ------------------------------------------------------------------ Umzug

    /// <summary>Derselbe Betrieb in einem neuen Plan. Der alte bleibt, wie er ist, falls ein <see cref="Baufehler"/> dazwischenkommt.</summary>
    /// <param name="teile">Straßen, die dabei geteilt oder wieder zusammengesetzt werden.</param>
    internal Hafen Umgezogen(Hafenplan neu, (int Alt, int Neu)[]? teile = null)
    {
        var m = new MemoryStream();
        Zustand(new Schreiber(m));
        m.Position = 0;
        var h = Leer(_plan);
        h.Zustand(new Leser(m));
        h.ZieheUm(neu, teile ?? []);
        return h;
    }

    private static int[] Nummern(int alt, int neu, Func<int, int> werkAlt, Func<int, int> werkNeu)
    {
        var wo = new int[alt];
        for (int i = 0; i < alt; i++)
        {
            wo[i] = -1;
            for (int k = 0; k < neu; k++) if (werkAlt(i) == werkNeu(k)) wo[i] = k;
        }
        return wo;
    }

    private void ZieheUm(Hafenplan neu, (int Alt, int Neu)[] teile)
    {
        var alt = _plan;
        int[] block = Nummern(alt.Bloecke.Length, neu.Bloecke.Length, i => alt.Bloecke[i].Werk * 16 + alt.Bloecke[i].Teil, i => neu.Bloecke[i].Werk * 16 + neu.Bloecke[i].Teil), halde = Nummern(alt.Halden.Length, neu.Halden.Length, i => alt.Halden[i].Werk, i => neu.Halden[i].Werk);
        int[] kran = Nummern(alt.Krane.Length, neu.Krane.Length, i => alt.Krane[i].Werk, i => neu.Krane[i].Werk), stapler = Nummern(alt.Stapler.Length, neu.Stapler.Length, i => alt.Stapler[i].Werk, i => neu.Stapler[i].Werk);
        int Lager(int nr) => nr < 0 ? -1 : nr < block.Length ? block[nr] : nr - block.Length < halde.Length && halde[nr - block.Length] >= 0 ? neu.Lager(halde[nr - block.Length]) : -1;
        int Raus(int spur, int id)
        {
            int nr = spur < alt.Netz.Spuren.Count ? Verkehr.Ausfahrt(neu.Netz, alt.Netz.Spuren[spur].Name, teile) : -1;
            return nr >= 0 ? nr : neu.Ausfahrten[id % neu.Ausfahrten.Length];
        }

        for (int i = Verkehr.Fahrzeuge.Count - 1; i >= 0; i--)
        {
            var f = Verkehr.Fahrzeuge[i];
            if (f._werk != 0 && !Array.Exists(neu.Zugmaschinen, z => z.Werk == f._werk)) Verkehr.Entferne(f);
        }
        Verkehr.ZieheUm(neu, stapler, teile);
        foreach (var f in Verkehr.Fahrzeuge)
        {
            f._block = Lager(f._block);
            f._kran = f._kran >= 0 && f._kran < kran.Length ? kran[f._kran] : -1;
            if (f._stapler >= 0) f._stapler = stapler[f._stapler];
            if (f._nutzlast > 0) f._ausfahrt = Raus(f._ausfahrt, f._id);
        }
        foreach (var c in _container)
        {
            c._ausfahrt = Raus(c._ausfahrt, c._id);
            if (c.Ort is Ort.Lager or Ort.Kran) c._halter = block[c._halter];
            else if (c.Ort == Ort.Stapler) c._halter = stapler[c._halter];
        }
        foreach (var l in _lieferungen)
            foreach (var t in l._teile)
                if ((Ort)t._ort is Ort.Lager or Ort.Radlader) t._halter = halde[t._halter];
                else if ((Ort)t._ort == Ort.Kran) t._halter = kran[t._halter];

        var (stapel, angekuendigt) = (new int[neu.Bloecke.Length][], new int[neu.Bloecke.Length]);
        for (int b = 0; b < stapel.Length; b++) stapel[b] = new int[neu.Bloecke[b].Plaetze];
        for (int b = 0; b < block.Length; b++) if (block[b] >= 0) (stapel[block[b]], angekuendigt[block[b]]) = (_stapel[b], _angekuendigt[b]);
        (_stapel, _angekuendigt) = (stapel, angekuendigt);

        var krane = new Kran?[neu.Krane.Length];
        for (int k = 0; k < kran.Length; k++)
        {
            if (kran[k] < 0) continue;
            var (ich, p) = (_krane[k], neu.Krane[kran[k]]);
            krane[kran[k]] = ich;
            ich._nr = kran[k];
            if (ich._halde >= 0) ich._halde = halde[ich._halde];
            if (!p.Greifer && ich._fahrzeug == 0) (ich._lx, ich._ly) = p.Uebergabe;
        }
        for (int k = 0; k < krane.Length; k++) krane[k] ??= NeuerKran(neu.Krane[k], k);
        _krane.Clear();
        foreach (var k in krane) _krane.Add(k!);

        foreach (var s in _schiffe)
        {
            if (s._platz < 0) continue;
            var a = alt.Kanten[s._platz];
            Liegekante? b = null;
            int nr = -1, stelle = 0;
            for (int i = 0; i < neu.Kanten.Length; i++)
            {
                var n = neu.Kanten[i];
                if (n.Werk != a.Werk || n.Ware != a.Ware || n.Bug != a.Bug) continue;
                var o = a.Ort(s._stelle);
                var (laengs, quer) = n.Bug.Hier((long)o.X - n.Null.X, (long)o.Y - n.Null.Y);
                if (Math.Abs(quer) < 20 && laengs >= -20 && laengs <= n.Laenge + 20) (b, nr, stelle) = (n, i, Math.Clamp(laengs, 0, n.Laenge));
            }
            bool faehrt = s.Phase == Schiffsphase.Einlauf ? s._s > _v.Warteplatz && (b == null || !Gleich(a.Einlauf, b.Einlauf)) : s.Phase is Schiffsphase.Ablegen or Schiffsphase.Auslauf && (b == null || !Gleich(a.Auslauf, b.Auslauf));
            if (faehrt || b == null && s.Phase != Schiffsphase.Einlauf) throw new Baufehler("Hier ist gerade ein Schiff unterwegs.", a.Werk);
            (s._platz, s._stelle) = (nr, stelle);
        }

        for (int h = 0; h < halde.Length; h++) if (halde[h] >= 0) (_halden[h]._platz, _lader[h]._nr) = (neu.Halden[halde[h]], halde[h]);
        var (berge, lader) = (new Halde?[neu.Halden.Length], new Radlader?[neu.Halden.Length]);
        for (int h = 0; h < halde.Length; h++) if (halde[h] >= 0) (berge[halde[h]], lader[halde[h]]) = (_halden[h], _lader[h]);
        _halden.Clear();
        _lader.Clear();
        for (int h = 0; h < berge.Length; h++)
        {
            _halden.Add(berge[h] ?? new Halde(neu.Halden[h]));
            _lader.Add(lader[h] ?? NeuerRadlader(neu, h));
        }
        ZieheStaplerUm(neu, block, stapler);

        // Was ein Schiff am Kai noch zum Löschen braucht, bleibt so lange stehen
        for (int k = 0; k < kran.Length; k++)
        {
            if (kran[k] < 0 || !Beliefert(alt, alt.Krane[k]) || Beliefert(neu, neu.Krane[kran[k]])) continue;
            var p = neu.Krane[kran[k]];
            bool gebraucht = _krane[kran[k]].Phase != Kranphase.Bereit;
            foreach (var s in _schiffe) gebraucht |= Unterwegs(s) && s._platz == p.Kante && s.Phase < Schiffsphase.Losmachen && neu.ReichtAn(p, s._stelle);
            if (gebraucht) throw new Baufehler($"{alt.Krane[k].Name} entlädt gerade ein Schiff und braucht das noch.", alt.Krane[k].Werk);
        }

        _plan = neu;
        foreach (var g in neu.Zugmaschinen)
        {
            bool da = false;
            foreach (var f in Verkehr.Fahrzeuge) da |= f._werk == g.Werk;
            if (!da) StelleHin(g);
        }
        Ueberblicke();
    }

    /// <summary>Findet das, was dieser Kran vom Schiff hebt, einen Weg ins Lager und kommt die Zugmaschine zurück? Vorgemerktes zählt mit.</summary>
    private static bool Beliefert(Hafenplan plan, Kranplatz p)
    {
        if (p.Greifer) return p.Halde >= 0;
        if (p.Spur < 0) return false;
        foreach (var b in plan.Bloecke)
            if (b.Terminal == p.Terminal && plan.Netz.Weg(p.Spur, b.Haltebuchten[0]) != int.MaxValue && plan.Netz.Weg(b.Haltebuchten[0], p.Spur) != int.MaxValue) return true;
        return false;
    }

    private static bool Gleich(Linie a, Linie b)
    {
        if (a.Punkte != b.Punkte) return false;
        for (int i = 0; i < a.Punkte; i++) if (a.Punkt(i) != b.Punkt(i)) return false;
        return true;
    }

    private void ZieheStaplerUm(Hafenplan neu, int[] block, int[] stapler)
    {
        var alt = _plan;
        static Baufehler Unterwegs(int werk) => new("Hier fährt gerade ein Reach Stacker. Gleich noch einmal versuchen.", werk);
        var alle = new Stapler?[neu.Stapler.Length];
        foreach (var s in _stapler)
        {
            int nr = stapler[s._nr];
            if (nr < 0) continue;
            int werk = alt.Stapler[s._nr].Werk, vorher = s._block;
            if (s._wartetAuf < 0) s._wartetAuf = -1 - Math.Max(0, stapler[-1 - s._wartetAuf]);
            var ziel = s._zielBlock;
            s._block = block[s._block];
            if (s._block < 0) throw Unterwegs(werk);
            if (ziel >= 0)
            {
                // Er wechselt gerade den Block: Der Quergang und die Straßen, über die er führt, müssen bleiben, wie sie sind
                s._zielBlock = block[ziel];
                if (s._zielBlock < 0) throw Unterwegs(werk);
                var gang = alt.Gaenge[s._gang];
                Querung[]? frueher = null, jetzt = null;
                foreach (var (g, q) in alt.Verbindungen(vorher, ziel)) if (g == s._gang) frueher = q;
                foreach (var (g, q) in neu.Verbindungen(s._block, s._zielBlock)) if (neu.Gaenge[g].Achse == gang.Achse && neu.Gaenge[g].X == gang.X) (s._gang, jetzt) = (g, q);
                if (jetzt == null || frueher == null || jetzt.Length != frueher.Length) throw Unterwegs(werk);
                for (int i = 0; i < jetzt.Length; i++) if (Math.Abs(jetzt[i].Y - frueher[i].Y) > 20 || jetzt[i].Stellen.Length != frueher[i].Stellen.Length) throw Unterwegs(werk);
                s._weg = null;
            }
            else
            {
                // Ist er gerade zwischen zwei Blöcken derselben Gasse, darf sie nicht zerschnitten werden
                var b = neu.Bloecke[s._block];
                if (Math.Min(s._x, s._zielX) < b.VonX - 15_000 || Math.Max(s._x, s._zielX) > b.BisX + 15_000)
                {
                    bool ganz = true;
                    for (int i = 0; i < alt.Bloecke.Length; i++) if (alt.Bloecke[i].Gasse == alt.Bloecke[vorher].Gasse) ganz &= block[i] >= 0 && neu.Bloecke[block[i]].Gasse == b.Gasse;
                    if (!ganz) throw Unterwegs(werk);
                }
            }
            s._nr = nr;
            alle[nr] = s;
        }
        // Wachsen Gassen zusammen, gilt die Höchstzahl für die neue
        for (int g = 0; g < neu.Bloecke.Length; g++)
        {
            int dort = 0;
            foreach (var s in alle) if (s != null && (neu.Bloecke[s._block].Gasse == g || s._zielBlock >= 0 && neu.Bloecke[s._zielBlock].Gasse == g)) dort++;
            if (dort > JeBlock) throw new Baufehler($"Damit wachsen zwei Gassen zusammen. In einer Gasse arbeiten höchstens {JeBlock} Reach Stacker.");
        }
        _stapler.Clear();
        var da = new List<Stapler>();
        foreach (var s in alle) if (s != null) da.Add(s);
        for (int i = 0; i < alle.Length; i++)
        {
            if (alle[i] is { } s) { _stapler.Add(s); continue; }
            var dazu = NeuerStapler(neu, neu.Stapler[i], da);
            dazu._nr = i;
            da.Add(dazu);
            _stapler.Add(dazu);
        }
    }

    // ----------------------------------------------------------------- Abriss

    /// <summary>
    /// Vorgemerkte Bauwerke, die jetzt verschwinden könnten, weil nichts mehr darin ist und niemand sie braucht.
    /// Ob es wirklich geht, zeigt erst der neue Plan.
    /// </summary>
    internal List<int> Abreissbar()
    {
        var weg = new List<int>();
        bool teile = false, krane = false; // sind noch Lager, Geräte oder Krane vorgemerkt?
        foreach (var w in _plan.Werke)
        {
            if (!w.Abriss) continue;
            bool leer = w.Art switch
            {
                Werkart.Strasse => !Verkehr.Benutzt(w.Nr),
                Werkart.Abstellplatz or Werkart.Stellplaetze => !Verkehr.Benutzt(w.Nr) && ParktWoanders(w.Nr),
                Werkart.Tor => TorLeer(w.Nr),
                Werkart.Kran => KranLeer(Array.FindIndex(_plan.Krane, k => k.Werk == w.Nr)),
                Werkart.Halde => HaldeLeer(Array.FindIndex(_plan.Halden, h => h.Werk == w.Nr)),
                Werkart.Zugmaschine => ZugLeer(w.Nr),
                Werkart.Stapler => StaplerFrei(Array.FindIndex(_plan.Stapler, s => s.Werk == w.Nr)),
                _ => true,
            };
#if !PROBE_ABRISS
            if (w.Art == Werkart.Containerlager) for (int b = 0; b < _plan.Bloecke.Length; b++) if (_plan.Bloecke[b].Werk == w.Nr) leer &= BlockLeer(b);
#endif
            if (leer) weg.Add(w.Nr);
        }
        // Eine Fläche geht erst mit dem letzten Teil, die Kaimauer erst mit dem letzten Kran und der Fläche dahinter
        foreach (var w in _plan.Werke)
        {
            if (!w.Abriss || weg.Contains(w.Nr)) continue;
            teile |= w.Art is not (Werkart.Strasse or Werkart.Tor);
            krane |= w.Art == Werkart.Kran;
        }
        if (teile) weg.RemoveAll(nr => Art(nr) == Werkart.Terminal);
        if (teile || krane) weg.RemoveAll(nr => Art(nr) == Werkart.Kaimauer);
        return weg;
    }

    private Werkart Art(int werk)
    {
        foreach (var w in _plan.Werke) if (w.Nr == werk) return w.Art;
        return 0;
    }

    /// <summary>Haben alle Zugmaschinen des Terminals auch ohne diesen Abstellplatz noch einen Platz? Sonst stünden sie nach der Arbeit auf der Straße.</summary>
    private bool ParktWoanders(int werk)
    {
        int terminal = -1;
        foreach (var a in _plan.Abstellplaetze) if (a.Werk == werk) terminal = a.Terminal;
        int plaetze = 0;
        foreach (var a in _plan.Abstellplaetze) if (a.Terminal == terminal && a.Werk != werk) plaetze += a.Plaetze;
        foreach (var z in _plan.Zugmaschinen) if (z.Terminal == terminal) plaetze--;
        return plaetze >= 0;
    }

    private bool TorLeer(int werk)
    {
        foreach (var f in Verkehr.Fahrzeuge) if (f._tor == werk && f.Aufgabe is Aufgabe.ZumTor or Aufgabe.AmTor) return false;
        return true;
    }

    private bool KranLeer(int kran)
    {
        var k = _krane[kran];
        if (k.Phase != Kranphase.Bereit || k._container != 0 || k._menge != 0 || k._fahrzeug != 0) return false;
        bool letzter = true; // solange an der Kante noch jemand liegt oder fährt, bleibt einer
        for (int p = 0; p < _krane.Count; p++) letzter &= p == kran || _plan.Krane[p].Kante != _plan.Krane[kran].Kante || _plan.Krane[p].Abriss;
        foreach (var s in _schiffe)
            if (Unterwegs(s) && s._platz == _plan.Krane[kran].Kante && (letzter || s.Phase < Schiffsphase.Losmachen && Reicht(kran, s) && NurEr(kran, s))) return false;
        foreach (var f in Verkehr.Fahrzeuge) if (f.Aufgabe == Aufgabe.ZumKran && f._kran == kran) return false;
        return _plan.Krane[kran].Spur < 0 || !Verkehr.Benutzt(_plan.Krane[kran].Werk);
    }

    private bool HaldeLeer(int halde)
    {
        if (_halden[halde].Menge != 0 || _lader[halde].Phase != Laderphase.Bereit || _lader[halde]._menge != 0) return false;
        foreach (var k in _krane) if (k._menge != 0 && k._halde == halde || _plan.Krane[k._nr].Halde == halde && !KranLeer(k._nr)) return false;
        foreach (var f in Verkehr.Fahrzeuge) if (f._nutzlast > 0 && f._block == _plan.Lager(halde) && f.Aufgabe != Aufgabe.ZumRand) return false;
        return !Verkehr.Benutzt(_plan.Halden[halde].Werk);
    }

    private bool ZugLeer(int werk)
    {
        foreach (var f in Verkehr.Fahrzeuge)
        {
            if (f._werk != werk) continue;
            if (f.Aufgabe != Aufgabe.Abstellen || f._container != 0 || f._tempo != 0) return false;
            if (Vorgemerkt(f)) return true;
            // Die letzte im Terminal bleibt, solange noch ein Schiff auf sie wartet
            int terminal = TerminalVon(f);
            for (int k = 0; k < _krane.Count; k++)
            {
                if (_plan.Krane[k].Terminal != terminal || _plan.Krane[k].Greifer) continue;
                if (_krane[k]._container != 0) return false;
                foreach (var s in _schiffe) if (Unterwegs(s) && !s.Leer && Reicht(k, s)) return false;
            }
            return true;
        }
        return true;
    }

    private bool StaplerFrei(int nr)
    {
        var s = _stapler[nr];
        if (s.Phase != Staplerphase.Bereit || s._container != 0 || s._fahrzeug != 0) return false;
        if (Vorgemerkt(s)) return true;
        // Der letzte bleibt, bis in allen Blöcken, die er erreicht, nichts mehr steht
        for (int b = 0; b < _plan.Bloecke.Length; b++) if (_plan.Schritt(s._block, b) >= 0 && !BlockGeraeumt(b)) return false;
        return true;
    }

    private bool BlockGeraeumt(int block)
    {
        if (_angekuendigt[block] != 0) return false;
        foreach (int c in _stapel[block]) if (c != 0) return false;
        foreach (var k in _krane) if (k._container != 0 && FindeContainer(k._container)!._halter == block) return false;
        foreach (var f in Verkehr.Fahrzeuge) if (f._block == block && f.Aufgabe is Aufgabe.ZumLager or Aufgabe.Holen or Aufgabe.Umlagern) return false;
        return true;
    }

    private bool BlockLeer(int block)
    {
        if (!BlockGeraeumt(block) || Verkehr.Benutzt(_plan.Bloecke[block].Werk)) return false;
        foreach (var s in _stapler)
            if ((s._block == block || s._zielBlock == block) && !(_plan.Stapler[s._nr].Abriss && StaplerFrei(s._nr))) return false;
        return true;
    }

    /// <summary>Steht ein Reach Stacker ohne Arbeit in einem leeren Block, der weg soll, fährt er in einen anderen.</summary>
    private void SchickeStaplerWeg(long takt)
    {
        foreach (var s in _stapler)
        {
            if (s.Phase != Staplerphase.Bereit || s._ms < s._dauer || !_plan.Bloecke[s._block].Abriss || !BlockGeraeumt(s._block) || _plan.Stapler[s._nr].Abriss) continue;
            for (int b = 0; b < _plan.Bloecke.Length; b++)
            {
                if (_plan.Bloecke[b].Abriss || _plan.Schritt(s._block, b) is not (>= 0 and var hin)) continue;
                var ziel = _plan.Bloecke[hin];
                var hinueber = new Auftrag(null, null, hin, Math.Clamp(s._x, ziel.VonX, ziel.BisX), 1, 0);
                if (GleicheGasse(s._block, hin) ? Plane(s, hinueber, -1, takt) : Beginne(s, hinueber, takt)) break;
            }
        }
    }
}
