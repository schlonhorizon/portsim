using System;
using System.Collections.Generic;

namespace Portsim.Simulation;

/// <summary>
/// Schüttgut: Der Kran leert den Laderaum mit dem Greifer auf eine Halde, von dort belädt der Radlader die Kipper.
/// Jede Bewegung läuft durch <see cref="Verschiebe"/>. Dort steht für jede Lieferung, wo wie viel davon liegt.
/// </summary>
public sealed partial class Hafen
{
    private const int LaderVoraus = 45_000;    // so viele ms vor der Ankunft eines Kippers nimmt der Radlader schon die erste Schaufel
    private const int Griffbreite = 2, Grifftiefe = 3; // Felder, die er mit einer Schaufel erreicht
    private const int Kruemel = 300;           // kg je Feld, für die er nicht extra hinfährt

    private readonly List<Lieferung> _lieferungen = new(); // die älteste zuerst
    private readonly List<Halde> _halden = new();
    private readonly List<Radlader> _lader = new();
    private int _letzteLieferung;
    private long _mengeGebracht, _mengeAbgeholt;

    public IReadOnlyList<Lieferung> Lieferungen => _lieferungen;
    public IReadOnlyList<Halde> Halden => _halden;
    public IReadOnlyList<Radlader> Radlader => _lader;
    /// <summary>Schüttgut in kg, das auf die Karte gekommen ist.</summary>
    public long MengeGebracht => _mengeGebracht;
    /// <summary>Schüttgut in kg, das die Karte verlassen hat.</summary>
    public long MengeAbgeholt => _mengeAbgeholt;

    /// <summary>Zu jeder Halde gehört ein Radlader. Er rechnet in ihrem Koordinatenkreuz.</summary>
    private Radlader NeuerRadlader(Hafenplan plan, int nr)
    {
        var p = plan.Halden[nr];
        var s = plan.Netz.Spuren[p.Haltebuchten[0]];
        int x = p.Achse.Hier(s.Linie.Ort(s.Neben!.Halt - _v.Arten[_v.Kipper].Mitte)).X;
        return new Radlader { _nr = nr, _x = x, _y = p.LadeY, _zielX = x, _zielY = p.LadeY, _grund = (int)Grund.KeineArbeit };
    }

    private void NeueLieferung(int schiff, Ort ort, int halter, int kg)
    {
        var l = new Lieferung { _id = ++_letzteLieferung, _schiff = schiff, _menge = kg };
        l._teile.Add(new Lieferung.Teil { _ort = (int)ort, _halter = halter, _kg = kg });
        _lieferungen.Add(l);
        _mengeGebracht += kg;
    }

    /// <summary>
    /// Bringt so viele kg von einem Ort zum anderen. Liegt dort mehr als eine Lieferung, geht die ältere zuerst.
    /// Mehr, als da ist, lässt sich nicht bewegen. Ist alles weg, ist die Lieferung erledigt.
    /// </summary>
    private void Verschiebe(Ort von, int halter, Ort nach, int nachHalter, int kg)
    {
        for (int n = 0; n < _lieferungen.Count && kg > 0; n++)
        {
            var l = _lieferungen[n];
            if (l.Finde(von, halter) is not { } t) continue;
            int teil = Math.Min(kg, t._kg);
            kg -= teil;
            t._kg -= teil;
            if (t._kg == 0) l._teile.Remove(t);
            if (nach == Ort.Weg)
            {
                l._weg += teil;
                _mengeAbgeholt += teil;
                if (l._weg == l._menge) _lieferungen.RemoveAt(n--);
            }
            else if (l.Finde(nach, nachHalter) is { } dort) dort._kg += teil;
            else l._teile.Add(new Lieferung.Teil { _ort = (int)nach, _halter = nachHalter, _kg = teil });
        }
        if (kg > 0) throw new InvalidOperationException($"{kg} kg fehlen an {von} {halter}");
    }

    // ------------------------------------------------------- Schiff und Kran

    private void BeladeMitSchuettgut(Schiff s, Linienverkehr plan, Zufall zufall)
    {
        s._menge = zufall.Zwischen(plan.MengeVon, plan.MengeBis);
        NeueLieferung(s._id, Ort.Schiff, s._id, s._menge);
    }

