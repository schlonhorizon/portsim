// Lack, Stahl, Gummi, Beton und Leuchten in einem Material. Welcher Stoff gemeint ist, steht an jedem Punkt des Modells.
global uniform float nacht;
global uniform float uhr; // Zeit in Sekunden. Nicht TIME: Damit gälte jedes Bauteil als bewegt und alle Lampen rechneten ihre Schatten in jedem Bild neu
global uniform float spiegelgrenze;

global uniform sampler2D lichtkarte : repeat_disable, filter_linear;
global uniform vec4 lichtfeld;   // Ecke der Karte in Metern, dahinter 1 / Größe
global uniform float lichtab;    // bis zu dieser Entfernung rechnen echte Lampen
global uniform float lichtkraft; // 0 Lampen aus, 1 an
vec3 fernlicht(vec3 ort, float weit, float oben) {
	if (lichtkraft < 0.005) return vec3(0.0);
	float da = smoothstep(lichtab * 0.72, lichtab, weit) * lichtkraft * (1.0 - 0.75 * smoothstep(24.0, 42.0, ort.y));
	return textureLod(lichtkarte, (ort.xz - lichtfeld.xy) * lichtfeld.zw, 0.0).rgb * da * mix(0.42, 1.0, clamp(oben, 0.0, 1.0));
}
uniform sampler2D muster : repeat_enable, filter_linear_mipmap_anisotropic;
#ifdef KRAN
global uniform float kranalter; // 0 frisch lackiert, 1 alt
float wurf(float n) { return fract(sin(n * 78.233 + 12.9898) * 43758.5453); }
#endif
uniform float staubhoehe = 1.1; // bis hier spritzt Straßendreck hoch
uniform float wasserhoehe = -3.6;

#ifdef CONTAINER
uniform sampler2DArray seiten : repeat_disable, filter_linear_mipmap_anisotropic; // rot: Schrift, grün: zweite Farbe, eine Ebene je Gestaltung
uniform sampler2D zeichen : repeat_disable, filter_linear_mipmap_anisotropic; // 0 bis 9, A bis Z
uniform sampler2D tuerschild : repeat_disable, filter_linear_mipmap_anisotropic;
uniform sampler2DArray tueren : repeat_disable, filter_linear_mipmap_anisotropic;
uniform vec3 schriftfarbe[18] : source_color;
uniform vec3 zweitfarbe[18] : source_color;
uniform int kuerzel[72];
uniform int art[4]; // Größencode, zum Beispiel 45G1
uniform vec3 halb = vec3(6.096, 2.896, 1.219); // halbe Länge, ganze Höhe, halbe Breite
uniform bool glatt = false; // mittlere und ferne Stufe: Sicken nur als Schattierung
varying flat vec4 eigen; // Lack, dazu Gestaltung und Zufallszahl
varying flat int ziffern; // sechsstellige Nummer
varying flat int pruefziffer;

float wuerfel(float n) { return fract(sin(n * 78.233 + 12.9898) * 43758.5453); }

// Wert eines Zeichens nach ISO 6346: A ist 10, Vielfache von 11 werden übersprungen
int zeichenwert(int i) { if (i < 10) return i; int n = i - 10; return i + (n >= 1 ? 1 : 0) + (n >= 11 ? 1 : 0) + (n >= 21 ? 1 : 0); }

float zeichnen(int z, float teil, float hoch, float b, float hoehe, vec2 gx, vec2 gy) {
	vec2 uv = vec2((float(z) + clamp(teil, 0.02, 0.98)) / 36.0, hoch / hoehe);
	vec2 k = vec2(1.0 / (36.0 * b), 1.0 / hoehe);
	return textureGrad(zeichen, uv, gx * k, gy * k).r;
}

