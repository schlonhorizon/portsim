# Verfahren: Passt jede Fracht in dieselben Bausteine?

**Auftrag J, Stand 2026-12-30.** Geprüft wird [ZUSAMMENSPIEL.md](ZUSAMMENSPIEL.md) an allen Frachtarten, Grundlage sind R01 bis R24. Was dort als entschieden markiert ist, gilt hier. **Alles andere in diesem Dokument ist 💬 Vorschlag (Claude).** Die Seite für Leon steht am Ende, die Menüstruktur in [BAUMENUE.md](BAUMENUE.md).

## 1. Ergebnis

**Ja, alle 37 Ketten passen, wenn vier Bausteine etwas weiter gefasst werden.** Neue Bausteine braucht es nicht. Ohne die Ergänzungen scheitern Flüssiges, Neuwagen, Passagiere und jeder Export.

**Mängel und Lücken**

- Alles hier ist auf Papier durchgespielt, nichts im Spiel probiert.
- **Für vier Geräte fehlt eine belegte Leistung:** Reach Stacker und Leercontainerstapler je Kran, Schienenportalkran je Brücke, Mobilkran mit Containern im Betrieb. Auch die neue Suche nach Reach Stackern blieb leer. Dort stehen gesetzte Werte.
- Der Umlauf einer Zugmaschine (12 Minuten) ist ein Rechenbeispiel der Weltbank, keine Messung ([R19](research/R19-fuhrpark.md)).
- **Die Standardreihenfolge in 2.3 ist an einer Stelle mehrdeutig,** ausgerechnet bei den zwei Kieswegen der nächsten Demo (Abschnitt 6).

## 2. Die vier Bausteine, weiter gefasst

| Baustein | Bisher | Reicht nicht bei | Kleinste Ergänzung |
|---|---|---|---|
| **Gerät am Kai** | ein Kran, den der Spieler baut | Tanker pumpen selbst, Autotransporter bringen ihre Rampe mit, Selbstentlader ihren Ausleger, Frachter ihre Bordkrane | **Das Gerät darf zum Schiff gehören.** Dann beginnt die Linie am Schiff, und nichts wird vermisst |
| **Weg** | direkt oder per Fahrzeug | Rohr und Band sind gebaut, Neuwagen und Fahrgäste bewegen sich selbst | **Vier Wegarten:** direkt, Fahrzeug, Leitung (Band, Rohr), bewegt sich selbst. Die Art bestimmt, was fehlen kann: nichts, Fahrzeuge, ein Bauwerk, Fahrer |
| **Lager** | ein Ort mit Platz | Sorten dürfen sich nicht mischen, Getreide muss trocken liegen, Tanks sind reserviert, Schwerlast braucht starken Boden | **Eine Prüfung vor dem Weg: „Darf es dorthin?“** Dazu hat jedes Lager eine Kaiseite und eine Landseite für die Übergabe |
| **Abfahrt** | Lkw | Züge, Binnenschiffe, andere Seeschiffe, Pipelines, Betriebe nebenan | **Abfahrt ist alles, was die Ladung übernimmt.** Jede Kette läuft auch rückwärts, die Linie bekommt einen Pfeil |

Zwei Fälle liegen quer dazu:

- **Bearbeiten.** Packhalle, Schredder und Betriebe sind Lager, bei denen hinten etwas anderes herauskommt als vorn hineingeht. Das KONZEPT sieht das als Verarbeitung vor (Abschnitt 4). In den Linien ist es ein Lager mit mehreren Ausgängen.
- **Mehrere Ketten an einem Schiff.** Fähre, Kreuzfahrt und Schiffe mit Containern und Autos zugleich (Con-Ro) haben zwei bis drei zugleich. Am Schiff steht dann eine Zeile je Kette, und die langsamste bestimmt die Abfahrt.

## 3. Alle Ketten

Lesehilfe: „M3“ ist ein Meilenstein, „Skill 2“ eine Technik mit ihren Punkten. **Lkw** gehören immer Kunden, **Muldenkipper** dem Spieler. TEU zählt Container in 20-Fuß-Längen. Zahlen folgen in Abschnitt 5.

### 3.1 Container

| Nr. | Gerät am Kai | Weg | Lager | Abfahrt | frei ab |
|---|---|---|---|---|---|
| 1 | Mobilkran | Zugmaschine | Reach-Stacker-Lager | Lkw in der Gasse | Start |
| 2 | Mobilkran oder Brücke, stellt auf den Boden | Portalhubwagen | Portalhubwagen-Lager | Lkw an festen Plätzen | Skill 1 |
| 3 | Containerbrücke | Zugmaschine | Portalkran-Lager, Reifen oder Schienen | Lkw in der Ladespur | Skill 1 + 2 |
| 4 | Containerbrücke | fahrerlos oder Portalhubwagen | automatisches Lager, später Hochregal | Lkw am landseitigen Ende | Skill 4, 8 |
| 5 | wie 1 bis 4 | dazu Zugmaschine zum Gleis | jedes | Zug, mit Bahnkran oder Reach Stacker | M3 |
| 6 | wie 1 bis 4 | wie dort | jedes | anderes Schiff, auch Binnenschiff | wie dort |
| 7 | – | Zugmaschine | Leercontainerlager oder Packhalle | Lkw, Schiff | M2, M3 |

