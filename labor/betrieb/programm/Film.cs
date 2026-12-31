using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace Portsim.Betrieb.Programm;

/// <summary>
/// Nimmt ein Szenario für die Ansicht auf. Fahrten werden als Stützpunkte gespeichert, dazwischen liegt die Ansicht höchstens 6 cm daneben.
/// Alles andere (Aufträge, Gründe, Bestände, Linien) steht als Folge von Änderungen darin.
/// </summary>
internal sealed class Film
{
    private Spiel _s = null!;
    private Hafen H => _s.Hafen;
    private readonly List<string> _texte = [];
    private readonly Dictionary<string, int> _nach = [];
    private readonly List<object> _sprueche = [];
    private readonly Dictionary<string, List<object>> _spuren = [];
    private readonly Dictionary<string, string> _zuletzt = [];
    private readonly Dictionary<Fahrzeug, Aufnahme> _fahrten = [];
    private readonly List<Aufnahme> _alle = [];

    private sealed class Aufnahme
    {
        public int Art, Nr;
        public string Name = "";
        public long Ab, Bis;
        public readonly List<byte> Bytes = [];
        /// <summary>Seit dem letzten Stützpunkt gesehene Lagen.</summary>
        public readonly List<(long T, Lage L)> Offen = [];
        public (long T, Lage L) Stuetze;
        public readonly List<int> Fahrten = [];
        public bool Faehrt;
        public readonly List<int> Text = [];
        public (int, int, int, int) TextZuletzt = (-1, -1, -1, -1);
    }

    private int Nr(string s) { if (_nach.TryGetValue(s, out int n)) return n; _nach[s] = _texte.Count; _texte.Add(s); return _texte.Count - 1; }

    public void Beginne(Spiel s) { _s = s; Sieh(true); }
    public void Sage(long takt, string s) => _sprueche.Add(new object[] { takt, s });

    public void Takt() { Krane(); Sieh(H.Takt % 20 == 0); }

    private void Spur(string was, params object[] wert)
    {
        string neu = JsonSerializer.Serialize(wert);
        if (_zuletzt.TryGetValue(was, out var alt) && alt == neu) return;
        _zuletzt[was] = neu;
        if (!_spuren.TryGetValue(was, out var l)) _spuren[was] = l = [];
        l.Add(new object[] { H.Takt, wert });
    }

