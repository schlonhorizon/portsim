# R19 Fuhrpark: Fahrzeuge und Lagergeräte

Stand 2026-12-27 · Bearbeitet von Claude · Auftrag: [AUFTRAEGE.md](AUFTRAEGE.md), Regeln: [README](README.md)

Zwei Durchgänge am selben Tag. Der zweite lief vor allem im Browser, hat die meisten Lücken geschlossen und einige Zahlen korrigiert. Was offen bleibt, steht in Abschnitt 16.

**Lesehilfe**

- `[Q1]` verweist auf die Quellenliste in Abschnitt 17, `[R02]` und `[R03]` auf die früheren Dokumente.
- **Ableitung:** selbst gerechnet, mit Rechenweg.
- **Eine Quelle:** nicht unabhängig bestätigt.
- `💬 Vorschlag:` ist eine Idee fürs Spiel und keine Tatsache.
- Aussagen ohne Quelle und ohne diese Kennzeichnung sind allgemeine Einordnung und nicht belegt. Zahlen stehen dort nicht.

## 1. Kurzfassung

- **Ob ein Kran wartet, entscheidet die Umlaufzeit der Fahrzeuge.** Braucht eine Zugmaschine 12 Minuten für eine Runde, schafft sie 5 Container pro Stunde. Eine Brücke mit 30 Bewegungen braucht dann 6 davon [Q1]. Doppelte Umlaufzeit heißt doppelt so viele Fahrzeuge. Das ist die wichtigste Formel für den Fuhrpark.
- **Portalhubwagen kommen mit weniger Fahrzeugen aus:** im Schnitt 3 bis 3,5 je Brücke, weil sie fahren und stapeln [Q1].
- **Mehr kaufen als man braucht.** 10 bis 15 % jeder Fahrzeugart stehen planmäßig still, verfügbar sind meist 80 bis 90 % [Q1]. Wer 60 Zugmaschinen braucht, kauft rund 70 (Ableitung).
- **Zu wenige ist schlecht, zu viele auch.** In einer Simulation warteten große Brücken bei 5 Zugmaschinen rund 20 % der Zeit. 10 waren gut, 16 brachten kaum mehr und verstopften das Lager [Q57].
- **Hafenfahrzeuge sind langsam.** Die meisten schaffen 20 bis 30 km/h, und viele Terminals erlauben auch nicht mehr. Portalkrane auf Reifen fahren leer rund 8 km/h, große Umschlagbagger höchstens 6.
- **Größe ist der Reiz.** Ein Portalhubwagen ist je nach Bauart 12,5 oder 15,7 m hoch [Q4], ein Reach Stacker wiegt leer 69 t [Q2], der größte gefundene Umschlagbagger 420 t [Q20].
- **Schönes Detail:** Dienstwagen im Bereich der Portalhubwagen brauchen in Bremerhaven einen 13 m hohen Mast mit Rundumlicht, damit der Fahrer oben sie sieht [Q40].
- **Die Zukunft lässt sich gut stufen:** Diesel, Hybrid, Batterie, Wasserstoff, autonom. Altenwerder fährt alle 95 autonomen Fahrzeuge mit Batterie, eine Ladung dauert 90 Minuten und reicht einen Tag [Q9, Q10].
- **Vorschlag für die ersten 15 Modelle:** Abschnitt 15. Vorn stehen Zugmaschine mit Anhänger, Reach Stacker und Radlader.
- **Noch offen:** wie viele Reach Stacker ein Kran braucht, und die Größe von Baggern im Laderaum.

## 2. Ablauf Schritt für Schritt

Hier ist der Ablauf der Umlauf eines Fahrzeugs, nicht der Weg der Fracht.

### Eine Runde der Zugmaschine

1. Unter der Brücke warten
2. Container wird aufgesetzt
3. Zum Lagerblock fahren
4. Am Block auf den Lagerkran warten
5. Container wird abgehoben
6. Leer zurück oder mit einem Exportcontainer

**Dauer:** Die Weltbank rechnet im Beispiel mit 12 Minuten für die ganze Runde [Q1]. Es ist ein Rechenbeispiel, kein Durchschnitt der Branche. Einzelne Schritte sind dort nicht aufgeteilt.

### Wie viele Fahrzeuge braucht eine Brücke? (Ableitung)

Fahrzeuge = Bewegungen pro Stunde × Umlaufzeit in Minuten ÷ 60

| Umlaufzeit | Brücke mit 23,5 pro Stunde (Weltdurchschnitt, [R02]) | Brücke mit 30 pro Stunde |
|---|---|---|
| 8 min | 3,1 | 4 |
| 12 min | 4,7 | 6 |
| 18 min | 7,1 | 9 |
| 24 min | 9,4 | 12 |

Die Zeile mit 12 Minuten und 30 Bewegungen entspricht genau dem Beispiel der Weltbank: 10 Brücken, 60 Zugmaschinen [Q1].

### Und wenn es zu wenige sind? (Ableitung)

Leistung der Brücke = Fahrzeuge × 60 ÷ Umlaufzeit, höchstens die Leistung des Krans. Bei 12 Minuten Umlauf und einem Kran, der 30 schafft:

| Zugmaschinen | Bewegungen pro Stunde | Brücke wartet |
|---|---|---|
| 6 | 30 | 0 % |
| 5 | 25 | 17 % |
| 4 | 20 | 33 % |
| 3 | 15 | 50 % |

In echt kommen Schwankungen dazu: Mal warten drei Fahrzeuge, mal keins. Die einfache Formel ist deshalb eher die Untergrenze.

**Gegenstück aus der Forschung:** Eine Simulation für einen kleinen Hafen mit 8 Brücken (Vorbild Koper, Triest, Rijeka) hat drei Flottengrößen verglichen [Q57]:

| Zugmaschinen je Brücke | Ergebnis |
|---|---|
| 5 | große Brücken warten 19,6 % der Zeit, alle zusammen 11,4 %. Das Lager läuft am besten |
| 10 | Empfehlung der Autoren |
| 16 | kaum besser als 10, dafür deutlich mehr Stau im Lager |

Sechs (Weltbank) und zehn (Simulation) widersprechen sich nicht ganz: Das eine ist eine Rechnung ohne Schwankung, das andere ein Betrieb mit Schwankung. **Eine Quelle.**

### Reine Fahrzeit für 500 m (Ableitung aus Höchsttempo, ohne Anfahren und Kurven)

| Fahrzeug | Tempo | Zeit |
|---|---|---|
| Zugmaschine, übliches Tempolimit | 30 km/h | 60 s |
| Portalhubwagen, zwei übereinander | 30 km/h | 60 s |
| Reach Stacker, beladen | 20 km/h | 90 s |
| Autonomes Fahrzeug | 21,6 km/h | 83 s |
| Reifenportalkran, leer | 7,8 km/h | 231 s |

Bei 500 m je Richtung fährt die Zugmaschine also nur etwa 2 von 12 Minuten. Der Rest ist Warten, Rangieren und Aufsetzen. Kürzere Wege helfen, kürzere Schlangen oft mehr (Ableitung).

## 3. Verfahren im Vergleich

### 3.1 Wer braucht wen?

| Lagersystem | Fährt zwischen Kai und Lager | Stapelt | Je Brücke | Folge |
|---|---|---|---|---|
| Portalhubwagen | er selbst | er selbst | Ø 3 bis 3,5 im Einsatz, einzelne Brücken 2,5 bis 4 [Q1] | ein Gerätetyp, kein Warten aufeinander |
| Reifenportalkran | Zugmaschine | Portalkran | 2,5 bis 4 Krane, dazu rund 6 Zugmaschinen [Q1] | zwei Stellen, an denen es klemmen kann |
| Schienenportalkran | Zugmaschine | Portalkran | nicht gefunden | wie oben, ortsfest |
| Automatischer Lagerkran | autonomes Fahrzeug | Lagerkran | rund 6 bis 7 Fahrzeuge [R02] | Fahrer entfallen, Ladeplätze kommen dazu |
| Reach Stacker | Zugmaschine oder er selbst | Reach Stacker | nicht gefunden | für kleine Mengen und die Bahn |
| Leercontainerstapler | Zugmaschine | Stapler | nicht gefunden | nur für das Leerdepot |

**Im Einsatz ist nicht im Besitz.** North Sea Terminal Bremerhaven hat 102 Portalhubwagen und 18 Brücken [Q43], also 5,7 je Brücke (Ableitung). Darin stecken Werkstatt, Reserve und alle Wege zu Lkw und Bahn.

**Reifenportalkrane genauer:** In Häfen, die vor allem das Hinterland bedienen, sind es 3 bis 4 je Brücke, bei Umladung zwischen Schiffen 2 bis 3. Der Grund: Jeder Container fürs Hinterland braucht mindestens zwei Bewegungen im Lager, hinein und wieder hinaus [Q1].

### 3.2 Schüttgut und Stückgut

| Aufgabe | Gerät | Braucht dazu |
|---|---|---|
| Halde aufnehmen, Lkw und Trichter beladen | Radlader | Lkw, Band oder Trichter |
| Kleines Schiff löschen, ohne Schienen | Umschlagbagger | Lkw, Trichter oder Halde in Reichweite |
| Kurze Wege im Gelände | Muldenkipper | Radlader oder Bagger |
| Rest im Laderaum zusammenschieben | kleiner Bagger oder Radlader | Kran, der ihn hineinhebt [R03] |
| Paletten, Sackware, Hallenarbeit | Gabelstapler | Halle, ebener Boden |
| Stahlrollen, Brammen, Rohre | Schwerlaststapler mit Dorn oder Gabel | tragfähiger Boden |
| Transformator, Kranteile | Schwerlastmodule | Antriebseinheit, freie Strecke, Begleitung |

### 3.3 Weg der Zukunft

| Stufe | Was heute belegt ist | Vorteil | Haken |
|---|---|---|---|
| **Diesel** | Standard bei fast allen Geräten | überall einsetzbar, Tanken geht schnell | Verbrauch: Reach Stacker rund 12 bis 14 l/h [Q2], großer Radlader rund 17 l/h [Q14] | 
| **Hybrid** | Portalhubwagen, in Bremerhaven über 25 % weniger Diesel [Q43], Umschlagbagger mit Energierückgewinnung [Q17], Rangierlok mit Batterie und kleinem Generator [Q28, Q29] | keine neue Infrastruktur nötig [Q4] | braucht weiter Kraftstoff |
| **Batterie** | Zugmaschine 105 bis 310 kWh [Q6, Q7], Portalhubwagen [Q4, Q5], Schwerlaststapler [Q23], Reach Stacker [Q3], Leercontainerstapler [Q15], autonomes Fahrzeug [Q8] | leise, kein Abgas vor Ort | Ladeplätze, Trafos und neue Stromleitungen [Q9] |
| **Kabel** | Umschlagbagger mit elektrischem Antrieb und Kabeltrommel [Q18] | kein Akku | bleibt am Kabel |
| **Ferngesteuert** | Rangierfahrzeuge per Funk [Q31], Schwerlastmodule [Q24], Reifenportalkran mit Fernbedienung als Option [Q12] | ein Bediener kann draußen oder im Büro stehen | Funk und Kameras nötig |
| **Autonom** | autonomes Fahrzeug [Q8], Portalhubwagen [Q5], Lagerkran [Q13] | läuft nach Plan, ohne Fahrer | abgesperrte Fläche, Umbau im laufenden Betrieb schwierig |
| **Wasserstoff** | HHLA testet seit 2025 einen Portalhubwagen in Tollerort, mit eigener Tankstelle und gleicher Leistung wie die Hybridversion [Q60]. Vorstudie für Rangierloks in Duisburg [Q30] | Tanken ähnlich wie bisher [Q60] | noch Test |

**Ladezeiten im Vergleich**

- Autonomes Fahrzeug in Altenwerder: 90 Minuten voll, eine Ladung reicht für einen Betriebstag [Q10]. Ein anderer Hersteller setzt auf kleine Batterien (36 oder 72 kWh), die in 5 bis 10 Minuten voll sind [Q8].
- Ältere Lösung: Station, die Bleibatterien automatisch in rund 5 Minuten tauscht [Q8].
- **Diesel zum Vergleich:** Portalhubwagen der HHLA brauchten 2005 im Schnitt 29 l pro Stunde, 2021 noch 19 [Q44].
- Portalhubwagen mit Schnellladung: 30 bis 180 Sekunden bei 600 kW, mitten im Betrieb [Q5]. Herstellerangabe.

