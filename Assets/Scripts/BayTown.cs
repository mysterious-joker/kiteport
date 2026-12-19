using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    static readonly Color plaster=C(0xffe7bb),gold=C(0xf7b54c),copper=C(0xd45b28),timber=C(0x81442d),
        oak=C(0xba7540),trim=C(0xfff3d7),lagoon=C(0x236b73),tile=C(0x238481),glass=C(0x2e5d70);

    public static void Bench(BayMesh b)
    {
        for(int i=-1;i<=1;i++)
            b.Box(V(0,.47f,i*.175f),V(1.78f,.085f,.145f),oak);
        for(int s=-1;s<=1;s+=2)
        {
            b.Box(V(s*.65f,.22f,-.17f),V(.12f,.45f,.12f),timber);
            b.Box(V(s*.65f,.47f,.18f),V(.12f,.96f,.12f),timber);
        }
        b.Box(V(0,.81f,.122f),V(1.8f,.21f,.08f),tile);
        b.Box(V(0,.96f,.122f),V(1.8f,.067f,.08f),gold);
    }

    public static void Lamp(BayMesh b,Vector3 p)
    {
        Vector3 top=p+V(0,2.2f,0);
        b.Pole(p,top,.095f,.06f,lagoon,8);
        b.Pole(p,p+Vector3.up*.31f,.2f,.11f,lagoon,8);
        b.Pole(top,top+Vector3.up*.44f,.17f,.23f,C(0xffdf86),6);
        b.Pole(top+Vector3.up*.43f,top+Vector3.up*.65f,.31f,.046f,lagoon,6);
        b.Oval(top+Vector3.up*.68f,Vector3.one*.076f,gold);
        for(int i=0;i<6;i++)
        {
            var d=Ring(i*PI/3);
            b.Pole(top+d*.17f,top+Vector3.up*.44f+d*.23f,.018f,.018f,timber,5);
        }
    }

    public static void Planter(BayMesh b)
    {
        b.Pole(Vector3.zero,V(0,.44f,0),.28f,.40f,copper,14);
        b.Pole(V(0,.35f,0),V(0,.45f,0),.43f,.43f,plaster,14);
        for(int i=0;i<12;i++)
        {
            Vector3 p=Ring(i*2.41f)*(.12f+.13f*Sin(i))+V(0,.65f+.11f*Cos(i),0);
            b.Oval(p,V(.18f,.20f,.17f),i%2==0?C(0x5b9237):C(0x819e26),7,4,.1f);
            b.Oval(p+Vector3.up*.18f,Vector3.one*.085f,i%2==0?C(0xff7562):gold,7,4);
        }
    }

    public static void Fence(BayMesh b)
    {
        for(int i=-1;i<=1;i+=2)
        {
            Vector3 at=V(i*.89f,0,0);
            b.Pole(at,at+Vector3.up*1.06f,.095f,.088f,timber,8);
            b.Pole(at+Vector3.up,at+Vector3.up*1.09f,.102f,.102f,plaster,8);
        }
        for(int i=0;i<2;i++) b.Box(V(0,.41f+i*.41f,0),V(1.8f,.16f,.086f),oak);
    }

    void House(BayMesh b,Vector3 p,float yaw,float w,float h,Color roof)
    {
        Quaternion q=Yaw(yaw);
        Vector3 W(float x,float y,float z)=>p+q*V(x,y,z);
        void Box(float x,float y,float z,float a,float height,float c,Color col) =>
            b.Box(W(x,y,z),V(a,height,c),col,q);
        const float depth=4.8f;
        Box(0,h*.5f-1,0,w,h+2,depth,plaster);
        Block(root,W(0,h*.5f,0),V(w,h+2,depth),q);
        for(int side=-1;side<=1;side+=2)
        {
            Vector3 a=W(-w*.57f,h-.1f,side*2.95f), d=W(w*.57f,h-.1f,side*2.95f);
            Vector3 r=W(-w*.57f,h+1.52f,0),t=W(w*.57f,h+1.52f,0);
            if(side<0) b.Face(a,r,t,d,roof); else b.Face(d,t,r,a,roof);
            for(int k=0;k<=18;k++)
            {
                float u=k/18f;
                b.Pole(Vector3.Lerp(a,d,u),Vector3.Lerp(r,t,u),.113f,.106f,roof*R(.96f,1.12f),7);
            }
            Box(0,h-.17f,side*2.85f,w*1.15f,.25f,.16f,trim);
            b.Face(W(side*w*.5f,h,2.44f),W(side*w*.5f,h,-2.44f),W(side*w*.5f,h+1.55f,0),W(side*w*.5f,h+1.55f,0),plaster);
            Box(side*(w*.49f),h/2,-2.42f,.18f,h,.19f,trim);
        }
        Box(-w*.30f,h+.93f,.6f,.72f,2.3f,.74f,plaster);
        Box(-w*.30f,h+2.15f,.6f,.9f,.24f,.91f,roof);
        Box(0,1,-2.44f,1.16f,2.4f,.13f,lagoon);
        Box(0,1.5f,-2.54f,.77f,.76f,.08f,glass);
        b.Oval(W(.39f,.93f,-2.61f),Vector3.one*.077f,gold);
        for(int k=0;k<2;k++)
        {
            float x=(k*2-1)*w*.304f;
            for(int level=0;level<(h>5 ? 2:1);level++)
            {
                float y=1.52f+level*2.55f;
                Box(x,y,-2.45f,1.22f,1.4f,.18f,trim);
                Box(x,y,-2.56f,1.02f,1.18f,.08f,glass);
                Box(x,y,-2.61f,.07f,1.2f,.07f,trim); Box(x,y,-2.61f,1.05f,.074f,.07f,trim);
                Box(x,y-.76f,-2.61f,1.51f,.17f,.36f,timber);
                for(int j=-1;j<=1;j+=2)
                    Box(x+j*.79f,y,-2.5f,.34f,1.39f,.11f,tile);
            }
        }
        for(int i=0;i<9;i++)
        {
            var color=i%2==0?roof:trim;
            var mid=W((i-4)*w*.103f,2.8f,-2.95f);
            b.Box(mid,V(w*.104f,.10f,1.23f),color,q*Quaternion.Euler(-17,0,0));
            b.Box(W((i-4)*w*.103f,2.54f,-3.51f),V(w*.104f,.24f,.09f),color,q);
        }
        Lamp(b,W(-w*.5f,0,-3.2f));
    }

    void Village()
    {
        BayMesh town=new();
        House(town,Ground(32,1),-45,6.1f,5.7f,copper);
        House(town,Ground(32,10),65,6.2f,4.15f,tile);
        House(town,Ground(29.3f,18),70,6,5.65f,C(0xed783a));
        House(town,Ground(31.5f,26),63,6.2f,4.3f,copper);
        House(town,Ground(39,19),30,6.6f,6.9f,copper);
        House(town,Ground(21.7f,12),-9,4.7f,3.8f,copper);
        House(town,Ground(-22,-36),-100,5.4f,3.45f,tile);
        var museum=Ground(34,41);
        void Drum(float y,float next,float r,float end, Color c)
        {
            town.Pole(museum+Vector3.up*y,museum+Vector3.up*next,r,end,c,36);
        }
        Drum(-9,0,8,8,C(0x958271));
        Drum(0,7,7.5f,7.5f,plaster);
        Block(root,museum+Vector3.up*3,V(13,15,13));
        Drum(6.8f,7.6f,7.98f,7.81f,gold);
        for(int i=0;i<20;i++)
        {
            float a=2*PI*i/20;
            var w=museum+Ring(a)*7.45f;
            town.Box(w+Vector3.up*3.72f,V(1.43f,4.65f,.22f),glass,Yaw(a*Rad2Deg));
            town.Oval(w+Vector3.up*6,V(.7f,.74f,.7f),glass);
            var column=museum+Ring(a+PI/20)*7.62f;
            town.Pole(column,column+Vector3.up*6.84f,.27f,.21f,trim,8);
            for(int j=0;j<8;j++)
            {
                Vector3 Dome(float u)=>museum+Ring(a)*Cos(u)*7.35f+Vector3.up*(7.47f+Sin(u)*6.07f);
                town.Pole(Dome(j*PI/16),Dome((j+1)*PI/16),.095f,.095f,gold,6);
            }
        }
        town.Oval(museum+Vector3.up*7.5f,V(7.3f,6,7.3f),tile,40,22);
        Drum(13,14.8f,1.35f,1.35f,trim);
        Drum(14.8f,15.9f,1.8f,.2f,copper);
        Drum(15.5f,18,.12f,.05f,gold);
        var clock=museum+V(7,0,-5);
        town.Box(clock+Vector3.up*8,V(4.05f,23,4.05f),plaster);
        for(int j=0;j<4;j++)
        {
            var q=Yaw(90*j);
            Vector3 n=q*Vector3.forward, face=clock+Vector3.up*16.85f+n*2.08f;
            town.Pole(face,face+n*.11f,1.85f,1.85f,lagoon,28);
            town.Pole(face+n*.12f,face+n*.17f,1.55f,1.55f,trim,28);
            for(int k=0;k<12;k++) {
                float a=k*PI/6;
                town.Oval(face+n*.19f+q*V(1.29f*Sin(a),1.29f*Cos(a),0),Vector3.one*.1f,timber,6,4);
            }
            town.Pole(face+n*.2f,face+n*.2f+q*V(-.6f,.37f,0),.09f,.06f,timber);
            town.Pole(face+n*.2f,face+n*.2f+q*V(.5f,.93f,0),.09f,.06f,timber);
        }
        town.Box(clock+Vector3.up*19.6f,V(4.8f,.55f,4.8f),gold);
        town.Pole(clock+Vector3.up*19.8f,clock+Vector3.up*25.8f,3.48f,.17f,tile,4);
        town.Pole(clock+Vector3.up*25,clock+Vector3.up*27,.11f,.06f,timber);
        town.Box(clock+V(.84f,26.44f,0),V(1.63f,.8f,.1f),copper);
        for(int i=0;i<5;i++)
        {
            var mid=V(10.5f+6.1f*i,0,52);
            town.Box(mid+Vector3.up*9,V(6.18f,1.04f,3.2f),plaster);
            town.Box(mid+Vector3.up*9.63f,V(6.17f,.28f,3.4f),oak);
            town.Box(mid+V(-3,2.75f,0),V(1.29f,11,3.0f),plaster);
            for(int k=0;k<11;k++)
            {
                float angle=PI*(k+.5f)/11;
                town.Box(mid+V(Cos(angle)*2.88f,6.2f+Sin(angle)*2.69f,0),V(1.1f,1.12f,3.12f),trim,Quaternion.Euler(0,0,angle*Rad2Deg));
            }
        }
        town.Finish("Clockwork museum and harbor",root,paint);
        var sky=new BayMesh();
        sky.Oval(Vector3.zero,V(2.55f,2.53f,5.4f),plaster,24,14);
        for(int i=-1;i<=1;i+=2)
        {
            sky.Pole(V(0,0,3.6f*i),V(0,0,4.05f*i),1.95f,1.72f,copper,20);
            sky.Box(V(i*1.23f,0,-4.43f),V(3,.13f,1.68f),copper);
            sky.Pole(V(0,-2.1f,i*1.37f),V(0,-3,i*1.04f),.078f,.078f,timber);
        }
        sky.Box(V(0,.6f,-4.8f),V(.14f,3.3f,1.52f),copper);
        sky.Box(V(0,-3.1f,0),V(1.85f,.8f,3.02f),oak);
        sky.Box(V(0,-2.93f,0),V(1.89f,.34f,2.2f),lagoon);
        airship=sky.Finish("The mail dirigible",root,paint);
    }

    void Dockside()
    {
        BayMesh pier=new();
        for(int i=0;i<2;i++)
        {
            Vector3 center=i==0?Pier:FarPier;
            Quaternion turn=Yaw(i==0?0:-90);
            Vector3 Local(float x,float y,float z)=>center+turn*V(x,y,z);
            for(int j=0;j<29;j++)
            {
                float z=2.75f-j*.348f;
                pier.Box(Local(0,-.107f,z),V(3.7f,.207f,.334f),oak*R(.95f,1.26f),turn);
                if(j%7!=0) continue;
                for (int s=-1;s<=1;s+=2)
                {
                    if(i==0 && s==1 && j==7) continue;
                    var post=Local(1.74f*s,0,z);
                    pier.Pole(post-Vector3.up*3,post+Vector3.up*.64f,.159f,.141f,timber,9);
                    pier.Pole(post+Vector3.up*.39f,post+Vector3.up*.51f,.161f,.161f,plaster,9);
                }
            }
            Block(root,Local(0,-.12f,-2.12f),V(3.71f,.24f,10.08f),turn);
            Lamp(pier,Local(-1.42f,0,2.54f));
        }
        pier.Finish("Oiled cedar piers",root,paint);
        ferryman=BayCreatures.Otter(root);
        ferryman.SetPositionAndRotation(Pier+V(-.68f,.02f,.31f),Yaw(161));
        ferry=BayCreatures.Ferry(root);
        ferry.position=Mooring;
        var canopy=ferry.gameObject.AddComponent<BoxCollider>();
        canopy.center=V(0,2.84f,-.19f);
        canopy.size=V(3.55f,.94f,4.71f);
        canopy.isTrigger=true;
    }
}
