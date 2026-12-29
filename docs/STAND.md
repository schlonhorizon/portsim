# Stand der Demo

Für alle, die nicht in Claude Code mitlesen, vor allem für Leons Projektchat. Hier steht kurz, was gebaut ist, was dabei herauskam und was noch offen ist. Claude Code pflegt die Seite nach jeder Etappe. Was gilt, steht weiter im [Konzept](KONZEPT.md), die Reihenfolge im [Bauplan](DEMO.md), die Technik in [spiel/README.md](../spiel/README.md).

## Wozu die Demo da ist (Leon, bestätigt 2026-12-29)

Ein kleiner, spielbarer Hafen, der vier Fragen beantwortet, bevor viel Arbeit in die Breite geht: Fühlt sich die Zeit richtig an? Macht das freie Bauen Spaß? Versteht man die Wassertiefe? Stimmen die Preise?

Sie zeigt nicht die Vielfalt an Fahrzeugen, Verfahren und Frachtarten. PORTSIM ist trotzdem ein ernsthaftes Projekt, das andere Spieler erreichen und vielleicht auf Steam landen soll. Deshalb zählen eine gute Struktur von Anfang an und belegte Zahlen aus dem Research.

## Wer macht was (Leon, 2026-12-29)

| Ort | Aufgabe |
|---|---|
| Projektchat | Ideen, Research, Konzept, Entscheidungen. Was gilt, kommt ins Repo |
| Claude Code | die Demo nach Bauplan bauen, prüfen, hier dokumentieren und melden, wo Code und Konzept nicht zusammenpassen |

Ideen, die Leon in Claude Code erwähnt, werden nur notiert und nicht gleich gebaut.

## Noch nichts Endgültiges

**Das Aussehen ist Platzhalter:** Straßen, Böden, Gebäude, Fahrzeuge, Schiffe und Krane. Laut Bauplan reichen einfache Modelle bis Etappe 7. Die richtigen Modelle entstehen später über einen festgelegten Ablauf, nach Leons Vorstellung am ehesten mit ChatGPT. Dafür wird auch der Gesamtkatalog R18 gebraucht.

## Was gebaut ist

| Etappe | Inhalt | Urteil von Leon |
|---|---|---|
| 1 Grundgerüst | Karte 2 × 2 km, freie Kamera, Uhr, vier Tempostufen, Speichern | gefällt sehr |
| 2 Der erste Container | Schiff, Mobilkran, Zugmaschine, Reach Stacker, Lkw, Verkehr, Licht bei Nacht | Tempo passt |
| 3 Kluge Planung | zwei Liegeplätze, vier Blöcke, Stapeln nach Abholzeit, Wartegründe bis zur Ursache | erst drei Mängel, nach der Überarbeitung „erstmal klug“ |
| 4 Kies | dritter Liegeplatz mit Greifer, Halde, Radlader und Kippern, läuft neben den Containern | passt |
| 5 Selbst bauen | Straßen, Kaimauer, Terminal, Lager, Geräte, Tore und Licht selbst setzen, umbauen und abreißen, während der Hafen läuft | zweite Fassung läuft flüssiger, ist aber noch schwer spielbar: Ein eigener Hafen kam nicht zustande (2026-12-30) |

### Etappe 5, zweite Fassung

Leon hat die erste Fassung am 2026-12-29 probiert. Das wurde daraus:

| Leons Kritik | Jetzt |
|---|---|
| Das Spiel steht 10 bis 20 Sekunden still, sobald ein Containerlager gebaut ist | behoben. Ein Eingriff dauert samt Bild höchstens 39 ms |
| Ein zweiter Klick beim Abreißen löschte das ganze Terminal | Ein Terminal mit Inhalt fragt vor dem Abriss nach. Klicks während eines Stillstands zählen nicht |
| Einzelne Straßenabschnitte lassen sich nicht löschen | Das Abreißwerkzeug nimmt das Stück zwischen zwei Kreuzungen |
| Hilfslinien fehlen, ein echtes Viereck gelingt nur nach Gefühl | Von Straßenenden, Kreuzungen, Mauern und Ecken gehen gedachte Linien aus, an denen der Zeiger einrastet. Ein Viereck schließt sich so genau |
| Containerlager haben nur zwei Reihen | 2 bis 14 Reihen, die Tiefe zieht man mit der Maus |
| Feste Anlegeplätze, nur ein Kran je Schiff | Schiffe legen dort an, wo am Kai Platz ist. Mehrere Krane teilen sich ein Schiff. Zwei löschen es in 0,88 statt 1,45 Stunden |
| Kaimauern nur gerade | bis zu 20 Punkte und 1.500 m Länge, auch kleine Vorsprünge und Nischen |

