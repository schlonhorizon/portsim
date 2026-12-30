# Modelle im Look der Probe: Ergebnis

Auftrag I aus [docs/NACHT.md](../../docs/NACHT.md), fertig am 2026-12-30. Alle sieben Punkte sind gebaut.

**Starten:** Doppelklick auf `G:\Coding Workspace\Portsim\labor-modelle\Modelle.exe`. Tab nächster Blick (erst 8 Szenen, dann 13 Modelle), 1 Tag, 2 Abend, 3 Nacht, T Zeit läuft, C andere Farbe, L Schriftzüge an und aus, B Ausleger klappen, F1 Hilfe, F3 Messwerte, Esc Ende. Neu bauen: `bauen.ps1`.

## Auftrag L: Zwischenstand vom 2026-12-30, nicht fertig

Noch in Arbeit. Der fertige Build in `labor-modelle` ist noch der von Auftrag I.

- **Fertig:** Kamera schiebt nie langsamer als 40 m/s, der Regler dafür steht bei der Hilfe (F1) und geht bis 200 m/s (gemessen aus 3 m Nähe: 40,7 und 100,5 m/s). Der Feeder trägt keinen Schriftzug mehr, auch nicht in der GLB-Datei.
- **Offen:** Spiegelungen, Licht bei Nacht, Krane, Portalhubwagen, Abgleich mit Auftrag F, Farben, Abnahme, neue Bildtafeln (`bilder/feeder.jpg` zeigt noch den alten Namen), neuer Build.
- **Schon gefunden:** `freie_sicht` in `wasser.gdshader` prüft die Höhe am Austritt (`raus`) statt am Eintritt (`rein`) und kennt nur einen Kasten je Schiff. Alle Schiffslampen und die Masten im Umland haben keinen Schatten, darum scheinen sie durch Container. Taste C bricht in `Haupt.Umfaerben` bei den acht Szenenblicken sofort ab.
- **Selbst entschieden:** Heben und Senken der Kamera hängt weiter am Abstand, sonst springt der Blick aus der Nähe.

## Mängel

- **Menschen sind aus der Nähe noch Figuren:** dunkle Gesichter, kurzer Hals, feste Haltungen ohne Bewegung.
- **Nachtlicht:** Lampen auf den Schiffen leuchten durch Container hindurch. Das Deck der A-Klasse wirkt dort weiß, ihr Rumpf fast schwarz. Vor dem Kipper hat der Lichtfleck eine sichtbare Kante, der Schatten des Containerstapels ist hart.
- **Containernummern** zerfallen bei sehr flachem Blick. Auf dem Deck des Mobilkrans bleiben feine Schattenstreifen.
- **Spiegelungen** springen kaum noch, aber nicht nie: 2,0 % der Werte in der Ferne um mehr als ein Viertel, im Wasser der Probe 11,1 % ([Messung](pruefung/flackern.txt), Wellen dabei angehalten).
- **Klein:** harter Rand am Erdhaufen, gezackte Ladungskante im Kipper, flache Hecköffnungen der A-Klasse.
- **Zugmaschine:** Der Radstand ist mit 2,95 m geschätzt, das Datenblatt aus Auftrag F nennt 3,48 m. Das kam erst nach dem Bau und ist nicht eingearbeitet. Radlader und Kipper sind ebenfalls noch nicht mit F abgeglichen.
- Nichts fährt. Drehpunkte sind da und geprüft, bewegt wird in der Szene nur der Ausleger.
- Nur auf Leons Rechner gemessen (RTX 4070).

## Was geht

22 Modelle mit je drei Stufen als GLB, dazu 18 Container-Gestaltungen. Alle 22 bestehen das Prüfskript in Blender: Maße, Drehpunkte, Pflichtpunkte, Dreiecke, unter 5 MB. Farben sind je Modell einstellbar, Schriftzüge liegen auf einer eigenen Ebene. Der Boden hat einen Regler für das Alter.

**Bilder**, je Tag und Nacht, nah und aus Spielhöhe: Brücke mit [40 m](bilder/bruecke-40.jpg), [55 m](bilder/bruecke-55.jpg) und [70 m](bilder/bruecke-70.jpg) Auslage, [Container](bilder/container.jpg), [Menschen](bilder/mensch.jpg), [Reach Stacker](bilder/reachstacker.jpg), [Zugmaschine](bilder/zugmaschine.jpg), [Sattelzug](bilder/sattelzug.jpg), [Mobilkran](bilder/mobilkran.jpg), [Radlader](bilder/radlader.jpg), [Kipper](bilder/kipper.jpg), [Feeder](bilder/feeder.jpg), [A-Klasse](bilder/aklasse.jpg).

**Abnahme durch einen zweiten Agenten**, dreimal nachgebessert: erst 5 von 13 „bleibt“, dann 10, dann 11, am Ende alle 13. Verlauf in [ABNAHME.md](ABNAHME.md).

| 2560 × 1440, 3.948 Container, beide Schiffe | Tag | Abend | Nacht |
|---|---|---|---|
| langsamster Blick, Bilder/s ([alle Werte](messung/bildrate.csv)) | 152 | 73 | 84 |

## Selbst entschieden

- **Namen:** Terminal OSTKAI, Spedition NORDSPUR, der Feeder hat vorerst keinen. Ob es sie als Marke gibt, ist **nicht geprüft**. Kürzel in Containernummern enden auf X.
- **A-Klasse:** in der Szene grün, ohne Namen und Schriftzug, wie im Auftrag. In der Datei ist sie graublau.
- **Budget Mensch:** 10.000 / 2.200 / 300 Dreiecke, weil MODELLE.md dafür keines nennt. Jede Haltung ist ein eigenes Modell.
- **Maße:** alle Brücken mit 30 m Spur. Achsen und Reifen des Mobilkrans sind geschätzt.
- **Schatten:** Kräne und Schiffe werfen ihn mit der fernen Stufe, Seile gar nicht. Sonst entstehen Punktlinien am Boden.

💬 **Vorschlag:** Diese Modelle als Grundlage nehmen. Menschen als Nächstes mit Skelett in Blender bauen, denn dort fehlt am meisten.
