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

## Ergebnisse der Aufträge vom 2026-12-30

Stand 18 Uhr, gelesen und an den Bildern geprüft von Claude im Projektchat. **Leons Urteil steht noch aus.**

| Auftrag | Ergebnis |
|---|---|
| A [Baulabor](../labor/bauen/ERGEBNIS.md) | Alle Teile gebaut. In Leons vier Szenen entsteht nur, was gebaut wird, und Rückgängig stellt alles wieder her. Abnahme abgeschlossen. **Leon: „besser als vorher, aber immer noch nicht ideal“**, Mängel in [BAUEN.md](BAUEN.md), Abschnitt 9 |
| B [Fahrversuch](../labor/fahren/ERGEBNIS.md) | Freies Fahren klappt mit bis zu 100 Fahrzeugen je Fläche. Offen: Nach einem Umbau dauert das Vorrechnen der Wege rund 150 s |
| C [Research](research/ERGEBNIS.md) | R18 und R21 bis R24 fertig, fünf Fragen für Leon in [FRAGEN.md](research/FRAGEN.md) |
| D [Look-Probe](../labor/look/ERGEBNIS.md) | Eine Hafenecke bei Tag, Abend und Nacht, auch mit 20.000 Containern über 60 Bilder je Sekunde auf Leons Rechner. **Leon: „gefällt mir sehr, sehr gut“**, Einzelheiten in [LOOK.md](LOOK.md) |
| E [Modellwerkstatt](../labor/werkstatt/ERGEBNIS.md) | Ablauf funktioniert, vier Modelle. Sie sehen schlichter aus als die aus D |
| F [Steckbriefe](../labor/steckbriefe/ERGEBNIS.md) | Fertig (20:30 Uhr): zwölf Vorbilder und die Flottenliste Evergreen. Stichproben aus vier Quellen stimmten. Welche Werte gelten, wenn es zwei Steckbriefe gibt, steht in [MODELLE.md](MODELLE.md), Abschnitt 5 |
| J [Verfahrenskatalog](VERFAHREN.md) | Fertig: Alle 37 Ketten passen in vier Bausteine, wenn diese etwas weiter gefasst werden. Dazu das [Baumenü](BAUMENUE.md) mit 117 Einträgen. Die drei Entscheidungen für die nächste Demo hat Leon getroffen, vier sind offen |
| I [Modelle](../labor/modelle/ERGEBNIS.md) | Fertig: 22 Modelle und 18 Container-Gestaltungen im Aussehen der Look-Probe, langsamster Blick 73 Bilder je Sekunde. Schwach sind noch Menschen aus der Nähe und einzelne Lichter bei Nacht. **Leon: „insgesamt sah es schon echt gut aus“**, Mängel in [LOOK.md](LOOK.md), Abschnitt 5, behebt Auftrag L |
| K [Baulabor, zweite Runde](../labor/bauen/ERGEBNIS.md) | Fertig. **Leon: „wieder besser, aber immer noch nicht wirklich gut“**, Punkte in [BAUEN.md](BAUEN.md), Abschnitt 10. Weiter mit Auftrag O |
| O [Baulabor, dritte Runde](../labor/bauen/ERGEBNIS.md) | Fertig bis auf Teil 8 (zwei Lagersysteme, Belag aus der Look-Probe). Für Windows und Mac gebaut. **Leons Urteil steht aus** |
| P [Betriebskern](../labor/betrieb/ERGEBNIS.md) | Fertig (2027-01-01). 1.000 Zufallshäfen ohne Fehler, 8 von 8 Szenarien, Gegenprobe 10 von 10. **Unter Linux von Claude nachgerechnet:** alle 10 Prüfsummen stimmen mit Windows überein, Szenarien und Gegenprobe bestehen auch dort. Der 1.000er-Lauf selbst lief nur unter Windows. Offen: Beladen, Anschluss ans Baulabor. Zum Ansehen: `labor/betrieb/betrieb.html` |
| S [Belastungstest](../labor/last/ERGEBNIS.md), Teil 1 | Fertig: Hafen für alle Stufen, bewegte Dinge, Messprogramm mit Ruheprüfung. **Teil 2 (Messen) wartet auf Leon** und einen freien Rechner |
| Look-Demo für den Mac | Gebaut über `.github/workflows/modelle-mac.yml`, 3D-Bild dort halb so fein, mit Reglern. Auf dem simulierten Mac von GitHub laufen die Tagbilder, **beim Wechsel auf Nacht stürzt sie dort ab.** Auf einem echten Mac ungeprüft |
| Q Modelle, dritte Runde | Seit 00:57 Uhr keine neue Datei, nichts im Repo. Ursache unbekannt |
| R [Steckbriefe, dritte Runde](../labor/steckbriefe/ERGEBNIS-3.md) | Fertig: Bahnkran und elf Anlagen, 194 Werte. Noch nicht stichprobenartig geprüft |
| L [Modelle, zweite Runde](../labor/modelle/ERGEBNIS.md) | Fertig: Spiegelungen, Nachtlicht, Krane, Portalhubwagen, Terminalfarben. **Leon: „Ich bin sehr zufrieden“**, das Aussehen ist die Grundlage fürs Spiel. Offenes in [LOOK.md](LOOK.md), Abschnitt 6 |
| H [Wege nach einem Umbau](../labor/fahren/umbau/ERGEBNIS.md) | Fertig: Der Betrieb läuft beim Umbauen weiter, alle Muss-Werte erreicht, 1.000 Umbauten ohne Zusammenstoß. Weiter mit Auftrag P |
| M [Steckbriefe, zweite Runde](../labor/steckbriefe/ERGEBNIS-2.md) | Fertig: 14 weitere Vorbilder. Schwach ist nur der Bahnkran mit sechs Werten, er muss vor dem Modellieren ergänzt werden |
| N [Baumenü zum Anklicken](../labor/menue/ERGEBNIS.md) | Fertig, `index.html` per Doppelklick. Wegwahl von Claude durchgeklickt, sie folgt den Regeln. **Leons Versuch steht aus** |
| G Reedereien | 36 Reedereien mit Namen, Farben und Bildern, liegen bei Leon und warten auf seine Auswahl |

