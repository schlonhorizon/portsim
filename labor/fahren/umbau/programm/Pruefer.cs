using System;
using System.Collections.Generic;

namespace Portsim.Umbauversuch.Programm;

/// <summary>
/// Schaut nur von außen zu. Kennt weder Reservierungen noch Pläne, nur die echten Umrisse in jedem Takt.
/// Neue Mauern zählen von dem Takt an, in dem sie stehen: Dann wird jedes Fahrzeug nachgemessen, auch wer parkt.
/// Meldet Berührungen mit Fahrzeugen und Hindernissen, Sprünge, zu schnelles Fahren und Fahrzeuge, die mitten auf der Fläche auftauchen oder verschwinden.
/// </summary>
internal sealed class Pruefer
{
    private readonly record struct Kasten(int X, int Y, int C, int S, int Lang, int Breit);
    private sealed class Bild
    {
        public Lage Lage;
        public bool Neu = true, Bewegt;
        public Kasten[] Kaesten = [];
        public int Mx, My;
        public long Gesehen;
    }

    private readonly Welt _w;
    private readonly List<Kasten> _fest = [];
    private readonly Dictionary<Fahrzeug, Bild> _bilder = [];
    private readonly List<(Fahrzeug F, Bild B)> _jetzt = [];

    public long Zusammenstoesse, Hindernis, Spruenge, ZuSchnell, Aufgetaucht, Verschwunden, Geprueft;
    public int HoechstesTempo;
    public List<string> Meldungen { get; } = [];

    private int _stand = -1;
    private long _geschleppt;

    public Pruefer(Welt w)
    {
        _w = w;
    }

    private static void Setze(Fahrzeug f, Bild b)
    {
        var t = f.Art.Teile;
        if (b.Kaesten.Length != t.Length) b.Kaesten = new Kasten[t.Length];
        long mx = 0, my = 0;
        for (int i = 0; i < t.Length; i++)
        {
            int w = t[i].Anhaenger ? b.Lage.Hinten : b.Lage.Richtung, c = Zahl.Cos(w), s = Zahl.Sin(w), m = (t[i].Vorn + t[i].Hinten) / 2;
            b.Kaesten[i] = new Kasten(b.Lage.X + Zahl.Mal(m, c), b.Lage.Y + Zahl.Mal(m, s), c, s, (t[i].Vorn - t[i].Hinten) / 2, t[i].Halb);
            mx += b.Kaesten[i].X;
            my += b.Kaesten[i].Y;
        }
        (b.Mx, b.My) = ((int)(mx / t.Length), (int)(my / t.Length));
    }

    /// <summary>Überdecken sich die Rechtecke? Mit etwas Rand messen, um knappe Fälle zu zählen.</summary>
    private static bool Ueberdeckt(in Kasten a, in Kasten b, int rand)
    {
        long dx = b.X - a.X, dy = b.Y - a.Y;
        long cc = Math.Abs((long)a.C * b.C + (long)a.S * b.S) >> Zahl.Bits, cs = Math.Abs((long)a.S * b.C - (long)a.C * b.S) >> Zahl.Bits;
        if (Math.Abs(dx * a.C + dy * a.S) > ((long)(a.Lang + rand) << Zahl.Bits) + b.Lang * cc + b.Breit * cs) return false;
        if (Math.Abs(dy * a.C - dx * a.S) > ((long)(a.Breit + rand) << Zahl.Bits) + b.Lang * cs + b.Breit * cc) return false;
        if (Math.Abs(dx * b.C + dy * b.S) > ((long)(b.Lang + rand) << Zahl.Bits) + a.Lang * cc + a.Breit * cs) return false;
        return Math.Abs(dy * b.C - dx * b.S) <= ((long)(b.Breit + rand) << Zahl.Bits) + a.Lang * cs + a.Breit * cc;
    }

    private void Melde(ref long zaehler, string was)
    {
        zaehler++;
        if (Meldungen.Count < 12) Meldungen.Add($"Takt {_w.Takt}: {was}");
    }

    /// <summary>Der Abschleppwagen stellt es auf seinen Stammplatz. Von dort kann es noch im selben Takt losfahren.</summary>
    private bool AmStammplatz(Fahrzeug f)
    {
        if (f.Heim < 0) return false;
        var heim = _w.Flaeche.Platz(f.Heim).Lage(f.Art);
        return Math.Abs(f.Lage.X - heim.X) < 1000 && Math.Abs(f.Lage.Y - heim.Y) < 1000;
    }

    private static string Kurz(Fahrzeug f) => $"{f.Art.Name} {f.Nummer} ({f.Phase}{(f.Faehrt ? ", fährt" : "")}) bei {f.Lage.X / 1000}/{f.Lage.Y / 1000}";

