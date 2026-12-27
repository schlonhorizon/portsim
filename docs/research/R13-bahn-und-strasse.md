# R13 Bahn und Straße

Stand 2026-12-27 · Bearbeitet von Claude · Auftrag: [AUFTRAEGE.md](AUFTRAEGE.md), Regeln: [README](README.md)

Zwei Durchgänge am selben Tag. Der zweite hat die Zugaufenthalte bestätigt, Werte für Bahnkran und Bremsprobe geliefert, fehlende Wagen ergänzt und drei Angaben korrigiert (Abschnitt 16). Neun Dokumente wurden gezielt ausgewertet, die übrigen Quellen sind nur als Textauszug aus der Suche gelesen.

**Lesehilfe**

- `[Q1]` verweist auf die Quellenliste in Abschnitt 17, `[R02]` und ähnliche auf die früheren Dokumente.
- **Ableitung:** selbst gerechnet, mit Rechenweg.
- **Annahme:** gesetzter Wert ohne Beleg, damit die Rechnung aufgeht.
- **Eine Quelle:** nicht unabhängig bestätigt.
- `💬 Vorschlag:` ist eine Idee fürs Spiel und keine Tatsache.
- ° heißt: allgemeine Einordnung, nicht belegt.

## 1. Kurzfassung

- **Ein Zug braucht im Hafen einen halben Tag, nicht eine Stunde.** Die Hamburger Hafenbahn plant für einen Zug zu einem einzigen Terminal 9 bis 15 Stunden ein, bei drei Zielen 13 bis 21 [Q1]. Nur 5 davon steht er am Kran. Davor und danach liegen je 2 bis 5 Stunden zum Warten, Prüfen und Rangieren.
- **Deshalb braucht Bahn vor allem Gleise zum Warten.** Das Ladegleis allein nützt nichts. Davor gehört eine Gruppe von Abstellgleisen, die Vorstellgruppe. Aus den Hamburger Zeiten ergeben sich **ein bis zwei Wartegleise je Ladegleis** (Ableitung).
- **Der Kran ist der Engpass, nicht das Gleis.** Ein Bahnkran schafft rund 20 Container pro Stunde [Q55]. Für einen vollen Zug braucht er allein sieben Stunden (Ableitung).
- **Weichen fressen Länge.** Zehn Gleise nebeneinander brauchen an jedem Ende rund 365 m nur für die Weichen (Ableitung, Abschnitt 5). Ein Bahnhof für 740-m-Züge wird mit Weichen an beiden Enden rund 1,5 km lang, geschickt geteilt etwa 1,1 km. Das ist fast viermal so lang wie das größte Containerschiff.
- **Ein Containerzug ersetzt 42 bis 54 Lkw je Richtung,** ein großes Binnenschiff rund 105. Ein voller Erzzug kommt auf rund 150, ein Autozug auf 37. Tabelle in Abschnitt 6.
- **Ein Lkw ist im Terminal 30 bis 60 Minuten beschäftigt,** wenn alles normal läuft. Am Tor selbst vergehen nur wenige Minuten [Q2]. Der Stau entsteht durch Stoßzeiten und durch das Lager dahinter.
- **Hamburg vergibt Zeitfenster von einer Stunde.** Ohne Buchung wird seit Ende 2017 kein Lkw abgefertigt [Q3, Q4]. In einer Simulation halbierte so ein System die Zeit im Terminal, von 28 auf 13 Minuten [Q55].
- **Eine Klappbrücke sperrt die Straße für gut 20 Minuten,** nicht für zwei. Neun beobachtete Öffnungen ergaben Staus von 250 bis 1.270 m [Q5].
- **Langsame Züge sperren Bahnübergänge lange.** Ein 740-m-Zug braucht bei 25 km/h knapp 2 Minuten, bei 5 km/h fast 9 (Ableitung). In Duisburg gelten rund 7 Minuten als Grenze, und ein Übergang ist im Berufsverkehr für Züge ganz tabu [Q6].
- **Für den Superhafen reicht die Bahn allein nicht.** Selbst bei halbem Bahnanteil wären es rund 625 Züge am Tag, dreimal so viele wie heute in ganz Hamburg (Ableitung). Er braucht Bahn und Binnenschiff.
- **Lkw-Parkplätze sind knapp.** In Hamburg sind sie im Schnitt zu 95 % belegt und nachts überfüllt [Q49].
- **Größte Lücken:** Wendekreis und Eckradien für den Sattelzug, Dauer eines Lokwechsels, Preise für Gleise und Straßen (R14).

## 2. Ablauf Schritt für Schritt

### 2.1 Ein Containerzug

Die Reihenfolge stammt aus einem Vortrag der Hamburger Hafenbahn [Q7]. Dauern je Schritt nennt er nicht.

| Schritt | Was passiert | Wo |
|---|---|---|
| 1. Anmelden | Daten kommen mindestens 2 Stunden vor Abfahrt am Startbahnhof [Q1]. Fehlen sie, bleibt der Zug an der Lok stehen, bis sie vollständig sind [Q1] | – |
| 2. Einfahren | Kameras lesen Wagennummern, Gewicht, Gefahrgut und Flachstellen an den Rädern [Q7] | Hafengrenze |
| 3. Warten | Puffer, bis Gleis und Personal frei sind | Vorstellgruppe |
| 4. Zugbehandlung | Lokwechsel, Wagen prüfen, Reihenfolge abgleichen, bei mehreren Zielen zerlegen | Vorstellgruppe |
| 5. Warten | Puffer bis zum gebuchten Zeitfenster am Terminal | Vorstellgruppe |
| 6. Umschlag | Kran entlädt und belädt | Ladegleis |
| 7. Warten und Zugbehandlung | Wagen prüfen, Bremsprobe, Streckenlok | Vorstellgruppe |
| 8. Ausfahren | freie Strecke nötig | Hafengrenze |

**Geplante Zeit im Hafen** von der Einfahrt bis zur Ausfahrt (Hafenbahn Hamburg, Regeln ab 2025 [Q1], zweimal geöffnet):

| Zug | vor dem Umschlag | am Kran | je weiteres Terminal | danach | zusammen |
|---|---|---|---|---|---|
| ein Ziel | 2 bis 5 h | 5 h | – | 2 bis 5 h | **9 bis 15 h** |
| zwei Ziele | 2 bis 5 h | 5 h | 2 bis 3 h | 2 bis 5 h | 11 bis 18 h |
| drei Ziele | 2 bis 5 h | 5 h | zweimal 2 bis 3 h | 2 bis 5 h | 13 bis 21 h |

Die Spalten lassen sich addieren, das Ergebnis stimmt in allen sechs Fällen. Wird an einem Terminal entladen und an einem anderen beladen, sind es mindestens 16 und bis zu 29 Stunden [Q1]. In Hamburg fährt nur etwa die Hälfte der Züge als Ganzzug zu einem Ziel, der Rest muss rangiert werden [Q7].

**Wie lange dauert der Umschlag?** Die Hamburger Regeln rechnen mit höchstens 70 Ladeeinheiten zum Entladen und 70 zum Beladen und mit Zügen bis 720 m [Q8]. Das sind 140 Kranbewegungen.

| Leistung des Krans | 1 Kran | 2 Krane |
|---|---|---|
| 20 pro Stunde, realistischer Wert [Q55] | 7,0 h | 3,5 h |
| 25 pro Stunde, höchstens möglich [Q55] | 5,6 h | 2,8 h |

- **Drei Angaben passen zusammen.** Eine Hamburger Studie rechnet mit 20 Aufträgen pro Stunde im Betrieb und 25 als Obergrenze, je Auftrag rund 2 Minuten [Q55]. Ein Kranführer in Hamburg-Billwerder kommt auf bis zu 180 Container je Schicht [Q56], bei acht Stunden (Annahme) also 22. Und am Burchardkai ergibt sich aus 850.000 TEU im Jahr, vier Kranen und 137 Betriebsstunden pro Woche ein Schnitt von knapp 19 [Q9, Q35] (Ableitung mit 1,6 TEU je Container).
- **Das Zeitfenster von 5 Stunden** verlangt 28 Bewegungen pro Stunde, also anderthalb Krane je Zug (Ableitung).

**Bremsprobe:** Vor der Abfahrt geht jemand am ganzen Zug entlang und prüft jede Bremse. Die Angaben liegen meist bei 40 bis 60 Minuten [Q57]. Eine Quelle nennt für 500 m Zuglänge 45 Minuten mit zwei Leuten, ein anderer Artikel desselben Herstellers 90. Mit automatischer Bremsprobe sind es rund 10 Minuten [Q57]. `💬` Das ist ein fertiger Punkt für den Skilltree.

**Laden und Löschen nacheinander oder gemischt:** Viele Terminals entladen erst den ganzen Zug und beladen ihn danach. Der Kran fährt dann jedes Mal leer zurück. Beim Doppelspiel nimmt er auf dem Rückweg einen neuen Container mit [Q10].

### 2.2 Ein Schüttgutzug

Beladung aus dem Silo oder mit Lader und Band, Entladung über Bodenklappen, Greifer oder Kipper°. Verfahren und Leistungen stehen in [R03]. Dauer der Zugbeladung: nicht gefunden. Vom Hansaport fuhren 2015 täglich fünf Erzzüge nach Salzgitter, damals die schwersten Züge Deutschlands [Q11]. Heute nennt der Hafen über ein Dutzend am Tag nach Salzgitter und Eisenhüttenstadt [Q68].

### 2.3 Ein Lkw am Containerterminal

| Schritt | Dauer | Quelle |
|---|---|---|
| 1. Zeitfenster buchen | Fenster von 1 Stunde | [Q4] |
| 2. Anfahren, notfalls draußen warten | bis 2 Stunden in Umfragen aus den USA | [Q2] |
| 3. Einchecken | innerhalb von 2 Minuten am Automaten (Ziel der HHLA) | [Q12] |
| 4. Zur Übergabe fahren, Container ab oder auf | Hauptteil der Zeit | |
| 5. Ausfahrt | wenige Minuten | [Q2] |
| **Tor zu Tor** | **normal 30 bis 60 Minuten,** im besten Fall 10 Minuten, in Ausnahmen bis 8 Stunden | [Q2] |

**Durchschnitte im Vergleich**

| Ort und Zeit | Minuten |
|---|---|
| Rotterdam, RWG, Juli 2025 | rund 30 [Q13] |
| Antwerpen, zwei Terminals, September 2025 | rund 45 und 45 bis 55 [Q14] |
| Los Angeles und Long Beach, 2. Quartal 2016 | 40,8 in der Hauptschicht, 43,0 in der Nebenschicht [Q15] |
| dort, 4. Quartal 2014 | 55,3 und 58,4 [Q15] |
| US-Hafenfuhrverband HTA, vermutlich ebenfalls dort°, seit Juli 2020 | 80, vor der Pandemie (2013) 68 [Q70] |

Im Normalbetrieb liegt der Durchschnitt zwischen 30 und 60 Minuten, bei Überlastung darüber. Für Hamburg wurde kein eigener Wert gefunden.

