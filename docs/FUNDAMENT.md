# Fundament auf Papier

**Entwurf 1 · 2026-12-28 · 💬 Vorschlag von Claude.** Beschreibt, wie das Innere des Spiels aufgebaut ist, bevor Code entsteht. Grundlage sind Leons Entscheidungen im [Konzept](KONZEPT.md) und alle Härtefälle aus dem [Research](research/README.md).

**Wozu?** Manche Dinge lassen sich später leicht ändern, z. B. Preise, Modelle oder die Zahl der Meilensteine. Andere stecken in jeder Ecke des Spiels. Dieses Dokument legt nur die zweite Sorte fest.

## 1. In Kürze

- Alles im Hafen lässt sich mit **15 Bausteinen** beschreiben. Neue Hafenarten brauchen neue Einträge in Dateien, aber keine neuen Bausteine.
- Geprüft wurde gegen **274 Härtefälle** aus 19 Research-Dokumenten. **262 sind abgedeckt, 12 bewusst weggelassen oder verschoben** (Abschnitt 5).
- Dabei fielen **neun Stellen** auf, an denen das bisherige Konzept zu eng war (Abschnitt 4).
- Papier beweist nichts über Tempo und Spielgefühl. Die drei Tests aus [R05](research/R05-technik.md) bleiben nötig.

## 2. Sechs Regeln, die immer gelten

1. **Nichts verschwindet.** Jede Ladung, jedes Fahrzeug und jedes Schiff ist irgendwo, bis es den Hafen auf einem echten Weg verlässt.
2. **Die Simulation weiß nichts vom Bild.** Kamera, Animation und Tempostufe ändern nie ein Ergebnis.
3. **Jede Änderung ist ein Befehl.** Ob Spieler, Mitspieler oder Automatik: „Baue Kran hier“ geht immer denselben Weg. Damit funktionieren Koop, Speichern und Fehlersuche.
4. **Eigenschaften statt Sonderfälle.** Das Spiel fragt nicht „Bist du ein Portalhubwagen?“, sondern „Kannst du heben, und wie viel?“.
5. **Inhalte liegen in Dateien.** Waren, Schiffe, Geräte, Preise und Texte sind Einträge, kein Code. Das ist zugleich die Grundlage für den Workshop.
6. **Jede Wartezeit hat einen Grund.** Das Spiel kann immer sagen, worauf etwas wartet.

## 3. Die 15 Bausteine

### 1 Zeit
- Es gibt eine echte Zeit, gezählt in gleich langen Takten. Tempostufen ändern nur, wie viele Takte pro Sekunde laufen.
- Der Kalender wird daraus berechnet. Zwei Einstellungen gehören dazu: der Abstand der Uhren (Start 1) und die Länge eines Monats (Start: ein Tag).
- Jede Dauer sagt, zu welcher Uhr sie gehört.

### 2 Ware
- Ein Eintrag im Warenkatalog, z. B. Weizen, 40-Fuß-Container, Neuwagen, Fahrgast.
- **Stück** (einzeln vorhanden) oder **Menge** (Tonnen). Jede Ware kennt Dichte, Maße, Gefahrengruppe, Wetterregeln und ob sie altert.
- Dieselbe Ware darf in zwei Formen kommen, z. B. Getreide lose oder im Container.

### 3 Sendung und Ort
- Eine Sendung hat Herkunft, Ziel, Weiterreise, Frist und Eigentümer.
- Sie besteht aus einem oder mehreren **Teilen**. Jeder Teil ist an genau einem Ort: Laderaum, Greifer, Fahrzeug, Stapelplatz, Halde, Tank, Rohr, Band oder Kartenrand. So können 2.400 t gleichzeitig im Schiff, auf dem Band und auf der Halde sein, und die Summe stimmt.
- Orte haben ein **Gedächtnis:** letzte Ware, sauber oder nicht.
- Eine Ware kann vorübergehend selbst fahren. Der Neuwagen ist im Schiff Ladung, auf der Rampe Verkehr und auf dem Stellplatz wieder Ladung.

### 4 Lager
- Ein Ort mit Fassungsvermögen, in Plätzen, Metern oder Kubikmetern.
- Eine **Zugriffsregel** sagt, was herauskommt: nur das oberste, nur das vorderste, alles frei, beliebige Teilmenge.
- Dazu Anschlüsse (Strom für Kühlcontainer), Mindestabstände und Vermietung. Ein vermieteter Tank ist belegt, auch wenn er leer ist.
- Der Laderaum eines Schiffs ist auch ein Lager.

