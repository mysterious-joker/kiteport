Shader "Kiteport/Starling"
{
    Properties { _Wet ("Wet road", Float) = -1 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-15" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Weather.hlsl"
            float _Wet;
            float4 _SunVector, _Daylight;
            float _LightLevel;
            struct Input { half4 colour:COLOR; float4 position:POSITION; float3 normal:NORMAL; };
            struct Vertex { half3 shade:TEXCOORD2; float4 pos:SV_POSITION; float3 normal:TEXCOORD0; float3 world:TEXCOORD1; };
            Vertex vert(Input v)
            {
                Vertex o; o.shade=v.colour.rgb;
                o.world=TransformObjectToWorld(v.position.xyz);
                o.pos=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(v.normal);
                return o;
            }
            half4 frag(Vertex v):SV_Target
            {
                if(_Wet< -2.5)
                {
                    half dusk=1.-smoothstep(.34,.89,_LightLevel);
                    return half4(v.shade*v.shade,.205*v.shade.r*dusk*(1.-smoothstep(38.,118.,distance(v.world,_WorldSpaceCameraPos))));
                }
                if(_Wet< -1.5)return half4(.005,.003,.006,v.shade.r*.63);
                float3 d=v.world-_WorldSpaceCameraPos;
                float3 ray=normalize(d);
                float3 r=reflect(ray,v.normal);
                float rim=1.-abs(dot(ray,v.normal));
                float3 sky=lerp(unity_FogColor.rgb,_Daylight.rgb,saturate(r.y*2.));
                float pin=pow(saturate(dot(r,_SunVector.xyz)),180.);
                float dusk=pow(saturate(1.-abs(_SunVector.y)*2.),2.);
                sky+=float3(1,.41,.14)*(.29*dusk+2.4*pin)*_LightLevel;
                if(_Wet<0.)
                {
                    float sheen=smoothstep(.48,.66,noise2(r.xz*8.+_Time.y*.01));
                    return half4(lerp(sky,half3(.52,.82,.95)*_LightLevel,.29*sheen),(.08+.36*rim*rim)*(1.-smoothstep(55.,128.,length(d))));
                }
                float water=noise2(v.world.xz*float2(8.,4.)-float2(0.,_Time.y*1.82));
                float grain=noise2(v.world.xz*float2(2.,.45));
                float pattern=smoothstep(.35,.84,grain*.73+water*.47);
                return half4(lerp(half3(.017,.03,.043),sky,rim*rim*pattern),_Wet*(.23+.37*pattern)*(1.-smoothstep(58.,112.,length(d))));
            }
            ENDHLSL
        }
    }
}