**Was Zeitfenster bringen:** In einer Simulation für ein Bahnterminal sank die Zeit je Fahrzeug mit Buchung von 28 auf 13 Minuten, bei gleicher halber Auslastung des Krans [Q55]. **Was Papierkram kostet:** In den USA haben etwa 5 % der Vorgänge ein Problem mit den Daten, das kostet jeweils rund eine Stunde [Q71].

**Wer zu spät kommt,** wird in Hamburg nachrangig bedient. Wer deutlich zu spät kommt, muss neu buchen [Q3]. Auf dem Terminalparkplatz darf niemand auf sein Fenster warten [Q16]. Die Wartenden stehen also draußen im Hafen.

### 2.4 Ein Binnenschiff im Seehafen

Es klappert mehrere Terminals ab. Eine ältere Studie zu Rotterdam nennt im Schnitt sechs Terminals je Besuch und 24 bis 36 Stunden Aufenthalt, davon die Hälfte Warten [Q17, eine Quelle]. Gewartet wird je Terminal meist um eine Stunde, manchmal einen ganzen Tag. Der Grund liegt an der Kaikante: Binnenschiffe belegen dieselben Krane wie Seeschiffe [R02].

## 3. Verfahren im Vergleich

### 3.1 Wie kommt der Container auf den Zug?

| Verfahren | Stärke | Schwäche | Passt zu |
|---|---|---|---|
| **Schienenportalkran** über mehreren Gleisen | überspannt oft vier Gleise, Lagerspuren und eine Lkw-Spur zugleich [Q18]. In Hamburg fünf Gleise [Q9] | teuer, fest an seine Schienen gebunden° | große Bahnhöfe |
| **Reach Stacker** | billig, braucht nur eine befestigte Fläche neben dem Gleis° | erreicht nur ein bis zwei Gleise von der Seite°, breite Fahrwege [R02] | kleine Häfen |
| **Kaikran über dem Gleis** | ein Kran für Schiff, Lager, Bahn und Lkw [R02] | ein Kran ist auch der Engpass | Binnenhafen |
| **Portalhubwagen bis ans Gleis** | kein Umladen zwischen Lager und Bahn | nur bei passender Gleislage° | Terminals mit Portalhubwagen |

### 3.2 Wie wird rangiert?

| Verfahren | Beschreibung |
|---|---|
| **Ganzzug** | bleibt zusammen, eine Lok schiebt ihn ins Ladegleis. So läuft es am Burchardkai und in Teilen von Logport I und II in Duisburg [Q35, Q6]. Am schnellsten |
| **Umsetzen** | Wagengruppen werden abgehängt und einzeln zugestellt. Braucht freie Gleise zum Ausweichen |
| **Ablaufberg** | Der Bahnhof Hamburg Süd hatte schon 1920 zwei davon [Q69]. Wagen rollen einzeln von einem Hügel in ihre Gleise und werden gebremst. In Hamburg werden solche Gleisbremsen im Bahnhof Alte Süderelbe gerade zurückgebaut [Q19, Auszug] |
| **Schwungeinfahrt** | Ein Zug mit elektrischer Lok rollt mit Schwung in den Kranbereich ohne Oberleitung [Q20]. Spart den Lokwechsel° |

### 3.3 Bahnübergang, Brücke oder Unterführung?

| Lösung | Folge |
|---|---|
| Kreuzung auf einer Ebene | billig, aber beide sperren sich gegenseitig |
| Straße oben drüber | An der Rethe wurde dafür die Straße höher gelegt, damit fielen die Bahnübergänge weg [Q21]. Braucht lange Rampen |
| Gemeinsame Hubbrücke | Fährt ein Güterzug hinüber, ist die Straße 8 bis 10 Minuten gesperrt (alte Kattwykbrücke) [Q22] |
| Zwei getrennte bewegliche Brücken | Bahn und Straße stören sich nicht mehr, nur noch Schiffe unterbrechen (Rethe seit 2017) [Q5, Q23] |

### 3.4 Lkw, Bahn oder Binnenschiff?

| | Lkw | Bahn | Binnenschiff |
|---|---|---|---|
| Menge auf einmal | rund 24 t [Q24] | im Mittel 1.070 t [Q24] | im Mittel 2.200 t [Q24] |
| Zeit im Hafen | meist unter 1 Stunde | 9 bis 21 Stunden | 24 bis 36 Stunden (Rotterdam) |
| Braucht | Tor, Straße, Parkplatz | Vorstellgruppe, Ladegleis | Kaikante und Kran |
| Stärke | flexibel, unter 50 km kaum zu ersetzen [Q25] | viel Menge auf wenig Verkehr | größte Menge je Fahrt |
| Schwäche | Stau, Stoßzeiten | lange Gleise, starr | wartet am Kai |

## 4. Geräte und Fahrzeuge

Rangierloks, Zweiwegefahrzeuge, Reach Stacker und Zugmaschinen stehen mit Maßen in [R19].

### 4.1 Güterwagen

| Wagen | Aufgabe | Länge über Puffer | Zuladung | Besonderes | Quelle |
|---|---|---|---|---|---|
| **Sggrss 80 Fuß** | Seecontainer, 4 TEU | 26,4 bis 26,7 m | 107 bis 109 t | sechs Achsen, in der Mitte gelenkig. Ladefläche 1,16 m über der Schiene, bis 120 km/h | [Q26] |
| **Sggns 80 Fuß** | leichte Container, 4 TEU | 25,9 m | nicht gefunden | aus einem Stück | [Q26] |
| **Sggmrs 90 Fuß** | Container und Wechselbehälter bis 13,6 m | nicht gefunden | 106 t | Gelenkwagen | [Q26] |
| **Sdggmrss** | Sattelauflieger ohne Zugmaschine° | 33,9 bis 34,0 m | rund 100 t | Taschenwagen, der Auflieger steht nur 27 cm über der Schiene | [Q27] |
| **Falns** | Erz, Kohle, Kalk, Entladung über seitliche Klappen | **12,5 bis 12,7 m** | 65 t, 75 bis 87 m³ | leer rund 25 t, mit offenen Klappen 4,3 m breit | [Q61, Q28] |
| **Eanos** | offener Wagen für Schrott und Stückgut° | **15,7 m** | 65 t, 83 m³ | Wände 2,1 m hoch, oben 3,3 m über der Schiene | [Q61] |
| **Talns** | Schüttgut mit Schwenkdach | 14,0 m | nicht gefunden | für Ware, die trocken bleiben muss° | [Q61] |
| **Zacns, Zans** | Kesselwagen für Benzin, Diesel | **15,0 bis 16,9 m** | 66 bis 69 t, 88 bis 98 m³ | schwere Öle brauchen kleinere, leichte Öle größere Tanks° | [Q62] |
| **Laaers** | Neuwagen auf zwei Ebenen | nicht gefunden | rund 15 Autos (Ableitung: 256 je Zug, 17 Wagen je Zug) | offen oder geschlossen | [Q63] |

**Wie viele Wagen passen in einen Zug? (Ableitung)** 740 m minus 20 m für die Lok (Annahme) geteilt durch 26,7 m macht 26 Wagen zu 4 TEU, also 104 TEU. Das passt gut zu den Angaben aus Hamburg: Die HHLA rechnete 2015 mit 108 TEU je Zug [Q29], das Ziel der Hafenbahn sind über 85 TEU je Zug [Q7].

### 4.2 Loks

Auf der Strecke ziehen meist elektrische Loks, im Hafen übernimmt eine Rangierlok°. In Hamburg gehört der Lokwechsel zur Zugbehandlung [Q7]. Oberleitung gibt es nur in Teilen der Vorstellbahnhöfe, zum Beispiel an der Lokservicestelle Alte Süderelbe [Q69]. An den Ladegleisen fehlt sie: am Burchardkai [Q35], an der öffentlichen Ladestelle Rossweg [Q69], in Duisburg in Ruhrort und im Duisburger Hafen [Q6]. Der Grund ist einfach, der Container kommt von oben (Ableitung).

`💬` Gut sichtbar im Spiel: Die elektrische Lok bleibt in der Vorstellgruppe stehen, eine Rangierlok übernimmt.

### 4.3 Lkw

| Fahrzeug | Maße | Quelle |
|---|---|---|
| Sattelzug | 16,50 × 2,55 m ohne Spiegel, rund 24 t Ladung | [Q60, Q24] |
| Verlängerter Sattelzug (Lang-Lkw Typ 1) | bis 17,8 m | [Q30] |
| Lang-Lkw | bis 25,25 m | [Q30] |
| Containerfahrgestell | 1 × 40 Fuß oder 2 × 20 Fuß° | |
| Autotransporter | rund 7 Autos (Ableitung: 256 Autos ersetzen bis zu 37 Fahrten) | [Q63] |
| Kipper, Silozug, Tankzug, Kühlzug | eigene Maße nicht gefunden, als Sattelzug gleich lang° | |
| Schwertransport | Beispiel Hamburg: über 32 m lang, 5,60 m breit, 5,70 m hoch. Schwerlastmodule in [R19] | [Q65] |

## 5. Gebäude und Flächen

### 5.1 Gleise: Was der Bauplan vorgibt

| Größe | Wert | Gilt für | Quelle |
|---|---|---|---|
| Kleinster Bogen, Neubau | **140 m** Radius | Anschlussbahnen in NRW, Bayern, Rheinland-Pfalz | [Q31] |
| Ausnahme | 100 m | wenn keine Loks der öffentlichen Bahn dorthin fahren (Rheinland-Pfalz) | [Q31] |
| Echte Härtefälle | 100 bis 145 m | gut 25 Stellen in den Duisburger Häfen | [Q6] |
| Was Containerwagen mitmachen | 150 m im Zugverband, einzelne Bauarten 75 oder 120 m | Herstellerblätter | [Q26] |
| Gleisabstand | mindestens 4,00 m, in Bahnhöfen bei Neubau **4,50 m** | | [Q31, Q32] |
| Neigung, wo Wagen stehen | höchstens **2,5 ‰,** also 2,5 m auf 1 km | | [Q31] |
| Neigung der Strecke | 12,5 ‰ Hauptbahn, 40 ‰ Nebenbahn | Neubau | [Q32] |
| Steilste Hafengleise in Duisburg | 22 und 29 ‰ | Einzelfälle in Südhafen und Kaßlerfeld | [Q6] |
| Achslast | 22,5 t, 8 t je Meter | Duisburg. Hamburg hat dieselbe Streckenklasse D4 | [Q6, Q1] |
| Tempo | **25 km/h,** auf den letzten 50 bis 100 m vor dem Prellbock und an vielen Kais 5, an einzelnen Stellen 10 oder 15 | Duisburg, am Burchardkai genauso | [Q6, Q35] |
| Leitungsbrücken | mindestens 4,65 m Höhe | Duisburg | [Q6] |
| Last am Kran über der Schiene | mindestens 5,30 m Höhe | Burchardkai | [Q35] |
| Längste Rangierfahrt | 700 m und 2.500 t | Burchardkai | [Q35] |
| Kleine öffentliche Ladestelle | ein Gleis, 270 m Nutzlänge, daneben 270 × 12 m Schotter | Rossweg, Hamburg | [Q69] |

**Weichen**

