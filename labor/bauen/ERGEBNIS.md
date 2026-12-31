# Baulabor, Auftrag O: Ergebnis vom 2026-12-31

Teil 1 bis 7 sind gebaut, geprüft und abgenommen. Teil 8 ist nicht gebaut.

## Mängel und Offenes, zuerst

- **Mac-Fassung auf keinem echten Mac geprüft.** Sie ist über GitHub Actions gebaut und dort einmal gestartet. Sie ist nicht signiert, macOS fragt beim ersten Öffnen nach. „Fehler merken“ ist auf dem Mac ungeprüft.
- **`vier-strassen` besteht nur mit Vorbehalt.** Beide fremden Agenten lassen den Stand durchgehen (Störung 1 von 3, vorher 2). In den zwei spitzen Zusammenläufen enden die Mittellinien frei, eine Sperrfläche gibt es nicht. Die Szene zieht die Schräge ohne Winkelhilfe: Mit Einrasten auf 45 Grad lehnt die Regel gegen Überlagern sie ab.
- **Ablauf 3 (freie Kurve) fiel zuerst bei beiden Agenten durch:** Die Gradzahl stand ohne Bezug da. Jetzt zeigt die Kurve beide Richtungen und einen Winkelbogen mit „Drehung“. Zwei neue Agenten ließen ihn bestehen, mit Vorbehalten.
- **Die Bildfolgen im Repo sind neuer als die beurteilten:** Befunde sind danach behoben und neu aufgenommen. Was sich je Ablauf änderte, steht auf der Seite. Die letzte Fassung von Ablauf 3 hat kein Fremder gesehen.
- **Kritik der Agenten, nicht behoben:** „Kaimauer 1“ wird genannt, aber nicht hervorgehoben. Zwei gleiche 90-Grad-Schilder messen Verschiedenes. Die Vorschau von Kran und Containern sieht aus wie gebaut. Schilder können einander und die Leiste verdecken. Der Parkstreifen zeigt vor dem ersten Klick seine Seite nicht.
- Die Dauer je Ablauf ist gerechnet, nicht gemessen. Der Übergang vor einer Einfahrt ist nur gezeichnet und nicht gegen Bebauung geschützt.
- **Nicht gebaut:** Teil 8 ganz (Lager für Reach-Stacker und Portalhubwagen, Belag aus der Look-Probe, Einsinken), Art ändern durch Darüberziehen, Reihen um 90 Grad drehen, geteilte Gasse.

## Was geht

1. **Straßen ziehen:** Gerade, Bogen, freie Kurve. Rechtsklick nimmt einen Klick zurück. Punkte verschieben, Pipette (P).
2. **Einrasten:** 90, 45 und 15 Grad mit Winkelbogen, Länge, Halbmesser, Hilfslinien, Rasterpunkten. Am Zeiger steht in einem Wort, woran.
3. **Ruhe:** Symbole statt Sätze, der Satz beim Draufzeigen. Nach einem Klick bleibt die Vorschau still, bis die Maus sich rührt.
4. **Lager und Straße:** Die Straße läuft durch die Gasse, das Lager sitzt daran.
5. **Krane:** Ein Kreis, so groß wie die Reichweite. Grün frei, gelb mit Kran darin.
6. **Kreuzungen:** kleinere Ausrundung in spitzen Ecken, Mittellinie bis an die Fahrbahn.
7. **Fehler merken** (F9 oder Knopf): Bild, Bauzustand, die letzten 200 Befehle und ein Satz im Ordner `fehler` neben dem Programm. Doppelklick auf `laden.cmd` darin lädt genau diesen Stand.

## Abnahme

- Prüfungen aus K und O (`Pruefung.dll alles`): 12.000 Eingriffe, 3.000 Netze, 600 Lagergassen, je 0 Abweichungen. „Leuchten gleich Verbinden“: 12.000 Züge, dazu zweimal 20.000 mit anderen Startwerten, 0 Abweichungen. Vergleichsbilder nach Rückgängig: 0 Bildpunkte, außer in der absichtlich falschen Gegenprobe `lager-ost`.
- **Zwölf Abläufe** mit echten Mausbewegungen: `ablaeufe.html` (Doppelklick) spielt sie ab, mit Klicks und Dauer. Zusammen 39 Klicks, 18 Tastendrücke, gerechnet gut 52 Sekunden.
- **Zwei fremde Agenten** ohne Code sagten vor jedem der 34 Linksklicks an, was passiert, in welchem Winkel und woran es anschließt. Was gebaut wird und woran, traf bei beiden jedes Mal zu. 11 von 12 Abläufen bestanden sofort, Ablauf 3 nach der Änderung. Berichte: `ablaeufe/urteil-1.md` bis `urteil-4.md`.
- Die Abläufe zeigten Schwächen, die jetzt behoben sind: Rechtwinklig auf eine Straße rastet so weit ein wie auf freiem Feld, die Gasse fängt 6 m weit, ein Straßenende rastet beim Verschieben ein.

## Eigene Ideen und wie man sie abschaltet

Leiste „Hilfen“ beim Straßenwerkzeug, je ein Schalter: **Winkel**, **Linien** (Verlängerung, Senkrechte), **Kanten** (Kai in 10-m-Schritten, Lager), **Flucht**, **Punkte** (alle 10 m), **Parallel** (Hilfslinie im festen Abstand, mit − und +). Umschalt setzt alle aus, auch beim Verschieben eines Straßenendes. Pipette und „Fehler merken“ wirken nur auf Tastendruck.
Nicht abschaltbar: Symbole statt Schilder, die Ruhe nach dem Klick, die Meldung oben nur 2,5 Sekunden.

## Selbst entschieden

Winkelfenster 8, 6 und 4 Grad. Auf einer Zielstraße rutscht der Punkt höchstens 6 m. Rechtsklick nimmt nur gesetzte Klicks zurück, Gebautes nimmt Strg+Z. Beim Ziehen ohne Anschluss ist die Vorschau blau, das Symbol hängt erst am gebauten Stück. Straße durch die Gasse nur gerade und nur im Containerlager. Im Krankreis zählt der Abstand der Mitten. Der Bauzustand wird als Befehlsfolge gemerkt. Die ganze Liste: `README.md`, „Dritte Runde“.

## Starten

**Windows:** Im Ordner `labor-bauen` neben den Klonen Doppelklick auf `Baulabor.exe`. Neu bauen: `powershell -ExecutionPolicy Bypass -File labor\bauen\bauen.ps1 -Ziel <Ordner>`.

**Mac (Apple-Chip):**
1. Auf GitHub im Repo oben auf „Actions“, links „Baulabor für macOS bauen“, den neuesten Lauf mit grünem Haken öffnen.
2. Unten bei „Artifacts“ `Baulabor-mac.zip` anklicken (dafür bei GitHub angemeldet sein). Die Datei landet in „Downloads“.
3. Doppelklick entpackt den Ordner `Baulabor-mac`. Daraus `Baulabor.app` in „Programme“ ziehen und doppelklicken. macOS meldet, die App sei nicht geprüft: „Fertig“ wählen.
4. Systemeinstellungen, „Datenschutz & Sicherheit“, nach unten zu „Baulabor wurde blockiert“, „Dennoch öffnen“, bestätigen. Ab dann startet sie normal.
