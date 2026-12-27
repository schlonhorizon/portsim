# R01 Überblick: Frachtarten und Terminals

Stand 2026-12-27, Claude. Auftrag: [AUFTRAEGE.md](AUFTRAEGE.md), Regeln: [README.md](README.md).

**So liest man das**

- `[Q1]` verweist auf die Quellenliste in Abschnitt 12.
- **Ableitung:** selbst gerechnet, mit Rechenweg.
- `💬 Vorschlag:` Idee fürs Spiel, von Leon nicht entschieden.
- **°** allgemeines Fachwissen **ohne geprüfte Quelle**. Es steht hier nur, damit der Baum vollständig ist. Der genannte Folgeauftrag muss es belegen. Zahlen tragen nie ein °.

## 1. Kurzfassung

- **Es gibt fünf Hauptarten Fracht:** Container, trockenes Schüttgut, Flüssiggut und Gas, rollende Ladung, Stückgut. Dazu kommen Passagiere und alles, was keine Fracht ist (Werft, Yachten, Behörden, Versorgung).
- **Terminals sind Spezialisten.** Ein Getreideterminal kann kein Erz, selbst wenn das Schiff an den Kai passt [Q9]. Das ist der wichtigste Satz für das Spiel: Nicht der Kai macht den Hafen aus, sondern was dahinter steht.
- **Kein Hafen gleicht dem anderen.** Rotterdam ist zu fast der Hälfte Flüssiggut, Antwerpen-Brügge zu mehr als der Hälfte Container, Hamburg zu gut 70 Prozent Stückgut einschließlich Container. In Duisburg kommt nur gut ein Fünftel des Umschlags vom Schiff.
- **„In Hamburg gibt es praktisch alles“ stimmt weitgehend,** aber nicht überall in großer Menge. Rohöl und Flüssiggas im Maßstab von Rotterdam habe ich für Hamburg nicht gefunden.
- **„China ist neuer und containerlastig“ stimmt nur halb.** Es passt auf Shanghais Außenhafen Yangshan. Shanghai selbst ist einer der ältesten Häfen Chinas, und Ningbo-Zhoushan nebenan lebt stark von Erz und Öl.
- **In der Auftragsliste fehlen Bereiche:** vor allem Fischereihafen, Offshore-Basis, gekühltes Obst als Stückgut und Umschlag auf dem Wasser (Abschnitt 9).

## 2. Der Baum: Was durch Häfen geht

Die Fachliteratur trennt zuerst **lose Ladung** (trocken oder flüssig) von **Ladung in Einheiten** (Stückgut, Neo-Bulk, Container) [Q9, Q10]. „Neo-Bulk“ meint gleichartige große Stücke wie Fahrzeuge, Holz oder schwere Maschinen. Hamburg teilt sein Massengut nach dem Verfahren ein: **Greifergut, Sauggut, Flüssigladung** [Q4]. Diese zweite Einteilung passt besser zum Spiel, weil sie sagt, welches Gerät man braucht.

```
Hafen
├─ A Fracht
│  ├─ A1 Container
│  │   Standard · Kühl · Tank · offen/flach · Gefahrgut · leer
│  ├─ A2 Trockenes Schüttgut
│  │   ├─ Greifergut, grob und unempfindlich: Erz, Kohle, Baustoffe
│  │   ├─ Greifergut, sortenrein: Schrott
│  │   ├─ Sauggut, Lebens- und Futtermittel: Getreide, Ölsaaten, Schrote
│  │   ├─ nässeempfindlich oder reaktiv: Dünger, Salz, Zement
│  │   └─ leicht und sperrig: Holzhackschnitzel, Pellets
│  ├─ A3 Flüssiggut und Gas
│  │   ├─ Rohöl
│  │   ├─ Mineralölprodukte (hell und dunkel getrennt)
│  │   ├─ Chemikalien
│  │   ├─ Speiseöle und andere Lebensmittel
│  │   ├─ verflüssigte Gase: LNG, LPG, Ammoniak, künftig CO₂
│  │   └─ Biokraftstoffe, Methanol
│  ├─ A4 Rollende Ladung
│  │   Neuwagen · Lkw, Busse, Landmaschinen · Auflieger ohne Fahrer ·
│  │   Stückgut auf Rolltrailern · Eisenbahnwagen
│  └─ A5 Stückgut
│      ├─ Stahl: Rollen, Bleche, Rohre
│      ├─ Forstprodukte: Stammholz, Schnittholz, Papier, Zellstoff
│      ├─ Sack, Palette, Fass: Kakao, Kaffee, Zucker
│      ├─ Kühlgut ohne Container: Obst, Fisch
│      ├─ Projekt- und Schwerlast: Trafos, Windkraftteile, Maschinen
│      └─ lebende Tiere
├─ B Passagiere
│   Kreuzfahrt (Start- und Zwischenhafen) · Fähre mit und ohne Auto ·
│   Hafenrundfahrt und Nahverkehr
├─ C Schiff als Kunde
│   Werft · Yachthafen · Marine · Liegeplatz ohne Umschlag
├─ D Dienste und Behörden
│   Lotsen, Schlepper, Festmacher · Bunkern, Wasser, Proviant, Landstrom ·
│   Abfall, Tankwaschwasser · Zoll, Polizei, Feuerwehr, Hafenbehörde ·
│   Baggerei und Baggergut
├─ E Industrie am Kai
│   verarbeitet A2 bis A5 zu neuer Fracht
└─ F Weitere Häfen im Hafen
    Fischerei · Offshore-Basis · Museumsschiffe
```

Der Baum ist eigene Ordnung aus den Quellen Q1 bis Q12. Nicht mit Menge belegt sind darin: Zement, Salz, Hackschnitzel, Zucker, Kaffee, lebende Tiere, Eisenbahnwagen, Yachten, Marine, Fischerei und Museumsschiffe (°).

## 3. Jede Art im Überblick

Leistungen, Maße und Zeiten stehen absichtlich nicht hier, sondern in den Einzelaufträgen.

