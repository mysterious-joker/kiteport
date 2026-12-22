using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // This rectangular footprint is also masked in the lagoon, sky and
    // underwater lighting passes. The basin outside the complex still floods.
    public static bool DryVault(Vector3 p)=>Abs(p.x-620)<70 && p.z>493 && p.z<660 && p.y<16;
    public static Vector3 Regrade(Vector3 p)
    {
        // The 0.7 safe point is a foot position, never an airborne camera.
        // Preserve both levels of the lake and clamp old pyramid positions
        // to the new processional path, outside the lock and sarcophagus.
        if(p.x>=390 && p.x<=586 && p.z>=1380 && p.z<=1525)
            return p-Vector3.right*240;
        if(p.x>774 && p.x<900 && p.z>1410 && p.z<1510)
            return p+V(368,48,0);
        if(p.z>=1280 && p.z<1620 && p.x>100 && p.x<1330)
            p.y=Height(p.x,p.z)+.19f;
        if(DryVault(p) && p.z>=499 && p.z<=612 && Abs(p.x-620)<19)
        {
            p.z=Min(p.z,585);
            p.x=620;
            p.y=7.23f-.4f*Clamp(p.z-506,0,55);
        }
        return p;
    }
    public static float AlpineTurn(float x)=>1260+14*Sin((x-753)*.022f)+137*Line(x,987,1186)
        +35*Range(x,896,974,72); // Clear the road cut at (935, 1220), including its 34 m grading skirt.
    public static float SnowLine(float x)=>1453+20*Sin((1170-x)*.022f)*Line(x,359,470)*Line(1170-x,1,79)+
        40*Line(x,374,535)*Line(1130-x,0,240);
    internal static float MeltLine(float x){
        float d=x-321;
        return 1398.4f-.196f*d+1.241f*Sin(d*.19f)-.77f*Sin(d*.39f);
    }
    static float WinterGrade(float x,float z,float h)
    {
        if(z<1150 || z>1690 || x<40 || x>1420)return h;
        float rock=PerlinNoise(.013f*x,.019f*z);
        float shoulder=Line(z,1316,1362)*Range(x,346,1170,74);
        // A granite divide separates the inhabited valley from the high
        // crossing. Two independent trails cut through its rough flanks.
        h+=shoulder*(39+74*rock)*Line(1610-z,0,53);
        h=Lerp(h,32+(86*Line(x,756,1135)),
            Range(z-AlpineTurn(x),-11,11,59)*Range(x,740,1188,28));
        // The sled follows the same surface that the player walks on.
        h=Lerp(h,32+86*Line(x,359,1139),
            Range(z-SnowLine(x),-13,13,56)*Range(x,342,1175,12));
        h=Lerp(h,118,Patch(x,z,1111,1281,1391,1525,82));
        h=Lerp(h,32,Patch(x,z,126,357,1366,1529,74));
        // Footpath from the valley to the south entrance of the lake.
        h=Lerp(h,32,Range(z-1352+Min(0,x-382)*(-.51f),-12,12,31)*Range(x,310,480,24));
        h=Lerp(h,32,Range(x,466,481,18)*Range(z,1268,1357,16));
        // A twisting brook follows the terrain mesh. At the existing bridge
        // the centre sample remains 1398.4 with flush shoes on both banks.
        if(x>292 && x<376 && z>1366 && z<1435){
            float mask=Range(x,303,359,10);
            float stream=Abs(z-MeltLine(x));
            float clearing=Max(Line(Abs(x-321),7,17),Line(Abs(z-1407),11,25));
            float drift=PerlinNoise(.108f*x,.096f*z);
            h+=mask*clearing*Line(stream,3,8)*Range(z,1382,1416,14)*(.66f+5.8f*drift*drift);
            h-=mask*1.073f*(1-Line(stream,1,4.59f));
        }
        float basin=Patch(x,z,254,316,1446,1494,23);
        float vent=Patch(x,z,220,255,1464,1476,24);
        return Lerp(h,22,Max(basin,vent));
    }
    public static void AppendWinterRoofs(System.Collections.Generic.List<Bounds> list)
    {
        list.Add(new Bounds(V(286,26,1480),V(114,12,70)));
        list.Add(new Bounds(V(229,26,1470),V(24,12,19)));
        list.Add(new Bounds(V(173,37,1470),V(25,11,16)));
        list.Add(new Bounds(V(1191,120,1450),V(9,5,6)));
        list.Add(new Bounds(V(321,34,1410),V(10,5,8)));
    }
    public static void WinterPines(BayMesh pines,Vector3 p,float h)
        =>Needles(pines,p,h,C(0x205372),true,6);
}

