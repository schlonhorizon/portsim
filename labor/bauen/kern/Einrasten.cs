using System;
using System.Collections.Generic;
using System.Linq;

namespace Portsim.Labor.Bauen;

/// <summary>Die Hilfen beim Ziehen. Jede lässt sich in der Leiste einzeln schalten.</summary>
[Flags]
public enum Hilfe
{
    Keine = 0,
    /// <summary>Einrasten auf 90, 45 und 15 Grad.</summary>
    Winkel = 1,
    /// <summary>Verlängerung und Senkrechte vorhandener Straßen.</summary>
    Linien = 2,
    /// <summary>Kai- und Lagerkanten.</summary>
    Kanten = 4,
    /// <summary>Gleiche Flucht mit nahen Endpunkten.</summary>
    Flucht = 8,
    /// <summary>Rasterpunkte entlang der aktiven Linie.</summary>
    Raster = 16,
    /// <summary>Linie in festem Abstand neben einer vorhandenen Straße.</summary>
    Parallel = 32,
    Alle = Winkel | Linien | Kanten | Flucht | Raster,
}

public enum Zielart { Frei, Knoten, Einfahrt, Strasse }

/// <summary>Eine Richtung, zu der Winkel gemessen werden: die Straße am Anfang, das vorige Stück, ein Kai, eine Lagerkante.</summary>
/// <param name="Haupt">Die Straße, an der man beginnt, oder das vorige Stück. Sie gewinnt bei Gleichstand.</param>
public readonly record struct Bezug(double X, double Y, string Name, bool Haupt);

/// <summary>Eine Hilfslinie am Boden. Kräftig ist nur die, an der der Zeiger gerade einrastet.</summary>
public readonly record struct Hilfslinie(P Von, P Nach, string Art, bool Stark);

/// <summary>Der Winkel, der am Boden steht: am Scheitel zwischen der Bezugsrichtung und der neuen Linie.</summary>
/// <param name="Glatt">Eingerastet auf eine Stufe. Dann stimmt die Zahl genau.</param>
public readonly record struct Winkelmass(P Scheitel, double BezugX, double BezugY, double NachX, double NachY, double Grad, bool Glatt, string Zu);

/// <summary>Was das Werkzeug wissen muss, um den Zeiger einzurasten.</summary>
public sealed class Fangfrage
{
    public P Roh;
    /// <summary>Wie viele Meter ein Bildpunkt breit ist. Danach richtet sich, wie weit die Hilfen greifen.</summary>
    public double JePixel = 0.2;
    /// <summary>Der Punkt, von dem die Linie kommt, oder null beim ersten Klick.</summary>
    public P? Von;
    public IReadOnlyList<Bezug> Bezuege = [];
    public Hilfe Hilfen = Hilfe.Alle;
    /// <summary>Knoten, Einfahrten und Straßen sind Ziele. Aus für Punkte, die nur eine Richtung angeben.</summary>
    public bool Ziele = true;
    public Strassentyp Typ = Strassentyp.ZweiSpuren;
    public int ParallelAbstand = 40_000;
    /// <summary>Die schon gesetzten Punkte dieses Zuges.</summary>
    public IReadOnlyList<P> Eigene = [];
    /// <summary>Die Linie ist die Sehne eines Bogens, der an der Bezugsrichtung beginnt: Dann zählt die Richtungsänderung, also der doppelte Winkel.</summary>
    public bool Sehne;
    /// <summary>Diese Länge rastet zusätzlich ein, etwa der erste Schenkel eines Bogens.</summary>
    public int GleicheLaenge;
    /// <summary>Die Länge rastet in diesen Schritten ein, gezählt ab diesem Maß. Beim Lager ist ein Schritt ein Stellplatz.</summary>
    public int Schritt = Einrasten.Rasterschritt, SchrittAb;
    /// <summary>Die Länge steht immer auf einem Schritt, nicht nur in seiner Nähe.</summary>
    public bool SchrittImmer;
    /// <summary>Gesucht wird die Ecke oder Kante einer Fläche, nicht das Ende einer Straße: Dann liegen die Hilfslinien am Rand der Straßen und in Flucht der Lagerkanten.</summary>
    public bool Flaeche;
    /// <summary>Dieser Knoten hängt gerade selbst an der Maus: Von ihm gehen keine Hilfslinien aus, und er ist kein Punkt für eine Flucht.</summary>
    public int OhneKnoten;
    /// <summary>Was beim letzten Mal eingerastet war. Losgelassen wird erst etwas später, damit nichts flackert.</summary>
    public Fang? Gehalten;
}

