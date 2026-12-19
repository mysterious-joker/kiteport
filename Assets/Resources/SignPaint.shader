Shader "Kiteport/SignPaint"
{
    Properties { _MainTex ("Letters",2D)="white"{} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off ZWrite Off ZTest LEqual
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            struct VS { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
            VS vert(float4 p:POSITION,float2 uv:TEXCOORD0)
            {
                VS o; o.pos=TransformObjectToHClip(p.xyz); o.uv=uv;return o;
            }
            half4 frag(VS i):SV_Target
            {
                return half4(1,.92,.63,SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).a);
            }
            ENDHLSL
        }
    }
}
