"""Fahrzeuge mit getrennten Rad-, Lenk- und Ladegruppen."""
from math import cos, sin, tau
from bausteine import FARBE, STAHL, GLAS, HELL, ROT


def rad(b, name, x, y, r, breite, parent, lenkbar=False):
    seite = 1 if y > 0 else -1
    pos = (x,y,r)
    if lenkbar:
        parent = 'lenkung_' + name
        b.teil(parent, pos)
    b.teil('rad_'+name, pos, parent)
    n = 24 if b.nah else 12 if b.mittel else 8
    # Reifenflanken, Felgenbett und Nabe
    def scheibe(u, v, radius, farbe):
        b.stab((x,y+u*seite,r),(x,y+v*seite,r),radius,farbe,n)
    t = breite/2
    scheibe(-t,t,r,STAHL)
    if b.mittel:
        scheibe(t,t+.008,r*.61,GLAS)
    if b.nah:
        scheibe(t+.008,t+.016,r*.48,STAHL)
        scheibe(t+.016,t+.062,r*.26,GLAS)
        scheibe(t+.062,t+.065,r*.17,STAHL)
        for i in range(10):
            a = tau*i/10
            px, pz = x+r*.35*cos(a), r+r*.35*sin(a)
            b.stab((px,y+(t+.016)*seite,pz),(px,y+(t+.036)*seite,pz),.022,GLAS,6)


def achse(b, name, x, spur, r, breite, parent='Grund', lenkbar=False):
    b.aktuell = parent
    if b.nah:
        b.kasten(x,0,r,.18,2*spur,.18)
    for s, suffix in ((1,'links'),(-1,'rechts')):
        rad(b, name+suffix, x, spur*s, r, breite, parent, lenkbar)
    b.aktuell = parent


def container(b, x, z, l, w, h):
    b.teil('ladung',(x,0,z),'auflieger')
    if not b.mittel:
        b.kasten(x,0,z+h/2,l,w,h,ROT)
        return
    b.kasten(x,0,z+h/2,l-.09,w-.09,h-.14,ROT)
    for s in (-1,1):
        for k in (0,1):
            b.kasten(x,s*(w/2-.055),z+.07+k*(h-.14),l,.11,.14,ROT)
        for t in (-1,1):
            px = x+t*(l/2-.075)
            b.kasten(px,s*(w/2-.06),z+h/2,.15,.12,h,ROT)
            if b.nah:
                for k in (0,1):
                    b.kasten(px,s*(w/2-.06),z+.09+k*(h-.18),.15,.12,.18,STAHL)
        if b.nah:
            for i in range(42):
                b.kasten(x+(i-20.5)*.28,s*(w/2-.025),z+h/2,.11,.048,h-.28,ROT)
            # Türblatt mit Scharnieren und zwei Verriegelungsstangen
            b.kasten(x+l/2-.041,s*w/4,z+h/2,.05,w/2-.12,h-.23,ROT)
            for i in (.32,.93):
                y = s*i
                b.pfosten(x+l/2-.019,y,z+.13,h-.26,.018,STAHL)
                b.kasten(x+l/2-.017,y-s*.08,z+.87,.035,.23,.05,GLAS)
            for i in (.33,1.08,1.83,2.31):
                b.kasten(x+l/2-.035,s*(w/2-.13),z+i,.07,.17,.07,STAHL)
    if b.nah:
        for i in range(8):
            b.kasten(x-l/2+.026,(i-3.5)*.28,z+h/2,.048,.12,h-.28,ROT)
        for i in range(28):
            b.kasten(x+(i-13.5)*.42,0,z+h-.04,.24,w-.25,.05,ROT)