| Art | Schiffe | Umschlag in einem Satz | Lager | Weiter mit | Bedeutung | Details |
|---|---|---|---|---|---|---|
| **Container** | Containerschiff, Feeder, Binnenschiff° | Heben mit Kaikran, im Lager mit Portalkran [Q9] | befestigte Fläche mit Stapeln, großer Flächenbedarf [Q9] | Lkw, Bahn, Binnenschiff, anderes Seeschiff | sehr groß | R02 |
| **Erz, Kohle** | Massengutfrachter [Q2] | Greifer heraus, Band oder Kran hinein° | offene Halde. Hansaport: 350.000 m² Lagerfläche [Q6] | Bahn, Binnenschiff, Band ins Werk° | sehr groß | R03 |
| **Baustoffe, Salz** | kleine und mittlere Massengutfrachter° | Greifer, Selbstentlader° | Halde, Salz unter Dach° | Lkw, Binnenschiff° | mittel, in Hamburg 2025 stark gewachsen (+19,5 %) [Q3] | R03 |
| **Getreide, Ölsaaten** | Massengutfrachter [Q2] | Saugen oder mechanisch heben, Schüttrohr zum Laden° | Silo, Halle. Zwei Hamburger Anbieter: rund 255.000 t und 80.000 t [Q6] | Bahn, Lkw, Binnenschiff, Mühle nebenan° | groß | R03 |
| **Dünger, Zement** | Massengutfrachter, Zement auch Spezialschiff° | Greifer, Sauger, geschlossene Systeme° | Halle oder Silo, trocken° | Bahn, Lkw, Binnenschiff° | mittel | R03 |
| **Schrott** | Massengutfrachter, Küstenschiff° | Greifer (in Hamburg als Greifergut gezählt [Q4]), Magnet° | offene Haufen je Sorte° | Bahn, Binnenschiff, Stahlwerk° | klein bis mittel | R08 |
| **Rohöl** | Tanker, die beiden größten Klassen ab 200.000 t Tragfähigkeit [Q2] | Schiffspumpen drücken durch Ladearme° | Großtanks | Pipeline zur Raffinerie, auch ins Hinterland [Q8] | sehr groß | R06 |
| **Mineralölprodukte, Chemie** | Produkten- und Chemikalientanker° | Ladearm oder Schlauch, je Produkt eigene Leitung° | viele kleinere Tanks | Rohr, Tank-Lkw, Tankbinnenschiff, Kesselwagen [Q8] | groß | R06 |
| **Speiseöl** | Chemikalien- oder Speiseöltanker° | wie Chemie, mit strengen Regeln zur Vorladung [Q14] | teils beheizte Tanks° | Tank-Lkw, Ölraffinerie im Hafen [Q7] | klein bis mittel | R06 |
| **LNG, LPG, Ammoniak** | Gastanker° | isolierte Ladearme° | Kühl- oder Drucktanks° | Gasnetz, Lkw, Bunkerschiff° | mittel, LNG 2025 vorn beim Wachstum [Q1b] | R06 |
| **Autos, Fahrzeuge** | Autotransporter, meist mit eigener Rampe [Q9] | fährt selbst über eine Rampe | Parkfläche, der größte Platzbedarf dieses Terminals [Q9] | Autotransport-Lkw, Bahn, Binnenschiff° | klein nach Gewicht, riesig nach Fläche | R07 |
| **Auflieger, Fähren** | RoRo-Frachter, Fähre | Zugmaschine zieht an Bord° | Vorstaufläche mit direktem Straßenanschluss [Q9] | Straße | mittel | R07 |
| **Stahl, Holz, Papier** | Mehrzweckfrachter [Q2] | Kran mit passendem Geschirr, Stapler° | Freifläche und Halle [Q9] | Bahn, Lkw, Binnenschiff° | klein | R08 |
| **Projekt- und Schwerlast** | Mehrzweck- und Schwergutschiff [Q2] | eigener Bordkran, Schwimmkran, Spezialgerät° | freie, tragfähige Fläche° | Schwertransport, Binnenschiff° | nach Menge winzig, nach Wert und Aufwand groß° | R08 |
| **Obst, Kühlgut** | Kühlschiff, heute meist Container° | Palette am Haken oder Stapler° | Kühlhalle° | Kühl-Lkw° | klein, Antwerpen meldet eigene Mengen [Q5b] | **fehlt**, siehe 9 |
| **Passagiere** | Kreuzfahrtschiff, Fähre | gehen selbst, Gepäck getrennt° | Gebäude ähnlich einem Flughafen, große Parkflächen, Kühllager für Proviant [Q9] | Bus, Taxi, Bahn, Flugzeug | eigene Zählung | R09 |

**Warum Spezialisierung so hart ist:** Ölgeräte können keine andere Flüssigkeit, Schüttgutterminals sind in der Regel auf ein Gut ausgelegt [Q9]. Manche Terminals bedienen sogar nur einen einzigen Kunden, etwa ein Chemiewerk [Q9]. Bis ins späte 19. Jahrhundert waren die meisten Anlagen dagegen Mehrzweckanlagen [Q9]. Genau so eine passt zum kleinen alten Tutorial-Hafen.

## 4. Wie viel ist das weltweit?

| Größe | Wert | Jahr | Quelle |
|---|---|---|---|
| Seeverkehr insgesamt | 12.720 Mio. t | 2024 | [Q1], im Dokument nachgesehen |
| davor | 12.292 Mio. t | 2023 | [Q1c] |
| Containerhandel | rund 170 Mio. TEU | 2024 | [Q1], eine Quelle |
| Anteil Rohöl | 29 % → 18 % | 2000 → 2023 | [Q1d], eine Quelle |
| Anteil Massenschüttgut | 27 % → 36 % | 2000 → 2023 | [Q1d], eine Quelle |

- Der Trend läuft seit 2000 vom Öl zum Schüttgut und zum Container [Q1d].
- 2025 wuchsen vor allem LNG, sonstiges Schüttgut, Container, Stahl und LPG. Kohle und Ölprodukte schrumpften [Q1b].
- China löscht rund ein Viertel der weltweit im internationalen Seeverkehr gelöschten Menge [Q1e]. Das sind fast 3 Mrd. t bei etwa 0,67 Mrd. t geladener Menge, also gewaltig mehr hinein als hinaus.
- **Vorsicht:** UNCTAD führt zwei Reihen. Für 2024 nennt die eine 12.720 Mio. t [Q1], die andere 12,1 Mrd. t [Q1e]. Die zweite zählt laut Beschreibung geladene Güter im internationalen Verkehr. Nicht mischen.

