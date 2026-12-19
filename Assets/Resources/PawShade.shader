Shader "Kiteport/PawShade"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha Offset -1, -1
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Varyings { float4 p:SV_POSITION; float2 uv:TEXCOORD0; half opacity:TEXCOORD1; };
            Varyings Vert(float4 position:POSITION,float3 uv:NORMAL,half4 color:COLOR)
            {
                Varyings o;
                o.p=TransformObjectToHClip(position.xyz);
                o.uv=uv.xy;
                o.opacity=color.a;
                return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float r=saturate(1-dot(i.uv,i.uv));
                return half4(.021,.008,.012,i.opacity*r*r);
            }
            ENDHLSL
        }
    }
}
