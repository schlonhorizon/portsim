using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>
/// Fahrwege auf der Fläche eines Terminals. Der Spieler legt nur Lager, Halden und Parkplätze hin, die Wege dazwischen entstehen hier.
/// Es sind gewöhnliche Fahrspuren mit zwei Richtungen im selben <see cref="Netz"/>, deshalb gelten Vorfahrt, Abstand und Warteringe ohne Ausnahme.
/// Feste Stränge laufen am Kai und vor jeder Fläche entlang. Der Reihe nach sucht jeder den kürzesten Anschluss an die schon verbundenen, erst mit dem einen Ende, dann mit dem anderen.
/// Kommt etwas Neues dazu, bleiben die vorhandenen Wege deshalb meist, wo sie sind.
/// </summary>
public sealed partial class Hafenplan
{
    /// <summary>So weit hinter der Kaikante verläuft der Fahrweg, von dem die Krane beliefert werden.</summary>
    public const int Kaistrasse = 32_000;
    /// <summary>So tief ist der Streifen an der Kaikante, auf dem die Krane fahren.</summary>
    public const int Kranstreifen = 21_000;
    /// <summary>So viel Platz braucht ein Fahrweg vor einer Fläche an beiden Enden noch zum Abbiegen.</summary>
    public const int Wegende = Netz.Kreuzungsradius + 500;
    /// <summary>So lang ist der Fahrweg vor dem kleinsten Containerlager, von der Mitte der einen Ecke bis zur anderen.</summary>
    public const int KuerzesterLagerweg = 106_000;
    /// <summary>Eine Reihe Stellplätze, gemessen von der Mitte des Fahrwegs davor bis zur Mitte des nächsten.</summary>
    public const int Parkreihe = 47_000, Parkbreite = 4_000;
    private const int Parkradius = 10_000, Zulauf = 9_000;                // so weit vor dem ersten Stellplatz beginnt das Einbiegen, gemessen von der Mitte des Platzes
    private const int Wegtempo = 5_556;                                  // 20 km/h
    private const int Buchtstueck = 2 * KnappSchraeg + Stand + 2 * Netz.Kreuzungsradius + 2_000; // so weit liegen zwei Kreuzungen auseinander, zwischen denen ein Kran beladen kann
    private const int Wegluft = 6_000;                                   // von der Wegmitte bis zur nächsten Fläche, damit Lkw um die Ecken kommen
    private const int Flucht = 1_500;                                    // so genau liegen zwei Wege auf einer Linie
    private const int Schleifenradius = 10_900;

    /// <summary>Maße eines Containerlagers längs seiner Straße.</summary>
    private readonly record struct Lagermass(Achse Achse, int X0, int Laenge, int Buchten, int Links, int Rechts, int Zahl, int Vorlauf, int Schraeg, int Abstand);

    private sealed partial class Planer
    {
        /// <summary>Ein gerader Fahrweg im Koordinatenkreuz des Terminals. Nur an den „Punkten“ darf ein anderer anschließen.</summary>
        private sealed class Strang((int X, int Y) a, (int X, int Y) b, bool fest)
        {
            internal (int X, int Y) A = a, B = b;
            internal readonly List<(int X, int Y)> Punkte = [];
            internal readonly List<(int X, int Y)> Knoten = []; // hier schließt schon etwas an
            internal readonly bool Fest = fest;                // gehört zu einer Straße des Spielers und entsteht nicht noch einmal
            internal bool Drin;
            /// <summary>Eine Verbindung, an der keine Haltebuchten liegen. Dort darf überall etwas anschließen, am Fahrweg der Krane nur, wo daneben noch eine Haltebucht hinpasst.</summary>
            internal bool Verbindung, Kai;

            /// <summary>Zu welcher Straße des Spielers dieser Strang gehört, wenn sie im Terminal endet, und an welchem ihrer Enden. Dann darf auch weiter hinten an ihr ein Weg abgehen.</summary>
            internal int Strasse = -1;
            internal bool Vorn;
            internal readonly List<(int X, int Y)> Rueckzug = [];

            /// <summary>Liegt der Punkt sicher weiter weg? Das ist viel schneller gerechnet als der genaue Abstand, und die Wegsuche fragt sehr oft.</summary>
            internal bool Fern((int X, int Y) p, (int X, int Y) q, int abstand) =>
                Math.Max(p.X, q.X) < Math.Min(A.X, B.X) - abstand || Math.Min(p.X, q.X) > Math.Max(A.X, B.X) + abstand || Math.Max(p.Y, q.Y) < Math.Min(A.Y, B.Y) - abstand || Math.Min(p.Y, q.Y) > Math.Max(A.Y, B.Y) + abstand;

            internal bool Auf((int X, int Y) p) => !Fern(p, p, 100) && new Linie([A, B]).Fuss(p.X, p.Y).Abstand < 100;

            internal bool Offen((int X, int Y) p) => Punkte.Contains(p) || (Verbindung || Kai) && Auf(p) && (Verbindung || BleibtBucht(p));

            /// <summary>Bleibt zwischen allen Kreuzungen am Fahrweg der Krane noch irgendwo Platz für eine Haltebucht, wenn hier eine dazukommt?</summary>
            private bool BleibtBucht((int X, int Y) p)
            {
                var stellen = new List<int> { 0, Linie.Abstand(A.X, A.Y, B.X, B.Y), Linie.Abstand(A.X, A.Y, p.X, p.Y) };
                foreach (var k in Knoten) stellen.Add(Linie.Abstand(A.X, A.Y, k.X, k.Y));
                stellen.Sort();
                for (int i = 0; i + 1 < stellen.Count; i++) if (stellen[i + 1] - stellen[i] >= Buchtstueck) return true;
                return false;
            }
        }

        /// <summary>Wovor ein Fahrweg gebraucht wird: von a bis b ohne Kreuzung, weil dort Haltebuchten liegen.</summary>
        private readonly record struct Dienst(int Werk, (int X, int Y) A, (int X, int Y) B);

        private Lagermass Mass(Bauwerk w)
        {
            var (a, b) = (w.Punkt(0), w.Punkt(1));
            if (w.Lagen is < 1 or > 5) throw new Baufehler("Container stehen in 1 bis 5 Lagen.", w.Nr);
            if (w.Reihen is < 2 or > Block.MeisteReihen || w.Reihen % 2 != 0) throw new Baufehler($"Ein Containerlager hat 2 bis {Block.MeisteReihen} Reihen, immer zwei zusammen.", w.Nr);
            var achse = w.Zahlen.Length > 8 ? new Achse(w.Zahlen[7], w.Zahlen[8]) : Achse.Von(a, b).Nordost;
            int laenge = Math.Abs(achse.Hier(a).X - achse.Hier(b).X);
            if ((laenge + 50) / Block.Buchtbreite < KleinstesLager) throw new Baufehler($"Ein Containerlager ist mindestens {(KleinstesLager * Block.Buchtbreite + 999) / 1000} m lang.", w.Nr);
            int links = 0, rechts = 0; // Platz für die Quergänge an den Enden
            if (w.Reihen > Block.Reihen)
            {
                rechts = Lagergang;
                if (laenge >= ZweiGaenge) links = Lagergang;
            }
            int buchten = Buchten(laenge, w.Reihen);
            if (buchten < 2) throw new Baufehler("So tief geht es nur, wenn das Lager länger ist.", w.Nr);
            laenge = buchten * Block.Buchtbreite + links + rechts;
            // Zwei Haltebuchten braucht jedes Lager. Ist es kurz, beginnen sie entsprechend weiter vorn.
            var (schraeg, abstand) = laenge <= KurzesLager ? (KnappSchraeg, KnappAbstand) : (Schraeg, Buchtabstand);
            int bucht = 2 * schraeg + Stand, vorlauf = Math.Max(6_000, (abstand + bucht - laenge + 1) / 2), zahl = Math.Max(2, (laenge + 6_600 - bucht) / abstand + 1);
            return new(achse, Math.Min(achse.Hier(a).X, achse.Hier(b).X), laenge, buchten, links, rechts, zahl, vorlauf, schraeg, abstand);
        }

        private const int KurzesLager = 80_000, KnappAbstand = 33_000; // kurze Lager haben knappe Haltebuchten, damit sie auch auf kleine Flächen passen

        private readonly List<Koerper> _imWeg = []; // was es schon vor den Fahrwegen gibt

