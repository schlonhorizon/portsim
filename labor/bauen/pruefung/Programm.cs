using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Portsim.Labor.Bauen.Pruefung;

/// <summary>
/// Aufruf: Pruefung alles | nebenbei [Läufe] [Schritte] [Startwert] | flaechen [Netze] [Startwert] | formen | szenen | gasse | leuchten [Züge] [Startwert]
/// „nebenbei“ ist die Abnahme aus docs/BAUEN.md, Abschnitt 8, Punkt 1: tausende zufällige Eingriffe, und nichts, was nicht angefasst wurde, darf sich ändern.
/// </summary>
public static class Programm
{
    public static int Main(string[] a)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        string teil = a.Length > 0 ? a[0] : "alles";
        int fehler = 0;
        var uhr = Stopwatch.StartNew();
        if (teil is "alles" or "nebenbei")
            fehler += Nebenbei.Laufe(a.Length > 1 ? int.Parse(a[1]) : 40, a.Length > 2 ? int.Parse(a[2]) : 300, a.Length > 3 ? int.Parse(a[3]) : 1);
        if (teil is "alles" or "flaechen") fehler += Flaechen.Laufe(teil == "flaechen" && a.Length > 1 ? int.Parse(a[1]) : 3000, teil == "flaechen" && a.Length > 2 ? int.Parse(a[2]) : 1);
        if (teil is "alles" or "formen") fehler += Formen.Laufe();
        if (teil is "alles" or "szenen") fehler += Szenen.Laufe();
        if (teil is "alles" or "gasse") fehler += Gasse.Laufe(600, 1);
        if (teil is "alles" or "leuchten") fehler += Leuchten.Laufe(teil == "leuchten" && a.Length > 1 ? int.Parse(a[1]) : 12000, teil == "leuchten" && a.Length > 2 ? int.Parse(a[2]) : 1);
        Console.WriteLine(fehler == 0 ? $"\nAlles in Ordnung ({uhr.Elapsed.TotalSeconds:0.0} s)." : $"\n{fehler} FEHLER ({uhr.Elapsed.TotalSeconds:0.0} s).");
        return fehler == 0 ? 0 : 1;
    }
}

/// <summary>Zufall mit eigenem Startwert, damit jeder Lauf nachspielbar ist.</summary>
public sealed class Zufall(ulong start)
{
    private ulong _z = start * 0x9E3779B97F4A7C15UL + 0x1234567;

    public int Bis(int n)
    {
        _z ^= _z << 13; _z ^= _z >> 7; _z ^= _z << 17;
        return (int)((_z >> 11) % (ulong)Math.Max(1, n));
    }

    public int Von(int a, int b) => a + Bis(b - a + 1);
    public bool Jeder(int n) => Bis(n) == 0;
    public T Aus<T>(IReadOnlyList<T> liste) => liste[Bis(liste.Count)];
}

internal static class Nebenbei
{
    private static readonly Dictionary<string, int> Gruende = new();
    private static readonly Dictionary<BefehlArt, (int Ja, int Nein)> Zahlen = new();

