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
| 4 Kies | in Arbeit | |

## Was dabei herauskam

Erkenntnisse, die auch für Konzept und Research zählen:

- **Zugmaschinen brauchen einen Abstellplatz.** Ohne Arbeit stehen sie sonst unter dem Kran oder auf der Straße, und das wirkt sofort falsch.
- **Lagergeräte gehören zum ganzen Terminal,** nicht zu einem Block. Höchstens zwei Reach Stacker je Block, sonst stehen sie sich im Weg.
- **Gehalten wird neben der Fahrspur.** Ohne Haltebuchten staut es sich hinter jedem Lkw.
- **Stapeln nach Abholzeit lohnt sich:** 65 bis 74 % weniger Umstapeln als mit dem nächsten freien Platz.
- **Pausen und Schichten** gibt es noch nicht.
- **Der Ablauf war in Etappe 3 noch zu fest eingebaut:** Der Kran übergab nur an Zugmaschinen, es gab genau zwei Fahrzeugarten, und jeder Block war auf Reach Stacker zugeschnitten. Etappe 4 öffnet das, soweit Kies es braucht. Mehrere Krane an einem Schiff folgen mit der Containerbrücke in Etappe 6.

## Offen für den Projektchat

- Die fünf Punkte in [DEMO.md](DEMO.md), Abschnitt 4. Keiner hält Etappe 4 oder 5 auf.
- Hat fehlendes Licht Folgen für den Betrieb? (Konzept, Abschnitt 12, Punkt 12) Gebraucht vor Etappe 5.
- Sollen eigene Tore, Namen für alles und mehrere Straßenanschlüsse schon in Etappe 5 kommen? (Vorschlag in DEMO.md, Abschnitt 6)
- R18, der Gesamtkatalog der Fahrzeuge und Geräte. Gebraucht erst für die endgültigen Modelle.
- Ein schwächerer Rechner zum Messen, etwa RTX 2060 und 8 GB.
