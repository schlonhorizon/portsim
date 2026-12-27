# R15 Echte Häfen und Kartendaten, zuerst Hamburg

Stand 2026-12-27 · Bearbeitet von Claude · Auftrag: [AUFTRAEGE.md](AUFTRAEGE.md), Regeln: [README](README.md)

Zwei Durchgänge am 2026-12-27. Im zweiten kamen die Sonderbauwerke (Abschnitt 10 und 11) und eine echte Messung an den amtlichen Hamburger Gewässerdaten dazu. Mehrere Zahlen aus dem ersten Durchgang sind korrigiert, siehe Abschnitt 13.

**Lesehilfe**

- `[Q1]` verweist auf die Quellenliste in Abschnitt 14, `[R01]` und so weiter auf die anderen Dokumente.
- **Ableitung:** selbst gerechnet, mit Rechenweg.
- **Gemessen:** aus den amtlichen Geodaten berechnet, siehe Abschnitt 3.
- **Eine Quelle:** nicht unabhängig bestätigt.
- `💬 Vorschlag:` ist eine Idee fürs Spiel und keine Tatsache.
- `°` heißt: allgemeine Einordnung ohne Beleg.
- Die Aussagen zu Lizenzen sind eine Einordnung und keine Rechtsberatung.

## 1. Kurzfassung

- **Ganz Hamburg passt auf eine Karte von 16 × 16 km.** Das ist die Größe, die [R05] für machbar hält. Nur der Westen von Finkenwerder fällt weg. Der Kern mit Steinwerder, Kleinem Grasbrook, Veddel und Waltershof ist nur 12,5 × 3,8 km groß.
- **Niemand muss Hamburg abzeichnen.** Die Wasserkante gibt es amtlich, mit Namen für jedes Hafenbecken, als Datei von 29 MB. Für die ganze Karte sind das nur rund 28.000 Punkte. Verkauf und Veränderung sind erlaubt, verlangt wird ein Quellenvermerk [Q12, Q14]. Die Daten sind geladen und geprüft.
- **Auch Kaimauern gibt es als Linien,** getrennt von Böschungen [Q15b]. Und die Tiefen der Unterelbe gibt es im 1-m-Raster vom Bund [Q17].
- 💬 **Vorschlag:** Start auf dem Kleinen Grasbrook mit etwa 2 × 2 km, davon 40 % Wasser. Danach Steinwerder und Waltershof. Der erste „Ausschnitt von Hamburg“ wäre 8 × 6 km und enthält die Stadtteile aller vier Containerterminals.
- **Die Köhlbrandbrücke ist eine natürliche Schranke.** Darunter passen Schiffe bis 53 m Höhe [Q8], die größten sind fast 68 m hoch [Q50]. Altenwerder liegt dahinter, Waltershof davor. Der Neubau soll 73,5 m bekommen.
- **Andere Länder:** Niederlande sehr gut und ganz ohne Pflichten, USA sehr gut, Flandern gut, China schlecht. Shanghai würde ich nicht als echte Karte einplanen.
- **OpenStreetMap nur als Notlösung.** Kommerziell erlaubt, aber eine daraus abgeleitete Kartendatei muss man auf Anfrage unter derselben Lizenz herausgeben [Q20]. **Google Maps und Google Earth scheiden aus** [Q22].
- **Tutorial-Hafen:** Husum passt erstaunlich genau auf Leons Beschreibung: alt, klein, mit Klappbrücke der Bahn, verschlickt, sanierungsbedürftig. Nur für größere Schiffe ist er zu flach (Abschnitt 7).
- **Sonderbauwerke:** Vorbilder gibt es reichlich (Abschnitt 10). **Rechtlich sicher ist fast nur der eigene Entwurf** nach einem allgemeinen Bautyp. Ein Grund ist speziell für PORTSIM wichtig: In Deutschland deckt die Panoramafreiheit nur den Blick von der Straße, nicht den von oben [Q60]. Eine freie Kamera zeigt genau das andere (Abschnitt 11).

## 2. Hamburg in Zahlen

| Was | Wert | Quelle, Einordnung |
|---|---|---|
| Hafengebiet | 7.083 ha, davon rund 40 % Wasser | [Q1], 2019/2020 |
| dasselbe, 2015 | 7.145 ha: 4.226 ha Land, 2.919 ha Wasser | [Q2] |
| Kaimauern für Seeschiffe | 43 km | [Q3], um 2017. Die Hafenbehörde nannte 2010 für ihre eigenen Mauern 49 km [Q4], die Zählweise ist also verschieden |
| Liegeplätze für Seeschiffe | 275, davon 40 für Schiffe über 300 m | [Q5]. [R01] nennt 280 aus einer anderen Ausgabe |
| Straßen | 130 bis 142 km | [Q2, Q5] |
| Hafenbahn | 289 bis 300 km Gleis | [Q1, Q5] |
| Brücken | 90 für Straßen, 51 für die Bahn, davon oder dazu 4 bewegliche | [Q2], 2015. Zusammen 141, das passt zu 143 aus [Q4] |
| Weg vom Meer | rund 120 bis 135 km Fluss | [Q4, Q7]. Je nachdem, wo man die Mündung ansetzt |
| Mittlerer Tidehub | 3,83 m am Pegel St. Pauli, Mittel 2021 bis 2025 | [Q6]. Ältere Angabe 3,75 m [Q5, Q7] |
| Strömung durch die Tide | rund 2,5 Knoten, also 4,6 km/h | [Q10], eine Quelle |

### Tide genauer

- **St. Pauli:** mittleres Hochwasser 2,19 m über Normalhöhennull, mittleres Niedrigwasser 1,64 m darunter, macht 3,83 m [Q6].
- **Im Hafen fast überall gleich:** Harburg 3,88 m, Seemannshöft im Westen 3,61 m [Q6].
- **Die Flut kommt schneller, als sie geht:** 5 Stunden 16 Minuten auflaufend, 7 Stunden 9 Minuten ablaufend [Q6].
- Die Extreme der Jahre 2021 bis 2025: höchstes Hochwasser 5,87 m über Normalhöhennull (Februar 2022), niedrigstes Niedrigwasser 3,50 m darunter (Oktober 2023) [Q6]. Zwischen Sturmflut und Extremebbe liegen also **über 9 m** (Ableitung: 5,87 + 3,50 = 9,37). Kaimauern müssen das aushalten.

### Tiefe: wie große Schiffe hineinkommen

| Schiff | Ohne Rücksicht auf die Tide | Mit der Flut herein | Mit der Tide hinaus |
|---|---|---|---|
| 350 m lang, 46 m breit | 13,80 m | 16,10 m | 14,80 m |
| 400 m lang, bis 62,5 m breit | 13,10 m | 15,40 m | 14,10 m |
| dasselbe vor der Vertiefung | 11,40 m | 13,60 m | 12,20 m |

Alle Werte vom Hafen Hamburg, gültig seit Januar 2022 [Q51].

- **Je breiter das Schiff, desto weniger Tiefgang.** Das ist der Grund für zwei Zeilen.
- **Zwischenzeitlich war offenbar weniger erlaubt (Ableitung).** Seit dem 2026-11-17 gelten laut Generaldirektion Wasserstraßen wieder bis zu 13,80 m ohne Rücksicht auf die Tide, für welche Schiffsgröße steht im Artikel nicht. Bei Fahrten mit der Tide fehlen noch 20 cm [Q11b].
- **Begegnung:** Zwischen Wedel und Blankenese ist die Rinne auf 8 km Länge 385 m breit. Dort passen Schiffe aneinander vorbei, die zusammen bis 104 m breit sind [Q51]. Zwei der größten Schiffe wären zusammen 122 m breit (Ableitung: 2 × 61). Das ZDF schreibt trotzdem, dass sie sich an einer Stelle begegnen können [Q11d], das passt nicht zusammen.
- **Drehen:** Der Wendekreis vor dem Waltershofer Hafen hat 480 m Durchmesser und soll auf 600 m wachsen, damit Schiffe über 23.000 TEU gut drehen können [Q37]. Mehr dazu gehört in R12.
- **Folge für R12:** „Für die größten Schiffe wird es schwieriger“ stimmt. Sie kommen, aber nicht voll beladen, und Hapag-Lloyd wollte seine größten Schiffe 2025 nach Wilhelmshaven verlegen [Q11d]. Unmöglich ist Hamburg für sie nicht: 2025 fuhr dort ein Schiff mit 24.136 TEU und 14,1 m Tiefgang [Q50].

### Die vier Containerterminals

| Terminal | Kai | Liegeplätze | Fläche | Lage zur Köhlbrandbrücke |
|---|---|---|---|---|
| Burchardkai | 2.850 m | 10 | 140 ha | davor° |
| Eurogate | 2.050 m | 6 | 140 ha | davor° |
| Altenwerder | 1.400 m | 4 | 100 bis 110 ha | **dahinter** |
| Tollerort | 1.240 m | 4 | 40 ha | davor° |
| **Summe (Ableitung)** | **7.540 m** | **24** | **rund 420 bis 430 ha** | |

Quelle [Q13], Wikipedia, also schwach. Bestätigt sind 1,4 km² für den Burchardkai [Q13b] sowie 1.400 m, vier Plätze und 1,0 km² für Altenwerder [R02].

- **Gegenrechnung zu R05:** Dort sind für Hamburg 5 km Kai und 3,5 km² Terminalfläche gerechnet. In echt sind es rund 7,5 km und 4,2 km². Die Schätzung liegt also etwas zu niedrig, in der Größenordnung stimmt sie.
- **Altenwerder im Detail:** Schiffe bis 400 m Länge, aber nur bis 52 m Breite, Wassertiefe 16,7 m [Q52]. Die Kaikante liegt 7,5 m über Normalhöhennull [Q53, Wikipedia]. Bei mittlerem Hochwasser ragt der Kai also rund 5,3 m aus dem Wasser, bei Niedrigwasser rund 9,1 m (Ableitung).
- **Nur etwa ein Sechstel der Kaimauern gehört den Containern** (Ableitung: 7,5 von 43 km = 17,5 %). Der Rest verteilt sich auf viele kleine Nutzungen. Genau das macht die Karte interessant.

### Brücken und Straßen, die man kennen muss

**Köhlbrandbrücke:** die Verbindung von Ost nach West.

| | Heute | Neubau |
|---|---|---|
| Durchfahrtshöhe | 53 m [Q8] (Structurae nennt 55 m [Q8b]) | 73,5 m [Q9] |
| Länge samt Rampen | 3.618 m [Q8b] | 3,8 km [Q9]. Eine Zeitschrift nennt rund 5 km [Q9b] |
| Größte Spannweite | 325 m [Q8b] | größer, Wert nicht genannt [Q9g] |
| Türme | 98 m hoch [Q8b] | nicht gefunden |
| Verkehr | rund 31.000 Fahrzeuge am Werktag, davon über 10.000 Lkw [Q8]. 2024 hieß es 34.000 und 12.700 [Q9c] | |
| Kosten | | 4,4 bis 5,3 Mrd. € [Q9c] |
| Fertig | seit 1974 | Der Beschluss von 2024 nennt 2042 [Q9c], eine Seite der Stadt „vor 2040“ [Q9d] |

- **2024 fuhren rund 4.271 Seeschiffe unter ihr durch,** etwa 63 % aller Seeschiffe im Hafen [Q8]. Die Höhe trifft nur wenige davon, die Brücke selbst sehen aber fast alle.
- **So hoch sind die größten:** Ein Schiff mit 24.136 TEU ragte bei einer Fahrt 67,7 m aus dem Wasser [Q50]. Unter den Neubau passt es mit knapp 6 m Luft, unter die alte Brücke nicht.
- Von der größeren Höhe würden laut einer Debatte 2024 etwa 100 Schiffe im Jahr profitieren [Q9e]. **Die Rampen kosten mehr Platz als das Tor selbst:** 20 m mehr Höhe verlängern das ganze Bauwerk.
- **Autobahnen:** Die A7 läuft im Westen durch den Elbtunnel, die Köhlbrandbrücke ist ihr Zubringer [Q8c]. Im Osten liegt die A1. Die geplante A26-Ost soll beide im Süden verbinden [Q9f].
- **Kattwyk- und Rethebrücke** sind bewegliche Brücken weiter südlich°. Die Rethebrücke ist laut Hafenbehörde die größte Doppelklappbrücke Europas und lässt jede Schiffshöhe durch [Q5b].

### Die Hafenbecken (gemessen)

