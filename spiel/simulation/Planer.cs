using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>
/// Macht aus einer Liste von Bauwerken einen <see cref="Hafenplan"/>. Passt etwas nicht zusammen, gibt es keinen Plan, sondern einen <see cref="Baufehler"/> mit dem Grund.
/// Unfertiges ist erlaubt: Ein Kran ohne Straße steht da und arbeitet nicht. Verboten ist nur, was sich überlappt oder was niemand befahren könnte.
/// </summary>
public sealed partial class Hafenplan
{
    // Maße, die für alle Häfen gelten, in mm
    public const int Strassenhalb = 4_300, Einbahnhalb = 2_600;
    private const int Knotenfang = 500, Randverlaengerung = 800_000, Wendekreis = 11_500, EngsterBogen = 20_000;
    private const long SpitzesterWinkel = 766_044;                       // Kosinus von 40 Grad
    private const int Buchtabstand = 40_000, Schraeg = 18_000, Stand = 17_000, Buchtlaenge = 2 * Schraeg + Stand, Kranstand = 35_000, Kranplaetze = 2;
    private const int Anlauf = 3_000;                                    // so weit liegt der Anfang einer Bucht noch ganz auf der Straße
    private const int Haldenabstand = 28_000, Haldenbuchten = 36_000, LaderAbstand = 7_500; // Mitte des Radladers bis zur Mitte des Kippers, wenn er ihn belädt
    public const int Abstelllaenge = 18_000;                            // je Zugmaschine auf einem langen Abstellplatz
    public const int KranVomKai = 14_000, LiegeplatzVomKai = 9_000, Kranabstand = 72_000, Greiferabstand = 40_000, KranVomEnde = 10_000;
    public const int Kranreich = 40_000;                                 // so weit am Kai entlang nach beiden Seiten kommt er noch an die Ladung
    internal const int Fahrlinie = 61_000;                               // so weit neben dem Liegeplatz fahren die Schiffe
    private const int Schiffsbogen = 200_000;
    public const int Greifweite = 46_000;
    private const int Gangabstand = 10_600, Ganghalb = 6_400, Gangweite = 60_000, Querbreite = 4_000;
    public const int KleinstesLager = 7, MeisteEcken = 20;
    private const int KuerzestesStueck = 10_000;
    private const int Lagergang = Gangabstand + 400 + Ganghalb, ZweiGaenge = 130_000; // Platz für den Quergang am Ende eines tiefen Lagers. Ab dieser Länge gibt es an beiden Enden einen
    private const int Durchfahrt = -2;                                   // Nummer von Grundflächen, auf denen Reach Stacker fahren, aber nichts gebaut wird

    /// <summary>Wie viele Buchten auf diese Länge passen. Bei tiefen Lagern geht Platz für die Quergänge ab.</summary>
    public static int Buchten(int laenge, int reihen) => Math.Min(60, (laenge + 50 - (reihen <= Block.Reihen ? 0 : laenge >= ZweiGaenge ? 2 * Lagergang : Lagergang)) / Block.Buchtbreite);

    /// <summary>Von der gedachten Mitte der Haltebuchten bis hinter die letzte Reihe oder Gasse.</summary>
    public static int Lagertiefe(int reihen)
    {
        int letzter = reihen / 2 - 1, gasse = Block.Ausladung + Block.Bogen + (letzter + 1) / 2 * Block.Gassenabstand;
        return gasse + (letzter % 2 == 0 ? Block.Ausladung + Block.Bogen + Block.Reihenabstand + 1_400 : Ganghalb);
    }

    public static Hafenplan Baue(Vorgaben v, Karte karte, IReadOnlyList<Bauwerk> werke) => new Planer(v, karte, werke).Baue();

    private sealed class Planer(Vorgaben v, Karte karte, IReadOnlyList<Bauwerk> werke)
    {
        private readonly List<Koerper> _koerper = [];
        private readonly List<Liegekante> _kanten = [];
        private readonly List<Kaiplatz> _kais = [];
        private readonly List<Terminalplatz> _terminals = [];
        private readonly List<(int X, int Y)> _wenden = []; // Enden von Sackgassen
        private Netz _netz = null!;
        private Gelaende _boden = null!;

        internal Hafenplan Baue()
        {
            var mauern = new List<Kaiplatz[]>();
            foreach (var w in werke) if (w.Art == Werkart.Kaimauer) mauern.Add(Kai(w));
            foreach (var m in mauern) _kais.AddRange(m);
            for (int i = 0; i < _kais.Count; i++)
                for (int k = 0; k < i; k++)
                    if (_kais[i].Werk != _kais[k].Werk && Geometrie.Stoesst(Mauer(_kais[i]), Mauer(_kais[k])) && !Beruehren(_kais[i], _kais[k])) throw new Baufehler($"Hier steht schon {_kais[k].Name}.", _kais[k].Werk);
            _boden = new Gelaende(karte);
            foreach (var m in mauern) _boden.Fuelle(m);
            foreach (var w in werke) if (w.Art == Werkart.Terminal) _terminals.Add(Terminal(w));
            foreach (var k in _kais) _boden.BaggereVor(k);

            Strassen();
            var halden = new List<Haldenplatz>();
            foreach (var w in werke) if (w.Art == Werkart.Halde) halden.Add(Halde(w));
            var krane = Krane(halden);
            var abstell = new List<Abstellplatz>();
            foreach (var w in werke)
                if (w.Art == Werkart.Abstellplatz) abstell.Add(Reihe(w));
                else if (w.Art == Werkart.Stellplaetze) Quer(w, abstell);
            var bloecke = new List<Block>();
            foreach (var w in werke) if (w.Art == Werkart.Containerlager) Lager(w, bloecke);
            foreach (var w in werke)
            {
                if (w.Art is not (Werkart.Licht or Werkart.Gebaeude)) continue;
                var p = w.Punkt(0);
                AufLand(p, w.Nr);
                var (hx, hy) = w.Art == Werkart.Gebaeude ? (17_300, 5_800) : w.Laterne ? (400, 400) : (700, 700);
                Stelle(new Koerper(w.Nr, w.Art, Geometrie.Rechteck(Achse.Osten, p.X - hx, p.Y - hy, p.X + hx, p.Y + hy)));
            }
            Ueberlappung();

            var zu = new List<int>();
            var raus = new List<int>();
            foreach (var s in _netz.Spuren)
            {
                if (s.Strasse < 0) continue;
                if (s.ZumRand) raus.Add(s.Id);
                if (s.VomRand) zu.Add(s.Id);
            }
            var tore = new List<Torplatz>();
            foreach (var w in werke) if (w.Art == Werkart.Tor) tore.Add(Tor(w, zu, tore));
            var stapler = new List<Geraet>();
            var zug = new List<Geraet>();
            foreach (var w in werke)
            {
                if (w.Art == Werkart.Zugmaschine) zug.Add(new Geraet(w.Nr, w.Name, TerminalAn(w.Punkt(0)), w.Punkt(0), -1, w.Abriss));
                if (w.Art == Werkart.Stapler) stapler.Add(new Geraet(w.Nr, w.Name, TerminalAn(w.Punkt(0)), w.Punkt(0), BlockAn(bloecke, w.Punkt(0)), w.Abriss));
            }
            // Jede Zugmaschine braucht einen Platz, an dem sie niemandem im Weg steht
            for (int t = 0; t < _terminals.Count; t++)
            {
                int platz = 0;
                foreach (var a in abstell) if (a.Terminal == t && !a.Abriss) platz += a.Plaetze;
                foreach (var z in zug) if (z.Terminal == t && !z.Abriss && --platz < 0) throw new Baufehler($"In {_terminals[t].Name} gibt es nicht genug Abstellplätze für die Zugmaschinen.", z.Werk);
            }
            foreach (var z in zug) if (z.Terminal < 0) throw new Baufehler("Eine Zugmaschine gehört in ein Terminal.", z.Werk);
            Gassen(bloecke);
            var gaenge = Quergaenge(bloecke, out var verbindungen);
            return new Hafenplan
            {
                Vorgaben = v, Werke = [.. werke], Hoehen = _boden.Hoehen, Netz = _netz, Kais = [.. _kais], Terminals = [.. _terminals], Bloecke = [.. bloecke], Halden = [.. halden], Krane = [.. krane], Kanten = [.. _kanten],
                Abstellplaetze = [.. abstell], Tore = [.. tore], Stapler = [.. stapler], Zugmaschinen = [.. zug], Gaenge = [.. gaenge], _verbindungen = verbindungen, Koerper = _koerper, Zufahrten = [.. zu], Ausfahrten = [.. raus],
            };
        }

        private string Name(int werk)
        {
            foreach (var w in werke) if (w.Nr == werk) return w.Name;
            return "etwas anderes";
        }

        private void Stelle(Koerper k) => _koerper.Add(k);

