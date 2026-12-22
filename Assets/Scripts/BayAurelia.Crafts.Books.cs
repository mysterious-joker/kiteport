using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        static void UsedBook(BayMesh m,Vector3 p,Quaternion q,float w,float h,float d,Color cover,FinishID finish,bool detailed=true)
        {
            // Origin at the foot of the spine, opening along +Z.
            Vector3 P(float x,float y,float z)=>p+q*V(x,y,z);
            m.surface=FinishID.Paper;
            m.Box(P(0,h*.5f,d*.52f),V(w-.012f,h-.013f,d*.886f),C(0xe8c990),q);
            m.surface=finish;
            foreach(int s in signs)m.Box(P(.5f*(w-.008f)*s,h*.5f,d*.5f),V(.008f,h,d),cover,q);
            m.Box(P(0,h*.5f,.007f),V(w,h,.021f),cover,q);
            if(!detailed)return;
            foreach(float t in new[]{.117f,.19f,.72f,.907f})
            {
                m.surface=t>.8f || t<.15f?FinishID.Brass:finish;
                m.Box(P(0,t*h,-.005f),V(w,.008f,.008f),t>.8f || t<.15f?brassBase:cover*1.17f,q);
            }
            m.surface=FinishID.Oak;
            m.Box(P(0,.582f*h,-.004f),V(w*.81f,.153f*h,.006f),cover*.587f,q);
            m.surface=FinishID.Brass;
            for(int i=0;i<3;i++)
                m.Box(P(0,h*(.643f-.044f*i),-.008f),V(w*(i==2?.327f:.527f),.0035f,.003f),brassLip,q);
            for(int i=0;i<3;i++)
            {
                m.surface=FinishID.Paper;
                m.Box(P(w*(i-1)*.22f,h-.007f,d*.54f),V(.005f,.005f,d*.85f),C(0xd8b383),q);
            }
        }

        void DogEar(Transform f,BayMesh m,BayMesh fine,Vector3 counter,float depth)
        {
            var q=Quaternion.identity;
            Color[] covers={earl,bentOak,C(0xb14b2a),ink,C(0x637445),C(0xd08b35),cabernet,C(0x5d4a5e)};
            string[] names={"Travel","Poetry","Tales"}, local={"游记","诗歌","故事"};
            for(int side=-1;side<=1;side++)
            {
                var baseP=V(2.783f*side,0,depth-.63f);
                Block(f,baseP+Up(1.53f),V(2.614f,3.06f,.606f));
                m.surface=FinishID.Oak;
                m.Box(baseP+V(0,1.49f,.239f),V(2.545f,2.977f,.071f),bentOak*.71f);
                foreach(int s in signs)
                {
                    m.Box(baseP+V(s*1.216f,1.47f,0),V(.115f,2.938f,.539f),bentOak);
                    m.Box(baseP+V(s*1.216f,1.47f,-.259f),V(.153f,2.978f,.093f),C(0x783622));
                    m.Box(baseP+V(s*1.25f,1.47f,-.302f),V(.017f,2.984f,.03f),C(0xaf7540));
                }
                Board(m,baseP+Up(.102f),q,2.649f,.204f,.641f,.018f,bentOak);
                Board(m,baseP+Up(2.984f),q,2.647f,.128f,.66f,.022f,bentOak);
                Board(m,baseP+Up(3.066f),q,2.677f,.063f,.683f,.011f,C(0x814029));
                var rng=new System.Random(571+side);
                float Roll()=>(float)rng.NextDouble();
                for(int tier=0;tier<=6;tier++)
                {
                    var start=baseP+Up(tier*.451f+.214f);
                    m.surface=FinishID.Oak;
                    m.Box(start,V(2.357f,.046f,.473f),C(0x804122));
                    m.Box(start-Vector3.forward*.246f,V(2.387f,.071f,.056f),C(0x944f2d));
                    if(tier==6)continue;
                    bool gap=(tier+side)%3!=0;
                    for(float x=-1.109f;x<1.01f;)
                    {
                        float w=.054f+.066f*Roll();
                        if(gap && x>.186f && x<.35f){x=.467f;continue;}
                        var color=covers[rng.Next(covers.Length)]*(.75f+.22f*Roll());
                        UsedBook(tier==2 || tier==3?fine:m,start+V(x+w*.5f,.024f,-.19f+.07f*Roll()),q,w,.277f+.116f*Roll(),
                            .22f+.111f*Roll(),color,Roll()>.63f?FinishID.Linen:FinishID.Leather,tier==2 || tier==3);
                        x+=w+.006f;
                    }
                    if(gap)
                        UsedBook(m,start+V(.374f,.038f,-.186f),Quaternion.Euler(0,0,-9),.062f,.333f,.268f,earl,FinishID.Linen);
                }
                var tab=baseP+V(0,1.117f,-.295f);
                m.Box(tab,V(.729f,.143f,.05f),bentOak);
                m.Box(tab+Vector3.back*.026f,V(.663f,.096f,.011f),ink*.8f);
                Words.Sign(f,tab+Vector3.back*.035f,0,.081f,names[side+1],local[side+1]);
            }
            // Brass screw press, a book still clamped under its platen.
            var baseBox=counter+V(-1.471f,1.01f,-.054f);
            var dye=C(0x255449);
            fine.surface=FinishID.Oak;
            Board(fine,baseBox+Up(.038f),q,.776f,.076f,.547f,.018f,bentOak);
            UsedBook(fine,baseBox+V(-.185f,.11f,-.218f),Quaternion.Euler(0,0,-90),.068f,.368f,.392f,cabernet,FinishID.Leather);
            fine.surface=FinishID.Iron;
            Board(fine,baseBox+Up(.176f),q,.51f,.066f,.447f,.014f,dye);
            foreach(int s in signs)
            {
                Spin(fine,baseBox+V(.304f*s,.076f,0),q,dye,12,(.051f,0),(.05f,.037f),(.024f,.046f),
                    (.023f,.435f),(.038f,.459f),(.044f,.482f));
                fine.Oval(baseBox+V(.29f*s,.546f,0),V(.064f,.058f,.058f),dye,10,4);
            }
            Board(fine,baseBox+Up(.569f),q,.67f,.087f,.123f,.031f,dye);
            var screw=baseBox+Up(.201f);
            fine.surface=FinishID.Brass;
            fine.Pole(screw,screw+Up(.49f),.023f,.022f,brassBase,14);
            Bend(fine,Vector3.up,brassLip,.004f,135,4,u=>screw+Up(.475f*u)+Ring(PI*30*u)*.023f);
            Bead(fine,screw+Up(.481f),q,.188f,.017f,brassBase);
            foreach(int s in signs)
                fine.Pole(screw+Up(.475f),screw+V(.188f*s,.481f,0),.013f,.009f,brassLip,8);
            // Bare right-hand end receives Ada's parcel during her morning round.
            void Stack(Vector3 p,int count,float fade)
            {
                for(int j=0;j<count;j++)
                {
                    float h=.364f-.027f*(j%3);
                    var tilt=Yaw(14*Sin(j*9.07f));
                    var c=Color.Lerp(covers[(j*5+3)%covers.Length],biscuit,fade);
                    UsedBook(fine,p+Up(.033f+.066f*j)+tilt*V(-h*.5f,0,-.117f),
                        tilt*Quaternion.Euler(0,0,-90),.066f,h,.25f,c,j%3==2?FinishID.Leather:FinishID.Linen);
                }
            }
            Stack(counter+V(-.546f,1.012f,-.146f),5,0);
            Stack(counter+V(-.296f,1.012f,.217f),3,.08f);
            TeaService(fine,counter+V(.357f,1.011f,-.148f),Yaw(-24),false,true);

            var seat=V(-3.62f,0,.737f);
            m.surface=FinishID.Oak;
            Block(f,seat+Up(.222f),V(2.78f,.447f,.765f));
            Board(m,seat+Up(.197f),q,2.714f,.339f,.713f,.029f,C(0x87452a));
            Board(m,seat+Up(.359f),q,2.81f,.057f,.773f,.014f,bentOak);
            foreach(int s in signs)m.Box(seat+V(.657f*s,.193f,.35f),V(1.24f,.256f,.026f),bentOak);
            m.surface=FinishID.Linen;
            Vector3 Pad(int i,int j)
            {
                float x=(i-12)/12f,z=(j-6)/6f;
                float rim=Pow(Abs(x),8)+Pow(Abs(z),6);
                float y=.523f-.054f*Exp(-7*x*x-3*z*z)-.026f*rim+.004f*Cos(15*x+rim);
                return seat+V(1.003f*x-.217f,y,.348f*z);
            }
            for(int i=0;i<=24;i++)for(int j=0;j<=12;j++)
            {
                var a=Pad(i,j);
                if(i<24 && j<12)m.Face(a,Pad(i,j+1),Pad(i+1,j+1),Pad(i+1,j),jade);
                void Side(Vector3 b)
                {
                    if(i==0 || j==12)m.Face(a,a-Up(a.y-.38f),b-Up(b.y-.38f),b,jade);
                    else m.Face(a,b,b-Up(b.y-.38f),a-Up(a.y-.38f),jade);
                    m.Pole(a,b,.006f,.006f,biscuit,5);
                }
                if(i<24 && (j==12 || j==0))Side(Pad(i+1,j));
                if(j<12 && (i==0 || i==24))Side(Pad(i,j+1));
            }
            Stack(seat+V(1.064f,.388f,0),4,.37f);
            m.surface=fine.surface=FinishID.Auto;
        }
    }
}
