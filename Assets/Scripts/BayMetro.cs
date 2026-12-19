using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // Port Meridian. All avenues share the same datum, including the three
    // highway mouths. Blocks finish independently for frustum culling.
    const float MetroGrade = 5.035f;
    static readonly Color MStone = C(0xe9dfcb), MGlass = C(0x264564), MSteel = C(0x29405a);
    static readonly Color MGold = C(0xf9ba61), MFrost = C(0xcaf5ff);
    static readonly int[] MNeon = { 0x46f5ff,0xff488b,0xffbd55,0x9d88ff,0x65ffbc };
    static readonly int[] MFacade = { 0x4785a3,0x385981,0x328f97,0x836995,0x304f68,0x558baa };
    static readonly int[] MHome = { 0xd89172,0xeeb866,0xe5d2b8,0x86bbb5,0xada0a0 };
    readonly System.Random metroRandom = new(91103);
    float MR(float a,float b) => Lerp(a,b,(float)metroRandom.NextDouble());
    Material metroLights, signalMaterial, metroGlass, wetRoad;
    readonly List<Renderer> neonReflections=new();
    Transform metroTrain, metroWheel;
    Camera metroEye;
    readonly List<(Transform obj, Vector3 origin, float phase, float direction)> metroWalkers = new();


    void Metro()
    {
        var coastal=Resources.Load<Shader>("Meridian");
        metroLights=new Material(coastal){name="Meridian • night windows"};
        wetRoad=new Material(Resources.Load<Shader>("MeridianReflection")){name="Meridian • wet asphalt"};
        signalMaterial=new Material(coastal){name="Meridian • vehicle lights"};
        signalMaterial.SetFloat("_Kind",1);
        metroGlass=new Material(coastal){name="Meridian • sun glass"};
        metroGlass.SetFloat("_Kind",2);
        // Continuous asphalt along east-west streets. Clip the perpendicular
        // asphalt to each junction's edge so intersecting streets cannot flicker.
        metroEye=Camera.main;
        var roads = new BayMesh();
        for(int j=0;j<=8;j++)
        {
            float z=-1100+j*135;
            // The old 980 m triangles exceeded the physics cooking limit.
            // Reuse the exact edge indices across each of seven junctions.
            for(int span=0;span<=7;span++)
            {
                float from=-1660+140*span;
                int a=roads.Point(V(from,MetroGrade,z+11),Vector3.up,C(0x394551));
                roads.Point(V(from,MetroGrade,z-11),Vector3.up,C(0x394551));
                if(span>0)roads.Quad(a-2,a,a+1,a-1);
            }
            for(int i=0;i<=6;i++)
            {
                float x=-1580+i*140;
                if(j==0 || j==8)
                    MStrip(roads,V(x,MetroGrade,j==0 ? -1115.5f : -4.5f),Vector3.forward,9,22,C(0x394551));
                if(i<6) MLanes(roads,V(x+70,MetroGrade,z),Vector3.right,118);
                if(j<8)
                {
                    Vector3 p=V(x,MetroGrade,z+67.5f);
                    MStrip(roads,p,Vector3.forward,113,22,C(0x394551));
                    MLanes(roads,p,Vector3.forward,113);
                }
            }
        }
        // The terrain is graded below road level at highway junctions.
        // Use the asphalt as the driving and walking surface there too.
        roads.Finish("Meridian • six boulevards",root,paint,true,false).gameObject.layer=TerrainLayer;
        var park=new BayMesh();
        for(int j=0;j<8;j++)
        {
            Vector3 p=V(-704,5,-1032.5f+135*j);
            park.Box(p,V(49,.24f,113),MStone);
            MStrip(park,p+V(0,.14f,0),Vector3.forward,92,32,C(0x75ad79));
            for(int k=-2;k<=2;k++)
            {
                MTree(park,p+V(-11,0,k*18),j%2==0);
                MTree(park,p+V(11,0,k*18),j%2!=0);
            }
            MStrip(park,p+V(0,.16f,0),Vector3.forward,109,6,C(0xeeae86));
        }
        park.Finish("Atelier garden walk",root,paint,true);
        for(int j=0;j<8;j++)
        for(int i=0;i<6;i++)
            MBlock(i,j,V(-1510+140*i,5,-1032.5f+135*j));
        MWaterfront();
        Bayfront();
        MTraffic();
    }

    static void MStrip(BayMesh mesh,Vector3 center,Vector3 along,float length,float width,Color color)
    {
        Vector3 a=along*length*.5f,b=Vector3.Cross(Vector3.up,along)*width*.5f;
        mesh.Face(center-a-b,center+a-b,center+a+b,center-a+b,color);
    }

    static void MLanes(BayMesh roads,Vector3 p,Vector3 along,float length)
    {
        Vector3 v=Vector3.Cross(Vector3.up,along);
        p.y+=.018f;
        Color white=C(0xe0e5dc);
        foreach(int side in new[]{-1,1})
        {
            MStrip(roads,p+v*(side*.19f),along,length-11,.17f,MGold);
            MStrip(roads,p+v*(side*10.1f),along,length,.22f,white);
            for(int k=-6;k<=6;k++)
                MStrip(roads,p+v*(side*5)+along*(k*7.8f),along,3.5f,.16f,white);
            Vector3 crossing=p+side*along*(length*.5f-2.5f);
            for(int k=-8;k<=8;k++) MStrip(roads,crossing+v*(k*1.13f),along,3.7f,.52f,white);
            MStrip(roads,crossing+side*(v*5-along*3.5f),along,.4f,9.7f,white);
            // The curb lane continues ahead. The median lane feeds left turns.
            var advance=side*along;
            var beside=side*v;
            var arrow=crossing+beside*7.55f-advance*13;
            MStrip(roads,arrow-advance*1.9f,advance,3.8f,.38f,white);
            foreach(int wing in new[]{-1,1})
            {
                var arm=advance*1.64f+beside*(.95f*wing);
                MStrip(roads,arrow-arm*.5f,arm.normalized,arm.magnitude,.38f,white);
            }
            arrow=crossing+beside*2.55f-advance*13;
            MStrip(roads,arrow-advance*1.9f,advance,3.8f,.38f,white);
            MStrip(roads,arrow-beside*.56f,beside,1.48f,.38f,white);
            foreach(int wing in new[]{-1,1})
            {
                var arm=beside*.9f+advance*(.82f*wing);
                MStrip(roads,arrow-beside*1.28f+arm*.5f,arm.normalized,arm.magnitude,.38f,white);
            }
        }
    }

    // Flat panels keep the entire skyline inexpensive even at street level.
    static void MPanel(BayMesh m, Vector3 p,Vector3 normal,float width,float height,Color color)
    {
        Vector3 x=Vector3.Cross(Vector3.up,normal)*(.5f*width),y=Vector3.up*(.5f*height);
        m.Face(p-x-y,p+x-y,p+x+y,p-x+y,color);
    }

    static void MBeam(BayMesh m,Vector3 a,Vector3 b,float w,Color color)
    {
        m.Box((a+b)*.5f,V(w,w,(b-a).magnitude),color,Quaternion.LookRotation(b-a,
            Abs((b-a).normalized.y)>.98f ? Vector3.forward : Vector3.up));
    }

    void MBlock(int i,int j,Vector3 center)
    {
        if(i==1 && j==1){SkyParking();return;}
        var m=new BayMesh();
        var lights=new BayMesh();
        var street=new BayMesh();
        bool plaza=i==2 && j==4;
        bool nightlife=(i==3 || i==4) && (j==3 || j==4);
        bool luxury=i>=3 && j==7;
        bool homes=j<=1 || (i==0 && j<6) || (i==5 && j<5);
        var pavement=C(0xb9bfc2);
        m.Box(center,V(118,.24f,113),pavement);
        for(int s=-1;s<=1;s+=2)
        {
            MStrip(m,center+V(s*58,.134f,0),Vector3.forward,113,.45f,MStone);
            MStrip(m,center+V(0,.135f,s*55.5f),Vector3.right,118,.45f,MStone);
            for(int k=-4;k<=4;k++)
            {
                MStrip(street,center+V(k*12,.13f,s*51),Vector3.forward,10,.08f,MSteel);
                MStrip(street,center+V(s*53,.13f,k*12),Vector3.right,11,.08f,MSteel);
            }
            for(int k=-1;k<=1;k++)
            {
                Vector3 p=center+V(55*s,0,40*k);
                MLamp(street,lights,p,Vector3.right*s);
                MLamp(street,lights,center+V(k*40,0,53*s),Vector3.forward*s);
                if(k!=0)
                {
                    var planter=p+V(0,0,-k*13);
                    if(homes && j!=3 && j!=4)MTree(street,planter,false);
                    else StreetPalm(street,planter,11+2*Sin(.45f*planter.x+planter.z));
                }
            }
            if(j==4 && s<0 || j==3 && s>0)
            {
                for(int k=-3;k<=3;k+=2)
                    StreetPalm(street,center+V(10*k,0,53*s),12+2*Cos(k+center.x));
            }
        }
        bool downtown=!plaza && !Quarter(i,j,center,m,street,lights);
        var glazing=downtown?new BayMesh():null;
        if(plaza)MBeacon(m,lights,center);
        if(downtown)for(int n=0;n<4;n++)
        {
            int sx=n%2*2-1,sz=n/2*2-1;
            Vector3 basePos=center+V(sx*25,0,sz*24);
            int style=metroRandom.Next(6);
            float district=Clamp01(1-Vector2.Distance(new Vector2(i,j),new Vector2(2.6f,4.3f))/4);
            float h=homes ? MR(22,52) : MR(40,87)+district*MR(22,143);
            if(i==4 && j==7 && n==2) h=112;
            Color accent=C(MNeon[(n+2*i+j)%5]);
            Color glass=C(MFacade[style]);
            Color trim=homes ? C(MHome[(j+i+n)%5]) : style%2==0 ? MStone : MSteel;
            var podium=V(44,10,46);
            bool concession=n==3 && (i==4 && j==7 || i==3 && j==3);
            if(concession)Arcade(i==4?0:1,basePos,trim,m,lights);
            else
            {
                m.Box(basePos+Vector3.up*5,podium,trim);
                Block(root,basePos+Vector3.up*5,podium);
            }
            m.Box(basePos+Vector3.up*9.75f,podium+V(.7f,-9.3f,.7f),MStone);
            MTower(m,lights,glazing,basePos+Vector3.up*10,h,style,glass,trim,accent,homes);
            Color sign=nightlife ? accent : luxury ? MGold : MFrost;
            if(!concession)MShop(street,lights,glazing,basePos,Vector3.forward*sz,23,sign,luxury,nightlife,homes,n+i+j);
            MShop(street,lights,glazing,basePos,Vector3.right*sx,22,sign,luxury,nightlife,homes,n+i+j+1);
            if(nightlife)
            {
                Vector3 face=Vector3.forward*sz;
                Vector3 board=basePos+face*23.1f+V(15*sx,14,0);
                m.Box(board,V(5,23,.85f),C(0x211c44));
                MPanel(lights,board+face*.48f,face,4.4f,22,accent);
                MPanel(street,board+face*.52f,face,3.8f,21.4f,C(0x271945));
                for(int a=-1;a<=1;a++)
                {
                    Vector3 p=board+face*.59f+Vector3.up*(a*5);
                    MBeam(lights,p+V(-1.4f,1,0),p+V(0,-1,0),.34f,accent);
                    MBeam(lights,p+V(1.4f,1,0),p+V(0,-1,0),.34f,accent);
                }
            }
        }
        string name=plaza ? "Beacon Plaza" : nightlife ? "Prism Row" : luxury ? "Atelier Mile" :
                    homes ? "Terrace Gardens" : "Meridian";
        m.Finish(name,root,paint,true);
        if(downtown)glazing.Finish(name+" • glazing",root,metroGlass,false,false);
        var lamps=lights.Finish(name+" • lamps",root,metroLights,false,false);
        if(j==3 || j==4 || i==0)
        {
            var mirror=new GameObject("Road reflections");
            mirror.transform.SetParent(lamps,false);
            mirror.AddComponent<MeshFilter>().sharedMesh=lamps.GetComponent<MeshFilter>().sharedMesh;
            var renderer=mirror.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=wetRoad;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            neonReflections.Add(renderer);
        }
        var detail=street.Finish(name+" • street",root,paint,true);
        // Street furniture recedes independently of the skyline.
        var group=detail.gameObject.AddComponent<LODGroup>();
        group.SetLODs(new[]{new LOD(.25f,new[]{detail.GetComponent<Renderer>()})});
        group.RecalculateBounds();
    }

    void MTower(BayMesh m,BayMesh lights,BayMesh glazing,Vector3 p,float height,int style,
                Color glass,Color trim,Color accent,bool homes)
    {
        float w=MR(30,41),d=MR(29,41);
        int steps=homes ? 1 : style==1 || style==4 ? 3 : style==3 ? 2 : 1;
        float y=0;
        for(int t=0;t<steps;t++)
        {
            float h=t==steps-1 ? height-y : height*(t==0 ? .54f : .29f);
            Vector3 c=p+V(0,y+h*.5f,0);
            var size=V(w,h,d);
            m.Box(c,size,glass*.61f);
            Block(root,c,size);
            int floors=Max(2,RoundToInt(h/4.6f));
            float pitch=h/floors;
            for(int j=0;j<4;j++)
            {
                Vector3 f=Ring(j*PI*.5f),right=Vector3.Cross(Vector3.up,f);
                float span=j%2==0 ? w : d;
                var face=c+f*((j%2==0 ? d : w)*.5f+.038f);
                int bays=homes ? 5 : 7;
                float bay=span/bays;
                for(int k=0;k<floors;k++)
                {
                    var row=face+Vector3.up*((k+.5f)*pitch-h*.5f);
                    float glint=.81f+.31f*(k+1)/floors+.09f*Sin(k*.8f+j);
                    MPanel(glazing,row,f,span-.25f,pitch*(homes ? .67f : .82f),glass*glint);
                    int count=metroRandom.Next(1,4);
                    int start=metroRandom.Next(bays);
                    for(int b=0;b<count;b++)
                    {
                        int col=(start+2*b)%bays;
                        Vector3 win=row+right*((col+.5f)*bay-span*.5f)+f*.04f;
                        Color tone=(b+k*3+j)%5==0 ? MFrost : C(0xffce8a);
                        MPanel(lights,win,f,bay-.55f,pitch*(homes ? .51f : .62f),tone*MR(.58f,.94f));
                    }
                    if(homes || style==2 && k%4==0)
                    {
                        Vector3 ledge=row+f*.34f-Vector3.up*(pitch*.4f);
                        Vector3 ledgeSize=j%2==0 ? V(span,.43f,1.55f) : V(1.55f,.43f,span);
                        m.Box(ledge,ledgeSize,trim);
                    }
                }
                for(int b=0;b<=bays;b++)
                {
                    Vector3 bar=face+right*(b*bay-span*.5f)+f*.105f;
                    bool edge=b==0 || b==bays;
                    MPanel(m,bar,f,edge ? .72f : .29f,h,trim);
                    if(edge && !homes && style%2==0)
                        MPanel(lights,bar+f*.043f,f,.24f,h,accent);
                }
                if(!homes && style==5)
                {
                    for(int k=0;k<4;k++)
                    {
                        Vector3 a=face+f*.44f+Vector3.up*(h*(k*.25f-.5f));
                        Vector3 x=right*(k%2==0 ? span*.48f : -span*.48f);
                        MBeam(m,a-x,a+x+Vector3.up*(h*.25f),.8f,MStone);
                    }
                }
            }
            y+=h;
            var roof=p+Vector3.up*y;
            m.Box(roof,V(w+.75f,.95f,d+.75f),trim);
            if(!homes) lights.Box(roof-Vector3.up*.87f,V(w+.24f,.45f,d+.24f),accent);
            w*=.78f;
            d*=.78f;
        }
        var top=p+Vector3.up*y;
        m.Box(top+V(0,1.6f,0),V(w*.61f,3,d*.48f),trim);
        if(!homes && style%3==0)
        {
            m.Pole(top,top+V(0,8,0),w*.42f,w*.29f,MSteel,8);
            m.Pole(top+V(0,8,0),top+V(0,31,0),1,.22f,MStone,6);
            lights.Box(top+V(0,31,0),Vector3.one*1.25f,C(0xff4250));
        }
        else if(!homes && style==2)
        {
            for(int s=-1;s<=1;s+=2)
                MBeam(m,top+V(-.55f*w,0,s*.5f*d),top+V(.55f*w,12,s*.5f*d),1.5f,MStone);
        }
    }

    static void MLamp(BayMesh m,BayMesh lights,Vector3 p,Vector3 outwards)
    {
        m.Box(p+Vector3.up*3.9f,V(.19f,7.8f,.19f),MSteel);
        var head=p+V(0,7.8f,0)+outwards*.94f;
        var size=V(.55f,.26f,.55f)+Vector3.Scale(outwards,outwards)*1.7f;
        m.Box(head,size,MSteel);
        lights.Box(head-Vector3.up*.16f,size*.87f,MFrost);
    }

    static void MTree(BayMesh m,Vector3 p,bool pink)
    {
        m.Box(p+Vector3.up*.34f,V(3,.6f,3),MStone);
        m.Pole(p,p+V(0,4,0),.29f,.19f,C(0x724732),5);
        var leaves=C(pink?0xff8eaa:0x309b6b);
        var crown=p+V(.31f*Sin(p.x),4.46f,0);
        for(int k=0;k<7;k++)
        {
            var tuft=crown+Ring(k*2.4f+p.x)*(k==6?.19f:1.42f)+V(0,k*.28f,0);
            m.Pole(p+V(0,2.1f,0),tuft,.151f,.053f,C(0x654537),5);
            m.Oval(tuft,V(1.7f,1.31f,1.45f),Color.Lerp(leaves,C(pink?0xffcbbb:0x95c34c),k*.15f),7,4,.28f,.5f);
        }
    }

    // Stroke lettering on shop fronts uses the same two batches as the lamps.
    static readonly Dictionary<char,string> MLetters = new()
    {
        ['A']="002640 1333",['L']="060040",['T']="0646 2620",
        ['O']="010516364541301001",['S']="4606050333414000",
        ['R']="00063645433303 2340",['U']="060110304146",
        ['N']="00064046",['V']="062046",['E']="46060040 0333",
        ['I']="0646 2620 0040",['P']="00063645433303",['X']="0640 0046",
        ['M']="0006234640",['F']="000646 0333",['C']="46060040",
        ['D']="00062645311100",['W']="0600234046",['B']="00063645443303 3342413000",
        ['Y']="062346 2320",['H']="0006 0333 4640",['K']="0006 0346 0340",
        ['G']="460600404323",['J']="01304146",['Z']="06460040"
    };
    internal static BayMesh letterforms;
    static void MWord(BayMesh m,Vector3 p,Vector3 normal,string word,Color ink,float scale)
    {
        m=letterforms;
        Words.RoadName(p,normal,scale*6,word);
        var right=Vector3.Cross(normal,Vector3.up);
        p-=right*((word.Length*6-2)*.5f*scale)+Vector3.up*3*scale;
        foreach(char letter in word)
        {
            Vector3 last=default;
            bool drawing=false;
            string path=MLetters[letter];
            for(int i=0;i<path.Length;)
            {
                if(path[i]==' ') { drawing=false; i++; continue; }
                Vector3 next=p+scale*(right*(path[i++]-'0')+Vector3.up*(path[i++]-'0'));
                if(drawing)
                {
                    var axis=Vector3.Cross(next-last,normal).normalized*(.36f*scale);
                    m.Face(last-axis,last+axis,next+axis,next-axis,ink);
                }
                last=next;
                drawing=true;
            }
            p+=right*6*scale;
        }
    }

    static void MShop(BayMesh m,BayMesh lights,BayMesh glazing,Vector3 p,Vector3 f,float depth,
                      Color ink,bool luxury,bool nightlife,bool homes,int index)
    {
        var right=Vector3.Cross(Vector3.up,f);
        var front=p+f*(depth+.045f);
        var panel=front+V(0,4.45f,0);
        Color wall=luxury ? C(0x252436) : nightlife ? C(0x251940) : homes ? MStone : MSteel;
        MPanel(m,panel,f,42,8.8f,wall);
        for(int b=-4;b<=4;b++)
        {
            Vector3 shop=front+right*(4.54f*b)+f*.049f;
            MPanel(glazing,shop+V(0,2.76f,0),f,4.23f,4.8f,C(b==0 ? 0x183344 : 0x326280));
            MPanel(lights,shop+V(0,4.94f,0)+f*.04f,f,4.22f,.25f,ink);
            if(b!=0)
                MPanel(m,shop+V(0,1.14f,0)+f*.04f,f,3.45f,1.4f,wall);
            else
                MPanel(lights,shop+V(0,2.55f,0)+f*.04f,f,.16f,4.7f,ink);
        }
        if(homes) return;
        Vector3 size=Abs(f.x)>.5f ? V(3,.28f,38) : V(38,.28f,3);
        m.Box(front+V(0,5.42f,0)+f*1.45f,size,wall);
        MPanel(lights,front+V(0,5.42f,0)+f*3.02f,f,38,.19f,ink);
        string text=luxury ? (index%2==0 ? "LUMEN" : "ATELIER") :
                    nightlife ? (index%2==0 ? "PRISM" : "NOVA") :
                    index%3==0 ? "CAFE" : index%3==1 ? "SOL" : "PORT";
        MWord(lights,front+V(0,7.27f,0)+f*.09f,f,text,ink,.33f);
    }

    void MBeacon(BayMesh m,BayMesh lights,Vector3 p)
    {
        // The lighthouse has a double helix rising around a glass elevator.
        MStrip(m,p+V(0,.147f,0),Vector3.forward,80,80,C(0x669791));
        for(int k=0;k<24;k++)
        {
            float a=k*PI/12;
            var edge=p+Ring(a)*37;
            MStrip(m,edge+V(0,.175f,0),Ring(a),9,1.6f,MStone);
            if(k%3!=0) MTree(m,edge,true);
        }
        m.Pole(p,p+V(0,228,0),14,7,MGlass,24);
        Block(root,p+V(0,114,0),V(21,228,21));
        for(int k=0;k<60;k++)
        {
            float y=3.8f*k;
            float radius=14.33f-y*7/228;
            m.Pole(p+V(0,y,0),p+V(0,y+.37f,0),radius,radius,MStone,16);
            for(int r=0;r<4;r++)
            {
                float a=k*.115f+r*PI*.5f;
                float b=radius+2.45f+6*Cos(k*.10f);
                Vector3 u=p+V(0,y,0)+Ring(a)*b;
                Vector3 v=p+V(0,y+3.8f,0)+Ring(a+.115f)*(radius+2.33f+6*Cos((k+1)*.1f));
                MBeam(m,u,v,2.2f,MStone);
                MBeam(lights,u+Ring(a)*1.27f,v+Ring(a+.115f)*1.27f,.56f,r%2==0 ? MGold : MFrost);
            }
        }
        for(int n=0;n<2;n++)
        {
            var deck=p+V(0,215+15*n,0);
            float r=30-7*n;
            m.Pole(deck,deck+V(0,6,0),r*.59f,r,MStone,36);
            m.Pole(deck+V(0,6,0),deck+V(0,12,0),r,r*.95f,MGlass,36);
            lights.Pole(deck+V(0,12,0),deck+V(0,13,0),r,r,MGold,36);
        }
        m.Pole(p+V(0,243,0),p+V(0,308,0),16,.7f,MStone,24);
        lights.Pole(p+V(0,305,0),p+V(0,323,0),1,.16f,C(0xff615a),10);
    }

    void MWaterfront()
    {
        // Elevated seaside railway on the ocean side of the coast highway.
        for(int j=0;j<8;j++)
        {
            BayMesh deck=new(), lamps=new();
            Vector3 p=V(-1600,5,-1032.5f+j*135);
            deck.Box(p+V(-7,0,0),V(32,.21f,113),MStone);
            deck.Box(p+V(0,11,0),V(7,1.4f,135),MSteel);
            for(int s=-1;s<=1;s+=2)
            {
                deck.Box(p+V(s*1.2f,11.8f,0),V(.22f,.29f,135),MGlass);
                lamps.Box(p+V(s*3.51f,11.2f,0),V(.1f,.36f,135),MFrost);
                for(int k=0;k<2;k++)
                {
                    Vector3 post=p+V(0,0,s*(16.875f+k*33.75f));
                    deck.Pole(post,post+V(0,11,0),1,1.45f,MSteel,8);
                    Block(root,post+V(0,5.2f,0),V(2.2f,10.4f,2.2f));
                    if(j>=5)continue;
                    MTree(deck,post+V(-12,0,0),false);
                    MLamp(deck,lamps,post+V(-19,0,0),Vector3.right);
                }
            }
            if(j==0 || j==7)
            {
                deck.Box(p+V(-5,11,0),V(7,1.5f,69),MStone);
                deck.Box(p+V(-3,18,0),V(14,.56f,70),MGlass);
                for(int k=-3;k<=3;k++) deck.Box(p+V(-7,14,k*10),V(.55f,7,.55f),MStone);
                MWord(lamps,p+V(4,16,0),Vector3.right,"COAST",MFrost,.4f);
                deck.Box(p+V(3.7f,16,0),V(.47f,3.8f,14),MSteel);
            }
            deck.Finish("Tidewater railway",root,paint,true);
            lamps.Finish("Promenade lights",root,metroLights,false,false);
        }
        var train=new BayMesh();
        for(int k=-2;k<=2;k++)
        {
            Vector3 p=V(0,1.6f,10*k);
            train.Box(p,V(3.7f,3.15f,9.75f),MStone);
            train.Box(p+V(0,.33f,0),V(3.78f,1.37f,9.81f),MGlass);
            train.Box(p-V(0,.64f,0),V(3.81f,.4f,9.8f),C(0xf36439));
            for(int j=-2;j<=2;j++) train.Box(p+V(0,.34f,j*1.92f),V(3.82f,1.41f,.15f),MStone);
        }
        metroTrain=train.Finish("Sunset limited",root,paint);
        var wheel=new BayMesh();
        var frame=new BayMesh();
        var origin=V(-1634,48,-560);
        // The rim rotates on the axle, the supports stay fixed.
        for(int s=-1;s<=1;s+=2)
        {
            for(int k=-1;k<=1;k+=2)
                MBeam(frame,origin+V(6*s,0,0),origin+V(11*s,-43,22*k),2.15f,MStone);
            for(int i=0;i<48;i++)
            {
                Vector3 Rim(int index,float radius)
                {
                    float angle=index*PI/24;
                    return V(s*2.4f,radius*Sin(angle),radius*Cos(angle));
                }
                var a=Rim(i,37);
                MBeam(wheel,a,Rim(i+1,37),.86f,C(MNeon[i/8%5]));
                MBeam(wheel,Rim(i,33),Rim(i+1,33),.38f,MFrost);
                if(i%2==0)
                {
                    MBeam(wheel,Vector3.zero,a,.32f,MFrost);
                    if(s>0) wheel.Oval(a-V(2.4f,0,0),V(2.6f,1.85f,1.85f),C(MNeon[i%5]),8,5);
                }
            }
        }
        frame.Pole(origin-V(7,0,0),origin+V(7,0,0),3,3,MGold,16);
        frame.Finish("Tidewheel pier",root,paint,true);
        metroWheel=wheel.Finish("Meridian Eye",root,metroLights,false,false);
        metroWheel.position=origin;
    }

    void MTraffic()
    {
        int[] colors={0x13bdbe,0xff7047,0xedbf45,0x4d6283,0xe2ece4,0xab3959};
        TrafficFleet(colors);
        var citizens=new Transform[4];
        for(int i=0;i<54;i++)
        {
            int model=i%4;
            Transform person;
            if(!citizens[model])
            {
                var m=new BayMesh();
                Color fur=C(model%2==0 ? 0xc97640 : 0xe6c397);
                m.Oval(V(0,.7f,0),V(.33f,.43f,.27f),C(colors[model]),8,5);
                m.Oval(V(0,1.31f,0),V(.42f,.39f,.36f),fur,10,6);
                m.Oval(V(0,1.22f,.27f),V(.26f,.17f,.19f),MStone,8,4);
                m.Oval(V(0,1.27f,.45f),V(.064f,.05f,.037f),MSteel,6,3);
                for(int s=-1;s<=1;s+=2)
                {
                    m.Pole(V(.21f*s,1.55f,0),V(.32f*s,model%2==0 ? 1.92f : 2.19f,-.06f),.16f,
                        model%2==0 ? .02f : .086f,fur,7);
                    m.Oval(V(s*.18f,1.38f,.325f),V(.045f,.062f,.03f),C(0x221628),6,3);
                    m.Pole(V(.15f*s,.46f,0),V(.17f*s,.07f,.025f),.135f,.105f,MSteel,6);
                    m.Pole(V(.26f*s,.88f,0),V(.38f*s,.54f,.07f),.11f,.083f,fur,6);
                }
                person=citizens[model]=m.Finish("Meridian commuter",root,paint);
            }
            else person=Object.Instantiate(citizens[model],root);
            int row=i<18 ? 7 : i<36 ? 3 : i%8;
            int col=(i/2)%6;
            int sgn=i%2==0 ? 1 : -1;
            Vector3 origin=V(-1510+140*col,5.105f,-1032.5f+135*row+sgn*(49+MR(.5f,2.6f)));
            metroWalkers.Add((person,origin,MR(0,166),sgn));
        }
    }

    void MetroTick(float t)
    {
        metroLights.SetFloat("_Power",powerCut?.08f:1);
        wetRoad.SetFloat("_Power",powerCut?.08f:1);
        metroTrain.position=V(-1600,16.96f,-560+472*Sin(t*.051f));
        metroWheel.localRotation=Quaternion.Euler(t*4,0,0);
        var eye=metroEye ? metroEye.transform.position : V(-1160,5,-560);
        bool reflect=eye.y>5.15f && eye.y<77 && Shader.GetGlobalFloat("_LightLevel")<.88f;
        foreach(var r in neonReflections)
        {
            bool near=reflect && r.bounds.SqrDistance(eye)<195*195;
            if(r.enabled!=near)r.enabled=near;
        }
        foreach(var (obj,origin,phase,direction) in metroWalkers)
        {
            bool near=!metroEye || (eye-origin).sqrMagnitude<210*210;
            if(obj.gameObject.activeSelf!=near) obj.gameObject.SetActive(near);
            if(!near) continue;
            float a=Repeat(t*1.24f+phase,168);
            float x=PingPong(a,84)-42;
            obj.SetPositionAndRotation(origin+V(direction*x,.063f*Abs(Sin(4*a)),0),
                Quaternion.Euler(0,direction*(a<84 ? 90 : -90),4*Sin(4*a)));
        }
        TrafficStep(t,eye);
        CoastTick(t);
    }

    static Vector3 MWheelPos(int i) => V(i%2==0 ? -.886f : .886f,.345f,i<2 ? 1.4f : -1.37f);

    // Wheel0/1 are front left/right. Wheel2/3 are rear left/right.
    // Steering rotates about local Y and rolling about local X.
    public Transform SportsCar(int model,Color bodyColor)
    {
        bool super=model==1;
        var shell=new BayMesh();
        MCarShell(shell,bodyColor,super,true);
        Transform car=shell.Finish(super ? "Manta V12" : "Tern GT",root,paint);
        for(int i=0;i<4;i++)
        {
            float s=i%2==0 ? -1 : 1;
            var m=new BayMesh();
            Vector3 axis=Vector3.right*s;
            void Disc(float a,float b,float r,float r2,Color color)
                => m.Pole(axis*a,axis*b,r,r2,color,24);
            Disc(-.136f,.112f,.345f,.345f,C(0x151b25));
            Disc(.112f,.141f,.345f,.318f,C(0x212431));
            Disc(.141f,.148f,.26f,.254f,C(0xb5c6cf));
            Disc(.148f,.151f,.226f,.226f,C(0x182234));
            Disc(.151f,.153f,.175f,.175f,C(0x515b68));
            m.Box(axis*.156f+V(0,0,-.12f),V(.014f,.16f,.073f),C(0xff4822));
            for(int j=0;j<5;j++)
            {
                Vector3 spoke=Quaternion.Euler(j*72,0,0)*Vector3.up;
                for(int k=-1;k<=1;k+=2)
                    MBeam(m,axis*.175f+spoke*.05f,axis*.168f+Quaternion.Euler(k*11,0,0)*spoke*.236f,
                          .024f,super ? MGold : MStone);
            }
            Disc(.16f,.199f,.072f,.054f,MSteel);
            Disc(.199f,.201f,.035f,.035f,MGold);
            var wheel=m.Finish("Wheel"+i,car,paint);
            wheel.localPosition=MWheelPos(i);
        }
        return car;
    }

    // Loft the shoulder, flanks and glass separately to keep the waistline
    // continuous over the wheel cutouts. Forward is +Z.
    static void MCarShell(BayMesh m,Color body,bool super,bool detail)
    {
        var black=C(0x131d2a);
        var glass=C(0x28516c);
        var tail=C(0xff2637);
        var chrome=C(0xc0d2d7);
        float back=super ? .91f : .83f;
        float nose=super ? .46f : .59f;
        float height=super ? 1.13f : 1.34f;
        float peak=super ? .09f : -.29f;
        // Longitudinal cross-sections: z, half-width, belt, centre of bonnet.
        Vector4[] hull={
            new(-2.31f,.83f,back-.11f,back),new(-2.09f,.984f,back,back+.016f),
            new(-1.77f,1.01f,.85f,back+.015f),new(-1.4f,1.025f,.886f,.88f),
            new(-1,1,.81f,.84f),new(-.72f,.96f,.76f,.8f),new(.36f,.95f,.74f,.78f),
            new(1,.975f,.746f,.738f),new(1.4f,1,.79f,.72f),new(1.8f,.978f,.719f,.68f),
            new(2.18f,.881f,nose+.035f,nose+.041f),new(2.34f,.666f,nose-.085f,nose)
        };
        Vector3 Shape(Vector4 row,int side,int layer)
        {
            float z=row.x,w=row.y,top=row.z;
            float delta=Min(Abs(z-1.4f),Abs(z+1.37f));
            float arch=delta<.24f ? .742f : delta<.43f ? .51f : .18f;
            return layer switch
            {
                0=>V(side*w*.93f,arch,z),
                1=>V(side*w,Max(arch+.012f,top-.145f),z),
                2=>V(side*w*.938f,top,z),
                3=>V(side*w*.68f,row.w,z),
                _=>V(0,row.w+.024f,z)
            };
        }
        m.Box(V(0,.305f,0),V(1.59f,.33f,4.28f),black);
        for(int s=-1;s<=1;s+=2)
        {
            for(int i=1;i<hull.Length;i++)
            for(int layer=0;layer<4;layer++)
            {
                Vector3 a=Shape(hull[i-1],s,layer),b=Shape(hull[i],s,layer);
                Vector3 c=Shape(hull[i],s,layer+1),d=Shape(hull[i-1],s,layer+1);
                Color col=body*(layer==0 ? .82f : layer==2 ? 1.1f : 1);
                if(s>0) m.Face(a,d,c,b,col); else m.Face(a,b,c,d,col);
            }
            foreach(int i in new[]{0,hull.Length-1})
            {
                var row=hull[i];
                Vector3 a=V(0,.17f,row.x);
                for(int k=0;k<4;k++)
                {
                    Vector3 b=Shape(row,s,k),c=Shape(row,s,k+1);
                    Vector3 normal=i>0 ? Vector3.forward : Vector3.back;
                    int start=m.Point(a,normal,body);
                    m.Point(b,normal,body);
                    m.Point(c,normal,body);
                    if((i>0)==(s>0)) m.Tri(start,start+1,start+2);
                    else m.Tri(start,start+2,start+1);
                }
            }
            // Tapered canopy, sloped rear glass and separate roof.
            Vector3 a0=V(.811f*s,.789f,-1.61f), a1=V(.817f*s,.739f,super ? 1.32f : 1.07f);
            Vector3 b0=V(.631f*s,height-.032f,peak-.523f),b1=V(.651f*s,height,peak+.379f);
            if(s>0) m.Face(a0,b0,b1,a1,glass); else m.Face(a0,a1,b1,b0,glass);
            Vector3 Flip(Vector3 p)=>V(-p.x,p.y,p.z);
            if(s>0)
            {
                m.Face(Flip(a1),a1,b1,Flip(b1),C(0x477c97));
                m.Face(a0,Flip(a0),Flip(b0),b0,glass);
                m.Face(Flip(b0),Flip(b1),b1,b0,super ? black : body);
            }
            if(!detail) continue;
            MBeam(m,a0,b0,.085f,body);
            MBeam(m,a1,b1,.046f,body);
            MBeam(m,b0,b1,.062f,body);
            MBeam(m,Vector3.Lerp(a0,a1,.393f),Vector3.Lerp(b0,b1,.32f),.04f,black);
            MBeam(m,V(.913f*s,.158f,-.89f),V(.913f*s,.158f,.98f),.092f,black);
            m.Box(V(s*.974f,.666f,-.36f),V(.028f,.039f,.174f),chrome);
            m.Box(V(s*.979f,.819f,.61f),V(.255f,.06f,.071f),black);
            m.Oval(V(s*1.091f,.869f,.613f),V(.13f,.079f,.107f),body,9,5);
            MBeam(m,V(s*.47f,nose+.04f,2.349f),V(s*.822f,nose+.094f,2.156f),.061f,MFrost);
            MBeam(m,V(s*.781f,nose+.097f,2.173f),V(s*.885f,.689f,1.886f),.05f,MFrost);
            m.Box(V(s*.64f,.299f,2.298f),V(.31f,.139f,.067f),black);
            m.Box(V(s*.73f,.286f,-2.34f),V(.25f,.115f,.102f),black);
            m.Pole(V(.69f*s,.239f,-2.27f),V(.69f*s,.239f,-2.393f),.071f,.071f,chrome,12);
            m.Pole(V(.69f*s,.239f,-2.39f),V(.69f*s,.239f,-2.4f),.057f,.057f,black,12);
            if(super)
            {
                MBeam(m,V(.549f*s,.86f,-1.98f),V(.549f*s,1.062f,-2.16f),.054f,black);
                Vector3 a=V(s*.967f,.275f,-.83f),b=V(s*.974f,.625f,-.82f);
                Vector3 c=V(s*.96f,.51f,.275f),d=V(s*.96f,.452f,.34f);
                if(s>0) m.Face(a,b,c,d,black); else m.Face(a,d,c,b,black);
            }
        }
        m.Box(V(0,.156f,2.24f),V(1.68f,.069f,.245f),black);
        m.Box(V(0,.295f,2.351f),V(.82f,.149f,.034f),black);
        m.Box(V(0,back-.126f,-2.327f),V(1.642f,.159f,.039f),black);
        m.Box(V(0,back-.12f,-2.354f),V(1.57f,.053f,.018f),tail);
        m.Box(V(0,.438f,-2.344f),V(.421f,.121f,.02f),MStone);
        if(super && detail)
        {
            m.Box(V(0,1.081f,-2.158f),V(1.927f,.047f,.271f),black,Quaternion.Euler(7,0,0));
            for(int i=0;i<5;i++)
                m.Box(V(0,.97f+i*.048f,-1.49f+i*.148f),V(1.14f,.033f,.064f),black);
        }
    }
}
