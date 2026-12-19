Shader "Kiteport/Siderite"
{
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Weather.hlsl"
            struct Vary {float4 p:SV_POSITION; float3 world:TEXCOORD0;half3 n:TEXCOORD1;half3 c:COLOR;float3 obj:TEXCOORD2;};
            Vary vert(float4 p:POSITION,half3 normal:NORMAL,half4 color:COLOR)
            {
                Vary o; o.world=TransformObjectToWorld(p.xyz);
                o.p=TransformWorldToHClip(o.world);
                o.n=TransformObjectToWorldNormal(normal);
                o.obj=p.xyz;
                o.c=color.rgb;return o;
            }
            half4 frag(Vary i):SV_Target
            {
                float3 eye=normalize(_WorldSpaceCameraPos-i.world);
                float3 n=normalize(i.n);
                if(dot(eye,n)<0)n=-n;
                float2 grain=i.obj.xy+i.obj.z*.4;
                float speck=noise2(grain*220.);
                float dust=noise2(grain*61.);
                float3 glint=normalize(float3(-.68,.48,-.6));
                float3 ref=reflect(-eye,n);
                float metal=step(i.c.b+.15,i.c.r);
                float crystal=step(i.c.r+.4,i.c.g);
                float3 c=i.c*i.c;
                float shine=pow(saturate(dot(ref,glint)),35.);
                float strip=pow(saturate(1.-abs(ref.x*.83+.17*ref.y+.17*sin(_Time.y*1.8))),12.);
                float edge=pow(saturate(1.-dot(n,eye)),3.);
                float3 surface=c*(.24+.97*saturate(dot(n,glint)))*(.69+.42*speck+.24*dust);
                surface+=float3(.23,.56,.97)*(.34*edge+.14*strip)+lerp(float3(.15,.33,.5),float3(1.,.76,.38),metal)
                    *(2.*shine+.65*metal*strip+.27*metal*edge);
                surface+=c*crystal*(.32+1.7*shine+.51*strip);
                return half4(surface,1);
            }
            ENDHLSL
        }
    }
}
