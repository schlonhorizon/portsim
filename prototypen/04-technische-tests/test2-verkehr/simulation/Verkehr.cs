using System;
using System.Collections.Generic;

namespace Portsim.Test2;

public enum Grund : byte { Keiner, Rot, Konflikt, Platz }

public sealed class Ring
{
    public long Zeit, GeloestUm = -1;
    public int[] Spuren;
    public int Fahrzeuge;
    public bool Umgeplant;
}

/// Was beide Rechenarten gemeinsam haben: Fahrzeuge, Ziele, Ampeln, Vorfahrt, Platz hinter der Kreuzung, Warteringe.
public abstract class Verkehr
{
    public readonly Netz N;
    public readonly int Anzahl;
    public long Jetzt;
    public bool RingeLoesen = true;
    public bool OhneVorfahrt, OhnePlatz;        // nur für die Gegenprobe des Prüfers

    // je Fahrzeug
    public readonly int[] Laenge, Spur, Hinter, Ziel, HeimatZiel, Naechste, ZielSpur;
    public readonly byte[] Variante, Heimat;
    public readonly Zufall[] Wuerfel;
    // je Spur
    public readonly int[] Kopf, Ende, Frei, LetztAb;
    public readonly Grund[] Warum;
    public readonly int[] RingNr;
    readonly bool[] _angemeldet;
    // je Kreuzung
    const int MaxAktiv = 32, MaxWart = 64;
    readonly int[] _aktivAnz; readonly int[] _aktivVon, _aktivNach;
    protected readonly int[] WartAnz; readonly int[] _wart;
    readonly int[] _vorVon = new int[MaxWart], _vorNach = new int[MaxWart], _gibVon = new int[MaxWart];

    public readonly List<Ring> Ringe = new();
    readonly List<int> _offen = new();          // Nummern ungelöster Ringe
    public long Fahrten, Bruecke, Wege, Umplanungen, Wenden;

    protected Verkehr(Netz n, int anzahl, ulong start)
    {
        N = n; Anzahl = anzahl;
        Laenge = new int[anzahl]; Spur = new int[anzahl]; Hinter = new int[anzahl]; Ziel = new int[anzahl]; HeimatZiel = new int[anzahl]; Naechste = new int[anzahl]; ZielSpur = new int[anzahl];
        Variante = new byte[anzahl]; Heimat = new byte[anzahl]; Wuerfel = new Zufall[anzahl];
        Kopf = new int[n.Spuren]; Ende = new int[n.Spuren]; Frei = new int[n.Spuren]; LetztAb = new int[n.Spuren]; Warum = new Grund[n.Spuren]; RingNr = new int[n.Spuren]; _angemeldet = new bool[n.Spuren];
        Array.Fill(Kopf, -1); Array.Fill(Ende, -1); Array.Fill(LetztAb, -1); Array.Fill(RingNr, -1);
        for (int s = 0; s < n.Spuren; s++) Frei[s] = n.SLaenge[s];
        _aktivAnz = new int[n.Knoten]; _aktivVon = new int[n.Knoten * MaxAktiv]; _aktivNach = new int[n.Knoten * MaxAktiv];
        WartAnz = new int[n.Knoten]; _wart = new int[n.Knoten * MaxWart];
        _besucht = new int[n.Spuren]; _stapel = new int[n.Spuren];
    }

    /// Der gesamte Zustand. Nicht dabei: das Netz und reine Zwischenablagen (_vorVon, _vorNach, _gibVon, _besucht, _stapel, _stempel).
    public virtual void Zustand(Speicher s)
    {
        s.Wert(ref Jetzt); s.Wert(ref RingeLoesen); s.Wert(ref OhneVorfahrt); s.Wert(ref OhnePlatz);
        s.Feld(Laenge); s.Feld(Spur); s.Feld(Hinter); s.Feld(Ziel); s.Feld(HeimatZiel); s.Feld(Naechste); s.Feld(ZielSpur); s.Feld(Variante); s.Feld(Heimat); s.Feld(Wuerfel);
        s.Feld(Kopf); s.Feld(Ende); s.Feld(Frei); s.Feld(LetztAb); s.Feld(Warum); s.Feld(RingNr); s.Feld(_angemeldet);
        s.Feld(_aktivAnz); s.Feld(_aktivVon); s.Feld(_aktivNach); s.Feld(WartAnz); s.Feld(_wart);
        s.Wert(ref Fahrten); s.Wert(ref Bruecke); s.Wert(ref Wege); s.Wert(ref Umplanungen); s.Wert(ref Wenden);
        int n = Ringe.Count; s.Wert(ref n); while (Ringe.Count > n) Ringe.RemoveAt(Ringe.Count - 1);
        for (int i = 0; i < n; i++)
        {
            if (i == Ringe.Count) Ringe.Add(new Ring { Spuren = Array.Empty<int>() });
            var r = Ringe[i]; s.Wert(ref r.Zeit); s.Wert(ref r.GeloestUm); s.Wert(ref r.Fahrzeuge); s.Wert(ref r.Umgeplant);
            int l = r.Spuren.Length; s.Wert(ref l); if (l != r.Spuren.Length) r.Spuren = new int[l]; s.Feld(r.Spuren);
        }
        int o = _offen.Count; s.Wert(ref o); while (_offen.Count > o) _offen.RemoveAt(_offen.Count - 1);
        for (int i = 0; i < o; i++) { if (i == _offen.Count) _offen.Add(0); int x = _offen[i]; s.Wert(ref x); _offen[i] = x; }
    }

