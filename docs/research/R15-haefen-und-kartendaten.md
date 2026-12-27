# R15 Echte Häfen und Kartendaten, zuerst Hamburg

Stand 2026-12-27 · Bearbeitet von Claude · Auftrag: [AUFTRAEGE.md](AUFTRAEGE.md), Regeln: [README](README.md)

Erster Durchgang, das Webkontingent ist aufgebraucht. Fast alle Quellen sind nur als Textauszug aus der Suche gelesen. Die Gegenprobe durch erneutes Öffnen fehlt noch. Was offen ist, steht in Abschnitt 11.

**Lesehilfe**

- `[Q1]` verweist auf die Quellenliste in Abschnitt 12, `[R01]` und so weiter auf die anderen Dokumente.
- **Ableitung:** selbst gerechnet, mit Rechenweg.
- **Eine Quelle:** nicht unabhängig bestätigt.
- `💬 Vorschlag:` ist eine Idee fürs Spiel und keine Tatsache.
- `°` heißt: allgemeine Einordnung ohne Beleg.
- Die Aussagen zu Lizenzen sind eine Einordnung und keine Rechtsberatung.

## 1. Kurzfassung

- **Ganz Hamburg passt auf eine Karte von 16 × 16 km.** Das ist die Größe, die [R05] für machbar hält. Nur der Westen von Finkenwerder fällt weg. Gemessen an den Grenzen der Stadtteile (Abschnitt 3).
- **Hamburg ist also nicht zu groß.** Der Kern mit Steinwerder, Kleinem Grasbrook, Veddel und Waltershof ist nur 12,5 × 3,8 km groß.
- 💬 **Vorschlag:** Start auf dem Kleinen Grasbrook mit etwa 2 × 2 km, danach Steinwerder und Waltershof. Der erste „Ausschnitt von Hamburg“ wäre 8 × 6 km und enthält die Stadtteile aller vier heutigen Containerterminals.
- **Die Köhlbrandbrücke ist eine natürliche Schranke.** Darunter passen nur Schiffe bis 53 m Höhe [Q8]. Altenwerder liegt dahinter, Waltershof davor. Der Neubau soll 73,5 m bekommen [Q9]. Das ist ein fertiger Meilenstein.
- **Niemand muss Hamburg abzeichnen.** Es gibt die Gewässer als amtliche Vektordaten im echten Maßstab. Die Lizenz erlaubt Verkauf und Veränderung, verlangt wird ein Quellenvermerk samt Hinweis auf die Änderung [Q12, Q14].
- **Auch die Tiefen der Unterelbe gibt es** als Geländemodell des Bundes, als offene Daten gekennzeichnet [Q17]. Ob die Hafenbecken vollständig enthalten sind, ist ungeprüft.
- **Andere Länder:** Niederlande und USA sehr gut, Flandern gut, China schlecht. Shanghai würde ich nicht als echte Karte einplanen.
- **OpenStreetMap nur als Notlösung.** Kommerziell erlaubt, aber eine daraus abgeleitete Kartendatei muss man auf Anfrage unter derselben Lizenz herausgeben [Q20c]. **Google Maps und Google Earth scheiden aus** [Q22].
- **Tutorial-Hafen:** Husum passt erstaunlich genau auf Leons Beschreibung: alt, klein, mit Klappbrücke der Bahn, verschlickt, sanierungsbedürftig. Nur für größere Schiffe ist er zu flach (Abschnitt 7).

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
| Mittlerer Tidehub | 3,75 bis 3,83 m | [Q6, Q7] |
| Strömung durch die Tide | rund 2,5 Knoten, also 4,6 km/h | [Q10], eine Quelle |

### Tide genauer

- Mittleres Hochwasser 2,15 bis 2,19 m über Normalhöhennull, mittleres Niedrigwasser 1,62 bis 1,64 m darunter. Macht 3,77 bis 3,83 m [Q6]. Der Auszug zeigt nicht eindeutig, welcher Wert zu welchem Pegel oder Zeitraum gehört.
- Die Extreme der Jahre 2021 bis 2025: höchstes Hochwasser 5,87 m über Normalhöhennull (Februar 2022), niedrigstes Niedrigwasser 3,50 m darunter (Oktober 2023) [Q6]. Zwischen Sturmflut und Extremebbe liegen also **über 9 m** (Ableitung: 5,87 + 3,50 = 9,37). Kaimauern müssen das aushalten.

### Tiefe: wie große Schiffe hineinkommen

