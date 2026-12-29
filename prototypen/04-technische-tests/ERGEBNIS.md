# Ergebnis der technischen Tests

**Stand 2026-12-29 · gemessen von Claude Code.** Auftrag: [TESTS.md](../../docs/TESTS.md). Der Code ist Wegwerfcode.

## 1. Bestanden oder nicht

| Test | Ergebnis |
|---|---|
| 1 Bild | **bestanden,** entschieden von Leon am 2026-12-29. Die erste Messung verfehlte einen von 5 Grenzwerten knapp, die Wiederholung hielt ihn ein |
| 2 Verkehr | **bestanden,** mit großem Abstand: 0,22 % eines Kerns statt höchstens 20 % |
| 3 Gleiches Ergebnis | **bestanden:** alle Prüfsummen in jeder der 43.200 Spielminuten gleich, auch unter Windows und Linux auf GitHub |

## 2. Messwerte

AMD Ryzen 5 7600X, NVIDIA GeForce RTX 4070, 32 GB Arbeitsspeicher, Windows 11. Jeweils drei Läufe, der mittlere zählt.

**Test 1** (Godot 4.8 stable .NET, fertige Fassung, 2560 × 1440). 1080p, alle Läufe und Einschränkungen: [Einzelheiten](test1-bild/EINZELHEITEN.md).

| | erlaubt | Stufe A | Stufe B, erste Messung | Stufe B, Wiederholung |
|---|---|---|---|---|
| mittlere Bildzeit | A 12 ms, B 16 ms | 1,03 ms | 1,32 ms | 1,26 ms |
| langsamstes Prozent | 2-mal Mittelwert | 1,98-mal | **2,03-mal** | 1,74-mal |
| Grafikspeicher | A 4,5 GB | 0,67 GB | 0,68 GB | 0,68 GB |
| Arbeitsspeicher | | 0,64 GB | 0,68 GB | 0,68 GB |
| Zeichenaufträge, Mittel | | 204 | 674 | 668 |

