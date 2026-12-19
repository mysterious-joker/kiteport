using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

sealed partial class BayCars
{
    static readonly Vector4[] trailLines={
        new(-2.317f,.912f,1.343f,1.278f),new(-2.228f,1.014f,1.337f,1.305f),
        new(-1.581f,1.093f,1.334f,1.36f),new(-1.064f,1.04f,1.305f,1.293f),
        new(.275f,1.013f,1.292f,1.253f),new(.934f,1.034f,1.331f,1.28f),
        new(1.193f,1.058f,1.389f,1.31f),new(1.521f,1.091f,1.423f,1.324f),
        new(1.952f,1.046f,1.361f,1.256f),new(2.167f,.998f,1.31f,1.209f),
        new(2.307f,.901f,1.245f,1.184f)};
    Transform foil;
    readonly Transform[] calipers=new Transform[4];
    readonly Transform[] hinges=new Transform[2],sideGlass=new Transform[2];
    readonly BayMesh[] panels={new(),new()},panes={new(),new()};
    int doorCycle;
    static int DoorIndex(int s)=>s<0?0:1;
    static Vector3 HingeAt(int s)=>V(.887f*s,.72f,.834f);

    void ButterflyDoors()
    {
        foreach(int s in sides)
        {
            int k=DoorIndex(s);
            var pivot=HingeAt(s);
            hinges[k]=Child(chassis,"Dihedral hinge");
            hinges[k].localPosition=pivot;
            var panel=panels[k];
            // The lower lip and hand grip move with the outside skin.
            panel.Box(V(.883f*s,.498f,.058f),V(.091f,.349f,1.508f),carbon);
            Beam(panel,V(.829f*s,.578f,.387f),V(.829f*s,.526f,-.142f),.019f,steel);
            Beam(panel,V(.828f*s,.59f,.387f),V(.828f*s,.539f,-.142f),.007f,ice);
            panel.Finish("Scalloped door",hinges[k],coat).localPosition=-pivot;
            sideGlass[k]=panes[k].Finish("Side glass",hinges[k],optic);
            sideGlass[k].localPosition=-pivot;
        }
    }

    public System.Collections.IEnumerator RaiseDoor(int side)
    {
        int ticket=++doorCycle;
        var hinge=hinges[DoorIndex(side)];
        var pivot=HingeAt(side);
        cabin.gameObject.SetActive(true);
        for(float t=0;t<1.95f;t+=Time.deltaTime)
        {
            // A recall or a second entry cancels a pending exit cleanly.
            if(ticket!=doorCycle || !parked.enabled)yield break;
            float u=SmoothStep(0,1,Min(t/.56f,(1.95f-t)/.71f));
            hinge.localPosition=pivot+V(.105f*side,.052f,.043f)*u;
            hinge.localRotation=Yaw(-side*u*10)*Quaternion.Euler(63*u,0,side*6*u);
            yield return null;
        }
        if(ticket!=doorCycle)yield break;
        hinge.localPosition=pivot;
        hinge.localRotation=Quaternion.identity;
        cabin.gameObject.SetActive(false);
    }

    public void Contact(int i,float travel)
    {
        var p=wheels[i].localPosition;
        p.y=tyreRadius+Clamp(travel,Trail?-.247f:-.115f,Trail?.16f:.064f);
        wheels[i].localPosition=p;
        if(Sport)calipers[i].localPosition=p;
    }

    void Tread(BayMesh tyre,float s)
    {
        for(int i=0;i<32;i++)
        {
            foreach(int side in sides)
            {
                float phi=(i+.18f*side)*PI/16;
                var q=Quaternion.Euler(phi*Rad2Deg,0,0);
                var p=q*V(.073f*side,tyreRadius-.021f,0);
                tyre.Box(p,V(.174f,.047f,.063f),i%2==0?graphite:carbon,q*Yaw(18*side));
                if(side==1 && i%2==0)
                {
                    var lug=q*V(.151f*s,.346f,0);
                    tyre.Pole(lug,lug+V(.012f*s,0,0),.019f,.019f,gilt,6);
                }
            }
        }
    }

