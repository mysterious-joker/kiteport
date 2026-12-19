using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    Material clubGlazing,runoff;
    Transform coastCourier;
    readonly Transform[] canalBoats=new Transform[3];
    static readonly float[] decoZ={-88,-135,-200,-271,-345,-402};
    static readonly float[] decoX={-1617,-1615,-1614,-1617,-1618,-1615};
    static readonly int[] decoPaint={0xea988b,0x6ecdbd,0xf5d584,0x98c8e9,0xea9db8,0x99d9ca};
    static readonly string[] decoName={"SOLANA","MONSOON","CITRUS","AQUILA","COQUINA","TIDELINE"};
    static readonly string[] decoZh={"晴湾旅馆","季风冰室","香橙小馆","天鹰酒店","贝壳书屋","潮痕旅馆"};

    void AppendCoastRoofs(System.Collections.Generic.List<Bounds> list)
    {
        list.Add(new Bounds(V(-1825,3.58f,-465),V(20,5.4f,15.78f)));
        list.Add(new Bounds(V(-1816,3.34f,-439.34f),V(9.8f,2.54f,6.3f)));
        list.Add(new Bounds(V(-1866,9,-763),V(28,8,44)));
        for(int i=0;i<6;i++)list.Add(new Bounds(V(decoX[i]+5.4f,7.55f,decoZ[i]),V(10.8f,5,36)));
    }

    Transform CoastFrame(string label,Vector3 origin,float rotation)
    {
        var t=new GameObject(label).transform;
        t.SetParent(root,false);t.SetLocalPositionAndRotation(origin,Yaw(rotation));return t;
    }
    static void Ribbon(BayMesh m,Vector3 p,float radius,float size,Color c)
    {
        for(int k=0;k<64;k++)
            m.Pole(p+Ring(k*PI/32)*radius,p+Ring((k+1)*PI/32)*radius,size,size,c,5);
    }

    void Club()
    {
        // The road runs along the canal. Keep the open volume between displays
        // clear for a full walking and camera orbit around even the long saloon.
        var t=CoastFrame("Starling Motor Club",V(-1852,5.15f,-763),-90);
        var stone=new BayMesh();var inlay=new BayMesh();var light=new BayMesh();
        var glass=new BayMesh();var floor=new BayMesh();
        var chalk=C(0xeee4d2);var bronze=C(0xb68057);var shale=C(0x213344);var oak=C(0x86452c);
        floor.Box(V(0,-.18f,14),V(44,.36f,28),C(0x827a73));
        floor.Box(V(0,-.181f,-5.7f),V(48,.34f,11.42f),C(0xb9aba1));
        floor.Finish("Delivery lane • limestone",t,paint,true).gameObject.layer=TerrainLayer;
        for(int i=-9;i<=9;i++)inlay.Box(V(i*2.3f,.003f,14),V(.009f,.006f,28),chalk);
        for(int i=0;i<13;i++)inlay.Box(V(0,.004f,i*2.3f),V(44,.006f,.009f),chalk);
        for(int i=0;i<3;i++)
        {
            Vector3 p=i==0?V(0,0,13):V(i==1?-13:13,0,9);
            float r=i==0?5.39f:4.44f;
            stone.Pole(p,p+Vector3.up*.097f,r+.13f,r,shale,60);
            Ribbon(light,p+Vector3.up*.1f,r-.109f,.025f,MGold);
            Ribbon(inlay,p+Vector3.up*.1f,r-.23f,.018f,bronze);
            var lamp=p+Vector3.up*6.75f;
            Ribbon(light,lamp,r-.44f,.071f,MFrost);
            Ribbon(inlay,lamp+Vector3.up*.12f,r-.44f,.109f,shale);
            for(int j=0;j<4;j++)
            {
                var a=lamp+Ring(j*PI*.5f)*(r-.44f);
                inlay.Pole(a,a+Vector3.up*1.31f,.024f,.024f,shale,6);
            }
            for(int k=0;k<15;k++)
            {
                float a=2*PI*k/15;
                var toe=p+Ring(a)*(r-.16f)+V(0,.109f,0);
                inlay.Pole(toe,toe-Ring(a)*.11f,.014f,.014f,bronze);
            }
        }
        stone.Box(V(0,8.24f,13),V(47,.51f,34),shale);
        light.Box(V(0,8.33f,-4),V(47,.045f,.034f),MGold);
        for(int i=0;i<31;i++)
            inlay.Box(V(0,7.91f,-3.4f+i*1.069f),V(46,.13f,.114f),bronze);
        for(int s=-1;s<=1;s+=2)
        {
            var w=V(s*12,4,0);
            glass.Face(w+V(-10,-4,0),w+V(-10,4,0),w+V(10,4,0),w+V(10,-4,0),MFrost);
            Block(t,w,V(20,8,.11f));
            stone.Box(V(22*s,4,14),V(.24f,8,28),shale);
            for(int j=0;j<=5;j++)stone.Box(V(s*(2+j*4),4,0),V(.105f,8,.16f),bronze);
            stone.Box(V(s*12,4.75f,0),V(20,.095f,.16f),bronze);
            inlay.Box(V(s*12,1.048f,-.024f),V(20,.027f,.04f),chalk);
            for(int j=0;j<26;j++)
            {
                var p=V(21.81f*s,4.2f,j+.5f);
                inlay.Box(p,V(.33f,7.6f,.36f),oak,Yaw(-27*s));
                if(j%5==0)light.Box(p-V(s*.244f,0,0),V(.066f,7.32f,.043f),MGold);
            }
            stone.Pole(V(s*2.05f,0,-2.37f),V(s*2.05f,8,-2.37f),.182f,.174f,shale,12);
            for(int j=0;j<3;j++)
                inlay.Box(V(s*(8+4.2f*j),.005f,-6),V(.09f,.01f,6.4f),chalk);
            var pot=V(s*20,0,-2);
            stone.Pole(pot,pot+Vector3.up,.74f,.99f,shale,16);
            FanPalm(inlay,pot+.7f*Vector3.up,4.55f);
            // Lounge with a window seat and floating drinks table.
            var sofa=V(s*16,.26f,22);
            stone.Box(sofa,V(5.8f,.39f,1.22f),oak);
            stone.Box(sofa+V(0,.54f,.55f),V(5.8f,.86f,.22f),chalk);
            for(int j=-2;j<=2;j++)
                inlay.Oval(sofa+V(j*1.12f,.238f,0),V(.683f,.11f,.602f),chalk,14,7);
            var table=sofa-V(0,.26f,2.04f);
            stone.Pole(table,table+Vector3.up*.52f,.81f,.946f,shale,18);
            inlay.Pole(table+Vector3.up*.52f,table+Vector3.up*.58f,1,1,bronze,18);
            FanPalm(inlay,V(19.8f*s,0,18),5.03f);
            inlay.Box(V(s*5.8f,2,-.085f),V(.09f,.21f,.11f),bronze);
        }
        stone.Box(V(0,5.9f,-2.61f),V(29,1.91f,.42f),shale);
        Words.Sign(t,V(0,5.88f,-2.836f),0,1.13f,"S T A R L I N G    /    M O T O R   C L U B","椋 鸟 岛    /    汽 车 会 所");
        Words.Sign(t,V(-13,1.73f,-.05f),0,.32f,"DELIVERY","交车区");
        stone.Box(V(0,4,28),V(44,8,.44f),shale);
        // A backlit, inlaid fan spans the reception desk.
        var star=V(0,2.1f,27.69f);
        for(int i=-32;i<=32;i++)
        {
            float a=i*PI/76;
            Vector3 Ray(float r)=>star+V(1.82f*Sin(a),Cos(a),0)*r;
            var l=i%4==0?light:inlay;
            l.Pole(Ray(1.14f),Ray(4.2f+.62f*Cos(a*6)),.021f,.063f,i%4==0?MGold:bronze,6);
        }
        stone.Box(V(0,.531f,23.16f),V(8,1.062f,1.1f),oak);
        stone.Box(V(0,1.097f,23.16f),V(8.36f,.105f,1.33f),chalk);
        light.Box(V(0,.909f,22.594f),V(7.91f,.033f,.031f),MGold);
        for(int j=0;j<45;j++)inlay.Box(V((j-22)*.173f,.55f,22.594f),V(.055f,.67f,.041f),bronze);
        inlay.Box(V(-1.58f,1.35f,23.16f),V(.79f,.4f,.06f),shale);
        stone.Finish("Fluted walls and lounge",t,paint,true);
        inlay.Finish("Brushed bronze details",t,paint);
        light.Finish("Ribbon lighting",t,metroLights,false,false);
        glass.Finish("Canal windows",t,clubGlazing,false,false);
    }

    void SkyParking()
    {
        var steel=new BayMesh();var towers=new BayMesh();var road=new BayMesh();
        var light=new BayMesh();var windows=new BayMesh();var paintLines=new BayMesh();
        var slate=C(0x3f5064);
        Vector3 start=V(-1409,5.049f,-840),top=V(-1409,23.1f,-912);
        Quaternion q=Quaternion.LookRotation(top-start);
        // Single continuous approach, no vertical curb at either end.
        road.Face(start+Vector3.left*8,start+Vector3.right*8,top+Vector3.right*8,top+Vector3.left*8,slate);
        road.Box(V(-1386,22.84f,-931),V(82,.52f,38),slate);
        road.Finish("Skyline • approach and roof",root,paint,true).gameObject.layer=TerrainLayer;
        for(int s=-1;s<=1;s+=2)
        {
            var mid=(start+top)*.5f;
            steel.Box(mid+V(7.85f*s,.456f,0),V(.38f,.95f,(start-top).magnitude),MStone,q);
            light.Box(mid+V(7.61f*s,.79f,0),V(.1f,.11f,(start-top).magnitude),MGold,q);
            var p=V(-1386+40.8f*s,23.61f,-931);
            steel.Box(p,V(.37f,1.04f,38),MStone);
            if(s==1)steel.Box(V(-1386,23.61f,-949.8f),V(81,1.04f,.39f),MStone);
            for(int i=0;i<4;i++)
            {
                var pier=Vector3.Lerp(start,top,.27f+i*.21f)+V(5.1f*s,0,0);
                steel.Pole(V(pier.x,5,pier.z),pier,.67f,.83f,MSteel,10);

            }
        }
        steel.Box(V(-1373,23.61f,-912.2f),V(56,1.04f,.42f),MStone);
        steel.Box(V(-1422,23.61f,-912.2f),V(10,1.04f,.42f),MStone);
        for(int j=0;j<14;j++)
        {
            float x=-1398+j*3.86f;
            paintLines.Box(V(x,23.117f,-945),V(.13f,.016f,8),MStone);
            if(j<6)paintLines.Box(Vector3.Lerp(start,top,(j+.5f)/6)+V(0,.023f,0),V(.15f,.019f,5),MGold,q);
        }
        for(int i=0;i<5;i++)
        {
            var c=V(-1386,5.1f+3.57f*i,-931);
            steel.Box(c,V(82,.36f,38),MStone);
            for(int j=-4;j<=4;j++)steel.Box(c+V(9.84f*j,1.79f,0),V(.7f,3.61f,36),MSteel);
            light.Box(c+V(0,-.18f,18.51f),V(81,.08f,.084f),MGold);
        }
        steel.Box(V(-1409,10.92f,-844),V(18,1.94f,.36f),MSteel);
        for(int s=-1;s<=1;s+=2)steel.Box(V(-1409+8.53f*s,8,-844),V(.41f,6.2f,.33f),MSteel);
        Words.Sign(root,V(-1409,10.87f,-843.79f),180,1.34f,"P   /   BAY TERRACE","停车场   /   海湾露台");
        for(int i=0;i<3;i++)
        {
            var c=i==0?V(-1423,5,-880):i==1?V(-1372,5,-876):V(-1332,5,-900);
            float w=i==0?10:44-i*5,d=i==2?71:53;
            int levels=i==0?15:i==1?26:19;
            towers.Box(c+V(0,levels*1.83f,0),V(w-.32f,levels*3.66f,d-.34f),MSteel);
            for(int j=0;j<levels;j++)
            {
                var baseAt=c+V(0,j*3.66f,0);
                windows.Box(baseAt+V(0,1.83f,0),V(w,3.56f,d),C(MFacade[(i*2)%6]));
                towers.Box(baseAt,V(w+(j%3==0?1:.41f),.24f,d+.65f),C(0xb5c3cb));
                for(int k=0;k<6;k++)
                {
                    var p=baseAt+V(w*.5f+.04f,1.81f,d*((k+.5f)/6f-.5f));
                    towers.Box(p,V(.13f,3.65f,.18f),MSteel);
                    if((k+3*j)%7==0)light.Box(p+V(0,.44f,1.85f),V(.065f,.69f,2.6f),MGold);
                }
            }
        }
        // Overlook bays stop short of the east-west circulation aisle. The
        // panel beside the ramp is visible both from the driver's seat and sky.
        for(int i=0;i<11;i++)
        {
            float z=-945+3.02f*i;
            var at=V(-1420.95f,23.12f,z);
            paintLines.Box(at,V(9.22f,.019f,.091f),MStone);
            if(i<10)
            {
                var curb=V(-1424.22f,23.22f,z+1.51f);
                steel.Box(curb,V(.26f,.186f,1.66f),MStone);
                for(int j=-2;j<=2;j++)paintLines.Box(curb+V(0,.10f,j*.283f),V(.255f,.015f,.118f),MGold);
            }
        }
        for(int s=-1;s<=1;s+=2)
        {
            var a=V(-1409,23.128f,-929);
            paintLines.Box(a+V(1.044f*s,0,.833f),V(.242f,.017f,2.868f),MGold,Yaw(51.45f*s));
            for(int i=0;i<3;i++)
            {
                var p=V(-1386+s*39.33f,23.105f,-946+14*i);
                MLamp(steel,light,p,Vector3.right*s);
                steel.Box(p,V(1.61f,1.101f,1.62f),MSteel);
            }
        }
        paintLines.Box(V(-1409,23.123f,-926.31f),V(.32f,.022f,5.2f),MGold);
        light.Box(V(-1426.6f,23.91f,-931),V(.094f,.081f,37.8f),MFrost);
        Words.Sign(root,V(-1426.54f,23.644f,-924),-90,.41f,"BAY TERRACE    /    06","海湾露台    /    六楼");
        towers.Finish("Spinnaker financial district",root,paint,true);
        windows.Finish("Canted curtain walls",root,metroGlass,false,false);
        steel.Finish("Terrace parapets",root,paint,true);
        light.Finish("Pavilion lights",root,metroLights,false,false);
        paintLines.Finish("Parking and ramp markings",root,paint,false,false);
    }
}
