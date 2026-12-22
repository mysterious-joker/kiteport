Shader "Kiteport/BaySky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        ZWrite Off Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            bool dryVault(float3 p) { return abs(p.x-620.)<70. && p.z>493. && p.z<660. && p.y<16.; }
            #include "Weather.hlsl"
            float4 _Daylight;
            float4 _SunVector, _Storm, _Afterfall;
            struct VS { float4 pos:SV_POSITION; float3 ray:TEXCOORD0; };
            VS vert(float4 p:POSITION)
            {
                VS v;
                v.pos=TransformObjectToHClip(p.xyz);
                v.ray=p.xyz; return v;
            }
            half4 frag(VS v):SV_Target
            {
                float3 d=normalize(v.ray);
                if(_WorldSpaceCameraPos.y<-.05 && !dryVault(_WorldSpaceCameraPos))return half4(.006,.13,.24,1);
                float sun=saturate(dot(d,_SunVector.xyz));
                float h=max(d.y,0);
                half3 sky=lerp(unity_FogColor.rgb,_Daylight.rgb,1-exp(-h*4.4));
                sky+=half3(1,.78,.43)*(pow(sun,24)*.38+smoothstep(.9991,.9996,sun)*2);
                // Layered cumulus banks, warm sunlit rims and drifting wisps.
                float2 p=d.xz/(h+.23)*1.78+float2(_Time.y*.006,0);
                float grain=noise2(p*8.2)*.060+noise2(p*19.)*.027;
                float base=noise2(p)*.56+noise2(p*2.08)*.245+noise2(p*4.28)*.115+grain;
                float optical=0;
                [unroll] for(int i=0;i<4;i++)
                {
                    float2 q=p*(.94+.034*i)+_WorldSpaceCameraPos.xz*.00032+i*.027;
                    float layer=base*.49+noise2(q)*.32+noise2(q*3.6)*.19-.012*abs(i-1.5);
                    optical+=smoothstep(.47,.60,layer+_Storm.x*.16);
                }
                float shape=(1.-exp(-optical*1.1))*smoothstep(.01,.11,h);
                float top=noise2(p-float2(.15,.16))*.56+noise2(p*2.08-.33)*.245
                        +noise2(p*4.28-.6)*.115+grain;
                float bright=saturate(.58+(base-top)*4.+.27*smoothstep(.2,.6,h));
                half3 clouds=lerp(half3(.45,.64,.9),half3(1,.97,.89),bright);
                clouds=lerp(clouds,half3(1.,.91,.76),.38*(1.-smoothstep(.56,.593,base)));
                clouds*=1.-.39*_Storm.x;
                // Air above the summit. Keep a cool, clear window between
                // physical banks and the central golden roof, even at dusk.
                float altitude=smoothstep(95.,209.,_WorldSpaceCameraPos.y);
                float reach=1.-smoothstep(400.,674.,distance(_WorldSpaceCameraPos.xz,float2(1080.,-1160.)));
                shape*=1.-.978*altitude*reach;
                sky=lerp(sky,sky*half3(.82,.86,.96)+half3(.032,.026,.045),altitude*reach);
                float star=step(.997,hash(floor(d.xz/(h+.16)*298.)))*smoothstep(.09,.45,h);
                sky+=star*(1.-_Daylight.a)*.9;
                // One brief return over the sea. A second, fainter streak
                // takes the opposite course after the binding is whole.
                if(_Afterfall.w>0.)
                {
                    float3 a=float3(_Afterfall.y,0.,_Afterfall.z);
                    float3 tangent=float3(-a.z,0.,a.x);
                    float2 arc=float2(dot(d,tangent),d.y);
                    float age=_Afterfall.x;
                    float dist=age*1.27-.64-arc.x;
                    float y=abs(arc.y-.48+.42*arc.x);
                    float glow=exp(-y*440.)*exp(-4.6*abs(dist))*smoothstep(-.008,.005,dist);
                    float echo=abs(age*1.27-.64+arc.x);
                    if(_Afterfall.w>1.)glow+=.68*exp(-echo*12.-abs(arc.y-.48-.42*arc.x)*350.);
                    sky+=half3(.84,.94,1.43)*glow*step(0.,dot(d,a))*sin(age*3.141593);
                }
                return half4(lerp(sky,clouds*_Daylight.a*(_Daylight.a*.7+.3),shape),1);
            }
            ENDHLSL
        }
    }
}
