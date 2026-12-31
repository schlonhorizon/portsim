using System;

namespace Portsim.Betrieb;

/// <summary>Prüfsummen je Bereich. Weicht etwas ab, sieht man gleich, wo.</summary>
public readonly record struct Summen(ulong Bau, ulong Fahren, ulong Ladung, ulong Krane)
{
    public ulong Alles { get { var p = new Pruefsumme(); p.Wert((long)Bau); p.Wert((long)Fahren); p.Wert((long)Ladung); p.Wert((long)Krane); return p.Ergebnis; } }
}

public sealed partial class Hafen
{
    public Summen Summe()
    {
        var bau = new Pruefsumme();
        bau.Wert(Takt);
        bau.Wert(Zeitversatz);
        bau.Wert(Feste.Count);
        bau.Wert((long)Netz.Summe());
        foreach (int w in Werte) bau.Wert(w);
        foreach (int n in _baufolge) bau.Wert(n);
        if (Baustelle is { } b) { bau.Wert(b.Anlage.Nr); bau.Wert(b.Seit); bau.Wert(b.Los); bau.Wert(b.FestUm); }
        foreach (var a in Anlagen) { bau.Wert(a.Nr); bau.Wert((int)a.Teil.Art * 100 + (int)a.Phase * 10 + (a.Raeumt ? 1 : 0)); bau.Wert(a.Teil.X); bau.Wert(a.Teil.Y); bau.Wert(a.Werk?.Nummer ?? -1); }
        foreach (var l in Linien) bau.Wert(l.Kran * 100_000L + (l.Ziel + 1) * 10L + (int)l.Stellung);

        var fahren = new Pruefsumme();
        fahren.Wert(_naechstes);
        fahren.Wert(_reihe.Count - _stelle);
        foreach (var f in Fahrzeuge)
        {
            fahren.Wert(f.Nummer * 16L + f.Art.Nummer);
            fahren.Wert(f.Ort * 1000L + f.Heim);
            fahren.Wert((int)f.Phase * 4 + (f.Faehrt ? 1 : 0) + (f.Verkauft ? 2 : 0));
            fahren.Wert(f.Ziel * 100_000L + f.Quelle);
            fahren.Wert(f.Partner * 16L + f.Schrittnr % 16);
            fahren.Wert(f.WartetSeit);
            fahren.Wert(f.StehtSeit);
            fahren.Wert(f.FestSeit);
            fahren.Wert(f.FertigUm);
            fahren.Wert(f.WiederUm);
            fahren.Wert(f.PauseBis);
            fahren.Wert(f.Schritt);
            fahren.Wert(f.Mm);
            fahren.Wert(f.Tempo);
            fahren.Wert(f.Lage.X);
            fahren.Wert(f.Lage.Y);
            fahren.Wert(f.Lage.Richtung * 65536L + f.Lage.Hinten);
        }
        Felder.Zustand(ref fahren);

        var ladung = new Pruefsumme();
        ladung.Wert(_zufall.Stand);
        ladung.Wert(_naechsterContainer);
        ladung.Wert(_abholStueck);
        ladung.Wert(_abholKg);
        for (int w = 0; w < Angekommen.Length; w++) { ladung.Wert(Angekommen[w]); ladung.Wert(Abgefahren[w]); ladung.Wert(VomWerkzeug[w]); }
        foreach (var c in Container) { ladung.Wert(c.Nr); ladung.Wert((int)c.Ort * 10_000L + c.Bei); ladung.Wert(c.Saeule * 100L + c.Lage); ladung.Wert(c.Lager * 2L + (c.Vergeben ? 1 : 0)); }
        foreach (var f in Fahrzeuge) { ladung.Wert(f.Kg); ladung.Wert(f.Ware * 16L + f.Will); ladung.Wert(f.Zusage); ladung.Wert(f.Container?.Nr ?? -1); ladung.Wert(f.Holt?.Nr ?? -1); }
        foreach (var a in Anlagen)
        {
            if (a is Lager l) { ladung.Wert(l.Bestand); ladung.Wert(l.Unterwegs); ladung.Wert(l.Annahme ? 1 : 0); }
            if (a is Halde h) { ladung.Wert(h.Kg); ladung.Wert(h.Unterwegs); ladung.Wert(h.Zugesagt); ladung.Wert(h.Ware * 2 + (h.Annahme ? 1 : 0)); }
        }
        foreach (var d in Draussen) { ladung.Wert(d.Ware); ladung.Wert(d.Seit); }

        var krane = new Pruefsumme();
        foreach (var s in Schiffe) { krane.Wert(s.Nr); krane.Wert((int)s.Phase); krane.Wert(s.Kran); krane.Wert(s.FertigUm); krane.Wert(s.Kg); krane.Wert(s.Container.Count); foreach (var (g, m) in s.Reserviert) krane.Wert(g * 1_000_000_000L + m); }
        foreach (var a in Anlagen)
            if (a is Kran k) { krane.Wert(k.Nr); krane.Wert((int)k.Zustand * 10 + (int)k.Wahl.Art); krane.Wert(k.FertigUm); krane.Wert(k.Wahl.Ziel); krane.Wert(k.Kg); krane.Wert(k.Container?.Nr ?? -1); krane.Wert(k.Arbeit); krane.Wert(k.Gewartet[1]); }
        return new(bau.Ergebnis, fahren.Ergebnis, ladung.Ergebnis, krane.Ergebnis);
    }
}
