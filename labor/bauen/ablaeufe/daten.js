// Erzeugt von ablaeufe.ps1. Nicht von Hand ändern.
const ABLAEUFE = [
{
  "kurz": "01-querstrasse",
  "titel": "Querstraße genau rechtwinklig anschließen",
  "absicht": "Von der Straße im Terminal soll eine Straße genau rechtwinklig hinauf zur Landstraße führen.",
  "klicks": 2,
  "tasten": 1,
  "dauer": 2.9,
  "bilder": [
    {"datei": "01.jpg", "art": "taste", "text": "Das Straßenwerkzeug liegt in der Hand.", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 1, "zeit": 0.5},
    {"datei": "02.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "schließt hier an", "klicks": 0, "tasten": 1, "zeit": 1.3},
    {"datei": "03.jpg", "art": "klick", "text": "Der Anfang sitzt auf der Straße im Terminal.", "meldung": "", "zeiger": "schließt hier an", "klicks": 1, "tasten": 1, "zeit": 1.6},
    {"datei": "04.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 1, "zeit": 2.7},
    {"datei": "05.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 1, "zeit": 2.7},
    {"datei": "06.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "senkrecht", "klicks": 1, "tasten": 1, "zeit": 2.7},
    {"datei": "07.jpg", "art": "klick", "text": "Die Straße ist gebaut und schließt an beiden Enden rechtwinklig an.", "meldung": "Straße gebaut: 160 m, 2 Anschlüsse", "zeiger": "schließt hier an", "klicks": 2, "tasten": 1, "zeit": 2.9}
  ]
}
,
{
  "kurz": "02-bogen",
  "titel": "90-Grad-Bogen am Ende der Landstraße",
  "absicht": "Die Landstraße soll am westlichen Ende in einem Viertelkreis nach Norden abbiegen.",
  "klicks": 3,
  "tasten": 2,
  "dauer": 4.5,
  "bilder": [
    {"datei": "01.jpg", "art": "taste", "text": "Das Straßenwerkzeug liegt in der Hand.", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 1, "zeit": 0.5},
    {"datei": "02.jpg", "art": "taste", "text": "Die Form ist jetzt „Bogen“: Anfang, Richtungspunkt, Ende.", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 2, "zeit": 1.0},
    {"datei": "03.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "schließt hier an", "klicks": 0, "tasten": 2, "zeit": 1.8},
    {"datei": "04.jpg", "art": "klick", "text": "Der Anfang sitzt auf dem Ende der Landstraße.", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 2, "zeit": 2.1},
    {"datei": "05.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "in Verlängerung", "klicks": 1, "tasten": 2, "zeit": 3.1},
    {"datei": "06.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "in Verlängerung", "klicks": 1, "tasten": 2, "zeit": 3.1},
    {"datei": "07.jpg", "art": "klick", "text": "Der Richtungspunkt liegt in der Verlängerung der Landstraße.", "meldung": "", "zeiger": "", "klicks": 2, "tasten": 2, "zeit": 3.3},
    {"datei": "08.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "Die Kurve ist hier enger als 15 m, hat nur 14,8 m Halbmesser. Zieh den Bogen weiter.", "klicks": 2, "tasten": 2, "zeit": 4.3},
    {"datei": "09.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "", "klicks": 2, "tasten": 2, "zeit": 4.3},
    {"datei": "10.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "gleiche Schenkel", "klicks": 2, "tasten": 2, "zeit": 4.3},
    {"datei": "11.jpg", "art": "klick", "text": "Der Bogen ist gebaut: ein Viertelkreis nach Norden.", "meldung": "Straße gebaut: 97,4 m, 1 Anschluss", "zeiger": "", "klicks": 3, "tasten": 2, "zeit": 4.5}
  ]
}
,
{
  "kurz": "03-s-kurve",
  "titel": "S-Kurve am Kai entlang",
  "absicht": "Eine Straße soll hinter der Kaimauer entlanglaufen und ihren Knick in zwei Schwüngen mitmachen.",
  "klicks": 6,
  "tasten": 3,
  "dauer": 7.4,
  "bilder": [
    {"datei": "01.jpg", "art": "taste", "text": "Das Straßenwerkzeug liegt in der Hand.", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 1, "zeit": 0.5},
    {"datei": "02.jpg", "art": "taste", "text": "Bogen", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 2, "zeit": 1.0},
    {"datei": "03.jpg", "art": "taste", "text": "Die Form ist jetzt „Freie Kurve“: Jeder Klick baut ein Stück weiter.", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 3, "zeit": 1.5},
    {"datei": "04.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 3, "zeit": 2.3},
    {"datei": "05.jpg", "art": "klick", "text": "Der Anfang ist gesetzt.", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 3, "zeit": 2.6},
    {"datei": "06.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 3, "zeit": 3.3},
    {"datei": "07.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 3, "zeit": 3.3},
    {"datei": "08.jpg", "art": "klick", "text": "Das erste Stück ist gebaut, gerade nach Osten.", "meldung": "Straße gebaut: 60 m", "zeiger": "schließt hier an", "klicks": 2, "tasten": 3, "zeit": 3.6},
    {"datei": "09.jpg", "art": "weg", "text": "", "meldung": "Straße gebaut: 60 m", "zeiger": "", "klicks": 2, "tasten": 3, "zeit": 4.5},
    {"datei": "10.jpg", "art": "ziel", "text": "", "meldung": "Straße gebaut: 60 m", "zeiger": "", "klicks": 2, "tasten": 3, "zeit": 4.5},
    {"datei": "11.jpg", "art": "klick", "text": "Das zweite Stück biegt nach rechts ab und läuft neben dem schrägen Kai.", "meldung": "Straße gebaut: 102,8 m, 1 Anschluss", "zeiger": "schließt hier an", "klicks": 3, "tasten": 3, "zeit": 4.7},
    {"datei": "12.jpg", "art": "weg", "text": "", "meldung": "Straße gebaut: 102,8 m, 1 Anschluss", "zeiger": "", "klicks": 3, "tasten": 3, "zeit": 5.8},
    {"datei": "13.jpg", "art": "ziel", "text": "", "meldung": "Straße gebaut: 102,8 m, 1 Anschluss", "zeiger": "40 m hinter Kaimauer 1", "klicks": 3, "tasten": 3, "zeit": 5.8},
    {"datei": "14.jpg", "art": "klick", "text": "Das dritte Stück biegt zurück nach links.", "meldung": "Straße gebaut: 120,1 m, 1 Anschluss", "zeiger": "schließt hier an", "klicks": 4, "tasten": 3, "zeit": 6.0},
    {"datei": "15.jpg", "art": "weg", "text": "", "meldung": "Straße gebaut: 120,1 m, 1 Anschluss", "zeiger": "", "klicks": 4, "tasten": 3, "zeit": 6.9},
    {"datei": "16.jpg", "art": "ziel", "text": "", "meldung": "Straße gebaut: 120,1 m, 1 Anschluss", "zeiger": "", "klicks": 4, "tasten": 3, "zeit": 6.9},
    {"datei": "17.jpg", "art": "klick", "text": "Das letzte Stück läuft neben dem geraden Kai aus.", "meldung": "Straße gebaut: 70,2 m, 1 Anschluss", "zeiger": "schließt hier an", "klicks": 5, "tasten": 3, "zeit": 7.1},
    {"datei": "18.jpg", "art": "rechts", "text": "Die Kette ist beendet.", "meldung": "Straße gebaut: 70,2 m, 1 Anschluss", "zeiger": "schließt hier an", "klicks": 6, "tasten": 3, "zeit": 7.4}
  ]
}
,
{
  "kurz": "04-parallel",
  "titel": "Parallele Straße im festen Abstand",
  "absicht": "Südlich der Landstraße soll eine zweite Straße genau parallel laufen, 40 m daneben.",
  "klicks": 4,
  "tasten": 1,
  "dauer": 5.2,
  "bilder": [
    {"datei": "01.jpg", "art": "taste", "text": "Das Straßenwerkzeug liegt in der Hand.", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 1, "zeit": 0.5},
    {"datei": "02.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 1, "zeit": 1.4},
    {"datei": "03.jpg", "art": "klick", "text": "Die Hilfe „Parallel“ ist an: 40 m neben jeder geraden Straße liegt eine Hilfslinie.", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 1, "zeit": 1.7},
    {"datei": "04.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "parallel, 40 m Abstand", "klicks": 1, "tasten": 1, "zeit": 2.5},
    {"datei": "05.jpg", "art": "klick", "text": "Der Anfang sitzt auf der Parallele.", "meldung": "", "zeiger": "", "klicks": 2, "tasten": 1, "zeit": 2.7},
    {"datei": "06.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "parallel, 40 m Abstand", "klicks": 2, "tasten": 1, "zeit": 4.7},
    {"datei": "07.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "parallel, 40 m Abstand", "klicks": 2, "tasten": 1, "zeit": 4.7},
    {"datei": "08.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "parallel, 40 m Abstand", "klicks": 2, "tasten": 1, "zeit": 4.7},
    {"datei": "09.jpg", "art": "klick", "text": "Die Straße ist gebaut, 40 m neben der Landstraße und parallel zu ihr.", "meldung": "Straße gebaut: 198 m", "zeiger": "schließt hier an", "klicks": 3, "tasten": 1, "zeit": 5.0},
    {"datei": "10.jpg", "art": "rechts", "text": "Die Kette ist beendet.", "meldung": "Straße gebaut: 198 m", "zeiger": "schließt hier an", "klicks": 4, "tasten": 1, "zeit": 5.2}
  ]
}
,
{
  "kurz": "05-lager-strasse",
  "titel": "Lager an die Straße setzen und die Straße hindurchziehen",
  "absicht": "Ein Containerlager soll parallel zur Straße im Terminal stehen. Danach soll eine Straße der Länge nach durch seine Gasse laufen.",
  "klicks": 5,
  "tasten": 2,
  "dauer": 8.6,
  "bilder": [
    {"datei": "01.jpg", "art": "taste", "text": "Das Lagerwerkzeug liegt in der Hand.", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 1, "zeit": 0.5},
    {"datei": "02.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 1, "zeit": 1.3},
    {"datei": "03.jpg", "art": "klick", "text": "Die erste Ecke sitzt am Rand der Straße.", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 1, "zeit": 1.6},
    {"datei": "04.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 1, "zeit": 2.8},
    {"datei": "05.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 1, "zeit": 2.8},
    {"datei": "06.jpg", "art": "klick", "text": "Die Vorderkante liegt parallel zur Straße.", "meldung": "", "zeiger": "", "klicks": 2, "tasten": 1, "zeit": 3.1},
    {"datei": "07.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "126,5 × 23 m · 1 Block · 30 Plätze", "klicks": 2, "tasten": 1, "zeit": 4.0},
    {"datei": "08.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "126,5 × 70,4 m · 2 Blöcke · 100 Plätze", "klicks": 2, "tasten": 1, "zeit": 4.0},
    {"datei": "09.jpg", "art": "klick", "text": "Das Lager ist gebaut.", "meldung": "Containerlager 1 gebaut: 126,5 × 70,4 m · 2 Blöcke · 100 Plätze", "zeiger": "", "klicks": 3, "tasten": 1, "zeit": 4.2},
    {"datei": "10.jpg", "art": "taste", "text": "Das Straßenwerkzeug liegt in der Hand.", "meldung": "Containerlager 1 gebaut: 126,5 × 70,4 m · 2 Blöcke · 100 Plätze", "zeiger": "schließt hier an die Einfahrt von Containerlager 1 an", "klicks": 3, "tasten": 2, "zeit": 4.7},
    {"datei": "11.jpg", "art": "weg", "text": "", "meldung": "Containerlager 1 gebaut: 126,5 × 70,4 m · 2 Blöcke · 100 Plätze", "zeiger": "", "klicks": 3, "tasten": 2, "zeit": 6.3},
    {"datei": "12.jpg", "art": "ziel", "text": "", "meldung": "Containerlager 1 gebaut: 126,5 × 70,4 m · 2 Blöcke · 100 Plätze", "zeiger": "durch die Gasse von Containerlager 1", "klicks": 3, "tasten": 2, "zeit": 6.3},
    {"datei": "13.jpg", "art": "klick", "text": "Der Anfang liegt vor dem Lager auf der Achse der Gasse.", "meldung": "Containerlager 1 gebaut: 126,5 × 70,4 m · 2 Blöcke · 100 Plätze", "zeiger": "", "klicks": 4, "tasten": 2, "zeit": 6.5},
    {"datei": "14.jpg", "art": "weg", "text": "", "meldung": "Containerlager 1 gebaut: 126,5 × 70,4 m · 2 Blöcke · 100 Plätze", "zeiger": "Die Straße führt hier durch das Containerlager 1. Zieh sie gerade und der Länge nach ganz durch eine Gasse, oder führ sie daran vorbei.", "klicks": 4, "tasten": 2, "zeit": 8.3},
    {"datei": "15.jpg", "art": "weg", "text": "", "meldung": "Containerlager 1 gebaut: 126,5 × 70,4 m · 2 Blöcke · 100 Plätze", "zeiger": "Die Straße führt hier durch das Containerlager 1. Zieh sie gerade und der Länge nach ganz durch eine Gasse, oder führ sie daran vorbei.", "klicks": 4, "tasten": 2, "zeit": 8.3},
    {"datei": "16.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "durch die Gasse von Containerlager 1", "klicks": 4, "tasten": 2, "zeit": 8.3},
    {"datei": "17.jpg", "art": "klick", "text": "Die Straße ist gebaut. Im Lager ist die Gasse die Straße.", "meldung": "Straße gebaut: 190 m, davon 126,5 m durch die Gasse, 2 Anschlüsse", "zeiger": "", "klicks": 5, "tasten": 2, "zeit": 8.6}
  ]
}
,
{
  "kurz": "06-kreuzung",
  "titel": "Über die Landstraße hinweg: eine Kreuzung",
  "absicht": "Eine neue Straße soll die Landstraße rechtwinklig kreuzen.",
  "klicks": 3,
  "tasten": 1,
  "dauer": 3.2,
  "bilder": [
    {"datei": "01.jpg", "art": "taste", "text": "Das Straßenwerkzeug liegt in der Hand.", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 1, "zeit": 0.5},
    {"datei": "02.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 1, "zeit": 1.3},
    {"datei": "03.jpg", "art": "klick", "text": "Der Anfang ist gesetzt, nördlich der Landstraße.", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 1, "zeit": 1.6},
    {"datei": "04.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 1, "zeit": 2.7},
    {"datei": "05.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 1, "zeit": 2.7},
    {"datei": "06.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 1, "zeit": 2.7},
    {"datei": "07.jpg", "art": "klick", "text": "Die Straße ist gebaut. Wo sie die Landstraße kreuzt, ist eine Kreuzung entstanden.", "meldung": "Straße gebaut: 120 m, 1 Anschluss", "zeiger": "schließt hier an", "klicks": 2, "tasten": 1, "zeit": 2.9},
    {"datei": "08.jpg", "art": "rechts", "text": "Die Kette ist beendet.", "meldung": "Straße gebaut: 120 m, 1 Anschluss", "zeiger": "schließt hier an", "klicks": 3, "tasten": 1, "zeit": 3.2}
  ]
}
,
{
  "kurz": "07-zurueck",
  "titel": "Verklickt: Rechtsklick nimmt einen Klick zurück",
  "absicht": "Von der Landstraße soll ein Viertelkreis erst nach Süden und dann nach Westen führen. Der Richtungspunkt wird zuerst falsch gesetzt.",
  "klicks": 5,
  "tasten": 2,
  "dauer": 5.5,
  "bilder": [
    {"datei": "01.jpg", "art": "taste", "text": "Das Straßenwerkzeug liegt in der Hand.", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 1, "zeit": 0.5},
    {"datei": "02.jpg", "art": "taste", "text": "Die Form ist jetzt „Bogen“.", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 2, "zeit": 1.0},
    {"datei": "03.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "schließt hier an", "klicks": 0, "tasten": 2, "zeit": 1.8},
    {"datei": "04.jpg", "art": "klick", "text": "Der Anfang sitzt auf der Landstraße.", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 2, "zeit": 2.1},
    {"datei": "05.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 2, "zeit": 3.0},
    {"datei": "06.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 2, "zeit": 3.0},
    {"datei": "07.jpg", "art": "klick", "text": "Der Richtungspunkt ist gesetzt, aber schief.", "meldung": "", "zeiger": "", "klicks": 2, "tasten": 2, "zeit": 3.2},
    {"datei": "08.jpg", "art": "rechts", "text": "Der Richtungspunkt ist wieder weg, der Anfang steht noch.", "meldung": "", "zeiger": "", "klicks": 3, "tasten": 2, "zeit": 3.5},
    {"datei": "09.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "", "klicks": 3, "tasten": 2, "zeit": 4.2},
    {"datei": "10.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "", "klicks": 3, "tasten": 2, "zeit": 4.2},
    {"datei": "11.jpg", "art": "klick", "text": "Der Richtungspunkt liegt jetzt genau senkrecht unter dem Anfang.", "meldung": "", "zeiger": "", "klicks": 4, "tasten": 2, "zeit": 4.4},
    {"datei": "12.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "Die Kurve ist hier enger als 15 m, hat nur 14,8 m Halbmesser. Zieh den Bogen weiter.", "klicks": 4, "tasten": 2, "zeit": 5.3},
    {"datei": "13.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "", "klicks": 4, "tasten": 2, "zeit": 5.3},
    {"datei": "14.jpg", "art": "klick", "text": "Der Bogen ist gebaut.", "meldung": "Straße gebaut: 81,8 m, 1 Anschluss", "zeiger": "", "klicks": 5, "tasten": 2, "zeit": 5.5}
  ]
}
,
{
  "kurz": "08-frei",
  "titel": "Krummer Winkel gewollt: Umschalt setzt das Einrasten aus",
  "absicht": "Von der Landstraße soll eine Straße in einem krummen Winkel abgehen, den das Einrasten nicht anbietet.",
  "klicks": 3,
  "tasten": 2,
  "dauer": 3.5,
  "bilder": [
    {"datei": "01.jpg", "art": "taste", "text": "Das Straßenwerkzeug liegt in der Hand.", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 1, "zeit": 0.5},
    {"datei": "02.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "schließt hier an", "klicks": 0, "tasten": 1, "zeit": 1.3},
    {"datei": "03.jpg", "art": "klick", "text": "Der Anfang sitzt auf der Landstraße.", "meldung": "", "zeiger": "schließt hier an", "klicks": 1, "tasten": 1, "zeit": 1.6},
    {"datei": "04.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 1, "zeit": 2.6},
    {"datei": "05.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 1, "zeit": 2.6},
    {"datei": "06.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 1, "zeit": 2.6},
    {"datei": "07.jpg", "art": "taste", "text": "Umschalt ist gedrückt: Die Hilfen sind aus, die Linie folgt genau der Maus.", "meldung": "", "zeiger": "frei, ohne Einrasten", "klicks": 1, "tasten": 2, "zeit": 3.0},
    {"datei": "08.jpg", "art": "klick", "text": "Die Straße ist gebaut, in 58,8 Grad zur Landstraße statt in 60.", "meldung": "Straße gebaut: 83 m, 1 Anschluss", "zeiger": "schließt hier an", "klicks": 2, "tasten": 2, "zeit": 3.3},
    {"datei": "09.jpg", "art": "los", "text": "Umschalt ist losgelassen.", "meldung": "Straße gebaut: 83 m, 1 Anschluss", "zeiger": "schließt hier an", "klicks": 2, "tasten": 2, "zeit": 3.3},
    {"datei": "10.jpg", "art": "rechts", "text": "Die Kette ist beendet.", "meldung": "Straße gebaut: 83 m, 1 Anschluss", "zeiger": "schließt hier an", "klicks": 3, "tasten": 2, "zeit": 3.5}
  ]
}
,
{
  "kurz": "09-parkplatz",
  "titel": "Parkstreifen an die Landstraße",
  "absicht": "An der Nordseite der Landstraße soll ein Parkstreifen für Zugmaschinen liegen.",
  "klicks": 2,
  "tasten": 1,
  "dauer": 3.4,
  "bilder": [
    {"datei": "01.jpg", "art": "taste", "text": "Das Parkwerkzeug liegt in der Hand.", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 1, "zeit": 0.5},
    {"datei": "02.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "folgt dieser Straße", "klicks": 0, "tasten": 1, "zeit": 1.3},
    {"datei": "03.jpg", "art": "klick", "text": "Der Anfang des Streifens sitzt an der Straße.", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 1, "zeit": 1.6},
    {"datei": "04.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "1 Stellplatz für Zugmaschinen", "klicks": 1, "tasten": 1, "zeit": 3.1},
    {"datei": "05.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "3 Stellplätze für Zugmaschinen", "klicks": 1, "tasten": 1, "zeit": 3.1},
    {"datei": "06.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "5 Stellplätze für Zugmaschinen", "klicks": 1, "tasten": 1, "zeit": 3.1},
    {"datei": "07.jpg", "art": "klick", "text": "Der Parkstreifen ist gebaut.", "meldung": "Parkstreifen 1 gebaut: 5 Stellplätze für Zugmaschinen", "zeiger": "folgt dieser Straße", "klicks": 2, "tasten": 1, "zeit": 3.4}
  ]
}
,
{
  "kurz": "10-krane",
  "titel": "Zwei Krane am Kai, mit Platz zum Drehen",
  "absicht": "Am geraden Kai sollen zwei Mobilkrane stehen, die sich beim Schwenken nicht ins Gehege kommen.",
  "klicks": 2,
  "tasten": 1,
  "dauer": 3.4,
  "bilder": [
    {"datei": "01.jpg", "art": "taste", "text": "Der Mobilkran liegt in der Hand.", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 1, "zeit": 0.5},
    {"datei": "02.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "Abschnitt 1b, 100 m gerade Kante", "klicks": 0, "tasten": 1, "zeit": 1.3},
    {"datei": "03.jpg", "art": "klick", "text": "Der erste Kran steht.", "meldung": "Mobilkran 1 gebaut: Abschnitt 1b, 100 m gerade Kante", "zeiger": "", "klicks": 1, "tasten": 1, "zeit": 1.6},
    {"datei": "04.jpg", "art": "weg", "text": "", "meldung": "Mobilkran 1 gebaut: Abschnitt 1b, 100 m gerade Kante", "zeiger": "Abschnitt 1b, 100 m gerade Kante / !  Mobilkran 1 im Drehkreis", "klicks": 1, "tasten": 1, "zeit": 2.3},
    {"datei": "05.jpg", "art": "ziel", "text": "", "meldung": "Mobilkran 1 gebaut: Abschnitt 1b, 100 m gerade Kante", "zeiger": "Abschnitt 1b, 100 m gerade Kante / !  Mobilkran 1 im Drehkreis", "klicks": 1, "tasten": 1, "zeit": 2.3},
    {"datei": "06.jpg", "art": "hinweis", "text": "Hier stünde der zweite Kran im Drehkreis des ersten: Der Kreis ist gelb.", "meldung": "Mobilkran 1 gebaut: Abschnitt 1b, 100 m gerade Kante", "zeiger": "Abschnitt 1b, 100 m gerade Kante / !  Mobilkran 1 im Drehkreis", "klicks": 1, "tasten": 1, "zeit": 2.3},
    {"datei": "07.jpg", "art": "weg", "text": "", "meldung": "Mobilkran 1 gebaut: Abschnitt 1b, 100 m gerade Kante", "zeiger": "Abschnitt 1b, 100 m gerade Kante / !  Mobilkran 1 im Drehkreis", "klicks": 1, "tasten": 1, "zeit": 3.1},
    {"datei": "08.jpg", "art": "ziel", "text": "", "meldung": "Mobilkran 1 gebaut: Abschnitt 1b, 100 m gerade Kante", "zeiger": "Abschnitt 1b, 100 m gerade Kante", "klicks": 1, "tasten": 1, "zeit": 3.1},
    {"datei": "09.jpg", "art": "klick", "text": "Der zweite Kran steht, sein Kreis war grün.", "meldung": "Mobilkran 2 gebaut: Abschnitt 1b, 100 m gerade Kante", "zeiger": "", "klicks": 2, "tasten": 1, "zeit": 3.4}
  ]
}
,
{
  "kurz": "11-verschieben",
  "titel": "Ein Straßenende verschieben",
  "absicht": "Die Stichstraße steht schief. Ihr Ende soll so verschoben werden, dass sie genau rechtwinklig von der Straße im Terminal abgeht, und dabei etwas länger werden.",
  "klicks": 2,
  "tasten": 1,
  "dauer": 2.4,
  "bilder": [
    {"datei": "01.jpg", "art": "taste", "text": "Das Werkzeug „Verschieben“ liegt in der Hand.", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 1, "zeit": 0.5},
    {"datei": "02.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "Straßenende verschieben", "klicks": 0, "tasten": 1, "zeit": 1.3},
    {"datei": "03.jpg", "art": "klick", "text": "Das Straßenende hängt an der Maus.", "meldung": "", "zeiger": "", "klicks": 1, "tasten": 1, "zeit": 1.6},
    {"datei": "04.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "senkrecht an der Kreuzung", "klicks": 1, "tasten": 1, "zeit": 2.2},
    {"datei": "05.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "senkrecht an der Kreuzung", "klicks": 1, "tasten": 1, "zeit": 2.2},
    {"datei": "06.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "senkrecht an der Kreuzung", "klicks": 1, "tasten": 1, "zeit": 2.2},
    {"datei": "07.jpg", "art": "klick", "text": "Das Ende ist abgesetzt. Die Straße steht jetzt genau rechtwinklig auf der Straße im Terminal.", "meldung": "Verschoben: 1 Straße folgt", "zeiger": "Straßenende verschieben", "klicks": 2, "tasten": 1, "zeit": 2.4}
  ]
}
,
{
  "kurz": "12-lager-groesser",
  "titel": "Ein Lager an der Kante größer ziehen",
  "absicht": "Das Containerlager soll nach hinten um Reihen wachsen. Was steht, bleibt stehen.",
  "klicks": 2,
  "tasten": 1,
  "dauer": 2.5,
  "bilder": [
    {"datei": "01.jpg", "art": "taste", "text": "Das Werkzeug „Verschieben“ liegt in der Hand.", "meldung": "", "zeiger": "", "klicks": 0, "tasten": 1, "zeit": 0.5},
    {"datei": "02.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "Containerlager 1 an dieser Kante größer oder kleiner ziehen", "klicks": 0, "tasten": 1, "zeit": 1.3},
    {"datei": "03.jpg", "art": "klick", "text": "Die hintere Kante hängt an der Maus.", "meldung": "", "zeiger": "126,5 × 68,5 m · 2 Blöcke · 90 Plätze", "klicks": 1, "tasten": 1, "zeit": 1.6},
    {"datei": "04.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "126,5 × 81,5 m · 3 Blöcke · 140 Plätze", "klicks": 1, "tasten": 1, "zeit": 2.3},
    {"datei": "05.jpg", "art": "weg", "text": "", "meldung": "", "zeiger": "126,5 × 94,5 m · 3 Blöcke · 150 Plätze", "klicks": 1, "tasten": 1, "zeit": 2.3},
    {"datei": "06.jpg", "art": "ziel", "text": "", "meldung": "", "zeiger": "126,5 × 107 m · 3 Blöcke · 180 Plätze", "klicks": 1, "tasten": 1, "zeit": 2.3},
    {"datei": "07.jpg", "art": "klick", "text": "Das Lager ist tiefer geworden: 3 Blöcke statt 2, 180 Plätze statt 100.", "meldung": "Containerlager 1 jetzt: 126,5 × 107 m · 3 Blöcke · 180 Plätze", "zeiger": "Terminal 1 verschieben", "klicks": 2, "tasten": 1, "zeit": 2.5}
  ]
}

];
