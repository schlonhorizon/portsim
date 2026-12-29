using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Portsim.Test2;

/// Geht den gesamten Zustand Feld für Feld durch. Dieselbe Liste dient zum Prüfen, Speichern und Laden:
/// Was in der Prüfsumme fehlt, fehlt auch im Spielstand, und dann läuft der geladene Stand auseinander.
public abstract class Speicher
{
    protected abstract void Bytes(Span<byte> b);
    public void Feld<T>(T[] a, int anzahl = -1) where T : unmanaged => Bytes(MemoryMarshal.AsBytes(a.AsSpan(0, anzahl < 0 ? a.Length : anzahl)));
    public void Wert(ref long w) => Bytes(MemoryMarshal.AsBytes(MemoryMarshal.CreateSpan(ref w, 1)));
    public void Wert(ref int w) { long l = w; Wert(ref l); w = (int)l; }
    public void Wert(ref uint w) { long l = w; Wert(ref l); w = (uint)l; }
    public void Wert(ref bool w) { long l = w ? 1 : 0; Wert(ref l); w = l != 0; }
}

public sealed class Pruefsumme : Speicher
{
    public ulong Summe = 0xCBF29CE484222325UL;
    protected override void Bytes(Span<byte> b)
    {
        var w = MemoryMarshal.Cast<byte, ulong>(b); ulong h = Summe;
        foreach (ulong x in w) { h = (h ^ x) * 0x9E3779B97F4A7C15UL; h ^= h >> 32; }
        for (int i = w.Length * 8; i < b.Length; i++) { h = (h ^ b[i]) * 0x9E3779B97F4A7C15UL; h ^= h >> 32; }
        Summe = (h ^ (ulong)b.Length) * 0xD6E8FEB86659FD93UL;
    }
}
public sealed class Schreiber : Speicher
{
    readonly Stream _s; public Schreiber(Stream s) { _s = s; }
    protected override void Bytes(Span<byte> b) => _s.Write(b);
}
public sealed class Leser : Speicher
{
    readonly Stream _s; public Leser(Stream s) { _s = s; }
    protected override void Bytes(Span<byte> b) => _s.ReadExactly(b);
}
