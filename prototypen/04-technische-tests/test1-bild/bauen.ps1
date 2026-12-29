# Baut die fertige Fassung nach build\. Aufruf: .\bauen.ps1 -Godot <Pfad zu Godot_v4.8-stable_mono_win64_console.exe>
param([string]$Godot = $env:GODOT4_MONO)
if (-not $Godot -or -not (Test-Path $Godot)) { throw 'Bitte -Godot angeben oder GODOT4_MONO setzen (Godot 4.8, .NET-Fassung).' }
New-Item -ItemType Directory -Force "$PSScriptRoot\build" | Out-Null
& $Godot --headless --path $PSScriptRoot --import
& $Godot --headless --path $PSScriptRoot --export-release Windows "$PSScriptRoot\build\PortsimTest1.exe"
exit $LASTEXITCODE
