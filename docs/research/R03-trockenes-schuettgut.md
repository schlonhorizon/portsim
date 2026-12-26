# R03: Trockenes Schüttgut

Stand 2026-12-27 · Auftrag [R03](AUFTRAEGE.md) · Bearbeitet von Claude

**Lesehilfe:** `[Q1]` verweist auf die Quellenliste am Ende. *Ableitung* heißt: von mir gerechnet, der Rechenweg steht dabei. `💬 Vorschlag:` ist eine Idee fürs Spiel und keine Entscheidung. „Eine Quelle“ steht bei Schlüsselzahlen, die nur einmal belegt sind. Was ich nur im Suchauszug und nicht auf der Seite selbst gelesen habe, ist in der Quellenliste mit „Auszug“ gekennzeichnet.

## 1. Kurzfassung

- **Schüttgut ist eine Kette, kein Gerät.** Entlader, Band, Lager, Rückverladung und Zug hängen hintereinander. Die schwächste Stelle bestimmt das Tempo. Das passt genau zu „Der Entlader steht am Kai, das Band läuft frei gezogen bis zur Halle“.
- **Die Zahl im Prospekt ist nicht die Zahl im Betrieb.** Ein Greiferkran schafft über ein ganzes Schiff nur etwa die Hälfte seiner Nennleistung, ein Schnecken- oder Becherwerksentlader etwa 65 bis 70 % [Q1, Q12, Q13]. Grund ist vor allem der Rest am Boden des Laderaums.
- **Zeit am Kai:** Ein großes Erzschiff mit 126.000 t liegt am Hansaport in Hamburg knapp zwei Tage [Q5]. Getreideschiffe brauchen bei 20.000 t am Tag [Q8] rund drei Tage für 60.000 t (*Ableitung*).
- **Platz frisst vor allem Kohle.** Dieselbe Halde trägt bei Erz drei- bis viermal so viele Tonnen wie bei Kohle, weil Erz viel schwerer ist.
- **Bänder sind frei verlegbar, aber nicht beliebig.** Glattes Band steigt höchstens etwa 18 bis 20°. Enge Kurven gehen nicht: Ein normales Band braucht Radien im Kilometerbereich, ein geschlossenes Rohrband einige hundert Meter. Jede scharfe Ecke ist ein Übergabeturm.
- **Leons Aussagen:** Kohle und danach direkt Soja geht nicht, das stimmt. Nach gründlicher Reinigung und Kontrolle geht es aber. Soja bei Regen nicht umschlagen stimmt. Den Entlader mit Saugrohr gibt es, das Saugrohr ist aber kein Förderbandarm (Abschnitt 3).
- **Wichtigster Punkt fürs Fundament:** Schüttgut braucht *Partien mit Eigenschaften* (Sorte, Reinheit, Alter, Temperatur) und *Laderäume mit Gedächtnis* (letzte Ladungen, letzte Reinigung). Eine reine Tonnenzahl reicht nicht (Abschnitt 14).

## 2. Ablauf Schritt für Schritt

### Import: großes Schiff, Lager, Zug oder Binnenschiff

| Schritt | Was passiert | Dauer |
|---|---|---|
| 1. Anlegen, Freigabe | Festmachen, Papiere, Luken auf | nicht belegt, siehe R12 und R14 |
| 2. Ladung prüfen | Bei Soja schauen Gutachter beim Öffnen auf Nässe und Schäden [Q33] | nicht belegt |
| 3. Löschen, voller Laderaum | Greifer oder Entlader arbeitet mit vollem Tempo („free digging“) | Nennleistung |
| 4. Löschen, Rest | Kran wird langsamer, je näher er dem Boden kommt [Q1]. Bagger oder Radlader werden in den Laderaum gehoben und schieben das Gut zusammen. Entlader haben dafür eigene Hilfswinden bis etwa 15 t [Q16] | drückt den Schnitt auf 50 bis 70 % |
| 5. Band zum Lager | läuft gleichzeitig mit 3 und 4 | wenige Minuten Laufzeit je Kilometer (*Ableitung:* 1 km bei 3 m/s sind 5,6 min) |
| 6. Einlagern | Absetzer schüttet die Halde, oder Verteilband füllt Halle und Silo | gleichzeitig |
| 7. Lagern | im Mittel rund 0,2 Jahre, also etwa 73 Tage, an einem untersuchten Erz- und Kohleterminal, 8.500 Halden in 19 Jahren [Q1], eine Quelle | Tage bis Monate |
| 8. Zurückladen | Schaufelradgerät, Radlader oder Silo-Auslauf | |
| 9. Verladen | Zug mit 4.000 t: 2 h Beladen, je 30 min Vor- und Nachlauf [Q1] | rund 3 h |

