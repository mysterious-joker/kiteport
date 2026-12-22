using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

internal sealed partial class Lionwind
{
    // Survey grid relative to the blade. Downhill is -Z. These parts share
    // the governor's courtyard datum, including the two mill floors.
    static readonly Color escarp=C(0x8a8073), course=C(0xb3a48d), capstone=C(0xd7c8aa),
        marl=C(0xeee1c4), oakGate=C(0x683e29), ironGate=C(0x292d30), copperGate=C(0xc89547),
        capSlate=C(0x38465c), sailRed=C(0x982c2e);
    readonly Transform[] millWings=new Transform[2], millShafts=new Transform[2],
        millCogs=new Transform[2], gatePlanks=new Transform[2];
    internal Quaternion SailRotation(int index)=>millWings[index].localRotation;
    Transform brakeHandle;
    float gateTravel;
    readonly System.Random marchSeed=new(773);
    float MRange(float a,float z)=>Lerp(a,z,(float)marchSeed.NextDouble());

    void Approach()
    {
        PassRoad();
        ScarpBridge();
        Bastions();
        LionGate();
        MillTower(0,V(-76,0,-67));
        MillTower(1,V(76,0,-51));
    }

    void TurnMills(float t,float speed,float angle,Vector3 localPlayer)
    {
        // Key the gears to the same shafts. Applying speed to absolute time
        // would spin the sails backwards under braking.
        for(int i=0;i<2;i++)
        {
            float a=i==0?t*16:angle;
            millWings[i].localRotation=millShafts[i].localRotation=Quaternion.AngleAxis(a,Vector3.forward);
            millCogs[i].localRotation=Yaw(-a*2);
        }
        brakeHandle.localRotation=Quaternion.Euler(0,0,Lerp(-38,35,speed));
        // The wicket remains wide enough for a person at night. Open early
        // for traffic on the bridge, including the return trip from the court.
        bool entering=Abs(localPlayer.x)<18 && Abs(localPlayer.z+36)<31;
        float previous=gateTravel;
        gateTravel=MoveTowards(previous,entering?1:0,Time.deltaTime*1.32f);
        if((localPlayer-V(-31,0,-10)).sqrMagnitude<61*61)
            for(int k=0;k<3;k++)
            {
                float u=t*(.54f+.05f*k)+k*7;
                remounts[k].localRotation=Quaternion.Euler(0,9*Sin(.54f*u),-7-27*Pow(.5f+.5f*Sin(u),3));
                plume[k].localRotation=Quaternion.Euler(12*Sin(2*u)+11*Cos(u*.64f),0,-3);
            }
        if(previous==gateTravel)return;
        for(int i=0;i<2;i++)gatePlanks[i].localRotation=Yaw((i==0?-1:1)*88*SmoothStep(0,1,gateTravel));
    }

    void Bent(Vector3 a,Vector3 c,float gauge,Color tone)
        =>b.Box((a+c)*.5f,V(gauge,gauge,(a-c).magnitude+.008f),tone,Quaternion.LookRotation(c-a));

    // Vary the alignment of the paving and run both worn ruts through the bends.
    void PassRoad()
    {
        Vector3 Lane(int i)
        {
            float u=i/60f;
            return V(-4.3f*Sin(2*PI*u)*Sin(PI*u),.026f,-101+u*48.5f);
        }
        for(int i=0;i<60;i++)
        {
            Vector3 A(float x)=>Lane(i)+V(x,0,0);
            Vector3 B(float x)=>Lane(i+1)+V(x,0,0);
            float x=-4.6f;
            while(x<4.59f)
            {
                float q=Min(4.6f,x+MRange(.75f,1.72f));
                b.Face(A(x),B(x),B(q),A(q),course*MRange(.85f,1.07f));
                x=q;
            }
            for(int s=-1;s<=1;s+=2)
            {
                var h=V(0,.012f,0);
                b.Face(A(1.34f*s-.091f)+h,B(1.34f*s-.091f)+h,B(1.34f*s+.091f)+h,A(1.34f*s+.091f)+h,escarp);
                Bent(A(4.55f*s),B(4.55f*s),.21f,capstone);
            }
        }
        // The grain and testing yards split before the ditch. Slope the
        // diagonal lane toward the testing door, clear of the moving sails.
        for(int s=-1;s<=1;s+=2)
        {
            Vector3 a=V(5*s,.012f,-71), c=V(76*s,.012f,s>0?-59:-75);
            var facing=Quaternion.LookRotation(c-a);
            b.Box((a+c)*.5f,V(4.3f,.023f,(a-c).magnitude),course,facing);
            for(int i=-1;i<=1;i+=2)
                b.Box((a+c)*.5f+facing*V(1.3f*i,.015f,0),V(.15f,.013f,(a-c).magnitude),escarp,facing);
            Box(c+V(0,-.06f,2),9,.17f,6,course);
        }
        Finish("Wheelways • mill fork",false);
        // Low, wind-swept boughs frame the road. Leave sightlines to the
        // yards over the shoulders of the last turn.
        foreach(int side in Mirror){
            FirCrown(V(8.8f*side,0,-100.5f),15.7f+side*1.8f);
            FirCrown(V(10.7f*side,0,-90),19.3f+side*2.2f);
            FirCrown(V(8.6f*side,0,-80),14.9f-side*1.4f);
            FirCrown(V(13.2f*side,0,-77),10.2f+side);
        }
        Finish("Needles above the road");
        // The trees grow in clumps. Keep the forecourt sunlit, and the fans
        // and ridge visible in wedges between the shoulders of the road.
        for(int s=-1;s<=1;s+=2)
        {
            for(int j=0;j<62;j++)
            {
                float x=MRange(11,107),z=MRange(-109,-83);
                if(j>35){x=MRange(65,112);z=MRange(46,94);}
                if(j>55){x=MRange(13,52);z=MRange(-61,-55);}
                FirCrown(V(x*s,0,z),MRange(8,19));
            }
            Finish("Gale ridge • firs");
            for(int k=0;k<4;k++)
            for(int j=0;j<5;j++)
            {
                var p=V(s*(65+7*k),0,2+7*j);
                Post(p,1.8f,.22f,.145f,oakGate,7);
                Solid(p+V(0,1,0),V(.37f,2,.37f));
                for(int n=0;n<4;n++)
                {
                    var q=p+Ring(n*1.57f+j)*1.07f+V(0,MRange(2.3f,3.45f),0);
                    b.Pole(p+V(0,1.12f,0),q,.113f,.07f,oakGate,6);
                    Blob(q,1.54f,1.35f,1.45f,C(0x668438)*MRange(.86f,1.17f),7,.19f);
                    for(int f=0;f<3;f++)
                        Blob(q+Ring(2*f)*1.17f+V(0,-.79f,0),.115f,.13f,.12f,C(0xcb4d27),5);
                }
            }
            Finish("Cider orchards");
            Croft(s);
        }
    }
    void FirCrown(Vector3 p,float h)
    {
        var bole=C(0x56402d);
        Post(p,h*.95f,h*.021f,.064f,bole,7);
        Solid(p+V(0,h*.36f,0),V(h*.031f,h*.72f,h*.031f));
        // Overlap whorls, with branch tips sagging below their attachment.
        // The tips alone receive the island shader's wind weight.
        var boleTop=p+V(0,.96f*h,0);
        float yaw=.317f*p.x;
        for(int j=0;j<10;j++)
        {
            float u=j/10f;
            var foot=p+V(0,h*(.194f+.75f*u),0);
            float r=h*(.197f-.148f*u);
            var tip=j==9?boleTop+V(0,.054f*h,0):foot+V(0,h*.181f,0);
            for(int k=0;k<8;k++)
            {
                float th=k*PI*.25f+j*1.78f+yaw;
                var ray=Ring(th);
                var cross=Vector3.Cross(Vector3.up,ray);
                var outer=foot+ray*r*(.93f+.24f*Sin(p.x+k*13+j*4))+V(0,r*(-.19f+.24f*Cos(k*16+j*7)),0);
                var fork=(outer+foot)*.5f+V(0,r*.087f,0);
                Color needle=Color.Lerp(C(0x1a463d),C(0x517551),u)*(.91f+.17f*Sin(k+j*17+p.z));
                int m=b.Point(tip,ray,needle,0);
                b.Point(fork-cross*r*.268f,ray+Vector3.up,needle,.19f);
                b.Point(outer,ray+Vector3.up,needle*.86f,.64f);
                b.Point(fork+cross*r*.268f,ray+Vector3.up,needle,.19f);
                b.Point(fork+V(0,.29f*r,0),ray+Vector3.up,needle*1.18f,.31f);
                b.Point(foot,ray,needle*.59f);
                b.Tri(m,m+1,m+4); b.Tri(m,m+4,m+3);
                b.Tri(m+1,m+2,m+4); b.Tri(m+4,m+2,m+3);
                b.Quad(m+3,m+2,m+1,m+5);
            }
        }
    }