## 4. Geräte und Fahrzeuge

### 4.1 Übersicht

Maße in Metern, L × B × H. „n. g.“ heißt nicht gefunden.

| Fahrzeug | Maße | Leergewicht | Tragkraft | Tempo leer / beladen | Wendekreis (Radius außen) | Quelle |
|---|---|---|---|---|---|---|
| Reach Stacker | 11,8 × 4,5 × 5,0 | 62 bis 79 t | 45 / 31 / 16 t in Reihe 1 / 2 / 3 | 25 / 20 km/h | rund 9 m | [Q2, Q3] |
| Portalhubwagen | 10,3 × 4,9 × 12,5 (stapelt 3 hoch) oder 15,7 (4 hoch) | 63 bis 72 t | 40 bis 60 t | 30 (3 hoch), 24 (4 hoch) km/h, leer wie beladen | 9,3 bis 9,6 m | [R02, Q4, Q5] |
| Reifenportalkran | 13,3 bis 13,7 lang, Spannweite 20,8 bis 37,7 | 116 bis 138 t | 41 bis 50 t | 7,8 bis 8,1 / 4,2 bis 5,4 km/h | dreht Räder um 90° | [Q11, Q12] |
| Schienenportalkran | 25 bis 28 lang, Spannweite bis 48 | n. g. | 40 bis 65 t | 7,2 bis 9 km/h | auf Schienen | [Q12] |
| Automatischer Lagerkran | Spurweite 27,8 bis 40,1 | n. g. | 42 t | bis 10,8 und 16,2 km/h | auf Schienen | [Q13] |
| Leercontainerstapler | 6,9 × 4,0 bis 4,1, Mast eingefahren 7,0 bis 11,5, ausgefahren bis 21,0 | 33 bis 45 t | 8 bis 11 t | 24 bis 25 km/h, leer wie beladen | 9,4 bis 9,7 m mit 40 Fuß | [Q39] |
| Zugmaschine | 5,25 × 2,55 × 3,35 | 8,4 t | 50 bis 90 t Zuggewicht | bis 40 km/h, im Terminal meist höchstens 30 | 6,25 m | [Q6, Q7, Q61] |
| Containeranhänger | rund 12,5 bis 15,9 lang, 2,44 breit | rund 9 t | bis 70 t | bis 30 km/h | | [Q53, Q54] |
| Autonomes Fahrzeug | 14,8 × 3,0 × 1,9 (mit Hubtisch 2,4) | 25 bis 39 t | 70 t | 21,6 bis 25 km/h, Kurve 9 bis 11 | 11,35 m | [Q8] |
| Radlader, groß | 10,0 × 3,4 × 3,7 | 32,6 t | Schaufel 5 bis 8,5 m³ | 33 km/h | 8,35 m | [Q14] |
| Umschlagbagger | Reichweite 27 bis 40 | 95 bis 420 t | 7,5 t (140-t-Klasse) | 6 km/h Räder, 2 Raupen | n. g. | [Q17 bis Q20] |
| Muldenkipper | rund 10,2 × 2,9 × 3,4 | 21,6 t | 25 bis 39 t | 53 bis 57 km/h | n. g. | [Q21] |
| Gabelstapler 2 bis 3,5 t | 3,6 × 1,2 (mit Gabel) | n. g. | 2 bis 3,5 t | 17 bis 22 km/h | rund 2,4 m | [Q22] |
| Gabelstapler 4 bis 7 t | n. g. | n. g. | 4 bis 7 t | 22 bis 30 km/h | 2,9 m (4 bis 5 t) | [Q22] |
| Schwerlaststapler | 6,1 bis 6,9 (ohne Gabel) × 3,1 bis 3,4 × 3,4 | 28,5 bis 41,5 t | 18 bis 33 t, Klassen bis 85 t | 27 / 25 bis 26 km/h | 5,6 bis 6,6 m | [Q23] |
| Schwerlastmodul, 6 Achslinien | 8,4 × 2,43 × 1,5 | 24 t | 216 t | 10 / 1 bis 5 km/h | dreht fast auf der Stelle | [Q24, Q25] |
| Rangierlok, klein | 10,4 × 3,1 × 4,2 | 60 bis 67,5 t | zieht mit 194 bis 219 kN an | 35 km/h, auf Wunsch 80 | Gleisradius ab 50 m | [Q26] |
| Rangierlok, groß | 17,0 lang | 80 bis 90 t | zieht | n. g. | Gleisradius ab 75 m | [Q27] |
| Zweiwegefahrzeug | n. g. | 18 bis 40 t | zieht 1.000 bis 4.000 t | Straße 90, Schiene 50, beim Rangieren 25 km/h | Gleisradius ab 18 m | [Q31, Q32] |
| Kompaktlader (Laderaum) | n. g. | 2,6 bis 4,9 t | 0,6 bis 1,8 t | n. g. | dreht auf der Stelle | [Q52] |
| Kehrmaschine auf Lkw | wie ein Lkw, Kehrbreite 2,5 bis 5,05 | n. g. | Behälter 6,5 bis 8,5 m³, Wasser rund 1.600 l | n. g. | n. g. | [Q51] |
| Tankwagen | wie ein zweiachsiger Lkw | 18 t Gesamtgewicht | rund 14.000 l Diesel, Schlauch 48 m | n. g. | n. g. | [Q49] |
| Dienst- und Werkstattwagen | 5,9 × 2,0 × 2,6 | 3,5 t Gesamtgewicht | rund 1,3 t | Straßenfahrzeug | n. g. | [Q50] |
| Löschfahrzeug (HLF 20, Hamburg) | 8,5 × 2,35 × 3,3 | 15 t Gesamtgewicht | 1.600 l Wasser, 120 l Schaummittel | bis 100 km/h | n. g. | [Q48] |
| Tanklöschfahrzeug (TLF 4000) | 8,0 × 2,5 × 3,3 | 16 t Gesamtgewicht | 4.000 l Wasser, 500 l Schaummittel | n. g. | n. g. | [Q47] |
| Drehleiter (DLK 23/12) | 11,0 × 2,5 × 3,3 | 15 t Gesamtgewicht | Leiter und Korb | n. g. | n. g. | [Q47] |

### 4.2 Container

**Reach Stacker**

- **Aufgabe:** Container heben, stapeln und kurz fahren. Der Teleskoparm greift auch über eine Reihe hinweg.
- **Größe:** 8,5 m langes Fahrzeug, mit Greifrahmen 11,8 m. Radstand 6,5 m, Arm bis 17,8 m hoch [Q2].
- **Leistung:** fünf Container hoch. Reihe 1 45 t, Reihe 2 31 t, Reihe 3 16 t [Q2]. Ein schwerer Container lässt sich also nur aus der ersten Reihe holen (Ableitung).
- **Gang:** rund 14 m Breite mit 40-Fuß-Container, rund 12 bis 12,5 m mit 20 Fuß [Q3]. Das erklärt den Platzbedarf.
- **Heben:** leer 0,40 m/s, beladen 0,25 m/s. Tank 500 l [Q2], das reicht bei 13 l/h rund 38 Stunden (Ableitung).
- **Bewegliche Teile:** Arm hebt und fährt aus, Greifrahmen dreht um rund 300° und wächst von 6,05 auf 12,2 m [Q2], Hinterräder lenken.
- **Antrieb und Personal:** Diesel mit 230 kW [Q2], auch elektrisch [Q3]. Ein Fahrer.
- **Varianten:** Greifarme von oben oder zusätzliche Klammern für Sattelauflieger [Q2].

**Portalhubwagen (Van Carrier, Straddle Carrier)**

- **Aufgabe:** fährt über den Container, hebt ihn zwischen seinen Beinen und stapelt.
- **Größenklassen:** „3 hoch“ ist 12,5 m hoch, wiegt 69 t und fährt 30 km/h. „4 hoch“ ist 15,7 m hoch, wiegt 72 t und fährt 24 km/h [Q4]. Der andere Hersteller nennt 25 bis 30 km/h [Q5]. Dazu eine niedrige Ausführung, die vor allem fährt.
- **Tempo beladen:** beim einen Hersteller gleich wie leer [Q4], beim anderen je nach Modell etwas langsamer [Q5].
- **Wendekreis:** innen 3,6 m, außen 9,3 bis 9,6 m [Q4, Q5, R02]. Lichte Weite zwischen den Beinen 3,5 m [Q5].
- **Wind:** 3 hoch arbeitet bis 25 m/s, 4 hoch nur bis 20 m/s [Q41].
- **Tank:** 750 bis 1.500 l [Q4, Q41]. Mit 1.400 l und 19 l/h fährt er rund 74 Stunden (Ableitung).
- **Bewegliche Teile:** Greifrahmen fährt an den Beinen hoch und runter, alle Räder lenken, Kabine sitzt oben, in Hamburg rund 10 m über dem Boden [Q44].
- **Antrieb:** dieselelektrisch, Hybrid, Batterie, Wasserstoff als Option [Q4]. Autonom erhältlich [Q5].

**Reifenportalkran (RTG)**

- **Aufgabe:** überspannt Containerreihen und eine Fahrspur, stapelt und belädt Lkw.
- **Größenklassen:** 5, 6, 7 oder 8 Reihen plus Fahrspur mit 20,8 / 23,6 / 26,5 / 29,4 m Spannweite, auf Wunsch bis 10 Reihen mit 37,7 m [Q11]. Hubhöhe 12,3 m (eins über drei) bis 21 m (eins über sechs) [Q11, Q12].
- **Tempo:** Fahren leer 130 bis 135 m/min, beladen 70 bis 90. Heben beladen 23 bis 31, leer 52 bis 62 m/min. Katze 70 bis 82 m/min [Q11, Q12].
- **Leistung:** Planwerte 16 bis 25 Bewegungen pro Stunde [Q1], ein Hersteller nennt 30 [Q12].
- **Bewegliche Teile:** Katze, Greifrahmen, 8 oder 16 Räder. Zum Blockwechsel drehen sich alle Räder um 90° [Q11].
- **Antrieb:** Diesel, Hybrid oder Strom über Schiene oder Kabel [Q11, Q12].

**Schienenportalkran (RMG)**

- **Aufgabe:** wie oben, aber auf Schienen. Typisch an der Bahnverladung.
- **Größe:** Spannweite bis 48 m, Ausleger beidseitig bis 18 m, Hubhöhe bis 19 m [Q12]. Ein anderer Hersteller bietet Spannweiten bis 70 m [Q11].
- **Tempo:** Fahren und Katze 120 bis 150 m/min, Heben 30 bis 45 beladen, 60 bis 90 leer. Der Greifrahmen dreht um 310° [Q12].

**Automatischer Lagerkran (ASC)**

- **Aufgabe:** bedient einen Block ohne Fahrer. An den Enden übergibt er an Fahrzeuge und Lkw.
- **Beispiel Rotterdam, Maasvlakte II:** 9 Container breit, eins über fünf, Spurweite 27,8 m, Kranbahn 380 m, Fahrt bis 270 m/min [Q13].
- **Beispiel Burchardkai:** 10 breit, eins über fünf, Bahn 385 m. Je Block zwei verschieden große Krane mit 31,7 und 40,1 m Spurweite [Q13]. Der große kann so über den kleinen hinwegfahren (Ableitung aus den Maßen).

**Leercontainerstapler**

- **Aufgabe:** stapelt nur leere Container, bis zu acht hoch, auf Wunsch zwei auf einmal [Q15, Q16].
- **Größenklassen:** 8 bis 11 t, 33 bis 45 t schwer. Mast eingefahren 7,0 bis 11,5 m, ausgefahren bis 21 m [Q39]. Auch eingefahren ist er damit oft höher als ein Lkw (Ableitung).
- **Gang:** 14,2 m mit 40-Fuß-Container, 10,6 m mit 20 Fuß [Q39], also so viel wie der Reach Stacker.
- **Bewegliche Teile:** sehr hoher Hubmast, seitlich greifender Rahmen. Kabine mittig oder hinten.
- **Antrieb:** Diesel mit 160 bis 185 kW [Q16], auch elektrisch [Q15].

**Zugmaschine mit Anhänger**

