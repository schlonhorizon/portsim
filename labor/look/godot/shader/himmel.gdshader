shader_type sky;
// Verlauf nach Sonnenstand, Wolken in zwei Schichten, Sterne und der Lichtschein einer Stadt im Norden
uniform sampler2D muster : repeat_enable, filter_linear_mipmap;
uniform vec3 sonne = vec3(0.0, 1.0, 0.0);
uniform vec3 zenit : source_color;
uniform vec3 rand : source_color;
uniform vec3 abendrot : source_color;
uniform vec3 sonnenlicht;
uniform vec3 wolkenschatten;
uniform float glut = 0.0;
uniform float nacht = 0.0;
uniform float bedeckung = 0.5;

float zufall(vec3 p) {
	p = fract(p * vec3(0.1031, 0.1030, 0.0973));
	p += dot(p, p.yxz + 33.33);
	return fract((p.x + p.y) * p.z);
}

float dichte(vec2 p) {
	float g = texture(muster, p * 0.055).r * 0.55 + texture(muster, p * 0.13 + 0.31).r * 0.27 + texture(muster, p * 0.21 + 0.7).g * 0.18;
	return g;
}

void sky() {
	vec3 d = EYEDIR;
	float h = max(d.y, 0.0);
	vec2 rd = normalize(d.xz + vec2(1e-4)), rs = normalize(sonne.xz + vec2(1e-4));
	float zur_sonne = clamp(dot(rd, rs) * 0.5 + 0.5, 0.0, 1.0);
	float mu = max(dot(d, sonne), 0.0);
	vec3 c = mix(rand, zenit, pow(h, 0.45));
	// Abendband zur Sonne hin, blasses Rosa gegenüber
	c = mix(c, abendrot, glut * exp(-h * 5.5) * mix(0.10, 0.92, pow(zur_sonne, 2.5)));
	c += sonnenlicht * (0.035 * pow(mu, 6.0) + 0.10 * pow(mu, 60.0) + 0.35 * pow(mu, 900.0));
	if (nacht > 0.01) {
		if (!AT_CUBEMAP_PASS) {
			vec3 q = floor(d * 260.0);
			float s = zufall(q);
			vec3 m = fract(d * 260.0) - 0.5;
			c += vec3(0.8, 0.88, 1.0) * step(0.9975, s) * smoothstep(0.42, 0.05, length(m)) * 0.55 * nacht * smoothstep(0.05, 0.4, h) * fract(s * 7919.0);
		}
		c += vec3(0.026, 0.021, 0.017) * nacht * exp(-h * 9.0) * mix(0.35, 1.0, clamp(-rd.y * 0.5 + 0.5, 0.0, 1.0));
	}
	// Wolken
	if (d.y > 0.004) {
		vec2 p = d.xz / (d.y + 0.11);
		float w = dichte(p);
		float weg = smoothstep(0.004, 0.13, d.y);
		float voll = smoothstep(1.0 - bedeckung, 1.0 - bedeckung + 0.24, w) * weg;
		if (voll > 0.001) {
			float w2 = dichte(p + rs * (0.35 + 0.8 * (1.0 - sonne.y)) * 0.5);
			float hell = clamp(0.55 + (w - w2) * 2.6, 0.0, 1.0);
			vec3 wc = mix(wolkenschatten, sonnenlicht * 0.50 + wolkenschatten * 0.9, hell * (1.0 - 0.35 * voll));
			wc += sonnenlicht * 0.32 * pow(mu, 14.0) * (1.0 - voll); // Rand leuchtet gegen die Sonne
			c = mix(c, mix(rand, wc, 0.45 + 0.55 * smoothstep(0.02, 0.3, d.y)), voll * 0.88);
		}
		// Schleierwolken
		float schleier = texture(muster, vec2(p.x * 0.09 + p.y * 0.03, p.y * 0.022)).g;
		c = mix(c, c + sonnenlicht * 0.10 + abendrot * glut * 0.12, smoothstep(0.50, 0.75, schleier) * weg * 0.6 * (1.0 - nacht));
		if (!AT_CUBEMAP_PASS) c += sonnenlicht * 45.0 * smoothstep(0.99995, 0.99998, dot(d, sonne)) * (1.0 - voll);
	} else {
		c = mix(c, c * 0.35, smoothstep(0.0, -0.25, d.y));
	}
	COLOR = c;
}