| Stand | Ohne Rücksicht auf die Tide | Mit der Flut herein | Mit der Tide hinaus | Quelle |
|---|---|---|---|---|
| vor der Vertiefung, Schiffe der größten Breite | 11,40 m | 13,60 m | n. g. | [Q11] |
| nach der Freigabe 2022, 400 m lang, bis 62,5 m breit | 13,10 m | 15,40 m | 14,10 m | [Q11] |
| seit 2026-11-17 laut Ankündigung | bis 13,80 m | nicht gefunden | nicht gefunden | [Q11b, Q11c] |

- Die Fahrrinne selbst ist rund 15,20 m tief [Q11d, eine Quelle].
- An einer einzigen Stelle können sich zwei der größten Schiffe begegnen [Q11d].
- **Folge für R12:** „Für die größten Schiffe wird es schwieriger“ stimmt. Sie kommen, aber nicht voll beladen, und Hapag-Lloyd wollte seine größten Schiffe 2025 nach Wilhelmshaven verlegen [Q11d]. Unmöglich ist Hamburg für sie nicht: 2025 fuhr ein Schiff mit 24.136 TEU und 14,1 m Tiefgang auf der Elbe [Q11e].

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
- **Nur etwa ein Sechstel der Kaimauern gehört den Containern** (Ableitung: 7,5 von 43 km = 17,5 %). Der Rest verteilt sich auf viele kleine Nutzungen. Genau das macht die Karte interessant.

### Brücken und Straßen, die man kennen muss

**Köhlbrandbrücke:** die Verbindung von Ost nach West.

| | Heute | Neubau |
|---|---|---|
| Durchfahrtshöhe | 53 m [Q8] (Structurae nennt 55 m [Q8b]) | 73,5 m [Q9] |
| Länge samt Rampen | 3.618 m [Q8b] | 3,8 km [Q9]. Eine Zeitschrift nennt rund 5 km [Q9b] |
| Größte Spannweite | 325 m [Q8b] | nicht gefunden |
| Türme | 98 m hoch [Q8b] | nicht gefunden |
| Verkehr | rund 31.000 Fahrzeuge am Werktag, davon über 10.000 Lkw [Q8]. 2024 hieß es 34.000 und 12.700 [Q9c] | |
| Kosten | | 4,4 bis 5,3 Mrd. € [Q9c] |
| Fertig | seit 1974 | Der Beschluss von 2024 nennt 2042 [Q9c], eine Seite der Stadt „vor 2040“ [Q9d] |

- 63 % aller Seegüterschiffe im Hafen fahren unter ihr durch [Q9]. Die Durchfahrt trifft also nicht nur Containerschiffe.
- Von der größeren Höhe würden laut einer Debatte 2024 etwa 100 Schiffe im Jahr profitieren [Q9e]. **Die Rampen kosten mehr Platz als das Tor selbst:** 20 m mehr Höhe verlängern das ganze Bauwerk.
- **Autobahnen:** Die A7 läuft im Westen durch den Elbtunnel, die Köhlbrandbrücke ist ihr Zubringer [Q8c]. Im Osten liegt die A1. Die geplante A26-Ost soll beide im Süden verbinden [Q9f].
- **Kattwyk- und Rethebrücke** sind bewegliche Brücken weiter südlich°. Die Rethebrücke ist laut Hafenbehörde die größte Doppelklappbrücke Europas und lässt jede Schiffshöhe durch [Q5b].

## 3. Hamburg als Map: Wie groß, welcher Ausschnitt?

### So wurde gemessen

