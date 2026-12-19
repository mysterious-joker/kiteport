Shader "Kiteport/Meridian"
{
    Properties
    {
        _Kind ("Neon, signal or glass", Float)=0
        _Power ("Grid power", Float)=1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Weather.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Kind;
            float _Power;
            CBUFFER_END
            float4 _SunVector, _Daylight;
            float _LightLevel;
            struct Input { float4 position:POSITION; float3 normal:NORMAL; float4 colour:COLOR; };
            struct Vertex { float4 pos:SV_POSITION; float3 normal:TEXCOORD0; float3 world:TEXCOORD1; half3 tint:COLOR; };
            Vertex vert(Input v)
            {
                Vertex o;
                o.world=TransformObjectToWorld(v.position.xyz);
                o.pos=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(v.normal);
                o.tint=SRGBToLinear(v.colour.rgb);
                return o;
            }
            half4 frag(Vertex v):SV_Target
            {
                float3 dir=v.world-_WorldSpaceCameraPos;
                float dist=length(dir);
                float3 n=normalize(v.normal);
                float night=1.-smoothstep(.34,1.,_LightLevel);
                half3 c;
                if(_Kind>1.5)
                {
                    float3 r=reflect(dir/max(dist,.001),n);
                    float h=saturate(r.y*2.);
                    float cloud=noise2(r.xz*5.+_Time.y*.006);
                    float sun=pow(saturate(dot(r,_SunVector.xyz)),160.);
                    half3 sky=lerp(unity_FogColor.rgb,_Daylight.rgb,h);
                    float light=smoothstep(.44,.83,cloud);
                    sky=lerp(sky,half3(.89,.81,.69)*_LightLevel,.48*light);
                    float rim=1.-saturate(abs(dot(dir/max(.01,dist),n)));
                    c=lerp(v.tint*_LightLevel,sky,.2+.32*rim+.18*h);
                    c+=sun*half3(1.,.71,.34)*2.6*_LightLevel;
                }
                else if(_Kind>.5)c=v.tint*1.65;
                else
                {
                    float lit=lerp(.74,1.75,night)*_Power;
                    c=v.tint*(lit+.08*_LightLevel);
                }
                float fog=1.-exp(-max(dist-36.,0.)*.00117);
                return half4(lerp(c,unity_FogColor.rgb,saturate(fog)),1);
            }
            ENDHLSL
        }
    }
}
