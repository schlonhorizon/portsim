# Prüft, ob der Rechner ruhig genug zum Messen ist. Beendet nichts. Ergebnis: Ruhig (ja/nein) und Gründe. Aufruf: .\ruhe.ps1 [-Sekunden 120]
param([int]$Sekunden = 120, [double]$ProzessorGrenze = 8, [double]$GrafikGrenze = 6)
$ErrorActionPreference = 'Stop'
# Diese Programme dürfen auch im Leerlauf nicht offen sein: Sie belegen Bildspeicher oder können jederzeit losrechnen
$stoerer = 'FarmingSimulator*', 'GIANTS Editor*', 'editor', 'Godot*', 'Baulabor*', 'Modelle*', 'Portsim*', 'Last', 'blender*', 'UnrealEditor*', 'Unity*', 'ffmpeg*', 'HandBrake*', 'obs64'
$gruende = New-Object System.Collections.Generic.List[string]
$kerne = [Environment]::ProcessorCount
$smi = Get-Command nvidia-smi -ErrorAction SilentlyContinue
function Get-Rechenzeit { $h = @{}; foreach ($p in Get-Process) { if ($p.Id -ne 0 -and $null -ne $p.CPU) { $h["$($p.Id) $($p.ProcessName)"] = $p.CPU } }; $h }
$vor = Get-Rechenzeit; $uhr = [Diagnostics.Stopwatch]::StartNew()
$prozessor = @(); $grafik = @(); $jeProzess = @{}; $proben = 0
do {
    $prozessor += [double](Get-CimInstance Win32_PerfFormattedData_PerfOS_Processor -Filter "Name='_Total'").PercentProcessorTime
    $summe = 0
    foreach ($e in Get-CimInstance Win32_PerfFormattedData_GPUPerformanceCounters_GPUEngine -ErrorAction SilentlyContinue | Where-Object { $_.UtilizationPercentage -gt 0 }) {
        if ($e.Name -match 'pid_(\d+)_') { $jeProzess[$Matches[1]] = [double]$jeProzess[$Matches[1]] + $e.UtilizationPercentage; $summe += $e.UtilizationPercentage }
    }
    if ($smi) { $grafik += [double](& nvidia-smi --query-gpu=utilization.gpu --format=csv,noheader,nounits | Select-Object -First 1) } else { $grafik += [Math]::Min(100, $summe) }
    $proben++
    Start-Sleep -Milliseconds 1500
} while ($uhr.Elapsed.TotalSeconds -lt $Sekunden)
$nach = Get-Rechenzeit; $dauer = $uhr.Elapsed.TotalSeconds
$cpu = ($prozessor | Measure-Object -Average).Average; $gpu = ($grafik | Measure-Object -Average).Average
if ($cpu -gt $ProzessorGrenze) { $gruende.Add(('Prozessor im Schnitt {0:0} % ausgelastet, erlaubt sind {1:0} %' -f $cpu, $ProzessorGrenze)) }
if ($gpu -gt $GrafikGrenze) { $gruende.Add(('Grafikkarte im Schnitt {0:0} % ausgelastet, erlaubt sind {1:0} %' -f $gpu, $GrafikGrenze)) }
foreach ($p in Get-Process) { foreach ($s in $stoerer) { if ($p.ProcessName -like $s) { $gruende.Add("$($p.ProcessName) läuft (Prozess $($p.Id))"); break } } }
$fleissig = foreach ($k in $nach.Keys) { if ($vor.ContainsKey($k)) { $a = ($nach[$k] - $vor[$k]) / $dauer / $kerne * 100; if ($a -gt 0.5) { [pscustomobject]@{ Name = $k; Anteil = $a } } } }
Write-Host ('Geprüft: {0:0} Sekunden, {1} Proben.' -f $dauer, $proben)
if ($gruende.Count) {
    Write-Host 'NICHT RUHIG:'; $gruende | ForEach-Object { Write-Host "  $_" }
    Write-Host 'Am meisten Rechenzeit:'; $fleissig | Sort-Object Anteil -Descending | Select-Object -First 6 | ForEach-Object { Write-Host ('  {0:0.0} % {1}' -f $_.Anteil, ($_.Name -replace '^(\d+) (.*)$', '$2 (Prozess $1)')) }
    Write-Host 'Am meisten Grafik:'; $jeProzess.GetEnumerator() | Sort-Object Value -Descending | Select-Object -First 4 | ForEach-Object { $n = (Get-Process -Id $_.Key -ErrorAction SilentlyContinue).ProcessName; Write-Host ('  {0:0} % {1} (Prozess {2})' -f ($_.Value / $proben), $n, $_.Key) }
} else { Write-Host 'Der Rechner ist ruhig.' }
[pscustomobject]@{ Ruhig = ($gruende.Count -eq 0); Prozessor = $cpu; Grafik = $gpu; Gruende = $gruende }