    /// Verteilt die Fahrzeuge reihum auf zufällig gemischte Straßenspuren. Danach ruft die Rechenart Einsetzen auf.
    protected void Aufstellen(ulong start)
    {
        var z = new Zufall(start);
        var spuren = new List<int>();
        for (int s = 0; s < N.Spuren; s++) if (N.KArt[N.SKante[s]] == Art.Strasse && N.KBezirk[N.SKante[s]] < N.UmlandAb) spuren.Add(s);
        for (int i = spuren.Count - 1; i > 0; i--) { int j = z.Bis(i + 1); (spuren[i], spuren[j]) = (spuren[j], spuren[i]); }
        int f = 0;
        for (int reihe = 0; f < Anzahl; reihe++)
        {
            bool platz = false;
            foreach (int s in spuren)
            {
                int pos = N.SLaenge[s] - 10_000 - reihe * (N.UmlandAb == int.MaxValue ? 28_000 : 36_000);
                if (pos < 20_000) continue;
                if (f == Anzahl) break;
                platz = true;
                Wuerfel[f] = new Zufall(start * 1_000_003UL + (ulong)f);
                Laenge[f] = Wuerfel[f].Bis(4) == 0 ? 14_000 : 16_500;
                Variante[f] = (byte)Wuerfel[f].Bis(Netz.Varianten);
                int b = N.KBezirk[N.SKante[s]]; if (b < 0) b = Wuerfel[f].Bis(Math.Min(4, N.Bezirke)); Heimat[f] = (byte)b;
                Ziel[f] = N.BezirkZiele[b][Wuerfel[f].Bis(N.BezirkZiele[b].Length)];
                HeimatZiel[f] = Ziel[f];
                Anhaengen(f, s); Frei[s] -= Laenge[f] + Netz.Luecke;
                Einsetzen(f, s, pos);
                f++;
            }
            if (!platz && f < Anzahl) throw new Exception($"Nur {f} von {Anzahl} Fahrzeugen passen auf das Netz");
        }
    }
    protected abstract void Einsetzen(int f, int spur, int pos);
    public abstract void Rechne(long bis);
    public abstract int Position(int f);        // Fahrzeugspitze ab Spuranfang, negativ auf der Kreuzung davor

    protected void Anhaengen(int f, int s)
    {
        Spur[f] = s; Hinter[f] = -1;
        if (Ende[s] < 0) Kopf[s] = f; else Hinter[Ende[s]] = f;
        Ende[s] = f;
    }
    protected int Bedarf(int f) => Laenge[f] + Netz.Luecke;

    /// Dauer des Halts am Ende dieser Spur, 0 = keiner
    protected int Dienst(int f, int kante)
    {
        if (N.KDienstMax[kante] == 0 || (N.KArt[kante] == Art.Lade && N.KZiel[kante] != Ziel[f])) return 0;
        int d = Wuerfel[f].Zwischen(N.KDienstMin[kante], N.KDienstMax[kante]);
        if (N.KArt[kante] == Art.Lade) { Fahrten++; NeuesZiel(f, N.KBezirk[kante]); }
        return d;
    }
    void NeuesZiel(int f, int bezirk)
    {
        ref var w = ref Wuerfel[f];
        int x = w.Bis(1000), b = bezirk;
        int eigen = N.AnteilEigen, ufer = N.AnteilUfer;
        if (bezirk != Heimat[f]) b = Heimat[f];             // auswärts abgeladen: zurück ins eigene Terminal
        else if (x >= eigen)
        {
            bool selbes = x < eigen + ufer;
            do b = w.Bis(N.Bezirke); while (b == bezirk || (N.Ufer[b] == N.Ufer[bezirk]) != selbes);
        }
        var zl = b == Heimat[f] ? N.Nah[HeimatZiel[f]] : N.BezirkZiele[b];
        int alt = Ziel[f]; do Ziel[f] = zl[w.Bis(zl.Length)]; while (Ziel[f] == alt);
    }
    protected int WegVon(int f, int knoten) => N.Weg[(Variante[f] * N.Knoten + knoten) * N.Ziele + Ziel[f]];

