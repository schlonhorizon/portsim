# PORTSIM · Modellwerkstatt

Stand 2026-12-30 · OpenAI Codex · Blender 4.5.9 LTS, Python und NumPy aus Blender

[Startbefehl für Fahrzeuge](START-FAHRZEUG.md) · [Startbefehl für Schiffe](START-SCHIFF.md) · [Bildvergleich](VERGLEICH.md) · [Ergebnis](ERGEBNIS.md)

## 1. Den ersten Bau starten

In PowerShell im Ordner `labor/werkstatt` des eigenen Klons arbeiten. Die tragbare Blender-Fassung liegt neben den Klonen unter `werkzeuge`. Für andere Installationen den Pfad zur EXE ändern. Blender braucht keine Oberfläche und keine zusätzlichen Pakete.

```powershell
$blender = Resolve-Path '../../../werkzeuge/blender-4.5.9-windows-x64/blender.exe'
& $blender -b --factory-startup --python-exit-code 1 -P werkstatt.py -- sattelzug.json
& $blender -b --factory-startup --python-exit-code 1 -P werkstatt.py -- grossmotor-110.json a-klasse.json
```

Der erste Befehl erzeugt einen Sattelzug, der zweite beide Schiffe nacheinander. `--` trennt die Blender-Optionen von den eigenen Argumenten. `--pruefen` liest die vorhandenen GLBs ohne Ausgabedateien neu zu schreiben. `--ohne-bilder` baut nur die Modelle und Messwerte. Für ein aktuelles Abnahmeblatt danach vollständig bauen. `--verschleiss 0` bis `--verschleiss 1` steuert den dunkleren Anstrich an den unteren Kanten. Vorgabe 0,3.

Den Reach Stacker mit dem Original von F bauen. Die Datei stammt aus dem Nachbarklon und gehört in das Verzeichnis von F.

```powershell
& $blender -b --factory-startup --python-exit-code 1 -P werkstatt.py -- ../../../klon-f/labor/steckbriefe/reach-stacker-45t.json
```

Sobald der Steckbrief im eigenen Klon vorliegt, lautet sein relativer Pfad `../steckbriefe/reach-stacker-45t.json`. Alle vier Abnahmeblätter lassen sich auch ohne Blender per Doppelklick öffnen.

## 2. Von einem Satz zum Steckbrief

Ein Agent nimmt die Bestellung entgegen. Beispiel „Ein 110 m langes Großmotorgüterschiff mit offenem Laderaum“. Er prüft zuerst [MODELLE.md](../../docs/MODELLE.md), [R02](../../docs/research/R02-container.md), [R16](../../docs/research/R16-schiffe-und-reedereien.md), [R18](../../docs/research/R18-gesamtkatalog.md) und [R19](../../docs/research/R19-fuhrpark.md). Dann sucht er passende Zeichnungen und Fotos bei Herstellern, Häfen, Betreibern oder Behörden. Er verlinkt Seite, Front, Heck, Draufsicht und Schrägansicht. Bilder und Fremdmodelle bleiben außerhalb des Repos.

Das Python-Skript erwartet einen Steckbrief, den der Agent vor dem Start erstellt. Die Bestellung selbst wird vom Agenten gelesen. Für die nächste Variante eine passende JSON-Datei unter einer neuen Kennung anlegen. Mit `profil` auf das vorhandene Bauverfahren verweisen. Die Kennung bestimmt den Ausgabeordner. Die Vorbildbezeichnung steht im Steckbrief und auf dem Prüfblatt.

| Profil | Vorlage | Wichtige Eingaben |
|---|---|---|
| `sattelzug` | [Sattelzug](sattelzug.json) | Achspositionen, Sattelhöhe, Königszapfen, Containermaße, Wendekreis und Lenkwinkel |
| `grossmotor-110` | [Binnenschiff](grossmotor-110.json) | Deck, Laderaum, Tiefgang, Reihen, Felder, Lagen |
| `a-klasse` | [Großschiff](a-klasse.json) | Brücken- und Schornsteinposition als Anteil der Länge, Felder je Abschnitt, Reihen, Lagen |
| `reach-stacker` | Steckbrief F | Fahrzeug- und Greifrahmenbreite, Spurweiten, Raddurchmesser, Sitz- und Greifhöhe |

Beispiel für einen einzeln belegten Messwert im Objekt `masse`.

```json
"radstand": {
  "wert": 3.5,
  "einheit": "m",
  "art": "belegt",
  "quelle": "https://stpi.it.volvo.com/STPIFiles/Volvo/ModelRange/fh42t3a_gbr_eng.pdf#page=1"
}
```

Jeder Messwert braucht diese vier Felder. Bei `abgeleitet` den Rechenweg angeben, bei `geschaetzt` den Grund. Die Angaben aus einer Vorlage für das neue Vorbild einzeln prüfen. Fehlende Angaben unter `fehlt` festhalten. Fünf Merkmale der Silhouette nennen, Bewegungen und Grenzen bei `bauteile` beschreiben. Die optionalen `knoten` dort enthalten die exakten Namen beweglicher Teile. Unter `pflichtpunkte` stehen die erwarteten Anschlüsse. Die Namen müssen mit denen im Modell übereinstimmen.

