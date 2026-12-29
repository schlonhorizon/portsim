#!/usr/bin/env bash
# Prüft die Prüfungen: Baut absichtlich je einen Fehler ein. Jeder muss auffallen, und zwar aus dem richtigen Grund.
set -u
export PROBELAUF=1 # die Proben laufen nebeneinander, ihre Rechenzeit sagt nichts
hier="$(cd "$(dirname "$0")/.." && pwd)"
fehler=0
probe() { # Name, Prüfteil, der den Fehler bemerken muss, erwarteter Text
  local ort; ort="$(mktemp -d)"
  mkdir "$ort/simulation" "$ort/pruefung"
  cp "$hier"/simulation/*.cs "$hier"/simulation/*.csproj "$ort/simulation/"
  cp "$hier"/pruefung/*.cs "$hier"/pruefung/*.csproj "$ort/pruefung/"
  cp -r "$hier/inhalte" "$ort/"
  local aus rueck
  aus="$(cd "$ort" && dotnet build pruefung/Pruefung.csproj -c Release --nologo -p:Probe="$1" 2>&1 && dotnet pruefung/bin/Release/net10.0/Pruefung.dll $2 2>&1)"
  rueck=$?
  if [ $rueck -ne 0 ] && grep -qE "$3" <<<"$aus"; then
    echo "gut    Probe $1 fällt auf: $(grep -E "$3" <<<"$aus" | head -1 | sed -E 's/ \[.*//; s/^ *//' | cut -c1-140)"
  else
    echo "FEHLER Probe $1 fällt nicht auf (Rückgabe $rueck)"; tail -5 <<<"$aus"; rm -rf "$ort"; return 1
  fi
  rm -rf "$ort"
}
probe Kommazahl laeufe "error PORTSIM01: Fehlerproben"  & a=$!
probe Vergessen laeufe "FEHLER .*Speichern" & b=$!
probe Tempo laeufe "FEHLER .*Stufe [34]: gleich wie Stufe 1" & c=$!
probe Verschwinden monat "FEHLER (Kein Container verschwindet|Die Simulation bricht ab)" & d=$!
probe Kreuzung monat "FEHLER (Nie zwei auf Wegen|Fahrzeuge berühren)" & e=$!
probe Grund monat "FEHLER Jede (Wartezeit hat einen Grund|Kette führt bis zu einer Ursache)" & f=$!
probe Planung regel "FEHLER Klug stapelt mindestens 30 % weniger um" & g=$!
probe Abstellen monat "FEHLER Niemand wartet unter einem Kran ohne Schiff" & h=$!
probe Schwund monat "FEHLER (Schüttgut stimmt aufs Kilogramm|Die Simulation bricht ab)" & i=$!
probe Abkuerzung kreuzungen "FEHLER Wege, die sich in einer Kreuzung zu nah kommen" & j=$!
probe Abriss hand "FEHLER (Ein voller Block wird geleert|Beim Abreißen verschwindet nichts|Die Simulation bricht ab)" & k=$!
for p in $a $b $c $d $e $f $g $h $i $j $k; do wait "$p" || fehler=1; done
[ $fehler -eq 0 ] && echo "ALLE PROBEN BESTANDEN"
exit $fehler
