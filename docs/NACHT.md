# Aufträge vom 2026-12-30

Vier Aufträge, die gleichzeitig und ohne Rückfragen laufen. **Freigegeben ist jeder erst, wenn Leon ihn selbst startet.** Etappe 5 in `spiel/` wird nicht weitergebaut, bis Leon das Ergebnis von Auftrag A gesehen hat. Grund und Regeln stehen in [BAUEN.md](BAUEN.md).

| Auftrag | Ergebnis | Ordner |
|---|---|---|
| A Baulabor | nur bauen, sonst nichts, zum Ausprobieren | `labor/bauen/` |
| B Fahrversuch | Können viele Fahrzeuge frei über eine Fläche fahren? | `labor/fahren/` |
| C Research | R18 und R21 bis R24 | `docs/research/` |
| D Look-Probe | eine Ecke Hafen, so gut wie möglich | `labor/look/` |

## Regeln für alle vier

1. **Eigener Klon.** Mehrere Sitzungen laufen gleichzeitig. Jede arbeitet in einem frischen Klon neben dem bestehenden, zum Beispiel `G:\Coding Workspace\Portsim\klon-a`. Der vorhandene Ordner `repo` und der Ordner `Ideen` bleiben unverändert.
2. **Nur im eigenen Ordner schreiben,** nichts in `spiel/`, `docs/KONZEPT.md` oder in den Ordnern der anderen Aufträge.
3. **Keine Rückfragen.** Leon schläft. Bei Unklarheit die Lösung wählen, die BAUEN.md am nächsten kommt, und sie unter „Selbst entschieden“ notieren.
4. **Oft sichern:** nach jedem Teil, der läuft, `git pull --rebase`, committen, pushen, direkt auf `main`. Bricht eine Sitzung ab, geht dann nichts verloren.
5. **Nicht um ein Problem herumflicken.** Scheitert derselbe Punkt dreimal, aufhören, die Ursache aufschreiben und mit dem nächsten Teil weitermachen.
6. **Am Ende ein `ERGEBNIS.md`** im eigenen Ordner, höchstens eine Seite: was geht, was nicht, selbst Entschiedenes, wie Leon es startet. Mängel stehen oben.
7. Das Repo ist öffentlich: nichts Privates, keine fremden Modelle oder Bilder mit unklarer Lizenz.

## A Baulabor

**Ziel:** Bauen, das sich gut anfühlt. Keine Schiffe, keine Fahrzeuge, kein Geld, kein Betrieb.

- Godot 4.8 mit C#. Aus `spiel/` dürfen Kamera, Wasser, Himmel, Licht, Befehle und Rückgängig übernommen werden. **Nicht übernehmen:** alle Dateien `Planer*.cs`, `Flaechen.cs`, `Gelaende.cs` und die Bauwerkzeuge. Sie dürfen gelesen werden, sind aber keine Vorlage.
- Der Bauzustand steht in reinem C# ohne Godot, in ganzen Millimetern, und ändert sich nur über Befehle. Er soll später ins Spiel übernommen werden können.

**Reihenfolge.** Jeder Teil ist fertig, wenn er die Abnahme in BAUEN.md, Abschnitt 8, besteht:

1. Karte mit Land, Wasser und schrägem Naturufer, Kamera, Bilder aus dem Programm per Befehlszeile
2. Straßen: ziehen, anschließen, kreuzen, teilen, Typ ändern, einzeln abreißen
3. Kaimauer mit Ecken und sauber abgeschnittenem Ufer
4. Terminalfläche
5. Containerlager als frei drehbares Rechteck mit eigenen Gassen, danach Halde und Parkplatz
6. Mobilkran und Greiferkran an jedem geraden Abschnitt
7. Verschieben, Abreißen, Rückgängig für alles
8. Leons vier Szenen aus BAUEN.md, je mit Bild davor und danach

Vor Teil 2 und vor Teil 5 `git pull` und nachsehen, ob R21 und R22 schon da sind. Was dort besser belegt ist als in BAUEN.md, übernehmen und notieren.

**Fertige Fassung** nach `G:\Coding Workspace\Portsim\labor-bauen\`, startbar per Doppelklick.

## B Fahrversuch: freie Fläche

**Frage:** Können Fahrzeuge ohne vorgegebene Wege über eine Terminalfläche fahren, ohne dass sie sich festfahren, und rechnet das jeder Rechner gleich?

Wegwerfcode in reinem C#, nur ganze Zahlen, feste Takte wie in `spiel/simulation`. Dazu eine einfache Ansicht von oben, als Bildfolge oder Video.

- **Fläche:** 400 × 300 m mit sechs Containerlagern, drei Kranen, einem Parkplatz und zwei Zufahrten. Dazu eine enge, absichtlich schlecht gebaute Fläche.
- **Fahrzeuge** mit echten Maßen und Wendekreisen aus [R19](research/R19-fuhrpark.md): Zugmaschinen mit Auflieger, Lkw, Reach Stacker.
- **Mindestens zwei Verfahren vergleichen,** zum Beispiel reservierte Felder mit Zeitfenstern und unsichtbare Vorzugsrichtungen mit Ausweichen.

**Grenzwerte, vor der Messung festgelegt:**

| Was | Muss | Gut |
|---|---|---|
| Fahrzeuge gleichzeitig auf einer Fläche | 60 | 150 |
| 30 Spieltage ohne Stau über 30 Minuten auf der normalen Fläche | ja | auch auf der engen |
| Zusammenstöße | 0 | 0 |
| Rechenzeit bei Faktor 30 und 500 Fahrzeugen auf mehreren Flächen | unter 25 % eines Kerns | unter 10 % |
| Gleiche Prüfsumme bei zwei Läufen, wenn möglich auch Windows und Linux | ja | ja |

Dazu ein ehrliches Urteil: Sieht es aus, als würden Menschen fahren? Fällt der Versuch durch, ist das ein brauchbares Ergebnis.

## C Research

R21, R22, R23, R18 und R24 aus [research/AUFTRAEGE.md](research/AUFTRAEGE.md), je ein eigener Unteragent, nach den Regeln in [research/README.md](research/README.md). **R21 und R22 zuerst,** denn Auftrag A wartet darauf. Sind sie fertig, sofort pushen. Die Hauptsitzung macht am Ende die Gegenprobe über alle fünf und gleicht R18 und R23 miteinander ab.

## D Look-Probe

**Frage:** Wie gut kann der Hafen aussehen, und mit welchem Ablauf entstehen die Modelle?

Eine einzige Ecke, 150 × 100 m, frei umschaubar bei Tag, Abend und Nacht: Kaimauer, eine Containerbrücke, ein Containerstapel, eine Zugmaschine, Asphalt, Wasser. Richtung: „benutzter Industriehafen“ aus dem [Konzept](KONZEPT.md), Abschnitt 7. Rost und Schmutz sparsam (Leon, 2026-12-29).

- Modelle selbst erzeugen, per Code oder mit Blender. Erfundene Namen und Farben, keine echten Marken.
- **Maße** aus R02 und R19.
- **Grenzwert:** flüssige 60 Bilder je Sekunde, dazu eine Hochrechnung für 20.000 Container.
- Aufschreiben, wie lange ein Modell dauert, was gut ging und wo eigene Erzeugung an Grenzen stößt. Danach lässt sich entscheiden, ob Modelle so oder über einen anderen Ablauf entstehen.

Es ist eine Probe, noch keine Festlegung auf einen Stil.
