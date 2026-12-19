using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    static float ShoreRoad(float z)=>-1632+5*Sin(.024f*z);
    static void CafeSet(BayMesh m,BayMesh fine,Vector3 p,Color shell,bool menu)
    {
        var dark=C(0x325058);
        m.Pole(p,p+Vector3.up*.73f,.071f,.055f,dark,8);
        m.Pole(p+Vector3.up*.72f,p+Vector3.up*.786f,.574f,.574f,MStone,16);
        for(int s=-1;s<=1;s+=2)
        {
            var q=p+Vector3.right*.822f*s;
            m.Box(q+V(0,.442f,0),V(.43f,.083f,.49f),shell);
            m.Box(q+V(.22f*s,.707f,0),V(.059f,.5f,.48f),shell,Quaternion.Euler(0,0,-s*9));
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
                fine.Pole(q+V(.164f*i,.038f,.198f*j),q+V(.164f*i,.419f,.188f*j),.031f,.031f,dark,6);
            var plate=p+V(.291f*s,.785f,0);
            fine.Pole(plate,plate+.018f*Vector3.up,.114f,.159f,MFrost,12);
            if(menu)
            {
                fine.Oval(plate+V(0,.055f,0),V(.121f,.058f,.08f),C(0xd18138),9,6);
                var drink=plate+V(0,.013f,.229f);
                fine.Pole(drink,drink+V(0,.133f,0),.052f,.073f,MGold,8);
            }
        }
        fine.Pole(p+Vector3.up*.793f,p+Vector3.up*.961f,.059f,.035f,dark);
        fine.Oval(p+Vector3.up*.984f,V(.1f,.122f,.11f),shell,6,4,.23f);
    }

    void Deco(int id)
    {
        bool hotel=id==0 || id==3 || id==5;
        var t=CoastFrame(decoName[id],V(decoX[id],5.12f,decoZ[id]),90);
        var m=new BayMesh();var trim=new BayMesh();var windows=new BayMesh();
        var glass=new BayMesh();var neon=new BayMesh();
        var stucco=C(decoPaint[id]);var tile=C(0xf5eacf);var coral=C(0xdc6657);
        var green=C(0x187677);var accent=id%2==0?green:coral;
        var metal=C(0x986051);var ink=C(0x1e3446);
        var glow=C(MNeon[id%5]);
        int stories=hotel?4+id%3:1+id%2;
        float crown=4.81f+3.54f*stories;
        // Colonnades shelter an open sea-to-rail breezeway. Glazed bays
        // on both sides share their actual reception desks with the street.
        m.Box(V(0,-.074f,3.8f),V(36.2f,.18f,14.1f),tile);
        for(int s=-1;s<=1;s+=2)
        {
            var wing=V(s*10,2.29f,0);
            m.Box(wing+V(0,0,10.64f),V(16,4.68f,.28f),stucco);
            m.Box(V(s*17.92f,2.29f,5.34f),V(.24f,4.68f,10.66f),tile);
            m.Box(V(s*2,2.29f,9.411f),V(.26f,4.68f,2.47f),stucco);
            // Open the middle of the breezeway directly into each reception
            // lounge. Fluted end posts support the room above the opening.
            for(int post=0;post<2;post++)
            {
                var baseAt=V(s*2,.022f,2.82f+5.46f*post);
                m.Pole(baseAt,baseAt+Vector3.up*4.514f,.171f,.171f,stucco,10);
                for(int j=0;j<9;j++)
                {
                    var q=baseAt+.16f*Ring(j*PI*2/9);
                    trim.Pole(q,q+Vector3.up*4.49f,.029f,.029f,tile,5);
                }
            }
            trim.Box(V(s*1.84f,.409f,9.411f),V(.12f,.719f,2.442f),accent);
            trim.Box(V(s*1.84f,3.997f,9.411f),V(.18f,.226f,2.442f),tile);
            for(int j=0;j<3;j++)
                neon.Box(V(s*1.859f,3.6f+j*.092f,9.411f),V(.062f,.03f,2.36f),MGold);
            Words.Sign(t,V(s*1.85f,2.151f,9.411f),90*s,.328f,hotel?"LOBBY":"CAFÉ",hotel?"大堂":"咖啡吧");
            for(int j=0;j<=4;j++)
            {
                float lane=(2.12f+3.92f*j)*s;
                m.Box(V(lane,2.29f,.06f),V(.27f,4.66f,.29f),tile);
                if(j>0)continue;
                m.Pole(V(lane,0,-2.61f),V(lane,4.55f,-2.61f),.219f,.175f,stucco,10);
            }
            glass.Face(wing+V(-7.87f,-2.24f,0),wing+V(7.87f,-2.24f,0),wing+V(7.87f,2.11f,0),wing+V(-7.87f,2.11f,0),MFrost);
            Block(t,wing,V(15.83f,4.53f,.062f));
            trim.Box(wing+V(0,.62f,0),V(15.91f,.083f,.13f),metal);
            m.Box(wing-V(0,2.031f,0),V(15.94f,.512f,.34f),stucco);
            for(int j=0;j<28;j++)
            {
                float x=(2.3f+j*.563f)*s;
                var hue=j%2==0?accent:tile;
                trim.Box(V(x,3.299f,-1.108f),V(.567f,.123f,2.42f),hue,Quaternion.Euler(-15,0,0));
                trim.Box(V(x,2.798f,-2.272f),V(.567f,.426f,.103f),hue);
                trim.Oval(V(x,2.595f,-2.27f),V(.283f,.136f,.054f),hue,8,4);
            }
            for(int j=0;j<3;j++)
            {
                var table=V(s*(5.16f+j*4.67f),.022f,-1.54f);
                CafeSet(m,trim,table,accent,j!=1);
                var pend=V(s*(5.5f+j*4.6f),2.91f,4.22f);
                trim.Pole(pend,pend+Vector3.up*1.84f,.023f,.019f,metal);
                neon.Oval(pend,V(.21f,.31f,.21f),MGold,10,6);
                trim.Pole(pend+V(0,.1f,0),pend+V(0,.446f,0),.42f,.12f,accent,10);
                if(s<0 || !hotel)CafeSet(m,trim,table+V(0,0,5.72f),stucco,true);
                if(id==4)
                {
                    var shelf=V(s*(5.16f+j*4.67f),0,9.71f);
                    m.Box(shelf+V(0,1.21f,0),V(4.36f,2.42f,.47f),metal);
                    for(int row=0;row<5;row++)
                    for(int k=-9;k<=9;k++)
                        trim.Box(shelf+V(k*.206f,.292f+row*.448f,-.238f),V(.184f,.297f+.072f*Sin(k+row),.128f),C(decoPaint[(k+15*row+12)%6]));
                }
            }
            if(id!=4 && (s>0 || !hotel))
            {
                var counter=V(s*9.58f,.547f,7.26f);
                m.Box(counter,V(8.8f,1.093f,.92f),accent);
                trim.Box(counter+V(0,.599f,0),V(8.97f,.12f,1.08f),tile);
                for(int i=0;i<41;i++)trim.Box(counter+V(i*.21f-4.2f,0,-.464f),V(.083f,.89f,.051f),metal);
                trim.Box(counter+V(1.5f,.816f,0),V(.631f,.42f,.131f),ink);
                Words.Sign(t,V(s*9.58f,2.63f,10.457f),0,.76f,hotel?"RECEPTION":"CAFÉ",hotel?"前 台":"咖啡吧");
            }
            if(s<0 && hotel)
            {
                var divan=V(-10,.338f,8.3f);
                m.Box(divan,V(7,.574f,1.22f),metal);
                trim.Box(divan+V(0,.315f,.49f),V(7,.73f,.25f),green);
                for(int k=-3;k<=3;k++)trim.Oval(divan+V(k*.971f,.317f,0),V(.67f,.156f,.54f),stucco);
            }
            var pot=V(s*16.54f,0,8.4f);
            m.Pole(pot,pot+V(0,.72f,0),.356f,.53f,accent,12);
            FanPalm(trim,pot+Vector3.up*.57f,2.78f);
            // One loading shutter in the rear alley with a louvred transom.
            trim.Box(V(s*8.6f,1.644f,10.83f),V(5.7f,3.28f,.098f),MSteel);
            for(int j=0;j<19;j++)
                trim.Box(V(s*8.6f,.161f+j*.163f,10.909f),V(5.53f,.128f,.043f),C(0x6a8887));
            for(int j=0;j<stories;j++)
            {
                var slab=V(9.7f*s,4.81f+3.54f*j,.554f);
                float lip=hotel && j%3!=2?1.38f:.45f;
                m.Box(slab+V(0,1.74f,5.22f),V(16.14f,3.56f,10.43f),Color.Lerp(stucco,tile,.043f*j));
                trim.Box(slab,V(16.21f,.264f,lip*2),tile);
                for(int k=0;k<4;k++)
                {
                    var bay=slab+V(s*(k-1.5f)*3.74f,1.51f,-.037f);
                    bool lit=(j*17+k*11+s+id+7)%4==0;
                    (lit?neon:windows).Box(bay,V(2.96f,2.37f,.124f),lit?C(0xffcd95):MGlass);
                    trim.Box(bay+V(0,0,-.069f),V(.079f,2.4f,.121f),metal);
                    trim.Box(bay+V(0,1.22f,-.124f),V(3.34f,.14f,.36f),tile);
                    if(lip>1)
                    {
                        var d=bay+V(0,-.788f,-lip+.11f);
                        trim.Box(d,V(3.54f,1.02f,.12f),tile);
                        trim.Box(d+V(0,.516f,0),V(3.62f,.098f,.18f),accent);
                        trim.Box(d+V(0,-.18f,-.078f),V(3.26f,.208f,.06f),stucco);
                        if(k==3)trim.Oval(d+V(0,.486f,.19f),V(1.38f,.32f,.231f),C(0x46813d),11,6,.17f);
                    }
                }
                // Round endcaps cast a stepped shadow on the slab.
                var cap=slab+V(s*6.3f,0,.91f);
                trim.Pole(cap,cap+V(0,.261f,0),lip+1.21f,lip+1.21f,tile,18);
            }
        }
        // Faceted salt-and-pepper mosaic set into the shaded passage.
        for(int j=0;j<16;j++)
        {
            float a=j*PI/8;
            var axis=Ring(a);
            var across=Ring(a+.5f*PI)*.154f;
            var p=V(0,.033f,4.95f);
            trim.Face(p+axis*.18f,p+axis*.51f+across,p+axis*(j%2==0?1.29f:.969f),p+axis*.51f-across,j%2==0?green:coral);
        }
        m.Box(V(0,4.597f,4),V(36,.32f,14.44f),tile);
        m.Box(V(0,(crown+5)*.5f,5.5f),V(5,crown-4,11),stucco);
        for(int j=-2;j<=2;j++)
        {
            float h=crown-2-Abs(j)*1.12f;
            trim.Box(V(j*.806f,4.8f+h*.5f,-.46f),V(.636f,h,.94f),tile);
            neon.Box(V(j*.806f,5+h*.5f,-.97f),V(.088f,h-.77f,.13f),glow);
        }
        trim.Box(V(0,4.14f,-3.211f),V(15.61f,1.53f,.39f),green);
        Words.Sign(t,V(0,4.14f,-3.42f),0,1.15f,decoName[id],decoZh[id]);
        for(int k=0;k<270;k++)
        {
            float x=Sin(k*573.13f)*1.96f,z=-3.13f+Repeat(91.431f*k,12.81f);
            trim.Box(V(x,.021f,z),V(.03f+.032f*Cos(k),.007f,.041f),k%2==0?stucco:green,Yaw(k*178));
        }
        SideApartments(m,trim,neon,windows,stories,stucco,accent);
        m.Finish("Lime stucco and terrazzo",t,paint,true);
        trim.Finish("Scalloped canopies",t,paint);
        glass.Finish("Sea-facing lobby",t,clubGlazing,false,false);
        windows.Finish("Balcony doors",t,metroGlass,false,false);
        neon.Finish("Amber sconces",t,metroLights,false,false);
    }

    void Signature()
    {
        var shader=Resources.Load<Shader>("Starling");
        clubGlazing=new Material(shader);runoff=new Material(shader);
        Club();
        var street=new BayMesh();var metal=new BayMesh();var puddles=new BayMesh();
        var signs=new BayMesh();
        for(int i=0;i<6;i++)
        {
            Deco(i);
            float z=decoZ[i],corner=decoX[i];
            float gap=i==2?5.01f:4.57f;
            for(int s=-1;s<=1;s+=2)
            {
                var p=V(corner-gap,5.101f,z+16.46f*s);
                if(p.x-ShoreRoad(p.z)>6.7f)
                {
                    FanPalm(metal,p,8.5f+3.34f*Cos(i*3.5f+s));
                    street.Pole(p,p+Vector3.up*.4f,.84f,.94f,MStone,11);
                }
                var d=V(ShoreRoad(z+s*11)+5.121f,5.17f,z+s*11);
                metal.Box(d,V(.597f,.015f,1.422f),MSteel);
                for(int j=-6;j<=6;j++)
                    metal.Box(d+V(0,.009f,j*.106f),V(.541f,.017f,.042f),MStone);
                if(i==0 || i==1)continue;
                MLamp(metal,signs,V(ShoreRoad(z+s*8)+7.27f,5.09f,z+s*8),Vector3.right);
            }
            for(int j=0;j<13;j++)
            {
                float a=z-19.5f+j*3;
                Vector3 G(float u,float s)=>V(ShoreRoad(u)+s*5.334f,5.174f,u);
                puddles.Face(G(a,-1),G(a+3,-1),G(a+3,1),G(a,1),MStone);
            }
        }
        // Shade and street furniture in the wider gap beside the railway.
        foreach(float z in new[]{-168f,-316})
        {
            var p=V(-1614,5.1f,z);
            street.Box(p+V(0,.457f,0),V(.587f,.22f,4.06f),MStone);
            street.Box(p+V(0,3.367f,0),V(3.31f,.29f,5.88f),C(0x127072));
            for(int s=-1;s<=1;s+=2)
                street.Box(p+V(.52f,1.63f,s*2.35f),V(.13f,3.27f,.157f),MSteel);
            Words.Sign(root,p+V(-1.681f,3.38f,0),90,.24f,"12    /    NORTH BEACH","12 路    /    北滩");
            for(int j=-6;j<=6;j++)metal.Box(V(ShoreRoad(z)+.829f*j,5.177f,z),V(.426f,.026f,3.64f),MStone);
        }
        var stand=V(-1622.6f,5.113f,-87);
        street.Box(stand+V(0,.777f,0),V(.28f,1.552f,1.684f),C(0x156061));
        metal.Box(stand+V(0,1.508f,0),V(.467f,.219f,1.756f),MGold);
        metal.Box(stand+V(0,.107f,0),V(.421f,.212f,1.748f),MSteel);
        for(int j=0;j<3;j++)
            metal.Box(stand+V(-.138f,.346f+j*.115f,0),V(.033f,.032f,1.57f),MGold);
        Words.Sign(root,stand+V(.153f,.978f,0),-90,.236f,"SOLANA","晴湾旅馆");
        Words.Sign(root,stand+V(-.256f,1.013f,0),90,.216f,"COAST RUN","海岸试车");
        var van=new BayMesh();
        van.Box(V(0,1.18f,-.66f),V(2.04f,1.956f,3.745f),C(0xf7c982));
        van.Box(V(0,.811f,1.88f),V(2.077f,1.01f,1.922f),C(0x199d87));
        van.Box(V(0,1.511f,1.714f),V(1.956f,.713f,1.494f),MGlass);
        van.Box(V(0,1.912f,1.71f),V(2.011f,.148f,1.561f),MStone);
        for(int i=0;i<4;i++)
        {
            var p=V(i%2==0?-1:1,.368f,i<2?1.829f:-1.723f);
            van.Pole(p-V(.11f,0,0),p+V(.11f,0,0),.381f,.381f,MSteel,14);
        }
        coastCourier=van.Finish("Early shift bakery van",root,paint,true);
        coastCourier.position=V(-1604,5.136f,-118);
        Words.Sign(coastCourier,V(-1.037f,1.47f,-.64f),90,.319f,"FRESH BREAD","每日面包");

        street.Finish("Canopy stops",root,paint,true);
        metal.Finish("Grilles and crossing lines",root,paint,false,false);
        signs.Finish("Ocean road lamps",root,metroLights,false,false);
        puddles.Finish("Saltwater runoff",root,runoff,false,false);
        Canal();
        Boulevard();
    }

    void Canal()
    {
        var tree=new BayMesh();var pier=new BayMesh();
        for(int i=0;i<8;i++)
        {
            var p=V(-1824.7f,4.94f,-812+i*13.6f);
            if(i%4==1 || i%4==2)p.x+=1.24f;
            FanPalm(tree,p,8.39f+2.114f*Cos(i*4.03f));
        }
        for(int s=-1;s<=1;s+=2)
        {
            var c=V(-1721,.115f,-762+s*39);
            pier.Oval(c-Vector3.up*5.331f,V(14,6.142f,12),C(0xb29a67),17,8,.22f);
            for(int j=0;j<9;j++)
            {
                var p=c+Ring(1.38f*j)*Sqrt(j)*3.417f;
                var tip=p+V(0,3.78f+1.69f*Sin(j*8),0);
                for(int k=0;k<5;k++)
                    tree.Pole(p+Ring(k*2.2f)*1.88f-Vector3.up*.66f,tip,.063f,.128f,C(0x634232),6);
                tree.Oval(tip,V(3.58f,2.11f,2.73f),C(j%2==0?0x366b59:0x508647),9,6,.294f,.09f);
            }
        }
        // Retaining walls and boat houses follow the dredged canal. Lanterns
        // on alternating piers lead back to the gated marina after sunset.
        var lamps=new BayMesh();
        for(int i=0;i<3;i++)
        {
            float z=-801+39*i;
            var quay=V(-1809,4.975f,z);
            pier.Box(quay+V(0,-3.042f,0),V(3.46f,6.07f,22.5f),C(0xb5906f));
            pier.Box(quay+V(0,.013f,0),V(3.82f,.209f,22.66f),MStone);
            pier.Box(quay+V(-3.562f,-4.57f,0),V(4.08f,.498f,10.79f),C(0xc18b5a));
            for(int j=-2;j<=2;j++)
            {
                var post=quay+V(-1.81f,.12f,j*5.33f);
                pier.Pole(post-V(0,5.6f,0),post+Vector3.up*.633f,.221f,.216f,MSteel,7);
                lamps.Oval(post+Vector3.up*.705f,V(.183f,.23f,.183f),MGold);
                var shrub=quay+V(2.56f,.47f,j*4.03f);
                tree.Oval(shrub,V(1.26f,1.248f,2.18f),C(j%2==0?0x34714b:0x578743),10,6,.142f,.084f);
            }
            for(int j=0;j<11;j++)
            {
                var pos=quay+V(-2.541f-.211f*j,-.214f-j*.403f,3.92f);
                pier.Box(pos,V(1.08f,.39f,2.21f),MStone);
            }
            var dock=quay+V(-4.98f,-4.69f,-.934f);
            pier.Oval(dock,V(.968f,.59f,2.67f),C(0xf8f0d3),14,6);
            pier.Oval(dock+Vector3.up*.33f,V(.808f,.388f,2.14f),MGlass,14,6);
            for(int k=-1;k<=1;k+=2)
            {
                var path=V(-1787,5.03f,z+k*14.19f);
                pier.Box(path,V(43.49f,.147f,1.84f),MStone);
                for(int n=0;n<5;n++)
                    tree.Oval(path+V(8.16f*(n-2),.515f,1.74f*k),V(4.28f,.921f,1.56f),C(0x397845),8,4,.125f,.064f);
            }
        }
        for(int j=0;j<18;j++)
        {
            var point=V(-1822.3f,4.9f,-813+j*5.72f);
            pier.Box(point-V(0,2.98f,0),V(1.47f,6.09f,5.74f),C(0xab9277));
            pier.Box(point+V(0,.151f,0),V(1.752f,.14f,5.729f),MStone);
            if(j%3==0)
            {
                pier.Pole(point,point+Vector3.up*1.33f,.159f,.116f,MSteel,8);
                lamps.Oval(point+Vector3.up*1.341f,V(.168f,.204f,.168f),MFrost);
            }
            else tree.Oval(point+V(-.91f,.59f,0),V(.544f,.596f,2.62f),C(0x47833d),10,6,.09f,.08f);
        }
        // The vacant northern tip is a shelterbelt of palms, framing the
        // western skyline without obstructing views of the causeway.
        for(int i=0;i<20;i++)
        {
            var p=Ground(-1847+77*Sin(i*17.22f),-677+18*Cos(4*i));
            if(p.y<2.6f || p.z< -684)continue;
            FanPalm(tree,p,7.1f+i%9);
            tree.Oval(p+Vector3.up,V(3.48f,1.74f,3.13f),C(0x548a47),9,6,.186f,.112f);
        }
        lamps.Finish("Canal night lanterns",root,metroLights,false,false);
        tree.Finish("Buttonwood and red mangrove",root,paint);
        pier.Finish("Salt cays",root,paint,true);
        for(int i=0;i<3;i++)
        {
            var yacht=new BayMesh();
            var hull=C(i==0?0x354b62:i==1?0xcc5747:0x237e7a);
            yacht.Oval(V(0,.133f,0),V(1.376f,.718f,4.44f),hull,16,8);
            yacht.Oval(V(0,.466f,0),V(1.408f,.385f,4.563f),MStone,18,6);
            yacht.Box(V(0,1.044f,-.108f),V(1.929f,.53f,2.486f),MGlass,Quaternion.Euler(4,0,0));
            yacht.Box(V(0,1.462f,-.591f),V(2.17f,.24f,3.12f),MStone);
            yacht.Pole(V(0,1.49f,-.529f),V(0,2.432f,-.817f),.071f,.057f,MSteel);
            canalBoats[i]=yacht.Finish("Channel pilot",root,paint);
        }
    }

    public void SignatureTick(Vector3 player,float now,float hour,float rain)
    {
        if(!coastCourier)return;
        bool delivery=hour>5 && hour<10;
        if(delivery!=coastCourier.gameObject.activeSelf && (coastCourier.position-player).sqrMagnitude>49)
            coastCourier.gameObject.SetActive(delivery);
        runoff.SetFloat("_Wet",Max(rain,Range(hour,15.6f,16.2f,.48f)));
        for(int i=0;i<3;i++)
        {
            float phase=now*(.076f+i*.012f)+i*PI*.87f;
            float home=Range(hour,18.6f,23,1.8f);
            Vector3 p=i==0?V(-1715+21*Sin(phase),0,-765+15*Cos(phase)):
                V(-1803-i*13+22*Sin(phase),0,-522+47*Cos(phase));
            if(i>0)p=Vector3.Lerp(p,V(-1815-i*8,0,-493),home);
            p.y=.079f*Sin(3*phase);
            canalBoats[i].SetPositionAndRotation(p,Yaw(90+phase*Rad2Deg));
        }
    }
}
