using System;
using System.Collections.Generic;

namespace Portsim.Betrieb.Programm;

/// <summary>
/// Schaut nur von außen zu. Kennt weder Reservierungen noch Pläne, nur Umrisse, Ladung und Gründe.
/// Prüft Berührungen, Sprünge, plötzliches Auftauchen, die Ladungsbilanz, ob jeder Wartende einen Grund nennt und ob etwas ewig steht.
/// </summary>
internal sealed class Pruefer(Hafen h)
{
    private readonly record struct Kasten(int X, int Y, int C, int S, int Lang, int Breit, int W, int Durch = 0);
    private sealed class Bild
    {
        public Lage Lage;
        public bool Neu = true, Bewegt, Ohne;
        public Kasten[] Kaesten = [];
        public int Mx, My;
        public long Gesehen, Seit;
        public (Phase, int, int) Stand;
    }

    private readonly List<Kasten> _fest = [];
    private readonly List<(Kasten K, int Platz)> _boden = [];
    private readonly Dictionary<Fahrzeug, Bild> _bilder = [];
    private readonly List<(Fahrzeug F, Bild B)> _jetzt = [];
    private int _stand = -1, _bodenstand = -1;
    private long _geschleppt;

    public long Zusammenstoesse, Hindernis, Spruenge, Aufgetaucht, Verschwunden, Ladung, OhneGrund, Ewig;
    public long Fehler => Zusammenstoesse + Hindernis + Spruenge + Aufgetaucht + Verschwunden + Ladung + OhneGrund + Ewig;
    /// <summary>Längste Zeit in Takten, die ein beladenes oder fremdes Fahrzeug auf der Stelle stand.</summary>
    public long LaengsterHalt;
    public string LaengsterGrund = "";
    /// <summary>So viele Takte darf nichts stehen.</summary>
    public long Grenze = 6 * Hafen.TakteJeStunde;
    public List<string> Meldungen { get; } = [];

    private void Melde(ref long zaehler, string was) { zaehler++; if (Meldungen.Count < 12) Meldungen.Add($"Takt {h.Takt}: {was}"); }
    private static Kasten Neu(int x, int y, int w, int lang, int breit, int durch = 0) => new(x, y, Zahl.Cos(w), Zahl.Sin(w), lang, breit, w, durch);

    private static void Setze(Fahrzeug f, Bild b)
    {
        var t = f.Art.Teile;
        if (b.Kaesten.Length != t.Length) b.Kaesten = new Kasten[t.Length];
        long mx = 0, my = 0;
        for (int i = 0; i < t.Length; i++)
        {
            int w = t[i].Anhaenger ? b.Lage.Hinten : b.Lage.Richtung, m = (t[i].Vorn + t[i].Hinten) / 2;
            b.Kaesten[i] = Neu(b.Lage.X + Zahl.Mal(m, Zahl.Cos(w)), b.Lage.Y + Zahl.Mal(m, Zahl.Sin(w)), w, (t[i].Vorn - t[i].Hinten) / 2, t[i].Halb);
            mx += b.Kaesten[i].X;
            my += b.Kaesten[i].Y;
        }
        (b.Mx, b.My) = ((int)(mx / t.Length), (int)(my / t.Length));
    }

    private static bool Ueberdeckt(in Kasten a, in Kasten b)
    {
        long dx = b.X - a.X, dy = b.Y - a.Y;
        long cc = Math.Abs((long)a.C * b.C + (long)a.S * b.S) >> Zahl.Bits, cs = Math.Abs((long)a.S * b.C - (long)a.C * b.S) >> Zahl.Bits;
        if (Math.Abs(dx * a.C + dy * a.S) > ((long)a.Lang << Zahl.Bits) + b.Lang * cc + b.Breit * cs) return false;
        if (Math.Abs(dy * a.C - dx * a.S) > ((long)a.Breit << Zahl.Bits) + b.Lang * cs + b.Breit * cc) return false;
        if (Math.Abs(dx * b.C + dy * b.S) > ((long)b.Lang << Zahl.Bits) + a.Lang * cc + a.Breit * cs) return false;
        return Math.Abs(dy * b.C - dx * b.S) <= ((long)b.Breit << Zahl.Bits) + a.Lang * cs + a.Breit * cc;
    }

    /// <summary>
    /// Der Portalhubwagen ist innen hohl. Über etwas hinwegfahren darf er nur genau längs: höchstens 60 cm neben der Mitte und 2 Grad schräg.
    /// Lichte Weite 3,5 m, ein Container ist 2,44 m breit, ein Auflieger 2,55 m.
    /// </summary>
    private static bool Darueber(in Kasten portal, in Kasten unten)
    {
        int d = Math.Abs(Zahl.Diff(portal.W, unten.W));
        if (Math.Min(d, Zahl.Halb - d) > 364) return false;
        long quer = Math.Abs((long)(portal.Y - unten.Y) * unten.C - (long)(portal.X - unten.X) * unten.S) >> Zahl.Bits;
        return quer <= 600;
    }

