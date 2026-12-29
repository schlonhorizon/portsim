shader_type spatial;
varying vec3 welt;
void vertex() { welt = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz; }
void fragment() {
	vec2 p = welt.xz;
	float w = length(fwidth(p));
	vec2 g = vec2(0.0);
	vec2 richtung = vec2(0.8, 0.6);
	float laenge = 23.0;
	float hoehe = 0.055;
	for (int i = 0; i < 7; i++) {
		float k = 6.2832 / laenge;
		float sicht = 1.0 - smoothstep(0.15, 0.5, w / laenge);
		g += richtung * cos(dot(richtung, p) * k + TIME * sqrt(9.81 * k) + float(i) * 1.7) * hoehe * sicht;
		richtung = mat2(vec2(0.36, 0.933), vec2(-0.933, 0.36)) * richtung;
		laenge *= 0.62;
		hoehe *= 0.86;
	}
	NORMAL = normalize((VIEW_MATRIX * vec4(normalize(vec3(-g.x, 1.0, -g.y)), 0.0)).xyz);
	ALBEDO = vec3(0.012, 0.045, 0.055);
	ROUGHNESS = mix(0.10, 0.32, smoothstep(0.2, 6.0, w));
	SPECULAR = 0.5;
}