    void Croft(int s)
    {
        // Fenced oat meadows under the oat-house and the relay.
        for(int n=0;n<=21;n++)
        {
            var q=V(s*(1.84f*n+18),0,-81);
            Post(q,1.24f,.077f,.062f,oakGate,7);
            if(n==21)break;
            Box(q+V(.92f*s,.82f,0),1.855f,.131f,.053f,clay);
            Box(q+V(.92f*s,.48f,0),1.855f,.11f,.053f,oakGate);
        }
        Solid(V(s*37.3f,.57f,-81),V(38.74f,1.14f,.128f));
        for(int n=0;n<8;n++)
        {
            var q=V((58.4f+n%4*2.03f)*s,0,-77+n/4*1.95f);
            Post(q,1.58f,.91f,.73f,C(0xb78945),10);
            Post(q+V(0,1.4f,0),.94f,.95f,.074f,C(0xddaf56),12);
            Post(q+V(0,.83f,0),.135f,.852f,.844f,oakGate,12);
            Solid(q+V(0,.83f,0),V(1.48f,1.66f,1.52f));
        }
        for(int n=0;n<345;n++)
        {
            var q=V(MRange(15,56)*s,0,MRange(-80.84f,-77.13f));
            var col=Color.Lerp(C(0x71833e),C(0xd19d46),MRange(.1f,1));
            for(int k=0;k<4;k++)
            {
                var d=Ring(k*1.57f+n);
                var foot=q+d*.19f;
                var h=V(0,MRange(.31f,1.12f),0);
                int m=b.Point(foot,Vector3.up,col*.61f);
                b.Point(foot+Ring(k*1.57f+n+1.57f)*.13f,Vector3.up,col);
                b.Point(foot+h+d*.211f,Vector3.up,col*1.13f,.83f);
                b.Tri(m,m+1,m+2);
            }
        }
        for(int k=0;k<40;k++)
        {
            var q=V(MRange(9.5f,52)*s,0,MRange(-56.91f,-53.1f));
            float radius=MRange(.6f,1.4f);
            b.Oval(q,V(.765f,.52f,.608f)*radius,C(0x5d762d),7,4,.12f,.24f);
            for(int n=0;n<4;n++)
            {
                var bud=q+(Ring(k+n*1.57f)*.361f+V(.011f,.408f,.014f))*radius;
                b.Oval(bud,V(.11f,.112f,.116f),n%3==1?marl:sailRed,5,3,.19f,.24f);
            }
        }
        Detail("Reaped oat rows • dog roses",V(s*31,1,-60),122);
    }

    void ScarpBridge()
    {
        // Ditch bottom is four metres below the arrival road. Sloped access
        // at either end makes the cut traversable after a jump or flight.
        for(int s=-1;s<=1;s+=2)
        {
            float side=s<0?-52:-40;
            Box(V(0,-2,side),94,4,.36f,escarp,true);
            Box(V(47*s,-2,-46),.48f,4,12,course,true);
            for(int i=0;i<9;i++)
                Box(V(s*(7+4.52f*i),-.08f,side),4.49f,.32f,.57f,capstone);
            var run=V(10*s,4,0);var tilt=Quaternion.FromToRotation(Vector3.right*s,run.normalized);
            var mid=V(42*s,-2.16f,-46);
            b.Box(mid,V(run.magnitude+.36f,.36f,7),course,tilt);
            BayIsland.Block(root,mid,V(run.magnitude+.36f,.36f,7),tilt);
            root.GetChild(root.childCount-1).gameObject.layer=3;

            for(int j=0;j<=12;j++)
            {
                float z=-52+j;
                Box(V(s*4.59f,.455f,z),.5f,.89f,.998f,course);
                Box(V(s*4.59f,.94f,z),.65f,.15f,.998f,capstone);
                Box(V(s*3.87f,.041f,z),.26f,.04f,.997f,escarp);
                if(j%3==0)Box(V(s*4.59f,.58f,z),.71f,1.25f,.63f,capstone);
            }
            Solid(V(s*4.59f,.55f,-46),V(.55f,1.08f,13));
        }
        for(int j=0;j<4;j++)
        {
            float z=-52+4*j;
            Box(V(0,-3,z),9,2,.86f,course,true);
            Box(V(0,-2.08f,z),9.45f,.28f,1.28f,capstone);
        }
        var deck=new BayMesh();
        deck.Box(V(0,-.28f,-46),V(9.37f,.62f,13.25f),course);
        deck.Finish("Bridge • carriage deck",root,paint,true).gameObject.layer=3;
        for(int span=0;span<3;span++)
        for(int k=0;k<12;k++)
        {
            float a=PI*(k+.5f)/12;
            var q=V(0,-2+1.57f*Sin(a),-50+span*4+1.57f*Cos(a));
            Solid(q,V(9,.5f,.46f),Quaternion.Euler(90-a*Rad2Deg,0,0));
            b.Box(q,V(9.16f,.52f,.48f),k%2==0?escarp:course,Quaternion.Euler(90-a*Rad2Deg,0,0));
        }
        // Fill the haunches of each bridge arch with solid masonry, leaving
        // the ditch traversable from end to end on both sides of the piers.
        for(int j=0;j<48;j++)
        {
            float z=-52+.125f+.25f*j;
            float u=Repeat(z+52,4)-2;
            float h=1.63f-Sqrt(Max(0,2.89f-u*u));
            if(h>.06f)Box(V(0,-.51f-h*.5f,z),8.87f,h,.252f,escarp,true);
        }
        for(int j=0;j<23;j++)
            Box(V(0,.028f,-52.25f+.56f*j),8.7f,.025f,.546f,j%3==0?capstone:course);
        for(int s=-1;s<=1;s+=2)
            Box(V(1.34f*s,.047f,-46),.185f,.015f,12.98f,escarp);
        Finish("Counter-scarp • three-span bridge");
    }