    public static int Laufe(int laeufe, int schritte, int start)
    {
        int fehler = 0, eingriffe = 0, geprueft = 0;
        long hoehenproben = 0;
        var karte = new Karte();
        for (int lauf = 0; lauf < laeufe && fehler < 20; lauf++)
        {
            var z = new Zufall((ulong)(start + lauf));
            var bau = new Bau(karte);
            for (int schritt = 0; schritt < schritte && fehler < 20; schritt++)
            {
                var b = Erfinde(z, karte, bau.Jetzt);
                var davor = bau.Jetzt;
                var vorschau = bau.Plane(b);
                var plan = bau.Gib(b);
                eingriffe++;
                var (ja, nein) = Zahlen.GetValueOrDefault(b.Art);
                Zahlen[b.Art] = plan.Geht ? (ja + 1, nein) : (ja, nein + 1);
                void Fehler(string was)
                {
                    fehler++;
                    Console.WriteLine($"FEHLER Lauf {start + lauf}, Schritt {schritt}, {b.Art} {b.Wert} [{string.Join(",", b.Zahlen)}]: {was}");
                }
                if (!plan.Geht)
                {
                    Gruende[Kurz(plan.Grund)] = Gruende.GetValueOrDefault(Kurz(plan.Grund)) + 1;
                    if (!ReferenceEquals(bau.Jetzt, davor)) Fehler("abgelehnt, aber der Zustand ist ein anderer");
                    if (plan.Grund.Length < 10) Fehler("abgelehnt ohne brauchbaren Grund");
                    if (plan.Ort == null && b.Art is not (BefehlArt.Rueckgaengig or BefehlArt.Wiederholen or BefehlArt.Abreissen or BefehlArt.Verschieben or BefehlArt.StrasseTyp or BefehlArt.KranSetzen or BefehlArt.KranVersetzen or BefehlArt.ZweckSetzen or BefehlArt.EinfahrtSetzen or BefehlArt.EinfahrtEntfernen))
                        Fehler($"abgelehnt ohne Ort: {plan.Grund}");
                    continue;
                }
                geprueft++;
                // Regel 4: Die Vorschau ist das Ergebnis
                if (!vorschau.Geht || !vorschau.Danach!.GleichGebaut(plan.Danach!) || vorschau.Hinweis != plan.Hinweis) Fehler("Vorschau und Ergebnis sind verschieden");
                foreach (string was in Heil(karte, bau.Jetzt)) Fehler(was);
                if (b.Art is BefehlArt.Rueckgaengig or BefehlArt.Wiederholen) continue;
                // Regel 1 und 2: Nur das Angefasste ändert sich, nichts entsteht ungefragt
                foreach (string was in Unberuehrt(plan)) Fehler(was);
                foreach (string was in BodenGleich(karte, plan, z, ref hoehenproben)) Fehler(was);
                // Dasselbe an den Flächen: Belag ändert sich nur dort, wo die Vorschau es gezeigt hat
                foreach (string was in Flaechen.Pruefe(plan, z)) Fehler(was);
                // Regel 3: Alles Sichtbare lässt sich treffen
                foreach (int id in plan.Neu)
                    if (bau.Jetzt.Finde(id) is not Knoten && !Treffbar(bau.Jetzt, id)) Fehler($"{bau.Jetzt.Name(id)} lässt sich nirgends anklicken");
                // Regel 9: Rückgängig stellt den Zustand davor genau wieder her, Wiederholen den danach
                var danach = bau.Jetzt;
                bau.Gib(Befehl.Zurueck());
                if (!ReferenceEquals(bau.Jetzt, davor)) Fehler("Rückgängig stellt nicht den Zustand davor her");
                bau.Gib(Befehl.Vor());
                if (!ReferenceEquals(bau.Jetzt, danach)) Fehler("Wiederholen stellt nicht den Zustand danach her");
                // Regel 9: Abreißen stellt den Zustand davor genau wieder her
                if (b.Art is BefehlArt.KaiBauen or BefehlArt.TerminalBauen or BefehlArt.RechteckBauen or BefehlArt.KranSetzen or BefehlArt.StrasseBauen or BefehlArt.StreifenBauen or BefehlArt.AbstellflaecheBauen)
                {
                    var probe = danach;
                    foreach (int id in plan.Neu.Where(id => danach.Finde(id) is not Knoten).OrderByDescending(id => id))
                    {
                        if (probe.Finde(id) == null) continue;
                        var ab = Regeln.Plane(karte, probe, Befehl.Abreissen(id));
                        if (!ab.Geht) { Fehler($"frisch Gebautes lässt sich nicht abreißen: {ab.Grund}"); break; }
                        probe = ab.Danach!;
                    }
                    if (!probe.GleichGebaut(davor)) Fehler("Abreißen stellt nicht den Zustand davor her");
                }
            }
        }
        Console.WriteLine($"nebenbei: {eingriffe} Eingriffe, davon {geprueft} ausgeführt und geprüft, {hoehenproben} Höhen verglichen, {fehler} Abweichungen");
        foreach (var (art, (ja, nein)) in Zahlen.OrderBy(p => p.Key)) Console.WriteLine($"  {art,-18} {ja,6} gebaut {nein,6} abgelehnt");
        Console.WriteLine("  Häufigste Gründe:");
        foreach (var (grund, zahl) in Gruende.OrderByDescending(p => p.Value).Take(14)) Console.WriteLine($"  {zahl,6}  {grund}");
        return fehler;
    }

    private static string Kurz(string grund)
    {
        // Zahlen und Namen heraus, damit gleiche Gründe zusammenfallen
        var s = new System.Text.StringBuilder();
        foreach (char c in grund) s.Append(char.IsDigit(c) ? '#' : c);
        string t = s.ToString();
        return t.Length > 90 ? t[..90] : t;
    }

    // ------------------------------------------------------------------ Was sich ändern darf

