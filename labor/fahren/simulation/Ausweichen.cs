using System;
using System.Collections.Generic;

namespace Portsim.Fahrversuch;

/// <summary>
/// Verfahren 2: unsichtbare Vorzugsrichtungen mit Ausweichen.
/// Niemand plant, wann er wo ist. Jeder belegt nur die Fläche unter sich und so viel davor, wie er zum Anhalten braucht. Ist sie frei, fährt er, sonst bremst er.
/// Steht länger jemand im Weg, sucht er sich von dort eine neue Linie. Blockieren sich mehrere im Kreis, setzt einer auf der eigenen Spur zurück.
/// Dass sich Gegenverkehr rechts einordnet, liegt an den Aufschlägen der Wegsuche.
/// </summary>
public sealed class Ausweichen(Welt welt) : Verfahren(welt)
{
    /// <summary>Verzögerung mal zwei, in mm/s². Beschleunigt wird halb so stark.</summary>
    private const long Bremse2 = 3600;
    private const int Anfahren = 450, Nah = 60, Rueckwaerts = 1500;

    /// <summary>Wem gehört die Zelle gerade? Nummer + 1, 0 heißt niemandem.</summary>
    private readonly int[] _wem = new int[welt.Flaeche.Spalten * welt.Flaeche.Zeilen];
    private readonly List<Rechteck> _stehende = [];
    private readonly List<Fahrzeug> _ring = [];

    public override string Name => "Ausweichen";

    // ---------------------------------------------------------------- Fläche belegen und freigeben

    public override bool Erscheine(Fahrzeug f)
    {
        var ruhe = Welt.Wege.Ruhe(f.Art, f.Ort);
        foreach (int z in ruhe) if (_wem[z] != 0) return false;
        foreach (int z in ruhe) _wem[z] = f.Nummer + 1;
        return true;
    }

    public override void Verschwinde(Fahrzeug f) { }

    /// <summary>Den nächsten Schritt belegen. Ganz oder gar nicht. Sonst steht in BlockiertVon, wer im Weg ist.</summary>
    private bool Vor(Fahrzeug f)
    {
        var w = f.Weg!;
        int s = f.Vorn + 1, ich = f.Nummer + 1, bis = f.VornBei;
        for (; bis < w.Zellen.Length && w.Rein[bis] <= s; bis++)
        {
            int wer = _wem[w.Zellen[bis]];
            if (wer != 0 && wer != ich) { f.BlockiertVon = wer - 1; return false; }
        }
        for (int i = f.VornBei; i < bis; i++) _wem[w.Zellen[i]] = ich;
        (f.Vorn, f.VornBei) = (s, bis);
        return true;
    }

    /// <summary>Beim Zurücksetzen: Schritt s hinter dem Fahrzeug wieder belegen.</summary>
    private bool Zurueck(Fahrzeug f)
    {
        var w = f.Weg!;
        int s = f.Schritt - 1, ich = f.Nummer + 1, ab = f.HintenBei;
        var nach = w.NachRaus;
        for (; ab > 0 && w.Raus[nach[ab - 1]] >= s; ab--)
        {
            int wer = _wem[w.Zellen[nach[ab - 1]]];
            if (wer != 0 && wer != ich) { f.BlockiertVon = wer - 1; return false; }
        }
        for (int i = ab; i < f.HintenBei; i++) _wem[w.Zellen[nach[i]]] = ich;
        f.HintenBei = ab;
        return true;
    }

    private void GibHintenFrei(Fahrzeug f)
    {
        var w = f.Weg!;
        var nach = w.NachRaus;
        for (; f.HintenBei < nach.Length && w.Raus[nach[f.HintenBei]] < f.Schritt; f.HintenBei++) Frei(w.Zellen[nach[f.HintenBei]], f);
    }

    private void GibVornFrei(Fahrzeug f)
    {
        var w = f.Weg!;
        for (; f.VornBei > 0 && w.Rein[f.VornBei - 1] > f.Schritt; f.VornBei--) Frei(w.Zellen[f.VornBei - 1], f);
        f.Vorn = f.Schritt;
    }