    /// Das vorderste Fahrzeug einer Spur will über die Kreuzung
    protected void Anmelden(int f, int s)
    {
        int n = N.KNach[N.SKante[s]];
        Naechste[f] = WegVon(f, n);
        _wart[n * MaxWart + WartAnz[n]++] = s; _angemeldet[s] = true; Warum[s] = Grund.Keiner;
    }
    protected abstract void Erteilt(int s, int f);  // Ziel steht in ZielSpur[f]
    protected virtual void Gewartet(int s, int f, Grund g) { }

    int BesteSpur(int kante)
    {
        int e = N.KErste[kante], best = e;
        for (int i = 1; i < N.KSpuren[kante]; i++) if (Frei[e + i] > Frei[best]) best = e + i;
        return best;
    }

    /// Einordnen: Rechtsabbieger nach rechts, Linksabbieger nach links, geradeaus wo Platz ist. Ist dort voll, die freieste Spur.
    int Einordnen(int f, int kante)
    {
        int n = N.KSpuren[kante];
        if (n > 1 && N.KArt[kante] is (Art.Strasse or Art.Bruecke))
        {
            int danach = WegVon(f, N.KNach[kante]), dreh = (N.KWinkelAb[danach] - N.KWinkelAn[kante]) & 31;
            int s = dreh < 15 ? N.KErste[kante] : dreh > 15 ? N.KErste[kante] + n - 1 : -1;
            if (s >= 0 && Frei[s] >= Bedarf(f)) return s;
        }
        return BesteSpur(kante);
    }

    /// Kreuzt der Weg jemanden, der gerade fährt oder schon länger wartet?
    bool Belegt(int n, int s, int ziel, int vor)
    {
        int a = _aktivAnz[n], b = n * MaxAktiv; if (a == MaxAktiv) return true;
        for (int j = 0; j < a; j++) if (N.Konflikt(s, ziel, _aktivVon[b + j], _aktivNach[b + j])) return true;
        for (int j = 0; j < vor; j++) if (N.Konflikt(s, ziel, _vorVon[j], _vorNach[j])) return true;
        return false;
    }

    /// Geht alle Wartenden in der Reihenfolge ihrer Ankunft durch und lässt fahren, wer darf:
    /// Ampel grün, dahinter Platz für das ganze Fahrzeug, kein kreuzender Weg belegt, kein früher Gekommener wird aufgehalten.
    protected void KnotenPruefen(int n)
    {
        int m = WartAnz[n]; if (m == 0) return;
        int basis = n * MaxWart, bleibt = 0, vor = 0, gibt = 0, aBasis = n * MaxAktiv;
        for (int i = 0; i < m; i++)
        {
            int s = _wart[basis + i], f = Kopf[s];
            Grund g = Grund.Keiner; int ziel = -1;
            {   // Platz zuerst: So ist ein Wartering auch dann erkennbar, wenn gerade Rot ist
                ziel = Einordnen(f, Naechste[f]);
                if (Frei[ziel] < Bedarf(f) && !OhnePlatz) g = Grund.Platz;
                else if (!N.Gruen(N.SKante[s], Jetzt)) g = Grund.Rot;
                else if (!OhneVorfahrt && Belegt(n, s, ziel, vor))
                {   // andere Spur derselben Straße, die frei ist und niemanden kreuzt?
                    int wunsch = ziel, e = N.KErste[Naechste[f]]; g = Grund.Konflikt;
                    for (int j = 0; j < N.KSpuren[Naechste[f]]; j++)
                        if (e + j != wunsch && Frei[e + j] >= Bedarf(f) && !Belegt(n, s, e + j, vor)) { ziel = e + j; g = Grund.Keiner; break; }
                    if (g == Grund.Konflikt) { _vorVon[vor] = s; _vorNach[vor++] = wunsch; }
                }
            }
            if (g == 0)
            {
                Frei[ziel] -= Bedarf(f); ZielSpur[f] = ziel; Wege++;
                if (N.KArt[Naechste[f]] == Art.Bruecke) Bruecke++;
                int a = _aktivAnz[n]++; _aktivVon[aBasis + a] = s; _aktivNach[aBasis + a] = ziel;
                _angemeldet[s] = false; _gibVon[gibt++] = s;
                if (RingNr[s] >= 0) RingFrei(RingNr[s]);
            }
            else { _wart[basis + bleibt++] = s; }
            Warum[s] = g;
        }
        WartAnz[n] = bleibt;
        // Erst jetzt handeln: Erteilt darf Listen verändern
        for (int i = 0; i < gibt; i++) Erteilt(_gibVon[i], Kopf[_gibVon[i]]);
        for (int i = 0; i < WartAnz[n]; i++)
        {
            int s = _wart[basis + i];
            Gewartet(s, Kopf[s], Warum[s]);
        }
    }
    protected void Geraeumt(int n, int vonSpur, int nachSpur)
    {
        int b = n * MaxAktiv, a = _aktivAnz[n];
        for (int i = 0; i < a; i++) if (_aktivVon[b + i] == vonSpur && _aktivNach[b + i] == nachSpur)
            { _aktivVon[b + i] = _aktivVon[b + a - 1]; _aktivNach[b + i] = _aktivNach[b + a - 1]; _aktivAnz[n] = a - 1; return; }
        throw new Exception("Kreuzung war nicht belegt");
    }

