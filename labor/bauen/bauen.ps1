# Baut das Baulabor als fertige Fassung. Aufruf: .\bauen.ps1 [-Godot <Pfad>] [-Ziel <Ordner>]
# Ohne -Ziel landet es in build\. Vorher läuft die Prüfung, und nur wenn sie ohne Abweichung durchgeht, wird gebaut.
param([string]$Godot = $env:GODOT4_MONO, [string]$Ziel = (Join-Path $PSScriptRoot 'build'))
$ErrorActionPreference = 'Stop'
if (-not $Godot) {
    # Liegt Godot neben dem Repo im Ordner werkzeuge, wird es gefunden
    $Godot = Get-ChildItem -Path (Join-Path $PSScriptRoot '..\..\..\werkzeuge') -Recurse -Filter 'Godot_v4.8-stable_mono_win64_console.exe' -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty FullName
}
if (-not $Godot -or -not (Test-Path $Godot)) { throw 'Godot 4.8 in der .NET-Fassung fehlt. Bitte -Godot angeben oder GODOT4_MONO setzen.' }
$projekt = Join-Path $PSScriptRoot 'godot'
$Ziel = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Ziel)
dotnet build (Join-Path $PSScriptRoot 'pruefung\Pruefung.csproj') -c Release -v q --nologo
if ($LASTEXITCODE -ne 0) { throw 'Die Prüfung lässt sich nicht bauen.' }
dotnet (Join-Path $PSScriptRoot 'pruefung\bin\Release\net10.0\Pruefung.dll') alles
if ($LASTEXITCODE -ne 0) { throw 'Die Prüfung hat Abweichungen gefunden. Es wird nichts gebaut.' }
New-Item -ItemType Directory -Force $Ziel | Out-Null
$labor = Join-Path $Ziel 'Baulabor.exe'
if (Test-Path $labor) { try { Remove-Item $labor -Force } catch { throw 'Baulabor.exe ist gesperrt. Läuft das Labor noch? Bitte schließen oder mit -Ziel woandershin bauen.' } }
& $Godot --headless --path $projekt --import
& $Godot --headless --path $projekt --export-release Windows $labor
if ($LASTEXITCODE -ne 0 -or -not (Test-Path $labor)) { throw 'Der Bau in Godot ist fehlgeschlagen.' }
Write-Host "Fertig: $labor"
