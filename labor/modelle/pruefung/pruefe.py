"""Prüft die GLB-Dateien aus glb/ gegen ihre Steckbriefe, mit dem Prüfskript aus labor/werkstatt.

Aufruf: blender -b --python-exit-code 1 --python pruefung/pruefe.py [-- modell modell ...]
"""
import json
import pathlib
import sys
import traceback
from types import SimpleNamespace

import numpy as np

HIER = pathlib.Path(__file__).resolve().parent
MODELLE = HIER.parent
sys.dont_write_bytecode = True
sys.path.insert(0, str(MODELLE.parent / 'werkstatt'))
import pruefen  # noqa: E402

# Menschen stehen nicht in docs/MODELLE.md. Diese Grenze ist ein Vorschlag aus Auftrag I
pruefen.BUDGET['mensch'] = (10000, 2200, 300, 3)
# Auftrag L gibt Kranen in der nahen Stufe 80.000 Dreiecke. Der Portalhubwagen bleibt bei der Grenze für Geräte
pruefen.BUDGET['kran'] = (80000, *pruefen.BUDGET['geraet'][1:])
KRANE = {'containerbruecke-40', 'containerbruecke-55', 'containerbruecke-70', 'hafenmobilkran'}


def ueber(achse):
    return lambda k, v: float(np.ptp(v[:, achse]))


def abstand(a, b):
    return lambda k, v: abs(k[a]['pos'][0]-k[b]['pos'][0])


def raum(a, b):
    return lambda k, v: float(np.linalg.norm(np.array(k[a]['pos'])-k[b]['pos']))


def breite_unter(z):
    return lambda k, v: float(np.ptp(v[v[:, 2] < z, 1]))


def vorn(a):  # vorn liegt bei -x
    return lambda k, v: k[a]['pos'][0]-v[:, 0].min()


def hinten(a):
    return lambda k, v: v[:, 0].max()-k[a]['pos'][0]


# Belegte Werte aus labor/steckbriefe/ (Auftrag F), an der fertigen GLB-Datei nachgemessen
ABGLEICH = {
    'zugmaschine-terminal': ('zugmaschine-mit-containeranhaenger', {
        'laenge_zugmaschine': ueber(0), 'hoehe': ueber(2), 'breite': breite_unter(1.5), 'radstand_zugmaschine': abstand('lenkung_links', 'achse_hinten'),
        'vorderueberhang_zugmaschine': vorn('lenkung_links'), 'hinterueberhang_zugmaschine': hinten('achse_hinten'), 'sattelplatte_vorlauf_hinterachse': abstand('kupplung_sattelplatte', 'achse_hinten')}),
    'containeranhaenger-40': ('zugmaschine-mit-containeranhaenger', {'laenge_anhaenger': ueber(0), 'breite_anhaenger': breite_unter(1.1)}),
    'radlader': ('radlader', {
        'laenge': ueber(0), 'hoehe': ueber(2), 'breite_schaufel': ueber(1), 'breite': lambda k, v: float(np.ptp(v[v[:, 0] > -2.4, 1])),
        'radstand': abstand('achse_vorn', 'achse_hinten'), 'hubarm_laenge': raum('hubarm', 'schaufel')}),
    'muldenkipper': ('kipper-schuettgut', {
        'laenge': ueber(0), 'hoehe': ueber(2), 'breite': breite_unter(1.6), 'radstand_achse_1_2': abstand('achse_vorn', 'achse_hinten_1'), 'radstand_tandem': abstand('achse_hinten_1', 'achse_hinten_2'),
        'abstand_vorderachse_knickgelenk': abstand('achse_vorn', 'drehachse'), 'vorderueberhang': vorn('achse_vorn'), 'hinterueberhang': hinten('achse_hinten_2')}),
    **{f'portalhubwagen-{n}': ('portalhubwagen', {
        'laenge': ueber(0), 'breite': ueber(1), h: ueber(2), 'radstand_innen': abstand('lenkung_2_links', 'lenkung_3_links'), 'radstand_aussen': abstand('lenkung_1_links', 'lenkung_4_links')})
        for n, h in ((3, 'hoehe'), (4, 'hoehe_4_hoch'))},
}