// Containernummer, p in Metern ab links oben. Darunter der Größencode
float nummer(vec2 p, float hoehe, int reederei, vec2 gx, vec2 gy) {
	float b = hoehe * 0.80;
	if (p.x < 0.0 || p.y < 0.0) return 0.0;
	if (p.y > hoehe) {
		p -= vec2(5.0 * b, hoehe * 1.35); // zweite Zeile, eingerückt
		float n = floor(p.x / b);
		if (p.y < 0.0 || p.y > hoehe || n < 0.0 || n > 3.0) return 0.0;
		return zeichnen(art[int(n)], fract(p.x / b), p.y, b, hoehe, gx, gy);
	}
	float platz = p.x / b;
	float n = floor(platz);
	if (n < 4.0) return zeichnen(kuerzel[reederei * 4 + int(n)], fract(platz), p.y, b, hoehe, gx, gy);
	platz -= 0.5; n = floor(platz);
	if (n < 4.0) return 0.0;
	if (n < 10.0) return zeichnen((ziffern / int(pow(10.0, 9.0 - n) + 0.5)) % 10, fract(platz), p.y, b, hoehe, gx, gy);
	platz -= 0.5; n = floor(platz);
	if (n != 10.0) return 0.0;
	// Die Prüfziffer steht in einem Kästchen
	float teil = fract(platz);
	return max(zeichnen(pruefziffer, teil, p.y, b, hoehe, gx, gy), 1.0 - step(0.06, min(min(teil, 1.0 - teil), min(p.y, hoehe - p.y) / hoehe)));
}
#endif

#ifndef CONTAINER
// Grundfarben des einzelnen Modells. Welche gilt, steht im vierten Farbwert der Punkte
#ifdef MASSE
varying flat vec3 farbe1;
varying flat vec3 farbe2;
varying flat vec3 farbe3;
vec3 entpackt(float f) { int i = int(f + 0.5); return vec3(float((i >> 16) & 255), float((i >> 8) & 255), float(i & 255)) / 255.0; }
#else
instance uniform vec3 farbe1 = vec3(0.7);
instance uniform vec3 farbe2 = vec3(0.7);
instance uniform vec3 farbe3 = vec3(0.7);
#endif
#endif

varying vec3 lokal;
varying vec3 richtung;
varying vec3 welt;
varying flat int stoff;
varying float kante;
varying float schmutz;
varying float extra;

void vertex() {
	lokal = VERTEX;
	richtung = NORMAL;
	welt = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	stoff = int(CUSTOM0.x * 255.0 + 0.5);
	kante = CUSTOM0.y;
	schmutz = CUSTOM0.z;
	extra = CUSTOM0.w;
#ifdef MASSE
	farbe1 = entpackt(INSTANCE_CUSTOM.x); farbe2 = entpackt(INSTANCE_CUSTOM.y); farbe3 = entpackt(INSTANCE_CUSTOM.z);
#endif
#ifdef CONTAINER
	eigen = INSTANCE_CUSTOM;
	int wer = int(floor(eigen.a));
	ziffern = 100000 + int(wuerfel(fract(eigen.a) * 91.7) * 899999.0);
	int summe = 0, zwei = 1;
	for (int i = 0; i < 4; i++) { summe += zeichenwert(kuerzel[wer * 4 + i]) * zwei; zwei *= 2; }
	int teiler = 100000;
	for (int i = 0; i < 6; i++) { summe += ((ziffern / teiler) % 10) * zwei; zwei *= 2; teiler /= 10; }
	pruefziffer = (summe % 11) % 10;
#endif
}

