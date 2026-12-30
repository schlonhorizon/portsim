# Zusammenspiel: Wie Verfahren, Flächen, Krane und Fahrzeuge ineinandergreifen

**Entwurf 3 · 2026-12-30.** Anlass ist Leons Feedback zum Baulabor. Abschnitt 1 ist von Leon. In Abschnitt 2 bis 4 steht dabei, was er entschieden hat, alles andere ist 💬 Vorschlag (Claude). Auftrag J ([NACHT.md](NACHT.md)) prüft sie an allen Frachtarten.

## 1. Die offene Frage (Leon, 2026-12-30)

- **Wer legt fest, welches Verfahren benutzt wird?** Es gibt viele Arten, Schiffe zu entladen und Ware zu lagern. Am Ende hängt es an Forschung und Fahrzeugen. Der Spieler muss es beim Bauen trotzdem sehen und wählen können.
- **Lagersysteme brauchen verschiedene Aufteilungen.** Portalkrane sind Teil des Lagers, Portalhubwagen brauchen Lücken zwischen den Reihen.
- **Man sieht nicht, was wohin gehört.** Kann der Kran die Halde bedienen? Braucht er sie überhaupt? Darf sie weiter weg stehen? Kann er direkt in Fahrzeuge laden?
- **Schienenkrane:** Gehören die Schienen zum Kai, sind sie ein eigenes Bauteil, gibt es verschiedene Spurweiten, und wem gehören die Fahrspuren darunter?
- **Schüttgut** kennt noch ganz andere Wege: Schnecken, Förderbänder, Sauger, Radlader zwischen Halde und Entladung.
- **Oberfläche und Bausystematik hängen davon ab, wie das Spiel später funktioniert.** Darüber wird erst gesprochen, dann gebaut. Es bleibt ein laufender Prozess.

### Entschieden (Leon, 2026-12-30, zweite Runde)

- **Jedes Lagersystem ist ein eigener Eintrag im Baumenü,** erreichbar über Tab und Untertab. Man entscheidet sich einmal, beim Auswählen, und bezahlt an einer Stelle. Das Umschalten am fertigen Lager als zweiter Bezahlpunkt entfällt. Leon will es so testen.
- **Der Kran zeigt seine Reichweite.**
- **Linien zeigen, wer mit wem arbeitet.** „Das finde ich fantastisch.“
- **Keine Platzvorschläge** vom Spiel. Reichweite und Linien reichen.
- **Kranschienen als eigenes Bauteil** sind in Ordnung. Es darf aber nie passieren, dass jemand Schienen legt und danach merkt, dass der Kran nicht passt.
- **Die nächste Demo testet nur das Zusammenspiel:** zwei Lagersysteme für Container, zwei Wege für Kies. Kernfragen: Wie wählt das Spiel zwischen zwei Wegen, welchen Einfluss hat der Spieler, und wie klar ist ihm das? Demos, die nur einen Aspekt testen, sind ausdrücklich erwünscht.
- **Eine Übersicht des Baumenüs wird nebenbei gepflegt,** rein als Struktur: Was steht am Ende wo?

### Entschieden (Leon, 2026-12-30, dritte Runde)

Antworten auf die ersten drei Fragen aus [VERFAHREN.md](VERFAHREN.md), Abschnitt 10.

- **Vorrang vor der Halde hat nur der Lkw des Kunden,** der eigene Muldenkipper nicht. „Erstmal so machen.“
- **Die Linie ist der Schalter:** bevorzugt, erlaubt, gesperrt. **Auf Probe,** Leon ist noch nicht sicher, ob es sinnvoll ist. Die nächste Demo soll es zeigen.
- **Ein volles Lager wird vor Abriss oder Umrüsten geräumt,** wie die Müllhalden in Cities: Skylines. Fahrzeuge bringen alles in freie Lager. **Ist keins frei, geht es nicht.**

**Offene Fragen von Leon:** Wann sagt das Spiel, dass Reach Stacker, Zugmaschinen oder Portalhubwagen fehlen? Woher weiß man, wie viele man braucht? Antworten als Vorschlag in 2.6.

## 2. Fünf Bausteine statt vieler Sonderfälle

### 2.1 Das Verfahren wählt man im Baumenü (entschieden)
Lager → Container → Reach-Stacker-Lager, Portalhubwagen-Lager, Portalkran-Lager, automatisches Lager. Was noch nicht erforscht ist, steht grau daneben.

