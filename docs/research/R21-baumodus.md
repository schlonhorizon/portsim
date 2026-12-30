# R21 Baumodus: Wie sich Bauen gut anfühlt

**Etappe 2 von 2, vollständig** · Stand 2026-12-30 · Bearbeitet von Claude · Auftrag: [AUFTRAEGE.md](AUFTRAEGE.md), Regeln: [README](README.md)

**Zum Bauen zuerst lesen:** Abschnitt 2 (die neun Regeln), 3 (fehlende Regeln), 4 (Lager und andere Flächen), 5 (Startwerte) und 10 (Uferkante). **Zum Abnehmen:** Abschnitt 13. Die Abschnitte 2 bis 5 standen schon in Etappe 1 und haben ihre Nummern behalten.

**Lesehilfe**

- `[Q1]` verweist auf die Quellenliste am Ende.
- **Ableitung:** selbst gerechnet oder geschlossen. **Eine Quelle:** nicht unabhängig bestätigt.
- **Spieler:** Aussage aus einem Forum. Sie zeigt, dass es diese Meinung gibt, nicht wie verbreitet sie ist.
- `💬 Vorschlag:` ist eine Idee fürs Spiel und keine Tatsache. Zahlen darin sind Startwerte zum Ausprobieren.
- „BAUEN“ meint [BAUEN.md](../BAUEN.md), Entwurf 1. Straßen im Einzelnen stehen in R22, die Oberfläche allgemein in [R20](R20-oberflaeche-zonen-texte.md).

## 1. Kurzfassung

- **Die neun Grundregeln halten im Kern.** Vier sind bestätigt (2, 4, 5, 7), fünf brauchen eine genauere Fassung (1, 3, 6, 8, 9). Verworfen ist keine.
- **Der wichtigste Zusatz ist Besitz.** Jedes sichtbare Teil gehört genau einem Bauwerk. Wo das in anderen Spielen unklar ist, entstehen Mods zum Aufräumen und Fehler, die Änderungen des Spielers überschreiben [Q2, Q6].
- **„Verbunden wird, worauf der Spieler zeigt“ ist die am besten belegte Regel.** Factorio hat seine Strommasten genau darauf umgestellt: Gezogen wird zum letzten eigenen Mast, egal welche anderen in der Nähe stehen [Q3].
- **Ablehnen in drei Stufen statt ja oder nein:** frei, mit Hinweis, unmöglich. Satisfactory macht es seit 2021 ähnlich [Q8, Q9].
- **Abreißen muss immer gehen, Rückgängig muss genau sein.** Das sind zwei Regeln. In den meisten verglichenen Aufbauspielen war kein Rückgängig zu finden, Factorio ist das Vorbild (Abschnitt 6).
- **Aufgezogene Flächen brauchen eine feste Ausrichtung.** Reihen laufen entlang der zuerst gezogenen Kante und springen nie um. Lange Reihen entlang der langen Seite bringen am meisten [Q16].
- **Der Sand an der Kaimauer kommt vom groben Gelände.** Zwischen zwei Höhenpunkten entsteht eine Schräge von bis zu 10 m. Feinere Punkte helfen nur halb, das Gelände muss an der Mauer zerschnitten werden (Abschnitt 10).
- **Größen gehören ans Werkzeug, nicht ins Menü.** So bleibt das Baumenü klein, auch mit vielen Containerbrücken (Abschnitt 11).

## 2. Die neun Grundregeln geprüft

| Nr. | Regel in BAUEN | Urteil | In einem Satz |
|---|---|---|---|
| 1 | Nur was der Spieler anfasst, ändert sich | **geändert** | Ausnahmen aufzählen und vor dem Klick zeigen |
| 2 | Nichts entsteht ungefragt | **bestätigt** | Automatik ist erlaubt, wenn sie in der Vorschau steht |
| 3 | Alles Sichtbare lässt sich anklicken und abreißen | **geändert** | Teile gehören einem Besitzer, der Klick trifft den Besitzer |
| 4 | Die Vorschau ist das Ergebnis | **bestätigt** | dazu gehören auch Abriss, Gelände und Kosten |
| 5 | Verbunden wird, worauf der Spieler zeigt | **bestätigt** | auch „nicht verbunden“ muss man sehen |
| 6 | Setzen geht fast immer | **geändert** | drei Stufen: frei, mit Hinweis, unmöglich |
| 7 | Meldung nennt Ort und Abhilfe | **bestätigt** | auch dann, wenn eine Einstellung schuld ist |
| 8 | Höchstens eine Hilfslinie je Richtung | **geändert** | höchstens zwei insgesamt, mit Halten und Loslassen |
| 9 | Abreißen und Rückgängig stellen alles genau wieder her | **geändert** | gilt nur für Rückgängig, Abreißen bekommt eine eigene Regel |

### Regel 1: Nur was der Spieler anfasst, ändert sich

| | |
|---|---|
| **Beispiel** | Cities: Skylines 2 zeigt seit Version 1.7 (2026-12-02) die Zeichen beim Setzen und Abreißen nur noch an Gebäuden, die der Eingriff wirklich betrifft [Q2]. Transport Fever 3 färbt betroffene Gebäude vor dem Klick gelb und rechnet ihren Abriss in den Preis [Q4, Q5] |
| **Gegenbeispiel** | Transport Fever 3 reißt Stadthäuser von selbst ab, wenn eine verbreiterte Straße nicht mehr passt [Q5]. Spieler zu Planet Zoo: Beim Austauschen eines Trafos an einem Weg verformte sich der Weg stark und ließ sich nicht mehr in die alte Form bringen [Q20]. Das ähnelt Leons Fall |
| **Warum geändert** | Ganz ohne Folgen geht es nicht. Wer eine Straße an eine andere anschließt, verändert deren Rand. Ohne aufgezählte Ausnahmen entscheidet jeder Programmierer neu, was noch „direkt“ ist |

💬 **Neue Fassung:** Ein Eingriff ändert das neue Bauwerk und höchstens diese Nachbarn, jeweils vor dem Klick markiert:

| Eingriff | Darf ändern | Darf nie ändern |
|---|---|---|
| Straße anschließen | das getroffene Straßenstück (wird geteilt) und die Form der neuen Kreuzung. Maße siehe R22 | Verlauf und Typ aller anderen Stücke, jede Fläche |
| Fläche setzen oder ändern | nur sich selbst | Straßen, Nachbarflächen, Krane |
| Kran setzen | nur sich selbst | Kaimauer, andere Krane, Lager |
| Kaimauer ziehen | sich selbst und das Gelände in einem Streifen davor und dahinter | Gelände außerhalb des gezeigten Streifens |
| Abreißen | das Bauwerk und seine Anschlussstelle | alles andere, auch wenn es dadurch keinen Anschluss mehr hat |

### Regel 2: Nichts entsteht ungefragt

| | |
|---|---|
| **Beispiel** | Baupläne in Satisfactory verbinden sich nur dann von selbst mit der Umgebung, wenn man die Bauart „Auto Connect“ gewählt hat, und zeigen die Verbindungen vorher [Q10] |
| **Gegenbeispiel** | In Foundation treten die Bewohner Wege selbst aus. Fachpresse mag das [Q12]. Spieler: Einer wollte die Wege löschen oder selbst bauen, sie verschwinden erst nach sehr langer Zeit, und sie nahmen ihm Bauplatz weg. Ein Moderator antwortete, ein Straßenwerkzeug werde es nicht geben [Q11] |
| **Einordnung** | Foundation zeigt, wann es trotzdem geht: Die Wege sind dort das Thema des Spiels und kosten nichts. Bei PORTSIM entscheidet das Layout über den Erfolg. Selbst entstandene Wege nehmen dem Spieler genau diese Entscheidung ab |

**Erlaubte Automatik (Ableitung):** Factorio setzt Tunnelstücke, wenn man ein Band über ein Hindernis zieht [Q13]. Das stört nicht, weil es Teil des gerade gezogenen Bauwerks ist. Fehlerfrei war es trotzdem lange nicht [Q13].

💬 **Schärfer:** Automatik darf nur Teile *des gerade gebauten* Bauwerks erzeugen, nur während des Bauens und nur so, wie die Vorschau es zeigt. Später entsteht nichts mehr dazu.

### Regel 3: Alles Sichtbare lässt sich anklicken und abreißen

| | |
|---|---|
| **Beispiel** | Transport Fever 3: Der Bagger entfernt außerhalb des Umbaumodus die ganze Station, im Umbaumodus nur das Modul unter der Maus [Q6a]. Damit ist immer klar, was verschwindet |
| **Gegenbeispiel** | In Cities: Skylines 2 ließen sich Nebengebäude erst seit Version 1.1.5f1 mit dem Bagger entfernen und versetzen [Q2]. Für den Rest (Zäune, Bäume, Beläge an Gebäuden) gibt es die Mod „Better Bulldozer“. Manches davon wächst nach dem Löschen wieder nach [Q6]. In Satisfactory reißt der Klick auf ein Teil das übergeordnete Gebäude ab. Geht das nicht, passiert ohne Meldung nichts [Q7] |
| **Warum geändert** | Wörtlich genommen müsste man jeden Strich auf dem Pflaster einzeln abreißen können. Das will niemand, und es zerstört das Innenleben eines Lagers |

💬 **Neue Fassung:** Jedes sichtbare Teil hat genau einen **Besitzer**. Überfahren hebt den ganzen Besitzer hervor. Klick wählt ihn aus, Abreißen entfernt ihn ganz. Teile im Inneren (Reihe, Gasse, Markierung) ändert man nur im Fenster oder über die Ecken des Besitzers. Nichts Sichtbares ist ohne Besitzer, außer Gelände, Wasser und Bewuchs der Karte.

### Regel 4: Die Vorschau ist das Ergebnis

| | |
|---|---|
| **Beispiel** | Transport Fever 3 zeigt beim fortlaufenden Bauen das Ergebnis laufend an, auf Wunsch bleibt der Entwurf bis zur Bestätigung verschiebbar [Q14, Q15]. Factorio aktualisiert die Vorschau eines Bauplans schon, während man seine Werte einstellt [Q17] |
| **Gegenbeispiel** | Cities: Skylines 2 musste beheben, dass eine Straße nach dem Einrasten zufällig an einer falschen Stelle landete (1.1.2f1) und dass die angezeigte Länge beim Ziehen hin und her sprang (1.1.10f1) [Q2] |
| **Einordnung** | Solche Fehler entstehen, wenn Vorschau und Bau zwei verschiedene Rechnungen sind (Ableitung) |

💬 **Schärfer:** Die Vorschau ist der Bauzustand *nach* dem Befehl, gerechnet mit derselben Funktion auf einer Kopie. Der Klick übernimmt genau diese Kopie. Test: Prüfsumme der Vorschau gleich Prüfsumme nach dem Klick. In die Vorschau gehören auch verändertes Gelände, alles was wegfällt, und die Anschlüsse.

