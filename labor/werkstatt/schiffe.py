"""Rumpf, Ladeflächen und Aufbauten. Stationen von Bug nach Heck."""
from math import cos, sin, tau
from bausteine import FARBE, STAHL, GLAS, HELL, ROT

PALETTE = {
    'Firmenfarbe': (.045,.15,.23), 'Stahl': (.038,.056,.069),
    'Glas': (.046,.12,.16), 'Aufbau': (.78,.79,.69)
}


def rumpf(b,m,stationen,wanne=None):
    """Station = x, Halbbreite, Bodenhöhe, Deckhöhe, Anteil der Bodenbreite."""
    ringe = []
    for x,w,z,d,f in stationen:
        k = min(m['tiefgang'], d-.1)
        if b.mittel:
            rechte = [(w*f,z),(w*(.6+.4*f),z+.12*(k-z)),(.98*w,z+.42*(k-z)),
                      (w,k),(w,d-.28),(.998*w,d)]
        else:
            rechte = [(w*f,z),(w,k),(w,d)]
        # Der Bug fällt oberhalb des Wulsts zum Kiel hin zurück.
        def punkt(y,h):
            if m['laenge'] < 200:
                return x,y,h
            abstand = x+ m['laenge']/2
            ruecksprung = max(0,1-abstand/45)*max(0,min(1,(d-h)/21))
            return x+6.6*ruecksprung,y,h
        ringe.append([punkt(y,h) for y,h in rechte]+[punkt(-y,h) for y,h in reversed(rechte)])
    n = len(rechte)
    farben = [ROT]*(n-3) + [FARBE,STAHL,STAHL] if b.mittel else [ROT,FARBE,STAHL]
    # Die Querfläche am Kiel schließt den Ring, der Decksstreifen liegt in der Mitte.
    links = farben[:-1][::-1]+[ROT]
    streifen = farben+links
    if wanne:
        # Deck zwischen den beiden Öffnungsstationen durch einen Laderaumboden ersetzen.
        start, ende, halb, boden = wanne
        schnitte = []
        for ring in ringe:
            x = ring[0][0]
            if start <= x <= ende:
                tief = (x,halb,boden)
                schulter = (x,halb,ring[n-1][2])
                schnitte.append(ring[:n]+[schulter,tief,(x,-halb,boden),(x,-halb,schulter[2])]+ring[n:])
        b.profil([r for r in ringe if r[0][0] <= start],FARBE,[streifen]*sum(r[0][0]<start for r in ringe))
        b.profil(schnitte,FARBE,[farben+[STAHL]*4+links]*(len(schnitte)-1))
        b.profil([r for r in ringe if r[0][0] >= ende],FARBE,[streifen]*sum(r[0][0]>ende for r in ringe))
    else:
        b.profil(ringe,FARBE,[streifen for _ in ringe[1:]])
    b.punkt('wasserlinie',(0,0,m['tiefgang']))


def reling(b, anfang, ende, hoehe=1, schritt=2):
    if not b.mittel:
        return
    x,y,z = anfang
    u,v,w = ende
    n = max(1,round(((x-u)**2+(y-v)**2)**.5/schritt))
    for k in (1,.52) if b.nah else (1,):
        b.stab((x,y,z+k*hoehe),(u,v,w+k*hoehe),.038,HELL,6 if b.nah else 4)
    if b.nah:
        for i in range(n+1):
            t = i/n
            b.pfosten(x+t*(u-x),y+t*(v-y),z+t*(w-z),hoehe,.035,HELL,5)


def poller(b, x, y, z, name, faktor=1):
    b.punkt('festmachen_'+name,(x,y,z))
    if b.mittel:
        b.kasten(x,y,z+.055*faktor,.82*faktor,.45*faktor,.11*faktor,STAHL)
        for t in (-1,1):
            b.pfosten(x+.23*t*faktor,y,z,.42*faktor,.116*faktor,STAHL)
            if b.nah:
                b.pfosten(x+.23*t*faktor,y,z+.39*faktor,.06*faktor,.15*faktor,HELL)