- **Wahl und Folge:** Gewählt wird das Lager, daraus folgt fast alles. Portalhubwagen sparen die Zugmaschinen, brauchen aber Platz und passen mit 12,5 bis 15,7 m Höhe unter keine Brücke. Portalkrane lagern dichter und brauchen beides, Kran und Zugmaschinen.
- **Beim Bauen zu sehen:** TEU, nötige Fahrzeuge, die Seite, an der Lkw halten, und welche Schiffe der Kran erreicht (Reihen).
- **Umrüsten:** 1 → 2 → 3 → 4 durch Darüberbauen (Härtefall 1). Der Kran bleibt stehen, das automatische Lager braucht aber eine Containerbrücke.
- **Zurück:** dieselbe Linie rückwärts. Exportcontainer kommen Tage vorher und belegen Platz, bevor das Schiff da ist.

### 3.2 Trockenes Schüttgut

| Nr. | Gerät am Kai | Weg | Lager | Abfahrt | frei ab |
|---|---|---|---|---|---|
| 8 | Mobilkran mit Greifer | direkt | Halde in Reichweite | Radlader füllt Lkw oder Waggon | Start |
| 9 | Mobilkran mit Greifer | Muldenkipper, oder Trichter und Band | Halde weiter weg | wie 8 | Start |
| 10 | Mobilkran mit Greifer, Trichter hilft | direkt | – | Lkw oder Binnenschiff | Start |
| 11 | Schneckenentlader, Getreideheber oder geschlossener Entlader | Band | Silo oder Halle | Lkw oder Zug darunter | M3, Skill 1 |
| 12 | Greiferbrücke | Band | Halde mit Kombigerät | Zugbelader, Binnenschiff | M6, Skill 2 |
| 13 | **Schiff:** Selbstentlader mit Ausleger | direkt | Halde am Kai | wie 8 | Start |
| 14 | **Schiff:** Zement mit Druckluft | Rohr | Silo | Silozug | M3 |
| 15 | Schiffsbelader (Export) | Band | Halde, Halle oder Silo | kommt per Zugentlader, Lkw oder Binnenschiff | M4 |

- **Wahl und Folge:** die Lage der Halde. In Reichweite braucht sie nur einen Radlader. Weiter weg kostet sie Kipper oder ein Band. Ohne Halde bestimmen die Lkw, wie lange das Schiff liegt.
- **Beim Bauen zu sehen:** der Reichweitenkreis und an der Halde „direkt“ oder „per Kipper, 140 m“. Bei Getreide: „muss trocken liegen“. Bei 13 zeigt das Schiff, wie weit sein Ausleger reicht (66 bis 80 m).
- **Umrüsten:** Zu einer Halde kann später ein Band kommen, die Kipper werden dann frei. Halde mit Radlader → Halde mit Kombigerät ist wieder Darüberbauen.
- **Achtung, 15:** Ein Kombigerät (ein großes Gerät auf Schienen, das Halden auf- und abbaut) lagert ein oder aus, nie beides. Schiff und Zug zugleich brauchen zwei ([R03](research/R03-trockenes-schuettgut.md)).

### 3.3 Flüssiges und Gas

| Nr. | Gerät am Kai | Weg | Lager | Abfahrt | frei ab |
|---|---|---|---|---|---|
| 16 | **Schiff:** Tankerpumpe am Ladearm | Rohr | Tank | Tankwagen-Füllstelle | M2 |
| 17 | wie 16 | Rohr | Tank | Kesselwagenzug | Skill 2 |
| 18 | wie 16 | Rohr | Tank | Pipeline zum Kartenrand oder Betrieb | M2, M4 |
| 19 | wie 16 | Rohr | Tank | Binnentanker, Bunkerschiff | M2 |
| 20 | Pumpenhaus an Land (Export) | Rohr | Tank | kommt per Rohr, Zug oder Schiff | M2 |
| 21 | **Schiff:** Gastanker an schwimmendem Terminal | Schiff zu Schiff, dann Rohr | das festliegende Schiff | Pipeline | Skill 4 |

- **Wahl und Folge:** Tankgröße, Rohrstärke, Abfahrt. **Fahrzeuge kauft der Spieler hier nie.** Es fehlt ein Rohr oder ein freier Tank, nie ein Gerät.
- **Beim Bauen zu sehen:** ob ein Rohr Anleger und Tank wirklich verbindet, welche Sorte darin fließt, m³/h und der Abstandskreis (Gas 200 m, Ammoniak 500 m).
- **Umrüsten:** Molchleitung (ein Rohr für mehrere Sorten) und zweite Tankwand sind Ausbauten. Ein Tank wechselt die Sorte erst leer und gereinigt.
- **Der Engpass sitzt hinten:** 50.000 m³ sind 1.390 Tankwagen oder 16 Binnenschiffe ([R06](research/R06-fluessiggut-und-gas.md)).

### 3.4 Autos und rollende Ladung

| Nr. | Gerät am Kai | Weg | Lager | Abfahrt | frei ab |
|---|---|---|---|---|---|
| 22 | **Schiff:** eigene Rampe | Neuwagen fahren selbst, Fahrer nötig | Autohof, Parkregal, Autolager | Autotransporter, Autozug über Kopframpe | M4 |
| 23 | Fährrampe | RoRo-Zugmaschine | Aufliegerplatz | Kunden-Zugmaschine, Zug | M3 |
| 24 | Fährrampe | Lkw und Pkw fahren selbst | Aufstellspuren, nur vor der Abfahrt | Straße | M3 |
| 25 | **Schiff:** eigene Rampe | RoRo-Zugmaschine mit Rolltrailer | Freilager oder Halle | Lkw | M3 |
| 26 | Fährrampe mit Gleis | Rangierlok | Gleisgruppe | Zug | Großprojekt |

