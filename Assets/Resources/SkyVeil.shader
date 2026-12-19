Shader "Kiteport/SkyVeil"
{
    Properties { _Mode ("Mode", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Weather.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Mode;
            CBUFFER_END
            float _LightLevel;
            struct Vertex {
                float4 pos:SV_POSITION;
                float3 world:TEXCOORD0;
                float2 uv:TEXCOORD1;
                half4 tint:COLOR;
            };
            Vertex vert(float4 position:POSITION,float3 uv:NORMAL,half4 color:COLOR)
            {
                Vertex o;
                float3 p=TransformObjectToWorld(position.xyz);
                float t=_Time.y;
                if(_Mode<.5)
                {
                    p.x+=3.*sin(p.y*.36+t*.19);
                    p.z+=3.7*cos(p.y*.44+t*.14);
                }
                else if (_Mode>1.5 && _Mode<2.5)
                {
                    // Falling petals. Each triangle carries one phase so that
                    // the corners reset to canopy height at the same instant.
                    float f=frac(uv.z+t*.101);
                    p.y-=f*9.;
                    p.x+=2.64*f+sin(uv.z*69.+t*1.3);
                    p.z+=.7*sin(uv.z*112.+t);
                    color.a*=smoothstep(0.,.14,f)*(1.-smoothstep(.79,1.,f));
                }
                else if (_Mode>4.5)
                {
                    // Tail coordinates store a circular section and a station
                    // along the spine. Root remains attached to the pelvis.
                    float u=position.z;
                    float fan=uv.z;
                    float a=t*1.66+fan*2.-u*4.;
                    float flap=smoothstep(0.,.84,u);
                    float radial=.068+.132*sin(3.14*u);
                    float3 shape=float3(flap*(fan*1.58+.26*sin(a)),.78+u*(1.51-.69*abs(fan))+flap*.39*cos(a),-.66-1.85*u+.29*sin(5.7*u));
                    shape.xy+=position.xy*radial*(1.-smoothstep(.81,1.,u));
                    p=TransformObjectToWorld(shape);
                    color.a*=.82+.16*cos(18.*u-3.*t+fan);
                }
                else if (_Mode>3.5)
                {
                    float wave=uv.y*uv.y*sin(uv.x*3.+uv.y*6.-t*2.4+p.x);
                    p.xz+=wave*float2(.56,.38);
                }
                o.pos=TransformWorldToHClip(p);
                o.world=p;
                o.uv=uv.xy;
                o.tint=half4(SRGBToLinear(color.rgb),color.a);
                return o;
            }
            half4 frag(Vertex v):SV_Target
            {
                float t=_Time.y;
                float d=distance(_WorldSpaceCameraPos,v.world);
                float2 p=v.world.xz;
                float2 uv=v.uv;
                half4 tint=v.tint;
                if(_Mode<.5)
                {
                    float cloud=noise2((p+v.world.y*.46)*.017+t*.029);
                    float mist=noise2((p-v.world.y*.14)*.063-t*.035);
                    float rim=smoothstep(.18,1.,dot(uv,uv)+.34*(cloud-.52)+.13*(mist-.5));
                    tint.rgb*=.78+.17*cloud+.13*mist;
                    tint.a*=(1.-rim)*smoothstep(2.,15.,d);
                }
                else if(_Mode<1.5)
                {
                    float fall=noise2(float2(uv.x*8.,uv.y*11.+t*2.7));
                    float streak=noise2(float2(uv.x*27.,uv.y*9.+t*3.7));
                    tint.rgb=lerp(tint.rgb,half3(.85,1.,1.),smoothstep(.38,.85,.45*streak+.55*fall));
                    tint.a*=(1.-smoothstep(.71,1.,abs(uv.x)))*(1.-smoothstep(.76,1.,uv.y))*(.61+.4*fall);
                }
                else if(_Mode>4.5)
                {
                    tint.rgb*=1.4+2.1*(1.-_LightLevel);
                }
                else if(_Mode>3.5)
                {
                    float2 crestAt=(uv-float2(0.,.42))*float2(.5,2.);
                    float crest=abs(abs(crestAt.x)+abs(crestAt.y)-.31);
                    float gold=max(step(.86,abs(uv.x)),max(step(.939,uv.y),1.-smoothstep(.024,.032,crest)));
                    tint.rgb=lerp(tint.rgb,half3(1.,.72,.22),gold)*(.86+.14*cos(uv.x*6.+uv.y*3.-t));
                }
                else if(_Mode>2.5)
                {
                    float ripples=noise2(p*.42+float2(.11*t,.33*t));
                    float glitter=noise2(float2(p.x*3.,p.y*1.9)+ripples*2.-.3*t);
                    tint.rgb+=half3(.17,.56,.63)*(.27*ripples+smoothstep(.8,.9,glitter));
                    tint.a*=.86+.1*ripples;
                }
                tint.rgb=lerp(tint.rgb*(.17+.83*_LightLevel),unity_FogColor.rgb,1.-exp(-d*.00145));
                tint.a*=1.-smoothstep(810.,1380.,d);
                return tint;
            }
            ENDHLSL
        }
    }
}
