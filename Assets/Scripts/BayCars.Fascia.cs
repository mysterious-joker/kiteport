using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

sealed partial class BayCars
{
    static Material shadow;
    public void Exhibit()
    {
        lamps.SetFloat("_Power",1.82f);
    }
    void ContactShade()
    {
        if(!shadow)
        {
            shadow=new Material(Resources.Load<Shader>("Starling"));
            shadow.SetFloat("_Wet",-2);
        }
        var shade=new BayMesh();
        // The underbody excludes skylight even under a canopy where there
        // is no cast sun shadow. Fade the penumbra outside the tyre patch.
        for(int j=0;j<=32;j++)
        {
            float a=j*PI/16;
            float x=Sign(Sin(a))*Sqrt(Abs(Sin(a)))*halfWidth;
            float z=Sign(Cos(a))*Sqrt(Abs(Cos(a)))*halfLength;
            int k=shade.Point(V(0,.027f,0),Vector3.up,Color.white);
            shade.Point(V(x*.81f,.027f,z*.76f),Vector3.up,Color.white*.914f);
            shade.Point(V(x*1.269f,.027f,z*1.071f),Vector3.up,Color.black);
            if(j>0)
            {
                shade.Tri(k-3,k-2,k+1);
                shade.Quad(k-2,k-1,k+2,k+1);
            }
        }
        shade.Finish("Contact shade",root,shadow,false,false);
    }

    void Intakes(int s)
    {
        int id=spec.id;
        float f=halfLength,y=lines[lines.Length-1].z;
        bool race=spec.Race;
        // Bumper lip, swept cooling ducts and a chrome return that follows
        // the body around the corner instead of ending at the grille.
        Vector3 N(float x,float h,float z=0)=>V(s*x,h,f-z);
        Vector3 Point(float u,float h,float reach=0)=>N(.932f*u,h,.284f*Pow(u,6)-reach);
        for(int k=0;k<16;k++)
        {
            float u=k/16f,v=(k+1)/16f;
            var a=Point(u,.216f,.069f);
            var b=Point(v,.216f,.069f);
            metal.Face(a,b,b-V(0,.028f,.34f),a-V(0,.028f,.34f),graphite);
            Beam(metal,a,b,.024f,race?carbon:chrome);
        }
        if(race)
        {
            for(int k=0;k<13;k++)
            {
                Vector3 Port(float t,bool high)
                {
                    float x=Lerp(.052f,.852f,t);
                    float h=high?.368f+.067f*Sin(t*2.76f):.248f+.023f*Sin(t*3.14f);
                    if(id==8||id==14)h+=high?.046f*(1-Abs(.44f-t)*2):.017f;
                    return Point(x/.932f,h,.007f);
                }
                float u=k/13f,v=(k+1)/13f;
                var a=Port(u,true);var b=Port(v,true);
                detail.Face(a,b,Port(v,false),Port(u,false),black);
                Beam(metal,a,b,.018f,shell);
                Beam(detail,a,Port(u,false),.008f,steel);
            }
            Beam(metal,N(.297f,.255f,-.058f),N(.496f,.458f),.046f,shell);
            Beam(metal,N(.769f,.254f,.049f),N(.898f,.479f,.176f),.046f,shell);
            if(id==7 || id==14)
            {
                // Headlamps wrap up into the wheel arch.
                for(int k=0;k<11;k++)
                {
                    Vector3 Light(int i)=>Surface(f-.217f-i*.051f,3,s)+V(-s*.071f,.021f,0);
                    var a=Light(k);var b=Light(k+1);
                    Beam(detail,a,b,.058f,glass);
                    Beam(leds,a+V(0,.056f,.011f),b+V(0,.056f,.011f),.016f,ice);
                }
            }
            if(id==8||id==14)
            {
                for(int k=0;k<4;k++)
                {
                    Vector3 p=Surface(-axle-.193f+k*.11f,2,s);
                    metal.Box(p+Vector3.up*.023f,V(.143f,.065f,.046f),carbon,Quaternion.Euler(-19,0,0));
                }
            }
            // Lip spoiler and finned heat exchanger.
            for(int k=0;k<10;k++)
            {
                Vector3 Ridge(float t)=>V(t*.871f*s,Belt-.034f+.061f*t,-f+.15f*Pow(t,4));
                Beam(metal,Ridge(k*.1f),Ridge((k+1)*.1f),.027f,carbon);
            }
        }
        else
        {
            for(int k=0;k<11;k++)
            {
                Vector3 Edge(float t,float h)=>Point(.53f+t*.43f,h+.019f*t,.011f);
                var a=Edge(k/11f,.312f);var b=Edge((k+1)/11f,.312f);
                detail.Face(a,b,b+Vector3.up*.184f,a+Vector3.up*.184f,black);
                Beam(metal,a,b,.014f,id==6?champagne:chrome);
                if(id==6 || id==5 || id==4)
                {
                    Beam(metal,a+V(0,.116f,0),b+V(0,.116f,0),.01f,chrome);
                    Beam(metal,a+V(0,.078f,0),b+V(0,.078f,0),.01f,chrome);
                }
            }
            // The saloon's brightwork follows the fender and the door swage.
            for(int k=0;k<35;k++)
            {
                Vector3 A(float t)=>Surface(Lerp(-f+.243f,f-.326f,t),5,s)+V(s*.008f,0,0);
                Beam(metal,A(k/35f),A((k+1)/35f),.009f,id==6?champagne:chrome);
            }
            if(id==6)
            {
                Beam(metal,N(.511f,y-.56f,-.047f),N(.511f,y-.056f,-.047f),.023f,chrome);
                for(int k=0;k<3;k++)
                {
                    Vector3 l=N(.571f+k*.088f,y-.112f,k*k*.009f-.034f);
                    leds.Oval(l,V(.032f,.021f,.024f),ice,10,5);
                }
                for(int k=0;k<8;k++)
                {
                    Vector3 P(int j)=>Surface(1.061f+j*.196f,1,s)+V(0,.016f,0);
                    Beam(metal,P(k),P(k+1),.013f,champagne);
                }
                Beam(metal,V(.99f*s,.326f,-1.135f),V(.99f*s,.326f,1.135f),.038f,champagne);
                Beam(metal,V(.741f*s,spec.canopy,-1.19f),V(.864f*s,Belt,-1.861f),.022f,chrome);
                metal.Oval(V(.854f*s,Belt+.18f,-1.93f),V(.022f,.055f,.046f),champagne,10,6);
            }
        }
        // Pinched blade along the bottom of the fender.
        for(int k=0;k<4;k++)
        {
            float dh=k*.009f;
            detail.Pole(N(.957f*k/4,.209f+dh,.012f),N(.957f*(k+1)/4,.218f+dh,.073f),.011f,.01f,carbon);
        }
    }
}
