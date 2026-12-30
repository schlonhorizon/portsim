# Baulabor: Ergebnis

Auftrag A aus `docs/NACHT.md`, Stand 2026-12-30. Einzelheiten zur Abnahme in `ABNAHME.md`, Bedienung und eigene Entscheidungen in `README.md`.

## Mängel

- **Kein Mensch hat das Labor bedient.** Der Weg von Maus und Tastatur bis zum Werkzeug ist mit nachgestellten Eingaben geprüft (Szene `echte-maus`), auch in der fertigen Fassung. Ob sich das Bauen gut anfühlt, kann nur Leon sagen.
- **Offene Frage zu Regel 1:** Ändert man die Art einer Straße oder reißt ein Stück ab, wird die Kreuzung an ihrem Ende größer, kleiner oder entfällt. Die anderen Arme enden dann ein paar Meter früher oder später. Die Vorschau zeigt das, zwei Abnehmer nennen es einen Grenzfall.
- **Drei Szenen sind nach ihrem letzten fremden Urteil noch in Kleinigkeiten geändert** (`mitte`, `auswahl`, `echte-maus`: ein doppelter Hinweis, zwei Bildausschnitte). Das habe nur ich geprüft.
- **Ich habe den Ordner `repo` verändert.** Gleich zu Beginn lief dort ein `git pull --ff-only` (5086ae0 auf 03d603c), bevor ich die Regel gelesen hatte. Sonst ist dort nichts angefasst, `Ideen` ist unberührt.
- **Eine Kreuzung abreißen nimmt alle Stücke mit, die an ihr enden,** also auch eine lange Straße bis zur nächsten Kreuzung. Die Vorschau zeigt das in Rot. Ob das so gewollt ist, muss Leon entscheiden.
- **Jede Straße ohne Anschluss trägt ein Schild,** auch die erste, die man zieht. Das folgt Regel 6, kann aber stören.
- **Beim Abreißen blendet die Vorschau den Boden und die Nachbarn schon auf den Stand danach um,** solange der Zeiger auf dem Bauwerk steht. Das ist Regel 4 wörtlich, aber ungewohnt.
- **Kreuzungen sind groß** (Eckradius 12 m nach R22). Die Hilfslinie beim Straßenbau sieht aus wie eine Mittellinie.
- Aussehen: Die Schrift am Boden ist klein. Schilder benachbarter Straßen überlappen. Hinter der Auffüllung einer Mauer bleibt alter Strand sichtbar. Die Stirnseite der Mauer ist im Schatten fast schwarz.
- Bilder fehlen für Halde und Parkplatz schräg oder verschoben, Kran von Abschnitt zu Abschnitt, Einbahn. Die Prüfung im Kern deckt das ab.
- Nicht gebaut: freie Kurve mit vier Klicks, Lagerreihen um 90 Grad drehen, Einrasten auf Parallelen, Wendeplatz.

## Was geht

Alle acht Teile sind gebaut: Karte mit Naturufer, Straßen mit Kreuzungen, Kaimauer mit Ecken und Becken, Terminalfläche, Containerlager, Halde, Parkplatz, zwei Krane, Verschieben, Abreißen, Rückgängig.

- **Prüfung im Kern:** 12.000 zufällige Eingriffe, 6.544 ausgeführt und geprüft, 636.507 Höhen verglichen, 0 Abweichungen. 5.543 unmögliche Formen abgelehnt, kein Abbruch.
- **Bilder:** 246 Bilder aus dem laufenden Programm zu 36 Szenen. In jeder echten Szene ist der Vergleich nach Rückgängig leer (0 Bildpunkte). Die Nullprobe ist leer, ein um 1 m versetzter Kran zeigt 682 Bildpunkte.
- **Abnahme der Bilder:** vier Durchgänge mit acht fremden Abnehmern, die nur `docs/BAUEN.md` und die Bilder kannten. Im letzten Urteil besteht jede echte Szene, die meisten mit kleineren Mängeln. Was sie fanden und was daraus wurde, steht in `ABNAHME.md`.
- **Leons vier Szenen** (`leon1` bis `leon4`): in beiden vollen Runden bestanden. Es entsteht nur, was gebaut wird, Vorschau und Ergebnis decken sich.
- **Zwei absichtlich falsche Szenen** (`strasse-nord`, `lager-ost`) haben die Abnehmer in jedem Durchgang gefunden.

## Selbst entschieden

Die ganze Liste steht in `README.md`. Die wichtigsten Punkte für Leon:

- Ein Schiff braucht 100 m gerade Kante. Kürzere Abschnitte zeigen „kein Schiff“, Krane dürfen trotzdem dorthin.
- Lager, Halde und Parkplatz haben ein festes Muster ab der zuerst gezogenen Kante und wachsen nur nach hinten.
- Was fehlt, steht als gelbes Schild am Bauwerk, und die Vorschau ist dann gelb statt blau.
- Abreißen wird nur abgelehnt, wenn danach etwas im Wasser oder auf schiefem Boden stünde. Krane gehen mit der Mauer.
- Die Art einer Straße ändert man in ihrer Tafel. Steht die Maus auf dem Knopf, zeigt die Straße blau, wie sie danach aussieht.
- Aus R21 und R22 übernommen: Straßenbreiten, Halbmesser, Kreuzungsform, Einrasten in Bildpunkten mit festem Rang, Winkelhilfe, das Lagermuster, das Verfahren mit Vergleichsbildern.

## Starten

Doppelklick auf `G:\Coding Workspace\Portsim\labor-bauen\Baulabor.exe`. F1 zeigt die Bedienung, die Tasten 1 bis 9, V und X wählen das Werkzeug.
Neu bauen: `powershell -ExecutionPolicy Bypass -File labor\bauen\bauen.ps1 -Ziel "G:\Coding Workspace\Portsim\labor-bauen"`.
Bilder neu aufnehmen: `powershell -ExecutionPolicy Bypass -File labor\bauen\bilder.ps1`.
