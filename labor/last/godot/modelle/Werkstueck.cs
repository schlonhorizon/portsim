using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

/// <summary>Woraus eine Fläche besteht. Der Shader „lack“ macht daraus Glanz, Kratzer und Schmutz.</summary>
public enum Stoff { Lack = 0, Stahl = 1, Gummi = 2, Leuchte = 3, Beton = 4, Kunststoff = 5, Warnstreifen = 6, Seil = 7, Spundwand = 8, Matt = 9 }

/// <summary>Alle Modelle kommen mit drei Materialien aus. Schriftzüge liegen auf einem eigenen Blatt und lassen sich weglassen oder tauschen.</summary>
public enum Blatt { Fest = 0, Glas = 1, Gitter = 2, Schrift = 3 }

/// <summary>
/// Baukasten für Modelle aus Code. Teile werden an der aktuellen Lage angesetzt und landen in höchstens vier Netzen.
/// Kanten bekommen eine Fase, deren Normalen in die Nachbarflächen auslaufen. So fangen sie Licht wie echtes Blech.
/// </summary>
public sealed class Werkstueck
{
    private sealed class Netzteil
    {
        public readonly List<Vector3> Punkte = new(), Normalen = new();
        public readonly List<Color> Farben = new();
        public readonly List<byte> Eigen = new();
        public readonly List<int> Ecken = new();
    }

    private readonly Netzteil[] _blaetter = { new(), new(), new(), new() };
    private Netzteil B => _blaetter[(int)Blatt];

    public Blatt Blatt { get; set; } = Blatt.Fest;
    public Color Farbe { get; set; } = Colors.White;
    public Stoff Stoff { get; set; } = Stoff.Lack;
    /// <summary>0 sauber, 1 stark verschmutzt.</summary>
    public float Schmutz { get; set; } = 0.25f;
    /// <summary>Bei Leuchten die Helligkeit, sonst frei.</summary>
    public float Extra { get; set; } = 1;
    public Transform3D Lage { get; set; } = Transform3D.Identity;

    /// <summary>Nur zum Nachmessen: wie viele Dreiecke eine Baugruppe kostet.</summary>
    public static readonly Dictionary<string, int> Zaehler = new();
    public void Miss(string was, Action tu) { int vor = Dreiecke; tu(); Zaehler[was] = Zaehler.GetValueOrDefault(was) + Dreiecke - vor; }

    public int Dreiecke => _blaetter.Sum(b => b.Ecken.Count / 3);

    // ---------------------------------------------------------------- Lage und Farbe

    private sealed class Zurueck(Action tu) : IDisposable { public void Dispose() => tu(); }

    public IDisposable Bei(Transform3D t)
    {
        var alt = Lage;
        Lage = alt * t;
        return new Zurueck(() => Lage = alt);
    }

    public IDisposable Bei(float x, float y, float z) => Bei(new Transform3D(Basis.Identity, new Vector3(x, y, z)));

    public IDisposable Aus(Color farbe, Stoff stoff = Stoff.Lack, float schmutz = 0.25f, float extra = 1, Blatt blatt = Blatt.Fest)
    {
        var alt = (Farbe, Stoff, Schmutz, Extra, Blatt);
        (Farbe, Stoff, Schmutz, Extra, Blatt) = (farbe, stoff, schmutz, extra, blatt);
        return new Zurueck(() => (Farbe, Stoff, Schmutz, Extra, Blatt) = alt);
    }

    // ---------------------------------------------------------------- Grundformen

    private int Punkt(Vector3 p, Vector3 n, float kante)
    {
        var b = B;
        b.Punkte.Add(Lage * p);
        b.Normalen.Add((Lage.Basis * n).Normalized());
        b.Farben.Add(Farbe);
        b.Eigen.Add((byte)Stoff);
        b.Eigen.Add((byte)(Mathf.Clamp(kante, 0, 1) * 255));
        b.Eigen.Add((byte)(Mathf.Clamp(Schmutz, 0, 1) * 255));
        b.Eigen.Add((byte)(Mathf.Clamp(Extra, 0, 1) * 255));
        return b.Punkte.Count - 1;
    }

    /// <summary>Dreht das Dreieck so, dass die Vorderseite zur Normalen zeigt. Damit ist die Reihenfolge der Punkte überall egal.</summary>
    private void Dreieck(int a, int b, int c)
    {
        var t = B;
        var flaeche = (t.Punkte[b] - t.Punkte[a]).Cross(t.Punkte[c] - t.Punkte[a]);
        if (flaeche.LengthSquared() < 1e-14f) return;
        if (flaeche.Dot(t.Normalen[a] + t.Normalen[b] + t.Normalen[c]) > 0) (b, c) = (c, b); // Godot: vorn ist im Uhrzeigersinn
        t.Ecken.Add(a); t.Ecken.Add(b); t.Ecken.Add(c);
    }

