using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

sealed partial class WinterVista
{
    public readonly Transform[,] signal=new Transform[2,3];
    public Transform mugs;
    public static Vector3 Run(float x)
    {
        float z=BayIsland.SnowLine(x);
        return Ground(x,z);
    }

    void Camp()
    {
        // Three-sided canvas windbreak. The horn and the vanes are visible
        // from the approach as silhouettes in front of the luminous arch.
        var pole=Horn;
        foreach(int side in sides)
        {
            var p=pole+V(side*4.4f,0,0);
            foreach(int s in sides)
            {
                var foot=p+V(0,0,s*3);
                var peak=foot+up*3.45f;
                m.Pole(foot,peak,.116f,.087f,wood);
                m.Pole(peak,pole+V(0,4.53f,s*3),.09f,.12f,gold);
                m.Pole(peak,foot+V(side*1.56f,0,s*1.25f),.022f,.026f,crimson,5);
                Stop(foot+up*1.68f,V(.24f,3.41f,.25f));
            }
            var q=Quaternion.Euler(0,0,-side*15);
            m.Box(pole+V(2.38f*side,3.99f,0),V(5.08f,.17f,7.5f),crimson,q);
            m.Box(pole+V(2.38f*side,4.13f,0),V(5.08f,.14f,7.5f),snow,q);
            Stop(pole+V(2.38f*side,4,0),V(5.08f,.31f,7.5f),q);
            m.Box(p+up*1.48f,V(.089f,3.3f,6.01f),rust);
            Stop(p+up*1.48f,V(.089f,3.3f,6.01f));
            // The windward side is waxed cloth with doubled seams, toggles and
            // a ventilated, buttoned storm flap. No collision moves.
            var outside=p+V(.067f*side,0,0);
            m.surface=FinishID.Linen;
            for(int j=-3;j<=3;j++){
                var seam=outside+V(0,0,j*.91f);
                m.Box(seam+up*1.65f,V(.032f,3.29f,.098f),crimson);
                for(int k=0;k<10;k++){
                    var dot=seam+V(.027f*side,.136f+.31f*k,0);
                    m.Pole(dot,dot+up*.062f,.009f,.009f,linen,4);
                }
            }
            m.Box(outside+V(.038f*side,1.82f,0),V(.042f,1.04f,3.53f),fir);
            for(int j=-6;j<=6;j++){
                var slat=outside+V(.084f*side,1.81f,j*.264f);
                m.Box(slat,V(.082f,.972f,.045f),gold);
            }
            m.Pole(outside+V(.13f*side,2.43f,-1.86f),outside+V(.13f*side,2.43f,1.86f),.141f,.14f,crimson,11);
            for(int j=-2;j<=2;j++){
                var a=outside+V(.13f*side,2.43f,j*.819f);
                m.Pole(a,a+V(0,0,.074f),.156f,.154f,brassTint);
            }
            foreach(int s in sides){
                var peg=outside+V(.073f*side,0,2.72f*s);
                m.Pole(peg,peg+up*3.31f,.047f,.046f,gold,7);
                for(int j=0;j<5;j++){
                    var band=peg+up*(.31f+.68f*j);
                    m.Pole(band,band+up*.058f,.064f,.064f,fir,8);
                }
                WarmLantern(m,peg+V(side*.09f,1.931f,0),.473f);
            }
            var wall=p-V(.094f*side,0,0);
            // Stitched hems, tension cords and a cache of wax blanks in
            // leather cases. A map is pinned where the canvas stays driest.
            for(int j=-3;j<=3;j++)
            {
                var seam=wall+V(0,0,j);
                m.Pole(seam,seam+up*3.26f,.031f,.024f,wood,6);
                if(j==-3 || j==3)continue;
                m.Pole(seam+up*2.69f,seam+up*2.77f,.073f,.067f,gold,7);
            }
            foreach(float h in new[]{.26f,.48f,2.76f,3.02f})
                m.Box(wall+up*h,V(.076f,.062f,6),h<1?crimson:gold);
            var chart=wall+V(-side*.056f,1.876f,0);
            m.Box(chart,V(.041f,1.23f,1.91f),C(0xf4c591));
            for(int j=0;j<24;j++)
            {
                Vector3 Line(float u)=>chart+V(-side*.031f,.23f*Cos(u*.42f)+.14f*Sin(u*1.67f),(u-12)*.068f);
                m.Pole(Line(j),Line(j+1),.016f,.015f,steel,5);
                if(j%6==0)m.Oval(Line(j),Vector3.one*.031f,crimson,6,4);
            }
            var caseAt=wall+V(-side*.56f,.32f,1.57f*side);
            m.Box(caseAt,V(.94f,.71f,1.83f),wood);Stop(caseAt,V(1,.73f,1.9f));
            m.Box(caseAt+up*.376f,V(.98f,.15f,1.87f),rust);
            foreach(int s in sides)
            {
                var strap=caseAt+V(0,0,.64f*s);
                m.Box(strap+up*.056f,V(1.014f,.82f,.084f),steel);
                m.Box(strap+V(-side*.516f,.24f,0),V(.06f,.136f,.137f),gold);
                m.Pole(strap+up*.58f,strap+up*.85f,.141f,.11f,gold);
            }
            var end=wall+V(-side*.6f,3.18f,-2.67f);
            m.Pole(end,end-up*.69f,.019f,.026f,wood,6);
            m.Oval(end-up*.774f,V(.154f,.208f,.154f),lamp);
            lit.Oval(end-up*.774f,V(.163f,.211f,.163f),gold);
            m.Pole(end-up*.613f,end-up*.528f,.208f,.039f,steel,8);
            m.Pole(end-up*.928f,end-up*1.01f,.202f,.121f,steel,8);
            for(int j=0;j<8;j++)
            {
                var v=p+V(side*.5f,3.28f,j*.93f-3.24f);
                m.Box(v,V(.024f,.35f,.92f),j%2==0?lamp:crimson);
                m.Oval(v-up*.147f,V(.074f,.114f,.071f),lamp,6,4);
            }
        }
        foreach(int side in sides)
        {
            var post=pole+V(4.3f*side,3.15f,-3);
            m.Pole(post,pole+V(0,3.75f,-3),.029f,.027f,wood,5);
            for(int j=0;j<8;j++)
            {
                var p=post+V(-side*(.21f+.536f*j),.075f*j+.025f,0);
                m.Face(p-V(.219f,.033f,0),p+V(.219f,.033f,0),p-up*(.39f+.097f*Sin(j)),p-up*.35f,j%2==0?green:lamp);
            }
        }
        m.Box(pole+up*.021f,V(4.5f,.028f,4.69f),crimson);
        foreach(int s in sides)
        {
            m.Box(pole+V(s*2.12f,.041f,0),V(.071f,.012f,4.46f),lamp);
            m.Box(pole+V(0,.04f,s*2.21f),V(4.3f,.012f,.087f),lamp);
        }
        m.Box(pole+up*.88f,V(2.4f,.104f,1),wood);
        m.Box(pole+up*.95f,V(2.08f,.03f,.71f),gold);
        Stop(pole+up*.64f,V(2.45f,1.27f,1.03f));
        foreach(int s in sides)
        foreach(int b in sides)m.Pole(pole+V(s,0,b*.38f),pole+V(s,.92f,b*.38f),.081f,.072f,wood,7);
        var cylinder=pole+V(.24f,1.22f,-.181f);
        m.Pole(cylinder-Vector3.right*.53f,cylinder+Vector3.right*.53f,.186f,.186f,steel,31);
        for(int j=0;j<26;j++)
        {
            var v=cylinder+Vector3.right*(j*.041f-.512f);
            m.Pole(v,v+Vector3.right*.013f,.189f,.191f,j%11==0?gold:rust,21);
            if(j%4==0)m.Pole(v+V(0,.14f,-.13f),v+V(.13f,-.015f,-.192f),.008f,.003f,frost,4);
        }
        m.Pole(pole+V(.73f,1.22f,-.18f),pole+V(.98f,1.73f,-.19f),.048f,.071f,gold);
        m.Oval(pole+V(.98f,1.78f,-.19f),V(.08f,.134f,.108f),snow);
        foreach(int side in sides)
        {
            var cheek=pole+V(.98f+side*.041f,1.812f,-.287f);
            m.Oval(cheek,Vector3.one*.015f,steel,8,4);
            m.Pole(cheek+up*.026f,cheek+V(.081f*side,.067f,.059f),.034f,.007f,frost,6);
        }
        m.Oval(pole+V(.98f,1.749f,-.29f),V(.039f,.041f,.051f),frost);
        m.Oval(pole+V(.98f,1.75f,-.338f),V(.021f,.014f,.012f),steel);
        Crown(m,pole+V(.98f,1.84f,-.19f),.34f,frost);
        var throat=pole+V(-.57f,1,.18f);
        Vector3 Rim(float t,float a)
        {
            float r=.056f+.59f*t*t*t;
            return throat+V(0,t+.47f*Sin(2*t),-t*.76f)+Quaternion.Euler(19,0,0)*Disc(a)*r;
        }
        for(int j=0;j<14;j++)
        for(int k=0;k<22;k++)
        {
            float t=j/14f,u=(j+1)/14f,a=k*PI/11,b=(k+1)*PI/11;
            m.Face(Rim(t,a),Rim(t,b),Rim(u,b),Rim(u,a),k%2==0?gold:rust);
            if(j==13)m.Pole(Rim(u,a),Rim(u,b),.023f,.023f,lamp,5);
        }
        for(int i=0;i<2;i++)
        {
            var foot=Vane(i);
            m.Pole(foot,foot+up*.48f,.81f,.56f,steel,10);
            m.Pole(foot+up*.48f,foot+up*2.1f,.175f,.109f,wood,10);
            m.Pole(foot+up*1.68f,foot+up*1.83f,.308f,.254f,gold,10);
            m.Pole(foot+up*2.12f,foot+up*2.78f,.13f,.013f,lamp);
            Stop(foot+up*1.1f,V(.81f,2.32f,.81f));
            var sail=new BayMesh();
            sail.Pole(V(0,0,-1.45f),V(0,0,1.43f),.052f,.061f,gold);
            sail.Pole(V(0,0,1.42f),V(0,0,2.08f),.276f,.001f,lamp,6);
            foreach(int side in sides)
            {
                sail.Face(V(0,0,-.44f),V(0,.69f*side,-1.67f),V(0,.41f*side,-.92f),V(0,0,-1.46f),crimson);
                sail.Pole(V(0,.69f*side,-1.67f),V(0,0,-.44f),.035f,.069f,gold,6);
            }
            vanes[i]=sail.Finish("Wind paddle",root,paint);vanes[i].position=foot+up*2.08f;
            for(int j=0;j<3;j++)
            {
                var lightRime=new BayMesh();
                var center=foot+V(0,3.1f+j*.68f,2);
                for(int k=0;k<8;k++)
                {
                    var p=center+Disc(k*PI/4)*.26f;
                    lightRime.Pole(center,p,.031f,.015f,frost,5);
                    lightRime.Oval(p,V(.028f,.033f,.035f),lamp,5,3);
                    lightRime.Pole(foot+Ring((k*PI/4))*(1+j*.43f)+up*.05f,
                        foot+Ring((k+1)*PI/4)*(1+j*.43f)+up*.05f,.05f,.04f,steel,6);
                }
                signal[i,j]=lightRime.Finish("A frost note",root,light,false,false);
            }
        }
        var runner=new BayMesh();
        foreach(int s in sides)
        {
            var foot=V(s*.34f,.089f,-1.21f);
            runner.Pole(foot,foot+V(0,0,2.43f),.075f,.079f,steel);
            runner.Pole(foot+V(0,0,2.43f),foot+V(0,.286f,2.71f),.079f,.067f,gold);
            runner.Pole(foot+V(0,.286f,2.71f),V(0,.46f,1.58f),.067f,.049f,lamp,7);
            foreach(int t in sides)runner.Pole(V(.34f*s,.091f,.72f*t),V(.34f*s,.42f,.72f*t),.053f,.044f,wood);
        }
        for(int j=-7;j<8;j++)runner.Box(V(0,.44f,j*.152f),V(.86f,.08f,.149f),j%2==1?wood:rust);
        runner.Oval(V(0,.5f,0),V(.412f,.073f,.551f),crimson);
        sled=runner.Finish("Survey sled",root,paint);
        sled.SetPositionAndRotation(Sled,Yaw(-90));
        var drift=new BayMesh();var tracks=new BayMesh();
        for(int j=0;j<411;j++)
        {
            var a=Run(1170-2*j);var b=Run(1168-2*j);
            if(j<36)drift.Oval(a,V(2.36f,.38f+.18f*Cos(j),2.36f),snow,9,5,.19f);
            foreach(int side in sides)
            {
                var v=V(0,.066f,side*.36f);
                tracks.Pole(a+v,b+v,.054f,.055f,blue,5);
            }
            if(j%11==0)
            {
                var stake=a+V(0,0,j%2==0?4:-4);
                tracks.Pole(stake-up*.4f,stake+up*1.33f,.094f,.066f,wood,6,lamp);
                tracks.Pole(stake+up*1.06f,stake+up*1.56f,.11f,.079f,crimson);
                tracks.Oval(stake+up*1.61f,V(.114f,.14f,.114f),lamp);
            }
        }
        powder=drift.Finish("Wind packed powder",root,paint);
        treads=tracks.Finish("Old survey tracks",root,paint);
        // A wind scoop frames the aurora above the camp.
        for(int i=0;i<18;i++)
        {
            var p=Lookout+V(.25f+Cos(i*.17f)*5,0,Sin(i*.17f)*5);
            m.Pole(p,p+up*.61f,.44f,.26f,steel,7);
            m.Oval(p+up*.67f,V(.46f,.17f,.46f),snow,7,4);
            if(i%4==0)lit.Oval(p+up*1.08f,Vector3.one*.117f,lamp);
        }
        m.Pole(Lookout+V(0,0,1),Lookout+V(0,1.39f,1),.186f,.063f,gold);
        m.Pole(Lookout+V(0,1.16f,.38f),Lookout+V(0,1.77f,1.85f),.071f,.17f,steel,12,gold);
        Stop(Lookout+V(0,.77f,1),V(.46f,1.54f,.53f));
    }

