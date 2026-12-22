Shader "Kiteport/FirstLight"
{
    Properties
    {
        _Glass ("Leadlights", Float) = 0
        _Song ("Organ note", Range(0,1)) = 0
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Weather.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Glass, _Song;
            CBUFFER_END
            float _LightLevel;
            float4 _Storm, _ExplorerFoot, _SunVector;
            struct Screen
            {
                float4 clip:SV_POSITION;
                float3 world:TEXCOORD0;
                float3 local:TEXCOORD1;
                half3 n:TEXCOORD2;
                half3 tone:COLOR;
            };
            Screen vert(float4 v:POSITION, float3 n:NORMAL, half4 c:COLOR)
            {
                Screen o;
                o.world=TransformObjectToWorld(v.xyz);
                o.clip=TransformWorldToHClip(o.world);
                o.local=v.xyz;
                o.n=TransformObjectToWorldNormal(n);
                o.tone=SRGBToLinear(c.rgb);
                return o;
            }
            half4 frag(Screen f):SV_Target
            {
                float3 p=f.local;
                float3 relative=_WorldSpaceCameraPos-f.world;
                float distanceToEye=length(relative);
                float day=saturate(_LightLevel);
                float2 uv=float2(p.x+p.z,p.y+.373*p.z);
                half grain=noise2(uv*6.+.18*noise2(uv*11.));
                half3 c=f.tone;
                half3 light;
                if(_Glass>.5)
                {
                    // Roll small imperfections through each coloured pane.
                    float glint=pow(saturate(grain),6.);
                    float lit=.94+.65*grain+.28*day+.13*glint+.74*_Song;
                    // Give the votives and hanging candles independent wicks.
                    // Keep glass and organ stops steady between notes.
                    float votive=step(10.1,p.z)*step(p.z,11.4)*step(p.y,2.72)*step(abs(p.x),5.08);
                    float wreath=step(abs(p.x),1.48)*step(abs(p.y-7.46),.38)*step(2.,p.z)*step(p.z,13.2);
                    float phase=16.*p.x+9.*p.z;
                    lit+=(votive+wreath)*(.17*sin(9.*_Time.y+phase)+.12*sin(13.3*_Time.y-phase));
                    light=c*lit+half3(.11,.18,.23)*glint;
                }
                else
                {
                    half3 n=normalize(f.n);
                    float3 eye=relative/max(distanceToEye,.01);
                    float up=.62+.38*n.y;
                    float sidelamp=exp2(-.7*abs(4.5-abs(p.x))-.75*abs(3.14-p.y));
                    float altar=exp2(-.38*abs(p.z-10.8)-.65*abs(p.y-1.57)-.32*abs(p.x));
                    float organ=exp2(-.48*abs(p.z-14.65));
                    float pool=sidelamp*.92+altar+organ*(.34+.66*_Song);
                    float archLight=.09+.47*day+.36*exp2(-.5*abs(p.z));
                    half3 bounce=half3(.56,.76,1.)*archLight+half3(1.,.61,.29)*pool;
                    // Light refracted by the four pairs of tall, three-part windows.
                    // The patches follow the sun across the pews and aisle.
                    // Project to the inside face of the uphill lancets. At noon only sky
                    // fill travels sideways. The direct image lengthens toward evening.
                    float run=(5.75-sign(_SunVector.x)*p.x)/max(.015,abs(_SunVector.x));
                    float level=p.y+run*_SunVector.y;
                    float trans=smoothstep(1.69,1.91,level)*(1.-smoothstep(5.34,6.31,level));
                    float along=p.z+_SunVector.z*run;
                    float across=abs(p.x+_SunVector.x*1.72);
                    float pane=frac((along-2.24)/3.86+.5)-.5;
                    trans*=smoothstep(.64,1.63,along)*(1.-smoothstep(14.88,15.36,along));
                    float band=frac(5.586*pane+.5)-.5;
                    float edge=smoothstep(.035,.115,.317-abs(pane));
                    float poolShape=trans*edge*(1.-smoothstep(.17,.35,abs(band)));
                    half3 tint=lerp(half3(.15,.46,.98),half3(.99,.24,.18),step(.095,band));
                    tint=lerp(tint,half3(1.,.69,.19),step(.62,abs(sin(along+across))));
                    float beams=poolShape*day*day*(1.-.67*_Storm.x)*saturate(up)*(1.-smoothstep(1.6,4.,p.y));
                    float metal=saturate((c.r-c.b)*2.)*smoothstep(.11,.5,c.g);
                    float spec=pow(saturate(dot(n,normalize(eye+float3(.34,.7,-.2)))),22.);
                    light=(c*(bounce+.11)*up+metal*(c*.28+spec*.47))*(.9+.22*grain);
                    light+=tint*beams*(c+.27)*1.31;
                    float3 feet=f.world-_ExplorerFoot.xyz;
                    float contact=dot(feet.xz,feet.xz)+abs(feet.y);
                    light*=1.-.58*_ExplorerFoot.w*(1.-smoothstep(0.,.45,contact));
                }
                float haze=1.-exp(-max(0.,distanceToEye-19.)*(.0013+.0017*_Storm.x));
                return half4(lerp(light,unity_FogColor.rgb,haze),1);
            }
            ENDHLSL
        }
    }
}
