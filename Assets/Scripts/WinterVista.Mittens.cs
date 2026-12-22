using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

sealed partial class WinterVista
{
    Material winterCraft;
    readonly System.Random bankRandom=new(7061);
    float Brush(float a,float b)=>Lerp(a,b,(float)bankRandom.NextDouble());
    static readonly Color soot=C(0x252534), flint=C(0x665261), fir=C(0x413539),
        bark=C(0x774337), honey=C(0xb96732), cedar=C(0x925237), linen=C(0xf6d1a6);

    void WarmLantern(BayMesh b,Vector3 p,float h)
    {
        b.surface=FinishID.Iron;
        b.Pole(p,p+up*(.117f*h),.343f*h,.352f*h,soot,8);
        b.Pole(p+up*(.742f*h),p+up*(.834f*h),.37f*h,.39f*h,fir,8);
        b.Pole(p+up*(.83f*h),p+up*(1.17f*h),.436f*h,.078f*h,soot,8);
        b.Oval(p+up*(1.184f*h),Vector3.one*(.071f*h),gold,8,4);
        for(int i=0;i<4;i++){
            var a=p+Ring((i+.5f)*PI*.5f)*(.298f*h);
            b.Pole(a,a+up*(.754f*h),.032f*h,.027f*h,soot,7);
        }
        b.surface=FinishID.Glow;
        b.Pole(p+up*(.119f*h),p+up*(.744f*h),.256f*h,.293f*h,C(0xffcf73),8,C(0xff8226));
        b.surface=FinishID.Oak;
    }

    // Each roof is a single folded profile with a cork skin, combed gills,
    // drifted cap and receding rim. The two stems are also real corner piers.
    void SporeCap(BayMesh shell,Vector3 p,float radius,float depth,float high,int variant)
    {
        const int sides=147;
        float[] width={.017f,.28f,.56f,.76f,.917f,.97f,1,.973f,.81f,.61f,.4f,.21f,.13f};
        float[] height={.595f,.564f,.5f,.377f,.19f,.137f,.043f,-.012f,-.03f,-.063f,-.122f,-.21f,-.38f};
        Vector3 Point(int i,int j)
        {
            float a=i*2*PI/sides;
            float u=width[j],lobe=Sin(3*a+variant)+.66f*Cos(5*a+1.33f)+.31f*Sin(12*a);
            float h=height[j]+u*.041f*lobe;
            // Snow breaks over the drip edge in contiguous scallops.
            float drift=.5f+.35f*Sin(9*a+variant)+.11f*Sin(21*a)+.04f*Sin(45*a);
            if(j<4)h+=.038f*(1-u)+.043f*u*Sin(5*a+variant);
            if(j==4)h+=.054f*drift;
            if(j==5){h-=.138f*drift;u+=.031f+.032f*drift;}
            if(j==6){u*=.982f;h-=.031f*drift;}
            if(j>=7)u*=.965f;
            if(j==12)h-=.079f*Sin(3*a);
            u*=1+(.024f+.023f*u)*lobe;
            // Fold the gills back into the roof plate above each loft.
            float y=high+h*radius;
            if(j>=7)y=Max(y,(variant==0?5.59f:3.79f)+.033f*(12-j));
            return p+V(radius*u*Sin(a),y,depth*u*Cos(a));
        }
        for(int i=0;i<sides;i++){
            // Vertex normals are derived from neighbouring courses, so the
            // upper snow and underside stay continuous in grazing light.
            Vector3 Norm(int s,int j)=>Vector3.Cross(Point(s,Min(j+1,12))-Point(s,Max(j-1,0)),Point(s+1,j)-Point(s-1,j)).normalized;
            shell.surface=FinishID.Plaster;
            int top=shell.Point(p+up*(high+.595f*radius),up,snow);
            shell.Point(Point(i,0),up,snow);
            shell.Point(Point(i+1,0),up,snow);
            shell.Tri(top,top+1,top+2);
            for(int j=0;j<12;j++){
                var tint=j<5?snow:j==5?honey:j==6?cedar:linen;
                shell.surface=j<5?FinishID.Plaster:FinishID.Oak;
                int a=shell.Point(Point(i,j),Norm(i,j),tint);
                shell.Point(Point(i,j+1),Norm(i,j+1),tint);
                shell.Point(Point(i+1,j+1),Norm(i+1,j+1),tint);
                shell.Point(Point(i+1,j),Norm(i+1,j),tint);
                shell.Quad(a,a+1,a+2,a+3);
                if(j<7)continue;
                var s=Point(i,j);
                var t=Point(i,j+1);
                m.surface=FinishID.Linen;
                m.Face(s,t,t-up*.127f,s-up*.104f,i%3==0?C(0xb5855a):C(0xdebc8c));
            }
            if(Sin(i*1.51f)>.36f){
                var e=Point(i,5);
                float h=Brush(.15f,.85f);
                m.surface=FinishID.Water;
                m.Pole(e,e+V(.02f,-h,.043f),.063f,.003f,glass,6,snow);
                m.Oval(e,V(.116f,.111f,.128f),snow,7,5,.26f);
            }
        }
        shell.surface=FinishID.Plaster;
    }