| Bauform | Länge | Abzweig | Tempo im Abzweig | Quelle |
|---|---|---|---|---|
| Radius 190 m, Neigung 1:9 | **27,1 m** | 6,3° | 40 km/h | [Q33] |
| Radius 300 m, Neigung 1:9 | 33,2 m (Ableitung aus zweimal 16,6 m) | 6,3° | 50 km/h | [Q34] |
| Radius 300 m, Neigung 1:14 | 35,2 m | 4,1° | 50 km/h | [Q33] |
| Radius 500 m, Neigung 1:14 | 42,4 m | 4,1° | 60 km/h | [Q33] |

**Was das an Platz heißt (Ableitung)**

- **Ein Bogen von 90 Grad** mit 140 m Radius belegt ein Quadrat von 140 × 140 m und ist 220 m lang.
- **Eine Kehre** ist mindestens 280 m breit. In einen kleinen Hafen passt sie nicht. Dort fährt der Zug rückwärts wieder hinaus oder die Lok wechselt das Ende.
- **Eine Weichenstraße:** Bei Neigung 1:9 und 4,50 m Abstand braucht jedes weitere Gleis 40,5 m Länge.

| Gleise nebeneinander | Weichenstraße je Ende | Breite |
|---|---|---|
| 3 | 81 m | 9 m |
| 5 | 162 m | 18 m |
| 10 | 365 m | 41 m |

Teilt man die zehn Gleise in zwei Fünfergruppen, halbiert sich die Länge ungefähr. So ist der Bahnhof am Burchardkai aufgeteilt [Q9, Q35].

**Beispiel:** Zehn Gleise mit 740 m Nutzlänge in einem einzigen Fächer sind rund 740 + 2 × 365 = 1.470 m lang. In zwei Gruppen sind es grob 1.100 m. Am Burchardkai enden die Gleise an Prellböcken [Q35]. Dort gibt es Weichen nur auf einer Seite, das spart noch einmal rund 160 m. Dafür kommt die Lok vorn nicht heraus und muss schieben.

```
Einfahrt ──┬─ Vorstellgruppe (warten, prüfen) ─┬── Ladegleise unter dem Kran ──┤ Prellbock
           ├───────────────────────────────────┤
           └─ Umfahrgleis für die Lok ─────────┘
```

**Umfahrgleis:** Endet das Ladegleis stumpf, muss die Lok am Zug vorbeikommen oder ihn hineinschieben. Ohne freies Nachbargleis ist sie eingesperrt°.

### 5.2 Wie viele Gleise braucht ein Terminal? (Ableitung)

**Vorstellgleise:** Ein Zug steht 5 Stunden am Kran und wartet davor und danach zusammen 4 bis 10 Stunden [Q1]. Damit kein Ladegleis leer steht, braucht es **0,8 bis 2 Wartegleise je Ladegleis.** Eine Planungsregel dafür wurde nicht gefunden, die Rechnung folgt aber direkt aus den Hamburger Zeiten.

**Ladegleise:** Am Burchardkai kommen auf zehn Gleise nur vier Krane und rund zehn Züge am Tag, also ein Zug je Gleis und Tag. Die Gleise sind dort zugleich Parkplatz.

**Was begrenzt?** Zwei Krane mit je 20 Bewegungen schaffen in 20 Betriebsstunden 800 Container, das sind knapp sechs volle Züge. Dafür würden bei 5 Stunden je Zug zwei Gleise reichen, wenn alles perfekt ineinandergreift. `💬 Folge:` Mehr Gleise geben Luft, mehr Leistung bringt nur der nächste Kran. Diese Unterscheidung kann das Spiel gut zeigen.

### 5.3 Straßen

| Größe | Wert | Quelle |
|---|---|---|
| **Fahrbahn, auf der sich zwei Lkw begegnen** | **6,50 m,** Regelmaß für Hauptstraßen in der Stadt | [Q58] |
| Lkw und Pkw begegnen sich | 5,50 m | [Q58] |
| Fahrstreifen auf Landstraßen | 3,50 m | [Q36] |
| Zufahrt zu einer Wendeanlage | mindestens 5,50 m, außen 1 m frei für den Überhang | [Q59] |
| Durchfahrtshöhe | Fahrzeughöhe plus 0,3 m | [Q59] |
| Übliche Hafenstraße, Beispiel Rethe | ein Fahrstreifen je Richtung | [Q37] |
| Kreisverkehr, einspurig | 26 bis 40 m Außendurchmesser. Je kleiner, desto breiter der Ring: 9,0 m bei 26 m, 6,5 m ab 40 m | [Q38] |
| Kreisverkehr, zweispurig | ab 40 m | [Q38] |
| Ein- und Ausfahrt am Kreisverkehr | 3,25 bis 3,75 m und 3,50 bis 4,00 m breit | [Q38] |
| Eckradius an der Einfahrt | 10 bis 14 m | [Q38] |
| Schräge Lkw-Parkplätze | 21,96 m lang, zu kurz für den 25-m-Lkw | [Q30] |
| Straßenbrücke, Beispiel Rethe | 14 m breit, die Bahnbrücke daneben 10 m | [Q21] |

Eckradien an normalen Kreuzungen und der Wendekreis eines Sattelzugs: nicht gefunden. `💬` Als Ersatz taugt der kleinste Kreisverkehr mit 26 m Außendurchmesser. Dieselbe Fläche reicht im Spiel als Wendeplatz (Annahme).

**Hamburgs Hafenstraßen:** 142 km Netz [Q76]. Auf den Hauptstrecken fuhr man 2023 im Schnitt 48,7 km/h [Q49]. Jeder einfahrende Lkw legt im Hafen rund 10 km zurück (Ableitung: 39,5 Mio. Lkw-km im Jahr durch 16.100 Lkw an 250 Tagen).

**Lkw-Parkplätze in Hamburg,** Stand 2016 [Q64]: Georgswerder 150, Altenwerder Ost 75, Aluminiumstraße 64, Autohof Altenwerder 50, Dessauer Straße 40, zusammen 379, dazu Plätze am Straßenrand. Bis 2023 fielen 66 weg [Q49]. Auf 40 bis 50 einfahrende Lkw kommt also ein Platz (Ableitung).

### 5.4 Was muss wo stehen?

| Muss an einem festen Ort sein | Frei anzuordnen |
|---|---|
| Ladegleis im Bereich des Krans | Vorstellgruppe, auch Kilometer entfernt |
| Tor am Rand des Terminals | Lkw-Parkplatz, Tankstelle, Raststätte |
| Binnenschiffe an der Kaikante | Lokabstellung, Wagenwerkstatt |
| Anschluss an die Strecke am Kartenrand | Leercontainerlager |

## 6. Güter und Unterarten: Entlastung in Zahlen

### Wie viele Lkw ersetzt ein Zug oder ein Schiff?

| Fracht | je Lkw | Zug | ersetzt Lkw | Binnenschiff | ersetzt Lkw |
|---|---|---|---|---|---|
| **Container** | 2 TEU | 85 bis 108 TEU [Q7, Q29] | **42 bis 54** | 210 TEU [Q17] | **105** |
| **Durchschnitt aller Güter** | 24 t [Q24] | 1.070 t [Q24] | **45** | 2.200 t [Q24] | **92** |
| **Erz, Kohle, voller Zug** | 24 t | 55 Wagen zu 65 t = 3.600 t | **150** | 3.000 t | **125** |
| **Schüttgut, kurzer Zug** | 24 t | 20 Wagen = 1.300 t | **54** | 1.500 t (Annahme) | 63 |
| **Mineralöl** | 24 t (Annahme) | 43 Wagen zu 66 t = 2.800 t | **118** | 3.000 t (Annahme) | 125 |
| **Neuwagen** | rund 7 Autos | bis 256 [Q63], in Bremerhaven auch 250 bis 300 [Q74] | **37** | nicht gefunden | |

Ableitung aus den genannten Werten, voll beladen, eine Richtung. Nur die 37 beim Autozug nennt die Quelle selbst.

**Vorsicht bei Rekorden:** Der Hafen Hamburg wirbt mit Erzzügen bis 6.600 t [Q68], die HHLA mit 6.000 [Q68]. Als reine Ladung passt das nicht: Bei 65 t je Wagen wäre der Zug fast 1.300 m lang. Gemeint ist vermutlich das Gewicht des ganzen Zuges, und auch das liegt über den 8 t je Meter der üblichen Strecken (720 m ergeben höchstens 5.760 t). Einen voll beladenen Zug aus dem Hafen beziffert ein Zeitungsporträt über einen Rangierlokführer auf 1.800 t [Q75].

**Passt das zu den üblichen Angaben?** Ja. Die Allianz pro Schiene nennt bis zu 52 Lkw für einen 740-m-Zug [Q39]. Das Bundesverkehrsministerium nennt bis zu 150 Lkw für ein Schiff mit 3.000 t [Q40], das wären aber nur 20 t je Lkw. Mit 24 t sind es 125.

**Für den Verkehr zählt der Besuch, nicht die Menge.** Ein Zug bringt 70 Container und nimmt 70 mit. Das erspart:

- **140 Lkw-Besuche,** wenn jeder Lkw nur bringt oder nur holt
- **70 Lkw-Besuche,** wenn jeder Lkw beides verbindet

Dass Lkw leer kommen oder leer gehen, verdoppelt also den Verkehr. Das ist die billigste Stellschraube überhaupt, weil man dafür nichts bauen muss. Ein US-Hafenfuhrverband nennt für seine Mitglieder über 80 % verbundene Fahrten im Jahr 2013 und unter 20 % im Jahr 2020 [Q70]. Der Wert kann also stark schwanken.

### Was eine Million TEU im Jahr bedeutet (Ableitung)

Gerechnet mit 1,6 TEU je Container (Annahme) und 365 Tagen:

| Verkehrsmittel | Fahrten am Tag | gleichzeitig auf der Karte |
|---|---|---|
| Lkw, nur eine Richtung beladen | 1.710 | 71 bei einer Stunde Aufenthalt wie in [R05], in Spitzen rund das Doppelte |
| Bahn, 140 Container je Zug | 12 | 6 bei 12 Stunden im Hafen |
| Binnenschiff, 210 TEU hin und zurück | 6 bis 7 | 7 bis 10 bei 24 bis 36 Stunden |

**Jede Million TEU, die auf die Schiene geht, nimmt im Schnitt rund 70 fahrende Lkw aus der Rechnung.** Dafür stehen sechs Züge, die sich kaum bewegen und deshalb fast nichts kosten.

### Der Superhafen

Dreimal Shanghai sind rund 165 Mio. TEU. Gehen 62 % davon ins Hinterland wie in Hamburg [R01], sind das gut 100 Mio. TEU.

- Bei 50 % Bahnanteil wie in Hamburg: rund **625 Züge am Tag.** Auf der ganzen Hamburger Hafenbahn sind es heute etwa 210 [Q7].
- Nur für die Bahn bräuchte er rund 60 Bahnhöfe in der Größe vom Burchardkai.
- `💬 Folge fürs Spiel:` Ein Superhafen funktioniert nur, wenn viel von Schiff zu Schiff umgeladen wird und Binnenschiffe einen großen Teil tragen. Ein Fluss zum Hinterland ist dort mehr wert als eine zweite Autobahn. Das ist eine echte Entscheidung bei der Wahl der Map.

