# R20 Oberfläche, Zonenwerkzeuge und Texte in anderen Spielen

Stand 2026-12-27, erster Durchgang · Bearbeitet von Claude · Auftrag: [AUFTRAEGE.md](AUFTRAEGE.md), Regeln: [README](README.md)

**Lesehilfe**

- `[Q1]` verweist auf die Quellenliste in Abschnitt 17.
- **Ableitung:** selbst gerechnet oder gezählt, mit Rechenweg.
- **Eine Quelle:** nicht unabhängig bestätigt.
- **Spieler:** Aussage aus einem Forum. Sie zeigt, dass es diese Meinung gibt, nicht wie verbreitet sie ist.
- `💬 Vorschlag:` ist eine Idee fürs Spiel und keine Tatsache.
- Aussagen ohne Quelle und ohne diese Kennzeichnung sind Einordnung und nicht belegt.
- Verglichen wurde mit [OBERFLAECHE.md](../OBERFLAECHE.md) Entwurf 2, [TEXTE.md](../TEXTE.md) Entwurf 3 und [KONZEPT.md](../KONZEPT.md) Entwurf 13.

## 1. Kurzfassung

- **„Oben Informationen, unten Handeln“ ist gut begründet.** Die Entwickler von Victoria 3 nennen die Trennung von Handlung und Information als eine von drei Grundregeln [Q25]. Anno 117 bekam Ärger, als die Grundwaren oben verschwanden [Q20].
- **Die häufigste Klage ist Verschachtelung.** Bei Transport Fever 3, Planet Zoo 2 und Anno 117 geht es immer um dasselbe: Untermenüs in Untermenüs und zu viele Klicks für Einfaches [Q20, Q27, Q28].
- **16 Pixel Schrift bei 2560 × 1440 sind zu klein.** Das wären knapp 15 Pixel sichtbare Höhe. Microsofts Leitlinie für barrierearme Spiele verlangt umgerechnet 24 [Q18]. Mein Vorschlag sind 20 als Standard. „Zu groß“ sind meist Leisten und Fenster, deshalb zwei getrennte Regler.
- **Zonen: Ecken setzen, danach verschieben.** Genau so macht es Cities: Skylines 2 bei Bezirken und Rohstoffflächen [Q4]. Kritisiert wird dort das feste Raster der Bauzonen, weil an Kurven Lücken bleiben [Q13].
- **Der Grund fehlt fast überall.** Zu Transport Fever 3, Planet Zoo 2 und Anno 117 schreiben Tester, dass das Spiel ein Problem meldet, aber nicht erklärt [Q20, Q27, Q28]. Die Spalte „Engpass“ in der Terminalübersicht wäre ein echter Vorsprung.
- **Meilensteine dürfen hinten nicht leer werden.** In Cities: Skylines 2 bringen die Stufen 11 bis 20 laut Wiki nur noch Geld, Punkte und Felder, aber nichts Neues zum Bauen [Q3].
- **KI-Texte fallen durch Wiederholung auf.** Bei Crusader Kings 3 war es im Dezember 2026 vor allem eine Floskel, die ständig wiederkam, dazu kurze, witzelnde Sätze [Q23]. Leons Verbot von Pointen und Stakkato trifft genau das. Es fehlt eine Prüfung über alle Texte hinweg.
- **Eine Offenlegung schützt nicht vor Kritik,** ihr Fehlen macht sie schlimmer [Q23, Q24]. Ein Teil der Spieler lehnt KI-Texte ab, egal wie gut sie sind.
- **Hafenfunk:** Der Chirper nervt, wenn er nichts Neues sagt und sich von selbst aufdrängt. Gelobt wird er als Frühwarnung [Q30]. Leons Regel „nur Dinge, die etwas nützen“ ist richtig.
- **Größte Lücken:** Zahl der dauernd sichtbaren Werte, genaue Schriftgrößen in den großen Spielen, deutsche Originaltexte aus Anno und Cities: Skylines. Abschnitt 16.

## 2. Vorhandene Vorschläge geprüft

| Aussage in unseren Dokumenten | Ergebnis |
|---|---|
| Oben Informationen, unten Handeln | **Gestützt.** Gleiche Trennung als Grundregel bei Victoria 3 [Q25] |
| Fließtext rund 16 Pixel bei 2560 × 1440 | **Zu klein.** Siehe Abschnitt 4 |
| Skalierung etwa 70 bis 150 % | **Reicht nach oben nicht.** 150 % von 16 sind 24 Pixel Schriftgröße, sichtbar gut 22. Selbst damit fehlt noch ein Stück zur Leitlinie |
| Farbe steht nie allein | **Wichtig.** 22 der 33 Kartenansichten in Cities: Skylines 2 arbeiten mit Grün und Rot (Ableitung, gezählt in Q1). Rot und Grün verwechseln viele Farbfehlsichtige |
| Gleiche Probleme zusammenfassen | **Gestützt.** Das fehlende Bündeln und Ausblenden rüsten Mods nach [Q14] |
| Erklärungen beim Überfahren, kurz verzögert und festhaltbar | **Gestützt.** Die Verzögerung muss einstellbar sein, das ist der Streitpunkt [Q25] |
| Kartenansichten mit Legende zum Ausblenden | **Gestützt.** Ähnliches gibt es in Cities: Skylines 2 und Transport Fever 3 teilweise, siehe Abschnitt 5 |
| Zonen mit Ecken statt Kästchen | **Gestützt,** siehe Abschnitt 6 |
| Meldung: Worum es geht, steht zuerst | **Üblich.** OpenTTD baut Fahrzeugmeldungen genauso [Q31] |
| Beschreibungen in drei bis sechs vollständigen Sätzen | **Länger als üblich,** aber eine bewusste Entscheidung von Leon. Siehe Abschnitt 8, wie das lesbar bleibt |
| KI-Beteiligung wird auf Steam angegeben | **Richtig und nötig.** Steam verlangt das laut Berichten seit 2024 [Q24] |

## 3. Aufbau: Was steht wo?

| Spiel | Aufbau | Lob | Kritik |
|---|---|---|---|
| Cities: Skylines 2 | Kartenansichten über ein Zeichen oben links [Q1]. Eigene Fenster für Fortschritt, Wirtschaft, Stadtinformationen, Statistik und Verkehr, jedes mit eigener Taste [Q16] | Beim Öffnen eines Baumenüs erscheint die passende Kartenansicht von selbst [Q1] | Leiste war lange nicht verkleinerbar [Q12]. Das neue Studio hat die Oberfläche überarbeitet und die alte als Option behalten [Q6, Q17] |
| Anno 117 | Produktionsketten liegen in Untermenüs bei der Bevölkerungsgruppe, die sie braucht [Q20] | wirkt aufgeräumter als der Vorgänger, für Neulinge zugänglich [Q20] | Demo: Grundwaren fehlen oben, linke Fenster stören, wirkt für Konsolen gemacht [Q20] |
| Anno 1800 | nicht untersucht | in der Kritik an Anno 117 oft als besseres Vorbild genannt [Q20] | Fachpresse 2019: zeigt Wichtiges schlecht [Q33] |
| Transport Fever 3 | Sieben Statistiktabellen, alle sortierbar. Fenster lassen sich anheften [Q26] | Jede Tabelle hat eine Spalte für Probleme und einen Knopf, der die Kamera hinbewegt [Q26] | mehr Untermenüs als Teil 2 [Q27]. Im späten Spiel gehen wichtige Knöpfe zwischen Filtern unter [Q27] |
| Planet Zoo 2 | viele verschachtelte Menüs [Q28] | sehr große Auswahl [Q28] | endloses Scrollen, Bauteile an unerwarteter Stelle, zu viele Klicks [Q28] |
| Workers & Resources | viele einzelne Fenster [Q29] | große Tiefe [Q29] | Für eine Fahrzeugroute wühlt man sich durch mehrere Fenster [Q29] |

**Drei Lehren**

1. **Ort vor Menge.** Kritisiert wird selten, dass es zu viele Werte gibt. Kritisiert wird, dass man sie nicht dort findet, wo man sie braucht.
2. **Eine Mod zeigt, was fehlt.** „UI Overhaul“ für Transport Fever 3 ergänzt Fenster, die sich auf die Titelzeile verkleinern lassen, ein dauerhaft offenes Meldungsprotokoll, Zahlen zum Eintippen neben Schiebereglern, einen zweiten Klick beim Verkaufen und eine Warnung, bevor man eine benutzte Station abreißt [Q27].
3. **Gewohnheit zählt.** Ein Teil der Klagen über Anno 117 kam daher, dass es nicht mehr aussah wie Anno 1800 [Q20]. Wer von Cities: Skylines kommt, sollte bei PORTSIM nicht umlernen müssen.

