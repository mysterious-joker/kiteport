Shader "Neral/StriatedCliff"
{
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
        Pass
        {
            Tags {"LightMode"="UniversalForward"}
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Weather.hlsl"
            #include "Hillside.hlsl"
            TEXTURE2D_ARRAY(_AureliaMaps); SAMPLER(sampler_AureliaMaps);
            float _LightLevel;
            struct Ridge {float4 clip:SV_POSITION; float3 p:TEXCOORD0; half3 n:TEXCOORD1; half3 c:COLOR;};
            Ridge vert(float3 pos:POSITION,float3 norm:NORMAL,half3 color:COLOR)
            {
                Ridge o;
                o.p=TransformObjectToWorld(pos);o.n=TransformObjectToWorldNormal(norm);
                o.clip=TransformWorldToHClip(o.p);o.c=SRGBToLinear(color);return o;
            }
            half4 frag(Ridge i):SV_Target
            {
                float3 p=i.p;
                float d=distance(p,_WorldSpaceCameraPos);
                half3 n=SafeNormalize(i.n);
                half3 w=n*n;w*=w;w/=max(.001,w.x+w.y+w.z);
                float3 r=p*.74;
                half4 x=SAMPLE_TEXTURE2D_ARRAY(_AureliaMaps,sampler_AureliaMaps,r.zy,0);
                half4 y=SAMPLE_TEXTURE2D_ARRAY(_AureliaMaps,sampler_AureliaMaps,r.xz,0);
                half4 z=SAMPLE_TEXTURE2D_ARRAY(_AureliaMaps,sampler_AureliaMaps,r.xy,0);
                half4 grain=w.x*x+w.y*y+w.z*z;
                float2 uv=(p.xz+p.y*float2(.61,.47));
                float seams=noise2(uv*.57)+.29*noise2(uv*2.13);
                float lay=p.y*.73-p.x*.164+seams*.44;
                half crack=1.-smoothstep(.016,.092,abs(frac(lay)-.5));
                half flecks=noise2(uv*5.8);
                half3 base=lerp(i.c,half3(.44,.395,.32),.27*smoothstep(.4,.82,seams));
                base*=.29+.74*seams+.89*(grain.b-.49)+.36*flecks;
                base*=1.-.47*crack;
                half moss=smoothstep(.69,1.19,.56*seams+.53*flecks+.58*n.y);
                base=lerp(base,half3(.079,.191,.075)*(.46+flecks),moss);
                half3 bump=half3((y.r-.5)*w.y+(z.r-.5)*w.z,(x.g-.5)*w.x+(z.g-.5)*w.z,(x.r-.5)*w.x+(y.g-.5)*w.y);
                n=SafeNormalize(n+bump*1.37);
                Light sun=GetMainLight(TransformWorldToShadowCoord(p));
                half3 sky=lerp(half3(.19,.26,.39),half3(.61,.73,.94),.5+.5*n.y);
                half3 c=base*(sky*(.12+.88*_LightLevel)+sun.color*saturate(dot(n,sun.direction))*sun.shadowAttenuation);
                c=GroveLight(p,c,d,_LightLevel,sun.direction);
                return half4(lerp(c,unity_FogColor.rgb,1.-exp(-max(0.,d-20.)*.00161)),1);
            }
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="ShadowCaster"}
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex caster
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 caster(float3 pos:POSITION,float3 n:NORMAL):SV_POSITION
            {
                float3 p=ApplyShadowBias(TransformObjectToWorld(pos),TransformObjectToWorldNormal(n),_LightDirection);
                return ApplyShadowClamping(TransformWorldToHClip(p));
            }
            half4 frag():SV_Target {return 0;}
            ENDHLSL
        }
    }
}