    /// <summary>In den Reihen fährt er auf einer Reihe, alle 4 m eine.</summary>
    private static bool InReihe(in Kasten portal, in Kasten feld)
    {
        int d = Math.Abs(Zahl.Diff(portal.W, feld.W));
        if (Math.Min(d, Zahl.Halb - d) > 364) return false;
        long quer = ((long)(portal.Y - feld.Y) * feld.C - (long)(portal.X - feld.X) * feld.S >> Zahl.Bits) + feld.Breit - 2450;
        long rest = (quer % Muster.Reihe + Muster.Reihe) % Muster.Reihe;
        return Math.Min(rest, Muster.Reihe - rest) <= 300;
    }

    private string Kurz(Fahrzeug f) => $"{f.Name} ({f.Phase}{(f.Faehrt ? ", fährt" : "")}, Platz {f.Ort} {h.PlatzVon(f).Art}) bei {f.Lage.X / 1000}/{f.Lage.Y / 1000}";

    public void Takt()
    {
        Bewegung();
        if (h.Takt % 10 == 0) Gruende();
        if (h.Takt % 120 == 0) Bilanz();
    }

    private void Bewegung()
    {
        _jetzt.Clear();
        bool umgebaut = _stand != h.FesteStand || _fest.Count == 0;
        if (umgebaut)
        {
            _stand = h.FesteStand;
            _fest.Clear();
            foreach (var r in h.Feste) if (r.Durch != 7) _fest.Add(Neu(r.X, r.Y, r.Winkel, r.HalbLang, r.HalbBreit, r.Durch));
        }
        if (_bodenstand != h.Bodenstand)
        {
            _bodenstand = h.Bodenstand;
            _boden.Clear();
            foreach (var p in h.Flaeche.Alle) if (p.Art == Platzart.Boden && h.Boden.Hat(p.Nummer)) _boden.Add((Neu(p.X, p.Y, p.Winkel, 6096, 1219), p.Nummer));
        }
        bool geschleppt = h.Zaehler.Geschleppt != _geschleppt;
        _geschleppt = h.Zaehler.Geschleppt;
        foreach (var f in h.Fahrzeuge)
        {
            if (!_bilder.TryGetValue(f, out var b)) _bilder[f] = b = new Bild { Seit = h.Takt };
            var alt = b.Lage;
            b.Bewegt = b.Neu || alt != f.Lage;
            b.Lage = f.Lage;
            if (b.Bewegt) Setze(f, b);
            if (b.Neu)
            {
                // Gekaufte stehen auf ihrem Stellplatz, Kunden kommen von der Straße
                if (h.Takt > 1 && !Draussen(f.Lage) && !(f.Heim >= 0 && AmStammplatz(f))) Melde(ref Aufgetaucht, "taucht auf: " + Kurz(f));
            }
            else if (b.Bewegt)
            {
                long dx = f.Lage.X - alt.X, dy = f.Lage.Y - alt.Y;
                if (!(geschleppt && AmStammplatz(f)))
                {
                    int weit = (int)Zahl.Wurzel(dx * dx + dy * dy);
                    if (weit > Tempo.V[f.Art.Stufe] / 2 + 60) Melde(ref Spruenge, $"{weit} mm in einem Takt: {Kurz(f)}");
                    if (Math.Abs(Zahl.Diff(f.Lage.Richtung, alt.Richtung)) > 4551) Melde(ref Spruenge, "dreht sich sprunghaft: " + Kurz(f));
                }
            }
            b.Neu = false;
            b.Gesehen = h.Takt;
            _jetzt.Add((f, b));
        }
        for (int i = 0; i < _jetzt.Count; i++)
        {
            var (f, a) = _jetzt[i];
            if (!a.Bewegt && !umgebaut) continue;
            bool portal = f.Art.Nummer == Fahrzeugart.Portal;
            for (int k = 0; k < _jetzt.Count; k++)
            {
                var (g, b) = _jetzt[k];
                if (k == i || (b.Bewegt || umgebaut) && k < i) continue;
                if (Math.Abs(a.Mx - b.Mx) > 24_000 || Math.Abs(a.My - b.My) > 24_000) continue;
                bool stoss = false;
                foreach (var p in a.Kaesten) foreach (var q in b.Kaesten) stoss |= Ueberdeckt(p, q) && !(Ausnahme(f, a, p, g, b, q) || Ausnahme(g, b, q, f, a, p));
                if (stoss) Melde(ref Zusammenstoesse, $"{Kurz(f)} berührt {Kurz(g)}");
            }
            foreach (var r in _fest)
                foreach (var p in a.Kaesten)
                {
                    if (!Ueberdeckt(p, r) || r.Durch == Flaeche.NurStrasse && f.Art.Klasse == Fahrzeugart.Gespann || portal && r.Durch == Flaeche.NurPortal && InReihe(p, r)) continue;
                    Melde(ref Hindernis, $"{Kurz(f)} berührt Hindernis bei {r.X / 1000}/{r.Y / 1000}");
                    break;
                }
            foreach (var (r, platz) in _boden)
                foreach (var p in a.Kaesten)
                    if (Ueberdeckt(p, r) && !(portal && Darueber(p, r))) { Melde(ref Hindernis, $"{Kurz(f)} berührt den Container am Boden auf Platz {platz}"); break; }
        }
        if (_bilder.Count > _jetzt.Count)
        {
            var weg = new List<Fahrzeug>();
            foreach (var (f, b) in _bilder) if (b.Gesehen != h.Takt) weg.Add(f);
            foreach (var f in weg)
            {
                if (!Draussen(f.Lage) && !(geschleppt && !f.Faehrt) && !(f.Verkauft && AmStammplatz(f))) Melde(ref Verschwunden, "verschwindet: " + Kurz(f));
                if (f.Container != null && f.Heim >= 0 || f.Kg > 0 && f.Heim >= 0) Melde(ref Verschwunden, "verschwindet mit Ladung: " + Kurz(f));
                _bilder.Remove(f);
            }
        }
    }