        /// <summary>Grundflächen, denen Fahrwege ausweichen. Sie sind hier nur ungefähr bekannt, denn die genauen hängen an den Fahrspuren.</summary>
        private void SammleFlaechen()
        {
            void Dazu(Bauwerk w, (int X, int Y)[] ecken) => _imWeg.Add(new Koerper(w.Nr, w.Art, ecken));
            foreach (var w in werke)
                switch (w.Art)
                {
                    case Werkart.Containerlager:
                    {
                        var m = Mass(w);
                        var (y, seite) = Vorderkante(w, m.Achse);
                        Dazu(w, Quader(m.Achse, m.X0, y + seite * 4_700, m.X0 + m.Laenge, y + seite * (Netz.Seitenabstand + Netz.Spurversatz + Lagertiefe(w.Reihen))));
                        break;
                    }
                    case Werkart.Halde:
                    {
                        var achse = Achse.Von(w.Punkt(0), w.Punkt(1));
                        var (y, seite) = Vorderkante(w, achse);
                        Dazu(w, Quader(achse, achse.Hier(w.Punkt(0)).X, y + seite * 4_700, achse.Hier(w.Punkt(1)).X, y + seite * (Netz.Spurversatz + Haldenabstand + w.Tiefe)));
                        break;
                    }
                    case Werkart.Abstellplatz:
                    {
                        var achse = Achse.Von(w.Punkt(0), w.Punkt(1));
                        var (y, seite) = Vorderkante(w, achse);
                        Dazu(w, Quader(achse, achse.Hier(w.Punkt(0)).X, y + seite * 2_700, achse.Hier(w.Punkt(1)).X, y + seite * 8_200));
                        break;
                    }
                    case Werkart.Parkplatz:
                        for (int i = 0; i < w.Parkreihen; i++) Dazu(w, Parkflaeche(w, i));
                        break;
                    case Werkart.Licht or Werkart.Gebaeude: Dazu(w, Grundflaeche(w)); break;
                }
            foreach (var k in _kais) _imWeg.Add(new Koerper(k.Werk, Werkart.Kaimauer, [k.Von, k.Bis, k.Achse.Ab(k.Von, k.Laenge, Kranstreifen), k.Achse.Ab(k.Von, 0, Kranstreifen)]));
        }

        private void SammleStrassen(List<(Bauwerk Werk, Linie Mitte, bool RandVon, bool RandBis, int Weg)> strassen)
        {
            foreach (var (w, mitte, _, _, _) in strassen)
                for (int i = 0; i + 1 < mitte.Punkte; i++)
                {
                    var (a, b) = (mitte.Punkt(i), mitte.Punkt(i + 1));
                    var r = Achse.Von(a, b);
                    int halb = w.Einbahn ? Einbahnhalb : Strassenhalb;
                    _imWeg.Add(new Koerper(w.Nr, Werkart.Strasse, [r.Ab(a, 0, -halb), r.Ab(b, 0, -halb), r.Ab(b, 0, halb), r.Ab(a, 0, halb)]));
                }
        }

        private static (int X, int Y)[] Grundflaeche(Bauwerk w)
        {
            var p = w.Punkt(0);
            var (hx, hy) = w.Art == Werkart.Gebaeude ? (17_300, 5_800) : w.Laterne ? (400, 400) : (700, 700);
            return Geometrie.Rechteck(Achse.Osten, p.X - hx, p.Y - hy, p.X + hx, p.Y + hy);
        }

        private static (int X, int Y)[] Quader(Achse a, int x0, int y0, int x1, int y1) => Geometrie.Rechteck(a, Math.Min(x0, x1), Math.Min(y0, y1), Math.Max(x0, x1), Math.Max(y0, y1));

        /// <summary>Wo im Koordinatenkreuz einer Fläche ihr Fahrweg liegt und auf welcher Seite davon die Fläche.</summary>
        private static (int Y, int Seite) Vorderkante(Bauwerk w, Achse achse)
        {
            var (a, b) = (w.Punkt(0), w.Punkt(1));
            return ((int)(((long)achse.Hier(a).Y + achse.Hier(b).Y) / 2), Achse.Von(a, b).Gleich(achse) > 0 ? w.Seite : -w.Seite);
        }

        /// <summary>Die Stellplätze einer Reihe, ohne die Fahrwege davor und dahinter.</summary>
        private static (int X, int Y)[] Parkflaeche(Bauwerk w, int reihe)
        {
            var achse = Achse.Von(w.Punkt(0), w.Punkt(1));
            var (y, seite) = Vorderkante(w, achse);
            int x0 = achse.Hier(w.Punkt(0)).X;
            return Quader(achse, x0, y + seite * (reihe * Parkreihe + 4_700), x0 + w.Parkplaetze * Parkbreite, y + seite * ((reihe + 1) * Parkreihe - 4_700));
        }

        /// <summary>Läuft hier schon eine gerade Straße des Spielers?</summary>
        private static bool AnStrasse(List<(Bauwerk Werk, Linie Mitte, bool RandVon, bool RandBis, int Weg)> strassen, (int X, int Y) a, (int X, int Y) b)
        {
            var r = Achse.Von(a, b);
            long mx = ((long)a.X + b.X) / 2, my = ((long)a.Y + b.Y) / 2;
            foreach (var (w, mitte, _, _, _) in strassen)
                if (!w.Kurve && mitte.Fuss(mx, my).Abstand <= Flucht && Math.Abs(Achse.Von(w.Punkt(0), w.Punkt(1)).Quer(r)) <= 5_000) return true;
            return false;
        }

        /// <summary>Alles, was im Terminal einen Fahrweg vor sich braucht und keine Straße hat.</summary>
        private List<Dienst> Dienste(int t, List<(Bauwerk Werk, Linie Mitte, bool RandVon, bool RandBis, int Weg)> strassen)
        {
            var dienste = new List<Dienst>();
            foreach (var w in werke)
            {
                if (w.Art is not (Werkart.Containerlager or Werkart.Halde or Werkart.Parkplatz)) continue;
                var (a, b) = (w.Punkt(0), w.Punkt(1));
                var achse = Achse.Von(a, b);
                if (w.Seite < 0) achse = achse.Umgekehrt; // jetzt liegt die Fläche links, und auf der nahen Fahrspur geht es gegen diese Richtung
                int y = achse.Hier(a).Y, x0 = Math.Min(achse.Hier(a).X, achse.Hier(b).X), x1 = Math.Max(achse.Hier(a).X, achse.Hier(b).X);
                if (TerminalAn(achse.Welt((x0 + x1) / 2, y + 10_000)) != t) continue;
                if (w.Art == Werkart.Parkplatz)
                {
                    // Jede Reihe hat vorn und hinten einen Weg. Vorn wird eingebogen, hinten auf der anderen Seite wieder hinaus
                    x1 = x0 + w.Parkplaetze * Parkbreite;
                    for (int i = 0; i <= w.Parkreihen; i++)
                    {
                        var (p, q) = (achse.Welt(x0, y + i * Parkreihe), achse.Welt(x1 + Zulauf, y + i * Parkreihe));
                        if (!AnStrasse(strassen, p, q)) dienste.Add(new(w.Nr, p, q));
                    }
                    continue;
                }
                if (AnStrasse(strassen, a, b)) continue;
                int anfang, ende; // die Buchten zählen in Fahrtrichtung, also von x1 nach x0
                if (w.Art == Werkart.Containerlager)
                {
                    var m = Mass(w);
                    // Das Lager beginnt immer im Westen seines eigenen Koordinatenkreuzes
                    x1 = m.Achse.Gleich(achse) > 0 ? x0 + m.Laenge : x1;
                    anfang = x1 + m.Vorlauf;
                    ende = anfang - (m.Zahl - 1) * m.Abstand - 2 * m.Schraeg - Stand;
                }
                else
                {
                    int laenge = (x1 - x0 + 50) / Haldenplatz.Raster * Haldenplatz.Raster;
                    anfang = x0 + laenge - 8_000;
                    ende = anfang - (Math.Clamp(laenge / Haldenbuchten, 1, 4) - 1) * Haldenbuchten - Buchtlaenge;
                }
                // Auch die Fläche selbst darf nicht in die Kreuzungen am Ende des Wegs ragen
                dienste.Add(new(w.Nr, achse.Welt(Math.Min(ende, x0 + 5_000), y), achse.Welt(Math.Max(anfang, x1 - 5_000), y)));
            }
            return dienste;
        }

        /// <summary>Danach richten sich die Flächen: nach dem längsten Stück Kaikante am Terminal, ohne Kai nach seiner längsten Seite.</summary>
        internal static Achse Hauptrichtung((int X, int Y)[] rand, IReadOnlyList<Kaiplatz> kais)
        {
            var achse = Achse.Osten;
            int lang = 0;
            foreach (var k in kais)
            {
                int hier = 0;
                for (int x = 2_500; x < k.Laenge; x += 5_000)
                {
                    var p = k.Achse.Ab(k.Von, x, 3_000);
                    if (Geometrie.Innen(rand, p.X, p.Y)) hier += 5_000;
                }
                if (hier > lang) (lang, achse) = (hier, k.Achse);
            }
            if (lang > 0) return achse;
            for (int i = 0; i < rand.Length; i++)
            {
                var (a, b) = (rand[i], rand[(i + 1) % rand.Length]);
                int l = Linie.Abstand(a.X, a.Y, b.X, b.Y);
                if (l > lang + 100) (lang, achse) = (l, Achse.Von(a, b));
            }
            return achse;
        }

        /// <summary>Liegt dieses Rechteck ganz im Terminal und stößt nirgends an?</summary>
        private bool Platz(int t, (int X, int Y)[] ecken, List<int>? ohne = null)
        {
            for (int i = 0; i < ecken.Length; i++)
            {
                var (a, b) = (ecken[i], ecken[(i + 1) % ecken.Length]);
                int teile = Math.Max(1, Linie.Abstand(a.X, a.Y, b.X, b.Y) / 8_000);
                for (int k = 0; k < teile; k++)
                    if (!Geometrie.Innen(_terminals[t].Rand, a.X + ((long)b.X - a.X) * k / teile, a.Y + ((long)b.Y - a.Y) * k / teile)) return false;
            }
            return Hindernis(ecken, ohne) == null;
        }

