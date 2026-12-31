# Bilder für die Abnahme

Alle Bilder stammen aus dem laufenden Baulabor. `bilder.ps1` nimmt sie nach den Skripten in `szenen/` neu auf.
Beurteilt werden sie nur anhand von `docs/BAUEN.md`. Stand: dritte Runde (Auftrag O).
Die zwölf Abläufe mit echten Mausbewegungen liegen nicht hier, sondern in `../ablaeufe/`, die Seite `../ablaeufe.html` spielt sie ab.

## Wie die Bilder heißen

Jede Szene hat einen Namen, die Bilder dazu heißen `<Szene>-…`:

| Endung | Was zu sehen ist |
|---|---|
| `-a` | vorher, aus der Nähe |
| `-b` | die Vorschau vor dem Klick, mit Mauszeiger |
| `-c` | nach dem Klick, Werkzeug weggelegt |
| `-d` | nach Rückgängig |
| `-diff-ac` | senkrecht von oben, der ganze Hafen oder bei den Szenen an der Landstraße (Abriss, Kreuzungen, Parken, Einfahrten) ein Ausschnitt von etwa 400 m um die Baustelle: grau ist, was zwischen vorher und nachher gleich blieb, grell rosa jeder Bildpunkt, der sich geändert hat |
| `-diff-ad` | dasselbe zwischen vorher und nach Rückgängig |

Die Bilder von oben sind ohne Oberfläche und ohne Zeiger aufgenommen, das Wasser steht dabei still.
Wie viele Bildpunkte sich geändert haben, steht in `differenzen.txt`. Gezählt wird genau. Gezeichnet ist jeder geänderte Bildpunkt als rosa Fleck von 5 × 5 Bildpunkten, damit auch ein einzelner zu sehen ist. Weitere Bilder einer Szene sind unten genannt.

Der Hafen, in dem die meisten Szenen spielen: eine Kaimauer mit Knick (Abschnitt 1a schräg, 1b gerade), dahinter eine Terminalfläche mit einer eigenen Straße, im Norden eine Landstraße.
Manche Dateien enthalten zwei Szenen hintereinander, jede mit eigenen Bildern `-a` bis `-d`.

## Was man zum Lesen der Bilder wissen muss