## Noch nichts Endgültiges

**Das Aussehen ist Platzhalter:** Straßen, Böden, Gebäude, Fahrzeuge, Schiffe und Krane. Laut Bauplan reichen einfache Modelle bis Etappe 7. Die richtigen Modelle entstehen später über einen festgelegten Ablauf, nach Leons Vorstellung am ehesten mit ChatGPT. Dafür wird auch der Gesamtkatalog R18 gebraucht.

## Was gebaut ist

| Etappe | Inhalt | Urteil von Leon |
|---|---|---|
| 1 Grundgerüst | Karte 2 × 2 km, freie Kamera, Uhr, vier Tempostufen, Speichern | gefällt sehr |
| 2 Der erste Container | Schiff, Mobilkran, Zugmaschine, Reach Stacker, Lkw, Verkehr, Licht bei Nacht | Tempo passt |
| 3 Kluge Planung | zwei Liegeplätze, vier Blöcke, Stapeln nach Abholzeit, Wartegründe bis zur Ursache | erst drei Mängel, nach der Überarbeitung „erstmal klug“ |
| 4 Kies | dritter Liegeplatz mit Greifer, Halde, Radlader und Kippern, läuft neben den Containern | passt |
| 5 Selbst bauen | Straßen, Kaimauer, Terminal, Lager, Geräte, Tore und Licht selbst setzen, umbauen und abreißen, während der Hafen läuft | zweite Fassung: ein eigener Hafen kam nicht zustande (2026-12-30). Dritte Fassung: „Man kann sie so einfach nicht spielen“ (2026-12-30). Angehalten, siehe [BAUEN.md](BAUEN.md) |

### Etappe 5, dritte Fassung

Leon hat die zweite Fassung am 2026-12-30 probiert, sein Feedback steht im [Konzept](KONZEPT.md), Abschnitt 1. **Die gemeinsame Ursache:** Lager, Halde, Abstellplatz und Kran hingen im Code an einer geraden Straße, jeweils mit eigenen festen Abständen. Das Konzept sieht dagegen frei aufgezogene Teilflächen vor. Dem Vorschlag für eine dritte Fassung hat Leon am selben Tag zugestimmt. Das wurde daraus:

| Entschieden (Leon, 2026-12-30) | Gebaut |
|---|---|
| Das Terminal ist eine befahrbare Fläche | Lager, Halde und Parkplatz zieht man darin auf. Fahrwege entstehen von selbst und sind auf dem Boden zu sehen, auch schon beim Ziehen. Eine Straße braucht nur der Anschluss nach draußen |
| Straßen passen sich an, statt abzulehnen | Nahe Kreuzungen wachsen zusammen, Straßen gehen ab 10 m, das Ende ist schlicht. Endet eine Straße im Terminal oder an seinem Rand, schließt sie dort an die Fahrwege an |
| Krane fahren am Kai zum Schiff | Man setzt so viele, wie nebeneinander passen, einen je 16 m. Vor dem Klick steht da, wie viele zugleich an einem Schiff arbeiten |
| Der Kai erklärt sich beim Ziehen | Schiffsumrisse an der Kante, dazu wie viele Schiffe passen und wie viele Meter bis zum nächsten fehlen |
| Eine Liste zeigt den ganzen Weg der Ladung | oben links, getrennt für Container und Kies, von Anfang an. Der nächste offene Schritt ist erklärt |
| Fahrzeuge kauft man im Menü des Terminals | Zugmaschinen und Reach Stacker kauft man mit Plus und Minus in der Auskunft des Terminals |
| Kies geht auch direkt in den Kipper | Die Halde ist freiwillig. Mit Halde ist das Schiff schneller leer |

