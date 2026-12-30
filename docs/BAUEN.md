# Bauen: Regeln für den Baumodus

**Entwurf 3 · 2026-12-31.** Abschnitt 1, 9 und 10 sind Leons Feedback. Alles andere ist 💬 Vorschlag (Claude) und wird erst mit Leons Zustimmung zur Entscheidung. Das Baulabor ([NACHT.md](NACHT.md), Auftrag A) probiert die Regeln aus. [R21](research/AUFTRAEGE.md) und R22 prüfen sie an anderen Spielen.

## 1. Was an der dritten Fassung von Etappe 5 nicht stimmt (Leon, 2026-12-30)

„Man kann sie so einfach nicht spielen.“ Im Einzelnen:

- Auf dem Terminal erscheinen Straßen, die niemand gebaut hat, und sie lassen sich nicht abreißen.
- Zieht man eine Straße am linken Rand, ändert sich eine andere weit rechts im Terminal.
- Eine leicht schräg gezogene Straße verbindet sich mit einer anderen als der, zu der sie führen sollte.
- Nach dem Setzen eines Containerlagers ist es von neuen Straßen umgeben.
- Die Haltebuchten sind eckig und wirken fremd.
- An der Kaimauer kommt der Boden durch, man sieht noch die alte Küstenlinie und Sand.
- Der Greiferkran wird mit einer Meldung abgelehnt, die niemand versteht. Der ganze Kai heißt „Kai 1“, auch über Ecken hinweg.
- Containerlager zu platzieren ist mühsam, ständig erscheinen Linien. Eine Beschriftung (B3) liegt auf der Straße.

## 2. Woran es liegt

Nachgesehen im Code und nachgestellt, Stand Commit `5086ae0`:

| Beobachtung | Ursache |
|---|---|
| Straßen erscheinen und springen um | Gespeichert werden nur Lager, Kai und eigene Straßen. Die Fahrwege dazwischen berechnet das Spiel nach **jedem** Eingriff im ganzen Terminal neu (`Planer.Fahrwege.cs`). Sie gehören zu keinem Bauwerk, deshalb gibt es nichts zum Abreißen |
| Wie oft das passiert | In 87 zufälligen Testhäfen eine zweite Straße gezogen: In 72 davon änderten sich Fahrwege, die mehr als 80 m entfernt lagen, meist um rund 170 m. Beim zweiten Lager waren es 56 von 88 |
| Greiferkran | Jedes gerade Stück einer geknickten Mauer rechnet als eigener Kai, alle heißen gleich. Die Meldung sagt also, die Schiffe von Kai 1 kämen Kai 1 zu nahe (`Planer.Krane.cs`) |
| Boden an der Kaimauer | Das Gelände hat alle 10 m einen Höhenpunkt. Einer schrägen Mauer kann es damit nicht genau folgen (wahrscheinliche Ursache, am Bild noch nicht geprüft) |

**Warum es trotz guter Tests so weit kam:**

1. **Der Baumodus wurde nie entworfen.** Zeit, Verkehr, Tiefe und Geld haben Regeln im Konzept. Fürs Bauen stand dort nur, dass Wege „automatisch entstehen“. Der Vorschlag für die dritte Fassung hat genau das ausgebaut.
2. **Leons Wunsch ging dabei verloren.** Er wollte Fahrzeuge, die über die ganze Fläche fahren. Der Vorschlag von Claude machte daraus sichtbare Fahrwege, die das Spiel selbst verlegt. Leon hat zugestimmt, aber was das beim Bauen bedeutet, stand nicht dabei.
3. **Die Tests prüfen, ob ein Hafen läuft,** nicht ob das Bauen verständlich ist. 478 von 480 Testhäfen waren in Ordnung, Leon kam trotzdem nicht zurecht.
4. **Bauen und Betrieb wurden gleichzeitig gelöst.** Jeder Haken beim Fahren landete als Sonderregel im Bauen.

## 3. Grundregeln

1. **Nur was der Spieler anfasst, ändert sich.** Ein Eingriff ändert das neue Bauwerk und höchstens die Straße, an die es direkt anschließt.
2. **Nichts entsteht ungefragt.** Was dasteht, hat der Spieler gebaut, oder es liegt innerhalb der Umrisse eines Bauwerks, das er gebaut hat.
3. **Alles Sichtbare lässt sich anklicken und abreißen.**
4. **Die Vorschau ist das Ergebnis.** Nach dem Klick steht genau das da, was vorher zu sehen war.
5. **Verbunden wird, worauf der Spieler zeigt.** Der Punkt, an dem eine Straße anschließt, leuchtet vor dem Klick. Sonst schließt nichts an.
6. **Setzen geht fast immer.** Abgelehnt wird nur, was körperlich nicht geht. Fehlt etwas für den Betrieb, wird trotzdem gebaut und das Bauwerk zeigt, was fehlt.
7. **Eine Meldung nennt den Ort und die Abhilfe.** Die Stelle ist auf der Karte markiert.
8. **Hilfslinien sind immer da, wenn man etwas zieht** (geändert 2026-12-31, Leon will das Baugefühl von Cities: Skylines). Kräftig ist nur die Linie, an der die Maus gerade einrastet, die übrigen sind blass. Eine Hilfslinie wechselt nie die Straße, auf die der Spieler zeigt. Vorher galt: höchstens eine je Richtung.
9. **Abreißen und Rückgängig stellen den Zustand davor genau wieder her.**

