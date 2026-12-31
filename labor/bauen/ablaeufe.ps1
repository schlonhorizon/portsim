# Nimmt die zwölf Abläufe für die Abnahme neu auf: jede Datei aus szenen\ablaeufe\ im laufenden Programm, mit echten Maus- und Tastenereignissen.
# Die Bilder liegen danach in ablaeufe\<Name>\, die Seite ablaeufe.html spielt sie ab.
# Aufruf: .\ablaeufe.ps1 [-Godot <Pfad zu Godot_v4.8-stable_mono_win64_console.exe>] [-Nur 01,05]
param([string]$Godot = $env:GODOT4_MONO, [string[]]$Nur)
$ErrorActionPreference = 'Stop'
if (-not $Godot) {
    $Godot = Get-ChildItem -Path (Join-Path $PSScriptRoot '..\..\..\werkzeuge') -Recurse -Filter 'Godot_v4.8-stable_mono_win64_console.exe' -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty FullName
}
if (-not $Godot -or -not (Test-Path $Godot)) { throw 'Godot 4.8 in der .NET-Fassung fehlt. Bitte -Godot angeben oder GODOT4_MONO setzen.' }
$projekt = Join-Path $PSScriptRoot 'godot'
$ziel = Join-Path $PSScriptRoot 'ablaeufe'
dotnet build (Join-Path $projekt 'Baulabor.csproj') -c Debug -v q --nologo
if ($LASTEXITCODE -ne 0) { throw 'Das Labor lässt sich nicht bauen.' }
$alle = Get-ChildItem (Join-Path $PSScriptRoot 'szenen\ablaeufe') -Filter '*.txt' | Sort-Object Name
if ($Nur) { $Nur = $Nur | ForEach-Object { $_ -split ',' }; $alle = $alle | Where-Object { $n = $_.BaseName; $Nur | Where-Object { $n.StartsWith($_) } } }
foreach ($ablauf in $alle) {
    $ordner = Join-Path $ziel $ablauf.BaseName
    if (Test-Path $ordner) { Remove-Item (Join-Path $ordner '*.jpg'), (Join-Path $ordner 'ablauf.json') -ErrorAction SilentlyContinue }
    & $Godot --path $projekt -- "--skript=$($ablauf.FullName)" "--bilder=$ziel" 2>&1 | ForEach-Object { "$_" } | Where-Object { $_ -match '^Ablauf|verstehe ich nicht|ERROR|Exception' } | ForEach-Object { Write-Host $_ }
}
# Alle Abläufe in eine Datei, die die Seite ohne Server laden kann
$teile = Get-ChildItem $ziel -Directory | Sort-Object Name | ForEach-Object { $j = Join-Path $_.FullName 'ablauf.json'; if (Test-Path $j) { Get-Content $j -Raw -Encoding utf8 } }
$text = "// Erzeugt von ablaeufe.ps1. Nicht von Hand ändern.`nconst ABLAEUFE = [`n" + ($teile -join ",`n") + "`n];`n"
[System.IO.File]::WriteAllText((Join-Path $ziel 'daten.js'), $text, (New-Object System.Text.UTF8Encoding($false)))
Write-Host "$(@($teile).Count) Abläufe in ablaeufe\daten.js"
