using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

// Same continental height field, collision and depth chart. No second beach plane.
public sealed partial class BayIsland
{
    SoundingCove cove;

    static float CoveGrade(float x,float z,float h)
    {
        // On the western strand the long cut between the two piers is a
        // gently graded beach. Keep a deep berth at the harbour entrance.
        float corridor=Patch(x,z,-635,-551,401,471,17);
        float pocket=Abs(x+570);
        float edge=429+Clamp(pocket-3,0,22)*.32f+1.36f*Sin(x*.36f);
        float shelf=Clamp((z-edge)*.124f,-6,5);
        float shelfEdge=Line(pocket,3.38f,9)*Line(z,407,429)*(1-Line(z,452,462));
        shelf+=shelfEdge*(.57f*Sin(x*.48f+z*.29f)+.381f*Cos(z*.73f));
        shelf+=.23f*Sin(x*.56f)*Sin(z*.66f)*(1-Line(z,454,469));
        shelf=Lerp(-38,shelf,Line(z,392,419));
        shelf=Lerp(shelf,5,Line(z,454,469));
        return Lerp(h,shelf,corridor);
    }
    static Color CoveTone(float x,float z,float h,Color previous)
    {
        float t=Patch(x,z,-640,-551,404,469,13);
        float dry=Line(h,-.4f,1.18f);
        float grass=Line(h,2.27f,3.69f)*Line(Abs(x+570)-2*Sin(z*.29f),1.7f,5);
        float brush=PerlinNoise(x*.22f,z*.37f);
        Color c=Color.Lerp(C(0xcaa979),Color.Lerp(C(0xffedc8),C(0xe8cfad),brush),dry);
        c=Color.Lerp(c,Color.Lerp(C(0x879245),C(0xc2bd70),brush),grass);
        c=Color.Lerp(c,C(0x288c8d),Line(-h,.65f,6));
        return Color.Lerp(previous,c,t);
    }

    sealed class SoundingCove
    {
        readonly Material finish=new(Resources.Load<Shader>("CoveCraft"));
        readonly Transform root;
        readonly System.Random seed=new(832911);
        readonly Color oak=C(0x87502f),pitch=C(0x382b30),brass=C(0xd19742),rope=C(0xcda16c),
            chalk=C(0xfff1d4),rose=C(0xc97448),sea=C(0x176872),patina=C(0x337267);
        readonly int[] sides={-1,1};
        readonly Transform glider;
        readonly Transform[] wings=new Transform[2];
        readonly Vector3[] berth=new Vector3[4];
        readonly float[] bearings={-31,19,37,54};
        readonly Transform[] close=new Transform[3];
        float R(float a=0,float b=1)=>Lerp(a,b,(float)seed.NextDouble());
        static Vector3 Y(float h)=>Vector3.up*h;
        static BayMesh Work(FinishID id)=>new BayMesh{surface=id};

        // Barycentric interpolation on the actual rendered terrain diagonal.
        static Vector3 Bed(float x,float z)
        {
            const float d=184f/40;
            float a=Floor((x+Horizon)/d)*d-Horizon,b=Floor((z+Horizon)/d)*d-Horizon;
            float u=(x-a)/d,v=(z-b)/d;
            float h=(1-Max(u,v))*Height(a,b)+Min(u,v)*Height(a+d,b+d);
            h+=u>v?(u-v)*Height(a+d,b):(v-u)*Height(a,b+d);
            return V(x,h,z);
        }

        public SoundingCove(Transform parent)
        {
            root=new GameObject("Bronze Strait • the bleached shelf").transform;
            root.SetParent(parent,false);
            var ribs=Work(FinishID.Stone);
            // The valley of air between the weathered hooks remains open.
            // No rock projects into the carriageway at z=365 or clue arches.
            Rib(ribs,V(-620,1,456),V(-673,-3,408),35,6.3f);
            Rib(ribs,V(-613,0,440),V(-658,-3,395),30,5.1f);
            Rib(ribs,V(-603,0,426),V(-638,-3,390),22,3.7f);
            Rib(ribs,V(-584,1,451),V(-616,-4,401),24,3.8f);
            Rib(ribs,V(-580,-.5f,429),V(-602,-5,390),16,2.85f);
            Rib(ribs,V(-557,0,438),V(-535,-4,393),21,3.21f);
            Rib(ribs,V(-558,-1,421),V(-541,-4,383),14,2.1f);
            Rib(ribs,V(-421,0,453),V(-378,-2,406),28,4.57f);
            Rib(ribs,V(-412,0,433),V(-360,-3,397),21,3.55f);
            ribs.Scenery("Unlit limestone • salt, rain and overhangs",root,finish,true);
            Strand();
            Landing();
            berth[0]=V(-557,0,401);berth[1]=V(-614,0,388);
            berth[3]=V(-405,0,411);
            berth[2]=V(-445,0,413);
            for(int i=0;i<4;i++)Merchant(i,i==0?.78f:i==3?.87f:1);
            Soundings();
            Pilot();
            glider=Updraft();
            BeachGrass();
            SunkenFan();
        }

