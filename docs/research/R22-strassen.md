# R22 Straßen: Werkzeug, Netz und Katalog

Stand 2026-12-30 · Bearbeitet von claude-code · Auftrag: [AUFTRAEGE.md](AUFTRAEGE.md), Regeln: [README](README.md)

**Etappe 1 von 2.** Fertig: Regeln für Werkzeug und Netz (Abschnitt 3 und 4), Prüfung von BAUEN.md, Abschnitt 5 (Abschnitt 5), Verfahren für Kurven, Versatz, Kreuzungsflächen und Gelände (Abschnitt 6). In Arbeit: Mods, Katalog, Straßen im Terminal, vollständige Testliste.

**Lesehilfe**

- `[Q1]` verweist auf die Quellenliste am Ende. „Kopie“ und „Auszug“ sind dort gekennzeichnet.
- **Ableitung:** selbst gerechnet, mit Rechenweg.
- **Code:** im Repo gelesen, Stand `5086ae0`, Ordner `spiel/`. Nicht im laufenden Spiel nachgestellt.
- **Spieler:** Aussage aus einem Forum. Sie zeigt, dass es diese Meinung gibt, nicht wie verbreitet sie ist.
- `💬 Vorschlag:` ist eine Idee fürs Spiel und keine Tatsache. Das gilt für alle Werkzeugregeln W und Netzregeln N samt ihren Zahlen, außer eine Quelle steht dabei.
- **Wörter:** Ein **Zug** ist die Linie, die der Spieler in einem Schritt zieht. Ein **Knoten** ist ein Ende oder ein Kreuzungspunkt. Ein **Stück** reicht von Knoten zu Knoten und liegt auf genau einem Zug.

## 1. Kurzfassung

- **Beide Fehler haben dieselbe Wurzel: Das Netz wird bei jedem Eingriff neu erraten.** Es muss stattdessen gespeichert sein, mit festen Nummern für Knoten und Stücke. Ein Eingriff ist dann eine kurze Liste „neu, weg, geändert“. Was nicht auf der Liste steht, kann sich nicht ändern.
- **Die falsche Verbindung hat im Code drei belegbare Wege** (Abschnitt 2). Der wichtigste: Bei weit entfernter Kamera fängt das Werkzeug bis 17,5 m weit, und beim Einrasten auf einen Winkel darf das Ende bis 28 m von der Maus wegspringen.
- **Der Anschluss wird im Befehl gespeichert, nicht beim Bauen gesucht:** „endet auf Stück 42 bei 31,25 m“. Angeschlossen wird, was leuchtet. Winkel- und Hilfslinien dürfen das Ziel nie auswechseln.
- **Teilen darf die Form nicht verändern.** Die Stücke merken sich nur Anfang und Ende auf dem ursprünglichen Zug. Verschwindet die Querstraße, wachsen sie ohne Rest wieder zusammen. Damit stimmt auch Grundregel 9 aus BAUEN.md.
- **Neues passt sich an Bestehendes an, nie umgekehrt.** Ist eine Ecke zu eng, bekommt die neue Straße den kleineren Bogen. So kommen keine Meldungen wie „zu nah an einer Kreuzung“ zurück.
- **Rechnen in ganzen Millimetern geht** und ist hier der richtige Weg. Fließkomma darf nur das Werkzeug vor dem Klick benutzen. Der Befehl trägt fertige ganze Zahlen. Ein Schnittpunkt braucht Zwischenwerte mit 128 Bit.
- **BAUEN.md, Abschnitt 5, trägt,** hat aber Lücken. Offen sind dort das Zusammenwachsen, das Durchkreuzen mehrerer Straßen, spitze Winkel und was beim Verbreitern geschieht.
- **Auch das Vorbild hat diese Fehler gehabt.** Cities: Skylines 2 musste 2023 oder 2024 beheben, dass ein eingerastetes Straßenende zufällig an einer falschen Stelle lag [Q1]. Spieler berichten, dass sich eine Straße nur zusammen mit denen ringsum abreißen ließ [Q5].

## 2. Woher die beiden Fehler kommen

BAUEN.md, Abschnitt 2, nennt die Ursache für springende Fahrwege im Terminal. Beim Lesen des Codes kamen weitere Gründe dazu, die mit den Fahrwegen nichts zu tun haben und im neuen Baumodus wieder entstehen könnten.

**Falsch angeschlossen**

| Stelle im Code | Was dort geschieht | Folge |
|---|---|---|
| `Bauwerkzeug.Reichweite` | Fangweite = 2,2 % des Kameraabstands, zwischen 1 und 14 m. Kreuzungen bekommen ein Viertel dazu | ab rund 640 m Kameraabstand fängt eine Kreuzung aus 17,5 m Entfernung (Ableitung: 14 × 1,25). Eine Straße ist nur 8,6 m breit |
| `Bauwerkzeug.Frei` | Weicht die Richtung höchstens 3,5 Grad von einem 15-Grad-Schritt ab, wird sie dorthin gedreht. Liegt eine Linie in Fangweite, springt das Ende auf den Schnittpunkt mit ihr, erlaubt bis zur doppelten Fangweite | das Ende liegt bis 28 m neben der Maus. Bei 200 m Länge verschiebt allein die Drehung das Ende um bis zu 12 m, bei 300 m um 18 m (Ableitung: Länge × sin 3,5°) |
| `Planer.Strassen` | Beim Bauen werden Anschlüsse ein zweites Mal gesucht: Punkte näher als 500 mm gelten als dieselbe Kreuzung | was das Werkzeug gezeigt hat und was der Planer verbindet, sind zwei getrennte Entscheidungen |

Genau „leicht schräg“ ist der ungünstigste Fall: nahe genug an einem glatten Winkel, um gedreht zu werden, und lang genug, dass das Ende dadurch woanders landet. Welcher der drei Wege bei Leon zugeschlagen hat, ist nicht geprüft.

**Weit weg verändert**

