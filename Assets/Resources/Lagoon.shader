Shader "Kiteport/Lagoon"
{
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Weather.hlsl"
            float4 _Daylight, _SunVector;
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
                float2 uv=GetNormalizedScreenSpaceUV(v.pos);
                float bed=LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);
                float3 ray=_WorldSpaceCameraPos-v.world;
                float dist=length(ray);
                float depth=max(0,bed-1.0/v.pos.w)*saturate(ray.y/dist+.15);
                float2 p=v.world.xz;
                float ripple=noise2(p*float2(.62,2.35)+float2(.29,-.66)*t);
                float wave=noise2(p*.24+float2(-.06,.22)*t);
                float surface=wave*.38+ripple*.62;
                float shoreLine=abs(sin(11.*depth+t*1.7-ripple*3.8));
                float foam=1.-smoothstep(.025,.12,depth+.17*(wave-.5));
                foam+=smoothstep(.93,1.,shoreLine)*saturate(1-depth*1.65)*.55;
                half3 color=lerp(half3(.045,.84,.70),half3(.006,.33,.48),saturate(depth*.38));
                color=lerp(color,half3(.024,.27,.47),saturate(dist*.018));
                color+=half3(.03,.15,.18)*(surface-.32);
                float glint=smoothstep(.735,.83,surface)*(.6+.4*sin(p.x*2.4+t));
                float rim=pow(1.-saturate(ray.y/dist),5.);
                color=lerp(color,half3(.27,.69,.91),rim*.50);
                color+=half3(.98,1,1)*(foam+glint*1.9);
                color*= _Daylight.a;
                color=lerp(color,unity_FogColor.rgb,smoothstep(50.,320.,dist));
                return half4(color,saturate(.44+depth*.29+rim*.15+foam+glint));
            }
            ENDHLSL
        }
    }
}
