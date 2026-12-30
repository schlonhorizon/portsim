using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using Godot;

namespace Portsim.Modelle;

/// <summary>
/// Schreibt ein Modell als GLB: y oben, vorn −X, 1 Einheit = 1 m. Bewegliche Teile sind eigene Knoten mit Drehpunkt, Schriftzüge eigene Knoten,
/// Pflichtpunkte leere Knoten. Stoff, Kante, Schmutz und Extra stehen in TEXCOORD_0 und TEXCOORD_1, damit der Look-Shader sie wieder lesen kann.
/// </summary>
public static class Glb
{
    private static readonly string[] Stoffnamen = { "Firmenfarbe", "Oberflaeche", "Glas", "Gitter" };

    public static void Schreibe(Modell m, int stufe, string datei)
    {
        var bin = new MemoryStream();
        var views = new List<object>();
        var zugriffe = new List<object>();
        var netze = new List<object>();
        var knoten = new List<Dictionary<string, object>>();
        var kinder = new Dictionary<int, List<int>>();
        var index = new Dictionary<string, int>();
        var wurzeln = new List<int>();
        var stoffe = new List<int>();
        var dreh = m.Vorn;
        static float[] F(Vector3 v) => new[] { v.X, v.Y, v.Z };

        int View(byte[] daten, int ziel, int schritt)
        {
            while (bin.Length % 4 != 0) bin.WriteByte(0);
            var v = new Dictionary<string, object> { ["buffer"] = 0, ["byteOffset"] = bin.Length, ["byteLength"] = daten.Length, ["target"] = ziel };
            if (schritt > 0) v["byteStride"] = schritt;
            bin.Write(daten);
            views.Add(v);
            return views.Count - 1;
        }

        int Neu(string name, string? eltern, Vector3 ort)
        {
            knoten.Add(new() { ["name"] = name, ["translation"] = F(dreh * ort) });
            int i = knoten.Count - 1;
            index[name] = i;
            if (eltern == null) wurzeln.Add(i);
            else { if (!kinder.TryGetValue(index[eltern], out var l)) kinder[index[eltern]] = l = new(); l.Add(i); }
            return i;
        }

        int Netz(Werkstueck w, bool schrift)
        {
            var teile = new List<object>();
            for (int s = 0; s < 4; s++)
            {
                var ecken = new List<uint>();
                var punkte = new MemoryStream();
                var schreib = new BinaryWriter(punkte); // Orte dicht an dicht, das Prüfskript der Werkstatt liest sie ohne Schrittweite
                var beiwerk = new MemoryStream();
                var schreib2 = new BinaryWriter(beiwerk);
                var schon = new Dictionary<(Vector3, Vector3I, uint, uint), uint>();
                var min = Vector3.One * float.MaxValue; var max = -min;
                foreach (var b in schrift ? new[] { Blatt.Schrift } : new[] { Blatt.Fest, Blatt.Glas, Blatt.Gitter })
                {
                    if (s < 2 ? b is Blatt.Glas or Blatt.Gitter : (int)b != s - 1) continue;
                    var d = w.Daten(b);
                    for (int i = 0; i < d.Ecken.Count; i += 3)
                    {
                        bool firma = d.Farben[d.Ecken[i]].A is > 0.62f and < 0.9f;
                        if (s < 2 && firma != (s == 0)) continue;
                        foreach (int k in new[] { 0, 2, 1 }) // glTF: vorn ist gegen den Uhrzeigersinn
                        {
                            int e = d.Ecken[i + k];
                            var p = dreh * d.Punkte[e];
                            var n = dreh * d.Normalen[e];
                            var ni = new Vector3I((int)MathF.Round(n.X * 127), (int)MathF.Round(n.Y * 127), (int)MathF.Round(n.Z * 127));
                            var f = d.Farben[e];
                            // Umstellbare Farben 2 und 3 stehen mit ihrem Vorgabewert drin, die Wahl bleibt im vierten Wert erhalten
                            if (f.A < 0.62f) { var g = m.Farben[f.A > 0.37f ? 1 : 2]; f = new Color(f.R * g.R, f.G * g.G, f.B * g.B, f.A); }
                            var lin = f.SrgbToLinear();
                            uint farbe = (uint)Mathf.Clamp((int)(lin.R * 255 + .5f), 0, 255) | (uint)Mathf.Clamp((int)(lin.G * 255 + .5f), 0, 255) << 8 | (uint)Mathf.Clamp((int)(lin.B * 255 + .5f), 0, 255) << 16 | 0xFF000000;
                            uint eigen = (uint)(d.Eigen[e * 4] | d.Eigen[e * 4 + 1] << 8 | d.Eigen[e * 4 + 2] << 16 | d.Eigen[e * 4 + 3] << 24);
                            var schluessel = (p, ni, farbe, eigen);
                            if (!schon.TryGetValue(schluessel, out uint nr))
                            {
                                schon[schluessel] = nr = (uint)schon.Count;
                                schreib.Write(p.X); schreib.Write(p.Y); schreib.Write(p.Z);
                                schreib2.Write((sbyte)ni.X); schreib2.Write((sbyte)ni.Y); schreib2.Write((sbyte)ni.Z); schreib2.Write((sbyte)0);
                                schreib2.Write(farbe);
                                schreib2.Write(eigen);
                                min = min.Min(p); max = max.Max(p);
                            }
                            ecken.Add(nr);
                        }
                    }
                }
                if (ecken.Count == 0) continue;
                bool kurz = schon.Count < 65535;
                var ie = new MemoryStream(); var iw = new BinaryWriter(ie);
                foreach (uint e in ecken) if (kurz) iw.Write((ushort)e); else iw.Write(e);
                int vv = View(punkte.ToArray(), 34962, 0), vw = View(beiwerk.ToArray(), 34962, 12), vi = View(ie.ToArray(), 34963, 0), a = zugriffe.Count, zahl = schon.Count;
                zugriffe.Add(new Dictionary<string, object> { ["bufferView"] = vv, ["componentType"] = 5126, ["count"] = zahl, ["type"] = "VEC3", ["min"] = F(min), ["max"] = F(max) });
                zugriffe.Add(new Dictionary<string, object> { ["bufferView"] = vw, ["byteOffset"] = 0, ["componentType"] = 5120, ["normalized"] = true, ["count"] = zahl, ["type"] = "VEC3" });
                zugriffe.Add(new Dictionary<string, object> { ["bufferView"] = vw, ["byteOffset"] = 4, ["componentType"] = 5121, ["normalized"] = true, ["count"] = zahl, ["type"] = "VEC4" });
                zugriffe.Add(new Dictionary<string, object> { ["bufferView"] = vw, ["byteOffset"] = 8, ["componentType"] = 5121, ["normalized"] = true, ["count"] = zahl, ["type"] = "VEC2" });
                zugriffe.Add(new Dictionary<string, object> { ["bufferView"] = vw, ["byteOffset"] = 10, ["componentType"] = 5121, ["normalized"] = true, ["count"] = zahl, ["type"] = "VEC2" });
                zugriffe.Add(new Dictionary<string, object> { ["bufferView"] = vi, ["componentType"] = kurz ? 5123 : 5125, ["count"] = ecken.Count, ["type"] = "SCALAR" });
                if (!stoffe.Contains(s)) stoffe.Add(s);
                teile.Add(new Dictionary<string, object> { ["attributes"] = new Dictionary<string, int> { ["POSITION"] = a, ["NORMAL"] = a + 1, ["COLOR_0"] = a + 2, ["TEXCOORD_0"] = a + 3, ["TEXCOORD_1"] = a + 4 }, ["indices"] = a + 5, ["material"] = stoffe.IndexOf(s) });
            }
            netze.Add(new Dictionary<string, object> { ["primitives"] = teile });
            return netze.Count - 1;
        }

        foreach (var t in m.Teile)
        {
            int k = Neu(t.Name, t.Eltern, t.Ort);
            if (m.Stueck(t, stufe) is not { } w) continue;
            if (w.Hat(Blatt.Fest) || w.Hat(Blatt.Glas) || w.Hat(Blatt.Gitter)) knoten[k]["mesh"] = Netz(w, false);
            if (w.Hat(Blatt.Schrift)) knoten[Neu("schrift_" + t.Name, t.Name, Vector3.Zero)]["mesh"] = Netz(w, true);
        }
        foreach (var (n, e, o) in m.Punkte) Neu(n, e, o);
        foreach (var (k, l) in kinder) knoten[k]["children"] = l;

        var firmenfarbe = m.Farben[0].SrgbToLinear();
        object Material(int s) => s switch
        {
            0 => new Dictionary<string, object> { ["name"] = Stoffnamen[0], ["pbrMetallicRoughness"] = new Dictionary<string, object> { ["baseColorFactor"] = new[] { firmenfarbe.R, firmenfarbe.G, firmenfarbe.B, 1f }, ["metallicFactor"] = 0f, ["roughnessFactor"] = 0.45f } },
            1 => new Dictionary<string, object> { ["name"] = Stoffnamen[1], ["pbrMetallicRoughness"] = new Dictionary<string, object> { ["metallicFactor"] = 0f, ["roughnessFactor"] = 0.6f } },
            2 => new Dictionary<string, object> { ["name"] = Stoffnamen[2], ["alphaMode"] = "BLEND", ["pbrMetallicRoughness"] = new Dictionary<string, object> { ["baseColorFactor"] = new[] { 0.5f, 0.6f, 0.6f, 0.45f }, ["metallicFactor"] = 0f, ["roughnessFactor"] = 0.05f } },
            _ => new Dictionary<string, object> { ["name"] = Stoffnamen[3], ["alphaMode"] = "BLEND", ["doubleSided"] = true, ["pbrMetallicRoughness"] = new Dictionary<string, object> { ["baseColorFactor"] = new[] { 1f, 1f, 1f, 0.6f }, ["metallicFactor"] = 0.5f, ["roughnessFactor"] = 0.6f } },
        };
        while (bin.Length % 4 != 0) bin.WriteByte(0);
        var doc = new Dictionary<string, object>
        {
            ["asset"] = new Dictionary<string, object> { ["version"] = "2.0", ["generator"] = "PORTSIM labor/modelle, aus Code gebaut von claude-code mit Godot 4.8 (C#)" },
            ["extensionsUsed"] = new[] { "KHR_mesh_quantization" }, ["extensionsRequired"] = new[] { "KHR_mesh_quantization" },
            ["scene"] = 0, ["scenes"] = new object[] { new Dictionary<string, object> { ["name"] = m.Name, ["nodes"] = wurzeln } },
            ["nodes"] = knoten, ["meshes"] = netze, ["materials"] = stoffe.Select(Material).ToArray(), ["accessors"] = zugriffe, ["bufferViews"] = views,
            ["buffers"] = new object[] { new Dictionary<string, object> { ["byteLength"] = bin.Length } },
        };
        byte[] json = JsonSerializer.SerializeToUtf8Bytes(doc);
        int voll = (json.Length + 3) / 4 * 4;
        using var aus = new BinaryWriter(File.Create(datei));
        aus.Write(0x46546C67u); aus.Write(2u); aus.Write((uint)(12 + 8 + voll + 8 + bin.Length));
        aus.Write((uint)voll); aus.Write(0x4E4F534Au); aus.Write(json); for (int i = json.Length; i < voll; i++) aus.Write((byte)' ');
        aus.Write((uint)bin.Length); aus.Write(0x004E4942u); aus.Write(bin.ToArray());
    }

