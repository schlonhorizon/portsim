shader_type spatial;
// Schichten nach dem Konzept, Abschnitt 7: Material, Struktur, Gebrauch, Markierung
// „alter“ geht von 0 (frisch asphaltiert, glatt) bis 1 (jahrzehntelang befahren). Jeder Riss, Flicken und Fleck hat ein eigenes Alter, ab dem er da ist
global uniform float alter;
global uniform float nass;
uniform bool modul = true; // falsch: Hinterland ohne Schienen und Markierung

global uniform sampler2D lichtkarte : repeat_disable, filter_linear;
global uniform vec4 lichtfeld;   // Ecke der Karte in Metern, dahinter 1 / Größe
global uniform float lichtab;    // bis zu dieser Entfernung rechnen echte Lampen
global uniform float lichtkraft; // 0 Lampen aus, 1 an
vec3 fernlicht(vec3 ort, float weit, float oben) {
	if (lichtkraft < 0.005) return vec3(0.0);
	float da = smoothstep(lichtab * 0.72, lichtab, weit) * lichtkraft * (1.0 - 0.75 * smoothstep(24.0, 42.0, ort.y));
	return textureLod(lichtkarte, (ort.xz - lichtfeld.xy) * lichtfeld.zw, 0.0).rgb * da * mix(0.42, 1.0, clamp(oben, 0.0, 1.0));
}
uniform sampler2D asphalt : repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D beton : repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D muster : repeat_enable, filter_linear_mipmap_anisotropic; // Risse, Wolken, Mulden, Bewuchs
uniform sampler2D zeichnung : repeat_disable, filter_linear_mipmap_anisotropic; // weiß, gelb, Reifen und Öl
uniform vec4 feld = vec4(-82.0, -82.0, 164.0, 82.0);
uniform vec4 flicken[10];
uniform float flicken_seit[10];
uniform float wiese_ab = 0.0;
uniform float schiene_a = -3.5;
uniform float schiene_b = -33.98;
varying vec3 ort;
varying vec2 eigen;

void vertex() { ort = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz; eigen = modul ? VERTEX.xz : vec2(0.0, 900.0); }

float kasten(vec2 p, vec4 k, float weich) {
	vec2 d = abs(p - k.xy) - k.zw;
	return 1.0 - smoothstep(-weich, weich, max(d.x, d.y));
}

