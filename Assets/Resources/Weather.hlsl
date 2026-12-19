float hash(float2 p)
{
    float3 a=frac(p.xyx * float3(.1031,.1030,.0973));
    a += dot(a,a.yzx+33.33);
    return frac((a.x+a.y)*a.z);
}
float noise2(float2 p)
{
    float2 f=frac(p); f=f*f*(3.-2.*f);
    p=floor(p);
    return lerp(lerp(hash(p),hash(p+float2(1,0)),f.x),lerp(hash(p+float2(0,1)),hash(p+1),f.x),f.y);
}
