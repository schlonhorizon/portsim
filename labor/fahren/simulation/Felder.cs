using System;
using System.Collections.Generic;

namespace Portsim.Fahrversuch;

/// <summary>
/// Verfahren 1: reservierte Felder mit Zeitfenstern.
/// Vor dem Losfahren steht fest, wann das Fahrzeug jede Zelle seines Weges berührt. Diese Zeiten trägt es ein, und niemand sonst darf dann dort sein.
/// Wer später plant, richtet sich nach denen, die schon eingetragen sind: Er fährt langsamer, hält vor einer Kreuzung oder bleibt noch stehen.
/// Losgeschickt wird nur, wenn danach immer noch alle nacheinander die Fläche verlassen könnten. Deshalb kann sich nichts endgültig verkeilen.
/// </summary>
public sealed class Felder : Verfahren
{
    private const long Immer = long.MaxValue / 4;
    /// <summary>So lange vorher und nachher bleibt eine Zelle für andere gesperrt. Daraus wird der Abstand zum Vordermann.</summary>
    private const int Vorher = 700, Nachher = 1200;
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

    public Felder(Welt welt) : base(welt)
    {
        _kopf = new int[welt.Flaeche.Spalten * welt.Flaeche.Zeilen];
        Array.Fill(_kopf, -1);
        _stempel = new int[_kopf.Length];
    }

    public override string Name => "Zeitfenster";
    private long Jetzt => Welt.Takt * Welt.TaktMs;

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

    public override bool Erscheine(Fahrzeug f)
    {
        var ruhe = Welt.Wege.Ruhe(f.Art, f.Ort);
        foreach (int z in ruhe) for (int k = _kopf[z]; k >= 0; k = _weiter[k]) if (_bis[k] > Jetzt) return false;
        foreach (int z in ruhe) Trage(z, Jetzt, Immer, f.Nummer);
        return true;
    }

    public override void Verschwinde(Fahrzeug f) { }

    // ---------------------------------------------------------------- Losschicken

    public override bool Fahre(Fahrzeug f, Halteplatz ziel)
    {
        Weg? bester = null;
        int ankunft = Nie;
        for (int v = 0; v < Wege.Varianten; v++)
        {
            // Den zweiten Weg nur ansehen, wenn der erste versperrt ist oder viel Warten bedeutet
            if (bester != null && ankunft < bester.Freifahrt + 15_000) break;
            var r = Welt.Wege.Hole(f.Art, f.Ort, ziel.Nummer, v);
            if (r == null) { if (v == 0) f.Grund = 4; break; }
            // Über einen Platz, auf dem jemand auf unbestimmte Zeit steht, geht es nicht
            if (r.Beruehrt.Trifft(Welt.Besetzt)) { f.Grund = 1; f.GrundPlatz = r.Beruehrt.Gemeinsam(Welt.Besetzt); continue; }
            if (bester == null && !Sicher(f, ziel)) { f.Grund = 2; f.GrundPlatz = _uebrig.Count > 0 ? _uebrig[0].Ort : -1; return false; }
            var w = Welt.Wege.Voll(f.Art, f.Ort, ziel.Nummer, r);
            // Verabredungen weit in der Zukunft halten nur alle anderen auf. Lieber später noch einmal fragen.
            int spaetestens = (int)Math.Min(ankunft, w.Freifahrt + 60_000 + Math.Min(240_000, (Welt.Takt - f.WartetSeit) * Welt.TaktMs / 4));
            int an = Plane(f, w, ziel.Art == Platzart.Ausfahrt, spaetestens);
            if (an >= spaetestens) { f.Grund = 3; continue; }
            (ankunft, bester) = (an, w);
            Merke(f, w);
        }
        if (bester == null && f.Grund == 1 && Welt.Takt - f.WartetSeit > 120 && Welt.Takt >= f.EigenerUm)
        {
            // Die bekannten Wege sind versperrt: einen eigenen suchen, um die herum, die gerade im Weg stehen
            f.EigenerUm = Welt.Takt + Math.Clamp((Welt.Takt - f.WartetSeit) / 2, 120, 1200);
            var w = Welt.Wege.Eigener(f.Art, f.Lage, f.Ort, ziel.Nummer, Welt.Besetzt, 12_000);
            if (w != null && !w.Beruehrt.Trifft(Welt.Besetzt) && Sicher(f, ziel))
            {
                int an = Plane(f, w, ziel.Art == Platzart.Ausfahrt, Nie);
                if (an < w.Freifahrt + 120_000)
                {
                    bester = w;
                    Merke(f, w);
                    Welt.Zaehler.Eigene++;
                }
            }
        }
        if (bester == null) return false;
        Buche(f, bester, ziel);
        return true;
    }

    private void Buche(Fahrzeug f, Weg w, Halteplatz ziel)
    {
        foreach (int z in Welt.Wege.Ruhe(f.Art, f.Ort)) Streiche(z, f.Nummer);
        f.Weg = w;
        f.Beginn = Jetzt;
        (f.Schritt, f.Mm) = (0, 0);
        int n = w.Schritte;
        _nr++;
        if (ziel.Art != Platzart.Ausfahrt) foreach (int z in Welt.Wege.Ruhe(f.Art, ziel.Nummer)) _stempel[z] = _nr;
        for (int i = 0; i < w.Zellen.Length; i++)
        {
            int z = w.Zellen[i];
            long von = f.Beginn + (w.Rein[i] == 0 ? 0 : f.An[w.Rein[i]] - Vorher);
            long bis = w.Raus[i] == n - 1 && _stempel[z] == _nr ? Immer : f.Beginn + f.An[w.Raus[i] + 1] + Nachher;
            Trage(z, von, bis, f.Nummer);
        }
    }

