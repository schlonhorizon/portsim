# R19 Fuhrpark: Fahrzeuge und Lagergeräte

Stand 2026-12-27 · Bearbeitet von Claude · Auftrag: [AUFTRAEGE.md](AUFTRAEGE.md), Regeln: [README](README.md)

**Erster Durchgang.** Das Webkontingent reichte nicht für alle Fahrzeuge. Was fehlt, steht in Abschnitt 16.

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
- **Hafenfahrzeuge sind langsam.** Die meisten liegen zwischen 20 und 30 km/h. Portalkrane auf Reifen schaffen leer rund 8 km/h, große Umschlagbagger höchstens 6.
- **Größe ist der Reiz.** Ein Portalhubwagen ist 12,75 m hoch [R02], ein Reach Stacker wiegt leer 69 t [Q2], der größte gefundene Umschlagbagger 420 t [Q20].
- **Die Zukunft lässt sich gut stufen:** Diesel, Hybrid, Batterie, dann autonom. Altenwerder hat alle 95 autonomen Fahrzeuge auf Batterie umgestellt, eine Ladung dauert 90 Minuten [Q9, Q10].
- **Vorschlag für die ersten 15 Modelle:** Abschnitt 15. Vorn stehen Zugmaschine mit Anhänger, Reach Stacker und Radlader.
- **Größte Lücken:** Feuerwehr, Tankwagen, Werkstattwagen, reine Kehrmaschine, Bagger für den Laderaum, Farben und Warntöne.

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

In echt kommen Schwankungen dazu: Mal warten drei Fahrzeuge, mal keins. Ein kleiner Überschuss ist deshalb sinnvoll.

### Reine Fahrzeit für 500 m (Ableitung aus Höchsttempo, ohne Anfahren und Kurven)

| Fahrzeug | Tempo | Zeit |
|---|---|---|
| Zugmaschine | 40 km/h | 45 s |
| Portalhubwagen, zwei übereinander | 30 km/h | 60 s |
| Reach Stacker, beladen | 20 km/h | 90 s |
| Autonomes Fahrzeug | 21,6 km/h | 83 s |
| Reifenportalkran, leer | 7,8 km/h | 231 s |

Bei 500 m je Richtung fährt die Zugmaschine also nur etwa 1,5 von 12 Minuten. Der Rest ist Warten, Rangieren und Aufsetzen. Kürzere Wege helfen, kürzere Schlangen oft mehr (Ableitung).

## 3. Verfahren im Vergleich

### 3.1 Wer braucht wen?

| Lagersystem | Fährt zwischen Kai und Lager | Stapelt | Je Brücke | Folge |
|---|---|---|---|---|
| Portalhubwagen | er selbst | er selbst | Ø 3 bis 3,5, einzelne Brücken 2,5 bis 4 [Q1] | ein Gerätetyp, kein Warten aufeinander |
| Reifenportalkran | Zugmaschine | Portalkran | 2,5 bis 4 Krane, dazu rund 6 Zugmaschinen [Q1] | zwei Stellen, an denen es klemmen kann |
| Schienenportalkran | Zugmaschine | Portalkran | nicht gefunden | wie oben, ortsfest |
| Automatischer Lagerkran | autonomes Fahrzeug | Lagerkran | rund 6 bis 7 Fahrzeuge [R02] | Fahrer entfallen, Ladeplätze kommen dazu |
| Reach Stacker | Zugmaschine oder er selbst | Reach Stacker | nicht gefunden | für kleine Mengen und die Bahn |
| Leercontainerstapler | Zugmaschine | Stapler | nicht gefunden | nur für das Leerdepot |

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
| **Hybrid** | Portalhubwagen [Q4], Umschlagbagger mit Energierückgewinnung [Q17], Rangierlok mit Batterie und kleinem Generator [Q28, Q29] | keine neue Infrastruktur nötig [Q4] | braucht weiter Kraftstoff |
| **Batterie** | Zugmaschine 105 bis 310 kWh [Q6, Q7], Portalhubwagen [Q4, Q5], Schwerlaststapler [Q23], Reach Stacker [Q3], autonomes Fahrzeug [Q8] | leise, kein Abgas vor Ort | Ladeplätze, Netzanschluss, Ladezeit |
| **Kabel** | Umschlagbagger mit elektrischem Antrieb und Kabeltrommel [Q18] | kein Akku | bleibt am Kabel |
| **Ferngesteuert** | Rangierfahrzeuge per Funk [Q31], Schwerlastmodule [Q24], Reifenportalkran mit Fernbedienung als Option [Q12] | ein Bediener kann draußen oder im Büro stehen | Funk und Kameras nötig |
| **Autonom** | autonomes Fahrzeug [Q8], Portalhubwagen [Q5], Lagerkran [Q13] | läuft nach Plan, ohne Fahrer | abgesperrte Fläche, Umbau im laufenden Betrieb schwierig |
| **Wasserstoff** | Portalhubwagen als Antriebsoption beim Hersteller [Q4], Vorstudie für Rangierloks in Duisburg [Q30] | schnelles Tanken erhofft | im gefundenen Material noch kein Alltag |

**Ladezeiten im Vergleich**

- Autonomes Fahrzeug in Altenwerder: 90 Minuten voll [Q10]. Hersteller nennt 1 bis 2 Stunden, etwa viermal so schnell wie Bleibatterien [Q8].
- Ältere Lösung: Station, die Bleibatterien automatisch in rund 5 Minuten tauscht [Q8].
- Portalhubwagen mit Schnellladung: 30 bis 180 Sekunden bei 600 kW, mitten im Betrieb [Q5]. Herstellerangabe.

## 4. Geräte und Fahrzeuge

### 4.1 Übersicht

Maße in Metern, L × B × H. „n. g.“ heißt nicht gefunden.