| System | Was im Lager anders ist | Wo der Lkw be- und entladen wird | Im Preis enthalten |
|---|---|---|---|
| Reach Stacker | breite Gassen, 16 m | in der Gasse | nur die Fläche |
| Portalhubwagen | schmale Lücken neben jeder Reihe | feste Plätze an einer Seite | nur die Fläche |
| Portalkran | dichter Block, der Kran spannt darüber. Breite in festen Schritten | Spur unter oder neben dem Kran | Fläche und erster Kran, weitere kauft man am Lager dazu |
| Automatischer Block | fester Block mit Zaun | nur an den beiden Enden | Fläche und alle Krane |

💬 **Umrüsten heißt darüberbauen.** Zieht man ein anderes Lager über ein bestehendes, bietet die Vorschau „Ersetzen“ an, mit dem neuen Preis. Umriss und Name bleiben. Es gibt also weiter nur einen Ort zum Auswählen.

**Räumen (entschieden):** Ist das Lager nicht leer, bringen Fahrzeuge zuerst alles in freie Lager, die diese Ware annehmen dürfen. Reicht der Platz dort nicht, lässt sich das Räumen nicht starten. Dasselbe gilt für den Abriss.

💬 **Dazu:** Die Meldung nennt, was fehlt („Es fehlt Platz für 120 Container“). Wer kein zweites Lager hat, kann die **Annahme stoppen.** Dann kommt nichts Neues hinein, und das Lager leert sich mit der normalen Abfahrt von selbst. Anders als Müll wird Hafenladung ohnehin abgeholt.

### 2.2 Reichweite statt Vorschrift (entschieden)
Jeder Kran zeigt beim Setzen, **wie weit er reicht**. Daraus folgt, was möglich ist:

| Lage der Halde | Was passiert |
|---|---|
| in Reichweite des Krans | er schüttet direkt darauf |
| weiter weg | Fahrzeuge oder ein Förderband bringen das Gut dorthin |
| keine Halde | der Kran lädt direkt in Lkw, und das Schiff wartet, wenn gerade keiner da ist |

Alle drei sind erlaubt. Die Halde ist ein Puffer und keine Pflicht.

### 2.3 Verbindungen sieht man (entschieden) und kann sie steuern (auf Probe entschieden)
Beim Setzen und beim Anklicken zeigen Linien, wer mit wem arbeitet: „Greiferkran 1 → Halde 1: direkt“ oder „Halde 2: per Lkw, 140 m“. Fehlt ein Glied der Kette, steht es dort.

**Die Linie ist zugleich der Schalter.** Sind mehrere Wege möglich, wählt das Spiel selbst: zuerst direkt in einen wartenden Lkw des Kunden, dann in das nächste Lager mit Platz, dann in ein weiter entferntes. Der eigene Muldenkipper hat keinen Vorrang. Ein Klick auf die Linie ändert das: **bevorzugt, erlaubt oder gesperrt.** Wer nichts anklickt, bekommt trotzdem einen Hafen, der läuft.

💬 **Aus dem Versuch in `labor/menue/` (2026-12-30):** „Erlaubt“ steht dort an jeder Linie und lenkt ab, weil es der Normalfall ist. Im Spiel zeigt eine Linie nur, was davon abweicht: bevorzugt, gesperrt oder was fehlt.

### 2.4 Anschlüsse
Alles mit eigenen Fahrwegen hat sichtbare Ein- und Ausfahrten: Lagergassen, Parkplätze, Tore, Ladestreifen. Eine Straße rastet dort ein und geht ohne Kante über. Ohne Straße fährt man über die Terminalfläche.

### 2.5 Kranbahn: Der Kran bringt seine Schiene mit (💬)
Damit nie die falsche Spurweite liegt, wählt man **zuerst den Kran**:

1. Krane → auf Schienen → Containerbrücke wählen und am Kai entlangziehen. Dabei entsteht die Bahn in der richtigen Spurweite, und der erste Kran steht darauf. An der Maus steht der Preis für beides, getrennt aufgeführt.
2. Weitere Krane derselben Spur setzt man mit einem Klick auf die Bahn. Passende Bahnen leuchten, unpassende bleiben dunkel und nennen den Grund.
3. Verlängert wird die Bahn, indem man an ihrem Ende zieht. Man kann sie anklicken und abreißen wie alles andere.

Schienen ohne Kran stehen nicht im Menü. Die Fahrspuren unter dem Kran gehören zur Bahn, weil der Kran daran entlangfährt. Zwei Spurweiten reichen: 12 m für Drehkrane, 30 m für Containerbrücken ([R23](research/R23-baukatalog.md)). Freie Krane auf Reifen brauchen keine Bahn.

### 2.6 Fahrzeuge: Der Bedarf entsteht aus der Kette (💬)

**Wann meldet das Spiel etwas?** Sobald ein Glied der Kette fehlt, vorher nicht.

