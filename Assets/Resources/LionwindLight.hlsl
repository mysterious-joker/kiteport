// Local bounce and patina in metres from the sword court.
// Reuse the world sun and the same engraving grain on both sides of doors.
half3 KeepLight(float3 p,half3 lit,half3 dye,half3 n,float3 eye,float dist,float grain,float lampD)
{
    float day=_LightLevel;
    float dusk=saturate((1.-day)*1.7);
    half3 amber=half3(1.,.57,.26);
    half gilt=smoothstep(.18,.49,dye.r-dye.b)*saturate(2.3*dye.g);
    float3 v=normalize(eye);
    float gloss=pow(saturate(dot(n,normalize(v+float3(-.42,.73,-.57)))),18.);
    float2 section=abs(p.xz-float2(0,36));
    if(p.y<-.075 && abs(p.x)<39 && p.z> -12 && p.z<49)
    {
        float fall=saturate(-p.y*.49);
        float nearWell=length((p.xz-float2(-3.,0.))*float2(1.,.85));
        float well=1.-smoothstep(.82,2.52-.22*p.y,nearWell);
        float pool=exp2(-.084*dot(p.xz-float2(0,-2),p.xz-float2(0,-2)));
        float torch=1./(1.+lampD*lampD*.19);
        float flicker=.95+.041*sin(_Time.y*2.19+p.z)+.027*cos(_Time.y*5.);
        float candle=pool*.86+.58*torch+.35*exp2(-.35*abs(p.x-11.7));
        half3 bounced=half3(.19,.24,.39)*(.77+.29*n.y)+candle*flicker*amber;
        bounced+=half3(.71,.91,1.23)*well*(.92+.46*n.y)*day;
        bounced*=.7+.42*grain+.22*dot(n,half3(-.5,.5,-.4));
        half3 cellar=dye*bounced+gilt*amber*(.074+gloss*.64);
        lit=lerp(lit,cellar,fall);
    }
    else if(section.x<30.45 && section.y<12.78 && p.y<17.5)
    {
        float2 cell=float2(frac(p.x/12.+.5)-.5,frac(p.z/12.)-.5)*12.;
        float2 edge=6.-abs(cell);
        float y=p.y-6.*floor(p.y/6.);
        float bounce=saturate((p.z-23.84)*2.);
        float occlusion=.72+.28*smoothstep(0.,.92,min(edge.x,edge.y)+max(y,0.));
        float window=exp2(-.48*abs(p.z-24.))*saturate(.91+.33*cos(p.x*1.57));
        float candle=exp2(-.089*(dot(cell,cell)+(y-2.8)*(y-2.8)));
        float warm=(.31+.88*dusk)*(.36+.29*window+1.5*candle);
        lit=lit*lerp(1.,occlusion,bounce)+dye*warm*amber*bounce;
        lit+=gilt*(.074+gloss*.59)*amber;
        if(abs(n.y)<.31 && dye.r>.43 && p.z<24.)
        {
            float2 joint=frac(float2((p.x+.49*floor(p.y*2.))*.92,p.y*2.));
            float mortar=1.-smoothstep(.002,.026,min(joint.x,joint.y));
            float wash=.1*cos(9.*p.x)+.12*sin(15.*p.x);
            lit*=1.-mortar*.15*saturate(1.-dist/60.)+wash*saturate(grain-.25);
        }
    }
    // Contact along the plinth, side galleries and fire pots.
    if(abs(p.y)<.1)
    {
        float2 stone=p.xz*float2(.54,.74);
        float shade=exp2(-dot(stone,stone))+.51*exp2(-.76*abs(abs(p.x)-22.));
        lit*=1.-saturate(.56*shade);
        float2 urn=float2(abs(p.x)-15.95,abs(abs(p.z+6.)-12));
        lit+=amber*exp2(-.24*dot(urn,urn))*.46*dusk;
    }
    return lit;
}
