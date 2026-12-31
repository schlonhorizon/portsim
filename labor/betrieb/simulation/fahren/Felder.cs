using System;
using System.Collections.Generic;

namespace Portsim.Betrieb;

/// <summary>
/// Reservierte Felder mit Zeitfenstern, Verfahren 1 aus Auftrag B.
/// Vor dem Losfahren steht fest, wann das Fahrzeug jede Zelle seines Weges berührt. Diese Zeiten trägt es ein, und niemand sonst darf dann dort sein.
/// Wer später plant, richtet sich nach denen, die schon eingetragen sind: Er fährt langsamer, hält vor einer Kreuzung oder bleibt noch stehen.
/// Losgeschickt wird nur, wenn danach immer noch alle nacheinander die Fläche verlassen könnten. Deshalb kann sich nichts endgültig verkeilen.
/// Neu: Auch ein Bauwerk trägt sich ein. Es bekommt seine Zellen, sobald der Letzte, der sie noch durchfahren will, heraus ist.
/// </summary>
public sealed class Felder
{
    private const long Immer = long.MaxValue / 4;
    /// <summary>So lange vorher und nachher bleibt eine Zelle für andere gesperrt. Daraus wird der Abstand zum Vordermann.</summary>
    private const int Vorher = 700, Nachher = 1200;
    /// <summary>So viele Meter weit zählt das, was ein Portalhubwagen holt oder bringt, nicht als Hindernis. Die ersten 14 davon fährt er gerade, danach ist er daran vorbei.</summary>
    private const int Gerade = 20;
    private const int Faecher = 16, Stufen = Tempo.Hoechste + 1, Nie = int.MaxValue;

    // Eintragungen je Zelle als Kette
    private readonly int[] _kopf;
    private long[] _von = new long[1 << 16], _bis = new long[1 << 16];
    private int[] _wer = new int[1 << 16], _weiter = new int[1 << 16];
    private int _frei = -1, _benutzt;

    // Arbeitsspeicher für die Planung
    private int[] _anzahl = [], _erste = [];
    private int[] _sperreVon = [], _sperreBis = [];
    private readonly List<int> _lueckeVon = [], _lueckeBis = [];
    private int[] _zeit = [], _vor = [], _rest = [];
    private readonly int[] _stempel;
    private int _nr;

    private readonly Hafen Welt;

    public Felder(Hafen welt)
    {
        Welt = welt;
        _kopf = new int[welt.Flaeche.Spalten * welt.Flaeche.Zeilen];
        Array.Fill(_kopf, -1);
        _stempel = new int[_kopf.Length];
    }

    private long Jetzt => Welt.Takt * Hafen.TaktMs;

    // ---------------------------------------------------------------- Eintragen und austragen

    private void Trage(int zelle, long von, long bis, int wer)
    {
        int k = _frei;
        if (k >= 0) _frei = _weiter[k];
        else
        {
            k = _benutzt++;
            if (k == _von.Length)
            {
                Array.Resize(ref _von, 2 * k);
                Array.Resize(ref _bis, 2 * k);
                Array.Resize(ref _wer, 2 * k);
                Array.Resize(ref _weiter, 2 * k);
            }
        }
        (_von[k], _bis[k], _wer[k], _weiter[k]) = (von, bis, wer, _kopf[zelle]);
        _kopf[zelle] = k;
    }

    private void Streiche(int zelle, int wer)
    {
        int davor = -1;
        for (int k = _kopf[zelle]; k >= 0;)
        {
            int danach = _weiter[k];
            if (_wer[k] == wer)
            {
                if (davor < 0) _kopf[zelle] = danach; else _weiter[davor] = danach;
                _weiter[k] = _frei;
                _frei = k;
            }
            else davor = k;
            k = danach;
        }
    }

    public bool Erscheine(Fahrzeug f)
    {
        var ruhe = Welt.Ruhe(f.Art, f.Ort);
        foreach (int z in ruhe) for (int k = _kopf[z]; k >= 0; k = _weiter[k]) if (_bis[k] > Jetzt) return false;
        foreach (int z in ruhe) Trage(z, Jetzt, Immer, f.Nummer);
        return true;
    }