### Regel 5: Verbunden wird, worauf der Spieler zeigt

| | |
|---|---|
| **Beispiel** | Factorio: Beim Ziehen von Masten baute das Spiel früher an der letzten Stelle, die *irgendeinen* Mast erreicht. Seit 2020 zählt nur der zuletzt gesetzte, unabhängig von anderen in der Nähe. Wiederaufgebaute Masten übernehmen ihre gespeicherten Verbindungen, statt sich neue zu suchen [Q3]. Transport Fever 3: Der Kreis am Zeiger wird blau, sobald er an einem Gleis einrastet [Q15] |
| **Gegenbeispiel** | Spieler zu Planet Zoo: Das Einrasten an Wegen sei aufdringlicher als im Vorgänger. Umgehen lässt es sich mit einer gehaltenen Taste [Q20]. Die automatische Verbindung in Satisfactory nahm zuerst den nächsten Partner. Ein Patch stellte um auf den, der am besten in der Flucht liegt [Q10]. Ein Ratgeber zu Planet Zoo 2 warnt vor dem umgekehrten Fall: Ein Stück Weg kann verbunden aussehen und es nicht sein [Q21] |

Leons Fall „eine leicht schräge Straße verbindet sich mit einer anderen“ ist derselbe Fehler, den Factorio behoben hat: Das Spiel sucht den nächsten Partner, statt den gezeigten zu nehmen.

💬 **Schärfer:** Drei Zustände am Ende einer Straße: *verbunden* (Punkt leuchtet, Partner hervorgehoben), *endet offen* (Ring ohne Füllung), *geht nicht* (rot mit Grund). Verbunden wird nur ein Partner innerhalb des Fangabstands **des Zeigers**, nie einer in der Nähe des Straßenendes oder in Verlängerung.

### Regel 6: Setzen geht fast immer

| | |
|---|---|
| **Beispiel** | Satisfactory unterscheidet seit 2021: Fundamente, Wände, Bänder und Rohre dürfen sich mit allem überschneiden, das Spiel warnt nur. Maschinen dürfen es nicht. Als Grund nennt das Studio mehr Freiheit beim Gestalten [Q8, Q9]. Version 1.0 hat die Abstände noch einmal gelockert [Q9]. Factorio kennt drei Stärken beim Setzen eines Bauplans: bei Hindernissen ablehnen, Bäume wegräumen, alles wegräumen [Q18] |
| **Gegenbeispiel** | Workers & Resources, Spieler: Straßen am Hang scheitern mit „Too Steep“ oder „Construction Blocked“. Umgangen wird das, indem man viele winzige Stücke baut [Q22]. Ein Verbot, das sich so umgehen lässt, kostet nur Zeit |
| **Grenze** | Alles freizugeben ist auch falsch. Die Mod „Anarchy“ schaltet in Cities: Skylines 2 18 Prüfungen ab [Q23]. Das neue Studio will sie ausdrücklich nicht im Ganzen übernehmen: Das Grundspiel müsse für alle robust bleiben [Q24] |

💬 **Neue Fassung, drei Stufen:**

| Stufe | Wann | Vorschau | Klick |
|---|---|---|---|
| **frei** | alles passt | weiß oder blau | baut |
| **mit Hinweis** | es fehlt etwas für den Betrieb, oder Deko überschneidet sich | gelb mit Zeichen und einem Satz | baut, das Zeichen bleibt am Bauwerk |
| **unmöglich** | zwei feste Bauwerke am selben Ort, Land im Wasser ohne Kaimauer, außerhalb der Karte, unter der Mindestgröße | rot, nur die störende Stelle | baut nicht, die Vorschau bleibt stehen |

Die Liste „unmöglich“ steht an einer Stelle im Code und wird nur mit Leon erweitert. Bäume und Büsche sind nie ein Hindernis, sie verschwinden sichtbar in der Vorschau.

### Regel 7: Eine Meldung nennt den Ort und die Abhilfe

| | |
|---|---|
| **Beispiel** | Transport Fever 3 zeigt beim Abreißen einer Haltestelle vorher, dass die Hauptverbindung unterbrochen wird und wie viele Halte entfallen [Q25], und färbt im Weg stehende Gebäude gelb [Q4] |
| **Gegenbeispiel** | Planet Zoo, Spieler: Wege ließen sich auf ebenem Boden nicht an Eingänge anschließen. Schuld war eine Einstellung zum Angleichen des Geländes, die Meldung sagte das nicht [Q26]. In Satisfactory scheitert mancher Abriss stumm [Q7] |

💬 **Schärfer:** Bauplan jeder Meldung: *Was stört* (mit Namen des Bauwerks), *wie viel fehlt* (in Metern), *was hilft*. Beispiel: „Zu nah an Lager 2, es fehlen 3 m. Weiter nach links oder Lager 2 kürzen.“ Die störende Stelle ist rot, das störende Bauwerk umrandet. Liegt es an einer Einstellung („Einrasten ist aus“), steht das da. Ein Klick, der nichts bewirkt, wird immer erklärt.

### Regel 8: Hilfslinien

| | |
|---|---|
| **Beispiel** | Transport Fever 3 zeigt bei Straßen Linien für 45 und 90 Grad nur, wenn man ein vorhandenes Stück verlängert. Bewegt man die Maus weiter, ist jeder Winkel möglich [Q15]. AutoCAD zeigt eine Hilfslinie erst, wenn der Zeiger über ihren Verlauf fährt, und merkt sich dafür höchstens sieben Punkte [Q28] |
| **Gegenbeispiel** | Cities: Skylines 2 hat Hilfslinien ab Werk an. Das Wiki sagt selbst, sie störten beim Bauen im Raster oft [Q1]. Spieler raten, sie ganz auszuschalten und nur für Kurven zu nutzen. Einer schaltet das Einrasten zwischen erstem und zweitem Klick um [Q27] |
| **Warum geändert** | „Je Richtung“ ist nicht zählbar, denn bei schrägen Kaimauern gibt es beliebig viele Richtungen. Und das Hin- und Herspringen zwischen zwei Linien regelt die Fassung in BAUEN nicht |

💬 **Neue Fassung:** Zu sehen sind höchstens **zwei** Hilfslinien: eine für die Richtung, eine quer dazu für die Länge. Jede läuft nur vom Zeiger bis zu dem Punkt, von dem sie kommt. Sie erscheint, wenn sie einrastet, und verschwindet, wenn nicht. Eine Taste hält alles Einrasten an, solange man sie drückt. Zahlen in Abschnitt 5.

### Regel 9: Abreißen und Rückgängig

| | |
|---|---|
| **Beispiel** | Factorio nennt als Grundsatz, dass Rückgängig *alles* zurücknimmt, was die Handlung getan hat, auch Drähte, Drehungen und überschriebene Einstellungen. Beim Drücken steht kurz da, was zurückgenommen wurde. Liegt die Handlung länger zurück, fragt das Spiel nach und zeigt eine Vorschau [Q29] |
| **Gegenbeispiel** | In den Patchnotizen zu Cities: Skylines 2 von Version 1.0 bis 1.7 kommt „undo“ nicht vor [Q2], Spieler vermissen es seit dem ersten Tag [Q30]. Transport Fever 3 zeigt laut einem Ratgeber ebenfalls keine Taste dafür. Ersatz: Wer binnen 60 Sekunden Spielzeit abreißt, bekommt 75 % des aktuellen Preises zurück [Q25], eine Quelle |
| **Warum geändert** | Beim Abreißen stellt Transport Fever 3 das Gelände „so weit wie möglich“ wieder her [Q5]. Mehr geht nicht, wenn inzwischen ein Nachbar dieselbe Böschung benutzt. BAUEN verspricht hier zu viel |

💬 **Neue Fassung, zwei Regeln:**

- **Rückgängig** nimmt genau einen Befehl ganz zurück, die Prüfsumme ist danach dieselbe wie davor. Auch Ändern, Verschieben, Umbenennen und Abreißen lassen sich zurücknehmen. Wiederherstellen gibt es ebenso.
- **Abreißen** entfernt das Bauwerk mit allem, was ihm gehört. Gelände kehrt dort zum natürlichen Zustand zurück, wo es niemand anderes mehr braucht. Eine Straße, die durch einen Anschluss geteilt wurde, wird wieder ein Stück, wenn der Anschluss weg ist und beide Hälften gleich sind (Einzelheiten R22).

## 3. Was in BAUEN fehlt

💬 Alle folgenden Regeln sind Vorschläge. Der Beleg steht daneben, soweit es einen gibt.

| Nr. | Neue Regel | Beleg |
|---|---|---|
| 10 | **Jedes Teil hat genau einen Besitzer,** und der ändert es nie hinter dem Rücken des Spielers | Bekannter Fehler in Cities: Skylines 2, Version 1.7: Steigt ein Gebäude auf, sind alle Änderungen des Spielers an seinen Belägen weg [Q2] |
| 11 | **Abreißen geht immer.** Es scheitert nie daran, dass der Rest danach nicht mehr passt | Cities: Skylines 2, behoben in 1.6.2f1 [Q2] |
| 12 | **Anschluss ist sichtbar, vor und nach dem Bauen.** Auch „kein Anschluss“ | Anno 117 zeigt die Verbindung zwischen Straße und Gebäude mit einem eigenen Stück [Q32]. Gegenbeispiel Planet Zoo 2, siehe Regel 5 |
| 13 | **Ändern statt neu bauen.** Ecken ziehen, Typ tauschen, verschieben. Name, Einstellungen und Inhalt bleiben | Transport Fever 3 behält beim Tausch des Straßentyps Busspuren und Tramgleise [Q15]. Factorio behält beim Aufwerten den Inhalt von Kisten [Q33]. Gegenbeispiel: In Transport Fever 3 müssen Häfen für manche Änderung neu gebaut werden ([R04](R04-vergleichsspiele.md), Abschnitt 10) |
| 14 | **Rechtsklick oder Esc geht genau einen Schritt zurück,** nicht gleich ganz hinaus | Cities: Skylines 2 bricht mit der rechten Taste den jeweiligen Schritt ab [Q34] |
| 15 | **Das Werkzeug bleibt in der Hand** und merkt sich die letzten Einstellungen, auch nach einem Wechsel. Pipette: Taste über einem Bauwerk nimmt dessen Art und Einstellungen auf | Satisfactory kopiert mit der mittleren Maustaste ein Gebäude samt Einstellungen [Q7]. Spieler zu Cities: Skylines 2: ärgerlich, dass sich Optionen zwischen Straßen ändern [Q27] |
| 16 | **Nichts springt.** Einrasten hat einen Abstand zum Fangen und einen größeren zum Loslassen. Schrift an der Maus bleibt an ihrem Platz und im Bild | Fehlerbehebungen in Cities: Skylines 2 (1.1.5f1, 1.1.10f1) [Q2] |
| 17 | **Abriss zeigt vorher den Umfang.** Rückfrage nur, wenn gerade etwas benutzt wird | Transport Fever 3 fragt bei Stationen und Depots, nicht bei Deko. Umschalt überspringt die Frage [Q5] |
| 18 | **Gelände ändert sich nur im gezeigten Streifen.** Die Vorschau zeigt den Rand der Änderung | In Transport Fever 3 lassen die Geländewerkzeuge Flächen unter Bauwerken unberührt [Q36] |
| 19 | **Die Vorschau stockt nie.** Bauen geht auch in der Pause | Ruckler durch die Prüfung auf Überschneidungen wurden in Satisfactory (1.2.4.0) [Q37] und Cities: Skylines 2 (1.1.5f1) [Q2] nachgebessert |
| 20 | **Alles lässt sich exakt ausrichten.** Gebäude drehen stufenlos und übernehmen den Winkel der Kante, an der sie einrasten. Feste Drehschritte nur als Hilfe | Workers & Resources, Spieler: Gebäude drehen in festen Schritten, Straßen frei. Deshalb steht ein Gebäude an einer schrägen Straße fast nie gerade [Q35] |
| 21 | **Inhalt bleibt liegen, wenn eine Fläche wächst.** Neue Reihen kommen an der gezogenen Seite dazu | Folgt aus Regel 1 und Regel 10. Kein direktes Vorbild gefunden |