**Nicht gefunden:** wie viele Werte jeweils dauernd sichtbar sind. Das lässt sich am schnellsten an eigenen Bildschirmfotos zählen.

### 💬 Vorschlag: Aufbau

- **Übersichten und Verträge nach unten,** wie im Entwurf. Dazu eine Taste je Übersicht.
- **Höchstens zwei Ebenen:** Knopf unten, dann die Liste. Alles Weitere steht im Fenster des Objekts. Wer einen dritten Klick braucht, hat einen Fehler im Aufbau gefunden.
- **Zwei Fenster anheften erlauben.** Im Entwurf gibt es nur „das eine offene Fenster“. Zum Vergleichen von zwei Terminals ist das zu wenig.
- **Baumenü öffnet die passende Kartenansicht:** Kaimauer zeigt Wassertiefe, Tor zeigt Lkw-Verkehr. Abschaltbar.
- **Dasselbe Bauteil darf an zwei Stellen stehen,** z. B. der Mobilkran unter „Kräne“ und unter „Schüttgut“. Dazu eine Suche.
- **Abreißen mit Folgen anzeigen:** „Kran 3 abreißen? Schiff Nordlicht wird gerade entladen.“

## 4. Größe und Dichte

**Was die Leitlinie verlangt** [Q18]. Gemessen wird die sichtbare Höhe von der Oberkante eines „h“ bis zur Unterkante eines „g“, nicht die eingestellte Schriftgröße.

| Bildschirm | Mindesthöhe am PC | Entspricht etwa Schriftgröße (Ableitung) |
|---|---|---|
| 1920 × 1080 | 18 Pixel | 19 |
| 2560 × 1440 | 24 Pixel (Ableitung, linear) | 26 |
| 3840 × 2160 | 36 Pixel | 39 |

- **Rechenweg:** 18 von 1080 sind 1,67 % der Bildschirmhöhe. Bei der freien Schrift Liberation Sans ist die sichtbare Höhe 0,93-mal die Schriftgröße (selbst gemessen).
- **Unser Entwurf:** 16 Pixel Schriftgröße bei 1440 ergeben 15 Pixel sichtbare Höhe, also gut 60 % des Mindestwerts. Bei 1080 wären es 12 Pixel Schriftgröße.
- Außerdem verlangt die Leitlinie: Text lässt sich auf das Doppelte des Mindestwerts vergrößern, ohne dass etwas verloren geht. Zeilen haben höchstens 80 Zeichen und anderthalbfachen Abstand.
- **Einordnung:** Das ist eine Empfehlung für Barrierefreiheit und keine Pflicht. Factorio nennt in seinen offenen Dateien 14 für normalen Text, 12 für kleinen und 18 für Überschriften, vermutlich bei 100 % Skalierung [Q19]. Auch Factorio läge damit unter dem Wert der Leitlinie.

**Was Spieler stört:** beides.

| Klage | Beispiel |
|---|---|
| zu groß | Cities: Skylines 1 bei 1440p [Q12]. Teil 2: Text ließ sich vergrößern, die Oberfläche aber nicht verkleinern [Q12] |
| zu klein | Cities: Skylines 1 beim Erscheinen [Q12], Crusader Kings 3 mit einer viel genutzten Mod für größere Schrift [Q25] |
| unscharf | Cities: Skylines 1 bei anderen Auflösungen. Als Gegenbeispiel nennt ein Spieler Factorio, das die Schrift in der Zielgröße neu zeichnet [Q12] |

**Wie Cities: Skylines 2 es gelöst hat:** Erst gab es nur einen Regler für Text. Seit Version 1.5.7f1 vom April 2026 gibt es zusätzlich einen für die Leiste samt Knöpfen und einen für die Durchsichtigkeit [Q6, Q10]. Das kam rund zweieinhalb Jahre nach dem Erscheinen. Große Schrift führte dort immer wieder zu Fehlern, z. B. wurde bei 140 % das Begrüßungsfenster in manchen Sprachen abgeschnitten [Q6].

### 💬 Vorschlag: Größe

| | 1080p | 1440p | 4K |
|---|---|---|---|
| Fließtext, Schriftgröße | 15 | **20** | 30 |
| Tabellen und Nebenangaben | 13 bis 14 | 18 | 27 |
| Kleinstes, das vorkommt | 12 | 16 | 24 |

- **Drei Regler:** Text 80 bis 200 %, Leisten und Knöpfe 70 bis 150 %, Durchsichtigkeit der Fenster. So bleibt der Text lesbar, wenn Leon die Leisten kleiner haben will.
- **Warum nicht gleich 26:** Der Bildschirm soll viel zeigen, und Leon fand GRIDMASTER eher zu groß. 20 ist ein Mittelwert, den er am eigenen Monitor prüfen muss. Wer die Leitlinie einhalten will, stellt 130 % ein.
- **Prüfregel:** Jedes Fenster wird bei 1080p mit 100 % und bei 1440p mit 200 % Text angesehen.
- **Schrift in Zielgröße zeichnen,** nie ein fertiges Bild vergrößern.
- **Lesetexte auf 60 bis 75 Zeichen je Zeile begrenzen,** egal wie breit das Fenster ist.

## 5. Kartenansichten

| | Cities: Skylines 2 | Transport Fever 3 |
|---|---|---|
| Anzahl | 33 [Q1] | 10 [Q26] |
| Themen | Dienste, Netze, Zonen, Wirtschaft, Bevölkerung, Umwelt [Q1] | Gelände, Städte, Tempolimits, Verkehr, Passagiere und Fracht je als Menge und Zufriedenheit, Lärm, Verschmutzung [Q26] |
| Farben | meist Grün bis Rot. Verschmutzung in Blau bis Rot, Bodenschätze in eigenen Farben [Q1] | Zustand Grün bis Rot. Mengen über die Kräftigkeit einer Farbe [Q26] |
| Zusatz | Seitenfenster mit Summen und Verlauf, einzelne Schichten zuschaltbar [Q1] | Zahlen direkt an der Strecke, Auswahl je Frachtart [Q26] |

**Was sich bewährt hat**

- **Menge und Zustand trennen.** Transport Fever 3 zeigt einmal, wo viel Fracht fährt, und in einer zweiten Ansicht, wo sie zu lange braucht [Q26]. Eine Ansicht, die beides mischt, versteht niemand.
- **Zahlen in die Karte schreiben,** wo sie gebraucht werden, statt nur einzufärben [Q26].
- **Die übrige Welt zurücknehmen.** Cities: Skylines 2 hat nachträglich eine zweite Hintergrundfarbe eingeführt, weil Straßen auf dem Gelände verschwanden [Q6].

**Was schiefging**

- Wind und Strömung nutzten beide Pfeile auf dem Wasser. Man konnte sie nicht auseinanderhalten, jetzt schließen sie sich aus [Q6]. Bei PORTSIM droht dasselbe mit Strömung, Fahrrinne und Wind.
- Kreisdiagramme wurden durch liegende Balken ersetzt, damit die Legende Platz hat [Q6].
- Rot im Güterterminal heißt, dass das eigene Lager unter dem Zielwert liegt, nicht dass der Stadt etwas fehlt. Die Entwickler mussten das eigens erklären [Q11].

### 💬 Vorschlag: Kartenansichten

**Mit acht anfangen,** jede beantwortet eine Frage:

| Ansicht | Frage | Darstellung |
|---|---|---|
| Kaibelegung | Wo ist Platz, wo wird es eng? | Balken entlang der Kaikante mit Uhrzeiten |
| Verkehr | Wo staut es sich? | Straße gefärbt, dazu Wartezeit als Zahl |
| Lager | Wie voll ist es? | Füllstand je Teilfläche mit Prozentzahl |
| Weg der Ladung | Wohin geht das alles? | Linien nach Weiterreise: Lkw, Bahn, Schiff |
| Kranzeit | Wer wartet auf wen? | Zeichen am Kran: arbeitet, wartet auf Fahrzeug, wartet auf Schiff |
| Wassertiefe | Welches Schiff passt wohin? | Blaustufen, Tiefe als Zahl |
| Bahn | Wo ist ein Gleis frei? | frei, belegt, reserviert |
| Abnutzung | Was muss erneuert werden? | gut, abgenutzt, dringend |

- **Zwei Farbfamilien, nie gemischt.** Zustand in Blau, Gelb und Rot, immer mit Zeichen. Menge in Stufen einer einzigen Farbe. Blau statt Grün, damit es auch bei Rot-Grün-Schwäche funktioniert.
- **Die Legende sagt, was die Farbe bedeutet,** und zwar als Satz: „Rot: Lkw warten länger als 20 Minuten“.
- **Klick auf einen Eintrag der Legende** blendet alles andere aus.

