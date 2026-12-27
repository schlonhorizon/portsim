# R05 Technik: Engine, Simulation, Mehrspieler, Workshop

Stand 2026-12-27 · Bearbeitet von Claude · Auftrag: [AUFTRAEGE.md](AUFTRAEGE.md), Regeln: [README](README.md)

**Lesehilfe**

- `[Q1]` verweist auf die Quellenliste in Abschnitt 15.
- **Ableitung:** selbst gerechnet, mit Rechenweg.
- **Eine Quelle:** Die Zahl ist nicht unabhängig bestätigt.
- `💬 Vorschlag:` ist eine Empfehlung und keine Entscheidung.
- **Takt:** ein Rechenschritt der Simulation. **Faktor 30:** Der Betrieb läuft 30-mal so schnell wie in echt.
- Aussagen ohne Quellennummer und ohne diese Kennzeichnung sind allgemeine Einordnung.

## 1. Kurzfassung

- **Empfehlung: Godot 4 mit C#.** Die Simulation wird ein eigenes C#-Programmteil ohne jede Verbindung zu Godot. Muss die Engine später doch gewechselt werden, bleibt das Herz des Spiels erhalten. Das ist die wichtigste Versicherung gegen einen Neuanfang.
- **Godot ist nicht bewiesen, nur am besten begründet.** Ein veröffentlichtes Godot-Spiel mit vergleichbarer Last wurde nicht gefunden. Es gibt aber einen aktuellen Test mit 8.000 bewegten Figuren bei 81 Bildern pro Sekunde, allerdings auf einem Spitzenrechner [Q1]. Unity ist die Rückfallebene, Unreal scheidet eher aus.
- **Faktor 30 ist mit hunderten Fahrzeugen gut machbar.** Nach den Werten einer wissenschaftlichen Verkehrssimulation reicht ein einziger Prozessorkern bei 500 Fahrzeugen rechnerisch bis Faktor 160 [Q2]. Vorher macht das Auge nicht mehr mit: Ab etwa Faktor 60 bis 120 springt ein Lkw von Bild zu Bild um seine eigene Länge.
- **Der Superhafen ist die eigentliche Grenze.** Shanghai entspricht grob 3.000 bis 7.600 Geräten und Lkw gleichzeitig, das Dreifache davon 9.100 bis 22.900 (Ableitung). Das geht nur mit sparsamer Rechenweise, und die höchste Tempostufe wird dort vermutlich sinken.
- **Koop: Jeder rechnet alles selbst, übertragen werden nur Befehle.** So machen es Factorio und OpenTTD [Q3, Q4]. Vier oder acht Spieler sind für das Netz kein Unterschied. Die Grenze setzt der langsamste Rechner. Dafür muss die Simulation auf jedem Rechner exakt dasselbe ergeben, und das lässt sich nicht nachrüsten.
- **Zwei Uhren gehen über eine einzige Zahl,** mit einer Falle: Ankünfte, Fahrpläne und Lagerdauer müssen an der Betriebsuhr hängen. Sonst verdreifacht der Wert 3 die Last im Hafen.
- **Größte Lücken:** kein vergleichbares Godot-Spiel, keine eigene Messung, keine Werte für normale Spielerrechner. Das können nur die Tests in Abschnitt 11 klären.

## 2. Welche Last muss die Technik tragen?

Alles in diesem Abschnitt ist Ableitung aus R01 und R02, ergänzt um Zahlen aus Yangshan.

**Grundlagen**

- Shanghai: 55,1 Mio. TEU im Jahr, Hamburg 8,3 Mio. ([R01](R01-ueberblick.md))
- 10.000 TEU entsprechen rund 6.000 Bewegungen, also 1,67 TEU je Bewegung ([R02](R02-container.md))
- Yangshan: 103 Containerbrücken in Phase 1 bis 4 [Q5] bei 28,7 Mio. TEU (R01), also rund 279.000 TEU je Brücke und Jahr. Weltweit sind es 157.000 (R02).
- Yangshan Phase 4: 29 Brücken, 121 Lagerkrane, 155 autonome Fahrzeuge [Q6, Q7]. Je Brücke sind das 4,2 Lagerkrane und 5,3 Fahrzeuge. Altenwerder hat bis 6,8 Fahrzeuge je Brücke (R02).
- Verweildauer 3 bis 5 Tage (R02)

| Gleichzeitig vorhanden | Hamburg | Shanghai | Superhafen, dreimal Shanghai |
|---|---|---|---|
| Umschlag im Jahr | 8,3 Mio. TEU | 55,1 Mio. TEU | 165 Mio. TEU |
| Kranbewegungen pro Stunde | rund 570 | rund 3.800 | rund 11.300 |
| Containerbrücken | 30 bis 50 | 200 bis 350 | 590 bis 1.050 |
| Fahrzeuge zwischen Kai und Lager | 160 bis 360 | 1.050 bis 2.400 | 3.100 bis 7.200 |
| Lagerkrane | 130 bis 220 | 830 bis 1.500 | 2.500 bis 4.400 |
| Container im Lager | 33.000 bis 68.000 | 220.000 bis 450.000 | 660.000 bis 1,4 Mio. |
| Schiffe am Kai, die gerade arbeiten | 6 bis 10 | 38 bis 67 | 110 bis 200 |
| Lkw auf der Karte, Durchschnitt | 180 bis 570 | 1.200 bis 3.800 | 3.500 bis 11.300 |
| Fläche der Terminals | 3,5 km² | 23 km² | 69 km² |
| Kailänge | 5 km | 32 km | 97 km |

**Rechenweg**

- Brücken: Umschlag ÷ 279.000 bis 157.000. Fahrzeuge: Brücken × 5,3 bis 6,8. Lagerkrane: Brücken × 4,2.
- Lager, oberer Wert: alle Container gehen ins Hinterland und liegen 5 Tage. Unterer Wert: 3 Tage, 38 % werden umgeladen wie in Hamburg (R01). Umgeladene zählen zwei Bewegungen, liegen aber nur einmal.
- Schiffe: Bewegungen pro Stunde ÷ 100 (gut) bis ÷ 56,3 (Weltdurchschnitt, R02). Wartende Schiffe und Binnenschiffe kommen dazu.
- Lkw: **Annahme** eine Stunde Aufenthalt auf der Karte und eine Fahrt je Container. Oberer Wert: alles per Lkw. Unterer Wert: 62 % Hinterland, davon die Hälfte per Lkw. Zu Spitzenzeiten kann es ein Mehrfaches sein.
- Fläche und Kai: Altenwerder als Maßstab, 24.000 TEU je Hektar und 1.700 TEU je Meter (R02).

**Was daraus folgt**

- **Shanghai heißt rund 3.000 bis 7.600 bewegliche Geräte und Lkw,** der Superhafen 9.100 bis 22.900. Dazu kommen Züge, andere Frachtarten, Passagiere und Dienstfahrzeuge.
- **Container sind als Daten harmlos.** 1,4 Mio. im Lager und 200 voll beladene Riesenschiffe mit je rund 14.000 Containern ergeben 4,2 Mio. Mit 64 Byte je Container (Annahme) sind das rund 270 MB.
- **Auch die Kranarbeit ist harmlos.** 11.300 Bewegungen pro Stunde sind bei Faktor 30 rund 94 Entscheidungen pro echter Sekunde.
- **Teuer sind Verkehr und Bild.** Darum geht es in den nächsten Abschnitten.
- **Kartengröße:** 16 × 16 km sind 256 km². Das reicht für den Superhafen samt Wasser, Gleisen und Umland.

## 3. Engines im Vergleich

Stand Dezember 2026: Godot 4.8 (erschienen am 2026-12-10) [Q8], Unity 6.7 [Q9], Unreal 5.8 [Q10].

