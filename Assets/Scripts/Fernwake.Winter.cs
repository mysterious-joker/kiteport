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
        Transform train,earL,earR;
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
        // Two soft twists with loose temple curls. The hair follows the
        // skull in profile instead of forming a second high knot above it.
        void Coronation(BayMesh m,BayMesh lit)
        {
            var warm=C(0xa15148);
            m.Oval(V(0,.036f,-.042f),V(.126f,.12f,.116f),hair,38,23);
            m.Oval(V(0,.102f,.016f),V(.104f,.068f,.098f),hair,34,20);
            m.Oval(V(0,-.017f,-.082f),V(.121f,.091f,.064f),hair*.84f,28,16);
            foreach(int s in both)
            {
                Vector3 H(float x,float y,float z)=>V(x*s,y,z);
                for(int j=0;j<17;j++)
                {
                    float t=j/16f;
                    var a=V(-.027f,.083f+.078f*t,.099f-.099f*t);
                    var b=H(.068f,.048f+.132f*t,.155f-.078f*t);
                    var c=H(.132f,.061f+.063f*t,.085f-.116f*t);
                    var d=H(.112f,-.008f+.051f*t,-.035f-.073f*t);
                    Tress(m,Color.Lerp(hair,warm,.17f+.115f*Sin(j*2)),.016f,.012f,a,b,c,d,16);
                    if(j%3==0)
                    {
                        var edge=V(s*.007f,.006f,.013f);
                        Tress(m,warm,.0011f,.0005f,a+edge,b+edge,c+edge,d+edge,16);
                    }
                }
                // Loose frost-lit curls taper toward the brows, following the hairline.
                for(int j=0;j<6;j++)
                {
                    float k=j/5f, a=s==1?.015f:-.009f;
                    var start=V(-.022f,.113f,.093f);
                    var mid=H(.018f+.057f*k,.088f,.151f-.018f*k);
                    var curl=H(.014f+a+.078f*k,.043f+.011f*Sin(5*k),.127f-.02f*k);
                    var end=H(.037f+.062f*k,.052f-.053f*k*k+.008f*Sin(9*k),.111f-.039f*k*k);
                    Tress(m,Color.Lerp(hair,warm,.086f+.18f*k),.0145f,.00033f,start,mid,curl,end,24,.59f);
                    if(j%2==0)Tress(m,warm,.001f,.00015f,start,mid+V(0,0,.013f),curl+V(0,0,.008f),end,19);
                }
                // Falling locks sit outside the eyelash silhouette.
                for(int i=0;i<4;i++)
                {
                    var p=H(.094f+i*.004f,.052f,.07f-i*.01f);
                    var q=H(.134f,-.006f,.064f);
                    var d=H(.105f,-.079f,.043f+i*.008f);
                    Tress(m,i==2?warm:hair,.012f,.0008f,p,q,H(.097f,-.027f,.099f),d,17);
                }
                m.Oval(H(.115f,-.032f,-.057f),V(.041f,.042f,.045f),port,20,12);
                Jewel(m,H(.133f,-.029f,-.019f),V(.014f,.015f,.009f),lake);
                m.Oval(H(.122f,-.021f,.009f),Vector3.one*.007f,moon,10,7);
            }
            // A low circlet of three nodding snowdrop flowers. The light
            // catches porcelain petals backed by a narrow silver wire.
            Vector3 Hoop(float a)=>V(Sin(a)*.116f,.135f-.022f*Cos(a),Cos(a)*.11f+.008f);
            for(int j=0;j<52;j++)m.Pole(Hoop(j*PI/26),Hoop((j+1)*PI/26),.0042f,.0042f,gold,9);
            for(int k=-2;k<=2;k++)
            {
                var p=Hoop(k*.408f);
                float h=k==0?.078f:Abs(k)==1?.055f:.031f;
                float r=k==0?1:Abs(k)==1?.82f:.64f;
                var tip=p+V(k*.008f,h,.013f);
                for(int side=-1;side<=1;side+=2)
                {
                    Strand(m,gold,.0023f,.0015f,p,p+V(.028f*side,h*.31f,0),
                        tip+V(side*.017f,.003f,-.009f),tip,13);
                }
                Jewel(m,p+V(0,-.003f,.007f),new Vector3(.006f,.008f,.005f),lake);
                for(int j=-1;j<=1;j++)
                {
                    var foot=tip+V(.015f*j,-.028f+j*j*.004f,.007f-.002f*Abs(j))*r;
                    Strand(m,j==0?moon:lilac,.005f,.0013f,tip,tip+V(.009f*j,-.008f,.006f),foot-Vector3.up*.003f,foot,11);
                    m.Oval(Vector3.Lerp(tip,foot,.58f),V(.006f,.01f,.004f)*r,moon,10,7);
                }
                Jewel(m,tip,V(.006f,.008f,.006f)*r,gold);
                lit.Oval(tip+Vector3.up*.006f,Vector3.one*.0022f,moon,8,5);
            }
        }

        void Winter(BayMesh skirt,BayMesh m,BayMesh hand)
        {
            Loft(skirt,deep,0,56,.053f,
                Level(.124f,.328f,.274f,-.042f),Level(.195f,.318f,.258f,-.029f),
                Level(.404f,.263f,.201f,-.019f),Level(.769f,.218f,.154f),
                Level(.919f,.177f,.137f),Level(1.06f,.143f,.114f));
            Loft(skirt,moon,0,56,.053f,Level(.134f,.335f,.277f,-.042f),Level(.157f,.333f,.275f,-.04f));
            Loft(skirt,lake,0,56,.053f,Level(.177f,.33f,.272f,-.036f),Level(.187f,.328f,.269f,-.034f));
            foreach(int s in both)
            {
                Vector3 X(float x,float y,float z)=>V(x*s,y,z);
                skirt.Oval(X(.11f,.071f,.083f),V(.083f,.073f,.154f),C(0x603345),19,10);
                skirt.Oval(X(.11f,.142f,.035f),V(.082f,.081f,.099f),port,16,8);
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
                // mitten tips forward as she describes the expedition.
                var sleeve=s>0?hand:m;
                var shoulder=X(.175f,1.408f,.003f);
                var elbow=X(.247f,1.106f,.022f);
                var wrist=s<0?X(.159f,.954f,.171f):X(.229f,1.004f,.247f);
                var axis=(wrist-elbow).normalized;
                sleeve.Oval(shoulder,V(.081f,.083f,.086f),cloth,16,10);
                SewSleeve(sleeve,shoulder,elbow,.083f,.063f,blue,s,false);
                sleeve.Oval(elbow,Vector3.one*.063f,blue,15,10);
                SewSleeve(sleeve,elbow,wrist,.063f,.047f,cloth,s,true);
                var seam=wrist-axis*.063f+X(.052f,0,0);
                Strand(sleeve,lilac,.004f,.002f,elbow+X(.061f,0,0),elbow+axis*.08f+X(.079f,0,0),
                    seam-axis*.047f,seam,9);
                sleeve.Pole(wrist-axis*.071f,wrist,.055f,.058f,deep,20);
                for(int j=0;j<2;j++)sleeve.Pole(wrist-axis*(.068f*j+.004f),wrist-axis*(.068f*j-.004f),
                    .059f,.059f,gold,22);
                var palm=wrist+axis*.066f;
                sleeve.Pole(wrist,palm,.042f,.05f,port,16);
                sleeve.Oval(palm,V(.052f,.057f,.073f),port,20,12);
                sleeve.Oval(palm+X(-.044f,.016f,.007f),V(.027f,.027f,.046f),port,14,9);
                for(int k=0;k<14;k++)
                {
                    float a=k*PI/7;
                    var edge=Vector3.Cross(axis,Vector3.right).normalized;
                    var across=Vector3.Cross(edge,axis).normalized;
                    var fleece=wrist-axis*.009f+(edge*Sin(a)+across*Cos(a))*.054f;
                    sleeve.Oval(fleece,V(.013f,.013f,.016f),k%3==0?moon:snow,9,5);
                }
                sleeve.Pole(wrist-axis*.041f,wrist-axis*.002f,.059f,.061f,snow,18);
                for(int j=0;j<3;j++)
                    sleeve.Pole(palm+X(.042f,-.021f,.012f*j),palm+X(.051f,.022f,.012f*j),.0029f,.0029f,gold,6);
            }
            // An oilskin field pocket holds a gilded sounding fork and a
            // calibrated ice pin. The two tines have different coloured tips.
            var pouch=V(-.068f,.845f,.165f);
            var hide=C(0x674033);var flap=C(0x995139);
            Loft(m,hide,pouch.x,28,.008f,Level(.745f,.052f,.027f,.157f),
                Level(.763f,.103f,.048f,.161f),Level(.814f,.123f,.053f,.168f),
                Level(.915f,.126f,.05f,.166f),Level(.939f,.111f,.032f,.165f),
                Level(.936f,.109f,.03f,.165f),Level(.909f,.105f,.028f,.166f));
            Loft(m,flap,pouch.x,28,.008f,Level(.842f,.114f,.049f,.178f),
                Level(.86f,.125f,.055f,.176f),Level(.921f,.13f,.056f,.169f),
                Level(.94f,.114f,.034f,.165f));
            foreach(int s in both)
            {
                var top=V(pouch.x+.072f*s,1.043f,.111f);
                Strand(m,hide,.017f,.017f,top,top+V(.037f,.007f,.033f),pouch+V(.062f*s,.122f,.035f),
                    pouch+V(.062f*s,.067f,.037f),10,.5f);
                m.Oval(pouch+V(.062f*s,.071f,.059f),V(.005f,.005f,.004f),gold,8,5);
            }
            Jewel(m,pouch+V(0,.003f,.065f),V(.019f,.022f,.011f),gold);
            foreach(int s in both)
            {
                var tab=pouch+V(s*.063f,.052f,.046f);
                Strand(m,C(0x764538),.012f,.01f,tab,tab+V(.019f,-.009f,.024f),
                    tab+V(.023f,-.114f,.011f),tab+V(.023f,-.132f,-.026f));
                m.Oval(tab+V(.013f,-.051f,.013f),V(.005f,.006f,.004f),gold,8,5);
            }
            for(int j=-7;j<=7;j++)
            {
                float t=j/7f,x=t*.094f,y=.032f*t*t;
                var seam=pouch+V(x,.014f+y*.015f,.067f-.016f*t*t);
                m.Pole(seam,seam+V(.007f,.004f*t,0),.0017f,.0017f,pearl,5);
            }
            foreach(int d in both)
            {
                var a=pouch+V(.05f+d*.018f,.087f,0);
                m.Pole(a,a+Vector3.up*.137f,.009f,.008f,gold,9);
                Jewel(m,a+Vector3.up*.137f,V(.012f,.014f,.012f),d==1?moon:lake);
            }
            m.Pole(pouch+V(-.066f,.08f,0),pouch+V(-.094f,.173f,0),.011f,.012f,moon,8);
            Loft(m,blue,0,40,.012f,Level(.869f,.189f,.139f),Level(.986f,.157f,.13f),
                Level(1.09f,.138f,.119f),Level(1.176f,.149f,.125f),Level(1.285f,.174f,.149f,.009f),
                Level(1.384f,.194f,.122f),Level(1.459f,.178f,.103f),Level(1.495f,.074f,.068f));
            Loft(m,skin*.95f,0,28,0,Level(1.439f,.073f,.072f),Level(1.527f,.053f,.056f),
                Level(1.591f,.059f,.058f,.004f),Level(1.628f,.063f,.062f,.004f));
            Loft(m,deep,0,40,0,Level(1.446f,.159f,.125f),Level(1.463f,.134f,.115f),
                Level(1.498f,.087f,.085f),Level(1.53f,.067f,.067f),Level(1.536f,.059f,.059f),
                Level(1.531f,.05f,.049f));
            Loft(m,gold,0,40,0,Level(1.514f,.079f,.077f),Level(1.521f,.075f,.074f));
            Loft(m,lilac,0,40,0,Level(1.486f,.107f,.1f),Level(1.492f,.096f,.092f));
            var frostPin=V(0,1.452f,.124f);
            Stitch(m,frostPin,.031f,moon);
            Jewel(m,frostPin+Vector3.forward*.006f,V(.011f,.014f,.008f),lake);
            Loft(m,deep,0,36,0,Level(1.014f,.165f,.14f),Level(1.077f,.156f,.133f));
            Jewel(m,V(0,1.048f,.136f),V(.041f,.052f,.017f),gold);
            Jewel(m,V(0,1.048f,.149f),V(.026f,.038f,.011f),lake);
            foreach(int s in both)
            {
                Vector3 X(float x,float y,float z)=>V(x*s,y,z);
                // Dense collar of ivory feathers tipped with lavender.
                var a=X(.121f,1.461f,-.029f);var d=V(0,1.335f,.158f);
                Strand(m,snow,.071f,.036f,a,X(.256f,1.48f,.014f),X(.152f,1.303f,.179f),d,18);
                for(int k=0;k<15;k++)
                {
                    float t=k/14f,angle=1.59f*t;
                    var basePoint=X(.195f*Sin(angle),1.343f+.111f*t*t,.159f*Cos(angle)+.012f);
                    Strand(m,k%3==1?moon:snow,.021f,.002f,basePoint,basePoint+X(.007f,.028f,.007f),
                        basePoint+X(.02f,.042f,.004f),basePoint+X(.029f,.046f+.007f*Sin(k*4),-.014f),7,.5f);
                }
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
            foreach(int side in both)
            {
                // Each little bunch has a separate swing pivot below its bow.
                var tail=new BayMesh();
                for(int j=0;j<9;j++)
                {
                    float a=j*2.4f;
                    var start=V(.015f*Cos(a),0,.013f*Sin(a));
                    var middle=V(.047f*side+.029f*Cos(a),-.067f,.055f+.025f*Sin(a));
                    Tress(tail,j%3==1?hair*1.23f:hair,.014f,.019f,start,start+V(.01f*side,-.033f,-.02f),
                        middle+V(.031f*side,.012f,-.051f),middle,15);
                    tail.Oval(middle,Vector3.one*.0192f,j%3==1?hair*1.23f:hair,16,9);
                    Tress(tail,j%3==1?hair*1.23f:hair,.019f,.0007f,middle,middle+V(-.014f*side,-.008f,.022f),
                        middle+V(-.019f*side,-.026f,.044f),middle+V(-.021f*side,.009f+.006f*Sin(a),.068f),16);
                }
                var t=tail.Finish("Ribbon curls",head,finish);
                t.localPosition=V(.116f*side,-.045f,-.071f);
                if(side<0)earL=t;else earR=t;
            }
            // A quilted knee-length cape with a double embroidered border.
            var cloak=new BayMesh();
            Vector3 Cape(float u,float t)
            {
                float angle=u*PI*.59f;
                float r=.23f+.129f*t+.018f*Cos(PI*u*6)*t;
                return V(Sin(angle)*r,-.964f*t+.142f*u*u*t,-Cos(angle)*r*1.02f);
            }
            for(int j=0;j<=22;j++)
            for(int i=0;i<=48;i++)
            {
                float t=j/22f,u=i/24f-1;
                var n=Vector3.Cross(Cape(u+.01f,t)-Cape(u-.01f,t),Cape(u,t+.01f)-Cape(u,t-.01f)).normalized;
                int k=cloak.Point(Cape(u,t),n,i==0||i==48||j==22?gold:j==21?moon:Color.Lerp(C(0x128282),deep,t));
                if(j>0 && i>0)cloak.Quad(k-50,k-49,k,k-1);
            }
            for(int j=-8;j<=8;j++)
            {
                float u=j*.102f;
                var at=Cape(u,.834f);
                var across=(Cape(u+.012f,.834f)-Cape(u-.012f,.834f)).normalized;
                var outwards=new Vector3(at.x,0,at.z).normalized;
                for(int i=0;i<6;i++)
                {
                    var a=PI*i/3;
                    var p=at+outwards*.008f;
                    var b=p+.033f*(across*Sin(a)+Vector3.up*Cos(a));
                    cloak.Pole(p,b,.0037f,.0021f,moon,5);
                }
                Jewel(cloak,at+outwards*.009f,Vector3.one*.012f,gold);
            }
            train=cloak.Finish("Snowdrop mantle",body,finish);
            train.localPosition=V(0,1.407f,-.008f);
            previousBearing=actor.eulerAngles.y;
        }

        MaterialPropertyBlock expression;
        MeshRenderer skinRenderer,lipRenderer;
        float attention,grin;
        public void Listen(Vector3 visitor,float dt)
        {
            var toward=Vector3.ProjectOnPlane(visitor-actor.position,Vector3.up);
            if(toward.sqrMagnitude>.01f && toward.sqrMagnitude<20)
                actor.rotation=Quaternion.RotateTowards(actor.rotation,Quaternion.LookRotation(toward),dt*128);
            var d=actor.InverseTransformPoint(visitor);
            attention=Lerp(attention,d.sqrMagnitude<85?Clamp(Atan2(d.x,d.z)*Rad2Deg,-29,29):0,1-Exp(-7*dt));
        }

        public void Smile(float smile,float say)
        {
            if(veyRig!=null){VeyExpression(smile,say);return;}
            expression.SetVector("_StoryPose",new Vector4(smile,say,0,MouthLine));
            skinRenderer.SetPropertyBlock(expression);
            expression.SetVector("_StoryPose",new Vector4(smile,say,1,MouthLine));
            lipRenderer.SetPropertyBlock(expression);
        }

        void Wind(float dt,float word)
        {
            float heading=actor.eulerAngles.y;
            wind=Lerp(wind,Clamp(DeltaAngle(previousBearing,heading)/Max(dt,.01f),-125,125),1-Exp(-6*dt));
            previousBearing=heading;
            float t=phase;
            float peek=Sin(t*1.46f);
            grin=Lerp(grin,.17f+.49f*talking+.15f*peek,1-Exp(-7*dt));
            float eagerness=talking*(.5f+.5f*word);
            head.localRotation=Quaternion.Euler(-3.2f+1.8f*peek-talking*3+eagerness*4,
                attention*(1-talking)+Sin(phase*.94f)*2,3.3f*peek+eagerness*3);
            body.localPosition=V(.014f*Sin(t*1.7f),.011f*peek+.013f*eagerness,.02f*eagerness);
            body.localRotation=Quaternion.Euler(1.3f*eagerness,.077f*attention,0);
            train.localRotation=Quaternion.Euler(1.9f+1.5f*Sin(t*1.63f),-.079f*wind,0);
            earL.localRotation=Quaternion.Euler(4*Sin(t*3),0,.075f*wind+word*2);
            earR.localRotation=Quaternion.Euler(6*Cos(t*3),0,.092f*wind+word*3);
            gesture.localRotation=Quaternion.Euler(-4-talking*(12+word*16),-talking*6,talking*4);
            mouth.localScale=Vector3.one;
            pupils.localPosition=V(.0007f*word+.000061f*attention,.00083f*peek+.00053f*talking,.00039f);
            eyes.localScale=Vector3.Scale(eyes.localScale,V(1,1-.115f*grin,1));
            Smile(grin,openness);
        }
    }
}
