# R22 Straßen: Werkzeug, Netz und Katalog

Stand 2026-12-30 · Bearbeitet von claude-code · Auftrag: [AUFTRAEGE.md](AUFTRAEGE.md), Regeln: [README](README.md)

**Etappe 2 von 2, fertig.** Zum Bauen zuerst lesen: Abschnitt 3 (Werkzeugregeln), 4 (Netzregeln und wer sich ändern darf), 8 (Katalog) und 10 (Testfälle). Die Abschnitte 1 bis 6 standen schon in Etappe 1 und haben ihre Nummern behalten. Seitdem geändert: W6, W14, W19 und der Eckradius in 6.4, weil eine Rechnung zum Sattelzug dazukam.

**Lesehilfe**

- `[Q1]` verweist auf die Quellenliste am Ende. „Kopie“ und „Auszug“ sind dort gekennzeichnet.
- **Ableitung:** selbst gerechnet, mit Rechenweg.
- **Code:** im Repo gelesen, Stand `5086ae0`, Ordner `spiel/`. Nicht im laufenden Spiel nachgestellt.
- **Spieler:** Aussage aus einem Forum. Sie zeigt, dass es diese Meinung gibt, nicht wie verbreitet sie ist.
- `💬 Vorschlag:` ist eine Idee fürs Spiel und keine Tatsache. Das gilt für alle Werkzeugregeln W und Netzregeln N samt ihren Zahlen, außer eine Quelle steht dabei.
- **°** ist allgemein bekannt, aber nicht einzeln belegt.
- **Wörter:** Ein **Zug** ist die Linie, die der Spieler in einem Schritt zieht. Ein **Knoten** ist ein Ende oder ein Kreuzungspunkt. Ein **Stück** reicht von Knoten zu Knoten und liegt auf genau einem Zug.

## 1. Kurzfassung

- **Beide Fehler haben dieselbe Wurzel: Das Netz wird bei jedem Eingriff neu erraten.** Es muss gespeichert sein, mit festen Nummern für Knoten und Stücke. Ein Eingriff ist eine kurze Liste „neu, weg, geändert“. Was nicht darauf steht, kann sich nicht ändern.
- **Die falsche Verbindung hat im Code drei mögliche Wege** (Abschnitt 2). Der wichtigste: Beim Einrasten auf einen Winkel darf das Ende bis 28 m von der Maus wegspringen.
- **Der Anschluss steht im Befehl:** „endet auf Stück 42 bei 31,25 m“. Angeschlossen wird, was leuchtet. Winkel- und Hilfslinien wechseln das Ziel nie.
- **Teilen verändert die Form nicht.** Stücke merken sich nur Anfang und Ende auf dem gezogenen Zug und wachsen nach dem Abreißen ohne Rest wieder zusammen.
- **Neues passt sich an Bestehendes an, nie umgekehrt.** Ist eine Ecke zu eng, bekommt sie einen kleineren Bogen statt einer Ablehnung.
- **Ganze Millimeter reichen,** Schnittpunkte brauchen Zwischenwerte mit 128 Bit. Sinus und Kosinus gehören nicht in den Bauzustand.
- **Maße:** 7 m für zwei Spuren, 4,5 m für eine Einbahn, Eckradius 12 m. Damit biegt ein Sattelzug rechtwinklig ab, schwenkt dabei aber über die Gegenspur (eigene Rechnung, 6.4).
- **Im Terminal ist echt fast alles nur aufgemalt.** Das stützt BAUEN.md, Abschnitt 4: eine Fläche, dazu Farbe. Gebaut werden Straßen erst, wo Verkehr getrennt werden soll.

## 2. Woher die beiden Fehler kommen

BAUEN.md, Abschnitt 2, nennt die Ursache für springende Fahrwege im Terminal. Beim Lesen des Codes kamen weitere Gründe dazu, die mit den Fahrwegen nichts zu tun haben und im neuen Baumodus wieder entstehen könnten.

**Falsch angeschlossen**

| Stelle im Code | Was dort geschieht | Folge |
|---|---|---|
| `Bauwerkzeug.Reichweite` | Fangweite = 2,2 % des Kameraabstands, zwischen 1 und 14 m. Kreuzungen bekommen ein Viertel dazu | ab rund 640 m Kameraabstand fängt eine Kreuzung aus 17,5 m Entfernung (Ableitung: 14 × 1,25). Eine Straße ist nur 8,6 m breit |
| `Bauwerkzeug.Frei` | Weicht die Richtung höchstens 3,5 Grad von einem 15-Grad-Schritt ab, wird sie dorthin gedreht. Liegt eine Linie in Fangweite, springt das Ende auf den Schnittpunkt mit ihr, erlaubt bis zur doppelten Fangweite | das Ende liegt bis 28 m neben der Maus. Bei 200 m Länge verschiebt allein die Drehung das Ende um bis zu 12 m, bei 300 m um 18 m (Ableitung: Länge × sin 3,5°) |
| `Planer.Strassen` | Beim Bauen werden Anschlüsse ein zweites Mal gesucht: Punkte näher als 500 mm gelten als dieselbe Kreuzung | was das Werkzeug gezeigt hat und was der Planer verbindet, sind zwei getrennte Entscheidungen |

Genau „leicht schräg“ ist der ungünstigste Fall: nahe genug an einem glatten Winkel, um gedreht zu werden, und lang genug, dass das Ende dadurch woanders landet. Welcher der drei Wege bei Leon zugeschlagen hat, ist nicht geprüft. Das Einrasten von Cities: Skylines 2 hatte denselben Fehler: Patch 1.1 behob, dass ein eingerastetes Straßenende zufällig an einer falschen Stelle lag [Q1]. Spieler berichten dort auch, dass sich eine Straße nur zusammen mit denen ringsum abreißen ließ [Q5].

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
- **W6 Eine Straße ist getroffen,** wenn die Maus auf ihrer Fahrbahn steht oder höchstens 12 Pixel daneben, nie mehr als 4 m. Ein Knoten ist getroffen ab 16 Pixeln, nie mehr als 6 m. Die Grenze in Metern gilt immer. Beim Herauszoomen wird das Fangen also nicht grober. Losgelassen wird erst ab dem Anderthalbfachen, damit nichts flackert ([R21](R21-baumodus.md), Abschnitt 5). R21 nennt allgemein höchstens 8 m, für Straßen gelten die engeren Werte hier.
- **W7 Das Ziel leuchtet mit Namen,** bevor geklickt wird: „schließt an Hafenstraße an“. Es leuchtet genau eine Straße. Leuchtet keine, bleibt das Ende offen, und das zeigt die Vorschau mit einem offenen Ringzeichen.
- **W8 Kommen zwei Straßen in Frage,** gewinnt die, auf deren Fahrbahn die Maus steht. Steht sie auf keiner, die nähere. Unterscheiden sich die Abstände um weniger als 1 m, rastet nichts ein, bis die Maus näher an einer ist.
- **W9 Winkel, Länge und Hilfslinien dürfen das Ziel nicht wechseln.** Ist eine Straße getroffen, darf eine Winkelhilfe nur noch die Stelle **auf derselben Straße** verschieben, höchstens 3 m. Liegt der glatte Winkel weiter weg, gewinnt die Mausstelle und der Winkel bleibt krumm.
- **W10 Der Befehl enthält das Ziel:** „beginnt an Knoten 17“, „endet auf Stück 42 bei 31.250 mm“ oder „offen bei x, y“. Der Bauzustand prüft nur noch, ob es das Ziel gibt, und sucht nie selbst nach einem besseren.
- **W11 Zu nah an einer Kreuzung gibt es nicht.** Wäre das Reststück bis zum nächsten Knoten kürzer als das Mindestmaß aus N9, rastet das Ende an diesem Knoten ein, und der leuchtet dann statt der Straße.
- **W12 Knapp daneben ist sichtbar daneben.** Bleibt ein offenes Ende ohne Anschluss näher als 3 m an einer anderen Fahrbahn, markiert die Vorschau die Lücke. Würde die neue Fahrbahn die andere berühren, gilt das als Zeigen auf diese Straße, und sie leuchtet.

