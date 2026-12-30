shader_type spatial;
render_mode cull_disabled, alpha_to_coverage;
// Gitterrost: Tragstäbe alle 34 mm, Querstäbe alle 100 mm. Aus der Ferne nur noch halb durchlässig.
varying vec3 lokal;
varying vec3 richtung;

float stab(float x, float teilung, float dicke, float weich) {
	float d = abs(fract(x / teilung) - 0.5) * teilung;
	return 1.0 - smoothstep(dicke * 0.5 - weich, dicke * 0.5 + weich, d);
}

void vertex() { lokal = VERTEX; richtung = NORMAL; }

void fragment() {
	vec2 p = abs(richtung.y) > 0.6 ? lokal.xz : (abs(richtung.x) > 0.6 ? lokal.zy : lokal.xy);
	float w = max(length(dFdx(p)), length(dFdy(p)));
	float dicht = max(stab(p.x, 0.034, 0.007, w * 0.7), stab(p.y, 0.10, 0.008, w * 0.7));
	float fern = smoothstep(0.008, 0.022, w);
	// schräg gesehen decken die hochkant stehenden Stäbe viel mehr ab
	float schraeg = 1.0 - abs(dot(NORMAL, VIEW));
	ALPHA = mix(dicht, mix(0.42, 0.80, schraeg), fern);
	ALPHA_ANTIALIASING_EDGE = 0.4;
	ALPHA_TEXTURE_COORDINATE = p * 400.0;
	ALPHA_SCISSOR_THRESHOLD = 0.4;
	ALBEDO = pow(COLOR.rgb, vec3(2.2)) * 0.95;
	METALLIC = 0.0;
	ROUGHNESS = 0.6;
}
