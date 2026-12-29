#!/usr/bin/env bash
# Prüft die Prüfungen: Baut absichtlich je einen Fehler ein. Jeder muss auffallen, und zwar aus dem richtigen Grund.
set -u
hier="$(cd "$(dirname "$0")/.." && pwd)"
fehler=0
probe() { # Name, erwarteter Text
  local ort; ort="$(mktemp -d)"
  mkdir "$ort/simulation" "$ort/pruefung"
  cp "$hier"/simulation/*.cs "$hier"/simulation/*.csproj "$ort/simulation/"
  cp "$hier"/pruefung/*.cs "$hier"/pruefung/*.csproj "$ort/pruefung/"
  cp -r "$hier/inhalte" "$ort/"
  local aus rueck
  aus="$(cd "$ort" && dotnet build pruefung/Pruefung.csproj -c Release --nologo -p:Probe="$1" 2>&1 && dotnet pruefung/bin/Release/net10.0/Pruefung.dll alles ergebnis 2>&1)"
  rueck=$?
  if [ $rueck -ne 0 ] && grep -qE "$2" <<<"$aus"; then
    echo "gut    Probe $1 fällt auf: $(grep -E "$2" <<<"$aus" | head -1 | sed -E 's/ \[.*//; s/^ *//' | cut -c1-140)"
  else
    echo "FEHLER Probe $1 fällt nicht auf (Rückgabe $rueck)"; tail -5 <<<"$aus"; rm -rf "$ort"; return 1
  fi
  rm -rf "$ort"
}
probe Kommazahl "error PORTSIM01: Fehlerproben"  & a=$!
probe Vergessen "FEHLER .*Speichern" & b=$!
probe Tempo "FEHLER .*Stufe [34]: gleich wie Stufe 1" & c=$!
probe Verschwinden "FEHLER (Kein Container verschwindet|Die Simulation bricht ab)" & d=$!
probe Kreuzung "FEHLER (Nie zwei auf Wegen|Fahrzeuge berühren|Enges Netz: kein Zusammenstoß)" & e=$!
for p in $a $b $c $d $e; do wait "$p" || fehler=1; done
[ $fehler -eq 0 ] && echo "ALLE PROBEN BESTANDEN"
exit $fehler
