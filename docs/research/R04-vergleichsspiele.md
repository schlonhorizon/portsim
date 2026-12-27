# R04 Vergleichsspiele: Zeit, Geld, Pleite, Mehrspieler

Stand 2026-12-27 · Bearbeitet von Claude · Auftrag: [AUFTRAEGE.md](AUFTRAEGE.md), Regeln: [README](README.md)

**Lesehilfe**

- `[Q1]` verweist auf die Quellenliste in Abschnitt 16.
- **Ableitung:** selbst gerechnet, mit Rechenweg.
- **Eine Quelle:** nicht unabhängig bestätigt.
- **Spieler:** Aussage aus einem Forum. Sie zeigt, dass es diese Meinung gibt, nicht wie verbreitet sie ist.
- `💬 Vorschlag:` ist eine Idee fürs Spiel und keine Tatsache.
- Aussagen ohne Quelle und ohne diese Kennzeichnung sind Einordnung und nicht belegt.

## 1. Kurzfassung

- **Zeit: Faktor 30 ist weniger extrem, als er klingt.** Ein Hafen-Lkw mit 30 km/h wäre dann am Bildschirm etwa so schnell wie ein Auto mit Tempo 100 in Cities: Skylines 1 auf Stufe 3 (Ableitung, Abschnitt 3).
- **Uhr und Verkehr laufen in beiden Teilen immer im selben Verhältnis,** die Stufen beschleunigen beides zugleich. Was auseinanderläuft, ist der Abstand: In Teil 2 geht die Uhr rund 20-mal schneller als die Autos.
- **Dieser Abstand stört.** Mindestens drei Mods verkleinern ihn, zwei davon mit genau der Begründung, dass Fahrten zu viele Spielstunden dauern [Q5, Q6, Q7]. Leons Gefühl trifft also einen bekannten Schwachpunkt. Synchron zu beginnen ist gut begründet.
- **Pleite beendet selten ein Spiel.** Selbst OpenTTD, das Firmen auflöst, lässt den Einzelspieler ausdrücklich weitermachen [Q9]. In den gefundenen Stimmen ist die Klage häufiger, dass Geld nach kurzer Zeit egal ist.
- **Fuhrpark: Lästig wird das Ersetzen einzelner Fahrzeuge,** weniger das Kaufen. Es braucht von Anfang an eine Regel für Erneuerung und Sammelbefehle.
- **Mehrspieler und Vorspulen vertragen sich schlecht.** Anno 1800 und OpenTTD schalten Vorspulen im Mehrspieler ab [Q10, Q15]. PORTSIM will beides. [R05](R05-technik.md) hält das rechnerisch für machbar, ein Spiel, das es vormacht, wurde nicht gefunden. Das ist das größte Risiko aus diesem Auftrag.
- **Stau darf nicht wegzaubern.** Cities: Skylines lässt festsitzende Autos verschwinden, damit Anfänger nicht scheitern [Q3]. PORTSIM kann das nicht, braucht also einen eigenen Schutz gegen den völligen Stillstand.
- **Neu:** Transport Fever 3 ist am 29. September 2026 erschienen [Q18] und der wichtigste aktuelle Vergleich.
- **Größte Lücken:** Tropico 6, Planet Zoo und Satisfactory, die Regeln des Anno-Koops, belastbare Zahlen zur Langzeitmotivation. Abschnitt 15.

## 2. Angaben im Konzept geprüft

| Aussage in [KONZEPT.md](../KONZEPT.md) | Ergebnis |
|---|---|
| Teil 1: Tag mit Nacht dauert knapp 10 Minuten auf Stufe 3 | **Vermutlich falsch.** Rechnerisch 18,2 Minuten auf Stufe 1, 9,1 auf Stufe 2 und 4,6 auf Stufe 3. „Knapp 10“ passt zu Stufe 2 |
| Teil 1: In dieser Zeit vergehen rund 113 Tage | **Stimmt.** Rechnerisch 112 |
| Teil 2: Tag dauert gut eine Stunde auf Stufe 1 | **Stimmt.** Entwickler: etwas über eine Stunde [Q4]. Rechnerisch 72,8 Minuten |
| Teil 2: etwa 20 Minuten auf Stufe 3 | **Stimmt ungefähr.** 18 Minuten bei vierfachem Tempo, 24 bei dreifachem. Die Quellen widersprechen sich, siehe Abschnitt 3 |
| Teil 2: Arbeitsweg rund zwei Spielstunden | **Bestätigt.** Der Modder nennt etwa zwei Stunden, in seiner Teststadt im Schnitt 1 h 40 min [Q5]. Eine Quelle |
| Teil 2: Zwölf Stunden Stau sind auf Stufe 1 etwa 36 Minuten | **Stimmt** rechnerisch |
| Fahrzeuge, die zu lange feststecken, verschwinden | **Stimmt,** von den Entwicklern beider Teile bestätigt [Q3, Q12] |
| Teil 1: Rettungskredit, danach läuft die Stadt im Minus weiter | **Bestätigt** durch Spielerberichte [Q8] |
| Teil 2: Pleite erst seit dem Wirtschafts-Update eine Gefahr | **Halb bestätigt.** Die staatlichen Zuschüsse sind weg, das Spiel ist härter [Q11]. Ob es ein Spielende gibt, wurde nicht gefunden |
| Transport Fever 2: ständiges Leihen fast folgenlos | **Gestützt.** Spieler nennen sehr niedrige Zinsen und gleichbleibende Wartungskosten als Grund [Q16] |
| Niederlagen in Anno 1800 und Tropico 6 | nicht erneut geprüft |

## 3. Zeit

### Was genau passiert

Beide Teile rechnen in festen Schritten. Die Stufen 1, 2 und 3 bedeuten einfache, doppelte und vierfache Zahl von Schritten pro Sekunde. **Autos und Uhr hängen am selben Schritt.** Auf Stufe 3 läuft deshalb beides viermal so schnell wie auf Stufe 1, nicht nur eines davon.

**Grundwerte**

| | Teil 1 | Teil 2 |
|---|---|---|
| Schritte pro Sekunde auf Stufe 1, 2, 3 | 60, 120, 240 [Q1] | Faktor 1, 2, 4 [Q13]. 60 auf Stufe 1 (aus dem Mod-Code, Q5) |
| Ein Tag mit Nacht | 65.536 Schritte [Q1] | 262.144 Schritte [Q5] |
| Eine Kalenderwoche | 4.096 Schritte [Q1]. Eine andere Mod rechnet mit 3.840 [Q6] | ein Tag gilt als ein Monat [Q4] |

**Daraus gerechnet (Ableitung: Schritte ÷ Schritte pro Sekunde)**