### 5 Gerät
- Kran, Lkw, Schiff, Schlepper, Schwimmdock und Pumpe sind alle Geräte mit verschiedenen **Fähigkeiten:** fahren, heben, pumpen, schieben, lagern, Schiffe docken.
- Werkzeuge sind wechselbar, z. B. Greifer oder Magnet.
- Leistung ergibt sich aus Gerät, Werkzeug, Ware und Füllstand. Leon hat eine konstante Entladegeschwindigkeit gewählt, deshalb bleibt der Füllstand zunächst ohne Wirkung.
- Geräte gehören dem Hafen, einem Betrieb oder dem Schiff. Ein Schiff mit eigenem Kran braucht keinen am Kai.

### 6 Auftrag und Belegung
- Ein Auftrag bringt einen Teil einer Sendung von einem Ort zum nächsten.
- **Belegen** können Aufträge alles, was knapp ist: Kran, Platz, Gleis, Band, Rohr, Wendeplatz, Schlepper. Wer etwas belegt hat, gibt es danach wieder frei.
- Bei einer **Übergabe** sind beide Seiten gebunden. Steht ein Gestell oder Platz dazwischen, entfällt das Warten.

### 7 „Passt es?“
- Eine einzige Prüfung für alles: Tiefe, Höhe, Länge, Breite, Gewicht, Traglast des Bodens, Reichweite des Krans, richtige Seite für die Rampe.
- Sie läuft **vor** der Zusage, nicht erst, wenn das Schiff da ist. Das Ergebnis nennt immer die eine Stelle, an der es scheitert.

### 8 Wasser und Kai
- Wasserflächen haben eine von fünf Tiefenstufen und einen eigenen Wasserstand.
- Die Kaimauer ist eine Linie mit Höchsttiefe, Traglast und Ausrüstung an festen Stellen, z. B. Landstrom, Fahrgastbrücke oder Ladearm.
- Schiffe liegen frei an der Kante. Braucht ein Schiff eine Ausrüstung, richtet der Liegeplan es danach aus.
- Eine **zweite Reihe** ist möglich, z. B. für ein Tankschiff neben dem Containerschiff.
- Tanker liegen an Anlegern ohne Kaimauer. Wartende Schiffe brauchen einen Warteplatz.

### 9 Netze
- Sechs Netze mit derselben Grundform: Straße, Gleis, Wasserweg, Rohr, Förderband und Luft.
- Jeder Abschnitt kennt Länge, Tempo, Tragkraft, lichte Höhe und wer hinein darf.
- Es gibt drei Höhenlagen: unter der Erde, am Boden, auf Brücken.
- **Verbünde** sind lösbare Verbindungen. Ein Zug besteht aus Lok und Wagen, jeder Wagen hat sein eigenes Ziel.
- Geparkte Fahrzeuge sind Ladung im Lager und kosten keine Rechenzeit.

### 10 Anlauf
- Der Besuch eines Schiffs, Zugs oder Lkw. Er hat mehrere Stationen und Zustände, z. B. wartet, dreht, wird geprüft, lädt, ist fertig.
- Bringen und Abholen gehören zusammen. Der Lkw, der etwas bringt, kann etwas mitnehmen.
- Der Plan darf sich ändern, wenn etwas zu spät kommt.
- Bei der Werft ist das Schiff selbst der Kunde. Es hat denselben Anlauf, nur mit Arbeitsschritten statt Ladung.

### 11 Betrieb
- Ein Betrieb nimmt Waren auf und macht andere daraus. Sein **Rezept** kennt feste und wahlweise Zutaten, mehrere Ergebnisse und einen Ausgleich für Luft und Wasser.
- Er kann langsamer laufen und bleibt stehen, wenn eine Zutat fehlt oder ein Ergebnis nicht abgeholt wird.
- Grundstück, Kai und Betreiber sind getrennt. Schließt ein Betrieb, bleibt der Kai.
- Der Spieler wählt, ob der Betrieb einen eigenen Kai hat oder über sein Terminal läuft.

