"""Holt Modelle, Licht und Wasser aus labor/modelle. Aufruf: python uebernehmen.py

Die C#-Dateien bleiben unverändert. Drei Shader bekommen Zusätze, jede Stelle steht unten.
Findet sich eine Stelle nicht mehr, bricht das Skript ab, statt still etwas Falsches zu bauen.
"""
import pathlib, shutil, sys

hier = pathlib.Path(__file__).resolve().parent
quelle = hier.parent / "modelle" / "godot"
ziel = hier / "godot"

DATEIEN = """Baumaschinen Bruecke Containerlager Containermodell Fahrzeugteile Farben Gestaltung Himmel Kaimauer Kran Kranmass Kranteile
Mass Mensch Mobilkran Modell Portalhubwagen ReachStacker Sattelzug Schiffe Schriftzug Spiegel Stapel Strahlnetz Texturen Werkstueck Zubehoer Zugmaschine""".split()

(ziel / "modelle").mkdir(parents=True, exist_ok=True)
for alt in (ziel / "modelle").glob("*.cs"):
    if alt.stem not in DATEIEN:
        alt.unlink()
for n in DATEIEN:
    shutil.copyfile(quelle / f"{n}.cs", ziel / "modelle" / f"{n}.cs")
for n in ("container", "gitter", "glas", "himmel", "kai", "kran", "lack"):
    shutil.copyfile(quelle / "shader" / f"{n}.gdshader", ziel / "shader" / f"{n}.gdshader")


def flicke(name, neu, stellen):
    text = (quelle / "shader" / name).read_text(encoding="utf-8")
    for alt, ersatz, zahl in stellen:
        if text.count(alt) != zahl:
            raise SystemExit(f"{name}: „{alt[:70]}“ kommt {text.count(alt)}-mal vor, erwartet {zahl}-mal")
        text = text.replace(alt, ersatz)
    (ziel / "shader" / neu).write_text(text, encoding="utf-8", newline="\n")


# Fernlicht: Was zu weit weg für echte Lampen ist, liest ihr Licht aus einer Karte des Hafens (Lichtkarte.cs)
FERN = """
global uniform sampler2D lichtkarte : repeat_disable, filter_linear;
global uniform vec4 lichtfeld;   // Ecke der Karte in Metern, dahinter 1 / Größe
global uniform float lichtab;    // bis zu dieser Entfernung rechnen echte Lampen
global uniform float lichtkraft; // 0 Lampen aus, 1 an
vec3 fernlicht(vec3 ort, float weit, float oben) {
	if (lichtkraft < 0.005) return vec3(0.0);
	float da = smoothstep(lichtab * 0.72, lichtab, weit) * lichtkraft * (1.0 - 0.75 * smoothstep(24.0, 42.0, ort.y));
	return textureLod(lichtkarte, (ort.xz - lichtfeld.xy) * lichtfeld.zw, 0.0).rgb * da * mix(0.42, 1.0, clamp(oben, 0.0, 1.0));
}
"""

flicke("lack.gdshaderinc", "lack.gdshaderinc", [
    ("global uniform float spiegelgrenze;\n", "global uniform float spiegelgrenze;\n" + FERN, 1),
    # Sammelnetze: Die drei Grundfarben stehen gepackt in den Werten des einzelnen Stücks
    ("instance uniform vec3 farbe1 = vec3(0.7);\ninstance uniform vec3 farbe2 = vec3(0.7);\ninstance uniform vec3 farbe3 = vec3(0.7);\n",
     "#ifdef MASSE\nvarying flat vec3 farbe1;\nvarying flat vec3 farbe2;\nvarying flat vec3 farbe3;\nvec3 entpackt(float f) { int i = int(f + 0.5); return vec3(float((i >> 16) & 255), float((i >> 8) & 255), float(i & 255)) / 255.0; }\n#else\n"
     "instance uniform vec3 farbe1 = vec3(0.7);\ninstance uniform vec3 farbe2 = vec3(0.7);\ninstance uniform vec3 farbe3 = vec3(0.7);\n#endif\n", 1),
    ("	extra = CUSTOM0.w;\n", "	extra = CUSTOM0.w;\n#ifdef MASSE\n	farbe1 = entpackt(INSTANCE_CUSTOM.x); farbe2 = entpackt(INSTANCE_CUSTOM.y); farbe3 = entpackt(INSTANCE_CUSTOM.z);\n#endif\n", 1),
    ("min(licht, vec3(spiegelgrenze)) : licht;\n", "min(licht, vec3(spiegelgrenze)) : licht;\n	EMISSION += farbe * (1.0 - metall) * fernlicht(welt, length(VERTEX), r.y);\n", 1),
])
for n in ("lack", "kran"):
    t = (quelle / "shader" / f"{n}.gdshader").read_text(encoding="utf-8")
    (ziel / "shader" / f"{n}_masse.gdshader").write_text(t.replace("shader_type spatial;\n", "shader_type spatial;\n#define MASSE\n", 1), encoding="utf-8", newline="\n")

