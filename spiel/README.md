# PORTSIM: das Spiel

Stand: Etappe 5, zweite Fassung, aus [docs/DEMO.md](../docs/DEMO.md). Du baust auf leerem Gelände einen eigenen Hafen oder baust den fertigen um, während der Betrieb läuft. Der fertige Hafen hat zwei Frachten nebeneinander. Container: zwei Mobilkrane, sechs Zugmaschinen, vier Reach Stacker, Lkw holen ab. Kies: ein Mobilkran mit Greifer, eine Halde, ein Radlader, Kipper holen ab. Der Hafen plant selbst, wohin jeder Container kommt und wer ihn fährt.

## Bauen und starten (Windows)

Gebraucht werden das .NET SDK 10 und Godot 4.8 in der .NET-Fassung samt Exportvorlagen.

```powershell
powershell -ExecutionPolicy Bypass -File spiel\bauen.ps1 -Godot <Pfad zu Godot_v4.8-stable_mono_win64_console.exe>
```

Liegt Godot neben dem Repo im Ordner `werkzeuge`, geht es auch ohne `-Godot`. Das fertige Spiel ist danach `spiel/build/PORTSIM.exe`. Läuft es gerade, ist die Datei gesperrt. Mit `-Ziel <Ordner>` baut man dann woandershin.

## Bedienung

| Was | Womit |
|---|---|
| Bewegen | W A S D oder Pfeile, mit Umschalt schneller. Oder mittlere Maustaste ziehen |
| Drehen und neigen | Rechte Maustaste ziehen, oder Q E und R F |
| Zoomen | Mausrad, geht auf die Stelle unter dem Zeiger zu |
| Übersicht | Pos1 |
| Auskunft | Linke Maustaste auf Container, Fahrzeug, Kran, Reach Stacker, Radlader, Halde oder Schiff |
| Woran liegt es? | Etwas Wartendes anklicken. Unter „Woran es liegt“ steht, wer im Weg ist, bis zur Ursache. Ein Klick auf eine Zeile springt hin |
| Angeklicktem folgen | V, oder „Folgen“ in der Auskunft. Schieben der Karte beendet es |
| Einem Container vom Schiff bis zum Kartenrand folgen | N |
| Tempo | 1 2 3 4, Leertaste für Pause |
| Leeres Gelände oder fertiger Hafen | Menü, „Neuer Hafen“ |
| Bauen | Werkzeug unten wählen, dann linke Maustaste. Rechte Maustaste oder Esc geht einen Schritt zurück |
| Einrasten, Winkel, Raster | Schalter über der Bauleiste. Strg halten schaltet das Einrasten kurz aus |
| Draufsicht | O |
| Rückgängig | Strg Z |
| Abreißen | Werkzeug „Abreißen“, oder anklicken und Entf |
| Umbenennen, Abriss zurücknehmen | Anklicken, dann in der Auskunft |
| Raster | G (Linien alle 100 m, nah dran alle 10 m) |
| Schnell speichern, schnell laden | F5, F9 |
| Stapelregel umschalten, zum Vergleich | Menü, Einstellungen, „Container stapeln“ |
| Messwerte | F3 |
| Auskunft schließen, sonst Menü | Esc |
| Hilfe | F1 |
| Nur zum Testen: eine Stunde weiter | T |

Die Stufen laufen 1-, 5-, 15- und 30-mal so schnell wie in echt. Ein ganzer Spieltag dauert auf Stufe 4 also 48 Minuten.

Spielstände und Messwerte liegen unter `%APPDATA%\PORTSIM`.

## Einen Hafen bauen

Diese Reihenfolge führt zum ersten abgeholten Container:

1. **Kaimauer** am Ufer ziehen, Ecke für Ecke. Ein zweiter Klick auf die letzte Stelle baut sie. Ein Schiff braucht 100 m gerade Kante. Das Hafenbecken davor entsteht von selbst.
2. **Terminal** als Fläche dahinter aufziehen, Ecke für Ecke.
3. **Straßen** von der Landstraße zum Kai und als Schleife durch das Terminal. Kreuzungen entstehen von selbst. Eine Straße bis zum Kartenrand ist ein weiterer Anschluss.
4. **Mobilkran** an die Kaimauer. Hinter ihm muss eine Straße verlaufen. Ein zweiter daneben hilft am selben Schiff.
5. **Containerlager** und **Abstellplatz** entlang einer Straße ziehen. Beim Lager bestimmt die Maus danach die Tiefe.
6. **Zugmaschinen** auf den Abstellplatz, **Reach Stacker** an ein Lager.
7. **Tor** auf die Straße zum Terminal.

