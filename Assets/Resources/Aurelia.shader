Shader "Neral/Aurelia"
{
    Properties
    {
        _Joinery("Joinery",Float)=0
        _StreetDoor("Threshold",Vector)=(0,0,0,1)
        _RoomBox("Half width, depth, floor, valid",Vector)=(0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _StreetDoor,_RoomBox;
            float _Joinery;
        CBUFFER_END
        float4 _AureliaAir,_ExplorerFoot,_Storm,_Zephyr,_Headlights;
        float _LightLevel,_AureliaFlow;
        float4 _Overpass;
        struct SurfaceIn {float4 p:POSITION;float3 n:NORMAL;half4 c:COLOR;float4 uv:TEXCOORD0;float4 t:TANGENT;};
        float3 windPosition(SurfaceIn v){
            float3 p=TransformObjectToWorld(v.p.xyz);
            float breeze=sin(p.x*.64+p.z*.42+_Time.y*1.9)+.48*sin(p.z*1.54-_Time.y*2.7);
            float3 air=p-_Zephyr.xyz;
            p.xz+=v.c.a*(breeze*float2(.11,.06)+air.xz*_Zephyr.w*saturate(1.-dot(air,air)*.044)*.38);
            if(p.x>1033 && p.x<1117 && p.z< -1386 && p.z> -1466)
                p.xz+=v.c.a*float2(.58,-.24)*(_Overpass.y+.47*_Overpass.z);
            return p;
        }
        ENDHLSL
        Pass
        {
            Tags {"LightMode"="UniversalForward"}
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Weather.hlsl"
            #define NERAL_PASTURE 1
            #include "AureliaSurface.hlsl"
            struct StreetV
            {
                float4 clip:SV_POSITION; float3 p:TEXCOORD0; half3 n:TEXCOORD1;
                half3 c:COLOR; float3 uv:TEXCOORD2; half3 t:TEXCOORD3;
            };
            StreetV vert(SurfaceIn v)
            {
                StreetV o;
                o.p=windPosition(v);
                o.clip=TransformWorldToHClip(o.p);
                o.n=TransformObjectToWorldNormal(v.n);
                o.c=SRGBToLinear(v.c.rgb);
                o.uv=v.uv.xyz;
                o.t=mul((float3x3)unity_ObjectToWorld,v.t.xyz);
                return o;
            }
            #include "Hillside.hlsl"
            half4 frag(StreetV i):SV_Target
            {
                float3 p=i.p;
                float3 eye=_WorldSpaceCameraPos-p;
                float d=length(eye);
                half3 V=eye/max(.001,d);
                half3 N=SafeNormalize(i.n);
                Light sun=GetMainLight(TransformWorldToShadowCoord(p));
                half3 c=i.c;
                int id=(int)round(i.uv.z);
                if(id<=0){
                    if(c.r>.62 && c.g>.265 && c.b<.142)id=4;
                    else if(c.r<.39 && c.r>c.g*1.41 && c.b<c.r*.86)id=1;
                    else if(c.g>c.r*1.32 && c.g>c.b*1.12)id=8;
                    else id=_Joinery>.5?6:2;
                }
                bool painted=i.uv.z<.5 || dot(i.t,i.t)<.03;
                half3 T=painted?SafeNormalize(cross(abs(N.y)>.89?half3(0,0,1):half3(0,1,0),N)):SafeNormalize(i.t);
                half3 B=SafeNormalize(cross(N,T));
                float2 uv=painted?float2(dot(p,T),dot(p,B)):i.uv.xy;
                float sharp,metal;
                TownFinish(id,d,uv,p,N,T,B,c,sharp,metal);
                half3 col=StreetLight(p,N,V,c,sun,id,d,sharp,metal);
                col=GroveLight(p,col,d,_LightLevel,sun.direction);
                float fog=1-exp(-max(0.,d-20.)*(.00131+.00165*_Storm.x));
                return half4(lerp(col,unity_FogColor.rgb,max(fog,smoothstep(965.,1520.,d))),1);
            }
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="ShadowCaster"}
            ZWrite On ColorMask 0
            HLSLPROGRAM
            #pragma vertex caster
            #pragma fragment opaque
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 caster(SurfaceIn v):SV_POSITION
            {
                float3 p=ApplyShadowBias(windPosition(v),TransformObjectToWorldNormal(v.n),_LightDirection);
                return ApplyShadowClamping(TransformWorldToHClip(p));
            }
            half4 opaque():SV_Target { return 0; }
            ENDHLSL
        }
    }
}