## 6. Zonen und Flächen

| Spiel | Verfahren | Nachträglich ändern | Urteil |
|---|---|---|---|
| Cities: Skylines 2, Bauzonen | Kästchen entlang der Straße. Füllen, Rechteck, einzeln malen [Q4, Q8] | rechte Maustaste nimmt mit demselben Werkzeug weg [Q4] | schnell, aber an Kurven und schrägen Straßen bleiben Lücken [Q13] |
| Cities: Skylines 2, Bezirke | Ecken setzen, Fläche schließen [Q4] | Ecken verschieben, neue auf der Kante hinzufügen [Q4] | laut Wiki schneller und genauer als in Teil 1 [Q4] |
| Cities: Skylines 2, Rohstoffflächen | Hauptgebäude setzen, dann Ecken der Fläche in einem begrenzten Umkreis [Q4] | Ecken verschieben, auch über das Gebäude [Q4] | nächstes Vorbild für Terminal und Werft |
| Cities: Skylines 2, Hafen | Torgebäude setzen, alle Teile innerhalb von 1 km davon [Q11] | Größe des Tors lässt sich nicht ändern [Q11] | gutes Baukastenprinzip, aber starr am Tor |
| Anno 117 | Raster mit vier Unterfeldern je Feld, dadurch auch 45 Grad [Q21] | Gebäude drehen | Schräges Bauen braucht im Schnitt etwas mehr Platz [Q21]. Spieler waren vom Nutzen enttäuscht [Q21] |

**Was daraus folgt**

- **Zwei Werkzeuge für zwei Aufgaben.** Das Raster ist beliebt, weil es schnell geht. Die Ecken sind beliebt, weil sie genau sind. Leons Lösung mit beidem ist richtig.
- **Spieler wollten mehr Kontrolle über den Rand.** Zuerst gab es Mods, mit denen man Bauzonen je Straßenseite abschaltet [Q14]. Mit Version 1.5.6f1 hat das Studio die Funktion übernommen und solche Mods als Anregung genannt [Q6, Q10].
- **Das Raster selbst stört manche.** Inzwischen kann man Farbe und Durchsichtigkeit der Kästchen einstellen [Q6].
- **Der Haken an schrägen Flächen** ist, was hineinkommt. Freie Ecken sind leicht. Rechteckige Stellplätze in einer schiefen Fläche lassen immer Reste.

### 💬 Vorschlag: Zonen ziehen

1. **Ziehen als Rechteck an der Kaikante** ist der schnelle Normalfall: ein Klick auf die Kante, Länge ziehen, Tiefe ziehen. Das Rechteck steht von selbst parallel zum Kai, auch wenn der schräg liegt.
2. **Ecken** für alles andere. Doppelklick oder Klick auf die erste Ecke schließt die Fläche.
3. **Danach bearbeiten:** Ecke ziehen, Kante ziehen, auf die Kante klicken für eine neue Ecke, Taste halten zum Ausschneiden.
4. **Pinsel nur innerhalb eines Terminals,** um einzelne Stellplätze einer Teilfläche zuzuordnen. Als Werkzeug für die Außengrenze ist er zu ungenau.
5. **Beim Ziehen sofort zeigen, was herauskommt:** „168 Stellplätze, 4 Gassen, 1,3 ha, 6 % Rest“. Die Stellplätze erscheinen als Umriss.
6. **Reste nützlich machen.** Was für einen Stellplatz zu klein ist, wird Randfläche: Schotter, Lichtmast, abgestellte Geräte. Dann sieht eine schräge Zone gewollt aus und nicht fehlerhaft.
7. **Ändern mit Inhalt:** Stehen auf dem weggeschnittenen Stück Container, wird es gesperrt und läuft erst leer.

## 7. Fehlersuche: das Warum zeigen

| Spiel | Was es zeigt | Was fehlt |
|---|---|---|
| Cities: Skylines 2 | Zeichen über dem Gebäude in sieben Stufen von „abgeschaltet“ bis „schwerster Fehler“. Kurzer Titel und ein erklärender Satz [Q2] | Die meisten Sätze beschreiben das Problem, wenige nennen einen Ausweg. Beispiel mit Ausweg: Bei fehlenden Fahrzeugen rät das Spiel zu mehr Depots [Q2] |
| Factorio | eigenes Zeichen je Ursache, z. B. kein Strom, kein Brennstoff, kein Weg, Ziel voll, kein Lagerplatz [Q19] | nicht untersucht |
| Transport Fever 3 | Spalte „Probleme“ in jeder Tabelle, Sprung zum Ort [Q26] | Eine Vorschau schreibt, das Spiel erkläre Staus und ihre Behebung schlecht [Q27] |
| Planet Zoo 2 | Meldungen | Sie machen das Problem laut einem Test nicht immer klar [Q28]. Ein Spieler nennt sie irreführend [Q28] |
| Anno 117 | Berater verweist auf ein Menü | In einem Test war dieses Menü manchmal leer [Q20] |
| Victoria 3 | zeigt die erwartete Folge, **bevor** man zustimmt, mit aufklappbarer Rechnung [Q25] | überschüttet laut einem Spieler bei jeder Mausbewegung mit Tooltips [Q25] |

**Beispiel für einen versteckten Grund.** Im Hafen von Cities: Skylines 2 halbiert eine Straße, die am Tor vorbeiführt, die Leistung des ganzen Hafens [Q11]. Eine zusätzliche Straße sieht aber wie eine Verbesserung aus. Solche Regeln muss das Spiel an Ort und Stelle sagen, sonst sucht man stundenlang.

**Zu viele Zeichen sind auch ein Fehler.** Für Cities: Skylines 2 gibt es Mods, die Zeichen über Gebäuden abschalten oder alle Meldungen in einer Liste sammeln [Q14]. Das Studio selbst lässt manche Warnungen inzwischen später erscheinen [Q6].

### 💬 Vorschlag: Ursache in drei Schritten

Jedes stehende Ding beantwortet drei Fragen, immer in dieser Reihenfolge:

| Frage | Beispiel |
|---|---|
| Worauf wartet es? | Containerbrücke 2 wartet auf ein Fahrzeug |
| Warum kommt es nicht? | 5 von 6 Zugmaschinen stehen am Tor im Stau |
| Was hilft? | Zweite Spur am Tor · Eigener Weg zum Lager |

- **Die Kette ist anklickbar.** Von der Containerbrücke zum Stau, vom Stau zum vordersten Lkw. So findet man die eigentliche Ursache und nicht nur die Folge.
- **„Was hilft“ schlägt vor und baut nicht.** Mehrere Wege nennen, damit die Entscheidung beim Spieler bleibt, wie Leon es für die Einführung festgelegt hat.
- **Vier Stufen statt sieben:** Hinweis, Problem, dringend, Stillstand. Jede mit eigener Form, nicht nur eigener Farbe.
- **Erst melden, wenn es dauert.** Ein kurzer Halt ist kein Problem. Startwert: Meldung ab 15 Spielminuten Wartezeit, zum Ausprobieren.
- **Folge vor dem Ja zeigen,** z. B. beim Vertrag: „Kai 1 wäre dann zu 92 % belegt.“
- **Vertragsverlust** braucht laut Leon eine deutliche und frühe Ankündigung. Er gehört als „dringend“ in die Meldungen und zugleich in die Post.

## 8. Texte: Länge und Bauart

### Gemessen an zwei freien Spielen mit deutscher Fassung

Aus den großen Spielen liegen keine deutschen Texte offen vor. Gemessen wurden deshalb OpenTTD und Widelands. Beide sind von Freiwilligen übersetzt, das Ergebnis ist ein Anhaltspunkt und kein Maßstab.

| Textsorte | Spiel | Anzahl | Üblich (Mittelwert, Median) | Die längsten 10 % ab |
|---|---|---|---|---|
| Knopf | OpenTTD [Q31] | 103 | 10 Zeichen, 1 Wort | 20 Zeichen |
| Fehlermeldung | OpenTTD | 358 | 41 Zeichen, 6 Wörter | 60 Zeichen |
| Nachricht | OpenTTD | 86 | 51 Zeichen, 7 Wörter | 90 Zeichen |
| Tooltip | OpenTTD | 712 | 50 Zeichen, 7 Wörter | 139 Zeichen |
| Erklärung einer Einstellung | OpenTTD | 212 | 100 Zeichen, 13 Wörter | 300 Zeichen |
| Gebäude: Zweck | Widelands [Q32] | 166 | 57 Zeichen, 1 Satz | 121 Zeichen |
| Gebäude: Hinweis | Widelands | 105 | 89 Zeichen, 1 Satz | 185 Zeichen |
| Gebäude: Leistung | Widelands | 205 | 106 Zeichen, 1 Satz | 318 Zeichen |