    void Bastions()
    {
        var top=new BayMesh();
        // Clear width 3.9 m between guard stones on a continuous 8 m circuit.
        // The service tunnel passes under the east wall at z=-22.
        for(int s=-1;s<=1;s+=2)
        {
            float x=s*52;
            foreach(var range in new[]{(-32.5f,-24.5f),(-19.5f,74.5f)})
            {
                float h=(range.Item1+range.Item2)/2,d=range.Item2-range.Item1;
                Box(V(x,3.82f,h),5,7.74f,d,escarp,true);
                Box(V(x+s*2.49f,1.42f,h),.51f,2.95f,d,course,true);
            }
            Box(V(x,6.13f,-22),5,3.14f,5,course,true);
            for(int j=-1;j<=1;j+=2)
                Box(V(x,4.48f,-22+2.25f*j),5.11f,.38f,.53f,capstone);
            top.Box(V(x,7.81f,21),V(5,.38f,107),course);
            for(int j=-1;j<=1;j+=2)
            {
                float edge=x+j*2.24f;
                void Rail(float z0,float z1)
                {
                    Box(V(edge,8.49f,(z0+z1)/2),.52f,.98f,z1-z0,escarp,true);
                    Box(V(edge,9,(z0+z1)/2),.62f,.125f,z1-z0,capstone);
                }
                if(j==s)Rail(-32.5f,74.5f);
                else {Rail(-32.5f,12);Rail(16,74.5f);}
                Box(V(edge,7.37f,21),.95f,.32f,107,capstone);
            }
            for(int j=0;j<24;j++)
            {
                float z=-30+j*4.42f;
                Box(V(x+s*2.43f,6.69f,z),.53f,.92f,.59f,course);
                if(j%3==0)
                {
                    Box(V(x+s*2.51f,5.17f,z),.12f,.95f,1.38f,ironGate);
                    b.Pole(V(x,5.17f,z),V(x+s*3.5f,5.17f,z),.34f,.21f,ironGate,10);
                }
            }
            // Granite stairs on the inner face, worn through the centre.
            Vector3 low=V(s*47.5f,0,-8), high=V(s*47.5f,8,12);
            var grade=Quaternion.LookRotation(high-low);
            top.Box((low+high)*.5f-grade*V(0,.12f,0),V(3.95f,.24f,(high-low).magnitude),course,grade);
            top.Box(V(s*47.5f,7.81f,14),V(4.01f,.38f,4),capstone);
            Box(V(s*47.5f,3.79f,14),4,7.62f,4,escarp,true);
            // Keep the full mass solid from the side and the sloping top
            // smooth. Each support block remains below the walking strip.
            for(int k=1;k<10;k++)
                Solid(V(s*47.5f,.4f*k,-7+2*k),V(3.97f,.8f*k,2));
            for(int k=0;k<44;k++)
            {
                var p=Vector3.Lerp(low,high,(k+.5f)/44);
                Box(V(p.x,p.y*.5f,p.z),3.99f,p.y,.464f,course*(k%3==0?.89f:1));
                if(k%4==0)Box(p+V(-1.78f*s,.45f,0),.32f,1.14f,.34f,escarp);
            }
            foreach(int d in new[]{-1,1})
            {
                var half=(low+high)*.5f+V(1.8f*d,.94f,0);
                b.Box(half,V(.31f,.25f,(high-low).magnitude),capstone,grade);
                Solid(half-V(0,.43f,0),V(.31f,1.12f,(high-low).magnitude),grade);
            }
            Box(V(s*47.55f,8.51f,15.83f),4,1,.34f,capstone,true);
            Box(V(s*45.7f,8.51f,14),.36f,1,4,course,true);
            // Round, open artillery barbettes rise outside the curtain.
            foreach(float z in new[]{-35,77})
            {
                var origin=V(x,0,z);
                Post(origin,7.88f,5.96f,5.25f,escarp,20);
                Post(origin+V(0,6.83f,0),.84f,5.38f,5.71f,course,20);
                top.Pole(origin+V(0,7.49f,0),origin+V(0,8,0),5.51f,5.51f,course,20);
                // Solid perimeter below deck only. Keep the full wall walk clear.
                Solid(origin+V(0,3.89f,0),V(8.25f,7.78f,8.25f));
                for(int k=0;k<4;k++)
                    Solid(origin+V(0,3.89f,0),V(10.61f,7.78f,4.3f),Yaw(k*45));
                for(int j=0;j<24;j++)
                {
                    float a=(j+.5f)*PI/12;
                    var v=Ring(a);
                    if(v.x*s<0 && Abs(v.z)<.52f || v.z*Sign(z)<0 && Abs(v.x)<.52f)continue;
                    var mask=origin+v*5.16f+V(0,8.46f,0);
                    var turn=Yaw(a*Rad2Deg);
                    b.Box(mask,V(1.4f,.97f,.68f),escarp,turn);
                    b.Box(mask+V(0,.52f,0),V(1.41f,.16f,.77f),capstone,turn);
                    Solid(mask,V(1.4f,1,.67f),turn);
                    if(j%3!=0)b.Box(mask+V(0,.78f,0),V(1.22f,.58f,.67f),course,turn);
                }
            }
            Box(V(s*29.5f,3.81f,-35),45,7.7f,5,escarp,true);
            Box(V(s*30,1.06f,-37.55f),42,2.2f,.63f,course,true);
        }
        Box(V(0,3.81f,77),104,7.7f,5,escarp,true);
        for(int s=-1;s<=1;s+=2)
        {
            float z=s<0?-35:77;
            top.Box(V(0,7.81f,z),V(109,.38f,5),course);
            for(int j=-1;j<=1;j+=2)
            {
                float h=z+j*2.26f,len=j==s?94:96;
                Box(V(0,8.47f,h),len,.94f,.45f,escarp,true);
                Box(V(0,9,h),len,.15f,.55f,capstone);
                Box(V(0,7.44f,h),len,.38f,.94f,course);
            }
            for(int j=-21;j<=21;j++)
            {
                if(s<0 && Abs(j)<4)continue;
                var v=V(2.18f*j,6.96f,z+2.58f*s);
                Box(v,.48f,.82f,.45f,course);
                if(j%3==0)
                {
                    Box(v+V(0,-2.1f,0),1.08f,.59f,.12f,ironGate);
                    Box(v+V(0,-2.53f,0),1.44f,.21f,.41f,capstone);
                }
            }
        }
        top.Finish("Rampart • twin stairs and chemin de ronde",root,paint,true).gameObject.layer=3;
        Finish("Crowned batteries");
        ParadeYews();
    }

