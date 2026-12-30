using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>
/// Wo Krane fahren und arbeiten. Hinter jeder geraden Kaikante liegt ein Streifen, auf dem sie hin und her fahren. An festen Standplätzen darauf laden sie um:
/// Neben jedem liegt eine Haltebucht am Fahrweg, oder eine Halde ist in Reichweite. Die Standplätze hängen nur vom Kai und von den Wegen ab, nicht davon, wie viele Krane es gibt.
/// </summary>
public sealed partial class Hafenplan
{
    /// <summary>So viel Platz braucht jeder Kran am Kai entlang, auch wenn er nichts zu tun hat.</summary>
    public const int Kranbreite = 16_000;
    /// <summary>So weit liegen zwei Standplätze mindestens auseinander. Mit Platz für zwei Fahrzeuge in der Haltebucht ist es mehr.</summary>
    public const int Standabstand = 40_000, WeiterStandabstand = 60_000;
    private const int Standraster = 5_000, KnappSchraeg = 14_000;
    /// <summary>Mehr Krane finden an einem Schiff nicht nebeneinander Platz.</summary>
    public const int HoechstensAmSchiff = 3;

    /// <summary>So viele Krane passen nebeneinander auf diese Bahn.</summary>
    public int Kranzahl(int bahn) => (Bahnen[bahn].Bis - Bahnen[bahn].Von) / Kranbreite + 1;

    /// <summary>So viele Krane können auf dieser Bahn zugleich an einem Schiff arbeiten, wenn es günstig liegt. 0, wenn hier keins mit dieser Ware anlegen kann.</summary>
    public int AmSchiff(int bahn, string ware)
    {
        int meiste = 0;
        for (int k = 0; k < Kanten.Length; k++)
        {
            if (Kanten[k].Ware != ware || Kanten[k].Kai != Bahnen[bahn].Kai) continue;
            for (int stelle = 0; stelle <= Kanten[k].Laenge; stelle += 5_000)
            {
                int hier = 0;
                foreach (int s in Bahnen[bahn].Plaetze) if (ReichtAn(s, k, stelle) && (ware != Vorgaben.Container || Staende[s].Spur >= 0)) hier++;
                meiste = Math.Max(meiste, hier);
            }
        }
        return Math.Min(meiste, HoechstensAmSchiff);
    }

    /// <summary>Die Richtung, in der Flächen in diesem Terminal liegen: am Kai entlang, das Land links.</summary>
    public Achse Richtung(int terminal) => Planer.Hauptrichtung(Terminals[terminal].Rand, Kais);

    /// <summary>In welchem Terminal liegt dieser Punkt? -1, wenn in keinem.</summary>
    public int TerminalBei((int X, int Y) p) => Array.FindIndex(Terminals, t => Geometrie.Innen(t.Rand, p.X, p.Y));

    /// <summary>Irgendein Punkt im Inneren, für Geräte, die nur wissen müssen, wohin sie gehören.</summary>
    public (int X, int Y) Mittendrin(int terminal)
    {
        var rand = Terminals[terminal].Rand;
        int x0 = int.MaxValue, x1 = int.MinValue, y0 = int.MaxValue, y1 = int.MinValue;
        foreach (var (x, y) in rand) (x0, x1, y0, y1) = (Math.Min(x0, x), Math.Max(x1, x), Math.Min(y0, y), Math.Max(y1, y));
        for (int teile = 2; teile <= 256; teile *= 2)
            for (int i = 1; i < teile; i += 2)
                for (int k = 1; k < teile; k++)
                {
                    var p = ((int)(x0 + ((long)x1 - x0) * i / teile), (int)(y0 + ((long)y1 - y0) * k / teile));
                    if (TerminalBei(p) == terminal) return p;
                }
        return rand[0];
    }

    private sealed partial class Planer
    {
        private readonly List<Kranbahn> _bahnen = [];
        private readonly List<Standplatz> _staende = [];
        private readonly List<Koerper> _buchten = []; // Haltebuchten, die von selbst entstehen. Sie weichen allem anderen