        // Build irregular, flattened tubes along offset cubic spines, with
        // karst feet sunk below the seabed. No illuminated doorway silhouette.
        void Rib(BayMesh m,Vector3 a,Vector3 b,float height,float radius)
        {
            var across=(b-a).normalized;
            var side=Vector3.Cross(Vector3.up,across).normalized;
            float phase=R(0,6.28f),bow=R(-4.71f,4.9f);
            bool split=height==30 || height==16 || height==21&&a.x< -400;
            bool slump=height==14 || height==22;
            // Two beds have lost their crowns. A low limb of a third
            // disappears into the rock and breaks through below the tide.
            float rise=split?.71f:slump?.57f:1;
            float bias=.287f*Sin(phase*4);
            Vector3 Spine(float u)
            {
                float t=Clamp01(u),s=1-t;
                return a*(s*s*s)+(a+Y(height*rise*(1.83f+bias))+side*bow+across*6)*3*s*s*t
                    +(b+Y(height*rise*(.954f-bias))+side*bow*.37f+across*5)*3*s*t*t+b*(t*t*t)
                    +Sin(PI*t)*radius*(side*.21f*Sin(t*14+phase)+Y(.16f*Sin(t*21+phase*3)));
            }
            const int steps=49,n=23;
            for(int j=0;j<=steps;j++)
            {
                float t=j/(float)steps;
                var axis=(Spine(t+.005f)-Spine(t-.005f)).normalized;
                var normal=Vector3.Cross(axis,side).normalized;
                float d=radius*(.344f+.886f*Pow(Abs(2*t-1),1.41f)+.067f*Sin(13*t+phase)+.049f*Cos(37*t+phase));
                if(split){
                    if(j>18 && j<35)continue;
                    if(j==18||j==35)d*=.08f;
                }
                for(int i=0;i<n;i++)
                {
                    float f=i*2*PI/n;
                    float flake=1+.137f*Sin(3*f+phase+3*t)+.126f*Cos(7*f+phase+1.5f*t)+.083f*Sin(25*t+4*f)
                        +.069f*Sin(18*f+11*t+phase)+.043f*Cos(77*t+3*f);
                    var p=Spine(t)+d*flake*(side*Cos(f)*.84f+normal*Sin(f)*1.23f);
                    var tint=Color.Lerp(C(0x9e9d95),chalk,.45f+.42f*Sin(f)+.15f*Cos(f*13+3*t));
                    var outward=(side*Cos(f)*1.23f+normal*Sin(f)*.84f).normalized;
                    int k=m.Point(p,outward,tint,new Vector2(t*(height+38),f*radius),axis);
                    if(j>0 && !(split&&j==35)){
                        int next=k-n+(i==n-1?1-n:1);
                        m.Quad(k-n,next,next+n,k);
                    }
                }
            }
            if(split)foreach(int j in new[]{18,35}){
                // Exposed, undercut ends of a former span. Broken
                // ledges around the break read as bedding planes,
                // leaving the channel open under the crossed teeth.
                float t=j/(float)steps;
                var blunt=Spine(t);
                var axis=(Spine(t+.005f)-Spine(t-.005f)).normalized;
                for(int k=-1;k<=1;k++){
                    float r=radius*(.39f+.14f*Cos(k+phase));
                    Rock(m,blunt+side*k*.263f*radius-axis*(j==18?1:-1)*.281f*radius,r,r*1.061f,r*1.23f,phase+k,chalk,true);
                }
            }
            for(int l=0;l<13;l++){
                float u=.031f+.012f*l;
                var p=Spine(u);
                float r=radius*Lerp(.89f,.55f,u*4);
                Rock(m,p+side*(r*.61f*Sin(l*2.4f)),r*1.16f,r*.917f,r*.983f,l+phase,C(0xefdbbd));
                if(l<6){
                    Rock(m,Spine(1-u),r*1.086f,r*.973f,r*1.253f,phase+l*.13f,C(0xddd9c5));
                }
            }
            foreach(var foot in new[]{a,b}){
                float bed=Bed(foot.x,foot.z).y;
                m.Pole(foot+Y(Min(bed-foot.y-3,-3)),foot+Y(.5f),radius*1.76f,radius*1.02f,C(0xb6afa1),13);
                for(int i=0;i<5;i++){
                    float r=radius*R(.54f,1.03f);
                    var q=foot+Ring(i*1.257f)*radius*.78f;
                    Rock(m,q,r,r*R(1.18f,1.89f),r*1.3f,R(),C(0xf2e3c5));
                }
            }
        }

        // Broken ledges. Offset, undercut strata cross the surface at different heights.
        void Rock(BayMesh m,Vector3 p,float rx,float ry,float rz,float f,Color c,bool fracture=false)
        {
            const int n=11;
            int start=0;
            for(int j=0;j<7;j++)
            {
                float h=j==0?-1:j==1?-.44f:j==2?-.17f:j==3?.02f:j==4?.58f:j==5?.86f:1;
                float scale=j==6?.004f:j==5?.62f:j==3?.87f:1;
                for(int i=0;i<n;i++)
                {
                    var d=Ring(i*2*PI/n+f);
                    float s=scale*(.94f+.13f*Sin(117*f+i*12.43f)+.12f*Cos(29*f+i*3.31f+j));
                    var q=p+V(rx*(s*d.x+.22f*h),ry*(h+.18f*d.z*s+(fracture?.035f*Sin(i*17+j):R(-.04f,.04f))*s),rz*(s*d.z-.19f*h));
                    var norm=(d+Y(j>=5?1.87f:j==3?.31f:.11f)).normalized;
                    var k=m.Point(q,norm,c*(j==2?.71f:.835f+.043f*j+(fracture?.038f*Cos(i+6*j):R(-.065f,.065f))));
                    if(i+j==0)start=k;
                    if(j>0){
                        int next=start+(j-1)*n+(i+1)%n;
                        m.Quad(k-n,next,next+n,k);
                    }
                }
            }
        }

        // The same honeycombed stone breaks through the sand beside the
        // open swim lane and again below the tide pilot's door.
        void Soundings()
        {
            var bluff=Work(FinishID.Stone);
            var reef=Work(FinishID.Stone);
            var grove=Work(FinishID.Leaf);
            var garden=Work(FinishID.Leaf);
            for(int i=0;i<69;i++){
                // An exposed outer headland; highest shoulders are west of
                // the first grain shelter, away from the residential lane.
                float x=R(-651,-606),z=R(419,457);
                if(Abs(x+633)<6 || Abs(x+590)<6)continue;
                var p=Bed(x,z);
                float h=Max(0,12-p.y+8*PerlinNoise(x*.079f,z*.079f));
                var mid=p+Y(.36f*h);
                Rock(bluff,mid,R(2,5),h*.57f,R(2,5),R(),C(0xf2d7b2));
                if(i%3!=0)Cypress(grove,mid+Y(h*.43f),R(3.2f,9.6f));
            }
            foreach(int s in sides){
                for(int i=0;i<44;i++){
                    float z=R(413,466);
                    var p=Bed(-570+s*(s>0?R(8.7f,12.41f):R(9.6f,14.23f)),z);
                    float h=Max(.77f,(1+Sin(z*.247f+s))*R(1.4f,4.21f));
                    Rock(bluff,p,R(1.89f,2.56f),h,R(2.4f,3.36f),R(),C(0xf4d9bc));
                    if(i%4==2)Cypress(grove,p+Y(h*.82f),R(2.4f,8.5f));
                    for(int j=0;j<7;j++){
                        var sprig=p+Ring(2.431f*j)*.832f;
                        Tuft(grove,sprig+Y(h*.88f),R(.29f,.611f),j%2==1);
                    }
                }
                for(int j=0;j<112;j++){
                    float x=-490+s*R(11,29);
                    float z=R(151,260);
                    if(s==1 && Abs(z-232)<15 || s<0 && Abs(z-241)<7 && x< -504)continue;
                    var p=Bed(x,z);
                    float r=R(.48f,2.93f);
                    float h=r*R(.47f,3.1f);
                    if(z<180 && Abs(x+490)>14 && j%3==0)h*=2.61f;
                    Rock(reef,p,r,h,r*1.418f,R(),j%2==0?C(0x819798):C(0xd4c9ad));
                    if(j%2==1)continue;
                    var cluster=p+Y(h*.81f);
                    for(int i=0;i<11;i++){
                        var b=Ring(i*2.4f)*r*.39f;
                        var tip=cluster+b+Y(R(.57f,1.741f));
                        var mid=Vector3.Lerp(cluster,tip,.56f);
                        var dye=i%3==1?C(0xcf675f):C(0xffac75);
                        garden.Pole(cluster,mid,.108f,.076f,dye,5);
                        garden.Pole(mid,tip,.081f,.032f,dye,5,chalk);
                        garden.Pole(mid,mid+Y(.48f)-b*.22f,.065f,.032f,dye,5,chalk);
                    }
                }
            }
            // Sparse bottom strata, clear of the existing pier, route down
            // to Pearl, guardian footings, three signals and vessel lane.
            for(int i=0;i<46;i++){
                float z=R(381.2f,420.7f);
                var p=Bed(i%2==0?R(-606,-579):R(-553,-535),z);
                float h=Min(-p.y-1.58f,R(1.91f,6.133f));
                if(h>.541f)Rock(reef,p,R(1.09f,3.68f),h,R(2.87f,4.44f),R(),C(0xd8d5be));
            }
            bluff.Scenery("The furrowed headland",root,finish,true);
            grove.Scenery("The old cypress terraces",root,finish);
            reef.Scenery("Spur and groove • drowned limestone",root,finish,true);
            garden.Scenery("The gorgonian reach",root,finish,false,false);
        }

