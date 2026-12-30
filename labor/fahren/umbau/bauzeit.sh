#!/bin/sh
# bauzeit.sh Anzahl: nacheinander, damit die Zeiten stimmen
for x in normal eng hafen-a hafen-b hafen-c; do timeout 100 dotnet programm/bin/Release/net10.0/Umbauversuch.dll bauzeit $x $1 8 $2; done
