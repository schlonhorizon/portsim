using System;
using System.Collections.Generic;
using System.Linq;

namespace Portsim.Betrieb.Programm;

/// <summary>Spielt ein Szenario ab, prüft nebenbei jeden Takt und merkt sich, was geprüft wurde.</summary>
internal sealed class Ablauf
{
    public string Titel = "";
    public Spiel Spiel = null!;
    public Pruefer Pruefer = null!;
    public Film? Film;
    public readonly List<(bool Ja, string Was)> Proben = [];
    public Func<ILaeufer> Laeufer = () => new Mehrkern(3);
    public Func<IHintergrund> Hintergrund = () => new Sofort();
    /// <summary>Wird in jedem Takt aufgerufen.</summary>
    public Action? JederTakt;
    public Hafen H => Spiel.Hafen;
    public bool Gut => Proben.All(p => p.Ja);

    public void Beginne(Plan p)
    {
        Spiel = new Spiel(p.Fertig(), Dateien.Inhalt(), Laeufer(), Hintergrund());
        Pruefer = new Pruefer(H);
        Film?.Beginne(Spiel);
    }
    public void Sage(string s) => Film?.Sage(H.Takt, s);
    public void Erwarte(bool ja, string was) => Proben.Add((ja, was));
    public Antwort Tue(Befehlsart art, params int[] zahlen) => Spiel.Tue(art, zahlen);
    /// <summary>Der Befehl muss angenommen werden.</summary>
    public int Muss(Befehlsart art, params int[] zahlen)
    {
        var a = Tue(art, zahlen);
        if (!a.Ja) Erwarte(false, $"{art} abgelehnt: {a.Text}");
        return a.Nr;
    }
    public int Baue(Teilart art, string name, int x, int y, int laenge, int tiefe, int wert = 0, int grad = 0)
    {
        var a = Spiel.Tue(Befehlsart.Bauen, name, (int)art, x * 1000, y * 1000, (int)((long)grad * Zahl.Voll / 360), laenge * 1000, tiefe * 1000, wert);
        if (!a.Ja) Erwarte(false, $"{name} lässt sich nicht bauen: {a.Text}");
        return a.Nr;
    }
    public int BauePark(string name, int art, int anzahl, int x, int y)
    {
        var (l, t) = Muster.Parkumriss(art, anzahl);
        var a = Spiel.Tue(Befehlsart.Bauen, name, (int)Teilart.Parkplatz, x * 1000, y * 1000, 0, l, t, art);
        if (!a.Ja) Erwarte(false, $"{name} lässt sich nicht bauen: {a.Text}");
        return a.Nr;
    }
    public void Schritt() { H.Schritt(); Pruefer.Takt(); Film?.Takt(); JederTakt?.Invoke(); }
    public void Lauf(int minuten) { for (int i = 0; i < minuten * 120; i++) Schritt(); }
    public bool Bis(Func<bool> fertig, int minuten, string was)
    {
        for (int i = 0; i < minuten * 120; i++) { if (fertig()) return true; Schritt(); }
        if (fertig()) return true;
        Erwarte(false, $"nach {minuten} min noch nicht: {was}");
        return false;
    }
    public Anlage An(int nr) => H.Anlage(nr)!;
    public Kran Kran(int nr) => H.Kran(nr)!;
    public string Hinweise(int anlage) => string.Join("; ", H.Hinweise().Where(x => x.Anlage == anlage).Select(H.Text));
    public int Soll(int art) => H.Bedarfe().Where(b => b.Art == art).Select(b => b.Soll).FirstOrDefault();
    /// <summary>Kauft, was empfohlen wird.</summary>
    public string Kaufe()
    {
        var was = new List<string>();
        foreach (var b in H.Bedarfe()) if (b.Soll > b.Da) { Muss(Befehlsart.Kaufen, b.Art, b.Soll - b.Da); was.Add($"{b.Soll} {Hafen.Mehrzahl(b.Art)}"); }
        return string.Join(", ", was);
    }
    public void Ende()
    {
        Pruefer.Bilanz();
        Erwarte(Pruefer.Fehler == 0, Pruefer.Fehler == 0 ? "Keine Ladung verschwunden, kein Zusammenstoß, kein Warten ohne Grund" : "Prüfer: " + string.Join(" | ", Pruefer.Meldungen.Take(3)));
        Film?.Ende();
    }
}

/// <summary>Die vier Aufgaben aus ZUSAMMENSPIEL.md, Abschnitt 4, die Härtefälle 1 bis 3 aus VERFAHREN.md, Abschnitt 7, und das Testwerkzeug.</summary>
internal static class Szenarien
{
    public const int Container = 0, Kuehl = 1, Kies = 2, Kohle = 3;