/// <summary>Wo der Zeiger gilt und warum.</summary>
public sealed class Fang
{
    public P Ort;
    public Zielart Art;
    /// <summary>Was leuchtet: die Nummer des Knotens, des Straßenstücks oder des Bauwerks mit der Einfahrt. 0, wenn das Ende frei bleibt.</summary>
    public int Ziel;
    public List<Hilfslinie> Linien = new();
    public Winkelmass? Winkel;
    /// <summary>Die Länge steht auf einem Rasterpunkt.</summary>
    public bool AufRaster;
    /// <summary>In einem Wort, woran es eingerastet ist: „senkrecht“, „in Flucht“, „30 m vom Kai“.</summary>
    public string Wort = "";
    internal int Stufe = int.MinValue, BezugNr = -1;
}

/// <summary>
/// Macht aus der Zeigerstelle die Stelle, die gilt. Fester Rang: Knoten, Einfahrt, Straße unter dem Zeiger. Erst danach Winkel, Hilfslinien, Flucht und Raster.
/// Liegt ein Ziel unter dem Zeiger, bleibt es das Ziel: Die Winkelhilfe verschiebt den Punkt dann nur auf dieser Straße.
/// Ist das Ende frei, darf sie es beliebig weit bewegen, aber nie auf eine Straße, die nicht geleuchtet hat.
/// </summary>
public static class Einrasten
{
    /// <summary>Abstand der Rasterpunkte entlang der aktiven Linie.</summary>
    public const int Rasterschritt = 10_000;
    /// <summary>Ein Ziel liegt nie weiter als so weit vom Zeiger.</summary>
    public const int Hoechstens = 6_000;
    /// <summary>Luft zwischen Straßenrand und Lagerkante, wenn die Straße an einer Kante entlangläuft.</summary>
    public const int Kantenluft = 500;

    private readonly record struct Vek(double X, double Y)
    {
        public static Vek Aus(P p) => new(p.X, p.Y);
        public static Vek operator +(Vek a, Vek b) => new(a.X + b.X, a.Y + b.Y);
        public static Vek operator -(Vek a, Vek b) => new(a.X - b.X, a.Y - b.Y);
        public static Vek operator *(Vek a, double f) => new(a.X * f, a.Y * f);
        public double Mal(Vek b) => X * b.X + Y * b.Y;
        public double Kreuz(Vek b) => X * b.Y - Y * b.X;
        public double Laenge => Math.Sqrt(X * X + Y * Y);
        public Vek Eins { get { double l = Laenge; return l < 1e-9 ? new Vek(1, 0) : new Vek(X / l, Y / l); } }
        public Vek Links => new(-Y, X);
        public Vek Gedreht(double grad) { double r = grad * Math.PI / 180, c = Math.Cos(r), s = Math.Sin(r); return new Vek(X * c - Y * s, X * s + Y * c); }
        public P Mm => new((int)Math.Round(X), (int)Math.Round(Y));
    }

    /// <summary>Eine unendliche Linie, an der der Zeiger einrasten kann, mit dem Punkt, von dem sie ausgeht.</summary>
    /// <param name="Reich">So weit greift die Linie mindestens, auch wenn die übrigen Hilfen enger fassen. Die Achse einer Lagergasse fängt fast auf der ganzen Gasse.</param>
    private readonly record struct Leitlinie(Vek Anker, Vek Richtung, string Art, string Wort, double Reich = 0)
    {
        /// <summary>Abstand des Punkts von der Linie, so gestaucht, dass die Linie bis zu ihrer eigenen Reichweite greift.</summary>
        public double Neben(Vek punkt, double greif) => Math.Abs((punkt - Anker).Kreuz(Richtung)) * greif / Math.Max(greif, Reich);
    }

    private static int Weite(Fangfrage f, double pixel, int hoechstens, int mindestens = 1_000) => (int)Math.Clamp(pixel * f.JePixel * 1000, mindestens, hoechstens);