| Anforderung | Godot 4.8 | Unity 6 | Unreal 5.8 |
|---|---|---|---|
| **20.000 und mehr Container zeichnen** | Sammelobjekte (MultiMesh) zeichnen laut Doku bis zu Millionen gleicher Teile auf einmal. Ausblenden und Detailstufe gelten aber nur fürs ganze Paket [Q11, Q12]. Pakete muss man selbst klug zuschneiden | automatische Sammelzeichnung für normale Objekte [Q13], dazu die Datentechnik DOTS | Nanite: feine Geometrie und viele Objekte ohne handgemachte Detailstufen [Q14] |
| **Tausende Fahrzeuge** | direkt über die Zeichenschnittstelle, vorbei am Objektbaum. Dafür ausdrücklich vorgesehen [Q15] | DOTS, dafür gebaut | Mass. Das Verkehrssystem aus der Stadt-Demo ist kein offizieller Teil der Engine und wird voraussichtlich nicht weiterentwickelt [Q16] |
| **Formbares Gelände im Spiel** | nicht eingebaut. Zusatz Terrain3D: zur Laufzeit änderbar, bis 65,5 km Seitenlänge [Q17] | eingebautes Gelände, hier nicht geprüft | **eingebautes Gelände ist für Änderungen im fertigen Spiel nicht gedacht** [Q18, nur Forenbeiträge] |
| **Große Karte** | einfache Genauigkeit reicht für 16 × 16 km, siehe Abschnitt 7 | nicht geprüft | nicht geprüft |
| **Gleiche Ergebnisse auf allen Rechnern** | nicht zugesagt, mit eigener Simulation ohne Belang | mit DOTS auch zwischen verschiedenen Systemen möglich, offizielles Beispiel vorhanden [Q19] | Mass: laut Epic nur die Reihenfolge fest, mehr nicht geplant [Q16] |
| **Sprache** | GDScript, C#, C++ | C# | Blueprints, C++ |
| **Projektdateien für KI-Agenten** | Text | überwiegend Text | überwiegend binär |
| **Kosten** | keine | frei bis 200.000 US-Dollar im Jahr, darüber rund 2.310 US-Dollar je Platz und Jahr | 5 % vom Umsatz über 1 Mio. US-Dollar |

### Was für und gegen jede spricht

**Godot**

- **Dafür:** Text überall, keine Kosten, Erfahrung aus GRIDMASTER, schlanker Kern. Wer eine eigene Simulation mitbringt, braucht von der Engine vor allem Bild, Ton und Oberfläche.
- **Dagegen:** Vieles ist Handarbeit, vor allem Detailstufen, Pakete und Gelände. Das Rechnen des Bildes auf einem getrennten Prozessorfaden hat laut Doku noch mehrere bekannte Fehler [Q20]. Der eingebaute Leistungsmesser unterstützt laut einem Entwicklerteam nur GDScript und kein C# (eine Quelle, Forum) [Q21].

**Unity**

- **Dafür:** am meisten Vorbilder im Genre, z. B. Cities: Skylines 2 [Q22], Shapez 2 und Dyson Sphere Program [Q23].
- **Dagegen:** Cities: Skylines 2 zeigt, dass die fertige Technik nicht reicht, wenn sie nicht zusammenpasst. Das Studio baute Ausblenden, Skelettanimation und Texturnachladen selbst [Q22].
- **Schlechter Zeitpunkt:** Unity tauscht gerade seinen technischen Unterbau. 6.7 ist die letzte Version mit dem alten, 6.8 soll .NET 10 bringen [Q24, Q25]. Unity 7 liegt als Betaversion vor [Q9].

**Unreal**

- **Dafür:** das beste Bild aus der Nähe und Nanite gegen den Aufwand mit Detailstufen.
- **Dagegen:** Drei Kernpunkte von PORTSIM passen schlecht: formbares Gelände, gleiche Ergebnisse auf allen Rechnern und Arbeit mit KI-Agenten. Dazu kommt eine Voreinstellung von rund 2,16 Mio. internen Objekten. Satisfactory-Spieler stoßen mit großen Fabriken daran [Q26].

### Der einzige gefundene direkte Vergleich

Ein Einzelentwickler hat dieselbe Schlachtszene in Godot 4.7 und Unreal 5.8 gebaut: 8.000 Figuren, 300 Häuser, 4K-Auflösung [Q1]. **Eine Quelle, selbst gemessen, auf einer RTX 5090.**

| | Bilder pro Sekunde | Grafikspeicher |
|---|---|---|
| Godot, hohe Einstellungen | 81 | 3,1 GB |
| Unreal, auf Godots Funktionsumfang reduziert, ohne Nanite | 97 | 4,2 GB |
| Unreal, ebenso, mit Nanite | 72 | 5,4 GB |

- Die Bewegung der 8.000 Figuren kostete in C# nur etwa 1,1 ms pro Bild. Kampf und Wirtschaft sind darin **nicht** enthalten.
- Möglich wurde das durch 160 räumliche Pakete mit je drei Detailstufen und höchstens 1.748 Zeichenaufträgen.
- Ein gewöhnlicher Spielerrechner ist deutlich langsamer. Als Machbarkeitsbeleg taugt der Test, als Leistungsversprechen nicht.

## 4. Simulation getrennt vom Bild

### Grundregel

**Die Simulation kennt nur gleich lange Takte. Die Tempostufe bestimmt allein, wie viele davon pro echter Sekunde laufen.** Dann ist das Ergebnis auf jeder Stufe gleich, Staus eingeschlossen. Unitys Beispiel für gleiche Ergebnisse nennt den festen Zeitschritt als erste Bedingung [Q19].

Das Bild fragt nur ab, wo etwas gerade ist, und zeichnet Zwischenstände. Es verändert nie etwas.

### Bis zu welchem Faktor geht es?

**Grenze 1: Rechenleistung.** SUMO, eine offene Verkehrssimulation aus der Forschung, nennt für einen durchschnittlichen PC [Q2]:

| Lage | Fahrzeugschritte pro Sekunde |
|---|---|
| lange Straße, eine Spur | 700.000 |
| lange Straße, vier Spuren mit Spurwechsel | 240.000 |
| dichtes Netz mit vielen Kreuzungen | 80.000 |

Gemeint sind Takte von einer Sekunde. Mehrere Prozessorkerne bringen dort bisher kaum Gewinn [Q2]. Die Werte gelten also praktisch für einen Kern.

**Ableitung:** höchster Faktor = Fahrzeugschritte ÷ Fahrzeuge. Bei Takten von einer halben Sekunde halbiert er sich.

| Fahrzeuge gleichzeitig | dichtes Netz | vierspurig | entspricht etwa |
|---|---|---|---|
| 500 | 160 | 480 | kleiner Hafen |
| 2.000 | 40 | 120 | Hamburg zu Spitzenzeiten |
| 5.000 | 16 | 48 | Shanghai |
| 10.000 | 8 | 24 | Superhafen, unterer Wert |
| 20.000 | 4 | 12 | Superhafen, oberer Wert |

SUMO rechnet genauer, als PORTSIM es braucht. Die gröbere Rechenart desselben Programms, mit Warteschlangen statt einzelner Abstände, läuft bis zu 100-mal schneller [Q27]. Dazwischen liegt der Spielraum.

**Grenze 2: das Auge.** Ein Lkw mit 30 km/h legt pro Bild zurück (Ableitung):

| Faktor | bei 60 Bildern pro Sekunde | bei 30 Bildern pro Sekunde |
|---|---|---|
| 15 | 2,1 m | 4,2 m |
| 30 | 4,2 m | 8,3 m |
| 60 | 8,3 m | 16,7 m |
| 120 | 16,7 m | 33 m |

Ein Sattelzug ist 16,5 m lang. Springt er pro Bild um mehr als seine Länge, sieht man keine Bewegung mehr, sondern Flackern. In einer Kolonne mit zwei Sekunden Abstand kann der Verkehr dann sogar rückwärts zu laufen scheinen, wie ein Wagenrad im Film.

**Ergebnis**

- **Richtwert 30: ja,** bis etwa 2.000 Fahrzeuge schon mit SUMO-Genauigkeit auf einem Kern.
- **Obergrenze fürs Auge: 60 bei 30 Bildern pro Sekunde, 120 bei 60.**
- **Obergrenze im Superhafen:** offen. Für 23.000 Bewegliche bei Faktor 30 braucht es rund 700.000 Fahrzeugschritte pro Sekunde, bei halben Sekunden 1,4 Mio.
- `💬 Vorschlag:` Stufe 4 bleibt bei 30. Schafft der Rechner sie nicht, läuft das Spiel sichtbar langsamer, z. B. „Stufe 4, tatsächlich 18×“. Ergebnisse werden nie verfälscht. In Cities: Skylines 2 berichten Spieler großer Städte genau von diesem Bremsen, dort ohne klare Erklärung im Spiel (Foren) [Q28].

### So wird der Verkehr sparsam

`💬 Vorschlag:`