**Kreuzen und danebenlegen**

- **W13 Jede Straße, die der neue Zug auf gleicher Höhe überquert, wird zur Kreuzung.** Die Vorschau zeigt jede einzeln mit einem Punkt. Wer das nicht will, hebt den Zug an oder senkt ihn ab (später).
- **W14 Spitze Winkel** (Rechnung in Abschnitt 6.4). Gebaut wird ab 15 Grad, die Vorschau zeigt an der spitzen Ecke, was geht:

  | Winkel | Spitze Ecke |
  |---|---|
  | ab 60 Grad | alle Fahrzeuge, kein Hinweis |
  | 45 bis 60 Grad | Sattelzug nur mit Ausholen über die ganze Straße, er wartet auf Gegenverkehr |
  | 15 bis 45 Grad | für Sattelzüge gesperrt, sie fahren einen Umweg. Unter 30 Grad auch für alle anderen |
  | unter 15 Grad | geht nicht, die Fahrbahnen liegen zu lange aufeinander |

  Auswege, die das Werkzeug anbietet: das Ende mit einem Bogen steiler heranführen oder parallel daneben legen.
- **W15 Dicht nebeneinander:** Zieht man innerhalb von 4 m neben einer Straße mit weniger als 5 Grad Abweichung, rastet der Zug auf „parallel, Rand an Rand“ oder auf den zuletzt benutzten Abstand ein. Zwei Fahrbahnen dürfen sich berühren, aber nicht überdecken. Sie sind dabei **nicht** verbunden.
- **W16 Auf einer vorhandenen Straße entlangziehen** baut nichts doppelt. Die Vorschau sagt „Hier liegt schon Hafenstraße“ und bietet „Typ ändern“ an.
- **W17 Sich selbst kreuzen** darf ein Zug, wenn der Winkel nach W14 passt. An der Stelle entsteht ein Knoten.

**Hilfen**

- **W18 Höchstens zwei Hilfslinien zugleich,** eine je Richtung (BAUEN.md, Regel 8). Vorgabe: Anschluss, rechter Winkel und Winkel in 15-Grad-Schritten sind an. Hilfslinien ferner Straßen und das Raster sind aus. Das ist die Umkehrung von Cities: Skylines 2 und folgt dem Rat der Spieler dort [Q7, Q8].
- **W19 Die Winkelhilfe greift nur knapp:** höchstens 2 Grad und nur, wenn sich das Ende dadurch um weniger als 3 m verschiebt. Bei 100 m Länge sind das 1,7 Grad, bei 300 m noch 0,6 (Ableitung: arcsin(3 ÷ Länge)). R21 schlägt allgemein 3 Grad vor. Bei Straßen ist das zu viel, weil der Fehler mit der Länge wächst. Umschalttaste hält den aktuellen Winkel fest, Strg schaltet alle Hilfen aus, **der Anschluss bleibt dabei an.** Wer auch den nicht will, hält zusätzlich Alt.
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

- **In die spitze Ecke gehört ein kleiner Radius.** Sonst frisst sie bei 30 Grad fast 60 m Straße. `💬 Vorschlag:` Der Eckradius ist 12 m, die Ausrundung verbraucht aber höchstens 18 m Straße. Das ergibt 12 m ab 68 Grad, 10 m bei 60, 7,5 m bei 45, 4,8 m bei 30 (Ableitung: r = 18 × tan(α ÷ 2), höchstens 12). Ist weniger Platz bis zum nächsten Knoten, schrumpft er weiter (N10).
- **Wer spitz abbiegt, muss fast wenden.** Bei 30 Grad dreht das Fahrzeug um 150 Grad. Was ein Sattelzug dafür braucht, steht in der nächsten Tabelle.
- **Unter 15 Grad** ist die Kreuzung länger als viele Stücke im Hafen. Außerdem wandert der Schnittpunkt dann schon bei 1 mm Verschiebung um 4 mm, bei 1 Grad um 57 mm (Ableitung: 1 ÷ sin α). Der bestehende Code zieht die Grenze ebenfalls bei 15 Grad.

**Welchen Eckradius braucht ein Sattelzug? (Ableitung, selbst simuliert)** Sattelzug mit 3,80 m Radstand, 7,75 m vom Sattelpunkt zur Achsmitte des Aufliegers (dieses Maß aus [Q24]) und 2,55 m Breite, 25 cm Luft zum Bordstein. Zur Kontrolle fährt das Modell den Kreis aus [Q10] und überstreicht dabei 7,4 m, erlaubt sind 7,2 m. Es ist also etwas zu streng. Rechtsabbiegen zwischen zwei Straßen mit je 7 m:

| Winkel an der Ecke | bleibt überall in seiner Spur | schwenkt in der Zielstraße über beide Spuren | holt zusätzlich vorher aus | Zielstraße 14 m, schwenkt über alle Spuren |
|---|---|---|---|---|
| 90° | 28 m | 11 m | 6 m | 5 m |
| 75° | 24 m | 11 m | 6 m | nicht gerechnet |
| 60° | 21 m | 10 m | 7 m | 6 m |
| 45° | 18 m | 10 m | 7 m | 6 m |
| 30° | 15 m | 9 m | 7 m | 6 m |

Mit 12 m Eckradius biegt also jeder Sattelzug ab, **braucht aber kurz die Gegenspur.** Kommt dort jemand, wartet er. Das ist in echten Häfen genauso zu sehen° und macht im Spiel den Unterschied zwischen schmaler und breiter Straße sichtbar. Wer das vermeiden will, baut vier Spuren.