- **Farben der Vorschau.** Blau: wird so gebaut. Gelb: wird gebaut, aber dem Bauwerk fehlt etwas. Rot: geht nicht, oder wird abgerissen. Eine Straße ohne Anschluss ist beim Ziehen blau, ihr offenes Ende zeigt der leere Ring.
- **Hell getönt** ist beim Bauen die Straße, an die angeschlossen wird. Beim Abreißen gibt es das nicht: Was bleibt, steht in der Vorschau schon so da wie nach dem Klick, und am Zeiger steht, was aus einer Kreuzung wird („Die Kreuzung entfällt, die Straße läuft dort durch“).
- **Vorschau beim Abreißen.** Bei Straßen und Kreuzungen ist rot genau der Belag, der nach dem Klick fehlt, nicht mehr und nicht weniger. Alles andere steht schon so da wie nach dem Klick: Eine Kreuzung hat ihre neue Form, ein Nachbarstück seine neue Länge, der Boden zeigt Ufer und Böschung von danach. Was sonst wegfällt (Lager, Halde, Parkplatz, Mauer, Terminal, Kran), bleibt stehen und ist rot getönt. Die rote Fläche vor und hinter einer Mauer ist das Becken und der aufgefüllte Boden, die mit ihr verschwinden. Wer `-b` (Vorschau) neben `-c` (nach dem Klick) legt, muss dort Gras sehen, wo es rot war, und nirgends sonst etwas anderes.
- **Gelbe Symbole mit Ausrufezeichen** hängen an einem Bauwerk, dem etwas fehlt. Den Satz dazu zeigt das Labor erst beim Draufzeigen, oben steht, wie viele Hinweise es gibt. Liegen Symbole dichter als 36 Bildpunkte, steht eines mit einer Zahl da. Sie gehören zum Bauwerk und erscheinen deshalb auch in den Vergleichsbildern von oben.
- **Die beiden Straßen des Hafens** sind mit keiner anderen verbunden und tragen deshalb von Anfang an ein solches Symbol.
- **Ring am Straßenende.** Gefüllt und leuchtend: Hier schließt die Straße an. Leer: Das Ende bleibt offen.
- **Am Boden beim Straßenbau:** ein Winkelbogen mit Gradzahl (grün bei genau 90 Grad), die Länge an der Mitte, bei Kurven der Halbmesser, kleine Ringe alle 10 m auf der Linie. Eine kräftige helle Linie ist die Hilfslinie, an der die Maus gerade einrastet, blasse sind in der Nähe. Am Zeiger steht in einem Wort, woran es einrastet („senkrecht“, „in Verlängerung“, „parallel, 40 m Abstand“, „durch die Gasse“).
- **Die Leiste oben in der Mitte** zeigt die letzte Meldung, nur ihre erste Zeile, und geht nach 2,5 Sekunden.
- **Container im Lager** sind Beispiele zur Ansicht. Ein Lager, dem etwas fehlt, bleibt leer.
- **Becken, Böschung und Steinschüttung** neben einer Kaimauer oder Terminalfläche gehören zu diesem Bauwerk. Ein Klick darauf fasst das Bauwerk.
- **Eine Kreuzung** ist die Fläche, an der drei oder mehr Stücke enden. Ein Stück reicht von Kreuzung zu Kreuzung. Liegen zwei Kreuzungen dicht beieinander, bilden sie eine gemeinsame Form ohne Engstelle dazwischen. Jede Form hat genau eine **durchgehende Straße**: die breiteste, bei gleicher Breite die ältere. Knickt sie an der Kreuzung um mehr als 30 Grad ab, gilt sie nicht mehr als durchgehend. Ihre Mittelstriche laufen durch die Kreuzung, ihre **Randlinie** läuft gestrichelt vor jeder Einmündung weiter. An allen anderen Armen wird gewartet, sie haben eine **Haltelinie** (dicker Querstrich). Die kurzen Stücke im Inneren einer gemeinsamen Form sind Kreuzungsfläche ohne eigene Markierung, in der Bau-Vorschau sind sie nicht blau. Die Ecken sind je nach Straßenart verschieden rund.
- **Lager und Straße.** Ein Containerlager hat eigenen Boden nur unter den Stellplätzen, keinen Rahmen, keine Pfosten, keine Pfeile. Die Gasse dazwischen ist offen: Eine gerade Straße läuft der Länge nach hindurch, oder sie endet an der Gasse. Ein großer Parkplatz hat die Einfahrten, die der Spieler setzt. Beim Straßenbau leuchtet die Einfahrt oder Gasse, auf die der Zeiger zeigt, und am Zeiger steht, wo die Straße anschließt.
- **Parken.** Drei Arten: Parkstreifen an einer Straße entlang, freie Abstellfläche mit beliebigen Ecken, großer Parkplatz mit Einfahrten. Jede hat einen Zweck, der am Boden steht: `ZUGMASCHINEN`, `LKW WARTEN`, `PKW`. Das Werkzeug heißt in der Leiste „7 Parken“, die Art (auch „Einfahrt“) wählt man in der Zeile darüber. Fehlt die Zufahrt, wird trotzdem gebaut, und ein Schild sagt, was fehlt.
- **Kreis am Kran.** Ein Kreis, so groß wie die Reichweite: der ganze Platz zum Drehen. Grün, solange kein anderer Kran darin steht, sonst gelb, bei beiden Kranen. Ein Schild gibt es dafür nicht. Rot wird der Kreis nie: Rot ist nur der Standplatz, wenn er schon belegt ist.
- **Wand am Beckenrand.** Am Ende einer Mauer, das an Land liegt, bleibt der Strand, wie er war. Wo er höher steht als die Sohle, hält eine Wand den Boden. Ihre Oberkante folgt dem Gelände und läuft unter Wasser aus. Endet eine Mauer im Wasser, liegt um ihr Ende eine Steinschüttung, die über die Kaikante hinausragt.

## Die Szenen

### Leons vier Szenen

| Szene | Was der Spieler tut und was gelten soll |
|---|---|
| `leon1` | Eine schräge Straße von links ins Terminal ziehen. Es entsteht nur diese Straße, Lager, Kran und Terminal bleiben, wie sie sind. |
| `leon2` | Ein Containerlager neben eine Straße setzen. Die Straße bleibt, wie sie ist, das Lager bringt seine Gassen selbst mit. |
| `leon3` | Einen Greiferkran an die geknickte Mauer stellen, auf Abschnitt 1b. |
| `leon4` | Eine schräge Kaimauer am Naturufer ziehen. Weitere Bilder: `-ende-west`, `-ende-ost`, `-vom-wasser`. |

### Leons fünf Situationen (Abschnitt 9)