**Liegezeit für typische Fälle** (*Ableitung* aus den Leistungen in Abschnitt 3, ohne Anlegen, Regen und Pausen):

| Fall | Rechnung | Dauer | bei Faktor 30 |
|---|---|---|---|
| Küstenschiff, 3.000 t Kies, ein Mobilkran mit 850 t/h Nennleistung | 3.000 ÷ (850 × 0,5) | 7 h | 14 min |
| Panamax, 75.000 t Kohle, zwei Greiferbrücken mit je 2.000 t/h | 75.000 ÷ (4.000 × 0,5) | 38 h | 75 min |
| dasselbe mit zwei Schneckenentladern | 75.000 ÷ (4.000 × 0,7) | 27 h | 54 min |
| dasselbe als Selbstentlader | 75.000 ÷ 5.000, höchstens | ab 15 h, bei Kohle rund 19 bis 23 h | 38 bis 47 min |
| Erzschiff, 126.000 t, Hansaport (belegt) | Quelle: knapp zwei Tage [Q5] | 42 bis 48 h | 84 bis 96 min |
| Getreideschiff, 60.000 t, bei 20.000 t am Tag | 60.000 ÷ 20.000 | 3 Tage | 2,4 h |

Zum Selbstentlader: Er schafft höchstens 5.000 t/h *oder* 4.000 m³/h, je nachdem, was zuerst greift [Q17]. Kohle ist leicht, daher die Volumengrenze: 4.000 × 0,8 = 3.200 t/h, also 23 h. Bei 1 t/m³ wären es 19 h.

### Export: Zug, Lager, Schiff

Umgekehrte Reihenfolge, mit drei Unterschieden:

1. **Laden geht schneller als Löschen.** Die Schwerkraft hilft, und es gibt keinen mühsamen Rest. Übliche Schiffsbelader schaffen 1.000 bis 7.000 t/h, Sonderfälle bis 16.000 t/h [Q1].
2. **Vor dem Laden wird der Laderaum geprüft.** Fällt das Schiff durch, belegt es den Kai, ohne dass etwas läuft (Abschnitt 6).
3. **Der Zug wird zum Engpass.** Der Kalikai in Hamburg entlädt Züge mit bis zu 1.600 t/h oder 26.000 t am Tag, seine Belader schaffen 2.000 bis 3.000 t/h [Q7]. Das Lager gleicht den Unterschied aus.

### Direktumschlag ohne Lager

Schwimmkrane nehmen Gut aus dem Seeschiff und legen es direkt ins Binnenschiff [Q1]. Die Ladung berührt den Hafen nie. Selbstentlader schütten direkt auf den Kai, auf eine Halde oder in einen Trichter.

## 3. Verfahren im Vergleich

### Löschen

„Nenn“ ist die Höchstleistung bei vollem Laderaum laut Hersteller. „Über das Schiff“ ist der Anteil davon, der im Schnitt übrig bleibt.

