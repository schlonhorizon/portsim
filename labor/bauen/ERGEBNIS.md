# Baulabor: Ergebnis der zweiten Runde

Auftrag K aus `docs/NACHT.md`, Stand 2026-12-30. Bedienung und eigene Entscheidungen in `README.md`, Bilder in `bilder/` mit `bilder/LIES-MICH.md`.

## Mängel

- **Die Bildabnahme ist nicht fertig.** Das Nutzungslimit der Sitzung war erreicht. Vier von sechs fremden Abnehmern haben geurteilt (39 von 57 Szenen): keine echte Szene fiel durch, fast alle haben kleinere Mängel. Es fehlen die Urteile zu `abriss-neben`, `abriss-zwischen`, `abriss-arm`, `abriss-kreuzung`, `vier-strassen`, `eckradius` und zur Gruppe Lager, Auswahl, Bedienung. Keiner der Befunde unten ist behoben. `ABNAHME.md` hat noch den Stand von Auftrag A.
- **Kaimauer abreißen:** Die Steinschüttungen an den Mauerenden verschwinden schon in der Vorschau, ohne rot zu sein (Regel 4).
- **Küste:** Kein Einschnitt mehr. An Mauerenden im Wasser ragt aber eine runde Steinschüttung über die Kaikante hinaus, der Strand bleibt nur am Landende, wie er war. Hinter der Auffüllung bleibt ein Streifen alter Strand (`leon4`).
- **Einfahrten:** Die Straße schließt bündig an, ohne Lücke und ohne Querstrich. Der Übergang ist aber eckig, schräg mit einem Knick, und eine Randlinie endet 1 bis 2 m vor dem Rand.
- **Regel 6:** Eine Einfahrt, an der eine Straße endet, lässt sich nicht wegnehmen (abgelehnt statt gebaut). Eine Abstellfläche ohne Zufahrt und ein Parkplatz, dessen Einfahrt auf die Wiese führt, zeigen keinen Hinweis. Eine Straße, die nur an einer Lagergasse hängt, trägt kein Schild.
- **Krane:** Stehen zwei einander im Wendekreis, trägt nur der ältere das Schild. Der Abnehmer wertet das als Verstoß gegen Regel 6. Das Schild schwebt weit über den Kranen.
- **`PKW` am Boden ist klein und blass,** im Bogen kaum lesbar. `ZUGMASCHINEN` und `LKW WARTEN` sind lesbar.
- **Kreuzungen:** Biegt man einen Arm, kann die Vorfahrt der ganzen Kreuzung wechseln (`knoten-biegen`). In `kreuzen` läuft die gestrichelte Randlinie über die Einmündung hinaus.
- **Einzelne geänderte Bildpunkte weit weg vom Eingriff** auf der angeschlossenen Straße (`bogen-kurve`, `parkplatz-strasse`). Die Ursache habe ich nicht untersucht.
- **Kein Mensch hat das Labor bedient.** `leon1` prüft nicht, ob eine nur leicht schräge Straße an die richtige anschließt.
- Sehr schmale Splitterflächen (Terminal, Abstellfläche) werden gebaut. Schilder benachbarter Bauwerke überlappen.

## Was geht

- **Abriss-Vorschau:** Rot ist der Belag, der nach dem Klick fehlt. Prüfung `flaechen`: 3.000 zufällige Netze, 31.365 Abrisse, 8.154.900 Stellen verglichen, 0 Abweichungen. Verglichen werden Flächen, nicht Nummern.
- **Kreuzungen:** gemeinsame Form bei dichten Kreuzungen, Haltelinien nur an wartenden Armen, Randlinie der durchgehenden Straße läuft weiter, Eckradius je Straßenart.
- **Anschlüsse:** Lagergassen und große Parkplätze haben Einfahrten mit Pfosten und Pfeilen. Straßen rasten dort ein, auch schräg.
- **Parken:** Parkstreifen an einer Straße, freie Abstellfläche, großer Parkplatz mit setzbaren Einfahrten, je mit Zweck am Boden.
- **Küste:** Neben dem Becken wird kein Strand mehr abgegraben. 313 zufällige Mauern am Ufer, 838.770 Stellen an Land, keine abgegraben.
- **Krane:** Wendekreis grün oder gelb, Reichweite als dünne Linie, rot nur der belegte Standplatz.
- **Prüfung im Kern:** 12.000 zufällige Eingriffe, 6.431 ausgeführt, 637.578 Höhen verglichen, 0 Abweichungen. 5.543 unmögliche Formen abgelehnt, kein Abbruch.
- **Selbst gesucht:** 12.000 zufällige Klicks durch alle Werkzeuge im laufenden Labor, kein Absturz, keine Fehlermeldung.
- **Bilder:** 416 Bilder zu 57 Szenen, darunter Leons vier Szenen und seine fünf Situationen. Nach Rückgängig überall 0 Bildpunkte, außer in der Gegenprobe `lager-ost`. Die Gegenprobe `strasse-nord` hat der Abnehmer gefunden.

## Selbst entschieden

Die ganze Liste steht in `README.md` unter „Zweite Runde“. Das Wichtigste:

- Gearbeitet wurde im Klon `klon-k`, weil `klon-i` schon einer anderen Sitzung gehörte.
- Eckradius 6 m, mit einer vierspurigen Straße 5 m, an einer Einbahn 12 m. Abgeleitet, nicht nachgemessen.
- Wenderadius 9 m, Reichweite 54 m (Mobilkran) und 40 m (Greiferkran), geschätzt. Der Ring wird nie rot.
- Stellplatzmaße und der Zweck „Autos“ sind geschätzt. Parkstreifen und Abstellflächen haben keine eigenen Einfahrten.
- Neben dem Becken wird nur Grund unter Wasser abgegraben. Am Beckenrand hält eine Wand den Boden.

## Starten

Doppelklick auf `G:\\Coding Workspace\\Portsim\\labor-bauen\\Baulabor.exe` (gebaut mit dem Stand dieser Runde). F1 zeigt die Bedienung, 7 ist Parken mit Art und Zweck.
Neu bauen: `powershell -ExecutionPolicy Bypass -File labor\bauen\bauen.ps1 -Ziel "G:\Coding Workspace\Portsim\labor-bauen"`.
Bilder neu aufnehmen: `powershell -ExecutionPolicy Bypass -File labor\bauen\bilder.ps1`.