| Stelle im Code | Was dort geschieht |
|---|---|
| `Planer.Strassen` | Knoten und Stücke entstehen bei **jedem** Eingriff neu aus allen Bauwerken. Nummern sind nur Plätze in einer Liste und verschieben sich |
| ebenda, Liste `gleich` | Knoten werden über Ketten zusammengelegt: A mit B, B mit C, also auch A mit C. Die Reihenfolge der Bauwerke entscheidet mit |
| `KuerzeAmKai`, `KuerzeVorFlaechen` | Fertige Straßen werden im Nachhinein gekürzt, weil etwas anderes gebaut wurde |

**Die Lehre:** Jede Berechnung, die über das ganze Netz läuft, kann überall etwas ändern. Das Programm CityEngine von Esri bietet dasselbe Aufräumen an (Knoten zusammenlegen, Schnittpunkte bilden, zu enge Stücke auflösen), aber nur für die ausgewählten Stücke. Nicht ausgewählte bleiben unverändert [Q2]. Das Auflösen enger Stellen läuft dort, bis keine mehr übrig ist [Q2]. So etwas darf in PORTSIM nie von selbst laufen.

## 3. Werkzeugregeln

### So machen es andere

| Spiel oder Programm | Was belegt ist |
|---|---|
| **Cities: Skylines 2** | Sechs Arten zu ziehen: gerade, einfacher Bogen (3 Klicks), doppelter Bogen (4 Klicks), fortlaufend, Raster, Ersetzen. Dazu parallel mit einstellbarem Abstand und Höhenstufen von 1,25 bis 10 m [Q3] |
| | Sechs Schalter fürs Einrasten: vorhandene Straßen, Länge in 8-m-Schritten, rechter Winkel, Gebäudeseiten, Hilfslinien, Zonenraster [Q3]. **Alle sind anfangs an** [Q3] |
| | Hilfslinien machen laut Wiki oft das Raster kaputt [Q3]. Spieler: kleinste, unsichtbare Verschiebungen trotz angezeigter 90 Grad [Q6]. Wiederkehrender Rat: so wenige Hilfen wie möglich gleichzeitig [Q7, Q8] |
| | Spieler: Der rechte Winkel hält nicht fest genug, gewünscht wird eine Taste, die ihn festsetzt [Q8]. Kreuzungen haben manchmal mehrere Anschlusspunkte dicht beieinander, man soll näher heranzoomen [Q6] |
| | Kreuzungen entstehen von selbst, wo sich Straßen treffen [Q4] |
| **CityEngine** | Einrasten gilt für Kanten, Eckpunkte, Hilfslinien und Verlängerungen. Umschalttaste schaltet es vorübergehend um [Q9] |

Daraus folgt für PORTSIM: Es rastet wenig ein, dafür deutlich sichtbar, und der Anschluss an eine Straße steht über allem anderen.

### 💬 Vorschlag: Regeln W1 bis W20

**Ziehen**

- **W1 Vier Arten zu ziehen:** gerade (2 Klicks), Bogen (3 Klicks: Anfang, Richtung, Ende), freie Kurve (4 Klicks), fortlaufend (jedes Stück beginnt in der Richtung, in der das vorige endete). Dazu als Schalter „parallel“ und als eigenes Werkzeug „Typ ändern“.
- **W2 Jeder Zug wird einzeln gebaut,** sobald sein letzter Klick sitzt. Beim fortlaufenden Ziehen ist jeder Zug ein eigener Schritt für Rückgängig. Rechtsklick beendet, ohne etwas Gebautes zu entfernen.
- **W3 Die Vorschau zeigt das vollständige Ergebnis:** neue Fahrbahn, jede neue Kreuzungsfläche, jedes geteilte Stück und alles, was wegfällt. Vorschau und Bau benutzen **dieselbe** Änderungsliste (N1), nicht zwei Berechnungen.
- **W4 Zahlen an der Maus:** Länge und Winkel zum Anschluss. Beim Bogen dazu der Halbmesser und, wenn er zu eng ist, für welches Fahrzeug.

**Anschließen**

- **W5 Nur die Maus wählt den Anschluss.** Gemessen wird vom echten Mauspunkt auf dem Boden, nie von einem Punkt, den eine Hilfslinie schon verschoben hat.
- **W6 Eine Straße ist getroffen,** wenn die Maus auf ihrer Fahrbahn steht oder höchstens 12 Pixel daneben, nie mehr als 4 m. Ein Knoten ist getroffen ab 16 Pixeln, nie mehr als 6 m. Die Grenze in Metern gilt immer. Beim Herauszoomen wird das Fangen also nicht grober.
- **W7 Das Ziel leuchtet mit Namen,** bevor geklickt wird: „schließt an Hafenstraße an“. Es leuchtet genau eine Straße. Leuchtet keine, bleibt das Ende offen, und das zeigt die Vorschau mit einem offenen Ringzeichen.
- **W8 Kommen zwei Straßen in Frage,** gewinnt die, auf deren Fahrbahn die Maus steht. Steht sie auf keiner, die nähere. Unterscheiden sich die Abstände um weniger als 1 m, rastet nichts ein, bis die Maus näher an einer ist.
- **W9 Winkel, Länge und Hilfslinien dürfen das Ziel nicht wechseln.** Ist eine Straße getroffen, darf eine Winkelhilfe nur noch die Stelle **auf derselben Straße** verschieben, höchstens 3 m. Liegt der glatte Winkel weiter weg, gewinnt die Mausstelle und der Winkel bleibt krumm.
- **W10 Der Befehl enthält das Ziel:** „beginnt an Knoten 17“, „endet auf Stück 42 bei 31.250 mm“ oder „offen bei x, y“. Der Bauzustand prüft nur noch, ob es das Ziel gibt, und sucht nie selbst nach einem besseren.
- **W11 Zu nah an einer Kreuzung gibt es nicht.** Wäre das Reststück bis zum nächsten Knoten kürzer als das Mindestmaß aus N9, rastet das Ende an diesem Knoten ein, und der leuchtet dann statt der Straße.
- **W12 Knapp daneben ist sichtbar daneben.** Bleibt ein offenes Ende ohne Anschluss näher als 3 m an einer anderen Fahrbahn, markiert die Vorschau die Lücke. Würde die neue Fahrbahn die andere berühren, gilt das als Zeigen auf diese Straße, und sie leuchtet.