    /// <summary>Oberfläche des Schüttguts im Laderaum über Wasser in mm.</summary>
    public int Fuellhoehe(int kg, Schuettgut gut) => _v.Laderaum.Boden + (int)(kg * 1_000_000_000L / gut.Dichte / _v.Laderaum.Laenge / _v.Laderaum.Breite);

    private static int Grat(Haldenplatz p) => (p.GratY - p.Y0) / Haldenplatz.Raster;

    /// <summary>
    /// Spalte, über der der Kran den Greifer öffnet, oder -1, wenn die Halde voll ist. Erst wächst ein Berg vor dem Kran,
    /// danach nach beiden Seiten ein Rücken, so weit er reicht. Am Rand bleibt so viel frei, dass nichts über die Fläche hinausrutscht.
    /// </summary>
    /// <param name="kran">Bei -1 beginnt es in der Mitte der Halde.</param>
    private int Abwurf(int halde, int kran)
    {
        var p = _plan.Halden[halde];
        int rand = Hafenplan.Haldenrand(p), mitte = p.Breit / 2, j = Grat(p), voll = _halden[halde].Fuer(p.Hoechstens);
        var (kx, ky) = kran >= 0 ? p.Achse.Hier(Kranort(kran)) : (0, 0);
        if (kran >= 0) mitte = Math.Clamp((kx - p.X0) / Haldenplatz.Raster, rand, p.Breit - rand - 1);
        // Nimmt der Radlader auf einer Seite weg, wandert der Grat. Dann ist die Reihe daneben die höchste.
        bool Frei(int i) => _halden[halde].Feld(i, j - 1) < voll && _halden[halde].Feld(i, j) < voll && _halden[halde].Feld(i, j + 1) < voll;
        for (int weit = 0; weit <= p.Breit; weit++)
            foreach (int i in (ReadOnlySpan<int>)[mitte + weit, mitte - weit])
                if (i >= rand && i < p.Breit - rand && Frei(i) && !_halden[halde].AmRand(i, rand + 1) && (kran < 0 || Portsim.Simulation.Linie.Abstand(kx, ky, p.X0 + i * Haldenplatz.Raster, p.GratY) <= Hafenplan.Greifweite)) return i;
        return -1;
    }

    /// <summary>Wohin der Greifer als Nächstes entladen könnte: in einen Kipper neben ihm oder auf die Halde.</summary>
    private bool SchuettgutVor(Kran k, Schiff s, int punkt, out Grund warum)
    {
        var p = _plan.Krane[k._nr];
        var stand = _plan.Staende[k._stand];
        warum = Grund.Keiner;
        if (AmKran(k) == null)
        {
            if (stand.Halde >= 0 && Abwurf(stand.Halde, k._nr) < 0) { warum = Grund.LagerVoll; return false; }
            if (stand.Halde < 0 && (stand.Spur < 0 || Versprochen(k._nr) == 0)) { warum = stand.Spur < 0 ? Grund.Unfertig : Grund.AufLkw; return false; }
        }
        var raum = _v.Laderaum;
        k._hub++;
        (k._sx, k._sy) = _plan.Kanten[s._platz].Bug.Ab(Liegeort(s), _plan.Ladepunkt(p.Ware, punkt), (k._hub % 3 - 1) * raum.Breite / 5);
        k._sz = Fuellhoehe(s._menge, _v.Gueter[0]);
        return true;
    }

    private bool GreifeSchuettgut(Kran k, Schiff s, out Grund warum)
    {
        warum = Grund.LagerVoll;
        var stand = _plan.Staende[k._stand];
        if (AmKran(k) != null || stand.Halde < 0) ZumKipper(k);
        else if (!ZurHalde(k)) return false;
        int voll = (int)((long)_v.Greifer.Liter * _v.Gueter[0].Dichte / 1000);
        k._menge = Math.Min(s._menge, voll - ZufallFuer(s).Unter(voll / 8)); // mal ist er ganz voll, mal nicht
        s._menge -= k._menge;
        Verschiebe(Ort.Schiff, s._id, Ort.Kran, k._nr, k._menge);
        return true;
    }

