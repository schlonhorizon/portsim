# Ergebnis Auftrag R: Steckbriefe, dritte Runde (2026-12-31)

## Mängel und offene Lücken

- **Fehlende bemaßte Maßzeichnungen bei Hochbau-/Anlagen-Vorbildern:** Bei mehreren realen Hafen- und Industrieanlagen veröffentlichen Betreiber, Behörden und Generalunternehmer Flächen-, Höhen- und Stückzahl-Eckdaten, aber keine vollständig bemaßten CAD-Schnitte aller Teilbaukörper. Konkret fehlen u. a. Außenlänge × -breite und Bodenbelastung (`t/m²`) bei `stueckguthalle.json` (duisport-Exposé nennt Grundstücks-/Hallenfläche und `10,60 m` UKB), Dachlänge × -tiefe und Spurbreite bei `lkw-tor.json` (JICA-Bericht Band 4 verweist für Zeichnungen auf separate Bid Drawings), Außenmaße des Schalthauses und MVA-Nennleistung bei `umspannwerk.json`, Einzeltormaße und Krankapazität bei `betriebshof-werkstatt.json` sowie Gesamtbauhöhe und Auslaufhöhe bei `trichter-am-kai.json`. Alle nicht belegten Maße wurden nicht geraten, sondern konsequent in `fehlt` dokumentiert.
- **Kein Außenfoto in zwei Planungs-PDFs (`lkw-tor.json`, `umspannwerk.json`):** Der JICA-Detailed-Design-Bericht (Cai Mep Container Gate) und die B-Plan-Begründung (110/20-kV-Umspannwerk Wörth am Main) liefern sehr präzise technische Kenndaten, enthalten jedoch keine Außenfotos oder Ansichtszeichnungen der fertigen Anlage (dies ist im jeweiligen `fehlt`-Block vermerkt). Bei den übrigen 10 Steckbriefen liegen direkte Hersteller- bzw. Betreiberfotos, Schemata oder Luftbilder über offizielle Links vor.
- **Bahnkran (`bahnkran-2.json`):** Auch für den Ersatz-Bahnkran (RIKON RMG `43 t / 25 m`) fehlen in den öffentlichen Herstellerdaten die exakte Gesamthöhe, Puffer-zu-Puffer-Länge, Radanzahl und das Dienstgewicht; mit `16` Werten (`15` belegt, `1` abgeleitet) samt vier offiziellen Werksfotos schließt er die Lücke gegenüber `bahnkran.json` (`6` Werte) dennoch deutlich.
- **Umspannwerk außerhalb eines Seehafens (`umspannwerk.json`):** Für deutsche Seehafen-Umspannwerke (z. B. Stromnetz Hamburg UW Kuhwerder/Altenwerder) waren keine öffentlich zugänglichen Einzel-Bemaßungen (Trafowanne, Portalhöhe, Zaunhöhe, Brandschutzabstand) abrufbar; als Einzelvorbild wurde daher ein baugleiches reales deutsches 110/20-kV-Industrie-Umspannwerk mit amtlicher B-Plan-Begründung gewählt (Hafen-GIS- und Terminal-Schaltstationen stehen unter `varianten`).

## Was geht

- **Alle 12 geforderten Steckbriefe** (1 Ersatz-Bahnkran + 11 Anlagen/Gebäude der ersten Spielversion) liegen als geprüfte UTF-8-JSON-Dateien ohne BOM und mit reinen ASCII-Schlüsseln in `labor/steckbriefe/` vor (`0` Syntaxfehler, **194 Messwerte** gesamt: **161 belegt**, **33 abgeleitet**, **0 geschätzt**). Keine bestehende Datei aus Auftrag F oder M wurde verändert.
- **Erweiterte Anlagen-Felder vollständig:** Alle 11 Anlagen- und Gebäudesteckbriefe enthalten zusätzlich zum Grundschema (`docs/MODELLE.md` §5) explizit `grundflaeche`, `freier_platz`, `anfahrt`, `was_sich_bewegt`, `groessen` und `wiederholung_beim_wachsen`.
- **Gegenprobe abgeschlossen:** Bei allen 12 Steckbriefen wurden die 5 wichtigsten Werte direkt in den geöffneten Original-PDFs bzw. Herstellerseiten gegengeprüft und im Feld `gegenprobe` (Datum `2026-12-31`) protokolliert.