**Was Planer sagen:** Der angestrebte Winkel ist 90 Grad. Eine Vorgabe aus Iowa baut Kreuzungen unter 60 Grad um [Q17]. Einigkeit über den kleinsten Winkel gibt es laut einer US-Behörde nicht [Q18]. Für häufig abbiegende große Lastzüge empfiehlt Texas Eckradien ab 40 Fuß, also 12 m [Q19]. Das passt zu den 10 bis 14 m an Kreiseln aus R13, Abschnitt 5.3, und zur Rechnung oben.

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

## 7. Kreuzungen und was Mods ergänzen

### 7.1 Kreuzungsarten

| Art | Belegt | 💬 Vorschlag fürs Spiel |
|---|---|---|
| **Ohne Ampel** | | Vorgabe. Die breitere Straße hat Vorfahrt, bei gleicher Breite rechts vor links. Der Spieler kann die Vorfahrt umdrehen |
| **Ampel** | Neubau an einer Kreuzung rund 490.000 $ in Arkansas [Q26] | Schalter am Knoten, ab drei Armen. Lohnt, wenn ein Arm sonst nie dran ist. Preis wie 150 m zweispurige Straße (Ableitung: 490.000 ÷ 3.418 $ je m) |
| **Kreisverkehr** | klein: 26 bis 35 m Durchmesser, einspurig, höchstens 20.000 Fahrzeuge am Tag, Zufahrten etwa gleich stark belastet [Q34]. Maße für Ring und Zufahrten in R13, Abschnitt 5.3 | Schalter am Knoten mit einem Ring von 32 m, später 26 und 40 m. Er ersetzt nur die Kreuzungsfläche, der Knoten bleibt. Preis wie 200 m zweispurige Straße (Ableitung: 80 $ je Quadratfuß [Q26] × Kreisfläche) |
| **Abbiegespur** | Hamburg macht sie von Abbiegern und Verkehrsstärke abhängig [Q31]. Eine Tabelle dazu wurde nicht ausgewertet | erste Version: Schalter am Arm. Die letzten 40 m (zwei Sattelzüge mit Abstand, Ableitung: 2 × 16,5 + Luft) werden 3 m breiter. Ist kein Platz, geht der Schalter nicht an, statt etwas zu verschieben |
| **Überwerfung** | Preis eines einfachen Anschlusses ohne Bauwerke rund 11 Mio. $ [Q26] | später, aus Brücke und Rampe selbst gebaut, kein Fertigteil |

**Warum die Kreuzung Teil des Spiels ist:** Eine Kreuzung, in der jemand stehen bleibt, sperrt alle Richtungen [Q15]. `💬 Vorschlag:` Fahrzeuge fahren nur ein, wenn sie auf der anderen Seite ganz hinauspassen. Bei zu kurzem Abstand zwischen zwei Kreuzungen (unter 20 m freier Strecke) gilt das für beide zusammen. Der Spieler sieht so einen Rückstau statt einer Verklemmung.

### 7.2 Mods und was sie über das Grundspiel sagen

| Mod | Was er kann | Welche Lücke das zeigt | Folge für PORTSIM |
|---|---|---|---|
| **Move It** (Teil 1) | Knoten auswählen, verschieben, ausrichten. Bei Straßen bewegt man Knoten, nie Stücke [Q41] | Fertiges ließ sich nur durch Abreißen verbessern | „Knoten verschieben“ in der ersten Version, mit derselben Vorschau und derselben Änderungsliste. Verschoben werden dann alle Stücke am Knoten, und das zeigt die Vorschau |
| **Network Multitool** (Teil 1) | Knoten einfügen, entfernen, zusammenlegen, trennen, Straßen kreuzen, Richtung umkehren, Neigung angleichen [Q41]. Rund 164.000 Mal in Sammlungen | genau die Netzregeln aus Abschnitt 4 fehlten als Werkzeuge | „Teilen“ und „Richtung umkehren“ gleich am Anfang. Zusammenlegen macht N7 von selbst |
| **Node Controller** (Teil 1) | Form der Kreuzung ändern, Enden versetzen, drehen, neigen [Q41]. In rund 171.000 Sammlungen | Kreuzungen sahen an Hängen und bei schrägen Straßen falsch aus | gute Vorgabe statt Regler: kleine Radien an spitzen Ecken, Fläche folgt der Neigung |
| **TM:PE** (Teil 1), **Traffic** (Teil 2) | Spuren zuweisen, Vorfahrt, Ampeln, Parkverbot [Q41, Q42] | Verkehr ließ sich nicht lenken, nur anders bauen | Vorfahrt und Lkw-Verbot je Stück in der ersten Version, Spuren einzeln später |
| dieselben | Traffic vergisst Einstellungen, sobald eine Straße dazukommt oder die Art wechselt [Q42]. TM:PE rät, nach Umbauten kaputte Knoten zu suchen [Q41] | Einstellungen hängen an etwas, das beim Bauen neu entsteht | **Einstellungen hängen an Knoten und Stück mit fester Nummer** und überleben jeden Umbau, der sie nicht betrifft. Neuer Arm: bekommt die Vorgabe, die alten behalten ihre |
| **Road Builder** (Teil 2) | eigene Querschnitte im Spiel, Änderung an allen gleichen Straßen oder an einer Stelle [Q42] | keine Artenliste ist lang genug | Straßenart aus wenigen Bausteinen (Spuren, Rand, Gehweg, Laterne) statt Einzelanfertigung. Im Baumenü bleiben es Fertigarten, freie Zusammenstellung später |
| **Anarchy** (Teil 2) | schaltet Meldungen ab, darunter zu eng, zu kurz, zu steil, überlappt [Q42] | Spieler fühlten sich von Ablehnungen gegängelt | bestätigt Regel 6 in BAUEN.md. W20 lässt nur körperliche Gründe übrig |

**Ein Entwickler dazu:** Colossal Order beschreibt als Grundgedanken für Teil 2, vorhandene Straßen nachzurüsten, statt für jede Kombination eine eigene Straße anzubieten [Q43]. Laternen, Gehweg, Bäume sind dort Zusätze [Q4]. `💬 Vorschlag:` ebenso. Dann bleiben aus dem Katalog unten wenige Arten übrig.

**Zwei Fehler, die Spieler dort beschrieben haben:** Ein Straßenende verfehlt den Knoten, und der Stummel fällt erst nach dem Abreißen auf [Q45]. Dagegen hilft W12. Zwei parallele Einbahnen ergeben zwei Kreuzungen statt einer, und es staut sich dazwischen [Q44]. Dagegen hilft die Regel für kurze Abstände in 7.1.

## 8. Katalog

### 8.1 Maße, die für alle Arten gelten

