# Research-Aufträge

Stand 2026-12-27. Regeln, Gliederung und Startbefehl stehen in der [README](README.md). „Zu prüfen“ sind Aussagen oder Vermutungen von Leon oder Claude, die noch niemand belegt hat.

## Welle 1: entscheidet über das Fundament

### R01 Überblick: Frachtarten und Terminals
**Frage:** Was wird in Häfen der Welt alles umgeschlagen, und welche Arten von Terminals gibt es dafür?
- Vollständiger Baum: Hauptarten, Unterarten, wichtige Güter. Beim Schüttgut, bei Flüssigkeiten und Schrott in sinnvolle Gruppen fassen, die sich im Umgang unterscheiden, statt hunderte Güter aufzuzählen.
- Je Art: Schiffstypen, Umschlagverfahren in einem Satz, Lagerform, Weitertransport, grobe Bedeutung nach Menge.
- Welche Güter vertragen sich nicht, nacheinander im selben Schiff oder nebeneinander im Lager?
- Alles, was sonst zum Hafen gehört und keine Fracht ist: Passagiere, Werften, Yachten, Marine, Fischerei, Offshore-Basis, Behörden, Versorger, Entsorgung.
- Wie sind Hamburg, Rotterdam, Antwerpen, Shanghai und Duisburg zusammengesetzt? Was hat Rotterdam, was Hamburg nicht hat, und umgekehrt? Wie unterscheiden sich gewachsene von geplanten Häfen?
- **Zu prüfen:** In Hamburg gibt es praktisch alles. Häfen in China sind neuer, stärker auf Container ausgerichtet und anders organisiert.
- **Ergebnis:** eigene Gliederung, dazu eine Tabelle „Tiefe im Spiel“ mit Empfehlung (voll, einfach, nur Kulisse, weglassen). Fehlt ein Bereich in der Auftragsliste, hier melden.

