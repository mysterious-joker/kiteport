Shader "Kiteport/Impressions"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-20" }
        Pass
        {
            Cull Off ZWrite Off Offset -1,-1 Blend DstColor Zero
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Trace { float4 pos:SV_POSITION; float2 q:TEXCOORD0; float2 tile:TEXCOORD1; };
            Trace vert(float4 v:POSITION,float4 data:TEXCOORD0)
            {
                Trace o; o.pos=TransformObjectToHClip(v.xyz);
                o.q=data.xy;o.tile=data.zw;return o;
            }
            half4 frag(Trace i):SV_Target
            {
                float age=_Time.y-i.tile.x;
                float2 p=i.q;
                float mask;
                if(i.tile.y>1.5)
                {
                    float edge=smoothstep(.73,.9,abs(p.x));
                    float chevron=smoothstep(.25,.4,abs(frac(4.*p.y+.43*abs(p.x))-.5));
                    mask=(1.-edge)*(.26+.74*chevron)*(.6+.4*smoothstep(.035,.16,abs(p.x)));
                }
                else
                {
                    float toe=length((p-float2(.065,.32))*float2(1.23,1.74));
                    float heel=length((p-float2(0,-.51))*float2(1.41,2.18));
                    float tread=.48+.52*smoothstep(.06,.21,abs(frac(6.*p.y+.26*abs(p.x))-.5));
                    mask=(1.-smoothstep(.85,1.,min(heel,toe)))*tread;
                }
                float strength=(i.tile.y==1.?.29:.43)*(1.-smoothstep(1.,i.tile.y==1.?7.:20.,age));
                return half4(1.-strength*mask*float3(1.,.93,.83),1.);
            }
            ENDHLSL
        }
    }
}
