using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        static void Drapes(BayMesh m,Vector3 baseP,Color fabric)
        {
            var q=Quaternion.identity;
            var rail=baseP+V(0,3.375f,.347f);
            m.surface=FinishID.Brass;
            m.Pole(rail-Vector3.right*2.18f,rail+Vector3.right*2.18f,.022f,.022f,brassBase);
            foreach(int s in signs)
            {
                Vector3 Hem(float u,float v)
                {
                    float pinch=Exp(-34*Pow(v-.33f,2));
                    float width=(.68f+.26f*v)*(1-.712f*pinch);
                    float fold=Sin(PI*(9*u+.316f*v))*width;
                    float drape=v*(1-v)*(1-u);
                    return baseP+V(s*(1.969f-width*u+.47f*drape),
                        .805f+2.55f*v-.22f*drape+.033f*fold*(1-v),.373f+.065f*fold+.034f*Sin(v*PI));
                }
                m.surface=FinishID.Brass;
                var hook=rail+Vector3.right*(s*2.02f);
                m.Pole(hook,hook-Vector3.forward*.215f,.022f,.034f,brassBase);
                m.Oval(hook+Vector3.right*(.174f*s),V(.075f,.042f,.042f),brassLip,10,4);
                for(int i=0;i<6;i++)
                    Bead(m,rail+Vector3.right*((1.92f-.177f*i)*s),Quaternion.Euler(0,0,-90),.041f,.008f,brassLip,8);
                m.surface=FinishID.Linen;
                for(int j=0;j<=18;j++)
                for(int i=0;i<=32;i++)
                {
                    float u=i/32f,v=j/18f;
                    var dx=(Hem(u+.001f,v)-Hem(u-.001f,v)).normalized;
                    var dy=Hem(u,v+.001f)-Hem(u,v-.001f);
                    var n=Vector3.Cross(dy,dx).normalized*s;
                    Color c=fabric*(.87f+.103f*Sin(PI*(9*u+.316f*v))-.068f*Exp(-46f*Pow(v-.33f,2)));
                    int k=m.Point(Hem(u,v),n,c,new Vector2(u,2.5f*v),dx);
                    if(i>0 && j>0)m.Quad(k-34,k-33,k,k-1);
                }
                // Stitched hems and braided ties follow the pleats, each
                // catching a narrow highlight without a painted gradient.
                Bend(m,Vector3.up,biscuit,.007f,39,5,u=>Hem(u,.04f)+Vector3.forward*.008f);
                Bend(m,Vector3.up,biscuit,.0045f,39,4,u=>Hem(u,.052f)+Vector3.forward*.008f);
                Bend(m,Vector3.forward,biscuit,.008f,22,5,u=>Hem(.964f,u)+Vector3.forward*.008f);
                var cord=Hem(.72f,.33f)+V(0,-.008f,.047f);
                m.surface=FinishID.Linen;
                Bend(m,Vector3.up,biscuit,.014f,17,6,u=>Hem(u,.33f)+Vector3.forward*.032f);
                Bend(m,Vector3.up,brassLip,.009f,17,5,u=>Hem(u,.34f)+Vector3.forward*.032f);
                m.Pole(cord,cord-Up(.113f),.009f,.008f,biscuit,6);
                Spin(m,cord,q,brassLip,10,(.035f,-.217f),(.011f,-.16f),(.02f,-.143f),(.017f,-.12f),(.008f,-.112f));
            }
        }

        static void BackBar(Transform f,BayMesh m,BayMesh pieces)
        {
            foreach(int side in signs)Drapes(m,V(4.25f*side,0,0),C(0xa74937));
            var q=Quaternion.identity;
            var p=V(0,0,10.547f);
            Block(f,p+Up(1.55f),V(5.76f,3.1f,.544f));
            m.surface=FinishID.Oak;
            Board(m,p+Up(.54f),q,5.74f,1.047f,.486f,.026f,earl);
            Board(m,p+Up(1.033f),q,5.78f,.091f,.557f,.017f,C(0x9a582e));
            m.Box(p+V(0,2.017f,.189f),V(5.559f,2.097f,.123f),C(0x552e20));
            foreach(int s in signs)
            {
                var bay=p+Vector3.right*s*1.844f;
                foreach(int i in signs)
                {
                    var post=bay+V(.906f*i,2.029f,0);
                    m.Box(post,V(.103f,1.935f,.337f),earl);
                    m.Box(post-Vector3.forward*.176f,V(.022f,1.901f,.021f),C(0xb58156));
                }
                m.surface=FinishID.Oak;
                for(int j=0;j<4;j++)
                {
                    var shelf=bay+Up(1.523f+.492f*j);
                    Board(m,shelf,q,1.817f,.047f,.421f,.012f,C(0x854823));
                    if(j==0)
                        for(int i=0;i<5;i++)
                        {
                            var tin=shelf+V(.303f*(i-2),.024f,-.029f);
                            pieces.surface=FinishID.Copper;
                            Spin(pieces,tin,q,i==1?C(0x489583):C(0xa75436),14,(.098f,0),(.106f,.022f),
                                (.105f,.203f),(.092f,.212f),(.095f,.264f),(.033f,.286f),(.029f,.312f),(.001f,.313f));
                            pieces.surface=FinishID.Paper;
                            pieces.Box(tin+V(0,.116f,-.099f),V(.105f,.062f,.013f),biscuit);
                        }
                    else if(j==1)
                        for(int i=0;i<4;i++)
                            TeaService(pieces,shelf+V(.39f*(i-1.5f),.024f,-.053f),Yaw(7*i),false,false);
                    else if(j==2)
                        for(int i=0;i<4;i++)
                        {
                            pieces.surface=FinishID.Porcelain;
                            var dish=shelf+V((i-1.5f)*.394f,.194f,.009f);
                            var stand=Quaternion.Euler(-75,0,0);
                            Spin(pieces,dish,stand,porcelain,16,(.084f,-.032f),(.158f,-.009f),
                                (.167f,.005f),(.159f,.008f),(.116f,-.007f),(.094f,-.014f),(.001f,-.014f));
                            Bead(pieces,dish+stand*Up(.004f),stand,.15f,.006f,earl,14);
                            pieces.surface=FinishID.Brass;
                            pieces.Pole(dish+V(-.081f,-.162f,-.087f),dish+V(.081f,-.162f,-.087f),.012f,.012f,brassLip,6);
                        }
                }
            }
            var crest=p+V(0,2.141f,.087f);
            m.surface=FinishID.Slate;
            m.Box(crest,V(1.781f,1.983f,.08f),C(0x253934));
            m.surface=FinishID.Brass;
            Bead(m,crest+Vector3.back*.041f,Quaternion.Euler(-90,0,0),.734f,.013f,brassLip,36);
            var title=Words.Sign(f,crest+V(0,.026f,-.065f),0,.178f,"Little Spoon","小勺咖啡馆");
            title.fontStyle=FontStyle.Italic;
            foreach(int i in signs)
            {
                var pin=crest+V(0,.22f*i,-.059f);
                m.Pole(pin-Vector3.right*.508f,pin+Vector3.right*.508f,.006f,.006f,brassLip,6);
                m.Box(pin+Up(.067f*i),V(.083f,.083f,.012f),brassLip,Quaternion.Euler(0,0,45));
            }
            m.surface=FinishID.Oak;
            Board(m,p+Up(3.114f),q,5.854f,.104f,.611f,.018f,earl);
            Board(m,p+Up(3.187f),q,5.91f,.057f,.672f,.016f,C(0x924b28));
            m.surface=pieces.surface=FinishID.Auto;
        }
    }
}