### 12 Regeln je Ware
- Regen, Wind, Gefahr und Alter hängen an der Ware. Am selben Kai kann Kohle weiterlaufen, während Weizen wartet.
- Gefahr ist ein Kreis um den Ort, sichtbar beim Bauen.

### 13 Geld und Vertrag
- Vier Rollen, die verschieden sein dürfen: wer beauftragt, wer zahlt, wem etwas gehört, wer es betreibt.
- Einnahmen entstehen bei der Abfahrt, laufende Kosten jede Nacht. Jede Buchung kennt ihren Grund.
- Bewertet wird getrennt, ob das Schiff pünktlich kam und ob der Hafen pünktlich war.
- Hafenpunkte entstehen aus derselben Abrechnung.

### 14 Bauen und Umbauen
- Beim Umbau steht oft etwas im Weg. Regel (Leon einverstanden, 2026-12-28): **Vormerken, leeren, abreißen.** Es kommt nichts Neues mehr hinein, das Vorhandene wird weggebracht, dann verschwindet das Bauwerk. Leere Dinge verschwinden sofort.
- Flächen sind freie Formen. Das Spiel lehnt Formen ab, die sich selbst überschneiden, und erlaubt Löcher.
- Freischalten ändert nichts an vorhandenen Geräten.
- Im Koop entscheidet die Reihenfolge der Befehle. Geprüft wird beim Ausführen, nicht beim Klicken.

### 15 Messen und Erklären
- Alles, was wartet, merkt sich Grund und Dauer. Das Spiel verfolgt die Kette bis zum Anfang: Der Kran wartet auf Fahrzeuge, die Fahrzeuge stehen im Stau am Tor.
- Aus dieser einen Quelle speisen sich Engpassanzeige, Meldungen und Hafenfunk. Deshalb widersprechen sie sich nie.

## 4. Was sich gegenüber dem Konzept ändert

| Bisher | Neu | Warum |
|---|---|---|
| Jede Sendung ist an genau einem Ort | jeder **Teil** einer Sendung | Kies ist zugleich im Schiff, auf dem Band und auf der Halde |
| Fahrzeuge, Krane, Lager und Schiffe als getrennte Dinge | Geräte mit Fähigkeiten | Portalhubwagen fahren und lagern, Schwimmdocks sind Bauwerk und Fahrzeug |
| „Nur der oberste“ gilt für Container | gilt für das Lager | im Hochregallager ist jeder Container sofort erreichbar |
| Kai ohne feste Plätze | dazu Ausrüstung an festen Stellen und eine zweite Reihe | Landstrom, Fahrgastbrücken, Tankschiffe |
| Alles entsteht und verschwindet nur am Kartenrand | Ausnahmen in Betrieben und Werften | Fabriken machen neue Ware, Werften bauen und verschrotten Schiffe |
| Die Summe muss stimmen | mit Ausgleich für Luft und Wasser | sonst geht keine Kupferhütte auf |
| Nur Tiefe begrenzt den Kai | auch Traglast des Bodens | Schwerlast und Windkraft |
| Terminal gehört dem Spieler oder verpachtet | Eigentümer, Betreiber, Auftraggeber und Zahler getrennt | Ansiedlung mit eigenem Kai oder über das Terminal |
| Spieler baut sofort, Abriss nicht geregelt | Vormerken, leeren, abreißen | nichts darf verschwinden |

## 5. Gegenprobe: 274 Härtefälle

Die Zahlen sind die Nummern im Abschnitt „Härtefälle“ des jeweiligen Dokuments. „Abgedeckt“ heißt: Es gibt einen Baustein, der den Fall beschreiben kann. Ob es auch schnell und verständlich genug ist, zeigen erst Tests.