    public static Fang Suche(Zustand z, Fangfrage f)
    {
        var fang = new Fang { Ort = f.Roh };
        P roh = f.Roh;
        // Was schon eingerastet war, hält etwas länger, aber nie weiter als 6 m
        int Abstand(P kandidat) => f.Gehalten is { Art: not Zielart.Frei } g && g.Ort == kandidat && kandidat.Bis(roh) <= Hoechstens ? kandidat.Bis(roh) * 2 / 3 : kandidat.Bis(roh);

        if (f.Ziele)
        {
            // Ein Knoten ist getroffen ab 16 Bildpunkten, nie mehr als 6 m
            Knoten? naechster = null;
            int bester = Math.Max(1_500, Weite(f, 16, Hoechstens));
            foreach (var k in z.Knoten.Values)
                if (Abstand(k.Ort) < bester) { bester = Abstand(k.Ort); naechster = k; }
            if (naechster != null) return AmKnoten(z, f, fang, naechster);
            // Eine Einfahrt fängt die Straße auf ihrer ganzen Breite
            Tor? einfahrt = null;
            int nah = int.MaxValue;
            foreach (var r in z.Rechtecke.Values)
                foreach (var tor0 in Inhalt.Tore(r))
                {
                    int d = Abstand(tor0.Ort);
                    if (d < Math.Max(tor0.Breite / 2 + 1_000, Weite(f, 16, Hoechstens)) && d < nah) { nah = d; einfahrt = tor0; }
                }
            if (einfahrt is { } e)
            {
                fang.Art = Zielart.Einfahrt; fang.Ziel = e.Werk; fang.Ort = e.Ort;
                return Abgleich(z, f, fang);
            }
            if (Strasse(z, f, roh) is { } treffer)
            {
                var (s, auf) = treffer;
                if (Endknoten(z, s, auf) is { } ende) return AmKnoten(z, f, fang, ende);
                fang.Art = Zielart.Strasse; fang.Ziel = s.Id; fang.Ort = auf;
                if (f.Von is { } von && f.Hilfen.HasFlag(Hilfe.Winkel) && !f.Sehne) AufDerStrasse(z, f, fang, s, auf, von);
                return Abgleich(z, f, fang);
            }
        }

        Frei(z, f, fang);
        // Die Hilfen dürfen das freie Ende weit bewegen, aber nie auf etwas, das nicht geleuchtet hat: Dann gilt die Stelle des Zeigers
        if (f.Ziele && Regeln.Dockt(z, fang.Ort) is var (knoten, stueck, tor) && (knoten != 0 || stueck != 0 || tor != null))
        {
            fang.Linien.Clear(); fang.Wort = ""; fang.AufRaster = false; fang.Winkel = null; fang.Stufe = int.MinValue; fang.BezugNr = -1;
            fang.Ort = roh;
            Winkelzahl(f, fang);
        }
        return fang;
    }

    /// <summary>Es leuchtet, was die Bauregel an dieser Stelle wirklich verbindet. Liegt dicht neben dem Punkt ein Knoten, ist er das Ziel.</summary>
    private static Fang Abgleich(Zustand z, Fangfrage f, Fang fang)
    {
        var (knoten, stueck, tor) = Regeln.Dockt(z, fang.Ort);
        if (knoten != 0 && (fang.Art != Zielart.Knoten || fang.Ziel != knoten))
        {
            fang.Linien.Clear(); fang.Wort = ""; fang.Stufe = int.MinValue; fang.BezugNr = -1;
            return AmKnoten(z, f, fang, z.Knoten[knoten]);
        }
        if (knoten == 0 && tor is { } t) { fang.Art = Zielart.Einfahrt; fang.Ziel = t.Werk; fang.Ort = t.Ort; }
        else if (knoten == 0 && stueck != 0) { fang.Art = Zielart.Strasse; fang.Ziel = stueck; }
        Winkelzahl(f, fang);
        return fang;
    }

    private static Fang AmKnoten(Zustand z, Fangfrage f, Fang fang, Knoten k)
    {
        fang.Art = Zielart.Knoten; fang.Ziel = k.Id; fang.Ort = k.Ort;
        Winkelzahl(f, fang);
        return fang;
    }

    /// <summary>Die Straße unter dem Zeiger: auf ihrer Fahrbahn oder höchstens 12 Bildpunkte daneben, nie mehr als 4 m.</summary>
    private static (Stueck, P)? Strasse(Zustand z, Fangfrage f, P roh)
    {
        int neben = Weite(f, 12, 4_000);
        Stueck? stueck = null, zweites = null;
        P auf = default;
        int bester = int.MaxValue, zweitbester = int.MaxValue;
        foreach (var s in z.Stuecke.Values)
        {
            if (!Rahmen.Um(Inhalt.Linie(s, z)).Weiter(s.Halbe + neben).Enthaelt(roh)) continue;
            P q = Inhalt.Naechster(s, z, roh, out _, out int d);
            int daneben = Math.Max(0, d - s.Halbe);
            if (daneben > neben) continue;
            // Steht der Zeiger auf einer Fahrbahn, gewinnt sie. Sonst die nähere
            int rang = daneben == 0 ? d - 1_000_000 : daneben;
            if (f.Gehalten is { Art: Zielart.Strasse } g && g.Ziel == s.Id) rang -= 300;
            if (rang < bester) { zweitbester = bester; zweites = stueck; bester = rang; stueck = s; auf = q; }
            else if (rang < zweitbester) { zweitbester = rang; zweites = s; }
        }
        // Zwei Straßen fast gleich weit weg, der Zeiger auf keiner: Dann rastet nichts ein, bis er näher an einer ist
        if (stueck != null && zweites != null && bester > 300 && zweitbester - bester < 1_000 && zweites.Von != stueck.Von && zweites.Nach != stueck.Nach && zweites.Von != stueck.Nach && zweites.Nach != stueck.Von)
            return null;
        return stueck == null ? null : (stueck, auf);
    }