    internal static IEnumerable<string> Unberuehrt(Plan plan)
    {
        var b = plan.Befehl;
        Zustand vor = plan.Davor, nach = plan.Danach!;
        bool NurStrasse(int id) => (vor.Finde(id) ?? nach.Finde(id)) is Stueck or Knoten;
        switch (b.Art)
        {
            case BefehlArt.StrasseBauen:
                if (plan.Weg.Count > 0) yield return $"Straßenbau hat etwas entfernt: {string.Join(",", plan.Weg)}";
                foreach (int id in plan.Neu.Concat(plan.Geaendert))
                    if (!NurStrasse(id)) yield return $"Straßenbau hat {nach.Name(id)} geändert";
                var neueKnoten = plan.Neu.Where(id => nach.Finde(id) is Knoten).ToHashSet();
                foreach (int id in plan.Geaendert)
                {
                    // Ein geteiltes Stück: gleiche Linie, und alle Teile zusammen decken genau den alten Ausschnitt
                    if (vor.Finde(id) is not Stueck alt) { yield return $"Straßenbau hat Knoten {id} verändert"; continue; }
                    var teile = nach.Stuecke.Values.Where(s => s.Kurve == alt.Kurve && s.T0 >= alt.T0 && s.T1 <= alt.T1 && (s.Id == alt.Id || plan.Neu.Contains(s.Id))).OrderBy(s => s.T0).ToList();
                    bool gut = teile.Count >= 2 && teile[0].T0 == alt.T0 && teile[^1].T1 == alt.T1 && teile[0].Von == alt.Von && teile[^1].Nach == alt.Nach;
                    for (int i = 0; i < teile.Count; i++)
                    {
                        gut &= teile[i].Form == alt.Form && teile[i].Typ == alt.Typ;
                        if (i > 0) gut &= teile[i].T0 == teile[i - 1].T1 && teile[i].Von == teile[i - 1].Nach && neueKnoten.Contains(teile[i].Von);
                    }
                    if (!gut) yield return $"Stück {id} verläuft nach dem Anschluss anders als vorher";
                    else
                        foreach (var t in teile)
                            foreach (int k in new[] { t.Von, t.Nach })
                                if (nach.Knoten[k].Ort.Bis(alt.Form.Bei(k == t.Von ? t.T0 : t.T1)) > 60) yield return $"Knoten {k} liegt nicht auf der alten Linie";
                }
                break;
            case BefehlArt.KaiBauen or BefehlArt.TerminalBauen or BefehlArt.RechteckBauen or BefehlArt.KranSetzen or BefehlArt.StreifenBauen or BefehlArt.AbstellflaecheBauen:
                if (plan.Neu.Count != 1 || plan.Geaendert.Count != 0 || plan.Weg.Count != 0)
                    yield return $"Bauen hat mehr geändert als das Neue: neu {string.Join(",", plan.Neu)}, anders {string.Join(",", plan.Geaendert)}, weg {string.Join(",", plan.Weg)}";
                break;
            case BefehlArt.Abreissen:
                if (plan.Neu.Count > 0) yield return "Abreißen hat etwas gebaut";
                if (vor.Finde(b.Wert) is Stueck weg)
                {
                    foreach (int id in plan.Weg)
                        if (id != weg.Id && id != weg.Von && id != weg.Nach && !(vor.Finde(id) is Stueck s && (s.Von == weg.Von || s.Von == weg.Nach || s.Nach == weg.Von || s.Nach == weg.Nach)))
                            yield return $"Abreißen eines Stücks hat {vor.Name(id)} {id} entfernt";
                    foreach (int id in plan.Geaendert)
                    {
                        // Nur ein Stück, das mit seinem Nachbarn wieder eins wird, darf sich ändern, und es verläuft danach wie beide zusammen
                        if (vor.Finde(id) is not Stueck a || nach.Finde(id) is not Stueck n || a.Form != n.Form || a.Kurve != n.Kurve || a.T0 != n.T0 || a.Von != n.Von || a.Typ != n.Typ)
                            yield return $"Abreißen eines Stücks hat {vor.Name(id)} {id} verändert";
                    }
                }
                else if (vor.Finde(b.Wert) is Knoten kreuzung)
                {
                    // Eine Kreuzung geht mit ihren Armen. Am fernen Ende eines Arms darf ein Knoten verschwinden und dürfen zwei Stücke wieder eins werden
                    var arme = vor.AnKnoten(kreuzung.Id);
                    var fern = new HashSet<int>();
                    foreach (var arm in arme) { fern.Add(arm.Von); fern.Add(arm.Nach); }
                    foreach (int id in plan.Weg)
                        if (id != kreuzung.Id && !arme.Any(arm => arm.Id == id) && !fern.Contains(id) && !(vor.Finde(id) is Stueck s && (fern.Contains(s.Von) || fern.Contains(s.Nach))))
                            yield return $"Abreißen einer Kreuzung hat {vor.Name(id)} {id} entfernt";
                    foreach (var arm in arme)
                        if (nach.Finde(arm.Id) != null) yield return $"Abreißen einer Kreuzung hat Arm {arm.Id} stehen lassen";
                    foreach (int id in plan.Geaendert)
                        if (vor.Finde(id) is not Stueck a || nach.Finde(id) is not Stueck n || a.Form != n.Form || a.Kurve != n.Kurve || a.T0 != n.T0 || a.Von != n.Von || a.Typ != n.Typ || !fern.Contains(a.Nach))
                            yield return $"Abreißen einer Kreuzung hat {vor.Name(id)} {id} verändert";
                }
                else
                {
                    var erlaubt = new HashSet<int> { b.Wert };
                    foreach (var k in vor.Krane.Values) if (k.Kai == b.Wert) erlaubt.Add(k.Id);
                    if (plan.Geaendert.Count > 0 || plan.Weg.Any(id => !erlaubt.Contains(id))) yield return "Abreißen hat mehr geändert als das Abgerissene";
                }
                break;
            case BefehlArt.Verschieben or BefehlArt.KnotenVerschieben:
                if (plan.Neu.Count > 0 || plan.Weg.Count > 0) yield return "Verschieben hat etwas gebaut oder entfernt";
                foreach (int id in plan.Geaendert)
                    if (id != b.Wert && !(vor.Finde(b.Wert) is Knoten && vor.Finde(id) is Stueck s && (s.Von == b.Wert || s.Nach == b.Wert)))
                        yield return $"Verschieben hat {vor.Name(id)} {id} verändert";
                break;
            case BefehlArt.StrasseTyp:
                if (plan.Neu.Count > 0) yield return "Typwechsel hat etwas gebaut";
                var ziel = (Stueck)vor.Finde(b.Wert)!;
                foreach (int id in plan.Geaendert.Concat(plan.Weg))
                    if (id != b.Wert && id != ziel.Von && id != ziel.Nach && !(vor.Finde(id) is Stueck s && s.Kurve == ziel.Kurve)) yield return $"Typwechsel hat {vor.Name(id)} {id} verändert";
                break;
            default:
                if (plan.Neu.Count > 0 || plan.Weg.Count > 0 || plan.Geaendert.Count != 1 || plan.Geaendert[0] != b.Wert) yield return "Ändern hat mehr geändert als das Genannte";
                break;
        }
    }