1. **Rechnen, wenn etwas passiert.** Ein Lkw auf freier Strecke hat eine bekannte Bahn. Neu gerechnet wird erst am Ende des Abschnitts, beim Auffahren auf den Vordermann oder an der Ampel. Seine Position fürs Bild folgt aus der Uhrzeit.
2. **Fahrspuren statt freier Fahrt.** Fahrzeuge folgen Linien und halten Reihenfolge. Freies Rangieren gibt es nur auf kleinen, festen Mustern, etwa am Lagerblock. Eine Physik-Engine ist dafür nicht nötig.
3. **Dieselbe Rechenart überall.** Verlockend wäre, nur in Kameranähe genau zu rechnen. Dann hinge das Ergebnis aber von der Kamera ab, und im Koop hat jeder eine andere.
4. **Wege einmal berechnen und merken.** Hafenverkehr fährt immer wieder zwischen denselben Punkten. In Cities: Skylines 2 nennt das heutige Studio die Wegsuche als Hauptlast großer Städte [Q29].

### Verklemmter Verkehr

**Das ist der unterschätzte Härtefall.** Selbst SUMO versetzt ein Fahrzeug, das 300 Sekunden an einer Kreuzung festhängt, einfach weiter [Q30]. PORTSIM darf das nicht, weil jede Ladung existiert und ankommen muss. Vier Kolonnen, die sich an vier Kreuzungen gegenseitig blockieren, lösen sich nie von selbst.

`💬 Vorschlag:` Drei Stufen. Erstens fährt niemand in eine Kreuzung, die er nicht wieder verlassen kann. Zweitens erkennt das Spiel Ringe aus wartenden Fahrzeugen und lässt eines zurücksetzen oder neu planen. Drittens meldet es dem Spieler die Stelle, statt heimlich etwas verschwinden zu lassen.

### Welche Programmiersprache?

| | GDScript | C# | C++ oder Rust |
|---|---|---|---|
| Tempo | für die Simulation zu langsam (Einschätzung) | gut, wenn Daten in einfachen Listen liegen | am besten |
| Arbeit mit KI-Agenten | gut | sehr gut, viel Vorbildcode | langsamer: übersetzen, Speicherfehler |
| Ohne Godot testbar | nein | ja | ja |
| Umzug zu Unity möglich | nein | ja | mit Aufwand |

- Godots Doku sieht C# und GDScript insgesamt in derselben Größenordnung. C# ist schneller, solange es selten Godot aufruft [Q31]. Eine eigenständige Simulation tut genau das.
- Für zehntausende ständig bewegte Objekte empfiehlt Godot selbst C++ [Q31].
- `💬 Vorschlag:` **Simulation komplett in C#.** GDScript nur für Oberfläche und kleine Helfer. Zeigt eine Messung später eine einzelne zu langsame Stelle, wird nur diese in C++ ersetzt.
- **Übergabe ans Bild:** alle Positionen eines Pakets auf einmal, nicht einzeln. Godot hat dafür einen Aufruf [Q11]. Viele kleine Aufrufe zwischen C# und Godot sind teuer [Q32].

## 5. Zwei Uhren

**Es geht mit einer einzigen Zahl,** wenn drei Regeln von Anfang an gelten:

1. **Es gibt nur eine echte Zeit:** die Zahl der Takte seit Spielbeginn, als ganze Zahl. Das ist die Betriebsuhr.
2. **Der Kalender wird daraus berechnet:** Kalenderzeit = Stand beim letzten Umschalten + seitdem vergangene Betriebszeit × Abstand. Der Abstand ist ein Bruch aus ganzen Zahlen, Startwert 1.
3. **Jede Dauer trägt ihre Uhr bei sich.** Eine Dauer ohne Uhr darf es im Programm nicht geben, das lässt sich beim Übersetzen erzwingen.

So lässt sich der Abstand sogar im laufenden Spielstand ändern. Der Kalender springt dabei nicht, er läuft nur anders weiter.

### Die Falle

Bei Wert 3 vergehen in einem Kalendertag nur acht Betriebsstunden. Kommt ein Schiff „jede Woche“ nach Kalender, kommt es im Betrieb alle 2,3 Tage. **Der Hafen müsste dreimal so viel leisten, ohne dass sich sein Tempo ändert.**

| Hängt an der Betriebsuhr | Hängt am Kalender |
|---|---|
| Fahren, Heben, Umstapeln | Sonne, Wetter, Jahreszeit |
| Ampeln, Schranken, Schichten am Kran | Abnutzung, Rost, neuer Anstrich |
| Ankunft von Schiffen und Zügen | Laufzeit von Verträgen und Krediten |
| Lagerdauer und freie Lagertage | Pacht, Löhne, Unterhalt |
| Liegezeit und Verspätung | Aufenthalt in der Werft |

- **Folge für die Anzeige:** Bei Wert 3 heißt „wöchentlich“ im Kalender „alle drei Wochen“. Verträge sollten deshalb „alle 7 Betriebstage“ meinen und das Datum nur anzeigen.
- **Folge fürs Geld:** Umschlag bringt Geld nach Betrieb, Pacht und Löhne kosten nach Kalender. Der Wert verschiebt also die Wirtschaft. Preise müssen beim Umstellen neu abgestimmt werden.
- **Schichten sind ein Grenzfall.** Sollen sie zur Sonne passen, gehören sie zum Kalender. Dann schafft ein Kran bei Wert 3 pro Schicht nur ein Drittel.
- `💬 Vorschlag:` Bei 1 bleiben, wie in KONZEPT Abschnitt 9 vorgeschlagen. Der Schalter kommt trotzdem ins Fundament, er kostet am Anfang fast nichts.

## 6. Koop

### Die zwei Verfahren

| | **Alle rechnen, nur Befehle gehen übers Netz** (Lockstep) | **Host rechnet, andere bekommen den Zustand** |
|---|---|---|
| Vorbilder | Factorio [Q3], OpenTTD [Q4] | Satisfactory |
| Datenmenge | OpenTTD: rund 1,5 KB pro Sekunde und Spieler [Q33], unabhängig von der Hafengröße | wächst mit jedem Fahrzeug, siehe unten |
| Voraussetzung | jeder Rechner kommt exakt zum selben Ergebnis | keine |
| Engpass | der langsamste Rechner bremst alle [Q3] | Upload und Prozessor des Hosts |
| Typischer Fehler | Spielstände laufen unbemerkt auseinander | Fahrzeuge springen, Mitspieler sehen Verschiedenes |
| Nachträglich einbaubar | **praktisch nein** | eher, aber mühsam |
| Spiel geht weiter, wenn der Host geht | möglich, jeder hat alles | nur mit Übergabe |

**Datenmenge beim zweiten Verfahren (Ableitung):** 3.000 bis 7.600 Bewegliche × 12 Byte × 10-mal pro Sekunde sind 2,9 bis 7,3 Mbit/s je Mitspieler. Bei sieben Mitspielern muss der Host 20 bis 51 Mbit/s hochladen. Und bei Faktor 30 liegen zwischen zwei Meldungen drei Sekunden Betrieb, in denen ein Lkw 25 m weiterfährt.

**Warnung aus der Praxis:** Der Koop-Mod für Cities: Skylines 1 wurde nachträglich auf ein Spiel gesetzt, das nicht dafür gebaut ist. Seine Entwickler beschreiben, wie eine kaum spürbare Verzögerung beim Straßenbau eine Kette auslöst, an deren Ende die Städte nichts mehr gemeinsam haben [Q34]. Laut ihrer eigenen FAQ steigt die Fehlerzahl ab dem dritten Spieler [Q35]. Ihre Schätzung von 2 Mbit/s für alle Fahrzeuge enthält zudem einen Rechenfehler: 16.383 Fahrzeuge × 100 Byte pro Sekunde sind rund 13 Mbit/s (Ableitung).

### Wo liegt die echte Grenze?

| Verfahren | Technische Grenze | Praktische Grenze |
|---|---|---|
| Nur Befehle | OpenTTD: 255 Verbindungen fest eingestellt [Q36]. Factorio: laut Nutzerseite im Wiki über 100 Spieler erreicht [Q37, schwache Quelle] | der schwächste Rechner, nicht die Spielerzahl |
| Zustand vom Host | nicht fest | Satisfactory: offiziell 4. Anbieter von Mietservern nennen 8 bis 16 [Q38, schwache Quelle] |

**Für Leons Frage „4, später 8“ heißt das:** Mit Lockstep ist es wirklich nur eine Einstellung. Sieben Mitspieler brauchen zusammen etwa 10 KB pro Sekunde (Ableitung aus OpenTTD). Schwerer wiegt, dass bei acht Leuten eher jemand mit einem schwachen Rechner dabei ist.

### Empfehlung

`💬 Vorschlag:` **Lockstep mit dem Host als Taktgeber.** Alle Befehle gehen zum Host, er sortiert sie und schickt sie als ein Paket an alle. Factorio hat von direkten Verbindungen zwischen allen Spielern auf dieses Muster umgestellt, weil sonst die Zahl der Pakete mit dem Quadrat der Spielerzahl wächst [Q39].

