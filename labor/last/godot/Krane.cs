using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

/// <summary>Ein Kran im großen Hafen. Der Körper ist ein Netz je Stufe, Katze und Greifrahmen laufen über die Sammelnetze mit.</summary>
public sealed class Kranwerk
{
    public required Kranplatz Platz; public required Node3D Koerper; public required float Winkel;
    /// <summary>Lage der Katze im Hafen, für ihr Licht.</summary>
    public Transform3D Katze;
}

/// <summary>Baut alle Krane und bewegt sie: Die Katze pendelt zwischen Schiff und Fahrspur, hebt und senkt dabei, manche Krane fahren am Kai hin und her.</summary>
public sealed class Krane
{
    private sealed record Bau(Mesh[] Stufen, Mesh[] Schrift, float Winkel);
    private readonly Dictionary<(string, bool), Bau> _bauten = new();
    private readonly Dictionary<string, (Sorte Katze, Sorte Rahmen, (Vector3 O, Vector3 U)[] Seile)> _teile = new();
    private readonly Sorte _seil, _fahrer, _last;
    private readonly List<Sorte> _sorten = new();
    public List<Kranwerk> Alle { get; } = new();
    public IEnumerable<Sorte> Sorten => _sorten;
    private readonly Node3D _an;

    public Krane(Node3D an, Plan plan)
    {
        _an = new Node3D { Name = "krane" }; an.AddChild(_an); int n = plan.Krane.Count;
        var seil = Bruecke.Seil(); seil.Rohr(Vector3.Zero, Vector3.Up, 1, 5, deckel: false);
        _seil = Neu(new Sorte(_an, "seil", 8 * n, 40, new Mesh?[] { Massenstoffe.OhneSchrift(seil) }, new[] { 600f }, 0));
        var mensch = Mensch.Modell("mensch-sitzend-pult");
        _fahrer = Neu(new Sorte(_an, "kranfahrer", n, 1, new Mesh?[] { Fuhrpark.Person(mensch, 0), Fuhrpark.Person(mensch, 1) }, new[] { mensch.Grenzen.Nah, mensch.Grenzen.Mittel }, 0));
        var fern = Containerlager.Netz(Containerlager.Typ.Hoch40, 2);
        _last = Neu(new Sorte(_an, "kranlast", n, 7, new Mesh?[] { Containerlager.Netz(Containerlager.Typ.Hoch40, 0), Containerlager.Netz(Containerlager.Typ.Hoch40, 1), fern, fern }, new[] { 42f, 170, 460, float.MaxValue }, 459));
        foreach (var p in plan.Krane)
        {
            var b = Baue(p.Bau, p.Hoch);
            var k = new Node3D { Transform = p.Modul.Ort * new Transform3D(Basis.Identity, new Vector3(p.X, 0, (Mass.SchieneWasser + Mass.SchieneLand) / 2)) };
            Grosskoerper.Stelle(k, b.Stufen, b.Schrift, (170, 460), p.Farbe1, p.Farbe2, Farben.Weiss);
            _an.AddChild(k);
            Alle.Add(new Kranwerk { Platz = p, Koerper = k, Winkel = b.Winkel, Katze = k.Transform });
            if (_teile.ContainsKey(p.Bau.Id)) continue;
            var m = Bruecke.Modell(p.Bau); int zahl = plan.Krane.Count(q => q.Bau == p.Bau);
            Sorte T(string teil, float r) { var t = m.Teile.First(x => x.Name == teil); Mesh N(int s) => Massenstoffe.Netz(m.Stueck(t, s)!, true); var f = Massenstoffe.OhneSchrift(m.Stueck(t, 2)!, true); return Neu(new Sorte(_an, p.Bau.Id + "-" + teil, zahl, r, new Mesh?[] { N(0), N(1), f, f }, new[] { 170f, 460, 461, float.MaxValue }, 459)); }
            _teile[p.Bau.Id] = (T("katze", 12), T("greifrahmen", 9), Bruecke.Hubseile(p.Bau).ToArray());
        }
    }

    private Sorte Neu(Sorte s) { _sorten.Add(s); return s; }

