# Krane: Was echte haben und was fehlte

Stand 2026-12-30, Auftrag L, Teil 3. Verglichen mit Fotos von Wikimedia Commons, nur angesehen, keines liegt im Repo. Dateinamen dort:

- **A** „WPAhoi, Waltershof, Hamburg (P1080487)“: Katze, Kabine, Greifrahmen, Bein aus der Nähe
- **B** „Container crane detail at Sitcum Waterway, Port of Tacoma 2018 - 3657“ und „- 3658“: Portal, Treppen, Leitungsgirlanden, Maschinenhaus
- **C** „Hamburg Hafen Kräne (203664445)“: drei Einkastenbrücken von der Wasserseite
- **D** „Container crane at the Oakland Seaport“: Doppelkasten mit Schriftzügen
- **E** „Hafen Gernsheim Containerbrücke“: Brücke mit Fachwerk
- **F** „Liebherr LHM250 1“, **G** „Liebherr LHM“: Hafenmobilkrane

Ein scharfes Foto eines Fahrwerks war dort nicht zu finden. Die Teile am Fahrwerk (Sturmverankerung, Arretierbolzen, Motorleitungen) stammen aus der Liste in `docs/LOOK.md`, nicht von einem Foto.

| Kran | Auf den Fotos zu sehen | Fehlte hier | Jetzt |
|---|---|---|---|
| Klein, 40 m, Fachwerk (E, B) | Schriftzug am Obergurt, Kabeltrommel, Girlande mit vielen Bögen, Knotenbleche an jedem Diagonalstab, Hängelampen, Treppenturm | Schriftzug, Traglast, Girlande, Knotenbleche an den Beinen, Lampen, Luken | alles gebaut |
| Mittel, 55 m, Doppelkasten (B, D) | „40/44LT“ mitten auf dem Riegel, Glockenlampen paarweise darunter, dicke Rohre mit Knotenblechen, Girlande mit orangen Laufwagen, weißes Maschinenhaus mit runden Hauben, Geräte auf dem Dach, Schmutzläufer unter jeder Kante | Schilder, Lampen, Rundnähte und Bleche an den Rohren, Girlande, Hauben, Klimageräte, Läufer | alles gebaut, Läufer im Shader |
| Groß, 70 m, Einkasten (A, C) | Blechstöße als feine Linien, Hebeösen in Reihen auf den Beinen, Nummer auf weißer Tafel, Fluter an Konsolen unter dem Ausleger, Lack an der Sonnenseite heller, Leitungsbündel zur Kabine | Stöße, Ösen, große Nummer, Fluterreihen, Ausbleichen | alles gebaut, Stöße und Ausbleichen im Shader. Das Leitungsbündel zur Kabine fehlt weiter |
| Hafenmobilkran (F, G) | Bühne um den Turmkopf, Schriftzug senkrecht am Turm, Flansche mit Schrauben, Warnstreifen am Gegengewicht, Leiter die ganze Rückseite hinauf, große Stützteller | Bühne, Schriftzug, Schrauben, Kabelbahn, Leiter ganz oben, Traglast, Schläuche zu den Stützen | alles gebaut |

## Wie der Zustand funktioniert

Der Regler „Krane neu – alt“ in der Hilfe (F1) steuert `shader/kran.gdshader`. Bei 0 ist der Lack satt und glänzt. Danach kommen der Reihe nach: Farbe bleicht oben und an der Sonnenseite aus, Bleche altern unterschiedlich, Rost an Nähten und Kanten, Rostfahnen darunter, Fett und Bremsstaub am Fahrwerk. Beim Start steht er auf 0,35. `--kranalter=0.9` stellt ihn beim Start.

Die Schweißnähte liegen alle 3,1 m quer über jedem Blech ab 2,4 m Länge und 0,4 m Breite. Das sind Schätzungen nach Foto A und C, kein Datenblatt.
