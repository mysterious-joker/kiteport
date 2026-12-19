Shader "Kiteport/AmberTide"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+1" }
        Pass
        {
            ZWrite Off Cull Off Blend SrcAlpha One
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Weather.hlsl"
            float _Cracking;
            struct Interpolant { float4 p:SV_POSITION; float3 localPos:TEXCOORD0; float3 eye:TEXCOORD1; float3 n:TEXCOORD2; half bead:TEXCOORD3; };
            Interpolant vert(float4 p:POSITION,float3 n:NORMAL,float4 c:COLOR)
            {
                Interpolant o;
                o.localPos=p.xyz;
                o.n=TransformObjectToWorldNormal(n);
                o.bead=step(c.a,.7);
                float3 world=TransformObjectToWorld(p.xyz);
                o.p=TransformWorldToHClip(world);
                o.eye=_WorldSpaceCameraPos-world;
                return o;
            }
            half4 frag(Interpolant i):SV_Target
            {
                float t=_Time.y;
                float3 n=normalize(i.n);
                float3 e=normalize(i.eye);
                float grazing=abs(dot(n,e));
                float2 q=i.localPos.xy+.22*i.localPos.z;
                float facet=noise2(18.*q);
                float tide=noise2(2.*q+.16*facet+.14*t);
                float light=.5+.5*sin(tide*52.+noise2(11.*q+tide)*3.+.45*t);
                float filament=pow(light,7.)*smoothstep(.15,.94,1.-grazing);
                float rim=pow(saturate(1.-grazing),2.3);
                float glare=pow(saturate(dot(reflect(-e,n),normalize(float3(-.42,.45,-.91)))),94.);
                float seam=abs(noise2(q*5.+facet*.23)-.5);
                float fissure=(1.-smoothstep(.005,.018,seam))*smoothstep(0.,.4,_Cracking-tide*.49);
                float3 tint=lerp(float3(1.,.31,.04),float3(1.,.9,.63),saturate(glare+fissure+.5*rim));
                float strength=.015+(.11+.36*tide)*rim+.23*filament+.61*glare+fissure;
                return half4(tint,lerp(strength,.63*grazing,i.bead));
            }
            ENDHLSL
        }
    }
}