| | Teil 1, Stufe 1 | Teil 1, Stufe 3 | Teil 2, Stufe 1 | Teil 2, Stufe 3 |
|---|---|---|---|---|
| Tag mit Nacht dauert | 18,2 min | 4,6 min | 72,8 min | 18,2 min |
| Uhr schneller als echt | 79-fach | 316-fach | 20-fach | 79-fach |
| Ein Kalendertag dauert | 9,8 s | 2,4 s | wie oben, zählt als Monat | wie oben |
| Auto mit „50 km/h“ wirkt wie | rund 108 km/h | rund 430 km/h | 50 km/h | 200 km/h |

- **Gegenprobe Teil 1:** Spieler nennen 10 Sekunden pro Kalendertag auf Stufe 1 und 3 auf Stufe 3 [Q2]. Das passt.
- **Gegenprobe Teil 2:** Die Entwickler nennen „etwas über eine Stunde“ auf Stufe 1, auf der höchsten Stufe ein Drittel davon [Q4]. Mods und Spieler nennen Faktor 4 [Q13]. Beides liegt nah beieinander, der Widerspruch bleibt.
- **Autos in Teil 1:** Tempo 50 entspricht intern dem Wert 8 [Q14], bewegt wird etwa viermal pro Sekunde [Q3]. Bei 8 m je Schritt und 3,75 Schritten pro Sekunde sind das 30 m/s, also 108 km/h. **Annahme:** Der Wert 8 bedeutet 8 Meter. Das ist nicht belegt.
- **Autos in Teil 2:** Dass Fahrzeuge auf Stufe 1 in Echtzeit fahren, sagt nur ein Spieler [Q22]. Eine Quelle.

### Was das für Faktor 30 heißt (Ableitung)

| Fahrzeug | Am Bildschirm | Je Bild bei 60 Bildern pro Sekunde |
|---|---|---|
| Teil 1, Stufe 3, Straße mit Tempo 50 | 120 m/s | 2 m |
| Teil 1, Stufe 3, Straße mit Tempo 100 | 240 m/s | 4 m |
| Teil 2, Stufe 3, Straße mit Tempo 100 | 111 m/s | 1,9 m |
| **PORTSIM, Faktor 30, Hafen-Lkw mit 30 km/h** | **250 m/s** | **4,2 m** |
| PORTSIM, Faktor 15, derselbe Lkw | 125 m/s | 2,1 m |

Ein Sattelzug von 16,5 m rückt also je Bild um etwa ein Viertel seiner Länge vor. Das Auge kann folgen. Faktor 30 liegt am oberen Rand dessen, was Spieler aus Teil 1 kennen, Faktor 15 bequem darin. Schneller als 30 wäre Neuland. Kurze Halte bleiben das Problem: 30 Sekunden Rot sind bei Faktor 30 nur eine Sekunde.

### Was Spieler stört

1. **Die Uhr rennt den Leuten davon.** Fahrten dauern Spielstunden, Berufsverkehr rutscht in die Nacht [Q5, Q22]. Drei Mods bremsen nur die Uhr und lassen den Verkehr, wie er ist:

| Mod | Spiel | Was sie tut |
|---|---|---|
| Realistic Trips [Q5] | Teil 2 | empfiehlt, den Tag 3,5-mal so lang zu machen. Der Abstand sinkt von 20 auf knapp 6 (Ableitung) |
| Longer Days [Q7] | Teil 2 | macht nur das, und warnt vor Nebenwirkungen auf Bauzeit, Wirtschaft und Alterung |
| Real Time [Q6] | Teil 1 | ab Werk Tage 8-mal und Nächte 4-mal so lang (Ableitung aus dem Code), dazu Wochenenden und Stoßzeiten |

2. **Die höchste Stufe wird nicht gehalten.** In großen Städten sinkt das Tempo in beiden Teilen [Q2, Q13]. Ein Spieler maß in Teil 2 bei 600.000 Einwohnern 18 Minuten pro Spielstunde [Q13]. Rechnerisch wären es 3 auf Stufe 1 und 0,8 auf Stufe 3. Eine Quelle, die gewählte Stufe ist unklar.
3. **Zu langsam im Mehrspieler,** siehe Abschnitt 7.

### Das beste Vorbild für zwei Uhren: OpenTTD

OpenTTD kann inzwischen genau das trennen, was das Konzept vorhat. Es ist eine Einstellung beim Spielstart, ab Werk ist sie aus [Q9]:

- Eine **Wirtschaftsuhr** treibt Produktion, Bezahlung, Alterung und Unterhalt der Fahrzeuge. Der Code zählt einzeln auf, was an ihr hängt.
- Eine **Kalenderuhr** bestimmt nur, wann neue Fahrzeuge und Gebäude erscheinen. Wie viele Minuten ein Jahr dauert, ist einstellbar, ab Werk 12. Bei 0 steht der Kalender still.
- Am Fahrtempo ändert das nichts. Umstellen lässt sich die Zählweise nach Spielstart nicht mehr.
- Im Einzelspieler ist das Vorspulen ab Werk auf das 25-Fache begrenzt.

Das belegt, dass „jede Dauer kennt ihre Uhr“ funktioniert. Es zeigt auch die Grenze: Beim Start eines neuen Spiels ist die Wahl einfach, mitten im Spiel lässt OpenTTD sie nicht zu.

### 💬 Vorschlag: Zeit

1. **Synchron beginnen** (Abstand 1), wie im Konzept. In den Vergleichsspielen fand sich kein Argument dagegen. Falls ein Tag zu lang wirkt, höchstens 2 bis 3. Selbst die Mod für Teil 2 bleibt mit ihrer empfohlenen Einstellung darüber.
2. **Startwerte 1, 5, 15, 30 behalten.** 15 als Stufe, auf der man meistens spielt, 30 zum Überbrücken.
3. **Nie heimlich langsamer werden.** Schafft der Rechner die Stufe nicht, zeigt das Spiel „15 statt 30“. Ergebnisse bleiben gleich, nur die Wartezeit wächst.
4. **Den Abstand im fertigen Spiel beim Start festlegen.** Technisch ginge es laut [R05](R05-technik.md) auch mittendrin, aber dann stimmen Preise und Verträge nicht mehr. Für Tests bleibt der Schalter offen.

## 4. Pleite und Geld

