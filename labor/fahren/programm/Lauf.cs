using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Portsim.Fahrversuch.Programm;

/// <summary>Was ein Lauf rechnen soll.</summary>
internal sealed record Auftrag(string Flaeche, bool Felder, int Fahrzeuge, long Startwert, int Stunden)
{
    /// <summary>Ohne vorgerechnete Wege.</summary>
    public static bool Kalt;
    public string Name => $"{Flaeche}-{(Felder ? "zeitfenster" : "ausweichen")}-{Fahrzeuge}-s{Startwert}-h{Stunden}";

    /// <summary>Aufteilung der Flotte: ein Sechstel Reach Stacker, knapp ein Drittel Zugmaschinen, der Rest Lkw.</summary>
    public (int Stapler, int Zuege, int Lkw) Flotte()
    {
        int stapler = Math.Clamp(Fahrzeuge / 6, 2, Flaeche == "eng" ? 6 : 16), zuege = Math.Min(Fahrzeuge * 3 / 10, Flaeche == "eng" ? 14 : 45);
        return (stapler, zuege, Fahrzeuge - stapler - zuege);
    }

    public Welt Baue(Wege? wege = null, Flaeche? f = null)
    {
        f ??= Flaeche == "eng" ? Portsim.Fahrversuch.Flaeche.Eng() : Portsim.Fahrversuch.Flaeche.Normal();
        var (s, z, l) = Flotte();
        wege ??= Kalt ? null : Vorrat.Lies(f);
        return new Welt(f, Felder, s, z, l, Startwert, wege);
    }
}

/// <summary>Sammelt, wie lange Fahrzeuge stehen und warum.</summary>
internal sealed class Statistik
{
    /// <summary>Längster Stillstand in Takten: unterwegs, wartet auf Weg oder Platz, wartet auf Reach Stacker, wartet auf Kran.</summary>
    public long Unterwegs, WartetPlatz, WartetStapler, WartetKran;
    public string WoUnterwegs = "", WoPlatz = "", WoStapler = "";
    public long Messungen, Da, Bewegt, UnterwegsSteht, UnterwegsAlle;
    /// <summary>Wie oft jemand länger als 30 Minuten stand: unterwegs, vor Weg oder Platz, beim Reach Stacker, beim Kran.</summary>
    public long[] Ueber30 = new long[4];

    public void Nimm(Welt w)
    {
        Messungen++;
        Da += w.Fahrzeuge.Count;
        foreach (var f in w.Fahrzeuge)
        {
            if (f.Tempo > 0) Bewegt++;
            if (f.Faehrt) { UnterwegsAlle++; if (f.Tempo == 0) UnterwegsSteht++; }
            long steht = w.Takt - f.StehtSeit;
            if (f.Phase is Phase.WirdBedient or Phase.Arbeitet || f.Phase == Phase.Bereit && !f.Faehrt) continue;
            string wo = $"{f.Art.Name} {f.Nummer} {f.Phase} bei {f.Lage.X / 1000}/{f.Lage.Y / 1000}, Tag {w.Takt / Welt.TakteJeTag + 1}";
            // Losgeschickt, aber noch keinen Meter gefahren: Das zählt noch zu dem, worauf es vorher wartete
            var ort = w.Flaeche.Plaetze[f.Faehrt ? f.Von : f.Ort].Art;
            bool nochNicht = f.Faehrt && f.Schritt == 0 && f.Mm == 0;
            int art = f.Faehrt && !nochNicht ? 0 : f.Phase == Phase.AmLager ? 2 : f.Phase is Phase.AmKran || f.Phase == Phase.WillZumKran && ort is Platzart.Stellplatz or Platzart.Kranschlange ? 3 : 1;
            if (steht is >= 3600 and < 3610) Ueber30[art]++;
            if (f.Faehrt && !nochNicht) { if (steht > Unterwegs) (Unterwegs, WoUnterwegs) = (steht, wo); }
            else if (f.Phase == Phase.AmLager) { if (steht > WartetStapler) (WartetStapler, WoStapler) = (steht, wo); }
            else if (f.Phase is Phase.AmKran or Phase.WillZumKran && ort is Platzart.Stellplatz or Platzart.Kranschlange) WartetKran = Math.Max(WartetKran, steht);
            else if (steht > WartetPlatz) (WartetPlatz, WoPlatz) = (steht, wo);
        }
    }

    public static string Min(long takte) => $"{takte / 120.0:0.0} min";
}

internal static class Laeufer
{
    public sealed record Ergebnis(Auftrag Auftrag, Statistik S, Pruefer P, Welt W, ulong Summe, ulong Kette, double Sekunden);