    private void Frei(int zelle, Fahrzeug f) { if (_wem[zelle] == f.Nummer + 1) _wem[zelle] = 0; }

    private void GibAllesFrei(Fahrzeug f)
    {
        for (int i = 0; i < f.VornBei; i++) Frei(f.Weg!.Zellen[i], f);
    }

    /// <summary>Auf einen neuen Weg wechseln, der genau hier beginnt. Geht nur, wenn sein erster Schritt frei ist.</summary>
    private bool Wechsle(Fahrzeug f, Weg w, int[]? ruhe)
    {
        int ich = f.Nummer + 1, bis = 0, tempo = ruhe == null ? f.Tempo : 0;
        // In Fahrt muss auf der neuen Linie sofort der ganze Bremsweg frei sein
        int weit = tempo == 0 ? 0 : (int)((tempo / 2 + (long)tempo * tempo / Bremse2 + 1500) / Weg.Schritt) + 1;
        if (weit >= w.Schritte) return false;
        for (; bis < w.Zellen.Length && w.Rein[bis] <= weit; bis++)
        {
            int wer = _wem[w.Zellen[bis]];
            if (wer != 0 && wer != ich) return false;
        }
        if (ruhe != null) foreach (int z in ruhe) Frei(z, f);
        else GibAllesFrei(f);
        for (int i = 0; i < bis; i++) _wem[w.Zellen[i]] = ich;
        f.Weg = w;
        (f.Schritt, f.Mm, f.Tempo, f.Vorn, f.VornBei, f.HintenBei) = (0, 0, tempo, weit, bis, 0);
        (f.BlockiertVon, f.ZurueckBis, f.HaltVor) = (-1, -1, int.MaxValue);
        return true;
    }

    // ---------------------------------------------------------------- Losschicken

    public override bool Fahre(Fahrzeug f, Halteplatz ziel)
    {
        if (ziel.Art != Platzart.Ausfahrt)
            // Niemandem den Platz auf die Linie stellen, der schon unterwegs ist
            foreach (var g in Welt.Fahrzeuge) if (g.Faehrt && g != f && g.Weg!.Beruehrt.Hat(ziel.Nummer) && g.Von != ziel.Nummer) { f.Grund = 1; f.GrundPlatz = ziel.Nummer; return false; }
        Weg? w = null;
        for (int v = 0; v < Wege.Varianten && w == null; v++)
        {
            var r = Welt.Wege.Hole(f.Art, f.Ort, ziel.Nummer, v);
            if (r == null) { if (v == 0) f.Grund = 4; break; }
            if (r.Beruehrt.Trifft(Welt.Besetzt)) { f.Grund = 1; f.GrundPlatz = r.Beruehrt.Gemeinsam(Welt.Besetzt); continue; }
            w = Welt.Wege.Voll(f.Art, f.Ort, ziel.Nummer, r);
        }
        if (w == null && f.Grund == 1 && Welt.Takt - f.WartetSeit > 120 && Welt.Takt >= f.EigenerUm)
        {
            f.EigenerUm = Welt.Takt + Math.Clamp((Welt.Takt - f.WartetSeit) / 2, 120, 1200);
            w = Welt.Wege.Eigener(f.Art, f.Lage, f.Ort, ziel.Nummer, Welt.Besetzt, 12_000);
            if (w != null && w.Beruehrt.Trifft(Welt.Besetzt)) w = null;
            if (w != null) Welt.Zaehler.Eigene++;
        }
        if (w == null) return false;
        if (!Sicher(f, ziel)) { f.Grund = 2; return false; }
        if (!Wechsle(f, w, Welt.Wege.Ruhe(f.Art, f.Ort))) { f.Grund = 3; return false; }
        (f.SperreBis, f.UmwegUm, f.BlockiertSeit) = (0, 0, Welt.Takt);
        return true;
    }

    // ---------------------------------------------------------------- Fahren