Für Kies: ein Greiferkran, in seiner Reichweite eine Halde, dazu eine Straße. Der Radlader kommt mit der Halde.

Oben links steht, was dem Hafen noch fehlt. Geht etwas nicht, steht der Grund am Zeiger.

| Regel | Wert |
|---|---|
| Straße | ab 46 m, Kreuzungen mindestens 26 m auseinander, Winkel ab 40° |
| Terminal | ab 2.000 m², 3 bis 40 Ecken, keine Selbstüberschneidung |
| Kaimauer | bis 1.500 m, höchstens 20 Punkte, von Ecke zu Ecke ab 10 m |
| Containerlager | ab 7 Container Länge, 2 bis 14 Reihen, 1 bis 5 Lagen |
| Halde | 40 bis 240 m lang, 26 bis 60 m tief, höchstens 7,5 m hoch |
| Mobilkran | 10 m vom Ende der Kante, 72 m bis zum nächsten, mit Greifer 40 m |

**Abriss:** Leeres verschwindet sofort. Alles andere wird vorgemerkt, nimmt nichts Neues mehr an und verschwindet, sobald es leer ist. „Rückgängig“ und „Doch behalten“ nehmen den Abriss zurück.

**Straßenabschnitte:** „Abreißen“ nimmt bei Straßen nur das Stück zwischen zwei Kreuzungen.

**Vereinfacht:** Krane bleiben an ihrer Stelle, Schiffe liegen nicht um eine Ecke. Je Gasse arbeiten höchstens zwei Reach Stacker, und zwei erst ab 100 m Länge. Quer liegende Stellplätze gibt es nur im fertigen Hafen. Bauen kostet nichts, Preise kommen in Etappe 7. Wird mehr gebracht, als der Hafen schafft, staut es sich.

## Aufbau

| Ordner | Inhalt |
|---|---|
| `simulation/` | Der Hafen selbst. Reines C# ohne Godot, rechnet nur mit ganzen Zahlen (Millimeter, Millisekunden) in Takten von 500 ms |
| `godot/` | Bild und Bedienung. Liest die Simulation und schickt ihr Befehle, ändert sie aber nie direkt |
| `inhalte/` | Als Dateien: Karten, der fertige Hafen, das leere Gelände, Einstellungen und in `betrieb.json` Fahrzeuge, Geräte und Fahrpläne |
| `pruefung/` | Die Prüfungen der Simulation |

Regeln für den Code:

- Jede Änderung am Hafen läuft als `Befehl` über `Welt.Gib`.
- Gebautes ist eine Liste von Bauwerken mit Punkten und Zahlen. Straßennetz, Buchten, Liegekanten und Gassen werden nach jedem Umbau daraus neu berechnet, der laufende Betrieb zieht um. Auch der fertige Hafen entsteht so.
- Jeder neue Wert der Simulation gehört in `Zustand`. Daraus entstehen Spielstand und Prüfsumme zugleich. Wer einen Wert vergisst, fällt durch die Prüfung.
- In `simulation/` gibt es keine Kommazahlen, keinen Zufall ohne eigenen Startwert, keine Rechneruhr und keine Threads. Der Bau bricht sonst ab.

## So läuft der fertige Hafen

