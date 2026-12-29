using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Portsim.Simulation;

namespace Portsim.Bild;

/// <summary>Ein Knopf in der Bauleiste.</summary>
/// <param name="Zusatz">Unterscheidet Werkzeuge, die dasselbe bauen: Kran mit Greifer, Laterne statt Mast.</param>
/// <param name="Hinweis">Was als Nächstes zu tun ist, ein Satz je Klick.</param>
public sealed record Werkzeug(string Name, Werkart Art, int Zusatz, string Erklaerung, params string[] Hinweis);

/// <summary>
/// Bauen mit der Maus: fängt den Zeiger ein, fragt die Simulation, ob es passt, zeigt das Ergebnis und gibt am Ende einen Befehl.
/// Ob etwas erlaubt ist, entscheidet allein die Simulation.
/// </summary>
public partial class Bauwerkzeug(Haupt haupt, Bauzeichnung zeichnung) : Node
{
    public static readonly Werkzeug[] Alle =
    [
        new("Straße", Werkart.Strasse, 0, "Kreuzungen entstehen von selbst. Am Kartenrand schließt sie an das übrige Straßennetz an.", "Klicke, wo die Straße anfängt.", "Klicke, wo sie endet. Danach geht es dort weiter."),
        new("Kaimauer", Werkart.Kaimauer, 0, "Hier legen Schiffe an. Dahinter wird das Ufer aufgefüllt.", "Klicke am Ufer, wo die Mauer anfängt.", "Klicke die nächste Ecke oder das Ende. Ein Schiff braucht 100 m gerade Kante.", "Klicke weitere Ecken. Ein zweiter Klick auf die letzte Stelle baut die Mauer."),
        new("Terminal", Werkart.Terminal, 0, "Eine Fläche mit beliebig vielen Ecken. Krane, Lager und Geräte stehen darin.", "Klicke die erste Ecke.", "Klicke die nächste Ecke.", "Klicke weitere Ecken. Ein Klick auf die erste Ecke schließt die Fläche."),
        new("Containerlager", Werkart.Containerlager, 0, "Entsteht neben einer geraden Straße. Haltebuchten, Gassen und Quergänge kommen von selbst.", "Klicke an einer geraden Straße, wo das Lager anfängt.", "Zieh eine Fläche neben der Straße auf und klicke. Je tiefer sie ist, desto mehr Reihen passen hinein."),
        new("Halde", Werkart.Halde, 0, "Für Kies. Sie liegt neben einer geraden Straße und muss in Reichweite eines Krans mit Greifer sein.", "Klicke an einer geraden Straße, wo die Halde anfängt.", "Zieh an der Straße entlang und klicke. Die Maus bestimmt auch die Straßenseite."),
        new("Abstellplatz", Werkart.Abstellplatz, 0, "Hier warten Zugmaschinen. Jede braucht einen Platz.", "Klicke an einer geraden Straße, wo der Abstellplatz anfängt.", "Zieh an der Straße entlang und klicke. Je Zugmaschine kommen 18 m dazu."),
        new("Mobilkran", Werkart.Kran, 0, "Löscht Containerschiffe, auch mehrere zusammen an einem. Er braucht eine gerade Straße am Kai entlang, etwa 32 m hinter der Kante.", "Klicke auf eine Kaimauer."),
        new("Greiferkran", Werkart.Kran, 1, "Löscht Kies und schüttet ihn auf eine Halde in Reichweite.", "Klicke auf eine Kaimauer."),
        new("Zugmaschine", Werkart.Zugmaschine, 0, "Bringt Container vom Kran ins Lager. Sie gehört zu dem Terminal, in das du klickst.", "Klicke in ein Terminal."),
        new("Reach Stacker", Werkart.Stapler, 0, "Stapelt Container und belädt Lkw. Er fährt auch in andere Gassen, wenn ein Quergang hinführt.", "Klicke vor ein Containerlager."),
        new("Tor", Werkart.Tor, 0, "Hier werden Lkw abgefertigt. Es steht über einer geraden Straße.", "Klicke auf eine gerade Straße."),
        new("Lichtmast", Werkart.Licht, 0, "Beleuchtet eine große Fläche.", "Klicke, wo der Mast stehen soll."),
        new("Laterne", Werkart.Licht, 1, "Beleuchtet eine Straße. Der Arm zeigt zur nächsten.", "Klicke neben eine Straße."),
        new("Gebäude", Werkart.Gebaeude, 0, "Das Betriebsgebäude. Es dient nur der Gestaltung.", "Klicke, wo es stehen soll."),
        new("Abreißen", 0, 0, "Leeres verschwindet sofort, alles andere wird erst geleert. Eine ganze Straße: anklicken und Entf.", "Klicke an, was weg soll. Bei Straßen ist es das Stück zwischen zwei Kreuzungen."),
    ];