    void MarketDay()
    {
        var p=Refuge;
        SporeHouse();
        foreach(int s in sides)
        {
            m.surface=FinishID.Linen;
            m.Pole(p+V(s*4.81f,3.21f,1),p+V(0,2.84f,1),.018f,.019f,gold,6);
            for(int j=0;j<4;j++)
            {
                var mitt=p+V((1.03f+j*.37f)*s,2.73f+j*.027f,1);
                var col=j<2?crimson:green;
                m.Oval(mitt,V(.116f,.224f,.071f),col);
                m.Oval(mitt+V(.113f,.012f,0),V(.063f,.097f,.045f),col);
                m.Box(mitt+up*.166f,V(.246f,.08f,.12f),frost);
            }
        }
        m.surface=FinishID.Oak;
        p+=V(0,0,1.56f);
        m.Box(p+up*.87f,V(3.9f,.17f,1.37f),rust);
        Stop(p+up*.44f,V(3.94f,.99f,1.4f));
        var warm=new BayMesh();
        foreach(int s in sides)
        {
            var cup=p+V(s*.54f,.964f,-.28f);
            m.surface=FinishID.Porcelain;
            m.Pole(cup,cup+up*.24f,.085f,.125f,green,15);
            m.Pole(cup+up*.224f,cup+up*.254f,.11f,.113f,wood,16);
            for(int j=0;j<12;j++)
            {
                var steamAt=V(s*.54f+.031f*Sin(j),.24f,.061f*Sin(j*.63f));
                var tint=new Color(Repeat(j*.583f,1),1,1);
                int k=warm.Point(steamAt,V(-1,-1,0),tint);
                warm.Point(steamAt,V(-1,1,0),tint);
                warm.Point(steamAt,V(1,1,0),tint);
                warm.Point(steamAt,V(1,-1,0),tint);
                warm.Quad(k,k+1,k+2,k+3);
                var v=cup+V(s*.115f,.126f,0);
                m.Pole(v+Disc(j*PI/6)*.073f,v+Disc((j+1)*PI/6)*.073f,.013f,.012f,green,5);
            }
            m.surface=FinishID.Oak;
            m.Pole(p+V(1.76f*s,0,0),p+V(1.76f*s,.81f,0),.218f,.156f,wood);
        }
        var vapour=new Material(ice);vapour.SetFloat("_Lake",2.27f);
        mugs=warm.Finish("Spiced tea",root,vapour,false,false);
        mugs.position=p+V(0,.964f,-.28f);
        mugs.GetComponent<MeshFilter>().sharedMesh.bounds=new Bounds(up*.5f,V(2,2,1));
        m.Box(Refuge+up*.018f,V(9.61f,.024f,7.84f),wood);
        for(int j=-3;j<=3;j++)
            m.Box(Refuge+V(0,.036f,j*.98f),V(9.57f,.019f,.95f),j%2==0?rust:wood);
        m.Box(Refuge+V(0,.06f,-1),V(4.2f,.025f,3.59f),green);
        foreach(int s in sides)
        {
            m.Box(Refuge+V(s*1.96f,.082f,-1),V(.079f,.009f,3.48f),gold);
            m.Box(Refuge+V(0,.082f,-1+s*1.63f),V(4.1f,.01f,.09f),gold);
        }
        // This cabin is over 300 m from the stalls. Its detail belongs to
        // a separate culling group, even when approached from the north.
        Comfort();
        Details(3,"Mittens by the lake");
        for(int i=-1;i<=1;i++)
        {
            var stall=Market+V(1.38f,0,7*i);
            m.surface=FinishID.Oak;
            m.Box(stall+up*.51f,V(1.56f,1.02f,5.73f),fir);
            Stop(stall+up*.58f,V(1.58f,1.17f,5.71f));
            for(int j=0;j<18;j++){
                var face=stall+V(-.794f,.57f,(j-8.5f)*.313f);
                m.Box(face,V(.067f,1.09f,.309f),j%3==1?bark:wood);
                m.Box(face+V(.773f,.54f,0),V(1.74f,.13f,.306f),j%3==1?cedar:bark);
            }
            for(int j=-1;j<=1;j++)
                m.Box(stall+V(-.838f,.55f+.398f*j,0),V(.073f,.08f,5.73f),cedar);
            // Heated tea room, bread counter and the surveyor's glass. A
            // sewn awning sags between hoops beneath the accumulated powder.
            float ridge=i==0?4.08f:i<0?3.72f:3.54f;
            var stripe=i==0?green:i<0?crimson:steel;
            foreach(int s in sides){
                var peg=stall+V(.63f,0,s*2.63f);
                m.Pole(peg,peg+up*ridge,.118f,.084f,rust);
                m.Pole(peg+up*2.51f,peg+V(-2.18f,2.77f,0),.064f,.041f,cedar);
                m.Pole(peg+up*3.31f,peg+V(-2.28f,2.76f,0),.054f,.048f,bark);
                m.Pole(peg+V(-2,2.74f,0),peg+V(-2,2.39f,0),.018f,.019f,gold,5);
                WarmLantern(m,peg+V(-2,1.93f,0),.423f);
            }
            for(int j=0;j<18;j++){
                float hem=2.704f-.135f*Sin(j*2.41f);
                var dye=j%6==0?gold:j%6<3?stripe:Color.Lerp(stripe,linen,.76f);
                m.surface=FinishID.Linen;
                Vector3 Canopy(float a,float v)=>stall+V(-1.862f+3.46f*a,
                    Lerp(2.91f,ridge,a)-.67f*Sin(PI*a)+.077f*Cos(v*2.016f),(v-9)*.33f);
                for(int k=0;k<6;k++){
                    var a=Canopy(k/6f,j);var b=Canopy((k+1)/6f,j);
                    var c=Canopy((k+1)/6f,j+1);var d=Canopy(k/6f,j+1);
                    m.Face(a,d,c,b,dye);
                    if(j%3==0)m.Pole(a-up*.058f,b-up*.058f,.039f,.039f,bark,6);
                    float snowpack=.23f*Sin(k*.81f+.451f*j)+.119f*Sin(j*.369f+2*k);
                    if(snowpack>.086f)m.Oval((a+b+c+d)*.25f,V(.516f,snowpack,.423f),snow,9,5,.126f);
                }
                var left=Canopy(0,j);var right=Canopy(0,j+1);
                m.Face(left,right,V(right.x,stall.y+hem,right.z),V(left.x,stall.y+hem,left.z),dye);
            }
            for(int j=-4;j<=4;j++){
                var place=stall+V(-.19f,1.177f,j*.57f);
                m.surface=FinishID.Linen;
                m.Box(place,V(1.13f,.051f,.51f),j%2==0?linen:stripe);
                m.surface=FinishID.Copper;
                if(i<0){
                    for(int k=-1;k<=1;k++){
                        var loaf=place+V(.331f*k,.13f,0);
                        m.Oval(loaf,V(.149f,.119f,.232f),j%3==0?cedar:honey,11,5,.091f);
                        for(int l=-1;l<=1;l++)m.Box(loaf+V(0,.11f,l*.084f),V(.113f,.018f,.029f),linen,Yaw(21));
                    }
                }else if(i==0){
                    var kettle=place+up*.287f;
                    m.Oval(kettle,V(.244f,.272f,.25f),j%2==0?green:honey,12,7);
                    m.Pole(kettle+up*.18f,kettle+up*.265f,.224f,.11f,brassTint,12);
                    m.Pole(kettle+up*.263f,kettle+up*.32f,.034f,.046f,wood,7);
                    for(int k=0;k<13;k++){
                        Vector3 Grip(int n)=>kettle+Disc((n/13f-.5f)*PI)*.269f+up*.176f;
                        m.Pole(Grip(k),Grip(k+1),.017f,.017f,bark,5);
                    }
                    m.Pole(kettle-Vector3.right*.14f,kettle+V(-.371f,.229f,0),.083f,.026f,brassTint,8);
                }else{
                    var tint=Color.Lerp(glass,green,.5f+.47f*Cos(j*2.74f));
                    for(int k=-1;k<=1;k++){
                        var baseP=place+V(k*.313f,0,0);
                        m.Pole(baseP,baseP+up*.109f,.135f,.119f,brassTint,8);
                        m.surface=FinishID.Porcelain;
                        var tip=baseP+V(.081f*Sin(k+j),.392f+.131f*Cos(j),.023f);
                        m.Pole(baseP+up*.094f,tip,.097f,.069f,tint,6,frost);
                        m.Pole(tip,tip+up*.116f,.069f,.006f,frost,6);
                    }
                }
            }
        }
    }
}
