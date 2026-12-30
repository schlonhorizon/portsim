using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Portsim.Umbauversuch.Programm;

/// <summary>Was ein Lauf rechnen soll.</summary>
internal sealed record Auftrag(string Flaeche, int Fahrzeuge, long Startwert)
{
    /// <summary>Takte vom Beginn der Rechnung bis zur Übernahme: 3 s Echtzeit bei Faktor 30.</summary>
    public int Vorlauf { get; init; } = 180;
    public int Nachlauf { get; init; } = 1800;
    public int Kerne { get; init; } = Mehrkern.Ueblich;

    /// <summary>Reach Stacker, Fahrzeuge für die Krane, Lkw.</summary>
    public (int Stapler, int Zuege, int Lkw) Flotte() => Flaeche switch
    {
        "normal" => Teile(Math.Clamp(Fahrzeuge / 6, 2, 16), Math.Min(Fahrzeuge * 3 / 10, 45)),
        "eng" => Teile(Math.Clamp(Fahrzeuge / 6, 2, 6), Math.Min(Fahrzeuge * 3 / 10, 14)),
        "hafen-a" => Teile(4, 3),
        "hafen-b" => Teile(0, Math.Min(Fahrzeuge * 2 / 5, 28)),
        _ => Teile(0, Math.Min(Fahrzeuge / 3, 24)),
    };
    private (int, int, int) Teile(int s, int z) => (s, z, Fahrzeuge - s - z);

    /// <summary>So viele passen: 60 überall, wo es geht, sonst so viele, dass es noch fließt.</summary>
    public static int Ueblich(string flaeche) => flaeche switch { "eng" => 20, "hafen-a" => 14, _ => 60 };
}

/// <summary>Eine Welt samt dem, der darin umbaut.</summary>
internal sealed class Betrieb
{
    public readonly Welt Welt;
    public readonly Nebenher Hintergrund = new();
    public readonly List<Baustelle> Fertig = [];
    public readonly Dictionary<string, int> Arten = [];
    private readonly Nummern _nummern = new();
    private readonly Bauzufall _bau;
    private readonly Zufall _wann;
    private long _naechster = 1200;
    private Baustelle? _laeuft;
    public readonly Auftrag Auftrag;
    public bool Bauen = true;
    /// <summary>So oft passte gerade gar nichts.</summary>
    public int Ohne;
    /// <summary>Dauer des Befehls und des Takts der Übernahme in ms reiner Rechenzeit, ohne Warten auf die Wege.</summary>
    public readonly List<double> Befehl = [], Uebernahme = [];

    public Betrieb(Auftrag a, IHintergrund? hintergrund = null, ILaeufer? laeufer = null)
    {
        Auftrag = a;
        System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(Rechenuhr).TypeHandle); // eicht sich hier, das soll nicht mitzählen
        var l = laeufer ?? new Mehrkern(a.Kerne);
        var f = Grundriss.Baue(a.Flaeche, _nummern, l);
        var (s, z, lk) = a.Flotte();
        Welt = new Welt(f, Netz.Baue(f, l), l, hintergrund ?? Hintergrund, s, z, lk, a.Startwert) { Nachlauf = a.Nachlauf };
        _bau = new Bauzufall(new Zufall(a.Startwert * 1009), _nummern, f);
        _wann = new Zufall(a.Startwert * 2003);
    }

    /// <summary>Ein Takt, vorher vielleicht ein Baubefehl.</summary>
    public void Schritt()
    {
        if (Bauen && _laeuft == null && Welt.Takt >= _naechster)
        {
            var u = _bau.Naechster(Welt.Flaeche);
            double t = Rechenuhr.Jetzt();
            if (u == default) { _naechster = Welt.Takt + 20; Ohne++; }
            else if (Welt.Baue(u, Auftrag.Vorlauf))
            {
                Befehl.Add(Rechenuhr.Jetzt() - t);
                _laeuft = Welt.Baustelle;
                Arten[u.ToString()] = Arten.GetValueOrDefault(u.ToString()) + 1;
            }
        }
        if (_laeuft is { Uebernommen: false, Los: >= 0 } b && Welt.Takt + 1 >= b.Los + b.Vorlauf)
        {
            Hintergrund.Warte();
            double t = Rechenuhr.Jetzt();
            Welt.Schritt();
            Uebernahme.Add(Rechenuhr.Jetzt() - t);
        }
        else Welt.Schritt();
        if (_laeuft is { Fertig: >= 0 } fertig)
        {
            if (fertig.Umbau.Weg != null) _nummern.Zurueck(fertig.Umbau.Weg);
            Fertig.Add(fertig);
            _laeuft = null;
            _naechster = Welt.Takt + _wann.Zwischen(10, 240);
        }
    }
}