- **Wahl und Folge:** Entfernung des Lagers gegen Zahl der Fahrer. Bei 22 darf der Autohof weit weg liegen, es kostet nur Leute. Ein Parkregal ist ein Haus mit mehreren Ebenen.
- **Beim Bauen zu sehen:** freie 40 × 40 m am Heck des Schiffs, dort darf kein Kran stehen. Am Autohof die Fahrzeit zum Schiff.
- **Umrüsten:** zweite Rampenebene als Ausbau, Parkregal neben den Autohof, automatisches Autolager neu.
- **Zurück:** Neuwagen kommen per Lkw oder Zug, sammeln sich Tage vorher und fahren am Stück an Bord. Auflieger stehen vor der Fähre bereit. Leere Rolltrailer (flache Rollwagen) müssen wieder mit.

### 3.5 Stückgut

| Nr. | Gerät am Kai | Weg | Lager | Abfahrt | frei ab |
|---|---|---|---|---|---|
| 27 | Mobilkran, Schienendrehkran oder **Bordkran** | Stapler, weit weg Zugmaschine | Stückguthalle, Kühlhalle ab M4 | Lkw am Ladetor, Bahn | Start |
| 28 | wie 27 | Schwerlaststapler | Freilager: Stahl, Holz, Maschinen | Lkw, Bahn | Start |
| 29 | wie 27 | direkt | – | Lkw, Waggon oder Binnenschiff | Start |
| 30 | Hallenkran in der Halle über dem Liegeplatz | direkt | Halle ohne Stapler | Lkw, Bahn | je Skill 4 |

- **Wahl und Folge:** Die Ware bestimmt, ob Halle oder Freilager. Das Geschirr am Haken bestimmt das Tempo (Papier 35 oder 200 t/h, [R08](research/R08-stueckgut-schwerlast-schrott.md)), es wechselt von selbst.
- **Beim Bauen zu sehen:** an Halle und Freilager, welche Ware hineindarf. Bei nässeempfindlicher Ware „wartet bei Regen“.
- **Umrüsten:** Hallenkran als Ausbau. Halle → Halle ohne Stapler durch Darüberbauen.
- **Zurück:** Papier und Stahl kommen per Lkw oder Bahn und warten in der Halle auf das Schiff.

### 3.6 Schwerlast

| Nr. | Gerät am Kai | Weg | Lager | Abfahrt | frei ab |
|---|---|---|---|---|---|
| 31 | Mobilkran bis 154 t oder gemieteter Schwimmkran | direkt | – | Schwertransport, Binnenschiff | Start |
| 32 | wie 31, oder das Stück rollt von Bord | Schwerlastmodul, gemietet oder gekauft | verstärktes Freilager | wie 31. Für Windkraft: Errichterschiff | M4 |

- **Wahl und Folge:** mieten oder kaufen, direkt weiter oder zwischenlagern. Hier ist die Reihenfolge umgekehrt: Zuerst muss die Abfahrt stehen, dann kommt das Stück.
- **Beim Bauen zu sehen:** Tragkraft am Kran je Entfernung und die Prüfung des Wegs: Länge, Breite, Höhe, Gewicht. Die engste Stelle wird markiert.
- **Umrüsten:** Ein Freilager wird verstärkt, dafür muss es leer sein.
- **Zurück:** dieselbe Kette. Beim Export wartet das Stück am Kai auf das Schiff.
- **Lücke im Entwurf:** Geräte auf Zeit gibt es bisher nicht. Kleinste Ergänzung: Am fehlenden Glied steht neben „kaufen“ auch **„mieten“.**

### 3.7 Schrott

| Nr. | Gerät am Kai | Weg | Lager | Abfahrt | frei ab |
|---|---|---|---|---|---|
| 33 | Mobilkran oder Umschlagbagger mit Greifer oder Magnet (Export) | direkt, sonst Muldenkipper | Schrottplatz am Kai | kommt per Lkw, Bahn, Binnenschiff | M4 |
| 34 | wie 33 | wie 33 | Schrottplatz mit Schredder, mehrere Sorten | wie 33 | Skill 4 |

- **Wahl und Folge:** Liegt der Platz in Reichweite, braucht das Schiff kein Fahrzeug. Der Schredder macht aus einer Sorte drei, jede will einen eigenen Haufen.
- **Beim Bauen zu sehen:** Reichweite vom Schiff bis zum Haufen, Sorte je Haufen, Abstand zu Neuwagen und Fahrgästen.
- **Umrüsten:** Der Schredder kommt neben den Platz, der Betrieb läuft weiter.
- **Besonderheit:** Das Lager füllt sich über Tage und lädt dann in einem Zug. Die Meldung am Haufen heißt deshalb „12.000 von 20.000 t für das nächste Schiff“. Import (Schrott fürs Stahlwerk) läuft rückwärts.

### 3.8 Passagiere