## 5. Fünf Häfen im Vergleich

### Zusammensetzung 2025

Mio. t, in Klammern der Anteil. Anteile sind Ableitung (Teil durch Summe).

| | Rotterdam [Q7a, Q7b] | Antwerpen-Brügge [Q5] | Hamburg [Q3] | Shanghai [Q11] |
|---|---|---|---|---|
| **Gesamt** | **428,4** | **266,5** | **114,6** | **rund 600** |
| Flüssiggut | 197,0 (46 %) | 72,8 (27 %) | in Massengut | in Massen- und Stückgut |
| Trockenes Schüttgut | 66,6 (16 %) | 13,1 (5 %) | in Massengut | in Massen- und Stückgut |
| Massengut zusammen | 263,6 (62 %) | 85,9 (32 %) | 32,4 (28 %) | 81,6 einschl. Stückgut (14 %) |
| Container | 133,2 (31 %) | 149,5 (56 %) | siehe unten | Rest, höchstens 86 % |
| RoRo | 25,6 (6 %) | 20,9 (8 %) | nicht ausgewiesen | 3,98 Mio. Fahrzeuge |
| Übriges Stückgut | 6,1 (1 %) | 10,2 (4 %) | siehe unten | in Massen- und Stückgut |
| Container in Mio. TEU | 14,2 | 13,6 | 8,3 | 55,1 |

- **Shanghai** meint den „Mutterhafen“ des Betreibers SIPG. Anlagen anderer Betreiber können fehlen.
- **Hamburg:** 114,6 minus 32,4 ergibt 82,2 Mio. t Stückgut einschließlich Container (72 %). In den ersten neun Monaten waren 61,3 von 86,8 Mio. t Container (71 %) [Q3b]. Übriges Stückgut ist also sehr klein.
- **Hamburgs Massengut 2024,** rund 33 Mio. t: 18 Greifergut, 9 Flüssigladung, 6 Sauggut [Q4, eine Quelle].
- **Rotterdams Flüssiggut:** 101,2 Rohöl, 13,0 LNG, 34,3 übriges [Q7a]. Bleiben rund 48,5 Mineralölprodukte (Ableitung).
- **Zwei Zahlen für Hamburg:** Das Statistische Bundesamt nennt 99,8 Mio. t [Q12], der Hafen 114,6 [Q3]. Beide gelten für 2025. Der Grund liegt vermutlich in der Zählweise, geprüft ist das nicht.

### Duisburg zählt anders

| Verkehrsträger 2024 | Mio. t | Anteil |
|---|---|---|
| Lkw | 25,3 | 50 % |
| Bahn | 14,6 | 29 % |
| Schiff | 11,0 | 22 % |
| **duisport-Gruppe** | **50,8** | |

Quelle [Q13], Summe gerundet. Duisburg addiert Schiff, Bahn und Lkw, Seehäfen zählen nur das Schiff. Die 4,1 Mio. TEU von 2025 [Q13b] sind deshalb **nicht** mit Hamburgs 8,3 Mio. TEU vergleichbar.

- Mit den privaten Werkshäfen kommen alle Duisburger Häfen auf gut 100 Mio. t [Q13b, Q13c].
- Ausstattung 2023: 21 Hafenbecken, 10 Containerterminals mit 24 Containerbrücken, 200 km Gleis, 5 Importkohleterminals, 19 Anlagen für Flüssiggut, 2 RoRo-Anlagen, 1.550 ha [Q13c].
- Kohle und Mineralöl gehen stark zurück, Container wachsen [Q13d]. Alte Flächen werden zu Logistik: Logport VI entstand auf einer ehemaligen Papierfabrik von 40 ha [Q13e].

### Wie viel los ist

| | Schiffe pro Jahr | pro Tag (Ableitung) | Ladung je Anlauf (Ableitung) |
|---|---|---|---|
| Rotterdam, Seeschiffe 2025 | 27.384 [Q7c] | 75 | rund 15.600 t |
| Antwerpen-Brügge, Seeschiffe 2025 | 20.236 [Q5] | 55 | rund 13.200 t |
| Hamburg, Seeschiffe, ältere Angabe | rund 9.000 [Q15] | 25 | Jahre passen nicht zusammen |
| Duisburg, Schiffe | über 20.000 [Q13f] | 55 | Binnenschiffe |

Für jede Zeile gibt es nur eine Quelle. Dazu fahren in Duisburg etwa 25.000 Züge im Jahr [Q13f], also fast 70 am Tag. In Hamburg sind es laut Hafenbahn rund 210 am Tag, siehe [R13](R13-bahn-und-strasse.md). Eine ältere Quelle nennt über 2.300 pro Woche, also rund 330 am Tag [Q15b]. Es gilt die Hafenbahn (korrigiert 2026-12-27).

**Die Überraschung:** Im Schnitt bewegt ein Seeschiff nur 13.000 bis 16.000 t je Anlauf. Die Riesen prägen das Bild, aber die Masse der Anläufe sind kleinere Schiffe.

## 6. Rotterdam gegen Hamburg

| Hat Rotterdam, in Hamburg nicht oder viel kleiner | Beleg |
|---|---|
| Rohöl in riesiger Menge, 101 Mio. t im Jahr. Das ist fast so viel wie Hamburgs gesamter Umschlag | [Q7a, Q3] |
| Fünf Raffinerien. Weitere fünf in den Niederlanden, Belgien und Deutschland hängen per Pipeline am Hafen | [Q8] |
| Über 45 Chemiebetriebe, untereinander und mit Tanklagern verrohrt | [Q8b] |
| LNG, 13 Mio. t im Jahr | [Q7a] |
| Rund 1.500 km Pipelines im Hafen | [Q7d, Ausgabe 2022] |
| Große neue Fläche im Meer: Maasvlakte 2, 2.000 ha, eröffnet 2013 | [Q7e] |
| Zugang für die größten Massengut-, Tank- und Containerschiffe rund um die Uhr (Eigenwerbung des Hafens) | [Q7f] |

