using System;
using System.Collections.Generic;
using System.Linq;

namespace Portsim.Labor.Bauen;

public static partial class Regeln
{
    /// <summary>Eine Stelle der neuen Straße, an der ein Knoten liegt: ein vorhandener, einer mitten auf einem Stück oder ein neuer.</summary>
    private readonly record struct Halt(int T, int Knoten, int Stueck, int TStueck, P Ort);

    public const int Knotenfang = 1_500, Knotennah = 3_000;
    /// <summary>So weit darf eine gerade Straße neben der Mitte einer Lagergasse liegen und läuft trotzdem durch sie hindurch.</summary>
    public const int Gassenfang = 1_500;

    private static Zustand? StrasseBauen(Lauf l, Strassentyp typ, Bogen form)
    {
        var z = l.Z;
        if (!Enum.IsDefined(typ)) return l.Nein("Diese Straßenart gibt es nicht.");
        // Ein Ende dicht an einer Einfahrt rastet auf ihre Mitte
        Tor? torVon = AmTor(z, form.Von), torNach = AmTor(z, form.Nach);
        if (torVon is { } tv) form = form with { Von = tv.Ort };
        if (torNach is { } tn) form = form with { Nach = tn.Ort };
        if (form.Gerade) form = Bogen.Strecke(form.Von, form.Nach);
        if (form.Von.Bis(form.Nach) < 2_000) return l.Nein("Die Straße ist kürzer als 2 m. Zieh sie etwas weiter.", form.Nach);
        int halb = Stueck.Breite(typ) / 2;
        var pts = Abtasten(form, 1_000, 3000);
        if (!FormGeht(l, form, typ, pts)) return null;
        int n = pts.Length - 1;

        Halt anfang = Andocken(z, form.Von, 0), ende = Andocken(z, form.Nach, Bogen.Ganz);
        var halte = new List<Halt>();
        var rahmenNeu = Rahmen.Um(pts);
        bool Nahe(Halt h, Stueck s, P ort) =>
            ((h.Knoten != 0 && (s.Von == h.Knoten || s.Nach == h.Knoten)) || h.Stueck == s.Id) && ort.Bis(h.Ort) < s.Halbe + halb + 1_000;

        foreach (var s in z.Stuecke.Values)
        {
            var linie = Inhalt.Linie(s, z);
            var rs = Rahmen.Um(linie);
            if (!rs.Trifft(rahmenNeu)) continue;
            P vonOrt = z.Knoten[s.Von].Ort, nachOrt = z.Knoten[s.Nach].Ort;
            for (int i = 0; i < n; i++)
            {
                P a = pts[i], b = pts[i + 1];
                if (Math.Max(a.X, b.X) < rs.X0 || Math.Min(a.X, b.X) > rs.X1 || Math.Max(a.Y, b.Y) < rs.Y0 || Math.Min(a.Y, b.Y) > rs.Y1) continue;
                for (int j = 0; j + 1 < linie.Length; j++)
                {
                    if (!Zahl.Schnitt(a, b, linie[j], linie[j + 1], out P ort, out int ta, out int tc)) continue;
                    if (Nahe(anfang, s, ort) || Nahe(ende, s, ort)) continue;
                    int tNeu = (int)(((long)i * Bogen.Ganz + ta) / n);
                    int t0 = Inhalt.T(s, j), t1 = Inhalt.T(s, j + 1), tS = t0 + (int)((long)(t1 - t0) * tc / 65536);
                    if (ort.Bis(vonOrt) < Knotennah) halte.Add(new Halt(tNeu, s.Von, 0, 0, vonOrt));
                    else if (ort.Bis(nachOrt) < Knotennah) halte.Add(new Halt(tNeu, s.Nach, 0, 0, nachOrt));
                    else halte.Add(new Halt(tNeu, 0, s.Id, tS, s.Form.Bei(tS)));
                }
            }
        }
        // Knoten, durch die die neue Straße hindurchführt
        foreach (var k in z.Knoten.Values)
        {
            if (!rahmenNeu.Weiter(Knotenfang).Enthaelt(k.Ort) || k.Id == anfang.Knoten || k.Id == ende.Knoten) continue;
            int bester = int.MaxValue, tNeu = 0;
            for (int i = 0; i < n; i++)
            {
                P q = Zahl.AufStrecke(pts[i], pts[i + 1], k.Ort, out int anteil);
                int d = q.Bis(k.Ort);
                if (d < bester) { bester = d; tNeu = (int)(((long)i * Bogen.Ganz + anteil) / n); }
            }
            if (bester < Knotenfang) halte.Add(new Halt(tNeu, k.Id, 0, 0, k.Ort));
        }

        // Führt die gerade Linie durch die Gasse eines Containerlagers, von einem Ende zum anderen, dann ist die Gasse die Straße:
        // Gebaut wird nur davor und dahinter, und beide Teile schließen an die Einfahrten der Gasse an (docs/BAUEN.md, Abschnitt 10)
        var durchfahrten = new List<(P A, P B, int Werk)>();
        if (form.Gerade)
            foreach (var r in z.Rechtecke.Values)
            {
                if (r.Art != Rechteckart.Containerlager || !Rahmen.Um(r.Ecken).Trifft(rahmenNeu)) continue;
                var tore = Inhalt.Tore(r);
                for (int i = 0; i + 1 < tore.Count; i += 2)
                {
                    P qa = Zahl.AufStrecke(form.Von, form.Nach, tore[i].Ort, out int ta), qb = Zahl.AufStrecke(form.Von, form.Nach, tore[i + 1].Ort, out int tb);
                    if (qa.Bis(tore[i].Ort) > Gassenfang || qb.Bis(tore[i + 1].Ort) > Gassenfang) continue;
                    durchfahrten.Add((tore[i].Ort, tore[i + 1].Ort, r.Id));
                    foreach (var (tor, t) in new[] { (tore[i], ta), (tore[i + 1], tb) })
                    {
                        int da = 0;
                        foreach (var k in z.Knoten.Values) if (k.Ort.Bis(tor.Ort) <= Inhalt.Torfang) { da = k.Id; break; }
                        if (da == 0 || (da != anfang.Knoten && da != ende.Knoten)) halte.Add(new Halt(t, da, 0, 0, tor.Ort));
                    }
                }
            }
        bool InGasse(P a, P b)
        {
            foreach (var d in durchfahrten)
                if ((a.Bis(d.A) < 1_000 && b.Bis(d.B) < 1_000) || (a.Bis(d.B) < 1_000 && b.Bis(d.A) < 1_000)) return true;
            return false;
        }

        // Der Reihe nach, doppelte Stellen nur einmal
        var folge = new List<Halt> { anfang };
        foreach (var h in halte.OrderBy(h => h.T).ThenBy(h => h.Knoten == 0 ? 1 : 0).ThenBy(h => h.Stueck).ThenBy(h => h.Knoten))
        {
            if (h.Ort.Bis(anfang.Ort) < 1_000 || h.Ort.Bis(ende.Ort) < 1_000) continue;
            if (h.Knoten != 0 && (h.Knoten == anfang.Knoten || h.Knoten == ende.Knoten)) continue;
            var vor = folge[^1];
            if (h.Knoten != 0 && folge.Any(f => f.Knoten == h.Knoten)) continue;
            if (folge.Count > 1 && h.Ort.Bis(vor.Ort) < 1_000)
            {
                if (h.Knoten != 0 && vor.Knoten == 0) folge[^1] = h;
                continue;
            }
            if (h.Stueck != 0 && folge.Any(f => f.Stueck == h.Stueck && Math.Abs(f.TStueck - h.TStueck) < 8)) continue;
            folge.Add(h);
        }
        folge.Add(ende);

        // Bestehende Stücke teilen. Beide Hälften behalten ihre Linie, deshalb verläuft danach nichts anders.
        var z2 = z;
        var knoten = new int[folge.Count];
        for (int i = 0; i < folge.Count; i++) knoten[i] = folge[i].Knoten;
        foreach (var gruppe in Enumerable.Range(0, folge.Count).Where(i => folge[i].Stueck != 0).GroupBy(i => folge[i].Stueck).OrderBy(g => g.Key))
        {
            var s = z.Stuecke[gruppe.Key];
            var rest = s;
            foreach (int i in gruppe.OrderBy(i => folge[i].TStueck))
            {
                int t = folge[i].TStueck;
                if (t <= rest.T0) { knoten[i] = rest.Von; continue; }
                if (t >= rest.T1) { knoten[i] = rest.Nach; continue; }
                var k = new Knoten(z2.NaechsteId, s.Form.Bei(t));
                z2 = z2.Mit(k);
                knoten[i] = k.Id;
                z2 = z2.Mit(rest with { Nach = k.Id, T1 = t });
                rest = new Stueck(z2.NaechsteId, k.Id, s.Nach, s.Typ, s.Kurve, s.Form, t, s.T1);
                z2 = z2.Mit(rest);
            }
        }
        for (int i = 0; i < folge.Count; i++)
        {
            if (knoten[i] != 0) continue;
            var k = new Knoten(z2.NaechsteId, folge[i].Ort);
            z2 = z2.Mit(k);
            knoten[i] = k.Id;
        }

        // Die neue Straße: je ein Stück von Knoten zu Knoten
        int kurve = z2.NaechsteKurve;
        z2 = z2.MitKurve();
        var neue = new List<int>();
        bool durch = false;
        long inGasse = 0;
        for (int i = 0; i + 1 < folge.Count; i++)
        {
            int ka = knoten[i], kb = knoten[i + 1], ta = folge[i].T, tb = folge[i + 1].T;
            if (ka == kb || tb - ta < 16) continue;
            P pa = z2.Knoten[ka].Ort, pb = z2.Knoten[kb].Ort;
            if (pa.Bis(pb) < 300) continue;
            if (InGasse(pa, pb)) { durch = true; inGasse += pa.Bis(pb); continue; }
            Stueck st;
            if (pa.Bis(form.Bei(ta)) <= 50 && pb.Bis(form.Bei(tb)) <= 50) st = new Stueck(z2.NaechsteId, ka, kb, typ, kurve, form, ta, tb);
            else
            {
                // Der Knoten liegt neben der gezogenen Linie: Dieses Stück bekommt eine eigene, die genau hinführt
                var sub = form.Ausschnitt(ta, tb);
                var eigen = form.Gerade ? Bogen.Strecke(pa, pb) : new Bogen(pa, sub.Mitte + ((pa - sub.Von) + (pb - sub.Nach)).Bruch(1, 2), pb, false);
                st = new Stueck(z2.NaechsteId, ka, kb, typ, z2.NaechsteKurve, eigen, 0, Bogen.Ganz);
            }
            z2 = z2.Mit(st);
            neue.Add(st.Id);
        }
        if (neue.Count == 0) return l.Nein(durch ? "Die Gasse ist schon die Straße. Zieh die neue Straße bis vor das Lager oder dahinter weiter." : "Hier liegt schon eine Straße. Zieh die neue woanders hin.", form.Nach);

        foreach (int id in neue)
            if (!Standfest(l, z2, z2.Stuecke[id], true)) return null;
        // An einer Einfahrt muss die Straße einigermaßen gerade ankommen, sonst passt kein Übergang dazwischen
        foreach (int id in neue)
        {
            var s = z2.Stuecke[id];
            foreach (int k in new[] { s.Von, s.Nach })
            {
                if (z2.AnKnoten(k).Count != 1 || Inhalt.TorBei(z2, z2.Knoten[k].Ort) is not { } tor) continue;
                if (Inhalt.Weg(s, k).Mal(tor.Hinaus) * 2 < 100_000L * Rechteck.Eins)
                    return l.Nein($"Die Straße kommt zu flach an die Einfahrt von {z2.Name(tor.Werk)}. Führ sie gerader darauf zu, höchstens 60° schräg.", tor.Ort, tor.Werk);
                l.Anschluesse.Add(tor.Ort);
            }
        }
        if (!Koerperfrei(l, z2, neue) || !Ueberlagert(l, z2, neue)) return null;

        for (int i = 0; i < folge.Count; i++)
            if (folge[i].Knoten != 0 || folge[i].Stueck != 0) l.Anschluesse.Add(z2.Knoten[knoten[i]].Ort);
        long laenge = neue.Sum(id => (long)Inhalt.Laenge(z2.Stuecke[id], z2));
        // Jede Stelle zählt einmal, auch wenn sie Knoten und Einfahrt zugleich ist
        for (int i = l.Anschluesse.Count - 1; i > 0; i--)
            if (l.Anschluesse.Take(i).Any(o => o.Bis(l.Anschluesse[i]) <= Inhalt.Torfang)) l.Anschluesse.RemoveAt(i);
        // Die Länge ist die der ganzen gezogenen Straße, wie sie in der Vorschau stand. Was davon die Gasse des Lagers ist, steht dabei
        l.Hinweis = $"{Inhalt.Meter(laenge + inGasse)} m" + (durch ? $", davon {Inhalt.Meter(inGasse)} m durch die Gasse" : "") + (l.Anschluesse.Count == 1 ? ", 1 Anschluss" : l.Anschluesse.Count > 1 ? $", {l.Anschluesse.Count} Anschlüsse" : "");
        var fehlt = neue.SelectMany(id => Maengel(l.Karte, z2, id)).Distinct().ToList();
        if (fehlt.Count > 0) l.Hinweis += "\nWird gebaut, aber: " + string.Join(" ", fehlt);
        return z2;
    }

