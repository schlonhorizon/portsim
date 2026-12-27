# R17 Zukunftstechnik, Energie, Umwelt

Stand 2026-12-27 · Bearbeitet von Claude · Auftrag: [AUFTRAEGE.md](AUFTRAEGE.md), Regeln: [README](README.md)

Erster Durchgang mit 20 Webabrufen. Der Technikbaum in Abschnitt 6 ist vollständig genug zum Diskutieren. Mehrere Zahlen sind nur im Suchauszug gelesen, was für einen zweiten Durchgang fehlt, steht in Abschnitt 10.

**Lesehilfe**

- `[Q1]` verweist auf die Quellenliste in Abschnitt 11, `[R19]` und so weiter auf die früheren Dokumente. Deren Ergebnisse wurden übernommen und nicht neu recherchiert.
- **Ableitung:** selbst gerechnet, mit Rechenweg.
- **Eine Quelle:** nicht unabhängig bestätigt.
- `💬 Vorschlag:` ist eine Idee fürs Spiel und keine Tatsache.
- `°` heißt: allgemeine Einordnung ohne Beleg.

## 1. Kurzfassung

- **Science-Fiction braucht der Skilltree nicht.** Drohnen, fahrerlose Lkw, Festmachen ohne Leinen und Hochregallager für Container gibt es schon. Der Reiz liegt darin, dass sie auf der Karte sichtbar etwas verändern.
- **Automatisierung macht einen Hafen billiger und dichter, nicht von selbst schneller.** Eine Umfrage von McKinsey ergab 15 bis 35 % weniger Betriebskosten, aber auch 7 bis 15 % weniger Leistung [Q1]. Auch eine Studie des Weltverkehrsforums ITF fand automatische Terminals in der Regel nicht produktiver [Q2, Q3]. Für das Spiel ist das ein Glücksfall: Automatik wird zu einer Entscheidung statt zu einem Pflichtkauf.
- **Zwei Aussagen aus früheren Dokumenten stimmen so nicht:**
  - „Autonome Fahrzeuge brauchen eine abgesperrte Fläche“ gilt für die klassische Bauart. In Felixstowe fahren fahrerlose Lkw im gemischten Verkehr, die Flotte wächst laut Bestellung auf 100 [Q8].
  - „Ein Bediener für mehrere Krane“ gilt im Lager, nicht am Kai. Eine ferngesteuerte Containerbrücke braucht weiter einen eigenen Bediener [Q4, Q5].
- **Der stärkste Fund ist das Hochregallager.** Jeder Container steht in seinem eigenen Fach. Umstapeln entfällt, laut Hersteller passen 3.000 TEU auf einen Hektar [Q6]. Damit löst es genau das Rätsel, das im Konzept als „zentral“ steht. Es gehört deshalb ganz ans Ende.
- **Festmachen ohne Leinen hilft vor allem kleinen Schiffen,** die oft kommen und kurz bleiben. Beim 400-m-Schiff mit eineinhalb Tagen Liegezeit fällt die gesparte Stunde kaum auf (Ableitung).
- **Landstrom scheitert am Netz, nicht am Stecker.** Rotterdam bekommt frühestens Ende 2028 zusätzliche Leistung [Q12]. Ein einziges Windrad der 2,4-MW-Klasse liefert im Schnitt nur ein Achtel dessen, was ein Containerschiff am Kai höchstens zieht (Ableitung).
- **Umwelt wird zum guten Thema, wenn sie Platz braucht.** Staub neben Autos, eine Einfahrt, die zuschlickt, eine Naturfläche als Ausgleich für neues Land, ein Ölfleck, der den Hafen sperrt. Langweilig oder lästig wären Grenzwerte, Punktestände und Genehmigungen.
- **Der Entwurf hat 38 Techniken in neun Gruppen für zusammen 100 Punkte,** verteilt auf die 15 Meilensteine. Jede löst ein Problem, das man vorher selbst gesehen hat, und bringt ein neues mit.
- **400-m-Schiffe hängen an keinem späten Punkt im Baum.** Die Containerbrücke kostet einen Punkt, die Größe der Brücke danach nur Geld.

## 2. Automatik und Fernsteuerung

### 2.1 Was Automatik wirklich bringt

| Frage | Befund | Quelle |
|---|---|---|
| Wie verbreitet? | 53 Terminals sind in Teilen automatisiert, rund 4 % der weltweiten Kapazität. Vollständig automatisch ist laut ITF keins (Stand 2021) | [Q3] |
| Kosten im Betrieb | 15 bis 35 % niedriger, erwartet hatten die Betreiber 25 bis 55 % | [Q1], Umfrage 2017 |
| Leistung | 7 bis 15 % niedriger, erwartet waren 10 bis 35 % mehr | [Q1], Umfrage 2017 |
| Beispiel am Kai | Containerbrücken an vollautomatischen Terminals in den niedrigen 20ern pro Stunde, an vielen gewöhnlichen in den hohen 30ern | [Q1] |
| Ferngesteuerte Brücken in Rotterdam | im Schnitt 25 pro Stunde in den Jahren 2019 bis 2021, kaum eine Woche über 30 | [Q4] |
| Gegenbeispiel | Rekord in Qingdao, ebenfalls automatisch: rund 60 pro Stunde | [R02] |
| Investition | hoch. Damit sie sich lohnt, müssten die Betriebskosten um 25 % sinken, oder die Leistung um 30 % steigen und die Kosten zugleich um 10 % fallen | [Q1], für Neubauten |

**Warum es oft hakt,** nach Gewicht: Es fehlen Fachleute, deren Ausbildung bis zu fünf Jahre dauern kann. Daten passen nicht zusammen. Die Teile des Terminals arbeiten nebeneinanderher. Und man automatisiert alte Abläufe mit allen Sonderfällen, statt sie erst zu vereinfachen [Q1].

**Was daraus folgt (Ableitung):** Automatik tauscht Fahrer gegen Techniker, laufende Kosten gegen Anschaffung und Beweglichkeit gegen Dichte. Der Unterschied zwischen 25 und 60 Bewegungen zeigt, dass nicht das Gerät entscheidet, sondern wie gut alles dahinter zusammenspielt. Das ist die Kernidee von PORTSIM.

**Einschränkung:** Die Umfrage stammt von 2017, mit gut 40 Teilnehmern. Neuere Durchschnittswerte wurden nicht gefunden.

### 2.2 Technik für Technik

| Technik | Stand heute | Löst | Setzt voraus | Bringt an neuem Ärger |
|---|---|---|---|---|
| **Automatisches Blocklager** | seit Jahren im Betrieb, z. B. Altenwerder [R02] | Platzmangel. Am Burchardkai braucht es über die Hälfte weniger Fläche als das Lager mit Portalhubwagen [Q7] | Schienen, Strom, feste Blöcke | lässt sich kaum umbauen, teuer |
| **Autonome Fahrzeuge auf eigener Fläche** | seit Jahren im Betrieb, 95 Stück in Altenwerder [R19] | Fahrer | abgesperrte Fläche, Ladeplätze | niemand darf quer durchfahren |
| **Autonome Lkw im gemischten Verkehr** | in Laem Chabang (Thailand) seit April 2020 mit anfangs sechs Fahrzeugen [Q9]. In Felixstowe dritte Bestellung im Juli 2026, dann 100 [Q8] | Umstieg ohne neues Terminal | Funknetz, Kameras und Laser am Fahrzeug, Wechselstation für Akkus | siehe 2.3 |
| **Fernsteuerung im Lager** | üblich. Der Mensch greift nur noch bei Sonderfällen ein [Q5] | Personal | Leitstand | Sonderfälle stauen sich, wenn zu wenige Leute da sind (Ableitung) |
| **Fernsteuerung am Kai** | einzelne Terminals. In Busan wurden 22 Brücken umgerüstet [Q10] | Arbeit in großer Höhe, Weg in die Kabine | Leitstand, Kameras | je Brücke weiter ein Bediener [Q4, Q5]. Erhofft werden in Fremantle rund 1,6 Bewegungen mehr pro Stunde [Q10] |
| **Hochregallager** | Testanlage in Dubai mit über 63.000 Bewegungen, erste Anlage im Alltag in Busan [Q6] | Umstapeln und Platz | siehe 2.4 | siehe 2.4 |
| **Festmachen ohne Leinen** | über 430 Einheiten eines Herstellers [Q11], seit Januar 2026 auch für ein 366-m-Schiff in Qingdao [Q13] | Zeit bei jedem Anlauf | fest eingebaute Geräte am Kai | siehe 2.5 |
| **Drohnen** | Antwerpen: sechs Stück, 18 Flüge am Tag [Q14] | nicht wissen, was am anderen Ende los ist | Startboxen, Leitstelle | siehe 2.6 |
| **Vorhersage der Abholung** | HHLA nutzt sie an zwei Terminals seit 2020 [Q15] | Umstapeln | Daten aus der Vergangenheit | siehe 2.7 |
| **Autonome Schiffe** | Regelwerk freiwillig seit Juli 2026 [Q16], einzelne kleine Schiffe | Lkw-Fahrten zwischen Terminals | siehe 2.8 | siehe 2.8 |

