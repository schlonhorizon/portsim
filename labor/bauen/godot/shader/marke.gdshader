shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never, depth_test_disabled, shadows_disabled;
// Marken am Boden, die man immer sieht: gesetzte Punkte, Anschlussstellen, die Stelle, an der es klemmt.

uniform vec4 farbe : source_color = vec4(1.0, 0.9, 0.3, 1.0);
uniform float lage = 9.0;

void vertex() {
	vec3 ort = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	VERTEX.y += lage * (0.014 + 0.00016 * length(ort - CAMERA_POSITION_WORLD));
}

void fragment() {
	ALBEDO = farbe.rgb * (0.85 + 0.15 * sin(TIME * 5.0));
	ALPHA = farbe.a;
}