### Anteile in echten Häfen

| Hafen, Container ins Hinterland | Lkw | Bahn | Binnenschiff | Quelle |
|---|---|---|---|---|
| Hamburg 2024 | knapp die Hälfte (Rest) | **50,2 %** von 5,17 Mio. TEU | klein, 2015 waren es 117.000 TEU gegen 2,3 Mio. auf der Bahn | [Q41, Q72] |
| Rotterdam 2022 | 59 % | 11 % | **30 %** | [Q42] |
| Antwerpen 2021 | unter 50 % | Rest | **44 %,** der größte Anteil | [Q67] |
| Koper 2025 | Rest | 51 % | – | [Q43] |
| Duisburg 2024, nach Tonnen, anders gezählt | 50 % | 29 % | 22 % | [R01] |

**Warum so verschieden?** Rotterdam und Antwerpen liegen an Wasserstraßen ins Hinterland, Hamburg setzt auf die Schiene [Q41]. Die Lage entscheidet also mehr als das Können.

### Was besondere Wege braucht

- **Gefahrgut:** Die Hamburger Hafenbahn will es vor der Einfahrt gemeldet haben [Q1]. In Duisburg darf es im Gleis nicht gelagert werden, eine Unterbrechung ist höchstens 24 Stunden erlaubt [Q6].
- **Überbreite Ladung auf der Bahn:** 14 Tage vorher anmelden [Q1].
- **Schwerlast in Hamburg:** Seit Mai 2026 dürfen genehmigungspflichtige Transporte über 44 t nicht mehr über die Köhlbrandbrücke, um die alte Brücke zu schonen. Sie fahren Umwege oder weichen aufs Wasser aus, wo Höhe und Gewicht kaum begrenzt sind [Q65].
- **Schwerlast in Bremerhaven:** Bis 22 m Länge, 3 m Breite und 4 m Höhe ist der Weg frei. Darüber wird jeder Einzelfall festgelegt, ab 3,50 m Breite fährt ein Begleitfahrzeug mit [Q66].
- **Gefahrgut auf der Straße:** nicht gefunden.
- `💬` Schwerlast als Eigenschaft der Straße: Brücken haben eine Traglast, die mit dem Alter sinkt. Das passt zu Leons Wunsch nach sichtbarer Abnutzung und gibt alten Brücken eine Folge.

## 7. Kennzahlen

| Kennzahl | guter Wert | Quelle |
|---|---|---|
| Lkw von Tor zu Tor | 30 bis 45 Minuten | Abschnitt 2.3 |
| Anteil der Bahn am Hinterland | Hamburg 50 %, Ziel über 60 % | [Q41, Q7] |
| Container je Zug | über 85 TEU | [Q7] |
| Zeit eines Zuges im Hafen | 9 bis 15 Stunden | [Q1] |
| Auslastung eines Terminals | ab 70 % wächst die Staugefahr | [Q44] |
| Anteil der Lkw, die bringen und holen | Wunschwert der US-Fuhrleute: über 80 % | [Q70] |
| Container je Kranstunde an der Bahn | 20 | [Q55] |

## 8. Engpässe und Störungen

### Warum es sich staut

1. **Alle kommen zur selben Zeit.** Terminals haben rund um die Uhr offen, die meisten Lkw kommen trotzdem in den Stoßzeiten [Q45]. In Hamburg fallen 8,1 % der Lkw eines Tages in die stärkste Stunde [Q49], also rund 1.300 statt 670 im Schnitt. **Die Spitze ist damit knapp doppelt so hoch wie der Durchschnitt** (Ableitung). Am meisten los ist insgesamt von 6 bis 7 Uhr, bei Pkw von 14 bis 15 Uhr, zum Schichtwechsel°.
2. **Das Lager ist voll.** Dann dauert jede Übergabe länger, und die Schlange wächst nach draußen. In Rotterdam und Antwerpen war das 2025 mehrfach Thema [Q13, Q14].
3. **Große Schiffe erzeugen Wellen.** Für ein einziges großes Schiff wurden 2.000 Lkw und 10 Züge genannt [R02].
4. **Zu wenige Zeitfenster.** Im September 2025 fehlten in Hamburg buchbare Fenster, und Züge ohne feste Bindung mussten auf Einlass warten [Q14].
5. **Leerfahrten,** siehe Abschnitt 6.

### Bewegliche Brücken

Eine Verkehrsuntersuchung von 2018 [Q5] wertete die Rethebrücke in Hamburg aus:

| | alte Hubbrücke | neue Klappbrücke |
|---|---|---|
| Öffnungen je Werktag | 4,2 | 3,2 |
| Sperrung im Schnitt | 27 min | **23 min** |
| Sperrung, mittlerer Wert | 25 min | 21 min |
| in 15 % der Fälle länger als | 37 min | 30 min |

- Die reine Bewegung dauert nur rund 4 Minuten zum Öffnen und etwa doppelt so lang zum Schließen [Q21, aus Wikipedia]. Der Rest ist Räumen der Straße, Durchfahrt und Warten auf das Schiff (Ableitung).
- **Stau:** neun beobachtete Öffnungen, 250 bis 1.270 m. Für 2030 rechnet die Untersuchung damit, dass die Schlange in der Morgenspitze schon nach 15 Minuten bis in den nächsten Kreisel reicht, wenn nur ein Viertel der Fahrer Umleitungen folgt [Q5]. Dann blockiert sie auch Verkehr, der gar nicht über die Brücke will.
- **Feste Öffnungszeiten gibt es nicht,** sie öffnet bei Bedarf [Q5].

### Bahnübergänge (Ableitung)

| Zug mit 740 m | 25 km/h | 10 km/h | 5 km/h |
|---|---|---|---|
| Übergang gesperrt, ohne Vorlauf der Schranke | 1 min 47 s | 4 min 26 s | 8 min 53 s |

In Duisburg soll ein Übergang nach etwa 7 Minuten wieder frei sein, an einer Stelle nach 5. Ein weiterer darf von 6 bis 9 und von 15 bis 18 Uhr gar nicht befahren werden [Q6]. Liegt der Übergang kurz vor dem Ladegleis, wo der Zug kriecht, wird es also eng.

### Weitere Störungen

- **Brücke defekt:** 2019 fiel die Rethebrücke nach einem Hydraulikschaden für die Straße aus [Q46]. Für 2027 sind zwei Bahnsperrungen von je acht Tagen geplant [Q47].
- **Alte Brücke:** Die Köhlbrandbrücke wird 2026 und 2027 an vielen Wochenenden voll gesperrt, einmal waren es 55 Stunden am Stück [Q65].
- **Zugunglück:** Zwei Züge der Hafenbahn stießen bei Altenwerder frontal zusammen. Hansaport und das Containerterminal waren zeitweise nicht erreichbar [Q73].
- **Schadwagen:** kommen auf ein eigenes Reparaturgleis, höchstens 48 Stunden, und dürfen in Hamburg nur zwischen 18 und 8 Uhr bewegt werden [Q1].
- **Baustellen:** 2025 war die Bahn zu zwei Hamburger Terminals wegen Brückenbaus unterbrochen [Q48].
- **Unfälle:** 1.022 im Jahr 2023 auf den Straßen im Hamburger Hafen [Q49]. Das sind fast drei am Tag.
- **Wetter:** nicht gesucht.

## 9. Personal

- **Bahn°:** Lokführer der Strecke, Rangierlokführer (oft per Funkfernsteuerung), Rangierer am Boden, Wagenmeister für die Prüfung, Fahrdienstleiter im Stellwerk, Kranführer.
- **Straße°:** ein Fahrer je Lkw, dazu Torpersonal. Viele Tore sind automatisiert.
- **Arbeitszeiten am Terminal:** Der Bahnhof am Burchardkai läuft montags bis freitags von 6:50 bis 3:30 Uhr, samstags bis 18 Uhr, sonntags durch bis Montag früh [Q35]. Rund um die Uhr ist also nicht selbstverständlich.
- **Bahnübergang ohne Technik:** In Duisburg sichert ein Posten den Übergang [Q6]. Das ist ein schönes Detail für kleine Häfen.

**Lenk- und Ruhezeiten in der EU** [Q50]

| Regel | Wert |
|---|---|
| Pause | nach 4,5 Stunden Fahrt 45 Minuten, teilbar in 15 und 30 |
| Lenkzeit am Tag | 9 Stunden, zweimal pro Woche 10 |
| Ruhezeit am Tag | 11 Stunden, dreimal zwischen zwei Wochenruhen 9 |
| Wochenruhe | 45 Stunden, nicht in der Kabine |

Wer nach einer langen Anfahrt am Hafen ankommt, darf also womöglich nicht weiterfahren und braucht einen Stellplatz. Der fehlt oft: Die Plätze in Hamburg waren 2023 im Schnitt zu 95 % belegt, nachts zu über 100 %, weil Fahrer auch daneben parken [Q49]. Deutschlandweit fehlen laut ADAC über 20.000 Stellplätze [Q77].

## 10. Anschlüsse

- **Kartenrand:** Jede Strecke hat dort eine begrenzte Aufnahme. Hamburg bewältigt rund 210 Züge und 5.600 Wagen am Tag [Q7], also im Schnitt 27 Wagen je Zug (Ableitung).
- **Länge der Zufahrt:** Von einer Seite dürfen in den Bahnhof Hamburg Süd nur Züge bis 690 m [Q1], in den Duisburger Hafen bis 560 m, zum Logport II bis 638 m [Q6]. In Hohe Schaar gehen nach Anmeldung bis 835 m [Q1].
- **Straße:** 2023 fuhren je Werktag rund 16.100 Lkw und 59.000 Pkw in den Hamburger Hafen ein [Q49]. **Pkw sind also fast viermal so viele wie Lkw.** Darunter ist auch Durchgangsverkehr, der mit dem Hafen nichts zu tun hat°.
- **Gleisnetz Hamburg:** rund 300 km öffentliche Hafenbahn [Q51], 2015 mit 850 Weichen. Dazu 130 Gleisanschlüsse mit 160 km in Firmenbesitz [Q11]. Bahnhöfe der Hafenbahn: Hohe Schaar, Hamburg Süd, Alte Süderelbe (seit 1995, mit auffälligem Stellwerksturm) und Dradenau [Q1, Q69].

## 11. Geld

| Was | Wer zahlt wem | Einheit | Quelle |
|---|---|---|---|
| Grundentgelt Hafenbahn | Bahnunternehmen an Hafenbahn | Pauschale je Unternehmen | [Q52] |
| Nutzungsentgelt | ebenso | je Nutzung, z. B. für den Ablaufberg | [Q7, Q52] |
| **Standgeld im Gleis** | ebenso | nach Zeit, wichtige Gleise kosten mehr | [Q7] |
| Rabatte | ebenso | für leise Wagen und Loks mit Rußfilter | [Q7] |
| Übergabe an Lkw oder Bahn | Kunde an Terminal | 182,10 € je Container (HHLA) | [R02] |
| Straßen im Hafen | nicht gefunden | | |

