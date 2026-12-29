shader_type spatial;
// UV = (Meter längs, Meter über der Wasserlinie), COLOR = Farbe des Rumpfs
float h(vec2 p) { p = fract(p * vec2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return fract((p.x + p.y) * p.x); }
float r(vec2 p) {
	vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
	return mix(mix(h(i), h(i + vec2(1, 0)), f.x), mix(h(i + vec2(0, 1)), h(i + vec2(1, 1)), f.x), f.y);
}
void fragment() {
	vec3 c = pow(COLOR.rgb, vec3(2.2));
	float w = fwidth(UV.y);
	c = mix(vec3(0.75), c, smoothstep(1.9, 1.9 + w, UV.y));
	c = mix(vec3(0.28, 0.035, 0.025), c, smoothstep(1.4, 1.4 + w, UV.y));
	float rost = smoothstep(0.62, 0.95, r(vec2(UV.x * 0.9, UV.y * 0.06)) * 0.7 + r(UV * vec2(3.0, 0.4)) * 0.3);
	c = mix(c, vec3(0.16, 0.06, 0.025), rost * 0.7);
	c *= 0.88 + 0.2 * r(UV * 0.12);
	ALBEDO = c;
	ROUGHNESS = 0.55;
}