    // The load path from the cap into the snow is a continuous, fluted
    // bole. Surface normals follow the widening throat instead of a cone.
    void Bole(BayMesh shell,Vector3 foot,float h,float r,float lean)
    {
        shell.surface=FinishID.Plaster;
        const int n=34;
        Vector3 At(float a,float t){
            float k=1-t;
            float radius=r*(.87f+1.08f*Pow(k,4)+1.68f*Pow(t,5))*
                (1+.11f*Cos(5*a+t*1.8f)+.048f*Sin(a*14-t*3)+.046f*Cos(3*a));
            return foot+V(t*lean,t*(h+.29f)-.21f,.1f*Sin(t*PI))+Ring(a)*radius;
        }
        for(int j=0;j<=17;j++)for(int i=0;i<=n;i++){
            float a=2*PI*i/n,t=j/17f;
            var along=(At(a,t+.002f)-At(a,t-.002f)).normalized;
            var normal=Vector3.Cross(At(a+.002f,t)-At(a-.002f,t),along).normalized;
            float fold=.91f+.08f*Cos(5*a+t*1.8f)+.04f*Sin(14*a-t*3);
            int k=shell.Point(At(a,t),normal,Color.Lerp(C(0xb59980),C(0xffebc8),Min(t*4,1))*fold,
                new Vector2(t*h,a*r),along);
            if(i>0&&j>0)shell.Quad(k-n-2,k-n-1,k,k-1);
        }
        for(int j=0;j<9;j++){
            float a=PI*j/4.5f;
            var outward=(foot-Refuge).normalized;
            if(Vector3.Dot(Ring(a),outward)<.38f)continue;
            m.Oval(At(a,.063f)+outward*.21f-up*.185f,V(.552f,.342f,.412f),snow,11,6,.23f);
        }
    }