    /// <summary>Brücke mit flachem oder hochgeklapptem Ausleger. Die Streben knicken wie in Kran.cs.</summary>
    private Bau Baue(Kranmass m, bool hoch)
    {
        if (_bauten.TryGetValue((m.Id, hoch), out var b)) return b;
        var modell = Bruecke.Modell(m); float w = hoch ? m.Klappwinkel(modell.Stueck(modell.Teile.First(t => t.Name == "ausleger"), 0)!) : 0;
        var lage = new Dictionary<string, Transform3D> { ["ausleger"] = new(new Basis(Vector3.Right, -w), m.Gelenk) };
        foreach (var st in m.Streben)
        {
            var a = m.Bolzen; var p0 = m.Unten(st.Ort, 0); var p = m.Unten(st.Ort, w); var k0 = a + (p0 - a).Normalized() * st.L1;
            var k = w < 0.002f ? k0 : Kranmass.Knick(a, p, st.L1, st.L2, m.Gelenk);
            static float W(Vector3 v) => Mathf.Atan2(-v.Y, v.Z);
            float ruhe = W(p0 - a), w1 = W(k - a) - ruhe, w2 = W(p - k) - ruhe;
            lage[st.Name + "_oben"] = new(new Basis(Vector3.Right, w1), a); lage[st.Name + "_unten"] = new(new Basis(Vector3.Right, w2 - w1), k0 - a);
        }
        var netze = new Mesh[3]; var schrift = new Mesh[2];
        for (int s = 0; s < 3; s++)
        {
            var g = Buendel.Baue(modell, s, t => !t.Name.EndsWith("seile") && t.Name is not ("katze" or "greifrahmen"), lage);
            if (s < 2)
            {
                var seil = Bruecke.Seil();
                foreach (float x in Bruecke.Klappseile(m)) seil.Rohr(Bruecke.Seilscheibe(m) + new Vector3(x, 0, 0), Bruecke.Seilende(m, w) + new Vector3(x, 0, 0), 0.022f, 4, deckel: false);
                g.Setze(seil, Transform3D.Identity); schrift[s] = g.Schriftnetz(Stoffe.Kran);
            }
            netze[s] = g.Netz(Stoffe.Kran, Stoffe.Glas, Stoffe.Gitter);
        }
        return _bauten[(m.Id, hoch)] = new(netze, schrift, w);
    }