    public static readonly (string Kurz, string Titel, Action<Ablauf> Tu)[] Alle =
    [
        ("aufgabe1", "Aufgabe 1: Kran und Lager bauen", Aufgabe1),
        ("aufgabe2", "Aufgabe 2: Lager ersetzen", Aufgabe2),
        ("aufgabe3", "Aufgabe 3: Kies auf zwei Halden", Aufgabe3),
        ("aufgabe4", "Aufgabe 4: Den Weg über die Linie ändern", Aufgabe4),
        ("haertefall1", "Härtefall 1: Das einzige Lager umrüsten", Haertefall1),
        ("haertefall2", "Härtefall 2: Zwei Krane, eine Halde", Haertefall2),
        ("haertefall3", "Härtefall 3: Radlader quert die Straße", Haertefall3),
        ("werkzeug", "Testwerkzeug", Werkzeug),
    ];

    private static Plan Leer(string name)
    {
        var p = new Plan(name, 460, 280, 380);
        p.Tor("Tor", 380);
        return p;
    }

    /// <summary>Kran und Lager bauen, herausfinden, was fehlt, und es kaufen.</summary>
    private static void Aufgabe1(Ablauf a)
    {
        a.Beginne(Leer("Leeres Terminal"));
        a.Erwarte(a.H.Hinweise().Count == 0, "Leeres Terminal: keine Meldung");
        a.Sage("Leeres Terminal. Als Erstes entsteht ein Reach-Stacker-Lager.");
        int zug = a.BauePark("Plätze Zugmaschinen", Fahrzeugart.Zug, 6, 300, 60), rs = a.BauePark("Plätze Reach Stacker", Fahrzeugart.Stapler, 4, 300, 130);
        int lager = a.Baue(Teilart.StaplerLager, "Lager 1", 130, 120, 120, 88);
        a.Bis(() => a.An(lager).Phase == Anlagenphase.Steht, 60, "Lager 1 steht");
        a.Erwarte(a.Hinweise(lager).StartsWith("Braucht Reach Stacker, 0 von"), $"Lager steht: „{a.Hinweise(lager)}“");
        a.Erwarte(a.H.Hinweise().Count == 1, "Ohne Kran fehlt sonst nichts");
        a.Sage("Das Lager steht und meldet, was fehlt. Jetzt kommt der Kran dazu.");
        int kran = a.Baue(Teilart.Containerkran, "Kran 1", 120, 0, 14, 14, 54_000);
        a.Bis(() => a.An(kran).Phase == Anlagenphase.Steht, 60, "Kran 1 steht");
        a.Erwarte(a.Hinweise(kran) == "Braucht Zugmaschinen, 0 von 4", $"Kran steht: „{a.Hinweise(kran)}“");
        a.Erwarte(a.Hinweise(lager) == "Braucht Reach Stacker, 0 von 3", $"Lager rechnet den Kran mit: „{a.Hinweise(lager)}“");
        a.Muss(Befehlsart.SchiffRufen, Container, 40);
        a.Sage("Das erste Schiff kommt, aber noch fährt niemand.");
        a.Lauf(45);
        string grund = a.H.Text(a.H.Warum(a.Kran(kran)));
        a.Erwarte(grund == "Braucht Zugmaschinen", $"Der Kran sagt, worauf er wartet: „{grund}“");
        string gekauft = a.Kaufe();
        a.Sage($"Gekauft: {gekauft}.");
        a.Erwarte(!a.H.Hinweise().Any(x => x.Was is Meldung.FehltGeraet or Meldung.ZuWenige), $"Nach dem Kauf ({gekauft}) fehlt nichts mehr");
        a.Bis(() => a.H.Schiffe.Count == 0, 300, "erstes Schiff leer");
        a.Muss(Befehlsart.SchiffRufen, Container, 40);
        a.Muss(Befehlsart.SchiffRufen, Container, 40);
        a.Sage("Zwei weitere Schiffe. Ab dem dritten zählt die gemessene Wartezeit.");
        a.Bis(() => a.H.Schiffe.Count == 0, 600, "drei Schiffe leer");
        int anteil = a.H.Warteanteil(a.Kran(kran));
        a.Erwarte(anteil is >= 0 and < 15, $"Gemessen: Der Kran wartet {anteil} % der Zeit auf Fahrzeuge");
        a.Ende();
    }

