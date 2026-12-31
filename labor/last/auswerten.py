"""Macht aus den Tabellen von messen.ps1 eine lesbare Auswertung. Aufruf: python auswerten.py <Ordner>"""
import csv
import glob
import os
import sys

sys.stdout.reconfigure(encoding="utf-8")
ordner = sys.argv[1]
ZIEL = 1000 / 60  # Millisekunden je Bild für 60 Bilder je Sekunde
TEXT = {"fps", "mittel_ms", "langsamstes_prozent_ms", "gpu_ms", "gpu_spiegel_ms", "cpu_zeichnen_ms", "cpu_stellen_ms", "aufrufe", "dreiecke", "objekte", "bildspeicher_mb", "lampen_echt", "lampen_schatten", "lampen_gesamt", "container", "fahrzeuge", "schiffe"}
stufen = {}
for datei in sorted(glob.glob(os.path.join(ordner, "stufe*.csv"))):
    with open(datei, encoding="utf-8") as f:
        zeilen = [{k: float(v) if k in TEXT else v for k, v in z.items()} for z in csv.DictReader(f, delimiter=";")]
    if zeilen:
        stufen[os.path.basename(datei)[:-4]] = zeilen
if not stufen:
    sys.exit("Keine Messungen gefunden.")


def zahl(w, stellen=0):
    return f"{w:,.{stellen}f}".replace(",", " ").replace(".", ",")


def dauer(z):
    """Zeit der Grafikkarte samt Spiegelbild."""
    return z["gpu_ms"] + z["gpu_spiegel_ms"]


def tabelle(kopf, reihen):
    return ["| " + " | ".join(kopf) + " |", "|" + "---|" * len(kopf)] + ["| " + " | ".join(map(str, r)) + " |" for r in reihen] + [""]


aus = ["# Belastungstest: Messwerte", ""]
z0 = next(iter(stufen.values()))[0]
aus += [f"Bildgröße {z0['breite']} × {z0['hoehe']}. „Langsamste“ ist der Schnitt des langsamsten Prozents aller Bilder.", ""]

# ---- Übersicht je Stufe
aus += ["## Bilder je Sekunde", ""]
reihen = []
for name, z in stufen.items():
    g = [x for x in z if x["reihe"] == "grund"]
    schlecht = min(g, key=lambda x: x["fps"])
    reihen.append([name, zahl(g[0]["container"]), zahl(g[0]["fahrzeuge"]), zahl(g[0]["schiffe"]), zahl(sum(x["fps"] for x in g) / len(g)), f"{zahl(schlecht['fps'])} ({schlecht['zeit']}, {schlecht['blick']})", zahl(1000 / max(x["langsamstes_prozent_ms"] for x in g)), zahl(max(x["bildspeicher_mb"] for x in g)) + " MB", zahl(max(x["dreiecke"] for x in g) / 1e6, 1) + " Mio."])
aus += tabelle(["Stufe", "Container", "Fahrzeuge", "Schiffe", "Schnitt", "schlechtester Blick", "langsamste Bilder", "Bildspeicher", "Dreiecke höchstens"], reihen)
aus += ["Einzeln, Bilder je Sekunde (langsamste):", ""]
blicke = [(t, b) for t in ("tag", "abend", "nacht") for b in ("uebersicht", "mitte", "boden")]
reihen = []
for name, z in stufen.items():
    r = [name]
    for t, b in blicke:
        x = next((x for x in z if x["reihe"] == "grund" and x["zeit"] == t and x["blick"] == b), None)
        r.append(f"{zahl(x['fps'])} ({zahl(1000 / x['langsamstes_prozent_ms'])})" if x else "–")
    reihen.append(r)
aus += tabelle(["Stufe"] + [f"{t} {b}" for t, b in blicke], reihen)

# ---- Grenze
g5 = [(n, min(x["fps"] for x in z if x["reihe"] == "grund"), z[0]) for n, z in stufen.items()]
drunter, druber = [x for x in g5 if x[1] < 30], [x for x in g5 if x[1] >= 30]
aus += ["## Grenze", ""]
if druber:
    aus.append(f"Zuletzt überall mindestens 30 Bilder je Sekunde: {druber[-1][0]} mit {zahl(druber[-1][2]['container'])} Containern, {zahl(druber[-1][2]['fahrzeuge'])} Fahrzeugen und {zahl(druber[-1][2]['schiffe'])} Schiffen.")