**Ableitung.** Gezählt mit einem Skript, Platzhalter für Namen und Zahlen als vier Zeichen, Farbbefehle entfernt.

**Unsere Beispiele aus TEXTE.md zum Vergleich**

| Beispiel | Länge | Einordnung |
|---|---|---|
| A Meldung | 62 Zeichen in zwei Zeilen | üblich |
| B Beschreibung Reach Stacker | 598 Zeichen, 6 Sätze, etwa 9 Zeilen | deutlich länger als üblich |
| C Tooltip | 222 Zeichen, 2 Sätze | länger als 90 % der Tooltips in OpenTTD |
| D bis F Post | 354 bis 726 Zeichen | kein Vergleich gefunden |
| G Einführung | 221 bis 305 Zeichen je Seite | kein Vergleich gefunden |
| H Hafenfunk | 121 bis 149 Zeichen | gut zum Mithören, ein bis zwei Sätze |

**Was das heißt.** Leon hat sich für ausgeschriebene Texte entschieden, und das ist ein Teil des Charakters. Die Länge verlangt aber zwei Dinge: Der erste Satz muss allein reichen, und Zahlen dürfen nicht im Fließtext versteckt sein. Beispiel B erfüllt beides schon.

### Muster, die gut funktionieren

- **Name zuerst, dann was los ist.** In OpenTTD beginnen die meisten Meldungen über den Zustand eines Fahrzeugs so: Name, dann „hat sich verirrt“ oder „wird alt“ [Q31]. Unsere Regel „Frachter Nordlicht 6 Stunden verspätet“ ist dasselbe.
- **Beschreibungen in feste Teile zerlegen.** Widelands trennt Zweck, Hinweis und Leistung und stellt eine kleine Geschichte daneben [Q32]. Man liest nur, was man gerade braucht.
- **Rechnungen ins Fenster, nicht in den Tooltip.** Cities: Skylines 2 hat die Aufschlüsselung der Unterhaltskosten aus dem Tooltip in das Objektfenster verlegt [Q6].
- **Nachschlagen statt Vortrag.** Der Berater wurde dort durch ein Lexikon mit Suche ersetzt [Q6]. Ab Version 1.5.7f1 hat es selbst Tooltips [Q6].

**Was OpenTTD schlecht macht:** 56 von 86 Nachrichten enthalten ein Ausrufezeichen (Ableitung). Wenn alles ruft, hört man nichts mehr.

### Platz für andere Sprachen

Der deutsche Text ist in OpenTTD insgesamt rund 17 % länger als der englische. Bei sehr kurzen Beschriftungen ist jede fünfte mindestens anderthalbmal so lang (Ableitung, 1.380 Texte bis 12 Zeichen). PORTSIM hat es leichter, weil Deutsch die erste Fassung ist. Englisch passt dann fast immer.

### Tooltips im Tooltip

Crusader Kings 3 erklärt Begriffe in einem Tooltip durch einen weiteren Tooltip. Das hat Schule gemacht: Victoria 3 baut nach eigener Aussage darauf auf [Q25]. Gestritten wird über das Festhalten:

| Art | So geht es | Klage |
|---|---|---|
| nach Zeit | Tooltip bleibt nach kurzer Wartezeit stehen, Dauer einstellbar. Das ist die Voreinstellung [Q25] | Einem Spieler sind zwei bis drei Sekunden zu lang [Q25] |
| auf Knopfdruck | mittlere Maustaste hält ihn fest [Q25] | muss man wissen |
| nach Mausbewegung | dritte Wahl in Victoria 3, wie genau sie arbeitet, ist nicht beschrieben [Q25] | klappt zu oft ungewollt auf [Q25] |

### 💬 Vorschlag: Texte

- **Tooltip in zwei Stufen.** Sofort: Name und Stand, höchstens 60 Zeichen. Nach einer knappen Sekunde: der erklärende Satz dazu. Wer nur eine Zahl sucht, wird nicht aufgehalten.
- **Eine Taste zum Festhalten** und unterstrichene Fachwörter, die sich erklären. Eine Ebene Verschachtelung reicht: Reach Stacker, Portalkran, Umstapeln.
- **Lexikon** aus denselben Beschreibungen. Jedes Fenster hat ein Fragezeichen, das die passende Seite öffnet.
- **Keine Ausrufezeichen in Meldungen.**

## 9. Woran erkennen Spieler KI-Texte?

| Fall | Was auffiel | Folge |
|---|---|---|
| **Crusader Kings 3: Silk & Silver** (November 2026) | Kurze, witzelnde, klischeehafte Ereignistexte. Dieselbe Wendung „coin is coin“ ständig wieder. Sätze ohne Sinn [Q23] | Der Spielleiter bestätigte am 4. Dezember, KI bei einigen Texten für Ideen und Formulierungen genutzt zu haben. Er hatte sie selbst freigegeben, eine zweite Prüfung entfiel. Die Texte werden neu geschrieben [Q23] |
| **Anno 117** (November 2025) | Gewohnte Wörter hießen plötzlich anders, z. B. „Waldlager“ statt „Försterhütte“, „Hafengebiet“ statt „Hafenbereich“ [Q22] | Spieler sammelten Beispiele als Beleg für KI-Übersetzung. Ob das stimmt, ist nicht belegt [Q22] |
| **The Alters** (Juni 2025) | Einleitungssatz eines Chatbots blieb in einem Text und in Untertiteln stehen [Q24] | Laut Studio betraf es 0,3 % der Texte. Trotzdem viel Ärger, auch weil der Hinweis auf Steam fehlte. Später ersetzt [Q24] |

- **Stand Ende Dezember 2026:** Silk & Silver hat auf Steam 17 % positive Bewertungen [Q23, eine Quelle]. Wie viel davon an den Texten liegt, sagt die Zahl nicht. Modder wollen KI-Inhalte ersetzen oder keine Anpassungen mehr liefern [Q23].
- **Der Verdacht reicht.** Bei Anno 117 wurden geänderte Begriffe zum Beleg, nachdem KI-Bilder aufgefallen waren [Q22]. Wer einmal misstrauisch ist, liest wohl auch holprige Sätze als Beweis.
- **Vielspieler merken es zuerst,** weil sie über hunderte Stunden Ereignistexte lesen [Q23]. Eine Wendung fällt erst durch die Wiederholung auf.

**Offene Einschätzung.** Unser Ziel lautet, dass man es den Texten nicht anmerkt. Das ist als Maßstab für die Qualität richtig. Als Versteckspiel wäre es falsch, und das ist auch nicht geplant. Mit dem Hinweis auf Steam wissen es die Spieler, und ein Teil wird das Spiel deshalb ablehnen, ganz gleich wie gut die Texte sind. Diese Frage sollte Leon vor einer Veröffentlichung bewusst entscheiden, siehe Abschnitt 14.

### 💬 Vorschlag: Prüfung gegen Wiederholung

Die Regeln in TEXTE.md wirken auf den einzelnen Text. Was fehlt, ist der Blick über alle:

1. **Wendungen zählen.** Kommt eine Folge von vier Wörtern in mehr als drei Lesetexten vor, wird umgeschrieben. Fachbegriffe ausgenommen.
2. **Anfänge und Schlüsse nebeneinanderlegen.** Zehn Briefe, nur der erste und der letzte Satz. Gleichförmigkeit sieht man dort sofort.
3. **Nie ohne zweite Person.** Bei Crusader Kings 3 fehlte genau das. Bei uns heißt das: Leon liest den Querschnitt, wie schon festgelegt. Eine zweite KI ersetzt das nicht.
4. **Suche nach Resten** vor jeder Fassung: Einleitungssätze eines Chatbots, Platzhalter, englische Wörter.
5. **Ein Wort je Sache** ist wichtiger als gedacht. Die Tabelle in TEXTE.md, Abschnitt 5, sollte als feste Liste neben den Textdateien liegen.

## 10. Stimmen aus der Spielwelt

**Der Chirper in Cities: Skylines** ist ein erfundener Kurznachrichtendienst der Einwohner.

