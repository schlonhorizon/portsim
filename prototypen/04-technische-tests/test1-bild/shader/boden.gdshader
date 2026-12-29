shader_type spatial;
uniform float halb_x = 600.0;   // halbe Breite des Lagers
uniform float reihen = 8.0;     // Blockreihen
varying vec3 welt;
float h(vec2 p) { p = fract(p * vec2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return fract((p.x + p.y) * p.x); }
float r(vec2 p) {
	vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
	return mix(mix(h(i), h(i + vec2(1, 0)), f.x), mix(h(i + vec2(0, 1)), h(i + vec2(1, 1)), f.x), f.y);
}
float linie(float d, float breite, float w) { return 1.0 - smoothstep(breite, breite + w, abs(d)); }
void vertex() { welt = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz; }
void fragment() {
	vec2 p = welt.xz;
	vec2 w = fwidth(p) + 0.001;
	float grob = r(p * 0.02) * 0.6 + r(p * 0.11) * 0.4;
	float fein = r(p * 1.3);
	vec3 c = mix(vec3(0.10, 0.13, 0.06), vec3(0.17, 0.16, 0.10), grob);   // Umland
	float lager_z = -78.5 - reihen * 43.0;
	bool im_lager = abs(p.x) < halb_x + 14.0 && p.y > lager_z - 12.0;
	bool kai = p.y > -66.0 && abs(p.x) < 2000.0;
	if (im_lager || kai) {
		vec3 asphalt = mix(vec3(0.060), vec3(0.095), grob) * (0.9 + 0.2 * fein);
		vec3 beton = mix(vec3(0.24, 0.235, 0.22), vec3(0.33, 0.32, 0.30), grob) * (0.93 + 0.14 * fein);
		c = asphalt;
		if (kai) {
			c = beton;
			vec2 f = abs(fract(p / 7.5) - 0.5) * 7.5;
			float fuge = max(linie(f.x - 3.75, 0.03, w.x), linie(f.y - 3.75, 0.03, w.y));
			c *= 1.0 - 0.4 * fuge * (1.0 - smoothstep(0.3, 1.5, max(w.x, w.y)));
			float schiene = max(linie(p.y + 3.0, 0.15, w.y), linie(p.y + 33.0, 0.15, w.y));
			c = mix(c, vec3(0.05), schiene);
			float spur = max(linie(p.y + 10.0, 0.1, w.y), linie(p.y + 26.0, 0.1, w.y));
			c = mix(c, vec3(0.7, 0.55, 0.08), spur * 0.8);
			c *= 1.0 - 0.25 * smoothstep(5.0, 0.0, abs(p.y + 18.0)) * r(p * vec2(0.05, 1.5));
		} else {
			float sx = (fract(p.x / 150.0 + 0.5) - 0.5) * 150.0;             // Abstand zur Querstraße
			float lz = (fract((p.y + 78.5) / 43.0 + 0.5) - 0.5) * 43.0;      // Abstand zur Gasse
			bool platz = abs(sx) > 10.5 && abs(lz) > 9.0;
			if (platz) {
				c = beton * 0.8;
				float bucht = abs(fract((abs(sx) - 11.5) / 12.7) - 0.5) * 12.7 - 6.35;
				c = mix(c, vec3(0.75), linie(bucht, 0.06, w.x) * 0.6);
			} else {
				float strich = abs(sx) < 10.5 ? step(0.5, fract(p.y / 6.0)) : step(0.5, fract(p.x / 6.0));
				float mitte = abs(sx) < 10.5 ? linie(sx, 0.08, w.x) : linie(lz, 0.08, w.y);
				if (abs(sx) < 10.5 && abs(lz) < 9.0) mitte = 0.0;
				c = mix(c, vec3(0.7), mitte * strich * 0.8);
				float reifen = abs(sx) < 10.5 ? abs(abs(sx) - 4.0) : abs(abs(lz) - 4.0);
				c *= 1.0 - 0.3 * smoothstep(1.8, 0.4, reifen);
			}
		}
	}
	ALBEDO = c;
	ROUGHNESS = 0.9;
	SPECULAR = 0.3;
}