    public void Viereck(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd, float kante = 0)
    {
        int i = Punkt(a, na, kante), j = Punkt(b, nb, kante), k = Punkt(c, nc, kante), l = Punkt(d, nd, kante);
        Dreieck(i, j, k);
        Dreieck(i, k, l);
    }

    public void Viereck(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n, float kante = 0) => Viereck(a, b, c, d, n, n, n, n, kante);

    /// <summary>Eben, Normale aus den Punkten, zeigt vom Punkt „innen“ weg.</summary>
    public void Platte(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 innen, float kante = 0)
    {
        var n = (c - a).Cross(d - b).Normalized();
        if (n.Dot((a + b + c + d) / 4 - innen) < 0) n = -n;
        Viereck(a, b, c, d, n, kante);
    }

    /// <summary>
    /// Vereinfacht alles, was gerade gebaut wird: Fasen fallen weg, Rohre bekommen höchstens „Seiten“ Ecken, Teile unter „Kleinst“ Metern entstehen gar nicht.
    /// So kommen die Stufen 1 und 2 aus demselben Bauplan wie Stufe 0.
    /// </summary>
    public static (float Kleinst, int Seiten)? Grob;
    private bool Entfaellt(float groesse) => Grob is { } g && groesse < (Stoff == Stoff.Leuchte ? g.Kleinst * 0.6f : g.Kleinst);

    /// <summary>Quader um die Mitte, mit Fase. Die Form lässt sich beim Setzen jedes Punktes noch verziehen.</summary>
    public void Quader(Vector3 mitte, Vector3 groesse, float fase = 0.01f, Func<Vector3, Vector3>? form = null)
    {
        if (Entfaellt(Mathf.Max(groesse.X, Mathf.Max(groesse.Y, groesse.Z)))) return;
        if (Grob != null) fase = 0;
        var h = groesse / 2;
        float f = Mathf.Min(fase, 0.45f * Mathf.Min(groesse.X, Mathf.Min(groesse.Y, groesse.Z)));
        Vector3 Ort(int s, int achse)
        {
            var p = Vector3.Zero;
            for (int a = 0; a < 3; a++) p[a] = ((s >> a & 1) == 1 ? 1 : -1) * (a == achse ? h[a] : h[a] - f);
            return mitte + (form == null ? p : form(p));
        }
        Vector3 Richtung(int s, int achse) { var n = Vector3.Zero; n[achse] = (s >> achse & 1) == 1 ? 1 : -1; return n; }

        for (int a = 0; a < 3; a++)
        {
            int u = (a + 1) % 3, v = (a + 2) % 3;
            for (int seite = 0; seite < 2; seite++)
            {
                int s = seite << a;
                int s1 = s, s2 = s | 1 << u, s3 = s | 1 << u | 1 << v, s4 = s | 1 << v;
                if (Blechachse(groesse, u, v) is var (quer, code) && code >= 0)
                {
                    Vector3 p1 = Ort(s1, a), p2 = Ort(s2, a), p3 = Ort(s3, a), p4 = Ort(s4, a), n = Richtung(s, a);
                    if (form != null) { n = (p3 - p1).Cross(p4 - p2).Normalized(); if (n.Dot((p1 + p2 + p3 + p4) / 4 - mitte) < 0) n = -n; }
                    int P(Vector3 p, int e) { Extra = code + ((e >> quer & 1) == 1 ? 0.28f : 0); int i = Punkt(p, n, 0); Extra = 1; return i; }
                    int i1 = P(p1, s1), i2 = P(p2, s2), i3 = P(p3, s3), i4 = P(p4, s4);
                    Dreieck(i1, i2, i3); Dreieck(i1, i3, i4);
                }
                else if (form == null) Viereck(Ort(s1, a), Ort(s2, a), Ort(s3, a), Ort(s4, a), Richtung(s, a));
                else Platte(Ort(s1, a), Ort(s2, a), Ort(s3, a), Ort(s4, a), mitte);
            }
            if (f <= 0.0005f) continue;
            // Kanten entlang der Achse a
            for (int k = 0; k < 4; k++)
            {
                int s = (k & 1) << u | (k >> 1) << v;
                int e = s | 1 << a;
                Viereck(Ort(s, u), Ort(e, u), Ort(e, v), Ort(s, v), Richtung(s, u), Richtung(s, u), Richtung(s, v), Richtung(s, v), 1);
            }
        }
        if (f <= 0.0005f) return;
        for (int s = 0; s < 8; s++)
            Dreieck(Punkt(Ort(s, 0), Richtung(s, 0), 1), Punkt(Ort(s, 1), Richtung(s, 1), 1), Punkt(Ort(s, 2), Richtung(s, 2), 1));
    }

