Shader "Neral/CrownLight"
{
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
            float _LightLevel;
            float4 _Storm, _ExplorerFoot, _SunVector;
            struct Varyings
            {
                float4 clip:SV_POSITION;
                float3 local:TEXCOORD0;
                float3 world:TEXCOORD1;
                half3 normal:TEXCOORD2;
                half3 color:COLOR;
            };
            Varyings vert(float4 v:POSITION,float3 n:NORMAL,half4 color:COLOR)
            {
                Varyings o;
                o.local=v.xyz;
                o.world=TransformObjectToWorld(v.xyz);
                o.clip=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(n);
                o.color=SRGBToLinear(color.rgb);
                return o;
            }
            half4 frag(Varyings i):SV_Target
            {
                float3 p=i.local;
                half3 n=normalize(i.normal);
                half3 c=i.color;
                float day=saturate(_LightLevel);
                float3 eye=_WorldSpaceCameraPos-i.world;
                float d=length(eye);
                float3 view=eye/max(.001,d);
                float2 grainUV=float2(p.x+p.z*.71,p.y+p.z*.24);
                float grain=noise2(grainUV*float2(14,2)+.46*noise2(grainUV*2));
                float gilding=smoothstep(.24,.52,c.g)*smoothstep(.15,.55,c.r-c.b);
                float chandelier=min(abs(p.z-4.936),abs(p.z-10.897));
                float flame=exp2(-.58*chandelier-.64*abs(p.y-6.25)-.38*abs(p.x));
                float lamp=exp2(-.66*abs(abs(p.x)-4.65)-.5*abs(p.y-2.9));
                float dais=exp2(-.31*abs(p.z-16)-.36*abs(p.y-2.6));
                float door=exp2(-.42*abs(p.z)-.31*abs(p.x));
                float hall=1-smoothstep(17.6,18.2,p.z);
                float lights=(flame*1.54+lamp*.84+dais*.56)*hall;
                float3 cool=half3(.6,.79,1.)*(.24+.43*day+.49*door*day);
                float3 candle=half3(1.,.64,.32)*(.22+lights);
                float3 light=lerp(half3(.68,.77,.91),cool+candle,hall);
                float3 diffuse=c*light*(.8+.24*n.y)*(.91+.21*grain);
                float spec=pow(saturate(dot(n,normalize(view+float3(-.31,.76,-.33)))),24.);
                diffuse+=gilding*(c*.36+spec*.58);
                // The two hanging candle rings and the rim lamps.
                float wick=step(6.17,p.y)*step(p.y,6.64)*step(chandelier,1.83)*step(abs(p.x),1.91);
                float lateral=step(2.64,p.y)*step(p.y,3.23)*step(abs(abs(p.x)-4.65),.23);
                float flicker=.97+.052*sin(7.*_Time.y+17.*p.x+11.*p.z);
                diffuse+=c*(wick+lateral)*flicker*smoothstep(.43,.67,c.g)*hall;

                // Pane shadows drift over the marble. Reflections on either
                // side of the carpet stay anchored to the candle positions.
                if(p.y<.081 && p.z<17.8)
                {
                    float row=frac((p.z+_SunVector.z*1.81+.16*p.x)/6.4)-.5;
                    float pane=(1.-smoothstep(.166,.246,abs(row)))*smoothstep(.006,.03,abs(abs(row)-.078));
                    float glint=smoothstep(3.7,8.6,abs(p.x+_SunVector.x*1.6))*pane;
                    diffuse+=day*day*(1.-.7*_Storm.x)*glint*(c+.18)*half3(.55,.53,.42);
                    float3 reflected=p+view*(6.13/max(.03,view.y));
                    float ring=abs(length(reflected.xz-float2(0,4.936))-1.21);
                    ring=min(ring,abs(length(reflected.xz-float2(0,10.897))-1.71));
                    diffuse+=half3(.18,.11,.05)*exp2(-ring*2.5)*smoothstep(2.6,3.2,abs(p.x));
                }
                float aerial=smoothstep(5.,21.,d)*hall;
                diffuse=lerp(diffuse,half3(.21,.255,.34)*(.45+.55*day),.23*aerial);
                float3 foot=i.world-_ExplorerFoot.xyz;
                diffuse*=1.-.54*_ExplorerFoot.w*(1.-smoothstep(0.,.45,dot(foot.xz,foot.xz)+abs(foot.y)));
                float haze=1.-exp(-max(0.,d-22.)*(.0013+.0017*_Storm.x));
                return half4(lerp(diffuse,unity_FogColor.rgb,haze),1.);
            }
            ENDHLSL
        }
    }
}
