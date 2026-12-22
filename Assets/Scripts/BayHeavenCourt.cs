using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // Use the normal channel as local coordinates for free-standing wisps,
    // spray, blossoms and the shallow water surface.
    static Material VeilMaterial(int mode)
    {
        var m=new Material(Resources.Load<Shader>("SkyVeil"));
        m.SetFloat("_Mode",mode);
        return m;
    }
    static void VeilQuad(BayMesh mesh,Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color col,float opacity,float start=-1)
    {
        int i=mesh.Point(a,V(-1,start,0),col,opacity);
        mesh.Point(b,V(1,start,0),col,opacity);
        mesh.Point(c,V(1,1,0),col,opacity);
        mesh.Point(d,V(-1,1,0),col,opacity);
        mesh.Quad(i,i+1,i+2,i+3);
    }
    static void Wisp(BayMesh m,Vector3 p,Vector3 across,Vector3 rise,Color tint,float alpha)
    {
        VeilQuad(m,p-across-rise,p+across-rise,p+across+rise,p-across+rise,tint,alpha);
    }

    sealed partial class DistantRealms
    {
        readonly Color enamel=C(0x127e78), malachite=C(0x03535e), moon=C(0xfff5cf), ochre=C(0xe58322);
        readonly System.Random orchardSeed=new(9016);
        float GardenRange(float lo,float hi)=>Lerp(lo,hi,(float)orchardSeed.NextDouble());
        readonly BayMesh skyPool=new(), clouds=new(), spill=new();
        // Timber screens and stepped eave supports bridge the human-scale
        // passage to the outsized imperial clerestory. No new blocking mesh.
        void ImperialScreens()
        {
            var trim=new BayMesh{surface=FinishID.Oak};
            void Panel(Vector3 center,int n,float pitch,float height)
            {
                trim.surface=FinishID.Oak;
                for(int i=-n;i<=n;i++){
                    var c=center+V(i*pitch,0,0);
                    trim.Box(c,V(pitch*.917f,height,.244f),malachite);
                    trim.Box(c-V(0,0,.14f),V(pitch*.798f,height*.874f,.124f),C(0xeeb872));
                    for(int j=-2;j<=2;j++)trim.Box(c+V(j*pitch*.14f,0,-.24f),V(pitch*.021f,height*.91f,.192f),cherry);
                    for(int j=-1;j<=1;j++)trim.Box(c+V(0,height*.267f*j,-.306f),V(pitch*.84f,.092f,.092f),cedar);
                    trim.Box(c-V(0,0,.406f),Vector3.one*.84f,indigo,Yaw(45));
                    trim.Oval(c-V(0,0,.96f),V(.41f,.41f,.181f),gold,12,7);
                    foreach(int s in sides){
                        trim.Box(c+V(0,height*.51f*s,0),V(pitch+.008f,.31f,.47f),cedar);
                        var foot=c+V(0,-height*.61f,0);
                        for(int k=0;k<4;k++){
                            var tip=foot+V(.48f*(k+1)*s,.31f*k,-.42f*k);
                            trim.Box(tip,V(.31f+.174f*k,.49f,.95f+k*.17f),k%2==0?enamel:cherry);
                            trim.Box(tip+V(0,0,-.56f-.092f*k),V(.29f+.18f*k,.23f,.17f),bronze);
                        }
                    }
                }
            }
            Panel(V(0,54,51.76f),6,5.31f,9.84f);
            Panel(V(0,45.43f,-80.13f),4,4.61f,5.63f);
            foreach(int s in sides)
            for(int k=0;k<4;k++){
                var p=V(s*(16.53f+11*k),34.39f,42.1f);
                trim.Box(p,V(10.82f,3.97f,1.03f),enamel);
                for(int i=-4;i<=4;i++){
                    trim.Box(p+V(1.17f*i,0,-.66f),V(.52f,3.35f,.13f),cherry);
                    trim.Box(p+V(1.17f*i,0,-.79f),V(.49f,.49f,.19f),gold,Quaternion.Euler(0,0,45));
                }
                trim.Box(p+V(0,-2.06f,0),V(11.32f,.28f,1.83f),bronze);
            }
            trim.Scenery("Hall of balance • mortised screens",frame,chisel);
        }

        void SkyCourt()
        {
            chisel=new Material(Resources.Load<Shader>("Aurelia")){name="Court • tea wood, porcelain and gilt"};
            ImperialScreens();
            // Break the glare of the old unbroken white enamel roadway.
            var lane=new BayMesh{surface=FinishID.Paving};
            for(int j=0;j<128;j++){
                var axis=V(0,.017f,-179+2*j);
                for(int n=-5;n<=5;n++){
                    var c=Abs(n)==5?malachite:Color.Lerp(C(0xb7aca0),C(0xe4dac6),.56f+.33f*Cos(2.81f*n+4.52f*j));
                    lane.Box(axis+V(n*1.87f,0,0),V(1.857f,.049f,1.986f),c);
                }
                foreach(var s in sides)lane.Box(axis+V(s*8.53f,.023f,0),V(.094f,.024f,2),bronze);
            }
            lane.Scenery("Caravan approach • inlaid pavers",frame,chisel);

            // Nine channels carry the weight of the floating peaks. Two
            // channels flank the causeway. The other seven point up the stair.
            for(int i=0;i<26;i++)
            {
                var p=V(0,.066f,-173+i*8.8f);
                for(int side=-1;side<=1;side+=2)
                {
                    detail.Box(p+V(7.54f*side,0,0),V(1.16f,.02f,1.16f),gold,Yaw(45));
                    detail.Box(p+V(7.54f*side,.012f,0),V(.83f,.022f,.83f),enamel,Yaw(45));
                }
            }
            foreach(int s in sides)
            {
                var gate=V(s*24,0,-77);
                DragonColumn(gate,s);
                Pillar(gate+V(0,0,12),32,2.41f);
                Pillar(V(s*49,0,-77),23,2.31f);
                body.Box(V(s*35,19,-77),V(28,4.61f,7.1f),malachite);
                detail.Box(V(s*35,18,-81),V(28,.63f,1),light);
                Roof(V(s*38,23,-77),41,24,7.2f,ochre);
                for(int i=0;i<3;i++)Lantern(V(s*(32+5*i),17,-79),1.4f);
                GateSentry(V(9*s,0,-93),s);
                GateSentry(V(9*s,0,-109),s);
                for(int i=0;i<9;i++)
                {
                    var foot=V(11.8f*s,0,-159+i*8);
                    body.Pole(foot,foot+Up(1.61f),.42f,.35f,pearl,8);
                    detail.Pole(foot+Up(1.22f),foot+Up(1.58f),.43f,.43f,gold,8);
                    detail.Oval(foot+Up(1.91f),Vector3.one*.42f,light,8,4);
                    if(i!=8)body.Box(foot+V(0,.95f,4),V(.4f,.5f,8),pearl);
                }
                foreach(int z in new[]{-157,-133,-110})
                {
                    var post=V(14.8f*s,0,z);
                    body.Pole(post,post+Up(8),.34f,.229f,red,8);
                    detail.Pole(post+Up(7),post+Up(8.4f),.55f,.21f,gold);
                    detail.Box(post+Up(7.15f),V(4.51f,.26f,.31f),green);
                    Lantern(post+V(-1.71f*s,7,0),.68f);
                    Lantern(post+V(1.71f*s,7,0),.68f);
                }
                // Leave a crossing right at the master and near the gate.
                LotusLake(V(24*s,0,-132),17,46);
                for(int i=0;i<10;i++)
                {
                    var p=V((37+GardenRange(-3,8))*s,0,-161+9*i);
                    PeachTree(p,GardenRange(6,13));
                }
            }
            body.Box(V(0,31,-71),V(55,6,17),enamel);
            detail.Box(V(0,29,-79.6f),V(57,1,1),light);
            detail.Box(V(0,33,-80),V(62,1,1),gold);
            for(int j=-6;j<=6;j++)
            {
                var basePt=V(4*j,31,-80);
                for(int i=0;i<4;i++)
                {
                    detail.Box(basePt+Up(i-.4f),V(1.4f+i*.78f,.86f,2.1f+i*.64f),i%2==0?red:gold);
                }
                if(Abs(j)==4)Lantern(basePt-Up(2.41f),1.95f);
            }
            Roof(V(0,35.4f,-71),84,33,11.1f,gold);
            body.Box(V(0,45.4f,-71),V(43,7.84f,17),red);
            for(int k=-4;k<=4;k++)
            {
                detail.Box(V(4.6f*k,45.4f,-79.66f),V(3.17f,4.6f,.24f),moon);
                detail.Box(V(4.6f*k,45.4f,-79.91f),V(.25f,4.8f,.23f),green);
            }
            Roof(V(0,49.2f,-71),69,31,10.1f,C(0xffcc4e));
            Medallion(V(0,31.7f,-83.54f),5.73f,gold,malachite,9);
            Halo(detail,V(0,31.7f,-84.3f),6.12f,.19f,light);
            for(int j=-1;j<=1;j++)
            {
                float ht=j==0?6.1f:2.86f;
                var top=V(j*4,59.3f,-71);
                detail.Pole(top,top+Up(ht),.61f,.16f,gold);
                detail.Oval(top+Up(ht*.56f),Vector3.one*(ht*.265f),moon);
            }
            body.Scenery("Southern gate • two dragons",frame,chisel,true);
            detail.Scenery("Southern gate • lanterns",frame,chisel);
            body=new BayMesh();detail=new BayMesh();
            ThroneDistrict();
            Precincts();
            skyPool.Finish("Lotus channels",frame,VeilMaterial(3),false,false);
        }

        void DragonColumn(Vector3 ground,int side)
        {
            body.Pole(ground,ground+Up(33),3.4f,2.68f,enamel,16,malachite);
            body.Pole(ground,ground+Up(2.34f),5,4.1f,pearl,12);
            foreach(int h in new[]{2,3,26,27,30})
            {
                var p=ground+Up(h);
                detail.Pole(p,p+Up(.65f),h<4?4.32f:3.24f,h<4?4.32f:3.24f,gold,16,light);
            }
            // A sinuous gilded creature winds twice around a jade shaft.
            Vector3 Coil(float u)=>ground+V(side*Cos(u*12.5f+1.57f)*3.38f,3+22*u,-3.42f*Sin(u*12.5f+1.57f));
            for(int i=0;i<48;i++)
            {
                var p=Coil(i/48f);
                var q=Coil((i+1)/48f);
                var outwards=Vector3.ProjectOnPlane(p-ground,Vector3.up).normalized;
                detail.Pole(p,q,.42f+i*.01f,.44f+i*.01f,gold,8,light);
                detail.Pole(p,p+outwards*(i*.026f+.6f)+Up(.71f),.41f,.012f,ochre,5,gold);
                if(i%13==0)
                {
                    var knee=p+outwards*2.19f;
                    detail.Pole(p,knee,.54f,.23f,light,6);
                    for(int j=-1;j<=1;j++)
                        detail.Pole(knee,knee+V(.72f*j,-.82f,.33f),.18f,.01f,gold,5);
                }
            }
            var head=Coil(1)+V(-side*.73f,0,-.91f);
            body.Oval(head,V(2.49f,2.12f,2.2f),gold,11,6);
            detail.Oval(head+V(-side*.84f,-.47f,-2.24f),V(1.72f,.88f,2.1f),light,9,5);
            detail.Oval(head+V(-side*.84f,-1.46f,-1.91f),V(1.52f,.33f,1.85f),ochre,9,5);
            foreach(int s in sides)
            {
                var eye=head+V(s*1.78f,.41f,-1.36f);
                detail.Oval(eye,V(.42f,.53f,.42f),malachite,7,4);
                detail.Oval(eye+V(0,.11f,-.39f),Vector3.one*.17f,moon,6,3);
                var tip=head+V(s*2.25f,3.98f,.88f);
                detail.Pole(head+V(s*.89f,.82f,0),tip,.51f,.055f,ochre,8,light);
                detail.Pole(Vector3.Lerp(head,tip,.69f),tip+V(-s*.88f,.12f,-.93f),.26f,.054f,gold,6);
                for(int k=0;k<9;k++)
                {
                    Vector3 Whisker(float i)=>head+V(-side*.8f+s*(1+i*.55f),-.63f+Sin(i*.71f),-3.94f+i*.29f);
                    detail.Pole(Whisker(k),Whisker(k+1),.127f,.09f,light,5);
                }
            }
        }

        void PeachTree(Vector3 p,float h)
        {
            var fork=p+V(h*.14f,h*.41f,0);
            body.Pole(p,fork,.074f*h,.052f*h,C(0x532837),7);
            for(int i=0;i<4;i++){
                var v=Ring(2.4f*i+.36f*p.z)*GardenRange(.25f,.48f)*h+Up(h*GardenRange(.19f,.52f));
                FloweringArm(detail,detail,fork,v,h*.407f,i+p.x,Color.Lerp(rose,C(0xffebd7),i*.29f));
                if(i==2)detail.Oval(fork+v-Up(.19f*h),V(.22f,.29f,.21f),C(0xffba43),8,5);
            }
        }

        void LotusLake(Vector3 p,float width,float length)
        {
            float half=width*.5f;
            float depth=length*.5f;
            detail.Box(p+Up(.036f),V(width,.061f,length),malachite);
            Wisp(skyPool,p+Up(.14f),Vector3.right*half,Vector3.forward*depth,C(0x22c4b7),.81f);
            foreach(int s in sides)
            {
                body.Box(p+V(s*half,.13f,0),V(.51f,.29f,length),pearl);
                body.Box(p+V(0,.13f,s*depth),V(width,.29f,.51f),pearl);
            }
            for(int i=0;i<35;i++)
            {
                var q=p+V(GardenRange(-half+1,half-1),.16f,GardenRange(-depth+1,depth-1));
                detail.Pole(q,q+Up(.044f),.9f,.9f,C(0x369470),8,C(0x77c75d));
                if(i%3==0)continue;
                for(int n=0;n<7;n++)
                {
                    var tip=q+Ring(.8976f*n)*.52f+Up(.49f);
                    detail.Pole(q,tip,.073f,.19f,C(0xff4181),5,C(0xffcad4));
                }
                detail.Oval(q+Up(.33f),Vector3.one*.19f,light,6,3);
            }
        }

        void GateSentry(Vector3 p,int side)
        {
            body.Pole(p,p+Up(.74f),.48f,.71f,malachite,8);
            body.Pole(p+Up(.71f),p+Up(1.64f),.6f,.39f,green,8);
            detail.Pole(p+Up(1.61f),p+Up(2.43f),.38f,.64f,gold,8,ochre);
            detail.Oval(p+Up(2.71f),V(.36f,.51f,.36f),malachite,7,5);
            detail.Oval(p+Up(3),V(.61f,.28f,.64f),gold,8,4);
            detail.Pole(p+Up(3),p+Up(3.61f),.42f,.02f,light,8);
            foreach(int s in sides)
            {
                detail.Oval(p+V(.54f*s,2.31f,0),V(.44f,.28f,.4f),light,7,4);
                detail.Pole(p+V(s*.56f,2.24f,0),p+V(s*.8f,1.74f,-.31f),.19f,.17f,red,6);
                detail.Oval(p+V(s*.15f,2.76f,-.31f),V(.07f,.04f,.06f),aqua,6,3);
            }
            var spear=p+V(.81f*side,0,-.3f);
            body.Pole(spear,spear+Up(4.48f),.058f,.048f,green,5);
            detail.Pole(spear+Up(4.4f),spear+Up(5.52f),.24f,.01f,gold,6);
        }

        void ThroneDistrict()
        {
            foreach(int s in sides)
            {
                // Northward bridge to the bell passes through this break.
                LotusLake(V(28*s,0,-39),25,40);
                LotusLake(V(28*s,0,18),25,24);
                for(int i=0;i<4;i++)
                {
                    var p=V(s*53,0,-47+22*i);
                    for(int k=0;k<2;k++)
                    foreach(int a in sides) Pillar(p+V(a*5,0,k*11-10.5f),8.1f,.56f);
                    body.Box(p+Up(8.41f),V(12,1.56f,22),red);
                    Roof(p+Up(9.15f),19,23,4.9f,C(0x339e95));
                    Lantern(p+V(-s*6.5f,8,0),.82f);
                }
                Pagoda(V(s*116,0,64),s<0?12:17,s<0?3:6);
                Pagoda(V(s*103,0,-106),s<0?15:11,s<0?5:3);
                for(int n=0;n<11;n++)
                    PeachTree(V(s*GardenRange(68,87),0,n<6?(-49+n*6):(11+6*(n-6))),GardenRange(7,14));
                // Two accessible flights rise from the audience hall to the
                // courts which govern the celestial counterweights.
                var foot=V(s*75,0,43);
                var ramp=V(0,31,67);
                var q=Quaternion.LookRotation(ramp);
                body.Box(foot+ramp*.5f-q*Up(.56f),V(19,1.12f,ramp.magnitude),pearl,q);
                // The visible centre of a tread should meet the sloping
                // collision surface. Half the old depth was above the ramp.
                for(int j=0;j<168;j++)
                    detail.Box(foot+ramp*((j+.5f)/168)-Up(.11f),V(18.6f,.22f,.4f),j%12==0?gold:pearl);
                foreach(int d in sides)
                {
                    body.Box(foot+ramp*.5f+V(9.37f*d,.52f,0),V(.61f,1.4f,ramp.magnitude),pearl,q);
                    detail.Box(foot+ramp*.5f+V(9.37f*d,1.3f,0),V(.61f,.16f,ramp.magnitude),gold,q);
                }
                var floor=foot+ramp+V(0,0,26);
                body.Box(floor-Up(15.5f),V(61,31,52),malachite);
                detail.Box(floor-Up(.62f),V(63,1.37f,53),pearl);
                for(int i=-2;i<=2;i++)
                {
                    Pillar(floor+V(9*i,0,-11),18,1.39f);
                    Lantern(floor+V(9*i,17,-15),1.05f);
                }
                body.Box(floor+V(0,9,11),V(43,18,3),red);
                body.Box(floor+Up(18),V(46,1.9f,26),malachite);
                Roof(floor+Up(19),57,34,12,gold);
                Pagoda(V(132*s,0,129),10,4);
            }
            // Open throne pavilion. The lotus and the engraving remain at
            // the end of the central lane, a level walk through both gates.
            for(int k=-4;k<=4;k++)
            {
                if(k==0)continue;
                Pillar(V(k*11,0,45),38,1.94f);
                Lantern(V(k*11,35,39),2.13f);
            }
            foreach(int side in sides)
            {
                for(int i=0;i<4;i++) Pillar(V(side*44,0,57+12*i),38,1.86f);
                body.Box(V(34*side,19,93),V(24,38,2),red);
                for(int i=-3;i<=3;i++) detail.Box(V(side*34+i*3,17,91.9f),V(1.52f,21,.42f),gold);
                Pillar(V(side*16,0,83),38,2.51f);
            }
            body.Box(V(0,20,96),V(48,40,4),malachite);
            body.Box(V(0,38,69),V(95,3.83f,55),green);
            detail.Box(V(0,40.4f,69),V(103,2.4f,59),red);
            Roof(V(0,42,69),116,68,19,gold);
            body.Box(V(0,54,69),V(73,15,34),red);
            Roof(V(0,60,69),91,49,19,gold);
            Medallion(V(0,18,91),14.11f,gold,red,12);
            Halo(detail,V(0,18,89.98f),15.55f,.37f,light,46);
            body.Pole(V(0,0,81),V(0,1.14f,81),3.74f,3.32f,pearl,12);
            detail.Pole(V(0,1.14f,81),V(0,1.39f,81),3.55f,3.55f,gold,12);
            for(int j=0;j<12;j++)
            {
                var d=Ring(j*PI/6);
                detail.Pole(V(0,1.31f,81)+d*1.61f,V(0,3.64f,81)+d*3.09f,.92f,.094f,rose,7,pearl);
            }
            body.Box(V(0,3.6f,86),V(8,5,2.6f),gold);
            body.Box(V(0,6,87),V(7,11,1.46f),ochre);
            detail.Box(V(0,6,86),V(5,10,1.2f),red);
            detail.Oval(V(0,3.61f,81),Vector3.one*1.61f,light,14,8);
            Pagoda(V(0,0,143),22,7);
        }
    }
}