- **Aufgabe:** zieht Containeranhänger zwischen Kai, Lager, Bahn und Leerdepot.
- **Größe:** kurzer Zweiachser mit einer Kabine für eine Person. Länge 5,25 m [Q7, Händlerangabe], Breite 2,55 m [Q6]. Mit 40-Fuß-Anhänger rund 15 bis 16 m lang (Ableitung: 5,25 + 12,2 − rund 2 m Überdeckung, die Überdeckung ist angenommen).
- **Leistung:** 50 bis 90 t Zuggewicht [Q6, Q7]. Sattelplatte lässt sich anheben, damit der Fahrer die Stützen des Anhängers nicht kurbeln muss.
- **Tempo:** bis 40 km/h [Q7, Händlerangabe]. Erlaubt sind meist weniger: Bremerhaven 30 [Q40], Akaba 30 auf der Hauptstraße und 10 an Kai, Blöcken, Kreuzungen, Tor und Werkstatt, andere Terminals überall 10 [Q42].
- **Anhänger:** einfacher Rahmen für 20, 40 oder 45 Fuß, ein oder zwei Achsen, bis 70 t [Q54]. Seitliche Führungen gibt es als Ausstattung, sie weisen den Container beim Absetzen ein [Q54].
- **Anhängerzug:** Eine Zugmaschine zieht bis zu fünf Anhänger mit zusammen 300 t. Jeder Anhänger lenkt mit und folgt der Spur [Q53]. Mit 15,85 m je Anhänger sind das rund 85 m Zug (Ableitung). Entwickelt für Rotterdam, gefahren mit höchstens 30 km/h, Wendekreis außen 16 m [Q53].
- **Antrieb:** Diesel oder Batterie mit 105 bis 310 kWh, Schnellladung mit 150 kW [Q6, Q7].

**Autonomes Fahrzeug (AGV)**

- **Aufgabe:** flacher Wagen ohne Kabine zwischen Brücke und Lagerblock.
- **Größe:** 14,8 × 3,0 m, Ladefläche 1,9 m hoch [Q8]. Mit Hubtisch 2,4 m: Diese Ausführung setzt Container selbst auf Gestelle ab und muss nicht auf den Kran warten [Q8].
- **Tempo:** geradeaus 6 bis 7 m/s, in Kurven 2,5 bis 3 m/s, seitwärts 1 bis 2 m/s [Q8]. Es fährt vorwärts, rückwärts und seitlich.
- **Beschleunigung:** voll beladen 0,4 m/s², leer 1,5 m/s² [Q8]. Beladen braucht es rund 17 s bis zum Höchsttempo (Ableitung: 7 ÷ 0,4).
- **Wendekreis:** innen 5,8 m, außen 11,35 m [Q8].
- **Lebensdauer:** Manche fahren seit über 20 Jahren und haben bis 70.000 Betriebsstunden [Q63], also rund 3.500 im Jahr (Ableitung).
- **Orientierung:** Transponder im Boden [Q8].

### 4.3 Schüttgut und Stückgut

**Radlader**

- **Aufgabe:** Halde aufnehmen, Lkw und Trichter beladen, aufräumen.
- **Größenklassen einer Baureihe:** von 18,6 t mit 3,4 m³ bis 32,6 t mit 6,0 m³ Schaufel [Q14].
- **Je Schaufel:** rund 8,5 bis 9 t bei der größten Klasse (Ableitung: 8,5 m³ bei 1,0 t/m³, 5,0 m³ bei 1,8 t/m³ [Q14]). Leichtes Gut bekommt eine größere Schaufel.
- **Bewegliche Teile:** Knickgelenk in der Mitte, Hubarm, Schaufel.
- **Antrieb:** Diesel mit 263 kW, rund 17 l pro Stunde [Q14].

**Umschlagbagger**

- **Aufgabe:** löscht kleinere Schiffe mit Greifer, ohne Kranschienen. Auch für Stammholz und Schrott.
- **Größenklassen:** 95 bis 135 t mit bis 27 m Reichweite, 140 bis 170 t mit bis 29 m, neue Generation bis 195 t und 32 m, der größte mit 420 t und 40 m [Q17 bis Q20].
- **Leistung in der Praxis:** Ein Betreiber an Jade und Weser löscht mit je einem Hydraulikbagger 6.000 t Sand oder Kies in rund 15 Stunden und 3.000 t in 8 Stunden [Q55]. Das sind **375 bis 400 t pro Stunde** (Ableitung). Der Hersteller nennt bis 850 t pro Stunde, das ist ein Idealwert [Q19].
- **Takt:** 17 Sekunden je Griff beim Löschen von Binnenschiffen, Bestwert des Herstellers mit einem kleineren Modell [Q56].
- **Wie viele Kipper dazu? (Ableitung)** 400 t pro Stunde ÷ 29 t = 14 Ladungen pro Stunde. Bei angenommenen 10 Minuten Umlauf sind das 2 bis 3 Muldenkipper.
- **Tempo:** auf Rädern bis 6 km/h, auf Raupen bis 2 km/h [Q18]. Er arbeitet also an einem Platz und fährt selten.
- **Aussehen:** Kabine fährt hoch, damit der Fahrer in den Laderaum schaut. Unterwagen auf Rädern mit Stützen, auf Raupen oder als Portal, unter dem Lkw durchfahren [Q17, Q18].

**Geräte im Laderaum**

- **Kompaktlader** sammeln den Rest unter die Luke und schieben Ladung zurecht. **Bagger** brechen festsitzendes Gut auf und klopfen es von den Wänden [Q52].
- Beide werden am Kran hineingehoben, oft arbeiten daneben Menschen im Laderaum [Q52].
- **Gewicht:** Kompaktlader wiegen 2,6 bis 4,9 t [Q52]. Für Bagger wurde keine übliche Größe gefunden. Hilfswinden am Entlader tragen bis etwa 15 t [R03], Bordkrane üblicher Massengutfrachter 30 t [Q52]. Das ist die Obergrenze (Ableitung).

**Muldenkipper**

- **Aufgabe:** schüttet um, wo kein Band liegt, und versorgt Baustellen und Aufschüttung.
- **Größenklassen:** 25 t und 29 t mit 53 km/h, 39 t mit 57 km/h [Q21]. Die 29-t-Klasse bleibt unter 3 m Breite [Q21].
- **Bewegliche Teile:** Knickgelenk, kippende Mulde, drei Achsen.
- **Antrieb:** Diesel mit 320 bis 476 PS. Elektrische Modelle mit 29 t und in der 40-t-Klasse sind ab 2026 für ausgewählte Kunden angekündigt [Q21].
- Knickgelenkte Kipper sind Baumaschinen. Wie oft sie in Häfen statt normaler Kipp-Lkw fahren, wurde nicht gefunden.

**Gabelstapler**

- **Aufgabe:** Paletten, Sackware, Papier, Packhalle.
- **Größenklassen:** 2 bis 3,5 t für die Halle, 4 bis 7 t für draußen [Q22].
- **Gang:** rund 4,3 m für eine Palette beim 3-t-Gerät [Q22].
- **Antrieb:** elektrisch, Diesel oder Gas [Q22].

**Schwerlaststapler**

- **Aufgabe:** Stahlrollen, Brammen, Rohre, Holz, schwere Kisten.
- **Größenklassen:** 18 bis 33 t in einer Baureihe, dazu 45 t und Klassen bis 85 t. Gang zum Einstapeln 9,3 bis 10,3 m [Q23].
- **Werkzeug:** Gabel, für Stahlrollen ein Dorn [Q23]. Das Werkzeug ist gut sichtbar und macht aus einem Modell mehrere.
- **Antrieb:** Diesel oder Batterie [Q23].

**Selbstfahrende Schwerlastmodule (SPMT)**

- **Aufgabe:** trägt Lasten, die auf keinen Lkw passen, zum Beispiel Transformatoren oder ganze Containerbrücken [Q24].
- **Aufbau:** Module mit 4 oder 6 Achslinien, 5,6 oder 8,4 m lang, 2,43 m breit. Sie lassen sich hinter- und nebeneinander kuppeln [Q24, Q25]. Eine Antriebseinheit hängt vorn dran.
- **Tragkraft:** 40 bis 60 t je Achslinie brutto, das Modul selbst wiegt etwa 4 t je Linie [Q24, Q25].
- **Tempo hängt an der Last:** 27 t je Achse bei 10 km/h, 30 t bei 5 km/h, 40 t bei 1 km/h (40-t-Ausführung) [Q25].
- **Lenkung:** jedes Rad um ±130° [Q25], Fahrer läuft mit Fernbedienung nebenher.
- **Beispiel Transformator mit 300 t (Ableitung):** Bei 5 km/h trägt eine Linie 30 − 4 = 26 t. 300 ÷ 26 = 11,5, also 12 Linien. Das sind zwei Sechser-Module nebeneinander, 8,4 m lang und rund 5,3 m breit.

### 4.4 Rundherum

**Rangierlok**

- **Größenklassen:** Kleinlok unter 45 t und 300 kW, dreiachsig mit 60 bis 70 t und 500 bis 750 kW, schwere Drehgestelllok darüber [Q30].
- **Klein:** dreiachsig, 10,4 m lang, 3,1 m breit, 4,2 m hoch, rund 650 kW, 35 km/h, Bogen ab 50 m Radius. Horn, Glocke und Funkfernsteuerung gibt es als Ausstattung [Q26].
- **Groß:** vierachsig, 17 m lang, 80 oder 90 t, 1.800 kW, kleinster Bogen 75 m Radius [Q27].
- **Aussehen:** Führerhaus in der Mitte, damit der Lokführer in beide Richtungen sieht [Q30].
- **Antrieb:** Diesel, Hybrid mit Batterie, der im Batteriebetrieb ohne Dieselgeräusch fährt [Q28, Q29].

**Zweiwegefahrzeug**

- **Aufgabe:** fährt auf Straße und Schiene, rangiert Wagen und räumt Schnee oder kehrt [Q31, Q33].
- **Unimog:** zieht bis 1.000 t oder 52 Achsen, Rangieren bis 25 km/h, auf der Straße 90 km/h, per Funk bedienbar, eigene Bahnbeleuchtung und Horn [Q31]. 52 Achsen sind 13 vierachsige Wagen (Ableitung).
- **Reine Rangiergeräte:** bis 250 t und 500 t elektrisch, große Ausführungen mit 18 bis 40 t Gewicht für 1.800 bis 4.000 t [Q32].
- **Echtes Beispiel:** Am Agrarterminal Heidenau zieht ein Unimog bis zu 12 Wagen über die Verladung. Mit einer Diesellok wäre der Lärmschutz dort nachts nicht einzuhalten [Q31].
- **Für kleine Häfen interessant:** billiger als eine Lok, sagt der Hersteller [Q31]. Eine Lok ist erst bei langen Zügen nötig (Ableitung aus den 13 Wagen).

**Dienst- und Werkstattwagen**

- **Aufgabe:** Aufsicht, Schichtwechsel, Reparatur vor Ort. Leichte Schäden werden nicht in der Werkstatt behoben [Q34].
- **Größe:** normaler Kastenwagen, 5,9 × 2,0 × 2,6 m [Q50].
- **Aussehen im Hafen:** Rundumlicht ist Pflicht. Wer in den Bereich der Portalhubwagen darf, braucht einen Mast mit Licht oben: 13 m bei NTB, 8 m bei zwei Nachbarterminals [Q40].

**Tankwagen**

- **Aufgabe:** bringt Diesel zu Portalkranen, Baggern und Raupen, die nicht zur Tankstelle fahren. Dass Terminals das so machen, ist naheliegend, belegt wurde es nicht.
- **Größe:** 18-t-Lkw mit rund 14.000 l und 48 m Schlauch [Q49]. Das reicht für 10 leere Portalhubwagen mit 1.400-l-Tank (Ableitung).

**Kehrmaschine**

- **Aufgabe:** Staub, Körner, verlorene Kleinteile.
- **Größe:** Lkw-Aufbau mit 6,5 bis 8,5 m³ Behälter und rund 1.600 l Wasser, Kehrbreite 2,5 bis 5,05 m. Zubehör: Frontbesen, Magnet, Ölspurbeseitigung [Q51].
- **Alternative für kleine Häfen:** Kehrbesen am Zweiwegefahrzeug [Q31, Q33].

**Feuerwehr**

- **Löschfahrzeug (HLF 20) in Hamburg:** 8,53 × 2,35 × 3,30 m, 15 t, 299 PS, 1.600 l Wasser, 6 Plätze im Mannschaftsraum, Rettungsboot an Bord [Q48]. Hamburg nutzt eine schmale Ausführung.
- **Weitere nach Norm:** Tanklöschfahrzeug mit 4.000 l Wasser, Drehleiter mit 11 m Länge, Rüstwagen mit 8,6 m [Q47].
- **Signale:** Blaulicht, Folgetonhorn und zusätzlich tiefe Hörner [Q48].
- Wie eine Hafenfeuerwehr aufgebaut ist, gehört in R14, Löschboote in R10.

