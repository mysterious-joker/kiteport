Shader "Kiteport/Lucent"
{
    Properties { _Strength("Light",Float)=1 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+5" "RenderType"="Transparent" }
        Pass
        {
            ZWrite Off Cull Off Blend SrcAlpha One
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Strength;
            CBUFFER_END
            float4 _Pulse;
            float4 _ExplorerFoot;
            float4 _WingAt;
            float _LightLevel;
            struct Vary { float4 pos:SV_POSITION; half4 col:COLOR; };
            Vary vert(float4 vertex:POSITION, half4 color:COLOR)
            {
                Vary o;
                float3 p=TransformObjectToWorld(vertex.xyz);
                float d=distance(_ExplorerFoot.xyz,p);
                float distanceToWing=distance(p,_WingAt.xyz);
                float wave=1.-smoothstep(0.,6.,abs(distance(_Pulse.xyz,p)-_Pulse.w));
                float glow=.24+1.24*(1-_LightLevel)+1.12*(1-smoothstep(2.,13.,min(d,distanceToWing)));
                float intensity=_Strength*(glow+.19*sin(p.x+_Time.y*2.+p.z*.61)+wave*2.);
                o.pos=TransformWorldToHClip(p);
                o.col=half4(color.rgb,saturate(intensity)*max(.1,1.-color.a));
                return o;
            }
            half4 frag(Vary i):SV_Target{return i.col;}
            ENDHLSL
        }
    }
}