    /// <summary>Die Einfahrt, an der ein Straßenende einrastet: Es liegt innerhalb ihrer halben Breite, und dort ist noch kein Knoten.</summary>
    private static Tor? AmTor(Zustand z, P p)
    {
        if (Inhalt.TorBei(z, p, 8_000) is not { } tor || tor.Ort.Bis(p) > tor.Breite / 2 + 1_000) return null;
        foreach (var k in z.Knoten.Values)
            if (k.Ort.Bis(p) < Knotenfang && k.Ort.Bis(tor.Ort) > Inhalt.Torfang) return null;
        return tor;
    }

    private static P[] Abtasten(Bogen form, int schritt, int hoechstens)
    {
        int n = Math.Clamp(form.Laenge / schritt, 8, hoechstens);
        var pts = new P[n + 1];
        for (int i = 0; i <= n; i++) pts[i] = form.Bei((int)((long)i * Bogen.Ganz / n));
        return pts;
    }

    /// <summary>Liegt die Linie auf der Karte, und ist keine Kurve enger als der kleinste Halbmesser der Straßenart?</summary>
    private static bool FormGeht(Lauf l, Bogen form, Strassentyp typ, P[] pts)
    {
        foreach (P p in pts)
            if (!l.Karte.Innen(p)) { l.Nein("Hier endet die Karte. Setz den Punkt weiter innen.", p); return false; }
        if (form.Gerade) return true;
        int weit = Math.Max(1, (pts.Length - 1) / 40);
        for (int i = weit; i + weit < pts.Length; i++)
        {
            P a = pts[i - weit], b = pts[i], c = pts[i + weit];
            long kreuz = Math.Abs((b - a).Kreuz(c - b));
            if (kreuz == 0) continue;
            // Radius des Kreises durch drei Punkte
            Int128 radius = (Int128)a.Bis(b) * b.Bis(c) * a.Bis(c) / (2 * kreuz);
            if (radius < Stueck.Radius(typ))
            {
                l.Nein($"Die Kurve ist hier enger als {Stueck.Radius(typ) / 1000} m, hat nur {Inhalt.Meter((long)radius)} m Halbmesser. Zieh den Bogen weiter.", b);
                return false;
            }
        }
        return true;
    }