        /// <summary>Im Streifen der Krane steht nichts anderes. Straßen dürfen ihn queren, dort kommen Krane dann nicht vorbei.</summary>
        private void Streifenfrei()
        {
            foreach (var k in _kais)
            {
                var streifen = new Koerper(k.Werk, Werkart.Kran, [k.Von, k.Bis, k.Achse.Ab(k.Von, k.Laenge, Kranstreifen), k.Achse.Ab(k.Von, 0, Kranstreifen)]);
                foreach (var b in _koerper)
                    if (b.Art is not (Werkart.Strasse or Werkart.Tor or Werkart.Kaimauer) && b.Werk != k.Werk && b.Stoesst(streifen))
                        throw new Baufehler($"Hier fahren die Krane. Bis zur Kaikante bleiben {Kranstreifen / 1000} m frei.", b.Werk);
            }
        }

        private void Bahnen()
        {
            for (int kai = 0; kai < _kais.Count; kai++)
            {
                var k = _kais[kai];
                int von = -1, terminal = -1, letztes = 0;
                for (int x = KranVomEnde; ; x += 1_000)
                {
                    int hier = -1;
                    if (x <= k.Laenge - KranVomEnde)
                    {
                        var ecken = Standflaeche(k, x);
                        hier = TerminalAn(k.Achse.Ab(k.Von, x, KranVomKai));
                        foreach (var e in ecken) if (hier >= 0 && TerminalAn(e) != hier) hier = -1;
                        if (hier >= 0)
                        {
                            var feld = new Koerper(0, Werkart.Kran, ecken);
                            foreach (var b in _koerper) if (b.Art is Werkart.Strasse or Werkart.Tor && b.Stoesst(feld)) { hier = -1; break; }
                        }
                    }
                    if (von >= 0 && hier != terminal)
                    {
                        _bahnen.Add(new Kranbahn(kai, terminal, von, letztes, []));
                        von = -1;
                    }
                    if (von < 0 && hier >= 0) (von, terminal) = (x, hier);
                    letztes = x;
                    if (x > k.Laenge - KranVomEnde) break;
                }
            }
        }

        private static (int X, int Y)[] Standflaeche(Kaiplatz k, int x) => [k.Achse.Ab(k.Von, x - 7_000, KranVomKai - 7_000), k.Achse.Ab(k.Von, x + 7_000, KranVomKai - 7_000), k.Achse.Ab(k.Von, x + 7_000, KranVomKai + 7_000), k.Achse.Ab(k.Von, x - 7_000, KranVomKai + 7_000)];

        /// <summary>Liegt diese Haltebucht ganz im Terminal und steht dort nichts?</summary>
        private bool Buchtfrei((int X, int Y)[] ecken, int terminal)
        {
            foreach (var e in ecken) if (TerminalAn(e) != terminal) return false;
            var feld = new Koerper(0, Werkart.Kran, ecken);
            foreach (var b in _koerper) if (b.Art is not (Werkart.Strasse or Werkart.Kaimauer or Werkart.Kran) && b.Stoesst(feld)) return false;
            foreach (var b in _buchten) if (b.Stoesst(feld)) return false;
            return true;
        }