    // Moving a rounded stone course outwards at the base lets the room
    // grow organically out of both stems without narrowing the path.
    void FlaredRoom(BayMesh shell,Vector3 p)
    {
        Color[] walls={C(0x67504b),C(0x8d786b),C(0x927c6a),C(0xa79885),C(0x584847)};
        foreach(int s in sides){
            Vector3 Wall(float t,float y){
                float flare=.421f*Exp(-1.44f*y)+.15f*Pow(y/3.8f,4);
                float x,z;
                if(t<=4){x=1.11f+t*.75f;z=-4.07f-.283f*Sin(t*.785f);}
                else if(t<=9){
                    float a=(t-4)*PI*.1f;
                    x=4.11f+1.23f*Sin(a);z=-2.5f-1.57f*Cos(a);
                }else if(t<=16){x=5.34f+.24f*Sin((t-9)*PI/7);z=-2.5f+(t-9)*.729f;}
                else if(t<=21){
                    float a=(t-16)*PI*.1f;
                    x=4.1f+1.24f*Cos(a);z=2.603f+1.61f*Sin(a);
                }else{x=4.1f*(27-t)/6;z=4.213f+.09f*Sin((t-21)*PI/6);}
                return p+V(s*x*(1+.23f*flare),y,z*(1+.212f*flare));
            }
            shell.surface=FinishID.Stone;
            for(int j=0;j<11;j++){
                float y=j*.361f-.079f;
                for(int k=0;k<27;k++){
                    float a=k==0?0:k-(j%2)*.5f,b=k==26?27:k+1-(j%2)*.5f;
                    var u=Wall(a+.01f,y);var v=Wall(b-.01f,y);
                    var top=Wall(b-.01f,y+.352f);var back=Wall(a+.01f,y+.352f);
                    var dir=(v-u).normalized;
                    var n=Vector3.Cross(up,dir)*s;
                    float relief=.038f+.035f*Cos(17*k+9*j);
                    Color tint=walls[bankRandom.Next(walls.Length)];
                    var bevel=n*relief;
                    if(s>0)shell.Face(u+bevel,back+bevel,top+bevel,v+bevel,tint);
                    else shell.Face(v+bevel,top+bevel,back+bevel,u+bevel,tint);
                    shell.Face(u,back,back+bevel,u+bevel,tint*.78f);
                    shell.Face(v,v+bevel,top+bevel,top,tint*.79f);
                    shell.Face(back,top,top+bevel,back+bevel,tint*.81f);
                }
            }
            for(int j=0;j<27;j++){
                var a=Wall(j,0);var b=Wall(j+1,0);
                var top=Wall(j,3.81f);var end=Wall(j+1,3.81f);
                var n=Vector3.Cross(up,(b-a).normalized)*s;
                var d=n*.079f;
                // Follow the changing wall profile at full height. Connecting
                // the two widest courses can otherwise cover the dressed stone.
                for(int course=0;course<11;course++){
                    float y=course*.36f;
                    shell.Face(Wall(j,y)-d,Wall(j+1,y)-d,Wall(j+1,y+.361f)-d,Wall(j,y+.361f)-d,fir);
                }
                shell.Face(a-d*3,b-d*3,end-d*3,top-d*3,C(0x976e55));
                if(j==0)shell.Face(a,top,top-d*3,a-d*3,bark);
                shell.Face(a,b,b-d*3,a-d*3,bark);
                shell.Face(a-d*3,b-d*3,b-d*3+up*.28f,a-d*3+up*.28f,wood);
                if(j%2==1 || j==0)continue;
                m.Oval(a+n*.658f-up*.112f,V(.79f,Brush(.41f,.671f),.825f),snow,11,6,.21f);
            }
            // Curved roof plate and an interrupted clerestory under the taller cap.
            var hub=p+up*3.79f;
            for(int i=0;i<27;i++){
                var first=Wall(i,3.79f);var second=Wall(i+1,3.79f);
                float Height(Vector3 q)=>3.99f+1.79f*SmoothStep(1,0,InverseLerp(-1.16f,1.07f,q.x-p.x));
                Vector3 Lip(Vector3 q)=>Vector3.Lerp(hub,q,.895f)+up*(Height(q)-3.79f);
                var a=Lip(first);var b=Lip(second);
                shell.Face(first,second,b,a,Color.Lerp(bark,flint,Brush(.2f,.9f)));
                shell.Face(first,second,hub,hub,wood);
                shell.Face(a,b,hub+up*1.37f,hub+up*1.37f,flint);
            }
            Bole(shell,p+V(s*4.964f,0,-3.733f),s<0?6.13f:4.58f,.53f,-s*.247f);
            Bole(shell,p+V(s*5.31f,0,2.18f),s<0?5.96f:4.52f,.604f,-s*.189f);
        }
        Bole(shell,p+V(1.81f,0,-4.37f),4.42f,.312f,.094f);
        shell.Box(p+V(0,4.12f,-3.63f),V(2.47f,1.516f,.31f),bark);
        shell.Box(p+V(0,3.74f,-2.03f),V(2.52f,.182f,4.23f),fir);
        for(int i=0;i<5;i++)m.Box(p+V(0,3.61f,(i-2)*1.54f),V(10.3f,.145f,.184f),fir);
        for(int i=0;i<8;i++){
            var c=p+V(-2.81f,4.8f,-3.97f)+Disc(i*PI/4)*.86f;
            shell.Box(c,V(.64f,.43f,.56f),flint,Quaternion.Euler(0,0,-45*i));
        }
    }

    void LodgeWindow(BayMesh shell,Vector3 p,Quaternion q,float r)
    {
        var normal=q*Vector3.back;
        shell.surface=FinishID.Stone;
        m.surface=FinishID.Oak;
        for(int i=0;i<18;i++){
            float a=PI*i/9;
            var rel=q*Disc(a);
            var segment=p+rel*(r+.126f);
            shell.Box(segment,V((r+.132f)*.348f,.263f,Brush(.37f,.43f)),Color.Lerp(flint,linen,Brush(.18f,.55f)),q*Quaternion.Euler(0,0,-a*Rad2Deg));
            foreach(int s in sides){
                var lip=p+normal*(s*.206f);
                m.Pole(lip+rel*r,lip+q*Disc(a+PI/9)*r,.056f,.056f,wood,8);
            }
        }
        m.surface=FinishID.Glow;
        m.Pole(p-normal*.108f,p+normal*.108f,r,r,C(0xffbc64),32);
        m.surface=FinishID.Oak;
        foreach(int s in sides){
            var lip=p+normal*(s*.136f);
            foreach(var d in new[]{q*Vector3.right,up})
                m.Pole(lip-d*r,lip+d*r,.047f,.047f,cedar,8);
            m.Oval(lip+normal*(.022f*s),Vector3.one*.082f,gold);
        }
        m.Box(p-up*(r+.147f),V(r*2+.64f,.171f,.68f),bark,q);
        m.Oval(p-up*(r+.047f)+normal*.284f,V(.237f,.078f,.217f),snow,9,5,.21f);
    }