**Fahrzeugantriebe** (Hybrid, Batterie, Wasserstoff, Laden) stehen in [R19], Abschnitt 3.3. **Zeitfenster für Lkw, automatische Bremsprobe und Lager im Hinterland** stehen in [R13]. **Schiffslift und Dach über dem Dock** in [R10].

### 2.3 Fahrerlose Lkw zwischen anderen Fahrzeugen

- Felixstowe nennt seinen Einsatz den ersten dieser Art in Europa [Q8]. Bestellt sind 100, wie viele davon im Dezember 2026 schon fahren, ist nicht belegt.
- Die Fahrzeuge haben keine Kabine. Ein leerer Akku wird in **fünf bis sechs Minuten** gegen einen vollen getauscht, eine zweite Wechselstation ist mitbestellt [Q8]. Zum Vergleich: In Altenwerder steht ein Fahrzeug 90 Minuten an der Ladestation [R19].
- **Kein Beleg** fand sich dafür, wie viel langsamer oder schneller die gemischte Flotte ist. Alle Angaben stammen vom Hersteller und vom Betreiber.

**Folge für das [Konzept](../KONZEPT.md), Abschnitt 3 („Autonomes Terminal“):** Die Absperrung ist eine Bauart und kein Naturgesetz. `💬 Vorschlag:` zwei Stufen. Zuerst autonom auf eigener Fläche, viel später autonom im gemischten Verkehr.

### 2.4 Hochregallager für Container

Ein Stahlregal mit bis zu elf Ebenen, rund 50 m hoch [Q6]. Zwischen den Regalen fahren Kräne und holen jeden Container direkt heraus. Entwickelt wurde es aus Lagern für Stahlrollen.

| | Wert | Einordnung |
|---|---|---|
| Dichte | rund 3.000 TEU je ha, leere Container in bis zu 16 Ebenen | Betreiber und Hersteller [Q6] |
| Gegenrechnung | Testanlage 230 × 26 m mit 792 Fächern. Sind es 40-Fuß-Fächer, ergibt das **rund 2.650 TEU je ha**, bei 20 Fuß nur die Hälfte | Ableitung. Größe der Fächer nicht belegt |
| Leistung | 19,3 Bewegungen pro Stunde je Übergabetisch zur Wasserseite, 31,8 je Lkw-Kran an der Landseite | [Q6], Ergebnis des Tests |
| Umstapeln | keins | [Q6] |
| Stand | Vertrag mit Busan im März 2023, im Umbau eines Leerlagers. Fachpresse berichtet vom Weg in den Betrieb. Ob es heute voll läuft, ist nicht belegt | [Q6] |

**Platz für 10.000 TEU (Ableitung mit den Werten aus [R02]):**

| Lager | Dichte je ha | Fläche |
|---|---|---|
| Portalhubwagen | 600 | 16,7 ha |
| Reifenportalkran | 1.000 | 10,0 ha |
| Automatisches Blocklager | 1.200 | 8,3 ha |
| Hochregallager | 3.000 | **3,3 ha** |

**Achtung bei „dreifache Kapazität“:** Der Hersteller vergleicht mit 750 TEU je ha beim Reifenportalkran [Q6]. R02 nennt dafür 900 bis 1.100. Gegenüber dem automatischen Blocklager bleibt etwa Faktor 2,5.

### 2.5 Festmachen ohne Leinen

Saugplatten am Kai fahren aus und halten das Schiff an der Bordwand.

- **Tempo:** unter 30 Sekunden statt 20 bis 30 Minuten bei einem 366-m-Schiff [Q13].
- **Aufwand in Qingdao:** 13 Einheiten entlang des Liegeplatzes, zusammen 2.600 kN Haltekraft [Q13].
- **Ersparnis:** geschätzt 200 Stunden je Liegeplatz und Jahr. Es lohnt sich laut Herstellern ab etwa 200 Anläufen im Jahr [Q13]. Das ist rund eine Stunde je Besuch, und zwar für Anlegen und Ablegen zusammen (Ableitung).
- **Grenze:** Die Bordwand muss nahe der Wasserlinie fast flach sein und gut 9 t Sog je Quadratmeter aushalten. Nicht jedes Schiff passt [Q13].

**Was die Stunde wert ist (Ableitung):**

| Schiff | Liegezeit | Anteil einer gesparten Stunde |
|---|---|---|
| Großes Containerschiff | 36 h | knapp 3 % |
| Feeder oder Fähre | 6 h (Annahme) | rund 14 bis 17 % |

Die Technik gehört also an den Fähranleger und den Feederkai. Den größten Moment zum Zuschauen liefert sie trotzdem am großen Schiff.

### 2.6 Drohnen

Antwerpen fliegt seit Mai 2023 mit sechs autonomen Drohnen 18 Runden am Tag über rund 120 km² [Q14]. Aufgaben: Liegeplätze prüfen, Bauwerke ansehen, Öl und treibenden Müll finden, bei Unfällen Bilder liefern. Sie starten aus Boxen und werden aus einer Leitstelle überwacht.

**Warum das mehr als Spielerei ist:** Ölflecken kosten den Hafen Antwerpen jedes Jahr 700.000 bis 1 Mio. €. Wer sie früh sieht, findet eher den Verursacher [Q14b]. **Eine Quelle.**

Lieferdrohnen für Container gibt es nicht°, sie wären bei 30 t auch nicht sinnvoll.

### 2.7 Vorhersagen statt Zufall

Wird ein Container eingelagert, weiß oft niemand, wann er abgeholt wird. Die HHLA schätzt das aus alten Daten und stapelt danach [Q15]. Am Burchardkai vergab das System den Platz vorher zufällig, wenn Angaben fehlten [Q15].

- **Wie viele Bewegungen das spart, nennt die HHLA nicht.**
- **Obergrenze (Ableitung aus [R02]):** Bei zufälligem Zugriff kostet ein fünf hoher Stapel im Schnitt zwei zusätzliche Hübe je Container. Eine perfekte Vorhersage würde sie alle sparen.
- **Neues Problem:** Sie braucht Daten. Ein neues Terminal oder eine neue Reederei hat keine.

Der **digitale Zwilling**, von dem viele Häfen sprechen, ist ein laufend aktuelles Abbild aus Kameras, Sensoren und Drohnen [Q14]. Für den Spieler ist das nichts Neues, er sieht ohnehin alles von oben. Interessant wird erst der Blick nach vorn.

### 2.8 Schiffe ohne Besatzung

- Die Weltschifffahrtsorganisation hat im Mai 2026 ein Regelwerk für autonome und ferngesteuerte **Frachtschiffe** beschlossen. Es gilt seit 1. Juli 2026 freiwillig [Q16]. Eine verpflichtende Fassung soll bis 2030 beschlossen werden und 2032 in Kraft treten [Q16b].
- „Yara Birkeland“ fährt seit 2022 elektrisch, aber unter menschlicher Aufsicht [Q17].
- „Zhi Fei“ in China, 300 TEU, spart nach Angaben der Beteiligten 27.500 $ im Monat und 30 % der Besatzung [Q13].

Große autonome Seeschiffe sind also kein Thema für die Gegenwart. Kleine auf kurzen, festen Strecken schon. **Genau die fehlen in einem großen Hafen:** Container von Terminal zu Terminal fahren heute oft auf der Straße°. Eine kleine Hafenfähre nimmt sie vom Asphalt.

## 3. Energie

### 3.1 Was ein Hafen braucht und was er selbst erzeugt

| | Wert | Quelle |
|---|---|---|
| Ein Windrad am Terminal, 2,4 MW | über 8 GWh im Jahr 2014 | [Q18], Eurogate Hamburg |
| Anteil am Strombedarf des Terminals | geplant 25 bis 50 %, später mit rund 50 % angegeben | [Q18, Q18b] |
| Strombedarf des Terminals | **rund 16 GWh im Jahr** | Ableitung: 8 ÷ 0,5. Bei 25 % wären es 32 |
| Schnitt eines Windrads | 0,9 MW, also 38 % der Nennleistung | Ableitung: 8 GWh ÷ 8.760 h |
| Solardach auf einem Kühlhaus, 7.500 m² | 750.000 kWh im Jahr, knapp ein Drittel des Bedarfs dieses Hauses, Kosten rund 1 Mio. € | [Q19], Rotterdam |
| Großes Solardach, 12 ha | 25 MWp | [Q20], Maasvlakte |
| Alle Hallendächer in Rotterdam | 89 MWp installiert, 130 bis 150 möglich (Stand 2023) | [Q20] |

