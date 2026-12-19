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

    public readonly Vector3[] doors=new Vector3[9];
    public readonly float[] facingDoor=new float[9];
    public static readonly string[] Shops={"Sunloaf Bakery","Wildflower","Tidepool Books","Juniper Tea","Oak & Brass",
        "Seaglass House","Woodland Cottage","Bay Museum","Cedar Springs Inn"};
    public static readonly int[] Opens={6,8,9,7,8,0,0,8,0};
    public static readonly int[] Closes={19,20,21,23,18,24,24,20,24};

    void House(int id,BayMesh b,Vector3 p,float yaw,float w,float h,Color roof)
    {
        Quaternion q=Yaw(yaw);
        Vector3 W(float x,float y,float z)=>p+q*V(x,y,z);
        void Box(float x,float y,float z,float a,float height,float c,Color col) =>
            b.Box(W(x,y,z),V(a,height,c),col,q);
        doors[id]=W(0,0,-3.64f);
        facingDoor[id]=yaw;
        // Extend only the rear of the building. The awnings and doors
        // continue to face the same paths and occupy the same pavement.
        ShopRoom(id,W(0,.148f,1.1f),q,w);
        Box(0,(h+3.7f)*.5f,1.1f,w,h-3.7f,7,plaster);
        for(int side=-1;side<=1;side+=2)
        {
            Vector3 a=W(-w*.57f,h-.1f,1.1f+side*4.05f), d=W(w*.57f,h-.1f,1.1f+side*4.05f);
            Vector3 r=W(-w*.57f,h+1.52f,1.1f),t=W(w*.57f,h+1.52f,1.1f);
            Block(root,(a+d+r+t)*.25f,V(w*1.14f,.24f,4.37f),q*Quaternion.Euler(side*21.8f,0,0));
            if(side<0) b.Face(a,r,t,d,roof); else b.Face(d,t,r,a,roof);
            for(int k=0;k<=18;k++)
            {
                float u=k/18f;
                b.Pole(Vector3.Lerp(a,d,u),Vector3.Lerp(r,t,u),.113f,.106f,roof*R(.96f,1.12f),7);
            }
            Box(0,h-.17f,1.1f+side*3.95f,w*1.15f,.25f,.16f,trim);
            b.Face(W(side*w*.5f,h,4.62f),W(side*w*.5f,h,-2.44f),W(side*w*.5f,h+1.55f,1.1f),W(side*w*.5f,h+1.55f,1.1f),plaster);
            Box(side*(w*.49f),h/2,-2.42f,.18f,h,.19f,trim);
        }
        Box(-w*.30f,h+.93f,.6f,.72f,2.3f,.74f,plaster);
        Box(-w*.30f,h+2.15f,.6f,.9f,.24f,.91f,roof);
        Box(0,.08f,-2.68f,1.75f,.16f,.68f,timber);
        Box(0,3.43f,-2.48f,w*.76f,.82f,.17f,timber);
        Box(0,3.43f,-2.59f,w*.74f,.70f,.09f,lagoon);
        Sign(Shops[id],W(0,3.43f,-2.65f),q,.036f);
        for(int i=-1;i<=1;i+=2)
        {
            Box(i*(w*.5f-.23f),h*.5f,-2.44f,.22f,h,.16f,oak);
            Box(i*w*.32f, .5f,-2.79f,1.57f,.47f,.49f,oak);
            for(int j=0;j<9;j++)
            {
                float x=i*w*.32f+R(-.69f,.69f);
                b.Oval(W(x,.78f,-2.82f),V(.23f,.23f,.21f),C(0x387442),8,4);
                b.Oval(W(x,R(.85f,1.13f),-2.89f),Vector3.one*.117f,j%3==0?gold:C(0xfb6575),6,4);
            }
        }
        Box(w*.27f,h+.77f,.77f,.68f,1.97f,.79f,plaster);
        Box(w*.27f,h+1.76f,.77f,.85f,.19f,.88f,timber);
        for(int k=0;k<2;k++)
        {
            float x=(k*2-1)*w*.304f;
            for(int level=1;level<(h>5 ? 2:1);level++)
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
        Vector3 lamp=W(-w*.5f,0,-3.2f);
        lamp=Ground(lamp.x,lamp.z);
        Lamp(b,lamp);
        Block(root,lamp+Vector3.up*1.18f,V(.19f,2.36f,.19f));
    }

    void Village()
    {
        BayMesh town=new();
        House(0,town,Ground(25.7f,3),90,6.82f,5.76f,copper);
        House(1,town,Ground(25.7f,11.1f),90,6.85f,4.28f,C(0x379878));
        House(2,town,Ground(25.7f,19),90,6.8f,6.05f,C(0xcf6741));
        House(3,town,Ground(25.7f,28.8f),90,6.13f,4.4f,C(0xcc4e3f));
        House(4,town,Ground(36,9),90,7.3f,5.48f,oak);
        House(5,town,Ground(36,19),90,6.9f,6.22f,tile);
        House(6,town,Ground(-22,-36),-90,5.7f,4.05f,tile);
        House(8,town,Ground(-95,-11),180,8.4f,6.1f,C(0x344069));
        var museum=Ground(34,46)+Vector3.up*.136f;
        doors[7]=museum+V(0,0,-8.68f);
        facingDoor[7]=0;
        Waterfront(town);
        MuseumGardens(town);
        var shell=new BayMesh();
        void Drum(float y,float next,float r,float end, Color c)
        {
            shell.Pole(museum+Vector3.up*y,museum+Vector3.up*next,r,end,c,36);
        }
        Drum(-9,0,8,8,C(0x958271));
        ShopRoom(7,museum,Quaternion.identity,15);
        for(int j=0;j<48;j++)
        {
            float angle=j*PI/24,finish=(j+1)*PI/24;
            var x=Ring(angle);var y=Ring(finish);
            // Thin brass tide scale inlaid into the stone of the rotunda.
            var edge=museum+Vector3.up*.011f;
            foreach(float r in new[]{6.43f,6.84f})
                town.Pole(edge+x*r,edge+y*r,.022f,.022f,gold,5);
            town.Pole(edge+x*(j%4==0?6.31f:6.54f),edge+x*6.85f,.027f,.027f,j%4==0?trim:gold,5);
        }
        // Only the upper dome is solid. The old full sphere protruded
        // beneath the cornice into the skeleton gallery.
        for(int i=0;i<40;i++)
        {
            float a=(i+.5f)*PI/20;
            var q=Yaw(a*Rad2Deg);
            bool door=i==19||i==20;
            var panel=museum+Ring(a)*7.485f;
            shell.Box(panel+Vector3.up*(door?5.12f:3.447f),V(1.212f,door?3.39f:6.91f,.24f),plaster,q);
            Vector3 Dome(float angle,float height)=>museum+Ring(angle)*(7.32f*Cos(height))+V(0,7.5f+6*Sin(height),0);
            for(int j=0;j<12;j++)
            {
                float b=i*PI/20,c=(i+1)*PI/20,u=j*PI/24,v=(j+1)*PI/24;
                shell.Face(Dome(b,u),Dome(c,u),Dome(c,v),Dome(b,v),tile);
            }
        }
        foreach(int s in new[]{-1,1})
            shell.Box(museum+V(s*1.425f,1.721f,-7.39f),V(.23f,3.45f,.46f),timber);
        Drum(6.8f,7.6f,7.98f,7.81f,gold);
        for(int i=0;i<20;i++)
        {
            float a=2*PI*i/20;
            var w=museum+Ring(a)*7.678f;
            if(i!=10)town.Box(w+Vector3.up*3.72f,V(1.43f,4.65f,.151f),glass,Yaw(a*Rad2Deg));
            var n=Ring(a);
            var rose=w+Vector3.up*6;
            town.Pole(rose-n*.073f,rose+n*.109f,.749f,.749f,gold,18);
            town.Pole(rose+n*.095f,rose+n*.118f,.644f,.644f,glass,18);
            // The high clerestory has a bronze sun on the gallery side.
            var medallion=museum+Vector3.up*4.84f+n*7.31f;
            town.Pole(medallion+n*.181f,medallion-n*.116f,.65f,.637f,oak,20);
            town.Pole(medallion-n*.116f,medallion-n*.152f,.56f,.56f,lagoon,20);
            for(int petal=0;petal<8;petal++)
            {
                float b=petal*PI*.25f;
                var arm=Yaw(a*Rad2Deg)*V(.462f*Cos(b),.462f*Sin(b),0);
                var hub=medallion-n*.18f;
                town.Pole(hub,hub+arm,.092f,.025f,gold,5);
            }
            var column=museum+Ring(a+PI/20)*7.62f;
            town.Pole(column,column+Vector3.up*6.84f,.27f,.21f,trim,8);
            for(int j=0;j<8;j++)
            {
                Vector3 Dome(float u)=>museum+Ring(a)*Cos(u)*7.35f+Vector3.up*(7.47f+Sin(u)*6.07f);
                town.Pole(Dome(j*PI/16),Dome((j+1)*PI/16),.095f,.095f,gold,6);
            }
        }
        town.Box(museum+V(0,3.44f,-7.61f),V(4.3f,.41f,.46f),lagoon);
        town.Box(museum+V(0,3.71f,-7.86f),V(5.33f,.96f,.56f),tile);
        Sign(Shops[7],museum+V(0,3.72f,-8.17f),Quaternion.identity,.055f);
        for(int s=0;s<24;s++)
        {
            float a=s*PI/12;
            Vector3 Dial(float theta,float r)=>museum+V(Cos(theta)*r,5.72f+Sin(theta)*r,-7.87f);
            town.Pole(Dial(a,1.54f),Dial(a+PI/12,1.54f),.083f,.083f,gold);
            if(s%2==0) town.Pole(Dial(a,.24f),Dial(a,1.54f),.046f,.046f,gold);
        }
        Drum(13,14.8f,1.35f,1.35f,trim);
        Drum(14.8f,15.9f,1.8f,.2f,copper);
        Drum(15.5f,18,.12f,.05f,gold);
        shell.Finish("Bay Museum rotunda",root,paint,true);
        var clock=museum+V(7,0,-5);
        Block(root,clock+Vector3.up*8,V(4.08f,23,4.08f));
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
        // End the viaduct on the bank, before the gallery wall.
        Block(root,V(25.79f,2.75f,52),V(1.29f,11,3));
        town.Box(V(25.79f,2.75f,52),V(1.29f,11,3),plaster);
        for(int i=0;i<3;i++)
        {
            var mid=V(10.5f+6.1f*i,0,52);
            Block(root,mid+Vector3.up*9,V(6.18f,1.04f,3.2f));
            Block(root,mid+V(-3,2.75f,0),V(1.29f,11,3));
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
        Block(ferry,V(0,.11f,0),V(3.1f,1.18f,6.26f));
        var canopy=ferry.gameObject.AddComponent<BoxCollider>();
        canopy.center=V(0,2.84f,-.19f);
        canopy.size=V(3.55f,.94f,4.71f);
        canopy.isTrigger=true;
    }
}
