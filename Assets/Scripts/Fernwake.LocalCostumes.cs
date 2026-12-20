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

        void Bakery()
        {
            var m=new BayMesh();
            var willow=C(0x986031);
            var centre=V(0,1.187f,.436f);
            // Woven basket with two reinforced handholds.
            Loft(m,willow,0,32,0,Level(1.09f,.178f,.122f,.436f),Level(1.196f,.226f,.156f,.436f));
            for(int j=0;j<5;j++)
            for(int i=0;i<24;i++)
            {
                Vector3 Weft(int k)
                {
                    float a=k*PI/12;
                    float tuck=(k+j)%2==0?.004f:-.004f;
                    return centre+V((.184f+.011f*j+tuck)*Sin(a),-.092f+.025f*j,(.125f+.009f*j+tuck)*Cos(a));
                }
                m.Pole(Weft(i),Weft(i+1),.0087f,.0087f,j==4?gold:C(0xc89052),6);
            }
            for(int i=-1;i<=1;i++)
            {
                var p=centre+V(i*.113f,.007f,.004f);
                m.Oval(p,V(.065f,.082f,.137f),C(0xde8634),15,9);
                for(int k=-1;k<=1;k++)
                {
                    var cut=p+V(0,.081f-.008f*Abs(k),k*.049f);
                    m.Pole(cut-V(.032f,.009f,.012f),cut+V(.032f,-.009f,.012f),.007f,.007f,pearl,7);
                }
                if(i!=0)m.Pole(centre+V(i*.222f,0,-.074f),centre+V(i*.222f,0,.074f),.014f,.014f,willow,8);
            }
            breadBasket=m.Finish("Ada's first batch",body,finish).gameObject;
            breadBasket.SetActive(false);
        }
    }
}