| Szene | Was der Spieler tut und was gelten soll |
|---|---|
| `abriss-neben` | Eine Straße neben einer Kreuzung abreißen. Rot ist nur ihr Belag und das Stück der Kreuzung, das mit ihr entfällt. Die Kreuzung daneben bleibt, wie sie ist. |
| `abriss-einmuendung` | Eine Seitenstraße abreißen, die in die Landstraße mündet. Die Kreuzung fällt weg, die zwei Stücke der Landstraße werden wieder eins und eines verliert dabei seine Nummer. Rot ist nur die Seitenstraße mit ihrer Trompete, die Landstraße bleibt. Weiteres Bild: `-oben`. |
| `abriss-zwischen` | Das kurze Stück zwischen zwei Kreuzungen abreißen, die eine gemeinsame Form haben. |
| `abriss-arm` | Einen Arm abreißen, an dem gewartet wird. Die Landstraße läuft danach durch. |
| `abriss-kreuzung` | Eine Kreuzung abreißen. Mit ihr fallen die Stücke, die an ihr enden. Die Nachbarkreuzung behält ihre übrigen Arme. |
| `parkplatz-einfahrt` | Eine Einfahrt an den Rand eines großen Parkplatzes setzen. Solange keine Straße an ihr endet, sagt das Schild, was fehlt. |
| `parkplatz-strasse` | Eine Straße von der Einfahrt des Parkplatzes zur Landstraße ziehen. `-zeigen`: Die Einfahrt leuchtet vor dem Klick. Die Straße geht ohne Kante in den Parkplatz über. |
| `parkplatz-schraeg` | Dasselbe schräg. Weiteres Bild: `-oben`. |
| `lagergasse` | Eine Straße auf die Gasse eines Containerlagers zu ziehen. Die Gasse hat keine Pfosten und keinen Rahmen mehr, der Belag der Straße geht weich in sie über. `-zeigen`: Die Gasse leuchtet vor dem Klick, am Zeiger steht „durch die Gasse“. |
| `lagergasse-schraeg` | Dasselbe mit einer Straße, die schräg auf die Gasse zuläuft. Weiteres Bild: `-oben`. |
| `vier-strassen` | Vier Straßen auf engem Raum: zwei Querstraßen 26 m auseinander über die Landstraße, dazu eine schräge, die zwischen den beiden Kreuzungen alle drei Straßen schneidet. `-a` zeigt den Zustand vor allen drei Straßen, `-b` die Vorschau der schrägen. Es entsteht eine gemeinsame Form: Die Landstraße geht durch, an den sechs anderen Armen wird gewartet. Weiteres Bild: `-oben`. |

### Kreuzungen, Parken, Krane, Küste (zweite Runde)

| Szene | Was der Spieler tut und was gelten soll |
|---|---|
| `eckradius` | Einbahn, zwei Spuren und vier Spuren münden nebeneinander in die Landstraße. Jede Einmündung hat ihren eigenen Eckradius, Haltelinien nur an den einmündenden Straßen. Weiteres Bild: `-oben`. |
| `parkstreifen` | Stellplätze für Autos an der Landstraße entlangziehen. `-anfang`: der erste Klick. Weiteres Bild: `-oben`. |
| `parkstreifen-lkw` | Ein Streifen für wartende Lkw an der Landstraße, längs zur Straße. Der Streifen für Autos aus der Szene davor ist dabei wieder zurückgenommen. |
| `parkstreifen-bogen` | Ein Streifen an einer gebogenen Straße. Er folgt dem Bogen. |
| `abstellflaeche` | Eine freie Abstellfläche mit vier schiefen Ecken für Zugmaschinen. `-wahl`: angeklickt, mit den Knöpfen für den Zweck. `-autos`: umgewidmet für Autos. |
| `parkplatz-gross` | Ein großer Parkplatz für wartende Lkw. Ohne Einfahrt wird er gebaut und zeigt, was fehlt (`-c`). `-einfahrt-vorschau`, `-einfahrten` (zwei gesetzt), `-einfahrt-weg` (Vorschau beim Wegnehmen), `-wahl`, `-autos` (umgewidmet). |
| `kran-ringe` | `-b`: Mobilkran vor dem Klick, ein Kreis in der Größe der Reichweite, grün. `-eng`: Ein Greiferkran dicht daneben, beide Kreise gelb, gebaut wird trotzdem, ohne Schild. `-belegt` und `-belegt-meldung`: Der Standplatz ist belegt, das wird abgelehnt. `-c` zeigt beide Krane. `-wahl`: der angeklickte Kran mit seinem Kreis. `-oben`: beide von oben. |
| `kueste-gerade` | Eine Kaimauer fast längs zum Ufer. Der Strand läuft an beiden Enden glatt an die Mauer. Weitere Bilder: `-west`, `-ost`, `-west-oben`, `-ost-oben`. |
| `kueste-schraeg` | Eine Mauer schräg zum Ufer, ein Ende an Land, eines im Wasser. Weitere Bilder wie oben. |
| `kueste-knick` | Eine Mauer mit Knick. Weitere Bilder: `-west`, `-ost`. |
| `einfahrt-lager-weg` | Ein Lager abreißen, an dessen Gasse eine Straße anschließt. Die Straße bleibt und zeigt, dass ihr der Anschluss fehlt. |
| `einfahrt-strasse-weg` | Die Straße an der Lagergasse abreißen. Rot ist nur ihr Belag samt Übergang. |
| `einfahrt-umwidmen` | Den Parkplatz für Autos umwidmen, während eine Straße an seiner Einfahrt endet. Die Einfahrt wird schmaler, die Straße bleibt. |
| `einfahrt-besetzt` | Eine Einfahrt wegnehmen, an der eine Straße endet. Das wird abgelehnt: Die Straße reicht bis in den Rand des Parkplatzes, ohne Einfahrt stünden beide ineinander. `-meldung` zeigt Ort und Abhilfe. Rot ist in `-b` die Straße, die im Weg ist. |