    public static Ergebnis Laufe(Auftrag a, bool pruefen = true, Action<Welt>? jeTakt = null, Welt? welt = null)
    {
        var w = welt ?? a.Baue();
        var p = new Pruefer(w);
        var s = new Statistik();
        var kette = new Pruefsumme();
        var uhr = Stopwatch.StartNew();
        long bis = a.Stunden * 7200L;
        while (w.Takt < bis)
        {
            w.Schritt();
            if (pruefen) p.Takt();
            if (w.Takt % 10 == 0) s.Nimm(w);
            if (w.Takt % 7200 == 0) kette.Wert((long)w.Summe());
            if (a.Stunden >= 72 && w.Takt % Welt.TakteJeTag == 0) Console.WriteLine($"Tag {w.Takt / Welt.TakteJeTag}: {kette.Ergebnis:x16}, Umschläge {w.Zaehler.Umschlag}, Zusammenstöße {p.Zusammenstoesse}, längster Stillstand {Statistik.Min(Math.Max(Math.Max(s.Unterwegs, s.WartetPlatz), Math.Max(s.WartetStapler, s.WartetKran)))}, {uhr.Elapsed.TotalSeconds:0} s");
            jeTakt?.Invoke(w);
        }
        return new Ergebnis(a, s, p, w, w.Summe(), kette.Ergebnis, uhr.Elapsed.TotalSeconds);
    }

    /// <summary>Wer steht am Ende, und warum?</summary>
    public static string Lagebild(Welt w) => string.Join("\n", w.Fahrzeuge.OrderBy(f => f.StehtSeit).Take(45).Select(f =>
        $"  {f.Art.Name} {f.Nummer} {f.Phase}{(f.Faehrt ? " fährt" : "")} Ort {f.Ort} {w.Flaeche.Plaetze[f.Ort].Art} Soll {f.Soll} steht {(w.Takt - f.StehtSeit) / 120} min Grund {f.Grund} Platz {f.GrundPlatz} Partner {f.Partner} vor {f.BlockiertVon} bei {f.Lage.X / 1000}/{f.Lage.Y / 1000}"));

    public static string Bericht(Ergebnis e)
    {
        var (s, p, w, z) = (e.S, e.P, e.W, e.W.Zaehler);
        double stunden = w.Takt / 7200.0, m = Math.Max(1, s.Messungen);
        var (st, zu, lk) = e.Auftrag.Flotte();
        return $"""
            == {e.Auftrag.Name}: {stunden / 24:0.0} Tage, {e.Sekunden:0} s gerechnet
               auf der Fläche {s.Da / m:0} (Reach Stacker {st}, Zugmaschinen {zu}, Lkw {lk}), davon fahren {s.Bewegt / m:0.0}, unterwegs angehalten {s.UnterwegsSteht / m:0.0}
               Umschläge je Stunde {z.Umschlag / stunden:0}, Fahrten je Stunde {z.Fahrten / stunden:0}
               längster Stillstand: unterwegs {Statistik.Min(s.Unterwegs)}, wartet auf Weg oder Platz {Statistik.Min(s.WartetPlatz)}, auf Reach Stacker {Statistik.Min(s.WartetStapler)}, auf Kran {Statistik.Min(s.WartetKran)}
                 länger als 30 min standen: unterwegs {s.Ueber30[0]}, vor Weg oder Platz {s.Ueber30[1]}, bei Reach Stacker {s.Ueber30[2]}, bei Kran {s.Ueber30[3]}
                 unterwegs: {s.WoUnterwegs} | Platz: {s.WoPlatz} | Stapler: {s.WoStapler}
               Zusammenstöße {p.Zusammenstoesse}, mit Hindernis {p.Hindernis}, Sprünge {p.Spruenge}, zu schnell {p.ZuSchnell}, aufgetaucht {p.Aufgetaucht}, verschwunden {p.Verschwunden}, geprüfte Lagen {p.Geprueft:N0}
               kein Zeitplan {z.KeinPlan}, ausgewichen {z.Ausgewichen}, zurückgesetzt {z.Zurueckgesetzt}, Ringe {z.Ringe}, umsonst gewartet {z.Umsonst}, vom Hof gefahren ohne Platz {z.Aufgegeben}, eigene Wege {z.Eigene}, Wege im Speicher {w.Wege.Anzahl}
               Prüfsumme {e.Kette:x16}{(w.Verfahren is Felder q && q.Fest() is { Length: > 0 } fest ? "  sitzen fest:" + fest : "")}
            {string.Join("\n", p.Meldungen.Select(t => "     ! " + t))}
            """;
    }
}