| Spiel | Was passiert im Minus? | Spielende? | Was Spieler sagen |
|---|---|---|---|
| Cities: Skylines 1 | Spiel hält an und bietet einen Rettungskredit an [Q8] | nein, laut Spieler auch bei minus 3 Mio. nicht [Q8] | verwundert, dass nichts folgt |
| Cities: Skylines 2 | Vor dem Update lief alles im Minus weiter, Meilensteine brachten Geld [Q11]. Danach keine Zuschüsse mehr | nicht gefunden | vorher viel zu leicht. Danach unterschiedlich |
| OpenTTD | Warnung nach 3 Monaten im Minus, Verkauf der Firma nach 6, Auflösung spätestens nach 9 [Q9] | im Einzelspieler ausdrücklich nein, im Mehrspieler verliert man die Firma | nicht untersucht |
| Transport Fever 2 | Schulden wachsen, Kredit ist billig [Q16] | widersprüchlich. Einer berichtet von Pleite, andere sahen nie ein Ende [Q16] | nach dem Anfang wird Geld unwichtig |
| Transport Fever 3 | Laut einer Kritik ist Pleite nach der ersten Stunde unmöglich [Q18] | nicht gefunden | gespalten: manchen zu leicht, anderen im Spätspiel zu teuer |

**Zwei Fehler, die sich wiederholen**

- **Am Anfang schwer, danach egal.** In beiden Transport-Fever-Teilen und in Cities: Skylines berichten Spieler, dass Geld nach den ersten Stunden keine Rolle mehr spielt [Q16, Q18, Q23].
- **Kosten, die Größe bestrafen.** In Transport Fever 3 steigen die Unterhaltskosten mit der Zeit so, dass ein ausführlicher Spielerbericht ein dichtes Netz für unvernünftig hält [Q19]. Das ist die falsche Antwort auf den ersten Fehler, denn sie bestraft genau das Schöne.

### 💬 Vorschlag: Geld

- **Leons Stufenmodell passt.** Kredit, Rettungskredit mit Auflagen, verkleinerter Neustart. Kein geprüftes Spiel macht den dritten Schritt so, das ist eine eigene Idee und muss getestet werden.
- **Der Rettungskredit braucht spürbare Folgen,** sonst wirkt er wie in Teil 1 belanglos. Etwa: eine Reederei kündigt, ein Kran wird verkauft, neue Flächen sind gesperrt, bis er zurückgezahlt ist.
- **Vorwarnen in Klartext:** „In 6 Tagen ist die Kasse leer, größter Posten: Kran 3 steht 70 % der Zeit.“
- **Spannung über Ansprüche statt über Kosten.** Größere Schiffe wollen kürzere Liegezeiten und Pünktlichkeit. Der Unterhalt wächst mit der Anlage, aber nicht überproportional.
- **Geld bekommt spät im Spiel große Ziele:** Becken ausbaggern, Terminal erneuern, Land aufschütten.

## 5. Fuhrpark

| Spiel | Wie man steuert | Was gut ist | Was lästig ist |
|---|---|---|---|
| OpenTTD [Q9] | Gruppen mit Untergruppen, geteilte Fahrpläne | Fahrzeugtyp für eine Gruppe ersetzen, sofort oder erst bei Alter. Automatische Erneuerung mit Geldreserve. Meldungen bei „findet Weg nicht“ und „macht keinen Gewinn“ | viele Fenster, Einarbeitung |
| Transport Fever 2 | Fahrzeuge gehören zu einer Linie | Linie auf einmal ersetzbar, Wartungsstufe einstellbar [Q17] | Umbauten an Linien sind fummelig [Q20]. Mit hoher Wartung muss man nie ersetzen, Alter ist dann egal [Q16, Q17] |
| Transport Fever 3 | wie Teil 2, weniger Menüs [Q21] | Lkw holen bei manchen Betrieben direkt ab, ohne Station [Q21] | Wartungsdepots stehen irgendwo ohne Anschluss. Ein Spieler hätte lieber Fahrzeuge, die wirklich hinfahren [Q19] |
| Workers & Resources | Verteilbüros und Baubüros schicken eigene Fahrzeuge los [Q24] | Fahrzeuge arbeiten nach Bedarf statt nach fester Linie | Alte Fahrzeuge ersetzen, verschrotten und umsetzen von Hand. Mehrere Themen nur dazu [Q24] |
| Cities: Skylines 1 | Jedes Fahrzeug gehört zu einem Gebäude und hat dadurch ein Zuhause [Q3] | Der Spieler steuert kein einzelnes Fahrzeug | wenig Einfluss, wer wohin fährt |

**Das Muster:** Fahrzeuge an einen **Ort** zu binden funktioniert besser, als sie einzeln zu führen. Lästig werden immer dieselben vier Dinge: einzeln ersetzen, einzeln umsetzen, ein fehlendes Teil suchen, ein stehendes Fahrzeug finden.

### 💬 Vorschlag: Fuhrpark

Der Vorschlag im Konzept (Fahrzeuge je Terminal, Betriebshof als Zuhause) deckt sich mit dem, was in den Vergleichsspielen gut funktioniert. Ergänzen würde ich:

1. **Eine Regel je Fahrzeugart statt Einzelentscheidungen:** „Zugmaschinen: 12 halten, Ersatz nach 8 Jahren, immer das neueste Modell.“ Dazu eine Geldreserve, unter der nichts gekauft wird.
2. **Der Betriebshof ist echt.** Fahrzeuge fahren zur Wartung dorthin. Kein Depot ohne Zufahrt, genau das wird an Transport Fever 3 bemängelt.
3. **Alter muss etwas bedeuten,** sonst ist Wartung nur ein Schieberegler: häufigere Ausfälle, mehr Lärm, sichtbarer Verschleiß.
4. **Meldungen mit Sprung zum Ort:** steht zu lange, findet keinen Weg, wartet auf Werkstatt. Gleiche Meldungen zusammenfassen.
5. **Umsetzen per Verschieben** von einem Terminal zum anderen, das Fahrzeug fährt selbst hin.

Mengen und Reserven je Kran stehen in [R19](R19-fuhrpark.md).

## 6. Fremde Betriebe

| Spiel | Wer entscheidet was? | Folge |
|---|---|---|
| Cities: Skylines, Zonen | Spieler malt die Fläche, das Spiel wählt das Gebäude und stuft es auf [Q25] | lebendig, aber unkontrolliert. Es gibt mehrere Mods, um Gebäude selbst zu setzen [Q26] |
| Cities: Skylines, „historisch“ | Gebäude darf weiter wachsen, behält aber sein Aussehen [Q25] | einfacher Schalter gegen ungewollte Umbauten |
| Cities: Skylines, Industries | Spieler zieht ein Gebiet und setzt die Betriebe darin selbst. Das Gebiet steigt durch Produktion und Personal auf [Q27] | viel Gestaltung, aber auch alles selbst zu tun |
| OpenTTD | Betriebe gehören niemandem. Ihre Menge ändert sich zufällig, bei gutem Abtransport eher nach oben: über 80 % abgeholt steigt sie in 5 von 6 Fällen, bis 60 % nur in 1 von 3 [Q9] | Der Spieler beeinflusst Wachstum durch gute Arbeit, ohne den Betrieb zu bauen |

