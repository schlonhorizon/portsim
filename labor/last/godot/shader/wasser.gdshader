shader_type spatial;
render_mode ambient_light_disabled;
// Trübes Hafenwasser. Das Spiegelbild kommt von einer zweiten Kamera unter der Wasserfläche.
// Damit nichts flackert: Wellen, die kleiner als ein Bildpunkt sind, verschwinden aus der Form und werden zu Rauheit. Lampen spiegeln sich
// nicht als einzelne helle Punkte des Spiegelbilds, sondern werden aus Ort und Stärke gerechnet.
uniform sampler2D spiegel : source_color, repeat_disable, filter_linear;
uniform sampler2D wellen_a : repeat_enable, filter_linear_mipmap;
uniform sampler2D wellen_b : repeat_enable, filter_linear_mipmap;
uniform vec3 himmelslicht = vec3(0.5);
uniform float zeit = 0.0;
uniform float lampen_an = 0.0;
uniform int lampen_zahl = 0;
uniform vec4 lampen_ort[512];    // xyz Ort, w Kosinus des halben Kegels, -1 leuchtet rundum
uniform vec4 lampen_hin[512];    // xyz Richtung des Kegels, w Stärke
uniform vec3 lampen_farbe[512];
// Je Lampe eine Karte, von wo auf dem Wasser man sie sieht: waagrecht die Richtung, senkrecht der Abstand r / (r + 60 m). Gefüllt in Lichtsicht.cs mit echten Strahlen
uniform sampler2DArray sicht : repeat_enable, filter_linear;
uniform int pruef_lampe = -1;    // nur für die Prüfung: zeigt die Sicht dieser Lampe als Helligkeit
uniform float seegang = 0.0;     // 0 ruhig wie in labor/modelle, 1 hohe Wellen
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
varying float rau;              // Streuung der Neigung im Bildpunkt
varying vec3 glatt;             // Wassernormale im Raum

// Eine Wellenlage: xy Neigung, z Höhe, w Streuung, die im Bildpunkt verloren geht
vec4 lage(sampler2D t, vec2 p, float gross, float welle, float stark, float punkt) {
	float bleibt = exp(-pow(punkt / welle, 2.0) * 3.0);
	vec4 w = textureLod(t, p / gross, log2(max(punkt * 0.7 * 1024.0 / gross, 1.0)));
	return vec4((w.xy * 2.0 - 1.0) * stark * bleibt, w.z, stark * stark * 0.09 * (1.0 - bleibt * bleibt));
}

// Wie viel der Lampe man von dieser Stelle des Wassers sieht. 1 ist frei
float freie_sicht(vec3 von, int i) {
	vec2 d = von.xz - lampen_ort[i].xz;
	float r = length(d);
	return textureLod(sicht, vec3(atan(d.y, d.x) / 6.2831853, clamp(r / (r + 60.0), 0.004, 0.996), float(i)), 0.0).r;
}

void vertex() {
	ort = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	ruhe = ort.xz;
	if (seegang > 0.0) { float hoch = see(ort.xz, 0.012 * distance(ort, CAMERA_POSITION_WORLD)).x; VERTEX.y += hoch; ort.y += hoch; }
}

