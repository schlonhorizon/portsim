using System;

namespace Portsim.Test2;

/// Rechenart A: jedes Fahrzeug in jedem Takt. Anfahren, Bremsen und Folgen nach der Formel von Krauß (sicheres Tempo).
public sealed class RechnungA : Verkehr
{
    public const int Takt = 500;
    const int Beschl = 1_000, Brems = 2_000;    // mm/s²
    const int Raster = 64, MaxWeg = 192_000;
    static readonly int[] Sicher = Tabelle();   // sicheres Tempo (mm/s) je freiem Weg

    readonly int[] _pos, _v; readonly long[] _bis; readonly byte[] _st; readonly long[] _schritt; readonly int[] _her; // _her: Spur, aus der es über die Kreuzung kommt
    readonly bool[] _neuPlatz;
    long _nr, _ringUhr;
    const byte Faehrt = 0, Haelt = 1, Wartet = 2, Darf = 3;

    static int[] Tabelle()
    {
        var t = new int[MaxWeg / Raster + 1];
        long bt = (long)Brems * Netz.Reaktion / 1000;
        for (int i = 0; i < t.Length; i++)
        {
            long x = bt * bt + 2L * Brems * i * Raster, w = 0;
            for (long bit = 1L << 30; bit > 0; bit >>= 1) if ((w + bit) * (w + bit) <= x) w += bit;
            t[i] = (int)(w - bt);
        }
        return t;
    }
    static int Tempo(int weg, int vVorne)
    {
        if (weg < 0) weg = 0;
        long w = weg + (long)vVorne * vVorne / (2 * Brems);
        return w >= MaxWeg ? int.MaxValue : Sicher[w / Raster];
    }

    public RechnungA(Netz n, int anzahl, ulong start) : base(n, anzahl, start)
    {
        _pos = new int[anzahl]; _v = new int[anzahl]; _bis = new long[anzahl]; _st = new byte[anzahl]; _schritt = new long[anzahl]; _her = new int[anzahl];
        _neuPlatz = new bool[n.Spuren];
        Array.Fill(_her, -1);
        Aufstellen(start);
    }
    public override void Zustand(Speicher s)
    {
        base.Zustand(s);
        s.Feld(_pos); s.Feld(_v); s.Feld(_bis); s.Feld(_st); s.Feld(_schritt); s.Feld(_her); s.Feld(_neuPlatz); s.Wert(ref _nr); s.Wert(ref _ringUhr);
    }
    protected override void Einsetzen(int f, int s, int pos) => _pos[f] = pos;
    public override int Position(int f) => _pos[f];

    public override void Rechne(long bis) { while (Jetzt + Takt <= bis) Schritt(); }

    protected override void Erteilt(int s, int f) { _st[f] = Darf; _neuPlatz[s] = false; }
    protected override void Gewartet(int s, int f, Grund g)
    {
        if (g != Grund.Platz) { _neuPlatz[s] = false; return; }
        if (!_neuPlatz[s]) { _neuPlatz[s] = true; RingPruefen(s); }
    }

    void Schritt()
    {
        Jetzt += Takt; _nr++;
        for (int n = 0; n < N.Knoten; n++) if (WartAnz[n] > 0) KnotenPruefen(n);
        if (OffeneRinge > 0 && Jetzt >= _ringUhr) { _ringUhr = Jetzt + 10_000; RingeAufloesen(); }

        for (int s = 0; s < N.Spuren; s++)
        {
            int f = Kopf[s]; if (f < 0) continue;
            int L = N.SLaenge[s], vMax = N.STempo[s] * 1000;
            int vorn = -1;
            while (f >= 0)
            {
                int nach = Hinter[f];
                if (_schritt[f] == _nr) { vorn = f; f = nach; continue; }   // kam in diesem Takt schon über die Kreuzung
                _schritt[f] = _nr;
                int x = _pos[f], v = Math.Min(_v[f] + Beschl * Takt / 1000, vMax);
                if (x < 0) v = Math.Min(v, Netz.VKreuz * 1000);
                bool kopf = f == Kopf[s];
                if (!kopf) v = Math.Min(v, Tempo(_pos[vorn] - Laenge[vorn] - Netz.Luecke - x, _v[vorn]));
                else v = Math.Min(v, KopfTempo(f, s, L - x));
                x += v * Takt / 1000;
                if (kopf && _st[f] == Darf && x >= L) { Hinueber(f, s, x - L, v); f = nach; vorn = -1; continue; }
                if (x > L) x = L;
                _pos[f] = x; _v[f] = v;
                if (_her[f] >= 0 && x >= Laenge[f]) { Geraeumt(N.KVon[N.SKante[s]], _her[f], s); _her[f] = -1; }
                vorn = f; f = nach;
            }
        }
    }

    int KopfTempo(int f, int s, int rest)
    {
        int v = int.MaxValue, a = LetztAb[s];
        if (a >= 0)
        {   // das Heck des Vorgängers ragt vielleicht noch in diese Spur
            int g = rest + Netz.Kreuzungsweg + _pos[a] - Laenge[a] - Netz.Luecke;
            if (_her[a] != s || Spur[a] == s) LetztAb[s] = -1; else v = Tempo(g, _v[a]);
        }
        byte st = _st[f];
        if (st == Faehrt)
        {
            int kante = N.SKante[s];
            bool dienst = N.KDienstMax[kante] > 0 && (N.KArt[kante] != Art.Lade || N.KZiel[kante] == Ziel[f]);
            if (dienst)
            {
                if (rest < 500) { _st[f] = Haelt; _bis[f] = Jetzt + Dienst(f, kante); return 0; }
            }
            else if (rest < (long)_v[f] * _v[f] / (2 * Brems) + 2 * _v[f] + 1_000) { _st[f] = Wartet; Anmelden(f, s); }
            return Math.Min(v, Tempo(rest, 0));
        }
        if (st == Haelt) { if (Jetzt >= _bis[f]) { _st[f] = Wartet; Anmelden(f, s); } return 0; }
        if (st == Wartet) return Math.Min(v, Tempo(rest, 0));
        v = Math.Min(v, Tempo(rest, Netz.VKreuz * 1000));                   // auf Kreuzungstempo bremsen
        int w = Ende[ZielSpur[f]];
        if (w >= 0) v = Math.Min(v, Tempo(rest + Netz.Kreuzungsweg + _pos[w] - Laenge[w] - Netz.Luecke, _v[w]));
        return v;
    }

    void Hinueber(int f, int s, int ueber, int v)
    {
        Kopf[s] = Hinter[f]; if (Kopf[s] < 0) Ende[s] = -1;
        Frei[s] += Bedarf(f); LetztAb[s] = f;
        int z = ZielSpur[f];
        Anhaengen(f, z);
        _pos[f] = ueber - Netz.Kreuzungsweg; _v[f] = v; _her[f] = s; _st[f] = Faehrt;
    }
}
