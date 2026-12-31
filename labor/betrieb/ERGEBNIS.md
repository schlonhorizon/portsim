# Auftrag P: Betriebskern, Zwischenstand 2026-12-31

**Der Auftrag ist nicht fertig.** Die Arbeit wurde am Nutzungslimit unterbrochen. Der Betrieb rechnet, die Abnahme ist nicht bestanden, und es gibt noch nichts zum Ansehen.

## Mängel
- **HTML-Ansicht fehlt.** Die Aufnahme (`programm/Film.cs`) ist geschrieben, aber nie gelaufen. `ansicht/vorlage.html` ist ein Platzhalter.
- **Szenarien: 2 von 8 laufen durch** (Härtefall 2, Testwerkzeug). Stand je Szenario:

| Szenario | Was scheitert | Ursache |
|---|---|---|
| Aufgabe 1 | Kran lässt sich im Betrieb nicht bauen: „Liegt nicht ganz auf der Fläche“ | offen. Als Teil der Ausgangslage geht derselbe Kran |
| Aufgabe 2, Härtefall 1 | nach 15 und 25 Stunden gilt das Lager noch nicht als umgerüstet | offen. In Härtefall 1 bedienen am Ende schon Portalhubwagen die Lkw, vielleicht ist nur die Abfrage im Szenario falsch |
| Aufgabe 2, Aufgabe 4 | Bedarf 3 statt 4 Portalhubwagen, 2 statt 3 Muldenkipper | offen: Erwartung im Szenario oder Formel |
| Aufgabe 3 | 1.749 von 1.800 Hüben richtig vorhergesagt | offen. Erster Fehler: Ein Kunde steht da, der Kran schüttet trotzdem auf die Halde |
| Härtefall 3 | startet nicht: „Straße 3 überdeckt etwas“ | Straßen dürfen beim Start nicht über Ladeplätze laufen |

- **Härtefall 2 prüft zwei Punkte noch nicht wirklich:** Kein Ausleger musste warten, und der Hinweis „Kein Platz für …“ am zweiten Schiff blieb leer, obwohl die fehlende Menge stimmt.
- **1.000 Zufallshäfen sind nicht gelaufen.** Der letzte Lauf (ab Nr. 24, 72 geplant) wurde nach 56 Häfen abgebrochen. In 16 davon blieb etwas hängen, am häufigsten mit „Kein erreichbarer Halteplatz“ an Halde oder Lager. Der Lauf nutzte den Stand kurz vor der letzten Korrektur in `Erreicht` (Hafen.Geraete.cs), damit liefen nur die Häfen 5 und 18, beide fehlerfrei. Keine Berührung, keine verlorene Ladung gemeldet.
- **Nicht gemacht:** Empfehlung gegen gemessene Wartezeit (ein Fahrzeug weniger und mehr), Gegenprobe des Prüfers, Lauf unter Linux samt CI-Vorlage.

## Was geht
- Containerkran und Greiferkran, Schiffe, Kunden-Lkw, beide Lagersysteme, Halde direkt, per Muldenkipper und direkt in den Lkw, Radlader.
- Wegwahl mit bevorzugt, erlaubt, gesperrt und einem Satz. Bedarf, Wartegründe, Räumen, „Annahme stoppen“ und die Befehle für das Testwerkzeug sind gebaut. „Fehler merken“ lädt genau dieselbe Situation wieder.
- Drei Proben über 24 Stunden liefen am früheren Stand ohne Fehler, danach nicht wiederholt.

## Selbst entschieden
- Lagergassen mindestens 20 m statt 14 bis 16 m, 29 m Ladeplatz vor der Halde, Portalhubwagen-Lager mindestens 40 × 46 m.
- Nur Entladen. Eigene Fahrzeuge brauchen einen festen Stellplatz. Kunden kommen nur, wenn ein Gerät für ihre Ladung da ist.
- Laden heißt: von vorn nachspielen. Geschätzte Zahlen sind in `inhalte/werte.json` markiert.

## Starten
Im Ordner `programm/`, mit .NET 10:

    dotnet build -c Release
    dotnet bin/Release/net10.0/Betrieb.dll szenarien
    dotnet bin/Release/net10.0/Betrieb.dll zufall 24 8 4