    void ParadeYews()
    {
        // Keep the carriage line and the guard detail's routes open. The
        // planters align to the arcade piers, leaving each arch accessible.
        foreach(int s in Mirror)
        {
            for(int k=0;k<8;k++)
            {
                if(k==1 || k==5)continue;
                var origin=V(17.99f*s,0,-24+6*k);
                Box(origin+V(0,.089f,0),1.03f,.18f,1.05f,escarp);
                Post(origin+V(0,.17f,0),.15f,.51f,.346f,sill,12);
                Post(origin+V(0,.3f,0),.51f,.34f,.553f,capstone,12);
                Post(origin+V(0,.81f,0),.116f,.579f,.594f,brasswork,12);
                Post(origin+V(0,.921f,0),.048f,.503f,.51f,oakGate,12);
                Post(origin+V(0,.9f,0),.683f,.072f,.061f,oakGate);
                Solid(origin+V(0,.73f,0),V(.84f,1.46f,.84f));
                var heart=origin+V(0,1.871f,0);
                Blob(heart,.677f,.722f,.676f,C(0x335837),13,.052f);
                Blob(heart+V(0,.679f,0),.431f,.61f,.436f,C(0x476938),12,.036f);
                for(int n=0;n<17;n++)
                {
                    var bud=heart+Ring(n*2.4f)*.574f+V(0,.288f*Sin(3*n),0);
                    b.Oval(bud,V(.149f,.156f,.149f),C(n%4==0?0x648641:0x416841),6,4,.12f,.1f);
                }
            }
            // Orchard rails leave a generous cart opening at each end.
            foreach(int edge in Mirror)
            {
                float x=s*(75.5f+edge*15.2f);
                for(int k=0;k<12;k++)
                {
                    var p=V(x,0,-2.32f+k*3.06f);
                    Post(p,1.29f,.092f,.074f,oakGate);
                    if(k==11)continue;
                    Box(p+V(0,.44f,1.53f),.102f,.154f,3.073f,clay);
                    Box(p+V(0,.91f,1.53f),.102f,.154f,3.073f,clay);
                }
                Solid(V(x,.58f,14.5f),V(.141f,1.16f,33.72f));
                foreach(int end in Mirror)
                {
                    var p=V(x,0,14.51f+end*16.83f);
                    for(int n=1;n<=4;n++)Post(p-V(3.1f*n*s*edge,0,0),1.25f,.091f,.079f,oakGate);
                    Box(p-V(s*edge*6.2f,-.44f,0),12.4f,.154f,.102f,clay);
                    Box(p-V(s*edge*6.2f,-.91f,0),12.4f,.154f,.102f,clay);
                    Solid(p-V(s*edge*6.2f,-.58f,0),V(12.4f,1.16f,.141f));
                }
            }
            Detail("Yews • cider-grove enclosure",V(39*s,0,0),157);
        }
    }

    static Vector3 ArchRay(float angle)=>V(Cos(angle),Sin(angle),0);
    void LionGate()
    {
        var origin=V(0,3.32f,-35);
        for(int s=-1;s<=1;s+=2)
        {
            Box(V(6.1f*s,3.8f,-35),4.2f,7.64f,9.69f,course,true);
            for(int j=0;j<7;j++)
                Box(V(s*4.19f,.239f+j*.482f,-35),.46f,.466f,9.94f,capstone*(j%3==0?.91f:1));
            for(int j=0;j<8;j++)
                Box(V(s*6.17f,.37f+.74f*j,-39.91f),3.01f,.716f,.34f,course*(j%2==0?.9f:1));
            Box(V(s*6.17f,4.71f,-40),3.37f,.37f,1.18f,capstone);
            var beast=V(6.17f*s,6.42f,-40.1f);
            b.Pole(beast+V(0,0,-.51f),beast+V(0,0,.36f),1.36f,1.54f,escarp,24);
            b.Pole(beast+V(0,0,-.25f),beast+V(0,0,.32f),1.6f,1.64f,course,24);
            StoneLion(beast);
        }
        // Barrel vault with a true intrados, independent rib bands and
        // trapezoidal voussoirs on each face. Leave the top walkway continuous.
        Box(V(0,7.49f,-35),16,.25f,9.77f,course,true);
        for(int j=0;j<24;j++)
        {
            float a=PI*j/24,c=PI*(j+1)/24;
            var va=ArchRay(a);var vc=ArchRay(c);
            var p=origin+va*4;var q=origin+vc*4;
            var d=V(0,0,4.83f);
            b.Face(p+d,q+d,q-d,p-d,escarp);
            for(int s=-1;s<=1;s+=2)
            {
                var r=p+d*s;var t=q+d*s;
                var h=V(r.x,7.55f,r.z);var k=V(t.x,7.55f,t.z);
                if(s<0)b.Face(r,t,k,h,course);else b.Face(h,k,t,r,course);
            }
            var rt=Quaternion.Euler(0,0,(a+c)*.5f*Rad2Deg-90);
            Solid(origin+ArchRay((a+c)*.5f)*4.05f,V(.54f,.5f,9.71f),rt);
            for(int n=-2;n<=2;n++)
            {
                var r=origin+ArchRay((a+c)*.5f)*4.17f+V(0,0,2.421f*n);
                b.Box(r,V(.544f,.68f,n==0?.75f:.48f),j%4==0?course:capstone,rt);
            }
        }
        Box(V(0,.005f,-35),8,.032f,10,escarp);
        for(int s=-1;s<=1;s+=2)
        {
            Box(V(1.34f*s,.029f,-35),.18f,.015f,10,ironGate*.79f);
            Box(V(s*7.51f,8.5f,-38.4f),1.01f,2.2f,1.22f,capstone,true);
            Post(V(s*7.51f,9.54f,-38.4f),5.83f,.073f,.05f,copperGate);
            var h=V(s*7.51f,15.2f,-38.4f);
            for(int k=0;k<8;k++)
            {
                var u=h+V(.42f*k,.31f*Sin(k*.58f),.31f*Cos(k));
                var v=h+V(.42f*(k+1),.31f*Sin((k+1)*.58f),.31f*Cos(k+1));
                var depth=V(0,1.89f,0);
                int a=b.Point(u,Vector3.back,k==1?copperGate:sailRed,k*.12f);
                b.Point(v,Vector3.back,k==1?copperGate:sailRed,(k+1)*.12f);
                b.Point(v-depth,Vector3.back,k==1?copperGate:sailRed,(k+1)*.12f);
                b.Point(u-depth,Vector3.back,k==1?copperGate:sailRed,k*.12f);
                b.Quad(a,a+1,a+2,a+3);
            }
        }
        // Covered way from the threshold to the west colonnade.
        Box(V(-13.76f,5.23f,-27.6f),19.7f,.42f,4.37f,capSlate,true);
        Box(V(-21,5.23f,-24.91f),4.02f,.42f,2,capSlate,true);
        for(int j=-1;j<=1;j+=2)
        {
            float z=-27.6f+1.85f*j;
            Box(V(-13.81f,4.81f,z),19.3f,.5f,.57f,course);
            for(int k=0;k<6;k++)
            {
                var q=V(-3.9f-k*3.8f,0,z);
                if(j==1 && k==0)continue;
                Post(q,.42f,.43f,.38f,escarp);
                Post(q,.55f,.34f,.3f,course);
                Post(q+V(0,.5f,0),3.79f,.275f,.22f,capstone,12);
                Post(q+V(0,4.23f,0),.34f,.24f,.44f,course);
                Solid(q+V(0,2.31f,0),V(.54f,4.62f,.54f));
            }
        }
        GateBatteries();
        Finish("Lion gate • guard passage and covered walk");
        CourtMasonry();
        for(int i=0;i<2;i++)
        {
            int s=i==0?1:-1;
            for(int k=0;k<10;k++)
            {
                float x=(k+.5f)*.291f*s,y=3.12f+.164f*k;
                Box(V(x,y*.5f+.04f,0),.286f,y,.22f,k%3==0?C(0x7f4d32):oakGate);
                for(int j=-1;j<=1;j+=2)
                {
                    if(k%2==0)continue;
                    for(int n=0;n<3;n++)
                        Blob(V(x,.61f+n*1.05f,j*.136f),.057f,.057f,.054f,copperGate,7);
                }
            }
            for(int n=0;n<3;n++)Box(V(1.45f*s,.61f+n*1.05f,0),2.9f,.142f,.27f,ironGate);
            for(int n=0;n<3;n++)Post(V(0,.38f+n*1.05f,0),.51f,.13f,.13f,ironGate);
            Box(V(2.55f*s,1.19f,-.13f),.41f,.57f,.09f,ironGate);
            for(int k=0;k<12;k++)
                Bent(V(2.55f*s,1.1f,-.245f)+ArchRay(k*PI/6)*.132f,V(2.55f*s,1.1f,-.245f)+ArchRay((k+1)*PI/6)*.132f,.042f,copperGate);
            var g=gatePlanks[i]=Finish("Double oak gates");
            g.localPosition=V(-3.72f*s,0,-39.1f);
            var solid=g.gameObject.AddComponent<BoxCollider>();
            solid.center=V(s*1.45f,1.63f,0);solid.size=V(2.89f,3.19f,.26f);
        }
    }

