"""Nimmt die Bildtafeln auf: je Modell Tag (oben) und Nacht (unten), nah mit einem Menschen daneben und aus Spielhöhe, bei Kranen dazu der ganze Kran.

Aufruf: python tafeln.py GODOT.exe [NAME ...] [--nach=ORDNER]     ohne Namen alle, Ziel ist bilder/
"""
import subprocess, sys, tempfile
from pathlib import Path
from PIL import Image

HIER = Path(__file__).resolve().parent.parent
# Blickziel x, y, z, Abstand, Gier, Neigung. Reihenfolge wie auf der Tafel von links nach rechts
TAFELN = {
    'bruecke-40': [(-54, 22, -4, 105, -48, 14), (-46, 4, -7, 20, 125, 7), (-54, 12, -16, 150, 32, 32)],
    'bruecke-55': [(-14, 24, -4, 115, 38, 12), (-3, 4, -6, 23, 28, 6), (-14, 12, -16, 160, -32, 32)],
    'bruecke-70': [(28, 28, 0, 140, 42, 12), (37, 4, -6, 23, 28, 6), (28, 14, -16, 180, 32, 32)],
    'mobilkran': [(-110, 16, -12, 70, 140, 8), (-107, 3, -12, 22, 195, 8), (-110, 8, -16, 110, 160, 32)],
    'portalhubwagen': [(-90, 5.6, -21.5, 23, 28, 7), (-82, 7.4, -38.2, 27, 20, 9), (-86, 4, -28, 62, 8, 33)],
    'zugmaschine': [(-9, 1.8, -14.5, 14, 40, 9), (-9, 1, -14.5, 60, 32, 33)],
    'radlader': [(-156.5, 1.9, -27, 13, -38, 12), (-156, 1, -26, 60, 205, 33)],
    'kipper': [(-152.4, 1.8, -18.8, 15, 58, 12), (-154, 1, -21, 60, 150, 33)],
    'reachstacker': [(-21, 2.4, -57, 16, -60, 12), (-21, 1, -57, 60, -148, 38)],
    'sattelzug': [(-20, 2, -43.1, 17, 122, 10), (-21, 1, -43.1, 55, 150, 33)],
    'container': [(-60, 5, -50, 17, 14, 8), (16, 4, -52, 75, 200, 33)],
    'mensch': [(-29.4, 1.1, -46.8, 3.8, 160, 8), (-29.4, 1, -46.8, 20, 175, 33)],
    'feeder': [(-95, 8, 14, 190, 45, 10), (-20, 4, 16, 46, 35, 9), (-95, 6, 10, 210, 20, 33)],
    'aklasse': [(277, 16, 30, 370, 42, 12), (90, 10, 20, 90, -30, 8), (277, 10, 20, 480, 25, 33)],
}


def main():
    godot, *namen = [a for a in sys.argv[1:] if not a.startswith('--')]
    ziel = Path(next((a[7:] for a in sys.argv if a.startswith('--nach=')), HIER/'bilder')).resolve()
    ziel.mkdir(parents=True, exist_ok=True)
    namen = namen or list(TAFELN)
    with tempfile.TemporaryDirectory() as ordner:
        frei = ';'.join(f"{n}_{i}:" + ','.join(map(str, b)) for n in namen for i, b in enumerate(TAFELN[n]))
        subprocess.run([godot, '--path', str(HIER/'godot'), '--windowed', '--resolution', '1600x900', '--', f'--bilder={ordner}', '--jpg', '--breite=1600', '--zeit=tag,nacht', f'--freie={frei}'],
                       check=True, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=280)
        for n in namen:
            spalten = len(TAFELN[n]); b = 960 if spalten == 2 else 800; h = b*9//16
            tafel = Image.new('RGB', (spalten*b+(spalten-1)*8, 2*h+8), 'white')
            for i in range(spalten):
                for j, zeit in enumerate(('tag', 'nacht')):
                    tafel.paste(Image.open(Path(ordner)/f'{n}_{i}-{zeit}.jpg').convert('RGB').resize((b, h), Image.LANCZOS), (i*(b+8), j*(h+8)))
            tafel.save(ziel/f'{n}.jpg', quality=86)
            print(n)


if __name__ == '__main__':
    main()