        private void Standplaetze(List<Haldenplatz> halden)
        {
            var stueck = new int[_kais.Count]; // das wievielte Stück seiner Mauer
            for (int i = 1; i < stueck.Length; i++) stueck[i] = _kais[i].Werk == _kais[i - 1].Werk ? stueck[i - 1] + 1 : 0;
            int spuren = _netz.Spuren.Count;
            for (int nr = 0; nr < _bahnen.Count; nr++)
            {
                var bahn = _bahnen[nr];
                var k = _kais[bahn.Kai];
                var hier = new List<Standplatz>();
                void Dazu(int x, int spur, (int X, int Y) uebergabe)
                {
                    var ort = k.Achse.Ab(k.Von, x, KranVomKai);
                    var (halde, grat) = HaldeBei(halden, ort, bahn.Terminal, uebergabe);
                    hier.Add(new Standplatz(nr, bahn.Kai, bahn.Terminal, x, ort, k.Achse, spur, uebergabe, halde, grat));
                }
                bool Fern(int x, int weit) => !hier.Exists(s => Math.Abs(s.X - x) < weit);

                // Fahrspuren, die am Kai entlangführen, die nächste zuerst
                var spurenHier = new List<(int Weit, int Spur, int Seite)>();
                for (int i = 0; i < spuren; i++)
                {
                    var s = _netz.Spuren[i];
                    if (s.Strasse < 0 || _netz.Strassen[s.Strasse] is not { Mitte: null, Abriss: false } strasse) continue;
                    var r = Achse.Von(s.Linie.Punkt(0), s.Linie.Punkt(s.Linie.Punkte - 1));
                    if (Math.Abs(r.Quer(k.Achse)) > 180_000) continue; // mehr als 10 Grad
                    var m = s.Linie.Ort(s.Laenge / 2);
                    var (mx, my) = k.Achse.Hier((long)m.X - k.Von.X, (long)m.Y - k.Von.Y);
                    int seite = r.Gleich(k.Achse) > 0 ? -1 : 1;
                    if (my < KranVomKai || my > 60_000 || mx < bahn.Von - s.Laenge || mx > bahn.Bis + s.Laenge || strasse.Beide && seite > 0) continue;
                    spurenHier.Add((my, i, seite));
                }
                spurenHier.Sort();
                foreach (var (_, i, seite) in spurenHier) Reihen(i, seite, Schraeg, Standraster);
                // An einem kurzen Kai geht es nur mit einer knappen Bucht
                if (hier.Count == 0) foreach (var (_, i, seite) in spurenHier) Reihen(i, seite, KnappSchraeg, 1_000);

                void Reihen(int i, int seite, int schraeg, int raster)
                {
                    var s = _netz.Spuren[i];
                    // Entweder passen überall zwei Fahrzeuge hintereinander, oder es werden mehr Plätze für je eins
                    var weite = Plaetze(Kranstand, WeiterStandabstand);
                    var enge = Plaetze(Stand, Standabstand);
                    bool zwei = weite.Count >= 2 || weite.Count == enge.Count;
                    foreach (int x in zwei ? weite : enge)
                    {
                        int stand = zwei ? Kranstand : Stand, von = Anfang(x, stand);
                        Spur bucht;
                        try { bucht = _netz.Bucht(s, von, seite, stand, zwei ? Kranplaetze : 1, v.Haltetempo, k.Werk, stueck[bahn.Kai] * 10_000 + x / 1_000, schraeg); }
                        catch (Baufehler) { continue; }
                        _buchten.Add(new Koerper(k.Werk, Werkart.Kran, Neben(s, von, von + stand + 2 * schraeg, seite, NebenInnen, NebenAussen)));
                        Dazu(x, bucht.Id, bucht.Linie.Ort(bucht.Neben!.Halt - v.Arten[v.Zugmaschine].Mitte));
                    }

                    int Anfang(int x, int stand) => StelleBei(s, k.Achse.Ab(k.Von, x, KranVomKai)) + v.Arten[v.Zugmaschine].Mitte - stand - schraeg;
                    List<int> Plaetze(int stand, int abstand)
                    {
                        var gut = new List<int>();
                        int mitte = -1;
                        for (int x = (bahn.Von + raster - 1) / raster * raster; x <= bahn.Bis; x += raster)
                        {
                            if (!Fern(x, Standabstand)) continue;
                            int von = Anfang(x, stand);
                            var p = k.Achse.Ab(k.Von, x, KranVomKai);
                            if (von < 0 || von + stand + 2 * schraeg > s.Laenge - Netz.Auslauf || s.Linie.Fuss(p.X, p.Y).Abstand is < 13_500 or > 38_000) continue;
                            if (!Buchtfrei(Neben(s, von + Anlauf, von + stand + 2 * schraeg - Anlauf, seite, NebenInnen, NebenAussen), bahn.Terminal)) continue;
                            if (mitte < 0 || Math.Abs(x - k.Laenge / 2) < Math.Abs(mitte - k.Laenge / 2)) mitte = x;
                            if (gut.Count == 0 || x - gut[^1] >= abstand) gut.Add(x);
                        }
                        if (gut.Count == 1) gut[0] = mitte; // einer allein reicht am weitesten, wenn er in der Mitte steht
                        return gut;
                    }
                }
                // Mit einem Greifer geht es auch ohne Fahrweg, wenn eine Halde in Reichweite ist
                for (int x = (bahn.Von + Standraster - 1) / Standraster * Standraster; x <= bahn.Bis; x += Standraster)
                {
                    var ort = k.Achse.Ab(k.Von, x, KranVomKai);
                    if (Fern(x, Standabstand) && HaldeBei(halden, ort, bahn.Terminal, ort).Halde >= 0) Dazu(x, -1, k.Achse.Ab(ort, 0, 14_000));
                }
                hier.Sort(static (a, b) => a.X.CompareTo(b.X));
                var nummern = new int[hier.Count];
                for (int i = 0; i < nummern.Length; i++) nummern[i] = _staende.Count + i;
                _staende.AddRange(hier);
                _bahnen[nr] = bahn with { Plaetze = nummern };
            }
        }

