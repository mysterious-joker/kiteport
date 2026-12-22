using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    static void RobedFigure(BayMesh body,BayMesh b,Vector3 p,Color robe,Color sash,bool court,bool active=false,float lineage=0)
    {
        // These non-speaking figures share the static district meshes. Keep
        // their brows, hands and layered collars readable at the counter.
        float age=Sin(lineage+2.317f*p.x+3.96f*p.z);
        bool grey=age>.56f;
        Color skin=Color.Lerp(C(0xf5c9a2),C(0xbd7b5f),.41f+.38f*age);
        Color dark=C(0x282435),hair=grey?C(0xbda999):dark,ivory=C(0xffedc9);
        Vector3 H(float h)=>p+Vector3.up*h;
        const int slices=20;
        void Band(BayMesh m,float y,float x,float z,Color paint,bool first=false)
        {
            for(int i=0;i<=slices;i++)
            {
                float t=PI*2*i/slices;
                var d=Ring(t);
                float flute=.026f*Sin(9*t);
                var v=H(y)+V(x*d.x,0,z*d.z)*(1+flute);
                int k=m.Point(v,(d+Vector3.up*.13f).normalized,paint*(.94f+.06f*Cos(t)+flute));
                if(!first && i>0)m.Quad(k-slices-2,k-slices-1,k,k-1);
            }
        }
        Band(body,active?.475f:.04f,.347f,.246f,robe,true);
        Band(body,active?.53f:.097f,.335f,.242f,sash);
        Band(body,active?.55f:.12f,.329f,.232f,robe);
        Band(body,.96f,.199f,.141f,robe);
        Band(body,1.018f,.185f,.133f,sash);
        Band(body,1.12f,.195f,.135f,sash);
        Band(body,1.17f,.194f,.134f,robe);
        Band(body,1.38f,.226f,.154f,robe);
        Band(body,1.47f,.23f,.123f,robe);
        Band(body,1.51f,.08f,.073f,robe);

        b.Pole(H(1.493f),H(1.651f),.061f,.059f,skin,12);
        var face=H(1.681f+.017f*age);
        float width=.105f+.008f*age;
        b.Oval(face,V(width,.137f,.119f),skin,22,14);
        b.Oval(face+V(0,.038f,.032f),V(width*1.09f,.118f,.116f),hair,16,10);
        b.Oval(face+V(0,.094f,.015f),V(.104f,.071f,.12f),hair,16,9);
        b.Pole(face+V(0,.019f,-.11f),face+V(0,-.039f,-.128f),.009f,.014f,skin,8);
        b.Oval(face+V(0,-.064f,-.106f),V(.029f,.004f,.006f),C(0xaa5147),10,5);
        for(int j=-1;j<=1;j+=2)
        {
            Vector3 A(float x,float y,float z)=>face+V(j*x,y,z);
            b.Oval(A(width,-.017f,0),V(.016f,.026f,.018f),skin,10,7);
            b.Oval(A(.043f,.003f,-.11f),V(.025f,.010f,.006f),ivory,12,6);
            b.Oval(A(.042f,.003f,-.116f),V(.009f,.009f,.004f),dark,10,6);
            b.Pole(A(.017f,.003f,-.118f),A(.045f,.013f,-.116f),.001f,.003f,dark,5);
            b.Pole(A(.045f,.013f,-.116f),A(.067f,.002f,-.105f),.003f,.001f,dark,5);
            b.Pole(A(.018f,.025f,-.118f),A(.056f,.03f,-.101f),.004f,.003f,hair,6);
            b.Pole(A(.056f,.03f,-.101f),A(.079f,.021f,-.076f),.003f,.001f,hair,5);
            if(grey)
                b.Pole(A(.003f,-.051f,-.113f),A(.071f,-.095f,-.115f),.012f,.002f,hair,7);
            b.Pole(A(.034f,.116f,-.058f),A(.084f,.052f,-.06f),.027f,.033f,hair,10);
            b.Pole(A(.084f,.052f,-.06f),A(.099f,-.029f,-.031f),.033f,.004f,hair,10);
            if (!active)
            {
                var shoulder=p+V(j*.208f,1.433f,0);
                var elbow=p+V(j*.291f,1.125f,-.064f);
                var wrist=p+V(j*.128f,1.184f,-.273f);
                b.Oval(shoulder,V(.094f,.082f,.094f),robe,12,7);
                b.Pole(shoulder,elbow,.091f,.117f,robe,12);
                b.Oval(elbow,Vector3.one*.118f,robe,12,7);
                b.Pole(elbow,wrist,.122f,.082f,robe,12);
                b.Pole(Vector3.Lerp(wrist,elbow,.13f),wrist,.089f,.085f,sash,12);
                b.Oval(wrist+V(-j*.052f,.025f,-.026f),V(.068f,.037f,.032f),skin,12,7);
                for(int finger=0;finger<4;finger++)
                {
                    var hand=wrist+V(-j*.061f,.043f-finger*.013f,-.047f);
                    b.Pole(hand,hand+V(-j*.048f,.012f,-.019f),.009f,.006f,skin,8);
                }
            }
            var collar=p+V(.088f*j,1.493f,-.091f);
            b.Pole(collar,H(1.272f)-Vector3.forward*.15f,.025f,.015f,ivory,9);
            b.Pole(collar+V(.03f*j,0,0),H(1.219f)-Vector3.forward*.149f,.022f,.014f,sash,8);
        }
        if(!active)b.Pole(H(1.229f)-Vector3.forward*.315f,H(1.37f)-Vector3.forward*.301f,.029f,.031f,ivory,10);
        if(!court)
        {
            b.Oval(face+V(0,.12f,.09f),V(.065f,.056f,.059f),hair,12,8);
            b.Pole(face+V(-.116f,.123f,.087f),face+V(.116f,.123f,.087f),.005f,.007f,sash,7);
            return;
        }
        b.Pole(face+V(0,.082f,0),face+V(0,.271f,0),.126f,.084f,dark,14);
        b.Pole(face+V(0,.089f,0),face+V(0,.117f,0),.129f,.12f,sash,14);
        b.Oval(face+V(0,.103f,-.124f),V(.022f,.024f,.012f),C(0x6ddfc7),9,6);
        b.Box(face+V(0,.272f,0),V(.303f,.017f,.218f),dark);
        b.Pole(face+V(-.269f,.184f,0),face+V(.269f,.184f,0),.014f,.014f,sash,8);
    }

    sealed partial class DistantRealms
    {
        // The two galleries trade books for fruit. Clerks tally the burdens
        // of the suspended islands in the northern wing. Petitioners queue
        // below the dais and the oldest weights hang behind the throne.
        void Precincts()
        {
            var metal=new Material(Resources.Load<Shader>("BayHeavenCraft"));
            metal.SetFloat("_Court",1);
            var relief=new BayMesh();
            var silk=new BayMesh();
            for(int j=0;j<3;j++)
            {
                ReadingHall(V(-53,0,-42+j*26),relief,j);
                LotusMarket(V(53,0,-43+j*27),relief,j);
            }
            foreach(int s in sides)
            {
                for(int k=0;k<4;k++)
                {
                    var p=V(20*s,0,52+k*9);
                    RobedFigure(body,relief,p,k%2==0?malachite:violet,gold,true);
                    body.Box(p+V(0,.53f,-1.43f),V(3.28f,1.06f,.86f),red);
                    relief.Box(p+V(0,1.12f,-1.43f),V(3.7f,.16f,1.15f),light);
                    relief.Pole(p+V(-.81f,1.36f,-1.43f),p+V(.81f,1.36f,-1.43f),.156f,.156f,moon,8);
                }
                for(int i=0;i<5;i++)
                {
                    var pos=V((s<0?-1:1)*(24+4*i),0,85);
                    var h=12+2*Sin(i*1.3f);
                    body.Pole(pos+Up(h),pos+Up(36),.138f,.138f,gold,7);
                    body.Pole(pos+Up(h-3),pos+Up(h+2),1.9f,.78f,malachite,9);
                    relief.Pole(pos+Up(h-3.24f),pos+Up(h-2.81f),2.09f,2.01f,gold,9);
                }
                for(int k=0;k<5;k++)
                {
                    var p=V(6.8f*s,.075f,43+7*k);
                    relief.Box(p,V(.31f,.04f,6.94f),gold);
                    relief.Box(p,V(2.46f,.072f,2.46f),gold,Yaw(45));
                    relief.Box(p+Up(.03f),V(1.99f,.078f,1.99f),malachite,Yaw(45));
                }
                for(int k=0;k<4;k++)
                {
                    var p=V(43*s,31,51+k*11);
                    Streamer(silk,p,4,18,k%2==0?red:malachite);
                }
                // The high seat and its lacquered arm rails flank the lotus.
                var ledge=V(4.4f*s,0,85.4f);
                body.Pole(ledge,ledge+Up(6.43f),.71f,.46f,red);
                relief.Oval(ledge+Up(6.73f),Vector3.one*.78f,light);
                for(int k=0;k<5;k++)
                {
                    var plume=ledge+V(s*.64f*k,0,.7f);
                    relief.Pole(plume+Up(5),plume+V(s*(k+1)*.71f,14-k*.83f,0),.46f,.061f,ochre,7,moon);
                }
                GateSentry(V(8*s,0,78),s);
            }
            body.Box(V(0,1.05f,86),V(11,2.1f,5),red);
            body.Box(V(0,3.96f,84.91f),V(6,4.38f,1.1f),red);
            Halo(relief,V(0,7.92f,85.47f),1.67f,.132f,light,32);
            relief.Box(V(0,.029f,59),V(12,.048f,37),red);
            TrainingCircle(relief,silk);
            WishingMaple(relief);
            relief.Finish("Jade inlay • ministry of weights",frame,metal);
            silk.Finish("Silk banners • the sky seal",frame,VeilMaterial(4),false,false);
        }

        void ReadingHall(Vector3 p,BayMesh m,int wing)
        {
            var paper=C(0xffedc6);
            var oak=C(0x6c2730);
            for(int s=-1;s<=1;s+=2)
            {
                var side=p+V(3.43f*s,0,4.12f);
                body.Box(side+Up(2.71f),V(5.2f,5.42f,.89f),oak);
                for(int row=0;row<6;row++)
                {
                    var shelf=side+V(0,.24f+.84f*row,-.67f);
                    m.Box(shelf,V(5.3f,.115f,.78f),oak);
                    m.Box(shelf+V(0,.04f,-.396f),V(5.3f,.019f,.016f),gold);
                    for(int j=-3;j<=3;j++)
                    {
                        var scroll=shelf+V(j*.68f,.35f,.13f);
                        if((j+row+wing+6)%5==0)
                        {
                            m.Pole(scroll,scroll-Vector3.forward*.57f,.26f,.26f,green,16);
                            m.Pole(scroll-Vector3.forward*.56f,scroll-Vector3.forward*.59f,.22f,.22f,paper,16);
                            m.Pole(scroll-Vector3.forward*.58f,scroll-Vector3.forward*.68f,.069f,.069f,gold,8);
                            continue;
                        }
                        if((row+j*s+11)%4==0)
                        {
                            for(int k=0;k<4;k++)
                            {
                                var book=scroll+V(0,k*.15f-.21f,-.24f);
                                m.Box(book,V(.59f,.142f,.51f),k%2==0?blue:malachite);
                                m.Box(book+V(0,0,-.261f),V(.54f,.073f,.02f),paper);
                            }
                            continue;
                        }
                        for(int k=-1;k<=1;k++)
                        {
                            float h=.6f+.081f*Sin(k+j*2+row);
                            var spine=scroll+V(k*.208f,h*.5f-.29f,-.198f);
                            var c=((k+j*s+row+13)%5) switch {0=>malachite,1=>blue,2=>red,3=>violet,_=>midnight};
                            m.Box(spine,V(.197f,h,.55f),c);
                            m.Box(spine+V(0,.074f,-.281f),V(.092f,.217f,.015f),paper);
                            m.Box(spine+V(0,-.184f,-.28f),V(.197f,.025f,.021f),gold);
                        }
                    }
                }
                foreach(int d in sides)
                {
                    var beam=side+V(d*2.53f,2.71f,-.96f);
                    m.Box(beam,V(.204f,5.36f,.34f),oak);
                    m.Box(beam+V(0,0,-.181f),V(.039f,5.34f,.042f),gold);
                }
                m.Box(side+V(0,5.48f,0),V(5.5f,.147f,1.62f),gold);
            }
            var desk=p+V(0,0,1.21f);
            body.Box(desk+Up(.5f),V(4.12f,1,1.16f),oak);
            m.Box(desk+Up(1),V(4.29f,.146f,1.3f),gold);
            m.Box(desk+Up(1.1f),V(2.1f,.06f,.83f),paper);
            for(int i=0;i<7;i++)
                m.Box(desk+V(.24f*i-.71f,1.139f,0),V(.054f,.019f,.41f+.21f*Sin(i)),midnight);
            for(int j=-3;j<=3;j++)
            {
                var sigil=desk+V(.52f*j,.54f,-.596f);
                m.Box(sigil,V(.41f,.41f,.043f),gold,Yaw(0)*Quaternion.Euler(0,0,45));
                m.Box(sigil+V(0,0,-.031f),V(.33f,.33f,.045f),malachite,Quaternion.Euler(0,0,45));
                m.Oval(sigil+V(0,0,-.053f),V(.094f,.094f,.03f),light,7,4);
            }
            Halo(m,p+V(0,4.75f,3.7f),1.56f,.12f,light,24);
            m.Oval(p+V(0,4.75f,3.7f),Vector3.one*.77f,wing==0?aqua:rose);
        }

        void LotusMarket(Vector3 p,BayMesh m,int wing)
        {
            var c=wing==0?red:wing==1?violet:green;
            for(int s=-1;s<=1;s+=2)
            {
                var q=p+V(s*2.98f,0,0);
                body.Box(q+Up(.5f),V(5,1,2.71f),malachite);
                m.Box(q+Up(1),V(5.21f,.17f,2.87f),gold);
                RobedFigure(body,m,q+V(.5f*s,0,2.41f),c,light,true);
                for(int j=0;j<5;j++)
                {
                    var end=q+V(.989f*j-2,4.1f,-1.5f);
                    var shade=j%2==0?c:moon;
                    m.Box(end+V(0,.42f,1.6f),V(.991f,.14f,4.8f),shade,Quaternion.Euler(-11,0,0));
                    m.Box(end+V(0,-.3f,-.72f),V(.991f,.67f,.14f),shade);
                    var offer=q+V(j*.88f-1.74f,1.11f,-.61f);
                    if(wing==0)
                    {
                        for(int k=0;k<4;k++)m.Oval(offer+V(0,.34f,k*.48f),V(.32f,.37f,.32f),rose,6,4);
                    }
                    else if(wing==1)m.Pole(offer,offer+Up(.88f),.28f,.18f,aqua,6);
                    else m.Pole(offer+Up(.39f),offer+V(0,.39f,1.31f),.38f,.38f,j%2==0?gold:green,8);
                }
                for(int j=-1;j<=1;j+=2)
                    body.Pole(q+V(j*2.39f,0,1.18f),q+V(j*2.39f,4.88f,1.18f),.128f,.11f,red);
            }
        }

        // This tree sheds one leaf for Jian's lesson. Its lowest branch
        // reaches west of the first wind gate, clear of the camera orbit.
        void WishingMaple(BayMesh m)
        {
            var root=V(-131,0,-14);
            var umber=C(0x512539);
            var wood=C(0x91402e);
            var seed=new System.Random(141);
            float R(float lo,float hi)=>Lerp(lo,hi,(float)seed.NextDouble());
            void Branch(Vector3 a,Vector3 bend,Vector3 c,float w,float tip)
            {
                var p=a;
                for(int j=1;j<=7;j++)
                {
                    float u=j/7f;
                    var q=Vector3.Lerp(Vector3.Lerp(a,bend,u),Vector3.Lerp(bend,c,u),u);
                    body.Pole(p,q,Lerp(w,tip,u-1f/7),Lerp(w,tip,u),umber,8,wood);
                    p=q;
                }
            }
            for(int j=0;j<9;j++)
            {
                var d=Ring(j*.698f);
                Branch(root+Up(1.1f),root+d*.72f,root+d*2.7f-Up(.16f),.44f,.09f);
            }
            var fork=root+V(.57f,4.8f,1.62f);
            Branch(root-Up(.24f),root+V(1.42f,3.68f,-.69f),fork,.83f,.45f);
            var tints=new[]{C(0xf76d18),C(0xffad16),C(0xffcd29),C(0xffeb72)};
            var tips=new[]{V(-135,6.19f,-7.31f),V(-138,8.4f,-9.14f),V(-130,7.77f,-8.77f),
                V(-131,10.12f,-13.3f),V(-125,8.66f,-12.4f),V(-134,8.17f,-17.3f),V(-139,6.96f,-13.4f)};
            for(int i=0;i<tips.Length;i++)
            {
                Vector3 tip=tips[i];
                Branch(fork,Vector3.Lerp(fork,tip,.56f)+V(-.28f,1,.15f),tip,.27f,.063f);
                for(int j=0;j<9;j++)
                {
                    var sprig=tip+Ring(j*2.4f)*R(.39f,1.91f)+Up(R(-.34f,.87f));
                    sprig.z=Min(-6.8f,sprig.z);
                    var foot=Vector3.Lerp(fork,tip,.75f)+Up(.34f);
                    detail.Pole(foot,sprig,.054f,.022f,wood,6);
                    var shade=tints[seed.Next(3)];
                    detail.Oval(sprig+Up(.19f),V(.88f,.43f,.98f),shade,7,4,.21f,.5f);
                    for(int k=0;k<16;k++)
                    {
                        var d=Ring(2.4f*k);
                        var p=sprig+d*R(.52f,.91f)+Up(R(-.41f,.17f));
                        var roll=Quaternion.Euler(R(22,63),k*137.51f,R(-33,33));
                        float r=R(.22f,.43f);
                        int first=m.Point(p,Vector3.up,shade);
                        for(int n=-5;n<=5;n++)
                        {
                            var leaf=Ring(n*.33f);
                            float length=r*(n%2==0?1:.54f)*(1-.073f*Abs(n));
                            m.Point(p+roll*(leaf*length),roll*Vector3.up,n%2==0?tints[3]:tints[1]);
                            if(n>-5)m.Tri(first,first+n+5,first+n+6);
                        }
                    }
                }
            }
        }

        void TrainingCircle(BayMesh m,BayMesh silk)
        {
            // +local x faces south. Keep the central four metres completely
            // clear of geometry above the existing bridge surface.
            var p=V(-140,.095f,-5);
            m.Pole(p,p+Up(.025f),4.21f,4.21f,malachite,42);
            for(int j=0;j<12;j++)
            {
                var a=j*PI/6;
                var d=Ring(a);
                var tangent=Ring(a+PI/2);
                var center=p+Up(.038f);
                var tip=center+d*(j%3==0?3.97f:3.26f);
                RoofTriangle(m,center+d*1.24f-tangent*.46f,tip,center+d*1.24f+tangent*.46f,j%3==0?light:gold);
                m.Oval(center+d*3.84f,V(.156f,.072f,.156f),aqua,6,4);
                for(int k=0;k<4;k++)
                {
                    var d0=Ring(a+k*PI/24);
                    var d1=Ring(a+(k+1)*PI/24);
                    m.Pole(center+d0*4.14f,center+d1*4.14f,.071f,.071f,light,5);
                    m.Pole(center+d0*1.44f,center+d1*1.44f,.059f,.059f,gold,5);
                }
            }
            foreach(int s in sides)
            for(int k=0;k<3;k++)
            {
                var q=p+V(-4-k*11,0,4.76f*s);
                float h=11-k*1.2f;
                body.Pole(q,q+Up(h),.27f,.13f,malachite);
                m.Oval(q+Up(h+.19f),Vector3.one*.42f,gold);
                m.Pole(q+Up(h),q+V(0,h,3.33f*s),.14f,.11f,gold,8);
                Streamer(silk,q+V(0,h,1.78f*s),2.76f,h-2.67f,k==0?red:green,90);
            }
        }

        void Streamer(BayMesh m,Vector3 p,float w,float h,Color c,float yaw=0)
        {
            var q=Yaw(yaw);
            for(int j=0;j<=16;j++)
            for(int i=0;i<=8;i++)
            {
                float u=i*.25f-1,v=j/16f;
                var at=p+q*V(u*w*.5f,-h*v+v*v*v*Abs(u)*w*.39f,Sin(u*6)*.16f);
                int b=m.Point(at,V(u,v,yaw),c,.99f);
                if(i>0 && j>0)m.Quad(b-10,b-9,b,b-1);
            }
        }
    }
}
