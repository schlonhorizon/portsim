using System;
using System.Globalization;
using System.IO;
using System.Linq;
using Godot;

namespace Portsim.Bild;

/// <summary>Misst Bildzeit, Rechenzeit der Simulation und Speicher. Schreibt alle zehn Sekunden eine Zeile mit.</summary>
public partial class Messwerte : Node
{
    private static readonly CultureInfo Deutsch = CultureInfo.GetCultureInfo("de-DE");
    private readonly double[] _bilder = new double[600];
    private int _anzahl, _naechstes;
    private double _simMs, _bildMs, _laengstes, _seit;
    private long _takte;
    private string? _datei;

    public string Anzeige { get; private set; } = "";

    public void Beginne(string ordner)
    {
        try
        {
            Directory.CreateDirectory(ordner);
            foreach (string alt in Directory.GetFiles(ordner, "messwerte-*.csv").OrderDescending().Skip(9)) File.Delete(alt);
            _datei = Path.Combine(ordner, $"messwerte-{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.csv");
            File.WriteAllText(_datei, "Sekunde;Bild_ms;Langsamstes_Prozent_ms;Laengstes_ms;Simulation_ms_je_Sekunde;Hafenbild_ms_je_Sekunde;Takte;Arbeitsspeicher_MB;Grafikspeicher_MB\n");
        }
        catch (IOException) { _datei = null; }
    }

    public void Simulation(double ms, int takte)
    {
        _simMs += ms;
        _takte += takte;
    }

    /// <summary>Rechenzeit, um die bewegten Teile des Hafens zu stellen.</summary>
    public void Hafenbild(double ms) => _bildMs += ms;

    public override void _Process(double delta)
    {
        double ms = delta * 1000;
        _bilder[_naechstes] = ms;
        _naechstes = (_naechstes + 1) % _bilder.Length;
        _anzahl = Math.Min(_anzahl + 1, _bilder.Length);
        _laengstes = Math.Max(_laengstes, ms);
        double vorher = _seit;
        _seit += delta;
        if ((int)(_seit * 2) != (int)(vorher * 2)) Schreibe(false);
        if (_seit < 10) return;
        Schreibe(true);
        _seit = _simMs = _bildMs = _laengstes = 0;
        _takte = 0;
    }

    private void Schreibe(bool inDatei)
    {
        var sortiert = _bilder.Take(_anzahl).Order().ToArray();
        double mittel = sortiert.Average(), langsam = sortiert.Skip(sortiert.Length * 99 / 100).Average();
        double sim = _simMs / Math.Max(0.001, _seit);
        double speicher = System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 / 1048576.0;
        double grafik = Performance.GetMonitor(Performance.Monitor.RenderVideoMemUsed) / 1048576.0;
        var fest = CultureInfo.InvariantCulture;
        Anzeige = string.Create(Deutsch, $"{1000 / mittel:0} Bilder/s · {mittel:0.0} ms · langsamstes Prozent {langsam:0.0} ms\nSimulation {sim:0.00} ms je Sekunde\nHafen zeichnen {_bildMs / Math.Max(0.001, _seit):0} ms je Sekunde\nSpeicher {speicher:0} MB · Grafik {grafik:0} MB");
        if (!inDatei || _datei == null) return;
        try { File.AppendAllText(_datei, string.Create(fest, $"{Time.GetTicksMsec() / 1000};{mittel:0.00};{langsam:0.00};{_laengstes:0.00};{sim:0.000};{_bildMs / Math.Max(0.001, _seit):0.0};{_takte};{speicher:0};{grafik:0}\n")); }
        catch (IOException) { _datei = null; }
    }
}