        private List<Kranplatz> Krane()
        {
            var krane = new List<Kranplatz>();
            foreach (var w in werke)
            {
                if (w.Art != Werkart.Kran) continue;
                var p = w.Punkt(0);
                int kai = -1, x = 0;
                for (int i = 0; i < _kais.Count; i++)
                {
                    var (laengs, quer) = _kais[i].Achse.Hier((long)p.X - _kais[i].Von.X, (long)p.Y - _kais[i].Von.Y);
                    if (Math.Abs(quer) < 1_000 && laengs >= 0 && laengs <= _kais[i].Laenge) (kai, x) = (i, laengs);
                }
                if (kai < 0) throw new Baufehler("Ein Mobilkran steht an einer Kaimauer.", w.Nr);
                int bahn = -1, weit = int.MaxValue;
                for (int i = 0; i < _bahnen.Count; i++)
                {
                    if (_bahnen[i].Kai != kai) continue;
                    int daneben = Math.Max(0, Math.Max(_bahnen[i].Von - x, x - _bahnen[i].Bis));
                    if (daneben < weit) (weit, bahn) = (daneben, i);
                }
                if (weit > 30_000) throw new Baufehler("Hinter der Kaikante braucht ein Mobilkran ein Terminal.", w.Nr);
                x = Math.Clamp(x, _bahnen[bahn].Von, _bahnen[bahn].Bis);
                int schon = 1;
                foreach (var a in krane) if (a.Bahn == bahn) schon++;
                if ((schon - 1) * Kranbreite > _bahnen[bahn].Bis - _bahnen[bahn].Von) throw new Baufehler("An diesem Kai stehen schon so viele Krane, wie nebeneinander passen.", w.Nr);
                string ware = w.Greifer ? v.Gueter[0].Name : Vorgaben.Container;
                var linie = Array.Find(v.Linien, l => l.Ware == ware) ?? throw new Baufehler($"Für {ware} kommt kein Schiff.", w.Nr);
                krane.Add(new Kranplatz(w.Nr, w.Name, _bahnen[bahn].Terminal, bahn, x, _kais[kai].Achse.Ab(_kais[kai].Von, x, KranVomKai), _kais[kai].Achse, w.Greifer, ware, Liegen(kai, linie, w.Nr), w.Abriss));
            }
            foreach (var a in _kanten)
                foreach (var b in _kanten)
                {
                    if (a.Kai == b.Kai) continue;
                    // Kein Schiff fährt durch ein anderes, das gerade festgemacht hat
                    if (Quert(a.Einlauf, b) || Quert(a.Auslauf, b)) throw new Baufehler($"Der Weg der Schiffe führt zu nah an {_kais[(a.Werk > b.Werk ? b : a).Kai].Name} vorbei.", Math.Min(a.Werk, b.Werk));
                }
            foreach (var k in _kanten)
            {
                _boden.BaggereWeg(k.Einlauf);
                _boden.BaggereWeg(k.Auslauf);
            }
            return krane;
        }

        /// <summary>Kommt man hier gerade aus einer anderen Bucht? Dann ist diese nur mit einer Runde außen herum zu erreichen.</summary>
        private bool GleichDahinter(int strecke, int von)
        {
            foreach (var b in _netz.Spuren) if (b.Neben is { } n && n.Nach == strecke && von >= n.NachStelle && von < n.NachStelle + 1_000) return true;
            return false;
        }

