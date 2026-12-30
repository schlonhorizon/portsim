# Startbefehl für Schiffe

> Baue für PORTSIM das Schiff **[Vorbild und Variante einsetzen]**. Lies AGENTS.md, docs/MODELLE.md und labor/werkstatt/ANLEITUNG.md. Recherchiere zuerst R16 und R02, dann Werft, Reederei, Hafen und Behörden. Verlinke die fünf Ansichten und schreibe den Steckbrief mit Quellen, fehlenden Angaben und fünf Formmerkmalen. Bestimme Rumpfquerschnitte, Deckshöhe, Tiefgänge, Aufbaupositionen und Ladeplätze. Nutze den Baukasten in labor/werkstatt. Ergänze bei Bedarf ein Profil für den Typ. Baue den Rumpf mit Kiel auf null, Bug nach −X und Firmenfarbe als eigene Fläche. Halte Ladung und Schriftzüge getrennt. Erzeuge drei GLB-Stufen, einen Ladeplan und fünf Ansichten mit einer 1,80-m-Figur. Prüfe alle Stufen. Lass einen zweiten Agenten die fünf auffälligsten Unterschiede zum Vorbild nennen. Korrigiere höchstens dreimal. Dokumentiere Zeit, Abweichungen und offene Fragen. Liefere das Abnahmeblatt für Leon.

Beispiel für einen vorhandenen Steckbrief in PowerShell aus `labor/werkstatt`.

```powershell
& '../../../werkzeuge/blender-4.5.9-windows-x64/blender.exe' -b --factory-startup --python-exit-code 1 -P werkstatt.py -- a-klasse.json
```