    /// <summary>Ein Reach-Stacker-Lager durch ein Portalhubwagen-Lager ersetzen. Der Inhalt zieht ins zweite Lager um.</summary>
    private static void Aufgabe2(Ablauf a)
    {
        var p = Leer("Zwei Lager");
        int kran = p.Setze(Teilart.Containerkran, "Kran 1", 120, 0, 0, 14, 14, 54_000);
        int eins = p.Setze(Teilart.StaplerLager, "Lager 1", 110, 90, 0, 100, 60), zwei = p.Setze(Teilart.StaplerLager, "Lager 2", 110, 190, 0, 100, 88);
        p.Park("Plätze Zugmaschinen", Fahrzeugart.Zug, 6, 290, 60);
        p.Park("Plätze Reach Stacker", Fahrzeugart.Stapler, 4, 290, 110);
        p.Park("Plätze Portalhubwagen", Fahrzeugart.Portal, 6, 290, 150);
        a.Beginne(p);
        a.Muss(Befehlsart.Regler, (int)Wert.AbholungContainerJeStunde, 4);
        a.Kaufe();
        Lager Eins() => (Lager)a.An(eins);
        var alt = Eins().Teil;
        var anderes = (Lager)a.An(zwei);
        a.Muss(Befehlsart.Fuellen, eins, Container, 60);
        a.Muss(Befehlsart.Fuellen, zwei, Container, anderes.Kapazitaet);
        var nein = a.Spiel.Hafen.Vorschau(new Befehl(0, Befehlsart.Ersetzen, [eins, (int)Teilart.PortalLager]));
        a.Erwarte(!nein.Ja && nein.Text.StartsWith("Es fehlt Platz für "), $"Kein Platz woanders: „{nein.Text}“");
        a.Sage($"Lager 1 soll ein Portalhubwagen-Lager werden. Das geht noch nicht: „{nein.Text}“.");
        a.Lauf(10);
        a.Muss(Befehlsart.Leeren, zwei);
        a.Muss(Befehlsart.SchiffRufen, Container, 60);
        var ja = a.Spiel.Hafen.Vorschau(new Befehl(0, Befehlsart.Ersetzen, [eins, (int)Teilart.PortalLager]));
        a.Erwarte(ja.Ja, $"Mit Platz in Lager 2 geht es: „{ja.Text}“");
        long gedacht = a.H.RaeumtMinuten(Eins()), ab = a.H.Takt;
        a.Muss(Befehlsart.Ersetzen, eins, (int)Teilart.PortalLager);
        a.Erwarte(a.Hinweise(eins).Contains("Braucht Portalhubwagen, 0 von 3"), $"Schon beim Vormerken: „{a.Hinweise(eins)}“");
        a.Sage($"Lager 2 ist leer, jetzt geht es. Reach Stacker und Zugmaschinen räumen Lager 1. Es meldet schon: „Braucht Portalhubwagen, 0 von 3“.");
        int hoechstens = Eins().Bestand;
        a.JederTakt = () => hoechstens = Math.Max(hoechstens, Eins().Bestand);
        bool zuviel = false;
        a.Bis(() => { zuviel |= Eins().Danach != null && a.H.Hinweise().Any(x => x.Was == Meldung.StehtHerum); return Eins().Portal && Eins().Phase == Anlagenphase.Steht; }, 900, "Lager 1 ist umgerüstet");
        StimmtVorschau(a, gedacht, ab);
        a.JederTakt = null;
        a.Erwarte(hoechstens <= 60, "Während des Räumens kommt nichts Neues hinein");
        a.Erwarte(!zuviel, "Überzählige Reach Stacker werden nicht vor dem Wechsel gemeldet");
        a.Erwarte(Eins().Name == alt.Name && Eins().Teil == alt with { Art = Teilart.PortalLager }, "Name, Nummer und Umriss sind geblieben");
        a.Sage("Umgerüstet. Jetzt werden die Portalhubwagen gekauft.");
        a.Muss(Befehlsart.Linie, kran, eins, (int)Stellung.Bevorzugt);
        a.Kaufe();
        a.Bis(() => a.H.Schiffe.Count == 0, 600, "Schiff leer");
        a.Muss(Befehlsart.SchiffRufen, Container, 30);
        a.Bis(() => a.H.Schiffe.Count == 0, 300, "zweites Schiff leer");
        a.Erwarte(Eins().Bestand > 0, $"Das neue Lager arbeitet: {Eins().Bestand} Container");
        a.Ende();
    }

    /// <summary>Kies erst direkt auf die Halde, dann auf eine zweite weiter hinten. Der Weg wird vorher nach einer einfachen Regel vorhergesagt.</summary>
    private static void Aufgabe3(Ablauf a)
    {
        var p = Leer("Kies");
        int kran = p.Setze(Teilart.Greiferkran, "Kran 1", 120, 0, 0, 14, 14, 54_000), eins = p.Setze(Teilart.Halde, "Halde 1", 125, 60, 0, 60, 41);
        p.Park("Plätze Radlader", Fahrzeugart.Radlader, 3, 300, 60);
        p.Park("Plätze Muldenkipper", Fahrzeugart.Mulde, 6, 300, 110);
        a.Beginne(p);
        a.Kaufe();
        a.Erwarte(a.Soll(Fahrzeugart.Mulde) == 0, "Mit der Halde in Reichweite braucht es keine Muldenkipper");
        a.Erwarte(a.H.InReichweite(a.Kran(kran), (Halde)a.An(eins)), "Halde 1 liegt im Kreis des Krans");
        var tipp = new Vorhersage(a, kran);
        a.JederTakt = tipp.Takt;
        a.Muss(Befehlsart.SchiffRufen, Kies, 2_000_000);
        a.Sage("Kies, 2.000 t. Halde 1 liegt in Reichweite, der Kran schüttet direkt. Wartet ein Kunde, geht es zuerst in seinen Lkw.");
        a.Bis(() => a.H.Schiffe.Count == 0, 900, "erstes Schiff leer");
        int zwei = a.Baue(Teilart.Halde, "Halde 2", 140, 160, 120, 60);
        a.Bis(() => a.An(zwei).Phase == Anlagenphase.Steht, 60, "Halde 2 steht");
        a.Erwarte(a.Soll(Fahrzeugart.Mulde) == 0, "Solange Halde 1 reicht, meldet niemand Muldenkipper");
        a.Muss(Befehlsart.Kaufen, Fahrzeugart.Mulde, 3);
        a.Muss(Befehlsart.Regler, (int)Wert.AbholungTonnenJeStunde, 60);
        a.Muss(Befehlsart.SchiffRufen, Kies, 7_000_000);
        a.Sage("Halde 2 steht weiter hinten. Vorhersage: Sie kommt erst dran, wenn Halde 1 voll ist. Dann fahren Muldenkipper.");
        a.Bis(() => a.H.Schiffe.Count == 0, 2400, "zweites Schiff leer");
        a.JederTakt = null;
        a.Erwarte(tipp.Falsch == 0 && tipp.Richtig > 300, $"Vorhersage nach der einfachen Regel: {tipp.Richtig} von {tipp.Richtig + tipp.Falsch} Hüben richtig ({tipp.Je}){tipp.Erste}");
        a.Erwarte(tipp.Saetze.Contains("Halde 1 ist voll, deshalb Halde 2"), "Der Satz am Kran: „Halde 1 ist voll, deshalb Halde 2“");
        a.Ende();
    }