- **Das Standgeld ist die interessanteste Regel:** Wer trödelt, zahlt. In Hamburg soll das die Gleise frei halten [Q7].
- **Baukosten:** Zwei Krane und zwei Gleise am Burchardkai kosteten 13 Mio. € (2019) [Q9]. Weitere Preise gehören zu R14.

## 12. Drei echte Anlagen

**Burchardkai, Hamburg: Bahnhof direkt am Terminal**
- Zehn Gleise in zwei Gruppen zu fünf, je Gruppe zwei Krane. Jedes Gleis nimmt einen 740-m-Zug auf. 850.000 TEU im Jahr [Q9, Q35].
- **Warum so:** Zwei Krane je Gruppe können zwei Züge gleichzeitig bearbeiten oder sich bei einem ablösen. Fällt eine Gruppe aus, läuft die andere weiter (Ableitung).
- **Ein Bahnübergang mit Ampel** liegt direkt an der Einfahrt. Züge werden hineingeschoben, die Krane dürfen währenddessen weiterarbeiten, nur nicht an den fahrenden Wagen [Q35].

**Altenwerder, Hamburg: Bahnhof als letzte Schicht**
- Neun Gleise zu 720 m und vier Krane [R02]. 785.000 TEU im Jahr 2014 [Q53].
- **Warum so:** Vom Wasser zum Land folgen Brücken, Fahrzeuge, Lager, Lkw, Bahn [R02]. Kein Verkehrsmittel muss das andere kreuzen.

**Duisburg: gewachsener Binnenhafen**
- 25 km/h auf allen Gleisen, an vielen Kais 5. Enge Bögen bis 100 m Radius, Übergänge mit Posten, Sperrzeiten im Berufsverkehr. Längste Gleise 1.200 m [Q6].
- **Warum so:** Straßen, Betriebe und Gleise liegen seit langem durcheinander. Statt umzubauen, regelt man es mit Tempo, Uhrzeit und Personal (Ableitung). Genau diese Anmutung passt zum Tutorial-Hafen.

## 13. Aussehen und Geräusche

Farben der Rangierloks und Warntöne der Hafenfahrzeuge stehen in [R19].

- **Pfeifen:** Vor Übergängen ohne Technik gibt die Lok in Duisburg ein Achtungssignal [Q6].
- **Lichtzeichen:** Drei Übergänge am Containerterminal Ruhrort werden durch eine 13-teilige Lichtzeichenanlage gesichert [Q6].
- **Hemmschuhe:** Abgestellte Wagen werden in beide Richtungen gesichert [Q6]. Ein kleines, sichtbares Detail.
- **Schienen in der Straße:** Rillenschienen, die Lkw überfahren können, sind in Häfen üblich°.
- **Klang°:** Puffer, die beim Anfahren nacheinander klacken. Quietschen in engen Bögen. Schlagen über Weichen und Schienenstöße. Zischen beim Lösen der Bremsen. Flachstellen als gleichmäßiges Klopfen.
- **Was sich bewegt°:** Weichenzungen, Signale, Schranken, Rangierer auf dem Trittbrett, Brückenklappen mit Blinklicht.

## 14. Härtefälle

1. **Der Zug ist länger als das Gleis.** Er muss geteilt werden, und beide Hälften brauchen einen Platz.
2. **Ein Zug steht in drei Abschnitten zugleich** und sperrt Weiche und Bahnübergang hinter sich.
3. **Die Lok ist eingesperrt,** weil das Umfahrgleis belegt ist.
4. **Ein Zug für drei Terminals.** Wagen sind eigene Objekte mit eigenem Ziel, der Zug ist nur ihre momentane Verbindung.
5. **Der Zug fährt ab, obwohl Container fehlen.** Sie brauchen einen neuen Plan, die Plätze bleiben leer.
6. **Vorn beladen, hinten noch voll:** Ein Zug wird gleichzeitig entladen und beladen.
7. **Vollsperrung durch Verklemmung:** Zug A wartet auf Gleis B, Zug B auf Gleis A. Auf Schienen kann niemand ausweichen. Das ist strenger als bei Lkw ([R05], Verklemmung).
8. **Schlange vor der Brücke reicht in die nächste Kreuzung** und hält Verkehr auf, der woanders hin will.
9. **Der Lkw bringt und holt.** Ein Besuch hat zwei Sendungen und zwei Orte im Terminal.
10. **Der Lkw kommt zu früh oder zu spät.** Er existiert schon, darf aber nicht hinein. Wo steht er?
11. **Der Fahrer muss Pause machen.** Fahrzeug da, Fahrer fehlt.
12. **Schadwagen:** Ein Wagen fällt aus dem Zug, seine Ladung steht auf dem Reparaturgleis.
13. **Der Spieler baut ein Gleis um, auf dem ein Zug steht.**
14. **Lokwechsel:** Derselbe Zug hat nacheinander zwei Loks, und die Streckenlok muss irgendwo warten.
15. **Bewegliche Brücke mit Vorrang:** Schiff, Zug und Lkw wollen gleichzeitig. Bahn und Straße können auf derselben Brücke liegen oder auf getrennten.
16. **Eine Brücke verliert Traglast,** und ein Teil der Lkw braucht ab sofort einen anderen Weg.
17. **Das Binnenschiff besucht sechs Terminals** und lädt überall nur wenig. Seine Ladung ist nie auf einmal vollständig.

## 15. Fürs Spiel

### Entscheidungen des Spielers

| Frage | Was dahintersteckt |
|---|---|
| Wo kommt der Bahnhof hin? | Er ist riesig und gerade, später lässt er sich kaum verlegen |
| Kurzes oder langes Gleis? | Kurze Gleise sind billig, dafür muss jeder Zug geteilt werden |
| Übergang, Brücke oder Unterführung? | billig und störend oder teuer und ungestört |
| Wie viele Vorstellgleise? | Sie bringen selbst kein Geld, ohne sie steht das Terminal |
| Zeitfenster für Lkw? | glättet Spitzen, braucht einen Parkplatz davor |
| Wohin mit den Wartenden? | Parkplatz im Hafen oder Schlange auf der Straße |

### 💬 Vorschlag: feste Werte

Angenommen und abgerundet, damit man damit rechnen kann. „Beleg“ zeigt, wie sicher der Wert ist.

| Größe | Wert im Spiel | Beleg |
|---|---|---|
| Containerwagen | 27 m, 4 TEU | gut |
| Voller Zug | 26 Wagen, 104 TEU, 715 m mit Lok | abgeleitet, passt zu Hamburg |
| Kurzer Zug für den Anfang | 10 Wagen, 40 TEU, 290 m | gesetzt |
| Tempo auf Hafengleisen | 25 km/h, im Terminal 5 | gut, Duisburg und Burchardkai |
| Kleinster Bogen | 150 m, mit kleiner Rangierlok und kurzen Wagen 100 m | gut |
| Weiche | 27 m, Winkel 6,3° | gut |
| Gleisabstand | 4,5 m | gut |
| Steigung | Ladegleis eben, sonst höchstens 2 % | gut |
| Zug vor und nach dem Umschlag | je 2 Stunden, später mit Technik 1 | gut, unterer Wert aus Hamburg |
| Weiteres Terminal | 2 Stunden mehr | gut |
| Vorstellgleise | 1 je Ladegleis, 2 ohne jede Wartezeit | abgeleitet |
| Bahnkran | 20 Bewegungen pro Stunde | gut, drei Angaben |
| Fahrbahn für zwei Lkw | 6,5 m, für den Hafen 7 m | 6,5 m gut, 7 m gesetzt |
| Wendeplatz | 26 m Durchmesser | **Annahme** |
| Lkw in der Spitzenstunde | doppelt so viele wie im Schnitt | gut |
| Lkw am Tor | 2 Minuten | eine Quelle |
| Lkw im Terminal, wenn alles läuft | 45 Minuten, soll sich aus Weg und Kran ergeben | gut |
| Zeitfenster | 1 Stunde | gut |
| Klappbrücke | 20 Minuten gesperrt | gut, eine Untersuchung |
| Ein Zug spart | 140 Lkw-Besuche | abgeleitet |

**Beim Vorspulen:** Eine Brückenöffnung von 20 Minuten dauert auf der höchsten Stufe (Faktor 30) 40 Sekunden, ein Zugaufenthalt von 12 Stunden 24 Minuten. Beides lässt sich gut beobachten.

### 💬 Vorschlag: So baut man einen Bahnhof

1. **Gleisgruppe aufziehen** wie eine Zone: Zahl der Gleise und Länge ziehen, das Spiel setzt die Weichen an beiden Enden. Beim Ziehen steht dabei, welcher Zug hineinpasst: „reicht für 24 Wagen“.
2. **Rolle zuweisen:** Ladegleis, Vorstellgruppe, Abstellgleis, Umfahrgleis. Das Spiel warnt, wenn eine Lok nicht mehr herauskäme.
3. **Einzelne Gleise** zieht man frei, wie Straßen. Zu enge Bögen werden rot und nennen den nötigen Radius.
4. **Signale setzt das Spiel selbst.** Wer will, kann sie verschieben. Pflicht darf das nicht sein, denn an Signalen scheitern in anderen Spielen viele°.

### 💬 Vorschlag: Regeln gegen Stillstand

- Kein Zug fährt aus der Vorstellgruppe los, bevor sein Zielgleis und der Weg dorthin frei sind. Damit ist Härtefall 7 fast ausgeschlossen.
- Kein Lkw fährt auf einen Bahnübergang oder in eine Kreuzung, die er nicht wieder verlassen kann ([R05]).
- Ist die Vorstellgruppe voll, wartet der nächste Zug am Kartenrand, und eine Meldung sagt warum.
- Übergänge bekommen eine Einstellung „keine Züge von … bis …“ nach dem Vorbild aus Duisburg.

### 💬 Vorschlag: Den Superhafen entlasten

1. **Zusammenlegen von Bringen und Holen** als Regel am Tor. Halbiert im besten Fall die Lkw.
2. **Zeitfenster,** um die Spitze zu kappen. Die Rechenzeit richtet sich nach der Spitze, nicht nach dem Durchschnitt.
3. **Bahn und Binnenschiff,** siehe Tabelle in Abschnitt 6.
4. **Lagerplatz im Hinterland** als spätes Ausbauziel: Container fahren gebündelt per Zug dorthin, und die Lkw holen sie außerhalb der Karte ab.

### Tiefe im Spiel

| Voll | Einfach | Nur Kulisse | Weglassen |
|---|---|---|---|
| Gleise, Weichen, Bögen, Zuglänge | Wagenprüfung und Bremsprobe als feste Zeit | Wagenmeister, Hemmschuhe, Signale | Streckenklassen, Zugsicherung |
| Vorstellgruppe und Ladegleis | Lenkzeiten: Fahrer brauchen einen Parkplatz, mehr nicht | Raststätte mit parkenden Lkw | genaue Pausenregeln |
| Tor, Zeitfenster, Parkplatz | Schadwagen als seltene Störung | Pkw der Beschäftigten | Datenmeldungen, Wagenlisten |
| Übergänge und bewegliche Brücken | Rangieren mit fertigen Abläufen statt von Hand | Ablaufberg | Steuern jeder einzelnen Weiche |

