using System;
using System.IO;
using System.Linq;
using System.Text;

namespace Portsim.Betrieb.Programm;

/// <summary>„Fehler merken“ aus dem Testwerkzeug: Spielstand, die letzten Befehle, ein Satz und ein Bild in einem Ordner.</summary>
internal static class Merker
{
    public static void Merke(Spiel s, string ordner, string satz)
    {
        Directory.CreateDirectory(ordner);
        Dateien.Speichere(s, Path.Combine(ordner, "stand.json"), satz);
        File.WriteAllText(Path.Combine(ordner, "bild.svg"), Bild(s.Hafen));
        var t = new StringBuilder(satz + "\n\nTakt " + s.Hafen.Takt + ", letzte Befehle:\n");
        foreach (var b in s.Protokoll.TakeLast(20)) t.Append($"  Takt {b.Takt}: {b.Art} {b.Text} {string.Join(" ", b.Zahlen)}\n");
        t.Append("\nFahrzeuge:\n");
        foreach (var f in s.Hafen.Fahrzeuge) t.Append($"  {f.Name}: {s.Hafen.Auftrag(f)}. {s.Hafen.Text(s.Hafen.Warum(f))}\n");
        File.WriteAllText(Path.Combine(ordner, "befehle.txt"), t.ToString());
    }

    public static string Bild(Hafen h)
    {
        var t = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"-10 {-h.Gelaende.Hoehe / 1000 - 10} {h.Gelaende.Breite / 1000 + 20} {h.Gelaende.Hoehe / 1000 + 40}\" font-family=\"sans-serif\" font-size=\"5\">\n<rect x=\"-10\" y=\"{-h.Gelaende.Hoehe / 1000 - 10}\" width=\"100%\" height=\"100%\" fill=\"#8f938f\"/>\n<rect x=\"-10\" y=\"0\" width=\"100%\" height=\"40\" fill=\"#355a7c\"/>\n");
        string M(int mm) => (mm / 1000.0).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        void Kasten(int x, int y, int w, int lang, int tief, string farbe) => t.Append($"<rect x=\"{M(-lang / 2)}\" y=\"{M(-tief / 2)}\" width=\"{M(lang)}\" height=\"{M(tief)}\" fill=\"{farbe}\" transform=\"translate({M(x)} {M(-y)}) rotate({(-w * 360.0 / Zahl.Voll).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)})\"/>\n");
        foreach (var a in h.Anlagen)
        {
            Kasten(a.Teil.X, a.Teil.Y, a.Teil.Richtung, a.Teil.Laenge, a.Teil.Tiefe, a.Teil.Art switch { Teilart.Halde => "#b9a679", Teilart.Strasse => "#5d6266", Teilart.Parkplatz => "#9a9d97", _ => "#7f8a92" });
            t.Append($"<text x=\"{M(a.Teil.X)}\" y=\"{M(-a.Teil.Y)}\" text-anchor=\"middle\">{System.Security.SecurityElement.Escape(a.Name)}</text>\n");
        }
        foreach (var f in h.Fahrzeuge)
            foreach (var q in f.Art.Teile)
            {
                int w = q.Anhaenger ? f.Lage.Hinten : f.Lage.Richtung, m = (q.Vorn + q.Hinten) / 2;
                Kasten(f.Lage.X + Zahl.Mal(m, Zahl.Cos(w)), f.Lage.Y + Zahl.Mal(m, Zahl.Sin(w)), w, q.Vorn - q.Hinten, 2 * q.Halb, f.Art.Kunde ? "#e8ecef" : "#f2a62c");
            }
        return t.Append("</svg>\n").ToString();
    }
}