aus += [f"Zuerst darunter: {drunter[0][0]} mit {zahl(drunter[0][1])} Bildern je Sekunde im schlechtesten Blick." if drunter else "Keine gemessene Stufe fiel unter 30 Bilder je Sekunde.", ""]

# ---- Anteile durch Abschalten
NAMEN = {"lampen": "Lampen", "schatten": "Schatten", "wasser": "Wasser mit Spiegelbild", "spiegelbild": "davon Spiegelbild", "container": "Container", "fahrzeuge": "Fahrzeuge", "krane": "Krane", "schiffe": "Schiffe", "indirektes licht": "indirektes Licht", "effekte": "Effekte (Schattenecken, Spiegelungen, Leuchten, Nebel)"}
kosten = {}
aus += ["## Was wie viel kostet", "", "Zeit der Grafikkarte, die beim Abschalten eines Teils wegfällt, in Millisekunden je Bild und in Prozent. Die Teile überschneiden sich, die Summe ist deshalb nicht 100. Kleine Minuswerte sind Messrauschen.", ""]
for name, z in stufen.items():
    o = [x for x in z if x["reihe"] == "ohne"]
    if not o:
        continue
    reihen = []
    faelle = [(t, b) for t in ("tag", "nacht") for b in ("uebersicht", "mitte", "boden")]
    voll = {}
    for t, b in faelle:
        p = [dauer(x) for x in o if x["zeit"] == t and x["blick"] == b and x["fall"] in ("alles", "alles danach")]
        voll[t, b] = sum(p) / len(p)
        streuung = abs(p[0] - p[-1])
        voll[t, b, "s"] = streuung
    reihen.append(["alles an"] + [f"{zahl(voll[f], 1)} ms" for f in faelle])
    for fall, titel in NAMEN.items():
        r = [titel]
        for t, b in faelle:
            x = next(x for x in o if x["zeit"] == t and x["blick"] == b and x["fall"] == fall)
            weg = voll[t, b] - dauer(x)
            kosten.setdefault(fall, []).append((weg, name, t, b))
            r.append(f"{zahl(weg, 1)} ({zahl(100 * weg / voll[t, b])} %)")
        reihen.append(r)
    reihen.append(["Unterschied zweier gleicher Messungen"] + [zahl(voll[t, b, "s"], 1) for t, b in faelle])
    aus += [f"### {name}", ""] + tabelle(["Teil"] + [f"{t} {b}" for t, b in faelle], reihen)

# ---- Hohe Wellen
reihen = []
for name, z in stufen.items():
    for w in (x for x in z if x["reihe"] == "wellen"):
        n = next(x for x in z if x["reihe"] == "grund" and x["zeit"] == w["zeit"] and x["blick"] == w["blick"])
        reihen.append([name, f"{w['zeit']} {w['blick']}", zahl(n["fps"]), zahl(w["fps"]), zahl(dauer(w) - dauer(n), 1) + " ms"])
if reihen:
    aus += ["## Hohe Wellen", ""] + tabelle(["Stufe", "Blick", "Bilder/s sonst", "Bilder/s hohe Wellen", "Mehrkosten"], reihen)

# ---- Lampen
reihen, jelampe = [], []
for name, z in stufen.items():
    for b in ("mitte", "boden"):
        r = sorted((x for x in z if x["reihe"] == "lampen" and x["blick"] == b), key=lambda x: float(x["fall"]))
        if r:
            reihen.append([name, b] + [f"{zahl(x['lampen_echt'])}: {zahl(dauer(x), 1)} ms" for x in r])
            if r[-1]["lampen_echt"] > r[0]["lampen_echt"]:
                jelampe.append(((dauer(r[-1]) - dauer(r[0])) / (r[-1]["lampen_echt"] - r[0]["lampen_echt"]), dauer(r[0]), name, b))