        // A flooded fan of the limestone beds beneath the pilot's house.
        // Stay entirely below its lower sill and out of the central passage.
        // The two plankton gardens frame the house from either approach.
        void SunkenFan()
        {
            var karst=Work(FinishID.Stone);
            var coral=Work(FinishID.Leaf);
            foreach(int side in sides){
                for(int j=0;j<14;j++){
                    var z=184.4f+1.79f*j;
                    float high=3.43f+7.24f*Sin(PI*j/14)+.38f*Sin(j*2.4f);
                    var pivot=V(-490+side*(9.51f+.72f*Cos(j+4*side)),-38,z);
                    Rock(karst,pivot,1.89f,high,2.71f,side+j,C(0xa7ad99));
                    for(int i=0;i<4;i++){
                        var a=pivot+Y(high*(.39f+.131f*i))+V(1.31f*side,0,.31f*Sin(i));
                        Rock(karst,a,1.79f,.271f,1.126f,i+j,C(0x7c998e));
                        var baseP=a+Y(.163f);
                        for(int l=0;l<6;l++){
                            var d=Ring(l*2.41f);
                            var tip=baseP+d*.67f+Y(R(.39f,.814f));
                            BayIsland.Blade(coral,baseP,tip-d*.28f,tip,.17f,patina,C(0xf1d495),.63f);
                        }
                    }
                    if(j%3!=0)continue;
                    // Fan corals hold out a network of short stems into the
                    // current, dense at their bases and pale at the tips.
                    var rootP=pivot+Y(high*.762f);
                    var stem=rootP+Y(1.27f);
                    CoralBranch(rootP,stem,.147f,.09f);
                    for(int b=-4;b<=4;b++){
                        var d=V(Sin(.33f*b),Cos(.33f*b),.124f*Sin(j*4.68f));
                        var tip=stem+d*R(.83f,1.917f);
                        CoralBranch(stem,tip,.074f,.037f);
                        for(int i=0;i<7;i++){
                            var q=Vector3.Lerp(stem,tip,.29f+.114f*i);
                            var v=q+d*.336f+V(.117f*(i%2==0?1:-1),.09f,.062f);
                            CoralBranch(q,v,.031f,.009f);
                        }
                    }
                    void CoralBranch(Vector3 x,Vector3 y,float l,float r)
                        =>coral.Pole(x,y,l,r,C(0xbf514a),5,C(0xffcc99));
                }
            }
            karst.Scenery("Pearl • drowned slopes",root,finish,true);
            coral.Scenery("Pearl • the red comb gardens",root,finish,false,false).gameObject.layer=6;
        }

        // Rockrose, juniper, bent oats and a green understorey on the lee
        // side of the cliffs. The dry lane and hauling station stay visible.
        void BeachGrass()
        {
            var oats=Work(FinishID.Leaf);
            var slabs=Work(FinishID.Stone);
            var rim=Work(FinishID.Leaf);
            for(int i=0;i<2110;i++){
                float z=R(440,481);
                int side=i%2==0?1:-1;
                float x=-570+side*R(1.24f,9.4f)+.56f*Sin(z*.336f);
                var p=Bed(x,z);
                float d=Abs(x+570);
                if(p.y<1.12f||d<1.35f||x> -567&&x< -563&&Abs(z-451.62f)<2.01f)continue;
                float mass=PerlinNoise(.344f*x,.127f*z);
                if(mass<.24f)continue;
                float height=R(.27f,.84f)*(.38f+mass)*Lerp(.39f,1,InverseLerp(1.37f,3.49f,d));
                var shade=Color.Lerp(C(0x4d6237),C(0xa49b4b),.3f+.57f*Cos(2.41f*i));
                for(int j=0;j<6;j++){
                    var dir=Ring(j*2.41f+i);
                    var a=p+dir*.09f-Y(.076f);
                    var tip=a+height*(Y(R(.63f,1.11f))+dir*.454f+Vector3.right*.351f);
                    var q=Vector3.Lerp(a,tip,.63f)+Y(.137f*height);
                    BayIsland.Blade(oats,a,q,tip,.061f,shade*.64f,Color.Lerp(shade,C(0xefd574),R(.27f,.91f)),.452f);
                    if(j>0||mass<.56f)continue;
                    var t=tip+Y(.23f)+Vector3.right*.206f;
                    BayIsland.Blade(oats,tip,Vector3.Lerp(tip,t,.46f),t,.041f,C(0x9f7136),C(0xffe6ab),.416f);
                }
            }
            // Thin ledges extending from the western face. Their long axes
            // slope gently toward the screen of cypress above the path.
            foreach(int side in sides){
                for(int i=0;i<29;i++){
                    float z=R(437.6f,466.7f);
                    float x=-570+side*(side>0?R(7.73f,10.06f):R(6.39f,9.648f));
                    var p=Bed(x,z);
                    float h=R(.76f,2.86f);
                    var shoulder=p+Y(h*.39f);
                    Rock(slabs,shoulder,1.43f,h*.61f,R(1.41f,2.84f),i*.839f,chalk);
                    for(int k=0;k<13;k++){
                        var rootP=shoulder+Y(h*.481f)+Ring(k*2.4f)*.61f;
                        for(int j=0;j<8;j++){
                            var d=Ring(j*2.399f+i);
                            var end=rootP+d*R(.27f,.67f)+Y(R(.117f,.523f));
                            var tint=Color.Lerp(C(0x28624d),C(0x9a9839),R(.23f,.86f));
                            BayIsland.Blade(rim,rootP-Y(.197f),end-d*.241f+Y(.126f),end,.138f,tint*.46f,tint,.419f);
                        }
                        if(k%4==0){
                            var stem=rootP+Y(.614f);
                            rim.Pole(rootP-Y(.23f),stem,.018f,.009f,C(0x4a7133),4);
                            for(int j=0;j<6;j++){
                                var end=stem+Ring(2.4f*j)*.172f-Y(j*.061f);
                                BayIsland.Blade(rim,stem-Y(.32f),end+Y(.036f),end+Y(.123f),.061f,C(0xb04755),C(0xfcb88c),.261f);
                            }
                        }
                    }
                }
            }
            oats.Scenery("Lee oat grass and sunlit seed heads",root,finish,false,false).gameObject.layer=6;
            slabs.Scenery("Layered rock-rose ledges",root,finish,true);
            rim.Scenery("Evergreen margins of the tide pools",root,finish).gameObject.layer=6;
        }

