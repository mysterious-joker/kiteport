Shader "Kiteport/Island"
{
    Properties { _Tint ("Tint",Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            bool dryVault(float3 p) { return abs(p.x-620.)<70. && p.z>493. && p.z<660. && p.y<16.; }
        struct Input { float4 pos:POSITION; float3 n:NORMAL; half4 col:COLOR; };
        CBUFFER_START(UnityPerMaterial)
        half4 _Tint;
        CBUFFER_END
        float4 _Zephyr;
        float3 bend(Input v)
        {
            float3 p=TransformObjectToWorld(v.pos.xyz);
            float breeze=sin(p.x*.64+p.z*.42+_Time.y*1.9)+.48*sin(p.z*1.54-_Time.y*2.7);
            p.xz+=v.col.a*breeze*float2(.11,.06);
            float3 air=p-_Zephyr.xyz;
            p.xz+=v.col.a*air.xz*_Zephyr.w*saturate(1.-dot(air,air)*.044)*.38;
            return p;
        }
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float _LightLevel;
            float4 _ExplorerFoot, _Storm, _Headlights;
            #include "Weather.hlsl"
            #include "LionwindLight.hlsl"
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct Vertex { float4 pos:SV_POSITION; float3 world:TEXCOORD0; half3 normal:TEXCOORD1; half3 paint:COLOR; };
            Vertex vert(Input i)
            {
                Vertex o;
                o.world=bend(i);
                o.pos=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(i.n);
                o.paint=SRGBToLinear(i.col.rgb)*_Tint.rgb;
                return o;
            }
            #include "Hillside.hlsl"
            half4 frag(Vertex i):SV_Target
            {
                float dist=distance(_WorldSpaceCameraPos,i.world);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
                half3 n=normalize(i.normal);
                half lambert=saturate(dot(n,sun.direction)*.86+.14);
                half3 ambient=lerp(half3(.20,.155,.18),half3(.47,.62,.87),n.y*.5+.5);
                half3 lit=i.paint*(ambient*_LightLevel+sun.color*(.76*lambert*sun.shadowAttenuation));
                half edge=1-saturate(dot(n,normalize(_WorldSpaceCameraPos-i.world)));
                lit+=i.paint*.105*edge*edge;
                float2 grainUV=i.world.xz+i.world.y*float2(.39,.73);
                float mottled=noise2(grainUV*1.54)*.75+noise2(grainUV*8.)*.25;
                lit*=.875+.25*mottled;
                float3 contact=i.world-_ExplorerFoot.xyz;
                float blob=dot(contact.xz*float2(1.3,1),contact.xz*float2(1.3,1))+abs(contact.y)*.39;
                lit*=1-.52*_ExplorerFoot.w*(1-smoothstep(0,.39,blob));
                if(_Headlights.z>.01 && dist<60)
                {
                    float ahead=dot(contact.xz,_Headlights.xy);
                    float lateral=abs(dot(contact.xz,_Headlights.yx*float2(-1,1)));
                    float cone=1.-smoothstep(.28,.58,abs(lateral-.84)/(max(0.,ahead)+.15));
                    float beam=cone*smoothstep(1.45,4.,ahead)*(1.-smoothstep(5.,36.,ahead));
                    beam*=1.-smoothstep(1.,5.,abs(i.world.y-_Headlights.w));
                    lit+=beam*i.paint*half3(2.1,2.35,2.62)*_Headlights.z;
                }
                if(i.world.y<125)
                {
                    float glow=saturate((i.paint.r-i.paint.b*1.6)*2.1)*saturate(i.paint.g*2.1);
                    lit+=glow*i.paint*(1-_LightLevel)*.63;
                    float sunlit=saturate(dot(sun.direction,normalize(i.world-_WorldSpaceCameraPos)));
                    lit+=half3(.37,.23,.09)*sunlit*sunlit*edge*edge*_LightLevel;
                }
                // Low skylight under the basalt roof, with cool reflected
                // light strongest along the ranks of turquoise crystal.
                float grotto=saturate((66-abs(i.world.x+1160))*.125)
                    *saturate((i.world.z-239)*.12)*saturate((331-i.world.z)*.19)*saturate((41-i.world.y)*.1);
                lit*=lerp(half3(1,1,1),half3(.24,.29,.53),grotto);
                lit+=grotto*i.paint*saturate(i.paint.b-.18)*1.24;
                // Cold stone at the edge of a travelling pool of lamplight.
                if(dryVault(i.world) && i.world.z>499.)
                {
                    float lampD=length(contact-float3(0,1.7,0));
                    half lamp=1./(1.+lampD*lampD*.092);
                    half shaft=1.-smoothstep(1.,4.,length(i.world.xz-float2(620.,553.)));
                    half guide=saturate((i.paint.r-i.paint.b*4.)*2.)*saturate(i.paint.g*2.);
                    half3 stone=i.paint*( .65+.35*mottled)*(half3(.047,.061,.131)+half3(1.32,.84,.51)*lamp+
                        half3(.39,.47,.65)*shaft+guide*half3(.21,.095,.029));
                    // Local amber and blue bounce from the three crypts.
                    // The outer desert stays on the ordinary lighting path.
                    float3 p=i.world;
                    float3 scale=(p-float3(620,-11.2,590))*float3(.25,.38,.23);
                    float wash=exp2(-dot(scale,scale)*.57);
                    float phase=_Time.y*3.2+floor(p.z*.45);
                    float flicker=.97+.048*sin(phase)+.024*sin(2.43*phase);
                    float gold=saturate(3.*(i.paint.r-i.paint.b))*smoothstep(.21,.57,i.paint.g);
                    float glaze=saturate(i.paint.g-i.paint.r)*smoothstep(.49,.92,i.paint.b);
                    float lampHouse=smoothstep(604.,615.,p.z)*(1.-smoothstep(-21.,-9.,p.y));
                    float chamber=exp2(-.39*abs(p.x-591.))+.6*exp2(-.36*abs(p.x-583.));
                    float royal=exp2(-.21*abs(p.x-670.));
                    float canal=exp2(-.55*abs(644.-p.z));
                    half3 backlight=half3(1.,.56,.24)*(.51*wash+.32*royal);
                    backlight+=lampHouse*(half3(.06,.37,.51)*chamber+half3(.23,.21,.27)*(.57+.4*canal));
                    half3 eye=normalize(_WorldSpaceCameraPos-p);
                    float edgeGold=pow(saturate(dot(n,normalize(eye+float3(-.47,.59,-.61)))),15.);
                    stone+=i.paint*(backlight*(.79+.36*n.y)*flicker+glaze*lampHouse*.68);
                    float3 lightDir=normalize(float3(-.47,.72,-.31));
                    float contour=saturate(dot(n,lightDir));
                    stone*=.56+.55*contour;
                    // The six pairs of oil bowls share the same 8.8 m
                    // spacing as the bearing ribs along the sloped shaft.
                    if(abs(p.x-620.)<3.8 && p.z>507. && p.z<560.)
                    {
                        float oilZ=510.675+8.8*clamp(round((p.z-510.675)/8.8),0.,5.);
                        float3 delta=float3(abs(p.x-620.)-1.956,p.y-(8.97-.400727*(oilZ-506.)),p.z-oilZ);
                        float ember=exp2(-1.17*dot(delta,delta));
                        stone+=half3(1.26,.56,.18)*flicker*ember*(i.paint+.039);
                        stone+=half3(2.7,1.41,.3)*exp2(-68.*dot(delta,delta))*flicker;
                        stone+=half3(.49,.51,.46)*i.paint*exp2(-.127*(p.z-507.))*_LightLevel;
                    }
                    stone+=gold*half3(1.,.72,.33)*(.048+.65*edgeGold+.075*wash)*flicker;
                    // Pool the light at floor level. The travelling lamp should
                    // still give sandals, plinths and columns a contact shadow.
                    float2 q=abs(p.xz-float2(620.,591.));
                    float plinth=length(max(q-float2(2.29,3.255),0.));
                    float guardian=length(max(abs(q-float2(3.92,1.18))-float2(.96,1.34),0.));
                    float occlusion=(1.-smoothstep(0.,1.,min(plinth,guardian)))*(1.-smoothstep(-15.,-14.65,p.y));
                    stone*=1.-.54*occlusion;
                    stone*=1.-.49*(1.-smoothstep(.01,.55,blob));
                    lit=lerp(lit,stone,smoothstep(500.,514.,p.z)*(1.-smoothstep(7.,14.,p.y)));
                }
                float3 passLocal=i.world-float3(-1330.,14.,605.);
                if(abs(passLocal.x)<41. && passLocal.z> -30. && passLocal.z<50.)
                    lit=KeepLight(passLocal,lit,i.paint,n,_WorldSpaceCameraPos-i.world,dist,mottled,length(contact-float3(0,1.3,0)));
                lit=GroveLight(i.world,lit,dist,_LightLevel,sun.direction);
                float fog=1-exp(-max(0,dist-20)*(.00131+.00165*_Storm.x));
                fog=lerp(fog,1.,smoothstep(965.,1520.,dist));
                lit=lerp(lit,unity_FogColor.rgb,saturate(fog));
                if(_WorldSpaceCameraPos.y<-.05 && !dryVault(_WorldSpaceCameraPos))
                {
                    float deep=saturate(-_WorldSpaceCameraPos.y*.021);
                    float shimmer=noise2(i.world.xz*.46+_Time.y*.33+i.world.y*.13);
                    float vein=1.-smoothstep(.008,.075,abs(shimmer-.48));
                    half3 gleam=half3(.25,.86,.91)*vein*saturate(n.y*.8+.2);
                    half3 water=lerp(half3(.019,.46,.58),half3(.005,.048,.15),deep);
                    lit=lit*half3(.68,1.,1.09)+gleam*.29;
                    lit+=max(0,i.paint.g-i.paint.r)*i.paint*.31;
                    lit=lerp(lit,water,1.-exp(-dist*(.012+.006*deep)));
                }
                return half4(lit,1);
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ColorMask 0
            HLSLPROGRAM
            #pragma vertex caster
            #pragma fragment opaque
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 caster(Input i):SV_POSITION
            {
                float3 p=ApplyShadowBias(bend(i),TransformObjectToWorldNormal(i.n),_LightDirection);
                return ApplyShadowClamping(TransformWorldToHClip(p));
            }
            half4 opaque():SV_Target { return 0; }
            ENDHLSL
        }
    }
}