## 5. Gebäude und Flächen

### Betriebshof

**Drei echte Werkstätten**

| Ort | Größe | Was drin ist | Quelle |
|---|---|---|---|
| Tollerort, Hamburg (2009) | 6.500 m² gesamt, davon 1.950 m² für Portalhubwagen, 24 m hoch | 8 Portalhubwagen gleichzeitig, Waschhalle, Werkstatt für Greifrahmen, Lager, Büros | [Q45] |
| Burchardkai, Hamburg (Planung) | Hauptgebäude rund 31 × 162 m, also rund 5.000 m² | dazu Waschhalle mit Unterstand und eine überdachte Durchfahrt für schnelle Arbeiten („Pitstop“) | [Q46] |
| Terminal mit 88 Portalhubwagen | nicht genannt | 5 Plätze für geplante Wartung, 4 für Reparaturen | [Q34] |

**Daraus (Ableitung):**

- **Ein Werkstattplatz je 10 Fahrzeuge** (88 ÷ 9).
- **Rund 240 m² je Platz** für Portalhubwagen (1.950 ÷ 8). Mit Lager, Wäsche und Büros gut das Dreifache.
- **Waschplatz gehört dazu** und hat einen eigenen Wasserkreislauf ohne Anschluss an den Kanal [Q45].
- Altenwerder hat zwei Werkstätten für 95 autonome Fahrzeuge und rund 100 Greifrahmen [Q35].

**Tanken (Ableitung):** Ein Portalhubwagen muss bei Dauerbetrieb etwa alle 3 Tage tanken, ein Reach Stacker etwa alle 1,5 Tage. Eine Tankstelle mit wenigen Säulen reicht also für viele Fahrzeuge. Belegte Größen von Hafentankstellen wurden nicht gefunden.

**Stellplatz je Fahrzeug (Ableitung):** (Länge + 1 m) × (Breite + 1 m), verdoppelt für die Fahrgasse. Die Zuschläge sind angenommen.

| Fahrzeug | Fläche je Fahrzeug |
|---|---|
| Gabelstapler 3 t | rund 20 m² |
| Zugmaschine ohne Anhänger | rund 45 m² |
| Schwerlaststapler | rund 90 m² |
| Radlader, groß | rund 100 m² |
| Zugmaschine mit Anhänger | rund 120 m² |
| Autonomes Fahrzeug | rund 125 m² |
| Portalhubwagen | rund 130 m² |
| Reach Stacker, Greifrahmen eingefahren | rund 180 m² |

**Beispiel (Ableitung):** Vier Brücken mit Portalhubwagen brauchen 4 × 3,5 = 14 im Einsatz. Bei 85 % Verfügbarkeit sind das 17 Stück. Parkfläche rund 2.200 m², dazu 2 Werkstattplätze mit rund 500 m². Das Tor muss höher als 12,5 oder 15,7 m sein, die echte Halle in Tollerort misst 24 m. Eine Werkstatt für Portalhubwagen erkennt man also von Weitem.

### Laden

- Altenwerder: **18 Schnellladestationen** für 95 Fahrzeuge, jede in einem 20-Fuß-Container, in Gruppen an beiden Enden und in der Mitte der Fahrfläche [Q10].
- **Das ist doppelt so viel wie nötig.** Die HHLA hat bewusst mehr gebaut, um dem Stromnetz bis zu 4 MW Reserve anzubieten [Q9]. Für den Betrieb allein reicht also **eine Station je rund 10 Fahrzeuge** (Ableitung: 95 ÷ 9).
- **Kontrolle (Ableitung):** 9 Stationen × 24 h ÷ 1,5 h = 144 Ladungen am Tag. Bei einer Ladung je Fahrzeug und Tag genügt das.
- Die Fahrzeuge fahren von selbst zum Laden und schließen sich automatisch an [Q10].
- Dazu gehörten neue Trafos und Leitungen [Q9].

### Fahrwege

| Weg | Breite | Quelle |
|---|---|---|
| Gang für Reach Stacker und Leercontainerstapler, 40 Fuß | rund 14 m | [Q3, Q39] |
| Gang für Reach Stacker, 20 Fuß | 12 bis 12,5 m | [Q3] |
| Gang für 3-t-Stapler mit Palette | rund 4,3 m | [Q22] |
| Gang für Schwerlaststapler | 9,3 bis 10,3 m | [Q23] |
| Abstand anderer Fahrzeuge zu Brücken und Lagerblock | 15 m, am Boden markiert | [Q40] |
| Laufstreifen der Räder am Reifenportalkran | mindestens 1,5 m, empfohlen vom Hersteller | [Q12] |

**Muss ans Wasser:** nur die Geräte, die selbst Schiffe löschen. Betriebshof, Werkstatt und Ladeplätze können überall stehen. Jeder Meter Entfernung kostet aber Fahrzeit bei Schichtwechsel und Laden.

## 6. Güter und Unterarten

| Gut | Passendes Gerät | Ungeeignet |
|---|---|---|
| Voller Container | Reach Stacker, Portalhubwagen, Portalkrane | Leercontainerstapler (nur 8 bis 11 t [Q39]) |
| Leerer Container | Leercontainerstapler, alle anderen | |
| Sattelauflieger | Reach Stacker mit Klammern [Q2] | Portalhubwagen |
| Erz, Kohle, Kies | Radlader, Umschlagbagger, Muldenkipper | Gabelstapler |
| Getreide, Futter | Radlader mit großer Leichtgutschaufel | Geräte, die vorher Kohle bewegt haben, ohne Reinigung [R03, Grundsatz der Sauberkeitsstufe] |
| Stahlrollen | Schwerlaststapler mit Dorn [Q23] | leichter Stapler |
| Stammholz, Schrott | Umschlagbagger mit passendem Greifer [Q17] | |
| Transformator | Schwerlastmodule | alles andere |

## 7. Kennzahlen

| Kennzahl | Wert | Quelle |
|---|---|---|
| Verfügbarkeit Portalhubwagen, Reifenportalkran, Zugmaschine, Stapler | 80 bis 90 % | [Q1] |
| Verfügbarkeit Schienenkrane | 90 bis 95 % | [Q1] |
| Verfügbarkeit elektrischer gegen Verbrennergeräte | 85 bis 95 % gegen 80 bis 90 % | [Q1] |
| Planmäßig in Wartung | 10 bis 15 % jeder Geräteart | [Q1] |
| Sinnvolle Auslastung bei der Planung | höchstens 50 bis 55 % je Geräteart | [Q1] |
| Gewinn, wenn Fahrzeuge mehreren Brücken helfen | 10 bis 20 % | [Q1] |
| Ersatz-Greifrahmen je Brücke | 1,5, teils 2 | [Q1] |
| Umlaufzeit der Zugmaschine | 12 min im Rechenbeispiel | [Q1] |
| Wartezeit der Brücke auf Fahrzeuge | 11 bis 20 % bei 5 Zugmaschinen je Brücke, Simulation | [Q57] |
| Betriebsstunden | rund 3.500 im Jahr (Ableitung aus 70.000 h in 20 Jahren) | [Q63] |
| Grundwartung Portalhubwagen | alle 1.000 Betriebsstunden | [Q41] |

## 8. Engpässe und Störungen

- **Zu wenige Fahrzeuge:** Der Kran steht, siehe Rechnung in Abschnitt 2.
- **Zu viele Fahrzeuge:** Sie stauen sich unter der Brücke und am Lagerblock und verlängern ihre eigene Umlaufzeit. In der Simulation war das bei 16 Zugmaschinen je Brücke deutlich, bei 10 noch nicht [Q57].
- **Zu knapp geplant:** Geräte laufen dauernd am Anschlag, das schadet Wartung und Verfügbarkeit [Q1]. Die Folge verstärkt sich selbst.
- **Gemeinsam nutzen hilft, macht aber Arbeit:** Der Disponent muss häufig eingreifen [Q1].
- **Wartung im Jahr (Ableitung):** Bei 3.500 Betriebsstunden und Wartung alle 1.000 bis 1.800 Stunden ist jedes Fahrzeug 2 bis 4 Mal im Jahr planmäßig in der Werkstatt.
- **Wind:** Hohe Portalhubwagen hören früher auf als niedrige, bei 20 statt 25 m/s [Q41]. Reifenportalkrane bei 20 m/s [Q11].
- **Zusammenstöße:** Hersteller bieten Sensoren an, die den Fahrer in der Kabine per Ton und Bild warnen [Q64]. Tote Winkel sind also ein echtes Problem.
- **Wartung aufschieben:** In einer Untersuchung mit 88 Portalhubwagen lag die Obergrenze bei 1.800 Betriebsstunden, manche Nutzer überzogen sie. Längere Abstände senken die Zuverlässigkeit, allerdings nur wenig: Andere Abstände allein brachten rund 0,5 % [Q34].
- **Laden zur falschen Zeit:** Lädt die halbe Flotte, während ein großes Schiff liegt, fehlen Fahrzeuge (Ableitung). Hersteller bieten dafür eine Ladeplanung an [Q5].

## 9. Personal

- **Je Reifenportalkran und Zugmaschine ein Fahrer** [Q1]. Für Portalhubwagen, Reach Stacker, Stapler und Radlader gilt dasselbe (allgemein bekannt, nicht einzeln belegt).
- **Je Brücke im Einsatz (Ableitung):** 3 bis 4 Fahrer mit Portalhubwagen, 8,5 bis 10 mit Reifenportalkran und Zugmaschinen (6 + 2,5 bis 4).
- **Technik:** Altenwerder beschäftigt vor Ort 150 Leute in Schichten für Wartung und Reparatur aller Geräte [Q35]. Bei 14 Brücken [R02] sind das rund 11 je Brücke (Ableitung). Automatik spart also Fahrer und braucht Techniker. An allen drei Hamburger Containerterminals zusammen sind es bei der HHLA fast 500 [Q35].
- **Wartung im Beispiel mit 88 Portalhubwagen:** acht Techniker in zwei Schichten, Montag bis Donnerstag [Q34].

## 10. Anschlüsse

| Was | Wofür |
|---|---|
| Diesel | Tankstelle für fahrende Geräte, Tankwagen für Portalkrane und Raupen. Größenordnung: Altenwerder spart durch die Umstellung rund 3 Mio. l im Jahr [Q9], also gut 30.000 l je Fahrzeug (Ableitung) |
| Strom, stark | Ladestationen: Zugmaschine 150 kW [Q6], Portalhubwagen 600 kW [Q5], Schienenkrane über Kabel oder Schleifleitung |
| Gleis | Rangierlok, Zweiwegefahrzeug |
| Boden | tragfähig für Reach Stacker: vorn über 90 t Achslast mit Last [Q3] |
| Funk und Bodentransponder | autonome Fahrzeuge [Q8] |
| Straße | Zugmaschinen, Zweiwegefahrzeug, Dienstfahrzeuge |

## 11. Geld

Der Fuhrpark verdient nicht selbst, er kostet. Preise waren nicht Teil des Auftrags. Das hier fiel beim Suchen an und ist schwach belegt, die Vertiefung gehört in R14:

| Posten | Wert | Güte |
|---|---|---|
| Reach Stacker, Ersatz | 420.000 bis 480.000 US-Dollar | [Q37], Werbetext eines Softwareanbieters |
| Dreiachsige Rangierlok, neu | 18 Stück für 25 Mio. €, also rund 1,4 Mio. € je Stück (2010) | [Q38], Wikipedia |
| Elektrische Zugmaschine, gebraucht | 69.500 € netto | [Q7], einzelnes Inserat |
| Kraftstoff Reach Stacker | 12 bis 14 l pro Stunde | [Q2] |
| Kraftstoff großer Radlader | rund 17 l pro Stunde | [Q14] |

## 12. Vier echte Anlagen

**Altenwerder, Hamburg: autonom und elektrisch**

- 95 autonome Fahrzeuge, seit Ende 2023 alle mit Batterie [Q9]. Die Umstellung lief ab 2018 schrittweise im Betrieb [Q36], also rund fünf Jahre.
- Die Batterien stützen nebenbei das Stromnetz: Die HHLA bietet sie als Regelreserve an [Q9].
- Doppelt so viele Ladestationen wie nötig, als Einnahmequelle am Strommarkt gedacht [Q9].
- Zwei Werkstätten, 150 Leute Technik [Q35]. Fahrzeuge werden dort mit einer Säulenhebebühne angehoben und per Fernbedienung eingeparkt [Q35].

