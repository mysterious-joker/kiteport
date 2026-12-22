using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        static void ShopLamp(BayMesh m,Vector3 p,Color color)
        {
            var q=Quaternion.identity;
            m.surface=FinishID.Iron;
            m.Pole(p+Up(.102f),p+Up(1.82f),.011f,.012f,ink,7);
            Spin(m,p,q,color,24,(.278f,-.055f),(.321f,-.046f),(.328f,-.022f),(.321f,-.016f),
                (.213f,.024f),(.172f,.089f),(.106f,.176f),(.063f,.184f));
            m.surface=FinishID.Brass;
            Bead(m,p+Up(-.029f),q,.322f,.009f,brassLip);
            Spin(m,p,q,brassBase,12,(.082f,.16f),(.087f,.195f),(.051f,.198f),
                (.041f,.262f),(.016f,.269f));
            Spin(m,p,q,brassBase,12,(.008f,1.578f),(.026f,1.597f),(.05f,1.664f),(.112f,1.688f),(.125f,1.814f));
            m.surface=FinishID.Glow;
            Spin(m,p,q,porcelain,24,(0,-.156f),(.08f,-.151f),(.182f,-.123f),(.244f,-.059f),(.28f,-.022f));
            m.surface=FinishID.Auto;
        }

        static void ShopCounter(Transform f,BayMesh m,Vector3 p,Color tone,bool cafe)
        {
            float top=cafe?1.07f:1.01f;
            float z=cafe?.675f:.565f;
            var q=Quaternion.identity;
            Block(f,p+Up(top*.5f),V(4.23f,top,z*2));
            m.surface=FinishID.Oak;
            Board(m,p+Up(top-.049f),q,4.23f,.098f,z*2,.017f,C(0x915130));
            m.Box(p+Up(.45f),V(3.997f,.88f,2*z-.22f),tone*.74f);
            Board(m,p+Up(.116f),q,4.1f,.183f,2*z-.144f,.021f,bentOak);
            Board(m,p+Up(top-.142f),q,4.12f,.093f,z*2-.110f,.017f,tone);
            foreach(int s in signs)
            {
                float h=top-.414f;
                for(int i=0;i<6;i++)
                {
                    var post=p+V((i-2.5f)*.789f,.211f,s*(z-.104f));
                    m.Box(post+Up(h*.499f),V(.075f,h+.05f,.069f),tone);
                    if(i==5)continue;
                    var panel=post+V(.3945f,h*.5f,s*.021f);
                    Board(m,panel,Quaternion.Euler(90,0,0),.583f,.032f,h-.098f,.014f,tone);
                    m.Box(panel+V(0,-h*.5f+.018f,0),V(.733f,.045f,.037f),tone);
                }
                var pull=p+V(1.977f*s,.468f,0);
                m.Box(pull,V(.11f,.533f,2*z-.275f),tone);
                m.surface=FinishID.Brass;
                m.Box(p+V(0,top-.119f,s*(z-.051f)),V(4.071f,.014f,.021f),brassLip);
                m.Box(p+V(0,.194f,s*(z-.068f)),V(4.061f,.016f,.013f),brassBase);
                m.surface=FinishID.Oak;
            }
            m.surface=FinishID.Auto;
        }

        static void ShopJoinery(BayMesh m,float halfWidth,float d,Color tone)
        {
            m.surface=FinishID.Oak;
            foreach(int s in signs)
            {
                m.Box(V(s*(halfWidth-.195f),.517f,.5f*d),V(.09f,.834f,d-.22f),tone*.858f);
                m.Box(V(s*(halfWidth-.225f),.097f,.5f*d),V(.133f,.187f,d-.33f),bentOak);
                m.Box(V(s*(halfWidth-.246f),.888f,.5f*d),V(.191f,.063f,d-.158f),tone);
                m.Box(V(s*(halfWidth-.274f),.814f,.5f*d),V(.061f,.035f,d-.203f),C(0xc49963));
                for(int i=0;i<16;i++)
                    m.Box(V(s*(halfWidth-.239f),.488f,.23f+(d-.46f)*i/15),V(.097f,.639f,.057f),tone);
                float w=halfWidth-1.52f,x=s*(halfWidth-.5f*w);
                m.Box(V(x,.48f,.177f),V(w,.88f,.07f),tone);
                m.Box(V(x,.123f,.223f),V(w,.202f,.114f),bentOak);
                m.Box(V(x,.822f,.224f),V(w,.035f,.084f),C(0xb89263));
                m.Box(V(x,.886f,.242f),V(w,.055f,.184f),tone);
                for(int i=0;i<=7;i++)
                    m.Box(V(x+w*(i/7f-.5f),.485f,.222f),V(.058f,.626f,.035f),tone*.91f);
            }
            m.surface=FinishID.Auto;
        }
    }
}