### Was Spaß macht

- **Dem Zug beim Zerlegen zusehen.** Eine Rangierlok, die drei Gruppen an drei Terminals verteilt, erklärt sich von selbst.
- **Der erste ganze Zug ohne Teilen** nach dem Umbau. Ein Moment, auf den man lange hinbaut.
- **Die Brücke geht hoch,** auf der einen Seite stehen 40 Lkw, in der Mitte zieht ein Schiff durch.
- **Eine Zahl am Bahnhof:** „heute 380 Lkw gespart“. Kurz, belegt und sofort verständlich.

### Fragen an Leon

1. Darf ein Terminal ohne Vorstellgruppe auskommen, solange nur ein Zug am Tag fährt? Mein Vorschlag: ja, damit der Einstieg leicht bleibt.
2. Sollen Züge auch über einen zweiten Kartenrand hinausfahren können? Dann braucht es keine Kehre, dafür mehr Strecke.
3. Sollen Pkw der Beschäftigten echten Verkehr machen? In Hamburg sind sie die Mehrheit, für die Rechenzeit sind sie Ballast. Mein Vorschlag: wenige, nur zum Schichtwechsel und als Kulisse.

## 16. Nicht gefunden, unsicher, Gegenprobe

### Korrigiert gegenüber dem ersten Durchgang

- **Stau vor der Rethebrücke nach 15 Minuten** ist eine Prognose für 2030 und keine Beobachtung. Außerdem reicht er bis in einen Kreisel, nicht bis zu einer Kreuzung.
- **Morgenspitze der Lkw:** vorher aus einer einzelnen Zählung an der Rethe abgeleitet, jetzt aus dem Verkehrsbericht für den ganzen Hafen. Das Ergebnis ist fast gleich, knapp das Doppelte.
- **Steilste Gleise in Duisburg:** 29 statt 20 ‰. Die zweite Hälfte des Dokuments fehlte.
- **Zugbehandlung:** Die Annahme von 1 Stunde davor und danach war zu kurz. Hamburg plant mindestens 2.
- **Bahnkran mit 20 Bewegungen pro Stunde** war eine Annahme und ist jetzt belegt.

### Nicht gefunden

- **Wendekreis** des Sattelzugs und Eckradien an normalen Kreuzungen. Die Richtlinie selbst ist kostenpflichtig, das ausgewertete Merkblatt nennt keine Werte
- Dauer von Lokwechsel und Wagenprüfung einzeln. Im Spiel stecken sie in den 2 Stunden davor und danach
- Planungsregel für das Verhältnis von Vorstell- zu Ladegleisen. Ersatz: Ableitung in Abschnitt 5.2
- Länge des Autotransportwagens, Zuladung von Talns, eigene Maße von Kipper, Silozug und Tankzug (R06, R07, R18)
- Beladedauer eines Schüttgutzugs
- Lkw je Stunde und Torspur, Durchlaufzeit in Hamburg
- Gefahrgutwege auf der Straße, Tankstellen und Raststätten im Hafen
- Anteile der Verkehrsträger in Shanghai
- Kosten je Meter Gleis, Weiche, Straße, Brücke (R14)

### Unsicher

- **1,6 TEU je Container** ist eine Annahme. Eine US-Studie rechnet mit 1,75 [Q71]. Damit sinken Containerzahl und Fahrten um rund 9 %.
- **Rotterdams Aufenthalt der Binnenschiffe** stammt aus einer Abschlussarbeit, deren Jahr nicht erkannt wurde.
- **Verkehr an der Rethe:** 3.300 Fahrzeuge am Tag nach der Untersuchung, 7.000 nach der Hafenbehörde [Q23], 11.000 in älteren Berichten [Q54]. Die einzige datierte Zählung betrifft nur eine Fahrtrichtung [Q5], das könnte einen Teil erklären. Für die Sperrdauer spielt es keine Rolle.
- **Bremsprobe:** 45 und 90 Minuten aus zwei Artikeln desselben Herstellers. Er verkauft die automatische Lösung.
- **Zahlen des US-Fuhrverbands** [Q70] stammen von einer Interessengruppe.
- **Lkw-Parkplätze:** Einzelzahlen von 2016, eine heutige Gesamtzahl fehlt.
- **Mittelwerte für Lkw, Zug und Schiff** gelten für den deutschen Fernverkehr, nicht für Häfen.

### Widerspruch zu früheren Dokumenten

- **R01 nennt für Hamburg über 2.300 Güterzüge pro Woche,** also rund 330 am Tag, aus einer älteren Quelle. Die Hafenbahn nennt rund 210 am Tag [Q7, Q51]. 2015 waren es 58.300 im Jahr [Q72], also rund 230 je Werktag. Hier gilt die Hafenbahn. R01 sollte angepasst werden.
- **R15** fragt in Abschnitt 11 nach den Bahnhöfen der Hafenbahn. Die Namen stehen jetzt in Abschnitt 10. Eine Übersichtskarte der Hafenbahn mit allen Gleisgruppen gibt es in [Q69], ihre Größe wurde nicht ausgewertet.
- **R15 und die Köhlbrandbrücke:** Neu ist die Sperrung für Schwertransporte über 44 t seit Mai 2026.
- **Konzept, Abschnitt 8:** „Ein Zug ersetzt Dutzende Lkw“ stimmt. In Besuchen gerechnet sind es bis zu 140.
- **Konzept, Abschnitt 9:** Güterzug bis 740 m stimmt als Regelfall. In Hamburg fahren nach Anmeldung auch 835 m, am Terminal wird mit 720 m geplant.

### Gegenprobe der zehn wichtigsten Zahlen

| Nr. | Zahl | Wie geprüft | Ergebnis |
|---|---|---|---|
| 1 | Zug 9 bis 15 Stunden im Hafen | Quelle erneut geöffnet, Summen nachgerechnet | bestätigt |
| 2 | 210 Züge, 5.600 Wagen am Tag | Hafenbahn und Hafen Hamburg Marketing | stimmt überein |
| 3 | Bahnanteil Hamburg rund 50 % | Hafenbahn (2022) und Verbandspapier (2024) | stimmt überein |
| 4 | 70 Einheiten hin, 70 zurück je Zug | Dokument im zweiten Durchgang geöffnet | bestätigt, es sind Höchstwerte |
| 5 | Kleinster Bogen 140 m | Verordnungen aus drei Bundesländern, nur Auszüge | stimmt überein |
| 6 | Weiche 27,1 m, 1:9, 40 km/h | Uni Wuppertal und Fachbuch, nur Auszüge | Teilmaße gleich |
| 7 | Tempo 25 km/h, am Ende 5 | Duisburg erneut geöffnet, dazu Burchardkai | bestätigt, zwei Quellen |
| 8 | Klappbrücke sperrt 23 Minuten, Mittelwert 21 | Quelle erneut geöffnet | bestätigt, 614 Öffnungen, eine Quelle |
| 9 | Bahnkran 20 pro Stunde | Studie, Kranführer, eigene Rechnung | passt zusammen |
| 10 | Zug ersetzt 45 bis 52 Lkw, Schiff 92 bis 150 | Bundestag, Allianz pro Schiene, Ministerium, Hafen Hamburg (rund 50) | gleiche Größenordnung |

Fünf der zehn wurden in der Quelle selbst nachgesehen (1, 4, 7, 8 und bei 9 die Studie), die anderen nur zwischen mehreren Quellen verglichen.

**Ein dritter Durchgang ist aus meiner Sicht nicht nötig.** Der Wendekreis lässt sich im Spiel durch Ausprobieren festlegen, die übrigen Lücken gehören zu R06, R07, R14 und R18.

## 17. Quellen

Alle abgerufen am 2026-12-27. **Ausgewertet** = Dokument aufgerufen und gezielt nach Zahlen durchsucht, nicht Wort für Wort gelesen. **Auszug** = nur der von der Suche gelieferte Textausschnitt.

