using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    sealed partial class Figure
    {
        // Winterglass regalia. Six branches on a bell of ice are repeated in
        // the crown, collar clasp and embroidery. The central one is broken.
        static readonly Color moon=C(0xe7f1ff),lake=C(0x29bad0),deep=C(0x14234c),
            lilac=C(0xb9b6ee),snow=C(0xf3e7d9),port=C(0x85344f),blue=C(0x315c9a);
        Transform braid,train,earL,earR;
        float previousBearing,wind;
        static void Jewel(BayMesh m,Vector3 p,Vector3 radius,Color c)
        {
            // Two bands of differently inclined facets reflect the key at
            // different angles as the speaker turns.
            Vector3 Facet(float i,float y,float size)=>p+Vector3.Scale(radius,
                V(Sin(i*PI*.25f)*size,y,Cos(i*PI*.25f)*size));
            for(int i=0;i<8;i++)
            {
                var a=Facet(i,-.11f,1);var b=Facet(i+1,-.11f,1);
                var r=Facet(i+.5f,.47f,.72f);
                void Cut(Vector3 p1,Vector3 p2,Vector3 p3,float tint)
                {
                    var n=Vector3.Cross(p2-p1,p3-p1).normalized;
                    int k=m.Point(p1,n,c*tint,.65f);
                    m.Point(p2,n,c*tint,.65f);
                    m.Point(p3,n,c*tint,.65f);m.Tri(k,k+1,k+2);
                }
                Cut(a,p-Vector3.up*radius.y,b,.72f+.19f*Cos(i*2));
                Cut(a,b,r,1.01f+.16f*Cos(3*i));
                var next=Facet(i+1.5f,.47f,.72f);
                Cut(b,next,r,.86f);
                Cut(r,next,p+Vector3.up*radius.y,1.1f);
            }
        }
        static void Stitch(BayMesh m,Vector3 center,float radius,Color c)
        {
            for(int i=0;i<6;i++)
            {
                float a=i*PI/3;
                var d=V(Sin(a),Cos(a),0)*radius;
                var r=V(Cos(a),-Sin(a),0)*radius*.211f;
                var tip=center+d;
                m.Pole(center,tip,radius*.065f,radius*.043f,c,5);
                foreach(int s in both)m.Pole(center+d*.52f,center+d*.76f+r*s,radius*.061f,radius*.037f,c,5);
            }
        }
        void Coronation(BayMesh m,BayMesh lit)
        {
            // A high folded knot is set behind a low asymmetrical part.
            // The sweep from that part overlaps the temple, leaving an ear
            // showing on one side and the other tucked behind the plait.
            var glint=C(0x8b89c7);
            m.Oval(V(0,.096f,.031f),V(.099f,.065f,.077f),hair,28,14);
            m.Oval(V(0,.042f,-.046f),V(.117f,.117f,.123f),hair,34,19);
            m.Oval(V(-.025f,.119f,-.069f),V(.105f,.079f,.098f),hair,30,17);
            m.Oval(V(.044f,.087f,-.134f),V(.097f,.112f,.085f),hair,28,18);
            m.Oval(V(.019f,-.038f,-.119f),V(.118f,.108f,.078f),hair*.8f,26,14);
            foreach(int s in both)
            {
                Vector3 X(float x,float y,float z)=>V(x*s,y,z);
                for(int i=0;i<20;i++)
                {
                    float t=i/19f,high=.007f*Sin(i*2);
                    var p=V(-.032f,.082f+.093f*t,.092f-.158f*t);
                    var a=X(.057f,.033f+.16f*t+high,.151f-.178f*t);
                    var b=X(.147f,.058f+.056f*t,.064f-.262f*t);
                    var end=X(.096f,-.037f+.108f*t,-.079f-.076f*t);
                    Strand(m,hair*(1+.19f*Sin(i*2)),.017f,.008f,p,a,b,end,16,.83f);
                    var lift=X(.005f,.015f,.011f);
                    Strand(m,i%4==0?glint:hair*1.46f,.0013f,.00012f,p+lift,a+lift,b+lift,end,16);
                }
                for(int i=0;i<6;i++)
                {
                    float k=i*.004f;
                    Strand(m,i%2==0?glint:hair,.0036f,.00026f,
                        X(.09f,.047f+k,.067f),X(.07f+k,-.02f,.084f),X(.14f,-.08f+k,.016f),
                        X(.094f,-.158f+.008f*i,.024f),14);
                }
                // An openwork crest instead of a solid crown. Gold leaf above
                // a band of enamel, alternately branching and drawing inward.
                Vector3 Crest(float a,float h,float r=0)=>X((.13f+r)*Sin(a),h,(.131f+r)*Cos(a)-.014f);
                for(int j=0;j<22;j++)
                {
                    float a=1.86f*j/22,b=1.86f*(j+1)/22;
                    Vector3 Band(float v,float y)=>Crest(v,.077f+.026f*Sin(2*v)+y);
                    m.Pole(Band(a,0),Band(b,0),.0062f,.0062f,gold,8);
                    m.Pole(Band(a,.012f),Band(b,.012f),.0037f,.0037f,moon,6);
                    if(j%2==1)Jewel(m,Band(a,.011f)+X(.006f*Sin(a),0,.006f*Cos(a)),V(.004f,.005f,.004f),lake);
                }
                for(int i=0;i<4;i++)
                {
                    float a=.396f*i;
                    float h=i==0?.247f:i==1?.195f:i==2?.216f:.166f;
                    var low=Crest(a,.085f+.026f*Sin(a*2));
                    var tip=Crest(a,h,.028f);
                    var centre=Crest(a,(h+low.y)*.5f,.017f);
                    foreach(int e in both)
                    {
                        if(i==0 && e<0)continue;
                        var k=Crest(a+e*.185f,.138f,.011f);
                        Strand(m,gold,.0034f,.0011f,low,k,Crest(a+e*.12f,h-.046f,.021f),tip,12);
                        var sprig=Crest(a+e*.165f,h-.018f,.029f);
                        m.Pole(centre,sprig,.0028f,.0005f,moon,6);
                        lit.Oval(sprig,Vector3.one*.0029f,lake,6,4);
                    }
                    m.Pole(low,tip,.0028f,.0011f,moon,6);
                    if(i==0 && s<0)continue;
                    Jewel(m,centre+X(0,0,.003f),V(.009f,.025f,.008f),i%2==0?lake:lilac);
                    Jewel(m,tip,V(.0036f,.009f,.0036f),snow);
                }
                Strand(m,gold,.0021f,.0011f,X(.067f,.091f,.111f),X(.058f,.077f,.116f),
                      X(.03f,.069f,.116f),V(0,.055f,.116f));
            }
            Jewel(m,V(0,.055f,.117f),V(.007f,.015f,.007f),lake);
        }

        void Winter(BayMesh skirt,BayMesh m,BayMesh hand)
        {
            Loft(skirt,deep,0,56,.053f,
                Level(.032f,.328f,.274f,-.042f),Level(.135f,.318f,.258f,-.029f),
                Level(.404f,.263f,.201f,-.019f),Level(.769f,.218f,.154f),
                Level(.919f,.177f,.137f),Level(1.06f,.143f,.114f));
            Loft(skirt,moon,0,56,.053f,Level(.05f,.335f,.277f,-.042f),Level(.074f,.333f,.275f,-.04f));
            Loft(skirt,lake,0,56,.053f,Level(.093f,.33f,.272f,-.036f),Level(.102f,.328f,.269f,-.034f));
            foreach(int s in both)
            {
                Vector3 X(float x,float y,float z)=>V(x*s,y,z);
                skirt.Oval(X(.1f,.046f,.102f),V(.062f,.054f,.142f),ink,15,8);
                Strand(skirt,blue,.043f,.028f,X(.047f,.99f,.126f),X(.056f,.629f,.196f),
                    X(.165f,.394f,.191f),X(.196f,.116f,.185f),21,.32f);
                Strand(skirt,gold,.005f,.003f,X(.023f,1.003f,.143f),X(.029f,.733f,.186f),
                    X(.119f,.414f,.221f),X(.164f,.119f,.209f),24);
                for(int j=0;j<6;j++)
                {
                    float t=j/5f;
                    var p=X(.175f-.113f*t,.149f+.698f*t,.201f-.044f*t+.014f*Sin(PI*t));
                    Stitch(skirt,p,.034f-.014f*t,moon);
                    Jewel(skirt,p,V(.006f,.009f,.006f),lake);
                }
                // Structured upper sleeve over a tapered cuff. The raised
                // hand opens against the sky as she describes the expedition.
                var sleeve=s>0?hand:m;
                var shoulder=X(.175f,1.408f,.003f);
                var elbow=X(.247f,1.106f,.022f);
                var wrist=s<0?X(.159f,.954f,.171f):X(.229f,1.004f,.247f);
                var axis=(wrist-elbow).normalized;
                sleeve.Oval(shoulder,V(.081f,.083f,.086f),cloth,16,10);
                Strand(sleeve,blue,.085f,.064f,shoulder,X(.221f,1.376f,.019f),
                    X(.238f,1.212f,0),elbow,14,.98f);
                sleeve.Oval(elbow,Vector3.one*.063f,blue,15,10);
                Strand(sleeve,cloth,.063f,.045f,elbow,elbow+axis*.09f,wrist-axis*.097f,wrist,12,1);
                sleeve.Pole(wrist-axis*.071f,wrist,.055f,.058f,deep,20);
                for(int j=0;j<2;j++)sleeve.Pole(wrist-axis*(.068f*j+.004f),wrist-axis*(.068f*j-.004f),
                    .059f,.059f,gold,22);
                var palm=wrist+axis*.044f;
                sleeve.Oval(palm,V(.037f,.025f,.057f),skin,19,10);
                for(int j=0;j<4;j++)
                {
                    var p=palm+X(.0175f*j-.026f,.003f,.026f);
                    float len=j==1?.083f:j==3?.061f:.073f;
                    var tip=p+X(.003f*j-.034f,-.028f-j*.004f,len);
                    Strand(sleeve,skin,.0104f,.0071f,p,p+X(-.01f,-.011f,.04f),tip+X(.004f,.017f,-.018f),tip,10,.93f);
                    sleeve.Oval(tip,Vector3.one*.0071f,skin,8,5);
                    if(j==2)
                    {
                        sleeve.Pole(p+X(-.003f,-.002f,.009f),p+X(-.007f,-.004f,.017f),.011f,.011f,gold,9);
                        Jewel(sleeve,p+X(-.004f,.009f,.015f),Vector3.one*.0065f,lake);
                    }
                }
                Strand(sleeve,skin,.016f,.009f,palm+X(-.023f,-.005f,-.018f),
                    palm+X(-.061f,-.011f,.001f),palm+X(-.064f,-.021f,.028f),palm+X(-.059f,-.026f,.046f));
            }
            Loft(m,blue,0,40,.012f,Level(.869f,.189f,.139f),Level(.986f,.157f,.13f),
                Level(1.09f,.138f,.119f),Level(1.176f,.149f,.125f),Level(1.285f,.174f,.149f,.009f),
                Level(1.384f,.194f,.122f),Level(1.459f,.178f,.103f),Level(1.495f,.074f,.068f));
            Loft(m,skin,0,28,0,Level(1.439f,.073f,.072f),Level(1.527f,.051f,.055f),Level(1.636f,.056f,.059f));
            Loft(m,deep,0,32,0,Level(1.449f,.122f,.107f),Level(1.501f,.075f,.074f),Level(1.532f,.063f,.062f));
            Loft(m,gold,0,32,0,Level(1.514f,.071f,.068f),Level(1.521f,.069f,.067f));
            Loft(m,deep,0,36,0,Level(1.014f,.165f,.14f),Level(1.077f,.156f,.133f));
            Jewel(m,V(0,1.048f,.136f),V(.041f,.052f,.017f),gold);
            Jewel(m,V(0,1.048f,.149f),V(.026f,.038f,.011f),lake);
            foreach(int s in both)
            {
                Vector3 X(float x,float y,float z)=>V(x*s,y,z);
                // Dense collar of ivory feathers tipped with lavender.
                var a=X(.121f,1.461f,-.029f);var d=V(0,1.335f,.158f);
                Strand(m,snow,.087f,.038f,a,X(.256f,1.48f,.014f),X(.152f,1.303f,.179f),d,18);
                for(int j=0;j<30;j++)
                {
                    float u=j/29f,theta=u*PI*.79f;
                    var p=X(.206f*Sin(theta),1.355f+.134f*u,.139f*Cos(theta)+.01f);
                    Strand(m,j%4==0?lilac:moon,.037f,.001f,p,
                        p+X(.011f,-.012f,.033f),p+X(.035f,-.021f,.065f),
                        p+X(.032f+.028f*Sin(theta),-.087f+.021f*Sin(j*2),.037f),8,.52f);
                }
                Strand(m,gold,.004f,.003f,X(.137f,1.389f,.156f),X(.089f,1.31f,.189f),
                    X(.042f,1.282f,.202f),V(0,1.274f,.204f),15);
                Strand(m,moon,.007f,.002f,X(.104f,1.321f,.147f),X(.11f,1.31f,.187f),
                    X(.071f,1.207f,.153f),V(0,1.106f,.137f),14);
            }
            var brooch=V(0,1.343f,.196f);
            Stitch(m,brooch,.059f,gold);
            Jewel(m,brooch,V(.019f,.033f,.021f),lake);
            Jewel(m,V(0,1.254f,.205f),V(.01f,.022f,.012f),lilac);
        }

        void Drape()
        {
            foreach(int s in both)
            {
                var pendant=new BayMesh();
                Jewel(pendant,Vector3.zero,Vector3.one*.007f,gold);
                pendant.Pole(Vector3.zero,V(0,-.044f,0),.0014f,.001f,gold,6);
                Jewel(pendant,V(0,-.051f,0),V(.006f,.017f,.006f),lake);
                var e=pendant.Finish("Drop pearl",head,finish,false,false);
                e.localPosition=V(.105f*s,-.04f,.023f);
                if(s<0)earL=e;else earR=e;
            }
            // Three interwoven strands along the far shoulder.
            var tail=new BayMesh();
            for(int j=0;j<3;j++)
            for(int i=0;i<36;i++)
            {
                Vector3 Knot(float u)
                {
                    float a=10*PI*u+j*PI*2/3;
                    float r=Lerp(.034f,.014f,u);
                    return V(.09f*Sin(u*PI*.82f)+r*Sin(a),-.768f*u,
                        -.084f*Sin(u*PI*.67f)+r*.79f*Sin(2*a));
                }
                float t=i/36f;
                tail.Pole(Knot(t),Knot(t+1f/36),.036f-.023f*t,.0355f-.023f*t,
                    j==0?hair:j==1?C(0x555287):C(0x7773a6),9);
            }
            Jewel(tail,V(.05f,-.767f,-.074f),V(.027f,.044f,.027f),gold);
            braid=tail.Finish("Interwoven braid",head,finish);
            braid.localPosition=V(.045f,.048f,-.139f);
            var cloak=new BayMesh();
            for(int j=0;j<=18;j++)
            for(int i=0;i<=44;i++)
            {
                float t=j/18f,u=i/22f-1;
                float w=.227f+.193f*t;
                float z=-.062f-.289f*t-.11f*Sin(t*PI)+(.086f+.19f*t)*u*u;
                var p=V(u*w,-1.414f*t+.121f*t*u*u,z+.023f*Cos(6*PI*u+t));
                int k=cloak.Point(p,V(-.43f*Sin(6*PI*u+t),.19f,-1).normalized,
                    i==0||i==44||j==18?gold:i==1||i==43?port:Color.Lerp(blue,deep,t));
                if(j>0 && i>0)cloak.Quad(k-46,k-45,k,k-1);
            }
            train=cloak.Finish("Lined mantle",body,finish);
            train.localPosition=V(0,1.445f,-.02f);
            previousBearing=actor.eulerAngles.y;
        }
        void Wind(float dt,float word)
        {
            float heading=actor.eulerAngles.y;
            wind=Lerp(wind,Clamp(DeltaAngle(previousBearing,heading)/Max(dt,.01f),-125,125),1-Exp(-6*dt));
            previousBearing=heading;
            float t=phase;
            braid.localRotation=Quaternion.Euler(1.4f*Sin(t*2),-.12f*wind,2*Sin(1.9f*t)+.056f*wind);
            train.localRotation=Quaternion.Euler(1.9f+1.5f*Sin(t*1.63f),-.079f*wind,0);
            earL.localRotation=Quaternion.Euler(3*Sin(t*3),0,.075f*wind+word*2);
            earR.localRotation=Quaternion.Euler(4*Cos(t*3),0,.092f*wind+word*3);
            gesture.localRotation=Quaternion.Euler(-2-talking*(12+word*8),-talking*6,talking*4);
        }
    }
}