**APMT Maasvlakte II, Rotterdam: dicht und ohne Fahrer im Lager**

- 54 automatische Lagerkrane auf 86 ha, sechs weitere waren in Arbeit (Stand 2017), dazu zwei halbautomatische Bahnkrane mit 760 m langer Bahn [Q13].

**North Sea Terminal Bremerhaven: ein Fahrzeug für alles**

- 102 Portalhubwagen, die 4 hoch bauen, und 18 Brücken. Zuletzt kamen 27 neue mit Hybridantrieb und Greifrahmen für zwei 20-Fuß-Container [Q43]. Sie kamen fertig montiert an und rollten auf eigenen Rädern von der Kaje.
- Klare Zonen: weiße Linien für normale Straßen, dahinter nur mit Rundumlicht, im Lager nur mit Mast. Fahrende Portalhubwagen darf niemand überholen, Fußgänger sind verboten [Q40].

**Terminal mit 88 Portalhubwagen (Name in der ausgewerteten Fassung nicht erkannt)**

- Alles hängt an einer Fahrzeugart. 9 Werkstattplätze, 94,3 % Zuverlässigkeit, 69 % Auslastung der Flotte [Q34].
- Alte und neue Fahrzeuge laufen gemischt und bekommen verschiedene Wartungsabstände: im Schnitt 1.804 Stunden bei alten, 1.064 bei neuen [Q34].

## 13. Aussehen und Geräusche

**Farben:** Kein Standard, jeder Betreiber wählt selbst. Beim Portalhubwagen legt der Hersteller Rahmen, Kabine und Greifrahmen ausdrücklich je Projekt fest [Q41]. Die Tabelle beruht auf Betreiberfotos und einer Durchsicht von Suchbildern [Q62]. Sie ist ein Eindruck und keine Zählung.

| Fahrzeug | Häufig gesehen |
|---|---|
| Reach Stacker | rot oder gelb mit dunklem Arm, auch türkis |
| Leercontainerstapler | rot, gelb, blau |
| Portalhubwagen | Hamburg: rot mit blauen Teilen. Bremerhaven: rot [Q43]. Der Wasserstofftest ist grün |
| Reifenportalkran | blau am häufigsten, dazu gelb, rot, orange |
| Zugmaschine | Kabine weiß, rot oder blau, Rahmen dunkel. Ein Hersteller: Kabine rot (RAL 3000), Rahmen schwarz (RAL 9005) [Q61] |
| Autonomes Fahrzeug, Altenwerder | blauer Rahmen, rote Stirnseiten mit großer Nummer und Warnstreifen |
| Umschlagbagger | überwiegend grün, ein Hersteller prägt das Bild |
| Radlader | gelb |
| Schwerlaststapler | rot oder gelb |
| Rangierlok, Hamburg | meist rot, einzelne blau oder grün |

**Warnmarkierung:** schräge Streifen in Schwarz und Weiß [Q41], bei schweren Zugmaschinen gelb-schwarz am Heck [Q62].

**Was die Silhouette ausmacht** (aus Maßen und Datenblättern):

| Fahrzeug | Erkennungszeichen |
|---|---|
| Reach Stacker | langer schräger Arm über der Kabine, sehr große Vorderräder |
| Portalhubwagen | vier hohe Beine auf vielen Rädern, Container hängt dazwischen |
| Leercontainerstapler | Mast viel höher als das Fahrzeug |
| Zugmaschine | halbe Kabine, kurz und kantig |
| Autonomes Fahrzeug | flache Platte ohne Kabine, vorn und hinten gleich |
| Umschlagbagger | hochgefahrene Kabine, gebogener Ausleger, baumelnder Greifer |
| Schwerlastmodul | flacher Tausendfüßler, Räder stehen oft schräg |

**In Bewegung:** siehe „Bewegliche Teile“ in Abschnitt 4. Fürs Modell heißt das vor allem lenkende Räder, Hubmast oder Arm, Greifrahmen mit veränderlicher Länge und Knickgelenk.

**Licht**

- **Portalhubwagen:** vier gelbe Blitzleuchten, eine an jedem Ende der Seitenrahmen. Sie laufen, sobald die Feststellbremse gelöst ist, und schon 3 Sekunden vor dem Motorstart [Q41]. Ein Terminal voller Portalhubwagen blinkt nachts also ständig.
- Dazu Arbeitsscheinwerfer oben mit je 15.000 Lumen [Q41].
- **Dienstwagen:** Rundumlicht, im Lager auf dem Mast [Q40].

**Geräusche**

| Quelle | Klang | Beleg |
|---|---|---|
| Portalhubwagen fährt an | kurzes Warnsignal, dazu eine Hupe von Hand | [Q41] |
| Portalhubwagen im Betrieb | 64 bis 66 dB(A) Schalldruck, früher bis 68. Hybrid ist hörbar leiser. Abstand nicht genannt | [Q44] |
| Rückfahrwarner, klassisch | gleichmäßiges „Piep, piep“, in Europa seit den 1970ern | [Q59] |
| Rückfahrwarner, modern | breites Rauschen statt Piepton, nur im Gefahrenbereich gut zu hören. Stufen von 82 bis 107 dB, manche passen sich der Umgebung an | [Q59] |
| Fahrerloses Fahrzeug fährt an | Empfehlung für Industriefahrzeuge: drei kurze Töne, der letzte höher, dazu dreimal oranges Licht | [Q58] |
| Fahrerloses Fahrzeug fährt | Empfehlung: leiser Dauerton, der mit dem Tempo höher werden darf | [Q58] |
| Fahrerloses Fahrzeug hat Störung | Empfehlung: rotes Dauerlicht, ruhig wiederholter Ton | [Q58] |
| Rangierlok | Horn mit mehreren Tönen und Glocke als Ausstattung | [Q26] |
| Hybridlok | im Batteriebetrieb ohne Dieselgeräusch | [Q28] |
| Löschfahrzeug | Folgetonhorn und tiefe Hörner | [Q48] |

**Schallleistung laut Datenblatt:** Leercontainerstapler 103 bis 107 dB(A) [Q39], Schwerlaststapler 109 bis 110 dB(A) [Q23]. Das ist die Leistung an der Quelle, kein Pegel am Ohr, und deshalb nicht mit den 64 bis 66 dB(A) oben vergleichbar.

Ob die autonomen Fahrzeuge in Altenwerder Töne abgeben, wurde nicht gefunden. Die Empfehlung [Q58] gilt für Fabriken und Lager.

## 14. Härtefälle

1. **Ein Fahrzeug, zwei Aufgaben.** Der Portalhubwagen ist Transport und Lagergerät zugleich. „Fahrzeug“ und „Lagergerät“ dürfen im Datenmodell keine getrennten Klassen sein.
2. **Warten aufeinander.** Zugmaschine wartet auf Kran, Kran wartet auf Zugmaschine. Es braucht eine Übergabe, bei der beide gebunden sind. Mit Gestell oder Bodenabstellung entfällt die Bindung.
3. **Tragkraft hängt vom Ort ab.** Reach Stacker: 45 t in Reihe 1, 16 t in Reihe 3.
4. **Tempo hängt von der Last ab.** Beim Schwerlastmodul von 10 auf 1 km/h, beim Reifenportalkran von 7,8 auf 4,2.
5. **Kran, der umzieht.** Der Reifenportalkran wechselt den Block, steht dabei quer auf der Straße und blockiert sie.
6. **Ein Trägerfahrzeug, viele Werkzeuge.** Stapler mit Gabel oder Dorn, Unimog mit Kehrbesen oder Schneeschild, Bagger mit verschiedenen Greifern.
7. **Zusammengesetztes Fahrzeug.** Zugmaschine und Anhänger sind getrennt abstellbar. Schwerlastmodule bilden ein Fahrzeug aus mehreren.
8. **Straße und Schiene.** Das Zweiwegefahrzeug wechselt das Netz.
9. **Gerät als Ladung.** Der kleine Bagger wird vom Kran in den Laderaum gehoben und später wieder heraus.
10. **Fahrzeug fällt mit Ladung aus.** Der Container darauf hat weiter Ziel und Zeitfenster.
11. **Laden als Pflichttermin.** Batteriefahrzeuge müssen an einen bestimmten Ort, auch wenn gerade ein Schiff liegt.
12. **Durchfahrtshöhe.** 12,5 bis 15,7 m hohe Portalhubwagen passen unter keine normale Brücke, Leitung oder Bandbrücke.
13. **Wer darf wohin?** Portalhubwagen, fremde Lkw, Dienstwagen und Fußgänger haben getrennte Zonen mit eigenen Regeln und eigenem Tempo.
14. **Langer Zug auf der Straße.** Ein Anhängerzug mit fünf Containern ist rund 85 m lang und muss durch Kreuzungen passen.

## 15. Fürs Spiel

### Entscheidungen des Spielers

- Umlauf verkürzen (Wege, Schlangen am Lagerblock) oder mehr Fahrzeuge kaufen?
- Ein Gerätetyp, der alles kann, oder zwei, die dichter stapeln?
- Wo steht der Betriebshof, und wie groß ist die Werkstatt?
- Wann stellt man auf Batterie um, und wo kommen die Ladeplätze hin?

### 💬 Vorschlag: feste Werte je Fahrzeug

Ein Tempo leer, eines beladen, sonst keine Kurven (Regel 12).

| Fahrzeug | Leer | Beladen | Leistung im Spiel |
|---|---|---|---|
| Zugmaschine | 30 km/h | 25 km/h | 1 Container |
| Portalhubwagen | 28 km/h | 25 km/h | 1 Container, stapelt 2 bis 3 hoch |
| Reach Stacker | 25 km/h | 20 km/h | 1 Container, stapelt 4 hoch, 12 pro Stunde (gesetzt, nicht belegt) |
| Reifenportalkran | 8 km/h | 4 km/h | 18 Bewegungen pro Stunde |
| Schienenportalkran | 8 km/h | 8 km/h | 20 Bewegungen pro Stunde |
| Automatischer Lagerkran | 12 km/h | 12 km/h | 20 Bewegungen pro Stunde |
| Leercontainerstapler | 25 km/h | 20 km/h | stapelt 7 hoch |
| Autonomes Fahrzeug | 22 km/h | 20 km/h | 1 Container |
| Radlader | 30 km/h | 20 km/h | 9 t je Schaufel |
| Umschlagbagger | 5 km/h | arbeitet im Stand | 400 t pro Stunde |
| Autonomer oder normaler Anhängerzug (später) | 25 km/h | 20 km/h | bis 5 Container |
| Muldenkipper | 40 km/h | 30 km/h | 30 t |
| Gabelstapler | 18 km/h | 16 km/h | 3 t |
| Schwerlaststapler | 25 km/h | 22 km/h | 30 t |
| Schwerlastmodule | 10 km/h | 4 km/h | 26 t je Achslinie |
| Zweiwegefahrzeug | 50 km/h | 15 km/h | bis 13 Wagen |

Die Werte liegen absichtlich unter den Höchstwerten aus Abschnitt 4. Die 400 t pro Stunde des Umschlagbaggers entsprechen einem echten Betreiber [Q55]. Geschätzt sind nur die 20 Bewegungen der Schienenkrane, sie liegen zwischen den Planwerten für Reifenportalkrane (16 bis 25).

### Passt der Fuhrpark-Vorschlag aus dem Konzept?

| Punkt in [KONZEPT.md](../KONZEPT.md), Abschnitt 4 | Ergebnis |
|---|---|
| Lagersystem an der Zone wählen, Fahrzeuge folgen daraus | passt, siehe 3.1 |
| Fahrzeuge gehören zum Terminal und dürfen aushelfen | passt, Aushelfen bringt in echt 10 bis 20 % |
| Betriebshof als Zuhause | passt, ein Werkstattplatz je 10 Fahrzeuge als Startwert |
| „Brücken warten 18 % der Zeit auf Fahrzeuge“ | passt und lässt sich mit der Formel aus Abschnitt 2 berechnen |
| Portalhubwagen „3 bis 4“ je Brücke | leicht hoch, der Schnitt ist 3 bis 3,5 |
| Portalkran „etwa 3, dazu 6 Zugmaschinen“ | passt als Startwert. Die 6 gelten bei 12 Minuten Umlauf ohne Schwankung, eine Simulation empfiehlt 10 |

### 💬 Vorschlag: Wartung

