Shader "Neral/WeirFront"
{
    Properties { _Lift("Crest",Float)=0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Weather.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Lift;
            CBUFFER_END
            float _LightLevel;
            struct V {float4 h:SV_POSITION; float3 uv:TEXCOORD0;float3 p:TEXCOORD1;};
            V vert(float3 pos:POSITION,float3 coord:NORMAL){
                V o;
                o.uv=coord;
                float3 p=TransformObjectToWorld(pos);
                if(coord.z>.5){
                    p.y+=coord.y*(6*sin(pos.x*.12+_Time.y*.81)+3*sin(pos.x*.34-_Time.y));
                    p.z+=9*cos(pos.x*.047+_Time.y*.51);
                }
                o.p=p;o.h=TransformWorldToHClip(p);return o;
            }
            half4 frag(V i):SV_Target{
                float t=_Time.y;
                float d=distance(_WorldSpaceCameraPos,i.p);
                if(i.uv.z<.5){
                    float alpha=smoothstep(40,64,d)*(1-smoothstep(288,420,d));
                    clip(alpha-.001);
                    half3 c=lerp(half3(.064,.046,.106),half3(.61,.38,.19),smoothstep(249,261,i.p.y));
                    return half4(c*(.46+.64*_LightLevel),alpha);
                }
                float2 q=float2(i.p.x*.049,i.uv.y*6.-t*.69);
                float foam=noise2(q)+noise2(q*3.5)*.42+noise2(q*23)*.19;
                float edge=i.uv.y+foam*.08;
                half spray=noise2(q*24.+float2(.35*t,-t));
                half seam=1.-smoothstep(.012,.055,abs(edge-.928));
                half ripple=1.-smoothstep(.02,.08,abs(edge-.803-.086*foam));
                float w=smoothstep(.13,.69,i.uv.y)*(1-smoothstep(.93,1.02,edge));
                w*=(1-smoothstep(.4,.99,abs(i.uv.x)))*_Lift;
                half3 c=lerp(half3(.005,.126,.181),half3(.17,.68,.67),smoothstep(.45,1.22,foam));
                c=lerp(c,half3(1,.58,.32),smoothstep(.77,.965,edge));
                c+=half3(.66,.63,.49)*seam*(.37+.7*spray);
                c+=half3(.33,.47,.66)*ripple*spray;
                return half4(c*(.47+.68*_LightLevel),saturate(w*(.67+.34*foam)));
            }
            ENDHLSL
        }
    }
}
