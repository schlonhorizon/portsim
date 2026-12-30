# R21 Baumodus: Wie sich Bauen gut anfühlt

**Etappe 1 von 2** · Stand 2026-12-30 · Bearbeitet von Claude · Auftrag: [AUFTRAEGE.md](AUFTRAEGE.md), Regeln: [README](README.md)

Diese Etappe enthält, was das Baulabor zuerst braucht: das Urteil zu den neun Grundregeln, fehlende Regeln, Flächen mit Innenleben und Startwerte zum Programmieren. Vergleich je Spiel, Uferkante, Baumenü und Prüfliste folgen in Etappe 2.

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
- **Ablehnen in drei Stufen statt ja oder nein.** Satisfactory trennt seit 2021 zwischen „überlappt, aber erlaubt“ und „geht nicht“ und zeigt beides in eigener Farbe [Q8, Q9].
- **Abreißen und Rückgängig sind zwei verschiedene Dinge.** Rückgängig stellt genau her, was vorher war. Abreißen kann das nicht versprechen, sobald nebenan weitergebaut wurde.
- **Abreißen muss immer gehen.** In Cities: Skylines 2 ließen sich Gebäude zeitweise nicht entfernen, weil die übrig gebliebenen sich dann leicht überlappt hätten [Q2]. Diese Regel fehlt in BAUEN.
- **Aufgezogene Flächen brauchen eine feste Ausrichtung.** Der Inhalt richtet sich nach der zuerst gezogenen Kante und springt beim Ziehen nicht um. Lange Reihen entlang der langen Seite bringen am meisten [Q16].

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
| **Gegenbeispiel** | Transport Fever 3 reißt Stadthäuser von selbst ab, wenn eine verbreiterte Straße nicht mehr passt [Q5]. Spieler zu Planet Zoo: Beim Austauschen eines Trafos an einem Weg verformte sich der Weg stark und ließ sich nicht mehr in die alte Form bringen [Q20]. Genau das ist Leon passiert |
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
| **Beispiel** | Transport Fever 3 zeigt Linien für 45 und 90 Grad nur, wenn man ein vorhandenes Stück verlängert. Bewegt man die Maus weiter, ist jeder Winkel möglich [Q15]. AutoCAD zeigt eine Hilfslinie erst, wenn der Zeiger über ihren Verlauf fährt, und merkt sich dafür höchstens sieben Punkte [Q28] |
| **Gegenbeispiel** | Cities: Skylines 2 hat Hilfslinien ab Werk an. Das Wiki sagt selbst, sie störten beim Bauen im Raster oft [Q1]. Spieler raten, sie ganz auszuschalten und nur für Kurven zu nutzen. Einer schaltet das Einrasten zwischen erstem und zweitem Klick um [Q27] |
| **Warum geändert** | „Je Richtung“ ist nicht zählbar, denn bei schrägen Kaimauern gibt es beliebig viele Richtungen. Und das Hin- und Herspringen zwischen zwei Linien regelt die Fassung in BAUEN nicht |

💬 **Neue Fassung:** Zu sehen sind höchstens **zwei** Hilfslinien: eine für die Richtung, eine quer dazu für die Länge. Jede läuft nur vom Zeiger bis zu dem Punkt, von dem sie kommt. Sie erscheint, wenn sie einrastet, und verschwindet, wenn nicht. Eine Taste hält alles Einrasten an, solange man sie drückt. Zahlen in Abschnitt 5.

### Regel 9: Abreißen und Rückgängig

| | |
|---|---|
| **Beispiel** | Factorio nennt als Grundsatz, dass Rückgängig *alles* zurücknimmt, was die Handlung getan hat, auch Drähte, Drehungen und überschriebene Einstellungen. Beim Drücken steht kurz da, was zurückgenommen wurde. Liegt die Handlung länger zurück, fragt das Spiel nach und zeigt eine Vorschau [Q29] |
| **Gegenbeispiel** | In den Patchnotizen zu Cities: Skylines 2 von Version 1.0 bis 1.7 kommt „undo“ nicht vor [Q2], Spieler vermissen es seit dem ersten Tag [Q30]. Transport Fever 3 zeigt laut einem Ratgeber ebenfalls keine Taste dafür. Ersatz: Wer binnen 60 Sekunden Spielzeit abreißt, bekommt 75 % zurück [Q25], eine Quelle |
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
| 12 | **Anschluss ist sichtbar, vor und nach dem Bauen.** Auch „kein Anschluss“ | Anno 117 zeigt die Verbindung zwischen Straße und Gebäude mit einem eigenen blauen Stück [Q32]. Gegenbeispiel Planet Zoo 2, siehe Regel 5 |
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