    void SporeHouse()
    {
        var shell=new BayMesh();
        var p=Refuge;
        // Join two caps over a shared room. The taller loft is a smoke hood
        // above the left side, with a projecting catwalk on its outer wall.
        SporeCap(shell,p+V(-2.49f,0,.18f),6.09f,6.85f,6.37f,0);
        SporeCap(shell,p+V(3.25f,0,-.44f),4.92f,5.74f,4.69f,1);
        shell.Finish("Deep snow • load bearing mantle",root,winterCraft,true);
        shell=new BayMesh();
        FlaredRoom(shell,p);
        foreach(int s in sides){
            LodgeWindow(shell,p+V(s*3.047f,1.82f,-4.435f),Quaternion.identity,.735f);
            LodgeWindow(shell,p+V(s*2.43f,1.872f,4.391f),Yaw(180),.828f);
            LodgeWindow(m,p+V(s*3.047f,1.82f,-3.927f),Yaw(180),.71f);
            LodgeWindow(m,p+V(s*2.43f,1.872f,3.844f),Quaternion.identity,.791f);
            LodgeWindow(shell,p+V(s*5.685f,1.944f,.06f),Yaw(-90*s),.716f);
            LodgeWindow(m,p+V(s*5.117f,1.944f,.06f),Yaw(90*s),.706f);
            // Short scribed boards bridge the last 45 cm from the
            // rectangular hearth floor to the rounded side wall.
            m.surface=FinishID.Oak;
            for(int j=-6;j<=6;j++){
                float width=1.05f-.48f*Pow(Abs(j)/6f,4);
                m.Box(p+V(s*(4.74f+.5f*width),-.05f,j*.588f),V(width,.166f,.582f),j%2==0?rust:wood);
            }
            var jamb=p+V(s*1.15f,0,-3.93f);
            shell.Pole(jamb,jamb+up*2.42f,.216f,.19f,cedar,12);
            for(int k=0;k<5;k++)
                m.Pole(jamb+up*(.16f+k*.49f),jamb+up*(.202f+k*.49f),.223f,.226f,steel,10);
            WarmLantern(m,jamb+V(.359f*s,1.97f,-.37f),.61f);
            m.Box(jamb+V(.359f*s,1.926f,-.25f),V(.55f,.087f,.71f),wood);
        }
        shell.Box(p+V(0,3.44f,-3.93f),V(2.32f,.63f,.168f),fir);
        var arch=p+V(0,2.32f,-3.94f);
        for(int j=-7;j<=7;j++){
            float a=PI*j/15;
            shell.Box(arch+Disc(a)*1.15f,V(.241f,.42f,.6f),j%2==0?flint:fir,Quaternion.Euler(0,0,-a*Rad2Deg));
        }
        LodgeWindow(shell,p+V(-2.81f,4.8f,-4.205f),Quaternion.identity,.59f);
        m.surface=FinishID.Oak;
        m.Box(p+V(0,.031f,-4.18f),V(2.12f,.093f,.632f),cedar);
        for(int j=-3;j<=3;j++)m.Box(p+V(0,.029f,-5.18f+j*.197f),V(2.23f,.074f,.19f),j%2==0?fir:wood);
        foreach(int s in sides){
            WarmLantern(m,p+V(s*2.04f,2.35f,-3.39f),.394f);
            m.Box(p+V(s*2.04f,2.301f,-3.57f),V(.423f,.076f,.718f),cedar);
        }
        for(int i=0;i<8;i++){
            var a=p+V(-4.34f+i*.473f,4.06f,-4.82f);
            m.Box(a+V(0,0,.41f),V(.462f,.134f,1.12f),wood);
            m.Pole(a,a+up*.58f,.058f,.041f,bark,7);
            m.Pole(a+up*.57f,a+up*.57f+Vector3.right*.47f,.046f,.046f,cedar,7);
            m.Pole(a+up*.623f,a+up*.623f+Vector3.right*.47f,.037f,.037f,snow,7);
            if((i&1)==0)m.Pole(a,a+V(0,-.71f,.86f),.071f,.077f,wood);
        }
        shell.Finish("Mittens • paired spore chimneys",root,winterCraft);
        // Simple two-sided solid barrel follows the same room contour.
        foreach(int s in sides){
            Stop(p+V(s*2.71f,1.85f,-4.09f),V(3.37f,3.79f,.469f));
            Stop(p+V(s*4.79f,1.85f,-3.37f),V(1.93f,3.78f,.47f),Yaw(-s*53));
            Stop(p+V(s*5.241f,1.85f,0),V(.59f,3.78f,5.82f));
            Stop(p+V(s*4.743f,1.85f,3.45f),V(2.08f,3.78f,.69f),Yaw(s*53));
        }
        Stop(p+V(0,1.85f,4.08f),V(8.91f,3.78f,.454f));
        Stop(p+V(0,3.28f,-4.07f),V(2.52f,.77f,.42f));
        Stop(p+up*3.935f,V(10.58f,.622f,8.2f));

        Stop(p+V(0,.024f,0),V(9.61f,.057f,7.81f),default,true);
        LodgeHollow();
        Stove();
        Cradle();
    }
}