    /// <summary>Der Boden darf sich nur dort ändern, wo ein geändertes Bauwerk ihn formt.</summary>
    private static IEnumerable<string> BodenGleich(Karte karte, Plan plan, Zufall z, ref long proben)
    {
        var fehler = new List<string>();
        Boden vor = plan.Davor.Boden(karte), nach = plan.Danach!.Boden(karte);
        var bereich = Rahmen.Leer;
        foreach (int id in plan.Neu.Concat(plan.Geaendert)) bereich = bereich.Mit(nach.Einfluss(id));
        foreach (int id in plan.Weg.Concat(plan.Geaendert)) bereich = bereich.Mit(vor.Einfluss(id));
        for (int i = 0; i < 120 && fehler.Count == 0; i++)
        {
            // die Hälfte der Proben dicht am Geänderten, dort fiele ein Fehler am ehesten auf
            P p = i % 2 == 0 || bereich.IsLeerOderKlein()
                ? new P(z.Bis(karte.Breite), z.Bis(karte.Hoehe))
                : new P(z.Von(bereich.X0 - 60_000, bereich.X1 + 60_000), z.Von(bereich.Y0 - 60_000, bereich.Y1 + 60_000));
            if (bereich.Enthaelt(p)) continue;
            proben++;
            if (vor.Hoehe(p) != nach.Hoehe(p) || vor.Aussen(p) != nach.Aussen(p)) fehler.Add($"Der Boden hat sich bei {p} geändert, weit weg vom Eingriff");
        }
        return fehler;
    }

    private static bool IsLeerOderKlein(this Rahmen r) => r.IstLeer;

    // ------------------------------------------------------------------ Ist der Zustand in sich stimmig?

