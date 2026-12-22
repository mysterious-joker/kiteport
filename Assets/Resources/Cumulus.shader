Shader "Neral/Cumulus"
{
    SubShader{
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest+8" "RenderType"="TransparentCutout" }
        Pass {
            ZWrite On Cull Back
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Weather.hlsl"
            float4 _SunVector, _Daylight, _Storm;
            struct V { float4 clip:SV_POSITION; float3 p:TEXCOORD0; half3 n:TEXCOORD1; half3 c:COLOR; };
            V vert(float3 p:POSITION,float3 n:NORMAL,half3 c:COLOR){
                V o;
                o.p=TransformObjectToWorld(p);
                o.p.x+=5.5*sin(.031*p.y+.007*p.x+_Time.y*.029);
                o.p.y+=2.2*sin(.043*p.z-.024*p.x+_Time.y*.056);
                o.clip=TransformWorldToHClip(o.p);o.n=n;o.c=c;
                return o;
            }
            half4 frag(V i):SV_Target{
                float3 eye=_WorldSpaceCameraPos-i.p;
                float d=length(eye);eye/=max(.1,d);
                float2 uv=i.p.xz*float2(.069,.057)+i.p.y*float2(-.039,.067)+float2(_Time.y*.034,0);
                float puff=noise2(uv)+.51*noise2(uv*3.21)+.22*noise2(uv*9.5);
                float3 n=normalize(i.n+float3(puff-.89,.1,.9-puff)*.39);
                float rim=1.-saturate(dot(n,eye));
                float fade=smoothstep(25.,103.,d)*smoothstep(44.,124.,_WorldSpaceCameraPos.y)*(1.-smoothstep(1050.,1450.,d));
                float depth=fade*(1.-smoothstep(.82,1.22,rim+.19*(puff-.75)));
                clip(depth-.98*frac(52.982*frac(dot(i.clip.xy,float2(.06711,.005837)))));
                float billow=saturate(.28+.29*dot(n,_SunVector.xyz)+.22*n.y+.16*i.c.g+.257*(puff-.8));
                half3 base=lerp(half3(.121,.189,.407),half3(.684,.721,.887),billow);
                half3 lit=lerp(base,half3(1.01,.843,.808),smoothstep(.45,.97,billow));
                float silver=rim*rim*(.18+.71*billow);
                half3 c=lit+half3(.62,.445,.353)*silver+.049*(puff-.91);
                c*=.105+.895*_Daylight.a*(1.-.33*_Storm.x);
                return half4(lerp(c,unity_FogColor.rgb,.07+.29*smoothstep(283.,1050.,d)),1);
            }
            ENDHLSL
        }
    }
}