    /// <summary>Die erste Stelle, an der die Linie enger ist als dieser Halbmesser, oder null.</summary>
    private static P? Engstelle(P[] pts, int radius)
    {
        int weit = Math.Max(1, (pts.Length - 1) / 40);
        for (int i = weit; i + weit < pts.Length; i++)
        {
            P a = pts[i - weit], b = pts[i], c = pts[i + weit];
            long kreuz = Math.Abs((b - a).Kreuz(c - b));
            if (kreuz == 0) continue;
            if ((Int128)a.Bis(b) * b.Bis(c) * a.Bis(c) / (2 * kreuz) < radius) return b;
        }
        return null;
    }

    /// <summary>Wo ein Ende der neuen Straße anschließt: an einem Knoten, mitten auf einem Stück oder nirgends.</summary>
    private static Halt Andocken(Zustand z, P p, int t)
    {
        Knoten? naechster = null;
        int bester = Knotenfang;
        foreach (var k in z.Knoten.Values)
        {
            int d = k.Ort.Bis(p);
            if (d < bester) { bester = d; naechster = k; }
        }
        if (naechster != null) return new Halt(t, naechster.Id, 0, 0, naechster.Ort);
        Stueck? stueck = null;
        int tStueck = 0;
        bester = int.MaxValue;
        foreach (var s in z.Stuecke.Values)
        {
            if (!Rahmen.Um(Inhalt.Linie(s, z)).Weiter(s.Halbe + 300).Enthaelt(p)) continue;
            Inhalt.Naechster(s, z, p, out int ts, out int d);
            if (d > s.Halbe + 300 || d >= bester) continue;
            bester = d; stueck = s; tStueck = ts;
        }
        if (stueck == null) return new Halt(t, 0, 0, 0, p);
        P ort = stueck.Form.Bei(tStueck), von = z.Knoten[stueck.Von].Ort, nach = z.Knoten[stueck.Nach].Ort;
        if (ort.Bis(von) < Knotennah && ort.Bis(von) <= ort.Bis(nach)) return new Halt(t, stueck.Von, 0, 0, von);
        if (ort.Bis(nach) < Knotennah) return new Halt(t, stueck.Nach, 0, 0, nach);
        return new Halt(t, 0, stueck.Id, tStueck, ort);
    }