Aus den amtlichen Gewässerflächen, Stand 2026-10-25 [Q12]. Die Länge ist die längste Seite des kleinsten umschließenden Rechtecks, die Breite ist Fläche geteilt durch Länge. Bei verwinkelten Becken sind das Näherungen.

| Bereich | Becken | Länge | Breite im Mittel | Fläche |
|---|---|---|---|---|
| Kleiner Grasbrook und Veddel | Hansahafen | 1.650 m | 210 m | 35 ha |
| | Moldauhafen | 1.280 m | 95 m | 12 ha |
| | Südwesthafen | 560 m | 95 m | 5 ha |
| | Saalehafen | 550 m | 150 m | 8 ha |
| | Segelschiffhafen (Rest) | 370 m | 145 m | 5 ha |
| Steinwerder | Kuhwerder Hafen | 1.320 m | 185 m | 24 ha |
| | Travehafen | 1.060 m | 265 m | 28 ha |
| | Kaiser-Wilhelm-Hafen | 1.050 m | 140 m | 15 ha |
| | Roßhafen | 1.000 m | 195 m | 20 ha |
| | Oderhafen | 530 m | 240 m | 13 ha |
| | Werfthafen | 410 m | 145 m | 6 ha |
| Waltershof | Waltershofer Hafen | 1.690 m | 250 m | 42 ha |
| | Petroleumhafen | 990 m | 150 m | 15 ha |
| | Parkhafen (Einfahrt) | 880 m | 420 m | 37 ha |
| | Rugenberger Hafen | 730 m | 290 m | 21 ha |
| | Dradenauhafen | 580 m | 140 m | 8 ha |
| Hohe Schaar | Kattwykhafen | 570 m | 210 m | 12 ha |
| | Blumensandhafen | 530 m | 225 m | 12 ha |
| Harburg | Seehafen 1 bis 4 | 550 bis 1.080 m | 105 bis 145 m | 6 bis 15 ha |

- **Alte Becken sind rund 100 bis 200 m breit, der Waltershofer Hafen 250 m.** Zwei Schiffe von 61 m Breite an beiden Kais lassen dort knapp 130 m frei (Ableitung).
- **Länge ist kein Engpass:** In den Waltershofer Hafen passen auf jeder Seite vier Schiffe von 400 m hintereinander, in den Hansahafen auch, nur ist er dafür nicht gebaut.
- 💬 Als Faustregel für frei gezogene Becken im Spiel: 150 m Breite für kleine, 250 m für große Schiffe.

### Hafenbahn

Mehr dazu in [R13](R13-bahn-und-strasse.md).

- **Sie teilt sich in West und Ost.** Im Westen liegen die Bahnhofsteile Alte Süderelbe, Waltershof mit Mühlenwerder und Dradenau sowie Altenwerder. Im Osten Hamburg Süd und Hohe Schaar [Q54, Q54b].
- **Rund 210 Züge am Tag** mit etwa 5.600 Wagen, 2022 zusammen 47,3 Mio. t und 2,7 Mio. TEU [Q55].
- Hamburg Süd ging 1920 mit zwei Ablaufbergen in Betrieb, Alte Süderelbe 1995 [Q56]. Alte Süderelbe steuert die Containerzüge der westlichen Terminals.
- **Ein Güterzug ersetzt rund 50 Lkw** [Q57, Angabe des Hafens]. Gehört zu R13.

## 3. Hamburg als Map: Wie groß, welcher Ausschnitt?

### Was in den Daten steckt

Die Gewässerdatei wurde vollständig geladen und ausgewertet, die Bruchkanten für die Ausschnitte unten.

| Ausschnitt | Wasser | Anteil | Einzelflächen | Punkte | Harte Uferkante |
|---|---|---|---|---|---|
| 16 × 16 km | 30,4 km² | 12 % | 731 | rund 28.000 | 181 km |
| 13 × 13 km | 25,0 km² | 15 % | 583 | rund 22.000 | nicht gemessen |
| 8 × 6 km | 12,8 km² | 27 % | 210 | rund 6.900 | 87 km |
| Kleiner Grasbrook, 2 × 2 km | 1,6 km² | 40 % | nicht gezählt | nicht gezählt | nicht gemessen |

- **Das ist für jede Engine wenig.** Die Punkte liegen typischerweise 8 m auseinander.
- **Alle Hafenbecken sind Flächen mit Namen.** Kleine Gräben liegen als Linien vor und lassen sich einfach weglassen.
- **Das Kartenbild stimmt:** Elbe, Köhlbrand und alle Becken sind im Kartendienst klar zu erkennen. Die Elbe ist in Abschnitte zerteilt, die man zusammenfügen muss.
- **Genauigkeit:** Die Daten sind für den Maßstab 1:25.000 gedacht [Q12]. Für Umrisse reicht das. Wer es feiner will, nimmt die Fassung aus dem Liegenschaftskataster, 55 MB [Q12b].
- **Harte Uferkante ist mehr als Kai:** 181 km enthalten auch Kanäle und Fleete der Stadt. Kaimauern für Seeschiffe sind nur 43 km. Gegenprobe: Rund um den Waltershofer Hafen sind es 5,8 km, die beiden Terminals dort haben zusammen 4,9 km Kai.

### Wie groß die Stadtteile sind

Grundlage sind die Grenzen der Hamburger Stadtteile als Vektordaten aus einem öffentlichen Lernspiel-Projekt [Q16]. Vermutlich stammen sie aus amtlichen Daten, das Projekt nennt die Herkunft aber nicht. Umgerechnet in UTM Zone 32, die Maße sind die äußersten Punkte in Ost-West und Nord-Süd. Stadtteile enthalten Wasser und auch Wohngebiete.

| Fläche (Ableitung) | Größe | Ost-West × Nord-Süd |
|---|---|---|
| Kleiner Grasbrook | 4,5 km² | 3,1 × 2,2 km |
| Steinwerder | 7,4 km² | 3,8 × 3,2 km |
| Waltershof | 9,8 km² | 4,5 × 3,3 km |
| Veddel | 4,4 km² | 3,2 × 2,6 km |
| Altenwerder | 6,7 km² | 4,3 × 2,7 km |
| Moorburg | 10,0 km² | 5,3 × 3,4 km |
| Finkenwerder | 19,6 km² | 7,8 × 4,6 km |
| **Kern:** Steinwerder, Kleiner Grasbrook, Veddel, Waltershof | **26,0 km²** | **12,5 × 3,8 km** |
| Kern und Altenwerder | 32,7 km² | 12,5 × 5,1 km |
| dazu Moorburg | 42,7 km² | 12,5 × 7,8 km |
| dazu Finkenwerder, Heimfeld, Harburg | 79,3 km² | 19,1 × 12,2 km |

**Plausibel?** Ja. Das Hafenmagazin schreibt, zwischen Kupferhütte, Stahlwerk und Aluminiumhütte lägen nur 15 km [Q3b]. Und 79 km² Stadtteile schließen die 71 km² Hafengebiet ungefähr ein.

### Drei Kartengrößen im Vergleich

| | 8 × 6 km | 13 × 13 km | 16 × 16 km |
|---|---|---|---|
| Fläche | 48 km² | 169 km² | 256 km² |
| Enthält ganz | Steinwerder, Waltershof, Altenwerder | alles außer Finkenwerder | alles, Finkenwerder zu 57 % |
| Enthält teils | Kleiner Grasbrook 43 %, dazu Nordufer mit St. Pauli 30 % | Finkenwerder 16 % | |
| Fehlt | Veddel, Harburg | der Westen | der äußerste Westen |

Die Lage der Fenster in UTM 32 (Südwestecke): 558000/5928000, 557500/5922000 und 555000/5921000. Sie sind achsenparallel und nicht optimiert.

- 💬 **Vorschlag:** Die Map von Anfang an mit 16 × 16 km anlegen und Flächen freischalten. Eine Karte nachträglich zu vergrößern ist schwieriger, als Teile zu sperren.
- **Wege im Spiel (Ableitung):** Vom Kleinen Grasbrook nach Altenwerder sind es 6,0 km Luftlinie, bei 30 km/h also 12 Minuten. Auf der höchsten Stufe (Faktor 30) dauert das 24 Sekunden.
- **Der Fluss gehört nicht auf die Karte.** 120 km Elbe sind Kartenrand. Die Fahrzeit dorthin steckt im Fahrplan.

### 💬 Vorschlag: Reihenfolge der Flächen

| Schritt | Fläche | Warum |
|---|---|---|
| **Start** | etwa 2 × 2 km auf dem Kleinen Grasbrook, Südwestecke 565000/5930600 | 40 % Wasser, 2,4 km² Land. Vier Becken von 370 bis 1.650 m Länge. Am Hansahafen stehen heute noch historische Kaianlagen mit Kränen und Hafenbahn auf rund 10 ha [Q3c]. Passt zu kleinen Seeschiffen |
| **1. Ausbau** | Steinwerder, 7,4 km² | Sechs Becken bis 1.320 m, Werft gegenüber den Landungsbrücken (R10), ein Kreuzfahrtterminal [Q5] |
| **2. Ausbau** | Waltershof, 9,8 km² | Liegt vor der Brücke, also für die größten Schiffe erreichbar. Hier wird aus dem Hafen ein Tiefseehafen |
| **3. Ausbau** | Altenwerder und Moorburg | Hinter der Brücke. Erst voll nutzbar, wenn der Spieler sie ersetzt oder nur flachere Schiffe schickt |
| **Später** | Harburg, Veddel, Finkenwerder | Industrie, Massengut, Erweiterung |

Weil Leon Felder frei wählen lassen will, ist das nur die Reihenfolge, die sich durch die Lage anbietet. Festlegen muss man nur das Startfeld.

**Gegenargument zum Start auf dem Kleinen Grasbrook:** Zwischen dort und Waltershof liegen 5,9 km (Mittelpunkte). Wer frei wählt, baut vielleicht zuerst zwei getrennte Häfen. Das ist kein Fehler, braucht aber früh eine Straße dazwischen.

## 4. Welche Häfen eignen sich als Map?

| Hafen | Reiz | Schwierigkeit | Umrisse legal? | 💬 Empfehlung |
|---|---|---|---|---|
| **Hamburg** | dicht, Brücke, Tide, alles auf engem Raum | Tiefe begrenzt | ja, amtlich | erste große Map |
| **Bremerhaven** | klar und kompakt: ein langer Kai am Fluss, dahinter Becken hinter Schleusen° | weniger vielfältig | Tiefen ja, Umrisse nicht geprüft | gute zweite Map, kleiner als Hamburg |
| **Rotterdam** | Industrie, Rohre, offene See, größte Schiffe | 42 km lang [Q58], passt nur als Ausschnitt | ja, beides ohne Pflichten [Q18, Q18b] | große Map, wenn Flüssiggut steht. 💬 Ausschnitt Maasvlakte |
| **New York** | Buchten, Brücken, Stadtkulisse, Kreuzfahrt | Terminals weit verstreut | ja [Q19] | reizvoll für später |
| **Antwerpen** | riesige Seeschleusen, Becken mit festem Wasserstand | Schleusen müssen im Spiel gut funktionieren | ja, mit Prüfung [Q21] | erst nach den Schleusen |
| **Duisburg** | der Binnenhafen schlechthin | keine Seeschiffe, Leon weniger wichtig | nicht geprüft | Binnenhafen-Map |
| **Shanghai** | größter Containerhafen | Daten und Recht | nein, siehe Abschnitt 8 | nur Ziel, oder erfundene Karte nach diesem Vorbild |

## 5. Steckbriefe

### Rotterdam
- 27.384 Seeschiffe 2025, fast die Hälfte des Umschlags ist Flüssiggut, fünf Raffinerien, rund 1.500 km Rohrleitungen, Maasvlakte 2 mit 2.000 ha im Meer [R01].
- Tidehub nur etwa 1 m, deshalb ohne Schleusen gebaut [Q23]. Das ist ein klarer Unterschied zu Hamburg und Antwerpen.
- **Größe:** 12.464 ha, davon 7.966 ha Land und 4.498 ha Wasser, auf 42 km Länge. Wasser bis 24 m tief [Q58]. Kailänge 79,5 km [Q58b], eine andere Quelle nennt 89 km.
- **Fürs Bauen:** Wasser tief, Fläche weit, Rohre und Tanks. Die ganze Länge passt nicht auf 16 × 16 km.

