using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Portsim.Labor.Bauen;

namespace Portsim.Labor.Bild;

/// <summary>Eine Zahl am Boden: Winkel, Länge, Halbmesser. Die Oberfläche schreibt sie an diese Stelle.</summary>
/// <param name="Art">0 hell, 1 grün (genau rechtwinklig), 2 gelb (krummer Winkel), 3 blau (Länge und Zahl der Plätze).</param>
public readonly record struct Bodenmass(Vector3 Ort, string Text, int Art);

/// <summary>Das Straßenwerkzeug: Gerade, Bogen, freie Kurve, dazu alles, was beim Ziehen am Boden steht.</summary>
public partial class Werkzeug
{
    /// <summary>Welche Hilfen eingeschaltet sind. Umschalt setzt sie aus, solange die Taste gedrückt ist.</summary>
    public Hilfe Hilfen { get; private set; } = Hilfe.Alle;
    /// <summary>Abstand der Hilfslinie „parallel“, von Straßenmitte zu Straßenmitte.</summary>
    public int ParallelAbstand { get; private set; } = 40_000;
    /// <summary>Winkel, Längen und Halbmesser, die gerade am Boden stehen.</summary>
    public readonly List<Bodenmass> Masse = new();

    private Fang? _fangJetzt, _fangDavor;
    /// <summary>Woran der Zeiger gerade eingerastet ist, als eine Zeile. Für die Aufnahme der Abläufe.</summary>
    public string Fangbericht => _fangJetzt is { } f
        ? $"{f.Art} bei {f.Ort.X / 1000.0:0.###} {f.Ort.Y / 1000.0:0.###}, Wort „{f.Wort}“, Winkel {(f.Winkel is { } w ? $"{w.Grad:0.##} Grad zu {w.Zu}{(w.Glatt ? ", glatt" : "")}" : "keiner")}"
        : "nichts";
    private string _bezugName = "der Straße";

    public void Schalte(Hilfe hilfe) { Hilfen ^= hilfe; _schmutzig = true; Stand++; }
    public void Schalte(Hilfe hilfe, bool an) { Hilfen = an ? Hilfen | hilfe : Hilfen & ~hilfe; _schmutzig = true; Stand++; }
    public void SetzeParallel(int mm) { ParallelAbstand = Math.Clamp(mm, 10_000, 200_000); _schmutzig = true; Stand++; }

    private Hilfe Wirksam => OhneRaster ? Hilfe.Keine : Hilfen;

    private Fang Frage(Fangfrage f)
    {
        f.Roh = _roh;
        f.JePixel = JePixel;
        f.Hilfen = Wirksam;
        f.Typ = Typ;
        f.ParallelAbstand = ParallelAbstand;
        f.Eigene = _punkte;
        f.Gehalten = _fangDavor;
        if (Frei) f.Ziele = false;
        var fang = Einrasten.Suche(Bau.Jetzt, f);
        _fangJetzt = fang;
        _fang = fang.Art != Zielart.Frei ? fang.Ort : null;
        return fang;
    }

    /// <summary>Wozu Winkel gemessen werden: zuerst die Straße am Anfang oder das vorige Stück, dann Kai und Lager in der Nähe.</summary>
    private List<Bezug> Bezuege(P bei, bool mitHaupt)
    {
        var liste = new List<Bezug>();
        if (mitHaupt && _bezug is { } b) liste.Add(new Bezug(b.X, b.Y, _bezugName, true));
        var z = Bau.Jetzt;
        (int D, Vector2 R, string Name) kai = (150_000, default, ""), lager = (80_000, default, ""), strasse = (80_000, default, "");
        foreach (var k in z.Kais.Values)
            for (int i = 0; i + 1 < k.Punkte.Length; i++)
            {
                int d = Zahl.AbstandZurStrecke(k.Punkte[i], k.Punkte[i + 1], bei);
                if (d < kai.D && k.Punkte[i] != k.Punkte[i + 1]) kai = (d, (D(k.Punkte[i + 1]) - D(k.Punkte[i])).Normalized(), z.Name(k.Id));
            }
        foreach (var r in z.Rechtecke.Values)
        {
            int d = Zahl.Enthaelt(r.Ecken, bei) ? 0 : Zahl.AbstandZumRand(r.Ecken, bei);
            if (d < lager.D) lager = (d, new Vector2(r.Richtung.X, r.Richtung.Y).Normalized(), z.Name(r.Id));
        }
        if (liste.Count == 0)
            foreach (var s in z.Stuecke.Values)
            {
                if (!Rahmen.Um(Inhalt.Linie(s, z)).Weiter(strasse.D).Enthaelt(bei)) continue;
                Inhalt.Naechster(s, z, bei, out int t, out int d);
                if (d < strasse.D) { var r = s.Form.Richtung(t); strasse = (d, new Vector2(r.X, r.Y).Normalized(), "der Straße"); }
            }
        foreach (var (_, r, name) in new[] { strasse, kai, lager })
            if (name.Length > 0 && !liste.Any(o => Mathf.Abs(new Vector2((float)o.X, (float)o.Y).Cross(r)) < 0.004f || Mathf.Abs(new Vector2((float)o.X, (float)o.Y).Dot(r)) < 0.004f))
                liste.Add(new Bezug(r.X, r.Y, name, false));
        return liste;
    }

    private Bogen? _strassenform;

    private void StelleStrasse(List<P> versuch, ref float versuchBreite)
    {
        _strassenform = null;
        if (_punkte.Count == 0)
        {
            _ziel = Frage(new Fangfrage { Bezuege = Bezuege(_roh, false) }).Ort;
            Anleitung = Form switch
            {
                Strassenform.Bogen => "Bogen: Klick setzt den Anfang. Danach der Richtungspunkt, dann das Ende.",
                Strassenform.Kurve => "Freie Kurve: Klick setzt den Anfang. Jeder weitere Klick baut ein Stück an.",
                _ => "Gerade: Klick setzt den Anfang. Auf einer Straße schließt sie dort an.",
            };
            return;
        }
        P anfang = _punkte[0];
        Bogen? form = null;
        switch (Form)
        {
            case Strassenform.Bogen when _punkte.Count == 1:
            {
                // Der Richtungspunkt ist kein Ziel: Er sagt nur, wohin die Straße am Anfang zeigt
                _ziel = Frage(new Fangfrage { Von = anfang, Bezuege = Bezuege(anfang, true), Ziele = false }).Ort;
                Anleitung = "Bogen: Klick setzt den Richtungspunkt. Dorthin zeigt die Straße am Anfang.";
                versuch.Add(anfang);
                versuch.Add(_ziel);
                versuchBreite = 0.5f;
                return;
            }
            case Strassenform.Bogen:
            {
                P leit = _punkte[1];
                Vector2 schenkel = (D(leit) - D(anfang)).Normalized();
                var fang = Frage(new Fangfrage { Von = leit, Bezuege = [new Bezug(schenkel.X, schenkel.Y, "dem ersten Schenkel", true)], GleicheLaenge = anfang.Bis(leit) });
                _ziel = fang.Ort;
                Anleitung = "Bogen: Klick setzt das Ende. Rechtsklick nimmt den Richtungspunkt zurück.";
                // Die Maus ruht noch auf dem Richtungspunkt: Ein Bogen ohne Länge ist nichts, was man zeigen müsste
                if (_ziel == leit || _nachKlick) return;
                // Liegt das Ende in Verlängerung des ersten Schenkels, ist es eine Gerade
                bool gerade = Mathf.Abs((D(_ziel) - D(leit)).Normalized().Cross(schenkel)) < 0.002f && (D(_ziel) - D(leit)).Dot(schenkel) > 0;
                form = gerade ? Bogen.Strecke(anfang, _ziel) : new Bogen(anfang, leit, _ziel, false);
                break;
            }
            case Strassenform.Kurve when _tangente is { } t:
            {
                _ziel = Frage(new Fangfrage { Von = anfang, Bezuege = [new Bezug(t.X, t.Y, _bezugName, true)], Sehne = true }).Ort;
                Anleitung = "Freie Kurve: Klick baut das nächste Stück glatt an. Rechtsklick hört auf.";
                form = Strassenbogen(anfang, _ziel);
                break;
            }
            default:
                _ziel = Frage(new Fangfrage { Von = anfang, Bezuege = Bezuege(anfang, true) }).Ort;
                Anleitung = Form == Strassenform.Kurve
                    ? "Freie Kurve: Klick setzt das Ende des ersten Stücks. Jeder weitere Klick baut glatt an."
                    : "Gerade: Klick setzt das Ende, die Straße geht von dort weiter. Rechtsklick hört auf.";
                if (_ziel != anfang) form = Bogen.Strecke(anfang, _ziel);
                break;
        }
        if (form is not { } f) return;
        _strassenform = f;
        _befehl = Befehl.Strasse(Typ, f);
        for (int i = 0; i <= 24; i++) versuch.Add(f.Bei(Bogen.Ganz / 24 * i));
        versuchBreite = Stueck.Breite(Typ) / 1000f;
    }

    /// <summary>Die Form der freien Kurve: glatt an die Richtung des vorigen Stücks.</summary>
    private Bogen? Strassenbogen(P von, P nach)
    {
        if (von == nach) return null;
        if (_tangente is not { } t) return Bogen.Strecke(von, nach);
        Vector2 weg = D(nach) - D(von);
        float vor = weg.Dot(t), quer = Mathf.Abs(weg.Cross(t));
        if (quer < 300 && vor > 0) return Bogen.Strecke(von, nach);
        // Der Leitpunkt liegt auf der Tangente, gleich weit von Anfang und Ende. Liegt das Ziel hinter dem Anfang, wird der Bogen weit.
        float l = vor > weg.Length() * 0.08f ? weg.LengthSquared() / (2 * vor) : weg.Length() * 6;
        return new Bogen(von, Mm(D(von) + t * Mathf.Min(l, weg.Length() * 6)), nach, false);
    }

    private void KlickeStrasse()
    {
        if (_punkte.Count == 0)
        {
            _punkte.Add(_ziel);
            Strassenanfang(_ziel);
            return;
        }
        if (Form == Strassenform.Bogen && _punkte.Count == 1)
        {
            if (_ziel.Bis(_punkte[0]) >= 2_000) _punkte.Add(_ziel);
            return;
        }
        if (_befehl == null) return;
        if (_strassenform is not { } form) return;
        var plan = _plan;
        P ende = _ziel;
        if (!Gib()) return;
        // Die Straße geht vom Ende weiter, außer sie hat dort angeschlossen
        bool angeschlossen = plan != null && plan.Anschluesse.Any(p => p.Bis(ende) < 3_000);
        _punkte.Clear();
        _tangente = _bezug = null;
        if (angeschlossen) return;
        _punkte.Add(ende);
        var r = form.Richtung(Bogen.Ganz);
        _tangente = _bezug = new Vector2(r.X, r.Y).Normalized();
        _bezugName = "dem vorigen Stück";
    }

    // ------------------------------------------------------------------ Was beim Ziehen am Boden steht

    private Vector3 Am(P p, float hoch = 0.4f) => Lage.V(p, Ueber(p) + hoch);

    private static string Gradzahl(double grad, out bool glatt)
    {
        double rund = Math.Round(grad / 15) * 15;
        glatt = Math.Abs(grad - rund) < 0.05;
        return glatt ? $"{rund:0}°" : $"{grad:0.0}°".Replace('.', ',');
    }

    /// <summary>Ein Winkel am Boden: zwei kurze Schenkel, dazwischen der Bogen und die Zahl. Bei genau 90 Grad ein grünes Quadrat statt des Bogens.</summary>
    private void Winkelbild(P scheitel, Vector2 a, Vector2 b, double grad, float mass, string zusatz = "")
    {
        if (grad < 0.5) return;
        string zahl = Gradzahl(grad, out bool glatt);
        bool recht = glatt && Math.Abs(grad - 90) < 0.05;
        float r = Mathf.Clamp(7f * mass, 5f, 60f) * 1000, dick = 0.16f * Mathf.Max(1, mass);
        var netz = N(recht ? "recht" : glatt ? "mass" : "krumm");
        Vector2 s = D(scheitel);
        if (recht)
        {
            float k = r * 0.62f;
            Strich(netz, [Mm(s + a * k), Mm(s + (a + b) * k), Mm(s + b * k)], dick);
        }
        else
        {
            float von = a.Angle(), um = a.AngleTo(b);
            var punkte = new List<P>();
            int teile = Mathf.Max(4, Mathf.CeilToInt(Mathf.Abs(um) / 0.12f));
            for (int i = 0; i <= teile; i++) punkte.Add(Mm(s + Vector2.FromAngle(von + um * i / teile) * r));
            Strich(netz, punkte, dick);
        }
        Vector2 mitte = (a + b).LengthSquared() > 0.01f ? (a + b).Normalized() : new Vector2(-a.Y, a.X);
        Masse.Add(new Bodenmass(Am(Mm(s + mitte * r * (recht ? 1.25f : 1.45f))), zahl + zusatz, recht ? 1 : glatt ? 0 : 2));
    }

    /// <summary>Der kleinste Halbmesser eines Bogens in Metern.</summary>
    private static double Halbmesser(Bogen form)
    {
        if (form.Gerade) return 0;
        double x0 = form.Von.X, y0 = form.Von.Y, x1 = form.Mitte.X, y1 = form.Mitte.Y, x2 = form.Nach.X, y2 = form.Nach.Y;
        double ax = 2 * (x2 - 2 * x1 + x0), ay = 2 * (y2 - 2 * y1 + y0), kleinster = double.MaxValue;
        for (int i = 0; i <= 48; i++)
        {
            double t = i / 48.0, dx = 2 * (1 - t) * (x1 - x0) + 2 * t * (x2 - x1), dy = 2 * (1 - t) * (y1 - y0) + 2 * t * (y2 - y1);
            double kreuz = Math.Abs(dx * ay - dy * ax);
            if (kreuz > 1e-6) kleinster = Math.Min(kleinster, Math.Pow(dx * dx + dy * dy, 1.5) / kreuz);
        }
        return kleinster == double.MaxValue ? 0 : kleinster / 1000;
    }

    /// <summary>Hilfslinien, Rasterpunkte, Winkel und Längen des aktuellen Zuges.</summary>
    /// <summary>Die Hilfslinien des letzten Fangs: kräftig die, an der der Zeiger einrastet, die übrigen blass.</summary>
    private void ZeichneHilfslinien(Fang fang, float mass, bool ohneWinkel = false)
    {
        float weiter = 10_000 * Mathf.Max(1, mass);
        foreach (var h in fang.Linien)
        {
            if (h.Von == h.Nach || (ohneWinkel && h.Art is "Winkel")) continue;
            // Eine Hilfslinie läuft über den Punkt hinaus, damit sie als Linie zu lesen ist
            Vector2 r = (D(h.Nach) - D(h.Von)).Normalized();
            P bis = h.Art is "Winkel" ? h.Nach : Mm(D(h.Nach) + r * weiter);
            Strich(N(h.Stark ? "stark" : "blass"), [h.Von, bis], (h.Stark ? 0.16f : 0.09f) * Mathf.Max(1, mass));
            if (h.Stark && h.Art is not "Winkel") Ring(N("stark"), h.Von, 0.5f * mass);
        }
    }

    /// <summary>Beim Verschieben eines Straßenendes: das andere Ende der Straße. Von dort aus werden Winkel und Länge gemessen.</summary>
    private P? _endeVon;

    /// <summary>
    /// Der Knoten ist das freie Ende genau einer geraden Straße. Dann lässt er sich führen wie das Ende einer Straße, die gerade gezogen wird:
    /// Zurück kommen das andere Ende und die Richtungen, zu denen dort Winkel gemessen werden.
    /// </summary>
    private (P Ort, List<Bezug> Bezuege)? Strassenende(Zustand z, Knoten k)
    {
        var an = z.AnKnoten(k.Id);
        if (an.Count != 1 || !an[0].Form.Gerade) return null;
        var s = an[0];
        var fern = z.Knoten[s.Von == k.Id ? s.Nach : s.Von];
        // Die Straße, an der das andere Ende hängt, gibt die Richtung vor
        _bezug = null;
        _bezugName = "der Straße";
        foreach (var o in z.AnKnoten(fern.Id))
        {
            if (o.Id == s.Id) continue;
            var weg = Inhalt.Weg(o, fern.Id);
            _bezug = new Vector2(weg.X, weg.Y).Normalized();
            break;
        }
        return (fern.Ort, Bezuege(fern.Ort, _bezug != null));
    }

    /// <summary>Hilfslinien, Winkel und Länge, während ein Straßenende an der Maus hängt.</summary>
    private void ZeichneEndhilfen(Fang fang, P von, float mass)
    {
        ZeichneHilfslinien(fang, mass);
        if (von == _ziel) return;
        if (Wirksam.HasFlag(Hilfe.Raster))
        {
            Vector2 r = (D(_ziel) - D(von)).Normalized();
            int lang = von.Bis(_ziel), punkte = Math.Min(60, lang / Einrasten.Rasterschritt + 2);
            for (int i = 1; i <= punkte; i++)
            {
                bool hier = fang.AufRaster && Math.Abs(i * Einrasten.Rasterschritt - lang) < 100;
                Ring(N(hier ? "stark" : "raster"), Mm(D(von) + r * i * Einrasten.Rasterschritt), (hier ? 0.42f : i % 5 == 0 ? 0.30f : 0.20f) * mass);
            }
        }
        if (fang.Winkel is { } w)
        {
            Vector2 a = new((float)w.BezugX, (float)w.BezugY), b = new((float)w.NachX, (float)w.NachY);
            if (a.Dot(b) < 0 && w.Grad > 90.05) { a = -a; w = w with { Grad = 180 - w.Grad }; }
            if (w.Grad is > 0.5 and < 179.5)
            {
                Strich(N("blass"), [w.Scheitel, Mm(D(w.Scheitel) + a * Mathf.Clamp(7f * mass, 5f, 60f) * 1300)], 0.09f * Mathf.Max(1, mass));
                Winkelbild(w.Scheitel, a, b, w.Grad, mass, w.Zu.Length > 0 && !w.Zu.StartsWith("de") ? " zu " + w.Zu : "");
            }
        }
        var quer = (_ziel - von).Links.Auf(Stueck.Breite(Typ) / 2 + (int)(2_500 * Mathf.Max(1, mass)));
        Masse.Add(new Bodenmass(Am(von + (_ziel - von).Bruch(1, 2) + quer), Inhalt.Meter(von.Bis(_ziel)) + " m", 0));
    }

    /// <summary>Beim Aufziehen einer Fläche: Hilfslinien, der Winkel der Vorderkante und am Boden, wie viel hineinpasst.</summary>
    private void ZeichneFlaechenhilfen(float mass)
    {
        if (_fangJetzt is { } fang)
        {
            ZeichneHilfslinien(fang, mass);
            if (_punkte.Count == 1 && fang.Winkel is { } w)
            {
                Vector2 a = new((float)w.BezugX, (float)w.BezugY), b = new((float)w.NachX, (float)w.NachY);
                if (a.Dot(b) < 0 && w.Grad > 90.05) { a = -a; w = w with { Grad = 180 - w.Grad }; }
                if (w.Grad is > 0.5 and < 179.5)
                {
                    Strich(N("blass"), [w.Scheitel, Mm(D(w.Scheitel) + a * Mathf.Clamp(7f * mass, 5f, 60f) * 1300)], 0.09f * Mathf.Max(1, mass));
                    Winkelbild(w.Scheitel, a, b, w.Grad, mass, w.Zu.Length > 0 ? " zu " + w.Zu : "");
                }
                else if (w.Glatt && w.Zu.Length > 0) Masse.Add(new Bodenmass(Am(Mm((D(_punkte[0]) + D(_ziel)) / 2)), "parallel zu " + w.Zu, 1));
            }
        }
        if (_flaechenzahl is { } zahl) Masse.Add(new Bodenmass(Am(zahl.Ort), zahl.Text, 3));
    }

    /// <summary>Was in die Fläche passt, die gerade aufgezogen wird, und wo es am Boden steht.</summary>
    private (P Ort, string Text)? _flaechenzahl;

    /// <summary>
    /// Die Tiefe, bei der sich in einem Lager oder auf einem Parkplatz etwas ändert: Zwischen zwei Stufen käme nur leerer Rand dazu.
    /// Gewählt wird die nähere von beiden: so viel Tiefe, wie die Reihen gerade brauchen, oder so viel, dass eine mehr hineinpasst.
    /// </summary>
    private static int Reihentiefe(Rechteckart art, Parkzweck zweck, int laenge, int tiefe)
    {
        int Reihen(int t) { var e = Inhalt.Teile(art, laenge, t, zweck); return e.Reihen * 100 + e.Gassen.Count; }
        int jetzt = Reihen(tiefe);
        if (jetzt == 0) return tiefe;
        int knapp = tiefe, mehr = 0;
        while (knapp - 100 > 0 && Reihen(knapp - 100) == jetzt) knapp -= 100;
        for (int t = tiefe + 100; t <= tiefe + 18_000 && mehr == 0; t += 100) if (Reihen(t) != jetzt && Inhalt.Teile(art, laenge, t, zweck).Reihen > jetzt / 100) mehr = t;
        return mehr != 0 && mehr - tiefe < tiefe - knapp ? mehr : knapp;
    }

    private void ZeichneStrassenhilfen(float mass)
    {
        if (_fangJetzt is not { } fang) return;
        // Bei der freien Kurve stehen die beiden Richtungen da. Die Sehne, an der der Winkel einrastet, wäre nur eine Linie mehr
        ZeichneHilfslinien(fang, mass, Form == Strassenform.Kurve && _tangente != null);
        if (_punkte.Count == 0) return;

        // Die aktive Linie: vom letzten festen Punkt zum Zeiger. Darauf liegen die Rasterpunkte
        P von = Form == Strassenform.Bogen && _punkte.Count == 2 ? _punkte[1] : _punkte[0];
        bool geradeLinie = Form != Strassenform.Kurve || _tangente == null;
        if (geradeLinie && von != _ziel && Wirksam.HasFlag(Hilfe.Raster))
        {
            Vector2 r = (D(_ziel) - D(von)).Normalized();
            int lang = von.Bis(_ziel), punkte = Math.Min(60, lang / Einrasten.Rasterschritt + 2);
            for (int i = 1; i <= punkte; i++)
            {
                P p = Mm(D(von) + r * i * Einrasten.Rasterschritt);
                bool hier = fang.AufRaster && Math.Abs(i * Einrasten.Rasterschritt - lang) < 100;
                Ring(N(hier ? "stark" : "raster"), p, (hier ? 0.42f : i % 5 == 0 ? 0.30f : 0.20f) * mass);
            }
        }
        // Beim Bogen stehen beide Schenkel da, sobald der Richtungspunkt gesetzt ist, und der Winkel dazwischen
        if (Form == Strassenform.Bogen && _punkte.Count == 2)
        {
            Strich(N("mass"), [_punkte[0], _punkte[1]], 0.10f * Mathf.Max(1, mass));
            if (_punkte[1] != _ziel) Strich(N("mass"), [_punkte[1], _ziel], 0.10f * Mathf.Max(1, mass));
        }
        // Bei der freien Kurve: die bisherige Richtung, die neue am Ende, und am Schnittpunkt der beiden, um wie viel die Straße dreht
        if (Form == Strassenform.Kurve && _tangente is { } bisher && _strassenform is { Gerade: false } kurve && (_plan == null || _plan.Geht))
        {
            P leit = kurve.Mitte;
            Vector2 neu = (D(_ziel) - D(leit)).Normalized();
            double dreht = Mathf.RadToDeg(Mathf.Abs(bisher.AngleTo(neu)));
            if (fang.Winkel is { } gefangen && Math.Abs(gefangen.Grad - dreht) < 0.3) dreht = gefangen.Grad;
            float duenn = 0.10f * Mathf.Max(1, mass);
            Strich(N("mass"), [kurve.Von, leit], duenn);
            Strich(N("mass"), [leit, _ziel], duenn);
            Strich(N("blass"), [leit, Mm(D(leit) + bisher * Mathf.Clamp(7f * mass, 5f, 60f) * 1300)], 0.09f * Mathf.Max(1, mass));
            Winkelbild(leit, bisher, neu, dreht, mass, " Drehung");
        }
        // Der Winkel zur Bezugsrichtung. Steht an derselben Stelle schon der Winkel einer Kreuzung, dann nur der
        if (fang.Winkel is { } w && geradeLinie && !_nachKlick && !_kreuzungen.Any(k => k.Bis(w.Scheitel) < 3_000))
        {
            Vector2 a = new((float)w.BezugX, (float)w.BezugY), b = new((float)w.NachX, (float)w.NachY);
            // Der Winkel steht auf der Seite, auf der er kleiner ist
            if (Form == Strassenform.Bogen && _punkte.Count == 2) a = -a;
            else if (a.Dot(b) < 0 && w.Grad > 90.05) { a = -a; w = w with { Grad = 180 - w.Grad }; }
            double grad = Form == Strassenform.Bogen && _punkte.Count == 2 ? 180 - w.Grad : w.Grad;
            if (grad is > 0.5 and < 179.5)
            {
                Strich(N("blass"), [w.Scheitel, Mm(D(w.Scheitel) + a * Mathf.Clamp(7f * mass, 5f, 60f) * 1300)], 0.09f * Mathf.Max(1, mass));
                Winkelbild(w.Scheitel, a, b, grad, mass, w.Zu.Length > 0 && !w.Zu.StartsWith("de") ? " zu " + w.Zu : "");
            }
        }
        // Länge und Halbmesser an der Mitte der neuen Straße
        if (_strassenform is { } form && (_plan == null || _plan.Geht))
        {
            P mitte = form.Bei(Bogen.Ganz / 2);
            var quer = form.Richtung(Bogen.Ganz / 2).Links.Auf(Stueck.Breite(Typ) / 2 + (int)(2_500 * Mathf.Max(1, mass)));
            string text = Inhalt.Meter(form.Laenge) + " m";
            if (!form.Gerade)
            {
                double halb = Halbmesser(form);
                text += $" · R {halb:0} m";
            }
            Masse.Add(new Bodenmass(Am(mitte + quer), text, 3));
        }
    }

    private readonly List<P> _kreuzungen = new();

    /// <summary>An jeder Kreuzung, die der Klick baut, steht der Winkel: zwischen der neuen Straße und dem Arm, der ihr am nächsten liegt.</summary>
    private void Kreuzungswinkel(Plan plan, float mass)
    {
        var davor = plan.Davor;
        var danach = plan.Danach!;
        var alt = davor.Stuecke.Values.Select(s => s.Kurve).ToHashSet();
        var neue = plan.Neu.Select(danach.Finde).OfType<Stueck>().Where(s => !alt.Contains(s.Kurve)).ToList();
        foreach (int k in neue.SelectMany(s => new[] { s.Von, s.Nach }).Distinct())
        {
            var an = danach.AnKnoten(k);
            var eigen = an.FirstOrDefault(neue.Contains);
            var andere = an.Where(s => !neue.Contains(s)).ToList();
            if (eigen == null || andere.Count == 0) continue;
            P ort = danach.Knoten[k].Ort;
            P w = Inhalt.Weg(eigen, k);
            Vector2 e = new Vector2(w.X, w.Y).Normalized();
            Vector2 bester = default;
            float kleinster = float.MaxValue;
            foreach (var o in andere)
            {
                P wo = Inhalt.Weg(o, k);
                Vector2 r = new Vector2(wo.X, wo.Y).Normalized();
                float winkel = Mathf.Abs(e.AngleTo(r));
                if (winkel < kleinster) { kleinster = winkel; bester = r; }
            }
            double grad = Mathf.RadToDeg(kleinster);
            _kreuzungen.Add(ort);
            if (an.Count == 2)
            {
                // Zwei Enden treffen sich: Gezeigt wird der Knick, und nur, wenn es einen gibt
                if (180 - grad < 0.5) continue;
                Winkelbild(ort, e, -bester, 180 - grad, mass, " Knick");
                continue;
            }
            Winkelbild(ort, e, bester, grad, mass);
        }
    }

    /// <summary>Pipette: Das Werkzeug wird zu dem, worauf der Zeiger zeigt, mit dessen Art.</summary>
    public void Pipette()
    {
        var z = Bau.Jetzt;
        switch (z.Finde(Unter(z, _roh)))
        {
            case Stueck s: Waehle(Werkzeugart.Strasse); Setze(s.Typ); break;
            case Knoten k when z.AnKnoten(k.Id).Count > 0: Waehle(Werkzeugart.Strasse); Setze(z.AnKnoten(k.Id)[0].Typ); break;
            case Rechteck { Art: Rechteckart.Containerlager }: Waehle(Werkzeugart.Lager); break;
            case Rechteck { Art: Rechteckart.Halde }: Waehle(Werkzeugart.Halde); break;
            case Rechteck r: Waehle(Werkzeugart.Parkplatz); Setze(r.Zweck); break;
            case Stellflaeche f: Waehle(f.Art == Stellart.Streifen ? Werkzeugart.Parkstreifen : Werkzeugart.Abstellflaeche); Setze(f.Zweck); break;
            case Kran k: Waehle(k.Art == Kranart.Mobilkran ? Werkzeugart.Mobilkran : Werkzeugart.Greiferkran); break;
            case Kai: Waehle(Werkzeugart.Kai); break;
            case Terminal: Waehle(Werkzeugart.Terminal); break;
            default: _haupt.Oberflaeche.Melde("Pipette: Zeig auf ein Bauwerk, dann wird sein Werkzeug gewählt.", false); break;
        }
    }
}
