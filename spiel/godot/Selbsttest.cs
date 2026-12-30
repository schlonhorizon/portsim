using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Portsim.Simulation;

namespace Portsim.Bild;

/// <summary>
/// Bedient das Spiel von selbst über echte Tasten und Mausklicks und macht Bilder. Start mit: PORTSIM.exe -- --test=Ordner [--teil=bedienung|ansichten|reise|kette|bauen|kies|bildzeit]
/// Alles landet in diesem Ordner, eigene Spielstände bleiben unberührt.
/// </summary>
public partial class Selbsttest(Haupt haupt) : Node
{
    private int _fehler;

    public Selbsttest() : this(null!) { }

    public override void _Ready() => _ = Laufe();

    // Beim Bauen wird jedes einzelne Bild gemessen, nicht nur ausgesuchte Eingriffe. Ein Lager ohne Nachbarn hielt das Spiel einmal 13 Sekunden lang an, und kein Test hatte hingesehen.
    private bool _misst;
    private Vector2? _haenge;
    private string _gerade = "";
    private readonly Dictionary<string, double> _schritte = new();

    public override void _Process(double delta)
    {
        if (_haenge is { } wo)
        {
            // Das Spiel steht 0,7 Sekunden still, und genau dann klickt jemand
            _haenge = null;
            foreach (bool an in new[] { true, false }) Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = an, Position = wo, GlobalPosition = wo });
            OS.DelayMsec(700);
        }
        if (!_misst) return;
        double ms = haupt.RechneMs + haupt.ZeichneMs;
        if (ms > _schritte.GetValueOrDefault(_gerade)) _schritte[_gerade] = ms;
    }

    private void PruefeSchritte()
    {
        _misst = false;
        GD.Print("       Längstes Bild je Werkzeug: " + string.Join(", ", _schritte.OrderByDescending(s => s.Value).Select(s => $"{s.Key} {s.Value:0} ms")));
        var (name, laengstes) = _schritte.MaxBy(s => s.Value);
        Pruefe("Kein Bauschritt hält das Spiel an, Grenze 100 ms", laengstes < 100, $"höchstens {laengstes:0} ms ({name})");
        Pruefe("Der Arbeitsspeicher läuft beim Bauen nicht voll, Grenze 3 GB", System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 is var mb && mb < 3_000_000_000, $"{mb / 1_000_000} MB");
        _schritte.Clear();
    }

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
        await Druecke(knopf);
    }

    private async Task Druecke(Button knopf)
    {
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
            GetWindow().MousePassthrough = true; // die echte Maus soll nicht dazwischenfahren
            await Bilder(60);
            string? teil = OS.GetCmdlineUserArgs().FirstOrDefault(a => a.StartsWith("--teil="))?["--teil=".Length..];
            if (teil is null or "bedienung") await Bedienung();
            if (teil is null or "reise") await Reise();
            if (teil is null or "kette") await Kette();
            if (teil is null or "bauen") await Bauen();
            if (teil is null or "kies") await Kiesumschlag();
            if (teil is null or "neuling") await Neuling();
            if (teil is null or "hilfen") await Hilfen();
            if (teil is null or "kai") await Kai();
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
        // Vorher steht noch nicht fest, welcher Kran wo anfängt
        haupt.Stufe = 0;
        for (int i = 0; i < 100_000 && !haupt.Welt.Hafen!.Krane.Any(k => k.Phase == Kranphase.ZumSchiff && haupt.Welt.Hafen.FindeSchiff(k.Schiff) is { Ladung.Count: > 10 }); i++) haupt.Vorspulen(1);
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
        Pruefe("Der Container verlässt die Karte", haupt.Welt.Hafen!.FindeContainer(was.Id) == null, $"nach {(Time.GetTicksUsec() - ab) / 1e6:0} s, {bilder} Bilder, je Stufe {string.Join(", ", stufen.Skip(1))}{Rest()}");
        string Rest() => haupt.Welt.Hafen!.FindeContainer(was.Id) is not { } c ? "" : $", noch da: {c.Ort} bei {c.Halter}, Abholung {c.Abholung}, jetzt {haupt.Welt.Uhr.Takt}, erreicht {string.Join(" ", Enum.GetValues<Station>().Select(x => $"{x}:{c.Erreicht(x)}"))}";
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
            var halde = haupt.Welt.Hafen.Halden[0];
            int grat = (p.GratY - p.Y0) / Haldenplatz.Raster, hoch = Enumerable.Range(0, p.Breit).MaxBy(i => halde.Hoehe(i, grat)); // dort liegt gerade am meisten
            var berg = haupt.Welt.Karte.Ort(p.Achse.Welt(p.X0 + hoch * Haldenplatz.Raster, p.GratY), halde.Hoehe(hoch, grat) / 1000f);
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

    // ---------------------------------------------------------------- Bauen

    /// <summary>Bewegt die Maus auf eine Stelle der Karte und klickt. Genau so, wie ein Spieler baut.</summary>
    private async Task Zeige((int X, int Y) wo, bool klick = true, bool strg = false)
    {
        float hoch = haupt.Bau.Gewaehlt?.Art is Werkart.Kaimauer or Werkart.Kran ? Hafen.Kaihoehe / 1000f : 0;
        var ort = haupt.Welt.Karte.Ort(wo, hoch);
        if (hoch == 0) ort.Y = haupt.Welt.Karte.Oberflaeche(ort.X, ort.Z);
        var maus = haupt.Kamera.UnprojectPosition(ort) * GetWindow().ContentScaleFactor;
        Input.ParseInputEvent(new InputEventMouseMotion { Position = maus, GlobalPosition = maus });
        await Bilder(8);
        if (!klick) return;
        foreach (bool an in new[] { true, false })
        {
            Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = an, Position = maus, GlobalPosition = maus });
            await Bilder(3);
        }
    }

    private async Task Werkzeug(string name)
    {
        _gerade = name;
        if (haupt.Bau.Gewaehlt?.Name != name) await Klick(name);
        Pruefe($"Werkzeug {name} ist gewählt", haupt.Bau.Gewaehlt?.Name == name);
    }

    /// <summary>Ein Werkzeug nehmen und der Reihe nach klicken. Danach muss die erwartete Zahl an Bauwerken dazugekommen sein.</summary>
    private async Task Baue(string werkzeug, int neue, params (int X, int Y)[] klicks)
    {
        int vorher = haupt.Welt.Werke.Count;
        await Werkzeug(werkzeug);
        foreach (var p in klicks) await Zeige(p);
        Pruefe($"{werkzeug}: {neue} gebaut", haupt.Welt.Werke.Count == vorher + neue, $"{haupt.Welt.Werke.Count - vorher}, {haupt.Bau.Ergebnis?.Grund}");
    }

    /// <summary>Kauft Fahrzeuge im Menü des ersten Terminals, mit den Knöpfen dort.</summary>
    private async Task Kaufe(int zugmaschinen, int stapler)
    {
        var h = haupt.Welt.Hafen!;
        haupt.Bau.Nimm(null);
        haupt.Waehle((Sache.Bauwerk, h.Plan.Terminals[0].Werk));
        await Bilder(4);
        for (int art = 0; art < 2; art++)
            for (int i = 0; i < (art == 0 ? zugmaschinen : stapler); i++)
            {
                var mehr = haupt.Oberflaeche.FindChildren("*", "Button", true, false).Cast<Button>().Where(b => b.IsVisibleInTree() && b.Text == "+").ElementAtOrDefault(art);
                if (mehr == null || mehr.Disabled) { Pruefe("Der Knopf zum Kaufen ist da", false); return; }
                await Druecke(mehr);
            }
        h = haupt.Welt.Hafen!;
        Pruefe("Fahrzeuge kauft man im Menü des Terminals", h.Plan.Zugmaschinen.Length >= zugmaschinen && h.Plan.Stapler.Length >= stapler, $"{h.Plan.Zugmaschinen.Length} Zugmaschinen, {h.Plan.Stapler.Length} Reach Stacker");
    }

    /// <summary>Baut auf leerem Gelände einen schrägen Hafen, lässt ihn laufen und baut ihn um. Alles mit der Maus.</summary>
    private async Task Bauen()
    {
        haupt.Oberflaeche.HilfeOffen = false;
        await Taste(Key.Escape);
        await Klick("Neuer Hafen");
        await Bild("70-neuer-hafen");
        await Klick("Leeres Gelände");
        await Sekunden(1);
        Pruefe("Leeres Gelände: nur die Landstraße ist da", haupt.Welt.Werke.Count == 1 && !haupt.Oberflaeche.MenueOffen);
        await Bild("71-leer");
        haupt.Stufe = 1;
        _misst = true;
        haupt.Kamera.Stelle(haupt.Welt.Karte.Ort(new ValueTuple<int, int>(230_000, 1_080_000), 0), 760, 0, 80);
        haupt.Kamera.Sofort();
        await Bilder(5);

        await Werkzeug("Kaimauer");
        await Zeige((60_000, 880_000));
        await Zeige((398_000, 966_000), klick: false);
        await Bild("72-kaimauer");
        await Zeige((398_000, 966_000));
        await Zeige((398_000, 966_000)); // zweiter Klick auf dieselbe Stelle: fertig
        Pruefe("Kaimauer steht", haupt.Welt.Hafen!.Plan.Kais.Length == 1, haupt.Bau.Ergebnis?.Grund ?? "");
        if (haupt.Welt.Hafen.Plan.Kais.Length == 0) { await Bild("72-fehlt"); return; }
        var kai = haupt.Welt.Hafen.Plan.Kais[0];
        (int X, int Y) P(double laengs, double quer) => kai.Achse.Ab(kai.Von, (int)(laengs * 1000), (int)(quer * 1000));
        double grad = Mathf.RadToDeg(kai.Achse.Winkel());
        Pruefe("Der Winkel rastet auf 15 Grad ein", Math.Abs(grad - 15) < 0.05, $"{grad:0.00}°");

        // Die Mausklicks liegen absichtlich ein, zwei Meter daneben. Das Einrasten muss es richten.
        double l = kai.Laenge / 1000.0;
        await Werkzeug("Terminal");
        foreach (var p in new[] { P(1, 1), P(l - 1, 1), P(l + 1, 181) }) await Zeige(p);
        await Zeige(P(2, 179), klick: false);
        await Bild("73-terminal");
        await Zeige(P(2, 179));
        await Zeige(P(1, 1));
        var rand = haupt.Welt.Hafen.Plan.Terminals.FirstOrDefault()?.Rand;
        Pruefe("Das Terminal ist ein genaues Rechteck am Kai", rand?.Length == 4 && rand.Contains(kai.Von) && rand.Contains(kai.Bis) && rand.All(e => kai.Achse.Hier((long)e.X - kai.Von.X, (long)e.Y - kai.Von.Y) is var h && (Math.Abs(h.X) < 20 || Math.Abs(h.X - kai.Laenge) < 20)), rand == null ? haupt.Bau.Ergebnis?.Grund ?? "" : string.Join(" ", rand));

        await Werkzeug("Straße");
        await Klick("Einbahnstraße");
        foreach (var p in new[] { P(20, 33), P(l - 20, 31), P(l - 21, 101), P(19, 100.6) }) await Zeige(p);
        await Zeige(P(21, 33), klick: false);
        await Bild("74-strasse");
        await Zeige(P(21, 33));
        Pruefe("Vier Einbahnstraßen im Kreis", haupt.Welt.Werke.Count(w => w.Art == Werkart.Strasse && w.Einbahn) == 4, haupt.Bau.Ergebnis?.Grund ?? "");
        await Taste(Key.Escape);
        await Klick("Einbahnstraße");
        var ende = P(l - 20, 100);
        await Baue("Straße", 1, ende, (ende.X + 6_000, 1_301_000));
        await Taste(Key.Escape);

        await Werkzeug("Mobilkran");
        await Zeige(P(100, 1), klick: false);
        await Bild("75-kran");
        await Zeige(P(100, 1));
        await Zeige(P(120, 1));
        await Zeige(P(140, 1), klick: false);
        await Bild("76-zwei-krane");
        Pruefe("Krane dürfen dicht nebeneinander stehen", haupt.Welt.Hafen.Plan.Krane.Length == 2, haupt.Bau.Ergebnis?.Grund ?? "keine Antwort");
        Pruefe("Vor dem Klick steht da, wie viele an einem Schiff arbeiten", haupt.Zeichnung.Text.Contains("an einem Schiff arbeiten") || haupt.Zeichnung.Text.Contains("An einem Schiff"), haupt.Zeichnung.Text);
        await Zeige(P(230, 1));
        await Werkzeug("Containerlager");
        await Zeige(P(60, 101));
        await Zeige(P(291, 166), klick: false);
        await Bild("77-lager");
        await Zeige(P(291, 166));
        Pruefe("Bis zur Maus aufgezogen, sechs Reihen tief", haupt.Welt.Hafen.Plan.Bloecke is { Length: 3 } tief && tief[2].Reihennummer(1) == 6, haupt.Bau.Ergebnis?.Grund ?? $"{haupt.Welt.Hafen.Plan.Bloecke.Length} Blöcke");
        await Zeige(P(60, 101));
        await Zeige(P(291, 86));
        Pruefe("Zwei Containerlager", haupt.Welt.Hafen.Plan.Bloecke.Count(b => b.Teil == 0) == 2, haupt.Bau.Ergebnis?.Grund ?? "");
        await Kaufe(4, 2);
        await Baue("Tor", 1, (ende.X + 4_000, 1_210_000));
        await Baue("Lichtmast", 2, P(120, 65), P(220, 65));
        await Werkzeug("Lichtmast");
        await Zeige(P(318, 67), klick: false);
        await Bild("78-gleicher-abstand");
        await Zeige(P(318, 67));
        await Baue("Laterne", 1, (ende.X + 11_000, 1_150_000));
        await Baue("Gebäude", 1, P(120, 180));
        await Taste(Key.Escape);
        PruefeSchritte();
        Pruefe("Esc legt das Werkzeug weg", haupt.Bau.Gewaehlt == null && !haupt.Oberflaeche.MenueOffen);
        var fehlt = Auskunft.Maengel(haupt.Welt.Hafen);
        Pruefe("Dem Hafen fehlt nichts", fehlt.Count == 0, string.Join(" | ", fehlt.Select(f => f.Text)));
        haupt.Kamera.Stelle(haupt.Welt.Karte.Ort(P(l / 2, 60), 0), 430, 30, 30);
        haupt.Kamera.Sofort();
        await Bild("79-fertig");

        for (int i = 0; i < 24; i++) { haupt.EineStunde(); await Bilder(1); }
        long geholt = haupt.Welt.Hafen.Ausgeliefert, schiffe = haupt.Welt.Hafen.Abgefertigt;
        Pruefe("Der selbst gebaute Hafen läuft", geholt > 100 && schiffe > 3, $"{geholt} Container abgeholt, {schiffe} Schiffe in einem Tag");
        for (int i = 0; i < 5_000 && (haupt.Welt.Uhr.Stunde != 13 || haupt.Welt.Hafen.Schiffe.All(s => s.Phase != Schiffsphase.Loeschen)); i++) haupt.Vorspulen(200);
        await Bild("80-in-betrieb");
        haupt.Kamera.Stelle(haupt.Welt.Karte.Ort(P(100, 10), 0), 95, -15, 24);
        haupt.Kamera.Sofort();
        await Bild("81-kran-schraeg");
        haupt.Kamera.Stelle(haupt.Welt.Karte.Ort(P(180, 100), 0), 110, 40, 28);
        haupt.Kamera.Sofort();
        await Bild("82-lager-schraeg");

        // Umbauen, während Verkehr läuft
        haupt.Kamera.Stelle(haupt.Welt.Karte.Ort(P(l / 2, 100), 0), 560, 0, 70);
        haupt.Kamera.Sofort();
        haupt.Stufe = 1;
        await Bilder(30);
        await Zeige(P(180, 118));
        int lager = haupt.WerkVon(haupt.Gewaehlt);
        for (int i = 0; i < 20 && haupt.Welt.FindeWerk(haupt.WerkVon(haupt.Gewaehlt))?.Art != Werkart.Strasse; i++) { await Zeige(P(20 + i % 5 * 3, 66)); await Bilder(20); } // fährt oder steht dort gerade jemand, trifft der Klick ihn
        int strasse = haupt.WerkVon(haupt.Gewaehlt);
        Pruefe("Ein Klick wählt eine Straße", haupt.Welt.FindeWerk(strasse)?.Art == Werkart.Strasse, $"{haupt.Gewaehlt}");
        await Bild("83-strasse-gewaehlt");
        await Klick("Umbenennen");
        var feld = haupt.Oberflaeche.FindChildren("*", "LineEdit", true, false).Cast<LineEdit>().First(f => f.IsVisibleInTree());
        feld.Text = "Westseite";
        feld.EmitSignal(LineEdit.SignalName.TextSubmitted, feld.Text);
        await Bilder(3);
        Pruefe("Eine Straße bekommt einen eigenen Namen", haupt.Welt.FindeWerk(strasse)?.Name == "Westseite", haupt.Welt.FindeWerk(strasse)?.Name ?? "");
        var plan = haupt.Welt.Hafen.Plan;
        int block = plan.Bloecke[0].Werk;
        haupt.Waehle((Sache.Bauwerk, block));
        await Bilder(3);
        await Klick("Abreißen");
        await Bilder(3);
        // Der Knopf in der Bauleiste heißt genauso wie der in der Auskunft
        if (haupt.Bau.Gewaehlt != null) { haupt.Bau.Nimm(null); haupt.Waehle((Sache.Bauwerk, block)); haupt.ReisseGewaehltes(); await Bilder(3); }
        Pruefe("Ein volles Lager wird vorgemerkt und bleibt stehen", haupt.Welt.FindeWerk(block) is { Abriss: true });
        await Bild("84-vorgemerkt");
        for (int i = 0; i < 48 && haupt.Welt.FindeWerk(block) != null; i++) { haupt.EineStunde(); await Bilder(1); }
        Pruefe("Das Lager ist geleert und verschwunden", haupt.Welt.FindeWerk(block) == null, haupt.Welt.WasHaelt(block) + Stand());
        string Stand()
        {
            var h = haupt.Welt.Hafen!;
            return $" {h.Container.Count(c => c.Ort == Ort.Lager && h.Plan.Bloecke[c.Halter].Werk == block)} Container stehen noch da. Reach Stacker: {string.Join(", ", h.Stapler.Select(t => $"{t.Phase} {t.Grund}"))}. Fahrzeuge: {string.Join(", ", h.Verkehr.Fahrzeuge.GroupBy(f => (f.Aufgabe, f.Grund)).Select(g => $"{g.Count()} {g.Key.Aufgabe} {g.Key.Grund}"))}";
        }
        await Bild("85-lager-weg");
        string sagt = "";
        void Hoere(Rueckmeldung m) => sagt = m.Grund;
        haupt.Welt.Gemeldet += Hoere;
        Input.ParseInputEvent(new InputEventKey { Keycode = Key.Z, PhysicalKeycode = Key.Z, CtrlPressed = true, Pressed = true });
        await Bilder(3);
        Pruefe("Strg Z stellt es wieder hin", haupt.Welt.FindeWerk(block) is { Abriss: false }, sagt);
        haupt.Welt.Gemeldet -= Hoere;

        // Eingriffe im laufenden Verkehr, gemessen über ganze Bilder: rechnen, neu zeichnen, alles zusammen
        haupt.Waehle(default);
        haupt.Synchron = false;
        for (int i = 0; i < 6; i++) { haupt.EineStunde(); await Bilder(2); }
        haupt.Stufe = 4;
        await Sekunden(1);
        var ecke = haupt.Welt.Werke.Where(w => w.Art == Werkart.Strasse && w.Einbahn).ElementAt(2).Punkt(1);
        double laengstes = 0, summe = 0;
        string bei = "";
        int eingriffe = 0;
        for (int runde = 0; runde < 10; runde++)
            foreach (var (name, befehl) in new (string, Befehl)[]
            {
                ("Straße", new Befehl(BefehlArt.Bauen, (int)Werkart.Strasse, zahlen: [ecke.X, ecke.Y, P(20 + runde, 230).X, P(20 + runde, 230).Y, 0, 0, 0, 0])),
                ("Straße zurück", new Befehl(BefehlArt.Rueckgaengig)),
                ("Kaimauer", new Befehl(BefehlArt.Bauen, (int)Werkart.Kaimauer, zahlen: [1_005_000 + runde * 1_000, 870_000, 1_400_000, 870_000])),
                ("Kaimauer zurück", new Befehl(BefehlArt.Rueckgaengig)),
                ("Lichtmast", new Befehl(BefehlArt.Bauen, (int)Werkart.Licht, zahlen: [P(150 + runde, 65).X, P(150 + runde, 65).Y, 0])),
                ("Lichtmast zurück", new Befehl(BefehlArt.Rueckgaengig)),
            })
            {
                await Bilder(3);
                var alt = haupt.Welt.Hafen.Plan;
                haupt.Welt.Gib(befehl);
                ulong ab = Time.GetTicksUsec();
                await Bilder(1); // das Bild, in dem gebaut wird
                double rechne = haupt.RechneMs, zeichne = haupt.ZeichneMs;
                // Steht gerade ein Fahrzeug im Weg, sagt das Spiel, man soll es gleich noch einmal versuchen
                for (int noch = 0; noch < 40 && haupt.Welt.Hafen.Plan == alt; noch++)
                {
                    if (befehl.Art == BefehlArt.Bauen && !haupt.Welt.Probiere((Werkart)befehl.Wert, [.. befehl.Zahlen]).Grund.Contains("Gleich noch einmal")) break;
                    await Bilder(5);
                    haupt.Welt.Gib(befehl);
                    ab = Time.GetTicksUsec();
                    await Bilder(1);
                    (rechne, zeichne) = (haupt.RechneMs, haupt.ZeichneMs);
                }
                await Bilder(1); // und das nächste, denn erst dann ist es fertig gezeichnet
                GD.Print($"       {name}: {(Time.GetTicksUsec() - ab) / 1000.0:0} ms, Befehl {rechne:0}, Hafen {zeichne:0}");
                double ms = (Time.GetTicksUsec() - ab) / 1000.0;
                if (haupt.Welt.Hafen.Plan == alt) { Pruefe($"{name} wird ausgeführt", false, befehl.Art == BefehlArt.Bauen ? haupt.Welt.Probiere((Werkart)befehl.Wert, [.. befehl.Zahlen]).Grund : ""); continue; }
                eingriffe++;
                summe += ms;
                if (ms > laengstes) (laengstes, bei) = (ms, name);
            }
        haupt.Synchron = true;
        Pruefe("Jeder Eingriff bleibt unter 100 ms, mit neuem Bild", eingriffe > 50 && laengstes < 100, $"im Mittel {summe / Math.Max(1, eingriffe):0} ms, höchstens {laengstes:0} ms ({bei}), {eingriffe} Eingriffe bei {haupt.Welt.Werke.Count} Bauwerken");
        haupt.Stufe = 0;
        await Taste(Key.F5);
        ulong soll = haupt.Welt.Pruefe().Gesamt;
        await Taste(Key.F9);
        Pruefe("Der gebaute Hafen lässt sich speichern und laden", haupt.Welt.Pruefe().Gesamt == soll);
        await Bild("86-geladen");
        Pruefe("Das zweite Lager ist angeklickt worden", lager != 0);
    }

    /// <summary>Ein schiefes Viereck aus Straßen, das sich genau schließt, und ein einzelner Abschnitt, der wieder verschwindet.</summary>
    private async Task Hilfen()
    {
        haupt.Oberflaeche.HilfeOffen = false;
        haupt.Neu(leer: true);
        haupt.Kamera.Stelle(haupt.Welt.Karte.Ort(new ValueTuple<int, int>(640_000, 1_600_000), 0), 560, 0, 80);
        haupt.Kamera.Sofort();
        await Bilder(5);
        var r = Achse.Von((0, 0), (799, 602)); // knapp 37 Grad, passt zu keinem Raster
        (int X, int Y) a = (560_000, 1_480_000);
        (int X, int Y) P(double laengs, double quer) => r.Ab(a, (int)(laengs * 1000), (int)(quer * 1000));
        await Werkzeug("Straße");
        await Zeige(a);
        // Die erste Seite mit Strg ganz frei
        Input.ParseInputEvent(new InputEventKey { Keycode = Key.Ctrl, PhysicalKeycode = Key.Ctrl, Pressed = true });
        await Zeige(P(240, 0));
        Input.ParseInputEvent(new InputEventKey { Keycode = Key.Ctrl, PhysicalKeycode = Key.Ctrl, Pressed = false });
        await Zeige(P(241, 131));
        await Zeige(P(3, 128), klick: false);
        await Bild("92-hilfslinie");
        Pruefe("Eine Hilfslinie zeigt, wo das Viereck genau aufgeht", haupt.Zeichnung.Text.Contains("Auf einer Linie"), haupt.Zeichnung.Text);
        await Zeige(P(3, 128));
        await Zeige(P(1, 2));
        await Taste(Key.Escape);
        var seiten = haupt.Welt.Werke.Where(w => w is { Art: Werkart.Strasse, Fest: false }).ToArray();
        double schief = 0;
        for (int i = 0; i < seiten.Length; i++) schief = Math.Max(schief, Math.Abs(Achse.Von(seiten[i].Punkt(0), seiten[i].Punkt(1)).Gleich(Achse.Von(seiten[(i + 1) % seiten.Length].Punkt(0), seiten[(i + 1) % seiten.Length].Punkt(1)))) / 1e6);
        Pruefe("Vier Straßen ergeben ein genaues Viereck", seiten.Length == 4 && schief < 0.0002, $"{seiten.Length} Straßen, größte Abweichung {Mathf.RadToDeg(Math.Asin(schief)):0.000}°");

        // Eine lange Straße quer durch, dann nur das Stück in der Mitte weg
        await Baue("Straße", 1, P(120, -90), P(120, 220));
        await Taste(Key.Escape);
        int lang = haupt.Welt.Werke[^1].Nr, vorher = haupt.Welt.Werke.Count;
        await Werkzeug("Abreißen");
        await Zeige(P(120, 65), klick: false);
        await Bild("93-abschnitt");
        await Zeige(P(120, 65));
        var netz = haupt.Welt.Hafen!.Plan.Netz;
        var stuecke = netz.Strassen.Where(s => haupt.Welt.FindeWerk(s.Werk) is { Fest: false }).ToArray();
        Pruefe("Nur das Stück zwischen den Kreuzungen ist weg", haupt.Welt.Werke.Count == vorher + 1 && haupt.Welt.FindeWerk(lang) != null && stuecke.Length == 8, $"{haupt.Welt.Werke.Count - vorher}, {stuecke.Length} Stücke");
        await Zeige(P(120, -40), klick: false);
        await Bild("94-abschnitt-weg");
        await Taste(Key.Escape);
        haupt.NimmZurueck();
        await Bilder(5);
        Pruefe("Rückgängig setzt die Straße wieder zusammen", haupt.Welt.Werke.Count == vorher);
    }

    /// <summary>Eine Kaimauer mit Ecken, gezogen mit der Maus. Dahinter ein Hafen, in dem Schiffe frei anlegen und zwei Krane sich eins teilen.</summary>
    private async Task Kai()
    {
        haupt.Oberflaeche.HilfeOffen = false;
        haupt.Neu(leer: true);
        haupt.Kamera.Stelle(haupt.Welt.Karte.Ort(new ValueTuple<int, int>(240_000, 1_010_000), 0), 560, 0, 80);
        haupt.Kamera.Sofort();
        await Bilder(5);
        var r = Achse.Von((60_000, 880_000), (400_000, 960_000));
        (int X, int Y) P(double laengs, double quer) => r.Ab((60_000, 880_000), (int)(laengs * 1000), (int)(quer * 1000));
        (int X, int Y)[] ecken = [P(-15, 15), P(0, 0), P(215, 0), P(225, 10), P(338, 10), P(349, 24)];
        haupt.Bau.Einrasten = haupt.Bau.WinkelFest = false;
        await Werkzeug("Kaimauer");
        foreach (var e in ecken) await Zeige(e);
        Pruefe("Nach jeder Ecke geht die Mauer weiter", haupt.Welt.Hafen!.Plan.Kais.Length == 0);
        await Bild("95-mauer-mit-ecken");
        await Zeige(ecken[^1]);
        Pruefe("Eine Kaimauer mit vier Ecken steht", haupt.Welt.Hafen!.Plan.Kais.Length == 5, haupt.Bau.Ergebnis?.Grund ?? "");
        await Taste(Key.Escape);
        haupt.Bau.Einrasten = haupt.Bau.WinkelFest = true;

        // Der Rest geht als Befehl, die Maus ist anderswo geprüft
        string schlecht = "";
        void Los(Werkart art, (int X, int Y)[] punkte, params int[] dazu)
        {
            var b = new Befehl(BefehlArt.Bauen, (int)art, zahlen: [.. punkte.SelectMany(p => new[] { p.X, p.Y }), .. dazu]);
            haupt.Welt.Gemeldet += Merke;
            haupt.Welt.Gib(b);
            haupt.Welt.FuehreAus();
            haupt.Welt.Gemeldet -= Merke;
            void Merke(Rueckmeldung m) { if (!m.Geklappt) schlecht += $"{art}: {m.Grund} "; }
        }
        void Strasse((int, int) a, (int, int) b, bool einbahn = true) => Los(Werkart.Strasse, [a, b], einbahn ? 1 : 0, 0, 0, 0);
        Los(Werkart.Terminal, [P(0, 0), P(215, 0), P(225, 10), P(338, 10), P(349, 24), P(349, 180), P(0, 180)]);
        Strasse(P(5, 32), P(200, 32));
        Strasse(P(200, 32), P(250, 42));
        Strasse(P(250, 42), P(344, 42));
        Strasse(P(344, 42), P(344, 110));
        Strasse(P(344, 110), P(5, 110));
        Strasse(P(5, 110), P(5, 32));
        Strasse(P(344, 110), (430_000, 1_300_000), einbahn: false);
        Los(Werkart.Kran, [P(80, 0)], 0);
        Los(Werkart.Kran, [P(152, 0)], 0);
        Los(Werkart.Containerlager, [P(40, 110), P(300, 110)], 1, 3, 4);
        Los(Werkart.Containerlager, [P(40, 110), P(180, 110)], -1, 3);
        for (int i = 0; i < 4; i++) Los(Werkart.Zugmaschine, [P(100 + 5 * i, 55)]);
        foreach (var (x, y) in new[] { (95, 124), (240, 124), (95, 96), (150, 96) }) Los(Werkart.Stapler, [P(x, y)]);
        var oben = P(344, 110);
        Los(Werkart.Tor, [((oben.X + 860_000) / 3, (oben.Y + 2_600_000) / 3)]);
        await Bilder(5);
        schlecht += string.Join(" ", Auskunft.Maengel(haupt.Welt.Hafen!).Select(m => m.Text));
        Pruefe("Der Hafen hinter der Mauer ist fertig", schlecht == "", schlecht);
        if (schlecht != "") return;
        var h = haupt.Welt.Hafen!;
        for (int i = 0; i < 100_000 && !h.Schiffe.Any(s => h.Krane.Count(k => k.Schiff == s.Id && k.Bucht >= 0) == 2); i++) { haupt.Vorspulen(1); h = haupt.Welt.Hafen!; }
        var schiff = h.Schiffe.FirstOrDefault(s => h.Krane.Count(k => k.Schiff == s.Id) == 2);
        Pruefe("Zwei Krane arbeiten zugleich an einem Schiff", schiff != null);
        if (schiff == null) return;
        for (int i = 0; i < 1_000_000 && (haupt.Welt.Uhr.Stunde != 13 || !h.Schiffe.Any(s => h.Krane.Count(k => k.Schiff == s.Id && k.Bucht >= 0) == 2)); i++) { haupt.Vorspulen(1); h = haupt.Welt.Hafen!; }
        haupt.Kamera.Stelle(haupt.Welt.Karte.Ort(P(116, 0), 0), 190, 200, 28);
        haupt.Kamera.Sofort();
        await Bilder(5);
        await Bild("96-zwei-krane-ein-schiff");
        haupt.Kamera.Stelle(haupt.Welt.Karte.Ort(P(220, 5), 0), 90, 200, 35);
        haupt.Kamera.Sofort();
        await Bilder(5);
        await Bild("97-ecke-der-mauer");
        haupt.Kamera.Stelle(haupt.Welt.Karte.Ort(P(0, 5), 0), 90, 170, 35);
        haupt.Kamera.Sofort();
        await Bilder(5);
        await Bild("98-ende-der-mauer");
        haupt.Waehle((Sache.Bauwerk, h.Plan.Kais[0].Werk));
        await Bilder(5);
        await Bild("99-auskunft-kai");
        haupt.Waehle(default);
    }

    /// <summary>Ein Hafen nur für Kies, mit einer Kurve als Zufahrt.</summary>
    private async Task Kiesumschlag()
    {
        haupt.Oberflaeche.HilfeOffen = false;
        haupt.Neu(leer: true);
        haupt.Kamera.Stelle(haupt.Welt.Karte.Ort(new ValueTuple<int, int>(1_180_000, 1_060_000), 0), 880, 0, 80);
        haupt.Kamera.Sofort();
        await Bilder(5);
        await Baue("Kaimauer", 1, (1_100_000, 870_000), (1_330_000, 870_500), (1_330_000, 870_500));
        await Baue("Terminal", 1, (1_100_500, 870_500), (1_329_500, 870_500), (1_330_500, 971_000), (1_100_500, 970_500), (1_100_500, 870_500));
        await Baue("Straße", 2, (1_290_000, 1_300_500), (1_291_000, 958_500), (1_130_000, 957_000));
        await Klick("Kurve");
        await Zeige((1_000_500, 958_500));
        await Zeige((1_000_500, 1_300_500), klick: false);
        await Bild("87-kurve");
        await Baue("Straße", 1, (1_000_500, 1_300_500));
        await Klick("Kurve");
        await Baue("Greiferkran", 1, (1_210_000, 871_000));
        await Werkzeug("Halde");
        await Zeige((1_174_000, 959_000));
        await Zeige((1_246_000, 895_000), klick: false);
        await Bild("88-halde");
        await Baue("Halde", 1, (1_246_000, 895_000));
        await Baue("Tor", 1, (1_291_000, 1_200_000));
        await Taste(Key.Escape);
        var fehlt = Auskunft.Maengel(haupt.Welt.Hafen!);
        Pruefe("Dem Kiesumschlag fehlt nichts", fehlt.Count == 0, string.Join(" | ", fehlt.Select(f => f.Text)));
        int meistes = 0;
        for (int i = 0; i < 28; i++) { haupt.EineStunde(); await Bilder(1); meistes = Math.Max(meistes, (int)haupt.Welt.Hafen!.Halden[0].Menge); }
        Pruefe("Ein Schiff bringt Kies auf die Halde", meistes > 500_000 && haupt.Welt.Hafen!.Abgefertigt > 0, $"höchstens {meistes / 1000} t, {haupt.Welt.Hafen!.Abgefertigt} Schiffe");
        haupt.Kamera.Stelle(haupt.Welt.Karte.Ort(new ValueTuple<int, int>(1_190_000, 960_000), 0), 330, 30, 30);
        haupt.Kamera.Sofort();
        await Bild("89-kies");
        await Taste(Key.O);
        await Sekunden(1);
        await Bild("90-draufsicht");
        Pruefe("Taste O schaut senkrecht von oben", haupt.Kamera.VonOben);
        await Taste(Key.O);
        await Sekunden(1.5);
        await Klick("Abreißen");
        await Zeige((1_110_000, 965_000));
        int terminal = haupt.Welt.Werke.First(w => w.Art == Werkart.Terminal).Nr;
        Pruefe("Der erste Klick auf ein Terminal mit Inhalt fragt nur nach", haupt.Welt.FindeWerk(terminal) is { Abriss: false });
        await Sekunden(0.6);
        _haenge = haupt.Kamera.UnprojectPosition(haupt.Welt.Karte.Ort(new ValueTuple<int, int>(1_110_000, 965_000), Hafen.Kaihoehe / 1000f)) * GetWindow().ContentScaleFactor;
        await Bilder(5);
        Pruefe("Ein Klick, während das Spiel stillsteht, reißt nichts ab", haupt.Welt.FindeWerk(terminal) is { Abriss: false });
        await Zeige((1_110_000, 965_000));
        Pruefe("Werkzeug Abreißen merkt das Terminal vor", haupt.Welt.FindeWerk(terminal) is { Abriss: true });
        await Zeige((1_110_000, 965_000), klick: false);
        await Bild("91-abreissen");
        await Zeige((1_110_000, 965_000));
        Pruefe("Noch ein Klick behält es", haupt.Welt.FindeWerk(terminal) is { Abriss: false });
    }

    /// <summary>
    /// Baut wie jemand, der das Spiel zum ersten Mal sieht. Der Test kennt keine Abstände und keine Maße: Er klickt die Liste „Vom Schiff bis zum Tor“ von oben nach unten ab,
    /// zieht so lange, bis am Zeiger steht, dass es reicht, und probiert es ein Stück weiter, wenn etwas abgelehnt wird. Danach muss ein Schiff gelöscht werden.
    /// </summary>
    private async Task Neuling()
    {
        int versuche = 0, gelungen = 0;
        var nummern = OS.GetCmdlineUserArgs().FirstOrDefault(a => a.StartsWith("--haefen="))?["--haefen=".Length..].Split('-').Select(int.Parse).ToArray() ?? [1, 8];
        int Haefen = nummern[1] - nummern[0] + 1;
        for (int nr = nummern[0]; nr <= nummern[1]; nr++)
        {
            bool kies = nr % 3 == 0;
            string ware = kies ? "Kies" : "Container";
            var wuerfel = new Random(nr * 7919);
            double W(double von, double bis) => von + wuerfel.NextDouble() * (bis - von);
            haupt.Oberflaeche.HilfeOffen = false;
            haupt.Neu(leer: true);
            haupt.Stufe = 1;
            haupt.Kamera.Stelle(haupt.Welt.Karte.Ort(new ValueTuple<int, int>(300_000, 1_060_000), 0), 900, 0, 80);
            haupt.Kamera.Sofort();
            await Bilder(5);
            if (nr == 1) await Bild("60-neuling-liste");
            // Am Ufer ist nur zu sehen, wo das Wasser anfängt
            var karte = haupt.Welt.Karte;
            (int X, int Y) Ufer(double x) { int y = 700_000; while (y < 1_200_000 && karte.NatuerlicheHoehe((int)(x * 1000), y) < 500) y += 2_000; return ((int)(x * 1000), y); }
            double ab = W(200, 420);
            (int X, int Y) a = Ufer(ab), b = a;
            var gesagt = new List<string>();
            var laengs = Achse.Osten;
            (int X, int Y) T(double l, double q) => laengs.Ab(a, (int)(l * 1000), (int)(q * 1000));
            double breit = 0, tief = W(110, 190);
            for (int runde = 0; runde < 40; runde++)
            {
                var weg = Ladungsweg.Alle(haupt.Welt.Hafen!)[kies ? 1 : 0];
                if (weg.Hindernis.Length > 0) { gesagt.Add(weg.Hindernis); break; }
                if (weg.Schritte.FirstOrDefault(s => !s.Da && !s.Freiwillig) is not { } schritt) break;
                versuche++;
                var zeile = haupt.Oberflaeche.FindChildren("*", "Button", true, false).Cast<Button>().Where(k => k.IsVisibleInTree() && k.Text.Contains($"○  {schritt.Name}")).ToArray();
                if (zeile.Length == 0) { gesagt.Add($"{schritt.Name} fehlt in der Liste"); break; }
                haupt.Bau.Nimm(null);
                await Druecke(zeile[^1].Text.Contains("Kaimauer") || zeile.Length == 1 ? zeile[0] : zeile[kies ? ^1 : 0]);
                var z = haupt.Zeichnung;
                bool Ist() => Ladungsweg.Alle(haupt.Welt.Hafen!)[kies ? 1 : 0].Schritte.First(s => s.Name == schritt.Name).Da;
                switch (schritt.Name)
                {
                    case "Kaimauer":
                        await Zeige(a);
                        double will = W(0, 1) < 0.5 ? 1 : 2;
                        for (double l = 40; l < 420; l += 12)
                        {
                            b = Ufer(ab + l);
                            await Zeige(b, klick: false);
                            if (z.Text.Contains($"Platz für {will} Schiff")) break;
                        }
                        if (nr == 1) await Bild("61-neuling-kai");
                        await Zeige(b);
                        await Zeige(b);
                        if (haupt.Welt.Hafen!.Plan.Kais.Length > 0) { var k = haupt.Welt.Hafen.Plan.Kais[0]; (a, laengs, breit) = (k.Von, k.Achse, k.Laenge / 1000.0); }
                        break;
                    case "Terminal":
                        await Zeige(T(0, 0));
                        await Zeige(T(breit, 0));
                        // Beim Ziehen steht dabei, wie viel Tiefe für ein Lager noch fehlt
                        for (; ; tief += 5)
                        {
                            await Zeige(T(breit, tief), klick: false);
                            await Bilder(6);
                            if (kies || tief > 250 || !z.Text.Contains("fehlen noch")) break;
                        }
                        foreach (var (l, q) in new[] { (breit, tief), (0, tief), (0, 0) }) await Zeige(T(l, q));
                        break;
                    case "Mobilkran" or "Greiferkran":
                        for (int i = 0; i < (W(0, 1) < 0.5 ? 1 : 2); i++) await Zeige(T(W(10, breit - 10), 1));
                        break;
                    case "Zugmaschine" or "Reach Stacker":
                        var mehr = haupt.Oberflaeche.FindChildren("*", "Button", true, false).Cast<Button>().Where(k => k.IsVisibleInTree() && k.Text == "+").ElementAtOrDefault(schritt.Name == "Zugmaschine" ? 0 : 1);
                        if (mehr != null) for (int i = 0; i < 2; i++) await Druecke(mehr);
                        if (nr == 1 && schritt.Name == "Zugmaschine") await Bild("62-neuling-kaufen");
                        break;
                    case "Containerlager":
                        await Zeige(T(W(10, breit * 0.5), W(35, tief * 0.6)));
                        await Zeige(T(W(breit * 0.6, breit - 5), W(tief * 0.7, tief - 5)), klick: false);
                        await Bilder(10);
                        if (nr == 1) await Bild("63-neuling-lager");
                        if (z.Text.Contains('!')) GD.Print("         " + haupt.Bau.Gruende());
                        if (z.Text.Contains('!')) { gesagt.Add(string.Join(' ', z.Text.Split('\n').SkipWhile(t => !t.StartsWith('!')))); await Taste(Key.Escape); break; }
                        await Zeige(T(W(breit * 0.6, breit - 5), W(tief * 0.7, tief - 5)));
                        break;
                    case "Tor":
                        var letzte = haupt.Welt.Werke.Last(w => w is { Art: Werkart.Strasse, Fest: false });
                        double wo = W(0.15, 0.6);
                        await Zeige(((int)(letzte.Punkt(0).X * (1 - wo) + letzte.Punkt(1).X * wo), (int)(letzte.Punkt(0).Y * (1 - wo) + letzte.Punkt(1).Y * wo)));
                        break;
                    case "Straße nach draußen":
                        // Von der Landstraße geradewegs in die Fläche, manchmal nur bis zum Rand, manchmal bis fast an den Kai
                        double x = W(8, breit - 8);
                        var ziel = T(x, W(0, 1) switch { < 0.3 => tief, < 0.6 => W(tief * 0.5, tief), _ => W(3, tief * 0.6) });
                        await Zeige((ziel.X + (int)W(-20_000, 20_000), 1_300_000));
                        await Zeige(ziel, klick: false);
                        await Bilder(10);
                        if (nr == 1) await Bild("64-neuling-strasse");
                        if (z.Text.Contains('!') || z.Text.Contains("kein Platz für einen Fahrweg")) { gesagt.Add(string.Join(' ', z.Text.Split('\n').SkipWhile(t => !t.StartsWith('!')))); await Taste(Key.Escape); await Taste(Key.Escape); break; }
                        await Zeige(ziel);
                        break;
                }
                await Bilder(4);
                if (!Ist() && haupt.Bau.Ergebnis is { Grund.Length: > 0 } nein) gesagt.Add($"{schritt.Name}: {nein.Grund}");
            }
            haupt.Bau.Nimm(null);
            var h = haupt.Welt.Hafen!;
            bool fertig = Ladungsweg.Alle(h)[kies ? 1 : 0].Fertig;
            await Bild($"65-neuling-{nr}");
            int stunden = 0;
            while (fertig && stunden < 30 && haupt.Welt.Hafen!.Abgefertigt == 0) { haupt.EineStunde(); await Bilder(1); stunden++; }
            bool gut = haupt.Welt.Hafen!.Abgefertigt > 0;
            if (gut) gelungen++;
            GD.Print($"       Hafen {nr} ({ware}, Kai {breit:0} m, {tief:0} m tief): {(gut ? $"erstes Schiff gelöscht nach {stunden} h" : fertig ? "kein Schiff gelöscht" : "nicht fertig geworden")}{(gesagt.Count > 0 ? ". Unterwegs gelesen: " + string.Join(" | ", gesagt) : "")}");
            if (nr == 1) await Bild("66-neuling-laeuft");
            File.WriteAllLines(Path.Combine(haupt.Ordner, $"hafen-{nr}.txt"), haupt.Welt.Werke.Where(w => !w.Fest).Select(w => $"{w.Art} {string.Join(' ', w.Art == Werkart.Containerlager ? w.Zahlen.Take(7) : w.Zahlen)}"));
            if (!gut)
            {
                h = haupt.Welt.Hafen!;
                foreach (var s in h.Schiffe) GD.Print($"         Schiff {s.Id}: {s.Phase}, {s.Grund}");
                foreach (var k in h.Krane) GD.Print($"         Kran: {k.Phase}, {k.Grund}, fährt {k.Faehrt}, Schiff {k.Schiff}");
                foreach (var f in h.Verkehr.Fahrzeuge.Take(25)) GD.Print($"         Fahrzeug {f.Id} Art {f.Art}: {f.Aufgabe}, {f.Grund}, Tempo {f.Tempo}, Lager {f.Block}");
            }
        }
        Pruefe("Ohne Vorwissen gebaut: In jedem Hafen wird das erste Schiff gelöscht", gelungen == Haefen, $"{gelungen} von {Haefen}, im Schnitt {versuche / (double)Haefen:0.0} Schritte je Hafen");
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
            ("20-kartenrand", 13, new(1000, 0, -300), 90, 30, 30, true, false),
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
