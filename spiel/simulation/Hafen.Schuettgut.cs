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
    private const int LaderAbstand = 7_500;    // Mitte des Radladers bis zur Mitte des Kippers, wenn er ihn belädt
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

    private void BeginneHalden()
    {
        for (int nr = 0; nr < _plan.Halden.Length; nr++)
        {
            var p = _plan.Halden[nr];
            var h = new Halde(p);
            _halden.Add(h);
            int x = HaltX(p.Haltebuchten[0], _plan.Kipper), y = LadeY(nr);
            _lader.Add(new Radlader { _nr = nr, _x = x, _y = y, _zielX = x, _zielY = y, _grund = (int)Grund.KeineArbeit });
            if (p.Bestand == 0) continue;
            NeueLieferung(0, Ort.Lager, nr, p.Bestand);
            for (int rest = p.Bestand; rest > 0; rest -= 15_000)
            {
                int i = Abwurf(nr);
                if (i < 0) throw new InvalidOperationException("Der Bestand passt nicht auf die Halde");
                h.Schuette(i, Grat(p), Math.Min(rest, 15_000));
            }
        }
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

    private void BeladeMitSchuettgut(Schiff s, Fahrplan plan, Zufall zufall)
    {
        s._menge = zufall.Zwischen(plan.MengeVon, plan.MengeBis);
        NeueLieferung(s._id, Ort.Schiff, s._id, s._menge);
    }

    /// <summary>Oberfläche des Schüttguts im Laderaum über Wasser in mm.</summary>
    public int Fuellhoehe(int kg, Schuettgut gut) => _plan.Laderaum.Boden + (int)(kg * 1_000_000_000L / gut.Dichte / _plan.Laderaum.Laenge / _plan.Laderaum.Breite);

    private static int Grat(Haldenplatz p) => (p.GratY - p.Y0) / Haldenplatz.Raster;

    /// <summary>
    /// Spalte, über der der Kran den Greifer öffnet, oder -1, wenn die Halde voll ist. Erst wächst ein Berg vor dem Kran,
    /// danach nach beiden Seiten ein Rücken. Am Rand bleibt so viel frei, dass nichts über die Fläche hinausrutscht.
    /// </summary>
    private int Abwurf(int halde)
    {
        var p = _plan.Halden[halde];
        int rand = (int)(p.Hoechstens * 1000L / p.Gut.Boeschung / Haldenplatz.Raster) + 2, mitte = p.Breit / 2, j = Grat(p), voll = _halden[halde].Fuer(p.Hoechstens);
        for (int weit = 0; weit <= p.Breit / 2; weit++)
            foreach (int i in (ReadOnlySpan<int>)[mitte + weit, mitte - weit])
                if (i >= rand && i < p.Breit - rand && _halden[halde].Feld(i, j) < voll) return i;
        return -1;
    }

    private bool SchuettgutVor(Kran k, Schiff s, out Grund warum)
    {
        var p = _plan.Krane[k._nr];
        warum = Grund.LagerVoll;
        if (Abwurf(p.Halde) < 0) return false;
        // Gleichmäßig über den Laderaum, damit die Ladung überall gleich hoch bleibt
        var raum = _plan.Laderaum;
        k._hub++;
        k._sx = p.Liegeplatz.X + raum.Mitte + (k._hub * 2 % 5 - 2) * raum.Laenge / 6;
        k._sy = p.Liegeplatz.Y + (k._hub % 3 - 1) * raum.Breite / 5;
        k._sz = Fuellhoehe(s._menge, _plan.Halden[p.Halde].Gut);
        return true;
    }

    private bool GreifeSchuettgut(Kran k, Schiff s, out Grund warum)
    {
        warum = Grund.LagerVoll;
        int halde = _plan.Krane[k._nr].Halde, i = Abwurf(halde);
        if (i < 0) return false;
        var p = _plan.Halden[halde];
        int voll = (int)((long)_plan.Greifer.Liter * p.Gut.Dichte / 1000);
        k._menge = Math.Min(s._menge, voll - ZufallFuer(s).Unter(voll / 8)); // mal ist er ganz voll, mal nicht
        s._menge -= k._menge;
        Verschiebe(Ort.Schiff, s._id, Ort.Kran, k._nr, k._menge);
        (k._lx, k._ly) = (p.X0 + i * Haldenplatz.Raster + Haldenplatz.Raster / 2, p.Y0 + Grat(p) * Haldenplatz.Raster + Haldenplatz.Raster / 2);
        k._lz = Kaihoehe + _halden[halde].Hoehe(i, Grat(p)) + _plan.Greifer.Fallhoehe;
        return true;
    }

    private Zufall ZufallFuer(Schiff s) => _wetter[Fahrlinie(s)];

    private void Schuette(Kran k)
    {
        int halde = _plan.Krane[k._nr].Halde;
        var p = _plan.Halden[halde];
        Verschiebe(Ort.Kran, k._nr, Ort.Lager, halde, k._menge);
#if PROBE_SCHWUND
        k._menge -= 1; // absichtlicher Fehler: Bei jedem Hub geht ein Kilogramm verloren
#endif
        _halden[halde].Schuette((k._lx - p.X0) / Haldenplatz.Raster, Grat(p), k._menge);
        k._menge = 0;
    }

    // ---------------------------------------------------------------- Kipper

    /// <summary>Liegt mehr auf der Halde, als schon versprochen ist, kommt in Abständen der nächste Kipper.</summary>
    private void BestelleKipper(long takt)
    {
        for (int nr = 0; nr < _halden.Count; nr++)
        {
            var (h, p) = (_halden[nr], _plan.Halden[nr]);
            if (takt < h._naechster) continue;
            int last = _plan.Arten[_plan.Kipper].Nutzlast;
            long frei = h.Menge - p.Grundstock - last;
            foreach (var f in Verkehr.Fahrzeuge) if (f._nutzlast > 0 && f.Aufgabe != Aufgabe.ZumRand && f._block == _plan.Lager(nr)) frei -= f._nutzlast - f._menge;
            if (frei < 0) continue;
            var zufall = _wetter[Array.FindIndex(_plan.Fahrplaene, f => f.Ware == p.Gut.Name)];
            int zufahrt = _plan.Zufahrten[zufall.Unter(_plan.Zufahrten.Length)];
            if (Verkehr.Setze(_plan.Kipper, zufahrt, _plan.Arten[_plan.Kipper].Laenge) is not { } neu) continue; // Zufahrt gerade belegt
            neu._tempo = Math.Min(_plan.Arten[neu._art].Tempo, _plan.Netz.Spuren[zufahrt].Tempo) / 2;
            neu._nutzlast = last - zufall.Unter(1_500); // jeder Kipper wiegt leer etwas anders
            neu._block = _plan.Lager(nr);
            neu._ausfahrt = _plan.Ausfahrten[zufall.Unter(_plan.Ausfahrten.Length)];
            neu._aufgabe = (int)Aufgabe.ZumTor;
            Verkehr.Schicke(neu, _plan.TorSpur, _plan.TorHalt);
            h._naechster = takt + (p.AbholungMs + zufall.Zwischen(-p.StreuungMs, p.StreuungMs)) / Uhr.TaktMs;
        }
    }

    /// <summary>Durch das Tor darf, wer an der Halde einen freien Halteplatz bekommt.</summary>
    private void LassEin(Fahrzeug f)
    {
        var p = _plan.Halden[f._block - _plan.Bloecke.Length];
        int halt = FreierHalt(p.Haltebuchten, p.X0);
        if (halt < 0) return;
        f._aufgabe = (int)Aufgabe.Laden;
        Verkehr.Schicke(f, halt);
    }

    // -------------------------------------------------------------- Radlader

    /// <summary>Hier steht der Radlader, wenn er über die Bordwand kippt.</summary>
    private int LadeY(int halde)
    {
        var spur = _plan.Netz.Spuren[_plan.Halden[halde].Haltebuchten[0]];
        return spur.Linie.Ort(spur.Neben!.Halt).Y - LaderAbstand;
    }

    private void FuehreRadlader(long takt)
    {
        foreach (var r in _lader)
        {
            if (r.Phase != Laderphase.Bereit) r._arbeit++;
            r._ms += Uhr.TaktMs;
            if (r._ms < r._dauer) continue;
            var f = Verkehr.Finde(r._fahrzeug);
            switch (r.Phase)
            {
                case Laderphase.Bereit:
                    r._ms = r._dauer = 0;
                    r._grund = (int)Grund.KeineArbeit;
                    f = NaechsterKipper(r);
                    if (f == null) break;
                    r._fahrzeug = f._id;
                    r._hub = 0;
                    ZurHalde(r, HaltX(f._ziel, f._art));
                    break;
                case Laderphase.ZurHalde:
                    (r._x, r._y) = (r._zielX, r._zielY);
                    Weiter(r, Laderphase.Aufnehmen, _plan.Radlader.AufnehmenMs);
                    break;
                case Laderphase.Aufnehmen:
                    if (Grabe(r, f!._nutzlast - f._menge) == 0) { ZurHalde(r, r._x); break; } // inzwischen ist dort nichts mehr
                    // Abwechselnd vorn und hinten in die Mulde
                    Fahre(r, Laderphase.ZumLkw, HaltX(f._ziel, f._art) + (r._hub % 2 == 0 ? 1_600 : -1_600), LadeY(r._nr));
                    break;
                case Laderphase.ZumLkw:
                    (r._x, r._y) = (r._zielX, r._zielY);
                    if (!Verkehr.Angekommen(f!)) { r._grund = (int)Grund.AufLkw; r._ms = r._dauer; r._arbeit--; break; }
                    r._grund = 0;
                    Weiter(r, Laderphase.Kippen, _plan.Radlader.KippenMs);
                    break;
                case Laderphase.Kippen:
                    Verschiebe(Ort.Radlader, r._nr, Ort.Fahrzeug, f!._id, r._menge);
                    f._menge += r._menge;
                    r._menge = 0;
                    r._hub++;
                    if (f._menge < f._nutzlast) { ZurHalde(r, HaltX(f._ziel, f._art)); break; }
                    f._aufgabe = (int)Aufgabe.ZumRand;
                    Verkehr.Schicke(f, f._ausfahrt, _plan.Netz.Spuren[f._ausfahrt].Laenge);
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
        Fahre(r, Laderphase.ZurHalde, p.X0 + r._spalte * Haldenplatz.Raster + Griffbreite * Haldenplatz.Raster / 2, y + _plan.Radlader.Vorn);
    }

    private int Schaufel(Haldenplatz p) => (int)((long)_plan.Radlader.Liter * p.Gut.Dichte / 1000);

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
        Weiter(r, p, _plan.Radlader.RangierenMs + (int)(weg * 1000 / _plan.Radlader.Tempo));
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
