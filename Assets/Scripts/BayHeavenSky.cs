using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class DistantRealms
    {
        readonly Transform[] epicycle=new Transform[3], birds=new Transform[5];
        readonly Transform[,] wings=new Transform[5,2];
        readonly Transform[] lanternFolk=new Transform[4];
        void HangingPeaks()
        {
            // Counterweights rise in pairs across the sky. Keep the northwest
            // slope clear between the bridge bell and the observatory.
            foreach(var p in new[]{
                V(-138,89,-51),V(134,77,-44),V(-183,127,44),V(194,124,65),
                V(-86,136,245),V(103,178,278),V(11,216,373),V(-274,118,-129),
                V(127,136,-216),V(274,194,169),V(305,168,-161),V(-352,144,207)})
            {
                float r=GardenRange(23,40);
                Peak(p,r,false);
                if(p.y>180)
                {
                    Pagoda(p,r*.39f,6);
                }
                else
                {
                    var hall=p+Up(9);
                    body.Box(hall,V(r*1.13f,18,r*.91f),malachite);
                    for(int k=-2;k<=2;k++)
                    {
                        var e=hall+V(k*r*.21f,0,-r*.47f);
                        detail.Box(e,V(.16f*r,13,.7f),light);
                        detail.Box(e,V(.026f*r,14,.86f),red);
                    }
                    Roof(hall+Up(9),r*1.62f,r*1.23f,r*.4f,gold);
                    body.Box(hall+Up(23),V(r*.7f,18,r*.61f),red);
                    Roof(hall+Up(31),r*1.23f,r*.89f,r*.34f,ochre);
                }
                Cascade(p,r);
                for(int s=-1;s<=1;s+=2)
                    PeachTree(p+V(s*r*.72f,0,-r*.27f),12);
                var spindle=p-Up(r*1.82f);
                body.Pole(spindle,spindle-Up(18),1.6f,.7f,light,7);
                for(int n=0;n<3;n++)
                {
                    var weight=spindle-Up(n*6.2f);
                    detail.Pole(weight,weight-Up(3),3.78f-n,1.51f,ochre,8,light);
                }
                if(p.y>160)Flush("Weighing court • upper district");
            }
            // A sky viaduct joins the eastern ministries. The armillary
            // itself stands alone, reachable only by ascending in flight.
            CloudStreet(V(-86,136,245),V(11,216,373));
            CloudStreet(V(11,216,373),V(103,178,278));
            CloudStreet(V(103,178,278),V(274,194,169));
            Flush("Ministry of the winds");
            Observatory();
            for(int i=0;i<78;i++)
            {
                var p=Vector3.Scale(Ring(i*2.4f),V(268,0,265))*GardenRange(.68f,1.71f)-Up(GardenRange(11,42));
                if(Abs(p.x)<61 && p.z<0)continue;
                var d=Ring(i*3.37f);
                Wisp(clouds,p,d*GardenRange(56,145),Up(GardenRange(16,35)),C(0xe8f5ff),.68f);
                if(i%3==0)Wisp(clouds,p,Vector3.right*89,Vector3.forward*90,snow,.72f);
            }
            for(int i=0;i<36;i++)
            {
                var p=V(i%2==0?1:-1,0,0)*GardenRange(34,87)+V(0,-i*.68f,-187-i*10);
                Wisp(clouds,p,Vector3.forward*67,Up(20),snow,.76f);
            }
            clouds.Finish("Cloud straits",frame,VeilMaterial(0),false,false);
            spill.Finish("Twenty-four sky rivers",frame,VeilMaterial(1),false,false);
            Cranes();
        }
        void Cascade(Vector3 p,float r)
        {
            Vector3 front=Vector3.back;
            foreach(int s in sides)
            {
                var brink=p+front*(r*.97f)+Vector3.right*(s*r*.24f);
                var halfway=brink+front*11-Up(14);
                var bottom=halfway+front*9-Up(116);
                Vector3 Trace(float u)=>Vector3.Lerp(Vector3.Lerp(brink,halfway,u),Vector3.Lerp(halfway,bottom,u),u);
                var across=Vector3.right*r*.21f;
                for(int j=0;j<=12;j++)
                {
                    var t=j/12f;
                    var q=Trace(t);
                    for(int k=0;k<2;k++)
                    {
                        int side=2*k-1;
                        int n=spill.Point(q+side*across*(1+.32f*t),V(side,t,0),C(0x58f3ff),.95f);
                        if(j>0 && k==1)spill.Quad(n-3,n-2,n,n-1);
                    }
                }
                Wisp(clouds,Trace(.77f),across*5,Up(22),pearl,.76f);
            }
        }
        void CloudStreet(Vector3 a,Vector3 b)
        {
            var q=Quaternion.LookRotation(b-a);
            var mid=(a+b)*.5f;
            float length=(b-a).magnitude;
            body.Box(mid-q*Up(.79f),V(9,1.58f,length),pearl,q);
            foreach(int s in sides)
            {
                var edge=mid+q*V(4.41f*s,.46f,0);
                body.Box(edge,V(.36f,1.3f,length),green,q);
                detail.Box(edge+q*Up(.78f),V(.43f,.21f,length),gold,q);
                for(int i=1;i<16;i++)
                {
                    var p=Vector3.Lerp(a,b,i/16f)+q*V(s*4.41f,0,0);
                    detail.Pole(p,p+Up(2.23f),.44f,.25f,pearl,6);
                    detail.Oval(p+Up(2.41f),Vector3.one*.41f,light,6,3);
                }
            }
        }

        void Observatory()
        {
            // Parent frame faces east. The centre is at (1265,397,-980).
            var centre=V(-180,182,185);
            var plinth=centre+Vector3.forward*9;
            Peak(plinth,36,false);
            body.Pole(plinth-Up(2),plinth,38,38,malachite,48,C(0xfff0d7));
            detail.Pole(plinth,plinth+Up(.054f),35,35,enamel,48);
            foreach(var radius in new[]{4f,7f,15f,18f,28f})
            {
                for(int i=0;i<62;i++)
                {
                    var p=centre+Up(.076f);
                    var p1=p+Ring(2*PI*i/62)*radius;
                    var p2=p+Ring(2*PI*(i+1)/62)*radius;
                    detail.Pole(p1,p2,.06f,.06f,light,4);
                    if(i%5==0)detail.Oval(p1,V(.44f,.1f,.44f),moon,6,3);
                }
            }
            var origin=centre+V(0,38,23);
            for(int j=0;j<3;j++)
            {
                var wheel=new BayMesh();
                float r=32-j*8;
                Halo(wheel,Vector3.zero,r,.57f,light,60);
                Halo(wheel,Vector3.zero,r-1.34f,.29f,gold,60);
                for(int k=0;k<24;k++)
                {
                    var arm=Disc(k*PI/12);
                    wheel.Pole(arm*(r-2.4f),arm*(r+1.7f),.18f,.29f,ochre,5);
                    if(k%4==0)wheel.Oval(arm*r,Vector3.one*1.82f,k%3==0?rose:aqua,9,5);
                }
                epicycle[j]=wheel.Finish("Armillary • circuit "+j,frame,paint,false,false);
                epicycle[j].localPosition=origin;
            }
            body.Oval(origin,Vector3.one*5.66f,moon,16,8);
            Halo(body,origin,35.5f,.88f,malachite,60);
            for(int k=-2;k<=2;k++)
            {
                var q=plinth+V(13*k,0,17-Abs(k)*3);
                body.Pole(q,q+Up(34),2.81f,1.32f,enamel,10);
                foreach(int i in new[]{2,30,34})
                    detail.Pole(q+Up(i),q+Up(i+1),2.91f,2.85f,gold,10);
            }
            for(int i=0;i<18;i++)
            {
                float a=2*PI*i/18;
                var p=plinth+Ring(a)*35;
                if(p.z<centre.z)continue;
                Pillar(p,12,1.15f);
                detail.Pole(p+Up(13),p+Up(20),1.31f,.06f,gold,8);
            }
        }

        void Cranes()
        {
            var m=new BayMesh();
            m.Oval(Vector3.zero,V(.48f,.47f,1.6f),pearl,8,5);
            m.Pole(V(0,0,.78f),V(0,.45f,2.91f),.23f,.12f,pearl,7);
            m.Oval(V(0,.48f,2.99f),V(.24f,.21f,.4f),red,7,4);
            m.Pole(V(0,.43f,3.23f),V(0,.36f,4),.14f,.01f,gold,5);
            foreach(int s in sides)
            {
                m.Pole(V(.2f*s,-.22f,-.87f),V(.32f*s,-.44f,-3.16f),.072f,.045f,midnight,5);
                m.Oval(V(.179f*s,.49f,3.12f),Vector3.one*.05f,midnight,5,3);
            }
            birds[0]=m.Finish("Star crane",frame,paint,false,false);
            for(int i=1;i<birds.Length;i++)birds[i]=Object.Instantiate(birds[0],frame);
            for(int i=0;i<birds.Length;i++)
            {
                birds[i].localScale=Vector3.one*(i==0?2.72f:1.44f);
                for(int k=0;k<2;k++)
                {
                    float s=2*k-1;
                    if(i==0)
                    {
                        var wing=new BayMesh();
                        wing.Face(V(0,0,-1),V(0,0,1),V(4*s,.62f,1.21f),V(3.77f*s,.55f,-.4f),snow);
                        for(int j=0;j<11;j++)
                        {
                            var p=V((.39f+.35f*j)*s,.062f*j,.17f);
                            var tip=p+V((.12f*j+.16f)*s,.11f,-2.21f+.078f*j);
                            wing.Pole(p,tip,.31f,.02f,j>5?midnight:pearl,5,light);
                        }
                        wings[i,k]=wing.Finish("Quills",birds[i],paint,false,false);
                    }
                    else wings[i,k]=Object.Instantiate(wings[0,k],birds[i]);
                }
            }
            m=new BayMesh();
            m.Pole(Vector3.zero,Up(1.52f),.51f,.28f,malachite,8,aqua);
            m.Oval(Up(1.75f),V(.25f,.32f,.25f),moon,8,5);
            m.Pole(Up(1.94f),Up(2.27f),.65f,.06f,ochre,8,light);
            foreach(int s in sides)m.Pole(V(s*.25f,1.31f,0),V(s*.48f,.65f,.27f),.13f,.28f,moon,6);
            lanternFolk[0]=m.Finish("Couriers of the southern gate",frame,paint);
            for(int i=1;i<lanternFolk.Length;i++)lanternFolk[i]=Object.Instantiate(lanternFolk[0],frame);
        }
        void PalaceTick(float t)
        {
            for(int i=0;i<epicycle.Length;i++)
                epicycle[i].localRotation=Quaternion.Euler(i*37,45*Sin(t*.14f+i),t*(i*7+4));
            for(int i=0;i<birds.Length;i++)
            {
                float a=t*.104f-i*.177f;
                var p=V(94*Cos(a),64+10*Sin(3*a),-7+72*Sin(a));
                p+=V((i%2==0?1:-1)*i*5,-4*i,0);
                var q=Quaternion.LookRotation(V(-94*Sin(a),30*Cos(3*a),72*Cos(a)));
                birds[i].SetLocalPositionAndRotation(p,q);
                for(int k=0;k<2;k++)
                    wings[i,k].localRotation=Quaternion.Euler(0,0,(2*k-1)*(10+22*Sin(t*2.08f+i*.33f)));
            }
            for(int i=0;i<lanternFolk.Length;i++)
            {
                float u=Repeat(t*1.38f+i*24.7f,184);
                var p=V(i%2==0?-6:6,.47f+.21f*Cos(t+i),-147+PingPong(u,92));
                lanternFolk[i].SetLocalPositionAndRotation(p,Yaw(u<92?0:180));
            }
        }
    }
}