**Kreuzen und danebenlegen**

- **W13 Jede Straße, die der neue Zug auf gleicher Höhe überquert, wird zur Kreuzung.** Die Vorschau zeigt jede einzeln mit einem Punkt. Wer das nicht will, hebt den Zug an oder senkt ihn ab (später).
- **W14 Spitze Winkel:** ab 60 Grad ohne Hinweis. Von 30 bis 60 Grad wird gebaut, und die Vorschau zeigt, welche Abbiegung ein Sattelzug nicht schafft. Von 15 bis 30 Grad wird gebaut, die spitze Ecke bleibt für alle Fahrzeuge gesperrt. Unter 15 Grad liegen die Fahrbahnen über eine lange Strecke aufeinander, das geht nicht (Rechnung in Abschnitt 6.4). Dann bietet das Werkzeug zwei Auswege an: das Ende mit einem Bogen steiler heranführen oder parallel daneben legen.
- **W15 Dicht nebeneinander:** Zieht man innerhalb von 4 m neben einer Straße mit weniger als 5 Grad Abweichung, rastet der Zug auf „parallel, Rand an Rand“ oder auf den zuletzt benutzten Abstand ein. Zwei Fahrbahnen dürfen sich berühren, aber nicht überdecken. Sie sind dabei **nicht** verbunden.
- **W16 Auf einer vorhandenen Straße entlangziehen** baut nichts doppelt. Die Vorschau sagt „Hier liegt schon Hafenstraße“ und bietet „Typ ändern“ an.
- **W17 Sich selbst kreuzen** darf ein Zug, wenn der Winkel nach W14 passt. An der Stelle entsteht ein Knoten.

**Hilfen**

- **W18 Höchstens zwei Hilfslinien zugleich,** eine je Richtung (BAUEN.md, Regel 8). Vorgabe: Anschluss, rechter Winkel und Winkel in 15-Grad-Schritten sind an. Hilfslinien ferner Straßen und das Raster sind aus. Das ist die Umkehrung von Cities: Skylines 2 und folgt dem Rat der Spieler dort [Q7, Q8].
- **W19 Die Winkelhilfe greift nur knapp:** höchstens 2 Grad und nur, wenn sich das Ende dadurch um weniger als 3 m verschiebt. Bei 100 m Länge sind das 1,7 Grad, bei 300 m noch 0,6 (Ableitung: arcsin(3 ÷ Länge)). Umschalttaste hält den aktuellen Winkel fest, Strg schaltet alle Hilfen aus, **der Anschluss bleibt dabei an.** Wer auch den nicht will, hält zusätzlich Alt.
- **W20 Abgelehnt wird nur:** Überdeckung mit einem Bauwerk, Wasser, Kartenrand unter zu flachem Winkel, ein Bogen enger als das Mindestmaß der Straßenart und W14 unter 15 Grad. Jede Ablehnung markiert die Stelle und nennt die Abhilfe.

## 4. Netzregeln

### 💬 Vorschlag: Was gespeichert wird

| Gespeichert | Inhalt | Ändert sich |
|---|---|---|
| **Zug** | Nummer, Mittellinie als feste Punktfolge in Millimetern | nie. Er entsteht beim Bauen und verschwindet mit seinem letzten Stück |
| **Stück** | Nummer, Zug, Anfang und Ende als Strecke auf dem Zug, Knoten an beiden Enden, Straßenart, Richtung, Name | nur beim Teilen, Verbinden, Typändern und Abreißen dieses Stücks |
| **Knoten** | Nummer, Ort, Höhe, Einstellungen des Spielers (Ampel, Kreisverkehr) | sein Ort nie, außer durch „Verschieben“ |
| Kreuzungsfläche, Ränder, Markierung, Fahrlinien | **nicht gespeichert,** aus dem Knoten und seinen eigenen Stücken berechnet | nur, wenn sich eines davon ändert |

Laternen, Tore und Schilder hängen an Zug und Strecke, nicht am Stück. So überstehen sie jedes Teilen an ihrem Platz.

### 💬 Vorschlag: Regeln N1 bis N14