### Antwerpen
- Zwei Ufer an der Schelde. Auf beiden Seiten liegen Terminals direkt am Fluss **und** große Becken hinter Schleusen [Q24].
- Kieldrecht-Schleuse: 500 × 68 m, bei der Eröffnung 2016 die größte der Welt [Q25, Q25b]. Die Quellen führen sie noch immer so, die neuere Schleuse in IJmuiden dürfte aber größer sein°. Berendrecht-Schleuse: ebenfalls 500 × 68 m [Q24], aber flacher°.
- Deurganckdock: ein Becken ohne Schleuse mit über 5 km Kai, in Betrieb seit 2005 [Q26]. Zwei Containerterminals liegen sich dort gegenüber°.
- Tiefgang bis 16 m, abhängig von der Tide [Q27].
- **Warum Schleusen:** Hinter ihnen bleibt der Wasserstand gleich, das erleichtert den Umschlag. Im Tidebereich muss man die Festmacher ständig nachstellen und Krane für das Hochwasser auslegen [Q23]. Dafür kostet jede Durchfahrt Zeit. Lange gab es am linken Ufer nur eine einzige Schleuse, ein Ausfall hätte alles blockiert [Q25b]. 💬 Ein guter Konflikt für das Spiel.

### Bremerhaven
- Rund 5 km Kai am Stück, direkt an der Weser, mit über 3 Mio. m² Stell- und Verkehrsfläche [Q28]. Die Baugeschichte bestätigt das: 3.237 m bis 2003, dann 1.681 m dazu, macht 4.918 m (Ableitung aus [Q29]).
- **In Abschnitten gewachsen:** Spatenstich 1968 für 700 m, 1.000 m im Jahr 1972, weitere 700 m bis 1997, 340 m bis 2003 [Q29]. 💬 Das ist der typische Spielverlauf an einer geraden Kante.
- 12,5 m Tiefe unabhängig von der Tide, die größten Schiffe bräuchten 16 bis 17 m [Q28].
- Dazu Überseehäfen mit Nordhafen, Osthafen, Verbindungshafen und drei Kaiserhäfen, ein eigener Fischereihafen, Werften und Projektladung [Q30].

### Duisburg
- 21 Hafenbecken, 200 km Gleis, 1.550 ha, 10 Containerterminals mit 24 Brücken, rund 25.000 Züge im Jahr [R01]. Ein Beispielterminal steht in [R02], Abschnitt 12.

### New York und New Jersey
- Sechs Containerterminals [Q31], zuletzt 8,9 Mio. TEU im Jahr [Q32, eine Quelle, Bezugsjahr im Text widersprüchlich]. Die Hafenbehörde besitzt über 3.000 Acres, also gut 1.200 ha [Q33].
- Terminals von 80 bis 445 Acres, also 32 bis 180 ha, mit 550 bis 3.090 m Kai [Q34, älter].
- Fahrwasser 50 Fuß tief, also 15,2 m, fertig 2016 [Q35].
- **Noch eine Brücke als Schranke:** Die Bayonne Bridge ließ früher 47 m hohe Schiffe durch, seit 2017 sind es 215 Fuß, also 65,5 m [Q31, Q35]. Davor kamen Schiffe über etwa 9.400 TEU nicht an die Terminals in Newark und Elizabeth, heute bis etwa 18.000 [Q35, Q36].
- **Das ist dieselbe Geschichte wie in Hamburg,** nur schon erledigt: Man hob die Fahrbahn an, statt neu zu bauen [Q35b].

### Shanghai
- 55,1 Mio. TEU im Jahr, davon 28,7 Mio. in Yangshan, das auf aufgeschütteten Inseln liegt und über eine rund 32 km lange Brücke angebunden ist [R01].
- **Als Map unpraktisch:** Die Teile liegen weit auseinander. Eine Karte zeigt entweder Waigaoqiao am Fluss oder Yangshan im Meer. Yangshan auf leerem Meer ist aber ein schönes Szenario: „Baue dir das Land selbst.“

### Was die Steckbriefe gemeinsam zeigen

1. **Jeder Hafen hat eine eigene Schranke:** Hamburg und New York die Brücke, Antwerpen die Schleuse, Bremerhaven und Hamburg die Flusstiefe, Shanghai das fehlende Land. 💬 Vorschlag: Jede Map bekommt genau eine solche Schranke als Charakter.
2. **Der Unterschied entsteht durch die Wasserkante,** nicht durch die Gebäude. Umriss, Tiefe und Tidehub reichen, damit sich eine Map eigen anfühlt.

## 6. Härtefälle für das Datenmodell

| Fall | Beispiel | Was das Fundament können muss |
|---|---|---|
| Brücke begrenzt die Schiffshöhe | Köhlbrand, Bayonne | Durchfahrtshöhe als Eigenschaft, Höhe je Schiff. Die Durchfahrt hängt auch an Wasserstand und Beladung° |
| Brücke wird ersetzt, während Schiffe und Lkw fahren | Köhlbrand | altes und neues Bauwerk stehen zeitweise nebeneinander. Der Abriss der alten ist erst für 2046 geplant [Q9c] |
| Tiefgang hängt von Richtung, Tide und Schiffsbreite ab | Hamburg, Tabelle oben | mindestens zwei Werte: immer möglich, nur mit der Flut |
| Zwei große Schiffe können sich nicht begegnen | Unterelbe | Engstelle als Abschnitt mit Belegung, auch wenn sie außerhalb der Karte liegt |
| Zwei Wasserstände auf einer Karte | Antwerpen, Bremerhaven | Wasserhöhe je Becken, nicht eine für die ganze Welt |
| Umriss ändert sich in echt | Waltershofer Hafen: Ein Becken wird verfüllt, am Parkhöft und Bubendeyufer kommt Land weg [Q37]. Übergabe der Flächen an Eurogate 2036 [Q37b] | Umriss ist Startzustand der Map, danach gehört er dem Spieler. Zu jeder Map das Datum der Daten speichern |
| Wo endet das Land? | Watt, Böschung, Hochwasser | jede Quelle legt eine andere Linie fest. In den USA ist es das mittlere Hochwasser [Q19] |
| Kaimauer und Gelände haben verschiedene Höhen | überall mit Tide | Kai als eigenes Bauteil, wie in [R05] vorgesehen |

💬 **Vorschlag zur Tide:** Wasserstand als einen Wert je Becken anlegen, auch wenn er anfangs konstant bleibt. Dann lässt sich die Tide später zuschalten, ohne die Welt umzubauen. Bei 3,83 m Hub in Hamburg würde man sie deutlich sehen: Schiffe steigen und sinken am Kai um mehr als eine Containerhöhe.

## 7. Vorbild für den Tutorial-Hafen

Gesucht: klein, alt, etwas heruntergekommen, voll funktionsfähig, am Meer.

| | **Husum** | **Büsum** | **Brake** |
|---|---|---|---|
| Lage | Nordsee, Tide | Nordsee | Weser, 26 km oberhalb der Mündung [Q40] |
| Umschlag | 203.476 t im Jahr der Studie (vermutlich 2021), früher über 300.000 t [Q38, Q39] | 172.693 t [Q38] | nicht gefunden |
| Güter | Futter, Dünger, Getreide, Raps [Q38] | Baustoffe, Getreide, dazu Fisch [Q38] | Getreide und Futter, Dünger, Holz, Schwefel [Q40] |
| Besonderheit | Innen- und Außenhafen, getrennt durch eine Klappbrücke der Bahn [Q41] | größte Kutterflotte Schleswig-Holsteins und zwei Werften [Q42, Zuordnung aus dem Zusammenhang] | Schiffe bis 270 m Länge, sechs Großschiffsplätze auf 1.623 m Kai [Q40] |
| Zulässiger Tiefgang | 3,8 m, mit Ausnahme 4,2 m. Gebraucht würden 4,7 m [Q44] | gebraucht würden 6,7 m, an der Ostmole 10 m [Q42] | tideabhängig um 11,6 m [Q40b, ältere Fassung] |
| Größtes Schiff | etwa 120 m lang, 18 m breit. Ab 70 m wird das Drehen schwierig [Q41, schwache Quelle] | nicht gefunden | 270 m [Q40] |
| Zustand | verschlickt, Ziel sind nur 3,5 m unter Normalhöhennull [Q43]. Kai, Zufahrten und Gleisanschluss sollen wiederhergestellt werden [Q44] | Kaianlagen mit zu geringer Tragkraft [Q42] | im Betrieb |

- **Husum ist fast die Vorlage aus dem Konzept.** Der Innenhafen liegt mitten in der Stadt und dient der Freizeit, der Außenhafen arbeitet [Q45]. Ein Baggerprojekt für den Außenhafen wird seit August 2026 geprüft [Q45].
- Der Binnenhafen fällt bei Ebbe fast trocken [Q41b]. Der Gleisanschluss fehlt heute ganz [Q44b].
- **Problem:** Dort kommen nur kleine Küstenschiffe hinein. Leon will früh richtige Seeschiffe.
- 💬 **Vorschlag: ein erfundener Hafen aus drei Vorbildern.** Aufbau und Stimmung von Husum, Kutter und kleine Werft von Büsum, Wassertiefe eher wie in Brake. So gibt es auch keine Daten- und Namensfragen.
- 💬 **Der Zustand liefert die ersten Aufgaben:** Hafen ausbaggern, Kai verstärken, Gleis reparieren. Das sind echte Probleme echter kleiner Häfen und zugleich ein vollständiges Tutorial.
- **Größe:** Die Fläche von Husum oder Büsum habe ich nicht gefunden. Ein Startfeld von etwa 1 × 1 km sollte reichen (Schätzung, nicht belegt).

## 8. Kartendaten: Was gibt es, was darf man?

### Hamburg und Deutschland

| Daten | Inhalt | Lizenz | Bewertung |
|---|---|---|---|
| **Gewässer aus ATKIS Basis-DLM** [Q12] | alle Gewässer als Flächen mit Namen, dazu Ebenen für Schleusen, Wehre und Querungen. GML, 29 MB, zuletzt im Januar und Oktober 2026 erneuert | Datenlizenz Deutschland Namensnennung 2.0 | **erste Wahl für die Wasserkante, geprüft** |
| **Gewässer aus ALKIS** [Q12b] | dasselbe Thema aus dem Liegenschaftskataster, 55 MB | dieselbe | feinere Alternative |
| **Bruchkanten** [Q15b] | Linien, wo das Gelände knickt. Eigene Ebenen für harte Kanten am Wasser, harte Kanten an Land, Böschungen und Pontons. GML, 32 MB | dieselbe | **sagt, wo Kaimauer und wo Böschung ist.** Der Abruf liefert nur Lage, Höhen vermutlich in der ZIP-Fassung |
| **Höhenmodell DGM1** [Q15] | Geländehöhe, 1 m Abstand, 2 bis 3 GB für ganz Hamburg | dieselbe | für Hamburg kaum nötig, das Gelände ist flach° |
| **Geländemodell Unterelbe, DGM-W 2022** [Q17] | Land und Gewässersohle im 1-m-Raster bis Geesthacht, Hamburg ist ein eigener Teil. GeoTIFF | Geodatennutzungsverordnung des Bundes [Q17e] | **erste Wahl für Tiefen.** Offen ist, ob die Becken vollständig enthalten sind |
| Peildaten der Hafenbehörde | aktuelle Tiefen je Becken, eigene Webplattform [Q17c] | nicht gefunden | nur falls das DGM-W Lücken in den Becken hat |
| Geländemodelle der Unter- und Außenweser [Q17d] | Tiefen für Bremerhaven, mehrere Jahrzehnte | keine Bedingungen genannt | für eine Map Bremerhaven |

**Antwort auf die Kernfrage:** Ja, die Wasserkante gibt es fertig, amtlich, als Vektor und im echten Maßstab. Niemand muss etwas abzeichnen.

**Geodatennutzungsverordnung des Bundes [Q17e]:** kostenlos für jeden Zweck, auch kommerziell. Verändern, verbinden und in Produkte einbauen ist erlaubt. Pflicht sind der mitgelieferte Quellenvermerk und ein Hinweis auf Änderungen. Für PORTSIM also praktisch gleich wie die Hamburger Lizenz.

**Was die Datenlizenz Deutschland 2.0 erlaubt und verlangt [Q14]:**

- Erlaubt: kommerziell nutzen, verändern, mit anderen Daten verbinden, in Produkte einbauen.
- Pflicht: Bereitsteller nennen, Lizenz mit Verweis auf den Text, Verweis auf den Datensatz, und bei Änderungen der Hinweis, dass geändert wurde.
- Eine Pflicht, die eigene Karte unter gleicher Lizenz weiterzugeben, steht nicht im Lizenztext. Das ist der große Vorteil gegenüber OpenStreetMap.

