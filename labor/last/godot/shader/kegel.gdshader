shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, shadows_disabled, fog_disabled;
// Scheinwerferlicht auf dem Boden für alle Fahrzeuge, die zu weit weg für eine echte Lampe sind
global uniform float lichtkraft;
void fragment() {
	float x = clamp(UV.x, 0.0, 1.0), q = (UV.y - 0.5) * 2.0;
	// Die Kantenglättung liest auch knapp neben der Fläche, pow aus negativen Zahlen gäbe dort schwarze Punkte
	float breit = 0.30 + 0.70 * x;
	float f = (1.0 - smoothstep(0.25 * breit, breit, abs(q))) * smoothstep(0.0, 0.10, x) * pow(1.0 - x, 1.6);
	ALBEDO = vec3(0.93, 0.97, 1.0) * f * 0.14 * lichtkraft * smoothstep(35.0, 75.0, length(VERTEX));
}