    /// <summary>--glb=Ordner [--modell=id,id]: schreibt alle Modelle in drei Stufen und daneben die Soll-Knoten für das Prüfskript.</summary>
    public static void Alle(string ordner, IEnumerable<Modell> modelle)
    {
        Directory.CreateDirectory(ordner);
        string[]? nur = Haupt.Wert("modell")?.Split(',');
        foreach (var m in modelle)
        {
            if (nur != null && !nur.Contains(m.Id)) continue;
            for (int s = 0; s < 3; s++) Schreibe(m, s, Path.Combine(ordner, s == 0 ? $"{m.Id}.glb" : $"{m.Id}-stufe{s}.glb"));
            float[] E(Vector3 v) { v = m.Vorn * v; return new[] { v.X, -v.Z, v.Y }; }
            var soll = new Dictionary<string, object>
            {
                ["klasse"] = m.Klasse.ToString().ToLowerInvariant(),
                ["teile"] = m.Teile.ToDictionary(t => t.Name, t => new object?[] { E(m.Weltort(t.Name)), t.Eltern }),
                ["punkte"] = m.Punkte.ToDictionary(p => p.Name, p => new object?[] { E(m.Weltort(p.Eltern) + p.Ort), p.Eltern }),
                ["netze"] = Enumerable.Range(0, 3).Select(s => m.Teile.Where(t => m.Stueck(t, s) is { } w && (w.Hat(Blatt.Fest) || w.Hat(Blatt.Glas) || w.Hat(Blatt.Gitter))).Select(t => t.Name).ToArray()).ToArray(),
            };
            File.WriteAllText(Path.Combine(ordner, m.Id + ".soll.json"), JsonSerializer.Serialize(soll));
            if (m.Id == "container-40") foreach (var g in Gestaltungen.Alle) Gestaltungen.Zeichne(g, Containermodell.L40, 1024, 256).Farbbild(g.Schrift, g.Zweit).SavePng(Path.Combine(ordner, $"aufschrift-{g.Id}.png"));
            GD.Print($"GLB {m.Id}: {m.Dreiecke(0)} / {m.Dreiecke(1)} / {m.Dreiecke(2)} Dreiecke, {new FileInfo(Path.Combine(ordner, m.Id + ".glb")).Length / 1024} kB, Umriss {m.Umriss(0).Size}");
        }
    }
}
