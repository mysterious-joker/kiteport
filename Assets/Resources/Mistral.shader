Shader "Kiteport/Mistral"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+3" }
        Cull Off ZWrite Off Blend SrcAlpha One
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Vary { float4 p:SV_POSITION; half4 c:COLOR; float2 uv:TEXCOORD0; };
            Vary vert(float4 p:POSITION,half4 c:COLOR,float2 uv:TEXCOORD0)
            {
                Vary o;
                o.p=TransformObjectToHClip(p.xyz);
                o.c=c;o.uv=uv;
                return o;
            }
            half4 frag(Vary i):SV_Target
            {
                half l=1-abs(2*i.uv.y-1);
                i.c.a*=l*l*(1.-smoothstep(.55,1.,i.uv.x));
                return i.c;
            }
            ENDHLSL
        }
    }
}
