// Material IDs match FinishID. One filtered normal, reflectance and roughness sample.
TEXTURE2D_ARRAY(_AureliaMaps); SAMPLER(sampler_AureliaMaps);
float4 _NeighbourFeet[4];
float _NeralCampGlow;
float4 _Packet;
TEXTURE2D(_Worktops); SAMPLER(sampler_Worktops);
TEXTURE2D(_AureliaContact); SAMPLER(sampler_AureliaContact);

void TownFinish(int id,float distanceToCamera,float2 uv,float3 p,inout half3 n,half3 t,half3 b,
                inout half3 base,out float rough,out float metal)
{
    // The position, direction and kind of the piece stay independent of its paint.
    int slice=0;
    float2 period=1.25;
    if(id==1){slice=1;period=float2(2.1,.45);}
    if(id==3){slice=2;period=1.8;}
    if(id==4||id==11||id==15){slice=3;period=.24;}
    if(id==5||id==17){slice=4;period=.14;}
    if(id==6){slice=5;period=.1;}
    if(id==7||id==8){slice=6;period=.75;}
    if(id==9||id==16||id==14){slice=7;period=.28;}
    if(id==10){slice=2;period=.12;}
    float2 scaled=uv/period;
    half4 grain=SAMPLE_TEXTURE2D_ARRAY(_AureliaMaps,sampler_AureliaMaps,scaled,slice);
    half2 bump=(grain.rg*2.-1.)*(id==1?.42:id==3?.48:.76);
    n=SafeNormalize(n*sqrt(saturate(1.-dot(bump,bump)))+t*bump.x+b*bump.y);
    rough=clamp(grain.a+(id==1?.104:0.),.11,.92);
    base*=max(.29,1.+(grain.b-.5)*(id==3?.71:id==1?.89:id==10?.95:1.38));
    metal=(slice==3)?.94:0.;
    if(id==4)base=lerp(base,half3(.90,.57,.21),.21);
    if(id==14)rough*=.63;
    if(id==17)rough=.085;
    if(id==7 || id==2 || id==3 || id==13){
        float2 scale=(p.xz+p.y*float2(.63,.72));
        float age=noise2(scale*1.36)*.64+noise2(scale*4.9)*.36;
        base*=.836+.266*age;
        if(id==7)base*=.73;
        if(id==13){
            // Lampblack in the worn path, mineral staining near downspouts.
            half wear=1.-smoothstep(.4,4.,min(abs(p.x),abs(p.z+318)));
            rough-=wear*.13;
            float drain=smoothstep(5.6,6.7,abs(p.x))*(1.-smoothstep(7.,8.7,abs(p.x)));
            half moss=drain*smoothstep(.48,.82,age);
            base*=lerp(half3(.87,.9,.93),half3(.26,.49,.21),moss);
        }
    }
}

float lobe(float3 v){return rcp(1.+dot(v,v));}
float2 facade(float2 dir,float2 v){return float2(dir.y*v.x-dir.x*v.y,dot(dir,v));}

