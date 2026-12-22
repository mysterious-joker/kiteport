Shader "Neral/Atelier"
{
    Properties
    {
        [NoScaleOffset] _BaseMap ("Pigment (sRGB)", 2D) = "white" {}
        _BaseColor ("Linear tint", Vector) = (1,1,1,1)
        [Normal] [NoScaleOffset] _BumpMap ("Tangent normal", 2D) = "bump" {}
        _BumpScale ("Normal strength", Range(0,2)) = 1
        _Roughness ("Roughness", Range(0,1)) = .55
        _Metallic ("Metallic", Range(0,1)) = 0
        [Enum(Cloth,0,Skin,1,Hair,2,Eyes,3,Metal,4)] _Kind ("Surface", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Cull Off
        ZWrite On

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseColor;
            float _BumpScale, _Roughness, _Metallic, _Kind;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "Portrait"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex PortraitVertex
            #pragma fragment PortraitFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
            float4 _Storm, _ExplorerFoot, _Headlights;
            float _LightLevel, _CameoLantern;

            struct PortraitVaryings
            {
                float4 clipPos : SV_POSITION;
                float3 relative : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                half3 tint : COLOR;
                #if defined(_ADDITIONAL_LIGHTS_VERTEX)
                    half3 localLight : TEXCOORD3;
                #endif
            };

            PortraitVaryings PortraitVertex(float3 positionOS : POSITION, float3 normalOS : NORMAL,
                                             float2 uv : TEXCOORD0, half4 paint : COLOR)
            {
                PortraitVaryings o;
                float3 p = TransformObjectToWorld(positionOS);
                o.clipPos = TransformWorldToHClip(p);
                o.relative = p - _WorldSpaceCameraPos;
                o.normalWS = TransformObjectToWorldNormal(normalOS);
                o.uv = uv;
                // Merged flat pieces keep their individual Blender pigments in linear COLOR.
                o.tint = paint.rgb * _BaseColor.rgb;
                #if defined(_ADDITIONAL_LIGHTS_VERTEX)
                    o.localLight = VertexLighting(p, o.normalWS);
                #endif
                return o;
            }

            // Deforming meshes supply only positions, normals, UV0 and linear color.
            // Rebuild the frame from the current pose, including mirrored UV islands.
            // Pieces without UVs have a zero frame and retain their smooth normal.
            float3 BrushNormal(float3 p, float2 uv, float3 n, out float3 fibre)
            {
                float3 px = ddx(p), py = ddy(p);
                float2 ux = ddx(uv), uy = ddy(uv);
                float hand = sign(ux.x * uy.y - uy.x * ux.y);
                float3 t = (px * uy.y - py * ux.y) * hand;
                float3 b = (py * ux.x - px * uy.x) * hand;
                t -= n * dot(t,n);
                t *= rsqrt(max(dot(t,t), 1e-24));
                float3 perpendicular = cross(n,t);
                fibre = perpendicular * sign(dot(perpendicular,b));
                half4 normalSample = SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv);
                float3 ts = UnpackNormalScale(normalSample, _BumpScale);
                return SafeNormalize(n * max(ts.z,.01) + t * ts.x + fibre * ts.y);
            }

            half4 PortraitFragment(PortraitVaryings i) : SV_Target
            {
                float3 p = i.relative + _WorldSpaceCameraPos;
                float dist = length(i.relative);
                half3 view = SafeNormalize(-i.relative);
                float3 normalWS = SafeNormalize(i.normalWS);
                normalWS *= dot(view,normalWS) < 0 ? -1. : 1.;
                float3 fibre;
                half3 n = BrushNormal(i.relative, i.uv, normalWS, fibre);
                half3 albedo = i.tint * SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb;
                half skin = 1. - saturate(abs(_Kind - 1.));
                half hair = 1. - saturate(abs(_Kind - 2.));
                half eye = 1. - saturate(abs(_Kind - 3.));
                half metal = saturate(_Metallic);
                half jewellery = step(3.5,_Kind);
                half facing = saturate(dot(n,view));
                half nearView = 1. - smoothstep(1.6,5.8,dist);
                half day = _LightLevel > 0. ? saturate(_LightLevel) : 1.;
                half room = _CameoLantern;
                half wallFill = 0.;
                // A shop window can frame a passer-by and an indoor subject together.
                // Evaluate the same storefront planes as Cameo on the mesh side.
                if(abs(p.x) < 52. && p.z > -384. && p.z < -292. && p.y < 10.)
                {
                    float wall = p.z < -331. ? abs(p.x)-8. : (p.x > 0. ? p.x-30. : -p.x-29.);
                    room = smoothstep(-.3,.86,wall);
                    wallFill = exp2(-.61 * abs(wall));
                }
                half rain = _Storm.x * (1.-_Storm.y) * (1.-room);
                half rough = clamp(_Roughness * (1. - .23*rain),.12,1.);
                half3 sky = lerp(half3(.58,.66,.78), half3(.57,.49,.41),room);
                half3 ground = lerp(half3(.285,.237,.21), half3(.47,.52,.59),_Storm.y * (1.-room));
                half3 ambient = lerp(ground, sky, .50 + .48*n.y) * day;
                ambient += half3(.34,.205,.118) * room * (.67+.33*n.y);
                ambient += half3(.16,.092,.044) * wallFill * (.74+.26*n.y);

                Light sun = GetMainLight(TransformWorldToShadowCoord(p,false),true,false);
                half nl = dot(n, sun.direction);
                half3 key = sun.color * sun.shadowAttenuation * sun.distanceAttenuation;
                // Soft red scatter at the terminator. The iris and face paint already
                // carry fine ambient shading, so keep a broad diffuse lobe over them.
                half3 wrap = lerp(half3(.075,.075,.075), half3(.34,.235,.185), skin);
                half3 light = ambient + .66 * key * saturate(wrap + (1.-wrap)*nl);
                half3 softBox = SafeNormalize(view + half3(.52,.63,.16));
                half softFacing = saturate(.30 + .70 * dot(n,softBox));
                light += half3(.99,.927,.89) * (.12+.14*nearView) * softFacing * (.28+.72*day);
                half3 fill = half3(.87,.836,.82)*day + half3(.23,.145,.096)*room;
                light = lerp(light, fill, (.35*skin + .50*eye) * (.70+.30*nearView));
                light += skin * half3(.19,.048,.024) * saturate(-nl) * day * (1.-facing);
                #if defined(_ADDITIONAL_LIGHTS)
                    int count = GetAdditionalLightsCount();
                    for(int k=0; k<count; ++k)
                    {
                        Light lamp = GetAdditionalLight((uint)k, p);
                        light += lamp.color * lamp.distanceAttenuation * saturate(.15+.85*dot(n,lamp.direction));
                    }
                #elif defined(_ADDITIONAL_LIGHTS_VERTEX)
                    light += i.localLight;
                #endif
                if(_Headlights.z > .01 && dist < 60.)
                {
                    float2 delta = p.xz - _ExplorerFoot.xz;
                    float ahead = dot(delta,_Headlights.xy);
                    float offset = abs(dot(delta,_Headlights.yx*float2(-1.,1.)));
                    float cone = 1.-smoothstep(.28,.58,abs(offset-.84)/(max(0.,ahead)+.15));
                    float beam = cone*smoothstep(1.45,4.,ahead)*(1.-smoothstep(5.,36.,ahead));
                    beam *= 1.-smoothstep(1.,5.,abs(p.y-_Headlights.w));
                    light += half3(1.4,1.57,1.75)*beam*_Headlights.z*saturate(.36-.64*dot(n.xz,_Headlights.xy));
                }

                half3 h = SafeNormalize(view + sun.direction);
                half ndh = saturate(dot(n,h));
                half edge = pow(1.-facing,4.);
                half shine = exp2((ndh-1.) * lerp(240.,12.,rough));
                half3 dye = albedo * (1. - .075*rain*saturate(1.-skin-eye-metal));
                half3 color = dye * light * (1. - .86*metal);
                // Wide bounce from snow or warm plaster, plus a restrained corneal catchlight.
                color += dye * day * (skin * .105 + eye * .13) * nearView;
                half3 glintDir = SafeNormalize(view + half3(-.35,.58,.08));
                color += eye * (.38+.62*day) * .49 * exp2((saturate(dot(n,glintDir))-1.)*460.);
                half gloss = (.008+.04*(1.-rough)*(1.-rough)+.024*rain)*(1.-.71*hair)+.29*eye;
                color += key * lerp(gloss.xxx,albedo*1.45,metal) * shine * saturate(nl*4.);
                half3 reflected = reflect(-view,n);
                half3 env = lerp(ground,sky,smoothstep(-.21,.27,reflected.y))*day;
                env += room*half3(.26,.135,.05);
                color += albedo*metal*env*(1.45-.45*rough);
                color += jewellery*albedo*metal*.40*exp2(-58.*reflected.y*reflected.y)*day;
                color += env * edge * (.022+.11*eye+.15*metal+.017*rain);
                if(hair > .5)
                {
                    // V follows the combed locks. Broad highlights cross their grain.
                    half slant = dot(fibre,h) - .075;
                    half sheen = exp2(-slant*slant*(71.-43.*rough))*saturate(dot(fibre,fibre));
                    half3 strand = half3(.052,.038,.028) + .15*albedo;
                    color += strand*sheen*(.30*day + .70*key)*(.18+.82*ndh)*(1.+.47*rain);
                }

                // Match other Neral characters, including the dry chambers below sea level.
                float3 cam = _WorldSpaceCameraPos;
                if(cam.y < -.05 && !(abs(cam.x-620.)<70. && cam.z>493. && cam.z<660.))
                    color = color*half3(.64,.93,1.04) + half3(.015,.057,.073);
                half peak = max(color.r,max(color.g,color.b));
                if(peak>.79) color *= (.79+.21*(1.-exp2(-6.*(peak-.79))))/peak;
                half mist = 1.-exp(-max(0.,dist-20.)*(.00131+.00165*_Storm.x));
                return half4(lerp(color,unity_FogColor.rgb,max(mist,smoothstep(965.,1520.,dist))),1.);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex AtelierShadow
            #pragma fragment ShadowFragment
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float3 _LightPosition;
            float4 AtelierShadow(float3 p : POSITION, float3 n : NORMAL) : SV_POSITION
            {
                float3 world = TransformObjectToWorld(p);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 l = normalize(_LightPosition-world);
                #else
                    float3 l = _LightDirection;
                #endif
                float3 biased = ApplyShadowBias(world,TransformObjectToWorldNormal(n),l);
                return ApplyShadowClamping(TransformWorldToHClip(biased));
            }
            half4 ShadowFragment() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex AtelierDepth
            #pragma fragment DepthFragment
            float4 AtelierDepth(float3 p : POSITION) : SV_POSITION { return TransformObjectToHClip(p); }
            half4 DepthFragment(float4 clipPos : SV_POSITION) : SV_Target { return clipPos.z; }
            ENDHLSL
        }
    }
}
