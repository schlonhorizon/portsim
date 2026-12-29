using System;

namespace Portsim.Test2;

/// Rechenart B: gerechnet wird nur, wenn etwas passiert. Zwischen den Ereignissen folgt die Position aus der Uhrzeit.
/// Fahrzeuge fahren mit festem Tempo oder stehen. Wer steht, fährt los, sobald die Lücke vor ihm bei ihm ankommt
/// (eine Reaktionszeit je Fahrzeug). Anfahren und Bremsen stecken als feste Zeit im Halt.
public sealed class RechnungB : Verkehr
{
    const int Anfahrt = 4_000, Bremsung = 2_000;                    // Zeitverlust je Halt, passend zu Rechenart A
    const int UeberKreuzung = Netz.Kreuzungsweg / Netz.VKreuz;      // 2,5 s

    enum Art2 : byte { Ankunft, DienstEnde, Abfahrt, Geraeumt, Platz, Gruen }
    struct Ereignis { public long Zeit; public uint Nr; public Art2 Was; public int A, B, C; }
    Ereignis[] _h = new Ereignis[1024]; int _anz; uint _lauf;

    readonly long[] _ein;       // Zeitpunkt, zu dem die Spitze in die Spur einfährt
    readonly int[] _seq;        // laufende Nummer in der Spur
    readonly long[] _sum;       // Summe der Fahrzeuglängen, die vor ihm in diese Spur gefahren sind
    readonly bool[] _steht;
    readonly int[] _her;
    readonly int[] _sSeq; readonly long[] _sSum; readonly long[] _abZeit; readonly int[] _abLaenge; readonly int[] _kommt;
    // letzte Abfahrten je Spur, nur um Positionen auszurechnen
    readonly int[] _vStart, _vMaske; readonly long[] _vZeit, _vSum; readonly int[] _sAb;
    readonly bool[] _gruenGeplant;
    long _ringUhr = long.MaxValue;
    public long Ereignisse;

    public RechnungB(Netz n, int anzahl, ulong start) : base(n, anzahl, start)
    {
        _ein = new long[anzahl]; _seq = new int[anzahl]; _sum = new long[anzahl]; _steht = new bool[anzahl]; _her = new int[anzahl];
        Array.Fill(_her, -1);
        _sSeq = new int[n.Spuren]; _sSum = new long[n.Spuren]; _abZeit = new long[n.Spuren]; _abLaenge = new int[n.Spuren]; _kommt = new int[n.Spuren]; _sAb = new int[n.Spuren];
        _vStart = new int[n.Spuren]; _vMaske = new int[n.Spuren]; _gruenGeplant = new bool[n.Spuren];
        Array.Fill(_abZeit, long.MinValue / 4);
        int o = 0;
        for (int s = 0; s < n.Spuren; s++) { int c = 8; while (c < n.SLaenge[s] / 16_000 + 6) c *= 2; _vStart[s] = o; _vMaske[s] = c - 1; o += c; }
        _vZeit = new long[o]; _vSum = new long[o];
        Aufstellen(start);
        for (int s = 0; s < n.Spuren; s++) if (Kopf[s] >= 0) KopfPlanen(s);
    }
    public override void Zustand(Speicher s)
    {
        base.Zustand(s);
        s.Feld(_ein); s.Feld(_seq); s.Feld(_sum); s.Feld(_steht); s.Feld(_her); s.Feld(_sSeq); s.Feld(_sSum); s.Feld(_abZeit); s.Feld(_abLaenge); s.Feld(_kommt);
        s.Feld(_vZeit); s.Feld(_vSum); s.Feld(_sAb); s.Feld(_gruenGeplant); s.Wert(ref _ringUhr); s.Wert(ref Ereignisse); s.Wert(ref _lauf); s.Wert(ref _anz);
        if (_h.Length < _anz) Array.Resize(ref _h, _anz * 2);
        for (int i = 0; i < _anz; i++)
        {   // einzeln, damit keine Füllbytes in die Prüfsumme geraten
            ref var e = ref _h[i]; int was = (int)e.Was;
            s.Wert(ref e.Zeit); s.Wert(ref e.Nr); s.Wert(ref was); s.Wert(ref e.A); s.Wert(ref e.B); s.Wert(ref e.C); e.Was = (Art2)was;
        }
    }
    protected override void Einsetzen(int f, int s, int pos)
    {
        _ein[f] = -(pos / N.STempo[s]); _seq[f] = _sSeq[s]++; _sum[f] = _sSum[s]; _sSum[s] += Bedarf(f);
    }