**Die Bedingung dafür:** Jemand baut auf leerem Gelände ohne Anleitung einen Hafen, und das erste Schiff wird gelöscht. Ein neuer Test baut deshalb ohne eingebautes Wissen über Abstände. Er zieht ungefähr irgendwo und reagiert nur auf das, was am Bildschirm steht. Im ersten Anlauf gelang das bei 49 von 80 Häfen, jetzt bei 478 von 480, dazu bei 8 von 8 mit der Maus im fertigen Spiel. In den zwei übrigen zog der Test die Straße achtmal hintereinander in sein eigenes Lager und gab dann auf. Danach läuft jeder Hafen fünf Tage weiter, ohne dass sich jemand festfährt. **Ob es einem Menschen genauso geht, kann der Test nicht zeigen.** Er liest jeden Hinweis und befolgt ihn.

**Was anders ist als angekündigt:**

- **An 100 bis 125 m Kai arbeitet meist nur ein Kran zugleich,** angekündigt waren etwa zwei. Jeder braucht unter sich Platz zum Halten, und dieser kurze Kai verliert an beiden Enden Platz für die Kurven der Fahrwege. Weitere Krane darf man setzen, sie warten dann. Ein längerer Kai schafft bis zu drei an einem Schiff.
- **Flächen im Terminal liegen längs oder quer zur Kaikante.** Schräg geht nur an einer eigenen Straße.
- **Fahrzeuge fahren auf den Fahrwegen,** nicht völlig frei über die Fläche. So bleiben Vorfahrt, Halten und Stau nachvollziehbar.

### Etappe 5, zweite Fassung

Leon hat die erste Fassung am 2026-12-29 probiert. Danach kamen Hilfslinien, der Abriss einzelner Straßenabschnitte, Lager mit 2 bis 14 Reihen, freies Anlegen am ganzen Kai, mehrere Krane je Schiff und Kaimauern mit Ecken. Stillstände von 10 bis 20 Sekunden beim Bauen sind seitdem weg.

**Hier wich der Code vom Konzept ab:** „Kai ohne feste Plätze“ ist seit 2026-12-27 entschieden, die erste Fassung hatte trotzdem einen Liegeplatz je Kran. Noch nicht dabei sind Vorrang für Reedereien, reservierte Abschnitte und der Liegeplan zum Ansehen.

### Etappe 5 im Einzelnen

- **Zwei Wege hinein:** leeres Gelände, auf dem alles selbst gebaut wird, oder der fertige Hafen zum Umbauen. Er besteht aus denselben Bauteilen, es gibt keinen Sonderfall mehr.
- **Werkzeuge:** Straße (auch Kurve und Einbahn), Kaimauer, Terminal, Containerlager, Halde, Parkplatz, Mobilkran, Greiferkran, Tor, Lichtmast, Laterne, Gebäude. Alles darf schräg stehen. Einrasten, Winkel und Raster lassen sich abschalten.
- **Was von selbst entsteht:** Fahrwege im Terminal, Kreuzungen, Haltebuchten, Gassen für Reach Stacker, das Hafenbecken vor der Kaimauer.
- **Hinweise:** Geht etwas nicht, steht der Grund am Zeiger, wo möglich mit den Metern, die fehlen. Oben links steht der Weg der Ladung.
- **Abriss:** Leeres verschwindet sofort, alles andere wird vorgemerkt, geleert und dann abgerissen. Es geht nichts verloren. Ein ganzes Terminal im Betrieb war nach 20 Stunden leer.
- **Leons Entscheidungen sind umgesetzt:** Tore selbst setzen, alles Gebaute benennen, eigene Straßen bis zum Kartenrand als weitere Anschlüsse. Fehlendes Licht hat keine Folgen.
- **Bedingungen aus dem Bauplan:** In den Prüfungen erfüllt, am 2026-12-30 auf Leons Rechner. Kein Fahrzeug verschwindet, und die Ausgänge bleiben erreichbar: 48 Läufe mit wilden Umbauten über je einen Tag. Schlimme Formen bringen das Spiel nicht aus dem Tritt: 3.946 Versuche, 566 davon gebaut, der Rest mit einem Grund abgelehnt. Ein Eingriff im laufenden Betrieb rechnet im Mittel 17 ms und höchstens 47 ms, die Grenze ist 100 ms. Ein Spieltag rechnet meist um 170 ms, einzelne Messungen bis 192 ms, die Grenze ist 200 ms.
- **Bildzeit bei 2560 × 1440:** im Mittel 3,5 ms, langsamstes Prozent 7,9 ms, Tag und Nacht fast gleich. Die Grenzen sind 6 und 12 ms. Ein schwächerer Rechner ist noch nicht geprüft.

