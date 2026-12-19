using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // This block has no scene change. The lobby, exterior lift, lab and
    // roof terrace use the continent's coordinate system and collision layer.
    public static readonly Vector3 Maris=V(-1530,5.12f,-519);
    public static readonly Vector3 Canna=V(-1483,5.12f,-521);
    public const float GalleryHeight=88;
    public Transform marisCar;
    public readonly Transform[,] marisDoors=new Transform[2,2];
    public readonly Transform[] wavePlots=new Transform[2];
    static readonly Color Porcelain=C(0xfff3da),Walnut=C(0x87442b),Jade=C(0x08746c),
        Ocean=C(0x122944),Coral=C(0xf36f67),Mint=C(0x76ffdb),Brass=C(0xd79446);

    void SunsetRow(BayMesh m,BayMesh glass,BayMesh glow,BayMesh street)
    {
        var p=Maris;
        // An oval slab and continuous ribbon balconies sweep past the
        // square corners of the base. The lift runs OUTSIDE the north wall.
        const int n=34;
        Vector3 Rim(int k,float h,float deep=0)=>p+V((18.2f+deep)*Sin(k*2*PI/n),h,
                                                        -1+(10.75f+deep)*Cos(k*2*PI/n));
        for(int k=0;k<n;k++)
        {
            var a=Rim(k,8);var b=Rim(k+1,8);
            var up=Vector3.up*79.5f;
            glass.Face(Rim(k,8,.041f),Rim(k+1,8,.041f),Rim(k+1,87.5f,.041f),Rim(k,87.5f,.041f),C(0x1e6e88));
            m.Face(a,b,b+up,a+up,MSteel); // inset below the glazing along the wall
            MBeam(m,a,a+up,.27f,Porcelain);
            for(int floor=0;floor<20;floor++)
            {
                float y=8+floor*4;
                float wave=.91f+.25f*Sin(k*2*PI/n+floor*.32f);
                float next=.91f+.25f*Sin((k+1)*2*PI/n+floor*.32f);
                Vector3 c=Rim(k,y,wave),d=Rim(k+1,y,next);
                var lip=V(0,.32f,0);
                m.Face(c,d,d+lip,c+lip,Porcelain);
                m.Face(c,d,Rim(k+1,y),Rim(k,y),MStone);
                if(floor%4==0)MBeam(glow,c+lip,d+lip,.099f,k%4==0?MGold:Mint);
                if(Sin(floor*13+k*4.97f)>.07f)
                {
                    a=Rim(k,y+.72f,.08f);b=Rim(k+1,y+.72f,.08f);
                    Vector3 edge=V(0,2.23f,0);
                    var left=Vector3.Lerp(a,b,.12f);var right=Vector3.Lerp(a,b,.88f);
                    glow.Face(left,right,right+edge,left+edge,
                        (k+floor)%4==0?C(0x6aa9b2):C(0xffbd78)*(.45f+.32f*Abs(Sin(k))));
                }
            }
        }
        // Original hotel wing on the north promenade and a pool court.
        Biscayne(m,glass,glow,p+V(-4,0,56),21,14,13,MFrost);
        Pool(m,glow,glass,p+V(38,0,53),Yaw(-7),24,34);
        for(int i=0;i<6;i++)
        {
            StreetPalm(street,p+V(14,0,29+i*8),8+3*Sin(i));
            FanPalm(street,p+V(-29,0,31+i*8),13+3*Sin(1+i));
        }
        var high=p+Vector3.up*GalleryHeight;
        m.Box(p+V(0,7.79f,-1),V(42,.54f,24),Porcelain);
        m.Box(high+V(-2,-.42f,-3),V(46,.84f,28),Porcelain);
        for(int i=0;i<2;i++)
        {
            var basePoint=i==0?p:high;
            var beam=basePoint+V(0,5.98f,10.75f);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(basePoint+V(11.6f*s,3.76f,10.71f),V(16.4f,7.52f,.58f),i==0?Walnut:Ocean);
                for(int j=0;j<12;j++)
                    m.Box(basePoint+V(s*(3.65f+1.26f*j),3.76f,10.36f),V(.12f,7.52f,.22f),Brass);
                m.Box(basePoint+V(s*3.36f,2.38f,10.57f),V(.32f,4.76f,.76f),Brass);
                glow.Box(basePoint+V(s*3.36f,2.38f,10.16f),V(.12f,4.76f,.1f),Mint);
                var gate=new BayMesh();
                gate.Box(Vector3.zero,V(3.26f,1.03f,.15f),Ocean);
                for(int j=0;j<8;j++)
                    gate.Box(V(-1.5f+j*.428f,1.65f,0),V(.06f,3.37f,.08f),Brass);
                var door=gate.Finish("Maris • landing grille",root,paint);
                var hit=door.gameObject.AddComponent<BoxCollider>();
                hit.size=V(3.26f,4.35f,.14f);hit.center=V(0,1.64f,0);
                marisDoors[i,s<0?0:1]=door;
            }
            m.Box(beam,V(7.06f,3.19f,.69f),Ocean);
            MWord(glow,beam+V(0,-.82f,-.41f),Vector3.back,i==0?"LIFT":"LOBBY",Mint,.165f);
        }
        LiftGate(0,1);LiftGate(1,0);
        for(int s=-1;s<=1;s+=2)
        {
            for(int j=0;j<=1;j++)
            {
                var post=p+V(s*3.64f,0,11.14f+5.96f*j);
                m.Pole(post,post+V(0,95.5f,0),.24f,.24f,Brass,10);
                MBeam(glow,post+V(s*.22f,0,0),post+V(s*.22f,94,0),.085f,Mint);
            }
            for(int j=0;j<11;j++)
                MBeam(m,p+V(s*3.64f,j*8,11.14f),p+V(s*3.64f,8+j*8,17.1f),.21f,Porcelain);
        }
        var cab=new BayMesh();
        cab.Box(V(0,-.18f,0),V(6.57f,.36f,6),Walnut);
        cab.Box(V(0,4.57f,0),V(6.57f,.27f,6),Porcelain);
        cab.Box(V(0,.48f,2.87f),V(6.48f,.96f,.21f),Ocean);
        for(int s=-1;s<=1;s+=2)
        {
            cab.Box(V(s*3.16f,.48f,0),V(.24f,.96f,5.99f),Ocean);
            cab.Box(V(s*3.16f,1.01f,0),V(.24f,.1f,5.99f),Brass);
            foreach(int end in new[]{-1,1})
                cab.Pole(V(s*3.16f,0,end*2.88f),V(s*3.16f,4.54f,end*2.88f),.12f,.12f,Brass,7);
        }
        marisCar=cab.Finish("Maris • express",root,paint);
        marisCar.position=p+V(0,.064f,14);
        Block(marisCar,V(0,-.18f,0),V(6.57f,.36f,6));
        Block(marisCar,V(0,4.57f,0),V(6.57f,.27f,6));
        Block(marisCar,V(0,2.87f,2.87f),V(6.48f,5.74f,.21f));
        for(int s=-1;s<=1;s+=2)Block(marisCar,V(s*3.16f,2.13f,0),V(.24f,4.26f,5.99f));

        MarisHall(m,glow,glass,p);
        SkySuite(m,glow,glass,high);
        CoffeeHouse(m,glow,glass,Canna);
    }

    public void LiftGate(int landing,float opening)
    {
        for(int k=0;k<2;k++)
            marisDoors[landing,k].position=Maris+V((2*k-1)*(1.61f+3.24f*opening),
                                                 landing*GalleryHeight+.56f,10.82f);
    }


    static void Sofa(BayMesh m,Vector3 p,Quaternion q,Color fabric)
    {
        m.Box(p+V(0,.23f,0),V(3.8f,.29f,1.28f),Walnut,q);
        for(int i=-1;i<=1;i++)
        {
            m.Box(p+q*V(1.12f*i,.48f,-.09f),V(1.085f,.22f,.99f),fabric,q);
            m.Box(p+q*V(1.12f*i,.85f,.48f),V(1.085f,.93f,.33f),fabric,q*Quaternion.Euler(9,0,0));
        }
        for(int s=-1;s<=1;s+=2)
        {
            m.Box(p+q*V(s*1.82f,.56f,0),V(.27f,.59f,1.26f),fabric,q);
            m.Box(p+q*V(s*1.33f,.86f,.09f),V(.64f,.64f,.23f),
                s==1?Coral:Porcelain,q*Quaternion.Euler(12,0,s*17));
        }
    }

    static void LoungeSet(BayMesh m,BayMesh glow,Vector3 p)
    {
        MStrip(m,p+V(0,.024f,0),Vector3.right,7,6,Coral);
        for(int s=-1;s<=1;s+=2)
        {
            Sofa(m,p+V(0,0,2*s),Yaw(s<0?180:0),Jade);
            for(int k=0;k<4;k++)
                MStrip(m,p+V(s*(2.66f+.19f*k),.032f,0),Vector3.forward,6,.056f,Porcelain);
        }
        m.Pole(p,p+V(0,.43f,0),.68f,.48f,Walnut,12);
        m.Pole(p+V(0,.43f,0),p+V(0,.51f,0),1.18f,1.18f,Porcelain,18);
        m.Box(p+V(.43f,.55f,.16f),V(.46f,.073f,.64f),Ocean,Yaw(-19));
        m.Pole(p+V(-.27f,.52f,0),p+V(-.27f,1,0),.22f,.09f,Brass,9);
        for(int i=0;i<6;i++)glow.Oval(p+V(-.27f,1.1f,0)+Ring(i)*.137f,V(.102f,.13f,.13f),Coral,7,4);
    }

    static void Pendant(BayMesh m,BayMesh glow,Vector3 p,float height)
    {
        m.Pole(p,p+V(0,height,0),.026f,.026f,Brass,5);
        glow.Oval(p,V(.36f,.45f,.36f),C(0xffdc92),10,7);
        m.Pole(p+V(0,.12f,0),p+V(0,.48f,0),.51f,.12f,Brass,12);
    }

    static void Inlay(BayMesh m,Vector3 p,int w,int d)
    {
        for(int i=-w;i<=w;i++)
        for(int j=-d;j<=d;j++)
        {
            var pos=p+V(i*2,.011f,j*2);
            MStrip(m,pos,Vector3.forward,1.97f,1.97f,C((i+j)%2==0?0xd9d0bf:0xece1c1));
            MStrip(m,pos+V(.99f,.002f,.99f),Ring(PI*.25f),.24f,.24f,Brass);
        }
    }

    void MarisHall(BayMesh m,BayMesh glow,BayMesh glass,Vector3 p)
    {
        Inlay(m,p+V(0,0,-1),9,5);
        for(int s=-1;s<=1;s+=2)
        {
            var f=p+V(s*12.1f,0,-12.62f);
            m.Box(f+V(0,3.81f,0),V(15.78f,7.62f,.42f),Porcelain);
            MPanel(glass,f+V(0,2.83f,-.27f),Vector3.back,15.55f,5.47f,MGlass);
            for(int i=-3;i<=3;i++)m.Box(f+V(i*2.32f,2.89f,-.41f),V(.12f,5.78f,.34f),Brass);
            var side=p+V(s*19.8f,3.76f,-1);
            m.Box(side,V(.42f,7.52f,23),Jade);
            MPanel(glass,side+V(.252f*s,-.34f,0),Vector3.right*s,22.82f,4.96f,MGlass);
            for(int i=0;i<3;i++)
            {
                var rib=p+V(s*(4.23f+7*i),0,-12);
                m.Pole(rib,rib+V(0,7.57f,0),.48f,.42f,Porcelain,12);
                glow.Pole(rib+V(0,5.46f,0),rib+V(0,5.59f,0),.52f,.52f,MGold,12);
            }
            for(int i=0;i<4;i++)
            {
                var lamp=p+V(s*7.62f,4,-9+5.3f*i);
                Pendant(m,glow,lamp,3.48f);
            }
            for(int j=0;j<3;j++)
            {
                var ledge=p+V(0,5.66f+j*.43f,-15.8f+j*.49f);
                if(s<0)
                {
                    m.Box(ledge,V(16,.38f,8),j==0?Jade:Porcelain);
                    glow.Box(ledge+V(0,0,-4.02f),V(16,.1f,.14f),Mint);
                }
            }
            FanPalm(m,p+V(9*s,0,-17),13+2*s);
            StreetPalm(m,p+V(16*s,0,8),4.2f);
            for(int j=0;j<11;j++)
                glow.Box(p+V(s*2.77f,.022f,-19+2.79f*j),V(.11f,.018f,1.6f),MGold);
        }
        var marquee=p+V(0,7.03f,-19.86f);
        m.Box(marquee,V(12,2.62f,.54f),Ocean);
        MWord(glow,marquee+V(0,0,-.31f),Vector3.back,"MARIS",Mint,.306f);
        for(int s=-1;s<=1;s+=2)
        {
            m.Box(marquee+V(0,s*1.26f,-.28f),V(12,.114f,.11f),Brass);
            m.Box(marquee+V(s*5.95f,0,-.28f),V(.114f,2.62f,.11f),Brass);
            for(int j=0;j<3;j++)
            {
                var fin=marquee+V(s*(4.81f+.34f*j),0,-.32f);
                glow.Box(fin,V(.098f,1.69f-.35f*j,.09f),MGold);
            }
            for(int j=0;j<2;j++)
            {
                m.Box(p+V(4.22f*s,2.51f,-13.07f+.24f*j),V(.37f,5.02f,.24f),Brass);
                glow.Box(p+V(4.22f*s,2.51f,-13.2f),V(.09f,4.93f,.04f),MGold);
            }
            var sill=p+V(s*12.44f,.49f,-13.32f);
            m.Box(sill,V(13.88f,.98f,.97f),Walnut);
            m.Box(sill+V(0,.51f,0),V(14.1f,.13f,1.13f),Porcelain);
            for(int j=-6;j<=6;j++)
            {
                var root=sill+V(j,.57f,0);
                m.Oval(root,V(.74f,.57f+.22f*Sin(j),.54f),C(j%2==0?0x36975c:0x17724b),7,5);
                for(int k=0;k<3;k++)m.Oval(root+V(.32f*Sin(k*2+j),.37f,.36f),V(.146f,.147f,.16f),
                    j%3==0?Coral:Porcelain,6,4);
            }
            MarisPot(m,p+V(5.7f*s,0,-18.03f),1.17f);
            MarisPot(m,p+V(5.44f*s,0,7.98f),1.05f);
            m.Box(p+V(s*2.24f,.022f,-18.46f),V(.085f,.022f,10.96f),Brass);
        }
        // A brass and enamel sunburst continues the lobby inlay outside.
        MStrip(m,p+V(0,.016f,-18),Vector3.forward,11.5f,4.4f,Jade);
        for(int j=-13;j<=13;j++)
        {
            float x=.55f*j;
            m.Box(p+V(x,5.43f,-15.94f),V(.091f,.12f,7.85f),Brass);
            if(j%3!=0)continue;
            for(int k=0;k<3;k++)
            {
                var lamp=p+V(x,5.37f,-14.22f-1.92f*k);
                glow.Pole(lamp-V(0,.08f,0),lamp,.16f,.22f,MGold,9);
            }
        }
        for(int j=0;j<36;j++)
        {
            var a=Ring(j*PI/18);var b=Ring((j+1)*PI/18);
            var center=p+V(0,7.42f,-1);
            MBeam(m,center+a*3.66f,center+b*3.66f,.19f,Brass);
            MBeam(glow,center+a*3.41f,center+b*3.41f,.119f,MGold);
            var seal=p+V(0,.033f,-18);
            MBeam(m,seal+a*1.42f,seal+b*1.42f,.039f,Brass);
            MBeam(m,seal+a*.34f,seal+a*(j%2==0?1.3f:.87f),.039f,Porcelain);
        }
        m.Box(p+V(0,6.48f,-12.56f),V(9.2f,2.12f,.53f),Porcelain);
        // A suspended school of flying fish traces a rising spiral.
        for(int i=0;i<31;i++)
        {
            float a=i*.62f;
            var fish=p+Ring(a)*(2.85f-.046f*i)+V(0,4.14f+i*.086f,-1);
            var tail=fish+Ring(a+PI*.5f)*.63f;
            m.Pole(fish,p+V(fish.x-p.x,7.51f,fish.z-p.z),.012f,.012f,Brass,4);
            glow.Pole(fish,tail,.17f,.025f,i%3==0?Mint:MGold,7);
            glow.Pole(tail,tail+Ring(a+PI*.5f)*.19f,.024f,.17f,Coral,6);
        }
        LoungeSet(m,glow,p+V(-10,0,-3));
        LoungeSet(m,glow,p+V(-10,0,5));
        Reception(m,glow,p+V(10,0,-3),Jade);
        MWord(glow,p+V(10,3.06f,10.17f),Vector3.back,"MARIS",MGold,.273f);
    }

    // Bird-of-paradise leaves folded around the centre vein.
    static void MarisPot(BayMesh m,Vector3 p,float h)
    {
        Vector3 At(float y)=>p+Vector3.up*(h*y);
        m.Pole(p,At(.93f),h*.35f,h*.54f,Porcelain,14);
        m.Pole(At(.74f),At(.81f),.519f*h,.536f*h,Brass,14);
        m.Pole(At(.93f),At(.96f),.47f*h,.47f*h,Walnut,14);
        for(int i=0;i<15;i++)
        {
            var dir=Ring(i*2.4f+p.z);
            var side=Vector3.Cross(dir,Vector3.up);
            float tall=1.33f+i*.112f;
            float length=h*(1.37f-.061f*i);
            Vector3 Stem(float t)=>At(.91f+tall*(t-.39f*t*t))+dir*(t*t*length);
            var green=C(i%3==0?0x399751:i%3==1?0x087961:0x85be49);
            MBeam(m,At(.91f),Stem(.36f),.037f*h,green);
            for(int j=0;j<6;j++)
            {
                float a=.36f+j*.125f,b=a+.125f;
                foreach(int sign in new[]{-1,1})
                {
                    Vector3 Lip(float t)=>Stem(t)+h*(side*sign+Vector3.down*.46f)*(.23f*Sin((t-.36f)*PI/.75f));
                    m.Face(Stem(a),Stem(b),Lip(b),Lip(a),sign>0?green:green*.79f);
                }
            }
            if(i%4==1)
            {
                var rose=Stem(.72f);
                m.Pole(rose,rose+dir*h*.42f+V(0,.29f*h,0),.11f*h,.011f,Coral,5);
                m.Pole(rose,rose+dir*h*.17f+V(0,.4f*h,0),.068f*h,.018f,MGold,5);
            }
        }
    }

    void Reception(BayMesh m,BayMesh glow,Vector3 p,Color veneer)
    {
        m.Box(p+V(0,.52f,0),V(8,1.04f,1.36f),veneer);
        m.Box(p+V(0,1.08f,0),V(8.27f,.11f,1.58f),Porcelain);
        for(int i=-15;i<=15;i++)m.Box(p+V(i*.25f,.52f,-.71f),V(.082f,.99f,.085f),Brass);
        glow.Box(p+V(0,.98f,-.77f),V(8.08f,.052f,.07f),MGold);
        for(int s=-1;s<=1;s+=2)
        {
            m.Pole(p+V(s*3.3f,1.11f,0),p+V(s*3.3f,1.64f,0),.14f,.052f,Brass,8);
            glow.Pole(p+V(s*3.3f,1.63f,0),p+V(s*3.3f,2,0),.37f,.22f,MGold,14);
        }
        m.Box(p+V(-1.4f,1.48f,0),V(1.11f,.72f,.09f),Ocean,Quaternion.Euler(-9,0,0));
        for(int s=-1;s<=1;s+=2)
        {
            var fin=p+V(4*s,0,0);
            m.Pole(fin,fin+V(0,1.06f,0),.68f,.68f,veneer,15);
            m.Pole(fin+V(0,1.05f,0),fin+V(0,1.137f,0),.79f,.79f,Porcelain,15);
            glow.Pole(fin+V(0,.938f,0),fin+V(0,.99f,0),.704f,.704f,MGold,15);
        }
        var host=BayCreatures.Otter(root);
        var stool=p+V(.85f,0,1.48f);
        m.Box(stool+V(0,.27f,0),V(1.91f,.54f,1.56f),Walnut);
        host.localScale=Vector3.one*1.19f;
        host.SetPositionAndRotation(stool+V(0,.54f,0),Yaw(191));
        Block(root,stool+V(0,1.42f,0),V(.86f,1.85f,.86f));
    }


    void SkySuite(BayMesh m,BayMesh glow,BayMesh glass,Vector3 p)
    {
        // Open west terrace above the wheel. The instruments face south, away
        // from the sun. The basalt reference and fallen piece have separate beds.
        m.Box(p+V(4,7.14f,-.9f),V(33,.57f,24),Ocean);
        for(int i=0;i<4;i++)
        {
            var foot=p+V(-11+10*i,0,-12);
            m.Pole(foot,foot+V(0,7,0),.26f,.21f,Brass,9);
            Pendant(m,glow,foot+V(0,4.7f,6),2.22f);
        }
        m.Box(p+V(19.83f,3.51f,-1),V(.34f,7,24),Jade);
        m.Box(p+V(-25,1.25f,-3),V(.15f,.18f,28),Brass);
        m.Box(p+V(-2,1.25f,-17),V(46,.18f,.15f),Brass);
        m.Box(p+V(20.35f,1.25f,-14),V(.17f,.18f,6),Brass);
        m.Box(p+V(-22,1.25f,11),V(6,.18f,.15f),Brass);
        for(int j=0;j<=14;j++)
        {
            m.Box(p+V(-25,.62f,-17+2*j),V(.11f,1.25f,.11f),Ocean);
            m.Box(p+V(-25+j*3.28f,.62f,-17),V(.11f,1.25f,.11f),Ocean);
        }
        LoungeSet(m,glow,p+V(-9,0,-2));
        LoungeSet(m,glow,p+V(5,0,-3));
        Pool(m,glow,glass,p+V(-19,0,1),Yaw(0),5,13);
        for(int k=0;k<56;k++)
        {
            var plank=p+V(-18.5f,.013f,-16.75f+k*.49f);
            MStrip(m,plank,Vector3.right,12.85f,.472f,k%3==0?C(0xb77e52):C(0xc79366));
        }
        MarisPot(m,p+V(-22.84f,0,-7.32f),1.45f);
        MarisPot(m,p+V(-15.25f,0,-15.2f),1.47f);
        MarisPot(m,p+V(-22.9f,0,9.1f),1.24f);
        for(int k=0;k<2;k++)
        {
            var a=p+V(-24.78f,0,-7.12f);
            var b=p+V(-24.78f,0,-16.78f);
            var c=p+V(-14.74f,0,-16.78f);
            Vector3 Arc(float u)=>Vector3.Lerp(k==0?a:b,k==0?b:c,u)+V(0,4.4f-3.81f*u*(1-u),0);
            m.Pole(k==0?a:b,Arc(0),.082f,.069f,Ocean,8);
            if(k==1)m.Pole(c,Arc(1),.082f,.069f,Ocean,8);
            for(int i=0;i<14;i++)
            {
                var node=Arc(i/14f);
                MBeam(m,node,Arc((i+1)/14f),.024f,Ocean);
                MBeam(m,node,node-V(0,.17f,0),.051f,Brass);
                glow.Oval(node-V(0,.24f,0),V(.115f,.148f,.115f),MGold,8,5);
            }
        }
        // Brass observation scope overlooking the keys.
        var mount=p+V(-22.33f,1.36f,-11.52f);
        for(int j=0;j<3;j++)
            MBeam(m,mount,mount+Ring(j*PI*2/3)*.76f-V(0,1.36f,0),.094f,Walnut);
        m.Oval(mount,V(.21f,.21f,.21f),Brass,10,7);
        var direction=V(-.86f,.17f,-.42f);
        m.Pole(mount-direction*.66f,mount+direction*.97f,.125f,.23f,Brass,15);
        foreach(float d in new[]{-.66f,-.36f,.72f,.96f})
            m.Pole(mount+direction*d,mount+direction*(d+.074f),.217f+d*.07f,.217f+d*.07f,Ocean,15);
        var seat=p+V(-19.68f,0,-14.61f);
        Sofa(m,seat,Yaw(180),Jade);
        var endTable=seat+V(-2.58f,0,.11f);
        m.Pole(endTable,endTable+V(0,.48f,0),.25f,.16f,Brass,9);
        m.Pole(endTable+V(0,.48f,0),endTable+V(0,.57f,0),.59f,.59f,Porcelain,12);
        glow.Oval(endTable+V(0,.78f,0),V(.23f,.24f,.23f),MGold,10,6);
        var desk=p+V(10,0,4);
        m.Box(desk+V(0,.6f,0),V(12,1.2f,2),Ocean);
        m.Box(desk+V(0,1.21f,0),V(12.3f,.08f,2.23f),MStone);
        m.Box(desk+V(0,3.1f,1.17f),V(12,5.97f,.37f),Ocean);
        MWord(glow,desk+V(0,5.25f,.94f),Vector3.back,"SONAR",Mint,.19f);
        for(int i=0;i<2;i++)
        {
            var sample=desk+V(i==0?-2.5f:2.5f,0,0);
            m.Pole(sample+V(0,1.22f,0),sample+V(0,1.61f,0),.89f,.72f,MSteel,12);
            glow.Pole(sample+V(0,1.62f,0),sample+V(0,1.67f,0),.71f,.72f,i==0?Mint:MGold,12);
            if(i==0)
            {
                m.Pole(sample+V(0,1.67f,0),sample+V(.12f,2.45f,.09f),.58f,.39f,C(0x313548),6);
                MBeam(glow,sample+V(.21f,1.8f,-.45f),sample+V(.32f,2.35f,-.23f),.044f,Mint);
            }
            else
            {
                var piece=sample+V(0,2.15f,0);
                m.Box(piece,V(1.22f,.87f,.19f),Brass,Yaw(12));
                glow.Oval(piece+V(0,0,-.098f),V(.22f,.22f,.16f),Mint,8,5);
                for(int s=-1;s<=1;s+=2)for(int j=-2;j<=2;j++)
                    glow.Box(piece+Yaw(12)*V(s*.39f,j*.113f,-.12f),V(.25f,.044f,.025f),MGold,Yaw(12));
            }
            MWord(glow,sample+V(0,.64f,-1.035f),Vector3.back,i==0?"BASALT":"PAGE",MGold,.087f);
            var wave=new BayMesh();
            Vector3 Trace(int k)=>sample+V(k*.107f,3.49f+.49f*Sin(k*.58f)+.21f*Sin(k*1.16f),.83f);
            for(int j=-19;j<19;j++)MBeam(wave,Trace(j),Trace(j+1),.068f,i==0?Mint:MGold);
            wavePlots[i]=wave.Finish("Maris • sample trace",root,signalMaterial,false,false);
            wavePlots[i].gameObject.SetActive(false);
        }
    }


    void CoffeeHouse(BayMesh m,BayMesh glow,BayMesh glass,Vector3 p)
    {
        // Half-open pavilion with a shaded loggia and a folded canvas canopy.
        m.Box(p+V(0,3.3f,10),V(28,6.6f,.56f),Coral);
        m.Box(p+V(0,6.66f,0),V(29,.52f,23),Porcelain);
        for(int s=-1;s<=1;s+=2)
        {
            var foot=p+V(13.76f*s,0,0);
            m.Box(foot+V(0,3.3f,3.37f),V(.49f,6.6f,13),Jade);
            MPanel(glass,foot+V(.31f*s,3.11f,3.5f),Vector3.right*s,12.8f,4.53f,MGlass);
            for(int j=0;j<3;j++)
            {
                var post=p+V(s*(4+j*4.85f),0,-9.7f);
                m.Pole(post,post+V(0,6.65f,0),.31f,.28f,Jade,10);
                Pendant(m,glow,post+V(0,3.5f,1.8f),2.92f);
            }
            FanPalm(m,p+V(12*s,0,-16),11-1.4f*s);
            Sofa(m,p+V(8*s,0,3),Quaternion.identity,Coral);
            for(int i=0;i<3;i++)
            {
                var table=p+V(s*8,0,-1-5.48f*i);
                m.Pole(table,table+V(0,.88f,0),.27f,.14f,Brass,9);
                m.Pole(table+V(0,.88f,0),table+V(0,.96f,0),1.12f,1.12f,Porcelain,14);
                for(int j=-1;j<=1;j+=2)
                {
                    var stool=table+V(j*1.62f,0,0);
                    m.Pole(stool,stool+V(0,.62f,0),.28f,.15f,Brass,8);
                    m.Pole(stool+V(0,.62f,0),stool+V(0,.76f,0),.42f,.46f,Jade,10);
                    var cup=table+V(j*.65f,.965f,0);
                    m.Pole(cup,cup+V(0,.21f,0),.105f,.136f,Coral,10);
                    m.Pole(cup+V(0,.21f,0),cup+V(0,.22f,0),.112f,.109f,Walnut,10);
                }
            }
        }
        for(int i=-14;i<=14;i++)
            m.Box(p+V(i,5.35f,-11.6f),V(.998f,.23f,4.93f),
                i%2==0?Coral:Porcelain,Quaternion.Euler(-19,0,0));
        m.Box(p+V(0,7.68f,-9.8f),V(17,3.01f,.55f),Jade);
        MWord(glow,p+V(0,7.68f,-10.12f),Vector3.back,"CANNA",MGold,.364f);
        MWord(glow,p+V(0,4.94f,9.58f),Vector3.back,"COFFEE",Porcelain,.241f);
        for(int j=-11;j<=11;j++)
        {
            m.Box(p+V(j*1.12f,6.24f,-.1f),V(.16f,.36f,20.2f),Walnut);
            if(Abs(j)<5)continue;
            m.Box(p+V(j*1.12f,3.11f,9.54f),V(.15f,6.22f,.22f),Walnut);
        }
        for(int s=-1;s<=1;s+=2)
        {
            var board=p+V(s*8.31f,3.38f,9.26f);
            m.Box(board,V(4.76f,4.57f,.21f),Brass);
            m.Box(board+V(0,0,-.09f),V(4.53f,4.34f,.16f),Ocean);
            MWord(glow,board+V(0,1.26f,-.2f),Vector3.back,s>0?"BREW":"CAKE",MGold,.14f);
            for(int j=0;j<6;j++)
            {
                float len=1.72f+.56f*Sin(j+4*s);
                m.Box(board+V(-1.72f+len*.5f,.48f-.35f*j,-.19f),V(len,.054f,.03f),Porcelain);
                m.Box(board+V(1.43f,.48f-.35f*j,-.19f),V(.47f,.063f,.03f),Porcelain);
            }
            MarisPot(m,p+V(s*5.54f,0,1.1f),1.43f);
            MarisPot(m,p+V(s*11.56f,0,5.1f),1.7f);
            Pendant(m,glow,p+V(s*3.07f,3.42f,2),3);
            Pendant(m,glow,p+V(s*4.3f,3.96f,2),2.47f);
            for(int j=0;j<11;j++)
            {
                if(j%3==0)continue;
                var flower=p+V(s*(4+j*.82f),5.67f,9.12f);
                m.Pole(flower,flower+V(0,.71f,0),.19f,.25f,Brass,8);
                for(int k=0;k<8;k++)m.Oval(flower+V(.19f*Cos(k),-.22f*k,-.05f*k),V(.29f,.19f,.16f),
                    k%2==0?C(0x92ba4d):C(0x0a8446),6,4);
            }
        }
        // Terrazzo border and a copper espresso machine at the end of the bar.
        Inlay(m,p+V(0,0,-1),6,4);
        for(int i=-8;i<=8;i++)
        for(int j=-6;j<=1;j++)
        {
            var tile=p+V(i*.71f,.021f,j*.71f);
            MStrip(m,tile,Ring(PI*.25f),.23f,.23f,(i+j)%2==0?Jade:Coral);
        }
        Reception(m,glow,p+V(0,0,2),Walnut);
        var machine=p+V(-2.29f,1.14f,2);
        m.Box(machine+V(0,.074f,0),V(1.08f,.14f,.76f),MSteel);
        m.Box(machine+V(0,.43f,.3f),V(1.04f,.7f,.22f),Brass);
        m.Box(machine+V(0,.77f,0),V(1.13f,.39f,.76f),Coral);
        for(int i=-1;i<=1;i++)
        {
            var cup=machine+V(i*.339f,.142f,-.1f);
            m.Pole(cup,cup+V(0,.23f,0),.101f,.136f,Porcelain,10);
            m.Pole(cup+V(0,.32f,0),cup+V(0,.49f,0),.044f,.088f,MSteel,8);
            glow.Oval(cup+V(0,.64f,-.29f),V(.046f,.046f,.018f),Mint,7,4);
        }
        var pastry=p+V(2.17f,1.136f,1.88f);
        m.Pole(pastry,pastry+V(0,.24f,0),.27f,.1f,Brass,10);
        m.Pole(pastry+V(0,.22f,0),pastry+V(0,.28f,0),.62f,.61f,Porcelain,18);
        for(int i=0;i<6;i++)
        {
            var bun=pastry+Ring(i*PI/3)*.34f+V(0,.38f,0);
            m.Oval(bun,V(.136f,.114f,.146f),C(0xf1b266),9,5);
            m.Oval(bun+V(0,.064f,0),V(.123f,.088f,.135f),i%2==0?Coral:Porcelain,9,5);
        }
        for(int i=0;i<3;i++)
        {
            m.Box(p+V(0,1.52f+i*.61f,9.12f),V(10,.12f,1),Walnut);
            for(int k=-7;k<=7;k++)
            {
                var pot=p+V(.61f*k,1.57f+i*.61f,9.1f);
                m.Pole(pot,pot+V(0,.42f,0),.196f,.179f,(k+i)%2==0?Porcelain:Jade,7);
            }
        }
    }
}
