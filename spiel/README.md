# PORTSIM: das Spiel

Stand: Etappe 2 aus [docs/DEMO.md](../docs/DEMO.md). Ein kleiner fertiger Hafen läuft von selbst: Schiffe kommen, ein Mobilkran löscht, drei Zugmaschinen fahren, zwei Reach Stacker stapeln, Lkw holen ab. Gebaut werden kann noch nichts.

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
| Angeklicktem folgen | V, oder „Folgen“ in der Auskunft. Schieben der Karte beendet es |
| Einem Container vom Schiff bis zum Kartenrand folgen | N |
| Tempo | 1 2 3 4, Leertaste für Pause |
| Raster | G (Linien alle 100 m, nah dran alle 10 m) |
| Schnell speichern, schnell laden | F5, F9 |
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

- Etwa alle sechs Stunden kommt ein Schiff mit 30 bis 42 Containern (40 Fuß). Ist der Liegeplatz besetzt, wartet es draußen.
- Der Kran legt jeden Container auf eine Zugmaschine. Die fährt zum leereren der beiden Blöcke, dort nimmt ihn der Reach Stacker ab.
- Gestapelt wird nach der einfachsten Regel: der nächste freie Platz. Deshalb wird viel umgestapelt. Die kluge Planung kommt in Etappe 3 und muss diese Regel schlagen.
- Nach 2 bis 14 Stunden im Lager fährt für den Container ein Lkw los, meldet sich am Tor und bringt ihn über die Landstraße weg.
- Fahrzeuge achten Vorfahrt, fahren nur in eine Kreuzung, wenn dahinter Platz ist, und lösen Warteringe auf, indem eines ausweicht.
- Kai, Straßen, Blöcke, Fahrplan und Fahrzeuge stehen in `inhalte/haefen/demo.json`.

Spielstände aus Etappe 1 lassen sich nicht mehr laden.

## Prüfen

Bei jeder Änderung in `spiel/` prüft GitHub von selbst (Ablauf „Spiel prüfen“). Von Hand, im Ordner `spiel/`:

```bash
dotnet build pruefung/Pruefung.csproj -c Release
dotnet pruefung/bin/Release/net10.0/Pruefung.dll alles ergebnis   # alle Prüfungen
bash pruefung/proben.sh                                           # baut Fehler ein, die auffallen müssen
```

Dabei laufen 400 Spieltage auf leerem Gelände und 30 Spieltage mit Hafen, jeweils auf allen Stufen, ruckelnd und mit Speichern und Laden. Ein Beobachter rechnet nach, dass jeder Container an genau einem Ort ist und ankommt und dass sich keine Fahrzeuge berühren. Ein absichtlich zu enges Straßennetz zeigt, dass sich Warteringe wieder auflösen.

| 30 Spieltage mit Hafen, 2026-12-29 | Ergebnis |
|---|---|
| Container gebracht, abgeholt, noch unterwegs | 4299, 4259, 40 |
| Vom Erscheinen des Schiffs bis zur Abfahrt von der Karte | im Mittel 9,4 h, höchstens 15,9 h |
| Umgestapelt | 5238-mal |
| Längste Wartezeit eines Fahrzeugs | 11,8 min |
| Rechenzeit je Spieltag (Grenze 200 ms) | 77 bis 119 ms |
| Windows auf AMD gegen Linux auf Intel ([GitHub-Lauf](https://github.com/schlonhorizon/portsim/actions/runs/52453518070)) | gleich |

Bild und Bedienung prüft das fertige Spiel selbst, etwa drei Minuten lang, über echte Tasten und Klicks. Dabei misst es die Bildzeit und legt Bilder im angegebenen Ordner ab. Eigene Spielstände bleiben unberührt:

```powershell
spiel\build\PORTSIM.exe -- --test=<leerer Ordner>
```

Mit `--teil=bedienung`, `reise`, `ansichten` oder `bildzeit` läuft nur ein Teil. Die Reise folgt einem Container vom Schiff bis zum Kartenrand über alle vier Tempostufen und misst in jedem Bild nach, ob etwas springt.

| Grenze | Wert | Am Tag, 2026-12-29 | In der Nacht, 2026-12-29 |
|---|---|---|---|
| Bildzeit im Mittel | 6 ms | 3,6 ms | 3,4 ms |
| Langsamstes Prozent | 12 ms | 7,8 ms | 8,4 ms |

Gemessen mit einer RTX 4070 bei 2560 × 1440 während einer Kamerafahrt über den laufenden Hafen auf Stufe 4, mit Schiff am Kai. Auf GitHub läuft diese Prüfung nicht, dort gibt es keine Grafikkarte.

## Herkunft

Alles in diesem Ordner ist eigens für PORTSIM entstanden, Code und Formen mit KI (Claude). Fremde Bilder, Modelle oder Geräusche sind nicht dabei. Schrift: die in Godot eingebaute (Open Sans, SIL Open Font License).
