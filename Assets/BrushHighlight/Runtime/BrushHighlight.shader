Shader "BrushHighlight/BrushHighlight"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
        Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha ColorMask [_ColorMask]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "Fx.cginc"
            // a: painted so far, seed, width/height, style.  b: roughness, dryness, redraws per second.
            half4 frag(V i) : SV_Target
            {
                float2 q = i.uv.xy; float show = i.a.x, seed = i.a.y, wide = i.a.z, style = i.a.w, rough = i.b.x, dry = i.b.y;
                float boil = floor(_FxTime * i.b.z) * 1.7;
                float2 p = (q - 0.5) * float2(wide, 1);                       // height is 1
                float n = Fbm(p * 5 + seed + boil), bristle = Noise(float2(p.x * 1.6 + seed, q.y * 34)), d;
                if (style < 0.5)                                              // stroke
                {
                    float head = show * 1.3 - 0.15 - q.x + (bristle - 0.5) * 0.22 * min(1, 2.5 / wide + 0.4);
                    float body = 0.44 - abs(p.y) - n * 0.16 * rough - pow(q.x, 6) * bristle * 0.25;
                    d = min(min(head, body), q.x - 0.03 * n);
                    d = lerp(d, -1, step(1 - 0.18 * dry, bristle) * smoothstep(0.74, 0.92, q.x));
                }
                else if (style < 1.5)                                         // underline
                {
                    float x = saturate(q.x), y = p.y + 0.36 - sin(x * 5 + seed) * 0.035 - x * 0.05, thick = lerp(0.075, 0.03, x) * (1 - 0.5 * rough * n);
                    d = min(min(show * 1.05 - x, thick - abs(y)), x - 0.02);
                    d = lerp(d, -1, step(1 - 0.22 * dry, Noise(float2(p.x * 2, y * 160))) * smoothstep(0.55, 0.9, x));
                }
                else if (style < 2.5)                                         // circle drawn round it, with overlapping ends
                {
                    float2 half2 = float2(wide * 0.5, 0.5) * 0.84; float2 e = p / half2; float ang = frac(atan2(e.y, e.x) / 6.28318 + 0.62 + seed * 0.13); d = -1;
                    for (int k = 0; k < 2; k++)
                    {
                        float a = ang + k; if (a > 1.14) continue;
                        float r = 0.90 + 0.09 * a + 0.05 * sin(a * 9 + seed) + (n - 0.5) * 0.05 * rough, thick = 0.042 * (1 - 0.55 * smoothstep(0.7, 1.14, a)) * smoothstep(-0.02, 0.05, a);
                        d = max(d, min((show * 1.2 - a) * 0.5, thick - abs(length(e) - r) * length(e) / max(0.01, length(e / half2))));
                    }
                }
                else if (style > 4.5)                                         // splat
                {
                    float a = atan2(p.y, p.x), len = length(p / float2(max(1, wide * 0.62), 1)), arm = Noise(float2(a * 2.6 + seed * 3, seed)) * Noise(float2(a * 7 + seed, 4));
                    d = (0.30 + 0.24 * arm * rough + 0.04 * n) * min(1, show * 1.15) - len;
                    float2 g = p * 5.5 + seed, id = floor(g); float dot2 = 0.34 * Hash(id + 2) * step(0.72, Hash(id)) - length(frac(g) - 0.5); d = max(d, min(dot2 * 0.18, min(show * 0.62 - len, 0.47 - abs(p.y))));
                }
                else if (style > 3.5)                                         // flat marker with square ends
                {
                    float edge = (Noise(float2(p.x * 9 + seed, step(0, p.y))) - 0.5) * 0.05 * rough; d = min(min(show * 1.03 - q.x - p.y * 0.10 / wide, q.x - 0.02 - p.y * 0.10 / wide), min(0.98 - q.x + p.y * 0.1 / wide, 0.33 + edge - abs(p.y)));
                    half4 m = Finish(i.color.rgb * (0.92 + 0.08 * Noise(float2(p.x, q.y * 26))), Edge(d), i); return m;
                }
                else                                                          // scribble
                {
                    float turns = max(3, wide * 2.2), x = q.x * turns, zig = abs(frac(x) * 2 - 1), slope = 2 * turns / wide;
                    float y = (zig - 0.5) * 0.72 + (Noise(float2(x * 0.7, seed)) - 0.5) * 0.2;
                    d = min(show * 1.05 - q.x, 0.060 * (1 - 0.4 * n * rough) - abs(p.y - y) / sqrt(1 + slope * slope * 0.52)); d = min(d, min(q.x, 1 - q.x) - 0.01);
                }
                return Finish(i.color.rgb, Edge(d), i);
            }
            ENDCG
        }
    }
}