Grundlage sind die Grenzen der Hamburger Stadtteile als Vektordaten aus einem öffentlichen Lernspiel-Projekt [Q16]. Vermutlich stammen sie aus amtlichen Daten, das Projekt nennt die Herkunft aber nicht. Umgerechnet in UTM Zone 32, die Maße sind die äußersten Punkte in Ost-West und Nord-Süd. **Einschränkung:** Stadtteilgrenzen sind keine Hafengrenzen. Sie enthalten Wasser und auch Wohngebiete.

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
| **Start** | etwa 2 × 2 km auf dem Kleinen Grasbrook | Alter Hafenteil mit kurzen Becken°. Am Hansahafen stehen heute noch historische Kaianlagen mit Kränen und Hafenbahn auf rund 10 ha [Q3c]. Passt zu kleinen Seeschiffen |
| **1. Ausbau** | Steinwerder, 7,4 km² | Größere Becken°, Werft gegenüber den Landungsbrücken (R10), ein Kreuzfahrtterminal [Q5] |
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
| **Rotterdam** | Industrie, Rohre, offene See, größte Schiffe | zieht sich sehr weit am Fluss entlang° | Tiefen ja [Q18], Umrisse vermutlich ja | große Map, wenn Flüssiggut steht |
| **New York** | Buchten, Brücken, Stadtkulisse, Kreuzfahrt | Terminals weit verstreut | ja [Q19] | reizvoll für später |
| **Antwerpen** | riesige Seeschleusen, Becken mit festem Wasserstand | Schleusen müssen im Spiel gut funktionieren | ja, mit Prüfung [Q21] | erst nach den Schleusen |
| **Duisburg** | der Binnenhafen schlechthin | keine Seeschiffe, Leon weniger wichtig | nicht geprüft | Binnenhafen-Map |
| **Shanghai** | größter Containerhafen | Daten und Recht | nein, siehe Abschnitt 8 | nur Ziel, oder erfundene Karte nach diesem Vorbild |

## 5. Steckbriefe

### Rotterdam
- 27.384 Seeschiffe 2025, fast die Hälfte des Umschlags ist Flüssiggut, fünf Raffinerien, rund 1.500 km Rohrleitungen, Maasvlakte 2 mit 2.000 ha im Meer [R01].
- Tidehub nur etwa 1 m, deshalb ohne Schleusen gebaut [Q23]. Das ist ein klarer Unterschied zu Hamburg und Antwerpen.
- **Fürs Bauen:** Wasser tief, Fläche weit, Rohre und Tanks. Gesamtfläche und Länge: nicht gefunden.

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

💬 **Vorschlag zur Tide:** Wasserstand als einen Wert je Becken anlegen, auch wenn er anfangs konstant bleibt. Dann lässt sich die Tide später zuschalten, ohne die Welt umzubauen. Bei fast 4 m Hub in Hamburg würde man sie deutlich sehen: Schiffe steigen und sinken am Kai um mehr als eine Containerhöhe.

## 7. Vorbild für den Tutorial-Hafen

Gesucht: klein, alt, etwas heruntergekommen, voll funktionsfähig, am Meer.

| | **Husum** | **Büsum** | **Brake** |
|---|---|---|---|
| Lage | Nordsee, Tide | Nordsee | Weser, 26 km oberhalb der Mündung [Q40] |
| Umschlag | 203.476 t im Jahr der Studie (vermutlich 2021), früher über 300.000 t [Q38, Q39] | 172.693 t [Q38] | nicht gefunden |
| Güter | Futter, Dünger, Getreide, Raps [Q38] | Baustoffe, Getreide, dazu Fisch [Q38] | Getreide und Futter, Dünger, Holz, Schwefel [Q40] |
| Besonderheit | Innen- und Außenhafen, getrennt durch eine Klappbrücke der Bahn [Q41] | größte Kutterflotte Schleswig-Holsteins und zwei Werften [Q42, Zuordnung aus dem Zusammenhang] | Schiffe bis 270 m Länge, sechs Großschiffsplätze auf 1.623 m Kai [Q40] |
| Zustand | verschlickt, Ziel sind nur 3,5 m unter Normalhöhennull [Q43]. Kai, Zufahrten und Gleisanschluss sollen wiederhergestellt werden [Q44] | Kaianlagen mit zu geringer Tragkraft [Q42] | im Betrieb |

- **Husum ist fast die Vorlage aus dem Konzept.** Der Innenhafen liegt mitten in der Stadt und dient der Freizeit, der Außenhafen arbeitet [Q45]. Ein Baggerprojekt für den Außenhafen wird seit August 2026 geprüft [Q45].
- **Problem:** Dort kommen nur kleine Küstenschiffe hinein. Leon will früh richtige Seeschiffe.
- 💬 **Vorschlag: ein erfundener Hafen aus drei Vorbildern.** Aufbau und Stimmung von Husum, Kutter und kleine Werft von Büsum, Wassertiefe eher wie in Brake. So gibt es auch keine Daten- und Namensfragen.
- 💬 **Der Zustand liefert die ersten Aufgaben:** Hafen ausbaggern, Kai verstärken, Gleis reparieren. Das sind echte Probleme echter kleiner Häfen und zugleich ein vollständiges Tutorial.
- **Größe:** Die Fläche von Husum oder Büsum habe ich nicht gefunden. Ein Startfeld von etwa 1 × 1 km sollte reichen (Schätzung, nicht belegt).