### R02 Container
**Frage:** Wie arbeitet ein Containerhafen vom Binnenterminal bis zum Tiefseehafen?
- Containerarten und Maße: 20, 40, 45 Fuß, High Cube, Kühl, Tank, Open Top, Flat Rack, Gefahrgut, leer.
- Verfahren an der Kaikante: Containerbrücke (Einzel, Twin, Tandem, zwei Katzen), Mobilkran, Bordkran, Binnenschiff-Verladung.
- Lagersysteme im Vergleich: Portalhubwagen, Reifenportalkran, Schienenportalkran, automatischer Blocklagerkran, Reach Stacker, Chassis. Mit Dichte, Stapelhöhe und nötigen Fahrzeugen.
- Übergabe zwischen Brücke und Lager: Abstellen am Boden, direkt auf Fahrzeug, autonome Fahrzeuge.
- Stauplan, Umstapeln, Kühlstellplätze, Leerdepot, Packhalle, Zoll und Röntgen, Lkw-Tor, Bahnverladung, Feeder, Umladung von Schiff zu Schiff.
- Wie viele Container tauscht ein 24.000-TEU-Schiff wirklich pro Anlauf, mit wie vielen Brücken, wie lange?
- **Zu prüfen:** Die Zeit pro Container ist eine zentrale Kennzahl, in Hamburg etwa 40 Sekunden, in manchen chinesischen Häfen über eine Minute. Erster Gegenhinweis: Der [JadeWeserPort](https://www.jadeweserport.de/wp-content/uploads/2024/11/JWP-Tiefgang-DE-Ausgabe20-255x370-07.pdf) nennt 22 bis 32 Bewegungen pro Stunde als Durchschnitt üblicher Brücken, also rund zwei bis knapp drei Minuten, und über 45 unter Idealbedingungen. Klären, was genau gemessen wird und wie Europa und China abschneiden. Außerdem: Bei Containern gibt es nur Krane.
- **Nicht hier:** Bahn und Lkw im Detail (R13), Schiffsklassen (R16).

### R03 Trockenes Schüttgut
**Frage:** Wie werden Erz, Kohle, Getreide, Soja, Dünger, Zement, Kies und Sand geladen, gelöscht und gelagert?
- Löschen: Greiferkran, Greiferbrücke, Becherwerk, Schnecken- und Bandentlader, pneumatischer Sauger, Selbstentlader. Laden: Schiffsbelader, Schüttrohr, Band, Kran. Mit Leistung in t/h und welches Gut wozu passt.
- Förderbänder: Länge, Breite, Steigung, Tempo, Kurven, Übergabetürme, Brücken über Straßen, abgedeckt oder offen. Wie frei lassen sie sich verlegen, wo braucht es Zwischenstationen?
- Lager: offene Halde, Halle, Rundlager, Silo. Absetzer und Schaufelradbagger, Radlader. Schüttwinkel und Platzbedarf je Tonne.
- Trennung der Sorten, Reinigung der Laderäume, Verbot bestimmter Vorladungen bei Lebens- und Futtermitteln.
- Staub, Selbstentzündung, Staubexplosion, Regen.
- **Zu prüfen:** Förderbandarme mit Saugrohr zum Entladen. Ein Schiff mit Kohle kann nicht direkt danach Soja laden. Feines Schüttgut wie Soja wird bei Regen nicht umgeschlagen.
- **Nicht hier:** Schrott (R08), Mahlen und Sieben (R11).

### R04 Vergleichsspiele: Zeit, Geld, Pleite, Mehrspieler
**Frage:** Wie lösen gute Aufbau- und Transportspiele die Probleme, die PORTSIM auch hat?
- Spiele: Cities: Skylines 1 und 2 (Schwerpunkt), Transport Fever 2, OpenTTD, Anno 1800, Factorio, Satisfactory, Workers & Resources, Planet Zoo oder Planet Coaster, Tropico 6. Dazu Hafenspiele wie Portscape und Port Control, soweit verfügbar.
- **Zeit:** Verhältnis von Uhr und Kalender zu sichtbarer Bewegung, Tempostufen, Beschwerden der Spieler darüber. Bei Cities: Skylines 1 und 2 genau: Wie viel schneller fahren Autos auf Stufe 3 wirklich, und wie viel schneller läuft die Uhr? PORTSIM soll auf jeder Stufe einzelne Fahrzeuge zeigen, die Verkehrsregeln einhalten.
  Ein erster Stand steht in [KONZEPT.md](../KONZEPT.md), Abschnitt 9. Bitte mit besseren Quellen prüfen.
- **Pleite:** Was passiert wirklich, gibt es ein Spielende, was sagen Spieler dazu? Erste Hinweise stehen in [KONZEPT.md](../KONZEPT.md), Abschnitt 6.
- **Fuhrpark:** Wie machen Spiele viele Fahrzeuge übersichtlich steuerbar? Zuteilung, Depots, Wartung, Anzeige von Mangel. Was wird schnell lästig?
- **Fremde Betriebe:** Wie lassen Spiele Firmen selbst wachsen, während der Spieler die Gestaltung behält?
- **Langzeitmotivation:** Was tun Spieler nach 20 und nach 100 Stunden?
- **Mehrspieler:** Wer darf was, wessen Geld, gemeinsame Zeitstufe, Bauvorschau der anderen, bekannte Probleme.
- **Verkehr:** Warum ist er in Cities: Skylines so beliebt, und was nervt daran?
- **Bauen und Deko:** Werkzeuge, die Schönbauer lieben, Baupläne, Mods, Workshop, Straßen- und Geländewerkzeuge.
- **Einstieg:** gute und schlechte Tutorials. **Wetter und Katastrophen:** wann sie bereichern, wann sie nerven.
- **Ergebnis:** je Thema ein Vergleich und eine klare Empfehlung.

### R05 Technik: Engine, Simulation, Mehrspieler, Workshop
**Frage:** Womit lässt sich das bauen, ohne später neu anfangen zu müssen? Nur Papier, kein Prototyp.
- Godot 4, Unity und Unreal für genau diese Lasten: Welt von mehreren Kilometern, 20.000 und mehr Container, hunderte Fahrzeuge, freie Kamera vom Boden bis zur Übersicht, formbares Gelände und Ufer, frei gezogene Straßen, Gleise und Bänder.
- Simulation getrennt vom Bild, mit gleichen Ergebnissen auf jeder Tempostufe. Alle Fahrzeuge bleiben auf jeder Stufe sichtbar und halten Verkehrsregeln ein. Bis zu welchem Zeitfaktor ist das mit hunderten Fahrzeugen machbar (Richtwert 30, Obergrenze suchen)? Welche Programmiersprache dafür?
- Koop für wenige Spieler (offiziell 4, die Technik soll 8 tragen; wo liegt je Verfahren die echte Grenze?) am selben Hafen, eine Kasse, eine Zeitstufe, alle mit gleichen Rechten, jeder mit eigener Kamera: Lockstep oder Host mit Abgleich, Nachteile, was von Anfang an stimmen muss.
- **Obergrenze:** Leon will einen Superhafen bauen können, der deutlich größer ist als jeder heutige. Shanghai schlägt laut R01 rund 55 Mio. TEU im Jahr um. Wie viele Fahrzeuge, Schiffe und Container wären das gleichzeitig, und was ist je Engine realistisch?
- **Zwei Uhren:** Der Kalender muss sich über eine einzige Zahl vom Betrieb lösen lassen, Startwert 1. Jede Dauer kennt ihre Uhr.
- Speicherstände, Versionswechsel, Mods, Maps im Steam-Workshop.
- Belegte Beispiele: veröffentlichte Spiele mit ähnlicher Last je Engine, bekannte Leistungsprobleme.
- Eignung für die Arbeit mit KI-Agenten, Lizenzen, Kosten, Windows und Mac.
- **Ergebnis:** begründete Empfehlung mit Risiken und eine Liste der Tests, die sie widerlegen könnten.

### R19 Fuhrpark: Fahrzeuge und Lagergeräte
**Frage:** Welche Fahrzeuge arbeiten in Container-, Schüttgut- und Stückguthäfen, was können sie, und wie sehen sie aus? Vorgezogen, weil der Fuhrpark für Leon essenziell ist und in R02 und R03 hier Lücken blieben.
- **Container:** Reach Stacker, Portalhubwagen, Portalkran auf Reifen und auf Schienen, automatischer Lagerkran, Leercontainerstapler, Zugmaschine mit Anhänger, autonomes Fahrzeug.
- **Schüttgut und Stückgut:** Radlader, Bagger, Umschlagbagger, Muldenkipper, Gabelstapler, Schwerlaststapler, selbstfahrende Schwerlastmodule, Kehrmaschine.
- **Rundherum:** Rangierlok, Zweiwegefahrzeug, Werkstattwagen, Tankwagen, Dienstfahrzeuge, Feuerwehr.
- Je Fahrzeug: Aufgabe, Maße, Tempo leer und beladen, Tragkraft, Fahrspur und Wendekreis, Antrieb, Personal, Größenklassen, typische Farben, bewegliche Teile, Warntöne.
- **Zusammenspiel:** Welches Gerät braucht welches andere? Wie viele je Kran? Was passiert bei zu wenigen?
- **Betriebshof:** Parken, Tanken, Laden, Werkstatt, Waschplatz. Wie viel Platz, wie oft Wartung, wie viele Fahrzeuge fallen gleichzeitig aus?
- **Weg der Zukunft:** Diesel, elektrisch, ferngesteuert, autonom, als Grundlage für den Skilltree.
- **Nicht hier:** Kaikrane (R02, R03), Fahrzeuge für RoRo, Flüssiggut und Straße (R06, R07, R13). R18 führt später alles zusammen.
- **Ergebnis:** ein Steckbrief je Fahrzeug und ein Vorschlag, welche 15 zuerst als Modell gebaut werden.

### R20 Oberfläche, Zonenwerkzeuge und Texte in anderen Spielen
**Frage:** Wie zeigen gute Aufbauspiele viele Informationen, wie zieht man dort Flächen auf, und wie schreiben sie? Zuerst [OBERFLAECHE.md](../OBERFLAECHE.md) und [TEXTE.md](../TEXTE.md) lesen.
- **Spiele:** Cities: Skylines 2, Anno 1800 und Anno 117, Transport Fever 2, Workers & Resources, Planet Zoo, Factorio, Crusader Kings 3 für Tooltips. Dazu ein bis zwei Spiele, deren Oberfläche oft kritisiert wird, mit den Gründen.
- **Aufbau:** Was steht oben, unten, am Rand, am Objekt? Wo liegen Übersichten und Verträge? Wie viele Werte sind dauernd sichtbar?
- **Größe und Dichte:** Schriftgrößen im Verhältnis zur Bildschirmhöhe, Skalierung in den Optionen, Beschwerden bei 1440p und 4K.
- **Kartenansichten:** Welche gibt es, wie sind Farben und Legende gelöst?
- **Zonen und Flächen:** Raster, Pinsel, Ecken, Einrasten, schräge Kanten, nachträgliches Ändern. Was loben und was kritisieren Spieler?
- **Fehlersuche:** Wie erfährt man die Ursache eines Problems, nicht nur, dass es eins gibt?
- **Texte:** typische Länge und Bauart von Knöpfen, Meldungen, Tooltips, Beschreibungen, Post und Einführung in deutschen Fassungen. Kurze Beispiele nur als Zitat unter 15 Wörtern, sonst Muster beschreiben. Woran erkennen Spieler KI-Texte, was wird daran kritisiert?
- **Stimmen aus der Spielwelt:** Kurznachrichten in Cities: Skylines (Chirper) und Ähnliches. Was nervt daran, was finden Spieler gut? Vorlage für den Hafenfunk.
- **Meilensteine:** Wie sind die Bildschirme aufgebaut, was wird freigeschaltet, wie wählt man neue Kartenfelder?
- **Bauhilfen:** Raster, Winkel, parallele Linien, gleiche Abstände, Pinsel und Pfad für Flächen.
- **Nicht hier:** Zeit, Geld, Pleite, Mehrspieler (R04).
- **Ergebnis:** je Thema ein Vergleich, eine Empfehlung und konkrete Änderungsvorschläge für die beiden Dokumente. Keine fremden Bilder ins Repo, nur Links.

## Aus dem Probelauf: was wir nicht weiter verfolgen

Stand 2026-12-27, Vorschlag von Claude nach Leons Hinweis, dass R03 schon zu tief geht.

| Offener Punkt | Entscheidung |
|---|---|
| Liste verbotener Vorladungen (R03) | weglassen. Im Spiel reicht die Sauberkeitsstufe: egal, normal, Lebensmittel |
| Dauer von Laschen und Lukendeckeln, Mehrleistung durch Doppelhübe (R02) | feste Annahme, kein Nachtrag |
| Bodenlasten, Schüttwinkel seltener Güter, Verflüssigung feuchter Erze (R03) | weglassen |
| Löschen, das zum Boden hin langsamer wird (R03) | weglassen, konstanter Durchschnitt (Leon) |
| Lebende Tiere (R01) | weglassen |
| Maße und Tempo der Fahrzeuge (R02) | R19 |
| Preise, Personal (R02, R03) | R14 |

## Welle 2: die übrigen Bereiche

### R06 Flüssiggut und Gas
**Frage:** Wie arbeiten Terminals für Rohöl, Kraftstoffe, Chemie, Speiseöl, LNG, LPG, Ammoniak und Wasserstoffträger?
- **Rahmen (Ergänzung 2026-12-27):** Tiefe hat fünf Stufen (6, 11,5, 14,5, 17 und 20 m, Konzept Abschnitt 3), bitte die nötige Stufe je Schiff nennen. Dazu zwei bis fünf Techniken für den Skilltree nach den vier Prüffragen in [R17](R17-zukunftstechnik-energie-umwelt.md), Abschnitt 5: Welchen Ärger löst sie, welchen neuen bringt sie mit?
- Ladearme, Schläuche, Pumpen im Schiff, Rohrleitungen, Anleger mit Dalben, schwimmende LNG-Terminals.
- Flüssiges CO₂ (aus R01, Abschnitt 9).
- Tanktypen, Auffangwannen, Sicherheitsabstände, Produktwechsel und Reinigung, Molch, Erwärmung, Kühlung.
- Tankschiff, Tankbinnenschiff, Kesselwagen, Tank-Lkw, Pipeline.
- **Zu prüfen:** Es gibt ähnlich viele Unterarten wie beim Schüttgut.
- **Nicht hier:** Raffinerie und Chemiewerk (R11), Betanken von Schiffen (R10).

### R07 RoRo, Autos, Fähren
**Frage:** Wie läuft Umschlag, bei dem die Ladung rollt?
- **Rahmen (Ergänzung 2026-12-27):** Tiefe hat fünf Stufen (6, 11,5, 14,5, 17 und 20 m, Konzept Abschnitt 3), bitte die nötige Stufe je Schiff nennen. Dazu zwei bis fünf Techniken für den Skilltree nach den vier Prüffragen in [R17](R17-zukunftstechnik-energie-umwelt.md), Abschnitt 5: Welchen Ärger löst sie, welchen neuen bringt sie mit?
- Autotransporter, Fähren, Frachtfähren mit Aufliegern, Rolltrailer für nicht fahrbare Güter, Eisenbahnfähren.
- Fahrerkolonnen und ihr Rücktransport, Autos pro Stunde, Aufstellung im Lager, mehrstöckige Parkhäuser, Aufbereitung vor der Auslieferung.
- Rampen am Schiff und am Kai, Tidehub, Laden von Elektroautos, Brandgefahr.
- **Zu prüfen:** Autotransport ist sehr personalintensiv. Auf solche Schiffe passen auch Traktoren, Lkw und oft Züge. Schiff und Verfahren sind fast immer gleich.
- **Nicht hier:** Passagiere der Fähren (R09).

### R08 Stückgut, Stahl, Holz, Schwerlast, Schrott
**Frage:** Wie wird umgeschlagen, was in keinen Container und auf keine Halde passt?
- **Rahmen (Ergänzung 2026-12-27):** Tiefe hat fünf Stufen (6, 11,5, 14,5, 17 und 20 m, Konzept Abschnitt 3), bitte die nötige Stufe je Schiff nennen. Dazu zwei bis fünf Techniken für den Skilltree nach den vier Prüffragen in [R17](R17-zukunftstechnik-energie-umwelt.md), Abschnitt 5: Welchen Ärger löst sie, welchen neuen bringt sie mit?
- Sackware, Paletten, Fässer, Papier, Stahlrollen, Bleche, Rohre, Stammholz, Schnittholz, Windkraftteile, Transformatoren, Maschinen.
- Gekühltes Obst als Stückgut, Offshore-Basis für Windparks (aus R01, Abschnitt 9).
- Krane, Anschlagmittel, Stapler, Hallenlager, selbstfahrende Schwerlastmodule, Schwimmkran.
- Schrott: Sorten, getrennte Haufen, Greifer und Magnet, Schere und Schredder, Prüfung auf Strahlung, Brandgefahr.
- **Zu prüfen:** Schrotthäfen lagern getrennt nach Stahl, Edelstahl, Aluminium, Kupfer.

### R09 Passagiere: Kreuzfahrt, Fähre, Tourismus
**Frage:** Wie kommen tausende Menschen an einem Tag durch einen Hafen?
- **Rahmen (Ergänzung 2026-12-27):** Tiefe hat fünf Stufen (6, 11,5, 14,5, 17 und 20 m, Konzept Abschnitt 3), bitte die nötige Stufe je Schiff nennen. Dazu zwei bis fünf Techniken für den Skilltree nach den vier Prüffragen in [R17](R17-zukunftstechnik-energie-umwelt.md), Abschnitt 5: Welchen Ärger löst sie, welchen neuen bringt sie mit?
- Wechseltag eines großen Kreuzfahrtschiffs mit Zeitplan: Ankunft, Ausschiffung, Gepäck, Proviant, Abfall, Treibstoff, Einschiffung.
- Aufbau eines Terminals, Kontrolle, Gangways, Busse, Taxis, Parkplätze, Bahn. Unterschied zwischen Start- und Zwischenhafen.
- Fährpassagiere mit und ohne Auto, Landstrom.
- Hafenrundfahrten, Museumsschiffe, Aussichtspunkte, Hotels, Gastronomie.

### R10 Schiff als Kunde: Werft, Yachthafen, Marine, Behörden
**Frage:** Was passiert dort, wo es um das Schiff selbst geht und nicht um seine Ladung?
- Werft: Trockendock, Schwimmdock, Schiffslift, Helling. Reparatur, Neubau, Umbau, Anstrich mit typischer Dauer und Ablauf.
- **Docks genau (Leon wichtig):** Maße, Aussehen und Ablauf beim Ein- und Ausdocken, vor allem die Anlagen von Blohm+Voss gegenüber den Landungsbrücken in Hamburg. Was gehört zwingend neben ein Dock, was lässt sich frei anordnen? Es geht darum, dass der Spieler das Dock setzt und die Werft den Rest ergänzt.
- Yachthafen: Stege, Liegeplätze, Kran, Winterlager, Einnahmen.
- Fischereihafen (aus R01, Abschnitt 9): Liegeplätze, Auktionshalle, Eis, Verarbeitung. Passt er zum kleinen alten Tutorial-Hafen?
- Marine: Aufbau eines Stützpunkts nur aus öffentlichen, allgemeinen Quellen. Nutzt oder kostet sie einen Hafen? Marine als Kunde ziviler Werften.
- Liegeplätze für Polizei, Zoll, Feuerlöschboote, Schlepper, Lotsen.
- Versorgung der Schiffe: Treibstoff, Wasser, Proviant, Abfall, Landstrom.
- **Zu prüfen:** Kraftstoff ist die Ausnahme von der Regel, dass alles wieder hinaus muss.

### R11 Industrie im Hafen
**Frage:** Welche Betriebe sitzen am Wasser, was geht hinein, was kommt heraus?
- **Rahmen (Ergänzung 2026-12-27):** Tiefe hat fünf Stufen (6, 11,5, 14,5, 17 und 20 m, Konzept Abschnitt 3), bitte die nötige Stufe je Schiff nennen. Dazu zwei bis fünf Techniken für den Skilltree nach den vier Prüffragen in [R17](R17-zukunftstechnik-energie-umwelt.md), Abschnitt 5: Welchen Ärger löst sie, welchen neuen bringt sie mit?
- Raffinerie, Chemie, Stahlwerk, Kupferhütte, Aluminium, Erzaufbereitung, Kies- und Splittwerk, Zement, Ölmühle, Getreidemühle, Dünger, Papier, Kraftwerk, Recycling, Lagerlogistik.
- Je Betrieb: Eingang, Ausgang, Nebenprodukte mit Mengenverhältnis, Fläche, Anschlüsse, Schiffe pro Woche.
- Mögliche Ketten im Hafen, bei denen der Ausgang des einen der Eingang des anderen ist.
- **Zu prüfen:** Raffinerien in Rotterdam direkt im Hafen, Erzbrecher und Kieswerke am Kai.

## Welle 3: was alles verbindet

### R12 Wasser und Hafenbau
**Frage:** Wie kommt ein Schiff sicher an den Kai, und wie entsteht ein Hafen baulich?
- Ansteuerung, Fahrrinne, Tonnen und Bojen, Leuchtfeuer, Verkehrszentrale, Lotsen, Schlepper (wann wie viele), Festmacher, Wendebecken, Schleusen, Brückenhöhen.
- Tiefgang, Gezeitenfenster, Baggern, Strömung, Wind, Nebel, Eis.
- Formen: Hafenbecken, Kaizunge, Anleger, Dalben, Einschnitt mit Kranen auf beiden Seiten. Richtige Begriffe klären.
- Kaimauern und ihre Tiefe, Fender, Poller, Kranschienen. Landgewinnung und Abgrabung: Ablauf, Dauer, Kosten, Setzung des Bodens.
- Umschlag auf dem Wasser zwischen Schiffen, wartende Schiffe an Dalben und auf Reede (aus R01, Abschnitt 9).
- Liegeplatzplanung: feste Plätze oder freie Kaikante, Abstände zwischen Schiffen, Planungsregeln.
- **Wann passt ein Schiff in den Hafen? (Ergänzung 2026-12-27)** Im Spiel begrenzt keine Stufe die Schiffsgröße, sondern nur der Hafen selbst: Wassertiefe, Kailänge, Wendeplatz, Reichweite der Krane. Gebraucht werden einfache Faustregeln je Schiffslänge und Tiefgang: Reserve unter dem Kiel, Breite der Fahrrinne, Durchmesser des Wendekreises, Zahl der Schlepper.
- **Baggern als Spielmechanik:** Wie schnell verschlickt ein Becken, wie oft wird nachgebaggert, welche Baggerschiffe sieht man dabei?
- **Zu prüfen:** Hamburg wird für die größten Containerschiffe wegen der Elbtiefe schwieriger. In China entstehen ganze Häfen auf aufgeschüttetem Land. Größte Containerschiffe können in Deutschland nur Hamburg und Bremerhaven anlaufen (laut [IHK Oldenburg](https://www.ihk.de/oldenburg/geschaeftsfelder/unsereregion/infrastruktur/haefen/seehafen-wilhelmshaven-jadeweserport-3184130) auch Wilhelmshaven).

### R13 Bahn und Straße
**Frage:** Wie kommt die Fracht aus dem Hafen, und warum staut es sich?
- Hafenbahn: Vorstellgruppe, Ladegleis, Rangieren, Zuglänge, Weichen, Radien, Steigungen, Oberleitung, Strecken- und Rangierlok, Wagentypen, Dauer der Zugbehandlung.
- Lkw: Voranmeldung, Tor, Wartezeit, Spitzenzeiten, Vorstauflächen, Fahrzeugtypen, Gefahrgut- und Schwerlastrouten.
- Straßennetz im Hafen: Breiten, Kurvenradien, Kreuzungen, Verkehrsregeln, Bahnübergänge, bewegliche Brücken.
- Tankstellen, Raststätten, Lenk- und Ruhezeiten.
- Binnenschiff als Zubringer. Anteile der Verkehrsträger in echten Häfen.
- **Entlastung in Zahlen (Ergänzung 2026-12-27):** Wie viele Lkw ersetzt ein Güterzug oder ein Binnenschiff, je Frachtart? Wichtig für den Superhafen, in dem Lkw den Verkehr und die Rechenzeit bestimmen.

### R14 Betrieb, Personal, Behörden, Geld
**Frage:** Wer arbeitet im Hafen, wer betreibt was, und womit wird Geld verdient?
- Rollen: Hafenbehörde, Terminalbetreiber, Reederei, Spedition, Makler. Betreibermodelle.
- Berufe, Schichten, Ausbildung, Einfluss guter Leute auf die Leistung.
- Wartung und Lebensdauer von Kranen, Fahrzeugen, Belägen, Schiffsanstrichen in echten Zeiträumen, für die Abnutzung im Spiel.
- Zoll, Wasserschutzpolizei, Feuerwehr, Hafenkapitän: Aufgaben, typische Einsätze, Wege.
- **Wie verdient ein Hafen genau Geld, je Hafenart?** Die Einzelheiten je Fracht stehen in R02 bis R11, hier der Vergleich und das Gesamtbild: wann wird abgerechnet, welche Mindestmengen, Rabatte und Strafen gibt es? Im Spiel soll nicht jeder Container sofort Geld bringen.
- Pacht und Ansiedlung: Was zahlen Betriebe im Hafen, was bringen sie sonst (Fracht, Schiffe)?
- Zählweisen: Warum lassen sich Duisburg und Hamburg nicht direkt vergleichen (aus R01)?
- Offen aus R02 und R03: Kaufpreise für Krane, Entlader und Bänder, Umschlagpreise je Tonne, Personal je Schicht.
- Einnahmen und Kosten: Hafengeld, Umschlagpreise, Lagergeld, Vertragsstrafen, Preise für Krane, Kaimauern, Fahrzeuge.
- **Kosten rund ums Wasser (Ergänzung 2026-12-27):** Tiefe ist eine Kernmechanik (Konzept, Abschnitt 3). Wie verhalten sich die Kosten für Vertiefen, Halten der Tiefe und Kaimauer zu den Einnahmen eines Terminals? R12 hat dazu schon Zahlen.
- **Größenordnungen für das Spiel:** Was bringt ein Schiff ungefähr ein, was kostet der Betrieb in derselben Zeit, wie lange dauert es, bis sich eine Containerbrücke bezahlt macht? Verhältnisse sind wichtiger als genaue Preise.
- Verträge laufen im Spiel unbefristet (Leon). Interessant ist deshalb, warum Reedereien kündigen und wie sie sich vorher bemerkbar machen.
- Verträge zwischen Reederei und Terminal: Laufzeit, Zeitfenster, was bei Verspätung passiert, warum Reedereien wechseln.
- **Zu prüfen:** Hafenbetreiber betreiben die Terminals meist nicht selbst. Häfen haben teils eine Monopolstellung.

### R15 Echte Häfen und Kartendaten, zuerst Hamburg
**Frage:** Welche Häfen eignen sich als Map, und woher kommen legal die Umrisse?
- Hamburg im Detail: Fläche, Becken, Tiefen, Tidehub, Brücken, Terminals, Bahn, Autobahn. Welcher Ausschnitt eignet sich als Startareal, welcher als erste Ausbaustufe? Wie groß ist die ganze Map in Kilometern?
- Steckbriefe: Rotterdam, Antwerpen, Bremerhaven, Duisburg, New York, Shanghai. Dazu ein kleiner alter Seehafen als Vorbild für den Tutorial-Hafen.
- Datenquellen für Ufer, Tiefen, Höhen, Gleise: offene Daten der Stadt Hamburg, Copernicus, OpenStreetMap, amtliche Seekarten. Je Quelle Lizenz, Pflichten bei einem verkauften Spiel, erlaubte Ableitung.
- Gebraucht wird nur die Wasserkante: wo ist Land, wo ist Wasser. Gibt es sie fertig als amtliche Vektordaten im echten Maßstab, sodass niemand etwas abzeichnen muss? Startpunkt: [Gewässer Hamburg aus ATKIS](https://inspire-geoportal.ec.europa.eu/srv/api/records/A1AA2D5C-1729-417B-8F56-5848A7229C2B) unter Datenlizenz Deutschland Namensnennung 2.0. Für die Niederlande gibt es [Wasserflächen](https://api.pdok.nl/lv/bgt/ogc/v1/collections/waterdeel?f=html) samt Hafenbecken und [Tiefen der Rotterdamer Zufahrt](https://data.overheid.nl/dataset/54524-bathymetrie-nederland---binnenwateren-1-mtr--rws-zee-en-delta-zeetoegangsgeul-rotterdam) als offene Daten. Wie sieht es in Belgien, den USA und China aus? Zum Vergleich die [Bedingungen von Google Maps](https://google.com/intl/en/help/terms_maps.html).
- Welche Häfen braucht man mindestens als Ziele, damit das Netz glaubwürdig wirkt?
- **Sonderbauwerke (Ergänzung 2026-12-27):** besondere Bauwerke in echten Häfen, die zum Hafen gehören: Brücken, Kreuzfahrtterminals, Leuchttürme, Museumsschiffe, alte Krane, Speicher, Denkmäler. Je Stück Ort, Maße, was es besonders macht. Dazu die Rechtslage: Was darf ein verkauftes Spiel zeigen, was nur als eigener Entwurf in ähnlicher Art?

### R16 Schiffsklassen, Reedereien, Containeranbieter
**Frage:** Welche Schiffe und Firmen prägen das Bild, und wie verfremdet man sie sauber?
- Schiffsklassen je Frachtart mit Länge, Breite, Tiefgang, Höhe, Kapazität, Tempo, Besonderheiten. Auswahl von 100 Schiffen, die zusammen ein glaubwürdiges Bild ergeben, von der Barkasse bis zur Evergreen-A-Klasse.
- **Je Klasse, was der Hafen dafür braucht (Ergänzung 2026-12-27):** nötige Wassertiefe voll und teilbeladen, Kailänge, Reichweite der Krane. Dazu, ab welcher Hafengröße so ein Schiff in echt kommt. Leon möchte 400-m-Schiffe nicht erst am Ende des Spiels sehen. Wie Schiffe manövrieren und wie viele Schlepper sie brauchen, gehört zu R12.
- Reedereien, Leasingfirmen für Container, Bahnbetreiber, Kranhersteller: Farben, Bedeutung, Fahrtgebiete.
- Verfremdung: worauf es bei Namen, Farben, Logos und Schiffsformen ankommt, Beispiele aus anderen Spielen. Allgemeine Einordnung, keine Rechtsberatung.
- Häufigkeit der Containerfarben auf echten Fotos, als Anteil.

### R17 Zukunftstechnik, Energie, Umwelt
**Frage:** Welche Technik gehört in den Skilltree, und wie wird Umwelt zum guten Spielthema?
- Autonome Terminals und Fahrzeuge, ferngesteuerte Krane, Drohnen, digitale Planung, automatisches Festmachen, autonome Schiffe. Je Technik: Stand heute, Nutzen, Voraussetzung, Nachteil.
- Landstrom, elektrische Geräte, Wind, Solar, alternative Schiffskraftstoffe.
- Umwelt: Auflagen, Lärm, Staub, Baggergut, Ausgleichsflächen, Unfälle. Was davon ergibt Entscheidungen, was wäre nur lästig?
- **Rahmen (Ergänzung 2026-12-27):** Technik steckt im Skilltree, z. B. Containerbrücken, Schlepper, größere Geräte und Automatisierung. Meilensteine bringen Felder und Geld. Schiffsgrößen werden nirgends freigeschaltet, sie hängen an Tiefe, Kai, Wendeplatz und Kranen. In einem Spielstand lässt sich am Ende alles freischalten.
- Je Technik auch: Welches Problem des Spielers löst sie, und welches neue bringt sie mit? Eine Stufe, die nur Prozente erhöht, ist langweilig.
- Ergebnisse aus R10, R12, R13, R19 und R20 nutzen, nicht neu recherchieren.
- **Ergebnis:** Entwurf eines Technikbaums als Vorschlag.

## Welle 4: zusammenführen

### R18 Gesamtkatalog: Fahrzeuge, Geräte, Geräusche
**Frage:** Was bewegt sich alles im Hafen, und wie klingt es?
- **Ergänzung 2026-12-27:** Wie kommen große Geräte in den Hafen, z. B. fertige Containerbrücken per Schiff? Welche wenigen Baumaschinen reichen für eine Bauanimation (Konzept, Abschnitt 3)?
- Alle Geräte und Fahrzeuge aus R02 bis R17 in einer Liste ohne Doppelte, mit einheitlichen Maßen und Leistungen. Lücken schließen, Widersprüche klären.
- Reihenfolge für den Modellbau nach Häufigkeit und Sichtbarkeit.
- Je Gerät Geräusche: Motor, Warnton, Hydraulik, Aufsetzen, Hupe, Funk. Dazu Klangbild je Bereich, bei Tag und Nacht.
- Freie Klangquellen mit Lizenz und was man selbst aufnehmen müsste.

**Ergänzung zu R18 (2026-12-30):** R18 nennt alles, was selbst fährt oder schwimmt, auch Hafenmobilkran, Portalhubwagen und Reifenportalkran. Was fest steht oder auf Schienen läuft, gehört in R23.

## Welle 5: Bauen (2026-12-30)

Anlass ist die dritte Fassung von Etappe 5. Zuerst [BAUEN.md](../BAUEN.md) lesen, die Regeln dort sind Vorschläge und sollen geprüft werden.

### R21 Baumodus: Wie sich Bauen gut anfühlt
**Frage:** Wie verhalten sich Bauwerke beim Setzen, Ändern und Abreißen in guten Aufbauspielen, und was macht Spieler dabei wütend?
- **Spiele:** Cities: Skylines 1 und 2, Anno 1800 und 117, Planet Zoo und Planet Coaster 2, Transport Fever 2 und 3, Workers & Resources, Factorio, Satisfactory, Manor Lords, Two Point Museum. Dazu die Hafenspiele Portscape und Port Control.
- **Ablauf je Spiel:** auswählen, Vorschau, einrasten, drehen, setzen, ändern, verschieben, abreißen, rückgängig. Wie viele Klicks, was steht an der Maus?
- **Was ändert sich beim Setzen an Nachbarn,** und was nie? Wer besitzt automatisch Erzeugtes, und lässt es sich abreißen?
- **Aufgezogene Flächen mit Innenleben:** Parkplätze, Industriegebiete, Felder, Lagerhöfe. Wie entstehen Gassen, was passiert bei schrägen und zu kleinen Flächen?
- **Ablehnen oder bauen lassen?** Welche Spiele lassen Fehler zu und zeigen sie danach? Was sagen Spieler dazu?
- **Hilfslinien:** wie viele, wann, wie stark, und ab wann sie stören.
- **Bauwerke an der Uferkante:** Wie schneiden Spiele das Gelände, wo klappt es nicht?
- **Baumenü:** Gruppen, Stufen, Größen und Varianten eines Bauwerks. Wie viele Einträge sind ohne Suchen erträglich?
- **Zu prüfen:** jede Grundregel aus BAUEN.md, Abschnitt 3, mit Beispiel und Gegenbeispiel.
- **Nicht hier:** Straßen (R22), Oberfläche allgemein (R20).
- **Ergebnis:** je Regel bestätigt, geändert oder verworfen, dazu fehlende Regeln und eine Prüfliste, mit der ein Agent einen Baumodus an Bildern beurteilen kann.

### R22 Straßen: Werkzeug, Netz und Katalog
**Frage:** Wie baut man Straßen, die sich so gut ziehen lassen wie in Cities: Skylines, und welche braucht ein Hafen?
- **Werkzeug:** gerade, Bogen, freie Kurve, fortlaufend, parallel, Ersetzen und Aufwerten. Einrasten an Punkt, Linie, Winkel, Länge. Verhalten bei sehr spitzen Winkeln, sehr kurzen Stücken und dicht nebeneinander liegenden Straßen.
- **Netz:** Knoten und Stücke. Was passiert beim Kreuzen, Teilen, Abreißen und Zusammenfügen? Welche Nachbarn ändern sich dabei und welche nicht?
- **Kreuzungen:** wie ihre Form entsteht, Abbiegespuren, Ampeln, Kreisverkehr. Was Mods wie Node Controller, Move It, Traffic Manager und Road Builder ergänzen und was das über Lücken im Grundspiel sagt.
- **Technik dahinter:** öffentlich dokumentierte Verfahren für Kurven, Versatz, Kreuzungsflächen und Geländeanpassung. Freie Beispiele mit Lizenz.
- **Katalog für den Hafen:** alle Straßenarten von der schmalen Betriebsstraße bis zur vierspurigen Zufahrt, Einbahn, Schwerlast, Bahnübergang, Brücke, Rampe, Tunnel, Rad- und Fußweg. Je Art Breite, Radien, Tempo, Belag, Ränder, Laternen, Kosten im Verhältnis. Maße aus R13 nutzen.
- **Straßen im Terminal:** Was ist dort in echt gebaut, was nur aufgemalt, was gar nicht vorhanden?
- **Ergebnis:** Regeln für das Werkzeug, eine Tabelle aller Straßenarten in drei Ausbaustufen (Demo, erste Version, später) und eine Liste schwieriger Fälle zum Testen.

### R23 Baukatalog: Alles, was man bauen kann
**Frage:** Was steht am Ende im Baumenü, in welchen Größen und Stufen?
- Grundlage sind R01 bis R17. Nur Lücken neu recherchieren.
- **Alles, was fest steht oder auf Schienen läuft:** Kaimauern, Anleger, Dalben, Containerbrücken, Portalkrane, Lagersysteme, Silos, Tanks, Hallen, Bänder, Tore, Betriebshof, Werkstatt, Verwaltung, Bahn, Docks, Versorgung, Sicherheit, Licht, Zäune, Deko.
- **Containerbrücken genau (Leon wichtig):** vom kleinen Feederkran bis zur größten Brücke. Je Größe Ausleger, Spurweite, Höhe, Schiffsbreite, Leistung, Gewicht, nötige Kaimauer. Ebenso Portalkrane im Lager.
- Je Eintrag: Zweck, Maße, Größen oder Varianten, was es braucht (Kai, Straße, Strom, Tiefe), was es bewirkt, Kosten im Verhältnis, Quelle im Research.
- **Einteilen:** aufziehen, einzeln setzen, als Linie ziehen, Zubehör an etwas anderem.
- **Stufen sinnvoll machen:** Wo ist eine zweite Größe eine echte Entscheidung, wo nur Füllstoff? Offen aussprechen.
- **Baumenü:** Vorschlag für Gruppen und Reihenfolge, Zuordnung zu Meilenstein, Skilltree oder von Anfang an, passend zu KONZEPT.md, Abschnitt 5.
- **Nicht hier:** alles, was selbst fährt oder schwimmt (R18), Straßen (R22).
- **Ergebnis:** Gesamttabelle und die 30 wichtigsten Einträge für die erste Version.

### R24 Grundrisse echter Containerterminals
**Frage:** Wie sind kleine, mittlere und große Terminals aufgeteilt, und wie fahren die Fahrzeuge darin?
- Zwei kleine, zwei mittlere und zwei große Terminals mit verschiedenen Lagersystemen, auch schräge oder verwinkelte.
- **Maße:** Kai bis erste Stapelreihe, Fahrstreifen unter und hinter den Kranen, Gassen, Blocklänge, Weg zum Tor, Abstellflächen. Anteil von Lager, Verkehr und Rest.
- **Verkehr:** Einbahn oder beide Richtungen, aufgemalte Spuren, freie Fahrt, Wendestellen, Trennung von Lkw und Terminalfahrzeugen, Überholen, Warten.
- **Zu prüfen:** Innerhalb eines Terminals fahren Fahrzeuge weitgehend frei über die Fläche (Leon). Eine Zugmaschine hält dort, wo umgeladen wird, ohne gebaute Bucht.
- **Typische Planungsfehler** und woran man sie im Betrieb merkt.
- Vorhandenes aus R02 und R19 nutzen. Keine fremden Luftbilder ins Repo, nur Links und eigene schematische Skizzen.
- **Ergebnis:** Faustregeln in Metern fürs Spiel, höchstens eine Seite, und drei Grundrisse, die sich als Testhafen nachbauen lassen.
