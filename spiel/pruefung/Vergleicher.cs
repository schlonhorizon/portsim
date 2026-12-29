using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Portsim.Pruefung;

/// <summary>Vergleicht zwei Häfen Feld für Feld, ohne die Zustandsliste zu benutzen. So fällt auf, was dort fehlt.</summary>
internal static class Vergleicher
{
    public static string? Unterschied(object? a, object? b, string ort = "Welt")
    {
        if (a is null || b is null) return a is null && b is null ? null : ort;
        var typ = a.GetType();
        if (typ != b.GetType()) return ort;
        if (typ.IsPrimitive || typ.IsEnum || a is string) return a.Equals(b) ? null : $"{ort} ({a} statt {b})";
        if (a is IList or Queue || typ.IsGenericType && typ.GetGenericTypeDefinition() == typeof(Queue<>))
        {
            var x = ((IEnumerable)a).GetEnumerator();
            var y = ((IEnumerable)b).GetEnumerator();
            for (int i = 0; ; i++)
            {
                bool mehrA = x.MoveNext(), mehrB = y.MoveNext();
                if (mehrA != mehrB) return $"{ort}: verschieden lang";
                if (!mehrA) return null;
                if (Unterschied(x.Current, y.Current, $"{ort}[{i}]") is { } u) return u;
            }
        }
        for (var t = typ; t != null && t != typeof(object); t = t.BaseType)
            foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            {
                if (f.IsDefined(typeof(Portsim.Simulation.NurHilfeAttribute))) continue; // entsteht in jedem Takt neu
                if (typeof(Delegate).IsAssignableFrom(f.FieldType)) continue; // wer zuhört, gehört nicht zum Hafen
                if (Unterschied(f.GetValue(a), f.GetValue(b), $"{ort}.{f.Name}") is { } u) return u;
            }
        return null;
    }
}