    /// <summary>
    /// Große lackierte Bleche sagen dem Shader im Wert „Extra“, wie sie liegen: 0,02 / 0,34 / 0,66 heißt lang in x / y / z, dazu 0 bis 0,28 für die Lage quer über das Blech.
    /// Daraus zeichnet der Kranlack Schweißnähte, Steifen und Rostfahnen. 1 heißt: kein großes Blech.
    /// </summary>
    private (int Quer, float Code) Blechachse(Vector3 g, int u, int v)
    {
        if (Stoff != Stoff.Lack || Extra != 1 || Blatt != Blatt.Fest) return (0, -1);
        int lang = g[u] > g[v] ? u : v, quer = lang == u ? v : u;
        if (g[lang] < 2.4f || g[quer] < 0.4f) return (0, -1);
        var r = (lang == 0 ? Lage.Basis.X : lang == 1 ? Lage.Basis.Y : Lage.Basis.Z).Normalized();
        for (int i = 0; i < 3; i++) if (Mathf.Abs(r[i]) > 0.97f) return (quer, 0.02f + 0.32f * i);
        return (0, -1);
    }

    public void Quader(float x0, float x1, float y0, float y1, float z0, float z1, float fase = 0.01f) =>
        Quader(new Vector3((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2), new Vector3(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0), Mathf.Abs(z1 - z0)), fase);

    /// <summary>Lage für ein Teil von a nach b: z läuft entlang, y zeigt möglichst nach „oben“. Der Ursprung liegt in der Mitte.</summary>
    public static Transform3D Zwischen(Vector3 a, Vector3 b, Vector3? oben = null)
    {
        var z = (b - a).Normalized();
        var o = oben ?? Vector3.Up;
        if (Mathf.Abs(z.Dot(o.Normalized())) > 0.995f) o = Mathf.Abs(z.X) > 0.9f ? Vector3.Up : Vector3.Right;
        var x = o.Cross(z).Normalized();
        return new Transform3D(new Basis(x, z.Cross(x), z), (a + b) / 2);
    }

    /// <summary>Kastenträger von a nach b, am Ende auf Wunsch schmaler.</summary>
    public void Traeger(Vector3 a, Vector3 b, float breite, float hoehe, float fase = 0.02f, Vector3? oben = null, float endeBreite = 0, float endeHoehe = 0)
    {
        float l = a.DistanceTo(b);
        using var _ = Bei(Zwischen(a, b, oben));
        if (endeBreite <= 0 && endeHoehe <= 0) { Quader(Vector3.Zero, new Vector3(breite, hoehe, l), fase); return; }
        float eb = (endeBreite <= 0 ? breite : endeBreite) / breite, eh = (endeHoehe <= 0 ? hoehe : endeHoehe) / hoehe;
        Quader(Vector3.Zero, new Vector3(breite, hoehe, l), fase, p => new Vector3(p.X * Mathf.Lerp(1, eb, p.Z / l + 0.5f), p.Y * Mathf.Lerp(1, eh, p.Z / l + 0.5f), p.Z));
    }

    /// <summary>Doppel-T-Träger.</summary>
    public void DoppelT(Vector3 a, Vector3 b, float breite, float hoehe, float dicke, Vector3? oben = null)
    {
        float l = a.DistanceTo(b);
        using var _ = Bei(Zwischen(a, b, oben));
        Quader(new Vector3(0, hoehe / 2 - dicke / 2, 0), new Vector3(breite, dicke, l), dicke * 0.2f);
        Quader(new Vector3(0, -hoehe / 2 + dicke / 2, 0), new Vector3(breite, dicke, l), dicke * 0.2f);
        Quader(Vector3.Zero, new Vector3(dicke * 0.7f, hoehe - dicke * 2, l), 0);
    }

    /// <summary>Rundes Rohr oder Kegel von a nach b.</summary>
    public void Rohr(Vector3 a, Vector3 b, float radius, int seiten = 8, float endRadius = -1, bool deckel = true, float fase = 0)
    {
        float r2 = endRadius < 0 ? radius : endRadius, l = a.DistanceTo(b);
        if (l < 1e-5f || Entfaellt(Mathf.Max(l, radius * 2))) return;
        if (Grob is { } g) { fase = 0; seiten = Math.Min(seiten, radius > 0.6f ? g.Seiten * 2 : g.Seiten); if (radius < g.Kleinst * 0.12f) deckel = false; }
        using var _ = Bei(Zwischen(a, b));
        float steigung = (radius - r2) / l;
        for (int i = 0; i < seiten; i++)
        {
            float w1 = Mathf.Tau * i / seiten, w2 = Mathf.Tau * (i + 1) / seiten;
            var d1 = new Vector3(Mathf.Cos(w1), Mathf.Sin(w1), 0);
            var d2 = new Vector3(Mathf.Cos(w2), Mathf.Sin(w2), 0);
            var n1 = (d1 + Vector3.Back * steigung).Normalized();
            var n2 = (d2 + Vector3.Back * steigung).Normalized();
            var u = Vector3.Back * (-l / 2);
            var o = Vector3.Back * (l / 2);
            var f = Vector3.Back * fase;
            Viereck(u + f + d1 * radius, u + f + d2 * radius, o - f + d2 * r2, o - f + d1 * r2, n1, n2, n2, n1);
            if (fase > 0)
            {
                Viereck(u + f + d1 * radius, u + f + d2 * radius, u + d2 * (radius - fase), u + d1 * (radius - fase), n1, n2, Vector3.Forward, Vector3.Forward, 1);
                Viereck(o - f + d1 * r2, o - f + d2 * r2, o + d2 * (r2 - fase), o + d1 * (r2 - fase), n1, n2, Vector3.Back, Vector3.Back, 1);
            }
            if (!deckel) continue;
            Dreieck(Punkt(u, Vector3.Forward, 0), Punkt(u + d1 * (radius - fase), Vector3.Forward, 0), Punkt(u + d2 * (radius - fase), Vector3.Forward, 0));
            Dreieck(Punkt(o, Vector3.Back, 0), Punkt(o + d1 * (r2 - fase), Vector3.Back, 0), Punkt(o + d2 * (r2 - fase), Vector3.Back, 0));
        }
    }