## 4. Das Terminal

- **Eine gepflasterte Fläche ohne Straßen.** Fahrzeuge fahren darauf frei, um alles herum, was dort steht. Es entstehen keine sichtbaren Fahrwege. So wollte es Leon schon am 2026-12-30.
- **Eigene Straßen sind auch im Terminal möglich.** Wer eine zieht, lenkt damit den Verkehr, denn Fahrzeuge bevorzugen sie.
- **Ein Containerlager bringt seine Gassen mit,** innerhalb der eigenen Umrisse. Man zieht ein Rechteck in beliebigem Winkel auf, und es füllt sich mit Reihen. Beschriftung liegt immer innerhalb.
- **Fahrzeuge halten dort, wo umgeladen wird,** neben dem Kran oder an der Gasse. Gebaute Haltebuchten gibt es im Terminal nicht.
- **Zu wenig Platz ist erlaubt.** Dann staut es sich, und man sieht es. Den Umbau überlegt sich der Spieler.

Ob hunderte Fahrzeuge so auf jeder Tempostufe fahren können und überall gleich, ist die größte offene Frage. Auftrag B prüft sie. Fällt der Versuch durch, zieht der Spieler die Fahrwege im Terminal selbst. Automatische Wege kommen in keinem Fall zurück.

## 5. Straßen

- Straßen werden mit Klicks gezogen: gerade, als Bogen oder als freie Kurve. Kreuzungen entstehen dort, wo sich zwei treffen.
- An einem Kreuzungspunkt endet das Stück. Jedes Stück lässt sich einzeln abreißen, der Rest bleibt liegen.
- Ein offenes Ende bleibt offen, ohne Kreisel. Lkw brauchen dort später einen Wendeplatz, den der Spieler setzt.
- Zum Start drei Arten: Einbahn, zwei Spuren, vier Spuren. Der ganze Katalog kommt aus R22.
- Der Typ lässt sich nachträglich ändern, ohne neu zu bauen.

## 6. Kaimauer und Ufer

- Das Gelände wird an der Mauer **abgeschnitten**. Davor ist Wasser bis zur Sohle, dahinter ebener Boden bis zur Kante. Vom alten Ufer ist dort nichts mehr zu sehen.
- An den beiden Enden geht die Mauer sauber in das natürliche Ufer über.
- Eine Mauer mit Ecken bleibt ein Bauwerk. Gerade Abschnitte heißen 1a, 1b und so weiter, damit Meldungen eindeutig sind.
- Krane lassen sich an jedem geraden Abschnitt setzen. Kommt dort kein Schiff hin, steht das am Abschnitt und sperrt nichts anderes.

## 7. Was bleibt und was neu entsteht

| Bleibt | Neu |
|---|---|
| Uhr, Tempostufen, Kalender, Kamera, Wasser, Licht | Baumodus und Bauvorschau |
| Verkehrsregeln auf Straßen | Straßennetz beim Bauen: anschließen, teilen, abreißen |
| Planung der Container, Kies, Stapeln nach Abholzeit | Verkehr im Terminal |
| Speichern, gleiche Ergebnisse, Prüfungen | Kaimauer und Gelände am Ufer |
| Befehle für den späteren Koop | alles in `Planer.Fahrwege.cs` fällt weg |

## 8. Abnahme

Grüne Tests allein genügen nicht mehr. Ein Baumodus ist fertig, wenn alle drei Punkte erfüllt sind:

1. **Nichts ändert sich nebenbei.** Eine Prüfung führt tausende zufällige Eingriffe aus und vergleicht vorher und nachher jedes Bauwerk, das nicht angefasst wurde. Erlaubt sind null Abweichungen.
2. **Bilder vorher und nachher.** Zu jeder Regel aus Abschnitt 3 liegen Bilder aus dem laufenden Programm vor. Ein zweiter Agent, der den Code nicht kennt, beurteilt sie nur anhand dieser Seite.
3. **Leons Szenen:** eine schräge Straße links ins Terminal ziehen, ein Containerlager neben eine Straße setzen, einen Greiferkran an eine geknickte Mauer stellen, eine schräge Kaimauer am Naturufer ziehen.

Ob es Spaß macht, entscheidet nur Leon.

## 9. Leons Urteil zum Baulabor (2026-12-30)