        private void AufLand((int X, int Y) p, int werk)
        {
            if (p.X < 0 || p.Y < 0 || p.X > karte.Groesse || p.Y > karte.Groesse) throw new Baufehler("Das liegt außerhalb der Karte.", werk);
            if (_boden.Hoehe(p.X, p.Y) < 1_000) throw new Baufehler("Hier ist Wasser.", werk);
        }

        // ---------------------------------------------------- Kai und Terminal

        private Kaiplatz[] Kai(Bauwerk w)
        {
            var p = new (int X, int Y)[w.Zahlen.Length / 2];
            for (int i = 0; i < p.Length; i++)
            {
                p[i] = w.Punkt(i);
                if (p[i].X < 0 || p[i].Y < 0 || p[i].X > karte.Groesse || p[i].Y > karte.Groesse) throw new Baufehler("Das liegt außerhalb der Karte.", w.Nr);
            }
            if (p.Length > MeisteEcken) throw new Baufehler($"Eine Kaimauer hat höchstens {MeisteEcken - 2} Ecken.", w.Nr);
            var stuecke = new Kaiplatz[p.Length - 1];
            int lang = 0;
            for (int i = 0; i < stuecke.Length; i++)
            {
                int l = Linie.Abstand(p[i].X, p[i].Y, p[i + 1].X, p[i + 1].Y);
                lang += l;
                if (l < KuerzestesStueck) throw new Baufehler($"Von Ecke zu Ecke müssen es {KuerzestesStueck / 1000} m sein.", w.Nr);
                stuecke[i] = new Kaiplatz(w.Nr, w.Name, p[i], p[i + 1], Achse.Von(p[i], p[i + 1]), l);
                if (i > 0 && stuecke[i - 1].Achse.Gleich(stuecke[i].Achse) < -173_648) throw new Baufehler("Diese Ecke ist zu spitz.", w.Nr); // mehr als 100 Grad
                for (int k = 0; k + 1 < i; k++) if (Geometrie.Treffen(p[i], p[i + 1], p[k], p[k + 1])) throw new Baufehler("Die Kaimauer kreuzt sich selbst.", w.Nr);
            }
            if (lang > 1_500_000) throw new Baufehler("Eine Kaimauer ist höchstens 1.500 m lang.", w.Nr);
            return stuecke;
        }

        private static (int X, int Y)[] Mauer(Kaiplatz k) => [k.Achse.Ab(k.Von, 0, 0), k.Achse.Ab(k.Von, k.Laenge, 0), k.Achse.Ab(k.Von, k.Laenge, 14_000), k.Achse.Ab(k.Von, 0, 14_000)];

        private static bool Beruehren(Kaiplatz a, Kaiplatz b)
        {
            foreach (var p in new[] { a.Von, a.Bis }) foreach (var q in new[] { b.Von, b.Bis }) if (Linie.Abstand(p.X, p.Y, q.X, q.Y) < 1_000) return true;
            return false;
        }

        private Terminalplatz Terminal(Bauwerk w)
        {
            var rand = new (int X, int Y)[w.Zahlen.Length / 2];
            for (int i = 0; i < rand.Length; i++) rand[i] = w.Punkt(i);
            if (rand.Length < 3) throw new Baufehler("Eine Fläche braucht mindestens drei Ecken.", w.Nr);
            if (rand.Length > 40) throw new Baufehler("Eine Fläche hat höchstens 40 Ecken.", w.Nr);
            foreach (var p in rand) if (p.X < 0 || p.Y < 0 || p.X > karte.Groesse || p.Y > karte.Groesse) throw new Baufehler("Das liegt außerhalb der Karte.", w.Nr);
            if (Geometrie.Verschlungen(rand)) throw new Baufehler("Der Rand der Fläche kreuzt sich selbst.", w.Nr);
            long flaeche = Geometrie.DoppelteFlaeche(rand);
            if (flaeche < 0) Array.Reverse(rand);
            if (Math.Abs(flaeche) / 2 < 2_000L * 1_000_000) throw new Baufehler("Ein Terminal ist mindestens 2.000 m² groß.", w.Nr);
            foreach (var t in _terminals) if (Geometrie.Ueberdeckt(rand, t.Rand)) throw new Baufehler($"Hier liegt schon {t.Name}.", t.Werk);
            if (!_boden.Ebne(rand)) throw new Baufehler("Ein Teil der Fläche liegt im Wasser. Eine Kaimauer füllt das Ufer dahinter auf.", w.Nr);
            return new Terminalplatz(w.Nr, w.Name, rand, w.Abriss);
        }

        private int TerminalAn((int X, int Y) p)
        {
            for (int i = 0; i < _terminals.Count; i++) if (Geometrie.Innen(_terminals[i].Rand, p.X, p.Y)) return i;
            return -1;
        }

        /// <summary>Das Terminal, in dem diese Fläche ganz liegt.</summary>
        private int GanzIn((int X, int Y)[] ecken, int werk, string was)
        {
            long mx = 0, my = 0;
            foreach (var (x, y) in ecken) (mx, my) = (mx + x, my + y);
            (mx, my) = (mx / ecken.Length, my / ecken.Length);
            int t = TerminalAn(((int)mx, (int)my));
            bool innen = t >= 0;
            for (int i = 0; innen && i < ecken.Length; i++)
            {
                var (a, b) = (ecken[i], ecken[(i + 1) % ecken.Length]);
                int teile = Math.Max(1, Linie.Abstand(a.X, a.Y, b.X, b.Y) / 5_000);
                for (int k = 0; innen && k < teile; k++)
                {
                    long x = a.X + ((long)b.X - a.X) * k / teile, y = a.Y + ((long)b.Y - a.Y) * k / teile;
                    // Ein Stück zur Mitte hin, damit eine gemeinsame Grenze nicht stört
                    long weit = Math.Max(1, Linie.Abstand(x, y, mx, my));
                    innen = Geometrie.Innen(_terminals[t].Rand, x + (mx - x) * Math.Min(300, weit) / weit, y + (my - y) * Math.Min(300, weit) / weit);
                }
            }
            return innen ? t : throw new Baufehler($"{was} muss ganz in einem Terminal liegen.", werk);
        }

        // ------------------------------------------------------------- Straßen

        /// <summary>
        /// Geht die eine Straße dort weiter, wo die andere aufhört? Dann treffen sie sich genau in diesem Punkt. Einen Schnittpunkt auszurechnen hätte keinen Sinn:
        /// Laufen beide in einer Flucht, wandert er schon bei einem Millimeter Rundung über die halbe Strecke.
        /// </summary>
        private static bool Verlaengert((int X, int Y) a, (int X, int Y) b, (int X, int Y) c, (int X, int Y) d)
        {
            if (a == b || c == d || Math.Abs(Achse.Von(a, b).Quer(Achse.Von(c, d))) > 87_000) return false; // mehr als 5 Grad
            foreach (var p in new[] { a, b }) foreach (var q in new[] { c, d }) if (Linie.Abstand(p.X, p.Y, q.X, q.Y) <= Knotenfang) return true;
            return false;
        }