        private Koerper? Hindernis((int X, int Y)[] ecken, List<int>? ohne = null)
        {
            var feld = new Koerper(0, Werkart.Strasse, ecken);
            foreach (var k in _imWeg) if ((ohne == null || !ohne.Contains(k.Werk)) && k.Stoesst(feld)) return k;
            return null;
        }

        /// <summary>Ein Streifen von p nach q in diesem Koordinatenkreuz, so weit nach beiden Seiten.</summary>
        private static (int X, int Y)[] Streifen(Achse achse, (int X, int Y) p, (int X, int Y) q, int halb)
        {
            var r = Achse.Von(p, q);
            (int X, int Y) W((int X, int Y) o, int laengs, int quer) { var (x, y) = r.Ab(o, laengs, quer); return achse.Welt(x, y); }
            return [W(p, 0, -halb), W(q, 0, -halb), W(q, 0, halb), W(p, 0, halb)];
        }

        private readonly Dictionary<int, int> _gekuerzt = []; // je Straße: so viel fehlt an ihrem Anfang

        /// <summary>Bleibt neben einer Kreuzung am Fahrweg der Krane noch Platz für eine Haltebucht?</summary>
        private static bool BuchtDaneben(int x, int von, int bis) => Math.Max(x - von, bis - x) >= Buchtstueck;

        /// <summary>
        /// Läuft eine Straße bis an einen kurzen Kai und ließe dort neben sich keinen Platz für eine Haltebucht, endet sie weiter hinten. Der Fahrweg führt dann außen herum.
        /// </summary>
        private void KuerzeAmKai(List<(Bauwerk Werk, Linie Mitte, bool RandVon, bool RandBis, int Weg)> strassen)
        {
            const int Ende = Kaistrasse + 28_000;
            for (int nr = 0; nr < strassen.Count; nr++)
            {
                var (w, mitte, randVon, randBis, weg) = strassen[nr];
                if (w.Kurve || w.Fest) continue;
                foreach (var k in _kais)
                {
                    var (a, b) = (k.Achse.Hier((long)w.Punkt(0).X - k.Von.X, (long)w.Punkt(0).Y - k.Von.Y), k.Achse.Hier((long)w.Punkt(1).X - k.Von.X, (long)w.Punkt(1).Y - k.Von.Y));
                    bool vorn = a.Y < b.Y; // das Ende am Kai ist der Anfang der Straße
                    if (!vorn) (a, b) = (b, a);
                    if (vorn ? randVon : randBis) continue;
                    if (a.Y < 0 || a.Y > Ende - 8_000 || b.Y < Ende + 20_000 || a.X < 0 || a.X > k.Laenge || TerminalAn(vorn ? w.Punkt(0) : w.Punkt(1)) < 0) continue;
                    if (Math.Abs(Achse.Von(w.Punkt(0), w.Punkt(1)).Gleich(k.Achse)) > 500_000 || BuchtDaneben(a.X, 11_500, k.Laenge - 11_500)) continue;
                    var p = k.Achse.Ab(k.Von, (int)(a.X + ((long)b.X - a.X) * (Ende - a.Y) / (b.Y - a.Y)), Ende);
                    var kante = vorn ? w.Punkt(0) : w.Punkt(1);
                    if (Entbehrlich(w, p, kante, strassen)) strassen[nr] = Bis(strassen[nr], vorn, p);
                    break;
                }
            }
        }

        /// <summary>
        /// Führt eine Straße im Terminal in ein Lager, eine Halde, einen Parkplatz oder den Fahrweg davor, endet sie einfach vorher. Von dort geht es auf Fahrwegen weiter.
        /// </summary>
        private void KuerzeVorFlaechen(List<(Bauwerk Werk, Linie Mitte, bool RandVon, bool RandBis, int Weg)> strassen)
        {
            const int Luft = 16_000, Voraus = 10_000, Schritt = 1_000;
            for (int t = 0; t < _terminals.Count; t++)
            {
                var felder = new List<Koerper>();
                foreach (var d in Dienste(t, strassen))
                {
                    var r = Achse.Von(d.A, d.B);
                    felder.Add(new Koerper(d.Werk, Werkart.Strasse, [r.Ab(d.A, 0, -Strassenhalb), r.Ab(d.B, 0, -Strassenhalb), r.Ab(d.B, 0, Strassenhalb), r.Ab(d.A, 0, Strassenhalb)]));
                }
                if (felder.Count == 0) continue;
                foreach (var k in _imWeg) if (k.Art is Werkart.Containerlager or Werkart.Halde or Werkart.Parkplatz && felder.Exists(f => f.Werk == k.Werk)) felder.Add(k);
                for (int nr = 0; nr < strassen.Count; nr++)
                    foreach (bool vorn in new[] { true, false })
                    {
                        var (w, mitte, randVon, randBis, weg) = strassen[nr];
                        if (w.Kurve || w.Fest || (vorn ? randVon : randBis)) continue;
                        var (a, b) = vorn ? (w.Punkt(1), w.Punkt(0)) : (w.Punkt(0), w.Punkt(1)); // b liegt im Terminal
                        if (TerminalAn(b) != t) continue;
                        var r = Achse.Von(a, b);
                        int lang = Linie.Abstand(a.X, a.Y, b.X, b.Y), drin = -1, stoss = -1;
                        for (int s = 0; s < lang + Voraus && stoss < 0; s += Schritt)
                        {
                            if (TerminalAn(r.Ab(a, s, 0)) != t) { if (s <= lang) drin = -1; continue; }
                            if (drin < 0) drin = s;
                            var feld = new Koerper(0, Werkart.Strasse, [r.Ab(a, s, -Strassenhalb), r.Ab(a, s + Schritt, -Strassenhalb), r.Ab(a, s + Schritt, Strassenhalb), r.Ab(a, s, Strassenhalb)]);
                            foreach (var f in felder) if (f.Stoesst(feld)) { stoss = s; break; }
                        }
                        int neu = stoss - Luft;
                        if (stoss < 0 || neu >= lang || neu < drin - 4_000 || neu < 20_000) continue;
                        var p = r.Ab(a, neu, 0);
                        if (!Entbehrlich(w, p, b, strassen)) continue;
                        strassen[nr] = Bis(strassen[nr], vorn, p);
                    }
            }
        }

        /// <summary>Hängt an diesem Ende der Straße nichts, was sie dort noch braucht?</summary>
        private bool Entbehrlich(Bauwerk w, (int X, int Y) p, (int X, int Y) ende, List<(Bauwerk Werk, Linie Mitte, bool RandVon, bool RandBis, int Weg)> strassen)
        {
            var stueck = new Linie([p, ende]);
            foreach (var (o, andere, _, _, _) in strassen)
            {
                if (o == w) continue;
                for (int i = 0; i + 1 < andere.Punkte; i++) if (Geometrie.Treffen(andere.Punkt(i), andere.Punkt(i + 1), p, ende)) return false;
                foreach (var q in new[] { andere.Punkt(0), andere.Punkt(andere.Punkte - 1) }) if (stueck.Fuss(q.X, q.Y).Abstand <= Andockweite) return false;
            }
            foreach (var o in werke)
            {
                if (o.Art == Werkart.Tor && stueck.Fuss(o.Punkt(0).X, o.Punkt(0).Y).Abstand < 10_000) return false;
                if (o.Art is Werkart.Containerlager or Werkart.Halde or Werkart.Abstellplatz or Werkart.Parkplatz && (stueck.Fuss(o.Punkt(0).X, o.Punkt(0).Y).Abstand < Flucht || stueck.Fuss(o.Punkt(1).X, o.Punkt(1).Y).Abstand < Flucht)) return false;
            }
            return true;
        }

        /// <summary>Dieselbe Straße, aber an einem Ende nur bis p.</summary>
        private (Bauwerk Werk, Linie Mitte, bool RandVon, bool RandBis, int Weg) Bis((Bauwerk Werk, Linie Mitte, bool RandVon, bool RandBis, int Weg) alt, bool vorn, (int X, int Y) p)
        {
            var kante = vorn ? alt.Werk.Punkt(0) : alt.Werk.Punkt(1);
            if (vorn) _gekuerzt[alt.Werk.Nr] = _gekuerzt.GetValueOrDefault(alt.Werk.Nr) + Linie.Abstand(p.X, p.Y, kante.X, kante.Y);
            var punkte = new List<(int X, int Y)>();
            for (int i = 0; i < alt.Mitte.Punkte; i++) punkte.Add(alt.Mitte.Punkt(i));
            punkte[vorn ? 0 : ^1] = p;
            int[] zahlen = [.. alt.Werk.Zahlen];
            (zahlen[vorn ? 0 : 2], zahlen[vorn ? 1 : 3]) = p;
            return (alt.Werk with { Zahlen = zahlen }, new Linie(punkte), alt.RandVon, alt.RandBis, alt.Weg);
        }

        private readonly List<(int Werk, int Terminal)> _bisZumKai = []; // Straßen des Spielers, die bis an den Fahrweg der Krane reichen

