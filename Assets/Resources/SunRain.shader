Shader "Neral/SunRain"
{
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-9" "RenderType"="Transparent"}
        Pass
        {
            ZWrite Off Cull Off Blend SrcAlpha One
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Weather.hlsl"
            float4 _Daylight,_SunVector,_Storm;
            struct Beam {float4 clip:SV_POSITION; float3 p:TEXCOORD0; float2 st:TEXCOORD1; half power:TEXCOORD2;};
            Beam vert(float3 p:POSITION, float3 edge:NORMAL, half4 c:COLOR)
            {
                Beam o;
                o.p=TransformObjectToWorld(p);
                // The shaft ends diffuse away before they reach the ground,
                // and the opening drifts gently with the cloud layer.
                o.p.xz+=_SunVector.xz*min(1.6,rcp(max(_SunVector.y,.34)))*edge.z;
                o.p.xz+=float2(3.8,2.1)*sin(_Time.y*.129+p.y*.007);
                o.clip=TransformWorldToHClip(o.p);
                o.st=edge.xy;o.power=c.a;
                return o;
            }
            half4 frag(Beam i):SV_Target
            {
                float t=_Time.y;
                float3 delta=i.p-_WorldSpaceCameraPos;
                float falloff=smoothstep(19.,59.,length(delta))*(1.-smoothstep(415.,618.,length(delta)));
                float2 uv=i.st;
                float lum=noise2(float2(uv.x*3.1,t*.086))+.26*noise2(float2(uv.x*17,t*.058));
                float shape=smoothstep(.03,.29,uv.y)*(1.-smoothstep(.55,.989,uv.y))*(1.-smoothstep(.13,.97,abs(uv.x)));
                half sunFade=smoothstep(.07,.53,_SunVector.y)*saturate(_Daylight.a)*(1.-.89*_Storm.x);
                return half4(1.,.86,.62,sunFade*shape*lum*i.power*falloff);
            }
            ENDHLSL
        }
    }
}
