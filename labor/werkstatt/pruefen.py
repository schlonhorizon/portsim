"""Liest die tatsächlich exportierten GLB-Daten samt Hierarchie."""
import json
import struct
from math import hypot, radians, tan
import numpy as np
from mathutils import Matrix, Quaternion, Vector

BUDGET = {
    'fahrzeug': (15000, 3000, 500, 3),
    'geraet': (40000, 8000, 1000, 4),
    'klein': (30000, 6000, 800, 4),
    'gross': (80000, 15000, 2000, 5),
}


def pruefe(wahr, grund):
    if not wahr:
        raise ValueError(grund)


def glb(datei):
    daten = datei.read_bytes()
    pruefe(len(daten) <= 5000000, "GLB über 5 MB")
    magic, version, laenge, n, typ = struct.unpack_from('<4sIII4s', daten)
    pruefe((magic, version, laenge, typ) == (b'glTF', 2, len(daten), b'JSON'), "GLB-Kopf")
    doc = json.loads(daten[20:20+n])
    pruefe(daten[24+n:28+n] == b'BIN\0', "BIN fehlt")
    block = daten[28+n:]

    def lesen(i):
        a = doc['accessors'][i]
        v = doc['bufferViews'][a['bufferView']]
        typ = {5126:'<f4', 5125:'<u4', 5123:'<u2', 5121:'u1'}[a['componentType']]
        dim = {'SCALAR':1, 'VEC3':3}[a['type']]
        offset = v.get('byteOffset', 0) + a.get('byteOffset', 0)
        return np.frombuffer(block, typ, a['count']*dim, offset).reshape(-1, dim)

    knoten, flaechen, materialien = {}, [], set()
    dreiecke = 0

    def besuch(i, welt, parent):
        nonlocal dreiecke
        node = doc['nodes'][i]
        name = node['name']
        pruefe(name not in knoten, f"Doppelter Knoten {name}")
        x,y,z,w = node.get('rotation', [0,0,0,1])
        lokal = Matrix.LocRotScale(Vector(node.get('translation', [0]*3)),
                                   Quaternion((w,x,y,z)), Vector(node.get('scale', [1]*3)))
        if 'matrix' in node:
            lokal = Matrix(np.array(node['matrix']).reshape(4,4).T)
        welt = welt @ lokal
        pos = welt.translation
        knoten[name] = dict(pos=[pos.x, -pos.z, pos.y], parent=parent, netz='mesh' in node)
        if 'mesh' in node:
            for prim in doc['meshes'][node['mesh']]['primitives']:
                pruefe(prim.get('mode',4) == 4, "Dreiecke erwartet")
                materialien.add(doc['materials'][prim['material']]['name'])
                v = lesen(prim['attributes']['POSITION'])
                idx = lesen(prim['indices']).ravel() if 'indices' in prim else np.arange(len(v))
                pruefe(len(idx)%3 == 0 and idx.max() < len(v), "Ungültige Indizes")
                dreiecke += len(idx)//3
                p = v[idx] @ np.array(welt.to_3x3()).T + np.array(pos)
                flaechen.append(np.stack((p[:,0], -p[:,2], p[:,1]), axis=1))
        for kind in node.get('children', []):
            besuch(kind, welt, name)

    for i in doc['scenes'][doc['scene']]['nodes']:
        besuch(i, Matrix.Identity(4), None)
    v = np.concatenate(flaechen)
    pruefe(np.isfinite(v).all(), "Ungültige Koordinaten")
    return v, knoten, dreiecke, sorted(materialien)