**Was von Anfang an stimmen muss**

1. **Jede Änderung ist ein Befehl.** Bauen, Vertrag annehmen, Regel ändern, Tempo wechseln. Auch im Einzelspieler. Oberfläche und Mods dürfen nie direkt in den Hafen greifen.
2. **Ganze Zahlen statt Kommazahlen in der Simulation.** Positionen in Millimetern, Geld in Cent. Microsoft weist darauf hin, dass manche Rechenfunktionen in .NET je nach System leicht abweichen [Q40]. Windows-PC und Mac mit Apple-Chip sind genau dieser Fall.
3. **Eigener Zufallsgenerator,** dessen Stand im Spielstand steht.
4. **Feste Reihenfolge bei allem.** Gleichstände werden immer nach Nummer entschieden. Unklare Sortierung nennt OpenTTD ausdrücklich als typische Ursache für Abweichungen [Q4].
5. **Prüfsumme** alle paar Sekunden. OpenTTD vergleicht nur einen Teil des Zustands, und es gab einen Fehler, der erst nach 20 Spieljahren auffiel [Q4]. Besser je Bereich eine Summe: Verkehr, Lager, Geld.
6. **Netzzeit läuft in der Pause weiter,** sonst könnte man im Koop nicht in der Pause bauen. OpenTTD trennt beides [Q4].
7. **Freihand-Formen einmal ausrechnen.** Wer eine Kurve zieht, dessen Rechner macht daraus Punkte in Millimetern und schickt diese. So rechnet niemand dieselbe Kurve leicht anders nach.

**Außerhalb der Simulation** laufen Kameras, Mauszeiger der anderen und die Bauvorschau. Sie dürfen verloren gehen oder ruckeln. Leons „Hologramm“ ist damit einfach: Es wird nur gezeigt und zählt erst beim Platzieren.

**Später beitreten:** Der Host schickt den Spielstand, wie bei OpenTTD [Q4]. Mit 32 Byte je Container (Annahme) sind das für Shanghai 14 MB, für den Superhafen 43 MB, vor dem Komprimieren. Bei 10 Mbit/s dauert das 12 bis 35 Sekunden. **Dasselbe hilft als Notnagel:** Laufen Stände auseinander, wird der falsche ersetzt, statt den Spieler hinauszuwerfen.

**Verbindung:** Valves Netzwerkbibliothek kann direkte Verbindungen zwischen Spielern hinter Routern herstellen und Pakete zuverlässig zustellen. Was in den Paketen steht, regelt sie nicht [Q41]. Für Godot und C# gibt es Anbindungen an Steam, z. B. GodotSteam und Steamworks.NET [Q42].

### Der Nebennutzen ist so wichtig wie der Koop

Weil Startstand plus Befehlsliste immer zum selben Hafen führen, lässt sich **jeder Fehler exakt nachspielen**. Ein KI-Agent kann tausend Häfen ohne Bild durchrechnen und vergleichen. Dieselbe Eigenschaft beweist, dass alle Tempostufen gleich rechnen. Deshalb lohnt sich der Aufwand auch dann, wenn der Koop nie kommt.

## 7. Welt: Karte, Gelände, Straßen, Gleise

### Kartengröße

Grafikkarten rechnen mit begrenzter Genauigkeit. Je weiter vom Nullpunkt, desto gröber. Godot empfiehlt mit der normalen Version [Q43]:

| Ansicht | bis zu dieser Entfernung vom Nullpunkt |
|---|---|
| Ich-Perspektive, ganz nah am Boden | 4 km |
| Kamera hinter einer Figur | 8 km |
| Übersicht von oben | 33 km |

- **16 × 16 km gehen also mit der normalen Version,** der Rand liegt 8 km vom Nullpunkt. Nur ganz nah am Boden am Kartenrand wird es knapp.
- Eine Version mit doppelter Genauigkeit gibt es. Man muss Godot und alle Zusätze dafür selbst übersetzen, und sie kostet Leistung [Q43].
- `💬 Vorschlag:` Normale Version. Die Simulation rechnet ohnehin in Millimetern als ganze Zahl. Das Bild wird relativ zur Kamera gezeichnet, damit entfällt das Problem.

### Gelände und Ufer

| Weg | Stärke | Schwäche |
|---|---|---|
| **Höhenraster,** z. B. Terrain3D | schnell, im Spiel änderbar, bis 65,5 km [Q17] | je Punkt nur eine Höhe, also keine senkrechte Wand |
| **Voxel,** z. B. Voxel Tools | auch Höhlen und Überhänge [Q44] | viel Speicher, Abgleich im Mehrspieler noch in Arbeit [Q44] |
| **Eigenes Höhenraster** | passt genau, gleiche Daten für Simulation und Bild | am meisten Arbeit |

- **Kaimauern gehören nicht ins Gelände.** Sie sind eigene Bauteile entlang einer Linie, das Gelände dahinter und davor schließt daran an. Das passt zu Leons Vorgabe, Kaimauern selbst zu ziehen.
- **Speicher (Ableitung):** Terrain3D braucht 12 Byte je Punkt für Höhe, Material und Farbe [Q45]. 16 × 16 km mit 1 m Abstand wären 3,2 GB, zu viel. Mit 2 m sind es 0,8 GB, mit 4 m 0,2 GB. Leere Bereiche kosten nichts [Q17]. Nachladen je nach Kamera ist für Terrain3D 1.2 angekündigt [Q46].
- `💬 Vorschlag:` Ein Höhenwert alle 2 bis 4 m, dazu scharfe Kanten durch eigene Bauteile. Die Höhen gehören der Simulation, denn Wassertiefe entscheidet über Schiffe. Terrain3D ist ein guter Kandidat fürs Bild und wird im Test geprüft.
- **Abnutzung der Böden** ist eine zweite Karte dieser Art: je Feld eine Zahl, wie viel dort gefahren wurde. Sie entsteht aus dem Verkehr und kostet kaum etwas.

### Straßen, Gleise, Bänder

- **Ein gemeinsames Wegenetz** aus Knoten und Linien für alles, was gezogen wird: Straße, Gleis, Band, Rohr, Kranschiene, Fahrrinne. Unterschiedlich sind nur die Regeln, z. B. Mindestradius, Steigung, Weichen.
- **Bild und Netz trennen.** Die Simulation kennt Linien und Längen, das Bild baut daraus Fahrbahn, Schwellen und Markierung.
- **Fertige Hilfe ist dünn.** Es gibt einen Straßen-Zusatz für Godot, der sich selbst als nicht vollständig bezeichnet [Q47]. Für Gleise mit Weichen wurde nichts gesucht. `💬 Vorschlag:` selbst bauen, das ist Kern des Spiels.

### Zeichnen: was Cities: Skylines 2 lehrt

Eine Analyse zum Start 2023 zerlegte ein einziges Bild einer Stadt mit nur rund 1.000 Einwohnern auf einer RTX 3080 [Q22]:

- 121 Mio. verarbeitete Eckpunkte und 36 Mio. gezeichnete Dreiecke, 6.705 Zeichenaufträge
- Fast drei Viertel dieser Aufträge galten nur Schatten.
- Kleinteile ohne vereinfachte Fassung, z. B. ein Holzstapel mit über 100.000 Eckpunkten
- Nichts wurde weggelassen, nur weil es hinter einem Haus lag.

**Der Prozessor war nicht schuld, sondern die Modelle.** Das ist für PORTSIM die wichtigste Lehre, denn 100 Schiffe, viel Deko und hoher Detailgrad sind genau diese Falle.

`💬 Vorschlag:`

1. **Containerlager nach Blöcken bündeln.** Ein Block ist ein Paket mit eigener Detailstufe. Aus der Ferne wird er zu einem einzigen einfachen Körper mit Containermuster.
2. **Nur die Außenseite zeichnen.** Auf einem Schiff mit 14.000 Containern sind die meisten verdeckt.
3. **Feste Obergrenzen je Modell,** automatisch geprüft, auch für Deko. Kein Modell kommt ohne drei Detailstufen ins Spiel. Das gehört in den Schiffs-Skill.
4. **Schatten begrenzen:** nur nah, nur große Dinge, mit einfachen Ersatzkörpern.
5. **Deko in denselben Paketen** wie Container, nie als einzelne Objekte.

## 8. Speichern, Versionen, Mods, Workshop

### Spielstände