- 15 % Reserve als Faustregel im Vorschlagstext: „Du hast 6, brauchst aber 7, weil immer eins in der Werkstatt ist.“
- Fehlen Werkstattplätze, sinkt die Verfügbarkeit langsam. Kein Klicken je Fahrzeug.
- Autonome Flotten brauchen weniger Fahrer, aber mehr Techniker und Ladeplätze.
- Die Werkstatt ist ein sehenswertes Gebäude: hohe Halle, daneben Waschplatz und Tankstelle.

### 💬 Vorschlag: zu viele Fahrzeuge dürfen schaden

Die Anzeige sollte beide Richtungen kennen: „Brücken warten“ (zu wenige) und „Fahrzeuge warten“ (zu viele). Startwerte je Brücke: unter 5 spürbar zu wenig, 6 bis 10 gut, darüber Stau am Lagerblock. So wird Kaufen nicht zur Lösung für alles.

### 💬 Vorschlag: Zonen sichtbar machen

Zieht der Spieler ein Lager für Portalhubwagen auf, entstehen Markierung und Tempo-Schilder von selbst. Dienstwagen bekommen dort automatisch den Mast mit Licht. Kostet kaum etwas und sieht sofort nach echtem Hafen aus.

### 💬 Vorschlag: Zweig „Fuhrpark“ im Skilltree

1. **Diesel:** Start, Tankstelle
2. **Hybrid:** weniger Verbrauch, kein Umbau
3. **Batterie:** leise, weniger Ausfall, braucht Ladeplätze (einer je 10 Fahrzeuge) und Trafos. Extra-Ladeplätze könnten Geld am Strommarkt bringen, wie in Altenwerder
4. **Schnellladen:** weniger Ladeplätze, starker Stromanschluss
5. **Wasserstoff:** als Alternative zum Laden, mit eigener Tankstelle
6. **Fernsteuerung:** ein Bediener für mehrere Krane
7. **Autonom:** eigene, abgesperrte Fläche, deshalb zuerst auf einem neuen Terminal

Das passt zu Leons Bild, mit neuer Technik zuerst ein neues Terminal zu bauen. Altenwerder zeigt den zweiten Schritt: Der Antrieb ließ sich dort im laufenden Betrieb tauschen.

### 💬 Vorschlag: die ersten 15 Modelle

Reihenfolge nach drei Fragen: Braucht es der Tutorial-Hafen? Wie viele fahren gleichzeitig herum? Lässt sich das Modell mehrfach nutzen?

| Nr. | Modell | Warum |
|---|---|---|
| 1 | Zugmaschine mit Containeranhänger | am häufigsten zu sehen, Anhänger auch einzeln |
| 2 | Reach Stacker | Alleskönner im kleinen Hafen |
| 3 | Radlader | Schüttgut ab der ersten Stunde |
| 4 | Gabelstapler, 3 t | Hallen und Kai, belebt jede Ecke |
| 5 | Umschlagbagger | löscht kleine Schiffe, viel Bewegung |
| 6 | Schwerlaststapler | mit Gabel und Dorn zwei Fahrzeuge aus einem |
| 7 | Zweiwegefahrzeug | erstes Rangieren, dazu Kehrbesen und Schneeschild |
| 8 | Muldenkipper | Kies und Aufschüttung |
| 9 | Dienst- und Werkstattwagen | ein Kastenwagen, viele Beschriftungen, mit Rundumlicht oder Mast |
| 10 | Portalhubwagen | erster großer Schritt zum Containerterminal |
| 11 | Leercontainerstapler | teilt viel mit dem Schwerlaststapler |
| 12 | Reifenportalkran | dichteres Lager |
| 13 | Rangierlok, dreiachsig | sobald ganze Züge kommen |
| 14 | Autonomes Fahrzeug | einfache Form, wirkt sofort modern |
| 15 | Automatischer Lagerkran | Grundform auch für den Schienenportalkran |

**Gleich danach:** Löschfahrzeug, Tankwagen und Kehrmaschine (alle drei auf demselben Lkw-Fahrgestell), Schwerlastmodule (ein Modul, beliebig kombiniert), Kompaktlader, große Rangierlok.

### Weglassen oder vereinfachen

- Einzelne Reifen, Achslasten, Beschleunigung
- Ersatz-Greifrahmen
- Fahrer als Person mit Namen und Schichtplan (R14)
- Bagger im Laderaum: als sichtbare Szene schön, ohne Einfluss auf das Tempo (Leon: konstanter Durchschnitt)

## 16. Nicht gefunden, unsicher, Gegenprobe

### Nicht gefunden

1. **Reach Stacker je Kran** und ihre Bewegungen pro Stunde. Für das Spiel ist ein Wert gesetzt
2. **Schienenportalkrane je Brücke** und ihr Eigengewicht
3. **Übliche Baggergröße im Laderaum**
4. **Tankstellen in Häfen:** Größe und Zahl der Säulen, ob Portalkrane vom Tankwagen versorgt werden
5. **Warntöne autonomer Hafenfahrzeuge.** Gefunden wurde nur eine Empfehlung für Fabriken
6. Außenmaße und Arbeitstempo von **Kehrmaschinen**, genaue Maße des Tankwagens

Für Fundament und erste Modelle reicht der Stand. Punkt 5 gehört zu R18, der Aufbau der Hafenfeuerwehr zu R14, Bahnbetrieb zu R13.

### Unsicher

- **Reach Stacker, Tempo:** Das Datenblatt nennt leer 25 und beladen 20 km/h [Q2]. Eine Datenbank führt bei einem anderen Modell beides vertauscht auf [Q3].
- **Schwerlaststapler:** Dieselbe Datenbank nennt 2,4 m Wenderadius, die Broschüre des Herstellers 6,6 m [Q23]. Verwendet wird die Broschüre.
- **Reifenportalkran:** Die Weltbank nennt in einem Bericht 10, 16, 18 und 25 Bewegungen pro Stunde, je nach Beispiel und Hafentyp [Q1].
- **Zugmaschine:** Länge, Höhe und Höchsttempo stammen von Händlern [Q7]. Gewicht und Wenderadius sind vom Hersteller, aber von einem anderen Modell [Q61].
- **Zugmaschinen je Brücke:** Weltbank 6 [Q1], Simulation 10 [Q57]. Beide sind Modelle, keine Messung.
- **Leercontainerstapler:** Die Zuordnung der Werte im Datenblatt wurde beim Auslesen teils erschlossen [Q39].
- **Anhängerzug:** Die Maße stammen aus einer alten Studie zur Straßenversion [Q53].
- **Farben:** Eindruck aus Suchbildern, keine Zählung. Bei Umschlagbaggern ist das Bild durch einen Hersteller verzerrt [Q62].
- **Kastenwagen:** Maße aus einem Ratgeber für Wohnmobilausbau, der sich auf den Hersteller beruft [Q50].
- **Muldenkipper:** Maße und Leergewicht aus einem Gebrauchtinserat der 24-t-Klasse, Tragkraft und Tempo vom Hersteller [Q21].
- **Portalhubwagen-Studie:** Der Text nennt 88, die Simulation 84 Fahrzeuge. Die Dauer einer Wartung steht mit rund 41 ohne Einheit da, vermutlich Stunden [Q34]. Sie wurde nicht verwendet.
- **Umschlagbagger:** Je nach Ausgabe der Broschüre 27 oder 29 m Reichweite und 140 bis 170 t [Q17, Q18].
- **Sechs Zugmaschinen je Brücke** ist ein Rechenbeispiel und laut Quelle ausdrücklich kein Branchenwert [Q1].

### Korrigiert gegenüber dem ersten Durchgang

- **Ladestationen:** eine je 10 Fahrzeuge statt eine je 5. Altenwerder hat absichtlich doppelt so viele gebaut.
- **Höhe des Portalhubwagens:** 12,5 m gilt nur für 3 hoch, 4 hoch sind es 15,7 m.
- **Lautstärke des Leercontainerstaplers:** Schallleistung, kein Pegel in der Umgebung.
- **Umschlagbagger:** 400 t pro Stunde sind jetzt belegt statt geschätzt.
- **Zugmaschine:** in der Praxis höchstens 30 km/h.

### Gegenprobe der zehn wichtigsten Zahlen

Alle zehn wurden in der Quelle geöffnet. Nur bei Nr. 7 war eine der beiden Quellen nicht mehr erreichbar.

| Nr. | Zahl | Vergleich | Ergebnis |
|---|---|---|---|
| 1 | 3 bis 3,5 Portalhubwagen je Brücke | Bericht geöffnet, gegen R02 | stimmt überein, damit auch R02 Nr. 9 erledigt |
| 2 | 6 Zugmaschinen je Brücke bei 12 min | Bericht geöffnet, nachgerechnet | stimmt überein. Simulation empfiehlt 10 |
| 3 | 10 bis 15 % in Wartung, 80 bis 90 % verfügbar | zwei Stellen im Bericht, gegen R02 | stimmt überein |
| 4 | Reach Stacker 45 / 31 / 16 t, 25 / 20 km/h | Datenblatt geöffnet | stimmt überein |
| 5 | Portalhubwagen 30 und 24 km/h | Datenblatt geöffnet, zweiter Hersteller 25 bis 30 | stimmt überein, Höhe korrigiert |
| 6 | Reifenportalkran 130 m/min leer, 70 beladen | Datenblatt geöffnet, zweiter Hersteller 130 bis 135 | stimmt überein |
| 7 | Autonomes Fahrzeug 14,8 × 3,0 m, 6 m/s | Datenblatt des zweiten Herstellers geöffnet: 15 × 3 m, 7 m/s. Seite des ersten mit ungültigem Zertifikat, deshalb nur Auszug | passt zusammen |
| 8 | 95 autonome Fahrzeuge in Altenwerder | HHLA-Seite geöffnet | stimmt überein. Klärt den Widerspruch 80 gegen 95 in R02 |
| 9 | 90 Minuten Ladezeit, 18 Stationen | HHLA-Meldung geöffnet | stimmt überein. Verhältnis je Fahrzeug korrigiert |
| 10 | Zweiwege-Unimog bis 1.000 t, 52 Achsen, 25 km/h | Herstellerseite geöffnet | stimmt überein |

### Nachtrag 2026-12-29: Leons Fragen nach Etappe 3

Gesucht wurde nur kurz. Von den hier verlinkten Seiten wurden lediglich die Auszüge der Suche gelesen, nicht die ganzen Texte. Für Zahlen im Spiel reicht das nicht.