        /// <summary>
        /// Straßen des Spielers, die auf die Kaikante zulaufen und bis an den Fahrweg der Krane reichen, kurz davor enden oder darüber hinausgehen. Dort entsteht einfach eine Kreuzung.
        /// </summary>
        private List<(int Werk, int X, int Nah)> Zulaeufe(int t, Kaiplatz k, List<(Bauwerk Werk, Linie Mitte, bool RandVon, bool RandBis, int Weg)> strassen)
        {
            var liste = new List<(int Werk, int X, int Nah)>();
            foreach (var (w, _, _, _, _) in strassen)
            {
                if (w.Kurve || w.Abriss || Math.Abs(Achse.Von(w.Punkt(0), w.Punkt(1)).Gleich(k.Achse)) > 500_000) continue; // flacher als 60 Grad
                var (a, b) = (k.Achse.Hier((long)w.Punkt(0).X - k.Von.X, (long)w.Punkt(0).Y - k.Von.Y), k.Achse.Hier((long)w.Punkt(1).X - k.Von.X, (long)w.Punkt(1).Y - k.Von.Y));
                if (a.Y > b.Y) (a, b) = (b, a);
                if (a.Y > Kaistrasse + 45_000 || b.Y < Kaistrasse + 20_000) continue;
                int x = (int)(a.X + ((long)b.X - a.X) * (Kaistrasse - a.Y) / (b.Y - a.Y));
                if (x > 0 && x < k.Laenge && TerminalAn(k.Achse.Ab(k.Von, x, Kaistrasse)) == t) liste.Add((w.Nr, x, a.Y));
            }
            return liste;
        }

        /// <summary>Der Fahrweg hinter den Kranen, je gerades Stück Kaikante einer, wo dort Platz ist und noch keine Straße des Spielers verläuft.</summary>
        private void Kaiwege(int t, Achse achse, List<(Bauwerk Werk, Linie Mitte, bool RandVon, bool RandBis, int Weg)> strassen, List<Strang> straenge)
        {
            const int schritt = 2_000;
            var kurze = new List<Strang>();
            (int Kai, (int X, int Y) Ende, bool Ecke)? vorher = null;
            for (int nr = 0; nr < _kais.Count; nr++)
            {
                var k = _kais[nr];
                bool strasse = false;
                foreach (var (w, mitte, _, _, _) in strassen)
                {
                    if (w.Kurve || Math.Abs(Achse.Von(w.Punkt(0), w.Punkt(1)).Quer(k.Achse)) > 180_000) continue;
                    var m = mitte.Ort(mitte.Laenge / 2);
                    foreach (var p in new[] { w.Punkt(0), m, w.Punkt(1) })
                    {
                        var (x, y) = k.Achse.Hier((long)p.X - k.Von.X, (long)p.Y - k.Von.Y);
                        strasse |= y is > 25_000 and < 54_000 && x > 0 && x < k.Laenge && TerminalAn(p) == t;
                    }
                }
                if (strasse) { vorher = null; continue; }
                var zulaeufe = Zulaeufe(t, k, strassen);
                var ohne = zulaeufe.ConvertAll(static z => z.Werk);
                // Knickt die Mauer, treffen sich die Wege beider Stücke auf der Winkelhalbierenden
                int Knick(Kaiplatz a, Kaiplatz b) { long g = a.Achse.Gleich(b.Achse), q = a.Achse.Quer(b.Achse); return (int)(Kaistrasse * q / (1_000_000 + g)); }
                bool davor = nr > 0 && _kais[nr - 1].Werk == k.Werk, danach = nr + 1 < _kais.Count && _kais[nr + 1].Werk == k.Werk;
                int lo = davor ? Knick(_kais[nr - 1], k) : 0, hi = k.Laenge - (danach ? Knick(k, _kais[nr + 1]) : 0);
                int von = -1, bestVon = 0, bestBis = -1;
                for (int x = lo; ; x += schritt)
                {
                    bool frei = x + schritt <= hi && Platz(t, [k.Achse.Ab(k.Von, x, Kaistrasse - 4_400), k.Achse.Ab(k.Von, x + schritt, Kaistrasse - 4_400), k.Achse.Ab(k.Von, x + schritt, Kaistrasse + 4_400), k.Achse.Ab(k.Von, x, Kaistrasse + 4_400)], ohne);
                    if (frei && von < 0) von = x;
                    if (!frei && von >= 0)
                    {
                        if (x - von > bestBis - bestVon) (bestVon, bestBis) = (von, x);
                        von = -1;
                    }
                    if (x > hi) break;
                }
                if (bestBis - bestVon < 30_000) { vorher = null; continue; }
                bool eckeVon = davor && bestVon == lo && vorher is { } v0 && v0.Kai == nr - 1 && v0.Ecke, eckeBis = danach && hi - bestBis < schritt;
                (int X, int Y) W(int x) => achse.Hier(k.Achse.Ab(k.Von, x, Kaistrasse));
                var a = eckeVon ? vorher!.Value.Ende : W(bestVon + (davor && bestVon == lo ? 0 : 11_500));
                var b = W(eckeBis ? hi : bestBis - 11_500);
                if (Math.Abs(a.Y - b.Y) < 100) b.Y = a.Y; // Rundung
                var s = new Strang(a, b, false) { Kai = true };
                int l = Linie.Abstand(a.X, a.Y, b.X, b.Y), teile = Math.Max(1, l / 150_000);
                for (int i = 0; i <= teile; i++) s.Punkte.Add(((int)(a.X + ((long)b.X - a.X) * i / teile), (int)(a.Y + ((long)b.Y - a.Y) * i / teile)));
                foreach (var (werk, x, nah) in zulaeufe)
                {
                    if (x < bestVon + 11_500 || x > bestBis - 11_500 || !BuchtDaneben(x, bestVon + 11_500, bestBis - 11_500)) continue;
                    var p = W(x);
                    if (a.Y == b.Y) p.Y = a.Y;
                    if (nah > Kaistrasse)
                    {
                        // Es fehlen noch ein paar Meter
                        Bauwerk w = null!;
                        foreach (var (o, _, _, _, _) in strassen) if (o.Nr == werk) w = o;
                        var ziel = k.Achse.Ab(k.Von, x, Kaistrasse);
                        int Weit((int X, int Y) o) => Linie.Abstand(o.X, o.Y, ziel.X, ziel.Y);
                        var ende = achse.Hier(Weit(w.Punkt(0)) < Weit(w.Punkt(1)) ? w.Punkt(0) : w.Punkt(1));
                        if (!Platz(t, Streifen(achse, ende, p, Strassenhalb), ohne)) continue;
                        var stueck = new Strang(ende, p, false) { Drin = true };
                        stueck.Knoten.AddRange([ende, p]);
                        kurze.Add(stueck);
                    }
                    s.Punkte.Add(p);
                    s.Knoten.Add(p);
                    _bisZumKai.Add((werk, t));
                }
                // Stücke an einer Ecke gehören schon zusammen
                if (eckeVon) { s.Drin = straenge[^1].Drin; s.Knoten.Add(a); straenge[^1].Knoten.Add(a); }
                straenge.Add(s);
                vorher = (nr, b, eckeBis);
            }
            straenge.AddRange(kurze);
        }

        /// <summary>Alle Fahrwege eines Terminals als gerade Linien in Kartenkoordinaten.</summary>
        private void Fahrwege(int t, List<(Bauwerk Werk, Linie Mitte, bool RandVon, bool RandBis, int Weg)> strassen, List<(Bauwerk Werk, Linie Mitte, bool RandVon, bool RandBis, int Weg)> dazu)
        {
            var achse = Hauptrichtung(_terminals[t].Rand, _kais);
            var straenge = new List<Strang>();
            Kaiwege(t, achse, strassen, straenge);
            foreach (var s in straenge) s.Drin |= straenge[0].Knoten.Count > 0 && s.Knoten.Count > 0; // ein durchgehender Kai mit Ecken
            Flaechenwege(t, achse, Dienste(t, strassen), straenge);
            Parkenden(t, achse, strassen, straenge);
            if (straenge.Count == 0) return;
            straenge[0].Drin = true;

            int eigene = straenge.Count;
            Anschluesse(t, achse, strassen, straenge);
            var suche = new Wegsuche(this, t, achse, straenge);
            for (int i = 0; i < eigene; i++) Verbinde(suche, straenge[i], straenge);
            for (int i = eigene; i < straenge.Count; i++) if (straenge[i].Fest || !straenge[i].Drin) Verbinde(suche, straenge[i], straenge);
            // Was beim ersten Mal nicht ging, geht vielleicht über einen Anschluss
            foreach (var s in straenge.ToArray()) if (!s.Drin) Verbinde(suche, s, straenge);

            // Geht der Weg weiter hinten von der Straße ab, endet sie dort
            foreach (var s in straenge)
            {
                if (s.Strasse < 0 || s.Knoten.Count == 0 || s.Rueckzug.Count == 0 || s.Knoten.Contains(s.B)) continue;
                var p = s.Knoten[0];
                foreach (var k in s.Knoten) if (Linie.Abstand(k.X, k.Y, s.B.X, s.B.Y) < Linie.Abstand(p.X, p.Y, s.B.X, s.B.Y)) p = k;
                if (!s.Rueckzug.Contains(p)) continue;
                int nr = strassen.FindIndex(x => x.Werk.Nr == s.Strasse);
                var (ab, ende) = (achse.Welt(p.X, p.Y), achse.Welt(s.B.X, s.B.Y));
                bool noetig = !Entbehrlich(strassen[nr].Werk, ab, ende, strassen);
                foreach (var o in straenge) if (o != s) foreach (var k in o.Knoten) noetig |= k != p && new Linie([p, s.B]).Fuss(k.X, k.Y).Abstand < 600;
                if (noetig) continue;
                strassen[nr] = Bis(strassen[nr], s.Vorn, ab);
                s.B = p;
            }

            foreach (var s in straenge)
                if (!s.Fest)
                {
                    if (Wendeplatz(t, achse, s, s.A, s.B, straenge) is { } a) s.A = a;
                    if (Wendeplatz(t, achse, s, s.B, s.A, straenge) is { } b) s.B = b;
                }

            var linien = new List<((int X, int Y) A, (int X, int Y) B)>();
            foreach (var s in straenge) if (!s.Fest && Linie.Abstand(s.A.X, s.A.Y, s.B.X, s.B.Y) >= 100) linien.Add((s.A, s.B)); // was zusammenfällt, braucht keinen Weg dazwischen
            Fasse(linien, straenge);
            foreach (var (a, b) in linien)
            {
                var (p, q) = (achse.Welt(a.X, a.Y), achse.Welt(b.X, b.Y));
                bool laengs = Math.Abs((long)b.X - a.X) >= Math.Abs((long)b.Y - a.Y);
                if (laengs ? b.X < a.X : b.Y < a.Y) (p, q) = (q, p); // immer gleich herum, damit ein Umbau die Fahrspuren wiedererkennt
                var w = new Bauwerk(_terminals[t].Werk, Werkart.Strasse, "Fahrweg", [p.X, p.Y, q.X, q.Y, 0, Wegtempo, 1, 0]);
                dazu.Add((w, new Linie([p, q]), false, false, laengs ? 1 : 2));
            }
        }