    /// <summary>Der Abschleppwagen stellt es ab. Der Stammplatz gehört ihm allein, also ist er frei, sobald niemand mehr vorbeifährt.</summary>
    public void Setze(Fahrzeug f) { foreach (int z in Welt.Ruhe(f.Art, f.Ort)) Trage(z, Jetzt, Immer, f.Nummer); }

    /// <summary>Stellt einen Container auf den Boden, wenn dort niemand mehr etwas vorhat.</summary>
    public bool Stelle(int platz)
    {
        var zellen = Welt.Bodenzellen(platz);
        foreach (int z in zellen) for (int k = _kopf[z]; k >= 0; k = _weiter[k]) if (_bis[k] > Jetzt) return false;
        foreach (int z in zellen) Trage(z, Jetzt, Immer, Hafen.WerBoden(platz));
        return true;
    }

    public bool Leer(int platz)
    {
        foreach (int z in Welt.Bodenzellen(platz)) for (int k = _kopf[z]; k >= 0; k = _weiter[k]) if (_bis[k] > Jetzt) return false;
        return true;
    }

    public void Nimm(int platz) { foreach (int z in Welt.Bodenzellen(platz)) Streiche(z, Hafen.WerBoden(platz)); }

    /// <summary>Wer hält f gerade auf? Gesucht wird auf den nächsten zehn Metern. -1, wenn niemand.</summary>
    public int Haelt(Fahrzeug f)
    {
        if (f.Weg is not { } w) return -1;
        for (int i = 0; i < w.Zellen.Length; i++)
        {
            if (w.Rein[i] <= f.Schritt || w.Rein[i] > f.Schritt + 10) continue;
            for (int k = _kopf[w.Zellen[i]]; k >= 0; k = _weiter[k]) if (_wer[k] >= 0 && _wer[k] != f.Nummer && _von[k] <= f.Beginn + f.An[w.Rein[i]] && _bis[k] > Jetzt - 1000) return _wer[k];
        }
        return -1;
    }

    /// <summary>Zum Nachsehen: Wer ist auf dem Weg dorthin auf unbestimmte Zeit eingetragen?</summary>
    public string Dauerhaft(Fahrzeug f, int ziel)
    {
        var s = new SortedSet<string>();
        for (int v = 0; v < Netz.Varianten; v++)
        {
            if (Welt.Netz.Hole(f.Ort, ziel, v) is not { } r) continue;
            var w = Welt.Voll(f.Art, f.Ort, ziel, r);
            int unten = Welt.Flaeche.Platz(f.Ort).Partner;
            foreach (var t in r.Strecken) s.Add($"V{v} [{t.Laenge} mm Stufe {t.Regel.Stufe}{(t.Rueckwaerts ? " rückwärts" : "")} {t.Von.X}/{t.Von.Y}/{t.Von.Richtung} > {t.Nach.X}/{t.Nach.Y}/{t.Nach.Richtung}{(unten >= 0 && t.Beruehrt.Hat(unten) ? " über Partner" : "")} {t.Stuecke.Length} Stücke]");
            for (int i = 0; i < w.Zellen.Length; i++)
                for (int k = _kopf[w.Zellen[i]]; k >= 0; k = _weiter[k])
                    if (_wer[k] != f.Nummer && _bis[k] >= Immer) s.Add($"V{v} {(_wer[k] < 0 ? "Bauwerk " + (-1 - _wer[k]) : Welt.Nummer(_wer[k])?.Name ?? "Nr " + _wer[k])} ab Schritt {w.Rein[i] / 10 * 10} bis {w.Raus[i]}/{w.Schritte}");
        }
        return string.Join(", ", s);
    }

    /// <summary>Ein stehendes Fahrzeug wird von der Fläche genommen.</summary>
    public void Verschwinde(Fahrzeug f) { foreach (int z in Welt.Ruhe(f.Art, f.Ort)) Streiche(z, f.Nummer); }

