# Modelle: vom Wunsch zum fertigen Modell

**Entwurf 1 · 2026-12-30.** Abschnitt 1 ist von Leon. Alles andere ist 💬 Vorschlag (Claude). Ob der Ablauf taugt, zeigt Auftrag E in [NACHT.md](NACHT.md).

## 1. Was Leon will (2026-12-30)

- **Ein fester Ablauf:** Leon sagt, welches Fahrzeug oder Schiff er braucht. Der Agent sucht selbst Vorbilder, Maße und möglichst viele Daten und baut daraus das Modell bis zu einem festgelegten Detailgrad.
- **Welcher Agent das macht, soll egal sein.** ChatGPT und Antigravity kommen dafür infrage.
- **Fahrzeuge und Geräte** werden nach Typ bestellt, auch viele auf einmal: diese Containerbrücke, diese Zugmaschine, dieser Lkw. Sie dürfen einen eigenen Ablauf haben.
- **Schiffe** werden nach echtem Vorbild bestellt, zum Beispiel „Evergreen A-Klasse“. Dazu entsteht eine erfundene Reederei, die man halbwegs wiedererkennt. Danach folgen ihre übrigen Schiffe.
- **Containerfarben** gehören zur selben Reederei.
- **Große Reedereien folgen echten Vorbildern** (entschieden 2026-12-30): Evergreen, ONE, MSC, Hapag-Lloyd und weitere, die man oft auf Containern sieht. **Das Farbschema bleibt gleich, der Name wird leicht veräppelt.** Beispiele von Leon: ONE wird zu „Two“, MSC zu einer anderen Abkürzung mit drei Buchstaben, bei Evergreen vielleicht „Nevergreen“, falls das nicht zu nah dran ist.
- **Der Grund:** Schiffsbegeisterte sollen Schiffe und Container wiedererkennen und sich darüber freuen.
- **Dazu gibt es Container ohne Aufdruck** und von reinen Fantasiefirmen.
- **Wiedererkennen zählt vor allem bei den bekannten Großen,** also Containerriesen und Kreuzfahrtschiffen. Kleine Reedereien dürfen ganz erfunden sein, Flussschiffe entstehen nach einem beliebigen Vorbild.

### Namen der großen Reedereien (Leon, 2026-12-30)

| Farbschema von | Name im Spiel | Stand |
|---|---|---|
| Evergreen | **STILLGREEN** | entschieden |
| ONE | **TWO**, als Wort und nicht als Ziffer | entschieden |
| MSC | **MVQ** | entschieden |
| Maersk | **MÆRSEN** | entschieden, vor einer Veröffentlichung besonders prüfen |
| CMA CGM | wieder zweimal drei Buchstaben, sehr ähnlich | 💬 Vorschlag: CMD CGV |
| Hapag-Lloyd | HAFEN-LLOYD wird ersetzt | 💬 Vorschlag: HAPPIG-LOYAL |
| Grimaldi | GRIMALTO wird ersetzt, zu nah dran | 💬 Vorschlag: GRIMASSI |

Alle übrigen Namen sind noch offen.

## 2. Drei getrennte Teile

| Teil | Enthält | Warum getrennt |
|---|---|---|
| **Steckbrief** | Maße, Aufbau, bewegliche Teile, Quellen | Ändert sich der Stil, baut man neu, ohne neu zu suchen |
| **Modell** | die Form, ohne Firma | ein Schiff kann für mehrere Reedereien fahren |
| **Firma** | Name, Zeichen, Farben für Schiff und Container | lässt sich austauschen, falls ein Name Ärger macht |

**Vorbild und Erfindung:** Die Form folgt echten Maßen, die Farben folgen der echten Reederei, der Name spielt auf sie an (Leon, Abschnitt 1). 💬 Vorschlag dazu: Zeichen und Schriftzug sind immer eigene Entwürfe, und der Name spielt mit der Bedeutung, statt nur Buchstaben zu tauschen. Damit weicht PORTSIM bewusst von den vorsichtigeren Regeln 1 und 2 in [R16](research/R16-schiffe-und-reedereien.md), Abschnitt 9, ab. **Vor einer Veröffentlichung muss das rechtlich geprüft werden.** Weil jede Firma eine eigene Datei ist, lassen sich Name und Farben dann noch tauschen, ohne ein Modell anzufassen.

## 3. Der Ablauf

1. **Bestellung:** ein Satz, zum Beispiel „Reach Stacker, 45 t“ oder „Evergreen A-Klasse“.
2. **Suchen:** zuerst im Research (R02, R16, R18, R19), dann bei Herstellern, Reedereien, Häfen und Behörden. Gebraucht werden Seite, Front, Heck und Draufsicht. Bilder werden nur angesehen und verlinkt, nicht ins Repo gelegt.
3. **Steckbrief** als Datei. Jede Zahl ist belegt, abgeleitet oder geschätzt, und das steht dabei.
4. **Bauen** mit einem Skript in Blender, aus Bausteinen. Gleiche Räder, Kabinen, Geländer, Rümpfe und Lukendeckel werden mehrfach benutzt.
5. **Prüfen:** Das Skript misst Länge, Breite, Höhe, Dreiecke, Materialien und Pflichtpunkte und bricht bei Abweichungen ab.
6. **Vergleichen:** Bilder aus denselben Blickwinkeln wie die Vorbilder. Ein zweiter Agent nennt die fünf auffälligsten Unterschiede, danach wird nachgebessert, höchstens dreimal.
7. **Abnahme durch Leon** an einem Blatt mit fünf Ansichten und einem Menschen als Größenvergleich.