    /// <summary>Woran ein Straßenende an dieser Stelle anschließen würde: Knoten, Straßenstück, Einfahrt. Alles leer heißt: Es bliebe frei.</summary>
    internal static (int Knoten, int Stueck, Tor? Tor) Dockt(Zustand z, P p)
    {
        Tor? tor = AmTor(z, p);
        if (tor is { } t) p = t.Ort;
        var h = Andocken(z, p, 0);
        return (h.Knoten, h.Stueck, tor);
    }

    /// <summary>Punkte auf der Mittellinie, höchstens 2 m auseinander.</summary>
    private static IEnumerable<P> Proben(P[] linie)
    {
        yield return linie[0];
        for (int i = 0; i + 1 < linie.Length; i++)
        {
            int teile = Math.Max(1, linie[i].Bis(linie[i + 1]) / 2_000);
            for (int k = 1; k <= teile; k++) yield return linie[i] + (linie[i + 1] - linie[i]).Bruch(k, teile);
        }
    }

    /// <summary>Zwei Straßen dürfen sich kreuzen oder aneinander anschließen, aber nicht der Länge nach aufeinander liegen.</summary>
    private static bool Ueberlagert(Lauf l, Zustand z, List<int> neue)
    {
        var gemeinsam = new (P Ort, long Weit)[2];
        foreach (int id in neue)
        {
            var s = z.Stuecke[id];
            var linie = Inhalt.Linie(s, z);
            var rahmen = Rahmen.Um(linie).Weiter(20_000);
            foreach (var o in z.Stuecke.Values)
            {
                if (o.Id == s.Id || neue.Contains(o.Id)) continue;
                var linieO = Inhalt.Linie(o, z);
                var rahmenO = Rahmen.Um(linieO);
                if (!rahmen.Trifft(rahmenO)) continue;
                int grenze = s.Halbe + o.Halbe - 300;
                // An gemeinsamen Knoten überdecken sich die Fahrbahnen ein Stück weit, je spitzer, desto länger
                int zahl = 0;
                foreach (int k in s.Von == s.Nach ? new[] { s.Von } : new[] { s.Von, s.Nach })
                {
                    if (o.Von != k && o.Nach != k) continue;
                    P ds = Inhalt.Weg(s, k), dO = Inhalt.Weg(o, k), ort = z.Knoten[k].Ort;
                    long kreuz = Math.Abs(ds.Kreuz(dO));
                    long weit = grenze + 2_300;
                    if (ds.Mal(dO) > 0)
                    {
                        if (kreuz * 10_000 < 1_736L * 100_000 * 100_000)
                        {
                            l.Nein("Die Straßen liegen hier fast aufeinander. Schließ steiler an oder halte mehr Abstand.", ort, o.Id);
                            return false;
                        }
                        weit = Math.Min(300_000, (grenze + 300) * 10_000_000_000L / kreuz) + 2_000;
                    }
                    gemeinsam[zahl++] = (ort, weit);
                }
                foreach (P p in Proben(linie))
                {
                    if (!rahmenO.Weiter(grenze).Enthaelt(p)) continue;
                    bool amKnoten = false;
                    for (int i = 0; i < zahl; i++) amKnoten |= p.Bis(gemeinsam[i].Ort) < gemeinsam[i].Weit;
                    if (amKnoten) continue;
                    int abstand = int.MaxValue;
                    for (int j = 0; j + 1 < linieO.Length; j++) abstand = Math.Min(abstand, Zahl.AbstandZurStrecke(linieO[j], linieO[j + 1], p));
                    if (abstand >= grenze) continue;
                    l.Nein("Die Straße läge hier auf einer anderen, ohne anzuschließen. Halte mehr Abstand oder führe sie auf die andere Straße zu.", p, o.Id);
                    return false;
                }
            }
        }
        return true;
    }