    private const int Kreuzung = Netz.Kreuzungsradius, Kranstrasse = 32_000, Haldenstrasse = 88_000, Lagerstrassen = 62_000;

    private readonly List<(int X, int Y)> _punkte = new();
    private (int X, int Y) _zeiger;
    private (string Text, bool Da) _fang;
    private Achse? _bezug;                       // gegen diese Richtung wird der Winkel angezeigt
    private ((int X, int Y) A, (int X, int Y) B)? _strasse; // gerades Straßenstück, an dem gerade gezogen wird
    private readonly List<((int X, int Y) Von, (int X, int Y) Bis)> _hilfen = new(); // woran der Zeiger gerade ausgerichtet ist
    private Vector2 _maus, _rechtsAb;
    private bool _mausDa;
    private const ulong Hakt = 400;              // ms
    private int[]? _gefragt, _wirkt;
    private Task<Vorschau>? _rechnet;
    private Welt? _fragte;
    private Vorschau? _vorschau;
    private Hafenplan? _stand;

    public Bauwerkzeug() : this(null!, null!) { }

    public Werkzeug? Gewaehlt { get; private set; }
    public bool Einrasten { get; set; } = true;
    /// <summary>Containerreihen des Lagers, das gerade aufgezogen wird.</summary>
    public int Reihen { get; private set; } = Simulation.Block.Reihen;
    public bool WinkelFest { get; set; } = true;
    public bool Einbahn { get; set; }
    public bool Kurve { get; set; }
    public int Lagen { get; set; } = 3;
    /// <summary>Tiefe einer Halde in Metern.</summary>
    public int Tiefe { get; set; } = 34;

    public string Hinweis => Gewaehlt == null ? "" : Kurve && Gewaehlt.Art == Werkart.Strasse && _punkte.Count > 0
        ? _punkte.Count == 1 ? "Klicke, wohin der Bogen zieht." : "Klicke, wo die Kurve endet. Danach geht es dort weiter." : Gewaehlt.Hinweis[Math.Min(_punkte.Count, Gewaehlt.Hinweis.Length - 1)];
    /// <summary>Was die Simulation zum Vorhaben unter dem Zeiger sagt. Null heißt: Es steht noch nicht fest.</summary>
    public Vorschau? Ergebnis => _vorschau;

    public void Nimm(Werkzeug? w)
    {
        Gewaehlt = Gewaehlt == w ? null : w;
        Vergiss();
        if (Gewaehlt != null) haupt.Waehle(default);
    }

    private void Vergiss()
    {
        _punkte.Clear();
        _strasse = null;
        (_gefragt, _wirkt, _vorschau) = (null, null, null);
    }