    // ---------------------------------------------------------------- Bauwerke

    /// <summary>
    /// Ein neues Bauwerk bekommt seine Zellen, jede ab dem Ende der letzten Verabredung dort. Neue Fahrten hindurch gibt es damit nicht mehr.
    /// Ergebnis ist der Zeitpunkt in ms, ab dem alle Zellen frei sind: Erst dann stehen die Mauern.
    /// </summary>
    public long Sperre(Bauwerk w)
    {
        var zellen = new List<int>();
        foreach (var r in w.Fest) Welt.Flaeche.Raster(r.X, r.Y, r.Winkel, r.HalbLang, r.HalbBreit, zellen);
        Flaeche.Einmal(zellen);
        long fertig = Jetzt;
        foreach (int z in zellen)
        {
            long ab = Jetzt;
            for (int k = _kopf[z]; k >= 0; k = _weiter[k])
            {
                if (_bis[k] < Immer) { ab = Math.Max(ab, _bis[k]); continue; }
                // Dauerhaft steht hier nur, wer auf seinem Platz dicht daneben parkt oder gerade dorthin fährt
                ab = Immer;
                if (_wer[k] >= 0 && Welt.Nummer(_wer[k]) is { Faehrt: true } f) fertig = Math.Max(fertig, f.Beginn + f.An[^1]);
            }
            if (ab == Immer) continue;
            Trage(z, ab, Immer, -1 - w.Nummer);
            fertig = Math.Max(fertig, ab);
        }
        return fertig;
    }

    public void Gib(Bauwerk w)
    {
        var zellen = new List<int>();
        foreach (var r in w.Fest) Welt.Flaeche.Raster(r.X, r.Y, r.Winkel, r.HalbLang, r.HalbBreit, zellen);
        Flaeche.Einmal(zellen);
        foreach (int z in zellen) Streiche(z, -1 - w.Nummer);
    }

    // ---------------------------------------------------------------- Losschicken

    public bool Fahre(Fahrzeug f, Halteplatz ziel, in Menge imWeg)
    {
        Weg? bester = null;
        int ankunft = Nie;
        for (int v = 0; v < Netz.Varianten; v++)
        {
            // Den zweiten Weg nur ansehen, wenn der erste versperrt ist oder viel Warten bedeutet
            if (bester != null && ankunft < bester.Freifahrt + 15_000) break;
            var r = Welt.Netz.Hole(f.Ort, ziel.Nummer, v);
            if (r == null) { if (v == 0) f.Grund = new(Grundart.KeinWeg, ziel.Nummer); break; }
            // Über einen Platz, auf dem jemand auf unbestimmte Zeit steht, geht es nicht
            if (r.Beruehrt.Trifft(imWeg)) { f.Grund = new(Grundart.WegVersperrt, r.Beruehrt.Gemeinsam(imWeg), ziel.Nummer); continue; }
            if (bester == null && !Welt.Sicher(f, ziel)) { f.Grund = new(Grundart.WuerdeEinsperren, Welt.ErsterGefangener, ziel.Nummer); return false; }
            var w = Welt.Voll(f.Art, f.Ort, ziel.Nummer, r);
            // Verabredungen weit in der Zukunft halten nur alle anderen auf. Lieber später noch einmal fragen.
            int spaetestens = (int)Math.Min(ankunft, w.Freifahrt + 60_000 + Math.Min(240_000, (Welt.Takt - f.WartetSeit) * Hafen.TaktMs / 4));
            int an = Plane(f, w, ziel.Art == Platzart.Ausfahrt, spaetestens);
            if (an >= spaetestens) { f.Grund = new(Grundart.SpaeterFrei, -1, ziel.Nummer); continue; }
            (ankunft, bester) = (an, w);
            Merke(f, w);
        }
        if (bester == null) return false;
        Buche(f, bester, ziel);
        return true;
    }