    /// <summary>Dicht am Ende eines Stücks schließt die Straße an dessen Knoten an. Dann ist der Knoten das Ziel.</summary>
    private static Knoten? Endknoten(Zustand z, Stueck s, P auf)
    {
        P von = z.Knoten[s.Von].Ort, nach = z.Knoten[s.Nach].Ort;
        if (auf.Bis(von) < Regeln.Knotennah && auf.Bis(von) <= auf.Bis(nach)) return z.Knoten[s.Von];
        if (auf.Bis(nach) < Regeln.Knotennah) return z.Knoten[s.Nach];
        return null;
    }

    private static readonly (int Teiler, double Fenster, double Anteil)[] Stufen = [(90, 8, 1), (45, 6, 0.75), (15, 4, 0.5)];

    /// <summary>
    /// Der Zeiger steht auf einer Straße. Die Winkelhilfe sucht auf derselben Straße die Stelle, an der die neue Linie glatt ankommt:
    /// zuerst senkrecht auf diese Straße, dann in 90, 45 und 15 Grad zur Bezugsrichtung. Der Punkt bleibt nah am Zeiger.
    /// </summary>
    private static void AufDerStrasse(Zustand z, Fangfrage f, Fang fang, Stueck s, P auf, P von)
    {
        // So großzügig wie auf freiem Feld: Dort rastet der Winkel in einem Fenster von 8 Grad ein. Auf einer Straße darf der Punkt
        // dafür so weit rutschen, wie 8 Grad auf die Länge der neuen Linie ausmachen, aber nie weiter als 6 m vom Zeiger
        int fenster = (int)Math.Clamp(Math.Max(14 * f.JePixel * 1000, von.Bis(auf) * Math.Tan(Stufen[0].Fenster * Math.PI / 180)), 2_000, Hoechstens);
        var linie = Inhalt.Linie(s, z);
        P endeA = z.Knoten[s.Von].Ort, endeB = z.Knoten[s.Nach].Ort;
        bool Geht(P q, double anteil) =>
            q.Bis(auf) <= fenster * anteil && q.Bis(endeA) >= Regeln.Knotennah + 200 && q.Bis(endeB) >= Regeln.Knotennah + 200
            && q.Bis(von) >= 2_000 && Regeln.Dockt(z, q) is (0, var st, null) && st == s.Id;

        // Senkrecht auf die getroffene Straße
        P lot = Inhalt.Naechster(s, z, von, out int tLot, out _);
        if (tLot > s.T0 && tLot < s.T1 && Geht(lot, 1))
        {
            fang.Ort = lot;
            fang.Wort = "senkrecht";
            fang.Linien.Add(new Hilfslinie(von, lot, "Senkrechte", true));
            return;
        }
        // In glattem Winkel zur Bezugsrichtung, aber nur dorthin, wo der Strahl diese Straße trifft
        Vek v = Vek.Aus(von);
        P? best = null;
        double bestRang = double.MaxValue;
        Bezug bestBezug = default;
        int bestStufe = 0;
        for (int nr = 0; nr < f.Bezuege.Count; nr++)
        {
            Vek b = new Vek(f.Bezuege[nr].X, f.Bezuege[nr].Y).Eins;
            for (int stufe = -165; stufe <= 180; stufe += 15)
            {
                var (teiler, _, anteil) = Stufen.First(st => stufe % st.Teiler == 0);
                Vek strahl = b.Gedreht(stufe);
                for (int i = 0; i + 1 < linie.Length; i++)
                {
                    Vek a = Vek.Aus(linie[i]), d = Vek.Aus(linie[i + 1]) - a;
                    double nenner = strahl.Kreuz(d);
                    if (Math.Abs(nenner) < 1e-6) continue;
                    double t = (a - v).Kreuz(d) / nenner, u = (a - v).Kreuz(strahl) / nenner;
                    if (t < 2_000 || u < 0 || u > 1) continue;
                    P q = (v + strahl * t).Mm;
                    if (!Geht(q, anteil)) continue;
                    double rang = q.Bis(auf) + (teiler == 90 ? 0 : teiler == 45 ? 400 : 800) + (f.Bezuege[nr].Haupt ? 0 : 200);
                    if (rang < bestRang) { bestRang = rang; best = q; bestBezug = f.Bezuege[nr]; bestStufe = stufe; }
                }
            }
        }
        if (best is { } ziel)
        {
            fang.Ort = ziel;
            fang.Stufe = bestStufe;
            fang.Linien.Add(new Hilfslinie(von, ziel, "Winkel", true));
            fang.Wort = Math.Abs(bestStufe) is 0 or 180 ? "in Verlängerung" : "";
        }
    }

