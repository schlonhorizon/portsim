shader_type spatial;
render_mode unshaded, blend_mix, depth_draw_never, shadows_disabled, fog_disabled;
// Dunkle Fläche unter jedem Fahrzeug, dort kommt kaum Himmelslicht hin. Sonst scheint es zu schweben
void fragment() {
	vec2 r = smoothstep(vec2(0.0), vec2(0.22, 0.30), min(UV, 1.0 - UV));
	ALBEDO = vec3(0.0);
	ALPHA = 0.62 * r.x * r.y * (1.0 - smoothstep(180.0, 260.0, length(VERTEX)));
}