| Verfahren | Nennleistung je Gerät | Über das Schiff | Passt zu | Stärken | Schwächen |
|---|---|---|---|---|---|
| **Greifer am Mobilkran** | 850 bis 2.200 t/h je nach Größe [Q20], Liebherr LHM 550: 1.500, mit Zusatzantrieb 2.000 [Q21] | rund 50 % | fast alles | fährt frei am Kai, kann auch Stückgut und Container | Staub, Streuverlust, langsamer Rest |
| **Greiferbrücke auf Schienen** | rund 2.000 t/h und mehr [Q12]. Rechenwert für eine 100.000-t-Ladung in 60 h: 3.300 t/h [Q1] | rund 50 %, Hersteller der Konkurrenz sagt 50 bis 60 % [Q13] | Erz, Kohle, Bauxit | robust, verträgt Brocken | braucht verstärkte Kaikante und Schienen |
| **Schneckenentlader** | Getreide bis 1.800 t/h [Q12], Kohle 2.000 bis 2.200 t/h [Q13], Zement 1.500 bis über 2.000 t/h [Q15] | 70 % und mehr laut Hersteller. Ein Test mit zwei Geräten zu je 2.200 t/h ergab über 77 % [Q13] | Getreide, Zement, Kohle, Dünger | geschlossen, kaum Staub, leichter als Greiferbrücken | ungünstig bei groben Stücken [Q28, Werbetext] |
| **Becherwerk** | nicht belegt | rund 65 % für stetige Entlader allgemein [Q1] | Erz, Kohle | gleichmäßiger Strom fürs Band | schwer, an ein Gut gebunden |
| **Bandentlader (Doppelgurt)** | nicht belegt | nicht belegt | Getreide, leichtes Gut | schonend. Zwei Gurte klemmen das Gut ein und tragen es senkrecht hoch. Als Patent zum Schiffsentladen belegt [Q27] | selten |
| **Pneumatischer Sauger** | bis 1.000 t/h je Saugleitung mit Weizen, bis 2.000 t/h auf Schienenturm [Q16] | 50 bis 60 % für „andere Systeme“, Angabe eines Konkurrenten [Q15] | Getreide, Ölsaaten, Zement | leise, staubarm, kommt gut in Ecken [Q16] | Saugdüse arbeitet vor allem senkrecht unter der Luke [Q14]. Konkurrent nennt mehr Bruch beim Korn [Q12] |
| **Mobiler Schneckenentlader** | 400 oder 600 t/h Getreide, 500 t/h Zement, für Schiffe bis 40.000 t [Q14] | | kleine Häfen, zeitweise | kein festes Bauwerk | kleine Leistung |
| **Selbstentlader mit Schwerkraft** | bis 5.000 t/h oder 4.000 m³/h, Ausleger 80 m [Q17] | | Kohle, Erz, Kalkstein, Kies | braucht keinen Kran an Land und kaum Hafenarbeiter [Q19] | teures Schiff, weniger Laderaum |
| **Selbstentlader mit Trichtern an Deck** | bis 1.200 t/h, Ausleger 66 m [Q18] | | Zuschlagstoffe, Erz | flexibel | langsam |
| **Zementschiff mit Druckluft** | 150 bis 350 t/h bei kleineren Schiffen [Q54], 2 × 300 t/h bei 8.000 t Tragfähigkeit [Q53], bis 1.200 t/h bei großen [Q51, Q52] | Werte teils Durchschnitt | Zement, Flugasche | völlig geschlossen, Schlauch oder Rohr direkt ins Silo | nur für feines Pulver |

**Zwei belegte Tagesleistungen zum Einordnen:** Hansaport löscht bis zu 110.000 t Erz oder 70.000 t Kohle am Tag [Q3]. Die HHLA nennt für denselben Terminal bis zu 100.000 t am Tag [Q5]. Beides sind Höchstwerte.

*Ableitung Hansaport:* 110.000 t ÷ 24 h ÷ 4 Brücken = 1.150 t/h je Brücke. Bei 25 t je Hub [Q5] sind das 46 Hübe pro Stunde, einer alle 78 Sekunden. Beim echten Beispielschiff waren es im Schnitt 2.600 bis 3.000 t/h über alle Brücken, also rund 60 % des Höchstwerts. Das passt gut zur Faustregel.

### Zu prüfen: „Förderbandarme mit Saugrohr“

**Halb richtig.** Es gibt zwei verschiedene Maschinen, die ähnlich aussehen, weil beide einen langen Ausleger mit senkrechtem Rohr in den Laderaum halten:

- Der **Sauger** arbeitet mit Luft. Im Rohr ist kein Band.
- Der **Schnecken- oder Bandentlader** arbeitet mechanisch. In seinem Rohr dreht eine Schnecke, oder zwei Gurte klemmen das Gut ein.

Das Förderband kommt bei beiden erst danach, meist am Kai. Für Kohle und Erz nimmt man keinen Sauger.

### Laden