| Was nervt | Was gefällt |
|---|---|
| sagt selten etwas, das man nicht schon weiß [Q30] | Man erfährt früh von wachsenden Problemen, ähnlich wie im Radio [Q30] |
| Klappt von selbst auf. Ein Spieler bekam ständig Werbung für neue Gebäude [Q30] | In Teil 2 sind die Meldungen als Folge echter Ereignisse gedacht [Q10] |
| Alltagsgeplapper über verlorene Geldbörsen und Urlaube [Q30] | Man kann den Absender ansehen und ihm folgen [Q10] |
| warnt manchmal grundlos [Q30] | Ein Kritiker fand über den Dienst eine Art Lieblingsfeind in seiner Stadt [Q30] |

**Was Spieler daraus gemacht haben:** Eine Mod filtert alles heraus, was keine Aufmerksamkeit verlangt [Q30]. Eine andere schaltet den Dienst ganz ab und wird in den Kommentaren gefeiert [Q30]. Das Aufklappen lässt sich in beiden Teilen abschalten [Q30].

**Einordnung für den Hafenfunk.** Stimmen haben ein Problem, das Text nicht hat: Man kann sie nicht überfliegen. Eine Wiederholung stört deshalb viel früher.

### 💬 Vorschlag: Hafenfunk

Ergänzend zu den Punkten in TEXTE.md:

- **Nur sagen, was noch nicht als Meldung dasteht.** Der Funk ergänzt das Menschliche: Wer ist betroffen, wie lange schon?
- **Hörbar nur aus der Nähe,** passend zu Leons Wunsch bei den Geräuschen. Wer am Tor steht, hört die Lkw-Fahrer. In der Übersicht kommen nur dringende Sprüche durch.
- **Mitlesen und nachlesen:** Untertitel mit Name, dazu ein Verlauf der letzten 20. So geht nichts verloren, wenn man gerade baut.
- **Ein Spruch gilt nur, solange der Messwert stimmt.** Ist der Stau weg, bevor der Spruch an der Reihe ist, entfällt er. Damit gibt es keinen falschen Alarm.
- **Auch Gutes melden,** höchstens jeder vierte Spruch.
- **Drei Stufen:** alles, nur Wichtiges, aus.

## 11. Meilensteine

**Cities: Skylines 2 im Einzelnen** [Q3, Q7]

| | |
|---|---|
| Anzahl | 20, vom winzigen Dorf bis zur Megalopolis |
| Punkte | laufend aus Bevölkerung und Zufriedenheit, 16-mal am Spieltag. Dazu sofort für Straßen, Dienste und besondere Gebäude |
| Man bekommt | Geld, Entwicklungspunkte, Felder, höheren Kreditrahmen, neue Zonen, Dienste, Regeln und Fenster |
| Bildschirm | erscheint beim Aufstieg, zeigt die Belohnungen und führt direkt zum Ausgeben der Punkte |
| Skilltree | ein Baum je Dienst. Knoten kosten 1, 2, 4 oder 8 Punkte. Man muss nur den eigenen Ast kaufen, nicht die ganze Reihe |
| Am Ende | reichen die Punkte für alles, nur die Reihenfolge wählt man selbst |

**Felder** [Q3, Q9]

- 441 Felder insgesamt, 9 davon am Anfang. Alle 20 Stufen bringen zusammen 432. Das geht genau auf (Ableitung: 9 + 432 = 441).
- Die Zahl wächst: 3 Felder auf Stufe 1, 15 auf Stufe 10, 56 auf Stufe 20.
- Auswahl in einer Draufsicht. Mehrere Felder lassen sich mit einem Zug markieren. Das Fenster zeigt vorher, wie viel davon bebaubar ist und welche Rohstoffe darin liegen.
- Felder müssen nicht zusammenhängen. Sie kosten zusätzlich Geld.

**Die Schwäche** steckt in der Verteilung. Laut Wiki schalten die Stufen 1 bis 10 Zonen, Dienste oder Funktionen frei. Von Stufe 11 bis 20 ist dort nichts Neues mehr aufgeführt [Q3, Stand Version 1.1.5f1]. Die zweite Hälfte belohnt also nur noch mit Mengen.

### 💬 Vorschlag: Meilensteine

- **Weniger Stufen, jede mit etwas Neuem.** Sieben Namen stehen im Konzept. Das passt besser zu PORTSIM als 20, wenn jede Stufe eine neue Schiffsklasse oder Hafenart bringt. Dazwischen kleine Zwischenschritte ohne eigenen Bildschirm.
- **Das Neue zuerst.** Oben das eine große Neue als Bild, z. B. das erste 300-m-Schiff, darunter der Rest in Gruppen. Mengen wie Geld und Punkte nur als Zeile.
- **Felder wählen mit Vorschau:** Meter Ufer, Wassertiefe, Hektar Land, vorhandene Gleise. Im Hafen ist die Uferlänge wichtiger als die Fläche.
- **Felder dürfen getrennt liegen.** So kann man am anderen Ufer ein Tanklager anlegen. Nötig ist dann eine Regel, wie Straße und Gleis dorthin kommen.
- **Später öffnen erlauben.** Der Bildschirm unterbricht nicht mitten beim Bauen. Es erscheint ein Hinweis, die Zeit läuft weiter, und man öffnet ihn, wenn es passt. Im Koop ist das Pflicht, weil sonst alle warten.
- **Skillpunkte reichen am Ende für alles.** Das entspricht Leons Vorgabe, dass in einem Spielstand alles freischaltbar ist.

## 12. Bauhilfen

**Einrasten beim Straßenbau in Cities: Skylines 2** [Q5]. Jede Hilfe hat einen eigenen Schalter, dazu einer für alle zusammen:

| Hilfe | Für PORTSIM |
|---|---|
| an vorhandene Straßen und Netze | ja, auch Gleise und Förderbänder |
| feste Schrittlänge von 8 m | ja, aber passend zur Sache, z. B. Containerlänge |
| rechte Winkel | ja |
| an Gebäudeseiten | ja |
| an Hilfslinien von Nachbarn | ja. Laut Wiki stört diese Hilfe beim Bauen im Raster oft |
| am Raster der Zonen | ja, ausgerichtet am Kai |
| an der Uferlinie, seit den Kaimauern voreingestellt [Q11] | ja, hält zugleich eine gleichmäßige Höhe über dem Wasser |

**Weitere Werkzeuge**

- **Parallel ziehen** mit einstellbarem Abstand [Q5]. Im Hafen ideal für Gleise, Kranschienen und Fahrgassen.
- **Reihen setzen** gibt es seit den Dekorationswerkzeugen im Grundspiel: gerade, gebogen, fester oder angepasster Abstand [Q5]. Die Mod „Line Tool“ kann mehr: Kreis, Raster, Zaun-Modus, zufällige Drehung, Winkel in Schritten von 15 Grad und eine Vorschau, deren Punkte man noch verschiebt [Q14].
- **Pinsel** mit Größe, Dichte, Form und Drehung. Er löscht auch, auf Wunsch nur die gewählte Sorte [Q5].
- **Regeln abschalten:** Die Mod „Anarchy“ unterdrückt 18 Fehlermeldungen, von „überlappt“ bis „zu steil“ [Q14]. Wie beliebt solche Werkzeuge sind, steht in [R04](R04-vergleichsspiele.md), Abschnitt 10.

### 💬 Vorschlag: Bauhilfen

- **Eine schmale Leiste am Bauwerkzeug,** immer an derselben Stelle: Raster, rechter Winkel, parallel, gleiche Abstände, alles aus. Eine Taste schaltet das Einrasten vorübergehend aus.
- **Zahlen an der Maus:** Länge, Winkel, Abstand zum Nachbarn. Sie bleiben im Bild, auch wenn die Mitte der Strecke es nicht ist. Das musste Cities: Skylines 2 nachbessern [Q6].
- **Abstand übernehmen:** Stehen zwei Lichtmasten 25 m auseinander, bietet das Spiel für den dritten dieselben 25 m an.
- **Erst setzen, dann bestätigen** bei allem, was teuer ist. Endpunkte bleiben bis dahin verschiebbar.
- **„Frei bauen“ für Deko:** keine Fehlermeldung, wenn sich Fässer und Zaun berühren. Kai, Gleis und Fahrweg bleiben geschützt, wie in R04 vorgeschlagen.

## 13. Der Hafen in Cities: Skylines 2

Seit Oktober 2025 gibt es dort die Erweiterung „Bridges & Ports“ mit Baukastenhafen [Q11]. Sie ist der direkteste Vergleich für PORTSIM und stand bisher in keinem Dokument.