| Maß | Belegt | 💬 Wert im Spiel |
|---|---|---|
| **Fahrspur für Lkw** | 6,50 m für zwei Lkw (R13, 5.3; gleicher Wert in einem bayerischen Schreiben°°), 3,3 bis 3,5 m je Spur auf Lkw-Strecken in Toronto [Q35] | **3,5 m** |
| **Eine Spur, an der man an einem Liegenbleiber vorbeikommt** | 4,5 m an einstreifigen Autobahnrampen [Q32]. 4,5 m genügen auch Schwertransporten auf gerader Strecke [Q33] | **4,5 m** |
| **Rand** | | 0,8 m je Seite. Mit 7 m Fahrbahn sind das 8,6 m, wie im heutigen Code (`Strassenhalb` 4.300 mm) |
| **Kleinster Halbmesser** | 15 m bei 24 km/h, 33 m bei 32, 60 m bei 40, 101 m bei 48 [Q28, umgerechnet] | **15 m,** wie im heutigen Code. Enger geht nicht |
| **Tempo in der Kurve** | wie oben | folgt dem Halbmesser: unter 33 m 20 km/h, unter 60 m 30, unter 100 m 40, sonst wie die Straßenart. Ein enger Bogen wird also nie abgelehnt, er bremst |
| **Begegnung in der Kurve** | Ableitung: Der Auflieger schneidet innen ab, um R − √(R² − 74,5). Ein Sattelzug braucht bei 15 m Halbmesser 5,3 m Breite, bei 30 m 3,8 m, bei 40 m 3,5 m | **unter 40 m Halbmesser** begegnen sich auf 7 m keine zwei Sattelzüge, einer wartet. Anzeige beim Ziehen |
| **Eckradius** | Abschnitt 6.4 | 12 m, spitz weniger |
| **Steigung** | an Autobahnrampen höchstens 6 % hinauf und 7 % hinab [Q32]. Schwertransporte bis 12 % auf Asphalt [Q33] | **6 %,** ab 4 % fahren beladene Lkw langsamer |
| **Lichte Höhe** | Fahrzeuge höchstens 4,00 m hoch [Q46], Durchfahrt Fahrzeug plus 0,3 m (R13, 5.3). 4,50 m als deutscher Regelwert nur im Auszug gefunden | 4,5 m über Straßen. Höhe über Gleisen steht in R13. Portalhubwagen sind bis 15,7 m hoch (R19) und passen unter keine Brücke |
| **Laternenabstand** | 30 bis 40 m als Schätzwert für Orte [Q29] | 35 m, bis 8,6 m Breite einseitig, darüber beidseitig. Der Spieler kann den Abstand ändern |
| **Tempo** | 50 in Orten°, Hamburger Hafenstrecken im Schnitt 48,7 (R13, 5.3), Terminals 10 bis 30 (R19) | 50 außerhalb, 30 im Terminal, 10 an Kai und Kran |

