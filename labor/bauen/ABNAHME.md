# Abnahme des Baulabors

Stand 2026-12-30. Geprüft nach `docs/BAUEN.md`, Abschnitt 8. Die Urteile stehen hier so, wie sie gefallen sind, auch die schlechten.
Oben steht die zweite Runde (Auftrag K), darunter unverändert die Abnahme der ersten Runde (Auftrag A).

# Zweite Runde (Auftrag K)

**Kurz:** Die Prüfung im Kern hat 0 Abweichungen, auch die neue Flächenprüfung der Abriss-Vorschau. Die Bilder haben neun fremde Abnehmer in zwei Durchgängen beurteilt. Im letzten Urteil bestehen alle echten Szenen bis auf eine: **`vier-strassen` ist zweimal durchgefallen** und bleibt ein Mangel. Die beiden absichtlich falschen Szenen wurden in beiden Durchgängen gefunden. Nach dem letzten Urteil habe ich noch vier Kleinigkeiten geändert, die nur ich geprüft habe (siehe unten). Kein Mensch hat das Labor bedient.

## 1. Prüfung mit zufälligen Eingriffen

`Pruefung alles`, letzter Lauf nach allen Änderungen: „Alles in Ordnung“.

| Teil | Ergebnis |
|---|---|
| `nebenbei` | 12.000 Eingriffe, davon 6.431 ausgeführt und geprüft, 637.578 Höhen verglichen, **0 Abweichungen** bei Unberührtem |
| `flaechen` (neu) | 3.000 zufällige Netze, 31.365 Abrisse in der Vorschau (26.622 Stücke, 4.743 Kreuzungen), 8.154.900 Stellen verglichen, **0 Abweichungen** |
| | 1.580.942 Stellen waren rot und danach wirklich ohne Belag. 3.562 Stücke haben beim Abriss ihre Nummer verloren, weil sie mit dem Nachbarn wieder eins wurden, keines davon war rot |
| `formen` | 5.543 abgelehnt, 495 gebaut, kein Abbruch, 0 Fehler |
| `szenen` | Leons vier Szenen nachgerechnet, 313 zufällige Mauern am Ufer mit 838.770 Stellen an Land daneben, keine abgegraben, 0 Fehler |

`flaechen` vergleicht Flächen, nicht Nummern: An jeder Stelle eines Rasters wird gefragt, ob dort vor dem Abriss Belag lag und danach nicht mehr. Genau diese Stellen müssen rot sein, keine andere.

Einmal hat die Prüfung einen Fehler von mir gefangen: Als ich nach einem Befund erlaubte, eine Einfahrt wegzunehmen, an der eine Straße endet, meldete sie 20-mal „Straße und Parkplatz stehen ineinander“. Die Änderung ist zurückgenommen.

## 2. Selbst gesucht, vor der Bildabnahme

- Zufallsklicker im laufenden Labor (`zufall N` im Szenenskript): 12.000 und noch einmal 6.000 zufällige Klicks durch alle Werkzeuge, kein Absturz, keine Fehlerzeile.
- Alle Bilder selbst durchgesehen. Dabei gefunden und behoben: Markierungskrümel vor Kreuzungen, ein Zeichenvorrat der Bodenschrift, der nach „PKW“ sechs Bildpunkte verschob, ein zu kleiner Parkplatz in der Szene `zehn`.

## 3. Bilder, beurteilt von Agenten ohne Kenntnis des Codes

Die Abnehmer durften nur `docs/BAUEN.md`, `bilder/LIES-MICH.md`, `bilder/differenzen.txt` und die Bilder lesen. 425 Bilder zu 58 Szenen. Nach Rückgängig zeigt jeder Vergleich 0 Bildpunkte, außer in der Gegenprobe `lager-ost`.

### Erster Durchgang: sechs Abnehmer, 57 Szenen (einzelne von zwei Abnehmern)

| Abnehmer | bestanden | mit kleineren Mängeln | nicht bestanden |
|---|---|---|---|
| Abriss und Kreuzungen (6) | 3 | 2 | `vier-strassen` |
| Einfahrten (9) | 1 | 8 | – |
| Parken und Kranringe (6) | – | 6 | – |
| Küste und Leons vier Szenen (11) | 6 | 5 | – |
| Straßenregeln (13) | 6 | 6 | `strasse-nord` (mit Absicht falsch, gefunden) |
| Lager, Auswahl, Bedienung (15) | 8 | 5 | `lager-ost` (mit Absicht falsch, gefunden), `echte-maus` als Beleg |

Was nicht bestand oder schwer wog, und was daraus wurde:

| Befund | Stand |
|---|---|
| `vier-strassen`: Markierung widersprüchlich, zwei Arme ohne Haltelinie, Randlinie nicht weitergeführt, 50 m ohne Mittellinie | Vorfahrt neu: Jede Kreuzungsform hat genau eine durchgehende Straße, an allen anderen Armen wird gewartet. Mittelstriche laufen durch, die Randlinie läuft gestrichelt vor jeder Einmündung. Im zweiten Durchgang trotzdem nicht bestanden, siehe unten |
| `echte-maus`: Kranvorschau an Abschnitt 1a, gebaut an 1b | Ursache: Die Maus des Rechners lag bei der Aufnahme über dem Fenster. Sie zählt bei Aufnahmen nicht mehr. Im zweiten Durchgang bestanden |
| Keine Szene, in der eine Kreuzung ganz wegfällt und zwei Stücke zusammenwachsen (Leons Auslöser) | neue Szene `abriss-einmuendung`, im zweiten Durchgang bestanden |
| Einzelne geänderte Bildpunkte weit weg vom Eingriff (drei Abnehmer) | behoben: Die Randlinie einer geteilten Straße bekam andere Stützpunkte. Sie liegen jetzt fest alle 3 m |
| Kaimauer abreißen: Steinschüttung verschwindet in der Vorschau, ohne rot zu sein | behoben: Rot ist auch der Boden, der danach anders liegt |
| Biegt man einen Arm, wechselt die Vorfahrt | behoben: Die ältere Straße behält sie, solange sie nicht mehr als 30 Grad abknickt |
| Nur ein Schild für zwei Krane, die einander im Weg stehen | Das eine Schild nennt jetzt beide beim Namen |
| `PKW` am Boden klein und blass | größer, kräftiger, im Parkstreifen in jedem vierten Platz |
| Abstellfläche ohne Zufahrt und Parkplatz mit Einfahrt auf die Wiese zeigen nichts (Regel 6) | Beide tragen jetzt ein Schild mit Abhilfe |
| „Werkzeug Einfahrt“ gibt es in der Leiste nicht | Text nennt jetzt „Parken“ und die Art „Einfahrt“ |
| Blaue Querbalken in der Vorschau von `vier-strassen` | Stücke im Inneren einer Kreuzungsform sind in der Vorschau nicht mehr blau |
| Beschreibungen in `LIES-MICH.md` ungenau (`kai-abreissen -b`, „gelb umrandet“, „hell aufgehellt“, `mitte`, `vier-strassen`) | berichtigt |

### Zweiter Durchgang: drei neue Abnehmer, 40 Szenen

| Abnehmer | bestanden | mit kleineren Mängeln | nicht bestanden |
|---|---|---|---|
| Kreuzungen und Abriss (13) | 8 | 3 | `vier-strassen`, `strasse-nord` (mit Absicht falsch, gefunden) |
| Parken, Einfahrten, Krane (16) | 8 | 6 | `einfahrt-besetzt`, `lager-ost` (mit Absicht falsch, gefunden) |
| Küste, Kai, Bedienung (12) | 4 | 7 | `strasse-nord` (mit Absicht falsch, gefunden) |

Die Abnehmer zu Leons Punkten aus Abschnitt 9:

| Leons Punkt | Urteil |
|---|---|
| Beim Abreißen wird eine unbeteiligte Straße rot | **behoben.** In allen fünf Abriss-Szenen und in `mitte` ist nur rot, was danach fehlt |
| Kreuzungen sind große leere Flächen, Markierungen ohne Sinn | **nur teilweise.** Einzelne Kreuzungen sind kompakt und eindeutig. `vier-strassen` und `abriss-neben-c` zeigen weiter große Flächen ohne Markierung |
| Einschnitte in die Küste neben dem Kai | **behoben.** Kein Einschnitt mehr. „Glatt“ ist es wegen der Steinschüttung an Mauerenden im Wasser nicht ganz |
| Straßen lassen sich nicht mit Lagergassen und Parkplätzen verbinden | **im Kern behoben.** Offen: eckiger Übergang im schrägen Fall |
| Parkplatz: unklar, wofür, und zu starr | **Zweck behoben, Starrheit teilweise.** Streifen und freie Fläche gibt es, der große Parkplatz bleibt ein Rechteck |
| Wenderadius der Krane | Farben wie verlangt. Die Ringe sind nur in Vorschau und Auswahl zu sehen, nach dem Bau zeigt das Schild die Enge |

Nicht bestanden:

| Szene | Befund | Stand |
|---|---|---|
| `vier-strassen` | Vorfahrt ist jetzt lesbar (Landstraße durch, sechs Haltelinien). Es bleiben aber zwei Asphaltkeile von rund 25 × 35 m ohne Markierung, die Haltelinien liegen bis 40 m vor der Landstraße | **offen.** Ursache: Treffen zwei Arme im spitzen Winkel (hier 45 Grad) aufeinander, teilen sie sich den Belag, bis ihre Ränder auseinanderlaufen. Die Haltelinie liegt erst dort. Abhilfe wäre ein Mindestwinkel zwischen Armen oder eine Sperrfläche. Das ist eine Entscheidung für Leon, ich habe keine der beiden gebaut |
| `einfahrt-besetzt` | Eine Einfahrt, an der eine Straße endet, lässt sich nicht wegnehmen (Regel 6) | **bleibt, mit Grund.** Ich habe es erlaubt, die Prüfung meldete überlappende Bauwerke, ich habe es zurückgenommen. Die Meldung nennt jetzt den Grund |

Weitere Befunde und was daraus wurde:

| Befund | Stand |
|---|---|
| `echte-maus-6`: Zeiger steht nicht auf dem Knopf | behoben, nur von mir geprüft |
| Abriss der Hafenmauer: Der Teil des Beckens, der wieder Land wird, war nicht rot | behoben, nur von mir geprüft |
| `mitte`: Die Kreuzungen lagen am Bildrand | Ausschnitt größer, nur von mir geprüft |
| Vergleichsbilder zeigen bei den Szenen an der Landstraße nur einen Ausschnitt | steht jetzt in `LIES-MICH.md` |
| `abriss-neben-c`: An der rechten Kreuzung warten drei Arme, wer zuerst fährt, ist nicht erkennbar | offen. Eine Form hat nur eine durchgehende Straße, hier ist es die linke Querstraße |
| Einbahn hat mit 12 m die größte Trompete | offen, Entscheidung für Leon (siehe „Für Leon“) |
| Einfahrt schräg: Knick in der Randlinie, Zacke am Pfosten | offen |
| Kranringe nach dem Bau nicht dauerhaft sichtbar, Schild liegt von oben quer über den Kranen | offen |
| Steinschüttung an Mauerenden im Wasser ragt über die Kaikante, kleine Stufen in der Uferlinie (`leon4-ende-west`) | offen |
| Eine Straße, die nur an einer Lagergasse hängt, trägt kein Schild, nach dem Abriss des Lagers schon | offen. Die Einfahrt zählt als Anschluss |
| Fehlende Belege: Straße, die an einer Einfahrt endet statt beginnt. Abstellfläche mit Zufahrt. Großer Parkplatz in anderer Form als 150 × 70 m. Mauerende an Land von beiden Seiten. `einfahrt-umwidmen` ohne Vorschaubild | nicht aufgenommen |
| Schilder überlappen Meldeleiste und Nachbarn, Auffüllung in der Vorschau beige statt grau | Mangel im Aussehen, wie in der ersten Runde |

## 4. Leons vier Szenen und fünf Situationen

**Vier Szenen** (`leon1` bis `leon4`): im Kern nachgerechnet, 0 Fehler. In beiden Durchgängen bestanden, `leon4` mit kleineren Mängeln (Stufe in der Uferlinie neben der Schüttung, gezackter Rand hinter der Auffüllung). `leon1` prüft nicht, ob eine nur leicht schräge Straße an die richtige anschließt.

**Fünf Situationen:**

| Situation | Szenen | Letztes Urteil |
|---|---|---|
| Straße neben einer Kreuzung abreißen | `abriss-neben`, `abriss-zwischen`, `abriss-arm`, `abriss-einmuendung` | bestanden, `abriss-neben` mit kleineren Mängeln |
| Eine Kreuzung abreißen | `abriss-kreuzung` | bestanden |
| Straße an einen Parkplatz | `parkplatz-einfahrt`, `parkplatz-strasse`, `parkplatz-schraeg` | bestanden, schräg mit kleineren Mängeln |
| Straße an eine Lagergasse | `lagergasse`, `lagergasse-schraeg` | bestanden, schräg mit kleineren Mängeln |
| Vier Straßen auf engem Raum | `vier-strassen` | **nicht bestanden** |

## 5. Für Leon

- **Spitze Winkel an Kreuzungen.** Soll das Labor Arme ablehnen, die im spitzen Winkel dicht an einer anderen Kreuzung einmünden, oder die leere Fläche als Sperrfläche markieren? Ohne Entscheidung bleibt `vier-strassen`, wie es ist.
- **Eckradius an der Einbahn.** 12 m, weil ein Sattelzug dort nicht ausholen kann. Die schmalste Straße hat damit die größte Kreuzung.
- **Einfahrt mit Straße.** Wegnehmen ist abgelehnt. Die Alternative wäre, die Straße mit abzureißen.
- **Steinschüttung an Mauerenden im Wasser.** Sie ragt über die Kaikante. Der Strand selbst wird nicht mehr angeschnitten.

# Erste Runde (Auftrag A)

Unverändert übernommen. Zahlen und Urteile gelten für den Stand von Auftrag A.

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
