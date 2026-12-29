# PORTSIM: das Spiel

Stand: Etappe 3 aus [docs/DEMO.md](../docs/DEMO.md), zweite Fassung. Ein kleiner fertiger Hafen läuft von selbst: Schiffe kommen an zwei Liegeplätze, zwei Mobilkrane löschen, sechs Zugmaschinen fahren, vier Reach Stacker stapeln, Lkw holen ab. Der Hafen plant selbst, wohin jeder Container kommt und wer ihn fährt. Gebaut werden kann noch nichts.

## Bauen und starten (Windows)

Gebraucht werden das .NET SDK 10 und Godot 4.8 in der .NET-Fassung samt Exportvorlagen.

```powershell
powershell -ExecutionPolicy Bypass -File spiel\bauen.ps1 -Godot <Pfad zu Godot_v4.8-stable_mono_win64_console.exe>
```

Liegt Godot neben dem Repo im Ordner `werkzeuge`, geht es auch ohne `-Godot`. Das fertige Spiel ist danach `spiel/build/PORTSIM.exe`.

## Bedienung

| Was | Womit |
|---|---|
| Bewegen | W A S D oder Pfeile, mit Umschalt schneller. Oder mittlere Maustaste ziehen |
| Drehen und neigen | Rechte Maustaste ziehen, oder Q E und R F |
| Zoomen | Mausrad, geht auf die Stelle unter dem Zeiger zu |
| Übersicht | Pos1 |
| Auskunft | Linke Maustaste auf Container, Fahrzeug, Kran, Reach Stacker oder Schiff |
| Woran liegt es? | Etwas Wartendes anklicken. Unter „Woran es liegt“ steht, wer im Weg ist, bis zur Ursache. Ein Klick auf eine Zeile springt hin |
| Angeklicktem folgen | V, oder „Folgen“ in der Auskunft. Schieben der Karte beendet es |
| Einem Container vom Schiff bis zum Kartenrand folgen | N |
| Tempo | 1 2 3 4, Leertaste für Pause |
| Raster | G (Linien alle 100 m, nah dran alle 10 m) |
| Schnell speichern, schnell laden | F5, F9 |
| Stapelregel umschalten, zum Vergleich | Menü, Einstellungen, „Container stapeln“ |
| Messwerte | F3 |
| Auskunft schließen, sonst Menü | Esc |
| Hilfe | F1 |
| Nur zum Testen: eine Stunde weiter | T |

Die Stufen laufen 1-, 5-, 15- und 30-mal so schnell wie in echt. Ein ganzer Spieltag dauert auf Stufe 4 also 48 Minuten.

Spielstände und Messwerte liegen unter `%APPDATA%\PORTSIM`.

## Aufbau

| Ordner | Inhalt |
|---|---|
| `simulation/` | Der Hafen selbst. Reines C# ohne Godot, rechnet nur mit ganzen Zahlen (Millimeter, Millisekunden) in Takten von 500 ms |
| `godot/` | Bild und Bedienung. Liest die Simulation und schickt ihr Befehle, ändert sie aber nie direkt |
| `inhalte/` | Karten, der fertige Hafen und Einstellungen als Dateien |
| `pruefung/` | Die Prüfungen der Simulation |

Regeln für den Code:

- Jede Änderung am Hafen läuft als `Befehl` über `Welt.Gib`.
- Jeder neue Wert der Simulation gehört in `Zustand`. Daraus entstehen Spielstand und Prüfsumme zugleich. Wer einen Wert vergisst, fällt durch die Prüfung.
- In `simulation/` gibt es keine Kommazahlen, keinen Zufall ohne eigenen Startwert, keine Rechneruhr und keine Threads. Der Bau bricht sonst ab.

## So läuft der Hafen