- **Alles, was das Ergebnis beeinflusst, muss hinein.** Fehlt etwas, laufen auch Koop-Stände auseinander, das ist bei OpenTTD die erste genannte Ursache [Q4]. Ein Prüftest ist einfach: speichern, laden, weiterrechnen und mit dem ungespeicherten Lauf vergleichen.
- **Jeder Stand trägt eine Versionsnummer.** Bei OpenTTD steht sie ganz vorn in der Datei und war 2021 schon bei mindestens 295 [Q48]. Zu jeder Änderung gehört ein kleiner Umwandler von Version n auf n+1.
- **Keine automatische Speicherung ganzer Programmobjekte.** Godot nennt für größere Stände ein binäres Format statt JSON [Q49]. `💬 Vorschlag:` eigenes binäres Format, dazu eine Ausgabe als Text zum Prüfen für Menschen und Agenten.
- **Feste Kennungen** für jeden Gerätetyp, jedes Schiff, jede Fracht, unabhängig vom Anzeigenamen. Fehlt ein Mod, erscheint ein Platzhalter, statt dass der Stand unbrauchbar wird.

### Mods und Maps

| Stufe | Inhalt | Risiko | Vorschlag |
|---|---|---|---|
| 1 | Maps, fertige Häfen, Baupläne | gering, reine Daten | **von Anfang an im Format vorsehen** |
| 2 | Schiffe, Deko, Farben, Werte | gering bis mittel, Leistung | nach der Veröffentlichung |
| 3 | eigener Programmcode | hoch | später entscheiden |

- **Godots eigene Paketdateien sind für fremde Inhalte heikel.** Sie können Programmcode enthalten, und die Doku warnt selbst vor Schadcode [Q50]. Valve verlangt sinngemäß, dass reine Dateninhalte keinen versteckten Code ausführen können, und empfiehlt Größenlimits [Q51].
- `💬 Vorschlag:` Maps und Baupläne sind eigene Dateien ohne Code, vom Spiel geprüft. Ein fertiger Hafen im Workshop ist einfach ein Spielstand mit Titelbild.
- **Im Koop müssen alle dieselben Mods haben.** Bei Factorio ist das ebenso [Q37]. Steam kann fehlende Inhalte an alle verteilen [Q52].

### So läuft der Steam-Workshop

Ein Beitrag ist ein Ordner mit Vorschaubild. Spieler abonnieren ihn, Steam lädt ihn herunter und nennt dem Spiel den Speicherort. Sichtbar wird ein Beitrag erst, wenn der Autor Valves Vereinbarung akzeptiert hat [Q53]. Feste Größenlimits nennt die Anleitung nicht. **Technisch ist das klein.** Aufwendig ist nur, dass alte Maps nach jedem Update noch laufen müssen.

## 9. Vorbilder: Last und Probleme

| Spiel | Technik | Last | Was man lernt |
|---|---|---|---|
| Cities: Skylines 1 | hier nicht geprüft | fest 16.384 fahrende Fahrzeuge [Q54], rund 65.000 Bewegliche insgesamt [Q55] | Feste Grenzen rächen sich. An dieser stießen Spieler ständig an, dann fehlten Müllwagen |
| Cities: Skylines 2 | Unity mit DOTS | keine feste Grenze [Q55]. Spieler berichten ab 100.000 bis 200.000 Einwohnern von Zeitlupe [Q28] | Ohne Grenze bremst das Spiel. Modelle und Wegsuche sind die Fresser |
| Factorio | eigene Technik | Lockstep, viele Mitspieler | Gleiche Ergebnisse überall sind machbar und tragen große Fabriken |
| OpenTTD | eigene Technik | je Firma höchstens 10.000 Züge und 10.000 Straßenfahrzeuge, voreingestellt 500 [Q56] | Lockstep mit sehr geringer Datenmenge |
| Satisfactory | Unreal | Voreinstellung 2,16 Mio. interne Objekte [Q26] | Teile dürfen keine Engine-Objekte sein. Offiziell 4 Spieler |
| Godot-Schlachttest | Godot mit C# | 8.000 Figuren [Q1] | Pakete und Detailstufen reichen weit |

**Nicht gefunden:** ein veröffentlichtes Godot-Spiel mit tausenden Fahrzeugen auf großer 3D-Karte.

## 10. KI-Agenten, Kosten, Windows und Mac

### Arbeit mit KI-Agenten

- **Godot:** Szenen sind Text und lassen sich ohne geöffnetes Programm lesen und ändern. Zwei Übersichten von 2026 sehen es hier vorn [Q57, Q58, beide Fachblogs, schwache Quellen]. Eine offizielle Agenten-Anbindung gibt es demnach nicht, nur solche aus der Gemeinschaft.
- **Unity:** offizielle Anbindung, mit der Agenten Szene und Editorzustand sehen [Q59].
- **Unreal:** Version 5.8 bringt eine eigene, noch als Versuch bezeichnete Anbindung mit [Q10]. Die Dateien sind binär und lassen sich weder vergleichen noch von Hand reparieren [Q57].
- **Für PORTSIM zählt mehr als die Engine,** dass die Simulation ohne Bild läuft. Dann prüft ein Agent seine Arbeit selbst, in Sekunden und ohne Bildschirm.

### Kosten (Stand Dezember 2026)

| | Kosten | Beispiel: 2 Mio. US-Dollar Umsatz |
|---|---|---|
| Godot | keine. Einzige Pflicht: Lizenztext im Spiel nennen [Q60] | 0 |
| Unity | frei bis 200.000 US-Dollar Umsatz und Förderung im Jahr [Q61]. Pro seit Januar 2026 rund 2.310 US-Dollar je Platz und Jahr [Q62]. Die Gebühr je Installation ist abgeschafft [Q63] | rund 2.310 je Person und Jahr |
| Unreal | 5 % auf alles über 1 Mio. US-Dollar je Spiel, Verkäufe im Epic-Store ausgenommen [Q64] | bis 50.000 |

Kosten entscheiden hier nichts. Unity hat seine Bedingungen in den letzten Jahren mehrfach geändert, das ist eher ein Punkt für Verlässlichkeit als für Geld.

### Windows und Mac

- Godot exportiert für Windows und Mac, auf dem Mac eine Datei für Intel und Apple-Chips. Ohne Signatur und Prüfung durch Apple blockiert der Mac heruntergeladene Spiele. Dafür braucht es ein Entwicklerkonto [Q65].
- C# läuft auf beiden, nur nicht im Browser [Q66].
- Terrain3D läuft auf beiden. Für den Mac muss man es vor einer Veröffentlichung selbst übersetzen und signieren [Q67].
- **Gemeinsam spielen zwischen Windows und Mac** ist der härteste Prüffall für gleiche Ergebnisse und gehört früh getestet.

## 11. Empfehlung, Risiken, Tests

### Empfehlung

`💬 Vorschlag:`