    public override void Takt()
    {
        var alle = Welt.Fahrzeuge;
        for (int i = 0; i < alle.Count; i++)
        {
            var f = alle[i];
            if (!f.Faehrt) continue;
            int vorher = alle.Count;
            if (f.ZurueckBis >= 0) SetzeZurueck(f); else Fahre(f);
            if (alle.Count < vorher) i--;
        }
        if (Welt.Takt % 4 == 0) foreach (var f in alle) if (f.Faehrt && f.Tempo == 0 && f.ZurueckBis < 0 && f.BlockiertVon >= 0) Loese(f);
    }

    private void Fahre(Fahrzeug f)
    {
        if (Welt.Takt < f.SperreBis) return;
        if ((Welt.Takt + f.Nummer) % 2 == 0) HalteKreuzungFrei(f);
        var w = f.Weg!;
        int n = w.Schritte;
        // Was nach vorn belegt sein soll: Bremsweg nach dem nächsten Takt und etwas Luft
        long schneller = f.Tempo + Anfahren, wunsch = schneller / 2 + schneller * schneller / Bremse2 + 1500;
        long da = -f.Mm;
        for (int s = f.Schritt; s <= f.Vorn; s++) da += w.SchrittLaenge(s);
        bool frei = true;
        while (da < wunsch && f.Vorn < n - 1 && (frei = f.Vorn < f.HaltVor && Vor(f))) da += w.SchrittLaenge(f.Vorn);
        if (frei) (f.BlockiertVon, f.BlockiertSeit) = (-1, Welt.Takt);

        // Höchstes Tempo: Am Ende der belegten Fläche muss es stehen können, vor jeder Kurve langsam genug sein
        var k = w.Bremsstufe;
        long v = Math.Min(schneller, Bis(da, 0)), weg = -f.Mm;
        v = Math.Min(v, Math.Max(Tempo.V[Math.Max((int)w.Stufe[f.Schritt], 1)], Tempo.V[Math.Max((int)w.Stufe[f.Schritt + 1], 1)]));
        for (int s = f.Schritt; s <= f.Vorn; s++)
        {
            weg += w.SchrittLaenge(s);
            v = Math.Min(v, Bis(weg, k[s + 1]));
            if (k[s + 1] == 0) break;
        }
        int strecke = (int)((f.Tempo + v) / 4);
        if (strecke > v / 2) strecke = (int)v / 2;
        // Die letzten Zentimeter bis zu einem Haltepunkt nicht ewig hinkriechen
        int rest = w.SchrittLaenge(f.Schritt) - f.Mm;
        if (k[f.Schritt + 1] == 0 && rest <= Math.Max(Nah, strecke)) (strecke, v) = (rest, 0);
        if (strecke <= 5 && !(k[f.Schritt + 1] == 0 && rest == strecke && rest > 0)) { f.Tempo = 0; return; }
        f.Tempo = (int)v;
        f.Mm += strecke;
        while (f.Schritt < n && f.Mm >= w.SchrittLaenge(f.Schritt)) { f.Mm -= w.SchrittLaenge(f.Schritt); f.Schritt++; }
        f.StehtSeit = Welt.Takt;
        if (f.Schritt >= n)
        {
            GibAllesFrei(f);
            if (Welt.Flaeche.Plaetze[f.Ort].Art != Platzart.Ausfahrt) foreach (int z in Welt.Wege.Ruhe(f.Art, f.Ort)) _wem[z] = f.Nummer + 1;
            Welt.Angekommen(f);
            return;
        }
        // Der Haltepunkt kann genau auf dem Ende der belegten Fläche liegen
        if (f.Vorn < f.Schritt && !Vor(f)) { f.Schritt--; f.Mm = w.SchrittLaenge(f.Schritt) - 1; f.Tempo = 0; }
        GibHintenFrei(f);
        f.Lage = w.Bei(f.Schritt, f.Mm);
    }

