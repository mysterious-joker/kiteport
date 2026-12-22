Shader "Kiteport/Lagoon"
{
    Properties { _BayDepth ("Seabed", 2D)="white" {} _BedScale ("Depth map scale", Float)=1 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-50" "RenderType"="Transparent" }
        ZWrite Off Blend SrcAlpha OneMinusSrcAlpha Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma multi_compile_local _ SAILING
            #pragma target 3.5
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            bool dryVault(float3 p) { return abs(p.x-620.)<70. && p.z>493. && p.z<660. && p.y<16.; }
            #include "Weather.hlsl"
            TEXTURE2D(_BayDepth);
            SAMPLER(sampler_BayDepth);
            TEXTURE2D(_ContinentalDepth);
            SAMPLER(sampler_ContinentalDepth);
            float _ContinentalScale;
            float4 _GladeWing, _GladeKites, _GladeSkim, _GladeSplash;
            float _BedScale;
            float4 _Daylight, _SunVector, _Swimmer;
            #if defined(SAILING)
            float4 _Sail, _Course, _SeaBands[3], _Track[32];
            int _TrackCount;

            // Project each water vertex onto the recent sailing line. The
            // diverging crest and the broken centre wash age independently.
            float3 passage(float2 p,out float2 tilt)
            {
                tilt=0;
                float2 local=p-_Sail.xy;
                float r=length(local);
                if(r>34.)return 0;
                float height=0;
                [unroll] for(int k=0;k<3;k++)
                {
                    float4 b=_SeaBands[k];
                    float phase=dot(p,b.xy)-_Sail.z*b.w;
                    height+=b.z*sin(phase);
                    tilt-=b.xy*b.z*cos(phase);
                }
                float gain=_Sail.w*(1.-smoothstep(17.,34.,r));
                height*=gain;
                tilt*=gain;
                float2 axis=_Course.xy*_Course.w;
                float2 beam=float2(axis.y,-axis.x);
                float abeam=dot(local,beam);
                float crosswind=abs(abeam);
                float along=dot(local,axis);
                float behind=2.5-along;
                float entry=_Course.z*smoothstep(0.,1.,behind)*(1.-smoothstep(2.6,5.,behind));
                float shoulder=crosswind-(.16+.86*saturate(behind*.55)+.13*behind);
                float curl=entry*exp2(-12.*shoulder*shoulder);
                height+=.165*curl;
                tilt+=.165*curl*16.635*shoulder*(beam*sign(abeam)+axis*.25);
                float foam=curl;
                float bubbles=0;
                if(r<30. && _TrackCount>1)
                {
                    float nearest=1000.,run=0.,d=0.,age=0.,speed=0.;
                    float2 outward=0;
                    float4 a=_Track[0];
                    [loop] for(int i=1;i<_TrackCount;i++)
                    {
                        float4 b=_Track[i];
                        float2 strand=b.xy-a.xy;
                        float len2=max(dot(strand,strand),.0001);
                        float u=saturate(dot(p-a.xy,strand)/len2);
                        float2 delta=p-(a.xy+strand*u);
                        float sq=dot(delta,delta);
                        float span=sqrt(len2);
                        if(sq<nearest)
                        {
                            nearest=sq;
                            outward=delta;
                            d=run+span*u;
                            float2 stamp=lerp(a.zw,b.zw,u);
                            age=_Sail.z-stamp.y;
                            speed=stamp.x;
                        }
                        run+=span;
                        a=b;
                    }
                    float x=sqrt(nearest);
                    float fade=speed*smoothstep(0.,1.7,run-d)*(1.-smoothstep(.35,3.6,age))
                              *(1.-smoothstep(11.,26.,d))*smoothstep(1.,3.9,d);
                    float spread=.71+.235*d+.49*age;
                    float width=.29+d*.049;
                    float offset=(x-spread)/width;
                    float bow=exp2(-1.5*offset*offset);
                    float phase=4.*(x-spread)+.9;
                    float energy=exp2(-.19*abs(offset))*saturate(-offset);
                    float train=sin(phase)*energy;
                    // Interpolate the wave normal across each triangle. Flat
                    // face normals flickered along the receding crests.
                    tilt+=fade*outward/max(x,.001)*(.258*bow*offset/width-.252*cos(phase)*energy);
                    float stern=smoothstep(4.7,6.4,d);
                    bubbles=fade*stern*(1.-smoothstep(.26,.93+.105*d,x));
                    height+=fade*(.124*bow+.063*train)+bubbles*.044*sin(3.2*d-5.*_Sail.z);
                    foam=max(foam,fade*(bow+.3*saturate(train)));
                }
                return float3(height,foam,bubbles);
            }
            #endif
            struct VS
            {
                float4 pos:SV_POSITION;
                float3 world:TEXCOORD0;
                #if defined(SAILING)
                float2 wash:TEXCOORD1;
                float2 tilt:TEXCOORD2;
                #endif
            };
            VS vert(float4 position:POSITION)
            {
                VS v;
                v.world=TransformObjectToWorld(position.xyz);
                #if defined(SAILING)
                float3 water=passage(v.world.xz,v.tilt);
                v.world.y+=water.x;
                v.wash=water.yz;
                #endif
                v.pos=TransformWorldToHClip(v.world);
                return v;
            }
            half4 frag(VS v):SV_Target
            {
                float t=_Time.y;
                float3 ray=_WorldSpaceCameraPos-v.world;
                float dist=length(ray);
                float2 p=v.world.xz;
                if(dryVault(v.world))discard;
                float depth=max(0,SAMPLE_TEXTURE2D(_BayDepth,sampler_BayDepth,p*_BedScale+.5).r*5.-1.);
                float offshore=SAMPLE_TEXTURE2D(_ContinentalDepth,sampler_ContinentalDepth,p*_ContinentalScale+.5).r;
                depth=lerp(depth,max(0,offshore*9.-1.),smoothstep(181.,189.,max(abs(p.x),abs(p.y))));
                float ripple=noise2(p*float2(.62,2.35)+float2(.29,-.66)*t);
                float wave=noise2(p*.24+float2(-.06,.22)*t);
                float surface=wave*.38+ripple*.62;
                if(_WorldSpaceCameraPos.y<-.05 && !dryVault(_WorldSpaceCameraPos))
                {
                    float lit=saturate(-ray.y/dist);
                    half3 back=lerp(half3(.008,.11,.24),half3(.18,.91,.96),lit*lit);
                    return half4(back*(.65+surface*.64)*_Daylight.a,1);
                }
                float shoreLine=abs(sin(8.*depth+t*1.7-ripple*2.2));
                float foam=1.-smoothstep(.045,.16,depth+.21*(wave-.5));
                foam+=smoothstep(.93,1.,shoreLine)*saturate(1-depth*.91)*.72;
                half3 color=lerp(half3(.05,.93,.76),half3(.009,.40,.54),smoothstep(.1,2.1,depth));
                color=lerp(color,half3(.012,.22,.43),smoothstep(1.8,4.,depth)*.80);
                color+=half3(.03,.19,.18)*(surface-.40);
                // Keep specular sparkles small, even when looking low across the water.
                float glitter=noise2(p*float2(3.7,8.9)+float2(1.25,-.71)*t);
                float glint=smoothstep(.755,.918,.61*surface+.39*glitter)*(.49+.29*sin(p.x*2.4+t));
                float rim=pow(1.-saturate(ray.y/dist),5.);
                color=lerp(color,half3(.21,.68,.94),rim*.47);
                color+=half3(.98,1,1)*(foam+glint*1.9);
                color+=smoothstep(.88,.988,glitter)*(.13+.42*wave)*half3(.82,1,.96);
                // The buried spur and groove extends beyond the break
                // in the cove. A few pools read through the shallows. Do
                // this before the mobile swimmer, sail and wake contributions.
                if(abs(p.x+580.)<113. && p.y>361. && p.y<474.)
                {
                    float2 q=p-float2(-570.,428.);
                    float falloff=(1.-smoothstep(74.,113.,abs(q.x+10.)))*
                        smoothstep(-67.,-39.,q.y)*(1.-smoothstep(19.,46.,q.y));
                    float2 stone=q+float2(.88,.41)*ripple;
                    float karst=noise2(stone*float2(.105,.19))+
                        .51*noise2(stone*float2(.235,.328))+
                        .18*noise2(stone*float2(.84,.96));
                    float bar=1.-smoothstep(9.,47.,abs(q.y)+.074*abs(q.x));
                    float scatter=smoothstep(.63,1.126,karst)*bar;
                    float bright=1.-smoothstep(.14,1.95,depth);
                    float shallow=saturate(bright+.36*bar+.263*scatter);
                    half3 tint=lerp(half3(.014,.173,.361),half3(.009,.553,.65),saturate(.37+bar*.73-.3*karst));
                    tint=lerp(tint,half3(.31,.913,.774),shallow*shallow);
                    tint*=1.-scatter*half3(.64,.55,.38);
                    // Foam and glints follow the actual shoreline, not the
                    // mottled shadows from the seabed. The wave skirts thin
                    // to a ragged edge as they cross the limestone shelf.
                    float waveTop=1.-smoothstep(.038,.145,abs(sin(depth*5.-t*1.1+wave+glitter*.47)));
                    float fringe=waveTop*(1.-smoothstep(.45,1.32,depth))*smoothstep(.31,.73,ripple);
                    tint+=half3(.095,.211,.224)*(surface-.413);
                    tint+=half3(.92,.98,1.)*(.73*foam+.56*fringe+glint*2.06);
                    tint+=half3(.49,.72,.99)*rim*.31;
                    color=lerp(color,tint,.882*falloff);
                }
                float r=distance(p,_Swimmer.xy);
                float wake=sin(15.*r-7.*t+4.6*ripple+3.*wave);
                color+=half3(.28,.49,.42)*_Swimmer.z*smoothstep(.8,1.,wake)*(1.-smoothstep(.35,1.32+_Swimmer.w*.17,r));
                float3 normal=normalize(float3((surface-.49)*.206,1.,(glitter-.5)*.14));
                #if defined(SAILING)
                normal=normalize(normal+float3(v.tilt.x,0,v.tilt.y));
                float grazing=1.-saturate(dot(normal,ray/dist));
                float nearSea=1.-smoothstep(17.,34.,distance(p,_Sail.xy));
                float shadow=length(float2(dot(p-_Sail.xy,_Course.xy)*.4,dot(p-_Sail.xy,float2(_Course.y,-_Course.x))));
                color*=1.-.43*(1.-smoothstep(.62,1.47,shadow));
                float skyTint=saturate(.40+1.9*v.tilt.x-2.8*v.tilt.y+.48*(ripple-.5));
                color*=lerp(1.,.72+.54*skyTint,nearSea);
                color+=nearSea*.16*skyTint*skyTint*half3(.23,.58,.85);
                color=lerp(color,half3(.47,.82,1.),nearSea*.63*pow(grazing,3.));
                float eddy=noise2(p*2.7+float2(.61*t,-.48*t)+2.*ripple);
                float froth=noise2(p*9.2+.91*t+eddy*2.8);
                float lace=.46*eddy+.34*froth+.20*glitter;
                float frothMask=v.wash.x+.63*v.wash.y;
                float spume=smoothstep(.60,1.20,frothMask*(.30+1.41*lace));
                color=lerp(color,half3(.18,.72,.74),saturate(.48*v.wash.y+.26*v.wash.x+.15*spume));
                color=lerp(color,half3(.88,.985,1.)*(.90+.23*froth),spume);
                foam+=spume;
                #endif
                // Wind shelter. The same bathymetry and swimming wake are used
                // here as out at sea. Reflect the high walls and sliver of sky.
                if(abs(p.y+768.)<41. && abs(p.x-546.)<39.)
                {
                    float3 reflected=reflect(-normalize(ray),normal);
                    float2 dir=reflected.xz;
                    float2 crest=p+dir*min(38.,13./max(.35,abs(ray.y/dist)));
                    float shade=smoothstep(5.,25.,abs(crest.y+768.)+wave*6.);
                    float2 axis=_GladeWing.zw;
                    float2 crossAxis=float2(-axis.y,axis.x);
                    float2 off=p-_GladeWing.xy;
                    float width=abs(dot(off,crossAxis));
                    float keel=abs(dot(off,axis)+.48*width);
                    float fin=(1.-smoothstep(.36,1.57,keel+.12*width))*(1.-smoothstep(3.8,5.43,width));
                    float2 echo=p+dir*11.+(ripple-.5)*.51-_GladeWing.xy;
                    float image=(1.-smoothstep(.53,1.08,abs(dot(echo,axis))+.19*abs(dot(echo,crossAxis))));
                    float2 rings=float2(length(p-_GladeKites.xy),length(p-_GladeKites.zw));
                    float2 lens=smoothstep(.86,1.,sin(12.*rings-t*9.+.26*wave))*(1.-smoothstep(.47,2.9,rings));
                    half3 river=lerp(half3(.077,.63,.38),half3(.004,.165,.112),saturate(depth*.46));
                    river=lerp(river,lerp(half3(.53,.78,.76),half3(.025,.129,.092),shade),.13+.64*rim);
                    river*=1.-.42*fin-.29*image;
                    river+=.37*dot(lens,_GladeSkim.xy)+foam*.67+.063*(surface-.52);
                    float2 spray=float2(distance(p,float2(562.,-757.)),distance(p,float2(562.,-779.)));
                    river+=.31*dot((1.-smoothstep(.9,4.,spray)),smoothstep(.4,1.,sin(spray*6.-t*4.+ripple*1.2)));
                    float gap=distance(p,_GladeSplash.xy)-.39-1.52*_GladeSplash.z+.18*(glitter-.5);
                    river+=_GladeSplash.w*(1.-smoothstep(.2,2.,_GladeSplash.z))*exp2(-7.*gap*gap)*(.18+.12*sin(16.*gap));
                    float mirrored=noise2(crest*float2(.1,.32)+.49*ripple);
                    float border=smoothstep(4.,20.,abs(crest.y+768.)+4.*wave);
                    river=lerp(river,half3(.026,.144,.072),.36*border*mirrored);
                    // The two tilted cataracts share a plane. Trace both reflected
                    // ribbons here without rendering the whole forest a second time.
                    float planeFall=reflected.x-.302*reflected.y;
                    float fallRay=(562.-p.x)/max(.001,planeFall);
                    float fallY=fallRay*reflected.y;
                    float fallArc=abs(p.y+768.+fallRay*reflected.z);
                    float fallEdge=abs(fallArc-11.-.157*fallY+.45*(wave-.5));
                    float cascadeMask=step(.01,planeFall)*step(.01,fallRay)*(1.-smoothstep(7.2,9.2,fallY))*smoothstep(0.,.7,fallY)*(1.-smoothstep(.32,1.54,fallEdge));
                    river=lerp(river,half3(.63,.9,.81),cascadeMask*(.12+.3*glitter));
                    color=lerp(color,river,.91);
                }
                float shine=dot(reflect(-ray/dist,normal),_SunVector.xyz);
                color+=half3(1,.88,.53)*pow(saturate(shine),136)*1.37;
                color*= _Daylight.a;
                color=lerp(color,unity_FogColor.rgb,smoothstep(90.,1280.,dist));
                return half4(color,saturate(.48+depth*.24+rim*.10+foam+glint));
            }
            ENDHLSL
        }
    }
}