| Dort | Bei PORTSIM geplant |
|---|---|
| Ein Tor in drei Größen legt den Hafen fest, 23 Erweiterungen im Umkreis von 1 km | freie Zone mit Eckpunkten |
| Lager nach Gütern: Container, Halle, Tank, Schüttgut, je drei Größen | Lagersystem wählbar, Fläche frei |
| Containerbrücken nur am Hafenkai, Reach Stacker nur auf Hafenstraßen | ebenso, mit eigenen Fahrwegen |
| **Kommt der Reach Stacker nicht durch, wird die Ladung trotzdem umgebucht** | jede Ladung ist echt und muss ankommen |
| Erweiterungen werden durch Umschlag über See freigeschaltet | Meilensteine aus Umschlag, Ruf und Bewährungsprobe |
| auch als Binnenterminal ohne Wasser, nur mit Bahn | denkbar als eigene Map |

Der vierte Punkt ist der Kern des Unterschieds. Dort sind die Fahrzeuge Bild, hier sind sie die Arbeit. Damit das ankommt, muss die Oberfläche es zeigen, siehe Abschnitt 7.

**💬 Vorschlag:** Leon spielt diese Erweiterung einen Abend lang und notiert, was Spaß macht und was fehlt. Das beantwortet mehr als weitere Recherche.

## 14. Fürs Spiel

### 💬 Empfehlungen auf einen Blick

| Thema | Empfehlung | Sicherheit |
|---|---|---|
| Aufbau | oben lesen, unten handeln, höchstens zwei Ebenen, zwei Fenster anheftbar | hoch |
| Größe | 20 Pixel Schrift bei 1440p, Text und Leisten getrennt einstellbar | mittel, Leon muss es sehen |
| Kartenansichten | acht zum Start, Zustand und Menge getrennt, kein Grün gegen Rot | hoch bei der Trennung, Auswahl ist Vorschlag |
| Zonen | Rechteck am Kai als Normalfall, Ecken für den Rest, Pinsel nur innen | hoch |
| Fehlersuche | Worauf, warum, was hilft. Kette zum Anklicken | hoch |
| Texte | erster Satz reicht allein, Tooltip in zwei Stufen | mittel |
| KI-Klang | Wendungen über alle Texte zählen, Leon liest gegen | hoch |
| Hafenfunk | aus der Nähe, mit Verlauf, nur bei gültigem Messwert | mittel, Vorbild fehlt |
| Meilensteine | jede Stufe bringt etwas Neues, Felder mit Uferlänge | hoch |
| Bauhilfen | einzeln schaltbar, parallel ziehen, Reihen setzen | hoch |

### Härtefälle für das Fundament

- Eine Zone wird verkleinert, während auf dem Stück noch Container stehen.
- Eine Fläche überschneidet sich selbst, wird mit einem sehr spitzen Winkel geschlossen oder durch einen Ausschnitt in zwei Teile getrennt. Beim Schließen einer Fläche ist Cities: Skylines 2 einmal abgestürzt [Q6].
- Ein fremder Tank steht mitten in der Zone, und der Ausschnitt darum schneidet den einzigen Fahrweg ab.
- Zwei Terminals teilen sich eine Kante, und einer zieht daran.
- Eine Ursache hat mehrere Folgen: Ein Stau am Tor lässt drei Containerbrücken warten. Das soll eine Meldung sein, nicht vier.
- Eine Kette dreht sich im Kreis: Der Kran wartet auf das Fahrzeug, das Fahrzeug auf das Lager, das Lager auf den Zug, der Zug auf den Kran.
- Ein Funkspruch wird ausgelöst, und das Problem ist vor dem Abspielen vorbei. Bei hoher Tempostufe passiert das ständig.
- Im Koop erreicht der Hafen einen Meilenstein, während ein Mitspieler gerade baut.
- Text auf 200 %, schmaler Bildschirm, langer Schiffsname.

### Entscheidungen für Leon

1. **Schriftgröße:** 20 statt 16 Pixel als Standard, dazu getrennte Regler für Text und Leisten?
2. **Zonen:** Rechteck an der Kaikante als schneller Normalfall, Pinsel nur für Teilflächen im Terminal?
3. **KI-Texte bei einer Veröffentlichung:** Bleibt es beim Hinweis auf Steam, oder überarbeitet am Ende ein Mensch alle Lesetexte? Das ist bis dahin offen, sollte aber bewusst entschieden werden.

## 15. Änderungsvorschläge für die beiden Dokumente

Nicht eingearbeitet, weil Leon erst zustimmen muss.

### OBERFLAECHE.md

| Stelle | Bisher | Vorschlag |
|---|---|---|
| GRIDMASTER-Liste, Größe | 16 Pixel bei 1440p, 70 bis 150 % | 20 Pixel, Text 80 bis 200 %, Leisten 70 bis 150 %, Durchsichtigkeit einstellbar |
| Aufteilung, „am Objekt“ | das eine offene Fenster | ein Fenster, weitere lassen sich anheften |
| Aufteilung, „unten“ | Bauen, Kartenansichten, Übersichten | ergänzen: höchstens zwei Ebenen, Suche, Baumenü öffnet die passende Kartenansicht |
| Aufteilung, „rechts unten“ | Meldungen, Probleme zuerst | ergänzen: vier Stufen mit eigener Form, Meldung erst nach einer Wartezeit |
| vier Ebenen, Fenster am Objekt | ein Engpass in einer Zeile | Worauf wartet es, warum, was hilft. Jede Zeile führt zur nächsten Ursache |
| neu | | Abschnitt Kartenansichten mit den acht Ansichten und zwei Farbfamilien aus Abschnitt 5 |
| neu | | Abschnitt Zonenwerkzeuge aus Abschnitt 6, mit Vorschau „168 Stellplätze, 1,3 ha“ |
| Meilenstein-Bildschirm | Symbol und Name oben, Neues in der Mitte | das eine große Neue als Bild zuerst. Öffnet nicht ungefragt. Feldauswahl zeigt Uferlänge und Tiefe |
| Farbe steht nie allein | allgemein | ergänzen: kein Paar Grün und Rot |

### TEXTE.md

| Stelle | Bisher | Vorschlag |
|---|---|---|
| 2, Schritt 5 | vorlesen, auch mehrere hintereinander | ergänzen: Wendungen über alle Texte zählen, erste und letzte Sätze nebeneinanderlegen |
| 3 | Liste verbotener Muster | ergänzen: Redensarten und Wortspiele, die sich wiederholen könnten. Ausrufezeichen in Meldungen |
| 4, Beschreibungen | drei bis sechs Sätze | ergänzen: Der erste Satz reicht allein. Höchstens 75 Zeichen je Zeile |
| 4, Tooltips | Überschrift, Stand, ein Satz | in zwei Stufen anzeigen, zuerst Überschrift und Stand |
| 4, Meldungen | Thema zuerst | ergänzen: Richtwert 60 Zeichen je Zeile |
| 4, Hafenfunk | an Messwert gebunden, selten | ergänzen: verfällt mit dem Messwert, Verlauf zum Nachlesen, nur aus der Nähe |
| 5 | Ein Wort je Sache | als feste Liste neben den Textdateien führen, Änderungen nur mit Leon |
| 7 | Leon liest einen Querschnitt | ergänzen: Kein Lesetext kommt ungelesen in eine veröffentlichte Fassung |

## 16. Nicht gefunden, unsicher, Gegenprobe

### Was für einen zweiten Durchgang fehlt

20 Webaufrufe sind verbraucht. Der Reihe nach, das Wichtigste zuerst:

1. **Deutsche Originaltexte** aus Anno 1800, Anno 117 und Cities: Skylines 2: Beschreibungen, Post, Einführung. Suche in deutschen Wikis. Alternativ macht Leon zehn Bildschirmfotos.
2. **Zahl der dauernd sichtbaren Werte** in Cities: Skylines 2, Anno 1800 und Transport Fever 3. Kein Text gefunden, am schnellsten an Bildschirmfotos zu zählen.
3. **Schriftgrößen und Skalierungsbereiche** von Anno, Transport Fever 3 und Planet Zoo 2. Für Cities: Skylines 2 ist nur belegt, dass es mindestens 140 % Text gibt.
4. **Factorio:** Tooltips, Bauvorschau, Produktionsstatistik und was die Entwickler dazu geschrieben haben.
5. **Einführung:** Aufbau der Schritte in Cities: Skylines 2 nach dem Entwicklerbeitrag [Q15], nur angelesen.
6. **Meilensteine in Anno und Transport Fever 3** zum Vergleich.
7. **Workers & Resources:** Kartenansichten und Zonen, bisher nur zwei Stimmen zur Oberfläche.
8. **Funkstimmen in anderen Spielen,** etwa Flugsicherung oder Leitstelle. Der Chirper ist Text, für gesprochene Stimmen fehlt ein Vorbild.

