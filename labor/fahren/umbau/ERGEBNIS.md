# Auftrag H · Wege nach einem Umbau · 2026-12-30

**Mängel**

- **Wer schon fährt, plant nicht um.** Er fährt zu Ende, und das neue Bauwerk steht erst, wenn die Fläche frei ist: meist sofort, längstens nach 159 s Spielzeit.
- **Abreißen dauert, wenn jemand feststeckt.** Nach 20 Minuten Spielzeit holt ein Abschleppwagen das Fahrzeug (58-mal bei 1.000 Umbauten). 30-mal holte er eines, das ein Umbau eingeschlossen hatte. Bei Dauerumbau warten einzelne Lkw stundenlang, auf „eng“ bis 257 Minuten.
- **Nicht überall 60 Fahrzeuge.** Auf „eng“ passen nur 20, in Hafen A nur 14. In Hafen B waren bei Dauerumbau im Mittel nur 32 von 60 da.
- **Neue Wege sind zuerst länger.** Kürzere kommen 30 s später, bei schnellem Weiterbauen erst nach dem letzten Umbau. Danach sind auf „normal“ noch 24 % der Wege über 10 % länger als in B, vor allem weil Reach Stacker fremde Gassen meiden.
- **Einzelne lange Takte:** In Echtzeit brauchte ein Takt in Hafen C einmal 150 ms Rechenzeit. Die Ursache ist offen. Ist der Rechner überlastet, kann das Spiel auf die Wege warten.
- **Knicke** gibt es ein Drittel weniger als in B, verschwunden sind sie nicht.

**Antwort:** Ja. Die Lager bringen ihre Wege in den Gassen mit, nach einem Umbau wird nur erneuert, was er berührt, und der Betrieb läuft weiter.

| Grenzwert | Muss | Gut | Gemessen |
|---|---|---|---|
| Alle Wege wieder da | 3 s ✓ | 0,5 s ✗ | Mitte 0,2 bis 0,8 s, längste 2,2 s (200 Umbauten). Mit zwei Testläufen nebeneinander bis 8,7 s |
| Unterbrechung durch einen Umbau | 50 ms ✓ | 10 ms ✗ | Befehl höchstens 7 ms, Übernahme fast immer unter 10 ms, längste 20 ms |
| Speicher für fünf Flächen | 600 MB ✓ | 200 MB ✗ | 430 MB |
| 500 Fahrzeuge, Faktor 30 | 25 % ✓ | 10 % ✗ | 11 bis 12 % eines Kerns |
| Zusammenstöße in 1.000 Umbauten | 0 ✓ | 0 ✓ | 0, auch keine Sprünge. 3,7 Millionen Lagen geprüft |
| Länge gegen B | +10 % ✓ | +3 % ✗ | normal +7,3 %, eng −1,7 %. Häfen gegen Verfahren 2: −1,3 bis +4,3 % |
| Windows und Linux gleich | ✓ | ✓ | [alle fünf Flächen gleich](https://github.com/schlonhorizon/portsim/actions/runs/52835597174), auch der Fahrversuch aus B |

**Zweites Verfahren:** jeden Weg einzeln suchen wie B, ebenfalls nur Berührtes erneuern. Es fährt etwas kürzer, braucht auf „normal“ aber 5,7 s (Mitte) bis 9,0 s. In Hafen C ist es gleich schnell. 💬 **Vorschlag:** Verfahren 1 nehmen.

**Selbst entschieden**

- Neue Wege gelten immer genau 3 s nach dem Befehl (bei Faktor 30). So rechnet jeder Rechner dasselbe.
- Es läuft nur ein Umbau zur Zeit. Reach Stacker meiden fremde Gassen.
- Die drei Häfen sind leicht vereinfacht, die Abweichungen stehen in den [Einzelheiten](EINZELHEITEN.md).
- Die Vorlage aus B ist für diesen Versuch angepasst und startet nur von Hand.

**Ansehen:** [Umbau im Betrieb](film/umbau-normal.html) lokal per Doppelklick öffnen, bei 2:53 und 5:44 sind Bauwerke gelb umrandet, die auf freie Fläche warten. Beurteilt habe ich Standbilder, das bewegte Bild solltest du selbst ansehen. **Starten** in `labor/fahren/umbau`:

```powershell
dotnet build programm/Umbauversuch.csproj -c Release
dotnet programm/bin/Release/net10.0/Umbauversuch.dll umbau normal 10
dotnet programm/bin/Release/net10.0/Umbauversuch.dll film normal 60 18 film/neu.html 5
```