- Etwa alle zwei Stunden kommt ein Schiff mit 30 bis 42 Containern (40 Fuß). Sind beide Liegeplätze besetzt oder fährt vor dem Kai gerade ein anderes, wartet es.
- Der Kran legt jeden Container auf eine Zugmaschine. Die fährt zu einem der vier Blöcke, dort nimmt ihn ein Reach Stacker ab.
- Zugmaschinen ohne Arbeit stehen nebeneinander auf dem Abstellplatz im Südwesten. Legt ein Schiff an, fährt los, wer am längsten steht.
- Reach Stacker gehören zum ganzen Terminal. Wer am schnellsten da sein kann, übernimmt den nächsten Auftrag und wechselt dafür über einen der beiden Quergänge den Block.
- Am Lager und unter dem Kran wird neben der Straße gehalten, in Buchten. Alle anderen fahren vorbei.
- Das Lager hat 312 Plätze und ist im Mittel zu rund 80 % voll. Je Block bleiben sechs Plätze frei, damit immer umgestapelt werden kann.
- 4 bis 26 Stunden nach dem Erscheinen des Schiffs wird der Container abgeholt. Den Termin kennt der Hafen, der Lkw kommt aber bis zu 45 Minuten früher oder später.
- Fahrzeuge achten Vorfahrt, fahren nur in eine Kreuzung, wenn dahinter Platz ist, und lösen Warteringe auf, indem eines ausweicht.
- Zu jeder Wartezeit gibt es einen Grund. `Ursachen.Kette` folgt ihm von einem zum nächsten, bis jemand selbst auf niemanden mehr wartet.
- Kai, Straßen, Blöcke, Fahrplan und Fahrzeuge stehen in `inhalte/haefen/demo.json`. Der Ablauf selbst (Kran, Zugmaschine, Reach Stacker, Lkw) steht noch fest im Code, siehe Vorschlag „3b“ in [docs/DEMO.md](../docs/DEMO.md).

Spielstände aus früheren Fassungen lassen sich nicht mehr laden, auch nicht aus der ersten Fassung von Etappe 3.

### Die Planung

Es sind einfache Regeln, keine Suche nach der perfekten Lösung:

- **Platz:** Für jeden freien Platz wird geschätzt, was er später kostet. Teuer ist ein Platz über oder vor einem Container, der früher abgeholt wird. Gut ist ein Stapel, dessen Termine nur knapp später liegen, dann bleiben die anderen für späte Container frei.
- **Block:** Es zählt der beste Platz. Blöcke, vor denen schon Fahrzeuge anstehen, bekommen einen Aufschlag. Ist keine Haltebucht frei, kommt ein anderer Block dran.
- **Vorarbeit:** Ist ein Lkw unterwegs und sein Container verstellt, räumt ein Reach Stacker in ruhigen Minuten schon frei.
- **Vorrang:** Zugmaschinen kommen am Block etwas früher dran als Lkw, damit der Kran nicht steht.
- **Zugmaschinen:** Je Kran steht eine unter dem Haken und höchstens eine dahinter. Wird keine gebraucht, geht es auf den Abstellplatz.
- **Reach Stacker:** Alle Aufträge werden der Reihe nach an den vergeben, der am frühesten dort sein kann. Wer noch arbeitet, zählt mit. Ist in Kürze ein Fahrzeug zu erwarten, fährt schon jemand hin.
- **Kein Gedränge:** Jeder Reach Stacker reserviert vor dem Losfahren das Stück Gasse, das er braucht. Je Block arbeiten höchstens zwei. Beim Überqueren einer Lagerstraße warten die Fahrzeuge auf ihn.
- **Nichts verstellen:** Auf oder vor einen Container, dessen Lkw schon unterwegs ist, kommt nichts, solange im Block ein anderer Platz geht.

Die letzten vier Punkte gelten auch mit der einfachen Regel.

Zum Vergleich bleibt die einfachste Regel eingebaut: der nächste freie Platz im leersten Block, ohne an die Abholung zu denken. Welche gilt, steht als `stapelregel` in `demo.json`.

## Prüfen

Bei jeder Änderung in `spiel/` prüft GitHub von selbst (Ablauf „Spiel prüfen“). Von Hand, im Ordner `spiel/`:

```bash
dotnet build pruefung/Pruefung.csproj -c Release
dotnet pruefung/bin/Release/net10.0/Pruefung.dll alles ergebnis   # alle Prüfungen
bash pruefung/proben.sh                                           # baut Fehler ein, die auffallen müssen
```

