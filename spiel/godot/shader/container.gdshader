shader_type spatial;
// Ein Container ist ein glatter Kasten. Sicken, Rahmen, Türen und Rost entstehen hier, damit auch Tausende billig bleiben.
varying vec3 lokal;
varying vec3 seite;
varying flat float eigen;

const vec3 HALB = vec3(6.096, 1.2955, 1.219);

float zufall(vec2 p) {
	vec3 q = fract(vec3(p.xyx) * 0.1031);
	q += dot(q, q.yzx + 33.33);
	return fract((q.x + q.y) * q.z);
}

float rauschen(vec2 p) {
	vec2 i = floor(p);
	vec2 f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	return mix(mix(zufall(i), zufall(i + vec2(1, 0)), f.x), mix(zufall(i + vec2(0, 1)), zufall(i + vec2(1, 1)), f.x), f.y);
}

void vertex() {
	lokal = VERTEX;
	seite = NORMAL;
	eigen = INSTANCE_CUSTOM.x;
}

void fragment() {
	float weit = length(VERTEX);
	float nah = 1.0 - smoothstep(50.0, 220.0, weit);
	vec3 farbe = pow(COLOR.rgb, vec3(2.2));
	vec3 a = abs(seite);
	vec2 flaeche = a.x > 0.5 ? lokal.zy : (a.y > 0.5 ? lokal.xz : lokal.xy);
	vec2 rand = a.x > 0.5 ? HALB.zy : (a.y > 0.5 ? HALB.xz : HALB.xy);
	vec2 zumRand = rand - abs(flaeche);
	float rahmen = 1.0 - smoothstep(0.10, 0.13, min(zumRand.x, zumRand.y * (a.y > 0.5 ? 1.0 : 0.8)));
	vec3 quer = a.x > 0.5 ? vec3(0, 0, 1) : vec3(1, 0, 0);
	float schraeg = 0.0;
	float tief = 0.0;
	bool tuer = seite.x > 0.5;
	if (!tuer) {
		float w = fract(flaeche.x / 0.278 + 0.5);
		tief = smoothstep(0.10, 0.28, w) - smoothstep(0.60, 0.78, w);
		schraeg = (step(0.10, w) - step(0.28, w)) - (step(0.60, w) - step(0.78, w));
	} else {
		float stange = min(min(abs(abs(flaeche.x) - 0.35), abs(abs(flaeche.x) - 0.85)), abs(flaeche.x) * 1.5);
		tief = (1.0 - smoothstep(0.02, 0.035, stange)) * 1.6;
	}
	float an = (1.0 - rahmen) * nah;
	vec3 n = normalize(seite + quer * schraeg * 0.75 * an);
	NORMAL = normalize((VIEW_MATRIX * MODEL_MATRIX * vec4(n, 0.0)).xyz);
	farbe *= mix(1.0, 1.0 - 0.22 * tief, an);
	// Gut die Hälfte ist gepflegt und ganz ohne Rost, nur wenige sind sichtbar alt
	float alt = smoothstep(0.55, 0.95, eigen);
	float fleck = rauschen(flaeche * 0.9 + eigen * 91.0) * 0.6 + rauschen(flaeche * vec2(5.0, 1.2) + eigen * 37.0) * 0.4;
	farbe = mix(farbe, vec3(dot(farbe, vec3(0.33))) + 0.03, 0.05 + 0.15 * alt);
	farbe *= mix(0.90 + 0.15 * fleck, 0.82 + 0.30 * fleck, alt);
	float rost = alt * smoothstep(0.70, 0.88, fleck + 0.10 * rahmen + 0.08 * smoothstep(0.4, 0.0, zumRand.y));
	farbe = mix(farbe, vec3(0.130, 0.055, 0.025), rost * 0.75 * mix(0.4, 1.0, nah));
	if (a.y < 0.5 && !tuer && a.x < 0.5) {
		// Aufschrift: Block aus kurzen Balken rechts oben, aus der Ferne wie eine Nummer
		vec2 p = vec2(seite.z > 0.0 ? flaeche.x : -flaeche.x, flaeche.y) - vec2(3.7, 0.62);
		if (p.x > 0.0 && p.x < 1.8 && p.y > 0.0 && p.y < 0.22) farbe = mix(farbe, vec3(0.62), step(0.35, zufall(floor(vec2(p.x / 0.055, p.y / 0.055)) + eigen * 50.0)) * step(0.22, fract(p.x / 0.165)) * 0.8 * nah);
	}
	ALBEDO = farbe;
	ROUGHNESS = 0.62 + 0.25 * rost;
	SPECULAR = 0.35;
}