## 8. Kartendaten: Was gibt es, was darf man?

### Hamburg und Deutschland

| Daten | Inhalt | Lizenz | Bewertung |
|---|---|---|---|
| **Gewässer aus ATKIS Basis-DLM** [Q12] | Gewässer als Vektoren, dazu eigene Ebenen für Uferbefestigung, Schleusen, Wehre und Querungen. Abruf als GML | Datenlizenz Deutschland Namensnennung 2.0 | **erste Wahl für die Wasserkante** |
| **Gewässer aus ALKIS** [Q12b] | dasselbe Thema aus dem Liegenschaftskataster | dieselbe | zweite Wahl, vermutlich feiner°. Beide vergleichen |
| **ALKIS, ausgewählte Daten** [Q12c] | Liegenschaftskataster mit Flurstücken und Gebäuden° für ganz Hamburg, jedes Quartal neu, kostenlos im Transparenzportal | dieselbe° | nur als Orientierung, das Spiel braucht keine echten Gebäude |
| **Höhenmodell DGM1** [Q15] | Geländehöhe, 1 m Abstand | dieselbe | für Hamburg kaum nötig, das Gelände ist flach° |
| **Geländemodell Unterelbe, DGM-W 2022** [Q17] | Land und Gewässersohle aus Laser und Echolot, vom Bund | als offene Daten gekennzeichnet. Beim Schwestermodell der Mittelelbe heißt es ausdrücklich, dass keine Bedingungen gelten [Q17b] | **erste Wahl für Tiefen.** Lizenz am Datensatz prüfen |
| Peildaten der Hafenbehörde | aktuelle Tiefen je Becken, eigene Webplattform [Q17c] | nicht gefunden | nur falls das DGM-W Lücken in den Becken hat |
| Geländemodelle der Unter- und Außenweser [Q17d] | Tiefen für Bremerhaven, mehrere Jahrzehnte | keine Bedingungen genannt | für eine Map Bremerhaven |

**Antwort auf die Kernfrage:** Ja, die Wasserkante gibt es fertig, amtlich, als Vektor und im echten Maßstab. Niemand muss etwas abzeichnen.

**Was die Datenlizenz Deutschland 2.0 erlaubt und verlangt [Q14]:**

- Erlaubt: kommerziell nutzen, verändern, mit anderen Daten verbinden, in Produkte einbauen.
- Pflicht: Bereitsteller nennen, Lizenz mit Verweis auf den Text, Verweis auf den Datensatz, und bei Änderungen der Hinweis, dass geändert wurde.
- Eine Pflicht, die eigene Karte unter gleicher Lizenz weiterzugeben, steht nicht im Lizenztext. Das ist der große Vorteil gegenüber OpenStreetMap.

💬 **Vorschlag für den Vermerk** im Abspann und in der Beschreibung der Map: „Umrisse: Freie und Hansestadt Hamburg, Landesbetrieb Geoinformation und Vermessung, dl-de/by-2-0 (www.govdata.de/dl-de/by-2-0), Datensatz [Link], verändert.“

### Andere Länder

| Land | Wasserkante | Tiefe | Lizenz | Bewertung |
|---|---|---|---|---|
| **Niederlande** | Wasserflächen aus der amtlichen Großkarte BGT, Link im Auftrag | 1-m-Raster der Bundesgewässer, mehrfach im Jahr neu [Q18] | Tiefen: CC0, also ohne jede Pflicht [Q18]. Umrisse: nicht bestätigt | sehr gut |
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

## 10. Fürs Spiel

💬 **Vorschläge**

- **Weg zur Map,** später einmal je Hafen und ohne Handarbeit am Umriss:
  1. Gewässerflächen und Tiefen herunterladen, Datum und Quelle notieren.
  2. Ausschnitt festlegen, in Meter umrechnen.
  3. Kleinkram entfernen: Gräben, Stege, Pontons.
  4. Tiefen auf wenige Stufen vereinfachen, z. B. alle 2 m.
  5. Boden glätten und Hafenbauwerke weglassen.