| Fahrzeug | Maße | Leergewicht | Tragkraft | Tempo leer / beladen | Wendekreis (Radius außen) | Quelle |
|---|---|---|---|---|---|---|
| Reach Stacker | 11,8 × 4,5 × 5,0 | 62 bis 79 t | 45 / 31 / 16 t in Reihe 1 / 2 / 3 | 25 bis 26 / 20 km/h | rund 9 m | [Q2, Q3] |
| Portalhubwagen | 10,0 × 4,9 × 12,75 | 63 t | 40 bis 50 t | 24 bis 30 km/h | 9,3 bis 9,6 m | [R02, Q4, Q5] |
| Reifenportalkran | 13,3 bis 13,7 lang, Spannweite 20,8 bis 29,4 | 116 bis 138 t | 40 bis 50 t | 7,8 bis 8,1 / 4,2 bis 5,4 km/h | dreht Räder um 90° | [Q11, Q12] |
| Schienenportalkran | 25 bis 28 lang, Spannweite bis 48 | n. g. | 40 bis 65 t | 7,2 bis 9 km/h | auf Schienen | [Q12] |
| Automatischer Lagerkran | Spurweite 27,8 bis 40,1 | n. g. | 42 t | bis 10,8 und 16,2 km/h | auf Schienen | [Q13] |
| Leercontainerstapler | Radstand 3,75 bis 4,55 | n. g. | 8 bis 11 t | n. g. | n. g. | [Q15, Q16] |
| Zugmaschine | 5,25 × 2,55 × 3,35 | rund 8 t | 50 bis 90 t Zuggewicht | bis 40 km/h | 6,4 bis 6,9 m | [Q6, Q7] |
| Autonomes Fahrzeug | 14,8 × 3,0 × 1,9 (mit Hubtisch 2,4) | 25 bis 39 t | 70 t | 21,6 bis 25 km/h, Kurve 9 bis 11 | n. g. | [Q8] |
| Radlader, groß | 10,0 × 3,4 × 3,7 | 32,6 t | Schaufel 5 bis 8,5 m³ | 33 km/h | 8,35 m | [Q14] |
| Umschlagbagger | Reichweite 27 bis 40 | 95 bis 420 t | 7,5 t (140-t-Klasse) | 6 km/h Räder, 2 Raupen | n. g. | [Q17 bis Q20] |
| Muldenkipper | rund 10,2 × 2,9 × 3,4 | 21,6 t | 25 bis 39 t | 53 bis 57 km/h | n. g. | [Q21] |
| Gabelstapler 2 bis 3,5 t | 3,6 × 1,2 (mit Gabel) | n. g. | 2 bis 3,5 t | 17 bis 22 km/h | rund 2,4 m | [Q22] |
| Gabelstapler 4 bis 7 t | n. g. | n. g. | 4 bis 7 t | 22 bis 30 km/h | 2,9 m (4 bis 5 t) | [Q22] |
| Schwerlaststapler | 6,1 bis 6,9 (ohne Gabel) × 3,1 bis 3,4 × 3,4 | 41,5 t (33-t-Klasse) | 18 bis 33 t, Klassen bis 85 t | 27 / 24 km/h | 5,6 bis 6,6 m | [Q23] |
| Schwerlastmodul, 6 Achslinien | 8,4 × 2,43 × 1,5 | 24 t | 216 t | 10 / 1 bis 5 km/h | dreht fast auf der Stelle | [Q24, Q25] |
| Rangierlok, klein | 10,4 × 3,1 × 4,2 | 60 bis 67,5 t | zieht | n. g. | n. g. | [Q26] |
| Rangierlok, groß | 17,0 lang | 80 bis 90 t | zieht | n. g. | Gleisradius ab 75 m | [Q27] |
| Zweiwegefahrzeug | n. g. | 18 bis 40 t | zieht 1.000 bis 4.000 t | Straße 90, Schiene 50, beim Rangieren 25 km/h | Gleisradius ab 18 m | [Q31, Q32] |

### 4.2 Container

**Reach Stacker**

- **Aufgabe:** Container heben, stapeln und kurz fahren. Der Teleskoparm greift auch über eine Reihe hinweg.
- **Größe:** 8,5 m langes Fahrzeug, mit Greifrahmen 11,8 m. Radstand 6,5 m, Arm bis 17,8 m hoch [Q2].
- **Leistung:** fünf Container hoch. Reihe 1 45 t, Reihe 2 31 t, Reihe 3 16 t [Q2]. Ein schwerer Container lässt sich also nur aus der ersten Reihe holen (Ableitung).
- **Gang:** rund 14 m Breite mit 40-Fuß-Container, rund 12 bis 12,5 m mit 20 Fuß [Q3]. Das erklärt den Platzbedarf.
- **Bewegliche Teile:** Arm hebt und fährt aus, Greifrahmen dreht und wird länger, Hinterräder lenken.
- **Antrieb und Personal:** Diesel mit 230 kW [Q2], auch elektrisch [Q3]. Ein Fahrer.
- **Varianten:** Greifarme von oben oder zusätzliche Klammern für Sattelauflieger [Q2].

**Portalhubwagen (Van Carrier, Straddle Carrier)**

- **Aufgabe:** fährt über den Container, hebt ihn zwischen seinen Beinen und stapelt.
- **Größenklassen:** Stapeln „eins über zwei“ mit rund 30 km/h und „eins über drei“ mit rund 24 km/h [Q4]. Der andere Hersteller nennt 25 bis 30 km/h [Q5]. Dazu eine niedrige Ausführung, die vor allem fährt.
- **Tempo beladen:** beim einen Hersteller gleich wie leer [Q4], beim anderen je nach Modell etwas langsamer [Q5].
- **Wendekreis:** innen 3,6 m, außen 9,3 bis 9,6 m [Q4, Q5, R02]. Lichte Weite zwischen den Beinen 3,5 m [Q5].
- **Bewegliche Teile:** Greifrahmen fährt an den Beinen hoch und runter, alle Räder lenken, Kabine sitzt oben an der Seite.
- **Antrieb:** dieselelektrisch, Hybrid, Batterie, Wasserstoff als Option [Q4]. Autonom erhältlich [Q5].