**Fahrzeuge und Schiffe** unterscheiden sich bei den Bausteinen und Pflichtpunkten:

| | Fahrzeuge und Geräte | Schiffe |
|---|---|---|
| Bausteine | Rahmen, Achsen, Kabine, Arm, Greifrahmen | Rumpf aus Querschnitten, Brücke, Schornstein, Luken, Laschbrücken, Krane |
| Beweglich | Räder, Lenkung, Arm, Greifrahmen, Knickgelenk | Lukendeckel, Bordkrane, Rampe |
| Pflichtpunkte | Kupplung, Ladepunkt, Fahrersitz, Lampen | Festmachen, Ladeplätze, Lampen, Wasserlinie |
| Besonders | Wendekreis stimmt mit dem Steckbrief überein | Tiefgang folgt der Ladung, Ladung ist getrennt |

## 4. Standard

- 1 Einheit ist 1 Meter. Fahrzeuge stehen mit den Rädern auf 0, Schiffe mit dem Kiel. Vorn ist −X, wie in der Schiffsstudie.
- Bewegliche Teile sind eigene, benannte Objekte mit Drehpunkt am richtigen Ort.
- **Drei Detailstufen.** Startwerte, noch nicht im Spiel gemessen:

| Dreiecke höchstens | Nah | Mittel | Fern | Materialien |
|---|---|---|---|---|
| Fahrzeug | 15.000 | 3.000 | 500 | 3 |
| Großes Gerät, Containerbrücke | 40.000 | 8.000 | 1.000 | 4 |
| Kleines Schiff | 30.000 | 6.000 | 800 | 4 |
| Großes Schiff ohne Ladung | 80.000 | 15.000 | 2.000 | 5 |

- Firmenfarbe ist eine eigene Fläche und lässt sich im Spiel ändern. Schriftzüge liegen auf einer getrennten Ebene.
- Abnutzung ist regelbar und sparsam. Der Look folgt dem [Konzept](KONZEPT.md), Abschnitt 7, sobald Leon die Look-Probe gesehen hat.
- Format GLB, höchstens 5 MB je Modell im Repo. Mitgeschrieben wird, welcher Agent es womit erstellt hat.
- Fremde 3D-Modelle werden weder übernommen noch nachgezeichnet, auch nicht aus anderen Spielen.

## 5. Steckbrief

Eine JSON-Datei je Vorbild. Jeder Messwert hat dieselben vier Felder:

```json
{
  "id": "reach-stacker-45t",
  "art": "fahrzeug",
  "vorbild": "Bezeichnung des echten Typs, nur zur Recherche",
  "masse": {
    "laenge": { "wert": 11.8, "einheit": "m", "art": "belegt", "quelle": "https://…" }
  },
  "silhouette": ["die fünf Merkmale, an denen man es sofort erkennt"],
  "bauteile": [ { "name": "arm", "beschreibung": "…", "beweglich": "hebt, fährt aus", "grenzen": "0 bis 60 Grad" } ],
  "pflichtpunkte": ["ladepunkt", "fahrersitz", "lampe_vorn_links"],
  "farben": "typische Farbflächen, ohne Firmenzeichen",
  "varianten": ["andere Größen oder Aufbauten, die dasselbe Modell nutzen können"],
  "ansichten": [ { "blick": "seite", "link": "https://…" } ],
  "fehlt": ["was nicht zu finden war"]
}
```

`art` eines Werts ist `belegt`, `abgeleitet` oder `geschaetzt`. Geschätzte Werte nennen statt der Quelle den Grund.

**Zwei Ordner, eine Regel (2026-12-30).** Steckbriefe liegen in `labor/steckbriefe/` (Auftrag F) und in `labor/modelle/steckbriefe/` (Auftrag I, gleichzeitig entstanden).

- **Fahrzeuge und Schiffe:** Es gelten die Werte aus Auftrag F, sie kommen aus Datenblättern. Auftrag I hat Radstände geschätzt. Bei der Zugmaschine liegen sie weit auseinander (2,95 m geschätzt, 3,48 m am Kalmar TT612d), beim nächsten Überarbeiten prüfen.
- **Containerbrücken:** Es gelten [R23](research/R23-baukatalog.md) und Auftrag I mit 40, 55 und 70 m und überall 30 m Spur. Die zwei Brücken aus F haben 20 und 30,5 m Spur, die große ist aus mehreren echten Kranen zusammengesetzt. Sie dienen nur zum Nachschlagen.
- **Containerfeeder:** zwei verschiedene Schiffe (168 und 187 m), beide brauchbar.
