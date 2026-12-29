using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Portsim.Simulation;

namespace Portsim.Bild;

/// <summary>
/// Bedient das Spiel von selbst über echte Tasten und Mausklicks und macht Bilder. Start mit: PORTSIM.exe -- --test=Ordner [--teil=bedienung|ansichten|reise|kette|bildzeit]
/// Alles landet in diesem Ordner, eigene Spielstände bleiben unberührt.
/// </summary>
public partial class Selbsttest(Haupt haupt) : Node
{
    private int _fehler;

    public Selbsttest() : this(null!) { }

    public override void _Ready() => _ = Laufe();

    private void Pruefe(string was, bool gut, string mehr = "")
    {
        if (!gut) _fehler++;
        GD.Print($"{(gut ? "gut   " : "FEHLER")} {was}{(mehr.Length > 0 ? ": " + mehr : "")}");
    }

    private async Task Bilder(int n) { for (int i = 0; i < n; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private async Task Sekunden(double s) => await ToSignal(GetTree().CreateTimer(s), SceneTreeTimer.SignalName.Timeout);

    private async Task Taste(Key k, double halten = 0)
    {
        void Sende(bool an) => Input.ParseInputEvent(new InputEventKey { Keycode = k, PhysicalKeycode = k, Pressed = an });
        Sende(true);
        if (halten > 0) await Sekunden(halten); else await Bilder(2);
        Sende(false);
        await Bilder(2);
    }

    private async Task Klick(string text)
    {
        var knopf = haupt.Oberflaeche.FindChildren("*", "Button", true, false).Cast<Button>().FirstOrDefault(b => b.IsVisibleInTree() && b.Text.StartsWith(text));
        if (knopf == null) { Pruefe($"Knopf „{text}“ ist da", false); return; }
        var ort = knopf.GetGlobalTransformWithCanvas() * (knopf.Size / 2) * GetWindow().ContentScaleFactor;
        foreach (bool an in new[] { true, false })
        {
            Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = an, Position = ort, GlobalPosition = ort });
            await Bilder(2);
        }
    }

    private async Task Bild(string name)
    {
        await Bilder(12);
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng(Path.Combine(haupt.Ordner, name + ".png"));
    }

    private async Task Laufe()
    {
        try
        {
            Directory.CreateDirectory(haupt.Ordner);
            await Bilder(60);
            string? teil = OS.GetCmdlineUserArgs().FirstOrDefault(a => a.StartsWith("--teil="))?["--teil=".Length..];
            if (teil is null or "bedienung") await Bedienung();
            if (teil is null or "reise") await Reise();
            if (teil is null or "kette") await Kette();
            if (teil is null or "ansichten") await Ansichten();
            if (teil is null or "bildzeit") await Bildzeit();
        }
        catch (Exception e) { Pruefe("Selbsttest läuft durch", false, e.ToString()); }
        GD.Print(_fehler == 0 ? "SELBSTTEST BESTANDEN" : $"SELBSTTEST: {_fehler} FEHLER");
        GetTree().Quit(_fehler == 0 ? 0 : 1);
    }