    /// <summary>Drehteil um die y-Achse aus einem Profil (Radius, Höhe). Zwischen fast gleich gerichteten Stücken läuft das Licht weich weiter.</summary>
    public void Drehteil(IReadOnlyList<Vector2> profil, int seiten = 24, float weichGrad = 35, float kante = 0)
    {
        int n = profil.Count - 1;
        var normalen = new Vector2[n];
        for (int i = 0; i < n; i++) { var d = profil[i + 1] - profil[i]; normalen[i] = new Vector2(d.Y, -d.X).Normalized(); }
        float grenze = Mathf.Cos(Mathf.DegToRad(weichGrad));
        for (int i = 0; i < n; i++)
        {
            var n1 = i > 0 && normalen[i].Dot(normalen[i - 1]) > grenze ? (normalen[i] + normalen[i - 1]).Normalized() : normalen[i];
            var n2 = i < n - 1 && normalen[i].Dot(normalen[i + 1]) > grenze ? (normalen[i] + normalen[i + 1]).Normalized() : normalen[i];
            for (int s = 0; s < seiten; s++)
            {
                float w1 = Mathf.Tau * s / seiten, w2 = Mathf.Tau * (s + 1) / seiten;
                Vector3 Dreh(Vector2 p, float w) => new(p.X * Mathf.Cos(w), p.Y, p.X * Mathf.Sin(w));
                Viereck(Dreh(profil[i], w1), Dreh(profil[i], w2), Dreh(profil[i + 1], w2), Dreh(profil[i + 1], w1), Dreh(n1, w1), Dreh(n1, w2), Dreh(n2, w2), Dreh(n2, w1), kante);
            }
        }
    }

    /// <summary>Flacher Ring um die z-Achse, zum Beispiel aufgewickeltes Kabel.</summary>
    public void Drehteil2(Vector3 mitte, float innen, float aussen, float halb, int seiten)
    {
        using var _ = Bei(new Transform3D(new Basis(Vector3.Right, Mathf.Pi / 2), mitte));
        Drehteil(new Vector2[] { new(innen, -halb), new(aussen, -halb), new(aussen, halb), new(innen, halb), new(innen, -halb) }, seiten, 20);
    }

    /// <summary>Fläche aus einem Umriss in x und y, entlang z ausgezogen, mit Fase an beiden Stirnseiten.</summary>
    public void Prisma(Vector2[] umriss, float z0, float z1, float fase = 0.01f, Transform3D? lage = null)
    {
        if (Grob != null) fase = 0;
        using var gesetzt = Bei(lage ?? Transform3D.Identity);
        int n = umriss.Length;
        float flaeche = 0;
        for (int i = 0; i < n; i++) flaeche += umriss[i].Cross(umriss[(i + 1) % n]);
        if (flaeche < 0) umriss = umriss.Reverse().ToArray();
        Vector2 Aussen(int i) { var d = (umriss[(i + 1) % n] - umriss[(i + n) % n]).Normalized(); return new Vector2(d.Y, -d.X); }
        var innen = new Vector2[n];
        for (int i = 0; i < n; i++)
        {
            Vector2 a = Aussen((i + n - 1) % n), b = Aussen(i);
            var m = (a + b).Normalized();
            innen[i] = umriss[i] - m * (fase / Mathf.Max(0.35f, m.Dot(b)));
        }
        static Vector3 V(Vector2 p, float z) => new(p.X, p.Y, z);
        for (int i = 0; i < n; i++)
        {
            int j = (i + 1) % n;
            var na = Aussen(i);
            var seite = new Vector3(na.X, na.Y, 0);
            Viereck(V(umriss[i], z0 + fase), V(umriss[j], z0 + fase), V(umriss[j], z1 - fase), V(umriss[i], z1 - fase), seite);
            if (fase <= 0) continue;
            Viereck(V(umriss[i], z0 + fase), V(umriss[j], z0 + fase), V(innen[j], z0), V(innen[i], z0), seite, seite, Vector3.Forward, Vector3.Forward, 1);
            Viereck(V(umriss[i], z1 - fase), V(umriss[j], z1 - fase), V(innen[j], z1), V(innen[i], z1), seite, seite, Vector3.Back, Vector3.Back, 1);
        }
        int[] ecken = Geometry2D.TriangulatePolygon(innen);
        if (ecken.Length == 0) throw new InvalidOperationException("Umriss lässt sich nicht füllen.");
        for (int i = 0; i < ecken.Length; i += 3)
        {
            Dreieck(Punkt(V(innen[ecken[i]], z0), Vector3.Forward, 0), Punkt(V(innen[ecken[i + 1]], z0), Vector3.Forward, 0), Punkt(V(innen[ecken[i + 2]], z0), Vector3.Forward, 0));
            Dreieck(Punkt(V(innen[ecken[i]], z1), Vector3.Back, 0), Punkt(V(innen[ecken[i + 1]], z1), Vector3.Back, 0), Punkt(V(innen[ecken[i + 2]], z1), Vector3.Back, 0));
        }
    }