        /// <summary>Je Linie, an der Flächen liegen, ein Strang. Liegen sie in einer Flucht, teilen sie sich ihn.</summary>
        private void Flaechenwege(int t, Achse achse, List<Dienst> dienste, List<Strang> straenge)
        {
            var reihen = new List<(bool Laengs, int Quer, List<(int Von, int Bis, int Werk)> Teile)>();
            foreach (var d in dienste)
            {
                var (a, b) = (achse.Hier(d.A), achse.Hier(d.B));
                bool laengs = Math.Abs((long)a.X - b.X) > Math.Abs((long)a.Y - b.Y);
                if ((laengs ? Math.Abs(a.Y - b.Y) : Math.Abs(a.X - b.X)) > 300) throw new Baufehler("Im Terminal stehen Flächen längs oder quer zum Kai. Schräg geht es nur an einer Straße.", d.Werk);
                int quer = laengs ? a.Y : a.X, von = laengs ? Math.Min(a.X, b.X) : Math.Min(a.Y, b.Y), bis = laengs ? Math.Max(a.X, b.X) : Math.Max(a.Y, b.Y);
                var reihe = reihen.Find(r => r.Laengs == laengs && Math.Abs(r.Quer - quer) <= Flucht);
                if (reihe.Teile == null) reihen.Add(reihe = (laengs, quer, []));
                reihe.Teile.Add((von, bis, d.Werk));
            }
            foreach (var (laengs, quer, teile) in reihen)
            {
                (int X, int Y) P(int s) => laengs ? (s, quer) : (quer, s);
                teile.Sort();
                // Der Fahrweg am Kai dient auch allem, was genau an ihm liegt
                for (int i = 0; i < straenge.Count; i++)
                {
                    var k = straenge[i];
                    if (!laengs || Math.Abs(k.A.Y - quer) > Flucht || Math.Abs(k.B.Y - quer) > Flucht) continue;
                    var hier = teile.FindAll(d => d.Bis > k.A.X && d.Von < k.B.X);
                    if (hier.Count == 0) continue;
                    foreach (var d in hier)
                    {
                        if (d.Von < k.A.X + Netz.Kreuzungsradius || d.Bis > k.B.X - Netz.Kreuzungsradius) throw new Baufehler("So reicht die Fläche über das Ende des Fahrwegs am Kai hinaus.", d.Werk);
                        k.Punkte.RemoveAll(p => p.X > d.Von - Netz.Kreuzungsradius && p.X < d.Bis + Netz.Kreuzungsradius);
                        teile.Remove(d);
                    }
                }
                for (int i = 0; i < teile.Count;)
                {
                    int von = teile[i].Von, bis = teile[i].Bis, werk = teile[i].Werk;
                    var luecken = new List<int>();
                    for (i++; i < teile.Count; i++)
                    {
                        if (teile[i].Von > bis + 2 * Wegende)
                        {
                            if (teile[i].Von > bis + 90_000 || !Platz(t, Streifen(achse, P(bis), P(teile[i].Von), Strassenhalb))) break;
                            luecken.Add((bis + teile[i].Von) / 2);
                        }
                        bis = Math.Max(bis, teile[i].Bis);
                        werk = Math.Max(werk, teile[i].Werk);
                    }
                    var s = new Strang(P(von - Wegende), P(bis + Wegende), false);
                    if (laengs) MitKaiweg(t, achse, s, straenge);
                    var ecken = Streifen(achse, s.A, s.B, Strassenhalb);
                    var da = Hindernis(ecken);
                    if (da != null && da.Werk > werk && da.Art != Werkart.Kaimauer) throw new Baufehler($"Hier verläuft der Fahrweg vor {Name(werk)}.", werk);
                    if (da != null) throw new Baufehler(da.Art == Werkart.Kaimauer ? "Hier fahren die Krane. Der Fahrweg vor der Fläche muss dahinter liegen." : $"Auf dem Fahrweg davor steht {Name(da.Werk)}.", da.Werk == werk ? 0 : da.Werk);
                    if (!Platz(t, ecken)) throw new Baufehler($"Der Fahrweg davor braucht an beiden Enden noch {(Wegende + 999) / 1000} m bis zum Rand des Terminals.", werk);
                    if (!laengs) BisZumKaiweg(t, achse, s, straenge);
                    s.Punkte.Add(s.A);
                    foreach (int l in luecken) s.Punkte.Add(P(l));
                    s.Punkte.Add(s.B);
                    straenge.Add(s);
                }
            }
        }

        /// <summary>Ragt eine Fläche ein kleines Stück in den Fahrweg am Kai, hört er dort auf, und ihrer beginnt zwei Schritte daneben. Dann wird aus beiden einer in ihrer Flucht.</summary>
        private void MitKaiweg(int t, Achse achse, Strang s, List<Strang> straenge)
        {
            const int nah = 2 * Strassenhalb;
            for (int i = straenge.Count - 1; i >= 0; i--)
            {
                var k = straenge[i];
                int links = Math.Min(k.A.X, k.B.X), rechts = Math.Max(k.A.X, k.B.X);
                if (!k.Kai || k.Knoten.Count > 0 || Math.Abs(k.A.Y - s.A.Y) >= nah || Math.Abs(k.B.Y - s.A.Y) >= nah || links > s.B.X + nah || rechts < s.A.X - nah) continue;
                (int X, int Y) a = (Math.Min(links, s.A.X), s.A.Y), b = (Math.Max(rechts, s.B.X), s.A.Y);
                if (!Platz(t, Streifen(achse, a, b, Strassenhalb))) continue;
                (s.A, s.B) = (a, b);
                straenge.RemoveAt(i);
            }
        }

        /// <summary>Endet ein Weg quer zum Kai kurz vor dem Fahrweg der Krane, geht er noch bis zu ihm.</summary>
        private void BisZumKaiweg(int t, Achse achse, Strang s, List<Strang> straenge)
        {
            foreach (var k in straenge)
            {
                if (!k.Kai || k.A.Y != k.B.Y || s.A.Y <= k.A.Y || s.A.Y > k.A.Y + 24_000) continue;
                (int X, int Y) ziel = (s.A.X, k.A.Y);
                int von = Math.Min(k.A.X, k.B.X), bis = Math.Max(k.A.X, k.B.X);
                bool amWeg = ziel.X >= von && ziel.X <= bis;
                if (amWeg && !k.Offen(ziel) || ziel.X < von - 40_000 || ziel.X > bis + 40_000 || !Platz(t, Streifen(achse, ziel, s.A, Strassenhalb))) continue;
                s.A = ziel;
                if (amWeg) { s.Knoten.Add(ziel); k.Knoten.Add(ziel); }
                return;
            }
        }