1. **Godot 4.8 mit C#.** Auf einer Version bleiben und nur gezielt wechseln.
2. **Drei getrennte Teile:** Simulation (reines C#, ohne Godot), Bild (Godot), Oberfläche (Godot). Die Simulation läuft auch als Programm ohne Fenster.
3. **Lockstep-tauglich ab der ersten Zeile,** Koop selbst erst später.
4. **Kein festes Limit für Fahrzeuge oder Container.** Stattdessen sinkt ehrlich angezeigt das Tempo.
5. **Unity als Plan B.** Die Simulation zieht mit, Bild und Oberfläche müssten neu gebaut werden. Laut Plan bekommt Unity mit 6.8 dieselbe C#-Generation, die Godot 4.8 schon hat [Q24, Q66].

**Sicherheit der Empfehlung:** Tutorial-Hafen und Hamburg hoch, Shanghai mittel, Superhafen offen.

### Risiken

| Risiko | Wie schlimm | Gegenmittel |
|---|---|---|
| Godot zeichnet den großen Hafen zu langsam | hoch | Test 1 vor allem anderen, sonst Plan B |
| Verkehr im Superhafen zu teuer | mittel | Rechnen nach Ereignissen, Tempo sinkt sichtbar |
| Ergebnisse weichen zwischen Rechnern ab | hoch, wenn spät bemerkt | ganze Zahlen, Prüfsummen, täglicher Vergleichslauf |
| Verkehr verklemmt sich | hoch, weil nichts verschwinden darf | drei Stufen aus Abschnitt 4 |
| Zusätze wie Terrain3D werden eingestellt | mittel | nur fürs Bild nutzen, Daten bleiben eigene |
| Zu viele Details je Modell | hoch, siehe Cities: Skylines 2 | feste Obergrenzen, automatische Prüfung |
| Agenten bauen heimlich Kommazahlen oder Direktzugriffe ein | mittel | Regel in AGENTS.md plus automatischer Test |

### Tests, die die Empfehlung widerlegen könnten

Die Grenzwerte sind Vorschläge. Gemessen wird auf einem mittleren Rechner, den Leon festlegt, dazu auf einem Mac mit Apple-Chip.

| Nr. | Test | Bestanden, wenn | Sonst |
|---|---|---|---|
| 1 | **Bild:** 20.000, dann 200.000 Container, 100 Brücken, 2.000 Lkw, 5 große Schiffe, freie Kamera vom Boden bis zur Übersicht, mit Schatten | 60 Bilder pro Sekunde bei 20.000, 30 bei 200.000, kein Ruckler über 50 ms | Unity mit derselben Szene messen |
| 2 | **Verkehr ohne Bild:** 500, 2.000, 5.000, 20.000 Fahrzeuge auf einem Hafennetz mit Ampeln | 2.000 bei Faktor 30 auf höchstens der Hälfte eines Kerns | gröber rechnen, dann C++ |
| 3 | **Gleiche Ergebnisse:** 30 Spieltage auf Windows und Mac, dazu auf jeder Tempostufe | Prüfsummen in jedem Takt gleich | Ursache suchen, vorher nichts weiter bauen |
| 4 | **Verklemmung:** absichtlich schlechtes Straßennetz, 30 Spieltage | nichts verschwindet, jeder Ring löst sich oder wird gemeldet | Regeln an Kreuzungen ändern |
| 5 | **Gelände:** Becken ausheben, Kai ziehen, aufschütten, während Verkehr läuft | unter 100 ms je Eingriff, keine Löcher an der Kaikante | eigenes Gelände statt Terrain3D |
| 6 | **Koop:** 8 Spieler, einer mit schwachem Rechner, 5 % Paketverlust, einer tritt später bei | läuft eine Stunde ohne Abweichung, Beitritt unter einer Minute | Host-Verfahren neu bewerten |
| 7 | **Speichern:** 1 Mio. Container | unter 5 Sekunden, ohne das Spiel anzuhalten | Speichern im Hintergrund |
| 8 | **Kartenrand:** Kamera in Augenhöhe 8 km vom Nullpunkt | nichts zittert | Bild relativ zur Kamera zeichnen |

**Reihenfolge:** 1 entscheidet über die Engine, 2 und 3 über das Fundament. Alle drei sind Wegwerftests und starten erst, wenn Leon es sagt.

## 12. Härtefälle fürs Fundament

- **Gleichzeitiger Befehl:** Zwei Spieler bauen im selben Moment auf dieselbe Stelle. Der Host legt die Reihenfolge fest, der zweite bekommt eine Meldung.
- **Bauen auf einer befahrenen Straße:** Was passiert mit den Lkw darauf? Verschwinden dürfen sie nicht.
- **Abriss einer Halle mit Ladung:** Die Ware muss irgendwohin.
- **Kasse:** Zwei geben im selben Moment das letzte Geld aus. Geprüft wird beim Ausführen, nicht beim Klicken.
- **Zug länger als das Gleis, Schiff länger als der Kai:** Ein Fahrzeug steht in mehreren Abschnitten zugleich.
- **Uhrenwechsel mitten im Vertrag:** Beide Uhren müssen sauber weiterlaufen.
- **Mod entfernt, Schiff noch im Hafen:** Platzhalter mit gleichen Maßen.
- **Update ändert ein Gerät:** Ein Kran wird breiter und passt nicht mehr an seinen Platz. Alte Fassungen bleiben erhalten.
- **Schwacher Mitspieler:** Einer schafft Faktor 30 nicht. Alle werden langsamer, und man sieht warum.

## 13. Fürs Spiel

**Prüfung von Aussagen im Konzept**

| Aussage in KONZEPT.md | Ergebnis |
|---|---|
| Unity und Unreal haben mehr fertige Technik für sehr große Szenen | **Teilweise.** Für feine Modelle stimmt es bei Unreal. Beim formbaren Gelände ist Unreal schlechter, und Unitys Technik reichte Cities: Skylines 2 nicht |
| 200.000 Container sind als Daten unkritisch | **Richtig,** auch Millionen |
| Gezeichnet wird nur, was man sehen kann | **Kommt nicht von selbst.** Godot blendet nur ganze Pakete aus, der Zuschnitt ist unsere Arbeit |
| Bei Faktor 30 lässt sich ein Lkw noch verfolgen | **Plausibel:** rund 4 m pro Bild bei 60 Bildern pro Sekunde |
| Jede Stufe muss zum selben Ergebnis führen | **Machbar** mit festen Takten |
| Der Abstand der Uhren ist eine einzige Zahl | **Richtig,** aber Ankünfte und Lagerdauer gehören an die Betriebsuhr |
| Kooplimit ist nur eine Einstellung | **Richtig bei Lockstep,** beim Host-Verfahren nicht |

**Vorschläge**

- `💬 Vorschlag:` **Tempo ehrlich anzeigen:** gewählte Stufe und tatsächlicher Faktor. Im Koop steht dabei, auf wen gewartet wird.
- `💬 Vorschlag:` **Aufzeichnung:** Weil Befehle gespeichert werden, kann man den eigenen Hafen im Zeitraffer entstehen sehen. Das gibt es fast geschenkt.
- `💬 Vorschlag:` **Bauplan teilen** und **fertigen Hafen teilen** nutzen dasselbe Dateiformat.
- `💬 Vorschlag:` **Superhafen als Langzeitziel, nicht als Versprechen.** Erst Test 1 und 2, dann Werbung damit.
- **Weglassen:** Physik-Engine für Verkehr, doppelte Genauigkeit, Voxel-Gelände, Mods mit Programmcode zum Start.

**Fragen an Leon**

1. Welcher Rechner soll mindestens reichen? Davon hängen alle Grenzwerte ab.
2. Ist es in Ordnung, wenn die höchste Tempostufe im Superhafen langsamer wird?
3. Soll der Mac von Anfang an gleichwertig sein oder später folgen?

## 14. Nicht gefunden, unsicher, Gegenprobe

### Nicht gefunden

- Ein veröffentlichtes Godot-Spiel mit ähnlicher Last. Das ist die größte Lücke dieser Empfehlung.
- Messwerte auf mittleren Rechnern, für Godot wie für Unreal.
- Zahl der Fahrzeuge in Unreals Stadt-Demo.
- Feste Größenlimits im Steam-Workshop.
- Anteil der Umladung und der Lkw in Shanghai. Deshalb sind die Lkw-Zahlen breite Spannen.
- Kosten für Apples Entwicklerkonto und Steams Einreichung (nicht gesucht).

### Nicht untersucht

- Unitys eingebautes Gelände und seine Änderbarkeit im Spiel
- Gleis- und Weichenzusätze für Godot
- Wasserdarstellung großer Flächen, Ton mit hunderten Quellen
- Transport Fever 2 und 3, Anno 1800, Workers & Resources als technische Vorbilder
- Steams eigener Weiterleitungsdienst im Detail

### Unsicher

- **SUMO-Werte** sind Richtwerte der Entwickler ohne Angabe von Prozessor und Jahr. PORTSIM hat andere Fahrzeuge und zusätzlich Lagerlogik.
- **Der Godot-Schlachttest** stammt von einer Person und einem sehr schnellen Rechner.
- **Unreal-Gelände:** Belegt sind nur Beiträge in Epics Forum, keine offizielle Doku-Seite. Einzelne Entwickler haben es mit großem Umbau geschafft.
- **Unity im Wandel:** Ob 6.8 schon erschienen ist, wurde nicht geprüft. Unter den veröffentlichten Versionsmarken war 6.7 die jüngste fertige.
- **Cities: Skylines 2:** Die Analyse beschreibt den Stand vom November 2023. Seither wurde viel verbessert.

### Gegenprobe

2026-12-27. „Erneut geöffnet“ heißt: Die Quelle wurde nach dem ersten Fund eigens noch einmal geladen.

| Nr. | Zahl | Vergleich | Ergebnis |
|---|---|---|---|
| 1 | SUMO: 700.000, 240.000, 80.000 Schritte | erneut geöffnet | stimmt, eine Quelle |
| 2 | Godot: 4, 8, 33 km empfohlene Entfernung | erneut geöffnet | stimmt. An anderer Stelle nennt dieselbe Seite 8 × 8 km für Fußgängerspiele, das passt zu 4 km Abstand |
| 3 | MultiMesh: bis Millionen, kein einzelnes Ausblenden | erneut geöffnet | stimmt. Die Seite ist in der Doku als veraltet markiert, die Seite zu Detailstufen bestätigt den Punkt |
| 4 | OpenTTD: 1,5 KB pro Sekunde, 255 Verbindungen | beide erneut geöffnet | stimmt |
| 5 | Terrain3D: 65,5 km | erneut geöffnet | stimmt |
| 6 | Cities: Skylines 1: 16.384 Fahrzeuge | drei unabhängige Quellen aus der Mod-Szene | stimmt |
| 7 | Yangshan 4: 29 Brücken, 121 Lagerkrane, 155 Fahrzeuge | Stadtverwaltung und staatliches Medium | stimmt überein, vermutlich gleiche Ursprungsquelle |
| 8 | Cities: Skylines 2: 6.705 Aufträge, 36 Mio. Dreiecke | Originalartikel und zwei Berichte darüber | stimmt überein, eine Ursprungsquelle |
| 9 | Unity: 200.000 und 2.310 US-Dollar | Unity und Fachpresse, nicht erneut geöffnet | passt zusammen (210 US-Dollar im Monat bei Monatszahlung) |
| 10 | Unreal: 5 % über 1 Mio. US-Dollar | drei Seiten von Epic und eine von Meta, nicht erneut geöffnet | stimmt überein |

**Fünf von zehn erneut geöffnet, fünf über weitere Quellen geprüft.** Der Godot-Schlachttest (Q1) ließ sich nicht unabhängig prüfen.

### Für einen zweiten Durchgang

Das Webkontingent dieses Durchgangs ist aufgebraucht. Lohnend wären, in dieser Reihenfolge:

1. Gezielt nach großen Godot-Spielen von 2026 suchen, auch über Entwicklerberichte.
2. Unity: Gelände zur Laufzeit und Stand von Version 6.8.
3. Transport Fever 3 und Factorio als technische Vorbilder für Züge und Tempo.
4. Mittlere Spielerrechner laut Steam-Hardwareumfrage als Maßstab für die Tests.

Für die Entscheidung bringen Test 1 bis 3 mehr als weitere Recherche.

## 15. Quellen

Alle abgerufen am 2026-12-27. **Gelesen** = Seite oder Datei geöffnet, bei Webseiten teils über eine automatische Zusammenfassung. **Auszug** = nur der Textausschnitt aus der Suche.

| Nr. | Quelle | Herausgeber, Jahr | Gelesen |
|---|---|---|---|
| Q1 | [Medieval England RTS in Godot 4 (C#)](https://forum.godotengine.org/t/2-5d-europe-working-title-medieval-england-rts-from-2-5d-sprites-to-full-3d-in-godot-4-c/145737) | Entwickler im Godot-Forum, Oktober 2026 | gelesen |
| Q2 | [SUMO FAQ](https://github.com/eclipse-sumo/sumo/blob/main/docs/web/docs/FAQ.md) | Eclipse SUMO, 2026 | gelesen |
| Q3 | [Friday Facts 76](https://factorio.com/blog/post/fff-76), [Friday Facts 302](https://cf-www.factorio.com/blog/post/fff-302) | Wube Software, 2015 und 2019 | Auszug |
| Q4 | [Erklärung zu Desyncs](https://github.com/OpenTTD/OpenTTD/blob/master/docs/desync.md) | OpenTTD, Stand 2014, weiter in der aktuellen Fassung | gelesen |
| Q5 | [Yangshan erweitert Kranflotte](https://english.shanghai.gov.cn/en-Latest-WhatsNew/20250723/ce1b504f08fe4648a872ae1d0f8bb204.html) | Stadt Shanghai, Juli 2025 | Auszug |
| Q6 | [Yangshan Phase IV](https://english.shanghai.gov.cn/en-Latest-WhatsNew/20260814/f4427a05be154fc4957a5f62d67d6f2e.html) | Stadt Shanghai, August 2026 | Auszug |
| Q7 | [How Shanghai powers the world's fastest port operations](https://en.people.cn/n3/2026/0813/c90000-20488290.html) | People's Daily, August 2026. Staatliches Medium | Auszug |
| Q8 | [Godot 4.8, Änderungsliste](https://github.com/godotengine/godot/blob/4.8-stable/CHANGELOG.md) | Godot, Dezember 2026 | gelesen, Rendering-Teil |
| Q9 | [Unity-Referenzcode, Versionsmarken](https://github.com/Unity-Technologies/UnityCsReference/tags) | Unity, Dezember 2026 | gelesen: 6000.7.1f1 und 7000.0.0b2 |
| Q10 | [Epic zu KI in Unreal, mit Version 5.8](https://engadget.com/2196807/epic-games-details-how-its-embracing-gen-ai-in-unreal-engine) | Engadget, Juni 2026 | Auszug |
| Q11 | [Optimization using MultiMeshes](https://docs.godotengine.org/en/latest/tutorials/performance/using_multimesh.html) | Godot-Dokumentation | gelesen |
| Q12 | [Mesh level of detail](https://docs.godotengine.org/en/latest/tutorials/3d/mesh_lod.html) | Godot-Dokumentation | gelesen |
| Q13 | [GPU Resident Drawer](https://github.com/Unity-Technologies/Graphics/blob/master/Packages/com.unity.render-pipelines.high-definition/Documentation~/gpu-resident-drawer.md) | Unity, 2026 | gelesen, Anfang |
| Q14 | [Nanite mit Landscape](https://dev.epicgames.com/documentation/unreal-engine/using-nanite-with-landscapes-in-unreal-engine) | Epic Games | Auszug |
| Q15 | [Optimization using Servers](https://docs.godotengine.org/en/latest/tutorials/performance/using_servers.html) | Godot-Dokumentation | gelesen |
| Q16 | [Mass, Roadmap und Fragen](https://forums.unrealengine.com/t/mass-entity-roadmap-vision-and-more-questions/2527030/3), [Mass-Einführung, Seite 2](https://forums.unrealengine.com/t/tutorial-your-first-60-minutes-with-mass/794314?page=2) | Epic-Forum | Auszug |
| Q17 | [Terrain3D, Einführung](https://github.com/TokisanGames/Terrain3D/blob/main/doc/docs/introduction.md) | Tokisan Games, 2026 | gelesen |
| Q18 | [Landscape im fertigen Spiel ändern](https://forums.unrealengine.com/t/is-it-possible-to-edit-the-landscape-in-the-shipping-version/2663539), [Mesh Terrain 5.8 zur Laufzeit](https://forums.unrealengine.com/t/does-5-8-mesh-terrain-support-creation-of-a-terrain-at-runtime-in-a-packaged-build/2730244), [Umbau durch einen Entwickler](https://forums.unrealengine.com/t/does-anyone-know-anything-about-the-upcoming-next-generation-terrain/1961408.md) | Epic-Forum, 2025 und 2026 | Auszug |
| Q19 | [ECS Galaxy Sample, Determinism](https://github.com/Unity-Technologies/ECSGalaxySample/blob/main/_Documentation/determinism.md) | Unity, 2026 | gelesen |
| Q20 | [Thread-safe APIs](https://docs.godotengine.org/en/latest/tutorials/performance/thread_safe_apis.html) | Godot-Dokumentation | gelesen |
| Q21 | [MMO-Demo mit Godot und C#](https://forum.godotengine.org/t/our-experience-building-an-mmo-tech-demo-with-godot-4-4-1-net-c/134348) | Entwicklerteam im Godot-Forum | Auszug |
| Q22 | [Why Cities: Skylines 2 performs poorly](https://blog.paavo.me/cities-skylines-2-performance/), bestätigend [PC Gamer](https://www.pcgamer.com/au/a-tech-analysis-of-cities-skylines-2-proves-its-rendering-way-too-many-polygons-making-cyberpunk-2077-look-like-minecraft-in-comparison/) und [Yahoo](https://uk.news.yahoo.com/tech-analysis-cities-skylines-2-101541076.html) | Paavo Huhtala, November 2023 | gelesen, übrige Auszug |
| Q23 | [Shapez 2](https://en.wikipedia.org/wiki/Shapez_2), [Dyson Sphere Program](https://en.wikipedia.org/wiki/Dyson_Sphere_Program) | Wikipedia. Schwache Quelle | Auszug |
| Q24 | [CoreCLR-Update März 2026](https://discussions.unity.com/t/coreclr-scripting-and-ecs-status-update-march-2026/1711852) | Unity | Auszug |
| Q25 | [CoreCLR-Update Juni 2026](https://discussions.unity.com/t/coreclr-scripting-and-serialization-update-june-2026/1723299) | Unity | Auszug |
| Q26 | [Unreal Engine Entity Limit](https://satisfactory.fandom.com/wiki/Tutorial:Unreal_Engine_Entity_Limit), [dieselbe Zahl bei UEFN](https://forums.unrealengine.com/t/uefn-edit-game-mode-crash-maximum-number-of-uobjects-2-162-688-exceeded/2673473) | Satisfactory-Wiki, Epic-Forum | Auszug |
| Q27 | [SUMO, mesoskopisches Modell](https://github.com/eclipse-sumo/sumo/blob/main/docs/web/docs/Simulation/Meso.md) | Eclipse SUMO | gelesen, Anfang |
| Q28 | Spielerberichte zur Zeitlupe: [360.000 Einwohner](https://steamcommunity.com/app/949230/discussions/0/3937895062992023535), [200.000](https://steamcommunity.com/app/949230/discussions/0/4423185135322770690), [100.000](https://steamcommunity.com/app/949230/discussions/0/3877096256094421100) | Steam-Foren, ab 2023. Schwache Quelle | Auszug |
| Q29 | [Leistungsblog zu Cities: Skylines 2](https://www.pcgamesn.com/cities-skylines-2/performance-blog) | PCGamesN nach Iceflake Studios, 2026 | gelesen |
| Q30 | [Why vehicles are teleporting](https://github.com/eclipse-sumo/sumo/blob/main/docs/web/docs/Simulation/Why_Vehicles_are_teleporting.md) | Eclipse SUMO | gelesen |
| Q31 | [Godot FAQ](https://docs.godotengine.org/en/latest/about/faq.html) | Godot-Dokumentation | gelesen |
| Q32 | [C# basics](https://docs.godotengine.org/en/latest/tutorials/scripting/c_sharp/c_sharp_basics.html), [C# collections](https://docs.godotengine.org/en/latest/tutorials/scripting/c_sharp/c_sharp_collections.html) | Godot-Dokumentation | gelesen, Ausschnitte |
| Q33 | [Multiplayer manual](https://github.com/OpenTTD/OpenTTD/blob/master/docs/multiplayer.md) | OpenTTD | gelesen |
| Q34 | [CSM, Notizen zum Verkehr](https://github.com/CitiesSkylinesMultiplayer/CSM/wiki/Development-Notes:-Citizen-Traffic-AI) | Entwickler des Koop-Mods | gelesen |
| Q35 | [CSM, FAQ](https://github.com/CitiesSkylinesMultiplayer/CSM/wiki/Frequently-Asked-Questions) | Entwickler des Koop-Mods | gelesen |
| Q36 | [network_type.h](https://github.com/OpenTTD/OpenTTD/blob/master/src/network/network_type.h) | OpenTTD, Quellcode | gelesen |
| Q37 | [Mehrspieler, Nutzerseite](https://wiki.factorio.com/User:LagExpress/Multiplayer) | Factorio-Wiki, Seite eines Nutzers. Schwache Quelle | Auszug |
| Q38 | [Nodecraft](https://nodecraft.com/support/games/satisfactory/increasing-your-satisfactory-servers-max-players), [WinterNode](https://winternode.com/blog/satisfactory/satisfactory-server-settings-guide) | Anbieter von Mietservern. Schwache Quellen | Auszug |
| Q39 | [Friday Facts 147](https://factorio.com/blog/post/fff-147) | Wube Software, 2016 | Auszug |
| Q40 | [IEEE 754 in .NET](https://github.com/dotnet/docs/blob/main/docs/standard/floating-point.md) | Microsoft, November 2026 | gelesen, Anfang |
| Q41 | [GameNetworkingSockets](https://github.com/ValveSoftware/GameNetworkingSockets) | Valve | gelesen, Übersicht |
| Q42 | [GodotSteam](https://github.com/GodotSteam/GodotSteam), [Steamworks.NET](https://github.com/rlabrecque/Steamworks.NET) | Projektseiten | nur Versionsmarken geprüft |
| Q43 | [Large world coordinates](https://docs.godotengine.org/en/latest/tutorials/physics/large_world_coordinates.html) | Godot-Dokumentation | gelesen |
| Q44 | [Voxel Tools](https://github.com/Zylann/godot_voxel) | Projektseite (Zylann), 2026 | gelesen, Übersicht |
| Q45 | [Terrain3DRegion](https://github.com/TokisanGames/Terrain3D/blob/main/doc/api/class_terrain3dregion.rst) | Tokisan Games | gelesen, Ausschnitt |
| Q46 | [Terrain3D, Performance](https://github.com/TokisanGames/Terrain3D/blob/main/doc/docs/performance.md) | Tokisan Games, 2026 | gelesen |
| Q47 | [Godot Road Generator](https://github.com/TheDuckCow/godot-road-generator) | Projektseite | gelesen, Übersicht |
| Q48 | [Savegame format](https://github.com/OpenTTD/OpenTTD/blob/master/docs/savegame_format.md) | OpenTTD, 2021 | gelesen, Anfang |
| Q49 | [Saving games](https://docs.godotengine.org/en/latest/tutorials/io/saving_games.html) | Godot-Dokumentation | gelesen |
| Q50 | [Exporting packs, patches, and mods](https://docs.godotengine.org/en/latest/tutorials/export/exporting_pcks.html) | Godot-Dokumentation | gelesen |
| Q51 | [Workshop, Ready-To-Use](https://partner.steamgames.com/doc/features/workshop/readytouse) | Valve | Auszug |
| Q52 | [Workshop, ältere Übersicht](https://partner.steamgames.com/documentation/workshop) | Valve | Auszug |
| Q53 | [Workshop Implementation Guide](https://partner.steamgames.com/doc/features/workshop/implementation?l=english) | Valve | gelesen |
| Q54 | [TM:PE, Vehicles not spawning](https://github.com/CitiesSkylinesMods/TMPE/wiki/Vehicles-not-spawning), [Auszug der Grenzwerte](https://steamcommunity.com/workshop/filedetails/discussion/531738447/481115363859488292) | Mod-Entwickler | gelesen, Auszug |
| Q55 | [Cities: Skylines 2 ohne feste Grenze](https://pcgamer.com/cities-skylines-2-has-no-cap-on-the-number-of-people-it-can-track-and-its-basically-the-matrix) | PC Gamer nach Colossal Order, 2023 | Auszug |
| Q56 | [Spieleinstellungen](https://github.com/OpenTTD/OpenTTD/tree/master/src/table/settings) | OpenTTD, Quellcode | gelesen, Ausschnitt |
| Q57 | [Unreal, Blender und Godot mit KI](https://www.strayspark.studio/blog/unreal-vs-blender-vs-godot-mcp-comparison-2026) | StraySpark, 2026. Schwache Quelle | Auszug |
| Q58 | [Engines für KI-Agenten](https://andrew.ooo/answers/unity-vs-unreal-vs-godot-ai-coding-agents-2026/) | Fachblog, Dezember 2026. Schwache Quelle | Auszug |
| Q59 | [MCP servers in game development](https://unity.com/blog/mcp-servers-game-development) | Unity, Juni 2026 | Auszug |
| Q60 | [Complying with licenses](https://docs.godotengine.org/en/latest/about/complying_with_licenses.html) | Godot-Dokumentation | gelesen |
| Q61 | [Unity-Preise 2026](https://unity.com/products/pricing-updates) | Unity, 2025 und 2026 | Auszug |
| Q62 | [Preiserhöhung Januar 2026](https://www.cgchannel.com/2025/11/price-of-paid-unity-subscriptions-to-rise-but-free-subs-extended/) | CG Channel, November 2025. Fachpresse | Auszug |
| Q63 | [Unity is canceling the Runtime Fee](https://unity.com/blog/unity-is-canceling-the-runtime-fee) | Unity, September 2024 | Auszug |
| Q64 | [Unreal-Lizenz](https://www.unrealengine.com/license), [Erläuterung 2024](https://www.unrealengine.com/blog/we-are-updating-unreal-engine-twinmotion-and-realitycapture-pricing-in-late-april?lang=en-US) | Epic Games | Auszug |
| Q65 | [Exporting for macOS](https://docs.godotengine.org/en/latest/tutorials/export/exporting_for_macos.html) | Godot-Dokumentation | gelesen |
| Q66 | [Funktionsliste](https://docs.godotengine.org/en/latest/about/list_of_features.html) | Godot-Dokumentation | gelesen, Ausschnitte |
| Q67 | [Terrain3D, Plattformen](https://github.com/TokisanGames/Terrain3D/blob/main/doc/docs/platforms.md) | Tokisan Games | gelesen |