- **N1 Erst planen, dann ausführen.** Aus Befehl und Bauzustand entsteht eine Änderungsliste mit neuen, entfernten und geänderten Einträgen samt Nummern. Die Vorschau zeichnet sie, der Klick führt sie aus.
- **N2 Kein Durchlauf über das ganze Netz.** Aufräumen, Zusammenlegen naher Punkte und Glätten gibt es weder beim Bauen noch beim Laden.
- **N3 Teilen:** Aus Stück A von 0 bis 100 m wird A von 0 bis 40 m und ein neues Stück B von 40 bis 100 m, beide auf demselben Zug. Die Mittellinie bleibt Millimeter für Millimeter gleich. Der vordere Teil behält die Nummer, beide erben Art, Richtung und Name.
- **N4 Kreuzen:** Beide Straßen werden an der Schnittstelle geteilt, und beide enden dort am selben neuen Knoten.
- **N5 Schnittstelle:** Der Ort des Knotens ist der gerundete Schnittpunkt. Jedes Stück merkt sich dazu die Strecke auf seinem Zug. Die höchstens 1 bis 2 mm Unterschied zwischen beiden liegen in der Kreuzungsfläche und sind nicht zu sehen.
- **N6 Abreißen trifft genau ein Stück.** Die Knoten an seinen Enden bleiben, solange dort noch etwas anschließt. Ein Knoten ohne Stück verschwindet.
- **N7 Verbinden nach dem Abreißen:** Bleiben an einem Knoten genau zwei Stücke übrig, die auf demselben Zug direkt aneinanderstoßen und in Art, Richtung und Name gleich sind, werden sie wieder eines. Es behält die Nummer des vorderen. Hat der Spieler dort bewusst geteilt oder etwas eingestellt, bleibt der Knoten.
- **N8 Zwei Straßen von verschiedenen Zügen wachsen nie von selbst zusammen,** auch wenn sie in einer Flucht liegen. Sie teilen sich einen Knoten, das genügt fürs Fahren.
- **N9 Kürzestes Stück zwischen zwei Knoten:** so lang, dass sich die beiden Kreuzungsflächen **ohne Ausrundung** nicht überdecken, dazu 1 m. Bei zwei rechtwinkligen Querstraßen von 7 m Breite sind das 8 m (Ableitung: 3,5 + 3,5 + 1). Darunter greift W11.
- **N10 Bestand geht vor.** Reicht der Platz nicht für volle Eckradien, bekommt die **neue** Ecke den kleineren. Eine bestehende Ecke verliert ihren Radius nur an dem Knoten, an den angeschlossen wird, nie am nächsten.
- **N11 Keine Kettenreaktion.** Die Form eines Knotens hängt nur an seinen eigenen Stücken und deren Straßenart. Sie darf nicht davon abhängen, wie der Nachbarknoten aussieht. Nahe Knoten bleiben zwei Knoten und werden höchstens beim Zeichnen und in der Vorfahrt als eine Kreuzung behandelt.
- **N12 Typ ändern** betrifft das angeklickte Stück und die Form seiner beiden Knoten. Mittellinie, Nummern und Nachbarn bleiben. Wird die Straße breiter, wählt der Spieler links, mittig oder rechts, wie in Cities: Skylines 2 [Q3]. Links und rechts verschieben die Fahrbahn gegenüber der Mittellinie, der Zug bleibt.
- **N13 Rückgängig setzt die alten Einträge samt Nummern zurück.** Es ist nicht dasselbe wie Abreißen: Zwischen Bau und Abriss kann der Spieler mehr gebaut haben.
- **N14 Nummern werden nie neu vergeben.** Tore, Laternen, Routen und Befehle anderer Mitspieler verweisen darauf.

### Wer darf sich ändern?

Das ist die Tabelle für die Prüfung in BAUEN.md, Abschnitt 8. Alles, was hier nicht steht, muss vorher und nachher gleich sein.

| Eingriff | Neu | Ändert sich | Nur die Form der Kreuzung | Bleibt ausdrücklich gleich |
|---|---|---|---|---|
| Ziehen, beide Enden offen | 1 Stück, 2 Knoten | nichts | nichts | alles |
| Ende an offenem Ende oder Knoten | 1 Stück | nichts | dieser Knoten | die Stücke dort: Mittellinie, Art, Nummer |
| Ende mitten auf einer Straße | 1 Stück, 1 Knoten, 1 abgeteiltes Stück | das getroffene Stück wird kürzer | der neue Knoten | die äußeren Knoten des getroffenen Stücks |
| Quer über drei Straßen | 4 Stücke, 3 Knoten dazu, 3 abgeteilte Stücke | die drei getroffenen Stücke | die drei neuen Knoten | alle anderen Stücke dieser Straßen |
| Stück abreißen | nichts | die beiden Knoten, bei N7 je ein verbundenes Paar | die beiden Knoten | alles ab dem jeweils nächsten Knoten |
| Typ ändern | nichts | dieses Stück | seine beiden Knoten | Nachbarstücke und deren andere Knoten |
| Ampel, Kreisverkehr | nichts | dieser Knoten | dieser Knoten | die Stücke, beim Kreisverkehr ihre sichtbare Länge |

**Offen ausgesprochen:** Beim Abreißen verschwindet eine Kreuzungsfläche, und der Straßenrand der **anderen** Straße schließt sich dort wieder. Das ist gewollt und die einzige Änderung an etwas, das nicht angeklickt wurde. BAUEN.md, Regel 1, erlaubt sie („höchstens die Straße, an die es direkt anschließt“).

### Prüfungen, die beide Fehler ausschließen

1. **Fingerabdruck:** je Stück eine Prüfsumme aus Art, Richtung, Mittelpunkten und den Nummern seiner Knoten, je Knoten eine aus Ort und Umriss. Nach jedem zufälligen Eingriff dürfen sich nur Fingerabdrücke aus der Tabelle oben ändern.
2. **Vor und zurück:** Ziehen und dieselben neuen Stücke abreißen ergibt denselben Bauzustand wie vorher. Rückgängig ebenso, dort einschließlich aller Nummern.
3. **Leuchten gleich Verbinden:** Aus zufälligen Mauswegen, Kameraabständen und Winkeln, besonders 0,1 bis 5 Grad neben einem glatten Winkel, wird gebaut. Die verbundene Nummer muss die sein, die geleuchtet hat, und der Endpunkt höchstens 6 m neben der Maus liegen.
4. **Reihenfolge egal beim Berechnen:** Alle Kreuzungsflächen aus dem gespeicherten Netz neu berechnet ergeben dasselbe wie die nach und nach entstandenen.

## 5. BAUEN.md, Abschnitt 5, geprüft

