using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        static void CaneChair(BayMesh m,Vector3 p,Quaternion q,bool fine)
        {
            var old=m.surface;
            Vector3 P(float x,float y,float z)=>p+q*V(x,y,z);
            int n=fine?28:16;
            m.surface=FinishID.Oak;
            var bent=C(0x73361f);
            // Steam-bent rear stiles run unbroken from the floor to the crest.
            foreach(int s in signs)
            {
                Bend(m,q*Vector3.right,bent,.019f,fine?9:5,7,t=>
                    P(s*(.172f-.031f*Sin(PI*t)),.009f+t*.77f,-.17f+.038f*Sin(PI*t)-.043f*t*t));
                var foot=P(s*.171f,.006f,.174f);
                m.Pole(foot,P(s*.143f,.424f,.146f),.015f,.022f,bent,8);
                m.surface=FinishID.Brass;
                m.Pole(foot,foot+Up(.031f),.016f,.017f,brassBase,8);
                m.Pole(P(s*.172f,.006f,-.17f),P(s*.17f,.04f,-.165f),.02f,.02f,brassBase,8);
                m.surface=FinishID.Oak;
                var contact=P(s*.198f,.406f,0);
                m.Pole(contact,contact+q*Vector3.right*(s*.019f),.012f,.012f,brassLip,7);
                if(fine)m.Oval(P(s*.159f,.598f,-.182f),Vector3.one*.009f,brassLip,7,4);
            }
            Bend(m,q*Vector3.forward,bent,.019f,16,7,t=>
                P(.172f*Cos(PI*t),.778f+.157f*Sin(PI*t),-.213f-.027f*Sin(PI*t)));
            Bend(m,q*Vector3.forward,bent,.014f,16,7,t=>
                P(.107f*Cos(PI*t),.427f+.376f*Sin(PI*t),-.179f-.06f*Sin(PI*t)));
            Bead(m,p+Up(.205f),q,.207f,.013f,bent,18);
            Spin(m,p,q,bent,n,(.18f,.378f),(.206f,.38f),(.219f,.391f),(.223f,.432f),(.214f,.443f),(.181f,.442f),(.18f,.378f));
            m.surface=FinishID.Linen;
            m.Pole(p+Up(.413f),p+Up(.434f),.19f,.19f,C(0x936339),n);
            int count=fine?13:7;
            for(int i=-count;i<=count;i++)
            {
                float x=.179f*i/count,span=Sqrt(.035f-x*x);
                var c=i%2==0?C(0xe1b575):C(0xbf864c);
                m.Box(P(x,.435f,0),V(.104f/count,.003f,2*span),c,q);
                m.Box(P(0,.437f,x),V(2*span,.003f,.091f/count),c*.94f,q);
            }
            Bead(m,p+Up(.439f),q,.187f,.0063f,sand,n);
            m.surface=old;
        }

        static void Sugar(BayMesh m,Vector3 p,Quaternion q)
        {
            m.surface=FinishID.Porcelain;
            Spin(m,p,q,earl,24,(.036f,.001f),(.048f,.002f),(.048f,.011f),(.071f,.033f),(.079f,.062f),
                (.077f,.086f),(.065f,.112f),(.065f,.12f),(.061f,.12f),(.06f,.107f),(.068f,.091f));
            Spin(m,p,q,porcelain,24,(.069f,.118f),(.069f,.123f),(.045f,.139f),(.015f,.146f),(.014f,.158f));
            // A flake of missing glaze exposes the pale body on the rim.
            m.Face(p+q*V(.019f,.117f,.064f),p+q*V(.028f,.118f,.06f),p+q*V(.03f,.123f,.063f),p+q*V(.023f,.122f,.066f),biscuit);
            foreach(int s in signs)
                Bend(m,q*Vector3.forward,porcelain,.006f,11,6,t=>
                    p+q*V(s*(.071f+.029f*Sin(t*PI)),.075f+.023f*Cos(t*PI),0));
            m.surface=FinishID.Brass;
            Spin(m,p,q,brassLip,16,(.015f,.145f),(.012f,.153f),(.02f,.16f),(.019f,.167f),(.001f,.171f));
            Spin(m,p,q,brassLip,24,(.078f,.075f),(.078f,.079f));
        }

        static void Folded(BayMesh m,Vector3 p,Quaternion q,Color dye)
        {
            m.surface=FinishID.Linen;
            for(int k=0;k<3;k++)
            {
                var r=q*Yaw(k==2?-7f:k*2);
                var center=p+Up(.0035f+k*.0054f)+q*V(.007f*k,0,.004f*k);
                m.Box(center,V(.154f,.006f,.288f),C(0xffecd6)*(k*.06f+.84f),r);
                Bend(m,r*Vector3.right,C(0xfff5dc),.005f,3,5,t=>center+r*V(k==1?.077f:-.077f,.002f,.29f*(t-.5f)));
                if(k==2)
                {
                    m.Box(center+r*V(0,.0036f,-.102f),V(.154f,.0018f,.018f),dye,r);
                    m.Box(center+r*V(0,.0036f,-.122f),V(.154f,.0018f,.004f),dye,r);
                }
            }
        }

        static void Bistro(BayMesh m,Vector3 p,float yaw=0,bool detailed=true)
        {
            var old=m.surface;
            var q=Yaw(yaw);
            Vector3 P(float x,float y,float z)=>p+q*V(x,y,z);
            m.surface=FinishID.Oak;
            Board(m,P(0,.752f,0),q,1.76f,.076f,1.14f,.014f,C(0xa86136));
            foreach(int s in signs)
            {
                m.Box(P(0,.672f,s*.472f),V(1.46f,.1f,.045f),bentOak,q);
                m.Box(P(s*.74f,.672f,0),V(.047f,.10f,.94f),bentOak,q);
                foreach(int k in signs)
                {
                    var foot=P(s*.732f,0,k*.46f);
                    Spin(m,foot,q,bentOak,9,(.029f,.006f),(.038f,.038f),(.028f,.087f),(.04f,.474f),
                        (.035f,.528f),(.051f,.563f),(.05f,.605f),(.044f,.627f),(.045f,.721f));
                    m.surface=FinishID.Brass;
                    Spin(m,foot,q,brassBase,9,(.03f,0),(.031f,.018f),(.035f,.025f));
                    Spin(m,foot,q,brassLip,9,(.052f,.575f),(.052f,.59f));
                    m.surface=FinishID.Oak;
                }
                CaneChair(m,P(0,0,.91f*s),q*Yaw(s>0?180:0),detailed);
                TeaService(m,P(-.44f*s,.791f,.37f*s),q*Yaw(s>0?-18:165),false,detailed);
                Folded(m,P(-.717f*s,.79f,.336f*s),q*Yaw(s>0?-5:174),ribbon);
                m.surface=FinishID.Oak;
            }
            if(detailed)
            {
                // A narrow linen runner rolled off both short ends.
                float[] z={-.59f,-.573f,-.564f,-.55f,-.32f,0,.32f,.55f,.565f,.572f,.59f};
                float[] y={.565f,.745f,.782f,.796f,.795f,.795f,.795f,.795f,.782f,.745f,.565f};
                float[] edge={-.168f,-.154f,-.148f,-.14f,-.122f,0,.122f,.14f,.148f,.154f,.168f};
                m.surface=FinishID.Linen;
                for(int j=0;j<edge.Length-1;j++)
                for(int i=0;i<z.Length-1;i++)
                {
                    Vector3 Hem(int k,int l)=>P(edge[k],y[l],z[l]+(l==0||l==10?.018f*Cos(k*1.38f):0));
                    m.Face(Hem(j,i),Hem(j,i+1),Hem(j+1,i+1),Hem(j+1,i),j is 1 or 3 or 6 or 8?ribbon:C(0xecd7b3));
                }
                Sugar(m,P(0,.796f,-.04f),q*Yaw(19));
            }
            m.surface=old;
        }

        void LittleSpoon(Transform f,BayMesh m,Vector3 counter)
        {
            var pieces=new BayMesh();
            foreach(int s in signs)
                for(int k=0;k<2;k++)
                {
                    var p=V(s*4.35f,.015f,3.10f+4.30f*k);
                    Bistro(pieces,p,k*180,true);
                    Block(f,p+Up(.396f),V(1.76f,.79f,1.14f));
                    foreach(int side in signs)
                    {
                        Block(f,p+V(0,.217f,.91f*side),V(.434f,.438f,.43f));
                        Block(f,p+V(0,.68f,1.12f*side),V(.35f,.50f,.04f));
                    }
                }
            BackBar(f,m,pieces);
            ShopCounter(f,m,counter,earl,true);
            // Copper boiler on a glazed base, steam arms and a row of demitasses.
            var machine=counter+V(-.72f,1.07f,0);
            pieces.surface=FinishID.Iron;
            Board(pieces,machine+Up(.039f),Quaternion.identity,1.08f,.078f,.78f,.023f,earl);
            pieces.surface=FinishID.Copper;
            Spin(pieces,machine,Quaternion.identity,C(0xc6764d),24,(.25f,.08f),(.24f,.108f),(.234f,.61f),
                (.248f,.635f),(.24f,.69f),(.213f,.742f),(.115f,.792f),(.02f,.802f));
            pieces.surface=FinishID.Brass;
            foreach(float h in new[]{.135f,.592f,.672f})
                Bead(pieces,machine+Up(h),Quaternion.identity,.243f,.011f,brassLip,24);
            foreach(int s in signs)
            {
                Bend(pieces,Vector3.forward,brassBase,.019f,16,6,t=>machine+V(s*(.216f+.22f*Sin(PI*.65f*t)),.493f-.331f*t,0));
                var tap=machine+V(.106f*s,.36f,-.221f);
                pieces.Pole(tap,tap+V(0,0,-.075f),.065f,.065f,brassLip);
                pieces.Pole(tap+V(0,0,-.063f),tap+V(0,-.09f,-.063f),.022f,.017f,brassBase);
                TeaService(pieces,tap+V(.022f*s,-.281f,-.029f),Yaw(s<0?180:0),false,false);
                TeaService(pieces,counter+V(1.49f,1.071f,.33f*s),Yaw(35),false,true);
            }
            FineWork(pieces,f,"Little Spoon • bentwood, creamware and copper");
        }
    }
}