        private void Strassen()
        {
            var linien = new List<(Bauwerk Werk, Linie Mitte, bool RandVon, bool RandBis)>();
            foreach (var w in werke) if (w.Art == Werkart.Strasse) linien.Add(Mittellinie(w));

            // Kreuzungen entstehen, wo eine Straße endet und wo sich zwei schneiden
            var knoten = new List<Knoten>();
            void Dazu((int X, int Y) p, bool rand = false)
            {
                foreach (var k in knoten) if (Linie.Abstand(k.X, k.Y, p.X, p.Y) <= Knotenfang) return;
                knoten.Add(new Knoten(p.X, p.Y, rand));
            }
            foreach (var l in linien)
            {
                Dazu(l.Mitte.Punkt(0), l.RandVon);
                Dazu(l.Mitte.Punkt(l.Mitte.Punkte - 1), l.RandBis);
            }
            var rahmen = new (int X0, int Y0, int X1, int Y1)[linien.Count];
            for (int i = 0; i < linien.Count; i++) rahmen[i] = Rahmen(linien[i].Mitte);
            for (int i = 0; i < linien.Count; i++)
                for (int k = 0; k < i; k++)
                {
                    if (rahmen[i].X1 < rahmen[k].X0 || rahmen[k].X1 < rahmen[i].X0 || rahmen[i].Y1 < rahmen[k].Y0 || rahmen[k].Y1 < rahmen[i].Y0) continue;
                    var (a, b) = (linien[i].Mitte, linien[k].Mitte);
                    for (int p = 0; p + 1 < a.Punkte; p++)
                        for (int q = 0; q + 1 < b.Punkte; q++)
                            if (Geometrie.Schnitt(a.Punkt(p), a.Punkt(p + 1), b.Punkt(q), b.Punkt(q + 1)) is { } s && !Verlaengert(a.Punkt(p), a.Punkt(p + 1), b.Punkt(q), b.Punkt(q + 1))) Dazu(s);
                }

            var strassen = new List<Strasse>();
            for (int i = 0; i < linien.Count; i++)
            {
                var (w, mitte, _, _) = linien[i];
                var schnitte = new List<(int Stelle, int Knoten)>();
                for (int k = 0; k < knoten.Count; k++)
                {
                    var p = knoten[k];
                    if (p.X < rahmen[i].X0 - 1_000 || p.X > rahmen[i].X1 + 1_000 || p.Y < rahmen[i].Y0 - 1_000 || p.Y > rahmen[i].Y1 + 1_000) continue;
                    var (stelle, weit) = mitte.Fuss(p.X, p.Y);
                    if (weit <= Knotenfang + 100) schnitte.Add((stelle < Knotenfang + 100 ? 0 : stelle > mitte.Laenge - Knotenfang - 100 ? mitte.Laenge : stelle, k));
                }
                schnitte.Sort(static (a, b) => a.Stelle != b.Stelle ? a.Stelle.CompareTo(b.Stelle) : a.Knoten.CompareTo(b.Knoten));
                for (int k = 0; k + 1 < schnitte.Count; k++)
                {
                    var ((s0, von), (s1, nach)) = (schnitte[k], schnitte[k + 1]);
                    if (s1 - s0 < 2 * Netz.Kreuzungsradius) throw new Baufehler("Zwei Kreuzungen liegen zu nah beieinander.", w.Nr);
                    strassen.Add(new Strasse(von, nach, !w.Einbahn, w.Tempo, w.Rang, w.Nr, w.Kurve ? Zwischen(mitte, s0, s1, knoten[von], knoten[nach]) : null, w.Abriss, s0));
                }
            }
            Winkel(knoten, strassen);
            _netz = new Netz(knoten, strassen);

            var grad = new int[knoten.Count];
            foreach (var s in strassen) (grad[s.Von], grad[s.Nach]) = (grad[s.Von] + 1, grad[s.Nach] + 1);
            for (int i = 0; i < strassen.Count; i++)
            {
                var s = strassen[i];
                foreach (var ecken in Streifen(s, 0, 0)) Stelle(new Koerper(s.Werk, Werkart.Strasse, ecken, i));
                foreach (int k in new[] { s.Von, s.Nach })
                    if (grad[k] == 1 && !knoten[k].Rand && s.Beide) { _wenden.Add((knoten[k].X, knoten[k].Y)); Stelle(new Koerper(s.Werk, Werkart.Strasse, Kreis(knoten[k].X, knoten[k].Y, Wendekreis), i)); }
                if (werke.Count > 0 && !Fest(s.Werk)) Trocken(s);
            }
            // Straßen, die sich nicht treffen, brauchen Abstand
            var felder = new (int X0, int Y0, int X1, int Y1)[strassen.Count];
            for (int i = 0; i < felder.Length; i++) felder[i] = Rahmen(Mitte(_netz, strassen[i]));
            for (int i = 0; i < strassen.Count; i++)
                for (int k = 0; k < i; k++)
                {
                    var (s, t) = (strassen[i], strassen[k]);
                    if (s.Werk == t.Werk) continue;
                    if (!Nahe(felder[i], felder[k])) continue;
                    bool Teilt(int n) => n == t.Von || n == t.Nach;
                    bool Teilt2(int n) => n == s.Von || n == s.Nach;
                    foreach (var a in Streifen(s, Teilt(s.Von) ? Netz.Kreuzungsradius : 0, Teilt(s.Nach) ? Netz.Kreuzungsradius : 0))
                        foreach (var b in Streifen(t, Teilt2(t.Von) ? Netz.Kreuzungsradius : 0, Teilt2(t.Nach) ? Netz.Kreuzungsradius : 0))
                            if (Geometrie.Stoesst(a, b)) throw new Baufehler($"Die Straße liegt zu nah an {Name(Math.Min(s.Werk, t.Werk))}.", Math.Min(s.Werk, t.Werk));
                }
        }

        private bool Fest(int werk)
        {
            foreach (var w in werke) if (w.Nr == werk) return w.Fest;
            return false;
        }

        private static bool Nahe((int X0, int Y0, int X1, int Y1) p, (int X0, int Y0, int X1, int Y1) q)
        {
            const int luft = 2 * Strassenhalb;
            return p.X0 - luft < q.X1 && q.X0 - luft < p.X1 && p.Y0 - luft < q.Y1 && q.Y0 - luft < p.Y1;
        }

        private static Linie Mitte(Netz netz, Strasse s) => s.Mitte ?? new Linie([(netz.Knoten[s.Von].X, netz.Knoten[s.Von].Y), (netz.Knoten[s.Nach].X, netz.Knoten[s.Nach].Y)]);

        private static (int X0, int Y0, int X1, int Y1) Rahmen(Linie l)
        {
            var r = (X0: int.MaxValue, Y0: int.MaxValue, X1: int.MinValue, Y1: int.MinValue);
            for (int i = 0; i < l.Punkte; i++)
            {
                var (x, y) = l.Punkt(i);
                r = (Math.Min(r.X0, x), Math.Min(r.Y0, y), Math.Max(r.X1, x), Math.Max(r.Y1, y));
            }
            return r;
        }

        private (Bauwerk, Linie, bool, bool) Mittellinie(Bauwerk w)
        {
            var (a, b) = (w.Punkt(0), w.Punkt(1));
            if (Linie.Abstand(a.X, a.Y, b.X, b.Y) < 2 * Netz.Kreuzungsradius + Netz.KuerzesteStrecke) throw new Baufehler($"Eine Straße ist mindestens {(2 * Netz.Kreuzungsradius + Netz.KuerzesteStrecke) / 1000} m lang.", w.Nr);
            var punkte = new List<(int X, int Y)>();
            if (w.Kurve)
            {
                punkte = Kurvenpunkte(w);
                var probe = new Linie(punkte);
                if (probe.EngsterRadius() < EngsterBogen) throw new Baufehler("Die Kurve ist zu eng.", w.Nr);
                for (int i = 0; i + 1 < probe.Punkte; i++)
                    for (int k = i + 2; k + 1 < probe.Punkte; k++)
                        if (Geometrie.Treffen(probe.Punkt(i), probe.Punkt(i + 1), probe.Punkt(k), probe.Punkt(k + 1))) throw new Baufehler("Die Straße kreuzt sich selbst.", w.Nr);
            }
            else punkte.AddRange([a, b]);
            foreach (var (x, y) in punkte) if (!w.Fest && (x < 0 || y < 0 || x > karte.Groesse || y > karte.Groesse)) throw new Baufehler("Das liegt außerhalb der Karte.", w.Nr);
            bool randVon = AmRand(a), randBis = AmRand(b);
            // Am Kartenrand führt sie noch ein Stück weiter, damit Lkw nicht vor der Kamera auftauchen
            if (!w.Fest && randVon) punkte.Insert(0, Hinaus(punkte[0], punkte[1], w.Nr));
            if (!w.Fest && randBis) punkte.Add(Hinaus(punkte[^1], punkte[^2], w.Nr));
            return (w, new Linie(punkte), randVon, randBis);
        }

        private bool AmRand((int X, int Y) p) => p.X <= 100 || p.Y <= 100 || p.X >= karte.Groesse - 100 || p.Y >= karte.Groesse - 100;

        private (int X, int Y) Hinaus((int X, int Y) rand, (int X, int Y) innen, int werk)
        {
            var r = Achse.Von(innen, rand);
            long senkrecht = rand.X <= 100 ? -r.Ex : rand.X >= karte.Groesse - 100 ? r.Ex : rand.Y <= 100 ? -r.Ey : r.Ey;
            if (senkrecht < 700_000) throw new Baufehler("Die Straße trifft zu schräg auf den Kartenrand.", werk);
            for (int weit = 50_000; weit <= Randverlaengerung; weit += 50_000)
            {
                var (x, y) = r.Ab(rand, weit, 0);
                if (karte.NatuerlicheHoehe(x, y) < 500) throw new Baufehler("Jenseits des Kartenrands ist hier Wasser.", werk);
            }
            return r.Ab(rand, Randverlaengerung, 0);
        }

        private static Linie Zwischen(Linie mitte, int s0, int s1, Knoten von, Knoten nach)
        {
            var teil = mitte.Teil(s0, s1);
            var p = new List<(int, int)> { (von.X, von.Y) };
            for (int i = 1; i + 1 < teil.Punkte; i++) p.Add(teil.Punkt(i));
            p.Add((nach.X, nach.Y));
            return new Linie(p);
        }