**Vereinfacht, damit es für die Frage nach dem Bauen reicht:**

- Krane bleiben auf ihrem Stück gerader Kante, um Ecken fahren sie nicht.
- Schiffe liegen nur an einem geraden Stück ab 100 m, nicht um eine Ecke herum.
- Je Gasse höchstens zwei Reach Stacker, zwei erst ab 100 m Länge.
- In einem tiefen Lager kann oft nur einer zugleich tragen, das reicht für etwa zwei Krane. Für mehr braucht es ein zweites Lager.
- Am Rand der Karte kommt an manche Kaimauer kein Schiff, weil der Platz zum Eindrehen fehlt. Das steht beim Ziehen da.
- Bauen kostet nichts, Preise kommen in Etappe 7.
- Ein zu kleiner Hafen staut sich. Schiffe kommen nach festem Plan.
- Spielstände aus früheren Fassungen passen nicht mehr.

### Etappe 4 im Einzelnen

- **Ablauf:** Etwa alle acht Stunden bringt ein Schiff 1.900 bis 2.500 t Kies. Ein Mobilkran mit Greifer schüttet ihn auf eine Halde. Ein Radlader belädt Kipper, die ihn über dasselbe Tor und dieselbe Landstraße abfahren wie die Container.
- **Eine Lieferung an mehreren Orten:** Klickt man das Kiesschiff an, steht dort, wie viel seiner Lieferung noch an Bord ist, auf der Halde liegt, am Kran, im Radlader oder auf Kippern ist und schon abgefahren wurde. Es ergibt immer die ganze Menge, auf das Kilogramm.
- **Die Halde ist eine Form, kein Zähler:** Sie wächst dort, wo der Greifer öffnet, rutscht bei mehr als 40° nach und wird vom Radlader angeschnitten.
- **Ist die Bedingung „kein neuer Baustein“ erfüllt?** Ja, die 15 Bausteine aus dem [Fundament](FUNDAMENT.md) reichen. Im Code war die Demo aber zu eng gebaut. Fahrpläne, Liegeplätze, Krane und Fahrzeugarten hängen jetzt an der Ware statt fest an Containern. Neu geschrieben sind Lieferung, Halde und Radlader.
- **Zahlen aus dem Research:** Dichte und Schüttwinkel (R03), Größe des Radladers (R19). Fahrplan, Menge je Schiff und Abstand der Kipper sind Annahmen für die Demo.
- **Weggelassen:** Staub, Regen und eine Waage. Umladen direkt vom Schiff in den Kipper kam mit Etappe 5 dazu.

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

- **Ein Test mit Vorwissen prüft das Falsche.** Der alte Bautest kannte alle Abstände, war immer grün, und trotzdem kam bei Leon kein Hafen zustande. Seitdem baut ein zweiter ohne Vorwissen.
- **Das Spiel darf keine Lage annehmen, die später im Weg ist.** Ein Lager passte oft genau, nahm aber den Kranen den Fahrweg oder ließ keinen Weg nach draußen. Jetzt probiert das Spiel vor dem Klick mehrere Lagen durch und nimmt eine, mit der der Hafen noch funktioniert.
- **Bis zum ersten Schiff zu prüfen reicht nicht.** Ein ganz normaler Hafen lief einen Tag lang gut und stand danach still: Eine Zugmaschine wartete an der Straße nach draußen und musste zum Wenden durch die Schlange vor dem Tor. Gefunden hat das erst der Test, der ein volles Lager abreißt. Jetzt laufen alle Testhäfen länger.
- **Stau entsteht oft beim Warten, nicht beim Fahren.** Wer auf eine besetzte Haltebucht wartet, darf weder eine Kreuzung noch den Weg eines Reach Stackers versperren. In einem sehr verbauten Hafen kann trotzdem einmal ein Stau bleiben, den nur ein Umbau löst.

## Offen für den Projektchat

- **Straßentypen und Laternen am Straßenrand** (Leon, 2026-12-29), ausdrücklich nicht für die Demo. Notiert in [DEMO.md](DEMO.md), Abschnitt 6.
- **Das Bauen soll sich stärker an Cities: Skylines orientieren** und flüssiger werden (Leon, 2026-12-29). Was genau, zeigt das nächste Probieren.
- Die fünf Punkte in [DEMO.md](DEMO.md), Abschnitt 4. Nr. 3 (Containerbrücke) und Nr. 4 (Schlepper) müssen vor Etappe 6 entschieden sein.
- R18, der Gesamtkatalog der Fahrzeuge und Geräte. Gebraucht erst für die endgültigen Modelle.
- Ein schwächerer Rechner zum Messen, etwa RTX 2060 und 8 GB.
