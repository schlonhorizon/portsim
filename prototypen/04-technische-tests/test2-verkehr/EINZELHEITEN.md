# Test 2: Einzelheiten

Stand 2026-12-29, gemessen auf AMD Ryzen 5 7600X, jeweils drei Läufe, der mittlere zählt. Überblick: [ERGEBNIS.md](../ERGEBNIS.md). Rohwerte: [verkehr.json](messwerte/verkehr.json).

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