### Straßen

| Szene | Was der Spieler tut und was gelten soll |
|---|---|
| `vorbei` | Eine Straße dicht an der Landstraße vorbeiziehen. Sie schließt nicht an, weil der Spieler nicht auf die Landstraße zeigt. |
| `kreuzen` | Eine Straße quer über die Landstraße ziehen. Am Treffpunkt entsteht eine Kreuzung. |
| `anschliessen` | Eine Straße an die Landstraße anschließen. Der Anschlusspunkt leuchtet vor dem Klick. |
| `mitte` | Zwei Querstraßen teilen die Landstraße in drei Stücke. Das mittlere wird abgerissen. Die beiden äußeren und die Querstraßen bleiben, aus den beiden Kreuzungen werden Einmündungen mit drei Armen. |
| `typ` | Die Art einer Straße ändern, aus zwei Spuren werden vier. `-auswahl` zeigt die gewählte Straße mit den Knöpfen. `-b` ist die Vorschau: Die Maus steht auf dem Knopf „Vier Spuren“ (im Skript nachgestellt, deshalb ohne Zeiger am Knopf), die Straße zeigt blau, wie sie danach aussieht. |
| `daneben` | Eine Straße knapp vor der Landstraße enden lassen. `-offen`: Der Zeiger steht daneben, das Ende bleibt offen. `-trifft`: Der Zeiger steht auf der Landstraße, der Anschlusspunkt leuchtet. Gebaut wird die Straße mit offenem Ende, die Landstraße bleibt unberührt. |
| `bogen` | Eine Straße im Bogen aus dem Ende der Landstraße weiterführen: Anfang, Richtungspunkt, Ende. `-richtung`: nach dem zweiten Klick stehen beide Schenkel und der Winkel dazwischen da. |
| `bogen-kurve` | Eine freie Kurve von der Landstraße weg ziehen, jeder Klick baut ein Stück glatt an. `-weiter`: das zweite Stück vor dem Klick, mit beiden Richtungen und der Drehung als Winkel. |
| `knoten` | Eine Kreuzung verschieben, die Straßen daran gehen mit. Weiteres Bild: `-griff`. |
| `knoten-biegen` | Ein gerades Straßenstück an einer Kreuzung zur Kurve biegen. Die Kreuzung passt sich dem gebogenen Arm an. |
| `hilfslinie` | `-rastet`: Der Zeiger rastet im rechten Winkel ein, die Hilfslinie ist da. `-frei`: Der Zeiger steht daneben, keine Hilfslinie. Gebaut wird nichts. |
| `strasse-nord` | Eine Straße nördlich der Landstraße ziehen. Es entsteht nur diese Straße. |

### Kaimauer, Terminal, Krane