**Hier wich der Code vom Konzept ab:** „Kai ohne feste Plätze“ ist seit 2026-12-27 entschieden. Die erste Fassung hatte trotzdem einen Liegeplatz je Kran und nannte das eine Vereinfachung. Das ist jetzt richtig gebaut. Noch nicht dabei sind Vorrang für Reedereien, reservierte Abschnitte und der Liegeplan zum Ansehen.

### Was nach der zweiten Fassung folgt

Leon hat sie am 2026-12-30 probiert. Sein Feedback steht im [Konzept](KONZEPT.md), Abschnitt 1. **Es gibt eine gemeinsame Ursache:** Im Code hängen Lager, Halde, Abstellplatz und Kran an einer geraden Straße, jeweils mit eigenen festen Abständen. Das Konzept sieht dagegen frei aufgezogene Teilflächen vor, deren Fahrwege von selbst entstehen. Die zweite Fassung hat das als Vereinfachung stehen lassen.

| Was Leon erlebt hat | Ursache im Code |
|---|---|
| Kein Schiff legt an | Alles muss zugleich stimmen: 100 m gerade Kante, eine Straße 27 bis 52 m hinter der Kante mit 71 m freiem Stück, dazu Lager, Abstellplatz und Wege. Das meiste meldet das Spiel erst, wenn der Kran schon steht |
| Halde und Straße passen nicht zusammen | Der Mobilkran braucht die Straße rund 32 m hinter der Kante, die Halde rund 88 m |
| Lager mit nur zwei Reihen | Bis zu 14 gehen, aber für vier muss man die Maus rund 50 m von der Straße wegziehen. Das sagt niemand |
| Abstellplatz nur in einer Reihe | Mehrere Reihen gibt es nur im fertigen Hafen, das Werkzeug dafür fehlt |
| Wenige Krane | 72 m Abstand, weil jeder seine eigene Haltespur bekommt. Mit dem Schwenkbereich hat es nichts zu tun |
| Kies nur über die Halde | Direkt in den Kipper ist nicht gebaut |

**Warum es nicht auffiel:** Der automatische Bautest kennt alle Abstände schon. Er prüft, ob ein richtiger Bauplan funktioniert, aber nicht, ob jemand ohne Vorwissen darauf kommt.

💬 **Vorschlag für die dritte Fassung** (Claude, 2026-12-30, noch nicht entschieden):

1. **Das Terminal ist eine befahrbare Fläche.** Lager, Halde und Abstellplatz zieht man darin frei auf, in jeder Richtung und mit mehreren Reihen. Fahrwege entstehen von selbst und sind auf dem Boden zu sehen. Eine Straße braucht nur der Anschluss nach draußen, im Terminal ist sie freiwillig.
2. **Straßen passen sich an, statt abzulehnen.** Nahe Kreuzungen wachsen zusammen, kurze Stücke sind erlaubt, das Straßenende ist schlicht. Abgelehnt wird nur, was wirklich nicht geht, zum Beispiel durch ein Gebäude oder Wasser.
3. **Krane fahren am Kai entlang** zum Schiff. Man kauft so viele, wie nebeneinander passen. Vorher ist zu sehen, wie viele zugleich an einem Schiff arbeiten können.
4. **Der Kai erklärt sich beim Ziehen:** Schiffsumriss an der Kante, dazu wie viele Schiffe passen und wie viele Meter bis zum nächsten fehlen.
5. **Eine Liste zeigt den ganzen Weg der Ladung** vom Schiff bis zum Tor, von Anfang an, und was davon noch fehlt.
6. **Fahrzeuge kauft man im Menü des Terminals.**
7. **Kies geht auch direkt in den Kipper.** Die Halde wird zum Puffer, der das Schiff schneller macht. Bei Containern bleibt es vorerst beim Lager, weil ihre Lkw erst Stunden nach dem Schiff kommen.

💬 **Woran es gemessen wird:** Jemand baut auf leerem Gelände ohne Anleitung einen Hafen, und das erste Schiff wird gelöscht.

### Etappe 5 im Einzelnen