| Hat Hamburg als Besonderheit | Beleg |
|---|---|
| Hafen mitten in der Stadt: rund 7.100 ha, etwa ein Zehntel der Stadtfläche | [Q15, Q15c] |
| Drei Kreuzfahrtterminals. 2018 waren es 212 Schiffe mit über 900.000 Passagieren | [Q15d] |
| Sehr viele Güterzüge, siehe Zugzahl oben | [Q15b] |
| Gemischte Kleinteiligkeit: 280 Liegeplätze für Seeschiffe, davon nur 40 für Großschiffe, 17 an Dalben, dazu 56 Pontonanlagen | [Q15] |
| Viele Spezialisten nebeneinander: Kakao, Gewürze und Nüsse, Busse und Landmaschinen, Getreide, Kali, Ölwerke | [Q15e, Q15f] |

Umgekehrt heißt das nicht, dass Rotterdam diese Dinge fehlen. Auch dort gibt es Agrargüter, RoRo und Stückgut. Der Unterschied liegt im Gewicht. Einen Bereich, den **nur** Hamburg hat, habe ich nicht gefunden.

**Hamburgs Hinterland:** In den ersten neun Monaten 2025 gingen 3,9 von 6,3 Mio. TEU ins Hinterland [Q3b], also rund 62 %. Der Rest wechselt demnach von Schiff zu Schiff (Ableitung). Binnenschiffe trugen 2025 nur 6,0 Mio. t, davon gut 80 % Massengut [Q12b]. Das stützt Leons Schwerpunkt auf große Schiffe zumindest für diese Map.

## 7. Gewachsen oder geplant

**Alle großen Häfen folgen demselben Weg: aus der Stadt hinaus, hin zu tiefem Wasser.** Shanghai zeigt ihn am klarsten:

| Schritt | Was passiert | Quelle |
|---|---|---|
| vor rund 100 Jahren | Stückgutkaie am Huangpu, heute Stadtmitte | [Q16] |
| 1980er | erste Containerterminals weiter flussabwärts | [Q16] |
| danach | Waigaoqiao am Jangtse, 13 m Tiefgang, mit Industriegebiet geplant | [Q16] |
| seit 2000 | Terminals am Huangpu müssen aus der Innenstadt weichen | [Q17] |
| 2005 | Yangshan: Inseln im Meer, mit Aufschüttung verbunden, über eine rund 32 km lange Brücke angeschlossen | [Q18, Q19] |
| 2025 | Yangshan bewegt 28,7 Mio. TEU, gut die Hälfte von Shanghai | [Q20] |
| 2026 | nächster Ausbau nördlich von Yangshan läuft | [Q11b] |

Rotterdam ging mit der Maasvlakte denselben Schritt ins Meer. Hamburg kann das nicht, es liegt am Fluss.

| | Gewachsen | Geplant |
|---|---|---|
| Beispiele | Hamburg, alter Huangpu, Ruhrort | Yangshan, Maasvlakte 2 |
| Wasserkante | viele Becken, Pontons, kurze Kaie | lange gerade Kaie° |
| Nutzung | viele Betreiber und Güter dicht beieinander | eine Nutzung je Fläche |
| Anschluss | Netz ist da, aber eng° | muss mitgebaut werden, Yangshan braucht eine Meerbrücke |
| Umbau | im laufenden Betrieb, Altes weicht | auf freier Fläche |
| Schwäche | Platz und Tiefe | teuer, weit draußen, einseitig |

**Fazit:** Der Unterschied verläuft nicht zwischen Europa und China, sondern zwischen altem und neuem Teil **desselben** Hafens. Fast jeder große Hafen hat beides.

## 8. Was sich nicht verträgt

### Nacheinander im selben Schiff

- **Trockenes Schüttgut:** Es gibt fünf übliche Sauberkeitsstufen, von „Rest darf liegen bleiben“ bis „klinisch sauber“ [Q21]. Für Kohle und Erz reicht normale Reinigung [Q22]. Getreide verlangt die zweithöchste Stufe, und die ist im Markt der Standard, wenn die nächste Ladung noch offen ist [Q21].
- **Kohle, dann Getreide oder Soja:** geht, ist aber eine der schwierigsten Reinigungen überhaupt [Q23]. Fällt das Schiff bei der Prüfung durch, wird nicht geladen, und Zeit und Kosten laufen auf [Q24]. **Leons Vermutung aus R03 stimmt also so:** nicht direkt, nach gründlicher Wäsche schon. Ob Regeln für Futtermittel einzelne Vorladungen ganz verbieten, gehört zu R03.
- **Speiseöl:** Es gibt Verbotslisten für die letzte Ladung [Q14]. Bei bleihaltigen Produkten zählen sogar die letzten **drei** Ladungen [Q25].
- **Chemikalien:** Nach Stoffen der gefährlichsten Klasse muss der Tank gewaschen werden, bevor das Schiff den Löschhafen verlässt [Q26]. Das kostet Zeit am Kai, und das Waschwasser muss irgendwohin.

### Nebeneinander im Lager und an Bord

| Paar | Problem | Beleg |
|---|---|---|
| Gefahrgut verschiedener Klassen | Abstand oder Stahlwand nötig, eine Tabelle regelt jedes Paar | [Q27], gilt für Seeschiffe. Landregeln in R14 klären |
| zwei Sorten Erz, Kohle oder Schrott | vermischt verlieren sie Wert | ° R03, R08 |
| Staubendes neben Autos, Lebensmitteln, Papier | Verschmutzung | ° R03, R07 |
| Kohle oder Dünger neben Hitze und Brennbarem | Selbsterhitzung, Brand, Zersetzung | ° R03 |
| Lebensmittel neben stark riechender oder giftiger Ware | Geruch, Vergiftung | ° R06, R08 |
| Tanklager oder Gas neben Passagieren und Wohnen | Sicherheitsabstand | ° R06, R09 |
| zwei Produkte in derselben Rohrleitung | Vermischung, Spülen oder Molchen nötig | ° R06 |

## 9. Was keine Fracht ist, und was in der Auftragsliste fehlt