## 4. Aufgezogene Flächen mit Innenleben

### Wie andere es machen

| Spiel | Fläche | Innenleben | Was der Spieler steuert | Schräg oder zu klein |
|---|---|---|---|---|
| Manor Lords, Grundstücke | vier Eckpunkte [Q38, Q39] | Das Spiel teilt die Fläche in Grundstücke, je mit Haus und Hof | drehen, und mit Plus und Minus die Anzahl [Q38] | Zeichen in der Vorschau zeigen, ob ein Hofanbau passt. Bei L-Form muss das Zeichen innerhalb liegen, sonst geht der Anbau nicht [Q39] |
| Manor Lords, Felder | vier Ecken, beliebige Form [Q40] | Ochsen ziehen Bahnen | nur die Form | Ratgeber empfehlen lange schmale Felder. Die Form entscheidet also über die Leistung, das Spiel sagt es laut diesen Quellen nicht vorab [Q40] |
| Cities: Skylines 2, Rohstoffe | Gebäude setzen, dann Ecken ziehen (R20, Abschnitt 6) | Felder, Gruben, Fahrzeuge | Form und Größe, begrenzt durch einen Umkreis | Spieler: Punkte schwer zu bedienen, die Fläche ist nach dem Bauen unsichtbar, bis man sie überfährt [Q41]. Das Studio kennt die Kritik an Aussehen und Bedienung [Q24] |
| Cities: Skylines 2, Parkplätze | fertige Stücke in festen Größen, mit Patches wuchs die Auswahl [Q2] | fest eingebaut | nichts | passt nicht, dann anderes Stück. In Teil 1 bauten Spieler sich Parkplätze mit Mods selbst aus Straßen und einzelnen Stellplätzen [Q42] |
| Anno 117, Felder | eigenes Vieleck-Werkzeug [Q32] | Feld mit Textur | Form | füllt auch Lücken, die kleiner als ein Rasterfeld sind [Q32] |
| Transport Fever 3, Stationen und Lager | Module | je Modul fest | Anzahl, Länge und Gleise vorab, Module später [Q6a, Q43] | blaue Marken zeigen, wo ein Modul passt [Q6a] |

**Was daraus folgt**

- **Vorschau mit Zahl.** Manor Lords zeigt Grundstücke und mögliche Anbauten schon beim Ziehen und lässt die Anzahl korrigieren. Das ist das nächste Vorbild für ein Containerlager.
- **Die Umrandung muss dauerhaft sichtbar sein,** nicht nur beim Überfahren.
- **Fertige Stücke reichen nicht.** Bei Parkplätzen haben Spieler den Baukasten selbst nachgerüstet.

### Wie Gassen am besten liegen

Eine Studiengruppe mit dem Ingenieurbüro Arup hat das 2013 für Parkplätze mit unregelmäßigem Grundriss untersucht [Q16]:

- Senkrecht zur Fahrgasse parken, in **langen** Gassen, ist am dichtesten.
- Rechteck von 96 × 48 m, Gassen 6 m: Gassen entlang der langen Seite ergeben 211 Plätze, entlang der kurzen 195, also rund 8 % weniger (Ableitung).
- In einem Grundriss, dem zwei Ecken fehlen, lag das beste von vier Netzen rund 15 % über dem schlechtesten.
- Gassen ohne Umfahrung (Sackgassen) bringen 5 bis 10 % mehr Plätze, dafür schlechteren Verkehr.
- Die Autoren bezweifeln, dass ein einfaches Verfahren den Blick eines Architekten schlägt. Für ein Spiel ist das eine gute Nachricht: Der Spieler soll die Richtung wählen, nicht der Rechner.

Das sind Autos und keine Container. Übertragbar ist die Richtung des Ergebnisses, nicht die Prozentzahl.

### 💬 Vorschlag: Regeln fürs Containerlager, Halde und Parkplatz

1. **Drei Klicks:** erster Punkt, zweiter Punkt (legt Kante und Winkel fest), dritter Klick (Tiefe). Der Winkel ist frei und rastet an Kaimauer, Straße und Nachbarlager ein.
2. **Reihen laufen parallel zur ersten Kante.** Eine Taste dreht sie um 90 Grad. Das Spiel wählt nie selbst um, auch wenn mehr hineinpassen würde. Es darf es sagen: „Quer wären es 12 mehr.“
3. **Aufbau quer zur ersten Kante,** immer gleich: Gasse, Block, Gasse, Block. Die erste Gasse liegt an der ersten Kante. Jeder Block grenzt an mindestens eine Gasse, die zum selben Lager gehört. Wie tief ein Block sein darf, bestimmt das Gerät (Reach Stacker: drei Reihen, [R02](R02-container.md)). Was an Tiefe übrig bleibt, wird Rand an der gegenüberliegenden Seite.
4. **Gassenbreite kommt vom Gerät.** Für Reach Stacker mit 40-Fuß-Containern sind es rund 14 m ([R19](R19-fuhrpark.md), Abschnitt 5). Zwei Lager Rücken an Rücken teilen sich keine Gasse. Das kostet Platz, hält aber Regel 1 ein. Wer sparen will, zieht ein großes Lager statt zweier kleiner.
5. **Kleinste Größe** ist ein Stellplatz mit Gasse: bei Reach Stackern rund 13 × 17 m (Ableitung: 12,2 m Containerlänge plus Luft, 2,4 m Breite plus 14 m Gasse). Darunter bleibt die Vorschau rot und nennt das fehlende Maß. Der Umriss springt nicht von selbst auf die Mindestgröße.
6. **Beim Größerziehen wird angehängt, nicht neu verteilt.** Die erste Reihe bleibt, wo sie ist. So bleibt jeder Container stehen, wenn das Lager später wächst.
7. **An der Maus:** „84 × 46 m · 2 Blöcke · 144 Plätze“, darunter höchstens ein Hinweis. (Zahlen als Muster, nicht gerechnet.)
8. **Beschriftung liegt auf dem Rand der ersten Kante,** innerhalb. Passt sie nicht, wird sie kleiner, dann verschwindet sie. Sie ragt nie hinaus.
9. **Vielecke später.** Dann gilt: Das Rechteckmuster aus Regel 3 wird über die Fläche gelegt, und jeder Stellplatz, der nicht ganz hineinpasst, entfällt. Der Rest wird Rand. So arbeitet auch das brauchbarste Verfahren der Studie: legen und abschneiden [Q16].
10. **Die Einfahrt** ist die Stelle, an der eine Gasse den Umriss erreicht. Dort liegt eine Markierung auf dem Boden, sonst nichts. Eine Straße entsteht nie.

**Widerspruch zu einer möglichen Lesart von BAUEN, Abschnitt 4:** „füllt sich mit Reihen“ darf nicht heißen, dass das Spiel die beste Füllung sucht. Sonst springt die Anordnung beim Ziehen um, sobald eine andere Richtung um einen Platz besser ist (Ableitung).

## 5. Startwerte zum Programmieren

💬 Alles hier ist Vorschlag. Mit Quelle steht nur, woran sich der Wert anlehnt. **Für Straßen gelten die engeren Werte aus [R22](R22-strassen.md), Abschnitt 3:** höchstens 4 m zu einer Straße, 6 m zu einem Knoten, und der Anschluss bleibt an, wenn die übrigen Hilfen aus sind. Die Werte hier sind für Flächen, Kaimauern und Krane.

| Was | Startwert | Anhaltspunkt |
|---|---|---|
| Fangabstand | 12 Pixel um den Zeiger, bei 4K das Doppelte. In der Welt höchstens 8 m | AutoCAD: 10 Pixel ab Werk, einstellbar von 1 bis 50, auf großen Bildschirmen mitwachsend [Q28] |
| Loslassen | erst ab 18 Pixeln | gegen das Springen, Regel 16 |
| Winkel | rastet bei 0, 45 und 90 Grad zur letzten Strecke und zur Bezugskante, Fangbereich 3 Grad, aber nur, wenn das Ende dadurch höchstens 3 m wandert (Grenze aus [R22](R22-strassen.md), W19) | Transport Fever 3: 45 und 90 Grad, Fang „wenige Grad“ [Q15] |
| Länge | ganze Meter. Mit Raster 5 m | Cities: Skylines 2 rastet auf 8 m, seine Rasterzelle [Q1] |
| Vorrang beim Einrasten | 1. Endpunkt, 2. Kante oder Mittellinie, 3. Schnittpunkt zweier Hilfslinien, 4. eine Hilfslinie, 5. Winkel und Länge. Es gewinnt die höchste Stufe im Fangabstand, nicht der nächste Treffer | fester Rang verhindert Umspringen |
| Hilfslinien | höchstens zwei sichtbar. Bezugspunkte nur aus dem sichtbaren Bild, höchstens sieben | AutoCAD: höchstens sieben Punkte, ältere Hilfeseite [Q28] |
| Einrasten aus | solange eine Taste gedrückt ist. Dazu ein Schalter je Art | Transport Fever 3: Umschalt [Q15]. Cities: Skylines 2: einzelne Schalter [Q1] |
| Text an der Maus | höchstens drei Zeilen: Maß, Ergebnis, Hindernis. Rechts unten vom Zeiger, weicht am Bildrand aus | Cities: Skylines 2 zeigt die Länge an der Straße. Liegt deren Mitte außerhalb des Bildes, wandert sie zur Maus neben den Preis [Q2] |
| Rückgängig | mindestens 50 Schritte je Spieler | Ein anderes Parkspiel begrenzt auf 30 [Q44]. Factorio fragt nach, wenn die Handlung einige Minuten her ist [Q29] |
| Rechenzeit der Vorschau | unter 8 ms je Bild, sonst halbe Genauigkeit nur beim Zeichnen, nie beim Ergebnis | bei 60 Bildern je Sekunde sind es knapp 17 ms je Bild (Ableitung) |

