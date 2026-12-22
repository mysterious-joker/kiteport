Shader "Neral/OrchardFalls"
{
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-20" "RenderType"="Transparent"}
        ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Weather.hlsl"
            float _LightLevel;
            struct V {float4 pos:SV_POSITION;float3 uv:TEXCOORD0;half3 tone:COLOR;float3 world:TEXCOORD1;};
            V vert(float4 p:POSITION,float3 uv:TEXCOORD0,half4 tone:COLOR)
            {
                V o;
                o.world=TransformObjectToWorld(p.xyz);
                o.pos=TransformWorldToHClip(o.world);
                o.uv=uv;o.tone=SRGBToLinear(tone.rgb);return o;
            }
            half4 frag(V i):SV_Target
            {
                float t=_Time.y;
                float2 uv=i.uv.xy;
                float edge=saturate(4.*uv.x*(1.-uv.x));
                half3 color=i.tone;
                float opacity=0;
                if(i.uv.z>4.5)
                {
                    // Long atmospheric veils sit behind the falls. Dissolve
                    // them before the player or camera intersects the plane.
                    float farMist=smoothstep(5.,19.,distance(_WorldSpaceCameraPos,i.world));
                    float wisps=noise2(uv*float2(4.,3.)+float2(.15,-.13)*t+i.world.xz*.095);
                    float shoulder=smoothstep(.0,.42,uv.y)*(1.-smoothstep(.28,1.,uv.y));
                    opacity=.39*edge*edge*wisps*shoulder*farMist;
                }
                else if(i.uv.z<1.5)
                {
                    float n=noise2(float2(11.*uv.x+i.world.z,.45*i.world.y+3.8*t));
                    float g=noise2(float2(i.world.z*5.+uv.x*51.,i.world.y*1.1+t*9.));
                    color=lerp(color,half3(.89,1.,1.),.74*n);
                    opacity=smoothstep(0.,.68,edge)*(.10+.60*g+.16*n);
                }
                else if(i.uv.z<2.5)
                {
                    float noise=noise2(uv*float2(6.,4.)-float2(.42,1.3)*t+i.world.xz*.16);
                    opacity=.55*edge*noise*(1.-smoothstep(.26,1.,uv.y))*smoothstep(0.,.43,uv.y);
                }
                else
                {
                    float n=noise2(i.world.xz*float2(2.,6.)+t*float2(1.7,-1.7));
                    color=lerp(color,half3(.81,.95,.86),n*n*n*n);
                    opacity=.84;
                    if(i.uv.z>3.5){
                        float2 p=i.world.xz;
                        float2 wave=p+float2(t*.71,sin(.52*p.x)*.24);
                        float glint=noise2(wave*float2(1.4,6.9))+noise2(wave*float2(5.9,1.9)-t*.21);
                        float flood=noise2(p*.25+sin(glint)*.28);
                        float fres=pow(1.-abs(normalize(_WorldSpaceCameraPos-i.world).y),3.);
                        float glitter=smoothstep(1.52,1.79,glint);
                        color=lerp(half3(.016,.073,.056),half3(.13,.45,.39),flood);
                        color+=fres*half3(.43,.63,.8)*smoothstep(.34,.76,flood);
                        color+=glitter*half3(.94,.88,.56);
                        // Inside the shallows the stream bed shows through.
                        float margin=smoothstep(0.,.32,edge);
                        opacity=(.63+fres*.23+glitter*.14)*margin;
                    }
                }
                return half4(color*(.29+.74*_LightLevel),opacity);
            }
            ENDHLSL
        }
    }
}