    public void Stelle(double zeit, Blickfeld blick)
    {
        foreach (var s in _sorten) s.Beginne();
        foreach (var k in Alle)
        {
            var p = k.Platz; var m = p.Bau; float t = (float)zeit + p.Phase;
            if (p.Fahrweg > 0) k.Koerper.Position = p.Modul.Ort * new Vector3(p.X + p.Fahrweg * MathF.Sin(t * 0.11f), 0, (Mass.SchieneWasser + Mass.SchieneLand) / 2);
            // Ein Umlauf: über dem Schiff senken und heben, zum Land fahren, dort senken und heben, zurück
            float u = t % 76, zs = p.ZSchiff, zl = p.ZLand, frei = m.Unter, tief = MathF.Max(16.6f, m.PortalU > 17 ? 16.6f : 16.0f), z, hoehe;
            static float G(float x) { x = Math.Clamp(x, 0, 1); return x * x * (3 - 2 * x); }
            if (p.Hoch) { z = 3 + 2.5f * MathF.Sin(t * 0.13f); hoehe = frei; }
            else if (u < 22) { z = zs; hoehe = Mathf.Lerp(frei, p.UeberSchiff, u < 11 ? G(u / 9) : 1 - G((u - 13) / 9)); }
            else if (u < 36) { z = Mathf.Lerp(zs, zl, G((u - 22) / 14)); hoehe = frei; }
            else if (u < 62) { z = zl; hoehe = Mathf.Lerp(frei, tief, u < 49 ? G((u - 36) / 11) : 1 - G((u - 51) / 11)); }
            else { z = Mathf.Lerp(zl, zs, G((u - 62) / 14)); hoehe = frei; }
            var ort = k.Koerper.Transform; k.Katze = ort * new Transform3D(Basis.Identity, new Vector3(0, m.Schiene, z));
            float weit = blick.Auge.DistanceTo(k.Katze.Origin);
            if (!blick.Sieht(k.Katze.Origin + Vector3.Down * 20, 38, weit < 500 ? 60 : 0)) continue;
            float pendel = 0.035f * MathF.Sin(t * 0.9f);
            var rahmen = k.Katze * new Transform3D(new Basis(Vector3.Up, 0.006f * MathF.Sin(t * 0.47f)), new Vector3(pendel * 0.5f, hoehe - m.Schiene, pendel));
            var (katze, greifer, seile) = _teile[m.Id]; float a = Massenstoffe.Packe(p.Farbe1), b = Massenstoffe.Packe(p.Farbe2), c = Massenstoffe.Packe(Farben.Weiss);
            katze.Zeige(k.Katze, weit, a, b, c); greifer.Zeige(rahmen, weit, a, b, c);
            if (!p.Hoch) _last.Zeige(rahmen * new Transform3D(Basis.Identity, new Vector3(0, -Containermodell.Hoch - 0.01f, 0)), weit, p.Lack.R, p.Lack.G, p.Lack.B, p.Lack.A);
            if (weit < 600) foreach (var (o, unten) in seile)
            {
                Vector3 oben = k.Katze * o, ende = rahmen * unten, d = oben - ende; float l = d.Length();
                _seil.Zeige(new Transform3D(new Basis(new Quaternion(Vector3.Up, d / l)) * Basis.FromScale(new Vector3(0.017f, l, 0.017f)), ende), weit, 0);
            }
            if (weit < 120) _fahrer.Zeige(k.Katze * new Transform3D(Basis.Identity, Bruecke.Sitz(m) - new Vector3(0, Mensch.Modell("mensch-sitzend-pult").Teile[0].Ort.Y, 0)), blick.Auge.DistanceTo(k.Katze * Bruecke.Sitz(m)), Massenstoffe.Packe(Mensch.Orange), Massenstoffe.Packe(Mensch.HelmGelb), Massenstoffe.Packe(Mensch.Haut[1]));
        }
        foreach (var s in _sorten) s.Schliesse();
    }

    public bool Sichtbar { set => _an.Visible = value; }
    public bool Schatten { set { foreach (var s in _sorten) s.Schatten = value; } }
}

/// <summary>Kran oder Schiff als drei Netze. Bis zur mittleren Grenze wirft die ferne Stufe den Schatten, wie in labor/modelle.</summary>
public static class Grosskoerper
{
    public static void Stelle(Node3D an, Mesh[] stufen, Mesh[] schrift, (float Nah, float Mittel) g, Color a, Color b, Color c)
    {
        void Neu(Mesh n, float von, float bis, GeometryInstance3D.ShadowCastingSetting schatten, bool fest)
        {
            if (n.GetSurfaceCount() == 0) return;
            var k = new MeshInstance3D { Mesh = n, VisibilityRangeBegin = von, VisibilityRangeEnd = bis, CastShadow = schatten, GIMode = fest ? GeometryInstance3D.GIModeEnum.Static : GeometryInstance3D.GIModeEnum.Disabled };
            int i = 1; foreach (var f in new[] { a, b, c }) k.SetInstanceShaderParameter($"farbe{i++}", new Vector3(f.R, f.G, f.B));
            an.AddChild(k);
        }
        Neu(stufen[0], 0, g.Nah, GeometryInstance3D.ShadowCastingSetting.Off, false); Neu(stufen[1], g.Nah, g.Mittel, GeometryInstance3D.ShadowCastingSetting.Off, false);
        Neu(stufen[2], g.Mittel, 0, GeometryInstance3D.ShadowCastingSetting.On, true); Neu(stufen[2], 0, g.Mittel, GeometryInstance3D.ShadowCastingSetting.ShadowsOnly, false);
        for (int s = 0; s < schrift.Length; s++) Neu(schrift[s], s == 0 ? 0 : g.Nah, s == 0 ? g.Nah : g.Mittel, GeometryInstance3D.ShadowCastingSetting.Off, false);
    }
}
