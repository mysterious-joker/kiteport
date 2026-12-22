Shader "Neral/CoveCraft"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        struct Input{float3 p:POSITION;float3 n:NORMAL;half4 c:COLOR;float4 uv:TEXCOORD0;float4 t:TANGENT;};
        float3 World(Input i){
            float3 p=TransformObjectToWorld(i.p);
            float a=p.x*.64+p.z*.42+_Time.y*1.9;
            p.xz+=i.c.a*(sin(a)+.48*sin(p.z*1.54-_Time.y*2.7))*float2(.11,.06);
            return p;
        }
        ENDHLSL
        Pass
        {
            Tags{"LightMode"="UniversalForward"}
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Weather.hlsl"
            float4 _AureliaAir,_ExplorerFoot,_Storm,_Headlights;
            float _LightLevel,_AureliaFlow;
            static const float4 _StreetDoor=float4(0,0,0,1);
            static const float4 _RoomBox=float4(0,0,0,0);
            #include "AureliaSurface.hlsl"
            struct Out{float4 pos:SV_POSITION;float3 p:TEXCOORD0;half3 n:TEXCOORD1;half3 col:COLOR;float3 uv:TEXCOORD2;half3 t:TEXCOORD3;};
            Out vert(Input i)
            {
                Out o;
                o.p=World(i);o.pos=TransformWorldToHClip(o.p);
                o.n=TransformObjectToWorldNormal(i.n);
                o.t=TransformObjectToWorldDir(i.t.xyz);
                o.col=SRGBToLinear(i.c.rgb);
                o.uv=i.uv.xyz;
                return o;
            }
            half4 frag(Out i):SV_Target
            {
                float3 p=i.p;
                float3 eye=_WorldSpaceCameraPos-p;
                float d=length(eye);
                half3 V=eye/max(d,.001);
                half3 N=SafeNormalize(i.n);
                if(dot(N,V)<0)N=-N;
                half3 T=SafeNormalize(i.t);
                half3 B=SafeNormalize(cross(N,T));
                half3 c=i.col;
                int id=(int)round(i.uv.z);
                float rough,metal;
                TownFinish(id,d,i.uv.xy,p,N,T,B,c,rough,metal);
                if(id==2){
                    // Horizontal mineral beds folded into the outcropping.
                    float2 q=float2(p.x*.36+p.z*.29,p.y*.52);
                    float e=noise2(q*.67)+.43*noise2(q*3.6)+.21*noise2(q*10.4);
                    float fracture=noise2(float2(q.x*2.81,q.y*1.18)+e*.81);
                    float jagged=smoothstep(.018,.054,abs(fracture-.496));
                    c*=lerp(.67,1.08,jagged);
                    float bed=frac(p.y*1.07+p.x*.050+p.z*.17+.69*e);
                    float veins=1.-smoothstep(.013,.081,min(bed,1.-bed));
                    c*=lerp(half3(.53,.64,.71),half3(1.12,1.,.89),e)*(.98-.26*veins);
                }
                if(p.y<1.1 && p.z>370.){
                    float tide=1.-smoothstep(.035,.78,p.y+.13*noise2(p.xz*5.));
                    c*=1.-tide*half3(.53,.27,.24);rough*=1.-.42*tide;
                }
                Light sun=GetMainLight(TransformWorldToShadowCoord(p));
                half3 result=StreetLight(p,N,V,c,sun,id,d,rough,metal);
                float fog=1.-exp(-max(0.,d-20.)*(.00131+.00165*_Storm.x));
                result=lerp(result,unity_FogColor.rgb,max(fog,smoothstep(965.,1520.,d)));
                if(_WorldSpaceCameraPos.y<-.05){
                    float deep=saturate(-_WorldSpaceCameraPos.y*.021);
                    half3 water=lerp(half3(.019,.46,.58),half3(.005,.048,.15),deep);
                    float silk=noise2(p.xz*.51+p.y*.245+float2(.26,-.21)*_Time.y);
                    silk+=.28*noise2(p.zx*.956-float2(.31,.084)*_Time.y)-.14;
                    float vein=1.-smoothstep(.005,.055,abs(silk-.49));
                    result=result*half3(.64,.91,1.09)+half3(.065,.193,.22)*vein*saturate(.48+.52*N.y);
                    if(id==12)result+=c*.33;
                    result=lerp(result,water,1.-exp(-d*(.012+.006*deep)));
                }
                return half4(result,1);
            }
            ENDHLSL
        }
        Pass
        {
            Tags{"LightMode"="ShadowCaster"}
            ZWrite On ColorMask 0
            HLSLPROGRAM
            #pragma vertex ShadowCove
            #pragma fragment opaque
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 ShadowCove(Input i):SV_POSITION{
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(World(i),TransformObjectToWorldNormal(i.n),_LightDirection)));
            }
            half4 opaque():SV_Target{return 0;}
            ENDHLSL
        }
    }
}
