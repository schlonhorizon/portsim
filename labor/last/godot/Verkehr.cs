using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;

namespace Portsim.Modelle;

/// <summary>Die Fahrzeuge aus labor/modelle, zerlegt in das, was sich getrennt bewegt: Körper, Auflieger, Räder, Fahrer, Ladung.</summary>
public static class Fuhrpark
{
    public static Modell Modell(Art a) => a switch
    {
        Art.Terminalzug => Zugmaschine.Modell(), Art.Sattelzug => Sattelzug.Modell(), Art.Hubwagen3 => Portalhubwagen.Modell(3), Art.Hubwagen4 => Portalhubwagen.Modell(4),
        Art.Stapler => ReachStacker.Modell(), Art.Kipper => Baumaschinen.Kipper(), _ => Baumaschinen.Radlader(),
    };

    public sealed class Rad { public required Sorte Sorte; public Vector3 Ort; public float R; public bool Lenkt; }

    /// <summary>Ein starrer Körper mit seinen Rädern. Zwei Achsen liegen auf der Bahn, daraus folgt die Richtung.</summary>
    public sealed class Koerper { public required Sorte Sorte; public List<Rad> Raeder = new(); public Vector3 Null; }

    public sealed class Bauart
    {
        public Koerper Vorn = null!; public Koerper? Hinten; public Sorte Fahrer = null!; public Transform3D Sitz;
        public float AchseV, AchseH, Kupplung, AchseA; public Vector3 Ladepunkt; public bool LadungHinten, Haengt; public Vector3 LampeV; public Vector2 Umriss0, Umriss1;
    }

    private static bool IstRad(string n) => n.StartsWith("rad") || n.StartsWith("achse");

