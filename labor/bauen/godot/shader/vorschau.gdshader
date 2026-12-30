shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never, shadows_disabled;
// Die Bauvorschau: dieselbe Form wie das fertige Bauwerk, durchscheinend in einer Farbe. Leuchtet leicht pulsierend.

uniform vec4 farbe : source_color = vec4(0.25, 0.65, 1.0, 0.55);
uniform float lage = 6.0;

void vertex() {
	vec3 ort = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	VERTEX.y += lage * (0.014 + 0.00016 * length(ort - CAMERA_POSITION_WORLD));
}

void fragment() {
	ALBEDO = farbe.rgb * (0.9 + 0.1 * sin(TIME * 4.0));
	ALPHA = farbe.a;
}