    private void Sieh(bool alles)
    {
        long t = H.Takt;
        foreach (var f in H.Fahrzeuge)
        {
            if (!_fahrten.TryGetValue(f, out var a))
            {
                _fahrten[f] = a = new Aufnahme { Art = f.Art.Nummer, Nr = f.Nummer, Name = f.Name, Ab = t, Stuetze = (t, f.Lage) };
                _alle.Add(a);
                Schreibe(a, 0, f.Lage, default);
            }
            else Folge(a, t, f.Lage);
            a.Bis = t;
            if (f.Faehrt != a.Faehrt) { a.Faehrt = f.Faehrt; a.Fahrten.Add((int)t); }
            // Ladung, Auftrag und Grund alle 5 s, das reicht zum Lesen
            if (t % 10 != 0 && a.TextZuletzt.Item1 >= 0) continue;
            int ladung = f.Container != null ? 1 + f.Container.Nr % 6 : f.Kg > 0 ? 10 + f.Ware : 0;
            string grund = H.Text(H.Warum(f));
            var neu = (Nr(H.Auftrag(f)), Nr(grund), ladung, f.Ort);
            if (neu != a.TextZuletzt) { a.TextZuletzt = neu; a.Text.AddRange([(int)t, neu.Item1, neu.Item2, ladung]); }
        }
        if (!alles) return;
        foreach (var f in _fahrten.Keys.ToList()) if (!H.Fahrzeuge.Contains(f)) { Punkt(_fahrten[f]); _fahrten.Remove(f); }
        Spur("bau", H.Anlagen.Select(a => (object)new object[] { a.Nr, (int)a.Teil.Art, a.Name, a.Teil.X / 1000.0, a.Teil.Y / 1000.0, a.Teil.Richtung, a.Teil.Laenge / 1000.0, a.Teil.Tiefe / 1000.0, a.Teil.Wert, (int)a.Phase }).ToArray());
        Spur("boden", H.Flaeche.Alle.Where(p => p.Art == Platzart.Boden && H.Boden.Hat(p.Nummer)).Select(p => (object)new object[] { p.X / 1000.0, p.Y / 1000.0, p.Winkel }).ToArray());
        Spur("draussen", H.Draussen.Count);
        Spur("uhr", H.Zeitversatz);
        var hinweise = H.Hinweise();
        Spur("bedarf", H.Bedarfe().Select(b => (object)$"{Hafen.Mehrzahl(b.Art)} {b.Da} von {b.Soll}").ToArray());
        Spur("hinweise", hinweise.Select(x => (object)new object[] { x.Anlage, Nr(H.Text(x)) }).ToArray());
        foreach (var a in H.Anlagen)
        {
            if (a is Lager l && l.Steht) Spur("stapel" + l.Nr, l.Bestand, l.Kapazitaet, l.Hoehe, l.Felder.Select(p => (object)new object[] { p.X / 1000.0, p.Y / 1000.0, p.Winkel, string.Concat(l.Stapel[p.Nummer].Select(s => s.Count.ToString("x"))) }).ToArray());
            if (a is Halde h) Spur("halde" + h.Nr, h.Kg / 50_000 * 50, h.Kapazitaet / 1000, h.Ware);
            if (a is not Kran k) continue;
            Spur("kran" + k.Nr, Nr(H.Text(H.Warum(k))), Nr(H.Text(k.Wahl.Satz)), H.Warteanteil(k), (int)k.Bewegungen);
            Spur("schiff" + k.Nr, k.Schiff is { } s ? [s.Name, H.Ware(s.Ware).Name, H.Stueck(s.Ware) ? s.Container.Count : s.Kg / 100_000 * 100, H.Stueck(s.Ware) ? s.Menge : s.Menge / 1000, (int)s.Phase, Nr(H.Text(H.Warum(s)))] : []);
            // Linien: benutzte durchgezogen, mögliche dünn, gesperrte gestrichelt mit Zeichen
            int ware = k.Schiff?.Ware ?? (k.Greifer ? 2 : 0);
            Spur("linien" + k.Nr, H.Wege(k, ware).Select(w => (object)new object[] { w.Ziel, w.Ziel == k.Wahl.Ziel && k.Wahl.Art != Wegart.Keiner ? 1 : 0, (int)w.Stellung, Nr(w.Art switch { Wegart.Direkt => "direkt", Wegart.Kunde => "direkt in den Lkw", Wegart.Zugmaschine => $"per Zugmaschine, {w.Meter / 10 * 10} m", Wegart.Boden => $"per Portalhubwagen, {w.Meter / 10 * 10} m", _ => $"per Muldenkipper, {w.Meter / 10 * 10} m" }), Nr(H.Text(w.Hindernis)) }).ToArray());
        }
    }

    private readonly Dictionary<int, (Kranphase, int, int)> _kran = [];
    /// <summary>Der Ausleger wird in jedem Takt geprüft, sonst fehlen kurze Schwenks.</summary>
    public void Krane()
    {
        foreach (var a in H.Anlagen)
        {
            if (a is not Kran k) continue;
            var neu = (k.Zustand, k.ZielX, k.ZielY);
            if (_kran.TryGetValue(k.Nr, out var alt) && alt == neu) continue;
            _kran[k.Nr] = neu;
            Spur("arm" + k.Nr, (int)k.Zustand, k.ZielX / 1000.0, k.ZielY / 1000.0, k.FertigUm, k.Container != null ? 1 + k.Container.Nr % 6 : k.Kg > 0 ? 10 + k.Ware : 0);
        }
    }

    private const int Genau = 60, GenauWinkel = 90;