- **Laufen Löschen und Abholen gleichzeitig am selben Lager?** Ja. Importcontainer gehen vom Kran auf die Zugmaschine, ins Lager und von dort auf den Lkw ([Petering und Murty](https://websites.umich.edu/~murty/PeteringMurty_CompsOperResearch_PublishedFinal.pdf)). Schiffsarbeit und Lkw-Abholung konkurrieren dabei um dieselben Lagerkrane ([Dissertation zu Sines, Universität Porto](https://repositorio-aberto.up.pt/bitstream/10216/177047/2/801523.pdf)).
- **Halten sich Zugmaschinen bereit?** Ja, am arbeitenden Kran. Ihre Runde beginnt mit dem Warten unter der Brücke (Abschnitt 2). Zu eigenen Warteflächen für Zugmaschinen ohne Arbeit wurde nichts gefunden. Der Abstellplatz im Spiel folgt Leons Vorgabe.
- **Kommt man an haltenden Fahrzeugen vorbei?** Zwischen Lagerblöcken gibt es Überholspuren ([Konecranes](https://konecranes.com/discover/the-case-for-automated-rtg-container-handling)). In Göteborg dürfen Lkw im Lagerbereich weder Pause machen noch untätig herumstehen ([APM Terminals Göteborg](https://www.apmterminals.com/en/gothenburg/practical-information/driver-information)).
- **Wer hat Vorrang?** In seinem Arbeitsbereich hat der Reach Stacker Vorfahrt ([ECT Delta, Verkehrsregeln](https://www.ect.nl/sites/d10p.ect.nl/files/2026-07/ect_bvr_hprotterdam_4a_en.pdf)).
- **Pausen:** Brückenfahrer wechseln sich spätestens nach vier Stunden ab ([Hafenlexikon](https://epub.sub.uni-hamburg.de/epub/volltexte/2022/141158/pdf/2018_08_02_Hafenlexikon.pdf)), oft schon nach zwei ([KomNet NRW](https://www.komnet.nrw.de/_sitetools/dialog/2679)). Am Burchardkai sollen Brücken und Portalhubwagen nach einem neuen Arbeitszeitmodell ohne Pausen durchlaufen, das Datum des Artikels ist nicht bekannt ([VerkehrsRundschau](https://www.verkehrsrundschau.de/nachrichten/lager-umschlag/container-terminal-burchardkai-fuehrt-verbessertes-arbeitszeitmodell-ein-2990650)).

## 17. Quellen

Alle abgerufen am 2026-12-27. **Auszug** bedeutet: nur der Textausschnitt aus der Suche wurde gelesen. **Geöffnet** bedeutet: Seite oder Dokument wurde aufgerufen und ausgewertet, bei Zeilen mit mehreren Links mindestens das genannte.

| Nr. | Quelle | Herausgeber, Jahr | Gelesen |
|---|---|---|---|
| Q1 | [Container Terminal Performance](https://documents1.worldbank.org/curated/en/099103026152033883/pdf/P509479-2ec7a9c5-9ed5-4252-ab11-a2f60747db87.pdf) | Weltbank, 2026 | gezielt ausgewertet, letzte Seiten fehlen |
| Q2 | [LRS 545 Toplift](https://assets-cdn.liebherr.com/assets/api/70d53289-6451-49ef-a71a-edc5483d6612/Original), [LRS 545 Intermodal](https://assets-cdn.liebherr.com/assets/api/0f77e3e2-9aee-480f-94e6-be80c28ff3b3/Original), [Produktseite](https://www.liebherr.com/en-in/p/lrs545-4397685) | Liebherr | Datenblatt Toplift geöffnet |
| Q3 | [RS45 Tech Guide 2026](https://www.hyster.com/4a4384/globalassets/coms/hyster/apac/product%20brochures/container-handler/rs45-b921-tg-v1r1-apic-0826-rev.pdf), [RS45 Tech Guide](https://hyster.com/globalassets/coms/hyster/latin-america/documents/trucks/container-handlers/5028hgc5sp001-e-en-bz-rs45-lam-tech-guide.pdf). Tempo: Lectura zu [ERG450](https://www.lectura-specs.com/en/model/forklifts/reach-stacker-kalmar/erg450-65s5-11761720) und [DRF 450](https://www.lectura-specs.com/en/model/forklifts/reach-stacker-kalmar/drf-450-70-s5xs-1024439) | Hyster 2026, Datenbank Lectura | Auszug |
| Q4 | [Straddle Carriers 2023](https://www.konecranes.com/sites/default/files/2023-05/7358_Konecranes_Straddle_Carriers_tech_document_2023_v10.pdf), [Ausgabe 2024](https://konecranes.com/system/files/2024-06/7583_konecranes_noell_straddle_carrier_technical_document_new_brand_v6.pdf), [Sprinter Carrier](https://www.konecranes.com/system/files/2023-10/7437_konecranes_ports_sprinter_carriers_tech_document_2023_v2.pdf), [A-STRAD](https://www.konecranes.com/equipment/container-handling-equipment/konecranes-noell-strad) | Konecranes, 2023 und 2024 | Ausgabe 2023 geöffnet |
| Q5 | [Straddle Carrier, Datenblatt](https://www.kalmarglobal.com/49d2cb/globalassets/media/317759/317759_Straddle-Carrier-for-end-to-end-operations-datasheet_web.pdf.pdf), [Shuttle-Ausführung](https://kalmarglobal.com/49d281/globalassets/media/317761/317761_Straddle-Carrier-for-shuttle-operations_web.pdf.pdf), [Broschüre](https://kalmarglobal.com/globalassets/equipment/straddle-carriers/Kalmar-Straddle-Carrier-Brochure), [Elektrisch](https://www.kalmarglobal.com/equipment/straddle-carriers/fastcharge-straddle) | Kalmar | Auszug |
| Q6 | [TT7 EV](https://www.kalmarglobal.com/equipment/terminal-tractors/tt7-ev-terminal-tractor/) | Kalmar | Auszug |
| Q7 | [Terberg EV](https://www.terbergspecialvehicles.com/en/development/electric/), [Yard Tractors](https://www.terbergspecialvehicles.com/en/products/tractors/yard-tractors/), [YT202-EV Datenblatt 2014](https://issuu.com/nc-nielsen.dk/docs/terberg_yt202-ev_4x2_e_2014-1_uk). Händler: [YT182](https://www.exapro.com/terberg-yt182-p260323174/), [YT203](https://www.eliftruck.com/details/962889-2847/year-2024-fuel-electric-make-terberg-model-yt203/type-spotting-tractor-capacity-80000-condition-new), [YT202-EV gebraucht](https://www.truckscout24.com/tsp/ts-229-61-576) | Terberg, Händler. Händlerangaben sind schwache Quellen | Auszug |
| Q8 | [AGV](https://d7.konecranes.com/node/276411), [Lift AGV](https://d7.konecranes.com/node/276416), [Übersicht](https://konecranes.com/node/4351), [Neue Generation](https://www.konecranes.com/discover/the-next-generation-agv-energy-efficiency-high-availability-and-low-operating-cost), [Kalmar FastCharge AGV](https://www.kalmarglobal.com/48ea97/globalassets/media/204161/204161_AGV-data-sheet-Web-singles.pdf) | Konecranes, Kalmar | Datenblatt Kalmar geöffnet |
| Q9 | [Battery AGV](https://hhla.de/en/innovation/research-and-funding/battery-agv), [Port Technology](https://www.porttechnology.org/?p=137988) | HHLA, Port Technology 2023 | HHLA geöffnet |
| Q10 | [Electrification of AGV fleet](https://hhla.de/en/media/news/detail-view/electrification-agv-cta), [Charging infrastructure completed](https://hhla.de/en/media/news/detail-view/cta-agv-charging-infrastructure-completed), [Port Technology](https://porttechnology.org/news/hhla-completes-automated-guided-vehicle-charging-points) | HHLA 2022, Port Technology | Meldung zur Ladeinfrastruktur geöffnet |
| Q11 | [RTG Datenblatt 2026](https://www-assets.liebherr.com/media/bu-media/lhbu-mcc/downloads-und-brosch%C3%BCren-neu/brosch%C3%BCren/container-cranes-(lcc)/liebherr-port-equipment-rtg-datasheet-2026.pdf), [RTG Technical Description](https://www-assets.liebherr.com/media/bu-media/lhbu-mcc/downloads-and-brochures/brochures/lcc/liebherr-rtg-cranes-technical-description.pdf), [RTG Broschüre](https://www-assets.liebherr.com/media/bu-media/lhbu-mcc/downloads-and-brochures/brochures/lcc/liebherr-rtg-cranes-brochure.pdf), [RMG](https://www-assets.liebherr.com/media/bu-media/lhbu-mcc/downloads-and-brochures/brochures/lcc/liebherr-rmg-technical-description.pdf) | Liebherr | Datenblatt 2026 geöffnet |
| Q12 | [RTG 2024](https://konecranes.com/sites/default/files/2024-11/7681_rtg_technical_document_v7.pdf), [EAS RTG](https://www.konecranes.com/system/files/2024-10/7669_konecranes_eas_rtg_technical_document_v1.pdf), [RTG 2010](https://lamong.konecranes.com/sites/default/files/download/konecranes_brochure_rubber_tyred_gantry_crane_english_201003.pdf), [RMG 2023](https://konecranes.com/sites/default/files/2023-11/konecranes_rmg_tech_document_final_nov_2023.pdf). Länge: [Kalmar RMG](https://www.kalmarglobal.com/49c3b0/globalassets/media/11038/11038_RMG-Data-sheet-web-singles.pdf) | Konecranes, Kalmar | Auszug |
| Q13 | [Künz bei APMT Maasvlakte II](https://www.porttechnology.org/wp-content/uploads/2020/08/Kuenz_at_APMT_Maasvlakte_II.pdf), [Künz bei CTA und CTB](https://www.porttechnology.org/wp-content/uploads/2020/08/Kuenz_at_CTA_-_CTB_Hamburg.pdf) | Künz, um 2017 | Auszug |
| Q14 | [L 550 bis L 586](https://storage.mtender.gov.md/get/f60bbd81-bc92-4323-b5df-6d50bb7e27c5-1760620043699), [L 586 Produktinformation](https://assets-cdn.liebherr.com/assets/api/3a88d471-fbd2-4efd-ad4e-5470354f04c0/Original), [Verbrauch](https://www.liebherr.com/en-nc/products/wheel-loaders/l-586-xpower-5772780). Maße: [Lectura](https://www.lectura-specs.com/en/model/construction-machinery/wheel-loaders-liebherr/l-586-xpower-11720881) | Liebherr, Datenbank Lectura | Auszug |
| Q15 | [Empty container handlers](https://www.kclifttrucks.com/node/186), [Übersicht](https://www.konecranes.com/discover/empty-container-handlers-for-your-world) | Konecranes | Auszug |
| Q16 | [DCG80-110](https://www.kalmarglobal.com/equipment/masted-container-handlers/empty-container-handler-DCG80/). Lautstärke: [AllMachines](https://www.allmachines.com/forklifts/kalmar-dcg110-45es) | Kalmar, Datenbank | Auszug |
| Q17 | [875 E](https://www.sennebogen.com/fileadmin/8_Downloads/8_1_Umschlagmaschinen/875_M_R_E-Serie_Hybrid/Brochure_875_E.pdf), [Pressetext](https://sennebogen.com/en/news/news-press/sennebogen-875-e-series-the-optimal-machine-for-port-handling) | Sennebogen | Auszug |
| Q18 | [875 E, ältere Broschüre](https://www.terra-world.com/content/download/48133/file/Brochure_875_E.pdf), [875 G](https://www.sennebogen.com/fileadmin/8_Downloads/8_1_Umschlagmaschinen/875_G-Serie/875G_en.pdf), [875 G Produktseite](https://www.sennebogen.com/en/products/material-handler/sennebogen-875-g) | Sennebogen | Auszug |
| Q19 | [870 E Hybrid](https://pdf.directindustry.com/pdf/sennebogen-maschinenfabrik-gmbh/870-e-hybrid/40145-1158661.html) | Sennebogen, Katalogseite | Auszug |
| Q20 | [895 E](https://www.sennebogen.com/fileadmin/8_Downloads/8_1_Umschlagmaschinen/895_R_E-Serie_Hybrid/895_R_EN.pdf) | Sennebogen | Auszug |
| Q21 | [A25](https://www.volvoce.com/-/media/aprimo/pdf/articulated-haulers/a25/product-guide-a25-stv-de-25-20065997-a.pdf), [A30](https://www.volvoce.com/-/media/aprimo/pdf/articulated-haulers/a30/product-guide-a30-stv-de-25-20066003-a.pdf), [A40](https://volvoce.com/-/media/aprimo/pdf/articulated-haulers/a40/product-guide-a40-stv-de-25-20064452-b.pdf), [Elektrische Dumper](https://www.electrive.net/2025/04/09/volvo-ce-stellt-elektrische-dumper-vor/). Maße: [Gebrauchtinserate](https://www.truckscout24.de/baumaschinen/gebraucht/dumper) | Volvo CE, electrive 2025, Händler (schwach) | Auszug |
| Q22 | [Hyster 2,0 bis 3,5 t](https://www.hyster.com/globalassets/coms/hyster/emea/documents/trucks-literature/internal-combustion-trucks-pneumatic-tyre/h2.0-3.5a/3991679-expanded-a-series-h2.0-3.5a-r177-tg-rev.06-de-online.pdf), [elektrisch 2,5 bis 3 t](https://www.hyster.com/globalassets/coms/hyster/emea/documents/trucks-literature/4-wheel-electric-forklift-trucks/j2.5-3.0xnl/3991646-j2.5-3.0xnl-a276-tg-rev01-de-low-res.pdf), [4 bis 5 t](https://hyster.com/globalassets/coms/hyster/emea/documents/trucks-literature/internal-combustion-trucks-pneumatic-tyre/h4.0-5.0ut/3997129-hyster-h4.0-5.0ut-a3c6-rev-03-de.pdf), [5 bis 7 t](https://www.hyster.com/globalassets/coms/hyster/emea/documents/trucks-literature/internal-combustion-trucks-pneumatic-tyre/h5.0-7.0ut/3997121-hyster-h5.0-7.0ut6-a3d0-rev-04-de.pdf), [Linde 2,5 bis 3,5 t](https://foerdertechnik.lindig.com/media/Datasheets/DE_tb_h25_35evo_br393_02_dt_b_0416.pdf) | Hyster, Linde | Auszug |
| Q23 | [DCG180-330](https://cdn.forkliftcenter.com/media/productattachments/files/Brochure_Kalmar_DCG330.pdf), [Übersicht der Klassen](https://www.kalmarglobal.com/equipment/forklift-trucks/), [elektrisch](https://www.kalmarglobal.com/49bb80/globalassets/media/268855/268855_The-Kalmar-Electric-Heavy-Forklift-Brochure.pdf). Tempo, Gewicht, Dorn: Lectura zu [DCG330](https://www.lectura-specs.com/en/model/forklifts/diesel-forklifts-kalmar/dcg330-12lb-11761716) und [DCG450](https://www.lectura-specs.com/en/model/forklifts/diesel-forklifts-kalmar/dcg450-12s-11738407) | Kalmar, Datenbank Lectura | Broschüre DCG330 geöffnet |
| Q24 | [Scheuerle SPMT](https://www.tii-group.com/tii-scheuerle/our-solutions/spmt/scheuerle-spmt), [Mammoet Datenblatt](https://www.mammoet.com/siteassets/06-equipment/transport/self-propelled-modular-transporter/datasheet-SPMT-Scheuerle), [Sarens](https://www.sarens.com/media/1518047/spb_-_spmt_-_draft_05.2017.pdf) | TII Scheuerle, Mammoet, Sarens 2017 | Auszug |
| Q25 | [Datenblatt mit Achslast und Tempo](https://prismlogistics.ae/wp-content/themes/prism/pdf/prismlogistics_SPMT.pdf) (Kopie), [Fagioli](https://fagiolipolska.fagioli.com/en/pdf/01%20FAGIOLI%20TECHNICAL%20DATA%20SPMTs%2036%2040%2048%2060%20ton.pdf) | Scheuerle, Fagioli | Auszug |
| Q26 | [G 6](https://www.eisenbahn-kurier.de/images/stories/hersteller-pfds/g_6_de.pdf) | Vossloh, 2008 | geöffnet |
| Q27 | [DE 18](https://www.vl-rs.com/cms/upload/common_downloads/factsheets/VR-Factsheet-DE18-DE.pdf) | Vossloh Rolling Stock, 2023 | Auszug |
| Q28 | [H3 Hybridlok](https://www.deutschebahn.com/de/nachhaltigkeit/massnahmen/db-eco-hybrid) | Deutsche Bahn | Auszug |
| Q29 | [DE 18 Smart Hybrid](https://www.vl-rs.com/cms/upload/factsheets/VR-Factsheet-DE18_SH-DE-screen.pdf) | Vossloh Rolling Stock | Auszug |
| Q30 | [Alternative Antriebe für Rangierloks](https://core.ac.uk/download/511431267.pdf), [Vorstudie Duisport](https://www.dlr.de/de/fk/forschung-transfer/projekte/fahrzeugsysteme-und-technologiebewertung/vorstudie-wasserstoffrangierlokomotive-duisport) | Studie (Herausgeber im Auszug nicht erkennbar), DLR | Auszug |
| Q31 | [Unimog Road-Rail](https://special.mercedes-benz-trucks.com/en/unimog-road-rail.html), [U 423 Rangierfahrzeug](https://special.mercedes-benz-trucks.com/fileadmin/user_upload/Documents/Unimog_2-Wege/DAIML_16_1684_ENG-02_exhibit_U423_shunting_vehicle.pdf), [Kosten gegen Lok](https://www.mercedes-benz-trucks.com/en_IE/models/unimog-implement-carrier/applications/road-rail.html), [Foto](https://www.mercedes-benz-trucks.com/sn/en/experience/stories/road-rail/one-unimog-replaces-two-shunting-locomotives.html). Gleisradius: [VerkehrsRundschau 2014](https://www.verkehrsrundschau.de/nachrichten/nfz-fuhrpark/mercedes-praesentiert-unimog-fuer-strasse-und-schiene-2999468) | Mercedes-Benz, Fachpresse | Übersicht geöffnet |
| Q32 | [Rotrac RR](https://www.zwiehoff.com/wp-content/uploads/2025/05/Zwiehoff_Rotrac_RR_Prospekt_2025_DE_250519_A4.pdf), [Rotrac RRe](https://www.zwiehoff.com/wp-content/uploads/2025/05/Zwiehoff_RotracRRe_Power_2025_DE_250508_A4.pdf) | Zwiehoff, 2025 | Auszug |
| Q33 | [Zweiwege-Unimog](https://regiotrans.kuhn-fachmedien.de/wp-content/themes/kuhn-magazin/pdf/mpdf/kuhn/print-post.php?postid=277) | Regiotrans, 2018. Fachpresse | Auszug |
| Q34 | [Preventative maintenance of straddle carriers](https://strathprints.strath.ac.uk/88217/1/Li-etal-JTSCM-2015-Preventative-maintenance-of-straddle-carriers.pdf) | Li u. a., Journal of Transport and Supply Chain Management, 2015 | gezielt ausgewertet |
| Q35 | [Technical professions](https://hhla.de/en/magazine/technical-professions) | HHLA, um 2023 | geöffnet |
| Q36 | [Port of Hamburg Magazine 2/2018](https://www.hafen-hamburg.de/assets/files/magazin/poh22018_en/files/basic-html/page26.html), [Serienfahrzeug 2018](https://www.hafen-hamburg.de/en/news/green-electricity-agvs-in-serial-production---35938) | Hafen Hamburg Marketing, 2018 | Auszug |
| Q37 | [Container terminal equipment maintenance](https://heavyvehicleinspection.com/blog/post/container-terminal-equipment-maintenance-downtime-reduction) | HVI, Softwareanbieter. Werbetext | Auszug |
| Q38 | [Vossloh G6](https://en.wikipedia.org/wiki/Vossloh_G6) | Wikipedia. Schwache Quelle | Auszug |
| Q39 | [Empty Container Handler DCG80-110](https://cdn.forkliftcenter.com/media/productattachments/files//k/a/kalmar-empty-container-handler-dcg80-110.pdf) | Kalmar, Kopie beim Händler | geöffnet |
| Q40 | [Safety Instructions for Driving on the Terminal](https://www.ntb.eu/wp-content/uploads/ntb/NTB-Safety-Instructions-For-Accessing-And-Driving-On-The-Terminal.pdf) | North Sea Terminal Bremerhaven | geöffnet |
| Q41 | [ESC Straddle Carrier, Technical Specification](https://cms-cd.apmterminals.com/-/media/mainsite/global/corporate/used-equipment/100893-100896/technical-specification.pdf?rev=23b5a48a0b414e81ba47da059dc21f1f&hash=24783F09828D9787BE173BBC58B18432) | Kalmar, veröffentlicht von APM Terminals | geöffnet |
| Q42 | [Terminal Safety Rules Akaba](https://www.apmterminals.com/en/aqaba/practical-information/terminal-safety-rules), [Swissterminal](https://www.swissterminal.com/wp-content/uploads/2024/05/Safety-instructions-for-truck-driver_EN-1.pdf), [Rijeka](https://cdnweb.ictsi.hr/s3fs-public/2020-10/terminal-traffic-and-conduct-regulations.pdf) | APM Terminals, Swissterminal, ICTSI | Akaba geöffnet, sonst Auszug |
| Q43 | [Equipment](https://www.ntb.eu/de/unternehmen/equipment/) | North Sea Terminal Bremerhaven | geöffnet, mit Foto |
| Q44 | [Vortänzer im Hafenballett](https://hhla.de/magazin/vortaenzer-im-hafenballett) | HHLA, 2023 | geöffnet, mit Foto |
| Q45 | [Wash station Tollerort](https://www.environmental-expert.com/articles/hhla-container-terminal-wastewater-treatment-and-recirculation-plant-for-new-van-carrier-wash-statio-841257) | EnviroChemie, Lieferant, 2020 | geöffnet |
| Q46 | [CTB Werkstattneubau](https://www.ighansen.de/detail/ctb-werkstattneubau.html) | Ingenieurbüro Hansen, Jahr nicht genannt | geöffnet |
| Q47 | [Feuerwehrfahrzeug-Typenliste](https://www.din.de/resource/blob/799602/fbfa9b4e4ab07cb314e8226264f590fe/feuerwehrfahrzeug-typenliste-24-fassung-2021-05-data.pdf) | DIN, 2021 | geöffnet |
| Q48 | [HLF, 7. Generation](https://www.feuerwehr.hamburg/hilfeleistungsloeschfahrzeug-7-generation--1058702) | Feuerwehr Hamburg | geöffnet |
| Q49 | [Tankwagen](https://www.firma-schmitz-gmbh.de/tankwagen/) | Schmitz Brennstoffe, Betreiber | geöffnet |
| Q50 | [Sprinter-Maße nach Variante](https://vanplot.com/de/blog/mercedes-sprinter-masse-nach-variante) | Vanplot, 2026. Schwache Quelle | geöffnet |
| Q51 | [VS9](https://www.brock-kehrtechnik.de/produkte/grosskehrmaschinen/vs9), [MaxPowa V65](https://www.buchermunicipal.com/de/de/products/kehrfahrzeuge/grosskehrfahrzeuge/maxpowa-v65) | Brock, Bucher | geöffnet |
| Q52 | [Skid loaders and excavators in ships](https://techcon.eng.br/en/generalen/what-do-skid-loaders-and-excavators-have-to-do-with-ships-equipment-is-lifted-into-the-ships-hold-to-perform-various-activities/), [Skid Steer Loaders](https://www.cat.com/en_GB/products/new/equipment/skid-steer-and-compact-track-loaders/skid-steer-loaders.html) | TechCon, Ingenieurbüro für Hebetechnik, 2024. Caterpillar | geöffnet |
| Q53 | [Multi Trailer System](https://www.buiscar.com/products/terminal-trailers/multi-trailer-system-mts/), [The Use of Multi-Trailer Systems](https://hvttforum.org/wp-content/uploads/2019/11/THE-USE-OF-MULTI-TRAILER-SYSTEMS-Boezeman-.pdf) | Buiscar. Tagungsbeitrag, TU Delft, Jahr nicht erkannt | geöffnet |
| Q54 | [Terminal Trailer](https://ntgroup.com/product/terminal-trailer-2-axels/) | NT Group | geöffnet |
| Q55 | [Hafenumschlag](https://www.rova-mix.de/rova_mix/hafenumschlag/) | ROVA, Betreiber in Wilhelmshaven, Berne und Papenburg | geöffnet |
| Q56 | [Hafenumschlag](https://www.sennebogen.com/branchen/hafenumschlag) | Sennebogen | geöffnet |
| Q57 | [Optimal number of yard trucks in smaller container terminals](https://etrr.springeropen.com/counter/pdf/10.1186/s12544-021-00482-6.pdf) | Stojaković und Twrdy, European Transport Research Review, 2021 | geöffnet, Tabellen nicht lesbar |
| Q58 | [Visible and audible signals of driverless industrial trucks](https://www.flurfoerderzeuge.de/fileadmin/user_upload/FuI_Guideline_AGV_Signals_GB_final.pdf) | Leitfaden für fahrerlose Flurförderzeuge, Jahr nicht erkannt | geöffnet |
| Q59 | [Vehicle Reversing Alarms](https://brigade-electronics.com/warning-systems/reversing-and-warning-alarms/) | Brigade Electronics, Hersteller | geöffnet |
| Q60 | [Wasserstoff-Van-Carrier](https://hhla.de/medien/news/detailansicht/hhla-testet-wasserstoff-van-carrier-am-container-terminal-tollerort) | HHLA, 2025 | geöffnet |
| Q61 | [TT612d Datenblatt](https://www.bellifttrucks.com/downloads/datasheets/KALMAR_TT612D_datasheet.pdf) | Kalmar, Kopie beim Händler | geöffnet |
| Q62 | Bildersuche zu den genannten Fahrzeugen, dazu Fotos in Q43 und Q44 | Bing, Dezember 2026 | gesichtet, nichts übernommen |
| Q63 | [AGV](https://www.konecranes.com/en-za/port-equipment-services/container-handling-equipment/automated-guided-vehicles/agv) | Konecranes | geöffnet |
| Q64 | [Collision Warning System](https://www.kalmarglobal.com/equipment/straddle-carriers/straddle-carrier-safety-features/collision-warning-system/) | Kalmar | geöffnet |

Dazu: [R02 Container](R02-container.md), [R03 Trockenes Schüttgut](R03-trockenes-schuettgut.md).