        void Strand()
        {
            var cliff=Work(FinishID.Stone);
            var botany=Work(FinishID.Leaf);
            var shingle=Work(FinishID.Stone);
            foreach(int s in sides)
            {
                for(int i=0;i<18;i++){
                    float z=427+i*2.53f;
                    var p=Bed(-570+s*(10.7f+2.1f*Sin(i*.64f+s)),z);
                    float h=R(1.8f,3.66f)+(s>0?4:2)*(1+Sin(i*.51f))*.58f;
                    if(i>=14)h*=.38f;
                    Rock(cliff,p,R(1.96f,3.29f),h,3.24f,R(),chalk);
                    if(i%3==0 && i<14)Cypress(botany,p+Y(h*.63f),R(4,8.4f));
                }
                for(int i=0;i<29;i++){
                    var p=Bed(-570+s*R(6,10.8f),R(411,451));
                    float w=R(.39f,1.49f);
                    Rock(cliff,p,w,w*R(.5f,1.25f),w*1.3f,R(),C(0xe7d8be));
                }
                for(int i=0;i<182;i++){
                    var p=Bed(-570+s*R(2.32f,7.4f),R(447,475));
                    if(Abs(p.x+565.32f)<.81f && Abs(p.z-451.62f)<1.02f)p=Bed(p.x+1.69f,p.z);
                    Tuft(botany,p,R(.25f,.59f),i%3==1);
                }
            }
            for(int i=0;i<236;i++){
                var p=Bed(R(-578,-562),R(426,473));
                if(Abs(p.x+570)<1.6f && p.z>446)continue;
                float r=R(.042f,.15f);
                shingle.Oval(p,V(r,r*.42f,r*1.3f),Color.Lerp(C(0xa17b68),chalk,R()),6,3,.137f);
            }
            for(int i=0;i<67;i++){
                float x=-570+R(-1.06f,1.06f);
                float z=445+i*.44f;
                var p=Bed(x,z);
                var q=Bed(x,z+.55f);
                shingle.Box(p-Y(.077f),V(R(.23f,.75f),.182f,R(.22f,.63f)),Color.Lerp(chalk,C(0xc1a388),R()),
                    Quaternion.LookRotation(q-p)*Yaw(R(-34,34)));
            }
            // Salt-tolerant rock roses on the lee side of the hauling station.
            // The crest and bell handle remain clear for a close inspection.
            for(int i=0;i<47;i++){
                var p=Bed(-565.3f+1.08f*Sin(i*2.421f),450.2f-.88f*Cos(i*2.421f));
                float rise=.123f+.18f*Abs(Sin(7*i));
                var blossom=p+Y(rise);
                botany.surface=FinishID.Leaf;
                botany.Pole(p-Y(.061f),blossom,.013f,.008f,patina,4);
                for(int k=0;k<7;k++){
                    var d=Ring(k*2.398f+i);
                    var v=Vector3.Cross(Vector3.up,d);
                    var b=p+d*.131f+Y(.056f);
                    botany.Face(p,b+v*.047f,p+d*.261f+Y(.108f),b-v*.047f,C(0x6f843c));
                    var col=i%3==2?C(0xc55874):i%3==1?C(0xe1aed6):chalk;
                    var tip=blossom+d*.093f+Y(.041f);
                    var fold=blossom+d*.059f+Y(.018f);
                    botany.Face(blossom,fold+v*.031f,tip,fold-v*.031f,col);
                }
                botany.Oval(blossom+Y(.011f),V(.028f,.022f,.028f),C(0xffb22c),6,3);
            }
            cliff.Scenery("Blown limestone and tide pools",root,finish,true);
            close[0]=botany.Scenery("Sea pink, dune oats and Italian cypress",root,finish);
            close[1]=shingle.Scenery("Shingle and cobbles • worn footpath",root,finish,false,false);
        }
        void Cypress(BayMesh m,Vector3 p,float h)
        {
            m.surface=FinishID.Oak;m.Pole(p-Y(h*.29f),p+Y(h*.8f),.14f,.045f,pitch,7);
            m.surface=FinishID.Leaf;
            // An off-centre stem and overlapping upward sprays. Stagger
            // each one but retain twelve seed draws for the next shoreline.
            for(int i=0;i<12;i++){
                float t=i/12f;
                float d=h*(.127f-.092f*t);
                var tint=Color.Lerp(C(0x103d34),C(0x6f8c39),R(.01f,.64f));
                var a=p+Y((.035f+t*.84f)*h)+V(.06f*h*t*t,0,.16f*Sin(t*2.4f));
                for(int k=0;k<8;k++){
                    var dir=Ring(i*2.4f+k*.7854f);
                    var b=a+Y(h*.093f)+dir*d*(1+.21f*Cos(i+3*k));
                    var tip=b+Y(h*(.124f+.041f*Sin(i+k*4.47f)))-dir*(d*.23f);
                    var width=Vector3.Cross(Vector3.up,dir)*d*.648f;
                    var n=(dir+Y(.31f)).normalized;
                    int id=m.Point(a,n,tint*.58f);
                    m.Point(b-width,n,tint*.84f,.091f);
                    m.Point(tip,n,tint*1.44f,.34f);
                    m.Point(b+width,n,tint,.118f);
                    m.Quad(id,id+1,id+2,id+3);
                    if(k%2==0)continue;
                    int twig=m.Point(b-Y(.133f),n,tint,.12f);
                    m.Point(b+width*.57f,n,tint,.14f);
                    m.Point(b+dir*.132f+width*.98f+Y(.19f),n,tint*1.55f,.28f);
                    m.Tri(twig,twig+1,twig+2);
                }
            }
        }
        void Tuft(BayMesh m,Vector3 p,float height,bool flower)
        {
            for(int j=0;j<11;j++){
                var d=Ring(j*2.4f+R(0,.1f));
                float h=height*R(.54f,1.16f);
                var a=p+d*.13f-Y(.071f);
                var b=a+Y(h*.61f)+d*h*.24f;
                var up=(Y(.31f)-d).normalized;
                var side=Vector3.Cross(d,Vector3.up)*R(.009f,.021f);
                Color c=Color.Lerp(C(0x526030),C(0xe4ce72),R());
                int k=m.Point(a-side,up,c*.51f);
                m.Point(a+side,up,c*.51f);
                m.Point(b+side,up,c,.11f);m.Point(b-side,up,c,.11f);
                m.Point(a+Y(h)+d*.56f*h,up,c*1.23f,.37f);
                m.Quad(k,k+1,k+2,k+3);m.Tri(k+3,k+2,k+4);
            }
            if(!flower)return;
            var head=p+Y(height*1.09f);
            m.Pole(p-Y(.04f),head,.008f,.004f,patina,4);
            var dye=R()>.54f?C(0xbc98da):C(0xffefd6);
            for(int i=0;i<6;i++){
                var d=Ring(i*PI/3);
                var side=Vector3.Cross(Vector3.up,d)*.015f;
                var mid=head+d*.031f+Y(.013f);
                m.Face(head,mid+side,head+d*.055f+Y(.017f),mid-side,dye);
            }
            m.Oval(head+Y(.007f),V(.019f,.015f,.019f),C(0xffac36),6,3);
        }
        // Ring of turned wood, braided hemp, or forged bronze. The opening
        // is real, so the ground and water are still visible through the coil.
        void RingAt(BayMesh m,Vector3 p,Vector3 a,Vector3 b,float radius,float thread,Color color,int count=16)
        {
            var start=p+a*radius;
            for(int j=1;j<=count;j++){
                float t=j*2*PI/count;
                var end=p+(a*Cos(t)+b*Sin(t))*radius;
                m.Pole(start,end,thread,thread,color,5);start=end;
            }
        }
        void LineAt(BayMesh m,Vector3 a,Vector3 b,float sag,float width,Color dye,int steps=10)
        {
            var start=a;
            for(int j=1;j<=steps;j++){
                float u=j/(float)steps;
                var end=Vector3.Lerp(a,b,u)-Y(sag*4*u*(1-u));
                m.Pole(start,end,width,width,dye,5);start=end;
            }
        }
        void Lamp(BayMesh m,Vector3 p)
        {
            m.surface=FinishID.Brass;
            m.Pole(p,p+Y(.076f),.126f,.16f,patina,10);
            m.Pole(p+Y(.34f),p+Y(.444f),.174f,.053f,brass,10);
            m.Pole(p+Y(.443f),p+Y(.505f),.048f,.019f,patina,7);
            for(int i=0;i<5;i++){
                var a=p+Ring(i*PI*.4f)*.13f;
                m.Pole(a+Y(.052f),a+Y(.35f),.012f,.012f,patina,5);
            }
            m.surface=FinishID.Glow;
            m.Pole(p+Y(.063f),p+Y(.354f),.101f,.11f,C(0xffc06c),10);
        }