| Verfahren | Leistung | Einsatz |
|---|---|---|
| Schiffsbelader mit Band und Schüttrohr, auf Schienen | 1.000 bis 7.000 t/h üblich, bis 16.000 t/h [Q1] | Erz, Kohle, Getreide, Kali |
| Drei Belader am Kalikai | 2.000 bis 3.000 t/h [Q7]. Die Quelle sagt nicht, ob je Gerät oder zusammen | Kali, Dünger |
| Schwerkraft aus dem Silo über Luftrinnen | 600 t/h bei einem Zementschiff [Q56] | Zement |
| Greiferkran | wie beim Löschen | kleine Mengen, Kies, Sand |

Das Schüttrohr reicht möglichst tief, damit das Gut nicht weit fällt. Kurze Fallwege sind in Deutschland auch eine Umweltauflage [Q44].

### Lagern

| Form | Für | Platz | Vorteil | Nachteil |
|---|---|---|---|---|
| Offene Halde in Bahnen | Erz, Kohle, Kies, Sand, Splitt | siehe Abschnitt 5 | billig, riesige Mengen | Wetter, Staub, Selbsterwärmung |
| Halle (Flachlager) | Dünger, Kali, Futtermittel, Klinker | Kalikai: 12 Hallen und 6 Silozellen für 405.000 t auf 95.000 m² Gesamtgelände, das sind 4,3 t/m² [Q7, *Ableitung*] | trocken, viele Sorten nebeneinander | Radlader oder Kratzer nötig |
| Rundlager mit Kuppel | Kohle, Zement, Klinker, Zucker | rechnen lässt es sich mit Schüttwinkel und Dichte [Q36] | geschlossen, automatisch | eine oder wenige Sorten |
| Silo | Getreide, Ölsaaten, Zement | wenig Grundfläche, viel Höhe | dicht, schnell, automatisch | Staubexplosion, Brücken im Auslauf, je Zelle eine Sorte |

## 4. Geräte und Fahrzeuge

| Gerät | Aufgabe | Maße | Leistung | Antrieb, Personal |
|---|---|---|---|---|
| Greiferbrücke (Hansaport) | Löschen | 47,9 m hoch [Q5], „38 t“ je Brücke [Q4], davon 25 t Erz je Hub [Q5] | *Ableitung:* bis 1.150 t/h im Tagesschnitt | elektrisch (nicht belegt), dort automatisch |
| Mobilkran LHM 550 | Löschen, Laden | Ausladung bis 54 m, rund 454 t schwer in der Containerausführung [Q21] | Greiferbetrieb bis 1.500, mit Zusatzantrieb 2.000 t/h | Diesel, elektrisch oder hybrid [Q21], ein Kranführer |
| Schneckenentlader | Löschen | nicht belegt | 400 bis über 2.000 t/h | elektrisch |
| Sauger | Löschen | Hilfswinde bis 15 t [Q16] | bis 1.000 t/h je Leitung | |
| Schiffsbelader | Laden | nicht belegt | 1.000 bis 7.000 t/h | |
| Kombigerät Absetzer und Schaufelrad | Ein- und Auslagern | Ausleger rund 50 m, fährt auf Schienen zwischen den Halden [Q1] | Rechenbeispiel: Einlagern 3.300 t/h, Auslagern 2.900 t/h [Q1] | elektrisch, automatisierbar. Hansaport hat fünf davon [Q4] |
| Radlader | Auslagern, Aufräumen, Laderaum | siehe R18 | üblich an Terminals unter etwa 4 Mio. t im Jahr [Q1] | Diesel, ein Fahrer |
| Zugbelader | Verladen | | Hansaport: Erz bis 2.000 t/h, Kohle bis 1.500 t/h [Q3]. Weltweit bis 13.000 t/h [Q1] | automatische Waage, auf 0,5 % genau [Q1] |
| Zugentlader | Annahme | | Kalikai: bis 1.600 t/h [Q7] | |
| Rangierroboter | Wagen unter den Belader ziehen | | vier am Hansaport [Q4] | |
| Silo-Lkw | Zement abholen | rund 25 t Ladung | Beladen in 8 bis 9 min, Anzeige für ein gebrauchtes Schiff [Q55] | ein Fahrer |