| Nr. | Gerät am Kai | Weg | Lager | Abfahrt | frei ab |
|---|---|---|---|---|---|
| 35 | Gangway, später Fahrgastbrücke | gehen selbst, sonst Terminalbus | Passagierterminal als Wartebereich | Bus, Taxi, Pkw. Beim Zwischenhalt warten die Busse | M4 |
| 36 | **Schiff:** Seitenpforte | Stapler | Terminal: Koffer und Proviant | Lkw, Gäste | M4 |
| 37 | Schwimmsteg | gehen selbst | – | Bus, zu Fuß | Start |

- **Wahl und Folge:** Größe des Terminals, Busplätze und Parkhaus. Ein Kreuzfahrtschiff braucht immer 35 **und** 36.
- **Beim Bauen zu sehen:** Gäste je Stunde, Busplätze (4 je 1.000 Gäste) und wo das Schiff liegen muss, wenn eine Fahrgastbrücke steht.
- **Umrüsten:** Fahrgastbrücke und zweite Ebene sind Ausbauten. An freien Tagen nutzt Fracht denselben Kai.
- **Zurück:** Am Wechseltag gehen erst alle von Bord, dann die neuen an Bord. Beim Zwischenhalt kommen dieselben Gäste bis zu einer festen Uhrzeit wieder.

### 3.9 Was überall gilt

- **Feste Punkte ziehen das Schiff an.** Ladearm, Fahrgastbrücke, Fährrampe und Landstrom legen fest, wo es liegt. Der Kai bleibt frei wie entschieden, nur dieses Schiff richtet sich danach. Beim Setzen zeigt ein Schiffsumriss die Lage.
- **Anfang ohne Technik:** Elf der 37 Ketten gehen ab Start: 1, 6, 8, 9, 10, 13, 27, 28, 29, 31 und 37. Mit dem ersten Skillpunkt folgt Kette 2, mit M2 kommen Leercontainer und Tanks, mit M3 die Bahn.

## 4. Wann meldet das Spiel etwas?

Die Regel aus 2.6 stimmt („sobald ein Glied fehlt, vorher nicht“), sie sagt aber nicht genau, wann ein Glied fehlt. **💬 Genauer: Ein Glied fehlt, sobald seine beiden Enden stehen.** Lagergeräte haben nur ein Ende, das Lager.

| Du hast gebaut | Meldung | Steht wo |
|---|---|---|
| Kai und Kran | „Kein Ziel in der Nähe“, als Hinweis und nicht als Fehler | am Kran |
| ein Lager mit eigenem Gerät | „Braucht Reach Stacker“ (Portalhubwagen, Radlader, Stapler, Umschlagbagger). **Die Zahl kommt erst mit dem Kran,** vorher ist sie nicht zu berechnen | am Lager |
| Kran und Containerlager, egal wie nah | „Braucht Zugmaschinen, 0 von 4“, am Lager jetzt „0 von 3“. Bei Portalhubwagen nur die Zeile am Lager | an der Linie |
| Kran und Halde oder Schrottplatz in Reichweite | nichts, die Linie sagt „direkt“ | – |
| Kran und Halde außer Reichweite | „Braucht Muldenkipper oder Förderband“ | an der Linie |
| Kran und Halle oder Freilager | „Braucht Stapler, 0 von 4“ | an der Linie |
| Fährrampe und Aufliegerplatz | „Braucht RoRo-Zugmaschinen, 0 von 4“ | an der Linie |
| Passagierterminal und Kai | „Braucht Gangway“ und „Braucht Stapler für Koffer“ | an der Linie |
| nichts, aber ein Schwerlastauftrag ist angenommen | „Braucht 2 Schwerlastmodule: mieten oder kaufen“ | am Auftrag |
| ein Lager ohne Straße, Gleis oder Kai dahinter | „Die Ladung kommt nicht weg“ | an der Landseite |
| Anleger und Tank ohne Rohr | „Kein Rohr zwischen Anleger 1 und Tank 2“ | an der Linie, gestrichelt |
| Autohof und Kai mit Platz am Heck | „Braucht Fahrer, 0 von 40“ | an der Linie |
| etwas, das nur Kunden bringen (Lkw, Busse, Züge) | nie „fehlt“, sondern „braucht 16 Lkw je Stunde“ | an der Abfahrt |

**Vier Zeitpunkte, eine Zahl:** Karte im Baumenü (grob), Vorschau beim Setzen (mit echter Entfernung), Schild nach dem Setzen, im Betrieb die gemessene Wartezeit. Nach dem dritten Schiff ersetzt die Messung die Schätzung.

## 5. Fahrzeugbedarf

### 5.1 Eine Formel für alle

> **Fahrzeuge = Fahrten je Stunde × Umlauf in Minuten ÷ 60,** am Ende aufgerundet. Ab einem Bedarf von 5 kommen vor dem Runden 15 % Reserve für die Werkstatt dazu (Satz aus R19, Schwelle gesetzt).

Umlauf = fester Teil (Aufnehmen, Absetzen, Warten) + Fahrzeit hin und zurück. **Für die Landseite rechnet man die halbe Kranleistung dazu,** denn was der Kran bringt, muss über den Tag wieder hinaus, und Krane arbeiten sinnvoll nur rund die halbe Zeit (R19).

### 5.2 Faustregeln je Kette