    /// <summary>
    /// Käme nach dieser Fahrt noch jeder hinaus? Der Reihe nach darf fahren, wer trotz aller Stehenden einen freien Weg zu einer Ausfahrt hat,
    /// Reach Stacker zu ihrem Stammplatz.
    /// Bleibt am Ende jemand übrig, wäre das eine Falle.
    /// </summary>
    private bool Sicher(Fahrzeug f, Halteplatz ziel)
    {
        // Wer die Fläche verlässt, schließt niemanden ein
        if (ziel.Art == Platzart.Ausfahrt || Gefangene(f, ziel.Nummer) == 0) return true;
        // Steckt schon vorher jemand fest, darf die Fahrt es wenigstens nicht schlimmer machen
        _nachher.Clear();
        foreach (var u in _uebrig) _nachher.Add(u.Wer);
        Gefangene(f, f.Ort);
        foreach (int n in _nachher)
        {
            bool schon = false;
            foreach (var u in _uebrig) schon |= u.Wer == n;
            if (!schon) return false;
        }
        return true;
    }

    private readonly List<int> _nachher = [];

    private int Gefangene(Fahrzeug f, int fSteht)
    {
        var steht = Welt.Besetzt;
        if (Welt.Flaeche.Plaetze[fSteht].Art != Platzart.Ausfahrt) steht.Setze(fSteht);
        _uebrig.Clear();
        foreach (var g in Welt.Fahrzeuge)
        {
            int ort = g == f ? fSteht : g.Ort;
            if (Welt.Flaeche.Plaetze[ort].Art != Platzart.Ausfahrt && ort != g.Heim) _uebrig.Add((ort, g.Art.Nummer, g.Heim, g.Nummer));
        }
        // Reach Stacker kommen erst dran, wenn kein anderer mehr hinauskann. Sonst stünden sie daheim womöglich im Weg.
        for (int runde = 0; runde < 2 && _uebrig.Count > 0;)
        {
            bool weiter = false;
            int n = 0;
            for (int i = 0; i < _uebrig.Count; i++)
            {
                var (ort, art, heim, wer) = _uebrig[i];
                steht.Loesche(ort);
                if ((runde == 1 || heim < 0) && !(weiter && heim >= 0) && KommtHinaus(ort, art, heim, steht))
                {
                    weiter = true;
                    if (heim >= 0) steht.Setze(heim);
                }
                else { steht.Setze(ort); _uebrig[n++] = (ort, art, heim, wer); }
            }
            _uebrig.RemoveRange(n, _uebrig.Count - n);
            runde = weiter ? 0 : runde + 1;
        }
        return _uebrig.Count;
    }

    /// <summary>Wer jetzt festsitzt, zum Nachsehen.</summary>
    public string Fest()
    {
        if (Welt.Fahrzeuge.Count == 0 || Gefangene(Welt.Fahrzeuge[0], Welt.Fahrzeuge[0].Ort) == 0) return "";
        string s = "";
        foreach (var u in _uebrig) s += $" {u.Wer}@{u.Ort}";
        return s;
    }

    private readonly List<(int Ort, int Art, int Heim, int Wer)> _uebrig = [];

    private bool KommtHinaus(int ort, int art, int heim, in Menge steht)
    {
        if (heim >= 0) return Frei(heim, steht);
        foreach (var p in Welt.Flaeche.Plaetze)
        {
            if (p.Art == Platzart.Ausfahrt && Frei(p.Nummer, steht)) return true;
        }
        return false;

        bool Frei(int nach, in Menge steht)
        {
            for (int v = 0; v < Wege.Varianten; v++)
            {
                var w = Welt.Wege.Hole(Fahrzeugart.Alle[art], ort, nach, v);
                if (w == null) return false;
                if (!w.Beruehrt.Trifft(steht)) return true;
            }
            return false;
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
                for (int s = w.Rein[i]; s <= w.Raus[i]; s++) Sperre(s, von, bis);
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
        Array.Fill(_zeit, Nie, 0, platz);
        // So lange dauert der Rest mindestens. Wer damit schon zu spät käme, muss nicht weiter betrachtet werden.
        if (_rest.Length < n + 1) _rest = new int[2 * n + 1];
        _rest[n] = 0;
        for (int s = n - 1; s >= 0; s--) _rest[s] = _rest[s + 1] + Weg.Schritt * w.SchrittLaenge(s) / Math.Max(1, Math.Max(Tempo.V[w.Stufe[s]], Tempo.V[w.Stufe[s + 1]]));

        // 3. Schritt für Schritt vorwärts
        if (_erste[1] == 0 || _lueckeVon[0] > 0) return Nie;
        _zeit[0] = 0;
        for (int s = 0; s < n; s++)
        {
            int kMax = w.Stufe[s], naechsteMax = w.Stufe[s + 1], lang = w.SchrittLaenge(s);
            for (int g = _erste[s]; g < _erste[s + 1]; g++)
            {
                int ende = _lueckeBis[g];
                for (int k = 0; k <= kMax; k++)
                {
                    int hier = g * Stufen + k, t = _zeit[hier];
                    if (t == Nie || t + _rest[s] >= besser) continue;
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

    public override void Takt()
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
                if (Welt.Flaeche.Plaetze[f.Ort].Art != Platzart.Ausfahrt) foreach (int z in Welt.Wege.Ruhe(f.Art, f.Ort)) Trage(z, Jetzt, Immer, f.Nummer);
                Welt.Angekommen(f);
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

    public override void Zustand(ref Pruefsumme p)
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