sealed partial class WinterVista
{
    static readonly Color frost=C(0xd9faff),snow=C(0xf9faff),blue=C(0x469ace),glass=C(0x8eefff),
        steel=C(0x163257),gold=C(0xe8ae5d),lamp=C(0xffce72),wood=C(0x682d29),rust=C(0xb5512b),
        crimson=C(0x962749),green=C(0x19776f);
    static readonly int[] sides={-1,1};
    static readonly Vector3 up=Vector3.up;
    public static readonly Vector3 Horn=V(1191,118,1450),Chart=V(286,22,1465),Sled=V(1170,118,1453),
        Spring=V(172,32,1470),Snare=V(201,32,1410),Refuge=V(321,32,1410),Market=V(642,32,1115),
        Lookout=V(1233,118,1426);
    public static Vector3 Vane(int i)=>Horn+V(i==0?-9:9,0,7);
    readonly Transform root;
    readonly Material paint,light,ice;
    public readonly Transform[] vanes=new Transform[2],tones=new Transform[13];
    public Transform powder,sled,wheel,deer,rope,treads,steam;
    public readonly Transform[] legs=new Transform[4];
    public readonly GameObject[] details=new GameObject[4];
    BayMesh m=new(),lit=new(),clear=new();
    static Vector3 Disc(float a)=>V(Sin(a),Cos(a),0);
    void Stop(Vector3 p,Vector3 size,Quaternion rot=default,bool floor=false)
    {
        BayIsland.Block(root,p,size,rot);
        if(floor)root.GetChild(root.childCount-1).gameObject.layer=3;
    }
    void Flush(string label,bool solid=false)
    {
        m.Finish(label,root,paint,solid);
        m=new();
    }
    void Details(int i,string label)
    {
        var t=m.Finish(label,root,i==1?paint:winterCraft);
        lit.Finish("Illuminated inlay",t,light,false,false);
        details[i]=t.gameObject;m=new();lit=new();
    }
    static Vector3 Ground(float x,float z)=>V(x,BayIsland.Height(x,z),z);
    public WinterVista(Transform parent,Material body,Material glow)
    {
        root=parent;paint=body;light=glow;
        ice=new Material(Resources.Load<Shader>("HollowIce"));
        winterCraft=new Material(Resources.Load<Shader>("Aurelia")){name="Winterglass • fir, frost and old bronze"};
        Arch();
        clear.Finish("Bellflower • hollow stems",root,ice,false,false);clear=new();
        Flush("Bellflower • wind-carved vault",true);
        Lake();
        Passage();
        Camp();
        AlpineLanterns();
        Details(0,"Listening expedition");
        Observatory();
        Herd();
        FirstStars();
        Details(1,"The lent sky");
        AlpineGrove();
        MarketDay();
        ProcessionalWay();
        Details(2,"Sugar glass");
        Ribbon();
        Survey();
        // Small, separately animated props use the same 580 m camera
        // cutoff as woodland details. All ground and walls stay resident.
        void Local(Transform t)
        {
            t.gameObject.layer=6;
            foreach(Transform child in t)Local(child);
        }
        foreach(var t in vanes)Local(t);
        foreach(var t in tones)Local(t);
        foreach(var t in signal)Local(t);
        Local(deer);Local(rope);Local(wheel);Local(mugs);Local(steam);
        Local(sled);Local(treads);Local(powder);
    }
    void AlpineGrove()
    {
        // Keep the old crossing between the icefall and the western
        // towers open. On the run, the groves alternate at the bends.
        Vector3[] clusters={V(335,0,1410),V(305,0,1407),V(263,0,1401),V(247,0,1519),
            V(219,0,1436),V(155,0,1434),V(196,0,1389),V(182,0,1396),V(351,0,1499),
            V(425,0,1455),V(480,0,1456),V(559,0,1424),V(645,0,1441),
            V(689,0,1429),V(738,0,1441),V(790,0,1420),V(806,0,1429),V(1179,0,1414)};
        int j=0;
        foreach(var centre in clusters)
        {
            for(int i=0;i<4;i++)
            {
                float h=9+4*Sin(j*8.3f)+1.71f*i;
                var p=centre+Ring(i*2.34f+j*.71f)*(2.91f*i);
                p=Ground(p.x,p.z);
                if(p.x>=345 && p.x<=1176 && Abs(p.z-BayIsland.SnowLine(p.x))<11)continue;
                if(Abs(p.x-286)<58 && p.z>1417 && p.z<1518 || Abs(p.x-321)<7 && Abs(p.z-1410)<8)continue;
                if(Abs(p.x-321)<31&&Abs(p.z-1405)<28)continue;
                Cedar(p,h,i+j,37*j+141*i);
                j++;
            }
        }
    }
    void Ribbon()
    {
        // A second north-facing lookout. The old aurora spans the town
        // to the south and is hidden behind the glacial arch from here.
        var curtain=new BayMesh();
        for(int j=0;j<2;j++)
        for(int i=0;i<=127;i++)
        {
            float t=i/127f;
            var basePos=V(748+702*t,234+24*Sin(t*8.43f+j)+32*j,1572+42*Cos(t*13.2f+1.3f*j));
            float strength=Sin(t*PI)*(.36f+.25f*Cos(i*6.4f)+.19f*Sin(i*2.5f));
            float w=83+13*Sin(t*56);
            var tint=j==0?C(0x49ffcc):C(0x74a3ff);
            int k=curtain.Point(basePos,Vector3.back,tint);
            curtain.Point(basePos+up*6,Vector3.back,tint,strength);
            curtain.Point(basePos+V(4,w*.45f,0),Vector3.back,C(0x7db0f3),.43f*strength);
            curtain.Point(basePos+V(15,w,0),Vector3.back,C(0xd48bff));
            if(i>0)for(int m=0;m<3;m++)curtain.Quad(k+m-4,k+m,k+m+1,k+m-3);
        }
        curtain.Finish("Kingfisher curtain",root,new Material(Resources.Load<Shader>("Aurora")),false,false);
    }
    void Arch()
    {
        // A bent section through the pressure ridges. Ring after ring follows
        // a single sweep, with the inner edge polished by the prevailing wind.
        Vector3 p=Horn+V(0,0,31);
        const int N=24;
        for(int j=0;j<=56;j++)
        {
            float a=PI*(j/56f-.5f);
            Vector3 middle=p+V(48*Sin(a),83*Cos(a)-10,3*Sin(a*4));
            Vector3 rad=V(83*Sin(a),48*Cos(a),0).normalized;
            for(int i=0;i<=N;i++)
            {
                float b=i*2*PI/N;
                float r=14+1.55f*Sin(13*a+5*b)+3.5f*Cos(9*a+b)+2*Sin(2*a+7*b);
                var norm=rad*Cos(b)+Vector3.forward*Sin(b);
                Color c=Color.Lerp(C(0x134689),Color.Lerp(blue,frost,.5f+.5f*Sin(b*6+3*a)),.49f+.47f*Cos(b));
                int k=m.Point(middle+norm*r,norm,Color.Lerp(c,snow,Clamp01((norm.y-.57f)*4)));
                if(j*i!=0)m.Quad(k-N-2,k-N-1,k,k-1);
            }
        }
        // Complete every connected ring before appending the independent
        // flowers. Otherwise the next course joins a clapper to the stone.
        for(int j=9;j<=47;j+=4)
        {
            float a=PI*(j/56f-.5f);
            Vector3 middle=p+V(48*Sin(a),83*Cos(a)-10,3*Sin(a*4));
            Vector3 rad=V(83*Sin(a),48*Cos(a),0).normalized;
            var start=middle-rad*6-Vector3.forward*4;
            Flower(start,-rad*19+V(-2*Sin(j),-6+4*Cos(j),-8),3.2f+1.74f*Sin(j*7));
        }
        foreach(int s in sides)
        {
            for(int i=0;i<16;i++)
            {
                var foot=p+V(s*(38+3.15f*i),-9,-15*Sin(i*.42f)+i);
                var tip=foot+V(s*11,31+16*Cos(i*2.36f)+28*Sin(i*.21f),5);
                m.Pole(foot,tip,8,1.25f,blue,6,frost);
                m.Oval(tip,V(2.1f,1.12f,2),snow,7,4,.21f);
            }
            for(int j=0;j<9;j++)
            {
                var foot=p+V(s*(17+2*j),-1,-11-(s<0?4:17)*Sin(j*.45f));
                var d=V(-s*(4+1.7f*Sin(j)),8+j,-2);
                Flower(foot,d,1.6f+.62f*Cos(j));
                Stop(foot+up*1.2f,V(.77f,2.5f,.72f));
            }
        }
    }
    void Flower(Vector3 stem,Vector3 d,float r)
    {
        Vector3 end=stem+d;
        clear.Pole(stem,end,r*.27f,r*.11f,glass,8,frost);
        m.Pole(stem,end,.052f*r,.024f*r,lamp,5,snow);
        var q=Quaternion.FromToRotation(up,d.normalized);
        // Hollow fluted calyx, recurved six-lobed lip and a free-hanging clapper.
        Vector3 Lip(float a,float t)
        {
            float f=.5f+.5f*Cos(6*a);
            float radius=.13f+.57f*Sin(t*PI*.83f)+(.36f+.41f*f)*Pow(t,5);
            return end+q*(up*(r*(1.55f*t+f*.39f*t*t))+Ring(a)*(radius*r));
        }
        for(int j=0;j<=7;j++)
        for(int i=0;i<=24;i++)
        {
            float a=PI*i/12,t=j/7f;
            var pos=Lip(a,t);
            int k=clear.Point(pos,q*Ring(a),Color.Lerp(C(0x32abff),frost,t));
            if(i>0&&j>0)clear.Quad(k-26,k-1,k,k-25);
            if(j==7 && i>0)m.Pole(pos,Lip(a-PI/12,t),.019f*r,.021f*r,frost,4);
            if(j>0 && i%4==0 && i<24)m.Pole(pos,Lip(a,t-1/7f),r*.014f,r*.012f,glass,4);
        }
        var heart=end+d.normalized*(1.86f*r);
        m.Pole(end,heart,r*.037f,r*.022f,lamp,6);
        m.Oval(heart,Vector3.one*(r*.13f),lamp,8,4);
    }

