# Bauplan für die Demo

**Fassung 1 · von Leon freigegeben am 2026-12-29** mit der Ansage „Etappe 1 starten“. Offen bleiben die fünf Punkte in Abschnitt 4. Der Umfang steht im [Konzept](KONZEPT.md) (Abschnitt 11, „Die nächste Demo“), der innere Aufbau im [Fundament](FUNDAMENT.md). Hier steht nur, in welcher Reihenfolge gebaut wird.

## 1. In Kürze

- **Acht Etappen.** Am Ende jeder Etappe gibt es eine Fassung zum Starten, und Leon entscheidet, ob es weitergeht.
- **Das größte Risiko kommt früh:** Ab Etappe 3 sieht man, ob die Planung im Hintergrund klug wirkt.
- **Bis Etappe 7 reichen einfache Modelle.** Erst muss es sich richtig anfühlen, dann wird es schön.
- **Fünf Punkte passen im bisherigen Umfang nicht zusammen** und brauchen eine Entscheidung (Abschnitt 4).

Die Demo soll vier Fragen beantworten:

| Frage | Zum ersten Mal | Endgültig |
|---|---|---|
| Fühlt sich die Zeit richtig an? | Etappe 2 | Etappe 8 |
| Macht das freie Bauen Spaß? | Etappe 5 | Etappe 8 |
| Versteht man die Wassertiefe? | Etappe 6 | Etappe 8 |
| Stimmen die Preise? | Etappe 7 | Etappe 8 |

## 2. Regeln für alle Etappen

