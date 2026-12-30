# Auftrag B · Fahrversuch: freie Fläche · 2026-12-30

**Nachtrag aus Auftrag H:** Neue Wege nach einem Umbau, Speicher und Windows gegen Linux sind inzwischen gelöst oder geprüft, siehe [Ergebnis](umbau/ERGEBNIS.md).

**Mängel**

- **Neue Wege sind teuer.** Eine Suche dauert 13 bis 14 ms. Die gute Rechenzeit gilt nur mit vorgerechneten Wegen. Das Vorrechnen dauert für die normale Fläche rund 150 s auf 8 Threads und wäre nach jedem Umbau neu nötig. Ohne Vorrat war bei 500 Fahrzeugen die erste Spielstunde nach über 8 Minuten nicht fertig. Bei Faktor 30 dürfte sie 4 Minuten dauern.
- **Viel Speicher:** 2,2 GB für fünf Flächen mit vorgerechneten Wegen.
- **Bei 150 Fahrzeugen ist die Fläche überlastet.** Im Mittel sind 143 da, einzelne warten bis zu 220 Minuten, und es wird weniger umgeschlagen als mit 100.
- **Verfahren 2 (Ausweichen) ist durchgefallen.** Es fährt sich schon mit 20 Fahrzeugen fest, auch nach drei Verbesserungen.
- **Windows gegen Linux ist nicht geprüft.** Eine fertige [Vorlage](pruefen-windows-linux.yml) liegt bei.

**Antwort:** Ja, Fahrzeuge können ohne vorgegebene Wege fahren, wenn jede Fahrt vorher ihre Zeitfenster bucht (Verfahren 1). Offen ist, wie die Wege nach einem Umbau schnell genug fertig werden.

| Verfahren 1 | Muss | Gut | Gemessen |
|---|---|---|---|
| Fahrzeuge gleichzeitig | 60 ✓ | 150 ✗ | 60 und 100 laufen flüssig. Bei 60 fahren im Mittel 12, die übrigen laden, warten oder parken |
| 30 Tage ohne Stau über 30 min | ja ✓ | auch eng, bis 20 Fahrzeuge ✓ | Normal, 60 und 100 Fahrzeuge: höchstens 16 min. Eng, 20: höchstens 29 min, dazu in zwei Läufen 4 Wartezeiten am Kran bis 34 min. Eng, 30: überlastet, bis 285 min |
| Zusammenstöße | 0 ✓ | 0 ✓ | 0 in allen Läufen mit Prüfer |
| 500 Fahrzeuge, Faktor 30 | unter 25 % ✓ | unter 10 % ✗ | 13 bis 14 % eines Kerns, nur mit Vorrat. Schlechteste Sekunde 39 % |
| Gleiche Prüfsumme | ja ✓ | ja ✓ | 30 Tage mit anderen Prozessoreinstellungen gleich, ein Tag auch als Debug-Bau und ohne Vorrat. Linux offen |

**Stau** hieß vorab: Ein Fahrzeug mit Auftrag steht, ohne be- oder entladen zu werden. Warten auf Kran, Reach Stacker oder Platz zählt getrennt.

**Sieht es aus, als würden Menschen fahren?** Von oben überwiegend ja. Lkw holen aus, Anhänger laufen nach, Fahrzeuge lassen einander durch und halten unterwegs selten. Unecht wirken kleine Knicke auf freier Strecke und das zu perfekte Timing: Alle warten vor der Abfahrt und fahren dann knapp aneinander vorbei, ohne zu zögern. Beurteilt habe ich das an Standbildern und Spuren, das bewegte Bild solltest du selbst ansehen.

**Selbst entschieden**

- Wege meiden fremde Lagergassen und Halteplätze. Ein unsichtbarer Aufschlag lässt eher rechts fahren.
- Wer 10 Minuten keinen Platz findet, verlässt den Hof. Bei 150 Fahrzeugen geschah das 11.410-mal, das verdeckt einen Teil der Überlast.
- Lange Wartende bekommen Vorrang. Lkw machen bei großen Flotten mehrere Fahrten.
- Radstände und Achslagen sind angenommen, die Außenmaße stammen aus R19 und R13.

💬 **Vorschlag:** Mit Zeitfenstern weiterarbeiten und zuerst die Wegsuche nach einem Umbau lösen, zum Beispiel nur betroffene Wege neu rechnen.

**Ansehen:** [normal](film/zeitfenster-normal.html), [eng](film/zeitfenster-eng.html) und [festgefahren](film/ausweichen-normal.html) lokal per Doppelklick öffnen, daneben liegen GIFs. **Starten** in `labor/fahren`:

```powershell
dotnet build programm/Fahrversuch.csproj -c Release
dotnet programm/bin/Release/net10.0/Fahrversuch.dll vorrechnen eng
dotnet programm/bin/Release/net10.0/Fahrversuch.dll lauf eng z 20 24 1
```

Mehr: [Einzelheiten](EINZELHEITEN.md) · [Messwerte](messwerte/)
