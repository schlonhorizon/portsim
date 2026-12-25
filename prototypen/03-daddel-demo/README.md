# Daddel-Demo

Kleine Browserversion zum Spielen zwischendurch, für den Mac optimiert (Trackpad, Safari und Chrome). **Reiner Wegwerf-Prototyp: Nichts davon ist Grundlage oder Entscheidung für PORTSIM.**

Neu gegenüber dem Spieltest: sechs Frachtarten (Container, Schüttgut, Stückgut, Autos, Flüssigkeit, Passagiere), 14 Kunden, Stufen, Technik, Ziele mit Prämien, Kredit, zwei kaufbare Gelände, Pannen, Zoll, Sturm und Niedrigwasser, Tag und Nacht, Geräusche, Deko, Speichern.

- `index.html`: Darstellung, Bedienung, Geräusche (alle im Browser berechnet, keine fremden Dateien). three.js 0.170.0 kommt von jsDelivr.
- `simulation.js`: Simulation ohne Grafik
- `test.js`: `node test.js` prüft Ladungsbilanz, Kapazitäten, Speichern und Kündigen (rund 90 Sekunden)

Die einfachen Farbflächen bei Böden, Wiese und Wasser hat Leon nur für diese Demo gewünscht (2026-12-26). Für das Spiel gilt weiter das Konzept.