| Thema | Lösung | Fälle | Nummern |
|---|---|---|---|
| Ort und Teilmengen | Jede Ladung ist an einem Ort, Mengen dürfen sich auf mehrere Orte verteilen. Räume haben ein Gedächtnis (Baustein 2 und 3) | 29 | R01: 3 5 7 9, R02: 4 5, R03: 1 2 4 5 10 12, R06: 1 3 4 5 6, R07: 1 3, R08: 17, R09: 2 3, R10: 2 9, R12: 17, R16: 3, R17: 10, R19: 9 10 |
| Lager und Zugriff | Die Zugriffsregel, das Platzmaß und die Anschlüsse gehören zum Lager, nicht zur Ware (Baustein 4) | 17 | R02: 1 10 11 17, R03: 16 18, R06: 21, R07: 6 9 10 11, R08: 9 15, R09: 13, R10: 4, R17: 1 3 |
| Geräte, Werkzeuge, Leistung | Ein Gerät besteht aus Fähigkeiten. Leistung ergibt sich aus Gerät, Werkzeug, Ware und Füllstand (Baustein 5) | 20 | R02: 2 3, R03: 7 11, R06: 9 13, R07: 2, R08: 1 2, R09: 12, R10: 1 7 10, R16: 7, R17: 5 7, R19: 1 3 4 6 |
| Auftrag, Übergabe, Belegung | Was gemeinsam gebraucht wird, wird für eine Zeit belegt. Übergaben binden beide Seiten (Baustein 6) | 23 | R02: 13 15 16, R03: 9, R06: 2 7 14 20, R07: 15, R08: 18, R09: 1 7, R10: 3 5, R12: 7 9, R13: 6 15, R15: 4, R16: 8, R17: 8, R19: 2 11 |
| Passt es? | Eine einzige Prüfung für Tiefe, Höhe, Länge, Breite, Gewicht und Ausrüstung, vor der Zusage (Baustein 7) | 20 | R01: 1 2, R02: 14, R03: 17, R07: 7 8, R08: 3 6 7 11, R12: 3 4 5, R13: 16, R15: 1 3, R16: 1 2 5, R19: 12 |
| Wasser und Liegeplan | Wasserflächen mit Tiefe und Wasserstand, Kai mit Ausrüstung an festen Stellen und zweiter Reihe (Baustein 8) | 26 | R06: 10 11 12 19, R07: 16, R09: 10 11 14, R10: 8 12 13 14, R11: 9, R12: 1 2 6 10 11 15 18 19, R15: 5 7 8, R17: 6 15 |
| Netze, Verkehr, Verbünde | Sechs Netze mit gleicher Grundform. Züge und Schubverbände sind lösbare Verbindungen (Baustein 9) | 29 | R01: 6 8, R03: 8, R04: 1, R05: 5, R06: 17 18, R07: 4 12 14, R08: 5, R11: 7, R13: 1 2 3 4 7 8 10 12 14, R16: 4, R17: 2 11, R19: 5 7 8 13 14 |
| Anlauf und Plan | Ein Anlauf hat mehrere Stationen und Zustände, und ein Plan darf sich ändern (Baustein 10) | 16 | R01: 4, R02: 6 7, R03: 6, R06: 8, R07: 5, R08: 8, R09: 4 5 6 8, R10: 6, R13: 5 9 17, R16: 6 |
| Betriebe und Verarbeitung | Rezepte mit Alternativen, Ausgleichsposten und Drosselung (Baustein 11) | 20 | R02: 12, R03: 3, R04: 10, R06: 15, R08: 12 13, R11: 1 2 3 4 5 6 10 11 12 13 14 15 17 18 |
| Regeln je Ware | Wetter, Gefahr, Alter und Verderb hängen an der Ware (Baustein 12) | 10 | R02: 8 9, R03: 13 14, R06: 16, R07: 18, R08: 10 14 19, R11: 16 |
| Geld und Verträge | Auftraggeber, Zahler, Eigentümer und Betreiber sind vier Rollen (Baustein 13) | 13 | R04: 4, R09: 9, R11: 8, R14: 1 2 4 5 6 8 9 10 11 12 |
| Umbau, Zeit, Koop, Daten | Alles läuft über Befehle, Umbau über Vormerken und Leeren (Baustein 1 und 14) | 36 | R01: 10, R03: 19, R04: 2 3 5 6 7 8 9, R05: 1 2 3 4 6 7 8 9, R07: 13, R08: 16, R10: 11, R12: 12 13 14, R13: 13, R14: 13, R15: 2 6, R16: 9, R17: 4 13 14, R20: 1 2 3 4 8 |
| Messwerte und Ursachen | Wartezeit wird mit Grund gezählt und bis zur Ursache zurückverfolgt (Baustein 15) | 3 | R20: 5 6 7 |

**Bewusst weggelassen oder verschoben (12)**

