shader_type spatial;
render_mode specular_schlick_ggx, depth_draw_always;

uniform sampler2D tiefenbild : hint_depth_texture, repeat_disable, filter_nearest;
uniform sampler2D wellen_a : hint_normal, repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D wellen_b : hint_normal, repeat_enable, filter_linear_mipmap_anisotropic;
uniform float zeit = 0.0;

varying vec3 ort;

void vertex() {
	ort = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
	float d = textureLod(tiefenbild, SCREEN_UV, 0.0).r;
	vec4 hinten = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, d, 1.0);
	hinten.xyz /= hinten.w;
	vec3 blick = normalize(VERTEX);
	// Strecke durchs Wasser, umgerechnet auf senkrechte Tiefe
	vec3 oben = normalize((VIEW_MATRIX * vec4(0.0, 1.0, 0.0, 0.0)).xyz);
	float tiefe = max(0.0, dot(VERTEX - hinten.xyz, oben));

	float weit = length(VERTEX);
	vec3 n1 = texture(wellen_a, ort.xz / 9.0 + vec2(0.020, 0.013) * zeit).xyz * 2.0 - 1.0;
	vec3 n2 = texture(wellen_b, ort.xz / 31.0 + vec2(-0.011, 0.009) * zeit).xyz * 2.0 - 1.0;
	vec3 n3 = texture(wellen_a, ort.xz / 170.0 + vec2(0.0024, -0.0031) * zeit).xyz * 2.0 - 1.0;
	vec2 neigung = n1.xy * 0.30 * (1.0 - smoothstep(60.0, 500.0, weit)) + n2.xy * 0.34 * (1.0 - smoothstep(300.0, 2500.0, weit)) + n3.xy * 0.22;
	neigung *= mix(0.25, 1.0, smoothstep(0.0, 2.5, tiefe));
	vec3 normale = normalize(vec3(neigung.x * 0.42, 1.0, neigung.y * 0.42));
	NORMAL = normalize((VIEW_MATRIX * vec4(normale, 0.0)).xyz);

	vec3 farbe = mix(vec3(0.120, 0.150, 0.115), vec3(0.030, 0.062, 0.066), smoothstep(0.3, 5.0, tiefe));
	farbe = mix(farbe, vec3(0.012, 0.030, 0.040), smoothstep(4.0, 12.0, tiefe));
	float saum = 1.0 - smoothstep(0.05, 0.40, tiefe + n2.x * 0.10 + 0.08 * sin(zeit * 0.7 + ort.x * 0.08 + ort.z * 0.05));
	farbe = mix(farbe, vec3(0.55, 0.57, 0.54), saum * 0.55 * (1.0 - smoothstep(300.0, 1500.0, weit)));

	ALBEDO = farbe;
	ROUGHNESS = mix(0.10, 0.34, smoothstep(100.0, 3000.0, weit)) + saum * 0.4;
	SPECULAR = 0.5;
	METALLIC = 0.0;
	ALPHA = clamp(smoothstep(0.0, 0.25, tiefe) * 0.55 + smoothstep(0.2, 3.5, tiefe) * 0.45, 0.0, 1.0);
}
