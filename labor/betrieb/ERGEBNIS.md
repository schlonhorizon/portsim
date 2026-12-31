# Auftrag P: Betriebskern, Ergebnis 2026-12-31

**Zwischenstand, noch nicht abgenommen.** Der Lauf über 1.000 Zufallshäfen rechnet gerade mit dem letzten Stand.

**Ansehen:** `betrieb.html` herunterladen und im Browser öffnen, ohne Internet und Installation. Oben links eine der acht Szenen wählen. Ein Klick auf Fahrzeug, Kran, Lager oder Halde zeigt Auftrag, Weg und Wartegrund.

## Mängel
- **Linux ist nicht geprüft.** Auf diesem Rechner gibt es kein Linux. `pruefen-windows-linux.yml` ist die fertige Vorlage dafür, aber nicht eingeschaltet, weil sie nach `.github/workflows/` gehört und das nicht mein Ordner ist. Unter Windows kommen mit 1, 3 und 7 Kernen dieselben Prüfsummen heraus.
- **Die Bedarfsempfehlung reicht immer, ist aber oft um ein Fahrzeug zu hoch.** Gemessen über 24 Stunden je Fall: Portalhubwagen 4 empfohlen, 2 genügen dem Kran. Reach Stacker 3 empfohlen, 2 genügen. Zugmaschinen 4 empfohlen, mit 3 wartet der Kran 1 %. Muldenkipper 2 empfohlen, das passt genau.
- **Nur Entladen.** Beladen von Schiffen fehlt.
- **`labor/bauen/` ist nicht angeschlossen.** Die Schnittstelle dafür steht in `simulation/betrieb/Bauzustand.cs`.
- **Umbauen kostet Rechenzeit.** Neue Wege werden nebenher gerechnet und gelten 90 Sekunden Hafenzeit nach dem Bauen.

## Was geht
- Beide Krane, Schiffe, Kunden-Lkw, Lager mit Reach Stackern und Zugmaschinen, Lager mit Portalhubwagen, Halde in Reichweite, mit Muldenkipper und direkt in den Lkw, Radlader.
- Wegwahl bevorzugt, erlaubt, gesperrt, immer mit einem Satz. Bedarf, Räumen, Ersetzen, Abreißen, „Annahme stoppen“, Befehle für das Testwerkzeug, „Fehler merken“ und genau wieder laden.
- **Szenarien: 8 von 8 bestanden.** Vier Aufgaben, Härtefälle 1 bis 3, Testwerkzeug.
- **Gegenprobe: 10 von 10.** Neun eingebaute Fehler werden gemeldet, ohne Eingriff bleibt die Prüfung still.

## Selbst entschieden
- 💬 Gassen im Lager mindestens 20 m statt 14 bis 16 m, vor der Halde 29 m Ladeplatz, Portalhubwagen-Lager mindestens 40 × 46 m. Darunter kommen die Fahrzeuge nicht herum.
- 💬 Jedes eigene Fahrzeug hat einen festen Stellplatz. Ohne freien Platz kein Kauf.
- 💬 Kunden warten auf der Straße und kommen nur, wenn ein Gerät für ihre Ladung da ist. Nach 2 Stunden vergeblich fahren sie leer weg, unter dem Kran nach 1 Stunde.
- 💬 Beliefert der Kran gerade ein bevorzugtes Ziel, fährt kein Kunde unter ihn.
- 💬 Umstapeln kostet Zeit, wird aber nicht als Fahrt gezeigt.
- 💬 Steht ein Fahrzeug trotz allem fest, holt es ein Abschleppwagen. Jeder Fall wird gezählt.
- Laden heißt: von vorn nachspielen. Geschätzte Zahlen sind in `inhalte/werte.json` markiert.
- In den Zufallshäfen nimmt der simulierte Spieler Umbauten zurück, die jemandem den Weg zubauen, und reißt nie das Letzte seiner Art ab. Sonst stünde ein Hafen zu Recht still.

## Starten
In `labor/betrieb/`, mit .NET 10:

    dotnet build programm/Betrieb.csproj -c Release
    dotnet programm/bin/Release/net10.0/Betrieb.dll szenarien

Statt `szenarien` geht auch `gegenprobe`, `gleich`, `bedarf`, `zufall 1 1000 8` (Nummer, Anzahl, Kerne) und `ansicht betrieb.html`.