    /// <summary>Schlauch, Kabel oder gebogenes Rohr durch mehrere Punkte.</summary>
    public void Leitung(IReadOnlyList<Vector3> weg, float radius, int seiten = 6)
    {
        if (Grob is { } g)
        {
            if (radius < g.Kleinst * 0.12f) return;
            seiten = Math.Min(seiten, 3);
            if (weg.Count > 9) weg = Enumerable.Range(0, 9).Select(i => weg[i * (weg.Count - 1) / 8]).ToList();
        }
        int n = weg.Count;
        var ringe = new Vector3[n][];
        var richtungen = new Vector3[n][];
        var quer = Vector3.Zero;
        for (int i = 0; i < n; i++)
        {
            var t = (weg[Math.Min(i + 1, n - 1)] - weg[Math.Max(i - 1, 0)]).Normalized();
            if (i == 0) quer = (Mathf.Abs(t.Y) > 0.9f ? Vector3.Right : Vector3.Up).Cross(t).Normalized();
            quer = (quer - t * quer.Dot(t)).Normalized();
            var hoch = t.Cross(quer);
            ringe[i] = new Vector3[seiten];
            richtungen[i] = new Vector3[seiten];
            for (int s = 0; s < seiten; s++)
            {
                float w = Mathf.Tau * s / seiten;
                richtungen[i][s] = quer * Mathf.Cos(w) + hoch * Mathf.Sin(w);
                ringe[i][s] = weg[i] + richtungen[i][s] * radius;
            }
        }
        for (int i = 0; i < n - 1; i++)
            for (int s = 0; s < seiten; s++)
            {
                int t = (s + 1) % seiten;
                Viereck(ringe[i][s], ringe[i][t], ringe[i + 1][t], ringe[i + 1][s], richtungen[i][s], richtungen[i][t], richtungen[i + 1][t], richtungen[i + 1][s]);
            }
    }

    // ---------------------------------------------------------------- Häufige Bauteile

    /// <summary>Geländer mit Holm, Knieleiste und Fußblech entlang eines Weges in Laufhöhe.</summary>
    public void Gelaender(IReadOnlyList<Vector3> weg, float hoehe = 1.1f, float abstand = 1.5f, float r = 0.022f, bool fussblech = true, int seiten = 6)
    {
        for (int i = 0; i < weg.Count - 1; i++)
        {
            Vector3 a = weg[i], b = weg[i + 1];
            float l = a.DistanceTo(b);
            if (l < 0.05f) continue;
            Rohr(a + Vector3.Up * hoehe, b + Vector3.Up * hoehe, r, seiten, deckel: false);
            Rohr(a + Vector3.Up * hoehe * 0.52f, b + Vector3.Up * hoehe * 0.52f, r * 0.75f, Math.Max(4, seiten - 1), deckel: false);
            if (fussblech) Traeger(a + Vector3.Up * 0.07f, b + Vector3.Up * 0.07f, 0.008f, 0.12f, 0);
            int n = Math.Max(1, Mathf.RoundToInt(l / abstand));
            for (int k = i == 0 ? 0 : 1; k <= n; k++) { var p = a.Lerp(b, (float)k / n); Rohr(p, p + Vector3.Up * hoehe, r, seiten, deckel: false); }
        }
    }

