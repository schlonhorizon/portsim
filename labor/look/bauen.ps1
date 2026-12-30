# Baut die Look-Probe. Aufruf: .\bauen.ps1 [-Godot <Pfad zu Godot_v4.8-stable_mono_win64_console.exe>] [-Ziel <Ordner>]
param([string]$Godot = $env:GODOT4_MONO, [string]$Ziel = (Join-Path $PSScriptRoot 'build'))
$ErrorActionPreference = 'Stop'
if (-not $Godot) {
    # Liegt Godot neben dem Repo im Ordner werkzeuge, wird es gefunden
    $Godot = Get-ChildItem -Path (Join-Path $PSScriptRoot '..\..\..\werkzeuge') -Recurse -Filter 'Godot_v4.8-stable_mono_win64_console.exe' -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty FullName
}
if (-not $Godot -or -not (Test-Path $Godot)) { throw 'Godot 4.8 in der .NET-Fassung fehlt. Bitte -Godot angeben oder GODOT4_MONO setzen.' }
$projekt = Join-Path $PSScriptRoot 'godot'
$Ziel = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Ziel)
New-Item -ItemType Directory -Force $Ziel | Out-Null
$exe = Join-Path $Ziel 'Look-Probe.exe'
if (Test-Path $exe) { try { Remove-Item $exe -Force } catch { throw 'Look-Probe.exe ist gesperrt. Läuft sie noch?' } }   # Godot meldet manche Fehler nicht, dann fehlt die Datei
& $Godot --headless --path $projekt --import
& $Godot --headless --path $projekt --export-release Windows $exe
if ($LASTEXITCODE -ne 0 -or -not (Test-Path $exe) -or -not (Test-Path (Join-Path $Ziel 'data_Look_windows_x86_64'))) { throw 'Der Bau in Godot ist fehlgeschlagen.' }
Write-Host "Fertig: $exe"