| Bereich | Kurz | Auftrag |
|---|---|---|
| Kreuzfahrt, Fähre, Rundfahrt | Antwerpen-Brügge 2025: 166 Kreuzfahrtanläufe, 466.089 Passagiere [Q5] | R09 |
| Werft, Yachthafen, Marine | Schiff ist selbst der Kunde° | R10 |
| Lotsen, Schlepper, Festmacher | ohne sie legt kein großes Schiff an° | R12, Liegeplätze R10 |
| Bunkern | auch LNG und Methanol. Shanghai im 1. Halbjahr 2026: 74 Schiffe mit LNG, 17 mit Methanol [Q11b] | R10, R17 |
| Abfall und Waschwasser | Pflichtwäsche mancher Chemietanks im Löschhafen [Q26] | R10 |
| Zoll, Polizei, Feuerwehr, Hafenbehörde | laufen im Spiel von selbst (Leon) | R14 |
| Baggerei und Baggergut | hält die Tiefe° | R12, R17 |
| Industrie am Kai | Raffinerie, Chemie, Ölmühle, Biokraftstoff [Q7, Q8] | R11 |
| Leercontainerdepots | Rotterdam zählte 20 eigene Standorte [Q7, Ausgabe 2021] | R02 |

**In [AUFTRAEGE.md](AUFTRAEGE.md) fehlt oder ist nur gestreift:**

| Lücke | Warum es zählt | 💬 Vorschlag: wohin |
|---|---|---|
| **Fischereihafen** | steht in [VORGEHEN.md](../VORGEHEN.md) als Hafenart, aber in keinem Auftrag. Passt sehr gut zum kleinen alten Seehafen | eigener kurzer Auftrag oder R10 |
| **Offshore-Basis** | Windkraft ist nicht nur Schwerlast. Fundamente laufen schon über Rotterdam [Q7g] | R08, Schiffe in R16 |
| **Obst und Kühlgut ohne Container** | Antwerpen weist es eigens aus [Q5b]. Braucht Kühlhallen | R08 |
| **Umschlag auf dem Wasser** | Schiff zu Schiff an Dalben oder mit Schwimmkran, ganz ohne Kai und Lager° | R03 und R06 |
| **Flüssiges CO₂** | Duisburg plant damit [Q13f], in Rotterdam läuft das Projekt Porthos [Q7g] | R06 |
| **Lebende Tiere** | selten, eigene Regeln° | R08, eine Zeile |
| **Wartende Schiffe ohne Umschlag** | belegen Dalben und Reede° | R12 |
| **Zählweise** | Duisburg zählt anders als Hamburg. Für den Vergleich im Spiel wichtig | R14 |

## 10. Fürs Spiel

### Leons Aussagen geprüft

| Aussage | Ergebnis |
|---|---|
| „In Hamburg gibt es praktisch alles.“ | **Weitgehend richtig.** Belegt sind Container, Greifergut, Sauggut, Flüssiggut, Stückgut, Fahrzeuge, Kreuzfahrt und Industrie. Einschränkung: Flüssiggut ist klein, LNG taucht in den geprüften Zahlen nicht auf. Werften, Fischerei und Marine habe ich für Hamburg nicht belegt. |
| „Häfen in China sind neuer.“ | **Falsch als Regel.** Shanghai ist einer der ältesten Häfen Chinas [Q16]. Neu sind die Außenhäfen. |
| „Stärker auf Container ausgerichtet.“ | **Für Shanghai richtig,** höchstens 14 % sind Massen- und konventionelles Stückgut. **Für China insgesamt falsch:** Ningbo-Zhoushan bewegte 2025 über 1,4 Mrd. t und ist Hauptumschlagplatz für Erz und Öl [Q28]. |
| „Anders organisiert.“ | **Nicht geklärt.** Sichtbar ist, dass in Shanghai ein großer Konzern den Hafen betreibt und in Hamburg eine Behörde die Infrastruktur stellt [Q11, Q15d]. Ein sauberer Vergleich gehört zu R14. |

### 💬 Vorschlag: Tiefe im Spiel

Empfehlung, keine Entscheidung. „Voll“ heißt eigene Geräte, eigenes Lager, eigene Engpässe. „Einfach“ heißt funktioniert mit wenigen Teilen. „Kulisse“ heißt sichtbar, ohne Wirkung. Die Reihenfolge ist wichtiger als die Tiefe.

| Bereich | Tiefe | Wann | Begründung |
|---|---|---|---|
| Container | voll | zuerst | größter Anteil in drei der vier Seehäfen, stärkstes Bild |
| Greifergut: Erz, Kohle, Baustoffe | voll | zuerst | Bänder und Halden sind das beste Bauthema neben Containern |
| Sauggut: Getreide, Soja | voll | zuerst | andere Geräte, Silos, Regen, Sauberkeit. Beweist, dass Schüttgut nicht gleich Schüttgut ist |
| Stückgut klassisch | einfach, später voll | zuerst | der Tutorial-Hafen lebt davon: ein Kran, Halle, Freifläche |
| Mineralöl und Chemie | voll | zweite Ausbaustufe | Rohre statt Fahrzeuge, völlig anderes Bauen |
| Rohöl | einfach | zweite Ausbaustufe | ein Anleger, große Tanks, ein Rohr. Der Reiz liegt im Schiff |
| LNG, LPG, Ammoniak | einfach | später | wie Öl, mit Abstand und Kälte |
| Autos und RoRo | voll | zweite Ausbaustufe | riesige Flächen, sofort verständlich |
| Fähre mit Aufliegern | einfach | zweite Ausbaustufe | fester Fahrplan bringt Takt in den Hafen |
| Schwerlast, Windkraft | einfach | später | seltene Höhepunkte, die den Straßenbau prüfen |
| Schrott | einfach | später | nutzt Greifer und Halde mit |
| Kreuzfahrt | voll | später | eigener Ablauf, großer Schauwert |
| Hafenrundfahrt, Museumsschiff | Kulisse | jederzeit | Leben auf dem Wasser |
| Werft | einfach | später | Schiff als Kunde, beschlossen |
| Yachthafen | einfach | später | gut für ruhige Ecken |
| Marine | Kulisse, vielleicht einfach | später | Nutzen offen |
| Fischerei | einfach | mit dem Tutorial-Hafen prüfen | klein, alt, stimmungsvoll |
| Bunkern, Abfall, Wasser | einfach | früh | Arbeit für kleine Schiffe im Hafen, von Leon gewünscht |
| Lotsen, Schlepper, Festmacher | einfach, sehr sichtbar | zuerst | gehören zu jedem großen Schiff |
| Industrie am Kai | einfach | zweite Ausbaustufe | fremde Betriebe auf Pachtland, beschlossen |
| Umschlag auf dem Wasser | einfach | später | Notlösung, wenn der Kai voll ist |
| Obst als Stückgut | einfach | später | Kühlhalle als Variante |
| Lebende Tiere | weglassen | | selten, bringt keine neue Entscheidung |