    /// <summary>Rechnet unabhängig vom Spiel mit, was ein Spieler vorhersagen würde: wartender Lkw des Kunden, dann in Reichweite, dann weiter hinten.</summary>
    private sealed class Vorhersage(Ablauf a, int kran)
    {
        public int Richtig, Falsch;
        public string Erste = "";
        public readonly HashSet<string> Saetze = [];
        private readonly SortedDictionary<string, int> _je = [];
        private Kranphase _vorher;
        public string Je => string.Join(", ", _je.Select(x => $"{x.Value} {x.Key}"));

        public void Takt()
        {
            var k = a.Kran(kran);
            var h = a.H;
            if (k.Zustand == Kranphase.SetztAb && _vorher != Kranphase.SetztAb)
            {
                // Ein Kunde zählt, wenn er unter dem Kran steht und noch einen ganzen Griff fasst
                bool kunde = h.Fahrzeuge.Any(f => f.Art.Nummer == Fahrzeugart.Kipper && f.Ziel == k.Nr && !f.Faehrt && (f.Phase is Phase.AmKran or Phase.InArbeit) && f.Kg + k.Kg <= h.W(Wert.KipperKg));
                int soll = Hafen.Abfahrt;
                if (!kunde)
                    soll = h.Anlagen.OfType<Halde>().Where(x => x.Phase == Anlagenphase.Steht && (x.Ware < 0 || x.Ware == k.Ware) && (x.Kg + x.Unterwegs <= x.Kapazitaet && (k.Wahl.Ziel == x.Nr || x.Kapazitaet - x.Kg - x.Unterwegs > 0)))
                        .OrderBy(x => h.InReichweite(k, x) ? 0 : 1).ThenBy(x => Math.Abs(x.Teil.Y - k.Y)).Select(x => x.Nr).FirstOrDefault(-2);
                string ist = k.Wahl.Ziel == Hafen.Abfahrt ? "in den Lkw des Kunden" : "auf " + a.An(k.Wahl.Ziel).Name;
                _je[ist] = _je.GetValueOrDefault(ist) + 1;
                Saetze.Add(h.Text(k.Wahl.Satz));
                if (soll == k.Wahl.Ziel) Richtig++;
                else { Falsch++; if (Erste == "") Erste = $", zuerst falsch bei Takt {h.Takt}: {soll} statt {k.Wahl.Ziel}, {h.Text(k.Wahl.Satz)}"; }
            }
            _vorher = k.Zustand;
        }
    }

