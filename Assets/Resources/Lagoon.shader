Shader "Kiteport/Lagoon"
{
    Properties { _BayDepth ("Seabed", 2D)="white" {} _BedScale ("Depth map scale", Float)=1 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-50" "RenderType"="Transparent" }
        ZWrite Off Blend SrcAlpha OneMinusSrcAlpha Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            bool dryVault(float3 p) { return abs(p.x-620.)<70. && p.z>493. && p.z<660. && p.y<16.; }
            #include "Weather.hlsl"
            TEXTURE2D(_BayDepth);
            SAMPLER(sampler_BayDepth);
            TEXTURE2D(_ContinentalDepth);
            SAMPLER(sampler_ContinentalDepth);
            float _ContinentalScale;
            float _BedScale;
            float4 _Daylight, _SunVector, _Swimmer;
            struct VS { float4 pos:SV_POSITION; float3 world:TEXCOORD0; };
            VS vert(float4 position:POSITION)
            {
                VS v;
                v.world=TransformObjectToWorld(position.xyz);
                v.pos=TransformWorldToHClip(v.world);
                return v;
            }
            half4 frag(VS v):SV_Target
            {
                float t=_Time.y;
                float3 ray=_WorldSpaceCameraPos-v.world;
                float dist=length(ray);
                float2 p=v.world.xz;
                if(dryVault(v.world))discard;
                float depth=max(0,SAMPLE_TEXTURE2D(_BayDepth,sampler_BayDepth,p*_BedScale+.5).r*5.-1.);
                float offshore=SAMPLE_TEXTURE2D(_ContinentalDepth,sampler_ContinentalDepth,p*_ContinentalScale+.5).r;
                depth=lerp(depth,max(0,offshore*9.-1.),smoothstep(181.,189.,max(abs(p.x),abs(p.y))));
                float ripple=noise2(p*float2(.62,2.35)+float2(.29,-.66)*t);
                float wave=noise2(p*.24+float2(-.06,.22)*t);
                float surface=wave*.38+ripple*.62;
                if(_WorldSpaceCameraPos.y<-.05 && !dryVault(_WorldSpaceCameraPos))
                {
                    float lit=saturate(-ray.y/dist);
                    half3 back=lerp(half3(.008,.11,.24),half3(.18,.91,.96),lit*lit);
                    return half4(back*(.65+surface*.64)*_Daylight.a,1);
                }
                float shoreLine=abs(sin(8.*depth+t*1.7-ripple*2.2));
                float foam=1.-smoothstep(.045,.16,depth+.21*(wave-.5));
                foam+=smoothstep(.93,1.,shoreLine)*saturate(1-depth*.91)*.72;
                half3 color=lerp(half3(.05,.93,.76),half3(.009,.40,.54),smoothstep(.1,2.1,depth));
                color=lerp(color,half3(.012,.22,.43),smoothstep(1.8,4.,depth)*.80);
                color+=half3(.03,.19,.18)*(surface-.40);
                float glint=smoothstep(.775,.87,surface)*(.6+.4*sin(p.x*2.4+t));
                float rim=pow(1.-saturate(ray.y/dist),5.);
                color=lerp(color,half3(.21,.68,.94),rim*.47);
                color+=half3(.98,1,1)*(foam+glint*1.9);
                float glitter=noise2(p*float2(2.1,6.7)+t*.77);
                color+=smoothstep(.85,.96,glitter)*(.21+.65*wave)*half3(.82,1,.96);
                float r=distance(p,_Swimmer.xy);
                float wake=sin(15.*r-7.*t+4.6*ripple+3.*wave);
                color+=half3(.28,.49,.42)*_Swimmer.z*smoothstep(.8,1.,wake)*(1.-smoothstep(.35,1.32+_Swimmer.w*.17,r));
                float3 normal=normalize(float3((surface-.49)*.235,1.,(glitter-.43)*.175));
                float shine=dot(reflect(-ray/dist,normal),_SunVector.xyz);
                color+=half3(1,.88,.53)*pow(saturate(shine),136)*1.37;
                color*= _Daylight.a;
                color=lerp(color,unity_FogColor.rgb,smoothstep(90.,1280.,dist));
                return half4(color,saturate(.48+depth*.24+rim*.10+foam+glint));
            }
            ENDHLSL
        }
    }
}
