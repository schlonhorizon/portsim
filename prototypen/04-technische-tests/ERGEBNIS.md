# Ergebnis der technischen Tests

**Stand 2026-12-29 · gemessen von Claude Code.** Auftrag: [TESTS.md](../../docs/TESTS.md). Der Code ist Wegwerfcode.

## 1. Bestanden oder nicht

| Test | Ergebnis |
|---|---|
| 1 Bild | **erste Messung nicht bestanden:** 4 von 5 Grenzwerten erfüllt, einer knapp verfehlt (2,03-fach statt höchstens 2-fach). **Wiederholung von Stufe B bestanden** (1,74-fach). Was zählt, entscheidet Leon |
| 2 Verkehr | noch nicht begonnen, wartet auf Leon |
| 3 Gleiches Ergebnis | noch nicht begonnen, wartet auf Leon |

**Test 1, erste Messung** (RTX 4070, 2560 × 1440, mittlerer von drei Läufen):

| Grenzwert | erlaubt | gemessen | |
|---|---|---|---|
| Stufe A, mittlere Bildzeit | 12 ms, Ziel 6 ms | 1,03 ms | bestanden, Ziel erreicht |
| Stufe B, mittlere Bildzeit | 16 ms | 1,32 ms | bestanden |
| Stufe A, langsamstes Prozent | 2-mal Mittelwert | 1,98-mal (2,03 ms) | knapp bestanden |
| Stufe B, langsamstes Prozent | 2-mal Mittelwert | **2,03-mal (2,67 ms)** | **nicht bestanden** |
| Stufe A, Grafikspeicher | 4,5 GB | 0,67 GB | bestanden |

**Wiederholung von Stufe B am selben Tag,** gleiche Fassung, gleiche Grenzwerte, wieder drei Läufe. Vorher war festgelegt, dass das erste Ergebnis stehen bleibt. Anlass: Laut Leon wurden während der ersten Messung nebenbei andere Programme geöffnet und geschlossen.

| Stufe B, 1440p | erlaubt | erste Messung | Wiederholung |
|---|---|---|---|
| mittlere Bildzeit | 16 ms | 1,32 ms | 1,26 ms |
| langsamstes Prozent | 2-mal Mittelwert | 2,03-mal (2,67 ms) | 1,74-mal (2,19 ms) |
| Verhältnis, alle drei Läufe | | 1,70 / 1,99 / 2,03 | 1,69 / 1,74 / 1,86 |
| längstes Bild, alle drei Läufe | | 4 / 52 / 93 ms | 3 / 3 / 41 ms |

## 2. Messwerte

AMD Ryzen 5 7600X, NVIDIA GeForce RTX 4070 (Treiber 621.14), 32 GB Arbeitsspeicher, Windows 11. Godot 4.8 stable .NET, Forward+ mit Vulkan, Kantenglättung MSAA 2×, fertige Fassung ohne Editor, Bildsynchronisation aus. Je Lauf 60 Sekunden Kamerafahrt nach dem Aufwärmen.

| Erste Messung, mittlerer Lauf | A 1440p | B 1440p | A 1080p | B 1080p |
|---|---|---|---|---|
| mittlere Bildzeit | 1,03 ms | 1,32 ms | 0,66 ms | 0,96 ms |
| langsamstes Prozent | 2,03 ms | 2,67 ms | 1,49 ms | 2,32 ms |
| Verhältnis, mittlerer Lauf | 1,98 | 2,03 | 2,26 | 2,42 |
| Verhältnis, alle drei Läufe | 2,13 / 1,98 / 2,02 | 1,70 / 1,99 / 2,03 | 2,25 / 2,26 / 2,26 | 2,42 / 3,79 / 1,96 |
| längstes Bild, alle drei Läufe | 44 / 5 / 12 ms | 4 / 52 / 93 ms | 3 / 3 / 3 ms | 115 / 6 / 7 ms |
| Zeichenaufträge, Mittel / höchstens | 204 / 384 | 674 / 1.252 | 202 / 384 | 665 / 1.253 |
| Dreiecke, Mittel / höchstens | 0,9 / 2,7 Mio. | 1,6 / 2,8 Mio. | 0,9 / 2,7 Mio. | 1,6 / 2,8 Mio. |
| Grafikspeicher laut Windows | 670 MB | 682 MB | 635 MB | 623 MB |
| Arbeitsspeicher | 637 MB | 676 MB | 631 MB | 675 MB |