    /// <summary>Den Weg über die Linie ändern: bevorzugt, gesperrt, wieder erlaubt.</summary>
    private static void Aufgabe4(Ablauf a)
    {
        var p = Leer("Linien");
        int kran = p.Setze(Teilart.Greiferkran, "Kran 1", 120, 0, 0, 14, 14, 54_000), eins = p.Setze(Teilart.Halde, "Halde 1", 125, 60, 0, 90, 45), zwei = p.Setze(Teilart.Halde, "Halde 2", 140, 160, 0, 120, 60);
        p.Park("Plätze Radlader", Fahrzeugart.Radlader, 3, 300, 60);
        p.Park("Plätze Muldenkipper", Fahrzeugart.Mulde, 6, 300, 110);
        a.Beginne(p);
        a.Kaufe();
        a.Muss(Befehlsart.Regler, (int)Wert.AbholungTonnenJeStunde, 0);
        a.Muss(Befehlsart.SchiffRufen, Kies, 6_000_000);
        var (h1, h2) = ((Halde)a.An(eins), (Halde)a.An(zwei));
        var k = a.Kran(kran);
        a.Sage("Ohne Eingriff geht der Kies auf Halde 1, sie liegt in Reichweite.");
        a.Lauf(90);
        a.Erwarte(h1.Kg > 0 && h2.Kg == 0, $"Ohne Eingriff nur Halde 1: „{a.H.Text(k.Wahl.Satz)}“");
        a.Muss(Befehlsart.Linie, kran, zwei, (int)Stellung.Bevorzugt);
        a.Erwarte(a.Soll(Fahrzeugart.Mulde) == 2 && a.Hinweise(kran) == "Braucht Muldenkipper, 0 von 2", $"Halde 2 bevorzugt, sofort: „{a.Hinweise(kran)}“");
        a.Sage("Halde 2 ist jetzt bevorzugt. Dafür fehlen Muldenkipper. Bis sie da sind, geht es weiter auf Halde 1.");
        a.Lauf(20);
        a.Erwarte(a.H.Text(k.Wahl.Satz) == "Für Halde 2 fehlen Muldenkipper, deshalb Halde 1", $"Der Satz am Kran: „{a.H.Text(k.Wahl.Satz)}“");
        a.Kaufe();
        a.Lauf(5);
        int vorher = h1.Kg;
        a.Lauf(60);
        a.Erwarte(h1.Kg == vorher && h2.Kg + h2.Unterwegs > 0, $"Mit Muldenkippern geht alles auf Halde 2: „{a.H.Text(k.Wahl.Satz)}“");
        a.Muss(Befehlsart.Linie, kran, zwei, (int)Stellung.Gesperrt);
        a.Sage("Halde 2 ist gesperrt. Der Kran schüttet wieder auf Halde 1.");
        a.Lauf(20);
        vorher = h1.Kg;
        int zweite = h2.Kg + h2.Unterwegs;
        a.Lauf(30);
        a.Erwarte(h1.Kg > vorher && h2.Kg + h2.Unterwegs == zweite, "Gesperrt: Es geht wieder auf Halde 1");
        a.Muss(Befehlsart.Linie, kran, eins, (int)Stellung.Gesperrt);
        a.Muss(Befehlsart.Linie, kran, Hafen.Abfahrt, (int)Stellung.Gesperrt);
        a.Sage("Alles gesperrt. Der Kran wartet und sagt, warum.");
        a.Lauf(10);
        a.Erwarte(a.H.Text(a.H.Warum(k)) == "Alle Wege sind gesperrt", $"Alles gesperrt: „{a.H.Text(a.H.Warum(k))}“");
        a.Muss(Befehlsart.Linie, kran, eins, (int)Stellung.Erlaubt);
        a.Muss(Befehlsart.Linie, kran, zwei, (int)Stellung.Erlaubt);
        a.Muss(Befehlsart.Linie, kran, Hafen.Abfahrt, (int)Stellung.Erlaubt);
        a.Sage("Wieder erlaubt. Der Hafen läuft weiter wie am Anfang.");
        a.Erwarte(a.H.Linien.Count == 0, "Erlaubt ist der Normalfall und wird nicht vermerkt");
        a.Lauf(30);
        a.Erwarte(a.H.Text(a.H.Warum(k)) != "Alle Wege sind gesperrt", "Danach läuft es weiter");
        a.Ende();
    }

    /// <summary>Stimmt die Vorschau? Ein Viertel daneben darf sie liegen.</summary>
    private static void StimmtVorschau(Ablauf a, long gedacht, long ab)
    {
        long wirklich = (a.H.Takt - ab) / 120;
        a.Erwarte(Math.Abs(wirklich - gedacht) * 4 <= wirklich, $"Die Vorschau stimmt ungefähr: {gedacht} min gedacht, {wirklich} min gemessen");
    }

