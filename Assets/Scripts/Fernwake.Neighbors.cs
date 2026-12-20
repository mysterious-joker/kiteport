using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    // Role numbers are shared with the routines in town. This factory has no
    // fixed collision proxy. The baker, in particular, has a delivery route.
    Figure Neighbor(int role,string name,Vector3 at,float yaw,float scale=1,bool resident=false,bool student=false,bool guest=false)
    {
        var p=new Figure(6,bay,lightInk,Cameo,role,resident,student,guest);
        p.actor.name=name;
        p.actor.SetPositionAndRotation(at,Yaw(yaw));
        p.actor.localScale=Vector3.one*scale;
        return p;
    }

    sealed partial class Figure
    {
        static readonly int[] Aprons={0x3a625f,0xf0e1bf,0x69976c,0x813955,0x458693,0x705497,0x27355d,0x396180,0x686444};
        static readonly int[] Styles={0xeee1c8,0x6a3027,0x96382e,0x352431,0x402326,0x573d4c,0x16182a,0x786660,0xd4d0cf};
        static readonly int[] Tones={0xc28e68,0xbb7a53,0xf4b296,0xb37154,0x8e5237,0xe2a786,0x9c5937,0xcb8355,0xe6af92};
        void TownLocks(BayMesh m)
        {
            bool longHair=role==2||role==5||role==8;
            m.Oval(V(0,.052f,-.031f),V(.105f,.11f,.116f),hair,22,13);
            m.Oval(V(0,.09f,-.016f),V(.108f,.074f,.124f),hair,24,11);
            foreach(int s in both)
            {
                for(int j=0;j<12;j++)
                {
                    float u=j/11f;
                    var start=V(role%2==0?.034f:-.035f,.082f+.057f*u,.092f-.069f*u);
                    var end=V(.088f*s,-.082f+.048f*u,-.078f-.017f*u);
                    Strand(m,hair*(1+.161f*Sin(j*3)),.024f,.002f,start,
                        V(.054f*s,.04f+.137f*u,.116f-.018f*u),V(.14f*s,.059f,.023f-.104f*u),end,10);
                }
                if(longHair)
                {
                    for(int j=0;j<9;j++)
                    {
                        float u=j/8f;
                        var p=V(.104f*s*u,.027f,-.116f+.057f*u);
                        Strand(m,hair*(.9f+.16f*Sin(7*j)),.031f,.003f,p,p+V(.016f*s,-.069f,-.109f),
                            V(u*.111f*s,-.212f,-.146f),V(s*.103f*u,-.352f+.061f*Sin(j),-.189f),12);
                    }
                }
                if(traveller?role==5:role==0||role==7)
                {
                    Strand(m,hair,.012f,.002f,V(.003f*s,-.054f,.108f),V(.021f*s,-.056f,.116f),
                        V(.04f*s,-.069f,.101f),V(.053f*s,-.044f,.083f),10);
                    for(int j=0;j<6;j++)
                    {
                        float u=j/5f;
                        Strand(m,hair*(.93f+.09f*Cos(j)),.014f,.002f,
                            V(.062f*u*s,-.092f+.028f*u,.095f-.029f*u),
                            V(.073f*u*s,-.115f,.083f),V(.043f*u*s,-.138f,.076f),V(.042f*u*s,-.177f+.041f*u,.101f),9);
                    }
                }
                if(traveller && (role==4 || role==6))
                {
                    // Swept-back temples meet a ribbon at the nape, below the
                    // hairline. Keep the brow clear from the gameplay camera.
                    for(int j=0;j<7;j++)
                    {
                        float u=j/6f;
                        Strand(m,Color.Lerp(hair,pearl,.11f*u),.013f,.004f,
                            V(s*.075f,.107f-.082f*u,.067f),
                            V(s*.13f,.118f-.096f*u,.024f),V(s*.129f,.048f-.126f*u,-.106f),
                            V(s*.027f,.002f,-.141f),12,.64f);
                    }
                }
                else if(role==2||role==4||role==5||role==6)
                {
                    for(int i=0;i<8;i++)
                    {
                        float a=PI*i/8;
                        m.Oval(V(s*.079f*Sin(a),.116f+.024f*Cos(13*a),.094f*Cos(a)-.052f),Vector3.one*.054f,
                            hair*(.96f+.15f*Sin(i)),10,7,.059f);
                    }
                }
            }
            if(traveller && (role==4 || role==6))
            {
                var knot=V(0,.024f,-.149f);
                m.Oval(knot,V(.075f,.068f,.067f),hair,18,11);
                for(int i=0;i<11;i++)
                {
                    float w=i/10f;
                    var a=knot+V(.096f*w-.048f,.05f,0);
                    Strand(m,Color.Lerp(hair,pearl,.067f*(i%3)),.012f,.005f,a,
                        a+V(.044f,.049f,-.078f),a+V(-.06f,-.16f,-.077f),knot+V(0,-.052f,-.004f),13);
                }
                m.Pole(knot+V(-.095f,-.012f,.032f),knot+V(.095f,.037f,.023f),.004f,.003f,gold);
                m.Oval(knot+V(.094f,.036f,.023f),Vector3.one*.012f,jade,8,6);
            }
            if(!traveller && (role==1||role==7))
            {
                var cap=role==1?snow:deep;
                Loft(m,cap,0,26,.02f,Level(.078f,.123f,.137f),Level(.119f,.123f,.139f),Level(.157f,.111f,.119f));
                m.Oval(V(0,.149f,-.014f),V(.123f,.051f,.124f),cap,19,11);
                if(role==1)for(int j=0;j<10;j++)
                {
                    var d=Ring(j*PI/5);
                    m.Oval(d*.082f+V(0,.189f,.012f),V(.062f,.067f,.064f),cap,10,7);
                }
                else m.Oval(V(0,.078f,.106f),V(.123f,.017f,.089f),deep,19,8);
            }
            if(role==2||role==8)
            {
                for(int j=0;j<7;j++)
                {
                    float a=j*2*PI/7;
                    m.Oval(V(-.094f+.019f*Sin(a),.092f+.02f*Cos(a),.084f),V(.013f,.012f,.011f),
                        role==2?C(0xe94062):lilac,8,5);
                }
                m.Oval(V(-.094f,.092f,.087f),Vector3.one*.013f,gold,9,6);
            }
            if(role==5)m.Oval(V(0,.147f,-.12f),Vector3.one*.084f,hair,17,10);
        }
        // Stitched travel coats and scarves keep the street silhouettes
        // distinct from Oren's tools, the fisher's cap and Ada's tall hat.
        void TravellingCoat(BayMesh m)
        {
            Color scarf=role%3==0?rust:role%3==1?C(0x5fa095):C(0xc69c51);
            Loft(m,scarf,0,24,.04f,Level(1.421f,.149f,.137f),Level(1.478f,.144f,.125f),
                Level(1.547f,.086f,.094f));
            float side=role%2==0?1:-1;
            var p=V(.071f*side,1.46f,.123f);
            var tail=V(-.067f*side,1.198f,.189f);
            Strand(m,scarf,.052f,.041f,p,V(0,1.374f,.191f),V(-.039f*side,1.293f,.18f),tail,11,.41f);
            for(int i=-2;i<=2;i++)
            {
                var fringe=tail+V(.013f*i,0,0);
                m.Pole(fringe,fringe+V(.009f*side,-.043f+.008f*Abs(i),.002f),.0045f,.002f,pearl,5);
            }
            Jewel(m,p,V(.018f,.018f,.018f),gold);
            var border=Color.Lerp(cloth,ink,.31f);
            var stitching=Color.Lerp(cloth,pearl,.32f);
            Loft(m,border,0,28,.023f,Level(.818f,.201f,.152f),Level(.841f,.203f,.154f));
            foreach(int s in both)
            {
                Vector3 X(float x,float y,float z)=>V(s*x,y,z);
                // Side pockets follow the rounded coat, with braid at the top.
                var tip=X(.14f,.976f,.106f);
                var edge=X(.077f,.944f,.143f);
                m.Face(tip,edge,X(.082f,.886f,.141f),X(.155f,.91f,.099f),border);
                m.Pole(tip,edge,.005f,.005f,stitching,6);
                Jewel(m,X(.112f,.946f,.129f),Vector3.one*.006f,gold);
                if(role%2==1)
                {
                    var lapel=X(.149f,1.423f,.114f);
                    var throat=X(.071f,1.412f,.149f);
                    var peak=X(.094f,1.314f,.158f);
                    m.Face(lapel,throat,peak,X(.126f,1.357f,.157f),border);
                    m.Pole(lapel,throat,.003f,.003f,stitching,5);
                }
            }
        }
        void AtWork(BayMesh m)
        {
            Color leather=C(0x753a2b);
            if(role==1||role==2||role==4)
            {
                var linen=role==1?leather:role==2?C(0xe1cf8b):snow;
                Loft(m,linen,0,30,.023f,Level(.722f,.243f,.226f),
                    Level(.941f,.221f,.163f),Level(1.012f,.174f,.151f));
                m.Face(V(-.111f,1.007f,.168f),V(.111f,1.007f,.168f),V(.108f,1.383f,.164f),V(-.108f,1.383f,.164f),linen);
                foreach(int s in both)Strand(m,linen,.014f,.014f,V(.109f*s,1.364f,.169f),V(.133f*s,1.399f,.139f),
                    V(.104f*s,1.497f,.087f),V(.111f*s,1.509f,-.044f));
                m.Box(V(-.035f,1.161f,.172f),V(.12f,.096f,.004f),Color.Lerp(linen,ink,.21f));
                if(role==2)for(int j=0;j<4;j++)
                {
                    var tip=V(-.095f+.033f*j,1.256f+.034f*Cos(j*13),.182f);
                    m.Pole(V(-.041f,1.213f,.168f),tip,.004f,.003f,cloth,5);
                    m.Oval(tip,Vector3.one*.021f,j%2==0?port:lilac,8,5);
                }
            }
            if(role==0||role==6)
            {
                // A brass clock with two separate hands, or a calibrated globe.
                var p=V(-.087f,1.263f,.155f);
                m.Pole(p,p+V(0,0,.029f),.062f,.061f,gold,24);
                m.Pole(p+V(0,0,.029f),p+V(0,0,.032f),.052f,.051f,role==0?snow:deep,24);
                for(int i=0;i<12;i++)
                {
                    float a=PI*i/6;
                    m.Oval(p+V(.043f*Sin(a),.043f*Cos(a),.034f),Vector3.one*.0031f,role==0?ink:gold,6,4);
                }
                if(role==0)
                {
                    m.Pole(p+V(0,0,.034f),p+V(-.029f,.018f,.034f),.004f,.002f,ink,5);
                    m.Pole(p+V(0,0,.034f),p+V(.025f,.027f,.034f),.003f,.002f,ink,5);
                }
                else Jewel(m,p+V(0,0,.032f),Vector3.one*.024f,lake);
                Strand(m,gold,.0037f,.003f,p,V(-.093f,1.11f,.199f),V(.113f,1.093f,.184f),V(.128f,1.33f,.146f));
            }
            if(role==3||role==5||role==8)
            {
                Strand(m,leather,.021f,.023f,V(.166f,1.451f,.009f),
                    V(.122f,1.34f,.244f),V(-.133f,1.045f,.239f),V(-.187f,.946f,.129f));
                m.Box(V(-.175f,.912f,.147f),V(.172f,.208f,.064f),leather);
                m.Box(V(-.174f,.912f,.182f),V(.152f,.184f,.007f),C(0x8b5235));
                Jewel(m,V(-.172f,.921f,.183f),V(.019f,.038f,.009f),gold);
            }
            if(role==7)Loft(m,rust,0,24,.062f,Level(1.464f,.144f,.124f),Level(1.537f,.081f,.087f));
        }
    }
}