    // Flank the opening with compact D-shaped batteries sunk into the
    // scarp. Their rear tangent stops before the parapet's walking line.
    void GateBatteries()
    {
        var dark=C(0x384055);
        for(int s=-1;s<=1;s+=2)
        {
            var origin=V(11.4f*s,0,-38.66f);
            Post(origin-V(0,4,0),4.12f,3.12f,2.61f,escarp,18);
            Solid(origin-V(0,2,.41f),V(4.66f,4,4.84f));
            Post(origin,6.1f,2.62f,2.21f,course,18);
            Post(origin+V(0,5.86f,0),1.16f,2.21f,2.67f,escarp,18);
            Post(origin+V(0,7,0),.41f,2.71f,2.71f,capstone,18);
            Post(origin+V(0,7.35f,0),4.78f,2.58f,2.58f,course,18);
            Post(origin+V(0,11.68f,0),.43f,2.67f,2.88f,capstone,18);
            Post(origin+V(0,12.11f,0),.51f,3.04f,2.58f,capSlate,18);
            Post(origin+V(0,12.6f,0),5.67f,2.58f,.38f,dark,18);
            Post(origin+V(0,18.2f,0),1.59f,.153f,.046f,copperGate);
            Blob(origin+V(0,18.47f,0),.284f,.291f,.284f,copperGate,9);
            for(int k=0;k<9;k++)
            {
                var q=Yaw(40*k+20);
                b.Box(origin+q*V(0,9.53f,2.54f),V(.29f,1.49f,.079f),ironGate,q);
                b.Box(origin+q*V(0,9.92f,2.54f),V(.84f,.178f,.079f),ironGate,q);
                b.Box(origin+q*V(0,8.73f,2.59f),V(.78f,.183f,.25f),capstone,q);
                Bent(origin+q*V(0,12.55f,2.61f),origin+q*V(0,18.33f,.39f),.083f,ironGate);
                if(k<2||k>6)continue;
                b.Box(origin+q*V(0,4.12f,2.311f),V(.33f,1.71f,.127f),ironGate,q);
            }
            for(int n=0;n<3;n++)
                Solid(origin+V(0,6.07f,0),V(4.85f,12.14f,2.69f),Yaw(n*60));
            // The roof collider narrows to its spike rather than clipping the
            // walking line with a rectangular silhouette.
            var spire=new BayMesh();
            spire.Pole(origin+V(0,12,0),origin+V(0,18.33f,0),2.91f,.33f,capSlate,18);
            spire.Finish("Bastion • ribbed slate",root,paint,true);
            for(int j=0;j<4;j++)
            {
                var block=V(s*(17.34f+j*8.36f),0,-38.79f);
                Post(block,3.4f,1.15f,.79f,escarp,8);
                Post(block+V(0,3.39f,0),.25f,.85f,.84f,course,8);
                Post(block+V(0,3.61f,0),.76f,.838f,.341f,capstone,8);
                Solid(block+V(0,2,0),V(1.73f,4,1.73f));
            }
            // Indented stone leg from the sloping battery to the curtain.
            for(int j=0;j<4;j++)
                Box(V(s*(17.34f+j*8.36f),1.72f,-38.03f),1.29f,3.46f,1.36f,course,true);
        }
    }

    void CourtMasonry()
    {
        // Only the exposed faces need joints. Keep the structural silhouette
        // separate, so the fine work can disappear at long range.
        for(int side=-1;side<=1;side+=2)
        for(int row=0;row<14;row++)
        {
            float x=8.2f;
            float y=.28f+.506f*row;
            float front=row<4?-37.91f:-37.54f;
            while(x<46.94f)
            {
                float n=Min(47,x+MRange(.79f,1.77f));
                Color c=course*MRange(.785f,.92f);
                float x0=side>0?x:-n, x1=side>0?n:-x;
                b.Face(V(x0+.011f,y-.247f,front),V(x0+.011f,y+.232f,front),
                    V(x1-.011f,y+.232f,front),V(x1-.011f,y-.247f,front),c);
                x=n;
            }
        }
        for(int side=-1;side<=1;side+=2)
        for(int k=0;k<20;k++)
        {
            var v=V(side*3.89f,.4f+1.18f*(k%3),-39.48f+.461f*k);
            Box(v,.1f,.021f,.217f,escarp);
        }
        Detail("Flint repairs along the curtain",V(0,5,-39),128);
    }