- **Zwei Wege hinein:** leeres Gelände, auf dem alles selbst gebaut wird, oder der fertige Hafen zum Umbauen. Er besteht aus denselben Bauteilen, es gibt keinen Sonderfall mehr.
- **Werkzeuge:** Straße (auch Kurve und Einbahn), Kaimauer, Terminal, Containerlager, Halde, Abstellplatz, Mobilkran, Greiferkran, Zugmaschine, Reach Stacker, Tor, Lichtmast, Laterne, Gebäude. Alles darf schräg stehen. Einrasten, Winkel und Raster lassen sich abschalten.
- **Was von selbst entsteht:** Kreuzungen, Haltebuchten, Gassen für Reach Stacker, das Hafenbecken vor der Kaimauer.
- **Hinweise:** Geht etwas nicht, steht der Grund am Zeiger. Oben links steht, was dem Hafen noch fehlt.
- **Abriss:** Leeres verschwindet sofort, alles andere wird vorgemerkt, geleert und dann abgerissen. Es geht nichts verloren. Ein ganzes Terminal im Betrieb war nach 20 Stunden leer.
- **Leons Entscheidungen sind umgesetzt:** Tore selbst setzen, alles Gebaute benennen, eigene Straßen bis zum Kartenrand als weitere Anschlüsse. Fehlendes Licht hat keine Folgen.
- **Bedingungen aus dem Bauplan:** 3417 schlimme Formen abgelehnt, 405 gebaut, das Spiel lief weiter. Ein Eingriff im Betrieb dauert samt Bild höchstens 39 ms, erlaubt sind 100. Ist der Prozessor durch andere Programme fast voll ausgelastet, brauchen einzelne länger, gemessen bis 201 ms.
- **Noch zu messen:** die Bildzeit auf einem freien Rechner. Unter Last sind beide Fassungen von Etappe 5 gleich schnell, die erste war so schnell wie Etappe 4.

**Vereinfacht, damit es für die Frage nach dem Bauen reicht:**

- Mobilkrane stehen mindestens 72 m auseinander, weil jeder eine Haltespur unter sich braucht. An ein 100-m-Schiff passen damit zwei. Sie bleiben an ihrer Stelle und fahren nicht am Kai entlang.
- Schiffe liegen nur an einem geraden Stück ab 100 m, nicht um eine Ecke herum.
- Je Gasse höchstens zwei Reach Stacker, zwei erst ab 100 m Länge.
- In einem tiefen Lager kann oft nur einer zugleich tragen, das reicht für etwa zwei Krane. Für mehr braucht es ein zweites Lager.
- Lager, Halde und Abstellplatz liegen immer an einer geraden Straße. Das Konzept sieht frei aufgezogene Teilflächen vor, deren Stellplätze und Fahrgassen sich selbst einrichten. 💬 Ob das nötig ist, zeigt sich beim Probieren.
- Bauen kostet nichts, Preise kommen in Etappe 7.
- Ein zu kleiner Hafen staut sich. Schiffe kommen nach festem Plan, je Kran einer.
- Spielstände aus früheren Fassungen passen nicht mehr.

### Etappe 4 im Einzelnen

- **Ablauf:** Etwa alle acht Stunden bringt ein Schiff 1.900 bis 2.500 t Kies. Ein Mobilkran mit Greifer schüttet ihn auf eine Halde. Ein Radlader belädt Kipper, die ihn über dasselbe Tor und dieselbe Landstraße abfahren wie die Container.
- **Eine Lieferung an mehreren Orten:** Klickt man das Kiesschiff an, steht dort, wie viel seiner Lieferung noch an Bord ist, auf der Halde liegt, am Kran, im Radlader oder auf Kippern ist und schon abgefahren wurde. Es ergibt immer die ganze Menge, auf das Kilogramm.
- **Die Halde ist eine Form, kein Zähler:** Sie wächst dort, wo der Greifer öffnet, rutscht bei mehr als 40° nach und wird vom Radlader angeschnitten.
- **Ist die Bedingung „kein neuer Baustein“ erfüllt?** Ja, die 15 Bausteine aus dem [Fundament](FUNDAMENT.md) reichen. Im Code war die Demo aber zu eng gebaut. Fahrpläne, Liegeplätze, Krane und Fahrzeugarten hängen jetzt an der Ware statt fest an Containern. Neu geschrieben sind Lieferung, Halde und Radlader.
- **Zahlen aus dem Research:** Dichte und Schüttwinkel (R03), Größe des Radladers (R19). Fahrplan, Menge je Schiff und Abstand der Kipper sind Annahmen für die Demo.
- **Weggelassen:** Umladen direkt vom Schiff in den Lkw, das die Probereise im Fundament nennt. Kies geht immer über die Halde. Staub, Regen und eine Waage gibt es auch nicht.