        /// <summary>
        /// Gibt es in einem Terminal mehr Zugmaschinen als Stellplätze, warten die übrigen in Buchten neben den Fahrwegen, und wenn dort kein Platz ist,
        /// neben eigenen Straßen im Terminal. Ein Parkplatz ist deshalb nicht Pflicht.
        /// Eine Straße nach draußen kommt zuletzt dran: Wer dort wartet, muss vor dem Tor wenden und steht den Lkw im Weg.
        /// </summary>
        private void Wartebuchten(List<Abstellplatz> plaetze)
        {
            int strecken = _netz.Spuren.Count;
            for (int t = 0; t < _terminals.Count; t++)
            {
                int fehlen = 0;
                foreach (var w in werke) if (w.Art == Werkart.Zugmaschine && TerminalAn(w.Punkt(0)) == t) fehlen++;
                foreach (var a in plaetze) if (a.Terminal == t && !a.Abriss) fehlen -= a.Plaetze;
                if (fehlen <= 0) continue;
                int nummer = 0;
                var drinnen = Drinnen(t);
                // Neben Fahrwegen nur rechts, neben eigenen Einbahnstraßen auch links
                foreach (var (eigene, innen, seite) in (ReadOnlySpan<(bool, bool, int)>)[(false, true, -1), (true, true, -1), (true, true, 1), (false, false, -1), (true, false, -1), (true, false, 1)])
                    for (int i = 0; i < strecken && fehlen > 0; i++)
                    {
                        var s = _netz.Spuren[i];
                        if (s.Strasse < 0 || drinnen[i] != innen) continue;
                        var strasse = _netz.Strassen[s.Strasse];
                        if (eigene ? strasse.Fahrweg != 0 || strasse.Mitte != null || strasse.Abriss || (seite > 0 && strasse.Beide) : strasse.Fahrweg == 0 || s.Name.A != _terminals[t].Werk) continue;
                        for (int von = 0; von + Buchtlaenge <= s.Laenge - Netz.Auslauf && fehlen > 0; von += eigene ? 5_000 : Buchtabstand)
                        {
                            var ecken = Neben(s, von + Anlauf, von + Buchtlaenge - Anlauf, seite, NebenInnen, NebenAussen);
                            if (!Buchtfrei(ecken, t) || GleichDahinter(s.Id, von) || (eigene && AmTor(s, von))) continue;
                            Spur bucht;
                            try { bucht = _netz.Bucht(s, von, seite, Stand, 1, v.Haltetempo, _terminals[t].Werk, nummer); }
                            catch (Baufehler) { continue; }
                            nummer++;
                            fehlen--;
                            _buchten.Add(new Koerper(_terminals[t].Werk, Werkart.Abstellplatz, ecken));
                            plaetze.Add(new Abstellplatz(_terminals[t].Werk, t, bucht.Id, 1, _terminals[t].Abriss));
                        }
                    }
            }
        }

        /// <summary>Die Strecken, auf die man von den Kranen aus kommt und von denen man zurückkommt, ohne das Terminal zu verlassen.</summary>
        private bool[] Drinnen(int t)
        {
            var spuren = _netz.Spuren;
            bool Innen(Spur s) => TerminalAn(s.Linie.Punkt(0)) == t && TerminalAn(s.Linie.Punkt(s.Linie.Punkte - 1)) == t;
            bool[] hin = new bool[spuren.Count], her = new bool[spuren.Count];
            foreach (var stand in _staende)
                if (stand.Terminal == t && stand.Spur >= 0 && spuren[stand.Spur].Neben is { } n) (hin[n.Nach], her[n.Von]) = (Innen(spuren[n.Nach]), Innen(spuren[n.Von]));
            for (bool neu = true; neu;)
            {
                neu = false;
                foreach (var s in spuren)
                    if (s.Kreuzung >= 0 && s.Neben == null && spuren[s.Von] is var von && spuren[s.Weiter[0]] is var nach)
                    {
                        if (hin[von.Id] && !hin[nach.Id] && Innen(nach)) neu = hin[nach.Id] = true;
                        if (her[nach.Id] && !her[von.Id] && Innen(von)) neu = her[von.Id] = true;
                    }
            }
            for (int i = 0; i < hin.Length; i++) hin[i] &= her[i];
            return hin;
        }

        /// <summary>Steht hier ein Tor, oder zu knapp dahinter? Neben einem Tor hält niemand.</summary>
        private bool AmTor(Spur s, int von)
        {
            foreach (var w in werke)
                if (w.Art == Werkart.Tor && s.Linie.Fuss(w.Punkt(0).X, w.Punkt(0).Y) is var f && f.Abstand < 8_000 && f.Stelle > von - 10_000 && f.Stelle < von + Buchtlaenge + 25_000) return true;
            return false;
        }
    }
}
