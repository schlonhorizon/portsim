using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Portsim.Modelle;

public enum Bauart { Fachwerk, Doppelkasten, Einkasten }

/// <summary>Eine Strebe der Abspannung: Abstand vom Gelenk, seitlicher Versatz, Längen beider Glieder.</summary>
public sealed record Strebe(string Name, float Ort, float Versatz, float L1, float L2, float Abstand);

/// <summary>
/// Maße einer Containerbrücke nach R23, Abschnitt 4. x läuft an der Schiene entlang, +z zeigt zum Wasser, Ursprung am Boden mitten zwischen den Schienen.
/// Die Auslage zählt ab der wasserseitigen Schiene.
/// </summary>
public sealed class Kranmass
{
    public const float HalbSpur = Mass.Spur / 2, HalbBreite = 13.5f, GelenkZ = HalbSpur + 2.6f, Haken = 0.62f;

    public required string Id, Name;
    public required Bauart Art;
    public required float Auslage, Unter, Hoch0, Hoch1, Rueck;      // Auslage, Höhe unter dem Greifrahmen, Höhe flach und hochgeklappt, Rückausleger
    public required float RadX, SockelU, SockelO, PortalU, PortalO, Kopf, BeinX, BeinZ;
    public required float Schiene, TraegerU, TraegerO, TraegerX, GelenkY, SpitzeY, SpitzeX;
    public required (string, float, float)[] Halt;                  // Name, Abstand vom Gelenk, Versatz in x
    public required int Raeder;                                     // je Ecke
    public float SpitzeZ => HalbSpur + 0.2f;
    public float Ausleger => Auslage + HalbSpur + 2.2f - GelenkZ;
    public float Hinten => -(HalbSpur + Rueck + 3.0f);
    /// <summary>Oberkante des Auslegers über dem Gelenk.</summary>
    public float Oben => TraegerO - GelenkY;
    public Vector3 Gelenk => new(0, GelenkY, GelenkZ);
    public float Seilrolle => Ausleger * 0.66f;

    public static readonly Kranmass Klein = new()
    {
        Id = "containerbruecke-40", Name = "Containerbrücke klein, 40 m", Art = Bauart.Fachwerk, Auslage = 40, Unter = 30, Hoch0 = 50, Hoch1 = 75, Rueck = 10,
        RadX = 9.0f, SockelU = 2.35f, SockelO = 3.55f, PortalU = 12.6f, PortalO = 13.9f, Kopf = 37.6f, BeinX = 1.05f, BeinZ = 1.25f,
        Schiene = 33.4f, TraegerU = 33.25f, TraegerO = 35.75f, TraegerX = 3.1f, GelenkY = 35.6f, SpitzeY = 47.7f, SpitzeX = 4.3f, Halt = new[] { ("strebe", 27.5f, 0f) }, Raeder = 4,
    };
    public static readonly Kranmass Mittel = new()
    {
        Id = "containerbruecke-55", Name = "Containerbrücke mittel, 55 m", Art = Bauart.Doppelkasten, Auslage = 55, Unter = 40, Hoch0 = 70, Hoch1 = 100, Rueck = 15,
        RadX = 9.1f, SockelU = 3.3f, SockelO = 4.9f, PortalU = 14.6f, PortalO = 16.6f, Kopf = 48.0f, BeinX = 1.5f, BeinZ = 1.9f,
        Schiene = 43.66f, TraegerU = 43.35f, TraegerO = 45.45f, TraegerX = 3.5f, GelenkY = 45.3f, SpitzeY = 66.6f, SpitzeX = 4.9f, Halt = new[] { ("strebe_innen", 22f, -0.24f), ("strebe_aussen", 47f, 0.24f) }, Raeder = 8,
    };
    public static readonly Kranmass Gross = new()
    {
        Id = "containerbruecke-70", Name = "Containerbrücke groß, 70 m", Art = Bauart.Einkasten, Auslage = 70, Unter = 52, Hoch0 = 85, Hoch1 = 130, Rueck = 22,
        RadX = 9.25f, SockelU = 3.6f, SockelO = 5.7f, PortalU = 17.4f, PortalO = 20.0f, Kopf = 63.0f, BeinX = 2.0f, BeinZ = 2.7f,
        Schiene = 55.7f, TraegerU = 56.3f, TraegerO = 59.75f, TraegerX = 1.75f, GelenkY = 59.6f, SpitzeY = 80.8f, SpitzeX = 3.5f, Halt = new[] { ("strebe_innen", 27f, -0.24f), ("strebe_aussen", 59f, 0.24f) }, Raeder = 8,
    };
    public static readonly Kranmass[] Alle = { Klein, Mittel, Gross };