if reihen:
    aus += ["## Zahl der echten Lampen (Nacht)", "", "Je Vorrat: tatsächlich gerechnete Lampen und Zeit der Grafikkarte.", ""] + tabelle(["Stufe", "Blick"] + [f"Vorrat {x['fall']}" for x in r], reihen)

# ---- Grenzen
aus += ["## Grenzen für 60 Bilder je Sekunde", ""]
alle = [(n, x) for n, z in stufen.items() for x in z if x["reihe"] == "grund"]
gut = [x for _, x in alle if x["mittel_ms"] <= ZIEL]
aus.append(f"- Dreiecke: Das meiste, was noch mit 60 Bildern je Sekunde lief, waren {zahl(max(x['dreiecke'] for x in gut) / 1e6, 1)} Mio. je Bild." if gut else "- Dreiecke: Kein gemessener Blick erreichte 60 Bilder je Sekunde.")
schlecht = [x for _, x in alle if x["mittel_ms"] > ZIEL]
if schlecht:
    aus.append(f"- Das wenigste, was die 60 schon verfehlte, waren {zahl(min(x['dreiecke'] for x in schlecht) / 1e6, 1)} Mio. Liegt dieser Wert unter dem oberen, bremst dort etwas anderes als die Dreiecke.")
if jelampe:
    k, sockel, n, b = max(jelampe)
    if k > 0:
        aus.append(f"- Lampen: Eine echte Lampe kostet höchstens {zahl(k * 1000)} Mikrosekunden ({n}, {b}). Ohne Lampen braucht dieser Blick {zahl(sockel, 1)} ms, damit bleiben rechnerisch {zahl(max(0, (ZIEL - sockel) / k))} Lampen bis zur Grenze.")
prozessor = [(x["cpu_stellen_ms"] + x["cpu_zeichnen_ms"] - dauer(x), n, x) for n, x in alle]
brems = [f"{n} {x['zeit']} {x['blick']}" for d, n, x in prozessor if d > 0]
aus += [f"- Prozessor statt Grafikkarte bremst in: {', '.join(brems)}." if brems else "- In allen Blicken bremst die Grafikkarte, nicht der Prozessor.", ""]

# ---- Einsparungen
VORSCHLAG = {
    "lampen": "Weniger echte Lampen, die Karte für fernes Licht früher einsetzen",
    "schatten": "Schatten kürzer halten und seltener neu rechnen",
    "wasser": "Einfacheres Wasser: weniger Lampen im Wasser, kleineres Spiegelbild",
    "container": "Container früher durch einfache Blöcke ersetzen",
    "fahrzeuge": "Fahrzeuge früher in einfacher Form zeigen",
    "krane": "Krane früher in einfacher Form zeigen",
    "schiffe": "Schiffe früher in einfacher Form zeigen",
    "indirektes licht": "Indirektes Licht gröber oder seltener rechnen",
    "effekte": "Effekte in halber Auflösung oder nur auf hoher Einstellung",
}
if kosten:
    letzte = [n for n, z in stufen.items() if any(x["reihe"] == "ohne" for x in z)][-1]
    rang = []
    for fall in VORSCHLAG:
        w = [k for k in kosten[fall] if k[1] == letzte]
        rang.append((sum(k[0] for k in w) / len(w), max(w), fall))
    rang.sort(reverse=True)
    aus += ["## Die drei wirksamsten Einsparungen", "", f"Geordnet nach der Zeit, die der Teil in {letzte} im Schnitt der sechs Blicke kostet. Die Zahl ist die Obergrenze, denn ganz abschalten will man ihn nicht.", ""]
    for i, (schnitt, (hoch, _, t, b), fall) in enumerate(rang[:3], 1):
        aus.append(f"{i}. {VORSCHLAG[fall]}. {NAMEN[fall]}: {zahl(schnitt, 1)} ms im Schnitt, höchstens {zahl(hoch, 1)} ms ({t}, {b}).")
    aus.append("")
ziel = os.path.join(ordner, "auswertung.md")
with open(ziel, "w", encoding="utf-8", newline="\n") as f:
    f.write("\n".join(aus))
print("Auswertung: " + ziel)
