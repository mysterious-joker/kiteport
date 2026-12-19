Shader "Kiteport/BaySky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        ZWrite Off Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Weather.hlsl"
            float4 _Daylight;
            float4 _SunVector;
            struct VS { float4 pos:SV_POSITION; float3 ray:TEXCOORD0; };
            VS vert(float4 p:POSITION)
            {
                VS v;
                v.pos=TransformObjectToHClip(p.xyz);
                v.ray=p.xyz; return v;
            }
            half4 frag(VS v):SV_Target
            {
                float3 d=normalize(v.ray);
                float sun=saturate(dot(d,_SunVector.xyz));
                float h=max(d.y,0);
                half3 sky=lerp(unity_FogColor.rgb,_Daylight.rgb,1-exp(-h*4.4));
                sky+=half3(1,.78,.43)*(pow(sun,24)*.38+smoothstep(.9991,.9996,sun)*2);
                float2 p=d.xz/(h+.11)*1.1+float2(_Time.y*.006,0);
                float f=noise2(p)*.61+noise2(p*2.26)*.23+noise2(p*5.1)*.1+noise2(p*11.2)*.06;
                float shape=smoothstep(.54,.567,f)*smoothstep(.01,.13,h);
                half3 clouds=lerp(half3(.55,.79,.99),half3(1.13,1.06,.96),smoothstep(.54,.63,f));
                return half4(lerp(sky,clouds*_Daylight.a,shape),1);
            }
            ENDHLSL
        }
    }
}
