shader_type spatial;
// Aufgemalte Linien, stellenweise abgefahren. Eigener Shader, weil nur sie durchsichtig sind. Sie liegen knapp über dem Gelände und rücken mit der Entfernung etwas höher, damit nichts flimmert.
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
	float nah = 1.0 - smoothstep(40.0, 200.0, length(VERTEX));
	float fein = mix(0.5, rauschen(ort.xz * 2.3), nah);
	float korn = mix(0.5, rauschen(ort.xz * 21.0), nah);
	ALBEDO = pow(COLOR.rgb, vec3(2.2)) * (0.72 + 0.35 * fein);
	ALPHA = 0.85 - 0.5 * smoothstep(0.55, 0.85, rauschen(ort.xz * 1.1 + 3.0) * 0.6 + korn * 0.4);
	ROUGHNESS = 0.8;
	SPECULAR = 0.25;
}