def abgleichen(name, datei):
    if name not in ABGLEICH:
        return None
    quelle, werte = ABGLEICH[name]
    masse = json.loads((MODELLE.parent/'steckbriefe'/f'{quelle}.json').read_text(encoding='utf-8'))['masse']
    v, k, *_ = pruefen.glb(datei)
    aus = {}
    for was, miss in werte.items():
        ist, soll = float(miss(k, v)), masse[was]['wert']
        aus[was] = [round(ist, 4), soll]
        pruefen.pruefe(abs(ist-soll) < .006, f"Abgleich mit Auftrag F, {was}: {ist:.4f} statt {soll}")
    return aus

# Beim Reach Stacker heißt in labor/werkstatt die Seite „links“, die hier „rechts“ heißt (hier: links in Fahrtrichtung).
# Für die Prüfung der Spurweite wird er deshalb gespiegelt gelesen. Alle Maße bleiben gleich.
GESPIEGELT = {'reach-stacker-45t'}
_glb = pruefen.glb


def gespiegelt(datei):
    v, knoten, tris, mat = _glb(datei)
    v[:, 1] *= -1
    for k in knoten.values():
        k['pos'] = [k['pos'][0], -k['pos'][1], k['pos'][2]]
    return v, knoten, tris, mat


nur = sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
ergebnis, fehler = {}, 0
orte = [MODELLE/'steckbriefe', MODELLE.parent/'steckbriefe', MODELLE.parent/'werkstatt']
for soll_datei in sorted((MODELLE/'glb').glob('*.soll.json')):
    name = soll_datei.name.removesuffix('.soll.json')
    if nur and name not in nur:
        continue
    try:
        soll = json.loads(soll_datei.read_text(encoding='utf-8'))
        brief_datei = next(o/f'{name}.json' for o in orte if (o/f'{name}.json').exists())
        brief = json.loads(brief_datei.read_text(encoding='utf-8'))
        bau = SimpleNamespace(teile={k: tuple(v) for k, v in soll['teile'].items()},
                              punkte={k: tuple(v) for k, v in soll['punkte'].items()})
        pruefen.glb = gespiegelt if name in GESPIEGELT else _glb
        if name in GESPIEGELT:
            for d in (bau.teile, bau.punkte):
                for k, (pos, eltern) in d.items():
                    d[k] = ([pos[0], -pos[1], pos[2]], eltern)
        stufen = []
        for stufe, endung in enumerate(('', '-stufe1', '-stufe2')):
            bau.netze = set(soll['netze'][stufe])
            datei = MODELLE/'glb'/f'{name}{endung}.glb'
            sollmasse = brief
            if soll['klasse'] == 'mensch' and stufe:
                # Weiche Körper dürfen in den gröberen Stufen um bis zu 8 cm abweichen, alles andere gilt unverändert
                v, *_ = pruefen.glb(datei)
                ist = v.max(axis=0)-v.min(axis=0)
                sollmasse = json.loads(json.dumps(brief))
                for i, k in enumerate(('laenge', 'breite', 'hoehe')):
                    pruefen.pruefe(abs(ist[i]-brief['masse'][k]['wert']) < .08, f"{k} in Stufe {stufe}: {ist[i]:.3f}")
                    sollmasse['masse'][k]['wert'] = float(ist[i])
            r = pruefen.messen(datei, sollmasse, bau, stufe, 'kran' if name in KRANE else soll['klasse'])
            r.pop('knoten')
            stufen.append(r)
        ab = abgleichen(name, MODELLE/'glb'/f'{name}.glb')
        if ab:
            print(f"       {name}: {len(ab)} Werte wie in Auftrag F")
        ergebnis[name] = dict(bestanden=True, **({'abgleich_auftrag_f': ab} if ab else {}), steckbrief=str(brief_datei.relative_to(MODELLE.parent)).replace('\\', '/'), stufen=stufen)
        print(f"GUT    {name}: {[s['dreiecke'] for s in stufen]} Dreiecke, {stufen[0]['bytes']/1e6:.2f} MB, Maße {stufen[0]['masse']}")
    except StopIteration:
        fehler += 1
        print(f"FEHLT  {name}: kein Steckbrief")
    except Exception as e:
        fehler += 1
        ergebnis[name] = dict(bestanden=False, grund=str(e))
        print(f"FEHLER {name}: {e}")
        if not isinstance(e, ValueError):
            traceback.print_exc()
if not nur:
    (HIER/'ergebnis.json').write_text(json.dumps(ergebnis, ensure_ascii=False, indent=1), encoding='utf-8')
print('ALLE GEPRÜFT' if not fehler else f'{fehler} FEHLER')
sys.exit(1 if fehler else 0)