| Szene | Was der Spieler tut und was gelten soll |
|---|---|
| `kai-ecken` | Eine Kaimauer mit zwei Ecken ziehen: ein Bauwerk mit den Abschnitten 1a, 1b, 1c. Weitere Bilder: `-vom-wasser`, `-knick`, `-krane` (je ein Kran an 1a, am kurzen 1b und an 1c), `-1a` und `-1c` (Beschriftung der Abschnitte aus der Nähe). |
| `kai-ablehnung` | Eine Kaimauer mit zu spitzer Ecke und ein Kran auf besetztem Platz werden abgelehnt. `-b` zeigt die rote Vorschau der Ecke, `-ecke` die Meldung nach dem Klick. Danach wird die Mauer mit flacher Ecke gebaut und ein Mobilkran gesetzt. `-kran-vorschau` und `-kran` zeigen den abgelehnten zweiten Kran vor und nach dem Klick. `-c` zeigt, was gebaut wurde: Mauer und ein Kran. |
| `kai-abreissen` | Eine Kaimauer bauen und wieder abreißen. `-b` ist die Vorschau des Abrisses: Rot ist die Mauer mit Becken, aufgefülltem Boden und der Steinschüttung an ihren Enden. Das Ufer ist danach wie vorher (`-a` gegen `-c`). |
| `ohne-anschluss` | Ein Greiferkran an einem Abschnitt, der für ein Schiff zu kurz ist, ein Lager ohne Terminalfläche, eine Straße ohne Anschluss. Alles wird gebaut, und das Bauwerk zeigt, was fehlt. Weitere Bilder: `-kran`, `-lager`, `-strasse`. |
| `wasser` | Eine Straße ins Wasser ziehen. Das wird abgelehnt. `-c-meldung` zeigt Meldung und Markierung direkt nach dem Klick. |
| `auswahl` | Alles Sichtbare anklicken: `-strasse`, `-kreuzung`, `-kaimauer`, `-becken` (das Becken gehört zur Mauer), `-terminal`, `-lager`, `-kran`. Danach abreißen: `-abreissen-kran`, `-abreissen-lager`, `-abreissen-kaimauer`, `-abreissen-kreuzung` zeigen jeweils die Vorschau. `-abreissen-kaimauer-danach` und `-terminal-kante` zeigen, was nach dem Abriss der Mauer bleibt: Die Terminalfläche hält ihren Boden selbst, am Rand liegt eine Steinschüttung. Mit der Kreuzung gehen alle vier Stücke, die an ihr enden. |
| `abreissen` | Lager, Halde, Parkplatz, Kaimauer mit zwei Kranen und Terminalfläche nacheinander abreißen, dann fünfmal Rückgängig. Weitere Bilder: `-wahl-greiferkran`, `-wahl-halde`, `-wahl-parkplatz` (angeklickt), `-lager-vorschau`, `-halde-vorschau`, `-parkplatz-vorschau`, `-kaimauer-vorschau`, `-terminal-vorschau` (rot ist, was der Klick wegnimmt). |
| `zehn` | Zehn Dinge bauen, dann zehnmal Rückgängig. |
| `nullprobe` | Nichts tun und zweimal aufnehmen. |
| `empfindlich` | Einen Kran um 1 m versetzen. So wenig muss der Vergleich von oben zeigen. |
| `teil1-…` | Die leere Karte: Übersicht, schräges Ufer, nah am Wasser, Draufsicht mit Raster, Abend. |

### Lager, Halde, Parkplatz

| Szene | Was der Spieler tut und was gelten soll |
|---|---|
| `lager-schraeg` | Ein Containerlager im Winkel von 30 Grad an eine schräge Terminalkante setzen. Weiteres Bild: `-nah`. |
| `lager-klein` | Ein Containerlager aufziehen, das zu klein ist. Das wird abgelehnt. `-c-meldung` zeigt Meldung und Markierung direkt nach dem Klick. |
| `lager-laenger` | Ein Containerlager nachträglich verlängern. `-griff` zeigt die gefasste Kante. Was steht, bleibt stehen. |
| `halde-parkplatz` | Eine Halde und einen Parkplatz auf die Terminalfläche setzen. `-b` ist die Vorschau der Halde, `-b2` die des Parkplatzes. |
| `ueberbauen` | Eine Halde über ein Lager ziehen. Das wird abgelehnt. `-c-meldung` zeigt Meldung und Markierung direkt nach dem Klick. |
| `verschieben` | Ein Lager verschieben und drehen. |
| `verschieben-kran` | Einen Mobilkran an der Mauer versetzen. |
| `lager-ost` | Ein Containerlager im Osten der Terminalfläche bauen, dann Rückgängig. Danach steht alles wie vorher. |

### Bedienung

| Szene | Was der Spieler tut und was gelten soll |
|---|---|
| `echte-maus-…` | Dieselben Schritte mit echten Maus- und Tastenereignissen statt Skriptaufrufen: Straße, Lager und Kran bauen, abreißen, auswählen. Zuletzt die Art einer Straße ändern: `-6-typ-vorschau` mit der Maus auf dem Knopf „Vier Spuren“, `-7-typ` nach dem Klick, die Maus wieder auf dem Lager. Zeigt, dass der Weg vom Fenster bis zum Werkzeug geht. |
