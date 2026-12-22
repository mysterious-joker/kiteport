using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class CanopyWalk
    {
        void MillYard()
        {
            var origin=V(-1330,14,501);
            Vector3 Road(float d,float side)
            {
                float u=d/48.5f;
                return origin+V(side-4.3f*Sin(2*PI*u)*Sin(PI*u),0,d);
            }
            int[] flowers={0xdd688e,0xf0e8c7,0x928ddb,0xf5b12b};
            foreach(int s in sides)
            {
                // Split chestnut rails trace the existing stone coping. Breaks
                // in the runs admit riders from each mill and each field.
                for(int i=0;i<9;i++)
                {
                    if((s<0 && i<4)||i==5)continue;
                    var a=Road(i*2.74f,s*5.95f);
                    var b=Road((i+1)*2.74f,s*5.95f);
                    Fence(a,b);
                }
                for(int i=0;i<191;i++)
                {
                    float d=Pick(0,26);
                    if(s<0 && d<10 && d>2)continue;
                    var p=Road(d,s*Pick(4.89f,8.26f));
                    Meadow(p,Pick(.175f,.421f),false,i%4==0?flowers[FloorToInt(.2f*d)%4]:0);
                }
                for(int i=0;i<52;i++)
                {
                    var p=Road(Pick(35,46),s*Pick(5,6.8f));
                    Meadow(p,Pick(.169f,.392f),false,i%3==0?flowers[(i/12)%4]:0);
                }
                for(int i=0;i<5;i++)
                {
                    var p=Road(Pick(0,25),s*Pick(6.7f,8.94f));
                    for(int j=0;j<6;j++)BellTown.Spray(close,p+Up(.481f)+Ring(j*2.4f)*.54f,.783f,
                        Color.Lerp(leaf,C(0x8faa43),Pick(.2f,.77f)),j,12);
                }
                Cloth(Road(20,s*11),Road(20,s*11)+Up(5.72f),V(7,0,1),chalk,2);
            }
            Wagon(origin+V(-7.93f,0,5.58f),-13);
            FlourHouse(origin+V(-9.41f,0,36.81f));
            GranaryLink(origin+V(15.8f,0,31.71f));
            var light=origin+V(8.65f,0,37.01f);
            frame.surface=FinishID.Oak;
            frame.Box(light+Up(1.48f),V(.245f,2.96f,.245f),timber);
            Rod(frame,light+V(-1.39f,2.79f,0),light+V(.19f,2.79f,0),.163f,oak);
            Rod(frame,light+V(-.93f,2.79f,0),light+Up(1.91f),.115f,timber);
            Solid(light+Up(1.5f),V(.25f,3,.25f));
            close.Pole(light+V(-1.18f,2.51f,0),light+V(-1.18f,2.83f,0),.025f,.025f,iron);
            Lantern(light+V(-1.18f,1.88f,0));
            Fence(light,light+V(2.21f,0,.09f));
            Fence(light+V(2.21f,0,.09f),light+V(4.59f,0,.19f));
            for(int i=0;i<24;i++)Meadow(light+V(Pick(-.25f,4.7f),0,Pick(-.78f,.45f)),Pick(.31f,.55f),false,i%2==1?flowers[i%4]:0);
            for(int j=0;j<5;j++)
            {
                var foot=origin+V(-11.43f+(j%3)*.79f,0,32.48f+(j/3)*.77f);
                Cask(foot);
            }
            // A cart can clear both approaches. No new collider spans the
            // road below the four-metre mark.
        }
        void Cask(Vector3 foot)
        {
            frame.surface=FinishID.Oak;
            frame.Pole(foot,foot+Up(.49f),.288f,.357f,oak,16);
            frame.Pole(foot+Up(.49f),foot+Up(.98f),.357f,.284f,oak,16);
            close.surface=FinishID.Iron;
            for(int i=0;i<4;i++)
            {
                var r=.312f+.046f*Min(i,3-i);
                close.Pole(foot+Up(.06f+.283f*i),foot+Up(.102f+.283f*i),r,r,iron,16);
            }
            Solid(foot+Up(.49f),V(.613f,.98f,.613f));
        }
        void Fence(Vector3 a,Vector3 b)
        {
            frame.surface=FinishID.Oak;
            var span=b-a;
            var q=Quaternion.LookRotation(span);
            foreach(int s in sides)
            {
                var foot=s<0?a:b;
                frame.Box(foot+Up(.55f),V(.16f,Pick(1.18f,1.37f),.14f),timber,q*Yaw(Pick(-9,9)));
                for(int k=0;k<2;k++)close.Pole(foot+Up(.4f+k*.419f),foot+Up(.44f+k*.42f),.127f,.127f,iron,7);
            }
            Solid((a+b)*.5f+Up(.52f),V(.126f,1.06f,span.magnitude),q);
            for(int i=0;i<2;i++)frame.Box((a+b)*.5f+Up(.41f+.43f*i),V(.123f,.155f,span.magnitude),oak*Pick(.82f,1.1f),q);
        }
        void GranaryLink(Vector3 p)
        {
            Deck(p.x,p.y+4.68f,p.z,2.83f,13.58f);
            Rail(p+V(-1.33f,4.68f,-6.72f),p+V(-1.33f,4.68f,6.72f));
            Rail(p+V(1.33f,4.68f,-3.83f),p+V(1.33f,4.68f,3.83f));
            foreach(int s in sides)
            {
                var a=p+V(0,4.68f,5.26f*s);
                Rail(a+V(-1.33f,0,s*1.46f),a+V(1.34f,0,s*1.46f));
                var bottom=a+V(11.63f,-4.68f,0);
                var span=a+V(1.4f,0,0)-bottom;
                var q=Quaternion.LookRotation(span);
                Solid(bottom+span*.5f+q*V(0,-.127f,0),V(2.82f,.312f,span.magnitude+.05f),q);
                for(int i=0;i<28;i++)
                {
                    var centre=bottom+span*((i+.5f)/28);
                    frame.Box(centre-Up(.057f),V(.376f,.247f,2.82f),oak*Pick(.85f,1.086f));
                    close.Box(centre+V(.169f,.022f,0),V(.031f,.061f,2.82f),timber);
                }
                foreach(int side in sides)
                {
                    var edge=bottom+V(0,0,1.31f*side);
                    Rail(edge,edge+span);
                    Rod(frame,edge-Up(.31f),edge+span-Up(.31f),.24f,timber);
                    var post=a+V(1.18f*side,-4.68f,-.68f*s);
                    BayWall(post+Up(2.21f),V(.361f,4.42f,.36f),timber);
                    Rod(frame,post+Up(2.97f),post+V(0,4.35f,-1.94f*s),.205f,oak);
                    frame.Box(post+Up(.46f),V(.65f,.931f,.65f),rock);
                    BayWall(edge+span*.53f-Up(1.39f),V(.207f,2.29f,.22f),timber);
                }
                Lantern(a+V(-1.33f,1.17f,-.68f*s));
            }
        }
        // Open grist shed with a hand hoist, caulked studs and overlapping
        // pantiles. The north wall is kept clear of the firs and ditch.
        void FlourHouse(Vector3 p)
        {
            Vector3 A(float x,float y,float z)=>p+V(x,y,z);
            frame.surface=FinishID.Plaster;
            BayWall(A(0,1.71f,2.61f),V(7.8f,3.42f,.284f),cream);
            foreach(int s in sides)
            {
                BayWall(A(3.81f*s,1.71f,0),V(.256f,3.42f,5.4f),cream);
                BayWall(A(2.72f*s,1.71f,-2.61f),V(2.31f,3.42f,.242f),cream);
            }
            frame.surface=FinishID.Oak;
            var tile=new BayMesh{surface=FinishID.Slate};
            foreach(int s in sides)
            {
                for(int k=-1;k<=1;k++)
                {
                    frame.Box(A(3.8f*s,1.69f,k*2.654f),V(.393f,3.47f,.366f),timber);
                    if(k!=1)Rod(frame,A(3.951f*s,.55f,k*2.61f),A(3.95f*s,3.23f,(k+1)*2.61f),.175f,timber);
                    frame.Box(A(3.972f*s,.32f,k*1.81f),V(.39f,.61f,1.78f),rock*Pick(.83f,1.34f));
                }
                frame.Box(A(1.56f*s,1.7f,-2.65f),V(.218f,3.45f,.389f),timber);
                frame.Box(A(2.72f*s,1.26f,-2.77f),V(1.782f,2.52f,.169f),oak);
                for(int i=0;i<6;i++)
                    close.Box(A((1.978f+.294f*i)*s,1.251f,-2.855f),V(.286f,2.489f,.058f),oak*Pick(.83f,1.16f));
                foreach(int j in sides)frame.Box(A(2.72f*s,1.24f+.908f*j,-2.92f),V(1.86f,.123f,.108f),timber);
                Rod(frame,A(1.85f*s,.36f,-2.94f),A(3.62f*s,2.133f,-2.94f),.129f,timber);
                frame.Box(A(0,3.36f,s*2.67f),V(8,.28f,.36f),timber);
                frame.Face(A(-4,3.33f,s*2.61f),A(0,6.5f,s*2.61f),A(.021f,6.5f,s*2.61f),A(4,3.33f,s*2.61f),cream);
                for(int j=-2;j<=2;j++)
                    frame.Box(A(1.11f*j,4.91f-.449f*Abs(j),2.682f*s),V(.173f,3.16f-.888f*Abs(j),.214f),timber);
                var ridge=A(0,6.62f,0);var edge=A(s*4.73f,3.03f,0);
                var tilt=Quaternion.LookRotation(Vector3.forward,(Up(4.73f)+V(3.59f*s,0,0)).normalized);
                tile.Box((ridge+edge)*.5f,V(5.98f,.247f,7.23f),timber,tilt);
                for(int i=0;i<12;i++)
                for(int j=0;j<14;j++)
                {
                    var at=Vector3.Lerp(edge,ridge,(i+.52f)/12)+V(0,.161f,(j-6.5f)*.514f);
                    tile.Box(at,V(.528f,.169f,.501f),C(0x9e503c)*Pick(.78f,1.25f),tilt);
                }
                Lantern(A(1.43f*s,2.546f,-3.04f));
                Rod(frame,A(1.4f*s,3.31f,-2.64f),A(1.4f*s,3.31f,-3.13f),.069f,timber);
                for(int k=0;k<4;k++)Cask(A(2.83f*s,0,k-.9f));
            }
            Batch(tile,"Pan tiles • mill yard",surface,true,true,true);
            frame.Box(A(0,3.96f,-1.03f),V(.29f,.28f,6.92f),timber);
            frame.Pole(A(-.18f,3.66f,-4.22f),A(.18f,3.66f,-4.22f),.246f,.246f,brass,18);
            foreach(int s in sides)close.Pole(A(0,3.73f,-4.22f+s*.19f),A(0,1.48f,-4.22f+s*.19f),.028f,.028f,straw,6);
            frame.Pole(A(0,1.48f,-4.41f),A(0,1.48f,-4.03f),.045f,.045f,iron);
            Window(A(0,5.04f,-2.8f),.513f,Yaw(180));
            for(int k=0;k<7;k++)
            {
                var sock=A((k%3-1)*.88f,.44f+(k/3)*.671f,1.87f);
                frame.surface=FinishID.Linen;
                frame.Oval(sock,V(.46f,.441f,.461f),cream*Pick(.76f,1.04f),12,7,.088f);
                frame.Pole(sock+Up(.34f),sock+Up(.553f),.081f,.116f,timber);
            }
            Solid(A(0,.778f,1.84f),V(2.62f,1.56f,1.021f));
        }
    }
}
