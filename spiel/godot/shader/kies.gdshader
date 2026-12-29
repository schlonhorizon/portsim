shader_type spatial;
// Kies: gelbgraue Körnung. Die Halde bekommt ihre Höhen aus einer Textur, alles andere bringt seine Form selbst mit.
uniform bool halde = false;
uniform sampler2D hoehen : filter_linear, repeat_disable;
uniform vec2 flaeche = vec2(72.0, 34.0);
uniform float raster = 2.0;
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

// Weich über vier Nachbarn gemittelt, damit man die Felder der Rechnung nicht sieht
float hoehe(vec2 p) {
	vec2 uv = p / flaeche + 0.5;
	vec2 d = raster * 0.5 / flaeche;
	float h = textureLod(hoehen, uv + vec2(d.x, d.y) * 0.6, 0.0).r + textureLod(hoehen, uv + vec2(-d.x, d.y) * 0.6, 0.0).r
		+ textureLod(hoehen, uv + vec2(d.x, -d.y) * 0.6, 0.0).r + textureLod(hoehen, uv + vec2(-d.x, -d.y) * 0.6, 0.0).r;
	return h * 0.25;
}

void vertex() {
	if (halde) {
		vec2 p = VERTEX.xz;
		float h = hoehe(p);
		float e = 0.6;
		NORMAL = normalize(vec3(hoehe(p - vec2(e, 0.0)) - hoehe(p + vec2(e, 0.0)), 2.0 * e, hoehe(p - vec2(0.0, e)) - hoehe(p + vec2(0.0, e))));
		VERTEX.y = h - 0.12 + (rauschen(p * 0.8) - 0.5) * 0.35 * smoothstep(0.1, 1.0, h);
	}
	ort = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	if (!halde) {
		ort = VERTEX * 1.0 + vec3(3.7);
	}
}

void fragment() {
	float weit = length(VERTEX);
	float nah = 1.0 - smoothstep(30.0, 160.0, weit);
	vec2 p = ort.xz + ort.y * vec2(0.37, 0.61);
	float gross = rauschen(p * 0.21) * 0.6 + rauschen(p * 0.9) * 0.4;
	float mittel = mix(0.5, rauschen(p * 5.0), nah);
	float korn = mix(0.5, rauschen(p * 24.0), 1.0 - smoothstep(12.0, 70.0, weit));
	vec3 farbe = mix(vec3(0.230, 0.195, 0.145), vec3(0.360, 0.318, 0.250), gross);
	farbe *= 0.72 + 0.28 * mittel + 0.32 * korn;
	ALBEDO = farbe;
	ROUGHNESS = 0.96;
	SPECULAR = 0.15;
}
