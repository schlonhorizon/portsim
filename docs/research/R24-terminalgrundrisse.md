# R24 Grundrisse echter Containerterminals

Stand 2026-12-30, fertig mit Gegenprobe · Bearbeitet von Claude (Claude Code) · Auftrag: [AUFTRAEGE.md](AUFTRAEGE.md), Regeln: [README](README.md)

**Lesehilfe**

- `[Q1]` verweist auf die Quellenliste am Ende. Frühere Dokumente sind mit Nummer und Abschnitt genannt, zum Beispiel „R19, Abschnitt 5“.
- **Gemessen:** von mir auf amtlichen Luftbildern abgelesen [Q1 bis Q3]. Nah betrachtet auf etwa 1 m genau, in der Übersicht auf 3 bis 5 m. Ein 40-Fuß-Container mit 12,2 m Länge diente als Kontrolle. Die Bilder selbst liegen nicht im Repo.
- **Ableitung:** selbst gerechnet, mit Rechenweg.
- `💬 Vorschlag:` ist eine Idee fürs Spiel und keine Tatsache.
- Straßenquerschnitte und Fahrbahnfarbe stehen in [R22](R22-strassen.md), Bauregeln für aufgezogene Flächen in [R21](R21-baumodus.md), Abschnitt 4. Beides wird hier nur dort berührt, wo die Zahlen abweichen.

## 1. Kurzfassung

- **Leons Aussage stimmt für kleine Terminals mit Reach Stackern und stimmt für große nur zur Hälfte.** Wie frei gefahren wird, hängt am Lagersystem und nicht an der Größe allein (Abschnitt 5).
- **„Halten, wo umgeladen wird, ohne gebaute Bucht“** trägt für Reach Stacker, Reifenportalkran, Portalkran am Binnenkai und unter jeder Containerbrücke. Bei Portalhubwagen und automatischen Blöcken gibt es dagegen feste, markierte Übergabeplätze, in die der Lkw rückwärts fährt [Q4, Q8].
- **Fremde Lkw sind der eigentliche Unterschied.** Geräte des Terminals nutzen breite Flächen. Lkw von draußen bekommen in den drei Hamburger Terminals ihre Übergabe nur auf der Landseite und fahren nie durch die Stapel [Q4].
- **BAUEN.md, Abschnitt 4, trägt,** wenn das Lager außer den Gassen auch seinen Übergabeplatz mitbringt und die Gassen eine Fahrtrichtung haben können. Eine gebaute Straße ist dafür nicht nötig.
- **Maße, die man sich merken kann:** 25 bis 30 m Kaistreifen beim kleinen Terminal, rund 60 m beim mittleren, 145 bis 165 m beim automatischen. Gassen 16 m für Reach Stacker, 20 m für Portalhubwagen. Blöcke 110 bis 260 m lang.
- **Das Lager füllt nur ein Drittel bis die Hälfte der Tiefe** (gemessen, Abschnitt 3). Alles andere ist Kai, Fahrweg und Bahn. Wer das Lager bis an den Kai zieht, nimmt den Brücken ihre Zufahrt.
- **Drei Testhäfen** mit allen Koordinaten stehen in Abschnitt 8. Ein Skript hat sie auf Überlappung, Kurvenfahrt und Flächen geprüft.

## 2. Die sechs Terminals

