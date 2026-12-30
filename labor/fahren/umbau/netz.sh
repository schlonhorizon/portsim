#!/bin/sh
# netz.sh [Optionen]: alle Flächen nebeneinander, gekürzte Ausgabe
for x in normal eng hafen-a hafen-b hafen-c; do (timeout 60 dotnet programm/bin/Release/net10.0/Umbauversuch.dll netz $x $1 > obj_$x.txt 2>&1) & done; wait
for x in normal eng hafen-a hafen-b hafen-c; do sed -n '2,$p' obj_$x.txt | grep -v 'fehlt 0,' | cut -c1-${2:-300}; rm obj_$x.txt; done