**Reifenportalkran (RTG)**

- **Aufgabe:** überspannt Containerreihen und eine Fahrspur, stapelt und belädt Lkw.
- **Größenklassen:** 5, 6, 7 oder 8 Reihen plus Fahrspur mit 20,8 / 23,6 / 26,5 / 29,4 m Spannweite [Q11]. Hubhöhe 12,3 m (eins über drei) bis 21 m (eins über sechs) [Q11, Q12].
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
- **Größenklassen:** 8 bis 11 t. Die großen haben 4,5 m Radstand, die kleinen 3,75 m [Q15].
- **Bewegliche Teile:** sehr hoher Hubmast, seitlich greifender Rahmen. Kabine mittig oder hinten.
- **Antrieb:** Diesel mit 160 bis 185 kW [Q16], auch elektrisch [Q15].

**Zugmaschine mit Anhänger**

- **Aufgabe:** zieht Containeranhänger zwischen Kai, Lager, Bahn und Leerdepot.
- **Größe:** kurzer Zweiachser mit einer Kabine für eine Person. Länge 5,25 m [Q7, Händlerangabe], Breite 2,55 m [Q6]. Mit 40-Fuß-Anhänger rund 15 bis 16 m lang (Ableitung: 5,25 + 12,2 − rund 2 m Überdeckung, die Überdeckung ist angenommen).
- **Leistung:** 50 bis 90 t Zuggewicht [Q6, Q7]. Sattelplatte lässt sich anheben, damit der Fahrer die Stützen des Anhängers nicht kurbeln muss.
- **Tempo:** bis 40 km/h [Q7, Händlerangabe]. Tempolimits im Terminal wurden nicht gefunden.
- **Antrieb:** Diesel oder Batterie mit 105 bis 310 kWh, Schnellladung mit 150 kW [Q6, Q7].

**Autonomes Fahrzeug (AGV)**

- **Aufgabe:** flacher Wagen ohne Kabine zwischen Brücke und Lagerblock.
- **Größe:** 14,8 × 3,0 m, Ladefläche 1,9 m hoch [Q8]. Mit Hubtisch 2,4 m: Diese Ausführung setzt Container selbst auf Gestelle ab und muss nicht auf den Kran warten [Q8].
- **Tempo:** geradeaus 6 bis 7 m/s, in Kurven 2,5 bis 3 m/s, seitwärts 1 bis 2 m/s [Q8]. Es fährt vorwärts, rückwärts und seitlich.
- **Beschleunigung:** voll beladen 0,4 m/s², leer 1,5 m/s² [Q8]. Beladen braucht es rund 17 s bis zum Höchsttempo (Ableitung: 7 ÷ 0,4).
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
- **Leistung:** bis 850 t pro Stunde in der 135-t-Klasse, Herstellerangabe und damit Idealwert [Q19].
- **Tempo:** auf Rädern bis 6 km/h, auf Raupen bis 2 km/h [Q18]. Er arbeitet also an einem Platz und fährt selten.
- **Aussehen:** Kabine fährt hoch, damit der Fahrer in den Laderaum schaut. Unterwagen auf Rädern mit Stützen, auf Raupen oder als Portal, unter dem Lkw durchfahren [Q17, Q18].

**Bagger im Laderaum**

- Wird vom Kran hineingehoben und schiebt den Rest zusammen. Entlader haben dafür Hilfswinden bis etwa 15 t [R03]. Schwerer darf das Gerät dann nicht sein (Ableitung).
- Eigene Maße wurden nicht gefunden.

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
- **Größenklassen:** 18 bis 33 t in einer Baureihe, dazu 45 t und Klassen bis 85 t [Q23].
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
- **Klein:** dreiachsig, 10,4 m lang, 3,1 m breit, 4,2 m hoch, rund 650 kW [Q26].
- **Groß:** vierachsig, 17 m lang, 80 oder 90 t, 1.800 kW, kleinster Bogen 75 m Radius [Q27].
- **Aussehen:** Führerhaus in der Mitte, damit der Lokführer in beide Richtungen sieht [Q30].
- **Antrieb:** Diesel, Hybrid mit Batterie, der im Batteriebetrieb ohne Dieselgeräusch fährt [Q28, Q29].

**Zweiwegefahrzeug**

- **Aufgabe:** fährt auf Straße und Schiene, rangiert Wagen und räumt Schnee oder kehrt [Q31, Q33].
- **Unimog:** zieht bis 1.000 t oder 52 Achsen, Rangieren bis 25 km/h, auf der Straße 90 km/h, per Funk bedienbar, eigene Bahnbeleuchtung und Horn [Q31]. 52 Achsen sind 13 vierachsige Wagen (Ableitung).
- **Reine Rangiergeräte:** bis 250 t und 500 t elektrisch, große Ausführungen mit 18 bis 40 t Gewicht für 1.800 bis 4.000 t [Q32].
- **Für kleine Häfen interessant:** billiger als eine Lok, sagt der Hersteller [Q31]. Eine Lok ist erst bei langen Zügen nötig (Ableitung aus den 13 Wagen).

**Noch ohne belegte Maße**

| Fahrzeug | Aufgabe | Stand |
|---|---|---|
| Kehrmaschine | Staub, Körner, verlorene Kleinteile | nur Kehrbesen am Unimog belegt [Q33] |
| Tankwagen | betankt Geräte, die nicht zur Tankstelle fahren, etwa Portalkrane | nicht recherchiert |
| Werkstattwagen | repariert vor Ort. Leichtere Schäden werden nicht in der Werkstatt behoben [Q34] | nicht recherchiert |
| Dienstfahrzeuge | Aufsicht, Schichtwechsel, Lotsen, Festmacher | nicht recherchiert |
| Feuerwehr | Brand, Gefahrgut, Bergung | nicht recherchiert |