    // Each gargoyle is carved as a ruff of acanthus locks around two flat
    // cheek planes. The open, bronze-lined throat narrows towards a reed in
    // the gate stone. Tilt the faces down toward a viewer on the bridge.
    void StoneLion(Vector3 p)
    {
        var sandstone=C(0xb89a70);var ridge=C(0xe0be89);var recess=C(0x685941);
        var tarnish=C(0x39635c);
        var incline=Quaternion.AngleAxis(-11,Vector3.right);
        Vector3 At(float x,float y,float z)=>p+incline*V(x,y,z);
        // Sculpt the twisted locks against softened shadow planes.
        for(int n=0;n<26;n++)
        {
            float th=(n+.5f)*PI/13;
            var r=ArchRay(th);var tangent=ArchRay(th+PI*.5f);
            float length=1.64f+.084f*Cos(7*th)+.053f*Sin(11*th);
            Vector3 Curl(float u,float side)
            {
                var flat=r*Lerp(.8f,length,u)+tangent*(.28f*u*Sin(th)-.12f*Sin(5*u)+side*(.18f-.13f*u*u));
                return At(flat.x,flat.y,-.86f+.47f*u-.17f*Cos(u*4.4f)+.18f*Abs(side));
            }
            for(int k=0;k<6;k++)
            {
                float a=k/6f,d=(k+1)/6f;
                b.Face(Curl(a,0),Curl(d,0),Curl(d,-1),Curl(a,-1),sandstone*(.81f+.033f*k));
                b.Face(Curl(a,1),Curl(d,1),Curl(d,0),Curl(a,0),Color.Lerp(ridge,course,.15f*k));
            }
        }
        // Open mouth is the acoustic horn. Shape the lower jaw separately
        // from the brow so no solid face or stone sphere closes the opening.
        Vector3 Lip(float a,float depth,float radius)
        {
            float u=Cos(a),v=Sin(a);
            return At(.46f*radius*u*(1+.25f*v),-.655f+.415f*radius*v,-depth+.092f*u*u);
        }
        for(int n=0;n<32;n++)
        {
            float a=n*PI/16,c=(n+1)*PI/16;
            b.Face(Lip(a,1.23f,1.31f),Lip(a,1.34f,1.08f),Lip(c,1.34f,1.08f),Lip(c,1.23f,1.31f),ridge);
            b.Face(Lip(a,1.34f,1.08f),Lip(a,1.29f,.91f),Lip(c,1.29f,.91f),Lip(c,1.34f,1.08f),tarnish);
            b.Face(Lip(a,1.29f,.91f),Lip(a,.61f,.5f),Lip(c,.61f,.5f),Lip(c,1.29f,.91f),recess*.62f);
            b.Face(Lip(a,.61f,.5f),At(0,-.655f,-.6f),At(0,-.655f,-.6f),Lip(c,.61f,.5f),ironGate);
        }
        for(int s=-1;s<=1;s+=2)
        {
            Blob(At(.84f*s,.67f,-.64f),.348f,.35f,.23f,sandstone,11);
            Blob(At(.865f*s,.69f,-.76f),.208f,.22f,.141f,recess,8);
            Blob(At(.65f*s,.11f,-.72f),.51f,.75f,.461f,sandstone,14,.043f);
            Blob(At(.43f*s,.245f,-1.117f),.291f,.179f,.114f,recess,12);
            Blob(At(.407f*s,.23f,-1.156f),.167f,.103f,.13f,copperGate,10);
            Blob(At(.401f*s,.23f,-1.253f),.047f,.074f,.056f,tarnish,8);
            b.Pole(At(.097f*s,.29f,-1.169f),At(.84f*s,.554f,-1.023f),.146f,.135f,ridge,9);
            b.Pole(At(.212f*s,.19f,-1.178f),At(.706f*s,.252f,-1.091f),.064f,.083f,sandstone,8);
            b.Pole(At(.24f*s,.363f,-1.08f),At(.079f*s,.91f,-.817f),.157f,.097f,sandstone,10);
            Blob(At(.229f*s,-.206f,-1.302f),.349f,.248f,.236f,capstone,13);
            for(int row=0;row<3;row++)for(int k=0;k<3;k++)
                Blob(At((.204f+.078f*row+.021f*k)*s,-.164f-.064f*k,-1.532f+.028f*row),.026f,.018f,.021f,recess,6);
            b.Pole(At(.36f*s,-.33f,-1.394f),At(.325f*s,-.678f,-1.398f),.075f,.018f,marl,9);
            for(int k=0;k<3;k++)
                b.Pole(At(.774f*s,.108f-.212f*k,-1.114f),At((1.29f-.09f*k)*s,-.25f-.35f*k,-.79f),.155f,.011f,sandstone,7);
        }
        Blob(At(0,.62f,-.691f),.734f,.427f,.405f,sandstone,15,.046f);
        Blob(At(0,.23f,-1.018f),.35f,.51f,.289f,ridge,14);
        Blob(At(0,-1.175f,-1.032f),.516f,.24f,.304f,sandstone,12);
        b.Pole(At(0,-.202f,-1.55f),At(0,-.014f,-1.43f),.097f,.272f,recess,8);
    }