    public static Bauart Baue(Node3D an, Art a, int zahl, Dictionary<string, Sorte> fahrer)
    {
        var m = Modell(a); var lage = new Dictionary<string, Transform3D>(); var b = new Bauart();
        Vector3 W(string t) => Buendel.Welt(m, t, lage).Origin;
        Transform3D L(string t, Vector3 ort, Basis? d = null) => lage[t] = new Transform3D(d ?? Basis.Identity, ort);
        if (a is Art.Hubwagen3 or Art.Hubwagen4)
        {
            // Fahrstellung: Container knapp über dem Boden, Rahmen auf 40 Fuß
            float hub = Containerlager.Hoehe(Containerlager.Typ.Hoch40) + 0.45f, oben = m.Teile.First(t => t.Name == "hubseile").Ort.Y, ruhe = m.Teile.First(t => t.Name == "greifrahmen").Ort.Y;
            L("greifrahmen", new Vector3(0, hub, 0)); L("auszug_vorn", new Vector3(6.096f, 0, 0)); L("auszug_hinten", new Vector3(-6.096f, 0, 0));
            lage["hubseile"] = new Transform3D(Basis.FromScale(new Vector3(1, (oben - hub) / (oben - ruhe), 1)), new Vector3(0, oben, 0));
            b.Ladepunkt = new Vector3(0, hub - 0.01f, 0); b.Haengt = true;
        }
        // Der Reach Stacker fährt leer mit längs gedrehtem Rahmen, quer ragte er in die Nachbarspur
        if (a == Art.Stapler) L("greifrahmen", m.Teile.First(t => t.Name == "greifrahmen").Ort, new Basis(Vector3.Up, Mathf.Pi / 2));

        Koerper K(Modell mo, Func<Teil, bool> dabei, string name, Vector3 mitte)
        {
            var netze = new Mesh?[4]; var g = mo.Grenzen;
            var schieb = new Transform3D(Basis.Identity, -mitte);
            for (int s = 0; s < 3; s++) { var w = new Werkstueck(); w.Setze(Buendel.Baue(mo, s, t => dabei(t) && (s > 0 || !IstRad(t.Name)), mo == m ? lage : null), schieb); netze[s] = s < 2 ? Massenstoffe.Netz(w, mo.Kranlack) : Massenstoffe.OhneSchrift(w, mo.Kranlack); }
            netze[3] = netze[2]; // dieselbe Stufe noch einmal ohne Schatten
            var k = new Koerper { Sorte = new Sorte(an, name, zahl, 11, netze, new[] { g.Nah, g.Mittel, 330, float.MaxValue }, 320), Null = mitte };
            foreach (var t in mo.Teile.Where(t => IstRad(t.Name) && t.Bau != null && dabei(t)))
            {
                var o = Buendel.Welt(mo, t.Name, mo == m ? lage : null).Origin;
                k.Raeder.Add(new Rad { Sorte = new Sorte(an, name + "-" + t.Name, Math.Min(zahl, 400), 1, new Mesh?[] { Massenstoffe.Netz(mo.Stueck(t, 0)!, mo.Kranlack) }, new[] { (float)g.Nah }, 320), Ort = o - mitte, R = o.Y, Lenkt = t.Eltern != null && t.Eltern.StartsWith("lenkung") });
            }
            return k;
        }
        var raeder = m.Teile.Where(t => IstRad(t.Name) && t.Bau != null).ToList();
        if (a == Art.Sattelzug)
        {
            var knick = Buendel.Punkt(m, "kupplung");
            bool Hinten(Teil t) { for (Teil? x = t; x != null; x = m.Teile.FirstOrDefault(y => y.Name == x!.Eltern)) if (x.Name == "auflieger") return true; return false; }
            b.Vorn = K(m, t => !Hinten(t), "sattelzug", Vector3.Zero); b.Hinten = K(m, t => Hinten(t) && t.Name != "ladung", "auflieger", new Vector3(knick.X, 0, 0));
            b.AchseV = raeder.Where(t => !Hinten(t)).Max(t => W(t.Name).X); b.AchseH = raeder.Where(t => !Hinten(t)).Min(t => W(t.Name).X);
            b.Kupplung = knick.X; b.AchseA = raeder.Where(Hinten).Average(t => W(t.Name).X); b.Ladepunkt = Sattelzug.Ladepunkt - new Vector3(knick.X, 0, 0); b.LadungHinten = true;
        }
        else
        {
            b.Vorn = K(m, t => t.Name != "ladung" || a == Art.Kipper, a.ToString().ToLowerInvariant(), Vector3.Zero);
            b.AchseV = raeder.Max(t => W(t.Name).X); b.AchseH = raeder.Min(t => W(t.Name).X);
        }
        if (a == Art.Terminalzug)
        {
            var an2 = Zugmaschine.AnhaengerModell(); b.Kupplung = Zugmaschine.Sattel;
            b.Hinten = K(an2, _ => true, "anhaenger", new Vector3(Zugmaschine.Sattel, 0, 0));
            b.AchseA = an2.Teile.Where(t => IstRad(t.Name)).Average(t => Buendel.Welt(an2, t.Name).Origin.X); b.Ladepunkt = new Vector3(Zugmaschine.Lademitte - Zugmaschine.Sattel, Zugmaschine.Ladehoehe, 0); b.LadungHinten = true;
        }
        b.LampeV = (Buendel.Punkt(m, "lampe_vorn_links", lage) + Buendel.Punkt(m, "lampe_vorn_rechts", lage)) / 2;
        // Fahrer
        bool pult = a is Art.Hubwagen3 or Art.Hubwagen4; string id = pult ? "mensch-sitzend-pult" : "mensch-sitzend-lenkrad"; var mensch = Mensch.Modell(id);
        b.Fahrer = fahrer[id]; b.Sitz = new Transform3D(new Basis(Vector3.Up, pult ? Mathf.Pi : Mathf.Pi / 2), Buendel.Punkt(m, "fahrersitz", lage) - new Vector3(0, mensch.Teile[0].Ort.Y, 0));
        // Umriss für den dunklen Fleck darunter
        (Vector2, Vector2) U(Modell mo, Func<Teil, bool> dabei, float x0) { var v = new Vector2(1e9f, 1e9f); var n = -v; foreach (var p in Buendel.Baue(mo, 2, dabei, mo == m ? lage : null).Daten(Blatt.Fest).Punkte) if (p.Y < 2.5f) { v = v.Min(new Vector2(p.X - x0, p.Z)); n = n.Max(new Vector2(p.X - x0, p.Z)); } return (v, n); }
        (b.Umriss0, b.Umriss1) = a == Art.Sattelzug ? U(m, t => t.Name is "zugmaschine", 0) : U(m, t => t.Name != "greifrahmen", 0);
        return b;
    }