        void Landing()
        {
            var solid=Work(FinishID.Oak);var fittings=Work(FinishID.Oak);
            var start=Bed(-564.75f,435)+Y(.075f);
            float h=start.y;
            // A single, level collision strip sits beneath the gapped planks.
            Block(root,start+V(0,-.095f,-7.09f),V(2.65f,.19f,14.27f));
            for(int i=0;i<53;i++){
                var p=start+V(0,-.09f,-.101f-i*.269f);
                fittings.Box(p,V(R(2.66f,2.72f),.18f,.26f),Color.Lerp(C(0xc99963),C(0x92604b),R()));
                foreach(int s in sides){
                    fittings.surface=FinishID.Iron;
                    fittings.Pole(p+V(s*1.066f,.083f,0),p+V(s*1.066f,.095f,0),.013f,.014f,pitch,6);
                }
                fittings.surface=FinishID.Oak;
            }
            foreach(int s in sides){
                fittings.Box(start+V(s*.89f,-.34f,-7),V(.23f,.34f,14.4f),pitch);
                for(int j=0;j<=6;j++){
                    var post=start+V(s*1.22f,0,-.26f-j*2.278f);
                    solid.Pole(post+Y(Min(-.53f,Bed(post.x,post.z).y-h-.56f)),post+Y(.73f),.162f,.125f,oak,9,pitch);
                    fittings.surface=FinishID.Brass;
                    fittings.Pole(post+Y(.618f),post+Y(.721f),.134f,.137f,patina,10);
                    fittings.surface=FinishID.Linen;
                    for(int k=0;k<3;k++)RingAt(fittings,post+Y(.432f+k*.046f),Vector3.right,Vector3.forward,.138f,.024f,rope,10);
                    if(j>0 && (j!=5 || s>0))LineAt(fittings,post+Y(.48f),post+V(0,.48f,2.278f),.264f,.023f,rope);
                    if(j==6 || j==1)Lamp(fittings,post+Y(.73f));
                }
            }
            fittings.surface=FinishID.Linen;
            for(int k=0;k<5;k++)RingAt(fittings,start+V(.65f,.022f,-12.53f),Vector3.right,Vector3.forward,.12f+.045f*k,.023f,rope,21);

            // A hand winch with double cheeks, brass axle and hanging ship bell
            // on a limestone hauling station at the bend above the shallows.
            var anchor=Bed(-565.32f,451.62f);
            solid.surface=FinishID.Stone;
            solid.Box(anchor+Y(.17f),V(1.23f,1.41f,1.67f),C(0xd8bf9e));
            solid.Box(anchor+Y(.903f),V(1.32f,.13f,1.76f),chalk);
            solid.surface=FinishID.Oak;
            foreach(int s in sides){
                var p=anchor+V(0,.98f,s*.55f);
                solid.Box(p+Y(.38f),V(.16f,.81f,.19f),oak);
                fittings.Box(p+Y(.74f),V(.19f,.14f,.212f),patina);
                fittings.Pole(p+V(.45f,0,0),p+Y(.53f),.071f,.071f,oak,5);
                fittings.Pole(p+V(-.45f,0,0),p+Y(.53f),.071f,.071f,oak,5);
            }
            fittings.surface=FinishID.Brass;
            var spindle=anchor+Y(1.53f);
            fittings.Pole(spindle-Vector3.forward*.91f,spindle+Vector3.forward*.91f,.081f,.081f,brass,12);
            foreach(int s in sides){
                var ring=spindle+Vector3.forward*(s*.761f);
                RingAt(fittings,ring,Vector3.right,Vector3.up,.41f,.036f,brass,22);
                for(int j=0;j<8;j++){
                    var q=Quaternion.Euler(0,0,45*j)*Vector3.up;
                    fittings.Pole(ring,ring+q*.435f,.035f,.021f,patina,6);
                    fittings.Pole(ring+q*.41f,ring+q*.54f,.049f,.028f,oak,7);
                }
            }
            fittings.surface=FinishID.Linen;
            for(int j=0;j<19;j++)RingAt(fittings,spindle+V(0,0,j*.046f-.43f),Vector3.right,Vector3.up,.164f+.014f*Sin(.61f*j),.026f,rope,16);

            // Knee braces fit the twenty-one-metre line of the old piers.
            // Doubled timbers support the exposed stone end above high water.
            foreach(float x in new[]{-633f,-590f,-547f,-433f,-390f,-347f}){
                foreach(int s in sides){
                    var end=V(x+s*3.77f,5,428);
                    fittings.surface=FinishID.Oak;
                    fittings.Box(end+V(-s*.63f,-1.11f,0),V(2.39f,.39f,.794f),oak);
                    fittings.Pole(end-Y(3.87f),end+V(-s*2.79f,-1.07f,0),.223f,.193f,oak,6);
                    fittings.Box(end+V(-s*1.352f,-1.08f,18.56f),V(.37f,.698f,40.95f),pitch);
                    for(int j=0;j<5;j++){
                        var post=end+V(0,0,j*10);
                        fittings.surface=FinishID.Iron;
                        fittings.Pole(post-Y(1.81f),post-Y(1.61f),.486f,.485f,patina,9);
                        fittings.Pole(post+Y(.412f),post+Y(.539f),.462f,.46f,brass,9);
                        if(j==0)Lamp(fittings,post+Y(.94f));
                        if(j==4)continue;
                        fittings.surface=FinishID.Oak;
                        fittings.Pole(post-Y(3.61f),post+V(0,-.84f,3.19f),.216f,.151f,oak,6);
                        fittings.Pole(post+V(0,-.84f,6.81f),post+V(0,-3.61f,10),.151f,.216f,oak,6);
                    }
                }
                for(int i=-4;i<=4;i++){
                    var board=V(x+i*.841f,4.569f,425.97f);
                    fittings.surface=FinishID.Oak;
                    fittings.Box(board,V(.822f,.81f,.157f),oak*(.83f+.163f*Sin(i)));
                    fittings.surface=FinishID.Brass;
                    fittings.Pole(board,board-Vector3.forward*.118f,.087f,.062f,patina,9);
                }
            }
            // Terracotta grain sheds sit only on the established high quays.
            foreach(float x in new[]{-633f,-590f,-547f,-433f,-390f})
            {
                var p=V(x,5,462+(x%3)*2);
                foreach(int s in sides){
                    solid.surface=FinishID.Oak;
                    for(int i=-1;i<=1;i++){
                        var q=p+V(s*3.135f,0,i*6);
                        solid.Box(q+Y(1.822f),V(.26f,3.644f,.26f),oak);
                        fittings.surface=FinishID.Stone;
                        fittings.Box(q+Y(.25f),V(.46f,.51f,.46f),chalk);
                        fittings.surface=FinishID.Oak;
                        fittings.Pole(q+Y(2.53f),q+V(-s*.891f,3.55f,0),.11f,.11f,oak,6);
                        fittings.Box(q+V(-s*1.568f,3.62f,0),V(3.46f,.21f,.19f),pitch);
                    }
                    solid.Box(p+V(s*3.12f,3.75f,0),V(.26f,.28f,13.63f),oak);
                    var qroof=Quaternion.Euler(0,0,-s*20);
                    solid.surface=FinishID.Plaster;
                    solid.Box(p+V(s*1.824f,4.51f,0),V(3.973f,.223f,13.65f),rose,qroof);
                    fittings.surface=FinishID.Slate;
                    for(int j=-19;j<=19;j++){
                        var a=p+V(0,5.305f,j*.35f);
                        fittings.Pole(a,a+V(3.82f*s,-1.394f,0),.095f,.108f,Color.Lerp(C(0xaf5842),C(0xd6835b),R()),6);
                    }
                    var rack=p+V(s*2.34f,.765f,-3);
                    solid.surface=FinishID.Oak;
                    solid.Box(rack-Y(.368f),V(1.24f,.8f,4.5f),oak);
                    for(int i=0;i<6;i++){
                        var jar=rack+V(0,.04f,i*.699f-1.72f);
                        fittings.surface=FinishID.Porcelain;
                        var tint=i%3==2?sea:rose;
                        fittings.Pole(jar,jar+Y(.46f),.191f,.31f,tint,12);
                        fittings.Pole(jar+Y(.46f),jar+Y(.73f),.31f,.154f,tint,12);
                        fittings.Pole(jar+Y(.72f),jar+Y(.82f),.13f,.157f,tint,12);
                        fittings.Pole(jar+Y(.82f),jar+Y(.831f),.126f,.125f,pitch,12);
                        RingAt(fittings,jar+Y(.63f),Vector3.right,Vector3.up,.287f,.029f,tint,12);
                    }
                    Lamp(fittings,p+V(s*2.43f,.84f,2));
                    solid.Box(p+V(s*2.43f,.415f,2),V(.52f,.85f,.52f),oak);
                }
            }
            solid.Scenery("Slipway • shelter and winch",root,finish,true);
            fittings.Scenery("Hand-cut pan tiles, wound hemp and dock lanterns",root,finish);
        }