- **Solar je Hektar Dach (Ableitung):** 1 GWh im Jahr beim älteren Rotterdamer Dach, 2,5 GWh bei einer neuen Anlage in Spanien [Q20b]. **Ein Windrad ersetzt also grob vier bis acht Hektar Dach.**
- **Schönes Detail:** In Zeebrugge trug das Hallendach keine Solarplatten. Deshalb hängen dort knapp 1.900 Stück senkrecht an der Fassade und decken die Hälfte des Bedarfs dieses Terminals [Q21].
- **Strom als Geschäft:** Altenwerder bietet die Batterien seiner Fahrzeuge dem Stromnetz als Reserve an [R19].

### 3.2 Landstrom

Das Schiff schaltet seine Generatoren ab und bekommt Strom vom Kai. Anschlussleistungen und Bauformen in Hamburg stehen in [R10], neu ist hier der Rest.

- **Pflicht:** Ab 2030 müssen Container- und Passagierschiffe über 5.000 BRZ in den betroffenen EU-Häfen grundsätzlich Landstrom oder eine saubere Alternative nutzen. Es gibt Ausnahmen [Q12].
- **Die Schiffe sind noch nicht alle so weit:** Bei Hapag-Lloyd sind rund 35 % der Flotte ausgerüstet [Q22]. In Hamburg bezogen im Juli 2026 zwei namentlich genannte Schiffe der Reederei Landstrom [Q12].
- **Der Engpass ist das Netz.** Rotterdam kann frühestens Ende 2028 mit einem vorläufigen Transformator helfen, dauerhaft ab 2032 [Q12].
- **Geld:** Kiel hat rund 50 Mio. € investiert und kann sieben Schiffe zugleich versorgen [Q12]. In Hamburg wurden für das Vorhaben an den Containerterminals rund 13 Mio. € genannt, die Hälfte vom Bund [Q23]. Rotterdam leiht sich 90 Mio. € für drei Terminals [Q24].
- **Bei kurzen Aufenthalten lohnt es kaum.** Feeder liegen in Hamburg an jedem ihrer drei bis vier Terminals nur ein bis zwei Stunden [Q25].
- **Technischer Haken:** Viele Schiffe brauchen 60 Hertz, das europäische Netz hat 50. Dazwischen stehen Umrichter [Q12].

**Größenordnung (Ableitung):** Ein Containerschiff darf in Hamburg bis 7,5 MVA ziehen [R10]. Rechnet man das als 7,5 MW, wären es acht Windräder der 2,4-MW-Klasse im Schnitt für ein Schiff. In 36 Stunden kämen höchstens 270 MWh zusammen. Der tatsächliche Verbrauch liegt darunter, ein Wert wurde nicht gefunden.

**Wind- und Solarstrom reichen also für die Krane und Fahrzeuge, nicht für die Schiffe.** Dafür braucht der Hafen einen dicken Anschluss von außen.

### 3.3 Neue Kraftstoffe

| Rotterdam 2025 | Menge | |
|---|---|---|
| Alles zusammen | 9,8 Mio. t | [Q26] |
| Flüssiggas LNG | erstmals über 1 Mio. m³ | [Q26] |
| Biomethanol | 11.819 t, im Jahr davor 3.946 | [Q26]. Das sind **0,12 %** (Ableitung) |

- Alternative Kraftstoffe kamen dort im dritten Quartal 2025 auf 13,2 % [Q27]. Das meiste davon sind Mischungen mit Biokraftstoff, der Rest LNG. Beides kommt vom gewohnten Bunkerschiff°.
- **2026 ging der Absatz zurück:** 5,28 Mio. t in neun Monaten, 24,9 % weniger als im Vorjahr [Q28]. Als Grund nennt die Fachpresse eine neue EU-Regel, die das Tanken verteuert.
- **Eine weltweite Regel fehlt weiter.** Der geplante Rahmen wurde im Oktober 2025 vertagt und auch im Dezember 2026 nicht beschlossen. Als erstes Pflichtjahr ist 2030 im Gespräch [Q29].

**Sichtbar anders** ist im Hafen vor allem der Abstand: 30 bis 55 m um beide Schiffe [R10]. Welcher Kraftstoff gewinnt, ist offen. Das Spiel sollte sich nicht festlegen.

## 4. Umwelt

**Vorgabe:** Anwohner sind kein Thema (Leon, 2026-12-27). Umwelt muss also ohne Beschwerden aus der Nachbarschaft funktionieren.

### 4.1 Was in echt passiert

**Ölunfall: „Bow Jubail“, Rotterdam 2018**

- Ein Tanker stieß beim Anlegen gegen einen Steg, ein Treibstofftank riss auf, **217 t Schweröl** liefen aus [Q30]. Als Ursache gilt ein Steuerfehler [Q30b].
- Teile des Hafens waren gesperrt, Dutzende Schiffe betroffen [Q30c]. Sechs Reinigungsschiffe fuhren [Q30d], rund 250 Schwäne kamen in Pflege [Q30e].
- Fast zehn Kilometer Steinböschung wollte der Hafen lieber austauschen als waschen. Den Schaden schätzte er auf rund **90 Mio. $** [Q31].

Der Tanker war leer. Ausgelaufen ist sein eigener Kraftstoff. Jedes Schiff kann also so einen Unfall verursachen.

**Ausgleich für neues Land: Maasvlakte 2**

- Für das neue Hafengelände wurde ein **Meeresschutzgebiet von 25.000 ha** ausgewiesen, zehnmal so groß wie der neue Hafen, mit Ruhezonen für Vögel. Dazu kam eine neue Dünenlandschaft [Q32].
- 750 ha neue Natur- und Erholungsfläche gehörten zum Gesamtpaket [Q32b].
- **Kritik:** Ein Küstenforscher nennt den Ausgleich nach Durchsicht der Berichte eine Attrappe. Im Schutzgebiet habe die Krabbenfischerei auf mehr als das Vierfache zugenommen [Q33].

**Lärm**

- In Deutschland gilt für allgemeine Wohngebiete ein Richtwert von 55 dB(A) am Tag und 40 in der Nacht, in Industriegebieten 70 rund um die Uhr [Q34].
- Die Hamburger Antwort ist Technik: gedämmte Portalhubwagen und eine Automatik, die Container sanft absetzt, damit es nicht dröhnt [Q35].

**Staub:** Übergaben kapseln und absaugen, befeuchten, wenig Fallhöhe [R03]. Staubendes neben Autos, Papier oder Lebensmitteln ist ein Problem im Hafen selbst [R01].

**Baggergut:** In Hamburg waren 2021 nur 3 % der Menge belastet, sie verursachten ein Drittel der Kosten [R12].

### 4.2 Entscheidung oder nur lästig?

| Thema | Ergibt es eine Entscheidung? | 💬 Vorschlag |
|---|---|---|
| **Staub neben empfindlicher Ware** | Ja. Wohin mit der Kohle, wenn nebenan Neuwagen stehen? | **voll.** Reichweite beim Bauen sichtbar, Abhilfe durch Abstand, Halle, Rohrband |
| **Schlick** | Ja, durch die Lage der Becken | **voll,** steht schon in [R12] und im Konzept |
| **Belasteter Schlick** | Einmalig, beim ersten Vertiefen alter Becken | **einfach,** gut für den alten Tutorial-Hafen |
| **Ausgleich für neues Land** | Ja. Selbst Fläche hergeben oder zahlen? | **einfach,** siehe 4.3 |
| **Landstrom** | Ja. Welcher Kai lohnt sich? | **einfach,** als Ausrüstung am Kai |
| **Wind und Sonne** | Wenig, aber schön anzusehen | **einfach,** senkt die Stromrechnung |
| **Ölunfall** | Ja, wenn er eine Ursache hat | **selten,** siehe 4.4 |
| **Lärm** | Nein, ohne Anwohner | **nur hörbar.** Elektrische Geräte klingen anders |
| **Abgase** | Nein | **nur sichtbar.** Rauch am Schornstein, der beim Landstrom aufhört |
| **Grenzwerte, Genehmigungen, Gutachten** | Nein | **weglassen** |
| **CO₂-Konto, Umweltpunkte** | Nein, eine Zahl neben dem Geld | **weglassen** |
| **Strafzahlungen** | Nein, sie kommen aus dem Nichts | **weglassen** |

### 4.3 💬 Vorschlag: Natur als Fläche

Wer im Meer Land aufschüttet, zahlt einen Aufschlag für den Ausgleich. Er steht vorher im Werkzeug, genau wie die Kubikmeter. Weist der Spieler selbst eine **Naturfläche** aus, sinkt der Aufschlag.

