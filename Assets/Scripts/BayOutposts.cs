using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    OutlyingSites sites;
    internal Lionwind keep;
    void Outposts(){keep=new Lionwind(root,paint);sites=new OutlyingSites(root,paint);}
    void OutpostsTick(float t) => sites.Animate(t);

    sealed partial class OutlyingSites
    {
        static readonly Color stone=C(0xa59682), pale=C(0xfce8c8), ink=C(0x25334b), navy=C(0x335884),
            brass=C(0xffb83d), butter=C(0xffea89), vermilion=C(0xdd4431), bark=C(0x683734),
            wood=C(0xaa5930), green=C(0x438349), mint=C(0x76bf66), jade=C(0x1b7777),
            blue=C(0x26b3c0), light=C(0x79eef6), pink=C(0xff9fb0), rose=C(0xe65983),
            purple=C(0x743891), amber=C(0xff8827);
        static readonly Color[] cloth={blue,rose,vermilion,purple,jade,amber};
        readonly System.Random dice=new(9321);
        float R(float lo,float hi)=>Lerp(lo,hi,(float)dice.NextDouble());
        readonly Transform root;
        readonly Material paint;
        readonly Transform[] trunks=new Transform[6], herd=new Transform[6], shins=new Transform[24], feet=new Transform[24];
        readonly Vector3[] meadows=new Vector3[6];
        Transform gem, chime, herdView;
        BayMesh b=new();

        public OutlyingSites(Transform root,Material paint)
        {
            this.root=root;
            this.paint=paint;
            // Keep the old seed sequence for the savanna, bazaar and woods.
            for(int i=0;i<48;i++)R(0,1);
            for(int i=0;i<125;i++){
                float x=R(-104,111),z=R(-107,95);
                if(Abs(x)<66 && z> -45 || Abs(x)<11)continue;
                R(10,23);
            }
            Savanna(V(-1270,16,-1350));
            Caravan(V(1250,9,150));
            Blossom(V(-435,9,-773));
            Grove(V(453,12,-792));
        }
        public void Animate(float t)
        {
            if(!herdView && Camera.main)herdView=Camera.main.transform;
            if(!herdView || (herdView.position-meadows[0]).sqrMagnitude<318*318)
            {
                for(int i=0;i<trunks.Length;i++)
                {
                    trunks[i].localRotation=Quaternion.Euler(9*Sin(1.2f*t+i),0,11*Sin(t*.87f+2*i));
                    Graze(i,t);
                }
            }
            gem.localRotation=Quaternion.Euler(0,t*24,0);
            gem.localPosition=V(453,16+.63f*Sin(t*1.83f),-792);
            petalfall.Tick(t);
            chime.localRotation=Quaternion.Euler(0,0,5.4f*Sin(t*1.8f));
        }
        Transform Finish(string name,bool casts=true)
        {
            var result=b.Finish(name,root,paint,false,casts);
            b=new BayMesh();
            return result;
        }
        void Box(Vector3 p,float w,float h,float d,Color col,bool solid=false)
        {
            var size=V(w,h,d);
            b.Box(p,size,col);
            if(solid) Block(root,p,size);
        }
        void Post(Vector3 p,float h,float r,float r2,Color color,int sides=9) =>
            b.Pole(p,p+Vector3.up*h,r,r2,color,sides);
        void Blob(Vector3 p,float x,float y,float z,Color color,int n=8,float rough=0) =>
            b.Oval(p,V(x,y,z),color,n,n/2+1,rough);
        void Flag(Vector3 p,Color color)
        {
            Post(p,8,.19f,.14f,brass);
            b.Face(p+V(0,7.82f,0),p+V(3.51f,8.46f,.38f),p+V(5.11f,4.72f,0),p+V(0,4.46f,0),color);
            Blob(p+Vector3.up*8,.43f,.43f,.43f,brass);
        }
        void Pave(Vector3 p,float width,float length,Color paving)
        {
            for(int i=0;i<length/2;i++)
            {
                var q=p+V(0,.021f,1+2*i);
                Box(q,width,.042f,1.96f,paving*R(.86f,1.02f));
                for(int s=-1;s<=1;s+=2)
                    Box(q+Vector3.right*(width*.5f+.4f)*s,.72f,.084f,1.96f,stone);
            }
        }

        void Savanna(Vector3 p)
        {
            // A seasonal pool and a family of elephants under umbrella thorn trees.
            var pool=p+V(0,0,19);
            Blob(pool,33,.31f,15,blue,28);
            for(int j=0;j<26;j++)
            {
                var q=pool+V(R(-21,21),.31f,R(-7,7));
                Box(q,R(.64f,3.43f),.044f,.11f,light);
            }
            Post(p,4.14f,.79f,.67f,bark);
            for(int k=0;k<5;k++)
                Post(p+Vector3.up*(k*.65f+.38f),.32f,.8f,.8f,k%2==0?amber:blue);
            for(int s=-1;s<=1;s+=2)
            {
                Blob(p+V(.81f*s,4.45f,0),.84f,1.03f,.38f,wood);
                Blob(p+V(.32f*s,4.79f,-.71f),.12f,.13f,.11f,ink);
            }
            Blob(p+Vector3.up*4.6f,.82f,.83f,.78f,stone);
            b.Pole(p+V(0,4.61f,-.69f),p+V(0,3.4f,-1.22f),.26f,.11f,stone);
            Block(root,p+Vector3.up*2.66f,V(1.44f,5.32f,1.44f));
            for(int i=0;i<79;i++)
            {
                var at=p+V(R(-168,151),0,R(-184,80));
                if(Abs(at.z+1450)<36 || Abs(at.x-p.x)<44 && Abs(at.z-p.z)<50)continue;
                float h=R(6,15);
                var basePoint=at+Vector3.up*h*.57f;
                b.Pole(at,basePoint,h*.068f,h*.032f,bark,7);
                for(int j=0;j<4;j++)
                {
                    var branch=at+Ring(j*2.4f)*h*.37f+Vector3.up*h*R(.81f,1);
                    b.Pole(basePoint,branch,.32f,.15f,bark,6);
                    Blob(branch,h*.49f,h*.12f,h*.45f,Color.Lerp(green,C(0xcbba37),R(.12f,.77f)),8,.18f);
                }
                Block(root,at+Vector3.up*2.7f,V(1.1f,5.4f,1.1f));
            }
            Finish("Acacia watering place");
            for(int j=0;j<6;j++)
            {
                int side=j%2==0?-1:1;
                var at=p+V(side*(9+j*4),0,-6.1f+j*.5f);
                Elephant(at,j==2||j==5?.61f:1.31f,j);
            }
        }

        void HerdPose(int i,float t,out Vector3 p,out Quaternion r)
        {
            float side=i%2==0?-1:1, a=t*(side<0?.207f:.224f)+.56f*i;
            p=meadows[i]+V(side*2.19f*Cos(a),0,4.5f*Sin(a));
            r=Quaternion.LookRotation(V(side*2.19f*Sin(a),0,-4.5f*Cos(a)));
        }
        void Graze(int i,float t)
        {
            HerdPose(i,t,out var p,out var r);
            herd[i].SetLocalPositionAndRotation(p,r);
            float size=herd[i].localScale.x,duration=size>1?1.07f:.66f;
            Quaternion inv=Quaternion.Inverse(r);
            for(int j=0;j<4;j++)
            {
                int k=i*4+j;
                Vector3 hoof=V(j%2==0?-.73f:.73f,0,j<2?-.28f:1.16f);
                // Two stance centres in world space keep each foot planted through the turn.
                Vector3 At(float time){
                    HerdPose(i,time,out var pos,out var rot);
                    return inv*((pos-p)/size+rot*hoof);
                }
                float phase=Repeat(t/duration+.23f*i+(j==0?0:j==1?.5f:j==2?.735f:.235f),1);
                float stance=t+(.31f-phase)*duration, lift=Clamp01((phase-.62f)/.38f);
                var contact=Vector3.Lerp(At(stance),At(stance+duration),SmoothStep(0,1,lift))
                            +Vector3.up*(.14f*Sin(PI*lift));
                feet[k].localPosition=contact;
                var axis=hoof+Vector3.up*2.05f-contact;
                shins[k].localPosition=contact;
                shins[k].localRotation=Quaternion.FromToRotation(Vector3.up,axis);
                shins[k].localScale=V(1,axis.magnitude,1);
            }
        }
        void Elephant(Vector3 p,float scale,int index)
        {
            Color hide=C(0x89878c);
            Blob(V(0,2.21f,.49f),1.37f,1.41f,1.96f,hide,12);
            Blob(V(0,2.69f,-1.12f),1.07f,1.13f,1.02f,hide,12);
            for(int i=-1;i<=1;i+=2)
            {
                Blob(V(i*1.01f,2.75f,-1.09f),.77f,1.09f,.31f,hide*.9f,10);
                Blob(V(i*1.04f,2.78f,-1.19f),.65f,.96f,.24f,C(0xb28888));
                Blob(V(.61f*i,2.8f,-1.95f),.106f,.127f,.095f,ink);
                if(scale>1)
                {
                    var tusk=V(.58f*i,2.25f,-1.76f);
                    b.Pole(tusk,tusk+V(.17f*i,-.46f,-.72f),.145f,.114f,pale);
                    b.Pole(tusk+V(.17f*i,-.46f,-.72f),tusk+V(.22f*i,-.26f,-1.08f),.114f,.016f,pale);
                }
            }
            var animal=Finish("Acacia elephant");
            animal.localScale=Vector3.one*scale;
            herd[index]=animal;
            meadows[index]=p;
            var solid=LivingBody.Attach(animal,V(0,1.83f,0),1.18f,4.24f,2,true);
            solid.Add(V(0,1.03f,.35f),.93f,3.28f);
            solid.Add(V(0,2.69f,-1.12f),1.04f,2.3f);
            for(int j=0;j<4;j++){
                int k=4*index+j;
                Post(Vector3.zero,1,.376f,.51f,hide);
                shins[k]=Finish("Elephant leg");
                shins[k].SetParent(animal,false);
                Post(Vector3.zero,.23f,.421f,.392f,stone);
                feet[k]=Finish("Foot pad");
                feet[k].SetParent(animal,false);
            }
            Graze(index,0);
            Vector3 Bend(float u)=>V(0,-1.89f*u+.43f*Pow(u,7),-.86f*u);
            for(int i=0;i<12;i++) b.Pole(Bend(i/12f),Bend((i+1)/12f),.38f-i*.018f,.362f-i*.018f,hide,8);
            trunks[index]=Finish("Trunk");
            trunks[index].SetParent(animal,false);
            trunks[index].localPosition=V(0,2.58f,-1.94f);
        }

        void Caravan(Vector3 p)
        {
            Pave(p+Vector3.back*104,8,100,C(0xf1c079));
            // A turquoise dome above a shaded, open-fronted market hall.
            var hall=p+Vector3.forward*45;
            Box(hall+Vector3.up*14,55,28,34,pale,true);
            Box(hall+Vector3.up*28,58,1.44f,37,blue);
            Blob(hall+Vector3.up*29,17,20,17,jade,24);
            Post(hall+Vector3.up*48,7,1,.09f,brass);
            for(int j=0;j<18;j++)
            {
                var d=Ring(j*PI/9);
                Vector3 Rib(float angle)=>hall+Vector3.up*(29+20*Sin(angle))+d*(17*Cos(angle));
                for(int k=0;k<7;k++) b.Pole(Rib(k*PI/14),Rib((k+1)*PI/14),.22f,.22f,brass,5);
            }
            for(int j=-3;j<=3;j++)
            {
                var door=hall+V(7*j,0,-17.24f);
                Box(door+Vector3.up*6,5.84f,12,.84f,navy);
                Blob(door+Vector3.up*12,2.92f,5.77f,.44f,navy,12);
                Box(door+Vector3.up*6,4.29f,12,1.07f,ink);
                Blob(door+Vector3.up*12,2.12f,4.4f,.63f,ink,12);
                Box(door+Vector3.up*21,4.51f,1.39f,1,blue);
            }
            // The clear lane is wider than the path, so manual steering
            // and the day traders share the same sheltered avenue.
            var shade=new BayMesh();
            var U=Vector3.up;
            Color[] indigo={C(0x254955),C(0xba4d37),C(0x9e6b40),C(0x733445),C(0x31777a),C(0xc88524)};
            Vector3 Stall(int row,int i,int side)
            {
                float depth=row==0?15.1f+1.62f*Sin(1.81f*i+side*.74f)+.89f*Cos(.95f*i+side*1.43f):
                    row==1?32.4f+5.26f*Cos(2.36f*i-side*.96f):55.3f+6*Sin(1.97f*i-side*1.42f);
                float offset=row==0?1.62f*Sin(i*3.18f+.83f*side):1.75f*Sin(1.34f*i+side*2.01f+row*.84f);
                return p+V(depth*side,0,-86+i*14+offset);
            }
            // Stretch the fabric across rigid timber hoops. It hangs lower
            // in the middle of a bay. Wind can lift the unweighted hem.
            void Pavilion(Vector3 at,int side,int row,int i,Color cover)
            {
                var cross=Vector3.right*side;
                int n=row==0?17:11;
                float eave=2.94f+.28f*Sin(i*1.96f+side+row);
                float peak=eave+1.23f+.62f*Cos(.94f*i+side*.67f);
                float radius=4.27f+.23f*Sin(i*1.31f+row);
                var apex=at+U*peak;
                shade.surface=FinishID.Oak;
                foreach(int end in new[]{-1,1}){
                    var join=apex+V(0,0,end*3.16f);
                    shade.Pole(join-U*peak,join+U*.24f,.109f,.088f,bark,7);
                    shade.Pole(join+U*.231f,join+U*.52f,.167f,.013f,brass,8);
                }
                shade.Pole(apex+Vector3.back*radius,apex+Vector3.forward*radius,.113f,.112f,wood,8);
                foreach(int half in new[]{-1,1}){
                    Vector3 Fabric(float t,float z){
                        float sag=.25f*(1-z*z)+.31f*Sin(t*PI);
                        return at+cross*(half*t*(half<0?4.73f:3.46f))+
                            V(0,Lerp(peak,eave,t)-sag+.047f*Sin(PI*n*z),radius*z);
                    }
                    shade.surface=FinishID.Oak;
                    shade.Pole(Fabric(1,-1),Fabric(1,1),.063f,.068f,wood,7);
                    foreach(int j in new[]{-1,1}){
                        var edge=Fabric(1,.74f*j);
                        shade.Pole(apex+V(0,0,3.16f*j),edge,.072f,.069f,bark,6);
                        shade.Pole(at+V(0,1.71f,3.16f*j),edge,.072f,.047f,wood,6);
                        if(half==1 || row>0)continue;
                        // Lanterns are supported by the cross beam, above a
                        // stall corner, away from the buyer's approach.
                        var lamp=edge+cross*1.64f+U*.154f;
                        shade.surface=FinishID.Iron;
                        shade.Pole(lamp,lamp+U*.64f,.021f,.019f,brass,5);
                        shade.Pole(lamp,lamp+U*.125f,.143f,.034f,brass,8);
                        shade.surface=FinishID.Glow;
                        shade.Pole(lamp-U*.299f,lamp,.12f,.138f,butter,8,amber);
                        shade.surface=FinishID.Brass;
                        shade.Pole(lamp-U*.371f,lamp-U*.293f,.047f,.154f,wood,8);
                    }
                    shade.surface=FinishID.Linen;
                    for(int j=0;j<n;j++){
                        float v=2f*j/n-1,w=v+2f/n;
                        var color=j==0||j==n-1?brass:(i%3==1?j%3==0:j%6<2)?pale:cover;
                        if(i%3==2)color=Color.Lerp(color,cover,.65f);
                        for(int k=0;k<5;k++){
                            float a=k*.2f;
                            shade.Face(Fabric(a,v),Fabric(a,w),Fabric(a+.2f,w),Fabric(a+.2f,v),color);
                        }
                        var l=Fabric(1,v);var r=Fabric(1,w);
                        var dir=half*cross;
                        float h=.312f+.149f*Sin(i*3.14f+j*.21f);
                        int first=shade.Point(l,dir,cover);
                        shade.Point(r,dir,cover);
                        shade.Point(r-U*h,dir,color,.26f);
                        shade.Point((l+r)*.5f-U*(h+.19f),dir,color,.47f);
                        shade.Point(l-U*h,dir,color,.28f);
                        shade.Quad(first,first+1,first+2,first+4);
                        shade.Tri(first+2,first+3,first+4);
                    }
                }
                // Dyed carpets hang from the rear edge of selected stalls.
                // Alternate height and breadth so that the side aisles open up.
                if((row+i+side+8)%3==0)return;
                for(int nCarpet=0;nCarpet<3;nCarpet++){
                    var atBar=at+cross*2.85f+V(0,eave+.09f,nCarpet*1.81f-1.72f);
                    var color=indigo[(nCarpet*2+i+side+6)%6];
                    shade.Box(atBar-U*.82f,V(.073f,1.79f,1.721f),color);
                    foreach(int end in new[]{-1,1}){
                        shade.Box(atBar-cross*.046f+U*(-.82f+.71f*end),V(.034f,.093f,1.721f),butter);
                        shade.Box(atBar-cross*.047f+V(0,-.82f,.724f*end),V(.032f,1.79f,.066f),brass);
                    }
                    var medallion=atBar-cross*.069f-U*.82f;
                    shade.Box(medallion,V(.047f,.726f,.726f),brass,Quaternion.Euler(45,0,0));
                    shade.Box(medallion-cross*.031f,V(.048f,.49f,.49f),color,Quaternion.Euler(45,0,0));
                }
            }
            // Sailcloth over the first crossing, then a glimpse of clear
            // sky. The lowest rope is well above carts and road vehicles.
            foreach(int i in new[]{0,2,5}){
                var left=Stall(0,i,-1)+V(-.41f,7.73f,0);
                var right=Stall(0,i,1)+V(.33f,7.04f,0);
                shade.surface=FinishID.Oak;
                foreach(var q in new[]{left,right}){
                    shade.Pole(V(q.x,p.y,q.z),q+U*.34f,.142f,.071f,bark,8);
                    shade.Pole(q+U*.317f,q+U*.689f,.153f,.009f,brass,9);
                    shade.Pole(q-Vector3.forward*3.46f,q+Vector3.forward*3.46f,.111f,.115f,wood,8);
                }
                shade.surface=FinishID.Linen;
                for(int j=0;j<13;j++){
                    float width=.458f;
                    Vector3 Sheet(float t,float a)=>Vector3.Lerp(left,right,t)+V(.16f*Sin(PI*t)*a,
                        -1.68f*Sin(PI*t)+.21f*Cos(a*.38f)-.17f*Cos(a*PI),width*(a-6.5f)+.68f*Sin(t*PI));
                    bool gap=(j>1&&j<11&&i!=0)||(j==3&&i==0);
                    for(int k=0;k<19;k++){
                        float t=k/19f,v=(k+1)/19f;
                        var a=Sheet(t,j);var b1=Sheet(v,j);
                        if(j==0||j==12||gap&&j==7)
                            shade.Pole(a,b1,.028f,.021f,bark,4);
                        var c=j%5==0?C(0xa5442d):j%3==0?C(0xeaa64e):C(0xffe2ad);
                        if(!gap)shade.Face(a,b1,Sheet(v,j+1),Sheet(t,j+1),c);
                        if(gap&&j==7){
                            var h=shade.Point(a,Vector3.back,c);
                            shade.Point(b1,Vector3.back,c);
                            shade.Point((a+b1)*.5f+V(.27f,-.674f,.16f),Vector3.back,c,.92f);
                            shade.Tri(h,h+1,h+2);
                        }
                    }
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                var tower=hall+V(s*31,0,-19);
                Post(tower,37,4.83f,3.61f,pale,14);
                Block(root,tower+Vector3.up*18,V(8,36,8));
                for(int j=1;j<=4;j++)
                {
                    Post(tower+Vector3.up*j*8,1.82f,4.55f,5.62f,blue,14);
                    Post(tower+Vector3.up*(j*8+1.82f),.41f,5.65f,5.65f,brass,14);
                }
                Blob(tower+Vector3.up*37,4.22f,6.81f,4.22f,brass,14);
                Post(tower+Vector3.up*43,4,.42f,.052f,brass);
                for(int row=0;row<3;row++)
                for(int i=0;i<8;i++)
                {
                    var at=Stall(row,i,s);
                    var cover=indigo[(row+2*i+(i/3)+(s>0?1:4))%6];
                    // The outer bays stay economical. The counter facing the public
                    // lane has a low toe board, linen valance and fired serving bowls.
                    bool close=row==0;
                    float level=close?.92f:1.63f;
                    Box(at+Vector3.up*(level/2),6,level,7,bark,true);
                    if(close)SpiceBench(at,s,cover,i);
                    Pavilion(at,s,row,i,cover);
                    for(int j=-2;j<=2;j++)
                    {
                        if(close)continue;
                        var basket=at+V(-2.16f*s,1.63f,j*1.3f);
                        Post(basket,.65f,.33f,.56f,wood,6);
                        Blob(basket+Vector3.up*.65f,.54f,.47f,.54f,cloth[j+2],7);
                    }
                }
            }
            shade.Scenery("Seven Wells • silks at the spice crossing",root,marketCraft);
            Cistern(p);
            Block(root,p+Vector3.up*.46f,V(4.22f,.92f,4.22f));
            Finish("Grand bazaar • spice tents and brass fountain");
        }

        void Blossom(Vector3 p)
        {
            petalfall=new Petalfall(root,paint,p);
            chime=petalfall.chime;
        }

        void Grove(Vector3 p)
        {
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<48;i++)
                {
                    var at=p+V(s*R(21,128),0,R(-111,97));
                    if(Abs(at.x-p.x)<48 && at.z< -763)continue;
                    float h=R(9,32);
                    Mushroom(at,h,cloth[i%6]);
                    if(i%3==0)
                        for(int k=0;k<4;k++) Mushroom(at+Ring(2.4f*k)*h*.16f,R(1.48f,4.28f),amber);
                }
                Finish("Lantern cap woods");
            }
            // A broken colonnade frames the orbiting crystal above the altar.
            for(int j=0;j<14;j++)
            {
                float angle=j*PI/7;
                if(Cos(angle)<-.87f) continue;
                var foot=p+Ring(angle)*16;
                float high=j%3==0?14:R(4,10);
                Box(foot+Vector3.up*.69f,3.73f,1.38f,3.73f,stone,true);
                Post(foot,high,1.42f,1.16f,navy,8);
                Post(foot+Vector3.up*high,.56f,1.47f,1.66f,brass,8);
                Block(root,foot+Vector3.up*high*.5f,V(2.52f,high,2.52f));
                Blob(foot+Vector3.up*high,2.16f,1.31f,2.11f,jade,8,.23f);
                for(int k=0;k<3;k++) Mushroom(foot+Ring(k*2.4f)*2.63f,1.45f+k*.83f,amber);
            }
            for(int j=0;j<28;j++)
            {
                Vector3 Arc(int k)=>p+V(7*Cos(k*PI/14),8.63f+7*Sin(k*PI/14),4.2f);
                b.Pole(Arc(j),Arc(j+1),.68f,.68f,navy,8);
                Blob(Arc(j),.77f,.77f,.77f,j%2==0?butter:light);
            }
            for(int s=-1;s<=1;s+=2)
            {
                var pedestal=p+V(5.44f*s,0,4.2f);
                Post(pedestal,4.19f,1.19f,.77f,navy);
                Block(root,pedestal+Vector3.up*2,V(2.15f,4,2.15f));

            }
            Post(p,1.31f,2.31f,1.97f,navy,12);
            Post(p+Vector3.up*1.31f,.29f,2.22f,2.22f,butter,12);
            Block(root,p+Vector3.up*.77f,V(4,1.54f,4));
            Finish("The broken meridian");
            Post(V(0,-1.55f,0),1.63f,.01f,1.37f,blue,6);
            Post(V(0,.08f,0),1.94f,1.37f,.01f,light,6);
            for(int i=0;i<6;i++)
                Blob(Ring(i*PI/3)*2.74f+Vector3.up*Sin(i*5),.19f,.19f,.19f,butter);
            gem=Finish("Floating star");
            gem.localPosition=p+Vector3.up*4;
        }

        void Mushroom(Vector3 p,float h,Color color)
        {
            if(p.x>477 && p.z> -832 && p.z< -694)return; // leave the new channel clear after consuming the original seed
            var head=p+V(.078f*Sin(p.z),1,.093f*Cos(p.x))*h;
            var knee=Vector3.Lerp(p,head,.57f)+Ring(p.x+p.z)*(.045f*h);
            b.Pole(p-Vector3.up*.4f,knee,h*.119f,h*.061f,Color.Lerp(stone,pale,.64f),9,pale);
            b.Pole(knee,head,h*.061f,h*.162f,pale,9,butter);
            Bonnet(b,head,h*.43f,h*(.195f+.068f*Sin(p.z)),Color.Lerp(C(0xa06039),color,.35f),p.x,h>8?24:10);
            var q=Quaternion.FromToRotation(Vector3.up,head-p);
            Block(root,(head+p)*.5f,V(.14f*h,h,.14f*h),q);
        }
    }
}