    /// <summary>Das einzige Lager wird umgerüstet. Ohne zweites Lager hilft nur, die Annahme zu stoppen.</summary>
    private static void Haertefall1(Ablauf a)
    {
        var p = Leer("Ein Lager");
        int kran = p.Setze(Teilart.Containerkran, "Kran 1", 120, 0, 0, 14, 14, 54_000), eins = p.Setze(Teilart.StaplerLager, "Lager 1", 130, 120, 0, 100, 60);
        p.Park("Plätze Zugmaschinen", Fahrzeugart.Zug, 6, 300, 60);
        p.Park("Plätze Reach Stacker", Fahrzeugart.Stapler, 4, 300, 100);
        p.Park("Plätze Portalhubwagen", Fahrzeugart.Portal, 6, 300, 140);
        a.Beginne(p);
        a.Kaufe();
        a.Muss(Befehlsart.Fuellen, eins, Container, 50);
        Lager L() => (Lager)a.An(eins);
        var nein = a.H.Vorschau(new Befehl(0, Befehlsart.Ersetzen, [eins, (int)Teilart.PortalLager]));
        a.Erwarte(!nein.Ja && nein.Text == "Es fehlt Platz für 50 Container", $"Ohne zweites Lager: „{nein.Text}“");
        a.Muss(Befehlsart.Annahme, eins, 0);
        var ja = a.H.Vorschau(new Befehl(0, Befehlsart.Ersetzen, [eins, (int)Teilart.PortalLager]));
        a.Erwarte(ja.Ja && ja.Text.StartsWith("Kein Platz für Container, voraussichtlich bis"), $"Annahme gestoppt, die Vorschau warnt: „{ja.Text}“");
        long gedacht = a.H.RaeumtMinuten(L()), ab = a.H.Takt;
        a.Muss(Befehlsart.Ersetzen, eins, (int)Teilart.PortalLager);
        a.Muss(Befehlsart.SchiffRufen, Container, 20);
        a.Sage($"Es gibt nur ein Lager. Die Annahme ist gestoppt, die Kunden holen den Rest ab. Vorschau: „{ja.Text}“.");
        a.Lauf(45);
        string grund = a.H.Text(a.H.Warum(a.Kran(kran)));
        a.Erwarte(grund is "Lager 1 wird geräumt" or "Lager 1 nimmt nichts an", $"Das Schiff wartet, der Kran sagt warum: „{grund}“");
        a.Bis(() => L().Portal && L().Phase == Anlagenphase.Steht, 1500, "umgerüstet");
        StimmtVorschau(a, gedacht, ab);
        a.Erwarte(L().Annahme, "Das neue Lager nimmt wieder an");
        a.Sage("Leer und umgerüstet. Der Kran stellt Container jetzt auf den Boden, Portalhubwagen holen sie.");
        a.Lauf(2);
        a.Kaufe();
        a.Bis(() => a.H.Schiffe.Count == 0, 400, "Schiff leer");
        a.Lauf(240);
        a.Erwarte(a.H.Hinweise().Any(x => x.Was == Meldung.StehtHerum && x.Art == Fahrzeugart.Stapler), "Danach meldet das Spiel überzählige Reach Stacker: „" + string.Join("; ", a.H.Hinweise().Where(x => x.Was == Meldung.StehtHerum).Select(a.H.Text)) + "“");
        a.Ende();
    }

    /// <summary>Zwei Mobilkrane, zwei Schiffe, eine Halde in beiden Kreisen. Dann kommt Kohle.</summary>
    private static void Haertefall2(Ablauf a)
    {
        var p = Leer("Zwei Krane");
        int k1 = p.Setze(Teilart.Greiferkran, "Kran 1", 66, 0, 0, 14, 14, 54_000), k2 = p.Setze(Teilart.Greiferkran, "Kran 2", 119, 0, 0, 14, 14, 54_000);
        // Die Halde liegt quer zwischen den Kranen, so greifen beide Ausleger fast an dieselbe Stelle
        int eins = p.Setze(Teilart.Halde, "Halde 1", 78, 71, 90, 70, 45);
        p.Park("Plätze Radlader", Fahrzeugart.Radlader, 3, 300, 60);
        a.Beginne(p);
        a.Kaufe();
        a.Muss(Befehlsart.Regler, (int)Wert.AbholungTonnenJeStunde, 100);
        var h = (Halde)a.An(eins);
        a.Erwarte(a.H.InReichweite(a.Kran(k1), h) && a.H.InReichweite(a.Kran(k2), h), "Die Halde liegt in beiden Kreisen");
        int gross = h.Kapazitaet * 7 / 10;
        a.Muss(Befehlsart.SchiffRufen, Kies, gross, k1);
        a.Lauf(1);
        a.Muss(Befehlsart.SchiffRufen, Kies, gross, k2);
        a.Lauf(1);
        var zweites = a.Kran(k2).Schiff!;
        a.Erwarte(zweites.Phase == Schiffsphase.LegtAn && zweites.OhnePlatz == gross - (h.Kapazitaet - gross), $"Das zweite Schiff sagt schon beim Anlegen: Es fehlen {zweites.OhnePlatz / 1000} t Platz");
        a.Sage($"Zwei Schiffe, eine Halde. Das erste hält seinen Platz frei, dem zweiten fehlen {zweites.OhnePlatz / 1000} t. Das sagt es schon beim Anlegen.");
        string hinweis = string.Join("; ", a.H.Hinweise().Where(x => x.Was == Meldung.KeinPlatzFuerSchiff).Select(a.H.Text));
        a.Erwarte(hinweis == $"Kein Platz für {zweites.OhnePlatz / 1000} t", $"Der Hinweis dazu: „{hinweis}“");
        bool ausleger = false, zuNah = false;
        a.JederTakt = () =>
        {
            foreach (int n in (int[])[k1, k2]) ausleger |= a.H.Warum(a.Kran(n)).Art == Grundart.AuslegerImWeg;
            var (x, y) = (a.Kran(k1), a.Kran(k2));
            zuNah |= x.Zustand == Kranphase.SetztAb && y.Zustand == Kranphase.SetztAb && Zahl.Wurzel((long)(x.ZielX - y.ZielX) * (x.ZielX - y.ZielX) + (long)(x.ZielY - y.ZielY) * (x.ZielY - y.ZielY)) < 8000;
        };
        bool leer = a.Bis(() => a.Kran(k1).Schiff == null, 1500, "erstes Schiff leer");
        a.Erwarte(leer && a.H.Text(a.H.Warum(a.Kran(k1))) == "Kein Schiff da", "Das erste Schiff bekommt seinen Platz und wird ganz leer");
        a.Erwarte(ausleger && !zuNah, "Kommen sich die Ausleger zu nahe, wartet einer und sagt es");
        a.JederTakt = null;
        a.Muss(Befehlsart.SchiffRufen, Kohle, 500_000, k1);
        a.Lauf(40);
        string satz = a.H.Text(a.H.Wege(a.Kran(k1), Kohle).First(w => w.Ziel == eins).Hindernis);
        a.Erwarte(satz == "Halde 1 ist Kies", $"Kohle darf nicht auf Kies: „{satz}“");
        a.Sage("Kohle kommt. Die Linie zur Halde bleibt gesperrt: „Halde 1 ist Kies“. Kunden nehmen sie direkt mit.");
        int unten = h.Ware;
        a.Lauf(120);
        a.Erwarte(h.Ware == unten, "Die Sorten bleiben getrennt");
        a.Ende();
    }

