# Wege nach einem Umbau: Einzelheiten

Zum Nachschlagen. Das Urteil steht in [ERGEBNIS.md](ERGEBNIS.md). Rohdaten: [Zeiten, Speicher, Längen](messwerte/zeiten.txt) und je zwei Läufe mit 100 Umbauten pro Fläche in [messwerte](messwerte/).

## So funktioniert es

1. **Tore:** Jedes Bauwerk hat Tore, an denen seine eigenen Wege enden. Ein Weg besteht aus höchstens drei Strecken: vom Platz zum Tor, über die freie Fläche, vom Tor zum Platz.
2. **Umbau:** Nur Strecken nahe am neuen Bauwerk werden nachgeprüft. Neu gesucht wird, was dort nicht mehr passt oder durch einen Abriss kürzer werden könnte.
3. **Nachbessern:** Danach sucht das Programm in Ruhe für auffällig lange Wege eine direkte Verbindung. Der nächste Umbau bricht das ab, danach wird es nachgeholt.
4. **Übergang:** Gerechnet wird im Hintergrund, übernommen in einem festen Takt. Ab dem Baubefehl fährt niemand mehr neu durch die Baustelle. Wer schon unterwegs ist, hat seine Zeitfenster gebucht und fährt zu Ende.
5. **Planen in Häppchen:** Je Takt wird nur begrenzt geplant, der Rest kommt im nächsten Takt dran. Das senkte die längsten Takte von 63 auf 18 ms.

## Beide Verfahren im Vergleich

Gemessen auf einem Ryzen 5 7600X mit 8 Threads, während andere Programme 23 bis 43 % des Rechners belegten.

| Fläche | Verfahren 1: Mitte / längste | Verfahren 2: Mitte / längste | Alles neu: 1 / 2 | Länge von 1 gegen 2 |
|---|---|---|---|---|
| normal | 0,8 / 2,2 s | 5,7 / 9,0 s | 3,9 / 20,5 s | gegen B +7,3 % |
| eng | 0,2 / 0,8 s | 0,5 / 0,7 s | 1,4 / 1,9 s | gegen B −1,7 % |
| Hafen A | 0,2 / 0,4 s | 0,6 / 1,0 s | 1,6 / 5,2 s | +4,3 % |
| Hafen B | 0,3 / 0,7 s | 1,8 / 3,5 s | 1,0 / 9,2 s | +1,8 % |
| Hafen C | 0,6 / 1,3 s | 0,6 / 1,0 s | 6,3 / 5,4 s | −1,3 % |

Verfahren 1 mit 40 Umbauten je Fläche, Verfahren 2 mit 12, auf „normal“ mit 6. Die Zeiten von Verfahren 1 gelten ohne Nachbessern, das auf „normal“ bis zu 4,2 s zusätzlich im Hintergrund rechnet. Die Längen gelten nach dem Nachbessern. Ganz ohne waren die Wege in einer früheren Messung auf „normal“ 20 % und auf „eng“ 25 % länger als in B.

## Knicke

Ein Knick ist hier eine Lenkbewegung unter 12° auf weniger als 6 m, mitten in der Fahrt. Je Weg auf „normal“: 3,1 statt 4,8 in B, auf „eng“ 2,0 statt 2,7. In Hafen A und C sind es etwas mehr als bei Verfahren 2 (2,9 statt 2,4 und 1,7 statt 1,5).

## Abweichungen der Häfen von R24

- **Hafen A:** Zugmaschinen bedienen den Kran, nicht nur Reach Stacker. Gassen 20 statt 16,3 m, denn 16,3 m reichen nur, solange kein Lkw darin hält. Stapel dafür schmaler. Block D ist nur ein Hindernis.
- **Hafen B:** Ladespur 5 statt 4,66 m, ohne Lukendeckel.
- **Hafen C:** Portalhubwagen fahren nicht selbst, die Übergabe läuft nach Zeit. Autonome Fahrzeuge sind eine eigene Art.

## Gefundene Fehler

- **Auch in B enthalten:** `Felder.Plane` rechnet für den Rest eines Weges zwischen zwei Haltepunkten mit 1.000 s statt 2,1 s je Meter. Freie Wege gelten dann als zu spät. Hier behoben, in B unverändert.
- Fahrzeuge fuhren stellenweise 31 statt 30 km/h, weil beim Glätten winzige Winkel verloren gingen. Behoben. Danach wurden alle 1.000 Umbauten wiederholt.
- Ein Lauf meldete ein „auftauchendes“ Fahrzeug. Das war ein Fehlalarm des Prüfers beim Abschleppen. Nach der Korrektur lief dieser Lauf noch einmal, mit derselben Prüfsumme.

## Für das Spiel zu beachten

- Welche Strecken es gibt, kann leicht von der Reihenfolge der Umbauten abhängen. Deshalb gehören sie in den Spielstand, oder alles wird beim Laden neu gerechnet.
- Der Prüfer kennt nur die Lage der Fahrzeuge und die Mauern, nicht die Buchungen. Absichtlich eingebaute Fehler fallen alle auf: `gegenprobe`.

## Weitere Befehle

`dotnet programm/bin/Release/net10.0/Umbauversuch.dll …`

| Befehl | Zweck |
|---|---|
| `umbau hafen-b 100 11` | 100 Umbauten im Betrieb, Startwert 11 |
| `bauzeit normal 40 8` | Nur Wege erneuern, 8 Threads. Mit `einzeln` am Ende Verfahren 2 |
| `lauf eng 20 24` | Ein Tag ohne Umbau |
| `speicher`, `rechenzeit 100 3`, `echtzeit normal 60` | Die übrigen Messungen |
| `gegenprobe`, `sauber` | Prüfer und Wächter prüfen |

Flächen: `normal`, `eng`, `hafen-a`, `hafen-b`, `hafen-c`.
