using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // Survey datum at the centre of the old winding cage. The south door
    // and face remain at z=-311, including during the thirteenth chime.
    public static readonly Vector3 BelfryBase=V(14,4.14f,-304);
    public static readonly Vector3 BelfryCall=V(1.30f,0,-1.72f);
    public const float BelfryRise=22;
    const int WinderCount=140;
    static float WinderY(float step)
    {
        // Rest a couple of treads at both ends of every half revolution.
        float flight=Floor(step/20);
        return (flight+InverseLerp(2,18,step-flight*20))*BelfryRise/7;
    }
    static Vector3 Winder(float step,float radius)
        =>Ring(PI*(.5f-step/20))*radius+Vector3.up*WinderY(step);
    public static Vector3 BelfryPoint(float t)=>BelfryBase+Winder(Clamp01(t)*WinderCount,3.38f);
    public void MusicBarrel(float t)=>aurelia.BarrelPose(t);
    public void BelfryLift(float t,float open)=>aurelia.LiftPose(Clamp01(t),Clamp01(open));

    sealed partial class BellTown
    {
        Transform lift,weights,bellClapper,musicRoll;
        readonly Transform[] landingGates=new Transform[4], cogs=new Transform[6];
        static readonly Color verdigris=C(0x225358),steelBlue=C(0x364b60),tile=C(0x8f4736),
            champagne=C(0xf4cc87),cap=C(0x17485b);

        bool InBelfry(Vector3 p)
        {
            var v=p-BelfryBase;
            return Abs(v.x)<4.98f && v.z>-6.99f && v.z<5.06f && v.y>-.5f && v.y<BelfryRise-.1f;
        }

        void OldClock()
        {
            var f=Frame("The winding house",BelfryBase);
            var shell=new BayMesh();
            var trim=new BayMesh();
            var light=new BayMesh();
            var floor=new BayMesh();
            floor.Box(V(0,-.22f,-.9f),V(10.56f,.44f,12.95f),oak);
            // The top landing overlooks the entire open well to the north.
            floor.Box(V(0,BelfryRise-.15f,-4.32f),V(10.59f,.3f,6.14f),oak);
            foreach(int s in signs)
                floor.Box(V(s*3.25f,BelfryRise-.15f,-.615f),V(4.03f,.3f,1.25f),oak);
            floor.Finish("Watch floor and open loggia",f,paint,true).gameObject.layer=TerrainLayer;
            for(int level=0;level<2;level++)
            {
                float y=level*BelfryRise;
                for(int j=0;j<(level==0?24:11);j++)
                    trim.Box(V(0,y+.003f,-6.80f+.49f*j),V(9.99f,.015f,.482f),j%4==2?tile:cider);
                // A twelve-pointed compass of differently cut woods at both sills.
                var center=V(0,y+.019f,-4.40f);
                for(int j=0;j<48;j++)
                {
                    Vector3 A(float u)=>Ring(u*PI/24);
                    var a=A(j);var b=A(j+1);
                    trim.Face(center+a*1.81f,center+a*1.92f,center+b*1.92f,center+b*1.81f,j%4==0?brass:ink);
                    trim.Face(center+a*.08f,center+a*1.81f,center+b*1.81f,center+b*.08f,verdigris);
                    if(j%4!=0)continue;
                    var tip=center+Up(.008f)+a*(j%12==0?1.76f:1.34f);
                    var hub=center+Up(.008f);
                    trim.Face(hub,hub+A(j-2)*.64f,tip,hub+a*.65f,champagne);
                    trim.Face(hub,hub+a*.65f,tip,hub+A(j+2)*.64f,cider);
                }
            }
            TowerWalls(f,shell,trim,light);
            Spiral(f,trim,light);
            LiftWorks(f,trim,light);
            ClockCabinet(f,trim,light);
            HighBell(f,shell,trim,light);
            MusicBox(f,trim,light);
            shell.Finish("Limestone arches and leaded cupola",f,paint);
            trim.Finish("Verdigris ironwork and casements",f,paint);
            var details=light.Finish("Enamel and lamp glass",f,warm,false,false);
            rooms.Add(new Room{frame=f,detail=details.gameObject,size=Vector2.zero});
        }

        void Spiral(Transform f,BayMesh m,BayMesh glowwork)
        {
            // The oak steps follow a single welded collision strip. Every edge
            // is shared between flights, so the capsule cannot catch a riser.
            var ramp=new BayMesh();var rail=new BayMesh();
            const float inside=2.11f,outside=4.60f;
            for(int i=0;i<=WinderCount;i++)
            {
                var a=Winder(i,inside);var b=Winder(i,outside);
                var k=ramp.Point(a,Vector3.up,oak);
                ramp.Point(b,Vector3.up,oak);
                if(i>0)ramp.Quad(k-2,k,k+1,k-1);
                if(i==WinderCount)break;
                var c=Winder(i+1,inside);var d=Winder(i+1,outside);
                float dy=Max(0,(c.y-a.y)*.5f);
                var fleck=i%4==0?C(0xd29c62):i%4==2?C(0xb6754e):C(0xc58754);
                var u=a+Up(dy);var v=b+Up(dy);var w=c-Up(dy);var x=d-Up(dy);
                m.Face(u,w,x,v,fleck);
                m.Face(u,v,v-Up(.24f),u-Up(.24f),oak);
                m.Face(a-Up(.21f),b-Up(.21f),d-Up(.21f),c-Up(.21f),oak);
                m.Face(u,w,c-Up(.24f),a-Up(.24f),ink);
                m.Face(b-Up(.24f),d-Up(.24f),x,v,ink);
                m.Pole(u,v,.019f,.019f,brass,5);
                foreach(float r in new[]{inside,outside})
                {
                    var baseA=Winder(i,r);
                    var baseB=Winder(i+1,r);
                    var topA=baseA+Up(.99f);var topB=baseB+Up(.99f);
                    // Convex strips would bridge turns. Two-sided triangle
                    // ribbons instead follow the inner and outer balustrades.
                    rail.Face(baseA-Up(.08f),baseB-Up(.08f),topB,topA,ink);
                    rail.Face(baseB-Up(.08f),baseA-Up(.08f),topA,topB,ink);
                    m.Pole(topA,topB,.051f,.051f,cider,7);
                    m.Pole(baseA+Up(.30f),baseB+Up(.30f),.018f,.018f,ink,4);
                    m.Pole(baseA-Up(.14f),baseB-Up(.14f),.036f,.036f,brass,5);
                    m.Pole(baseA-Up(.055f),topA,.043f,.024f,ink,5);
                    if(i%5==0)
                    {
                        glowwork.Pole(topA-Up(.23f),topA-Up(.15f),.056f,.068f,brass,6);
                        glowwork.Oval(topA+Up(.065f),V(.091f,.13f,.091f),champagne,7,4);
                    }
                    else
                    {
                        var jewel=baseA+Up(.64f);
                        m.Pole(jewel-Up(.14f),jewel,.034f,.073f,verdigris,4);
                        m.Pole(jewel,jewel+Up(.14f),.073f,.034f,brass,4);
                    }
                }
            }
            var bed=ramp.Finish("Helix • continuous stair bed",f,paint,true,false);
            bed.gameObject.layer=TerrainLayer;
            bed.GetComponent<MeshRenderer>().enabled=false;
            var bars=rail.Finish("Helix • guards",f,paint,true,false);
            bars.GetComponent<MeshRenderer>().enabled=false;
            // Guard the open north edge of the high gallery without blocking
            // the west stair exit. The landing is completely level at its join.
            void Guard(float left,float right)
            {
                var p=V(left,BelfryRise,0);
                int n=CeilToInt((right-left)*3);
                var cap=p+Up(1.04f);
                m.Pole(cap,cap+Vector3.right*(right-left),.064f,.064f,brass);
                for(int i=0;i<=n;i++)
                {
                    var foot=p+Vector3.right*((right-left)*i/n);
                    m.Pole(foot,foot+Up(1.04f),.035f,.026f,ink,6);
                }
                Block(f,p+V((right-left)*.5f,.52f,0),V(right-left,1.04f,.1f));
            }
            Guard(-5.14f,-outside);Guard(-inside,-1.22f);Guard(1.22f,5.14f);
        }

        void LiftWorks(Transform f,BayMesh m,BayMesh enamel)
        {
            // A birdcage on twin guides. All four walls of the shaft have
            // collision, with true openings only at the two interlocked gates.
            const float height=BelfryRise+2.96f;
            foreach(int s in signs)
            {
                Block(f,V(s*1.265f,height*.5f,0),V(.093f,height,2.63f));
                Block(f,V(s*1.075f,height*.5f,-1.28f),V(.36f,height,.10f));
                foreach(int z in signs)
                {
                    var post=V(s*1.255f,0,z*1.265f);
                    m.Box(post+Up(height*.5f),V(.137f,height,.14f),ink);
                    m.Pole(post,post+Up(height),.106f,.104f,brass,8);
                }
                m.Box(V(s*1.23f,height*.5f,0),V(.1f,height,.13f),steelBlue);
                for(int j=-5;j<=5;j++)
                {
                    var p=V(s*1.27f,0,j*.212f);
                    m.Pole(p,p+Up(height),.016f,.016f,ink,5);
                    if(s<0)continue;
                    p=V(j*.212f,0,1.295f);
                    m.Pole(p,p+Up(height),.016f,.016f,cider,5);
                }
            }
            for(int i=0;i<=8;i++)
            {
                float y=(height-.15f)*i/8+.075f;
                m.Box(V(0,y,1.30f),V(2.58f,.126f,.09f),steelBlue);
                foreach(int s in signs)
                    m.Box(V(s*1.27f,y,0),V(.085f,.126f,2.63f),steelBlue);
            }
            Block(f,V(0,height*.5f,1.29f),V(2.62f,height,.1f));
            Block(f,V(0,(BelfryRise+2.44f)*.5f,-1.29f),V(2.55f,BelfryRise-2.44f,.1f));
            for(int j=-4;j<=4;j++)
                m.Pole(V(j*.221f,2.42f,-1.282f),V(j*.221f,BelfryRise,-1.282f),.019f,.019f,ink,5);
            for(int j=0;j<6;j++)
            {
                var start=V(0,2.45f+(BelfryRise-2.45f)*j/6,-1.29f);
                float h=(BelfryRise-2.45f)/6;
                foreach(int s in signs)m.Pole(start+V(s*1.17f,0,0),start+V(-s*1.17f,h,0),.036f,.036f,brass,5);
            }
            for(int i=0;i<2;i++)
            {
                var sill=Up(i*BelfryRise);
                m.Box(sill+V(0,.006f,-1.18f),V(2.61f,.024f,.24f),brass);
                m.Box(sill+V(0,2.59f,-1.28f),V(2.68f,.36f,.24f),verdigris);
                m.Box(sill+V(0,2.768f,-1.28f),V(2.78f,.081f,.31f),brass);
                m.Box(sill+V(0,2.418f,-1.28f),V(2.64f,.073f,.31f),brass);
                var call=sill+V(1.15f,1.15f,-1.37f);
                m.Box(call,V(.244f,.71f,.14f),brass);
                m.Box(call+V(0,0,-.071f),V(.198f,.66f,.062f),ink);
                enamel.Oval(call+V(0,0,-.131f),V(.087f,.087f,.065f),glow,12);
                foreach(int s in signs)
                {
                    var arrow=call+V(0,.26f*(1-i*2),-.107f);
                    enamel.Pole(arrow,arrow+V(.066f*s,-.08f*(1-i*2),0),.014f,.014f,champagne,5);
                    m.Pole(sill+V(s*.948f,0,-1.282f),sill+V(s*.948f,2.41f,-1.282f),.083f,.083f,brass);
                    var leaf=new BayMesh();
                    foreach(int edge in signs)
                    {
                        leaf.Box(V(edge*.47f,1.21f,0),V(.041f,2.4f,.08f),ink);
                        leaf.Box(V(0,1.21f+edge*1.175f,0),V(.96f,.078f,.07f),brass);
                        for(int k=0;k<4;k++)
                            leaf.Pole(V(edge*.46f,.04f+k*.59f,0),V(-edge*.46f,.63f+k*.59f,0),.021f,.021f,brass,5);
                    }
                    for(int k=-1;k<=1;k++)leaf.Box(V(k*.234f,1.21f,0),V(.033f,2.36f,.044f),ink);
                    var gate=leaf.Finish("Concertina gate",f,warm);
                    gate.localPosition=sill+V(s*.48f,0,-1.28f);
                    var barrier=gate.gameObject.AddComponent<BoxCollider>();
                    barrier.size=V(.958f,2.39f,.103f);barrier.center=Up(1.204f);
                    landingGates[2*i+(s>0?1:0)]=gate;
                }
            }
            var cage=new BayMesh();
            cage.Box(Up(-.098f),V(2.36f,.196f,2.32f),dark);
            for(int i=-4;i<=4;i++)
                cage.Box(V(.249f*i,0,0),V(.242f,.02f,2.23f),i%2==0?oak:cider);
            cage.Box(Up(2.515f),V(2.38f,.146f,2.34f),verdigris);
            cage.Box(Up(2.392f),V(2.09f,.11f,2.04f),brass);
            cage.Oval(Up(2.304f),V(.48f,.148f,.48f),glow,16);
            foreach(int s in signs)
            {
                foreach(int end in signs)
                {
                    var p=V(1.081f*s,0,1.079f*end);
                    cage.Pole(p,p+Up(2.45f),.066f,.066f,brass,8);
                    cage.Pole(p+Up(.94f),p+Up(1.08f),.104f,.09f,champagne,8);
                }
                cage.Box(V(s*1.08f,.34f,0),V(.098f,.69f,2.17f),oak);
                cage.Box(V(s*1.08f,.72f,0),V(.168f,.072f,2.28f),brass);
                cage.Pole(V(s*.969f,1.05f,-1.12f),V(s*.969f,1.05f,1.12f),.052f,.052f,brass);
                cage.Box(V(0,1.352f+s*.67f,1.07f),V(2.12f,.064f,.076f),brass);
            }
            cage.Box(V(0,.34f,1.07f),V(2.17f,.68f,.105f),oak);
            for(int i=-3;i<=3;i++)
                cage.Pole(V(i*.255f,2.06f,1.07f),V(i*.255f,.72f,1.07f),.016f,.016f,brass,6);
            lift=cage.Finish("Riveted observation lift",f,warm);
            var platform=lift.gameObject.AddComponent<BoxCollider>();
            platform.center=Up(-.101f);platform.size=V(2.44f,.202f,2.49f);
            lift.gameObject.layer=TerrainLayer;
            Block(lift,Up(2.51f),V(2.36f,.154f,2.32f));
            // Counterweights share a common pulley spindle above the cabin.
            var burden=new BayMesh();
            foreach(int s in signs)
            {
                var pulley=V(s*.65f,height+.25f,.86f);
                m.Pole(pulley-Vector3.right*.13f,pulley+Vector3.right*.13f,.594f,.594f,cider,22);
                m.Pole(pulley-Vector3.right*.22f,pulley+Vector3.right*.22f,.106f,.106f,brass,10);
                for(int i=0;i<9;i++)burden.Box(V(s*.65f,.14f+.19f*i,1.48f),V(.59f,.172f,.19f),i%4==0?brass:steelBlue);
                m.Pole(V(s*.65f,.055f,1.48f),V(s*.65f,height+.25f,1.48f),.034f,.034f,oak);
            }
            m.Box(Up(height),V(2.71f,.26f,2.7f),oak);
            Block(f,Up(height),V(2.71f,.26f,2.7f));
            weights=burden.Finish("Bronze counterweights",f,paint);
            LiftPose(0,1);
        }

        public void LiftPose(float t,float open)
        {
            lift.localPosition=Up(t*BelfryRise);
            weights.localPosition=Up((1-t)*BelfryRise);
            for(int i=0;i<4;i++)
            {
                var g=landingGates[i];
                float fold=i<2?t<.0001f?open:0:t>.9999f?open:0;
                float span=1-.924f*fold;
                g.localScale=V(span,1,1);
                g.localPosition=V((i%2==0?-1:1)*(.96f-.48f*span),i<2?0:BelfryRise,-1.28f);
            }
        }

        void TowerWalls(Transform f,BayMesh b,BayMesh m,BayMesh glass)
        {
            Doorway(f,-7,false);
            // Lateral grain runs through the whole pier. Actual window openings
            // continue through the reveals, with a collision pane at each sash.
            for(int side=0;side<4;side++)
            {
                bool front=side==0;
                var q=Yaw(-90*side);
                float half=side%2==0?5.09f:6.1f;
                var center=V(0,0,-.90f)+q*V(0,0,side%2==0?-6.10f:-5.09f);
                Vector3 P(float x,float y,float z=0)=>center+q*V(x,y,z);
                void Course(float left,float right,float bottom,float top,Color stone)
                {
                    var p=P((left+right)*.5f,(bottom+top)*.5f);
                    b.Box(p,V(right-left,top-bottom,.35f),stone,q);
                }
                void Halo(float x,float y,float radius,float arch,float inset,Color shade)
                {
                    Vector3 Span(float a,float add,float z)=>P(x+Cos(a)*(radius+add),y+Sin(a)*(arch+add),z);
                    for(int i=0;i<16;i++)
                    {
                        float a=i*PI/16,d=(i+1)*PI/16;
                        var u=Span(a,0,-.178f);var v=Span(d,0,-.178f);
                        b.Face(u,v,P(x+Cos(d)*radius,y+arch,-.178f),P(x+Cos(a)*radius,y+arch,-.178f),shade);
                        var backA=Span(a,0,.178f);var backB=Span(d,0,.178f);
                        b.Face(backB,backA,P(x+Cos(a)*radius,y+arch,.178f),P(x+Cos(d)*radius,y+arch,.178f),shade);
                        b.Face(backA,backB,v,u,cider);
                        m.Pole(Span(a,.046f,-inset),Span(d,.046f,-inset),.131f,.131f,i%2==0?champagne:bone,6);
                        m.Pole(Span(a,.185f,-inset),Span(d,.185f,-inset),.043f,.043f,verdigris,5);
                    }
                    m.Box(P(x,y+arch,-inset-.086f),V(.255f,.395f,.13f),brass,q);
                }
                foreach(int s in signs)
                {
                    float x=s*(half-.38f);
                    m.Box(P(x,10.89f,-.10f),V(.53f,21.78f,.49f),sand,q);
                    m.Box(P(x,10.89f,-.36f),V(.234f,21.78f,.071f),cider,q);
                    foreach(float y in new[]{1.15f,7.23f,11.33f,18.46f,21.21f})
                    {
                        m.Box(P(x,y,-.105f),V(.76f,.31f,.54f),bone,q);
                        m.Box(P(x,y-.17f,-.118f),V(.81f,.058f,.59f),brass,q);
                    }
                    // Carved palmette beneath the clock walk.
                    m.Box(P(x,20.37f,-.5f),V(.41f,1.86f,.38f),cider,q*Quaternion.Euler(-24,0,0));
                    m.Box(P(x,21.25f,-.67f),V(.61f,.33f,.76f),brass,q);
                }
                if(front)
                {
                    foreach(int s in signs)
                    {
                        float mid=(half+1.5f)*s*.5f;
                        Course(mid-(half-1.5f)*.5f,mid+(half-1.5f)*.5f,0,3.13f,sand);
                        Block(f,P(mid,1.54f),V(half-1.5f,3.09f,.35f),q);
                        foreach(float x in new[]{1.69f,2.07f,4.03f})
                        {
                            var foot=P(x*s,0,-.424f);
                            b.Pole(foot,foot+Up(.66f),.26f,.24f,cider,8);
                            b.Pole(foot+Up(.63f),foot+Up(3.17f),.154f,.154f,bone,10);
                            b.Pole(foot+Up(2.97f),foot+Up(3.28f),.17f,.31f,brass,8);
                        }
                        m.Box(P(3.09f*s,6.40f,-.291f),V(1.27f,4.47f,.133f),verdigris);
                        m.Box(P(3.09f*s,4.13f,-.35f),V(.89f,.89f,.112f),verdigris,Quaternion.Euler(0,0,45));
                        m.Box(P(3.09f*s,8.71f,-.28f),V(1.63f,.115f,.366f),brass);
                        Rose(glass,P(3.09f*s,6.721f,-.28f),.544f,jade);
                        Lantern(glass,P(2.98f*s,2.25f,-.63f));
                        m.Box(P(3.71f*s,14.92f,-.33f),V(.29f,8.71f,.441f),cider);
                        m.Pole(P(3.71f*s,19.34f,-.33f),P(3.71f*s,21.34f,-.33f),.38f,.013f,cap,8);
                    }
                    Course(-half,half,3.08f,22,bone);
                    Block(f,P(0,12.54f),V(2*half,18.92f,.35f),q);
                    Halo(0,3.23f,1.795f,1.66f,.462f,sand);
                    Rose(glass,P(0,4.19f,-.174f),.56f,azur);
                    for(int i=0;i<12;i++)
                    {
                        float a=(i+.5f)*PI/6;
                        var fp=P(0,14.98f,-.277f)+DialPoint(a)*3.24f;
                        m.Box(fp,V(.47f,.47f,.229f),i%3==1?verdigris:azur,Quaternion.Euler(0,0,45-Rad2Deg*a));
                    }
                    // A sheltered, backlit nameplate directly above the old door.
                    m.Box(P(0,3.418f,-.52f),V(3.356f,.736f,.149f),brass);
                    m.Box(P(0,3.418f,-.61f),V(3.186f,.62f,.063f),dark);
                    Words.Sign(f,P(0,3.413f,-.672f),0,.363f,"Old Clock","古钟楼");
                    m.Box(P(0,7.495f,-.256f),V(1.724f,5.159f,.144f),ink);
                    m.Box(P(0,7.495f,-.35f),V(1.468f,4.985f,.058f),verdigris);
                    for(int k=0;k<9;k++)
                    {
                        float x=(k-4)*.145f;
                        m.Pole(P(x,5.26f,-.418f),P(x,8.17f+1.67f*Cos(x*2.26f),-.418f),.056f,.053f,brass,7);
                    }
                }
                else
                {
                    Block(f,P(0,11),V(half*2,22,.35f),q);
                    const float w=1.20f;
                    float spacing=half*.513f;
                    Course(-half,-spacing-w,0,22,sand);
                    Course(-spacing+w,spacing-w,0,22,sand);
                    Course(spacing+w,half,0,22,sand);
                    foreach(int s in signs)
                    {
                        float x=s*spacing;
                        for(int level=0;level<3;level++)
                        {
                            float y=22*level/3f;
                            Course(x-w,x+w,y,y+1.16f,sand);
                            Course(x-w,x+w,y+6.27f,y+22/3f,sand);
                            Halo(x,y+5,w,1.27f,.247f,sand);
                            foreach(int k in signs)
                            {
                                b.Box(P(x+k*w,y+3.08f,-.24f),V(.22f,3.85f,.27f),bone,q);
                                m.Box(P(x+k*w,y+5,-.24f),V(.359f,.218f,.34f),brass,q);
                                m.Pole(P(x,y+4.964f),P(x+k*.86f,y+5.874f),.055f,.055f,cap,6);
                                m.Box(P(x+k*.58f,y+3.622f),V(.052f,4.96f,.053f),oak,q);
                            }
                            m.Box(P(x,y+3.712f),V(.085f,5.20f,.106f),cap,q);
                            m.Box(P(x,y+1.105f,-.087f),V(2.99f,.19f,.86f),bone,q);
                            m.Box(P(x,y+2.167f),V(2.42f,.071f,.09f),oak,q);
                            m.Box(P(x,y+4.989f),V(2.42f,.069f,.091f),oak,q);
                        }
                    }
                }
                foreach(float level in new[]{.38f,10.443f,19.56f,21.62f})
                {
                    if((!front && level>1 && level<20) || (front && level<1))continue;
                    b.Box(P(0,level,-.186f),V(2*half+.138f,.261f,.471f),bone,q);
                    m.Box(P(0,level+.154f,-.20f),V(2*half+.198f,.082f,.494f),cider,q);
                }
            }
        }

        void ClockCabinet(Transform f,BayMesh m,BayMesh detail)
        {
            var back=V(-3.06f,0,-1.35f);
            m.Box(back+Up(1.483f),V(2.916f,2.966f,.495f),oak);
            m.Box(back+V(0,1.559f,-.263f),V(2.684f,2.73f,.092f),dark);
            Block(f,back+V(0,1.487f,-.155f),V(2.972f,2.98f,.894f));
            foreach(int s in signs)
            {
                var pillar=back+V(s*1.392f,0,-.326f);
                m.Pole(pillar,pillar+Up(2.94f),.096f,.081f,brass,10);
                m.Box(back+V(0,1.49f+1.414f*s,-.21f),V(3.02f,.171f,.693f),cider);
            }
            var disk=new BayMesh();
            Gear(disk,Vector3.zero,.73f,brass,true);
            var escapement=disk.Finish("Escapement",f,warm);
            escapement.localPosition=back+V(0,2.146f,-.404f);
            var tooth=new BayMesh();
            tooth.Box(Vector3.zero,V(.145f,.19f,.12f),glow);
            tooth.Box(V(.007f,.011f,-.064f),V(.044f,.13f,.016f),bone,Quaternion.Euler(0,0,24));
            tiltedTooth=tooth.Finish("The bright scar",escapement,warm);
            Repair(false);
            var pendulum=new BayMesh();
            pendulum.Pole(Vector3.zero,V(0,-2.25f,0),.031f,.031f,brass);
            pendulum.Pole(V(0,-2.161f,-.051f),V(0,-2.161f,.051f),.235f,.235f,glow,22);
            beat=pendulum.Finish("Pendulum",f,warm);
            beat.localPosition=back+V(0,2.804f,-.618f);
            for(int i=0;i<6;i++)
            {
                bool low=i<4;
                var wheel=new BayMesh();
                float r=low?.529f:1.12f;
                Gear(wheel,Vector3.zero,r,i%2==0?champagne:cider);
                cogs[i]=wheel.Finish("Going train",f,warm);
                cogs[i].localPosition=low?
                    back+V((i%2==0?-1:1)*.852f,1.53f-i/2*.866f,-.383f):
                    V(i==4?-.911f:.911f,BelfryRise+3.522f,-1.237f);
            }
            foreach(int s in signs)
            {
                var p=V(s*1.21f,0,-1.286f);
                m.Pole(p+Up(BelfryRise+2.699f),p+Up(BelfryRise+4.63f),.086f,.071f,ink);
                Lantern(detail,back+V(s*1.33f,2.92f,-.52f));
            }
            m.Box(V(0,BelfryRise+4.52f,-1.208f),V(4.53f,.26f,.26f),oak);
        }

        void WindingTrain(float t,float hour,bool chime)
        {
            for(int i=0;i<cogs.Length;i++)
            {
                float rate=i<4?16:6;
                bool inverse=i is 1 or 2 or 5;
                cogs[i].localRotation=Quaternion.Euler(0,0,inverse?11.25f-rate*t:rate*t);
            }
            float noon=Clamp01(1-Abs(hour-12)*16);
            bellClapper.localRotation=Quaternion.Euler(0,0,chime?0:28*noon*Sin(PI*t));
        }

        // The comb faces the landing. A removable pinned cylinder and
        // left-hand crank share an axle carried by two enamel bearings.
        public void BarrelPose(float t)
        {
            musicRoll.localRotation=Quaternion.Euler(t*90,0,0);
        }

        void MusicBox(Transform f,BayMesh walnut,BayMesh enamel)
        {
            var foot=V(1.14f,BelfryRise,-5.35f);
            Block(f,foot+Up(.54f),V(1.34f,1.08f,.85f));
            foreach(int s in signs)
            {
                foreach(int z in signs)
                {
                    var leg=foot+V(.54f*s,0,.304f*z);
                    walnut.Pole(leg,leg+Up(.13f),.085f,.062f,brass,8);
                    walnut.Pole(leg+Up(.13f),leg+Up(.865f),.055f,.106f,oak,8);
                }
                walnut.Box(foot+V(0,.485f,s*.307f),V(1.08f,.084f,.09f),oak);
                var bearing=foot+V(.517f*s,.963f,-.06f);
                walnut.Box(bearing+Up(.13f),V(.105f,.33f,.401f),verdigris);
                enamel.Pole(bearing+Up(.276f)-Vector3.right*.069f,bearing+Up(.276f)+Vector3.right*.069f,.18f,.18f,brass,14);
            }
            walnut.Box(foot+Up(.884f),V(1.37f,.147f,.855f),oak);
            enamel.Box(foot+Up(.947f),V(1.403f,.033f,.891f),brass);
            walnut.Box(foot+Up(.991f),V(1.327f,.07f,.816f),dark);
            var hinge=foot+V(0,1.026f,-.39f);
            var lid=Quaternion.Euler(-24,0,0);
            walnut.Box(hinge+lid*Up(.422f),V(1.34f,.847f,.093f),oak,lid);
            enamel.Box(hinge+lid*V(0,.426f,.051f),V(1.237f,.742f,.053f),brass,lid);
            walnut.Box(hinge+lid*V(0,.426f,.088f),V(1.194f,.694f,.043f),verdigris,lid);
            for(int i=0;i<7;i++)
            {
                var x=(i-3)*.144f;
                var note=hinge+lid*V(x,.627f-x*x*.53f,.136f);
                enamel.Oval(note,V(.041f,.037f,.029f),glow,6,4);
                if(i==0)continue;
                float last=x-.144f;
                enamel.Pole(hinge+lid*V(last,.627f-last*last*.53f,.136f),note,.006f,.006f,brass,5);
            }
            var flower=hinge+lid*V(0,.38f,.137f);
            for(int k=0;k<10;k++)
            {
                float a=k*PI/5;
                var axis=lid*V(Sin(a),Cos(a),0);
                enamel.Pole(flower+axis*.036f,flower+axis*.134f,.025f,.012f,k%2==0?champagne:glow,7);
            }
            enamel.Oval(flower,V(.036f,.036f,.038f),cider,9,6);
            var r=new BayMesh();
            void Axle(float a,float b,float size,Color c)=>r.Pole(V(a,0,0),V(b,0,0),size,size,c,28);
            Axle(-.739f,.62f,.055f,ink);
            Axle(-.459f,.459f,.174f,C(0xcf853d));
            foreach(int s in signs)Axle(s*.393f,s*.447f,.197f,champagne);
            for(int i=0;i<16;i++)
            {
                float x=(i-7.5f)*.047f;
                for(int j=0;j<3;j++)
                {
                    float a=(i*7+j*12)*PI/18;
                    Vector3 dir=V(0,Cos(a),Sin(a));
                    r.Pole(V(x,0,0)+dir*.169f,V(x,0,0)+dir*.196f,.014f,.015f,glow,6);
                }
                enamel.Box(foot+V(x,1.074f,.229f),V(.033f,.028f,.301f),champagne,Quaternion.Euler(20,0,0));
            }
            r.Pole(V(-.726f,0,0),V(-.726f,.155f,0),.045f,.029f,brass,8);
            r.Pole(V(-.726f,.155f,0),V(-.9f,.155f,0),.026f,.033f,cider,8);
            r.Oval(V(-.89f,.155f,0),V(.074f,.053f,.051f),oak,10,6);
            musicRoll=r.Finish("The keeper’s pinned brass reel",f,warm);
            musicRoll.localPosition=foot+V(0,1.235f,-.06f);
        }

        void HighBell(Transform f,BayMesh b,BayMesh trim,BayMesh enamel)
        {
            const float y=BelfryRise;
            // Loggia with open southern prospect, crossed spandrels and a deep
            // eave. The corner carillons carry the dowelled lantern roof above.
            for(int side=0;side<4;side++)
            {
                var q=Yaw(-90*side);
                float half=side%2==0?5.09f:6.10f;
                var center=V(0,y,-.90f)+q*V(0,0,side%2==0?-6.10f:-5.09f);
                Vector3 P(float x,float h,float z=0)=>center+q*V(x,h,z);
                b.Box(P(0,-.162f),V(half*2+.83f,.31f,.782f),ink,q);
                b.Box(P(0,-.317f),V(half*2+1.078f,.084f,.89f),brass,q);
                trim.Box(P(0,1),V(half*2,.134f,.223f),cider,q);
                trim.Box(P(0,.18f),V(half*2,.16f,.202f),bone,q);
                for(int k=-18;k<=18;k++)
                {
                    var p=P(k*half/18,.23f);
                    trim.Pole(p,p+Up(.714f),.044f,.041f,ink,6);
                    trim.Pole(p+Up(.26f),p+Up(.49f),.078f,.063f,brass,5);
                }
                Block(f,P(0,.51f),V(half*2,1.02f,.217f),q);
                b.Box(P(0,6.952f),V(half*2+1.44f,.481f,1.18f),cider,q);
                Block(f,P(0,6.952f),V(half*2+1.44f,.481f,1.18f),q);
                for(int i=0;i<3;i++)
                {
                    float r=half/3;
                    Vector3 Curve(float t)=>P(2*(i-1)*r+Cos(t)*r,5.1f+1.464f*Sin(t));
                    for(int k=0;k<13;k++)
                    {
                        var a=Curve(PI*k/13);var c=Curve(PI*(k+1)/13);
                        b.Pole(a,c,.235f,.249f,k%2==0?bone:sand,7);
                        trim.Pole(a+q*V(0,.114f,-.216f),c+q*V(0,.114f,-.216f),.045f,.045f,brass,6);
                    }
                    if(i==1)continue;
                    var post=P((i-1)*r,0);
                    b.Pole(post,post+Up(.83f),.382f,.336f,sand,8);
                    b.Pole(post+Up(.758f),post+Up(5.14f),.249f,.214f,bone,8);
                    b.Pole(post+Up(4.79f),post+Up(5.19f),.295f,.463f,brass,8);
                    Block(f,post+Up(2.63f),V(.537f,5.26f,.538f));
                    Lantern(enamel,post+Up(3.08f)+q*V(0,0,.43f));
                }
                var corner=P(-half,0);
                b.Pole(corner,corner+Up(7.06f),.524f,.492f,bone,8);
                Block(f,corner+Up(3.49f),V(.96f,6.98f,.955f));
                for(int i=0;i<3;i++)
                    trim.Pole(corner+Up(.29f+2.97f*i),corner+Up(.54f+2.97f*i),.56f,.57f,brass,8);
                trim.Pole(corner+Up(6.92f),corner+Up(7.38f),.757f,.68f,ink,8);
                trim.Pole(corner+Up(7.38f),corner+Up(10.73f),.68f,.036f,cap,8);
                enamel.Oval(corner+Up(10.67f),Vector3.one*.173f,brass);
                // Flared copper skirt with raised standing seams.
                Vector3 Slate(float x,float t)=>Vector3.Lerp(
                    P(x*(half+.75f),7.04f,-.75f),V(0,y+10.47f,-.9f)+q*V(x*2.48f,0,-2.48f),t);
                for(int j=0;j<16;j++)
                {
                    float s=(j-8)/8f;
                    b.Face(Slate(s,0),Slate(s,1),Slate(s+.125f,1),Slate(s+.125f,0),j%2==0?cap:verdigris);
                    trim.Pole(Slate(s,0),Slate(s,1),.048f,.061f,j%4==0?brass:ink,6);
                }
            }
            Block(f,V(0,y+7.09f,-.9f),V(11.33f,.39f,13.42f));
            var mid=V(0,y+7.14f,-.90f);
            b.Box(mid,V(11.53f,.239f,13.46f),oak);
            b.Pole(mid+Up(3.26f),mid+Up(3.86f),3.52f,3.24f,brass,8);
            b.Pole(mid+Up(3.86f),mid+Up(6.35f),2.585f,2.352f,ink,12);
            b.Pole(mid+Up(6.29f),mid+Up(6.82f),3.289f,3.02f,brass,12);
            b.Pole(mid+Up(6.82f),mid+Up(8.42f),3.11f,1.787f,verdigris,12);
            b.Pole(mid+Up(8.42f),mid+Up(14.63f),1.787f,.037f,cap,12);
            for(int i=0;i<12;i++)
            {
                var d=Ring(i*PI/6);
                var foot=mid+Up(3.98f)+d*2.518f;
                trim.Pole(foot,mid+Up(6.25f)+d*2.39f,.108f,.099f,bone);
                enamel.Box(mid+Up(5.1f)+Ring((i+.5f)*PI/6)*2.435f,V(.53f,1.69f,.094f),glow,Yaw(15+i*30));
                trim.Pole(mid+Up(6.91f)+d*3.063f,mid+Up(8.43f)+d*1.81f,.041f,.058f,brass,6);
                trim.Pole(mid+Up(8.43f)+d*1.81f,mid+Up(14.62f),.05f,.028f,brass,6);
            }
            enamel.Oval(mid+Up(14.52f),Vector3.one*.344f,brass,14);
            trim.Pole(mid+Up(14.61f),mid+Up(16.58f),.092f,.041f,brass);
            // A true hollow bronze casting, viewed from the inner rail below.
            var mouth=V(0,y+3.15f,2.99f);
            b.Box(mouth+Up(3.56f),V(10.49f,.467f,.55f),oak);
            float[] rise={0,.13f,.326f,.58f,1.15f,2.13f,2.46f,2.73f,2.91f,3.02f};
            float[] radius={1.657f,1.677f,1.485f,1.29f,1.06f,.98f,.974f,.795f,.495f,.23f};
            for(int j=0;j<36;j++)
            {
                Vector3 Bell(int i,int k,float off)=>mouth+Ring(k*PI/18)*(radius[i]+off)+Up(rise[i]);
                for(int i=0;i<rise.Length-1;i++)
                {
                    trim.Face(Bell(i,j,0),Bell(i,j+1,0),Bell(i+1,j+1,0),Bell(i+1,j,0),i is 0 or 1 or 5?brass:cider);
                    trim.Face(Bell(i,j,-.12f),Bell(i+1,j,-.12f),Bell(i+1,j+1,-.12f),Bell(i,j+1,-.12f),tile);
                }
                trim.Face(Bell(0,j,-.12f),Bell(0,j+1,-.12f),Bell(0,j+1,0),Bell(0,j,0),brass);
                if(j%3==0)
                    enamel.Box(Bell(4,j,.047f),V(.267f,.264f,.102f),verdigris,Yaw(j*10)*Quaternion.Euler(0,0,45));
            }
            b.Pole(mouth+Up(2.94f),mouth+Up(3.64f),.259f,.245f,ink,10);
            var clapper=new BayMesh();
            clapper.Pole(Vector3.zero,Up(-2.983f),.108f,.132f,ink,9);
            clapper.Oval(Up(-2.927f),V(.244f,.338f,.244f),brass,13,7);
            bellClapper=clapper.Finish("Hammer of the noon bell",f,warm);
            bellClapper.localPosition=mouth+Up(2.681f);
        }
    }
}
