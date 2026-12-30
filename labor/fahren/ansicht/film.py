"""Macht aus einer Aufzeichnung (HTML) einen kurzen Film als GIF. Aufruf: python film.py ein.html aus.gif [Sekunden je Bild]"""
import base64, json, math, sys
from array import array
from PIL import Image, ImageDraw, ImageFont

ein, aus, je = sys.argv[1], sys.argv[2], float(sys.argv[3]) if len(sys.argv) > 3 else 2
t = open(ein, encoding="utf-8").read()
a = t.index("const D = ") + 10
D = json.loads(t[a:t.index(";\nconst c", a)])
breit = 720
m = breit / (D["breite"] + 30)
hoch = int((D["hoehe"] + 24) * m)
farben = dict(Zaun="#4d5f45", Wasser="#355a7c", Stapel="#5b6c86", Kran="#c98a2b", Halle="#7b5a50", Lager="#a3a59f")
kisten = ["#a8473d", "#3f6f9f", "#4d8061", "#b98a3a", "#7d8488", "#8a4f74"]
try:
    schrift = ImageFont.truetype("arial.ttf", 13)
except OSError:
    schrift = ImageFont.load_default(13)


def eck(x, y, w, x0, x1, y0, y1):
    c, s = math.cos(w), math.sin(w)
    return [((x + p * c - q * s + 15) * m, hoch - (y + p * s + q * c + 12) * m) for p, q in ((x0, y0), (x1, y0), (x1, y1), (x0, y1))]


rad = lambda w: (w & 65535) / 65536 * 2 * math.pi
grund = Image.new("RGB", (breit, hoch), "#8f938f")
z = ImageDraw.Draw(grund)
for h in D["flaechen"]:
    z.polygon(eck(h[0], h[1], rad(h[2]), -h[3], h[3], -h[4], h[4]), fill=farben.get(h[5], "#666a6d"))
for f in D["fahrzeuge"]:
    f["d"] = array("h", base64.b64decode(f["d"]))
muster, bilder = None, []
for n in range(0, D["takte"], max(1, int(je * 2))):
    b = grund.copy()
    z = ImageDraw.Draw(b)
    da = faehrt = 0
    for f in D["fahrzeuge"]:
        i = n - f["ab"]
        if i < 0 or i * 5 >= len(f["d"]):
            continue
        x, y, r, h, s = f["d"][5 * i:5 * i + 5]
        x, y, r, h, da, faehrt = x / 50, y / 50, rad(r), rad(h), da + 1, faehrt + (s >> 4 > 0)
        t0, t1 = D["arten"][f["art"]]
        teil = lambda p, w, c: z.polygon(eck(x, y, w, p[2], p[1], -p[3], p[3]), fill=c)
        if f["art"] < 2:
            teil(t1, h, kisten[f["nr"] % 6] if s & 1 else "#2b2f33")
            teil(t0, r, "#e8ecef" if f["art"] else "#f2a62c")
        else:
            teil(t0, r, "#e3c22f")
            teil(t1, r, "#77661c")
    z.text((10, 6), f"{D['titel']}  ·  {n // 120}:{n // 2 % 60:02d} min  ·  {da} da, {faehrt} fahren", fill="white", font=schrift)
    muster = muster or b.quantize(32, dither=Image.Dither.NONE)
    bilder.append(b.quantize(palette=muster, dither=Image.Dither.NONE))
bilder[0].save(aus, save_all=True, append_images=bilder[1:], duration=80, loop=0, optimize=False, disposal=1)
print(aus, len(bilder), "Bilder")