def kabine(b, m):
    w, h = m['kabinenbreite'], m['kabinenhoehe']
    if not b.mittel:
        b.kasten(1.185,0,2.33,2.37,w,2*(h-2.33),FARBE)
        b.kasten(.19,0,.8,.38,w,.95,FARBE)
        b.kasten(.38,0,2.51,.76,w+.01,.78,STAHL)
        for s,seite in ((1,"links"),(-1,"rechts")):
            b.punkt("lampe_vorn_"+seite,(.014,s*.97,.82))
            b.kasten(.32,s*(m["breite"]/2-.085),2.42,.15,.17,.55,STAHL)
        b.punkt("fahrersitz",(.99,.52,1.78))
        return
    # Schräg gestellte Scheibe, abgerundete Ecken, Dachspoiler
    def ring(vorn, hinten, z, breite):
        d = breite/2
        return [(vorn+.16,-d,z),(hinten-.12,-d,z),(hinten,-d+.12,z),
                (hinten,d-.12,z),(hinten-.12,d,z),(vorn+.16,d,z),(vorn,d-.16,z),(vorn,-d+.16,z)]
    b.profil([ring(.015,2.37,1.16,w),ring(.05,2.37,2.06,w),
              ring(.21,2.37,3.04,w-.12),ring(.39,2.37,h,w-.22)], FARBE)
    b.kasten(.205,0,.73,.39,w,.75,FARBE,.1)
    if b.mittel:
        b.profil([ring(.35,2.1,h-.07,2.2),ring(.99,2.14,h+.09,2.02),
                  ring(1.82,2.21,h+.27,1.88)],FARBE)
    b.kasten(.84,0,1.06,1.54,1.26,.45)
    b.kasten(.03,0,1.22,.052,1.47,1.31,STAHL)
    b.kasten(.068,0,2.04,.1,1.92,.1,GLAS)
    b.profil([ring(.035,.46,2.10,w-.02),ring(.184,.46,2.99,w-.12)],GLAS)
    b.kasten(.31,0,3.057,.34,2.33,.105,STAHL,.11)
    if b.nah:
        b.kasten(1.74,0,3.751,.28,1.06,.023,STAHL,.11)
        b.kasten(.025,0,.47,.045,.58,.13,GLAS)
        for i in range(8):
            b.kasten(.015,0,.68+i*.155,.026,1.43,.045,GLAS)
        for s in (-1,1):
            b.stab((.04,s*.86,2.14),(.067,s*.09,2.30),.015,STAHL)
            b.kasten(.35,s*1.12,2.59,.05,.1,.79,FARBE)
    for s, seite in ((1,'links'),(-1,'rechts')):
        b.punkt('lampe_vorn_'+seite,(.014,s*.97,.82))
        b.kasten(.077,s*1.024,.82,.14,.37,.45,STAHL)
        b.kasten(.015,s*1.024,.83,.028,.23,.09,GLAS)
        if b.mittel:
            for j in (-1,1):
                b.stab((.021,s*1.024,.68),(.021,s*(1.024+j*.135),1.01),.02,GLAS)
            b.kasten(.81,s*1.213,2.59,.85,.063,.76,STAHL,.027)
            b.kasten(.83,s*1.235,2.62,.76,.03,.66,GLAS,.013)
            b.kasten(1.38,s*1.251,1.73,.27,.03,.06,STAHL)
            if b.nah:
                b.stab((.58,s*1.261,2.25),(1.24,s*1.261,2.37),.02,FARBE)
                b.stab((.36,s*1.261,2.13),(.67,s*1.261,1.17),.012,STAHL)
                b.stab((.67,s*1.261,1.17),(1.46,s*1.261,1.26),.012,STAHL)
                b.kasten(.46,s*1.261,1.48,.18,.035,.086,GLAS)
            b.kasten(.53,s*1.17,.54,.42,.16,.28,STAHL)
            b.kasten(.51,s*1.17,.37,.46,.16,.06,GLAS)
            b.kasten(1.44,s*1.247,1.86,.017,.017,1.29,STAHL)
            b.kasten(2.42,s*1.14,2.32,.21,.08,2.08,FARBE)
            for z in (2.12,2.68):
                b.stab((.4,s*1.13,z),(.32,s*1.42,z),.036)
        b.kasten(.32,s*(m['breite']/2-.085),2.42,.15,.17,.55,STAHL,.04 if b.mittel else 0)
        if b.nah:
            b.kasten(.402,s*1.395,2.42,.02,.15,.47,GLAS)
            for i in range(10):
                a, c = i*tau/20, (i+1)*tau/20
                p = lambda t:(m['vorderachse']+.615*cos(t),s*1.19,.53+.615*sin(t))
                b.stab(p(a),p(c),.064,FARBE)
    b.punkt('fahrersitz',(.99,.52,1.78))