    /// <summary>Gitterrost, durch den man hindurchsieht, mit Randwinkel.</summary>
    public void Rost(Vector3 a, Vector3 b, float breite, Color rahmen, Vector3? oben = null)
    {
        float l = a.DistanceTo(b);
        using var _ = Bei(Zwischen(a, b, oben));
        using (Aus(new Color(0.46f, 0.48f, 0.49f), Stoff.Stahl, 0.3f, 1, Blatt.Gitter))
        {
            Viereck(new(-breite / 2, 0, -l / 2), new(breite / 2, 0, -l / 2), new(breite / 2, 0, l / 2), new(-breite / 2, 0, l / 2), Vector3.Up);
        }
        using (Aus(rahmen, Stoff, Schmutz))
            foreach (int s in new[] { -1, 1 }) Quader(new Vector3(s * breite / 2, -0.03f, 0), new Vector3(0.03f, 0.08f, l), 0);
    }

    /// <summary>Treppenlauf mit Wangen, Stufen und zwei Geländern.</summary>
    public void Treppe(Vector3 unten, Vector3 oben, float breite, Color farbe, float schritt = 0.21f, bool gelaender = true)
    {
        var lauf = oben - unten;
        var flach = new Vector3(lauf.X, 0, lauf.Z).Normalized();
        var quer = Vector3.Up.Cross(flach);
        using var _ = Aus(farbe, Stoff.Lack, 0.3f);
        foreach (int s in new[] { -1, 1 })
        {
            var v = quer * (s * breite / 2);
            Traeger(unten + v, oben + v, 0.03f, 0.22f, 0.004f);
            if (gelaender)
            {
                Rohr(unten + v + Vector3.Up * 1.0f, oben + v + Vector3.Up * 1.0f, 0.02f, 6, deckel: false);
                Rohr(unten + v + Vector3.Up * 0.52f, oben + v + Vector3.Up * 0.52f, 0.015f, 5, deckel: false);
                for (int k = 0; k <= 3; k++) { var p = unten.Lerp(oben, k / 3f) + v; Rohr(p, p + Vector3.Up * 1.0f, 0.02f, 6, deckel: false); }
            }
        }
        int n = Mathf.Max(2, Mathf.RoundToInt(lauf.Y / schritt));
        using var stufe = Aus(new Color(0.46f, 0.48f, 0.49f), Stoff.Stahl, 0.3f);
        for (int i = 1; i < n; i++)
        {
            using var hier = Bei(Zwischen(unten.Lerp(oben, (float)i / n) - quer * (breite / 2 - 0.02f), unten.Lerp(oben, (float)i / n) + quer * (breite / 2 - 0.02f)));
            Quader(Vector3.Zero, new Vector3(0.24f, 0.03f, breite - 0.04f), 0);
        }
    }

    /// <summary>Senkrechte Leiter mit Rückenschutz.</summary>
    public void Leiter(Vector3 unten, float hoehe, Vector3 nachVorn, float breite = 0.45f, bool korb = false)
    {
        var quer = Vector3.Up.Cross(nachVorn).Normalized();
        foreach (int s in new[] { -1, 1 }) Traeger(unten + quer * (s * breite / 2), unten + quer * (s * breite / 2) + Vector3.Up * hoehe, 0.05f, 0.02f, 0.003f, nachVorn);
        for (float y = 0.3f; y < hoehe - 0.1f; y += 0.28f) Rohr(unten + quer * (-breite / 2) + Vector3.Up * y, unten + quer * (breite / 2) + Vector3.Up * y, 0.013f, 5, deckel: false);
        if (!korb) return;
        for (float y = 2.3f; y < hoehe; y += 0.9f)
        {
            var bogen = Enumerable.Range(0, 9).Select(i => { float w = Mathf.Pi * i / 8; return unten + Vector3.Up * y + quer * (Mathf.Cos(w) * 0.36f) + nachVorn * (0.05f + Mathf.Sin(w) * 0.65f); }).ToList();
            Leitung(bogen, 0.016f, 4);
        }
        for (int i = 1; i < 8; i += 2)
        {
            float w = Mathf.Pi * i / 8;
            var v = quer * (Mathf.Cos(w) * 0.36f) + nachVorn * (0.05f + Mathf.Sin(w) * 0.65f);
            Rohr(unten + v + Vector3.Up * 2.3f, unten + v + Vector3.Up * hoehe, 0.012f, 4, deckel: false);
        }
    }

    /// <summary>Kreis aus Schrauben auf einer Fläche.</summary>
    public void Schraubenkranz(Vector3 mitte, Vector3 achse, float radius, int anzahl, float kopf = 0.018f)
    {
        var z = achse.Normalized();
        var x = (Mathf.Abs(z.Y) > 0.9f ? Vector3.Right : Vector3.Up).Cross(z).Normalized();
        var y = z.Cross(x);
        for (int i = 0; i < anzahl; i++)
        {
            float w = Mathf.Tau * i / anzahl;
            var p = mitte + (x * Mathf.Cos(w) + y * Mathf.Sin(w)) * radius;
            Rohr(p, p + z * kopf, kopf, 6);
        }
    }

