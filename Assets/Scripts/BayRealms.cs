using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    DistantRealms distantRealms;
    void Realms() => distantRealms=new DistantRealms(root,paint);
    void RealmsTick(float t) => distantRealms?.Tick(t);

    // Each realm is drawn in its own coordinates. +Z always leads from the
    // approach into the great hall. Only substantial forms get collision meshes.
    sealed class DistantRealms
    {
        readonly Transform root;
        readonly Material paint;
        readonly System.Random random=new(10731);
        readonly int[] sides={-1,1};
        readonly Color snow=C(0xf2fcff),ice=C(0x88daee),violet=C(0x764496),
            blue=C(0x165692),midnight=C(0x172d5a),gold=C(0xf6b745),light=C(0xffea96),
            green=C(0x08786e),red=C(0xc43c2d),rose=C(0xff768a),pearl=C(0xfff0dc),
            stone=C(0x537398),coral=C(0xff603a),aqua=C(0x4dffde),copper=C(0xa35d43);
        Transform frame;
        BayMesh body,detail;
        float Rand(float from=0,float to=1) => Lerp(from,to,(float)random.NextDouble());
        static Vector3 Up(float height) => Vector3.up*height;
        static Vector3 Disc(float a) => V(Sin(a),Cos(a),0);

        public DistantRealms(Transform root,Material paint)
        {
            this.root=root; this.paint=paint;
            Begin("Winterlight",V(620,32,1280),0);
            SnowCourt();
            Flush("Winterlight • castle and great hall");
            SnowVillage();
            Flush("Winterlight • lantern village");
            Glacier();
            Flush("Winterlight • crystal falls");

            Begin("Cloud gardens",V(1080,215,-1160),90);
            SkyCourt();
            Flush("Cloud gardens • gilded palace");
            CloudBridge();
            Flush("Cloud gardens • bell bridge");
            HangingPeaks();
            Flush("Cloud gardens • mist sea");

            Begin("Pearl garden",V(-490,-38,280),0);
            PearlCourt();
            Flush("Pearl garden • cathedral");
            SeaForest();
            Flush("Pearl garden • reefs");
            MarineLife();
            Tick(0);
        }

        void Begin(string name,Vector3 position,float yaw)
        {
            frame=new GameObject(name).transform;
            frame.SetParent(root,false);
            frame.SetPositionAndRotation(position,Yaw(yaw));
            body=new BayMesh(); detail=new BayMesh();
        }

        void Flush(string name)
        {
            body.Finish(name,frame,paint,true);
            detail.Finish(name+" • ornaments",frame,paint,false,false);
            body=new BayMesh(); detail=new BayMesh();
        }

        // A ribbon of wedge stones with open space beneath, in the vertical XY plane.
        void Arch(Vector3 foot,float radius,float spring,float band,float depth,Color color,int count=15)
        {
            foreach(int side in sides)
                body.Box(foot+V(side*(radius+band*.5f),spring*.5f,0),V(band,spring,depth),color);
            var center=foot+Up(spring);
            for(int j=0;j<count;j++)
            {
                float a=PI*((j+.5f)/count-.5f);
                float chord=2*(radius+band)*Tan(.5f*PI/count);
                body.Box(center+Disc(a)*(radius+.5f*band),V(chord,band,depth),
                    color*((j&1)==0?.935f:1),Quaternion.Euler(0,0,-a*Rad2Deg));
            }
        }

        void Halo(BayMesh b,Vector3 center,float radius,float wire,Color col,int segments=32)
        {
            for(int j=0;j<segments;j++)
            {
                float delta=2*PI/segments;
                b.Pole(center+Disc(j*delta)*radius,center+Disc((j+1)*delta)*radius,wire,wire,col,5);
            }
        }

        void Medallion(Vector3 center,float r,Color rim,Color core,int points)
        {
            var near=Vector3.back;
            detail.Pole(center,center+near*.32f,r,r,rim,24);
            center+=near*.34f;
            detail.Pole(center,center+near*.14f,.88f*r,.88f*r,core,24);
            center+=near*.18f;
            for(int i=0;i<points;i++)
            {
                var tip=Disc(i*2*PI/points);
                var d=V(tip.y,-tip.x,0);
                var p=center+tip*r*.33f;
                detail.Face(center,p+d*(.11f*r),center+tip*r*.84f,p-d*(.11f*r),rim);
            }
        }

        void Road(float start,float end,float width,Color bed,Color edge)
        {
            var p=V(0,.025f,(start+end)*.5f);
            detail.Box(p,V(width,.045f,end-start),bed);
            foreach(int side in sides)
            {
                detail.Box(p+V(side*(width*.5f-.43f),.04f,0),V(.82f,.05f,end-start),edge);
                detail.Box(p+V(side*(width*.5f-1.27f),.04f,0),V(.19f,.05f,end-start),edge);
            }
            for(float z=start+4;z<end-1;z+=4)
                detail.Box(V(0,.048f,z),V(width-.24f,.008f,.036f),bed*.78f);
        }

        void Spire(Vector3 foot,float r,float h,int floors,bool banner)
        {
            const int n=12;
            var shoulder=foot+Up(.62f*h);
            body.Pole(foot-Up(.2f),shoulder,r,r*.88f,snow,n,C(0xbfdcff));
            detail.Pole(foot,foot+Up(.08f*h),r*1.175f,r,stone,n);
            // Tall lancets are attached to the octagonal drum in local radial frames.
            for(int level=0;level<floors;level++)
            {
                float stride=.49f*h/floors;
                var sill=foot+Up(.095f*h+level*stride);
                float width=r*(.985f-.094f*level/floors);
                detail.Pole(sill,sill+Up(.48f),width*1.046f,width*1.046f,ice,n);
                for(int j=0;j<6;j++)
                {
                    float angle=j*60;
                    var outward=Ring(angle*Deg2Rad);
                    var p=sill+outward*width+Up(stride*.445f);
                    detail.Box(p,V(r*.29f,stride*.62f,r*.10f),blue,Yaw(angle));
                    detail.Box(p+outward*(r*.056f),V(r*.156f,stride*.53f,.16f),
                        (level+j)%3==1?light:ice,Yaw(angle));
                    detail.Pole(p+Up(.29f*stride),p+Up(.42f*stride),r*.157f,.01f,blue,4);
                }
            }
            detail.Pole(shoulder-Up(h*.064f),shoulder,r*.9f,r*1.18f,stone,n,snow);
            detail.Pole(shoulder,shoulder+Up(.96f),r*1.21f,r*1.21f,gold,n);
            var eave=shoulder+Up(h*.03f);
            var middle=foot+Up(h*.76f);
            var tip=foot+Up(h);
            detail.Pole(eave-Up(.84f),eave,r*1.37f,r*1.37f,snow,n);
            detail.Pole(eave,middle,r*1.36f,r*.54f,blue,n,ice);
            detail.Pole(middle,tip,r*.54f,.018f,blue,n,snow);
            for(int j=0;j<n;j++)
            {
                var dir=Ring(2*PI*j/n);
                var start=eave+dir*r*1.36f;
                var end=middle+dir*r*.54f;
                detail.Pole(start,end,.17f,.12f,j%3==0?gold:snow,4);
                detail.Pole(end,tip,.12f,.025f,snow,4);
                detail.Pole(start,start-Up(Rand(1,4.5f)),.48f,.02f,ice,5,snow);
            }
            detail.Oval(tip,Vector3.one*r*.109f,gold,8,4);
            if(!banner) return;
            var mast=tip+Up(r*.92f);
            detail.Pole(tip,mast,.16f,.09f,gold,6);
            var edge=mast+V(r*.66f,.22f,.51f);
            detail.Face(mast,edge,edge-Up(.31f*r),mast-Up(.34f*r),rose);
            detail.Face(edge,edge+V(.42f*r,-1,-.6f),edge-Up(.31f*r),edge-Up(.31f*r),red);
        }

        void SnowCourt()
        {
            Road(-238,23,18,C(0xb5e5f7),snow);
            // A tiered fan of turrets, with an open gate, loggias and royal chamber.
            Spire(V(0,0,60),17,157,4,true);
            foreach(int side in sides)
            {
                Spire(V(23*side,0,48),11,121,3,true);
                Spire(V(48*side,0,20),14.5f,101,3,false);
                Spire(V(75*side,0,47),8,87,3,false);
                Spire(V(90*side,0,-17),11,74,2,true);
                Spire(V(62*side,0,-42),8,68,2,false);
                Spire(V(23*side,0,-68),9,58,2,true);
                Spire(V(116*side,0,14),7.5f,54,2,false);
                for(int k=0;k<5;k++)
                {
                    var p=V(side*(35+12*k),0,-44);
                    Arch(p,4.7f,7,1.37f,5,snow,9);
                    detail.Box(p+Up(13.6f),V(12.3f,1.4f,6),ice);
                    detail.Box(p+Up(14.5f),V(12.3f,.68f,6.3f),snow);
                    for(int m=-1;m<=1;m++)
                        detail.Box(p+V(m*4,15.6f,-2),V(2,2,1.5f),snow);
                }
                // Frosted wings flank the central nave.
                var baseWing=V(side*30,0,20);
                body.Box(baseWing+Up(17),V(11,34,45),snow);
                detail.Box(baseWing+Up(34),V(14,1.35f,46),gold);
                for(int j=0;j<6;j++)
                {
                    var window=baseWing+V(-5.6f*side,17,-18+j*7);
                    detail.Box(window,V(.42f,19,3.6f),blue);
                    detail.Box(window+V(-.35f*side,0,0),V(.27f,17,2.24f),ice);
                }
                for(int j=0;j<3;j++)
                    Spire(baseWing+V(0,31,-14+j*14),5.2f,35+10*(j%2),1,false);
                for(int i=0;i<6;i++)
                {
                    var p=V(side*19,0,-30+i*13);
                    body.Pole(p,p+Up(25),1.7f,1.3f,snow,8);
                    detail.Pole(p,p+Up(2.3f),2.5f,1.8f,stone,8);
                    detail.Pole(p+Up(22),p+Up(25),1.4f,2.8f,gold,8);
                }
            }
            Arch(V(0,0,-68),11,11,4.4f,9,snow,17);
            body.Box(V(0,28,-68),V(32,6,9),snow);
            detail.Box(V(0,31,-68),V(33,1.3f,10),ice);
            Medallion(V(0,27.6f,-72.8f),5.66f,gold,blue,8);
            // The double nave opens onto a star window and a snowflake throne.
            Arch(V(0,0,-1),16.5f,17,3.4f,5,ice,21);
            body.Box(V(0,18,38),V(50,37,7),snow);
            Medallion(V(0,21,34),12.8f,blue,ice,12);
            Halo(detail,V(0,21,33.2f),11.65f,.36f,gold);
            body.Box(V(0,3.4f,27),V(5.8f,6.8f,1.2f),gold);
            body.Box(V(0,1.2f,25.3f),V(5.65f,2.4f,3.1f),violet);
            for(int j=-3;j<=3;j++)
            {
                var p=V(j*.91f,5,27);
                detail.Pole(p,p+Up(7-Abs(j)*1.24f),.63f,.01f,ice,6,snow);
            }
        }

        void Chalet(Vector3 center,int side)
        {
            float yaw=90*side;
            var q=Yaw(yaw);
            Vector3 P(float x,float y,float z) => center+q*V(x,y,z);
            void Board(float x,float y,float z,float w,float h,float d,Color color)
                => detail.Box(P(x,y,z),V(w,h,d),color,q);
            var wood=Color.Lerp(C(0x583040),C(0x8f513d),Rand());
            body.Box(P(0,4,0),V(16,8,12),wood,q);
            Board(0,.61f,0,16.6f,1.27f,12.45f,stone);
            for(int j=0;j<10;j++)
                Board(0,1.5f+j*.64f,0,16.52f,.50f,12.13f,wood*1.2f);
            foreach(int s in sides)
            {
                var rot=q*Quaternion.Euler(0,0,-s*32);
                detail.Box(P(s*4.73f,10.33f,0),V(11.58f,.66f,15.1f),blue,rot);
                detail.Box(P(s*4.73f,10.99f,0),V(11.73f,.73f,15.32f),snow,rot);
                float z=s*6.09f;
                detail.Face(P(-8,7.84f,z),P(8,7.84f,z),P(0,13.4f,z),P(0,13.4f,z),wood);
                Board(s*4.9f,4.75f,-6.15f,4.3f,3.7f,.33f,light);
                Board(s*4.9f,4.75f,-6.35f,4.8f,.22f,.27f,wood);
                Board(s*4.9f,4.75f,-6.35f,.21f,4.2f,.27f,wood);
                Board(s*4.9f,2.88f,-6.52f,5,.32f,.87f,snow);
                Board(s*7.76f,4,-6.1f,.61f,8.2f,.63f,copper);
            }
            Board(0,2.6f,-6.31f,3.3f,5.16f,.46f,green);
            Board(0,4.02f,-6.58f,2,.92f,.15f,light);
            Board(0,5.63f,-6.75f,4.72f,.33f,2,snow);
            Board(-4.3f,13,-2,1.68f,6.7f,1.79f,copper);
            Board(-4.3f,16.5f,-2,2.32f,.58f,2.27f,snow);
            detail.Oval(P(.92f,1.97f,-6.68f),Vector3.one*.18f,gold,6,4);
        }

        void SnowVillage()
        {
            foreach(int side in sides)
            {
                for(int i=0;i<4;i++)
                    Chalet(V(side*(i==1?47:39+i*5),0,-190+38*i),side);
                for(int i=0;i<3;i++) Chalet(V(side*(90+i*5),0,-180+43*i),side);
                for(int i=0;i<12;i++)
                {
                    var p=V(side*10.7f,0,-223+i*14);
                    body.Pole(p,p+Up(4.9f),.31f,.17f,midnight,7);
                    detail.Pole(p+Up(4.87f),p+Up(6.5f),.71f,.94f,light,6);
                    detail.Pole(p+Up(6.5f),p+Up(7.62f),1.24f,.04f,blue,6,snow);
                    detail.Pole(p+Up(.1f),p+Up(.89f),.71f,.54f,blue,6);
                }
            }
        }

        void Glacier()
        {
            var pool=V(-177,0,-45);
            detail.Pole(pool,pool+Up(.13f),33,32,C(0x6ac9e9),26);
            for(int i=0;i<15;i++)
            {
                var baseRock=pool+V((i-7)*4.8f,-2,32+3*Cos(i));
                float h=64+8*Sin(.62f*i)+Rand(-3,4);
                var crest=baseRock+Up(h);
                body.Pole(baseRock,crest,9,5.5f,stone,7,ice);
                detail.Oval(crest,V(6,2.7f,6),snow,8,5,.12f);
                for(int j=0;j<4;j++)
                {
                    var a=crest+V(j*1.23f-2.6f,-1,-4.8f);
                    var lip=a+V(.4f,-6,-4.2f);
                    var b=baseRock+V(Rand(-1,1),1,-14+Rand(-2,2));
                    var color=Color.Lerp(ice,snow,Rand(.05f,.82f));
                    detail.Pole(a,lip,1,1.24f,color,6);
                    body.Pole(lip,b,1,1.18f,color,6,snow);
                    detail.Oval(b+Up(2),V(3,3,3),snow,6,4,.29f);
                }
            }
            for(int i=0;i<32;i++)
            {
                float a=Rand(-2.21f,2.21f);
                var p=pool+Ring(a)*Rand(24,30);
                var tip=p+Up(Rand(3,12))+Ring(a)*3;
                body.Pole(p,tip,1.6f,.12f,ice,5,snow);
            }
            NorthernLights();
        }

        // Concave tiled hip roofs. The four corners kick up independently of
        // the ridge, while the fascia and the ribs follow the same curved skin.
        void Roof(Vector3 basePoint,float width,float depth,float rise,Color tiles)
        {
            float ridge=Max(width*.055f,(width-depth)*.5f);
            for(int side=0;side<4;side++)
            {
                Vector3 Surface(float u,float v)
                {
                    float x=Lerp(.5f*width,ridge,v),z=depth*.5f*(1-v);
                    float lift=.47f*(1-v)*(1-v)*u*u*u*u;
                    float y=rise*(v*(.25f+.75f*v)+lift);
                    return basePoint+(side switch
                    {
                        0=>V(x*u,y,-z),1=>V(x,y,z*u),
                        2=>V(-x*u,y,z),_=>V(-x,y,-z*u)
                    });
                }
                const int segments=12;
                for(int k=0;k<segments;k++)
                {
                    float a=2f*k/segments-1,b=2f*(k+1)/segments-1;
                    var p=Surface(a,0);
                    var q=Surface(b,0);
                    detail.Face(p,q,q-Up(.13f*rise),p-Up(.13f*rise),green);
                    detail.Face(p,q,q-Up(.044f*rise),p-Up(.044f*rise),light);
                    for(int j=0;j<5;j++)
                    {
                        float from=.2f*j,to=.2f*(j+1);
                        var v0=Surface(a,from); var v1=Surface(a,to);
                        detail.Face(v0,v1,Surface(b,to),Surface(b,from),tiles*(.87f+.13f*(k%2)));
                        if(k==0)
                            detail.Pole(v0,v1,.035f*rise,.035f*rise,light,5);
                    }
                }
                var start=Surface(-1,0);
                var finial=start+(start-Surface(-1,.12f)).normalized*rise*.32f+Up(.11f*rise);
                detail.Pole(start,finial,.081f*rise,.029f*rise,gold,6);
                detail.Pole(finial,finial+Up(.23f*rise),.04f*rise,.005f*rise,light,5);
            }
            var top=basePoint+Up(rise);
            detail.Pole(top-Vector3.right*ridge,top+Vector3.right*ridge,.083f*rise,.083f*rise,gold,7);
            foreach(int s in sides)
            {
                var p=top+V(s*ridge,0,0);
                detail.Pole(p,p+V(.09f*rise*s,.26f*rise,0),.12f*rise,.023f*rise,gold,6);
            }
        }

        void Pillar(Vector3 p,float h,float r)
        {
            body.Pole(p,p+Up(h),r,.83f*r,red,9);
            detail.Pole(p,p+Up(r*1.66f),r*1.53f,r*1.13f,pearl,9);
            detail.Pole(p+Up(1.66f*r),p+Up(1.95f*r),r*1.24f,r*1.24f,gold,9);
            detail.Pole(p+Up(h-2*r),p+Up(h),r,1.61f*r,gold,9);
            detail.Box(p+Up(h-.53f*r),V(4.25f*r,r,3.9f*r),green);
            detail.Box(p+Up(h+.36f*r),V(6.5f*r,.87f*r,5.6f*r),red);
        }

        void Lantern(Vector3 p,float r)
        {
            detail.Pole(p,p-Up(r*3.61f),r*.058f,r*.057f,gold,5);
            detail.Oval(p-Up(1.66f*r),V(r,1.24f*r,r),C(0xff512d),8,5);
            foreach(int j in sides)
            {
                var ring=p-Up((1.66f+j*.98f)*r);
                detail.Pole(ring-Up(.106f*r),ring+Up(.106f*r),.689f*r,.689f*r,gold,8);
            }
            detail.Pole(p-Up(3.3f*r),p-Up(4.3f*r),.095f*r,.24f*r,red,5);
        }

        void Pagoda(Vector3 ground,float r,int floors)
        {
            for(int i=0;i<floors;i++)
            {
                float w=r*(1-.09f*i);
                var p=ground+Up(r*i*.91f);
                float h=i==0?r*1.24f:r*1.01f;
                body.Box(p+Up(h*.5f),V(1.4f*w,h,1.4f*w),red);
                for(int j=0;j<4;j++)
                {
                    var q=Yaw(90*j);
                    var mid=p+Up(.60f*h);
                    detail.Box(mid+q*V(0,0,-.712f*w),V(.98f*w,h*.39f,.06f*w),light,q);
                    for(int k=-1;k<=1;k++)
                        detail.Box(mid+q*V(.32f*w*k,0,-.756f*w),V(.055f*w,h*.47f,.065f*w),green,q);
                }
                Roof(p+Up(h),w*2.66f,w*2.66f,w*.6f,gold);
                if(i==floors-1)
                {
                    var apex=p+Up(h+w*.53f);
                    detail.Pole(apex,apex+Up(w*1.12f),w*.16f,.035f,gold,8);
                    detail.Oval(apex+Up(w*.69f),Vector3.one*(w*.16f),light,7,4);
                }
            }
        }

        void SkyCourt()
        {
            Road(-180,75,23,pearl,gold);
            // Central opening remains clear along the entire processional way.
            foreach(int s in sides)
            {
                Pillar(V(s*14,0,-105),19,1.41f);
                Pillar(V(s*33,0,-105),12.6f,1.1f);
                detail.Box(V(s*23.5f,12,-105),V(19,2.5f,3.74f),red);
                Roof(V(s*23.5f,14,-105),23,12,5,gold);
                Lantern(V(s*23.5f,10.8f,-105),1.32f);
                Lantern(V(s*10.7f,16.8f,-105),1.5f);
                Pagoda(V(s*87,0,26),14,5);
                Pagoda(V(s*127,0,99),9,4);
                Pagoda(V(s*74,0,-99),9,3);
                // Long vermilion galleries are fully open between the columns.
                for(int n=0;n<4;n++)
                {
                    var p=V(s*53,0,-67+22*n);
                    for(int k=0;k<2;k++)
                    foreach(int a in sides) Pillar(p+V(a*5,0,k*11-10.5f),8.1f,.56f);
                    detail.Box(p+Up(8.41f),V(12,1.56f,22),red);
                    Roof(p+Up(9.15f),19,23,4.9f,C(0x339e95));
                    Lantern(p+V(-s*6.5f,8,0),.82f);
                }
                for(int i=0;i<7;i++)
                {
                    float z=-144+i*25;
                    if(Abs(z+105)<12) continue;
                    var p=V(15*s,0,z);
                    body.Pole(p,p+Up(5),.31f,.27f,red,6);
                    detail.Pole(p+Up(5),p+Up(6.2f),.9f,.76f,light,6);
                    detail.Pole(p+Up(6.17f),p+Up(7.25f),1.13f,.041f,gold,6);
                }
            }
            detail.Box(V(0,18.83f,-105),V(35,3.94f,5.7f),red);
            detail.Box(V(0,18.3f,-108),V(31,2.17f,.61f),green);
            Medallion(V(0,18.68f,-108.42f),2.56f,gold,green,8);
            Roof(V(0,21,-105),42,17,7,gold);
            // Open-front audience hall with a double gilded roof and a sun disk.
            Pagoda(V(0,0,132),19,6);
            for(int k=-4;k<=4;k++)
            {
                if(k==0) continue;
                Pillar(V(k*11,0,45),25,1.53f);
                Lantern(V(k*11,23,40),1.66f);
            }
            foreach(int side in sides)
            {
                for(int i=0;i<4;i++) Pillar(V(side*44,0,57+12*i),25,1.52f);
                body.Box(V(34*side,10,93),V(24,20,2),red);
                for(int i=-3;i<=3;i++) detail.Box(V(side*34+i*3,10,91.9f),V(1.52f,13,.42f),gold);
                Pillar(V(side*16,0,83),25,1.5f);
            }
            body.Box(V(0,25,69),V(94,3.83f,55),green);
            detail.Box(V(0,27.6f,69),V(103,2.4f,59),red);
            Roof(V(0,29,69),114,68,18,gold);
            detail.Box(V(0,40,69),V(75,12,35),red);
            detail.Box(V(0,43,69),V(79,3,37),green);
            Roof(V(0,46,69),90,47,17,gold);
            Medallion(V(0,14.2f,88),9.42f,gold,red,12);
            Halo(detail,V(0,14.2f,86.98f),10.55f,.28f,light,42);
            body.Pole(V(0,0,81),V(0,1.14f,81),3.74f,3.32f,pearl,12);
            detail.Pole(V(0,1.14f,81),V(0,1.39f,81),3.55f,3.55f,gold,12);
            for(int j=0;j<12;j++)
            {
                var d=Ring(j*PI/6);
                detail.Pole(V(0,1.31f,81)+d*1.61f,V(0,3.64f,81)+d*3.09f,.92f,.094f,rose,7,pearl);
            }
            detail.Oval(V(0,3.61f,81),Vector3.one*1.61f,light,14,8);
        }

        void CloudBridge()
        {
            // X decreases towards the northern edge. The bridge meets the terrace
            // at the same height on both sides even though the underslung ribs bow.
            body.Box(V(-182,-1,-5),V(96,2,10),pearl);
            detail.Box(V(-182,.035f,-5),V(96,.064f,6.2f),C(0x6fd1ca));
            foreach(int s in sides)
            {
                float z=-5+s*4.75f;
                body.Box(V(-182,.91f,z),V(96,1.84f,.48f),pearl);
                detail.Box(V(-182,1.94f,z),V(96,.24f,.7f),gold);
                for(int i=0;i<=16;i++)
                {
                    var p=V(-134-6*i,0,z);
                    detail.Box(p+Up(1.42f),V(.92f,2.84f,.92f),snow);
                    detail.Oval(p+Up(3),Vector3.one*.63f,light,7,4);
                    if(i==16) continue;
                    detail.Pole(p-Up(18-16*Sin(PI*i/16)),
                        p+V(-6,-18+16*Sin(PI*(i+1)/16),0),1.62f,1.62f,pearl,8);
                }
            }
            var center=V(-236,0,-5);
            Peak(center,23,false);
            foreach(int s in sides)
            foreach(int k in sides) Pillar(center+V(s*6,0,k*6),10,.68f);
            Roof(center+Up(11),21,21,6.3f,gold);
            var bell=center+V(-2,4,0);
            detail.Pole(bell,bell+Up(6.91f),.27f,.23f,red,7);
            body.Pole(bell-Up(1.3f),bell+Up(2.9f),2.09f,1.32f,green,16);
            detail.Pole(bell-Up(1.54f),bell-Up(.94f),2.52f,2.43f,gold,16);
            detail.Oval(bell-Up(1.81f),Vector3.one*.61f,copper,8,5);
        }

        void Peak(Vector3 top,float r,bool tower)
        {
            body.Pole(top-Up(r*1.82f),top-Up(2),.05f*r,r,stone,10,C(0x9f9eb6));
            body.Pole(top-Up(2),top,r*1.04f,r,green,10,C(0x75c790));
            for(int j=0;j<10;j++)
            {
                var p=top+Ring(PI*j/5)*r*.73f;
                detail.Pole(p-Up(Rand(.88f,1.72f)*r),p-Up(.8f),.03f*r,.29f*r,stone,6,C(0x85b1b3));
                for(int i=-1;i<=1;i++)
                {
                    var vine=top+Ring(PI*j/5+i*.066f)*r*1.03f;
                    detail.Pole(vine-Up(.5f),vine-Up(Rand(.14f,.66f)*r),.6f,.06f,green,4);
                }
            }
            if(tower) Pagoda(top,r*.33f,3);
        }

        void HangingPeaks()
        {
            for(int i=0;i<12;i++)
            {
                float a=i*2*PI/12;
                if(i==9 || i==6) continue;
                var p=Vector3.Scale(Ring(a),V(242,0,257))+Up(4+42*Sin(3.57f*i));
                float r=Rand(15,38);
                Peak(p,r,i%3==0);
                var d=-Ring(a);
                var side=Vector3.Cross(Vector3.up,d);
                for(int j=-4;j<=4;j++)
                {
                    var color=Color.Lerp(C(0x68d3ed),snow,Rand());
                    var lip=p+d*(r*.86f)+side*j*1.06f;
                    var drop=lip+d*(r*.25f)-Up(5);
                    detail.Pole(lip,drop,.91f,1.16f,color,6);
                    detail.Pole(drop,drop-Up(65+Rand(0,25))+d*4,.91f,.28f,color,6,snow);
                }
                var baseCloud=p-Up(r*1.5f);
                for(int j=0;j<10;j++)
                {
                    var q=baseCloud+V(Rand(-31,31),Rand(-6,6),Rand(-31,31));
                    detail.Oval(q,V(Rand(14,34),Rand(6,19),Rand(13,26)),snow,9,5,.16f);
                }
            }
            for(int i=0;i<42;i++)
            {
                var q=Ring(i*.762f)*Rand(221,270)-Up(Rand(30,62));
                detail.Oval(q,V(47,13,32),C(0xe1e6ff),10,5,.12f);
            }
        }

        void NorthernLights()
        {
            var curtain=new BayMesh();
            for(int band=0;band<3;band++)
            {
                for(int i=0;i<=224;i++)
                {
                    float u=i/224f;
                    float x=-368+736*u;
                    float y=98+band*23+24*Sin(7*u+band)+15*Sin(23*u+band);
                    float z=95+band*30+44*Cos(10*u)+19*Sin(28*u+band);
                    var p=V(x,y,z);
                    float width=Rand(56,81)+16*Cos(37*u);
                    var color=Color.Lerp(C(0x29ff9b),C(0x41c2ff),.5f+.5f*Sin(x*.04f+band));
                    float strength=Rand(.32f,.85f)*Sin(PI*u);
                    int k=curtain.Point(p,Vector3.back,color,0);
                    curtain.Point(p+V(1,.087f*width,0),Vector3.back,color,strength);
                    curtain.Point(p+V(3,.36f*width,0),Vector3.back,color,strength*.37f);
                    curtain.Point(p+V(7,width,0),Vector3.back,C(0xb88dff),0);
                    if(i>0) for(int j=0;j<3;j++) curtain.Quad(k+j-4,k+j,k+j+1,k+j-3);
                }
            }
            curtain.Finish("Aurora ribbons",frame,new Material(Resources.Load<Shader>("Aurora")),false,false);
        }

        BayMesh glow;
        void Glimmer(Vector3 center,float radius,Color color)
        {
            // Two intersecting, feathered halos around the solid luminous pearl.
            for(int side=0;side<2;side++)
            {
                var normal=side==0?Vector3.forward:Vector3.right;
                var axis=side==0?Vector3.right:Vector3.forward;
                int core=glow.Point(center,normal,color,.51f);
                for(int j=0;j<8;j++)
                {
                    float a=j*PI/4;
                    glow.Point(center+(axis*Cos(a)+Up(Sin(a)))*radius,normal,color,0);
                    glow.Tri(core,core+j+1,core+(j+1)%8+1);
                }
            }
        }

        void ConchHouse(Vector3 p,float h,float r)
        {
            // Little domed dwellings buttressed by shell ribs.
            var trim=Color.Lerp(rose,gold,Rand());
            body.Pole(p,p+Up(h*.54f),r,r*.96f,C(0x4b81a4),10,green);
            body.Oval(p+Up(h*.54f),V(1.05f*r,.32f*h,1.05f*r),pearl,12,6);
            detail.Pole(p+Up(h*.46f),p+Up(h*.52f),1.07f*r,1.15f*r,trim,12);
            var crown=p+Up(h*.84f);
            for(int j=0;j<10;j++)
            {
                var d=Ring(j*PI/5);
                var b=p+d*r;
                var e=b+Up(h*.53f);
                var knee=e+Up(h*.24f)-d*(r*.24f);
                detail.Pole(e,knee,.23f,.21f,trim,5);
                detail.Pole(knee,crown,.21f,.15f,trim,5);
                var window=b+Up(h*.32f);
                detail.Pole(window,window+d*.28f,r*.19f,r*.19f,gold,8);
                detail.Pole(window+d*.28f,window+d*.36f,r*.142f,r*.142f,light,8);
            }
            detail.Pole(crown,p+Up(h),r*.22f,.07f,gold,7);
            detail.Oval(p+Up(h),Vector3.one*(r*.18f),aqua,7,4);
            Glimmer(p+Up(h),r*.74f,aqua);
        }

        void PearlCourt()
        {
            glow=new BayMesh();
            Road(-104,6,13,C(0x688ba2),gold);
            // Swimming is possible through the arches and into the open shell.
            foreach(int s in sides)
            {
                Arch(V(s*32,0,-5),9,8,1.7f,5,C(0x8cd6c6));
                ConchHouse(V(27*s,0,16),27,9.5f);
                ConchHouse(V(44*s,0,30),24,7.8f);
                ConchHouse(V(57*s,0,-14),19,7.2f);
                ConchHouse(V(71*s,0,9),16,8.5f);
                for(int i=0;i<5;i++)
                {
                    var p=V(s*(84+18*Sin(.82f*i)),0,-85+22*i);
                    ConchHouse(p,Rand(11,24),Rand(4.7f,7.5f));
                }
                // Broken processional colonnade with scattered marble drums.
                for(int j=0;j<11;j++)
                {
                    var p=V(s*(13+2.5f*Cos(j)),0,-103+8*j);
                    float h=Rand(2,11);
                    body.Pole(p,p+Up(h),1.1f,.86f,C(0x7396a2),9,pearl);
                    detail.Pole(p,p+Up(.96f),1.7f,1.6f,stone,10);
                    detail.Pole(p+Up(h-.44f),p+Up(h),1.25f,1.44f,gold,9);
                    if(j%3==0)
                    {
                        var q=p+V(2*s,1,0);
                        body.Pole(q,q+V(5*s,0,2),1.05f,.93f,pearl,8);
                    }
                    else
                    {
                        detail.Oval(p+Up(h+.88f),Vector3.one,aqua,8,4);
                        Glimmer(p+Up(h+.88f),3.3f,aqua);
                    }
                }
                for(int j=0;j<4;j++)
                    Arch(V(s*(57+15*j),0,45),6,12-j,1.5f,3.51f,stone,9);
            }

            // A fan of nacreous flutes rising behind a pearl on a lotus pedestal.
            var foot=V(0,0,14);
            for(int i=-9;i<=9;i++)
            {
                float a=i*.149f;
                var rib=Disc(a);
                var outer=foot+rib*(30+2*Cos(i*.7f))+V(0,0,-6*Abs(a));
                var mid=Vector3.Lerp(foot,outer,.63f)+V(0,0,5);
                var color=Color.Lerp(C(0x8659bc),rose,Cos(a)*Cos(a));
                body.Pole(foot,mid,.54f,2.07f,color,7,pearl);
                body.Pole(mid,outer,2.16f,1.88f,pearl,7,color);
                detail.Oval(outer,V(1.94f,2.09f,1.75f),color,7,5);
                detail.Pole(mid+Vector3.back*2,outer+Vector3.back*2,.24f,.14f,gold,5);
                detail.Oval(outer+Up(1.5f),Vector3.one*.55f,light,6,4);
                Glimmer(outer+Up(1.5f),2.37f,rose);
            }
            var orb=V(0,22,5);
            Halo(detail,orb,8.6f,.27f,gold,48);
            detail.Oval(orb,Vector3.one*5.8f,C(0xd0fff3),24,14);
            Glimmer(orb+Vector3.back*5.71f,14,aqua);
            foreach(int s in sides)
            {
                var basePillar=V(14*s,0,1);
                body.Pole(basePillar,basePillar+Up(19),2.1f,1.74f,green,12,ice);
                detail.Pole(basePillar+Up(18),basePillar+Up(20),3,3.3f,gold,12);
                detail.Pole(basePillar+Up(20),basePillar+Up(27),3.2f,.04f,rose,8,pearl);
            }
            Arch(V(0,0,-10),10,6,1.53f,3.33f,pearl);
            Halo(detail,V(0,8,-11.79f),9.91f,.22f,gold);
            body.Pole(V(0,0,4),V(0,.68f,4),5.2f,4.67f,stone,16);
            for(int i=0;i<16;i++)
            {
                var d=Ring(i*PI/8);
                detail.Pole(V(0,.24f,4)+d*4.4f,V(0,3.3f,4)+d*6.1f,.89f,.02f,rose,8,pearl);
            }
        }

        void CoralFan(Vector3 p,float size,Color color)
        {
            var horizontal=Ring(Rand(1.11f,2.13f));
            var center=p+Up(.32f*size);
            body.Pole(p,center,.113f*size,.08f*size,color,6);
            for(int j=-2;j<=2;j++)
            {
                var knee=center+size*(horizontal*j*.164f+Up(.31f-.048f*Abs(j)));
                var top=knee+size*(horizontal*j*.073f+Up(Rand(.21f,.44f)));
                detail.Pole(center,knee,.067f*size,.05f*size,color,5);
                detail.Pole(knee,top,.05f*size,.018f*size,color,5,pearl);
                detail.Pole(knee,knee+size*(horizontal*.12f+Up(.18f)),
                    .031f*size,.005f*size,color,4,pearl);
            }
        }

        void SeaForest()
        {
            foreach(int side in sides)
            {
                for(int i=0;i<34;i++)
                {
                    float z=Rand(-106,49);
                    var p=V(side*Rand(23,130),0,z);
                    if(z> -24 && Abs(p.x)<80) continue;
                    float h=Rand(1.7f,6.7f);
                    body.Oval(p,V(Rand(3,7),h,Rand(2,6)),C(0x516192),8,5,.23f);
                    var color=Color.Lerp(C(0xef4080),coral,Rand());
                    CoralFan(p+Up(h*.77f),Rand(3.2f,8.72f),color);
                    for(int k=0;k<4;k++)
                    {
                        var q=p+Ring(k*1.72f)*4;
                        float r=Rand(.37f,1.46f);
                        var end=q+Up(Rand(1.4f,5.08f));
                        var paint=Color.Lerp(violet,rose,Rand());
                        detail.Pole(q,end,r*.4f,r,paint,7);
                        detail.Pole(end,end+Up(.29f),r*.97f,r*1.04f,light,7);
                        detail.Pole(end+Up(.3f),end+Up(.343f),r*.77f,r*.77f,violet,7);
                    }
                }
                // Tall reef lanterns lean away from the open waterway.
                for(int i=0;i<21;i++)
                {
                    var p=V(side*Rand(48,130),0,Rand(-106,58));
                    float h=Rand(12,28);
                    var cap=p+V(side*Rand(2,5),h,0);
                    var bend=Vector3.Lerp(p,cap,.5f)-V(4*side,0,1);
                    var color=i%2==0?aqua:C(0xff91de);
                    body.Pole(p,bend,.74f,.52f,violet,6);
                    body.Pole(bend,cap,.52f,.31f,violet,6,color);
                    float r=Rand(2.04f,4.51f);
                    detail.Oval(cap,V(r,r*.38f,r),color,10,5,.13f);
                    Glimmer(cap+Vector3.back*r*.77f,r*2.2f,color);
                    for(int j=0;j<7;j++)
                    {
                        var a=cap+Ring(j*2*PI/7)*.84f*r;
                        var b=a-Up(Rand(1.4f,4.1f));
                        detail.Pole(a,b,.076f,.037f,pearl,4);
                        detail.Oval(b,Vector3.one*.22f,color,5,3);
                    }
                }
            }
            for(int i=0;i<510;i++)
            {
                var p=V(Rand(-121,121),Rand(2,30),Rand(-107,52));
                float r=Rand(.031f,.116f);
                detail.Oval(p,Vector3.one*r,light,4,2);
                Glimmer(p,4*r,aqua);
            }
            var material=new Material(Resources.Load<Shader>("Aurora"));
            material.SetFloat("_Sea",1);
            glow.Finish("Reef lights",frame,material,false,false);
        }

        Transform manta;
        readonly Transform[] shoals=new Transform[5];
        readonly Transform[] whip=new Transform[9];
        Mesh mantle;
        Renderer dorsal;
        Vector3[] rest,positions,normals;
        const int Spans=36, Rows=12;

        void MarineLife()
        {
            manta=new GameObject("Moonspot • giant manta").transform;
            manta.SetParent(frame,false);
            var skin=new BayMesh();
            // Broad leading edges taper towards a pair of recurved wingtips.
            // Keep both surfaces connected around the entire trailing edge.
            int sheet=(Spans+1)*(Rows+1);
            for(int side=0;side<2;side++)
            for(int u=0;u<=Spans;u++)
            for(int v=0;v<=Rows;v++)
            {
                float wing=2f*u/Spans-1,w=Abs(wing),t=v/(float)Rows;
                float front=6.9f-3.1f*w-6.4f*w*w;
                float rear=-2.6f-4.3f*(1-w)*(1-w);
                float z=Lerp(front,rear,t),y=Sin(t*PI)*(.28f+1.58f*Exp(-14f*w*w))*(1-w*w);
                var color=side==0?Color.Lerp(midnight,C(0x23bfb5),.2f+w*.78f):pearl;
                if(side==0 && v>1 && v<9 && w>.15f && Rand()<.19f)color=ice;
                if(v==0 || u==0 || u==Spans) color=pearl;
                int k=skin.Point(V(15.7f*wing,side==0?y:-y*.82f,z),
                    side==0?Vector3.up:Vector3.down,color);
                if(v>0 && u>0)
                {
                    if(side==0) skin.Quad(k-Rows-2,k-1,k,k-Rows-1);
                    else skin.Quad(k-Rows-2,k-Rows-1,k,k-1);
                }
                if(side==1 && (v==0 || v==Rows) && u>0)
                    skin.Quad(k,k-Rows-1,k-Rows-1-sheet,k-sheet);
            }
            var surface=skin.Finish("Manta • diamond wings",manta,paint,false,false);
            mantle=surface.GetComponent<MeshFilter>().sharedMesh;
            mantle.MarkDynamic();
            mantle.bounds=new Bounds(Vector3.zero,V(35,22,18));
            dorsal=surface.GetComponent<Renderer>();
            rest=mantle.vertices;
            positions=new Vector3[rest.Length];
            normals=mantle.normals;

            var head=new BayMesh();
            head.Oval(V(0,0,4.87f),V(3.19f,1.31f,2.44f),C(0x216280),14,8);
            head.Oval(V(0,-.27f,6.54f),V(2.33f,.68f,.88f),pearl,14,6);
            head.Oval(V(0,-.11f,6.73f),V(2.11f,.42f,.78f),midnight,14,6);
            foreach(int s in sides)
            {
                var p=V(s*2.81f,.21f,5.41f);
                head.Oval(p,Vector3.one*.71f,midnight,9,5);
                head.Oval(p+V(s*.26f,0,.36f),Vector3.one*.422f,light,9,5);
                head.Oval(p+V(s*.38f,0,.49f),Vector3.one*.325f,midnight,9,5);
                head.Oval(p+V(s*.35f,.145f,.76f),Vector3.one*.12f,snow,6,4);
                var lip=V(2.12f*s,-.33f,6.42f);
                var tip=lip+V(1.24f*s,.28f,2.03f);
                head.Pole(lip,tip,.61f,.49f,C(0x228997),9,pearl);
                head.Pole(tip,tip+V(-.31f*s,.67f,1.57f),.49f,.064f,pearl,8);
                for(int j=0;j<5;j++)
                    head.Oval(V(s*(1.31f+.28f*j),-1.04f+.061f*j,3.99f-j*.62f),
                        V(.91f,.13f,.131f),midnight,7,4);
                for(int j=0;j<22;j++)
                {
                    float a=j*.285f;
                    head.Oval(V(s*(1.5f+Cos(a)),1.17f-.31f*Cos(a),3.9f+Sin(a)),
                        Vector3.one*Rand(.071f,.181f),aqua,6,4);
                }
            }
            head.Face(V(0,.61f,-3),V(0,2.37f,-6.92f),V(0,.28f,-6.07f),V(0,.12f,-4.7f),blue);
            head.Finish("Manta • cephalic fins",manta,paint,false,false);
            for(int j=0;j<whip.Length;j++)
            {
                var segment=new BayMesh();
                segment.Pole(Vector3.zero,Vector3.back*1.55f,.44f-.045f*j,.395f-.045f*j,midnight,7);
                whip[j]=segment.Finish("Manta • tail",j==0?manta:whip[j-1],paint,false,false);
                whip[j].localPosition=j==0?V(0,0,-5.27f):Vector3.back*1.53f;
            }

            for(int i=0;i<shoals.Length;i++)
            {
                var fish=new BayMesh();
                for(int j=0;j<19;j++)
                {
                    var q=V(Rand(-6,6),Rand(-2,2),Rand(-9,9));
                    float r=Rand(.38f,.86f);
                    var color=i%2==0?gold:rose;
                    fish.Oval(q,V(.26f,.49f,1)*r,color,7,4);
                    fish.Pole(q+Vector3.back*.17f*r,q+Vector3.forward*.11f*r,.43f*r,.42f*r,pearl,6);
                    fish.Face(q+V(0,0,-.76f)*r,q+V(0,.56f,-1.46f)*r,
                        q+V(0,0,-1.21f)*r,q+V(0,-.58f,-1.46f)*r,coral);
                    foreach(int s in sides)
                        fish.Oval(q+V(.186f*s,.11f,.61f)*r,Vector3.one*(.083f*r),midnight,5,3);
                }
                shoals[i]=fish.Finish("Reef shoal",frame,paint,false,false);
            }
        }

        public void Tick(float t)
        {
            float a=t*.108f+.19f;
            manta.localPosition=V(-14+23*Cos(a),21.21f+1.14f*Sin(t*.68f),-58-15*Sin(a));
            manta.localRotation=Quaternion.LookRotation(V(-23*Sin(a),.9f*Cos(t*.68f),-15*Cos(a)));
            for(int i=0;i<shoals.Length;i++)
            {
                float f=t*(.087f+i*.011f)+i*1.21f;
                shoals[i].localPosition=V(39*Cos(f),5+i*4+1.41f*Sin(4*f),-50+31*Sin(f));
                shoals[i].localRotation=Quaternion.LookRotation(V(-39*Sin(f),3*Cos(4*f),31*Cos(f)));
            }
            if(!dorsal.isVisible) return;
            for(int i=0;i<whip.Length;i++)
                whip[i].localRotation=Quaternion.Euler(3*Sin(t*1.07f-i*.34f),5*Cos(t*1.29f-i*.44f),0);
            for(int u=0;u<=Spans;u++)
            {
                float w=2f*u/Spans-1;
                for(int v=0;v<=Rows;v++)
                {
                    int k=u*(Rows+1)+v,other=k+(Spans+1)*(Rows+1);
                    float flap=Sin(t*1.65f-Abs(w)*1.61f-.077f*v);
                    var offset=Up(w*w*(1.1f+5.87f*flap));
                    positions[k]=rest[k]+offset;
                    positions[other]=rest[other]+offset;
                    normals[k]=V(-w*(.16f+.71f*flap),1,.18f-.35f*v/Rows).normalized;
                    normals[other]=-normals[k];
                }
            }
            mantle.vertices=positions;
            mantle.normals=normals;
        }
    }
}