### 💬 Vorschlag: Fremde Betriebe

Leons entschiedene Mischform (Spieler setzt Grundstück und Dock, der Betrieb ergänzt den Rest und meldet Wünsche) liegt zwischen Zone und Industries. Beides zusammen gibt es in den geprüften Spielen nicht. Was ich übernehmen würde:

- **Wachstum durch gute Bedienung** wie in OpenTTD: Wird die Ware eines Kieswerks pünktlich abgeholt, will es wachsen.
- **Schalter „Aussehen behalten“** je Grundstück.
- **Vorschau vor dem Ja:** Hallen und Krane des Betriebs erscheinen als Umriss, der Spieler kann „andere Anordnung“ wählen oder einzelne Teile verschieben.

## 7. Mehrspieler

| Spiel | Spieler | Wessen Hafen, wessen Geld? | Tempo und Pause | Bekannte Probleme |
|---|---|---|---|---|
| Anno 1800 | bis 4 [Q10] | Im Koop führen 2 bis 4 Spieler gemeinsam eine Zivilisation (Spieler [Q28]). Kam erst nach dem Start [Q10] | **kein Vorspulen**, weil es jeden Rechner stark belastet. Pause geht [Q10] | Auseinanderlaufen der Spielstände, auch Jahre nach Erscheinen [Q29] |
| OpenTTD | ab Werk 25 Verbindungen und 15 Firmen, höchstens 255 Verbindungen [Q9] | mehrere Spieler können eine Firma teilen | **kein Vorspulen im Netz** [Q15] | Abweichungen fallen erst spät auf, einmal nach 20 Spieljahren [Q9] |
| Factorio | ab Werk unbegrenzt [Q30] | gemeinsame Fabrik | Pause ab Werk nur für Verwalter [Q30] | nicht untersucht |
| Planet Coaster 2 | bis 5 Mitglieder je Park [Q31] | ein Park | **nur einer zugleich im Park** [Q31] | deutliche Enttäuschung, Spieler sprechen von falschem Koop [Q31] |
| Mod PC2Coop für Planet Coaster 2 | bis 8 zugleich [Q32] | alle bauen, alle dürfen abreißen | Pause und Tempo folgen dem Gastgeber | nach eigener Angabe noch nicht mit vielen echten Rechnern getestet |
| Mehrspieler-Mods für Cities: Skylines und Transport Fever | nicht untersucht | | | |

**Warum Vorspulen und Mehrspieler sich beißen:** Bei Anno und OpenTTD rechnet jeder PC die ganze Welt selbst, übertragen werden nur Befehle [Q9, Q10]. Das spart Daten, aber dann bestimmt der langsamste Rechner das Tempo (Ableitung). PORTSIM will Faktor 30 und Koop zugleich. Kein geprüftes Spiel macht das vor.

**Was die Koop-Mod gut löst [Q32]:** Man sieht, wo die anderen stehen, wohin sie schauen und was sie gerade platzieren wollen. Das ist Leons „Hologramm“. Was jemand bearbeitet, ist für andere gesperrt. Rückgängig macht nur den eigenen letzten Schritt. Eine Taste markiert eine Stelle für alle. Sie zeigt auch, dass Spieler sich genau das nachbauen, wenn das Spiel es nicht hat.

### 💬 Vorschlag: Mehrspieler

1. **Alle dürfen alles,** wie entschieden. Dazu Sicherungspunkte und ein Verlauf „wer hat was getan“, weil auch Abreißen erlaubt ist.
2. **Eine Tempostufe für alle.** Jeder darf langsamer stellen oder pausieren. Schneller geht nur, wenn niemand widerspricht. Das Spiel nimmt höchstens die Stufe, die der langsamste Rechner schafft, und sagt es.
3. **Bauvorschau, Sperre beim Bearbeiten, eigenes Rückgängig und Markieren** gehören zum Fundament, nicht zur Kür.
4. **Abweichungen selbst heilen.** Anno bietet eine Reparatur auf Knopfdruck [Q10], die Mod lädt nur das abweichende Objekt nach [Q32].
5. **Früh messen:** Schaffen vier bis acht normale Rechner Faktor 30 im Gleichschritt? [R05](R05-technik.md) empfiehlt dieses Verfahren und nennt passende Tests. Reicht es nicht, bekommt der Koop eine niedrigere Höchststufe.

## 8. Verkehr

**Warum er beliebt ist:** Laut den Entwicklern ist Verkehr für die meisten das Schwerste am Spiel, und viele haben über Stunden Freude daran, ihn zu verbessern [Q3]. Man sieht das Problem, baut um und sieht das Ergebnis. Das ist dieselbe Schleife wie in PORTSIM. Eine Ansicht färbt überlastete Straßen rot, damit man die Stelle findet [Q3].

**Was nervt**

| Klage | Hintergrund | Für PORTSIM |
|---|---|---|
| Autos verschwinden im Stau | Absicht. Neulinge fanden sonst die Ursache nicht, weil alles rot war [Q3]. Auch in Teil 2 als Schutz gedacht [Q12] | geht nicht, jede Ladung muss ankommen |
| Das nimmt die Herausforderung | Für Teil 1 gibt es Mods zum Abschalten, manche Spieler wollen genau das [Q3, Q12] | Vorteil: PORTSIM ist von Haus aus ehrlich |
| Alle stehen auf einer Spur | In Teil 1 wählen Autos früh die Spur für die nächste Abbiegung. Viele halten es für einen Fehler [Q3] | mehrere Spuren nutzen und zeigen, warum gewartet wird |
| In Teil 2 wechseln Autos zu spät und quer | Autos nutzen dort mehr Spuren [Q12], Spieler berichten dafür von unsinnigen Manövern [Q33] | lieber wenige, nachvollziehbare Regeln |

### 💬 Vorschlag: Schutz gegen den völligen Stillstand

Ein Hafen kann sich verkeilen: Kreuzung voll, niemand kann vor. Ohne Verschwinden braucht es andere Auswege. [R05](R05-technik.md) schlägt drei technische Stufen vor (Kreuzung freihalten, Ringe erkennen und auflösen, melden). Aus Sicht des Spielers ergänzt, der Reihe nach:

1. **Kreuzungen freihalten.** Wer nicht ganz hinüberkommt, fährt nicht hinein.
2. **Am Tor bremsen.** Ist der Hafen voll, warten Lkw draußen. Der Stau steht dann dort, wo man ihn sieht.
3. **Neue Wege suchen,** wenn ein Fahrzeug lange steht.
4. **Meldung mit Ursache:** das vorderste Fahrzeug zeigen, nicht die ganze rote Schlange.
5. **Letzter Ausweg:** Ein Dienstfahrzeug räumt sichtbar und gegen Geld. Das Fahrzeug fährt auf eine Freifläche, die Ladung bleibt erhalten.