## 5. Gebäude und Flächen

### Betriebshof

Zu Größe und Ausstattung ganzer Betriebshöfe wurde keine Planungsregel gefunden. Belegt sind zwei Beispiele:

- Ein Terminal mit 88 Portalhubwagen hat 5 Plätze für die geplante Wartung und 4 für Reparaturen [Q34]. Das ist **rund ein Werkstattplatz je 10 Fahrzeuge** (Ableitung, eine Quelle).
- Altenwerder hat zwei Werkstätten für 95 autonome Fahrzeuge und rund 100 Greifrahmen [Q35].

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

**Beispiel (Ableitung):** Vier Brücken mit Portalhubwagen brauchen 4 × 3,5 = 14 im Einsatz. Bei 85 % Verfügbarkeit sind das 17 Stück. Parkfläche rund 2.200 m², dazu 2 Werkstattplätze. Das Tor der Werkstatt muss höher als 12,75 m sein. Eine Halle für Portalhubwagen erkennt man also von Weitem.

### Laden

- Altenwerder: 18 Ladestationen geplant (6 vorhanden, 12 zusätzlich) [Q36], für 95 Fahrzeuge [Q9]. Das ist **eine je rund 5 Fahrzeuge** (Ableitung). Der Ausbau ist seit 2022 abgeschlossen [Q10], die Endzahl wurde nicht noch einmal bestätigt.
- Die Fahrzeuge fahren von selbst zum Laden und schließen sich automatisch an [Q10].
- **Kontrolle (Ableitung):** 18 Stationen × 24 h ÷ 1,5 h = 288 Ladungen am Tag, also höchstens 3 je Fahrzeug.

### Fahrwege

| Weg | Breite | Quelle |
|---|---|---|
| Gang für Reach Stacker, 40 Fuß | rund 14 m | [Q3] |
| Gang für Reach Stacker, 20 Fuß | 12 bis 12,5 m | [Q3] |
| Gang für 3-t-Stapler mit Palette | rund 4,3 m | [Q22] |
| Laufstreifen der Räder am Reifenportalkran | mindestens 1,5 m, empfohlen vom Hersteller | [Q12] |

**Muss ans Wasser:** nur die Geräte, die selbst Schiffe löschen. Betriebshof, Werkstatt und Ladeplätze können überall stehen. Jeder Meter Entfernung kostet aber Fahrzeit bei Schichtwechsel und Laden.

## 6. Güter und Unterarten

| Gut | Passendes Gerät | Ungeeignet |
|---|---|---|
| Voller Container | Reach Stacker, Portalhubwagen, Portalkrane | Leercontainerstapler (nur 8 bis 11 t [Q15]) |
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

## 8. Engpässe und Störungen

- **Zu wenige Fahrzeuge:** Der Kran steht, siehe Rechnung in Abschnitt 2.
- **Zu viele Fahrzeuge:** Sie stauen sich unter der Brücke und am Lagerblock und verlängern ihre eigene Umlaufzeit. Das ist eine Folgerung aus dem Ablauf. Eine Zahl, ab wann es kippt, wurde nicht gefunden.
- **Zu knapp geplant:** Geräte laufen dauernd am Anschlag, das schadet Wartung und Verfügbarkeit [Q1]. Die Folge verstärkt sich selbst.
- **Gemeinsam nutzen hilft, macht aber Arbeit:** Der Disponent muss häufig eingreifen [Q1].
- **Wartung aufschieben:** In einer Untersuchung mit 88 Portalhubwagen lag die Obergrenze bei 1.800 Betriebsstunden, manche Nutzer überzogen sie. Längere Abstände senken die Zuverlässigkeit, allerdings nur wenig: Andere Abstände allein brachten rund 0,5 % [Q34].
- **Laden zur falschen Zeit:** Lädt die halbe Flotte, während ein großes Schiff liegt, fehlen Fahrzeuge (Ableitung). Hersteller bieten dafür eine Ladeplanung an [Q5].

## 9. Personal

- **Je Reifenportalkran und Zugmaschine ein Fahrer** [Q1]. Für Portalhubwagen, Reach Stacker, Stapler und Radlader gilt dasselbe (allgemein bekannt, nicht einzeln belegt).
- **Je Brücke im Einsatz (Ableitung):** 3 bis 4 Fahrer mit Portalhubwagen, 8,5 bis 10 mit Reifenportalkran und Zugmaschinen (6 + 2,5 bis 4).
- **Technik:** Altenwerder beschäftigt vor Ort 150 Leute in Schichten für Wartung und Reparatur aller Geräte [Q35]. Bei 14 Brücken [R02] sind das rund 11 je Brücke (Ableitung). Automatik spart also Fahrer und braucht Techniker.
- **Wartung im Beispiel mit 88 Portalhubwagen:** acht Techniker in zwei Schichten, Montag bis Donnerstag [Q34].

## 10. Anschlüsse

| Was | Wofür |
|---|---|
| Diesel | Tankstelle für fahrende Geräte, Tankwagen für Portalkrane und Raupen |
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

## 12. Drei echte Anlagen

**Altenwerder, Hamburg: autonom und elektrisch**

- 95 autonome Fahrzeuge, seit Ende 2023 alle mit Batterie [Q9]. Die Umstellung lief ab 2018 schrittweise im Betrieb [Q36], also rund fünf Jahre.
- Die Batterien stützen nebenbei das Stromnetz: Die HHLA bietet sie als Regelreserve an [Q9].
- Zwei Werkstätten, 150 Leute Technik [Q35].

**APMT Maasvlakte II, Rotterdam: dicht und ohne Fahrer im Lager**