    /// <summary>Ein Portalhubwagen über einem stehenden Auflieger.</summary>
    private static bool Ausnahme(Fahrzeug p, Bild pb, in Kasten pk, Fahrzeug l, Bild lb, in Kasten lk) =>
        p.Art.Nummer == Fahrzeugart.Portal && l.Art.Nummer is Fahrzeugart.Zug or Fahrzeugart.Lkw && !lb.Bewegt && !l.Faehrt && p.Art.Nummer == Fahrzeugart.Portal && Darueber(pk, lk);

    private bool AmStammplatz(Fahrzeug f)
    {
        if (f.Heim < 0 || h.Flaeche.Plaetze[f.Heim] is not { } p) return false;
        var heim = p.Lage(f.Art);
        return Math.Abs(f.Lage.X - heim.X) < 1000 && Math.Abs(f.Lage.Y - heim.Y) < 1000;
    }

    private bool Draussen(in Lage l)
    {
        foreach (var p in h.Flaeche.Alle) if (p.Art is Platzart.Einfahrt or Platzart.Ausfahrt && Math.Abs(p.X - l.X) < 15_000 && Math.Abs(p.Y - l.Y) < 15_000) return true;
        return false;
    }

    private void Gruende()
    {
        foreach (var (f, b) in _jetzt)
        {
            bool steht = !f.Faehrt || f.Tempo == 0;
            var g = h.Warum(f);
            if (steht && (g.Leer || h.Text(g).Length == 0)) Melde(ref OhneGrund, "wartet ohne Grund: " + Kurz(f));
            var stand = (f.Phase, f.Ort, f.Kg);
            if (!steht || stand != b.Stand) { b.Stand = stand; b.Seit = h.Takt; continue; }
            // „Fährt gleich los“ ist nur die ersten Sekunden ein Grund
            if (g.Art == Grundart.NachbarIstDran && h.Takt - b.Seit > 120) { if (!b.Ohne) Melde(ref OhneGrund, "sagt seit einer Minute, es fahre gleich los: " + Kurz(f)); b.Ohne = true; } else b.Ohne = false;
            // Wer leer auf seinem Stellplatz auf Arbeit wartet, darf das beliebig lange
            if (f.Heim >= 0 && f.Kg == 0 && f.Container == null && f.Holt == null && f.Phase is Phase.Frei or Phase.Bereit or Phase.ZumKran or Phase.AmKran && f.Heim >= 0 && f.Container == null) continue;
            long lang = h.Takt - b.Seit;
            if (lang > LaengsterHalt) (LaengsterHalt, LaengsterGrund) = (lang, Kurz(f) + ": " + h.Text(g));
            // Fehlt ein Gerät ganz oder ist ihm der Weg zugebaut, muss der Spieler ran. Der Grund sagt ihm das.
            if (g.Art == Grundart.KeinGeraet && h.Anzahl(g.B) == 0 || g.Art == Grundart.GeraetKommtNicht) { b.Seit = h.Takt; continue; }
            if (lang == Grenze / 10 * 10) Melde(ref Ewig, $"steht seit {lang / Hafen.TakteJeStunde} h: {Kurz(f)}, {h.Text(g)}");
        }
        foreach (var a in h.Anlagen) if (a is Kran k && h.Text(h.Warum(k)).Length == 0) Melde(ref OhneGrund, k.Name + " wartet ohne Grund");
        foreach (var s in h.Schiffe) if (h.Text(h.Warum(s)).Length == 0) Melde(ref OhneGrund, s.Name + " wartet ohne Grund");
        foreach (var d in h.Draussen) if (h.Text(h.Warum(d)).Length == 0) Melde(ref OhneGrund, "Lkw wartet draußen ohne Grund");
    }