    /// <summary>Der Greifer schwenkt über die Haltebucht neben dem Kran.</summary>
    private void ZumKipper(Kran k)
    {
        var stand = _plan.Staende[k._stand];
        k._halde = -1;
        (k._lx, k._ly) = Ladungsort(stand.Spur, _v.Kipper);
        k._lz = Kaihoehe + Bordwand;
    }

    private const int Bordwand = 3_600; // Unterkante des Greifers, wenn er über der Mulde öffnet

    /// <summary>Der Greifer schwenkt über die Halde. Falsch, wenn dort nichts mehr hinpasst.</summary>
    private bool ZurHalde(Kran k)
    {
        int halde = _plan.Staende[k._stand].Halde, i = halde < 0 ? -1 : Abwurf(halde, k._nr);
        if (i < 0) return false;
        var p = _plan.Halden[halde];
        k._halde = halde;
        (k._lx, k._ly) = p.Achse.Welt(p.X0 + i * Haldenplatz.Raster + Haldenplatz.Raster / 2, p.Y0 + Grat(p) * Haldenplatz.Raster + Haldenplatz.Raster / 2);
        k._lz = Kaihoehe + _halden[halde].Hoehe(i, Grat(p)) + _v.Greifer.Fallhoehe;
        return true;
    }

    private Zufall ZufallFuer(Schiff s) => _wetter[Fahrlinie(s)];

    private void Schuette(Kran k)
    {
        int halde = k._halde;
        if (halde < 0)
        {
            var f = Verkehr.Finde(k._fahrzeug)!;
            int teil = Math.Min(k._menge, f._nutzlast - f._menge);
            Verschiebe(Ort.Kran, k._nr, Ort.Fahrzeug, f._id, teil);
            (f._menge, k._menge) = (f._menge + teil, k._menge - teil);
            return;
        }
        k._halde = -1;
        var p = _plan.Halden[halde];
        Verschiebe(Ort.Kran, k._nr, Ort.Lager, halde, k._menge);
#if PROBE_SCHWUND
        k._menge -= 1; // absichtlicher Fehler: Bei jedem Hub geht ein Kilogramm verloren
#endif
        _halden[halde].Schuette((p.Achse.Hier(k._lx, k._ly).X - p.X0) / Haldenplatz.Raster, Grat(p), k._menge);
        k._menge = 0;
    }

    // ---------------------------------------------------------------- Kipper

    /// <summary>Liegt mehr auf der Halde, als schon versprochen ist, kommt in Abständen der nächste Kipper.</summary>
    private void BestelleKipper(long takt)
    {
        for (int nr = 0; nr < _halden.Count; nr++)
        {
            var (h, p) = (_halden[nr], _plan.Halden[nr]);
            if (takt < h._naechster || h.Menge == 0) continue;
            var zufahrten = _zugang[_plan.Lager(nr)];
            if (zufahrten.Length == 0) continue;
            int last = _v.Arten[_v.Kipper].Nutzlast;
            long frei = h.Menge - p.Grundstock;
            foreach (var f in Verkehr.Fahrzeuge) if (f._nutzlast > 0 && f.Aufgabe != Aufgabe.ZumRand && f._block == _plan.Lager(nr)) frei -= f._nutzlast - f._menge;
            foreach (var r in _lader) if (p.Abriss && r._nr == nr) frei += r._menge;
            if (frei < (p.Abriss ? 1 : last)) continue; // wird die Halde geräumt, kommt auch für den Rest noch einer
            var zufall = _wetter[Array.FindIndex(_v.Linien, f => f.Ware == p.Gut.Name)];
            int zufahrt = zufahrten[zufall.Unter(zufahrten.Length)];
            if (Verkehr.Setze(_v.Kipper, zufahrt, _v.Arten[_v.Kipper].Laenge) is not { } neu) continue; // Zufahrt gerade belegt
            neu._nutzlast = (int)Math.Min(frei, last - zufall.Unter(1_500)); // jeder Kipper wiegt leer etwas anders
            neu._block = _plan.Lager(nr);
            neu._ausfahrt = _plan.Ausfahrten[zufall.Unter(_plan.Ausfahrten.Length)];
            ZumTor(neu, zufahrt, _plan.Lager(nr));
            h._naechster = takt + (p.AbholungMs + zufall.Zwischen(-p.StreuungMs, p.StreuungMs)) / Uhr.TaktMs;
        }
    }