    /// <summary>Einen Schritt zurück: letzten Punkt vergessen, sonst das Werkzeug weglegen.</summary>
    public void Zurueck()
    {
        if (_punkte.Count == 0) { Nimm(null); return; }
        _punkte.RemoveAt(_punkte.Count - 1);
        if (_punkte.Count == 0) _strasse = null;
        (_gefragt, _vorschau) = (null, null);
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventMouse m) (_maus, _mausDa) = (m.Position, true);
        if (Gewaehlt == null || haupt.Oberflaeche.MenueOffen || e is not InputEventMouseButton k) return;
        if (k.ButtonIndex == MouseButton.Right)
        {
            // Rechts ziehen dreht die Kamera, rechts klicken geht einen Schritt zurück
            if (k.Pressed) _rechtsAb = k.Position; else if (k.Position.DistanceTo(_rechtsAb) < 6) Zurueck();
            return;
        }
        if (k is not { ButtonIndex: MouseButton.Left, Pressed: true }) return;
        GetViewport().SetInputAsHandled();
        if (Time.GetTicksMsec() - haupt.BildAb > Hakt) return; // Das Spiel stand gerade still. Was in der Zeit geklickt wurde, galt einem alten Bild
        Ziele();
        Klicke();
    }

    // -------------------------------------------------------------- Zeiger

    /// <summary>So weit reicht das Einrasten, auf dem Bildschirm immer ungefähr gleich weit.</summary>
    private int Reichweite => (int)(Mathf.Clamp(haupt.Kamera.Abstand * 0.022f, 1, 14) * 1000);

    private static long Weit((int X, int Y) a, (int X, int Y) b) => Linie.Abstand(a.X, a.Y, b.X, b.Y);
    private static int Runde(long v, int auf) => (int)(Math.Floor((v + auf / 2.0) / auf) * auf);

    /// <summary>Gerade Straßenstücke, mit den Enden.</summary>
    private IEnumerable<((int X, int Y) A, (int X, int Y) B)> Geraden()
    {
        var netz = haupt.Welt.Hafen!.Plan.Netz;
        foreach (var s in netz.Strassen) if (s.Mitte == null) yield return ((netz.Knoten[s.Von].X, netz.Knoten[s.Von].Y), (netz.Knoten[s.Nach].X, netz.Knoten[s.Nach].Y));
    }

    /// <summary>Rechnet aus, wo der Zeiger nach allen Hilfen wirklich steht.</summary>
    private void Ziele()
    {
        if (Gewaehlt == null || !_mausDa) return;
        var art = Gewaehlt.Art;
        if (haupt.Bodenstelle(_maus, art is Werkart.Kaimauer or Werkart.Kran) is not { } m) return;
        var plan = haupt.Welt.Hafen!.Plan;
        (_fang, _zeiger, _bezug) = (default, m, null);
        _hilfen.Clear();
        bool frei = Input.IsKeyPressed(Key.Ctrl) || !Einrasten;
        switch (art)
        {
            case Werkart.Kran: AnKai(plan, m); return;
            case Werkart.Tor: AnStrasse(m, 25_000); return;
            case Werkart.Containerlager or Werkart.Halde or Werkart.Abstellplatz: Entlang(m, art); return;
            case Werkart.Stapler when !frei: VorLager(plan, m); return;
            case Werkart.Strasse or Werkart.Kaimauer or Werkart.Terminal: Frei(plan, m, art, frei); return;
            case Werkart.Licht when !frei && Gewaehlt.Zusatz == 1 && NebenStrasse(m): return;
            case Werkart.Licht or Werkart.Gebaeude when !frei: Reihe(m, art); return;
        }
    }

    private void AnKai(Hafenplan plan, (int X, int Y) m)
    {
        long nah = 60_000;
        foreach (var k in plan.Kais)
        {
            var (x, y) = k.Achse.Hier((long)m.X - k.Von.X, (long)m.Y - k.Von.Y);
            x = Math.Clamp(Runde(x, 1_000), Hafenplan.KranVomEnde, Math.Max(Hafenplan.KranVomEnde, k.Laenge - Hafenplan.KranVomEnde));
            var p = k.Achse.Ab(k.Von, x, 0);
            if (Weit(p, m) >= nah) continue;
            (nah, _zeiger, _fang) = (Weit(p, m), p, ($"{x / 1000} m vom Anfang der Mauer", true));
        }
    }

    private ((int X, int Y) A, (int X, int Y) B)? Naechste((int X, int Y) m, long nah)
    {
        ((int X, int Y), (int X, int Y))? beste = null;
        foreach (var (a, b) in Geraden())
        {
            if (Weit(a, b) < 3 * Kreuzung) continue;
            long weit = new Linie([a, b]).Fuss(m.X, m.Y).Abstand;
            if (weit < nah) (nah, beste) = (weit, (a, b));
        }
        return beste;
    }

    private void AnStrasse((int X, int Y) m, int reichweite)
    {
        if (Naechste(m, reichweite) is not { } s) return;
        var l = new Linie([s.A, s.B]);
        int stelle = Math.Clamp(Runde(l.Fuss(m.X, m.Y).Stelle, 1_000), Kreuzung, l.Laenge - Kreuzung);
        (_zeiger, _fang) = (l.Ort(stelle), ("", true));
        if (Input.IsKeyPressed(Key.Ctrl) || !Einrasten || Gewaehlt!.Art is not (Werkart.Containerlager or Werkart.Halde or Werkart.Abstellplatz)) return;
        // Auf gleicher Höhe mit den Enden der Lager gegenüber und daneben
        var laengs = Achse.Von(s.A, s.B);
        int nah = 2 * Reichweite;
        foreach (var b in haupt.Welt.Hafen!.Plan.Bloecke)
            foreach (int x in new[] { b.VonX, b.BisX })
            {
                var p = b.Achse.Welt(x, b.FahrspurY);
                int hier = laengs.Hier((long)p.X - s.A.X, (long)p.Y - s.A.Y).X;
                if (!b.Achse.Parallel(laengs) || Math.Abs(hier - stelle) >= nah || hier < Kreuzung || hier > l.Laenge - Kreuzung || Weit(p, m) > 400_000) continue;
                nah = Math.Abs(hier - stelle);
                (_zeiger, _fang) = (laengs.Ab(s.A, hier, 0), ($"Auf gleicher Höhe wie {b.Name}", true));
                _hilfen.Clear();
                _hilfen.Add((p, _zeiger));
            }
    }

    /// <summary>Lager und Abstellplätze werden an einer Straße entlang aufgezogen, in ganzen Buchten.</summary>
    private void Entlang((int X, int Y) m, Werkart art)
    {
        if (_punkte.Count == 0) { AnStrasse(m, 40_000); return; }
        if (_strasse is not { } s) return;
        var r = Achse.Von(s.A, s.B);
        int lang = (int)Weit(s.A, s.B), von = r.Hier((long)_punkte[0].X - s.A.X, (long)_punkte[0].Y - s.A.Y).X, bis = r.Hier((long)m.X - s.A.X, (long)m.Y - s.A.Y).X;
        var (schritt, fest, kleinste) = art switch
        {
            Werkart.Containerlager => (Simulation.Block.Buchtbreite, 0, Hafenplan.KleinstesLager * Simulation.Block.Buchtbreite),
            Werkart.Halde => (Haldenplatz.Raster, 0, 40_000),
            _ => (Hafenplan.Abstelllaenge, 36_000, 36_000 + Hafenplan.Abstelllaenge),
        };
        int hin = bis >= von ? 1 : -1, platz = hin > 0 ? lang - Kreuzung - von : von - Kreuzung;
        int weit = Math.Max(kleinste, (Math.Min(platz, Math.Abs(bis - von)) - fest) / schritt * schritt + fest);
        if (art == Werkart.Containerlager)
        {
            // So viele Reihen, wie bis zur Maus Platz haben
            int tief = Math.Abs(r.Hier((long)m.X - s.A.X, (long)m.Y - s.A.Y).Y) - Netz.Seitenabstand;
            Reihen = Simulation.Block.Reihen;
            while (Reihen + 2 <= Simulation.Block.MeisteReihen && Hafenplan.Lagertiefe(Reihen + 2) <= tief + 3_000) Reihen += 2;
        }
        _zeiger = r.Ab(s.A, von + hin * weit, 0);
        _fang = (art switch
        {
            Werkart.Containerlager => $"{Reihen} Reihen, {Hafenplan.Buchten(weit, Reihen) * Reihen * Lagen} Container",
            Werkart.Abstellplatz => (weit - fest) / schritt is var n && n == 1 ? "1 Platz" : $"{(weit - fest) / schritt} Plätze",
            _ => "",
        }, true);
    }

    private void VorLager(Hafenplan plan, (int X, int Y) m)
    {
        long nah = 40_000;
        foreach (var b in plan.Bloecke)
        {
            int x = Math.Clamp(b.Achse.Hier(m).X, b.VonX + 8_000, b.BisX - 8_000);
            var p = b.Achse.Welt(x, b.GasseY);
            if (Weit(p, m) < nah) (nah, _zeiger, _fang) = (Weit(p, m), p, (b.Name, true));
        }
    }

    private bool NebenStrasse((int X, int Y) m)
    {
        if (Naechste(m, 14_000) is not { } s) return false;
        var r = Achse.Von(s.A, s.B);
        var (x, y) = r.Hier((long)m.X - s.A.X, (long)m.Y - s.A.Y);
        Reihe(r.Ab(s.A, Runde(x, 1_000), y >= 0 ? 6_200 : -6_200), Werkart.Licht);
        return true;
    }

    /// <summary>Stehen schon zwei gleiche, rastet der nächste in derselben Richtung und im selben Abstand ein.</summary>
    private void Reihe((int X, int Y) m, Werkart art)
    {
        _zeiger = m;
        if (haupt.Raster) _zeiger = (Runde(m.X, 5_000), Runde(m.Y, 5_000));
        var da = haupt.Welt.Werke.Where(w => w.Art == art && (art != Werkart.Licht || w.Laterne == (Gewaehlt!.Zusatz == 1))).TakeLast(2).ToArray();
        if (da.Length < 2) return;
        var (a, b) = (da[0].Punkt(0), da[1].Punkt(0));
        (int X, int Y) p = (2 * b.X - a.X, 2 * b.Y - a.Y);
        if (Weit(p, m) < 2 * Reichweite) (_zeiger, _fang) = (p, ($"Gleicher Abstand, {Auskunft.Meter(Weit(a, b))}", true));
    }

    // Freie Punkte für Straßen, Kaimauern und Flächen ----------------------

    private void Frei(Hafenplan plan, (int X, int Y) m, Werkart art, bool frei)
    {
        long nah = Reichweite;
        bool fest = false;
        void Punkt((int X, int Y) p, string text, long bonus = 0)
        {
            long weit = Weit(p, m) - bonus;
            if (weit >= nah || _punkte.Count > 0 && Weit(p, _punkte[^1]) < 1_000) return;
            (nah, _zeiger, _fang, fest) = (weit, p, (text, true), true);
        }
        if (art == Werkart.Terminal && _punkte.Count >= 3) Punkt(_punkte[0], "Fläche schließen", Reichweite / 2);
        if (art == Werkart.Kaimauer && _punkte.Count >= 2 && Weit(_punkte[^1], m) < Math.Max(Reichweite, 4_000))
        {
            (_zeiger, _fang, _bezug) = (_punkte[^1], ("Klick baut die Mauer", true), Bezug(plan));
            return;
        }
        _bezug = Bezug(plan);
        if (frei && !fest) { if (_punkte.Count == 0 || !WinkelFest || Input.IsKeyPressed(Key.Ctrl)) return; }
        if (!frei)
        {
            foreach (var k in plan.Kais) { Punkt(k.Von, k.Name); Punkt(k.Bis, k.Name); }
            if (art == Werkart.Strasse) foreach (var k in plan.Netz.Knoten) Punkt((k.X, k.Y), "Kreuzung", Reichweite / 4);
            else foreach (var t in plan.Terminals) foreach (var p in t.Rand) Punkt(p, t.Name);
        }
        if (fest) return;

        // Der Zeiger wandert auf einen geraden Winkel und von dort auf Linien, die ihn kreuzen
        (Achse Richtung, (int X, int Y) Ab)? strahl = null;
        if (WinkelFest && _punkte.Count > 0 && Weit(m, _punkte[^1]) > 3_000)
        {
            var ab = _punkte[^1];
            var hin = Achse.Von(ab, m);
            foreach (var basis in _bezug is { } bz ? new[] { bz, Achse.Osten } : [Achse.Osten])
            {
                if (strahl != null) break;
                double w = Mathf.RadToDeg(hin.Winkel() - basis.Winkel()), glatt = Math.Round(w / 15) * 15;
                if (Math.Abs(w - glatt) > 3.5) continue;
                double z = basis.Winkel() + glatt * Math.PI / 180;
                int viertel = (int)Math.Round(glatt / 90);
                // Rechte Winkel kommen ohne Rundung aus
                var r = Math.Abs(glatt - viertel * 90) > 1 ? new Achse((int)Math.Round(Math.Cos(z) * 1e6), (int)Math.Round(Math.Sin(z) * 1e6)) : ((viertel % 4 + 4) % 4) switch { 0 => basis, 1 => basis.Links, 2 => basis.Umgekehrt, _ => basis.Links.Umgekehrt };
                strahl = (r, ab);
            }
        }
        if (strahl is { } st)
        {
            int weit = st.Richtung.Hier((long)m.X - st.Ab.X, (long)m.Y - st.Ab.Y).X;
            _zeiger = st.Richtung.Ab(st.Ab, Math.Max(1_000, Runde(weit, haupt.Raster ? 5_000 : 1_000)), 0);
        }
        else if (haupt.Raster) _zeiger = (Runde(m.X, 5_000), Runde(m.Y, 5_000));
        if (frei) return;

        nah = Reichweite;
        foreach (var (a, b, text, hilfe) in Linien(plan, art))
        {
            var l = new Linie([a, b]);
            var (stelle, weit) = l.Fuss(m.X, m.Y);
            if (weit >= nah || hilfe && weit >= Reichweite / 3) continue; // Vorschläge ziehen schwächer als das, was wirklich dasteht
            var p = l.Ort(stelle);
            if (strahl is { } r)
            {
                // Wo der Strahl die Linie schneidet, stimmt beides
                var weiter = r.Richtung.Ab(r.Ab, 4_000_000, 0);
                if (Geometrie.Schnitt(r.Ab, weiter, a, b) is not { } s || Weit(s, m) > 2 * Reichweite) { if (r.Richtung.Parallel(Achse.Von(a, b))) continue; }
                else p = s;
            }
            if (_punkte.Count > 0 && Weit(p, _punkte[^1]) < 1_000) continue;
            (nah, _zeiger, _fang) = (weit, p, (text, true));
        }
        if (!_fang.Da) RichteAus(plan, m, art, strahl);
    }

    /// <summary>
    /// Hilfslinien: Von jedem Punkt in der Nähe geht es gedacht geradeaus und im rechten Winkel weiter. Kommt der Zeiger auf so eine Linie, bleibt er dort,
    /// am liebsten da, wo sie den geraden Winkel schneidet oder zwei von ihnen einander. So schließt sich ein Viereck genau, ohne dass jemand Längen vergleicht.
    /// </summary>
    private void RichteAus(Hafenplan plan, (int X, int Y) m, Werkart art, (Achse Richtung, (int X, int Y) Ab)? strahl)
    {
        const int weitester = 700_000;
        var linien = new List<((int X, int Y) Punkt, Achse Richtung, long Weit)>();
        void Punkt((int X, int Y) p, Achse r)
        {
            if (Weit(p, m) is < 3_000 or > weitester || _punkte.Count > 0 && Weit(p, _punkte[^1]) < 1_000) return;
            foreach (var a in new[] { r, r.Links })
            {
                long quer = Math.Abs(a.Hier((long)m.X - p.X, (long)m.Y - p.Y).Y);
                if (quer < 3 * Reichweite) linien.Add((p, a, quer));
            }
        }
        for (int i = 0; i + 1 < _punkte.Count; i++) Punkt(_punkte[i], Achse.Von(_punkte[i], _punkte[i + 1]));
        foreach (var (a, b) in Geraden().Concat(plan.Kais.Select(k => (k.Von, k.Bis))))
        {
            var r = Achse.Von(a, b);
            Punkt(a, r);
            Punkt(b, r);
        }
        if (art == Werkart.Terminal)
            foreach (var t in plan.Terminals) for (int i = 0; i < t.Rand.Length; i++) { var r = Achse.Von(t.Rand[i], t.Rand[(i + 1) % t.Rand.Length]); Punkt(t.Rand[i], r); Punkt(t.Rand[(i + 1) % t.Rand.Length], r); }

        // Kandidaten: Schnitt mit dem geraden Winkel, Schnitt zweier Hilfslinien, sonst der Fußpunkt auf einer
        (int X, int Y)? beste = null;
        double bestens = double.MaxValue;
        List<(int X, int Y)> von = [];
        void Nimm((int X, int Y) p, double malus, params (int X, int Y)[] punkte)
        {
            double weit = Weit(p, m);
            if (weit > Reichweite * (malus > 0 ? 0.6 : 1.3) || _punkte.Count > 0 && Weit(p, _punkte[^1]) < 1_000) return;
            // Liegen mehrere fast gleich gut, zählt der nähere Bezugspunkt: Seine Linie ist am leichtesten zu sehen
            double kosten = weit + malus * Reichweite + punkte.Sum(q => (double)Weit(q, p)) * 0.002;
            if (kosten >= bestens) return;
            (bestens, beste, von) = (kosten, p, [.. punkte]);
        }
        if (strahl is { } st)
        {
            foreach (var (p, r, _) in linien) if (Treffpunkt(st.Ab, st.Richtung, p, r) is { } s && st.Richtung.Hier((long)s.X - st.Ab.X, (long)s.Y - st.Ab.Y).X > 1_000) Nimm(s, 0, p);
        }
        else
        {
            var nahe = linien.OrderBy(l => l.Weit).Take(12).ToArray();
            foreach (var (p, r, _) in nahe)
            {
                Nimm(r.Ab(p, r.Hier((long)m.X - p.X, (long)m.Y - p.Y).X, 0), 1, p);
                foreach (var (q, t, _) in nahe) if (p != q && Treffpunkt(p, r, q, t) is { } s) Nimm(s, 0, p, q);
            }
        }
        if (beste is not { } ziel) return;
        _zeiger = ziel;
        _fang = (von.Exists(p => _punkte.Count > 0 && p == _punkte[0]) ? "Auf einer Linie mit dem Anfang" : von.Count > 1 ? "Auf zwei Linien zugleich" : "Auf einer Linie", true);
        foreach (var p in von) _hilfen.Add((p, ziel));
    }

    /// <summary>Wo sich zwei unendlich lange Linien schneiden. Null, wenn sie fast gleich laufen.</summary>
    private static (int X, int Y)? Treffpunkt((int X, int Y) p, Achse a, (int X, int Y) q, Achse b)
    {
        double nenner = (double)a.Ex * b.Ey - (double)a.Ey * b.Ex;
        if (Math.Abs(nenner) < 0.05e12) return null;
        double t = (((double)q.X - p.X) * b.Ey - ((double)q.Y - p.Y) * b.Ex) / nenner;
        double x = p.X + t * a.Ex, y = p.Y + t * a.Ey;
        return Math.Abs(x) > 5e6 || Math.Abs(y) > 5e6 ? null : ((int)Math.Round(x), (int)Math.Round(y));
    }

    /// <summary>Richtung des letzten Stücks. Gibt es noch keins, die der Straße oder Mauer, an der es losgeht.</summary>
    private Achse? Bezug(Hafenplan plan)
    {
        if (_punkte.Count >= 2) return Achse.Von(_punkte[^2], _punkte[^1]);
        if (_punkte.Count == 0) return null;
        long nah = 40_000;
        Achse? beste = null;
        foreach (var (a, b) in Geraden().Concat(plan.Kais.Select(k => (k.Von, k.Bis))))
        {
            long weit = new Linie([a, b]).Fuss(_punkte[0].X, _punkte[0].Y).Abstand;
            if (weit < nah) (nah, beste) = (weit, Achse.Von(a, b));
        }
        return beste;
    }

    /// <summary>Linien, an denen der Zeiger einrastet. Hilfe heißt: Dort ist noch nichts, aber ein guter Platz.</summary>
    private IEnumerable<((int X, int Y) A, (int X, int Y) B, string Text, bool Hilfe)> Linien(Hafenplan plan, Werkart art)
    {
        if (art == Werkart.Terminal)
        {
            foreach (var t in plan.Terminals) for (int i = 0; i < t.Rand.Length; i++) yield return (t.Rand[i], t.Rand[(i + 1) % t.Rand.Length], t.Name, false);
        }
        foreach (var k in plan.Kais)
        {
            yield return (k.Von, k.Bis, k.Name, false);
            if (art != Werkart.Strasse) continue;
            yield return (k.Achse.Ab(k.Von, 0, Kranstrasse), k.Achse.Ab(k.Von, k.Laenge, Kranstrasse), "Passt für Mobilkrane: 32 m bis zur Kante", true);
            yield return (k.Achse.Ab(k.Von, 0, Haldenstrasse), k.Achse.Ab(k.Von, k.Laenge, Haldenstrasse), "Passt für eine Halde davor: 88 m bis zur Kante", true);
        }
        if (art != Werkart.Strasse) yield break;
        foreach (var (a, b) in Geraden()) yield return (a, b, "Kreuzung", false);
        foreach (var b in plan.Bloecke)
        {
            // Gegenüber einem Lager ist mit diesem Abstand Platz für ein zweites, Rücken an Rücken
            int y = b.FahrspurY - b.Seite * Netz.Seitenabstand + b.Seite * Lagerstrassen;
            yield return (b.Achse.Welt(b.VonX - 60_000, y), b.Achse.Welt(b.BisX + 60_000, y), "Platz für ein zweites Lager: 62 m", true);
        }
        int karte = haupt.Welt.Karte.Groesse;
        yield return ((0, 0), (karte, 0), "Kartenrand", false);
        yield return ((karte, 0), (karte, karte), "Kartenrand", false);
        yield return ((0, karte), (karte, karte), "Kartenrand", false);
        yield return ((0, 0), (0, karte), "Kartenrand", false);
    }

    // ------------------------------------------------------------ Vorhaben

    private static int[] Flach(params (int X, int Y)[] p) => [.. p.SelectMany(q => new[] { q.X, q.Y })];

    /// <summary>Die Zahlen für den Befehl, wenn jetzt geklickt würde. Null, solange noch Punkte fehlen.</summary>
    private int[]? Zahlen()
    {
        if (Gewaehlt is not { Art: not 0 } w || !_mausDa) return null;
        var z = _zeiger;
        switch (w.Art)
        {
            case Werkart.Strasse when Kurve && _punkte.Count == 2:
                // Der mittlere Punkt zieht beide Enden zu sich
                (int X, int Y) Griff((int X, int Y) p) => ((int)(p.X + ((long)_punkte[1].X - p.X) * 2 / 3), (int)(p.Y + ((long)_punkte[1].Y - p.Y) * 2 / 3));
                return [.. Flach(_punkte[0], z), Einbahn ? 1 : 0, 0, 0, 0, .. Flach(Griff(_punkte[0]), Griff(z))];
            case Werkart.Strasse:
                return _punkte.Count == 1 && !Kurve && _punkte[0] != z ? [.. Flach(_punkte[0], z), Einbahn ? 1 : 0, 0, 0, 0] : null;
            case Werkart.Kaimauer:
                List<(int X, int Y)> ecken = [.. _punkte];
                if (ecken.Count > 0 && ecken[^1] != z) ecken.Add(z);
                if (ecken.Count < 2) return null;
                // Das Wasser gehört auf die rechte Seite, egal wie herum gezogen wurde
                var karte = haupt.Welt.Karte;
                long mehr = 0;
                for (int i = 0; i + 1 < ecken.Count; i++)
                {
                    var r = Achse.Von(ecken[i], ecken[i + 1]);
                    long lang = Weit(ecken[i], ecken[i + 1]);
                    (int X, int Y) links = r.Ab(ecken[i], lang / 2, 25_000), rechts = r.Ab(ecken[i], lang / 2, -25_000);
                    mehr += lang / 1000 * (karte.NatuerlicheHoehe(links.X, links.Y) - karte.NatuerlicheHoehe(rechts.X, rechts.Y));
                }
                if (mehr < 0) ecken.Reverse();
                return Flach([.. ecken]);
            case Werkart.Terminal:
                List<(int X, int Y)> rand = [.. _punkte];
                if (rand.Count == 0 || z != rand[0] && z != rand[^1]) rand.Add(z);
                if (rand.Count < 3) return null;
                if (Geometrie.DoppelteFlaeche(rand) < 0) rand.Reverse();
                return Flach([.. rand]);
            case Werkart.Containerlager or Werkart.Halde or Werkart.Abstellplatz:
                if (_punkte.Count == 0 || haupt.Bodenstelle(_maus) is not { } maus || _punkte[0] == z) return null;
                int seite = Geometrie.Kreuz(_punkte[0], z, maus) >= 0 ? 1 : -1;
                return w.Art switch { Werkart.Containerlager => [.. Flach(_punkte[0], z), seite, Lagen, Reihen], Werkart.Halde => [.. Flach(_punkte[0], z), seite, Tiefe * 1_000], _ => [.. Flach(_punkte[0], z), seite] };
            case Werkart.Kran or Werkart.Licht:
                return [z.X, z.Y, w.Zusatz];
            default:
                return [z.X, z.Y];
        }
    }

    private void Klicke()
    {
        var w = Gewaehlt!;
        if (w.Art == 0)
        {
            if (Unter() is { } weg) haupt.Reisse(weg, haupt.Bodenstelle(_maus));
            return;
        }
        if (haupt.Bodenstelle(_maus) == null) return;
        int[]? zahlen = Zahlen();
        bool fertig = zahlen != null && w.Art switch { Werkart.Terminal => _punkte.Count >= 3 && _zeiger == _punkte[0], Werkart.Kaimauer => _punkte.Count >= 2 && _zeiger == _punkte[^1], _ => true };
        if (!fertig)
        {
            if (w.Art is Werkart.Containerlager or Werkart.Halde or Werkart.Abstellplatz)
            {
                if (Naechste(_zeiger, 1_000) is not { } s || !_fang.Da) { haupt.Oberflaeche.Melde("Hier ist keine gerade Straße.", problem: true); return; }
                _strasse = s;
            }
            if (_punkte.Count == 0 || _punkte[^1] != _zeiger) _punkte.Add(_zeiger);
            return;
        }
        haupt.Welt.Gib(new Befehl(BefehlArt.Bauen, (int)w.Art, zahlen: zahlen));
        _gefragt = null;
    }

    /// <summary>Der Befehl ist ausgeführt. Eine Straße geht am Ende gleich weiter. Hat es nicht geklappt, bleiben die Punkte stehen.</summary>
    public void Ausgefuehrt(Rueckmeldung r)
    {
        if (r.Befehl.Art != BefehlArt.Bauen || !r.Geklappt || Gewaehlt == null || r.Befehl.Wert != (int)Gewaehlt.Art) return;
        var z = r.Befehl.Zahlen;
        Vergiss();
        if (Gewaehlt.Art == Werkart.Strasse) _punkte.Add((z[2], z[3]));
    }

    /// <summary>Was unter dem Zeiger liegt und sich abreißen ließe.</summary>
    private Bauwerk? Unter()
    {
        if (!_mausDa) return null;
        var plan = haupt.Welt.Hafen!.Plan;
        int werk = haupt.WerkVon(haupt.Triff(_maus));
        return werk != 0 ? haupt.Welt.FindeWerk(werk) : haupt.Bodenstelle(_maus) is { } p ? haupt.Unten(p) : null;
    }

    // -------------------------------------------------------------- je Bild

    public override void _Process(double delta)
    {
        if (haupt.Welt?.Hafen is not { } h) return;
        if (Gewaehlt == null) { zeichnung.Vorhaben = null; return; }
        Ziele();
        if (Gewaehlt.Art == 0)
        {
            var weg = Unter();
            int abschnitt = weg is { Art: Werkart.Strasse, Fest: false } && haupt.Bodenstelle(_maus) is { } wo ? h.Plan.Abschnitt(weg.Nr, wo) : -1;
            zeichnung.Vorhaben = new Bauzeichnung.Entwurf([], null, "", "", false, weg?.Nr ?? 0, false, false, abschnitt, []);
            return;
        }
        if (h.Plan != _stand) (_stand, _gefragt) = (h.Plan, null);
        var zahlen = Zahlen();
        if (_rechnet is { IsCompleted: true })
        {
            if (_fragte == haupt.Welt && _gefragt != null) (_vorschau, _wirkt) = (haupt.Welt.Passt(_rechnet.Result), _gefragt);
            _rechnet = null;
        }
        if (zahlen == null) (_vorschau, _gefragt) = (null, null);
        else if (_rechnet == null && (_gefragt == null || !_gefragt.AsSpan().SequenceEqual(zahlen)))
        {
            (_gefragt, _fragte) = (zahlen, haupt.Welt);
            _rechnet = Task.Run(haupt.Welt.Plane(Gewaehlt.Art, zahlen));
        }
        List<(int X, int Y)> linie = [.. _punkte];
        if (_mausDa) linie.Add(_zeiger);
        zeichnung.Vorhaben = new Bauzeichnung.Entwurf(linie, zahlen == null ? null : _vorschau, Masse(), _fang.Text ?? "", _fang.Da, _vorschau?.ImWeg ?? 0, zahlen != null && Einbahn && Gewaehlt.Art == Werkart.Strasse, Gewaehlt.Art == Werkart.Halde, -1, [.. _hilfen]);
    }

    /// <summary>Länge und Winkel des Stücks, das gerade gezogen wird.</summary>
    private string Masse()
    {
        if (_punkte.Count == 0 || _punkte[^1] == _zeiger) return "";
        string lang = Auskunft.Meter(Weit(_punkte[^1], _zeiger));
        if (Gewaehlt!.Art is not (Werkart.Strasse or Werkart.Kaimauer or Werkart.Terminal)) return lang;
        var hin = Achse.Von(_punkte[^1], _zeiger);
        double w = Mathf.RadToDeg(hin.Winkel() - (_bezug ?? Achse.Osten).Winkel());
        w = Math.Abs(w % 360);
        if (w > 180) w = 360 - w;
        return $"{lang}, {Math.Round(w)}°";
    }
}