## 9. Langzeitmotivation

Belastbare Zahlen wurden nicht gefunden, nur Spielerstimmen. Die Einteilung nach Stunden ist deshalb eine grobe Einordnung.

| Zeit | Was Spieler berichten |
|---|---|
| bis etwa 20 Stunden | Freischalten, Lernen, erste Stadt. Einige beginnen immer wieder neu, weil ihnen die alte nicht gefällt, manche noch nach über 1.000 Stunden [Q34] |
| 70 bis 100 Stunden | Hier kippt es. Geld ist kein Thema mehr, Ziele fehlen [Q23, Q34]. Auch bei Factorio gibt es diese Klage [Q34] |
| darüber | Schön bauen, neue Karte, Mods, eigene Regeln. In Anno trägt die nächste Bevölkerungsstufe, in Factorio nach Monaten Pause ein neuer Anlauf [Q34] |

- **Wer bleibt, hat eigene Ziele.** Ein Spieler sagt sinngemäß, dass solche Spiele mehr von einem verlangen und langweilig werden, sobald die Ideen ausgehen [Q34].
- **Das Spätspiel kippt leicht in eine einzige Aufgabe.** In Cities: Skylines wird es für manche zur reinen Verkehrsverwaltung [Q34].

### 💬 Vorschlag: Langzeit

- **Neue Hafenarten als neue Rätsel,** nicht nur größere Zahlen. Das ist der größte Vorteil gegenüber den Vergleichsspielen: Tanklager und Kreuzfahrt spielen sich verschieden.
- **Erneuern statt nur erweitern.** Leons Verlauf „neues Terminal, dann die alten renovieren“ gibt der eigenen Vergangenheit einen Sinn.
- **Alte Häfen nie wegwerfen müssen.** Umbauen muss so leicht sein, dass niemand deshalb neu beginnt.
- **Persönliche Aufgaben anbieten:** Reedereien mit besonderen Wünschen, Bewährungsproben, Szenarien aus dem Workshop.

## 10. Bauen und Deko

- **Schönbauer sind eine große Gruppe.** Im Steam-Workshop von Teil 1 lagen um 2022 rund 56.500 Gebäude, 24.800 Fahrzeuge und 23.500 Dekoobjekte, dagegen nur 2.700 Mods [Q35]. Ob echte Häfen darunter sind, wurde nicht untersucht.
- **Häufig empfohlen werden Mods, die fehlende Werkzeuge nachliefern** [Q26, Q36]:

| Werkzeug | Was es kann |
|---|---|
| Move It | alles auswählen, verschieben, drehen, anheben, kopieren, ausrichten. Über 26.000 Bewertungen [Q37]. Fertige Entwürfe lassen sich weitergeben |
| Anarchy | Bauverbote abschalten: auf der Straße, im Wasser, ineinander |
| Line Tool | Objekte entlang einer Linie oder Kurve verteilen |
| Landscaping Tools | Pinsel für Gelände und Bäume |
| Intersection Marking Tool | eigene Straßenmarkierungen |
| Find It | Objekte suchen |

- **Umbauen fertiger Anlagen ist ein häufiger Ärger.** In Transport Fever 3 müssen Hafenanlagen für manche Änderung neu gebaut und Routen neu gesetzt werden [Q21].

### 💬 Vorschlag: Bauen

Diese sechs Werkzeuge gehören ins Grundspiel. Reihenfolge nach Nutzen:

1. Verschieben und Kopieren von allem, auch ganzer Bereiche
2. Einrasten und Kollision abschaltbar. Was die Simulation braucht, bleibt geschützt: Kai, Gleis, Fahrweg
3. Verteilen entlang einer Linie, dazu ein Pinsel mit Zufall in Drehung und Größe
4. Eigene Markierungen auf Böden, im Hafen besonders reizvoll
5. Suche mit Favoriten
6. Baupläne speichern und teilen

Laufende Aufträge müssen einen Umbau überstehen: Wird ein Kran verschoben, sucht sich die Ladung einen neuen Weg.

## 11. Einstieg

| Spiel | Was Spieler sagen | Lehre |
|---|---|---|
| Transport Fever 2 | Kampagne dient als Anleitung. Die Fachpresse lobt sie [Q20], Spieler nennen sie lang, mit unnötigen Nebenzielen. Hinweise fehlen in der Oberfläche [Q38] | nicht stundenlang führen, Erklärung gehört an jedes Fenster |
| Transport Fever 2 | Einer suchte über eine Stunde, warum Ware nicht abgeholt wird [Q38] | Das Spiel muss sagen, **warum** etwas nicht läuft |
| Factorio | Ein neues Tutorial kam schlechter an als das alte. Es wollte zugleich Kampagne sein und nutzte Dinge, die es im Spiel nicht gibt [Q39] | nur echte Spielteile verwenden |
| Workers & Resources | sehr steile Lernkurve, frühe Kritik an fehlenden Anleitungen. Ganze Bereiche lassen sich abschalten [Q24, Q40] | Tiefe in Schaltern anbieten |

### 💬 Vorschlag: Einstieg

- **Der alte Tutorial-Hafen passt gut:** Er läuft schon, man sieht erst, wie es geht, und repariert dann ein echtes Problem.
- **Kurz:** drei bis fünf Aufgaben von je wenigen Minuten, jederzeit abbrechbar. Danach geht derselbe Hafen frei weiter.
- **Klick auf alles, was steht:** „Wartet auf Zugmaschine“, „Lagerzone voll“, „kein Weg zum Gleis“. Das ersetzt das halbe Tutorial.

## 12. Wetter und Katastrophen

| Was | Wie Spieler reagieren |
|---|---|
| Zufällige Katastrophen in Cities: Skylines | sind abschaltbar. Manche schalten sie dauerhaft aus, andere empfinden das als Schummeln [Q41] |
| Explosionen und Unfälle in Anno 1800 | Einer vermisst das Abschalten aus früheren Teilen und findet sie mühsam. Ein anderer akzeptiert sie, weil gute Planung sie verhindert [Q42] |
| Wetter in Cities: Skylines 2 | verändert Verhalten und Energiebedarf, zerstört aber nichts direkt [Q4]. Trockenheit erhöht die Waldbrandgefahr |
| Tag, Nacht und Wetter in Transport Fever 3 | laut einem Test kaum Einfluss auf den Betrieb, aber die Welt wirkt lebendiger [Q43] |

**Das Muster:** Ereignisse kommen gut an, wenn man sie kommen sieht, etwas dagegen tun kann und nichts Schönes verliert.

### 💬 Vorschlag: Wetter

