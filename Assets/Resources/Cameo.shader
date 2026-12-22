Shader "Kiteport/Cameo"
{
    // Alpha is an attribute, not translucency. 0 cloth, .1-.15 mouth,
    // .3-.36 skin, .42 lids, .58 lashes, .65 gems, .79 hair, .95 cornea.
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        float _LightLevel,_CameoLantern;
        float4 _Storm,_StoryPose,_Glance;
        float3 deform(float3 p,half tag,inout float2 uv)
        {
            // Lids fold down over the cornea. The iris never stretches vertically.
            if(abs(tag-.95)<.008){
                float old=p.y;
                p.y=lerp(p.y,-.0024,_Glance.z);
                uv.y+=(p.y-old)*137.;
            }
            if(abs(tag-.42)<.008 || abs(tag-.58)<.008)p.yz+=uv*_Glance.z;
            if(abs(tag-.79)<.008){
                float reach=max(0.,-p.y-.059);
                float curl=sin(4.1*_Time.y+17.*p.y+11.*p.x);
                p.xz+=reach*float2(.026,.012)*curl*(1.+_Storm.x);
            }
            if(_StoryPose.w<=.01 || p.z<.041)return p;
            float smile=_StoryPose.x,say=_StoryPose.y;
            float2 q=float2(abs(p.x),p.y-_StoryPose.z*_StoryPose.w);
            float y=q.y+_StoryPose.w;
            float corner=smoothstep(.003,.026,q.x);
            float2 malar=(q-float2(.041,-.035))*float2(44.,53.);
            float cheek=exp(-dot(malar,malar))*smile;
            float zone=1.-smoothstep(.031,.054,q.x);
            float lift=corner*zone*smile*(1.-smoothstep(.003,.021,abs(y)));
            p.y+=.0024*cheek+.0038*lift;
            p.z+=.0019*cheek;
            p.x+=sign(p.x)*.0015*lift;
            float jaw=1.-smoothstep(.044,.083,q.x);
            float gap=saturate(1.-q.x*q.x/(.00078));
            if(_StoryPose.z>.5){
                float blend=tag>.19?1.:saturate((tag-.103)*21.);
                p.y-=.0094*say*gap*blend;
                p.z+=.00093*say*gap*blend;
            }
            else if(tag>.24 && tag<.4){
                // Rotate the lower face back slightly. Do not change the width of the jaw.
                float amount=smoothstep(.001,.016,-y)*jaw*say;
                p.y-=.0064*amount;
                p.z-=.00167*amount;
            }
            return p;
        }
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct Varyings {
                float4 pos:SV_POSITION;
                float3 world:TEXCOORD0;
                half3 n:TEXCOORD1;
                half4 palette:COLOR;
                float2 uv:TEXCOORD2;
                float3 local:TEXCOORD3;
                half3 fibre:TEXCOORD4;
            };
            Varyings vert(float4 pos:POSITION,half3 n:NORMAL,half4 c:COLOR,float2 uv:TEXCOORD0,float4 along:TANGENT)
            {
                Varyings o;
                o.local=pos.xyz;
                float3 p=deform(pos.xyz,c.a,uv);
                o.world=TransformObjectToWorld(p);
                o.pos=TransformWorldToHClip(o.world);
                o.n=TransformObjectToWorldNormal(n);
                o.palette=half4(SRGBToLinear(c.rgb),c.a);
                o.uv=uv;
                o.fibre=mul((float3x3)unity_ObjectToWorld,along.xyz);
                return o;
            }
            float mottling(float2 cell){
                float3 a=frac(cell.xyx*float3(.1031,.103,.0973));
                a+=dot(a,a.yzx+33.33);
                return frac((a.x+a.y)*a.z);
            }
            float pigment(float2 uv){
                float2 i=floor(uv),f=frac(uv);
                f=f*f*(3.-2.*f);
                return lerp(lerp(mottling(i),mottling(i+float2(1,0)),f.x),
                            lerp(mottling(i+float2(0,1)),mottling(i+1.),f.x),f.y);
            }
            half4 frag(Varyings i):SV_Target
            {
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
                half3 n=SafeNormalize(i.n);
                float3 towards=_WorldSpaceCameraPos-i.world;
                half3 eye=SafeNormalize(towards);
                float dist=length(towards);
                float tag=i.palette.a;
                half skin=step(.22,tag)*(1.-step(.47,tag));
                half lens=step(.9,tag);
                half gem=step(.62,tag)*(1.-step(.72,tag));
                half hair=step(.75,tag)*(1.-step(.83,tag));
                half3 base=i.palette.rgb;
                float2 uv=i.local.xy+i.local.z*float2(.471,.39);
                float2 fibers=i.uv;
                float span=max(fwidth(uv.x),fwidth(uv.y));
                float stitch=fwidth(fibers.x);
                float2 ocular=i.uv-_Glance.xy;
                float r=length(ocular),aa=clamp(fwidth(r),.009,.29);
                half tZone=0;
                if(skin>.5 && dist<3.8){
                    float detail=(1.-smoothstep(.0006,.0021,span))*(1.-smoothstep(2.1,3.8,dist));
                    float warmth=pigment(uv*85.)-.5;
                    float pores=pigment(uv*614.)-.5;
                    base*=1.+half3(.086,.15,.16)*warmth+pores*detail*.116;
                    n=SafeNormalize(n+half3(pores,warmth*.28,0)*detail*.078);
                    tZone=(1.-smoothstep(.004,.024,abs(i.local.x)))*smoothstep(.094,.118,i.local.z);
                }
                if(lens>.5){
                    // The corneal dome and the underlying limbal ring respond separately.
                    float ang=atan2(ocular.y,ocular.x+.000001);
                    float radial=sin(ang*49.+sin(ang*19.)*2.4)*cos(ang*14.-r*5.);
                    float irisDetail=1.-smoothstep(.036,.163,aa);
                    half3 dye=base*(.97+.34*radial*irisDetail-.51*ocular.y);
                    dye+=half3(.115,.069,.027)*(1.-smoothstep(.43,.74,r));
                    dye=lerp(half3(.004,.004,.006),dye,smoothstep(.40-aa,.45+aa,r));
                    dye=lerp(dye,half3(.009,.008,.015),smoothstep(.78-aa,.96+aa,r));
                    half3 white=lerp(half3(.55,.501,.459),half3(.34,.227,.201),smoothstep(1.3,2.41,abs(i.uv.x)));
                    base=lerp(dye,white,smoothstep(.98-aa,1.015+aa,r));
                    base*=1.-.38*smoothstep(.18,1.13,i.uv.y);
                }
                if(hair>.5){
                    float band=fibers.x*31.+.7*sin(fibers.y*13.);
                    float strand=sin(band*6.283)*.161+.14*sin(4.18*band)+.19*cos(2.42*band);
                    base*=1.+strand*(1.-smoothstep(.004,.041,stitch));
                }
                if(tag<.05 && dist<3.4){
                    float weave=sin(uv.x*2593.)*sin(uv.y*3041.);
                    base*=(1.+.09*weave*(1.-smoothstep(.00045,.00104,span)));
                }
                half d=dot(sun.direction,n);
                half facing=saturate(dot(n,eye));
                half3 ground=half3(.199,.153,.128);
                half3 sky=half3(.501,.621,.787);
                half3 light=lerp(ground,sky,.48+.49*n.y)*_LightLevel;
                half3 diffuse=lerp(saturate(d).xxx,half3(saturate(.32+.68*d),saturate(.175+.825*d),saturate(.108+.892*d)),skin);
                light+=.74*sun.color*diffuse*sun.shadowAttenuation;
                half close=1.-smoothstep(1.4,5.,dist);
                half3 key=normalize(eye+half3(.64,.62,0.));
                light+=half3(1.,.89,.82)*(.047+.29*close)*saturate(dot(n,key)*.78+.22);
                light+=half3(.181,.047,.028)*skin*saturate(-d)*_LightLevel*(1.-facing);
                float3 lw=i.world;
                half room=_CameoLantern;
                if(abs(lw.x)<52. && lw.z> -384. && lw.z< -292. && lw.y<10.){
                    // Exterior passers-by keep their sky fill through a shop window.
                    float storefront=abs(lw.x)-8.;
                    float wall=lw.z< -331.?storefront:lw.x>0.?lw.x-30.:-lw.x-29.;
                    room=smoothstep(-.3,.86,wall);
                    half nearWall=exp2(-.61*abs(wall));
                    light+=half3(.17,.093,.04)*nearWall*saturate(.67+.33*n.y)*_LightLevel;
                    light+=half3(.19,.103,.052)*(1.-_LightLevel)*nearWall;
                }
                light+=room*half3(.30,.163,.080)*saturate(.62+.38*n.y);
                light=lerp(light,light*half3(.74,.715,.72)+half3(.264,.242,.231)*(.45+.55*_LightLevel),skin*close);
                half3 color=base*light;
                half3 h=SafeNormalize(eye+sun.direction);
                half gloss=saturate(dot(n,h));
                half3 keyH=SafeNormalize(eye+key);
                half sheen=saturate(dot(n,keyH));
                half rain=_Storm.x*(1.-room);
                half fresnel=pow(1.-facing,4.);
                half bright=skin*(.017+.022*tZone)+gem*.67+.013+rain*.055;
                color+=sun.shadowAttenuation*sun.color*bright*pow(gloss,38.+rain*44.);
                color+=half3(.96,.872,.73)*bright*pow(sheen,32.)*close*.51;
                color+=(base*.23+half3(.016,.022,.036))*(.67+.89*gem)*fresnel*_LightLevel;
                if(lens>.5){
                    // Soft reflection of the sky and a pair of small catchlights.
                    float2 ray=ocular+float2(.31,-.32)+.13*eye.xy;
                    float2 refraction=ocular+float2(-.39,.43);
                    float glint=exp2(-dot(ray,ray)*41.)+.42*exp2(-dot(refraction,refraction)*75.);
                    color+=half3(.94,.99,1.)*glint*(.41+.31*_LightLevel);
                    color+=sun.color*sun.shadowAttenuation*pow(gloss,172.)*.65;
                    color+=half3(.022,.038,.056)*smoothstep(-.04,.59,i.uv.y);
                }
                if(hair>.5){
                    half3 axis=SafeNormalize(i.fibre);
                    float lobe=dot(axis,h)-.085;
                    float highlight=exp2(-lobe*lobe*52.);
                    color+=half3(.071,.054,.046)*highlight*(.34+.66*sun.shadowAttenuation)*(.35+.65*_LightLevel)*(1.+rain);
                }
                if(_WorldSpaceCameraPos.y<-.05 && !(abs(_WorldSpaceCameraPos.x-620.)<70. && _WorldSpaceCameraPos.z>493. && _WorldSpaceCameraPos.z<660. && _WorldSpaceCameraPos.y<16.))
                    color=color*half3(.64,.93,1.04)+half3(.015,.057,.073);
                half peak=max(color.r,max(color.g,color.b));
                if(peak>.79)color*=(.79+.21*(1.-exp2(-6.*(peak-.79))))/peak;
                half fog=1.-exp(-max(0.,dist-20.)*(.00131+.00165*_Storm.x));
                return half4(lerp(color,unity_FogColor.rgb,fog),1.);
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 vert(float4 p:POSITION,half3 n:NORMAL,half4 c:COLOR,float2 uv:TEXCOORD0):SV_POSITION
            {
                float3 biased=ApplyShadowBias(TransformObjectToWorld(deform(p.xyz,c.a,uv)),TransformObjectToWorldNormal(n),_LightDirection);
                return ApplyShadowClamping(TransformWorldToHClip(biased));
            }
            half4 frag():SV_Target {return 0;}
            ENDHLSL
        }
    }
}