    /// <summary>Der Greifer ist wieder oben. Ist der Kipper voll oder kommt nichts mehr nach, fährt er los.</summary>
    private void SchickeKipper(Kran k)
    {
        var f = Verkehr.Finde(k._fahrzeug)!;
        k._fahrzeug = 0;
        if (f._menge >= f._nutzlast || k._menge == 0 && Kommtnoch(k._nr) == 0) VonDerKarte(f, f._ausfahrt);
    }

    /// <summary>So viele kg hebt dieser Kran voraussichtlich noch aus Schiffen, die liegen oder gleich festmachen.</summary>
    private long Kommtnoch(int kran)
    {
        long kg = _krane[kran]._menge;
        foreach (var s in _schiffe)
        {
            if (!Erwartet(s) || s.Phase < Schiffsphase.Heran || !Reicht(kran, s)) continue;
            int teilen = 0;
            for (int k = 0; k < _krane.Count; k++) if (Reicht(k, s)) teilen++;
            kg += (s._menge + teilen - 1) / teilen;
        }
        return kg;
    }

    /// <summary>So viele kg passen noch in die Kipper, die zu diesem Kran unterwegs sind oder neben ihm stehen.</summary>
    private long Versprochen(int kran)
    {
        long kg = 0;
        foreach (var f in Verkehr.Fahrzeuge) if (f._nutzlast > 0 && f._block < 0 && f._kran == kran && f.Aufgabe != Aufgabe.ZumRand) kg += f._nutzlast - f._menge;
        return kg;
    }

    private const int KipperJeKran = 4; // so viele sind höchstens zugleich für einen Kran unterwegs

    /// <summary>Liegt ein Schiff mit Schüttgut an einem Kran mit Haltebucht, kommen Kipper direkt dorthin. Ist nichts mehr für sie da, fahren sie wieder.</summary>
    private void BestelleFuerKrane(long takt)
    {
        foreach (var k in _krane)
        {
            if (!Schuettet(k)) continue;
            int unterwegs = 0;
            long rest = k._stand < 0 || _plan.Krane[k._nr].Abriss && Ersatz(k._nr) ? 0 : Kommtnoch(k._nr);
            foreach (var f in Verkehr.Fahrzeuge)
            {
                if (f._nutzlast == 0 || f._block >= 0 || f._kran != k._nr || f.Aufgabe == Aufgabe.ZumRand) continue;
                unterwegs++;
                if (rest == 0 && f.Aufgabe == Aufgabe.LadenAmKran && k._fahrzeug != f._id)
                {
                    if (f._menge > 0) VonDerKarte(f, f._ausfahrt); else SchickeHeim(f);
                }
            }
            if (rest == 0 || unterwegs >= KipperJeKran || _direkt[k._stand].Length == 0) continue;
            long fehlt = rest - Versprochen(k._nr);
            if (fehlt <= 0) continue;
            var zufall = _wetter[Array.FindIndex(_v.Linien, f => f.Ware == _plan.Krane[k._nr].Ware)];
            int zufahrt = _direkt[k._stand][zufall.Unter(_direkt[k._stand].Length)];
            if (Verkehr.Setze(_v.Kipper, zufahrt, _v.Arten[_v.Kipper].Laenge) is not { } neu) continue; // Zufahrt gerade belegt
            neu._nutzlast = _v.Arten[_v.Kipper].Nutzlast - zufall.Unter(1_500);
            (neu._block, neu._kran) = (-1, k._nr);
            neu._ausfahrt = _plan.Ausfahrten[zufall.Unter(_plan.Ausfahrten.Length)];
            ZumTorVor(neu, zufahrt, Kranspur(k._nr));
        }
    }