- **Wetter verlangsamt, es zerstört nicht.** Wind stoppt hohe Krane, Regen das Getreide, Nebel den Lotsen.
- **Vorhersage im Liegeplan,** damit man umplanen kann. Der Sturm in der Demo nervte vermutlich, weil er nur Zeit kostete und keine Entscheidung bot.
- **Drei Schalter:** Wetter nur sichtbar, mit Einfluss, mit seltenen schweren Ereignissen. Bebautes geht nur in der letzten Stufe kaputt.

## 13. Die direkten Nachbarn

| Spiel | Stand | Was man weiß |
|---|---|---|
| Transport Fever 3 | erschienen am 29.09.2026, Metascore 84 nach den ersten rund zehn Tests [Q18] | Lieferzeit zählt jetzt, Fahrzeuge altern. Spieler urteilen laut Bericht rund 14 Punkte schlechter als die Presse, häufigste Klage ist die Leistung [Q18] |
| Portscape | nicht erschienen, „Coming soon“ [Q44] | Steam-Seite seit Oktober 2026. Hafen von oben planen oder Krane, Stapler und Zugmaschinen selbst fahren |
| Port Control | nicht erschienen, geplant für 2027 [Q44] | Schwerpunkt Automatisierung, Schiffe können nicht anhalten |

- Zu Zeit, Pleite oder Mehrspieler der beiden Hafenspiele wurde nichts gefunden. Portscape ist als Einzelspieler gekennzeichnet [Q44].
- **💬 Vorschlag:** Transport Fever 3 selbst ein paar Stunden spielen, vor allem Häfen und das Spätspiel. Es ist der beste Test dafür, was PORTSIM besser machen muss.

## 14. Fürs Spiel

### 💬 Empfehlungen auf einen Blick

| Thema | Empfehlung | Sicherheit |
|---|---|---|
| Uhr und Betrieb | synchron beginnen, später höchstens Abstand 2 bis 3 | hoch |
| Tempostufen | 1, 5, 15, 30 als Startwerte, tatsächliches Tempo anzeigen | mittel, Test nötig |
| Pleite | Stufenmodell mit spürbaren Auflagen | mittel, dritter Schritt ohne Vorbild |
| Geld im Spätspiel | höhere Ansprüche statt steigender Kosten | mittel |
| Fuhrpark | Regel je Fahrzeugart, echter Betriebshof, Meldungen mit Sprung | hoch |
| Fremde Betriebe | wachsen durch gute Bedienung, fragen vor dem Umbau | mittel |
| Mehrspieler | Vorschau, Sperre, eigenes Rückgängig von Anfang an. Vorspulen zuerst technisch klären | hoch, dass es ein Risiko ist |
| Verkehr | niemand verschwindet, dafür fünf Stufen gegen Stillstand | hoch |
| Langzeit | neue Hafenarten als neue Rätsel, Erneuern alter Teile | mittel |
| Bauen | sechs Werkzeuge ins Grundspiel | hoch |
| Einstieg | kurz, im laufenden Hafen, jedes Warten erklärt sich selbst | hoch |
| Wetter | verlangsamt, mit Vorhersage und Schaltern | hoch |

### Härtefälle für das Fundament

- Alle Fahrzeuge einer Kreuzung blockieren sich gegenseitig, und keines darf verschwinden.
- Der Rechner schafft Faktor 30 nicht. Das Ergebnis muss trotzdem dasselbe sein.
- Von vier Mitspielern ist ein Rechner zu langsam.
- Zwei Spieler bearbeiten denselben Kran, einer reißt ihn ab.
- Ein Spieler macht seinen Schritt rückgängig, auf den ein anderer schon aufgebaut hat.
- Ein Kran wird verschoben, während er einen Container hält.
- Der Betriebshof wird abgerissen, während Fahrzeuge unterwegs sind.
- Ein fremder Betrieb will wachsen, das Nachbargrundstück ist inzwischen bebaut.

### Entscheidungen für Leon

1. Nimmt das Spiel im Koop die Stufe, die der langsamste Rechner schafft?
2. Darf ein Räumfahrzeug als letzter Ausweg einen festen Stau auflösen?
3. Soll Alter bei Fahrzeugen echte Ausfälle bringen oder nur Kosten?

## 15. Nicht gefunden, unsicher, Gegenprobe

### Für einen zweiten Durchgang

Das Webkontingent (20 Aufrufe) ist verbraucht. Es fehlt, nach Wichtigkeit:

1. **Anno 1800, Koop genau:** gemeinsames Geld, wer darf was, sieht man die Vorschau der anderen? Auch die Tempostufen im Einzelspieler.
2. **Transport Fever 3:** Zeitmodell, Häfen, Fuhrpark und Unterhalt aus erster Hand statt aus Auszügen.
3. **Tropico 6 und Anno 1800:** Regeln für Schulden und Niederlage.
4. **Satisfactory, Factorio, Planet Zoo:** Mehrspieler, Baupläne, Zeit. Planet Zoo fehlt ganz.
5. **Cities: Skylines 2:** Gibt es seit dem Update ein Spielende? Fahren Autos auf Stufe 1 wirklich in Echtzeit?
6. **Mehrspieler-Mods für Cities: Skylines und Transport Fever:** Wie gehen sie mit der Tempostufe um?
7. **Langzeit:** Spielzeiten oder Erfolgsquoten auf Steam als Zahlen statt Stimmen.

Nichts davon hält das Fundament auf. Punkt 1 und 6 helfen beim Koop. Bauwerkzeuge und Oberfläche vertieft R20.

### Unsicher

- **Autotempo in Teil 1 (108 km/h)** hängt an der Annahme, dass der interne Wert Meter meint. **Leicht nachzumessen:** Ein Auto auf einer Straße mit Tempo 50 müsste auf Stufe 1 für zehn Felder (80 m) rund 2,7 Sekunden brauchen. Wären es knapp 6, führe es in Echtzeit, und der Vergleich mit Faktor 30 wäre zu günstig.
- **Schrittzahlen von Teil 1** stammen von Moddern. Der Entwickler einer zweiten Mod rechnet mit Zweierpotenzen, deren nächste Stufe genau 65.536 ist [Q6]. Das stützt die Zahl, beweist sie nicht.
- **Spielerstimmen** sind Einzelmeinungen und teils viele Jahre alt. Wer zufrieden ist, schreibt seltener.
- **Auszug** heißt in der Quellenliste: nur der Textausschnitt der Suche wurde gelesen.

### Gegenprobe