    private static void Folge(Aufnahme a, long t, Lage l)
    {
        a.Offen.Add((t, l));
        if (a.Offen.Count < 2) return;
        var (t0, von) = a.Stuetze;
        // Liegt alles dazwischen noch auf der geraden Verbindung?
        for (int i = 0; i < a.Offen.Count - 1; i++)
        {
            var (ti, li) = a.Offen[i];
            long z = ti - t0, n = t - t0;
            if (Math.Abs(von.X + (l.X - von.X) * z / n - li.X) > Genau || Math.Abs(von.Y + (l.Y - von.Y) * z / n - li.Y) > Genau || Schief(von.Richtung, l.Richtung, li.Richtung, z, n) || Schief(von.Hinten, l.Hinten, li.Hinten, z, n))
            {
                var (tv, lv) = a.Offen[^2];
                Schreibe(a, tv - t0, lv, von);
                a.Stuetze = (tv, lv);
                a.Offen.RemoveRange(0, a.Offen.Count - 1);
                return;
            }
        }
        // Wer steht, braucht keine Zwischenpunkte. Ohne das Kürzen würde die Prüfung quadratisch teuer.
        if (a.Offen.Count > 40 && l == von) a.Offen.RemoveRange(1, a.Offen.Count - 2);
        static bool Schief(int von, int bis, int ist, long z, long n) => Math.Abs(Zahl.Diff((int)(von + Zahl.Diff(bis, von) * z / n) & 65535, ist)) > GenauWinkel;
    }

    private static void Punkt(Aufnahme a)
    {
        if (a.Offen.Count == 0) return;
        var (t, l) = a.Offen[^1];
        Schreibe(a, t - a.Stuetze.T, l, a.Stuetze.L);
        a.Stuetze = (t, l);
        a.Offen.Clear();
    }

    /// <summary>Unterschied zum vorigen Stützpunkt: Zeit in Takten, Ort in 2 cm, Winkel in 16 Teilen.</summary>
    private static void Schreibe(Aufnahme a, long dt, in Lage l, in Lage von)
    {
        Zahl_(a.Bytes, dt);
        Zick(a.Bytes, l.X / 20 - von.X / 20);
        Zick(a.Bytes, l.Y / 20 - von.Y / 20);
        Zick(a.Bytes, (l.Richtung >> 4) - (von.Richtung >> 4));
        Zick(a.Bytes, (l.Hinten >> 4) - (von.Hinten >> 4));
        static void Zick(List<byte> b, long v) => Zahl_(b, v < 0 ? -2 * v - 1 : 2 * v);
        static void Zahl_(List<byte> b, long v) { while (v > 127) { b.Add((byte)(v & 127 | 128)); v >>= 7; } b.Add((byte)v); }
    }

    public void Ende() { foreach (var a in _alle) Punkt(a); Sieh(true); }

    /// <summary>Alles, was die Ansicht braucht, als JSON.</summary>
    public string Daten(string titel, IEnumerable<(bool, string)> proben)
    {
        var o = new
        {
            titel,
            breite = H.Gelaende.Breite / 1000.0,
            hoehe = H.Gelaende.Hoehe / 1000.0,
            takte = H.Takt,
            tore = _s.Start.Zufahrten.Select(x => x / 1000.0),
            reichweiten = H.Anlagen.OfType<Kran>().Select(k => new object[] { k.Nr, k.X / 1000.0, k.Y / 1000.0, k.Teil.Wert / 1000.0 }),
            texte = _texte,
            sprueche = _sprueche,
            spuren = _spuren,
            proben = proben.Select(p => new object[] { p.Item1 ? 1 : 0, p.Item2 }),
            fahrzeuge = _alle.Select(a => new object[] { a.Art, a.Name, a.Ab, a.Bis, Convert.ToBase64String([.. a.Bytes]), a.Fahrten, a.Text }),
        };
        return JsonSerializer.Serialize(o, new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
    }

    public static string Arten() => JsonSerializer.Serialize(Fahrzeugart.Alle.Select(a => new { name = a.Name, teile = a.Teile.Select(t => new object[] { t.Anhaenger ? 1 : 0, t.Vorn / 1000.0, t.Hinten / 1000.0, t.Halb / 1000.0 }) }), new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
}