def messen(datei, brief, bau, stufe, klasse):
    v, knoten, tris, mat = glb(datei)
    budget = BUDGET[klasse]
    pruefe(tris <= budget[stufe], f"{tris} Dreiecke > {budget[stufe]}")
    pruefe(len(mat) <= budget[3], f"Zu viele Materialien {mat}")
    pruefe("Firmenfarbe" in mat, "Farbfläche fehlt")
    unten, oben = v.min(axis=0), v.max(axis=0)
    pruefe(abs(unten[2]) < .001, "Boden oder Kiel versetzt")
    masse = brief['masse']
    # Der Greifrahmen ist breiter als die Fahrspur. Die Breite des Geräts
    # wird zwischen den Außenflanken der Vorderräder gemessen.
    gemessen = oben-unten
    if 'spreader_breite_min' in masse:
        pruefe(abs(gemessen[1]-masse['spreader_breite_min']['wert']) < .002, "Greifrahmenbreite")
        gemessen[1] = np.ptp(v[v[:,2] < masse['spreader_hoehe_min']['wert'],1])
        pruefe(abs(knoten['ladepunkt']['pos'][2]-masse['spreader_hoehe_min']['wert']) < .001, "Greifhöhe")
        pruefe(abs(knoten['fahrersitz']['pos'][2]-masse['sitzhoehe_kabine']['wert']) < .001, "Sitzhöhe")
        for achse,rad in (('vorn','rad_antrieb_links'),('hinten','lenkung_links')):
            position = knoten[rad]['pos'][1]
            if achse == 'vorn':
                position = (position+knoten['rad_zwilling_links']['pos'][1])/2
            pruefe(abs(2*position-masse['spurweite_'+achse]['wert']) < .001, f"Spurweite {achse}")
        pruefe(abs(abs(knoten['lenkung_links']['pos'][0]-knoten['drehachse']['pos'][0])-masse['radstand']['wert']) < .001, "Radstand")
    for name, ist in zip(('laenge','breite','hoehe'), gemessen):
        soll = masse[name]['wert']
        pruefe(abs(ist-soll) < .002, f"{name} {ist:.4f} statt {soll} ({unten}, {oben})")
    for name in brief['pflichtpunkte']:
        pruefe(name in knoten and name in bau.punkte, f"Fehlender Punkt {name}")
    for name, (pos, parent) in {**bau.teile, **bau.punkte}.items():
        pruefe(name in knoten, f"Knoten fehlt {name}")
        eintrag = knoten[name]
        pruefe(eintrag['parent'] == parent and np.linalg.norm(np.array(eintrag['pos'])-pos) < .001,
               f"Drehpunkt oder Elternteil falsch {name}")
        pruefe(eintrag['netz'] == (name in bau.netze), f"Geometrie fehlt {name}")
        pruefe(name == 'Grund' or np.all(np.array(pos) >= unten-.002) and np.all(np.array(pos) <= oben+.002), f"Außerhalb {name}")
    for teil in brief['bauteile']:
        for name in teil.get('knoten', []):
            pruefe(name in bau.teile, f"Bauteil fehlt {name}")
    result = dict(dreiecke=tris, materialien=mat, bytes=datei.stat().st_size,
                  masse=np.round(oben-unten, 4).tolist(), knoten=knoten)
    if 'spreader_breite_min' in masse:
        result['fahrzeugbreite'] = round(float(gemessen[1]),4)
        result['greifrahmenbreite'] = result['masse'][1]
    if 'wendekreis' in masse and 'lenkwinkel' in masse:
        achse = knoten['drehachse']['pos'][0]
        rad = knoten['lenkung_links']['pos']
        spur = abs(rad[1])
        abstand = abs(rad[0]-achse)
        radius = abstand/tan(radians(masse['lenkwinkel']['wert'])) + spur
        pruefe(radius > 0, "Ungültiger Lenkradius")
        result['wendekreis'] = round(2*hypot(abstand, radius+spur+masse['reifenbreite']['wert']/2),3)
        result['lenkwinkel'] = [round(np.degrees(np.arctan(abstand/(radius+s*spur))),2) for s in (-1,1)]
        pruefe(abs(result['wendekreis']-masse['wendekreis']['wert']) < .005, "Wendekreis")
    if 'wendekreis' in masse and 'lenkwinkel' not in masse:
        raise ValueError("Für den Wendekreis fehlen Lenkwinkel und Reifengeometrie")
    if hasattr(bau,'sperren'):
        felder = []
        for name,(v_luke,_,_) in bau.netze.items():
            if not name.startswith('luke_') or not name.endswith('_l'):
                continue
            x = np.asarray(v_luke)[:,0]
            felder.append((x.min(),x.max()))
        pruefe(len(felder) == masse['felder']['wert'], "Feldzahl")
        for a,b in felder:
            pruefe(b-a >= 12.192, "Luke kürzer als ein 40-Fuß-Container")
            pruefe(all(b < u or a > w for u,w in bau.sperren), "Luke überlappt Aufbau")
        pruefe(all(b < c for (_,b),(c,_) in zip(felder,felder[1:])), "Luken überlappen")
        result['luken'] = len(felder)*2
    if 'tiefgang' in masse:
        pruefe(abs(knoten['wasserlinie']['pos'][2]-masse['tiefgang']['wert']) < .001, "Wasserlinie")
    return result