| Nr. | Zahl | Wie geprüft | Ergebnis |
|---|---|---|---|
| 1 | Teil 2: 262.144 Schritte pro Tag | Quelltext erneut geöffnet, dazu Aussage der Entwickler „etwas über eine Stunde“ | stimmt |
| 2 | Teil 1: 65.536 Schritte pro Tag mit Nacht | zwei Seiten desselben Modders, Rechenschema einer zweiten Mod | gestützt, eine echte Quelle |
| 3 | Teil 1: 10 und 3 Sekunden pro Kalendertag | gegen die Schrittzahlen gerechnet (9,8 und 2,4) | passt ungefähr |
| 4 | Teil 1: Tempo 50 entspricht intern 8 | Quelltext erneut geöffnet | stimmt |
| 5 | Teil 1: Autos etwa viermal pro Sekunde berechnet | Artikel der Entwickler gelesen | stimmt, eine Quelle |
| 6 | Mod für Teil 2 empfiehlt Faktor 3,5 | Quelltext erneut geöffnet | stimmt |
| 7 | OpenTTD: Vorspulen 25-fach, nicht im Netz | Quelltext erneut geöffnet | stimmt |
| 8 | OpenTTD: 3, 6 und 9 Monate, kein Spielende im Einzelspieler | Quelltext erneut geöffnet | stimmt |
| 9 | Anno 1800: 4 Spieler, kein Vorspulen | Entwicklerblog gelesen, dazu Spielerthema | stimmt, Stand 2019 |
| 10 | Transport Fever 3: 29.09.2026, Metascore 84 | nicht erneut geöffnet, Datum in zwei Quellen | Datum stimmt, Wertung eine Quelle |

## 16. Quellen

Alle abgerufen am 2026-12-27. „Quelltext“ heißt: Datei direkt gelesen.

