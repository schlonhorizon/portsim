shader_type spatial;
render_mode diffuse_burley, specular_schlick_ggx;

uniform bool raster = false;
uniform float halbe_karte = 1000.0;

varying vec3 ort;

float zufall(vec2 p) {
	p = fract(p * vec2(0.1031, 0.1030));
	p += dot(p, p.yx + 33.33);
	return fract((p.x + p.y) * p.x);
}

float rauschen(vec2 p) {
	vec2 i = floor(p);
	vec2 f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	return mix(mix(zufall(i), zufall(i + vec2(1, 0)), f.x), mix(zufall(i + vec2(0, 1)), zufall(i + vec2(1, 1)), f.x), f.y);
}

float flecken(vec2 p) {
	return rauschen(p) * 0.5 + rauschen(p * 2.17 + 7.3) * 0.3 + rauschen(p * 4.61 + 2.9) * 0.2;
}

void vertex() {
	ort = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
	float weit = length(VERTEX);
	float nah = 1.0 - smoothstep(40.0, 260.0, weit);
	float mittel = 1.0 - smoothstep(300.0, 1800.0, weit);
	float gross = flecken(ort.xz * 0.006);
	float mitte = flecken(ort.xz * 0.06);
	float fein = mix(0.5, flecken(ort.xz * 1.7), nah);
	float korn = mix(0.5, rauschen(ort.xz * 14.0), nah);

	vec3 gras = mix(vec3(0.115, 0.150, 0.062), vec3(0.205, 0.215, 0.098), gross);
	gras = mix(gras, vec3(0.270, 0.245, 0.140), smoothstep(0.55, 0.80, mix(0.5, mitte, mittel)) * 0.65);
	gras *= 0.70 + 0.60 * fein;
	gras = mix(gras, vec3(0.170, 0.130, 0.085), smoothstep(0.62, 0.80, fein * 0.6 + mitte * 0.5) * 0.7 * nah);

	vec3 sand = mix(vec3(0.400, 0.345, 0.250), vec3(0.500, 0.440, 0.330), mitte) * (0.80 + 0.25 * fein + 0.15 * korn);
	sand = mix(sand, sand * 0.52, 1.0 - smoothstep(0.05, 0.60, ort.y + (mitte - 0.5) * 0.35)); // nass am Wasser
	vec3 grund = vec3(0.110, 0.115, 0.090) * (0.8 + 0.4 * mitte);

	float grenze = ort.y + (mitte - 0.5) * 1.4 + (fein - 0.5) * 0.5;
	vec3 farbe = mix(sand, gras, smoothstep(1.5, 2.6, grenze));
	farbe = mix(grund, farbe, smoothstep(-1.6, -0.2, ort.y));

	if (raster && ort.y > 0.05 && max(abs(ort.x), abs(ort.z)) < halbe_karte + 2.0) {
		vec2 breite = max(fwidth(ort.xz) * 1.2, vec2(0.15));
		vec2 h = abs(fract(ort.xz / 100.0 + 0.5) - 0.5) * 100.0;
		vec2 z = abs(fract(ort.xz / 10.0 + 0.5) - 0.5) * 10.0;
		float linie = max(1.0 - smoothstep(breite.x, breite.x * 2.0, h.x), 1.0 - smoothstep(breite.y, breite.y * 2.0, h.y));
		float klein = max(1.0 - smoothstep(breite.x * 0.5, breite.x, z.x), 1.0 - smoothstep(breite.y * 0.5, breite.y, z.y)) * (1.0 - smoothstep(150.0, 500.0, weit));
		farbe = mix(farbe, vec3(0.85), max(linie * 0.55, klein * 0.22));
	}
	ALBEDO = farbe;
	ROUGHNESS = mix(0.95, 0.55, (1.0 - smoothstep(0.0, 0.5, ort.y)) * step(-0.5, ort.y));
	SPECULAR = 0.25;
}
