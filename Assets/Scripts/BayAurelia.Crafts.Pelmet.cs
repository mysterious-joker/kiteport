using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        // The same weaver supplies all five households. Use level marks,
        // never a collision mesh, so rugs and their fringes don't snag feet.
        static void Runner(BayMesh m,Shop kind,float depth)
        {
            m.surface=FinishID.Linen;
            var indigo=C(0x243a40);
            var red=C(0x9b4233);
            var rust=C(0xb26f39);
            var sand=C(0xd6b87a);
            var field=kind switch {
                Shop.Cafe=>C(0x28514f), Shop.Bread=>C(0x85362a), Shop.Clock=>C(0x294050),
                Shop.Book=>C(0x8d372b), _=>C(0x345748) };
            var accent=kind==Shop.Book || kind==Shop.Bread?indigo:red;
            var centre=V(0,0,depth*.46f);
            float side=2.615f,end=depth*.345f;
            m.Box(centre+Up(.019f),V(side*2,.012f,end*2),field);
            void Mark(Vector3 p,float size,float angle,Color c)
            {
                var q=Yaw(angle);
                m.Face(p+q*V(-size,0,-size),p+q*V(-size,0,size),p+q*V(size,0,size),p+q*V(size,0,-size),c);
            }
            foreach(int s in signs)
            {
                foreach(int axis in signs)
                {
                    var q=axis>0?Yaw(s>0?0:180):Yaw(s*90);
                    float w=axis>0?side:end,h=axis>0?end:side;
                    Vector3 P(float x,float y,float z)=>centre+q*V(x,y,h-z);
                    void Line(float a,float b,Color c)
                    {
                        m.Face(P(-w+a,.026f,a),P(w-a,.026f,a),P(w-b,.026f,b),P(-w+b,.026f,b),c);
                    }
                    Line(.018f,.062f,accent);
                    Line(.062f,.087f,sand);
                    Line(.099f,.118f,rust);
                    Line(.118f,.367f,field*.734f);
                    Line(.367f,.385f,sand);
                    Line(.385f,.425f,accent);
                    int n=RoundToInt((w-.25f)*3.37f);
                    for(int i=-n;i<=n;i++)
                    {
                        float x=i*(w-.261f)/n;
                        Mark(P(x,.0275f,.238f),.077f,45,i%2==0?sand:accent);
                        Mark(P(x,.029f,.238f),.044f,45,field);
                    }
                }
                for(int i=-29;i<=29;i++)
                {
                    float x=i*.086f;
                    var a=centre+V(x,.023f,s*end);
                    var b=centre+V(x+.006f,.013f,s*(end+.073f+.017f*Sin(i*29)));
                    var dx=Vector3.right*.025f*s;
                    m.Face(a-dx,b-dx,b+dx,a+dx,i%3==1?biscuit:rust);
                }
            }
            // Broken stars in a diagonal lattice, picked out in two close dyes.
            for(int row=-5;row<=5;row++)for(int col=-3;col<=3;col++)
            {
                var p=centre+V(col*.566f+(row%2)*.117f,.027f,row*.534f);
                Mark(p,.121f,45,field*.87f);
                Mark(p+Up(.001f),.091f,0,field*1.12f);
                Mark(p+Up(.002f),.067f,45,field*.92f);
            }
            m.surface=FinishID.Auto;
        }

        static void Cornice(BayMesh m,float w,float d,Color tone)
        {
            m.surface=FinishID.Oak;
            foreach(int s in signs)
            {
                m.Box(V(s*(w-.186f),.432f,d*.5f),V(.18f,.593f,d-.24f),tone*.821f);
                m.Box(V(s*(w-.196f),3.854f,d*.5f),V(.192f,.346f,d-.198f),tone);
                m.Box(V(s*(w-.252f),3.98f,d*.5f),V(.205f,.129f,d-.215f),bentOak);
                m.Box(V(s*(w-.257f),3.712f,d*.5f),V(.128f,.037f,d-.241f),C(0xd69e67));
                float z=s<0?.192f:d-.192f;
                m.Box(V(0,3.854f,z),V(2*w-.404f,.345f,.119f),tone);
                m.Box(V(0,3.98f,z-s*.054f),V(2*w-.458f,.128f,.207f),bentOak);
                m.Box(V(0,3.712f,z-s*.048f),V(2*w-.491f,.039f,.123f),C(0xd69e67));
            }
            m.surface=FinishID.Auto;
        }

        static void Herbarium(Transform f,BayMesh m,BayMesh fine,float depth)
        {
            var q=Quaternion.identity;
            var arbor=C(0x416243);
            Vector3 P(float x,float y,float z=0)=>V(x,y,depth-.776f+z);
            Block(f,P(0,.51f),V(4.217f,1.02f,.925f));
            m.surface=FinishID.Oak;
            Board(m,P(0,.465f),q,4.217f,.913f,.825f,.013f,arbor);
            Board(m,P(0,.915f),q,4.28f,.114f,.928f,.022f,cider);
            m.Box(P(0,1.58f,.488f),V(4.31f,2.97f,.147f),C(0x433327));
            foreach(int i in signs)m.Box(P(i*2.063f,1.99f,.244f),V(.115f,2.12f,.506f),arbor);
            Board(m,P(0,3.062f,.19f),q,4.388f,.194f,.694f,.029f,arbor);
            Board(m,P(0,3.157f,.15f),q,4.462f,.073f,.744f,.019f,cider);
            for(int i=-3;i<=3;i++)
            {
                var baseP=P(i*.565f,.491f,-.438f);
                Board(m,baseP,Quaternion.Euler(90,0,0),.496f,.063f,.645f,.017f,arbor*.81f);
                fine.surface=FinishID.Brass;
                fine.Oval(baseP+V(0,.198f,-.06f),Vector3.one*.034f,brassLip,8,4);
                if(i!=2)
                {
                    var stem=P(i*.55f,.973f,.053f);
                    fine.surface=FinishID.Porcelain;
                    var dye=i%3==0?biscuit:i%2==0?earl:C(0x8a3b31);
                    Spin(fine,stem,q,dye,14,(.129f,0),(.161f,.022f),(.176f,.292f),(.15f,.364f),(.123f,.376f));
                    Spin(fine,stem,q,bentOak,14,(.129f,.371f),(.143f,.38f),(.119f,.409f),(.011f,.419f));
                    Spin(fine,stem,q,brassLip,14,(.164f,.244f),(.179f,.255f),(.166f,.261f));
                }
            }
            m.surface=FinishID.Brass;
            m.Pole(P(-2.067f,2.846f,.143f),P(2.077f,2.846f,.143f),.021f,.021f,brassBase,9);
            for(int i=-3;i<=3;i++)
            {
                var loop=P(.549f*i,2.831f,.143f);
                fine.surface=FinishID.Linen;
                Bead(fine,loop,Quaternion.Euler(0,0,90),.048f,.008f,biscuit,9);
                var knot=loop-Up(.243f+.094f*Sin(42*i));
                fine.Pole(loop,knot,.004f,.004f,biscuit,5);
                fine.surface=FinishID.Leaf;
                for(int j=0;j<9;j++)
                {
                    var d=Ring(2.4f*j);
                    var flower=knot-Up(.441f+.186f*Sin(82*i+49*j))+d*.169f;
                    fine.Pole(knot+Up(.109f)-d*.038f,flower,.005f,.004f,C(0x81753b),4);
                    Sepal(fine,Vector3.Lerp(knot,flower,.45f),Yaw(137*j),C(0x6f8438),.081f,.024f,-1.81f,.33f);
                    fine.Oval(flower,V(.046f,.085f,.042f),i%3==0?C(0xa77bb7):i%2==0?C(0xecad53):C(0xbc5351),7,4,.31f);
                }
                fine.surface=FinishID.Linen;
                Spin(fine,knot,q,biscuit,9,(.039f,0),(.028f,.039f),(.045f,.093f));
            }
            m.surface=fine.surface=FinishID.Auto;
        }
    }
}
