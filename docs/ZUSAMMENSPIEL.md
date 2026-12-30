# Zusammenspiel: Wie Verfahren, Flächen, Krane und Fahrzeuge ineinandergreifen

**Entwurf 1 · 2026-12-30.** Anlass ist Leons Feedback zum Baulabor. Abschnitt 1 ist von Leon, Abschnitt 2 bis 4 sind 💬 Vorschläge (Claude). Auftrag J ([NACHT.md](NACHT.md)) prüft sie an allen Frachtarten.

## 1. Die offene Frage (Leon, 2026-12-30)

- **Wer legt fest, welches Verfahren benutzt wird?** Es gibt viele Arten, Schiffe zu entladen und Ware zu lagern. Am Ende hängt es an Forschung und Fahrzeugen. Der Spieler muss es beim Bauen trotzdem sehen und wählen können.
- **Lagersysteme brauchen verschiedene Aufteilungen.** Portalkrane sind Teil des Lagers, Portalhubwagen brauchen Lücken zwischen den Reihen.
- **Man sieht nicht, was wohin gehört.** Kann der Kran die Halde bedienen? Braucht er sie überhaupt? Darf sie weiter weg stehen? Kann er direkt in Fahrzeuge laden?
- **Schienenkrane:** Gehören die Schienen zum Kai, sind sie ein eigenes Bauteil, gibt es verschiedene Spurweiten, und wem gehören die Fahrspuren darunter?
- **Schüttgut** kennt noch ganz andere Wege: Schnecken, Förderbänder, Sauger, Radlader zwischen Halde und Entladung.
- **Oberfläche und Bausystematik hängen davon ab, wie das Spiel später funktioniert.** Darüber wird erst gesprochen, dann gebaut. Es bleibt ein laufender Prozess.

## 2. 💬 Fünf Bausteine statt vieler Sonderfälle

### 2.1 Das Verfahren wählt man an der Fläche
Schon angenommen (Leon, 2026-12-27, [KONZEPT.md](KONZEPT.md), Abschnitt 4): Das Lagersystem hängt an der Zone, daraus folgen die Fahrzeuge. Neu ist nur, wie es beim Bauen aussieht: **ein** Eintrag „Containerlager“, darüber eine Leiste mit den Systemen. Was noch nicht erforscht ist, steht grau daneben und nennt den Weg dorthin.

| System | Was sich im Lager ändert | Wo der Lkw be- und entladen wird |
|---|---|---|
| Reach Stacker | breite Gassen, 16 m | in der Gasse |
| Portalhubwagen | schmale Lücken neben jeder Reihe | feste Plätze an einer Seite |
| Portalkran auf Reifen oder Schienen | dichter Block, der Kran spannt darüber. Breite in festen Schritten | Spur unter oder neben dem Kran |
| Automatischer Block | fester Block mit Zaun | nur an den beiden Enden |

Gezogen wird immer gleich. Ein Lager lässt sich später umrüsten: Umriss und Name bleiben, die Aufteilung ändert sich, vorher wird es geleert.

### 2.2 Reichweite statt Vorschrift
Jeder Kran zeigt beim Setzen, **wie weit er reicht**. Daraus folgt, was möglich ist:

| Lage der Halde | Was passiert |
|---|---|
| in Reichweite des Krans | er schüttet direkt darauf |
| weiter weg | Fahrzeuge oder ein Förderband bringen das Gut dorthin |
| keine Halde | der Kran lädt direkt in Lkw, und das Schiff wartet, wenn gerade keiner da ist |

Alle drei sind erlaubt. Die Halde ist ein Puffer und keine Pflicht.

### 2.3 Verbindungen sieht man
Beim Setzen und beim Anklicken zeigen Linien, wer mit wem arbeitet: „Greiferkran 1 → Halde 1: direkt“ oder „Halde 2: per Lkw, 140 m“. Fehlt ein Glied der Kette, steht es dort. Das ersetzt Verbote beim Bauen.

### 2.4 Anschlüsse
Alles mit eigenen Fahrwegen hat sichtbare Ein- und Ausfahrten: Lagergassen, Parkplätze, Tore, Ladestreifen. Eine Straße rastet dort ein und geht ohne Kante über. Ohne Straße fährt man über die Terminalfläche.

### 2.5 Kranbahn
Schienen sind ein eigenes Bauteil, das man an einem geraden Kaistück entlangzieht. Beim ersten Schienenkran entsteht die passende Bahn mit, danach lässt sie sich verlängern.

- **Die Spurweite kommt vom Krantyp:** 12 m für Drehkrane, 30 m für Containerbrücken ([R23](research/R23-baukatalog.md)). Mehr Auswahl würde nur dazu führen, dass Krane nicht passen.
- **Die Fahrspuren gehören zur Bahn, nicht zum Kran.** Der Kran fährt daran entlang, die Spuren müssen also auf ganzer Länge da sein.
- Freie Krane auf Reifen brauchen keine Bahn.

## 3. 💬 Beispiele

| Kette | Kai | Weg | Lager | Abfahrt |
|---|---|---|---|---|
| Container, klein | Mobilkran | Zugmaschine | Reach Stacker | Lkw in der Gasse |
| Container, groß | Containerbrücke auf Kranbahn | Portalhubwagen, stellt der Kran auf den Boden | Portalhubwagen | feste Lkw-Plätze |
| Kies, einfach | Greiferkran | direkt | Halde in Reichweite | Radlader füllt Kipper |
| Kies, ohne Lager | Greiferkran mit Trichter | – | – | Kipper direkt |
| Getreide | Schneckenentlader | Förderband | Silo | Lkw oder Zug unter dem Silo |

Jede Kette besteht aus denselben fünf Bausteinen. Gibt es eine, die nicht hineinpasst, stimmt der Entwurf noch nicht.

## 4. 💬 Was in die nächste Demo gehört

**Wenig Inhalt, aber das ganze System.** Zwei Lagersysteme für Container (Reach Stacker und Portalhubwagen) und zwei Wege für Kies (Halde in Reichweite, Halde weiter weg). Daran zeigt sich, ob Wählen, Umrüsten, Reichweite und Verbindungen verständlich sind. Alles Weitere sind danach neue Einträge, kein neues System.
