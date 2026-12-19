Shader "Kiteport/Coachwork"
{
    Properties
    {
        _Finish ("Finish", Float) = 0
        _Power ("Lamp power", Float) = 0
        _Thread ("Starlight", Float) = 0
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
            float _Finish, _Power, _Thread;
            CBUFFER_END
            float4 _Daylight, _Storm;
            float _LightLevel;
            struct Varyings {
                float4 position : SV_POSITION;
                float3 world : TEXCOORD0;
                half3 n : TEXCOORD1;
                float3 local : TEXCOORD2;
                half3 color : COLOR;
            };
            Varyings vert(float4 pos:POSITION,half3 normal:NORMAL,half4 paint:COLOR)
            {
                Varyings o;
                o.world=TransformObjectToWorld(pos.xyz);
                o.local=pos.xyz;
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
                half glass=step(.5,_Finish);
                half clearcoat=(1.-glass)*saturate((i.color.r-i.color.g)*2.15)*saturate((i.color.g-i.color.b)*7.);
                half wet=saturate(_Storm.x*(1.-_Storm.y));
                // Keep the papaya pigment in the diffuse layer and the sky
                // in the clear coat. Broad warm bounce remains after sunset.
                half3 diffuse=(.29+.18*n.y)*_LightLevel+sun.color*(.69*saturate(dot(n,sun.direction))*sun.shadowAttenuation);
                diffuse+=clearcoat*(half3(.27,.23,.16)+lamps*.6);
                half3 color=i.color*diffuse;
                color=lerp(color,bounce,(.184-.117*clearcoat+.056*wet+.46*fresnel)+glass*.12);
                color+=sun.color*(pow(sunward,222.)*1.94+(.21-.12*clearcoat)*pow(sunward,25.))*sun.shadowAttenuation;
                // Beads are attached to the bonnet in object space. Avoid
                // subpixel sparkle when the car is farther from the camera.
                if(wet>.04 && n.y>.18)
                {
                    float2 uv=(i.local.xz+i.local.y*float2(.63,.21))*29.;
                    float2 cell=floor(uv);
                    float2 seed=frac(sin(float2(dot(cell,float2(12.3,89.1)),dot(cell,float2(-13.3,8.2))))*243.7);
                    float2 d=frac(uv)-seed*.71-.145;
                    float bead=(1.-smoothstep(.002,.025,dot(d,d)))*(1.-smoothstep(2.1,5.2,length(view)));
                    color+=bead*wet*(.18+.33*sunward)*sky;
                }
                if (_Finish>.5 && _Finish<1.5)
                {
                    // The reflected sky grows along the edges of the laminated screen.
                    half shade = saturate(.9 - i.local.y*.32);
                    color *= half3(.42,.56,.68) + fresnel*.18;
                    color += pow(saturate(1.-abs(r.y-.19)),23.)*half3(.19,.21,.25)*shade;
                }
                if (_Thread>.1)
                {
                    color += half3(.02,.11,.18)*fresnel*(.5+.5*cos(6.*r.y+4.*r.x));
                    if(_Thread>.9)
                    {
                        float2 uv = float2(i.local.x + i.local.y * .92, i.local.z) * 9.;
                        uv.y -= _Time.y*1.4;
                        float2 cell=floor(uv);
                        float seed = frac(sin(dot(cell,float2(54.7,26.3)))*213.7);
                        float d = length(frac(uv)-float2(.16+.63*seed,.46));
                        half star=(1.-smoothstep(.012,.094,d))*smoothstep(.4,.95,seed);
                        color += star*half3(.88,1.3,2.)*(.67+.33*cos(seed*8.+_Time.y*5.));
                    }
                }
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
