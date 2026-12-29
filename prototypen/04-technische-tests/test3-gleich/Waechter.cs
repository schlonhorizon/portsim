using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace Portsim.Test3;

/// Liest die übersetzte Simulation Befehl für Befehl und meldet Kommazahlen und alles, was auf zwei Rechnern verschieden sein kann.
static class Waechter
{
    static readonly HashSet<Type> Komma = new() { typeof(float), typeof(double), typeof(decimal), typeof(Half) };
    static readonly string[] Verboten = { "System.Random", "System.DateTime", "System.DateTimeOffset", "System.Diagnostics.Stopwatch", "System.Environment", "System.Guid", "System.HashCode",
        "System.Threading.", "System.Security.Cryptography.", "System.Numerics.Vector", "System.Runtime.Intrinsics." };
    static readonly Dictionary<short, OpCode> Befehle = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static).Select(f => (OpCode)f.GetValue(null)).ToDictionary(o => o.Value);
    const BindingFlags Alles = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    static bool IstKomma(Type t)
    {
        if (t == null) return false;
        if (t.HasElementType) return IstKomma(t.GetElementType());
        if (t.IsGenericType && t.GetGenericArguments().Any(IstKomma)) return true;
        return Komma.Contains(t);
    }

    public static List<string> Suche(Assembly a)
    {
        var funde = new List<string>();
        foreach (var t in a.GetTypes())
        {
            foreach (var f in t.GetFields(Alles)) if (IstKomma(f.FieldType)) funde.Add($"{t.Name}.{f.Name}: Feld mit Kommazahl");
            foreach (var m in t.GetMethods(Alles).Cast<MethodBase>().Concat(t.GetConstructors(Alles))) Methode(t, m, funde);
        }
        return funde.Distinct().ToList();
    }

    static void Methode(Type t, MethodBase m, List<string> funde)
    {
        string ort = $"{t.Name}.{m.Name}";
        if (m.GetParameters().Any(p => IstKomma(p.ParameterType)) || (m is MethodInfo mi && IstKomma(mi.ReturnType))) funde.Add(ort + ": Kommazahl in Aufruf oder Rückgabe");
        var k = m.GetMethodBody(); if (k == null) return;
        if (k.LocalVariables.Any(v => IstKomma(v.LocalType))) funde.Add(ort + ": Kommazahl in Zwischenwert");
        byte[] il = k.GetILAsByteArray(); int i = 0;
        Type[] ta = t.IsGenericType ? t.GetGenericArguments() : null, ma = m.IsGenericMethod ? m.GetGenericArguments() : null;
        while (i < il.Length)
        {
            short c = il[i++]; if (c == 0xFE) c = (short)(0xFE00 | il[i++]);
            var o = Befehle[c]; string n = o.Name;
            if (n.Contains(".r4") || n.Contains(".r8") || n.Contains(".r.un") || n == "ckfinite") funde.Add($"{ort}: Befehl {n}");
            if (o.OperandType is OperandType.InlineMethod or OperandType.InlineTok or OperandType.InlineField or OperandType.InlineType)
            {
                var z = m.Module.ResolveMember(BitConverter.ToInt32(il, i), ta, ma);
                if (z is MethodBase r)
                {
                    string typ = r.DeclaringType?.FullName ?? "";
                    if (r.GetParameters().Any(p => IstKomma(p.ParameterType)) || (r is MethodInfo q && IstKomma(q.ReturnType))) funde.Add($"{ort}: ruft {typ}.{r.Name} mit Kommazahl");
                    if (Verboten.Any(v => typ == v || (v.EndsWith('.') || v.EndsWith("Vector")) && typ.StartsWith(v))) funde.Add($"{ort}: benutzt {typ}.{r.Name}");
                    if (r.Name == "GetHashCode" && typ is "System.String" or "System.Object") funde.Add($"{ort}: benutzt {typ}.GetHashCode");
                    // Reihenfolge in Hashtabellen ist nicht zugesichert: nachschlagen ja, durchgehen nein
                    if (r.Name is "GetEnumerator" or "get_Keys" or "get_Values" && r.DeclaringType is { IsGenericType: true } g && (g.GetGenericTypeDefinition() == typeof(Dictionary<,>) || g.GetGenericTypeDefinition() == typeof(HashSet<>)))
                        funde.Add($"{ort}: geht eine Hashtabelle der Reihe nach durch");
                }
                else if (z is Type y && IstKomma(y)) funde.Add($"{ort}: Typ {y.Name}");
                else if (z is FieldInfo f && IstKomma(f.FieldType)) funde.Add($"{ort}: Feld {f.Name} mit Kommazahl");
            }
            i += o.OperandType switch
            {
                OperandType.InlineNone => 0,
                OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
                OperandType.InlineVar => 2,
                OperandType.InlineI8 or OperandType.InlineR => 8,
                OperandType.InlineSwitch => 4 + 4 * BitConverter.ToInt32(il, i),
                _ => 4
            };
        }
    }
}