/// <summary>Sammelt, wie lange Fahrzeuge stehen.</summary>
internal sealed class Statistik
{
    public long Messungen, Da, Bewegt, Unterwegs, LaengsterUnterwegs, LaengsterPlatz;
    public string WoPlatz = "";
    public int Ueber30;

    public void Nimm(Welt w)
    {
        Messungen++;
        Da += w.Fahrzeuge.Count;
        foreach (var f in w.Fahrzeuge)
        {
            if (f.Tempo > 0) Bewegt++;
            if (f.Faehrt) Unterwegs++;
            if (f.Phase is Phase.WirdBedient or Phase.Arbeitet || f.Phase == Phase.Bereit && !f.Faehrt) continue;
            long steht = w.Takt - f.StehtSeit;
            if (steht is >= 3600 and < 3610) Ueber30++;
            if (f.Faehrt && (f.Schritt > 0 || f.Mm > 0)) LaengsterUnterwegs = Math.Max(LaengsterUnterwegs, steht);
            else if (steht > LaengsterPlatz) (LaengsterPlatz, WoPlatz) = (steht, $"{f.Art.Name} {f.Nummer} {f.Phase} auf {w.Ort(f).Art} Grund {f.Grund}");
        }
    }
}

internal static class Laufen
{
    public static string Min(long takte) => $"{takte / 120.0:0.0} min";
    public static double P(List<double> z, double p) { if (z.Count == 0) return 0; var s = z.Order().ToList(); return s[Math.Min(s.Count - 1, (int)(s.Count * p / 100))]; }