    /// <summary>
    /// Stockt es weiter vorn, bleibt man vor einer Stelle stehen, durch die andere quer hindurchwollen, statt sie zuzustellen.
    /// </summary>
    private void HalteKreuzungFrei(Fahrzeug f)
    {
        const int lang = 19, sicht = 34, nase = 5;
        f.HaltVor = int.MaxValue;
        var w = f.Weg!;
        int stau = -1, von = -1, ende = Math.Min(w.Schritte - 1, f.Vorn + sicht);
        for (int i = f.VornBei; i < w.Zellen.Length && w.Rein[i] <= ende; i++)
        {
            int wer = _wem[w.Zellen[i]];
            if (wer == 0 || wer == f.Nummer + 1) continue;
            var g = Welt.Nummer(wer - 1);
            bool entgegen = g.Faehrt && g.ZurueckBis < 0 && Math.Abs(Zahl.Diff(g.Lage.Richtung, w.Lagen[w.Rein[i]].Richtung)) > 20_000;
            if (g.Tempo > 1500 && !entgegen) continue;
            if (entgegen && Welt.Takt >= f.UmwegUm && f.ZurueckBis < 0 && !f.Weg!.Zurueck[f.Schritt])
            {
                // Früh nach einer Linie suchen, die auch an dem vorbeiführt, was der andere gleich noch braucht
                f.UmwegUm = Welt.Takt + 16;
                if (NeueLinie(f, g)) { Welt.Zaehler.Ausgewichen++; return; }
            }
            (stau, von) = (w.Rein[i], g.Nummer);
            // Kommt der andere entgegen, Abstand halten, damit beide noch herumlenken können
            if (entgegen)
            {
                f.HaltVor = Math.Max(f.Vorn, stau - 14);
                if (f.BlockiertVon < 0) f.BlockiertVon = von;
            }
            break;
        }
        if (stau < 0) return;
        // Dort käme das Fahrzeug zum Stehen: Bezugspunkt zwischen stau - nase und dem Heck
        int erster = Math.Max(f.Vorn + 1, stau - lang), halt = int.MaxValue;
        foreach (var c in Welt.Fahrzeuge)
        {
            if (c == f || !c.Faehrt || c.Nummer == von || c.ZurueckBis >= 0) continue;
            long dx = c.Lage.X - f.Lage.X, dy = c.Lage.Y - f.Lage.Y;
            if (dx * dx + dy * dy > 75_000L * 75_000) continue;
            var cw = c.Weg!;
            int bis = Math.Min(cw.Schritte, c.Vorn + 30);
            for (int s = erster; s <= stau && s < halt; s += 2)
            {
                var p = w.Lagen[s];
                bool quer = false;
                for (int q = c.Schritt; q <= bis && !quer; q += 3)
                {
                    var r = cw.Lagen[q];
                    quer = Math.Abs(r.X - p.X) < 4500 && Math.Abs(r.Y - p.Y) < 4500 && Math.Abs(Zahl.Diff(r.Richtung, p.Richtung)) > 6000;
                }
                if (quer) halt = s;
            }
        }
        if (halt == int.MaxValue) return;
        f.HaltVor = Math.Min(f.HaltVor, Math.Max(f.Vorn, halt - nase));
        if (f.BlockiertVon < 0) f.BlockiertVon = von;
    }

    /// <summary>Tempo, mit dem man nach einem halben Sekundentakt und dem Bremsweg in dieser Entfernung höchstens noch Stufe k fährt.</summary>
    private static long Bis(long entfernung, int k) => Math.Max(0, Zahl.Wurzel(810_000 + 1_800_000L * k + Bremse2 * Math.Max(0, entfernung)) - 900);

