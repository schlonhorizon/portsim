# Abnahme des Baulabors

Stand 2026-12-30. Geprüft nach `docs/BAUEN.md`, Abschnitt 8. Die Urteile stehen hier so, wie sie gefallen sind, auch die schlechten.

**Kurz:** Die Prüfung im Kern hat 0 Abweichungen. Die Bilder haben in vier Durchgängen acht fremde Abnehmer beurteilt. Im letzten Urteil zu jeder Szene besteht jede echte Szene, die meisten mit kleineren Mängeln. Die beiden absichtlich falschen Szenen wurden in jedem Durchgang gefunden. Drei Szenen (`mitte`, `auswahl`, `echte-maus`) haben sich nach ihrem letzten Urteil noch in Kleinigkeiten geändert, das habe nur ich geprüft. Offen für Leon bleibt eine Frage zu Regel 1, siehe unten „Für Leon“.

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

### Zweite Runde: drei neue Abnehmer, 35 Szenen, 231 Bilder

Der erste Anlauf brach am Ausgabenlimit des Kontos ab. Nach dem Zurücksetzen lief die Runde vollständig, mit drei neuen Abnehmern und demselben Auftrag.

**Beide falschen Szenen wurden wieder gefunden** (`strasse-nord`, `lager-ost`). In jeder echten Szene war der Vergleich nach Rückgängig leer.

| Abnehmer | Szenen | bestanden | mit Mängeln | nicht bestanden |
|---|---|---|---|---|
| Straßen | 13 | 5 | 7 | `strasse-nord` (mit Absicht falsch) |
| Lager | 10 | 2 | 7 | `lager-ost` (mit Absicht falsch) |
| Kaimauer | 12 | 7 | 4 | `abreissen`, nur Regel 4 im Terminal-Schritt |

Die drei Punkte, an denen die erste Runde scheiterte, haben bestanden: `ohne-anschluss` (Regel 6), `auswahl` mit der Kreuzung (Regel 3), `ueberbauen` (Regel 7).

Die eine echte Szene, die nicht bestand, und was ich danach geändert habe:

| Szene | Regel | Befund | Was ich geändert habe |
|---|---|---|---|
| `abreissen` | 4 | In der Abrissvorschau der Terminalfläche war auch die Straße darauf rot, sie bleibt aber stehen | Das Rot liegt jetzt unter allem, was auf der Fläche stehen bleibt |

Weitere Befunde und was daraus wurde:

| Befund | Stand |
|---|---|
| Die Art einer Straße ändern hatte keine Vorschau | behoben: Steht die Maus auf dem Knopf, zeigt die Straße blau, wie sie danach aussieht (`typ-b`) |
| Stück an einer Kreuzung abreißen: Die Kreuzung ändert sich mit, die Vorschau zeigte das nicht | behoben: Die Kreuzung ist hell markiert, am Zeiger steht, ob sie kleiner wird oder entfällt |
| Kran steht auf der Beschriftung des Abschnitts, ein Poller mitten in der Schrift | behoben: Die Schrift liegt im Streifen vor dem Kran, zwischen zwei Pollern |
| Vierspurige Straße: Leitstriche und Randlinie setzten aus der Ferne aus | gemildert: achtfache Kantenglättung. Von nah waren sie immer da |
| Einzelne geänderte Bildpunkte gingen im Vergleichsbild unter, `differenzen.txt` nannte einen größeren Bereich als zu sehen war | behoben: Jeder geänderte Bildpunkt ist als Fleck von 5 × 5 gezeichnet |
| „Knoten“ statt „Kreuzung“ beim Verschieben | behoben |
| Zeilenumbruch zwischen Zahl und Einheit in der Meldung | behoben |
| Klick aufs Becken nicht belegt, Kranvorschau außerhalb des Bildes, Vergleich bei `lager-schraeg` zu eng | Ausschnitte neu gesetzt |
| Fehlende Fälle: Ablehnung bei Kaimauer und Kran, Kran an Abschnitt 1c | neue Szene `kai-ablehnung`, `kai-ecken` erweitert |

Nicht geändert, mit Grund:

| Befund | Warum es bleibt |
|---|---|
| Hinter der Auffüllung einer Mauer ist alter Strand zu sehen | Aufgefüllt wird 40 m weit. Dahinter beginnt Natur, bis eine Terminalfläche gebaut wird |
| Haltelinien der anderen Arme rücken, wenn eine Kreuzung größer oder kleiner wird | wie in der ersten Runde: Die Stücke bleiben, die Kreuzungsfläche ändert sich |
| Am fernen Ende der angeschlossenen Landstraße ändern sich einzelne Bildpunkte | Die Landstraße wird in zwei Stücke geteilt und neu gezeichnet. Sie ist die Straße, an die angeschlossen wird |
| Schilder benachbarter Straßen überlappen, die Meldungsleiste verdeckt in manchen Ausschnitten ein Schild | Mangel im Aussehen. Die Leiste verschwindet nach sechs Sekunden |
| Abgelehntes Überbauen färbt das Lager im Weg orange-rot | Es zeigt, was im Weg ist. Abreißen ist ein eigenes Werkzeug |
| Kran in der Vorschau beim Versetzen nicht blau, nur seine Standfläche | Mangel im Aussehen |
| Zu kleines Lager wird abgelehnt | In die Fläche passt keine einzige Reihe. Das zählt hier als körperlich unmöglich, die Meldung nennt das fehlende Maß (R21) |
| Schrift am Boden klein, leerer Streifen im Parkplatz, große Kreuzungen, gelbe Lastaufnahme über dem Wasser | wie in der ersten Runde |
| Fehlende Fälle: Halde und Parkplatz schräg, verschoben, vergrößert. Kran von 1a nach 1b. Verschieben auf ein Hindernis. Zwei Hilfslinien zugleich. Einbahn | nicht aufgenommen. Die Prüfung im Kern deckt Verschieben und Vergrößern ab, Bilder dazu fehlen |

