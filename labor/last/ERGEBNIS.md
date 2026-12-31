# Belastungstest (Auftrag S), Teil 1: Bauen

Stand 2026-12-31. **Teil 1 ist fertig, gemessen wurde noch nichts.** Teil 2 startet Leon mit einem Befehl (unten).

## Mängel

- **Stufe 3 bis 5 wurden noch nie gezeichnet.** Erlaubt war höchstens Stufe 2. Geprüft ist nur ihr Plan: Zahlen, Überschneidungen, Abstände, freie Flugbahn. Wie viel Grafikspeicher sie brauchen, zeigt erst Teil 2.
- Nur die nächsten 384 Lampen leuchten echt, Schatten werfen sie bis 180 m. Dahinter kommt das Licht aus einer Karte ohne Schatten.
- Fahrzeuge und bewegte Kranteile werfen nachts keine Schatten, unter Fahrzeugen liegt stattdessen ein dunkler Fleck. Sonst müssten alle Lampen in jedem Bild neu rechnen.
- Am offenen Ende der Molen stehen keine Lichtmasten, dort ist es nachts dunkel. Fahrzeuge fahren mit festem Abstand im Kreis und halten nie an.
- Die Ruheprüfung erkennt Last und bekannte Programme. Ob andere Claude-Sitzungen fertig sind, weiß sie nicht.

## Was geht

- Alle Stufen aus `docs/NACHT.md` mit genau diesen Zahlen, Stufe 5 wächst in Schritten von 25 %. Container auf Schiffen zählen mit.
- Es bewegen sich Fahrzeuge auf festen Bahnen, Krane, Katzen mit Last, einzelne Schiffe und das Wasser, auf Wunsch mit hohen Wellen.
- Das Messprogramm lief in der Probe durch: drei Tageszeiten, drei Blicke, hohe Wellen, jeder Teil einzeln abgeschaltet, sechs Lampenmengen. Dazu Bilder, Flug als MP4 und Auswertung mit Grenzen und den drei wirksamsten Einsparungen.

Stufe 2 (50.000 Container, 1.000 Fahrzeuge, 25 Schiffe):

![Der ganze Hafen bei Tag](bilder/hafen-tag.jpg)
![Der ganze Hafen bei Nacht](bilder/hafen-nacht.jpg)

## So startet Leon

In `labor/last/`:

- **Teil 2, alles in einem:** `powershell -ExecutionPolicy Bypass -File messen.ps1`. Prüft zwei Minuten lang auf Ruhe. Ist der Rechner nicht ruhig, sagt es, was läuft, misst nicht und beendet nichts. Dauert geschätzt eine Stunde, derselbe Befehl macht nach einem Abbruch weiter. Danach `ergebnis/auswertung.md` lesen, der Flug liegt in `ergebnis/flug.mp4`.
- **Nur ansehen:** `bauen.ps1`, dann `build\Last.exe -- --stufe=2`. Die Tasten stehen im Bild.

Nötig sind Godot 4.8 (.NET) im Ordner `werkzeuge` neben dem Klon oder in `GODOT4_MONO`, das .NET-SDK und Python.

## Selbst entschieden

- Modelle, Himmel und Shader sind mit `uebernehmen.py` aus `labor/modelle` kopiert (Stand `8be74c8`). Geändert sind nur Lack, Boden und Wasser, damit sie für viele Kaiabschnitte und ferne Lampen taugen.
- Der Hafen besteht aus Molen mit Kaiabschnitten von 440 m. Ein Viertel der Schiffe ist groß. Etwa 70 % liegen am Kai, 10 % fahren, der Rest ankert.
- Schiffe tragen höchstens die Hälfte der Container, je Schiffsart gibt es sechs Beladungen.
- Aus der Höhe ist der Dunst dünner und die Sonnenschatten reichen weiter, sonst sähe man den Hafen nicht.
- „Weniger als 30 Bilder je Sekunde“ zählt, sobald ein einziger der neun Blicke im Schnitt darunter liegt.
- Als ruhig gilt: Prozessor im Schnitt höchstens 8 %, Grafikkarte höchstens 6 %, kein Spiel und kein 3D-Programm offen.