## 6. Ablauf je Spiel

„nicht gefunden“ heißt: in den gelesenen Quellen steht nichts dazu. Klicks zählen vom gewählten Werkzeug bis zum fertigen Bauwerk.

### Auswählen, einrasten, drehen, setzen

| Spiel | Auswählen | Einrasten | Drehen | Setzen, Klicks |
|---|---|---|---|---|
| **Cities: Skylines 2** | Leiste unten, dann Karten. Suche erst per Mod [Q61] | sechs Schalter, ab Werk alle an [Q1] | nicht gefunden | gerade Straße 2, einfache Kurve 3, doppelte Kurve 4 [Q1] |
| **Cities: Skylines 1** | nicht gefunden | Winkel und Länge in Zahlen erst per Mod, dort 5-Grad-Schritte und Hilfslinien nur auf Tastendruck [Q67] | nicht gefunden | nicht gefunden |
| **Anno 1800** | Taste B öffnet das Menü. Eigene Tasten für Straße, Wohnhaus und Lagerhaus [Q45] | Raster | Komma und Punkt [Q45] | Blaupause mit V, kostenlos und später auf einmal gebaut [Q45, Q62] |
| **Anno 117** | Taste C kopiert [Q47] | Raster mit Vierteln, rastet an naher Straße und dreht sich dorthin [Q32] | Komma und Punkt, 45 Grad inklusive [Q46] | Straßen beginnen immer schräg und enden gerade, weil Raten unzuverlässig war [Q32] |
| **Planet Zoo** | Verdoppeln mit Strg+D, mehrere Teile auswählen [Q48] | Winkel, Oberfläche und Raster einzeln schaltbar [Q48] | Z um 90 Grad, X für freies Drehen [Q48] | nicht gefunden |
| **Planet Zoo 2, Wege** | vier Arten: Linie, Kurve, Zeichnen, Stempel [Q71] | Winkel in 11,25 oder 90 Grad [Q71] | | Punkte bleiben nach dem Bauen ziehbar [Q71] |
| **Planet Coaster 2** | Verdoppeln mit Strg+D [Q49] | Winkel, per Schalter [Q49] | Z [Q49] | Wege: Linie, Raster, freies Zeichnen [Q49] |
| **Transport Fever 2** | nicht gefunden | C schaltet es aus [Q50] | nicht gefunden | nicht gefunden |
| **Transport Fever 3** | Menü mit Vorgaben für Länge und Gleise [Q4] | an Gleis, Straße und Küste. Umschalt verkleinert den Bereich [Q4, Q15] | Tasten M und N, mit Umschalt feiner. Umschalt und Ziehen dreht frei [Q4] | Straße 2. Auf Wunsch Entwurf, der bis zur Bestätigung verschiebbar bleibt [Q15] |
| **Workers & Resources** | nicht gefunden | Raster mit F1 [Q35] | R oder Mausrad, Strg für feinere Schritte. Spieler nennen 3 Grad oder rund 128 Stufen je Umdrehung [Q35] | nicht gefunden |
| **Factorio** | Kopieren, Ausschneiden, Einfügen [Q33] | Raster | R [Q29] | 1. Ziehen setzt Reihen [Q3] |
| **Satisfactory** | Q für das Menü, Leertaste zum Suchen, mittlere Maustaste nimmt ein gebautes Teil auf [Q53] | Strg zeigt Hilfslinien [Q7, Q53] | Mausrad, 45 oder 90 Grad, mit Strg 10 Grad [Q7] | 1. Ziehen setzt bis zu zehn auf einmal [Q7] |
| **Manor Lords** | nicht gefunden | nicht gefunden | bei Grundstücken nach dem Setzen der Ecken [Q38] | Grundstücke 4 Punkte plus Bestätigung [Q38] |
| **Two Point Museum** | nicht gefunden | Raster, Tab schaltet auf frei [Q51] | Z und X [Q51] | nicht gefunden |

### An der Maus, ändern, verschieben, abreißen, rückgängig

| Spiel | An der Maus und in der Vorschau | Ändern | Verschieben | Abreißen | Rückgängig |
|---|---|---|---|---|---|
| **Cities: Skylines 2** | Länge an der Straße, Preis an der Maus, Zeichen an betroffenen Gebäuden [Q2] | über die Straße fahren ersetzt den Typ [Q1] | ja. An dieselbe Stelle seit 1.2.5f1 kostenlos [Q2] | Bagger, seit 1.1.5f1 auch für Nebengebäude [Q2] | nicht gefunden, Spieler vermissen es [Q30] |
| **Cities: Skylines 1** | Zahlen per Mod [Q67] | per Mod | Mod „Move It“ mit über 26.000 Bewertungen (R04, Abschnitt 10) | nicht gefunden | per Mod [Q67] |
| **Anno 1800** | nicht gefunden | U wertet auf, Umschalt+U alles [Q45] | M, auch mehrere zugleich [Q45, Q62] | D [Q45] | nicht gefunden |
| **Anno 117** | Verbindung zur Straße als eigenes Stück [Q32] | nicht gefunden | G, kostenlos [Q46, Q47] | X [Q47] | nicht gefunden |
| **Planet Zoo** | nicht gefunden | in der Gruppe [Q48] | M grob, X genau [Q48] | Entf [Q48] | **Strg+Z und Strg+Y** [Q48] |
| **Planet Coaster 2** | nicht gefunden | Teilstücke von Wegen löschbar [Q49] | M und X [Q49] | Entf [Q49] | **Strg+Z und Strg+Y** [Q49] |
| **Transport Fever 3** | Preis samt Abriss, Einzugsgebiet, gelbe Gebäude [Q4]. Beim Bagger Erstattung und Warnung [Q25] | Umbaumodus mit Modulen [Q4] | nicht gefunden | Rückfrage bei Stationen und Depots, Ziehen räumt Flächen ohne Rückfrage [Q5] | keine Taste gefunden [Q25] |
| **Workers & Resources** | nicht gefunden | Spieler: Ausbau einer Straße lässt sich nach Beginn nicht zurücknehmen [Q69] | nicht gefunden | mit eigenem Abrissbüro und Arbeitern [Q69] | nicht gefunden |
| **Factorio** | Vorschau ändert sich mit den Werten [Q17] | Drüberbauen wertet auf, Inhalt bleibt [Q33] | ausschneiden und einfügen [Q33] | auch als Fläche | **ja, mit Wiederherstellen und Anzeige** [Q29] |
| **Satisfactory** | drei Farben: frei, Hinweis, unmöglich [Q7] | Umwandeln am Ort über Varianten | nur vor dem Setzen: festhalten, dann in 1 m oder 0,5 m rücken [Q7] | eine Sekunde halten, volle Erstattung, bis 50 auf einmal [Q7] | nicht gefunden |
| **Manor Lords** | Zeichen für Hof und Anbau [Q38] | nicht gefunden | nicht für alle, Grundstücke gar nicht [Q54] | laut Ratgebern volle Erstattung [Q54] | nicht gefunden |
| **Two Point Museum** | nicht gefunden | nicht gefunden | Fachpresse, 2024: Wände in der Gruppe verschieben ging nicht [Q70] | Spieler löschten beim Klick auf eine Tür das ganze Museum. Danach kam eine doppelte Rückfrage [Q52] | Spieler wünschen es [Q52] |

**Was auffällt**

- **Für die meisten Aufbauspiele war kein Rückgängig zu finden.** Ersatz sind Mods, Erstattungen und Rückfragen. Vorbilder sind Factorio und Planet Zoo.
- **Two Point Museum zeigt, warum Besitz sichtbar sein muss.** Wer auf die Tür klickte, traf das Gebäude. Das Studio behob zweierlei: Türen wählen nicht mehr das Gebäude aus, und der Verkauf fragt zweimal nach [Q52]. Für PORTSIM reicht: deutlich hervorheben, was getroffen wird, und Rückgängig.
- **Verschieben kostet in Anno 117 nichts** [Q46]. Das lädt zum Verbessern ein.
- **Tasten nicht doppelt belegen.** Spieler zu Workers & Resources: Der Rechtsklick ebnete das Gelände ein und brach zugleich ab [Q35a].

💬 **Ablauf für PORTSIM:**

| Schritt | Verhalten |
|---|---|
| Auswählen | Knopf unten, Karte. Oder Pipette über einem vorhandenen Bauwerk |
| Vorschau | hängt sofort am Zeiger, auch vor dem ersten Klick |
| Einrasten | an, Taste gedrückt halten setzt es aus |
| Drehen | übernimmt die Kante, an der es einrastet. Sonst Taste in 15-Grad-Schritten, mit Umschalt 1 Grad |
| Setzen | Kran, Tor, Gebäude 1 Klick. Straße und Kaimauer 2, weitere Ecken je 1. Fläche 3 |
| Danach | Werkzeug bleibt mit denselben Einstellungen. Rechtsklick legt es weg |
| Ändern | Klick wählt aus. Ecken und Kanten werden ziehbar, das Fenster zeigt Art und Größe |
| Verschieben | Taste, dann läuft alles wie beim Setzen. Rechtsklick stellt es zurück an den alten Platz |
| Abreißen | Entf bei Auswahl oder Abrisswerkzeug. Vorher rot, was verschwindet |
| Rückgängig | Strg+Z und Strg+Y, mit kurzer Zeile: „Rückgängig: Lager 2 verschoben“ |

## 7. Nachbarn und Besitz

| Was entsteht mit | Gehört wem | Einzeln entfernbar? | Quelle |
|---|---|---|---|
| Module einer Station (Transport Fever 3) | der Station | ja, aber nur im Umbaumodus | [Q4] |
| Nebengebäude (Cities: Skylines 2) | dem Hauptgebäude | seit 1.1.5f1 | [Q2] |
| Zäune, Bäume, Beläge am Gebäude (Cities: Skylines 2) | dem Gebäude | nur per Mod, manches wächst nach | [Q6] |
| Trampelpfade (Foundation) | niemandem | nein, verschwinden bei Nichtgebrauch langsam | [Q11] |
| Drähte zwischen Masten (Factorio) | beiden Masten, gespeichert | ja, und Rückgängig stellt sie her | [Q3, Q29] |

