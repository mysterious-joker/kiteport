Shader "Kiteport/Hollow Ice"
{
    Properties { _Lake ("Deep water",Float)=0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-15" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Weather.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Lake;
            CBUFFER_END
            float _LightLevel;
            float3 _SunVector;
            float4 _Storm;
            struct Vary { float4 pos:SV_POSITION; float3 w:TEXCOORD0; half3 n:TEXCOORD1; float2 vapor:TEXCOORD2; half3 c:COLOR; };
            Vary vert(float4 v:POSITION,half3 normal:NORMAL,half4 color:COLOR)
            {
                Vary o;
                o.w=TransformObjectToWorld(v.xyz);
                o.vapor=normal.xy;
                if(_Lake<.5)
                {
                    float ripple=sin(1.86*_Time.y+o.w.x*.31+o.w.z*.116);
                    o.w.x+=.046*ripple*(.31+_Storm.x)*smoothstep(118.,129.,o.w.y);
                }
                if(_Lake>1.5 && _Lake<2.5)
                {
                    float phase=frac(_Time.y*.25+color.r);
                    float span=_Lake>2.1?.21:1.;
                    o.w.y+=2.13*phase*span;
                    o.w.x+=phase*.48*sin(phase*3.+color.r*14.)*span;
                    o.w+=mul((float3x3)UNITY_MATRIX_I_V,float3(normal.xy,0))*(.25+.48*phase)*span;
                    color.a=sin(phase*3.14159);
                    color.rgb=color.aaa;
                }
                o.pos=TransformWorldToHClip(o.w);
                o.n=TransformObjectToWorldNormal(normal);
                o.c=color.rgb;
                return o;
            }
            half4 frag(Vary i):SV_Target
            {
                if(_Lake>1.5 && _Lake<2.5)
                {
                    half fade=1.-smoothstep(.01,1.,dot(i.vapor,i.vapor));
                    return half4(.78,.96,1.,fade*.21*i.c.r);
                }
                float3 eye=normalize(_WorldSpaceCameraPos-i.w);
                float3 n=normalize(i.n);
                float2 axis=i.w.xz+i.w.y*float2(.19,.42);
                half mist=noise2(axis*.42);
                half lace=1.-smoothstep(.002,.027,abs(noise2(axis*.115+mist*.12)-.54));
                float3 ray=reflect(-eye,normalize(n+float3(mist-.5,0,.5-mist)*.05));
                half rim=pow(1.-saturate(abs(dot(eye,n))),3.);
                half glint=pow(saturate(dot(ray,_SunVector)),110.)*_LightLevel;
                half3 c;
                half alpha;
                if(_Lake>2.5)
                {
                    float2 p=(i.w.xz-float2(172,1470))/float2(4.95,3.6);
                    half waves=sin(32.*length(p+mist*.097)-_Time.y*2.);
                    half glow=pow(.5+.5*waves,6.);
                    c=lerp(half3(.004,.117,.24),half3(.049,.67,.59),length(p));
                    c+=mist*.11+glow*.115+half3(.25,.7,.81)*lace*.55;
                    alpha=.88;
                }
                else if(_Lake>.5)
                {
                    float2 p=(i.w.xz-float2(286,1468))/float2(60,52);
                    half bank=smoothstep(.64,1.04,length(p)+.14*mist);
                    half clear=1.-smoothstep(.1,.55,length(p-float2(.31,-.28)));
                    float2 tile=ray.xz*137.;
                    float star=step(.988,hash(floor(tile)))*(1.-smoothstep(.035,.19,length(frac(tile)-.5)));
                    float arc=sin(8.*ray.x+.13*_Time.y+mist*.38)*.17+ray.z;
                    half silk=exp(-16.*abs(arc-.18));
                    c=half3(.019,.061,.142)+silk*half3(.041,.27,.32)*(1.-.52*_LightLevel);
                    c+=half3(.035,.077,.16)*rim+star+glint*.73;
                    c=lerp(c,half3(.57,.85,.94)*_LightLevel,bank);
                    half fret=1.-smoothstep(.003,.018,abs(noise2(axis*.052+mist*.18)-.42));
                    c+=lace*.21*mist+fret*.086;

                    alpha=saturate(.95+.04*bank-.34*clear);
                    // Feather the snow at the edge of the deck while
                    // keeping the western channel covered on both banks.
                    float shoulder=abs(p.x);
                    if(p.x<-.74 && abs(p.y)<.59)shoulder=abs((i.w.x-286.)/98.);
                    alpha*=1.-smoothstep(.83,.965,max(shoulder,abs(p.y))+.041*mist);
                    if(eye.y<0.)
                    {
                        c=half3(.015,.082,.235)+half3(.019,.26,.41)*mist;
                        c+=half3(.19,.68,.77)*lace*(.15+mist);
                        alpha=.92;
                    }
                }
                else
                {
                    half vein=pow(.5+.5*cos(i.w.y*1.45+mist*2.-_Time.y*(1.85+_Storm.x)),5.);
                    c=i.c*i.c*(.47+.34*_LightLevel+.59*rim);
                    c+=half3(.96,.74,.32)*vein*.48+rim*.36+lace*.19+glint;
                    alpha=saturate(.49+.37*rim+.17*vein+.1*mist);
                }
                half haze=1.-exp(-.0023*max(distance(i.w,_WorldSpaceCameraPos)-32.,0.));
                return half4(lerp(c,unity_FogColor.rgb,haze),alpha);
            }
            ENDHLSL
        }
    }
}
