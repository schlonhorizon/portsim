# Aufträge vom 2026-12-30

Aufträge, die gleichzeitig und ohne Rückfragen laufen. A bis D, H bis L sowie O und P laufen in Claude Code, E bis G, M, N, Q und R sind für ChatGPT und Antigravity. **Freigegeben ist jeder erst, wenn Leon ihn selbst startet.** Etappe 5 in `spiel/` wird nicht weitergebaut, bis Leon das Ergebnis von Auftrag A gesehen hat. Grund und Regeln stehen in [BAUEN.md](BAUEN.md).

| Auftrag | Ergebnis | Ordner |
|---|---|---|
| A Baulabor | nur bauen, sonst nichts, zum Ausprobieren | `labor/bauen/` |
| B Fahrversuch | Können viele Fahrzeuge frei über eine Fläche fahren? | `labor/fahren/` |
| C Research | R18 und R21 bis R24 | `docs/research/` |
| D Look-Probe | eine Ecke Hafen, so gut wie möglich | `labor/look/` |
| E Modellwerkstatt (Codex) | der Ablauf aus MODELLE.md als Werkzeug, erprobt an drei Modellen | `labor/werkstatt/` |
| F Steckbriefe (Antigravity) | Daten für zwölf Vorbilder und eine Flottenliste | `labor/steckbriefe/` |
| H Wege nach einem Umbau | freies Fahren schnell genug für den laufenden Betrieb | `labor/fahren/` |
| I Modelle im Look der Probe | Ablauf aus E mit dem Aussehen aus D | `labor/modelle/` |
| J Verfahrenskatalog | alle Frachtketten in einem gemeinsamen System | `docs/VERFAHREN.md`, `docs/BAUMENUE.md` |
| K Baulabor, zweite Runde | Leons Mängel behoben | `labor/bauen/` |
| L Modelle, zweite Runde | Leons Mängel behoben, dazu der Portalhubwagen | `labor/modelle/` |
| M Steckbriefe, zweite Runde (Antigravity) | Daten für vierzehn weitere Vorbilder der ersten Version | `labor/steckbriefe/` |
| N Baumenü zum Anklicken (Codex) | Findet man sich in 117 Einträgen zurecht? Versteht man die Linien? | `labor/menue/` |
| O Baulabor, dritte Runde | Bauen, das sich anfühlt wie in Cities: Skylines | `labor/bauen/` |
| P Betriebskern | die Demo zum Zusammenspiel, noch ohne Spielgrafik | `labor/betrieb/` |
| Q Modelle, dritte Runde (Codex) | vier weitere Modelle, das erste für die Demo | `labor/modelle-3/` |
| R Steckbriefe, dritte Runde (Antigravity) | Bahnkran ergänzen, dazu Anlagen und Gebäude | `labor/steckbriefe/` |
| S Belastungstest | Wie viel Hafen in diesem Aussehen schafft der PC? Teil 1 bauen, Teil 2 messen, getrennt gestartet | `labor/last/` |
| G Reedereien (ChatGPT) | erfundene Firmen zur Auswahl | keiner, bleibt im Chat |

## Regeln für alle

1. **Eigener Klon.** Mehrere Sitzungen laufen gleichzeitig. Jede arbeitet in einem frischen Klon neben dem bestehenden, zum Beispiel `G:\Coding Workspace\Portsim\klon-a`. Der vorhandene Ordner `repo` und der Ordner `Ideen` bleiben unverändert.
2. **Nur im eigenen Ordner schreiben** (bei C ist das `docs/research/`, bei J sind es nur `docs/VERFAHREN.md` und `docs/BAUMENUE.md`), nichts in `spiel/`, `docs/KONZEPT.md` oder in den Ordnern der anderen Aufträge.
3. **Keine Rückfragen.** Leon schläft. Bei Unklarheit die Lösung wählen, die BAUEN.md am nächsten kommt, und sie unter „Selbst entschieden“ notieren.
4. **Oft sichern:** nach jedem Teil, der läuft, `git pull --rebase`, committen, pushen, direkt auf `main`. Bricht eine Sitzung ab, geht dann nichts verloren.
5. **Nicht um ein Problem herumflicken.** Scheitert derselbe Punkt dreimal, aufhören, die Ursache aufschreiben und mit dem nächsten Teil weitermachen.
6. **Am Ende ein `ERGEBNIS.md`** im eigenen Ordner, höchstens eine Seite: was geht, was nicht, selbst Entschiedenes, wie Leon es startet. Mängel stehen oben.
7. Das Repo ist öffentlich: nichts Privates, keine fremden Modelle oder Bilder mit unklarer Lizenz.

## A Baulabor

**Ziel:** Bauen, das sich gut anfühlt. Keine Schiffe, keine Fahrzeuge, kein Geld, kein Betrieb.

- Godot 4.8 mit C#. Aus `spiel/` dürfen Kamera, Wasser, Himmel, Licht, Befehle und Rückgängig übernommen werden. **Nicht übernehmen:** alle Dateien `Planer*.cs`, `Flaechen.cs`, `Gelaende.cs` und die Bauwerkzeuge. Sie dürfen gelesen werden, sind aber keine Vorlage.
- Der Bauzustand steht in reinem C# ohne Godot, in ganzen Millimetern, und ändert sich nur über Befehle. Er soll später ins Spiel übernommen werden können.

**Reihenfolge.** Jeder Teil ist fertig, wenn er die Abnahme in BAUEN.md, Abschnitt 8, besteht:

1. Karte mit Land, Wasser und schrägem Naturufer, Kamera, Bilder aus dem Programm per Befehlszeile
2. Straßen: ziehen, anschließen, kreuzen, teilen, Typ ändern, einzeln abreißen
3. Kaimauer mit Ecken und sauber abgeschnittenem Ufer
4. Terminalfläche
5. Containerlager als frei drehbares Rechteck mit eigenen Gassen, danach Halde und Parkplatz
6. Mobilkran und Greiferkran an jedem geraden Abschnitt
7. Verschieben, Abreißen, Rückgängig für alles
8. Leons vier Szenen aus BAUEN.md, je mit Bild davor und danach