**Nutzungsgrad des Schaufelrads:** Auch hier ist die Nennleistung nicht die echte. Die Fachliteratur nennt 50 bis 95 %, gemessen wurden an niederländischen Terminals nur 35 bis 50 % [Q1].

**Ein Kombigerät kann nicht beides zugleich.** Während es einlagert, lädt es keinen Zug. Das ist die klassische Zwickmühle eines Importterminals.

### Förderbänder

| Eigenschaft | Wert | Quelle |
|---|---|---|
| Steigung, glattes Band | bis 18°, andere Angabe 18 bis 20° als Grenze für die meisten Güter | [Q22, Q23] |
| Steigung mit Stollen oder Profil | bis 90° | [Q23] |
| Steigung im Rohrband | bis etwa 35°, je nach Gut | [Q26] |
| Gefälle | höchstens 12° bei stückigem Gut (indische Norm) | [Q25] |
| Tempo | 1,65 bis 6 m/s je nach Breite, Körnung und Schleifwirkung. Gesiebtes Gut über 8 m/s | [Q22] |
| Mindestbreite | 40 cm bei 50 mm Körnung, 80 cm bei 170 mm, 180 cm bei 500 mm (gleichmäßige Stücke) | [Q22] |
| Einzellänge | Beispiel: 4.196 m ohne Zwischenstation, 1 m breit, 2,7 m/s | [Q24], eine Quelle |
| Kurven, normales Band | im selben Beispiel 1.500, 1.700 und 2.000 m Radius | [Q24], eine Quelle |
| Kurven, Rohrband | Beispiel: 220 bis 280 m Radius bei 59 cm Rohrdurchmesser | [Q29], eine Quelle |
| Leistung Rohrband | 46 cm Durchmesser: bis 1.400 t/h Kalkstein bei 3 m/s | [Q29] |
| Ausfall | eine Störung dauert rund 15 min, Verfügbarkeit 90 bis 97 % | [Q1] |
| Gesamtlänge im Terminal | Hansaport 10 km [Q4], Kalikai rund 14 km [Q7] | |

**Leistung nach Bandbreite** (*Ableitung*, theoretischer Höchstwert bei randvollem Band mit 3 m/s: drei gleich lange Rollen, 35° Muldung, 20° Böschung auf dem Band, Randabstand nach [Q24], Dichten wie in Abschnitt 6. Echte Anlagen planen Reserve ein):

| Bandbreite | Getreide (0,77 t/m³) | Kohle (0,8) | Erz (2,5) |
|---|---|---|---|
| 0,8 m | 580 t/h | 610 t/h | 1.900 t/h |
| 1,0 m | 940 | 980 | 3.050 |
| 1,2 m | 1.380 | 1.430 | 4.500 |
| 1,6 m | 2.500 | 2.600 | 8.150 |
| 2,0 m | 4.000 | 4.100 | 12.900 |

**Wie viel Weg eine Steigung braucht** (*Ableitung*, Höhe ÷ tan des Winkels):

| Höhe | glattes Band, 18° | Rohrband, 30° |
|---|---|---|
| 5 m, z. B. über eine Straße | 15 m | 9 m |
| 10 m | 31 m | 17 m |
| 20 m, Haldenkrone oder Halle | 62 m | 35 m |

**Wie frei lassen sich Bänder verlegen?**

- **Geradeaus** sehr frei, auch über Kilometer.
- **Sanfte Bögen** gehen, aber nur mit großem Radius. Auf einem normalen Terminal ist ein Bogen mit 1.500 m praktisch eine Gerade.
- **Jede Ecke** braucht eine Übergabe: Das erste Band wirft auf das zweite. Dort steht der Übergabeturm. Dort entstehen auch Staub, Verschleiß und Verstopfung. In einer Untersuchung zählten Übergaben bei der Wahl des besten Bandwegs mit 50 % am stärksten, vor Weglänge (30 %) und Zahl der Bänder (20 %) [Q1].
- **Mehrere Ziele** brauchen Verzweigungen in den Türmen. Ein geplantes Großterminal mit sieben Lagerbahnen kam auf 52 Übergabepunkte [Q1].
- **Abdeckung:** Hauben schützen das Gut vor Wetter [Q22]. In Deutschland müssen bei staubenden Gütern Aufgabe- und Abwurfstellen gekapselt und abgesaugt werden [Q43].

