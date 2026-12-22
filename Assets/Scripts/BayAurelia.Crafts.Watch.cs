using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        // The pendulum bob and pallets are on the same arbor. Each half
        // oscillation releases half the pitch of the fifteen-tooth wheel.
        void Movement(Transform f,BayMesh m,Vector3 foot)
        {
            var front=Quaternion.Euler(-90,0,0);
            Vector3 P(float x,float y,float z)=>foot+V(x,y,z);
            m.surface=FinishID.Oak;
            Board(m,foot+Up(.045f),Quaternion.identity,.566f,.09f,.232f,.011f,bentOak);
            Board(m,foot+Up(.083f),Quaternion.identity,.516f,.038f,.218f,.007f,C(0x8f4c2a));
            var axis=P(0,.327f,-.043f);
            var pivot=P(0,.51f,-.073f);
            m.surface=FinishID.Brass;
            foreach(int s in signs)
            {
                var leg=P(s*.213f,.09f,.08f);
                Spin(m,leg,Quaternion.identity,brassBase,10,(.037f,0),(.036f,.045f),(.022f,.051f),
                    (.015f,.184f),(.015f,.45f),(.024f,.455f),(.024f,.467f),(.005f,.48f));
                m.Pole(leg+Up(.398f),P(0,.51f,.08f),.011f,.042f,brassLip,8);
                m.Pole(leg+Up(.223f),P(0,.327f,.08f),.008f,.028f,brassBase,8);
            }
            m.Pole(axis-V(0,0,.018f),axis+V(0,0,.138f),.012f,.014f,brassLip,14);
            m.Pole(pivot-V(0,0,.023f),pivot+V(0,0,.155f),.012f,.012f,brassBase,14);
            // Rack, drum and a thumb-worn winding key behind the escape wheel.
            m.surface=FinishID.Iron;
            Spin(m,P(0,.327f,.059f),front,C(0x1c2739),32,(.111f,0),(.116f,.032f),(.106f,.041f),(.009f,.042f));
            m.surface=FinishID.Brass;
            for(int i=0;i<3;i++)Bead(m,P(0,.327f,.059f),front,.041f+.017f*i,.002f,brassLip);
            var key=P(-.183f,.156f,-.016f);
            m.Pole(key+V(0,0,-.056f),key+V(0,0,.108f),.01f,.01f,brassBase,10);
            foreach(int s in signs)Bead(m,key+V(.024f*s,0,-.052f),front,.023f,.005f,brassLip,12);
            var wheel=new BayMesh{surface=FinishID.Brass};
            Spin(wheel,Vector3.zero,front,brassLip,45,(.119f,-.008f),(.133f,-.008f),(.137f,0),
                (.133f,.008f),(.122f,.008f),(.119f,-.008f));
            for(int i=0;i<15;i++)
            {
                var d=DialPoint(i*2*PI/15);
                var q=Quaternion.Euler(0,0,-24*i);
                wheel.Box(d*.143f,V(.01f,.028f,.012f),brassLip,q*Quaternion.Euler(0,0,18));
                if(i%3==0)wheel.Box(.069f*d,V(.017f,.116f,.012f),brassLip,q);
            }
            watchWheel=FineWork(wheel,f,"Oren • deadbeat wheel");
            watchWheel.localPosition=axis;
            var pallet=new BayMesh{surface=FinishID.Iron};
            foreach(int s in signs)
            {
                Bend(pallet,Vector3.forward,ink,.007f,10,6,u=>V(.107f*u*s,-.071f*u*u,0));
                var tip=V(.107f*s,-.07f,0);
                pallet.Pole(tip,tip+V(0,0,.037f),.008f,.008f,ribbon,7);
            }
            pallet.surface=FinishID.Brass;
            pallet.Pole(Vector3.zero,V(0,-.347f,0),.005f,.006f,brassBase,9);
            Spin(pallet,V(0,-.352f,0),front,brassLip,22,(.001f,-.012f),(.039f,-.008f),
                (.043f,0),(.038f,.008f),(.018f,.015f),(.001f,.015f));
            watchAnchor=FineWork(pallet,f,"Oren • pallets and pendulum");
            watchAnchor.localPosition=pivot;
        }

        static void PocketWatch(BayMesh m,Vector3 p,Quaternion q,Color strap)
        {
            m.surface=FinishID.Leather;
            Board(m,p+Up(.004f),q,.204f,.008f,.325f,.003f,strap);
            p+=Up(.009f);
            m.surface=FinishID.Brass;
            Bead(m,p+q*V(0,.013f,.107f),q,.019f,.003f,brassLip,12);
            m.Pole(p+q*V(0,.013f,.07f),p+q*V(0,.013f,.088f),.011f,.014f,brassBase,9);
            Spin(m,p,q,brassLip,28,(.064f,0),(.076f,.009f),(.078f,.018f),(.073f,.028f),(.066f,.029f),(.065f,.017f));
            m.surface=FinishID.Porcelain;
            m.Pole(p+Up(.016f),p+Up(.021f),.068f,.068f,porcelain,32);
            m.surface=FinishID.Iron;
            for(int i=0;i<12;i++)m.Box(p+Up(.022f)+q*Ring(i*PI/6)*.055f,V(.003f,.002f,.01f),ink,q*Yaw(i*30));
            m.Pole(p+Up(.024f),p+Up(.024f)+q*Vector3.forward*.05f,.004f,.0016f,earl,6);
            m.Pole(p+Up(.024f),p+Up(.024f)+q*Ring(-PI/3)*.036f,.005f,.0016f,earl,6);
            m.Oval(p+Up(.026f),Vector3.one*.006f,brassBase,8,3);
        }

        void OrenBench(Transform f,BayMesh m,BayMesh fine,Vector3 counter,float depth)
        {
            var centre=counter+Up(1.01f);
            Vector3 P(float x,float z,float y=0)=>centre+V(x,y,z);
            fine.surface=FinishID.Linen;
            Board(fine,P(.638f,-.05f,.005f),Yaw(0),1.96f,.01f,.906f,.004f,C(0x2e5844));
            PocketWatch(fine,P(-.109f,-.226f,.01f),Yaw(-9),earl);
            PocketWatch(fine,P(.159f,-.185f,.01f),Yaw(3),cabernet);
            Movement(f,fine,P(.964f,-.052f,.01f));
            var dish=P(.532f,-.288f,.01f);
            fine.surface=FinishID.Porcelain;
            Spin(fine,dish,Yaw(0),porcelain,24,(.062f,0),(.091f,.017f),(.104f,.041f),(.101f,.043f),(.083f,.018f),
                (.058f,.01f),(.0001f,.01f));
            fine.surface=FinishID.Iron;
            for(int i=0;i<9;i++)
            {
                var a=dish+Ring(i*2.4f)*(.019f*Sqrt(i))+Up(.012f);
                fine.Pole(a,a+Up(.008f),.008f,.009f,i%2==0?ink:brassBase,6);
                fine.Box(a+Up(.008f),V(.014f,.002f,.002f),brassLip,Yaw(i*67));
            }
            foreach(int s in signs)
                fine.Pole(P(.248f,.138f,.019f),P(.623f,.047f+s*.033f,.016f),.009f,.0026f,brassLip,6);
            var eye=P(1.341f,-.216f,.012f);
            Spin(fine,eye,Yaw(0),ink,16,(.053f,0),(.049f,.039f),(.041f,.088f),(.041f,.112f),(.031f,.115f),(.031f,.072f));
            Bead(fine,eye+Up(.086f),Yaw(0),.041f,.003f,brassLip);
            fine.surface=FinishID.Porcelain;
            fine.Oval(eye+Up(.106f),V(.033f,.006f,.033f),C(0x78aeaf),16,5);
            // A bank of parts drawers sits on the left return.
            var top=P(-1.616f,.157f);
            m.surface=FinishID.Oak;
            m.Box(top+Up(.166f),V(.826f,.327f,.493f),bentOak);
            Board(m,top+Up(.352f),Yaw(0),.874f,.038f,.536f,.009f,C(0x985231));
            string[] en={"Springs","Hands","Keys"},zh={"游丝","表针","发条钥匙"};
            for(int i=0;i<3;i++)for(int j=0;j<2;j++)
            {
                var d=top+V((i-1)*.266f,.088f+.16f*j,-.26f);
                m.Box(d,V(.25f,.141f,.077f),C(0x915333)*(.86f+j*.051f));
                fine.surface=FinishID.Brass;
                Bend(fine,Vector3.up,brassLip,.008f,7,6,t=>d+V(.087f*Cos(t*PI),-.03f,-.032f-.04f*Sin(t*PI)));
                if(j!=1)continue;
                fine.Box(d+V(0,.026f,-.045f),V(.216f,.069f,.018f),brassLip);
                fine.surface=FinishID.Paper;
                fine.Box(d+V(0,.026f,-.055f),V(.195f,.058f,.005f),ink);
                Words.Sign(f,d+V(0,.025f,-.061f),0,.039f,en[i],zh[i]).fontStyle=FontStyle.Italic;
            }
            // A partly unrolled pattern card in a repaired watch cover.
            var card=P(-.796f,-.185f,.028f);
            fine.surface=FinishID.Leather;
            Board(fine,card-Up(.014f),Yaw(13),.572f,.027f,.358f,.006f,bentOak);
            fine.surface=FinishID.Paper;
            Board(fine,card+Up(.005f),Yaw(13),.529f,.012f,.31f,.003f,C(0xf3d79e));
            for(int i=0;i<8;i++)
                fine.Box(card+Yaw(13)*V(-.08f,.012f,.102f-i*.027f),V(.257f+.038f*Sin(i*7),.001f,.006f),bentOak,Yaw(13));
            var outline=card+Yaw(13)*V(.146f,.014f,.004f);
            Bead(fine,outline,Yaw(13),.079f,.0024f,ink);
            Bead(fine,outline,Yaw(13),.055f,.0018f,ink);
            // Window bench for delicate work, with the main clock cases behind Oren.
            var side=V(4.48f,0,3.12f);
            Table(f,m,side,1.26f,2.71f,.965f);
            for(int i=0;i<4;i++)
            {
                var basePoint=V((i-1.5f)*2.236f,0,depth-.83f);
                float r=i%2==0?.49f:.545f;
                float h=1.12f+1.29f*r+.35f*Cos(i*1.52f);
                Block(f,basePoint+Up(h*.5f),V(1.33f,h,.712f));
                var wood=i==2?earl:i%2==0?bentOak:C(0x853e22);
                m.surface=FinishID.Oak;
                m.Box(basePoint+Up(h*.5f),V(1.088f,h,.547f),wood);
                m.Box(basePoint+V(0,.49f*h,-.279f),V(.829f,.883f*h,.066f),ink);
                Board(m,basePoint+Up(.12f),Yaw(0),1.327f,.24f,.676f,.038f,wood);
                foreach(int s in signs)
                    Spin(m,basePoint+V(s*.491f,.19f,-.29f),Yaw(0),wood,9,(.092f,0),(.106f,.087f),(.067f,.132f),
                        (.05f,h*.7f),(.102f,h*.72f),(.087f,h-.17f));
                var face=basePoint+V(0,h,-.39f);
                m.Pole(face,face+Vector3.forward*.562f,r*1.21f,r*1.17f,wood,22);
                m.surface=FinishID.Paper;
                Dial(m,face,r,false,13-i*29);
                m.surface=FinishID.Brass;
                Bead(m,face+Vector3.back*(.103f*r),Quaternion.Euler(-90,0,0),r*.948f,.017f,brassLip,32);
                m.Pole(face-Up(r),face-Up(h-.444f),.016f,.023f,brassBase);
                m.Oval(face-Up(h-.468f),V(.17f,.176f,.046f),brassLip);
            }
            m.surface=fine.surface=FinishID.Auto;
            fine.Box(side+Up(.978f),V(.936f,.026f,1.36f),jade);
            fine.surface=FinishID.Brass;
            foreach(int sign in signs){
                var pin=side+V(sign*.18f,.99f,0);
                fine.Pole(pin,pin+Up(.38f),.019f,.012f,brassBase,8);
            }
            Gear(fine,side+Up(1.343f),.33f,brass);
            TeaService(fine,side+V(0,.966f,-.96f),Yaw(16),false,true);
        }
    }
}