| Aussage dort | Urteil | Grund und Ergänzung |
|---|---|---|
| „Straßen werden mit Klicks gezogen: gerade, als Bogen oder als freie Kurve.“ | **bestätigt, ergänzen** | entspricht Cities: Skylines 2 [Q3]. Es fehlen fortlaufend und parallel. Fortlaufend ist fürs erste Baulabor wichtiger als die freie Kurve, denn damit folgt man einem Ufer |
| „Kreuzungen entstehen dort, wo sich zwei treffen.“ | **bestätigt, genauer fassen** | in Cities: Skylines 2 genauso [Q4]. Steht aber im Widerspruch zu Regel 5 („Verbunden wird, worauf der Spieler zeigt“), wenn man quer über eine Straße zieht. Vorschlag: Fürs **Ende** gilt das Zeigen, **unterwegs** wird jede überquerte Straße zur Kreuzung, und beides ist vor dem Klick zu sehen (W7, W13) |
| „An einem Kreuzungspunkt endet das Stück.“ | **bestätigt** | N3 und N4 |
| „Jedes Stück lässt sich einzeln abreißen, der Rest bleibt liegen.“ | **bestätigt, Lücke** | Was mit dem Knoten geschieht, fehlt. Ohne Zusammenwachsen bleiben unsichtbare Trennstellen zurück, und Regel 9 („Abreißen stellt den Zustand davor wieder her“) wäre verletzt. N6 und N7 schließen das |
| „Ein offenes Ende bleibt offen, ohne Kreisel. Lkw brauchen dort später einen Wendeplatz, den der Spieler setzt.“ | **bestätigt** | Als Maß taugen 26 m Durchmesser. R13 führt sie als Annahme (Abschnitt 5.3), jetzt sind sie belegt: Jedes Fahrzeug auf deutschen Straßen muss einen Kreis mit 12,50 m Außenradius schaffen und darf dabei höchstens 7,20 m Breite überstreichen [Q10]. 25 m sind also das Minimum, 26 m lassen beidseits einen halben Meter Luft (Ableitung) |
| „Zum Start drei Arten: Einbahn, zwei Spuren, vier Spuren.“ | **bestätigt** | reicht zum Prüfen aller Netzregeln, weil verschiedene Breiten vorkommen |
| „Der Typ lässt sich nachträglich ändern, ohne neu zu bauen.“ | **bestätigt, ergänzen** | Es fehlt, was beim Verbreitern geschieht: N12. Und wie viel sich ändert: In Cities: Skylines 2 ärgert Spieler, dass das Ersetzen ein ganzes Stück erfasst und man es nicht unterteilen kann [Q11]. Deshalb ein kleines Werkzeug „Teilen“ |

**Außerdem in BAUEN.md anpassen:** Abschnitt 3, Regel 1 spricht von „der Straße“, an die etwas anschließt. Zieht man quer über drei Straßen, sind es drei. Genauer wäre: „höchstens die Stücke, die es direkt berührt“.

**Widerspruch zum Konzept:** Abschnitt 1, Eintrag vom 2026-12-30, verlangt, dass Straßen „überall glatt aneinander andocken“, und meint damit weniger Ablehnungen. Die dritte Fassung hat das mit größerer Fangweite gelöst. Das hat den zweiten Fehler verschärft. Glatt andocken heißt hier: Der Bogen an der Ecke passt sich an (N10). Es heißt nicht: Die Straße sucht sich ein Ziel.

## 6. Verfahren dahinter

### 6.1 Ganze Zahlen auf jedem Rechner

| Frage | Befund | Einordnung für PORTSIM |
|---|---|---|
| Warum kein Sinus im Bauzustand? | Microsoft schreibt zu `Math.Sin`, dass das genaue Ergebnis je nach Betriebssystem und Prozessor verschieden sein kann [Q12] | im Bauzustand verboten: Sin, Cos, Atan2, Pow. Erlaubt: + − × ÷ auf ganzen Zahlen, ganzzahlige Wurzel (gibt es schon in `Karte.Wurzel`) |
| Wo darf Fließkomma vorkommen? | im Werkzeug vor dem Klick und beim Zeichnen | Der Befehl trägt fertige Millimeter. Wie der Rechner des Spielers darauf kam, ist für alle anderen egal (Ableitung) |
| Reicht `long`? | Flächenrechnung ja: bei 16 km Kantenlänge höchstens 5,1 × 10¹⁴. **Schnittpunkt nein:** Fläche mal Strecke ergibt bis 8,2 × 10²¹, `long` endet bei 9,2 × 10¹⁸ (Ableitung) | `Int128` für das Zwischenergebnis. Der heutige Code teilt vorher auf Millionstel herunter und verliert dabei Genauigkeit |
| Wie sortiert man Straßen um einen Knoten? | ohne Winkel: erst nach Halbebene, dann mit dem Vorzeichen des Kreuzprodukts | genau, ohne Rundung. Bei gleicher Richtung entscheidet die Nummer des Stücks |
| Runden | Rechnen mit ganzen Zahlen hat überall denselben Fehler von höchstens einer Einheit, Fließkomma je nach Größe der Zahl verschieden. So begründet die Bibliothek Clipper2 ihre ganzzahlige Rechnung [Q13] | eine einzige Rundungsfunktion, kaufmännisch, für negative Werte gespiegelt (gibt es in `Achse.Rund`) |

**Warum Teilen nicht neu runden darf (Ableitung, selbst gerechnet):** Wird eine Gerade 20-mal geteilt und jeder Teilpunkt auf Millimeter gerundet, weicht sie höchstens 2 mm ab. Das sieht niemand. Dient aber ein 5 m langer Rest als neue Gerade und wird auf 500 m verlängert, liegt das Ende im Mittel 28 mm, im schlechtesten von 3.000 Fällen 118 mm daneben. Und „vorher gleich nachher“ ist sofort verletzt. Mit festem Zug und Strecken darauf (N3) entsteht der Fehler gar nicht.

### 6.2 Kurven

| Verfahren | Stärke | Schwäche | Eignung |
|---|---|---|---|
| **Gerade und Kreisbogen,** auch zwei Bögen hintereinander | Halbmesser ist überall bekannt und sofort mit dem Wendekreis vergleichbar. Der Rand ist wieder ein Kreisbogen | S-Kurven brauchen zwei Bögen | **für „Bogen“ und „fortlaufend“** |
| **Kubische Bézier-Kurve** | frei formbar, in Spielen verbreitet°. Teilen in der Mitte braucht nur Addieren und Halbieren° | Halbmesser schwankt und muss abgetastet werden. Der Rand ist keine Bézier-Kurve, sondern vom Grad 10 und nur anzunähern [Q14] | für „freie Kurve“ |
| Übergangsbögen (Klothoiden) | so baut man Landstraßen° | brauchen Winkelfunktionen, bei Hafentempo nicht zu sehen | weglassen |