    // ---------------------------------------------------------------- Klappen, alles in der Ebene (y, z)

    /// <summary>Bolzen oben am Bock. Er sitzt vor dem Querbalken, damit die Streben frei nach unten hängen können.</summary>
    public Vector3 Bolzen => new(0, SpitzeY + 0.25f, SpitzeZ + 1.05f);
    public Vector3 Unten(float ort, float winkel) => Gelenk + new Basis(Vector3.Right, -winkel) * new Vector3(0, Oben + Haken, ort);

    /// <summary>Lage des Knickbolzens. Er bleibt immer auf der Seite des Auslegers.</summary>
    public static Vector3 Knick(Vector3 a, Vector3 p, float l1, float l2, Vector3 gelenk)
    {
        var w = p - a; float d = w.Length(); w /= d;
        float q = (l1 * l1 - l2 * l2 + d * d) / (2 * d), h = Mathf.Sqrt(Mathf.Max(0, l1 * l1 - q * q));
        var quer = new Vector3(0, -w.Z, w.Y);
        if (quer.Dot(gelenk - a) < 0) quer = -quer;
        return a + w * q + quer * h;
    }

    private Strebe[]? _streben;
    /// <summary>Die Teilung der Streben wird gesucht: Der Knick soll beim Klappen möglichst weit von Ausleger und Bock bleiben.</summary>
    public Strebe[] Streben => _streben ??= Halt.Select(h =>
    {
        var a = Bolzen;
        float lang = a.DistanceTo(Unten(h.Item2, 0)), bestes = -1, best1 = lang / 2;
        for (float l1 = lang * 0.15f; l1 < lang * 0.65f; l1 += 0.05f)
        {
            float l2 = lang - l1, eng = 99;
            for (int g = 1; g <= 82 && eng > bestes; g++)
            {
                float w = Mathf.DegToRad(g);
                var p = Unten(h.Item2, w);
                if (a.DistanceTo(p) < Mathf.Abs(l1 - l2) + 0.02f) { eng = -1; break; }
                var k = Knick(a, p, l1, l2, Gelenk);
                var lokal = new Basis(Vector3.Right, w) * (k - Gelenk);
                float zumAusleger = lokal.Y - Oben;
                float zumBock = k.Y > SpitzeY - 0.8f ? 9 : k.Z - (SpitzeZ + 0.75f);
                eng = Mathf.Min(eng, Mathf.Min(zumAusleger, zumBock));
            }
            if (eng > bestes) (bestes, best1) = (eng, l1);
        }
        return new Strebe(h.Item1, h.Item2, h.Item3, best1, lang - best1, bestes);
    }).ToArray();

    private float _winkel;
    /// <summary>Winkel im Bogenmaß, bei dem die Brücke hochgeklappt genau Hoch1 misst.</summary>
    public float Klappwinkel(Werkstueck ausleger)
    {
        if (_winkel > 0) return _winkel;
        var alle = new List<Vector2>();
        foreach (Blatt b in Enum.GetValues<Blatt>()) alle.AddRange(ausleger.Daten(b).Punkte.Select(p => new Vector2(p.Y, p.Z)));
        float u = 0.9f, o = 1.5f;
        for (int i = 0; i < 40; i++)
        {
            float m = (u + o) / 2, c = Mathf.Cos(m), s = Mathf.Sin(m);
            if (GelenkY + alle.Max(p => p.X * c + p.Y * s) > Hoch1) o = m; else u = m;
        }
        return _winkel = u;
    }
}
