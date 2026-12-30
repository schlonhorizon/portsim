shader_type spatial;
render_mode ambient_light_disabled, specular_schlick_ggx;
// So war das Wasser in der Probe D. Nur zum Vergleich beim Flackertest, das Spiel nutzt wasser.gdshader.
// Trübes Hafenwasser. Das Spiegelbild kommt von einer zweiten Kamera unter der Wasserfläche.
uniform sampler2D spiegel : source_color, repeat_disable, filter_linear;
uniform sampler2D wellen_a : repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D wellen_b : repeat_enable, filter_linear_mipmap_anisotropic;
uniform float zeit = 0.0;
uniform vec3 himmelslicht = vec3(0.5);
varying vec3 ort;

vec2 neigung(sampler2D t, vec2 uv) { return texture(t, uv).xy * 2.0 - 1.0; }

void vertex() { ort = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz; }

void fragment() {
	float weit = length(VERTEX);
	float t = zeit;
	vec2 p = ort.xz;
	vec2 q = mat2(vec2(0.83, 0.56), vec2(-0.56, 0.83)) * p;
	vec2 s = neigung(wellen_b, p / 5.3 + vec2(0.062, 0.041) * t) * 0.85 * (1.0 - smoothstep(25.0, 180.0, weit));
	s += neigung(wellen_b, q / 11.0 + vec2(-0.028, 0.041) * t) * 0.60 * (1.0 - smoothstep(60.0, 350.0, weit));
	s += neigung(wellen_a, p / 43.0 + vec2(0.012, 0.008) * t) * 0.42 * (1.0 - smoothstep(300.0, 1600.0, weit));
	s += neigung(wellen_a, q / 139.0 + vec2(-0.004, 0.006) * t) * 0.35;
	// Windstriche: mal glatter, mal rauer
	float wind = 0.55 + 0.9 * texture(wellen_a, p / 410.0 + 0.0007 * t).b;
	s *= 0.15 * wind;
	vec3 nw = normalize(vec3(-s.x, 1.0, -s.y));
	vec3 vw = normalize(CAMERA_POSITION_WORLD - ort);
	NORMAL = normalize((VIEW_MATRIX * vec4(nw, 0.0)).xyz);
	float schraeg = clamp(dot(nw, vw), 0.0, 1.0);
	float fres = 0.02 + 0.98 * pow(1.0 - schraeg, 5.0);
	fres = min(fres, 0.80);
	vec2 b = SCREEN_UV;
	vec2 versatz = (VIEW_MATRIX * vec4(nw - vec3(0.0, 1.0, 0.0), 0.0)).xy;
	b.y = 1.0 - b.y;
	b += vec2(versatz.x, -versatz.y) * vec2(0.40, 0.85) * mix(1.0, 0.45, smoothstep(20.0, 300.0, weit));
	vec3 bild = textureLod(spiegel, clamp(b, vec2(0.002), vec2(0.998)), 0.0).rgb;
	float hoehe = texture(wellen_a, p / 43.0 + vec2(0.012, 0.008) * t).b;
	vec3 koerper = mix(vec3(0.0085, 0.0115, 0.0100), vec3(0.0185, 0.0240, 0.0200), clamp(hoehe + 1.2 * dot(s, vec2(0.6, 0.8)), 0.0, 1.0));
	// An der Mauer schwappt es ein wenig
	float saum = 1.0 - smoothstep(0.02, 0.30 + 0.22 * hoehe, ort.z - 0.05 + 0.25 * (texture(wellen_b, p / 5.0 + 0.03 * t).b - 0.5));
	koerper = mix(koerper, vec3(0.10, 0.11, 0.10), saum * 0.45 * step(-90.0, ort.x));
	ALBEDO = koerper;
	EMISSION = koerper * himmelslicht * (1.0 - fres) + bild * fres;
	ROUGHNESS = mix(0.11, 0.30, smoothstep(40.0, 900.0, weit));
	SPECULAR = 0.5;
}