- Sie braucht keine beste Lage. Flaches Ufer, ein aufgegebenes Becken oder ein Zwickel zwischen Gleisen reicht.
- Sie wächst zu: erst Sand, dann Schilf, dann Vögel. Für Leons Wunsch, viel zu sehen zu haben, ist das ein billiger Gewinn.
- Leons Regel „kostet Geld, geht aber jederzeit“ bleibt unberührt. Niemand verbietet etwas.
- Das echte Verhältnis von zehn zu eins ist im Spiel unbrauchbar. Startwert: **1 ha Naturfläche deckt 5 ha neues Land** (gesetzt).

### 4.4 💬 Vorschlag: Unfälle mit Ursache

Ein Ölunfall würfelt nicht, er folgt aus dem Betrieb: zu wenige Schlepper, starker Wind, enges Becken. Das Spiel zeigt das Risiko vorher an der Stelle, z. B. „Große Schiffe drehen hier ohne ausreichend Schlepper“.

Dann läuft er sichtbar ab: Der Fleck treibt, Ölsperren werden ausgelegt, das Becken ist gesperrt, bis die Reinigungsboote fertig sind. Drohnen entdecken ihn früher, dann bleibt er kleiner. Wer sauber arbeitet, erlebt das nie. Im Einstieg und im freien Spiel ist es aus.

## 5. Was gehört in den Skilltree?

**Vier Prüffragen (💬 Vorschlag)**

1. Sieht oder hört man den Unterschied auf der Karte?
2. Löst die Technik ein Problem, das der Spieler vorher selbst hatte?
3. Verlangt sie, etwas umzubauen oder abzuwägen?
4. Lässt sich ihre Wirkung in einem Satz ohne Prozentzahl sagen?

Wer an zwei Fragen scheitert, kommt nicht in den Baum.

**Aussortiert**

| Technik | Warum nicht |
|---|---|
| Hybridantrieb als eigener Punkt | spart nur Kraftstoff, sieht genauso aus. Besser als neueres Modell im Kaufmenü. Weicht von [R19] ab |
| Digitaler Zwilling als Überblick | der Spieler sieht den Hafen schon von oben |
| Autonome große Seeschiffe | gibt es nicht, und der Hafen arbeitet daran genauso |
| Ammoniak, Methanol, LNG als drei Punkte | im Hafen derselbe Ablauf mit größerem Abstand, ein Punkt reicht |
| Einzelne Sensoren, Wartungsprognosen, Funknetze | unsichtbar. Stecken als Voraussetzung in anderen Punkten |

## 6. 💬 Vorschlag: der Technikbaum

Alles in diesem Abschnitt ist Vorschlag. Kosten in Punkten: 1, 2, 4 oder 8, wie in Cities: Skylines 2 ([R20]).

**So liest man die Tabellen:** „Löst“ ist das, was der Spieler vorher als Ärger auf der Karte sieht. „Neuer Ärger“ ist das, womit er danach umgehen muss. Hat eine Technik keinen Pfeil, ist sie sofort wählbar, sobald der zugehörige Bereich offen ist.

### A. Kai und Krane (12 Punkte)

| Technik | Punkte | Löst | Neuer Ärger | Grundlage |
|---|---|---|---|---|
| **A1 Containerbrücke** | 1 | Der Mobilkran ist zu langsam und reicht nicht über breite Schiffe | hungrig: Ohne genug Fahrzeuge steht sie. Braucht Schienen am Kai | [R02] |
| **A2 Zwei auf einmal** ← A1 | 1 | viele kleine Container, ein Hub je Stück | unten müssen zwei zugleich Platz haben | [R02] |
| **A3 Zweite Katze** ← A1 | 2 | Kran und Fahrzeug warten aufeinander | die Brücke ist schwerer, höher und teurer | [R02] |
| **A4 Vier TEU je Hub** ← A2, A3 | 4 | Neben ein großes Schiff passt keine weitere Brücke | Das Lager kommt nicht mehr nach, der Stau zieht um | [R02] |
| **A5 Festmachen ohne Leinen** | 2 | Feeder und Fähren verlieren bei jedem Besuch Zeit | fest an einem Kaistück, nicht jedes Schiff passt | 2.5 |
| **A6 Kranleitstand** ← A1 | 2 | Fahrer fehlen genau dort, wo gerade zwei Schiffe liegen. Sie wechseln jetzt per Knopfdruck die Brücke, auch zwischen Terminals | ein Gebäude, an dem alles hängt. Je Brücke bleibt ein Bediener nötig | 2.2 |

A6 ergibt nur Sinn, wenn Schichten im Spiel zählen. Das hängt an R14.

### B. Containerlager (17 Punkte)

| Technik | Punkte | Löst | Neuer Ärger | Grundlage |
|---|---|---|---|---|
| **B1 Reifenportalkran** | 1 | Lager voll, keine Fläche mehr | braucht zusätzlich Zugmaschinen | [R02], [R19] |
| **B2 Schienenportalkran** ← B1 | 2 | Reifenkrane sind langsam und verstopfen beim Umsetzen die Straße | Schienen legen das Lager fest | [R02], [R19] |
| **B3 Abholprognose** | 2 | Umstapeln | lernt erst: Ein neues Terminal oder eine neue Reederei hat noch keine Daten | 2.7 |
| **B4 Automatisches Blocklager** ← B2 | 4 | Platz und Fahrer | lässt sich nicht umbauen, nur abreißen. Sonderfälle brauchen Techniker | [R02], 2.1 |
| **B5 Hochregallager** ← B4 | 8 | Umstapeln verschwindet ganz | sehr teuer. Der Engpass wandert zu den Übergabetischen und auf die Straße davor | 2.4 |

### C. Fuhrpark (19 Punkte)

| Technik | Punkte | Löst | Neuer Ärger | Grundlage |
|---|---|---|---|---|
| **C1 Portalhubwagen** | 1 | Kran und Fahrzeug warten aufeinander | braucht viel Fläche, passt unter keine normale Brücke | [R19] |
| **C2 Batterie** | 2 | Kraftstoffkosten, Lärm, Abgas | Ladeplätze fehlen genau dann, wenn ein Schiff liegt | [R19] |
| **C3 Akkuwechsel** ← C2 | 2 | Fahrzeuge stehen lange an der Ladestation | eine Station, vor der sich eine Schlange bildet | 2.3 |
| **C4 Wasserstoff** | 2 | Batteriefahrzeuge stehen zu lange, der Stromanschluss reicht nicht | eigene Tankstelle, Kraftstoff muss angeliefert werden | [R19] |
| **C5 Autonom auf eigener Fläche** ← C2 | 4 | Fahrer, gleichmäßiger Takt | Die Fläche ist für alle anderen gesperrt, das Tor muss an den Rand | [R19] |
| **C6 Autonom im gemischten Verkehr** ← C5 | 8 | Alte Terminals lassen sich umstellen, ohne sie neu zu bauen | an Kreuzungen vorsichtig, bremst den übrigen Verkehr (angenommen, nicht belegt) | 2.3 |

### D. Bahn und Straße (9 Punkte)

| Technik | Punkte | Löst | Neuer Ärger | Grundlage |
|---|---|---|---|---|
| **D1 Zeitfenster für Lkw** | 1 | morgens steht alles vor dem Tor | wer zu früh kommt, braucht einen Parkplatz | [R13] |
| **D2 Bringen und Holen** ← D1 | 2 | halb leere Lkw verstopfen die Straße | der Lkw steht länger im Terminal | [R13] |
| **D3 Automatische Bremsprobe** | 2 | der fertige Zug blockiert das Gleis, bis jeder Wagen geprüft ist | mehr Züge am Tag, jetzt wird der Bahnkran zum Engpass | [R13] |
| **D4 Lager im Hinterland** ← D2 | 4 | Lkw füllen den ganzen Hafen | braucht dichten Zugtakt und genug Vorstellgleise | [R13] |

### E. Wasser (13 Punkte)

| Technik | Punkte | Löst | Neuer Ärger | Grundlage |
|---|---|---|---|---|
| **E1 Eigene Schlepper** | 1 | gemietete Schlepper sind teuer und nicht immer da | Anleger und Mannschaft | [R12] |
| **E2 Baggern mit der Strömung** | 2 | Halten der Tiefe kostet viel | wirkt nur am offenen Fluss, nicht im Becken | [R12] |
| **E3 Hafenleitstelle** ← E1 | 2 | Zwei große Schiffe kommen zugleich, eins blockiert den Wendeplatz | Schiffe warten draußen statt drinnen, man sieht die Schlange am Kartenrand | [R12], ° |
| **E4 Autonome Hafenfähre** ← E3 | 8 | Container fahren mit Lkw von Terminal zu Terminal | braucht an beiden Enden Kai und Kran | 2.8 |