💬 **Vorschlag für den Vermerk** im Abspann und in der Beschreibung der Map: „Umrisse: Freie und Hansestadt Hamburg, Landesbetrieb Geoinformation und Vermessung, dl-de/by-2-0 (www.govdata.de/dl-de/by-2-0), Datensatz [Link], verändert.“

### Andere Länder

| Land | Wasserkante | Tiefe | Lizenz | Bewertung |
|---|---|---|---|---|
| **Niederlande** | Wasserflächen aus der amtlichen Großkarte BGT, Häfen ausdrücklich eingeschlossen, täglich neu. Gleise und Straßen im selben Datensatz [Q18b] | 1-m-Raster der Bundesgewässer, mehrfach im Jahr neu [Q18] | beides CC0, also ohne jede Pflicht [Q18, Q18b] | **am besten von allen** |
| **Belgien (Flandern)** | Großkarte GRB als Shape oder GML [Q21b]. Ob Hafenbecken als Flächen enthalten sind, ist nicht geprüft | Datensatz zur flämischen Küste und den Zufahrten vorhanden [Q21c], Hafen Antwerpen nicht geprüft | Gratis Open Data Licentie, Quelle muss genannt werden [Q21]. Die Muster-Lizenz erlaubt Veränderung und kommerzielle Nutzung ausdrücklich [Q21d] | gut |
| **USA** | Küstenlinie CUSP der NOAA als Vektor, Genauigkeit 1:1.000 bis 1:24.000 [Q19, Q19b]. Für New York zusätzlich eine eigene Vermessung [Q19c] | aus den amtlichen Seekarten, Umwandlung in GIS-Formate angeboten [Q19d] | keine Zugangsbeschränkung, Nennung wird erbeten, nicht für Gerichtsverfahren [Q19e] | sehr gut. Achtung: eine Linie, keine Fläche |
| **China** | keine offenen amtlichen Daten gefunden | keine gefunden | Vermessung durch Ausländer braucht eine Genehmigung [Q46]. Karten, die in China erscheinen, werden geprüft und bekommen eine Nummer [Q47] | **nicht als echte Karte** |

**Zu China:** Das betrifft nicht nur die Umrisse. Sollte PORTSIM je offiziell in China verkauft werden, könnte schon eine Weltkarte mit Zielhäfen unter diese Regeln fallen (eigene Einschätzung, vor einem Verkauf dort klären).

### Europaweit: Copernicus

- Der Datensatz **Coastal Zones** zeigt Land und Wasser entlang der europäischen Küste als Vektoren, Stand 2012 und 2018 [Q48]. Frei und offen nutzbar unter Bedingungen, die ich nicht vollständig gelesen habe [Q48b].
- **Zu grob für Kaimauern:** Er kennt nur Flächen ab 0,5 ha und Breiten ab 10 m [Q48]. Er reicht 10 km ins Land [Q48c], ob Hamburg enthalten ist, ist also fraglich.
- Taugt für das Umland oder für kleine Häfen, zu denen es sonst nichts gibt.

### OpenStreetMap

- Jede Nutzung ist erlaubt, auch kommerziell, und kostet nichts. Die Quelle muss sichtbar genannt werden [Q20, Q20b].
- **Der Haken ist die Weitergabe unter gleicher Lizenz.** Ein fertiges Werk wie ein Bild oder ein Spiel darf man lizenzieren, wie man will. Die Datenbank dahinter muss man Empfängern auf Anfrage unter der offenen Lizenz geben, wenn sie aus OSM abgeleitet ist [Q20c].
- **Für PORTSIM wichtig (eigene Einschätzung):** Maps sollen eigene Dateien sein und im Workshop geteilt werden. Eine Datei mit Umrissen aus OSM ist eher eine abgeleitete Datenbank als ein fertiges Werk. Sie wäre dann offen, der Rest des Spiels nicht.
- **Nicht vermischen:** Amtliche Daten und OSM gehören nicht in dieselbe Linie, sonst gilt für das Ergebnis die strengere Regel (eigene Einschätzung).
- **Für Spiele gibt es eine eigene Regel:** Der Hinweis auf OpenStreetMap darf im Startbild, im Menü oder im Abspann stehen, dazu gehört der Verweis auf die Lizenz [Q20b].
- Vergleichen darf man, solange nichts übernommen wird [Q20d]. OSM eignet sich also zum Prüfen der amtlichen Umrisse.

### Google Maps und Google Earth

- Untersagt ist, ein neues Produkt auf ihrer Grundlage zu schaffen oder Inhalte zu kopieren [Q22, Q22b]. Umrisse abzeichnen fällt nach meinem Verständnis darunter.
- **Ansehen ist kein Problem:** Um zu verstehen, wie ein Terminal aufgebaut ist, darf man hineinschauen.

### Amtliche Seekarten

- In den USA offen, siehe oben. Für Deutschland und Europa nicht geprüft. Weil DGM-W und Rijkswaterstaat die Tiefen liefern, braucht es sie vermutlich nicht.

## 9. Zielhäfen für das Netz

**Woran man sich orientieren kann:**

- Mehr als die Hälfte des Hamburger Containerumschlags läuft mit Asien [Q37].
- Antwerpen-Brügge bewegte 2022 mit Europa rund 121 Mio. t, mit Nah- und Fernost 43 und mit Nord- und Mittelamerika 41 [Q49]. **Europa ist also der größte Partner, nicht Asien.** Weil dort meist kleinere Schiffe fahren°, ist der Anteil an den Anläufen noch höher. Das passt zu [R01].
- Hamburg nannte 2010 rund 950 verbundene Häfen in 178 Ländern [Q4]. So viele braucht niemand.

💬 **Vorschlag: 12 Ziele zum Start, 24 für das volle Netz.** Die Auswahl ist Ermessenssache. Belegt sind nur die Häfen, die in diesem Research vorkommen. Zuordnung der Güter: R02, R03, R06 bis R08 und R16 prüfen.

| Rolle | Zuerst (12) | Später dazu (12) |
|---|---|---|
| Nachbarn, Zubringer, Fähren | Rotterdam, Antwerpen, Göteborg, Danzig | Bremerhaven, Felixstowe, Oslo, Helsinki |
| Fernost, große Containerschiffe | Shanghai, Singapur | Ningbo, Busan |
| Amerika | New York, Santos | Houston, Montreal |
| Naher Osten, Indien, Mittelmeer | Dschabal Ali | Mumbai, Tanger |
| Afrika, Australien | Durban | Port Hedland |
| Hinterland über Fluss und Schiene | Duisburg, Prag | München |

- **Zwei Drittel der Anläufe aus der Nähe, ein Drittel von weit her** wäre ein glaubwürdiger Startwert (grobe Schätzung, nicht belegt).
- **Das Hinterland gehört dazu.** Rund 62 % der Hamburger Container gehen dorthin [R01], Züge und Lkw brauchen also genauso Ziele wie Schiffe.
- Ein Ziel braucht im Spiel nur Name, Lage, Fahrzeit und die Güter, die es liefert und abnimmt.
- Für die Lage aller Häfen weltweit nennt [VORGEHEN.md](../VORGEHEN.md) den World Port Index als gemeinfreie Quelle.

## 10. Sonderbauwerke in echten Häfen

Leons Vorgabe: Sie sollen zum Hafen passen, also keine Hochhäuser und keine Veranstaltungsgelände (KONZEPT.md, zehntes Diktat). Maße sind Vorbilder für die Größe. Was man davon zeigen darf, steht in Abschnitt 11.

### Brücken

| Bauwerk | Ort | Maße | Was es besonders macht |
|---|---|---|---|
| **Köhlbrandbrücke** | Hamburg, 1974 | 3.618 m lang, Spannweite 325 m, Türme 98 m [Q8b] | Schrägseilbrücke, Wahrzeichen und Kulturdenkmal [Q8d] |
| **Rethe-Klappbrücke** | Hamburg, 2016 | Maße nicht gefunden | größte doppelte Klappbrücke Europas [Q5b], ersetzt eine Hubbrücke von 1934 [Q72] |
| **Erasmusbrücke** | Rotterdam, 1996 | 802 m lang, schräger Turm 139 m, dazu eine Klappbrücke mit 89 m Stützweite [Q73] | Spitzname „der Schwan“. Hohe Schiffe fahren durch den Klappteil |
| **De Hef** | Rotterdam, 1927 | Hubteil rund 53 m, Türme rund 60 m [Q74] | alte Eisenbahn-Hubbrücke, seit 1993 stillgelegt, als Denkmal erhalten [Q74b] |
| **Botlekbrücke** | Rotterdam | Türme 65 m, Durchfahrt 14 m zu, 45 m offen [Q75, Zuordnung aus verrutschtem Auszug] | Straße und Güterbahn zusammen, im Schnitt 20 Öffnungen am Tag |
| **Porta d'Europa** | Barcelona, 2000 | Klappbrücke mit 109 m Spannweite, 92 m Durchfahrt [Q76] | gebaut, weil eine neue Hafeneinfahrt ein Stück Hafen zur Insel machte [Q76b] |
| **Puente de Vizcaya** | bei Bilbao, 1893 | Spannweite 161 bis 164 m, 45 m Höhe [Q77, Q77b] | **älteste Schwebefähre:** Eine Gondel hängt an Seilen unter dem Träger |
| **Schwebefähre Rendsburg** | Nord-Ostsee-Kanal, 1913 | rund 135 bis 140 m, 41 m Höhe [Q77b, Q77c] | hängt unter einer Eisenbahnbrücke |
| **Schwebefähre Newport** | Wales, 1906 | Spannweite 197 m, Türme 74 m [Q77, Q77d] | die größte erhaltene ihrer Art° |

💬 **Die Schwebefähre ist für PORTSIM ein Glücksfall.** Sie lässt hohe Schiffe durch und braucht keine Rampen. Beim Neubau der Köhlbrandbrücke sind die Rampen das, was die 3,8 km ausmacht. Dafür schafft sie wenig Verkehr. Ein echter Zielkonflikt und dazu ein Hingucker.

### Kreuzfahrtterminals

| Bauwerk | Ort | Maße | Was es besonders macht |
|---|---|---|---|
| **Osanbashi** | Yokohama | 430 m lang, 70 m breit, höchstens 15 m hoch [Q78] | das ganze Dach ist ein begehbarer, gewellter Park. Auf jeder Seite 450 m Liegeplatz |
| **MSC-Terminal** | Miami, 2026 beschrieben | 45.700 m², bis zu vier Stockwerke [Q79] | laut Fachpresse das größte der Welt: drei Schiffe gleichzeitig, 36.000 Fahrgäste am Tag |
| **Leixões** | bei Porto | nicht gefunden | gewundene Form, wie Muschel oder Band [Q80] |
| **Kai Tak** | Hongkong | nicht gefunden | steht auf der Startbahn des alten Flughafens [Q81] |

Yokohama hat dasselbe Problem wie Hamburg: Die größten Kreuzfahrtschiffe passen nicht unter der Hafenbrücke mit 55 m Höhe durch. Sie legen an einem zweiten Terminal davor an [Q78b].

### Leuchttürme und Türme

| Bauwerk | Ort | Maße | Was es besonders macht |
|---|---|---|---|
| **Roter Sand** | Wesermündung, 1885 | 52,5 m mit Fundament [Q82] | rot-weiß, steht allein im Meer. Erstes Bauwerk direkt auf dem Meeresgrund |
| **Simon-Loschen-Turm** | Bremerhaven, 1856 | 39,9 m [Q83] | Backsteingotik, sieht aus wie ein Kirchturm, steht an der Schleuse |
| **Jeddah Light** | Saudi-Arabien, 1990 | 133 m [Q84] | höchster Leuchtturm der Welt und zugleich Kontrollturm des Hafens |

### Museumsschiffe

| Schiff | Ort | Maße | Was es besonders macht |
|---|---|---|---|
| **Cap San Diego** | Hamburg, 1962 | 159 × 21,5 m [Q85] | größtes fahrtüchtiges Museumsfrachtschiff, mit eigenen Ladebäumen°. Auch Hotel [Q85b] |
| **Peking** | Hamburg, 1911 | 115 m, Mast 53 m [Q86] | Viermastbark, liegt im Hansahafen |
| **Rickmer Rickmers** | Hamburg, 1896 | 97 × 12,2 m [Q87], Mast 54 m [Q87b] | grüner Dreimaster an den Landungsbrücken |
| **Bleichen** | Hamburg, 1958 | 93 × 12 m [Q88], in der Schiffsliste der Stadt nur 84 m [Q85c] | kleiner Stückgutfrachter |
| **Feuerschiff Elbe 3** | Hamburg, 1888 | nicht gefunden | schwimmender Leuchtturm, 88 Jahre im Dienst [Q89] |
| **Rotterdam** | Rotterdam, 1959 | nicht gefunden | altes Passagierschiff, heute Hotel und Museum [Q73] |

