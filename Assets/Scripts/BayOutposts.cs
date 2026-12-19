using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    OutlyingSites sites;
    void Outposts() => sites=new OutlyingSites(root,paint);
    void OutpostsTick(float t) => sites.Animate(t);

    sealed class OutlyingSites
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
        readonly Transform[] sails=new Transform[2], trunks=new Transform[6];
        Transform gem, chime;
        BayMesh b=new();

        public OutlyingSites(Transform root,Material paint)
        {
            this.root=root;
            this.paint=paint;
            Citadel(V(-1330,14,605));
            Savanna(V(-1270,16,-1350));
            Caravan(V(1250,9,150));
            Blossom(V(-435,9,-773));
            Grove(V(453,12,-792));
        }
        public void Animate(float t)
        {
            for(int i=0;i<sails.Length;i++)
                sails[i].localRotation=Quaternion.Euler(0,0,t*(16+4*i));
            for(int i=0;i<trunks.Length;i++)
                trunks[i].localRotation=Quaternion.Euler(9*Sin(1.2f*t+i),0,11*Sin(t*.87f+2*i));
            gem.localRotation=Quaternion.Euler(0,t*24,0);
            gem.localPosition=V(453,16+.63f*Sin(t*1.83f),-792);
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

        void Citadel(Vector3 p)
        {
            Pave(p+Vector3.back*98,8,96,stone);
            for(int s=-1;s<=1;s+=2)
            {
                for(int f=-1;f<=1;f+=2)
                {
                    float z=f<0?-35:77;
                    var wall=p+V(s*29,6,z);
                    Box(wall,46,12,3,stone,true);
                    for(int j=-5;j<=5;j++) Box(wall+V(j*4,7,0),2.41f,2.44f,3,pale);
                    Tower(p+V(s*52,0,z),26,7);
                }
                Tower(p+V(s*11,0,-35),21,5.51f);
                Box(p+V(s*52,6,21),3,12,112,stone,true);
                for(int j=0;j<28;j++) Box(p+V(s*52,13,-33+4*j),3,2.44f,2.41f,pale);
                // Bannered keep with steep slate roofs.
                Tower(p+V(s*18,0,26),47,7);
                Tower(p+V(s*16,0,55),62,8);
                for(int j=0;j<3;j++)
                {
                    var q=p+V(s*36,0,-16+j*25);
                    Box(q+Vector3.up*5,12,10,17,pale,true);
                    for(int k=-2;k<=2;k++) Box(q+V(k*2.8f,5,-8.49f),.4f,9.9f,.54f,bark);
                    for(int f=-1;f<=1;f+=2)
                        b.Box(q+V(f*3.2f,12.4f,0),V(9.53f,1.2f,19),wood,Quaternion.Euler(0,0,-39*f));
                    Box(q+V(0,2.14f,-8.6f),2.92f,4.28f,.53f,bark);
                }
            }
            Box(p+V(0,13,-35),15,6.81f,4,stone,true);
            Box(p+V(0,6,77),12,12,3,stone,true);
            Box(p+V(0,18,41),36,36,29,pale,true);
            for(int j=0;j<4;j++)
            {
                Box(p+V(0,7+j*9,41),36.8f,1,29.9f,stone);
                for(int i=-2;i<=2;i++)
                    Box(p+V(5*i,4+j*9,26.44f),1.63f,4,.31f,j==2?butter:ink);
            }
            Box(p+V(0,4.5f,26.15f),7.9f,9,.82f,bark);
            Post(p+V(0,36,41),15,25.5f,1,navy,4);
            Flag(p+V(0,51,41),vermilion);
            // Sword in a split stone at the center of the courtyard.
            Blob(p+Vector3.up*.74f,2.22f,1.73f,1.83f,stone,11,.26f);
            Block(root,p+Vector3.up*1.08f,V(3.4f,2.16f,3));
            Box(p+Vector3.up*3.68f,.56f,3.31f,.17f,pale);
            Box(p+V(0,3.68f,-.1f),.11f,3.19f,.09f,light);
            Box(p+Vector3.up*5.23f,2.66f,.33f,.61f,brass);
            Post(p+Vector3.up*5.4f,1.39f,.18f,.18f,navy);
            Blob(p+Vector3.up*6.88f,.32f,.32f,.32f,brass);
            Finish("Keep of the old sword");
            for(int i=0;i<2;i++)
            {
                var mill=p+V(i==0?-76:76,0,-67+i*16);
                Post(mill,22,6.1f,4.51f,pale,12);
                Post(mill+Vector3.up*22,8,6.22f,.13f,wood,12);
                Block(root,mill+Vector3.up*11,V(10,22,10));
                Box(mill+V(0,2,-5.91f),2.26f,4,.51f,bark);
                Finish("Granary");
                Blob(Vector3.zero,1.71f,1.71f,1.71f,bark);
                for(int j=0;j<4;j++)
                {
                    var q=Quaternion.Euler(0,0,90*j);
                    b.Box(q*V(0,8,0),V(.46f,16,.42f),wood,q);
                    b.Box(q*V(1.67f,10,0),V(3.14f,11.73f,.22f),pale,q);
                    for(int k=0;k<6;k++) b.Box(q*V(1.72f,5+2*k,-.19f),V(3.41f,.16f,.21f),bark,q);
                }
                sails[i]=Finish("Linen sails");
                sails[i].localPosition=mill+V(0,19,-7.4f);
            }
            for(int i=0;i<125;i++)
            {
                var q=p+V(R(-104,111),0,R(-107,95));
                if(Abs(q.x-p.x)<66 && q.z>p.z-45 || Abs(q.x-p.x)<11)continue;
                float h=R(10,23);
                if(q.z<p.z-46 && Abs(Abs(q.x-p.x)-76)<17)continue;
                Post(q,h,.57f,.18f,bark,6);
                for(int k=0;k<3;k++) Post(q+Vector3.up*h*(.26f+.23f*k),h*.47f,h*(.27f-.045f*k),.09f,k==1?green:jade,7);
                Block(root,q+Vector3.up*3,V(1,6,1));
            }
            Finish("Marches • fir forest",false);
        }

        void Tower(Vector3 p,float h,float r)
        {
            Post(p,h,r,r,stone,12);
            Block(root,p+Vector3.up*h*.5f,V(1.72f*r,h,1.72f*r));
            var top=p+Vector3.up*h;
            Post(top-Vector3.up*2,2,r,r*1.27f,pale,12);
            Post(top,h*.36f,r*1.42f,.33f,navy,12);
            Flag(top+Vector3.up*(h*.36f),vermilion);
            for(int i=0;i<8;i++)
            {
                var slit=top+Ring(i*PI/4)*r-Vector3.up*6.18f;
                b.Box(slit,V(.74f,3.56f,.21f),ink,Yaw(i*45));
                b.Box(slit-Vector3.up*3.5f,V(1.92f,3.25f,.26f),vermilion,Yaw(i*45));
                b.Box(slit-Vector3.up*3.5f,V(.43f,2.37f,.31f),butter,Yaw(i*45));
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
                var at=p+V(side*(9+j*4),0,j<2?-4:j<4?1:6);
                Elephant(at,j==2||j==5?.61f:1.31f,side*26,j);
            }
        }

        void Elephant(Vector3 p,float scale,float facing,int index)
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
                for(int s=-1;s<=1;s+=2)
                {
                    var foot=V(i*.73f,0,.44f+.72f*s);
                    Post(foot,2.1f,.392f,.52f,hide);
                    Post(foot,.17f,.421f,.415f,stone);
                }
            }
            var animal=Finish("Acacia elephant");
            animal.localScale=Vector3.one*scale;
            animal.SetLocalPositionAndRotation(p,Yaw(facing));
            Block(animal,V(0,1.72f,0),V(2.54f,3.44f,3.62f));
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
                    var at=p+V((15+22*row)*s,0,-86+i*14);
                    var cover=cloth[(row+i)%6];
                    Box(at+Vector3.up*.82f,6,1.63f,7,bark,true);
                    for(int f=-1;f<=1;f+=2)
                    {
                        Post(at+V(0,0,3*f),4.42f,.11f,.11f,wood,6);
                        b.Box(at+V(f*2.42f,4.13f,0),V(5.47f,.31f,8.91f),cover,Quaternion.Euler(0,0,-f*16));
                        Box(at+V(4.91f*f,3.01f,0),.16f,1.24f,8.94f,cover);
                    }
                    for(int j=-2;j<=2;j++)
                    {
                        var basket=at+V(-2.16f*s,1.63f,j*1.3f);
                        Post(basket,.65f,.33f,.56f,wood,6);
                        Blob(basket+Vector3.up*.65f,.54f,.47f,.54f,cloth[j+2],7);
                    }
                }
            }
            Post(p,.92f,2.19f,2.45f,brass,18);
            Post(p+Vector3.up*.92f,.04f,2.26f,2.26f,light,18);
            Post(p,3.9f,.53f,.24f,blue);
            Post(p+Vector3.up*3,.68f,.37f,1.38f,brass);
            for(int i=0;i<8;i++)
                b.Pole(p+Ring(i*PI/4)*1.26f+Vector3.up*3.61f,p+Ring(i*PI/4)*1.83f+Vector3.up*.91f,.069f,.12f,light,6);
            Block(root,p+Vector3.up*.46f,V(4.22f,.92f,4.22f));
            Finish("Grand bazaar • spice tents and brass fountain");
        }

        void Blossom(Vector3 p)
        {
            Pave(p+Vector3.back*81,6,78,stone);
            // Tiled, upturned eaves. Each roof has four curved slopes.
            var keep=p+V(0,0,44);
            for(int floor=0;floor<5;floor++)
            {
                float r=20-floor*2.94f;
                var at=keep+Vector3.up*floor*10;
                Box(at+Vector3.up*4.92f,2*r,9.84f,2*r,pale,true);
                for(int i=0;i<4;i++)
                {
                    var q=Yaw(i*90);
                    Vector3 Roof(float x,float t)
                    {
                        float width=Lerp(r+4,r-2.6f,t);
                        float y=7.3f+4.37f*t*t+2.43f*Pow(Abs(x),5)*(1-t);
                        return at+q*V(width*x,y,width);
                    }
                    for(int j=-6;j<6;j++)
                    {
                        float a=j/6f,c=(j+1)/6f;
                        b.Pole(Roof(a,0),Roof(c,0),.26f,.26f,brass,6);
                        for(int k=0;k<3;k++)
                            b.Face(Roof(a,k/3f),Roof(a,(k+1)/3f),Roof(c,(k+1)/3f),Roof(c,k/3f),ink);
                    }
                    for(int j=-2;j<=2;j++)
                    {
                        var window=at+q*V(j*r*.39f,4,r);
                        b.Box(window,V(.29f*r,3.02f,.38f),navy,q);
                        b.Box(window,V(.3f,3.16f,.51f),wood,q);
                        b.Box(window,V(.31f*r,.24f,.52f),wood,q);
                    }
                    b.Box(at+q*V(0,1,r),V(2*r,1.32f,.62f),vermilion,q);
                }
            }
            Post(keep+Vector3.up*50,8,9,.11f,ink,4);
            Post(keep+Vector3.up*57,6,.48f,.148f,brass);
            for(int j=0;j<6;j++)
            {
                var q=p+V(0,0,-12*j);
                for(int s=-1;s<=1;s+=2)
                {
                    var foot=q+Vector3.right*s*5;
                    Post(foot,10,.58f,.49f,vermilion,10);
                    Post(foot,1.77f,.64f,.64f,ink);
                    Block(root,foot+Vector3.up*5,V(1.16f,10,1.16f));
                    Blob(q+V(s*3.6f,6.45f,0),.53f,.83f,.54f,amber);
                    var beam=q+V(s*7.1f,10,0);
                    b.Pole(beam,beam+V(s*2.39f,.86f,0),.44f,.41f,ink);
                }
                Box(q+Vector3.up*7.77f,14,.61f,.63f,vermilion);
                Box(q+Vector3.up*9.42f,16.2f,.86f,.97f,vermilion);
                Box(q+Vector3.up*10,14.52f,.54f,1.26f,ink);
            }
            for(int i=0;i<26;i++)
            {
                var trunk=p+V((i%2==0?-1:1)*R(10,21),0,-74+5.31f*Floor(i*.5f));
                float h=R(7,12);
                Post(trunk,h,.82f,.31f,bark);
                Block(root,trunk+Vector3.up*4,V(1.44f,8,1.44f));
                for(int j=0;j<6;j++)
                {
                    var bloom=trunk+Ring(j*2.4f)*4.08f+Vector3.up*(h+R(-1,4));
                    b.Pole(trunk+Vector3.up*4.3f,bloom,.36f,.14f,bark,6);
                    Blob(bloom,4.69f,2.71f,4.25f,Color.Lerp(rose,C(0xffdfdf),R(.21f,1)),8,.23f);
                }
            }
            for(int i=0;i<112;i++)
            {
                var q=p+V((i%2==0?-1:1)*R(33,76),0,R(-66,71));
                var tip=q+V(R(-2,2),R(9,22),R(-1,1));
                b.Pole(q,tip,.24f,.17f,green,6);
                Block(root,q+Vector3.up*3,V(.39f,6,.39f));
                for(int j=0;j<4;j++)
                {
                    var leaf=Vector3.Lerp(tip,q,j*.13f);
                    var dir=Ring(i*2.4f+j*2.5f);
                    b.Pole(leaf,leaf+dir*2.86f+Vector3.up*.93f,.31f,.021f,mint,5);
                }
            }
            Box(p+Vector3.up*.63f,3.2f,1.26f,2.5f,bark,true);
            for(int j=-3;j<=3;j++) Box(p+V(j*.4f,1.38f,0),.17f,.16f,2.47f,wood);
            Finish("Court of the flowering gate");
            Post(V(0,-4,0),1.57f,1.14f,.76f,brass,14);
            Blob(V(0,-2.42f,0),.76f,.62f,.76f,brass);
            Post(V(0,-1.85f,0),1.89f,.09f,.09f,wood);
            Post(V(0,-5.77f,0),1.79f,.12f,.12f,brass);
            chime=Finish("Offering bell");
            chime.localPosition=p+Vector3.up*7.71f;
        }

        void Grove(Vector3 p)
        {
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<48;i++)
                {
                    var at=p+V(s*R(21,128),0,R(-111,97));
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
                for(int i=0;i<12;i++)
                    Mushroom(p+V(s*R(5,10),0,-24-5*i),R(1.74f,6),cloth[i%6]);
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
            var head=p+V(.078f*Sin(p.z),1,.093f*Cos(p.x))*h;
            b.Pole(p,head,h*.104f,h*.057f,pale,8);
            Blob(head,h*.41f,h*.12f,h*.41f,butter,9);
            Blob(head+Vector3.up*.109f*h,h*.47f,h*.174f,h*.47f,color,10);
            for(int i=0;i<6;i++)
            {
                var spot=head+(Ring(i*PI/3)*.342f+Vector3.up*.222f)*h;
                Blob(spot,.058f*h,.034f*h,.058f*h,butter,6);
            }
            var q=Quaternion.FromToRotation(Vector3.up,head-p);
            Block(root,(head+p)*.5f,V(.14f*h,h,.14f*h),q);
        }
    }
}