    // ------------------------------------------------------------------ Abreißen und Ändern

    private static Zustand OhneStueck(Zustand z, Stueck s)
    {
        z = z.Ohne(s.Id);
        z = Aufraeumen(z, s.Von);
        if (s.Nach != s.Von) z = Aufraeumen(z, s.Nach);
        return z;
    }

    /// <summary>
    /// Ein Knoten ohne Straße verschwindet. Bleiben genau zwei Stücke derselben Linie und Art, werden sie wieder eins:
    /// So steht nach dem Abreißen einer Querstraße genau das da, was vorher da war.
    /// </summary>
    private static Zustand Aufraeumen(Zustand z, int knoten)
    {
        if (!z.Knoten.ContainsKey(knoten)) return z;
        var an = z.AnKnoten(knoten);
        if (an.Count == 0) return z.Ohne(knoten);
        if (an.Count != 2) return z;
        foreach (var (a, b) in new[] { (an[0], an[1]), (an[1], an[0]) })
        {
            if (a.Nach != knoten || b.Von != knoten || a.Von == knoten || b.Nach == knoten) continue;
            if (a.Kurve != b.Kurve || a.Typ != b.Typ || a.T1 != b.T0 || a.Form != b.Form) continue;
            return z.Ohne(b.Id).Ohne(knoten).Mit(a with { Nach = b.Nach, T1 = b.T1 });
        }
        return z;
    }