| Fall | Entscheidung |
|---|---|
| R03-15 Gewicht ändert sich durch Nässe und Staub | weglassen |
| R07-17 Schiff reißt sich los | weglassen, vorher kommt der Schlepper |
| R08-4 Zwei Krane heben zusammen | später, ein Auftrag darf dafür schon mehrere Geräte belegen |
| R12-8 Rückwärts anlegen spart Zeit bei der Abfahrt | weglassen, feste Dauer |
| R12-16 Sturmflut über der Kaikante | weglassen, der Wasserstand je Fläche ließe es später zu |
| R13-11 Lkw-Fahrer muss Pause machen | nur als Bedarf an Parkplätzen |
| R14-3 Rechnung wird erst Wochen später bezahlt | weglassen, Geld kommt bei der Abfahrt |
| R14-7 Rückwirkender Mengenrabatt | weglassen |
| R17-9 Öl breitet sich auf dem Wasser aus | später, zuerst nur als gesperrte Fläche |
| R17-12 Fahrzeugbatterie als Stromspeicher | entfällt, Technik ist gestrichen |
| R17-16 Abholprognose mit Gedächtnis | entfällt, Technik ist gestrichen |
| R20-9 Langer Text auf schmalem Bildschirm | betrifft die Oberfläche, nicht das Fundament |

## 6. Drei Reisen zur Probe

**Container.** Das Schiff fragt an, „Passt es?“ sagt ja. Es belegt Schlepper, Wendeplatz und Kai. Die Brücke hebt den Container auf eine Zugmaschine (Übergabe), die ihn zum Lager bringt. Dort steht er unter zwei anderen. Am nächsten Tag kommt sein Zug, zwei Container werden umgestapelt, und er verlässt die Karte. Abgerechnet wurde schon bei der Abfahrt des Schiffs.

**Kies.** Dasselbe Schiffsverfahren, dieselben Belegungen. Der Greifer nimmt je Hub einen Teil der Menge. Ein Teil geht auf die Halde, ein Teil direkt in Lkw. Am Ende stimmt die Summe. Kein neuer Baustein nötig.

**Fähre in der Werft.** Es gibt keine Ladung, das Schiff ist der Kunde. „Passt es?“ prüft Dock und Tiefe. Der Anlauf besteht aus Eindocken, Arbeiten, Ausdocken und Ausrüsten. Ist der Ausrüstungskai belegt, blockiert die Fähre das Dock, und das Spiel nennt genau diesen Grund.

## 7. Wo es schiefgehen kann

| Risiko | Warum | Gegenmittel |
|---|---|---|
| **Die Planung im Hintergrund** ist der schwierigste Teil: Welcher Container geht wann mit welchem Fahrzeug wohin? | Schlechte Planung sieht aus wie ein dummes Spiel | einfache, sichtbare Regeln zuerst. In der Demo als Erstes beurteilen |
| **Verklemmung,** auf Gleisen schlimmer als auf Straßen | Niemand darf verschwinden | nichts belegen, was man nicht wieder verlassen kann. Dazu Test 4 aus R05 |
| **Abweichende Ergebnisse im Koop** | nachträglich kaum zu reparieren | ganze Zahlen statt Kommazahlen, Test 3 aus R05 |
| **Freie Formen** beim Bauen | viele Sonderfälle an Ecken | früh mit absichtlich schlimmen Formen testen |
| **Zu allgemein gebaut** | Ein System, das alles kann, wird nie fertig | jeder Baustein bekommt zuerst nur, was die Demo braucht |

## 8. Was die Demo davon braucht

| Voll | Einfach | Nur vorgesehen |
|---|---|---|
| Zeit, Sendung und Ort, Gerät, Auftrag und Belegung, „Passt es?“ | Ware (zwei), Lager (Stapel und Halde), Wasser und Kai, Netze (Straße und Wasserweg), Anlauf, Geld, Bauen und Umbauen, Messen | Regeln je Ware, Betriebe, Gleise, Rohre, Bänder, zweite Reihe |

Koop ist in der Demo nicht spielbar. Befehle und gleiche Ergebnisse gelten trotzdem ab der ersten Zeile.

## 9. Offen

1. **Drei technische Tests** vor der Demo, von Leon am 2026-12-28 freigegeben, siehe [TESTS.md](TESTS.md). Ihr Ergebnis kann dieses Dokument noch ändern.