## 5. Gebäude und Flächen

**Was muss ans Wasser?** Nur Entlader, Belader und das erste Band. Alles andere kann weiter weg stehen, jeder Meter kostet nur Band.

### Schüttwinkel entscheidet über den Platz

Loses Gut bildet immer denselben Böschungswinkel. Flacher Winkel und leichtes Gut brauchen viel Fläche.

Lange Halde mit dreieckigem Querschnitt (*Ableitung:* Breite = 2 × Höhe ÷ tan Winkel, Fläche ohne Fahrwege):

| Gut | Breite bei 10 m Höhe | t je Meter Halde | Fläche je 1.000 t |
|---|---|---|---|
| Eisenerz | 29 m | 357 t | 80 m² |
| Kies | 24 m | 179 t | 130 m² |
| Sand, trocken | 29 m | 229 t | 125 m² |
| Kohle | 26 m | 102 t | 250 m² |
| Weizen | 38 m | 145 t | 260 m² |
| Sojabohnen | 45 m | 166 t | 270 m² |

Bei halber Höhe verdoppelt sich die Fläche je Tonne.

**Große Halden aus der Fachliteratur** [Q1], Tonnen von mir gerechnet:

| Fall | Breite × Höhe | t je Meter Halde | t/m² |
|---|---|---|---|
| Kohle | 60 × 18 m | 530 | 8,9 (die Quelle nennt rund 8,8) |
| Kohle | 90 × 20 m | 1.030 | 11 |
| Eisenerz (2,8 t/m³) | 90 × 20 m | 3.600 | 40 |

**Bodenlast** (*Ableitung,* Höhe × Dichte): 18 m Kohle drücken mit 14 t/m², 20 m Erz mit 56 t/m². Ein Erzlager braucht deshalb tragfähigen Boden, eine Kohlehalde weit weniger. Grenzwerte für Böden gehören in R12.

### Faustregeln für die Größe

| Regel | Kohle | Eisenerz | Quelle |
|---|---|---|---|
| Durchsatz je m² Lager und Jahr | 15 bis 25 t | 30 bis 40 t | [Q1, nach Ligteringen und Velsink]. Gemessene Werte lagen meist höher |
| Durchsatz je Meter Kai und Jahr | 25.000 bis 75.000 t | 50.000 bis 150.000 t | [Q1]. Viele Importterminals, vor allem kleine, liegen darunter |
| Lagergröße im Verhältnis zum Jahresumschlag | 10 % als Faustregel, ältere Quellen 16 bis 17 % | ebenso | [Q1, Q2] |

**Beispiel aus der Quelle:** 10 Mio. t Kohle im Jahr ergeben bei 25 t je m² ein Lager von 40 ha, mit Bahnen von 1.000 × 50 m und vier Kombigeräten [Q1].

**Gegencheck Hansaport** (*Ableitung*): 15 Mio. t ÷ 350.000 m² = 43 t/m² im Jahr. Das liegt über der Faustregel und passt dazu, dass gemessene Werte höher ausfallen. Je Meter Großschiffskai sind es rund 20.000 t im Jahr, also unter der Faustregel. Achtung: Die Seite lässt offen, ob in den 15 Mio. t Ein- und Ausgang zusammen gezählt sind. Falls ja, halbieren sich beide Werte.

### Schiffsgrößen für die Kaiplanung

Näherung aus 289 Massengutschiffen [Q1], Tragfähigkeit in tausend Tonnen: Länge = 65,5 × ln(Tragfähigkeit) − 50. Für kleine Schiffe unter etwa 20.000 t nicht verwenden, da liefert sie Unsinn. Gerechnet:

| Tragfähigkeit | Länge | Breite | Tiefgang |
|---|---|---|---|
| 30.000 t | 173 m | 23 m | 9,9 m |
| 75.000 t | 233 m | 35 m | 13,7 m |
| 100.000 t | 252 m | 39 m | 14,9 m |
| 175.000 t | 288 m | 46 m | 17,2 m |

Einzelheiten zu Schiffsklassen: R16.
