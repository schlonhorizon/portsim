# Auftrag E · Modellwerkstatt · 2026-12-30

**Mängel**

- Der Fremdtest scheiterte beim ersten Lauf. Der unveränderte Reach-Stacker-Steckbrief von F verlangte unter anderem einen Arbeitsscheinwerfer am Arm. Ich ergänzte die fehlenden Punkte, die Geometrie und die Prüfung für Fahrzeug- und Greifrahmenbreite. Mit demselben Startbefehl bestand das Modell danach alle drei Stufen.
- Der Reach Stacker steht in Ruheposition. Die Bewegungsteile sind getrennt. Lenkhülle mit Last, Hubkurve und Kollisionsfreiheit beim Ausfahren sind offen. Beim Sattelzug ist der Wendekreis der Zugmaschine geprüft, die Schleppkurve des Gespanns fehlt.
- Bei der Draga bleibt der Streifen am Heck nach drei Versuchen farblich ungenau. Fast bündige Flächen verdecken den Anstrich. Für beide Schiffe sind Linienriss und Leertiefgang geschätzt. Die A-Klasse hat nur Decksplätze. Ihr Raster ergibt 10.224 Plätze für 20 Fuß und bildet die volle Kapazität des Vorbilds nicht ab.

**Ergebnis**

Blender 4.5.9 LTS und Python erzeugen vier Modelle. Alle zwölf GLBs bestanden die erneute Prüfung von Maßen, Material- und Dreieckszahl, Dateigröße, Pflichtpunkten und Drehpunkten. Die größte Datei hat 3,53 MB. Die Bilder enthalten eine 1,80-m-Figur. Der [Vergleich](VERGLEICH.md) hält die Beobachtungen des zweiten Agenten und die Korrekturen fest.

| Abnahmeblatt | Nah | Mittel | Fern | Letzter Bau mit Bildern |
|---|---:|---:|---:|---:|
| [Sattelzug](modelle/sattelzug/abnahme.html) | 12.600 | 2.356 | 472 | 20,13 s |
| [Großmotorgüterschiff](modelle/grossmotor-110/abnahme.html) | 5.656 | 2.100 | 352 | 14,95 s |
| [A-Klasse](modelle/a-klasse/abnahme.html) | 48.020 | 12.056 | 1.568 | 19,49 s |
| [Reach Stacker](modelle/reach-stacker-45t/abnahme.html) | 6.476 | 1.416 | 488 | 21,30 s |

Die Zeiten messen den letzten Skriptlauf einschließlich Prüfung und Bildern. Recherche und Entwicklung liefen ineinander. Bis zum ersten fertigen Stand vergingen ungefähr 11 Minuten für den Sattelzug samt Grundwerkzeug, 4 für die Draga, 5 für die A-Klasse und 6 für den Reach Stacker. Die Nacharbeit an allen Modellen kam dazu.

**Selbst entschieden**

Volvo FH mit Box Liner, Draga nach dem Umbau, Ever Ace mit graublauem Rumpf ohne Beschriftung. Die Luken und Laschbrücken ließen sich gut aus einem Raster bauen. Von Hand würde ich die Frontmaske, die Rumpfkurven und den Greifmechanismus genauer ausarbeiten. Für die Ladepläne wären Werftunterlagen besser als Fotos.

**Start**

Die Abnahmeblätter lokal per Doppelklick öffnen. [Anleitung](ANLEITUNG.md) · [Fahrzeug bestellen](START-FAHRZEUG.md) · [Schiff bestellen](START-SCHIFF.md). Der Steckbrief von F wurde direkt aus `klon-f` gelesen, Stand `7c7564a`. Die Werkstatt liegt in `klon-e/labor/werkstatt`.