### Alte Krane

| Bauwerk | Ort | Maße | Was es besonders macht |
|---|---|---|---|
| **Titan** | Clydebank, Schottland, 1907 | 50 m hoch, 150 t, später 200 t [Q90] | Hammerkran einer Werft. Vom Kran ist mehr übrig als von der Werft |
| **Krantor** | Danzig, 1442 bis 1444 | nicht gefunden | Stadttor und Kran in einem, Backstein und Holz [Q73, Q91] |
| **Alter Kran** | Lüneburg, 1797 | nicht gefunden | hölzerner Kran am Fluss [Q73] |
| **Kaikrane am Hansahafen** | Hamburg | nicht gefunden | stehen an den 50er Schuppen beim Hafenmuseum [Q3c] |

### Speicher, Gebäude, Denkmäler, Schutzbauten

| Bauwerk | Ort | Maße | Was es besonders macht |
|---|---|---|---|
| **Speicherstadt** | Hamburg, 1883 bis 1927 | 1,1 km lang nach der Kulturbehörde, 1,5 km nach dem Stadtmarketing, 150 bis 250 m breit [Q92, Q92b] | rote Backsteinblöcke an Kanälen, Welterbe |
| **Port House** | Antwerpen, 2016 | Glaskörper 111 × 24 × 21 m auf einer alten Feuerwache, zusammen 46 m hoch [Q93] | Sitz der Hafenverwaltung, sieht aus wie ein Schiffsbug |
| **Maeslantkering** | bei Rotterdam | zwei Tore von je 210 m, Arme von 237 m [Q94] | Sturmflutwehr, das die ganze Einfahrt schließt. Eine der größten beweglichen Anlagen der Welt° |
| **Kleine Meerjungfrau** | Kopenhagen, 1913 | lebensgroß | sitzt auf einem Stein an der Hafeneinfahrt [Q68] |

### 💬 Vorschlag: Liste für das Spiel

Alles eigene Entwürfe nach einem Bautyp. Ab Stufe 7 gibt es laut Konzept je Stufe eines zur Wahl. Bei neun Stufen reichen 18 Bauwerke für je zwei Möglichkeiten.

| Art | Bauwerk im Spiel | Kleiner Nutzen |
|---|---|---|
| Wahrzeichen | Museumsfrachter | Besucher, Einnahmen |
| Wahrzeichen | Großsegler mit vier Masten | Besucher |
| Wahrzeichen | Feuerschiff | Deko |
| Wahrzeichen | Backsteinleuchtturm an der Einfahrt | Deko, Licht bei Nacht |
| Wahrzeichen | rot-weißer Leuchtturm im Wasser | Deko, Licht bei Nacht |
| Wahrzeichen | hölzerner Tretkran | Deko |
| Wahrzeichen | Hammerkran einer alten Werft | Deko, Besucher |
| Wahrzeichen | Speicherzeile aus Backstein | kleines Lager für edle Ware |
| Wahrzeichen | Denkmal für die Hafenarbeiter | Deko |
| Wahrzeichen | alte Kaikrane mit Schuppen | Besucher |
| Großprojekt | Schwebefähre | Querung ohne Rampen, wenig Kapazität |
| Großprojekt | große Klappbrücke | lässt jede Höhe durch, stoppt den Verkehr |
| Großprojekt | Hubbrücke für Bahn und Straße | wie oben, für Züge |
| Großprojekt | hohe Schrägseilbrücke | viel Verkehr, viel Platz für Rampen |
| Großprojekt | Kreuzfahrtterminal mit Park auf dem Dach | mehr Fahrgäste |
| Großprojekt | Leitstand im Leuchtturm | Überblick über den Verkehr |
| Großprojekt | neues Hafenhaus auf altem Gebäude | Verwaltung |
| Großprojekt | Sturmflutwehr | Schutz bei Sturmflut, falls es die gibt |

- **Der Nutzen sollte klein bleiben.** Nach Leons Grundsatz gehört Technik in den Skilltree.
- **Brücken nicht nur als Belohnung:** Einfache Klapp- und Hubbrücken braucht der Spieler früher. Hier geht es um die große, besondere Ausführung.

## 11. Rechtslage: Was darf ein verkauftes Spiel zeigen?

**Einordnung, keine Rechtsberatung.** Vor dem Verkauf sollte jemand vom Fach auf die fertige Liste schauen.

### Das Wichtigste

1. **Wann ist etwas frei?** In der EU meist 70 Jahre nach dem Tod des Schöpfers. Auch Nachkriegsbauten können also geschützt sein, wenn sie eigenwillig gestaltet sind [Q61].
2. **Die Panoramafreiheit ist je Land verschieden.** Ein Spiel auf Steam wird überall verkauft, also zählt im Zweifel das strengste Land (eigene Einschätzung).
3. **In Deutschland gilt sie nicht für die Luft.** Der Bundesgerichtshof hat 2024 entschieden, dass Drohnenbilder geschützter Werke nicht darunter fallen. Frei ist nur, was man von öffentlichen Wegen aus sieht [Q60].
4. **Für Computerspiele fehlt in Deutschland ein Urteil.** Eine auf Spiele spezialisierte Kanzlei hält Nachbauten im Spiel zwar für möglich. Sie nennt aber Grenzen: nur Ansichten von öffentlichem Grund, möglichst originalgetreu, und der Spieler darf das Bauwerk nicht verunstalten oder zerstören [Q61, von 2015].

**Für PORTSIM (Ableitung):** Die Kamera ist frei, der Spieler setzt Bauwerke irgendwohin und reißt sie wieder ab. Damit sind mehrere dieser Bedingungen nicht erfüllt. Auf die Panoramafreiheit sollte sich das Spiel nicht verlassen.

### Länder im Vergleich

| Land | Gebäude | Kunstwerke, Denkmäler |
|---|---|---|
| **Deutschland** | frei, aber nur die Außenansicht vom öffentlichen Grund [Q60, Q61] | ebenso, wenn dauerhaft aufgestellt |
| **Niederlande** | großzügig, auch gewerblich, nur im Freien [Q62] | ebenso° |
| **Belgien** | seit 2016 erlaubt, außer Innenräume [Q64] | erlaubt |
| **Frankreich** | nur Privatpersonen ohne gewerblichen Zweck [Q63] | ebenso |
| **Dänemark** | frei, auch gewerblich [Q69] | nicht frei [Q69] |
| **USA** | Bilder von Gebäuden erlaubt, wenn sie von öffentlichem Ort sichtbar sind [Q65]. Bauten vor Dezember 1990 sind gar nicht geschützt [Q66] | **nicht** erlaubt [Q67] |

- **USA, Brücken:** Das Copyright Office trägt sie laut einem Anbieter von 3D-Modellen nicht als Werke ein [Q71, schwache Quelle].
- **USA, Marken:** In „Grand Theft Auto“ kam ein Klub vor, der an einen echten angelehnt war. Rockstar gewann den Streit um dessen Marke [Q70]. Verlassen sollte man sich darauf nur bei echter Verfremdung.

### Zwei Warnungen aus der Praxis

- **Kleine Meerjungfrau:** Sie sitzt seit 1913 am Hafen und ist trotzdem bis 2029 geschützt. Die Erben setzen das hart durch. Eine Zeitung gewann erst 2023 vor dem obersten Gericht, mit Verweis auf Parodie und Meinungsfreiheit [Q68, Q68b].
- **Freiheitsstatue:** Die US-Post zeigte auf einer Briefmarke die moderne Kopie aus Las Vegas und musste 3,5 Mio. Dollar zahlen [Q67]. Alt wirkende Denkmäler sind also nicht automatisch frei.

### Ampel für die Bauwerke aus Abschnitt 10

| | Was | Beispiele |
|---|---|---|
| **Grün** | allgemeine Bautypen als eigener Entwurf | Schwebefähre, Klappbrücke, Hubbrücke, rot-weißer Leuchtturm, Backsteinspeicher, Hammerkran, Tretkran, Großsegler, Stückgutfrachter |
| **Eher grün, trotzdem prüfen** | sehr alte Originale | Krantor, Alter Kran, Simon-Loschen-Turm, Roter Sand, Rickmer Rickmers. Bei Bauten um 1900 kann der Schöpfer erst nach 1956 gestorben sein |
| **Gelb** | Bauten des 20. Jahrhunderts | Köhlbrandbrücke, De Hef, Speicherstadt in den jüngeren Teilen, Cap San Diego |
| **Rot** | neue Architektur, moderne Kunst, Logos | Port House, Erasmusbrücke, Osanbashi, neue Köhlbrandbrücke, Kleine Meerjungfrau |

- **Port House als Rechenbeispiel (Ableitung):** Zaha Hadid starb 2016 [Q93b]. Der Schutz läuft damit bis Ende 2086.
- **Schiffe:** Der Rumpf eines Frachters ist eher Technik als Kunst. Name, Farben und Reedereizeichen sind das eigentliche Problem, das klärt R16.
- **Namen:** Geografische Namen wie „Hamburg“ oder „Köhlbrand“ sind unkritisch, Namen von Schiffen, Firmen und Gebäuden besser erfinden (eigene Einschätzung).

💬 **Vorschlag: eine einfache Regel für alle Sonderbauwerke**

1. Den Bautyp nehmen, nicht das Bauwerk.
2. Mindestens zwei echte Vorbilder mischen und eigene Maße, Farben und Details verwenden.
3. Einen eigenen Namen geben.
4. Keine Vorlage direkt nachzeichnen, auch keine Fotos als Textur.
5. Zu jedem Bauwerk kurz festhalten, welche Vorbilder es hat. Das hilft, wenn später jemand fragt.

**Gilt auch für den Köhlbrand auf der Hamburg-Karte:** eine eigene Schrägseilbrücke an derselben Stelle mit derselben Durchfahrtshöhe. Die Funktion ist frei, die Gestalt möglicherweise nicht.

## 12. Fürs Spiel

💬 **Vorschläge**

- **Weg zur Map,** später einmal je Hafen und ohne Handarbeit am Umriss:
  1. Gewässerflächen, Bruchkanten und Tiefen herunterladen, Datum und Quelle notieren.
  2. Ausschnitt festlegen, in Meter umrechnen.
  3. Abschnitte zusammenfügen, Kleinkram entfernen: Gräben, Stege, Pontons.
  4. Tiefen auf wenige Stufen vereinfachen, z. B. alle 2 m.
  5. Boden glätten und Hafenbauwerke weglassen.
- **Die Quelle gehört in die Mapdatei.** Jede Map trägt Felder für Quelle, Lizenz und Datenstand, auch im Workshop. Wer eine Map aus OpenStreetMap baut, kann sie dann korrekt kennzeichnen.
- **Echter Umriss, leeres Land.** Die heutigen Becken sind von Menschen gemacht und bleiben trotzdem drin, sonst erkennt niemand Hamburg wieder.
- **Brücke über den Köhlbrand von Anfang an da?** Entweder steht sie als einziger fester Bau auf der leeren Karte, oder der Spieler baut seine eigene. Mein Favorit ist die erste Möglichkeit: Sie gibt der Karte ein Gesicht und eine Aufgabe. Sie sollte aber eine eigene Schrägseilbrücke sein und kein Nachbau (Abschnitt 11).
- **Durchfahrtshöhe zählt vom Wasser aus.** Bei Niedrigwasser passt mehr durch. Fürs Spiel reicht ein fester Wert.
- **Gegenüberliegende Stadt als Kulisse.** Das Nordufer mit Landungsbrücken und Altona liegt auf der Karte, ist aber nicht bebaubar.
- **Weglassen:** 120 km Elbe, echte Gebäude, echtes Straßennetz, genaue Flurstücke, Tiefen in Dezimetern.

**Entscheidungen, die daraus für den Spieler entstehen:** Baue ich vor oder hinter der Brücke? Baggere ich tiefer oder nehme ich halb beladene Schiffe? Verfülle ich ein altes Becken für mehr Stellfläche?

**Offen für Leon**