    // ---- Ereignisliste: Haufen, sortiert nach Zeit, bei Gleichstand nach Reihenfolge der Anmeldung
    static bool Vor(in Ereignis a, in Ereignis b) => a.Zeit < b.Zeit || (a.Zeit == b.Zeit && a.Nr < b.Nr);
    void Plane(long zeit, Art2 was, int a, int b = 0, int c = 0)
    {
        if (_anz == _h.Length) Array.Resize(ref _h, _anz * 2);
        var e = new Ereignis { Zeit = zeit, Nr = _lauf++, Was = was, A = a, B = b, C = c };
        int i = _anz++;
        while (i > 0) { int p = (i - 1) >> 2; if (!Vor(e, _h[p])) break; _h[i] = _h[p]; i = p; }
        _h[i] = e;
    }
    Ereignis Naechstes()
    {
        var top = _h[0]; var e = _h[--_anz]; int i = 0;
        while (true)
        {
            int k = 4 * i + 1; if (k >= _anz) break;
            int best = k, ende = Math.Min(k + 4, _anz);
            for (int j = k + 1; j < ende; j++) if (Vor(_h[j], _h[best])) best = j;
            if (!Vor(_h[best], e)) break;
            _h[i] = _h[best]; i = best;
        }
        _h[i] = e; return top;
    }

    public override void Rechne(long bis)
    {
        while (true)
        {
            long naechste = _anz > 0 ? _h[0].Zeit : long.MaxValue;
            if (_ringUhr <= bis && _ringUhr < naechste)
            {
                Jetzt = _ringUhr; RingeAufloesen(); _ringUhr = OffeneRinge > 0 && RingeLoesen ? Jetzt + 10_000 : long.MaxValue; continue;
            }
            if (naechste > bis) break;
            var e = Naechstes(); Jetzt = e.Zeit; Ereignisse++;
            switch (e.Was)
            {
                case Art2.Ankunft: Ankunft(e.A); break;
                case Art2.DienstEnde: _steht[Kopf[e.A]] = true; Anmelden(Kopf[e.A], e.A); KnotenPruefen(N.KNach[N.SKante[e.A]]); break;
                case Art2.Abfahrt: Abfahren(e.A); break;
                case Art2.Geraeumt: { int n = N.KNach[N.SKante[e.A]]; Geraeumt(n, e.A, e.B); if (_her[e.C] == e.A) _her[e.C] = -1; KnotenPruefen(n); break; }
                case Art2.Gruen: _gruenGeplant[e.A] = false; KnotenPruefen(N.KNach[N.SKante[e.A]]); break;
                case Art2.Platz: PlatzFrei(e); break;
            }
        }
        Jetzt = bis;
    }