    internal static IEnumerable<string> Heil(Karte karte, Zustand z)
    {
        var boden = z.Boden(karte);
        foreach (var s in z.Stuecke.Values)
        {
            if (!z.Knoten.ContainsKey(s.Von) || !z.Knoten.ContainsKey(s.Nach)) { yield return $"Stück {s.Id} hängt an einem Knoten, den es nicht gibt"; continue; }
            if (z.Knoten[s.Von].Ort.Bis(s.Form.Bei(s.T0)) > 60 || z.Knoten[s.Nach].Ort.Bis(s.Form.Bei(s.T1)) > 60) yield return $"Stück {s.Id} endet nicht an seinen Knoten";
            if (s.T0 >= s.T1) yield return $"Stück {s.Id} hat keinen Ausschnitt";
            foreach (P p in Inhalt.Linie(s, z))
                if (boden.Hoehe(p) < Mass.Trocken) { yield return $"Stück {s.Id} liegt bei {p} im Wasser"; break; }
        }
        foreach (var k in z.Knoten.Values)
        {
            var an = z.AnKnoten(k.Id);
            if (an.Count == 0) yield return $"Knoten {k.Id} hat keine Straße";
        }
        foreach (var k in z.Krane.Values)
            if (!z.Kais.TryGetValue(k.Kai, out var kai) || k.Abschnitt >= kai.Punkte.Length - 1) yield return $"Kran {k.Id} steht an keiner Mauer";
        foreach (var r in z.Rechtecke.Values)
            foreach (P p in r.Ecken)
                if (!boden.Eben(p)) { yield return $"{z.Name(r.Id)} steht bei {p} nicht auf ebenem Boden"; break; }
        foreach (var r in z.Rechtecke.Values)
        {
            if (r.Art != Rechteckart.Parkplatz && (r.Einfahrten.Length > 0 || r.Zweck != Parkzweck.Zugmaschinen)) yield return $"{z.Name(r.Id)} hat Einfahrten oder einen Zweck, ist aber kein Parkplatz";
            if (Inhalt.Teile(r).Mangel.Length > 0) yield return $"{z.Name(r.Id)} steht, obwohl nichts hineinpasst";
            int breit = Inhalt.Platz(r.Zweck).Tor;
            foreach (var e in r.Einfahrten)
                if (e.Seite is < 0 or > 3 || e.Stelle < breit / 2 || e.Stelle > r.Seitenlaenge(e.Seite) - breit / 2) yield return $"{z.Name(r.Id)} hat eine Einfahrt über der Ecke";
            // Jede Einfahrt liegt genau auf dem Rand und zeigt nach außen
            foreach (var tor in Inhalt.Tore(r))
            {
                if (Zahl.AbstandZumRand(r.Ecken, tor.Ort) > 5) yield return $"Eine Einfahrt von {z.Name(r.Id)} liegt nicht auf dem Rand";
                if (Zahl.Enthaelt(r.Ecken, tor.Ort + tor.Hinaus.Auf(2_000))) yield return $"Eine Einfahrt von {z.Name(r.Id)} zeigt nach innen";
            }
        }
        foreach (var f in z.Stellflaechen.Values)
        {
            var bild = Inhalt.Teile(f);
            if (bild.Mangel.Length > 0 || bild.Plaetze.Count == 0) { yield return $"{z.Name(f.Id)} steht ohne einen Stellplatz"; continue; }
            // Jeder Stellplatz liegt in den Umrissen
            foreach (var platz in bild.Plaetze)
            {
                P m = new((int)(((long)platz[0].X + platz[1].X + platz[2].X + platz[3].X) / 4), (int)(((long)platz[0].Y + platz[1].Y + platz[2].Y + platz[3].Y) / 4));
                if (!Zahl.Enthaelt(bild.Umriss, m)) { yield return $"Ein Stellplatz von {z.Name(f.Id)} liegt bei {m} außerhalb der Umrisse"; break; }
            }
            foreach (P p in bild.Umriss)
                if (boden.Hoehe(p) < Mass.Trocken) { yield return $"{z.Name(f.Id)} liegt bei {p} im Wasser"; break; }
        }
        // Nichts steht ineinander
        var koerper = z.Alle().Where(w => w is Rechteck or Kran or Stueck or Stellflaeche).Select(w => (w, Inhalt.Koerper(z, w))).ToList();
        for (int i = 0; i < koerper.Count; i++)
            for (int j = i + 1; j < koerper.Count; j++)
            {
                if (koerper[i].w is Stueck && koerper[j].w is Stueck) continue;
                if (Zahl.Ueberlappung(koerper[i].Item2, koerper[j].Item2, out P ort) > 400_000) yield return $"{z.Name(koerper[i].w.Id)} und {z.Name(koerper[j].w.Id)} stehen bei {ort} ineinander";
            }
        // Füllung und Becken schließen sich aus
        foreach (var f in boden.Fuellungen)
            foreach (var b in boden.Becken)
                if (f.Rahmen.Trifft(b.Rahmen) && Zahl.Ueberlappung(f.Teile, b.Teile, out P ort) > 2_500_000) yield return $"Boden und Becken überschneiden sich bei {ort}";
    }

