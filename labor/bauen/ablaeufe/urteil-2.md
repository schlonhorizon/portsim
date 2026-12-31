> Urteil eines fremden Agenten, der nur die Bildfolgen sah, keinen Code und keine Titel. Erster Durchgang vom 2026-12-31. Die Bilder hießen dort `ablauf-NN/…`, `kreuzung-A` ist `vier-strassen` vor Teil 6, `kreuzung-B` der Stand danach. Was daraufhin geändert wurde, steht je Ablauf auf der Seite `../ablaeufe.html` und in `urteile.js`.

# Abnahmebericht: Vorhersagbarkeit der Klicks und Kreuzungsbilder

Grundlage: ausschließlich die Bilder in `abnahme\ablauf-01` bis `ablauf-12` sowie `kreuzung-A.jpg` und `kreuzung-B.jpg`. Kein Quellcode, keine anderen Dateien. Jede Vorhersage wurde niedergeschrieben, bevor das Folgebild geöffnet wurde, und danach nicht mehr geändert.

Maßstab für das Urteil: „bestanden" nur, wenn sich bei jedem Klick aus dem Bild davor richtig sagen ließ, was passiert, in welchem Winkel (mit Bezug) und woran es anschließt. Wo ich den Bezug eines Winkels raten musste, zählt der Klick als nicht vorhersagbar, auch wenn das Gebaute am Ende so aussah wie die Vorschau.

Zeichen, die ich mir aus den Bildern erschlossen habe (nirgends erklärt):

- Gelber Ring bzw. gelber Doppelring: hier wird angeschlossen.
- Grauer Ring: freier Punkt, kein Anschluss.
- Grünes Winkelschild mit Eckzeichen: eingerasteter rechter Winkel.
- Graues Winkelschild mit Bogen: eingerasteter schiefer Winkel.
- Oranges Winkelschild: freier, nicht eingerasteter Winkel.
- Türkise Linie: Hilfslinie, auf der der Punkt eingerastet ist.

---

## Ablauf 01

Eine gerade Verbindungsstraße von der Straße auf der Terminalfläche hinauf zur Querstraße im Gelände.

### Klick 1: `02_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Der Anfangspunkt einer geraden Zweispur-Straße wird gesetzt, gebaut wird noch nichts.
- **(2) Winkel:** kein Winkel, es ist nur der Startpunkt.
- **(3) Anschluss:** an die vorhandene Straße auf der Terminalfläche, etwa in der Mitte ihrer Länge, auf der Achse.
- **Sicherheit:** sicher.
- **Begründung:** gelber Ring auf der Straße, Schildchen „schließt hier an", Hinweistext „Klick setzt den Anfang. Auf einer Straße schließt sie dort an."
- **Abgleich:** traf zu. Sichtbar ändert sich nur der Hinweistext; die beiden gelben Warnzeichen auf den Straßen verschwinden ohne Erklärung.

