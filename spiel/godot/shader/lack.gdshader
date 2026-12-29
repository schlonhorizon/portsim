shader_type spatial;
// Lackiertes Blech und Beton: Farbe aus dem Modell, dazu Schmutz und verblasste Stellen
varying vec3 lokal;
varying float eigen;

float zufall(vec3 p) {
	p = fract(p * 0.1031);
	p += dot(p, p.zyx + 31.32);
	return fract((p.x + p.y) * p.z);
}

float rauschen(vec3 p) {
	vec3 i = floor(p);
	vec3 f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	return mix(mix(mix(zufall(i), zufall(i + vec3(1, 0, 0)), f.x), mix(zufall(i + vec3(0, 1, 0)), zufall(i + vec3(1, 1, 0)), f.x), f.y),
		mix(mix(zufall(i + vec3(0, 0, 1)), zufall(i + vec3(1, 0, 1)), f.x), mix(zufall(i + vec3(0, 1, 1)), zufall(i + vec3(1, 1, 1)), f.x), f.y), f.z);
}

void vertex() {
	lokal = VERTEX;
}

void fragment() {
	vec3 farbe = pow(COLOR.rgb, vec3(2.2));
	float nah = 1.0 - smoothstep(60.0, 300.0, length(VERTEX));
	float gross = rauschen(lokal * 0.9);
	float fein = mix(0.5, rauschen(lokal * vec3(6.0, 1.6, 6.0)), nah);
	farbe *= 0.80 + 0.24 * gross + 0.16 * fein;
	farbe = mix(farbe, vec3(0.095, 0.070, 0.050), smoothstep(0.60, 0.85, fein * 0.7 + gross * 0.4) * 0.18 * nah);
	ALBEDO = farbe;
	ROUGHNESS = 0.55 + 0.3 * fein;
	SPECULAR = 0.35;
}