    /// <summary>Der Winkel zur ersten Bezugsrichtung als Zahl, auch wenn nichts eingerastet ist: „90°“ steht nur da, wenn es stimmt.</summary>
    private static void Winkelzahl(Fangfrage f, Fang fang)
    {
        if (f.Von is not { } von || von == fang.Ort || f.Bezuege.Count == 0) { fang.Winkel = null; return; }
        Vek weg = (Vek.Aus(fang.Ort) - Vek.Aus(von)).Eins;
        // Der Bezug, zu dem der Winkel am glattesten ist, sonst der erste
        int nr = fang.BezugNr >= 0 ? fang.BezugNr : 0;
        if (fang.BezugNr < 0)
        {
            double bestes = double.MaxValue;
            for (int i = 0; i < f.Bezuege.Count; i++)
            {
                double g = Grad(new Vek(f.Bezuege[i].X, f.Bezuege[i].Y).Eins, weg), neben = Math.Abs(g - Math.Round(g / 15) * 15) + (f.Bezuege[i].Haupt ? 0 : 0.5);
                if (neben < bestes - 0.01) { bestes = neben; nr = i; }
                if (f.Bezuege[i].Haupt && neben < 7.5) break;
            }
        }
        Vek b = new Vek(f.Bezuege[nr].X, f.Bezuege[nr].Y).Eins;
        double grad = Math.Abs(Grad(b, weg)) * (f.Sehne ? 2 : 1);
        bool glatt = Math.Abs(grad - Math.Round(grad / 15) * 15) < 0.02;
        if (glatt) grad = Math.Round(grad / 15) * 15;
        fang.Winkel = new Winkelmass(von, b.X, b.Y, weg.X, weg.Y, grad, glatt, f.Bezuege[nr].Name);
    }

    private static double Grad(Vek von, Vek nach) => Math.Atan2(von.Kreuz(nach), von.Mal(nach)) * 180 / Math.PI;