    void Summit()
    {
        // Follow the shoulder of each wheel arch with a rolled flare,
        // undercut along its lower edge. The front edge carries a reflector.
        foreach(int s in sides)
        {
            foreach(int sign in sides)
            {
                Vector3 Flare(int i,float t)
                {
                    float a=i*PI/32,rad=.593f+.115f*t;
                    float width=1.15f-.091f*t*t-.054f*Pow(Cos(a),4);
                    return V(width*s,tyreRadius+rad*Sin(a),sign*axle+rad*Cos(a));
                }
                for(int j=0;j<32;j++)
                {
                    for(int k=0;k<4;k++)
                    {
                        float a=k*.25f,b=a+.25f;
                        metal.Face(Flare(j,a),Flare(j+1,a),Flare(j+1,b),Flare(j,b),k==0?graphite:shell);
                    }
                    Beam(detail,Flare(j,0),Flare(j+1,0),.018f,black);
                    if(j%4==2)metal.Oval(Flare(j,.216f),Vector3.one*.014f,steel,8,5);
                }
            }
            var repeater=V(1.083f*s,.972f,2.033f);
            detail.Box(repeater,V(.064f,.092f,.169f),carbon);
            leds.Box(repeater+V(.034f*s,0,0),V(.008f,.043f,.121f),orange);
            for(int j=0;j<33;j++)
            {
                Vector3 Ridge(int i)=>Surface(1.082f+.035f*i,1,s)+V(.006f*s,.008f,0);
                Beam(metal,Ridge(j),Ridge(j+1),.011f,shell);
                Vector3 Shoulder(int i)=>Surface(-2.193f+.132f*i,4,s)+V(.009f*s,.003f,0);
                Beam(detail,Shoulder(j),Shoulder(j+1),.008f,carbon);
            }
            Beam(detail,V(s*1.022f,.57f,-.896f),V(s*1.022f,.56f,.876f),.037f,carbon);
            Beam(metal,V(s*1.055f,.576f,-.896f),V(s*1.055f,.568f,.876f),.009f,steel);
            // Bumper wraps back toward the flare, around a recessed fog light.
            Beam(detail,V(.793f*s,.592f,2.343f),V(1.029f*s,.62f,2.192f),.112f,graphite);
            metal.Pole(V(.767f*s,.59f,2.425f),V(.767f*s,.59f,2.465f),.069f,.064f,steel,16);
            leds.Oval(V(.767f*s,.59f,2.471f),V(.044f,.044f,.012f),ivory,14,6);
            Beam(metal,V(s*.873f,1.934f,.656f),V(s*.902f,1.281f,1.049f),.053f,graphite);
            Beam(metal,V(s*.872f,1.935f,.664f),V(s*.856f,1.957f,-2.08f),.029f,graphite);
            Beam(metal,V(s*.894f,1.316f,-2.166f),V(s*.936f,1.307f,1.012f),.021f,carbon);
        }
        // Reinforced roof header and windscreen gasket.
        Beam(detail,V(-.894f,1.968f,.68f),V(.894f,1.968f,.68f),.039f,graphite);
        Beam(detail,V(-.893f,1.292f,1.04f),V(.893f,1.292f,1.04f),.023f,carbon);
        // A recessed slatted face, climbing lamps and an exposed winch.
        detail.Box(V(0,.948f,2.311f),V(1.792f,.508f,.074f),black);
        // Eight bars define the seven deep slot openings.
        for(int i=0;i<8;i++)
        {
            float x=.133f*(i-3.5f);
            metal.Pole(V(x,.773f,2.349f),V(x,1.164f,2.353f),.03f,.033f,shell);
            if(i==7)continue;
            for(int j=0;j<10;j++)detail.Box(V(x+.0665f,.792f+j*.039f,2.35f),V(.1f,.009f,.01f),graphite);
            detail.Box(V(x+.0665f,.958f,2.35f),V(.008f,.399f,.008f),steel);
        }
        detail.Box(V(0,.595f,2.33f),V(1.76f,.251f,.237f),carbon);
        detail.Box(V(0,.546f,-2.333f),V(1.863f,.206f,.207f),graphite);
        metal.Box(V(0,.421f,2.237f),V(1.228f,.061f,.461f),steel,Quaternion.Euler(-25,0,0));
        metal.Pole(V(-.244f,.595f,2.451f),V(.244f,.595f,2.451f),.056f,.056f,steel,16);
        for(int i=-6;i<=6;i++)detail.Box(V(.027f*i,.606f,2.485f),V(.015f,.053f,.059f),graphite);
        for(int j=0;j<7;j++)
            Beam(metal,V(-.825f,2.053f,.468f-j*.386f),V(.825f,2.053f,.468f-j*.386f),.028f,graphite);
        for(int j=-7;j<=7;j++)
        {
            var m=V(j*.093f,2.086f,.663f);
            detail.Box(m,V(.094f,.102f,.115f),carbon);
            leds.Box(m+V(0,0,.059f),V(.071f,.063f,.012f),j%3==0?ivory:ice);
        }
        detail.Pole(V(0,1.184f,-2.275f),V(0,1.184f,-2.56f),.458f,.458f,carbon,36);
        detail.Pole(V(0,1.184f,-2.56f),V(0,1.184f,-2.573f),.289f,.289f,black,28);
        for(int i=0;i<32;i++)
        {
            var az=Quaternion.Euler(0,0,i*11.25f);
            var center=V(0,1.184f,-2.431f);
            detail.Box(center+az*V(0,.455f,0),V(.063f,.039f,.269f),graphite,az);
            if(i%4==0)Beam(metal,center-V(0,0,.16f),center+az*V(0,.291f,-.16f),.033f,steel);
        }
        Plate(V(0,.569f,-2.448f),.94f,4,8,6,2);
        foreach(int s in sides)
        {
            var lamp=V(.747f*s,.96f,2.353f);
            metal.Pole(lamp,lamp+V(0,0,.024f),.181f,.174f,steel,28);
            detail.Pole(lamp+V(0,0,.025f),lamp+V(0,0,.034f),.158f,.158f,carbon,28);
            for(int j=0;j<25;j++)
            {
                Vector3 Rim(int k)=>lamp+V(.136f*Cos(k*PI/14),.136f*Sin(k*PI/14),.043f);
                Beam(leds,Rim(j),Rim(j+1),.014f,ivory);
            }
            leds.Box(lamp+V(0,0,.052f),V(.196f,.056f,.027f),ice);
            var rear=V(.748f*s,.966f,-2.335f);
            detail.Box(rear,V(.271f,.458f,.099f),black);
            for(int j=-1;j<=1;j++)
                red.Box(rear+V(0,j*.125f,-.054f),V(.199f,.076f,.017f),garnet);
            TurnLamp(s,lamp+V(0,-.204f,.014f),rear+V(0,.22f,-.049f));
            Beam(detail,V(s*.711f,.58f,2.374f),V(s*.539f,.788f,2.421f),.041f,graphite);
            Beam(detail,V(s*.539f,.788f,2.421f),V(0,.788f,2.421f),.041f,graphite);
            detail.Box(V(s*.542f,.556f,2.456f),V(.092f,.106f,.097f),orange);
            Beam(detail,V(s*.962f,.367f,-.952f),V(s*.962f,.367f,.952f),.071f,black);
            metal.Box(V(1.021f*s,.423f,0),V(.163f,.036f,1.788f),steel);
            Beam(metal,V(s*.801f,2.1f,.628f),V(s*.801f,2.1f,-1.977f),.047f,carbon);
            Beam(metal,V(s*.927f,1.304f,-1.262f),V(s*.884f,1.977f,-1.26f),.058f,graphite);
            Beam(metal,V(s*.93f,1.285f,.87f),V(s*.897f,1.94f,.586f),.057f,carbon);
            for(int i=0;i<3;i++)
            {
                var z=.594f-i*1.239f;
                Beam(metal,V(.801f*s,1.944f,z),V(.801f*s,2.117f,z),.023f,steel);
            }
            for(int i=0;i<2;i++)
            {
                float z=.79f-1.056f*i;
                Beam(detail,V(s*1.039f,.518f,z),V(s*1.039f,1.215f,z),.01f,black);
                metal.Box(V(s*1.049f,1.136f,z-.733f),V(.054f,.065f,.228f),graphite);
                for(int j=0;j<2;j++)
                    metal.Box(V(s*1.042f,.59f+j*.43f,z),V(.051f,.096f,.108f),steel);
            }
            for(int i=0;i<6;i++)
            {
                float z=1.472f+i*.057f;
                var a=Surface(z,1,s);var b=Surface(z,2,s);
                Beam(detail,Vector3.Lerp(a,b,.17f),Vector3.Lerp(a,b,.82f),.016f,carbon);
            }
        }
    }