### F. Schüttgut (11 Punkte)

| Technik | Punkte | Löst | Neuer Ärger | Grundlage |
|---|---|---|---|---|
| **F1 Geschlossener Entlader** | 1 | Staub, und Getreide steht bei Regen | kann nur wenige Güter | [R03] |
| **F2 Rohrband** | 2 | das gerade Band kommt nicht um die Ecke, jeder Turm staubt | teurer, schafft weniger | [R03] |
| **F3 Kombigerät für die Halde** | 2 | Radlader kommen nicht nach | Schiff und Zug wollen dasselbe Gerät | [R03] |
| **F4 Zugbelader** ← F3 | 2 | Züge stehen stundenlang unter dem Radlader | leert die Halde schneller, als Schiffe sie füllen | [R03] |
| **F5 Halde ohne Fahrer** ← F4 | 4 | Fahrer, Nachtbetrieb | lohnt nur mit wenigen Sorten und festem Großkunden | [R03], Hansaport |

### G. Energie und Umwelt (11 Punkte)

| Technik | Punkte | Löst | Neuer Ärger | Grundlage |
|---|---|---|---|---|
| **G1 Solardach** | 1 | Stromrechnung, ohne Fläche zu verbrauchen | alte Hallen tragen es nicht, dort nur an der Fassade | 3.1 |
| **G2 Windrad** | 2 | Stromrechnung des ganzen Terminals | braucht Abstand und steht im Weg, wenn man erweitern will | 3.1, Abstand ° |
| **G3 Landstrom** | 2 | Reedereien mit neuen Schiffen verlangen ihn | starker Anschluss nötig, alte Schiffe können ihn nicht nutzen | 3.2 |
| **G4 Neue Kraftstoffe** | 2 | Neue Schiffe tanken woanders und kommen seltener | beim Tanken bleiben 30 bis 55 m ringsum frei, der Nachbarplatz auch | 3.3, [R10] |
| **G5 Fuhrpark als Stromspeicher** ← C2 | 4 | Batterien stehen nachts ungenutzt herum | was verkauft ist, fehlt beim nächsten Schiff | [R19] |

### H. Überblick (6 Punkte)

| Technik | Punkte | Löst | Neuer Ärger | Grundlage |
|---|---|---|---|---|
| **H1 Drohnen** | 2 | Verschleiß und Öl bemerkt man erst, wenn etwas ausfällt | nicht bei Sturm° | 2.6 |
| **H2 Vorausschau** ← H1 | 4 | Engpässe erkennt man erst, wenn sie da sind. Jetzt lässt sich der Liegeplan zwei Tage vorspulen, als Schatten auf der Karte | nur so gut wie der Plan, Verspätungen kennt sie nicht | 2.7 |

### W. Werft (2 Punkte)

| Technik | Punkte | Löst | Neuer Ärger | Grundlage |
|---|---|---|---|---|
| **W1 Schiffslift** | 2 | Ein Schiff im Dock blockiert es für alle | Sind die Landplätze voll, ist auch der Lift gefangen | [R10] |

**Noch leer:** Flüssiggut, RoRo, Stückgut, Passagiere und Industrie. Diese Gruppen kommen mit R06 bis R09 und R11. Dann steigt die Punktsumme.

### 6.1 Wie viele Punkte je Meilenstein?

38 Techniken kosten zusammen 100 Punkte (12 + 17 + 19 + 9 + 13 + 11 + 11 + 6 + 2). Verteilt auf die 15 Stufen aus dem Konzept:

| Stufe | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 | 12 | 13 | 14 | 15 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Punkte | 2 | 2 | 3 | 3 | 4 | 5 | 6 | 6 | 7 | 8 | 9 | 10 | 11 | 12 | 12 |
| Summe | 2 | 4 | 7 | 10 | 14 | **19** | 25 | 31 | 38 | 46 | 55 | 65 | 76 | 88 | **100** |

- **Beim Seehafen (Stufe 6, etwa 5 Stunden) hat man 19 Punkte.** Das reicht für viele kleine Schritte oder für einen Zweig fast bis zum Ende. Zwei Spieler haben dann verschiedene Häfen.
- **Am Ende reicht es genau für alles,** wie von Leon vorgegeben. Freiwillige Bewährungsproben dürfen Punkte vorziehen, nötig sind sie nicht.
- **Punkte kosten, Geräte auch.** Die Technik freizuschalten baut nichts um. Der alte Hafen bleibt, bis man ihn umbaut.

### 6.2 Passt das zu Leons Regeln?

| Regel | Geprüft |
|---|---|
| Technik in den Skilltree, Wachstum in die Meilensteine | ja. Punkte kommen aus den Meilensteinen, Felder und Geld bleiben dort |
| **Schiffsgröße wird nirgends freigeschaltet** | **mit einer Vorsicht.** Ein 400-m-Schiff braucht eine Brücke über 24 Reihen. Wäre die große Brücke eine eigene späte Technik, hinge die Schiffsgröße doch am Baum. Deshalb kostet A1 nur einen Punkt und schaltet **alle Größen** frei. Welche man baut, entscheidet das Geld |
| Schlepper im Skilltree | ja, aber **vor E1 kommen gemietete.** Sonst könnte ohne diesen Punkt kein großes Schiff drehen |
| Keine Stufe, die nur Prozente erhöht | ja, nach den vier Prüffragen in Abschnitt 5 |
| Neue Technik zuerst auf neuem Terminal, alte später renovieren | ja, B4 und C5 verlangen es. C6 ist die Belohnung, mit der sich auch das alte Terminal umstellen lässt |
| Autonomes Terminal neben klassischen | ja, je Terminal gewählt |
| Strom nur als Unterthema | siehe 6.3 |

### 6.3 Strom: zählen statt rechnen

Entschieden ist: keine Simulation von Leistung und Trafos. Landstrom, Ladeplätze und Hochregallager brauchen aber eine spürbare Grenze, sonst fehlt ihnen der Haken.

`💬 Vorschlag:` **Ein Umspannwerk versorgt eine feste Zahl von Anschlüssen.** Der Spieler setzt es wie jedes andere Gebäude. Ein Landstromplatz für ein großes Schiff zählt als sechs Anschlüsse, ein Umspannwerk hat zwölf. Kein Netz, keine Spannung, kein Ausfall. Ist alles belegt, lässt sich der nächste Verbraucher nicht anschließen, und das Spiel sagt es.

| Verbraucher | Anschlüsse (Startwert, gesetzt) |
|---|---|
| Containerbrücke, Lagerblock, zehn Kühlplätze | keiner, läuft mit |
| Vier Ladeplätze oder eine Wechselstation | 1 |
| Hochregallager | 3 |
| Landstrom, großes Containerschiff | 6 |
| Landstrom, Kreuzfahrtschiff | 12 |

Das Verhältnis eins zu zwei zwischen Container- und Kreuzfahrtschiff folgt Hamburg: 7,5 gegen 12 bis 16 MVA [R10]. Der Rest ist gesetzt. Die einfachere Alternative ist, ganz auf eine Grenze zu verzichten und nur Geld zu verlangen.

### 6.4 Drei Wege, an denen man den Baum testen kann

Zum Ausprobieren auf Papier: Ergibt jede Reihenfolge einen eigenen Hafen?

1. **Der Dichte.** A1, B1, B2, B4, B5 (16 Punkte, Stufe 6). Kleine Fläche, hohe Stapel. Sein Problem ist die Straße davor.
2. **Der Bewegliche.** A1, C1, A3, D1, D2, C2, C3 (11 Punkte, Stufe 5). Viel Fläche, ständig umgebaut. Sein Problem ist der Platz.
3. **Der Schüttguthafen.** F1 bis F5, dazu D3 und E2 (15 Punkte, Stufe 6). Kein einziger Container. Sein Problem sind Gleise.

**Warnung:** Weg 1 erreicht das Hochregallager schon nach etwa fünf Stunden. Das wäre viel zu früh, weil es das Umstapeln beendet. `💬 Vorschlag:` Techniken für 8 Punkte öffnen erst ab Stufe 10. Alternativ bremst allein der Preis.

## 7. Fürs Spiel

### Welche Techniken zuerst bauen?

`💬 Vorschlag` für die erste spielbare Fassung, zwölf Stück: A1, A3, B1, B3, C1, C2, D1, D2, E1, F1, F3, G1. Sie decken den kleinen alten Seehafen ab und brauchen wenige neue Modelle. Danach B4 und C5 als erster großer Umbruch.

### 💬 Feste Werte