Eine Studie an der Universität Oxford hat das für Parkhäuser mit unregelmäßigem Grundriss untersucht [Q16]:

- Senkrecht zur Fahrgasse parken, in **langen** Gassen, ist am dichtesten.
- Rechteck von 96 × 48 m, Gassen 6 m: Gassen entlang der langen Seite ergeben 211 Plätze, entlang der kurzen 195, also rund 8 % weniger (Ableitung).
- In einem Grundriss mit abgeschnittener Ecke lag das beste von vier Netzen rund 15 % über dem schlechtesten.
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

💬 Alles hier ist Vorschlag. Mit Quelle steht nur, woran sich der Wert anlehnt.

| Was | Startwert | Anhaltspunkt |
|---|---|---|
| Fangabstand | 12 Pixel um den Zeiger, bei 4K das Doppelte. In der Welt höchstens 8 m | AutoCAD: 10 Pixel ab Werk, einstellbar von 1 bis 50, auf großen Bildschirmen mitwachsend [Q28] |
| Loslassen | erst ab 18 Pixeln | gegen das Springen, Regel 16 |
| Winkel | rastet bei 0, 45 und 90 Grad zur letzten Strecke und zur Bezugskante, Fangbereich 3 Grad | Transport Fever 3: 45 und 90 Grad, Fang „wenige Grad“ [Q15] |
| Länge | ganze Meter. Mit Raster 5 m | Cities: Skylines 2 rastet auf 8 m, seine Rasterzelle [Q1] |
| Vorrang beim Einrasten | 1. Endpunkt, 2. Kante oder Mittellinie, 3. Schnittpunkt zweier Hilfslinien, 4. eine Hilfslinie, 5. Winkel und Länge. Es gewinnt die höchste Stufe im Fangabstand, nicht der nächste Treffer | fester Rang verhindert Umspringen |
| Hilfslinien | höchstens zwei sichtbar. Bezugspunkte nur aus dem sichtbaren Bild, höchstens sieben | AutoCAD: höchstens sieben Punkte, ältere Hilfeseite [Q28] |
| Einrasten aus | solange eine Taste gedrückt ist. Dazu ein Schalter je Art | Transport Fever 3: Umschalt [Q15]. Cities: Skylines 2: einzelne Schalter [Q1] |
| Text an der Maus | höchstens drei Zeilen: Maß, Ergebnis, Hindernis. Rechts unten vom Zeiger, weicht am Bildrand aus | Cities: Skylines 2 zeigt die Länge an der Straße. Liegt deren Mitte außerhalb des Bildes, wandert sie zur Maus neben den Preis [Q2] |
| Rückgängig | mindestens 50 Schritte je Spieler | Ein anderes Parkspiel begrenzt auf 30 [Q44]. Factorio fragt nach, wenn die Handlung einige Minuten her ist [Q29] |
| Rechenzeit der Vorschau | unter 8 ms je Bild, sonst halbe Genauigkeit nur beim Zeichnen, nie beim Ergebnis | bei 60 Bildern je Sekunde sind es knapp 17 ms je Bild (Ableitung) |

## 6. Etappe 2

Folgt in dieser Datei: Ablauf je Spiel von der Auswahl bis Rückgängig, Verhalten der Nachbarn, Hilfslinien im Vergleich, Bauwerke an der Uferkante, Baumenü, Hafenspiele, Prüfliste für die Beurteilung an Bildern, Nicht gefunden mit Gegenprobe.

## 7. Quellen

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
| Q16 | [Optimisation of Car Park Designs](https://miis.maths.ox.ac.uk/726/1/ESGI91-Arup_CaseStudy.pdf) | Studiengruppe ESGI91 mit Arup, Archiv der Universität Oxford | Seite, Textfassung nach Stichworten |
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