- **Die Quelle gehört in die Mapdatei.** Jede Map trägt Felder für Quelle, Lizenz und Datenstand, auch im Workshop. Wer eine Map aus OpenStreetMap baut, kann sie dann korrekt kennzeichnen.
- **Echter Umriss, leeres Land.** Die heutigen Becken sind von Menschen gemacht und bleiben trotzdem drin, sonst erkennt niemand Hamburg wieder.
- **Köhlbrandbrücke von Anfang an da?** Drei Möglichkeiten: Sie steht schon und gehört niemandem. Sie fehlt, und der Spieler baut seine eigene. Oder sie steht und ist der einzige feste Bau auf der leeren Karte. Mein Favorit ist die dritte: Sie gibt der Karte ein Gesicht und eine Aufgabe.
- **Gegenüberliegende Stadt als Kulisse.** Das Nordufer mit Landungsbrücken und Altona liegt auf der Karte, ist aber nicht bebaubar.
- **Weglassen:** 120 km Elbe, echte Gebäude, echtes Straßennetz, genaue Flurstücke, Tiefen in Dezimetern.

**Entscheidungen, die daraus für den Spieler entstehen:** Baue ich vor oder hinter der Brücke? Baggere ich tiefer oder nehme ich halb beladene Schiffe? Verfülle ich ein altes Becken für mehr Stellfläche?

**Offen für Leon**

1. Köhlbrandbrücke: steht sie schon?
2. Tutorial-Hafen: erfunden nach drei Vorbildern, oder ein echter wie Husum?
3. Start in Hamburg auf dem Kleinen Grasbrook, einverstanden?

## 11. Nicht gefunden, unsicher, Gegenprobe

### Nicht gefunden oder nicht geprüft

- **Ein Blick in die Geodaten selbst.** Die Server der Stadt Hamburg und der Niederlande waren aus der Arbeitsumgebung nicht erreichbar. Alles zu Inhalt und Lizenz stammt aus den Beschreibungen. Ob die Umrisse sauber sind, sieht man erst beim Laden.
- **Wassertiefe je Becken und Terminal** in Hamburg.
- **Maße der einzelnen Hafenbecken,** Länge und Breite.
- **Bahn:** Lage der Vorstellbahnhöfe und Anschlüsse. Nur die Gesamtlänge ist belegt.
- **Gleise als offene Daten:** nicht gesucht.
- **Heutige Regeln für die Fahrt mit der Tide** nach dem 17. November 2026.
- **Gesamtfläche und Ausdehnung** von Rotterdam, Antwerpen und Bremerhaven.
- **Umrisse für Bremerhaven und Duisburg** als offene Daten, Lizenz der BGT.
- **Deutsche Seekarten** und ihre Bedingungen.
- **Höhe heutiger Containerschiffe über Wasser.** Nötig, um die 53 m der Brücke in Schiffsgrößen zu übersetzen (R16).

### Widersprüche

- **Köhlbrandbrücke:** 53 oder 55 m hoch, der Neubau 3,8 oder 5 km lang. Hier gilt die Stadt als bessere Quelle.
- **Tidehub:** 3,75, 3,77 und 3,83 m. Der Unterschied kommt von Pegel und Zeitraum und ist fürs Spiel egal. Startwert: 3,8 m.
- **Hafenfläche:** 7.083 bis 7.200 ha je nach Jahr.

### Geprüfte Aussagen aus dem Konzept

| Aussage | Ergebnis |
|---|---|
| Hamburg könnte zu groß sein (Leon) | **Nein.** 16 × 16 km reichen, der Kern ist 12,5 × 3,8 km |
| Umrisse gibt es fertig als amtliche Vektordaten | **Ja** für Hamburg, laut Beschreibung |
| Tiefen der Rotterdamer Zufahrt sind offene Daten | **Ja,** für Datensätze derselben Reihe ist CC0 angegeben |

### Gegenprobe

**Nicht wie vorgeschrieben erledigt.** Das Webkontingent war nach der Suche aufgebraucht, keine Seite wurde ein zweites Mal geöffnet. Stattdessen wurden die zehn wichtigsten Zahlen zwischen unabhängigen Fundstellen verglichen:

| Nr. | Zahl | Zweite Fundstelle | Ergebnis |
|---|---|---|---|
| 1 | Hafengebiet 7.083 ha | 7.145 ha (2015), rund 7.100 ha [R01] | passt |
| 2 | Tidehub 3,77 m | 3,75 m, Fachzeitschrift 2026 | passt |
| 3 | 53 m unter der Köhlbrandbrücke | mehrere Fachmedien 53 m, Structurae 55 m | passt überwiegend |
| 4 | Neubau 73,5 m | mehrere Fachmedien | passt |
| 5 | 13,80 m Tiefgang seit November 2026 | zwei Fachmedien, dieselbe Agenturmeldung | eine Ursprungsquelle |
| 6 | Kern 12,5 × 3,8 km, 26 km² | „15 km“ zwischen drei Werken | Größenordnung passt |
| 7 | Kieldrecht-Schleuse 500 × 68 m | Hafen Antwerpen und Wikipedia | passt |
| 8 | Bremerhaven rund 5 km Kai | Summe der Bauabschnitte 4.918 m | passt |
| 9 | Bayonne Bridge 215 Fuß | Hafenbehörde, Fachpresse, Wikipedia | passt |
| 10 | Lizenz der Hamburger Gewässer | zwei amtliche Kataloge | passt |

### Für einen zweiten Durchgang

1. Die zehn Zahlen oben in der Quelle öffnen, dazu die Lizenztexte von OSM, GRB und Copernicus ganz lesen.
2. Wassertiefen und Beckenmaße in Hamburg.
3. Datensatzseite des DGM-W 2022: Lizenz, Abdeckung der Hafenbecken, Auflösung.
4. Rotterdam, Antwerpen, Bremerhaven, Duisburg: Ausdehnung und Umrissdaten.
5. Husum und Büsum: Maße der Becken, Kailänge, größtes Schiff.
6. Hafenbahn in Hamburg: Bahnhöfe und Anschlüsse.

**Was Leon oder ein Agent an seinem Rechner schneller klärt:** die Hamburger Gewässer und das DGM-W herunterladen und in QGIS ansehen. Damit wären Punkt 2 und 3 weitgehend erledigt.

## 12. Quellen

