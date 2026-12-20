using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class Fernwake
{
    sealed partial class Figure
    {
        void LocalDetails(BayMesh face,BayMesh coat)
        {
            Color braid=Color.Lerp(cloth,ink,.33f);
            Color edge=Color.Lerp(hair,pearl,.29f);
            Color brass=C(0xce8f49);
            Color ribbon=student?C(0xe16547):role switch{
                0=>C(0x9c4939),1=>C(0xae3230),2=>C(0xffb075),3=>C(0x2d9097),
                4=>C(0x922945),5=>C(0xfaddbc),6=>C(0x60b4cf),_=>C(0xc86f39)};
            // Emphasise the part, crown and sideburns in a face-on conversation.
            foreach(int s in both)
            {
                Vector3 X(float x,float y,float z)=>V(s*x,y,z);
                for(int j=0;j<6;j++)
                {
                    float v=j*.015f;
                    Strand(face,j==0?edge:hair*(.95f+.03f*j),j==0?.0032f:.011f,.0006f,
                        V(role%2==0?.034f:-.035f,.086f+.68f*v,.102f-.67f*v),
                        X(.064f,.052f+v,.122f),X(.133f,.041f,.073f-v),X(.098f,-.061f,-.024f),14);
                }
                if(role is 0 or 7)
                {
                    for(int j=0;j<6;j++)
                    {
                        float splay=j*.004f;
                        Strand(face,j==0?edge:hair*(.9f+.044f*j),.006f,.00027f,X(.005f,-.047f-splay,.11f),
                            X(.029f,-.043f-splay,.127f),X(.059f,-.096f-splay,.099f),
                            X(.076f+j*.002f,-.039f-.51f*splay,.093f),14);
                    }
                    Strand(face,edge,.0052f,.00028f,Cheek(.016f*s,.021f,.003f),
                        Cheek(.046f*s,.046f,.009f),X(.062f,.039f,.109f),X(.083f,.041f,.099f));
                }
                if(role is 1 or 2 or 5)
                {
                    var end=X(.114f,role==2?-.238f:-.121f,.063f);
                    Strand(face,hair,.013f,.0006f,X(.095f,.057f,.046f),
                        X(.114f,-.031f,.077f),end+X(-.032f,.012f,.045f),end,16);
                    Strand(face,edge,.0025f,.0005f,X(.091f,.057f,.06f),
                        X(.122f,-.038f,.083f),end+X(-.03f,.017f,.044f),end,16);
                    face.Pole(X(.11f,-.033f,.015f),X(.121f,-.071f,.037f),.002f,.0014f,gold,6);
                    Jewel(face,X(.121f,-.072f,.037f),V(.008f,.012f,.006f),ribbon);
                }
                if(role==4 || role==6)
                {
                    for(int j=0;j<4;j++)
                    {
                        float a=.031f+j*.018f;
                        face.Oval(X(.089f,a,.043f),V(.027f,.033f,.026f),hair*(.9f+.064f*j),12,8);
                    }
                }
                // Scalloped points fold down from the collar into two
                // contrasting lapels, with a stitch line on each edge.
                var start=X(.059f,1.515f,.066f);
                var fold=X(.146f,1.433f,.109f);
                var tip=X(.096f,1.367f,.16f);
                var throat=X(.019f,1.45f,.13f);
                Color lapel=role is 1 or 2 or 4?braid:pearl;
                coat.Face(start,fold,tip,throat,lapel);
                coat.Pole(fold,tip,.0036f,.0045f,gold,6);
                coat.Pole(throat,tip,.0031f,.0026f,gold,6);
                if(role is 0 or 4 or 6 || student)
                {
                    var knot=X(.076f,1.456f,.15f);
                    coat.Pole(knot,V(0,1.45f,.153f),.035f,.014f,ribbon,12);
                    coat.Oval(knot,V(.014f,.036f,.025f),Color.Lerp(ribbon,ink,.13f),14,8);
                    coat.Pole(knot+X(0,.01f,.019f),V(0,1.45f,.174f),.0031f,.0017f,
                        Color.Lerp(ribbon,pearl,.35f),6);
                }
                else
                {
                    Strand(coat,ribbon,.021f,.012f,throat,X(.026f,1.391f,.169f),
                        X(.027f,1.321f,.179f),X(.059f,1.267f,.184f),14,.4f);
                }
                if(role is 0 or 3 or 6 or 7)
                {
                    for(int k=0;k<4;k++)
                    {
                        float y=1.115f+.067f*k;
                        float z=.145f+.012f*Sin(.9f*k);
                        coat.Pole(X(.038f,y,z),X(.038f,y,z+.009f),.01f,.0092f,gold,9);
                    }
                    var hem=X(.176f,.821f,-.113f);
                    Strand(coat,braid,.046f,.017f,X(.127f,1.063f,-.036f),X(.227f,.908f,-.089f),
                        X(.216f,.749f,-.164f),hem-X(.067f,.218f,.093f),14);
                }
            }
            Jewel(coat,V(0,1.45f,.152f),V(.023f,.026f,.026f),ribbon);
            if(role==0)
            {
                // A folding brass loupe sits over one of Oren's lenses.
                var centre=V(-.041f,.001f,.131f);
                for(int j=0;j<24;j++)
                {
                    Vector3 Lens(int k)=>centre+V(Cos(k*PI/12),Sin(k*PI/12),0)*.028f;
                    face.Pole(Lens(j),Lens(j+1),.0028f,.0028f,j%3==0?brass:gold,6);
                }
                face.Pole(centre+V(-.028f,0,0),V(-.085f,.006f,.114f),.005f,.005f,brass,8);
                Strand(face,brass,.0011f,.0012f,V(-.077f,.005f,.11f),V(-.122f,-.152f,.103f),
                    V(-.165f,-.202f,.025f),V(-.121f,-.043f,-.025f),20);
                for(int j=0;j<6;j++)
                {
                    float x=.006f*j;
                    Strand(face,j%2==0?edge:hair,.012f,.0003f,V(-.051f+x,.105f,.079f),
                        V(-.048f+x,.206f,.144f),V(.006f+x,.127f,.133f),
                        V(.053f+x,.083f,.077f),18);
                }
            }
            if(role==2)
            {
                // Rue's headdress echoes the roses in her shop window.
                for(int j=0;j<5;j++)
                {
                    var p=V(-.111f+.021f*j,.048f+.021f*j,.066f+.01f*j);
                    for(int k=0;k<6;k++)
                    {
                        var d=V(Cos(k*PI/3),Sin(k*PI/3),0);
                        face.Oval(p+d*.012f,V(.011f,.009f,.009f),j%2==1?pearl:port,8,5);
                    }
                    Jewel(face,p+V(0,0,.008f),Vector3.one*.009f,gold);
                }
            }
            if(role==5 || student)
            {
                for(int i=0;i<7;i++)
                {
                    var a=V(-.029f+.01f*i,1.386f-.056f*Cos(.8f*i),.175f);
                    coat.Oval(a,V(.009f,.013f,.007f),pearl,8,6);
                }
            }
            if(role==6 || student)
            {
                // The astronomer and both apprentices wear the kite insignia.
                var pin=V(.135f,1.35f,.138f);
                Vector3 Star(int i)=>pin+V(Sin(i*PI*.5f),Cos(i*PI*.5f)*1.45f,0)*.028f;
                for(int i=0;i<4;i++)
                {
                    coat.Pole(Star(i),Star(i+1),.0028f,.003f,gold,5);
                    Jewel(coat,Star(i),Vector3.one*.0066f,i%2==0?ribbon:pearl);
                }
            }
        }

        // The basket rim and both handles use the same coordinates as
        // CarryMarket. A tapered willow frame keeps the contents together.
        public Transform MarketBasket(bool bakery=false)
        {
            var m=new BayMesh();
            var willow=C(0x995e2d);
            var cane=C(0xd29a52);
            var centre=V(0,1.069f,.396f);
            Vector3 Edge(int i,int j)
            {
                float a=PI*i/12;
                float tuck=((i+j)%2==0?.003f:-.003f);
                return centre+V((.163f+.007f*j+tuck)*Sin(a),-.129f+.0215f*j,
                    (.115f+.006f*j+tuck)*Cos(a));
            }
            m.Oval(centre-Vector3.up*.119f,V(.163f,.022f,.116f),willow,24,6);
            for(int i=0;i<24;i++)
            {
                m.Pole(Edge(i,0),Edge(i,6),.005f,.006f,willow,5);
                for(int j=0;j<7;j++)
                {
                    m.Pole(Edge(i,j),Edge(i+1,j),.0092f,.0092f,j==5?rust:j%2==0?cane:willow,5);
                    if(j>0)m.Face(Edge(i,j-1),Edge(i+1,j-1),Edge(i+1,j),Edge(i,j),willow);
                }
            }
            foreach(int s in both)
            {
                var handle=centre+V(.218f*s,.032f,0);
                m.Pole(handle-V(0,0,.065f),handle+V(0,0,.065f),.012f,.012f,willow,8);
                foreach(int end in both)
                {
                    var from=centre+V(.169f*s,-.042f,.073f*end);
                    var to=handle+V(0,0,.065f*end);
                    Strand(m,cane,.011f,.012f,from,from+V(.023f*s,.066f,0),to+V(0,0,.022f*end),to);
                }
            }
            if(bakery || role%3==0)
            {
                for(int i=-1;i<=1;i++)
                {
                    var p=centre+V(i*.109f,.007f,.004f);
                    m.Oval(p,V(.058f,.085f,.124f),C(0xda7d31),15,9);
                    for(int k=-1;k<=1;k++)
                    {
                        var cut=p+V(0,.081f-.008f*Abs(k),k*.049f);
                        m.Pole(cut-V(.032f,.009f,.012f),cut+V(.032f,-.009f,.012f),.007f,.007f,pearl,7);
                    }
                }
            }
            else
            {
                // Folded gingham liner, apples, pears and a sprig of sage.
                m.Oval(centre-V(0,.045f,0),V(.197f,.046f,.144f),pearl,17,7);
                for(int i=0;i<9;i++)
                {
                    var p=centre+(i==8?V(.018f,.061f,0):Vector3.Scale(Ring(i*PI*.25f),V(.134f,0,.084f)));
                    m.Oval(p,V(.051f,.05f,.049f),i%3==1?C(0xf3bf42):role%3==1?C(0xe24937):C(0xaccc4d),11,7);
                    m.Pole(p+V(0,.04f,0),p+V(.007f,.064f,0),.003f,.002f,willow,5);
                    m.Oval(p+V(.018f,.055f,0),V(.016f,.005f,.009f),C(0x527438),7,4);
                }
                for(int i=0;i<7;i++)
                {
                    var p=centre+V(-.09f,.003f,-.061f);
                    Strand(m,i%2==0?C(0x588335):C(0x77984c),.017f,.001f,p,p+V(.008f,.064f,.01f),
                        p+V(.019f*(i-3),.126f,-.049f),p+V(.029f*(i-3),.111f+.033f*Sin(i),-.081f),8,.3f);
                }
            }
            var item=m.Finish(bakery?"Ada's first batch":"Market basket",body,finish);
            item.gameObject.SetActive(false);
            return item;
        }

        // Oren checks a pocket watch, Rue ties a bouquet, Lin and Edda
        // consult open volumes. These props move with the actual hands and
        // lower when their owner looks up to greet a visitor.
        public void PrepareProp()
        {
            if(!task && role is 3 or 4 or 5)FitTrade();
        }
        void FitTrade()
        {
            if(role==1){breadBasket=MarketBasket(true).gameObject;return;}
            var m=new BayMesh();
            var wood=C(0x664131);
            if(role==0 || role==6)
            {
                var metal=role==0?gold:C(0xc5c9da);
                var dial=role==0?pearl:navy;
                m.Pole(V(0,-.015f,0),V(0,.014f,0),.078f,.078f,metal,30);
                m.Pole(V(0,.014f,0),V(0,.017f,0),.069f,.069f,dial,30);
                for(int i=0;i<12;i++)
                {
                    var d=Ring(i*PI/6);
                    m.Pole(d*.059f+V(0,.018f,0),d*(i%3==0?.042f:.05f)+V(0,.018f,0),.002f,.002f,wood,5);
                }
                m.Pole(V(0,.021f,0),V(-.024f,.021f,.021f),.005f,.002f,rust);
                m.Pole(V(0,.021f,0),V(.021f,.021f,-.049f),.004f,.002f,role==0?ink:gold);
                m.Pole(V(.067f,0,0),V(.097f,0,0),.012f,.011f,metal);
            }
            else if(role==2)
            {
                for(int i=0;i<7;i++)
                {
                    var root=V(-.044f,-.079f,0);
                    var tip=V(.076f*Sin(i),.124f+.029f*Sin(3*i),.061f*Cos(i));
                    m.Pole(root,tip,.004f,.003f,C(0x507433),6);
                    for(int j=0;j<6;j++)
                        m.Oval(tip+.018f*Ring(j*PI/3),V(.015f,.021f,.017f),i%2==0?port:pearl,8,5);
                    m.Oval(tip+V(0,.014f,0),Vector3.one*.012f,gold,7,4);
                }
                m.Pole(V(-.031f,-.027f,0),V(-.024f,.006f,0),.039f,.044f,rust,16);
            }
            else if(role==3 || role==5)
            {
                foreach(int s in both)
                {
                    var p=V(.072f*s,0,0);
                    var q=Quaternion.Euler(0,0,s*13);
                    m.Box(p,V(.153f,.013f,.211f),role==3?rust:navy,q);
                    m.Box(p+V(0,.017f,0),V(.143f,.027f,.199f),pearl,q);
                    for(int i=0;i<9;i++)
                        m.Box(p+V(0,.032f,.073f-.017f*i),V(i==8?.057f:.104f,.001f,.003f),wood,q);
                }
                m.Box(V(.011f,.014f,.092f),V(.01f,.006f,.083f),rust);
            }
            else if(role==4)
            {
                m.Pole(V(0,-.024f,0),V(0,-.017f,0),.132f,.137f,wood,28);
                m.Pole(V(0,-.016f,0),V(0,-.01f,0),.137f,.137f,gold,28);
                m.Pole(V(0,-.01f,0),V(0,.077f,0),.047f,.061f,pearl,22);
                m.Pole(V(0,.077f,0),V(0,.079f,0),.052f,.053f,C(0x55301a),22);
                Strand(m,pearl,.009f,.009f,V(.057f,.061f,0),V(.107f,.072f,0),V(.107f,.006f,0),V(.044f,.009f,0));
            }
            else if(role==7)
            {
                // A wood bobbin with bands of fishing line and a painted float.
                m.Pole(V(-.123f,0,0),V(.123f,0,0),.028f,.029f,wood,14);
                m.Pole(V(-.071f,0,0),V(.071f,0,0),.056f,.056f,pearl,18);
                foreach(int s in both)m.Pole(V(.068f*s,0,0),V(.082f*s,0,0),.069f,.069f,wood,18);
                m.Oval(V(.034f,-.091f,0),V(.012f,.034f,.012f),rust,9,6);
                m.Pole(V(0,0,0),V(.031f,-.081f,0),.002f,.002f,pearl,5);
            }
            else return;
            task=m.Finish("Tools of the trade",body,finish);
        }

        void Practice(float idle)
        {
            float beat=Sin(phase*1.7f);
            float read=idle*SmoothStep(0,1,Clamp01(.79f+.72f*Cos(phase*.77f)));
            var centre=V(.013f*beat,1.16f+.063f*read,.308f+.019f*read);
            float reach=role switch {0 or 6=>.086f,2=>.043f,3 or 5=>.148f,4=>.135f,_=>.11f};
            var turn=Quaternion.Euler(role is 4 or 2?0:-18-14*read,4*beat,role==4?0:5*beat);
            task.localPosition=centre;
            task.localRotation=turn;
            foreach(int s in both)
            {
                var gripAt=V(reach*s,role is 3 or 5?.016f:role==4?-.023f:0,0);
                if(role==2)gripAt=V(.022f*s,s*(.042f+.016f*beat),0);
                Reach(s,centre+turn*gripAt);
            }
            head.localRotation*=Quaternion.Euler(read*20,read*(6*beat),read*2);
            pupils.localPosition+=V(0,-.0016f*read,0);
        }
    }
}
