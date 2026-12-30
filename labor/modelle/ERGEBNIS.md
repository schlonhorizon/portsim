# Modelle, zweite Runde: Ergebnis

Auftrag L aus [docs/NACHT.md](../../docs/NACHT.md), fertig am 2026-12-31. Alle acht Punkte sind gebaut. Grundlage war Auftrag I.

**Starten:** Doppelklick auf `G:\Coding Workspace\Portsim\labor-modelle\Modelle.exe`. Tab nächster Blick, 1 Tag, 2 Abend, 3 Nacht, **C Farbe** (in der Szene fürs ganze Terminal, im Einzelblick nur für dieses Gerät), **H Portalhubwagen heben**, B Ausleger klappen, L Schriftzüge, F1 Hilfe mit Reglern für Boden, Krane und Kameratempo, F3 Messwerte, Esc Ende. Neu bauen: `bauen.ps1`.

## Mängel

- **A-Klasse:** 12 von 13 Modellen bleiben laut zweitem Agenten, sie nicht. Das schwebende Geländer ist danach behoben, das hat er nicht mehr gesehen. Nachts bleibt der Rumpf dunkel.
- **Krane neben Fotos:** Katze, Kabine und Greifrahmen sind einfacher als echte, der Unterwagen des Mobilkrans ist zu flach, Treppentürme sind dünn. Rost und Schrammen sind schwächer als auf den Fotos.
- **Nachtlicht:** Unter den Kranen liegt noch leichter Dunst. Scheinwerferflecken am Boden haben einen sichtbaren Rand. Unter gelbem Licht kippen Farben, Blau wird grau.
- **Tag:** Die Bordwand zur Kaiseite ist im Schatten sehr dunkel.
- **Wiederholung:** Der braune Flicken sitzt auf vielen Containern an derselben Stelle.
- **Spiegelungen:** Zum Wasser stimmen Sicht und Lampe in rund 98 % der Stichproben, der Rest liegt meist am Rand von Schatten. Das Flackern ist nah so schwach wie in Auftrag I, fern halb so stark ([Messung](pruefung/flackern.txt)).
- **Geschätzt:** Reifen und Kabine des Portalhubwagens, Achsen des Mobilkrans, Abstand der Schweißnähte.
- Nichts fährt. Menschen sind unverändert, sie gehörten nicht zum Auftrag. Nur auf Leons Rechner gemessen (RTX 4070).

## Was geht

1. **Spiegelungen:** Eine Lampe spiegelt sich nur, wo man sie vom Wasser aus wirklich sieht. Legt ein Schiff ab, wird neu gerechnet ([Prüfung](pruefung/strahlen.txt)).
2. **Nacht:** Jede größere Lampe wirft Schatten, nichts scheint mehr durch Container.
3. **Krane:** Schilder, Leitungen, Bühnen, Knotenbleche, Rost und Ausbleichen nach Fotos ([Vergleich](KRANE.md)).
4. **Portalhubwagen** [3- und 4-hoch](bilder/portalhubwagen.jpg), neu.
5. **Maße aus Auftrag F** in Zugmaschine, Anhänger, Radlader, Kipper und Portalhubwagen eingearbeitet und per Skript verglichen.
6. **Farben:** sechs Paare aus Haupt- und Zweitfarbe. Der Sattelzug behält seine.
7. **Kamera:** nie langsamer als 40 m/s, Regler bis 200 m/s. 8. **Feeder** ohne Schriftzug.

24 Modelle in je drei Stufen als GLB, alle bestehen die Prüfung in Godot und in Blender. Bilder: [bilder/](bilder/), Verlauf der Abnahme: [ABNAHME.md](ABNAHME.md).

| 2560 × 1440, 3.987 Container, beide Schiffe | Tag | Abend | Nacht |
|---|---|---|---|
| langsamster Blick, Bilder/s ([alle Werte](messung/bildrate.csv)) | 155 | 83 | 95 |

## Selbst entschieden

- **Portalhubwagen:** Der Fahrer sitzt quer zur Fahrt. Die Seiten sind offen wie auf den Fotos.
- **Farben:** die sechs Paare. Die Führungen am Anhänger bleiben gelb, Container und Schiffe ändern sich nicht.
- **Dreiecke:** Krane bis 80.000 in der nahen Stufe. Die größte Brücke liegt mit 79.782 knapp darunter.
- **Krane** starten in der Szene halb gealtert, der Regler steht in der Hilfe.
- **Licht:** Schatten haben überall gleich weiche Ränder, sonst fransen sie aus. Lichtmasten werfen im eigenen Licht keinen Schatten. Schwaches Streulicht vom Wasser hellt nachts die Bordwände auf, dazu gehört keine Lampe.
- **Namen:** OSTKAI und NORDSPUR wie in Auftrag I. Ob es sie als Marke gibt, ist **nicht geprüft**.

💬 **Vorschlag:** Als Nächstes Katze, Kabine und Greifrahmen der Brücken genauer bauen. Dort ist der Abstand zu den Fotos am größten.