    public static Mesh Person(Modell m, int s) => Massenstoffe.OhneSchrift(Buendel.Baue(m, s, _ => true));
}

/// <summary>Setzt in jedem Bild alle Fahrzeuge auf ihre Stelle der Bahn, wählt die Detailstufe und lässt weg, was niemand sieht.</summary>
public sealed class Verkehr
{
    private readonly Plan _plan;
    private readonly Dictionary<Art, Fuhrpark.Bauart> _arten = new();
    private readonly Dictionary<Containerlager.Typ, Sorte> _ladung = new();
    private readonly List<Sorte> _sorten = new();
    private readonly Sorte _kontakt, _kegel;
    private readonly (float A, float B, float C, float J, float H, float U)[] _farben;
    /// <summary>Lage aller Fahrzeuge im letzten Bild, für die Lampen in der Nähe.</summary>
    public Transform3D[] Lage { get; }
    public IReadOnlyList<Fahrt> Fahrten => _plan.Fahrten;
    public Vector3 Lampe(int i) => _arten[_plan.Fahrten[i].Art].LampeV;
    public IEnumerable<Sorte> Sorten => _sorten;

    public Verkehr(Node3D an, Plan plan)
    {
        _plan = plan; Lage = new Transform3D[plan.Fahrten.Count]; int n = plan.Fahrten.Count;
        var fahrer = new Dictionary<string, Sorte>();
        foreach (string id in new[] { "mensch-sitzend-lenkrad", "mensch-sitzend-pult" }) { var m = Mensch.Modell(id); fahrer[id] = new Sorte(an, id, Math.Min(n, 600), 1, new Mesh?[] { Fuhrpark.Person(m, 0), Fuhrpark.Person(m, 1) }, new[] { m.Grenzen.Nah, m.Grenzen.Mittel }, 0); _sorten.Add(fahrer[id]); }
        foreach (var g in plan.Fahrten.GroupBy(f => f.Art))
        {
            var b = _arten[g.Key] = Fuhrpark.Baue(an, g.Key, g.Count(), fahrer);
            foreach (var k in new[] { b.Vorn, b.Hinten }) if (k != null) { _sorten.Add(k.Sorte); _sorten.AddRange(k.Raeder.Select(r => r.Sorte)); }
        }
        foreach (var t in new[] { Containerlager.Typ.Hoch40, Containerlager.Typ.Normal40 }) { var fern = Containerlager.Netz(t, 2); _ladung[t] = new Sorte(an, "ladung-" + t, n, 7, new Mesh?[] { Containerlager.Netz(t, 0), Containerlager.Netz(t, 1), fern, fern }, new[] { 42f, 170, 330, float.MaxValue }, 320); _sorten.Add(_ladung[t]); }
        _kontakt = new Sorte(an, "kontakt", 2 * n, 9, new Mesh?[] { Massenstoffe.Flaeche(-0.5f, 0.5f, -0.5f, 0.5f, Massenstoffe.Kontakt) }, new[] { 260f }, 0, Spiegel.NurDirekt);
        _kegel = new Sorte(an, "kegel", n, 20, new Mesh?[] { null, Massenstoffe.Flaeche(0, 24, -7, 7, Massenstoffe.Kegel) }, new[] { 35f, 4000 }, 0, Spiegel.NurDirekt);
        _sorten.Add(_kontakt); _sorten.Add(_kegel);
        _farben = plan.Fahrten.Select(f => (Massenstoffe.Packe(f.Farbe1), Massenstoffe.Packe(f.Farbe2), Massenstoffe.Packe(f.Farbe3), Massenstoffe.Packe(f.Jacke), Massenstoffe.Packe(f.Helm), Massenstoffe.Packe(Mensch.Haut[f.Haut]))).ToArray();
    }

    /// <summary>Lage eines Körpers, dessen Punkte xv und xh auf der Bahn liegen.</summary>
    private static Transform3D Auf(Bahn b, float s, float xv, float xh, out Vector2 richtung)
    {
        Vector2 v = b.Punkt(s + xv), h = b.Punkt(s + xh); richtung = (v - h).Normalized();
        var o = v - richtung * xv;
        return new Transform3D(new Basis(new Vector3(richtung.X, 0, richtung.Y), Vector3.Up, new Vector3(-richtung.Y, 0, richtung.X)), new Vector3(o.X, 0, o.Y));
    }

