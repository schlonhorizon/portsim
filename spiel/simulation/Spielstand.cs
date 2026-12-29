using System;
using System.IO;
using System.IO.Compression;

namespace Portsim.Simulation;

/// <summary>Der Spielstand lässt sich nicht laden. Die Meldung ist für den Spieler gedacht.</summary>
public sealed class SpielstandFehler(string meldung) : Exception(meldung);

/// <summary>Kopf (Kennung, Fassung, Karte, Größe, Prüfsumme), danach der gepackte Zustand.</summary>
public static class Spielstand
{
    /// <summary>Erhöhen, sobald sich die Zustandsliste ändert.</summary>
    public const int Fassung = 5;
    private const long Kennung = 0x31304D4953545250; // „PRTSIM01“

    public static void Schreibe(Welt welt, string karte, Stream ziel)
    {
        var roh = new MemoryStream();
        welt.Zustand(new Schreiber(roh));
        var s = new Schreiber(ziel);
        long kennung = Kennung, laenge = roh.Length, summe = unchecked((long)welt.Pruefe().Gesamt);
        int fassung = Fassung;
        s.Wert(ref kennung);
        s.Wert(ref fassung);
        s.Text(ref karte);
        s.Wert(ref laenge);
        s.Wert(ref summe);
        using var gepackt = new GZipStream(ziel, CompressionLevel.Fastest, leaveOpen: true);
        roh.Position = 0;
        roh.CopyTo(gepackt);
    }

    /// <summary>Lädt einen Stand. Schlägt etwas fehl, bleibt der laufende Hafen unberührt.</summary>
    /// <param name="neu">Legt zum Namen der Karte einen frischen Hafen an.</param>
    public static Welt Lies(Stream quelle, Func<string, Welt> neu)
    {
        try
        {
            var l = new Leser(quelle);
            long kennung = 0, laenge = 0, summe = 0;
            int fassung = 0;
            string karte = "";
            l.Wert(ref kennung);
            if (kennung != Kennung) throw new SpielstandFehler("Das ist kein Spielstand von PORTSIM.");
            l.Wert(ref fassung);
            if (fassung > Fassung) throw new SpielstandFehler("Der Spielstand stammt aus einer neueren Fassung des Spiels.");
            if (fassung < Fassung) throw new SpielstandFehler("Der Spielstand stammt aus einer älteren Fassung und passt nicht mehr.");
            l.Text(ref karte);
            l.Wert(ref laenge);
            l.Wert(ref summe);
            var roh = new MemoryStream();
            using (var gepackt = new GZipStream(quelle, CompressionMode.Decompress, leaveOpen: true)) gepackt.CopyTo(roh);
            if (roh.Length != laenge) throw new SpielstandFehler("Der Spielstand ist unvollständig.");
            roh.Position = 0;
            var welt = neu(karte);
            welt.Zustand(new Leser(roh));
            if (roh.Position != laenge || unchecked((long)welt.Pruefe().Gesamt) != summe) throw new SpielstandFehler("Der Spielstand ist beschädigt.");
            return welt;
        }
        catch (Exception e) when (e is EndOfStreamException or InvalidDataException or ArgumentException or OverflowException)
        {
            throw new SpielstandFehler("Der Spielstand ist beschädigt.");
        }
    }

    /// <summary>Schreibt zuerst daneben und tauscht dann. Bricht das Speichern ab, bleibt der alte Stand heil.</summary>
    public static void Schreibe(Welt welt, string karte, string datei)
    {
        string daneben = datei + ".neu";
        using (var f = File.Create(daneben))
        {
            Schreibe(welt, karte, f);
            f.Flush(true);
        }
        File.Move(daneben, datei, overwrite: true);
    }
}
