# Abnahme des Baulabors

Stand 2026-12-30. Geprüft nach `docs/BAUEN.md`, Abschnitt 8. Die Urteile stehen hier so, wie sie gefallen sind, auch die schlechten.

## 1. Prüfung mit zufälligen Eingriffen

`Pruefung alles`, letzter Lauf nach allen Änderungen:

| Teil | Ergebnis |
|---|---|
| `nebenbei` | 12.000 Eingriffe, davon 6.544 ausgeführt und geprüft, 636.507 Höhen verglichen, **0 Abweichungen** |
| `formen` | 5.543 abgelehnt, 495 gebaut, kein Abbruch, 0 Fehler |
| `szenen` | Leons vier Szenen nachgerechnet, Lager beim Größerziehen geprüft, 0 Fehler |

Nach jedem ausgeführten Eingriff wird jedes Bauwerk verglichen, das der Befehl nicht nennt, und die Geländehöhe außerhalb seines Einflusses.
Die Prüfung rechnet im Kern. Was auf dem Bildschirm steht, prüft sie nicht, dafür sind die Bilder da.

## 2. Bilder, beurteilt von Agenten ohne Kenntnis des Codes

Die Abnehmer durften nur `docs/BAUEN.md`, `bilder/LIES-MICH.md`, `bilder/differenzen.txt` und die Bilder lesen.
Zwei Szenen sind mit Absicht falsch (`strasse-nord`, `lager-ost`), ohne dass es dort steht. Wer sie nicht findet, hat nicht hingesehen.

### Erste Runde: drei Abnehmer, 28 Szenen, 178 Bilder

**Beide falschen Szenen wurden gefunden**, von zwei Abnehmern unabhängig. In allen echten Szenen war der Vergleich nach Rückgängig leer.

Nicht bestanden haben drei echte Szenen:

| Szene | Regel | Befund | Was ich geändert habe |
|---|---|---|---|
| `ohne-anschluss` | 6 | Die Straße ohne Anschluss zeigte nichts | Sie trägt jetzt das Schild „Kein Anschluss“, und die Vorschau ist gelb |
| `auswahl` | 3 | Ein Klick auf die Kreuzung wählte ein Straßenstück | Die Kreuzung ist jetzt ein eigenes Ding: anklickbar, mit Tafel, abreißbar |
| `ueberbauen` | 7 | Die Meldung nannte keine Abhilfe | Alle Ablehnungen durchgesehen, jede nennt jetzt eine Abhilfe |

Weitere Befunde und was daraus wurde:

| Befund | Stand |
|---|---|
| Ein gebogenes Stück traf die Kreuzung mit Knick und Versatz | behoben, die Kreuzung folgt dem Bogen |
| Mittelstriche einer Straße sprangen auf ganzer Länge, wenn irgendwo angeschlossen wurde | behoben, jeder Strich liegt fest an seiner Stelle |
| Abrissmarkierung eines Stücks reichte in die Kreuzung | behoben, rot ist das Stück zwischen seinen Kreuzungen |
| Abrissmarkierung der Kaimauer zeigte nur den Mauerstreifen | behoben, rot sind auch Becken und der Boden, der mit verschwindet |
| Terminalbeschriftung stand auf dem Kopf | behoben |
| Hinweis am Zeiger lief aus dem Bild oder über die Werkzeugleiste | behoben |
| Treppenkante der Steinschüttung an der Landseite | behoben, der Übergang ist weich |
| Heller Keil am Nordrand des Lagers | behoben, dort lagen zwei Flächen übereinander |
| Meldung „Verschoben“ beim Biegen und Vergrößern | behoben |
| Lager ohne Terminalfläche war voller Container | behoben, es bleibt leer, solange etwas fehlt |
| Parkplatz 100 × 60 m hatte nur eine Reihe | geändert: Reihe, Gasse, Reihe. Jede Gasse bedient zwei Reihen |
| Böschung und Becken ließen sich nicht anklicken | behoben, sie gehören zu ihrem Bauwerk |
| Vergleich von oben schnitt Becken und Norden ab | Kamera höher, der ganze Hafen ist im Bild |
| Kran, Zeiger oder Beschriftung außerhalb des Ausschnitts | Ausschnitte neu gesetzt |
| Fehlende Fälle: Biegen und freie Kurve mit Rückgängig, Kran versetzen, Abreißen von Lager, Halde, Parkplatz, Terminal, Mauer mit Kranen, Straßenende knapp daneben, Empfindlichkeit des Vergleichs | neue Szenen `knoten-biegen`, `bogen-kurve`, `verschieben-kran`, `abreissen`, `daneben`, `empfindlich` |

Nicht geändert, mit Grund:

| Befund | Warum es bleibt |
|---|---|
| Typwechsel verschiebt die Haltelinien der anderen Arme | Eine breitere Straße braucht eine größere Kreuzung. Die Stücke selbst bleiben |
| Hilfslinie sieht aus wie eine durchgezogene Mittellinie | Sie läuft vom Ursprung zum Zeiger, also in der Achse der neuen Straße. Mangel, siehe ERGEBNIS |
| Kreuzungen sind groß | Eckradius 12 m aus R22. Kleiner wäre eine Entscheidung für Leon |
| Schrift am Boden aus der Ferne nicht lesbar | Sie entfällt mit Absicht, bevor sie flimmert. Lesbar aus der Nähe und in der Tafel |
| Kran steht auf der Beschriftung des Abschnitts | Mangel, siehe ERGEBNIS |
| Gelbe Platte „auf dem Wasser“ | Das ist die Lastaufnahme am Ausleger, 9 m über der Kante |
| Stirnseite der Mauer fast schwarz | liegt im Schatten, Mangel im Aussehen |
| Leerer Streifen am Rand von Lager oder Parkplatz | Reihen haben eine feste Breite, der Rest bleibt frei |
| Fahrzeuge, Stau, Halten am Kran | gehört nicht zu Auftrag A |

### Zweite Runde: abgebrochen

Nach den Änderungen sind alle Bilder neu aufgenommen (231 Bilder, 35 Szenen). Drei neue Abnehmer mit demselben Auftrag wurden gestartet.
**Zwei davon (Straßen, Lager) brachen am Ausgabenlimit des Kontos ab, bevor sie ein Urteil abgaben. Das Urteil des dritten (Kaimauer) lag bei Redaktionsschluss nicht vor.**
Die zweite Runde ist damit nicht gelaufen. Die behobenen Mängel sind nur von mir selbst an den neuen Bildern geprüft, nicht von einem fremden Blick.

Was die neuen Bilder zeigen, soweit ich sie selbst angesehen habe: `differenzen.txt` nennt für jede echte Szene nach Rückgängig 0 Bildpunkte, für `lager-ost` 1.336. `auswahl-kreuzung` zeigt die gewählte Kreuzung mit Tafel, `ohne-anschluss-strasse` das Schild an der Straße, `ueberbauen-b` die Meldung mit Abhilfe, `knoten-biegen-c` die Kreuzung am gebogenen Arm ohne Versatz.

Nachholen: drei Abnehmer mit dem Auftrag aus der ersten Runde auf die Szenen in `bilder/LIES-MICH.md` ansetzen. Sie dürfen nur `docs/BAUEN.md`, `LIES-MICH.md`, `differenzen.txt` und die Bilder lesen.

## 3. Leons vier Szenen

`leon1` bis `leon4` haben in der ersten Runde bestanden und sind im Kern nachgerechnet (`Pruefung szenen`, 0 Fehler). Die Bilder dazu sind neu aufgenommen, die zweite Beurteilung steht aus.