    void KopfPlanen(int s)
    {
        int f = Kopf[s];
        long frei = _ein[f] + (N.SLaenge[s] + N.STempo[s] - 1) / N.STempo[s];
        long folgt = _abZeit[s] + Netz.Reaktion + (_abLaenge[s] + Netz.VKreuz - 1) / Netz.VKreuz;
        _steht[f] = false;
        Plane(Math.Max(Math.Max(frei, folgt), Jetzt), Art2.Ankunft, s);
    }
    void Ankunft(int s)
    {
        int f = Kopf[s], d = Dienst(f, N.SKante[s]);
        if (d > 0) { Plane(Jetzt + d + Bremsung, Art2.DienstEnde, s); return; }
        Anmelden(f, s); KnotenPruefen(N.KNach[N.SKante[s]]);
    }
    protected override void Erteilt(int s, int f)
    {
        if (_steht[f]) Plane(Jetzt + Anfahrt, Art2.Abfahrt, s); else Abfahren(s);
    }
    protected override void Gewartet(int s, int f, Grund g)
    {
        _steht[f] = true;
        if (g == Grund.Rot) { if (!_gruenGeplant[s]) { _gruenGeplant[s] = true; Plane(N.NaechstesGruen(N.SKante[s], Jetzt), Art2.Gruen, s); } }
        else if (g == Grund.Platz) { RingPruefen(s); if (OffeneRinge > 0 && _ringUhr == long.MaxValue && RingeLoesen) _ringUhr = Jetzt + 10_000; }
    }
    protected override bool PlatzKommtNoch(int s) => _kommt[s] > 0;

    void Abfahren(int s)
    {
        int f = Kopf[s], z = ZielSpur[f], bedarf = Bedarf(f);
        Kopf[s] = Hinter[f]; if (Kopf[s] < 0) Ende[s] = -1;
        LetztAb[s] = f; _abZeit[s] = Jetzt; _abLaenge[s] = bedarf;
        int v = _vStart[s] + (_seq[f] & _vMaske[s]); _vZeit[v] = Jetzt; _vSum[v] = _sum[f]; _sAb[s] = _seq[f] + 1;
        _kommt[s]++;
        Plane(Jetzt + (long)(_sSeq[s] - 1 - _seq[f]) * Netz.Reaktion, Art2.Platz, s, _seq[f], bedarf);
        Plane(Jetzt + UeberKreuzung + (Laenge[f] + Netz.VKreuz - 1) / Netz.VKreuz, Art2.Geraeumt, s, z, f);
        _her[f] = s;
        _ein[f] = Jetzt + UeberKreuzung; _seq[f] = _sSeq[z]++; _sum[f] = _sSum[z]; _sSum[z] += bedarf;
        Anhaengen(f, z);
        if (Kopf[z] == f) KopfPlanen(z);
        if (Kopf[s] >= 0) KopfPlanen(s);
    }

    /// Der Platz ist hinten erst da, wenn die Lücke durch die ganze Schlange gewandert ist
    void PlatzFrei(in Ereignis e)
    {
        int s = e.A, v = _vStart[s] + (e.B & _vMaske[s]);
        long hinten = _vZeit[v] + (long)(_sSeq[s] - 1 - e.B) * Netz.Reaktion;
        if (hinten > Jetzt && Kopf[s] >= 0) { Plane(hinten, Art2.Platz, s, e.B, e.C); return; }
        _kommt[s]--; Frei[s] += e.C;
        KnotenPruefen(N.KVon[N.SKante[s]]);
    }

    public override int Position(int f)
    {
        int s = Spur[f], L = N.SLaenge[s]; long t = Jetzt;
        long x = t < _ein[f] ? -(_ein[f] - t) * Netz.VKreuz : (t - _ein[f]) * N.STempo[s];
        // Abfahrten von hinten durchgehen: die letzte, deren Welle schon hier ist, und die erste, die noch fehlt
        int n = _seq[f], ab = _sAb[s]; long grenze = long.MaxValue;
        long vorne = ab < n ? _sum[Kopf[s]] : _sum[f];      // vorderstes noch wartendes Fahrzeug
        if (ab <= n) grenze = L - (_sum[f] - vorne);
        for (int j = ab - 1; j >= 0 && ab - j <= _vMaske[s]; j--)
        {
            int v = _vStart[s] + (j & _vMaske[s]); long welle = _vZeit[v] + (long)(n - j) * Netz.Reaktion;
            if (welle <= t) { grenze = Math.Min(grenze, L - (_sum[f] - _vSum[v]) + (t - welle) * Netz.VKreuz); break; }
            grenze = Math.Min(grenze, L - (_sum[f] - _vSum[v]));
        }
        return (int)Math.Min(x, grenze);
    }
}