    private static Zustand? StrasseTyp(Lauf l, int id, Strassentyp typ)
    {
        var z = l.Z;
        if (!z.Stuecke.TryGetValue(id, out var s)) return l.Nein("Diese Straße gibt es nicht mehr.");
        if (!Enum.IsDefined(typ)) return l.Nein("Diese Straßenart gibt es nicht.");
        if (s.Typ == typ) return l.Nein($"Das ist schon eine {Stueck.Name(typ)}.", z.Knoten[s.Von].Ort);
        var neu = s with { Typ = typ };
        var z2 = z.Mit(neu);
        var pts = Abtasten(neu.Form.Ausschnitt(neu.T0, neu.T1), 1_000, 3000);
        if (!FormGeht(l, neu.Form.Ausschnitt(neu.T0, neu.T1), neu.Typ, pts)) return null;
        if (!Koerperfrei(l, z2, [id]) || !Ueberlagert(l, z2, [id])) return null;
        z2 = Aufraeumen(z2, s.Von);
        z2 = Aufraeumen(z2, s.Nach);
        l.Hinweis = Stueck.Name(typ);
        return z2;
    }

    /// <summary>Löst ein Stück von der Linie, die es mit anderen teilt: Es bekommt seinen Ausschnitt als eigene Linie.</summary>
    private static Bogen Eigen(Zustand z, Stueck s)
    {
        var sub = s.Form.Ausschnitt(s.T0, s.T1);
        P von = z.Knoten[s.Von].Ort, nach = z.Knoten[s.Nach].Ort;
        return s.Form.Gerade ? Bogen.Strecke(von, nach) : new Bogen(von, sub.Mitte + ((von - sub.Von) + (nach - sub.Nach)).Bruch(1, 2), nach, false);
    }