void fragment() {
	vec2 p = ort.xz;
	vec2 q = vec2(mod(eigen.x + 55.0, 110.0) - 55.0, eigen.y < -49.0 ? -49.0 - mod(-49.0 - eigen.y, 27.0) : eigen.y); // hinter der Straße wiederholen sich die Blockreihen alle 27 m
	bool kreuzung = eigen.y < -49.0 && (abs(eigen.x) > 199.0 || abs(eigen.x) < 18.0);
	float weit = length(VERTEX);
	float pixel = max(length(dFdx(p)), length(dFdy(p)));
	vec4 m = texture(muster, p / 17.0);
	vec4 m2 = texture(muster, p.yx / 47.0 + 0.23);
	vec4 a1 = texture(asphalt, p / 1.6);
	vec4 a2 = texture(asphalt, p.yx / 2.3 + 0.41);
	vec4 a = mix(a1, a2, smoothstep(0.4, 0.6, m.g)); // zwei Größen gemischt, damit sich nichts sichtbar wiederholt
	vec4 b = texture(beton, p / 3.0);

	// 1 Material: Asphalt, dazu Betonbalken unter den Kranschienen
	float alt = alter;
	// Frischer Asphalt ist dunkel, eben und gleichmäßig. Später bleicht er aus, das Korn tritt hervor und die Fläche wird wolkig
	vec3 farbe = mix(vec3(0.040, 0.042, 0.046), mix(vec3(0.062, 0.065, 0.068), vec3(0.112, 0.112, 0.110), mix(0.5, m2.g, 0.3 + 0.7 * alt)), smoothstep(0.0, 0.75, alt)) * mix(1.0, 0.40 + 1.35 * a.b, 0.35 + 0.65 * alt);
	vec2 n = (a.xy * 2.0 - 1.0) * mix(0.22, 0.60, alt);
	float rau = mix(0.80, 0.93, smoothstep(0.0, 0.4, alt));
	float za = abs(q.y - schiene_a), zb = abs(q.y - schiene_b);
	float balken = 1.0 - smoothstep(0.95 - pixel, 0.95 + pixel, min(za, zb));
	vec3 grau = mix(vec3(0.225, 0.220, 0.205), vec3(0.335, 0.325, 0.300), mix(0.9, m.g, alt)) * (0.55 + 0.75 * b.b);
	farbe = mix(farbe, grau, balken);
	n = mix(n, (b.xy * 2.0 - 1.0) * 0.30, balken);

	// 2 Struktur: Flicken, Fugen, Risse
	float naht = 0.0;
	for (int i = 0; i < 10; i++) {
		float f = kasten(q, flicken[i], 0.02 + pixel) * (1.0 - balken) * smoothstep(flicken_seit[i], flicken_seit[i] + 0.02, alt);
		float innen = kasten(q, flicken[i] - vec4(0.0, 0.0, 0.07, 0.07), 0.02 + pixel);
		farbe = mix(farbe, mix(vec3(0.036, 0.037, 0.039), vec3(0.085), clamp((alt - flicken_seit[i]) * 1.6, 0.0, 1.0)) * (0.5 + 1.1 * a.b), f * 0.85);
		naht = max(naht, f - innen);
	}
	float fuge = abs(fract(eigen.x / 6.0) - 0.5) * 6.0;
	naht = max(naht, balken * smoothstep(2.985 - pixel, 2.995, fuge));
	naht = max(naht, (1.0 - smoothstep(0.015, 0.03 + pixel, abs(min(za, zb) - 0.95))) * min(1.0, 0.03 / pixel));
	farbe = mix(farbe, vec3(0.020), naht * 0.75);
	// Risse: erst einzelne feine, dann breitere, zuletzt ein Netz. „seit“ schwankt weich über die Fläche
	float seit = 0.30 + 1.15 * texture(muster, p / 61.0 + 0.37).b;
	float da = smoothstep(seit, seit + 0.16, alt * 1.25);
	float seit2 = 0.62 + 0.90 * texture(muster, p.yx / 38.0 + 0.11).b;
	float fein2 = texture(muster, p / 6.3 + 0.7).r * smoothstep(seit2, seit2 + 0.2, alt * 1.25) * 0.75;
	float riss = max(max(smoothstep(0.55 - 0.5 * da, 1.0, m.r) * da, fein2) * (1.0 - balken), texture(muster, p / 9.0 + 0.5).r * balken * 0.7 * smoothstep(0.45, 0.9, alt));
	farbe = mix(farbe, vec3(0.018, 0.017, 0.016), riss * 0.80);
	float gruen = smoothstep(0.35, 0.8, alt) * max(naht * 0.7, riss) * smoothstep(0.35, 0.8, m.a) * smoothstep(0.52, 0.72, m2.b);
	farbe = mix(farbe, vec3(0.050, 0.066, 0.022), gruen * 0.85);
	n *= 1.0 - 0.7 * max(naht, riss);

	// 3 Gebrauch und 4 Markierung aus der gezeichneten Karte
	vec2 z = (q - feld.xy) / feld.zw;
	if (modul && !kreuzung && z.y > 0.0 && z.y < 1.0) {
		vec3 k = textureGrad(zeichnung, z, dFdx(eigen) / feld.zw, dFdy(eigen) / feld.zw).rgb;
		float scharf = clamp(0.5 / max(pixel / 0.02, 1.0), 0.06, 0.5);
		vec2 farbig = smoothstep(vec2(0.5 - scharf), vec2(0.5 + scharf), k.rg);
		farbig = mix(farbig, k.rg, smoothstep(0.03, 0.08, pixel));
		float spur = clamp(k.b * smoothstep(0.02, 0.85, alt) * 2.3, 0.0, 1.0);
		float abrieb = smoothstep(0.20, 0.58, a.a * 0.55 + m.g * 0.45 + mix(0.62, 0.02, alt) - 0.60 * spur); // wo gefahren wird, ist die Farbe weg
		farbig *= mix(0.97, mix(0.16, 0.90, abrieb), smoothstep(0.0, 0.3, alt));
		vec3 lack = vec3(0.60, 0.60, 0.57) * farbig.r + vec3(0.62, 0.36, 0.025) * farbig.g;
		farbe = mix(farbe, lack * (0.75 + 0.35 * m.g), clamp(farbig.r + farbig.g, 0.0, 1.0));
		rau = mix(rau, 0.70, clamp(farbig.r + farbig.g, 0.0, 1.0));
		n *= 1.0 - 0.4 * clamp(farbig.r + farbig.g, 0.0, 1.0);
		farbe *= 1.0 - 0.66 * spur * (0.65 + 0.35 * a.b);
		rau -= 0.12 * spur;
	}

	// Nass in den Mulden, Pfützen nur an den tiefsten Stellen
	float mulde = (1.0 - m2.b) * 0.65 + (1.0 - m.b) * 0.35 - 0.10 * (1.0 - smoothstep(0.0, 0.5, alt)); // neue Flächen sind eben
	float feucht = smoothstep(0.645, 0.735, mulde + 0.10 * (nass - 0.35)) * step(0.01, nass);
	float pfuetze = smoothstep(0.722, 0.735, mulde + 0.10 * (nass - 0.35) - 0.03 * a.a) * step(0.01, nass);
	farbe *= 1.0 - 0.42 * feucht;
	rau = mix(rau, 0.55, feucht * 0.8);
	farbe = mix(farbe, farbe * 0.45, pfuetze);
	rau = mix(rau, 0.04, step(0.5, pfuetze)); // ohne Übergang, halb glatt würde der Rand in der Sonne weiß aufleuchten
	n *= 1.0 - pfuetze;

	float wiese = modul ? 0.0 : smoothstep(-330.0, -345.0, p.x - wiese_ab + 9.0 * (m2.g - 0.5));
	farbe = mix(farbe, mix(vec3(0.050, 0.062, 0.026), vec3(0.098, 0.100, 0.046), m.g), wiese);
	rau = mix(rau, 0.95, wiese);
	n *= 1.0 - smoothstep(20.0, 90.0, weit);
	n += (vec2(m.b, m2.g) - 0.5) * mix(0.005, 0.03, alt) * (1.0 - pfuetze); // leicht uneben
	NORMAL = normalize((VIEW_MATRIX * vec4(normalize(vec3(n.x, 1.0, n.y)), 0.0)).xyz);
	ALBEDO = farbe;
	ROUGHNESS = rau;
	SPECULAR = 0.4;
	EMISSION = farbe * fernlicht(ort, weit, 1.0);
}
