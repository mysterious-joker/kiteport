Shader "Kiteport/Aurora"
{
    Properties { _Sea ("Submerged",Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend SrcAlpha One
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Sea;
            CBUFFER_END
            float _LightLevel;
            struct Vertex { float4 pos:SV_POSITION; half4 color:COLOR; };
            Vertex vert(float4 position:POSITION, half4 color:COLOR)
            {
                Vertex o;
                float3 p=TransformObjectToWorld(position.xyz);
                float t=_Time.y;
                float dist=distance(p,_WorldSpaceCameraPos);
                if(_Sea>.5)
                {
                    color.a*=saturate(-_WorldSpaceCameraPos.y)*(1.-smoothstep(45.,185.,dist));
                    color.a*=.78+.22*sin(1.8*t+p.x*.42+p.z*.23);
                }
                else
                {
                    float wave=sin(p.x*.024+t*.38+p.z*.02);
                    p.y+=7.*wave;
                    p.z+=8.*cos(p.x*.01+t*.53);
                    color.a*=1.-smoothstep(340.,700.,dist);
                    color.a*=(1.52-_LightLevel)*(.85+.22*wave);
                }
                o.pos=TransformWorldToHClip(p);
                o.color=color;
                return o;
            }
            half4 frag(Vertex i):SV_Target { return i.color; }
            ENDHLSL
        }
    }
}