Alle abgerufen am 2026-12-27. **Auszug** bedeutet: nur der Textausschnitt aus der Suche wurde gelesen.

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
| Q6 | [Gewässerkundliche Information 2026](https://www.hamburg-port-authority.de/fileadmin/user_upload/Gewaesserkundliche_Information_2026.pdf) | HPA, 2026 | Auszug, Tabelle verrutscht |
| Q7 | [Hafen Hamburg in Zahlen](https://www.schifffahrtundtechnik.de/downloadfile/3746227/44225_2026_45_01_I_032-033_Hafen_Hamburg_125929_print.pdf) | Schifffahrt und Technik 1/2026 | Auszug |
| Q8 | [Bedeutung der Köhlbrandbrücke](https://www.hamburg.de/verkehr/neue-koehlbrandbruecke/bedeutung-1107774) | Stadt Hamburg | Auszug |
| Q8b | [Köhlbrandbrücke](https://structurae.net/de/bauwerke/20000449) | Structurae | Auszug |
| Q8c | [Geschichte der Köhlbrandbrücke](https://www.hamburg.de/verkehr/neue-koehlbrandbruecke/geschichte-1107772) | Stadt Hamburg | Auszug |
| Q9 | [Neue Köhlbrandbrücke](https://www.hamburg.de/verkehr/neue-koehlbrandbruecke) | Stadt Hamburg | Auszug |
| Q9b | [Das ist die neue Köhlbrandbrücke](https://www.auto-motor-und-sport.de/verkehr/sehen-sie-einen-unterschied-das-ist-die-neue-koehlbrandbruecke-in-hamburg/) | auto motor und sport, 2026-06-12 | Auszug |
| Q9c | [Senat beschließt Neubaupläne](https://logistik-heute.de/news/hamburger-hafen-senat-beschliesst-neubauplaene-fuer-koehlbrandbruecke-100011.html) | Logistik heute, 2024 | Auszug |
| Q9d | [Sehenswürdigkeit Köhlbrandbrücke](https://www.hamburg.de/tourismus/sehenswuerdigkeiten/koehlbrandbruecke-341252) | hamburg.de | Auszug |
| Q9e | [Bürgerschaft stimmt Plänen zu](https://www.verkehrsrundschau.de/nachrichten/transport-logistik/hamburg-buergerschaft-stimmt-plaenen-fuer-neue-koehlbrandbruecke-zu-3522732) | VerkehrsRundschau, 2024-06-13 | Auszug |
| Q9f | [Neubau geplant](https://transport-online.de/news/hamburger-hafen-neubau-der-maroden-koehlbrandbruecke-geplant-158378.html) | Transport online, 2024 | Auszug |
| Q10 | [Tide](https://www.hafen-hamburg.de/en/portofhamburg/tide/) | HHM | Auszug |
| Q11 | [Fahrrinnenanpassung vollendet](https://transport-online.de/news/hafen-hamburg-fahrrinnenanpassung-vollendet-62919.html) | Transport online, 2022 | Auszug |
| Q11b | [Größere Wassertiefen](https://www.verkehrsrundschau.de/nachrichten/transport-logistik/containerschiffe-koennen-in-der-elbe-groessere-wassertiefen-als-bisher-3917012) | VerkehrsRundschau, 2026-10-14 | Auszug |
| Q11c | [Neue Tiefgangsregeln](https://logistik-heute.de/news/elbvertiefung-neue-tiefgangsregeln-fuer-containerschiffe-treten-kraft-288655.html) | Logistik heute, 2026-10, nach dpa | Auszug |
| Q11d | [Warum Containerriesen umsteuern](https://www.zdfheute.de/wirtschaft/hamburger-hafen-containerschiffe-abfertigung-kuenstliche-intelligenz-100.html) | ZDF, 2025-04-19 | Auszug |
| Q11e | [Port of Hamburg Magazine 3/2025](https://www.hafen-hamburg.de/site/assets/files/685380/hhm_pohh-magazin_03-2025.pdf) | HHM, 2025 | Auszug |
| Q12 | [Hydro-Physische Gewässer ATKIS](https://inspire-geoportal.ec.europa.eu/srv/api/records/A1AA2D5C-1729-417B-8F56-5848A7229C2B), zweiter Katalog: [Geodatenkatalog](https://gdk.gdi-de.org/geonetwork/srv/api/records/03B6EE9F-45F4-4959-B63C-6CE8DB93A9EB) | Landesbetrieb Geoinformation und Vermessung Hamburg (LGV) | Auszug |
| Q12b | [Hydro-Physische Gewässer ALKIS](https://gdk.gdi-de.org/geonetwork/srv/api/records/CEC3C423-0766-442F-8D90-5E40F020A8B7) | LGV | Auszug |
| Q12c | [ALKIS](https://www.hamburg.de/politik-und-verwaltung/behoerden/behoerde-fuer-stadtentwicklung-und-wohnen/aemter-und-landesbetrieb/landesbetrieb-geoinformation-und-vermessung/produkte-und-dienstleistungen/geodaten-des-lgv/alkis-244248), [Hinweise NAS](https://www.hamburg.de/resource/blob/244246/2623c9451507649b33a0adcbb9fd5f4f/d-hinweise-nas-daten-data.pdf) | LGV | Auszug |
| Q13 | [Port of Hamburg](https://en.wikipedia.com/wiki/Port_of_Hamburg) | Wikipedia, schwache Quelle | Auszug |
| Q13b | [Burchardkai](https://hhla.de/en/the-power-of-networks/automation/ctb-hamburg-container-terminal-burchardkai) | HHLA | Auszug |
| Q14 | [Text der Datenlizenz Deutschland Namensnennung 2.0](https://spdx.org/licenses/DL-DE-BY-2.0), [PDF](https://daten.gdz.bkg.bund.de/produkte/dtk/vk2500-lrk/2019/datenlizenz_deutschland_v2_0.pdf) | SPDX, Bundesamt für Kartographie und Geodäsie | Auszug, Pflichten vollständig |
| Q15 | [Datenquellen Starkregenkarte](https://sg.geodatenzentrum.de/public/gdz/datenquellen/Datenquellen_hwk_srg.pdf) | Bundesamt für Kartographie und Geodäsie | Auszug |
| Q16 | [whereabouts-hamburg](https://github.com/sHooPmyWooP/whereabouts-hamburg), Datei `data/hamburg-stadtteile.raw.geojson` | privates Projekt. Herkunft der Grenzen dort nicht genannt, nur zum Messen genutzt, nichts übernommen | ausgewertet |
| Q17 | [DGM-W 2022, Ästuar der Elbe](https://gdk.gdi-de.org/geonetwork/srv/api/records/2B180726-D52C-466D-B899-955B6F41475C) | Wasserstraßen- und Schifffahrtsverwaltung des Bundes | Auszug |
| Q17b | [DGM-W Elbe 2022, Elbe und untere Havel](https://gdk.gdi-de.org/geonetwork/srv/api/records/ba63331c-229b-46f4-bf7e-970ddc94b6b1) | Bundesanstalt für Gewässerkunde, 2025 | Auszug |
| Q17c | [Hydro Portal des Hamburger Hafens](https://dhyg.de/images/fachbeitraege/DOI_10.23784_HN129-01.pdf) | Hydrographische Nachrichten | Auszug |
| Q17d | [DGM-W Unter- und Außenweser](https://gdk.gdi-de.org/geonetwork/srv/api/records/b5197961-56e8-4e7f-bc35-6596341f088e) | Bund | Auszug |
| Q18 | [Bathymetrie Binnengewässer, Dezember 2025](https://data.overheid.nl/dataset/73036-bathymetrie-nederland---binnenwateren-1-mtr--nederland---december-2025) | Rijkswaterstaat | Auszug |
| Q19 | [CUSP](https://shoreline.noaa.gov/cusp.html), [Vortrag 2020](https://www.weather.gov/media/watercommunity/Webinar/2020Jan21/20200121_CUSP_Webinar.pdf) | NOAA | Auszug |
| Q19b | [CUSP Datenblatt](https://shoreline.noaa.gov/data/datasheets/cusp.html) | NOAA | Auszug |
| Q19c | [Port of New York, NY2301-CS-T](https://catalog.data.gov/dataset/coastal-mapping-program-of-port-of-new-york-ny-nj-ny2301-cs-t) | NOAA | Auszug, im Katalog als „non-public“ geführt, Downloadlink trotzdem genannt |
| Q19d | [ENC Direct to GIS](https://shoreline.noaa.gov/enc.html) | NOAA | Auszug |
| Q19e | [CUSP im Datenkatalog](https://catalog.data.gov/dataset/noaa-ngs-continually-updated-shoreline-product-cusp), [Nutzungsbedingungen](https://www.fisheries.noaa.gov/inport/item/60812/printable-form) | NOAA | Auszug |
| Q20 | [Licence and Legal FAQ](https://osmfoundation.org/wiki/Licence_and_Legal_FAQ) | OpenStreetMap Foundation | Auszug |
| Q20b | [Attribution Guidelines](https://osmfoundation.org/wiki/Attribution) | OpenStreetMap Foundation, 2021 | Auszug |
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
| Q41 | [Husum](https://shipnext.com/port/5824882cc9c19c0be8d8cbe1) | ShipNext | Auszug |
| Q42 | [Positionspapier Westküstenhäfen](https://www.ihk.de/schleswig-holstein/standortpolitik/wirtschaftspolitik/maritime-wirtschaft/zukunftsfaehigkeit-der-landeseigenen-westkuestenhaefen-5902994) | IHK Flensburg | Auszug |
| Q43 | [Husum will Fahrrinne ausbessern](https://transport-online.de/news/hafen-zu-viel-schlick-husum-will-fahrrinne-ausbessern-154074.html) | Transport online, 2023 | Auszug |
| Q44 | [Perspektive der Häfen sichern](https://www.ihk.de/schleswig-holstein/ihk-magazin/verkehr-infrastruktur/perspektive-der-haefen-sichern-5657254) | IHK Schleswig-Holstein | Auszug |
| Q45 | [Hafen Husum](https://www.schleswig-holstein.de/DE/landesregierung/ministerien-behoerden/VII/Presse/PI/2026/III_2026/260814_Hafen_Husum) | Land Schleswig-Holstein, 2026-08-14 | Auszug |
| Q46 | [Surveying and Mapping Law](https://www.lexiscn.com/law/law-english-1-3063696-T.html?eng=0) | Übersetzung, Fassung 2017 | Auszug |
| Q47 | [Navigating China's Digital Map Regulations](https://en.zhonglun.com/research/articles/54675.html) | Kanzlei Zhong Lun | Auszug |
| Q48 | [Coastal Zones 2018](https://land.copernicus.eu/api/en/products/coastal-zones/coastal-zones-2018) | Copernicus | Auszug |
| Q48b | [Coastal Zones im EEA-Katalog](https://sdi.eea.europa.eu/catalogue/srv/api/records/205e2db2-4e35-4b1b-bf84-271c4a82248c) | Europäische Umweltagentur | Auszug |
| Q48c | [Mapping Europe's coasts](https://land.copernicus.eu/en/use-cases/mapping-europes-coasts-with-copernicus-land/mapping-europes-coasts-with-copernicus-land) | Copernicus | Auszug |
| Q49 | [Facts and Figures 2023](https://cdn.uc.assets.prezly.com/e3059d65-e091-41b7-984b-c3937cdda79a/-/inline/no/BROCHURE_Facts%20&%20figures%20booklet%202023_EN.pdf) | Port of Antwerp-Bruges, Werte 2022 | Auszug |