void fragment() {
	float weit = length(VERTEX);
	float t = zeit;
	vec2 p = ruhe;
	vec2 q = mat2(vec2(0.83, 0.56), vec2(-0.56, 0.83)) * p;
	vec2 dx = dFdx(p), dy = dFdy(p);
	float punkt = max(length(dx), length(dy));       // so viele Meter Wasser liegen in einem Bildpunkt
	vec4 a = lage(wellen_b, p + vec2(0.33, 0.22) * t, 5.3, 0.55, 0.85, punkt);
	vec4 b = lage(wellen_b, q + vec2(-0.31, 0.45) * t, 11.0, 1.1, 0.60, punkt);
	vec4 c = lage(wellen_a, p + vec2(0.52, 0.34) * t, 43.0, 4.5, 0.42, punkt);
	vec4 d = lage(wellen_a, q + vec2(-0.55, 0.83) * t, 139.0, 14.0, 0.35, punkt);
	float wind = 0.55 + 0.9 * textureLod(wellen_a, p / 410.0 + 0.0007 * t, log2(max(punkt * 2.5, 1.0))).z;
	float stark = 0.125 * wind * (1.0 + 0.9 * seegang);
	vec2 s = (a.xy + b.xy + c.xy + d.xy) * stark;
	float streu = (a.w + b.w + c.w + d.w) * stark * stark;
	if (seegang > 0.0) s += see(p, punkt).yz;
	// Ändert sich die Neigung von Bildpunkt zu Bildpunkt stark, zählt auch das als Streuung
	vec2 sx = dFdx(s), sy = dFdy(s);
	rau = streu + 0.00020 + min(0.45 * (dot(sx, sx) + dot(sy, sy)), 0.004);
	vec3 nw = normalize(vec3(-s.x, 1.0, -s.y));
	glatt = nw;
	vec3 vw = normalize(CAMERA_POSITION_WORLD - ort);
	NORMAL = normalize((VIEW_MATRIX * vec4(nw, 0.0)).xyz);
	float schraeg = clamp(dot(nw, vw) + sqrt(streu) * 0.35, 0.0, 1.0);
	float fres = 0.035 + 0.965 * pow(1.0 - schraeg, 4.2);
	fres = min(fres, 0.92);
	// Spiegelbild, entlang der Blickrichtung um die verlorene Streuung verwischt
	vec2 b0 = SCREEN_UV;
	vec2 versatz = (VIEW_MATRIX * vec4(nw - vec3(0.0, 1.0, 0.0), 0.0)).xy;
	b0.y = 1.0 - b0.y;
	b0 += vec2(versatz.x, -versatz.y) * vec2(0.40, 0.95);
	float hoch = sqrt(streu) * 1.15 + 0.0065, breit = sqrt(streu) * 0.16 + 0.0022;
	vec3 bild = vec3(0.0);
	float summe = 0.0;
	for (int i = -5; i <= 5; i++) {
		float u = float(i) / 5.0;
		float g = exp(-2.2 * u * u);
		vec2 o = vec2((i & 1) == 0 ? breit : -breit, u * hoch * 1.6);
		bild += textureLod(spiegel, clamp(b0 + o, vec2(0.002), vec2(0.998)), 0.0).rgb * g;
		summe += g;
	}
	bild /= summe;
	// Lampen: Glanz einer rauen Fläche, für jede Lampe genau gerechnet
	vec3 glanz = vec3(0.0);
	if (lampen_an > 0.005) {
		for (int i = 0; i < lampen_zahl; i++) {
			vec3 l = lampen_ort[i].xyz - ort;
			float dd = dot(l, l);
			l *= inversesqrt(dd);
			vec3 h = normalize(l + vw);
			vec2 e = -h.xz / h.y - s;
			float weite = rau + 9.0 / dd;          // die Lampe selbst ist auch nicht punktförmig
			float x = dot(e, e) / (2.0 * weite);
			if (x > 12.0) continue;
			float kegel = (lampen_ort[i].w < -0.99 ? 1.0 : 0.10 + 0.90 * smoothstep(lampen_ort[i].w - 0.35, lampen_ort[i].w + 0.10, dot(-l, lampen_hin[i].xyz)));
			float dichte = exp(-x) / (6.2832 * weite * pow(h.y, 4.0));
			float f = 0.035 + 0.965 * pow(1.0 - clamp(dot(vw, h), 0.0, 1.0), 4.2);
			float hell = lampen_hin[i].w * kegel * f * dichte / (4.0 * max(vw.y, 0.07) * dd);
			if (hell < 0.0004) continue; // unsichtbar, die Karte muss nicht gelesen werden
			glanz += lampen_farbe[i] * hell * freie_sicht(ort, i);
		}
		glanz *= lampen_an;
		glanz = glanz / (1.0 + max(glanz.r, max(glanz.g, glanz.b)) * 0.16);
	}
	float hoehe = c.z;
	vec3 koerper = mix(vec3(0.0070, 0.0105, 0.0095), vec3(0.0165, 0.0225, 0.0190), clamp(hoehe + 1.2 * dot(s, vec2(0.6, 0.8)), 0.0, 1.0));
	// An der Mauer schwappt es ein wenig
	float saum = 1.0 - smoothstep(0.02, 0.30 + 0.22 * hoehe, (weit < 260.0 ? ufer(ort.xz) : 9.0) - 0.05 + 0.25 * (texture(wellen_b, p / 5.0 + 0.03 * t).b - 0.5));
	koerper = mix(koerper, vec3(0.10, 0.11, 0.10), saum * 0.45);
	ALBEDO = koerper;
	EMISSION = koerper * himmelslicht * (1.0 - fres) + bild * fres + glanz;
	ROUGHNESS = 0.2;
	if (pruef_lampe >= 0) { ALBEDO = vec3(0.0); EMISSION = vec3(freie_sicht(ort, pruef_lampe)); }
}

void light() {
	if (pruef_lampe < 0) {
		DIFFUSE_LIGHT += max(dot(NORMAL, LIGHT), 0.0) * ATTENUATION * LIGHT_COLOR / PI;
		if (LIGHT_IS_DIRECTIONAL) {
			// Sonne und Mond auf der rauen Fläche
			vec3 h = normalize(LIGHT + VIEW);
			vec3 hw = (INV_VIEW_MATRIX * vec4(h, 0.0)).xyz;
			vec3 vw = (INV_VIEW_MATRIX * vec4(VIEW, 0.0)).xyz;
			float weite = rau + 0.0006;
			vec2 e = -hw.xz / max(hw.y, 0.05) + glatt.xz / glatt.y;
			float dichte = exp(-dot(e, e) / (2.0 * weite)) / (6.2832 * weite);
			float f = 0.035 + 0.965 * pow(1.0 - clamp(dot(VIEW, h), 0.0, 1.0), 4.2);
			SPECULAR_LIGHT += min(LIGHT_COLOR / PI * f * dichte / (4.0 * max(vw.y, 0.08)), vec3(6.0)) * ATTENUATION;
		}
	}
}