- 54 automatische Lagerkrane auf 86 ha, sechs weitere waren in Arbeit (Stand 2017), dazu zwei halbautomatische Bahnkrane mit 760 m langer Bahn [Q13].

**Terminal mit 88 Portalhubwagen (Name in der ausgewerteten Fassung nicht erkannt)**

- Alles hängt an einer Fahrzeugart. 9 Werkstattplätze, 94,3 % Zuverlässigkeit, 69 % Auslastung der Flotte [Q34].
- Alte und neue Fahrzeuge laufen gemischt und bekommen verschiedene Wartungsabstände: im Schnitt 1.804 Stunden bei alten, 1.064 bei neuen [Q34].

## 13. Aussehen und Geräusche

**Farben:** Dazu wurde nichts Belastbares gefunden. Sicher belegt ist nur ein gelber Zweiwege-Unimog auf einem Herstellerfoto [Q31].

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

**Geräusche:** Belegt sind nur drei Dinge:

- Leercontainerstapler: außen 103 bis 107 dB, in der Kabine 63 bis 67 dB (eine Quelle, Datenbank) [Q16].
- Zweiwegefahrzeug hat ein eigenes Bahnhorn [Q31].
- Hybridloks fahren im Batteriebetrieb ohne Dieselgeräusch [Q28].

Rückfahrwarner, Summer am Portalhubwagen und Signale autonomer Fahrzeuge wurden nicht gefunden.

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
12. **Durchfahrtshöhe.** 12,75 m hohe Portalhubwagen passen unter keine normale Brücke, Leitung oder Bandbrücke.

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
| Reach Stacker | 25 km/h | 20 km/h | 1 Container, stapelt 4 hoch |
| Reifenportalkran | 8 km/h | 4 km/h | 18 Bewegungen pro Stunde |
| Schienenportalkran | 8 km/h | 8 km/h | 20 Bewegungen pro Stunde |
| Automatischer Lagerkran | 12 km/h | 12 km/h | 20 Bewegungen pro Stunde |
| Leercontainerstapler | 25 km/h | 20 km/h | stapelt 7 hoch |
| Autonomes Fahrzeug | 22 km/h | 20 km/h | 1 Container |
| Radlader | 30 km/h | 20 km/h | 9 t je Schaufel |
| Umschlagbagger | 5 km/h | arbeitet im Stand | 400 t pro Stunde |
| Muldenkipper | 40 km/h | 30 km/h | 30 t |
| Gabelstapler | 18 km/h | 16 km/h | 3 t |
| Schwerlaststapler | 25 km/h | 22 km/h | 30 t |
| Schwerlastmodule | 10 km/h | 4 km/h | 26 t je Achslinie |
| Zweiwegefahrzeug | 50 km/h | 15 km/h | bis 13 Wagen |

Die Werte liegen absichtlich unter den Höchstwerten aus Abschnitt 4. Bagger und Schienenkrane sind geschätzt: 400 t pro Stunde ist etwa die Hälfte der Herstellerangabe, die 20 Bewegungen liegen zwischen den Planwerten für Reifenportalkrane (16 bis 25).

### Passt der Fuhrpark-Vorschlag aus dem Konzept?

| Punkt in [KONZEPT.md](../KONZEPT.md), Abschnitt 4 | Ergebnis |
|---|---|
| Lagersystem an der Zone wählen, Fahrzeuge folgen daraus | passt, siehe 3.1 |
| Fahrzeuge gehören zum Terminal und dürfen aushelfen | passt, Aushelfen bringt in echt 10 bis 20 % |
| Betriebshof als Zuhause | passt, ein Werkstattplatz je 10 Fahrzeuge als Startwert |
| „Brücken warten 18 % der Zeit auf Fahrzeuge“ | passt und lässt sich mit der Formel aus Abschnitt 2 berechnen |
| Portalhubwagen „3 bis 4“ je Brücke | leicht hoch, der Schnitt ist 3 bis 3,5 |
| Portalkran „etwa 3, dazu 6 Zugmaschinen“ | passt. Die 6 gelten bei 12 Minuten Umlauf und schnellem Kran |

### 💬 Vorschlag: Wartung

- 15 % Reserve als Faustregel im Vorschlagstext: „Du hast 6, brauchst aber 7, weil immer eins in der Werkstatt ist.“
- Fehlen Werkstattplätze, sinkt die Verfügbarkeit langsam. Kein Klicken je Fahrzeug.
- Autonome Flotten brauchen weniger Fahrer, aber mehr Techniker und Ladeplätze.

### 💬 Vorschlag: Zweig „Fuhrpark“ im Skilltree

1. **Diesel:** Start, Tankstelle
2. **Hybrid:** weniger Verbrauch, kein Umbau
3. **Batterie:** leise, weniger Ausfall, braucht Ladeplätze (einer je 5 Fahrzeuge)
4. **Schnellladen:** weniger Ladeplätze, starker Stromanschluss
5. **Fernsteuerung:** ein Bediener für mehrere Krane
6. **Autonom:** eigene, abgesperrte Fläche, deshalb zuerst auf einem neuen Terminal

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
| 9 | Dienst- und Werkstattwagen | ein Modell, viele Beschriftungen (Maße fehlen noch) |
| 10 | Portalhubwagen | erster großer Schritt zum Containerterminal |
| 11 | Leercontainerstapler | teilt viel mit dem Schwerlaststapler |
| 12 | Reifenportalkran | dichteres Lager |
| 13 | Rangierlok, dreiachsig | sobald ganze Züge kommen |
| 14 | Autonomes Fahrzeug | einfache Form, wirkt sofort modern |
| 15 | Automatischer Lagerkran | Grundform auch für den Schienenportalkran |

**Gleich danach:** Schwerlastmodule (ein Modul, beliebig kombiniert), Feuerwehr, Tankwagen, Kehrmaschine, große Rangierlok.