### 💬 Vorschlag: Entscheidungen, die sich daraus ergeben

1. **Spezialisieren oder mischen?** Ein Mehrzweckkai nimmt alles, aber langsam. Ein Spezialterminal ist schnell und kann nichts anderes.
2. **Alten Hafen umbauen oder draußen neu bauen?** Das ist der echte Lebenslauf großer Häfen und ein natürlicher Aufstieg auf einer Karte.
3. **Was darf neben was?** Verträglichkeit als Regel für Zonen, mit sichtbarer Warnung statt Verbot.
4. **Abhängigkeit von einem Gut.** Duisburgs Kohle zeigt: Ein Geschäft kann über Jahre wegbrechen, die Fläche bleibt und will neu genutzt werden.

**Rechenbeispiel zum Tempo (Ableitung):** Hamburg hat etwa 25 Seeschiffe am Tag. Bei Zeitfaktor 30 dauert ein Spieltag 48 Minuten, also käme etwa alle zwei Minuten ein Schiff, in Rotterdam alle 40 Sekunden. Ein voll ausgebauter Hafen ist damit auch ohne extremes Vorspulen ständig in Bewegung. Das spricht gegen Faktoren weit über 30.

### Härtefälle für das Datenmodell

- Ein Terminal gehört zu **einem Kunden** und lehnt andere Schiffe ab.
- Zwei Schiffe laden gleichzeitig am selben Kai, aber die **Geräte passen nur zu einem**.
- Ein Schiff hat eine **Vorgeschichte:** Die letzten drei Ladungen entscheiden, was hineindarf.
- Ein leeres Schiff belegt den Kai, weil der **Tank gewaschen** wird. Das Waschwasser wird selbst zur Sendung.
- Ladung wechselt **Schiff zu Schiff** und berührt nie das Land.
- Ladung verlässt den Hafen durch ein **Rohr**, also ohne Fahrzeug und ohne einzelne Fahrt.
- Dasselbe Gut kommt in **zwei Formen:** Getreide lose oder im Container, Autos gefahren oder im Container°.
- Ein Hafenteil liegt **weit draußen** und hängt an einer einzigen Brücke.
- Ladung kommt per **Bahn und geht per Lkw**, ganz ohne Schiff. In Duisburg ist das Alltag.
- Eine Fläche wechselt die **Nutzung**, während der Betrieb nebenan läuft.

## 11. Nicht gefunden, unsicher, Gegenprobe

### Nicht gefunden oder nicht erreichbar