    void MillTower(int index,Vector3 p)
    {
        // A twelve-sided hollow drum, open archways on the approach
        // and the side towards the fort. Side lights pierce the ground floor.
        bool test=index==1;
        Color sash=test?sailRed:C(0x37685d), oak=C(0x875a35), rope=C(0xb68d56);
        void Panel(int section,float x,float y,float r,float w,float h,float d,Color color,bool hard=false)
        {
            var turn=Yaw(30*section);
            var pos=p+turn*V(x,y,r);
            b.Box(pos,V(w,h,d),color,turn);
            if(hard)Solid(pos,V(w,h,d),turn);
        }
        for(int k=0;k<12;k++)
        {
            bool door=k==6||k==(test?9:3);
            if(!door)
            {
                Panel(k,0,.51f,6.89f,3.86f,1.06f,.73f,escarp,true);
                Panel(k,0,3.88f,6.81f,3.82f,1.71f,.64f,marl,true);
                for(int s=-1;s<=1;s+=2)
                    Panel(k,s*1.39f,2,6.81f,1.06f,2.06f,.64f,marl,true);
                Panel(k,0,1.08f,6.8f,1.93f,.19f,1,course);
                Panel(k,0,2,6.81f,.058f,1.9f,.1f,oak);
                Panel(k,0,2.45f,6.81f,1.84f,.071f,.1f,oak);
                Solid(p+Yaw(30*k)*V(0,2,6.82f),V(1.85f,2,.11f),Yaw(30*k));
            }
            else
            {
                Panel(k,0,4.11f,6.81f,3.86f,1.35f,.64f,marl,true);
                Panel(k,0,3.56f,6.81f,3.82f,.47f,.96f,oakGate);
                Panel(k,0,3.55f,7.34f,.82f,.68f,.12f,test?copperGate:rope);
                for(int s=-1;s<=1;s+=2)
                {
                    Panel(k,s*1.7f,1.71f,6.81f,.39f,3.49f,.9f,oakGate,true);
                    for(int h=0;h<3;h++)Panel(k,s*1.7f,.4f+1.31f*h,6.81f,.45f,.23f,.94f,ironGate);
                }
                if(test)
                {
                    Panel(k,.115f,3.56f,7.41f,.069f,.47f,.044f,ironGate);
                    Panel(k,0,3.356f,7.41f,.293f,.067f,.041f,ironGate);
                }
            }
            Panel(k,0,4.61f,6.81f,3.95f,.34f,1.02f,course);
            if(k%3!=0)continue;
            for(int j=0;j<3;j++)
            {
                float r=6.86f-j*.38f;
                float y=7.35f+j*4.65f;
                Panel(k,0,y,r,1.43f,2.18f,.42f,capstone);
                Panel(k,0,y,r+.15f,1.06f,1.88f,.2f,capSlate*.76f);
                Panel(k,0,y,r+.26f,.079f,1.84f,.1f,course);
                Panel(k,0,y,r+.26f,1.04f,.084f,.1f,course);
                Panel(k,0,y-1.14f,r,1.61f,.223f,.75f,course);
                for(int f=-1;f<=1;f+=2)
                    Panel(k,.81f*f,y,r-.027f,.51f,1.96f,.29f,sash);
            }
        }
        // Radial oak ceiling joists and the taper of the cap.
        Post(p+V(0,4.72f,0),17.31f,7.185f,5.68f,marl,24);
        Post(p+V(0,19.22f,0),.33f,6.04f,6.01f,sash,24);
        Post(p+V(0,21.45f,0),.86f,5.81f,6.36f,oakGate,24);
        Post(p+V(0,22.27f,0),1.78f,6.58f,5.24f,capSlate,24);
        Post(p+V(0,24.03f,0),3.42f,5.24f,1.77f,capSlate*1.12f,24);
        Post(p+V(0,27.44f,0),.74f,1.77f,.12f,capSlate,24);
        Post(p+V(0,28,0),2.81f,.12f,.065f,copperGate);
        Blob(p+V(0,30.83f,0),.24f,.24f,.24f,copperGate);
        for(int k=0;k<12;k++)
        {
            var dir=Ring(k*PI/6);
            Bent(p+dir*6.57f+V(0,22.27f,0),p+dir*5.23f+V(0,24.04f,0),.112f,ironGate);
            Bent(p+dir*5.23f+V(0,24.04f,0),p+dir*1.76f+V(0,27.44f,0),.112f,ironGate);
            Bent(p+V(0,4.56f,0),p+dir*6.9f+V(0,4.56f,0),.184f,oakGate);
        }
        Post(p-V(0,.18f,0),.193f,6.77f,6.77f,escarp,24);
        for(int k=-5;k<=5;k++)
            Box(p+V(k*1.12f,.011f,0),1.11f,.039f,2*Sqrt(39-k*k*1.25f),k%3==0?course:capstone);
        for(int k=0;k<12;k++)
        {
            // Carry the tiled floor through to the inner reveal of each door.
            var q=Yaw(30*k);
            b.Box(p+q*V(0,.003f,6.05f),V(3.26f,.027f,1.23f),escarp,q);
            if(k==6||k==(test?9:3))
                b.Box(p+q*V(0,.004f,7.03f),V(3.03f,.033f,.99f),course,q);
        }
        // Hang structural collisions on a low-poly tapered envelope.
        var envelope=new BayMesh();
        envelope.Pole(p+V(0,4.72f,0),p+V(0,22,0),7.13f,5.73f,marl,16);
        envelope.Pole(p+V(0,22,0),p+V(0,28,0),6.1f,.66f,capSlate,16);
        var hull=envelope.Finish("Mill cap • collision",root,paint,true,false);
        hull.GetComponent<MeshRenderer>().enabled=false;
        Finish(test?"Imperial relay • mill L":"Old granary • mill of the west wind");

        var spindle=p+V(0,20,-7.7f);
        var canvas=test?C(0xf1d6a8):C(0xeee4c9);
        for(int n=0;n<4;n++)
        {
            var q=Quaternion.Euler(0,0,n*90);
            b.Box(q*V(0,8.29f,0),V(.37f,16.55f,.444f),oakGate,q);
            b.Box(q*V(3.28f,10.52f,0),V(.103f,11.91f,.121f),oak,q);
            for(int k=0;k<=14;k++)
            {
                float h=4.7f+.831f*k;
                b.Box(q*V(1.43f,h,0),V(4.06f,.093f,.136f),oak,q);
                if(k==14)continue;
                var silk=k==12||k==1||k==0?sash:canvas*(.97f+.025f*(k%2));
                // Bellying, stitched bands of sailcloth. Keep the canvas
                // slightly forward of the lattice, including on the outer spar.
                Vector3 Pt(float u,float v)=>q*V(.2f+u*2.95f,h+v*.831f,-.143f-.401f*Sin(u*PI)-v*(1-v)*.136f);
                for(int m=0;m<4;m++)
                {
                    float a=m*.25f,c=a+.25f;
                    if(k==3 && m==0)continue;
                    b.Face(Pt(a,0),Pt(a,1),Pt(c,1),Pt(c,0),silk);
                }
                if(k%3==0)b.Pole(q*V(-.51f,h,0),q*V(-.51f,h+.83f,0),.034f,.034f,rope,5);
            }
            Bent(q*V(0,2,0),q*V(3.28f,4.7f,0),.096f,oak);
            b.Pole(q*V(3.28f,16.33f,0),q*V(0,9.61f,.44f),.025f,.025f,rope,5);
            for(int k=1;k<4;k++)
                b.Box(q*V(0,.95f+.82f*k,0),V(.46f,.19f,.52f),ironGate,q);
        }
        b.Pole(V(0,0,-.46f),V(0,0,3),.71f,.44f,oakGate,12);
        b.Pole(V(0,0,-.51f),V(0,0,-.15f),.85f,.86f,ironGate,12);
        b.Pole(V(0,0,-.67f),V(0,0,-.43f),.47f,.47f,copperGate,12);
        millWings[index]=Finish("Reefed canvas • pegged lattice");
        millWings[index].localPosition=spindle;
        var arbor=p+V(0,3.18f,.05f);
        var runner=p+V(0,0,.84f);
        // Crown wheel at the bottom of the drive and pinion beside it.
        // The two-to-one gear ratio also drives the visible lower stones.
        b.Pole(V(0,0,-1.16f),V(0,0,1.76f),.171f,.171f,oakGate,12);
        for(int j=0;j<28;j++)
        {
            var turn=Quaternion.Euler(0,0,j*360f/28);
            b.Box(turn*V(0,1.235f,0),V(.305f,.23f,.264f),oak,turn);
            b.Box(turn*V(0,1.387f,.089f),V(.124f,.156f,.26f),rope,turn);
            if(j%4==0)b.Box(turn*V(0,.62f,0),V(.155f,1.202f,.16f),oakGate,turn);
        }
        millShafts[index]=Finish("Crown wheel • replaceable teeth");
        millShafts[index].localPosition=arbor;
        Post(Vector3.zero,4.75f,.166f,.16f,ironGate,12);
        Post(V(0,.46f,0),.33f,1.04f,1.04f,test?ironGate:course,20);
        Post(V(0,.75f,0),.089f,1.064f,1.064f,copperGate,20);
        Post(V(0,1.73f,0),.19f,.604f,.604f,oakGate,14);
        for(int j=0;j<14;j++)
        {
            var q=Yaw(j*360f/14);
            b.Box(q*V(0,1.81f,.661f),V(.126f,.217f,.177f),oak,q);
            b.Box(q*V(0,.73f,.946f),V(.085f,.238f,.233f),test?copperGate:escarp,q);
        }
        millCogs[index]=Finish("Pinion • rolling bedstone");
        millCogs[index].localPosition=runner;
        // The open bearings, hopper and inspection hatches are at eye level.
        // Isolate the gear mesh from the working path with a knee-high
        // kick board and rail. All moving parts sit behind this front edge.
        Box(p+V(0,.18f,-.46f),3.56f,.37f,.11f,oakGate);
        Box(p+V(0,.91f,-.46f),3.65f,.092f,.122f,oak);
        Solid(p+V(0,.51f,-.46f),V(3.56f,1.02f,.12f));
        for(int s=-1;s<=1;s+=2)Box(p+V(1.74f*s,.45f,-.46f),.12f,.93f,.116f,oakGate);
        Post(runner,.414f,1.14f,1.11f,escarp,18);
        Solid(runner+V(0,.48f,0),V(2.06f,.96f,2.04f));
        Solid(runner+V(0,2,0),V(.39f,4,.39f));
        for(int s=-1;s<=1;s+=2)
        {
            var st=p+V(1.78f*s,0,.32f);
            Box(st+V(0,2.26f,0),.267f,4.52f,.316f,oakGate,true);
            Bent(st+V(0,2.78f,0),st+V(.97f*s,4.49f,0),.176f,oak);
            for(int n=0;n<4;n++)Box(st+V(0,.17f+1.31f*n,0),.292f,.114f,.339f,ironGate);
        }
        Box(p+V(0,3.15f,.57f),3.95f,.25f,.22f,oakGate);
        if(test)
        {
            // A physical L mark survives the loss of the painted inscription.
            var bench=p+V(-2,0,-1.19f);
            Box(bench+V(0,.43f,0),1.22f,.86f,.65f,oakGate,true);
            Box(bench+V(0,.89f,0),1.27f,.08f,.68f,ironGate);
            Box(bench+V(0,.57f,-.336f),.67f,.48f,.04f,copperGate);
            Box(bench+V(-.115f,.57f,-.362f),.061f,.329f,.024f,ironGate);
            Box(bench+V(0,.432f,-.363f),.27f,.056f,.023f,ironGate);
            for(int s=-1;s<=1;s+=2)
            for(int n=-1;n<=1;n+=2)
                Blob(bench+V(.291f*s,.57f+.191f*n,-.369f),.028f,.028f,.018f,ironGate,6);
            var latch=bench+V(0,.945f,0);
            b.Pole(latch,latch+V(.22f,0,0),.116f,.116f,copperGate,10);
            b.Pole(latch,p+V(-1.77f,.951f,.32f),.053f,.053f,copperGate);
            Bent(p+V(-1.77f,.951f,.18f),p+V(-1.77f,2.34f,.18f),.083f,copperGate);
            Bent(p+V(-1.77f,2.34f,.18f),p+V(-1.16f,2.34f,.18f),.089f,ironGate);
            Box(p+V(-1.2f,2.31f,.176f),.29f,.31f,.24f,ironGate);
            for(int j=0;j<10;j++)
                Box(p+V(2.512f+.171f*j,.045f,-1.78f),.163f,.036f,1.84f,oakGate);
            for(int j=-1;j<=1;j+=2)
                Box(p+V(3.29f,.074f,-1.78f+j*.62f),1.74f,.024f,.133f,ironGate);
            Box(bench+V(0,.972f,.156f),1.03f,.091f,.034f,oakGate);
            for(int j=-1;j<=1;j++)
            {
                var token=bench+V(j*.185f,.983f,-.213f);
                Post(token-V(0,.052f,0),.071f,.052f,.061f,j==0?copperGate:course);
            }
            for(int k=-1;k<=1;k+=2)
            {
                Box(bench+V(k*.557f,.441f,-.341f),.094f,.838f,.056f,escarp);
                Box(bench+V(k*.517f,.063f,0),.206f,.111f,.799f,ironGate);
                Box(bench+V(0,.442f,k*.25f),1.269f,.854f,.076f,ironGate);
                Box(bench+V(0,.443f,k*.259f),1.264f,.751f,.035f,copperGate);
                for(int n=0;n<5;n++)
                    Blob(bench+V(k*.557f,.153f+.152f*n,-.379f),.024f,.024f,.023f,copperGate,6);
            }
            // A single chase travels under the test desk. The brass strip
            // visible through the west door follows the sword linkage.
            b.Pole(bench+V(0,.172f,0),bench+V(-.834f,.172f,0),.074f,.074f,copperGate);
            b.Pole(bench+V(-.834f,.172f,0),bench+V(-.834f,.027f,0),.074f,.074f,copperGate);
            var station=p+V(2.35f,0,4.52f);
            Box(station+V(0,.86f,0),3.11f,.131f,1,oak);
            Solid(station+V(0,.472f,0),V(3.11f,.934f,1));
            foreach(int side in Mirror)foreach(int end in Mirror)
                Post(station+V(side*1.39f,.01f,end*.39f),.826f,.081f,.096f,oakGate,6);
            // Half-assembled governor and replacement ferrules.
            for(int j=0;j<6;j++)
            {
                var basePin=station+V(.5f+.139f*j,.935f,.09f);
                Post(basePin,.11f+j*.044f,.052f,.042f,copperGate,8);
            }
            Box(station+V(-.562f,.962f,0),1.23f,.122f,.773f,oakGate);
            Post(station+V(-.53f,.96f,0),.888f,.049f,.033f,copperGate);
            foreach(int side in Mirror)
            {
                var arm=station+V(-.53f,1.78f,0);
                b.Pole(arm,arm+V(.34f*side,-.37f,0),.032f,.026f,ironGate);
                Blob(arm+V(.34f*side,-.378f,0),.101f,.101f,.101f,copperGate,9);
            }
            Post(station+V(.42f,.021f,-.89f),.572f,.123f,.099f,oakGate);
            Post(station+V(.42f,.56f,-.89f),.104f,.33f,.338f,clay,14);
            Solid(station+V(.42f,.331f,-.89f),V(.57f,.662f,.57f));
            Finish("L • instrument desk and inspection hatch");
            b.Pole(Vector3.zero,V(0,.68f,0),.045f,.039f,ironGate);
            b.Pole(V(0,.62f,-.16f),V(0,.62f,.16f),.074f,.074f,sailRed);
            brakeHandle=Finish("Band brake • relay L");
            brakeHandle.localPosition=latch;
        }
        else
        {
            // The canvas sling, flour sacks and suspended particles
            // distinguish the mill that goes on turning after the test.
            Post(runner+V(0,.91f,0),.54f,.29f,.987f,oak,8);
            Post(runner+V(0,1.41f,0),.13f,1,1,oakGate,8);
            Post(runner+V(0,1.5f,0),.06f,.87f,.845f,capstone,8);
            var sling=p+V(2.86f,0,1.23f);
            b.Pole(sling+V(0,1,0),sling+V(0,4.45f,0),.029f,.027f,rope,6);
            b.Pole(sling+V(0,4.056f,-.126f),sling+V(0,4.056f,.123f),.266f,.266f,oakGate,12);
            Bent(sling+V(0,4.09f,0),sling+V(1.65f,4.48f,0),.131f,oak);
            for(int j=0;j<8;j++)
            {
                var q=j==0?sling+V(0,.77f,0):p+V(-3.45f+j%4*1.09f,0,3.61f+.99f*(j/4));
                Blob(q+V(0,.5f,0),.5f,.577f,.47f,j%3==0?marl:capstone,10,.1f);
                Post(q+V(0,.86f,0),.159f,.22f,.066f,course,8);
                Post(q+V(0,1.001f,0),.134f,.069f,.143f,marl,8);
                Post(q+V(0,.989f,0),.066f,.133f,.145f,rope,8);
                Solid(q+V(0,.57f,0),V(.78f,1.11f,.81f));
            }
            for(int j=0;j<50;j++)
            {
                var q=p+V(MRange(-1.3f,1.3f),MRange(.9f,2.28f),MRange(.5f,2));
                b.Oval(q,V(.013f,.012f,.012f),marl,4,3,.09f,.85f);
            }
            Finish("Flour hoist • buckwheat and linen sacks");
        }
    }
}