| Ketten | Was fehlen kann | Regel | Beispiel | Beleg |
|---|---|---|---|---|
| 1, 3, 5 bis 7 | Zugmaschine | Umlauf 10 min + 0,45 min je 100 m Weg | Mobilkran 20/h, 140 m: **4.** Brücke 25/h, 500 m: **6** | Weltbank: 6 bei 30/h und 12 min. Simulation: mit 5 wartet die Brücke 11 bis 20 % der Zeit, 10 sind gut |
| 1 | Reach Stacker | (Kran + Abholung × 1,5) ÷ 12 je Stunde | Mobilkran 20/h, Abholung 10/h: 2,9, also **3** | **12/h gesetzt.** Das 1,5 heißt: je Abholung ein halber Hub fürs Umstapeln, ebenfalls gesetzt |
| 2 | Portalhubwagen | Umlauf 7 min + 0,45 min je 100 m, für Kran **und** Abholung | Brücke, 200 m: 4,9, also **5.** Mobilkran: 4 | die 7 min sind aus 3 bis 3,5 je Brücke (nur Kranseite) zurückgerechnet. Gegenprobe: Bremerhaven besitzt 5,7 je Brücke, die Regel ergibt mit Reserve 5,7. Umstapeln steckt schon in den 7 min |
| 3 | weitere Portalkrane | (Kran + Abholung × 1,5) ÷ 18 | Brücke: 2,4, also **3** | 18/h ist ein Spielwert. R19: 2,5 bis 4 je Brücke |
| 4 | fahrerlose Fahrzeuge | Umlauf 15 min | Brücke: 6,3, also **7** | 15 min aus dem Bestand in Altenwerder zurückgerechnet (5,7 bis 6,8 je Brücke), Reserve steckt darin |
| 5 | Bahnkran, Rangierlok | 20 Container/h je Kran | Zug mit 140 Bewegungen: 7 h, zwei Krane 3,5 h | gut. **Loks: keine Regel gefunden** |
| 7 | Leercontainerstapler | wie Reach Stacker | – | **gesetzt** |
| 8, 9, 13, 11 mit Halle | Radlader | 1 je angefangene 350 t/h Abfahrt | Kran 400 t/h, Abfahrt 200 t/h: **1** | abgeleitet, siehe unten |
| 33, 34 | Umschlagbagger oder Mobilkran mit Greifer | 1 am Schiff, 1 am Platz zum Abladen und Sortieren | Schiff mit 200 t/h: **2** | gesetzt |
| 9, dazu 33 und 34 außer Reichweite | Muldenkipper, 30 t | Umlauf 8 min + 0,35 min je 100 m | 400 t/h, 500 m: 2,2, also **3** | 8 min gesetzt. R19: 2 bis 3 bei angenommenen 10 min |
| 10, 29 | nichts, Kunden-Lkw | Kranleistung ÷ 25 t | 16 Lkw/h. Eine Torspur schafft 30 | Tor: 2 min, eine Quelle |
| 22 | Fahrer, Kleinbusse | Umlauf 13 min + 4,8 min je km Weg. Ein Bus je 8 Fahrer | 40 Fahrer und 5 Busse schaffen bei 1,5 km rund **120 Autos/h.** Ohne Reserve | 13 min in R07 so gewählt, dass belegte 3 bis 4 Autos je Fahrer herauskommen. Busse gesetzt, echt sind es mehr |
| 23, 25 | RoRo-Zugmaschine | 7 Auflieger je Stunde und Zugmaschine | 28 Auflieger in 1 h: **4** | R07 |
| 27, 28 | Stapler | Tonnen je Stunde ÷ Tonnen je Fahrt ÷ 6 | Säcke 4, Stahlrollen 2, Obst 6 bis 7 | R08, Runde mit 10 min **angenommen** |
| 32 | Schwerlastmodul | Gewicht ÷ 26 t je Achslinie, 6 Linien je Modul | 300 t: **2** | R19 |
| 36 | Stapler für Koffer und Proviant | höchstens 60 Paletten je Stunde ans Schiff | rund **5** | abgeleitet aus R09 |
| 11 mit Silo, 12, 14 bis 21, 24, 26, 30, 31, 35, 37 | keine Fahrzeuge für den Weg, höchstens Miete, Lok oder Terminalbus | – | – | – |