    public void Stelle(double zeit, Blickfeld blick, bool lampen)
    {
        foreach (var s in _sorten) s.Beginne();
        Parallel.For(0, _plan.Fahrten.Count, i =>
        {
            var f = _plan.Fahrten[i]; var a = _arten[f.Art]; var bahn = f.Bahn; var c = _farben[i];
            float s = (float)((f.Ab + zeit * bahn.Tempo) % bahn.Laenge);
            var t = Auf(bahn, s, a.AchseV, a.AchseH, out var r); var welt = bahn.Ort * t; Lage[i] = welt;
            float weit = blick.Auge.DistanceTo(welt.Origin);
            if (!blick.Sieht(welt.Origin, 18, weit < 400 ? 45 : 0)) return;
            Koerper(a.Vorn, welt, weit);
            var last = welt;
            if (a.Hinten is { } h)
            {
                // Der Auflieger hängt am Zapfen, seine Achse folgt der Bahn
                var zapfen = t * new Vector3(a.Kupplung, 0, 0); var p = bahn.Punkt(s + a.AchseA); var d = (new Vector2(zapfen.X, zapfen.Z) - p).Normalized();
                last = bahn.Ort * new Transform3D(new Basis(new Vector3(d.X, 0, d.Y), Vector3.Up, new Vector3(-d.Y, 0, d.X)), zapfen);
                Koerper(h, last, weit);
                if (weit < 260) Fleck(last, -13.2f, 1.2f, -1.25f, 1.25f, weit);
            }
            if (weit < 260) Fleck(welt, a.Umriss0.X, a.Umriss1.X, a.Umriss0.Y, a.Umriss1.Y, weit);
            if (weit < 95) a.Fahrer.Zeige(welt * a.Sitz, weit, c.J, c.H, c.U);
            if (f.Beladen)
            {
                var ort = a.Ladepunkt - (a.Haengt ? new Vector3(0, Containerlager.Hoehe(f.Typ), 0) : Vector3.Zero);
                _ladung[f.Typ].Zeige((a.LadungHinten ? last : welt) * new Transform3D(Basis.Identity, ort), weit, f.Lack.R, f.Lack.G, f.Lack.B, f.Lack.A);
            }
            if (lampen) _kegel.Zeige(welt * new Transform3D(Basis.Identity, new Vector3(a.LampeV.X + 0.6f, 0.06f, 0)), weit, 0);

            void Koerper(Fuhrpark.Koerper k, in Transform3D ort, float w)
            {
                k.Sorte.Zeige(ort, w, c.A, c.B, c.C);
                foreach (var rad in k.Raeder)
                {
                    if (!(w < 90)) break;
                    float lenk = 0;
                    if (rad.Lenkt) { var v = bahn.Punkt(s + rad.Ort.X + 0.4f) - bahn.Punkt(s + rad.Ort.X - 0.4f); lenk = MathF.Atan2(-(v.Y * r.X - v.X * r.Y), v.X * r.X + v.Y * r.Y); }
                    var dreh = new Basis(Vector3.Up, lenk) * new Basis(Vector3.Back, -(float)((zeit * bahn.Tempo / rad.R + i) % Mathf.Tau));
                    rad.Sorte.Zeige(ort * new Transform3D(dreh, rad.Ort), w, c.A, c.B, c.C);
                }
            }
            void Fleck(in Transform3D ort, float x0, float x1, float z0, float z1, float w) => _kontakt.Zeige(ort * new Transform3D(Basis.FromScale(new Vector3((x1 - x0) * 1.06f, 1, (z1 - z0) * 1.25f)), new Vector3((x0 + x1) / 2, 0.035f, (z0 + z1) / 2)), w, 0);
        });
        foreach (var s in _sorten) s.Schliesse();
    }

    public bool Sichtbar { set { foreach (var s in _sorten) s.Sichtbar = value; } }
    public bool Schatten { set { foreach (var s in _sorten) s.Schatten = value; } }
}