**Was sich bei Nachbarn ändert**

- *Üblich:* die getroffene Straße wird geteilt, Gelände passt sich an, Bäume weichen.
- *Umstritten:* Häuser verschwinden beim Verbreitern [Q5]. Es ist vertretbar, weil sie in diesen Spielen nicht dem Spieler gehören (Ableitung).
- *In keiner Quelle als gewollt beschrieben:* dass ein eigenes Bauwerk des Spielers anderswo auf der Karte seine Form ändert. Wo so etwas vorkam, steht es als Fehler in den Patchnotizen, etwa die zurückgesetzten Beläge [Q2].

💬 **Für den Code:** Jedes erzeugte Teil trägt die Nummer seines Besitzers. Die Prüfung aus BAUEN, Abschnitt 8 vergleicht dann nicht nur Bauwerke, sondern findet auch Teile ohne Besitzer. Erlaubt sind null.

## 8. Ablehnen oder bauen lassen?

| Spiel | Weg | Wirkung |
|---|---|---|
| Satisfactory | Überschneidung von Deko und Bändern erlaubt, mit Hinweis | mehr Freiheit war das erklärte Ziel [Q8] |
| Factorio | Spieler wählt selbst, wie stark gebaut wird [Q13] | Hindernisse werden sichtbar zum Abriss vorgemerkt |
| Cities: Skylines 2 | viele Regeln beim Setzen, fehlender Anschluss wird danach als Zeichen gezeigt [Q63] | Bei „Overlapping items“ rät das Wiki nur, die Lage anzupassen [Q63]. Die Mod „Anarchy“ schaltet 18 Prüfungen ab [Q23] |
| Workers & Resources | lehnt Steigungen ab | Spieler umgehen es mit vielen kurzen Stücken [Q22] |
| Two Point Museum | Gebäude ließ sich nicht fertigstellen, solange ein Gegenstand ungültig war | War zeitweise fehlerhaft, der Grund konnte herumliegender Müll sein [Q52] |

**Muster:** Körperliche Unmöglichkeit lehnen alle ab. Fehlenden Anschluss zeigen die meisten erst danach. Ärger entsteht dazwischen, wenn ein Spiel etwas ablehnt, das der Spieler als möglich ansieht, und den Grund nicht nennt.

💬 **Prüffrage für jede neue Ablehnung:** Könnte der Spieler die Stelle anschauen und selbst sehen, dass es nicht geht? Wenn nein, wird daraus ein Hinweis.

| Leons Fälle | Stufe |
|---|---|
| Zwei Krane dichter, als Schiffe nebeneinander liegen können | mit Hinweis |
| Kran überschneidet Kran | unmöglich |
| Kreuzung dicht an der nächsten | frei, die Form passt sich an (R22) |
| Lager ohne Straße | mit Hinweis |
| Lager überdeckt eine Straße | unmöglich, Straße umrandet |
| Kaimauer an Land ohne Wasser davor | mit Hinweis: „Hier kommt kein Schiff hin.“ Wer später baggert, hat sie schon |
| Mauer zu flach für das Schiff | mit Hinweis |

## 9. Hilfslinien im Vergleich

| Spiel oder Programm | Wie viele, wann | Abschalten |
|---|---|---|
| Cities: Skylines 2 | ein Schalter für Hilfslinien unter sechs, ab Werk an. Eine Höchstzahl ist nicht genannt [Q1] | je Art einzeln |
| Transport Fever 3 | 45 und 90 Grad, nur beim Verlängern einer Straße [Q15] | Umschalt |
| Satisfactory | nur solange Strg gedrückt ist [Q53] | loslassen |
| Precision Engineering, Mod | nur solange Alt gedrückt ist [Q67] | loslassen |
| AutoCAD | nur beim Überfahren, bis sieben Bezugspunkte [Q28] | je Art |

- **Ab wann stören sie?** Eine gemessene Zahl gibt es nicht. Die Klagen richten sich gegen drei Dinge: Der Fang zieht an die falsche Stelle, kleinste Abweichungen bleiben unbemerkt, und das Umschalten kostet Handgriffe [Q27, Q68].
- **Unsichtbar schief ist schlimmer als frei schief.** Spieler zu Cities: Skylines 2: Das Raster war minimal verschoben, obwohl 90 Grad angezeigt wurden [Q68]. 💬 Deshalb: Eingerastet ist genau eingerastet, und die Anzeige sagt nur dann „90°“, wenn es stimmt. Sonst „89,6°“.
- **Forschung:** Einrasten verhindert, etwas knapp neben die Linie zu setzen, deshalb braucht es einen Weg, es auszuschalten [Q72].

💬 **Leons Wunsch „bis zur Flucht mit dem Anfang“:**

```text
   Anfang o------------------+
          :                  |
          :                  |   Straße läuft zurück
          :                  |
          o- - - - - - - - - +
          ^ Punkt rastet ein, gestrichelt nur diese eine Linie
            an der Maus: „62 m · in Flucht mit dem Anfang“
```

Der eigene Anfangspunkt und die letzte Ecke sind immer Bezugspunkte. Sie haben Vorrang vor fremden Bauwerken.

## 10. Bauwerke an der Uferkante

| Spiel | So geht es | Wo es hakt |
|---|---|---|
| Cities: Skylines 2, Kaimauern | erkennen kleinste Höhenunterschiede, setzen eine Wand auf die niedrige Seite und drücken dort das Gelände nach unten. Einrasten am Ufer ab Werk an, hält feste Höhe über Wasser [Q55] | für Stufen übereinander mindestens 10 m Höhenunterschied [Q55]. Spieler: Mauern schneiden Löcher in Hänge und verformen das Naturufer im flachen Wasser. Gewünscht wird Abtragen *und* Auffüllen [Q56] |
| Cities: Skylines 2, Hafen | Tor zuerst, Größe danach nicht mehr änderbar, Module bis 1 km ([R20](R20-oberflaeche-zonen-texte.md), Abschnitt 13) | wer falsch wählt, baut neu |
| Transport Fever 3 | drei Teile: Anleger im tiefen Wasser, Gebäude über Land und Wasser, Zufahrt auf festem Land. Rastet an der Küste ein, Gelände passt sich an [Q4] | keine freie Kaimauer |
| Workers & Resources | Häfen stehen quer zum Ufer und halten Wasser davor frei | Spieler: passt an die meisten Flüsse nicht, man gräbt sie in die Böschung [Q57] |
| Anno 117 | Raster | Spieler: Nach dem Drehen passt der Grundriss schlecht an eine gerade Küste [Q32] |

**Ursache bei uns, nachgerechnet (Ableitung).** BAUEN vermutet, dass die Höhenpunkte im Abstand von 10 m zu grob sind. Die Rechnung stützt das:

- Eine Wand ist von der Sohle bis zur Oberkante etwa so hoch wie die Wassertiefe plus 5 m ([R12](R12-wasser-und-hafenbau.md), Kosten der Kaimauer). Bei 15 m Tiefe sind das 20 m.
- Liegt ein Höhenpunkt oben an Land und der nächste auf der Sohle, verbindet das Gelände beide mit einer Schräge: 20 m Höhe auf 10 m Strecke, also rund 63 Grad statt 90.
- Diese Schräge liegt bis zu 10 m vor oder hinter der Mauer, in der Diagonale bis 14 m. Das ist der Sand an der Kaimauer.
- **Feinere Punkte lösen es nicht ganz.** Auch bei 1 m bleibt an einer schrägen Mauer ein Streifen von bis zu 1,4 m und ein Zackenrand. Cities: Skylines 2 hat rund 3,5 m, Teil 1 rund 16 m [Q59], und Spieler sehen in Teil 2 weiter Fehler am Ufer [Q56].
- Ein Gelände aus Höhenpunkten kann keine senkrechte Wand darstellen. Üblich ist ein eigenes Bauteil für die Wand [Q58].

💬 **Lösung für das Baulabor:**

1. **Gelände an der Mauerlinie zerschneiden.** Betroffene Dreiecke werden entlang der Mauer geteilt. Die Landseite bekommt an der Schnittkante die Höhe der Oberkante, die Wasserseite die Höhe der Sohle. Godot bringt Werkzeuge mit, um Vielecke zu schneiden und in Dreiecke zu zerlegen [Q58].
2. **Die Wand ist ein eigenes Bauteil** und reicht von der Oberkante bis 1 m unter die Sohle. Sie verdeckt die Naht.
3. **Streifen dahinter** wird bis zur Oberkante aufgefüllt oder abgetragen und läuft dann in einer Böschung ins natürliche Gelände aus. Die Vorschau zeigt den Rand dieses Streifens. So entsteht das Abtragen und Auffüllen, das Spieler bei Cities: Skylines 2 vermissen.
4. **Enden:** Die Mauer bekommt eine kurze Flügelwand, die schräg ins Ufer läuft. Alternativ schließt sie an eine vorhandene Mauer an, dann ohne Fuge und ohne Flügel.
5. **Ecken:** auf der Wasserseite eine gemeinsame Kante, kein Spalt. An Teil 1 von Cities: Skylines bemängelten Spieler genau diese Lücken (nur Auszug aus Mod-Kommentaren).
6. **Abreißen** fügt das Gelände aus den Höhenpunkten wieder zusammen. Diese werden durch die Mauer also nie überschrieben, sie wirkt nur als Schicht darüber. Damit gilt Regel 9 ohne Sonderfall.

| Härtefall | 💬 Verhalten |
|---|---|
| Mauer quert eine Landzunge zweimal | Land davor wird abgetragen und in der Vorschau markiert, Hinweis mit Menge |
| Mauer liegt ganz im Wasser | erlaubt. Dahinter wird aufgeschüttet, der Streifen ist sichtbar |
| Mauer liegt ganz an Land | erlaubt mit Hinweis, das Gelände davor bleibt |
| spitzer Winkel unter 30 Grad | abgelehnt, Stelle rot. Zahl ist geraten, im Labor prüfen |
| zwei Mauern fast parallel mit schmalem Becken | erlaubt, Meldung am Abschnitt: „Für Schiffe zu schmal“ |
| Naturufer läuft fast parallel zur Mauer | Übergang der Böschung wird lang. Genau diese Szene gehört in die Bilder |

## 11. Baumenü

**Was belegt ist**

