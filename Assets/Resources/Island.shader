Shader "Kiteport/Island"
{
    Properties { _Tint ("Tint",Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        struct Input { float4 pos:POSITION; float3 n:NORMAL; half4 col:COLOR; };
        CBUFFER_START(UnityPerMaterial)
        half4 _Tint;
        CBUFFER_END
        float3 bend(Input v)
        {
            float3 p=TransformObjectToWorld(v.pos.xyz);
            float breeze=sin(p.x*.64+p.z*.42+_Time.y*1.9)+.48*sin(p.z*1.54-_Time.y*2.7);
            p.xz+=v.col.a*breeze*float2(.11,.06);
            return p;
        }
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float _LightLevel;
            float4 _ExplorerFoot;
            #include "Weather.hlsl"
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct Vertex { float4 pos:SV_POSITION; float3 world:TEXCOORD0; half3 normal:TEXCOORD1; half3 paint:COLOR; };
            Vertex vert(Input i)
            {
                Vertex o;
                o.world=bend(i);
                o.pos=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(i.n);
                o.paint=SRGBToLinear(i.col.rgb)*_Tint.rgb;
                return o;
            }
            half4 frag(Vertex i):SV_Target
            {
                float dist=distance(_WorldSpaceCameraPos,i.world);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
                half3 n=normalize(i.normal);
                half lambert=saturate(dot(n,sun.direction)*.86+.14);
                half3 ambient=lerp(half3(.20,.155,.18),half3(.47,.62,.87),n.y*.5+.5);
                half3 lit=i.paint*(ambient*_LightLevel+sun.color*(.76*lambert*sun.shadowAttenuation));
                half edge=1-saturate(dot(n,normalize(_WorldSpaceCameraPos-i.world)));
                lit+=i.paint*.105*edge*edge;
                float2 grainUV=i.world.xz+i.world.y*float2(.39,.73);
                float mottled=noise2(grainUV*1.54)*.75+noise2(grainUV*8.)*.25;
                lit*=.875+.25*mottled;
                float3 contact=i.world-_ExplorerFoot.xyz;
                float blob=dot(contact.xz*float2(1.3,1),contact.xz*float2(1.3,1))+abs(contact.y)*.39;
                lit*=1-.52*_ExplorerFoot.w*(1-smoothstep(0,.39,blob));
                if(i.world.y<125)
                {
                    float glow=saturate((i.paint.r-i.paint.b*1.6)*2.1)*saturate(i.paint.g*2.1);
                    lit+=glow*i.paint*(1-_LightLevel)*.63;
                    float sunlit=saturate(dot(sun.direction,normalize(i.world-_WorldSpaceCameraPos)));
                    lit+=half3(.37,.23,.09)*sunlit*sunlit*edge*edge*_LightLevel;
                }
                float fog=1-exp(-max(0,dist-18)*.0031);
                lit=lerp(lit,unity_FogColor.rgb,saturate(fog));
                return half4(lit,1);
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ColorMask 0
            HLSLPROGRAM
            #pragma vertex caster
            #pragma fragment opaque
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 caster(Input i):SV_POSITION
            {
                float3 p=ApplyShadowBias(bend(i),TransformObjectToWorldNormal(i.n),_LightDirection);
                return ApplyShadowClamping(TransformWorldToHClip(p));
            }
            half4 opaque():SV_Target { return 0; }
            ENDHLSL
        }
    }
}
