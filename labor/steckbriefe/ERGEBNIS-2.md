# Ergebnis Auftrag M: Steckbriefe, zweite Runde (2026-12-30)

## Mängel und offene Lücken

- **Bahnkran über Gleisen (`bahnkran.json`) und Portalkran auf Schienen (`portalkran-schienen.json`):** Für diese Großkrane veröffentlichen Hersteller (Künz, Konecranes) keine frei herunterladbaren Maßzeichnungen einzelner Projektkrane mit allen Detailmaßen (Künz-PDFs blocken zudem automatisierte Zugriffe). Statt Maße zu mischen oder zu erfinden, stützen sich beide Steckbriefe auf konkrete reale Projektanlagen (DB/DUSS Ulm-Dornstadt Modul 2 bzw. Konecranes ARMG GCT Bayonne) mit wenigen, aber sauber belegten Hauptmaßen (`6` bzw. `10` Werte); fehlende Detailmaße (Puffer-zu-Puffer-Länge, Radabstände, genaue Trägerquerschnitte, exakte Hubhöhe) sind offen in `fehlt` dokumentiert.
- **Tankwagen (`tankwagen.json`):** Das 1-seitige Schwarzmüller-Produktblatt (`521956`) enthält Gesamtlänge, Breite, Höhe, Volumen (5 Kammern) und Leergewicht, aber keine Bemaßung für Achsabstand, Königszapfen-Abstand und Armaturenschrank. Die Gesamtzuglänge (`14,1 m`) ist daher mit Standard-Vorbau abgeleitet; die Zugmaschine (Volvo FH 13 4×2) ist vollständig bemaßt.
- **Schiffs-Detailmaße (`massengutfrachter.json`, `produktentanker.json`):** Für den Massengutfrachter (*Twinkle Island*) fehlen die Einzelmaße der 7 Lukenöffnungen und des Deckshauses als Zahlenwerte; für den Produktentanker (*Stena Immaculate*) fehlen die Gesamthöhe Kiel–Mastspitze (Air Draft), die exakte Traglast des Schlauchkrans und ein frei zugänglicher Generalplan. Der Mehrzweckfrachter (`BBC-12K-500A`) bringt dagegen einen vollständigen maßstäblichen Generalplan mit.
- **Kabinen-, Treppen-, E-Raum- und Scheinwerferpositionen:** Für alle Krane und Fahrzeuge wurden Kabinenlagen, Zugänge/Treppen/Bühnen, E-Räume/Schaltschränke und Arbeitsscheinwerfer explizit in `bauteile` und `pflichtpunkte` erfasst; einzelne Außenmaße dieser Nebenbauteile sind herstellerseitig selten bemaßt und dann in `fehlt` vermerkt.

## Was geht

- **Alle 14 neuen Vorbilder** liegen in der vorgegebenen Reihenfolge als geprüfte UTF-8-JSON-Dateien im Schema aus `docs/MODELLE.md`, Abschnitt 5, vor (0 Syntaxfehler, **252 Messwerte** gesamt: **233 belegt**, **19 abgeleitet**, **0 geschätzt**). Bestehende Dateien aus Auftrag F blieben unangetastet.
- **Hafenmobilkran (`hafenmobilkran.json`)** wurde zuerst auf Basis der offiziellen Liebherr-LHM-550-Unterlagen (inkl. 10 Achslinien / 80 Reifen, E-Raum, Treppen, zwei Kabinen und LED-Flutlichtpositionen) fertiggestellt und sofort auf `main` gepusht.
- **Gegenprobe abgeschlossen:** Bei jedem der 14 Steckbriefe wurden die 5 wichtigsten Werte direkt in den geöffneten Hersteller-PDFs, Datenblättern oder Originalquellen gegengeprüft und im Feld `gegenprobe` protokolliert. Alle Spurweiten passen zu R23 (insbesondere `12 m` beim Schienendrehkran über Liebherr LPS 420 E mit frei wählbarer Spur ab `6,0 m`).

| Datei | Vorbild | Art | Messwerte |
|---|---|---|---|
| `hafenmobilkran.json` | Liebherr LHM 550 Litronic (144 t / 54 m) | `geraet` | 30 |
| `portalkran-reifen.json` | Liebherr RTG 7/5/4 (1-über-5, 26,5 m Spur) | `geraet` | 19 |
| `portalkran-schienen.json` | Konecranes ARMG / ASC GCT Bayonne (9 breit, 1-über-5) | `geraet` | 10 |
| `gabelstapler-3t.json` | Linde H 30 D Baureihe 393 (3,0 t) | `fahrzeug` | 23 |
| `schwerlaststapler.json` | Kalmar DCG300-12LB (30 t @ 1.200 mm) | `fahrzeug` | 24 |
| `schienendrehkran.json` | Liebherr LPS 420 E (12 m Spurweite nach R23 B22) | `geraet` | 18 |
| `bahnkran.json` | DB/DUSS Intermodal-Portalkran Ulm-Dornstadt Modul 2 (48 m) | `geraet` | 6 |
| `rangierlok.json` | Vossloh G 6 (Dreiachs-Rangierlok, 650 kW) | `fahrzeug` | 14 |
| `containertragwagen.json` | Ermewa Sggrss 80' (6-Achs-Gelenkwagen, 4 TEU) | `fahrzeug` | 17 |
| `tankwagen.json` | Volvo FH 13 4×2 + Schwarzmüller 3-Achs-Tanksattel (40.000 l) | `fahrzeug` | 19 |
| `kipplastzug-schuettgut.json` | Volvo FH 13 4×2 + Meiller MHPS 44/3 N Halfpipe (23,1 m³) | `fahrzeug` | 25 |
| `massengutfrachter.json` | Tsuneishi Kamsarmax *Twinkle Island* (82.265 dwt, kranlos) | `schiff` | 14 |
| `mehrzweckfrachter.json` | BBC-12K-500A *Miena Desgagnes* (12.400 dwt, 2 × 250 t) | `schiff` | 20 |
| `produktentanker.json` | Stena IMOIIMAX *Stena Immaculate* (49.729 dwt MR2) | `schiff` | 13 |

## Selbst entschieden

- **Einheitliche Zugmaschine bei Straßen-Lkw:** Tankwagen und Kipplastzug nutzen beide die exakt bemaßte Volvo FH 13 4×2 (passend zum Werkstatt-Sattelzug `labor/werkstatt/sattelzug.json`), gekoppelt an je einen realen Einzelauflieger.
- **Kipplastzug-Typ:** Als Hauptvorbild die schwere Stahl-Halfpipe (Meiller `23,1 m³` für Erz, Kohle, Sand, Schotter) gewählt; die größere Aluminium-Volumenmulde (`45–55 m³` für Getreide/Hackschnitzel) steht als Variante im Steckbrief.
- **Mittlere Schiffsgrößen:** Durchgehend konkrete Einzelschiffe aus den in R16 verankerten Mittelklassen gewählt (Kamsarmax 82k dwt statt Capesize/Handysize, BBC-12K-500A exakt aus R16 Q17, MR2 IMOIIMAX 50k dwt).

## Nutzung

Alle 14 Steckbriefe liegen direkt neben den 12 Dateien aus Auftrag F in `labor/steckbriefe/` ohne Build-Schritt. Die Modellwerkstatt liest die jeweilige `*.json` für Hauptmaße, bewegliche `bauteile`, `pflichtpunkte` (inkl. Kabinen, Zugänge, E-Räume, Lichter) und Bildreferenzen in `ansichten` direkt ein.
