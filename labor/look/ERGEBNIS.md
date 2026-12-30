# Look-Probe: Ergebnis

Auftrag D aus [docs/NACHT.md](../../docs/NACHT.md), fertig am 2026-12-30. Eine Probe, keine Festlegung auf einen Stil.

**Starten:** Doppelklick auf `G:\Coding Workspace\Portsim\labor-look\Look-Probe.exe`. 1 Tag, 2 Abend, 3 Nacht, Tab nächster Blick, B Ausleger, F3 Messwerte, Esc Ende. Neu bauen: `bauen.ps1`.

## Mängel

- **Menschen und Bäume sehen aus wie Spielzeug.** Hier ist die Grenze von Modellen aus Code erreicht.
- **Schatten sind am Tag sehr dunkel**, enge Lücken zwischen Containern fast schwarz.
- **Die Kamera fährt durch Gegenstände** und kann in einem Container landen.
- **Umland ist Kulisse.** Aus sehr großer Höhe sieht man, wo das Gelände aufhört.
- Zweimal gab es beim Messen einen Aussetzer von 122 und 149 ms. In sechs weiteren Flügen kam er nicht wieder. Die Ursache ist offen; nebenher liefen andere Programme.
- Nur auf Leons Rechner gemessen (RTX 4070). Schwächere Grafikkarten sind ungeprüft.

## Was geht

Kaimauer, Containerbrücke mit klappbarem Ausleger, Stapel, Zugmaschine mit Anhänger, Asphalt und spiegelndes Wasser, zu jeder Uhrzeit. Maße nach R02 und R19. Bilder: [Tag](bilder/kai-tag.jpg), [Abend](bilder/kai-abend.jpg), [Nacht](bilder/kai-nacht.jpg), [Zugmaschine](bilder/zugmaschine-tag.jpg), [Stapel](bilder/stapel-abend.jpg), [Türen](bilder/tueren-tag.jpg).

| 2560 × 1440, ohne Bildsperre | Ecke (1.502 Container) | voller Platz (20.000) |
|---|---|---|
| Tag, langsamster Blick | 151 Bilder/s | 92 Bilder/s |
| Abend, langsamster Blick | 117 | 86 |
| Nacht, langsamster Blick | 147 | 121 |

**60 Bilder je Sekunde halten, auch mit 20.000 Containern.** Die sind wirklich aufgestellt, nicht hochgerechnet. Im Kameraflug mit Bildsperre (3 × 14 s) dauerte das längste Bild 24 ms. Nicht enthalten: Simulation, fahrende Fahrzeuge, bewegte Container (außer einem), viele Kräne aus der Nähe. Alle Werte in [messung/](messung/).

## Wie lange ein Modell dauert

Arbeitszeit der KI bis zur ersten brauchbaren Fassung: Grundgerüst mit Boden, Kai, Wasser und Himmel 12 min, Container 3 min, Zugmaschine mit Anhänger 3 min, Brücke 2 min, Umland und Licht 3 min. Danach 13 min Feinschliff, Messen und Bauen, zusammen gut 36 min. Die ersten 12 Minuten sind einmalig: Baukasten und Oberflächen gelten für alle weiteren Modelle.

- **Gut ging:** alles Kantige aus Stahl und Beton, genaue Maße, Farb- und Namensvarianten, einfachere Stufen für die Ferne, kleine Dateien ohne Lizenzfragen.
- **Schlecht geht:** Menschen, Pflanzen, weiche Formen, einmalige Schäden. Fehler sieht man erst im Bild. So waren Türen löchrig und Namen abgeschnitten, beides ist behoben.

💬 **Vorschlag:** Hafentechnik weiter aus Code bauen. Menschen und Pflanzen aus einer Quelle mit klarer Lizenz nehmen oder in Blender machen. Entscheiden solltest du nach dem Ansehen.

## Selbst entschieden

- Alles aus Code, weil Blender nicht installiert ist.
- Brücke der Post-Panamax-Klasse mit 44 m Ausladung. Ein Container hängt über dem leeren Anhänger, obwohl kein Schiff da ist.
- Reedereien und Kürzel sind erfunden. Ob es die Namen als Marke gibt, ist **nicht geprüft**.
- Fertige Fassung in `labor-look\` neben dem Repo, wie bei Auftrag A.
- Zusätzlich: Umland, Lichtmasten, Kleinteile und drei Menschen als Maßstab.