        /// <summary>Wer vom Parkplatz kommt, fährt zum selben Ende hinaus, von dem er gekommen ist. Dort sind die Wege vor und hinter jeder Reihe verbunden.</summary>
        private void Parkenden(int t, Achse achse, List<(Bauwerk Werk, Linie Mitte, bool RandVon, bool RandBis, int Weg)> strassen, List<Strang> straenge)
        {
            foreach (var w in werke)
            {
                if (w.Art != Werkart.Parkplatz) continue;
                var r = Achse.Von(w.Punkt(0), w.Punkt(1));
                if (w.Seite < 0) r = r.Umgekehrt;
                int y = r.Hier(w.Punkt(0)).Y, x = Math.Min(r.Hier(w.Punkt(0)).X, r.Hier(w.Punkt(1)).X) + w.Parkplaetze * Parkbreite + Zulauf + Wegende;
                if (TerminalAn(r.Welt(x - 30_000, y + 10_000)) != t) continue;
                for (int i = 0; i < w.Parkreihen; i++)
                {
                    var (a, b) = (r.Welt(x, y + i * Parkreihe), r.Welt(x, y + (i + 1) * Parkreihe));
                    if (AnStrasse(strassen, a, b)) continue;
                    var (p, q) = (achse.Hier(a), achse.Hier(b));
                    var (von, nach) = (straenge.Find(s => Nahe(ref p, s)), straenge.Find(s => Nahe(ref q, s)));
                    if (von == null || nach == null) continue; // an einer eigenen Straße kommt man auch so weiter
                    if (Math.Abs(p.X - q.X) < 100) q.X = p.X; else if (Math.Abs(p.Y - q.Y) < 100) q.Y = p.Y;
                    if (!Platz(t, Streifen(achse, p, q, Strassenhalb))) throw new Baufehler($"Neben den Plätzen müssen {(Zulauf + Wegende + Strassenhalb + 999) / 1000} m frei bleiben. Dort fahren die Wege zusammen.", w.Nr);
                    var s = new Strang(p, q, false);
                    s.Punkte.AddRange([p, q]);
                    s.Knoten.AddRange([p, q]);
                    foreach (var (n, o) in new[] { (von, p), (nach, q) }) { if (!n.Knoten.Contains(o)) n.Knoten.Add(o); if (!n.Punkte.Contains(o)) n.Punkte.Add(o); }
                    straenge.Add(s);
                }
            }
            static bool Nahe(ref (int X, int Y) p, Strang s)
            {
                foreach (var o in s.Punkte) if (Linie.Abstand(o.X, o.Y, p.X, p.Y) < 300) { p = o; return true; }
                if (new Linie([s.A, s.B]).Fuss(p.X, p.Y).Abstand > 300) return false;
                if (s.A.Y == s.B.Y) p.Y = s.A.Y; else p.X = s.A.X;
                return true;
            }
        }

        /// <summary>Wo Straßen des Spielers ins Terminal führen, schließen die Fahrwege an.</summary>
        private void Anschluesse(int t, Achse achse, List<(Bauwerk Werk, Linie Mitte, bool RandVon, bool RandBis, int Weg)> strassen, List<Strang> straenge)
        {
            int eigene = straenge.Count;
            foreach (var (w, mitte, randVon, randBis, _) in strassen)
            {
                if (w.Abriss) continue;
                foreach (bool ende in new[] { false, true })
                {
                    if (ende ? randBis : randVon) continue;
                    var e = mitte.Punkt(ende ? mitte.Punkte - 1 : 0);
                    var innen = mitte.Punkt(ende ? mitte.Punkte - 2 : 1);
                    if (Hineinpunkt(t, achse, e, Achse.Von(innen, e)) is not { } p) continue;
                    if (_bisZumKai.Contains((w.Nr, t)) && !AmLand(e, innen)) continue;
                    var (a, b) = (achse.Hier(e), achse.Hier(p));
                    // Ist dort schon ein Weg zu Ende, führt sie genau dorthin
                    Strang? da = null;
                    (int X, int Y) an = default;
                    foreach (var s in straenge) foreach (var q in s.Punkte) if (Linie.Abstand(q.X, q.Y, b.X, b.Y) < Andockweite && (da == null || Linie.Abstand(q.X, q.Y, b.X, b.Y) < Linie.Abstand(an.X, an.Y, b.X, b.Y))) (da, an) = (s, q);
                    if (da != null)
                    {
                        if (!da.Knoten.Contains(an)) da.Knoten.Add(an);
                        if (Linie.Abstand(a.X, a.Y, an.X, an.Y) < 300) continue;
                        var kurz = new Strang(a, an, false);
                        kurz.Punkte.Add(an);
                        kurz.Knoten.AddRange([a, an]);
                        straenge.Add(kurz);
                        continue;
                    }
                    bool drin = Linie.Abstand(a.X, a.Y, b.X, b.Y) < 600;
                    if (drin) { var r = achse.Hier(innen); a = r; b = achse.Hier(e); }
                    var neu = new Strang(a, b, drin);
                    neu.Punkte.Add(b);
                    if (drin && !w.Kurve && !w.Fest)
                    {
                        (neu.Strasse, neu.Vorn) = (w.Nr, !ende);
                        var zurueck = Achse.Von(e, innen);
                        for (int weit = 10_000; weit <= 70_000 && weit < Linie.Abstand(e.X, e.Y, innen.X, innen.Y) - 30_000; weit += 10_000)
                        {
                            var q = zurueck.Ab(e, weit, 0);
                            if (Hineinpunkt(t, achse, q, zurueck.Umgekehrt) != q || !Entbehrlich(w, q, e, strassen)) break;
                            neu.Rueckzug.Add(achse.Hier(q));
                        }
                    }
                    straenge.Add(neu);
                }
                // Führt sie gerade durch das Terminal, dann auch dort, wo ein Fahrweg in einer Flucht auf sie zuläuft
                if (w.Kurve) continue;
                var (von, bis) = (achse.Hier(w.Punkt(0)), achse.Hier(w.Punkt(1)));
                var durch = new Strang(von, bis, true);
                for (int i = 0; i < eigene; i++)
                {
                    var s = straenge[i];
                    var r = Achse.Von(s.A, s.B);
                    if (Geometrie.Schnitt(r.Ab(s.A, -400_000, 0), r.Ab(s.B, 400_000, 0), von, bis) is not { } p) continue;
                    if (Math.Abs(r.Gleich(Achse.Von(von, bis))) > 766_044 || TerminalAn(achse.Welt(p.X, p.Y)) != t) continue;
                    if (Linie.Abstand(p.X, p.Y, von.X, von.Y) < 30_000 || Linie.Abstand(p.X, p.Y, bis.X, bis.Y) < 30_000) continue;
                    foreach (var k in s.Knoten) if (Linie.Abstand(k.X, k.Y, p.X, p.Y) < 300) { p = k; durch.Knoten.Add(k); break; }
                    durch.Punkte.Add(p);
                }
                if (durch.Punkte.Count > 0) straenge.Add(durch);
            }
        }

        /// <summary>Ist dieses Ende einer Straße weiter von jeder Kaikante weg als das andere?</summary>
        private bool AmLand((int X, int Y) ende, (int X, int Y) anderes)
        {
            int Weit((int X, int Y) p)
            {
                int nah = int.MaxValue;
                foreach (var k in _kais) nah = Math.Min(nah, new Linie([k.Von, k.Bis]).Fuss(p.X, p.Y).Abstand);
                return nah;
            }
            return Weit(ende) > Weit(anderes);
        }

        /// <summary>Die nächste Stelle hinter dem Ende einer Straße, an der auf der Fläche Platz zum Abbiegen ist. Null, wenn sie nicht zu diesem Terminal führt.</summary>
        private (int X, int Y)? Hineinpunkt(int t, Achse achse, (int X, int Y) e, Achse voraus)
        {
            bool Gut((int X, int Y) p)
            {
                foreach (var (dx, dy) in new[] { (-5_000, -5_000), (5_000, -5_000), (5_000, 5_000), (-5_000, 5_000) }) if (TerminalAn(achse.Ab(p, dx, dy)) != t) return false;
                return true;
            }
            if (Gut(e)) return e;
            foreach (var r in new[] { voraus, achse, achse.Links, achse.Umgekehrt, achse.Links.Umgekehrt })
                for (int weit = 1_000; weit <= 24_000; weit += 1_000)
                    if (r.Ab(e, weit, 0) is var p && Gut(p)) return voraus.Gleich(r) < -200_000 ? null : p;
            return null;
        }

        /// <summary>Schließt einen Strang an die schon verbundenen an, zuerst am nächsten Punkt, dann möglichst auch am anderen Ende. So entstehen Runden statt Sackgassen.</summary>
        private static void Verbinde(Wegsuche suche, Strang s, List<Strang> straenge)
        {
            if (!s.Drin)
            {
                if (!Haengt(s, straenge) && !suche.Finde(s, s.Punkte, int.MaxValue, straenge) && !suche.Gerade(s, straenge)) return;
                s.Drin = true;
            }
            if (s.Fest) return;
            foreach (var ende in new[] { s.A, s.B })
                if (s.Punkte.Contains(ende) && !s.Knoten.Contains(ende)) suche.Finde(s, [ende], 300_000, straenge);
        }

        private readonly List<(int X, int Y)> _schleifen = [];

        private static (int X, int Y)[] Schleifenplatz(int x, int y)
        {
            const int r = Schleifenradius, d = r * 414 / 1000;
            return [(x + r, y - d), (x + r, y + d), (x + d, y + r), (x - d, y + r), (x - r, y + d), (x - r, y - d), (x - d, y - r), (x + d, y - r)];
        }