    internal static bool Treffbar(Zustand z, int id)
    {
        var punkte = new List<P>();
        switch (z.Finde(id))
        {
            case Stueck s:
                var l = Inhalt.Linie(s, z);
                for (int i = 0; i + 1 < l.Length; i++) for (int k = 1; k < 8; k++) punkte.Add(l[i] + (l[i + 1] - l[i]).Bruch(k, 8));
                break;
            case Kai kai:
                for (int i = 0; i + 1 < kai.Punkte.Length; i++) for (int k = 0; k <= 16; k++) punkte.Add(kai.Punkte[i] + (kai.Punkte[i + 1] - kai.Punkte[i]).Bruch(k, 16));
                break;
            case Terminal t:
                // Liegt überall etwas darauf, ist die Fläche nicht zu sehen und muss sich auch nicht treffen lassen
                var um = Rahmen.Um(t.Punkte);
                bool sichtbar = false;
                for (int i = 1; i < 40; i++)
                    for (int j = 1; j < 40; j++)
                    {
                        var p = new P(um.X0 + (int)((long)(um.X1 - um.X0) * i / 40), um.Y0 + (int)((long)(um.Y1 - um.Y0) * j / 40));
                        if (!Zahl.Enthaelt(t.Punkte, p)) continue;
                        int oben = Regeln.Treffer(z, p);
                        if (oben == id) return true;
                        sichtbar |= oben == 0 || z.Finde(oben) is Terminal;
                    }
                return !sichtbar;
            case Rechteck r:
                for (int i = 1; i < 6; i++) for (int j = 1; j < 6; j++) punkte.Add(r.Ort(r.Laenge * i / 6, r.Tiefe * j / 6));
                break;
            case Stellflaeche f:
                foreach (var platz in Inhalt.Teile(f).Plaetze) punkte.Add(new P((int)(((long)platz[0].X + platz[2].X) / 2), (int)(((long)platz[0].Y + platz[2].Y) / 2)));
                break;
            case Kran k:
                punkte.Add(Inhalt.Kranmitte(Inhalt.Abschnitte(z.Kais[k.Kai])[k.Abschnitt], k.Stelle));
                break;
        }
        return punkte.Any(p => Regeln.Treffer(z, p) == id);
    }

    // ------------------------------------------------------------------ Zufällige Eingriffe

    private static P Irgendwo(Zufall z, Karte karte, bool land)
    {
        for (int versuch = 0; versuch < 200; versuch++)
        {
            var p = new P(z.Von(20_000, karte.Breite - 20_000), z.Von(20_000, karte.Hoehe - 20_000));
            if (!land || karte.Natur(p) >= Mass.Kaihoehe) return p;
        }
        return new P(800_000, 900_000);
    }

    /// <summary>Ein Punkt in einem kleinen Gebiet, damit sich die Bauwerke oft begegnen.</summary>
    private static P Nah(Zufall z, Karte karte, int lauf)
    {
        P mitte = new(300_000 + lauf % 5 * 220_000, 640_000 + lauf % 3 * 60_000);
        return new P(mitte.X + z.Von(-260_000, 260_000), mitte.Y + z.Von(-240_000, 240_000));
    }

    private static P Strassenpunkt(Zufall z, Karte karte, Zustand jetzt)
    {
        if (jetzt.Stuecke.Count > 0 && !z.Jeder(3))
        {
            var s = z.Aus(jetzt.Stuecke.Values.ToList());
            if (z.Jeder(3)) return jetzt.Knoten[z.Jeder(2) ? s.Von : s.Nach].Ort;
            P auf = s.Form.Bei(z.Von(s.T0, s.T1));
            return z.Jeder(4) ? auf + new P(z.Von(-6_000, 6_000), z.Von(-6_000, 6_000)) : auf;
        }
        return z.Jeder(8) ? Irgendwo(z, karte, false) : Nah(z, karte, z.Bis(15));
    }