    private void Buche(Fahrzeug f, Weg w, Halteplatz ziel)
    {
        foreach (int z in Welt.Ruhe(f.Art, f.Ort)) Streiche(z, f.Nummer);
        f.Weg = w;
        f.Beginn = Jetzt;
        (f.Schritt, f.Mm) = (0, 0);
        int n = w.Schritte;
        _nr++;
        if (ziel.Art != Platzart.Ausfahrt) foreach (int z in Welt.Ruhe(f.Art, ziel.Nummer)) _stempel[z] = _nr;
        for (int i = 0; i < w.Zellen.Length; i++)
        {
            int z = w.Zellen[i];
            long von = f.Beginn + (w.Rein[i] == 0 ? 0 : f.An[w.Rein[i]] - Vorher);
            long bis = w.Raus[i] == n - 1 && _stempel[z] == _nr ? Immer : f.Beginn + f.An[w.Raus[i] + 1] + Nachher;
            Trage(z, von, bis, f.Nummer);
        }
    }

    // ---------------------------------------------------------------- Zeitplan auf einem Weg

    /// <summary>
    /// Sucht die früheste Ankunft, bei der das Fahrzeug nirgends ist, wo zu dieser Zeit jemand anderes eingetragen ist.
    /// Stand ist je Schritt: in welcher Lücke zwischen fremden Zeiten, mit welchem Tempo, und wann frühestens.
    /// </summary>
    private int Plane(Fahrzeug f, Weg w, bool hinaus, int besser)
    {
        int n = w.Schritte;
        long jetzt = Jetzt;
        if (_anzahl.Length < n + 2)
        {
            _anzahl = new int[2 * n + 2];
            _erste = new int[2 * n + 2];
            _sperreVon = new int[(2 * n + 2) * Faecher];
            _sperreBis = new int[(2 * n + 2) * Faecher];
        }
        Array.Clear(_anzahl, 0, n + 1);

        // 1. Fremde Zeiten je Schritt sammeln
        for (int i = 0; i < w.Zellen.Length; i++)
            for (int k = _kopf[w.Zellen[i]]; k >= 0; k = _weiter[k])
            {
                if (_wer[k] == f.Nummer || _bis[k] <= jetzt) continue;
                int von = (int)Math.Max(0, _von[k] - jetzt), bis = _bis[k] >= Immer ? Nie : (int)(_bis[k] - jetzt);
                int ab = w.Rein[i], letzter = w.Raus[i];
                // Darüber hinweg nur auf den geraden Metern am Anfang und am Ende
                if (_wer[k] >= 0 && _wer[k] == f.UeberVon) ab = Math.Max(ab, Gerade);
                if (_wer[k] >= 0 && _wer[k] == f.Ueber) letzter = Math.Min(letzter, n - 1 - Gerade);
                for (int s = ab; s <= letzter; s++) Sperre(s, von, bis);
            }

        // 2. Lücken je Schritt
        _lueckeVon.Clear();
        _lueckeBis.Clear();
        for (int s = 0; s < n; s++)
        {
            _erste[s] = _lueckeVon.Count;
            Luecken(s);
        }
        _erste[n] = _lueckeVon.Count;
        int amEnde = _erste[n - 1], alle = _lueckeVon.Count;
        for (int g = amEnde; g < alle; g++) { _lueckeVon.Add(_lueckeVon[g]); _lueckeBis.Add(_lueckeBis[g]); }
        _erste[n + 1] = _lueckeVon.Count;
        int platz = _lueckeVon.Count * Stufen;
        if (_zeit.Length < platz)
        {
            _zeit = new int[platz * 2];
            _vor = new int[platz * 2];
        }
        Aufwand += w.Zellen.Length;
        Array.Fill(_zeit, Nie, 0, platz);
        // So lange dauert der Rest mindestens. Wer damit schon zu spät käme, muss nicht weiter betrachtet werden.
        if (_rest.Length < n + 1) _rest = new int[2 * n + 1];
        _rest[n] = 0;
        for (int s = n - 1; s >= 0; s--) _rest[s] = _rest[s + 1] + (w.Stufe[s] + w.Stufe[s + 1] == 0 ? Tempo.Zeit(0, 0) * w.SchrittLaenge(s) / Weg.Schritt : Weg.Schritt * w.SchrittLaenge(s) / Math.Max(Tempo.V[w.Stufe[s]], Tempo.V[w.Stufe[s + 1]]));

        // 3. Schritt für Schritt vorwärts
        if (_erste[1] == 0 || _lueckeVon[0] > 0) return Nie;
        _zeit[0] = 0;
        for (int s = 0; s < n; s++)
        {
            int kMax = w.Stufe[s], naechsteMax = w.Stufe[s + 1], lang = w.SchrittLaenge(s);
            bool lebt = false;
            Aufwand += 4 * (_erste[s + 1] - _erste[s]);
            for (int g = _erste[s]; g < _erste[s + 1]; g++)
            {
                int ende = _lueckeBis[g];
                for (int k = 0; k <= kMax; k++)
                {
                    int hier = g * Stufen + k, t = _zeit[hier];
                    if (t == Nie || t + _rest[s] >= besser) continue;
                    lebt = true;
                    for (int m = Math.Min(k + 1, naechsteMax); m >= Math.Max(0, k - 2); m--)
                    {
                        int dauer = Tempo.Zeit(k, m);
                        if (lang != Weg.Schritt) dauer = dauer * lang / Weg.Schritt;
                        int an = t + dauer;
                        if (an > ende || an < 0) continue;
                        for (int h = _erste[s + 1]; h < _erste[s + 2]; h++)
                        {
                            int da = an;
                            if (_lueckeBis[h] <= da) continue;
                            if (_lueckeVon[h] > da)
                            {
                                if (k > 0) break;
                                // Nur wer steht, kann auf die nächste Lücke warten
                                da = _lueckeVon[h];
                                if (da > ende) break;
                            }
                            int dort = h * Stufen + m;
                            if (da < _zeit[dort])
                            {
                                _zeit[dort] = da;
                                _vor[dort] = hier;
                            }
                            if (k > 0) break;
                        }
                    }
                }
            }
            // Hier kommt niemand mehr rechtzeitig durch, der Rest des Weges ist egal
            if (!lebt) { if (besser == Nie) Welt.Zaehler.KeinPlan++; return Nie; }
        }
        _letzter = -1;
        int beste = besser;
        for (int g = _erste[n]; g < _erste[n + 1]; g++)
        {
            int t = _zeit[g * Stufen];
            if (t < beste && (_lueckeBis[g] == Nie || hinaus && t + Nachher < _lueckeBis[g])) (beste, _letzter) = (t, g * Stufen);
        }
        if (_letzter < 0) { if (besser == Nie) Welt.Zaehler.KeinPlan++; return Nie; }
        return beste;
    }

