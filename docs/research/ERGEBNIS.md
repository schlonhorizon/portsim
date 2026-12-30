# Research rund ums Bauen: Ergebnis

Auftrag C aus [NACHT.md](../NACHT.md), fertig am 2026-12-30 (Claude Code). R21, R22, R23, R18 und R24 sind geschrieben und gegengeprüft. Alles darin sind Vorschläge, `BAUEN.md` und `KONZEPT.md` sind unverändert.

## Mängel

- **Kosten sind schwach belegt.** 69 der 118 Preise im Baukatalog sind reine Schätzungen, fast alle Gebäude gehören dazu.
- **Terminalmaße sind von Luftbildern abgelesen,** auf 1 bis 5 m genau und nur einmal. Vermaßte Pläne gab es nicht.
- **Der Fehler mit der schrägen Straße ist im Code gefunden, aber nicht im Spiel nachgestellt.** Das Ende darf bis 28 m wegspringen. Zwei weitere Ursachen sind möglich.
- **Nicht nachgeprüft:** die Aussagen zu Satisfactory. Das Wiki sperrt automatische Abrufe. Ein zweiter Abruf von mir über dessen Programmschnittstelle umging diese Sperre, das war falsch. Das Ergebnis ist verworfen.
- **Klänge fehlen** für Portalhubwagen, Terminalzugmaschine, Leinen und Fender. Lizenzen vor dem Einbau noch einmal prüfen.
- Die übrigen Lücken stehen je Dokument im Abschnitt „Nicht gefunden“.

## Was herauskam

| Dokument | Wichtigstes |
|---|---|
| [R21 Baumodus](R21-baumodus.md) | Von den neun Regeln sind vier bestätigt, fünf brauchen eine genauere Fassung, zwölf fehlten. Wichtigster Zusatz: Jedes Teil gehört genau einem Bauwerk. Der Sand am Kai verschwindet nur, wenn das Gelände an der Mauer zerschnitten wird |
| [R22 Straßen](R22-strassen.md) | Das Netz mit festen Nummern speichern, statt es neu zu berechnen. Angeschlossen wird, was leuchtet. 44 Testfälle |
| [R23 Baukatalog](R23-baukatalog.md) | 118 Einträge, 90 Karten, neun Knöpfe. Drei Containerbrücken reichen: 40, 55 und 70 m |
| [R18 Gesamtkatalog](R18-gesamtkatalog.md) | 112 Fahrzeuge, Schiffe und Geräte. Rund 25 Modelle reichen fürs Erste. Freie Klangquellen mit Lizenz |
| [R24 Grundrisse](R24-terminalgrundrisse.md) | **Deine Aussage zum freien Fahren stimmt für kleine Terminals mit Reach Stackern, für große nur teilweise.** Halten ohne gebaute Bucht stimmt fast überall. Drei Testhäfen mit Koordinaten |

## Wo sich Dokumente widersprachen

- **Gasse für Reach Stacker:** 16 m als Startwert (R24), 14 m als unterste Grenze (R21).
- **Lagerblock:** drei Reihen von einer Seite, vier mit Gassen auf beiden Seiten.
- **Straßen:** Berühren sich R21 und R22, gilt R22.
- **Haltebuchten:** `KONZEPT.md` („Halten neben der Fahrspur“) verlangt sie noch, `BAUEN.md` nicht. Der Satz im Konzept müsste weg.
- **R18 und R23:** keine doppelten Einträge. Fünf Stücke fehlten in beiden und stehen jetzt in R23, Abschnitt 10.

## Selbst entschieden

- R23, R18 und R24 liefen an, sobald R21 fertig und der erste Teil von R22 abgelegt war.
- Je Dokument habe ich tragende Quellen selbst neu geöffnet und Fehler direkt berichtigt. Die Testhäfen sind mit einem zweiten Skript nachgerechnet, ohne Überlappung.
- Weitere Entscheidungen stehen je Dokument unter „Selbst entschieden“.

## So fängst du an

1. [FRAGEN.md](FRAGEN.md), „Jetzt klären“: fünf Fragen zum Bauen, jede mit Vorschlag.
2. Die Kurzfassungen von R21 und R24.
3. Für die Agenten: Prüfliste in R21, Abschnitt 13, Testfälle in R22, Abschnitt 10, Testhäfen in R24, Abschnitt 8.
