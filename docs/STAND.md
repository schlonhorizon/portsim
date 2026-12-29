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
| 4 Kies | dritter Liegeplatz mit Greifer, Halde, Radlader und Kippern, läuft neben den Containern | gebaut am 2026-12-29, Urteil steht aus |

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
- **Stapeln nach Abholzeit lohnt sich:** 64 bis 75 % weniger Umstapeln als mit dem nächsten freien Platz.
- **Pausen und Schichten** gibt es noch nicht.
- **Ist das Lager voll, müssen Zugmaschinen weg vom Kran.** Beim Messen mit anderen Startwerten standen sie dort bis zu 38 Minuten. Das war schon in Etappe 3 so und fiel im Standardlauf nicht auf. Jetzt fahren sie nach fünf Minuten auf den Abstellplatz, und niemand steht dort länger als neun Minuten.
- **Schiffe brauchen Abstand am ganzen Kai.** Mit dem dritten Liegeplatz fuhr ein auslaufendes Schiff zu dicht an einem ablegenden vorbei. Jetzt wartet das zweite, bis das erste an seinem Liegeplatz vorbei ist.
- **Der Ablauf war in Etappe 3 noch zu fest eingebaut.** Etappe 4 hat ihn für eine zweite Warenart geöffnet. Weiter fest sind: Ein Block gehört Reach Stackern, eine Halde hat genau einen Radlader, und jeder Kran hat seinen Liegeplatz. Mehrere Krane an einem Schiff folgen mit der Containerbrücke in Etappe 6.

## Offen für den Projektchat

- Die fünf Punkte in [DEMO.md](DEMO.md), Abschnitt 4. Keiner hält Etappe 5 auf.
- Hat fehlendes Licht Folgen für den Betrieb? (Konzept, Abschnitt 12, Punkt 12) Gebraucht vor Etappe 5.
- Sollen eigene Tore, Namen für alles und mehrere Straßenanschlüsse schon in Etappe 5 kommen? (Vorschlag in DEMO.md, Abschnitt 6)
- R18, der Gesamtkatalog der Fahrzeuge und Geräte. Gebraucht erst für die endgültigen Modelle.
- Ein schwächerer Rechner zum Messen, etwa RTX 2060 und 8 GB.