| Größe | Terminal | Lagersystem | Form | Eckdaten |
|---|---|---|---|---|
| klein | [D3T Duisburg](https://www.openstreetmap.org/#map=17/51.4072/6.7388) | schienengebundener Portalkran über Schiff, Lager, Lkw und Zug, dazu 2 Reach Stacker und 2 Leercontainerstapler | schmaler Streifen am Hafenbecken | 6 ha, 8.500 TEU Lager, 2 Krane [Q5] |
| klein | [MCS Westerbroek](https://www.openstreetmap.org/#map=18/53.1782/6.6868) bei Groningen | nur Reach Stacker, am Kai Mobil- und Raupenkran (auf dem Bild gesehen) | **schräges Fünfeck** | rund 3,3 ha (Ableitung aus dem Umriss [Q6]) |
| mittel | [Tollerort Hamburg](https://www.openstreetmap.org/#map=16/53.5325/9.9465) | Portalhubwagen, 4 Lagen | **verwinkelt:** Kai mit Knick, schräg liegende Blöcke dahinter, Bahnhof im Bogen | 70 ha, 4 Liegeplätze, 14 Brücken, 5 Gleise [Q7] |
| mittel | [Bilbao, Containerterminal](https://www.openstreetmap.org/#map=16/43.3440/-3.0400) | Reifenportalkran mit Zugmaschinen | Rechteck, gerade Reihen parallel zum Kai | 43,8 ha Lagerfläche laut Betreiber [Q9, Auszug] |
| groß | [Altenwerder Hamburg](https://www.openstreetmap.org/#map=15/53.5040/9.9310) | 26 automatische Blöcke, autonome Fahrzeuge | Rechteck, Blöcke quer zum Kai | 100 ha, 14 Brücken, 9 Gleise [Q7] |
| groß | [Burchardkai Hamburg](https://www.openstreetmap.org/#map=15/53.5325/9.9180) | 22 automatische Blöcke **und** Felder für Portalhubwagen | **verwinkelt:** mehrere Kaifronten in verschiedenen Winkeln | 140 ha, 10 Liegeplätze, 23 Brücken, 10 Gleise [Q7] |

Die Größe ist nach Fläche und Gerät eingeteilt. Der Fachverband PIANC teilt nach Umschlag ein: klein bis 250.000 TEU im Jahr, mittel bis 750.000, groß darüber [Q10]. Aktuelle Umschlagzahlen für alle sechs wurden nicht gefunden. Tollerort und Bilbao könnten nach dieser Regel auch „groß“ sein.

## 3. Maße

### Vom Wasser zum Tor

Alle Angaben in Metern, gemessen, außer wo eine Quelle steht.

| | D3T | Westerbroek | Tollerort | Bilbao | Altenwerder | Burchardkai |
|---|---|---|---|---|---|---|
| **Kai bis erste Stapelreihe** | 5 | 28 | 60 | 65 | 145 | 165 |
| davon bis zum Blockkopf mit Übergabe | entfällt | entfällt | entfällt | entfällt | 120 | 120 |
| **Spurweite der Brücke** | Kran überspannt alles | keine | 18 | 30 bis 33 | rund 35 | rund 35 |
| **Unter der Brücke** | kein Fahrstreifen am Kai | Kran und Fahrzeug teilen die Fläche | mehrere gestrichelte Spuren | Spuren in Längsrichtung | abgetrennt für Autos und Lieferwagen, AGV weiter hinten | nicht einzeln lesbar |
| **Gasse oder Blockabstand** | keine Gasse, die Container stehen dicht | 14 bis 17 | 20 bis 21 zwischen den Blöcken | 10 bis 11 von Stapel zu Stapel, mit Ladespur und Radstreifen | 14, nur Kranbahn, kein Verkehr | 13, nur Kranbahn |
| **Quergasse** | keine | 10 bis 12 | rund 28 am hinteren Ende | 38 bis 40, darin eine 7 m breite Straße mit Pfeilen | an beiden Enden | an beiden Enden |
| **Blocklänge** | ein durchgehender Streifen, über 300 | 60 bis 100 | 88 bis 113 entlang des Kais, bis 200 tief | 200 bis 220 | 242 | 261 |
| **Blockbreite** | 54 | 10 bis 18 | siehe oben | 17, sechs Reihen | 29, zehn Reihen | 29, zehn Reihen |
| **Übergabe an Lkw** | Streifen neben dem Kran, 16 breit | in der Gasse neben dem Stapel | rund 40 Plätze, 25 lang, Mitte zu Mitte 7,0 | Ladespur im Kran | am Blockkopf, 22 bis 25 lang | am Blockkopf, 65 mit Vorfeld |
| **Luftlinie Tor bis Übergabe** | nicht gemessen | unter 50 | 300 bis 500 | rund 300 bis 1.000, Tor nur vermutet | 200 bis 1.100 | nicht gemessen |

**Vergleich mit der Fachliteratur**

| Maß | Wert | Quelle |
|---|---|---|
| Kante bis wasserseitige Kranschiene | 3 bis 5 m | [Q10] |
| Spuren zwischen den Kranbeinen | drei Spuren 16 m (zwei zum Warten, eine zum Überholen), vier Spuren 20 m | [Q11] |
| Ablage der Lukendeckel hinter der landseitigen Schiene | 15 m | [Q12] |
| Kaistreifen insgesamt | rund 40 bis über 100 m. Rechenbeispiele: 70 bis 73 m [Q13], 82 m [Q11] | |
| Reach Stacker, Arbeitsgasse | 16,3 m | PIANC nach [Q12] |
| Portalhubwagen, Fahrgasse | 20 m Planungswert [Q12], 13,5 m in Thessaloniki gemessen [Q14] | |
| Freiraum am Ende einer Portalhubwagenreihe | 10 m | [Q12] |
| Reifenportalkran, Lkw-Spur im Kran | 4,35 m, dazu 4,20 m Überholspur, beide in einer Richtung | [Q12] |
| Verkehrsspur neben einer Straße im Terminal | mindestens 5 m, unter Brücken und an engen Stellen 7 m | [Q8, Kap. 3 Abs. 55] |
| Größte Blocklänge | Portalhubwagen 126 m, Reach Stacker 220 m, Reifenportalkran 250 m, automatischer Block 255 m | Planungswerte [Q12] |

Die Messungen und die Planungswerte liegen nah beieinander. Die größte Abweichung ist die Tiefe der Felder in Tollerort.

### Anteile der Fläche

Ableitung: ein Schnitt quer zum Kai durch die Mitte des Terminals, die gemessenen Tiefen addiert. Bei Tollerort und Bilbao sind die Quergassen abgezogen (Lager × 0,84 und × 0,85). Gebäude, Tor und Zwickel am Rand fehlen in diesem Schnitt.

| Terminal | Tiefe | Kaistreifen | Stapel | Fahrwege und Übergabe | Bahn |
|---|---|---|---|---|---|
| D3T | 104 m | 5 % | 52 % | 26 % | 17 % |
| Westerbroek | 130 m | 22 % | 42 % | 37 % | keine |
| Tollerort | 369 m bis zum Bahnhof | 16 % | 46 % | 38 % | nicht mitgerechnet |
| Bilbao | 402 m | 16 % | 32 % | 37 % | 15 % |
| Altenwerder | 578 m | 25 % | 42 % | 15 % | 18 % |
| Burchardkai | 695 m | 24 % | 38 % | 28 % | 11 % |

- **Zum Vergleich ein Lehrbuchbeispiel mit 85 ha:** Kaistreifen 15 %, Lagerhof 70 %, alles andere 15 % [Q11]. „Lagerhof“ schließt dort die Gassen und Straßen zwischen den Stapeln ein. Deshalb ist der Wert höher und kein Widerspruch.
- **Der automatische Block spart Fahrwege und kostet Kaistreifen.** In Altenwerder ist der Anteil der Fahrwege halb so groß wie in Tollerort, der Kaistreifen dafür mehr als doppelt so tief.
- **Alles andere** umfasst in dem Beispiel 12,6 ha: 3 ha Abstellplatz für Anhänger, 2 ha Werkstatt, 1,25 ha Büro und Parkplatz, 6,1 ha Containerreparatur, 0,3 ha Durchleuchtung [Q11]. Der Umschlag beträgt dort 2,46 Mio. TEU. Das ergibt rund 12 m² Anhängerplatz je 1.000 TEU im Jahr (Ableitung).

## 4. Verkehr

### Wer wo fährt

| | Reach Stacker | Portalhubwagen | Reifenportalkran | Automatischer Block |
|---|---|---|---|---|
| **Lkw von draußen** | fährt in die Gasse und hält neben dem Stapel. Die Maschinen bedienen Lkw und eigene Fahrzeuge im selben Hof, das „verlangt strenge Kontrolle“ (sinngemäß [Q12]) | bleibt draußen, fährt rückwärts in einen Übergabeplatz [Q4, Q8] | fährt in die Ladespur unter dem Kran und teilt sie mit den Zugmaschinen [Q12, Q15] | bleibt auf der Landseite, fährt rückwärts an den Blockkopf [Q4] |
| **Eigene Fahrzeuge** | Reach Stacker überall | Portalhubwagen überall zwischen Kai, Feld und Übergabe | Zugmaschinen, Kai und Ladespur | autonome Fahrzeuge nur auf der Wasserseite, eingezäunt [Q8, Kap. 6 Abs. 86] |
| **Richtung** | frei, soweit Platz ist | Straßen in beide Richtungen, die Reihen beliebig | Spuren als Einbahn geplant [Q12] | Lkw in Altenwerder im Einbahnring, am Burchardkai in beide Richtungen [Q4] |
| **Farbe am Boden** | in Westerbroek kaum etwas (gemessen) | gestrichelte Spuren am Kai, gelb schraffierte Marken hinter jedem Übergabeplatz | Pfeile, Mittellinie, gelbe Felder zum Drehen der Kranräder | gestrichelte Linien auf der Wendefläche, Fahrspuren vor den Blöcken |

### Einbahn oder beide Richtungen

- **Empfohlen ist Einbahn.** Die Internationale Arbeitsorganisation (ILO) schreibt das für Straßen im Hafen und für Wege im Lager vor, „soweit praktisch möglich“ (sinngemäß [Q8, Kap. 3 Abs. 60 und 274]). Wo es nicht geht, sollen die Richtungen getrennt sein.
- **Altenwerder hält sich daran:** ein Ring vor den 26 Blöcken, getrennt durch acht lange Mittelinseln [Q4].
- **Burchardkai nicht:** Vor den Blöcken liegt eine breite Fläche mit Verkehr in beiden Richtungen. Am Ende sitzt ein kleiner Kreisel zum Wenden. Der Plan zeigt zusätzlich einen Weg entlang der Kaikante, sagt aber nicht, wer ihn benutzt [Q4].
- **Rijeka** gibt Lkw mit Reifenportalkran feste Richtungen vor. Gegen die Richtung darf nur, wer zwei 20-Fuß-Container hat und sich für den zweiten umdrehen muss [Q16].

### Wenden, Überholen, Warten

- **Wenden:** durch Umfahren, nicht auf der Stelle. In Altenwerder geschieht es in den Lücken zwischen den Mittelinseln, etwa alle 130 bis 150 m (gemessen und [Q4]). Ein eigener Platz zum Umdrehen eines Containers liegt dort am Ende des Rings [Q4].
- **Überholen** ist je nach Terminal verschieden geregelt. Im Kölner Terminal gilt es überall als verboten [Q17], in Bremerhaven darf man fahrende Portalhubwagen nicht überholen [Q18]. Unter Brücken ist dagegen eine eigene Überholspur üblich [Q11], und neben der Ladespur am Reifenportalkran ebenfalls [Q12, Q19].
- **Von Hand gefahrene Fahrzeuge überholen und kürzen ab, wo sie können.** Selbstfahrende tun das nicht und bilden deshalb eher Schlangen [Q15].
- **Warten:** nie auf dem Übergabeplatz und nie auf der Kranbahn [Q8, Kap. 6 Abs. 93 und 103]. Der Burchardkai hat dafür eine große Fläche mit schrägen Stellplätzen vor dem Tor [Q4]. In Tollerort liegen zwischen Tor und Übergabe rund 50 m tiefe Spuren zum Aufstellen (gemessen).
- **Tempo:** 10 km/h in Köln und Rijeka [Q16, Q17], 30 km/h in Bremerhaven [Q18].
- **Vorfahrt** haben Züge und Umschlaggeräte [Q16, Q17, Q18].

### Was der Fahrer beim Umladen macht

| Lagersystem | Ablauf |
|---|---|
| Portalhubwagen | Lkw setzt rückwärts ein, der Fahrer steigt aus und stellt sich auf eine markierte Fläche vor dem Führerhaus. Der Portalhubwagen kommt von hinten und fährt nach hinten wieder weg [Q8, Kap. 6 Abs. 95, 99, 100] |
| Reifenportalkran | Lkw hält in der Spur neben dem Stapel, der Fahrer bleibt sitzen [Q8, Kap. 6 Abs. 104] |
| Automatischer Block | Lkw setzt rückwärts an den Blockkopf, der Fahrer steigt aus und meldet sich an einer Säule. Der Kran wird aus der Ferne gesteuert [Q4] |

Für das Spiel ist das sichtbar: Bei Portalhubwagen und Block steht ein Mensch neben dem Lkw, beim Reifenportalkran nicht.

## 5. Leons Aussage geprüft

> „Innerhalb eines Terminals fahren Fahrzeuge weitgehend frei über die Fläche. Eine Zugmaschine hält dort, wo umgeladen wird, ohne gebaute Bucht.“

| Lagersystem | Freie Fahrt | Halten ohne gebaute Bucht | Beleg |
|---|---|---|---|
| **Reach Stacker** | **bestätigt** | **bestätigt** | Westerbroek: Lkw stehen in der 16 m breiten Gasse neben dem Stapel, keine Spur und keine Bucht zu sehen (gemessen). PIANC: Reach Stacker arbeiten auch in unregelmäßig geformten Lagern und überall, wo der Boden trägt (nach [Q12]) |
| **Portalhubwagen** | **teilweise.** Für die Portalhubwagen ja, für Lkw nein | **teilweise.** Unter der Brücke ja, am Lager nein | Portalhubwagen können überall im Lager eingesetzt werden [Q12]. Lkw sollen aus dem Lager herausgehalten werden und bekommen markierte Plätze, Mitte zu Mitte mindestens 6 m [Q8, Kap. 3 Abs. 276, 289]. So auch in Tollerort [Q4] |
| **Reifenportalkran mit Zugmaschine** | **falsch** für die Lagerreihen, **teilweise** auf Kai und Quergassen | **bestätigt** | Ladespur 4,35 m und Überholspur 4,20 m in fester Richtung [Q12]. Drei Spuren zwischen den Stapeln, Zugmaschine wechselt kurz vor dem Ziel in die Ladespur [Q15]. Stehen darf sie an jeder Stelle der Reihe |
| **Portalkran am Binnenkai** | **falsch** | **bestätigt** | D3T: Lkw fahren nur auf dem Streifen neben dem Stapel und halten unter dem Kran (gemessen). Schweizer Terminals: auffahren mit 4 m Abstand zum Vordermann [Q20] |
| **Automatischer Block mit autonomen Fahrzeugen** | **teilweise.** Die Wendefläche ist offen und ohne Bordstein, aber ein Rechner führt jedes Fahrzeug | **falsch** am Lager, **bestätigt** unter der Brücke | Eingezäunte Fläche [Q8, Kap. 6 Abs. 86], Übergabespuren zwischen den Kranbahnen an beiden Blockköpfen (gemessen, [Q4]) |

Zusammengefasst ist der zweite Teil der Aussage der stärkere. Eine Bucht im Sinn einer Ausbuchtung an einer Straße wurde in keinem der sechs Terminals gesehen. Feste Übergabeplätze gibt es bei zwei von fünf Systemen, und sie sind Teil des Lagers.

**Gegenstimme:** Zwei Terminalordnungen verbieten jedes Verlassen der markierten Wege. In Bremerhaven dürfen Fremde nur auf den weiß markierten Straßen fahren [Q18], in Rijeka ebenso [Q16]. Das gilt für fremde Fahrzeuge. Für die eigenen Geräte steht dort nichts dergleichen. R22, Abschnitt 9, schreibt „Echte Fahrer kreuzen nicht frei über die Fläche“. Das trifft für große Seeterminals zu, für Westerbroek nicht.

### Trägt BAUEN.md, Abschnitt 4?

| Satz in BAUEN.md | Urteil |
|---|---|
| Gepflasterte Fläche ohne Straßen, keine sichtbaren Fahrwege | **trägt.** Bordsteine wurden nur an Mittelinseln gesehen, zum Beispiel in Altenwerder. Sichtbar ist sonst nur Farbe |
| Fahrzeuge fahren frei um alles herum | **trägt für Reach Stacker und Portalhubwagen.** Für Zugmaschinen und Lkw im Reifenportalkran-Lager braucht es Spuren mit Richtung |
| Containerlager bringt seine Gassen mit | **trägt und sollte erweitert werden:** Gasse, Richtung und Übergabe gehören zusammen |
| Gehalten wird, wo umgeladen wird, keine gebauten Haltebuchten | **trägt.** Bei Portalhubwagen und Blocklager liegt der Halt auf einem festen Platz des Lagers |
| Zu wenig Platz ist erlaubt, dann staut es sich | **trägt,** Stau entsteht in echt an denselben Stellen (Abschnitt 6) |

`💬 Vorschlag:` Vier Ergänzungen, ohne Leons Grundsatz zu ändern:

1. **Das Lager bringt seine Übergabe mit.** Reach Stacker: keine, der Lkw hält in der Gasse. Reifenportalkran: Ladespur im Kran. Portalhubwagen: eine Reihe Übergabeplätze, die der Spieler an eine Seite des Lagers setzt oder getrennt baut. Blocklager: Plätze an beiden Köpfen.
2. **Gassen bekommen eine Richtung,** die der Spieler umschalten kann: beide, hin, her. Ein Pfeil auf dem Boden zeigt sie.
3. **Eine Regel für Lkw von draußen:** Sie fahren nie durch ein Portalhubwagenfeld und nie auf die AGV-Fläche. Alles andere dürfen sie frei.
4. **Keine Automatik darüber hinaus.** Tor, Wartefläche und Mittelinseln setzt der Spieler.

Punkt 1 ist der einzige, ohne den ein großes Terminal falsch aussieht.

## 6. Typische Planungsfehler

| Fehler | Woran man ihn im Betrieb merkt | Beleg |
|---|---|---|
| **Kaistreifen zu schmal** | Containerbrücken warten, weil Fahrzeuge nicht aneinander vorbeikommen. Lukendeckel liegen im Weg | Lehrbuchbeispiel: ein Stückgutkai mit 25 m ist zu schmal für regelmäßigen Containerverkehr [Q10] |
| **Zu wenige Quergassen** | Lange Rundfahrten, mehr Fahrzeuge für dieselbe Leistung | Thessaloniki, Rechnung: zwei statt einer Gasse verkürzt die Umlaufzeit eines Portalhubwagens um 8 bis 38 %, je nach Liegeplatz. Jede Gasse kostet drei Reihen, dort 60 Stellplätze [Q14] |
| **Gasse an der falschen Stelle** | Fahrzeuge fahren erst vom Ziel weg | Am besten liegt die Gasse in der Mitte, mehrere teilen das Lager in gleiche Teile [Q14] |
| **Blöcke zu kurz** | Kran wechselt ständig den Block und versperrt dabei die Straße, mindestens 15 Minuten je Wechsel [Q19] | Höchste Leistung bei 56 bis 72 Stellplätzen zu 20 Fuß [Q19], also rund 360 bis 460 m (Ableitung: × 6,45 m). Simulation eines Umladehafens, das ist länger als üblich |
| **Blöcke zu lang** | Lange Umwege um den Block | dieselbe Studie: Leistung sinkt jenseits davon wieder [Q19] |
| **Viele Spuren münden in eine** | Stau an immer derselben Ecke am Kai | Simulation: vier Spuren unter den Brücken laufen zu einer zusammen, dort steht es. Weitere Stellen sind der Halt unter jeder Brücke, die Ladespur und die Kreuzung am Reihenende [Q15] |
| **Zu viele Fahrzeuge** | Langsamer statt schneller | Simulation mit autonomen Zugmaschinen, Überholen war dort ausgeschlossen: 32 für vier Brücken waren ein guter Wert. 36 brachten kaum mehr Leistung, nur längere Umläufe [Q15] |
| **Lkw und eigene Fahrzeuge in denselben Reihen** | Brücken werden langsamer, wenn draußen viel los ist | [Q15]. PIANC verlangt dafür gute Verkehrsregelung [Q12] |
| **Übergabeplätze als Parkplatz** | Alle Plätze voll, obwohl kaum umgeladen wird | ILO verbietet es und verlangt eigene Warteflächen [Q8, Kap. 6 Abs. 93] |
| **Zu enge Kurven** | Anhänger schneidet die Ecke, Fahrzeuge rangieren | Die irische Arbeitsschutzbehörde nennt fehlenden Rangierplatz und enge Kurven als Unfallursachen [Q21]. Maße dazu in Abschnitt 7 |
| **Falsches Gerät für die Form** | Zwickel bleiben leer | Reifenportalkrane passen nur auf große rechteckige Flächen. Portalhubwagen und Reach Stacker kommen mit unregelmäßigen zurecht (PIANC nach [Q12]) |

**Fürs Spiel brauchbar** sind vor allem die ersten sechs, weil man sie sieht. Sie passen zu BAUEN.md: Der Spieler darf zu eng bauen, sieht den Stau und findet die Stelle selbst.

## 7. Faustregeln

| Was | Maß | Herkunft |
|---|---|---|
| Kaistreifen mit Mobilkran | 25 bis 30 m | gemessen, [Q10]: mindestens 25, besser 30 m |
| Kaistreifen mit Containerbrücke, bis zum Stapel | 60 bis 80 m | gemessen, [Q11, Q13] |
| Kaistreifen mit autonomen Fahrzeugen, bis zum Blockkopf | 120 m, bis zum Stapel 145 m | gemessen |
| Spur unter der Brücke | rund 5 m je Spur, drei Spuren 16 m | [Q11] |
| Gasse für Reach Stacker, 40 Fuß | 16 m. Technisch gehen 14 m | [Q12]. R19, Abschnitt 5 |
| dieselbe Gasse, wenn ein Lkw stehen bleibt und andere vorbeifahren | 19 bis 20 m | Ableitung: 15,5 m zum Drehen + 2,55 m Lkw + Abstand |
| Gasse für Portalhubwagen, zwei begegnen sich | 20 m. Nur in eine Richtung 13,5 bis 15 m | [Q12, Q14], Ableitung |
| Reihenabstand Portalhubwagen | 4 m | [Q12], gemessen 4,2 m |
| Reifenportalkran, ein Block mit allem | 28 bis 30 m tief, sechs Reihen | gemessen 28 m, Ableitung aus [Q12]: 29,7 m |
| Quergasse, aus der ein Sattelzug in eine 4,65-m-Spur biegt | 20 m. Bei 6-m-Spur 15 m | Ableitung, Schleppkurve |
| dieselbe Quergasse für eine Zugmaschine mit Anhänger | 16 m | Ableitung, Schleppkurve |
| Quergasse, in der auch Kran und Gegenverkehr Platz haben | 25 bis 40 m | gemessen in Bilbao |
| Blocktiefe bei Reach Stackern | 3 Reihen von einer Seite, 4 von zwei | R19, Abschnitt 4.2 (Tragkraft: 45, 31 und 16 t in Reihe 1 bis 3), [Q12] |
| Blocklänge | Portalhubwagen 110 bis 125 m, Reifenportalkran 180 bis 250 m, automatisch 250 m | [Q12], gemessen |
| Automatischer Block, Abstand Mitte zu Mitte | 42 m, zehn Reihen | gemessen |
| Übergabeplatz Portalhubwagen | 25 m lang, 7 m Mitte zu Mitte, davor 35 m, dahinter 28 m frei | gemessen. Mindestens 6 m [Q8] |
| Übergabe am Blockkopf | 25 m auf der Wasserseite, 35 m auf der Landseite | gemessen, [Q12] |
| Abstand fester Dinge zur Fahrspur | 0,9 m | [Q8, Kap. 3 Abs. 59] |
| Anteil Stapel an der Tiefe | ein Drittel bis die Hälfte | gemessen |
| Abstellfläche für Anhänger | 12 m² je 1.000 TEU im Jahr | Ableitung aus [Q11] |
| Dauer am Tor je Lkw | 2 Minuten hinein, 1 Minute hinaus | [Q11] |

Schleppkurven gerechnet mit Außenradien aus R19, Abschnitt 4.1: Portalhubwagen 9,6 m, autonomes Fahrzeug 11,35 m. Reach Stacker mit 40-Fuß-Container davor 10,3 m, Zugmaschine 6,6 m (Ableitung). Für den Sattelzug sind 12,5 m angenommen, etwa der kleinste Kreisverkehr aus R13, Abschnitt 5 (26 m Durchmesser).

## 8. Drei Grundrisse als Testhafen

`💬 Vorschlag:` Alle drei sind frei erfunden und keine Kopie eines echten Terminals. Die Maße stammen aus den Abschnitten 3 und 7.

**So liest man sie:** x läuft am Kai entlang, y vom Wasser ins Land, der Nullpunkt liegt an der Kaikante. „x 22 bis 202,6“ sind die beiden Kanten eines Rechtecks. In den Skizzen steht links der y-Wert, `.` ist freie Fläche, `k` der Kaistreifen, `~` Wasser. Jedes Zeichen steht für die Mitte seines Feldes, die Tabelle ist genauer.

### Testhafen A: klein, Reach Stacker, schräger Rand

**Umriss:** (0, 0), (240, 0), (191,54, 126), (0, 126). 2,72 ha. Tor oben links.

| Teil | x | y | Inhalt |
|---|---|---|---|
| Kaistreifen | 0 bis Rand | 0 bis 28 | ein Mobilkran, frei beweglich |
| Block A | 22 bis 202,6 | 28 bis 39,2 | 14 Buchten zu 40 Fuß, 4 Reihen |
| Gasse | | 39,2 bis 55,5 | 16,3 m |
| Block B | 22 bis 189,7 | 55,5 bis 66,7 | 13 Buchten, 4 Reihen |
| Gasse | | 66,7 bis 83 | 16,3 m |
| Block C | 22 bis 176,8 | 83 bis 94,2 | 12 Buchten, 4 Reihen |
| Gasse | | 94,2 bis 110,5 | 16,3 m |
| Block D | 60 bis 137,4 | 110,5 bis 118,9 | 6 Buchten, 3 Reihen, nur von unten bedient |
| Torhaus | 8 bis 10,5 | 108 bis 120 | links Einfahrt, rechts Ausfahrt |
| Büro | 24 bis 36 | 111 bis 125 | |
| Werkstatt | 38 bis 54 | 111 bis 125 | Platz für einen Reach Stacker |
| Abstellfläche Lkw | 142 bis 178 | 110,5 bis 118,5 | zwei Lkw hintereinander, zweimal nebeneinander |

Eine Bucht misst 12,9 m, eine Reihe 2,8 m. Westliche Durchfahrt 22 m, östliche zwischen Block und schrägem Rand 22 bis 27 m. 348 Stellplätze (TEU), bei drei Lagen und 70 % Füllung rund 730 TEU Bestand.

```text
  124 .....oo.WWW...........................
  118 .....oo.WWW.DDDDDDDDDDDDDDD.PPPPPPPP...
  113 .....oo.WWW.DDDDDDDDDDDDDDD.PPPPPPPP...
  107 ........................................
  102 ........................................
   96 .........................................
   91 ....CCCCCCCCCCCCCCCCCCCCCCCCCCCCCCC......
   85 ....CCCCCCCCCCCCCCCCCCCCCCCCCCCCCCC......
   80 ..........................................
   74 ..........................................
   69 ...........................................
   63 ....BBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBB.....
   58 ....BBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBB......
   52 ............................................
   47 ............................................
   41 .............................................
   36 ....AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA....
   30 ....AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA.....
   25 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk
   19 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk.
   14 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk.
    8 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk.
    3 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk..
```

`A` bis `D` Blöcke, `o` Büro, `W` Werkstatt, `P` Abstellfläche.

**Verkehr:** Lkw fahren am Westrand nach Süden, in eine Gasse, um das schräge Ende und durch die nächste Gasse zurück. Der Kai gehört Kran und Reach Stacker. **Eingebauter Engpass:** Solange in einer Gasse umgeladen wird, kommt niemand vorbei (16,3 m statt 19 bis 20 m).

### Testhafen B: mittel, Reifenportalkran und Zugmaschinen

**Umriss:** Rechteck 450 × 330 m, 14,85 ha. Tor oben, rechts der Mitte.

**Kaistreifen,** y 0 bis 65: Kranschienen bei y 3,5 und 33,5, dazwischen vier Spuren (y 8 bis 28). Lukendeckel y 34 bis 49. Zwei Fahrspuren y 50 bis 63.

**Lager:** sechs Blockpaare, Nummer k = 0 bis 5, Unterkante y₀ = 65 + 30 k. Westblock x 25 bis 205,6, Ostblock x 243,6 bis 424,2. Aufbau jedes Blocks von unten nach oben:

| Streifen | y ab y₀ | Breite |
|---|---|---|
| Radstreifen des Krans | 0 bis 1,9 | 1,9 m |
| Stapel, sechs Reihen, 28 TEU lang | 2,2 bis 18,94 | 16,74 m |
| Ladespur | 18,94 bis 23,6 | 4,66 m |
| Radstreifen des Krans | 23,6 bis 25,5 | 1,9 m |
| Überholspur | 25,5 bis 30 | 4,5 m |

Der Kran hat damit 23,6 m Spurweite, eine Größe aus R19, Abschnitt 4. Ladespur und Überholspur eines Blocks laufen in dieselbe Richtung, der nächste Block umgekehrt. In den Quergassen (West und Ost 25 m, Mitte 38 m) fährt man in beide Richtungen, und die Krane wechseln dort den Block.

| Übrige Teile | x | y |
|---|---|---|
| Rückwärtige Straße, beide Richtungen | 0 bis 450 | 245 bis 265 |
| Büro | 25 bis 65 | 285 bis 305 |
| Werkstatt | 80 bis 130 | 280 bis 305 |
| Anhänger und Abstellen | 150 bis 290 | 272 bis 322 |
| Tor, zwei Spuren hinein, eine hinaus, eine Reserve | 330 bis 360 | 292 bis 298 |
| Warteplatz für Lkw | 375 bis 435 | 272 bis 310 |

2.016 Stellplätze (TEU), bei vier Lagen und 70 % rund 5.600 TEU Bestand, bei sieben Tagen Liegezeit rund 290.000 TEU im Jahr (Ableitung). Torspuren: 290.000 TEU ÷ 1,6 TEU je Container × 60 % Lkw ÷ 300 Tage × 12 % in der Spitzenstunde ergibt rund 45 Lkw je Stunde, bei 2 Minuten also zwei Einfahrspuren. Die Anteile 60 % und 12 % sind angenommen.

```text
  325 ...........................................................................
  315 .........................PPPPPPPPPPPPPPPPPPPPPPP...........................
  305 ....ooooooo..WWWWWWWWW...PPPPPPPPPPPPPPPPPPPPPPP..............LLLLLLLLLLL..
  295 ....ooooooo..WWWWWWWWW...PPPPPPPPPPPPPPPPPPPPPPP.......TTTTT..LLLLLLLLLLL..
  285 .............WWWWWWWWW...PPPPPPPPPPPPPPPPPPPPPPP..............LLLLLLLLLLL..
  275 .........................PPPPPPPPPPPPPPPPPPPPPPP..............LLLLLLLLLLL..
  265 ...........................................................................
  255 ...........................................................................
  245 ...........................................................................
  235 ...........................................................................
  225 ....666666666666666666666666666666.......666666666666666666666666666666....
  215 ...........................................................................
  205 ...........................................................................
  195 ....555555555555555555555555555555.......555555555555555555555555555555....
  185 ...........................................................................
  175 ...........................................................................
  165 ....444444444444444444444444444444.......444444444444444444444444444444....
  155 ...........................................................................
  145 ...........................................................................
  135 ....333333333333333333333333333333.......333333333333333333333333333333....
  125 ...........................................................................
  115 ...........................................................................
  105 ....222222222222222222222222222222.......222222222222222222222222222222....
   95 ...........................................................................
   85 ...........................................................................
   75 ....111111111111111111111111111111.......111111111111111111111111111111....
   65 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk
   55 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk
   45 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk
   35 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk
   25 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk
   15 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk
    5 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk
```

`1` bis `6` Stapel, `o` Büro, `W` Werkstatt, `P` Anhänger, `T` Tor, `L` Warteplatz. Der Raum dazwischen sind Ladespur, Radstreifen und Überholspur.

**Verkehr:** Lkw vom Tor in die Ostgasse, durch eine Ladespur, zurück über die Westgasse. Zugmaschinen fahren vom Kai in denselben Ring, nur von der anderen Seite. **Eingebauter Engpass:** Lkw und Zugmaschinen treffen sich in der Ladespur, und bei einem einzigen Kran je Reihe wartet eine Seite.

### Testhafen C: groß, automatische Blöcke und Portalhubwagen, Kai mit Knick

**Umriss:** (0, 0), (540, 0), (825,3, −92,7), (927,3, 221,1), (880, 550), (0, 550). 50,9 ha. Der Kai knickt bei x = 540 um 18 Grad zum Wasser ab, und zwischen beiden Teilen öffnet sich ein Keil.

**Westteil, zwölf automatische Blöcke,** i = 0 bis 11, linke Kante xᵢ = 18 + 42 i:

| Teil | x ab xᵢ | y |
|---|---|---|
| Kranbahnen | 2 bis 4,5 und 37,5 bis 40 | 120 bis 436 |
| Übergabe an autonome Fahrzeuge | 6,5 bis 35,5 | 120 bis 144,8 |
| Stapel, zehn Reihen, 38 TEU lang | 6,5 bis 35,5 | 145 bis 399,6 |
| Übergabe an Lkw, vier bis fünf Plätze | 6,5 bis 35,5 | 399,8 bis 434,8 |

- **Fahrfläche der autonomen Fahrzeuge:** x 0 bis 538, y 0 bis 120. Ein Zaun steht bei x 539 bis 539,8 von y 2 bis 436.
- **Lkw-Ring:** ostwärts y 441 bis 462, westwärts y 471 bis 485. Vier Mittelinseln y 463 bis 470, x 35 + 126 k bis 131 + 126 k, k = 0 bis 3. Dazwischen 30 m breite Lücken zum Wenden.
- **Bahnhof:** x 0 bis 540, y 488 bis 533.

**Ostteil, Portalhubwagen,** eigenes Achsenkreuz x′, y′ mit Nullpunkt (540, 0), um 18 Grad im Uhrzeigersinn gedreht:

| Teil | x′ | y′ |
|---|---|---|
| Kaistreifen | 0 bis 300 | 0 bis 60 |
| Feld 1, neun Buchten zu 40 Fuß, 36 Reihen im Abstand 3,94 m, Reihen parallel zum Kai | 20 bis 135,2 | 60 bis 201,84 |
| Feld 2, ebenso | 155,2 bis 270,4 | 60 bis 201,84 |
| Übergabe an Lkw, 30 Plätze zu 7 m | 45 bis 255 | 230 bis 255 |
| Vorfeld für Lkw | 0 bis 300 | 255 bis 295 |

Umrechnen: x = 540 + 0,9511 x′ + 0,3090 y′ und y = −0,3090 x′ + 0,9511 y′.

**Gemeinsam:** Tor x 760 bis 766, y 438 bis 480, neun Spuren (sechs hinein, drei hinaus). Vorstau x 800 bis 860, y 436 bis 482. Büro x 640 bis 720, y 500 bis 520. Werkstatt x 740 bis 800, y 500 bis 530.

5.856 Stellplätze (TEU). Bestand rund 19.400 TEU in den Blöcken (fünf Lagen, 85 %) und 2.700 TEU in den Portalfeldern (drei Lagen, 70 %). Bei sieben Tagen Liegezeit rund 1,15 Mio. TEU im Jahr (Ableitung).

```text
  549 ....................................................................................
  531 ===================================================.................................
  513 ===================================================..........oooooooo.WWWWWW........
  495 ===================================================..................................
  477 ........................................................................T...LLLLLL...
  459 ........................................................................T...LLLLLL...
  441 ........................................................................T...LLLLLL...
  423 ..lll|lll|lll|lll|lll|lll|lll|lll|lll|lll|lll|lll|....................................
  405 ..lll|lll|lll|lll|lll|lll|lll|lll|lll|lll|lll|lll|....................................
  387 ..###|###|###|###|###|###|###|###|###|###|###|###|....................................
  369 ..###|###|###|###|###|###|###|###|###|###|###|###|....................................
  351 ..###|###|###|###|###|###|###|###|###|###|###|###|.....................................
  333 ..###|###|###|###|###|###|###|###|###|###|###|###|.....................................
  315 ..###|###|###|###|###|###|###|###|###|###|###|###|.....................................
  297 ..###|###|###|###|###|###|###|###|###|###|###|###|.....................................
  279 ..###|###|###|###|###|###|###|###|###|###|###|###|......................................
  261 ..###|###|###|###|###|###|###|###|###|###|###|###|......................................
  243 ..###|###|###|###|###|###|###|###|###|###|###|###|......................................
  225 ..###|###|###|###|###|###|###|###|###|###|###|###|.............l........................
  207 ..###|###|###|###|###|###|###|###|###|###|###|###|............lllllll...................
  189 ..###|###|###|###|###|###|###|###|###|###|###|###|.................llllllll............
  171 ..###|###|###|###|###|###|###|###|###|###|###|###|.........SSSSS........llllllll.......
  153 ..###|###|###|###|###|###|###|###|###|###|###|###|........SSSSSSSSSSS........lllll....
  135 ..uuu|uuu|uuu|uuu|uuu|uuu|uuu|uuu|uuu|uuu|uuu|uuu|........SSSSSSSSSSS..SSS............
  117 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk......SSSSSSSSSSSS..SSSSSSSS......
   99 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk.....SSSSSSSSSSSS..SSSSSSSSSSSS...
   81 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk.....SSSSSSSSSSS..SSSSSSSSSSSS...
   63 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk....SSSSSSSSSSSS..SSSSSSSSSSS...
   45 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk..kkkkSSSSSSSSS..SSSSSSSSSSSS...
   27 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk.kkkkkkkkkkSSSS..SSSSSSSSSSS...
    9 kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk.kkkkkkkkkkkkkkkSSSSSSSSSSSS...
   -9 ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~kkkkkkkkkkkkkkkkkkkSSSSS...
  -27 ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~kkkkkkkkkkkkkkkkkkk...
  -45 ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~kkkkkkkkkkkkkkk
  -63 ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~kkkkkkkkkk
  -81 ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~kkkk
  -99 ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
```

`#` Stapel mit Kranbahn `|`, `u` Übergabe an autonome Fahrzeuge, `l` Übergabe an Lkw, `S` Portalhubwagenfeld, `=` Bahnhof, `T` Tor, `L` Vorstau, `o` Büro, `W` Werkstatt. Mittelinseln und Zaun sind schmaler als ein Zeichen.

**Verkehr:** Lkw fahren vom Tor auf der Nordseite des Rings nach Westen, wenden durch eine Lücke, kommen vor den Blöcken nach Osten und setzen rückwärts ein. Für die Portalhubwagen biegen sie gleich hinter dem Tor nach Süden ab. **Eingebauter Engpass:** Vor dem Tor treffen beide Ströme aufeinander.

### Was das Skript geprüft hat

Das Skript liegt nicht im Repo. Es kennt jedes Teil als Fläche und jedes Fahrzeug als Rechteck, Sattelzug und Zugmaschine mit nachlaufendem Anhänger. Es fährt einen Weg in Schritten von 0,4 m ab und prüft jede Lage gegen alle festen Teile und den Umriss.

| Prüfung | A | B | C |
|---|---|---|---|
| Teile, geprüfte Paare auf Überlappung | 9, 36 | 42, 861 | 75, 2.775 |
| Überlappungen, Teile außerhalb des Umrisses | keine | keine | keine |
| Abgefahrene Wege | 5 | 4 | 11 |
| Zusammenstöße mit festen Teilen | keine | keine | keine |
| Kleinster freier Abstand unterwegs | 0,5 m (Reach Stacker dreht) | 0,25 m (Einbiegen in Ladespur und Überholspur) | 0,5 m (autonomes Fahrzeug im Blockkopf) |
| **Kaistreifen** | 23,6 % | 19,7 % | 16,2 % |
| **Stapel** | 23,1 % | 24,4 % | 23,8 % |
| **Kranbahnen und Übergabe** | 0 | 5,5 % | 8,8 % |
| **Bahn** | 0 | 0 | 4,8 % |
| **Gebäude, Tor, Abstellen, Inseln** | 2,6 % | 7,8 % | 1,9 % |
| **Freie Fahrfläche und Rest** | 50,7 % | 42,6 % | 44,5 % |

- **Die Stapel belegen in allen drei nur rund ein Viertel.** Das ist weniger als in den gemessenen Schnitten, weil hier auch Ränder, Tor und Zwickel zählen und der Schnitt immer durch die Blöcke ging.
- **Gegenprobe des Skripts:** Ein absichtlich falscher Plan mit überlappendem und herausragendem Block wurde an allen drei Stellen als Fehler gemeldet.
- **Nicht geprüft:** Fahrzeuge gegeneinander, Krane in Bewegung, Schwenkbereiche in der Höhe, Weichen und Bögen des Bahnhofs, Stau. Testhafen B ist in den Ladespuren so knapp, dass ein Spiel mit einfacher Kollision dort hängen bleiben kann. Dann hilft eine 5 m breite Ladespur.

## 9. Fürs Spiel

`💬 Vorschlag:`

**Lagersystem wählt alles**

| Lager | Mindestbreite Gasse | Übergabe | Richtung | Passt in schräge Flächen |
|---|---|---|---|---|
| Reach Stacker | 16 m | keine, Halt in der Gasse | frei | ja |
| Portalhubwagen | 20 m um das Feld, im Feld 4 m Reihenabstand | Plätze 25 × 7 m, vom Spieler gesetzt | frei | ja, Rand gestuft |
| Reifenportalkran | Block 30 m tief mit allem | Ladespur im Block | umschaltbar | nein, nur Rechteck |
| Blocklager | Block 42 m breit mit allem | an beiden Köpfen | keine im Block | nein, nur Rechteck |

- **Was der Spieler sieht:** Bei Reach Stackern stehen Lkw kreuz und quer in der Gasse. Bei Portalhubwagen steht eine Reihe Lkw ordentlich nebeneinander, und die Fahrer stehen davor. Beim Reifenportalkran schieben sich Lkw in einer Schlange unter den Kran. Beim Blocklager ist auf der Wasserseite kein Mensch.
- **Schräge Ränder:** Tollerort füllt sie mit gestuften Reihen und gedrehten Blöcken, Zwickel werden Abstellfläche (gemessen, [Q4]). Das passt zu R21, Regel 9: Muster auflegen und abschneiden, was nicht passt.
- **Die ersten beiden Aufgaben für Auftrag B:** Testhafen A mit freier Fahrt, dann Testhafen B mit Richtung. Hält A und scheitert B, liegt es an den Spuren und nicht an der freien Fahrt.
- **Farbe:** die gelb schraffierten Marken hinter Übergabeplätzen und die Drehfelder für Kranräder sind kleine Zeichen, an denen Kenner ein echtes Terminal erkennen.

**Widersprüche und Abgleich**

| Dokument | Punkt | Vorschlag |
|---|---|---|
| [BAUEN.md](../BAUEN.md), Abschnitt 4 | kennt nur Gassen, keine Übergabe | Übergabe als Teil des Lagers aufnehmen (Abschnitt 5) |
| [KONZEPT.md](../KONZEPT.md), „Halten neben der Fahrspur“ | „Lagerstraßen bekommen Haltebuchten oder eine zweite Spur“ | widerspricht BAUEN.md. Die zweite Spur ist belegt (Überholspur am Reifenportalkran), eine Haltebucht nicht. Satz auf die zweite Spur kürzen |
| [R21](R21-baumodus.md), Abschnitt 4 | Reach-Stacker-Gasse 14 m | 14 m ist das technische Mindestmaß aus R19, 16 m der Planungswert. 16 m als Startwert, 14 m als unterste Grenze |
| [R21](R21-baumodus.md), Abschnitt 4 | Block höchstens drei Reihen | gilt von einer Seite. Mit Gassen auf beiden Seiten gehen vier Reihen |
| [R22](R22-strassen.md), Abschnitt 9 | Fahrer kreuzen nicht frei | gilt für große Seeterminals, nicht für kleine mit Reach Stackern |
| [R22](R22-strassen.md), Abschnitt 9 | „Fahrspur malen“ als Werkzeug | ergänzt sich mit der Richtung der Gassen: Im Lager gehört der Pfeil zum Lager, außerhalb malt der Spieler ihn selbst |
| [R23](R23-baukatalog.md), Abschnitte 4.4 und 12 | 30 m Spur und bis 22 m Rückausleger gegen echte Grundrisse prüfen | **passt:** 3,5 m bis zur Schiene + 30 + 22 = 55,5 m, gemessen sind 60 bis 65 m bis zum Stapel. Nur die kleine Brücke ist knapp: 10 m Rückausleger reichen nicht über die 15 m Ablage für Lukendeckel [Q12]. Dort 15 m nehmen oder die Deckel zwischen den Kranbeinen ablegen |
| [R15](R15-haefen-und-kartendaten.md) | Tollerort 40 ha | die HHLA nennt heute 0,7 km² [Q7], nach Erweiterung in zugeschüttete Hafenbecken |

## 10. Nicht gefunden, unsicher, Gegenprobe

### Nicht gefunden

- **Vermaßte Lagepläne** der sechs Terminals. Alle Maße sind deshalb selbst abgelesen.
- **Betreiberangaben zu Westerbroek:** Fläche, Umschlag und Gerät. Das Gerät stammt nur vom Bild.
- **Aktueller Umschlag je Terminal,** für alle sechs in vergleichbarer Form.
- **Weg zum Tor** bei D3T und Burchardkai. Für Bilbao ist das Tor nur vermutet.
- **Fahrwege der Zugmaschinen in Bilbao:** Richtungspfeile sind zu sehen, eine Verkehrsordnung wurde nicht gefunden.
- **Verkehrsregeln von ECT Rotterdam:** Die Datei ist nicht mehr abrufbar, auch das Archiv antwortete mehrfach mit einer Sperre.
- **PIANC-Bericht 135** ist kostenpflichtig. Seine Werte stammen hier aus einer Masterarbeit, die sie wiedergibt [Q12].
- **Statistik zu Planungsfehlern:** Die Tabelle in Abschnitt 6 beruht auf Lehrbüchern, Regeln und Simulationen und sagt nichts darüber, wie häufig ein Fehler ist.

### Unsicher

- **Luftbilder zeigen einen Moment.** Reihenzahl und freie Stellen ändern sich täglich. Das Aufnahmejahr wurde nicht ermittelt.
- **Hohe Stapel und Krane kippen im Bild** um bis zu 2 m zur Seite. Spurweiten der Brücken sind daher auf 2 m genau, beim Burchardkai auf 5 m.
- **„Frei fahren“ lässt sich auf einem Foto nur schließen,** aus fehlenden Linien und aus der Lage der Fahrzeuge.
- **Bilbao:** Quellen nennen 180.000 und 900.000 TEU Kapazität, vermutlich einmal für die Bahn und einmal für das Ganze [Q9]. Nicht verwendet.
- **Blocklänge 56 bis 72 Stellplätze** gilt für die Simulation eines reinen Umladehafens [Q19]. Echte Blöcke sind meist kürzer.

### Selbst entschieden

- Größenklassen nach Fläche und Gerät, weil Umschlagzahlen fehlen.
- D3T statt eines zweiten Reach-Stacker-Terminals, damit der Portalkran am Binnenkai vorkommt.
- Anteile als Schnitt quer zum Kai und nicht als Umriss, weil sich die Grenzen der Terminals auf Karten nicht decken.
- Testhafen C mischt zwei Systeme und hat den Knick, damit alle vier Lager in drei Plänen vorkommen.
- Radius 12,5 m für den Sattelzug.

### Gegenprobe

Am 2026-12-30 noch einmal neu geladen und an der Stelle nachgelesen:

| Nr. | Aussage | Quelle | Ergebnis |
|---|---|---|---|
| 1 | Lkw aus dem Lager heraushalten, dafür Übergabeplätze. Wege im Lager möglichst Einbahn | [ILO, Kap. 3 Abs. 274, 276](https://maritime.public.lu/dam-assets/texte/mlc/ILO-safety-in-ports.pdf) | stimmt |
| 2 | Übergabeplätze mindestens 6 m Mitte zu Mitte, Portalhubwagen von hinten, Fahrer steht draußen | ILO, Kap. 3 Abs. 289, Kap. 6 Abs. 99, 100 | stimmt. Dass der Fahrer aussteigt, kam erst bei der Gegenprobe dazu |
| 3 | Lkw-Übergabe in Hamburg nur auf der Landseite, in Altenwerder Einbahnring, am Burchardkai beide Richtungen | [HHLA, Roadway Plans](https://hhla.de/en/customers/truck-info/roadway-plans) | stimmt, Pläne von 2025 und 2026. **Ergänzt:** Der Burchardkai zeigt außerdem einen Weg entlang der Kaikante |
| 4 | Arbeitsgasse Reach Stacker 16,3 m, Fahrgasse Portalhubwagen 20 m, Lkw-Spur im Kran 4,35 m | [Koster, TU Delft](https://repository.tudelft.nl/file/File_0e90b552-76fb-435b-9c13-cf3732d0c734) | stimmt |
| 5 | Drei Spuren unter der Brücke 16 m, vier 20 m. Anteile 15, 70, 15 % | [Quist u. a., TU Delft](https://repository.tudelft.nl/file/File_90562838-5070-4867-8f51-6ab497a9c777) | stimmt |
| 6 | Zweite Gasse verkürzt die Umlaufzeit | [Thessaloniki, TU Delft](https://repository.tudelft.nl/file/File_9e6cd9dc-6f38-46f1-82e1-42bbbc07723d) | **korrigiert:** 38 % gelten nur für einen der beiden Liegeplätze, für den anderen 8 % |
| 7 | Überholverbot und 10 km/h in Köln | [Terminalordnung CTS](https://www.hgk.de/fileadmin/dokumente/Downloads/HGK_Logistics_and_Intermodal/Nutzungsbedingungen/Terminalordnung_CTS.pdf) | stimmt |
| 8 | Bremerhaven: nur markierte Straßen, fahrende Portalhubwagen nicht überholen | [NTB](https://www.ntb.eu/wp-content/uploads/ntb/NTB-Safety-Instructions-For-Accessing-And-Driving-On-The-Terminal.pdf) | stimmt |
| 9 | Beste Blocklänge 56 bis 72 Stellplätze, Blockwechsel mindestens 15 Minuten | [Petering und Murty](https://websites.umich.edu/~murty/PeteringMurtyBlockLengthPaperPublished.pdf) | stimmt |
| 10 | Stau, wo vier Spuren zu einer werden, in Ladespuren und an Reihenenden | [Gerrits u. a.](https://informs-sim.org/wsc20papers/156.pdf) | stimmt |
| 11 | Tollerort 0,7 km², 4 Liegeplätze, 14 Brücken | [HHLA](https://hhla.de/en/container/ctt.html) | **korrigiert:** Ein Suchauszug nannte 0,35 km², das gehört auf derselben Seite zu einem anderen Terminal |

### Zweite Prüfung durch die Hauptsitzung (2026-12-30)

- **Quellen:** Nr. 1, 2, 4, 5, 7, 9 und 10 unabhängig neu geladen und bestätigt, Nr. 8 schon bei R22. Für Nr. 3 die drei Pläne selbst angesehen: 26 und 22 Blöcke, Einbahnring mit acht Mittelinseln in Altenwerder, beide Richtungen und Kreisel am Burchardkai, eine Übergabereihe in Tollerort. Nr. 6 und 11 nicht noch einmal geprüft.
- **Ergänzt:** Die 32 Fahrzeuge für vier Brücken sind autonome.
- **Testhäfen:** mit einem zweiten, neu geschriebenen Skript nur aus den Tabellen in Abschnitt 8 nachgerechnet (8, 66 und 75 Teile). Keine Überlappung, nichts außerhalb des Umrisses, Fläche und Stapelanteil gleich. Die Fahrwege wurden kein zweites Mal gerechnet.
- **Nicht nachgemessen:** die Luftbilder. Alle Werte mit „gemessen“ wurden nur einmal abgelesen.

## Quellen

Abgerufen am 2026-12-30. „Seite“ heißt selbst geöffnet und an der Stelle gelesen, „Auszug“ heißt nur Suchtext.

| Nr. | Titel | Herausgeber, Jahr | Stand |
|---|---|---|---|
| Q1 | [Digitale Orthophotos Hamburg](https://geodienste.hamburg.de/wms_dop_zeitreihe_belaubt) (Tollerort, Altenwerder, Burchardkai) | Freie und Hansestadt Hamburg, Landesbetrieb Geoinformation und Vermessung, Datenlizenz Deutschland Namensnennung 2.0 | Bild ausgemessen |
| Q2 | [Digitale Orthophotos NRW](https://www.wms.nrw.de/geobasis/wms_nw_dop) (D3T) | Geobasis NRW, Datenlizenz Deutschland Zero 2.0 | Bild ausgemessen |
| Q3 | [PNOA máxima actualidad](https://www.ign.es/wms-inspire/pnoa-ma) (Bilbao) und [Luchtfoto Actueel Ortho HR](https://service.pdok.nl/hwh/luchtfotorgb/wms/v1_0) (Westerbroek) | Instituto Geográfico Nacional, CC BY 4.0 scne.es. Beeldmateriaal Nederland über PDOK, laut Dienst ohne Nutzungsbeschränkung | Bild ausgemessen |
| Q4 | [Roadway Plans](https://hhla.de/en/customers/truck-info/roadway-plans), Pläne zur Verkehrsführung für Altenwerder, Burchardkai und Tollerort | HHLA, 2025 und 2026 | Seite, Pläne angesehen |
| Q5 | [D3T Duisburg Trimodal Terminal](https://www.d3t-duisburg.de/) | D3T, ohne Jahr | Seite |
| Q6 | [OpenStreetMap](https://www.openstreetmap.org/copyright), Umrisse und Schranken der Terminals | OpenStreetMap-Mitwirkende, ODbL | Daten abgefragt |
| Q7 | [HHLA Seaport Terminals](https://hhla.de/en/container/ctt.html) | HHLA, 2026 | Seite |
| Q8 | [Safety and health in ports, Code of practice, Revised 2016](https://maritime.public.lu/dam-assets/texte/mlc/ILO-safety-in-ports.pdf) | Internationale Arbeitsorganisation, 2018 | Seite |
| Q9 | [CSP Iberian Bilbao Terminal](https://cspspain.com/en/bilbao), Kapazität auch bei [IDOM](https://idom.com/en/?p=46775) | CSP Spain, IDOM | Auszug, Seite des Betreibers gesperrt |
| Q10 | [Ports and Terminals](https://books.open.tudelft.nl/home/catalog/download/207/389/635?inline=1), Kap. 7 und 8 | H. Ligteringen, TU Delft Open | Seite |
| Q11 | [Ports and Waterways, Part II, Container terminals](https://repository.tudelft.nl/file/File_90562838-5070-4867-8f51-6ab497a9c777) | P. Quist u. a., TU Delft, 2021 | Seite |
| Q12 | [Concept level container terminal design](https://repository.tudelft.nl/file/File_0e90b552-76fb-435b-9c13-cf3732d0c734), Anhang B und C, mit Werten aus PIANC-Bericht 135 (2014) | P. H. F. Koster, Masterarbeit TU Delft, 2019 | Seite |
| Q13 | [Developing a Tool for Designing a Container Terminal Yard](https://repository.tudelft.nl/file/File_b786be9e-9839-4f23-a474-792f81219559) | N. Sharif Mohseni, Masterarbeit TU Delft | Seite |
| Q14 | [Optimising the yard layout of Container Terminals, The Port of Thessaloniki case](https://repository.tudelft.nl/file/File_9e6cd9dc-6f38-46f1-82e1-42bbbc07723d) | V. Ntriankos, TU Delft | Seite |
| Q15 | [Mixing it up: Simulation of mixed traffic container terminals](https://informs-sim.org/wsc20papers/156.pdf) | Gerrits, Mes, Schuur, Winter Simulation Conference 2020 | Seite |
| Q16 | [Terminal traffic and conduct regulations](https://cdnweb.ictsi.hr/s3fs-public/2020-10/terminal-traffic-and-conduct-regulations.pdf) | Adriatic Gate Container Terminal Rijeka, ICTSI, 2020 | Seite |
| Q17 | [Terminalordnung CTS](https://www.hgk.de/fileadmin/dokumente/Downloads/HGK_Logistics_and_Intermodal/Nutzungsbedingungen/Terminalordnung_CTS.pdf) | CTS Köln, HGK, 2025 | Seite |
| Q18 | [Safety instructions for driving on the terminal](https://www.ntb.eu/wp-content/uploads/ntb/NTB-Safety-Instructions-For-Accessing-And-Driving-On-The-Terminal.pdf) | North Sea Terminal Bremerhaven | Seite |
| Q19 | [Effect of block length and yard crane deployment systems](https://websites.umich.edu/~murty/PeteringMurtyBlockLengthPaperPublished.pdf) | Petering und Murty, Computers and Operations Research, 2008 | Seite |
| Q20 | [Safety instructions for truck drivers](https://www.swissterminal.com/wp-content/uploads/2024/05/Safety-instructions-for-truck-driver_EN-1.pdf) | Swissterminal, 2018 | Seite |
| Q21 | [Container terminals, hazards](https://hsa.ie/your_industry/docks/hazards_in_ports_and_docks/container_terminals/) | Health and Safety Authority, Irland | Seite |

Eigene frühere Dokumente: [R02](R02-container.md) (Abschnitte 5 und 12), [R13](R13-bahn-und-strasse.md) (5), [R15](R15-haefen-und-kartendaten.md), [R19](R19-fuhrpark.md) (4, 5), [R21](R21-baumodus.md) (4), [R22](R22-strassen.md) (9).
