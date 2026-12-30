# Fahrversuch: Einzelheiten

Zum Nachschlagen. Das Urteil steht in [ERGEBNIS.md](ERGEBNIS.md), die Ausgaben der Läufe liegen in [messwerte](messwerte/).

## Aufbau

- `simulation/`: reines C# ohne Kommazahlen. Längen in Millimetern, Winkel in 65.536 Teilen je Drehung, ein Takt sind 0,5 Sekunden.
- `programm/`: Startprogramm, Prüfer, Wächter, Messung und Aufzeichnung.
- `ansicht/`: Vorlage der Ansicht von oben und das Skript für die GIF-Filme.
- `film/`: fertige Aufzeichnungen.

Der Wächter läuft bei jedem Bau. Er liest das übersetzte Programm und bricht ab, wenn in der Simulation Kommazahlen, Uhrzeit, fremder Zufall oder Threads vorkommen.

## Flächen

| | Normal | Eng |
|---|---|---|
| Größe | 400 × 300 m | 220 × 150 m |
| Lager | 6, eins davon um 12° gedreht | 4, dazwischen nur 5,5 m |
| Krane | 3 | 2 |
| Parkplatz | 57 Stellplätze | 20 Stellplätze direkt vor der Zufahrt |
| Zufahrten | 2 | 1 |
| Absichtlich schlecht | – | Ein arbeitender Reach Stacker versperrt seine ganze Gasse, eine Halle verbaut ein Gassenende |

## Fahrzeuge

| | Maße | Kleinster Radius des Bezugspunkts | Höchsttempo |
|---|---|---|---|
| Zugmaschine mit Auflieger | 15,5 × 2,55 m | 7,8 m | 30 km/h |
| Lkw | 16,5 × 2,55 m, hält den Kreis von 12,5 m außen und 5,3 m innen ein | 8,0 m | 30 km/h |
| Reach Stacker | 11,8 × 4,5 m, Greifrahmen 6,05 m | 3,3 m, außen rund 9 m | 25 km/h |

Maße aus R19 und R13. Angenommen sind Radstand, Überhang und Achslage der Anhänger. Der Anhänger läuft in der Rechnung echt nach. Rückwärts fahren nur Reach Stacker, beim Verfahren 2 auch ein festgefahrenes Gespann auf seiner eigenen Spur.

## Wegsuche, für beide Verfahren gleich

Die Suche probiert Lenkeinschläge samt Anhänger durch und glättet das Ergebnis. Es gibt keine Fahrwege im Spiel, nur einen kleinen Aufschlag, der Fahrzeuge eher rechts fahren lässt. Wege führen um Halteplätze herum und meiden fremde Lagergassen, solange es geht.

Eine Suche dauert im Mittel 13 bis 14 ms, einzelne über 150 ms. Weil ein Weg nur von Fahrzeugart, Start, Ziel und Variante abhängt, lassen sich alle Wege einer Fläche vorrechnen.

## Verfahren 1: Zeitfenster

Vor jeder Fahrt sucht das Fahrzeug einen Zeitplan, in dem jedes Feld von 0,5 m auf seinem Weg frei ist, und bucht ihn. Danach spielt es ihn nur noch ab. Es darf nur losfahren, wenn danach noch jedes Fahrzeug von seinem Platz hinauskommt. Diese Prüfung gilt auch für Verfahren 2.

## Verfahren 2: Ausweichen

Jedes Fahrzeug belegt nur seinen Bremsweg. Es hält Kreuzungen frei, sucht bei Gegenverkehr eine andere Linie und setzt zurück, wenn mehrere im Kreis aufeinander warten.

Nach drei Verbesserungen fährt es sich weiter fest. Die Ursache: Absprachen klappen nur zwischen zwei Fahrzeugen. Treffen sich mehrere an einer Lagereinfahrt, versperrt die Schlange dahinter den Platz zum Zurücksetzen. Mehr Regeln haben den Stau nur verschoben.

## Prüfer

Er kennt die Verfahren nicht. Er liest in jedem Takt nur die Lage der Fahrzeuge und prüft die echten Umrisse gegeneinander und gegen Stapel, Krane und Zaun, dazu Sprünge, Tempo und Verschwinden. Der Befehl `gegenprobe` baut Fehler absichtlich ein. Alle werden gefunden.

Er fand einen echten Fehler: Reach Stacker streiften sechsmal am Tag eine Stapelecke. Einen zweiten fand die Stichprobe beim Laden der vorgerechneten Wege: Das Ergebnis der Suche hing davon ab, in welcher Reihenfolge gesucht wurde. Beides ist behoben.

## Befehle

Aus `labor/fahren`, nach dem Bauen. `z` ist Verfahren 1, `a` ist Verfahren 2. Mit `kalt` am Ende läuft es ohne vorgerechnete Wege.

| Befehl | Zweck |
|---|---|
| `vorrechnen normal` | alle Wege einer Fläche vorrechnen, rund 150 s auf 8 Threads, `eng` 20 s |
| `lauf normal z 60 720 1` | 60 Fahrzeuge, 720 Stunden, Startwert 1, mit Prüfer |
| `film normal z 60 60 8 ausgabe/film.html` | ab Minute 60 acht Minuten aufzeichnen |
| `messen 5 100 2` | Rechenzeit, 5 Flächen mit je 100 Fahrzeugen, 2 Stunden |
| `gegenprobe` | eingebaute Fehler müssen auffallen |
| `sauber` | Wächter |

Davor steht immer `dotnet programm/bin/Release/net10.0/Fahrversuch.dll`.