| Nr. | Quelle | Herausgeber, Jahr | Gelesen |
|---|---|---|---|
| Q1 | [Nutzungsbedingungen Hafenbahn, Betrieblicher Teil](https://hamburg-port-authority.de/fileadmin/system/download/hafenbahn/de/Downloads_Hafenbahn/HPA-NBS-BT_ab_01.01.2025_final_V.1.1.pdf) | Hamburg Port Authority (HPA), 2025 | ausgewertet |
| Q2 | [Truck Drayage Productivity Guide, Kapitel 5](https://www.nap.edu/read/14536/chapter/6) | National Academies, USA, Jahr im Auszug nicht genannt | Auszug |
| Q3 | [Keine Lkw-Abfertigung mehr ohne Slot](https://logistik-heute.de/news/hafen-hamburg-keine-lkw-abfertigung-mehr-ohne-slot-14360.html) | Logistik heute, 2017 | Auszug |
| Q4 | [Keine Lkw-Abfertigung mehr ohne Slot](https://transport-online.de/news/hafen-hamburg-keine-lkw-abfertigung-mehr-ohne-slot-11651.html) | Transport online, 2017 | Auszug |
| Q5 | [Verkehrsuntersuchung Anschlussstelle Hohe Schaar und Rethebrücke](https://www.uvp-verbund.de/documents-ige-ng/igc_hh/B4945C0F-7400-4E13-9013-67D3C02E0277/UL-22.2_VU_%20AS_HH-Hohe-Schaar_Rethebr%C3%BCcke_2018-10-19.pdf) | Planungsunterlage zur A 26, 2018 | ausgewertet |
| Q6 | [Sammlung betrieblicher Vorschriften](https://duisport.de/wp-content/uploads/2025/11/SbV-duisport-2025.pdf) | duisport, 2025 | ausgewertet |
| Q7 | [Die Hamburger Hafenbahn](https://tu-dresden.de/bu/verkehr/ibv/ressourcen/dateien/bsk/2023_Hamburger-Hafenbahn.pdf) | Vortrag der Hafenbahn an der TU Dresden, 2023, Werte 2022 | ausgewertet |
| Q8 | [Übergreifende Regelungen Bahnabfertigung](https://www.hamburg-port-authority.de/fileadmin/system/download/hafenbahn/de/Nutzungsbedingungen_Hafenbahn/UEbergreifende_Regelungen_Bahnabfertigung_Stand_01.01.2026.pdf) | HPA, 2026 | ausgewertet |
| Q9 | [Ausbau des Containerbahnhofs Burchardkai](https://www.verkehrsrundschau.de/nachrichten/transport-logistik/hafen-hamburg-ausbau-des-containerbahnhofs-am-burchardkai-abgeschlossen-2978668), [zweiter Bericht](https://transport-online.de/news/ausbau-am-burchardkai-abgeschlossen-13369.html) | VerkehrsRundschau, Transport online, 2019 | Auszug |
| Q10 | [Doppelspiele eines Portalkrans](https://tore.tuhh.de/bitstreams/a7386abe-f07d-4d3e-80c9-1bfa525b522a/download) | TU Hamburg, 2024 | Auszug |
| Q11 | [Port of Hamburg Magazine 4/2015](https://epub.sub.uni-hamburg.de/epub/volltexte/2016/52333/pdf/FINAL_PoH_Magazine_4_15_DE.pdf) | Hafen Hamburg Marketing, 2015 | Auszug |
| Q12 | [HHLA optimiert Lkw-Abfertigung](https://www.verkehrsrundschau.de/nachrichten/transport-logistik/hhla-optimiert-lkw-abfertigung-2997301) | VerkehrsRundschau, um 2017 | Auszug |
| Q13 | [Hafenlage 17. bis 23. Juli 2025](https://mykn.kuehne-nagel.com/news/article/shipping-news-port-disruptions-week3025) | Kühne+Nagel, 2025 | Auszug |
| Q14 | [Hafenlage 6. bis 11. September 2025](https://mykn.kuehne-nagel.com/news/article/port-operational-update-week3725) | Kühne+Nagel, 2025 | Auszug |
| Q15 | [Turn Times in Los Angeles und Long Beach](https://www.porttechnology.org/news/global-trade/la_long_beach_triumph_with_turn_times/) | Port Technology, 2016 | Auszug |
| Q16 | [Slot booking](https://hhla.de/en/customers/truck-info/slot-booking) | HHLA | Auszug |
| Q17 | [Studie zur Binnenschifffahrt im Hafen Rotterdam](https://repository.tudelft.nl/file/File_0a99037f-7697-4092-b3db-e53b5e1a00f9) | Abschlussarbeit, TU Delft, Jahr nicht erkannt | Auszug |
| Q18 | [Umschlagtechnik im Kombinierten Verkehr](https://publikationen.bibliothek.kit.edu/129696/2552) | KIT, ältere Arbeit | Auszug |
| Q19 | [Bauinformationen August 2026](https://www.hamburg-port-authority.de/fileadmin/system/download/hafenbahn/de/Downloads_Hafenbahn/20260827_Bauinformationsveranstaltung_August.pdf) | HPA, 2026 | Auszug |
| Q20 | [Der MegaHub Lehrte](https://assets.new.siemens.com/siemens/assets/api/uuid:760ffd8e-5f85-409f-9d33-19e310999739/siemens-mobility-der-megahub-lehrte-eine-vision-wird-realitat-ei.pdf) | Eisenbahningenieur, 2021 | Auszug |
| Q21 | [Rethe-Klappbrücke](https://structurae.net/de/bauwerke/rethe-klappbruecke) | Structurae mit Text aus Wikipedia. Schwache Quelle | Auszug |
| Q22 | [Kattwykbrücke](https://structurae.net/de/bauwerke/kattwykbruecke-2020) | Structurae mit Text aus Wikipedia. Schwache Quelle | Auszug |
| Q23 | [Eröffnung der Rethebrücke](https://www.hamburg-port-authority.de/fileadmin/system/press/de/171215_PM_Eroeffnung_Rethebruecke.pdf) | HPA, 2017 | Auszug |
| Q24 | [Güterfernverkehr im Vergleich, WD 5-166/24](https://www.bundestag.de/resource/blob/1042782/WD-5-166-24-pdf.pdf) | Wissenschaftliche Dienste des Bundestags, 2024, nach Umweltbundesamt 2020 | ausgewertet |
| Q25 | [Umweltfreundlicher Güterverkehr](https://www.umweltbundesamt.de/daten/umweltindikatoren/indikator-umweltfreundlicher-gueterverkehr) | Umweltbundesamt | Auszug |
| Q26 | Datenblätter [Sggrs(s) 80](https://www.vtg.com/fileadmin/VTG/Dokumente/waggon_datenblaetter/Containerwagen-Sggrs_s_80.pdf), [Sggrs(s) 80 I71](https://www.vtg.com/fileadmin/user_upload/Containerwagen-Sggrs_s_80-I71.080D.pdf), [Sggns(s) 80](https://a.storyblok.com/f/293270691037764/x/3e3fb00d1c/containerwagen-sggns_s_80-i41-080d_bearbeitet.pdf), [Sggmrs(s) 90](https://www.vtg.com/fileadmin/VTG/Dokumente/waggon_datenblaetter/Containerwagen-Sggmrs_s_90.pdf), [Sggrrs 2×40](https://vtg.com/fileadmin/VTG/Dokumente/waggon_datenblaetter/Modularer-Gueterwagen-Sggrrs_2x40.pdf), [Sgmmns 47](https://a.storyblok.com/f/293270691037764/x/a61f9379e8/containerwagen-sgmmns_s__47_bearbeitet.pdf), [Ermewa Sggrss 80](https://leberek.github.io/EC_Application-Guide-1.0/Content/Resources/PDFSourceFiles/Container-Sggrss-80-3-bogies-3.pdf) (Kopie) | VTG, Ermewa | Auszug |
| Q27 | [Sdggmrss](https://www.railcargo.com/en/dam/jcr:5a212126-c51b-441f-9f90-edcb1ffc005e/sdggmrss-fs.pdf), [Sdggmrs(s) Twin](https://a.storyblok.com/f/293270691037764/x/9981791ad8/taschenwagen-sdggmrs_s_-twin-t72-096d.pdf) | Rail Cargo Group, VTG | Auszug |
| Q28 | [60-Fuß-Containertragwagen, mit Vergleich zum Falns](https://www.railcargo.com/cs/dam/jcr:b7581cf1-b3a5-49e8-a55c-5984657e3ab9/60ft-containertragwagen.pdf) | Rail Cargo Group | Auszug |
| Q29 | [Intelligente Lösungen](https://epub.sub.uni-hamburg.de/epub/volltexte/2015/40567/pdf/hhla_intelligente_loesungen.pdf) | HHLA, um 2015 | Auszug |
| Q30 | [Lang-Lkw auf Rastanlagen, V 296](https://opus4.hbz-nrw.de/opus45-bast/files/1787/V296_barrierefreies_ELBA_Final.pdf), [Bemessungsfahrzeuge, V 331](https://opus4.hbz-nrw.de/opus45-bast/files/2440/V331_Anhang_1_barrFrei.pdf) | Bundesanstalt für Straßenwesen | Auszug |
| Q31 | Verordnungen für Anschlussbahnen: [NRW](https://recht.nrw.de/lrgv/rechtsverordnung/12102013-verordnung-ueber-den-bau-und-betrieb-von-anschlussbahnen-boa/), [Bayern](https://www.gesetze-bayern.de/Content/Pdf/BayEBOA?all=True), [Rheinland-Pfalz](https://lbm.rlp.de/fileadmin/lbm/Themen/Verkehrsrecht/Dokumente/Schienenverkehr/Verordnung_Bau_und_Betrieb_Anschlussbahnen.pdf) | Länder | Auszug |
| Q32 | [Eisenbahn-Bau- und Betriebsordnung](https://buzer.de/gesetz/1420/b26959.htm), Neigungen auch in [Beleg Bahnhofsentwurf](https://tu-dresden.de/bu/verkehr/ibv/gvb/ressourcen/dateien/download_gvb/belege/beleg-strecken--und-bahnhofsentwurf_ap.pdf) | Bund, TU Dresden | Auszug |
| Q33 | [Formelsammlung Bahnverkehr](https://bahnsys.uni-wuppertal.de/fileadmin/bauing/bahnsys/Bahnverkehr_1_LuFG_Oeffentlicher_Verkehr_2011_FORMELSAMMLUNG_ZUR_VERTIEFUNG.pdf) | Universität Wuppertal, 2011 | Auszug |
| Q34 | [Fachbuchauszug, Tabelle 4.4 Grundformen von Weichen](https://files.hanser.de/Files/Article/ARTK_ZCO_9783446448940_0001.pdf) | Hanser Verlag | Auszug |
| Q35 | [Nutzungsbedingungen Burchardkai](https://hhla.de/fileadmin/download/HHLA_Anlage_2_NBS_Betrieblicher_Teil_CTB.pdf) | HHLA | ausgewertet |
| Q36 | [Lehrbuchauszug zu Landstraßen](https://www.lehmanns.ch/media/80457042) | Fachbuch, 2014 | Auszug |
| Q37 | [Neubau der Rethebrücke](https://www.dbz.de/download/256912/Neubau_der_Rethebruecke.pdf) | Ingenieurbüro Grassl und HPA | Auszug |
| Q38 | [Arten von Kreisverkehren](https://shop.forum-verlag.com/media/0b/24/5c/1738076303/lp_1429_arten_kreisverkehr.pdf) | Forum Verlag, nach der Richtlinie für Stadtstraßen | Auszug |
| Q39 | [Bahnfracht gegen Lkw](https://www.drweb.de/bahnfracht-vs-lkw-ab-welcher-distanz-sich-die-schiene/) | Dr. Web, gibt Allianz pro Schiene wieder. Schwache Quelle | Auszug |
| Q40 | [Niedrigwasser am Rhein](https://www.ingenieur.de/technik/fachbereiche/verkehr/niedrigwasser-am-rhein-warum-zusaetzliche-lkw-sonntage-nur-begrenzt-helfen/) | ingenieur.de, 2026, nach Bundesverkehrsministerium | Auszug |
| Q41 | [Bahnanteile europäischer Häfen](https://provinciegroningen.bestuurlijkeinformatie.nl/Document/View/5fa24a29-d18c-4412-a9c0-5e634dcbe399) | Papier des europäischen Bahnverbands CER, Werte 2024 | Auszug |
| Q42 | [Verkehrsanteile der Nordseehäfen](https://www.uirr.com/news/mediacentre/2808.html) | UIRR, 2024 | Auszug |
| Q43 | [Hafenzahlen 2025](https://trans.info/rotterdam-antwerp-2025-458342) | trans.info, 2026 | Auszug |
| Q44 | [Weltbank zu Auslastung und Stau](https://trans.info/en/world-bank-container-terminals-capacity-congestion-514704) | trans.info, 2026 | Auszug |
| Q45 | [Nachttransporte in Rotterdam](https://repository.tudelft.nl/file/File_edce91c2-88e0-4047-8b3b-6aceb7534053) | Abschlussarbeit, TU Delft, um 2021 | Auszug |
| Q46 | [Retheklappbrücke wieder freigegeben](https://www.verkehrsrundschau.de/nachrichten/transport-logistik/retheklappbruecke-im-hafen-wieder-freigegeben-2976447) | VerkehrsRundschau, 2019 | Auszug |
| Q47 | [Bauinformationen Mai 2026](https://www.hamburg-port-authority.de/fileadmin/system/download/hafenbahn/de/Downloads_Hafenbahn/20260528_Bauinformationsveranstaltung_final.pdf) | HPA, 2026 | Auszug |
| Q48 | [Hafenlage 5. bis 10. Juli 2025](https://mykn.kuehne-nagel.com/news/article/shipping-news-port-disruptions-week28) | Kühne+Nagel, 2025 | Auszug |
| Q49 | [Straßenverkehrsbericht 2023](https://www.hamburg-port-authority.de/fileadmin/user_upload/Strassenverkehrsbericht2023.pdf) | HPA, 2024 | ausgewertet |
| Q50 | [Lenk- und Ruhezeiten](https://www.ihk.de/bodensee-oberschwaben/branchen/verkehrswirtschaft/beschaeftigung-im-verkehrsgewerbe/lenk-ruhe-und-arbeitszeiten-im-strassenverkehr-1940304), [Infoblatt der EU](https://www.ela.europa.eu/sites/default/files/2023-10/driving-resting-time-rules-infographic_DE.pdf) | IHK, Europäische Arbeitsbehörde | Auszug |
| Q51 | [Port Railway Transport Volume](https://www.hafen-hamburg.de/en/statistics/port-railway-transport-volume/) | Hafen Hamburg Marketing | Auszug |
| Q52 | [Liste der Entgelte Hafenbahn](https://hamburg-port-authority.de/fileadmin/system/download/hafenbahn/de/Downloads_Hafenbahn/HPA_LdE_01.01.2025.pdf) | HPA, 2025 | Auszug |
| Q53 | [Hinterland, Schiene](https://www.hafen-hamburg.de/en/hinterland/rail/) | Hafen Hamburg Marketing | Auszug |
| Q54 | [Rethehubbrücke wird gesperrt](https://www.verkehrsrundschau.de/nachrichten/transport-logistik/hafen-hamburg-rethehubbruecke-wird-gesperrt-3023699) | VerkehrsRundschau | Auszug |
| Q55 | [Betriebskennlinien für Portalkrane, Schlussbericht BePoT](https://www.bvl.de/files/1951/2125/2131/2133/Schlussbericht_BePoT.pdf) | TU Hamburg, um 2024. Teils Simulation | ausgewertet |
| Q56 | [Spätschicht auf dem Portalkran](https://www.eurotransport.de/logistik/spedition-und-logistik/umschlag-spaetschicht-auf-dem-portalkran/) | eurotransport | Auszug |
| Q57 | Bremsprobe: [45 Minuten](https://pjm.co.at/en/wp-content/uploads/sites/2/2021/04/EI_ABP0421web.pdf) und [90 Minuten](https://pjm.co.at/en/wp-content/uploads/sites/2/2021/03/BahnManager_ABP0121.pdf), [40 gegen 10 Minuten](https://sbbcargo.com/content/dam/internet/cargo/downloads/de/medien/cargo-medienmitteilungen/Automatische-Bremsprobe.pdf.sbbdownload.pdf), [bis 50 Minuten](https://www.computerwoche.de/a/deutsche-bahn-baut-ersten-digitalen-gueterbahnhof,3551273), [rund eine Stunde](https://transport-online.de/news/schienengueterverkehr-vdv-fordert-standards-fuer-digitale-automatische-kupplung-195165.html) | PJM (Hersteller), SBB Cargo, Computerwoche, Verkehrsverband VDV | Auszug |
| Q58 | Fahrbahnbreiten nach der Richtlinie für Stadtstraßen: [Bayern](https://mobilitaet.bayern.de/assets/stmi/vum/strasse/planung/49_einfuehrung_rast_20110209.pdf), [HafenCity Universität](https://www.hcu-hamburg.de/fileadmin/documents/REAP/BGS/BGS_2.0/250218_Planungshilfe_BGS2.0_Umwidmungen_Strassenraum.pdf) | Bayerisches Innenministerium 2009, HCU Hamburg 2025 | Auszug |
| Q59 | [Merkblatt zu Straßen für die Abfallsammlung](https://publikationen.dguv.de/widgets/pdf/download/article/259) | Deutsche Gesetzliche Unfallversicherung | ausgewertet |
| Q60 | [Verkehrserschließung, Bemessungsfahrzeuge](https://www.nauen.de/media/9835/05_verkehrserschliessung.pdf) | Stadt Nauen | Auszug |
| Q61 | Schüttgutwagen: [Falns 87 m³](https://www.vtg.com/fileadmin/VTG/Dokumente/waggon_datenblaetter/Hopper-Wagen-Falns-H42.087D.pdf), [Lastgrenzen dazu](https://a.storyblok.com/f/293270691037764/x/d5b9dcbb3d/hopper-wagen-falns-h42-087d_bearbeitet.pdf), [Falns-x](https://www.railcargo.com/sl/dam/jcr:19c6aa82-cd74-43a4-9103-441409b0dd06/falns-x-fs.pdf), [Eanos](https://www.railcargo.com/sl/dam/jcr:747382af-3b8d-4176-8b9e-7e337c8d3ac2/eanos-fs.pdf), [Eanos, Lastgrenzen](https://www.vtg.com/fileadmin/VTG/Dokumente/waggon_datenblaetter/Boxwagen-Eanos-B41.082D.pdf), [Talns](https://www.railcargo.com/pl/dam/jcr:6ff48b6d-569d-42a6-ac00-db47440e953b/talns-fs.pdf) | VTG, Rail Cargo Group | Auszug |
| Q62 | Kesselwagen: [Zacns 88 m³](https://wascosa.alpha.bag.ch/99-datenobjekte/wagenpark/Typenbl%C3%A4tter/de/kesselwagen/mineraloelkesselwagen/mutant_88m3_de_201707.pdf), [Zacns 95 m³](https://wascosa.alpha.bag.ch/99-datenobjekte/wagenpark/Typenbl%C3%A4tter/de/kesselwagen/mineraloelkesselwagen/Kesselwagen%20Wascosa%20%20Euro%20tank%20car%C2%AE%2C%20Za%28c%29ns_DE.pdf), [Zans 98 m³](https://a.storyblok.com/f/293270691037764/x/a1695333c7/mineraloelkesselwagen-m16-098d_zans_beschichtet_bearbeitet.pdf) | Wascosa, VTG | Auszug |
| Q63 | [200 neue Wagen für Autotransporte](https://transport-online.de/news/oebb-rail-cargo-group-200-neue-wagen-fuer-autotransporte-193597.html). Wagen je Zug: [BLG Autorail](https://www.verkehrsrundschau.de/nachrichten/transport-logistik/blg-autorail-verkehrsmengenentwicklung-verlaeuft-positiv-3014275) | Transport online, um 2026. VerkehrsRundschau, 2010 | Auszug |
| Q64 | [Faltblatt Lkw-Parkplätze](https://www.hamburg-port-authority.de/fileadmin/user_upload/flyer_lkw_Parkplaetze.pdf) | HPA, 2016 | Auszug |
| Q65 | Köhlbrandbrücke: [Sperrung über 44 t](https://www.verkehrsrundschau.de/nachrichten/transport-logistik/koehlbrandbruecke-fuer-schwertransporte-ueber-44-tonnen-gesperrt-3799947), [Papier der HPA](https://www.hamburg-port-authority.de/fileadmin/user_upload/bauprojekte/Koehlbrandbruecke/260528_Grundlagenpapier_KBB_A5.pdf), [Sperrwochenenden](https://trans.info/de/koehlbrandbruecke-vollsperrungen-2026-2027-499813), [55 Stunden](https://www.auto-motor-und-sport.de/verkehr/koehlbrandbruecke-in-hamburg-voll-gesperrt-nichts-geht-fuer-55-stunden-14-17-11/). Beispiel: [Transport der Sternbrücke](https://transport-online.de/news/schwertransport-xxl-lkw-rollen-durch-st-pauli-164643.html) | Fachpresse und HPA, 2025 und 2026 | Auszug |
| Q66 | [Schwerlast und Gefahrgut in Bremerhaven](https://www.rathaus.bremen.de/sixcms/media.php/13/top%2057_20230425_Schwerlast_und_Gefahrengut.pdf) | Senat Bremen, 2023 | Auszug |
| Q67 | [Verkehrsanteile Antwerpen 2021](https://de.statista.com/statistik/daten/studie/30596/umfrage/modal-split-fuer-den-hafen-von-antwerpen), [Straßenanteil](https://theloadstar.com/port-of-antwerp-bruges-can-help-shippers-get-your-boxes-off-the-roads) | Statista nach Hafen Antwerpen, The Loadstar | Auszug |
| Q68 | Erzzüge: [bis 6.600 t](https://hafen-hamburg.de/en/transportation/rail/), [bis 6.000 t](https://hhla.de/en/magazine/rail-port), [über ein Dutzend am Tag](https://hafen-hamburg.de/en/address/hansaport-hafenbetriebsgesellschaft-mbh-7950/) | Hafen Hamburg Marketing, HHLA | Auszug |
| Q69 | Hafenbahn: [Lokservicestelle](https://www.hamburg-port-authority.de/fileadmin/system/download/hafenbahn/de/Downloads_Hafenbahn/TL_Hafenbahn_Flyer_LSS_Digital_RZ_20230328.pdf), [Lokabstellplätze](https://www.hamburg-port-authority.de/fileadmin/system/download/hafenbahn/de/Downloads_Hafenbahn/240402_Flyer_Lokabstellung.pdf), [öffentliche Ladestellen](https://www.hamburg-port-authority.de/fileadmin/user_upload/HPA-NBS-BT_Anlage_9_ab_01.10.2020.pdf), [Karte der Gleisgruppen](https://www.hamburg-port-authority.de/fileadmin/system/download/hafenbahn/de/Downloads_Hafenbahn/Vertriebsthemen-Kombi_April2022.pdf), [Geschichte](https://www.hafen-hamburg.de/en/hinterland/tracks-with-tradition/) | HPA 2020 bis 2024, Hafen Hamburg Marketing | Auszug |
| Q70 | [Trucking Productivity Metrics](https://www.wita.org/wp-content/uploads/2021/02/WITA-Presentation.pdf) | Vortrag mit Daten des Fuhrverbands HTA, 2021. Interessengruppe | Auszug |
| Q71 | [Truck Drayage Productivity Guide, Kapitel 7](https://nap.nationalacademies.org/read/14536/chapter/8), [Beispielrechnung](https://nap.nationalacademies.org/read/14536/chapter/13) | National Academies, USA | Auszug |
| Q72 | [Daten und Fakten 2016](https://www.hafen-hamburg.de/site/assets/files/164648/hhm_d-f_2016_de-7.pdf) | Hafen Hamburg Marketing, Werte 2015 | Auszug |
| Q73 | [Head-on Collision of Two Trains](https://transport-online.de/en/news/hamburg-port-railway-head-collision-two-trains-partially-disrupts-rail-traffic-189354.html) | Transport online, Datum im Auszug nicht genannt | Auszug |
| Q74 | [Autozüge nach Bremerhaven](https://www.verkehrsrundschau.de/nachrichten/transport-logistik/blg-uebernimmt-e-h-harms-3020398) | VerkehrsRundschau | Auszug |
| Q75 | [Auf dem Thron](https://taz.de/Auf-dem-Thron/!879065/) | taz | Auszug |
| Q76 | [Faltplan Hafen Hamburg](https://www.hafen-hamburg.de/site/assets/files/377236/hhm_faltplan_d_rz_x3-4.pdf) | Hafen Hamburg Marketing, Werte um 2018 | Auszug |
| Q77 | [Lkw-Stellplätze](https://presse.adac.de/regionalclubs/hansa/lkw-parken-hansa.html) | ADAC Hansa | Auszug |

Dazu: [R01 Überblick](R01-ueberblick.md), [R02 Container](R02-container.md), [R03 Trockenes Schüttgut](R03-trockenes-schuettgut.md), [R05 Technik](R05-technik.md), [R15 Häfen und Kartendaten](R15-haefen-und-kartendaten.md), [R19 Fuhrpark](R19-fuhrpark.md).
