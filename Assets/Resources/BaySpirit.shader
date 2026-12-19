Shader "Kiteport/BaySpirit"
{
    Properties { _BaseMap ("Coat", 2D) = "white" {} _Smoothness ("Smoothness", Float) = .22 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            struct Vary { float4 clip:SV_POSITION; float2 uv:TEXCOORD0; float3 n:TEXCOORD1; float3 view:TEXCOORD2; };
            Vary vert(float4 position:POSITION,float3 normal:NORMAL,float2 uv:TEXCOORD0)
            {
                Vary v;
                float3 p=TransformObjectToWorld(position.xyz);
                v.clip=TransformWorldToHClip(p);
                v.uv=uv;
                v.n=TransformObjectToWorldNormal(normal);
                v.view=_WorldSpaceCameraPos-p;
                return v;
            }
            half4 frag(Vary v):SV_Target
            {
                half3 c=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,v.uv).rgb;
                half3 n=normalize(v.n);
                half luminous=saturate(c.g-c.r)*1.6;
                half rim=pow(saturate(1.-abs(dot(normalize(v.view),n))),3.);
                c*=.68+.24*n.y+luminous*(1.4+.24*sin(_Time.y*2.6));
                c+=half3(.12,.46,.68)*(.53+luminous)*rim;
                return half4(c,1.);
            }
            ENDHLSL
        }
    }
}