    private static void Frei(Zustand z, Fangfrage f, Fang fang)
    {
        Vek roh = Vek.Aus(f.Roh);
        int greif = Weite(f, 12, Hoechstens, 1_500);
        var leit = Leitlinien(z, f);

        if (f.Von is not { } vonP || vonP == f.Roh)
        {
            // Der erste Punkt: Hilfslinien und ihre Schnittpunkte
            Vek ort = roh;
            Leitlinie? erste = null;
            double nah = greif;
            foreach (var l in leit)
            {
                double d = l.Neben(roh, greif);
                if (d < nah) { nah = d; erste = l; }
            }
            if (erste is { } e1)
            {
                ort = e1.Anker + e1.Richtung * (roh - e1.Anker).Mal(e1.Richtung);
                Leitlinie? zweite = null;
                double nah2 = greif;
                foreach (var l in leit)
                {
                    double sinus = Math.Abs(l.Richtung.Kreuz(e1.Richtung));
                    if (sinus < 0.25) continue;
                    double d = Math.Abs((ort - l.Anker).Kreuz(l.Richtung)) / sinus;
                    if (d < nah2) { nah2 = d; zweite = l; }
                }
                if (zweite is { } e2)
                {
                    double t = (e2.Anker - e1.Anker).Kreuz(e2.Richtung) / e1.Richtung.Kreuz(e2.Richtung);
                    ort = e1.Anker + e1.Richtung * t;
                    fang.Linien.Add(new Hilfslinie(e2.Anker.Mm, ort.Mm, e2.Art, true));
                }
                fang.Linien.Insert(0, new Hilfslinie(e1.Anker.Mm, ort.Mm, e1.Art, true));
                fang.Wort = e1.Wort;
                fang.Ort = ort.Mm;
            }
            else fang.Ort = new P((int)Math.Round(f.Roh.X / 100.0) * 100, (int)Math.Round(f.Roh.Y / 100.0) * 100);
            Blasse(fang, leit, roh, f);
            return;
        }

        Vek von = Vek.Aus(vonP), weg = roh - von;
        double lang = weg.Laenge;
        Vek richtung = weg.Eins;
        bool winkel = false;
        if (f.Hilfen.HasFlag(Hilfe.Winkel) && f.Bezuege.Count > 0)
        {
            // Kräftig auf 90, breit auf 45, schmaler auf 15 Grad. Dazwischen bleibt der Winkel frei und steht als Zahl da
            double teil = f.Sehne ? 0.5 : 1;
            double bestRang = double.MaxValue;
            for (int nr = 0; nr < f.Bezuege.Count; nr++)
            {
                Vek b = new Vek(f.Bezuege[nr].X, f.Bezuege[nr].Y).Eins;
                double grad = Grad(b, weg) / teil;
                int stufe = (int)Math.Round(grad / 15) * 15;
                var (teiler, fenster, _) = Stufen.First(st => stufe % st.Teiler == 0);
                double neben = Math.Abs(grad - stufe);
                bool gehalten = f.Gehalten is { } g && g.BezugNr == nr && g.Stufe == stufe;
                if (neben > fenster * (gehalten ? 1.25 : 1)) continue;
                double rang = neben / fenster + (teiler == 90 ? 0 : teiler == 45 ? 0.15 : 0.3) + (f.Bezuege[nr].Haupt ? 0 : 0.2) - (gehalten ? 0.3 : 0);
                if (rang >= bestRang) continue;
                bestRang = rang;
                richtung = b.Gedreht(stufe * teil);
                fang.Stufe = stufe; fang.BezugNr = nr;
                winkel = true;
            }
        }
        double l0 = Math.Max(1_000, winkel ? weg.Mal(richtung) : lang);
        Vek ziel = von + richtung * l0;
        bool laengeFest = false;

        if (winkel)
        {
            // Die Richtung steht. Eine Hilfslinie oder eine Flucht legt jetzt die Länge fest
            double bestD = greif;
            Hilfslinie? treffer = null;
            string wort = "";
            foreach (var l in leit)
            {
                double nenner = richtung.Kreuz(l.Richtung);
                if (Math.Abs(nenner) < 0.2) continue;
                double t = (l.Anker - von).Kreuz(l.Richtung) / nenner;
                if (t < 1_000 || Math.Abs(t - l0) >= bestD) continue;
                bestD = Math.Abs(t - l0);
                Vek q = von + richtung * t;
                treffer = new Hilfslinie(l.Anker.Mm, q.Mm, l.Art, true);
                wort = l.Wort;
                ziel = q;
            }
            if (f.Hilfen.HasFlag(Hilfe.Flucht))
                foreach (var (p, name) in Fluchtpunkte(z, f))
                {
                    Vek q0 = Vek.Aus(p) - von;
                    double t = q0.Mal(richtung), quer = Math.Abs(q0.Kreuz(richtung));
                    if (t < 1_000 || quer < 1_000 || quer > 250_000 || Math.Abs(t - l0) >= bestD) continue;
                    bestD = Math.Abs(t - l0);
                    ziel = von + richtung * t;
                    treffer = new Hilfslinie(p, ziel.Mm, "Flucht", true);
                    wort = "in Flucht mit " + name;
                }
            if (treffer is { } h) { fang.Linien.Add(h); fang.Wort = wort; laengeFest = true; }
            // Läuft die neue Linie genau auf einer Hilfslinie entlang, etwa auf der Parallele oder der Achse einer Gasse, sagt das Wort am Zeiger das auch am Ende
            if (fang.Wort.Length == 0)
                foreach (var l in leit)
                    if (Math.Abs(l.Richtung.Kreuz(richtung)) < 0.002 && Math.Abs((von - l.Anker).Kreuz(l.Richtung)) < 60)
                    {
                        fang.Wort = l.Wort;
                        fang.Linien.Add(new Hilfslinie(l.Anker.Mm, ziel.Mm, l.Art, true));
                        break;
                    }
            fang.Linien.Insert(0, new Hilfslinie(vonP, ziel.Mm, "Winkel", true));
        }
        else
        {
            // Kein glatter Winkel: Eine Hilfslinie fängt den Punkt selbst
            Leitlinie? erste = null;
            double nah = greif;
            foreach (var l in leit)
            {
                double d = l.Neben(roh, greif);
                if (d < nah) { nah = d; erste = l; }
            }
            if (erste is { } e1)
            {
                ziel = e1.Anker + e1.Richtung * (roh - e1.Anker).Mal(e1.Richtung);
                if ((ziel - von).Laenge >= 2_000)
                {
                    fang.Linien.Add(new Hilfslinie(e1.Anker.Mm, ziel.Mm, e1.Art, true));
                    fang.Wort = e1.Wort;
                    laengeFest = true;
                    richtung = (ziel - von).Eins;
                }
                else ziel = von + richtung * l0;
            }
        }

        if (!laengeFest)
        {
            double l = (ziel - von).Laenge;
            // Dieselbe Länge wie der erste Schenkel: Dann wird der Bogen gleichmäßig
            if (f.GleicheLaenge > 0 && Math.Abs(l - f.GleicheLaenge) < Weite(f, 14, 4_000, 1_000)) { l = f.GleicheLaenge; fang.Wort = "gleiche Schenkel"; }
            else if (f.Hilfen.HasFlag(Hilfe.Raster) && Math.Round((l - f.SchrittAb) / f.Schritt) >= 1
                && (f.SchrittImmer || Math.Abs(l - f.SchrittAb - Math.Round((l - f.SchrittAb) / f.Schritt) * f.Schritt) < Weite(f, 22, 1_500, 500)))
            {
                l = f.SchrittAb + Math.Round((l - f.SchrittAb) / f.Schritt) * f.Schritt;
                fang.AufRaster = true;
            }
            else l = Math.Max(1_000, Math.Round(l / 1000) * 1000);
            ziel = von + richtung * l;
        }
        fang.Ort = ziel.Mm;
        Blasse(fang, leit, roh, f);
        Winkelzahl(f, fang);
    }