- **Weltmengen je Frachtart in Tonnen.** UNCTAD nennt im geprüften Kapitel nur Wachstumsraten. Deshalb steht in Abschnitt 3 nur eine grobe Einstufung. Sie stützt sich auf die vier Seehäfen und Q1, nicht auf eine weltweite Tabelle.
- **Die Ausgabe 2026 des UNCTAD-Berichts** und das Lehrbuch „Ports and Terminals“ der TU Delft ließen sich nicht öffnen. Das [Lehrbuch](https://books.open.tudelft.nl/home/catalog/download/207/389/635?inline=1) ist frei verfügbar und laut Inhaltsverzeichnis sehr passend für R02, R03, R07, R08 und R12.
- **Aktuelle Liste aller Hamburger Terminals.** Die Flächen- und Liegeplatzzahlen stammen aus älteren Broschüren.
- **Hamburg:** Werften, Fischerei, Marine und LNG weder belegt noch ausgeschlossen.
- **Alles mit °** ist unbelegt und in den genannten Aufträgen zu prüfen.

### Unsicher

- Shanghais Zahlen kommen vom Betreiber über ein Börsenportal. Die TEU-Zahl bestätigen chinesische Medien unabhängig von diesem Portal, vermutlich mit derselben Ursprungsquelle.
- Mehrere Angaben stammen aus Suchauszügen der Quelle und nicht aus dem vollständig gelesenen Dokument. In Abschnitt 12 sind sie mit „Auszug“ gekennzeichnet.
- Einige Anlagenzahlen zu Rotterdam gelten für 2020 bis 2022 und können überholt sein.

### Gegenprobe

Zehn Schlüsselzahlen, 2026-12-27. „Geöffnet“ heißt: Die Quellseite wurde nach dem ersten Fund eigens aufgerufen.

| Zahl | Ergebnis |
|---|---|
| Seeverkehr 2024: 12.720 Mio. t | geöffnet, stimmt |
| Containerhandel 2024: rund 170 Mio. TEU | geöffnet, stimmt (170,5) |
| Hamburg gesamt: 114,6 Mio. t | geöffnet, stimmt |
| Hamburg Container: 8,3 Mio. TEU | geöffnet, stimmt |
| Hamburg Massengut: 32,4 Mio. t | geöffnet, stimmt |
| Rotterdam gesamt: 428,4 Mio. t | geöffnet, stimmt |
| Rotterdam Rohöl: 101,2 Mio. t | geöffnet, stimmt |
| Antwerpen-Brügge gesamt: 266,5 Mio. t | nicht erneut geöffnet. Datenblatt des Hafens und Fachpresse stimmen überein, die Teilmengen ergeben genau die Summe |
| Shanghai: 55,1 Mio. TEU, 600 und 81,6 Mio. t | **nicht bestätigt:** Die Seite zeigt inzwischen das 1. Halbjahr 2026. Dessen Werte passen aber gut (305 Mio. t, 28,7 Mio. TEU, 39,1 Mio. t, also 13 % statt 14 %). TEU zusätzlich durch Q20b und Q28 gedeckt |
| Duisburg, Schiffsanteil: 11,0 von 50,8 Mio. t | nicht erneut geöffnet. Summe durch Q13b und Q13c bestätigt, Aufteilung nur eine Quelle |

**Sieben von zehn geöffnet und bestätigt, drei nur über Zweitquellen oder gar nicht vollständig.** Vor dem Einbau ins Spiel die letzten drei noch einmal nachsehen.

## 12. Quellen

Alle abgerufen am 2026-12-27. **Gelesen** = Seite aufgerufen und ausgewertet. **Auszug** = nur der von der Suche gelieferte Textausschnitt.

| Nr. | Quelle | Art |
|---|---|---|
| Q1 | [UNCTAD, Review of Maritime Transport 2025, Kapitel 1](https://unctad.org/system/files/official-document/rmt2025ch1_en.pdf), 2025 | gelesen |
| Q1b | [UNCTAD, Review of Maritime Transport 2026, Kapitel 1](https://unctad.org/system/files/official-document/rmt2026ch1_en.pdf), 2026 | Auszug |
| Q1c | [UNCTAD, Review of Maritime Transport 2024, Kapitel 1](https://unctad.org/system/files/official-document/rmt2024ch1_en.pdf), 2024 | Auszug |
| Q1d | [UNCTAD, neue Statistik zum Seehandel](https://unctad.org/dmfas/news/shipping-data-unctad-releases-new-seaborne-trade-statistics), 2025 | Auszug |
| Q1e | [UNCTADstat, Seeverkehr](https://unctadstat.unctad.org/insights/theme/55), Werte 2024 | Auszug |
| Q2 | [UNCTAD, Review of Maritime Transport 2025, Schiffstypen und Größenklassen](https://repository.ach.gov.ru/upload/cards/25c/rmt2025_en.pdf), 2025, Kopie auf fremdem Server | Auszug |
| Q3 | [Hafen Hamburg, Umschlagszahlen 2025](https://www.hafen-hamburg.de/en/press1/news/hamburger-hafen-umschlagszahlen-2025-auf-einen-blick/), 2026-02-19 | gelesen |
| Q3b | [Transport online, Hamburg Januar bis September 2025](https://transport-online.de/news/hamburger-hafen-containerumschlag-steigt-um-8-4-prozent-auf-6-3-mio-teu-186225.html), 2025 | Auszug |
| Q4 | [Statista, Hamburger Hafen](https://de.statista.com/themen/1408/hamburger-hafen), Werte 2024 | Auszug |
| Q5 | [Port of Antwerp-Bruges, Jahreszahlen 2025](https://newsroom.portofantwerpbruges.com/hubfs/260122_Factsheet_Jaarcijfers_2025_ENG.pdf?hsLang=en) und [Pressemitteilung](https://newsroom.portofantwerpbruges.com/en/press-releases/port-of-antwerp-bruges-ends-2025-with-resilience-in-a-turbulent-trading-climate?hsLang=en), 2026. Teilmengen über [Container News](https://container-news.com/antwerp-bruges-holds-container-volumes-steady-in-2025) | Auszug |
| Q5b | [Port of Antwerp-Bruges, drei Quartale 2025](https://newsroom.portofantwerpbruges.com/hubfs/Persberichten/Jaarcijfers_Q1-2-3_2025_Factsheet_ENG.pdf?hsLang=en), 2025 | Auszug |
| Q6 | [Hafen Hamburg, Terminals](https://hafen-hamburg.de/en/terminals), ohne Datum | Auszug |
| Q7 | [Port of Rotterdam, Facts and Figures](https://www.portofrotterdam.com/sites/default/files/2021-06/facts-and-figures-port-of-rotterdam.pdf), Ausgabe 2021 | Auszug |
| Q7a | [Port of Rotterdam, Umschlag 2025](https://www.portofrotterdam.com/en/node/5524), 2026-02-26 | gelesen |
| Q7b | [Trans.info, Rotterdam und Antwerpen 2025](https://trans.info/en/rotterdam-antwerp-2025-458342), 2026 (Schüttgut, Flüssiggut und Container in Tonnen) | Auszug |
| Q7c | [Port of Rotterdam, Jahresabschluss 2025](https://www.lobbyregister.bundestag.de/media/7f/a4/724542/Jahresabschluss-2025-Port-of-Rotterdam.pdf), 2026 | Auszug |
| Q7d | [Port of Rotterdam, Facts and Figures](https://www.portofrotterdam.com/sites/default/files/2022-06/facts-and-figures-port-of-rotterdam.pdf), Ausgabe 2022 | Auszug |
| Q7e | [Port of Rotterdam, Besucherbroschüre](https://www.portofrotterdam.com/sites/default/files/2021-06/the-worlds-smartest-port-port-of-rotterdam-publieksfolder-2019-en.pdf), 2019 | Auszug |
| Q7f | [Port of Rotterdam, Standortwerbung](https://portofrotterdam.com/en/why-rotterdam/port-will-take-you-ahead), ohne Datum, **Werbetext** | Auszug |
| Q7g | [Breakbulk News, Rotterdam 2025](https://breakbulk.news/port-of-rotterdam-throughput-falls-1-7-as-industry-struggles/), 2026 | Auszug |
| Q8 | [Port of Rotterdam, Raffinerien](https://www.portofrotterdam.com/en/setting/industry-port/refining-and-chemicals/oil-refineries/), ohne Datum | Auszug |
| Q8b | [Port of Rotterdam, Chemie](https://www.portofrotterdam.com/en/logistics/cargo/liquid-bulk/chemicals), ohne Datum | Auszug |
| Q9 | [Notteboom, Pallis, Rodrigue: Port Economics, Management and Policy, Terminals](https://porteconomicsmanagement.org/pemp/contents/part3/terminals-and-terminal-operators/), laufend gepflegt | gelesen |
| Q10 | [Dieselben, Types of Port Terminals](https://porteconomicsmanagement.org/types-port-terminals/) | Auszug |
| Q11 | [SIPG, Jahresbericht 2025 über cfi.cn](https://quote.cfi.cn/jyzj/880/600018.html), 2026, chinesisch | Auszug |
| Q11b | Dieselbe Adresse, Halbjahresbericht 2026 | gelesen |
| Q12 | [Statistisches Bundesamt, Seeverkehr 2025](https://www.destatis.de/DE/Presse/Pressemitteilungen/2026/03/PD26_077_463.html), 2026-03-10 | Auszug |
| Q12b | [Statistikamt Nord, Binnenschifffahrt Hamburg 2025](https://www.statistik-nord.de/fileadmin/Dokumente/H_II_1_j_25_HH.pdf), 2026 | Auszug |
| Q13 | [duisport, Geschäftsbericht 2024](https://duisport.de/wp-content/uploads/2025/12/Geschaeftsbericht-der-duisport-Gruppe-2024_DE-1.pdf), 2025 | Auszug |
| Q13b | [Verkehrsrundschau, duisport 2025](https://www.verkehrsrundschau.de/nachrichten/transport-logistik/duisport-steigert-2025-containerumschlag-und-ergebnis-3793590), 2026-04-21 | Auszug |
| Q13c | [duisport, Datenblatt 2023](https://duisport.de/wp-content/uploads/2024/11/RZ_Factsheet_DE_Geschaeftsjahr-2023.pdf), 2024 | Auszug |
| Q13d | [Schifffahrt und Technik, duisport](https://www.schifffahrtundtechnik.de/downloadfile/3804493/44225_2026_45_04_I_026-027_PK_Duisburg_176850_print.pdf), 2026 | Auszug |
| Q13e | [Verkehrsrundschau, Firmenporträt duisport](https://www.verkehrsrundschau.de/who-is-who-logistik/unternehmen/duisburger-hafen-ag-3050165) | Auszug |
| Q13f | [duisport, Bilanz 2025](https://duisport.de/wp-content/uploads/2026/04/20260421_PM_Bilanz-2025-duisport-blickt-auf-starkes-Geschaeftsjahr-zurueck.pdf), 2026, [Lobbyregister](https://www.lobbyregister.bundestag.de/suche/R003218/66734) (Schiffe und Züge) und [Mitteilung zu Wasserstoff und CO₂](https://duisport.de/wp-content/uploads/2025/12/251201_PM_Markus-Bangen-bleibt-weitere-fuenf-Jahre-duisport-CEO.pdf), 2025 | Auszug |
| Q14 | [FAO und WHO, Codex: Speisefette und -öle als Massengut](https://www.fao.org/4/y2774E/y2774e07.htm), 1999 | Auszug |
| Q15 | [Broschüre Universalhafen Hamburg](https://epub.sub.uni-hamburg.de/epub/volltexte/2017/74580/pdf/universalhafen_broschuere.pdf), im Archiv seit 2017 | Auszug |
| Q15b | [Friedrich Verlag, Der Hamburger Hafen](https://www.friedrich-verlag.de/friedrich-plus/sekundarstufe/geographie/industrie-wirtschaft-politik/der-hamburger-hafen-2241), Unterrichtsmaterial | Auszug |
| Q15c | [Handelskammer Hamburg, Hafen auf einen Blick](https://www.ihk.de/blueprint/servlet/resource/blob/3710090/2e8cc6fa352ecbc3b9691a47702f7cf5/der-hafen-hamburg-auf-einen-blick-data.pdf) | Auszug |
| Q15d | [Hafen Hamburg, Faltplan](https://www.hafen-hamburg.de/site/assets/files/377236/hhm_faltplan_d_rz_x3-4.pdf), Werte 2018 | Auszug |
| Q15e | [Port of Hamburg Magazine 2/2024](https://epub.sub.uni-hamburg.de/epub/volltexte/2025/191872/pdf/hhm_pohh_magazin_02_2024_k_1.pdf) | Auszug |
| Q15f | [Hafen Hamburg, Faltplan englisch](https://www.hafen-hamburg.de/site/assets/files/377236/hhm_faltplan_eng_rz_x3-4.pdf) und [Wikipedia, Port of Hamburg](https://en.wikipedia.com/wiki/Port_of_Hamburg) (nur Kali und Getreide) | Auszug |
| Q16 | [Weltbank, Developing China's Ports](https://issuu.com/world.bank.publications/docs/9781464818493/68) | Auszug |
| Q17 | [Xu, Yangshan Island Deep-Water Port Project](https://journals.library.mun.ca/index.php/prototype/article/view/429), Memorial University | Auszug |
| Q18 | [CBRE, Hafenbericht Shanghai](https://www.cbre.co.uk/insights/local-response/2022-global-seaport-review-shanghai), 2022 | Auszug |
| Q19 | [China Briefing, Yangshan](https://www.china-briefing.com/news/developments-at-shanghai-yangshan-deep-water-port/) | Auszug |
| Q20 | [Yicai, Yangshan 2025](https://www.yicai.com/news/102989384.html), 2026, chinesisch | Auszug |
| Q20b | [Xinhua, Tagesrekord Shanghai](https://www.news.cn/fortune/20260802/7ed5c6c6b78e4921979a1a7f1b92f964/c.html), 2026-08-02, chinesisch | Auszug |
| Q21 | [The Swedish Club, Hold cleaning](https://www.swedishclub.com/uploads/2023/12/Cargo-Advice-Hold-cleaning-guide.pdf), 2023 | Auszug |
| Q22 | [West of England P&I, Cargo Hold Cleaning](https://www.westpandi.com/globalassets/loss-prevention/loss-prevention-bulletins/west-of-england---loss-prevention-bulletin---cargo-hold-cleaning.pdf) | Auszug |
| Q23 | [UK P&I Club, Carefully to Carry](https://ukpandi.com/fileadmin/uploads/ukpandi/Documents/uk-p-i-club/carefully-to-carry/2023/UKPI_Carefully_to_Carry_2023_1.pdf), 2023 | Auszug |
| Q24 | [Steamship Mutual, Holds Approval for Loading](https://www.steamshipmutual.com/sites/default/files/medialibrary/files/CIR.01-2024%20-%20HOLDS%20APPROVAL%20FOR%20LOADING%20-%20CLEANLINESS%20STANDARDS%20CLARIFICATION.pdf), 2024 | Auszug |
| Q25 | [FOSFA, Verbotene Vorladungen](https://fosfa.org/wp-content/uploads/2025/03/22107-FOSFA-Flow-chart-Banned-Dated.pdf), 2021 | Auszug |
| Q26 | [Paris MoU, Vorwäsche nach MARPOL Anlage II](https://parismou.org/system/files/2026-06/PSCC59-2026-07%20MARPOL%20Annex%20II%20-%20unloading%20stripping.pdf), 2026 | Auszug |
| Q27 | [BAM, IMDG-Code Kapitel 7.2, Trennung](https://www.dgg.bam.de/dgginfo/detailinfo/imdg/befjxaxacfyz?lang=en) | Auszug |
| Q28 | [ifeng/The Paper, Ningbo-Zhoushan und Shanghai](https://news.ifeng.com/c/8pp3ZTQWmiw), 2026-01-11, chinesisch | Auszug |
