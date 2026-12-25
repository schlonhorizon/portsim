# Prototyp 2: Spieltest

Frage: Macht es Spaß, einem kleinen Binnenhafen zuzusehen, den Engpass zu finden und ihn wegzubauen?

`index.html` im Browser öffnen (lädt three.js 0.170 aus dem Netz). Die Grafik ist bewusst einfach.

- `simulation.js`: der ganze Hafen ohne Grafik. Jede Sendung hat Herkunft, Ziel, Weiterreise und Frist. Container (Stück) und Kies oder Sand (Menge) laufen durch dieselbe Mechanik, nur das Lager hat eine andere Zugriffsregel.
- `test.js`: `node test.js` lässt verschiedene Häfen mehrere Tage laufen und prüft halbstündlich, dass nichts verschwindet oder doppelt ist.
- `index.html`: Welt, freie Kamera, Bauen und Oberfläche.

Vereinfacht: Baufelder von 10 m, Preise und Erlöse als Platzhalter, Fahrzeuge weichen sich nicht aus, sondern bremsen, kein Speichern. Fahrzeuge fahren im Verhältnis zum Kalender viel zu langsam, damit man sie sehen kann.