def fenster(b, x, y, z, l, w, h, anzahl):
    b.kasten(x,y,z,l,w,h,GLAS,.14 if b.mittel else 0)
    if b.nah:
        for i in range(anzahl+1):
            b.kasten(x-l/2+.03,y+(i/anzahl-.5)*(w-.32),z,.09,.075,h,HELL)
        for s in (-1,1):
            for i in range(1,4):
                b.kasten(x+(i/4-.5)*l,y+s*(w/2-.022),z,.08,.07,h,HELL)


def ladeplaetze(b, m, felder, boden, breite, lagen):
    # 20-Fuß-Raster. Zwei benachbarte Zellen desselben Felds ergeben einen 40-Fuß-Platz.
    b.punkt('ladepunkt',(felder[0][0],0,boden))
    plaetze = []
    for nr,(x,spalten) in enumerate(felder):
        for spalte in range(spalten):
            y = (spalte-(spalten-1)/2)*breite
            for lage in range(lagen):
                plaetze.append([nr,spalte,lage,round(x,3),round(y,3),round(boden+lage*2.591,3)])
    b.plaetze = plaetze


def grossmotor(b,m):
    l, w, d = m['laenge'], m['breite']/2, m['deck']
    bug, heck = -l/2, l/2
    stationen = [
        (bug,.12,2.4,d+1.12,.4),(bug+.7,2.54,1.58,d+1.13,.37),
        (bug+2.6,4.23,.84,d+1.04,.5),(bug+5.8,5.32,.21,d+.73,.67),
        (bug+10,w,0,d,.9),(bug+14,w,0,d,.95),(heck-18,w,0,d,.95),
        (heck-11,w,0,d,.89),(heck-5,w,.46,d+.14,.7),
        (heck-1,5.25,1.4,d+.34,.42),(heck,4.65,1.87,d+.37,.36)]
    start, ende = bug+10, bug+10+m['laderaum']
    stationen.insert(6,(ende,w,0,d,.95))
    if not b.mittel:
        stationen = [stationen[i] for i in (0,2,4,6,9,11)]
    rumpf(b,m,stationen,(start,ende,4.94,.72))
    for px in (start,ende):
        b.kasten(px,0,(d+.72)/2,.12,9.88,d-.72,STAHL)
    x = (start+ende)/2
    b.kasten(x,0,.735,ende-start,9.78,.03,GLAS)
    for s,seite in ((1,'links'),(-1,'rechts')):
        b.kasten(x,s*5.04,d+.39,ende-start,.19,.84,FARBE)
        b.kasten(x,s*5.04,d+.84,ende-start,.22,.07,STAHL)
        if b.mittel:
            b.kasten(x,s*5.59,d+.03,ende-start,.25,.07,HELL)
            b.kasten(x,s*(w-.018),d-.61,ende-start,.035,.12,HELL)
        if b.nah:
            for i in range(41):
                b.kasten(start+i*2,s*5.19,d+.36,.088,.13,.72,STAHL)
            for i in range(13):
                b.kasten(start+(i+.5)*6.1,s*4.85,d+.22,.14,.12,.36,HELL)
            b.ring(42,s*4.63,d+2,.36,.065,ROT)
            b.kasten(42,s*4.59,d+2,.12,.16,.84,STAHL)
            b.kasten(heck-2.6,s*4.58,d+1.6,.21,.23,1.58,HELL)
            b.kasten(heck-7,s*4.68,d+1.4,2.1,.18,.18,STAHL)
            b.kasten(heck-6,s*4.69,d+1.38,.13,.14,2.2,STAHL)
        poller(b,bug+6,s*3.65,d+.78,'bug_'+seite)
        poller(b,heck-2,s*4.1,d+.39,'heck_'+seite)
        b.punkt('lampe_vorn_'+seite,(bug+5,s*4.31,d+1.55))
        b.kasten(bug+5,s*4.31,d+1.55,.28,.25,.36,HELL)
        reling(b,(bug+1,s*2.2,d+1.13),(bug+6,s*4.85,d+.76))
        reling(b,(bug+6,s*4.85,d+.76),(start,s*5.4,d+.2))
        reling(b,(heck-8,s*4.37,d+2.65),(heck-3,s*4.37,d+2.65))
    for px in (start,ende):
        b.kasten(px,0,d+.42,.16,10.2,.84,FARBE)
    felder = [(x+(i-(m['felder']-1)/2)*6.1,m['reihen']) for i in range(m['felder'])]
    ladeplaetze(b,m,felder,.75,2.46,m['lagen'])
    if b.mittel:
        for px,_ in felder:
            b.kasten(px-3.05,0,.78,.085,9.8,.07,STAHL)
    b.kasten(heck-8.5,0,d+1.38,14.2,9.1,2.56,HELL,.45 if b.mittel else 0)
    b.kasten(heck-8.5,0,d+2.68,14.3,9.25,.12,STAHL)
    if b.mittel:
        for s in (-1,1):
            for i in range(7):
                b.kasten(heck-14+i*1.72,s*4.55,d+1.86,1.12,.08,.85,GLAS,.03)
            b.pfosten(heck-3,s*3.74,d+2.7,.98,.31,STAHL)
        b.kasten(heck-1.39,0,d+1.63,.085,2.65,.86,GLAS)
        b.kasten(heck-6,0,d+2.8,5,6.8,.16,HELL)
        b.pfosten(bug+5,0,d+.75,3.8,.09,HELL)
        b.stab((bug+5,-1.7,d+3.8),(bug+5,1.7,d+3.8),.065,HELL)
        b.pfosten(bug+5.8,0,d+.7,.58,1.15,STAHL,16)
    if b.nah:
        # Heckleiter und achtere Fensterteilung
        b.kasten(heck-.043,0,d-.1,.084,9.26,.78,STAHL)
        b.kasten(heck-.03,0,d-.51,.06,9.25,.09,HELL)
        b.kasten(heck-.03,0,d+.31,.06,9.25,.09,HELL)
        for s in (-1,1):
            b.stab((heck-1.31,-2.14+s*.46,d+.4),(heck-1.31,-2.14+s*.46,d+2.99),.048,HELL)
            b.kasten(heck-1.39,s*3.4,d+1.6,.15,1.12,.87,GLAS)
            b.kasten(heck-1.46,s*3.35,d+2.82,.3,1.96,.14,HELL)
            b.pfosten(heck-2,s*3.7,d+2.8,.46,.12,STAHL)
        for i in range(10):
            b.kasten(heck-1.31,-2.14,d+.55+i*.23,.08,1,.045,HELL)
        for i in range(7):
            b.kasten(heck-9.96,(i-3)*1.05,d+5.58,.08,.08,1.3,HELL)
        b.kasten(bug+5.8,0,d+1.53,1.92,.74,.54,STAHL)
        for s in (-1,1):
            b.stab((bug+5.8,0,d+1.55),(bug+3,s*2.82,d+1.15),.065,STAHL)
            b.pfosten(bug+4,s*2.8,d+1,.78,.26,STAHL)
            b.kasten(bug+4,s*2.8,d+1.76,.7,.7,.1,HELL)
        b.stab((bug+5,0,d+4.4),(bug+2.4,0,d+1.12),.04,STAHL)
    b.punkt('lampe_hinten',(heck-1,0,d+1.1))
    b.kasten(heck-1,0,d+.87,.2,.3,.86,HELL)
    b.kasten(heck-1,0,d+1.31,.27,.39,.3,GLAS)
    b.kasten(heck-12,0,d+3.35,2.4,2.26,1.45,STAHL)
    b.teil('steuerhaus',(heck-12,0,d+4))
    b.kasten(heck-12,0,d+4.44,4.2,7.8,1,HELL,.3 if b.mittel else 0)
    fenster(b,heck-12,0,d+5.58,4.07,7.66,1.31,9)
    b.kasten(heck-12,0,d+6.32,4.8,8.5,.18,HELL,.36 if b.mittel else 0)
    if b.mittel:
        for s in (-1,1):
            b.kasten(heck-12,s*4.48,d+4,.91,1.42,.15,HELL)
            reling(b,(heck-12.4,s*5.12,d+4),(heck-11.6,s*5.12,d+4),.93)
            b.stab((heck-12,s*3.24,d+4.35),(heck-12,s*4.8,d+4),.085,STAHL)
        for i in range(14):
            b.kasten(heck-9.9+i*.32,-3.65,d+3.96-i*.095,.34,.8,.07,HELL)
        reling(b,(heck-10,-4,d+4),(heck-5.5,-4,d+2.7),.91)
        if b.nah:
            b.kasten(heck-12,0,d+4.99,4.24,7.95,.16,STAHL,.23)
            b.kasten(heck-12,0,d+6.19,4.26,7.98,.16,STAHL,.23)
            for s in (-1,1):
                b.kasten(heck-12,s*4.29,d+2.99,9.1,.12,.58,HELL)
                b.kasten(heck-2.7,s*3.1,d+2.99,.16,2.2,.58,HELL)
    b.pfosten(heck-12,0,d+6.4,1,.087,STAHL,8 if b.mittel else 4)
    b.teil('radar',(heck-12,0,m['hoehe']-.09),'steuerhaus')
    b.kasten(heck-12,0,m['hoehe']-.09,.21,3.15,.18,HELL)

