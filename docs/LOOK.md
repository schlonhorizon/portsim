# Look: Leons Urteil zur Look-Probe

**Stand 2026-12-30.** Grundlage ist `labor/look/`. Abschnitt 1 und 2 sind von Leon, Abschnitt 3 und 4 enthalten geprüfte Fakten und 💬 Vorschläge (Claude).

## 1. Entschieden (Leon)

- **Die Richtung stimmt.** „Gefällt mir schon sehr, sehr gut.“ Straßen, Fahrzeuge, Container, Bodentexturen, Markierungen und der Wechsel von Tag, Abend und Nacht überzeugen.
- **Genau solche kleinen Details sind das Ziel:** gelbe Sperrflächen, Betonleitwände, abgelegte Greifrahmen, Kisten, Hütchen.
- **Bodenflecken entstehen mit der Zeit.** Eine neue Straße ist glatt. Ölflecken, Reifenspuren, Risse und Flicken kommen erst durch Alter und Betrieb. In der Probe sind Risse und Flicken noch zu viele.
- **Der Lichtmix gefällt:** warmes Licht auf der Fläche, kaltes am Kran, Krane mit eigener Beleuchtung.

## 2. Was sich ändern soll (Leon)

| Bereich | Wunsch |
|---|---|
| Containerbrücke | mehr Details, weniger reine Rechtecke. Gutes Grundmodell |
| Ausleger | Die Streben knicken seltsam und gehen durch die Querträger. Leon vermisst die Drahtseile |
| Kabeltrommel | Das Kabel verschwindet einfach im Boden |
| Verschiedene Brücken | Schmale, hohe und riesige sollen sich deutlich unterscheiden, auch beim Ausbau |
| Container | weniger mit großer Schrift. Mehr Abwechslung bei Schriftart, Größe und Lage |
| Fahrzeuge | Wer fährt, hat einen Fahrer |
| Menschen | menschlicher und weniger kantig, etwas mehr Details. Kleidung passt, Helme auch mal gelb |
| Wasser | Spiegelungen der Lichter sind zu schwach und flackern stark, sobald sich die Kamera bewegt |

**Ideen für später (Leon, nicht entschieden):**

- **Bibliothek mit sehr vielen Kleinteilen,** eher 500 bis 1.000, in Kategorien. Dazu Linien ziehen, Sperrflächen und freie Schrift auf den Boden setzen.
- **Uniformen** nach Berufsgruppe wählen oder selbst gestalten.
- **Lampen mit wählbarer Lichtfarbe.** Vielleicht einfache Lampen, günstig zu kaufen und teurer im Betrieb, und LED umgekehrt.
- **Abteilung für Instandhaltung,** die Risse flickt und dafür Hütchen aufstellt. Offen ist, ob eine gesperrte Stelle den Verkehr stören soll.
- **Beschriftungen müssen Sinn ergeben,** auch bei vielen Lagern in einem Terminal und mehreren Kranen an einem Kai.

## 3. Wie es in echt ist

