#!/bin/sh
# bauen, nur Fehler zeigen
dotnet build programm/Umbauversuch.csproj -c Release 2>&1 | grep -E 'error|FEHLER' | sort -u | head -20