half3 StreetLight(float3 p,half3 n,half3 view,half3 c,Light sun,int id,float d,float rough,float metal)
{
    float2 dir=_StreetDoor.zw;
    float2 a=facade(dir,p.xz-_StreetDoor.xy);
    float h=p.y-_RoomBox.z;
    float w=_RoomBox.x,len=_RoomBox.y;
    float inside=_RoomBox.w*smoothstep(-.04,.37,a.y)*(1.-smoothstep(len-.22,len+.03,a.y))*
        (1.-smoothstep(w-.17,w+.06,abs(a.x)))*(1.-smoothstep(4.22,4.72,h));
    half3 reflected=reflect(-view,n);
    half3 sunDir=sun.direction;
    half day=_AureliaAir.w,blue=_AureliaAir.y,evening=1.-day;
    half up=saturate(n.y*.5+.5);
    half3 sky=lerp(half3(.15,.127,.118),half3(.365,.494,.636),up);
    half3 fill=sky*(.23+.77*day)+half3(.075,.037,.016)*day*(1.-up);
    half3 env=lerp(half3(.135,.098,.073),half3(.59,.78,1.),smoothstep(-.15,.37,reflected.y))*(.16+.84*day);
    float visibleWindow=0, lamp=0, contact=1, wet=0;
    if(inside>.001){
        // Two sash bays on the front and paired or triple windows along the side walls.
        float wx=(w+1.4)*.5;
        float gap=min(1.58,(w-2.)*.5);
        float spacing=len/(len>14.?3.:2.);
        float front=length(float3(max(0.,abs(abs(a.x)-wx)-gap),a.y,h-1.99));
        float side=length(float3(w-abs(a.x),max(0.,abs(frac(a.y/spacing)-.5)-.235)*spacing,h-2.02));
        float aperture=exp2(-.51*min(front,side))+.62*exp2(-.67*length(float3(a.x,a.y,h-1.5)));
        float boundary=min(min(w-abs(a.x),len-a.y),a.y);
        contact*=1.-inside*.49*exp2(-5.75*abs(boundary)-3.8*max(h,0.));
        float2 r=facade(dir,reflected.xz);
        float depth=a.y/max(.001,-r.y);
        float2 q=float2(abs(a.x+depth*r.x)-wx,h+depth*reflected.y-1.99);
        float2 delta=abs(q)-float2(gap,1.07);
        float blur=.04+rough*rough*min(depth,8.)*.46;
        float panes=1.-smoothstep(-blur,blur,max(delta.x,delta.y));
        float crossbar=min(abs(q.y-.46),abs(abs(q.x)-gap*.36));
        visibleWindow=step(.001,-r.y)*panes*(.39+.61*smoothstep(.038,.064+blur*.38,crossbar));
        float sideDepth=(w-sign(r.x)*a.x)/max(.001,abs(r.x));
        float2 sidePos=float2((frac((a.y+sideDepth*r.y)/spacing)-.5)*spacing,h+sideDepth*reflected.y-2.);
        float2 frame=abs(sidePos)-float2(spacing*.23,1.);
        float sideBlur=.04+rough*rough*min(sideDepth,8.)*.46;
        visibleWindow=max(visibleWindow,1.-smoothstep(-sideBlur,.1+sideBlur,max(frame.x,frame.y)));
        bool coffee=abs(_StreetDoor.x-30.)<.1;
        bool bakery=abs(_StreetDoor.y+363.)<.1;
        float3 overhead=float3(a.x-(bakery?2.83:0.),h-2.49,a.y-3.61);
        lamp=1.74*lobe(overhead*.85)*(.19+.81*evening);
        if(coffee){
            float3 fixture=float3(abs(a.x)-4.35,h-2.49,a.y-3.10);
            lamp+=1.31*(lobe(fixture*.96)+lobe((overhead-float3(0.,0.,4.99))*.87))*(.22+.78*evening);
        }
        if(bakery)lamp+=(2.48+.13*sin(8.*_Time.y))*lobe((p-float3(16.90,5.6,-362.6))*1.29);
        if(abs(_StreetDoor.x-8.)<.1 && abs(_StreetDoor.y+337.)<.1)
            lamp+=.77*lobe((p-float3(11.62,5.5,-338.1))*1.77);
        lamp+=1.45*lobe((p-float3(-26.71,5.48,-355.11))*1.79);
        lamp+=1.19*lobe((p-float3(-26.11,5.56,-361.72))*1.78);
        half3 bounce=half3(.116,.082,.057)*(.54+.46*day)+half3(.052,.072,.10)*day;
        bounce+=half3(.62,.68,.78)*aperture*(.14+.86*day)*(.96-.24*_Storm.x);
        bounce+=half3(1.,.553,.204)*lamp;
        // Light admitted below the projecting canvas and through one of the two sashes.
        // Use the luminous sky next to the sun for this bounce. URP supplies the hard shadow.
        float2 incoming=facade(dir,sunDir.xz);
        if(incoming.y<-.1 && h<2.35 && a.y<7.){
            float ray=a.y/(-incoming.y);
            float2 sash=float2(abs(a.x+incoming.x*ray)-wx,h+sunDir.y*ray-1.99);
            float edgeY=h+(ray+2.35/(-incoming.y))*sunDir.y;
            float skyGain=1.-smoothstep(.77,1.18,max(abs(sash.x)/(gap+.05),abs(sash.y)));
            skyGain*=1.-smoothstep(2.84,3.49,edgeY);
            float bars=min(abs(sash.y-.54),abs(abs(sash.x)-gap*.36));
            skyGain*=.48+.52*smoothstep(.034,.136,bars);
            if(coffee){
                [unroll]for(int k=0;k<4;k++){
                    float3 toGuest=_NeighbourFeet[k].xyz-p;
                    float ahead=dot(toGuest.xz,sunDir.xz)/max(.05,dot(sunDir.xz,sunDir.xz));
                    float miss=length(toGuest.xz-sunDir.xz*ahead);
                    float reach=sunDir.y*ahead-toGuest.y;
                    skyGain*=1.-.9*step(0.,ahead)*step(ahead,ray+.2)*(1.-smoothstep(.15,.44,miss))*(1.-smoothstep(1.47,1.82,reach));
                }
            }
            bounce+=half3(1.22,.87,.47)*skyGain*day*(1.-.82*_Storm.x)*saturate(dot(sunDir,n)*2.);
        }
        fill=lerp(fill,bounce*(.67+.45*up),inside);
        env=lerp(env,half3(.085,.051,.038)+half3(1.,.62,.31)*lamp*.26+visibleWindow*half3(1.57,1.86,2.14)*(.15+.72*day),inside);

        float height=h-(coffee?1.07:1.01);
        if(abs(height)<.022 && abs(_StreetDoor.x)>=7.99 && (_StreetDoor.y< -330. || coffee)){
            float2 delta=p.xz-float2(coffee?38.6:sign(_StreetDoor.x)*11.61,_StreetDoor.y-(bakery?2.83:0.));
            if(abs(delta.x)<.71 && abs(delta.y)<2.15){
                int row=coffee?4:_StreetDoor.x<0.?3:bakery?0:_StreetDoor.y< -344.?1:2;
                float2 map=(float2(256.5,100.5+200.*row)+delta.yx*110.)/float2(512,1024);
                contact*=1.-.65*SAMPLE_TEXTURE2D_LOD(_Worktops,sampler_Worktops,map,max(0.,log2(max(1.,d*.43)))).r;
            }
        }
        // A saucer and its companion cup occlude the counter even in full skylight.
        if(coffee){
            float2 part=float2(p.x-(p.x<35.25?33.1:37.4),p.z+319.-sign(p.z+319.)*4.35);
            if(abs(h-.799)<.023){
                float2 tray=float2(.37,.44);
                float tea=min(length(part-tray),length(part+tray));
                float bowl=length(part-float2(p.x<35.25?-.04:.04,0.));
                contact*=1.-.76*max(exp2(-86.*tea*tea),exp2(-178.*bowl*bowl));
            }
            if(h<.04){
                float feet=length(abs(part)-float2(.46,.732));
                feet=min(feet,length(float2(abs(abs(part.x)-.91),abs(part.y))-.17));
                contact*=1.-.27*exp2(-81.*feet*feet)-.16*exp2(-dot(part,part)*1.6);
            }
        }
    }
    if(inside<.1 && p.y<7.7){
        float edge=abs(p.x);
        float shop=min(min(abs(p.z+363.),abs(p.z+350.)),abs(p.z+337.));
        float awning=smoothstep(5.42,6.22,edge)*(1.-smoothstep(7.95,8.1,edge))*(1.-smoothstep(5.,5.68,shop));
        awning=max(awning,smoothstep(27.43,28.12,p.x)*(1.-smoothstep(29.9,30.15,p.x))*(1.-smoothstep(6.45,7.,abs(p.z+319.))));
        float lampD=length(float3(edge-7.39,p.y-6.56,abs(shop)-1.79));
        lampD=min(lampD,length(float3(p.x-29.4,p.y-6.56,abs(p.z+319.)-1.79)));
        float laneZ=clamp(round((p.z+367.)/12.63),1.,3.)*12.63-367.;
        float squareZ=clamp(round((p.z+316.42)/7.32),0.,2.)*7.32-316.42;
        lampD=min(lampD,length(float3(edge-4.75,p.y-7.09,p.z-laneZ)));
        lampD=min(lampD,length(float3(edge-5.37,p.y-6.77,p.z-squareZ)));
        float patch=(evening+blue*.5)*2.63/(.76+lampD*lampD*.71);
        fill+=half3(1.,.49,.156)*patch;
        if(_AureliaAir.x>.003 && n.y>.25){
            float puddle=smoothstep(.36,.71,noise2(p.xz*.85)+.17*noise2(p.xz*4.6));
            wet=_AureliaAir.x*(1.-awning)*(.51+.49*puddle)*n.y;
            rough=lerp(rough,.08,wet);
            c*=1.-.38*wet;
            env+=half3(1.,.572,.177)*patch*(.43+1.21*puddle);
            // Reflect a row of actual lamp positions through a rough, broken film of rain.
            if(wet>.08 && reflected.y>.018 && abs(p.x)<8.){
                float2 hit=p.xz+reflected.xz*min(75.,(7.09-p.y)/reflected.y);
                float boundary=clamp(round((hit.y+367.)/12.63),1.,3.)*12.63-367.;
                float pool=clamp(round((hit.y+316.42)/7.32),0.,2.)*7.32-316.42;
                float spread=.12*distance(hit,p.xz)+.48;
                float2 one=float2(abs(hit.x)-4.75,(hit.y-boundary)*.5)/spread;
                float2 two=float2(abs(hit.x)-5.37,(hit.y-pool)*.5)/spread;
                float lamps=exp2(-min(dot(one,one),dot(two,two))*2.14);
                float row=abs(hit.x)-7.5;
                float shopWindow=exp2(-abs(row)*.64)*smoothstep(-371.,-363.,hit.y)*(1.-smoothstep(-338.,-331.,hit.y));
                env+=half3(1.,.45,.14)*(.52+1.42*evening)*(lamps*2.42+shopWindow*.48)*wet;
            }
        }
    }
    float3 diff=p-_ExplorerFoot.xyz;
    contact*=1.-.54*_ExplorerFoot.w*(1.-smoothstep(.02,.42,dot(diff.xz,diff.xz)+abs(diff.y)*.51));
    if(p.y>3.86 && p.y<4.55){
        float2 coord=(p.xz+float2(64.,398.))/128.;
        half foot=SAMPLE_TEXTURE2D_LOD(_AureliaContact,sampler_AureliaContact,coord,max(0.,log2(max(1.,d*.06)))).r;
        contact*=1.-.48*foot*(1.-smoothstep(4.16,4.54,p.y))*up;
    }
    if(d<19. && p.y>3.94 && p.y<4.31 && n.y>.18){
        [unroll]for(int j=0;j<4;j++){
            float3 offset=p-_NeighbourFeet[j].xyz;
            contact*=1.-.62*exp2(-dot(offset.xz,offset.xz)*7.6-abs(offset.y)*3.4)
                            *(1.-smoothstep(243.,360.,_NeighbourFeet[j].w));
        }
    }
    float rim=length(p.xz-float2(0.,-318.));
    if(rim>2.22 && rim<2.92 && abs(p.y-4.68)<.41){
        float wave=sin(p.x*15.+p.z*9.+_AureliaFlow*2.3)+sin(p.z*14.-p.x*3.-_AureliaFlow);
        fill+=half3(.167,.203,.188)*(1.-smoothstep(.04,.32,abs(wave)))*(.36+.64*day);
        rough*=.82;
    }
    // A salt-stained waterline and the reflected skylight of the bay.
    // Keep local dusk bounce independent from the bakery's lamp positions.
    if (p.z>-5. && p.z<58. && p.x>7. && p.x<41.) {
        float cell=abs(frac((p.z+2.85)/6.)-.5)*6.;
        float lamplit=length(float3(p.x-19.7,p.y-4.55,cell));
        float arc=length(float3(p.x-20.75,p.y-12.48,p.z-52.86));
        float f=(evening+.34*blue)*(2.29*lobe(float3(lamplit,0.,0.))+2.3*lobe(float3(arc*.53,0.,0.)));
        fill+=half3(1.,.49,.173)*f+day*half3(.028,.085,.085)*saturate(-n.x);
        if(p.y<1.35 && id!=8){
            float moss=(1.-smoothstep(.06,.86,p.y-.36*noise2(p.xz*3.)));
            c*=lerp(half3(1,1,1),half3(.29,.53,.46),moss);
            rough=lerp(rough,.19,moss);
        }
        contact*=1.-.32*exp2(-4.*abs(p.x-23.27)-6.*abs(p.y-2.31));
    }
    // Light returned by the open roller doors, stove and drying rack.
    // Restrict these short analytic bounces to their own neighbourhoods.
    if (d<65. && p.x< -1496. && p.x> -1551. && p.z> -1071. && p.z< -1054. && p.y<9.34) {
        float3 shed=p-(p.x< -1524.?float3(-1544.,5.12,-1065.8):float3(-1504.,5.12,-1067.6));
        shed.x=abs(shed.x);
        float rack=lobe(float3(shed.x-3.,shed.y-3.68,(shed.z-4.)*.62));
        float amber=lobe(float3(shed.x-2.51,shed.y-2.74,shed.z+.21));
        fill+=half3(1.,.537,.256)*(rack*.89+amber*1.51)*(.33+evening);
        contact*=1.-.42*exp2(-4.2*abs(shed.x-4.67)-4.3*abs(shed.y))*step(.09,shed.z);
    }
    if (d<48. && p.z>530. && p.z<544. && p.x> -1346. && p.x< -1316.) {
        float gleam=lobe(float3(abs(p.x+1339.41)-1.43,p.y-16.84,p.z-534.77));
        float post=lobe(p-float3(-1322.53,16.19,538.01));
        fill+=half3(1.,.476,.135)*(gleam+post)*(.16+evening*2.61);
    }
    if(d<48. && _NeralCampGlow>.0 && p.z< -1372. && p.x< -1270.) {
        float3 ember=float3(-1277.31,16.87,-1381.25)-p;
        float flare=lobe(ember*.82)*_NeralCampGlow;
        fill+=half3(1.,.28,.047)*flare*(.17+saturate(dot(n,SafeNormalize(ember))));
        env+=half3(1.,.24,.054)*flare*.49;
    }
    float gloss=1.-rough;
    half direct=saturate(dot(n,sunDir));
    // Broad penumbra before the hard cast shadow. Restrict the distant
    // shape to the pasture floor. Its swept horns pass over the grass first.
    half cover=0;
    if(p.x>5 && p.x<34 && p.z>44 && p.z<58 && p.y<13.7){
        float2 v=(p.xz-_Packet.xz+float2(6.,1.)*(_Packet.y-p.y)*.131);
        cover=.63*(1.-smoothstep(.54,1.24,length(v/float2(14.,6.4))));
    }
    #ifdef NERAL_PASTURE
    if(p.x>1034 && p.x<1116 && p.z< -1387 && p.z> -1465 && p.y<248.9 && abs(_Overpass.x)<72.){
        float2 offset=p.xz-float2(1075.+_Overpass.x,-1424.);
        float2 jaw=offset-float2(12.,0.);
        float body=length(offset/float2(13.7,7.3));
        float muzzle=length(jaw/float2(6.8,3.7));
        float horn=length(float2((jaw.x-5.4+.086*(abs(jaw.y)-7.)*(abs(jaw.y)-7.))*.62,jaw.y*.074));
        cover=.71*(1.-smoothstep(.72,1.19,min(body,min(muzzle,horn))));
    }
    #endif
    half3 sunlit=sun.color*min(sun.shadowAttenuation,1.-cover);
    float fresnel=pow(saturate(1.-dot(n,view)),5.);
    float3 F=lerp(.04,c,metal);
    F=lerp(F,1.,fresnel*(1.-.53*rough));
    float exponent=clamp(2./max(.002,rough*rough*rough*rough)-2.,3.,620.);
    half glint=pow(saturate(dot(n,SafeNormalize(view+sunDir))),exponent);
    half3 lit=c*(1.-metal*.88)*(fill+sunlit*direct*.76);
    lit+=sunlit*direct*F*min(6.,glint*(exponent+2.)*.036);
    lit+=env*F*(.05+.95*gloss*gloss)*(1.+wet*1.45);
    lit+=visibleWindow*gloss*gloss*(.35*metal+.16*(id==5))*day;
    if(id==8)lit+=c*sunlit*(.16+.56*saturate(dot(-n,sunDir)));
    if(id==6)lit+=c*.089*day*fresnel;
    if(id==12)lit+=c*(.53+evening*1.93);
    if(_Headlights.z>.01 && d<55.){
        float ahead=dot(diff.xz,_Headlights.xy);
        float radius=abs(dot(diff.xz,_Headlights.yx*float2(-1,1)));
        lit+=c*half3(1.6,1.73,1.89)*smoothstep(1.,4.,ahead)*(1.-smoothstep(7.,32.,ahead))*
            (1.-smoothstep(.21,.55,radius/(max(0.,ahead)+.1)))*(1.-smoothstep(1.,4.,abs(p.y-_Headlights.w)))*_Headlights.z;
    }
    if(id==7)lit+=half3(.4,.146,.057)*blue*pow(saturate(.55-.47*n.x),3.);
    lit*=contact;
    // Shoulder on bright plaster, keeping the wall's hue through the roll-off.
    half mx=max(lit.r,max(lit.g,lit.b));
    if(mx>.68)lit*=(.68+.32*(1.-exp(-3.125*(mx-.68))))/mx;
    return lit;
}