        // Moored coasters. Fixed physical hull and deck, with cloth tension
        // running from the outer corners up to the two yards.
        void Merchant(int index,float scale)
        {
            var hull=Work(FinishID.Oak);
            var rig=Work(FinishID.Oak);
            var band=index%2==0?sea:C(0x973e2b);
            Vector3 Gun(float u,float side,float v)
            {
                float bow=Pow(u,5),stern=Pow(1-u,6);
                float width=2.21f*(.987f-.969f*Pow(u,3.4f)-.36f*stern+.12f*Sin(PI*u));
                width*=.052f+.948f*Sin(v*PI*.565f);
                return V(side*width,Lerp(-1.78f,1.61f+.93f*stern+.76f*bow,v),16*u-8+(.87f*bow-.54f*stern)*v);
            }
            const int n=27;
            for(int i=0;i<n;i++){
                float a=i/(float)n,b=(i+1f)/n;
                hull.Face(Gun(a,-1,1),Gun(b,-1,1),Gun(b,1,1),Gun(a,1,1),C(0xd09a64));
                hull.Face(Gun(a,-1,0),Gun(a,1,0),Gun(b,1,0),Gun(b,-1,0),pitch);
                foreach(int s in sides){
                    for(int j=0;j<12;j++){
                        float low=j/12f,high=(j+1f)/12;
                        var c=j<5?C(0x643124):j<7?pitch:j==7 || j==11?chalk:j==10?band:oak;
                        var p=Gun(a,s,low);var q=Gun(a,s,high);
                        var r=Gun(b,s,high);var t=Gun(b,s,low);
                        if(s>0)hull.Face(p,q,r,t,c);
                        else hull.Face(t,r,q,p,c);
                    }
                    var post=Gun(a,s,1);
                    rig.Pole(post,Gun(b,s,1),.053f,.053f,pitch,6);
                    rig.Pole(post+Y(.55f),Gun(b,s,1)+Y(.55f),.042f,.042f,oak,6);
                    if(i%2==0)rig.Pole(post,post+Y(.56f),.043f,.042f,oak,5);
                    if(i>=3 && i<=19 && i%3==0){
                        rig.surface=FinishID.Brass;
                        var port=Gun(a,s,.796f);
                        rig.Pole(port,port+V(s*.075f,0,0),.166f,.154f,brass,12);
                        rig.Pole(port+V(s*.075f,0,0),port+V(s*.084f,0,0),.12f,.12f,pitch,12);
                        rig.surface=FinishID.Oak;
                    }
                }
            }
            for(int j=0;j<12;j++){
                float a=j/12f,b=(j+1f)/12;
                hull.Face(Gun(0,1,a),Gun(0,-1,a),Gun(0,-1,b),Gun(0,1,b),oak);
                hull.Face(Gun(1,-1,a),Gun(1,1,a),Gun(1,1,b),Gun(1,-1,b),oak);
            }
            hull.Box(V(0,2.23f,-5),V(2.68f,1.29f,3.54f),oak);
            hull.Box(V(0,2.943f,-5),V(2.92f,.161f,3.85f),pitch);
            for(int j=-2;j<=2;j++)rig.Box(V(j*.5f,2.56f,-6.82f),V(.4f,.42f,.134f),patina);
            var bowsprit=V(0,4.1f,11.74f);
            hull.Pole(V(0,1.68f,5.55f),bowsprit,.146f,.071f,oak,8);
            for(int j=0;j<2;j++){
                float ht=j==0?15.55f:12.67f;
                float z=j==0?-1.95f:4.14f;
                var top=V(0,ht,z);
                hull.Pole(V(0,1.61f,z),top,.16f,.066f,oak,10);
                rig.Pole(top,top+Y(.475f),.056f,.067f,brass,7);
                rig.surface=FinishID.Linen;
                LineAt(rig,top,j==0?V(0,2.8f,-8.37f):bowsprit,.23f,.024f,pitch);
                foreach(int s in sides){
                    var cleat=Gun(j==0?.38f:.7f,s,1);
                    LineAt(rig,top,cleat,.26f,.031f,rope);
                    LineAt(rig,top,cleat-Vector3.forward*1.08f,.26f,.019f,rope);
                }
                for(int row=0;row<2;row++){
                    float span=(row==0?2.61f:3.75f)*(1-.148f*j);
                    float drop=(ht-4.02f)*.462f;
                    var mid=top-Y(.72f+row*(drop+.24f));
                    var arm=Yaw(-22+6*index)*Vector3.right;
                    var billow=Vector3.Cross(arm,Vector3.up);
                    rig.surface=FinishID.Oak;
                    rig.Pole(mid-arm*(span+.27f),mid+arm*(span+.27f),.073f,.073f,oak,7);
                    rig.surface=FinishID.Linen;
                    Vector3 Sheet(float u,float v)=>mid+arm*span*(u*2-1)*(1+.09f*v)
                        -Y(drop*v-.39f*v*Sin(u*PI))+billow*(.93f*Sin(v*PI)+.26f*Sin(u*PI)*v);
                    for(int y=0;y<=10;y++)for(int x=0;x<=18;x++){
                        float u=x/18f,v=y*.1f;
                        var nrm=(billow+Y(.62f*Cos(v*PI))).normalized;
                        var dye=y==10?band:Color.Lerp(chalk,C(0xd6bd88),x%3==0?.38f:.06f);
                        int k=rig.Point(Sheet(u,v),nrm,dye,.49f*v*Sin(u*PI));
                        if(x*y>0)rig.Quad(k-20,k-19,k,k-1);
                    }
                    foreach(int s in sides){
                        var end=mid+arm*(s*span);
                        LineAt(rig,top,end,.11f,.019f,rope);
                        LineAt(rig,Sheet(s>0?1:0,1),Gun(.46f+.23f*j,s,1),.21f,.016f,rope);
                    }
                }
                var flag=top+Y(.31f);
                rig.Face(flag,flag+V(-.3f,0,-2.4f),flag+V(-.3f,-.29f,-2.4f),flag-Y(.64f),band);
            }
            rig.surface=FinishID.Linen;
            LineAt(rig,V(0,2.04f,8.61f),V(0,-45,13),.97f,.044f,pitch);
            var m=hull.Scenery("Grain coaster • tide line",root,finish,true);
            rig.Scenery("Standing rig and reef bands",m,finish);
            m.localScale=Vector3.one*scale;
            m.SetPositionAndRotation(berth[index],Yaw(bearings[index]));
        }