1. Brücke über den Köhlbrand: steht sie schon?
2. Tutorial-Hafen: erfunden nach drei Vorbildern, oder ein echter wie Husum?
3. Start in Hamburg auf dem Kleinen Grasbrook, einverstanden?
4. Sonderbauwerke: Passt die Liste in Abschnitt 10, was fehlt, was kann weg?

## 13. Nicht gefunden, unsicher, Gegenprobe

### Korrigiert gegenüber dem ersten Durchgang

- **13,80 m Tiefgang** gilt nicht allgemein, sondern für Schiffe von 350 × 46 m, und das schon seit 2022. Für die größten sind es 13,10 m.
- **Tidehub:** 3,83 m statt einer unsicheren Spanne.
- **Kieldrecht-Schleuse:** war 2016 die größte der Welt, heute vermutlich nicht mehr°.
- **Niederlande:** Auch die Umrisse sind frei von Pflichten, das war vorher offen.

### Nicht gefunden oder nicht geprüft

- **Wassertiefe je Hafenbecken** in Hamburg. Im Transparenzportal der Stadt gab es dazu keinen Datensatz. Wahrscheinlich steht sie im DGM-W [Q17], dafür müsste man es herunterladen.
- **Lage und Größe der Hafenbahnhöfe,** dazu ein offener Datensatz der Gleise. Im Transparenzportal nicht gefunden.
- **Höhe der Kaimauern** als Zahl je Becken.
- **Gesamtfläche und Ausdehnung** von Antwerpen und Bremerhaven.
- **Umrisse für Bremerhaven und Duisburg** als offene Daten.
- **Belgien:** ob die Hafenbecken als Flächen vorliegen.
- **Deutsche Seekarten** und ihre Bedingungen. Vermutlich nicht nötig.
- **Beckenmaße und Kailänge von Husum und Büsum.**
- **Maße einiger Sonderbauwerke,** in den Tabellen vermerkt.
- **Neuere Urteile zu Gebäuden in Spielen.** Die Einschätzung der Kanzlei ist von 2015.

### Widersprüche

- **Köhlbrandbrücke:** 53 oder 55 m hoch, der Neubau 3,8 oder 5 km lang. Hier gilt die Stadt als bessere Quelle.
- **Hafenfläche:** 7.083 bis 7.200 ha je nach Jahr.
- **Begegnung der größten Schiffe** auf der Elbe, siehe Abschnitt 2.
- **Gleise in Altenwerder:** 9 in [R02], 7 mit je 720 m beim Hafen [Q52].

### Geprüfte Aussagen aus dem Konzept

| Aussage | Ergebnis |
|---|---|
| Hamburg könnte zu groß sein (Leon) | **Nein.** 16 × 16 km reichen, der Kern ist 12,5 × 3,8 km |
| Umrisse gibt es fertig als amtliche Vektordaten | **Ja,** geladen und gemessen |
| 400-m-Schiffe kommen bis 13,10 m Tiefgang ohne Rücksicht auf die Tide hinein | **Ja** [Q51] |
| Tiefen der Rotterdamer Zufahrt sind offene Daten | **Ja,** für Datensätze derselben Reihe ist CC0 angegeben |
| Sonderbauwerke als eigener Entwurf, kein genauer Nachbau | **Richtig so,** siehe Abschnitt 11 |

### Gegenprobe

Im zweiten Durchgang wurden die Quellen erneut geöffnet. Acht von zehn Zahlen sind so geprüft.

| Nr. | Zahl | Geöffnet | Ergebnis |
|---|---|---|---|
| 1 | Tidehub St. Pauli 3,83 m | Hafenbehörde, Bericht 2026 | bestätigt, erste Fassung war ungenau |
| 2 | 53 m und 73,5 m am Köhlbrand | Stadt Hamburg | bestätigt |
| 3 | 63 % der Seeschiffe unter der Brücke | Stadt Hamburg | bestätigt, Jahr 2024 ergänzt |
| 4 | 13,10, 15,40 und 14,10 m Tiefgang | Hafen Hamburg | bestätigt |
| 5 | 13,80 m Tiefgang | Hafen Hamburg, VerkehrsRundschau | **korrigiert** |
| 6 | Lizenz der Hamburger Gewässer | Transparenzportal, Geodatendienst | bestätigt |
| 7 | Lizenz der Umrisse in den Niederlanden | Kartendienst PDOK | ergänzt: CC0 |
| 8 | Weitergabepflicht bei OpenStreetMap | OpenStreetMap Foundation | bestätigt |
| 9 | Bremerhaven rund 5 km Kai | nicht erneut geöffnet | Summe der Bauabschnitte 4.918 m passt |
| 10 | Bayonne Bridge 215 Fuß | nicht erneut geöffnet | Hafenbehörde, Fachpresse und Wikipedia stimmen überein |

### Was noch lohnt

Ein dritter Durchgang ist aus meiner Sicht nicht nötig. Offen ist fast nur, was beim Bau der Map ohnehin anfällt: das DGM-W herunterladen und die Tiefen in den Becken ansehen. Das geht erst sinnvoll, wenn Leon den Bau freigibt.

## 14. Quellen

Alle abgerufen am 2026-12-27. **Auszug** bedeutet: nur der Textausschnitt aus der Suche wurde gelesen. **Geöffnet** heißt: die Seite selbst wurde im zweiten Durchgang gelesen.

