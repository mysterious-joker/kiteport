Shader "Neral/AureliaGlass"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-30" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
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
            float4 _AureliaAir, _Storm;
            struct Glass { float4 clip:SV_POSITION; float3 world:TEXCOORD0; half3 n:TEXCOORD1; half3 tint:COLOR; };
            Glass vert(float3 pos:POSITION,float3 normal:NORMAL,half4 tint:COLOR)
            {
                Glass o;
                o.world = TransformObjectToWorld(pos);
                o.clip = TransformWorldToHClip(o.world);
                o.n = TransformObjectToWorldNormal(normal);
                o.tint = SRGBToLinear(tint.rgb);
                return o;
            }
            half4 frag(Glass g):SV_Target
            {
                float3 w=g.world;
                float2 uv=float2(w.x+w.z,w.y);
                float d=distance(_WorldSpaceCameraPos,w);
                float near=1-smoothstep(10.,41.,d);
                // A faint waviness like old hand-rolled glass. View-dependent sky
                // and roof-coloured ground reflections sit over the actual scene.
                float2 flow=float2(noise2(uv*float2(4.,1.9)),noise2(uv*float2(2.5,6.)))-.5;
                half3 n=normalize(g.n+flow.xyx*(.014+.026*near));
                half3 v=normalize(_WorldSpaceCameraPos-w);
                half3 r=reflect(-v,n);
                half grazing=pow(saturate(1-abs(dot(n,v))),3);
                half sky=smoothstep(-.09,.28,r.y+.08*sin(8*r.x-4*r.z));
                half day=_AureliaAir.w;
                Light sun=GetMainLight();
                half glint=pow(saturate(dot(sun.direction,r)),142);
                half3 image=lerp(half3(.2,.127,.086),half3(.58,.79,1.),sky)*(.1+.87*day);
                // Parallax on the market panes, using the actual opposite row as
                // a cheap reflection proxy. Off-axis rays fall back to the sky.
                float facing=dot(g.n,v);
                if(abs(abs(w.x)-8.)<.085 && facing>.18 && abs(g.n.x)>.99){
                    float3 hit=w+r*(16./max(.18,abs(r.x)));
                    bool east=w.x<0.;
                    float bay=east?clamp(round((hit.z+350.)/13.),-1.,1.):step(-345.,hit.z);
                    float center=east?(-350.+13.*bay):(-358.+21.*bay);
                    float radius=east?5.+.5*abs(bay):(8.-2.5*bay);
                    float x=abs(hit.z-center),y=hit.y-4.14;
                    float roof=4.55+(1.-x/radius)*(radius>7.?5.:3.7);
                    float front=(1.-smoothstep(radius-.18,radius+.06,x))*smoothstep(-.1,.15,y)*
                                (1.-smoothstep(roof-.18,roof+.08,y));
                    float pane=1.-smoothstep(-.1,.13,max(abs(y-2.)-1.05,abs(x-.5*(radius+1.5))-1.49));
                    half3 wall=lerp(half3(.56,.396,.25),half3(.084,.084,.111),pane);
                    wall=lerp(wall,half3(.156,.089,.063),1.-smoothstep(1.37,1.64,x));
                    wall=lerp(wall,radius>7.?half3(.073,.157,.205):half3(.258,.063,.052),smoothstep(4.31,4.52,y));
                    image=lerp(image,wall*(.12+.874*day)+pane*(1.-day)*half3(1.,.53,.12),front*.88);
                }
                image+=glint*sun.color*1.5;
                // Stagger the street lights by house, not by mullion.
                float seed=hash(floor(float2(unity_ObjectToWorld._m03,unity_ObjectToWorld._m23)));
                float hr=_AureliaAir.z;
                half warmth=smoothstep(17.47+seed,17.76+seed,hr)
                           *(1-smoothstep(21.+seed,22.+seed,hr))
                           *lerp(.36,1.,smoothstep(-.06,.14,facing));
                float rain=_Storm.x*near;
                float drops=smoothstep(.82,.97,noise2(uv*float2(52,31)+float2(0,_Time.y*.8)));
                half beads=rain*drops;
                half3 col=image*(.65+.35*g.tint)+warmth*half3(1.,.42,.09)+beads*.38;
                float a=.069+.04*day*step(0.,facing)+.39*grazing+warmth*.14+glint*.21+beads*.24;
                return half4(lerp(col,unity_FogColor.rgb,saturate(d*.002)),saturate(a));
            }
            ENDHLSL
        }
    }
}