### Weglassen oder vereinfachen

- Einzelne Reifen, Achslasten, Beschleunigung
- Ersatz-Greifrahmen
- Fahrer als Person mit Namen und Schichtplan (R14)
- Bagger im Laderaum: als sichtbare Szene schön, ohne Einfluss auf das Tempo (Leon: konstanter Durchschnitt)

## 16. Nicht gefunden, unsicher, Gegenprobe

### Für einen zweiten Durchgang

Das Webkontingent von 20 Abrufen war aufgebraucht. Es fehlt, nach Wichtigkeit:

1. **Feuerwehr, Tankwagen, Werkstattwagen, Dienstfahrzeuge:** Maße, Aussehen, Zahl je Hafen
2. **Warntöne:** Rückfahrwarner, Signale von Portalhubwagen und autonomen Fahrzeugen, Lautstärke
3. **Typische Farben** je Fahrzeugart und Warnmarkierungen
4. **Kehrmaschine:** Maße, Kehrbreite, Tempo, Einsatz bei Schüttgut
5. **Leercontainerstapler:** Länge, Breite, Höhe, Tempo, Wendekreis
6. **Bagger und Planierraupe im Laderaum:** übliche Größe
7. **Containeranhänger** (auch Züge mit mehreren Anhängern) und **Tempolimits im Terminal**
8. **Betriebshof:** Flächenregeln, Tankstelle, Waschplatz
9. **Fahrzeuge je Kran** bei Reach Stacker und Schienenportalkran, bei Greifer und Umschlagbagger (Lkw je Bagger)
10. Tempo der Rangierloks, Leergewichte der Portalkrane auf Schienen

Punkte 1 bis 4 betreffen Aussehen und Klang. Punkt 2 deckt sich mit R18, Preise und Personal mit R14, Bahnbetrieb mit R13.

### Unsicher

- **Reach Stacker, Tempo:** Eine Datenbank führt „mit / ohne Last“ einmal als 25/20 und einmal als 20/26 km/h [Q3]. Die erste Angabe ist vermutlich vertauscht. Hier steht deshalb leer 25 bis 26, beladen 20.
- **Schwerlaststapler:** Dieselbe Datenbank nennt 2,4 m Wenderadius, die Broschüre des Herstellers 6,6 m [Q23]. Verwendet wird die Broschüre.
- **Reifenportalkran:** Die Weltbank nennt in einem Bericht 10, 16, 18 und 25 Bewegungen pro Stunde, je nach Beispiel und Hafentyp [Q1].
- **Zugmaschine:** Länge, Gewicht, Tempo und Wendekreis stammen von Händlern und aus einem älteren Datenblatt [Q7].
- **Muldenkipper:** Maße und Leergewicht aus einem Gebrauchtinserat der 24-t-Klasse, Tragkraft und Tempo vom Hersteller [Q21].
- **Portalhubwagen-Studie:** Der Text nennt 88, die Simulation 84 Fahrzeuge. Die Dauer einer Wartung steht mit rund 41 ohne Einheit da, vermutlich Stunden [Q34]. Sie wurde nicht verwendet.
- **Umschlagbagger:** Je nach Ausgabe der Broschüre 27 oder 29 m Reichweite und 140 bis 170 t [Q17, Q18].
- **Sechs Zugmaschinen je Brücke** ist ein Rechenbeispiel und laut Quelle ausdrücklich kein Branchenwert [Q1].

### Gegenprobe der zehn wichtigsten Zahlen

Nur Zeile 1 bis 3 wurden in der Quelle noch einmal geöffnet. Bei den übrigen wurden mehrere Quellen aus der Suche verglichen, meist Textauszüge. **Regel 9 ist damit nicht vollständig erfüllt.**

| Nr. | Zahl | Vergleich | Ergebnis |
|---|---|---|---|
| 1 | 3 bis 3,5 Portalhubwagen je Brücke | Quelle erneut geöffnet, gegen R02 | stimmt überein, damit auch R02 Nr. 9 erledigt |
| 2 | 6 Zugmaschinen je Brücke bei 12 min | Quelle erneut geöffnet, nachgerechnet | stimmt überein |
| 3 | 10 bis 15 % in Wartung, 80 bis 90 % verfügbar | zwei Stellen derselben Quelle, gegen R02 | stimmt überein |
| 4 | Reach Stacker 45 / 31 / 16 t, 4,49 m breit | Datenblatt, Produktseite, Datenbank | stimmt überein. Anderer Hersteller 4,2 m |
| 5 | Portalhubwagen 30 und 24 km/h | zwei Dokumente eines Herstellers, dazu ein zweiter mit 25 bis 30 | stimmt überein |
| 6 | Reifenportalkran 130 bis 135 m/min leer | zwei Hersteller | stimmt überein |
| 7 | Autonomes Fahrzeug 14,8 × 3,0 m, 6 m/s | zwei Hersteller | zweiter nennt 15 × 3 m und 7 m/s |
| 8 | 95 autonome Fahrzeuge in Altenwerder | HHLA und Fachpresse | stimmt überein. Klärt den Widerspruch 80 gegen 95 in R02 |
| 9 | 90 Minuten Ladezeit | HHLA, Hafen Hamburg, Fachpresse | stimmt überein |
| 10 | Zweiwege-Unimog bis 1.000 t | Hersteller, Umrüster, Fachpresse | stimmt überein |

## 17. Quellen

Alle abgerufen am 2026-12-27. **Auszug** bedeutet: nur der Textausschnitt aus der Suche wurde gelesen, nicht das ganze Dokument.

