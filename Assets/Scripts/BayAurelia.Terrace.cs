using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        void CafeParasol(BayMesh m,Vector3 p,int index)
        {
            // An off-centre crank leaves both the table and the aisle free.
            var foot=p+Vector3.right*1.22f;
            var top=p+Up(3.36f);
            m.surface=FinishID.Iron;
            Block(town,foot+Up(1.33f),V(.134f,2.66f,.134f));
            m.Pole(foot,foot+Up(.071f),.268f,.225f,ink,16);
            m.Pole(foot+Up(.07f),foot+Up(.21f),.088f,.059f,ink,10);
            m.surface=FinishID.Oak;
            m.Pole(foot+Up(.15f),foot+Up(2.68f),.049f,.052f,oak,10);
            m.Pole(foot+Up(2.67f),top-Up(.066f),.048f,.049f,oak,8);
            m.Pole(foot+Up(2.26f),p+V(.24f,3.16f,0),.021f,.026f,cider,7);
            m.surface=FinishID.Brass;
            m.Pole(foot+Up(1.22f),foot+Up(1.33f),.063f,.063f,brass,8);
            m.Pole(foot+Up(1.27f),foot+V(0,1.27f,.119f),.012f,.014f,brass,6);
            m.Pole(foot+V(0,1.27f,.117f),foot+V(.072f,1.17f,.117f),.017f,.017f,brass,6);
            m.Pole(top-Up(.26f),top+Up(.083f),.077f,.06f,brass,12);
            float offset=index*.48f+.28f;
            for(int j=0;j<16;j++){
                float a=j*PI/8+offset;
                var rim=p+Ring(a)*2.2f+Up(2.81f);
                m.surface=FinishID.Oak;
                m.Pole(top-Up(.029f),rim-Up(.028f),.016f,.021f,oak,5);
                if(j%2==0)m.Pole(top-Up(.25f),Vector3.Lerp(top,rim,.51f)-Up(.036f),.013f,.014f,cider,5);
                m.surface=FinishID.Linen;
                var c=(j+index)%2==0?cabernet:bone;
                for(int k=0;k<=4;k++){
                    float u=k/4f;
                    var r=p+Ring(a+PI*u/8)*2.2f+Up(2.81f-.061f*Sin(u*PI));
                    var n=(Up(1)+Ring(a+PI*u/8)*.26f).normalized;
                    var skirt=r-Up(.076f+.097f*Sin(u*PI));
                    int i=m.Point(top,n,c*.93f);
                    m.Point(r,n,c,.14f);
                    m.Point(r,Ring(a+PI*u/8),c*.93f,.14f);
                    m.Point(skirt,Ring(a+PI*u/8),c,.41f);
                    m.Point(skirt-Up(.021f),Ring(a+PI*u/8),C(0xdeb984),.41f);
                    if(k>0){
                        m.Tri(i,i-4,i+1);
                        m.Quad(i-3,i-2,i+3,i+2);
                        m.Quad(i-2,i-1,i+4,i+3);
                    }
                }
            }
            m.surface=FinishID.Auto;
        }

        void Bench(BayMesh m,Vector3 p,int s)
        {
            // The old seat/back collision envelopes stay continuous over the slats.
            Block(town,p+Up(.55f),V(3.96f,.17f,.66f));
            Block(town,p+V(0,.92f,-.31f*s),V(3.94f,.51f,.117f));
            for(int j=0;j<5;j++){
                var at=p+V(0,.591f+.005f*(j-2)*(j-2),(j-2)*.13f*s);
                m.surface=FinishID.Oak;
                m.Box(at,V(3.92f,.053f,.119f),Color.Lerp(cider,oak,.09f*j));
                if(j==4)m.Pole(at+V(-1.96f,0,s*.053f),at+V(1.96f,0,s*.053f),.025f,.025f,C(0xcd8850),8);
                if(j<3)m.Box(p+V(0,.743f+.162f*j,-s*(.293f+.021f*j)),V(3.92f,.148f,.046f),
                              Color.Lerp(oak,cider,.41f+.18f*j),Quaternion.Euler(-7*s,0,0));
                m.surface=FinishID.Iron;
                foreach(int k in signs){
                    var pt=at+Vector3.right*1.54f*k;
                    m.Pole(pt+Up(.026f),pt+Up(.033f),.016f,.012f,C(0xb49b6d),7);
                }
            }
            foreach(int k in signs)
            {
                var support=p+V(k*1.54f,0,0);
                m.Box(support+Up(.536f),V(.087f,.068f,.637f),ink);
                foreach(int foot in signs){
                    var pt=support+V(0,0,foot*.23f);
                    m.Pole(pt,pt+Up(.112f),.069f,.052f,ink);
                    m.Pole(pt+Up(.1f),support+Up(.54f),.037f,.067f,ink);
                }
                m.Pole(support+V(0,.495f,-.26f*s),support+V(0,1.177f,-.367f*s),.046f,.029f,ink);
                var a=support+V(0,.55f,.179f*s);
                for(int i=1;i<=9;i++){
                    float u=PI*i/9;
                    var b=support+V(0,.54f+.32f*Sin(u*.65f),s*(.25f*Cos(u)-.06f));
                    m.Pole(a,b,.032f,.029f,ink,6);
                    a=b;
                }
                Block(town,support+Up(.28f),V(.14f,.56f,.51f));
            }
            m.surface=FinishID.Auto;
        }
    }
}
