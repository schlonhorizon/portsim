"""Misst, ob Lichter im Wasser springen, wenn sich die Kamera in kleinen Schritten dreht.

Aufruf: python flackern.py ORDNER_NEU [ORDNER_PROBE]
Jeder Punkt auf dem Wasser wird durch alle Bilder verfolgt. Ein ruhiger Glanz ändert sich gleichmäßig. Ein Sprung ist die Abweichung eines Bildes
vom Mittel seiner beiden Nachbarn, geteilt durch die mittlere Helligkeit des Punkts.
"""
import sys, numpy as np
from pathlib import Path
from PIL import Image

def lies(p):
    b = np.asarray(Image.open(p).convert('RGB'), float)/255
    b = np.where(b < .04045, b/12.92, ((b+.055)/1.055)**2.4)     # Lichtmenge statt Bildwert
    return b @ [.2126, .7152, .0722]

def messen(ordner):
    aus = {}
    for z in (Path(ordner)/'kamera.csv').read_text().split():
        n, *f = z.split(';'); f = list(map(float, f))
        schritt, B, ort = f[0], np.array(f[1:10]).reshape(3, 3), np.array(f[10:13])      # Zeilen sind x, y, z der Kamera
        bilder = sorted(Path(ordner).glob(f'{n}-*.jpg'))
        H, W = lies(bilder[0]).shape
        brenn = H/2/np.tan(np.radians(22.5))
        yy, xx = np.mgrid[4:H-4:4, 60:W-60:4]
        s = ((xx-W/2+.5)[..., None]*B[0] - (yy-H/2+.5)[..., None]*B[1] - brenn*B[2])     # Sehstrahl im Raum
        t = (-3.6-ort[1])/np.where(s[..., 1] < -1e-6, s[..., 1], np.nan)
        zz = ort[2]+t*s[..., 2]
        wasser = np.isfinite(zz) & (zz > 2)
        s = s[wasser]; reihe = []
        for i, p in enumerate(bilder):
            a = schritt*i; c, d = np.cos(a), np.sin(a)
            D = np.array([[c, 0, d], [0, 1, 0], [-d, 0, c]])
            k = s @ (D @ B.T)                                                             # in die gedrehte Kamera
            x = -k[:, 0]/k[:, 2]*brenn+W/2-.5; y = k[:, 1]/k[:, 2]*brenn+H/2-.5
            b = lies(p)
            ok = (x > 1) & (x < W-2) & (y > 1) & (y < H-2)
            x0 = np.clip(x.astype(int), 0, W-2); y0 = np.clip(y.astype(int), 0, H-2); fx = x-x0; fy = y-y0
            v = (b[y0, x0]*(1-fx)+b[y0, x0+1]*fx)*(1-fy)+(b[y0+1, x0]*(1-fx)+b[y0+1, x0+1]*fx)*fy
            reihe.append(np.where(ok, v, np.nan))
        r = np.array(reihe); r = r[:, np.isfinite(r).all(0)]
        mittel = r.mean(0)
        hell = mittel > max(.02, np.percentile(mittel, 85))
        sprung = np.abs(r[1:-1]-(r[:-2]+r[2:])/2)[:, hell]/mittel[hell]
        if '--bild' in sys.argv:                                                         # wo es springt: rot
            b = np.asarray(Image.open(bilder[0]).convert('RGB')).copy()//2
            k = s[np.isfinite(np.array(reihe)).all(0)][hell] @ B.T
            x = (-k[:, 0]/k[:, 2]*brenn+W/2).astype(int); y = (k[:, 1]/k[:, 2]*brenn+H/2).astype(int)
            m = (sprung > .25).any(0)
            for i in range(4):
                for j in range(4): b[np.clip(y[m]+i, 0, H-1), np.clip(x[m]+j, 0, W-1)] = (255, 0, 0)
            Image.fromarray(b).save(Path(ordner)/f'wo-{n}.png')
        aus[n] = dict(punkte=int(hell.sum()), mittel=sprung.mean(), p99=np.percentile(sprung, 99), stark=(sprung > .25).mean(), hell=mittel.mean())
    return aus

if __name__ == '__main__':
    for o in (a for a in sys.argv[1:] if a != '--bild'):
        for n, m in messen(o).items():
            print(f"{Path(o).name:12} {n:5} {m['punkte']:6} helle Punkte   Sprung im Mittel {m['mittel']*100:5.2f} %   99 von 100 unter {m['p99']*100:5.1f} %   Sprünge über 25 %: {m['stark']*100:.3f} %   Helligkeit {m['hell']:.4f}")