| Datei | Vorbild | Art | Messwerte (bel. / abl.) |
|---|---|---|---|
| `bahnkran-2.json` | RIKON RMG (`43 t`, `25 m` Spur, `6/6 m` Kragarme, 360°-Katze) | `geraet` | 16 (15 / 1) |
| `getreidesilo.json` | HPA-Getreidesilo Seehafen 1 Harburg (`37` Zellen, `24.820 t`, `45 × 30 × 43 m`) | `anlage` | 22 (18 / 4) |
| `trichter-am-kai.json` | Euromecc Mobiler Eco-Hopper SICICAL Augusta (`90 m³`, `6 × 6 m`, `400 t/h`) | `anlage` | 13 (11 / 2) |
| `foerderband-uebergabeturm.json` | Woodsmith Project PHF & Overland Conveyor Teesside (`35 m` Turm, `8,8 m` Bandbrücke) | `anlage` | 17 (15 / 2) |
| `tank-mit-auffangwanne.json` | NWO Wilhelmshaven `30.000-m³`-Schwimmdachtank (`Ø 55 m × 13,5 m`, Erd-Ringwall) | `anlage` | 14 (12 / 2) |
| `tankwagen-fuellstelle.json` | IFC Inflow SkidLoad ADE150-S (`1–5` Arme 4″, `2.400 l/min` je Arm) | `anlage` | 12 (10 / 2) |
| `fluessiggutanleger.json` | Dunkerque LNG Jetty (`300 m` Brücke, `5` Ladearme à `33 m` / `40 t`, `186` Pfähle) | `anlage` | 18 (17 / 1) |
| `betriebshof-werkstatt.json` | HHLA CTB Burchardkai Werkstattgebäude (`5.970 m²` BGF, `17.706 m²` Grundstück) | `gebaeude` | 14 (10 / 4) |
| `stueckguthalle.json` | duisport logport I Hallen E–G (`27.407 m²`, `10,60 m` UKB, `44` Ladetore) | `gebaeude` | 14 (6 / 8) |
| `lkw-tor.json` | Cai Mep Container Terminal Gate (`14` überdachte + `2` OOG-Spuren, `3` Waagen, `5,5 m`) | `anlage` | 18 (13 / 5) |
| `umspannwerk.json` | 110/20-kV-Umspannwerk Wörth am Main (`2.867 m²`, `18 m` Portale, `9,06 × 5,54 m` Wanne) | `anlage` | 20 (19 / 1) |
| `lichtmast.json` | INGAL EPS / Valmont High Mast HMFJ6030035 (`35 m`, `Ø 700/220 mm`, `12 × 2 kW`) | `anlage` | 16 (15 / 1) |

## Selbst entschieden

- **Strenge `abgeleitet`-Markierung bei Rundwerten:** Quellenangaben mit „ca.“ / „rd.“ / „approx.“ (z. B. `duisport`-Exposé, JICA-Raumflächen, HPA-Gesamthöhe) wurden durchgehend als `abgeleitet` statt `belegt` eingestuft, damit exakte Hersteller-/Planungsmaße sauber getrennt bleiben.
- **Konkrete Einzel-Vorbilder statt Sammelwerte:** Jede Anlage stützt sich strikt auf ein einziges reales Vorbild mit geöffneten Primärquellen (HPA-, duisport-, LIST-, Fluxys-, NWO-, Valmont-, Euromecc-, IFC-, JICA- und kommunale Planungs-PDFs). Kleinere und größere Hafen-Ausbaustufen sind in `groessen`, `wiederholung_beim_wachsen` und `varianten` abgebildet.

## Nutzung

Alle 12 neuen Steckbriefe liegen direkt in `labor/steckbriefe/` neben den Dateien aus Auftrag F und M ohne Build-Schritt. Die Modellwerkstatt und Platzierungslogik können `masse`, `grundflaeche`, `freier_platz`, `anfahrt`, `wiederholung_beim_wachsen`, `bauteile` und `pflichtpunkte` unmittelbar aus den JSON-Dateien einlesen.