        // Dress the inhabited shell, rather than building a second facade.
        // Dimensions and scallops follow BayRealms.Pearl.ConchHouse. Leave the
        // two axial gates, side lights, well and all three currents untouched.
        void Pilot()
        {
            var m=Work(FinishID.Porcelain);
            var plant=Work(FinishID.Leaf);
            var pearl=C(0xffeddf);var lip=C(0xd98c82);
            foreach(bool home in new[]{true,false}){
                var p=V(-490,-38,home?196:256);
                float r=home?7.5f:7.6f;
                float h=home?29:20;
                float sill=home?12:3.2f;
                float top=home?20.6f:12.9f;
                float eave=home?25.4f:16.88f;
                Vector3 Edge(int i,int layer){
                    float a=i*PI/12;
                    float k=layer==0?.89f:layer==1?.62f:.35f;
                    return p+Ring(a)*(r*(k+(i%2==0?.047f:-.047f)))+Y(
                        (layer==0?eave:layer==1?h*.94f:h)+Sin(a*3)*(1+layer)*.17f);
                }
                for(int j=0;j<24;j++){
                    for(int k=0;k<2;k++){
                        var a=Edge(j,k);var b=Edge(j+1,k);
                        var c=Edge(j,k+1);var d=Edge(j+1,k+1);
                        Vector3 RibAt(float u,float v){
                            var pos=Vector3.Lerp(Vector3.Lerp(a,b,u),Vector3.Lerp(d,c,u),v);
                            var dir=(Ring((j+u)*PI/12)+Y(k==1?1.3f:.74f)).normalized;
                            return pos+dir*(.027f+.066f*Sin(PI*u));
                        }
                        m.surface=FinishID.Porcelain;
                        for(int i=0;i<5;i++){
                            float u=i*.2f,v=u+.2f;
                            m.Face(RibAt(u,0),RibAt(v,0),RibAt(v,1),RibAt(u,1),
                                Color.Lerp(pearl,j%3==0?lip:C(0x9de5cb),.33f+.27f*Cos(u*PI*2)));
                        }
                        m.surface=FinishID.Brass;
                        m.Pole(a,d,.067f,.052f,j%2==0?brass:patina,6);
                        m.Pole(a,b,.055f,.075f,patina,6);
                    }
                    var tooth=Edge(j,2);
                    m.Pole(tooth,Edge(j+1,2),.086f,.083f,brass,7);
                }
                // Scallops and fluted nacre along the inhabited faces. Profile
                // follows the real wall creases and never spans an aperture.
                for(int j=0;j<24;j++){
                    bool gate=(j+2)%12<4,window=(j+1)%12==6 || (j+1)%12==7;
                    Vector3 Shell(int n,float u){
                        float rr=Lerp(1,1.03f,u)+(n%2==0?.047f:-.047f);
                        return p+Ring(n*PI/12)*r*rr+Y(Lerp(sill,top,u));
                    }
                    if(gate || window)continue;
                    foreach(int side in sides){
                        Vector3 Glaze(float u,float v){
                            var n=Ring((j+u)*PI/12);
                            return Vector3.Lerp(Shell(j,v),Shell(j+1,v),u)+n*(side==1?.041f:-.472f);
                        }
                        m.surface=FinishID.Porcelain;
                        for(int row=0;row<9;row++){
                            float rise=row/9f,limit=(row+.976f)/9;
                            for(int l=0;l<3;l++){
                                float a=l/3f,b=(l+.969f)/3;
                                var tone=side==1?C(0x72adb1):C(0x285b7e);
                                var sheen=Color.Lerp(tone,pearl,.13f+.093f*Cos(row*3+j*3+l));
                                m.Face(Glaze(a,rise),Glaze(b,rise),Glaze(b,limit),Glaze(a,limit),sheen);
                            }
                        }
                        m.surface=FinishID.Brass;
                        var start=Glaze(.05f,0);
                        m.Pole(start,Glaze(.05f,1),.053f,.061f,patina,6);
                        for(int k=0;k<10;k++){
                            float u=k*.1f;
                            var a=Glaze(u,.803f+.089f*Cos(PI*2*u));
                            var b=Glaze(u+.1f,.803f+.089f*Cos(PI*2*(u+.1f)));
                            m.Pole(a,b,.034f,.027f,brass,5);
                        }
                    }
                }
                foreach(int s in sides){
                    // Folded pilot's diagrams are fixed to the counter under
                    // the clerestory with brass needles and specimen weights.
                    var chart=p+V(s*(r-1.65f),sill+2.381f,0);
                    m.surface=FinishID.Paper;
                    m.Box(chart,V(.664f,.032f,3.71f),chalk);
                    for(int j=-6;j<=6;j++){
                        var dot=chart+V(.188f*Cos(j*1.12f),.026f,j*.264f);
                        m.Pole(dot,dot+Y(.056f),.054f,.041f,j%3==0?rose:patina,8);
                        if(j<6)m.Pole(dot,chart+V(.188f*Cos((j+1)*1.12f),.026f,(j+1)*.264f),.015f,.015f,sea,5);
                    }
                    m.surface=FinishID.Brass;
                    var armillary=chart+V(-s*.187f,1.63f,-2.59f);
                    m.Pole(armillary-Y(1.65f),armillary-Y(.64f),.124f,.038f,patina,8);
                    RingAt(m,armillary,Vector3.forward,Vector3.up,.711f,.042f,brass,31);
                    RingAt(m,armillary,Vector3.forward,V(.6f,.8f,0),.59f,.034f,patina,25);
                    RingAt(m,armillary,Vector3.up,V(.8f,0,.6f),.486f,.031f,brass,24);
                    m.Pole(armillary-Y(.727f),armillary+Y(.72f),.024f,.024f,patina,5);
                    m.surface=FinishID.Porcelain;
                    m.Oval(armillary,V(.202f,.202f,.202f),pearl,12,8);
                    for(int k=-1;k<=1;k+=2){
                        var side=p+V(s*r*.56f,sill,k*r*.89f);
                        // Grown branches of coral around each mooring eye.
                        m.Pole(side-Y(.096f),side+Y(.26f),.49f,.294f,sea,10);
                        m.Pole(side,side+V(-s*.46f,-.03f,-k*.61f),.221f,.12f,patina,9);
                        for(int l=0;l<8;l++){
                            var tip=side+Ring(l*2.41f)*R(.21f,.57f)+Y(R(.53f,1.56f));
                            var branch=Vector3.Lerp(side,tip,.64f);
                            var arm=branch+Ring(l*2.41f+1.82f)*.24f+Y(.147f);
                            m.Pole(side,branch,.105f,.073f,lip,6);
                            m.Pole(branch,tip,.079f,.02f,lip,6,pearl);
                            m.Pole(branch,arm,.049f,.023f,lip,6);
                            m.Oval(arm,V(.066f,.072f,.066f),pearl,6,4);
                        }
                        var beam=side+Y(top-sill);
                        LineAt(m,beam-V(s*.34f,.18f,k*.46f),beam,.082f,.055f,patina);
                        for(int i=0;i<5;i++){
                            var bell=beam+V(s*.133f*i,-.54f-i*.284f,-k*.097f*i);
                            m.Pole(beam,bell,.019f,.014f,brass,5);
                            m.Oval(bell,V(.087f,.163f,.087f),i%2==0?pearl:lip,7,5);
                        }
                    }
                }
            }
            m.Scenery("Pilot's house and repair room • fluted mother of pearl",root,finish,false,false);

            for(int i=0;i<116;i++){
                float x=-490+(i%2==0?-1:1)*R(8.86f,18.62f);
                float z=R(155,276);
                if(x> -482 && Abs(z-232)<12)continue;
                float h=R(.56f,5.61f);
                var p=Bed(x,z)-Y(.19f);
                for(int l=0;l<7;l++){
                    var outwards=Ring(l*2.4f);
                    var right=Vector3.Cross(Vector3.up,outwards);
                    float lift=h*R(.42f,1.05f);
                    var dye=Color.Lerp(C(0x174066),C(0x5dc887),R());
                    for(int j=0;j<=8;j++){
                        float u=j*.125f;
                        var pt=p+outwards*(u*u*.96f+.12f*Sin(9*u)) +Y(lift*u)+Vector3.right*u*.59f;
                        var d=right*(.051f+.095f*Sin(PI*u)-.028f*u);
                        var col=Color.Lerp(dye,C(0xdbc074),u*u*.57f);
                        int id=plant.Point(pt-d,outwards,col,u*.94f);
                        plant.Point(pt+d,outwards,col,u*.91f);
                        if(j>0)plant.Quad(id-2,id-1,id+1,id);
                    }
                }
            }
            close[2]=plant.Scenery("Oarweed • clear channel",root,finish,false,false);
        }