        /// <summary>Endet ein Fahrweg blind, wird dort gewendet. Fehlt am Ende selbst der Platz, darf er dafür noch ein Stück weiterlaufen.</summary>
        private (int X, int Y)? Wendeplatz(int t, Achse achse, Strang s, (int X, int Y) ende, (int X, int Y) anfang, List<Strang> straenge)
        {
            if (s.Knoten.Contains(ende)) return null;
            var r = Achse.Von(anfang, ende);
            for (int weit = 0; weit <= 14_000; weit += 1_000)
            {
                var p = r.Ab(ende, weit, 0);
                var welt = achse.Welt(p.X, p.Y);
                var feld = new Koerper(0, Werkart.Strasse, Schleifenplatz(p.X, p.Y));
                bool frei = Platz(t, Schleifenplatz(welt.X, welt.Y)) && (weit == 0 || Platz(t, Streifen(achse, ende, p, Strassenhalb)));
                foreach (var o in straenge) frei = frei && (o == s || !feld.Stoesst(new Koerper(0, Werkart.Strasse, Streifen(Achse.Osten, o.A, o.B, Strassenhalb))));
                if (!frei) continue;
                _schleifen.Add(welt);
                return p;
            }
            return null;
        }

        /// <summary>Teilt er schon eine Kreuzung mit einem verbundenen Strang?</summary>
        private static bool Haengt(Strang s, List<Strang> straenge)
        {
            foreach (var t in straenge) if (t.Drin && t != s) foreach (var k in s.Knoten) if (t.Knoten.Contains(k)) return true;
            return false;
        }

        /// <summary>Zwei Linien, die in einer Flucht aneinanderstoßen, sind eine, solange dort nichts abzweigt.</summary>
        private static void Fasse(List<((int X, int Y) A, (int X, int Y) B)> linien, List<Strang> straenge)
        {
            bool Frei((int X, int Y) p, int i, int k)
            {
                for (int n = 0; n < linien.Count; n++) if (n != i && n != k && new Linie([linien[n].A, linien[n].B]).Fuss(p.X, p.Y).Abstand < 600) return false;
                foreach (var s in straenge) if (s.Fest && new Linie([s.A, s.B]).Fuss(p.X, p.Y).Abstand < 600) return false;
                return true;
            }
            for (bool nochmal = true; nochmal;)
            {
                nochmal = false;
                for (int i = 0; i < linien.Count && !nochmal; i++)
                    for (int k = 0; k < i && !nochmal; k++)
                    {
                        var (a, b) = (linien[i], linien[k]);
                        if (Linie.Abstand(a.A.X, a.A.Y, b.A.X, b.A.Y) < 100) a = (a.B, a.A);
                        else if (Linie.Abstand(a.A.X, a.A.Y, b.B.X, b.B.Y) < 100) (a, b) = ((a.B, a.A), (b.B, b.A));
                        else if (Linie.Abstand(a.B.X, a.B.Y, b.B.X, b.B.Y) < 100) b = (b.B, b.A);
                        else if (Linie.Abstand(a.B.X, a.B.Y, b.A.X, b.A.Y) >= 100) continue;
                        if (!Achse.Von(a.A, a.B).Parallel(Achse.Von(b.A, b.B)) || Achse.Von(a.A, a.B).Gleich(Achse.Von(b.A, b.B)) < 0 || !Frei(a.B, i, k)) continue;
                        linien[k] = (a.A, b.B);
                        linien.RemoveAt(i);
                        nochmal = true;
                    }
            }
        }

        /// <summary>
        /// Sucht freie Bahnen zwischen den Flächen, immer längs oder quer. Das Raster besteht nur aus Linien, die dafür infrage kommen: neben jeder Fläche, am Rand des Terminals und in der Flucht vorhandener Wege.
        /// </summary>
        private sealed class Wegsuche
        {
            private const int Ecke = 35_000, Nahdran = 60_000, Versatz = 120_000, Mittendrin = 150_000, Kurzstueck = 27_000; // was eine Kurve, eine enge Folge von Kreuzungen und ein kurzer Versatz kosten, in mm Umweg
            private readonly Planer _planer;
            private readonly int _t;
            private readonly Achse _achse;
            private readonly List<int> _x = [], _y = [];
            private readonly sbyte[] _frei; // je Kante im Raster: 0 noch nicht geprüft, 1 frei, -1 nicht

            internal Wegsuche(Planer planer, int t, Achse achse, List<Strang> straenge)
            {
                (_planer, _t, _achse) = (planer, t, achse);
                void Dazu(List<int> liste, int wert, int abstand)
                {
                    foreach (int w in liste) if (Math.Abs(w - wert) < abstand) return;
                    liste.Add(wert);
                }
                foreach (var s in straenge) foreach (var (x, y) in s.Punkte) { Dazu(_x, x, 1); Dazu(_y, y, 1); }
                foreach (var s in straenge) foreach (var (x, y) in s.Rueckzug) { Dazu(_x, x, 1); Dazu(_y, y, 1); }
                const int neben = Wegluft + 2_000, luft = 3_000;
                foreach (var k in planer._imWeg)
                {
                    if (k.Art is Werkart.Licht or Werkart.Strasse) continue;
                    var r = Um(k.Ecken);
                    if (k.Art != Werkart.Kaimauer) { Dazu(_x, r.X0 - neben, luft); Dazu(_x, r.X1 + neben, luft); Dazu(_y, r.Y0 - neben, luft); }
                    Dazu(_y, r.Y1 + neben, luft);
                }
                foreach (var p in planer._terminals[t].Rand)
                {
                    var (x, y) = achse.Hier(p);
                    foreach (int d in new[] { -neben, neben }) { Dazu(_x, x + d, luft); Dazu(_y, y + d, luft); }
                }
                var rand = Um(planer._terminals[t].Rand);
                _x.RemoveAll(x => x <= rand.X0 || x >= rand.X1);
                _y.RemoveAll(y => y <= rand.Y0 || y >= rand.Y1);
                _x.Sort();
                _y.Sort();
                _frei = new sbyte[_x.Count * _y.Count * 2];
            }

            private (int X0, int Y0, int X1, int Y1) Um((int X, int Y)[] ecken)
            {
                var r = (X0: int.MaxValue, Y0: int.MaxValue, X1: int.MinValue, Y1: int.MinValue);
                foreach (var p in ecken)
                {
                    var (x, y) = _achse.Hier(p);
                    r = (Math.Min(r.X0, x), Math.Min(r.Y0, y), Math.Max(r.X1, x), Math.Max(r.Y1, y));
                }
                return r;
            }

            private (int X, int Y) Ort(int k) => (_x[k % _x.Count], _y[k / _x.Count]);

            private int Nr((int X, int Y) p)
            {
                int x = _x.BinarySearch(p.X), y = _y.BinarySearch(p.Y);
                return x < 0 || y < 0 ? -1 : y * _x.Count + x;
            }

            /// <summary>Der günstigste Weg von einem dieser Punkte zu irgendeinem verbundenen Strang. Was entsteht, kommt als neuer Strang dazu.</summary>
            internal bool Finde(Strang s, List<(int X, int Y)> von, int hoechstens, List<Strang> straenge)
            {
                int n = _x.Count, alle = n * _y.Count;
                var kosten = new int[alle * 5]; // je Ort und Richtung, aus der man kommt. 4 heißt: hier geht es los
                var her = new int[alle * 5];
                Array.Fill(kosten, int.MaxValue);
                var offen = new PriorityQueue<int, long>();
                foreach (var p in von)
                {
                    if (Nr(p) is not (>= 0 and var k)) continue;
                    kosten[k * 5 + 4] = 0;
                    her[k * 5 + 4] = -1;
                    offen.Enqueue(k * 5 + 4, k * 5 + 4);
                }
                for (int i = 0; i < s.Rueckzug.Count; i++)
                {
                    if (Nr(s.Rueckzug[i]) is not (>= 0 and var k)) continue;
                    kosten[k * 5 + 4] = (i + 1) * 10_000; // lieber dort, wo die Straße des Spielers endet
                    her[k * 5 + 4] = -1;
                    offen.Enqueue(k * 5 + 4, ((long)kosten[k * 5 + 4] << 24) + k * 5 + 4);
                }
                while (offen.TryDequeue(out int z, out long rang))
                {
                    if (rang >> 24 != kosten[z]) continue;
                    var (k, richtung) = (z / 5, z % 5);
                    var p = Ort(k);
                    if (richtung == 5) continue;
                    if (richtung != 4)
                    {
                        bool belegt = false, ziel = false;
                        foreach (var t in straenge)
                        {
                            if (!t.Auf(p)) continue;
                            belegt = true;
                            ziel |= t.Drin && t != s && t.Offen(p);
                        }
                        if (ziel) { Baue(s, z, her, straenge); return true; }
                        if (belegt) continue; // quer über einen Fahrweg, an den hier nichts anschließen darf
                    }
                    for (int r = 0; r < 4; r++)
                    {
                        if (richtung != 4 && r == (richtung ^ 1)) continue;
                        // Ein Punkt dicht neben einem Weg taugt nicht zum Abbiegen, geradeaus darf es an ihm vorbeigehen
                        int dort = -1, x = k % n, y = k / n;
                        var start = r == richtung ? Ort(Laufanfang(z, her)) : p; // geradeaus zählt das ganze Stück
                        for (int vor = k; ; vor = y * n + x)
                        {
                            x += r == 0 ? 1 : r == 1 ? -1 : 0;
                            y += r == 2 ? 1 : r == 3 ? -1 : 0;
                            if (x < 0 || y < 0 || x >= n || y >= _y.Count || !Frei(vor, y * n + x, r)) break;
                            if (!Vorbei(start, Ort(y * n + x), straenge)) continue;
                            dort = y * n + x;
                            break;
                        }
                        if (dort < 0) continue;
                        var q = Ort(dort);
                        bool gebogen = richtung != 4 && richtung != r;
                        if (gebogen && Kehrt(z, r, her)) continue;
                        long c = (long)kosten[z] + Math.Abs(q.X - p.X) + Math.Abs(q.Y - p.Y) + (gebogen ? Ecke : 0) + Nebenher(p, q, straenge);
                        if (gebogen && Lauf(z, her).Laenge < Kurzstueck) c += Versatz;
                        foreach (var t in straenge)
                        {
                            if (!t.Drin || t == s || !t.Offen(q)) continue;
                            if (!t.Punkte.Contains(q)) c += t.Kai ? Mittendrin : 0; // dort teilt er den Fahrweg der Krane, und ein Standplatz fällt weg
                            var lauf = gebogen ? (0, true) : Lauf(z, her);
                            if (lauf.Item2 && lauf.Item1 + Linie.Abstand(p.X, p.Y, q.X, q.Y) < Kurzstueck) c += Versatz;
                            if (!t.Knoten.Contains(q)) foreach (var j in t.Knoten) if (Linie.Abstand(j.X, j.Y, q.X, q.Y) < 2 * Netz.Kreuzungsradius + Netz.KuerzesteStrecke) { c += Nahdran; break; }
                            break;
                        }
                        if (c >= kosten[dort * 5 + r] || c > hoechstens) continue;
                        kosten[dort * 5 + r] = (int)c;
                        her[dort * 5 + r] = z;
                        offen.Enqueue(dort * 5 + r, (c << 24) + dort * 5 + r);
                    }
                }
                return false;
            }