| Nr. | Quelle | Herausgeber, Jahr | Gelesen |
|---|---|---|---|
| Q1 | [Container Terminal Performance](https://documents1.worldbank.org/curated/en/099103026152033883/pdf/P509479-2ec7a9c5-9ed5-4252-ab11-a2f60747db87.pdf) | Weltbank, 2026 | gezielt ausgewertet, letzte Seiten fehlen |
| Q2 | [LRS 545 Toplift](https://assets-cdn.liebherr.com/assets/api/70d53289-6451-49ef-a71a-edc5483d6612/Original), [LRS 545 Intermodal](https://assets-cdn.liebherr.com/assets/api/0f77e3e2-9aee-480f-94e6-be80c28ff3b3/Original), [Produktseite](https://www.liebherr.com/en-in/p/lrs545-4397685) | Liebherr | Auszug |
| Q3 | [RS45 Tech Guide 2026](https://www.hyster.com/4a4384/globalassets/coms/hyster/apac/product%20brochures/container-handler/rs45-b921-tg-v1r1-apic-0826-rev.pdf), [RS45 Tech Guide](https://hyster.com/globalassets/coms/hyster/latin-america/documents/trucks/container-handlers/5028hgc5sp001-e-en-bz-rs45-lam-tech-guide.pdf). Tempo: Lectura zu [ERG450](https://www.lectura-specs.com/en/model/forklifts/reach-stacker-kalmar/erg450-65s5-11761720) und [DRF 450](https://www.lectura-specs.com/en/model/forklifts/reach-stacker-kalmar/drf-450-70-s5xs-1024439) | Hyster 2026, Datenbank Lectura | Auszug |
| Q4 | [Straddle Carriers 2023](https://www.konecranes.com/sites/default/files/2023-05/7358_Konecranes_Straddle_Carriers_tech_document_2023_v10.pdf), [Ausgabe 2024](https://konecranes.com/system/files/2024-06/7583_konecranes_noell_straddle_carrier_technical_document_new_brand_v6.pdf), [Sprinter Carrier](https://www.konecranes.com/system/files/2023-10/7437_konecranes_ports_sprinter_carriers_tech_document_2023_v2.pdf), [A-STRAD](https://www.konecranes.com/equipment/container-handling-equipment/konecranes-noell-strad) | Konecranes, 2023 und 2024 | Auszug |
| Q5 | [Straddle Carrier, Datenblatt](https://www.kalmarglobal.com/49d2cb/globalassets/media/317759/317759_Straddle-Carrier-for-end-to-end-operations-datasheet_web.pdf.pdf), [Shuttle-Ausführung](https://kalmarglobal.com/49d281/globalassets/media/317761/317761_Straddle-Carrier-for-shuttle-operations_web.pdf.pdf), [Broschüre](https://kalmarglobal.com/globalassets/equipment/straddle-carriers/Kalmar-Straddle-Carrier-Brochure), [Elektrisch](https://www.kalmarglobal.com/equipment/straddle-carriers/fastcharge-straddle) | Kalmar | Auszug |
| Q6 | [TT7 EV](https://www.kalmarglobal.com/equipment/terminal-tractors/tt7-ev-terminal-tractor/) | Kalmar | Auszug |
| Q7 | [Terberg EV](https://www.terbergspecialvehicles.com/en/development/electric/), [Yard Tractors](https://www.terbergspecialvehicles.com/en/products/tractors/yard-tractors/), [YT202-EV Datenblatt 2014](https://issuu.com/nc-nielsen.dk/docs/terberg_yt202-ev_4x2_e_2014-1_uk). Händler: [YT182](https://www.exapro.com/terberg-yt182-p260323174/), [YT203](https://www.eliftruck.com/details/962889-2847/year-2024-fuel-electric-make-terberg-model-yt203/type-spotting-tractor-capacity-80000-condition-new), [YT202-EV gebraucht](https://www.truckscout24.com/tsp/ts-229-61-576) | Terberg, Händler. Händlerangaben sind schwache Quellen | Auszug |
| Q8 | [AGV](https://d7.konecranes.com/node/276411), [Lift AGV](https://d7.konecranes.com/node/276416), [Übersicht](https://konecranes.com/node/4351), [Neue Generation](https://www.konecranes.com/discover/the-next-generation-agv-energy-efficiency-high-availability-and-low-operating-cost), [Kalmar FastCharge AGV](https://www.kalmarglobal.com/48ea97/globalassets/media/204161/204161_AGV-data-sheet-Web-singles.pdf) | Konecranes, Kalmar | Auszug |
| Q9 | [Battery AGV](https://hhla.de/en/innovation/research-and-funding/battery-agv), [Port Technology](https://www.porttechnology.org/?p=137988) | HHLA, Port Technology 2023 | Auszug |
| Q10 | [Electrification of AGV fleet](https://hhla.de/en/media/news/detail-view/electrification-agv-cta), [Charging infrastructure completed](https://hhla.de/en/media/news/detail-view/cta-agv-charging-infrastructure-completed), [Port Technology](https://porttechnology.org/news/hhla-completes-automated-guided-vehicle-charging-points) | HHLA 2022, Port Technology | Auszug |
| Q11 | [RTG Datenblatt 2026](https://www-assets.liebherr.com/media/bu-media/lhbu-mcc/downloads-und-brosch%C3%BCren-neu/brosch%C3%BCren/container-cranes-(lcc)/liebherr-port-equipment-rtg-datasheet-2026.pdf), [RTG Technical Description](https://www-assets.liebherr.com/media/bu-media/lhbu-mcc/downloads-and-brochures/brochures/lcc/liebherr-rtg-cranes-technical-description.pdf), [RTG Broschüre](https://www-assets.liebherr.com/media/bu-media/lhbu-mcc/downloads-and-brochures/brochures/lcc/liebherr-rtg-cranes-brochure.pdf), [RMG](https://www-assets.liebherr.com/media/bu-media/lhbu-mcc/downloads-and-brochures/brochures/lcc/liebherr-rmg-technical-description.pdf) | Liebherr | Auszug |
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
| Q23 | [DCG180-330](https://cdn.forkliftcenter.com/media/productattachments/files/Brochure_Kalmar_DCG330.pdf), [Übersicht der Klassen](https://www.kalmarglobal.com/equipment/forklift-trucks/), [elektrisch](https://www.kalmarglobal.com/49bb80/globalassets/media/268855/268855_The-Kalmar-Electric-Heavy-Forklift-Brochure.pdf). Tempo, Gewicht, Dorn: Lectura zu [DCG330](https://www.lectura-specs.com/en/model/forklifts/diesel-forklifts-kalmar/dcg330-12lb-11761716) und [DCG450](https://www.lectura-specs.com/en/model/forklifts/diesel-forklifts-kalmar/dcg450-12s-11738407) | Kalmar, Datenbank Lectura | Auszug |
| Q24 | [Scheuerle SPMT](https://www.tii-group.com/tii-scheuerle/our-solutions/spmt/scheuerle-spmt), [Mammoet Datenblatt](https://www.mammoet.com/siteassets/06-equipment/transport/self-propelled-modular-transporter/datasheet-SPMT-Scheuerle), [Sarens](https://www.sarens.com/media/1518047/spb_-_spmt_-_draft_05.2017.pdf) | TII Scheuerle, Mammoet, Sarens 2017 | Auszug |
| Q25 | [Datenblatt mit Achslast und Tempo](https://prismlogistics.ae/wp-content/themes/prism/pdf/prismlogistics_SPMT.pdf) (Kopie), [Fagioli](https://fagiolipolska.fagioli.com/en/pdf/01%20FAGIOLI%20TECHNICAL%20DATA%20SPMTs%2036%2040%2048%2060%20ton.pdf) | Scheuerle, Fagioli | Auszug |
| Q26 | [G 6](https://www.eisenbahn-kurier.de/images/stories/hersteller-pfds/g_6_de.pdf) | Vossloh, 2008 | Auszug |
| Q27 | [DE 18](https://www.vl-rs.com/cms/upload/common_downloads/factsheets/VR-Factsheet-DE18-DE.pdf) | Vossloh Rolling Stock, 2023 | Auszug |
| Q28 | [H3 Hybridlok](https://www.deutschebahn.com/de/nachhaltigkeit/massnahmen/db-eco-hybrid) | Deutsche Bahn | Auszug |
| Q29 | [DE 18 Smart Hybrid](https://www.vl-rs.com/cms/upload/factsheets/VR-Factsheet-DE18_SH-DE-screen.pdf) | Vossloh Rolling Stock | Auszug |
| Q30 | [Alternative Antriebe für Rangierloks](https://core.ac.uk/download/511431267.pdf), [Vorstudie Duisport](https://www.dlr.de/de/fk/forschung-transfer/projekte/fahrzeugsysteme-und-technologiebewertung/vorstudie-wasserstoffrangierlokomotive-duisport) | Studie (Herausgeber im Auszug nicht erkennbar), DLR | Auszug |
| Q31 | [Unimog Road-Rail](https://special.mercedes-benz-trucks.com/en/unimog-road-rail.html), [U 423 Rangierfahrzeug](https://special.mercedes-benz-trucks.com/fileadmin/user_upload/Documents/Unimog_2-Wege/DAIML_16_1684_ENG-02_exhibit_U423_shunting_vehicle.pdf), [Kosten gegen Lok](https://www.mercedes-benz-trucks.com/en_IE/models/unimog-implement-carrier/applications/road-rail.html), [Foto](https://www.mercedes-benz-trucks.com/sn/en/experience/stories/road-rail/one-unimog-replaces-two-shunting-locomotives.html). Gleisradius: [VerkehrsRundschau 2014](https://www.verkehrsrundschau.de/nachrichten/nfz-fuhrpark/mercedes-praesentiert-unimog-fuer-strasse-und-schiene-2999468) | Mercedes-Benz, Fachpresse | Auszug |
| Q32 | [Rotrac RR](https://www.zwiehoff.com/wp-content/uploads/2025/05/Zwiehoff_Rotrac_RR_Prospekt_2025_DE_250519_A4.pdf), [Rotrac RRe](https://www.zwiehoff.com/wp-content/uploads/2025/05/Zwiehoff_RotracRRe_Power_2025_DE_250508_A4.pdf) | Zwiehoff, 2025 | Auszug |
| Q33 | [Zweiwege-Unimog](https://regiotrans.kuhn-fachmedien.de/wp-content/themes/kuhn-magazin/pdf/mpdf/kuhn/print-post.php?postid=277) | Regiotrans, 2018. Fachpresse | Auszug |
| Q34 | [Preventative maintenance of straddle carriers](https://strathprints.strath.ac.uk/88217/1/Li-etal-JTSCM-2015-Preventative-maintenance-of-straddle-carriers.pdf) | Li u. a., Journal of Transport and Supply Chain Management, 2015 | gezielt ausgewertet |
| Q35 | [Technical professions](https://hhla.de/en/magazine/technical-professions) | HHLA, um 2023 | Auszug |
| Q36 | [Port of Hamburg Magazine 2/2018](https://www.hafen-hamburg.de/assets/files/magazin/poh22018_en/files/basic-html/page26.html), [Serienfahrzeug 2018](https://www.hafen-hamburg.de/en/news/green-electricity-agvs-in-serial-production---35938) | Hafen Hamburg Marketing, 2018 | Auszug |
| Q37 | [Container terminal equipment maintenance](https://heavyvehicleinspection.com/blog/post/container-terminal-equipment-maintenance-downtime-reduction) | HVI, Softwareanbieter. Werbetext | Auszug |
| Q38 | [Vossloh G6](https://en.wikipedia.org/wiki/Vossloh_G6) | Wikipedia. Schwache Quelle | Auszug |

Dazu: [R02 Container](R02-container.md), [R03 Trockenes Schüttgut](R03-trockenes-schuettgut.md).
