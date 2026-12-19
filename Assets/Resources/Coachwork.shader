Shader "Kiteport/Coachwork"
{
    Properties
    {
        _Finish ("Finish", Float) = 0
        _Power ("Lamp power", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Cull Off
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Finish, _Power;
            CBUFFER_END
            float4 _Daylight;
            float _LightLevel;
            struct Varyings {
                float4 position : SV_POSITION;
                float3 world : TEXCOORD0;
                half3 n : TEXCOORD1;
                half3 color : COLOR;
            };
            Varyings vert(float4 pos:POSITION,half3 normal:NORMAL,half4 paint:COLOR)
            {
                Varyings o;
                o.world=TransformObjectToWorld(pos.xyz);
                o.position=TransformWorldToHClip(o.world);
                o.n=TransformObjectToWorldNormal(normal);
                o.color=SRGBToLinear(paint.rgb);
                return o;
            }
            half4 frag(Varyings i):SV_Target
            {
                float3 view=_WorldSpaceCameraPos-i.world;
                half3 eye=normalize(view), n=normalize(i.n);
                if(dot(n,eye)<0) n=-n;
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
                half3 r=reflect(-eye,n);
                half fresnel=pow(1.-saturate(dot(n,eye)),3.);
                half sunward=saturate(dot(r,sun.direction));
                half sky=smoothstep(-.16,.25,r.y);
                half3 horizon=lerp(unity_FogColor.rgb,_Daylight.rgb,saturate(r.y*1.6));
                half3 bounce=lerp(half3(.032,.046,.07)*_LightLevel,horizon,sky);
                bounce+=half3(.9,.94,1.)*(_LightLevel*.25*pow(1.-saturate(abs(r.y-.17)),14.));
                half3 lamps=half3(.96,.52,.32)*(1.-_LightLevel);
                bounce+=lamps*(.1+.53*pow(abs(sin(dot(r.xz,half2(7.,11.)))),26.))*smoothstep(.74,1.,1.-abs(r.y-.25));
                half3 color=i.color*(.26+.22*n.y)*_LightLevel;
                color+=sun.color*i.color*(.63*saturate(dot(n,sun.direction))*sun.shadowAttenuation);
                half glass=step(.5,_Finish);
                color=lerp(color,bounce,(.19+.43*fresnel)+glass*.16);
                color+=sun.color*(pow(sunward,185.)*1.8+.27*pow(sunward,25.))*sun.shadowAttenuation;
                if(_Finish>1.5) color=i.color*_Power;
                return half4(lerp(color,unity_FogColor.rgb,1.-exp(-max(0.,length(view)-24.)*.00135)),1.);
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 vert(float4 p:POSITION):SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half4 frag():SV_Target { return 0; }
            ENDHLSL
        }
    }
}