### Unsicher

- **Wiki zu Cities: Skylines 2:** Die Seiten wurden über eine öffentliche Kopie auf GitHub gelesen, nicht im Original. Sie sind von Spielern gepflegt. Die Seite zu den Kartenansichten trägt den Hinweis, dass Teile zuletzt für Version 1.0 geprüft wurden. Patches haben seither Ansichten ergänzt, z. B. für Fahrräder. Die Zahl 33 ist also eher ein Mindestwert.
- **Stufen 11 bis 20 ohne Neues:** Stand Version 1.1.5f1. Version 1.7 hat an den Meilensteinen noch einmal etwas geändert.
- **Hafen in Cities: Skylines 2:** gelesen als Zusammenfassung des Entwicklertagebuchs und eines offiziellen Videos.
- **Transport Fever 3:** Das Handbuch beschreibt auf dieser Seite die Bedienung mit dem Controller.
- **Schriftgrößen von Factorio** stammen aus der Entwicklungsfassung 2.1. Dass sie für 100 % gelten, ist eine Annahme.
- **Anno 117:** Viele Stimmen stammen aus der Demo vom September 2025, was seitdem geändert wurde, ist nicht geprüft. Der Verkaufsstart war trotzdem der beste der Reihe [Q20]. Schwächen der Oberfläche verhindern Erfolg also nicht.
- **Spielerstimmen** sind Einzelmeinungen. Wer zufrieden ist, schreibt seltener.
- **Auszug** heißt in der Quellenliste: nur der Textausschnitt der Suche wurde gelesen.

### Gegenprobe

| Nr. | Zahl | Wie geprüft | Ergebnis |
|---|---|---|---|
| 1 | 18 Pixel am PC bei 1080p, 36 bei 4K | zwei Fassungen der Leitlinie geöffnet | stimmt |
| 2 | 24 Pixel bei 1440p | gerechnet, steht nicht in der Leitlinie | Ableitung |
| 3 | 20 Meilensteine | Entwicklertagebuch und Wiki | stimmt |
| 4 | 441 Felder, 9 am Anfang | Entwicklertagebuch und Wiki, Summe der Belohnungen nachgerechnet | stimmt |
| 5 | Knoten kosten 1, 2, 4, 8 Punkte | Wiki, dazu ein Beitrag im Entwicklerforum, der 1 oder 2 am Anfang und 8 als Höchstes nennt | stimmt |
| 6 | 33 Kartenansichten | Wiki, ein Ratgeber nennt dieselbe Zahl in gleichem Wortlaut | eine echte Quelle |
| 7 | 22 davon mit Grün und Rot | an der Kopie des Wikis zweimal ausgezählt | stimmt laut Wiki |
| 8 | Leistengröße einstellbar seit 1.5.7f1 | Patchnotizen und Zusammenfassung der offiziellen Übertragung | stimmt |
| 9 | Länge deutscher Texte in OpenTTD | mit zweitem Skript nachgezählt: 41, 51 und 50 Zeichen | stimmt |
| 10 | Vier Unterfelder je Feld, 45 Grad in Anno 117 | Entwicklerblog und PC Games | stimmt |
| 11 | Crusader Kings 3: KI bei einigen Texten, bestätigt am 4. Dezember 2026 | mehrere Berichte, Originalbeitrag nicht geöffnet | stimmt nach Berichten |
| 12 | Silk & Silver 17 % positiv | WinFuture, 24. Dezember 2026 | eine Quelle, ändert sich täglich |
| 13 | The Alters: 0,3 % der Texte | zwei Berichte nach Angabe des Studios | stimmt nach Eigenangabe |
| 14 | Hafen: 1 km Umkreis, 23 Erweiterungen, halbe Leistung ohne Tor | nur die Zusammenfassung | eine Quelle |

## 17. Quellen

