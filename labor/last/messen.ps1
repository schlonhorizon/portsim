# Teil 2 von Auftrag S: der ganze Belastungstest mit einem Befehl. Braucht den Rechner für sich allein, dauert etwa eine Stunde.
# Aufruf: .\messen.ps1            Abgebrochen? Derselbe Befehl macht bei der ersten fehlenden Stufe weiter.
#   -Neu     alte Ergebnisse beiseitelegen und von vorn messen
#   -Probe   prüft nur den Ablauf mit Stufe 1 und 2, winzigen Messzeiten und ohne Ruheprüfung. Die Zahlen taugen nichts und werden gelöscht
param([switch]$Neu, [switch]$Probe)
$ErrorActionPreference = 'Stop'
$ziel = Join-Path $PSScriptRoot $(if ($Probe) { 'roh\probe' } else { 'ergebnis' })
$exe = Join-Path $PSScriptRoot 'build\Last.exe'

# Bauen, falls nötig. Das steht vor der Ruheprüfung, damit es sie nicht stört
$neueste = Get-ChildItem (Join-Path $PSScriptRoot 'godot') -Recurse -File -Include *.cs, *.gdshader, *.gdshaderinc, *.godot, *.tscn, *.csproj | Where-Object { $_.FullName -notmatch '\\(\.godot|bin|obj)\\' } | Sort-Object LastWriteTime -Descending | Select-Object -First 1
if (-not (Test-Path $exe) -or (Get-Item $exe).LastWriteTime -lt $neueste.LastWriteTime) { Write-Host 'Baue das Programm ...'; & (Join-Path $PSScriptRoot 'bauen.ps1') | Out-Null }
$python = Get-Command python -ErrorAction SilentlyContinue
if (-not $python) { throw 'Python fehlt, damit wird am Ende ausgewertet.' }

function Test-Ruhe([int]$sekunden) {
    if ($Probe) { return }
    $r = & (Join-Path $PSScriptRoot 'ruhe.ps1') -Sekunden $sekunden | Select-Object -Last 1
    if (-not $r.Ruhig) { Write-Host 'Es wird nicht gemessen. Beendet wurde nichts. Später denselben Befehl noch einmal starten.'; exit 2 }
}
if (-not $Probe) { Write-Host 'Zwei Minuten Ruheprüfung. Bitte Maus und Tastatur in Ruhe lassen.' }
Test-Ruhe 120

# Ergebnisse eines anderen Programmstands nicht mischen
$stand = (Get-FileHash (Join-Path $PSScriptRoot 'build\Last.pck')).Hash + (Get-FileHash (Join-Path $PSScriptRoot 'build\data_Last_windows_x86_64\Last.dll')).Hash
$merk = Join-Path $ziel 'stand.txt'
if ((Test-Path $ziel) -and ($Neu -or $Probe -or -not (Test-Path $merk) -or (Get-Content $merk -Raw).Trim() -ne $stand)) { Move-Item $ziel ("$ziel-alt-" + (Get-Date -Format 'yyyyMMdd-HHmmss')) }
New-Item -ItemType Directory -Force $ziel | Out-Null; Set-Content $merk $stand

# Bildschirm und Rechner bleiben währenddessen wach
Add-Type -Namespace Last -Name Wach -MemberDefinition '[DllImport("kernel32.dll")] public static extern uint SetThreadExecutionState(uint f);'
[void][Last.Wach]::SetThreadExecutionState([uint32]2147483651)

function Start-Lauf([string]$name, [string[]]$argumente, [int]$minuten) {
    $log = Join-Path $ziel "$name.log"
    $p = Start-Process $exe -ArgumentList $argumente -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.fehler"
    $null = $p.Handle
    if (-not $p.WaitForExit($minuten * 60000)) { $p.Kill(); $p.WaitForExit(); Write-Host "  $name nach $minuten Minuten abgebrochen"; return $false }
    $true
}
$klein = if ($Probe) { @('--kurz', '--still=1280x720') } else { @() }