| Nr. | Quelle | Herausgeber, Jahr | Gelesen |
|---|---|---|---|
| Q1 | [Simulation Speed Benchmark](https://steamcommunity.com/sharedfiles/filedetails/?id=908700552), [Kopie](https://www.citiesmods.com/simulation-speed-benchmark/) | Modder im Steam-Workshop, um 2017 | Auszug |
| Q2 | [Simulation speed](https://steamcommunity.com/app/255710/discussions/0/1635291505022668351/), [Specs](https://steamcommunity.com/app/255710/discussions/0/3193618786005124144/), [Time Speed](https://steamcommunity.com/app/255710/discussions/0/3342162929522132706/) | Spieler, Steam-Forum | Auszug |
| Q3 | [Traffic systems in Cities: Skylines](https://www.gamedeveloper.com/design/game-design-deep-dive-traffic-systems-in-i-cities-skylines-i-) | Colossal Order bei Game Developer, 2015 | Artikel |
| Q4 | [Entwicklertagebuch 8: Climate & Seasons](https://forum.paradoxplaza.com/forum/developer-diary/development-diary-8-climate-seasons.1593180/) | Colossal Order, 2023 | Beitrag, Kommentare nicht vollständig |
| Q5 | [Realistic Trips, Quelltext](https://github.com/ruzbeh0/Time2Work), [Modseite](https://mods.paradoxplaza.com/mods/77171/Windows) | Modder ruzbeh0, laufend | Quelltext |
| Q6 | [Real Time, Quelltext](https://github.com/dymanoid/RealTime) | Modder dymanoid, ab 2018 | Quelltext |
| Q7 | [Longer Days](https://mods.paradoxplaza.com/mods/129485/Windows) | Modder, um 2025 | Auszug |
| Q8 | [Is it possible for city to go bankrupt?](https://steamcommunity.com/app/255710/discussions/0/611701360842006270) | Spieler, 2015 | Auszug |
| Q9 | OpenTTD: [Wirtschaft](https://github.com/OpenTTD/OpenTTD/blob/master/src/economy.cpp), [Wirtschaftsuhr](https://github.com/OpenTTD/OpenTTD/blob/master/src/timer/timer_game_economy.h), [Betriebe](https://github.com/OpenTTD/OpenTTD/blob/master/src/industry_cmd.cpp), [Texte der Einstellungen](https://github.com/OpenTTD/OpenTTD/blob/master/src/lang/english.txt), [Netzwerk](https://github.com/OpenTTD/OpenTTD/blob/master/src/table/settings/network_settings.ini), [Desync](https://github.com/OpenTTD/OpenTTD/blob/master/docs/desync.md) | OpenTTD-Team, laufend | Quelltext |
| Q10 | [DevBlog: Multiplayer](https://www.anno-union.com/together-one-is-less-alone/) | Ubisoft, Februar 2019, vor Erscheinen | Artikel |
| Q11 | [Economy 2.0, Teil 1](https://www.paradoxinteractive.com/games/cities-skylines-ii/news/dev-diary-economy-part-one), [Patch 1.1.5f1](https://store.steampowered.com/news/app/949230/view/4188991035537036941?l=german), [Spieler vor dem Update](https://steamcommunity.com/app/949230/discussions/0/3937895062994312622/) | Paradox 2024, Spieler 2023 | Auszug |
| Q12 | [Entwicklertagebuch 2: Traffic AI](https://forum.paradoxplaza.com/forum/developer-diary/development-diary-2-traffic-ai.1591141/page-8), [Spieler zum Verschwinden](https://steamcommunity.com/app/949230/discussions/0/4202490864588207571) | Colossal Order 2023, Spieler | Auszug |
| Q13 | [AdvancedSimulationSpeed](https://mods.paradoxplaza.com/mods/79794/Windows), [Test der Stufen](https://steamcommunity.com/app/949230/discussions/0/3937895062995981940/), [How to speed up simulation?](https://steamcommunity.com/app/949230/discussions/0/4041481833163552062) | Modder und Spieler, 2023 und später | Auszug |
| Q14 | [Traffic Manager: President Edition, Quelltext](https://github.com/CitiesSkylinesMods/TMPE/blob/master/TLM/TMPE.API/Traffic/ApiConstants.cs) | Mod-Team, laufend | Quelltext |
| Q15 | OpenTTD: [Vorspulen](https://github.com/OpenTTD/OpenTTD/blob/master/src/table/settings/gui_settings.ini) | OpenTTD-Team, laufend | Quelltext |
| Q16 | [Too easy?](https://steamcommunity.com/app/1066780/discussions/0/2639606103284471050/), [Rising maintenance costs](https://steamcommunity.com/app/1066780/discussions/0/2639605437879810228/), [Unable to make a profit](https://steamcommunity.com/app/1066780/discussions/0/2639605659787566061/?ctp=2), [Missing an incentive](https://steamcommunity.com/app/1066780/discussions/0/2639605226296940208/) | Spieler, 2019 und 2020 | Auszug |
| Q17 | [Auto replace vehicles](https://steamcommunity.com/app/1066780/discussions/0/3963662566183529904/) | Spieler, 2019 | Auszug |
| Q18 | [Bericht zu den Tests](https://gamefo.cz/en/2026/10/04/transport-fever-3-reviews-are-in-critics-applaud-players-keep-an-eye-on-the-frame-counter/), [Metacritic](https://www.metacritic.com/game/transport-fever-3/), [Wikipedia](https://en.wikipedia.org/wiki/Transport_Fever_3) | Fachpresse, Sammelseite, 2026 | Auszug |
| Q19 | [Late-Game Economy](https://steamcommunity.com/app/3493540/discussions/0/706660083369627841/), [Steam-Rezensionen](https://steamcommunity.com/app/3493540/reviews/?browsefilter=toprated) | Spieler, Oktober 2026 | Auszug |
| Q20 | [Transport Fever 2 review](https://www.pcgamer.com/transport-fever-2-review/) | PC Gamer, 2019 | Auszug |
| Q21 | [Transport Fever 3 Review](https://gazettely.com/2026/09/games/transport-fever-3-review/) | Gazettely, 2026 | Auszug |
| Q22 | [Traffic reduction](https://forum.paradoxplaza.com/forum/threads/traffic-reduction.1732785/), [Time2Work Mod](https://forum.paradoxplaza.com/forum/threads/time2work-mod.1655887/) | Spieler und Modder, Paradox-Forum | Auszug |
| Q23 | [End game goals?](https://steamcommunity.com/app/255710/discussions/0/350532795325422848) | Spieler | Auszug |
| Q24 | Workers & Resources: [Production & replacement](https://steamcommunity.com/app/784150/discussions/0/734782866781856068/), [Upgrading](https://steamcommunity.com/app/784150/discussions/0/3727323242807800163/), [Managing is tedious](https://steamcommunity.com/app/784150/discussions/0/3824160540170063790), [Efficient management](https://steamcommunity.com/app/784150/discussions/0/6547745806690609735/), [Erfahrungsbericht](https://maxutmost.com/oh-crap-i-finally-learned-how-to-play-workers-resources-soviet-republic/) | Spieler, 2022 bis 2026, Blog | Auszug |
| Q25 | [Zoning](https://skylines.paradoxwikis.com/Zoning) | Offizielles Wiki, von Spielern gepflegt | Auszug |
| Q26 | [Plop the Growables](https://mods.paradoxplaza.com/mods/75826/Windows), [RICO](https://steamcommunity.com/app/255710/discussions/0/2296220207942678852/?ctp=1) | Modder, Spieler | Auszug |
| Q27 | [Industries](https://skylines.paradoxwikis.com/Industries) | Offizielles Wiki | Auszug |
| Q28 | [Anno 1800, Koop](https://steamcommunity.com/app/916440/discussions/0/3712685279016542165) | Spieler | Auszug |
| Q29 | [Multiplayer not working](https://steamcommunity.com/app/916440/discussions/1/6039921111958081929), [Desync LR40](https://steamcommunity.com/app/916440/discussions/1/3712685279020824243/?ctp=2) | Spieler | Auszug |
| Q30 | [Factorio, Beispiel der Servereinstellungen](https://github.com/wube/factorio-data/blob/master/server-settings.example.json) | Wube, laufend | Quelltext |
| Q31 | [Is it multiplayer?](https://www.destructoid.com/is-planet-coaster-2-multiplayer/), [Collaborative build guide](https://www.thegamer.com/planet-coaster-2-collaborative-build-guide/), [Spieler zum Koop](https://steamcommunity.com/app/2688950/discussions/0/4408544110650781368) | Fachpresse 2024, Spieler | Auszug |
| Q32 | [PC2Coop](https://github.com/istmirRegal/pc2coop), [Nexus-Seite](https://www.nexusmods.com/planetcoaster2/mods/72) | Modder, Dezember 2026. Eigene Angaben | Projektseite, Nexus als Auszug |
| Q33 | [Traffic AI](https://steamcommunity.com/app/949230/discussions/0/3951406749575538437), [Path finding](https://steamcommunity.com/app/949230/discussions/0/4406291330030559509) | Spieler | Auszug |
| Q34 | [Long time motivation](https://steamcommunity.com/app/255710/discussions/0/517142892070622021/), [Starting over](https://steamcommunity.com/app/255710/discussions/0/1290691308591630514), [Traffic manager](https://steamcommunity.com/app/255710/discussions/0/3819655463298123212), [Factorio nach 100 Stunden](https://forums.factorio.com/viewtopic.php?t=51671), [Anno nach 30 Stunden](https://steamcommunity.com/app/916440/discussions/0/3712685279021764941) | Spieler, 2015 bis 2023 | Auszug |
| Q35 | [Workshop von Cities: Skylines](https://steamcommunity.com/app/255710/workshop/) | Steam, Stand der Kopie um 2022 | Auszug |
| Q36 | [Recommended Mods Guide](https://steamcommunity.com/sharedfiles/filedetails/?id=3644875577), [Must Have Mods, Detailing](https://steamcommunity.com/sharedfiles/filedetails/?id=822898176), [Übersicht](https://discovermods.com/cities-skylines/) | Spieler, Sammelseite | Auszug |
| Q37 | [Move It](https://steamcommunity.com/sharedfiles/filedetails/1619685021) | Modder Quboid | Auszug |
| Q38 | [Tutorials](https://steamcommunity.com/app/1066780/discussions/0/4033602326795661490/), [Campaign](https://steamcommunity.com/app/1066780/discussions/0/4845401032856444791/), [Overclockers](https://forums.overclockers.co.uk/threads/transport-fever-2.18869550/page-3) | Spieler | Auszug |
| Q39 | [Tutorial experience](https://forums.factorio.com/viewtopic.php?t=67217) | Spieler, um 2019 | Auszug |
| Q40 | [Workers & Resources](https://en.wikipedia.org/wiki/Workers_%26_Resources:_Soviet_Republic) | Wikipedia. Schwache Quelle | Auszug |
| Q41 | [Abschalten](https://steamcommunity.com/app/255710/discussions/0/1649919326316335962/), [Tsunami](https://steamcommunity.com/app/255710/discussions/0/1693797713971660367/?l=schinese), [Meinungen](https://steamcommunity.com/app/255710/discussions/0/613958868361600924) | Spieler | Auszug |
| Q42 | [Disable disasters?](https://steamcommunity.com/app/916440/discussions/0/1680315447968001029/) | Spieler, 2019 | Auszug |
| Q43 | [Transport Fever 3 Review](https://player.gg/curators/gamingsanctum/posts/transport-fever-3-review-a-deeper-and-more-demanding-transport-network) | GamingSanctum, 2026 | Auszug |
| Q44 | [Portscape](https://store.steampowered.com/app/5334580/Portscape/), [Entwicklerseite](https://innercorestudios.com/games/portscape/), [Port Control](https://store.steampowered.com/app/2051160/Port_Control/) | Hersteller, Steam, 2026 | Auszug |