Alle abgerufen am 2026-12-27. „Kopie“ heißt: gelesen über die öffentliche Sammlung [Cities2-MCP](https://github.com/mayor-modder/Cities2-MCP), verlinkt ist das Original.

| Nr. | Quelle | Herausgeber, Jahr | Gelesen |
|---|---|---|---|
| Q1 | [Info views](https://cs2.paradoxwikis.com/index.php?title=Info_views&oldid=3990) | Offizielles Wiki zu Cities: Skylines 2, von Spielern gepflegt | Kopie |
| Q2 | [Notifications](https://cs2.paradoxwikis.com/index.php?title=Notifications&oldid=7022) | wie Q1 | Kopie |
| Q3 | [Progression](https://cs2.paradoxwikis.com/index.php?title=Progression&oldid=3822) | wie Q1 | Kopie |
| Q4 | [Zoning](https://cs2.paradoxwikis.com/index.php?title=Zoning&oldid=5830), [Districts](https://cs2.paradoxwikis.com/index.php?title=Districts&oldid=2746) | wie Q1 | Kopie |
| Q5 | [Roads](https://cs2.paradoxwikis.com/index.php?title=Roads&oldid=6497), [Snapping and Tool Modes](https://cs2.paradoxwikis.com/index.php?title=Editor:_Snapping_and_Tool_Modes&oldid=6281) (beschreibt den Editor) | wie Q1, zweite Seite von Paradox geprüft | Kopie |
| Q6 | Patchnotizen [1.1](https://cs2.paradoxwikis.com/Patch_1.1.X), [1.2](https://cs2.paradoxwikis.com/Patch_1.2.X), [1.3](https://cs2.paradoxwikis.com/Patch_1.3.X), [1.5](https://cs2.paradoxwikis.com/Patch_1.5.X), [1.7](https://cs2.paradoxwikis.com/Patch_1.7) | Paradox über das Wiki, 2023 bis 2026 | Kopie, Teile |
| Q7 | [Entwicklertagebuch 10: Game Progression](https://colossalorder.fi/news/development-diary-10-game-progression/) | Colossal Order, 2023 | Seite |
| Q8 | [Entwicklertagebuch 4: Zones](https://www.paradoxinteractive.com/games/cities-skylines-ii/features/zones-signature-buildings), [Teil 1: Zoning](https://admin-forum.paradoxplaza.com/forum/developer-diary/cities-skylines-dev-diary-2-zoning.804803) | Colossal Order, 2023 und 2014 oder 2015 | Auszug |
| Q9 | [Entwicklertagebuch 7: Maps & Themes](https://colossalorder.fi/?p=1767) | Colossal Order, 2023 | Auszug |
| Q10 | Zusammenfassungen: [Übertragungen zu 1.5.7f1](https://github.com/mayor-modder/Cities2-MCP/blob/main/cities2-research/reports/2026-04-22-spring-cleaning-livestreams.md), [City Corner 1 bis 8](https://github.com/mayor-modder/Cities2-MCP/blob/main/cities2-research/reports/2026-01-29-city-corner-series-1-8.md), [Citizen Simulation](https://github.com/mayor-modder/Cities2-MCP/blob/main/cities2-research/reports/2023-08-28-citizen-simulation-and-lifepath-developer-diary.md) | Sammlung eines Modders nach Beiträgen von Iceflake Studios und Colossal Order | Kopie |
| Q11 | [Entwicklertagebuch Ports & Beyond](https://www.paradoxinteractive.com/games/cities-skylines-ii/news/bridges-and-ports-dev-diary-ports), [offizielles Video zum Hafen](https://www.youtube.com/watch?v=gdEuDLWxLak), [Quays and Piers](https://forum.paradoxplaza.com/forum/developer-diary/quays-piers-developer-diary.1766166/) | Colossal Order und Paradox, 2025 | Kopie, als Zusammenfassung |
| Q12 | [Oberfläche verkleinern?](https://forums.overclockers.co.uk/threads/cities-skylines-2-is-official.18968957/page-23), [Mod ScaleUI](https://steamcommunity.com/sharedfiles/filedetails/comments/409338401), [Schrift zu klein](https://steamcommunity.com/app/255710/discussions/0/610574827763225491/?l=spanish), [Text unscharf](https://steamcommunity.com/app/255710/discussions/0/3053989511997547648) | Spieler, 2015 bis 2023 | Auszug |
| Q13 | [Raster und Kurven](https://www.gamepressure.com/newsroom/cities-skylines-2-without-improvements-to-build-mode/z95938), [NPR-Test](https://www.npr.org/2023/10/19/1207109657/cities-skylines-ii-review) | Gamepressure und NPR, 2023 | Auszug |
| Q14 | Mods: [Line Tool](https://github.com/algernon-A/LineTool-CS2), [Anarchy](https://github.com/yenyang/Anarchy), [Zoning Toolkit](https://github.com/zeeshanabid94/ZoningToolkit), [Notifications Toggler](https://github.com/dragonofmercy/NotificationsToggler), [NotificationLooker](https://github.com/Necko1996/NotificationLooker) | Modder, laufend | Projektseiten, letzte nur Kurzbeschreibung |
| Q15 | [Tutorials und Advisor](https://colossalorder.fi/news/behind-the-scenes-6-tutorials-advisor/) | Colossal Order, 2023 | Auszug |
| Q16 | [Tastenbelegung](https://shacknews.com/article/137454/pc-buttons-controls-cities-skylines-2) | Shacknews, 2023 | Auszug |
| Q17 | [Überarbeitung der Oberfläche](https://www.pcgames.de/Cities-Skylines-2-Spiel-74219/News/UI-Ueberarbeitung-Iceflace-Studios-1494328/) | PC Games | Auszug |
| Q18 | [Xbox Accessibility Guideline 101](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/101), [neue Fassung](https://devdocs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-101-text-display.md) | Microsoft, laufend | Seite, neue Fassung als Auszug |
| Q19 | Factorio: [Schriften](https://github.com/wube/factorio-data/blob/master/core/prototypes/fonts.lua), [Zeichen](https://github.com/wube/factorio-data/blob/master/core/prototypes/utility-sprites.lua) | Wube, Version 2.1.28 | Quelltext |
| Q20 | Anno 117: [Meinungen zur Oberfläche](https://devtrackers.gg/anno-1800/p/6843564d-what-do-y-all-think-about-anno-117-s-ui), [GameWatcher](https://www.gamewatcher.com/Anno-117-Pax-Romana/review), [GamesRadar](https://www.gamesradar.com/games/strategy/anno-117-pax-romana-review), [Well-Played](https://www.well-played.com.au/anno-117-pax-romana-review/), [PC Games zur Demo](https://www.pcgames.de/Anno-117-Pax-Romana-Spiel-74719/News/demo-feedback-1481242/), [Shazoo zur Demo](https://shazoo.ru/2025/09/04/172538/demo-anno-117-pax-romana-razocarovalo-fanatov-serii-konsolnym-interfeisom-i-casovym-ograniceniem), [CivFanatics](https://forums.civfanatics.com/threads/anno-117-now-released.698255), [Verkaufsstart](https://www.pcgames.de/Anno-117-Pax-Romana-Spiel-74719/News/Rekorde-Kritik-Wertungen-1487034/) | Fachpresse und Spieler, 2025 | Auszug |
| Q21 | Anno 117, Raster: [Roads & building in the grid](https://www.anno-union.com/?p=20685), [All roads lead to Anno](https://www.anno-union.com/?p=20467), [PC Games](https://www.pcgames.de/Anno-117-Pax-Romana-Spiel-74719/News/verabschiedet-sich-vom-alten-Raster-und-das-bringt-nicht-nur-Vorteile-mit-sich-1469390/), [Spieler rechnen nach](https://shazoo.ru/2025/11/20/175768/igroki-anno-117-poscitali-matematiceskuiu-effektivnost-diagonalnogo-stroitelstva-no-ostalis-razocarovany) | Ubisoft und Fachpresse, 2025 | Auszug |
| Q22 | Anno 117, Begriffe: [Mein-MMO](https://mein-mmo.de/anno-117-ki-inhalte-diskussion/), [PC Games Hardware](https://www.pcgameshardware.de/Anno-117-Pax-Romana-Spiel-74719/News/Ubisoft-gibt-KI-generierten-Ladebildschirm-als-Fehler-zu-1486883/) | Fachpresse, 2025 | Auszug |
| Q23 | Crusader Kings 3: [WinFuture](https://winfuture.de/news,163529.html), [Rogue](https://www.rogue.site/news/paradox-interactive-ai-controversy/), [Kulyug](https://kulyug.com/blog/crusader-kings-3-silk-silver-ai-events), [Geekblog](https://geekblog.net/gaming/crusader-kings-3-silk-and-silver-ai-writing-alexander-oltner-patch-1-21-2/), [GameLoop](https://gameloop.gg/articles/crusader-kings-3-ai-controversy-paradox-details-silk-silver-fixes-dlc-writing/) | Fachpresse und Blogs, Dezember 2026. Mehrere berufen sich auf Kotaku und das Paradox-Forum | WinFuture als Seite, Rest als Auszug |
| Q24 | The Alters: [PC Games](https://www.pcgames.de/The-Alters-Spiel-73759/News/Sci-Fi-Survival-The-Alters-Groesser-Aerger-wegen-KI-Funden-durch-die-Community-1476016/), [Galaxus](https://www.galaxus.at/de/page/the-alters-co-warum-gamer-zurecht-gegen-den-einsatz-von-ki-protestieren-38601) | Fachpresse, 2025 | Auszug |
| Q25 | Tooltips: [Victoria 3, Entwicklertagebuch 29](https://forum.paradoxplaza.com/forum/developer-diary/victoria-3-dev-diary-29-user-experience.1506484/), [Spieler zur Wartezeit](https://admin-forum.paradoxplaza.com/forum/threads/several-ui-improvements.1417002), [Beschreibung der zwei Arten](https://forum.obsidian.md/t/nested-popovers/573), [Liste von Mängeln in Victoria 3](https://admin-forum.paradoxplaza.com/forum/threads/a-very-long-list-of-ui-issues.1851212), [PC Gamer](https://pcgamer.com/the-crusader-kings-3-team-is-working-hard-to-make-the-game-easier-to-learn), [Mod Bigger Font](https://steamcommunity.com/sharedfiles/filedetails/comments/2217453606) | Paradox 2022, Spieler, PC Gamer 2020 | Tagebuch als Seite, etwa zwei Drittel, Rest als Auszug |
| Q26 | [Transport Fever 3: Statistics and Data Layers](https://wiki.transportfever3.com/doku.php?id=gamemanual%3Amanagement%3Astatisticsdatalayers) | Urban Games, 2026 | Seite |
| Q27 | Transport Fever 3: [Vorschau](https://gamingtrend.com/previews/transport-fever-3-hands-on-preview/), [Bericht zu den Tests](https://gamefo.cz/en/2026/10/04/transport-fever-3-reviews-are-in-critics-applaud-players-keep-an-eye-on-the-frame-counter/), [Spieler zu den Bewertungen](https://steamcommunity.com/app/3493540/discussions/0/588438959484655764/?ctp=3), [Mod UI Overhaul](https://mod.io/g/transportfever3/m/ui-overhaul#description) | Fachpresse, Spieler, Modder, 2026 | Auszug |
| Q28 | Planet Zoo 2: [GameWatcher](https://www.gamewatcher.com/planet-zoo-2/review), [Push Square](https://www.pushsquare.com/reviews/ps5/planet-zoo-2), [GamingBolt](https://gamingbolt.com/planet-zoo-2-review-play-this-later-alligator), [Gamers Wiki](https://gamers.wiki/en/games/planet-zoo-2/review), [Steam-Rezensionen](https://steamcommunity.com/app/3219030/reviews/) | Fachpresse und Spieler, Oktober 2026 | Auszug |
| Q29 | [Workers & Resources, Erfahrungsbericht](https://destructoid.com/?p=541669) | Destructoid, 2024 | Auszug |
| Q30 | Chirper: [Abschalten?](https://steamcommunity.com/app/255710/discussions/0/1368380934258085288), [Werbung für Gebäude](https://steamcommunity.com/app/255710/discussions/0/613958868364268310), [ChirpFilter](https://github.com/Zuppi/ChirpFilter), [Mod zum Entfernen](https://steamcommunity.com/sharedfiles/filedetails/comments/405791507), [TechRadar](https://techradar.com/gaming/consoles-pc/cities-skylines-2-has-created-my-arch-nemesis-and-its-made-me-love-the-game-more), [GameSkinny](https://www.gameskinny.com/tips/cities-skylines-2-how-to-turn-chirper-off/) | Spieler, Modder, Fachpresse, 2015 bis 2023 | Auszug |
| Q31 | [OpenTTD, deutsche Texte](https://github.com/OpenTTD/OpenTTD/blob/master/src/lang/german.txt) | OpenTTD-Team, laufend | Datei, selbst ausgezählt |
| Q32 | [Widelands, deutsche Texte](https://github.com/widelands/widelands/blob/master/data/i18n/translations/tribes_encyclopedia/de.po) | Widelands-Team, 2026 | Datei, selbst ausgezählt |
| Q33 | [Anno 1800 Review](https://www.pcworld.com/article/3387965/anno-1800-review.html) | PCWorld, 2019 | Auszug |
