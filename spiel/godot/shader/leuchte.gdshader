shader_type spatial;
render_mode unshaded, shadows_disabled;
uniform float nacht = 0.0;

void fragment() {
	vec3 farbe = pow(COLOR.rgb, vec3(2.2));
	ALBEDO = farbe * mix(0.35, 7.0 * COLOR.a, nacht);
}