function Measure-Stufe([string]$name, [string[]]$wahl) {
    $csv = Join-Path $ziel "$name.csv"
    if (-not (Test-Path $csv)) {
        Test-Ruhe 12
        Write-Host "Messe $name ..."
        [void](Start-Lauf $name (@('--') + $wahl + @("--messen=`"$csv`"") + $klein) 25)
    }
    if (-not (Test-Path $csv)) { Write-Host "  $name lief nicht durch, siehe $name.log"; return -1 }
    $grund = Import-Csv $csv -Delimiter ';' | Where-Object { $_.reihe -eq 'grund' }
    ($grund | ForEach-Object { [double]::Parse($_.fps, [Globalization.CultureInfo]::InvariantCulture) } | Measure-Object -Minimum).Minimum
}

$letzte = 1e9; $hoechste = 0
foreach ($s in $(if ($Probe) { 1, 2 } else { 1, 2, 3, 4 })) { $letzte = Measure-Stufe "stufe$s" @("--stufe=$s"); if ($letzte -gt 0) { $hoechste = $s } }
# Stufe 5: von Stufe 4 aus steigern, bis irgendwo weniger als 30 Bilder je Sekunde übrig sind
if (-not $Probe -and $letzte -ge 30) {
    $f = 1.0
    for ($i = 1; $i -le 14 -and $letzte -ge 30; $i++) { $f *= 1.25; $t = $f.ToString('0.000', [Globalization.CultureInfo]::InvariantCulture); $letzte = Measure-Stufe ('stufe5-{0:00}' -f $i) @('--stufe=5', "--faktor=$t") }
}

$bilder = Join-Path $ziel 'bilder'
if ($hoechste -gt 0 -and -not (Test-Path (Join-Path $bilder 'fertig.txt'))) {
    foreach ($s in $(if ($Probe) { @(1) } else { 1..$hoechste })) { Write-Host "Bilder von Stufe $s ..."; [void](Start-Lauf "bilder$s" (@('--', "--stufe=$s", "--bilder=`"$bilder`"", '--zeit=tag,abend,nacht') + $(if ($Probe) { '--still=1280x720', '--warte=10' } else { '--still=2560x1440' })) 10) }
    if (Test-Path $bilder) { Set-Content (Join-Path $bilder 'fertig.txt') 'ja' }
}
$mp4 = Join-Path $ziel 'flug.mp4'
if ($hoechste -gt 0 -and -not (Test-Path $mp4)) {
    Write-Host "Flug über Stufe $hoechste ..."; $avi = Join-Path $ziel 'flug.avi'; $f = if ($Probe) { 1 } else { $hoechste }
    [void](Start-Lauf 'flug' (@('--write-movie', "`"$avi`"", '--fixed-fps', '30', '--resolution', '1920x1080', '--', '--still=1920x1080', "--stufe=$f", '--flug=48') + $(if ($Probe) { '--bis=0.03' })) 40)
    try { & (Join-Path $PSScriptRoot 'video.ps1') -Von $avi -Nach $mp4; Remove-Item $avi } catch { Write-Host "Das Video ließ sich nicht umwandeln: $_. Die Aufnahme liegt in $avi" }
}
[void][Last.Wach]::SetThreadExecutionState([uint32]2147483648)
& $python.Source (Join-Path $PSScriptRoot 'auswerten.py') $ziel
if ($LASTEXITCODE -ne 0) { throw 'Die Auswertung ist fehlgeschlagen.' }
if ($Probe) { Get-ChildItem $ziel -Filter *.csv | Remove-Item; Remove-Item (Join-Path $ziel 'auswertung.md'); Write-Host 'Der Ablauf funktioniert. Die Probezahlen sind gelöscht.' }
else { Write-Host "Fertig. Zuerst lesen: $(Join-Path $ziel 'auswertung.md')" }