def laschbruecke(b,x,w,z,reihen):
    """Stahlgerüst zwischen den Feldern mit durchgehenden Laufstegen."""
    if not b.mittel:
        b.kasten(x,0,z+4,.55,2*w,7.8,STAHL)
        return
    b.kasten(x,0,z+1,.78,2*w,1.98,STAHL)
    hoehe = 8 if reihen < 24 else 11
    for h in range(5,hoehe+1,3):
        b.kasten(x,0,z+h,1.0,2*w,.34,HELL)
        if b.nah:
            for s in (-1,1):
                b.kasten(x+s*.43,0,z+h+.94,.08,2*w,.09,HELL)
    for i in range(reihen+1):
        y = (i-reihen/2)*2.46
        b.kasten(x,y,z+(hoehe+1.8)/2,.51,.22,hoehe-1.6,STAHL)
        if b.nah:
            if i%2 == 0:
                b.kasten(x,y,z+hoehe-.6,.86,.37,.31,HELL)
            if i%3 == 0:
                for k in range((hoehe-2)//3):
                    a, c = y, y+(-1 if i==reihen else 1)*2.46
                    b.stab((x,a,z+2+k*3),(x,c,z+5+k*3),.096,STAHL,4)
        if b.nah and i in (0,reihen):
            for k in range(12 if hoehe==11 else 8):
                b.kasten(x,y,z+2+k*.73,.66,.28,.09,HELL)


def lukendeckel(b,x,breite,d,nummer,abstand):
    for s,seite in ((1,'l'),(-1,'r')):
        y = s*breite/2
        b.teil(f'luke_{nummer:02d}_{seite}',(x,y,d+1.6))
        b.kasten(x,y,d+2.25,abstand-.8,breite-.1,1.3,STAHL)
        if b.mittel:
            b.kasten(x,y,d+2.91,abstand-.84,breite-.18,.05,HELL)
        if b.nah:
            for i in range(4):
                b.kasten(x+(i-1.5)*2.96,y,d+2.98,.16,breite-.45,.11,STAHL)
            for i in range(2):
                b.kasten(x+(i-.5)*8.8,y,d+3,.2,breite-.35,.15,STAHL)
            for t in (-1,1):
                for u in (-1,1):
                    b.kasten(x+t*5.61,y+u*(breite/2-.54),d+3.1,.28,.43,.33,STAHL)
    b.aktuell = 'Grund'


def deckshaus(b,x,d,h):
    b.kasten(x,0,d+15,13,35,30,HELL,1 if b.mittel else 0)
    b.kasten(x,0,d+4,14,50,8,HELL,1 if b.mittel else 0)
    b.kasten(x,0,d+29,15.5,59.8,2,HELL)
    b.kasten(x,0,d+31.7,14.4,58,3.8,HELL,.65 if b.mittel else 0)
    fenster(b,x,0,d+34.6,14.6,58.4,2.4,26)
    b.kasten(x,0,d+36.2,15.6,60.1,.94,HELL,.8 if b.mittel else 0)
    if b.mittel:
        for i in range(7):
            z = d+5+i*3.54
            b.kasten(x,0,z,13.7,36.1,.34,STAHL)
            for s in (-1,1):
                b.kasten(x,s*17.72,z+1.4,10.1,.55,1.62,GLAS)
                if b.nah:
                    for j in range(5):
                        b.kasten(x+(j-2)*2.1,s*17.8,z+1.4,.24,.53,1.63,HELL)
                    if s == 1:
                        for j in range(5):
                            b.kasten(x-6.55,(j-2)*4.5,z+1.4,.24,1.89,1.41,GLAS)
        for s in (-1,1):
            # Rettungsboot mit geneigtem Bug und Davits
            y = s*24
            b.kasten(x,y,d+8.8,12,5,1.8,STAHL)
            b.profil([[(a,y+v,z) for v,z in [(-w,d+9.4),(w,d+9.4),(w,d+11.5),
                      (w*.7,d+12.6),(-w*.7,d+12.6),(-w,d+11.5)]]
                      for a,w in ((x-6,.33),(x-4.9,1.7),(x+3.7,1.9),(x+5,1.2))],ROT)
            for a in (x-4,x+4):
                b.stab((a,y-s*2,d+9),(a,y+s*1.6,d+14),.32,HELL)
                b.stab((a,y+s*1.6,d+14),(a,y+s*1.6,d+11.2),.12,STAHL)
            if b.nah:
                for j in range(4):
                    b.kasten(x+(j-1.5)*1.6,y+s*1.72,d+11.6,.81,.21,.53,GLAS)
                b.ring(x-5.8,s*25,d+6,.45,.095,ROT)
                reling(b,(x-7,s*28,d+36.7),(x+7,s*28,d+36.7),1.1,1.8)
                b.stab((x-6,s*17.4,d+24),(x-6,s*28,d+28.1),.32,STAHL)
                for j in range(6):
                    b.kasten(x+6.6,s*(5+2*j),d+34.6,.31,.3,2.6,HELL)
                b.pfosten(x,s*13,d+36.6,2.6,.17,HELL)
                b.pfosten(x,s*13,d+39.2,1.3,1.05,HELL,16)
    b.pfosten(x,0,d+36.5,h-d-36.68,.37,STAHL)
    b.teil('radar',(x,0,h-.18))
    b.kasten(x,0,h-.18,.49,9.3,.36,HELL)
    b.aktuell = 'Grund'


def maschinenhaus(b,x,d):
    b.kasten(x,0,d+3,14,47,6,HELL,1 if b.mittel else 0)
    b.kasten(x,0,d+18,10,19,32,HELL,1 if b.mittel else 0)
    b.kasten(x,0,d+33,10.5,19.5,2.5,STAHL)
    if b.mittel:
        for s in (-1,1):
            b.kasten(x,s*11,d+16,8,4,19,HELL)
            for i in range(4):
                b.kasten(x,s*23.6,d+3.3,1.6,1,1.8,GLAS)
            for i in range(6):
                b.kasten(x,s*13.1,d+12+i*1.2,6,.25,.5,STAHL)
            reling(b,(x-5,s*21,d+6),(x+5,s*21,d+6),1.1)
            if b.nah:
                for i in range(3):
                    b.pfosten(x+(i-1)*2.2,s*4,d+34,1.8,.85,STAHL,12)
                b.kasten(x,s*9.6,d+28,7,.35,1.15,STAHL)
                b.stab((x,s*14,d+6),(x,s*21,d+12),.34,STAHL)
                b.kasten(x,s*21,d+12,1,1,1,HELL)


def a_klasse(b,m):
    l, w, d = m['laenge'], m['breite']/2, m['deck']
    bug, heck = -l/2, l/2
    stationen = [
        (bug,.24,7,37,.55),(bug+1,3,6,37,.46),(bug+4,8.3,4,36.7,.34),
        (bug+9,14,2.5,36.2,.37),(bug+16,19,1.7,35.6,.4),(bug+25,23,1,34.8,.5),
        (bug+36,26.8,.6,34,.64),(bug+48,29.3,.23,33.6,.74),
        (bug+66,w,0,d,.84),(bug+86,w,0,d,.91),(heck-92,w,0,d,.91),
        (heck-70,w,.36,d,.86),(heck-49,w,2.1,d,.76),(heck-31,w,4.7,d,.59),
        (heck-20,30.5,7.2,d,.43),(heck-11,29.9,10.1,d,.34),
        (heck-5,28.6,12.5,d,.32),(heck,26.4,14.4,d,.24)]
    if not b.mittel:
        stationen = [stationen[i] for i in (0,3,6,8,11,14,17)]
    rumpf(b,m,stationen)
    # Bugwulst und Wellenende
    b.profil([[(x,r*cos(tau*i/12),8+r*sin(tau*i/12)) for i in range(12)]
              for x,r in ((bug,.3),(bug+1.5,2.6),(bug+5,3.83),(bug+16,4.7))],ROT)
    if b.mittel:
        b.stab((heck-38,0,8.6),(heck-19,0,8.6),1.05,STAHL,12)
        b.kasten(heck-19,0,10,5.1,1.46,12,STAHL)
        if b.nah:
            for i in range(5):
                a = tau*i/5
                b.stab((heck-20,0,8.6),(heck-20,6.1*cos(a),8.6+6.1*sin(a)),1.42,STAHL,8)
    deckshaus(b,bug+m['bruecke']*l,d,m['hoehe'])
    maschinenhaus(b,bug+m['schornstein']*l,d)
    abstand = m['abstand']
    # Die Freiräume um die Aufbauten werden vom jeweiligen Mittelpunkt aus gemessen.
    bruecke = bug+m['bruecke']*l
    schornstein = bug+m['schornstein']*l
    vor = m['felder_vorn']
    mitte = m['felder_mitte']
    abschnitte = [(bruecke-8.5-vor*abstand,vor),
                  ((bruecke+schornstein-mitte*abstand)/2,mitte),
                  (schornstein+8.5,m['felder']-vor-mitte)]
    b.sperren = [(bruecke-7.8,bruecke+7.8),(schornstein-7.7,schornstein+7.7)]
    felder = []
    positionen = [start+(i+.5)*abstand for start,n in abschnitte for i in range(n)]
    for i,x in enumerate(positionen):
        reihen = {0:10,1:16,2:20,3:22,len(positionen)-1:20}.get(i,m['reihen'])
        felder.append((x,reihen))
        breite = reihen*1.23
        b.kasten(x,0,d+.8,abstand-.8,breite*2,1.6,STAHL)
        lukendeckel(b,x,breite,d,i+1,abstand)
        laschbruecke(b,x+abstand/2,breite,d,reihen)
    ladeplaetze(b,m,felder,d+3.1,2.46,m['lagen'])
    b.plaetze = [[2*nr+k,reihe,lage,round(x+(k-.5)*6.1,3),y,z]
                 for nr,reihe,lage,x,y,z in b.plaetze for k in range(2)]
    for s,seite in ((1,'links'),(-1,'rechts')):
        poller(b,bug+8,s*6.8,36.45,'bug_'+seite,2.5)
        poller(b,heck-5,s*23,d,'heck_'+seite,2.5)
        b.punkt('lampe_vorn_'+seite,(bug+7,s*5.6,38.8))
        b.kasten(bug+7,s*5.6,37.7,1,1,2.2,HELL)
        if b.mittel:
            b.kasten(bug+6,s*7.9,28.2,5.4,2.5,4.9,STAHL)
            b.kasten(bug+5.9,s*9.1,28,2.8,.42,3.6,ROT)
            b.kasten(bug+9,s*7.2,37.3,4.3,2.2,1.5,STAHL)
            b.kasten(heck-2,s*20,d+1.5,3.8,6,3,STAHL)
            b.kasten(heck-1,s*20,d+2.8,1.9,7,.42,HELL)
            reling(b,(bug+3,s*4,36.6),(bug+11,s*14,36.3),1.2)
            reling(b,(heck-8,s*26,d),(heck-2,s*24,d),1.15)
            if b.nah:
                for i in range(5):
                    b.kasten(heck-.19,s*(10+2*i),d-2,.35,1.26,.74,GLAS)
                for i in range(6):
                    b.kasten(bug+6+i*.63,s*7.3,37.9,.26,2,.52,HELL)
                for j in range(8):
                    b.kasten(bug+85+j*2.7,s*(w-.18),d-3.6,1.16,.34,.83,GLAS)
    if b.nah:
        for s in (-1,1):
            # Seitengänge, Ankertaschen und die Einzüge am Spiegel
            reling(b,(bug+66,s*30.55,d),(heck-20,s*30.28,d),1.1,2.1)
            for x in (bug+73,bug+111,heck-89,heck-55):
                b.kasten(x,s*30.68,d-1.7,2.9,.13,.86,STAHL)
                b.kasten(x,s*30.71,d-1.3,3.1,.08,.19,HELL)
                b.kasten(x,s*30.64,d-3.8,.34,.17,3.8,STAHL)
            for j in range(4):
                b.kasten(heck-.17,s*(3+1.6*j),d-4.1,.31,1.1,1.09,GLAS)
            for i in range(6):
                b.kasten(heck-4-i*1.35,s*24,d+1.08,.12,.43,1.75,HELL)
            b.kasten(heck-7.5,s*24,d+1.91,8,.45,.2,HELL)
            b.kasten(heck-7.5,s*24,d+1,8,.45,.12,STAHL)
            for i in range(8):
                b.kasten(bug+4+i*.67,s*6.8,36.6+i*.1,.38,1.56,.22,STAHL)
            b.stab((bug+4,s*6.2,36.9),(bug+10,s*7.7,37.3),.15,HELL)
            b.stab((bug+6,s*8,27),(bug+5.1,s*9,29.3),.48,STAHL)
        b.kasten(heck-1,0,d+.6,1.56,36,1.22,STAHL)
        b.pfosten(heck-5,0,d,4.7,.45,HELL)
        b.stab((heck-5,-3,d+4.4),(heck-5,3,d+4.4),.15,HELL)
    b.punkt('lampe_hinten',(heck-2,0,d+3))
    b.kasten(heck-2,0,d+1.5,.65,.65,3,HELL)
    b.pfosten(bug+8,0,36.2,11.1,.49,HELL,8 if b.mittel else 4)
    if b.mittel:
        b.stab((bug+8,-4,43),(bug+8,4,43),.19,HELL)
        for s in (-1,1):
            b.stab((bug+8,0,45),(bug+5,s*5,36.9),.09,STAHL)