# Boden: Zeichnung, Schienen und Flicken liegen im Raum des Kaimoduls und wiederholen sich alle 110 m. Korn und Wolken bleiben in der Welt, sonst sähe man die Wiederholung
flicke("boden.gdshader", "boden.gdshader", [
    ("global uniform float nass;\n", "global uniform float nass;\nuniform bool modul = true; // falsch: Hinterland ohne Schienen und Markierung\n" + FERN, 1),
    ("varying vec3 ort;\n", "varying vec3 ort;\nvarying vec2 eigen;\n", 1),
    ("void vertex() { ort = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz; }", "void vertex() { ort = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz; eigen = modul ? VERTEX.xz : vec2(0.0, 900.0); }", 1),
    ("	vec2 p = ort.xz;\n", "	vec2 p = ort.xz;\n	vec2 q = vec2(mod(eigen.x + 55.0, 110.0) - 55.0, eigen.y < -49.0 ? -49.0 - mod(-49.0 - eigen.y, 27.0) : eigen.y); // hinter der Straße wiederholen sich die Blockreihen alle 27 m\n	bool kreuzung = eigen.y < -49.0 && (abs(eigen.x) > 199.0 || abs(eigen.x) < 18.0);\n", 1),
    ("abs(p.y - schiene_a), zb = abs(p.y - schiene_b)", "abs(q.y - schiene_a), zb = abs(q.y - schiene_b)", 1),
    ("kasten(p, flicken[i]", "kasten(q, flicken[i]", 2),
    ("fract(p.x / 6.0)", "fract(eigen.x / 6.0)", 1),
    (" + 0.35 * smoothstep(-56.0, -66.0, p.y)", "", 1),
    ("vec2 z = (p - feld.xy) / feld.zw;", "vec2 z = (q - feld.xy) / feld.zw;", 1),
    ("texture(zeichnung, z).rgb", "textureGrad(zeichnung, z, dFdx(eigen) / feld.zw, dFdy(eigen) / feld.zw).rgb", 1),
    ("if (z.x > 0.0 && z.x < 1.0 && z.y > 0.0 && z.y < 1.0) {", "if (modul && !kreuzung && z.y > 0.0 && z.y < 1.0) {", 1),
    ("smoothstep(-222.0, -228.0, p.y + 9.0 * (m2.g - 0.5))", "modul ? 0.0 : smoothstep(-330.0, -345.0, p.x - wiese_ab + 9.0 * (m2.g - 0.5))", 1),
    ("uniform float schiene_a", "uniform float wiese_ab = 0.0;\nuniform float schiene_a", 1),
    ("	SPECULAR = 0.4;\n", "	SPECULAR = 0.4;\n	EMISSION = farbe * fernlicht(ort, weit, 1.0);\n", 1),
])

# Wasser: Seegang als echte Form, dazu mehrere Ufer statt einer Kaikante bei z = 0
flicke("wasser.gdshader", "wasser.gdshader", [
    ("varying vec3 ort;\n", """uniform float seegang = 0.0;     // 0 ruhig wie in labor/modelle, 1 hohe Wellen
uniform vec4 land[24];           // Mitte und halbe Größe jeder Landfläche
uniform int land_zahl = 0;
varying vec3 ort;
varying vec2 ruhe;               // Ort ohne Auslenkung

// Vier laufende Wellen: Höhe und Neigung
const vec4 WELLE[4] = vec4[4](vec4(0.80, 0.60, 38.0, 0.62), vec4(0.45, 0.89, 23.0, 0.36), vec4(0.97, -0.26, 14.5, 0.20), vec4(-0.35, 0.94, 8.7, 0.11));
vec3 see(vec2 p, float punkt) {
	vec3 s = vec3(0.0);
	for (int i = 0; i < 4; i++) {
		float k = 6.2831853 / WELLE[i].z, h = WELLE[i].w * exp(-pow(punkt / WELLE[i].z, 2.0) * 8.0);
		float w = dot(p, WELLE[i].xy) * k - sqrt(9.81 * k) * zeit;
		s += vec3(h * sin(w), h * k * cos(w) * WELLE[i].xy);
	}
	return s * seegang;
}
float ufer(vec2 p) {
	float d = 1e6;
	for (int i = 0; i < land_zahl; i++) { vec2 q = abs(p - land[i].xy) - land[i].zw; d = min(d, length(max(q, vec2(0.0))) + min(max(q.x, q.y), 0.0)); }
	return d;
}
""", 1),
    ("void vertex() { ort = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz; }",
     "void vertex() {\n	ort = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;\n	ruhe = ort.xz;\n	if (seegang > 0.0) { float hoch = see(ort.xz, 0.012 * distance(ort, CAMERA_POSITION_WORLD)).x; VERTEX.y += hoch; ort.y += hoch; }\n}", 1),
    ("	vec2 p = ort.xz;\n", "	vec2 p = ruhe;\n", 1),
    ("float stark = 0.125 * wind;", "float stark = 0.125 * wind * (1.0 + 0.9 * seegang);", 1),
    ("	float streu = (a.w + b.w + c.w + d.w) * stark * stark;\n", "	float streu = (a.w + b.w + c.w + d.w) * stark * stark;\n	if (seegang > 0.0) s += see(p, punkt).yz;\n", 1),
    ("ort.z - 0.05 + 0.25", "(weit < 260.0 ? ufer(ort.xz) : 9.0) - 0.05 + 0.25", 1),
])
sys.stdout.reconfigure(encoding="utf-8")
print("Übernommen:", len(DATEIEN), "C#-Dateien, 12 Shader")
