# Startbefehl für Fahrzeuge

> Baue für PORTSIM das Fahrzeug **[Typ und Variante einsetzen]**. Lies AGENTS.md, docs/MODELLE.md und labor/werkstatt/ANLEITUNG.md. Recherchiere zuerst R02, R18 und R19, dann Herstellerzeichnungen und Fotos von allen Seiten. Schreibe einen Steckbrief mit Quellen, fehlenden Angaben und fünf Formmerkmalen. Kläre insbesondere Radstand, Spur, Lenkung, Wendekreis, Ladepunkt und Kupplung. Nutze den Baukasten in labor/werkstatt. Ergänze bei Bedarf ein Profil für den Typ. Erzeuge drei GLB-Stufen, prüfe sie und rendere fünf Ansichten mit einer 1,80-m-Figur. Lass einen zweiten Agenten die fünf auffälligsten Unterschiede zum Vorbild nennen. Korrigiere höchstens dreimal. Dokumentiere Zeit, Abweichungen und offene Fragen. Liefere das Abnahmeblatt für Leon.

Beispiel für einen vorhandenen Steckbrief in PowerShell aus `labor/werkstatt`.

```powershell
& '../../../werkzeuge/blender-4.5.9-windows-x64/blender.exe' -b --factory-startup --python-exit-code 1 -P werkstatt.py -- sattelzug.json
```
