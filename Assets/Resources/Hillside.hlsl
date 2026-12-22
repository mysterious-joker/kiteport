// Dappled indirect light across the connected valley. Evaluated in metres
// so crowns, floors and the stone under the approaches agree during flight.
float orchardVeil(float3 p){
    return max(1.-smoothstep(68.,122.,length((p.xz-float2(222.,-421.))*float2(.93,1.05))),1.-smoothstep(83.,153.,length((p.xz-float2(523.,-795.))*float2(.91,1.07))))
           *(1.-smoothstep(30.,67.,p.y));
}
half3 GroveLight(float3 p,half3 c,float d,float day,float3 dir){
    float grove=orchardVeil(p);
    if(p.y>122. && p.x>700. && p.x<985. && p.z> -1490. && p.z< -1000.){
        float bank=smoothstep(135.,195.,p.y)*(1.-smoothstep(935.,985.,p.x))*smoothstep(.34,.74,noise2(p.xz*.014+_Time.y*.024));
        c*=lerp(half3(1,1,1),half3(.63,.68,.83),bank);
    }
    if(p.x< -877. && p.x> -1180. && p.z< -490. && p.z> -670.){
        float strip=1.-smoothstep(7.,58.,abs(p.z+560.));
        float lateral=p.x*.38;
        float night=strip*(1.-smoothstep(.12,.79,day))*(1.-smoothstep(6.,23.,p.y));
        float spill=pow(saturate(sin(lateral)*.5+.5),3.)*.23;
        half3 sign=lerp(half3(.37,.12,.72),half3(.16,.82,1),.5+.5*sin(p.x*.054));
        c+=sign*night*spill*(.36+c);
    }
    if(p.x>905. && p.z< -410. && p.z> -840. && p.x<1420.){
        float hot=smoothstep(905.,1010.,p.x)*(1.-smoothstep(1250.,1420.,p.x))*smoothstep(-840.,-708.,p.z)*(1.-smoothstep(-523.,-410.,p.z));
        float updraft=noise2(.039*p.xy+float2(.01,-.19)*_Time.y);
        float ash=(1.-exp(-d*.003))*hot*(.57+.29*updraft);
        c=lerp(c,half3(.65,.37,.245)*day,ash);
    }
    if(abs(p.x-4.)<104. && p.z> -413. && p.z<74.){
        float verge=max(1.-smoothstep(39.,74.,length(p.xz-float2(0.,-348.))),1.-smoothstep(29.,53.,length(p.xz-float2(21.,13.))));
        if(verge>.001){
            float2 st=p.xz-dir.xz*(p.y-11.)/max(.41,dir.y);
            float cloud=noise2(.039*st+float2(-.038,.025)*_Time.y);
            c*=lerp(half3(1,1,1),half3(.68,.77,.93),verge*saturate(day)*smoothstep(.51,.88,cloud));
        }
    }
    if(grove<.003)return c;
    float2 uv=p.xz-dir.xz*(p.y-24.)/max(.42,dir.y);
    float2 drift=float2(-.17,.061)*_Time.y;
    float haze=saturate(1.-exp(-max(0.,d-14.)*.0046));
    float cover=noise2(uv*.131+drift*.07);
    float leaf=noise2(uv*1.6+drift*.57);
    float beam=smoothstep(.27,.8,.62*cover+.38*leaf);
    float3 tonality=lerp(float3(.53,.68,.76),float3(1.34,1.21,.91),beam);
    float facing=saturate(dot(normalize(p-_WorldSpaceCameraPos),dir));
    half3 air=lerp(half3(.39,.53,.55),half3(.98,.74,.43),facing*facing);
    return lerp(c,lerp(c*tonality,air*day,haze*.74),grove*saturate(day*1.64));
}
