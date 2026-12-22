using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    // A small arcaded post office on the museum viaduct. The cart track, walk
    // and their collision all use the same eased centreline.
    Material bayStone;
    Transform bellCup,postBag,parcelCart,canvasLift,nearWork;
    readonly Transform[] spokes=new Transform[4];
    readonly Color claret=C(0xab4336), chalk=C(0xffefd5), gunmetal=C(0x294342),
        chestnut=C(0x6d402c), verdigris=C(0x236657), alloy=C(0xd59c49);
    Material BayStone=>bayStone??=new Material(Resources.Load<Shader>("Aurelia")){name="Gulf • salt, shell lime and teak"};
    static Vector3 PostPoint(float t)
    {
        float x=20.94f-9.74f*Sin(t*PI*.83f);
        return V(x,2.238f+7.518f*Min(1,t/.875f),27.55f+22.95f*t);
    }
    static Quaternion PostTurn(float t,bool tilt=false)=>Quaternion.LookRotation(V(-25.396f*Cos(t*PI*.83f),tilt && t<.875f?8.61f:0,22.95f));

    void PostOffice()
    {
        var m=new BayMesh();var detail=new BayMesh();
        var U=Vector3.up;var R=Vector3.right;var F=Vector3.forward;
        void Rail(Vector3 a,Vector3 b,bool solid)
        {
            var axis=b-a;
            var q=Quaternion.LookRotation(axis);
            m.surface=FinishID.Stone;
            m.Box((a+b)*.5f+.12f*U,V(.30f,.22f,axis.magnitude+.05f),plaster,q);
            m.Box((a+b)*.5f+.94f*U,V(.33f,.12f,axis.magnitude+.08f),chalk,q);
            m.surface=FinishID.Brass;
            m.Pole(a+1.02f*U,b+1.02f*U,.032f,.032f,alloy,7);
            if(solid)Block(root,(a+b)*.5f+.49f*U,V(.26f,1,axis.magnitude+.09f),q);
            var n=Max(1,RoundToInt(axis.magnitude/.5f));
            for(int i=0;i<n;i++){
                var p=Vector3.Lerp(a,b,i/(float)n);
                detail.surface=FinishID.Stone;
                detail.Pole(p+.17f*U,p+.27f*U,.119f,.124f,plaster,8);
                detail.Pole(p+.27f*U,p+.49f*U,.115f,.057f,chalk,8);
                detail.Pole(p+.49f*U,p+.77f*U,.057f,.088f,plaster,8);
                detail.Pole(p+.77f*U,p+.92f*U,.086f,.122f,chalk,8);
            }
        }
        // The top surface is a continuous ribbon. Avoid a row of colliders
        // with little vertical lips on the bends.
        var deck=new BayMesh{surface=FinishID.Paving};
        Vector3 Edge(float t,float side)=>PostPoint(t)+PostTurn(t)*R*side;
        const int pieces=48;
        for(int i=0;i<pieces;i++)
        {
            float u=i/(float)pieces,v=(i+1f)/pieces;
            var a=Edge(u,-2.42f);var b=Edge(v,-2.42f);var c=Edge(v,2.42f);var d=Edge(u,2.42f);
            deck.Face(a,b,c,d,i%3==0?C(0xe6cdb0):C(0xf3dabd));
            if(i>3 && i<44){
                var l=Edge(u,-.56f);var r=Edge(v,-.56f);
                m.surface=FinishID.Iron;
                m.Pole(l+U*.67f,r+U*.67f,.031f,.031f,verdigris,7);
                if(i%2==0){m.Pole(l,l+U*.69f,.053f,.034f,gunmetal,7);m.Pole(l+U*.63f,l+U*.73f,.061f,.048f,alloy,8);}
                m.Pole(l+U*.17f,r+U*.17f,.017f,.017f,gunmetal,6);
                Block(root,(l+r)*.5f+U*.33f,V(.052f,.649f,(r-l).magnitude+.015f),Quaternion.LookRotation(r-l));
            }
            m.surface=FinishID.Stone;
            m.Face(d-U*.48f,c-U*.48f,b-U*.48f,a-U*.48f,plaster);
            foreach(int s in new[]{-1,1}){
                var x=Edge(u,s*2.42f);var y=Edge(v,s*2.42f);
                if(s==1)m.Face(x,y,y-U*.49f,x-U*.49f,chalk);else m.Face(y,x,x-U*.49f,y-U*.49f,chalk);
                if(i>=2 || s==1)Rail(x,y,true);
                float j=s<0?-1.75f:-.97f;
                m.surface=FinishID.Iron;
                m.Pole(Edge(u,j),Edge(v,j),.023f,.023f,gunmetal,6);
            }
            if(i%8!=0)continue;
            var pivot=PostPoint(u);var turn=PostTurn(u);
            m.surface=FinishID.Stone;
            if(i>=8){
                m.Box(pivot-U*(pivot.y+2.43f)*.5f,V(4.74f,pivot.y+1.62f,.78f),plaster,turn);
                Block(root,pivot-U*(pivot.y+2.43f)*.5f,V(4.69f,pivot.y+1.65f,.77f),turn);
                for(int k=0;k<FloorToInt(pivot.y*2);k++)
                    m.Box(pivot-U*(.68f+.51f*k),V(4.8f,.49f,.84f),k%3==0?C(0xccae94):C(0xe6c8a1),turn);
            }
            foreach(int s in new[]{-1,1})
            {
                var pier=Edge(u,s*2.34f);
                m.Box(pier+.51f*U,V(.45f,1.04f,.46f),plaster,turn);
                m.Box(pier+1.08f*U,V(.56f,.14f,.57f),chalk,turn);
                m.Oval(pier+1.22f*U,Vector3.one*.14f,alloy,10);
                for(int k=0;k<12;k++){
                    Vector3 Voussoir(float f)=>Edge(u+f/6,s*2.155f)-U*(.62f+2.07f*(1-Sqrt(Clamp01(1-Pow(2*f-1,2)))));
                    var j=Voussoir(k/12f);var l=Voussoir((k+1)/12f);
                    var rotation=Quaternion.LookRotation(l-j);
                    m.Box((j+l)*.5f,V(.47f,.6f,(l-j).magnitude+.073f),k==5?plaster:chalk,rotation);
                }
            }
        }
        deck.Scenery("Quayside • covered post road",root,BayStone,true);
        // Public balcony, open ends at the crossing, four paired service stalls.
        var p0=V(16.5f,9.77f,52.5f);
        m.surface=FinishID.Oak;
        Block(root,p0-.18f*U,V(18.72f,.36f,6.7f));
        for(int i=-24;i<=24;i++)
        {
            m.Box(p0+V(.381f*i,-.073f,0),V(.376f,.146f,6.68f),
                Color.Lerp(C(0xa1663e),C(0xd09c65),.49f+.36f*Sin(i*3.8f)));
            detail.surface=FinishID.Iron;
            foreach(int s in new[]{-1,1})detail.Pole(p0+V(.381f*i,0,2.7f*s),p0+V(.381f*i,.006f,2.7f*s),.024f,.024f,gunmetal,6);
        }
        for(int s=-1;s<=1;s+=2){
            m.Box(p0+V(0,-.27f,3.19f*s),V(18.76f,.39f,.29f),chestnut);
            for(int i=-4;i<=4;i++){
                var j=p0+V(i*2.16f,-.41f,3.15f*s);
                m.Pole(j,j-V(0,1.5f,s*1.8f),.137f,.127f,chestnut,7);
            }
        }
        Rail(V(7.26f,9.77f,49.25f),V(7.26f,9.77f,55.72f),true);
        Rail(V(7.26f,9.77f,55.72f),V(25.66f,9.77f,55.72f),true);
        Rail(V(7.26f,9.77f,49.25f),V(11.5f,9.77f,49.25f),true);
        Rail(V(18.6f,9.77f,49.25f),V(25.66f,9.77f,49.25f),true);
        // West-side return to the museum lawn, clear of the rotunda wall.
        var b0=V(25.76f,9.77f,52);var b1=V(30.35f,8.36f,53.6f);
        var ramp=Quaternion.LookRotation(b1-b0);var mid=(b0+b1)*.5f-ramp*U*.17f;
        m.Box(mid,V(2.32f,.34f,(b1-b0).magnitude+.15f),plaster,ramp);
        Block(root,mid,V(2.32f,.34f,(b1-b0).magnitude+.15f),ramp);
        foreach(int s in new[]{-1,1})Rail(b0+ramp*R*(s*1.1f),b1+ramp*R*(s*1.1f),true);
        for(int i=0;i<4;i++)Stall(m,detail,V(i<2?9.1f+i*3.8f:19.14f+3.84f*(i-2),9.77f,54.68f),i);
        for(int i=0;i<7;i++){
            var p=V(17.8f+i*1.1f,9.77f,52.56f);
            m.surface=FinishID.Iron;
            for(int s=-1;s<=1;s+=2){
                m.Pole(p+F*s*1.52f,p+F*s*1.52f+U*3,.062f,.059f,gunmetal,8);
                m.Pole(p+F*s*1.52f+U*2.8f,p+F*s*1.52f+U*3,.138f,.08f,alloy);
                m.Pole(p+F*s*1.52f+U*2.88f,p+F*s*.94f+U*3.62f,.043f,.04f,alloy);
            }
            Vector3 Rib(float a)=>p+V(0,3+1.26f*Sin(a),1.52f*Cos(a));
            for(int j=0;j<14;j++){
                var t=Rib(j*PI/14);var e=Rib((j+1)*PI/14);
                m.Pole(t,e,.044f,.044f,gunmetal,7);
                if(i<6 && j%3==1)m.Pole(t,t+R*1.1f,.027f,.027f,alloy,6);
            }
        }
        // Wood cleats under the postal balustrade. The white quay stair
        // ends above the shallow steps at the water line.
        for(int j=0;j<7;j++){
            var a=V(17.37f-.41f*j,2.10f-.266f*j,3.13f);
            m.surface=FinishID.Stone;
            m.Box(a-U*.35f,V(.46f,.7f,2.55f),j<5?chalk:C(0xb09477));
            Block(root,a-U*.35f,V(.43f,.7f,2.55f));
            foreach(int sign in new[]{-1,1})m.Box(a+F*sign*1.27f,V(.45f,.56f,.18f),trim);
        }
        for(int j=0;j<16;j++){
            var a=V(19.19f,Height(19.63f,30+1.31f*j),30+1.31f*j);
            m.surface=FinishID.Stone;
            float h=Max(1,a.y);
            for(int row=0;row<=h/.44f;row++)
                m.Box(V(18.27f,.44f*row,a.z+.21f*(row%2)),V(1.8f,.432f,1.29f),Color.Lerp(chalk,oak, .1f+.22f*Sin(row*9.1f+j)));
            if(j%3!=1 || j==1)continue;
            QuayBed(detail,a+V(-1.37f,.36f,0),1.34f,j);
            var basePoint=a+V(.07f,.1f,0);
            m.surface=FinishID.Oak;
            m.Pole(basePoint-U,basePoint+U*3.84f,.117f,.062f,chestnut);
            m.surface=FinishID.Leaf;
            for(int leaf=0;leaf<96;leaf++){
                float t=leaf/96f,angle=leaf*2.4f;var dir=Ring(angle);
                var k=basePoint+U*(.72f+t*5.4f);
                float w=.67f*Pow(1-t,.52f);
                m.Oval(k+dir*w*.52f,V(w*.68f,.79f,w*.68f),Color.Lerp(C(0x153f37),C(0x558153),t*.63f+.17f*Sin(angle)),6,4,.28f,.46f);
            }
        }
        BuildPostCart();BuildPacket();WindChime();
        m.Scenery("Maiolica • the customs arcade",root,BayStone);
        nearWork=detail.Scenery("Cut brass • market handwork",root,BayStone);
    }

    void Stall(BayMesh m,BayMesh work,Vector3 p,int i)
    {
        var U=Vector3.up;var F=Vector3.forward;
        var dye=i%2==0?claret:verdigris;
        m.surface=FinishID.Oak;
        m.Box(p+.44f*U,V(3.44f,.85f,1.12f),chestnut);
        Block(root,p+.5f*U,V(3.44f,1,1.16f));
        for(int j=-10;j<=10;j++)m.Box(p+V(.161f*j,.45f,-.57f),V(.155f,.81f,.052f),j%3==0?timber:oak);
        for(int j=0;j<2;j++)m.Box(p+V(0,.1f+j*.75f,-.618f),V(3.55f,.122f,.07f),dye);
        foreach(int s in new[]{-1,1}){
            m.Pole(p+V(s*1.63f,0,.5f),p+V(s*1.63f,3.69f,.5f),.072f,.055f,chestnut,8);
            m.Pole(p+V(s*1.63f,2.82f,-1),p+V(s*1.63f,3.54f,.5f),.04f,.052f,oak,8);
        }
        var awning=new BayMesh{surface=FinishID.Linen};
        for(int j=0;j<13;j++)
        {
            var pigment=j%2==0?chalk:dye;
            Vector3 A(float x,float f)=>V(-1.8f+x*3.6f/13,-.73f*f-.16f*Sin(PI*f)-.048f*Cos(x*2.37f)*f,-1.6f*f);
            for(int k=0;k<6;k++){
                float a=k/6f,b=(k+1)/6f;
                awning.Face(A(j,a),A(j+1,a),A(j+1,b),A(j,b),pigment);
            }
            for(int k=0;k<6;k++){
                float a=j+k/6f,b=j+(k+1)/6f;
                Vector3 Hem(float x)=>A(x,1)-U*(.125f+.13f*Sin(PI*(x-j)));
                awning.Face(A(a,1),A(b,1),Hem(b),Hem(a),pigment);
            }
        }
        var strip=awning.Scenery("Cotton selvage",root,BayStone);
        strip.position=p+V(0,3.56f,.5f);

        if(i==2){
            canvasLift=strip;
            var bell=new BayMesh{surface=FinishID.Brass};
            float[] radii={.018f,.057f,.079f,.091f,.115f,.139f,.137f};
            for(int q=0;q<6;q++)bell.Pole(-U*(.12f+q*.047f),-U*(.167f+q*.047f),radii[q],radii[q+1],alloy,20);
            bell.Pole(Vector3.zero,-U*.124f,.013f,.014f,gunmetal);
            bell.Oval(-U*.426f,Vector3.one*.041f,chestnut);
            bellCup=bell.Scenery("The wind bell",strip,BayStone);
            bellCup.localPosition=V(-1.45f,-.87f,-1.6f);
        }
        // Baskets alternate spiral weft and pale split uprights.
        for(int j=-1;j<=1;j++){
            var baseAt=p+V(1.09f*j,.87f,-.04f);
            work.surface=FinishID.Oak;
            for(int k=0;k<9;k++){
                float r=.306f+k*.014f;
                work.Pole(baseAt+U*(k*.038f),baseAt+U*(k*.038f+.038f),r,r+.009f,k%2==0?C(0xc69558):C(0x966741),18);
            }
            for(int k=0;k<18;k++)work.Pole(baseAt+Ring(k*PI/9)*.316f,baseAt+Ring(k*PI/9)*.432f+U*.353f,.012f,.016f,C(0xe1b375),5);
            work.surface=FinishID.Bread;
            for(int k=0;k<22;k++){
                var f=baseAt+.069f*Sqrt(k)*Ring(k*2.4f)+U*(.522f-.0086f*k);
                var fruit=(i+j+3)%3==0?C(0xb03527):(i+j+3)%3==1?C(0xf8991f):C(0xb2bb40);
                work.Oval(f,V(.078f,.087f,.078f),fruit*(1+.11f*Sin(k)),8,5,.038f);
                BellTown.Blade(work,f+.073f*U,.09f*Ring(k)+.036f*U,.024f,C(0x536524),.035f,U);
            }
        }
    }
}
