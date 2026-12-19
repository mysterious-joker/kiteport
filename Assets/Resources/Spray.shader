Shader "Kiteport/Spray"
{
    Properties { _Mode ("Spray type",Float)=0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        ZWrite Off Blend SrcAlpha OneMinusSrcAlpha Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Weather.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Mode;
            CBUFFER_END
            float4 _Storm,_RoofMin[12],_RoofMax[12];
            float _RoofCount;
            float _LightLevel;
            struct Vertex { float4 pos:SV_POSITION; float3 world:TEXCOORD0; float fade:TEXCOORD1; };
            Vertex vert(float4 position:POSITION, float3 normal:NORMAL)
            {
                Vertex o;
                float3 p=TransformObjectToWorld(position.xyz);
                float time=_Time.y;
                o.fade=1;
                if(_Mode>1.5)
                {
                    float3 delta=normal;
                    float snow=_Storm.y;
                    float phase=position.x*5.8+position.z*.72;
                    float3 at=p-_WorldSpaceCameraPos;
                    at+=float3(time*.67,-time*lerp(15.,2.6,snow),sin(phase+time)*.72);
                    at=frac(at/28+.5)*28-14;
                    o.fade=(1-smoothstep(10.,14.,length(at)))*smoothstep(.5,2.,length(at))*_Storm.x;
                    float3 center=at+_WorldSpaceCameraPos;
                    for(int k=0;k<(int)_RoofCount;k++)
                        if(all(center>=_RoofMin[k].xyz)&&all(center<=_RoofMax[k].xyz))o.fade=0;
                    delta.y*=lerp(.39,.045,snow);
                    delta.x*=lerp(.007,.035,snow);
                    p=at+_WorldSpaceCameraPos+mul((float3x3)UNITY_MATRIX_I_V,delta);
                }
                if(_Mode<.5)p.x+=.066*sin(p.y*2+time*6);
                o.pos=TransformWorldToHClip(p);
                o.world=p; return o;
            }
            half4 frag(Vertex v):SV_Target
            {
                float3 p=v.world;
                float t=_Time.y;
                if(_Mode>1.5)return half4(.92,.97,1.,v.fade*(.4+.43*_Storm.y)*_LightLevel);
                float fuzz=noise2(p.xy*2+p.z*.47+t*.63);
                if(_Mode>.5)return half4(.78,.99,1,.105*fuzz*_LightLevel);
                float speed=p.y*.62+t*4.1;
                float ribbon=noise2(float2(p.x*7.+p.z*.42,speed))*.75+.25*fuzz;
                float silk=smoothstep(.22,.7,ribbon);
                float foam=(1.-smoothstep(.1,2.,p.y))*.68;
                return half4(lerp(half3(.15,.67,.83),half3(.94,1,1),saturate(silk+foam))*_LightLevel,.51+.37*silk);
            }
            ENDHLSL
        }
    }
}