        private void Winkel(List<Knoten> knoten, List<Strasse> strassen)
        {
            var arme = new List<(Achse Richtung, int Werk)>[knoten.Count];
            for (int i = 0; i < arme.Length; i++) arme[i] = [];
            foreach (var s in strassen)
            {
                (int X, int Y) a = (knoten[s.Von].X, knoten[s.Von].Y), b = (knoten[s.Nach].X, knoten[s.Nach].Y);
                arme[s.Von].Add((Achse.Von(a, s.Mitte?.Ort(Netz.Kreuzungsradius) ?? b), s.Werk));
                arme[s.Nach].Add((Achse.Von(b, s.Mitte?.Ort(s.Mitte.Laenge - Netz.Kreuzungsradius) ?? a), s.Werk));
            }
            foreach (var a in arme)
                for (int i = 0; i < a.Count; i++)
                    for (int k = 0; k < i; k++)
                        if (a[i].Richtung.Gleich(a[k].Richtung) > SpitzesterWinkel) throw new Baufehler("Der Winkel ist zu spitz. Straßen treffen sich mit mindestens 40°.", Math.Min(a[i].Werk, a[k].Werk));
        }

        /// <summary>Die Fahrbahn als Rechtecke, je gerades Stück eines, an den Enden um so viel gekürzt.</summary>
        private List<(int X, int Y)[]> Streifen(Strasse s, int kurzVon, int kurzNach)
        {
            var mitte = Mitte(_netz, s);
            if (kurzVon + kurzNach > 0) mitte = mitte.Teil(kurzVon, mitte.Laenge - kurzNach);
            int halb = s.Beide ? Strassenhalb : Einbahnhalb;
            var teile = new List<(int, int)[]>();
            for (int i = 0; i + 1 < mitte.Punkte; i++)
            {
                var (a, b) = (mitte.Punkt(i), mitte.Punkt(i + 1));
                var r = Achse.Von(a, b);
                teile.Add([r.Ab(a, 0, -halb), r.Ab(b, 0, -halb), r.Ab(b, 0, halb), r.Ab(a, 0, halb)]);
            }
            return teile;
        }

        private static (int X, int Y)[] Kreis(int x, int y, int r)
        {
            int k = r * 414 / 1000;
            return [(x + r, y - k), (x + r, y + k), (x + k, y + r), (x - k, y + r), (x - r, y + k), (x - r, y - k), (x - k, y - r), (x + k, y - r)];
        }

        private void Trocken(Strasse s)
        {
            var mitte = Mitte(_netz, s);
            for (int i = 0; ; i += 10_000)
            {
                var (x, y) = mitte.Ort(Math.Min(i, mitte.Laenge));
                if (x >= 0 && y >= 0 && x <= karte.Groesse && y <= karte.Groesse && _boden.Hoehe(x, y) < 1_000) throw new Baufehler("Hier ist Wasser. Brücken gibt es noch nicht.", s.Werk);
                if (i >= mitte.Laenge) break;
            }
        }

        /// <summary>
        /// Die Fahrspur einer geraden Straße, neben der etwas entsteht, das von a nach b reicht und links (1) oder rechts (-1) davon liegt.
        /// Auf Straßen mit zwei Richtungen ist es immer die, die nah daran liegt.
        /// </summary>
        private (Spur Spur, int Seite) SpurNeben((int X, int Y) a, (int X, int Y) b, int seite, int werk)
        {
            var r = Achse.Von(a, b);
            (int X, int Y) m = ((int)(((long)a.X + b.X) / 2), (int)(((long)a.Y + b.Y) / 2));
            Spur? beste = null;
            int nah = 1_500, besteSeite = 0;
            foreach (var s in _netz.Spuren)
            {
                if (s.Strasse < 0) continue;
                var strasse = _netz.Strassen[s.Strasse];
                int weit = Mitte(_netz, strasse).Fuss(m.X, m.Y).Abstand;
                if (weit > nah) continue;
                if (strasse.Mitte != null) throw new Baufehler("Das geht nur an geraden Straßen.", werk);
                var lauf = Achse.Von(s.Linie.Punkt(0), s.Linie.Punkt(s.Linie.Punkte - 1));
                if (Math.Abs(lauf.Quer(r)) > 5_000) continue;
                int links = lauf.Gleich(r) > 0 ? seite : -seite;
                if (strasse.Beide && links > 0) continue;
                (nah, beste, besteSeite) = (weit, s, links);
            }
            return beste != null ? (beste, besteSeite) : throw new Baufehler("Das muss an einer Straße liegen.", werk);
        }

        /// <summary>Stelle auf einer geraden Spur neben diesem Punkt. Sie darf auch vor dem Anfang oder hinter dem Ende liegen.</summary>
        private static int StelleBei(Spur s, (int X, int Y) p)
        {
            var a = s.Linie.Punkt(0);
            return Achse.Von(a, s.Linie.Punkt(s.Linie.Punkte - 1)).Hier((long)p.X - a.X, (long)p.Y - a.Y).X;
        }

        private static (int X, int Y)[] Neben(Spur s, int von, int bis, int seite, int innen, int aussen)
        {
            var a = s.Linie.Punkt(0);
            var r = Achse.Von(a, s.Linie.Punkt(s.Linie.Punkte - 1));
            return seite > 0 ? [r.Ab(a, von, innen), r.Ab(a, bis, innen), r.Ab(a, bis, aussen), r.Ab(a, von, aussen)] : [r.Ab(a, von, -aussen), r.Ab(a, bis, -aussen), r.Ab(a, bis, -innen), r.Ab(a, von, -innen)];
        }

        private const int NebenInnen = 2_700, NebenAussen = Netz.Seitenabstand + 2_200;

        // ----------------------------------------------------------- Teilflächen

        /// <summary>Ein Containerlager: vorn an der Straße der erste Block, dahinter so viele, wie es Reihen haben soll.</summary>
        private void Lager(Bauwerk w, List<Block> bloecke)
        {
            var (a, b) = (w.Punkt(0), w.Punkt(1));
            var (spur, links) = SpurNeben(a, b, w.Seite, w.Nr);
            if (w.Lagen is < 1 or > 5) throw new Baufehler("Container stehen in 1 bis 5 Lagen.", w.Nr);
            if (w.Reihen is < 2 or > Block.MeisteReihen || w.Reihen % 2 != 0) throw new Baufehler($"Ein Containerlager hat 2 bis {Block.MeisteReihen} Reihen, immer zwei zusammen.", w.Nr);
            var achse = w.Zahlen.Length > 8 ? new Achse(w.Zahlen[7], w.Zahlen[8]) : Achse.Von(a, b).Nordost;
            int x0 = Math.Min(achse.Hier(a).X, achse.Hier(b).X), laenge = Math.Abs(achse.Hier(a).X - achse.Hier(b).X), buchten = (laenge + 50) / Block.Buchtbreite;
            if (buchten < KleinstesLager) throw new Baufehler($"Ein Containerlager ist mindestens {(KleinstesLager * Block.Buchtbreite + 999) / 1000} m lang.", w.Nr);
            int teile = w.Reihen / 2, links0 = 0, rechts0 = 0; // Platz für die Quergänge an den Enden
            if (teile > 1)
            {
                rechts0 = Lagergang;
                if (laenge >= ZweiGaenge) links0 = Lagergang;
            }
            buchten = Buchten(laenge, w.Reihen);
            laenge = buchten * Block.Buchtbreite + links0 + rechts0;
            int seite = Achse.Von(a, b).Gleich(achse) > 0 ? w.Seite : -w.Seite;
            var mitte = achse.Welt(x0 + laenge / 2, achse.Hier(a).Y);
            int fahrspur = achse.Hier(spur.Linie.Ort(Math.Clamp(StelleBei(spur, mitte), 0, spur.Laenge))).Y + seite * Netz.Seitenabstand;
            // Die Haltebuchten beginnen in Fahrtrichtung kurz vor dem Block
            var (e0, e1) = (StelleBei(spur, achse.Welt(x0, fahrspur)), StelleBei(spur, achse.Welt(x0 + laenge, fahrspur)));
            int erster = Math.Max(0, Math.Min(e0, e1) - 6_000), zahl = (laenge + 6_600 - Buchtlaenge) / Buchtabstand + 1;
            while (zahl > 0 && erster + (zahl - 1) * Buchtabstand + Buchtlaenge > spur.Laenge) zahl--;
            if (zahl < 2) throw new Baufehler("Zwischen den Kreuzungen ist kein Platz für zwei Haltebuchten.", w.Nr);
            if (Math.Min(e0, e1) < -Netz.Kreuzungsradius + 8_000 || Math.Max(e0, e1) > spur.Laenge + Netz.Kreuzungsradius - 8_000) throw new Baufehler("Das Lager reicht über die Kreuzung hinaus.", w.Nr);
            var halt = new int[zahl];
            for (int i = 0; i < zahl; i++) halt[i] = _netz.Bucht(spur, erster + i * Buchtabstand, links, Stand, 1, v.Haltetempo, w.Nr, i).Id;
            int innen = fahrspur - seite * (Netz.Seitenabstand - NebenInnen), aussen = fahrspur + seite * Lagertiefe(w.Reihen), b0 = x0 + links0, b1 = b0 + buchten * Block.Buchtbreite;
            var ecken = Geometrie.Rechteck(achse, x0, Math.Min(innen, aussen), x0 + laenge, Math.Max(innen, aussen));
            Stelle(new Koerper(w.Nr, w.Art, Geometrie.Rechteck(achse, b0, Math.Min(innen, aussen), b1, Math.Max(innen, aussen))));
            if (links0 > 0) Stelle(new Koerper(w.Nr, w.Art, Geometrie.Rechteck(achse, x0, Math.Min(innen, aussen), b0, Math.Max(innen, aussen)), Durchfahrt));
            if (rechts0 > 0) Stelle(new Koerper(w.Nr, w.Art, Geometrie.Rechteck(achse, b1, Math.Min(innen, aussen), b1 + rechts0, Math.Max(innen, aussen)), Durchfahrt));
            Stelle(new Koerper(w.Nr, w.Art, Neben(spur, erster + Anlauf, erster + (zahl - 1) * Buchtabstand + Buchtlaenge - Anlauf, links, NebenInnen, NebenAussen)));
            int terminal = GanzIn(ecken, w.Nr, "Das Containerlager"), vorn = bloecke.Count;
            for (int t = 0; t < teile; t++)
            {
                int blick = t % 2 == 0 ? seite : -seite, gasse = fahrspur + seite * (Block.Ausladung + Block.Bogen + (t + 1) / 2 * Block.Gassenabstand);
                bloecke.Add(new Block(w.Nr, w.Name, terminal, achse, spur.Id, blick, gasse - blick * (Block.Ausladung + Block.Bogen), b0 + Block.Buchtbreite / 2, buchten, w.Lagen, halt, w.Abriss, t, vorn));
            }
        }

