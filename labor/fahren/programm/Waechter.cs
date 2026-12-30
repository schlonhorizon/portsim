using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace Portsim.Fahrversuch.Programm;

/// <summary>Liest die übersetzte Simulation und meldet alles, was auf zwei Rechnern verschieden ausfallen kann.</summary>
internal static class Waechter
{
    private const BindingFlags Alles = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private static readonly Type[] Kommazahlen = [typeof(float), typeof(double), typeof(decimal), typeof(Half)];

    // Ganzer Name oder Anfang mit Punkt am Ende
    private static readonly string[] Gesperrt =
    [
        "System.Random", "System.DateTime", "System.DateTimeOffset", "System.TimeProvider", "System.Diagnostics.Stopwatch", "System.Environment",
        "System.Guid", "System.HashCode", "System.Threading.", "System.Security.Cryptography.", "System.Numerics.Vector", "System.Runtime.Intrinsics.",
    ];

    private static readonly Dictionary<ushort, OpCode> Befehle = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static)
        .Select(f => (OpCode)f.GetValue(null)!).ToDictionary(o => unchecked((ushort)o.Value));

    public static List<string> Suche(IEnumerable<Type> typen)
    {
        var funde = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var t in typen)
        {
            foreach (var f in t.GetFields(Alles)) if (HatKomma(f.FieldType)) funde.Add($"{t.Name}.{f.Name}: Kommazahl als Feld");
            foreach (var m in t.GetMethods(Alles).Cast<MethodBase>().Concat(t.GetConstructors(Alles)))
                foreach (string was in Methode(t, m)) funde.Add($"{t.Name}.{m.Name}: {was}");
        }
        return funde.ToList();
    }

    private static bool HatKomma(Type? t) =>
        t != null && (Kommazahlen.Contains(t) || (t.HasElementType && HatKomma(t.GetElementType())) || (t.IsGenericType && t.GetGenericArguments().Any(HatKomma)));

    private static bool KommaImAufruf(MethodBase m) => m.GetParameters().Any(p => HatKomma(p.ParameterType)) || (m is MethodInfo i && HatKomma(i.ReturnType));

    private static IEnumerable<string> Methode(Type t, MethodBase m)
    {
        if (KommaImAufruf(m)) yield return "Kommazahl in Aufruf oder Rückgabe";
        if (m.GetMethodBody() is not { } rumpf) yield break;
        if (rumpf.LocalVariables.Any(v => HatKomma(v.LocalType))) yield return "Kommazahl als Zwischenwert";
        var il = rumpf.GetILAsByteArray() ?? [];
        var arten = t.IsGenericType ? t.GetGenericArguments() : null;
        var eigene = m.IsGenericMethod ? m.GetGenericArguments() : null;
        for (int i = 0; i < il.Length;)
        {
            ushort code = il[i++];
            if (code == 0xFE) code = (ushort)(0xFE00 | il[i++]);
            var o = Befehle[code];
            string name = o.Name ?? "";
            if (name.Contains(".r4") || name.Contains(".r8") || name == "conv.r.un" || name == "ckfinite") yield return $"rechnet mit Kommazahlen ({name})";
            int ziel = i + 4 <= il.Length ? BinaryPrimitives.ReadInt32LittleEndian(il.AsSpan(i)) : 0;
            if (o.OperandType is OperandType.InlineMethod or OperandType.InlineField or OperandType.InlineType or OperandType.InlineTok
                && Verweis(m.Module.ResolveMember(ziel, arten, eigene)) is { } fund) yield return fund;
            i += o.OperandType switch
            {
                OperandType.InlineNone => 0,
                OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
                OperandType.InlineVar => 2,
                OperandType.InlineI8 or OperandType.InlineR => 8,
                OperandType.InlineSwitch => 4 + 4 * ziel,
                _ => 4,
            };
        }
    }

    private static string? Verweis(MemberInfo? ziel)
    {
        if (ziel is Type t) return HatKomma(t) ? $"benutzt {t.Name}" : null;
        if (ziel is FieldInfo f) return HatKomma(f.FieldType) ? $"benutzt {f.Name} mit Kommazahl" : null;
        if (ziel is not MethodBase m) return null;
        string typ = m.DeclaringType?.FullName ?? "";
        if (KommaImAufruf(m)) return $"ruft {typ}.{m.Name} mit Kommazahl";
        if (Gesperrt.Any(g => typ == g || ((g.EndsWith('.') || g.EndsWith("Vector")) && typ.StartsWith(g, StringComparison.Ordinal)))) return $"benutzt {typ}";
        if (m.Name == "GetHashCode" && typ is "System.String" or "System.Object") return "benutzt GetHashCode, das ist bei jedem Start anders";
        // Nachschlagen ist erlaubt, der Reihe nach durchgehen nicht: Die Reihenfolge ist nicht zugesichert
        if (m.Name is "GetEnumerator" or "get_Keys" or "get_Values" && m.DeclaringType is { IsGenericType: true } g2
            && (g2.GetGenericTypeDefinition() == typeof(Dictionary<,>) || g2.GetGenericTypeDefinition() == typeof(HashSet<>))) return "geht eine Hashtabelle der Reihe nach durch";
        return null;
    }
}
