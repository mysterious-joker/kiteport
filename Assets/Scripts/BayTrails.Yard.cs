using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    internal static readonly Vector3 Slip=V(-1504,5.12f,-1067.6f);
    internal static float YardShift(float t)=>Line(Repeat(t,36),3.5f,6.35f)-Line(Repeat(t,36),29,33);

    sealed partial class CanopyWalk
    {
        Transform roller;
        readonly Color rust=C(0x9b422a),zinc=C(0x6d8280),chalk=C(0xe3dcc2),glassBlue=C(0x293d4f);
        void Harbor()
        {
            RepairBay(Slip,true);
            RepairBay(Slip+V(-40,0,1.8f),false);
            // The crane legs stand at x ±22 m from the block centre. The
            // tall runs start on the far side of their swept section.
            Quarters(Slip+V(0,0,11.4f),13.7f,4,0);
            Quarters(Slip+V(-16,0,2.9f),12,3,1);
            Quarters(Slip+V(-39,0,12.7f),16,2,2);
            Quarters(Slip+V(27.6f,0,5.4f),13,2,3);
            Quarters(Slip+V(16.7f,0,14.5f),9,3,4);
            foreach(int s in sides)
            {
                var pole=Slip+V(-7+s*22,0,-2.81f);
                frame.Pole(pole,pole+Up(8.82f),.122f,.092f,timber);
                frame.Box(pole+Up(8.31f),V(.13f,.15f,1.8f),zinc);
                Solid(pole+Up(4.27f),V(.24f,8.54f,.24f));
                var bin=pole+V(.6f,0,.35f);
                frame.Pole(bin,bin+Up(.92f),.323f,.328f,jade,14);
                close.Pole(bin+Up(.9f),bin+Up(.99f),.37f,.37f,zinc,15);
                for(int k=0;k<3;k++)close.Pole(bin+Up(.135f+k*.31f),bin+Up(.178f+k*.31f),.34f,.34f,zinc,15);
            }
            var start=Slip+V(-29,8.51f,-2.81f);
            for(int i=-1;i<2;i++)Wire(start+V(0,0,i*.7f),start+V(44,0,i*.7f),1.83f+.4f*i,false);
            Wire(Slip+V(-15,9.81f,3),Slip+V(0,9.49f,11.4f),1.13f,true);
            Wire(Slip+V(5,9,11.4f),Slip+V(24,7.71f,5.4f),.99f,true);
            Wire(Slip+V(-40,7.7f,12.7f),Slip+V(-21,8.1f,3),1.36f,true);
            // Steam vents are behind the workshops and stop below the crane.
            for(int i=0;i<4;i++)
            {
                Vector3 exhaust=Slip+V(-31+i*13,0,14);
                Cloth(exhaust,exhaust+V(4,14,0),V(6,0,1),C(0xfed8b4),2);
            }
        }
        void Wire(Vector3 start,Vector3 end,float sag,bool laundry)
        {
            Vector3 At(float u)=>Vector3.Lerp(start,end,u)-Up(4*sag*u*(1-u));
            var dyes=new[]{chalk,rust,C(0xffc453),C(0x448e9b)};
            for(int i=0;i<32;i++)
            {
                var a=At(i/32f);var b=At((i+1)/32f);
                frame.Pole(a,b,.028f,.029f,iron,4);
                if(!laundry || i%3!=0 || i==0 || i>27)continue;
                frame.surface=FinishID.Linen;
                int k=0;
                for(int j=0;j<=6;j++)
                {
                    var q=At((i+j/3f)/32f);
                    var shade=dyes[i%4]*(.98f+.13f*Cos(j*2+i));
                    k=frame.Point(q,Vector3.back,shade,.12f);
                    frame.Point(q+V(0,-1.38f+.43f*Sin(i)+.042f*Cos(4*j),.18f*Sin(j+i)),Vector3.back,shade*.81f,.98f);
                    if(j>0)frame.Quad(k-2,k-1,k+1,k);
                }
                frame.surface=FinishID.Iron;
                close.Box(a,V(.061f,.162f,.081f),timber);
            }
        }

        void BayWall(Vector3 p,Vector3 size,Color tone)
        {
            frame.Box(p,size,tone);
            Solid(p,size);
        }
        // Weathered patch courses are packed as quads. No brick-by-brick colliders.
        void Brick(Vector3 p,int courses,int n)
        {
            close.surface=FinishID.Stone;
            for(int j=0;j<courses;j++)
            for(int i=0;i<n;i++)
            {
                var a=p+V((i+(j%2)*.5f)*.319f,.138f*j,-Pick(.003f,.009f));
                var b=a+V(.304f,0,0);
                close.Face(a,a+Up(.126f),b+Up(.126f),b,rust*Pick(.83f,1.18f));
            }
        }
        void Louver(Vector3 p,Color color)
        {
            frame.surface=FinishID.Iron;
            frame.Box(p,V(1.88f,1.76f,.218f),iron);
            frame.surface=FinishID.Glow;
            frame.Box(p+V(0,0,-.113f),V(1.72f,1.57f,.059f),color);
            frame.surface=FinishID.Iron;
            close.Box(p+V(0,.22f,-.162f),V(1.74f,.064f,.067f),iron);
            close.Box(p+V(0,0,-.159f),V(.066f,1.61f,.072f),iron);
            frame.Box(p+V(0,-.936f,-.115f),V(2.07f,.113f,.41f),chalk);
        }
        void TinRoof(Vector3 p,float width,Color tint)
        {
            frame.surface=FinishID.Iron;
            int n=CeilToInt(width/.177f);
            var slope=Quaternion.Euler(-8,0,0);
            frame.Box(p,V(width,.061f,1.97f),tint,slope);
            Solid(p,V(width,.091f,1.97f),slope);
            for(int j=0;j<n;j++)
            {
                var a=p+V(((j+.5f)/n-.5f)*width,.027f,0);
                close.Box(a,V(.054f,.064f,1.968f),tint*Pick(.79f,1.35f),slope);
                if(j%4==1)
                {
                    var q=a+V(0,-.1f,-.966f);
                    close.Box(q,V(.154f,.033f,.26f),rust*Pick(.58f,1.01f),slope);
                }
            }
            foreach(int s in sides)
            {
                var v=p+V((width*.5f-.17f)*s,0,0);
                Rod(frame,v+V(0,-.79f,.95f),v+V(0,-.165f,-.66f),.075f,iron);
            }
        }
        void Quarters(Vector3 p,float width,int floors,int variant)
        {
            // North party wall, side buttresses and recessed laundry loggias.
            float depth=10.72f;
            float h=floors*3.41f;
            frame.surface=FinishID.Plaster;
            BayWall(p+V(0,h*.5f,depth*.5f),V(width,h,depth),variant%2==1?C(0x906558):C(0xaf735b));
            for(int i=0;i<floors;i++)
            {
                var at=p+Up(i*3.41f);
                frame.surface=FinishID.Stone;
                frame.Box(at+V(0,3.31f,depth*.5f),V(width+.47f,.225f,depth+.44f),C(0xbfb5a5));
                foreach(int s in sides)
                {
                    frame.Box(at+V(s*(width*.5f-.01f),1.71f,-.002f),V(.27f,3.34f,.26f),chalk);
                    var east=at+V(width*.5f*s,1.89f,5.21f);
                    for(int j=-1;j<2;j++)
                    {
                        var jamb=east+V(0,0,j*3.06f);
                        frame.Box(jamb,V(.14f,1.81f,1.911f),iron);
                        frame.Box(jamb+V(.077f*s,0,0),V(.039f,1.62f,1.74f),glassBlue);
                        close.Box(jamb+V(.097f*s,0,0),V(.066f,.053f,1.74f),chalk);
                    }
                }
                for(int j=-1;j<=1;j++)
                {
                    var atWindow=at+V(j*width*.31f,1.72f,-.021f);
                    Louver(atWindow,((j+i+variant)%3==0)?C(0xffbd6e):glassBlue);
                    if((j+i)%2==0)
                    {
                        close.Box(atWindow+V(0,-.771f,-.36f),V(1.73f,.31f,.3f),jade);
                        for(int k=-1;k<=1;k++)BellTown.Spray(close,atWindow+V(k*.59f,-.46f,-.39f),.376f,leaf,k+i,12);
                    }
                }
                Brick(at+V(-width*.5f+.29f,.12f,0),5,FloorToInt((width-.73f)/.319f));
                if(i==0 && variant is 1 or 3)TinRoof(at+V(.11f,2.88f,-.97f),width*.67f,variant==1?jade:rust);
                if(i==1)
                {
                    var a=at+V(-width*.39f,.024f,-1.2f);
                    frame.Box(at+V(0,0,-.62f),V(width*.78f,.14f,1.26f),chalk);
                    Solid(at+V(0,0,-.62f),V(width*.78f,.14f,1.26f));
                    Rail(a,a+V(width*.78f,0,0));
                }
            }
            var tank=p+V(width*.23f,h+.081f,4.31f);
            frame.surface=FinishID.Iron;
            frame.Pole(tank,tank+Up(2.27f),1.29f,1.29f,jade,24);
            Solid(tank+Up(1.21f),V(2.36f,2.43f,2.36f));
            frame.Pole(tank+Up(2.26f),tank+Up(2.53f),1.38f,1.02f,zinc,24);
            for(int i=0;i<5;i++)close.Pole(tank+Up(.14f+i*.48f),tank+Up(.184f+i*.48f),1.34f,1.34f,iron,20);
            var drain=p+V(width*.5f-.34f,0,-.18f);
            frame.Pole(drain,drain+Up(h+.34f),.083f,.085f,zinc);
            Rod(frame,drain+Up(h+.34f),tank+Up(.19f),.137f,zinc);
            var planter=p+V(-width*.28f,h+.35f,1.23f);
            frame.Box(planter,V(2.83f,.68f,.82f),rust);
            for(int k=-2;k<=2;k++)BellTown.Spray(frame,planter+V(.5f*k,.74f,0),.83f,leaf*Pick(.84f,1.3f),k,24);
        }
        void RepairBay(Vector3 p,bool main)
        {
            Vector3 At(float x,float y,float z)=>p+V(x,y,z);
            frame.surface=FinishID.Plaster;
            foreach(int s in sides)
            {
                BayWall(At(4.83f*s,2.03f,5.14f),V(.32f,4.06f,10.28f),chalk);
                BayWall(At(3.67f*s,2.03f,.174f),V(2.66f,4.06f,.34f),C(0x956653));
                Brick(At(3.67f*s-1.114f,.052f,0),28,6);
                frame.Box(At(2.39f*s,1.8f,-.08f),V(.193f,3.6f,.264f),jade);
                Solid(At(2.39f*s,1.8f,-.08f),V(.193f,3.6f,.264f));
                // Red-oxide plinth, worn paint and copper drain.
                frame.Box(At(3.7f*s,.25f,-.018f),V(2.6f,.54f,.085f),jade);
                frame.Pole(At(4.79f*s,0,-.12f),At(4.79f*s,4.37f,-.12f),.075f,.075f,zinc);
                var shade=At(3*s,3.85f,4);
                frame.Box(shade,V(.31f,.1f,2.17f),iron);
                shine.Box(shade-Up(.075f),V(.27f,.054f,2.01f),cream);
                var desk=At(4*s,.93f,5);
                frame.surface=FinishID.Oak;
                frame.Box(desk,V(1.16f,.144f,4.31f),oak);
                Solid(desk-Up(.43f),V(1.12f,.99f,4.32f));
                for(int j=-1;j<=1;j++)
                {
                    var cabinet=desk+V(0,-.46f,1.43f*j);
                    frame.surface=FinishID.Iron;
                    frame.Box(cabinet,V(1,.85f,1.39f),jade);
                    for(int k=-1;k<=1;k++)
                    {
                        close.Box(cabinet+V(-s*.5f,k*.26f,0),V(.064f,.246f,1.32f),zinc);
                        close.Box(cabinet+V(-s*.54f,k*.26f+.055f,0),V(.044f,.048f,.61f),iron);
                    }
                    var axle=desk+V(-s*.27f,.36f,j*1.4f);
                    frame.Pole(axle,axle+V(s*.47f,0,0),.286f,.269f,iron,16);
                    close.Pole(axle,axle-V(s*.076f,0,0),.201f,.159f,brass,16);
                    close.Pole(axle,axle-V(s*.15f,0,0),.066f,.055f,iron);
                    for(int k=0;k<9;k++)
                    {
                        var bolt=axle+V(0,.143f*Cos(k*.698f),.143f*Sin(k*.698f));
                        close.Pole(bolt,bolt-V(.089f*s,0,0),.015f,.015f,zinc,6);
                    }
                }
                // Work light in a wire cage just inside the entry.
                Lantern(At(2.51f*s,2.43f,-.2f));
                frame.surface=FinishID.Plaster;
            }
            BayWall(At(0,2,10.11f),V(10,4.03f,.31f),C(0xc7c4af));
            BayWall(At(0,3.765f,.12f),V(4.73f,.62f,.5f),zinc);
            BayWall(At(0,4.16f,5.1f),V(10.25f,.24f,10.55f),chalk);
            TinRoof(At(0,3.78f,-1.02f),7.6f,main?C(0xa45c41):jade);
            for(int k=-1;k<=1;k++)Louver(At(2.84f*k,2.61f,9.91f),C(0x9c7356));
            // Shutters roll up from a transom, never down on anyone's head.
            var curtain=new BayMesh{surface=FinishID.Iron};
            for(int k=0;k<11;k++)curtain.Box(V(0,-.122f*k-.06f,0),V(4.61f,.115f,.107f),k==10?rust:jade*Pick(.91f,1.11f));
            var roll=Batch(curtain,"Shed door • roller",surface);
            roll.position=At(0,3.73f,-.021f);
            if(main)roller=roll;
            // Roof garden with a view of the actual harbour. Gap on the
            // western rail matches the top of the street stair.
            var roof=At(0,4.28f,0);
            foreach(int s in sides)
            {
                var a=roof+V(4.94f*s,0,.087f);
                Rail(a,a+V(0,0,main&&s==-1?7.81f:10.01f));
                var bed=roof+V(4.21f*s,.229f,4.41f);
                frame.Box(bed,V(.86f,.493f,5.1f),rust);
                Solid(bed,V(.86f,.493f,5.1f));
                for(int j=0;j<6;j++)
                {
                    var herb=bed+V(0,.47f,j*.78f-1.96f);
                    BellTown.Spray(frame,herb,.605f,leaf*Pick(.89f,1.31f),j,19);
                    if(j==1)for(int k=0;k<8;k++)Frond(frame,herb,k*2.4f,1.12f,leaf,2.5f,1.76f);
                }
            }
            Rail(roof+V(-4.94f,0,.087f),roof+V(4.94f,0,.087f));
            Rail(roof+V(-4.94f,0,10.15f),roof+V(4.94f,0,10.15f));
            if(!main)return;
            var bottom=At(-6.47f,0,-.75f);
            Vector3 span=V(0,4.28f,8.75f);
            var turn=Quaternion.LookRotation(span);
            Solid(bottom+span*.5f+turn*V(0,-.139f,0),V(2.84f,.31f,span.magnitude+.056f),turn);
            frame.surface=FinishID.Stone;
            for(int i=0;i<25;i++)
            {
                var at=bottom+span*((i+.5f)/25);
                frame.Box(at-Up(.066f),V(2.84f,.291f,.35f),C(0xb6ac97));
                close.Box(at+V(0,.059f,-.138f),V(2.84f,.028f,.071f),straw);
            }
            foreach(int s in sides)Rail(bottom+V(1.3f*s,0,0),bottom+span+V(1.3f*s,0,0));
            Deck(p.x-6.47f,roof.y,p.z+9.16f,2.96f,2.32f);
            Rail(roof+V(-7.76f,0,8),roof+V(-7.76f,0,10.26f));
            Rail(roof+V(-7.76f,0,10.26f),roof+V(-4.94f,0,10.26f));
            foreach(int s in sides)frame.Box(At(-6.47f+.97f*s,1.94f,9.71f),V(.23f,3.99f,.24f),iron);
        }
    }
}