        private Haldenplatz Halde(Bauwerk w)
        {
            var (a, b) = (w.Punkt(0), w.Punkt(1));
            var (spur, links) = SpurNeben(a, b, w.Seite, w.Nr);
            const int r = Haldenplatz.Raster;
            var achse = w.Seite < 0 ? Achse.Von(a, b) : Achse.Von(b, a); // die Straße liegt oben
            int laenge = (Linie.Abstand(a.X, a.Y, b.X, b.Y) + 50) / r * r, tiefe = w.Tiefe / r * r;
            if (laenge < 40_000 || tiefe < 26_000) throw new Baufehler("Eine Halde ist mindestens 40 m lang und 26 m tief.", w.Nr);
            if (laenge > 240_000 || tiefe > 60_000) throw new Baufehler("Eine Halde ist höchstens 240 m lang und 60 m tief.", w.Nr);
            int x0 = Math.Min(achse.Hier(a).X, achse.Hier(b).X), strasseY = achse.Hier(spur.Linie.Ort(Math.Clamp(StelleBei(spur, a), 0, spur.Laenge))).Y, y1 = strasseY - Haldenabstand, y0 = y1 - tiefe;
            var (e0, e1) = (StelleBei(spur, achse.Welt(x0, strasseY)), StelleBei(spur, achse.Welt(x0 + laenge, strasseY)));
            int erster = Math.Max(0, Math.Min(e0, e1) + 8_000), zahl = Math.Clamp(laenge / Haldenbuchten, 1, 4);
            while (zahl > 0 && erster + (zahl - 1) * Haldenbuchten + Buchtlaenge > spur.Laenge) zahl--;
            if (zahl < 1) throw new Baufehler("Zwischen den Kreuzungen ist kein Platz für eine Haltebucht.", w.Nr);
            var halt = new int[zahl];
            for (int i = 0; i < zahl; i++) halt[i] = _netz.Bucht(spur, erster + i * Haldenbuchten, links, Stand, 1, v.Haltetempo, w.Nr, i).Id;
            var ecken = Geometrie.Rechteck(achse, x0, y0, x0 + laenge, strasseY - NebenInnen);
            Stelle(new Koerper(w.Nr, w.Art, ecken));
            Stelle(new Koerper(w.Nr, w.Art, Neben(spur, erster + Anlauf, erster + (zahl - 1) * Haldenbuchten + Buchtlaenge - Anlauf, links, NebenInnen, NebenAussen)));
            return new Haldenplatz(w.Nr, w.Name, GanzIn(ecken, w.Nr, "Die Halde"), achse, v.Gueter[0], x0, y0, x0 + laenge, y1, y0 + Math.Min(13_000, tiefe / 2), strasseY - Netz.Seitenabstand - LaderAbstand,
                v.Halde.Hoechstens, halt, w.Abriss ? 0 : v.Halde.Grundstock, v.Halde.AbholungMs, v.Halde.StreuungMs, w.Abriss);
        }

        /// <summary>Ein langer Abstellplatz neben der Straße. Wer vorn steht, fährt zuerst wieder los.</summary>
        private Abstellplatz Reihe(Bauwerk w)
        {
            var (a, b) = (w.Punkt(0), w.Punkt(1));
            var (spur, links) = SpurNeben(a, b, w.Seite, w.Nr);
            int laenge = Linie.Abstand(a.X, a.Y, b.X, b.Y), plaetze = Math.Min(12, (laenge + 50 - 2 * Schraeg) / Abstelllaenge), von = Math.Min(StelleBei(spur, a), StelleBei(spur, b));
            if (plaetze < 1) throw new Baufehler($"Ein Abstellplatz ist mindestens {(2 * Schraeg + Abstelllaenge) / 1000} m lang.", w.Nr);
            int stand = plaetze * Abstelllaenge;
            if (von < 0 || von + stand + 2 * Schraeg > spur.Laenge) throw new Baufehler("Der Abstellplatz reicht in die Kreuzung hinein.", w.Nr);
            int nr = _netz.Bucht(spur, von, links, stand, plaetze, v.Abstelltempo, w.Nr).Id;
            var ecken = Neben(spur, von, von + stand + 2 * Schraeg, links, NebenInnen, NebenAussen);
            Stelle(new Koerper(w.Nr, w.Art, ecken));
            return new Abstellplatz(w.Nr, GanzIn(ecken, w.Nr, "Der Abstellplatz"), nr, plaetze, w.Abriss);
        }

        /// <summary>Stellplätze quer zwischen zwei Einbahnstraßen.</summary>
        private void Quer(Bauwerk w, List<Abstellplatz> plaetze)
        {
            const int radius = 12_000;
            Spur An((int X, int Y) p)
            {
                foreach (var s in _netz.Spuren) if (s.Strasse >= 0 && s.Linie.Fuss(p.X, p.Y).Abstand < 1_000) return s;
                throw new Baufehler("Stellplätze liegen zwischen zwei Einbahnstraßen.", w.Nr);
            }
            var (a, b, schritt, anzahl) = (w.Punkt(0), w.Punkt(1), w.Punkt(2), w.Zahlen[6]);
            for (int i = 0; i < anzahl; i++)
            {
                (int X, int Y) p = (a.X + i * schritt.X, a.Y + i * schritt.Y), q = (b.X + i * schritt.X, b.Y + i * schritt.Y);
                var (von, nach) = (An(p), An(q));
                int nr = _netz.Stellplatz(von, StelleBei(von, p) - radius, nach, StelleBei(nach, q) + radius, radius, v.Abstelltempo, w.Nr, i).Id, t = TerminalAn(((p.X + q.X) / 2, (p.Y + q.Y) / 2));
                if (t < 0) throw new Baufehler("Der Abstellplatz muss ganz in einem Terminal liegen.", w.Nr);
                plaetze.Add(new Abstellplatz(w.Nr, t, nr, 1, w.Abriss));
                var r = Achse.Von(p, q);
                int l = Linie.Abstand(p.X, p.Y, q.X, q.Y);
                Stelle(new Koerper(w.Nr, w.Art, [r.Ab(p, 4_400, -1_900), r.Ab(p, l - 4_400, -1_900), r.Ab(p, l - 4_400, 1_900), r.Ab(p, 4_400, 1_900)]));
            }
        }

