shader_type spatial;
render_mode diffuse_burley, specular_schlick_ggx;
// Der Boden des Labors: Gras auf dem Land, Sand am natürlichen Ufer, Steinschüttung an gebauten Böschungen,
// verdichteter Kies auf aufgefülltem Boden. COLOR.r: 1 an gebauten Böschungen. COLOR.g: 1 auf aufgefülltem Boden.

uniform bool raster = false;
uniform vec2 karte = vec2(1600.0, 1200.0);

varying vec3 ort;

float zufall(vec2 p) {
	vec3 q = fract(vec3(p.xyx) * 0.1031);
	q += dot(q, q.yzx + 33.33);
	return fract((q.x + q.y) * q.z);
}

float rauschen(vec2 p) {
	vec2 i = floor(p);
	vec2 f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	return mix(mix(zufall(i), zufall(i + vec2(1.0, 0.0)), f.x), mix(zufall(i + vec2(0.0, 1.0)), zufall(i + vec2(1.0, 1.0)), f.x), f.y);
}

float wolken(vec2 p) {
	return rauschen(p) * 0.5 + rauschen(p * 2.03 + 11.7) * 0.3 + rauschen(p * 4.31 + 3.1) * 0.2;
}

void vertex() {
	ort = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
	float weit = length(VERTEX);
	float nah = 1.0 - smoothstep(30.0, 220.0, weit);
	float gross = wolken(ort.xz * 0.005);
	float mittel = wolken(ort.xz * 0.05);
	float fein = mix(0.5, wolken(ort.xz * 1.3), nah);
	float korn = mix(0.5, rauschen(ort.xz * 11.0), nah);

	vec3 gras = mix(vec3(0.105, 0.150, 0.058), vec3(0.190, 0.215, 0.090), gross);
	gras = mix(gras, vec3(0.255, 0.240, 0.125), smoothstep(0.56, 0.80, mittel) * 0.55);
	gras *= 0.72 + 0.56 * fein;

	vec3 sand = mix(vec3(0.410, 0.355, 0.255), vec3(0.510, 0.450, 0.335), mittel) * (0.82 + 0.22 * fein + 0.14 * korn);
	sand = mix(sand, sand * 0.55, 1.0 - smoothstep(0.02, 0.55, ort.y + (mittel - 0.5) * 0.3)); // nass am Wasser
	vec3 schlick = vec3(0.105, 0.112, 0.090) * (0.8 + 0.4 * mittel);

	// Steinschüttung: grobe Brocken, jeder etwas anders hell
	vec2 brocken = floor(ort.xz * 1.6 + vec2(rauschen(ort.xz * 0.9) * 0.8));
	vec3 stein = mix(vec3(0.205, 0.200, 0.190), vec3(0.330, 0.322, 0.305), zufall(brocken)) * (0.80 + 0.30 * fein);
	stein = mix(vec3(0.255, 0.250, 0.238), stein, nah * 0.8 + 0.2);
	stein = mix(stein, stein * 0.55, 1.0 - smoothstep(-0.1, 0.5, ort.y));

	vec3 kies = mix(vec3(0.300, 0.285, 0.250), vec3(0.365, 0.345, 0.300), mittel) * (0.84 + 0.20 * fein + 0.14 * korn);

	float grenze = ort.y + (mittel - 0.5) * 1.1 + (fein - 0.5) * 0.4;
	vec3 farbe = mix(sand, gras, smoothstep(1.7, 2.75, grenze));
	farbe = mix(farbe, stein, COLOR.r);
	farbe = mix(farbe, kies, COLOR.g);
	farbe = mix(schlick, farbe, smoothstep(-1.5, -0.15, ort.y));

	if (raster && ort.y > 0.05 && ort.x > -2.0 && ort.x < karte.x + 2.0 && -ort.z > -2.0 && -ort.z < karte.y + 2.0) {
		vec2 breite = max(fwidth(ort.xz) * 1.2, vec2(0.15));
		vec2 h = abs(fract(ort.xz / 100.0 + 0.5) - 0.5) * 100.0;
		vec2 z = abs(fract(ort.xz / 10.0 + 0.5) - 0.5) * 10.0;
		float linie = max(1.0 - smoothstep(breite.x, breite.x * 2.0, h.x), 1.0 - smoothstep(breite.y, breite.y * 2.0, h.y));
		float klein = max(1.0 - smoothstep(breite.x * 0.5, breite.x, z.x), 1.0 - smoothstep(breite.y * 0.5, breite.y, z.y)) * (1.0 - smoothstep(150.0, 500.0, weit));
		farbe = mix(farbe, vec3(0.85), max(linie * 0.5, klein * 0.2));
	}
	ALBEDO = farbe;
	ROUGHNESS = mix(0.95, 0.6, (1.0 - smoothstep(0.0, 0.4, ort.y)) * step(-0.5, ort.y));
	SPECULAR = 0.25;
}
