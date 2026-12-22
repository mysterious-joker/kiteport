using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class DistantRealms
    {
        readonly Transform[] epicycle=new Transform[3], birds=new Transform[5];
        readonly Transform[,] wings=new Transform[5,2];
        void HangingPeaks()
        {
            var collectors=new BayMesh();
            // Counterweights rise in pairs across the sky. Keep the northwest
            // slope clear between the bridge bell and the observatory.
            foreach(var p in new[]{
                V(-138,89,-51),V(158,128,-75),V(-183,127,44),V(242,157,-137),
                V(-86,136,245),V(103,178,278),V(11,216,373),V(-274,118,-129),
                V(167,136,-282),V(195,151,167),V(349,164,-236),V(-352,144,207)})
            {
                float r=GardenRange(23,40);
                CanopyShelf(p,r,1.26f,1.41f,2);
                if(p.y>180)
                {
                    Pagoda(p+V(-r*.25f,0,0),r*.295f,4);
                    foreach(int side in sides) {
                        var terrace=p+V(r*.44f,0,side*r*.4f);
                        foreach(int j in sides)foreach(int k in sides)Pillar(terrace+V(j*5,0,k*4),8,.57f);
                        Roof(terrace+Up(8.2f),18,17,5.6f,malachite);
                    }
                }
                else
                {
                    // Open vermilion precincts replace the old closed boxes.
                    // Side bays carry silk screens, with the centre left open.
                    for(int j=-2;j<=2;j++)foreach(var side in sides){
                        var pillar=p+V(j*r*.207f,0,side*r*.32f);
                        Pillar(pillar,12,Min(1.12f,r*.03f));
                        if(Abs(j)==2) Lantern(pillar+V(0,11,side*2),1.08f);
                        if(Abs(j)!=2)continue;
                        body.Box(pillar+V(-j*.05f*r,5,0),V(r*.194f,10,.32f),red);
                        for(int n=0;n<4;n++){
                            var slat=pillar+V(-j*(.018f+.021f*n)*r,6.21f,side*.21f);
                            detail.Box(slat,V(r*.032f,4.8f,.21f),moon);
                        }
                    }
                    body.Box(p+Up(12.44f),V(r*1.1f,1.23f,r*.88f),malachite);
                    Roof(p+Up(13),r*1.54f,r*1.19f,r*.34f,gold);
                    if(p.x<0 || p.y>131){
                        var loft=p+Up(17);
                        body.Box(loft+Up(4.53f),V(r*.66f,11,r*.48f),red);
                        foreach(var side in sides)for(int j=-3;j<=3;j++){
                            var pane=loft+V(j*r*.079f,7,side*r*.241f);
                            detail.Box(pane,V(.053f*r,4.32f,.39f),light);
                        }
                        Roof(loft+Up(10),r*1.22f,r*.84f,r*.29f,ochre);
                    }
                }
                foreach(var s in sides){
                    // The spill comes from twin forebays on the seaward edge.
                    var q=p+V(s*r*.24f,.038f,-r*.817f);
                    detail.Box(q,V(.41f*r,.07f,.32f*r),malachite);
                    Wisp(collectors,q+Up(.059f),Vector3.right*r*.205f,Vector3.forward*r*.16f,ice,.91f);
                }
                Cascade(p,r);
                for(int s=-1;s<=1;s+=2)
                    PeachTree(p+V(s*r*.72f,0,-r*.27f),12);
                var spindle=p-Up(r*1.34f);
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
            CloudStreet(V(103,178,278),V(195,151,167));
            Flush("Ministry of the winds");
            Observatory();
            for(int i=0;i<78;i++)
            {
                var p=Vector3.Scale(Ring(i*2.4f),V(268,0,265))*GardenRange(.68f,1.71f)-Up(GardenRange(11,42));
                if(Abs(p.x)<61 && p.z<0)continue;
                // The weir walk spans y=168..200 on the western rim.
                // Bank the cloud beneath its ropes and spring spillways.
                if(p.z< -181 && Abs(p.x)<203)p.y=Min(p.y,-73);
                var d=Ring(i*3.37f);
                Wisp(clouds,p-Up(12),d*GardenRange(56,145),Up(GardenRange(16,35)),C(0xe8f5ff),.193f);
                if(i%3==0)Wisp(clouds,p,Vector3.right*89,Vector3.forward*90,snow,.72f);
            }
            for(int i=0;i<36;i++)
            {
                var p=V(i%2==0?1:-1,0,0)*GardenRange(34,87)+V(0,-i*.68f,-187-i*10);
                Wisp(clouds,p-Up(32),Vector3.forward*41,Up(12),snow,.13f);
            }
            collectors.Finish("Collectors",frame,VeilMaterial(3),false,false);
            clouds.Finish("Cloud straits",frame,VeilMaterial(0),false,false);
            spill.Finish("Twenty-four sky rivers",frame,VeilMaterial(1),false,false);
            Cranes();
            RidgeStreet();
            Concourse();
            ArchGarden();
            Monsoon();
            CloudMirror();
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
                Wisp(clouds,Trace(.77f),across*5,Up(13),pearl,.244f);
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
            LivingBody.Attach(birds[0],Vector3.zero,.438f,2.34f,2,true,true);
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
        }
        void PalaceTick(float t)
        {
            WeirTick(t);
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
        }
    }
}
