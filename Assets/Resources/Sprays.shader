Shader "Neral/Broken light"
{
    Properties { _Branches("Branch bake",2D)="white"{} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "Weather.hlsl"
        TEXTURE2D(_Branches); SAMPLER(sampler_Branches);
        float _LightLevel;
        float4 _Storm;
        struct Inp { float4 pos:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; half4 col:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
        struct Outp {float4 p:SV_POSITION;float3 world:TEXCOORD0;float2 uv:TEXCOORD1;half3 tint:COLOR;half3 n:TEXCOORD2;};
        Outp leaf(Inp i)
        {
            UNITY_SETUP_INSTANCE_ID(i);
            Outp o;
            float3 p=TransformObjectToWorld(i.pos.xyz);
            float t=_Time.y;
            float phase=dot(p.xz,float2(.37,.18));
            float wind=sin(phase-1.48*t)+.37*sin(p.z*.68+t*2.5)+.18*sin(6.9*t+p.y*3.+p.x);
            p.xz+=i.col.a*wind*float2(.15,.066)*(1.+_Storm.x*.54);
            p.y+=i.col.a*.033*sin(t*3.+phase);
            o.p=TransformWorldToHClip(p);
            o.n=TransformObjectToWorldNormal(i.n);
            o.world=p;o.uv=i.uv;o.tint=SRGBToLinear(i.col.rgb);
            return o;
        }
        half density(Outp i)
        {
            half4 s=SAMPLE_TEXTURE2D(_Branches,sampler_Branches,i.uv);
            float d=distance(i.world,_WorldSpaceCameraPos);
            clip(s.a-lerp(.43,.21,smoothstep(25.,170.,d)));
            return .37+1.43*s.g;
        }
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            AlphaToMask On
            HLSLPROGRAM
            #pragma vertex leaf
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Hillside.hlsl"
            half4 frag(Outp i):SV_Target
            {
                half grain=density(i);
                float3 toEye=_WorldSpaceCameraPos-i.world;
                float d=length(toEye);
                Light light=GetMainLight(TransformWorldToShadowCoord(i.world));
                half3 n=normalize(i.n);
                half back=pow(saturate(-dot(light.direction,toEye/max(.01,d))),5.);
                half scatter=saturate(dot(n,light.direction)*.61+.48);
                half s=light.shadowAttenuation;
                half3 lightLeaf=light.color*(.16+scatter)*(.08+.83*s);
                half3 sky=_LightLevel*lerp(half3(.16,.22,.29),half3(.35,.42,.48),n.y*.5+.5);
                half3 col=i.tint*grain*(sky+lightLeaf+half3(1.27,.91,.26)*(.16+back)*s*_LightLevel);
                col=GroveLight(i.world,col,d,_LightLevel,light.direction);
                half mist=1.-exp(-max(0.,d-17.)*(.0038+_Storm.x*.002));
                col=lerp(col,unity_FogColor.rgb, mist);
                return half4(col,1);
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0 ZWrite On
            HLSLPROGRAM
            #pragma multi_compile_instancing
            #pragma vertex shade
            #pragma fragment shadow
            float3 _LightDirection;
            Outp shade(Inp i){
                Outp o=leaf(i);
                o.p=ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(o.world,o.n,_LightDirection)));
                return o;
            }
            half4 shadow(Outp i):SV_Target { density(i);return 0; }
            ENDHLSL
        }
    }
}