    /// <summary>Zählt mit, wie viel geplant wurde. Keine Uhr, sonst wäre das Ergebnis auf jedem Rechner anders.</summary>
    public int Aufwand;

    private int _letzter;

    /// <summary>Den gefundenen Zeitplan am Fahrzeug ablegen.</summary>
    private void Merke(Fahrzeug f, Weg w)
    {
        int n = w.Schritte;
        var (an, ab, stufe) = (new int[n + 1], new int[n + 1], new byte[n + 1]);
        int q = _letzter;
        for (int s = n; s >= 0; s--)
        {
            an[s] = _zeit[q];
            stufe[s] = (byte)(q % Stufen);
            if (s < n)
            {
                int dauer = Tempo.Zeit(stufe[s], stufe[s + 1]);
                if (w.SchrittLaenge(s) != Weg.Schritt) dauer = dauer * w.SchrittLaenge(s) / Weg.Schritt;
                ab[s] = an[s + 1] - dauer;
            }
            else ab[s] = an[s];
            if (s > 0) q = _vor[q];
        }
        (f.An, f.Ab, f.Stufe) = (an, ab, stufe);
    }

    private void Sperre(int s, int von, int bis)
    {
        int a = s * Faecher, e = a + _anzahl[s];
        for (int j = a; j < e; j++)
        {
            if (von > _sperreBis[j] || bis < _sperreVon[j]) continue;
            if (von < _sperreVon[j]) _sperreVon[j] = von;
            if (bis > _sperreBis[j]) _sperreBis[j] = bis;
            return;
        }
        if (_anzahl[s] == Faecher)
        {
            // Kein Fach mehr frei: mit dem letzten zusammenlegen. Das sperrt eher zu viel als zu wenig.
            _sperreVon[e - 1] = Math.Min(_sperreVon[e - 1], von);
            _sperreBis[e - 1] = Math.Max(_sperreBis[e - 1], bis);
            return;
        }
        (_sperreVon[e], _sperreBis[e]) = (von, bis);
        _anzahl[s]++;
    }

