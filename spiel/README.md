# PORTSIM: das Spiel

Stand: Etappe 1 aus [docs/DEMO.md](../docs/DEMO.md). Leere Karte, freie Kamera, Tempostufen, Uhr und Kalender, Speichern und Laden. Gebaut werden kann noch nichts.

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
| Tempo | 1 2 3 4, Leertaste für Pause |
| Raster | G (Linien alle 100 m, nah dran alle 10 m) |
| Schnell speichern, schnell laden | F5, F9 |
| Messwerte | F3 |
| Menü | Esc |
| Hilfe | F1 |
| Nur zum Testen: eine Stunde weiter | T |

Die Stufen laufen 1-, 5-, 15- und 30-mal so schnell wie in echt. Ein ganzer Spieltag dauert auf Stufe 4 also 48 Minuten.

Spielstände und Messwerte liegen unter `%APPDATA%\PORTSIM`.

## Aufbau

| Ordner | Inhalt |
|---|---|
| `simulation/` | Der Hafen selbst. Reines C# ohne Godot, rechnet nur mit ganzen Zahlen (Millimeter, Millisekunden) in Takten von 500 ms |
| `godot/` | Bild und Bedienung. Liest die Simulation und schickt ihr Befehle, ändert sie aber nie direkt |
| `inhalte/` | Karten und Einstellungen als Dateien |
| `pruefung/` | Die Prüfungen der Simulation |

Regeln für den Code:

- Jede Änderung am Hafen läuft als `Befehl` über `Welt.Gib`.
- Jeder neue Wert der Simulation gehört in `Zustand`. Daraus entstehen Spielstand und Prüfsumme zugleich. Wer einen Wert vergisst, fällt durch die Prüfung.
- In `simulation/` gibt es keine Kommazahlen, keinen Zufall ohne eigenen Startwert, keine Rechneruhr und keine Threads. Der Bau bricht sonst ab.

## Prüfen

Bei jeder Änderung in `spiel/` prüft GitHub von selbst (Ablauf „Spiel prüfen“). Von Hand, im Ordner `spiel/`:

```bash
dotnet build pruefung/Pruefung.csproj -c Release
dotnet pruefung/bin/Release/net10.0/Pruefung.dll alles ergebnis   # alle Prüfungen
bash pruefung/proben.sh                                           # baut Fehler ein, die auffallen müssen
```

Bild und Bedienung prüft das fertige Spiel selbst, etwa eine Minute lang, über echte Tasten und Klicks. Dabei misst es die Bildzeit und legt Bilder im angegebenen Ordner ab. Eigene Spielstände bleiben unberührt:

```powershell
spiel\build\PORTSIM.exe -- --test=<leerer Ordner>
```

| Grenze | Wert | Gemessen am 2026-12-29 |
|---|---|---|
| Bildzeit im Mittel | 6 ms | 3,2 ms |
| Langsamstes Prozent | 12 ms | 8,7 ms |

Gemessen mit einer RTX 4070 bei 2560 × 1440 während einer Kamerafahrt über die ganze Karte. Auf GitHub läuft diese Prüfung nicht, dort gibt es keine Grafikkarte.

## Herkunft

Alles in diesem Ordner ist eigens für PORTSIM entstanden, Code und Formen mit KI (Claude). Fremde Bilder, Modelle oder Geräusche sind nicht dabei. Schrift: die in Godot eingebaute (Open Sans, SIL Open Font License).