- **Breit schlägt tief.** Eine Übersicht mehrerer Studien zu Menüs nennt rund 16 Einträge auf der ersten Ebene und dann zwei bis drei weitere als günstig. Derselbe Verlag riet früher zu 18 bis 24 in Gruppen mit höchstens zehn [Q60]. Es ging um Webseiten, nicht um Spiele.
- **Ordnung zählt mehr als Menge.** 64 nach Funktion gruppierte Einträge waren leichter zu bedienen als dieselbe Menge durcheinander [Q60].
- **Ein Objekt, ein Ort.** Cities: Skylines 2 führte die schmale Kaimauer im Menü für Gelände, die breiten unter Straßen [Q55]. Mit 1.7 wanderten Wege aus dem Geländemenü zu den Straßen [Q2].
- **Suche wird vermisst, wo sie fehlt.** Für Cities: Skylines 2 rüstete eine Mod Suche nach Name, Art und Schlagwort nach [Q61]. Satisfactory hat sie eingebaut [Q53].
- **Varianten gehören ans Werkzeug.** In Satisfactory wechselt Tippen auf E zur nächsten Variante, Halten öffnet ein Rad mit der ganzen Gruppe [Q53]. Das Menü bleibt dadurch klein.

💬 **Vorschlag fürs Baumenü**

| Ebene | Menge | Inhalt |
|---|---|---|
| Knöpfe unten | höchstens 8 | Ufer und Wasser, Krane, Lagerflächen, Straßen, Bahn, Gebäude, Leitungen und Energie, Deko |
| Karten je Knopf | höchstens 12 sichtbar, ohne Scrollen | ein Eintrag je *Art*, nie je Größe |
| Größe und Stufe | am Werkzeug, nicht im Menü | Containerbrücke ist **ein** Eintrag. Reichweite wählt man mit Tasten oder Leiste, an der Maus steht: „Reichweite 60 m · bis 22 Reihen“ (Muster, Zahlen aus R02 nehmen) |
| Suche | ab der ersten Fassung mit mehr als 30 Einträgen | findet auch Alltagswörter und das Englische |
| Zuletzt benutzt | 6 | ganz links, dazu die Pipette |

8 Knöpfe mit je 12 Karten sind 96 Arten (Ableitung). Das reicht weit über das heutige Konzept hinaus. Noch gesperrte Einträge stehen grau mit einem Satz, wie man sie bekommt.

## 12. Hafenspiele

- **Portscape** war am 2026-12-30 nicht erschienen („Coming soon“). Angekündigt sind Straßen und Gleise zum Selberlegen, die Kai, Lager, Tor und Bahn verbinden [Q65].
- **Port Control** ist für 2027 angekündigt, mit Kaimauern, Liegeplätzen, Kranen, Lagern und Straßen [Q66].
- **Beide lassen sich beim Bauen nicht beurteilen.** Auf den gelesenen Seiten steht nichts zu Vorschau, Einrasten oder Rückgängig. Sobald eine Demo da ist, lohnt sich die Tabelle aus Abschnitt 6 dafür.

## 13. Prüfliste für die Beurteilung an Bildern

Für einen Agenten, der weder den Code noch die Absicht kennt. Er bekommt nur die Bilder, diese Liste und zu jeder Szene einen Satz, was der Spieler getan hat.

### So entstehen die Bilder

1. **Vier Bilder je Szene,** gleiche Kamera, gleiche Größe:
   - **A** vorher
   - **B** Vorschau, kurz vor dem letzten Klick, Zeiger im Bild sichtbar
   - **C** direkt nach dem Klick, ohne Maus darüber, Werkzeug abgelegt
   - **D** nach Rückgängig, Werkzeug ebenfalls abgelegt
2. **Alles steht still:** Pause, feste Uhrzeit, Wetter und Wellen aus, keine Fahrzeuge.
3. **Dazu zwei Differenzbilder,** A gegen C und A gegen D, veränderte Bildpunkte grell auf Grau.
4. **Zwei Ausschnitte:** ganzer Hafen von oben, und nah an der Stelle. Fehler weit weg sieht man nur auf dem ersten.
5. **Nullprobe zuerst:** zweimal dasselbe Bild ohne Eingriff. Ist das Differenzbild nicht leer, taugt die Aufnahme nicht.
6. **Zwei eingebaute Fehler:** In mindestens zwei Szenen wird absichtlich etwas verfälscht, etwa eine Straße weit weg verschoben. Findet der Prüfer sie nicht, zählt sein Urteil nicht. Er weiß, dass es solche Szenen gibt, aber nicht welche.

### Die Punkte

Antwort je Punkt nur: **bestanden**, **durchgefallen** (mit Bild und Stelle) oder **nicht erkennbar**. „Nicht erkennbar“ zählt nicht als bestanden.

| Nr. | Frage | Bilder | Durchgefallen, wenn | Regel |
|---|---|---|---|---|
| 1 | Hat sich nur etwas an der Baustelle geändert? | A gegen C, ganzer Hafen | außerhalb des neuen Bauwerks und seiner Anschlussstelle ist etwas eingefärbt | 1 |
| 2 | Gibt es etwas Neues, das nicht in der Vorschau war? | B, C | in C liegt ein Weg, Zaun, Schild oder Strich, der in B fehlt | 2, 4 |
| 3 | Sieht das Ergebnis aus wie die Vorschau? | B, C nah | Lage, Winkel, Länge, Zahl der Reihen oder Form der Kreuzung weichen ab | 4 |
| 4 | Zeigt die Vorschau, was verschwindet? | A, B, C | in C fehlt ein Baum, eine Mauer oder eine Straße, ohne dass B es markiert | 4, 17 |
| 5 | Ist der Anschluss vor dem Klick erkennbar? | B nah | man kann nicht sagen, ob und womit verbunden wird | 5, 12 |
| 6 | Ist er danach ebenso? | C nah | Bild B verspricht Anschluss, C zeigt eine Lücke, oder umgekehrt | 5, 12 |
| 7 | Bleibt eine Straße, die nur vorbeiführt, getrennt? | B, C | sie hat sich mit einer Straße verbunden, auf die der Zeiger nicht zeigt | 5 |
| 8 | Wird etwas Unvollständiges gebaut und gekennzeichnet? | B, C | es wurde nicht gebaut, oder es steht ohne Zeichen da | 6 |
| 9 | Versteht man eine Ablehnung ohne Vorwissen? | B der abgelehnten Szene | Was, wo oder Abhilfe fehlt. Oder es sind zwei Bauwerke mit gleichem Namen genannt | 7 |
| 10 | Sind höchstens zwei Hilfslinien zu sehen? | B | drei oder mehr. Oder eine Linie, an der nichts liegt | 8 |
| 11 | Ist nach dem Bauen alles Hilfsmaterial weg? | C | Linien, Punkte, Umrisse oder Maße sind noch da | 8 |
| 12 | Stellt Rückgängig alles her? | A gegen D | das Differenzbild ist nicht leer | 9 |
| 13 | Trifft der Klick das ganze Bauwerk? | Zusatzbild: Zeiger über einer Gasse, einer Reihe, einer Laterne | es leuchtet nur ein Teil, etwas Fremdes oder nichts | 3, 10 |
| 14 | Hinterlässt Abreißen Reste? | A, C, dann Bild nach Abriss | Böschung, Straßenstummel, Beschriftung oder Schatten bleiben | 9, 11 |
| 15 | Liegt das Innenleben ganz im Umriss? | C nah | Gasse, Container oder Schrift ragt hinaus oder liegt auf einer Straße | Abschnitt 4 |
| 16 | Kommt man in jede Reihe? | C nah | ein Block grenzt an keine Gasse, oder keine Gasse erreicht den Rand | Abschnitt 4 |
| 17 | Bleibt beim Vergrößern alles stehen? | Lager klein, Lager groß | alte Reihen sind verschoben oder gedreht | 21 |
| 18 | Ist die Kaimauer sauber? | C von der Wasserseite, von oben, beide Enden | Sand oder Land vor der Mauer, Loch, Zacken, sichtbare Naht oder Mauer frei in der Luft | Abschnitt 10 |
| 19 | Bleibt Schrift an der Maus im Bild und lesbar? | B am Bildrand | abgeschnitten, unter dem Zeiger oder über der wichtigen Stelle | 16 |
| 20 | Kann man sagen, was der Spieler getan hat? | A und C, *ohne* den Satz zur Szene | der Prüfer rät falsch | alle |

**Punkt 20 zuerst beantworten,** bevor der Satz zur Szene gelesen wird.

### Mindestsatz an Szenen

| Szene | Punkte |
|---|---|
| Schräge Straße links ins Terminal (Leon) | 1 bis 7, 10 bis 12, 20 |
| Straße nah an einer anderen vorbei, ohne Anschluss | 1, 5, 6, 7 |
| Containerlager neben eine Straße (Leon) | 1, 2, 3, 10, 12, 15, 16, 20 |
| Lager mit 30 Grad Drehung an schräger Kante | 3, 13, 15, 16 |
| Lager zu klein gezogen | 9, 19 |
| Lager nachträglich verlängern | 1, 12, 17 |
| Greiferkran an geknickte Mauer (Leon) | 1, 8, 9, 13, 18 |
| Schräge Kaimauer am Naturufer (Leon) | 3, 4, 12, 14, 18 |
| Mittleres von drei Straßenstücken abreißen | 1, 12, 14 |
| Kran, Lager und Straße ohne jeden Anschluss | 6, 8 |
| Zehn Bauwerke bauen, zehnmal Rückgängig | 12 |

**Grenzen:** Bilder zeigen kein Springen beim Ziehen, keine Ruckler und nicht, ob es Spaß macht. 💬 Fürs Springen eignet sich eine Reihe von zehn Vorschaubildern, bei denen der Zeiger je einen Bildpunkt weiterrückt. Durchgefallen, wenn die Vorschau zwischen zwei Lagen hin und her wechselt. Den Spaß beurteilt Leon.

## 14. Fürs Spiel

### Was sofort in BAUEN übernommen werden kann

💬 In dieser Reihenfolge, weil jeder Punkt den nächsten leichter macht:

1. Besitzer für jedes Teil (Regeln 3 und 10).
2. Vorschau und Bau aus derselben Rechnung (Regel 4), Rückgängig über den gespeicherten Zustand davor (Regel 9).
3. Fang mit festem Rang und Abstand zum Loslassen (Regeln 5, 8 und 16).
4. Drei Stufen statt Ablehnung (Regel 6) und die eine Liste der Verbote.
5. Gelände als Schicht über den Höhenpunkten (Abschnitt 10).

### Härtefälle

| Fall | 💬 Verhalten |
|---|---|
| Rückgängig, nachdem Container im Lager stehen | Bauwerk verschwindet nicht einfach mit Ware. Rückfrage: „12 Container sind darin.“ Danach Abriss wie sonst |
| Zwei Spieler: einer nimmt zurück, worauf der andere gebaut hat | Der Schritt wird übersprungen und genannt: „Geht nicht mehr, Lager 3 steht jetzt dort.“ Jeder nimmt nur Eigenes zurück ([R04](R04-vergleichsspiele.md), Abschnitt zum Mehrspieler) |
| Abreißen, während ein Fahrzeug darauf fährt | sofort gesperrt, verschwindet, wenn es frei ist |
| Straße abreißen, an der ein Lager hängt | geht. Das Lager bekommt „kein Anschluss“, seine Einfahrt bleibt |
| Zwei Einfahrten gegenüber derselben Stelle | beide leuchten nicht zugleich, es gewinnt die näher am Zeiger |
| Bauwerk ragt über den Kartenrand | rot, mit Meterangabe |
| Sehr weit herausgezoomt | Fang höchstens 8 m, sonst rastet alles an allem |

