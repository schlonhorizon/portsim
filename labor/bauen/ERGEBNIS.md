# Baulabor, Auftrag O: Zwischenstand vom 2026-12-31

Der Auftrag ist **nicht fertig**. Die Arbeit brach ab, weil das Nutzungslimit des Agenten erreicht war. Teil 1 bis 7 sind gebaut und gesichert, die Abnahme fehlt.

## Mängel und Offenes, zuerst

- **Abnahme fehlt ganz:** keine zwölf Abläufe als Bildfolge, keine `ablaeufe.html`, kein Urteil fremder Agenten. Auch `vier-strassen` hat noch kein Fremder beurteilt.
- **Die startbare Windows-Fassung im Ordner `labor-bauen` ist alt** (Stand Teil 1 und 2). Neu bauen: `powershell -ExecutionPolicy Bypass -File labor/bauen/bauen.ps1 -Ziel <Ordner>`.
- **Die Mac-Fassung ist alt** (Stand Beginn von Teil 1 und 2, einmal über GitHub Actions gebaut und gestartet). Auf einem echten Mac ist sie nicht geprüft. „Fehler merken“ ist auf dem Mac ungeprüft.
- **Der Ordner `bilder/`, `README.md` und `bilder/LIES-MICH.md` zeigen noch den Stand von Auftrag K.**
- `vier-strassen`: Die Keile sind kleiner und haben eine Mittellinie, eine Sperrfläche gibt es nicht. Zwischen der senkrechten Straße und der Schrägen bleibt Belag ohne Linie. Die Schräge wird in der Szene ohne Winkelhilfe gezogen, mit 45-Grad-Einrasten lehnt die Regel gegen Überlagern sie ab.
- „Fehler merken“: Solange die Frage nach dem Satz offen ist, baut ein Klick daneben weiter. Geprüft ist das Speichern und Laden per Skript, nicht die Frage mit echter Tastatur.
- Der weiche Übergang vor einer Einfahrt ist nur gezeichnet und nicht gegen Bebauung geschützt.
- Nicht gebaut: Teil 8 ganz (Reach-Stacker- und Portalhubwagen-Lager, Belag aus der Look-Probe, Einsinken), Typ ändern durch Darüberziehen, Reihen um 90 Grad drehen, geteilte Gasse.

## Was geht

1. Straßen ziehen: Gerade, Bogen, freie Kurve, Rechtsklick nimmt einen Klick zurück, parallel, Punkte verschieben, Pipette.
2. Einrasten auf 90, 45 und 15 Grad mit Winkelbogen, Länge, Halbmesser, Hilfslinien und Rasterpunkten. Umschalt setzt aus.
3. Ruhe: Symbole statt Sätze, der Satz beim Draufzeigen, oben „N Hinweise“ zum Durchspringen.
4. Lager und Straße als Einheit: Die Straße läuft durch die Gasse, eigener Boden nur unter den Stellplätzen, auch am Parkplatz. Das Lager rastet parallel ein und zeigt Reihen und Plätze als Zahl.
5. Krane: Kreis ist die ganze Reichweite, grün frei, gelb mit Kran darin, ohne Schild.
6. Kreuzungen: kleinere Ausrundung in spitzen Ecken, Einfahrten ohne Knick.
7. „Fehler merken“ (F9 oder Knopf oben): legt im Ordner `fehler` neben dem Programm Bild, Bauzustand, die letzten 200 Befehle und den Satz ab. Doppelklick auf `laden.cmd` im Ordner lädt genau diesen Stand, oder `Baulabor.exe -- --fehler=<Ordner>`.

Prüfungen (`Pruefung.dll alles`) nach Teil 7: nebenbei, flaechen, formen, szenen, gasse, leuchten (12000 Züge), alle mit 0 Abweichungen.

## Selbst entschieden

Winkelfenster 8, 6 und 4 Grad. Rasterschritt 10 m. Einfahrten fangen auf ganzer Breite. Rechtsklick nimmt nur gesetzte Klicks zurück, Gebautes nimmt Strg+Z zurück. Symbole gruppieren unter 36 Bildpunkten Abstand. Die Meldung oben zeigt nur die erste Zeile, 2,5 s. Im Krankreis zählt der Abstand der Mitten. Lager ohne Rahmen, Pfosten und Pfeile. Straße durch die Gasse nur bei geraden Straßen und Containerlagern, 1,5 m Toleranz. Lagerlänge rastet auf ganze Plätze. Ausrundung schrumpft unter 80 Grad. Fehlerordner auf dem Mac: `Dokumente/Baulabor-Fehler`.

## Mac-Fassung laden

GitHub, Repo, „Actions“, „Baulabor für macOS bauen“, neuester grüner Lauf, unter „Artifacts“ `Baulabor-mac.zip` laden und entpacken. `Baulabor.app` nach „Programme“ ziehen, doppelklicken, die Meldung schließen, dann in den Systemeinstellungen unter „Datenschutz & Sicherheit“ auf „Dennoch öffnen“.