1. **Neu geschrieben.** Kein Code aus `prototypen/` kommt ins Spiel, nur die Erkenntnisse.
2. **Drei getrennte Teile** im neuen Ordner `spiel/`: Simulation (reines C# ohne Godot), Bild und Oberfläche (Godot), Inhalte wie Preise und Schiffe als Dateien.
3. **Bei jeder Änderung prüft GitHub von selbst:** keine Kommazahlen in der Simulation, gleiches Ergebnis unter Windows und Linux, Speichern und Laden ohne Abweichung, nichts verschwindet. Der Prozessor wird mitgeschrieben, damit auch der Vergleich von AMD und Intel belegt ist.
4. **Rechenzeit, Bildzeit und Speicher** laufen von Anfang an mit, je Bereich.
5. **Grenzwerte stehen vor der Messung fest** und werden danach nicht angepasst.
6. **Nur eigene Modelle und Geräusche** oder solche mit klarer Lizenz. Was mit KI entstand, wird mitgeschrieben.

## 3. Die acht Etappen

### 1 Grundgerüst
- **Gebaut wird:** leere Karte mit 2 × 2 km Land und Wasser, freie Kamera, Tempostufen 1, 5, 15 und 30, Uhr mit Tag und Nacht, Kalender, Speichern und Laden, die Prüfungen aus Abschnitt 2.
- **Leon probiert:** herumfliegen, Tempo umschalten, einen Tag vergehen lassen.
- **Fertig, wenn:** alle Prüfungen laufen und ein absichtlich eingebauter Fehler auffällt.

### 2 Der erste Container
- **Gebaut wird:** ein kleiner fertiger Hafen, noch nicht umbaubar. Ein kleines Schiff kommt, ein Mobilkran löscht, eine Zugmaschine fährt, ein Reach Stacker stapelt, ein Lkw holt ab. Verkehr mit Vorfahrt und Warteringen.
- **Leon probiert:** einem Container vom Schiff bis zum Kartenrand folgen, auf jeder Tempostufe.
- **Fertig, wenn:** 30 Spieltage ohne Eingriff laufen und jeder Container ankommt.
- **Leon entscheidet:** Fühlt sich das Tempo richtig an?

### 3 Kluge Planung
- **Gebaut wird:** mehrere Schiffe und volle Stapel. Das Spiel plant, wohin jeder Container kommt und wer ihn fährt. Klickt man etwas Wartendes an, nennt es den Grund bis zur Ursache.
- **Leon probiert:** eine Stunde zusehen und alles notieren, was dumm aussieht.
- **Fertig, wenn:** mindestens 30 % weniger umgestapelt wird als mit der einfachsten Regel („nächster freier Platz“) und jede Wartezeit einen Grund hat.
- **Leon entscheidet:** Wirkt der Hafen klug? **Bei Nein geht es nicht weiter,** dann wird die Planung überarbeitet.

### 4 Kies
- **Gebaut wird:** die zweite Fracht mit Halde, Greifer und Radlader. Ein Schiff, eine Halde und mehrere Lkw teilen sich dieselbe Lieferung.
- **Leon probiert:** beide Frachten nebeneinander laufen lassen.
- **Fertig, wenn:** die Menge aufs Kilogramm stimmt und kein neuer Baustein nötig war. Braucht es doch einen, ist das Fundament zu eng, und das wird zuerst geklärt.

### 5 Selbst bauen
**Angehalten am 2026-12-30** nach drei Fassungen. Gründe und neue Regeln stehen in [BAUEN.md](BAUEN.md), der nächste Schritt in [NACHT.md](NACHT.md).

- **Gebaut wird:** Straßen, Tore, Kaimauer, Terminal mit Teilflächen, Geräte, Lichtmasten. Alles darf schräg stehen, dazu Raster, Winkel und Einrasten. Rückgängig machen. Abriss mit Vormerken und Leeren.
- **Leon probiert:** auf leerer Fläche einen Hafen bauen, der läuft, und ihn danach umbauen.
- **Fertig, wenn:** absichtlich schlimme Formen das Spiel nicht aus dem Tritt bringen und jeder Eingriff unter 100 ms bleibt, während Verkehr läuft.
- **Leon entscheidet:** Macht das Bauen Spaß?

### 6 Wasser und große Schiffe
- **Gebaut wird:** fünf Tiefenstufen, Wassertiefenansicht, Hafenbecken und Wendeplatz, Baggerschiff, mittleres und großes Schiff, Containerbrücke. Der Tiefgang folgt der Ladung.
- **Leon probiert:** den Hafen so ausbauen, dass das große Schiff anlegen kann.
- **Fertig, wenn:** das Spiel bei jedem abgewiesenen Schiff genau die eine Stelle nennt, an der es scheitert.
- **Leon entscheidet:** Versteht man die Wassertiefe ohne Erklärung?

### 7 Geld und Aufstieg
- **Gebaut wird:** drei Reedereien mit unbefristeten Verträgen, Abrechnung bei der Abfahrt, laufende Kosten, Hafenpunkte, drei Meilensteine mit neuen Feldern, freier Modus.
- **Leon probiert:** von vorn anfangen und bis zum großen Schiff spielen.
- **Fertig, wenn:** automatische Probespiele zeigen, dass ein ordentlicher Hafen wächst und ein schlechter spürbar weniger verdient, ohne sofort pleite zu sein.
- **Leon entscheidet:** Stimmen die Preise?

### 8 Rund machen
- **Gebaut wird:** Modelle und Böden im Stil „benutzter Industriehafen“, aufgeräumte Oberfläche, Texte nach [TEXTE.md](TEXTE.md), Geräusche, Fehler beheben.
- **Leon probiert:** zwei bis drei Stunden am Stück, gern auch ein Freund, der das Spiel nicht kennt.
- **Fertig, wenn:** drei Stunden ohne Absturz laufen, der Arbeitsspeicher unter 3 GB bleibt und alle vier Fragen beantwortet sind.

## 4. Was Leon noch entscheiden muss

Beim Abgleich mit dem Konzept passen fünf Dinge noch nicht zusammen. Keins davon hält die Etappen 1 bis 5 auf.

| Nr. | Problem | 💬 Vorschlag | Spätestens vor |
|---|---|---|---|
| 1 | **Das große Schiff ist zu teuer.** Kaimauer (rund 450 m) und zwei Brücken kosten nach den angenommenen Preisen grob 14 Mio. €, das Baggern kommt dazu. Eine Brücke verdient sich erst in elf Spieltagen zurück, die Demo dauert aber höchstens etwa vier | Die Meilensteine geben so viel Geld, dass es reicht. Kredite bleiben draußen | Etappe 7 |
| 2 | **Meilenstein 2 und 3 schalten Kredite und Bahn frei,** beides fehlt in der Demo | Stufe 1: Betriebshof und eigener Fuhrpark. Stufe 2: zweites Terminal. Stufe 3: nur Felder und Geld | Etappe 7 |
| 3 | **Die Containerbrücke gehört in den Skilltree,** und den gibt es in der Demo nicht | von Anfang an kaufbar, nur der Preis bremst | Etappe 6 |
| 4 | **Große Schiffe brauchen Schlepper,** sie stehen aber nicht in der Geräteliste | Schlepper kommen von selbst von außerhalb und sind zu sehen, kaufen kann man sie nicht | Etappe 6 |
| 5 | **Geräusche** sind Leon sehr wichtig, stehen aber nicht im Umfang | wenige gute: Krane, Lkw, Warntöne, Schiffshorn, Wasser | Etappe 8 |

**Zum großen Schiff:** Ein volles 400-m-Schiff wäre für die Demo zu viel. 💬 Vorschlag: Es kommt halb beladen, dann reicht Tiefenstufe 4, und tauscht beim ersten Besuch rund 500 Container. Mit zwei Brücken dauert das etwa neun Spielstunden, also rund 18 Minuten auf der höchsten Stufe. Der Wendeplatz braucht 480 bis 600 m Durchmesser und passt auf die Karte.

## 5. Wo es schiefgehen kann

| Risiko | Gegenmittel |
|---|---|
| Die Planung wirkt dumm | Etappe 3 vor allem, was Zeit in Aussehen und Bauwerkzeuge steckt |
| Der Umfang wächst | Neue Ideen kommen auf eine Liste für nach der Demo. Rein kommt nur, was eine der vier Fragen beantwortet |
| Freies Bauen hat endlose Sonderfälle | erst gerade und schräge Linien, Kurven nur bei Straßen |
| Viele Lampen bei Nacht kosten Bildzeit. Die technischen Tests haben das nicht gemessen | ab der ersten Etappe mit Lampen auch nachts messen. Ferne Lampen leuchten nur selbst, nur nahe erhellen den Boden |
| Es läuft nur auf Leons Rechner | nach Etappe 3 und 8 auf einem schwächeren Rechner messen, etwa RTX 2060 und 8 GB. Dafür wird einer gesucht |

## 6. Bewusst nicht dabei

Bahn, Skilltree, Koop, Einführung, Hafenfunk, fremde Betriebe, Docks, Kredite, Gezeiten, Bauanimation und Deko. So steht es schon im Konzept. Befehle, gleiche Ergebnisse und ein änderbarer Wasserstand sind trotzdem von Anfang an vorgesehen.

**Liste für nach der Demo** (Leons Ideen vom 2026-12-29, Wortlaut im Konzept, Abschnitt 1):

- Schichtwechsel und Pausen, die nicht in die Hauptlast fallen
- Festmacher mit Fahrzeug, die das Schiff an die Leinen legen
- Containerbrücken in mehreren Größen
- Straßen mit mehreren Spuren, Brücken, Tieflagen und Tunnel. Schräge Straßen gehören schon zu Etappe 5
- Straßentypen: ein- und zweispurig, Einbahn, mit Laternen, mit Haltebuchten
- ein Werkzeug, das Laternen am Straßenrand entlang setzt

**Entschieden (Leon, 2026-12-29):** Tore selbst setzen, alles Gebaute benennen und mehrere Straßenanschlüsse am Kartenrand kommen schon in Etappe 5. Sie gehören zur Frage „Macht das freie Bauen Spaß?“ und wären später teurer nachzurüsten.

## 7. Wie es losgeht

**Stand 2026-12-29:** Etappe 1 ist gebaut und gefällt Leon (Anleitung: [spiel/README.md](../spiel/README.md)). Etappe 2 ist gebaut, auf Leons Wunsch schon mit Lichtmasten und Scheinwerfern. Die Prüfung über 30 Spieltage ist bestanden, und das Tempo passt (Leon, 2026-12-29). Etappe 3 ist gebaut: zwei Liegeplätze, vier Blöcke, ein Lager, das zu rund 80 % voll ist. Die kluge Planung stapelt je nach Lauf 65 bis 74 % weniger um als „nächster freier Platz“ (verlangt waren 30 %), und jede Wartezeit führt bis zu ihrer Ursache. Beim ersten Ansehen gefiel Leon das Stapeln nach Abholzeit, drei Dinge wirkten aber nicht klug: Zugmaschinen warteten unter einem Kran ohne Schiff, jeder Reach Stacker blieb an seinem Stapel, und hinter einem haltenden Lkw staute es sich. Die zweite Fassung ändert alle drei. Damit wirkt der Hafen für Leon „erstmal klug“ (2026-12-29). Seine Sorge, die Abläufe könnten zu fest eingebaut sein, war teilweise berechtigt. Etappe 4 hat sie geöffnet, soweit Kies es braucht. Einen zweiten Containerhafen zur Probe gibt es in der Demo nicht, er würde nur den Umfang vergrößern. Etappe 4 ist freigegeben (Leon, 2026-12-29) und gebaut: Kies läuft neben den Containern, die Menge stimmt über 30 Spieltage auf das Kilogramm, und die 15 Bausteine haben gereicht. Sie passt für Leon (2026-12-29). Etappe 5 ist freigegeben (Leon, 2026-12-29) und gebaut: Auf leerem Gelände entsteht ein Hafen, der läuft, und er lässt sich im Betrieb umbauen. Schlimme Formen werden abgelehnt oder gebaut, ohne dass etwas abbricht, und jeder Eingriff bleibt samt Bild unter 100 ms, solange nicht andere Programme den Prozessor auslasten. Leon hat sie probiert (2026-12-29): Sie blieb beim Bauen sekundenlang hängen, war deshalb nicht richtig spielbar, und mehreres war zu starr. Die zweite Fassung behebt das: freie Schiffsplätze, mehrere Krane an einem Schiff, Kaimauern mit Ecken, tiefere Lager, Hilfslinien und Abriss je Straßenabschnitt. Leon hat sie probiert (2026-12-30): näher am Ziel, aber ein eigener Hafen kam nicht zustande. Der dritten Fassung hat er zugestimmt (2026-12-30), sie ist gebaut: Das Terminal ist eine befahrbare Fläche, Fahrwege entstehen von selbst, und das Spiel erklärt beim Ziehen, was passt und was fehlt. Sein Urteil steht aus. Was gebaut ist und was dabei herauskam, fasst [STAND.md](STAND.md) zusammen. Jede weitere Etappe startet, wenn Leon „weiter“ sagt. Welche gerade freigegeben ist, steht in `AGENTS.md`.