Dabei laufen 400 Spieltage auf leerem Gelände und 30 Spieltage mit Hafen, jeweils auf allen Stufen, ruckelnd und mit Speichern und Laden. Ein Beobachter rechnet nach, dass jeder Container an genau einem Ort ist und ankommt und dass sich keine Fahrzeuge berühren. Er folgt außerdem jeder Wartekette bis zur Ursache. Seit der zweiten Fassung prüft er auch, was Leon beim Zusehen gestört hat: Niemand wartet unter einem Kran ohne Schiff, auf den Lagerstraßen steht niemand länger als drei Minuten, und jeder Reach Stacker arbeitet im ganzen Terminal. Beide Stapelregeln laufen mit denselben Schiffen und Terminen gegeneinander, mit vier Startwerten. Eingestellt wurde die Regel mit anderen (1 bis 8). Ein absichtlich zu enges Straßennetz zeigt, dass sich Warteringe wieder auflösen.

| 30 Spieltage mit Hafen, 2026-12-29 | Ergebnis |
|---|---|
| Container gebracht, abgeholt, noch unterwegs | 13111, 12825, 286 |
| Vom Erscheinen des Schiffs bis zur Abfahrt von der Karte | im Mittel 15,1 h, höchstens 26,9 h |
| Weniger umgestapelt als mit „nächster freier Platz“ (Grenze 30 %), je 15 Tage | Demohafen 74 %, Startwerte 11 bis 13: 65, 72, 66 % |
| Container, die nie umgestapelt werden | 74 %, mit der einfachen Regel 35 % |
| Lkw am Block | im Mittel 1,4 min, mit der einfachen Regel 3,6 min |
| Längste Wartezeit eines Fahrzeugs (Grenze 20 min) | 16,8 min, am Kran |
| Längster Halt auf einer Lagerstraße (Grenze 3 min) | 0,1 min |
| Zugmaschinen auf dem Abstellplatz | im Mittel 3,6 von 6 |
| Zeit, in der ein Kran auf eine Zugmaschine wartete | keine gefunden |
| Reach Stacker | wechseln je rund 68-mal am Tag den Block und arbeiten 28 bis 29 % der Zeit |
| Rechenzeit je Spieltag (Grenze 200 ms) | 156 bis 162 ms |
| Windows gegen Linux, beide auf AMD ([GitHub-Lauf](https://github.com/schlonhorizon/portsim/actions/runs/52467814919)) | gleich |
| Windows auf AMD gegen Linux auf Intel, noch mit der ersten Fassung ([GitHub-Lauf](https://github.com/schlonhorizon/portsim/actions/runs/52458779963)) | gleich |

Bild und Bedienung prüft das fertige Spiel selbst, etwa vier Minuten lang, über echte Tasten und Klicks. Dabei misst es die Bildzeit und legt Bilder im angegebenen Ordner ab. Eigene Spielstände bleiben unberührt:

```powershell
spiel\build\PORTSIM.exe -- --test=<leerer Ordner>
```

Mit `--teil=bedienung`, `reise`, `kette`, `ansichten` oder `bildzeit` läuft nur ein Teil. Die Reise folgt einem Container vom Schiff bis zum Kartenrand über alle vier Tempostufen und misst in jedem Bild nach, ob etwas springt.

| Grenze | Wert | Am Tag, 2026-12-29 | In der Nacht, 2026-12-29 |
|---|---|---|---|
| Bildzeit im Mittel | 6 ms | 3,4 ms | 3,3 ms |
| Langsamstes Prozent | 12 ms | 6,5 ms | 6,3 ms |

Gemessen mit einer RTX 4070 bei 2560 × 1440 während einer Kamerafahrt über den laufenden Hafen auf Stufe 4, mit Schiff am Kai. Auf GitHub läuft diese Prüfung nicht, dort gibt es keine Grafikkarte.

## Herkunft

Alles in diesem Ordner ist eigens für PORTSIM entstanden, Code und Formen mit KI (Claude). Fremde Bilder, Modelle oder Geräusche sind nicht dabei. Schrift: die in Godot eingebaute (Open Sans, SIL Open Font License).
