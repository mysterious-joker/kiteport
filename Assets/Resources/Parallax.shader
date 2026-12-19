Shader "Kiteport/Parallax"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background+6" }
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Weather.hlsl"
            float _Era;
            float4 _WorldDisc;
            float4 _Event;
            struct Vert {float4 p:SV_POSITION; float2 uv:TEXCOORD0;};
            Vert vert(float4 p:POSITION)
            {
                Vert o; o.p=float4(p.x,p.y*_ProjectionParams.x,.5,1.);
                o.uv=p.xy*float2(_ScreenParams.x/_ScreenParams.y,1.);return o;
            }
            float2 spin(float2 p,float a){float c=cos(a),s=sin(a);return float2(c*p.x-s*p.y,s*p.x+c*p.y);}
            float fb(float2 p)
            {
                float f=.53*noise2(p);
                p=spin(p,.73)*2.09+53.;f+=.256*noise2(p);
                p=spin(p,.84)*2.1+7.;f+=.126*noise2(p);
                p=p*2.23+4.;f+=.06*noise2(p)+.028*noise2(2.21*p);return f;
            }
            float stars(float2 p,float t,float gate)
            {
                float2 cell=floor(p);
                float rand=hash(cell);
                float2 q=frac(p)-.15-.7*float2(hash(cell+413),hash(cell+37));
                float a=saturate((rand-gate)/(1.-gate));
                return a*a*exp2(-dot(q,q)*lerp(1600.,220.,a))*(.77+.23*sin(34.*rand+t*.58));
            }
            float3 vault(float2 p,float t)
            {
                float2 sky=spin(p,.11+.016*t);
                float2 d=sky+float2(.23*sin(.033*t),.14*cos(.061*t));
                float3 ink=float3(.0008,.0018,.009);
                float2 q=spin(d,.53);
                float cloud=fb(1.28*q+3.4);
                float w=q.y+.46*cloud-.223;
                float gas=fb(4.*q+.9*cloud);
                float dust=fb(11.*q+2.1*gas);
                float lane=exp(-abs(w)*3.47);
                ink+=lane*lerp(float3(.012,.053,.18),float3(.48,.085,.124),cloud)
                    *pow(saturate((gas*.83+dust*.26-.27)*1.7),2.6);
                ink+=float3(.007,.027,.076)*pow(lane,2.)*dust;
                float st=stars(sky*136.,t,.69)*.43+stars(sky*69.,t,.82)+stars(36.*sky,t,.93)*2.2;
                ink+=st*lerp(float3(.32,.67,1),float3(1,.72,.39),gas);
                return ink;
            }
            float3 spiral(float2 xy,float t)
            {
                float2 st=spin(xy,-.36);
                st.y*=2.24;
                float d=length(st);
                st=spin(st,d*2.12-1.5*t);
                float a=atan2(st.y,st.x);
                float g=fb(st*9.2);
                float h=fb(st*27.+g*.6);
                float arms=smoothstep(.12,.96,.5+.44*cos(3.*a+9.*g)+.24*h);
                float lum=exp(-1.68*d)*(arms*arms+.04)*pow(1.6*h,3.);
                float3 gas=lerp(float3(.026,.243,.71),float3(.84,.116,.067),g*g);
                return gas*lum+float3(1.,.66,.32)*(.077/(.018+6.*d*d)+.66*exp(-d*8.))
                    +stars(194.*st,t,.6)*8.*lum;
            }
            // Storms belong to the rotating sphere. The outer cloud deck lags
            // the copper belts, breaking into streamers around each eyewall.
            float2 cyclone(float2 uv,float2 center,float size,float torque,float time)
            {
                float2 d=(uv-center)*float2(.78,1.);
                float r2=dot(d,d)/(size*size);
                float falloff=rcp(1.+r2*r2);
                d=spin(d,torque*falloff*(1.+.025*time));
                return center+d*float2(1.28205,1.);
            }
            float discharge(float2 p,float tick)
            {
                float envelope=exp(-abs(tick)*13.)+.55*exp(-abs(tick-.21)*18.);
                return envelope*exp(-dot(p,p)*22.);
            }
            float3 cloudsOfGas(float2 uv,float day,float t,float gather)
            {
                float2 core=float2(-.26,-.18);
                float2 eye=(uv-core)*float2(.78,1.);
                float r=length(eye);
                float2 wind=cyclone(uv,core,.302,4.8,t);
                wind=cyclone(wind,float2(.68,.37),.207,-4.5,t);
                wind=cyclone(wind,float2(-.82,.49),.183,-3.1,t);
                float shear=.017*sin(wind.y*14.+.43)+.01*cos(wind.y*27.);
                float2 v=wind+float2(shear*t,0.);
                float eddy=fb(v*4.8+3.71);
                float eddy2=noise2(v*14.+eddy*3.);
                float y=v.y+.186*(eddy-.5)+.039*(eddy2-.5);
                float2 deepUV=float2(v.x*2.6,y*14.);
                float deep=fb(deepUV+eddy*.9);
                float ridge=sin(32.*y+deep*4.+.15*t);
                float belt=.28*sin(12.*y+.42)+.11*ridge;
                float mask=smoothstep(.18,.8,deep*.84+.16*eddy+belt);
                float3 vapor=lerp(float3(.008,.021,.078),float3(.058,.365,.445),mask);
                float2 threads=float2(6.*v.x-.046*t,36.*y+deep*2.6);
                float plumes=fb(threads);
                float cloudTop=noise2(threads*2.4+plumes*2.7);
                float fringe=noise2(threads*5.29-.036*t+plumes*2.4);
                float height=.33*deep+.42*plumes+.15*cloudTop+.1*fringe+.087*ridge;
                // Tiny directional offset approximates the broad shadow cast
                // by the high cloud deck on the next layer down.
                float shade=noise2(threads+float2(-.16,.29));
                vapor*=1.-.52*smoothstep(.41,.84,shade);
                float collar=exp(-36.*abs(r-.188+.044*(eddy-.5)));
                float sunlit=smoothstep(.41,.69,height+.12*collar);
                float3 copper=lerp(float3(.48,.14,.05),float3(1.27,.83,.45),plumes);
                float3 cirrus=lerp(copper,float3(1.1,1.,.89),smoothstep(.54,.68,height));
                float3 clouds=lerp(vapor,cirrus,sunlit);
                clouds+=float3(.31,.48,.54)*smoothstep(.52,.81,fringe)*smoothstep(.44,.64,height);
                clouds=lerp(clouds,float3(.042,.012,.03),1.-smoothstep(.013,.079,r));
                float3 lit=clouds*(float3(.023,.049,.095)+1.27*day);
                // Light diffuses through two heights before it reaches the
                // observer. Discharges are local, irregular and asynchronous.
                float beat=frac((t+9.)/6.7)*6.7;
                float burst=discharge(uv-float2(.68,.37),beat-4.99)
                           +discharge(uv-float2(.37,-.46),beat-3.3)
                           +discharge(uv-float2(-.02,.51),beat-1.02);
                float channel=1.-smoothstep(.003,.047,abs((eddy2-.5)+.66*(fringe-.5)));
                lit+=float3(.46,.78,1.46)*burst*(.2+.91*plumes+2.3*channel)*(1.-sunlit*.64);
                // The shock front pushes dense glowing seams towards the cores.
                float compressed=pow(saturate(1.-abs(deep-.51)*4.),4.);
                lit+=float3(1.7,.42,.067)*compressed*gather*(.31+.69*plumes);
                return lit;
            }

            float3 coolingWorld(float2 ll,float3 n,float3 sun,float day,float t,float age)
            {
                // The same ridges persist from magma to dry land. Water fills
                // depressions, then snow gathers above the emerging tree line.
                float2 ground=ll*3.5;
                float silt=fb(ground*1.13+float2(7.24,4.6));
                float rock=fb(ground+1.67*silt);
                float grit=noise2(ll*121.+silt*5.);
                float land=.93*rock+.056*grit+.014*noise2(ll*279.);
                float flood=smoothstep(.265,.622,age);
                float coastLevel=.168+.344*flood;
                float relief=land-coastLevel;
                float coast=smoothstep(-.008,.006,relief);
                float moss=smoothstep(.39,.83,age);
                float3 basalt=lerp(float3(.026,.017,.024),float3(.38,.255,.154),smoothstep(.11,.79,land));
                float3 leaf=lerp(float3(.012,.137,.092),float3(.39,.252,.094),smoothstep(.47,.67,silt));
                float3 earth=lerp(basalt,leaf,moss);
                float peaks=smoothstep(.677,.76,land+.19*pow(saturate(abs(ll.y)),4.));
                earth=lerp(earth,float3(.91,.875,.78),peaks*flood);
                earth=lerp(earth,float3(.58,.421,.216),.6*flood*exp(-64.*abs(relief)));
                earth*=.63+.64*grit;
                float shallows=exp(-27.*abs(relief));
                float3 ocean=lerp(float3(.001,.031,.122),float3(.022,.43,.472),shallows);
                float3 lit=lerp(ocean,earth,coast)*(float3(.021,.038,.066)+1.32*day);
                float reflection=saturate(dot(reflect(float3(0,0,-1),n),sun));
                lit+=float3(.99,.91,.72)*flood*(1.-coast)*(.27*pow(reflection,17.)+.81*pow(reflection,132.));
                float cool=smoothstep(.092,.48,age+.112*(silt-.51));
                float faultGap=abs(.51-rock+.045*(grit-.5));
                float fracture=exp(-faultGap*88.)+.25*exp(-faultGap*24.);
                float lava=(1.-cool)*(.32+2.76*fracture)*(.44+.92*grit);
                lit+=float3(1.29,.247,.031)*lava+float3(1.,.76,.18)*max(0.,lava-1.1);
                float city=pow(saturate(noise2(315.*ll)),18.)*exp(-19.*abs(relief));
                lit+=float3(1.,.53,.19)*coast*smoothstep(.85,1.,age)*(1.-day)*city*3.;
                if(age>.26)
                {
                    float2 cloudUV=cyclone(ll+float2(t*.018,0.),float2(.31,.32),.28,3.4,t*.33);
                    float wind=fb(cloudUV*float2(3.2,7.6)+2.);
                    float lace=fb(cloudUV*float2(10.,19.)+wind*2.52);
                    float cloud=smoothstep(.47,.711,wind*.61+lace*.39)*smoothstep(.26,.73,age);
                    lit=lerp(lit,float3(.89,.935,1.)*(.062+day*1.15),.89*cloud);
                }
                return lit;
            }

            float3 globe(float2 q,float t,float age,float flash,float front)
            {
                float3 n=float3(q,sqrt(saturate(1.-dot(q,q))));
                float3 sun=normalize(float3(-.79,.44,.31));
                float day=saturate(dot(n,sun));
                float2 from=q-float2(-.61,.34);
                float radius=length(from)+.21*abs(from.x)*sin(6.*from.y);
                float gap=radius-2.33*front;
                float turn=smoothstep(0.,.12,front)*(1.-smoothstep(.95,1.,front));
                // A high white lip catches the light. Directly behind it the
                // cloud image curls back into a narrow, colder underside.
                float fold=turn*exp(-abs(gap)*11.);
                float3 axis=n;
                axis.xy+=.153*fold*float2(-1.,.29*sin(from.y*6.));
                axis.xy=spin(axis.xy,-.18);
                axis.yz=spin(axis.yz,-.23);
                axis=normalize(axis);
                float2 ll=float2(atan2(axis.x,axis.z),asin(clamp(axis.y,-1.,1.)));
                float sinceImpact=t-32.;
                ll.x+=sinceImpact*.029;
                float3 lit=0.;
                float solid=smoothstep(.031,.211,age);
                if(solid<1.)
                {
                    float press=saturate(front-smoothstep(.081,.25,age));
                    float2 gasUV=ll;
                    gasUV.y*=1.+.18*press;
                    lit=cloudsOfGas(gasUV,day,sinceImpact,press);
                }
                if(age>.031)
                    lit=lerp(lit,coolingWorld(ll,n,sun,day,sinceImpact,age),solid);
                float haze=pow(1.-n.z,2.75);
                lit+=float3(.126,.56,1.)*haze*(.16+day*1.68);
                if(front>0.)
                {
                    lit*=1.-.45*fold*(1.-smoothstep(-.026,0.,gap));
                    float rim=exp(-60.*abs(gap))*2.64+exp(-11.*abs(gap))*.82;
                    float echo=exp(-85.*abs(gap+.108))*turn;
                    lit+=float3(1,.64,.3)*rim+float3(.13,.54,.93)*echo;
                }
                return lit+flash*float3(1,.81,.51)*exp(-length(from)*4.);
            }
            half4 frag(Vert i):SV_Target
            {
                float2 p=i.uv;float t=_Era;
                float birth=smoothstep(1.9,6.,t);
                // The approach fills the screen. Avoid shading the galaxy
                // behind the globe, particularly during the cooling overlap.
                float2 q=(p-_WorldDisc.xy)/max(.001,_WorldDisc.z);
                float r=length(q);
                bool insideWorld=r<1. && _WorldDisc.z>.001;
                float3 col=0.;
                if(!insideWorld)col=vault(p/(1.+.95*smoothstep(4.,21.,t)),t)*birth;
                if(t<23. && !insideWorld)
                {
                    float reach=length(p);
                    float u=smoothstep(3.4,21.,t);
                    col+=spiral((p-float2(.25-.4*u,.03))/(.046+2.4*u*u),u)*smoothstep(3.,8.,t)*(1.-smoothstep(16.,23.,t));
                    float b=max(0.,t-2.6);
                    col+=float3(1.,.65,.29)*smoothstep(.4,2.6,t)*exp(-reach*(33./(.13+3.*b)))*exp(-b*.58)*8.;
                    col+=float3(.29,.69,1)*exp(-45.*abs(reach-b*.38))*exp(-b*.85)*smoothstep(2.3,2.6,t);
                }
                if(_WorldDisc.z>.001)
                {
                    float air=abs(r-1.);
                    float3 rim=float3(.052,.31,.85)*(.61*exp(-air*34.)+.16*exp(-air*13.))*(.26+saturate(-q.x+q.y));
                    rim+=float3(.83,.74,.51)*exp(-air*173.)*saturate(-q.x+.38*q.y);
                    if(r<1.)col=globe(q,t,_WorldDisc.w,_Event.x,_Event.y);
                    col+=rim;
                    float2 hit=_WorldDisc.xy+float2(-.61,.34)*_WorldDisc.z;
                    float2 ray=spin(p-hit,.37);
                    float tail=abs(ray.y);
                    float lobe=exp(-tail*53.)*.34+exp(-tail*370.)*4.;
                    col+=_Event.z*float3(.7,.94,1.)*lobe*step(ray.x,0.);
                    col+=_Event.x*float3(1.,.89,.64)*(.032/(.001+dot(p-hit,p-hit))+.54*exp(-tail*33.));
                }
                col+=_Event.w*float3(1,.8,.57);
                return half4(1.-exp(-max(0.,col)*1.28),1);
            }
            ENDHLSL
        }
    }
}