| Nr. | Quelle | Herausgeber, Jahr | Gelesen |
|---|---|---|---|
| Q1 | [Nachhaltigkeitsbericht 2019/2020](https://www.hamburg-port-authority.de/fileadmin/user_upload/Geschaeftsbericht/Nachhaltigkeitsbericht_2020.pdf) | Hamburg Port Authority (HPA), 2020 | Auszug |
| Q2 | [Daten und Fakten 2016](https://www.hafen-hamburg.de/site/assets/files/164648/hhm_d-f_2016_de-7.pdf) | Hafen Hamburg Marketing (HHM), 2016 | Auszug |
| Q3 | [Broschüre Universalhafen Hamburg](https://epub.sub.uni-hamburg.de/epub/volltexte/2017/74580/pdf/universalhafen_broschuere.pdf) | HHM, im Archiv seit 2017 | Auszug |
| Q3b | [Port of Hamburg Magazine 2/2017](https://epub.sub.uni-hamburg.de/epub/volltexte/2017/72110/pdf/HHM_POHH_Magazin_deu_02_2017.pdf) | HHM, 2017 | Auszug |
| Q3c | [Hansahafen](https://www.hamburg.de/tourismus/hamburger-hafen/maritimes-erbe/hansahafen-357156) | hamburg.de | Auszug |
| Q4 | [Geschäftsbericht 2010](https://www.hamburg-port-authority.de/fileadmin/user_upload/HPA_Geschaeftsbericht2010.pdf) | HPA, 2011 | Auszug |
| Q5 | [Faltplan Hafen Hamburg](https://www.hafen-hamburg.de/site/assets/files/377236/hhm_faltplan_d_rz_x3-4.pdf) | HHM, Werte um 2018 | Auszug |
| Q5b | [Imagefolder](https://www.hamburg-port-authority.de/fileadmin/user_upload/HPA_Imagefolder_WEB_PDF.pdf) | HPA, Eigenwerbung | Auszug |
| Q6 | [Gewässerkundliche Information 2026](https://www.hamburg-port-authority.de/fileadmin/user_upload/Gewaesserkundliche_Information_2026.pdf) | HPA, 2026 | geöffnet |
| Q7 | [Hafen Hamburg in Zahlen](https://www.schifffahrtundtechnik.de/downloadfile/3746227/44225_2026_45_01_I_032-033_Hafen_Hamburg_125929_print.pdf) | Schifffahrt und Technik 1/2026 | Auszug |
| Q8 | [Bedeutung der Köhlbrandbrücke](https://www.hamburg.de/verkehr/neue-koehlbrandbruecke/bedeutung-1107774) | Stadt Hamburg | geöffnet |
| Q8b | [Köhlbrandbrücke](https://structurae.net/de/bauwerke/20000449) | Structurae | Auszug |
| Q8c | [Geschichte der Köhlbrandbrücke](https://www.hamburg.de/verkehr/neue-koehlbrandbruecke/geschichte-1107772) | Stadt Hamburg | Auszug |
| Q8d | [Köhlbrandbrücke](https://de.wikipedia.org/wiki/K%C3%B6hlbrandbr%C3%BCcke) | Wikipedia | Einleitung |
| Q9 | [Neue Köhlbrandbrücke](https://www.hamburg.de/verkehr/neue-koehlbrandbruecke) | Stadt Hamburg | geöffnet |
| Q9b | [Das ist die neue Köhlbrandbrücke](https://www.auto-motor-und-sport.de/verkehr/sehen-sie-einen-unterschied-das-ist-die-neue-koehlbrandbruecke-in-hamburg/) | auto motor und sport, 2026-06-12 | Auszug |
| Q9c | [Senat beschließt Neubaupläne](https://logistik-heute.de/news/hamburger-hafen-senat-beschliesst-neubauplaene-fuer-koehlbrandbruecke-100011.html) | Logistik heute, 2024 | Auszug |
| Q9d | [Sehenswürdigkeit Köhlbrandbrücke](https://www.hamburg.de/tourismus/sehenswuerdigkeiten/koehlbrandbruecke-341252) | hamburg.de | Auszug |
| Q9e | [Bürgerschaft stimmt Plänen zu](https://www.verkehrsrundschau.de/nachrichten/transport-logistik/hamburg-buergerschaft-stimmt-plaenen-fuer-neue-koehlbrandbruecke-zu-3522732) | VerkehrsRundschau, 2024-06-13 | Auszug |
| Q9f | [Neubau geplant](https://transport-online.de/news/hamburger-hafen-neubau-der-maroden-koehlbrandbruecke-geplant-158378.html) | Transport online, 2024 | Auszug |
| Q9g | [Siegerentwurf](https://www.hamburg.de/verkehr/neue-koehlbrandbruecke/siegerentwurf-1107770) | Stadt Hamburg | geöffnet |
| Q10 | [Tide](https://www.hafen-hamburg.de/en/portofhamburg/tide/) | HHM | Auszug |
| Q11b | [Größere Wassertiefen](https://www.verkehrsrundschau.de/nachrichten/transport-logistik/containerschiffe-koennen-in-der-elbe-groessere-wassertiefen-als-bisher-3917012) | VerkehrsRundschau, 2026-10-14 | geöffnet |
| Q11d | [Warum Containerriesen umsteuern](https://www.zdfheute.de/wirtschaft/hamburger-hafen-containerschiffe-abfertigung-kuenstliche-intelligenz-100.html) | ZDF, 2025-04-19 | Auszug |
| Q12 | [Hydro-Physische Gewässer ATKIS](https://suche.transparenz.hamburg.de/dataset/inspire-hh-hydro-physische-gewaesser-atkis-basis-dlm14), Stand 2026-10-25. Auch im [europäischen Katalog](https://inspire-geoportal.ec.europa.eu/srv/api/records/A1AA2D5C-1729-417B-8F56-5848A7229C2B) | Landesbetrieb Geoinformation und Vermessung Hamburg (LGV) | geöffnet, Daten ausgewertet |
| Q12b | [Hydro-Physische Gewässer ALKIS](https://suche.transparenz.hamburg.de/dataset/inspire-hh-hydro-physische-gewaesser-alkis14) | LGV | geöffnet |
| Q13 | [Port of Hamburg](https://en.wikipedia.com/wiki/Port_of_Hamburg) | Wikipedia, schwache Quelle | Auszug |
| Q13b | [Burchardkai](https://hhla.de/en/the-power-of-networks/automation/ctb-hamburg-container-terminal-burchardkai) | HHLA | Auszug |
| Q14 | [Text der Datenlizenz Deutschland Namensnennung 2.0](https://spdx.org/licenses/DL-DE-BY-2.0), [PDF](https://daten.gdz.bkg.bund.de/produkte/dtk/vk2500-lrk/2019/datenlizenz_deutschland_v2_0.pdf) | SPDX, Bundesamt für Kartographie und Geodäsie | Auszug, Pflichten vollständig |
| Q15 | [Digitales Höhenmodell Hamburg DGM 1](https://suche.transparenz.hamburg.de/dataset/digitales-hoehenmodell-hamburg-dgm-16), wird durch „Geländemodelle Hamburg - DGM“ ersetzt | LGV | geöffnet |
| Q15b | [Geländemodelle Hamburg, Bruchkanten](https://suche.transparenz.hamburg.de/dataset/gelaendemodelle-hamburg-bruchkanten1), Stand 2026-09-28 | LGV | geöffnet, Daten ausgewertet |
| Q16 | [whereabouts-hamburg](https://github.com/sHooPmyWooP/whereabouts-hamburg), Datei `data/hamburg-stadtteile.raw.geojson` | privates Projekt. Herkunft der Grenzen dort nicht genannt, nur zum Messen genutzt, nichts übernommen | ausgewertet |
| Q17 | [DGM-W 2022, Ästuar der Elbe](https://gdk.gdi-de.org/geonetwork/srv/api/records/2B180726-D52C-466D-B899-955B6F41475C) | Wasserstraßen- und Schifffahrtsverwaltung des Bundes | geöffnet |
| Q17c | [Hydro Portal des Hamburger Hafens](https://dhyg.de/images/fachbeitraege/DOI_10.23784_HN129-01.pdf) | Hydrographische Nachrichten | Auszug |
| Q17d | [DGM-W Unter- und Außenweser](https://gdk.gdi-de.org/geonetwork/srv/api/records/b5197961-56e8-4e7f-bc35-6596341f088e) | Bund | Auszug |
| Q17e | [Geodatennutzungsverordnung](https://www.gesetze-im-internet.de/geonutzv/BJNR054700013.html) | Bund, 2013 | geöffnet |
| Q18 | [Bathymetrie Binnengewässer, Dezember 2025](https://data.overheid.nl/dataset/73036-bathymetrie-nederland---binnenwateren-1-mtr--nederland---december-2025) | Rijkswaterstaat | Auszug |
| Q18b | [BGT](https://api.pdok.nl/kadaster/bgt/ogc/v1), [Wasserflächen](https://api.pdok.nl/kadaster/bgt/ogc/v1/collections/waterdeel) | Kadaster, Niederlande | geöffnet |
| Q19 | [CUSP](https://shoreline.noaa.gov/cusp.html), [Vortrag 2020](https://www.weather.gov/media/watercommunity/Webinar/2020Jan21/20200121_CUSP_Webinar.pdf) | NOAA | Auszug |
| Q19b | [CUSP Datenblatt](https://shoreline.noaa.gov/data/datasheets/cusp.html) | NOAA | Auszug |
| Q19c | [Port of New York, NY2301-CS-T](https://catalog.data.gov/dataset/coastal-mapping-program-of-port-of-new-york-ny-nj-ny2301-cs-t) | NOAA | Auszug, im Katalog als „non-public“ geführt, Downloadlink trotzdem genannt |
| Q19d | [ENC Direct to GIS](https://shoreline.noaa.gov/enc.html) | NOAA | Auszug |
| Q19e | [CUSP im Datenkatalog](https://catalog.data.gov/dataset/noaa-ngs-continually-updated-shoreline-product-cusp), [Nutzungsbedingungen](https://www.fisheries.noaa.gov/inport/item/60812/printable-form) | NOAA | Auszug |
| Q20 | [Licence and Legal FAQ](https://osmfoundation.org/wiki/Licence/Licence_and_Legal_FAQ) | OpenStreetMap Foundation | geöffnet |
| Q20b | [Attribution Guidelines](https://osmfoundation.org/wiki/Licence/Attribution_Guidelines) | OpenStreetMap Foundation, 2021 | geöffnet |
| Q20c | [FAQ, Fassung mit Änderungen](https://osmfoundation.org/wiki/Special:MobileDiff/10009), [Mailingliste 2017](https://lists.openstreetmap.org/pipermail/legal-talk/2017-December/008640.html) | OpenStreetMap Foundation, Mailingliste (schwache Quelle) | Auszug |
| Q20d | [Legal FAQ im Wiki](https://wiki.openstreetmap.org/wiki/Legal_FAQ) | OpenStreetMap-Wiki, ältere Fassung | Auszug |
| Q21 | [Lizenz der GRB](https://assets.vlaanderen.be/image/upload/v1681976168/GRB_open_data_licentie_fwbc3o.pdf) | Flandern | Auszug |
| Q21b | [GRBgis](https://www.vlaanderen.be/datavindplaats/catalogus/grbgis) | Digitaal Vlaanderen | Auszug |
| Q21c | [Tiefen vor der flämischen Küste](https://metadata.vlaanderen.be/srv/api/records/dbed4638-37d2-4e8c-b502-f925183f2ee3) | Flandern | Auszug |
| Q21d | [Modellicentie Gratis Hergebruik](https://www.vlaanderen.be/digitaal-vlaanderen/onze-diensten-en-platformen/open-data/voorwaarden-voor-het-hergebruik-van-overheidsinformatie/modellicentie-gratis-hergebruik) | Flandern | Auszug |
| Q22 | [Google Maps, Zusatzbedingungen](https://www.google.com/intl/ha/help/terms_maps/), Stand 2026-01-27, [frühere Fassung 2022](https://google.cn/help/terms_maps?hl=en_US) | Google | Auszug |
| Q22b | [Google Earth, Zusatzbedingungen](https://www.google.com/help/terms_maps-earth/), Stand 2025-06-04 | Google | Auszug |
| Q23 | [Large Locks in the Port of Antwerp](https://porteconomicsmanagement.org/?p=6582) | Port Economics, Management and Policy | Auszug |
| Q24 | [Port of Antwerp](https://en.wikipedia.com/wiki/Port_of_Antwerp) | Wikipedia | Auszug |
| Q25 | [Kieldrecht Lock](https://en.wikipedia.org/wiki/Kieldrecht_Lock) | Wikipedia | Auszug |
| Q25b | [Geschichte des Hafens](https://portofantwerpbruges.com/en/our-port/world-port/history-port-antwerp) | Port of Antwerp-Bruges | Auszug |
| Q26 | [Seaport Infrastructure Belgium](https://www.go-international.at/export-know-how/branchenreports/belgien-IO-seaport-infrasructure.pdf) | Außenwirtschaft Austria | Auszug |
| Q27 | [Nautical draught and tides](https://www.portofantwerpbruges.com/en/shipping/maritime-services/nautical-draught-and-tides) | Port of Antwerp-Bruges | Auszug |
| Q28 | [Sanierung der Kajen](https://www.rathaus.bremen.de/sixcms/media.php/13/20251209_top_55_Sanierung_Kajen_Infrastruktur_Containerterminals_N2.pdf) | Senat Bremen, 2025-12-09 | Auszug |
| Q29 | [Baugeschichte der Stromkaje](https://core.ac.uk/download/326241219.pdf) | Fachaufsatz, um 2005 | Auszug |
| Q30 | [Hafengruppe Bremerhaven, Anlage 1](https://www.transparenz.bremen.de/sixcms/media.php/176/VVHB-VVHB000000381_VVHB-ABL2011-0048-20110101-SF-A001.pdf) | Land Bremen, 2011 | Auszug |
| Q31 | [Terminal Services Guide 2020](https://www.panynj.gov/content/dam/port/customer-library-pdfs/terminal-services-guide-2020.pdf). Frühere Höhe: [Wikipedia](https://Www.wikipedia.org/wiki/Port_of_New_York_City) | Port Authority of New York and New Jersey | Auszug |
| Q32 | [Volumes Continue to Grow](https://njtpa.org/blog/port-of-ny-nj-volumes-continue-to-grow/) | North Jersey Transportation Planning Authority | Auszug |
| Q33 | [Port Master Plan 2050](https://www.monroecounty.gov/files/leg/R22-0226/NYNJPA_port-master-plan-2050.pdf) | Port Authority of New York and New Jersey | Auszug |
| Q34 | [Port Authority](https://baruch.cuny.edu/nycdata/infrastructure/port_authority.html) | Baruch College | Auszug |
| Q35 | [Containerports](https://www.ajot.com/premium/ajot-now-ranked-no-2-among-us-containerports-new-york-new-jersey-ready-to-sustain-success/P1) | American Journal of Transportation | Auszug |
| Q35b | [Port Newark](https://Www.Wikipedia.org/wiki/Port_Newark) | Wikipedia | Auszug |
| Q36 | [PNCT thinking big](https://www.freightwaves.com/news/pnct-thinking-big) | FreightWaves | Auszug |
| Q37 | [Faktenblatt Waltershofer Hafen](https://www.hamburg-port-authority.de/fileadmin/user_upload/bauprojekte/Transformation-Waltershofer-Hafen/Faktenblatt_Transformation_Waltershofer_Hafen.pdf) | HPA | Auszug |
| Q37b | [Transforming the Waltershofer Hafen](https://www.hafen-hamburg.de/en/portofhamburg/transforming-the-waltershofer-hafen/) | HHM | Auszug |
| Q38 | [Studie Westküstenhäfen, Kurzfassung](https://www.ihk.de/blueprint/servlet/resource/blob/5720260/1553a9f7f412a7bc65c15e8225785463/kurzfassung-studie-westkuestenhaefen-data.pdf) | IHK, um 2022 | Auszug |
| Q39 | [Hafen- und Logistikkonzept Schleswig-Holstein, Anhang](https://transparenz.schleswig-holstein.de/dataset/590a4fed-4d01-49df-a6c1-603c72ea2b9e/resource/d2507930-3535-482f-99cc-6f8151e28ea4/download/hafen-und-logistikkonzept-annex-i-und-ii.pdf) | Fraunhofer CML | Auszug |
| Q40 | [Die niedersächsischen Häfen im Profil](https://www.mw.niedersachsen.de/download/159619/Die_Niedersaechsischen_Haefen_im_Profil_Zahlen_-_Daten_-_Fakten.pdf) | Land Niedersachsen | Auszug |
| Q40b | [Die niedersächsischen Häfen im Profil, ältere Fassung](https://www.mw.niedersachsen.de/download/97523/Die_Niedersaechsischen_Haefen_im_Profil.pdf) | Land Niedersachsen | Auszug |
| Q41 | [Husum](https://shipnext.com/port/5824882cc9c19c0be8d8cbe1) | ShipNext | Auszug |
| Q41b | [Husum](https://de.wikivoyage.org/wiki/Husum) | Wikivoyage, schwache Quelle | Auszug |
| Q42 | [Positionspapier Westküstenhäfen](https://www.ihk.de/schleswig-holstein/standortpolitik/wirtschaftspolitik/maritime-wirtschaft/zukunftsfaehigkeit-der-landeseigenen-westkuestenhaefen-5902994) | IHK Flensburg | Auszug |
| Q43 | [Husum will Fahrrinne ausbessern](https://transport-online.de/news/hafen-zu-viel-schlick-husum-will-fahrrinne-ausbessern-154074.html) | Transport online, 2023 | Auszug |
| Q44 | [Perspektive der Häfen sichern](https://www.ihk.de/schleswig-holstein/ihk-magazin/verkehr-infrastruktur/perspektive-der-haefen-sichern-5657254) | IHK Schleswig-Holstein | Auszug |
| Q44b | [Studie Westküstenhäfen, Langfassung](https://www.ihk.de/blueprint/servlet/resource/blob/5720254/5eb76fc7ec43325929126f09d8295d51/langfassung-studie-westkuestenhaefen-data.pdf) | IHK, um 2022 | Auszug |
| Q45 | [Hafen Husum](https://www.schleswig-holstein.de/DE/landesregierung/ministerien-behoerden/VII/Presse/PI/2026/III_2026/260814_Hafen_Husum) | Land Schleswig-Holstein, 2026-08-14 | Auszug |
| Q46 | [Surveying and Mapping Law](https://www.lexiscn.com/law/law-english-1-3063696-T.html?eng=0) | Übersetzung, Fassung 2017 | Auszug |
| Q47 | [Navigating China's Digital Map Regulations](https://en.zhonglun.com/research/articles/54675.html) | Kanzlei Zhong Lun | Auszug |
| Q48 | [Coastal Zones 2018](https://land.copernicus.eu/api/en/products/coastal-zones/coastal-zones-2018) | Copernicus | Auszug |
| Q48b | [Coastal Zones im EEA-Katalog](https://sdi.eea.europa.eu/catalogue/srv/api/records/205e2db2-4e35-4b1b-bf84-271c4a82248c) | Europäische Umweltagentur | Auszug |
| Q48c | [Mapping Europe's coasts](https://land.copernicus.eu/en/use-cases/mapping-europes-coasts-with-copernicus-land/mapping-europes-coasts-with-copernicus-land) | Copernicus | Auszug |
| Q49 | [Facts and Figures 2023](https://cdn.uc.assets.prezly.com/e3059d65-e091-41b7-984b-c3937cdda79a/-/inline/no/BROCHURE_Facts%20&%20figures%20booklet%202023_EN.pdf) | Port of Antwerp-Bruges, Werte 2022 | Auszug |
| Q50 | [Port of Hamburg Magazine 3/2025](https://www.hafen-hamburg.de/site/assets/files/685380/hhm_pohh-magazin_03-2025_eng_final.pdf) | HHM, 2025 | Auszug |
| Q51 | [Fairway adjustment](https://www.hafen-hamburg.de/en/portofhamburg/fairway-adjustment/) | HHM, Stand 2022 | geöffnet |
| Q52 | [Container Terminal Altenwerder](https://www.hafen-hamburg.de/en/address/hhla-container-terminal-altenwerder-gmbh-7944/) | HHM | Auszug |
| Q53 | [Container Terminal Altenwerder](https://en.wikipedia.org/wiki/Container_Terminal_Altenwerder) | Wikipedia, schwache Quelle | Auszug |
| Q54 | [Gleise und Bahnhofsteile, Vertriebsthemen 2022](https://www.hamburg-port-authority.de/fileadmin/system/download/hafenbahn/de/Downloads_Hafenbahn/Vertriebsthemen-Kombi_April2022.pdf) | HPA | Auszug |
| Q54b | [Lokabstellplätze](https://www.hamburg-port-authority.de/fileadmin/system/download/hafenbahn/de/Nutzungsbedingungen_Hafenbahn/HPA-NBS-BT_Anlage_8a_Lokabstellplaetze_052021.pdf) | HPA, 2021 | Auszug |
| Q55 | [Hamburger Hafenbahn](https://tu-dresden.de/bu/verkehr/ibv/ressourcen/dateien/bsk/2023_Hamburger-Hafenbahn.pdf) | Vortrag an der TU Dresden, 2023 | Auszug |
| Q56 | [Tracks with tradition](https://www.hafen-hamburg.de/en/hinterland/tracks-with-tradition/) | HHM | Auszug |
| Q57 | [Port of Hamburg Magazine 4/2015](https://epub.sub.uni-hamburg.de/epub/volltexte/2016/52333/pdf/FINAL_PoH_Magazine_4_15_DE.pdf) | HHM, 2015, Eigenwerbung | Auszug |
| Q58 | [Facts and Figures 2021](https://www.portofrotterdam.com/sites/default/files/2022-06/facts-and-figures-port-of-rotterdam.pdf) | Port of Rotterdam, 2022 | Auszug |
| Q58b | [Fakten und Zahlen](https://www.portofrotterdam.com/sites/default/files/2022-06/fakten-und-zahlen-rotterdamer-hafen.pdf). 89 km nennt [Ship Technology](https://ship-technology.com/?p=7730) | Port of Rotterdam, 2022 | Auszug |
| Q60 | [Bundesgerichtshof zu Drohnenaufnahmen, I ZR 67/23](https://www.lto.de/recht/hintergruende/h/bgh-i-zr67-23-panoramafreiheit-drohne-perspektive-menschliches-auge), Leitsatz im [Betriebs-Berater](https://betriebs-berater.ruw.de/wirtschaftsrecht/urteile/ueber-alle-Berge-46836) | Legal Tribune Online, 2024 | Auszug |
| Q61 | [Freedom of panorama for video games](https://www.osborneclarke.com/insights/what-freedom-of-panorama-means-for-video-games) | Kanzlei Osborne Clarke, 2015-07-14 | geöffnet |
| Q62 | [Gebäude in Spielen, Niederlande](https://www.create.ac.uk/?p=27520) | CREATe, Universität Glasgow | Auszug |
| Q63 | [Law vs. imagination](https://codozasady.pl/en/p/prawo-kontra-wyobraznia) | Kanzleiblog In Principle | Auszug |
| Q64 | [Freedom of Panorama in Europe](https://meta.wikimedia.org/wiki/EU_policy/Studies/FoP2/), Jahr der Regel: [Wikipedia](https://en.wikipedia.org/wiki/Freedom_of_panorama) | Wikimedia, Gutachten | Auszug |
| Q65 | [17 U.S. Code § 120](https://www.law.cornell.edu/uscode/text/17/120) | Cornell Law School | geöffnet |
| Q66 | [Augmented reality games and buildings](https://fkks.com/news/are-augmented-reality-games-liable-for-depictions-of-buildings-trademarks-o) | Kanzlei Frankfurt Kurnit | Auszug |
| Q67 | [A Mermaid Has No Tears](https://www.airdberlis.com/insights/publications/publication/a-mermaid-has-no-tears-danish-court-rules-zombie-cartoon-and-face-masked-photo-infringe-copyright-in-the-little-mermaid-statue) | Kanzlei Aird Berlis, 2022 | Auszug |
| Q68 | [Danish Supreme Court, Little Mermaid](https://www.ksat.com/news/world/2023/05/17/danish-supreme-court-says-newspaper-did-not-violate-copyright-of-little-mermaid-statue) | AP, 2023-05-17 | Auszug |
| Q68b | [Entscheidung zur Kleinen Meerjungfrau](https://domstol.dk/hoejesteret/decided-cases-eu-law/2023/5/cartoon-and-photo-of-the-little-mermaid-did-not-infringe-copyright) | Oberstes Gericht Dänemark, 2023 | Auszug |
| Q69 | [Freedom of panorama](https://en.wikipedia.org/wiki/Freedom_of_panorama) | Wikipedia | Auszug |
| Q70 | [Grand Theft Architecture](https://btlj.org/data/articles2015/vol25/25_1_AR/25-berkeley-tech-l-j-0429-0464.pdf) | Berkeley Technology Law Journal, 2010 | Auszug |
| Q71 | [3D Licensing Guide](https://kitbash3d.com/pages/3d-licensing-guide-film-tv-game-studios) | KitBash3D, Anbieter von Modellen | Auszug |
| Q72 | [Rethebrücke](https://de.wikipedia.org/wiki/Rethebr%C3%BCcke) | Wikipedia | Einleitung |
| Q73 | Wikipedia, Einleitungen: [Erasmusbrücke](https://de.wikipedia.org/wiki/Erasmusbr%C3%BCcke), [Rotterdam (Schiff)](https://de.wikipedia.org/wiki/Rotterdam_(Schiff,_1959)), [Krantor](https://de.wikipedia.org/wiki/Krantor_(Danzig)), [Alter Kran](https://de.wikipedia.org/wiki/Alter_Kran_(L%C3%BCneburg)) | Wikipedia | Einleitung |
| Q74 | [Koningshavenbrug](https://structurae.net/en/structures/konigshavenbrug) | Structurae | Auszug |
| Q74b | [De Hef](https://en.wikipedia.org/wiki/De_Hef) | Wikipedia | Auszug |
| Q75 | [Botlekbrug, Infografik](https://open.rws.nl/publish/pages/67985/rws_infographic_botlekbrug_eng.pdf) | Rijkswaterstaat | Auszug |
| Q76 | [Porta d'Europa](https://structurae.net/en/structures/la-porta-d-europa-bridge) | Structurae | Auszug |
| Q76b | [Fachaufsatz zur Brücke](https://structurae.net/literature/journal-article/porta-d-europa-bascule-bridge-in-barcelona-spain) | Structural Engineering International, 2000 | Auszug |
| Q77 | [Transporter Bridges](https://www.gracesguide.co.uk/Category:Transporter_Bridges), Baujahre: [Wikipedia](https://en.wikipedia.org/wiki/Transporter_bridge) | Grace's Guide | Auszug |
| Q77b | [Schwebefähren](https://structurae.net/fr/ouvrages/ponts/ponts-transbordeurs) | Structurae | Auszug |
| Q77c | [Zweefveer](https://www.kusee.nl/zweefveer/e-01-algemeen.html) | private Fachseite | Auszug |
| Q77d | [Newport Transporter Bridge](https://www.newport.gov.uk/transporterbridge) | Stadt Newport | Auszug |
| Q78 | [Osanbashi](https://translate-es.city.yokohama.lg.jp/lang/overseas/port/cruise/terminal_info.html) | Stadt Yokohama | Auszug |
| Q78b | [Daikoku Pier](https://translate-th.city.yokohama.lg.jp/lang/overseas/port/cruise/terminal_info.html) | Stadt Yokohama | Auszug |
| Q79 | [MSC Cruise Terminal](https://www.dezeen.com/2026/09/16/arquitectonica-msc-cruise-terminal-port-miami/) | Dezeen, 2026-09-16 | Auszug |
| Q80 | [Six of the best cruise terminals](https://www.traveller.com.au/six-of-the-worlds-best-cruise-terminals-h14vys) | Traveller | Auszug |
| Q81 | [Cruise ship terminals](https://www.foxnews.com/travel/mind-blowing-cruise-ship-terminals.amp) | Fox News, um 2013 | Auszug |
| Q82 | [Roter Sand](https://en.wikipedia.org/wiki/Roter_Sand) | Wikipedia | Auszug |
| Q83 | [Großer Leuchtturm](https://structurae.net/de/bauwerke/grosser-leuchtturm) | Structurae | Auszug |
| Q84 | [Die höchsten Leuchttürme](https://www.ingenieur.de/technik/fachbereiche/rekorde/die-hoechsten-leuchttuerme-der-welt-waechter-der-kuesten-meisterwerke-der-architektur/), Funktion: [Wanderlust](https://www.wanderlust.co.uk/content/world-most-stunning-lighthouses/) | ingenieur.de, 2023 | Auszug |
| Q85 | [Cap San Diego](https://www.hafen-hamburg.de/en/vessels/cap-san-diego-21433/) | HHM | Auszug |
| Q85b | [Übernachten auf der Cap San Diego](https://www.hamburg.de/tourismus/hamburger-hafen/schiffe/uebernachten-cap-san-diego-361556) | hamburg.de | Auszug |
| Q85c | [Schiffsliste 2026](https://www.hamburg.de/resource/blob/1159822/4f0a6ffa796a4a5364a46babddfdc46b/d-offizielle-schiffsliste-2026-data.pdf) | Stadt Hamburg, 2026 | Auszug |
| Q86 | [Peking](https://www.yacht.de/yachten/klassiker/museums-grosssegler-peking-ein-buchstabe-machte-den-unterschied/) | Yacht | Auszug |
| Q87 | [Rickmer Rickmers](https://www.hafen-hamburg.de/en/vessels/rickmer-rickmers-22732/) | HHM | Auszug |
| Q87b | [130 Jahre Rickmer Rickmers](https://www.yacht.de/yachten/klassiker/130-jahre-rickmer-rickmers-die-bewegte-geschichte-von-hamburgs-gruenem-windjammer/) | Yacht | Auszug |
| Q88 | [MS Bleichen](https://www.hamburg.de/tourismus/hamburger-hafen/schiffe/ms-bleichen-337616), Baujahr: [Yacht](https://www.yacht.de/en/travel-and-charter/germany/germany-museum-ships-and-maritime-museums-from-a-to-z/) | hamburg.de | Auszug |
| Q89 | [Historische Schiffe](https://www.hamburg.de/tourismus/hamburger-hafen/maritimes-erbe/historische-schiffe) | hamburg.de | Auszug |
| Q90 | [Titan Crane](https://asce.org/about-civil-engineering/history-and-heritage/historic-landmarks/titan-crane) | American Society of Civil Engineers | Auszug |
| Q91 | [Historische Hafenkrane](https://en.wikipedia.org/wiki/List_of_historical_harbour_cranes) | Wikipedia | Auszug |
| Q92 | [Das Welterbe erklärt](https://www.hamburg.de/politik-und-verwaltung/behoerden/behoerde-fuer-kultur-und-medien/themen/unesco-welterbe/welterbe-erklaert-speicherstadt-105900) | Kulturbehörde Hamburg | Auszug |
| Q92b | [Speicherstadt, Facts and Figures](https://marketing.hamburg.de/fact-sheet-unesco-world-heritage-speicherstadt-und-kontorhausdistrict-with-chilehaus.html) | Hamburg Marketing | Auszug |
| Q93 | [Port House](https://www.zaha-hadid.com/?p=12007) | Zaha Hadid Architects | Auszug |
| Q93b | [Port Authority Building](https://wikiwand.com/en/articles/Port_Authority_Building_(Antwerp)) | Wikipedia über Wikiwand | Auszug |
| Q94 | [Maeslantkering](https://graphsearch.epfl.ch/en/concept/352321/concepts) | EPFL, Wikipedia-Text | Auszug |