    /// <summary>Zum Kran darf, wer dort noch in die Haltebucht passt.</summary>
    private void LassZumKran(Fahrzeug f)
    {
        int spur = Kranspur(f._kran), da = 0;
        if (Kommtnoch(f._kran) == 0 || spur < 0) { SchickeHeim(f); return; }
        foreach (var g in Verkehr.Fahrzeuge) if (g != f && g._ziel == spur) da++;
        if (da >= _plan.Netz.Spuren[spur].Neben!.Plaetze) return;
        if (Verkehr.Fahrzeit(f, spur) == int.MaxValue) { SchickeHeim(f); return; }
        f._aufgabe = (int)Aufgabe.LadenAmKran;
        Verkehr.Schicke(f, spur);
    }

    /// <summary>Durch das Tor darf, wer an der Halde einen freien Halteplatz bekommt.</summary>
    private void LassEin(Fahrzeug f)
    {
        if (f._block < 0) { LassZumKran(f); return; }
        var p = _plan.Halden[f._block - _plan.Bloecke.Length];
        int halt = FreierHalt(p.Haltebuchten, p.Achse, p.X0);
        if (halt < 0) return;
        if (Verkehr.Fahrzeit(f, halt) == int.MaxValue) { SchickeHeim(f); return; }
        f._aufgabe = (int)Aufgabe.Laden;
        Verkehr.Schicke(f, halt);
    }

    // -------------------------------------------------------------- Radlader

    private void FuehreRadlader(long takt)
    {
        foreach (var r in _lader)
        {
            if (r.Phase != Laderphase.Bereit) r._arbeit++;
            r._ms += Uhr.TaktMs;
            if (r._ms < r._dauer) continue;
            var f = Verkehr.Finde(r._fahrzeug);
            var p = _plan.Halden[r._nr];
            switch (r.Phase)
            {
                case Laderphase.Bereit:
                    r._ms = r._dauer = 0;
                    r._grund = (int)Grund.KeineArbeit;
                    f = NaechsterKipper(r);
                    if (f == null) break;
                    r._fahrzeug = f._id;
                    r._hub = 0;
                    ZurHalde(r, HaltX(f._ziel, p.Achse, f._art));
                    break;
                case Laderphase.ZurHalde:
                    (r._x, r._y) = (r._zielX, r._zielY);
                    Weiter(r, Laderphase.Aufnehmen, _v.Radlader.AufnehmenMs);
                    break;
                case Laderphase.Aufnehmen:
                    if (Grabe(r, f!._nutzlast - f._menge) == 0) { ZurHalde(r, r._x); break; } // inzwischen ist dort nichts mehr
                    // Abwechselnd vorn und hinten in die Mulde
                    Fahre(r, Laderphase.ZumLkw, HaltX(f._ziel, p.Achse, f._art) + (r._hub % 2 == 0 ? 1_600 : -1_600), p.LadeY);
                    break;
                case Laderphase.ZumLkw:
                    (r._x, r._y) = (r._zielX, r._zielY);
                    if (!Verkehr.Angekommen(f!)) { r._grund = (int)Grund.AufLkw; r._ms = r._dauer; r._arbeit--; break; }
                    r._grund = 0;
                    Weiter(r, Laderphase.Kippen, _v.Radlader.KippenMs);
                    break;
                case Laderphase.Kippen:
                    Verschiebe(Ort.Radlader, r._nr, Ort.Fahrzeug, f!._id, r._menge);
                    f._menge += r._menge;
                    r._menge = 0;
                    r._hub++;
                    if (f._menge < f._nutzlast) { ZurHalde(r, HaltX(f._ziel, p.Achse, f._art)); break; }
                    VonDerKarte(f, f._ausfahrt);
                    r._fahrzeug = 0;
                    Weiter(r, Laderphase.Bereit, 0);
                    break;
            }
        }
    }

    /// <summary>Wer am längsten steht. Steht niemand, dann wer in Kürze ankommt.</summary>
    private Fahrzeug? NaechsterKipper(Radlader r)
    {
        Fahrzeug? wer = null;
        long bestens = long.MaxValue;
        foreach (var f in Verkehr.Fahrzeuge)
        {
            if (f.Aufgabe != Aufgabe.Laden || f._block != _plan.Lager(r._nr)) continue;
            long rang = f._seit;
            if (!Verkehr.Angekommen(f))
            {
                rang = Verkehr.Fahrzeit(f, f._ziel);
                if (rang > LaderVoraus) continue;
                rang += long.MaxValue / 2;
            }
            if (rang >= bestens) continue;
            bestens = rang;
            wer = f;
        }
        return wer;
    }

