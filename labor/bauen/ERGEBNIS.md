# Baulabor: Ergebnis

Auftrag A aus `docs/NACHT.md`, Stand 2026-12-30. Einzelheiten zur Abnahme in `ABNAHME.md`, Bedienung und eigene Entscheidungen in `README.md`.

## Mängel

- **Die Abnahme nach BAUEN.md, Abschnitt 8, Punkt 2 ist nicht abgeschlossen.** Die erste Runde fand drei echte Szenen, die nicht bestanden. Die Mängel sind behoben und alle Bilder neu aufgenommen. Die zweite Runde mit neuen Abnehmern brach am Ausgabenlimit des Kontos ab, siehe `ABNAHME.md`. Ob die behobenen Punkte einem fremden Blick standhalten, ist deshalb nicht belegt.
- **Kein Mensch hat das Labor bedient.** Der Weg von Maus und Tastatur bis zum Werkzeug ist mit nachgestellten Eingaben geprüft (Szene `echte-maus`), auch in der fertigen Fassung. Ob sich das Bauen gut anfühlt, kann nur Leon sagen.
- **Ich habe den Ordner `repo` verändert.** Gleich zu Beginn lief dort ein `git pull --ff-only` (5086ae0 auf 03d603c), bevor ich die Regel gelesen hatte. Sonst ist dort nichts angefasst, `Ideen` ist unberührt.
- **Eine Kreuzung abreißen nimmt alle Stücke mit, die an ihr enden,** also auch eine lange Straße bis zur nächsten Kreuzung. Die Vorschau zeigt das in Rot. Ob das so gewollt ist, muss Leon entscheiden.
- **Jede Straße ohne Anschluss trägt ein Schild,** auch die erste, die man zieht. Das folgt Regel 6, kann aber stören.
- **Die Hilfslinie beim Straßenbau liegt in der Achse der neuen Straße** und sieht aus wie eine durchgezogene Mittellinie.
- **Kreuzungen sind groß** (Eckradius 12 m nach R22). Der Typwechsel einer Straße verschiebt die Haltelinien der anderen Arme.
- Aussehen: Die Stirnseite der Kaimauer ist im Schatten fast schwarz. Ein Kran steht auf der Beschriftung seines Abschnitts. In der Vorschau einer Mauer mit Ecken sind die Ecken heller. Die Schrift am Boden ist klein und entfällt aus der Ferne.
- Nicht gebaut: freie Kurve mit vier Klicks, Lagerreihen um 90 Grad drehen, Einrasten auf Parallelen, Wendeplatz.

## Was geht

Alle acht Teile sind gebaut: Karte mit Naturufer, Kamera und Bilder per Befehlszeile. Straßen (gerade, Bogen, freie Kurve, drei Arten, Kreuzungen, Typwechsel, Stück abreißen). Kaimauer mit Ecken, Becken, Hinterfüllung und sauberen Enden. Terminalfläche. Containerlager, Halde, Parkplatz in beliebigem Winkel. Mobilkran und Greiferkran. Verschieben, Größerziehen, Abreißen, Rückgängig und Wiederholen.

- **Prüfung im Kern:** 12.000 zufällige Eingriffe, 6.544 ausgeführt und geprüft, 636.507 Höhen verglichen, 0 Abweichungen. 5.543 unmögliche Formen abgelehnt, kein Abbruch.
- **Bilder:** 231 Bilder aus dem laufenden Programm zu 35 Szenen. In jeder echten Szene ist der Vergleich nach Rückgängig leer (0 Bildpunkte). Die Nullprobe ist leer, ein um 1 m versetzter Kran zeigt 662 Bildpunkte.
- **Leons vier Szenen** (`leon1` bis `leon4`): in der ersten Runde alle bestanden. Es entsteht nur, was gebaut wird, Vorschau und Ergebnis decken sich.
- **Zwei absichtlich falsche Szenen** (`strasse-nord`, `lager-ost`) haben die Abnehmer der ersten Runde beide gefunden.

## Selbst entschieden

Die ganze Liste steht in `README.md`. Die wichtigsten Punkte für Leon:

- Land und Kai liegen 3 m über dem Wasser, das Becken ist 50 m breit und 8 m tief, dahinter wird 40 m aufgefüllt.
- Ein Schiff braucht 100 m gerade Kante. Kürzere Abschnitte zeigen „kein Schiff“, Krane dürfen trotzdem dorthin.
- Lager, Halde und Parkplatz haben ein festes Muster ab der zuerst gezogenen Kante und wachsen nur nach hinten.
- Was fehlt, steht als gelbes Schild am Bauwerk, und die Vorschau ist dann gelb statt blau.
- Abreißen wird nur abgelehnt, wenn danach etwas im Wasser oder auf schiefem Boden stünde. Krane gehen mit der Mauer.
- Aus R21 und R22 übernommen: Straßenbreiten, Halbmesser, Kreuzungsform, Einrasten in Bildpunkten mit festem Rang, Winkelhilfe, das Lagermuster, das Verfahren mit Vergleichsbildern.

## Starten

Doppelklick auf `G:\Coding Workspace\Portsim\labor-bauen\Baulabor.exe`. F1 zeigt die Bedienung, die Tasten 1 bis 9, V und X wählen das Werkzeug.
Neu bauen: `powershell -ExecutionPolicy Bypass -File labor\bauen\bauen.ps1 -Ziel "G:\Coding Workspace\Portsim\labor-bauen"`.
Bilder neu aufnehmen: `powershell -ExecutionPolicy Bypass -File labor\bauen\bilder.ps1`.