    /// <summary>Zwischen Schüttung und Ladeplatz liegt die Terminalstraße.</summary>
    private static void Haertefall3(Ablauf a)
    {
        var p = Leer("Querung");
        int kran = p.Setze(Teilart.Greiferkran, "Kran 1", 120, 0, 0, 14, 14, 54_000), eins = p.Setze(Teilart.Halde, "Halde 1", 125, 64, 0, 90, 50);
        // Halde: Schüttung bis 29 m vor der Landseite, dort liegt die Straße quer über dem Ladeplatz
        int strasse = p.Setze(Teilart.Strasse, "Straße 3", 200, 72, 0, 330, 7);
        p.Park("Plätze Radlader", Fahrzeugart.Radlader, 3, 330, 110);
        a.Beginne(p);
        a.Kaufe();
        string hinweis = a.Hinweise(eins);
        a.Erwarte(hinweis.Contains("quert Straße 3, etwa 44-mal je Stunde"), $"Beim Setzen steht dort: „{hinweis}“");
        a.Sage($"Die Terminalstraße läuft über den Ladeplatz. Hinweis: „{hinweis}“.");
        a.Muss(Befehlsart.SchiffRufen, Kies, 3_000_000);
        a.Muss(Befehlsart.Linie, kran, Hafen.Abfahrt, (int)Stellung.Gesperrt);
        int y = a.An(strasse).Teil.Y, querungen = 0;
        long kunden = 0, gewartet = 0, ab = 0;
        var seite = new Dictionary<int, bool>();
        a.Lauf(60);
        ab = a.H.Takt;
        long schaufeln = a.H.Zaehler.Schaufeln, hinaus = a.H.Abgefahren[Kies];
        a.JederTakt = () =>
        {
            foreach (var f in a.H.Fahrzeuge)
            {
                if (f.Art.Nummer == Fahrzeugart.Radlader && Math.Abs(f.Lage.X - 125_000) < 50_000 && Math.Abs(f.Lage.Y - 64_000) < 30_000)
                {
                    // Gezählt wird, wer ganz drüben ist. Beim Rangieren auf der Straße kippt sonst jede Bewegung hin und her.
                    if (Math.Abs(f.Lage.Y - y) < 3500) continue;
                    bool oben = f.Lage.Y > y;
                    if (seite.TryGetValue(f.Nummer, out bool vorher) && vorher != oben) querungen++;
                    seite[f.Nummer] = oben;
                }
                if (f.Art.Kunde && f.Faehrt) { kunden++; if (f.Tempo == 0) gewartet++; }
            }
        };
        a.Lauf(300);
        a.JederTakt = null;
        double jeStunde = querungen * 7200.0 / (a.H.Takt - ab);
        double wege = (a.H.Zaehler.Schaufeln - schaufeln) * 2 * 7200.0 / (a.H.Takt - ab);
        a.Erwarte(wege is > 38 and < 54, $"Gemessen: {wege:0} Wege über die Straße je Stunde. Weil er darauf wendet, ist er {jeStunde:0}-mal darüber, bei {(a.H.Abgefahren[Kies] - hinaus) * 7.2 / (a.H.Takt - ab):0} t");
        a.Erwarte(gewartet * 100 < 20 * Math.Max(1, kunden), $"Kunden-Lkw stehen unterwegs {gewartet * 100.0 / Math.Max(1, kunden):0} % der Zeit, es staut sich nicht");
        // Der Radlader verlässt das Terminal nie: Eine öffentliche Straße ist für ihn eine Wand
        a.Erwarte(Oeffentlich(), "Über eine öffentliche Straße fährt kein Radlader");
        a.Ende();

        static bool Oeffentlich()
        {
            var q = Leer("Öffentliche Straße");
            q.Setze(Teilart.Halde, "Halde 1", 125, 64, 0, 90, 50);
            q.Setze(Teilart.Strasse, "Straße 1", 230, 140, 0, 460, 7, 1);
            q.Park("Plätze Radlader", Fahrzeugart.Radlader, 2, 330, 200);
            var s = new Spiel(q.Fertig(), Dateien.Inhalt(), new Mehrkern(3), new Sofort());
            var halde = s.Hafen.Anlagen.OfType<Halde>().First();
            var heim = s.Hafen.Anlagen.First(x => x.Teil.Art == Teilart.Parkplatz).Plaetze[0];
            var tor = s.Hafen.Anlagen.First(x => x.Teil.Art == Teilart.Zufahrt).Plaetze.First(x => x.Art == Platzart.Einfahrt);
            return halde.Plaetze.Where(x => x.Art == Platzart.Schaufel).All(x => s.Hafen.Netz.Hole(heim.Nummer, x.Nummer, 0) == null)
                && halde.Plaetze.Where(x => x.Art == Platzart.Laden).Any(x => s.Hafen.Netz.Hole(tor.Nummer, x.Nummer, 0) != null);
        }
    }

