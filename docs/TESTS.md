# Drei technische Tests vor der Demo

**Auftrag · 2026-12-28 · von Leon freigegeben.** Ausführung in Claude Code auf einem Windows-Rechner mit Grafikkarte. Grundlage: [R05](research/R05-technik.md), Abschnitt 11, und [FUNDAMENT.md](FUNDAMENT.md).

**Was herauskommen soll:** eine Antwort auf drei Fragen, kein Spiel. Der Code ist Wegwerfcode.

| Test | Frage | Bei Nein |
|---|---|---|
| 1 Bild | Kann Godot einen großen Hafen flüssig zeichnen? | dieselbe Szene in Unity messen |
| 2 Verkehr | Schafft ein Prozessorkern den Verkehr bei Faktor 30? | gröber rechnen, dann C++ |
| 3 Gleiches Ergebnis | Kommt auf jedem Rechner und jeder Tempostufe dasselbe heraus? | Ursache suchen, vorher nichts weiter bauen |

## Regeln

1. Zuerst `AGENTS.md`, `docs/KONZEPT.md` (Abschnitte 8, 9 und 11), `docs/FUNDAMENT.md` und R05 (Abschnitte 2, 4, 7, 8 und 11) lesen.
2. Alles kommt nach `prototypen/04-technische-tests/`. Nichts davon wird Grundlage des Spiels, auch wenn es gut aussieht.
3. **Godot 4.8 in der .NET-Fassung und das passende .NET SDK.** Zuerst prüfen, was vorhanden ist. Vor jeder Installation Leon fragen.
4. Nur selbst gebaute einfache Modelle, keine echten Namen oder Logos. Das Repo ist öffentlich: keine Rechner- oder Benutzernamen, keine lokalen Pfade. Prozessor und Grafikkarte dürfen im Ergebnis stehen, sonst ist die Messung wertlos.
5. **Ehrlich messen.** Grenzwerte nicht nachträglich anpassen. Ein klares „durchgefallen“ ist ein gutes Ergebnis.
6. Messen mit einer fertigen Fassung ohne Editor, Bildsynchronisation aus, nach dem Aufwärmen, dreimal. Es zählt der mittlere Lauf.
7. Nach jedem Test Ergebnis in `ERGEBNIS.md` eintragen, committen und pushen (`tests: … (claude-code)`). **Nach Test 1 anhalten,** damit Leon selbst durch die Szene fliegen kann.
8. `.godot/`, `bin/` und `obj/` nicht einchecken.

## Test 1: Bild

**Szene:** gerader Hafen auf 4 × 4 km mit Wasser, Kai, Lagerblöcken, Straßen und freier Kamera.

| | Stufe A | Stufe B |
|---|---|---|
| Container im Lager | 20.000 | 200.000 |
| Containerbrücken | 20 | 100 |
| fahrende Lkw | 500 | 2.000 |
| Schiffe mit 400 m und voller Decksladung | 2 | 5 |

- Sonne mit Schatten, 2560 × 1440 und 1920 × 1080.
- Container blockweise bündeln, jeder Block mit eigener Detailstufe. Von Weitem darf ein Block ein einziger Körper mit Muster sein.
- Schiff mit rund 100.000 Dreiecken in der Nähe, dazu zwei einfachere Stufen und höchstens sechs Materialien.
- Die Lkw folgen festen Linien. Echter Verkehr kommt erst in Test 2.
- **Kamerafahrt von 60 Sekunden, immer gleich:** Übersicht über alles, Sinkflug, am Boden zwischen den Stapeln, am Schiff entlang, zurück.
- Zusätzlich frei fliegen mit Maus und Tastatur. Einblendbar: Bildzeit, Zeichenaufträge, Dreiecke, Grafikspeicher.

**Gemessen wird:** mittlere Bildzeit, das langsamste Prozent der Bilder, Grafikspeicher, Arbeitsspeicher, Zeichenaufträge.