### Klick 2: `06_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Eine gerade Zweispur-Straße von 160 m wird gebaut, mit zwei T-Einmündungen.
- **(2) Winkel:** 90° zur Terminalstraße (grünes Schild unten mit Eckzeichen) und 90° zur oberen Querstraße (grünes Schild oben, dazu „senkrecht").
- **(3) Anschluss:** unten an die Terminalstraße, oben an die Querstraße (gelber Doppelring auf ihrer Achse).
- **Sicherheit:** sicher beim Winkel, eher sicher beim oberen Anschluss.
- **Begründung:** blaue Vorschau, Längenschild „160 m", zwei Winkelschilder, zwei gelbe Ringe. Am oberen Ende steht nur „senkrecht", nicht „schließt hier an".
- **Abgleich:** traf zu („Straße gebaut: 160 m, 2 Anschlüsse"). Überraschung: Der Hinweis versprach „die Straße geht von dort weiter", danach steht wieder „Klick setzt den Anfang".

**Urteil Ablauf 01: bestanden.** Beide Klicks waren mit Winkel und Anschluss ablesbar.

---

## Ablauf 02

Ein Bogen, der am freien Ende einer Straße knickfrei weiterführt und um 90° nach oben schwenkt.

### Klick 1: `03_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Der Anfang eines Bogens wird gesetzt, kein Bau.
- **(2) Winkel:** kein Winkel, nur Startpunkt; die Richtung kommt laut Hinweis mit dem nächsten Klick.
- **(3) Anschluss:** an das linke, freie Ende der vorhandenen Straße.
- **Sicherheit:** sicher.
- **Begründung:** gelber Ring am Straßenende, „schließt hier an".
- **Abgleich:** traf zu. Irritierend: Sofort erscheint am Startpunkt ein Winkelbogen „45°" mit zwei Punkten, obwohl die Maus nicht bewegt wurde. Wozu er misst, ist nicht erkennbar.

### Klick 2: `06_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Der Richtungspunkt wird gesetzt, kein Bau, danach folgt der Endpunkt.
- **(2) Winkel:** Anfangsrichtung genau in Verlängerung der vorhandenen Straße, also 0° Knick. Eine Zahl steht nicht da, nur „in Verlängerung".
- **(3) Anschluss:** Bezug ist das linke Straßenende; der Richtungspunkt selbst liegt frei im Gelände.
- **Sicherheit:** eher sicher.
- **Begründung:** Schildchen „in Verlängerung", graue Linie vom Straßenende zur Maus.
- **Abgleich:** traf zu. Wieder erscheint ungefragt ein Winkelbogen, diesmal „135°". In Bild 08 verdeckt der rote Warnkasten („Kurve enger als 15 m") das Winkelschild.

### Klick 3: `10_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Ein zweispuriger Bogen wird gebaut, 97,4 m lang, Halbmesser 42 m.
- **(2) Winkel:** 90° Richtungsänderung zwischen Anfangs- und Endrichtung (grünes Schild am Eck der beiden Schenkel); am Anfang 0° zur vorhandenen Straße; „gleiche Schenkel" heißt symmetrischer Bogen.
- **(3) Anschluss:** Anfang an das linke Ende der vorhandenen Straße (gelber Doppelring), Ende an nichts, freies Ende.
- **Sicherheit:** sicher.
- **Begründung:** blaue Vorschau mit Mittellinie, Schild „97,4 m · R 42 m", Schenkel mit Eckzeichen.
- **Abgleich:** traf zu („Straße gebaut: 97,4 m, 1 Anschluss"). Das Werkzeug steht danach schon wieder im Schritt „Richtungspunkt" und zeigt erneut ein unerklärtes „45°".

**Urteil Ablauf 02: bestanden.** Alle drei Klicks waren ablesbar. Mangel am Rand: Winkelbögen ohne Bezug direkt nach jedem Klick.

---

## Ablauf 03

Eine geschwungene Straße (freie Kurve) aus vier Stücken, vom Gras links über die Terminalfläche hinter der Kaimauer entlang.

### Klick 1: `04_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Der Anfang einer freien Kurve wird gesetzt, kein Bau.
- **(2) Winkel:** kein Winkel, nur Startpunkt.
- **(3) Anschluss:** an nichts, freier Anfang im Gras links der Terminalfläche.
- **Sicherheit:** sicher.
- **Begründung:** grauer einfacher Ring, kein Schild.
- **Abgleich:** traf zu.
- **Nebenbefund:** In den Bildern 01 bis 03 hängt ein verwaistes Schildchen „in Verlängerung" links oben unter dem Hinweistext.

### Klick 2: `07_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Das erste, gerade Stück wird gebaut, 60 m, nach rechts bis etwa an den linken Rand der Terminalfläche.
- **(2) Winkel:** „15° zu Kaimauer 1": Die Straße steht 15° schräg zur Kaimauer.
- **(3) Anschluss:** an nichts, freies Ende. Ob der Endpunkt auf der Terminalkante einrastet, ist nicht erkennbar.
- **Sicherheit:** eher sicher.
- **Begründung:** blaue Vorschau, „60 m", grauer Ring am Ende. Das Winkelschild liegt mitten auf der Vorschau und wandert nicht mit der Maus.
- **Abgleich:** traf zu („Straße gebaut: 60 m").

### Klick 3: `10_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Das zweite Stück wird gebaut, ein Rechtsbogen, 102,8 m, R 121 m, glatt aus dem ersten Stück.
- **(2) Winkel:** „45°". Wozu gemessen, steht nicht da. Ich deute es als Richtungsänderung über den Bogen.
- **(3) Anschluss:** Anfang am Ende des ersten Stücks (gelber Doppelring), knickfrei; Ende an nichts.
- **Sicherheit:** eher sicher bei Bau und Anschluss, geraten beim Winkelbezug.
- **Begründung:** Schild „102,8 m · R 121 m · 45°". Es gibt keinen Winkelbogen und keine Schenkel wie beim Werkzeug „Bogen". Eine dünne graue Linie durch den Endpunkt und eine türkise Sehne sind unerklärt.
- **Abgleich:** Bau und Anschluss trafen zu („102,8 m, 1 Anschluss"). Der Winkelbezug ließ sich auch danach nicht prüfen.

### Klick 4: `13_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Das dritte Stück wird gebaut, ein Gegenbogen nach links, 120,1 m, R 109 m.
- **(2) Winkel:** „55,6°", wieder ohne Bezug; gedeutet als Richtungsänderung über den Bogen, krummer Wert, also nicht eingerastet.
- **(3) Anschluss:** Anfang am Ende des zweiten Stücks (gelber Doppelring); Ende an nichts, liegt aber auf der Hilfslinie „40 m hinter Kaimauer 1".
- **Sicherheit:** eher sicher bei Bau und Anschluss, geraten beim Winkelbezug.
- **Begründung:** Vorschau, Schild, Schildchen „40 m hinter Kaimauer 1". Erst hier wird klar, dass die dünne graue Linie eine Parallele zur Kaimauer ist.
- **Abgleich:** Bau und Anschluss trafen zu („120,1 m, 1 Anschluss"). An der Naht zum zweiten Stück ist ein sichtbarer Helligkeitssprung im Asphalt.

### Klick 5: `16_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Das vierte Stück wird gebaut, ein flacher Rechtsbogen, 81,4 m, R 150 m, bis nahe an den rechten Rand der Terminalfläche.
- **(2) Winkel:** „30°" (runder Wert, vermutlich eingerastet, Bezug nicht angegeben). Dazu „senkrecht am Straßenende": Der Endpunkt liegt auf einer türkisen Hilfslinie, die ich als Lot durch das Ende einer anderen Straße deute. Welche Straße gemeint ist, sieht man nicht; sie ist höchstens oben am Bildrand angeschnitten.
- **(3) Anschluss:** Anfang am Ende des dritten Stücks; Ende an nichts (grauer Ring), nur auf der Hilfslinie ausgerichtet.
- **Sicherheit:** eher sicher beim Bau, geraten beim Bezug von Winkel und Schildchen.
- **Abgleich:** Bau und Anschluss trafen zu („81,4 m, 1 Anschluss"). Der Helligkeitssprung sitzt jetzt zwischen drittem und viertem Stück; das jeweils jüngste Stück ist heller.

**Urteil Ablauf 03: durchgefallen (knapp).** Was gebaut wird und woran es anschließt, war bei allen fünf Klicks richtig vorhersagbar. Bei den Klicks 3, 4 und 5 steht der Winkel aber nur als nackte Zahl im Längenschild, ohne Bogen, Schenkel oder Bezugsangabe. Wozu er misst, musste ich raten und konnte es auch nachher nicht bestätigen. Bei Klick 5 bleibt zusätzlich offen, auf welches Straßenende sich „senkrecht am Straßenende" bezieht.

---

## Ablauf 04

Eine zweite Straße parallel zur vorhandenen, im festen Abstand von 40 m.

### Klick 1: `02_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Die Maus steht auf dem Schalter „Parallel" in der Hilfen-Leiste; der Klick schaltet diese Hilfe ein. Gebaut wird nichts. Erwartung: Danach werden Parallelen im Abstand 40 m angeboten.
- **(2) Winkel:** kein Winkel, es ist ein Bedienschalter.
- **(3) Anschluss:** an nichts.
- **Sicherheit:** sicher, dass es ein Umschalter ist; eher sicher, was er bewirkt.
- **Begründung:** Schalter „Parallel" grau neben vier blauen Schaltern, daneben „− 40 m +".
- **Abgleich:** traf zu. Im Bild direkt nach dem Klick (03) sieht der Schalter aber unverändert grau aus, solange die Maus darauf steht; erst in Bild 04 ist er blau. Außerdem springt der Hinweistext auf „Wähl unten ein Werkzeug", obwohl „Straße" weiter gewählt ist.

### Klick 2: `04_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Der Anfang einer geraden Straße wird frei im Gelände gesetzt, kein Bau.
- **(2) Winkel:** kein Winkel für den Startpunkt; er rastet auf einer Hilfslinie ein, die parallel zur vorhandenen Straße in 40 m Abstand liegt.
- **(3) Anschluss:** an nichts, freier Anfang, aber auf der 40-m-Parallelen.
- **Sicherheit:** sicher.
- **Begründung:** grauer Ring, türkise Linie, „parallel, 40 m Abstand".
- **Abgleich:** traf zu. Direkt danach erscheinen bei ruhender Maus „2 m" und ein grünes „90°" mit Eckzeichen ohne erkennbaren Bezug.

### Klick 3: `08_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Eine gerade Zweispur-Straße von 198 m wird gebaut.
- **(2) Winkel:** parallel zur vorhandenen Straße, also 0° zu ihr, 40 m Abstand. Eine Gradzahl steht nicht da.
- **(3) Anschluss:** an nichts, beide Enden frei (graue Ringe).
- **Sicherheit:** sicher.
- **Begründung:** Vorschau auf der türkisen Hilfslinie, „198 m", „parallel, 40 m Abstand".
- **Abgleich:** traf zu („Straße gebaut: 198 m").

**Urteil Ablauf 04: bestanden.** Mangel am Rand: Der Schalter zeigt seinen neuen Zustand nicht, solange die Maus darauf steht.

---

## Ablauf 05

Ein Containerlager neben der Terminalstraße, danach eine Straße, die durch dessen mittlere Gasse führt.

### Klick 1: `02_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Die erste Ecke der Vorderkante eines Containerlagers wird gesetzt, knapp unterhalb der Straße; kein Bau.
- **(2) Winkel:** kein Winkel, erster Eckpunkt.
- **(3) Anschluss:** nach dem Bild an nichts. Es gibt keinen Ring und kein Schild, nur einen winzigen grauen Punkt an der Mausspitze. Auf der Straßenachse liegt eine schwache helle Linie, deren Bedeutung nicht erkennbar ist.
- **Sicherheit:** eher sicher beim Schritt, geraten beim Bezug.
- **Abgleich:** traf zu (nächster Schritt „zweite Ecke"). Die gesetzte Ecke bleibt ein kleiner grauer Punkt.

### Klick 2: `05_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Die zweite Ecke der Vorderkante wird gesetzt: 126,5 m, 10 Plätze je Reihe. Noch kein fertiges Lager, danach wird die Tiefe aufgezogen.
- **(2) Winkel:** „parallel zu der Straße", also 0° zur Terminalstraße (grünes Schild, ohne Gradzahl).
- **(3) Anschluss:** an nichts; die Kante liegt mit kleinem, nicht bezifferten Abstand neben der Straße.
- **Sicherheit:** sicher beim Winkel, eher sicher beim Ablauf.
- **Abgleich:** traf zu (Schritt „Klick setzt die Tiefe").

### Klick 3: `08_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Das Containerlager wird gebaut: 126,5 × 70,4 m, 2 Blöcke, 10 Reihen, 100 Plätze, drei Fahrgassen.
- **(2) Winkel:** kein eigener Winkel; die Tiefe steht zwangsläufig rechtwinklig zur Vorderkante. Angezeigt wird keiner.
- **(3) Anschluss:** nach dem Bild an nichts; kein Hinweis auf Einfahrten oder eine Verbindung der Gassen zur Terminalstraße.
- **Sicherheit:** eher sicher. Unklar, ob die gezeigten Container nur Vorschau sind.
- **Abgleich:** traf zu („Containerlager 1 gebaut: 126,5 × 70,4 m · 2 Blöcke · 100 Plätze"), die Container stehen tatsächlich. Überraschung in Bild 10: Das Lager hat Einfahrten an den Gassenenden („schließt hier an die Einfahrt von Containerlager 1 an", mit doppeltem „an"). In der Bauvorschau waren sie nicht zu sehen.

### Klick 4: `12_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Der Anfang einer geraden Straße wird links neben dem Lager gesetzt, kein Bau.
- **(2) Winkel:** kein Winkel für den Startpunkt; er rastet in der Flucht der mittleren Gasse ein.
- **(3) Anschluss:** an nichts, freier Anfang auf der Terminalfläche (grauer Ring), aber auf der verlängerten Gassenachse.
- **Sicherheit:** sicher.
- **Begründung:** türkise Linie durch die Gasse bis zu einem Punkt am rechten Gassenende, „durch die Gasse von Containerlager 1".
- **Abgleich:** traf zu. Wieder ein unerklärtes „6 m / 90°" direkt nach dem Klick.
- **Nebenbefund Bilder 14 und 15:** Solange das Ende in der Gasse liegt, erscheint eine rote Sperre „Die Straße führt hier durch das Containerlager 1. Führ sie daran vorbei oder reiß erst ab, was im Weg ist." Das widerspricht dem Schild „durch die Gasse" und sagt nicht, dass man bis hinter das Lager ziehen muss.

### Klick 5: `16_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Eine gerade Straße wird gebaut, in der Vorschau mit „190 m" beschriftet, vom Startpunkt links durch die mittlere Gasse bis hinter das Lager. Neu entstehen nach der Vorschau nur die beiden kurzen blauen Stücke außerhalb des Lagers, mit Trichtern an den Lagerkanten.
- **(2) Winkel:** 0° zur Gassenachse („durch die Gasse von Containerlager 1"), keine Gradzahl.
- **(3) Anschluss:** an beide Einfahrten der mittleren Gasse (zwei gelbe Doppelringe); die äußeren Enden frei (graue Ringe).
- **Sicherheit:** eher sicher.
- **Begründung:** Vorschau nur außerhalb des Lagers blau, zwei gelbe Ringe am Lagerrand. Das Schildchen verdeckt den rechten gelben Ring teilweise.
- **Abgleich:** traf zu („Straße gebaut: 63,5 m, durch die Gasse, 2 Anschlüsse"). Überraschung: Vorschau 190 m, gebaut 63,5 m. Die Zahl vor dem Klick ist nicht die Baulänge.

**Urteil Ablauf 05: bestanden**, mit Mängeln. Alle fünf Vorhersagen trafen zu. Störend sind die unsichtbaren Einfahrten in der Lagervorschau, die irreführende rote Sperre in der Gasse und die Längenangabe 190 m gegenüber gebauten 63,5 m.

---

## Ablauf 06

Eine gerade Straße, die eine vorhandene Straße rechtwinklig kreuzt.

### Klick 1: `02_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Der Anfang einer geraden Straße wird gesetzt, kein Bau.
- **(2) Winkel:** kein Winkel, Startpunkt.
- **(3) Anschluss:** an nichts, freier Anfang im Gras oberhalb der vorhandenen Straße.
- **Sicherheit:** sicher (grauer Ring, kein Schild).
- **Abgleich:** traf zu.

### Klick 2: `06_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Eine gerade Zweispur-Straße von 120 m wird quer über die vorhandene Straße gebaut; es entsteht eine vierarmige Kreuzung.
- **(2) Winkel:** 90° zur vorhandenen Straße (grünes Schild mit Eckzeichen links an der Kreuzung). Ein zweites „90°" oben am Startpunkt misst gegen eine dünne graue Waagerechte, deren Herkunft nicht erkennbar ist.
- **(3) Anschluss:** kreuzt die vorhandene Straße auf deren Achse (gelber Doppelring); beide Enden frei (graue Ringe).
- **Sicherheit:** sicher.
- **Begründung:** Vorschau zeigt schon die dunkle Kreuzungsfläche mit gerundeten Ecken. Das Schild „120 m" liegt halb auf dem gelben Ring; der Endpunkt sitzt dicht über der Hilfen-Leiste.
- **Abgleich:** traf zu („Straße gebaut: 120 m, 1 Anschluss"). Der untere Arm der neuen Straße ist deutlich heller als der obere, wie zwei verschiedene Beläge. Das Schildchen „schließt hier an" wird von der Hilfen-Leiste angeschnitten.

**Urteil Ablauf 06: bestanden.**

---

## Ablauf 07

Ein Bogen, der mitten aus einer Straße rechtwinklig abzweigt und nach links schwenkt; ein erster Richtungspunkt (60°) wird per Rechtsklick verworfen.

### Klick 1: `03_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Der Anfang eines Bogens wird gesetzt, kein Bau.
- **(2) Winkel:** kein Winkel, Startpunkt.
- **(3) Anschluss:** an die vorhandene Straße, mitten auf der Strecke auf ihrer Achse, also ein Abzweig.
- **Sicherheit:** sicher (gelber Ring, „schließt hier an").
- **Abgleich:** traf zu. Bild 04 zeigt direkt danach „in Verlängerung" mit türkiser Linie zum rechten Straßenende, obwohl die Maus noch auf dem Startpunkt steht.

### Klick 2: `06_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Der Richtungspunkt wird gesetzt; die Straße wird schräg nach rechts unten abgehen. Kein Bau.
- **(2) Winkel:** 60° zur vorhandenen Straße, gemessen zwischen ihrer Achse nach rechts und der Richtungslinie.
- **(3) Anschluss:** Bezug ist der Startpunkt auf der vorhandenen Straße; der Richtungspunkt liegt frei im Gelände.
- **Sicherheit:** sicher (Winkelbogen mit Schild „60°").
- **Abgleich:** traf zu (Schritt „Klick setzt das Ende"). Danach erscheint wieder ein unerklärter Winkelbogen („105°"). Der Rechtsklick nimmt den Richtungspunkt zurück, wie der Hinweis sagt.

### Klick 3: `10_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Der Richtungspunkt wird neu gesetzt; die Straße geht senkrecht nach unten ab. Kein Bau.
- **(2) Winkel:** 90° zur vorhandenen Straße, eingerastet.
- **(3) Anschluss:** wie zuvor: Startpunkt auf der Straße, Richtungspunkt frei.
- **Sicherheit:** sicher (grünes Schild mit Eckzeichen).
- **Abgleich:** traf zu.

### Klick 4: `13_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Ein zweispuriger Bogen wird gebaut, 81,8 m, R 31 m; an der vorhandenen Straße entsteht eine T-Einmündung.
- **(2) Winkel:** 90° Abgang zur vorhandenen Straße (grünes Schild an der Einmündung) und 90° Richtungsänderung des Bogens (grünes Schild am Schenkeleck); das Ende läuft parallel zur vorhandenen Straße nach links.
- **(3) Anschluss:** Anfang an die vorhandene Straße mitten auf der Strecke (gelber Doppelring); Ende an nichts (grauer Ring).
- **Sicherheit:** sicher.
- **Abgleich:** traf zu („Straße gebaut: 81,8 m, 1 Anschluss").

**Urteil Ablauf 07: bestanden.** Beim Werkzeug „Bogen" sind Winkel und Bezug durch Bogen und Schenkel eindeutig.

---

## Ablauf 08

Eine schräg abzweigende gerade Straße, mit gehaltener Taste in freiem Winkel statt eingerastet.

### Klick 1: `02_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Der Anfang einer geraden Straße wird gesetzt, kein Bau.
- **(2) Winkel:** kein Winkel, Startpunkt.
- **(3) Anschluss:** an die vorhandene Straße, mitten auf der Strecke.
- **Sicherheit:** sicher (gelber Ring, „schließt hier an").
- **Abgleich:** traf zu.

### Klick 2: `07_nach-tastendruck_VOR-KLICK.jpg`
- **(1) Was passiert:** Eine gerade Zweispur-Straße von 83 m wird gebaut, schräg nach rechts oben; es entsteht eine schiefe Einmündung.
- **(2) Winkel:** 58,8° zur vorhandenen Straße, gemessen zwischen deren Achse nach rechts und der neuen Straße. Das Schild ist orange statt grau, der Wert krumm statt 60° wie im Bild davor: Die gehaltene Taste schaltet offenbar das Einrasten ab.
- **(3) Anschluss:** Anfang an die vorhandene Straße (gelber Doppelring); Ende an nichts (grauer Ring).
- **Sicherheit:** sicher bei Bau und Winkel.
- **Begründung:** Winkelbogen mit Schild, „83 m", dunkle Einmündungsfläche in der Vorschau. Nirgends steht, welche Taste gehalten wird oder dass das Einrasten aus ist; man schließt es aus der Schildfarbe und den verschwundenen Hilfspunkten.
- **Abgleich:** traf zu („Straße gebaut: 83 m, 1 Anschluss"). Beim Loslassen der Taste ändert sich nichts Sichtbares.

**Urteil Ablauf 08: bestanden.** Mangel am Rand: Der Zustand „Einrasten aus" wird nicht benannt.

---

## Ablauf 09

Ein Parkstreifen mit fünf Stellplätzen für Zugmaschinen an der oberen Kante einer Straße.

### Klick 1: `02_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Der Anfang eines Parkstreifens wird an der vorhandenen Straße gesetzt, kein Bau.
- **(2) Winkel:** kein freier Winkel; der Streifen liegt parallel zur Straße („folgt dieser Straße").
- **(3) Anschluss:** an die vorhandene Straße (gelber Ring auf ihrer Achse). Auf welcher Seite der Streifen liegen wird, zeigt das Bild nicht; getippt: oben, weil die Maus oberhalb steht.
- **Sicherheit:** eher sicher beim Schritt, geraten bei der Seite.
- **Abgleich:** traf zu. Der Hinweis danach erklärt, dass die Seite sich erst beim zweiten Klick nach der Mausstellung richtet; sie stand also vor dem ersten Klick noch gar nicht fest.

### Klick 2: `06_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Ein Parkstreifen mit 5 Stellplätzen für Zugmaschinen wird an der oberen Straßenkante gebaut.
- **(2) Winkel:** keine Zahl; längs, parallel zur Straße.
- **(3) Anschluss:** an die vorhandene Straße, direkt an ihre obere Kante.
- **Sicherheit:** sicher.
- **Begründung:** blaue Vorschaufelder mit Aufschrift „ZUGMASCHINEN", Schildchen „5 Stellplätze für Zugmaschinen". Der Streifen endet deutlich vor dem Mauspunkt (nur ganze Plätze); eine Länge in Metern fehlt.
- **Abgleich:** traf zu („Parkstreifen 1 gebaut: 5 Stellplätze für Zugmaschinen").

**Urteil Ablauf 09: bestanden.**

---

## Ablauf 10

Zwei Mobilkrane an einem geraden Kaimauerabschnitt, der zweite außerhalb des Drehkreises des ersten.

### Klick 1: `02_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Ein Mobilkran wird an die Kaimauer gestellt, an der Mausstelle.
- **(2) Winkel:** keine Winkelzahl; nach dem Vorschaubild steht der Kran quer zur Kaikante, Ausleger rechtwinklig aufs Wasser.
- **(3) Anschluss:** an die Kaimauer, „Abschnitt 1b, 100 m gerade Kante".
- **Sicherheit:** sicher beim Aufstellen, eher sicher bei der Ausrichtung.
- **Begründung:** Kranmodell als Vorschau, grüner Kreis (vermutlich Reichweite), Schildchen mit Abschnitt. Das gelbe Rechteck auf dem Wasser ist unerklärt.
- **Abgleich:** traf zu („Mobilkran 1 gebaut: Abschnitt 1b, 100 m gerade Kante").
- **Nebenbefund Bilder 04 bis 07:** Zu nahe am ersten Kran wird der Kreis gelb, dazu „! Mobilkran 1 im Drehkreis" und ein gelber Rahmen um Kran 1. Das ist gut verständlich.

### Klick 2: `08_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Ein zweiter Mobilkran wird an denselben Abschnitt gestellt, nahe dem rechten Ende, ohne Beanstandung.
- **(2) Winkel:** keine Winkelzahl; Kran quer zur Kaikante wie Kran 1. Dass der Ausleger schräg nach rechts unten zeigt, halte ich für Perspektive, sicher bin ich nicht.
- **(3) Anschluss:** an die Kaimauer, Abschnitt 1b; knapp außerhalb des grauen Drehkreises von Kran 1.
- **Sicherheit:** sicher.
- **Begründung:** Kreis wieder grün, Warnzeile weg.
- **Abgleich:** traf zu („Mobilkran 2 gebaut: Abschnitt 1b, 100 m gerade Kante").

**Urteil Ablauf 10: bestanden.**

---

## Ablauf 11

Das freie Ende einer Stichstraße wird mit „Verschieben" gegriffen, die Straße verlängert und gerade gerichtet.

### Klick 1: `02_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Das obere, freie Ende der Stichstraße wird aufgenommen; es hängt danach an der Maus. Noch keine Änderung am Bau.
- **(2) Winkel:** kein Winkel, nur das Aufnehmen.
- **(3) Anschluss:** kein neuer Anschluss; die Straße bleibt unten an der Terminalstraße, das obere Ende ist frei.
- **Sicherheit:** sicher (Ring am Ende, „Straßenende verschieben").
- **Abgleich:** traf zu. Überraschung: Schon beim Aufnehmen, ohne Mausbewegung, springt die bisher leicht schiefe Straße in der Vorschau auf genau 90° („senkrecht an der Kreuzung"). Die alte Lage bleibt nur als dünne graue Linie stehen.

### Klick 2: `06_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Das Straßenende wird abgesetzt; die Stichstraße wird auf 122 m verlängert und gerade gerichtet.
- **(2) Winkel:** 90° zur Terminalstraße (grünes Schild mit Eckzeichen an der Einmündung, „senkrecht an der Kreuzung"); vorher stand sie ein paar Grad schief.
- **(3) Anschluss:** unten bleibt sie an der Terminalstraße (türkiser Punkt auf deren Achse); oberes Ende frei, die Querstraße ganz oben wird nicht erreicht.
- **Sicherheit:** sicher.
- **Begründung:** blaue Vorschau, „122 m". Am oberen Ende fehlt ein Ring, man sieht dort nur den Mauszeiger.
- **Abgleich:** traf zu. Die Meldung „Verschoben: 1 Straße folgt" verstehe ich im Wortlaut nicht.

**Urteil Ablauf 11: bestanden.** Mangel am Rand: Das Aufnehmen richtet die Straße in der Vorschau sofort neu aus, ohne dass der Nutzer etwas bewegt hat.

---

## Ablauf 12

Das Containerlager wird mit „Verschieben" an seiner unteren Kante in die Tiefe vergrößert.

### Klick 1: `02_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Die untere Kante von Containerlager 1 wird aufgenommen; danach lässt sich das Lager an dieser Kante größer oder kleiner ziehen. Noch keine Änderung.
- **(2) Winkel:** kein Winkel; die Kante wird nur quer zu sich verschoben.
- **(3) Anschluss:** keiner.
- **Sicherheit:** sicher.
- **Begründung:** Schildchen „Containerlager 1 an dieser Kante größer oder kleiner ziehen". Umrandet ist das ganze Lager, nicht „diese Kante"; welche gemeint ist, ergibt sich nur aus der Mausstellung.
- **Abgleich:** traf zu. Überraschung: Schon beim Aufnehmen, ohne Mausbewegung, zeigt die Vorschau ein kleineres Lager (68,5 m tief, 90 statt 100 Plätze, untere Gasse weg).

### Klick 2: `06_maus-steht_VOR-KLICK.jpg`
- **(1) Was passiert:** Die Kante wird abgesetzt; das Lager wächst auf 126,5 × 107 m, 3 Blöcke, 180 Plätze, mit drittem Block und weiterer Gasse.
- **(2) Winkel:** kein Winkel; die Ausrichtung bleibt, das Lager wächst rechtwinklig zur Vorderkante.
- **(3) Anschluss:** keiner angezeigt.
- **Sicherheit:** sicher.
- **Begründung:** blaue Vorschau mit Containern, Schild „126,5 × 107 m · 3 Blöcke · 180 Plätze", Hinweis „Die Vorderkante bleibt liegen, was steht, bleibt stehen."
- **Abgleich:** traf zu („Containerlager 1 jetzt: 126,5 × 107 m · 3 Blöcke · 180 Plätze"). Direkt danach zeigt dieselbe Mausstellung „Terminal 1 verschieben": Ein Klick an fast gleicher Stelle würde jetzt die ganze Terminalfläche greifen. Die Meldung überdeckt außerdem die Beschriftung „Terminal 1".

**Urteil Ablauf 12: bestanden.**

---

## Übersicht

| Ablauf | Urteil | Grund |
|---|---|---|
| 01 | bestanden | Winkel 90° und beide Anschlüsse klar ablesbar |
| 02 | bestanden | Bogen mit 90° und Anschluss eindeutig |
| 03 | durchgefallen | Winkelzahl bei drei Klicks ohne Bezug, „senkrecht am Straßenende" ohne erkennbares Ziel |
| 04 | bestanden | Parallele mit 40 m klar; Schalter zeigt Zustand verzögert |
| 05 | bestanden | alles traf zu; Einfahrten unsichtbar, 190 m gegenüber 63,5 m |
| 06 | bestanden | Kreuzung mit 90° klar |
| 07 | bestanden | 60°, dann 90°, Abzweig klar |
| 08 | bestanden | freier Winkel 58,8° ablesbar; Tastenzustand nicht benannt |
| 09 | bestanden | Seite und Platzzahl in der Vorschau sichtbar |
| 10 | bestanden | Abschnitt und Drehkreis-Warnung verständlich |
| 11 | bestanden | 90° und Länge klar; Aufnehmen richtet sofort neu aus |
| 12 | bestanden | Maße und Blöcke klar |

---

## Kreuzungsbilder

Beide Bilder zeigen dieselbe Stelle von oben: eine waagerechte Hauptstraße, zwei senkrechte Straßen (links und rechts der Mitte) und eine Schräge von rechts oben nach links unten. Die Schräge läuft oben mit der rechten Senkrechten und unten mit der linken Senkrechten zusammen, bevor sie die Hauptstraße erreicht.

### Fassung A

- **Leere Flächen:** Zwei große, unmarkierte Asphalttrichter.
  - Oben rechts: von der Hauptstraße etwa vier Fahrbahnbreiten hinauf, bis zu drei Fahrbahnbreiten breit. Die rechte Senkrechte hat in diesem Bereich keine Mittellinie; ihre Haltelinie liegt ganz am oberen Bildrand, die der Schrägen weit draußen rechts oben.
  - Unten links: spiegelbildlich dasselbe, von der Hauptstraße bis fast zur Werkzeugleiste. Die Haltelinie der linken Senkrechten liegt am unteren Bildrand unter der Leiste, die der Schrägen weit links unten.
  - Dazwischen liegt jeweils eine Fläche ohne jede Führung, die wie ein Vorplatz oder ein vergessenes Stück wirkt.
- **Stört: 2 von 3.** Die Geometrie ist nicht kaputt, aber die Flächen sehen unfertig und unerklärt aus.
- **Markierungen:**
  - Randlinien laufen sauber um alle Ecken und Inselspitzen.
  - Die Mittellinie der Hauptstraße und die gestrichelten Randlinien quer über die Einmündungen sind schlüssig.
  - Haltelinien liegen jeweils auf der richtigen Fahrbahnhälfte, aber viel zu weit von der Hauptstraße entfernt.
  - Am linken oberen und rechten unteren Arm endet die Mittellinie an der Haltelinie; die letzten Meter bis zur Hauptstraße sind leer.
  - Je ein einzelner schräger Strich neben den Inselkanten (oben nahe der Bildmitte, unten spiegelbildlich) hat keinen erkennbaren Zusammenhang.
  - An den beiden Inselspitzen an der Hauptstraße laufen durchgezogene Randlinie und gestrichelte Linie dicht nebeneinander.

### Fassung B

- **Leere Flächen:** Die Trichter sind deutlich kleiner. Die beiden zusammenlaufenden Arme sind jeweils länger als eigene Fahrbahnen gezeichnet, mit Mittellinie und Haltelinie näher an der Hauptstraße; die Inselspitze zwischen ihnen reicht weiter herein. Unmarkiert bleibt nur noch das Stück, in dem beide Arme tatsächlich schon ineinander liegen, etwa zwei Fahrbahnbreiten lang. Das liest sich als gemeinsame Einmündung, nicht mehr als Fehler.
- **Stört: 1 von 3.**
- **Markierungen:**
  - Am linken oberen und rechten unteren Arm führt jetzt eine durchgezogene Mittellinie von der Haltelinie bis an die Hauptstraße. Das ist stimmig.
  - Bei den zusammenlaufenden Armen laufen die Mittellinien über die Haltelinie hinaus in die gemeinsame Fläche und enden dort frei, etwa eine halbe Fahrbahnbreite voneinander entfernt. Das ist lesbar, aber die Haltelinien liegen dadurch immer noch ein gutes Stück vor der Hauptstraße, und die Linienenden zeigen ins Leere.
  - Die beiden einzelnen schrägen Striche neben den Inselkanten und die Doppellinien an den Inselspitzen sind unverändert vorhanden.
  - Die Haltelinie der rechten oberen Senkrechten liegt knapp unter dem Meldungsbalken und ist gerade noch sichtbar.
- **Nebenbefund:** In B zeigt die Leiste oben „1 Hinweis", in A nicht. Was beanstandet wird, ist aus dem Bild nicht zu erkennen.

### Vergleich

Fassung B ist klar besser. Ich würde B als „in Ordnung" durchgehen lassen, mit drei Resten zum Nacharbeiten: die zwei verwaisten Einzelstriche, die Doppellinien an den Inselspitzen und die frei endenden Mittellinien in der gemeinsamen Fläche. Fassung A würde ich nicht durchgehen lassen.

---

## Die drei größten Störungen in der Darstellung

1. **Winkel ohne Bezug.** Bei der freien Kurve steht der Winkel nur als Zahl im Längenschild, ohne Bogen, Schenkel oder Angabe, wozu er misst. Dazu erscheinen nach fast jedem Klick bei ruhender Maus Winkelbögen und Kurzstücke („45°", „135°", „105°", „2 m / 90°", „6 m / 90°"), die auf nichts Erkennbares bezogen sind, und manche zweite Winkelangabe misst gegen eine unerklärte graue Linie.
2. **Schildchen, die verdecken, verwaisen oder widersprechen.** Beispiele: Längen- und Hinweisschilder liegen auf gelben Ringen oder auf der Vorschau; der rote Warnkasten verdeckt das Winkelschild; „in Verlängerung" hängt verwaist links oben; „senkrecht am Straßenende" nennt nicht, welches Ende; die rote Sperre in der Lagergasse widerspricht „durch die Gasse"; die Vorschau sagt 190 m, gebaut werden 63,5 m.
3. **Zustände, die man nicht sieht.** Die gehaltene Taste für freies Zeichnen wird nicht benannt; der Schalter „Parallel" zeigt seinen Zustand nicht unter der Maus; die Einfahrten des Lagers sind in der Bauvorschau unsichtbar; Eckpunkte und manche Enden sind nur winzige Punkte oder gar nicht markiert; das Aufnehmen beim Verschieben verändert die Vorschau sofort. Hinzu kommen Helligkeitssprünge im Asphalt zwischen nacheinander gebauten Stücken, die wie Fehler aussehen.