    public void Takt()
    {
        _jetzt.Clear();
        bool umgebaut = _stand != _w.FesteStand || _fest.Count == 0;
        if (umgebaut)
        {
            _stand = _w.FesteStand;
            _fest.Clear();
            foreach (var h in _w.Feste) _fest.Add(new Kasten(h.X, h.Y, Zahl.Cos(h.Winkel), Zahl.Sin(h.Winkel), h.HalbLang, h.HalbBreit));
        }
        bool geschleppt = (_w.Zaehler.Abgeschleppt + _w.Zaehler.Zugebaut) != _geschleppt;
        _geschleppt = (_w.Zaehler.Abgeschleppt + _w.Zaehler.Zugebaut);
        foreach (var f in _w.Fahrzeuge)
        {
            if (!_bilder.TryGetValue(f, out var b)) _bilder[f] = b = new Bild();
            var alt = b.Lage;
            b.Bewegt = b.Neu || alt != f.Lage;
            b.Lage = f.Lage;
            if (b.Bewegt) Setze(f, b);
            if (b.Neu)
            {
                if (_w.Takt > 1 && !Draussen(f.Lage) && !(geschleppt && AmStammplatz(f))) Melde(ref Aufgetaucht, "taucht auf: " + Kurz(f));
            }
            else if (b.Bewegt)
            {
                long dx = f.Lage.X - alt.X, dy = f.Lage.Y - alt.Y;
                int weit = (int)Zahl.Wurzel(dx * dx + dy * dy);
                HoechstesTempo = Math.Max(HoechstesTempo, weit * 2);
                if (weit > Tempo.V[f.Art.Stufe] / 2 + 60) Melde(ref weit > 6000 ? ref Spruenge : ref ZuSchnell, $"{weit} mm in einem Takt von {alt.X / 1000}/{alt.Y / 1000}: {Kurz(f)} Ort {f.Ort} Schritt {f.Schritt}/{f.Mm} von {f.Weg?.Schritte}, Weg ab {f.Weg?.Lagen[0]}");
                // Mehr als 25 Grad in einer halben Sekunde dreht kein Fahrzeug
                if (Math.Abs(Zahl.Diff(f.Lage.Richtung, alt.Richtung)) > 4551) Melde(ref Spruenge, "dreht sich sprunghaft: " + Kurz(f));
            }
            b.Neu = false;
            b.Gesehen = _w.Takt;
            _jetzt.Add((f, b));
        }
        for (int i = 0; i < _jetzt.Count; i++)
        {
            var (f, a) = _jetzt[i];
            if (!a.Bewegt && !umgebaut) continue;
            Geprueft++;
            for (int k = 0; k < _jetzt.Count; k++)
            {
                var (g, b) = _jetzt[k];
                if (k == i || (b.Bewegt || umgebaut) && k < i) continue;
                if (Math.Abs(a.Mx - b.Mx) > 24_000 || Math.Abs(a.My - b.My) > 24_000) continue;
                bool stoss = false;
                foreach (var p in a.Kaesten) foreach (var q in b.Kaesten) stoss |= Ueberdeckt(p, q, 0);
                if (stoss) Melde(ref Zusammenstoesse, $"{Kurz(f)} berührt {Kurz(g)}");
            }
            foreach (var h in _fest)
                foreach (var p in a.Kaesten)
                    if (Ueberdeckt(p, h, 0)) { Melde(ref Hindernis, $"{Kurz(f)} berührt Hindernis bei {h.X / 1000}/{h.Y / 1000}"); break; }
        }
        if (_bilder.Count > _jetzt.Count)
        {
            var weg = new List<Fahrzeug>();
            foreach (var (f, b) in _bilder) if (b.Gesehen != _w.Takt) weg.Add(f);
            foreach (var f in weg)
            {
                // Ein gemeldeter Abschleppwagen darf ein stehendes Fahrzeug holen
                if (!Draussen(f.Lage) && !(geschleppt && !f.Faehrt)) Melde(ref Verschwunden, "verschwindet: " + Kurz(f));
                _bilder.Remove(f);
            }
        }
    }

    /// <summary>Auf der Straße jenseits des Zauns. Fahrzeuge kommen und gehen nur dort.</summary>
    private bool Draussen(in Lage l)
    {
        foreach (var p in _w.Flaeche.Alle) if (p.Art is Platzart.Einfahrt or Platzart.Ausfahrt && Math.Abs(p.X - l.X) < 15_000 && Math.Abs(p.Y - l.Y) < 15_000) return true;
        return false;
    }
}