- Etwa alle zwei Stunden kommt ein Containerschiff mit 30 bis 42 Containern (40 Fuß). Ist am Kai kein Platz oder fährt davor gerade ein anderes, wartet es.
- Ein Schiff liegt dort, wo Krane jede seiner Ladestellen erreichen und Zeit haben, und rückt dicht an den Nachbarn oder das Ende der Mauer. Erreichen es mehrere Krane, teilen sie sich die Ladung. Zwischen zweien bleiben zwei Ladestellen Abstand, und sie überholen einander nicht.
- Der Kran legt jeden Container auf eine Zugmaschine. Die fährt zu einem der vier Blöcke, dort nimmt ihn ein Reach Stacker ab.
- Zugmaschinen ohne Arbeit stehen nebeneinander auf dem Abstellplatz im Südwesten. Legt ein Schiff an, fährt los, wer am längsten steht.
- Reach Stacker gehören zum ganzen Terminal. Wer am schnellsten da sein kann, übernimmt den nächsten Auftrag und wechselt dafür über einen der beiden Quergänge den Block.
- Am Lager und unter dem Kran wird neben der Straße gehalten, in Buchten. Alle anderen fahren vorbei.
- Das Lager hat 312 Plätze und ist im Mittel zu rund 80 % voll. Je Block bleiben sechs Plätze frei, damit immer umgestapelt werden kann.
- 4 bis 26 Stunden nach dem Erscheinen des Schiffs wird der Container abgeholt. Den Termin kennt der Hafen, der Lkw kommt aber bis zu 45 Minuten früher oder später.
- Etwa alle acht Stunden kommt ein Kiesschiff mit 1.900 bis 2.500 t. Der Greifer fasst 12 m³, also rund 18 t, und ist nicht jedes Mal ganz voll.
- Der Kran schüttet auf den Grat der Halde. Erst wächst ein Berg vor ihm, danach ein Rücken nach beiden Seiten, höchstens 7,5 m hoch. Ist kein Platz mehr, wartet er.
- Im Schnitt alle fünf Minuten kommt ein Kipper, solange genug Kies da ist. Der Radlader belädt ihn mit rund vier Schaufeln auf 25,5 bis 27 t. Die erste Schaufel nimmt er schon, bevor der Kipper steht.
- Fahrzeuge achten Vorfahrt, fahren nur in eine Kreuzung, wenn dahinter Platz ist, und lösen Warteringe auf, indem eines ausweicht.
- Zu jeder Wartezeit gibt es einen Grund. `Ursachen.Kette` folgt ihm von einem zum nächsten, bis jemand selbst auf niemanden mehr wartet.
- Was gebaut ist, steht in `inhalte/haefen/demo.json`, Fahrpläne, Geräte und Fahrzeuge für jeden Hafen in `inhalte/betrieb.json`. Welche Reihenfolge von Geräten eine Ware durchläuft, steht noch fest im Code.

Spielstände aus früheren Fassungen lassen sich nicht mehr laden, auch nicht aus der ersten Fassung von Etappe 5.

### Schüttgut

- Eine `Lieferung` kennt alle Orte, an denen etwas von ihr liegt. Nur `Hafen.Verschiebe` bewegt Mengen, und nie mehr, als da ist. Schiff, Kran, Halde, Radlader und Kipper führen ihre Menge zusätzlich selbst. Die Prüfung vergleicht beides in jedem untersuchten Takt.
- Die `Halde` ist ein Raster aus Feldern von 2 × 2 m, jedes mit seiner Menge in kg. Die Höhe folgt aus der Dichte (1.500 kg/m³). Liegt ein Feld steiler als 40° über dem nächsten, rutscht etwas nach.
- Wird abgeholt, geht die älteste Lieferung zuerst.

### Die Planung

Es sind einfache Regeln, keine Suche nach der perfekten Lösung:

- **Platz:** Für jeden freien Platz wird geschätzt, was er später kostet. Teuer ist ein Platz über oder vor einem Container, der früher abgeholt wird. Gut ist ein Stapel, dessen Termine nur knapp später liegen, dann bleiben die anderen für späte Container frei.
- **Block:** Es zählt der beste Platz. Blöcke, vor denen schon Fahrzeuge anstehen, bekommen einen Aufschlag. Ist keine Haltebucht frei, kommt ein anderer Block dran.
- **Vorarbeit:** Ist ein Lkw unterwegs und sein Container verstellt, räumt ein Reach Stacker in ruhigen Minuten schon frei.
- **Vorrang:** Zugmaschinen kommen am Block etwas früher dran als Lkw, damit der Kran nicht steht.
- **Zugmaschinen:** Je Kran steht eine unter dem Haken und höchstens eine dahinter. Wird keine gebraucht oder ist das Lager länger als fünf Minuten voll, geht es auf den Abstellplatz.
- **Reach Stacker:** Alle Aufträge werden der Reihe nach an den vergeben, der am frühesten dort sein kann. Wer noch arbeitet, zählt mit. Ist in Kürze ein Fahrzeug zu erwarten, fährt schon jemand hin.
- **Kein Gedränge:** Jeder Reach Stacker reserviert vor dem Losfahren das Stück Gasse, das er braucht. Je Block arbeiten höchstens zwei. Beim Überqueren einer Lagerstraße warten die Fahrzeuge auf ihn.
- **Nichts verstellen:** Auf oder vor einen Container, dessen Lkw schon unterwegs ist, kommt nichts, solange im Block ein anderer Platz geht.

- **Aufräumen:** Wartet ein Fahrzeug zu lange, weil Reach Stacker einander zustellen, wird die kürzeste Folge von Zügen gesucht, die den Container frei macht. Solange fängt in diesem Lager niemand etwas Neues an.

Die letzten fünf Punkte gelten auch mit der einfachen Regel.