    private void SetzeZurueck(Fahrzeug f)
    {
        var w = f.Weg!;
        long da = f.Mm + (f.Schritt - f.ZurueckBis) * (long)Weg.Schritt;
        long v = Math.Min(Math.Min(f.Tempo + Anfahren, Rueckwaerts), Bis(da, 0));
        int strecke = (int)v / 2;
        if (da <= Math.Max(Nah, strecke)) strecke = (int)da;
        if (strecke >= f.Mm && f.Schritt > f.ZurueckBis)
        {
            // Hinten steht jemand: bis hierher und nicht weiter
            if (!Zurueck(f)) f.ZurueckBis = f.Schritt;
            else { f.Mm += w.SchrittLaenge(f.Schritt - 1); f.Schritt--; }
        }
        strecke = Math.Min(strecke, f.Mm);
        f.Mm -= strecke;
        f.Tempo = (int)v;
        f.Lage = w.Bei(f.Schritt, f.Mm);
        GibVornFrei(f);
        if (strecke > 0) f.StehtSeit = Welt.Takt;
        if (f.Schritt > f.ZurueckBis || f.Mm > 0) return;
        f.ZurueckBis = -1;
        f.Tempo = 0;
        f.BlockiertVon = -1;
        f.BlockiertSeit = Welt.Takt;
        // Den anderen vorbeilassen. Wie lange, ist bei jedem etwas anders, sonst treffen sie sich gleich wieder.
        f.SperreBis = Welt.Takt + f.Zufall.Zwischen(16, 50);
        f.UmwegUm = f.SperreBis;
    }

    // ---------------------------------------------------------------- Ausweichen

    /// <summary>Steht vor jemandem. Warten, eine neue Linie suchen oder zurücksetzen?</summary>
    private void Loese(Fahrzeug f)
    {
        if (Welt.Takt < f.SperreBis) return;
        long seit = Welt.Takt - f.BlockiertSeit;
        if (seit < 8) return;
        var g = Welt.Nummer(f.BlockiertVon);
        if (g == null) return;
        // Bewegt sich der andere, löst es sich von selbst
        if (g.Tempo > 0) return;
        if (Kreis(f))
        {
            Welt.Zaehler.Ringe++;
            // Zurück muss, wer am meisten Platz hinter sich hat. Bei Gleichstand der mit der höheren Nummer.
            Fahrzeug? wer = null;
            int beste = 0;
            foreach (var r in _ring)
            {
                if (r.ZurueckBis >= 0 || Welt.Takt < r.SperreBis) return;
                int platz = PlatzHinten(r);
                if (platz > beste || platz == beste && wer != null && r.Nummer > wer.Nummer) (beste, wer) = (platz, r);
            }
            if (wer != null && beste >= 3)
            {
                Welt.Zaehler.Zurueckgesetzt++;
                wer.ZurueckBis = Math.Max(0, wer.Schritt - Math.Min(beste, wer.Zufall.Zwischen(10, 26)));
                wer.Tempo = 0;
                return;
            }
            // Hinter allen ist es zu: Dann muss zuerst der Letzte einer Reihe Platz machen. Die kürzeste Reihe ist dran.
            Fahrzeug? letzter = null;
            int kette = 15;
            foreach (var r in _ring)
            {
                var h = r;
                for (int tiefe = 0; tiefe < kette; tiefe++)
                {
                    int platz = PlatzHinten(h);
                    if (platz >= 4 && tiefe > 0) { (letzter, kette) = (h, tiefe); break; }
                    if (_dahinter < 0) break;
                    h = Welt.Nummer(_dahinter);
                    if (h == null || !h.Faehrt || h.Tempo > 0 || h.ZurueckBis >= 0) break;
                }
            }
            if (letzter != null)
            {
                Welt.Zaehler.Zurueckgesetzt++;
                letzter.ZurueckBis = Math.Max(0, letzter.Schritt - Math.Min(PlatzHinten(letzter), 24));
                letzter.Tempo = 0;
                return;
            }
        }
        if (seit < 12 || Welt.Takt < f.UmwegUm) return;
        f.UmwegUm = Welt.Takt + Math.Clamp(seit / 2, 20, 240);
        if (NeueLinie(f)) { Welt.Zaehler.Ausgewichen++; return; }
        // Geht auch das nicht, erst einmal Abstand gewinnen
        if (seit > 40 && PlatzHinten(f) is >= 5 and var hinten)
        {
            Welt.Zaehler.Zurueckgesetzt++;
            f.ZurueckBis = Math.Max(0, f.Schritt - Math.Min(hinten, f.Zufall.Zwischen(8, 22)));
        }
    }