**Test 2** (C# mit .NET 10, ohne Godot, ein fester Prozessorkern). Eine Spielstunde Vorlauf, dann 3 bis 24 Spielstunden Messung. **A** rechnet jedes Fahrzeug alle 0,5 Sekunden, **B** nur bei Ereignissen.

| Fahrzeuge | Last bei Faktor 30: A | B | höchster Faktor: A | B | Fahrten je Stunde: A | B |
|---|---|---|---|---|---|---|
| 500 | 0,06 % | 0,01 % | 51.000 | 218.000 | 6.424 | 6.382 |
| **2.000** (erlaubt 20 %) | **0,22 %** | **0,05 %** | 13.900 | 57.000 | 19.359 | 18.812 |
| 5.000 | 0,66 % | 0,19 % | 4.600 | 15.700 | 51.495 | 51.432 |
| 20.000 (kein Muss) | 4,5 % | 1,4 % | 670 | 2.200 | 244.176 | 243.511 |

- **Alle Fahrzeuge bleiben da:** 2.000 am Anfang und am Ende von 30 Spieltagen, in A und B.
- **Regeln:** Ein getrennter Prüfer sah bei allen Größen jede halbe Sekunde jedes Fahrzeug an, 30 bis 60 Spielminuten lang. Kein Sprung, kein zu kleiner Abstand, keine blockierte Kreuzung. Schaltet man Vorfahrt oder Platzregel ab, schlägt er an.
- **Schlechtes Netz, 30 Spieltage mit 40, 60 und 90 Fahrzeugen:** Ringe entstehen und werden mit Ort und Zahl der Fahrzeuge gemeldet. Ohne Auflösen steht am Ende alles, und jeder Dauerhalt geht auf einen gemeldeten Ring zurück.

**Einschränkungen zu Test 2**

- **Es ist nur Verkehr:** keine Krane, keine Aufträge, keine Ladungsplanung, keine Wegsuche nach Staulage.
- **Das Netz wurde beim Bauen angepasst, bis der Verkehr dauerhaft floss.** Größere Flotten haben größere Netze (286 bis 5.435 km Spur). Bei 2.000 Fahrzeugen stehen im Schnitt rund 60 %, auch zum Laden und an Toren.
- Vereinfacht sind: 29 km/h auf jeder Kreuzung, zwei Fahrzeuglängen, Halt und Anfahren in B als feste Zeit.
- Der Rechner war nicht frei, andere Programme belegten kurz vor der Messung zusammen rund zwei Kerne.

**Test 3** (dasselbe Programm, 2.000 Fahrzeuge, 30 Spieltage, nach jeder Spielminute eine Prüfsumme)

| | Läufe je Rechenart | Fingerabdruck A | Fingerabdruck B |
|---|---|---|---|
| Rechner oben, Windows 11 | 6, alle gleich | `5acb5728a397` | `d9387c8de2aa` |
| GitHub, Windows | 6, alle gleich | `5acb5728a397` | `d9387c8de2aa` |
| GitHub, Ubuntu 26.04 | 6, alle gleich | `5acb5728a397` | `d9387c8de2aa` |

- **Die 6 Läufe:** Faktor 1, 5, 15 und 30, einmal ruckelnd mit wechselndem Faktor, einmal zweimal gespeichert, geladen und weitergerechnet. [Lauf auf GitHub](https://github.com/schlonhorizon/portsim/actions/runs/52423506407).
- **Kommazahlen brechen den Bau ab.** Die Prüfung liest das übersetzte Programm und meldet auch fremden Zufall und Uhrzeit. Eine zur Probe eingebaute Kommazahl wurde gefunden.
- **Gegenprobe:** Ein Fahrzeug um 1 mm verschoben, ein Zufallswert zu viel, ein vergessenes Feld im Spielstand: Alles fällt auf.
- **Nicht geprüft:** Prozessoren mit ARM, Eingriffe des Spielers während des Laufs und Spielstände aus einer älteren Programmfassung.

## 3. Was überrascht hat

- **Bild: Zehnmal so viele Container kosten kaum mehr,** 28 % Bildzeit. Vereinzelt dauerte ein Bild 41 bis 115 ms, die Ursache ist offen.
- **Verkehr: Die einfache Rechenart A reicht längst.** Selbst 20.000 Fahrzeuge brauchen unter 5 % eines Kerns.
- **Bs Vorsprung schrumpft, sobald man zeichnet.** Die Position muss dort für jedes Bild ausgerechnet werden. Bei 60 Bildern pro Sekunde und 2.000 Fahrzeugen kostet das rund 0,14 % eines Kerns, mehr als die Simulation selbst (0,05 %).
- **Ein einziger Ring legt einen kleinen Hafen für immer lahm.** Umleiten allein reichte nicht. Erst als notfalls ein Fahrzeug wenden durfte, lief das schlechte Netz 30 Tage durch.
- **Auch im guten Hafen entstehen Ringe,** bei 2.000 Fahrzeugen 21 bis 26 am Tag. Alle ließen sich auflösen.
- **Ohne festen Arbeitsbereich klumpt der Verkehr.** Nach etwa einem halben Tag brach er in einer früheren Fassung ein, weil volle Terminals immer voller wurden.
- **Gleiches Ergebnis: Es stimmte auf Anhieb.** Die Regeln galten schon beim Schreiben von Test 2, nachträglich war nichts zu ändern.

## 4. Was das bedeutet

**Entschieden von Leon (2026-12-29):** Test 1 gilt als bestanden, der Vergleich in Unity entfällt.

💬 Alles Weitere in diesem Abschnitt ist Einschätzung und Vorschlag der KI, keine Entscheidung.

- **Alle drei Tests sprechen für Godot mit C#.** C++ ist für den Verkehr nicht nötig. Auf dem Mindestrechner ist nichts gemessen. Ist er halb so schnell, bleiben 20.000 Fahrzeuge bei etwa 9 % eines Kerns.
- **Für die Demo mit A anfangen.** A ist einfacher, bremst und beschleunigt sichtbar echt und lässt sich leichter prüfen. B bleibt die Reserve für den Superhafen.
- **Fürs Fundament drei Regeln:** Niemand fährt in eine Kreuzung ohne Platz dahinter. Ringe werden erkannt, gemeldet und durch Umleiten oder Wenden gelöst. Jedes Fahrzeug hat einen Arbeitsbereich.
- **Gleiches Ergebnis von Anfang an sichern:** ganze Zahlen, eigener Zufall je Fahrzeug, eine einzige Zustandsliste für Prüfsumme und Spielstand. Die Kommazahlen-Prüfung ins Fundament übernehmen.
- **Weiter gilt aus Test 1:** Containerlager in Blöcke mit eigener Detailstufe teilen, je großem Modell drei Stufen, lange Einzelbilder von Beginn an mitschreiben.

## 5. Selbst starten

**Test 1,** im Ordner `test1-bild`. Nötig sind Godot 4.8 .NET mit Exportvorlagen und das .NET SDK 10.

```powershell
.\bauen.ps1 -Godot <Pfad zur Godot-Konsolenfassung>
.\build\PortsimTest1.exe     # frei fliegen
.\messen.ps1                 # alles messen, rund 14 Minuten
```

Klick ins Bild und Maus: umsehen. W A S D, E / Q: fliegen. Shift, Mausrad: Tempo. 1 / 2: Stufe A / B. F1 Anzeige, F2 Kamerafahrt, F3 Bildsynchronisation. Zweimal Esc: beenden.

**Test 2,** im Ordner `test2-verkehr`. Nötig ist nur das .NET SDK 10.

```powershell
dotnet run -c Release -- messen       # Rechenzeit, rund 3 Minuten
dotnet run -c Release -- pruefen      # Regeln bei allen Größen
dotnet run -c Release -- gegenprobe   # merkt der Prüfer Fehler?
dotnet run -c Release -- ringe        # schlechtes Netz, 30 Tage
dotnet run -c Release -- dauer        # normaler Hafen, 30 Tage
```

**Test 3,** im Ordner `test3-gleich`. Nötig ist nur das .NET SDK 10. Auf GitHub: Actions, „Test 3: Gleiches Ergebnis“, „Run workflow“, rund 16 Minuten.

```powershell
dotnet run -c Release -- laeufe --tage=1   # kurz, für 30 Tage --tage=30
dotnet run -c Release -- gegenprobe        # merkt der Test Fehler?
dotnet build -c Release -p:Kommaprobe=ja   # muss scheitern
```
