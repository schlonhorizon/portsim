"""Geometrie in Metern, -X voraus, Z aufwärts. Ein Netz pro beweglicher Baugruppe."""
from collections import defaultdict
from math import cos, sin, tau
import bpy
from mathutils import Vector

FARBE, STAHL, GLAS, HELL, ROT = range(5)


def material(name, farbe):
    m = bpy.data.materials.new(name)
    m.diffuse_color = (*farbe, 1)
    m.use_nodes = True
    bsdf = m.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = m.diffuse_color
    bsdf.inputs["Roughness"].default_value = .25 if name == "Glas" else .62
    return m


class Bau:
    def __init__(self, stufe, palette, verschleiss):
        self.stufe = stufe
        self.nah = stufe == 'nah'
        self.mittel = stufe != 'fern'
        self.farben = [material(n, c) for n, c in palette.items()]
        self.verschleiss = verschleiss
        self.ladung = len(palette) == 3
        self.klein = len(palette) == 4
        self.farbknoten(FARBE)
        if self.klein:
            self.farbknoten(STAHL)

    def farbknoten(self, index):
        m = self.farben[index]
        attr = m.node_tree.nodes.new('ShaderNodeVertexColor')
        attr.layer_name = 'Anstrich'
        bsdf = m.node_tree.nodes.get('Principled BSDF')
        bsdf.inputs['Base Color'].default_value = (1,1,1,1)
        m.node_tree.links.new(attr.outputs['Color'], bsdf.inputs['Base Color'])
        self.netze = defaultdict(lambda: ([], [], []))
        self.teile = {}
        self.punkte = {}
        self.teil("Grund", (0, 0, 0), None)

    def teil(self, name, drehpunkt, parent="Grund"):
        if name in self.teile:
            raise ValueError(f"Doppeltes Bauteil {name}")
        self.teile[name] = (Vector(drehpunkt), parent)
        self.aktuell = name

    def punkt(self, name, position):
        if name in self.punkte:
            raise ValueError(f"Doppelter Punkt {name}")
        self.punkte[name] = (Vector(position), self.aktuell)

    def flaechen(self, ecken, seiten, farbe):
        v, f, mat = self.netze[self.aktuell]
        start = len(v)
        v.extend(ecken)
        for seite in seiten:
            f.append(tuple(start + i for i in seite))
            mat.append(farbe)

    def profil(self, ringe, farbe, streifen=None):
        """Umlaufende Querschnitte mit gleicher Punktzahl, erster Ring am Anfang."""
        n = len(ringe[0])
        v, f, mat = self.netze[self.aktuell]
        start = len(v)
        for ring in ringe:
            if len(ring) != n:
                raise ValueError("Unterschiedliche Ringgrößen")
            v.extend(ring)
        f.append(tuple(reversed(range(start, start + n))))
        mat.append(farbe)
        for k in range(len(ringe) - 1):
            a = start + k*n
            for i in range(n):
                j = (i+1) % n
                f.append((a+i, a+j, a+n+j, a+n+i))
                mat.append(streifen[k][i] if streifen else farbe)
        f.append(tuple(range(len(v)-n, len(v))))
        mat.append(farbe)

    def kasten(self, x, y, z, l, b, h, farbe=STAHL, fase=0):
        if min(l, b, h) <= 0:
            raise ValueError("Ungültige Kantenlänge")
        a, d = l/2, b/2
        t = min(fase, a*.95, d*.95)
        xy = [(-a,-d), (a,-d), (a,d), (-a,d)]
        if t:
            xy = [(-a+t,-d),(a-t,-d),(a,-d+t),(a,d-t),
                  (a-t,d),(-a+t,d),(-a,d-t),(-a,-d+t)]
        self.profil([[(x+i,y+j,z+k) for i,j in xy] for k in (-h/2,h/2)], farbe)

    def stab(self, a, b, r, farbe=STAHL, n=8):
        richtung = Vector(b) - Vector(a)
        u = Vector((0,0,1)) if richtung.z == 0 else richtung.orthogonal().normalized()
        v = richtung.normalized().cross(u)
        ring = [r*(u*cos(tau*i/n)+v*sin(tau*i/n)) for i in range(n)]
        self.profil([[Vector(p)+e for e in ring] for p in (a,b)], farbe)

    def pfosten(self, x, y, z, h, r, farbe=STAHL, n=8):
        self.stab((x,y,z), (x,y,z+h), r, farbe, n)

    def ring(self, x, y, z, r, dicke, farbe, n=12):
        # Rettungsring in der senkrechten XZ-Ebene
        punkte = [(x+r*cos(tau*i/n),y,z+r*sin(tau*i/n)) for i in range(n)]
        for i in range(n):
            self.stab(punkte[i-1], punkte[i], dicke, farbe, 5)

    def fertig(self):
        objekte = {}
        for name, (ursprung, parent) in self.teile.items():
            obj = bpy.data.objects.new(name, bpy.data.meshes.new(name) if name in self.netze else None)
            bpy.context.collection.objects.link(obj)
            objekte[name] = obj
            if parent:
                obj.parent = objekte[parent]
            obj.location = ursprung - self.teile[parent][0] if parent else ursprung
            if name not in self.netze:
                continue
            v, f, mat = self.netze[name]
            mesh = obj.data
            mesh.from_pydata([Vector(p)-ursprung for p in v], [], f)
            for m in self.farben:
                mesh.materials.append(m)
            for poly, index in zip(mesh.polygons, mat):
                if index == ROT and (self.ladung or self.klein):
                    poly.material_index = FARBE if self.ladung else STAHL
                else:
                    poly.material_index = index
            if FARBE in mat or (self.ladung and ROT in mat) or (self.klein and (STAHL in mat or ROT in mat)):
                anstrich = mesh.color_attributes.new('Anstrich','FLOAT_COLOR','CORNER')
                mesh.color_attributes.active_color_index = 0
                for poly, index in zip(mesh.polygons, mat):
                    if index == ROT:
                        farbe = (.51,.088,.034) if self.ladung else (.38,.065,.037)
                    else:
                        farbe = self.farben[index].diffuse_color[:3]
                    for i in poly.loop_indices:
                        p = Vector(v[mesh.loops[i].vertex_index])
                        staub = max(0,1-p.z/(2 if self.ladung else 16))
                        faktor = 1 - self.verschleiss*(.24*staub+.03*cos(p.x*7+p.y))
                        anstrich.data[i].color = (*(c*faktor for c in farbe),1)
            mesh.update()

            obj.select_set(True)
        for name, (pos, parent) in self.punkte.items():
            obj = bpy.data.objects.new(name, None)
            bpy.context.collection.objects.link(obj)
            obj.parent = objekte[parent]
            obj.location = pos - self.teile[parent][0]
        bpy.context.view_layer.update()
        return objekte
