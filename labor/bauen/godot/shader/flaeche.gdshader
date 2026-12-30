shader_type spatial;
render_mode diffuse_burley, specular_schlick_ggx;
// Befestigte Flächen und Farbe darauf. Die Grundfarbe steht an den Ecken (COLOR), der Shader macht daraus Asphalt, Betonplatten oder Markierung.
// Jede Lage liegt etwas höher als die darunter und rückt mit der Entfernung weiter hoch, damit nichts flimmert.

uniform int art = 0;        // 0 Asphalt, 1 Betonplatten, 2 Farbe
uniform float lage = 1.0;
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

void vertex() {
	ort = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	VERTEX.y += lage * (0.014 + 0.00016 * length(ort - CAMERA_POSITION_WORLD));
}

void fragment() {
	float weit = length(VERTEX);
	float nah = 1.0 - smoothstep(30.0, 180.0, weit);
	float gross = rauschen(ort.xz * 0.04) * 0.6 + rauschen(ort.xz * 0.17 + 5.0) * 0.4;
	float fein = mix(0.5, rauschen(ort.xz * 2.1), nah);
	float korn = mix(0.5, rauschen(ort.xz * 19.0), nah);
	vec3 farbe = COLOR.rgb;
	if (art == 0) {
		farbe *= (0.80 + 0.40 * gross) * (0.86 + 0.16 * fein + 0.14 * korn);
		ROUGHNESS = 0.92;
	} else if (art == 1) {
		vec2 platte = floor(ort.xz / 5.0);
		farbe *= (0.90 + 0.20 * gross) * (0.94 + 0.10 * zufall(platte));
		vec2 fuge = abs(fract(ort.xz / 5.0) - 0.5) * 5.0;
		farbe *= 1.0 - 0.40 * smoothstep(2.455, 2.485, max(fuge.x, fuge.y)) * (1.0 - smoothstep(50.0, 240.0, weit));
		farbe *= 0.88 + 0.14 * fein + 0.10 * korn;
		ROUGHNESS = 0.88;
	} else {
		farbe *= 0.82 + 0.22 * fein;
		ROUGHNESS = 0.75;
	}
	ALBEDO = farbe;
	SPECULAR = 0.25;
}