### Dritter Durchgang: ein Abnehmer, zehn geänderte Szenen

Geprüft wurden die Szenen, die sich nach der zweiten Runde geändert hatten, mit Schwerpunkt Regel 4 beim Abreißen. Die falsche Szene `strasse-nord` wurde gefunden.

`abreissen` und der Abrissteil von `auswahl` bestanden nicht: In der Abrissvorschau war nicht alles rot, was verschwindet (Krane an der Mauer, Haldenkörper, Böschungen), und nach dem Abriss einer Mauer lag an der Terminalfläche eine Böschung, die keine Vorschau gezeigt hatte.

Geändert: Die Abrissvorschau ist neu gebaut. Was wegfällt, bleibt stehen und ist selbst rot getönt, samt Kran, Haufen und Containern. Alles andere steht schon da wie nach dem Klick: der Boden mit Ufer und Böschung, die Nachbarn, die Kreuzung in ihrer neuen Form. Das war der dritte Versuch an der Abrissvorschau.

Außerdem: Der Auswahlrahmen liegt nicht mehr über der Vorschau des Typwechsels. Die Beschriftung der Abschnitte liegt hinter dem gelben Strich, sie war vom Bord angeschnitten.

### Vierter Durchgang: ein Abnehmer, sieben Szenen

| Szene | Urteil |
|---|---|
| `abreissen` | bestanden: In allen fünf Schritten ändert sich nur, was rot war, der Boden steht in der Vorschau wie danach |
| `kai-abreissen` | bestanden |
| `auswahl` | bestanden mit Mängeln: Alle sieben Dinge sind wählbar, die Abrissvorschauen decken sich mit dem Ergebnis |
| `mitte` | bestanden mit Mängeln |
| `echte-maus` | bestanden mit Mängeln |
| `typ` | bestanden mit Mängeln, Grenzfall zu Regel 1 |
| `lager-ost` | nicht bestanden (mit Absicht falsch, gefunden) |

Danach noch geändert und nur von mir geprüft: Der Hinweis „Die Kreuzung wird kleiner“ stand in `mitte-b` doppelt, jetzt steht dort „Beide Kreuzungen werden kleiner“. `auswahl-abreissen-kaimauer-danach` zeigt jetzt den Stand nach dem Abriss ohne Werkzeug. `echte-maus-3-kran` zeigt den gebauten Kran ohne die Ablehnung, die entstand, weil der Zeiger noch auf dem besetzten Platz stand.

Nicht geändert, mit Grund:

| Befund | Warum es bleibt |
|---|---|
| Kreuzungsfläche und angeschlossene Straße sind in der Vorschau hell statt rot oder blau | Hell heißt: ändert sich mit. Das steht jetzt in `LIES-MICH.md` |
| Böschung und Steinschüttung sind in der Abrissvorschau schon weg, nicht rot | Der Boden zeigt den Stand danach. Becken und Auffüllung der Mauer sind zusätzlich rot |
| Kein Bild mit Klick auf Steinschüttung oder Schild | Schüttung und Böschung gehören zum Bauwerk und sind dort anklickbar, ein Bild dazu fehlt. Schilder sind nicht anklickbar, sie gehören zum Bauwerk darunter |
| `echte-maus` hat keine Vergleichsbilder von oben | Die Szene prüft den Weg der Eingabe, nicht Regel 1 und 9 |

### Für Leon

**Regel 1 an Kreuzungen.** Ändert man die Art einer Straße oder reißt ein Stück ab, ändert sich die Kreuzung an ihrem Ende: Sie wird größer, kleiner oder entfällt. Die anderen Arme enden deshalb ein paar Meter früher oder später, und ihre Haltelinien rücken mit. Die Stücke selbst, ihr Verlauf und ihre Art bleiben, und die Vorschau zeigt die Änderung. Zwei Abnehmer nennen das einen Grenzfall zu Regel 1, weil diese Arme nicht angefasst wurden. Die Prüfung im Kern sieht darin keine Abweichung, weil dort die Kreuzungsform kein Teil des Stücks ist. Ob das so gelten soll, entscheidet Leon.

## 3. Leons vier Szenen

`leon1` bis `leon4` sind im Kern nachgerechnet (`Pruefung szenen`, 0 Fehler) und haben in der ersten und in der zweiten Runde bestanden, in der zweiten mit Mängeln im Aussehen: Schilder benachbarter Straßen überlappen (`leon1`), der Kran stand auf der Beschriftung (`leon3`, behoben und im dritten Durchgang bestanden), hinter der Auffüllung ist alter Strand zu sehen (`leon4`). Es entsteht nur, was gebaut wird, Vorschau und Ergebnis decken sich, nach Rückgängig ist der Vergleich leer.