Zum Vergleich bleibt die einfachste Regel eingebaut: der nächste freie Platz im leersten Block, ohne an die Abholung zu denken. Welche gilt, lässt sich im Menü umschalten.

## Prüfen

Bei jeder Änderung in `spiel/` prüft GitHub von selbst (Ablauf „Spiel prüfen“). Von Hand, im Ordner `spiel/`:

```bash
dotnet build pruefung/Pruefung.csproj -c Release
dotnet pruefung/bin/Release/net10.0/Pruefung.dll alles ergebnis   # alle Prüfungen
bash pruefung/proben.sh                                           # baut elf Fehler ein, die auffallen müssen
```

Dabei laufen 400 Spieltage auf leerem Gelände und 30 Spieltage mit Hafen, jeweils auf allen Stufen, ruckelnd und mit Speichern und Laden. Ein Beobachter rechnet nach, dass jeder Container an genau einem Ort ist und ankommt und dass sich keine Fahrzeuge berühren. Beim Kies vergleicht er jedes Kilogramm und prüft, dass die Halde nirgends zu steil ist. Er folgt außerdem jeder Wartekette bis zur Ursache. Seit der zweiten Fassung prüft er auch, was Leon beim Zusehen gestört hat: Niemand wartet unter einem Kran ohne Schiff, auf den Lagerstraßen steht niemand länger als drei Minuten, und jeder Reach Stacker arbeitet im ganzen Terminal. Beide Stapelregeln laufen mit denselben Schiffen und Terminen gegeneinander, mit vier Startwerten. Eingestellt wurde die Regel mit anderen (1 bis 8). Ein absichtlich zu enges Straßennetz zeigt, dass sich Warteringe wieder auflösen.

Zum Bauen gehören neun weitere Teile. Einzeln laufen sie mit `Pruefung.dll <Teil>`:

| Teil | Was er tut | Ergebnis 2026-12-29 |
|---|---|---|
| `formen` | baut tausende absichtlich schlimme Formen: winzig, riesig, überkreuzt, im Wasser, außerhalb der Karte | 3417 abgelehnt, 405 gebaut, kein Abbruch |
| `hand` | baut einen schrägen Hafen, betreibt ihn, reißt ihn im Betrieb ab und macht alles rückgängig | 607 Container in 2 Tagen abgeholt, nichts verschwunden |
| `wild <Läufe> <Stunden> [Startwert]` | baut und reißt im laufenden Betrieb zufällig, mit Speichern und Laden dazwischen | erste Fassung: 12 Läufe über 20 h, 4705 Eingriffe. Zweite: 4 Läufe über 24 h und 8 über 10 bis 12 h. Kein Zusammenstoß, jeder Lauf genau nachspielbar |
| `kreuzungen` | rechnet in zufälligen Straßennetzen ohne Abkürzung nach, welche Wege sich zu nah kommen, und verlängert gerade Straßen in jeder Richtung | 4279 enge Paare, keins übersehen |
| `abschnitte` | reißt einzelne Straßenstücke ab, auch mitten im Verkehr, und macht es rückgängig | 16 abgerissen, 7 abgelehnt, nichts verschwunden |
| `tief` | betreibt Lager mit 2, 6 und 10 Reihen drei Tage lang und reißt sie dann ab | längstes Warten 28,4 min (Grenze 30) |
| `ecken` | baut Kaimauern mit Vorsprüngen, Nischen und Knicken und misst Land und Wassertiefe nach | 6 Formen stehen, 3 unmögliche abgelehnt |
| `liegen` | betreibt Häfen mit 1 bis 3 Kranen an gerader und eckiger Mauer | zwei Krane löschen in 0,88 statt 1,45 h (verlangt ein Drittel schneller) |
| `eingriff` | misst, wie lange ein Eingriff im Betrieb dauert (Grenze 100 ms) | im Mittel 17 ms, längster 51 ms. Lasten andere Programme den Prozessor zu 80 bis 100 % aus, im Mittel 32 bis 36 ms, einzelne bis 201 ms |

