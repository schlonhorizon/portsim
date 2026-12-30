"""Fünf orthografische Ansichten des Nahmodells. Größenfigur nur im Bild."""
from html import escape
import bpy
import numpy as np
from mathutils import Vector
from bausteine import Bau, STAHL

ANSICHTEN = {
    'seite': ((0,-1,0), 1800, 490, 'Seite'),
    'front': ((-1,0,0), 640, 590, 'Vorn'),
    'heck': ((1,0,0), 640, 590, 'Hinten'),
    'oben': ((0,0,1), 1800, 460, 'Draufsicht'),
    'schraeg': ((-1,-1,.74), 1400, 690, 'Schräg von vorn')
}


def mensch(x,y,z):
    figur = Bau('nah',{'Figur':(.04,.05,.06),'Overall':(.97,.28,.025),'Helm':(.9,.76,.32)},0)
    for s in (-1,1):
        figur.stab((x,y+.105*s,z+.06),(x,y+.09*s,z+.89),.079,0)
        figur.kasten(x-.05,y+.105*s,z+.05,.26,.15,.1,0)
        figur.stab((x,y+.16*s,z+1.39),(x,y+.24*s,z+.91),.061,STAHL)
    figur.kasten(x,y,z+1.15,.28,.39,.61,STAHL,.08)
    figur.pfosten(x,y,z+1.46,.24,.114,0,12)
    figur.pfosten(x,y,z+1.65,.05,.15,2,12)
    figur.pfosten(x,y,z+1.70,.05,.11,2,12)
    figur.pfosten(x,y,z+1.75,.05,.075,2,12)
    figur.fertig()


def blatt(ziel,brief,m,bau):
    szene = bpy.context.scene
    szene.render.engine = 'CYCLES'
    szene.cycles.samples = 4
    szene.cycles.use_denoising = True
    szene.cycles.max_bounces = 2
    szene.render.image_settings.file_format = 'PNG'
    szene.render.resolution_percentage = 100
    szene.view_settings.view_transform = 'AgX'
    szene.view_settings.look = 'AgX - Medium High Contrast'
    szene.world = bpy.data.worlds.new("Himmel")
    szene.world.color = (.72,.8,.95)
    licht = bpy.data.lights.new("Sonne",'SUN')
    licht.energy = 3.2
    licht.angle = .22
    sonne = bpy.data.objects.new('Sonne',licht)
    szene.collection.objects.link(sonne)
    sonne.rotation_euler = Vector((-1,-.65,1.3)).to_track_quat('Z','Y').to_euler()
    kamera = bpy.data.cameras.new("Kamera")
    kamera.type = 'ORTHO'
    kamera.clip_end = 5000
    cam = bpy.data.objects.new('Kamera',kamera)
    szene.collection.objects.link(cam)
    szene.camera = cam
    l,w,h = (m[k] for k in ('laenge','breite','hoehe'))
    punkte = np.concatenate([np.asarray(v) for v,_,_ in bau.netze.values()])
    x = float(punkte[:,0].min())
    y = -w/2-.65
    z = 0
    mensch(x+.32*l,y,z)
    punkte = np.vstack((punkte, [x+.32*l,y,z+1.8]))
    bpy.ops.mesh.primitive_plane_add(size=9000,location=(0,0,-.01))
    boden = bpy.context.object
    boden.data.materials.append(bpy.data.materials.new('Boden'))
    boden.data.materials[0].diffuse_color = (.57,.62,.65,1)
    for name,(richtung,b,hpx,_) in ANSICHTEN.items():
        q = Vector(richtung).to_track_quat('Z','Y')
        if name == 'oben':
            q = Vector((0,0,1)).rotation_difference(Vector((0,0,1)))
        cam.rotation_euler = q.to_euler()
        lokal = punkte @ np.array(q.to_matrix())
        g = lokal.max(axis=0)-lokal.min(axis=0)
        mitte = (lokal.min(axis=0)+lokal.max(axis=0))/2
        cam.location = q @ Vector(mitte) + Vector(richtung).normalized()*max(50,l*2)
        kamera.ortho_scale = max(g[0],g[1]*b/hpx)*1.12
        szene.render.resolution_x = b
        szene.render.resolution_y = hpx
        szene.render.filepath = str(ziel/(name+'.png'))
        bpy.ops.render.render(write_still=True)
    seite(ziel,brief,m)


def seite(ziel,brief,m):
    titel = escape(brief['id'].replace('-',' ').title())
    masse = ' × '.join(str(m[k]).replace('.',',') for k in ('laenge','breite','hoehe'))
    if 'spreader_breite_min' in m:
        masse += ' · Greifrahmen ' + str(m['spreader_breite_min']).replace('.',',')
    links = {a['blick']:a['link'] for a in brief['ansichten']}
    if 'draufsicht' in links:
        links['oben'] = links['draufsicht']
    bilder = []
    for name,(_,_,_,label) in ANSICHTEN.items():
        link = links.get(name)
        quelle = f'<a href="{escape(link)}">Vorbild ansehen</a>' if link else ''
        bilder.append(f'<figure class="{name}"><img src="{name}.png" alt="{label}"><figcaption>{label}{quelle}</figcaption></figure>')
    html = f"""<!doctype html>
<html lang="de"><meta charset="utf-8"><title>{titel}</title>
<style>
*{{box-sizing:border-box}}body{{font:16px system-ui;color:#162e3e;margin:2vw auto;width:94%;max-width:1450px}}
header,figcaption{{display:flex;align-items:baseline;justify-content:space-between;gap:1em}}
h1{{font-size:clamp(20px,3vw,40px);margin:0}}p{{margin:6px 0 16px}}
main{{display:grid;grid-template-columns:1fr 1fr 2.2fr;gap:12px}}
figure{{margin:0}}img{{display:block;width:100%;height:auto}}figcaption{{padding:5px 0;font-size:14px}}
a{{color:#006777}}.seite,.oben{{grid-column:1/-1}}.schraeg img{{height:calc(21vw - 10px);max-height:300px;object-fit:contain}}
@page{{size:A3 portrait;margin:14mm}}@media print{{body{{width:100%;margin:0}}a{{display:none}}}}
</style>
<header><h1>{titel}</h1><strong>{masse} m</strong></header>
<p>Länge × Breite × Höhe · Figur 1,80 m · Nahmodell · {escape(brief['vorbild'])}</p>
<main>{''.join(bilder)}</main></html>"""
    (ziel/'abnahme.html').write_text(html,encoding='utf-8')
