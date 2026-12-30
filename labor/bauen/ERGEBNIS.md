# Baulabor: Ergebnis der zweiten Runde

Auftrag K aus `docs/NACHT.md`, Stand 2026-12-30. Urteile der Abnehmer in `ABNAHME.md`, Bedienung und alle eigenen Entscheidungen in `README.md`, Bilder in `bilder/` mit `bilder/LIES-MICH.md`.

## Mängel

- **Vier Straßen auf engem Raum sind nicht abgenommen.** `vier-strassen` ist bei zwei fremden Abnehmern durchgefallen. Die Vorfahrt ist jetzt lesbar, aber es bleiben zwei Asphaltkeile von rund 25 × 35 m ohne Markierung. Ursache: Münden zwei Arme im spitzen Winkel nebeneinander, teilen sie sich den Belag, bis ihre Ränder auseinanderlaufen. Abhilfe wäre ein Mindestwinkel oder eine Sperrfläche. Das habe ich nicht entschieden.
- **Kreuzungen:** Hat eine gemeinsame Form keine zweite durchgehende Straße, warten an der Nachbarkreuzung alle Arme (`abriss-neben-c`). Die Einbahn hat mit 12 m Eckradius die größte Kreuzung.
- **Einfahrten:** Der Übergang ist bündig, schräg aber eckig, mit Knick in der Randlinie. Eine Einfahrt, an der eine Straße endet, lässt sich nicht wegnehmen. Ein Abnehmer wertet das als Verstoß gegen Regel 6. Erlaubt man es, stehen Straße und Parkplatz ineinander.
- **Küste:** Kein Einschnitt mehr. An Mauerenden im Wasser ragt eine Steinschüttung über die Kaikante, daneben gibt es kleine Stufen in der Uferlinie (`leon4-ende-west`). Hinter der Auffüllung bleibt ein Streifen alter Strand.
- **Krane:** Die Ringe sind nur in Vorschau und Auswahl zu sehen. Nach dem Bau zeigt nur das Schild, dass zwei Krane einander im Weg stehen.
- **Parken:** Der große Parkplatz bleibt ein Rechteck. `PKW` am Boden ist größer als vorher, aber die kleinste Schrift.
- **Nur von mir geprüft:** vier Änderungen nach dem letzten Urteil (Zeiger in `echte-maus-6`, Beckenrot beim Mauerabriss, Ausschnitt von `mitte`, Meldung in `einfahrt-besetzt`).
- **Kein Mensch hat das Labor bedient.** Es fehlen Bilder für: Straße, die an einer Einfahrt endet statt beginnt, Abstellfläche mit Zufahrt, leicht schräge Straße in `leon1`.
- Sehr schmale Splitterflächen werden gebaut. Schilder benachbarter Bauwerke überlappen.

## Was geht

- **Abriss-Vorschau:** Rot ist der Belag, der nach dem Klick fehlt. Prüfung `flaechen`: 3.000 zufällige Netze, 31.365 Abrisse, 8.154.900 Stellen, 0 Abweichungen. 3.562 Stücke verloren dabei ihre Nummer, keines war rot. Verglichen werden Flächen, nicht Nummern. Abnehmer: behoben.
- **Kreuzungen:** gemeinsame Form bei dichten Kreuzungen. Genau eine durchgehende Straße je Form, ihre Mittelstriche laufen durch, ihre Randlinie läuft gestrichelt weiter. Haltelinien an allen anderen Armen. Eckradius je Straßenart.
- **Anschlüsse:** Lagergassen und große Parkplätze haben Einfahrten mit Pfosten und Pfeilen. Straßen rasten dort ein, auch schräg.
- **Parken:** Parkstreifen an einer Straße, freie Abstellfläche mit beliebigen Ecken, großer Parkplatz mit setzbaren Einfahrten. Der Zweck steht am Boden. Fehlt die Zufahrt, sagt es ein Schild.
- **Küste:** Neben dem Becken wird kein Strand mehr abgegraben. 313 zufällige Mauern am Ufer, 838.770 Stellen an Land, keine abgegraben.
- **Krane:** Wendekreis grün oder gelb, Reichweite als dünne Linie, rot nur der belegte Standplatz.
- **Prüfung im Kern:** 12.000 zufällige Eingriffe, 6.431 ausgeführt, 637.578 Höhen verglichen, 0 Abweichungen bei Unberührtem.
- **Selbst gesucht:** 18.000 zufällige Klicks im laufenden Labor, kein Absturz.
- **Bilder:** 425 Bilder zu 58 Szenen, von neun fremden Abnehmern in zwei Durchgängen beurteilt. Nach Rückgängig überall 0 Bildpunkte, außer in der Gegenprobe. Beide Gegenproben wurden jedes Mal gefunden. Leons vier Szenen bestehen. Von seinen fünf Situationen bestehen vier.

## Selbst entschieden

Die ganze Liste steht in `README.md` unter „Zweite Runde“. Das Wichtigste:

- Gearbeitet wurde im Klon `klon-k`, weil der Ordner `klon-i` schon einer anderen Sitzung gehörte.
- Vorfahrt: Durch fährt die breiteste Straße, bei gleicher Breite die ältere. Leon hat keine Regel genannt.
- Eckradius 6 m, mit einer vierspurigen Straße 5 m, an einer Einbahn 12 m. Abgeleitet, nicht nachgemessen.
- Wenderadius 9 m, Reichweite 54 m (Mobilkran) und 40 m (Greiferkran), geschätzt. Der Ring wird nie rot.
- Stellplatzmaße und der Zweck „Autos“ sind geschätzt. Parkstreifen und Abstellflächen haben keine eigenen Einfahrten.
- Neben dem Becken wird nur Grund unter Wasser abgegraben. Am Beckenrand hält eine Wand den Boden.

## Starten

Doppelklick auf `G:\Coding Workspace\Portsim\labor-bauen\Baulabor.exe`. F1 zeigt die Bedienung, 7 ist Parken mit Art und Zweck.
Neu bauen: `powershell -ExecutionPolicy Bypass -File labor\bauen\bauen.ps1 -Ziel "G:\Coding Workspace\Portsim\labor-bauen"`.
Bilder neu aufnehmen: `powershell -ExecutionPolicy Bypass -File labor\bauen\bilder.ps1`.
