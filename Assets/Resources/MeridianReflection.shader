Shader "Kiteport/MeridianReflection"
{
    Properties { _Power("Power",Float)=1 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" "RenderType"="Transparent" }
        Blend One One
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Weather.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Power;
            CBUFFER_END
            float4 _Storm;
            float _LightLevel;
            struct Varyings { float4 pos:SV_POSITION; half3 tint:COLOR; float3 world:TEXCOORD0; };
            // Project the illuminated faces across the road beneath them. The
            // pavement, tyres and passing traffic occlude the reflected ray.
            Varyings vert(float4 p:POSITION,half4 colour:COLOR)
            {
                Varyings o;
                float3 source=TransformObjectToWorld(p.xyz);
                float3 eye=_WorldSpaceCameraPos;
                float above=eye.y-5.065;
                float height=max(.03,source.y-5.065);
                float t=saturate(above/max(.01,height+above));
                o.world=lerp(eye,source,t);
                o.world.y=5.065;
                o.pos=TransformWorldToHClip(o.world);
                o.tint=SRGBToLinear(colour.rgb)*(1-smoothstep(20.,95.,height));
                return o;
            }
            half4 frag(Varyings i):SV_Target
            {
                float2 xz=i.world.xz;
                float d=distance(i.world,_WorldSpaceCameraPos);
                float night=1.-smoothstep(.34,.87,_LightLevel);
                float wet=lerp(.19,.84,_Storm.x);
                float grain=noise2(xz*float2(8.7,10.6)+_Time.y*_Storm.x*.51);
                float lacquer=smoothstep(.27,.65,grain+.34*noise2(xz*.73));
                float dim=1.-smoothstep(60.,185.,d);
                return half4(i.tint*(night*wet*dim*lacquer*_Power),1);
            }
            ENDHLSL
        }
    }
}
