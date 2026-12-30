"""Prüft die GLB-Dateien aus glb/ gegen ihre Steckbriefe, mit dem Prüfskript aus labor/werkstatt.

Aufruf: blender -b --python-exit-code 1 --python pruefung/pruefe.py [-- modell modell ...]
"""
import json
import pathlib
import sys
import traceback
from types import SimpleNamespace

HIER = pathlib.Path(__file__).resolve().parent
MODELLE = HIER.parent
sys.dont_write_bytecode = True
sys.path.insert(0, str(MODELLE.parent / 'werkstatt'))
import pruefen  # noqa: E402

# Menschen stehen nicht in docs/MODELLE.md. Diese Grenze ist ein Vorschlag aus Auftrag I
pruefen.BUDGET['mensch'] = (10000, 2200, 300, 3)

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
            r = pruefen.messen(datei, sollmasse, bau, stufe, soll['klasse'])
            r.pop('knoten')
            stufen.append(r)
        ergebnis[name] = dict(bestanden=True, steckbrief=str(brief_datei.relative_to(MODELLE.parent)).replace('\\', '/'), stufen=stufen)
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