    internal static Befehl Erfinde(Zufall z, Karte karte, Zustand jetzt)
    {
        int wahl = z.Bis(100);
        var alle = jetzt.Alle().Where(w => w is not Knoten).ToList();
        if (wahl < 30)
        {
            var tore = jetzt.Rechtecke.Values.SelectMany(r => Inhalt.Tore(r)).ToList();
            if (tore.Count > 0 && z.Jeder(4))
            {
                // Eine Straße von einer Einfahrt weg: gerade hinaus, schräg oder auch einmal viel zu flach
                var tor = z.Aus(tore);
                P start = tor.Ort + new P(z.Von(-4_000, 4_000), z.Von(-4_000, 4_000));
                P hin = tor.Hinaus.Auf(z.Von(8_000, 90_000)) + tor.Hinaus.Links.Auf(z.Jeder(3) ? 0 : z.Von(-80_000, 80_000));
                P ziel = z.Jeder(4) ? Strassenpunkt(z, karte, jetzt) : tor.Ort + hin;
                var art = (Strassentyp)z.Von(1, 3);
                return z.Jeder(2) ? Befehl.Strasse(art, Bogen.Strecke(ziel, start)) : Befehl.Strasse(art, Bogen.Strecke(start, ziel));
            }
            P a = Strassenpunkt(z, karte, jetzt), b = z.Jeder(3) ? Strassenpunkt(z, karte, jetzt) : a + new P(z.Von(-180_000, 180_000), z.Von(-180_000, 180_000));
            var typ = (Strassentyp)z.Von(1, 3);
            if (z.Jeder(2)) return Befehl.Strasse(typ, Bogen.Strecke(a, b));
            P m = new((a.X + b.X) / 2 + z.Von(-70_000, 70_000), (a.Y + b.Y) / 2 + z.Von(-70_000, 70_000));
            return Befehl.Strasse(typ, new Bogen(a, m, b, false));
        }
        if (wahl < 38)
        {
            // Kaimauer: beginnt am Ufer und läuft in zwei bis fünf Abschnitten ungefähr daran entlang
            P ufer = karte.Kueste[z.Von(3, karte.Kueste.Count - 4)];
            ufer = new P(Math.Clamp(ufer.X, 60_000, karte.Breite - 60_000), ufer.Y + z.Von(-15_000, 25_000));
            var punkte = new List<P> { ufer };
            P richtung = new P(z.Von(60, 100), z.Von(-45, 30)).Auf(1000);
            for (int i = z.Von(1, 4); i > 0; i--)
            {
                punkte.Add(punkte[^1] + richtung.Auf(z.Jeder(4) ? z.Von(3_000, 20_000) : z.Von(20_000, 180_000)));
                if (z.Jeder(2)) richtung = z.Jeder(2) ? richtung.Links : -richtung.Links;
                else richtung = (richtung + new P(z.Von(-500, 500), z.Von(-500, 500))).Auf(1000);
            }
            return Befehl.Kai(punkte, z.Jeder(6) ? z.Jeder(2) : karte.Natur(punkte[0] + (punkte[1] - punkte[0]).Links.Auf(10_000)) > karte.Natur(punkte[0] - (punkte[1] - punkte[0]).Links.Auf(10_000)));
        }
        if (wahl < 46)
        {
            P m = z.Jeder(5) ? Irgendwo(z, karte, false) : Nah(z, karte, z.Bis(15));
            int ecken = z.Von(3, 9);
            var punkte = new List<P>();
            for (int i = 0; i < ecken; i++)
            {
                // Ecken reihum auf einem unrunden Kreis, manchmal durcheinander
                long winkel = i * 360L / ecken;
                int r = z.Von(15_000, 110_000);
                punkte.Add(m + new P((int)(r * Cos(winkel) / 1000), (int)(r * Sin(winkel) / 1000)));
            }
            if (z.Jeder(10)) (punkte[0], punkte[^1]) = (punkte[^1], punkte[0]);
            return Befehl.Terminal(punkte);
        }
        if (wahl < 54)
        {
            P m = z.Jeder(6) ? Irgendwo(z, karte, false) : Nah(z, karte, z.Bis(15));
            var art = (Rechteckart)z.Von(1, 3);
            if (art == Rechteckart.Parkplatz && !z.Jeder(4)) return Befehl.Parkplatz((Parkzweck)z.Von(1, 3), m, new P(z.Von(-1000, 1000), z.Von(-1000, 1000)), z.Von(20_000, 160_000), z.Von(15_000, 110_000));
            return Befehl.Rechteck(art, m, new P(z.Von(-1000, 1000), z.Von(-1000, 1000)), z.Von(2_000, 160_000), z.Von(2_000, 110_000));
        }
        if (wahl < 58)
        {
            // Parkstreifen: meist an einer Straße entlang, auf einer der beiden Seiten
            var zweck = (Parkzweck)z.Von(1, 3);
            if (jetzt.Stuecke.Count > 0 && !z.Jeder(5))
            {
                var s = z.Aus(jetzt.Stuecke.Values.ToList());
                int t0 = z.Von(s.T0, s.T1), t1 = z.Von(s.T0, s.T1);
                if (t0 > t1) (t0, t1) = (t1, t0);
                int abstand = (s.Halbe + Inhalt.Streifenluft + (z.Jeder(6) ? z.Von(-3_000, 3_000) : 0)) * (z.Jeder(2) ? 1 : -1);
                return Befehl.Streifen(zweck, s.Form.Ausschnitt(t0, t1), abstand);
            }
            P a = Nah(z, karte, z.Bis(15)), b = a + new P(z.Von(-120_000, 120_000), z.Von(-120_000, 120_000));
            return Befehl.Streifen(zweck, z.Jeder(2) ? Bogen.Strecke(a, b) : new Bogen(a, new P((a.X + b.X) / 2 + z.Von(-50_000, 50_000), (a.Y + b.Y) / 2 + z.Von(-50_000, 50_000)), b, false), z.Von(-12_000, 12_000));
        }
        if (wahl < 62)
        {
            // Abstellfläche mit beliebigen Ecken, auch eingebuchtet
            P m = z.Jeder(6) ? Irgendwo(z, karte, false) : Nah(z, karte, z.Bis(15));
            int ecken = z.Von(3, 8), dreh = z.Bis(360);
            var punkte = new List<P>();
            for (int i = 0; i < ecken; i++)
            {
                long winkel = dreh + i * 360L / ecken;
                int r = z.Von(6_000, 70_000);
                punkte.Add(m + new P((int)(r * Cos(winkel) / 1000), (int)(r * Sin(winkel) / 1000)));
            }
            if (z.Jeder(12)) (punkte[0], punkte[^1]) = (punkte[^1], punkte[0]);
            if (z.Jeder(3)) punkte.Reverse();
            return Befehl.Abstellflaeche((Parkzweck)z.Von(1, 3), punkte);
        }
        if (wahl < 68 && jetzt.Kais.Count > 0)
        {
            var kai = z.Aus(jetzt.Kais.Values.ToList());
            int abschnitt = z.Bis(kai.Punkte.Length - 1), lang = kai.Punkte[abschnitt].Bis(kai.Punkte[abschnitt + 1]);
            return Befehl.Kran((Kranart)z.Von(1, 2), kai.Id, abschnitt, z.Von(-3_000, lang + 3_000));
        }
        if (wahl < 71)
        {
            // Zweck ändern und Einfahrten setzen oder wegnehmen
            var plaetze = jetzt.Rechtecke.Values.Where(r => r.Art == Rechteckart.Parkplatz).ToList();
            var stell = jetzt.Stellflaechen.Values.ToList();
            if (z.Jeder(4) && plaetze.Count + stell.Count > 0)
                return Befehl.Zweck(plaetze.Count > 0 && (stell.Count == 0 || z.Jeder(2)) ? z.Aus(plaetze).Id : z.Aus(stell).Id, (Parkzweck)z.Von(1, 3));
            if (plaetze.Count > 0)
            {
                var r = z.Aus(plaetze);
                if (r.Einfahrten.Length > 0 && z.Jeder(3))
                {
                    var e = z.Aus(r.Einfahrten.ToList());
                    return Befehl.OhneEinfahrt(r.Id, e.Seite, z.Jeder(8) ? e.Stelle + 1 : e.Stelle);
                }
                int seite = z.Jeder(20) ? z.Von(-1, 5) : z.Bis(4);
                return Befehl.Einfahrt(r.Id, seite, z.Von(-2_000, r.Seitenlaenge(seite & 3) + 2_000));
            }
        }
        if (wahl < 78 && alle.Count > 0) return Befehl.Abreissen(z.Aus(alle).Id);
        if (wahl < 84 && alle.Count > 0)
        {
            var w = z.Aus(alle);
            P um = new(z.Von(-40_000, 40_000), z.Von(-40_000, 40_000));
            return w switch
            {
                Stueck s => z.Jeder(2) ? Befehl.Knoten(z.Jeder(2) ? s.Von : s.Nach, jetzt.Knoten[s.Von].Ort + um) : Befehl.Biegen(s.Id, s.Form.Bei((s.T0 + s.T1) / 2) + um),
                Rechteck r => z.Jeder(2) ? Befehl.Verschieben(r.Id, um) : Befehl.Legen(r.Id, r.Mitte + um, new P(z.Von(-1000, 1000), z.Von(-1000, 1000)), r.Laenge + z.Von(-10_000, 10_000), r.Tiefe + z.Von(-10_000, 10_000)),
                Kran k => Befehl.Versetzen(k.Id, k.Kai, z.Bis(jetzt.Kais[k.Kai].Punkte.Length - 1), k.Stelle + z.Von(-30_000, 30_000)),
                _ => Befehl.Verschieben(w.Id, um),
            };
        }
        if (wahl < 88 && jetzt.Stuecke.Count > 0) return Befehl.Typ(z.Aus(jetzt.Stuecke.Values.ToList()).Id, (Strassentyp)z.Von(1, 3));
        if (wahl < 95) return Befehl.Zurueck();
        if (wahl < 98) return Befehl.Vor();
        return Befehl.Abreissen(z.Bis(Math.Max(1, jetzt.NaechsteId + 3)));
    }

    // Sinus und Kosinus mal 1000 für ganze Grad, nur für die Prüfung
    private static long Sin(long grad) => (long)Math.Round(Math.Sin(grad * Math.PI / 180) * 1000);
    private static long Cos(long grad) => (long)Math.Round(Math.Cos(grad * Math.PI / 180) * 1000);
}
