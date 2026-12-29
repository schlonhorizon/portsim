shader_type spatial;
// Containerblock aus der Ferne: ein Körper, Farbe je Container, Wellblech nur als Muster.
void fragment() {
	vec2 m = UV * UV2;                       // Meter auf der Fläche
	vec3 c = pow(COLOR.rgb, vec3(2.2));
	vec2 w = fwidth(m);
	float welle = 0.5 + 0.5 * sin(m.x * 6.2832 / 0.6);
	float nah = 1.0 - smoothstep(0.1, 0.35, w.x);
	c *= mix(0.9, 0.78 + 0.24 * welle, nah);
	vec2 rand = min(m, UV2 - m);
	float kante = min(smoothstep(0.03, 0.10 + w.x, rand.x), smoothstep(0.03, 0.10 + w.y, rand.y));
	float sicht = 1.0 - smoothstep(0.4, 1.6, max(w.x, w.y));
	c *= mix(1.0, mix(0.45, 1.0, kante), sicht);
	ALBEDO = c;
	ROUGHNESS = 0.7;
}
