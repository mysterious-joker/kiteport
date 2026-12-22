using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {

        // The wall at the back of the garage stays clear of both the
        // vehicle lane and the passage that crosses the house behind it.
        static void GarageBench(Transform f,BayMesh m,BayMesh fine)
        {
            var q=Quaternion.identity;
            Color rubber=C(0x303034),steel=C(0x968e83);
            var basePt=V(-6.82f,.016f,8);
            Block(f,basePt+Up(.454f),V(1.104f,.909f,1.104f));
            m.surface=FinishID.Oak;
            Board(m,basePt+Up(.049f),q,1.2f,.095f,1.2f,.016f,cherry);
            foreach(int side in signs)m.Box(basePt+V(side*.48f,.066f,0),V(.091f,.094f,1.229f),cider);
            for(int k=0;k<3;k++)
            {
                var tyre=basePt+Up(.109f+.264f*k);
                m.surface=FinishID.Leather;
                Spin(m,tyre,q,rubber,30,(.302f,.021f),(.358f,.004f),(.445f,0),(.498f,.035f),
                    (.513f,.052f),(.517f,.212f),(.497f,.237f),(.441f,.264f),(.37f,.264f),(.298f,.243f),
                    (.296f,.031f),(.302f,.021f));
                fine.surface=FinishID.Leather;
                for(int j=0;j<37;j++)
                {
                    var spin=Yaw(360f*(j+.33f*k)/37f);
                    foreach(int side in signs)
                        fine.Box(tyre+spin*V(0,.132f+side*.04f,.519f),V(.067f,.085f,.024f),
                            C(0x3d3b3f),spin*Quaternion.Euler(0,0,22*side));
                }
                if(k==2)
                {
                    m.surface=FinishID.Iron;
                    Spin(m,tyre,q,steel,32,(.276f,.039f),(.295f,.042f),(.302f,.238f),
                        (.318f,.246f),(.314f,.265f),(.288f,.265f),(.276f,.245f),(.276f,.039f));
                    m.Pole(tyre+Up(.138f),tyre+Up(.242f),.108f,.094f,steel,24);
                    for(int j=0;j<6;j++)
                    {
                        var d=Ring(PI*j/3);
                        m.Pole(tyre+d*.07f+Up(.177f),tyre+d*.292f+Up(.212f),.049f,.033f,steel,8);
                        fine.surface=FinishID.Iron;
                        fine.Pole(tyre+d*.062f+Up(.239f),tyre+d*.062f+Up(.268f),.019f,.019f,dark,6);
                    }
                }
            }

            var desk=V(-4.3f,0,8.46f);
            var top=desk+Up(.861f);
            Table(f,m,desk,3.16f,1.16f);
            Board(m,top+Up(.018f),q,3.183f,.034f,1.177f,.014f,C(0x9a674d));
            var wall=V(-4.3f,1.693f,9.124f);
            Board(m,wall,Quaternion.Euler(90,0,0),3.189f,.109f,1.346f,.02f,walnut);
            for(int i=0;i<10;i++)m.Box(wall+V((i-4.5f)*.309f,0,-.061f),V(.304f,1.265f,.023f),cherry);
            fine.surface=FinishID.Iron;
            for(int i=0;i<6;i++)
            {
                float size=.043f+.004f*i;
                var upper=wall+V(.25f+.202f*i,.344f,-.154f);
                fine.Pole(upper-V(0,0,.04f),upper+V(0,0,.103f),.018f,.021f,dark,9);
                Bead(fine,upper,Quaternion.Euler(90,0,0),size,.014f,steel);
                var lower=upper-Up(size*8);
                fine.Pole(upper-Up(size),lower+Up(size),.023f,.026f,steel,8);
                foreach(int side in signs)
                    Threading(fine,t=>lower+DialPoint(2.145f*t*side)*size,7,.018f,steel);
            }
            var gear=wall+V(-.817f,0,-.172f);
            m.surface=FinishID.Brass;
            Gear(m,gear,.367f,brass);
            m.surface=FinishID.Iron;
            m.Pole(gear+V(0,0,.137f),gear-V(0,0,.092f),.047f,.044f,steel,16);
            var box=top+V(-.866f,.034f,-.146f);
            Board(m,box+Up(.137f),q,.889f,.274f,.436f,.019f,piping);
            Board(m,box+Up(.286f),q,.893f,.052f,.446f,.021f,C(0xb84d32));
            fine.surface=FinishID.Brass;
            foreach(int side in signs)fine.Box(box+V(.272f*side,.236f,-.225f),V(.065f,.09f,.016f),marigold);
            Bend(fine,Vector3.forward,dark,.022f,16,7,t=>box+V(.223f*Cos(t*PI),.307f+.121f*Sin(t*PI),0));
            fine.surface=FinishID.Iron;
            for(int i=0;i<7;i++)
            {
                var bolt=top+V(.139f+.26f*Sin(i*3),.034f,-.211f+.16f*Cos(i*2));
                fine.Pole(bolt,bolt+Up(.024f),.045f,.045f,steel,6);
                fine.Pole(bolt+Up(.024f),bolt+Up(.032f),.023f,.023f,dark,8);
            }
            fine.surface=m.surface=FinishID.Auto;
        }
    }
}