° allgemein bekannt, nicht einzeln belegt.

`💬 Vorschlag:` **Gespeichert wird bei allen Arten dasselbe: eine Punktfolge in Millimetern.** Das Werkzeug rechnet die Kurve einmal aus, der Befehl enthält die Punkte. Teilen, Fußpunkt, Rand und Schnitt laufen danach nur noch auf geraden Stücken. Zwei Vorteile: Ein späteres, besseres Kurvenverfahren verändert keinen alten Spielstand, und das Baulabor braucht keine Kurvenmathematik im Bauzustand. Die ursprünglichen Klickpunkte werden zusätzlich gemerkt, damit man einen Zug später verschieben kann.

**Abstand der Punkte (Ableitung: Sehne = 2 × √(2 × Radius × Fehler)),** erlaubter Fehler 10 mm:

| Halbmesser | 15 m | 30 m | 60 m | 150 m | 500 m |
|---|---|---|---|---|---|
| ein Punkt alle | 1,1 m | 1,5 m | 2,2 m | 3,5 m | 6,3 m |

Ein rechtwinkliger Bogen mit 30 m Halbmesser hat also rund 30 Punkte. Fürs Bild darf Godot zwischen den Punkten zusätzlich glätten.

### 6.3 Ränder und Versatz

- **Jeder Punkt wandert quer zur mittleren Richtung seiner beiden Nachbarstücke,** Weite geteilt durch den Kosinus des halben Knicks. A/B Street beschreibt dasselbe und kappt die Spitze, wenn sie an einem scharfen Knick zu weit hinausläuft [Q15]. Der heutige Code (`Linie.Daneben`) lässt die Division weg. Bei Punkten nach 6.2 macht das unter 1 mm aus, an einem harten Knick wird die Straße aber zu schmal.
- **Innen darf der Rand nicht umklappen.** Das geschieht, wenn der Halbmesser so groß ist wie die Weite des Versatzes [Q14]. `💬 Vorschlag:` kleinster Halbmesser der Mittellinie = halbe Breite plus 5 m, mindestens aber der Wert der Straßenart.
- **Parallele Straßen sind ein eigener Zug,** aus dem Versatz einmal ausgerechnet und danach unabhängig. Sonst würde das Ändern der einen die andere bewegen.
- **Harte Knicke** entstehen nur an Knoten. Zwei Stücke mit Knick sind eine Kreuzung mit zwei Armen und werden genauso ausgerundet.

### 6.4 Kreuzungsfläche

**Das bewährte Verfahren** beschreibt A/B Street ausführlich, die Bibliothek osm2streets ist daraus entstanden [Q15, Q16]:

1. Jede Straße bekommt aus Mittellinie und Breite einen linken und einen rechten Rand.
2. Die Straßen werden rund um den Knoten sortiert.
3. Für je zwei Nachbarn wird gesucht, wo sich ihre zugewandten Ränder schneiden.
4. Jede Straße wird bis hinter ihren entferntesten Schnittpunkt gekürzt, und zwar rechtwinklig zur Fahrbahn.
5. Die Enden und die Schnittpunkte ergeben den Umriss der Kreuzung.

Die Autoren nennen selbst die Schwächen: Bei drei fast gleichlaufenden Straßen wird die Fläche viel zu groß, dafür gibt es einen Sonderfall. Dicht beieinanderliegende Kreuzungen werden unbrauchbar, wenn man sie nicht zusammenfasst. Und eine Kreuzung, in der ein Fahrzeug zur Hälfte stehen bleibt, sperrt alles andere [Q15].

**Was davon hier anders sein muss:** osm2streets legt zu kurze Stücke im Netz selbst zusammen [Q16]. Dort ist das richtig, denn niemand baut von Hand weiter. In PORTSIM würde es fremde Knoten verändern. Deshalb N9 bis N11.

**Wie weit reicht eine Kreuzung in die Straße hinein? (Ableitung)** Abstand vom Knoten bis zum Schnitt der Ränder: (b₂ + b₁ × cos α) ÷ sin α, mit b als halber Breite und α als Winkel zwischen den Straßen. Dazu kommt für eine Ausrundung mit Radius r die Strecke r ÷ tan(α ÷ 2). Zwei Straßen mit je 7 m Breite:

| Winkel | nur die Ränder | mit 6 m Eckradius | mit 12 m Eckradius | stumpfe Ecke gegenüber mit 12 m |
|---|---|---|---|---|
| 90° | 3,5 m | 9,5 m | 15,5 m | 15,5 m |
| 75° | 4,6 m | 12,4 m | 20,2 m | 11,9 m |
| 60° | 6,1 m | 16,5 m | 26,8 m | 8,9 m |
| 45° | 8,4 m | 22,9 m | 37,4 m | 6,4 m |
| 30° | 13,1 m | 35,5 m | 57,8 m | 4,2 m |
| 15° | 26,6 m | 72,2 m | 117,7 m | 2,0 m |

Daraus folgen drei Regeln:

- **In die spitze Ecke gehört ein kleiner Radius.** Sonst frisst sie bei 30 Grad fast 60 m Straße. `💬 Vorschlag:` Eckradius so wählen, dass die Ausrundung höchstens 15 m Straße verbraucht. Für 7-m-Straßen heißt das 12 m bei 90 Grad, 9 m bei 60, 6 m bei 45, 4 m bei 30 (Ableitung: r = 15 × tan(α ÷ 2), gerundet und auf 12 begrenzt).
- **Wer spitz abbiegt, muss fast wenden.** Bei 30 Grad dreht das Fahrzeug um 150 Grad. Ob ein Sattelzug das schafft, entscheidet der Kreis aus [Q10], nicht das Bauverbot.
- **Unter 15 Grad** ist die Kreuzung länger als viele Stücke im Hafen. Außerdem wandert der Schnittpunkt dann schon bei 1 mm Verschiebung um 4 mm, bei 1 Grad um 57 mm (Ableitung: 1 ÷ sin α). Der bestehende Code zieht die Grenze ebenfalls bei 15 Grad.