    private async Task Bedienung()
    {
        var k = haupt.Kamera;
        await Bild("01-start");
        foreach (var (stufe, faktor) in new[] { (1, 1), (2, 5), (3, 15), (4, 30) })
        {
            await Taste(Key.Key0 + stufe);
            long takt = haupt.Welt.Uhr.Takt;
            ulong ab = Time.GetTicksUsec();
            await Sekunden(2);
            double soll = (Time.GetTicksUsec() - ab) / 1e6 * 2 * faktor, ist = haupt.Welt.Uhr.Takt - takt;
            Pruefe($"Taste {stufe} läuft {faktor}-fach", haupt.Stufe == stufe && Math.Abs(ist - soll) <= 1.5 + soll * 0.03, $"{ist} Takte, erwartet {soll:0.0}");
        }
        await Taste(Key.Space);
        long halt = haupt.Welt.Uhr.Takt;
        await Sekunden(0.5);
        Pruefe("Leertaste hält an", haupt.Stufe == 0 && haupt.Welt.Uhr.Takt == halt);
        await Taste(Key.Space);
        Pruefe("Leertaste läuft mit alter Stufe weiter", haupt.Stufe == 4);
        await Klick("2");
        Pruefe("Klick auf Stufe 2", haupt.Stufe == 2);

        var blick = k.Blick;
        await Taste(Key.W, 0.5);
        Pruefe("W fährt nach vorn", k.Blick.Z < blick.Z - 50, $"{blick.Z - k.Blick.Z:0} m");
        float abstand = k.Abstand;
        var mitte = GetWindow().Size / 2;
        for (int i = 0; i < 40; i++) Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.WheelUp, Pressed = true, Position = mitte, GlobalPosition = mitte });
        await Sekunden(1);
        Pruefe("Mausrad zoomt bis ganz nah", k.Abstand < abstand && k.Abstand is >= 3 and < 4, $"{k.Abstand:0.0} m");
        Pruefe("Kamera bleibt über dem Boden", k.GlobalPosition.Y >= haupt.Welt.Karte.Oberflaeche(k.GlobalPosition.X, k.GlobalPosition.Z) + 1.5f);
        for (int i = 0; i < 60; i++) Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.WheelDown, Pressed = true, Position = mitte, GlobalPosition = mitte });
        await Sekunden(1);
        Pruefe("Mausrad zoomt bis ganz weit", k.Abstand > 3900);
        await Bild("02-ganz-weit");
        await Taste(Key.Home);
        await Sekunden(0.6);
        Pruefe("Pos1 zeigt die Übersicht", Math.Abs(k.Abstand - Kamera.Uebersichtsabstand) < 1);

        // Speichern, etwas ändern, laden
        await Taste(Key.Space);
        await Taste(Key.F5);
        var gespeichert = haupt.Welt.Pruefe().Gesamt;
        await Taste(Key.T);
        Pruefe("T rechnet eine Stunde weiter", haupt.Welt.Pruefe().Gesamt != gespeichert);
        await Taste(Key.F9);
        Pruefe("F5 und F9 bringen denselben Stand zurück", haupt.Welt.Pruefe().Gesamt == gespeichert);

        await Taste(Key.Escape);
        Pruefe("Esc öffnet das Menü", haupt.Oberflaeche.MenueOffen);
        await Bild("03-menue");
        await Klick("Einstellungen");
        await Bild("04-einstellungen");
        haupt.Oberflaeche.FindChildren("*", "LineEdit", true, false).Cast<LineEdit>().First(l => l.IsVisibleInTree()).Text = "Nordhafen";
        await Klick("Zurück");
        await Bilder(3);
        Pruefe("Der Hafen lässt sich umbenennen", haupt.Welt.HafenName == "Nordhafen", haupt.Welt.HafenName);
        await Klick("Speichern");
        await Bilder(3);
        Pruefe("Speichern im Menü", haupt.Spielstaende().Count == 2 && !haupt.Oberflaeche.MenueOffen, string.Join(" | ", haupt.Spielstaende().Select(s => s.Name)));
        await Taste(Key.Escape);
        await Klick("Laden");
        await Bild("05-laden");
        await Klick("Schnellstand");
        Pruefe("Laden im Menü", haupt.Welt.HafenName != "Nordhafen" && !haupt.Oberflaeche.MenueOffen);

        // Ein beschädigter Stand darf den laufenden Hafen nicht anrühren
        string kaputt = Path.Combine(haupt.Ordner, "spielstaende", "Kaputt.portsim");
        var daten = File.ReadAllBytes(haupt.Spielstaende()[0].Datei);
        daten[daten.Length / 2] ^= 0xFF;
        File.WriteAllBytes(kaputt, daten);
        var vorher = haupt.Welt;
        Pruefe("Beschädigter Stand wird abgelehnt", !haupt.Lade(kaputt) && haupt.Welt == vorher);
        await Bild("06-meldung");
        await Taste(Key.F1);
        Pruefe("F1 blendet die Hilfe aus", !haupt.Oberflaeche.HilfeOffen);
    }

    /// <summary>
    /// Folgt einem Container vom Schiff bis zum Kartenrand, abwechselnd auf allen vier Stufen. In jedem Bild wird nachgemessen,
    /// ob sich irgendetwas weiter bewegt hat, als es darf. Nur die Zeit im Lager wird übersprungen.
    /// </summary>
    private async Task Reise()
    {
        haupt.Oberflaeche.HilfeOffen = false;
        await Taste(Key.N);
        var was = haupt.Gewaehlt;
        Pruefe("N wählt den nächsten Container und folgt ihm", was.Art == Sache.Container && haupt.Folgt);
        if (was.Art != Sache.Container) return;
        haupt.Stufe = 0;
        while (haupt.Welt.Hafen!.FindeContainer(was.Id)!.Ort == Ort.Schiff && haupt.Welt.Hafen.FindeSchiff(haupt.Welt.Hafen.FindeContainer(was.Id)!.Halter)!.Phase != Schiffsphase.Loeschen) for (int i = 0; i < 120; i++) haupt.Vorspulen(1);
        await Sekunden(1.5);
        await Bild("20-reise-schiff");

        var bild = new HashSet<Station>();
        var stufen = new int[5];
        double laengster = 0, abseits = 0;
        int spruenge = 0, bilder = 0;
        string sprung = "";
        var alt = haupt.Orte();
        double altZeit = haupt.GezeichneteSekunden;
        ulong ab = Time.GetTicksUsec();
        while (haupt.Welt.Hafen!.FindeContainer(was.Id) is { } c && Time.GetTicksUsec() - ab < 170_000_000)
        {
            if (c.Ort == Ort.Lager && c.Abholung - haupt.Welt.Uhr.Takt > 600)
            {
                if (bild.Add(Station.ImLager)) { haupt.Stufe = 1; await Bild("23-reise-lager"); }
                haupt.Vorspulen((int)(c.Abholung - haupt.Welt.Uhr.Takt - 300));
                await Bilder(2); // erst zeichnen lassen, dann wieder messen
                alt = haupt.Orte();
                altZeit = haupt.GezeichneteSekunden;
            }
            // Meist schnell, aber jede Stufe kommt auf jedem Abschnitt vor
            long s = (long)((Time.GetTicksUsec() - ab) / 1_000_000);
            haupt.Stufe = s % 12 < 1 ? 1 : s % 12 < 2 ? 2 : s % 12 < 4 ? 3 : 4;
            foreach (var (station, name) in new[] { (Station.AmHaken, "21-reise-kran"), (Station.AufZugmaschine, "22-reise-zugmaschine"), (Station.AufLkw, "24-reise-lkw") })
                if (c.Erreicht(station) >= 0 && haupt.Welt.Uhr.Takt - c.Erreicht(station) > 30 && bild.Add(station))
                {
                    int vorher = haupt.Stufe;
                    haupt.Stufe = 1;
                    await Sekunden(0.7);
                    await Bild(name);
                    haupt.Stufe = vorher;
                    alt = haupt.Orte();
                    altZeit = haupt.GezeichneteSekunden;
                }
            await Bilder(1);
            var neu = haupt.Orte();
            double zeit = haupt.GezeichneteSekunden;
            bilder++;
            stufen[haupt.Stufe]++;
            foreach (var (wer, ort) in neu)
            {
                if (!alt.TryGetValue(wer, out var von)) continue;
                double weg = von.DistanceTo(ort), darf = (zeit - altZeit) * 20 + 0.35;
                laengster = Math.Max(laengster, weg - (zeit - altZeit) * 20);
                if (weg <= darf) continue;
                if (spruenge++ == 0) sprung = $"{wer} um {weg:0.0} m statt höchstens {darf:0.0} m, Takt {haupt.Welt.Uhr.Takt}";
            }
            if (haupt.Folgt && neu.TryGetValue(was, out var hier) && Time.GetTicksUsec() - ab > 2_000_000) abseits = Math.Max(abseits, haupt.Kamera.Punkt.DistanceTo(hier));
            alt = neu;
            altZeit = zeit;
        }
        Pruefe("Der Container verlässt die Karte", haupt.Welt.Hafen!.FindeContainer(was.Id) == null, $"nach {(Time.GetTicksUsec() - ab) / 1e6:0} s, {bilder} Bilder, je Stufe {string.Join(", ", stufen.Skip(1))}");
        Pruefe("Nichts springt", spruenge == 0, spruenge == 0 ? $"größte Abweichung {Math.Max(0, laengster):0.00} m" : $"{spruenge}-mal, zuerst {sprung}");
        Pruefe("Die Kamera bleibt am Container", abseits < 0.5, $"höchstens {abseits:0.00} m daneben");
        await Bilder(3);
        await Bild("25-reise-ende");
        Pruefe("Danach folgt die Kamera nichts mehr, die Reise bleibt lesbar", !haupt.Folgt && haupt.Gewaehlt == was);
        await Taste(Key.Escape);
        Pruefe("Esc schließt die Auskunft", haupt.Gewaehlt.Art == Sache.Nichts && !haupt.Oberflaeche.MenueOffen);

        // Jede Sache über einen echten Klick auf ihre Stelle im Bild
        haupt.Stufe = 0;
        foreach (var ziel in new[] { (Sache.Kran, 0), (Sache.Stapler, 0), (Sache.Radlader, 0), (Sache.Kran, 2), (Sache.Fahrzeug, haupt.Welt.Hafen.Verkehr.Fahrzeuge[0].Id), (Sache.Container, haupt.Welt.Hafen.Container.First(c => c.Ort == Ort.Lager && haupt.Welt.Hafen.Hoehe(c.Halter, c.Bucht, c.Reihe) == c.Lage + 1).Id) })
        {
            var ort = haupt.Orte()[ziel];
            haupt.Kamera.Stelle(ort with { Y = 4 }, 60, 20, ziel.Item1 == Sache.Container ? 75 : 50); // steil, damit kein höherer Stapel davorsteht
            haupt.Kamera.Sofort();
            await Bilder(3);
            var maus = haupt.Kamera.UnprojectPosition(ort) * GetWindow().ContentScaleFactor;
            foreach (bool an in new[] { true, false })
            {
                Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = an, Position = maus, GlobalPosition = maus });
                await Bilder(2);
            }
            Pruefe($"Klick trifft {ziel.Item1}", haupt.Gewaehlt == ziel, $"{haupt.Gewaehlt}");
            await Bild($"26-klick-{ziel.Item1.ToString().ToLowerInvariant()}{(ziel == (Sache.Kran, 2) ? "-greifer" : "")}");
        }
        // Die Halde: mitten auf den Berg geklickt, an einer Stelle ohne Gerät
        {
            var p = haupt.Welt.Hafen.Plan.Halden[0];
            var berg = haupt.Welt.Karte.Ort((p.X0 + p.X1) / 2, p.GratY, 6);
            haupt.Kamera.Stelle(berg, 60, 160, 50);
            haupt.Kamera.Sofort();
            await Bilder(3);
            var maus = haupt.Kamera.UnprojectPosition(berg) * GetWindow().ContentScaleFactor;
            foreach (bool an in new[] { true, false })
            {
                Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = an, Position = maus, GlobalPosition = maus });
                await Bilder(2);
            }
            Pruefe("Klick trifft Halde", haupt.Gewaehlt == (Sache.Halde, 0), $"{haupt.Gewaehlt}");
            await Bild("26-klick-halde");
        }
        haupt.Waehle(default);
    }

    /// <summary>Sucht Wartende mit langer Kette, liest die Auskunft und klickt sich bis zur Ursache durch.</summary>
    private async Task Kette()
    {
        haupt.Oberflaeche.HilfeOffen = false;
        haupt.Stufe = 0;
        var h = haupt.Welt.Hafen!;
        foreach (var (name, art, mindestens, grund) in new[] { ("40-kette-lkw", Sache.Fahrzeug, 4, Grund.Keiner), ("41-kette-lang", Sache.Fahrzeug, 5, Grund.Vordermann), ("42-kette-kran", Sache.Kran, 2, Grund.KeinHalteplatz), ("43-kette-schiff", Sache.Schiff, 2, Grund.FahrwasserBesetzt) })
        {
            List<Glied>? kette = null;
            for (int i = 0; kette == null && i < 60_000; i++)
            {
                haupt.Vorspulen(41);
                // Direkt in der Simulation suchen: Beim Vorspulen wird nichts gezeichnet
                foreach (var g in art switch { Sache.Schiff => h.Schiffe.Select(s => (Art: art, s.Id)), Sache.Kran => h.Krane.Select(s => (Art: art, Id: s.Nr)), _ => h.Verkehr.Fahrzeuge.Select(f => (Art: art, f.Id)) })
                    if (Ursachen.Kette(h, g.Art, g.Id) is { } k && k.Count >= mindestens && (grund == Grund.Keiner || k[0].Grund == grund)) { kette = k; break; }
            }
            if (kette == null) { Pruefe($"{name}: so eine Kette kommt vor", false); continue; }
            var (erstes, letztes) = ((kette[0].Art, kette[0].Id), (kette[^1].Art, kette[^1].Id));
            await Bilder(3);
            haupt.GeheZu(erstes);
            haupt.Kamera.Stelle(haupt.Orte()[erstes] with { Y = 4 }, 110, 20, 38);
            haupt.Kamera.Sofort();
            await Bild(name);
            await Klick("▸ Ursache");
            await Sekunden(2.5);
            Pruefe($"{name}: Klick auf die Ursache springt hin", haupt.Gewaehlt == letztes && haupt.Folgt && haupt.Kamera.Punkt.DistanceTo(haupt.Orte()[letztes]) < 1, $"{haupt.Kamera.Punkt.DistanceTo(haupt.Orte()[letztes]):0.0} m daneben, " + string.Join(" > ", kette.Select(g => $"{g.Art} {g.Id} {g.Grund}")));
            await Bild(name + "-ursache");
        }
        haupt.Waehle(default);
    }

    /// <summary>Kamerafahrt über den laufenden Hafen auf höchster Stufe, bei Tag und bei Nacht, ohne Bildsynchronisation. Grenzen vor der Messung festgelegt.</summary>
    private async Task Bildzeit()
    {
        haupt.Raster = false;
        haupt.Synchron = false;
        foreach (var (name, stunde) in new[] { ("am Tag", 12), ("in der Nacht", 23) })
        {
            // Mit beiden Frachten am Kai, damit alles zu sehen ist
            haupt.Vorspulen(1);
            while (haupt.Welt.Uhr.Stunde != stunde || !haupt.Welt.Hafen!.Schiffe.Any(s => s.Phase == Schiffsphase.Loeschen && s.Ladung.Count > 15) || !haupt.Welt.Hafen.Schiffe.Any(s => s.Phase == Schiffsphase.Loeschen && s.Menge > 500_000)) haupt.Vorspulen(400);
            haupt.Stufe = 4;
            await Sekunden(2);
            var zeiten = new List<double>();
            ulong start = Time.GetTicksUsec(), letzte = start;
            while (letzte - start < 12_000_000)
            {
                float t = (letzte - start) / 12_000_000f;
                haupt.Kamera.Stelle(new Vector3(205 + Mathf.Sin(t * Mathf.Tau) * 280, 0, 40 + Mathf.Cos(t * Mathf.Tau) * 120), Mathf.Lerp(1500, 25, Mathf.Sin(t * Mathf.Pi)), t * 360, 12 + 30 * (1 - Mathf.Sin(t * Mathf.Pi)));
                haupt.Kamera.Sofort();
                await Bilder(1);
                ulong jetzt = Time.GetTicksUsec();
                zeiten.Add((jetzt - letzte) / 1000.0);
                letzte = jetzt;
            }
            zeiten.Sort();
            double mittel = zeiten.Average(), langsam = zeiten.Skip(zeiten.Count * 99 / 100).Average();
            Pruefe($"Bildzeit {name} im Mittel höchstens 6 ms", mittel <= 6, $"{mittel:0.00} ms bei {GetWindow().Size.X} × {GetWindow().Size.Y}, längstes Bild {zeiten[^1]:0.0} ms, {haupt.Welt.Hafen!.Container.Count} Container, {haupt.Welt.Hafen.Verkehr.Fahrzeuge.Count} Fahrzeuge");
            Pruefe($"Langsamstes Prozent {name} höchstens 12 ms", langsam <= 12, $"{langsam:0.00} ms");
        }
        haupt.Synchron = true;
    }

    private async Task Ansichten()
    {
        var k = haupt.Kamera;
        haupt.Stufe = 0;
        await Taste(Key.F3);
        haupt.Oberflaeche.HilfeOffen = false;
        // Bis zur gewünschten Stunde, und zwar mit Schiff am Kai und Arbeit am Kran
        async Task Um(int stunde, bool kies)
        {
            var h = haupt.Welt.Hafen!;
            if (kies) // Greifer über der Halde, Radlader am Kipper, das Schiff halb leer
            {
                while (haupt.Welt.Uhr.Stunde != stunde || !h.Schiffe.Any(s => s.Phase == Schiffsphase.Loeschen && s.Menge is > 700_000 and < 1_500_000) || h.Krane[2].Phase != Kranphase.Loesen || h.Radlader[0].Phase is Laderphase.Bereit) haupt.Vorspulen(1);
                await Bilder(30);
                return;
            }
            while (haupt.Welt.Uhr.Stunde != stunde || !h.Schiffe.Any(s => s.Phase == Schiffsphase.Loeschen && s.Ladung.Count is > 8 and < 34) || h.Krane[0].Phase != Kranphase.ZumLand) haupt.Vorspulen(20);
            await Bilder(30);
        }
        var ansichten = new List<(string Name, int Stunde, Vector3 Blick, float Abstand, float Gier, float Neigung, bool Raster, bool Kies)>
        {
            ("10-uebersicht", 13, new(235, 0, 60), 430, 24, 26, false, false),
            ("11-von-oben", 13, new(155, 0, 0), 520, 0, 85, false, false),
            ("12-ganze-karte", 13, new(0, 0, 0), 2300, 0, 80, true, false),
            ("13-kran", 13, new(155, 8, 118), 85, -40, 14, false, false),
            ("14-block", 13, new(190, 0, 24), 70, 25, 20, false, false),
            ("15-tor", 13, new(155, 0, -190), 45, 30, 16, false, false),
            ("16-schiff-von-see", 13, new(155, 0, 139), 130, 20, 8, false, false),
            ("18-abstellplatz", 13, new(25, 0, 74), 62, -30, 28, false, false),
            ("19-quergang", 13, new(224, 0, 2), 80, 35, 30, false, false),
            ("17-abend", 18, new(155, 0, 60), 300, 60, 10, false, false),
            ("30-nacht-uebersicht", 23, new(235, 0, 60), 430, 24, 26, false, false),
            ("31-nacht-kran", 23, new(155, 6, 118), 85, -40, 14, false, false),
            ("32-nacht-block", 23, new(190, 0, 24), 70, 25, 20, false, false),
            ("33-nacht-tor", 23, new(155, 0, -190), 60, 30, 16, false, false),
            ("34-nacht-weit", 23, new(150, 0, 50), 1100, 10, 14, false, false),
            ("35-nacht-von-oben", 23, new(155, 0, 0), 520, 0, 85, false, false),
            ("50-kies-uebersicht", 13, new(385, 0, 75), 170, 20, 28, false, true),
            ("51-kies-greifer", 13, new(390, 8, 95), 75, -50, 16, false, true),
            ("52-kies-radlader", 13, new(390, 0, 60), 45, 150, 22, false, true),
            ("53-kies-schiff", 13, new(390, 2, 135), 70, 25, 40, false, true),
            ("54-kies-von-oben", 13, new(400, 0, 60), 260, 0, 85, false, true),
            ("55-uebersicht-beide", 13, new(235, 0, 60), 430, 24, 26, false, true),
            ("56-kies-nacht", 23, new(385, 0, 75), 170, 20, 28, false, true),
            ("57-kies-nacht-radlader", 23, new(390, 0, 60), 45, 150, 22, false, true),
        };
        int letzteStunde = -1;
        bool letzteFracht = false;
        foreach (var a in ansichten)
        {
            if (a.Stunde != letzteStunde || a.Kies != letzteFracht) await Um(a.Stunde, a.Kies);
            (letzteStunde, letzteFracht) = (a.Stunde, a.Kies);
            haupt.Raster = a.Raster;
            k.Stelle(a.Blick, a.Abstand, a.Gier, a.Neigung);
            k.Sofort();
            await Bilder(40);
            await Bild(a.Name);
            if (a.Name != "55-uebersicht-beide") continue;
            // Dieselbe Lieferung, von vier Seiten angesehen
            var h = haupt.Welt.Hafen!;
            var kiesschiff = h.Schiffe.First(s => s.Phase == Schiffsphase.Loeschen && s.Menge > 0);
            foreach (var (name, was) in new[] { ("58-auskunft-schiff", (Sache.Schiff, kiesschiff.Id)), ("59-auskunft-kipper", (Sache.Fahrzeug, h.Radlader[0].Fahrzeug)), ("60-auskunft-greifer", (Sache.Kran, 2)), ("61-auskunft-halde", (Sache.Halde, 0)) })
            {
                haupt.GeheZu(was);
                k.Naehere(70);
                await Sekunden(1.5);
                Pruefe($"{name}: ausgewählt und im Blick", haupt.Gewaehlt == was && haupt.Folgt);
                await Bild(name);
            }
            haupt.Waehle(default);
        }
    }
}