    /// <summary>Die übrigen Hilfslinien in der Nähe des Zeigers, blass. Höchstens fünf, die nächsten zuerst.</summary>
    private static void Blasse(Fang fang, List<Leitlinie> leit, Vek roh, Fangfrage f)
    {
        double zeigen = Math.Clamp(70 * f.JePixel * 1000, 8_000, 45_000);
        foreach (var l in leit.Select(l => (L: l, D: Math.Abs((roh - l.Anker).Kreuz(l.Richtung)))).Where(p => p.D < zeigen).OrderBy(p => p.D).Take(5))
        {
            Vek q = l.L.Anker + l.L.Richtung * (roh - l.L.Anker).Mal(l.L.Richtung);
            P a = l.L.Anker.Mm, b = q.Mm;
            if (a.Bis(b) < 2_000 || fang.Linien.Any(h => h.Stark && h.Art == l.L.Art && h.Von == a)) continue;
            fang.Linien.Add(new Hilfslinie(a, b, l.L.Art, false));
        }
    }

    /// <summary>Endpunkte in der Nähe, mit denen das neue Ende in einer Flucht liegen kann.</summary>
    private static IEnumerable<(P Ort, string Name)> Fluchtpunkte(Zustand z, Fangfrage f)
    {
        var bereich = new Rahmen(f.Roh.X, f.Roh.Y, f.Roh.X, f.Roh.Y).Weiter(250_000);
        foreach (var k in z.Knoten.Values)
            if (k.Id != f.OhneKnoten && bereich.Enthaelt(k.Ort) && z.AnKnoten(k.Id).Count != 2) yield return (k.Ort, z.AnKnoten(k.Id).Count >= 3 ? "der Kreuzung" : "dem Straßenende");
        foreach (var r in z.Rechtecke.Values)
            foreach (var e in r.Ecken)
                if (bereich.Enthaelt(e)) yield return (e, "der Ecke von " + z.Name(r.Id));
        for (int i = 0; i + 1 < f.Eigene.Count; i++) yield return (f.Eigene[i], "dem Anfang");
    }

