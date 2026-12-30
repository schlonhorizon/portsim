// Lack, Stahl, Gummi, Beton und Leuchten in einem Material. Welcher Stoff gemeint ist, steht an jedem Punkt des Modells.
global uniform float nacht;
uniform sampler2D muster : repeat_enable, filter_linear_mipmap_anisotropic;
uniform float staubhoehe = 1.1; // bis hier spritzt Straßendreck hoch
uniform float wasserhoehe = -3.6;

varying vec3 lokal;
varying vec3 richtung;
varying vec3 welt;
varying flat int stoff;
varying float kante;
varying float schmutz;
varying float extra;

void vertex() {
	lokal = VERTEX;
	richtung = NORMAL;
	welt = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	stoff = int(CUSTOM0.x * 255.0 + 0.5);
	kante = CUSTOM0.y;
	schmutz = CUSTOM0.z;
	extra = CUSTOM0.w;
}

void fragment() {
#ifdef KAI
	if (welt.y < wasserhoehe && CAMERA_POSITION_WORLD.y < wasserhoehe) discard; // im Spiegelbild fehlt alles unter Wasser
#endif
	vec3 farbe = pow(COLOR.rgb, vec3(2.2));
	vec3 r = normalize(richtung);
	vec3 a = abs(r);
	vec3 lx = dFdx(lokal), ly = dFdy(lokal);
	vec2 uv, gx, gy;
	if (a.x > a.y && a.x > a.z) { uv = lokal.zy; gx = lx.zy; gy = ly.zy; }
	else if (a.y > a.z) { uv = lokal.xz; gx = lx.xz; gy = ly.xz; }
	else { uv = lokal.xy; gx = lx.xy; gy = ly.xy; }
	vec4 grob = textureGrad(muster, uv / 3.7, gx / 3.7, gy / 3.7);
	vec4 fein = textureGrad(muster, uv.yx / 0.9 + 0.37, gx.yx / 0.9, gy.yx / 0.9);
	float senkrecht = 1.0 - smoothstep(0.3, 0.8, a.y);
	float oben = smoothstep(0.5, 0.95, r.y);
	float rau = 0.5, metall = 0.0, glanz = 0.5;
	vec3 licht = vec3(0.0);

	if (stoff == 3) { // Leuchte
		float an = smoothstep(0.25, 0.6, nacht);
		if (extra < 0.02) an = 0.25 + 0.75 * smoothstep(0.80, 0.95, sin(TIME * 5.2 + lokal.x)); // Rundumlicht, läuft immer
		licht = farbe * (extra < 0.02 ? 14.0 : 22.0 * extra) * an;
		farbe = mix(vec3(0.55), farbe, 0.35);
		rau = 0.12;
	} else {
		if (stoff == 6) { // Warnstreifen
			float s = (uv.x + uv.y) / 0.42;
			float weich = length(vec2(dot(gx, vec2(1.0)), dot(gy, vec2(1.0)))) / 0.42;
			float band = abs(fract(s) - 0.5) - 0.25;
			farbe = mix(farbe, vec3(0.012), smoothstep(-weich, weich, band) * (1.0 - smoothstep(0.3, 0.6, weich)) + 0.5 * smoothstep(0.3, 0.6, weich));
		}
		if (stoff == 0 || stoff == 6) {
			rau = 0.34 + 0.22 * fein.g + 0.12 * grob.r;
			farbe *= 0.90 + 0.18 * grob.r;
			float grau = dot(farbe, vec3(0.3, 0.5, 0.2));
			farbe = mix(farbe, vec3(grau) * 1.08 + 0.012, 0.05 + 0.10 * oben * grob.r); // von der Sonne ausgeblichen
			// Abplatzer sitzen an Kanten und sind selten
			float ab = smoothstep(0.62, 0.78, fein.b * (0.35 + 0.75 * kante) + 0.30 * grob.r * kante) * schmutz * 1.6;
			farbe = mix(farbe, mix(vec3(0.075, 0.062, 0.055), vec3(0.125, 0.058, 0.030), fein.g), clamp(ab, 0.0, 0.85));
			rau = mix(rau, 0.8, clamp(ab, 0.0, 1.0));
		} else if (stoff == 1) { // blanker oder verzinkter Stahl
			metall = 0.75; rau = 0.38 + 0.25 * fein.g; farbe *= 0.80 + 0.30 * grob.r;
		} else if (stoff == 2) {
			rau = 0.82 + 0.1 * fein.g; glanz = 0.3; farbe = mix(farbe, vec3(0.085, 0.080, 0.072), 0.35 * grob.r * schmutz + 0.15 * oben);
		} else if (stoff == 4) {
			rau = 0.88; glanz = 0.3; farbe *= 0.72 + 0.34 * grob.r + 0.18 * fein.g;
			farbe = mix(farbe, farbe * vec3(0.50, 0.49, 0.46), senkrecht * smoothstep(0.50, 1.0, grob.a) * 0.38);
			farbe *= 1.0 - 0.35 * smoothstep(0.7, 0.9, fein.b) * kante;
		} else if (stoff == 5) {
			rau = 0.45 + 0.2 * fein.g; farbe *= 0.92 + 0.12 * grob.r;
		} else if (stoff == 7) {
			rau = 0.6; metall = 0.4; glanz = 0.4;
		} else if (stoff == 8) { // Spundwand: alter Stahl, matt, mit wenig Rost
			rau = 0.85; glanz = 0.35;
			farbe = mix(farbe, vec3(0.115, 0.066, 0.042), 0.25 + 0.55 * smoothstep(0.35, 0.8, grob.r * 0.6 + grob.a * 0.5));
			farbe *= 0.75 + 0.45 * fein.g;
		} else {
			rau = 0.75; glanz = 0.35; farbe *= 0.92 + 0.14 * grob.r;
		}
		// Staub oben, Läufer an Wänden, Straßendreck unten. Alles sparsam.
		vec3 dreck = vec3(0.105, 0.092, 0.075);
		float staub = oben * (0.10 + 0.30 * fein.g) * (0.4 + schmutz);
		float lauf = senkrecht * smoothstep(0.6, 1.0, grob.a) * 0.34 * schmutz;
		float spritz = (1.0 - smoothstep(0.1, staubhoehe, lokal.y)) * smoothstep(0.25, 0.75, fein.g + 0.25 * grob.r) * 0.75 * schmutz;
		farbe = mix(farbe, farbe * 0.42, lauf);
		farbe = mix(farbe, dreck, clamp(max(staub, spritz), 0.0, 0.7));
		rau = mix(rau, 0.9, clamp(max(staub, spritz) * 1.3, 0.0, 1.0));
		metall *= 1.0 - clamp(max(staub, spritz) * 1.4, 0.0, 1.0);
#ifdef KAI
		// Tidestreifen: unten nass und grün, darüber ein heller Salzrand
		float hoch = welt.y - wasserhoehe + 0.5 * (grob.g - 0.5) + 0.25 * (fein.g - 0.5);
		float alge = 1.0 - smoothstep(0.35, 1.05, hoch);
		farbe = mix(farbe, mix(vec3(0.030, 0.040, 0.018), vec3(0.055, 0.062, 0.026), fein.g), alge * 0.88);
		float muschel = smoothstep(0.60, 0.80, fein.b + 0.25 * fein.g) * (1.0 - smoothstep(0.25, 0.75, hoch));
		farbe = mix(farbe, vec3(0.16, 0.155, 0.14), muschel * 0.45);
		farbe = mix(farbe, farbe * 1.18 + 0.012, smoothstep(0.9, 1.2, hoch) * (1.0 - smoothstep(1.2, 1.7, hoch)) * 0.5);
		rau = mix(rau, 0.28, (1.0 - smoothstep(0.10, 0.45, hoch)));
		metall *= 1.0 - alge;
#endif
	}
	ALBEDO = farbe;
	ROUGHNESS = rau;
	METALLIC = metall;
	SPECULAR = glanz;
	EMISSION = licht;
}
