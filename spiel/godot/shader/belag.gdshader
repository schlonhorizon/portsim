shader_type spatial;
// Befestigte Flächen. Sie liegen knapp über dem Gelände und rücken mit der Entfernung etwas höher, damit nichts flimmert.
uniform int art = 0; // 0 Asphalt, 1 Betonplatten
uniform float stufe = 1.0;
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
	return mix(mix(zufall(i), zufall(i + vec2(1, 0)), f.x), mix(zufall(i + vec2(0, 1)), zufall(i + vec2(1, 1)), f.x), f.y);
}

void vertex() {
	ort = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	VERTEX.y += stufe * (0.012 + 0.00012 * length(ort - CAMERA_POSITION_WORLD));
}

void fragment() {
	float weit = length(VERTEX);
	float nah = 1.0 - smoothstep(40.0, 200.0, weit);
	float gross = rauschen(ort.xz * 0.045) * 0.6 + rauschen(ort.xz * 0.19 + 5.0) * 0.4;
	float fein = mix(0.5, rauschen(ort.xz * 2.3), nah);
	float korn = mix(0.5, rauschen(ort.xz * 21.0), nah);
	vec3 farbe;
	if (art == 0) {
		farbe = mix(vec3(0.050, 0.051, 0.052), vec3(0.092, 0.091, 0.087), gross) * (0.84 + 0.18 * fein + 0.16 * korn);
		ROUGHNESS = 0.92;
	} else {
		farbe = mix(vec3(0.285, 0.280, 0.262), vec3(0.345, 0.338, 0.316), gross);
		vec2 platte = floor(ort.xz / 6.0);
		farbe *= 0.93 + 0.12 * zufall(platte);
		vec2 fuge = abs(fract(ort.xz / 6.0) - 0.5) * 6.0;
		farbe *= 1.0 - 0.45 * smoothstep(2.955, 2.985, max(fuge.x, fuge.y)) * (1.0 - smoothstep(60.0, 260.0, weit));
		farbe *= 0.86 + 0.16 * fein + 0.12 * korn;
		float oel = smoothstep(0.80, 0.98, rauschen(ort.xz * 0.33 + 17.0) * 0.8 + 0.2 * fein) * nah;
		farbe = mix(farbe, farbe * 0.6, oel * 0.6);
		ROUGHNESS = 0.90 - 0.25 * oel;
	}
	farbe = mix(farbe, farbe * vec3(0.60, 0.58, 0.56), COLOR.r * (0.55 + 0.45 * fein)); // Reifenspuren
	ALBEDO = farbe;
	SPECULAR = 0.25;
}