    /// <summary>Sucht die Stelle am nördlichen Fuß der Halde, an der es für eine volle Schaufel reicht und die nah am Lkw liegt.</summary>
    private void ZurHalde(Radlader r, int x)
    {
        var (h, p) = (_halden[r._nr], _plan.Halden[r._nr]);
        int voll = Schaufel(p), y = p.Y1;
        long bestens = long.MaxValue;
        r._spalte = 0;
        for (int i = 0; i + Griffbreite <= p.Breit; i++)
        {
            int j = Fuss(h, p, i);
            if (j < 0) continue;
            long da = 0;
            for (int v = j; v > j - Grifftiefe && v >= 0; v--) for (int u = i; u < i + Griffbreite; u++) da += h.Feld(u, v);
            int mitte = p.X0 + i * Haldenplatz.Raster + Griffbreite * Haldenplatz.Raster / 2;
            long kosten = Math.Abs((long)mitte - x) + Math.Max(0, voll - da) * 10;
            if (kosten >= bestens) continue;
            bestens = kosten;
            r._spalte = i;
            y = p.Y0 + (j + 1) * Haldenplatz.Raster;
        }
        Fahre(r, Laderphase.ZurHalde, p.X0 + r._spalte * Haldenplatz.Raster + Griffbreite * Haldenplatz.Raster / 2, y + _v.Radlader.Vorn);
    }

    private int Schaufel(Haldenplatz p) => (int)((long)_v.Radlader.Liter * p.Gut.Dichte / 1000);

    /// <summary>Das nördlichste Feld mit einer nennenswerten Menge, zur Not irgendeiner. -1, wenn dort nichts liegt.</summary>
    private static int Fuss(Halde h, Haldenplatz p, int spalte)
    {
        foreach (int mindestens in (ReadOnlySpan<int>)[Kruemel, 1])
            for (int j = p.Tief - 1; j >= 0; j--)
                for (int u = spalte; u < spalte + Griffbreite; u++) if (h.Feld(u, j) >= mindestens) return j;
        return -1;
    }

    /// <summary>Füllt die Schaufel, aber nie mehr, als der Lkw noch tragen darf.</summary>
    private int Grabe(Radlader r, int hoechstens)
    {
        var (h, p) = (_halden[r._nr], _plan.Halden[r._nr]);
        int j = Fuss(h, p, r._spalte), will = Math.Min(Schaufel(p), hoechstens), hat = 0;
        for (int v = j; v > j - Grifftiefe && v >= 0; v--)
            for (int u = r._spalte; u < r._spalte + Griffbreite; u++) hat += h.Nimm(u, v, v == j - Grifftiefe + 1 || u == r._spalte + Griffbreite - 1 ? will - hat : (will - hat + 1) / 2);
        if (hat == 0) return 0;
        h.Rutsche();
        r._menge = hat;
        Verschiebe(Ort.Lager, r._nr, Ort.Radlader, r._nr, hat);
        return hat;
    }

    private void Fahre(Radlader r, Laderphase p, int x, int y)
    {
        (r._zielX, r._zielY) = (x, y);
        long weg = Portsim.Simulation.Linie.Abstand(r._x, r._y, x, y);
        Weiter(r, p, _v.Radlader.RangierenMs + (int)(weg * 1000 / _v.Radlader.Tempo));
    }

    private static void Weiter(Radlader r, Laderphase p, int dauer)
    {
        r._ms = Math.Max(0, r._ms - r._dauer);
        r._phase = (int)p;
        r._dauer = dauer;
        r._grund = 0;
    }

    private void HaldenZustand(Ablage a)
    {
        a.Wert(ref _letzteLieferung);
        a.Wert(ref _mengeGebracht);
        a.Wert(ref _mengeAbgeholt);
        a.Liste(_lieferungen, static () => new Lieferung(), static (l, x) => l.Zustand(x));
        foreach (var h in _halden) h.Zustand(a);
        foreach (var r in _lader) r.Zustand(a);
    }
}
