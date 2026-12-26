# PORTSIM: Vorgehen

Vorschlag (Claude), 2026-12-25. Gilt erst, wenn Leon zustimmt.

**Stand 2026-12-25:** zurückgestellt. Leon brainstormt zuerst selbst weiter und gibt dann Ideen und Wünsche zum Research vor. Bis dahin keine Research starten.

**Stand 2026-12-27:** Leon will den Research jetzt angehen, verteilt auf mehrere Chats und als vollwertige Unterlage im Repo. Aufträge, Regeln und Stand liegen in [research/](research/README.md) und ersetzen Phase 1 unten. Der Grundsatz „Fundament kann alles, Hafenarten nach und nach“ ist von Leon bestätigt. Die übrigen Phasen bleiben Vorschlag.

**Ausgangspunkt (Leon, 2026-12-25):** Lieber mit einer starken, gut recherchierten Basis beginnen, als eine frühe Version immer weiter zu verändern.

## Grundsätze

1. **Prototypen sind zum Wegwerfen.** Kein Code aus `prototypen/` kommt ins Spiel. Übernommen werden nur Erkenntnisse.
2. **Fest wird nur, was später teuer zu ändern ist.** Der Rest darf sich ständig ändern.
3. **Recherche hat ein Ziel.** Sie ist fertig, wenn das Datenmodell alle Härtefälle abbildet, nicht wenn alles gelesen ist.
4. **Inhalte sind Daten.** Schiffe, Geräte, Güter, Orte und Zeiten stehen in Dateien mit Einheit und Quelle, nicht im Code.

| Später teuer zu ändern: jetzt klären | Später billig: offen lassen |
|---|---|
| Modell für Fracht und Passagiere | Preise, Schwierigkeit |
| Raum: Kartengröße, Höhen, Wasser, freie Kurven statt Raster | Aussehen einzelner Modelle |
| Zeit: Kalender gegen sichtbare Bewegung | Oberfläche und Texte |
| Trennung von Simulation und Grafik | Verträge, Ziele, Szenarien |
| Spielstände, Kennungen, Erweiterbarkeit | Reihenfolge der Hafenarten |
| Anschluss an die Welt außerhalb der Karte | einzelne Maps |
| Mehrspieler: Befehle statt direkter Änderungen, überall gleiches Ergebnis (neu 2026-12-27) | |
| Zeitraffer: Simulation unabhängig vom Bild (neu 2026-12-27) | |
| Formbares Gelände und Ufer (neu 2026-12-27) | |
| Maps als eigene Dateien, für den Workshop (neu 2026-12-27) | |

## Phasen

### 1. Recherche in der Breite
Je Hafenart ein Steckbrief nach derselben Vorlage: Ablauf Schritt für Schritt, Geräte mit Maßen und Leistung, Flächen, Zeiten, typische Engpässe, Berufe, Anschlüsse, was daran Spaß macht, was wir weglassen, Quellen.
Hafenarten: Binnenhafen, Container, Schüttgut, Flüssigkeiten, RoRo, Stückgut und Schwerlast, Kreuzfahrt und Fähre, Fischerei. Dazu Querschnitt: Schlepper und Lotsen, Bahn, Zoll, Gezeiten, Energie.

### 2. Welt und Logistiknetz
Orte, Regionen und Güterströme: Was entsteht wo, wer braucht es, auf welchem Weg reist es? Die Karte ist ein Knoten darin. Aufträge entstehen aus dem Netz statt aus dem Zufall.

### 3. Fundament auf Papier
Datenmodell, Raum, Zeit und Schnittstellen beschreiben und mit Härtefällen prüfen. Erst wenn jeder Fall ohne Sonderregel passt, ist es fertig:

- Kühlcontainer braucht dauernd Strom
- Tank wechselt das Produkt und muss gereinigt werden
- Kreuzfahrtschiff wechselt an einem Tag tausende Gäste samt Gepäck
- Transformator mit 300 t braucht Spezialgerät und eine freie Strecke
- Autos fahren selbst von Bord, der Fahrer muss zurück
- Schiff kann nur bei Hochwasser einlaufen
- Binnenschiff sammelt an mehreren Terminals ein
- Zug ist länger als das Ladegleis und wird geteilt
- Container wird vom Zoll angehalten
- Schiff kommt einen Tag zu spät, der Anschluss ist weg

### 4. Technikbeweise in Godot
Kleine Wegwerftests: 20.000 Container, große Karte, frei verlegte Straßen und Gleise mit Weichen, Speichern und Laden, tausende Fahrzeuge und Personen.

### 5. Ein Stück in Endqualität
**Zu prüfen (2026-12-27):** Leon interessieren große Schiffe mehr als Binnenschiffe. Ein kleiner älterer Seehafen, zugleich der Tutorial-Hafen, passt vermutlich besser als der Binnenhafen.

Ein kleiner Binnenhafen, etwa eine Stunde Spiel, mit fertigem Look, Ton, Oberfläche und Speichern. Erst hier beginnt das echte Spiel. Danach wird erweitert, ohne das Fundament anzufassen.

### 6. Richtung Steam
Testspieler, Shopseite, Demo. Vorschlag für den ersten Umfang: Binnenhafen, Container und Schüttgut auf drei Maps. Weitere Hafenarten kommen als Ausbau.

## Quellen und Rechte

| Quelle | Wofür | Zu beachten |
|---|---|---|
| World Port Index (NGA) | rund 3.700 Häfen mit Lage, Tiefe, Einrichtungen | gemeinfrei |
| Eurostat, Seeverkehr | Güter und Passagiere je Hafen | Nutzungsbedingungen prüfen |
| OpenStreetMap | höchstens Uferlinien, ein echtes Straßennetz braucht Leon nicht unbedingt | Nennung nötig, abgeleitete Datenbanken müssen geteilt werden |

- Echte Regionen und Güterströme ja. Echte Reedereien und Containeranbieter werden recherchiert und verfälscht: grob stimmiges Bild, keine verletzten Marken (Leon, 2026-12-25).
- Steam verlangt Angaben zu KI-Inhalten, die Spieler sehen oder hören. Deshalb von Anfang an mitschreiben, was womit erstellt wurde.

## Risiken

- **Endlose Recherche.** Gegenmittel: Phase 3 hat ein klares Ende.
- **Zu großer Umfang.** Gegenmittel: Das Fundament kann alles, die erste Veröffentlichung nur drei Hafenarten.
- **Realismus frisst Spaß.** Gegenmittel: Zu jedem Steckbrief gehört die Frage, welche Entscheidung daraus für den Spieler wird.
