Shader "Kiteport/BayHeavenCraft"
{
    Properties { _Court ("Court", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Cull Off
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Weather.hlsl"
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            CBUFFER_START(UnityPerMaterial)
                float _Court;
            CBUFFER_END
            float _LightLevel;
            float4 _ExplorerFoot, _Storm;
            struct Varyings { float4 clip:SV_POSITION; float3 p:TEXCOORD0; float3 n:TEXCOORD1; half3 col:COLOR; };
            Varyings vert(float4 position:POSITION,float3 normal:NORMAL,half4 color:COLOR)
            {
                Varyings v;
                v.p=TransformObjectToWorld(position.xyz);
                v.n=TransformObjectToWorldNormal(normal);
                v.clip=TransformWorldToHClip(v.p);
                v.col=SRGBToLinear(color.rgb);
                return v;
            }
            half4 frag(Varyings v):SV_Target
            {
                float3 p=v.p;
                half3 n=normalize(v.n);
                float d=distance(_WorldSpaceCameraPos,p);
                half3 eye=normalize(_WorldSpaceCameraPos-p);
                Light sun=GetMainLight(TransformWorldToShadowCoord(p));
                half direct=saturate(dot(n,sun.direction))*sun.shadowAttenuation;
                half3 c=v.col;
                half3 diffuse=c*(half3(.28,.33,.43)*(.84+.36*n.y)*_LightLevel+sun.color*direct*.76);
                if(_Court<.5)
                {
                    // Paper screens transmit the lamplight. The broad wood
                    // grain and tightly woven rush fibres fade at distance.
                    float2 uv=abs(n.y)>.65?p.xz:float2(p.x+p.z,p.y);
                    float grain=noise2(uv*float2(12.,.8)+noise2(uv*.92));
                    half paper=smoothstep(.46,.78,c.g)*smoothstep(.65,.95,c.r);
                    half straw=smoothstep(.32,.49,c.g)*(1.-paper);
                    float fibres=sin(uv.x*160.+grain)*sin(uv.y*54.);
                    float nearWeight=1.-smoothstep(2.,11.,d);
                    float weave=lerp(.85+.27*grain,1.+.14*fibres,straw);
                    half lamp=.47+.36*paper+.19*(1.-_LightLevel)+.06*cos(p.x*1.3+p.z*.8);
                    diffuse=(diffuse+c*half3(1.,.68,.39)*lamp)*lerp(1.,weave,nearWeight);
                }
                else
                {
                    half metal=saturate((c.r-c.b)*1.9)*smoothstep(.10,.32,c.g);
                    half edge=pow(saturate(1.-abs(dot(eye,n))),3.);
                    half spec=pow(saturate(dot(n,normalize(eye+sun.direction))),33.);
                    half veins=noise2((p.xz+p.y)*.85+noise2(p.xz*.43));
                    diffuse=diffuse*(.89+.22*veins)+c*(.24+.48*edge);
                    diffuse+=metal*(c*half3(.5,.46,.24)+spec*sun.shadowAttenuation*sun.color);
                }
                if(_Court>1.5 && d<45.)
                {
                    // The swans' outward curves are rubbed bright. Narrow seams hold copper salts.
                    float2 uv=float2(p.x+p.z*.72,p.y+p.z*.43);
                    float salt=noise2(uv*8.34)*.62+noise2(uv*44.3)*.38;
                    float plumage=smoothstep(.02,.12,c.g-c.r);
                    float worn=smoothstep(.29,.79,n.y*.69+(1.-salt)*.61);
                    float3 sheen=reflect(-eye,n);
                    float soft=smoothstep(-.12,.56,sheen.y)*_LightLevel;
                    float sunFlash=pow(saturate(dot(n,normalize(eye+sun.direction))),82.)*direct;
                    float3 oxide=diffuse*(.53+.64*salt);
                    float3 alloy=half3(.49,.246,.069)*(.19+soft*.79+direct*.66+sunFlash*3.);
                    diffuse=lerp(diffuse,lerp(oxide,alloy,worn*.84),plumage*(1.-smoothstep(27.,45.,d)));
                }
                float3 foot=p-_ExplorerFoot.xyz;
                diffuse*=1.-.43*_ExplorerFoot.w*(1.-smoothstep(0.,.42,dot(foot.xz,foot.xz)+abs(foot.y)*.41));
                float fog=1.-exp(-max(0.,d-20.)*(.00131+.00165*_Storm.x));
                return half4(lerp(diffuse,unity_FogColor.rgb,max(fog,smoothstep(965.,1520.,d))),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}
