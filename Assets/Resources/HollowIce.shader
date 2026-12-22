Shader "Kiteport/Hollow Ice"
{
    Properties { _Lake ("Deep water",Float)=0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-15" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Weather.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Lake;
            CBUFFER_END
            float _LightLevel;
            float3 _SunVector;
            float4 _Storm;
            struct Vary { float4 pos:SV_POSITION; float3 w:TEXCOORD0; half3 n:TEXCOORD1; float2 vapor:TEXCOORD2; half3 c:COLOR; };
            Vary vert(float4 v:POSITION,half3 normal:NORMAL,half4 color:COLOR)
            {
                Vary o;
                o.w=TransformObjectToWorld(v.xyz);
                o.vapor=normal.xy;
                if(_Lake<.5)
                {
                    float ripple=sin(1.86*_Time.y+o.w.x*.31+o.w.z*.116);
                    o.w.x+=.046*ripple*(.31+_Storm.x)*smoothstep(118.,129.,o.w.y);
                }
                if(_Lake>1.5 && _Lake<2.5)
                {
                    float phase=frac(_Time.y*.25+color.r);
                    float span=_Lake>2.1?.21:(_Lake<1.8?2.4:1.);
                    if(_Lake<1.8)o.w.x+=phase*phase*2.64;
                    o.w.y+=2.13*phase*span;
                    o.w.x+=phase*.48*sin(phase*3.+color.r*14.)*span;
                    o.w+=mul((float3x3)UNITY_MATRIX_I_V,float3(normal.xy,0))*(.25+.48*phase)*span;
                    color.a=sin(phase*3.14159);
                    color.rgb=color.aaa;
                }
                o.pos=TransformWorldToHClip(o.w);
                o.n=TransformObjectToWorldNormal(normal);
                o.c=color.rgb;
                return o;
            }
            // Optical image in the mist only. World-space coordinates are
            // shared by the vapour and its reflected image in the western ice.
            float CloudFleece(float2 p,float2 c,float2 r)
            {
                return (length((p-c)/r)-1.)*min(r.x,r.y);
            }
            float CloudStrand(float2 p,float2 a,float2 b,float r,float t)
            {
                float k=saturate(dot(p-a,b-a)/dot(b-a,b-a));
                return length(p-lerp(a,b,k))-lerp(r,t,k);
            }
            float ShoreTime(){return frac(_Time.y*.049)*20.408;}
            float Dip(){float t=ShoreTime();return smoothstep(1.4,4.7,t)*(1.-smoothstep(6.7,10.4,t));}
            float Contact(float d){
                float t=ShoreTime()-4.04;
                float wave=d-t*2.94;
                return cos(5.41*wave)*exp(-.46*abs(wave))*smoothstep(.0,.4,t)*(1.-smoothstep(4.4,7.,t));
            }
            half StarHaze()
            {
                float3 d=_WorldSpaceCameraPos-float3(246.,32.06,1496.);
                return smoothstep(12.,43.,length(d.xz))*
                    (1.-smoothstep(.46,.70,_LightLevel))*smoothstep(.15,1.36,d.y)
                    *(1.-smoothstep(14.,34.,d.y))*smoothstep(3.,23.,dot(d.xz,float2(.475,-.88)));
            }
            half4 SkyHorn(float2 p)
            {
                float dip=Dip();
                float2 v=p;
                float2 hair=float2(v.x+.274*v.y+.133*sin(v.y*.7+.41*_Time.y),v.y);
                float tuft=.66*noise2(hair*float2(2.,.51)+float2(0.,.18*_Time.y));
                tuft+=.34*noise2(hair*float2(7.,.86)+float2(0.,-.17*_Time.y));
                float billow=noise2(v*float2(.57,.24)+float2(.08*_Time.y,0.));
                v.y+=tuft*.47+billow*.77-.62;
                float2 h=v-float2(0.,(1.-dip)*3.4-.22*dip);
                float2 k=v-float2(0.,(1.-dip)*1.45);
                float flank=CloudFleece(v,float2(14.,7.1),float2(11.,6.2));
                float mantle=CloudFleece(k,float2(9.8,9.7),float2(7.5,7.65));
                float neck=CloudStrand(k,float2(3.8,7.2),float2(10.,11.),3.8,5.8);
                float face=CloudStrand(h,float2(1.6,6.2),float2(.05,1.13),3.52,1.38);
                float body=min(min(flank,mantle),min(neck,face));
                body=min(body,CloudStrand(v,float2(12.,5.9),float2(13.,.35),3.81,1.66));
                body=min(body,CloudStrand(v,float2(21.,7.4),float2(22.,.3),3.64,1.17));
                body=min(body,CloudStrand(v,float2(7.,4.2),float2(6.,.44),2.7,1.32));
                body=min(body,CloudStrand(v,float2(23.,8.4),float2(31.,3.6+.89*sin(.75*_Time.y)),1.16,.16));
                float2 a=float2(abs(p.x-1.+.12*h.y),p.y-(1.-dip)*3.2);
                // Bowed horns, tapering to a crescent on either side.
                float horn=CloudStrand(a,float2(1.48,6.96),float2(5.6,7.83),1.41,1.07);
                horn=min(horn,CloudStrand(a,float2(5.6,7.83),float2(7.69,9.81),1.07,.82));
                horn=min(horn,CloudStrand(a,float2(7.69,9.81),float2(8.1,12.62),.82,.61));
                horn=min(horn,CloudStrand(a,float2(8.1,12.62),float2(7.3,15.17),.61,.38));
                horn=min(horn,CloudStrand(a,float2(7.3,15.17),float2(7.65,17.83),.38,.022));
                float d=min(horn,body);
                half fringe=exp(-1.37*abs(d));
                float2 starGrid=floor(v*.71);
                half stars=1.-smoothstep(.017,.117,length(frac(v*.71)-.27-.46*hash(starGrid*.003)));
                half vein=stars*step(.74,hash(floor(p*.63)))*(1.-smoothstep(.04,1.7,d));
                half white=1.-smoothstep(-.37,.37,d);
                half3 c=lerp(half3(.068,.12,.27),half3(.94,.93,.86),.46*billow+.41*tuft+.32*fringe);
                c+=half3(.63,.32,.08)*fringe*(.5+.48*billow);
                c=lerp(c,half3(.25,.29,.55)+half3(.92,.72,.51)*exp(-abs(horn)*4.),1.-smoothstep(-.13,.12,horn));
                // Tearduct, dark muzzle, nostril and the long warm edge of
                // the kelp-like guard hairs dip with the same animation.
                float nose=CloudFleece(h,float2(.16,1.42),float2(1.44,1.03));
                float nostril=CloudFleece(h,float2(-.52,1.36),float2(.236,.15));
                float lid=CloudFleece(h,float2(.87,4.81),float2(.394,.257));
                c=lerp(c,half3(.16,.09,.14)+.29*exp(-3.*abs(nose)),1.-smoothstep(-.08,.154,nose));
                c=lerp(c,half3(.022,.014,.029),1.-smoothstep(-.067,.086,min(lid,nostril)));
                c+=half3(1.,.58,.27)*exp(-17.*length(h-float2(.71,4.92)));
                c+=half3(.62,.25,.094)*smoothstep(.61,.93,tuft)*exp(-.42*abs(body));
                c+=vein*1.22;
                float haze=exp(-abs(p.y-1.32)*.4)*billow*(1.-smoothstep(15.,24.,abs(p.x-9.)));
                return half4(c,saturate(white*(.53+.25*tuft)+.22*fringe+.16*haze+vein)*smoothstep(0.,.37,p.y));
            }
            half4 frag(Vary i):SV_Target
            {
                if(_Lake>1.5 && _Lake<2.5)
                {
                    half fade=1.-smoothstep(.01,1.,dot(i.vapor,i.vapor));
                    return half4(.78,.96,1.,fade*.21*i.c.r);
                }
                if(_Lake>4.5)
                {
                    float2 q=i.w.xz-float2(321.,1398.4);
                    float2 flow=float2(q.x,q.y+.196*q.x-1.241*sin(q.x*.19)+.77*sin(q.x*.39));
                    float braid=noise2(flow*float2(.7,3.9)+float2(.71*_Time.y,.14));
                    float eddy=noise2(flow*float2(1.5,5.8)+float2(.93*_Time.y,braid*.42));
                    float3 eye=normalize(_WorldSpaceCameraPos-i.w);
                    float3 r=reflect(-eye,normalize(float3((eddy-.5)*.17,1.,(braid-.5)*.27)));
                    float sky=noise2(float2(r.x*8.+q.x*.178,r.z*1.8+eddy*.43));
                    float crest=smoothstep(.74,.939,eddy);
                    float gleam=exp(-1.2*abs(2.6-abs(q.x)))*(1.-.72*_LightLevel);
                    half3 water=lerp(half3(.012,.041,.073),half3(.315,.525,.67),.47*braid+.71*sky*sky);
                    water*=.39+.61*_LightLevel;
                    water+=half3(.72,.87,.924)*crest*.52+half3(.87,.366,.072)*gleam*eddy;
                    return half4(water,.942);
                }
                if(_Lake>3.5)
                {
                    float glow=StarHaze();
                    if(glow<.001)return half4(0.,0.,0.,0.);
                    half4 spirit=SkyHorn(float2(dot(i.w.xz-float2(246.,1496.),float2(.88,.475)),i.w.y-32.06));
                    spirit.a*=glow;
                    return spirit;
                }
                float3 eye=normalize(_WorldSpaceCameraPos-i.w);
                float3 n=normalize(i.n);
                float2 axis=i.w.xz+i.w.y*float2(.19,.42);
                half mist=noise2(axis*.42);
                half lace=1.-smoothstep(.002,.027,abs(noise2(axis*.115+mist*.12)-.54));
                float3 ray=reflect(-eye,normalize(n+float3(mist-.5,0,.5-mist)*.05));
                half rim=pow(1.-saturate(abs(dot(eye,n))),3.);
                half glint=pow(saturate(dot(ray,_SunVector)),110.)*_LightLevel;
                half3 c;
                half alpha;
                if(_Lake>2.5)
                {
                    float2 p=(i.w.xz-float2(172,1470))/float2(4.95,3.6);
                    half waves=sin(32.*length(p+mist*.097)-_Time.y*2.);
                    half glow=pow(.5+.5*waves,6.);
                    c=lerp(half3(.004,.117,.24),half3(.049,.67,.59),length(p));
                    c+=mist*.11+glow*.115+half3(.25,.7,.81)*lace*.55;
                    alpha=.88;
                }
                else if(_Lake>.5)
                {
                    float2 p=(i.w.xz-float2(286,1468))/float2(60,52);
                    half bank=smoothstep(.64,1.04,length(p)+.14*mist);
                    half clear=1.-smoothstep(.1,.55,length(p-float2(.31,-.28)));
                    float2 tile=ray.xz*137.;
                    float star=step(.988,hash(floor(tile)))*(1.-smoothstep(.035,.19,length(frac(tile)-.5)));
                    float arc=sin(8.*ray.x+.13*_Time.y+mist*.38)*.17+ray.z;
                    half silk=exp(-16.*abs(arc-.18));
                    c=half3(.019,.061,.142)+silk*half3(.041,.27,.32)*(1.-.52*_LightLevel);
                    c+=half3(.035,.077,.16)*rim+star+glint*.73;
                    c=lerp(c,half3(.57,.85,.94)*_LightLevel,bank);
                    half fret=1.-smoothstep(.003,.018,abs(noise2(axis*.052+mist*.18)-.42));
                    c+=lace*.21*mist+fret*.086;

                    float2 shore=i.w.xz-float2(246.,1496.);
                    half twilight=StarHaze()*(1.-smoothstep(28.,43.,length(shore)));
                    if(twilight>.001 && eye.y>0.)
                    {
                        float rr=length(shore);
                        float ripple=Contact(rr);
                        float glimmer=exp(-.86*rr)*Dip();
                        c*=1.-.73*twilight*(1.-smoothstep(1.,16.,rr));
                        c+=twilight*half3(1.05,.58,.27)*glimmer;
                        float path=shore.y-.31*shore.x+12.+1.41*mist+ripple;
                        float2 sparkle=i.w.xz*2.75+float2(0.,.33*ripple);
                        float starline=step(.91,hash(floor(sparkle)))*(1.-smoothstep(.06,.29,length(frac(sparkle)-.50)));
                        float across=exp(-.24*abs(path));
                        c+=twilight*(across*(half3(.15,.25,.53)*mist+starline)+half3(.26,.53,.71)*saturate(ripple+.21*glimmer));
                        float2 nrm=float2(.475,-.88);
                        float travel=dot(shore,nrm)/max(.01,dot(eye.xz,nrm));
                        if(travel>0. && travel<46.)
                        {
                            float2 v=shore-travel*eye.xz;
                            half4 image=SkyHorn(float2(dot(v,float2(.88,.475)),travel*eye.y+mist*.56+2.14*ripple));
                            c=lerp(c,image.rgb,twilight*image.a*.89);
                        }
                    }
                    alpha=saturate(.95+.04*bank-.34*clear);
                    // Feather the snow at the edge of the deck while
                    // keeping the western channel covered on both banks.
                    float shoulder=abs(p.x);
                    if(p.x<-.74 && abs(p.y)<.59)shoulder=abs((i.w.x-286.)/98.);
                    alpha*=1.-smoothstep(.83,.965,max(shoulder,abs(p.y))+.041*mist);
                    if(eye.y<0.)
                    {
                        c=half3(.015,.082,.235)+half3(.019,.26,.41)*mist;
                        c+=half3(.19,.68,.77)*lace*(.15+mist);
                        alpha=.92;
                    }
                }
                else
                {
                    half vein=pow(.5+.5*cos(i.w.y*1.45+mist*2.-_Time.y*(1.85+_Storm.x)),5.);
                    c=i.c*i.c*(.47+.34*_LightLevel+.59*rim);
                    c+=half3(.96,.74,.32)*vein*.48+rim*.36+lace*.19+glint;
                    alpha=saturate(.49+.37*rim+.17*vein+.1*mist);
                }
                half haze=1.-exp(-.0023*max(distance(i.w,_WorldSpaceCameraPos)-32.,0.));
                return half4(lerp(c,unity_FogColor.rgb,haze),alpha);
            }
            ENDHLSL
        }
    }
}