**Was Planer sagen:** Der angestrebte Winkel ist 90 Grad. Eine Vorgabe aus Iowa baut Kreuzungen unter 60 Grad um [Q17]. Einigkeit über den kleinsten Winkel gibt es laut einer US-Behörde nicht [Q18]. Für häufig abbiegende große Lastzüge empfiehlt Texas Eckradien ab 40 Fuß, also 12 m [Q19]. Das passt zu den 10 bis 14 m an Kreiseln aus R13, Abschnitt 5.3.

**Zusammengefasst in Schritten für PORTSIM:** Arme genau sortieren (6.1), Nachbarränder schneiden (Int128), kürzen, Eckradius nach Regel oben begrenzen, Umriss als Punktfolge, Haltelinie am gekürzten Ende. Rechenaufwand: nur die Knoten aus der Änderungsliste, also meist einer bis vier.

**Zwei Arme am Knoten:** gleiche Breite und kein Knick: keine Fläche, die Fahrbahn läuft durch. Verschiedene Breite: ein Übergangsstück von etwa 3 m je Meter Breitenunterschied (gesetzt). **Ein Arm:** gerade abgeschnitten, kein Kreisel.

### 6.5 Gelände

- **Das Naturgelände bleibt gespeichert, Straßen sind Abdrücke darauf.** Nach jedem Eingriff werden nur die Felder neu berechnet, die unter der alten oder neuen Straße samt Böschung liegen. Reißt man ab, ist das Naturgelände exakt wieder da. Der heutige Code hält es bereits vor (`Karte.Natur`).
- **Vorbild:** Der Godot Road Generator ebnet das Gelände auf Straßenhöhe ein, mit einstellbarem Rand und Auslauf, fertig für den Geländezusatz Terrain3D [Q20].
- **Die Fahrbahn ist ein eigenes Bauteil über dem Gelände,** mit eigener Kante und Böschung. Das Gelände darunter wird 0,2 m tiefer gelegt (gesetzt), damit nichts durchkommt. Ein Höhenpunkt alle 10 m (BAUEN.md, Abschnitt 2) kann einer schrägen Straße nicht folgen, deshalb darf die sichtbare Kante nie am Gelände hängen.
- **Höhe entlang der Straße:** Anfang und Ende nehmen die Höhe des Anschlusses oder des Bodens, dazwischen gleichmäßig. Überquert der Zug eine Straße, gilt dort **deren** Höhe. Bestehendes bewegt sich nicht.
- **Zwei Abdrücke überlappen:** Es zählt der Reihe nach Straße vor Böschung, bei zwei Böschungen die Höhe der näheren Straße, bei Gleichstand die kleinere Nummer. So hängt das Ergebnis nicht von der Baureihenfolge ab.

### 6.6 Freie Beispiele

Zum Lesen und Vergleichen, **nicht zum Übernehmen.** Die Lizenz wurde jeweils in der Lizenzdatei nachgesehen.