    private static Zustand? KnotenVerschieben(Lauf l, int id, P ort)
    {
        var z = l.Z;
        if (!z.Knoten.TryGetValue(id, out var k)) return l.Nein("Diesen Knoten gibt es nicht mehr.");
        if (k.Ort == ort) return l.Nein("Der Knoten liegt schon dort.", ort);
        P um = ort - k.Ort;
        var z2 = z.Mit(k with { Ort = ort });
        var neue = new List<int>();
        foreach (var s in z.AnKnoten(id))
        {
            var form = Eigen(z, s);
            bool von = s.Von == id, nach = s.Nach == id;
            P a = von ? ort : form.Von, b = nach ? ort : form.Nach;
            form = form.Gerade ? Bogen.Strecke(a, b) : new Bogen(a, form.Mitte + (von && nach ? um : um.Bruch(1, 2)), b, false);
            if (a.Bis(b) < 2_000 && !(von && nach)) return l.Nein("Die Straße würde kürzer als 2 m. Reiß sie stattdessen ab.", ort, s.Id);
            z2 = z2.Mit(new Stueck(s.Id, s.Von, s.Nach, s.Typ, z2.NaechsteKurve, form, 0, Bogen.Ganz));
            neue.Add(s.Id);
            if (!FormGeht(l, form, s.Typ, Abtasten(form, 1_000, 3000))) return null;
        }
        if (!l.Karte.Innen(ort)) return l.Nein("Hier endet die Karte. Setz den Punkt weiter innen.", ort);
        foreach (int n in neue)
            if (!Standfest(l, z2, z2.Stuecke[n], true)) return null;
        if (!Koerperfrei(l, z2, neue) || !Ueberlagert(l, z2, neue)) return null;
        l.Hinweis = neue.Count == 1 ? "1 Straße folgt" : $"{neue.Count} Straßen folgen";
        return z2;
    }

    private static Zustand? StueckBiegen(Lauf l, int id, P leitpunkt)
    {
        var z = l.Z;
        if (!z.Stuecke.TryGetValue(id, out var s)) return l.Nein("Diese Straße gibt es nicht mehr.");
        P von = z.Knoten[s.Von].Ort, nach = z.Knoten[s.Nach].Ort;
        var form = new Bogen(von, leitpunkt, nach, false);
        // Liegt der Leitpunkt fast auf der Verbindung, ist die Straße wieder gerade
        if (Zahl.AbstandZurStrecke(von, nach, leitpunkt) < 300) form = Bogen.Strecke(von, nach);
        var z2 = z.Mit(new Stueck(s.Id, s.Von, s.Nach, s.Typ, z.NaechsteKurve, form, 0, Bogen.Ganz));
        if (!FormGeht(l, form, s.Typ, Abtasten(form, 1_000, 3000))) return null;
        if (!Standfest(l, z2, z2.Stuecke[id], true)) return null;
        if (!Koerperfrei(l, z2, [id]) || !Ueberlagert(l, z2, [id])) return null;
        l.Hinweis = $"{Inhalt.Meter(Inhalt.Laenge(z2.Stuecke[id], z2))} m";
        return z2;
    }
}
