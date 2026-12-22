Shader "Sonoria/HighSky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 ray : TEXCOORD0;
            };
            Varyings Vert(float4 vertex : POSITION)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(vertex.xyz);
                o.ray = vertex.xyz;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 d = normalize(i.ray);
                half3 horizon = half3(.84,.925,1);
                half3 sky = lerp(horizon, half3(.27,.68,.91), smoothstep(-.06,.42,d.y));
                sky = lerp(sky, half3(.18,.31,.69), smoothstep(.22,1,d.y));
                sky = lerp(sky, half3(.55,.51,.77), smoothstep(.05,.7,-d.y));
                float sun = saturate(dot(d,normalize(float3(.43,.694,-.575))));
                sky += half3(.26,.18,.07) * pow(sun, 18);
                sky = lerp(sky,half3(1,.98,.83),smoothstep(.9983,.9988,sun));
                // Project stylised wind streaks onto a plane above the courtyard.
                float2 p = d.xz / max(.045,d.y) * float2(1.1,3.6);
                p.x += _Time.y * .025;
                float wind = sin(p.y + sin(p.x)) + .6*sin(p.x*2.7 + p.y*1.2) + .28*sin(p.y*4 - p.x*.9);
                float cloud = (.24*smoothstep(.8,.88,wind) + .46*smoothstep(1.18,1.23,wind))
                    * smoothstep(.06,.22,d.y) * (1 - smoothstep(.6,1,d.y));
                sky = lerp(sky, half3(1,.975,.96), cloud);
                #ifndef UNITY_COLORSPACE_GAMMA
                    sky = SRGBToLinear(sky);
                #endif
                return half4(sky,1);
            }
            ENDHLSL
        }
    }
}
