Shader "Neral/ReadersLight"
{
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
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Weather.hlsl"
            float _LightLevel;
            float4 _Storm, _ExplorerFoot, _SunVector;
            struct Varyings
            {
                float4 clip:SV_POSITION;
                float3 local:TEXCOORD0;
                float3 world:TEXCOORD1;
                half3 normal:TEXCOORD2;
                half3 color:COLOR;
            };
            Varyings vert(float4 v:POSITION,float3 n:NORMAL,half4 color:COLOR)
            {
                Varyings o;
                o.local=v.xyz;
                o.world=TransformObjectToWorld(v.xyz);
                o.clip=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(n);
                o.color=SRGBToLinear(color.rgb);
                return o;
            }
            half4 frag(Varyings i):SV_Target
            {
                float3 p=i.local;
                half3 n=normalize(i.normal);
                half3 c=i.color;
                float day=saturate(_LightLevel);
                float3 eye=_WorldSpaceCameraPos-i.world;
                float d=length(eye);
                float3 view=eye/max(.001,d);
                float2 grainUV=float2(p.x+p.z*.71,p.y+p.z*.24);
                float grain=noise2(grainUV*float2(14,2)+.46*noise2(grainUV*2));
                float gilding=smoothstep(.24,.52,c.g)*smoothstep(.15,.55,c.r-c.b);
                // Pools of lamplight anchored in the library's local frame.
                float3 mirror=float3(abs(p.x),p.y,p.z);
                float3 a=mirror-float3(2.52,1.25,8.27);
                float3 b=mirror-float3(1.17,1.25,13.8);
                float3 e=p-float3(-1.4,1.39,3.59);
                float3 h=p-float3(-5.38,5.25,2.53);
                float sq=min(min(dot(a,a),dot(b,b)),min(dot(e,e),dot(h,h)));
                float3 sky=float3(0,6.11,7.31)-p;
                float pools=1.43/(1.+sq*3.4);
                float chandelier=9./(5.+dot(sky,sky));
                float window=exp2(-.44*abs(p.z))*(1.-.55*_Storm.x);
                float3 key=half3(.72,.79,1.)*(.18+.42*day+window*day*.63);
                float height=smoothstep(3.8,8.7,p.y);
                key+=half3(1.,.64,.31)*(.22+pools+.69*chandelier)*(1.-.67*height);
                key*=lerp(half3(1.,1.,1.),half3(.56,.65,.81),height);
                float paper=smoothstep(.42,.64,c.b)*smoothstep(.49,.8,c.g);
                float fibres=noise2(grainUV*float2(112.,307.));
                c*=1.+(fibres-.49)*paper*.16*(1.-smoothstep(1.5,4.,d));
                float3 diffuse=c*key*(.86+.14*n.y)*(.82+.32*grain);
                // Contact in the recesses, gold tooling catching the high light.
                float shelf=abs(frac((p.y-.16)*2.04)-.5);
                float shelves=max(smoothstep(6.5,6.85,abs(p.x)),smoothstep(14.94,15.2,p.z));
                diffuse*=1.-shelves*smoothstep(.23,.5,shelf)*.41;
                float spec=pow(saturate(dot(n,normalize(view+normalize(sky+float3(0,.08,0))))),24.);
                diffuse+=gilding*(c*(.096+.16*chandelier)+.73*spec*spec);
                float high=max(diffuse.r,max(diffuse.g,diffuse.b));
                if(high>.67)diffuse*=(.67+.33*(1.-exp(-3.*(high-.67))))/high;
                // The bright arcs of the planetarium are reflected in the wood.
                if(p.y<.043 && abs(p.x)>2.08){
                    float3 reflected=p+view*(6.11/max(.05,view.y));
                    float orbit=abs(length(reflected.xz-float2(0,7.31))-1.57);
                    diffuse+=half3(.11,.066,.033)*exp2(-orbit*1.66);
                }
                float3 foot=i.world-_ExplorerFoot.xyz;
                diffuse*=1.-.54*_ExplorerFoot.w*(1.-smoothstep(0.,.45,dot(foot.xz,foot.xz)+abs(foot.y)));
                float haze=1.-exp(-max(0.,d-22.)*(.0013+.0017*_Storm.x));
                return half4(lerp(diffuse,unity_FogColor.rgb,haze),1.);
            }
            ENDHLSL
        }
    }
}