### Für Leon zu entscheiden

| Frage | 💬 Empfehlung |
|---|---|
| Kostet Verschieben Geld? | nein, solange nichts darin ist. Es fördert das Umbauen |
| Bekommt man beim Abreißen Geld zurück? | Rückgängig ja, voll. Abreißen später nur einen Teil, Zahl beim Geld festlegen |
| Soll das Spiel sagen „quer wären es 12 mehr“? | ja, als stiller Hinweis im Fenster, nicht an der Maus |
| Teilen sich zwei Lager eine Gasse? | nein, siehe Abschnitt 4 |

## 15. Nicht gefunden, unsicher, Gegenprobe

### Nicht gefunden

- Eine gemessene Zahl, ab wie vielen Hilfslinien Spieler sich gestört fühlen.
- Fangabstände in Pixeln für die genannten Spiele. Nur AutoCAD nennt eine Zahl.
- Eine Taste für Rückgängig in Anno 1800, Anno 117, Transport Fever 2, Workers & Resources, Satisfactory und Manor Lords. Das ist kein Beleg, dass es sie nicht gibt.
- Wie Spiele Gassen in Lagerhöfen berechnen. Keines der Spiele lässt nach den gelesenen Quellen ein Containerlager frei aufziehen, das sich selbst mit Gassen füllt.
- Wie Cities: Skylines 2 das Gelände an Kaimauern technisch schneidet.
- Zahl der Einträge in den Baumenüs von Cities: Skylines 2 und Anno, und eine Studie zu Baumenüs in Spielen.
- Wie Hafenbauten in Transport Fever 2 und Anno 1800 am Ufer genau einrasten.
- Baumodus von Portscape und Port Control (Abschnitt 12).

### Unsicher

- **Cities: Skylines 2** stammt aus einer Kopie des Wikis, das Original ließ sich nicht laden. Der Abschnitt über das Bauen ist dort für Version 1.0 geprüft, Neueres steht in den Patchnotizen.
- **Transport Fever 3:** Die Erstattung (75 %, 60 Sekunden) nennt nur ein Ratgeber. Gemeint sind 75 % des heutigen Preises, nicht des bezahlten.
- **Satisfactory:** Das Wiki widerspricht sich bei Strommasten, mal weich, mal hart. Hier nicht verwendet.
- **Foundation:** Die Beiträge sind von 2019, inzwischen kann sich das geändert haben.
- **Tastenlisten** (Q45 bis Q51) stammen von Ratgeberseiten. Für Anno 117 widersprechen sie sich beim Drehen.
- **Parkhausstudie:** ein Verfahren, zwei Grundrisse, Autos statt Container.
- **Spielerstimmen** sind einzelne Beiträge.

### Selbst entschieden

- Zwei Etappen in einer Datei. Die Nummern der Regeln aus Etappe 1 sind unverändert.
- Foundation und AutoCAD sind dazugenommen, weil sie das beste Gegenbeispiel zu Regel 2 und die einzige Zahl zum Fang liefern.
- Kreuzungen, Breiten und Kurven stehen in R22. Wo beide Dokumente Straßen berühren, gilt R22.

### Gegenprobe

Zehn Aussagen am 2026-12-30 ein zweites Mal in der Quelle geöffnet:

| Nr. | Aussage | Ergebnis |
|---|---|---|
| 1 | Factorio verbindet beim Ziehen nur mit dem letzten Mast, wiederhergestellte Masten behalten ihre Verbindungen [Q3] | stimmt |
| 2 | Factorio: Rückgängig nimmt alles zurück, zeigt es an und fragt bei älteren Handlungen nach [Q29] | stimmt. Ausnahme: Drehen von Hand mit R gehört nicht dazu |
| 3 | Satisfactory trennt seit 0.5 zwischen weich und hart, 1.0 lockerte die Abstände [Q9] | stimmt |
| 4 | Transport Fever 3: Linien für 45 und 90 Grad nur beim Verlängern [Q15] | stimmt für Straßen. Für Gleise nennt die Seite keinen Zeitpunkt |
| 5 | Transport Fever 3 stellt Gelände nach Abriss so weit wie möglich her und reißt beim Verbreitern Stadthäuser ab [Q5] | stimmt |
| 6 | Transport Fever 3: 75 % binnen 60 Sekunden Spielzeit [Q25] | korrigiert: 75 % des aktuellen Neupreises |
| 7 | Cities: Skylines 2: Abriss scheiterte an Überlappung der Übrigen (1.6.2f1), Beläge gehen beim Aufstieg verloren (1.7) [Q2] | stimmt, in der Kopie |
| 8 | Parkhaus 96 × 48 m: 211 gegen 195 Plätze, 15 % zwischen bestem und schlechtestem Netz, 5 bis 10 % durch Sackgassen [Q16] | Zahlen stimmen. Korrigiert: Die Studiengruppe ist in Oxford nur archiviert, und dem zweiten Grundriss fehlen zwei Ecken |
| 9 | Manor Lords: vier Eckpunkte, Anzahl mit Plus und Minus, Zeichen für Anbau [Q38] | stimmt |
| 10 | Anno 117: Raten der Straßenführung war unzuverlässig, Felder füllen auch Teilfelder [Q32] | stimmt. Korrigiert: Die Farbe des Verbindungsstücks steht nicht im Text |

## 16. Quellen