° allgemein bekannt. °° Einführungsschreiben zu den Stadtstraßenrichtlinien, [Bayerisches Innenministerium, 2011](https://mobilitaet.bayern.de/assets/stmi/vum/strasse/planung/49_einfuehrung_rast_20110209.pdf), Datei geöffnet.

### 8.2 Kosten im Verhältnis

| Bau | Cities: Skylines 2 [Q3] | Echt | 💬 Spiel |
|---|---|---|---|
| **zweispurig, je m** | 1 | 1. In Arkansas 5,5 Mio. $ je Meile, also 3.418 $ je m [Q26] | **1** |
| Schotter | 0,63 | rund 0,6 (Ableitung: Anteil des Erdbaus an Erdbau plus Decke [Q26]) | 0,6 |
| Einbahn, eine Spur | 0,81 | 1,14 als Rampe auf dem Land [Q26] | 0,75 |
| vierspurig | 1,38 | 1,73, mit Mittelstreifen 2,0 [Q26] | 1,75 |
| Umbau von zwei auf vier Spuren | | 1,45, also teurer als die Differenz von 0,73 [Q26] | 1,0 |
| Brücke, zweispurig | ab 3,5 | rund 11 (Ableitung: 340 $ je Quadratfuß, 10 m breit [Q26]) | 8 |
| Klappbrücke | 2,6, Stückpreis | nicht gefunden | später |
| Tunnel, zweispurig | 8,4 | 4 bis 15 (Ableitung: 14.000 bis 16.000 € je m, günstiger Fall, Stand 2006 [Q27], gegen 1.050 bis 3.500 € Straße nach R14) | 15 |

Echte Brücken sind also deutlich teurer als in Cities: Skylines 2. Der Wert 8 hält sie im Spiel zu einer Entscheidung, ohne sie zu verbieten.

### 8.3 Alle Arten in drei Ausbaustufen

Alles `💬 Vorschlag`, die Belege stehen in 8.1, 8.2 und den genannten Dokumenten. Breite ist die Fahrbahn ohne Rand. Radius ist der kleinste Halbmesser der Mittellinie. „Schalter“ heißt: Zusatz zu einer Art, keine eigene.

**Stufe 1, Demo**

| Art | Breite | Radius | Tempo | Belag | Rand | Laternen | Kosten |
|---|---|---|---|---|---|---|---|
| **Einbahn** | 4,5 m | 15 m | 50 | Asphalt | je 0,4 m | Schalter, 35 m | 0,75 |
| **Zwei Spuren** | 7 m | 15 m | 50 | Asphalt | je 0,8 m | Schalter, 35 m einseitig | 1 |
| **Vier Spuren** | 14 m | 25 m | 50 | Asphalt | je 0,8 m | Schalter, 35 m beidseitig | 1,75 |

Dazu für alle drei: Art wechseln, Richtung umkehren, teilen. Alle drei tragen Zugmaschinen und Sattelzüge.

**Stufe 2, erste Version**

| Art | Breite | Radius | Tempo | Belag | Rand | Laternen | Kosten |
|---|---|---|---|---|---|---|---|
| **Betriebsstraße,** schmal, beide Richtungen | 5,5 m, Lkw und Pkw passen (R13). Zwei Lkw warten aufeinander | 15 m | 30 | Asphalt | Schotter 0,5 m | keine | 0,8 |
| **Schotterweg** | 4,5 m | 15 m | 20 | Schotter, staubt | keiner | keine | 0,6 |
| **Einbahn, zwei Spuren** | 7 m | 15 m | 50 | Asphalt | 0,8 m | Schalter | 1 |
| **Schwerlaststraße** | 9 m, für Reach Stacker und Schwertransport bis 5,6 m Breite (R13, 4.3) | 25 m | 30 | Beton oder Pflaster. Asphalt ist billiger, hält Reach Stacker aber nicht aus (R14) | 1 m, befahrbar | Schalter, Mast 2 m abgesetzt | 2 |
| **Wartestreifen** als Schalter | plus 3 m an einer Seite | 40 m | wie Straße | wie Straße | | | plus 0,4 |
| **Gehweg** als Schalter | plus 2,5 m. Berlin: 4 m an Gewerbestraßen als Regel, 3,2 m mindestens [Q30], Hamburg 2,65 m [Q31] | | | Platten | Bordstein | | plus 0,15 je Seite |
| **Rad- und Fußweg** | 3 m, eigene Trasse. Radweg je Richtung 2,3 bis 2,5 m [Q30, Q31] | 5 m | | Asphalt | Gras | Schalter, 30 m | 0,25 |
| **Bahnübergang** | Breite der Straße | Straße davor und dahinter 20 m gerade | 30 | Platten zwischen den Schienen | | | wie 50 m Straße, mit Schranke 200 m (gesetzt) |
| **Rampe** | wie Straßenart | 25 m | wie Straßenart | wie Straßenart | Böschung oder Mauer | Schalter | 2 |
| **Brücke** | wie Straßenart plus 1,5 m Kappe je Seite | 40 m | wie Straßenart | Asphalt | Geländer | Schalter | 8 |
| **Wendeplatz** | Kreis 26 m | | 10 | wie Straße | | eine | wie 80 m Straße |
| **Kreisverkehr, Ampel** | Abschnitt 7.1 | | | | | | 200 m, 150 m |

**Stufe 3, später**

| Art | Breite | Radius | Tempo | Belag | Besonderes | Kosten |
|---|---|---|---|---|---|---|
| **Vier Spuren mit Mittelstreifen** | 2 × 7 + 2 m | 60 m | 60 | Asphalt | Linksabbiegen nur an Kreuzungen | 2 |
| **Zubringer zur Autobahn** | 2 × 7,5 + 3 m | 250 m | 80 | Asphalt | keine Kreuzung auf gleicher Höhe | 2,5 |
| **Einschnitt und Unterführung** | wie Straßenart | 40 m | 50 | Beton | Pumpe, läuft bei Sturmflut voll (R12) | 10 |
| **Tunnel** | wie Straßenart plus 1 m Notweg je Seite | 60 m | 50 | Beton | Verbot für Gefahrgut möglich | 15 |
| **Klappbrücke** | 7 m | gerade | 30 | Stahl | sperrt rund 20 Minuten (R13) | 20 |
| **Gleis in der Straße** | 7 m | 140 m, wie das Gleis (R13) | 30 | Pflaster mit Rillenschiene | Zug hat Vorrang | 2 |
| **Eigene Umfahrt zwischen Terminals** | 7 m | 40 m | 40 | Beton | nur für Hafenfahrzeuge, Vorbild Rotterdam mit rund 17 km [Q40] | 1,5 |

### 8.4 Der Bahnübergang

Er ist eine Kreuzung aus Straße und Gleis, bei der das Gleis immer gewinnt [Q25].

- **Verkehr entscheidet über die Technik:** bis 100 Kraftfahrzeuge am Tag gilt der Verkehr als schwach, bis 2.500 als mäßig, darüber als stark [Q25]. Bei schwachem und mäßigem Verkehr reichen auf Nebengleisen Sicht und Pfeifsignal, teils nur bei höchstens 20 km/h. Sonst braucht es Lichtzeichen oder Schranken [Q25].
- **Im Hafen genügt ein Schild am Eingang:** Statt eines Andreaskreuzes an jedem Übergang darf an den Einfahrten eines stehen, mit dem Zusatz, dass Schienenfahrzeuge Vorrang haben [Q25]. Das gilt nicht für Übergänge mit Licht oder Schranke.
- **Dahinter muss Platz sein:** Der Übergang muss sich immer räumen lassen [Q24]. `💬 Vorschlag:` Bis zur nächsten Kreuzung sollen 22 m frei sein (Sattelzug 16,5 m plus 5 m). Bei weniger warnt die Vorschau, gebaut wird trotzdem.
- **Nicht zu buckelig:** Tief liegende Auflieger können aufsetzen [Q24]. `💬 Vorschlag:` Straße 10 m beidseits auf Gleishöhe.
- **Kreuzungswinkel:** nichts Belegtes gefunden. `💬 Vorschlag:` ab 45 Grad.
- **Wie lange er zu ist,** steht in R13: ein 740-m-Zug mit 10 km/h fast viereinhalb Minuten. `💬 Vorschlag:` Der Spieler sieht beim Setzen, wie oft und wie lange am Tag geschlossen wäre. Daraus entsteht der Wunsch nach der Brücke von selbst.

## 9. Straßen im Terminal

| In echt | Was | Beleg |
|---|---|---|
| **Gebaut** | die tragfähige Fläche selbst, Kranbahnen, Gleise | R14, R19 |
| | Tor mit getrennten Spuren | R02, Abschnitt 5 |
| | Betonleitwände, die Verkehr trennen oder umlenken, Bodenschwellen und Rüttelstreifen vor Kreuzungen | [Q37], als Empfehlung |
| | eigene Straßen **zwischen** Terminals, für die Öffentlichkeit gesperrt | [Q40] |
| **Aufgemalt** | Straßen vom Tor zu Gebäuden und Übergabe: weiße Linien. Fahren nur auf markierten Wegen | Bremerhaven [Q36] |
| | Abstand von 15 m vor dem Lagerblock, je nach Terminal weiße oder rote Linien | Bremerhaven [Q36] |
| | Fahrspuren unter der Containerbrücke. Schraffierte Streifen daneben sind für Menschen zu Fuß, unbemalte für Fahrzeuge | [Q37] |
| | Haltelinien, Fußgängerüberwege, Parkflächen | [Q36, Q37] |
| **Nur Schilder und Regeln** | 30 km/h in Bremerhaven [Q36], 10 km/h im Kölner Terminal [Q39], zwei Tempi nach Fahrzeugart als US-Empfehlung [Q37] | |
| | Züge und Umschlaggeräte haben immer Vorfahrt | Bremerhaven [Q36], Köln [Q39] |
| **Nicht beschrieben** | Bordsteine, Gehwege, Ampeln, Straßenlaternen und Kreisverkehre im Lagerbereich | in keiner der gelesenen Anweisungen erwähnt. Das beweist nicht, dass es sie nirgends gibt |

**Farbe wirkt:** Nach neuen, für alle verständlichen Markierungen meldete APM Terminals in Algeciras bis zu 50 % weniger Zusammenstöße [Q38, Angabe des Betreibers].

**BAUEN.md, Abschnitt 4, geprüft:** „Eine gepflasterte Fläche ohne Straßen“ passt gut zu dem, was echt **gebaut** ist. Was fehlt, ist die Farbe. Echte Fahrer kreuzen nicht frei über die Fläche, sie folgen gemalten Spuren.

`💬 Vorschlag:` Leons Wunsch, dass keine Fahrwege von selbst entstehen, und die echte Farbe am Boden passen so zusammen:

1. **Von selbst entsteht nur Farbe, die zu einem Bauwerk gehört** und in seinem Umriss liegt: Haltelinien und Fahrspuren unter dem Kran, Gassen im Lager, der Rand davor. Sie verschwindet mit dem Bauwerk.
2. **Ein Werkzeug „Fahrspur malen“** (erste Version): dieselbe Bedienung wie Straßen, dieselben Regeln W und N, aber ohne Bordstein, Böschung und Geländeänderung. Kosten 0,05. Fahrzeuge bevorzugen sie. Das ist die Form, in der ein Spieler im Terminal eine Straße zieht.
3. **Eine echte Straße im Terminal** bleibt möglich. Sie liegt bündig in der Fläche, ohne Kante, damit Geräte quer darüberfahren können. Am Rand der Fläche geht sie ohne Stufe in die Straße draußen über.
4. **Portalhubwagen und Reach Stacker** benutzen Straßen nur zum Kreuzen. Sie sind breiter als eine Spur (4,9 m, R19) und haben Vorfahrt.
5. **Leitwände** als eigenes Bauwerk, das der Spieler setzt, wenn er Verkehr trennen will (später).

Grundrisse und die Lage der Spuren zum Lager gehören zu R24, das freie Fahren prüft Auftrag B.

## 10. Schwierige Fälle zum Testen

Für jeden gilt zusätzlich: Es ändern sich nur Einträge aus der Tabelle in Abschnitt 4, und die Vorschau zeigt vor dem Klick dasselbe wie danach. Nummer 1 bis 12 sind die ersten fürs Baulabor.

| Nr. | Fall | Erwartet |
|---|---|---|
| 1 | Straße 1,5 Grad schräg zu einer Hafenstraße in 20 m Abstand, Ende auf einer Querstraße | schließt an die leuchtende Querstraße an, die parallele bleibt unberührt |
| 2 | dasselbe bei 1.000 m Kameraabstand | dasselbe Ergebnis, Endpunkt höchstens 6 m neben der Maus |
| 3 | Straße links ziehen, rechts im Terminal liegen fünf Straßen | keine Änderung an den fünf |
| 4 | Querstraße über drei Straßen, danach alle vier neuen Stücke abreißen | Bauzustand wie vorher, die drei sind wieder je ein Stück |
| 5 | Ende 5 m neben einer bestehenden Kreuzung | rastet an der Kreuzung ein, sie leuchtet |
| 6 | Ende 9 m neben einer bestehenden Kreuzung | neue Kreuzung mit kleinem Eckradius, die alte sieht aus wie vorher |
| 7 | Kreuzung unter 25 Grad | wird gebaut, spitze Ecke gesperrt und so angezeigt |
| 8 | Kreuzung unter 10 Grad | geht nicht, Stelle markiert, Bogen und parallel als Auswege |
| 9 | neue Straße mit 1 m Abstand neben einer alten | rastet auf Rand an Rand, nicht verbunden |
| 10 | mittleres von drei Stücken abreißen | die äußeren bleiben mit offenen Enden liegen |
| 11 | ein Stück auf vier Spuren ändern | nur dieses Stück und die Form seiner zwei Knoten ändern sich |
| 12 | Ziehen, Rückgängig, Wiederholen, 100-mal | Prüfsumme pendelt zwischen genau zwei Werten |
| 13 | Ende genau zwischen zwei Straßen, je 3 m entfernt | nichts rastet ein, offenes Ende. Eine Bewegung um 1 m entscheidet |
| 14 | Klick auf offenes Gelände 2 m neben einer Fahrbahn | die Straße leuchtet und wird angeschlossen, sofern höchstens 12 Pixel daneben. Sonst zeigt die Vorschau die Lücke |
| 15 | zwei Straßen liegen 9 m auseinander, die neue endet auf der hinteren | kreuzt die vordere, endet an der hinteren. Zwei Kreuzungen, beide vorher gezeigt |
| 16 | neue Straße trifft einen Knoten mit vier Armen | fünfter Arm, wenn beide Nachbarwinkel ab 15 Grad sind. Mittellinien der vier bleiben |
| 17 | neue Straße geht 3 m neben einem Knoten vorbei quer durch beide Straßen | läuft durch den Knoten, wenn das unterwegs weniger als 3 m verschiebt. Sonst eine Meldung mit markierter Stelle, nie ein Zwergstück |
| 18 | Zug kreuzt sich selbst (Schleife) | ein Knoten, die Schleife ist ein Stück mit demselben Knoten an beiden Enden |
| 19 | Zug beginnt und endet am selben Stück | Stück wird zweimal geteilt, beide Teilungen auf demselben Zug |
| 20 | Straße über eine vorhandene legen, gleiche Lage | nichts wird gebaut, „Art ändern“ wird angeboten |
| 21 | letzte 40 m liegen auf einer vorhandenen Straße, davor frei | endet am ersten Berührungspunkt, wenn der Winkel ab 15 Grad ist |
| 22 | Bogen mit 12 m Halbmesser | geht nicht, die Vorschau nennt 15 m und zeigt den nächsten möglichen Bogen |
| 23 | S-Kurve mit zwei Bögen von 15 m | wird gebaut, 20 km/h, „Sattelzüge begegnen sich hier nicht“ |
| 24 | freie Kurve mit Schlaufe durch falsche Reihenfolge der Klicks | Stelle unter 15 m Halbmesser markiert, kein Bau |
| 25 | Einbahn mündet in Einbahn gegen deren Richtung | wird gebaut, Hinweis „hier kommt niemand weiter“ am Knoten |
| 26 | Richtung einer Einbahn umkehren, einzige Zufahrt zu einem Lager | geht. Das Lager meldet „kein Anschluss“ |
| 27 | vier Spuren treffen auf Einbahn ohne Knick | Übergangsstück, keine Kreuzung |
| 28 | zweispurige Straße neben Gebäude auf vier Spuren ändern | reicht der Platz nur links, wird links angeboten. Reicht er nirgends, ist die Stelle markiert |
| 29 | Querstraße abreißen, die Ampel am Knoten hatte | Knoten bleibt mit Ampel stehen, wenn der Spieler sie gesetzt hat. Bietet „Ampel entfernen“ an |
| 30 | A baut Querstraße, B ändert die Art der Hauptstraße, A macht rückgängig | die Querstraße verschwindet, die neue Art bleibt. Beide Teile haben sie, also wachsen sie zusammen. Haben sie verschiedene, bleiben sie zwei |
| 31 | zwei Spieler schließen im selben Augenblick an dasselbe Stück an | der zweite Befehl findet Stück 42 geteilt vor. Er wird über Zug und Strecke dem richtigen Teil zugeordnet. Gibt es die Strecke nicht mehr, passiert nichts, und er bekommt eine Meldung |
| 32 | eine Straße 200-mal an zufälligen Stellen teilen, alles in zufälliger Reihenfolge abreißen | ein Stück, Mittellinie Punkt für Punkt gleich |
| 33 | Spielstand speichern, laden, speichern | beide Dateien gleich, kein Aufräumen beim Laden |
| 34 | gleiche Befehlsfolge auf zwei Rechnern oder Betriebssystemen | gleiche Prüfsumme nach jedem Befehl |
| 35 | Kreuzung am äußersten Kartenrand, lange Straßen | kein Überlauf, gleiches Ergebnis wie in der Kartenmitte |
| 36 | Straße quer über einen Hang, dann abreißen | Gelände Feld für Feld wie vorher |
| 37 | zwei Straßen in verschiedener Höhe, 12 m nebeneinander | Böschung oder Mauer dazwischen, keine Straße wird gekippt |
| 38 | Straße endet an der Kaikante | endet an der Kante, nichts ragt über das Wasser |
| 39 | Straße durch ein Containerlager ziehen | geht nicht, Umriss und Name des Lagers leuchten auf |
| 40 | Straße von draußen ins Terminal | ein Stück, am Rand der Fläche keine Stufe und kein zusätzlicher Knoten |
| 41 | Straße kreuzt Gleis unter 40 Grad oder in einer Weiche (erste Version) | geht nicht, nächste mögliche Stelle markiert |
| 42 | Kreuzung 10 m hinter einem Bahnübergang | wird gebaut, Hinweis „Rückstau reicht bis aufs Gleis“ |
| 43 | ein Fahrzeug steht auf dem Stück, das abgerissen wird | Abriss geht, das Fahrzeug fährt zum nächsten Knoten zu Ende |
| 44 | Laternen im Abstand von 35 m, dann Querstraße mitten durch | die Laterne in der Kreuzungsfläche verschwindet, die übrigen rücken nicht. Nach Abriss steht sie wieder da |

**Zum Messen:** Nummer 32, 34 und 35 laufen als Dauerprüfung mit Zufallsfolgen. Für 1, 2, 13 und 14 zählt die Prüfung „Leuchten gleich Verbinden“ aus Abschnitt 4.

## 11. Fürs Spiel

`💬 Vorschlag`, in dieser Reihenfolge:

1. **Baulabor:** Netz mit festen Nummern, Zug und Strecke (N1 bis N14), gerade Straßen, fortlaufend, drei Arten, Abreißen, Rückgängig. Prüfungen 1 bis 4 aus Abschnitt 4 ab dem ersten Tag.
2. **Danach:** Bogen, Art wechseln, spitze Winkel, Kreuzungsflächen mit Eckradius, Fälle 1 bis 12.
3. **Demo:** Laternen als Schalter, freie Kurve, Hinweis auf Kurven unter 40 m Halbmesser.
4. **Erste Version:** Stufe 2 aus 8.3, Knoten verschieben, Kreisverkehr, Ampel, Fahrspur malen, Bahnübergang, Brücke.

**Was der Spieler daran entscheidet:** schmale Straße und Wartezeit gegen breite und teure, Übergang gegen Brücke, eigene Spur im Terminal gegen freie Fläche. Alles andere (Eckradien, Markierung, Böschung) macht das Spiel ohne Rückfrage.

**Änderungen, die ich für BAUEN.md vorschlage:**

- Regel 1: „höchstens die Stücke, die es direkt berührt“ statt „höchstens die Straße“.
- Regel 5: Das Zeigen gilt für Anfang und Ende. Unterwegs überquerte Straßen werden zur Kreuzung und sind vorher zu sehen.
- Abschnitt 5: fortlaufend ziehen, Zusammenwachsen nach dem Abreißen (N7), Lage beim Verbreitern (N12).
- Abschnitt 4: Farbe am Boden gehört zum Bauwerk, dazu das Werkzeug „Fahrspur malen“.

## 12. Nicht gefunden

- **Deutsche Straßenrichtlinien im Wortlaut** (Stadtstraßen, Landstraßen, Schleppkurven): kostenpflichtig. Deshalb stammen Radien nach Tempo und Eckradien aus US-Quellen und eigener Rechnung.
- **Kleinster Kreuzungswinkel:** keine einheitliche Vorgabe. Iowas 60 Grad nur im Auszug.
- **Kreuzungswinkel und Breite an Bahnübergängen:** in den gelesenen Quellen kein Maß.
- **Lichte Höhe von 4,50 m:** nur in einem Auszug aus einem offenen Wiki.
- **Wann eine Abbiegespur nötig ist:** nicht als Zahl ausgewertet.
- **Preise für Klappbrücken und Bahnübergänge:** nicht gesucht. Die Werte im Katalog sind gesetzt.
- **Preisvergleich aus Deutschland:** kein gemeinsamer Satz für Straße, Brücke und Tunnel. Arkansas liefert Straße und Brücke aus einer Hand, der Tunnelwert ist von 2006.
- **Breite von Fahrspuren im Terminal:** Eine US-Behörde verlangt nur Platz für das breiteste Gerät [Q37]. Kein Maß.
- **Verkehrsregeln von ECT Rotterdam:** Der Server lieferte keine der Dateien aus. Vorrang im Terminal ist deshalb mit Bremerhaven und Köln belegt.
- **Innenleben von Cities: Skylines 2:** Wie das Spiel Straßen speichert, ist nicht öffentlich beschrieben. Die Regeln in Abschnitt 4 sind also nicht von dort abgeschaut.
- **Ob einer der drei Wege aus Abschnitt 2 Leons Fall war:** Der Code wurde gelesen, das Spiel nicht gestartet.

### Schwache Belege

- **Wiki zu Cities: Skylines 2** und Patchnotizen nur als Kopie, Teile zuletzt für Version 1.0 geprüft.
- **Rampen** (4,5 m, 6 %) aus einer studentischen Zusammenfassung, die selbst vor veralteten Teilen warnt.
- **Rotterdams eigene Umfahrt** nur aus Auszügen. Länge und Zahl der Kreuzungen unterscheiden sich je Quelle.
- **Sattelzug-Rechnung:** vereinfachtes Modell ohne Lenkzeit und ohne Rangieren.
- **Spielerstimmen** sind einzelne Beiträge.

### Selbst entschieden

- Zwei Etappen in einer Datei. Der Commit der ersten Etappe hat einen längeren Text als vorgeschrieben.
- Radien und Kosten aus den USA genommen, weil die Zahlen dort offen und aus einer Hand sind.
- Den Eckradius selbst simuliert, weil R13 ihn als nicht gefunden führt.
- CityEngine als Vergleich dazugenommen: Es ist das einzige Programm, das seine Netzregeln offen beschreibt.
- Die Fangwerte sind enger als in R21, der Grund steht bei W6 und W19.

### Gegenprobe

Die Quellen wurden am 2026-12-30 ein zweites Mal geladen.

| Nr. | Aussage | Ergebnis |
|---|---|---|
| 1 | Kreis mit 12,50 m Außenradius, Ring höchstens 7,20 m [Q10] | stimmt |
| 2 | Bahnübergang: Grenzen 100 und 2.500 Kraftfahrzeuge, Schild am Hafeneingang genügt [Q25] | stimmt, gilt nicht für technisch gesicherte Übergänge |
| 3 | Texas: Eckradius ab 40 Fuß bei häufig abbiegenden großen Lastzügen [Q19] | stimmt |
| 4 | Versatzkurve klappt um, wenn die Krümmung eins durch die Weite ist [Q14] | stimmt |
| 5 | CityEngine lässt nicht Gewähltes unverändert [Q2] | stimmt |
| 6 | Arkansas: 5,5 und 9,5 Mio. $ je Meile, Brücke 340 $, Ampel 490.000 $ [Q26] | stimmt, Straßenpreise ohne Brücken |
| 7 | Kleiner Kreisverkehr bis 20.000 Fahrzeuge am Tag [Q34] | stimmt |
| 8 | Bremerhaven: 30 km/h, weiße Linien, Vorfahrt für Züge und Geräte [Q36] | stimmt |
| 9 | `Math.Sin` kann je System anders ausfallen [Q12] | stimmt |
| 10 | Clipper2 rechnet innen mit ganzen Zahlen, höchstens 62 Bit [Q13] | stimmt |
| 11 | Lizenzen von osm2streets und Godot Road Generator [Q21, Q20] | stimmt: Apache 2.0 und MIT |
| 12 | Alle Einrasthilfen in Cities: Skylines 2 sind anfangs an [Q3], Patch 1.1 behob die falsche Lage [Q1] | stimmt in der Kopie, Original nicht erreichbar |

## Quellen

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
| Q24 | [VDV-Mitteilung 3319, Lang-Lkw an Bahnübergängen](https://www.vdmt.de/fileadmin/user_upload/02_Aktuelles/Dokumente_2024/3319_MDS.pdf) | Verband Deutscher Verkehrsunternehmen, 2023 | Datei, in Teilen |
| Q25 | [EBO § 11, Bahnübergänge](https://www.gesetze-im-internet.de/ebo/__11.html) | Bundesministerium der Justiz | Seite |
| Q26 | [Estimated Costs per Mile](https://media.ark.org/ardot/2025-CPM-Report.pdf) | Arkansas Department of Transportation, Januar 2026 | Datei |
| Q27 | [Wirtschaftliche Aspekte bei Tunnelbauwerken, Heft 52](https://mobil.hessen.de/sites/mobil.hessen.de/files/2022-02/wirtschaftliche_aspekte.pdf) | Hessische Straßen- und Verkehrsverwaltung, 2006 | Datei, in Teilen |
| Q28 | [Geometric Design Criteria, Entwurf](https://documents.cabq.gov/planning/development-process-manual/DPM-Chapter23-Sec3.9-Proposed.pdf) | Stadt Albuquerque, 2017, Radien nach AASHTO 2011 | Datei |
| Q29 | [Planungsleitfaden Straßenbeleuchtung](https://www.saena.de/download/broschueren/Planungsleitfaden_Strassenbeleuchtung.pdf) | Sächsische Energieagentur | Datei, in Teilen |
| Q30 | [Ausführungsvorschriften Geh- und Radwege](https://www.berlin.de/sen/uvk/_assets/verkehr/service/rechtsvorschriften/bautechnik/av_geh-und_radwege-2023.pdf) | Land Berlin, 2023 | Datei, in Teilen |
| Q31 | [ReStra](https://dokumente.hamburg.de/resource/blob/193072/34178351da128e832be75bb3c3fcc405/restra-data.pdf) | Freie und Hansestadt Hamburg, 2026 | Datei, in Teilen |
| Q32 | [Zusammenfassung Entwurf 5](https://www.fs-bau.kit.edu/zusammenfassungen/MSc_Entwurf5.pdf) zur Richtlinie für Autobahnen | Fachschaft Bau, KIT. Warnt selbst, teils veraltet zu sein | Datei |
| Q33 | [Transport, Zuwegung und Krananforderungen N163](https://uvp.niedersachsen.de/documents-ige-ng/igc_ni/B7FA3AC2-D5CA-4F08-9604-61517A914E08/05_1_Transport_Zuwegung_N163-6.x.pdf) | Nordex, 2021 | Datei, in Teilen |
| Q34 | [Kreisverkehr](https://www.nuernberg.de/internet/verkehrsplanung/kreisverkehr.html) | Stadt Nürnberg | Seite |
| Q35 | [Lane Widths Guideline 3.0](https://www.toronto.ca/wp-content/uploads/2025/11/96f7-Lane-Widths-Guideline-Version-3.0.pdf) | Stadt Toronto, 2025 | Datei, in Teilen |
| Q36 | [Fahranweisung Terminal Bremerhaven](https://www.ntb.eu/wp-content/uploads/ntb/NTB-Safety-Instructions-For-Accessing-And-Driving-On-The-Terminal.pdf) | North Sea Terminal Bremerhaven | Datei |
| Q37 | [Traffic Safety in Marine Terminals](https://osha.gov/Publications/3337-07-2007-English-07192007.pdf), [Fact Sheet 3540](https://osha.gov/Publications/OSHA_FS_3540.pdf) | OSHA, USA, 2007 und 2012 | Dateien |
| Q38 | [Neue Fahrbahnmarkierungen in Algeciras](https://www.apmterminals.com/en/news/news-releases/2024/240527-terminal-road-markings) | APM Terminals, 2024 | Seite, maschinell zusammengefasst |
| Q39 | [Terminalordnung CTS Köln](https://www.hgk.de/fileadmin/dokumente/Downloads/HGK_Logistics_and_Intermodal/Nutzungsbedingungen/Terminalordnung_CTS.pdf) | HGK, 2025 | Datei, in Teilen |
| Q40 | Container Exchange Route: [Port Technology](https://www.porttechnology.org/news/port-of-rotterdam-commissions-cer-route/), [Transport](https://transport-online.de/news/hafen-rotterdam-container-exchange-route-eroeffnet-120207.html) | Fachpresse | Auszug |
| Q41 | [Node Controller Renewal](https://steamcommunity.com/sharedfiles/filedetails/?id=2472062376), [Network Multitool](https://steamcommunity.com/sharedfiles/filedetails/?id=2560782729), [Move It](https://steamcommunity.com/sharedfiles/filedetails/?id=1619685021), [TM:PE](https://steamcommunity.com/sharedfiles/filedetails/?id=1637663252) | Mods für Cities: Skylines 1, Steam | Seiten |
| Q42 | [Traffic](https://github.com/krzychu124/Traffic), [Road Builder](https://github.com/JadHajjar/RoadBuilder-CSII), [Anarchy](https://github.com/yenyang/Anarchy) | Mods für Cities: Skylines 2, Beschreibungen auf GitHub | Seiten |
| Q43 | [Straßen in Cities: Skylines 2](https://gamasutra.com/design/how-colossal-order-turned-roads-into-the-backbone-of-cities-skylines-ii), Gespräch mit Colossal Order | Game Developer, 2023 | Seite |
| Q44 | [Parallele Einbahnstraßen](https://steamcommunity.com/app/949230/discussions/0/4202490424038166176) | Spieler, Steam | Seite |
| Q45 | [Straßenende trifft den Knoten nicht](https://steamcommunity.com/app/949230/discussions/0/3877095833473231872) | Spieler, Steam, 2023 | Seite |
| Q46 | [StVZO § 32, Abmessungen](https://www.gesetze-im-internet.de/stvzo_2012/__32.html) | Bundesministerium der Justiz | Seite |