| 30 Spieltage mit Hafen, 2026-12-29 | Ergebnis |
|---|---|
| Container gebracht, abgeholt, noch unterwegs | 13111, 12825, 286 |
| Kies gebracht, abgeholt, noch da | 200.939.201 kg, 200.131.958 kg, 807.243 kg. Differenz 0 kg |
| Höchstens auf der Halde | 1.422 t, sie war nie voll |
| Radlader | arbeitet 53 % der Zeit |
| Vom Erscheinen des Schiffs bis zur Abfahrt von der Karte | im Mittel 15,1 h, höchstens 27,0 h |
| Weniger umgestapelt als mit „nächster freier Platz“ (Grenze 30 %), je 15 Tage | Demohafen 75 %, Startwerte 11 bis 13: 66, 74, 68 % |
| Container, die nie umgestapelt werden (Etappe 3) | 74 %, mit der einfachen Regel 35 % |
| Lkw am Block (Etappe 3) | im Mittel 1,4 min, mit der einfachen Regel 3,6 min |
| Längste Wartezeit eines Fahrzeugs (Grenze 20 min) | 14,6 min, am Block beim Warten auf den Reach Stacker |
| Längster Halt auf einer Lagerstraße (Grenze 3 min) | 0,3 min |
| Zugmaschinen auf dem Abstellplatz (Etappe 3) | im Mittel 3,6 von 6 |
| Zeit, in der ein Kran auf eine Zugmaschine wartete (Etappe 3) | keine gefunden |
| Reach Stacker | wechseln je rund 66-mal am Tag den Block und arbeiten 28 % der Zeit |
| Rechenzeit je Spieltag (Grenze 200 ms) | 151 bis 169 ms. Seit der zweiten Fassung von Etappe 5 läuft das Programm vor der Messung fünf Spieltage warm statt zwölf Stunden, weil sonst die Zeit mitzählt, in der .NET es übersetzt. Mit dem kurzen Vorlauf wären es 190 bis 211 ms gewesen, also teils über der Grenze. Auf dieselbe Weise gemessen lag der Stand davor bei 147 bis 172 ms. Lasten andere Programme den Prozessor aus, wird die Grenze gerissen |
| Windows gegen Linux, beide auf AMD, mit Etappe 3 ([GitHub-Lauf](https://github.com/schlonhorizon/portsim/actions/runs/52467814919)) | gleich |
| Windows auf AMD gegen Linux auf Intel, mit Etappe 4 ([GitHub-Lauf](https://github.com/schlonhorizon/portsim/actions/runs/52558953900)) | gleich |

Bild und Bedienung prüft das fertige Spiel selbst, einige Minuten lang, über echte Tasten und Klicks. Dabei misst es die Bildzeit und legt Bilder im angegebenen Ordner ab. Eigene Spielstände bleiben unberührt:

```powershell
spiel\build\PORTSIM.exe -- --test=<leerer Ordner>
```

Mit `--teil=bedienung`, `reise`, `kette`, `bauen`, `kies`, `hilfen`, `kai`, `ansichten` oder `bildzeit` läuft nur ein Teil. `bauen` und `kies` bauen mit der Maus auf leerem Gelände je einen Hafen, bis er läuft, `kai` einen an einer Mauer mit Ecken, `hilfen` prüft Hilfslinien und Straßenabschnitte. Ein Eingriff samt neuem Bild dauerte dabei höchstens 39 ms (Grenze 100 ms). Die Reise folgt einem Container vom Schiff bis zum Kartenrand über alle vier Tempostufen und misst in jedem Bild nach, ob etwas springt.

| Grenze | Wert | Am Tag, Etappe 4 | In der Nacht, Etappe 4 |
|---|---|---|---|
| Bildzeit im Mittel | 6 ms | 4,2 ms | 4,1 ms |
| Langsamstes Prozent | 12 ms | 8,8 ms | 9,2 ms |

Gemessen mit einer RTX 4070 bei 2560 × 1440 während einer Kamerafahrt über den laufenden Hafen auf Stufe 4, mit je einem Container- und einem Kiesschiff am Kai. Auf GitHub läuft diese Prüfung nicht, dort gibt es keine Grafikkarte.

**Etappe 5 ist noch nicht unter gleichen Bedingungen gemessen.** Beim Messen liefen andere Programme, die Grafikkarte war zu 78 % ausgelastet. Beide Fassungen lagen da über der Grenze: Etappe 4 im Mittel bei 9,1 ms am Tag und 8,7 ms in der Nacht, Etappe 5 bei 8,9 und 8,5 ms. Die zweite Fassung wurde bei rund 80 % fremder Last im Wechsel mit der ersten gemessen: 9,9 und 9,8 ms gegen 10,1 und 10,0 ms. Langsamer geworden ist das Bild also nicht, ob es auf einem freien Rechner unter der Grenze liegt, ist noch offen.

## Herkunft

Alles in diesem Ordner ist eigens für PORTSIM entstanden, Code und Formen mit KI (Claude). Fremde Bilder, Modelle oder Geräusche sind nicht dabei. Schrift: die in Godot eingebaute (Open Sans, SIL Open Font License).
