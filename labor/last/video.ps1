# Wandelt eine Filmaufnahme von Godot (AVI) in ein MP4 (H.264) um, mit Bordmitteln von Windows. Aufruf: .\video.ps1 -Von <avi> -Nach <mp4> [-Bitrate 12000000] [-Anfang 1.2]
# Die ersten Sekunden zeigen das Laden und fallen weg
param([Parameter(Mandatory)][string]$Von, [Parameter(Mandatory)][string]$Nach, [int]$Bitrate = 12000000, [double]$Anfang = 1.2)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Runtime.WindowsRuntime
[void][Windows.Storage.StorageFile, Windows.Storage, ContentType = WindowsRuntime]
[void][Windows.Media.Transcoding.MediaTranscoder, Windows.Media.Transcoding, ContentType = WindowsRuntime]
[void][Windows.Media.MediaProperties.MediaEncodingProfile, Windows.Media.MediaProperties, ContentType = WindowsRuntime]
$erweitert = [System.WindowsRuntimeSystemExtensions].GetMethods()
function Wait-Ergebnis($auftrag, [type]$typ) {
    $m = $erweitert | Where-Object { $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1' } | Select-Object -First 1
    $t = $m.MakeGenericMethod($typ).Invoke($null, @($auftrag)); $t.Wait(); $t.Result
}
$Von = (Resolve-Path $Von).Path; $Nach = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Nach)
$ordner = Wait-Ergebnis ([Windows.Storage.StorageFolder]::GetFolderFromPathAsync((Split-Path $Nach))) ([Windows.Storage.StorageFolder])
$quelle = Wait-Ergebnis ([Windows.Storage.StorageFile]::GetFileFromPathAsync($Von)) ([Windows.Storage.StorageFile])
$ziel = Wait-Ergebnis ($ordner.CreateFileAsync((Split-Path $Nach -Leaf), [Windows.Storage.CreationCollisionOption]::ReplaceExisting)) ([Windows.Storage.StorageFile])
$profil = [Windows.Media.MediaProperties.MediaEncodingProfile]::CreateMp4([Windows.Media.MediaProperties.VideoEncodingQuality]::HD1080p)
$profil.Video.Bitrate = $Bitrate; $profil.Video.FrameRate.Numerator = 30; $profil.Video.FrameRate.Denominator = 1; $profil.Audio = $null
$wandler = New-Object Windows.Media.Transcoding.MediaTranscoder; $wandler.TrimStartTime = [TimeSpan]::FromSeconds($Anfang)
$bereit = Wait-Ergebnis ($wandler.PrepareFileTranscodeAsync($quelle, $ziel, $profil)) ([Windows.Media.Transcoding.PrepareTranscodeResult])
if (-not $bereit.CanTranscode) { throw "Umwandeln geht nicht: $($bereit.FailureReason)" }
$m = $erweitert | Where-Object { $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncActionWithProgress`1' } | Select-Object -First 1
$m.MakeGenericMethod([double]).Invoke($null, @($bereit.TranscodeAsync())).Wait()
if ((Get-Item $Nach).Length -lt 1000) { throw 'Das MP4 ist leer.' }
Write-Host "Video: $Nach"