        private Torplatz Tor(Bauwerk w, List<int> zufahrten, List<Torplatz> andere)
        {
            var p = w.Punkt(0);
            Spur? beste = null;
            long bestens = long.MaxValue;
            foreach (var s in _netz.Spuren)
            {
                if (s.Strasse < 0) continue;
                var strasse = _netz.Strassen[s.Strasse];
                if (Mitte(_netz, strasse).Fuss(p.X, p.Y).Abstand > 1_500) continue;
                if (strasse.Mitte != null) throw new Baufehler("Ein Tor steht nur an einer geraden Straße.", w.Nr);
                // Abgefertigt wird, wer hereinkommt. Das ist die Seite, die vom Kartenrand her schneller zu erreichen ist
                long weit = int.MaxValue;
                foreach (int z in zufahrten) weit = Math.Min(weit, _netz.Fahrzeit(z, s.Id));
                if (weit >= bestens) continue;
                (bestens, beste) = (weit, s);
            }
            if (beste == null) throw new Baufehler("Ein Tor steht über einer Straße.", w.Nr);
            int halt = StelleBei(beste, p);
            if (halt < 20_000 || halt > beste.Laenge - 7_000) throw new Baufehler("Das Tor steht zu nah an der Kreuzung.", w.Nr);
            foreach (var t in andere) if (t.Spur == beste.Id && Math.Abs(t.Halt - halt) < 60_000) throw new Baufehler("Hier steht schon ein Tor.", t.Werk);
            foreach (var s in _netz.Spuren)
                if (s.Neben is { } n && (n.Von == beste.Id && n.VonStelle < halt + 5_000 && n.NachStelle > halt - 20_000)) throw new Baufehler("Neben den Haltebuchten ist kein Platz für ein Tor.", s.Name.A);
            // Pfosten und Häuschen neben der Fahrbahn
            var r = Achse.Von(beste.Linie.Punkt(0), beste.Linie.Punkt(beste.Linie.Punkte - 1));
            var m = Mitte(_netz, _netz.Strassen[beste.Strasse]).Fuss(p.X, p.Y).Stelle;
            var o = Mitte(_netz, _netz.Strassen[beste.Strasse]).Ort(m);
            foreach (int seite in new[] { -1, 1 })
            {
                var pfosten = new Koerper(w.Nr, w.Art, [r.Ab(o, -7_000, seite > 0 ? 4_500 : -5_800), r.Ab(o, 2_000, seite > 0 ? 4_500 : -5_800), r.Ab(o, 2_000, seite > 0 ? 5_800 : -4_500), r.Ab(o, -7_000, seite > 0 ? 5_800 : -4_500)]);
                foreach (var k in _koerper) if (k.Stoesst(pfosten)) throw new Baufehler($"Neben der Straße steht {Name(k.Werk)} im Weg.", k.Werk);
                Stelle(pfosten);
            }
            return new Torplatz(w.Nr, w.Name, beste.Id, halt, w.Abriss);
        }

        /// <summary>Der Block, vor dessen Stapel oder in dessen Gasse der Punkt liegt, oder -1.</summary>
        private static int BlockAn(List<Block> bloecke, (int X, int Y) p)
        {
            for (int i = 0; i < bloecke.Count; i++)
            {
                var b = bloecke[i];
                var (x, y) = b.Achse.Hier(p);
                int quer = (y - b.FahrspurY) * b.Seite;
                if (x >= b.VonX - 2_000 && x <= b.BisX + 2_000 && quer > -8_000 && quer < 28_000) return i;
            }
            return -1;
        }

        private void Ueberlappung()
        {
            for (int i = 0; i < _koerper.Count; i++)
                for (int k = 0; k < i; k++)
                {
                    var (a, b) = (_koerper[i], _koerper[k]);
                    if (a.Werk == b.Werk || (a.Art == Werkart.Strasse && b.Art == Werkart.Strasse && !Wende(a) && !Wende(b)) || !a.Stoesst(b)) continue;
                    var im = a.Werk > b.Werk ? b : a; // im Weg steht, was älter ist
                    throw new Baufehler($"Hier ist schon {Name(im.Werk)}.", im.Werk);
                }
        }

        private static bool Wende(Koerper k) => k.Ecken.Length == 8;

        // --------------------------------------------------- Krane und Schiffe