    // ---- Warteringe -------------------------------------------------------------------------------------------------
    readonly int[] _besucht, _stapel; int _stempel;
    protected virtual bool PlatzKommtNoch(int s) => false;

    bool Festgefahren(int s) => _angemeldet[s] && Warum[s] == Grund.Platz;

    /// Folgt der Frage „worauf wartest du?“. Kommt man nirgends zu jemandem, der noch fahren kann, ist der Ring geschlossen.
    protected void RingPruefen(int s)
    {
        if (RingNr[s] >= 0) return;
        _stempel++; int n = 0; _stapel[n++] = s; _besucht[s] = _stempel;
        for (int i = 0; i < n; i++)
        {
            int x = _stapel[i]; if (!Festgefahren(x)) return;
            int f = Kopf[x], k = Naechste[f];
            for (int j = 0; j < N.KSpuren[k]; j++)
            {
                int y = N.KErste[k] + j;
                if (Frei[y] >= Bedarf(f) || PlatzKommtNoch(y)) return;
                if (_besucht[y] != _stempel) { _besucht[y] = _stempel; _stapel[n++] = y; }
            }
        }
        // geschlossen: den eigentlichen Ring herausziehen
        _stempel++; int r = s;
        while (_besucht[r] != _stempel) { _besucht[r] = _stempel; r = N.KErste[Naechste[Kopf[r]]]; }
        var ring = new List<int>(); int q = r, anz = 0;
        do { ring.Add(q); for (int f = Kopf[q]; f >= 0; f = Hinter[f]) anz++; q = N.KErste[Naechste[Kopf[q]]]; } while (q != r);
        foreach (int x in ring) if (RingNr[x] >= 0) return;             // steht nur hinter einem schon gemeldeten Ring
        int nr = Ringe.Count; Ringe.Add(new Ring { Zeit = Jetzt, Spuren = ring.ToArray(), Fahrzeuge = anz });
        foreach (int x in ring) RingNr[x] = nr;
        _offen.Add(nr);
    }
    void RingFrei(int nr)
    {
        Ringe[nr].GeloestUm = Jetzt; foreach (int x in Ringe[nr].Spuren) if (RingNr[x] == nr) RingNr[x] = -1;
        _offen.Remove(nr);
    }
    public int OffeneRinge => _offen.Count;

    /// Ein Fahrzeug im Ring nimmt an seiner Kreuzung einen anderen Weg, wenn dort Platz ist. Gibt es keinen, wendet eines.
    protected void RingeAufloesen()
    {
        if (!RingeLoesen) return;
        for (int i = _offen.Count - 1; i >= 0; i--)
        {
            var ring = Ringe[_offen[i]];
            bool fertig = false;
            for (int stufe = 0; stufe < 2 && !fertig; stufe++) foreach (int s in ring.Spuren)
            {
                int f = Kopf[s], kn = N.KNach[N.SKante[s]], neu = -1, frei = Bedarf(f) - 1;
                foreach (int k in N.NAb[kn])
                {
                    if (k == Naechste[f] || N.KArt[k] == Art.Lade || N.KArt[k] == Art.Tor) continue;
                    if (stufe == 0 && (k == N.KGegen[N.SKante[s]] || WegVon(f, N.KNach[k]) == N.KGegen[k])) continue; // wenden oder gleich zurückkommen nur im Notfall
                    int b = Frei[BesteSpur(k)]; if (b > frei) { frei = b; neu = k; }
                }
                if (neu < 0) continue;
                Naechste[f] = neu; if (stufe == 0) Umplanungen++; else Wenden++; ring.Umgeplant = true; fertig = true; RingFrei(_offen[i]);
                KnotenPruefen(kn);
                break;
            }
        }
    }
}