    private void Luecken(int s)
    {
        int a = s * Faecher, e = a + _anzahl[s];
        for (int i = a + 1; i < e; i++)
        {
            var (v, b) = (_sperreVon[i], _sperreBis[i]);
            int k = i - 1;
            while (k >= a && _sperreVon[k] > v) { (_sperreVon[k + 1], _sperreBis[k + 1]) = (_sperreVon[k], _sperreBis[k]); k--; }
            (_sperreVon[k + 1], _sperreBis[k + 1]) = (v, b);
        }
        int frei = 0;
        for (int i = a; i < e; i++)
        {
            if (_sperreVon[i] > frei + 300 || frei == 0 && _sperreVon[i] > 0)
            {
                _lueckeVon.Add(frei);
                _lueckeBis.Add(_sperreVon[i]);
            }
            if (_sperreBis[i] == Nie) return;
            frei = Math.Max(frei, _sperreBis[i]);
        }
        _lueckeVon.Add(frei);
        _lueckeBis.Add(Nie);
    }

    // ---------------------------------------------------------------- Fahren heißt nur noch: den Plan abspielen

    public void Takt()
    {
        var alle = Welt.Fahrzeuge;
        for (int i = 0; i < alle.Count; i++)
        {
            var f = alle[i];
            if (!f.Faehrt) continue;
            Weg w = f.Weg!;
            int t = (int)(Jetzt - f.Beginn), n = w.Schritte, s = f.Schritt;
            while (s < n && f.An[s + 1] <= t) s++;
            if (s >= n)
            {
                int vorher = alle.Count;
                foreach (int z in w.Zellen) Streiche(z, f.Nummer);
                if (Welt.PlatzVon(f).Art != Platzart.Ausfahrt) foreach (int z in Welt.Ruhe(f.Art, f.Ort)) Trage(z, Jetzt, Immer, f.Nummer);
                Welt.AmPlatz(f);
                if (alle.Count < vorher) i--;
                continue;
            }
            int mm = 0, tempo = 0;
            if (t > f.Ab[s])
            {
                long tau = t - f.Ab[s], d = f.An[s + 1] - f.Ab[s], v0 = Tempo.V[f.Stufe[s]], v1 = Tempo.V[f.Stufe[s + 1]];
                mm = v0 + v1 == 0 ? (int)(w.SchrittLaenge(s) * tau / d) : (int)(w.SchrittLaenge(s) * (2 * v0 * tau * d + (v1 - v0) * tau * tau) / ((v0 + v1) * d * d));
                tempo = (int)(v0 + (v1 - v0) * tau / d);
            }
            if (s != f.Schritt || mm != f.Mm)
            {
                (f.Schritt, f.Mm) = (s, mm);
                f.Lage = w.Bei(s, mm);
                f.StehtSeit = Welt.Takt;
            }
            f.Tempo = tempo;
        }
    }

    public void Zustand(ref Pruefsumme p)
    {
        // Alle Eintragungen, in fester Reihenfolge der Zellen
        long menge = 0, summe = 0;
        for (int z = 0; z < _kopf.Length; z++)
            for (int k = _kopf[z]; k >= 0; k = _weiter[k])
            {
                menge++;
                summe = unchecked(summe * 31 + _von[k] + 7 * _bis[k] + 13 * _wer[k] + z);
            }
        p.Wert(menge);
        p.Wert(summe);
    }
}