    /// <summary>Folgt der Kette „wer steht vor wem“. Wahr, wenn sie bei f wieder ankommt.</summary>
    private bool Kreis(Fahrzeug f)
    {
        _ring.Clear();
        var g = f;
        for (int i = 0; i < 24; i++)
        {
            _ring.Add(g);
            if (!g.Faehrt || g.BlockiertVon < 0 || g.Tempo > 0) return false;
            g = Welt.Nummer(g.BlockiertVon);
            if (g == null) return false;
            if (g == f) return true;
        }
        return false;
    }

    /// <summary>Wie viele Schritte hinter dem Fahrzeug sind auf der eigenen Spur frei? Höchstens 26.</summary>
    private int PlatzHinten(Fahrzeug f)
    {
        var w = f.Weg!;
        var nach = w.NachRaus;
        int ich = f.Nummer + 1, bei = f.HintenBei;
        _dahinter = -1;
        for (int s = f.Schritt - 1; s >= 0 && f.Schritt - s <= 26; s--)
        {
            // Über einen Richtungswechsel hinweg wird nicht zurückgesetzt
            if (w.Zurueck[s] != w.Zurueck[f.Schritt]) return f.Schritt - 1 - s;
            for (; bei > 0 && w.Raus[nach[bei - 1]] >= s; bei--)
                if (_wem[w.Zellen[nach[bei - 1]]] is var wer && wer != 0 && wer != ich) { _dahinter = wer - 1; return f.Schritt - 1 - s; }
        }
        return Math.Min(26, f.Schritt);
    }

    private int _dahinter;

    private bool NeueLinie(Fahrzeug f, Fahrzeug? entgegen = null)
    {
        _stehende.Clear();
        foreach (var g in Welt.Fahrzeuge)
        {
            // Wer auf einem Platz steht, ist über den Platz schon berücksichtigt
            if (g == f || !g.Faehrt || g.Tempo > 0 && g != entgegen) continue;
            long dx = g.Lage.X - f.Lage.X, dy = g.Lage.Y - f.Lage.Y;
            if (dx * dx + dy * dy > 70_000L * 70_000) continue;
            foreach (var t in g.Art.Teile)
            {
                int r = t.Anhaenger ? g.Lage.Hinten : g.Lage.Richtung, m = (t.Vorn + t.Hinten) / 2;
                _stehende.Add(new Rechteck(g.Lage.X + Zahl.Mal(m, Zahl.Cos(r)), g.Lage.Y + Zahl.Mal(m, Zahl.Sin(r)), r, (t.Vorn - t.Hinten) / 2, t.Halb, "steht"));
            }
        }
        if (entgegen != null)
            for (int s = entgegen.Schritt + 6; s <= Math.Min(entgegen.Weg!.Schritte, entgegen.Schritt + 24); s += 6)
            {
                var l = entgegen.Weg.Lagen[s];
                _stehende.Add(new Rechteck(l.X, l.Y, l.Richtung, 3000, entgegen.Art.Teile[^1].Halb, "kommt"));
            }
        var w = Welt.Wege.Umweg(f.Art, f.Lage, f.Ort, Welt.Besetzt, _stehende, 8_000);
        if (w == null) return false;
        // Die neue Linie darf nicht über Plätze führen, auf denen jemand steht
        var fremd = Welt.Besetzt;
        if (Welt.Flaeche.Plaetze[f.Ort].Art != Platzart.Ausfahrt) fremd.Loesche(f.Ort);
        return !w.Beruehrt.Trifft(fremd) && Wechsle(f, w, null);
    }

    public override void Zustand(ref Pruefsumme p)
    {
        long summe = 0;
        for (int z = 0; z < _wem.Length; z++) if (_wem[z] != 0) summe = unchecked(summe * 31 + _wem[z] * 1_000_003L + z);
        p.Wert(summe);
        foreach (var f in Welt.Fahrzeuge)
        {
            p.Wert(f.Vorn * 65536L + f.BlockiertVon);
            p.Wert(f.SperreBis);
            p.Wert(f.ZurueckBis);
            p.Wert(f.HaltVor);
        }
    }
}
