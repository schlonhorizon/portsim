# Misst Stufe A und B in 1440p und 1080p, je drei Läufe. Dauert rund 14 Minuten, Rechner währenddessen nicht benutzen.
param([string[]]$Stufen = @('A', 'B'), [string[]]$Aufloesungen = @('2560x1440', '1920x1080'), [int]$Laeufe = 3, [string]$Ziel = "$PSScriptRoot\messwerte")
$ErrorActionPreference = 'Stop'
$exe = "$PSScriptRoot\build\PortsimTest1.exe"
if (-not (Test-Path $exe)) { throw 'Zuerst bauen.ps1 ausführen.' }
New-Item -ItemType Directory -Force $Ziel | Out-Null
foreach ($a in $Aufloesungen) {
    foreach ($s in $Stufen) {
        $b, $h = $a -split 'x'
        $datei = Join-Path $Ziel "$s-$h.json"
        if (Test-Path $datei) { Remove-Item $datei }
        $p = Start-Process $exe -PassThru -ArgumentList @('--', '--messen', "--stufe=$s", "--breite=$b", "--hoehe=$h", "--laeufe=$Laeufe", "`"--ausgabe=$datei`"")
        # Grafikspeicher laut Windows, nur während des Aufwärmens abgefragt, damit die Messung ungestört bleibt
        $vram = 0
        foreach ($i in 1..4) {
            Start-Sleep -Milliseconds 3500
            $w = Get-CimInstance Win32_PerfFormattedData_GPUPerformanceCounters_GPUProcessMemory -Filter "Name LIKE 'pid_$($p.Id)_%'" |
                Measure-Object DedicatedUsage -Sum
            $vram = [Math]::Max($vram, [double]$w.Sum)
        }
        if (-not $p.WaitForExit((40 + 65 * $Laeufe) * 1000)) { $p.Kill(); throw "$s ${a}: nicht fertig geworden" }
        if (-not (Test-Path $datei)) { throw "$s ${a}: kein Ergebnis" }
        $j = Get-Content $datei -Raw -Encoding utf8 | ConvertFrom-Json
        $m = $j.laeufe | Sort-Object mittel_ms | Select-Object -Index ([int][Math]::Floor($j.laeufe.Count / 2))
        '{0} {1}: Mittel {2} ms, langsamstes Prozent {3} ms ({4}-fach), Grafikkarte {5} ms, Aufträge {6}/{7}, Grafikspeicher Windows {8:0} MB, Godot {9} MB, Arbeitsspeicher {10} MB' -f `
            $s, $a, $m.mittel_ms, $m.langsamstes_prozent_ms, $m.verhaeltnis, $m.grafikkarte_ms, $m.auftraege_mittel, $m.auftraege_max, ($vram / 1MB), $m.grafikspeicher_godot_mb, $m.arbeitsspeicher_mb
        $text = [IO.File]::ReadAllText($datei) -replace '^\{', "{`n  `"grafikspeicher_windows_mb`": $([Math]::Round($vram / 1MB)),"
        [IO.File]::WriteAllText($datei, $text)
    }
}