def sattelzug(b,m):
    vorn = m['vorderachse']
    hinten = vorn+m['radstand']
    x = hinten-m['sattelversatz']
    z = m['aufsattelhoehe']
    b.punkt('drehachse',(hinten,0,.53))
    b.punkt('kupplung',(x,0,z))
    b.kasten(3.2,0,.8,5.25,.84,.32)
    if b.mittel:
        b.kasten(x,0,z-.08,.84,.93,.16,STAHL,.12)
    kabine(b,m)
    achse(b,'',vorn,1.02,.53,m['reifenbreite'],lenkbar=True)
    achse(b,'antrieb_',hinten,1.02,.53,.315)
    if b.mittel:
        b.kasten(4.44,0,1.01,.92,.81,.1)
        for s in (-1,1):
            b.kasten(3.27,s*.88,.68,1.49,.62,.65,GLAS,.1)
            b.kasten(3.28,s*.96,.67,1.52,.52,.52,FARBE,.08)
            b.kasten(hinten,s*.94,1.08,1.24,.58,.07)
            if b.nah:
                rad(b,'zwilling_'+str(s),hinten,s*.68,.53,.315,'Grund')
                b.aktuell = 'Grund'
                for i in range(3):
                    b.kasten(3.28,s*1.224,.53+i*.14,1.52,.018,.02,STAHL)
                b.kasten(hinten+.6,s*.93,.67,.06,.55,.72)
    b.teil('auflieger',(x,0,z))
    start = x-m['zapfen']
    ende = m['laenge']
    platte = z+m['bauhoehe']
    b.punkt('ladepunkt',(start+m['containerlaenge']/2,0,platte))
    for s in (-1,1):
        b.kasten((start+ende)/2,s*.47,platte-.065,ende-start-.08,.17,.13)
        if b.mittel:
            b.kasten((start+ende+2.6)/2,s*.47,platte-.22,ende-start-2.68,.125,.23)
        b.kasten(start+3.68,s*.51,.75,.22,.21,.92)
        if b.mittel:
            b.kasten(start+3.68,s*.51,.34,.37,.31,.06)
            for zz in (.46,.74):
                b.kasten(start+5.25,s*1.12,zz,3.45,.065,.09,GLAS)
            for i in range(4):
                b.kasten(start+3.59+i*1.1,s*1.12,.87,.084,.085,.69)
    for pos in (start+.08,start+m['containerlaenge']-.08):
        b.kasten(pos,0,platte-.075,.15,2.44,.15)
        if b.nah:
            for s in (-1,1):
                b.kasten(pos,s*1.14,platte-.045,.19,.16,.09,GLAS)
    if b.nah:
        for i in range(8):
            b.kasten(start+2.9+i*1.25,0,platte-.19,.11,1.92,.17)
        for s in (-1,1):
            b.kasten(ende-2.1,s*.61,platte-.23,3.2,.11,.14,GLAS)
    mitte = x+m['aggregatabstand']
    for i, pos in enumerate((mitte-m['achsabstand1'],mitte,mitte+m['achsabstand2'])):
        achse(b,'auflieger'+str(i)+'_',pos,1.015,.5,.385,'auflieger')
        if b.mittel:
            for s in (-1,1):
                b.kasten(pos,s*.98,1.06,1.16,.5,.07)
    b.kasten(ende-.08,0,.49,.12,2.44,.21,STAHL)
    for s, seite in ((1,'links'),(-1,'rechts')):
        if b.mittel:
            b.kasten(ende-.07,s*.69,.82,.11,.13,.61)
        b.punkt('lampe_hinten_'+seite,(ende,s*.95,.5))
        b.kasten(ende-.02,s*.95,.5,.04,.43,.13,ROT)
        if b.nah:
            b.kasten(ende-.012,s*.77,.5,.023,.09,.11,GLAS)
            b.kasten(ende-.016,s*1.15,.5,.031,.04,.12,GLAS)
            b.kasten(ende-1.37,s*.93,.57,.07,.5,.88)
    container(b,start+m['containerlaenge']/2,platte,m['containerlaenge'],m['containerbreite'],m['containerhoehe'])