| Größe | Wert im Spiel | Beleg |
|---|---|---|
| Hochregallager, Dichte | 2.600 TEU je ha, elf hoch, 50 m | vorsichtiger als der Hersteller, passt zur Gegenrechnung |
| Hochregallager, Leistung | 20 Bewegungen pro Stunde je Übergabetisch | eine Quelle, Test |
| Umstapeln im Hochregallager | keins | Hersteller |
| Abholprognose | halbiert das Umstapeln, nach drei Monaten Betrieb | **gesetzt** |
| Festmachen ohne Leinen | 1 Minute statt 25 | zwei Berichte über dieselbe Anlage |
| Akkuwechsel | 6 Minuten | gut, Betreiberangabe |
| Schnellladung | 90 Minuten | [R19] |
| Autonomes Terminal | 25 % weniger Betriebskosten, 10 % weniger Leistung am Anfang | Mitte der Umfrage von 2017 |
| Eingespieltes autonomes Terminal | nach einem Jahr volle Leistung | **gesetzt** |
| Windrad | 8 GWh im Jahr, halbes Containerterminal | gut für ein Beispiel |
| Solardach | 1,5 GWh je ha und Jahr | zwischen zwei Beispielen |
| Drohnen | eine Startbox je 20 km², drei Flüge am Tag | Ableitung aus Antwerpen: 120 ÷ 6 und 18 ÷ 6 |
| Landstrom | ab vier Stunden Liegezeit genutzt | **gesetzt,** Feeder mit ein bis zwei Stunden fallen heraus |

**Die Anlaufzeit beim autonomen Terminal** macht aus dem echten Befund eine Geschichte: erst Ärger, dann Lohn. Man sieht sie an stehenden Fahrzeugen und an einem Techniker, der danebensteht.

### Was man davon sieht

Fahrzeuge und große Bauwerke sind Leon wichtig, deshalb hier das Aussehen:

| Bauwerk oder Gerät | Woran man es erkennt |
|---|---|
| **Hochregallager** | stählernes Gitter, so hoch wie ein 15-stöckiges Haus°, innen fahren Kräne auf und ab, außen Tische mit wartenden Lkw. Das höchste Gebäude am Terminal |
| **Festmachgeräte** | Reihe mannshoher° Kästen an der Kaikante, aus denen Arme mit Saugplatten fahren |
| **Fahrerloser Lkw** | Fahrgestell ohne Kabine, Laser und Kameras an den Ecken |
| **Wechselstation** | niedrige Halle, durch die das Fahrzeug fährt, dahinter ein Regal mit Akkus° |
| **Landstrom** | Kabelkette, die am Kai hinter einem Ausleger herfährt [R10], daneben ein Containerhaus mit Umrichter° |
| **Drohnenbox** | kleiner Kasten mit aufklappendem Dach auf einem Hallendach° |
| **Solarfassade** | dunkle Platten senkrecht an einer alten Halle |
| **Kranleitstand** | Raum mit Pulten und Bildschirmen, durch eine Glasfront sichtbar° |

### Was Spaß macht

- Das erste Schiff, das ohne eine einzige Leine festliegt.
- Der Schornstein hört auf zu rauchen, sobald das Kabel steckt.
- Das Hochregallager in der Nacht, wenn innen die Kräne mit Licht fahren.
- Ein altes Terminal, das nach 40 Stunden Spiel Block für Block umgestellt wird, ohne dass ein Schiff ausfällt.
- Aus der aufgegebenen Ecke hinter dem Bahnhof wird eine Naturfläche mit Schilf und Möwen.

### Fragen an Leon

1. **Schaltet die Containerbrücke alle Größen auf einmal frei?** Mein Vorschlag: ja, sonst hängen 400-m-Schiffe doch am Skilltree.
2. **Strom als gezählte Anschlüsse** oder ganz ohne Grenze, nur über Geld? Mein Vorschlag: Anschlüsse zählen.
3. **Umwelt ohne Punktestand und Strafen,** dafür mit Staub, Schlick, Naturflächen und seltenen Unfällen? Mein Vorschlag: ja.

## 8. Härtefälle für das Fundament

1. **Lager ohne Reihenfolge.** Im Hochregallager ist jeder Container sofort erreichbar. „Nur der oberste“ darf keine feste Regel für Container sein, sondern eine Eigenschaft des Lagers.
2. **Wer darf wohin, je Fahrzeugart.** Eine Fläche kann nur für autonome, nur für bemannte oder für beide erlaubt sein, und das ändert sich im laufenden Spiel.
3. **Zwei Lagersysteme in einem Terminal,** während umgebaut wird. Container ziehen vom alten in den neuen Block.
4. **Freigeschaltet heißt nicht vorhanden.** Alte Geräte behalten ihre Eigenschaften, neue Technik gilt nur für neue oder umgerüstete.
5. **Leistung, die sich einspielt.** Ein Terminal hat ein Alter, von dem sein Tempo abhängt.
6. **Ausrüstung an einem Kaistück.** Festmachgeräte und Landstrom liegen fest, der Kai hat aber keine festen Liegeplätze. Der Liegeplan muss Schiffe zu ihrer Ausrüstung schieben.
7. **Schiffe mit Eigenschaften:** landstromfähig, Bordwand geeignet, Art des Kraftstoffs, ohne Besatzung. Sie können sich nach einem Werftbesuch ändern.
8. **Sperrfläche auf Zeit,** z. B. beim Tanken. Sie reicht über Nachbarplätze und Fahrwege.
9. **Öl auf dem Wasser:** eine Fläche, die wächst, treibt und Wege sperrt.
10. **Transport innerhalb des Hafens.** Bei der Hafenfähre liegen Start und Ziel beide auf der Karte. Sie ist zugleich Kunde und Betriebsmittel.
11. **Bewegung ohne Wegenetz.** Drohnen folgen weder Straße noch Fahrrinne.
12. **Gerät, das zwei Herren dient.** Die Fahrzeugbatterie ist verkauft und wird im selben Moment gebraucht.
13. **Vorausschau ohne Folgen.** H2 rechnet die Zukunft, ohne das Spiel zu verändern, und das im Koop bei allen gleich. Technisch der anspruchsvollste Punkt. Er gehört in den Leistungstest aus [R05].
14. **Technik im Koop.** Ein Spieler gibt Punkte aus, alle haben die Technik. Zwei drücken gleichzeitig auf verschiedene.
15. **Vorhersage mit Gedächtnis.** Die Abholprognose hängt an Terminal und Reederei und muss im Spielstand stehen.

## 9. Folgen für andere Dokumente

| Dokument | Was sich ändert |
|---|---|
| [KONZEPT.md](../KONZEPT.md), Abschnitt 3 | „Autonome Fahrzeuge brauchen eine abgesperrte Fläche“ um die zweite Stufe ergänzen |
| [KONZEPT.md](../KONZEPT.md), Abschnitt 4 | Gerätetabelle: Hochregallager fehlt |
| [R19], Zweig „Fuhrpark“ | „ein Bediener für mehrere Krane“ gilt nur im Lager. Hybrid fällt als eigener Punkt weg |
| [R02], Abschnitt 3.4 | Hochregallager fehlt in den Lagersystemen |
| R14 | Zählen Schichten im Spiel? Davon hängt der Kranleitstand ab |
| R06 bis R09, R11 | sollten je zwei bis fünf Techniken für den Baum liefern, nach den vier Prüffragen |

Die Dokumente selbst wurden nicht geändert.

## 10. Nicht gefunden, unsicher, Gegenprobe

### Was für einen zweiten Durchgang fehlt

Nach Wichtigkeit für den Baum:

1. **Die ITF-Studie im Original.** Der Server der OECD erlaubt kein automatisches Öffnen. Gebraucht werden Personalersparnis, Bediener je Lagerkran und Kosten. Leon könnte das [PDF](https://www.oecd.org/content/dam/oecd/en/publications/reports/2021/10/container-port-automation_98f01599/8db18610-en.pdf) selbst öffnen und hochladen.
2. **Leistung der fahrerlosen Lkw** im gemischten Verkehr, und wie viele in Felixstowe wirklich fahren.
3. **Hochregallager Busan:** läuft es, mit welchen Maßen und Kosten?
4. **Ankunft nach Plan:** Wie viel Wartezeit spart eine Leitstelle? Bisher ohne Beleg.
5. **Wirkung der Abholprognose** in Zahlen.
6. **Windrad:** Höhe, Abstand zu Kranen und Hallen. Bisher nur Ertrag.
7. **Tatsächlicher Stromverbrauch** eines Containerschiffs am Kai, eines Terminals je Container und der Kühlplätze.
8. **Kosten** für Festmachgeräte, fahrerlose Lkw und automatische Lagerblöcke.
9. **Schwimmende Solaranlagen, Wärme aus dem Hafenwasser, elektrische Schlepper:** nicht gesucht.
10. **Zweite Quelle** für Drohnenkosten, Ölkosten in Antwerpen und die Umfragewerte von 2017.

### Unsicher

- **McKinsey:** Umfrage mit gut 40 Teilnehmern aus dem Jahr 2017. Die Richtung bestätigt der ITF, die genauen Spannen nicht.
- **Hochregallager:** Fast alle Zahlen kommen vom Hersteller oder vom Betreiber, der am Hersteller beteiligt ist.
- **Felixstowe:** „100 im Einsatz“ steht als Zitat in einer Meldung zur Bestellung. Vermutlich ist das Ziel gemeint.
- **Festmachen in Qingdao:** Die Berichte gehen alle auf den Hafen zurück.
- **Eurogate-Windrad:** Zahlen von 2013 und 2014. Der Strombedarf des Terminals dürfte heute anders sein.
- **13 Mio. € in Hamburg:** Die Mitteilung nennt eine Gesamtsumme, der genaue Umfang ist im Auszug nicht zu erkennen.
- **Schadenshöhe „Bow Jubail“:** Schätzung des Hafens wenige Wochen nach dem Unfall.
- **Kritik am Ausgleich in Rotterdam:** ein einzelner Forscher. Eine Entgegnung wurde nicht gesucht.
- **Weltklimaregeln für Schiffe:** Stand Dezember 2026 aus zwei Auszügen, darunter eine Pressemitteilung eines Marktforschers.
- **Punktekosten und Verteilung** sind reine Setzung. Sie gehen rechnerisch auf, ob sie Spaß machen, zeigt nur das Spiel.

### Gegenprobe der zehn wichtigsten Zahlen

**Geöffnet** heißt: Seite gezielt abgerufen, gelesen wurde eine Zusammenfassung mit den abgefragten Angaben. **Auszug** heißt: nur Textstellen aus der Suche. Regel 9 ist damit **nur teilweise erfüllt:** Vier der zehn (Nr. 1, 3, 4, 5) wurden auf drei Seiten geöffnet, die übrigen nur an Auszügen verglichen.

| Nr. | Zahl | Vergleich | Ergebnis |
|---|---|---|---|
| 1 | Betriebskosten −15 bis −35 %, Leistung −7 bis −15 % | McKinsey geöffnet | bestätigt. Richtung auch beim ITF, drei Auszüge |
| 2 | Ein Bediener je ferngesteuerter Brücke | zwei unabhängige Auszüge: OECD und Hersteller ABB | stimmen überein. OECD ließ sich nicht öffnen |
| 3 | Unter 30 Sekunden statt 20 bis 30 Minuten | Artikel des Hafens Barcelona geöffnet, zweiter Bericht im Auszug | stimmt überein, dieselbe Herkunft |
| 4 | 200 Anläufe im Jahr als Schwelle | wie Nr. 3, dazu nachgerechnet | bestätigt, eine Quelle |
| 5 | Landstrompflicht ab 2030 über 5.000 BRZ | Fachartikel vom Oktober 2026 geöffnet, drei weitere Auszüge | stimmt überein. Umfang der Ausnahmen offen |
| 6 | 3.000 TEU je ha im Hochregallager | zwei Auszüge, eigene Rechnung mit der Testanlage | plausibel, wenn es 40-Fuß-Fächer sind |
| 7 | 100 fahrerlose Lkw in Felixstowe | fünf Auszüge | bestellt: ja. In Betrieb: nicht belegt |
| 8 | Windrad 2,4 MW, über 8 GWh | drei Auszüge, nachgerechnet | plausibel, 38 % Auslastung |
| 9 | 217 t Öl, rund 90 Mio. $ | Menge in vier Auszügen gleich, Schaden in einem | Menge bestätigt, Schaden eine Quelle |
| 10 | 25.000 ha Schutzgebiet | niederländisches Meeresinformationszentrum, Auszug | eine Quelle. Das Verhältnis 10 zu 1 geht mit den 2.500 ha aus [Q33] auf |

### Widerspruch zu früheren Dokumenten

- **[R19] und Konzept:** Absperrung für autonome Fahrzeuge, siehe 2.3.
- **[R19]:** ein Bediener für mehrere Krane, siehe 2.2.
- **[R02]:** 70 % weniger Personal im automatischen Terminal ist eine chinesische Selbstdarstellung. Sie widerspricht den 15 bis 35 % niedrigeren Betriebskosten nicht zwingend, weil Personal nur ein Teil der Kosten ist.

## 11. Quellen

Alle abgerufen am 2026-12-27.

| Nr. | Quelle | Herausgeber, Jahr | Gelesen |
|---|---|---|---|
| Q1 | [The future of automated ports](https://www.mckinsey.com/industries/logistics/our-insights/the-future-of-automated-ports) | McKinsey, 2018 | geöffnet |
| Q2 | [Container Port Automation: Impact and Implications, 2023-L01196](https://www.itskrs.its.dot.gov/2023-l01196) | US-Verkehrsministerium über die ITF-Studie, 2023 | Auszug |
| Q3 | [Bericht zur ITF-Studie](https://freightnews.co.za/node/205169), [zweiter Bericht](https://hansa-online.de/2021/11/haefen/184486/case-for-port-automation-not-entirely-convincing) | Freight News, Hansa, 2021. Fachpresse | Auszug |
| Q4 | [Container Port Automation](https://www.oecd.org/content/dam/oecd/en/publications/reports/2021/10/container-port-automation_98f01599/8db18610-en.pdf) | ITF bei der OECD, 2021 | Auszug, Öffnen vom Server abgelehnt |
| Q5 | [Remote crane operation](https://www.abb.com/global/en/industries/ports/solutions/crane-systems/remote-crane-operations) | ABB, Hersteller | Auszug |
| Q6 | Hochregallager: [Dichte und Höhe](https://mediaoffice.ae/en/news/2022/October/20-10/BOXBAY-wins-German-Logistics-priz), [Leistung im Test](https://www.porttechnology.org/news/end-to-end-supply-chain/dp-world-completes-boxbay-testing/), [Maße der Testanlage](https://www.aapa-ports.org/files/AAPAPresentations/Peter%20SLootweg%20BOXBAY%20presentation%20v4.pdf), [792 Fächer, Start 2020](https://www.porttechnology.org/news/global-trade/boxbay-reaches-milestone-of-10000-container-moves/), [16 Ebenen leer](https://www.dpworld.com/smart-trade/boxbay), [Vertrag Busan](https://www.dpworld.com/news/releases/dp-worlds-pusan-terminal-first-to-implement-boxbay/), [Umbau des Leerlagers](https://www.portstrategy.com/news/operations/eliminating-unproductive-moves-using-clever-storage/) | Dubai Media Office, DP World, BOXBAY, Port Technology, Port Strategy, 2020 bis 2023 | Auszug, überwiegend Herstellerangaben |
| Q7 | [Automatisierungsschub im Hafen Hamburg](https://www.schifffahrtundtechnik.de/downloadfile/3670656/44225_2025_44_04_I_034-035_Hafen_Hamburg_91995_print.pdf) | Schifffahrt und Technik, 2025. Fachpresse | Auszug |
| Q8 | Felixstowe: [Bestellung und Akkuwechsel](https://www.logisticsmanager.com/port-of-felixstowe-expands-autonomous-truck-fleet/), [gemischter Verkehr](https://trans.info/en/felixstowe-autonomous-trucks-488530), [Meldung des Herstellers](https://en.westwell-lab.com/resources/News/port-of-felixstowe-expands-autonomous-truck-fleet-to-100-units) | Logistics Manager, trans.info, Westwell, 2026 | Auszug |
| Q9 | [Q-Truck in Laem Chabang](https://en.westwell-lab.com/resources/News/201) | Westwell, Hersteller | Auszug |
| Q10 | [Remote Crane Operation at DP World Fremantle](https://www.cranehubglobal.com/news/federal-court-clears-remote-crane-operation-at-dp-world-fremantle) | Crane Hub Global, 2026. Fachpresse | Auszug |
| Q11 | [MoorMaster](https://www.cavotec.com/en/moormaster) | Cavotec, Hersteller | Auszug |
| Q12 | [Landstrom für Schiffe](https://www.ingenieur.de/technik/fachbereiche/verkehr/landstrom-fur-schiffe-rotterdam-wartet-aufs-netz-deutsche-hafen-liefern-bereits/) | ingenieur.de, Oktober 2026. Fachpresse | geöffnet |
| Q13 | [Automated vacuum mooring](https://piernext.portdebarcelona.cat/en/technology/automated-vacuum-mooring-mega-container-ships-30-seconds-lines) | PierNext, Hafen Barcelona, 2026. [Zweiter Bericht](https://www.porttechnology.org/news/qingdao-port-launches-vacuum%E2%80%91vased-automated-mooring-system/), Port Technology | geöffnet, zweiter Bericht Auszug |
| Q14 | [Drone network](https://www.seatrade-maritime.com/ports-logistics/antwerp-bruges-launches-port-management-drone-network), [zweiter Bericht](https://maritime-executive.com/article/antwerp-deploys-autonomous-drones-to-boost-port-security) | Seatrade Maritime, Maritime Executive, 2023. Fachpresse | Auszug |
| Q14b | [SWIPE und das Drohnennetz](https://eo.belspo.be/news/stereo-project-swipe-involved-world-first-drone-network-over-antwerp-port-area) | Belgische Wissenschaftspolitik, 2023 | Auszug |
| Q15 | [Maschinelles Lernen](https://hhla.de/en/innovation/artificial-intelligence-in-logistics/machine-learning), [Bericht 2020](https://www.verkehrsrundschau.de/nachrichten/hhla-setzt-maschinelles-lernen-zur-steigerung-der-produktivitaet-ein-2640300.html) | HHLA, Verkehrsrundschau | Auszug |
| Q16 | [Autonomous shipping, FAQ](https://www.imo.org/en/mediacentre/hottopics/pages/autonomous%20shipping%20-%20faqs.aspx), [Beschluss](https://www.imo.org/en/mediacentre/pressbriefings/pages/imo-adopts-mass-code.aspx) | Weltschifffahrtsorganisation IMO, 2026 | Auszug |
| Q16b | [MASS Code](https://ww2.eagle.org/content/dam/eagle/publications/19-MASS%20Code.pdf) | ABS, Klassifikationsgesellschaft, 2026 | Auszug |
| Q17 | [What IMO's MASS Code means](https://www.dnv.com/expert-story/maritime-impact/what-imos-mass-code-means-for-remote-control-and-autonomy-at-sea/) | DNV, Klassifikationsgesellschaft, 2026 | Auszug |
| Q18 | [Energy Transition in the Port](https://marketing.hamburg.de/energy-transition-in-hamburgs-port.html), [geplanter Anteil](https://www.porttechnology.org/news/eurogate_installs_wind_turbine_to_power_terminal_operations/) | Hamburg Marketing, 2015, Port Technology, 2013 | Auszug |
| Q18b | [Energiebericht](https://www.hamburg-port-authority.de/fileadmin/user_upload/energiebericht_de_web.pdf) | Hamburg Port Authority | Auszug |
| Q19 | [Solar power at Rotterdam](https://www.portstrategy.com/solar-power-at-rotterdam/837129.article), [Verbrauch des Kühlhauses](https://www.logistik-express.com/?p=153969) | Port Strategy, Logistik Express | Auszug |
| Q20 | [Solardach Maasvlakte](https://cofraholding.com/en/newsroom/latest-news/2023/sunrock-and-patrizia-partner-to-onstream-key-solar-power-rooftop-installations-at-rotterdams-maasvlakte), [Dächer im ganzen Hafen](https://en.portnews.ru/news/350100) | Sunrock, PortNews, 2023 | Auszug |
| Q20b | [Decarbonising Spanish Ports](https://www.hellenicshippingnews.com/decarbonising-spanish-ports/) | Hellenic Shipping News. 4.752 m², 1,2 GWh | Auszug |
| Q21 | [PSA Zeebrugge](https://maritime-executive.com/corporate/psa-zeebrugge-powers-50-of-electricity-needs-with-over-1-800-solar-panels) | PSA, Mitteilung bei Maritime Executive | Auszug |
| Q22 | [Landstrom Hamburg, Hapag-Lloyd](https://www.drweb.de/landstrom-hamburg-hapag-lloyd-hilfsdiesel/) | Dr. Web, Blog. Schwache Quelle | Auszug |
| Q23 | [Landstrom für Containerschiffe](https://www.hamburg.de/politik-und-verwaltung/behoerden/senatskanzlei/aktuelles/pressemeldungen/landstrom-fuer-containerschiffe--898872) | Senat Hamburg, 2024 | Auszug |
| Q24 | [EIB-Kredit für Rotterdam](https://www.eib.org/de/press/all/2026-106-port-of-rotterdam-continues-greening-efforts-with-eu-financing) | Europäische Investitionsbank, 2026 | Auszug |
| Q25 | [Shore power for ships](https://www.hafen-hamburg.de/en/port-of-hamburg-magazine/energy-hub/shore-power-for-ships/?) | Port of Hamburg Magazine | Auszug |
| Q26 | [Bunkermengen 2025](https://www.portofrotterdam.com/en/news-and-press-releases/maritime-shipping-bunkered-six-times-more-bio-lng-port-rotterdam-2025) | Port of Rotterdam, 2026 | Auszug |
| Q27 | [Bunker price trends, Woche 49/2025](https://en.portnews.ru/news/385406/) | MABUX bei PortNews, 2025 | Auszug |
| Q28 | [Rotterdam Bunker Sales Down](https://shipandbunker.com/news/emea/661476-analysis-rotterdam-bunker-sales-down-249-in-first-nine-months-as-red-iii-bites) | Ship & Bunker, 2026. Fachpresse | Auszug |
| Q29 | [Jahresrückblick Kraftstoffe](https://www.globaltrademag.com/shipping-fuel-transition-advances-as-global-emissions-rules-remain-unsettled/), [Meldung zu MEPC 85](https://www.openpr.com/news/4720965/bunker-fuel-market-growth-forecast-2036-shipping-demand) | Global Trade Magazine, Transparency Market Research, Dezember 2026. Zweite Quelle schwach | Auszug |
| Q30 | [Bow Jubail](https://cedre.fr/en/resources/incident-information-sheets/bow-jubail), [ITOPF](https://www.itopf.org/in-action/case-studies/bow-jubail-netherlands-2018/) | Cedre, ITOPF, Fachstellen für Ölunfälle | Auszug |
| Q30b | [Bericht zur Untersuchung](https://nos.nl/artikel/2326830-onderzoeksraad-meer-doen-om-olielekkages-in-haven-rotterdam-te-voorkomen) | NOS, 2020 | Auszug |
| Q30c | [HFO spill at Port of Rotterdam](https://gcaptain.com/hfo-spill-at-port-of-rotterdam-cleanup-bow-jubail/) | gCaptain, 2018. Fachpresse | Auszug |
| Q30d | [Hundreds of birds stricken](https://deccanherald.com/world/hundreds-birds-stricken-after-677048.html) | AFP, 2018 | Auszug |
| Q30e | [Oil spill in Rotterdam Harbor](https://www.ecowatch.com/oil-spill-rotterdam-harbor-2581164746.html) | EcoWatch, 2018 | Auszug |
| Q31 | [Port of Rotterdam replaces miles of shoreline](https://maritime-executive.com/article/rotterdam-spill-cleanup-will-require-replacing-embankments) | Maritime Executive, 2018. Fachpresse | Auszug |
| Q32 | [Environmental compensation for Maasvlakte 2](https://informatiehuismarien.nl/uk/projects/mmonitoringplatform/environmental/) | Informatiehuis Marien, Niederlande | Auszug |
| Q32b | [Rotterdam Mainport Development](https://portofrotterdam.com/en/rotterdam-mainport-development-project) | Port of Rotterdam | Auszug |
| Q33 | [Natuurcompensatie Maasvlakte 2](https://nioz.nl/download_file/15542/9062) | NIOZ, Meeresforschungsinstitut | Auszug |
| Q34 | [Richtwerte Wohngebiet](https://bauleitplanung.hamburg.de/file/329e5d17-5b87-11e9-92f4-00505697774f/a1cbbac2-345c-4b87-9fdd-eeb925306308), [Industriegebiet](https://umwelt.bremen.de/sixcms/media.php/13/Laermmessung_Industriehafen_Messbericht.pdf) | Gutachten für Hamburg und Bremen nach TA Lärm | Auszug |
| Q35 | [Lärmschutz für Container-Terminals](https://www.hamburg.de/politik-und-verwaltung/behoerden/bukea/themen/betrieblicher-umweltschutz/fachthemen/containerumschlag-160712) | Umweltbehörde Hamburg, 2014 | Auszug |
| R01 bis R20 | frühere Dokumente in diesem Ordner | | R02, R10, R12, R13, R19 in den passenden Abschnitten, R01, R03, R05, R20 auszugsweise |

[R01]: R01-ueberblick.md
[R02]: R02-container.md
[R03]: R03-trockenes-schuettgut.md
[R05]: R05-technik.md
[R10]: R10-schiff-als-kunde.md
[R12]: R12-wasser-und-hafenbau.md
[R13]: R13-bahn-und-strasse.md
[R19]: R19-fuhrpark.md
[R20]: R20-oberflaeche-zonen-texte.md