## Was dabei herauskam

Erkenntnisse, die auch für Konzept und Research zählen:

- **Zugmaschinen brauchen einen Abstellplatz.** Ohne Arbeit stehen sie sonst unter dem Kran oder auf der Straße, und das wirkt sofort falsch.
- **Lagergeräte gehören zum ganzen Terminal,** nicht zu einem Block. Höchstens zwei Reach Stacker je Block, sonst stehen sie sich im Weg.
- **Gehalten wird neben der Fahrspur.** Ohne Haltebuchten staut es sich hinter jedem Lkw.
- **Stapeln nach Abholzeit lohnt sich:** 66 bis 74 % weniger Umstapeln als mit dem nächsten freien Platz.
- **Pausen und Schichten** gibt es noch nicht.
- **Ist das Lager voll, müssen Zugmaschinen weg vom Kran.** Beim Messen mit anderen Startwerten standen sie dort bis zu 38 Minuten. Das war schon in Etappe 3 so und fiel im Standardlauf nicht auf. Jetzt fahren sie nach fünf Minuten auf den Abstellplatz, und niemand steht dort länger als neun Minuten.
- **Schiffe brauchen Abstand am ganzen Kai.** Mit dem dritten Liegeplatz fuhr ein auslaufendes Schiff zu dicht an einem ablegenden vorbei. Jetzt wartet das zweite, bis das erste an seinem Liegeplatz vorbei ist.
- **Der Ablauf war in Etappe 3 noch zu fest eingebaut.** Etappe 4 hat ihn für eine zweite Warenart geöffnet. Weiter fest sind: Ein Block gehört Reach Stackern, und eine Halde hat genau einen Radlader.
- **Umbauen im Betrieb ist der schwierigste Teil am Bauen.** Fahrzeuge, Aufträge und Ladung ziehen bei jedem Eingriff auf das neue Straßennetz um. Geprüft wird das mit tausenden zufälligen Umbauten, ohne Zusammenstoß und ohne Verlust.
- **Schräge Kreuzungen brauchen eigene Prüfungen.** Beim Abreißen berührten sich zwei Fahrzeuge, weil das Spiel zwei Wege mit demselben Ziel nicht als Konflikt erkannte. Im rechtwinkligen fertigen Hafen fiel das nie auf. Behoben, und eine eigene Prüfung rechnet es jetzt nach.

- **Tiefe Lager können sich selbst zustellen.** Mit mehreren Gassen versperrten Reach Stacker einander so den Weg, dass nichts mehr ging und sich 81 Fahrzeuge stauten. Jetzt sucht das Spiel dann wie bei einem Schiebepuzzle die kürzeste Folge von Zügen, und nur dieses Lager hält kurz an. In echt nimmt man für tiefe Blöcke deshalb Portalkrane oder Portalstapler. 💬 Das spricht dafür, dass tiefe Lager später an ein anderes Lagersystem gebunden sind.
- **Was besprochen ist, muss beim Bauen nachgeschlagen werden.** Der feste Liegeplatz je Kran stand gegen eine Entscheidung im Konzept und fiel erst Leon auf.

## Offen für den Projektchat

- **Straßentypen und Laternen am Straßenrand** (Leon, 2026-12-29), ausdrücklich nicht für die Demo. Notiert in [DEMO.md](DEMO.md), Abschnitt 6.
- **Das Bauen soll sich stärker an Cities: Skylines orientieren** und flüssiger werden (Leon, 2026-12-29). Was genau, zeigt das nächste Probieren.
- Die fünf Punkte in [DEMO.md](DEMO.md), Abschnitt 4. Nr. 3 (Containerbrücke) und Nr. 4 (Schlepper) müssen vor Etappe 6 entschieden sein.
- R18, der Gesamtkatalog der Fahrzeuge und Geräte. Gebraucht erst für die endgültigen Modelle.
- Ein schwächerer Rechner zum Messen, etwa RTX 2060 und 8 GB.
