using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

namespace Portsim.Simulation;

/// <summary>
/// Geht den Zustand Wert für Wert durch. Dieselbe Liste dient für Prüfsumme, Speichern und Laden.
/// Was in der Liste fehlt, fehlt überall, und die Prüfung schlägt an.
/// </summary>
public abstract class Ablage
{
    /// <summary>Lädt diese Ablage, oder liest sie nur?</summary>
    public virtual bool Laedt => false;

    /// <summary>Ab hier gehört alles zu diesem Bereich. Prüfsummen gibt es je Bereich.</summary>
    public virtual void Bereich(string name) { }

    protected abstract void Bytes(Span<byte> daten);

    public void Wert(ref long wert) => Bytes(MemoryMarshal.AsBytes(new Span<long>(ref wert)));

    public void Wert(ref int wert) => Bytes(MemoryMarshal.AsBytes(new Span<int>(ref wert)));

    public void Reihe(int[] werte) => Bytes(MemoryMarshal.AsBytes(werte.AsSpan()));

    public void Reihe(long[] werte) => Bytes(MemoryMarshal.AsBytes(werte.AsSpan()));

    public void Zahlen(List<int> werte)
    {
        int anzahl = Anzahl(werte.Count);
        if (Laedt)
        {
            werte.Clear();
            for (int i = 0; i < anzahl; i++) werte.Add(0);
        }
        Bytes(MemoryMarshal.AsBytes(CollectionsMarshal.AsSpan(werte)));
    }

    /// <summary>Eine Liste von Dingen, die sich selbst ablegen können.</summary>
    public void Liste<T>(List<T> liste, Func<T> neu, Action<T, Ablage> zustand)
    {
        int anzahl = Anzahl(liste.Count);
        if (Laedt)
        {
            liste.Clear();
            for (int i = 0; i < anzahl; i++) liste.Add(neu());
        }
        foreach (var x in liste) zustand(x, this);
    }

    private int Anzahl(int anzahl)
    {
        Wert(ref anzahl);
        if (anzahl is < 0 or > 5_000_000) throw new InvalidDataException("Liste mit unmöglicher Länge");
        return anzahl;
    }

    public void Text(ref string text)
    {
        int laenge = text.Length;
        Wert(ref laenge);
        if (laenge is < 0 or > 10_000) throw new InvalidDataException("Text mit unmöglicher Länge");
        char[] zeichen = Laedt ? new char[laenge] : text.ToCharArray();
        Bytes(MemoryMarshal.AsBytes(zeichen.AsSpan()));
        if (Laedt) text = new string(zeichen);
    }
}

/// <summary>Rechnet je Bereich eine Prüfsumme.</summary>
public sealed class Pruefsumme : Ablage
{
    private const ulong Start = 0xCBF29CE484222325UL;
    private readonly List<(string Name, ulong Summe)> _bereiche = new();

    public IReadOnlyList<(string Name, ulong Summe)> Bereiche => _bereiche;

    public ulong Gesamt
    {
        get
        {
            ulong h = Start;
            foreach (var b in _bereiche) h = Mische(h, b.Summe);
            return h;
        }
    }

    public override void Bereich(string name) => _bereiche.Add((name, Start));

    protected override void Bytes(Span<byte> daten)
    {
        if (_bereiche.Count == 0) throw new InvalidOperationException("Zuerst einen Bereich nennen");
        var (name, h) = _bereiche[^1];
        var worte = MemoryMarshal.Cast<byte, ulong>(daten);
        foreach (ulong w in worte) h = Mische(h, w);
        for (int i = worte.Length * 8; i < daten.Length; i++) h = Mische(h, daten[i]);
        _bereiche[^1] = (name, Mische(h, (ulong)daten.Length));
    }

    private static ulong Mische(ulong h, ulong w)
    {
        h = (h ^ w) * 0x9E3779B97F4A7C15UL;
        return h ^ (h >> 32);
    }
}

public sealed class Schreiber(Stream ziel) : Ablage
{
    protected override void Bytes(Span<byte> daten) => ziel.Write(daten);
}

public sealed class Leser(Stream quelle) : Ablage
{
    public override bool Laedt => true;
    protected override void Bytes(Span<byte> daten) => quelle.ReadExactly(daten);
}
