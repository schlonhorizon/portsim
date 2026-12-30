# Ergebnis Auftrag F: Steckbriefe (2026-12-30)

## Maengel und offene Luecken

- **Autotransporter (*Hoegh Aurora*):** Die Quelle Baird Maritime (R16 Q10) liess sich per Skript wegen JavaScript-Schutz nicht direkt oeffnen; die Gegenprobe stuetzt sich auf die direkt geoeffneten Seiten von Hoegh Autoliners und Hafen Hamburg sowie Deltamarin-Auszuege. Hafen Hamburg nennt als Breite 36,7 m statt 37,6 m (vermutlich Zahlendreher; 37,6 m uebernommen und Abweichung dokumentiert). Exakte Gesamthoehe (Air Draft) und Rampenlaenge/-breite in Metern fehlen oeffentlich.
- **Containeranhaenger (Buiscar HD65):** Die geoeffnete Herstellerbroschuere nennt Breite (2,45 m), Traegerabstand (1,70 m), Nutzlast (65–70 t) und Bereifung, aber keine bemaesste Zeichnung fuer Plattformhoehe, Achsposition und Koenigszapfen-Abstand. Die Zugmaschine selbst (Kalmar TT612d) ist vollstaendig millimetergenau bemaesst.
- **Detailmasse fuer 3D-Bau:** Bei mehreren Fahrzeugen fehlen im Herstellerblatt einzelne Detailmasse (z. B. genaue Kabinen-Aussenmasse, Reifendurchmesser in mm, Ausleger-Drehpunktkoordinaten, Gesamthoehe Kiel–Mastspitze bei *Sietas Typ 178* und *Damen ASD Tug 2811* als Zahl). Alle Luecken stehen offen im Feld `fehlt` statt geschaetzter Zahlen.
- **Evergreen-Neubauten (2026–2030) und aeltere Klassen:** Fuer noch nicht abgelieferte Neubauklassen (14k, 5,9k, 3,1k, 2,4k, 24k LNG) und historische Klassen vor 1996 sind Laenge und Breite teils nicht oeffentlich belegt und offen gelassen (`null`).

## Was geht

- **Alle 12 Vorbilder** liegen als gepruefte JSON-Dateien im Schema aus `docs/MODELLE.md`, Abschnitt 5, vor (0 Fehler, 216 Messwerte gesamt: **197 belegt**, **19 abgeleitet**, **0 geschaetzt**).
- **Reach Stacker (`reach-stacker-45t.json`)** wurde als Erstes direkt aus dem Liebherr-LRS-545-Datenblatt erstellt und sofort auf `main` gepusht, damit Auftrag E starten konnte.
- **Gegenprobe abgeschlossen:** Bei jedem der 12 Steckbriefe wurden die 5 wichtigsten Werte erneut direkt in den geoeffneten Hersteller-PDFs bzw. Originalquellen geprueft und im Feld `gegenprobe` protokolliert (8 offizielle Hersteller-PDFs mit Masszeichnungen direkt ausgewertet).
- **Evergreen-Flottenliste** liegt lesbar in [flotte-evergreen.md](flotte-evergreen.md) und als maschinenlesbare Vorlage fuer weitere Reedereien in [flotte-evergreen.json](flotte-evergreen.json) vor (17 aktive Klassen, 6 Neubauklassen, 9 historische Klassen). Die Formmerkmale der Hauptklassen (Zwei-Insel vs. Ein-Insel, Brueckenkante, Schornsteine, Bug-Windabweiser) wurden direkt an Fotos gegengeprueft.

| Datei | Vorbild | Art | Messwerte |
|---|---|---|---|
| `reach-stacker-45t.json` | Liebherr LRS 545-31 Toplift | `fahrzeug` | 25 |
| `zugmaschine-mit-containeranhaenger.json` | Kalmar TT612d + Buiscar HD65 40 ft | `fahrzeug` | 18 |
| `radlader.json` | Liebherr L 586 XPower (6,0 m³) | `fahrzeug` | 21 |
| `kipper-schuettgut.json` | Volvo A30 / A30J (29 t) | `fahrzeug` | 25 |
| `portalhubwagen.json` | Konecranes Noell NSC (3-hoch / 4-hoch) | `geraet` | 18 |
| `leercontainerstapler.json` | Kalmar DCG100-45ES8/7 | `fahrzeug` | 23 |
| `umschlagbagger.json` | Sennebogen 875 G Hybrid Mobile MS210 | `geraet` | 18 |
| `containerbruecke-feeder.json` | Liebherr STS Feeder–Panamax (35 m) | `geraet` | 16 |
| `containerbruecke-megamax.json` | Liebherr STS Megamax / Ref. JWP & CTA (70 m) | `geraet` | 17 |
| `hafenschlepper.json` | Damen ASD Tug 2811 (60 t Pfahlzug) | `schiff` | 8 |
| `containerfeeder.json` | Sietas Typ 178 (1.421 TEU Open-Top) | `schiff` | 14 |
| `autotransporter.json` | Hoegh Aurora (9.100 CEU, 14 Decks) | `schiff` | 13 |

## Selbst entschieden

- **`art`-Werte:** `fahrzeug`, `geraet` (Portalhubwagen, Umschlagbagger, Containerbruecken) und `schiff` passend zu den Detailstufen in `MODELLE.md`, Abschnitt 4.
- **Kipper fuer Schuettgut:** Als Vorbild den knickgelenkten Muldenkipper Volvo A30 aus R19 gewaehlt (volles Hersteller-Datenblatt mit 33 Massen); ein strassentauglicher 4-Achs-Kipp-Lkw (8x4) ist als Variante vermerkt.
- **Containerfeeder:** Sietas Typ 178 (168,11 × 26,80 m, 1.421 TEU) statt nur der allgemeinen PIANC-Tabelle aus R16 gewaehlt, da konkrete Lukenmasse und Laderaueme belegt sind; Sietas Typ 168 (862 TEU) steht als Variante.
- **Zusatzfeld `gegenprobe`:** In jeder JSON-Datei als 5-teiliges Pruefprotokoll ergaenzt; bestehende Pflichtfelder bleiben unveraendert.
- **Flottenliste doppelt:** Sowohl als Markdown-Uebersicht (`flotte-evergreen.md`) als auch als JSON-Vorlage (`flotte-evergreen.json`). Keine fremden Bilder oder PDFs im Repo abgelegt.

## Nutzung (Leon / Auftrag E)

Die Dateien in `labor/steckbriefe/` sind reine Daten ohne Build-Schritt. Auftrag E (Modellwerkstatt) liest die jeweilige `*.json` direkt ein (z. B. `labor/steckbriefe/reach-stacker-45t.json`), prueft Hauptmasse (`laenge`, `breite`, `hoehe`), bewegliche `bauteile` und `pflichtpunkte` und nutzt die Links in `ansichten` fuer den Bildvergleich.