    /// <summary>Scheinwerfer: Gehäuse und leuchtende Scheibe. „nach“ zeigt in Leuchtrichtung.</summary>
    public void Scheinwerfer(Vector3 ort, Vector3 nach, float breite, float hoehe, Color licht, float staerke = 1)
    {
        using var _ = Bei(Zwischen(ort - nach.Normalized() * 0.06f, ort + nach.Normalized() * 0.06f));
        using (Aus(new Color(0.16f, 0.17f, 0.18f), Stoff.Matt)) Quader(Vector3.Zero, new Vector3(breite, hoehe, 0.12f), 0.012f);
        using (Aus(licht, Stoff.Leuchte, 0, staerke)) Quader(new Vector3(0, 0, 0.056f), new Vector3(breite * 0.86f, hoehe * 0.8f, 0.02f), 0.003f);
    }

    /// <summary>Flache Schrift aus echter Geometrie. Liegt in x und y der angegebenen Lage und zeigt nach +z.</summary>
    public void Schrift(string text, Transform3D lage, float hoehe, Color farbe, HorizontalAlignment ausrichtung = HorizontalAlignment.Center)
    {
        var netz = new TextMesh { Text = text, FontSize = 64, PixelSize = hoehe / 46f, Depth = 0, HorizontalAlignment = ausrichtung, VerticalAlignment = VerticalAlignment.Center, CurveStep = 4 };
        if (netz.GetSurfaceCount() == 0) return;
        var a = netz.SurfaceGetArrays(0);
        var punkte = a[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        int[] ecken = a[(int)Mesh.ArrayType.Index].AsInt32Array();
        using var _ = Bei(lage);
        using var __ = Aus(farbe, Stoff.Matt, 0.2f, 1, Blatt.Schrift);
        int ab = B.Punkte.Count;
        foreach (var p in punkte) Punkt(new Vector3(p.X, p.Y, 0), Vector3.Back, 0);
        if (ecken.Length > 0) for (int i = 0; i < ecken.Length; i += 3) Dreieck(ab + ecken[i], ab + ecken[i + 1], ab + ecken[i + 2]);
        else for (int i = 0; i < punkte.Length; i += 3) Dreieck(ab + i, ab + i + 1, ab + i + 2);
    }

    /// <summary>Rückt alle Punkte zurecht, um ein Modell auf belegte Maße zu bringen. Nur für kleine Änderungen, die Normalen bleiben.</summary>
    public Werkstueck Ruecke(Func<Vector3, Vector3> wohin)
    {
        foreach (var b in _blaetter) for (int i = 0; i < b.Punkte.Count; i++) b.Punkte[i] = wohin(b.Punkte[i]);
        return this;
    }

    /// <summary>Stückweise gerade Zuordnung alt nach neu, außerhalb läuft sie gerade weiter.</summary>
    public static float Stufe(float x, params (float Alt, float Neu)[] p)
    {
        int i = 0; while (i < p.Length - 2 && x > p[i + 1].Alt) i++;
        return p[i].Neu + (x - p[i].Alt) * (p[i + 1].Neu - p[i].Neu) / (p[i + 1].Alt - p[i].Alt);
    }

    /// <summary>Setzt ein fertiges Teil an eine andere Stelle, auch gespiegelt.</summary>
    public void Setze(Werkstueck teil, Transform3D t)
    {
        var lage = Lage * t;
        bool gespiegelt = lage.Basis.Determinant() < 0;
        var fuerNormalen = lage.Basis.Inverse().Transposed();
        for (int b = 0; b < 4; b++)
        {
            Netzteil ziel = _blaetter[b], q = teil._blaetter[b];
            int ab = ziel.Punkte.Count;
            foreach (var p in q.Punkte) ziel.Punkte.Add(lage * p);
            foreach (var n in q.Normalen) ziel.Normalen.Add((fuerNormalen * n).Normalized());
            ziel.Farben.AddRange(q.Farben);
            ziel.Eigen.AddRange(q.Eigen);
            for (int i = 0; i < q.Ecken.Count; i += 3)
            {
                ziel.Ecken.Add(ab + q.Ecken[i]);
                ziel.Ecken.Add(ab + q.Ecken[i + (gespiegelt ? 2 : 1)]);
                ziel.Ecken.Add(ab + q.Ecken[i + (gespiegelt ? 1 : 2)]);
            }
        }
    }

    public void Setze(Werkstueck teil, float x, float y, float z) => Setze(teil, new Transform3D(Basis.Identity, new Vector3(x, y, z)));

    // ---------------------------------------------------------------- Ausgabe

    /// <summary>Grundfarbe, die sich je Modell umstellen lässt. Der Wahlwert steckt im vierten Farbwert: 1 fest, 0,75 / 0,5 / 0,25 = Farbe 1 / 2 / 3.</summary>
    public static Color Wahl(int nummer, float hell = 1) => new(hell, hell, hell, 1 - nummer * 0.25f);

    public bool Hat(Blatt b) => _blaetter[(int)b].Ecken.Count > 0;

    public (List<Vector3> Punkte, List<Vector3> Normalen, List<Color> Farben, List<byte> Eigen, List<int> Ecken) Daten(Blatt b)
    {
        var q = _blaetter[(int)b];
        return (q.Punkte, q.Normalen, q.Farben, q.Eigen, q.Ecken);
    }

    /// <summary>Glatte Fläche aus einem Raster von Punkten. „innen“ sagt, wo hinten ist. Knicke über „weich“ Grad bleiben hart.</summary>
    public void Gewebe(Vector3[,] p, Func<Vector3, Vector3> innen, bool weich = true)
    {
        int n = p.GetLength(0), m = p.GetLength(1);
        var flaeche = new Vector3[n - 1, m - 1];
        for (int i = 0; i < n - 1; i++)
            for (int j = 0; j < m - 1; j++)
            {
                var k = (p[i + 1, j + 1] - p[i, j]).Cross(p[i, j + 1] - p[i + 1, j]);
                var mitte = (p[i, j] + p[i + 1, j] + p[i, j + 1] + p[i + 1, j + 1]) / 4;
                flaeche[i, j] = k.Dot(mitte - innen(mitte)) < 0 ? -k : k;
            }
        Vector3 N(int i, int j, int fi, int fj)
        {
            var hier = flaeche[fi, fj].Normalized();
            if (!weich) return hier;
            var summe = Vector3.Zero;
            for (int a = i - 1; a <= i; a++) for (int b = j - 1; b <= j; b++)
                if (a >= 0 && b >= 0 && a < n - 1 && b < m - 1 && flaeche[a, b].LengthSquared() > 1e-16f && flaeche[a, b].Normalized().Dot(hier) > 0.75f) summe += flaeche[a, b];
            return summe.LengthSquared() > 0 ? summe.Normalized() : hier;
        }
        for (int i = 0; i < n - 1; i++)
            for (int j = 0; j < m - 1; j++)
                if (flaeche[i, j].LengthSquared() > 1e-14f)
                    Viereck(p[i, j], p[i + 1, j], p[i + 1, j + 1], p[i, j + 1], N(i, j, i, j), N(i + 1, j, i, j), N(i + 1, j + 1, i, j), N(i, j + 1, i, j));
    }

    /// <summary>Freies Dreiecksnetz mit fertigen Normalen, für die Körper der Menschen.</summary>
    public void Netzstueck(IReadOnlyList<Vector3> punkte, IReadOnlyList<Vector3> normalen, IReadOnlyList<int> ecken)
    {
        int ab = B.Punkte.Count;
        for (int i = 0; i < punkte.Count; i++) Punkt(punkte[i], normalen[i], 0);
        for (int i = 0; i < ecken.Count; i += 3) Dreieck(ab + ecken[i], ab + ecken[i + 1], ab + ecken[i + 2]);
    }

    public void Verbinde(Action<Vector3, Vector3, Vector3> je)
    {
        foreach (var q in _blaetter) for (int i = 0; i < q.Ecken.Count; i += 3) je(q.Punkte[q.Ecken[i]], q.Punkte[q.Ecken[i + 1]], q.Punkte[q.Ecken[i + 2]]);
    }

    /// <summary>Nur das Blatt mit den Schriftzügen.</summary>
    public ArrayMesh Schriftnetz(Material stoff) => Netz(3, 4, stoff);

    /// <param name="stoffe">Materialien in der Reihenfolge von <see cref="Modelle.Blatt"/>. Bei nur einem gilt es für alles, auch für Schrift.</param>
    public ArrayMesh Netz(params Material[] stoffe) => stoffe.Length == 1 ? Netz(0, 4, stoffe[0], stoffe[0], stoffe[0], stoffe[0]) : Netz(0, stoffe.Length, stoffe);

    private ArrayMesh Netz(int von, int bis, params Material[] stoffe)
    {
        var netz = new ArrayMesh();
        for (int b = von; b < bis; b++)
        {
            var q = _blaetter[b];
            if (q.Ecken.Count == 0) continue;
            var a = new Godot.Collections.Array();
            a.Resize((int)Mesh.ArrayType.Max);
            a[(int)Mesh.ArrayType.Vertex] = q.Punkte.ToArray();
            a[(int)Mesh.ArrayType.Normal] = q.Normalen.ToArray();
            a[(int)Mesh.ArrayType.Color] = q.Farben.ToArray();
            a[(int)Mesh.ArrayType.Custom0] = q.Eigen.ToArray();
            a[(int)Mesh.ArrayType.Index] = q.Ecken.ToArray();
            netz.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, a, flags: (Mesh.ArrayFormat)((long)Mesh.ArrayCustomFormat.Rgba8Unorm << (int)Mesh.ArrayFormat.FormatCustom0Shift));
            netz.SurfaceSetMaterial(netz.GetSurfaceCount() - 1, stoffe[b - von]);
        }
        return netz;
    }
}