| Du baust | Das Spiel meldet |
|---|---|
| ein leeres Terminal | nichts |
| ein Reach-Stacker-Lager | „Braucht Reach Stacker“ am Lager |
| dazu einen Kran | an der Linie zwischen Kran und Lager: „Braucht Zugmaschinen“ |
| stattdessen ein Portalhubwagen-Lager | „Braucht Portalhubwagen“. Zugmaschinen fallen weg, der Portalhubwagen fährt selbst zum Kran |
| ein Portalkran-Lager | nur Zugmaschinen, der Lagerkran ist schon da |

**Wie viele?** Die Meldung nennt eine empfohlene Zahl, zum Beispiel „Reach Stacker 0 von 2, Zugmaschinen 0 von 4“, mit einem Knopf zum Kaufen direkt daneben. Sie rechnet mit Zahl der Krane und Länge des Wegs. Kaufen darf man mehr oder weniger.

**Und später?** Läuft der Betrieb, zählt nur noch, was wirklich passiert: „Kran 1 wartet 18 % der Zeit auf Fahrzeuge“ (schon im [KONZEPT](KONZEPT.md), Abschnitt 4). Stehen Fahrzeuge meistens herum, sagt das Spiel auch das.

**Vor dem Bauen** steht im Menüeintrag schon, was dazugehört: „Braucht Portalhubwagen, etwa 3 je Kran“. So ist der wahre Preis vor der Entscheidung sichtbar.

## 3. 💬 Beispiele

| Kette | Kai | Weg | Lager | Abfahrt |
|---|---|---|---|---|
| Container, klein | Mobilkran | Zugmaschine | Reach Stacker | Lkw in der Gasse |
| Container, groß | Containerbrücke auf Kranbahn | Portalhubwagen, stellt der Kran auf den Boden | Portalhubwagen | feste Lkw-Plätze |
| Kies, einfach | Greiferkran | direkt | Halde in Reichweite | Radlader füllt Kipper |
| Kies, ohne Lager | Greiferkran mit Trichter | – | – | Kipper direkt |
| Getreide | Schneckenentlader | Förderband | Silo | Lkw oder Zug unter dem Silo |

Jede Kette besteht aus denselben fünf Bausteinen. Gibt es eine, die nicht hineinpasst, stimmt der Entwurf noch nicht.

## 4. Die nächste Demo: nur das Zusammenspiel (Umfang von Leon angenommen 2026-12-30)

**Zwei Lagersysteme** (Reach Stacker und Portalhubwagen), **zwei Wege für Kies** (Halde in Reichweite, Halde weiter weg oder direkt in den Lkw). Kein Geldspiel, kein Aufstieg, einfache Modelle.

💬 **Woran man merkt, ob es klappt.** Leon probiert vier Dinge ohne Anleitung:

1. Kran und Lager bauen, herausfinden, was fehlt, und es kaufen.
2. Ein Reach-Stacker-Lager durch ein Portalhubwagen-Lager ersetzen.
3. Kies erst direkt auf die Halde, dann auf eine zweite weiter hinten, und vorhersagen, welchen Weg das Spiel nimmt.
4. Den Weg über die Linie ändern.

Gebaut wird sie auf dem Baulabor nach Auftrag K.

### Testwerkzeug (Leon, 2026-12-30: direkt einplanen)

Leon will in der Demo Dinge besser testen können. Umfang (angenommen 2026-12-30), eine Taste öffnet und schließt es:

| Teil | Was es kann |
|---|---|
| **Fehler merken** | Eine Taste speichert Bild, Spielstand, die letzten Befehle und einen Satz von Leon in einen Ordner. Claude Code lädt genau diese Situation und sucht die Ursache |
| **Situation herstellen** | Schiff rufen (Art, Ladung, Menge), Lkw rufen, Lager füllen oder leeren, Fahrzeuge geben und wegnehmen |
| **Zeit** | anhalten, einen Schritt weiter, sehr schnell, Tageszeit setzen |
| **Warum?** | Klick auf Fahrzeug, Kran oder Lager zeigt Auftrag, Weg, Wartegrund und weshalb dieser Weg gewählt wurde |
| **Regler** | Werte wie Kameratempo und Vorrang der Wege beim Spielen ändern. Die gefundenen Werte lassen sich speichern |
| **Szenen** | fertige Ausgangslagen per Klick laden, eigene speichern |

**Regel:** Das Werkzeug nutzt dieselben Befehle wie das Spiel ([FUNDAMENT.md](FUNDAMENT.md)). Sonst lässt sich eine gemerkte Situation nicht genau nachspielen.