**Radlader (neu gesucht):** Ein Hersteller nennt [27 bis 33 Sekunden je Spiel und 50 Arbeitsminuten je Stunde](https://www.cat.com/en_US/articles/for-owners/how-to-calculate-cat-wheel-loader-productivity.html). Mit 9 t je Schaufel braucht ein Lkw drei Schaufeln, also 1,5 Minuten, dazu 2 Minuten Platzwechsel (gesetzt). Das ergibt rund 350 t/h (Ableitung).

**Schlepper** folgen aus der Schiffslänge: bis 100 m keiner, bis 130 m einer, bis 270 m zwei, darüber drei ([R12](research/R12-wasser-und-hafenbau.md)). Fehlen eigene, kommen gemietete.

### 5.3 Die Regeln aus 2.6 geprüft

| Zeile in 2.6 | Urteil |
|---|---|
| leeres Terminal: nichts | stimmt |
| Reach-Stacker-Lager: „Braucht Reach Stacker“ | stimmt |
| dazu ein Kran: „Braucht Zugmaschinen“ | stimmt. Reach Stacker könnten kurze Wege selbst fahren. 💬 Weglassen, sonst weiß niemand mehr, wer den Weg macht |
| Portalhubwagen-Lager | stimmt. „Etwa 3 je Kran“ gilt nur für die Kranseite, **mit Lkw sind es 4 bis 5** |
| Portalkran-Lager: nur Zugmaschinen | **zu wenig.** Der erste Kran ist im Preis, an einer Brücke braucht es rund drei: „Lagerkran 1 von 3“ |
| Beispiel „Reach Stacker 0 von 2, Zugmaschinen 0 von 4“ | Zugmaschinen stimmen. **Reach Stacker eher 3,** mit 2 bleibt die Abholung liegen |
| fehlt ganz | automatisches Lager, Halde, Hallen, Autohof, Rohre und die Abfahrt |

**Wichtig fürs Gefühl:** Unter 500 m ändert der Weg fast nichts, weil 10 der 12 Minuten Warten und Umladen sind. Bei 1,5 km sind es am Mobilkran 7 statt 4 Zugmaschinen. Die Zahl darf beim Verschieben also nicht dauernd springen.

## 6. Welcher Weg wird genommen?

Die Reihenfolge aus 2.3: erst direkt in ein wartendes Fahrzeug, dann ins nächste Lager mit Platz, dann in ein weiter entferntes.

| Fracht | Passt sie? | Was stattdessen gilt | Wo der Spieler eingreift |
|---|---|---|---|
| **Container** | Stufe 1 nicht | vorerst immer ins Lager (Leon). Ziel nach Art: Kühl zum Strom, leer ins Leerlager, sonst das nächste | Lager für eine Reederei oder für Export bevorzugen |
| **Kies, Kohle** | ja, mit Klarstellung unten | nur Lager mit derselben Sorte oder leere | Halde 2 bevorzugen, damit Halde 1 für das nächste Schiff frei bleibt |
| **Getreide, Zement** | Stufe 1 nur mit Verladestelle | nur trockene Lager, nur entlang gebauter Bänder | Sorte je Silo |
| **Flüssiges, Gas** | **nein** | reservierter Tank derselben Sorte, in den die ganze Ladung passt. Entfernung ist egal | Tank zuweisen oder vermieten |
| **Neuwagen** | **nein** | Platz nach Weiterreise. Autos mit frühem Zug nah an die Kopframpe | selten |
| **Fähre** | Stufe 1 ist die Regel | was fährt, fährt weiter. Nur Auflieger werden abgestellt | nie |
| **Stückgut** | ja | vorher prüfen: trocken, kühl, Gewicht | Kunden mit direkter Abholung |
| **Schwerlast** | ja, Stufe 1 fast immer | Kran wartet auf das Fahrzeug, nicht umgekehrt | Termin und Weg wählen |
| **Schrott** | rückwärts | Haufen mit derselben Sorte, nächster zum Kai | Haufen einem Schiff zuweisen |
| **Passagiere** | nein | jede Gruppe hat ihr eigenes Ziel | nie |

**💬 Eine Reihenfolge für alles:**

1. **Darf es dorthin?** Sorte, trocken, Strom, Traglast, Reservierung, Abstand.
2. **Gesperrte Linien fallen weg, bevorzugte kommen nach vorn.**
3. **Direkt in die Abfahrt,** wenn die Frachtart es erlaubt und das Fahrzeug eines Kunden schon wartet.
4. **Das Lager mit dem kürzesten Weg,** in Reichweite vor jedem Fahrzeugweg.
5. **Das nächste mit Platz.** Sonst wartet der Kran, und die Linie sagt, worauf.

**Klarstellung für die Demo:** „Wartendes Fahrzeug“ darf nur ein **Kunden-Lkw** sein. Der eigene Muldenkipper wird weiter beladen, aber erst, wenn Halde 2 an der Reihe ist. Hätte auch er Vorrang, verlöre die Halde in Reichweite gegen die Halde weiter hinten, sobald einer bereitsteht. Niemand könnte dann vorhersagen, welchen Weg das Spiel nimmt.

**Zu sehen:** Die gerade benutzte Linie ist durchgezogen, mögliche sind dünn, gesperrte gestrichelt mit Zeichen. Ein Satz am Kran nennt den Grund: „Halde 1 ist voll, deshalb Halde 2“.

## 7. Fünf Härtefälle

**1. Ein Reach-Stacker-Lager im Betrieb auf Portalhubwagen umrüsten.** Der Spieler zieht das neue Lager über das alte, die Vorschau zeigt „Ersetzen“ mit Preis.

- *Ablauf:* Das Lager nimmt nichts Neues mehr an. Vorhandenes fährt normal ab oder zieht in ein anderes Lager mit Platz um. Ist es leer, wechselt das Muster, Umriss und Name bleiben. In der Demo war ein ganzes Terminal nach 20 Stunden leer ([STAND.md](STAND.md)). Bleiben Container später drei bis fünf Tage wie in echt (R02), dauert es ohne zweites Lager entsprechend länger.
- *Problem 1:* Ist es das einzige Lager, haben Schiffe kein Ziel. Die Vorschau muss das vorher sagen: „Kein Platz für Container, voraussichtlich bis Donnerstag.“
- *Problem 2:* Beide Fahrzeugarten werden gleichzeitig gebraucht. „Braucht Portalhubwagen, 0 von 4“ erscheint schon beim Vormerken. Überzählige Reach Stacker meldet das Spiel erst nach dem Wechsel.
- *Problem 3:* Quert ein Band oder eine Brücke den Weg, kommt der Portalhubwagen nicht durch. Das gehört in dieselbe Vorschau.
- *Urteil:* **Der Entwurf trägt.** Wer nicht schließen will, macht das alte Lager kleiner und baut das neue daneben, wie am Burchardkai. Dafür braucht es nichts Neues.

**2. Zwei Krane, eine gemeinsame Halde.** Zwei Mobilkrane löschen zwei Schiffe, die Halde liegt in beiden Kreisen.

- *Ablauf:* Zwei Linien, beide „direkt“. Zusammen kommen 800 t/h an, ein Radlader schafft 350 t/h hinaus. Die Halde wächst also, solange beide arbeiten.
- *Problem 1:* Beide rechnen mit demselben Platz. Jedes Schiff **reserviert** deshalb beim Anlegen die Menge, die es bringt. Reicht der Rest nicht, sagt es das zweite Schiff sofort und nicht erst, wenn die Halde voll ist.
- *Problem 2:* Das zweite Schiff bringt Kohle statt Kies. Dann bleibt seine Linie grau: „Halde 1 ist Kies“.
- *Problem 3:* Die Ausleger überschneiden sich. Der Kreis ist gelb wie entschieden, im Betrieb wartet einer, bis der andere weggeschwenkt hat.
- *Urteil:* **Trägt mit Reservierung.** Eine Halde gehört keinem Kran, sie hat Linien.

**3. Radlader kreuzen den Straßenverkehr.** Zwischen Halde und Ladeplatz liegt die Terminalstraße.

- *Rechnung:* 200 t/h sind 22 Schaufeln und 44 Querungen je Stunde. Jede sperrt die Straße rund 8 Sekunden (17 m bei 20 km/h, dazu Abstand), zusammen 10 % der Zeit. Trägt der Radlader die volle Kranleistung hinüber, sind es 20 %, und bei dichtem Verkehr staut es sich.
- *Ablauf:* Im Terminal hat das Gerät Vorfahrt ([R22](research/R22-strassen.md), Abschnitt 9). **Außerhalb der Terminalfläche fährt es nicht.** Eine Halde jenseits der öffentlichen Straße braucht Kipper oder ein Band darüber.
- *Zu sehen:* Beim Setzen erscheint der Ladeplatz auf der Seite, an der die Straße liegt. Muss der Radlader queren, steht dort „quert Straße 3, etwa 44-mal je Stunde“.
- *Urteil:* **Trägt mit einer Regel:** Der Lkw kommt zur Halde, nicht der Radlader zum Lkw.

**4. Zwei Tanker, zwei Sorten, ein Rohr.** Tanker A bringt 50.000 m³ Diesel, im Tank sind 30.000 frei. Tanker B will Benzin durch dasselbe Rohr pumpen.

- *Nach 2.3* flösse der Rest des Diesels in das nächste Lager mit Platz, womöglich den Benzintank. **Hier scheitert die alte Reihenfolge.**
- *Mit der neuen:* A darf erst löschen, wenn die ganze Ladung passt, das steht schon in der Anfrage. B wartet, solange das Rohr Diesel führt. Die Linie nennt drei Auswege: zweites Rohr, Molchleitung, warten.
- *Urteil:* **Trägt nur mit „Darf es dorthin?“** Ohne Kran und Fahrzeug bleiben trotzdem Linie, Meldung und Schalter gleich.

**5. Kreuzfahrt am Containerkai.** 3.000 Gäste wechseln, dazu 4.500 Koffer und 240 Paletten Proviant.

- *Ablauf:* Am Schiff stehen drei Zeilen: Gäste, Koffer, Proviant. Allein der Proviant dauert bei höchstens 60 Paletten je Stunde vier Stunden. Die langsamste Zeile bestimmt die Abfahrt.
- *Problem 1:* Eine Fahrgastbrücke legt das Schiff fest. Steht dort ein Mobilkran, fährt er zur Seite. Eine Containerbrücke auf derselben Bahn fährt nur, soweit die Schiene reicht.
- *Problem 2:* Zwölf Busse gleichzeitig, danach nichts. Busse sind Kunden, also meldet das Spiel fehlende **Plätze,** nicht fehlende Busse.
- *Urteil:* **Trägt mit mehreren Ketten je Schiff.** Koffer und Proviant sind normales Stückgut.

## 8. Änderungsvorschläge für ZUSAMMENSPIEL.md

ZUSAMMENSPIEL.md ist unverändert. Alles hier ist 💬 und wartet auf Leon.

| Nr. | Stelle | Vorschlag |
|---|---|---|
| 1 | Titel von 2, Schluss von 3 | Dort steht „fünf Bausteine“, der Abschnitt hat aber sechs Punkte und die Kette vier Spalten. Klarer: **vier Bausteine** (Gerät am Kai, Weg, Lager, Abfahrt), und 2.1 bis 2.6 sind **Regeln** |
| 2 | 2.1 | Gilt für alle Lager, nicht nur Container: Halde mit Radlader oder Kombigerät, Halle mit oder ohne Stapler |
| 3 | 2.1, Portalkran | zwei Einträge, auf Reifen und auf Schienen. Der eine wechselt den Block, der andere reicht übers Gleis |
| 4 | 2.2 | Das Gerät darf zum Schiff gehören. Dann zeigt das Schiff beim Anlegen die Reichweite |
| 5 | 2.3 | die Reihenfolge aus Abschnitt 6, mit „Kunden-Fahrzeug“ statt „wartendes Fahrzeug“ |
| 6 | 2.3 | Linien haben Pfeile, eine Wegart und nennen im Betrieb den Grund |
| 7 | 2.3 | Schiffe reservieren beim Anlegen den Platz, den sie brauchen |
| 8 | 2.4 | Jedes Lager zeigt seine Kaiseite und seine Landseite. Leitungen haben ebenso sichtbare Anschlüsse |
| 9 | 2.5 | Greiferbrücke, Entlader und Belader fahren auf der 30-m-Bahn mit. Für den Schiffsbelader ist die Spurweite **nicht belegt** |
| 10 | 2.6 | „Ein Glied fehlt, sobald seine beiden Enden stehen“, dazu die Tabelle aus Abschnitt 4 und die Formel aus 5.1. Beispiel ändern in „Reach Stacker 0 von 3“ |
| 11 | 2.6 | „Mieten“ neben „Kaufen“ für Schwerlast, Schwimmkran und Schlepper |
| 12 | 3 | vier Beispiele ergänzen, die den Entwurf wirklich fordern: Tanker, Neuwagen, Schrottexport, Kreuzfahrt |

## 9. Selbst entschieden

- Auftrag J hat keinen eigenen Ordner und darf nur zwei Dateien schreiben. Das ERGEBNIS.md steht deshalb als Abschnitt 1 und 9 hier.
- Mobilkran mit Containern: 20 je Stunde (Hersteller: bis 32). Greifer und Umschlagbagger: 400 t/h im Mittel.
- Umschlagbagger und Schneckenentlader stehen wie der Mobilkran im Baumenü unter „Krane“, weil sie am Schiff arbeiten.
- „Ein eigener Eintrag je Lagersystem“ wende ich auch auf Halden und Hallen an.
- Weitere Punkte zur Struktur in [BAUMENUE.md](BAUMENUE.md), Abschnitte 6 und 7.

---

## 10. Eine Seite für Leon

Sieben Entscheidungen, die nur du treffen kannst. Die ersten drei braucht die nächste Demo.

**1 bis 3 sind entschieden (Leon, 2026-12-30),** Wortlaut und Einzelheiten in [ZUSAMMENSPIEL.md](ZUSAMMENSPIEL.md), Abschnitt 1. Bei 3 ist Leon strenger als die Empfehlung: Ohne freies Lager geht das Räumen nicht. 4 bis 7 sind offen.

**1. Was zählt als „wartendes Fahrzeug“, das vor jeder Halde drankommt?**
Du hast entschieden, dass Kies auch direkt in den Kipper darf. Es gibt aber zwei: den Lkw des Kunden, der abfährt, und deinen Muldenkipper, der nur zur zweiten Halde bringt.
Empfehlung: **Vorrang hat nur der Lkw des Kunden.** Dann gilt immer: erst wartender Lkw, dann Halde in Reichweite, dann per Muldenkipper zur Halde weiter weg. Sonst springt der Weg, sobald ein Muldenkipper frei ist.

**2. Ist die Linie der Schalter: bevorzugt, erlaubt, gesperrt?**
Empfehlung: **ja, genau diese drei Stufen.** An keiner Frachtart hat mehr gefehlt. Ohne Klick läuft der Hafen trotzdem.

**3. Wie läuft das Umrüsten eines vollen Lagers?**
Empfehlung: **vormerken, leeren, ersetzen,** wie beim Abriss. Der Inhalt zieht von selbst um, wenn woanders Platz ist. Die Vorschau sagt vorher, wie lange Schiffe kein Ziel haben. Wer nicht warten will, verkleinert das alte Lager und baut daneben.

**4. Darf das Baumenü größer werden als bisher geplant?**
Weil jedes Lagersystem ein eigener Eintrag ist, sind es am Ende 117 Einträge, allein 29 unter „Lager“. Geplant waren höchstens zwölf je Knopf.
Empfehlung: **ja, zwölf gelten künftig je Untertab.** Im Schnitt stehen dort nur vier. Dazu eine Suche ab der ersten Version und ein neunter Knopf „Betriebe und Großes“ ab Meilenstein 4.

**5. Soll das Spiel eine genaue Zahl an Fahrzeugen empfehlen?**
Empfehlung: **ja, „0 von 4“ mit einem Knopf zum Kaufen,** und nach drei Schiffen nur noch die gemessene Wartezeit. Die Zahl ist eine Schätzung. Für Reach Stacker gibt es keinen echten Wert, den müssen wir beim Spielen einstellen.

**6. Kann man Fahrzeuge vor dem Betriebshof kaufen?**
Du hast am 2026-12-27 angenommen, dass „Betriebshof und eigener Fuhrpark“ erst mit Meilenstein 1 kommen, nach etwa 15 Minuten. Dein erstes Lager braucht aber sofort Reach Stacker.
Empfehlung: **diese Stufe ändern. Kaufen geht ab Start,** der Betriebshof ist später der bessere Platz zum Tanken und Warten.

**7. Dürfen Radlader und Reach Stacker öffentliche Straßen queren?**
Empfehlung: **nein.** Im Terminal haben sie Vorfahrt, draußen fahren sie nicht. Liegt eine Halde jenseits der Straße, braucht sie Kipper oder ein Förderband. Das ist leicht zu verstehen und macht die Lage der Straße zu einer echten Entscheidung.
