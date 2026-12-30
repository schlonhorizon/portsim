shader_type spatial;
render_mode blend_mix, depth_draw_never, cull_back;
// Getönte Scheiben: spiegeln stark, lassen etwas Innenraum durch
void fragment() {
	float schraeg = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 4.0);
	ALBEDO = pow(COLOR.rgb, vec3(2.2)) * 0.25;
	ROUGHNESS = 0.05;
	SPECULAR = 0.75;
	ALPHA = mix(0.55, 0.95, schraeg);
}
