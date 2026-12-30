# Nimmt die Bilder für die Abnahme neu auf: jede Szene aus szenen\ im laufenden Programm, die Bilder nach bilder\.
# Aufruf: .\bilder.ps1 [-Godot <Pfad zu Godot_v4.8-stable_mono_win64_console.exe>] [-Szenen leon1,leon2]
param([string]$Godot = $env:GODOT4_MONO, [string[]]$Szenen)
$ErrorActionPreference = 'Stop'
if (-not $Godot) {
    # Liegt Godot neben dem Repo im Ordner werkzeuge, wird es gefunden
    $Godot = Get-ChildItem -Path (Join-Path $PSScriptRoot '..\..\..\werkzeuge') -Recurse -Filter 'Godot_v4.8-stable_mono_win64_console.exe' -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty FullName
}
if (-not $Godot -or -not (Test-Path $Godot)) { throw 'Godot 4.8 in der .NET-Fassung fehlt. Bitte -Godot angeben oder GODOT4_MONO setzen.' }
$projekt = Join-Path $PSScriptRoot 'godot'
$bilder = Join-Path $PSScriptRoot 'bilder'
dotnet build (Join-Path $projekt 'Baulabor.csproj') -c Debug -v q --nologo
if ($LASTEXITCODE -ne 0) { throw 'Das Labor lässt sich nicht bauen.' }
$alle = Get-ChildItem (Join-Path $PSScriptRoot 'szenen') -Filter '*.txt' | Where-Object { $_.BaseName -ne 'hafen' } | Sort-Object Name
if ($Szenen) { $Szenen = $Szenen | ForEach-Object { $_ -split ',' }; $alle = $alle | Where-Object { $Szenen -contains $_.BaseName } }
$protokoll = @()
foreach ($szene in $alle) {
    Write-Host $szene.BaseName
    $zeilen = & $Godot --path $projekt -- "--skript=$($szene.FullName)" "--bilder=$bilder" 2>&1 | ForEach-Object { "$_" }
    $protokoll += $zeilen | Where-Object { $_ -match '^(Szene|Differenz)|verstehe ich nicht|ERROR|Exception' }
}
# Was die Differenzbilder zählen, steht gesammelt in einer Datei. Ohne Auswahl wird sie neu geschrieben
if (-not $Szenen) { $protokoll | Set-Content -Encoding utf8 (Join-Path $bilder 'differenzen.txt') }
$protokoll | ForEach-Object { Write-Host $_ }
