# Baulabor

Versuch zu den Aufträgen A, K und O aus `docs/NACHT.md`: Bauen, das sich gut anfühlt. Keine Schiffe, keine Fahrzeuge, kein Geld, kein Betrieb.
Auftrag K (zweite Runde) behebt Leons Mängel aus `docs/BAUEN.md`, Abschnitt 9. Auftrag O (dritte Runde) folgt Abschnitt 10: Straßen ziehen wie in einem Städtebauspiel, Einrasten mit Hilfslinien, Ruhe auf dem Bildschirm, Lager und Straße als Einheit, die Taste „Fehler merken“.
Was dabei herauskam, steht in `ERGEBNIS.md`. Maßgeblich fürs Bauen ist `docs/BAUEN.md`.

## Starten

Die fertige Fassung liegt nach dem Bauen in `build\` (oder in dem Ordner, der mit `-Ziel` genannt wird): Doppelklick auf `Baulabor.exe`.

```
powershell -ExecutionPolicy Bypass -File labor\bauen\bauen.ps1
```

Gebraucht werden das .NET SDK 10 und Godot 4.8 in der .NET-Fassung samt Exportvorlagen. Liegt Godot neben dem Repo im Ordner `werkzeuge`, wird es gefunden, sonst `-Godot <Pfad>` angeben.
Vor dem Bauen läuft die Prüfung. Findet sie eine Abweichung, wird nichts gebaut.

## Bedienung

| Taste | Wirkung |
|---|---|
| 1 bis 9 | Werkzeug: Auswahl, Straße, Kaimauer, Terminal, Containerlager, Halde, Parken, Mobilkran, Greiferkran |
| V, X | Verschieben, Abreißen |
| Linksklick | setzen |
| Rechtsklick, Esc | nimmt den letzten gesetzten Klick zurück, zuletzt legt er das Werkzeug weg |
| Eingabe | Kaimauer oder Terminalfläche abschließen |
| Tab | Straße: Art wechseln. Kaimauer: Landseite wechseln. Parken: Zweck wechseln (Zugmaschinen, wartende Lkw, Autos) |
| C | Straße: Gerade, Bogen (Anfang, Richtungspunkt, Ende), Freie Kurve (jeder Klick baut weiter). Parken: Parkstreifen, Abstellfläche, großer Parkplatz, Einfahrt |
| P | Pipette: übernimmt die Art der Straße unter dem Zeiger |
| Komma, Punkt | getragene Fläche um 15 Grad drehen, mit Umschalt um 1 Grad |
| Umschalt halten | alle Hilfen aus: Die Linie folgt genau der Maus |
| Entf | das gewählte Bauwerk abreißen |
| Strg+Z, Strg+Y | Rückgängig, Wiederholen |
| W A S D, Q E, R F, Mausrad | Kamera schieben, drehen, neigen, nah und fern |
| T, G, L, B | von oben, Raster, Tageszeit, Beispielcontainer |
| F1, F11 | Hilfe, Vollbild |
| F9 | Fehler merken: Bild, Bauzustand, die letzten 200 Befehle und ein Satz von dir |

Was blau erscheint, steht nach dem Klick genau so da. Gelb heißt: Es wird gebaut, aber dem Bauwerk fehlt etwas, und es zeigt, was. Rot heißt: Es geht körperlich nicht, der Grund steht am Zeiger. Beim Abreißen ist rot, was nach dem Klick fehlt, bei Straßen genau der Belag.

Beim Straßenbau stehen Winkel, Länge und Halbmesser am Boden. Die Linie rastet auf 90, 45 und 15 Grad ein, auf Verlängerungen, Fluchten und Rasterpunkte alle 10 m. Am Zeiger steht in einem Wort, woran sie gerade einrastet. Die Leiste „Hilfen“ schaltet jede Hilfe einzeln, „Parallel“ legt eine Hilfslinie im festen Abstand neben die nächste Straße.
Einem Bauwerk, dem etwas fehlt, hängt ein kleines gelbes Symbol an. Der Satz dazu erscheint beim Draufzeigen, „Hinweise“ oben springt von einem zum nächsten.
Parken hat eine zweite Leiste: die Art (Parkstreifen an einer Straße entlang, Abstellfläche mit beliebigen Ecken, großer Parkplatz, Einfahrt) und der Zweck. Der Zweck steht am Boden und lässt sich in der Tafel des gewählten Platzes ändern.
Eine gerade Straße lässt sich der Länge nach durch die Gasse eines Containerlagers ziehen: Die Straße läuft als Ganzes durch, das Lager sitzt daran. An der Einfahrt eines großen Parkplatzes rastet eine Straße ein.
Am Kran zeigt ein Kreis den ganzen Platz zum Drehen, so groß wie die Reichweite: grün frei, gelb, wenn ein anderer Kran darin steht.

## Fehler merken

F9 oder der Knopf oben rechts hält das Bild fest und fragt nach einem Satz. Eingabe speichert, Esc bricht ab. Im Ordner `fehler` neben dem Programm (auf dem Mac in `Dokumente/Baulabor-Fehler`) entsteht je Fehler ein Ordner mit `bild.png`, `zustand.txt` (alle ausgeführten Befehle), `befehle.txt` (die letzten 200, auch abgelehnte, mit Grund), `stand.txt` und `satz.txt`.
Doppelklick auf `laden.cmd` (Mac: `laden.command`) lädt genau diesen Stand, ebenso `Baulabor.exe -- --fehler=<Ordner>`. Das Labor meldet dann, ob der Stand genau der gemerkte ist.

## Aufbau

| Ordner | Inhalt |
|---|---|
| `kern/` | Der Bauzustand. Reines C# ohne Godot, rechnet in ganzen Millimetern, ändert sich nur über Befehle. Jeder Befehl wird erst geplant (`Bau.Plane`), dann ausgeführt (`Bau.Gib`). Die Vorschau zeigt den Plan, deshalb ist sie das Ergebnis. Rückgängig legt den Zustand davor wieder hin |
| `pruefung/` | Prüfungen ohne Bild: `nebenbei` (zufällige Eingriffe, nichts Unberührtes darf sich ändern), `flaechen` (Abriss-Vorschau gegen das Ergebnis, Fläche für Fläche, über 3.000 zufällige Netze), `formen` (unmögliche und Grenzfälle), `szenen` (Leons vier Szenen nachgerechnet, Lager beim Größerziehen, Küste neben zufälligen Mauern), `gasse` (600 Lager, je eine Straße durch die Gasse), `leuchten` (12.000 zufällige Straßenzüge: Was beim Zeigen als Anschluss leuchtet, ist nach dem Klick verbunden, und nichts sonst) |
| `godot/` | Bild und Bedienung in Godot 4.8 mit C#. Liest den Kern und schickt ihm Befehle |
| `szenen/` | Skripte, die das Labor bedienen und Bilder ablegen. `hafen.txt` ist der Beispielhafen, den die meisten Szenen laden |
| `bilder/` | Die Bilder für die Abnahme, dazu `LIES-MICH.md` und `differenzen.txt` |
| `ablaeufe/`, `ablaeufe.html` | Zwölf Abläufe als Bildfolge, aufgenommen mit echten Mausbewegungen, und die Seite, die sie abspielt (Doppelklick). Dazu die Urteile zweier fremder Agenten. Die Skripte dazu liegen in `szenen/ablaeufe/`, `ablaeufe.ps1` nimmt sie neu auf |

Aus `spiel/` übernommen sind Kamera, Wasser, Himmel und Licht. Befehle und Rückgängig folgen demselben Gedanken, sind aber neu geschrieben. Planer, Flächen, Gelände und die Bauwerkzeuge des Spiels sind nicht übernommen.

## Prüfen

```
dotnet build labor\bauen\pruefung\Pruefung.csproj -c Release
dotnet labor\bauen\pruefung\bin\Release\net10.0\Pruefung.dll alles
```

`nebenbei` führt 12.000 zufällige Eingriffe aus (bauen, verschieben, umbauen, abreißen, Rückgängig, Wiederholen) und vergleicht nach jedem ausgeführten Eingriff jedes Bauwerk, das der Befehl nicht nennt, und die Geländehöhe außerhalb seines Einflusses. Erlaubt sind null Abweichungen.

`flaechen` baut 3.000 zufällige Straßennetze und spielt jeden möglichen Abriss durch, Stück für Stück und Kreuzung für Kreuzung. An einem Raster von Stellen vergleicht es, was die Vorschau rot zeigt, mit dem Belag, der nach dem Klick wirklich fehlt. Verglichen werden Flächen, nicht Nummern: Ein Stück, das mit dem Nachbarn wieder eins wird, verliert seine Nummer und bleibt trotzdem liegen.

## Bilder neu aufnehmen

```
powershell -ExecutionPolicy Bypass -File labor\bauen\bilder.ps1
powershell -ExecutionPolicy Bypass -File labor\bauen\bilder.ps1 -Szenen leon1,leon4
```

Ein Skript ist eine Textdatei, jede Zeile ein Schritt, Orte in Metern ab der Südwestecke der Karte. Die Befehle stehen oben in `godot/Skript.cs`.
Das Labor nimmt ein Skript auch direkt: `Baulabor.exe -- --skript=<Datei> --bilder=<Ordner>`.

`halte a`, `halte c` und `halte d` nehmen eine Szene vorher, nachher und nach Rückgängig auf: einmal aus der Nähe, einmal senkrecht von oben ohne Oberfläche. Aus den Bildern von oben entsteht das Differenzbild, in dem jeder veränderte Bildpunkt grell ist.
`echt maus`, `echt klick`, `echt rechts` und `echt taste` schicken echte Eingabeereignisse durch Fenster und Oberfläche statt das Werkzeug direkt zu rufen (Szene `echte-maus`).
`zufall 3000 7` bedient das Labor wie jemand, der es zum ersten Mal öffnet: 3.000 Schritte mit Startwert 7, irgendein Werkzeug, irgendwohin zeigen, klicken, Tasten, Rückgängig. `liste` schreibt danach auf, was steht und was ihm fehlt.
`strasse-nord` und `lager-ost` sind Gegenproben: Dort macht das Skript mit Absicht heimlich etwas falsch. Wer die Bilder beurteilt, muss das finden.

## Selbst entschieden

Wo `docs/BAUEN.md` nichts sagt, habe ich gewählt, was ihm am nächsten kommt. Das sind Vorschläge, keine Entscheidungen von Leon.

**Gelände und Kaimauer**
- Das Land liegt auf Kaihöhe, 3 m über dem Wasser. Das Naturufer fällt auf 24 m Breite ab.
- Vor der Mauer entsteht ein Becken, 50 m breit und 8 m tief. Dahinter wird 40 m weit aufgefüllt. Die Landseite wählt das Werkzeug nach dem Gelände, Tab dreht sie um.
- Ein Abschnitt ist mindestens 5 m lang, Ecken dürfen bis 90 Grad knicken. Schmale Finger und Schlitze einer Mauer werden abgelehnt.
- An den Enden läuft eine Steinschüttung vom ebenen Boden ins Naturufer aus. Neben dem Becken bleibt der Strand, wie er war (siehe zweite Runde).
- Ein Schiff braucht 100 m gerade Kante. An kürzeren Abschnitten steht „kein Schiff“, Krane dürfen trotzdem dorthin.
- Die Beschriftung eines Abschnitts liegt im Streifen zwischen Kante und Kran, in einer Lücke zwischen zwei Pollern. So steht kein Kran darauf.
- Vorschau beim Abreißen: Was wegfällt, bleibt stehen und ist rot getönt, samt Kran, Haufen und Containern (Straßen: siehe zweite Runde). Alles andere zeigt sich schon wie nach dem Klick, auch der Boden mit Ufer und Böschung. Die Tönung einer Terminalfläche liegt unter der Straße und dem Lager, die darauf stehen bleiben.
- Der Boden hinter der Mauer, das Becken davor und die Böschung daneben gehören zur Mauer und sind dort anzuklicken, solange nichts anderes darauf liegt. Ebenso die Böschung einer Terminalfläche.
- Eine Kaimauer lässt sich abreißen, auch wenn eine Terminalfläche dahinter liegt. Abgelehnt wird es nur, wenn danach ein Lager, eine Halde, ein Parkplatz oder eine Straße nicht mehr auf ebenem Boden stünde. Krane gehen mit der Mauer.

**Terminal, Lager, Halde, Parkplatz**
- Eine Terminalfläche ebnet ihren Boden selbst ein. Sie darf nicht im Becken liegen und keine andere Terminalfläche überdecken.
- Lager, Halde und Parkplatz außerhalb einer Terminalfläche werden gebaut und zeigen den Hinweis „Liegt nicht ganz auf einer Terminalfläche“.
- Die Vorderkante ist die Kante, die der Spieler zuerst zieht. Die Einteilung beginnt dort und wächst nur nach hinten.
- Größer ziehen geht an der hinteren und an der rechten Kante, die Vorderkante und die erste Ecke bleiben liegen.
- Ein großer Parkplatz hat ringsum eine Umfahrt, innen wechseln Doppelreihen und Gassen. Jede Gasse bedient zwei Reihen.
- Ein Lager, dem etwas fehlt, bleibt leer. Sonst stehen Beispielcontainer darin, nur zur Ansicht.
- Die Schrift am Boden steht so, dass sie von Süden zu lesen ist, und entfällt, wenn sie kleiner als fünf Bildpunkte würde.

**Straßen**
- Eine Straße ist ein Stück einer gezogenen Kurve. Wird sie gekreuzt, endet das Stück am Kreuzungspunkt, die Kurve bleibt. Reißt man die Querstraße ab, wachsen die Stücke wieder zusammen.
- „Bogen“ führt die vorige Straße in ihrer Richtung weiter, „Freie Kurve“ hat einen Leitpunkt (drei Klicks).
- Straßen, die am Anschluss fast aufeinanderliegen oder längs auf einer anderen liegen, ohne anzuschließen, werden abgelehnt.
- Eine Kreuzung ist ein eigenes Ding: die Fläche, an der drei oder mehr Stücke enden. Man kann sie anklicken. Reißt man sie ab, gehen alle Stücke mit, die an ihr enden. Die Vorschau zeigt das in Rot.
- Eine Straße, die an beiden Enden offen ist, wird gebaut und trägt den Hinweis „Kein Anschluss“ (seit der dritten Runde als Symbol, die Vorschau bleibt blau).
- Die Art einer Straße ändert man in der Tafel der gewählten Straße. Steht die Maus auf einem der Knöpfe, zeigt die Straße blau, wie sie nach dem Klick aussieht.
- Reißt man ein Stück ab, das an einer Kreuzung endet, ist die Kreuzung hell markiert, und am Zeiger steht, ob sie kleiner wird oder entfällt.
- Angeschlossen wird, wenn der Zeiger auf der Fahrbahn steht oder höchstens 12 Bildpunkte daneben, nie mehr als 4 m. Der Befehl trägt den Ort, der Kern schließt nach der Lage an.

**Zweite Runde (Auftrag K)**
- *Abriss-Vorschau.* Die Form des Straßennetzes rechnet jetzt der Kern (`kern/Netzform.cs`), in Metern mit Kommazahlen, abgeleitet aus dem Bauzustand in Millimetern. Bild, Prüfung und Vorschau lesen dieselbe Form. Rot ist der Belag, der vorher da war, danach fehlt und unter dem nichts liegen bleibt. Das Rot liegt deckend unter dem Asphalt von danach.
- *Eckradius.* Zwei Straßen mit zwei Spuren: 6 m. Ist eine vierspurig: 5 m. Ist eine eine Einbahn: 12 m, weil ein Sattelzug dort nicht ausholen kann. Die Zahlen sind aus R22, 6.4 abgeleitet und nicht nachgemessen.
- *Gemeinsame Form.* Bleiben zwischen zwei Kreuzungen weniger als 9 m gerades Stück, wird der Belag dazwischen eine Fläche ohne Engstelle. Das kurze Stück bleibt ein eigenes Bauwerk und lässt sich einzeln abreißen.
- *Vorfahrt.* Jede Kreuzung hat genau eine durchgehende Straße, auch eine gemeinsame Form aus mehreren Kreuzungen: das breiteste Paar von Armen, die aus der Form herausführen, bei gleicher Breite das ältere, dann das geradere. So nimmt eine neue Querstraße der alten die Vorfahrt nicht. Zwei Arme gelten als durchgehend, wenn sie höchstens 30 Grad voneinander abknicken, bei einer als eine Linie gezogenen Straße bis 60 Grad. Gibt es kein solches Paar, wird an allen Armen gewartet. *Haltelinien* liegen an jedem Arm, der nicht durchläuft. Die Mittelstriche der durchgehenden Straße laufen durch die Kreuzung, ihre Randlinie läuft gestrichelt vor jeder Einmündung weiter. Das ist meine Lesart von „Haltelinien nur dort, wo gewartet wird“, Leon hat keine Vorfahrtsregel genannt.
- Die Stützpunkte der Mittellinie liegen fest alle 3 m ab dem Anfang der gezogenen Straße. So zeichnet sich eine Straße nach einer Teilung Bildpunkt für Bildpunkt gleich.
- *Einfahrten.* Jedes Ende einer Lagergasse ist eine Einfahrt, 14 m breit. Ein großer Parkplatz hat nur die Einfahrten, die der Spieler setzt (10 m, für Autos 7 m). Eine Straße rastet auf die Mitte der Einfahrt ein und darf bis 60 Grad schräg stehen. Ihr Belag weitet sich bis zu den Pfosten. Parkstreifen und Abstellflächen haben keine eigenen Einfahrten, sie sind zur Straße oder zur Fläche hin offen.
- Eine Einfahrt, an der eine Straße endet, lässt sich nicht wegnehmen: erst die Straße abreißen. Die Straße reicht bis in den Rand des Parkplatzes, ohne Einfahrt stünden beide ineinander. Ein Abnehmer wertet das als Verstoß gegen Regel 6. Ich habe es erlaubt und wieder zurückgenommen, weil die Prüfung dann überlappende Bauwerke meldet.
- *Stellplätze.* Zugmaschinen 17 × 4 m, wartende Lkw 18,5 × 3,5 m, Autos 5 × 2,5 m, Gassen 14 m und für Autos 6 m. „Autos“ als dritter Zweck ist aus Leons Aufzählung übernommen, die Maße sind geschätzt.
- *Parkstreifen.* Autos stehen quer zur Straße, Lkw und Zugmaschinen längs. An einer Straße folgt der Streifen ihrem Verlauf, auf der Seite, auf der der Zeiger steht. Frei gezogen liegen die Plätze links der Zugrichtung. Eine Kurve braucht mindestens 15 m Halbmesser, für lange Plätze mehr.
- *Wendekreis.* 9 m für beide Krane, geschätzt. Reichweite 54 m beim Mobilkran und 40 m beim Greiferkran. Im Wendekreis zählen andere Wendekreise, Lager, Halden und Parkplätze, Straßen nicht. Überschneidet sich etwas, wird der Kran trotzdem gebaut, der Kreis ist gelb und das Schild nennt, was im Weg steht. „Rot nur, wo der Platz wirklich belegt ist“ lese ich so: Der Ring ist nie rot, rot ist nur der abgelehnte Standplatz.
- Stehen zwei Krane einander im Wendekreis, trägt nur der ältere das Schild, und es nennt beide beim Namen. Zwei Schilder übereinander kann niemand lesen.
- Ein großer Parkplatz, an dessen Einfahrten keine Straße endet, und eine Abstellfläche, die weder auf einer Terminalfläche noch an einer Straße liegt, werden gebaut und tragen ein Schild (Regel 6). Ein zu kleiner großer Parkplatz wird abgelehnt wie ein zu kleines Lager.
- Beim Abriss einer Kaimauer ist auch der Boden rot, der danach anders liegt: die Steinschüttung an den Mauerenden und die Böschung.
- *Küste.* Neben einem Becken wird nur Grund abgegraben, der schon unter Wasser liegt, ab 4 m Tiefe ganz. Strand und Land bleiben stehen. Wo sie höher stehen als die Sohle, hält eine Wand am Beckenrand den Boden. Die Steinschüttung der Auffüllung liegt auf dem Grund und wird vom Becken nicht mehr angeschnitten.
- Randlinien, die bei eng liegenden Kreuzungen mitten im Belag lägen, entfallen.

**Dritte Runde (Auftrag O)**
- *Einrasten.* Ein Kern für alles (`kern/Einrasten.cs`), Rang Knoten vor Einfahrt vor Straße vor frei. Winkel in drei Stufen: 90 Grad fängt 8 Grad weit, 45 Grad 6, 15 Grad 4. Rasterpunkte alle 10 m auf der Linie. Auf einer Zielstraße rutscht der Endpunkt für den glatten Winkel höchstens 6 m. Ein freier Fangpunkt, der unbemerkt andocken würde, wird verworfen. Die Winkel aus der ersten Runde (2 und 3 Grad, höchstens 3 m) gelten damit nicht mehr.
- *Rechtsklick* nimmt nur gesetzte Klicks zurück. Gebautes nimmt Strg+Z zurück. Nach einem Anschluss am Ende hört die Kette auf.
- *Bogen.* Anfang, Richtungspunkt, Ende. Am Boden steht der Innenwinkel der beiden Schenkel, „gleiche Schenkel“ rastet auf den Kreisbogen ein.
- *Parallel.* Eine Hilfslinie im gewählten Abstand neben der nächsten Straße, kein eigenes Werkzeug. Am Kai liegen Hilfslinien in 10-m-Schritten hinter der Kante.
- *Ruhe.* Symbole statt Schilder, ab 36 Bildpunkten Abstand zusammengefasst. Die Meldung oben zeigt nur die erste Zeile und geht nach 2,5 s. Nach einem Klick wird nichts rot, bis die Maus sich rührt. Beim Ziehen einer Straße ohne Anschluss ist die Vorschau blau und der Ring am Ende leer, der Hinweis hängt erst am gebauten Stück.
- *Lager und Straße.* Eine gerade Straße darf der Länge nach durch die Gasse eines Containerlagers laufen (1,5 m Toleranz). Die Achse der Gasse fängt 6 m weit. Eigenen Boden hat das Lager nur unter den Stellplätzen, es hat weder Rahmen noch Pfosten noch Pfeile. Die Länge rastet auf ganze Plätze, die Tiefe auf Reihenstufen.
- *Straßenende verschieben.* Das Ende einer geraden Straße rastet beim Verschieben ein wie beim Ziehen, gemessen von ihrem anderen Ende.
- *Krane.* Der Kreis ist die Reichweite. Gelb wird er, wenn die Mitte eines anderen Krans näher liegt als Reichweite plus halbe Kranbreite. Ein Schild gibt es dafür nicht mehr.
- *Kreuzungen.* In spitzen Ecken schrumpft die Ausrundung: unter 80 Grad stetig, bei 30 Grad auf ein Fünftel. Hinter der Haltelinie läuft die Mittellinie bis an die Fahrbahn der anderen Straße weiter. Der Übergang vor einer Einfahrt ist 8 m lang plus 5 m je Meter Breitenunterschied, nur gezeichnet.
- *Fehler merken.* Der Bauzustand wird als Folge der ausgeführten Befehle gespeichert, nicht als Abbild. Nach dem Laden vergleicht das Labor eine Prüfzahl über alles, was steht.
- *Abläufe.* Die Dauer je Ablauf ist gerechnet, nicht gemessen: 0,5 s Zielen je Mausweg plus 1 s je 1000 Bildpunkte, 0,25 s je Klick, 0,5 s je Taste.

**Aus R21 und R22 übernommen**
- Fahrbahn 4,5 m, 7 m und 14 m mit Rand, kleinster Halbmesser 15 m, bei vier Spuren 25 m (R22, 8.3).
- Kreuzungen: Arme sortieren, Ränder schneiden, kürzen, Ecken ausrunden. Zwei Arme ohne Knick bilden keine Kreuzung (R22, 6.4). Radien und Haltelinien: siehe zweite Runde.
- Einrasten in Bildpunkten mit Obergrenze in Metern, fester Rang Knoten vor Ecke vor Straße vor Winkel, Loslassen erst beim Anderthalbfachen (R21, 5 und R22, W6).
- Winkelhilfe in Schritten von 15 Grad (R22, W18 und W19) und rechter Winkel beim Anschluss auf derselben Straße (R22, W9). Die Fenster sind seit der dritten Runde weiter, siehe dort.
- Drei Zustände eines Straßenendes: angeschlossen (leuchtender Punkt, Partner hervorgehoben), offen (leerer Ring), unmöglich (rot).
- Drei Stufen der Vorschau: frei, mit Hinweis, unmöglich (R21, Regel 6).
- Lager: festes Muster ab der ersten Kante, drei Reihen je Gassenseite, wächst nur nach hinten. Unter der Mindestgröße abgelehnt mit dem fehlenden Maß. (Bis zur zweiten Runde:) Einfahrtpfeil, wo eine Gasse den Umriss erreicht (R21, 4).
- Abnahme mit vier Bildern je Szene, Differenzbildern, Nullprobe und zwei absichtlich falschen Szenen (R21, 13).

**Bewusst nicht übernommen**
- R21, Regel 11 „Abreißen geht immer“: Ich lehne ab, wenn danach etwas im Wasser oder auf schiefem Boden stünde.
- R22, W10: Der Befehl trägt keine Kennung des Ziels, sondern den Ort.
- Freie Kurve mit vier Klicks, Reihen um 90 Grad drehen, Hinweise bei spitzen Winkeln (R22, W14): Was fast aufeinanderliegt, lehne ich ab. Einrasten auf Parallelen (R22, W15) gibt es seit der dritten Runde.
- R21 schätzt für Mauerecken höchstens 30 Grad, ich lasse 90 Grad zu.

## Herkunft

Alles in diesem Ordner ist eigens für PORTSIM entstanden, Code und Formen mit KI (Claude). Fremde Bilder, Modelle oder Geräusche sind nicht dabei. Schrift: die in Godot eingebaute (Open Sans, SIL Open Font License).