Vor Teil 2 und vor Teil 5 `git pull` und nachsehen, ob R21 und R22 schon da sind. Was dort besser belegt ist als in BAUEN.md, übernehmen und notieren.

**Fertige Fassung** nach `G:\Coding Workspace\Portsim\labor-bauen\`, startbar per Doppelklick.

## B Fahrversuch: freie Fläche

**Frage:** Können Fahrzeuge ohne vorgegebene Wege über eine Terminalfläche fahren, ohne dass sie sich festfahren, und rechnet das jeder Rechner gleich?

Wegwerfcode in reinem C#, nur ganze Zahlen, feste Takte wie in `spiel/simulation`. Dazu eine einfache Ansicht von oben, als Bildfolge oder Video.

- **Fläche:** 400 × 300 m mit sechs Containerlagern, drei Kranen, einem Parkplatz und zwei Zufahrten. Dazu eine enge, absichtlich schlecht gebaute Fläche.
- **Fahrzeuge** mit echten Maßen und Wendekreisen aus [R19](research/R19-fuhrpark.md): Zugmaschinen mit Auflieger, Lkw, Reach Stacker.
- **Mindestens zwei Verfahren vergleichen,** zum Beispiel reservierte Felder mit Zeitfenstern und unsichtbare Vorzugsrichtungen mit Ausweichen.

**Grenzwerte, vor der Messung festgelegt:**

| Was | Muss | Gut |
|---|---|---|
| Fahrzeuge gleichzeitig auf einer Fläche | 60 | 150 |
| 30 Spieltage ohne Stau über 30 Minuten auf der normalen Fläche | ja | auch auf der engen |
| Zusammenstöße | 0 | 0 |
| Rechenzeit bei Faktor 30 und 500 Fahrzeugen auf mehreren Flächen | unter 25 % eines Kerns | unter 10 % |
| Gleiche Prüfsumme bei zwei Läufen, wenn möglich auch Windows und Linux | ja | ja |

Dazu ein ehrliches Urteil: Sieht es aus, als würden Menschen fahren? Fällt der Versuch durch, ist das ein brauchbares Ergebnis.

## C Research

R21, R22, R23, R18 und R24 aus [research/AUFTRAEGE.md](research/AUFTRAEGE.md), je ein eigener Unteragent, nach den Regeln in [research/README.md](research/README.md). **R21 und R22 zuerst,** denn Auftrag A wartet darauf. Sind sie fertig, sofort pushen. Die Hauptsitzung macht am Ende die Gegenprobe über alle fünf und gleicht R18 und R23 miteinander ab.

## D Look-Probe

**Frage:** Wie gut kann der Hafen aussehen, und mit welchem Ablauf entstehen die Modelle?

Eine einzige Ecke, 150 × 100 m, frei umschaubar bei Tag, Abend und Nacht: Kaimauer, eine Containerbrücke, ein Containerstapel, eine Zugmaschine, Asphalt, Wasser. Richtung: „benutzter Industriehafen“ aus dem [Konzept](KONZEPT.md), Abschnitt 7. Rost und Schmutz sparsam (Leon, 2026-12-29).

- Modelle selbst erzeugen, per Code oder mit Blender. Erfundene Namen und Farben, keine echten Marken.
- **Maße** aus R02 und R19.
- **Grenzwert:** flüssige 60 Bilder je Sekunde, dazu eine Hochrechnung für 20.000 Container.
- Aufschreiben, wie lange ein Modell dauert, was gut ging und wo eigene Erzeugung an Grenzen stößt. Danach lässt sich entscheiden, ob Modelle so oder über einen anderen Ablauf entstehen.

Es ist eine Probe, noch keine Festlegung auf einen Stil.

## E Modellwerkstatt

**Ziel:** Ein Agent bekommt einen Satz und liefert ein geprüftes Modell. Grundlage ist [MODELLE.md](MODELLE.md).

- **Werkzeug:** Blender ohne Oberfläche, gesteuert mit Python. Fehlt es, die offizielle tragbare Fassung von blender.org nach `G:\Coding Workspace\Portsim\werkzeuge` laden.
- **Zu bauen:** Bausteine für Fahrzeuge und Schiffe, das Prüfskript, die Vergleichsbilder und das Abnahmeblatt.
- **Erproben, in dieser Reihenfolge:**
  1. europäischer Sattelzug mit Containerauflieger und einem 40-Fuß-Container
  2. Großmotorgüterschiff, 110 m
  3. Evergreen A-Klasse, 400 m, nach der Form des Vorbilds, mit neutraler Farbe und ohne Namen
- Zu diesen drei schreibt E die Steckbriefe selbst. Sind Steckbriefe aus Auftrag F da, danach den Reach Stacker bauen, ohne den Ablauf anzupassen. **Das ist der eigentliche Test.**
- **Am Ende** eine Anleitung `ANLEITUNG.md`, mit der jeder Agent das nächste Modell bauen kann, dazu eine Kurzfassung als Startbefehl für Fahrzeuge und eine für Schiffe.
- Die Schiffsstudie unter `Ideen` darf zum Vergleich gelesen, aber nicht verändert oder ins Repo kopiert werden.
- **Ehrlich festhalten:** Zeit je Modell, was gut wurde, was von Hand oder mit anderen Mitteln besser ginge.

## F Steckbriefe

**Ziel:** Daten, aus denen sich Modelle bauen lassen. Format und Regeln stehen in [MODELLE.md](MODELLE.md), Abschnitt 5. Gebaut wird hier nichts.

- **Zuerst** der Reach Stacker, denn Auftrag E wartet darauf. Dann sofort sichern.
- **Fahrzeuge und Geräte:** Zugmaschine mit Containeranhänger, Radlader, Kipper für Schüttgut, Portalhubwagen, Leercontainerstapler, Umschlagbagger, Containerbrücke in zwei Größen (Feeder und größte Klasse).
- **Schiffe:** Hafenschlepper, Containerfeeder, Autotransporter.
- **Flottenliste Evergreen:** alle Schiffsklassen mit Zahl, Länge, Breite, Kapazität und Baujahren, dazu die Formmerkmale, an denen man sie unterscheidet. Als Vorlage für weitere Reedereien.
- Vorhandene Werte aus R02, R16 und R19 übernehmen und die Quelle dort nachschlagen. Neu gesucht wird, was zum Bauen fehlt: Radstände, Kabinenlage, Armlängen, Decksaufteilung, Höhen einzelner Teile.
- **Lieber eine Lücke als eine erfundene Zahl.** Am Ende bei jedem Steckbrief die fünf wichtigsten Werte noch einmal in der Quelle öffnen.

## G Reedereien

Die Bestellung steht vollständig im Startbefehl, den Leon bekommt. Große Reedereien behalten das Farbschema des Vorbilds und bekommen einen veräppelten Namen (Leon, 2026-12-30, [MODELLE.md](MODELLE.md), Abschnitt 1). Die Farben stehen in R16, Abschnitt 5. Leon wählt aus, erst danach kommt etwas ins Repo.

## H Wege nach einem Umbau

**Frage:** Lassen sich die Wege auf einer freien Fläche nach einem Umbau so schnell erneuern, dass der Betrieb weiterläuft? Auftrag B hat gezeigt, dass freies Fahren mit gebuchten Zeitfenstern klappt. Das Vorrechnen dauert aber rund 150 s und braucht 2,2 GB für fünf Flächen. Ordner: `labor/fahren/`, auf B aufbauen.

- **Zuerst zu prüfen (💬 Vorschlag):** Ein Lager bringt die Wegstücke in seinen Gassen und an seinem Übergabeplatz fertig mit. Frei gesucht wird nur dazwischen, vom Rand des einen Bauwerks zum Rand des nächsten. Nach einem Umbau werden nur Stücke erneuert, die der Eingriff berührt.
- **Dazu mindestens ein zweites Verfahren,** falls das erste nicht reicht.
- **Übergang:** Wer gerade fährt, fährt zu Ende oder plant um, ohne zu springen und ohne durch das neue Bauwerk zu fahren.
- **Testflächen:** die beiden aus B und die drei Testhäfen aus [R24](research/R24-terminalgrundrisse.md), Abschnitt 8. Umgebaut wird zufällig, während 60 Fahrzeuge unterwegs sind.

| Grenzwert, vor der Messung festgelegt | Muss | Gut |
|---|---|---|
| Alle Wege nach einem Umbau wieder da | 3 s im Hintergrund | 0,5 s |
| Unterbrechung der Simulation durch einen Umbau | 50 ms | 10 ms |
| Speicher für fünf Flächen | 600 MB | 200 MB |
| 500 Fahrzeuge bei Faktor 30 | unter 25 % eines Kerns | unter 10 % |
| Zusammenstöße in 1.000 Umbauten | 0 | 0 |
| Wege im Vergleich zu B | höchstens 10 % länger | höchstens 3 % |
| Gleiche Prüfsumme unter Windows und Linux | ja | ja |

Für den letzten Punkt darf die fertige Vorlage aus B nach `.github/workflows/` kopiert werden. Außerdem die kleinen Knicke auf freier Strecke glätten.

## I Modelle im Look der Probe

**Ziel:** Die ersten Modelle, die im Spiel bleiben könnten. Auftrag E hat einen geprüften Ablauf, die Modelle sehen aber schlicht aus. Auftrag D sieht gut aus, hat aber keine Steckbriefe und keine Prüfung. **Beides zusammenführen.** Ordner: `labor/modelle/`.

- **Aus E:** Steckbrief, Prüfskript, Drehpunkte, Pflichtpunkte, Abnahmeblatt. **Aus D:** Oberflächen, Abnutzung, Licht, die Szene als Hintergrund.
- **Zuerst [LOOK.md](LOOK.md) lesen.** Dort steht Leons Urteil zur Probe. Abschnitt 2 ist die Mängelliste für diesen Auftrag.
- **Reihenfolge:**
  1. **Containerbrücke** in drei Größen (40, 55 und 70 m nach R23, Abschnitt 4), die sich auf den ersten Blick unterscheiden. Klappstreben, die nirgends durchgehen, dazu die Drahtseile zum Hochziehen. Das Stromkabel läuft in die Rinne. Vorher Bilder echter Brücken beim Hochklappen ansehen
  2. **Container:** mindestens zwölf Gestaltungen mit eigenen Schriften, Größen und Lagen, viele nur mit kleiner oder ohne Schrift. Farben und Namen aus `G:\Coding Workspace\Portsim\Ideen\Reedereien` (nur lesen). Fest stehen STILLGREEN, TWO, MVQ und MÆRSEN ([MODELLE.md](MODELLE.md)), offene Namen weglassen. Zeichen und Schriftzüge selbst entwerfen, keine echten nachbilden
  3. **Menschen:** ein Grundmodell mit runderen Formen, einigen Haltungen, Kleidung und Helm in wechselnden Farben. Einer sitzt in jeder fahrenden Kabine
  4. **Spiegelungen im Wasser:** kräftiger und ohne Flackern. Nachweis: Kamera in kleinen Schritten drehen, die Lichter dürfen nicht springen
  5. **Boden mit Alter:** ein Regler von neu bis alt
  6. Reach Stacker, Zugmaschine mit Anhänger, Sattelzug, Hafenmobilkran
  7. Radlader, Kipper, Containerfeeder, Evergreen A-Klasse ohne Namen
- Vorhandene Steckbriefe aus `labor/steckbriefe/` nutzen, fehlende selbst schreiben.
- Grundfarbe jedes Modells ist einstellbar, Schriftzüge liegen getrennt.
- **Abnahme:** jedes Modell in der Szene aus D bei Tag und Nacht, daneben ein Mensch, aus der Nähe und aus Spielhöhe. Ein zweiter Agent nennt die fünf größten Schwächen, höchstens dreimal nachbessern.
- **Lieber die ersten Punkte richtig gut als alle halb.**
- **Fertige Fassung** zum Ansehen nach `G:\Coding Workspace\Portsim\labor-modelle\`, startbar per Doppelklick.

## J Verfahrenskatalog

**Frage:** Passen alle Arten, Fracht durch einen Hafen zu bringen, in die Bausteine aus [ZUSAMMENSPIEL.md](ZUSAMMENSPIEL.md)? Kein Code. Ergebnis sind zwei Dokumente: `docs/VERFAHREN.md`, höchstens zehn Seiten, mit Änderungsvorschlägen für ZUSAMMENSPIEL.md am Ende, und `docs/BAUMENUE.md` als Übersicht, die danach laufend gepflegt wird. Was in ZUSAMMENSPIEL.md als entschieden markiert ist, gilt.

- **Grundlage** sind R01 bis R24. Neu gesucht wird nur, was für eine Kette fehlt.
- **Alle Frachtarten:** Container, trockenes Schüttgut, Flüssiges und Gas, Autos und rollende Ladung, Stückgut, Schwerlast, Schrott, Passagiere. Je Art jede sinnvolle Kette vom Schiff bis zur Abfahrt und zurück.
- **Je Kette:** Gerät am Kai, Weg, Lager, Abfahrt. Was wählt der Spieler, was folgt daraus? Was muss er beim Bauen sehen? Womit fängt er an, was kommt über den Skilltree, was lässt sich umrüsten?
- **Wo ein Baustein nicht reicht,** das klar sagen und die kleinste Ergänzung vorschlagen.
- **Fahrzeugbedarf (Leon fragt danach):** Je Kette, welche Fahrzeuge fehlen können, ab welchem Bauschritt das Spiel es meldet und mit welcher Faustregel es die empfohlene Zahl berechnet. Regeln aus ZUSAMMENSPIEL.md, 2.6 prüfen, Zahlen aus R02 und R19. Lücken offen nennen.
- **Welcher Weg wird genommen,** wenn mehrere möglich sind? Die Reihenfolge aus 2.3 an jeder Frachtart prüfen und sagen, wo der Spieler eingreifen muss.
- **Baumenü als reine Struktur (Leon):** jeder Eintrag aus R18, R22 und R23 an seinem Platz: Tab, Untertab, Eintrag. Jedes Lagersystem ist ein eigener Eintrag. Je Eintrag eine Zeile mit Art des Setzens, was er braucht und wann er frei wird. Dazu eine Zählung je Untertab und der Vergleich mit den Grenzen aus R21, Abschnitt 11. Markieren, was zur nächsten Demo, zur ersten Version und zu später gehört. Fahrzeuge kauft man am Terminal, sie stehen getrennt.
- **Fünf Härtefälle durchspielen,** darunter ein Lager im Betrieb umrüsten, zwei Krane mit einer gemeinsamen Halde und Radlader, die Straßenverkehr kreuzen.
- **Am Ende eine Seite für Leon:** die Entscheidungen, die nur er treffen kann, höchstens sieben, jede mit Empfehlung.

## K Baulabor, zweite Runde

Leons Mängel aus [BAUEN.md](BAUEN.md), Abschnitt 9, beheben. Ordner `labor/bauen/`, auf A aufbauen. Weiter ohne Betrieb. Lagersysteme und Kranbahn gehören **nicht** dazu, darüber spricht Leon noch.

1. **Abriss-Vorschau:** Rot ist nur, was nach dem Klick wirklich fehlt. Die Prüfung vergleicht Flächen, nicht Nummern, und läuft über tausende zufällige Netze.
2. **Kreuzungen:** Dicht beieinander liegende werden zu einer gemeinsamen Form. Haltelinien nur dort, wo gewartet wird. Randlinien der durchgehenden Straße laufen weiter. Eckradius je Straßenart, so klein, wie es ein Sattelzug zulässt.
3. **Anschlüsse:** Lagergassen und Parkplätze haben sichtbare Ein- und Ausfahrten. Straßen rasten dort ein und gehen ohne Kante über, auch schräg.
4. **Parkplätze neu,** jeweils mit wählbarem Zweck (Zugmaschinen, wartende Lkw, Autos), der auch am Boden steht: Stellplätze an einer Straße entlangziehen, freie Abstellfläche mit beliebigen Ecken, großer Parkplatz mit wählbaren Einfahrten.
5. **Küste neben dem Kai:** Der Strand läuft glatt an die Mauer, ohne Einschnitt, auf beiden Seiten und an schrägen Mauern.
6. **Wenderadius der Krane** nach Abschnitt 9, dazu die Reichweite als zweite, dünnere Linie.

**Abnahme** wie in BAUEN.md, Abschnitt 8. Dazu Leons fünf Situationen nachstellen: Straße neben einer Kreuzung abreißen, eine Kreuzung abreißen, Straße an einen Parkplatz, Straße an eine Lagergasse, vier Straßen auf engem Raum. **Vor der Bildabnahme selbst nach Fehlern suchen,** wie jemand, der das Spiel zum ersten Mal öffnet: überall hinklicken, nicht nur in den vorbereiteten Szenen.

## L Modelle, zweite Runde

Leons Mängel aus [LOOK.md](LOOK.md), Abschnitt 5, beheben. Ordner `labor/modelle/`, auf I aufbauen. In dieser Reihenfolge:

1. **Spiegelungen:** Eine Lampe spiegelt sich nur, wenn der Weg vom Wasser zur Lampe frei ist. Der Fehler in `freie_sicht` ist in LOOK.md beschrieben. Schiffe nicht als einen Kasten mit einer Höhe behandeln, der Bug ist niedriger als die Ladung. Auch Containerstapel, Gebäude und Kranbeine verdecken. Der Weg muss mit mehreren hundert Lampen und wechselnden Schiffen klarkommen, denn so wird es im Spiel. **Nachweis:** für mindestens 1.000 zufällige Paare aus Wasserpunkt und Lampe das Ergebnis mit einem echten Strahltest gegen die Szene vergleichen. Dazu der Flackertest aus I, der Wert darf nicht schlechter werden.
2. **Licht bei Nacht:** Lampen leuchten nicht durch Container. Der Boden neben Lichtmasten brennt nicht aus, Farben bleiben erkennbar. Keine harte Kante am Lichtfleck.
3. **Krane:** alle drei Brücken und der Mobilkran bekommen, was echten Kranen Struktur gibt (Liste in LOOK.md). Vorher Fotos echter Krane aus der Nähe ansehen und je Kran festhalten, was dort zu sehen ist und hier fehlt. Das meiste über Oberfläche und Relief lösen. In der Nahstufe sind dafür bis 80.000 Dreiecke erlaubt, denn Krane gibt es wenige. Mittel und Fern bleiben. Der Zustand geht über einen Regler von neu bis alt, wie beim Boden.
4. **Portalhubwagen** neu bauen, 3-hoch und 4-hoch, nach `labor/steckbriefe/portalhubwagen.json`. Die nächste Demo braucht ihn. Mit Fahrer, beweglichem Greifrahmen und lenkbaren Rädern.
5. **Abgleich mit Auftrag F:** Zugmaschine, Radlader und Kipper nach MODELLE.md, Abschnitt 5.
6. **Farben:** Haupt- und Zweitfarbe je Fahrzeug, auf einmal für alle Geräte eines Terminals änderbar. Taste C wirkt überall, in den Szenen auf alle Geräte des Terminals, und zeigt die Farbe an.
7. **Kamera:** Tempo beim Heranzoomen nicht unter 40 m je Sekunde. Ein Regler in der Hilfe ändert den Wert.
8. **Name des Feeders:** „X-PORT“ ist zu nah an einer echten Reederei. Schriftzug weglassen, bis Leon einen Namen gewählt hat.

Menschen gehören **nicht** dazu, die bekommen einen eigenen Auftrag. **Abnahme** wie in I, bei den Kranen zusätzlich neben Fotos echter Krane beurteilt. Fremde Fotos nicht ins Repo legen. Fertige Fassung wieder nach `G:\Coding Workspace\Portsim\labor-modelle\`.

## M Steckbriefe, zweite Runde

Wie Auftrag F, mit denselben Regeln und demselben Format ([MODELLE.md](MODELLE.md), Abschnitt 5). Ordner `labor/steckbriefe/`, je Vorbild eine neue Datei. Vorhandene Dateien nicht ändern. Nach jedem fertigen Steckbrief sichern.

**Reihenfolge:**

1. **Hafenmobilkran** der großen Klasse. Das vorhandene Modell hat geschätzte Achsen und Reifen, die Werte braucht es zuerst
2. **Lager:** Portalkran auf Reifen, Portalkran auf Schienen
3. **Stückgut:** Gabelstapler 3 t, Schwerlaststapler, Schienendrehkran mit 12 m Spur
4. **Bahn:** Bahnkran über Gleisen, Rangierlok, Containertragwagen
5. **Lkw:** Tankwagen, Kipplastzug für Schüttgut
6. **Schiffe:** Massengutfrachter ohne Bordkrane, Mehrzweckfrachter mit Bordkranen, Produktentanker, jeweils mittlere Größe

**Was in der ersten Runde nicht gut war:**

- **Ein Steckbrief beschreibt ein einziges echtes Gerät.** Die große Containerbrücke war aus drei Kranen zusammengesetzt und deshalb nicht zu gebrauchen.
- **„Belegt“ heißt: Genau diese Zahl steht in der Quelle.** Steht dort „knapp 100 m“, ist 95 m höchstens abgeleitet.
- **Spurweiten,** wo es welche gibt: Wählbar ist ein Vorbild, das zu 30 m (Containerbrücken) oder 12 m (Drehkran) passt, siehe [R23](research/R23-baukatalog.md).
- **Echte Umlaute** schreiben, nicht „ae“ und „ue“.
- Bei Krankabinen, Treppen, Podesten, Schaltschränken und Scheinwerfern angeben, wo sie sitzen. Daran fehlte es den Modellen bisher.

Ergebnis in `labor/steckbriefe/ERGEBNIS-2.md`, höchstens eine Seite, Lücken oben.

## N Baumenü zum Anklicken

**Zwei Fragen:** Findet man in einem Menü mit 117 Einträgen schnell, was man sucht? Und versteht man die Verbindungslinien? Ordner `labor/menue/`. **Kein Spielcode, kein Godot.** Eine einzelne HTML-Datei, die per Doppelklick ohne Internet und ohne Installation läuft. Vorher [BAUMENUE.md](BAUMENUE.md), [ZUSAMMENSPIEL.md](ZUSAMMENSPIEL.md) und [R21](research/R21-baumodus.md), Abschnitt 11 lesen.

**Teil 1, das Menü.** Alle Einträge aus BAUMENUE.md, in drei Anordnungen zum Umschalten, die sich wirklich unterscheiden. Eine davon ist die Leiste unten mit Tabs, Untertabs und Karten. Der Hintergrund ist eine ruhige, selbst gezeichnete Hafenfläche, damit man sieht, wie viel das Menü verdeckt.

- Umschalter: nur Demo, erste Version, alles
- Karte: einfaches eigenes Symbol, Name, was es braucht, wie man es setzt. Gesperrtes ist grau und sagt warum. **Preise nur als Platzhalter,** keine Zahlen erfinden
- Suche, die auch andere Wörter kennt („Straddle Carrier“, „Kieshaufen“, „RTG“)
- **Aufgabenmodus:** zehn Aufgaben wie „Bau ein Lager, in dem Portalhubwagen arbeiten“. Er misst Zeit, Klicks und falsche Tabs und zeigt am Ende, welche Anordnung schneller war und welche Einträge man falsch gesucht hat

**Teil 2, die Linien.** Eine einfache Ansicht von oben mit Kran, zwei Containerlagern, zwei Kieshalden, Lkw und Kipper. Nach ZUSAMMENSPIEL.md, 2.3 und 2.6:

- Linien zeigen, wer mit wem arbeitet. Fehlt ein Fahrzeug, steht es an der Linie, mit Knopf zum Kaufen
- Klick auf die Linie wechselt zwischen bevorzugt, erlaubt und gesperrt. Punkte laufen auf dem Weg, den das Spiel gerade nimmt, und ein Satz nennt den Grund
- Lager lassen sich per Regler füllen, damit man sieht, wann der Weg wechselt
- Die Reihenfolge steht in [VERFAHREN.md](VERFAHREN.md), Abschnitt 6

**Aussehen:** ruhig, klar, gut lesbar, deutsche Texte in ganzen Wörtern. Es geht um Ordnung, nicht um das endgültige Design. Keine fremden Symbole, Schriften oder Bilder.

**Abnahme:** im Browser bei 2560 × 1440 und 1920 × 1080 selbst durchklicken, jede Aufgabe in jeder Anordnung lösen, alle Einträge gegen BAUMENUE.md zählen. Am Ende `ERGEBNIS.md`, höchstens eine Seite, Mängel oben.

## O Baulabor, dritte Runde

**Ziel:** Es fühlt sich beim Bauen an wie in Cities: Skylines. Zuerst [BAUEN.md](BAUEN.md), Abschnitt 10 lesen, dann [R21](research/R21-baumodus.md) und [R22](research/R22-strassen.md). Wo R22 dem Abschnitt 10 widerspricht (W1, W18, W19), gilt Abschnitt 10. Ordner `labor/bauen/`, auf K aufbauen.

**Du darfst mutig sein.** Gute Ideen baust du ein, ohne zu fragen. Bedingungen: Die Grundregeln 1 bis 5 aus BAUEN.md halten, jede eigene Idee steht im ERGEBNIS und lässt sich einzeln abschalten. Die mit 💡 markierten Punkte sind Vorschläge von Claude, die du anpassen darfst.

**Reihenfolge.** Nach jedem Teil sichern und die startbare Fassung erneuern. Lieber Teil 1 bis 4 richtig gut als alles halb.

1. **Straßen ziehen**
   - Gerade (2 Klicks), Bogen (Anfang, Richtungspunkt, Ende), freie Kurve (jeder Klick baut weiter, glatt an das vorige Stück). Beim Bogen zeigt schon der zweite Klick die beiden Schenkel und den Winkel dazwischen.
   - Rechtsklick nimmt einen Klick zurück, erst danach beendet er das Werkzeug.
   - 💡 Schalter „parallel“ mit wählbarem Abstand, Straße nachträglich an Punkten verschieben, Pipette, Typ ändern durch Darüberziehen.
2. **Einrasten und Hilfslinien**
   - Kräftiges Einrasten auf 90, 45 und 15 Grad zur Straße, an der man beginnt, zum vorigen Stück, zum Kai und zu Lagerkanten. Ein sichtbarer Winkelbogen am Boden mit Zahl, dazu die Länge, beim Bogen der Halbmesser.
   - **An jeder Kreuzung in der Vorschau steht der Winkel,** bei 90 Grad deutlich anders als bei 89.
   - Hilfslinien: Verlängerung und Senkrechte vorhandener Straßen, Kai- und Lagerkanten, gleiche Flucht mit nahen Endpunkten. Rasterpunkte entlang der aktiven Linie in festen Schritten.
   - Eine kleine Leiste schaltet jede Hilfe einzeln. Am Anfang sind alle an, eine Taste setzt sie kurz aus.
   - **Der Fehler aus Etappe 5 darf nicht zurückkommen:** Liegt ein Ziel unter der Maus, bleibt es das Ziel. Die Winkelhilfe verschiebt den Punkt dann nur auf dieser Straße. Ist das Ende frei, darf sie es weiter bewegen, die Grenze von 3 m entfällt. Prüfung „Leuchten gleich Verbinden“ aus R22 mit mindestens 10.000 zufälligen Zügen.
3. **Ruhe auf dem Bildschirm**
   - Statt der Sätze ein kleines Symbol am Bauwerk. Der Satz erscheint beim Draufzeigen und in der Auswahl. Symbole überdecken sich nie, aus der Ferne werden sie zu einem mit Zahl.
   - Während man zieht, sieht man nur, was zum aktuellen Zug gehört.
   - 💡 Oben eine Zahl „4 Hinweise“, ein Klick springt von einem zum nächsten.
4. **Containerlager und Straße als eine Einheit**
   - Läuft eine Straße in eine Gasse, geht sie **ohne sichtbaren Bruch durch:** gleicher Belag, gleiche Randlinien, gleiche Mittelstriche, kein Trichter am Lagerrand. Verschiedene Breiten gleichen sich über eine längere Strecke auf der Straße aus. Eigener Boden liegt nur unter den Stellplätzen.
   - Dasselbe an Parkplätzen.
   - Beim Aufziehen rastet das Lager parallel zu Straße, Kai und Nachbarlager ein und zeigt Reihen und Stellplätze als Zahl. 💡 Nachträglich an den Kanten größer und kleiner ziehen, Reihen mit einer Taste um 90 Grad drehen, zwei Lager nebeneinander teilen sich eine Gasse.
5. **Krane:** Kreis nach BAUEN.md, Abschnitt 10. Gezählt werden nur andere Krane, der Ausleger schwenkt über Container und Halden hinweg. Gelb ist ein Hinweis und trägt nach dem Bau kein Schild, denn an einem Schiff arbeiten oft mehrere Krane.
6. **Kreuzungen aus der Mängelliste von K:** Münden zwei Arme spitz nebeneinander, bekommt der leere Asphalt eine Sperrfläche oder verschwindet. Einfahrten ohne Knick. Leons Bild mit vier Straßen auf engem Raum muss bestehen.
7. **Taste „Fehler merken“:** speichert Bild, Bauzustand, die letzten 200 Befehle und einen Satz von Leon in einen Ordner neben dem Programm. Ein Startbefehl lädt genau diesen Zustand.
8. 💡 **Wenn alles andere steht:** Containerlager als zwei Einträge, Reach Stacker und Portalhubwagen, mit den Maßen aus [ZUSAMMENSPIEL.md](ZUSAMMENSPIEL.md), 2.1. Boden und Straßenbelag aus der Look-Probe, denn die Abnutzung gefiel Leon besonders. Kleine Rückmeldung beim Setzen, zum Beispiel ein kurzes Einsinken.

**Mac-Fassung.** Leon ist ab dem 31.12. nur mit einem MacBook Air M4 unterwegs. Baue zusätzlich eine macOS-Fassung für Apple-Prozessoren, am besten in GitHub Actions auf einem macOS-Rechner, dort einmal starten lassen und als Artefakt ablegen. Rechnername und Pfade dürfen nicht darin stehen. Im ERGEBNIS steht Schritt für Schritt, wie Leon sie lädt und öffnet. Gelingt es nach drei Versuchen nicht, Ursache aufschreiben und weitermachen.

**Abnahme.** Richtigkeit allein genügt diesmal nicht:

- Alle Prüfungen aus K bleiben grün, null Nebenänderungen.
- **Zwölf Abläufe als Bildfolge,** aufgenommen mit echten Mausbewegungen, zum Beispiel: Querstraße genau rechtwinklig anschließen, 90-Grad-Bogen, S-Kurve am Kai entlang, parallele Straße, Lager an eine Straße setzen und die Straße hindurchziehen. Je Ablauf stehen Klicks und Dauer dabei.
- Zwei fremde Agenten ohne Code sehen die Bildfolgen und beantworten vor jedem Klick: Was passiert gleich? In welchem Winkel? Woran schließt es an? Können sie es nicht sagen, ist der Ablauf durchgefallen.
- Eine Seite `labor/bauen/ablaeufe.html` spielt die Folgen ab, damit Leon sie unterwegs im Browser ansehen kann.

## P Betriebskern

**Ziel:** Der Teil der nächsten Demo, der rechnet: Krane, Lager, Fahrzeuge und Wege arbeiten nach [ZUSAMMENSPIEL.md](ZUSAMMENSPIEL.md) und [VERFAHREN.md](VERFAHREN.md), Abschnitt 6. Noch keine Spielgrafik. Ordner `labor/betrieb/`. Vorher auch [FUNDAMENT.md](FUNDAMENT.md) lesen.

- **Reines C# ohne Godot,** ganze Zahlen, alles über Befehle, Prüfsummen, gleiche Ergebnisse unter Windows und Linux.
- **Fahren:** Verfahren 1 aus Auftrag H übernehmen (`labor/fahren/umbau/`), nicht neu erfinden.
- **Bauzustand:** Auftrag O baut gleichzeitig `labor/bauen/` um. Dort nur lesen, nichts ändern. Eine schmale Schnittstelle festlegen, die beschreibt, was der Betrieb vom Bauen wissen muss: Terminal, Straßen, Lager mit Gassen und Stellplätzen, Halden, Kranplätze, Parkplätze. Daran wird später das Baulabor angeschlossen.

**Umfang:**

1. Ein Mobilkran für Container und einer für Kies, Schiffe, Kunden-Lkw
2. Reach-Stacker-Lager mit Zugmaschinen, Portalhubwagen-Lager ohne
3. Halde in Reichweite, Halde weiter weg mit Muldenkipper, direkt in den Lkw des Kunden, Radlader für die Abfahrt
4. Wegwahl mit bevorzugt, erlaubt, gesperrt und einem Satz als Begründung
5. Fahrzeugbedarf: was fehlt, ab wann es gemeldet wird, empfohlene Zahl. Danach die gemessene Wartezeit des Krans. Prüfen, ob die Empfehlung im Betrieb stimmt
6. Lager räumen, ersetzen und abreißen: nur mit freiem Platz woanders. Dazu „Annahme stoppen“
7. Jede Wartezeit hat einen Grund, den man abfragen kann
8. Befehle für das Testwerkzeug aus ZUSAMMENSPIEL.md, Abschnitt 4

**Zum Ansehen:** eine HTML-Datei, die ohne Internet und Installation läuft und den Betrieb von oben abspielt. Klick auf ein Gerät zeigt Auftrag, Weg und Wartegrund, die Linien aus 2.3 sind zu sehen. Leon schaut sie unterwegs auf dem MacBook an.

**Abnahme:** Die vier Aufgaben aus ZUSAMMENSPIEL.md, Abschnitt 4 laufen als Szenarien durch. Dazu Härtefälle 1 bis 3 aus VERFAHREN.md, Abschnitt 7. 1.000 zufällige Häfen mit Umbauten: keine Ladung verschwindet, kein Zusammenstoß, niemand wartet ohne Grund, nichts bleibt für immer stehen. Zahlen kommen aus R02 und R19, geschätzte sind markiert.

## Q Modelle, dritte Runde

Vier Modelle im Aussehen aus Auftrag L. Eigener Ordner `labor/modelle-3/`. Werkzeuge, Bausteine und Materialien aus `labor/modelle/` übernehmen, dort aber nichts ändern. Standard und Dreieckszahlen in [MODELLE.md](MODELLE.md), Maße aus `labor/steckbriefe/`.

1. **Kipplastzug** (`kipplastzug-schuettgut.json`), der Lkw des Kunden für Kies. Die nächste Demo braucht ihn zuerst. Mulde kippt, Zugmaschine lenkt, mit und ohne Ladung
2. **Portalkran auf Reifen** (`portalkran-reifen.json`), Katze und Greifrahmen beweglich, Räder um 90 Grad drehbar
3. **Mehrzweckfrachter** (`mehrzweckfrachter.json`), zwei Bordkrane, Luken einzeln offen und zu
4. **Gabelstapler 3 t** (`gabelstapler-3t.json`) mit Fahrerplatz

Nach jedem Modell sichern. **Abnahme:** drei Stufen je Modell als GLB, Prüfskript aus I und L bestanden, Bilder bei Tag und Nacht mit 1,80 m großer Figur daneben. Ein zweiter Agent vergleicht sie mit Fotos des Vorbilds und nennt die drei größten Unterschiede, die behebst du. Fremde Fotos nicht ins Repo, keine Herstellernamen oder Zeichen am Modell.

## R Steckbriefe, dritte Runde

Regeln und Format wie in Auftrag M. Je Vorbild eine neue Datei in `labor/steckbriefe/`, nach jedem sichern.

1. **Bahnkran:** Der vorhandene Steckbrief hat nur sechs Werte. Ein anderes echtes Gerät suchen, zu dem es eine Maßzeichnung oder ein Datenblatt gibt, und als `bahnkran-2.json` anlegen
2. **Für die erste Version:** Getreidesilo, Tank mit Auffangwanne, Förderband mit Stützen und Übergabeturm, Lkw-Tor mit Spuren und Dach, Stückguthalle mit Ladetoren, Tankwagen-Füllstelle, Trichter am Kai, Umspannwerk, Lichtmast, Betriebshof mit Werkstatt, Flüssiggutanleger mit Ladearmen

Bei Anlagen und Gebäuden zusätzlich angeben: Grundfläche, freier Platz davor und daneben, wo Lkw oder Fahrzeuge anfahren, was sich bewegt, wovon es mehrere Größen gibt und was sich beim Wachsen wiederholt (zum Beispiel ein Hallenfeld). **Ein Steckbrief beschreibt eine einzige echte Anlage.** Gibt es keine Zahl, kommt sie in `fehlt`.

Ergebnis in `labor/steckbriefe/ERGEBNIS-3.md`, höchstens eine Seite, Lücken oben.

## S Belastungstest

**Zwei Starts. Teil 1 (Bauen) darf laufen, sobald Leon ihn startet. Teil 2 (Messen) erst mit einem eigenen Start.** Leon will den Test in den Tagen nach seiner Abfahrt laufen lassen und dabei auch ein Extremszenario sehen. Umfang der Stufen: 💬 Vorschlag (Claude), Stufe 4 nach Leons Zahlen.

**Frage:** Wie viel Hafen im Aussehen aus Auftrag L schafft der PC, und was kostet am meisten? Ordner `labor/last/`, Modelle, Licht und Wasser aus `labor/modelle/`.

| Stufe | Container | Fahrzeuge in Bewegung | Schiffe |
|---|---|---|---|
| 1 mittel | 10.000 | 300 | 10 |
| 2 groß | 50.000 | 1.000 | 25 |
| 3 sehr groß | 100.000 | 2.000 | 50 |
| 4 extrem | 100.000 | 5.000 | 100 |
| 5 Grenze | von Stufe 4 aus steigern, bis weniger als 30 Bilder je Sekunde übrig sind | | |

Container auf Schiffen zählen mit. Krane, Katzen und Wasser bewegen sich in jeder Stufe, das Wasser zusätzlich einmal mit hohen Wellen. Fahrzeuge fahren auf vorbereiteten Bahnen, es geht nur ums Zeichnen. Gemessen wird bei Tag, Abend und Nacht, je in Übersicht, mittlerer Höhe und am Boden.

**Zwei getrennte Teile:**

1. **Bauen** darf neben anderen Arbeiten laufen: die Szene für alle Stufen, die bewegten Dinge, das Messprogramm mit der Prüfung auf Ruhe und der Kameraflug. Zum Prüfen nur kurze Läufe, höchstens Stufe 2, keine Messwerte festhalten. Am Ende liegt alles so bereit, dass Teil 2 mit einem einzigen Befehl startet. Ein Bild des ganzen Hafens bei Tag und bei Nacht gehört ins ERGEBNIS.
2. **Messen** braucht den Rechner für sich allein. Leon startet es eigens. Voraussetzung: Alle Sitzungen für den Landwirtschafts-Simulator und alle anderen Aufträge dieses Projekts sind fertig. Vor der Messung zwei Minuten lang Auslastung von Prozessor und Grafikkarte prüfen. Ist der Rechner nicht ruhig, **nicht messen und keine fremden Programme beenden,** sondern melden, was läuft.

**Ergebnis:** Bilder je Sekunde und langsamste Bilder je Stufe, Bildspeicher, Anteil von Licht, Schatten, Wasser, Containern und Fahrzeugen. Daraus Grenzen für Dreiecke und Lampen und die drei wirksamsten Einsparungen. Dazu Bilder und ein kurzer Flug über den ganzen Hafen als Video, damit Leon ihn unterwegs sieht.

## Hinweis zur Auswertung

Die Rechenzeiten aus Auftrag B entstehen, während andere Aufträge auf demselben Rechner laufen. Vor einer Entscheidung noch einmal in Ruhe messen.
