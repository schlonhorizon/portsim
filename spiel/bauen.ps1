# Baut die fertige Fassung nach build\. Aufruf: .\bauen.ps1 -Godot <Pfad zu Godot_v4.8-stable_mono_win64_console.exe>
param([string]$Godot = $env:GODOT4_MONO, [string]$Ziel = (Join-Path $PSScriptRoot 'build'))
$ErrorActionPreference = 'Stop'
if (-not $Godot) {
    # Liegt Godot neben dem Repo im Ordner werkzeuge, wird es gefunden
    $Godot = Get-ChildItem -Path (Join-Path $PSScriptRoot '..\..\werkzeuge') -Recurse -Filter 'Godot_v4.8-stable_mono_win64_console.exe' -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty FullName
}
if (-not $Godot -or -not (Test-Path $Godot)) { throw 'Godot 4.8 in der .NET-Fassung fehlt. Bitte -Godot angeben oder GODOT4_MONO setzen.' }
$projekt = Join-Path $PSScriptRoot 'godot'
$Ziel = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Ziel)
dotnet build (Join-Path $PSScriptRoot 'pruefung\Pruefung.csproj') -c Release -v q --nologo
if ($LASTEXITCODE -ne 0) { throw 'Die Simulation hat die Prüfung nicht bestanden.' }
New-Item -ItemType Directory -Force $ziel | Out-Null
$spiel = Join-Path $ziel 'PORTSIM.exe'
if (Test-Path $spiel) { try { Remove-Item $spiel -Force } catch { throw 'PORTSIM.exe ist gesperrt. Läuft das Spiel noch? Bitte schließen oder mit -Ziel in einen anderen Ordner bauen.' } }   # Godot meldet manche Fehler nicht, dann fehlt die Datei
& $Godot --headless --path $projekt --import
& $Godot --headless --path $projekt --export-release Windows $spiel
if ($LASTEXITCODE -ne 0 -or -not (Test-Path $spiel)) { throw 'Der Bau in Godot ist fehlgeschlagen.' }
$inhalte = Join-Path $ziel 'inhalte'
if (Test-Path $inhalte) { Remove-Item $inhalte -Recurse -Force }
Copy-Item (Join-Path $PSScriptRoot 'inhalte') $inhalte -Recurse
Write-Host "Fertig: $spiel"