## 3. Form und Bewegung

Eine Einheit ist ein Meter. In Blender zeigt −X nach vorn, +Y nach links und +Z nach oben. Der Kiel oder die Reifenunterseite liegt auf Z = 0. GLB verwendet Y nach oben. Der Prüfer rechnet die exportierten Koordinaten zurück. Die Angaben in den Ladeplänen und Prüfberichten folgen dem Blender-System.

Für einen neuen Typ eine Funktion mit den Argumenten `b, m` in [fahrzeuge.py](fahrzeuge.py) oder [schiffe.py](schiffe.py) schreiben. In [werkstatt.py](werkstatt.py) Profil, Funktion, Größenklasse und Palette zuordnen. Mehrere Abmessungen sind auf das jeweilige Vorbild abgestimmt. Bei einem anderen Aufbau die Querschnitte, Abstände und Drehpunkte neu bestimmen.

- `b.kasten`, `b.profil`, `b.stab` und `b.pfosten` in [bausteine.py](bausteine.py) bilden die Grundformen. Die Profile bestehen aus gleich langen Punktlisten in umlaufender Reihenfolge. Für Rümpfe von Bug zu Heck vorgehen.
- `b.teil("auflieger", (x, y, z))` eröffnet ein eigenes Netz am Drehpunkt. Die nachfolgenden Formen erhalten weiterhin absolute Koordinaten. Mit dem dritten Argument ein Elternteil wählen. `b.aktuell = "Grund"` wechselt zurück. `b.punkt("kupplung", (x,y,z))` erzeugt einen benannten Anschluss im aktuellen Teil.
- `b.nah` schaltet feine Details ein, `b.mittel` gilt für Nah und Mittel. Die Fernstufe braucht die gleiche Außenform, dieselben Anschlüsse und dieselben wesentlichen Bewegungsachsen. `--pruefen` kontrolliert alle drei Stufen gemeinsam.
- Die Palette hält die Firmenfarbe getrennt. Die Punktfarben auf dem Material `Firmenfarbe` enthalten die Grundfarbe und den Verschleiß. Beim Umfärben die Punktfarben der gewünschten Gruppe ersetzen. Der Container am Sattelzug ist ein eigenes Kind des Aufliegers. Firmenzeichen und Schriftzüge gehören in eigene, später austauschbare Gruppen.
- Bei Schiffen stehen die Ladeplätze in `ladeplan.json` als Feld, Reihe, Lage und XYZ-Mittelpunkt der Aufstandsfläche. Das Raster beginnt bei null. Für 40 Fuß zwei benachbarte 20-Fuß-Plätze in derselben Reihe und Lage zusammenfassen. Die A-Klasse hat nur Decksplätze. Die Draga hat eine offene Wanne. Für die Probe den Tiefgang zwischen leer und voll nach Ladeanteil interpolieren. Diese Näherung ersetzt keine hydrostatische Kurve.

## 4. Abnahme

Der Export prüft das tatsächliche Dreiecksnetz, die Anzahl verwendeter Materialien, Dateigröße, Bodenhöhe, Außenmaße, Pflichtpunkte, Elternbeziehungen und Drehpunkte. Die Maße dürfen um weniger als 2 mm abweichen, die Drehpunkte um weniger als 1 mm. Bei der Zugmaschine wird der Bordstein-Wendekreis aus Spur, Radstand, Reifenbreite und Lenkwinkel berechnet. Beim Reach Stacker gelten zwei getrennte Breiten. Bei der A-Klasse prüft das Skript zusätzlich die Lukenabstände anhand der Baugeometrie.

| Größenklasse | Nah | Mittel | Fern | Materialien |
|---|---:|---:|---:|---:|
| Fahrzeug | 15.000 | 3.000 | 500 | 3 |
| Großgerät | 40.000 | 8.000 | 1.000 | 4 |
| Kleines Schiff | 30.000 | 6.000 | 800 | 4 |
| Großes Schiff | 80.000 | 15.000 | 2.000 | 5 |

Höchstens 5.000.000 Bytes pro GLB. Ein Fehler stoppt den Bau. Das Skript arbeitet zunächst in einem temporären Verzeichnis und ersetzt die Dateien erst nach dem erfolgreichen Lauf. `pruefung.json` enthält Maße, Materialnamen, Knoten, Dateigrößen, Dreieckszahlen und Laufzeit. Den Bericht und alle fünf Bilder prüfen. Die Größenfigur ist 1,80 m hoch und steht auf der Bodenebene.

Ein zweiter Agent vergleicht die fünf Ansichten mit den Quellen. Die fünf auffälligsten Unterschiede dokumentieren und höchstens drei Korrekturdurchgänge machen. Bei wiederholten Fehlern nach dem dritten Versuch Ursache und offenen Punkt notieren. Leon bekommt das Abnahmeblatt mit dem Ergebnis und den offenen Punkten. Bei Nachtaufträgen die Regeln in [NACHT.md](../../docs/NACHT.md) befolgen.