    /// <summary>Läuft, bis so viele Umbauten fertig sind, oder ohne Umbauten so viele Stunden.</summary>
    public static int Laufe(Auftrag a, int umbauten, double stunden, bool lagebild)
    {
        var b = new Betrieb(a) { Bauen = umbauten > 0 };
        var (w, p, s) = (b.Welt, new Pruefer(b.Welt), new Statistik());
        var kette = new Pruefsumme();
        var uhr = Stopwatch.StartNew();
        while (umbauten > 0 ? b.Fertig.Count < umbauten : w.Takt < stunden * 7200)
        {
            b.Schritt();
            p.Takt();
            if (w.Takt % 10 == 0) s.Nimm(w);
            if (w.Takt % 7200 == 0) kette.Wert((long)w.Summe());
        }
        kette.Wert((long)w.Summe());
        double std = w.Takt / 7200.0, m = Math.Max(1, s.Messungen);
        var (st, zu, lk) = a.Flotte();
        Console.WriteLine($"== {a.Flaeche}, {a.Fahrzeuge} Fahrzeuge (Reach Stacker {st}, am Kran {zu}, Lkw {lk}), Startwert {a.Startwert}: {std:0.0} Stunden Spielzeit in {uhr.Elapsed.TotalSeconds:0} s");
        Console.WriteLine($"   auf der Fläche {s.Da / m:0}, unterwegs {s.Unterwegs / m:0.0}, davon in Bewegung {s.Bewegt / m:0.0}. Umschläge je Stunde {w.Zaehler.Umschlag / std:0}, Fahrten je Stunde {w.Zaehler.Fahrten / std:0}");
        Console.WriteLine($"   Zusammenstöße {p.Zusammenstoesse}, mit Hindernis {p.Hindernis}, Sprünge {p.Spruenge}, zu schnell {p.ZuSchnell}, aufgetaucht {p.Aufgetaucht}, verschwunden {p.Verschwunden}, geprüfte Lagen {p.Geprueft:N0}");
        Console.WriteLine($"   längster Stillstand: unterwegs {Min(s.LaengsterUnterwegs)}, wartend {Min(s.LaengsterPlatz)} ({s.WoPlatz}), über 30 min {s.Ueber30}. Vom Hof ohne Platz {w.Zaehler.Aufgegeben}, abgeschleppt vor Abriss {w.Zaehler.Abgeschleppt}, zugebaut {w.Zaehler.Zugebaut}");
        if (b.Fertig.Count > 0)
        {
            var d = b.Hintergrund.Dauer;
            var leer = b.Fertig.Where(x => x.Umbau.Weg != null).Select(x => (x.Los - x.Seit) / 2.0).ToList();
            var fest = b.Fertig.Where(x => x.Umbau.Dazu != null).Select(x => (x.FestUm - x.Seit) / 2.0).ToList();
            Console.WriteLine($"   {b.Fertig.Count} Umbauten ({b.Ohne}-mal passte nichts): {string.Join(", ", b.Arten.OrderBy(x => x.Key).Select(x => $"{x.Key} {x.Value}"))}");
            Console.WriteLine($"   Wege wieder da: Mitte {P(d, 50):0} ms, 95 % {P(d, 95):0} ms, längste {P(d, 100):0} ms. Baubefehl: Mitte {P(b.Befehl, 50):0.0} ms, längster {P(b.Befehl, 100):0.0} ms. Takt der Übernahme: Mitte {P(b.Uebernahme, 50):0.0} ms, 95 % {P(b.Uebernahme, 95):0.0} ms, längster {P(b.Uebernahme, 100):0.0} ms");
            Console.WriteLine($"   Kürzere Wege übernommen {w.Zaehler.Nachgebessert}-mal, sonst kam vorher der nächste Umbau. Rechnung dafür: längste {P(b.Hintergrund.Nachbessern, 100):0} ms. Auf Rechnungen gewartet insgesamt {b.Hintergrund.Gewartet / 1000:0} s");
            Console.WriteLine($"   Spielzeit bis neue Mauern stehen: Mitte {P(fest, 50):0} s, 95 % {P(fest, 95):0} s, längste {P(fest, 100):0} s. Bis ein Bauwerk vor dem Abriss leer ist: Mitte {P(leer, 50):0} s, 95 % {P(leer, 95):0} s, längste {P(leer, 100):0} s");
        }
        Console.WriteLine($"   Prüfsumme {kette.Ergebnis:x16}");
        foreach (string t in p.Meldungen) Console.WriteLine("     ! " + t);
        if (lagebild) foreach (var f in w.Fahrzeuge.OrderBy(f => f.StehtSeit).Take(25))
            Console.WriteLine($"  {f.Art.Name} {f.Nummer} {f.Phase}{(f.Faehrt ? " fährt" : "")} auf {w.Ort(f).Art} steht {(w.Takt - f.StehtSeit) / 120} min Grund {f.Grund} wegen {(f.GrundPlatz >= 0 && w.Flaeche.Alle.Any(q => q.Nummer == f.GrundPlatz) ? $"{w.Flaeche.Platz(f.GrundPlatz).Art} {w.Flaeche.Platz(f.GrundPlatz).X / 1000}/{w.Flaeche.Platz(f.GrundPlatz).Y / 1000}" : "-")} Partner {f.Partner} bei {f.Lage.X / 1000}/{f.Lage.Y / 1000}");
        if (lagebild)
            foreach (var f in w.Fahrzeuge.Where(f => !f.Faehrt && w.Takt - f.StehtSeit > 1200))
                foreach (int nach in f.Heim >= 0 ? [f.Heim] : w.Flaeche.Alle.Where(q => q.Art == Platzart.Ausfahrt).Select(q => q.Nummer).ToArray())
                    for (int v = 0; v < Netz.Varianten; v++)
                        Console.WriteLine($"  {f.Art.Name} {f.Nummer} hinaus/heim {v}: " + (w.Netz.Hole(f.Ort, nach, v) is { } r ? $"{r.Kosten / 1000} m, im Weg " + string.Join(", ", w.Flaeche.Alle.Where(q => q.Nummer != f.Ort && r.Beruehrt.Hat(q.Nummer) && w.Besetzt.Hat(q.Nummer)).Select(q => $"{q.Art} {q.X / 1000}/{q.Y / 1000}")) : "kein Weg"));
        return p.Zusammenstoesse + p.Hindernis + p.Spruenge + p.ZuSchnell + p.Aufgetaucht + p.Verschwunden == 0 ? 0 : 1;
    }
}