    /// <summary>Alles, was das Testwerkzeug braucht, läuft über dieselben Befehle: Situation herstellen, Zeit, Regler, Fehler merken, Szenen.</summary>
    private static void Werkzeug(Ablauf a)
    {
        var p = Leer("Testwerkzeug");
        p.Setze(Teilart.Containerkran, "Kran 1", 120, 0, 0, 14, 14, 54_000);
        int eins = p.Setze(Teilart.StaplerLager, "Lager 1", 130, 120, 0, 120, 88);
        p.Park("Plätze Zugmaschinen", Fahrzeugart.Zug, 8, 300, 60);
        p.Park("Plätze Reach Stacker", Fahrzeugart.Stapler, 4, 300, 130);
        a.Beginne(p);
        a.Sage("Testwerkzeug: Fahrzeuge geben, Lager füllen, Schiff und Lkw rufen, Uhr stellen, Regler ändern.");
        a.Erwarte(a.Tue(Befehlsart.Kaufen, Fahrzeugart.Zug, 5).Ja && a.Tue(Befehlsart.Kaufen, Fahrzeugart.Stapler, 3).Ja && a.H.Fahrzeuge.Count == 8, "Fahrzeuge geben");
        a.Lauf(1);
        a.Erwarte(a.Tue(Befehlsart.Verkaufen, Fahrzeugart.Zug, 1).Ja, "Fahrzeuge wegnehmen");
        a.Lauf(1);
        a.Erwarte(a.H.Anzahl(Fahrzeugart.Zug) == 4 && a.H.Fahrzeuge.Count == 7, "Danach sind es vier Zugmaschinen");
        var l = (Lager)a.An(eins);
        a.Muss(Befehlsart.Fuellen, eins, Container, 80);
        a.Erwarte(l.Bestand == 80, "Lager füllen: 80 Container");
        a.Muss(Befehlsart.Tageszeit, 6 * 60 + 30);
        a.Erwarte(a.H.Tagesminute == 390, "Tageszeit setzen: 6:30 Uhr");
        a.Muss(Befehlsart.LkwRufen, Container, 6);
        a.Muss(Befehlsart.SchiffRufen, Container, 25);
        long vorher = a.H.Takt;
        a.Schritt();
        a.Erwarte(a.H.Takt == vorher + 1, "Einen Schritt weiter");
        a.Lauf(60);
        a.Erwarte(a.H.Abgefahren[Container] > 0, $"Gerufene Lkw holen ab: {a.H.Abgefahren[Container]} Container in einer Stunde");
        a.Muss(Befehlsart.Regler, (int)Wert.ContainerkranSekunden, 120);
        a.Erwarte(!a.Tue(Befehlsart.Regler, (int)Wert.ContainerkranSekunden, 0).Ja, "Der Regler nimmt keine sinnlosen Werte an");
        a.Lauf(30);
        // Fehler merken: Spielstand, Satz, letzte Befehle und Bild. Dann laden und vergleichen.
        string ordner = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "portsim-gemerkt-" + Environment.ProcessId + "-" + a.GetHashCode());
        Merker.Merke(a.Spiel, ordner, "Probe aus dem Szenario");
        var (geladen, gleich, stand) = Dateien.Lade(System.IO.Path.Combine(ordner, "stand.json"));
        a.Erwarte(gleich && stand.Satz == "Probe aus dem Szenario", "Fehler merken und genau diese Situation wieder laden");
        for (int i = 0; i < 3600; i++) geladen.Hafen.Schritt();
        a.Lauf(30);
        a.Erwarte(geladen.Hafen.Summe() == a.H.Summe(), "Der geladene Stand läuft genauso weiter");
        a.Erwarte(System.IO.File.ReadAllText(System.IO.Path.Combine(ordner, "bild.svg")).Contains("</svg>") && System.IO.File.Exists(System.IO.Path.Combine(ordner, "befehle.txt")), "Bild und letzte Befehle liegen dabei");
        foreach (string f in System.IO.Directory.GetFiles(ordner)) System.IO.File.Delete(f);
        System.IO.Directory.Delete(ordner);
        a.Muss(Befehlsart.Leeren, eins);
        a.Erwarte(l.Bestand <= 12, $"Lager leeren: {l.Bestand} bleiben, weil sie gerade jemand holt");
        a.Bis(() => a.H.Schiffe.Count == 0, 300, "Schiff leer");
        a.Ende();
    }
}