**Bestanden, umgerechnet auf den Mindestrechner:**

| | Grenze auf einer RTX 4070 in 1440p | Bedeutung |
|---|---|---|
| Stufe A | im Mittel höchstens 12 ms, Ziel 6 ms | etwa 30, im Ziel 60 Bilder pro Sekunde auf einer RTX 2060 |
| Stufe B | im Mittel höchstens 16 ms | 60 Bilder pro Sekunde auf einem starken Rechner |
| langsamstes Prozent | höchstens doppelt so lang wie der Mittelwert | kein Ruckeln |
| Grafikspeicher, Stufe A | unter 4,5 GB | passt auf eine Karte mit 6 GB |

Die 6 ms stammen aus der Faustregel in R05, die 12 ms sind das Doppelte davon. Andere Grafikkarten bitte nennen und nicht schönrechnen.

## Test 2: Verkehr

**Programm:** reines C# ohne Godot, läuft in der Konsole.

- Straßennetz eines Hafens mit vier Terminals, Toren, Ampeln, Kreuzungen und einer Brücke als Engstelle.
- 500, 2.000, 5.000 und 20.000 Fahrzeuge gleichzeitig. Jedes hat Start und Ziel und fährt danach weiter.
- Fahrzeuge halten Abstand, stehen an Ampeln und stauen sich bis in die vorige Kreuzung zurück. **Keines verschwindet oder springt.** Niemand fährt in eine Kreuzung, die er nicht verlassen kann.
- **Zwei Rechenarten im Vergleich:** A rechnet jedes Fahrzeug in jedem Takt. B rechnet nur, wenn etwas passiert (Abschnitt zu Ende, Vordermann, Ampel).
- Dazu ein absichtlich schlechtes Netz über 30 Spieltage: Entstehen Ringe aus wartenden Fahrzeugen, werden sie erkannt und gemeldet?

**Gemessen wird:** Rechenzeit je Spielsekunde auf einem Kern, daraus der höchste mögliche Faktor.

**Bestanden:**

| | Grenze bei Faktor 30 |
|---|---|
| 2.000 Fahrzeuge | höchstens 20 % eines Kerns auf einem aktuellen Prozessor (Annahme: Der Mindestrechner ist gut halb so schnell) |
| Alle Fahrzeuge | Anzahl am Ende gleich der Anzahl am Anfang |
| 20.000 Fahrzeuge | kein Muss. Es zeigt, ob das Ziel „Superhafen ohne Bremse“ erreichbar ist |

## Test 3: Gleiches Ergebnis

Dasselbe Programm wie in Test 2, mit 2.000 Fahrzeugen über 30 Spieltage.

- Nur ganze Zahlen in der Simulation: Millimeter, Millisekunden, Cent. Zufall nur aus einem eigenen Generator mit festem Startwert. Keine Reihenfolge, die vom Zufall des Speichers abhängt.
- Nach jeder Spielminute eine Prüfsumme über den gesamten Zustand.
- Läufe: Faktor 1, 5, 15 und 30 (nur die Bündelung der Takte ändert sich), dazu einmal speichern, laden und weiterrechnen.
- **Anderer Rechner:** ein Arbeitsablauf in GitHub Actions, der denselben Lauf unter Windows und Linux rechnet und die Prüfsummen vergleicht. Startet nur von Hand.
- Eine automatische Prüfung schlägt an, sobald jemand Kommazahlen in die Simulation einbaut.

**Bestanden:** alle Prüfsummen in jeder Spielminute gleich.

## Ergebnisdatei

`prototypen/04-technische-tests/ERGEBNIS.md`, höchstens zwei Seiten:

1. Tabelle mit bestanden oder nicht bestanden je Test
2. Messwerte mit Prozessor, Grafikkarte, Auflösung und Fassung von Godot
3. Was überrascht hat
4. Was das für das Fundament und die Demo bedeutet
5. Wie man die Tests selbst startet