Alle abgerufen am 2026-12-30. **Seite:** selbst geöffnet, teils über ein Werkzeug, das den Text der Seite zusammenfasst. **Kopie:** gelesen über die öffentliche Sammlung [Cities2-MCP](https://github.com/mayor-modder/Cities2-MCP), verlinkt ist das Original. **Auszug:** nur Text aus der Suche.

| Nr. | Quelle | Herausgeber, Jahr | Gelesen |
|---|---|---|---|
| Q1 | [Roads](https://cs2.paradoxwikis.com/index.php?title=Roads&oldid=6497) | Wiki zu Cities: Skylines 2, von Spielern gepflegt. Bauabschnitt zuletzt für Version 1.0 geprüft | Kopie |
| Q2 | Patchnotizen [1.1](https://cs2.paradoxwikis.com/Patch_1.1.X), [1.2](https://cs2.paradoxwikis.com/Patch_1.2.X), [1.6](https://cs2.paradoxwikis.com/Patch_1.6.X), [1.7](https://cs2.paradoxwikis.com/Patch_1.7) | Paradox über das Wiki, 2023 bis 2026 | Kopie, nach Stichworten |
| Q3 | [Friday Facts 362](https://factorio.com/blog/post/fff-362) | Wube, 2020 | Seite |
| Q4 | [Transport Fever 3: Stations and Depots](https://wiki.transportfever3.com/doku.php?id=gamemanual:infrastructure:stationsdepots) | Urban Games, Handbuch, 2026 | Seite |
| Q5 | [Transport Fever 3: Bulldozing](https://wiki.transportfever3.com/doku.php?id=gamemanual:infrastructure:bulldozing) | Urban Games, Handbuch, 2026 | Seite |
| Q6 | Better Bulldozer: [Projektseite](https://github.com/yenyang/Better_Bulldozer), [Beschreibung mit Teilen und Nachwachsen](https://sites.google.com/view/jaylyons/game-hub/cities-skylines-ii/mod-list-1/code-mods/better-bulldozer) | Modder, 2024 bis 2026 | erste Seite, zweite Auszug |
| Q6a | wie Q4, Abschnitt Umbaumodus | | Seite |
| Q7 | [Build Gun](https://satisfactory.wiki.gg/wiki/Build_Gun) | Wiki zu Satisfactory, laufend | Seite |
| Q8 | [Patch 0.5.0.0](https://satisfactory.wiki.gg/wiki/Patch_0.5.0.0) | Coffee Stain über das Wiki, 2021 | Seite |
| Q9 | [Build clearance](https://satisfactory.wiki.gg/wiki/Build_clearance) | Wiki zu Satisfactory, Stand August 2025 | Seite |
| Q10 | [Patch 1.1](https://satisfactory.wiki.gg/wiki/1.1), [Patch 1.1.0.2](https://satisfactory.wiki.gg/wiki/Patch_1.1.0.2) | Coffee Stain über das Wiki, 2025 | erste Auszug, zweite Seite |
| Q11 | [Straßen löschen in Foundation](https://steamcommunity.com/app/690830/discussions/2/1679189548052208992) | Spieler und Moderator, 2019 | Seite |
| Q12 | [PCGamesN](https://www.pcgamesn.com/foundation/roads-desire-paths-city-builders), [PC Gamer](https://www.pcgamer.com/you-dont-have-to-place-roads-in-this-medieval-city-builder-thanks-to-your-citizens-feet) | Fachpresse, 2019 | Auszug |
| Q13 | [Friday Facts 383](https://cf-www.factorio.com/blog/post/fff-383), [Fehlerliste zum Bandziehen](https://forums.factorio.com/119798) | Wube 2023, Forum 2024 | erste Seite, zweite Auszug |
| Q14 | [Dev Blog 3: Infrastructure](https://www.transportfever3.com/news/dev-blog-episode-3-infrastructure/) | Urban Games, 2026 | Seite |
| Q15 | [Transport Fever 3: Streets and Tracks](https://wiki.transportfever3.com/doku.php?id=gamemanual:infrastructure:streetstracks) | Urban Games, Handbuch, 2026 | Seite |
| Q16 | [Optimisation of Car Park Designs](https://miis.maths.ox.ac.uk/726/1/ESGI91-Arup_CaseStudy.pdf) | Studiengruppe ESGI91 mit Arup, 2013, Archiv der Universität Oxford | Seite, Textfassung nach Stichworten |
| Q17 | [Friday Facts 392](https://factorio.com/blog/post/fff-392) | Wube, 2024 | Seite |
| Q18 | wie Q13, erste Quelle | | Seite |
| Q20 | [Wegewerkzeug in Planet Zoo](https://steamcommunity.com/app/703080/discussions/0/3342162929528196258) | Spieler, November und Dezember 2019 | Seite |
| Q21 | [Wege in Planet Zoo 2](https://www.noobfeed.com/articles/planet-zoo-2-path-secrets) | NoobFeed, 2026 | Auszug |
| Q22 | [Straßen am Hang in Workers & Resources](https://steamcommunity.com/app/784150/discussions/0/3047230236596587682) | Spieler, 2021 | Seite |
| Q23 | [Anarchy](https://github.com/yenyang/Anarchy) | Modder, laufend | Seite |
| Q24 | [Zusammenfassung der Fragerunde von Iceflake Studios](https://github.com/mayor-modder/Cities2-MCP/blob/main/cities2-research/reports/2026-05-06-iceflake-studios-reddit-ama.md) | Sammlung eines Modders, Mai 2026 | Seite |
| Q25 | [Erstattung beim Abreißen in Transport Fever 3](https://allthings.how/transport-fever-3-how-the-bulldoze-refund-works-and-when-it-expires/) | All Things How, 2026 | Seite |
| Q26 | [Wege lassen sich nicht anschließen](https://steamcommunity.com/app/703080/discussions/0/5053621389084040488) | Spieler zu Planet Zoo | Seite |
| Q27 | [Einrasten in Cities: Skylines 2](https://steamcommunity.com/app/949230/discussions/0/3951406749566911211) | Spieler, November 2023 | Seite |
| Q28 | AutoCAD: [APERTURE](https://help.autodesk.com/cloudhelp/2022/ENU/AutoCAD-LT/files/GUID-2AA8CF8E-267F-4BD6-80CD-0E7C48B8A9F1.htm), [Drafting Tab](https://help.autodesk.com/cloudhelp/2025/ENU/AutoCAD-LT/files/GUID-33A0F8E8-9981-4111-AD73-128B20D7975C.htm), [Tracking Points, Fassung 2015](https://help.autodesk.com/cloudhelp/2015/ENU/AutoCAD-MAC-Core/files/GUID-665DC37F-8C3E-414A-9369-72A13C0BE07A.htm) | Autodesk, Hilfe | erste und dritte Seite, zweite Auszug |
| Q29 | [Friday Facts 412](https://factorio.com/blog/post/fff-412) | Wube, 2024 | Seite |
| Q30 | [Strg+Z in Cities: Skylines 2](https://steamcommunity.com/app/949230/discussions/0/3877095833474713034), [Gamepressure](https://www.gamepressure.com/newsroom/can-you-use-undo-in-cities-skylines-2-answered/z4627e) | Spieler und Fachpresse, 2023 | erste Seite, zweite Auszug |
| Q32 | [Anno 117: Roads & building in the grid](https://www.anno-union.com/?p=20685) | Ubisoft, 2025 | Seite |
| Q33 | [Friday Facts 255](https://factorio.com/blog/post/fff-255) | Wube, 2018 | Seite |
| Q34 | [Road Tools](https://www.paradoxinteractive.com/games/cities-skylines-ii/features/road-tools) | Colossal Order, 2023 | Seite |
| Q35 | Workers & Resources: [Drehen von Gebäuden](https://steamcommunity.com/app/784150/discussions/0/4338726151303816483), [genau ausrichten](https://steamcommunity.com/app/784150/discussions/0/4415298705124834972) | Spieler, 2024 | Seite |
| Q36 | [Transport Fever 3: Landscaping](https://wiki.transportfever3.com/doku.php?id=gamemanual:infrastructure:landscaping) | Urban Games, Handbuch, 2026 | Seite |
| Q37 | [Patch 1.2.4.0](https://satisfactory.wiki.gg/wiki/Patch_1.2.4.0) | Coffee Stain über das Wiki | Auszug |
| Q38 | [Burgage Plots Guide](https://www.gamerguides.com/manor-lords/guide/basics/buildings/burgage-plots-guide-levels-designs-extensions-and-more) | Gamer Guides, 2024 | Seite |
| Q39 | [Burgage plot](https://wiki.hoodedhorse.com/Manor_Lords/Burgage_plot), [Game8](https://game8.co/games/Manor-Lords/archives/451369) | Wiki des Verlags, Game8 | Auszug |
| Q40 | [Felder in Manor Lords](https://steamcommunity.com/app/1363080/discussions/0/4337608555589823873), [VideoGamer](https://www.videogamer.com/guides/manor-lords-farming) | Spieler und Fachpresse, 2024 | Auszug |
| Q41 | [Industrieflächen in Cities: Skylines 2](https://steamcommunity.com/app/949230/discussions/0/3877096256094220127) | Spieler, 2023 | Seite |
| Q42 | [Parking Lot Roads](https://steamcommunity.com/sharedfiles/filedetails/?id=1285201733), [Parking Lot Snapping](https://steamcommunity.com/sharedfiles/filedetails/?id=2594569657) | Modder zu Cities: Skylines 1 | Auszug |
| Q43 | [Transport Fever 3: Warehouses](https://wiki.transportfever3.com/doku.php?id=gamemanual:infrastructure:warehouses) | Urban Games, Handbuch, 2026 | Seite |
| Q44 | [Park Beyond, Patch 1.4.0](https://media-center.bandainamcoent.eu/games/park-beyond/patch-notes/PB-1.4.0-Patchnotes-steam.pdf) | Bandai Namco | Auszug |
| Q35a | [Rechtsklick und Einebnen in Workers & Resources](https://steamcommunity.com/app/784150/discussions/0/4335357576654943152) | Spieler | Seite |
| Q45 | [Tasten in Anno 1800](https://shacknews.com/article/111231/pc-controls-and-keyboard-shortcuts-in-anno-1800) | Shacknews, 2019 | Seite |
| Q46 | [Drehen in Anno 117](https://www.gamespew.com/2025/11/how-to-rotate-buildings-in-anno-117-pax-romana/) | GameSpew, 2025 | Seite |
| Q47 | [Tasten in Anno 117](https://www.magicgameworld.com/?p=119327) | Magic Game World | Seite |
| Q48 | [Tasten in Planet Zoo](https://magicgameworld.com/?p=42718) | Magic Game World | Seite |
| Q49 | Planet Coaster 2: [Tasten](https://www.magicgameworld.com/planet-coaster-2-pc-keyboard-controls-shortcuts-guide/), [Wege](https://planetcoaster.com/player-guides/building-your-park) | Magic Game World, Frontier | Auszug |
| Q50 | [Tasten in Transport Fever 2](https://www.defkey.com/transport-fever-2-shortcuts) | DefKey | Seite |
| Q51 | [Drehen und Setzen in Two Point Museum](https://gamerblurb.com/articles/how-to-rotate-stuff-in-two-point-museum) | GamerBlurb | Seite |
| Q52 | Two Point Museum: [ganzes Museum gelöscht](https://steamcommunity.com/app/2185060/discussions/0/603024176009246240), [Patchnotizen](https://community.twopointcounty.com/two-point-studios/two-point-museum/forums/15-release-notes/threads/2290-steam-update-1-0-release-notes?page=1) | Spieler und Two Point Studios, März 2025 | Seite |
| Q53 | [Steuerung in Satisfactory](https://satisfactory.wiki.gg/wiki/Controls) | Wiki zu Satisfactory | Seite, letzter Teil nicht gelesen |
| Q54 | [Gebäude verschieben und abreißen in Manor Lords](https://dotesports.com/manor-lords/news/how-to-move-buildings-and-structures-in-manor-lords) und weitere Ratgeber derselben Suche | Fachpresse, 2024 | Auszug |
| Q55 | [Quays and Piers Patch](https://www.paradoxinteractive.com/games/cities-skylines-ii/news/quays-and-piers-patch) | Paradox, 2025 | Seite |
| Q56 | [Kritik an Kaimauern in Cities: Skylines 2](https://forum.paradoxplaza.com/forum/threads/quay-wall-functionality-concerns-suggestions.1855280) | Spieler, Paradox-Forum | Auszug |
| Q57 | [Flussschiffe in Workers & Resources](https://steamcommunity.com/app/784150/discussions/0/2788244087234441417) | Spieler, 2020 | Seite |
| Q58 | Senkrechte Wände im Gelände: [Unigine-Forum](https://developer.unigine.com/forum/topic/1995-solved-suggestions-needed-terrain-height-painting/). Vielecke schneiden: [Godot, Geometry2D](https://docs.godotengine.org/en/stable/classes/class_geometry2d.html) | Unigine, Godot | erste Auszug, zweite Seite |
| Q59 | Auflösung des Geländes: [Teil 2](https://admin-forum.paradoxplaza.com/forum/threads/cities-skylines-2-map-size.1603586/post-29634017), [Teil 1](https://wiki.biligame.com/csl/?curid=693) | Rechnung eines Spielers, Wiki | Auszug |
| Q60 | [Breadth vs. Depth](https://www.humanfactors.com/newsletters/breadth_vs_depth_we_revisit_this_question.asp) | Human Factors International, Übersicht mehrerer Studien | Seite |
| Q61 | [Mod FindStuff](https://www.pcgamesn.com/cities-skylines-2/ui-menu-mod) | PCGamesN, 2024 | Seite |
| Q62 | [Anno 1800, Game Update 17](http://www.anno-union.com/?p=17840) | Ubisoft, 2023. Zur Blaupause weitere Ratgeber | Seite, Kosten der Blaupause Auszug |
| Q63 | [Notifications](https://cs2.paradoxwikis.com/index.php?title=Notifications&oldid=7022) | Wiki zu Cities: Skylines 2 | Kopie |
| Q65 | [Portscape](https://store.steampowered.com/app/5334580/Portscape/) | Steam-Seite | Seite |
| Q66 | [Port Control](https://store.steampowered.com/app/2051160/Port_Control/) | Steam-Seite | Seite |
| Q67 | Mods zu Cities: Skylines 1: [Precision Engineering](https://github.com/Simie/PrecisionEngineering), [Undo It!](https://steamcommunity.com/sharedfiles/filedetails/?id=1890830956) | Modder | erste Seite, zweite Auszug |
| Q68 | [Raster leicht verschoben](https://steamcommunity.com/app/949230/discussions/0/3877095833484298980) | Spieler zu Cities: Skylines 2 | Auszug |
| Q69 | Workers & Resources: [Ausbau zurücknehmen](https://steamcommunity.com/app/784150/discussions/0/597388550651022074), [Abriss](https://hoodedhorse.com/wiki/Workers_Resources_Soviet_Republic/Demolition) | Spieler, Wiki des Verlags | Auszug |
| Q70 | [Two Point Museum angespielt](https://www.pcgamer.com/games/sim/it-turns-out-two-point-museum-is-so-perfect-for-my-sims-decorator-addled-brain-that-i-forgot-it-was-supposed-to-be-a-management-sim) | PC Gamer, Dezember 2024, vor Erscheinen | Auszug |
| Q71 | [Wege in Planet Zoo 2](https://prodigygamers.com/?p=37407) | Prodigy Gamers, 2026, eine Quelle | Seite |
| Q72 | [Snap-and-go](https://www.microsoft.com/en-us/research/?p=154188) | Baudisch und andere, Microsoft Research, 2005 | Auszug |
