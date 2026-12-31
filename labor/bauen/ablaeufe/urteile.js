// Die Urteile der fremden Agenten, kurz. Die ganzen Berichte: urteil-1.md bis urteil-4.md.
const URTEILE = {
 "01-querstrasse": {
  "abnehmer": [
   {
    "name": "Abnehmer 1",
    "ergebnis": "bestanden",
    "grund": "160 m, zweimal 90 Grad und beide Anschlüsse waren vor dem Klick ablesbar."
   },
   {
    "name": "Abnehmer 2",
    "ergebnis": "bestanden",
    "grund": "Winkel 90 Grad und beide Anschlüsse klar ablesbar."
   }
  ]
 },
 "02-bogen": {
  "abnehmer": [
   {
    "name": "Abnehmer 1",
    "ergebnis": "bestanden",
    "grund": "Bogen mit 90 Grad zwischen den Schenkeln und Anschluss am Straßenende ablesbar. Winkelschilder direkt nach dem Klick (45, 135 Grad) sind falsche Fährten."
   },
   {
    "name": "Abnehmer 2",
    "ergebnis": "bestanden",
    "grund": "Bogen mit 90 Grad und Anschluss am Straßenende eindeutig."
   }
  ],
  "anmerkung": "Geändert nach dem Urteil: Gleich nach einem Klick zeigt die Straße keinen Stummel mit Winkel und Länge mehr, bis die Maus sich rührt. Die Bilder hier sind danach neu aufgenommen, beurteilt wurde die Fassung davor."
 },
 "03-s-kurve": {
  "gesamt": "bestanden",
  "abnehmer": [
   {
    "name": "Abnehmer 1",
    "ergebnis": "durchgefallen",
    "grund": "Bei der freien Kurve steht die Gradzahl (45, 55,6, 30 Grad) ohne Winkelmarke und ohne Bezug da, und „senkrecht am Straßenende“ ließ sich keinem Straßenende zuordnen."
   },
   {
    "name": "Abnehmer 2",
    "ergebnis": "durchgefallen",
    "grund": "Bau und Anschluss trafen bei allen fünf Klicks zu, aber die Winkelzahl steht bei drei Klicks ohne Bezug da."
   },
   {
    "name": "Abnehmer 3 (Nachprüfung)",
    "ergebnis": "bestanden",
    "grund": "Mit Vorbehalten: Alle fünf Klicks samt Winkel und Bezug vorhergesagt. „Kaimauer 1“ ist nirgends hervorgehoben, dünne Hilfslinien ohne Beschriftung, Schilder verdecken die Leiste."
   },
   {
    "name": "Abnehmer 4 (Nachprüfung)",
    "ergebnis": "bestanden",
    "grund": "Mit Vorbehalten: Alle fünf Klicks richtig vorhergesagt. „senkrecht am Straßenende“ ist missverständlich, die Drehung nennt keine Richtung."
   }
  ],
  "anmerkung": "Erster Durchgang durchgefallen. Danach geändert: Die freie Kurve zeigt beide Richtungen als Linien und dazwischen einen Winkelbogen mit „Drehung“, die Kamera zeigt die Straße, auf die sich die Hilfslinie bezieht. Zwei neue fremde Agenten haben nur diesen Ablauf noch einmal beurteilt. Nach ihrem Urteil noch einmal aufgenommen: Die Kamera steht näher, damit kein Schild unter der Leiste liegt, und das letzte Stück endet frei statt an der Hilfslinie zum Straßenende, die beide missverständlich fanden (das Wort dazu heißt jetzt „auf Höhe des Straßenendes“). Diese letzte Fassung hat kein Fremder mehr gesehen."
 },
 "04-parallel": {
  "abnehmer": [
   {
    "name": "Abnehmer 1",
    "ergebnis": "bestanden",
    "grund": "„parallel, 40 m Abstand“ und der fehlende Anschluss ablesbar. Der Schalter „Parallel“ zeigt direkt nach dem Klick keine Veränderung."
   },
   {
    "name": "Abnehmer 2",
    "ergebnis": "bestanden",
    "grund": "Parallele mit 40 m klar. Der Schalter zeigt seinen Zustand erst, wenn die Maus weg ist."
   }
  ],
  "anmerkung": "Geändert nach dem Urteil: Ein Schalter, der an ist, bleibt auch unter der Maus blau. Die Bilder hier sind danach neu aufgenommen, beurteilt wurde die Fassung davor."
 },
 "05-lager-strasse": {
  "abnehmer": [
   {
    "name": "Abnehmer 1",
    "ergebnis": "bestanden",
    "grund": "Lager und Anschluss an beide Enden der Gasse ablesbar. Die Vorschau nennt aber 190 m, gemeldet werden 63,5 m."
   },
   {
    "name": "Abnehmer 2",
    "ergebnis": "bestanden",
    "grund": "Alle fünf Vorhersagen trafen zu. Die Gasse ist in der Vorschau des Lagers kaum zu sehen, Vorschau 190 m gegen Meldung 63,5 m."
   }
  ],
  "anmerkung": "Geändert nach dem Urteil: Die Meldung nennt die ganze Länge und was davon Gasse ist („190 m, davon 126,5 m durch die Gasse“). Die Ablehnung mitten in der Gasse sagt jetzt, dass man ganz hindurchziehen soll. Die Bilder hier sind danach neu aufgenommen, beurteilt wurde die Fassung davor."
 },
 "06-kreuzung": {
  "abnehmer": [
   {
    "name": "Abnehmer 1",
    "ergebnis": "bestanden",
    "grund": "Kreuzung, 90 Grad und ein Anschluss klar ablesbar."
   },
   {
    "name": "Abnehmer 2",
    "ergebnis": "bestanden",
    "grund": "Kreuzung mit 90 Grad klar."
   }
  ]
 },
 "07-zurueck": {
  "abnehmer": [
   {
    "name": "Abnehmer 1",
    "ergebnis": "bestanden",
    "grund": "60 Grad, dann 90 Grad zur Straße und die Einmündung ablesbar. Zwei gleich aussehende 90-Grad-Schilder messen Verschiedenes."
   },
   {
    "name": "Abnehmer 2",
    "ergebnis": "bestanden",
    "grund": "60 Grad, nach dem Rechtsklick 90 Grad, Abzweig klar."
   }
  ]
 },
 "08-frei": {
  "abnehmer": [
   {
    "name": "Abnehmer 1",
    "ergebnis": "bestanden",
    "grund": "58,8 Grad zur Straße und die schräge Einmündung ablesbar. Dass eine Taste das Einrasten ausschaltet, zeigt nur die Farbe des Schilds."
   },
   {
    "name": "Abnehmer 2",
    "ergebnis": "bestanden",
    "grund": "Freier Winkel 58,8 Grad ablesbar. Die gehaltene Taste wird nirgends benannt."
   }
  ],
  "anmerkung": "Geändert nach dem Urteil: Solange Umschalt gehalten ist, steht „frei, ohne Einrasten“ am Zeiger. Die Bilder hier sind danach neu aufgenommen, beurteilt wurde die Fassung davor."
 },
 "09-parkplatz": {
  "abnehmer": [
   {
    "name": "Abnehmer 1",
    "ergebnis": "bestanden",
    "grund": "5 Stellplätze, Seite und Anschluss vor dem Bauklick ablesbar. Vor dem ersten Klick ist die Seite nicht angezeigt."
   },
   {
    "name": "Abnehmer 2",
    "ergebnis": "bestanden",
    "grund": "Seite und Platzzahl in der Vorschau sichtbar."
   }
  ]
 },
 "10-krane": {
  "abnehmer": [
   {
    "name": "Abnehmer 1",
    "ergebnis": "bestanden",
    "grund": "Standort, Abschnitt 1b und der freie Kreis (grün statt gelb) ablesbar. Die Vorschau des Krans sieht aus wie gebaut."
   },
   {
    "name": "Abnehmer 2",
    "ergebnis": "bestanden",
    "grund": "Abschnitt der Kaimauer und die Warnung des Kreises verständlich."
   }
  ]
 },
 "11-verschieben": {
  "abnehmer": [
   {
    "name": "Abnehmer 1",
    "ergebnis": "bestanden",
    "grund": "122 m, 90 Grad an der Einmündung und das freie Ende ablesbar. Am bewegten Ende fehlt der Ring."
   },
   {
    "name": "Abnehmer 2",
    "ergebnis": "bestanden",
    "grund": "90 Grad und 122 m klar. Schon das Aufnehmen richtet die Straße in der Vorschau neu aus."
   }
  ],
  "anmerkung": "Geändert nach dem Urteil: Nach dem Aufnehmen bleibt das Ende liegen, bis die Maus sich rührt. Die Bilder hier sind danach neu aufgenommen, beurteilt wurde die Fassung davor."
 },
 "12-lager-groesser": {
  "abnehmer": [
   {
    "name": "Abnehmer 1",
    "ergebnis": "bestanden",
    "grund": "Neue Größe (126,5 × 107 m, 3 Blöcke, 180 Plätze) ablesbar."
   },
   {
    "name": "Abnehmer 2",
    "ergebnis": "bestanden",
    "grund": "Maße, Blöcke und Plätze klar."
   }
  ]
 }
};