**Deutlich besser als vorher, aber noch nicht ideal.**

**Entschieden**

- **Freies Fahren im Terminal passt, bevorzugt wird aber immer der geregelte Weg,** also Straßen und Spuren. Abgewichen wird, wo es ein vernünftiger Mensch täte: abkürzen, überholen, um ein Hindernis herum. Niemand wartet hinter einem stehenden Lkw, wenn daneben Platz ist.
- **Krane rasten am Kai ein** und gehören nirgendwo anders hin. Verschieben bleibt.
- **Wenderadius der Krane sichtbar:** ein Kreis, grün, solange sich nichts überschneidet, gelb bei Überschneidung. Rot nur, wo der Platz wirklich belegt ist.
- **Eine Kreuzung mit ihren Straßenstücken abzureißen ist in Ordnung.**
- **Lager aufziehen** mit einer Linie und dann nach hinten: die Richtung stimmt.

**Muss sich ändern**

| Mangel | Ursache, im Code nachgesehen |
|---|---|
| Beim Abreißen wird eine zweite, unbeteiligte Straße rot | Fällt eine Kreuzung weg, werden die zwei übrigen Stücke zu einem zusammengelegt. Eins davon verliert seine Nummer und gilt deshalb als abgerissen. Abgerissen wird es nicht, nur falsch gefärbt. Die Prüfungen verglichen Nummern statt Straßen |
| Komische Einschnitte in die Küste neben dem Kai | Das Becken vor der Mauer wird mit einer Schräge ausgehoben, die seitlich in den Strand schneidet |
| Kreuzungen sind große leere Asphaltflächen, Markierungen ergeben keinen Sinn | Jede Kreuzung rechnet für sich mit 12 m Eckradius. Liegen zwei dicht beieinander, bleibt dazwischen kaum Straße |
| Straßen lassen sich nicht mit Lagergassen und Parkplätzen verbinden | Beide haben eigene Fahrwege ohne Anschlusspunkte |
| Parkplatz: unklar, wofür, und zu starr | Er ist ein festes Rechteck ohne Zweck |

**Wünsche zum Parkplatz:** Es muss erkennbar sein, wer dort steht. Straßen bleiben Straßen, wie in Cities: Skylines. Nur große Parkplätze haben eigene Ein- und Ausfahrten. Warteplätze für Zugmaschinen lassen sich freier anlegen als ein Rechteck.

Die größeren Fragen zu Verfahren, Reichweite und Schienen stehen in [ZUSAMMENSPIEL.md](ZUSAMMENSPIEL.md).

## 10. Leons Urteil zur zweiten Runde (2026-12-31)

**„Insgesamt wieder besser geworden, aber auch immer noch nicht wirklich gut.“** Straßen verbinden sich gut und lassen sich gut ziehen.

| Leons Beobachtung | Ursache, im Code nachgesehen | Was gilt |
|---|---|---|
| Beim Bogen kommt erst eine Gerade, dann die Kurve | „Bogen“ führt die vorige Straße weiter. Das war als „fortlaufend“ gedacht. Der echte Bogen aus drei Klicks heißt im Labor „Freie Kurve“ | **Bogen:** Anfang, Richtungspunkt, Ende. **Freie Kurve:** jeder Klick baut weiter, bis man abbricht |
| Keine Hilfe beim Ziehen, Winkel nicht zu sehen | Claude hatte das Einrasten nach Etappe 5 auf 2 Grad begrenzt und Hilfslinien fast abgeschaltet, damit sich nichts falsch verbindet. Das war zu vorsichtig | **Es muss sich beim Bauen genau wie Cities: Skylines anfühlen:** Rasterpunkte, Hilfslinien an vorhandenen Bauwerken, Winkel als Zahl, auch an jeder Kreuzung |
| „Ich werde erschlagen mit Texten“ | Jedes Bauwerk trägt seinen Hinweis als ganzen Satz | mehr Infos beim Bauen, aber geordnet |
| Das Containerlager sitzt wie eingeschoben zwischen zwei Straßenstücken | Lagergassen haben eigenen Belag, eigene Striche und einen Trichter als Übergang | Die Straße läuft als Ganzes durch, das Lager sitzt daran |
| Der Kreis am Kran ist zu klein | Er zeigt 9 m um die Drehachse, der Ausleger reicht 54 und 40 m | Der Kreis zeigt den ganzen Platz, den der Kran zum freien Drehen braucht. Grün, wenn er frei ist, gelb, sobald ein Kran darin steht, rot nur beim Aufeinandersetzen |

**Freie Hand (Leon):** Claude soll beim Bauen offensiver sein und gute Ideen aus der Recherche einfach einbauen. „Das Schlimmste, was ich sage, ist, wir machen es wieder raus.“ Neues wird im ERGEBNIS aufgezählt und lässt sich einzeln abschalten.