        private List<Kranplatz> Krane(List<Haldenplatz> halden)
        {
            var krane = new List<Kranplatz>();
            var stellen = new List<(int Kai, int X, bool Greifer, int Werk)>();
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
                var k = _kais[kai];
                if (x < KranVomEnde || x > k.Laenge - KranVomEnde) throw new Baufehler($"Bis zum Ende des geraden Stücks müssen es {KranVomEnde / 1000} m sein.", w.Nr);
                foreach (var s in stellen)
                {
                    int abstand = w.Greifer || s.Greifer ? Greiferabstand : Kranabstand;
                    if (s.Kai == kai && Math.Abs(s.X - x) < abstand) throw new Baufehler(abstand == Kranabstand ? $"Bis zum nächsten Kran müssen es {abstand / 1000} m sein. So viel Platz braucht die Haltespur unter jedem." : $"Bis zum nächsten Kran müssen es {abstand / 1000} m sein, damit sich die Ausleger nicht treffen.", s.Werk);
                }
                stellen.Add((kai, x, w.Greifer, w.Nr));
                p = k.Achse.Ab(k.Von, x, 0);
                (int X, int Y) ort = k.Achse.Ab(p, 0, KranVomKai), liege = k.Achse.Ab(p, 0, -LiegeplatzVomKai);
                var stand = new Koerper(w.Nr, w.Art, [k.Achse.Ab(ort, -7_000, -7_000), k.Achse.Ab(ort, 7_000, -7_000), k.Achse.Ab(ort, 7_000, 7_000), k.Achse.Ab(ort, -7_000, 7_000)]);
                Stelle(stand);
                int terminal = GanzIn(stand.Ecken, w.Nr, "Der Mobilkran");
                string ware = w.Greifer ? v.Gueter[0].Name : Vorgaben.Container;
                var linie = Array.Find(v.Linien, l => l.Ware == ware) ?? throw new Baufehler($"Für {ware} kommt kein Schiff.", w.Nr);
                int kante = Liegen(kai, linie, w.Nr), hier = 0;
                var bug = k.Achse;
                if (kante >= 0)
                {
                    bug = _kanten[kante].Bug;
                    hier = _kanten[kante].Bug == k.Achse ? x - _kanten[kante].Von : _kanten[kante].Von + _kanten[kante].Laenge - x;
                }
                var uebergabe = k.Achse.Ab(ort, 0, 14_000);
                int spur = -1, halde = -1;
                if (w.Greifer) (halde, uebergabe) = HaldeBei(halden, ort, terminal, uebergabe);
                else if (UebergabeBei(k.Achse, ort, terminal, w.Nr) is { } unter)
                {
                    spur = unter.Id;
                    uebergabe = unter.Linie.Ort(unter.Neben!.Halt - v.Arten[v.Zugmaschine].Mitte);
                }
                krane.Add(new Kranplatz(w.Nr, w.Name, terminal, ort, k.Achse, bug, spur, uebergabe, liege, kante, hier, w.Greifer, ware, halde, w.Abriss));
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

        /// <summary>
        /// Die Liegekante an diesem Stück Mauer für diesen Fahrplan. -1, wenn es für ein Schiff zu kurz ist. Sie hängt nicht davon ab, wo die Krane stehen:
        /// Kommt einer dazu, bleibt der Weg der Schiffe derselbe.
        /// </summary>
        private int Liegen(int kai, Linienverkehr linie, int werk)
        {
            int schon = _kanten.FindIndex(a => a.Kai == kai && a.Ware == linie.Ware);
            if (schon >= 0) return schon;
            var k = _kais[kai];
            int halb = v.SchiffLaenge / 2, lo = halb, hi = k.Laenge - halb;
            // Springt die Mauer daneben ins Wasser vor, bleibt das Schiff davon weg
            bool Eng(int x)
            {
                var platz = new[] { k.Achse.Ab(k.Von, x - halb - 5_000, -LiegeplatzVomKai - v.SchiffBreite / 2 - 3_000), k.Achse.Ab(k.Von, x + halb + 5_000, -LiegeplatzVomKai - v.SchiffBreite / 2 - 3_000), k.Achse.Ab(k.Von, x + halb + 5_000, -1_500), k.Achse.Ab(k.Von, x - halb - 5_000, -1_500) };
                for (int i = 0; i < _kais.Count; i++) if (i != kai && Geometrie.Stoesst(platz, Mauer(_kais[i]))) return true;
                return false;
            }
            while (lo <= hi && Eng(lo)) lo += 5_000;
            while (lo <= hi && Eng(hi)) hi -= 5_000;
            if (lo > hi) return -1;
            // Kommt ein Schiff nicht überall hin, dann vielleicht an einen Teil
            foreach (var (vorn, hinten) in (ReadOnlySpan<(int, int)>)[(0, 0), (1, 0), (0, 1), (1, 1), (2, 0), (0, 2), (2, 1), (1, 2), (3, 0), (0, 3)])
            {
                int von = lo + (hi - lo) / 4 * vorn, bis = hi - (hi - lo) / 4 * hinten;
                Liegekante? beste = null;
                long kurz = long.MaxValue;
                // Das Schiff darf mit dem Bug zu jedem Ende der Kaimauer liegen. Es nimmt, was unterwegs kürzer ist.
                foreach (var kurs in new[] { k.Achse, k.Achse.Umgekehrt })
                {
                    var (erste, letzte) = kurs == k.Achse ? (von, bis) : (bis, von);
                    (int X, int Y) a = k.Achse.Ab(k.Von, erste, -LiegeplatzVomKai - Fahrlinie), b = k.Achse.Ab(k.Von, letzte, -LiegeplatzVomKai - Fahrlinie);
                    if (bis > von && !Frei(new Linie([a, b])) || Einlauf(a, kurs, linie.ZufahrtX) is not { } hin || Auslauf(b, kurs) is not { } weg) continue;
                    if (hin.Weg.Laenge + weg.Laenge >= kurz) continue;
                    kurz = hin.Weg.Laenge + weg.Laenge;
                    var (rein, aus) = (hin.Weg, weg);
                    if (bis > von)
                    {
                        var p = new List<(int X, int Y)>();
                        for (int i = 0; i < hin.Weg.Punkte; i++) p.Add(hin.Weg.Punkt(i));
                        p.Add(b);
                        rein = new Linie(p);
                        p = [a];
                        for (int i = 0; i < weg.Punkte; i++) p.Add(weg.Punkt(i));
                        aus = new Linie(p);
                    }
                    beste = new Liegekante(k.Werk, kai, linie.Ware, k.Achse, kurs, k.Achse.Ab(k.Von, erste, -LiegeplatzVomKai), von, bis - von, rein, hin.Weg.Laenge, aus, hin.Bogen);
                }
                if (beste == null) continue;
                _kanten.Add(beste);
                return _kanten.Count - 1;
            }
            throw new Baufehler("Hierher kommt kein Schiff. Es braucht Platz zum Drehen und darf nirgends auf Land fahren.", werk);
        }

        private bool Quert(Linie weg, Liegekante b)
        {
            for (int s = 0; s <= weg.Laenge; s += 15_000)
            {
                var p = weg.Ort(s);
                if (p.Y < 0) continue;
                var (x, y) = b.Achse.Hier((long)p.X - _kais[b.Kai].Von.X, (long)p.Y - _kais[b.Kai].Von.Y);
                if (x > b.Von - 80_000 && x < b.Von + b.Laenge + 80_000 && y is > -35_000 - LiegeplatzVomKai and < 60_000 - LiegeplatzVomKai) return true;
            }
            return false;
        }

        private static (int Halde, (int X, int Y) Grat) HaldeBei(List<Haldenplatz> halden, (int X, int Y) ort, int terminal, (int X, int Y) sonst)
        {
            int beste = -1, nah = int.MaxValue;
            for (int i = 0; i < halden.Count; i++)
            {
                var h = halden[i];
                if (h.Terminal != terminal) continue;
                int rand = Haldenrand(h) * Haldenplatz.Raster;
                var p = h.Achse.Welt(Math.Clamp(h.Achse.Hier(ort).X, h.X0 + rand, h.X1 - rand), h.GratY);
                int weit = Linie.Abstand(p.X, p.Y, ort.X, ort.Y);
                if (weit >= Greifweite || weit < 14_000) continue;
                if (h.Abriss) weit += Greifweite; // nur, damit ein Schiff noch fertig wird
                if (weit >= nah) continue;
                (nah, beste, sonst) = (weit, i, p);
            }
            return (beste, sonst);
        }

        /// <summary>
        /// Die Haltespur unter dem Kran: neben einer Straße, die ungefähr längs des Kais läuft. Der vorderste Container steht genau vor dem Kran.
        /// </summary>
        private Spur? UebergabeBei(Achse kai, (int X, int Y) ort, int terminal, int werk)
        {
            Spur? beste = null;
            int nah = 38_000, wo = 0, seite = 0;
            foreach (var s in _netz.Spuren)
            {
                if (s.Strasse < 0) continue;
                var strasse = _netz.Strassen[s.Strasse];
                if (strasse.Mitte != null || strasse.Abriss) continue;
                var (stelle, weit) = s.Linie.Fuss(ort.X, ort.Y);
                if (weit >= nah || weit < 13_500) continue;
                var r = Achse.Von(s.Linie.Punkt(0), s.Linie.Punkt(s.Linie.Punkte - 1));
                if (Math.Abs(r.Quer(kai)) > 180_000) continue; // mehr als 10 Grad
                var quer = r.Hier((long)ort.X - s.Linie.Punkt(0).X, (long)ort.Y - s.Linie.Punkt(0).Y).Y;
                int links = quer > 0 ? 1 : -1, von = stelle + v.Arten[v.Zugmaschine].Mitte - Kranstand - Schraeg;
                if ((strasse.Beide && links > 0) || von < 0 || von + Kranstand + 2 * Schraeg > s.Laenge) continue;
                var ecken = Neben(s, von, von + Kranstand + 2 * Schraeg, links, NebenInnen, NebenAussen);
                if (Array.Exists(ecken, e => TerminalAn(e) != terminal) || _koerper.Exists(k => Array.IndexOf([Werkart.Containerlager, Werkart.Halde], k.Art) >= 0 && Geometrie.Stoesst(k.Ecken, ecken))) continue;
                (nah, beste, wo, seite) = (weit, s, von, links);
            }
            if (beste == null) return null;
            Stelle(new Koerper(werk, Werkart.Kran, Neben(beste, wo, wo + Kranstand + 2 * Schraeg, seite, NebenInnen, NebenAussen)));
            return _netz.Bucht(beste, wo, seite, Kranstand, Kranplaetze, v.Haltetempo, werk);
        }

        private static readonly int[] Anlaeufe = [220_000, 300_000, 400_000], Hoehen = [600_000, 450_000, 350_000];
        private static readonly Achse Nord = new(0, 1_000_000), Sued = new(0, -1_000_000);

        /// <summary>Von See auf einer geraden Linie bis zum Warteplatz, dann im Bogen auf die Fahrlinie neben dem Liegeplatz.</summary>
        private (Linie Weg, int Bogen)? Einlauf((int X, int Y) ziel, Achse kurs, int zufahrtX)
        {
            (int X, int Y) start = (zufahrtX, v.Schiffsweg.SeeY);
            foreach (int radius in new[] { Schiffsbogen, 160_000, 130_000 })
            {
                if (((long)ziel.X - zufahrtX) * Math.Sign(kurs.Ex) > 0 && Math.Abs(kurs.Ex) > 50_000)
                {
                    // Die Fahrlinie schneidet die Zufahrt
                    (int X, int Y) ecke = (zufahrtX, (int)(ziel.Y - ((long)ziel.X - zufahrtX) * kurs.Ey / kurs.Ex));
                    if (Weg([start, ecke, ziel], radius) is { } w && w.Bogen >= v.Warteplatz && Frei(w.Weg)) return w;
                }
                foreach (int anlauf in Anlaeufe)
                    foreach (int y in Hoehen)
                    {
                        var davor = kurs.Ab(ziel, -anlauf, 0);
                        if (Weg([start, (zufahrtX, y), davor, ziel], radius) is { } w && w.Bogen >= v.Warteplatz && Frei(w.Weg)) return w;
                        if (Weg([start, (zufahrtX, y), kurs.Ab(ziel, -anlauf, Seewaerts(kurs) * (2 * radius + 20_000)), davor, ziel], radius) is { } u && u.Bogen >= v.Warteplatz && Frei(u.Weg)) return u;
                    }
            }
            return null;
        }

        /// <summary>1, wenn das offene Wasser links dieses Kurses liegt, sonst -1. Die See ist im Süden.</summary>
        private static int Seewaerts(Achse kurs) => kurs.Ex > 0 || kurs.Ex == 0 && kurs.Ey < 0 ? -1 : 1;

        private Linie? Auslauf((int X, int Y) von, Achse kurs)
        {
            (int X, int Y) ende = (v.Schiffsweg.AusX, v.Schiffsweg.SeeY);
            foreach (int radius in new[] { Schiffsbogen, 160_000, 130_000 })
            {
                if (((long)ende.X - von.X) * Math.Sign(kurs.Ex) > 0 && Math.Abs(kurs.Ex) > 50_000)
                {
                    (int X, int Y) ecke = (ende.X, (int)(von.Y + ((long)ende.X - von.X) * kurs.Ey / kurs.Ex));
                    if (Weg([von, ecke, ende], radius) is { } w && Frei(w.Weg)) return w.Weg;
                }
                foreach (int anlauf in Anlaeufe)
                    foreach (int y in Hoehen)
                    {
                        var danach = kurs.Ab(von, anlauf, 0);
                        if (Weg([von, danach, (ende.X, y), ende], radius) is { } w && Frei(w.Weg)) return w.Weg;
                        if (Weg([von, danach, kurs.Ab(von, anlauf, Seewaerts(kurs) * (2 * radius + 20_000)), (ende.X, y), ende], radius) is { } u && Frei(u.Weg)) return u.Weg;
                    }
            }
            return null;
        }

        /// <summary>Ein Weg über diese Ecken, jede als Bogen gefahren. Null, wenn für die Bögen kein Platz ist. Dazu die Stelle, an der der erste Bogen beginnt.</summary>
        private static (Linie Weg, int Bogen)? Weg((int X, int Y)[] ecken, int radius)
        {
            var p = new List<(int X, int Y)> { ecken[0] };
            int uebrig = 0, bogen = 0; // so viel vom vorigen Stück hat der letzte Bogen schon gebraucht
            for (int i = 1; i + 1 < ecken.Length; i++)
            {
                int davor = Linie.Abstand(ecken[i - 1].X, ecken[i - 1].Y, ecken[i].X, ecken[i].Y), danach = Linie.Abstand(ecken[i].X, ecken[i].Y, ecken[i + 1].X, ecken[i + 1].Y);
                if (davor < 1_000 || danach < 1_000) return null;
                var (a, b) = (Achse.Von(ecken[i - 1], ecken[i]), Achse.Von(ecken[i], ecken[i + 1]));
                long gleich = a.Gleich(b), quer = Math.Abs(a.Quer(b));
                if (gleich < -800_000) return null;       // schärfer als 143 Grad dreht kein Schiff
                int stueck = (int)(radius * quer / (1_000_000 + gleich));
                if (uebrig + stueck > davor || stueck > danach) return null;
                uebrig = stueck;
                if (i == 1) bogen = davor - stueck;
                if (stueck < 500) continue;
                // Griff für einen Kreisbogen: 552 Tausendstel bei 90 Grad, sonst im Verhältnis der Tangens des Viertelwinkels
                long halb = Karte.Wurzel((1_000_000 + gleich) * 500_000), griff = radius / 1000 * 552L * (Karte.Wurzel((1_000_000 - gleich) * 500_000) * 1_000_000 / (1_000_000 + halb)) / 414_213;
                p.AddRange(Linie.Bogen(a.Ab(ecken[i], -stueck, 0), (a.Ex / 1000, a.Ey / 1000), b.Ab(ecken[i], stueck, 0), (b.Ex / 1000, b.Ey / 1000), (int)griff, 32));
            }
            p.Add(ecken[^1]);
            return (new Linie(p), bogen);
        }

        /// <summary>Überall Wasser, auch ein Stück links und rechts der Fahrlinie?</summary>
        private bool Frei(Linie weg)
        {
            for (int s = 0; s <= weg.Laenge; s += 20_000)
            {
                var (x, y) = weg.Ort(s);
                if (y < 100_000) continue;
                if (x < -Randverlaengerung || x > karte.Groesse + Randverlaengerung || y > karte.Groesse) return false;
                bool drin = x >= 25_000 && x <= karte.Groesse - 25_000; // jenseits der Karte gilt die natürliche Tiefe
                var (dx, dy) = weg.Richtung(s);
                foreach (int quer in (ReadOnlySpan<int>)[0, -25, 25])
                {
                    int px = x - dy * quer, py = y + dx * quer;
                    if ((drin ? _boden.Hoehe(px, py) : karte.NatuerlicheHoehe(px, py)) > (drin ? -1_000 : -(v.Tiefgang + 500))) return false;
                }
            }
            return true;
        }

        // -------------------------------------------------------- Reach Stacker

        private void Gassen(List<Block> bloecke)
        {
            int zahl = 0;
            for (int i = 0; i < bloecke.Count; i++)
            {
                int gasse = -1;
                for (int k = 0; k < i && gasse < 0; k++)
                {
                    var (a, b) = (bloecke[i], bloecke[k]);
                    if (a.Terminal != b.Terminal || a.Achse != b.Achse || Math.Abs(a.GasseY - b.GasseY) > 200) continue;
                    if (Leer(a.Achse, Math.Min(a.BisX, b.BisX), a.GasseY - Ganghalb, Math.Max(a.VonX, b.VonX), a.GasseY + Ganghalb, a.Terminal, null)) gasse = b.Gasse;
                }
                bloecke[i] = bloecke[i] with { Gasse = gasse >= 0 ? gasse : zahl++ };
            }
        }

        /// <summary>Kann hier ein Reach Stacker fahren? Straßen sammelt „strassen“ ein, ohne diese Liste sind sie im Weg.</summary>
        private bool Leer(Achse achse, int x0, int y0, int x1, int y1, int terminal, List<int>? strassen)
        {
            if (x1 - x0 < 200 || y1 - y0 < 200) return true;
            var ecken = Geometrie.Rechteck(achse, x0, y0, x1, y1);
            for (int i = 0; i < 4; i++)
            {
                var (a, b) = (ecken[i], ecken[(i + 1) % 4]);
                if (TerminalAn(a) != terminal || TerminalAn(((int)(((long)a.X + b.X) / 2), (int)(((long)a.Y + b.Y) / 2))) != terminal) return false;
            }
            var feld = new Koerper(0, Werkart.Stapler, ecken);
            foreach (var k in _koerper)
            {
                if (k.Nr == Durchfahrt && k.Art == Werkart.Containerlager || !k.Stoesst(feld)) continue;
                if (k.Art != Werkart.Strasse || strassen == null || Wende(k)) return false;
                if (!strassen.Contains(k.Nr)) strassen.Add(k.Nr);
            }
            return true;
        }

        private List<Quergang> Quergaenge(List<Block> bloecke, out (int, Querung[])[][] verbindungen)
        {
            int n = bloecke.Count;
            var gaenge = new List<Quergang>();
            foreach (var b in bloecke)
                foreach (int x in new[] { b.VonX - Gangabstand, b.BisX + Gangabstand + 400 })
                {
                    bool neu = true;
                    foreach (var g in gaenge) neu &= g.Terminal != b.Terminal || g.Achse != b.Achse || Math.Abs(g.X - x) > 100;
                    if (neu) gaenge.Add(new Quergang(b.Terminal, b.Achse, x));
                }
            verbindungen = new (int, Querung[])[n * n][];
            for (int a = 0; a < n; a++)
                for (int b = 0; b <= a; b++)
                {
                    var gut = new List<(int, Querung[])>();
                    for (int g = 0; a != b && g < gaenge.Count; g++)
                        if (Verbindung(bloecke[a], bloecke[b], gaenge[g]) is { } quer) gut.Add((g, quer));
                    verbindungen[a * n + b] = [.. gut];
                    // Zurück liegen dieselben Straßen in umgekehrter Reihenfolge
                    var zurueck = new (int, Querung[])[gut.Count];
                    for (int i = 0; i < zurueck.Length; i++)
                    {
                        var um = (Querung[])gut[i].Item2.Clone();
                        Array.Reverse(um);
                        zurueck[i] = (gut[i].Item1, um);
                    }
                    verbindungen[b * n + a] = zurueck;
                }
            return gaenge;
        }

        private Querung[]? Verbindung(Block a, Block b, Quergang g)
        {
            if (a.Terminal != g.Terminal || b.Terminal != g.Terminal || a.Achse != g.Achse || b.Achse != g.Achse || a.Gasse == b.Gasse || Math.Abs(a.GasseY - b.GasseY) < 2 * Staplerkurve + 1_000) return null;
            foreach (var c in new[] { a, b })
            {
                int ende = Math.Clamp(g.X, c.VonX, c.BisX);
                if (Math.Abs(g.X - ende) > Gangweite || !Leer(g.Achse, Math.Min(ende, g.X), c.GasseY - Ganghalb, Math.Max(ende, g.X), c.GasseY + Ganghalb, g.Terminal, null)) return null;
            }
            int unten = Math.Min(a.GasseY, b.GasseY), oben = Math.Max(a.GasseY, b.GasseY);
            var strassen = new List<int>();
            if (!Leer(g.Achse, g.X - Ganghalb, unten - Ganghalb, g.X + Ganghalb, oben + Ganghalb, g.Terminal, strassen)) return null;
            var quer = new List<Querung>();
            foreach (int nr in strassen)
            {
                // Er fährt nur gerade hinüber und nie in einer Kreuzung
                var strasse = _netz.Strassen[nr];
                var spuren = new List<(int, int)>();
                int y = 0;
                foreach (var s in _netz.Spuren)
                {
                    if (s.Strasse != nr) continue;
                    if (strasse.Mitte != null) return null;
                    (int X, int Y) von = g.Achse.Hier(s.Linie.Punkt(0)), bis = g.Achse.Hier(s.Linie.Punkt(s.Linie.Punkte - 1));
                    long dx = (long)bis.X - von.X, dy = (long)bis.Y - von.Y;
                    if (Math.Abs(dy) * 20 > Math.Abs(dx)) return null;
                    int stelle = (int)((g.X - von.X) * (long)s.Laenge / dx);
                    if (stelle < Querbreite || stelle > s.Laenge - Querbreite) return null;
                    y += (int)(von.Y + dy * (g.X - von.X) / dx);
                    spuren.Add((s.Id, stelle));
                }
                y /= spuren.Count;
                if (y < unten || y > oben) return null; // läuft durch eine der Gassen
                quer.Add(new Querung(y, strasse.Beide ? Netz.Spurversatz : 0, [.. spuren]));
            }
            quer.Sort((p, q) => a.GasseY < b.GasseY ? p.Y.CompareTo(q.Y) : q.Y.CompareTo(p.Y));
            return [.. quer];
        }
    }

    /// <summary>So viele Felder bleiben am Ende einer Halde frei, damit nichts über die Fläche hinausrutscht.</summary>
    internal static int Haldenrand(Haldenplatz p) => (int)(p.Hoechstens * 1000L / p.Gut.Boeschung / Haldenplatz.Raster) + 2;
}
