Shader "Neral/Swan Spring"
{
    Properties { _WaterClock ("Town time and lamplight", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        ZWrite Off Blend SrcAlpha OneMinusSrcAlpha Cull Off
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Weather.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _WaterClock;
            CBUFFER_END
            float4 _SunVector, _Storm, _AureliaAir;
            struct Stream
            {
                float4 clip:SV_POSITION;
                float3 world:TEXCOORD0;
                float3 normal:TEXCOORD1;
                float3 local:TEXCOORD2;
                float4 dye:TEXCOORD3;
            };
            Stream vert(float4 position:POSITION, float3 normal:NORMAL, float4 dye:COLOR)
            {
                Stream o;
                float t=_WaterClock.x;
                float3 p=position.xyz;
                if(dye.a>.75)
                {
                    float impulse=1.04+1.04*dye.g;
                    float age=frac(t*(4.905/impulse)+dye.r)*impulse/4.905;
                    float azimuth=6.283185*dye.b;
                    p.y+=age*(impulse-4.905*age);
                    p.xz+=float2(sin(azimuth),cos(azimuth))*age*(.36+.32*dye.r);
                    float2 size=normal.xy*float2(.009,.016)*(.74+.57*dye.b);
                    p+=mul((float3x3)UNITY_MATRIX_I_V,float3(size,0));
                }
                else if(dye.a>.25)
                {
                    // Time down each stream is baked from the launch velocity.
                    // Advect surface waves along the accelerating parabola.
                    float pulse=sin(23.*(dye.r-t)+37.*dye.g);
                    float breakup=smoothstep(.63,.91,dye.b);
                    float bead=cos(59.*(dye.r-t)+32.*dye.g);
                    p+=normal*(.0023*pulse+breakup*(.009*bead-.005));
                }
                o.local=p;
                o.world=TransformObjectToWorld(p);
                o.normal=TransformObjectToWorldNormal(normal);
                o.clip=TransformWorldToHClip(o.world);
                o.dye=dye;
                return o;
            }

            half4 frag(Stream i):SV_Target
            {
                float t=_WaterClock.x;
                half lamp=_WaterClock.y;
                float3 delta=_WorldSpaceCameraPos-i.world;
                float rangeToEye=length(delta);
                float3 eye=delta/max(.001,rangeToEye);
                half3 hue;
                half opacity;
                if(i.dye.a>.75)
                {
                    hue=half3(.86,1.,1.)*(1.35-.35*lamp);
                    opacity=.9*(1.-smoothstep(12.,36.,rangeToEye));
                }
                else if(i.dye.a>.25)
                {
                    float slide=(i.dye.r-t)*6.+i.dye.g*12.;
                    float breakup=smoothstep(.63,.87,i.dye.b)*(1.-smoothstep(10.,28.,rangeToEye));
                    float bead=cos(59.*(i.dye.r-t)+32.*i.dye.g);
                    float crossWidth=abs(dot(normalize(i.normal),eye));
                    // Rounded shoulders and a narrow neck, rather than a flat cut through the jet.
                    clip(1.07-breakup*(.66+.38*(1.-crossWidth)-bead));
                    float shine=noise2(float2(slide*2.72,i.normal.y*2.4+i.normal.x));
                    float rim=1.-abs(dot(normalize(i.normal),eye));
                    float hot=smoothstep(.57,.87,shine);
                    hue=lerp(half3(.038,.338,.446),half3(.84,1.,1.),saturate(.16+rim*.93+hot*.68));
                    hue+=half3(.13,.18,.19)*sin(slide*4.)*.3;
                    hue*=lerp(half3(1.,1.,1.),half3(.65,.84,1.),lamp);
                    opacity=(.49+.34*rim+.16*hot)*(1.-breakup*(.41-.36*bead));
                }
                else
                {
                    float2 p=i.local.xz;
                    float radius=length(p);
                    // Twelve equally spaced jets. Fold into a 45 degree wedge
                    // and compare just two impact sites, including over seams.
                    float2 wedge=float2(min(abs(p.x),abs(p.y)),max(abs(p.x),abs(p.y)));
                    float d=min(length(wedge-float2(0.,2.16)),length(wedge-float2(1.08,1.870615)));
                    d=lerp(d,abs(radius-.35),i.dye.r);
                    float coarse=noise2(p*4.+t*float2(.35,-.46));
                    float fine=noise2(p*17.+coarse*1.51-t*.85);
                    float phase=44.*d-9.*t+coarse*2.1;
                    float caustic=sin(p.x*16.+coarse*4.+t*1.4)+cos(p.y*17.+coarse*5.+t*1.26);
                    float ring=pow(saturate(.5+.5*sin(phase)),8.)*exp2(-3.46*d);
                    float foam=(1.-smoothstep(.02,.18,d+.13*(fine-.44)))*(.58+.46*coarse);
                    float2 slope=(float2(coarse,fine)-.5)*.29+cos(phase)*.123*exp2(-2.76*d);
                    float3 n=normalize(float3(slope.x,1.,slope.y));
                    float rim=pow(1.-saturate(dot(n,eye)),3.);
                    float spec=pow(saturate(dot(reflect(-eye,n),_SunVector.xyz)),62.);
                    float lampRing=smoothstep(1.9,2.48,radius)+i.dye.r*.45;
                    float tile=1.-smoothstep(.02,.15,abs(caustic));
                    float light=.54+.32*coarse+.18*fine+.11*tile;
                    hue=lerp(half3(.016,.38,.43),half3(.022,.49,.66),lamp)*light;
                    hue+=half3(.17,.43,.54)*rim+half3(.19,.45,.48)*ring;
                    hue+=spec*(1.-lamp)+half3(.055,.15,.09)*lamp*lampRing;
                    // The brightest window is Little Spoon, east across the square.
                    float3 reflected=reflect(-eye,n);
                    float windows=pow(abs(reflected.x),12.)+.58*pow(abs(reflected.z),18.);
                    float band=pow(saturate(1.-abs(reflected.y-.34)),5.);
                    float pane=pow(saturate(.52+.48*sin(46.*(reflected.x+reflected.z))),3.);
                    hue+=half3(1.31,.64,.17)*lamp*windows*band*(.2+.8*pane);
                    hue*=1.-.45*lamp;
                    // A short-lived alignment in wet weather. Stage time freezes with the chime.
                    float glimmer=(1.-smoothstep(.018,.049,abs(_AureliaAir.z-18.33)))*smoothstep(.17,.71,_AureliaAir.x);
                    float2 field=(p+reflected.xz*.45+slope*.18)*3.25;
                    float2 pin=abs(frac(field)-.5);
                    float spark=exp2(-dot(pin,pin)*84.)+.34*exp2(-min(pin.x,pin.y)*29.-max(pin.x,pin.y)*5.);
                    hue+=half3(1.23,1.27,1.49)*spark*glimmer*smoothstep(.52,.79,noise2(floor(field)*.88));
                    hue=lerp(hue,half3(.81,1.,.94),saturate(foam));
                    opacity=saturate(.74+.16*rim+.1*ring+.23*foam);
                }
                half mist=1.-exp(-max(0.,rangeToEye-20.)*(.00131+.00165*_Storm.x));
                return half4(lerp(hue,unity_FogColor.rgb,mist),opacity);
            }
            ENDHLSL
        }
    }
}
