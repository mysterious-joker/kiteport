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
            float3 globe(float2 q,float t,float age,float flash,float front)
            {
                float r2=dot(q,q);
                float3 n=float3(q,sqrt(saturate(1.-r2)));
                float3 sun=normalize(float3(-.79,.44,.31));
                float day=saturate(dot(n,sun));
                float2 ll=float2(atan2(n.x,n.z)+t*.044,asin(clamp(n.y,-1.,1.)));
                float2 v=ll*float2(1.9,5.1);
                float bands=fb(v+fb(2.*ll)*.8);
                float2 swirl=v*float2(1.16,3.94);
                swirl.x+=t*.023;
                swirl.y+=bands*4.5;
                float d=fb(swirl);
                float f=fb(swirl*2.6+d*3.4);
                float3 col=lerp(float3(.009,.033,.12),float3(.06,.36,.46),smoothstep(.2,.72,d));
                col=lerp(col,float3(.98,.6,.26),smoothstep(.42,.81,.62*f+.38*d+.099*sin(13.*bands)));
                col+=.28*smoothstep(.6,.67,f)*float3(1,.91,.76);
                float storm=pow(saturate(.54+.55*sin(t*8.5+floor(ll.x*4.)*34.42)),21.);
                float crack=1.-smoothstep(.002,.015,abs(fb(ll*12.+d*.32)-.53));
                col+=storm*crack*float3(.76,1.17,1.54)*(1.-smoothstep(.09,.6,age));
                if(age>0.)
                {
                    float land=fb(ll*3.4+1.52*fb(4.*ll));
                    float coast=smoothstep(.50,.54,land);
                    float3 rock=lerp(float3(.137,.065,.038),float3(.41,.28,.17),land);
                    float3 grass=lerp(float3(.013,.095,.066),float3(.37,.26,.105),smoothstep(.48,.76,land));
                    float3 earth=lerp(rock,grass,smoothstep(.43,.82,age));
                    earth=lerp(earth,float3(.64,.74,.8),smoothstep(.69,.77,land));
                    earth=lerp(lerp(rock,float3(.002,.055,.154)+.12*pow(land*1.9,8.),smoothstep(.18,.62,age)),earth,coast);
                    float clouds=smoothstep(.45,.7,fb(ll*7.7+float2(t*.047,2.1)+f))*.81;
                    earth=lerp(earth,float3(.85,.9,.93),clouds);
                    col=lerp(col,earth,smoothstep(.03,.42,age));
                    col+=float3(1.,.5,.08)*coast*(1.-clouds)*smoothstep(.75,1.,age)*pow(noise2(310.*ll),21.)*2.;
                }
                float limb=pow(1.-n.z,2.5);
                float3 lit=col*(.045+day*1.25)+limb*float3(.12,.52,1.)*(.27+day*2.1);
                if(front>0.)
                {
                    float2 from=q-float2(-.61,.34);
                    float radius=length(from)+.21*abs(from.x)*sin(6.*from.y);
                    float gap=abs(radius-2.33*front);
                    lit+=(exp(-43.*gap)*2.3+exp(-9.*gap)*.75)*float3(1,.64,.3);
                }
                return lit+flash*float3(1,.81,.51)*exp(-length(q-float2(-.61,.34))*4.);
            }
            half4 frag(Vert i):SV_Target
            {
                float2 p=i.uv;float t=_Era;
                float birth=smoothstep(1.9,6.,t);
                float3 col=vault(p/(1.+.95*smoothstep(4.,21.,t)),t)*birth;
                if(t<23.)
                {
                    float r=length(p);
                    float u=smoothstep(3.4,21.,t);
                    col+=spiral((p-float2(.25-.4*u,.03))/(.046+2.4*u*u),u)*smoothstep(3.,8.,t)*(1.-smoothstep(16.,23.,t));
                    float b=max(0.,t-2.6);
                    col+=float3(1.,.65,.29)*smoothstep(.4,2.6,t)*exp(-r*(33./(.13+3.*b)))*exp(-b*.58)*8.;
                    col+=float3(.29,.69,1)*exp(-45.*abs(r-b*.38))*exp(-b*.85)*smoothstep(2.3,2.6,t);
                }
                if(_WorldDisc.z>.001)
                {
                    float2 q=(p-_WorldDisc.xy)/_WorldDisc.z;
                    float r=length(q);
                    float3 rim=float3(.052,.31,.85)*exp(-abs(r-1.)*29.)*(.5+saturate(-q.x+q.y));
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