        // One passing silhouette, with a long trailing pennant of a tail.
        // Kept at environmental scale only. No character, body or encounter.
        Transform Updraft()
        {
            var shadow=Work(FinishID.Leather);
            var hue=C(0x283849);
            var prev=V(0,0,3.56f);
            for(int i=1;i<=33;i++){
                float u=i/33f;
                var p=V(Max(u-.34f,0)*2.46f*Sin(u*9.82f),.37f*Cos(u*8.31f),3.56f-13.62f*u);
                float width=.016f+.33f*Exp(-83*(u-.246f)*(u-.246f))+.122f*(1-u);
                shadow.Pole(prev,p,width*1.09f,width,hue,6);
                prev=p;
            }
            var kite=shadow.Scenery("Updraft • trailing silhouette",root,finish);
            foreach(int s in sides){
                var shape=Work(FinishID.Leather);
                // Stretched span with scalloped trailing edge.
                for(int j=0;j<=48;j++){
                    float u=j/48f;
                    var front=V(s*(.072f+9.4f*u),Sin(PI*u)*1.21f,1.04f+Sin(PI*u)*1.58f-2.31f*Pow(u,4));
                    var back=front-V(0,.56f*Sin(PI*u),(.036f+1-u*u)*(3.06f+.84f*Sin(PI*u)-.54f*Abs(Sin(u*6*PI))));
                    int k=shape.Point(front,Vector3.up,hue);
                    shape.Point(back,Vector3.up,hue*1.26f);
                    if(j>0)shape.Quad(k-2,k,k+1,k-1);
                }
                wings[(s+1)/2]=shape.Scenery("Windward arc",kite,finish);
            }
            return kite;
        }

        Camera view;
        static void Visible(Transform item,bool active)
        {
            if(item.gameObject.activeSelf!=active)item.gameObject.SetActive(active);
        }
        public void Tick(float time)
        {
            if(!view)view=Camera.main;
            if(!view)return;
            var eye=view.transform.position;
            float dist=(eye-V(-570,1,442)).sqrMagnitude;
            Visible(close[0],dist<246*246);
            Visible(close[1],dist<102*102);
            Visible(close[2],(eye-V(-490,-24,215)).sqrMagnitude<158*158);
            float t=time*.094f;
            var p=V(-570+65*Sin(t),43+3.46f*Cos(3*t),445+48*Cos(t));
            float range=(eye-p).sqrMagnitude;
            Visible(glider,range>34*34 && range<650*650);
            if(!glider.gameObject.activeSelf)return;
            var way=V(65*Cos(t),-10.38f*Sin(3*t),-48*Sin(t));
            glider.SetPositionAndRotation(p,Quaternion.LookRotation(way)*Quaternion.Euler(0,0,21*Sin(2*t)));
            float lift=8+2.75f*Cos(time*.74f)+21*Pow(.5f+.5f*Cos(3*t),6)*Sin(1.86f*time);
            wings[0].localRotation=Quaternion.Euler(0,0,-lift);
            wings[1].localRotation=Quaternion.Euler(0,0,lift);
        }
    }
}