    private static List<Leitlinie> Leitlinien(Zustand z, Fangfrage f)
    {
        var liste = new List<Leitlinie>();
        Vek roh = Vek.Aus(f.Roh);
        var bereich = new Rahmen(f.Roh.X, f.Roh.Y, f.Roh.X, f.Roh.Y).Weiter(300_000);
        void Dazu(Vek anker, Vek richtung, string art, string wort, double reich = 0)
        {
            richtung = richtung.Eins;
            foreach (var l in liste)
                if (Math.Abs(l.Richtung.Kreuz(richtung)) < 0.01 && Math.Abs((anker - l.Anker).Kreuz(l.Richtung)) < 300) return;
            liste.Add(new Leitlinie(anker, richtung, art, wort, reich));
        }

        if (f.Hilfen.HasFlag(Hilfe.Linien))
            foreach (var k in z.Knoten.Values)
            {
                if (!bereich.Enthaelt(k.Ort) || k.Id == f.OhneKnoten) continue;
                var an = z.AnKnoten(k.Id);
                foreach (var s in an)
                {
                    P w = Inhalt.Weg(s, k.Id);
                    Vek hinein = new Vek(w.X, w.Y).Eins;
                    // Verlängerung: nur dort, wo die Straße nicht ohnehin weitergeht
                    bool gehtWeiter = an.Any(o => o.Id != s.Id && new Vek(Inhalt.Weg(o, k.Id).X, Inhalt.Weg(o, k.Id).Y).Eins.Mal(hinein) < -0.985);
                    if (!gehtWeiter) Dazu(Vek.Aus(k.Ort), hinein * -1, "Verlängerung", "in Verlängerung");
                    if (an.Count != 2) Dazu(Vek.Aus(k.Ort), hinein.Links, "Senkrechte", an.Count >= 3 ? "senkrecht an der Kreuzung" : "auf Höhe des Straßenendes");
                }
            }

        if (f.Hilfen.HasFlag(Hilfe.Kanten))
        {
            // Eine Straße läuft mit etwas Luft an der Kante entlang, eine Fläche liegt in ihrer Flucht
            int halb = f.Flaeche ? 0 : Stueck.Breite(f.Typ) / 2 + Kantenluft;
            foreach (var r in z.Rechtecke.Values)
            {
                var e = r.Ecken;
                if (!Rahmen.Um(e).Weiter(60_000).Enthaelt(f.Roh)) continue;
                Vek mitte = Vek.Aus(r.Mitte);
                for (int i = 0; i < 4; i++)
                {
                    Vek a = Vek.Aus(e[i]), b = Vek.Aus(e[(i + 1) % 4]), d = (b - a).Eins, aussen = d.Links;
                    if ((a - mitte).Mal(aussen) < 0) aussen *= -1;
                    Dazu(a + aussen * halb, d, "Kante", (f.Flaeche ? "in Flucht mit " : "an der Kante von ") + z.Name(r.Id));
                }
                // Die Mitte jeder Gasse: Eine Straße auf dieser Linie läuft durch das Lager hindurch
                if (!f.Flaeche && r.Art == Rechteckart.Containerlager)
                {
                    var tore = Inhalt.Tore(r);
                    for (int i = 0; i + 1 < tore.Count; i += 2)
                        // Wer in die Gasse zeigt, meint die Gasse: Ihre Achse greift 6 m weit, also fast auf ihrer ganzen Breite
                        Dazu(Vek.Aus(tore[i].Ort), Vek.Aus(tore[i + 1].Ort) - Vek.Aus(tore[i].Ort), "Gasse", "durch die Gasse von " + z.Name(r.Id), Math.Min(Hoechstens, tore[i].Breite / 2 - 1_000));
                }
            }
            // Eine Fläche sitzt am Rand der Straße
            if (f.Flaeche)
                foreach (var s in z.Stuecke.Values)
                {
                    if (!s.Form.Gerade) continue;
                    P pa = z.Knoten[s.Von].Ort, pb = z.Knoten[s.Nach].Ort;
                    if (pa == pb || !Rahmen.Um([pa, pb]).Weiter(40_000).Enthaelt(f.Roh)) continue;
                    Vek a = Vek.Aus(pa), d = (Vek.Aus(pb) - a).Eins;
                    double seite = (roh - a).Kreuz(d) > 0 ? -1 : 1;
                    Dazu(a + d.Links * (seite * (s.Halbe + Kantenluft)), d, "Kante", "am Rand der Straße");
                }
            // Am Kai entlang in Schritten von 10 m ab der Kante
            foreach (var kai in z.Kais.Values)
                foreach (var a in Inhalt.Abschnitte(kai))
                {
                    if (!Rahmen.Um([a.Von, a.Nach]).Weiter(150_000).Enthaelt(f.Roh)) continue;
                    Vek von = Vek.Aus(a.Von), d = (Vek.Aus(a.Nach) - von).Eins, land = new Vek(a.Land.X, a.Land.Y).Eins;
                    double weit = (roh - von).Mal(land), entlang = (roh - von).Mal(d);
                    if (weit < 15_000 || weit > 150_000 || entlang < -40_000 || entlang > a.Laenge + 40_000) continue;
                    double stufe = Math.Round(weit / Rasterschritt) * Rasterschritt;
                    Dazu(von + land * stufe, d, "Kai", $"{stufe / 1000:0} m hinter {z.Name(kai.Id)}");
                }
        }

        if (f.Hilfen.HasFlag(Hilfe.Parallel) && f.ParallelAbstand >= 5_000)
            foreach (var s in z.Stuecke.Values)
            {
                if (!s.Form.Gerade) continue;
                P pa = z.Knoten[s.Von].Ort, pb = z.Knoten[s.Nach].Ort;
                if (!Rahmen.Um([pa, pb]).Weiter(f.ParallelAbstand + 20_000).Enthaelt(f.Roh)) continue;
                Vek a = Vek.Aus(pa), d = (Vek.Aus(pb) - a).Eins;
                double seite = (roh - a).Kreuz(d) > 0 ? -1 : 1;
                Dazu(a + d.Links * (seite * f.ParallelAbstand), d, "Parallele", $"parallel, {f.ParallelAbstand / 1000.0:0.#} m Abstand".Replace('.', ','));
            }
        return liste;
    }
}
