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
        ringe.append([(x,y,h) for y,h in rechte]+[(x,-y,h) for y,h in reversed(rechte)])
    n = len(rechte)
    farben = [ROT]*(n-3) + [FARBE,STAHL,STAHL] if b.mittel else [ROT,FARBE,STAHL]
    streifen = farben+farben[::-1]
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
        b.profil(schnitte,FARBE,[farben+[STAHL]*4+farben[::-1]]*(len(schnitte)-1))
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
        for s in (-1,1):
            b.stab((heck-1.42,s*.46,d+.4),(heck-1.42,s*.46,d+2.99),.048,HELL)
            b.kasten(heck-1.3,s*2.7,d+1.6,.15,1.12,.87,GLAS)
            b.kasten(heck-1.46,s*3.35,d+2.82,.3,1.96,.14,HELL)
            b.pfosten(heck-2,s*3.7,d+2.8,.46,.12,STAHL)
        for i in range(10):
            b.kasten(heck-1.42,0,d+.55+i*.23,.08,1,.045,HELL)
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
    b.kasten(heck-12,0,d+6.32,4.52,8.12,.18,HELL,.36 if b.mittel else 0)
    if b.mittel:
        for s in (-1,1):
            b.kasten(heck-12,s*4.48,d+4,.91,1.42,.15,HELL)
            reling(b,(heck-12.4,s*5.12,d+4),(heck-11.6,s*5.12,d+4),.93)
            b.stab((heck-12,s*3.24,d+4.35),(heck-12,s*4.8,d+4),.085,STAHL)
        for i in range(9):
            b.kasten(heck-9.9+i*.27,-3.65,d+3.93-i*.147,.28,.8,.07,HELL)
        reling(b,(heck-10,-4,d+4),(heck-7.5,-4,d+2.7),.91)
    b.pfosten(heck-12,0,d+6.4,1,.087,STAHL,8 if b.mittel else 4)
    b.teil('radar',(heck-12,0,m['hoehe']-.09),'steuerhaus')
    b.kasten(heck-12,0,m['hoehe']-.09,.21,3.15,.18,HELL)