void fragment() {
#ifdef KAI
	if (welt.y < wasserhoehe && CAMERA_POSITION_WORLD.y < wasserhoehe) discard; // im Spiegelbild fehlt alles unter Wasser
#endif
	vec3 farbe = COLOR.rgb;
#ifndef CONTAINER
	if (COLOR.a < 0.9) farbe *= COLOR.a > 0.62 ? farbe1 : (COLOR.a > 0.37 ? farbe2 : farbe3);
#endif
	farbe = pow(farbe, vec3(2.2));
	vec3 r = normalize(richtung);
	vec3 a = abs(r);
	vec3 lx = dFdx(lokal), ly = dFdy(lokal);
	vec2 uv, gx, gy;
	if (a.x > a.y && a.x > a.z) { uv = lokal.zy; gx = lx.zy; gy = ly.zy; }
	else if (a.y > a.z) { uv = lokal.xz; gx = lx.xz; gy = ly.xz; }
	else { uv = lokal.xy; gx = lx.xy; gy = ly.xy; }
	vec2 schub = vec2(0.0);
#ifdef CONTAINER
	int reederei = int(floor(eigen.a));
	float zufall = fract(eigen.a);
	schub = vec2(wuerfel(zufall * 17.0), wuerfel(zufall * 29.0)) * 7.0; // jeder Container hat andere Flecken
#endif
	vec4 grob = textureGrad(muster, uv / 3.7 + schub, gx / 3.7, gy / 3.7);
	vec4 fein = textureGrad(muster, uv.yx / 0.9 + 0.37 + schub, gx.yx / 0.9, gy.yx / 0.9);
	float senkrecht = 1.0 - smoothstep(0.3, 0.8, a.y);
	float oben = smoothstep(0.5, 0.95, r.y);
	float rau = 0.5, metall = 0.0, glanz = 0.5;
	vec3 licht = vec3(0.0);

#ifdef CONTAINER
	float alter = smoothstep(0.35, 1.0, wuerfel(zufall * 53.0)); // die meisten sind gepflegt, wenige alt
	if (stoff == 0) {
		farbe = pow(abs(eigen.rgb), vec3(2.2));
		vec2 schrift = vec2(0.0);
		if (abs(lokal.z) > halb.z - 0.075 && a.y < 0.6 && a.z > 0.3) {
			float s = sign(lokal.z);
			vec2 q = vec2(halb.x + s * lokal.x, halb.y - lokal.y);
			vec2 qx = vec2(s * lx.x, -lx.y), qy = vec2(s * ly.x, -ly.y);
			vec2 k = vec2(0.5 / halb.x, 1.0 / halb.y);
			schrift = textureGrad(seiten, vec3(q * k, float(reederei)), qx * k, qy * k).rg;
			schrift.r = max(schrift.r, nummer(q - vec2(halb.x * 2.0 - 2.62, 0.33), 0.20, reederei, qx, qy));
		} else if (lokal.x > halb.x - 0.08 && a.x > 0.6) {
			vec2 q = vec2(halb.z - lokal.z, halb.y - lokal.y), qx = vec2(-lx.z, -lx.y), qy = vec2(-ly.z, -ly.y);
			schrift = textureGrad(tueren, vec3(q / 2.9, float(reederei)), qx / 2.9, qy / 2.9).rg;
			schrift.r = max(schrift.r, textureGrad(tuerschild, vec2(q.x + 0.231, q.y) / 2.9, qx / 2.9, qy / 2.9).r);
			schrift.r = max(schrift.r, nummer(q - vec2(1.33, 0.30), 0.105, reederei, qx, qy));
		} else if (lokal.y > halb.y - 0.05 && a.y > 0.6 && halb.x - lokal.x < 1.0) {
			schrift.r = nummer(vec2(1.0 - lokal.z, lokal.x - halb.x + 0.85), 0.20, reederei, lx.zx * vec2(-1.0, 1.0), ly.zx * vec2(-1.0, 1.0));
		}
		schrift *= 1.0 - smoothstep(0.62, 0.80, fein.b * 0.7 + grob.r * 0.35) * (0.3 + 0.7 * alter);
		farbe = mix(farbe, zweitfarbe[reederei], schrift.g * 0.94);
		farbe = mix(farbe, schriftfarbe[reederei], schrift.r * 0.94);
		if (eigen.r < 0.0 && lokal.y > halb.y - 0.05 && r.y > 0.4) farbe *= 0.04; // darüber steht ein Container, in die Fuge fällt kein Licht
	}
	if (glatt && stoff == 0) {
		// Sicken als Schattierung. Wird es zu klein für den Bildschirm, bleibt nur ihre mittlere Helligkeit
		bool lange = a.z > 0.6, dach = a.y > 0.6;
		float weg = (lange || dach) ? lokal.x : lokal.z;
		float teil = dach ? 0.209 : 0.278;
		float w = fract(weg / teil + 0.5);
		float breit = length(vec2(dFdx(weg), dFdy(weg))) / teil;
		float da = (1.0 - smoothstep(0.08, 0.27, breit)) * (dach ? 0.35 : 1.0);
		float kw = max(breit * 0.6, 0.01); // Kanten so weich wie ein Bildpunkt
		vec3 zumRand = vec3(halb.x - abs(lokal.x), min(lokal.y - 0.165, halb.y - 0.085 - lokal.y), halb.z - abs(lokal.z));
		float feld = step(0.13, lange || dach ? zumRand.x : zumRand.z) * (dach ? 1.0 : step(0.0, zumRand.y));
		if (richtung.x > 0.6) feld = 0.0;
		float tief = smoothstep(0.14 - kw, 0.38 + kw, w) - smoothstep(0.62 - kw, 0.86 + kw, w);
		float hang = (smoothstep(0.14 - kw, 0.14 + kw, w) - smoothstep(0.38 - kw, 0.38 + kw, w)) - (smoothstep(0.62 - kw, 0.62 + kw, w) - smoothstep(0.86 - kw, 0.86 + kw, w));
		vec3 kipp = (lange || dach) ? vec3(1.0, 0.0, 0.0) : vec3(0.0, 0.0, 1.0);
		NORMAL = normalize(NORMAL + ((VIEW_MATRIX * MODEL_MATRIX * vec4(kipp, 0.0)).xyz) * hang * 0.55 * da * feld);
		farbe *= 1.0 - feld * mix(0.10, 0.22 * tief, da) * (dach ? 0.4 : 1.0);
	}
#endif

	if (stoff == 3) { // Leuchte
		float an = smoothstep(0.25, 0.6, nacht);
		if (extra < 0.02) an = 0.25 + 0.75 * smoothstep(0.80, 0.95, sin(uhr * 5.2 + lokal.x)); // Rundumlicht, läuft immer
		licht = farbe * (extra < 0.02 ? 14.0 : 22.0 * extra) * an;
		farbe = mix(vec3(0.45), farbe, 0.72);
		rau = 0.12;
	} else {
		if (stoff == 2 && extra > 0.25 && extra < 0.35) { // Lauffläche: Stollen um die Achse des Rades
			vec2 quer = normalize(lokal.xy);
			float r = length(lokal.xy);
			float lauf2 = smoothstep(0.75, 0.95, dot(normalize(richtung).xy, quer));
			float anzahl = floor(6.2832 * r / 0.13);
			float w = atan(lokal.y, lokal.x) / 6.2832 * anzahl;
			float schulter = fract(lokal.z * 3.3) - 0.5;
			float fug = abs(fract(w + sign(schulter) * 0.25 + abs(schulter) * 1.2) - 0.5) * 2.0;
			float weich2 = max(length(vec2(dFdx(lokal.x) + dFdx(lokal.y), dFdy(lokal.x) + dFdy(lokal.y))) / 0.065, 0.05);
			float nut = (1.0 - smoothstep(0.34 - weich2, 0.34 + weich2, fug)) * (1.0 - smoothstep(0.35, 0.9, weich2));
			farbe *= 1.0 - 0.72 * nut * lauf2;
		}
		if (stoff == 6) { // Warnstreifen
			float s = (uv.x + uv.y) / 0.42;
			float weich = length(vec2(dot(gx, vec2(1.0)), dot(gy, vec2(1.0)))) / 0.42;
			float band = abs(fract(s) - 0.5) - 0.25;
			farbe = mix(farbe, vec3(0.012), smoothstep(-weich, weich, band) * (1.0 - smoothstep(0.3, 0.6, weich)) + 0.5 * smoothstep(0.3, 0.6, weich));
		}
		if (stoff == 0 || stoff == 6) {
#ifdef CONTAINER
			rau = 0.34 + 0.22 * fein.g + 0.12 * grob.r;
			farbe *= 0.90 + 0.18 * grob.r;
#else
			// Zwei Größen übereinander, sonst sieht man auf großen Flächen das Kachelmuster
			float weit = textureGrad(muster, uv.yx / 17.3 + 0.21, gx.yx / 17.3, gy.yx / 17.3).r;
			grob.r = mix(grob.r, weit, 0.65);
			rau = 0.40 + 0.10 * fein.g + 0.05 * grob.r;
			farbe *= 0.95 + 0.09 * grob.r;
#endif
			float grau = dot(farbe, vec3(0.3, 0.5, 0.2));
			farbe = mix(farbe, vec3(grau) * 1.08 + 0.012, 0.05 + 0.10 * oben * grob.r); // von der Sonne ausgeblichen
			// Abplatzer sitzen an Kanten und sind selten
			float ab = smoothstep(0.62, 0.78, fein.b * (0.35 + 0.75 * kante) + 0.30 * grob.r * kante) * schmutz * 1.6;
#ifdef KRAN
			ab *= smoothstep(0.05, 0.6, kranalter) * 1.3;
#endif
			farbe = mix(farbe, mix(vec3(0.075, 0.062, 0.055), vec3(0.125, 0.058, 0.030), fein.g), clamp(ab, 0.0, 0.85));
			rau = mix(rau, 0.8, clamp(ab, 0.0, 1.0));
#ifdef KRAN
			float ka = kranalter;
			// Neu ist der Lack satt und glänzt. Alt ist er kreidig und heller, oben und an der Sonnenseite zuerst
			float sonne = 0.45 + 0.35 * r.y + 0.30 * max((MODEL_NORMAL_MATRIX * r).z, 0.0);
			float kreide = clamp(ka * 1.15 * (0.55 + 0.6 * grob.r) * (0.6 + 0.7 * sonne), 0.0, 0.78);
			float hell = max(max(farbe.r, farbe.g), farbe.b);
			farbe = mix(farbe, mix(vec3(grau), farbe, 0.55) * 0.92 + vec3(0.13) * (0.35 + 0.65 * hell), kreide * (stoff == 0 ? 0.72 : 0.4));
			rau = mix(0.26 + 0.08 * fein.g, 0.72, clamp(ka * 0.9 + kreide * 0.3, 0.0, 1.0));
			float rost = 0.0, fahne = 0.0;
			if (stoff == 0 && extra < 0.97) {
				// Großes Blech: Achse und Lage quer stehen in „extra“
				int achse = extra < 0.32 ? 0 : (extra < 0.64 ? 1 : 2);
				float t = clamp((extra - (0.02 + 0.32 * float(achse))) / 0.28, 0.0, 1.0);
				vec3 ax = achse == 0 ? vec3(1.0, 0.0, 0.0) : (achse == 1 ? vec3(0.0, 1.0, 0.0) : vec3(0.0, 0.0, 1.0));
				vec3 cx = normalize(cross(ax, r));
				vec2 dc = vec2(dot(lx, cx), dot(ly, cx)), dt = vec2(dFdx(extra), dFdy(extra)) / 0.28;
				float steil = dot(dt, dc) / max(dot(dc, dc), 1e-9);  // Anteil je Meter, mit Vorzeichen
				float breit = clamp(1.0 / max(abs(steil), 1e-3), 0.2, 9.0);
				float weg = dot(lokal, ax) + 0.7, px = max(length(vec2(dot(lx, ax), dot(ly, ax))), 1e-4), pc = max(length(dc), 1e-4);
				const float LANG = 3.1;
				float feld = floor(weg / LANG), rest = (fract(weg / LANG) - 0.5) * LANG;  // Stoß bei rest = ±LANG/2
				float zumStoss = LANG * 0.5 - abs(rest);
				float zumRand = min(t, 1.0 - t) * breit;
				// Schweißraupe quer: hebt sich wenige Millimeter ab und fängt Licht
				float rw = 0.014, sicht = 1.0 - smoothstep(0.010, 0.05, px);
				float hang = -sign(rest) * exp(-pow(zumStoss / rw - 0.8, 2.0)) * sicht;
				float dunkel = exp(-pow(zumStoss / max(rw * 1.6, px), 2.0)) * min(1.0, rw * 1.6 / max(px, rw * 1.6));
				// Kehlnaht längs, drei Fingerbreit vom Rand, dort steht der Gurt über
				float sichtc = 1.0 - smoothstep(0.010, 0.05, pc);
				float d = zumRand - 0.045;
				float quer = (breit > 0.7 ? 1.0 : 0.0) * exp(-pow(d / 0.012, 2.0)) * sign(d) * sichtc;
				dunkel = max(dunkel, (breit > 0.7 ? 0.8 : 0.0) * exp(-pow(d / max(0.02, pc), 2.0)) * min(1.0, 0.02 / max(pc, 0.02)));
				// Zwischen den Steifen dahinter zieht sich das Blech ein wenig ein
				float st = 0.62, ruhig = 1.0 - smoothstep(0.08, 0.30, px);
				float beule = sin(6.2832 * weg / st) * sin(3.1416 * t) * (0.6 + 0.8 * grob.r) * ruhig;
				float beulq = cos(3.1416 * t * max(1.0, floor(breit / 0.8))) * sin(3.1416 * fract(weg / st)) * ruhig;
				vec3 kipp = ax * (hang * 0.55 + beule * 0.020) + cx * (quer * 0.45 + beulq * 0.012);
				NORMAL = normalize(NORMAL + (VIEW_MATRIX * MODEL_MATRIX * vec4(kipp, 0.0)).xyz);
				// Jedes Blech altert etwas anders, später kommen ausgebesserte Stellen dazu
				float blech = wurf(feld * 3.7 + float(achse) * 11.0 + floor(dot(r, vec3(3.0, 5.0, 7.0)) + 20.0));
				farbe *= 1.0 + (blech - 0.5) * (0.035 + 0.13 * ka);
				float flick = step(1.0 - 0.22 * smoothstep(0.35, 1.0, ka), wurf(blech * 91.0)) * smoothstep(0.35, 0.40, abs(rest) / LANG + 0.18 * step(0.5, blech));
				farbe = mix(farbe, farbe * 0.80, flick * smoothstep(0.02, 0.03, zumRand));
				farbe *= 1.0 - dunkel * (0.16 + 0.34 * ka);
				// Rost beginnt an den Nähten und läuft mit dem Regen herab
				float korn = fein.b * 0.7 + grob.r * 0.45;
				rost = smoothstep(1.02 - 0.55 * ka, 1.16 - 0.45 * ka, korn + 0.30 * exp(-zumStoss * 14.0) + 0.22 * exp(-zumRand * 11.0)) * smoothstep(0.12, 0.5, ka);
				float qu = dot(lokal, cx);
				float strich = textureLod(muster, vec2(qu / 1.9 + blech * 0.0, lokal.y / 34.0), clamp(log2(pc * 512.0 / 1.9), 0.0, 8.0)).b;
				float strich2 = textureLod(muster, vec2(qu / 0.7 + 0.31, lokal.y / 21.0 + 0.5), clamp(log2(pc * 512.0 / 0.7), 0.0, 8.0)).r;
				float fall;
				if (achse == 1) fall = (rest < 0.0 ? LANG * 0.5 - rest - LANG * 0.0 : LANG * 0.5 - rest); // Weg unter dem Stoß darüber
				else fall = (steil * cx.y > 0.0 ? 1.0 - t : t) * breit;                                   // Weg unter der Oberkante
				float quell = smoothstep(0.52, 0.80, strich * 0.62 + strich2 * 0.48);
				fahne = senkrecht * quell * exp(-fall / mix(0.4, 1.9, ka)) * smoothstep(0.08, 0.7, ka);
			}
			rost = max(rost, smoothstep(0.85 - 0.35 * ka, 1.0 - 0.25 * ka, fein.b * 0.55 + 0.55 * kante * grob.r + 0.12) * kante * ka);
			farbe = mix(farbe, farbe * vec3(0.62, 0.47, 0.38), clamp(fahne * 1.1, 0.0, 0.8));
			farbe = mix(farbe, vec3(0.135, 0.056, 0.028) * (0.65 + 0.7 * fein.g), clamp(rost, 0.0, 0.92));
			rau = mix(rau, 0.88, clamp(max(rost, fahne * 0.6), 0.0, 1.0));
			// Fahrwerk: Fett, Bremsstaub und Dreck
			float tief = 1.0 - smoothstep(0.6, 3.8, welt.y + 1.4 * (grob.r - 0.5));
			float fett = tief * smoothstep(0.30, 0.72, grob.r * 0.6 + fein.g * 0.5) * (0.22 + 0.62 * ka);
			farbe = mix(farbe, vec3(0.030, 0.026, 0.022) + farbe * 0.16, fett);
			rau = mix(rau, 0.62, fett);
#endif
		} else if (stoff == 1) { // blanker oder verzinkter Stahl
			metall = 0.75; rau = 0.38 + 0.25 * fein.g; farbe *= 0.80 + 0.30 * grob.r;
		} else if (stoff == 2) {
			rau = 0.82 + 0.1 * fein.g; glanz = 0.3; farbe = mix(farbe, vec3(0.085, 0.080, 0.072), 0.35 * grob.r * schmutz + 0.15 * oben);
		} else if (stoff == 4) {
			rau = 0.88; glanz = 0.3; farbe *= 0.72 + 0.34 * grob.r + 0.18 * fein.g;
			farbe = mix(farbe, farbe * vec3(0.50, 0.49, 0.46), senkrecht * smoothstep(0.50, 1.0, grob.a) * 0.38);
			farbe *= 1.0 - 0.35 * smoothstep(0.7, 0.9, fein.b) * kante;
		} else if (stoff == 5) {
			rau = 0.45 + 0.2 * fein.g; farbe *= 0.92 + 0.12 * grob.r;
		} else if (stoff == 7) {
			rau = 0.6; metall = 0.4; glanz = 0.4;
		} else if (stoff == 8) { // Spundwand: alter Stahl, matt, mit wenig Rost
			rau = 0.85; glanz = 0.35;
			farbe = mix(farbe, vec3(0.115, 0.066, 0.042), 0.25 + 0.55 * smoothstep(0.35, 0.8, grob.r * 0.6 + grob.a * 0.5));
			farbe *= 0.75 + 0.45 * fein.g;
		} else {
			rau = 0.75; glanz = 0.35; farbe *= 0.92 + 0.14 * grob.r;
		}
#ifdef CONTAINER
		if (stoff == 0) { // Beulen und wenig Rost, der vor allem unten und an Kanten sitzt
			float unten = 1.0 - smoothstep(0.05, 0.6, lokal.y);
			float rost = alter * smoothstep(0.66, 0.86, 0.55 * fein.b + 0.35 * grob.r + 0.16 * unten + 0.14 * kante + 0.10 * alter);
			farbe = mix(farbe, vec3(0.135, 0.058, 0.030) * (0.7 + 0.6 * fein.g), rost * 0.85);
			rau = mix(rau + 0.10 * alter, 0.85, rost);
			farbe = mix(farbe, vec3(dot(farbe, vec3(0.33))) * 1.15 + 0.01, 0.16 * alter);
			vec2 g = vec2(textureGrad(muster, (uv + vec2(0.12, 0.0)) / 5.2 + schub, gx, gy).r - textureGrad(muster, (uv - vec2(0.12, 0.0)) / 5.2 + schub, gx, gy).r,
				textureGrad(muster, (uv + vec2(0.0, 0.12)) / 5.2 + schub, gx, gy).r - textureGrad(muster, (uv - vec2(0.0, 0.12)) / 5.2 + schub, gx, gy).r);
			vec3 beule = a.z > 0.6 ? vec3(g.x, g.y, 0.0) : (a.y > 0.6 ? vec3(g.x, 0.0, g.y) : vec3(0.0, g.y, g.x));
			NORMAL = normalize(NORMAL + (VIEW_MATRIX * MODEL_MATRIX * vec4(beule, 0.0)).xyz * (0.025 + 0.075 * alter));
		}
#endif
		// Staub oben, Läufer an Wänden, Straßendreck unten. Alles sparsam.
		vec3 dreck = vec3(0.105, 0.092, 0.075);
		float staub = oben * (0.10 + 0.30 * fein.g) * (0.4 + schmutz);
		float lauf = senkrecht * smoothstep(0.6, 1.0, grob.a) * 0.34 * schmutz;
#ifdef CONTAINER
		float boden = lokal.y;
#else
		float boden = welt.y; // Teile wie Ausleger und Katze haben ihren Nullpunkt hoch oben
#endif
		float spritz = (1.0 - smoothstep(0.1, staubhoehe, boden)) * smoothstep(0.25, 0.75, fein.g + 0.25 * grob.r) * 0.75 * schmutz;
		farbe = mix(farbe, farbe * 0.42, lauf);
		farbe = mix(farbe, dreck, clamp(max(staub, spritz), 0.0, 0.7));
		rau = mix(rau, 0.9, clamp(max(staub, spritz) * 1.3, 0.0, 1.0));
		metall *= 1.0 - clamp(max(staub, spritz) * 1.4, 0.0, 1.0);
#ifdef KAI
		// Tidestreifen: unten nass und grün, darüber ein heller Salzrand
		float hoch = welt.y - wasserhoehe + 0.5 * (grob.g - 0.5) + 0.25 * (fein.g - 0.5);
		float alge = 1.0 - smoothstep(0.35, 1.05, hoch);
		farbe = mix(farbe, mix(vec3(0.030, 0.040, 0.018), vec3(0.055, 0.062, 0.026), fein.g), alge * 0.88);
		float muschel = smoothstep(0.60, 0.80, fein.b + 0.25 * fein.g) * (1.0 - smoothstep(0.25, 0.75, hoch));
		farbe = mix(farbe, vec3(0.16, 0.155, 0.14), muschel * 0.45);
		farbe = mix(farbe, farbe * 1.18 + 0.012, smoothstep(0.9, 1.2, hoch) * (1.0 - smoothstep(1.2, 1.7, hoch)) * 0.5);
		rau = mix(rau, 0.28, (1.0 - smoothstep(0.10, 0.45, hoch)));
		metall *= 1.0 - alge;
#endif
	}
	ALBEDO = farbe;
	ROUGHNESS = rau;
	METALLIC = metall;
	SPECULAR = glanz;
	// Im Spiegelbild des Wassers sind Lampen gedeckelt. Ihren Glanz rechnet das Wasser selbst, sonst flackert er
	EMISSION = CAMERA_POSITION_WORLD.y < -3.6 ? min(licht, vec3(spiegelgrenze)) : licht;
	EMISSION += farbe * (1.0 - metall) * fernlicht(welt, length(VERTEX), r.y);
}
