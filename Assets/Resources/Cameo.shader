Shader "Kiteport/Cameo"
{
    // Character palette stays readable against snow, in the shade of a porch,
    // and underwater. Vertex alpha is 0 for cloth, .3 for skin, .65 for
    // gemstones and 1 for the wet surface of the eye.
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
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            bool dryVault(float3 p) { return abs(p.x-620.)<70. && p.z>493. && p.z<660. && p.y<16.; }
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            float _LightLevel, _CameoLantern;
            float4 _Storm, _StoryPose;
            float3 expression(float3 p)
            {
                if(_StoryPose.w<.5)return p;
                float3 q=p-float3(0,_StoryPose.z*.048,0);
                if(q.z<.075 || q.y>-.009 || q.y<-.096)return p;
                float2 d=(float2(abs(q.x),q.y)-float2(.041,-.036))*float2(41,43);
                float cheek=exp(-dot(d,d))*_StoryPose.x;
                p.y+=.0043*cheek;
                p.z+=.0031*cheek;
                float corner=smoothstep(.006,.023,abs(q.x));
                p.y+=.0025*corner*_StoryPose.x*(1.-smoothstep(.0,.019,abs(q.y+.048)));
                p.y-=.0048*_StoryPose.y*_StoryPose.z*(1.-corner)*smoothstep(.048,.051,-q.y);
                return p;
            }
            struct Varyings {
                float4 pos:SV_POSITION;
                float3 world:TEXCOORD0;
                half3 n:TEXCOORD1;
                half4 palette:COLOR;
            };
            Varyings vert(float4 pos:POSITION,half3 n:NORMAL,half4 c:COLOR)
            {
                Varyings o;
                o.world=TransformObjectToWorld(expression(pos.xyz));
                o.pos=TransformWorldToHClip(o.world);
                o.n=TransformObjectToWorldNormal(n);
                o.palette=half4(SRGBToLinear(c.rgb),c.a);
                return o;
            }
            half4 frag(Varyings i):SV_Target
            {
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
                half3 n=SafeNormalize(i.n);
                float3 towards=_WorldSpaceCameraPos-i.world;
                half3 eye=normalize(towards);
                float dist=length(towards);
                half facing=saturate(dot(n,eye));
                half skin=step(.15,i.palette.a)*(1.-step(.5,i.palette.a));
                half lens=step(.5,i.palette.a);
                half d=dot(sun.direction,n);
                half soft=saturate(.24+.76*d);
                half3 base=i.palette.rgb;
                half3 light=lerp(half3(.19,.14,.16),half3(.53,.66,.89),.5+.5*n.y)*_LightLevel;
                light+=.66*sun.color*soft*sun.shadowAttenuation;
                // Pale bounce from the ground and a soft warm key for portraits.
                half close=1.-smoothstep(2.,6.,dist);
                half3 key=normalize(eye+half3(.57,.45,0.));
                light+=half3(.99,.81,.63)*(.08+.36*close)*saturate(dot(n,key)*.67+.33);
                light+=half3(.13,.037,.018)*skin*saturate(.36-d)*_LightLevel;
                light+=_CameoLantern*half3(.39,.188,.072)*saturate(.62+.38*n.y);
                // Diffused fill softens the cheek-to-jaw terminator on snow.
                light=lerp(light,.77*light+half3(.227,.189,.17)*(.54+.46*_LightLevel),skin*close);
                // Two broad tones on faces and a warmer, narrow penumbra below the cheek.
                half keytone=smoothstep(-.14,.12,d+.23*n.y);
                half3 shade=lerp(half3(.91,.77,.82),half3(1.07,1.02,.99),keytone);
                light=lerp(light,shade*(light*.57+half3(.49,.439,.42)*(.5+.5*_LightLevel)),skin);
                half3 color=base*light;
                half gloss=saturate(dot(n,normalize(eye+sun.direction)));
                color+=sun.shadowAttenuation*sun.color*((.012+skin*.015)*pow(gloss,29.)+lens*lerp(1.23,.051,step(.9,i.palette.a))*pow(gloss,80.));
                half fresnel=pow(1.-facing,3.);
                color+=(base*.33+half3(.021,.037,.072))*(.8+.52*lens)*fresnel*_LightLevel;
                color+=lens*base*.25;
                half water=dryVault(_WorldSpaceCameraPos)?0:step(_WorldSpaceCameraPos.y,-.05);
                color=lerp(color,color*half3(.64,.93,1.04)+half3(.015,.057,.073),water);
                half fog=1.-exp(-max(0.,dist-20.)*(.00131+.00165*_Storm.x));
                return half4(lerp(color,unity_FogColor.rgb,fog),1.);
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
            bool dryVault(float3 p) { return abs(p.x-620.)<70. && p.z>493. && p.z<660. && p.y<16.; }
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 vert(float4 p:POSITION,half3 n:NORMAL):SV_POSITION
            {
                float3 biased=ApplyShadowBias(TransformObjectToWorld(p.xyz),TransformObjectToWorldNormal(n),_LightDirection);
                return ApplyShadowClamping(TransformWorldToHClip(biased));
            }
            half4 frag():SV_Target {return 0;}
            ENDHLSL
        }
    }
}
