"""Start mit Blender --background --factory-startup --python-exit-code 1 --python werkstatt.py -- DATEI."""
import argparse
import json
from pathlib import Path
import re
import sys
import time
from tempfile import TemporaryDirectory

import bpy

ORT = Path(__file__).resolve().parent
sys.path.insert(0, str(ORT))
sys.dont_write_bytecode = True
from bausteine import Bau
from pruefen import messen, pruefe
import fahrzeuge
import schiffe

STUFEN = ('nah','mittel','fern')
PALETTE = {
    'Firmenfarbe': (.035,.24,.29), 'Stahl': (.025,.035,.045),
    'Glas': (.21,.32,.38)
}


def lesen(datei):
    brief = json.loads(datei.read_text(encoding='utf-8-sig'))
    for feld in ('vorbild','silhouette','bauteile','pflichtpunkte','farben','varianten','ansichten','fehlt'):
        pruefe(feld in brief, f"Fehlt im Steckbrief {feld}")
    pruefe(re.fullmatch('[a-z0-9][a-z0-9_-]*',brief['id']), "Ungültige Kennung")
    pruefe(len(brief['silhouette']) == 5, "Fünf Silhouettenmerkmale erforderlich")
    masse = {}
    for name, eintrag in brief['masse'].items():
        pruefe(eintrag['art'] in ('belegt','abgeleitet','geschaetzt') and
               eintrag['quelle'] and eintrag['einheit'], f"Angaben fehlen bei {name}")
        masse[name] = eintrag['wert']
    return brief, masse


def bauen(datei, verschleiss, bilder, nur_pruefen):
    start = time.perf_counter()
    brief, masse = lesen(datei)
    kennung = brief['id']
    profil = brief.get('profil',kennung)
    if 'reachstacker' in re.sub(r'[^a-z]','',profil.lower()):
        profil = 'reach-stacker'
    if profil == 'sattelzug':
        funktion, klasse, palette = fahrzeuge.sattelzug, 'fahrzeug', PALETTE
    elif profil == 'reach-stacker':
        funktion, klasse = fahrzeuge.reach_stacker, 'fahrzeug'
        palette = {**PALETTE,'Firmenfarbe':(.87,.41,.026)}
    elif profil == 'a-klasse':
        palette = {**schiffe.PALETTE,'Firmenfarbe':(.067,.119,.149),'Unterwasser':(.34,.051,.035)}
        funktion, klasse = schiffe.a_klasse, 'gross'
    elif profil == 'grossmotor-110':
        funktion, klasse, palette = schiffe.grossmotor, 'klein', schiffe.PALETTE
    else:
        raise ValueError(f"Unbekanntes Profil {profil}")
    ziel = ORT/'modelle'/kennung
    if nur_pruefen:
        for i, stufe in enumerate(STUFEN):
            bpy.ops.wm.read_factory_settings(use_empty=True)
            bau = Bau(stufe,palette,verschleiss)
            funktion(bau,masse)
            messung = messen(ziel/(stufe+'.glb'),brief,bau,i,klasse)
            print(kennung,stufe,messung['dreiecke'],'Dreiecke geprüft')
        return
    ziel.mkdir(parents=True, exist_ok=True)
    with TemporaryDirectory(dir=ziel) as temp:
        erzeugen(Path(temp),brief,masse,profil,funktion,klasse,palette,verschleiss,bilder,start)
        for datei in Path(temp).iterdir():
            datei.replace(ziel/datei.name)


def erzeugen(ziel,brief,masse,profil,funktion,klasse,palette,verschleiss,bilder,start):
    bericht = dict(agent="OpenAI Codex", blender=bpy.app.version_string, profil=profil,
                   verschleiss=verschleiss, stufen={})
    for i, stufe in enumerate(STUFEN):
        bpy.ops.wm.read_factory_settings(use_empty=True)
        bau = Bau(stufe,palette,verschleiss)
        funktion(bau,masse)
        bau.fertig()
        glb = ziel/(stufe+'.glb')
        bpy.ops.export_scene.gltf(filepath=str(glb),export_format='GLB',export_yup=True,
                                  export_all_vertex_colors=False,export_animations=False,export_cameras=False,export_lights=False)
        bericht['stufen'][stufe] = messen(glb,brief,bau,i,klasse)
        print(stufe, bericht['stufen'][stufe]['dreiecke'], 'Dreiecke',flush=True)
        if i == 0 and brief['art'] == 'schiff':
            plan = dict(spalten=['feld','reihe','lage','x','y','z'],einheit='m',
                        tiefgang_leer=masse['leer'],tiefgang_voll=masse['tiefgang'],
                        plaetze=bau.plaetze)
            pruefe(0 < masse['leer'] < masse['tiefgang'], "Ballasttiefgang")
            pruefe(len({tuple(p[:3]) for p in bau.plaetze}) == len(bau.plaetze), "Doppelte Ladeplätze")
            plan['anzahl'] = len(bau.plaetze)
            plan['raster'] = "20 Fuß, Standardhöhe"
            plan['unterdeck'] = False if klasse == 'gross' else True
            (ziel/'ladeplan.json').write_text(json.dumps(plan,separators=(',',':'))+'\n',encoding='utf-8')
        if i == 0 and bilder:
            import ansichten
            ansichten.blatt(ziel,brief,masse,bau)
    bericht['sekunden'] = round(time.perf_counter()-start,2)
    (ziel/'pruefung.json').write_text(json.dumps(bericht,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    print(f"{brief['id']} geprüft in {bericht['sekunden']} s")


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument("dateien",nargs='+',type=Path)
    parser.add_argument("--verschleiss",type=float,default=.3)
    parser.add_argument("--ohne-bilder",action='store_true')
    parser.add_argument("--pruefen",action='store_true')
    args = parser.parse_args(sys.argv[sys.argv.index('--')+1:])
    pruefe(0 <= args.verschleiss <= 1, "Verschleiß zwischen 0 und 1")
    for datei in args.dateien:
        bauen(datei,args.verschleiss,not args.ohne_bilder,args.pruefen)