    void Lake()
    {
        // The seam facing south and the western meltwater channel are cut
        // out of both mesh and collision. Everything else is load bearing.
        void Floe(float l,float r,float b,float t)
        {
            clear.Face(V(l,32.06f,b),V(l,32.06f,t),V(r,32.06f,t),V(r,32.06f,b),glass);
            Stop(V((r+l)/2,31.81f,(b+t)/2),V(r-l,.5f,t-b),default,true);
        }
        Floe(228,280,1418,1521);Floe(292,344,1418,1521);Floe(280,292,1446,1521);
        Floe(190,228,1441,1464);Floe(190,228,1476,1501);
        var mat=new Material(ice);mat.SetFloat("_Lake",1);
        clear.Finish("Lake of Borrowed Stars",root,mat,false,false);clear=new();
        foreach(int s in sides)
        {
            // Let the fissure narrow between two exposed strata before it
            // opens under the shelf. The ramp remains twelve metres wide.
            for(int j=0;j<13;j++)
            {
                var lip=V(286+6.41f*s,32.09f,1420+j*2);
                var toe=lip-V(0,32.5f-BayIsland.Height(lip.x,lip.z),0);
                m.Pole(toe,lip,.74f+.3f*Cos(j),.64f,C(0x103454),6,j%2==0?glass:blue);
                Stop((lip+toe)*.5f,V(.95f,lip.y-toe.y,2.01f));
                var side=V(0,0,2.03f);
                m.Face(lip,lip+side,toe+side-up*1.4f,toe,C(0x11537d));
            }
            for(int j=0;j<=6;j++)
            {
                var a=V(286+s*6.34f,32.06f,1421+4*j);
                var b=a+V(0,-2-4*Sin(2.2f*j),0);
                m.Pole(a,b,.49f,.027f,frost,6,blue);
                m.Oval(a,V(.68f,.42f,2.64f),frost,7,4,.21f);
                var vent=V(195+j*5,32.05f,1470+s*6);
                m.Oval(vent,V(3.29f,.81f,.94f),snow,7,5,.26f);
            }
        }
        for(int i=0;i<74;i++)
        {
            var p=V(286,32.03f,1468)+Vector3.Scale(Ring(i*.085f),V(55,0,48));
            if((p-V(246,32,1496)).sqrMagnitude<117 || Abs(p.x-286)<8||p.x<272&&Abs(p.z-1470)<11)continue;
            m.Oval(p,V(3.5f,.56f+.51f*Sin(i*3.8f),3.3f),frost,9,4,.28f);
        }
        Flush("The hoarfrost shelf");
    }
}