            private static int Laufanfang(int z, int[] her)
            {
                for (int richtung = z % 5; z % 5 == richtung && richtung != 4;) z = her[z];
                return z / 5;
            }

            /// <summary>Geht es weder längs noch quer, dann vielleicht auf geradem Weg schräg hinüber zu einem Ende oder einer Kreuzung.</summary>
            internal bool Gerade(Strang s, List<Strang> straenge)
            {
                const int Weit = 80_000;
                int beste = int.MaxValue;
                (int X, int Y) von = default, nach = default;
                void Versuche((int X, int Y) p, int dazu)
                {
                    foreach (var t in straenge)
                    {
                        if (!t.Drin || t == s) continue;
                        foreach (var q in t.Punkte)
                        {
                            int l = Linie.Abstand(p.X, p.Y, q.X, q.Y);
                            if (l is < 1_000 or > Weit || l + dazu >= beste || !Zufahrt(p, q) || !Vorbei(p, q, straenge)) continue;
                            (beste, von, nach) = (l + dazu, p, q);
                        }
                    }
                }
                foreach (var p in s.Punkte) Versuche(p, 0);
                for (int i = 0; i < s.Rueckzug.Count; i++) Versuche(s.Rueckzug[i], (i + 1) * 10_000);
                if (beste == int.MaxValue) return false;
                foreach (var ende in new[] { von, nach }) foreach (var t in straenge) if (t.Auf(ende) && !t.Knoten.Contains(ende)) t.Knoten.Add(ende);
                var neu = new Strang(von, nach, false) { Drin = true };
                neu.Punkte.AddRange([von, nach]);
                neu.Knoten.AddRange([von, nach]);
                straenge.Add(neu);
                return true;
            }

            /// <summary>Wie weit es bis hierher schon geradeaus geht, und ob davor eine Kurve kam.</summary>
            private (int Laenge, bool Kurve) Lauf(int z, int[] her)
            {
                int richtung = z % 5, weit = 0;
                for (; z % 5 == richtung && richtung != 4; z = her[z])
                {
                    var (a, b) = (Ort(z / 5), Ort(her[z] / 5));
                    weit += Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
                }
                return (weit, z % 5 != 4);
            }

            /// <summary>Liefe der Weg gleich nach dieser Kurve dicht neben sich selbst zurück? So eng kann niemand wenden.</summary>
            private bool Kehrt(int z, int r, int[] her)
            {
                if (Lauf(z, her).Laenge >= 2 * Netz.Kreuzungsradius) return false;
                int davor = z;
                for (int richtung = z % 5; davor % 5 == richtung;) davor = her[davor];
                return davor % 5 == (r ^ 1);
            }

            /// <summary>Zuschlag, wenn dieses Stück dicht neben einem vorhandenen Weg herläuft. Den kann man dann auch gleich benutzen.</summary>
            private static long Nebenher((int X, int Y) p, (int X, int Y) q, List<Strang> straenge)
            {
                long zuschlag = 0;
                bool laengs = p.Y == q.Y;
                var (von, bis, hier) = laengs ? (Math.Min(p.X, q.X), Math.Max(p.X, q.X), p.Y) : (Math.Min(p.Y, q.Y), Math.Max(p.Y, q.Y), p.X);
                foreach (var t in straenge)
                {
                    if (laengs ? Math.Abs(t.A.Y - t.B.Y) > 2_000 : Math.Abs(t.A.X - t.B.X) > 2_000) continue;
                    var (a, b, dort) = laengs ? (Math.Min(t.A.X, t.B.X), Math.Max(t.A.X, t.B.X), t.A.Y) : (Math.Min(t.A.Y, t.B.Y), Math.Max(t.A.Y, t.B.Y), t.A.X);
                    if (dort != hier && Math.Abs((long)dort - hier) < 26_000) zuschlag += 3L * Math.Max(0, Math.Min(b, bis) - Math.Max(a, von));
                }
                return zuschlag;
            }

            private bool Frei(int k, int dort, int r)
            {
                int i = Math.Min(k, dort) * 2 + (r < 2 ? 0 : 1);
                if (_frei[i] == 0) _frei[i] = _planer.Platz(_t, Streifen(_achse, Ort(Math.Min(k, dort)), Ort(Math.Max(k, dort)), Wegluft)) || Zufahrt(Ort(k), Ort(dort)) ? (sbyte)1 : (sbyte)-1;
                return _frei[i] > 0;
            }

            /// <summary>An seinem Anschluss darf ein Weg die Straße berühren, an der er endet, und dort auch dem Rand nahe kommen.</summary>
            private bool Zufahrt((int X, int Y) p, (int X, int Y) q)
            {
                var ecken = Streifen(_achse, p, q, Strassenhalb);
                foreach (var e in Streifen(_achse, p, q, 1_500)) if (_planer.TerminalAn(e) != _t) return false;
                var feld = new Koerper(0, Werkart.Strasse, ecken);
                foreach (var k in _planer._imWeg) if (k.Art != Werkart.Strasse && k.Stoesst(feld)) return false;
                return true;
            }

            /// <summary>Kommt dieses Stück keinem vorhandenen Weg zu nah? An einem gemeinsamen Punkt muss es quer oder geradeaus weitergehen.</summary>
            private bool Vorbei((int X, int Y) p, (int X, int Y) q, List<Strang> straenge)
            {
                var r = Achse.Von(p, q);
                Koerper? feld = null;
                foreach (var t in straenge)
                {
                    if (t.Fern(p, q, 2 * Strassenhalb + 100)) continue;
                    bool amAnfang = t.Auf(p), amEnde = t.Auf(q);
                    if (!amAnfang && !amEnde)
                    {
                        feld ??= new Koerper(0, Werkart.Strasse, Streifen(Achse.Osten, p, q, Strassenhalb));
                        if (feld.Stoesst(new Koerper(0, Werkart.Strasse, Streifen(Achse.Osten, t.A, t.B, Strassenhalb)))) return false;
                        continue;
                    }
                    if (amAnfang && amEnde) return false;
                    var (hier, hin) = amAnfang ? (p, r) : (q, r.Umgekehrt);
                    foreach (var ende in new[] { t.A, t.B })
                        if (Linie.Abstand(hier.X, hier.Y, ende.X, ende.Y) > 200 && Achse.Von(hier, ende).Gleich(hin) > 700_000) return false;
                }
                return true;
            }

            private void Baue(Strang s, int z, int[] her, List<Strang> straenge)
            {
                var orte = new List<(int X, int Y)>();
                for (; z >= 0; z = her[z]) orte.Add(Ort(z / 5));
                foreach (var ende in new[] { orte[0], orte[^1] }) foreach (var t in straenge) if (t.Auf(ende) && !t.Knoten.Contains(ende)) t.Knoten.Add(ende);
                for (int i = 0; i + 1 < orte.Count;)
                {
                    int k = i + 1;
                    while (k + 1 < orte.Count && (orte[k + 1].X == orte[i].X && orte[k].X == orte[i].X || orte[k + 1].Y == orte[i].Y && orte[k].Y == orte[i].Y)) k++;
                    var neu = new Strang(orte[i], orte[k], false) { Drin = true, Verbindung = true };
                    for (int m = i; m <= k; m++) neu.Punkte.Add(orte[m]);
                    neu.Knoten.AddRange([orte[i], orte[k]]);
                    straenge.Add(neu);
                    i = k;
                }
            }
        }
    }
}