Alle Läufe stehen in [test1-bild/messwerte](test1-bild/messwerte).

**So ist gerechnet:** „Langsamstes Prozent“ ist der Mittelwert der langsamsten 1 % aller Bilder. Das stand vor der Messung fest, TESTS.md lässt die Rechenart offen. Die mildere Lesart (99. Perzentil) ergäbe in 1440p 1,78 für A und 1,76 für B. Sie zählt hier nicht. Der mittlere Lauf ist der mit der mittleren Bildzeit.

**Einschränkungen**

- **Der Rechner war nicht ganz frei.** Ein anderes Programm kodierte vor und nach der Messung Video auf der Grafikkarte (8 bis 13 % der Videoeinheit). Das lief auch bei der Wiederholung weiter. Am Ende der Wiederholung war kein neu gestartetes Programm offen.
- **Die Szene ist einfacher als ein Spiel:** keine Texturen, keine Menschen, keine Oberfläche, keine Simulation, kein Wetter.
- Rundum verdeckte Container werden nicht gezeichnet. Von 200.000 im Lager und rund 21.000 auf den Schiffen sind etwa 149.000 einzeln zeichenbar.
- Schatten reichen 1.500 m weit. In der hohen Übersicht sieht man deshalb kaum welche.

## 3. Was überrascht hat

- **Zehnmal so viele Container kosten kaum mehr.** Von A nach B steigt die Bildzeit in 1440p nur um 28 %. Blöcke, die von Weitem ein einziger Körper mit Muster sind, tragen den Hafen.
- **Schwer ist die Gleichmäßigkeit, nicht die Menge.** Vereinzelt dauerte ein Bild 41 bis 115 ms, das kann man als Ruckler sehen. In der ersten Messung traf es 4 von 12 Läufen, bei Sekunde 11, 23, 47,5 und 48 der Fahrt, in der Wiederholung 1 von 3 (41 ms bei Sekunde 59,5). Zwei davon liegen dicht beieinander am Schiff, in fünf anderen Läufen von B blieb aber jedes Bild unter 7 ms. Das passt zu Störungen durch andere Programme, bewiesen ist es nicht.
- **Im gewerteten Lauf von B gab ein einziges Bild den Ausschlag.** Ohne das Bild mit 93 ms läge das Verhältnis bei 1,88. Am Ergebnis ändert das nichts.
- **In 1080p liegt Stufe A ohne jeden Ausreißer über 2.** Am Boden und am Schiff kostet ein Bild deutlich mehr als in der Übersicht. Ein Verhältnis zum Mittelwert schlägt bei so kurzen Bildzeiten auch ohne Ruckeln an.

## 4. Was das bedeutet

💬 Alles in diesem Abschnitt ist Einschätzung und Vorschlag der KI, keine Entscheidung.

- **Zeichnen ist nach dieser Szene kein Grund gegen Godot.** Bis zum Ziel von 6 ms bleibt bei Stufe A viel Luft. Nach der Faustregel aus R05 würde auch eine RTX 2060 reichen. Gemessen ist das nicht, ein echter Mindestrechner fehlt weiter.
- **Fürs Fundament:** Containerlager von Anfang an in Blöcke teilen, jeder mit eigener Detailstufe. Jedes große Modell braucht drei Stufen.
- **Für die Demo:** Lange Einzelbilder von Beginn an mitschreiben, nicht nur den Durchschnitt.
- **Offene Entscheidung für Leon:** Zählt Test 1 mit der Wiederholung als bestanden? Vorschlag: ja, und der Vergleich in Unity entfällt. Die einzelnen langen Bilder bleiben als offener Punkt und werden in der Demo beobachtet.

## 5. Selbst starten

Nötig sind Godot 4.8 in der .NET-Fassung mit Exportvorlagen und das .NET SDK 10. Im Ordner `test1-bild`:

```powershell
.\bauen.ps1 -Godot <Pfad zur Godot-Konsolenfassung>
.\build\PortsimTest1.exe     # frei fliegen
.\messen.ps1                 # alles messen, rund 14 Minuten
```

| Taste | Wirkung |
|---|---|
| Klick ins Bild, dann Maus | umsehen |
| W A S D, E / Q | fliegen, hoch / runter |
| Shift, Mausrad | schneller, Grundtempo ändern |
| 1 / 2 | Stufe A / Stufe B |
| F1, F2, F3 | Anzeige, Kamerafahrt, Bildsynchronisation |
| Esc, nochmals Esc | Maus freigeben, beenden |