    void Performance()
    {
        // Cambered carbon wing with separate pylons. The foil deploys at
        // speed and turns into an air brake on deceleration.
        foil=Child(chassis,"Active rear foil");
        var carbonWing=new BayMesh();
        for(int k=-20;k<20;k++)
        {
            Vector3 Edge(int j,float chord)
            {
                float t=j/20f;
                return V(.94f*t,.044f*t*t-.04f*chord,.105f*t*t+.195f*chord);
            }
            carbonWing.Face(Edge(k,0),Edge(k+1,0),Edge(k+1,1),Edge(k,1),carbon);
            Beam(carbonWing,Edge(k,0),Edge(k+1,0),.015f,steel);
        }
        foreach(int s in sides)
        {
            var door=panels[DoorIndex(s)];
            carbonWing.Box(V(.94f*s,.027f,.179f),V(.021f,.118f,.254f),graphite);
            Beam(carbonWing,V(.626f*s,0,.082f),V(.64f*s,-.258f,.03f),.029f,carbon);
            // Shoulder air tunnels and dark lower channels.
            Vector3 Blade(float t,float h)=>V(s*(.972f+.115f*t+.031f*h),.238f+.45f*t*t+h*(.04f+.167f*t),
                .328f-1.246f*t+.101f*h);
            for(int j=0;j<16;j++)
            {
                float a=j/16f,b=(j+1)/16f;
                door.Face(Blade(a,0),Blade(b,0),Blade(b,1),Blade(a,1),black);
                Beam(door,Blade(a,1),Blade(b,1),.025f,shell);
                Beam(door,Blade(a,0),Blade(b,0),.011f,steel);
            }
            Beam(detail,V(s*1.023f,.118f,-.968f),V(s*.999f,.121f,.923f),.036f,carbon);
            Beam(metal,V(s*.835f,.728f,.94f),V(s*.613f,1.148f,.103f),.023f,carbon);
        }
        carbonWing.Finish("Cambered blade",foil,coat);
        foil.localPosition=V(0,.861f,-2.219f);
        for(int i=0;i<4;i++)
        {
            float s=i%2==0?-1:1;
            var cal=new BayMesh();
            cal.Oval(V(.151f*s,0,-.187f),V(.012f,.102f,.043f),C(0xff5210),12,7);
            calipers[i]=cal.Finish("Ceramic caliper",root,paint);
            calipers[i].localPosition=V(s*track,tyreRadius,axle*(i<2?1:-1));
        }
    }
}