| Projekt | Sprache | Lizenz | Wozu ansehen | Grenze |
|---|---|---|---|---|
| [A/B Street](https://github.com/a-b-street/abstreet) und [osm2streets](https://github.com/a-b-street/osm2streets) | Rust | Apache 2.0 [Q21] | Kreuzungsflächen, kurze Stücke, rund 30 schwierige Fälle als Testdaten | Fließkomma, legt Knoten zusammen |
| [Godot Road Generator](https://github.com/TheDuckCow/godot-road-generator) | GDScript | MIT [Q20] | Fahrbahn, Übergänge, Gelände, Nutzung im laufenden Spiel | nennt sich selbst unfertig [Q20], Fließkomma, Netz und Bild nicht getrennt |
| [Terrain3D](https://github.com/TokisanGames/Terrain3D) | C++ | MIT [Q22] | Höhen im laufenden Spiel ändern | nur Bild |
| [Clipper2](https://github.com/AngusJohnson/Clipper2) | C#, C++ | Boost 1.0 [Q13] | Flächen verschneiden und versetzen, innen ganzzahlig, Bereich bis 62 Bit | keine Kreuzungslogik. Gut für die Prüfung „überdeckt sich etwas?“ |
| [TM:PE](https://github.com/CitiesSkylinesMods/TMPE) | C# | MIT [Q23] | Regeln an Kreuzungen, Spuren, Vorfahrt | an Cities: Skylines 1 gebunden |

`💬 Vorschlag:` selbst schreiben. Der Kern sind wenige hundert Zeilen, und keines der Beispiele erfüllt „ganzzahlig“ und „ändert nur Berührtes“ zugleich.

## 7. Schwierige Fälle, vorläufige Kurzliste

Für das Baulabor reichen diese zwölf zum Anfang. Die vollständige Liste folgt mit Etappe 2.

| Nr. | Fall | Erwartet |
|---|---|---|
| 1 | Straße 1,5 Grad schräg zu einer Hafenstraße in 20 m Abstand ziehen, Ende auf einer Querstraße | schließt an die leuchtende Querstraße an, die parallele bleibt unberührt |
| 2 | dasselbe bei 1.000 m Kameraabstand | dasselbe Ergebnis, Endpunkt höchstens 6 m neben der Maus |
| 3 | Straße links ziehen, rechts im Terminal liegen fünf Straßen | keine Änderung an den fünf |
| 4 | Querstraße über drei Straßen, danach alle vier neuen Stücke abreißen | Bauzustand wie vorher, die drei Straßen sind wieder je ein Stück |
| 5 | Ende 5 m neben einer bestehenden Kreuzung | rastet an der Kreuzung ein |
| 6 | Ende 9 m neben einer bestehenden Kreuzung | neue Kreuzung mit kleinerem Eckradius, die alte sieht aus wie vorher |
| 7 | Kreuzung unter 25 Grad | wird gebaut, spitze Ecke gesperrt und so angezeigt |
| 8 | Kreuzung unter 10 Grad | geht nicht, Stelle markiert, Bogen und parallel als Auswege |
| 9 | neue Straße mit 1 m Abstand neben einer alten | rastet auf Rand an Rand, nicht verbunden |
| 10 | mittleres von drei Stücken abreißen | die äußeren bleiben mit offenen Enden liegen |
| 11 | ein Stück auf vier Spuren ändern | nur dieses Stück und die Form seiner zwei Knoten ändern sich |
| 12 | Ziehen, Rückgängig, Wiederholen, 100-mal | Prüfsumme pendelt zwischen genau zwei Werten |

## Quellen (Stand Etappe 1)

Alle abgerufen am 2026-12-30. „Seite“: selbst geöffnet. „Auszug“: nur Text aus der Suche. „Kopie“: gelesen in der öffentlichen Sammlung [Cities2-MCP](https://github.com/mayor-modder/Cities2-MCP) (CC BY-SA 3.0), verlinkt ist das Original.

| Nr. | Quelle | Herausgeber, Jahr | Gelesen |
|---|---|---|---|
| Q1 | [Patch 1.1.X](https://cs2.paradoxwikis.com/Patch_1.1.X) | Paradox über das Wiki, 2024 | Kopie |
| Q2 | [CityEngine: Cleanup graph](https://doc.arcgis.com/en/cityengine/latest/help/help-cleanup-streets.htm) | Esri, laufend | Seite |
| Q3 | [Roads](https://cs2.paradoxwikis.com/index.php?title=Roads&oldid=6497) | Wiki zu Cities: Skylines 2, von Spielern gepflegt, Teile zuletzt für 1.0 geprüft | Kopie |
| Q4 | [Road Tools](https://www.paradoxinteractive.com/games/cities-skylines-ii/features/road-tools) | Colossal Order und Paradox, 2023 | Seite |
| Q5 | [Bulldozing Roads Bug](https://steamcommunity.com/app/949230/discussions/0/4031347929697390590) | Spieler, Steam | Seite |
| Q6 | [Grid Pattern Issue](https://steamcommunity.com/app/949230/discussions/0/3937895062998876459) | Spieler, Steam | Seite |
| Q7 | [Gaps between tiles](https://steamcommunity.com/app/949230/discussions/0/4328601129273074437) | Spieler, Steam, 2024 | Seite |
| Q8 | [Angle snapping](https://steamcommunity.com/app/949230/discussions/0/4030224296642027359) | Spieler, Steam | Seite |
| Q9 | [CityEngine: Merge nodes](https://doc.arcgis.com/en/cityengine/latest/help/edit-streets-merge-nodes.htm) | Esri, laufend | Seite |
| Q10 | [StVZO § 32d, Kurvenlaufeigenschaften](https://www.gesetze-im-internet.de/stvzo_2012/__32d.html) | Bundesministerium der Justiz | Seite |
| Q11 | [How to replace only a segment](https://steamcommunity.com/app/949230/discussions/0/3877095833482036050) | Spieler, Steam, 2023 | Seite |
| Q12 | [Math.Sin](https://learn.microsoft.com/en-us/dotnet/api/system.math.sin) | Microsoft, laufend | Seite |
| Q13 | Clipper2: [Robustness](https://www.angusj.com/clipper2/Docs/Robustness.htm), [Overview](https://www.angusj.com/clipper2/Docs/Overview.htm), [Lizenz](https://github.com/AngusJohnson/Clipper2/blob/main/LICENSE) | Angus Johnson, 2025 | Seiten |
| Q14 | [Parallel curves of cubic Béziers](https://raphlinus.github.io/curves/2022/09/09/parallel-beziers.html) | Raph Levien, 2022 | Seite |
| Q15 | [Intersection geometry](https://a-b-street.github.io/docs/tech/map/geometry/index.html) | Dustin Carlino, A/B Street, 2021 | Seite |
| Q16 | osm2streets: [How it works](https://github.com/a-b-street/osm2streets/blob/main/docs/how_it_works.md), Quelltext `geometry/mod.rs` | A/B Street, 2022 | Seiten |
| Q17 | [Design Manual 6A-8](https://iowadot.gov/design-manual/chapter-6-geometric-design/6a-8-intersection-alignment-and-realignment) | Iowa DOT | Auszug |
| Q18 | [Impact of Intersection Angle on Highway Safety](https://www.fhwa.dot.gov/publications/research/safety/20067/index.cfm) | FHWA, USA | Seite, nur Zusammenfassung |
| Q19 | [Minimum Turning Radii](https://www.txdot.gov/manuals/des/rdw/chapter-13--intersections/13-10-additional-intersection-design-consideration/13-10-1-minimum-turning-radii.html) | Texas DOT | Seite |
| Q20 | Godot Road Generator: [README](https://github.com/TheDuckCow/godot-road-generator), [Lizenz](https://github.com/TheDuckCow/godot-road-generator/blob/main/LICENSE) | Moo-Ack! Productions, 2025 | Seiten |
| Q21 | Lizenzen: [osm2streets](https://github.com/a-b-street/osm2streets/blob/main/LICENSE), [A/B Street](https://github.com/a-b-street/abstreet/blob/main/LICENSE) | A/B Street | Seiten |
| Q22 | [Terrain3D, Lizenz](https://github.com/TokisanGames/Terrain3D/blob/main/LICENSE.txt) | Cory Petkovsek, Roope Palmroos und andere | Seite |
| Q23 | [TM:PE, Lizenz](https://github.com/CitiesSkylinesMods/TMPE/blob/master/LICENSE) | TM:PE-Team | Seite |