- **Die knickenden Streben gibt es wirklich.** Übliche Containerbrücken haben vier klappbare Haltestreben. Sie tragen den Ausleger, wenn er unten ist. Hochgezogen wird er von Drahtseilen, die von der Winde im Maschinenhaus über die Spitze laufen. In der Probe fehlen diese Seile, und die Streben falten sich durch die Querträger. Quellen: [Liftech](https://www.liftech.net/wp-content/uploads/2022/10/Ports-22_Paper_Liftech_Lee_Balance-Crane_Final_Web.pdf), [Casper Phillips](https://www.casperphillips.com/post/sts-container-crane-terminology).
- **Die Trommel trägt das Stromkabel.** Es liegt in einer Rinne am Kai und wird beim Fahren auf- und abgewickelt ([Port Economics](https://porteconomicsmanagement.org/?p=4936)). In der Probe endet es am Boden, ohne in die Rinne zu laufen.
- **Größen und Bauarten** stehen in [R23](research/R23-baukatalog.md), Abschnitt 4: 40, 55 und 70 m Reichweite, zwischen 50 und 85 m hoch. Kleine Brücken oft mit Fachwerk, große mit Kastenträgern.

## 4. 💬 Vorschläge

- **Nummern bleiben, bis der Spieler sie ändert.** Ein Kran bekommt beim Kauf die nächste freie Nummer, ein Lager den nächsten Buchstaben. Wird etwas dazwischengebaut, springt nichts um. Ein Knopf „Neu durchzählen“ ordnet einen Kai oder ein Terminal auf Wunsch von einem Ende zum anderen. Das folgt Regel 1 in [BAUEN.md](BAUEN.md).
- **Kleine Ausbesserungen stören niemanden.** Sie passieren dort, wo gerade niemand fährt. Erst eine größere Baustelle sperrt eine Fläche. Weil Fahrzeuge ihren Platz vorher buchen, wäre sie für den Verkehr dasselbe wie ein parkendes Fahrzeug. Gehört zum Zweig Infrastruktur, nicht in die Demo.
- **Lichtfarbe und Lampentyp trennen.** LED gibt es auch warm. Der Typ bestimmt Preis und Stromkosten, die Farbe ist reine Gestaltung.
- **Spiegelungen:** Vermutliche Ursache ist, dass winzige helle Lampen in einem halb so großen Spiegelbild ohne Glättung landen. Mal trifft eine Welle den Punkt, mal nicht. Abhilfe: das Spiegelbild weichzeichnen und Lichter im Wasser zu senkrechten Streifen verlängern.

## 5. Leons Urteil zu den Modellen aus Auftrag I (2026-12-30)

**„Insgesamt sah es aber auch schon echt gut aus. Die Straßenabnutzung besonders.“**

| Leons Beobachtung | Ursache (Claude, am Code geprüft) | Was passiert |
|---|---|---|
| Lampen an Land spiegeln sich im Wasser, obwohl ein Schiff davor liegt | Rechenfehler in `shader/wasser.gdshader`, `freie_sicht`: Geprüft wird die Höhe des Strahls dort, wo er das Schiff **verlässt**. Entscheidend ist, wo er **eintritt** (`rein` statt `raus`). Nachgerechnet am Feeder: Von den verdeckten Strahlen eines Lichtmasts gelten 57 % als frei, bei Kranlampen in 60 m Höhe am großen Schiff 75 %. Dazu zählen nur Schiffe als Hindernis, Containerstapel, Gebäude und Krane nicht | Auftrag L |
| WASD wird langsamer, je näher man heranzoomt. „Das finde ich nicht gut“ | Das Tempo ist der Abstand mal 0,9. Bei 13 m Abstand sind das 12 m je Sekunde, bei 130 m 117. Im Spiel (`spiel/godot/Kamera.cs`) ist es fast dieselbe Formel | gilt für alle künftigen Demos, siehe unten |
| Die Krane wirken „plain“. Leon kann nicht einschätzen, ob sie in echt so aussehen | Große glatte Flächen sind echt. Es fehlt, was sie in echt gliedert, siehe unten | Auftrag L |
| Taste C hat nichts geändert | Sie wirkt nur in den 13 Einzelansichten, nicht in den ersten 8 Szenen. Dort passiert nichts, auch keine Meldung | Auftrag L |

**Kameratempo, 💬 Vorschlag:** Es sinkt beim Heranzoomen nicht mehr unter einen festen Wert, Start 40 m je Sekunde, dazu ein Regler. Den richtigen Wert findet Leon mit dem Testwerkzeug ([ZUSAMMENSPIEL.md](ZUSAMMENSPIEL.md), Abschnitt 4). Überall gleich schnell wäre schlecht: Was in der Übersicht passt, ist am Boden unbrauchbar schnell.

**Trackpad am Mac (Leon, 2026-12-31), gilt für alle künftigen Demos:** Kneifen und Wischen mit zwei Fingern zoomen. 💬 Mit gehaltener Wahltaste schiebt das Wischen die Karte, Befehl Z macht rückgängig. Vorlage ist `labor/bauen/godot/Kamera.cs`. Dort wird auch abgefangen, dass jede Geste zweimal ankommt.

**Was echten Kranen Struktur gibt, 💬 Vorschlag:** Blechstöße und Schweißnähte an den Kästen, Versteifungen und Luken, Treppenturm oder Aufzug am Bein, Podeste, Kabelbahnen, Schaltschränke, Scheinwerferreihen, große Krannummer und Traglastschild, dazu ausgeblichener Lack, Rostfahnen und Schmutz an den Fahrwerken. Das meiste ist Oberfläche und kostet kaum Dreiecke.

**Farben je Terminal (Leon, vorgemerkt):** Farben von Radladern, Zugmaschinen und anderen Fahrzeugen anpassen, zentral in den Einstellungen des Terminals, damit jedes Terminal eigene Farben hat. 💬 Dazu: eine Hauptfarbe und eine Zweitfarbe je Terminal, neue Fahrzeuge übernehmen sie von selbst, ein einzelnes Gerät darf abweichen. Fahrzeuge der Kunden behalten ihre. Die Modelle können das schon, die Grundfarbe ist einstellbar.

## 6. Leons Urteil zur zweiten Runde (2026-12-31)

**„Ich bin sehr zufrieden. […] Das ist schon mal ein Stand, mit dem können wir definitiv weiterarbeiten.“** Das Aussehen aus Auftrag L ist damit die **Grundlage fürs Spiel**. Feinschliff kommt später, wenn Leon wieder am PC ist.

| Leons Wunsch | Stand (Claude, nachgesehen) |
|---|---|
| Teils wirkt es noch flach | offen, siehe Vorschlag unten |
| Das Wasser ist zu ruhig. Es soll verschiedene Zustände geben, von ruhig bis deutlich wellig, vielleicht je nach Lage des Hafens | Das Wasser hat heute eine feste Wellenstärke. Vorgemerkt |
| Am Mobilkran bleiben die Stützen beim Farbwechsel gelb | Farbe steht fest im Modell (`Mobilkran.cs`, `Stuetze`). Nächste Modellrunde: Träger in Terminalfarbe, Warnstreifen bleiben gelb |
| Verschiedene Oberflächen für Terminals und einzelne Bereiche, frei aufziehbar: Asphalt, Betonplatten und mehr | Vorgemerkt. Passt zur Liste der Materialien im [KONZEPT.md](KONZEPT.md) |
| Leistung mitdenken: 40.000 bis 50.000 Container und mehr sichtbar, hunderte bis über 1.000 Fahrzeuge, viele Animationen | siehe unten |
| Einmal einen ganzen Hafen in diesem Aussehen sehen | siehe unten |

**💬 Leistung.** Der technische Test zeichnete große Mengen problemlos, aber mit einfachen Modellen. Die Szene aus L ist aufwendig beleuchtet und zeigt 3.987 Container. Beides zusammen ist nie gemessen. **Deshalb vor weiteren Details ein Belastungstest:** ganzer Hafen im Aussehen aus L mit 50.000 und 100.000 Containern, 1.000 und 2.000 fahrenden Fahrzeugen, bewegten Kranen, Tag und Nacht. Ergebnis ist eine Grenze je Modell und je Licht. Das Bild vom Gesamthafen entsteht dabei von selbst.

**💬 Gegen das Flache.** Nachbearbeitung läuft schon: Schatten in Ecken, indirektes Licht, Leuchten heller Lampen, Farbabstimmung. Mehr davon bringt wenig. Es fehlt eher Abwechslung: leicht verschiedene Farbe und Alterung je Container, Pfützen, mehr Relief auf dem Boden, Wolkenschatten, Dunst in der Ferne und Bewegung.

**💬 Wasser.** Drei bis fünf Stufen, die Wind und Lage bestimmen. Flusshafen und Becken ruhig, offene Küste rauer, Wellenbrecher beruhigen das Wasser dahinter. Damit bekommt der Wellenbrecher aus dem Baumenü einen sichtbaren Nutzen.