    /// <summary>Jeder Container ist an genau einem Ort, und keine Tonne fehlt.</summary>
    public void Bilanz()
    {
        int n = h.Angekommen.Length;
        var da = new long[n];
        var gesehen = new HashSet<Container>();
        void Sieh(Container c, Ort ort, int bei)
        {
            if (!gesehen.Add(c)) Melde(ref Ladung, $"Container {c.Nr} ist an zwei Orten");
            if (c.Ort != ort || c.Bei != bei) Melde(ref Ladung, $"Container {c.Nr} steht bei {ort} {bei}, glaubt aber {c.Ort} {c.Bei}");
            da[c.Ware]++;
        }
        foreach (var s in h.Schiffe) { foreach (var c in s.Container) Sieh(c, Ort.Schiff, s.Nr); da[s.Ware] += s.Kg; }
        foreach (var f in h.Fahrzeuge)
        {
            if (f.Container != null) Sieh(f.Container, Ort.Fahrzeug, f.Nummer);
            if (f.Kg > 0) da[f.Ware] += f.Kg;
        }
        foreach (var c in h.Container) if (c.Ort == Ort.Boden) { if (!h.Boden.Hat(c.Bei)) Melde(ref Ladung, $"Container {c.Nr} steht nicht auf Platz {c.Bei}"); Sieh(c, Ort.Boden, c.Bei); }
        foreach (var a in h.Anlagen)
        {
            if (a is Kran k) { if (k.Container != null) Sieh(k.Container, Ort.Kran, k.Nr); if (k.Kg > 0) da[k.Ware] += k.Kg; }
            if (a is Halde x)
            {
                if (x.Kg > 0) da[x.Ware] += x.Kg;
                long unter = 0;
                foreach (var f in h.Fahrzeuge)
                {
                    if (f.Art.Nummer != Fahrzeugart.Mulde) continue;
                    if (f.Zusage > 0) { if (f.Ziel == x.Nr) unter += f.Zusage; }
                    else if (h.Kran(f.Ziel) != null ? f.Quelle == x.Nr : f.Ziel == x.Nr) unter += f.Kg;
                }
                foreach (var b in h.Anlagen) if (b is Kran { Kg: > 0 } c && c.Wahl.Ziel == x.Nr) unter += c.Kg;
                if (unter != x.Unterwegs) Melde(ref Ladung, $"{x.Name}: {x.Unterwegs} kg angekündigt, {unter} kg unterwegs");
                if (x.Kg < 0 || x.Zugesagt < 0 || x.Unterwegs < 0 || x.Kg > x.Kapazitaet) Melde(ref Ladung, $"{x.Name}: {x.Kg} kg von {x.Kapazitaet}, zugesagt {x.Zugesagt}, unterwegs {x.Unterwegs}");
            }
            if (a is not Lager l) continue;
            int bestand = 0, unterwegs = 0;
            foreach (var p in l.Felder) foreach (var s in l.Stapel[p.Nummer]) for (int i = 0; i < s.Count; i++) { Sieh(s[i], Ort.Stapel, p.Nummer); bestand++; if (s[i].Lage != i || s.Count > l.Hoehe) Melde(ref Ladung, $"Container {s[i].Nr} liegt falsch im Stapel"); }
            foreach (var c in h.Container) if (c.Lager == l.Nr && c.Ort != Ort.Stapel) unterwegs++;
            foreach (var f in h.Fahrzeuge) if (f.Ziel == l.Nr && !f.Art.Kunde && f.Holt is { } holt && (holt.Ort == Ort.Stapel || holt.Lager < 0)) unterwegs++;
            if (bestand != l.Bestand || unterwegs != l.Unterwegs) Melde(ref Ladung, $"{l.Name}: Bestand {l.Bestand} gezählt {bestand}, unterwegs {l.Unterwegs} gezählt {unterwegs}");
        }
        foreach (var c in h.Container) if (!gesehen.Contains(c)) Melde(ref Ladung, $"Container {c.Nr} ist nirgends, glaubt {c.Ort} {c.Bei}");
        for (int w = 0; w < n; w++)
        {
            long soll = h.Angekommen[w] + h.VomWerkzeug[w] - h.Abgefahren[w];
            if (da[w] != soll) Melde(ref Ladung, $"{h.Ware(w).Name}: {soll} müssten da sein, {da[w]} sind da");
        }
    }
}
