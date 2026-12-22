using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    sealed partial class Figure
    {
        Transform flutter;
        // Rotation about a waist, not the floor. Separate timing for emphasis
        // and inhalation keeps a sustained line from becoming a looped wave.
        void StoryMotion(float dt,float word)
        {
            float breath=Sin(phase*(elder?1.42f:1.82f));
            float accent=SmoothStep(0,1,Clamp01(.11f+.96f*Sin(phase*1.78f)))*talking;
            float settle=(1-talking)*Sin(phase*.79f);
            if(royal)
            {
                var anchor=Vector3.up*1.03f;
                body.localRotation*=Quaternion.Euler(1.8f*accent,-3*accent,1.3f*settle);
                body.localPosition+=anchor-body.localRotation*anchor;
                gesture.localRotation*=Quaternion.Euler(-12*accent,6*accent,5*accent);
                return;
            }
            var waist=Vector3.up*1.044f;
            float inclination=elder?-1.1f:id==7?3:id==6?-1:id==3?-2:1;
            body.localRotation=Quaternion.Euler(inclination+.56f*breath+2.2f*accent,
                (id==7?-3:1)+1.7f*settle+(id%2==1?4:-4)*accent,1.35f*settle);
            body.localPosition+=waist-body.localRotation*waist+V(.011f*settle,.003f*breath,0);
            gesture.localRotation*=id switch
            {
                2=>Quaternion.Euler(-9*accent,-13*word*talking,8*accent),
                3=>Quaternion.Euler(5*settle-8*accent,2*breath,6+5*breath),
                4=>Quaternion.Euler(-7*accent,7*accent,3*settle),
                5=>Quaternion.Euler(-6+3*breath,-11*accent,4+5*accent),
                6=>Quaternion.Euler(-11*accent,8*accent,5*accent),
                7=>Quaternion.Euler(3-8*accent,-5*accent,5*accent),
                _=>Quaternion.Euler(-3*breath,-9*accent,8*accent)
            };
            if(flutter)flutter.localRotation=Quaternion.Euler(3*breath,1.4f*word,2*settle);
        }

        // Taper the throat into the jaw and soften the contact shadow
        // beneath the chin. The tendon travels up and back behind each ear.
        void Throat(BayMesh m)
        {
            bool sturdy=elder||(!Villager&&id==6)||(Villager&&role==7);
            float radius=student?.039f:sturdy?.0465f:.041f;
            const int n=32,rows=14;
            Vector3 At(float a,float h)
            {
                float rise=Clamp01(h);
                float angle=Cos(a);
                float flare=Pow(1-rise,4);
                float root=SmoothStep(0,1,InverseLerp(.64f,.99f,rise));
                float ridge=1.9f*(angle-.96f+.95f*h);
                float cord=.0026f*Exp(-ridge*ridge*12)*Sin(PI*rise);
                float w=radius+flare*.042f+root*.008f+cord;
                float depth=radius+.0018f+flare*.029f+.005f*root+cord;
                return V(Sin(a)*w,1.473f+.175f*h,angle*depth+.004f*h);
            }
            for(int j=0;j<=rows;j++)
            for(int i=0;i<=n;i++)
            {
                float a=i*2*PI/n,h=j/(float)rows;
                var normal=Vector3.Cross(At(a+.01f,h)-At(a-.01f,h),At(a,h+.01f)-At(a,h-.01f)).normalized;
                float ao=1-.205f*SmoothStep(0,1,InverseLerp(.46f,.756f,h))-.095f*Pow(1-h,3);
                int k=m.Point(At(a,h),normal,skin*ao,.3f);
                if(i>0 && j>0)m.Quad(k-n-2,k-n-1,k,k-1);
            }
        }

        // Loose sleeves drape below the arm. The turnback follows a
        // teardrop opening into an inner lining instead of capping the cuff.
        void CuffFall(BayMesh m,Vector3 elbow,Vector3 wrist,Color fabric,Color trim,int side)
        {
            var axis=(wrist-elbow).normalized;
            var down=Vector3.ProjectOnPlane(Vector3.down,axis).normalized;
            var across=Vector3.Cross(axis,down);
            Vector3 At(float t,float a,bool inside)
            {
                float fold=Sin(5*a+.7f*t)+.52f*Cos(8*a-t);
                float drop=SmoothStep(0,1,InverseLerp(.09f,.94f,t));
                float gravity=.054f*drop*(elder?1:1.52f);
                float width=.092f-.013f*t+fold*.005f*t-(inside?.007f:0);
                float depth=.092f+gravity*.68f+fold*.008f*t-(inside?.008f:0);
                float high=Cos(a);
                return Vector3.LerpUnclamped(elbow,wrist,t)+down*(gravity+high*depth)+across*Sin(a)*width+
                    axis*(.009f*Sin(3*a)*drop+.024f*high*drop);
            }
            const int n=32;
            for(int j=0;j<=13;j++)
            {
                float t=j switch{0=>0,1=>.16f,2=>.34f,3=>.51f,4=>.69f,5=>.78f,6=>.8f,7=>.914f,
                    8=>.938f,9 or 10=>1,11=>.845f,12=>.63f,_=>.18f};
                Color material=j switch{<5=>fabric,5 or 8=>gold,6 or 7 or 9=>trim,10=>Color.Lerp(trim,pearl,.23f),
                    11=>trim*.73f,_=>Color.Lerp(trim,ink,.85f)};
                for(int i=0;i<=n;i++)
                {
                    float a=i*2*PI/n;
                    var p=At(t,a,j>=10);
                    var normal=Vector3.Cross(At(t,a+.01f,j>=10)-At(t,a-.01f,j>=10),
                        At(t+.01f,a,j>=10)-At(t-.01f,a,j>=10)).normalized;
                    if(j>=10)normal=-normal;
                    if(j==9||j==10)normal=(normal+axis).normalized;
                    int k=m.Point(p,normal,material);
                    if(i>0&&j>0)m.Quad(k-n-2,k-n-1,k,k-1);
                }
            }
            m.Pole(elbow,wrist-axis*.027f,.061f,.042f,Color.Lerp(fabric,trim,.44f),16);
            m.Pole(wrist-axis*.031f,wrist+axis*.004f,.042f,.034f,pearl,16);
        }

        // High points on a set-in sleeve run from the shoulder toward the
        // elbow. Compression ridges bunch on the inside of each bent elbow.
        static void SewSleeve(BayMesh m,Vector3 from,Vector3 to,float start,float end,Color fabric,int side,bool lower)
        {
            var axis=(to-from).normalized;
            var right=Vector3.ProjectOnPlane(Vector3.right,axis).normalized;
            var front=Vector3.Cross(axis,right).normalized;
            Vector3 At(float u,float a)
            {
                float s=Sin(PI*u);
                float ridge=Sin(5*a+side*1.3f*u);
                float bend=lower?1-u:u;
                float rumple=Sin(36*u+2.6f*Sin(a+.54f)+side)*bend*bend;
                float width=Lerp(start,end,u)+s*(.003f+.0025f*ridge+.011f*rumple);
                var curve=right*side*(lower?.006f:.011f)-front*(lower?-.003f:.014f);
                return Vector3.LerpUnclamped(from,to,u)+s*curve+(right*Sin(a)+front*Cos(a))*width;
            }
            const int n=16,h=15;
            for(int j=0;j<=h;j++)
            for(int i=0;i<=n;i++)
            {
                float u=j/(float)h,a=i*2*PI/n;
                var normal=Vector3.Cross(At(u+.004f,a)-At(u-.004f,a),At(u,a+.01f)-At(u,a-.01f)).normalized;
                var tint=fabric*(.984f+.029f*Cos(5*a+side*1.3f*u)+.018f*Sin(36*u+2.6f*Sin(a)));
                int k=m.Point(At(u,a),normal,tint);
                if(i>0 && j>0)m.Quad(k-1,k,k-n-1,k-n-2);
            }
        }

        // Palms are in forearm coordinates. Rounded finger pads, flexion at
        // both joints, and a separate nail on the dorsal surface. The centre
        // is the same point used by the loaves, shutter and basket IK.
        void HandModel(BayMesh m,Vector3 palm,Vector3 along,int side)
        {
            var dorsal=Vector3.ProjectOnPlane(Vector3.right,along).normalized;
            var across=Vector3.Cross(along,dorsal);
            dorsal*=side;
            var flush=Color.Lerp(skin,Color.Lerp(skin,port,.34f),.32f);
            var nail=Color.Lerp(skin,pearl,.38f);
            const int n=12;
            for(int j=0;j<=6;j++)
            {
                float height=j switch{0=>-.057f,1=>-.032f,2=>-.004f,3=>.022f,4=>.034f,5=>.042f,_=>.046f};
                float breadth=j switch{0=>.031f,1=>.034f,2=>.038f,3=>.04f,4=>.036f,5=>.028f,_=>.001f};
                float thick=j switch{0=>.026f,1=>.024f,2=>.022f,3=>.021f,4=>.017f,5=>.008f,_=>.001f};
                for(int i=0;i<=n;i++)
                {
                    float a=i*2*PI/n;
                    var p=palm+along*height+dorsal*(thick*Cos(a))+across*(breadth*Sin(a));
                    var normal=(dorsal*Cos(a)+across*(.58f*Sin(a))+along*Max(j-3,0)*.55f).normalized;
                    int k=m.Point(p,normal,Color.Lerp(skin,flush,j/6f),.3f);
                    if(i>0&&j>0)m.Quad(k-n-2,k-n-1,k,k-1);
                }
            }
            void Digit(Vector3 root,Vector3 middle,Vector3 tip,float r,Vector3 outer)
            {
                var e=(tip-middle).normalized;
                var outwards=Vector3.ProjectOnPlane(outer,e).normalized;
                var lateral=Vector3.Cross(e,outwards);
                var join=Vector3.Lerp(middle,tip,.48f)+outwards*.0028f;
                m.Pole(root,middle,r,r*.92f,skin,7,flush);
                m.Pole(middle,join,r*.92f,r*.84f,flush,7);
                m.Pole(join,tip,r*.84f,r*.75f,flush,7);
                m.Oval(middle,Vector3.one*r*.938f,flush,7,4,0,.3f);
                m.Oval(tip,Vector3.one*r*.77f,flush,7,4,0,.3f);
                var centre=tip-e*.003f+outwards*r*.8f;
                for(int i=0;i<=8;i++)
                {
                    float a=i*PI*.25f;
                    int k=m.Point(centre+lateral*(Cos(a)*r*.525f)+e*(Sin(a)*r*.637f),
                        (outwards+lateral*Cos(a)*.49f).normalized,nail,.32f);
                    if(i>1)m.Tri(k-i,k-1,k);
                }
            }
            for(int i=0;i<4;i++)
            {
                float width=.027f-i*.018f;
                float len=i switch{0=>.067f,1=>.072f,2=>.068f,_=>.055f};
                var p=palm+along*(.032f-.002f*Abs(1-i))+across*width;
                var bend=p+along*(len*.46f)+across*(width*.069f)-dorsal*(.004f+.0018f*i);
                var tip=bend+along*(len*.346f)-dorsal*(.022f+.002f*i);
                Digit(p,bend,tip,.0097f-i*.00047f,dorsal);
            }
            var baseThumb=palm+across*.026f-dorsal*.009f-along*.022f;
            var turn=baseThumb+across*.016f-dorsal*.019f+along*.024f;
            Digit(baseThumb,turn,turn+along*.032f-dorsal*.006f,.0137f,across);
        }

        // A tailored torso has its own section at the dart, ribs, underarm
        // and shoulder. Shallow bias folds radiate from the high waist.
        void CutCoat(BayMesh m,Color dye,float width,float waist)
        {
            bool broad=!Villager && id==6;
            float belly=broad?.039f:elder?.019f:student?.007f:Villager && role is 1 or 7?.016f:0;
            float taper=student?.01f:Villager && role is 2 or 3?.008f:0;
            float join=width-.023f;
            var sections=new[]{
                Level(.818f,.194f-taper,.144f),Level(.84f,.198f-taper,.149f),
                Level(.91f,.201f-taper,.15f),Level(.955f,.193f-taper,.14f,.006f),
                Level(1.028f,waist+.016f,.114f+belly*.58f,.006f),
                Level(1.082f,waist+.005f,.117f+belly*.62f,.007f),
                Level(1.119f,waist+.012f,.123f+belly*.8f,.007f),
                Level(1.155f,waist+.011f,.121f+belly*.87f,.006f),
                Level(1.221f,waist+.024f,.128f+belly*.54f,.009f),
                Level(1.305f,width-.019f,.145f,.009f),
                Level(1.366f,width-.011f,.137f,.004f),
                Level(1.402f,join+.035f,.121f),
                Level(1.449f,join+.029f,.104f),
                Level(1.478f,width-.044f,.092f),
                Level(1.502f,.102f,.079f),Level(1.513f,.047f,.048f)};
            Vector3 At(int j,float a)
            {
                var h=sections[Clamp(j,0,sections.Length-1)];
                float lower=Clamp01((1.26f-h.x)*5);
                if(!Villager && suit && j<4)
                {
                    h.y+=.022f;
                    h.z+=.027f;
                    h.x+=.048f*lower*Clamp01(Cos(a)*4-3)*Clamp01((.972f-h.x)*9);
                }
                float rumple=(.002f+.002f*lower)*Sin(9*a+2*h.x)+.002f*Sin(6*a-5*h.x)
                    +.005f*Sin(40*h.x+4*Cos(a))*Clamp01(1-Abs(1.086f-h.x)*6);
                return V((h.y+rumple)*Sin(a),h.x+lower*.005f*Cos(3*a+h.x),(h.z+rumple)*Cos(a)+h.w);
            }
            const int n=36;
            for(int j=0;j<sections.Length;j++)
            for(int i=0;i<=n;i++)
            {
                float a=i*PI*2/n;
                var normal=Vector3.Cross(At(j,a+.015f)-At(j,a-.015f),At(j+1,a)-At(j-1,a)).normalized;
                float grade=j==0?.76f:j==5?.79f:1;
                var hue=dye*(grade*(.984f+.033f*Sin(a*9+sections[j].x)-.07f*Abs(Sin(a))));
                int k=m.Point(At(j,a),normal,hue);
                if(i>0&&j>0)m.Quad(k-n-2,k-n-1,k,k-1);
            }
            foreach(int s in both)
            {
                float a=s*1.92f;
                var offset=Ring(a)*.001f;
                for(int j=1;j<=10;j++)
                    m.Pole(At(j-1,a)+offset,At(j,a)+offset,.0019f,.0019f,dye*.83f,5);
            }
        }

        // A distinguishing trade, carried on the body as well as the face.
        void FieldDress(BayMesh m,BayMesh lower,Color dye,Color facing)
        {
            var bronze=C(0xa86b43);var linen=C(0xeadaaf);var hide=C(0x70382d);
            if(id==2)
            {
                // Tavi – mantlet of overlapping mushroom gills. A knotted
                // vent whistle with a short rank of stopped wooden pipes.
                for(int j=0;j<15;j++)
                {
                    float a=j*2*PI/15;
                    var d=Ring(a);
                    var color=j%2==0?C(0x215d55):C(0x27645f);
                    Strand(m,color,.072f,.002f,d*.065f+V(0,1.484f,0),d*.124f+V(0,1.529f,0),
                        d*.24f+V(0,1.419f,0),d*.227f+V(0,1.352f+.019f*Cos(4*a),0),9,.4f);
                    Jewel(m,d*.225f+V(0,1.374f+.019f*Cos(4*a),0),V(.007f,.011f,.006f),jade);
                }
                foreach(int s in both)
                    Strand(m,hide,.004f,.003f,V(.13f*s,1.43f,.068f),V(.137f*s,1.344f,.141f),
                        V(.081f*s,1.311f,.196f),V(.044f*s,1.241f,.184f));
                for(int k=0;k<5;k++)
                {
                    var stem=V(-.055f+.024f*k,1.126f+.015f*k,.162f);
                    m.Pole(stem,V(stem.x,1.282f,.183f),.009f,.01f,k%2==0?bronze:linen,9);
                }
                Strand(m,gold,.005f,.003f,V(-.09f,1.263f,.161f),V(-.062f,1.248f,.196f),
                    V(.055f,1.252f,.202f),V(.075f,1.263f,.16f));
            }
            if(id==3)
            {
                // Iru – a forked crest at the shoulder with pearl fasteners,
                // mirrored by the lateral fins along the muscular tail.
                foreach(int s in both)
                {
                    for(int j=0;j<6;j++)
                    {
                        float t=j/5f;
                        var seam=V(s*(.051f+.113f*t),1.416f,.137f-.046f*t);
                        var tip=seam+V(s*(.057f+.083f*t),.136f-.189f*t,-.136f);
                        Strand(m,Color.Lerp(lake,deep,t),.036f,.001f,seam,seam+Vector3.up*.067f,
                            tip+Vector3.up*.021f,tip,10,.38f);
                        Jewel(m,seam+Vector3.forward*.012f,Vector3.one*.0095f,moon);
                        var root=V(s*.09f,.518f+.062f*t,-.071f);
                        Strand(lower,Color.Lerp(blue,lake,t),.033f,.001f,root,root+V(s*.087f,-.021f,-.038f),
                            root+V(s*.11f,-.077f,-.168f),root+V(s*.155f,-.122f,-.263f+.14f*t),11,.42f);
                    }
                }
                for(int k=0;k<17;k++)
                {
                    Vector3 StrandPoint(int j)
                    {
                        float a=(j-8)*.14f;
                        return V(.184f*Sin(a),1.342f-.146f*Cos(a),.164f*Cos(a));
                    }
                    var point=StrandPoint(k);
                    Jewel(m,point,Vector3.one*.013f,moon);
                    if(k>0)m.Pole(StrandPoint(k-1),point,.0037f,.0037f,gold,6);
                }
                foreach(int s in both)
                    Strand(m,gold,.004f,.004f,V(s*.164f,1.277f,.072f),V(s*.197f,1.351f,.014f),
                        V(s*.205f,1.442f,.047f),V(s*.117f,1.459f,.04f));
            }
            if(id==4)
            {
                // Sayo – double-wrapped obi with folded side wings, a small
                // cast bell on one cord and a spray of fallen petals.
                Loft(m,C(0xc98541),0,36,.014f,Level(.957f,.202f,.159f),Level(.974f,.206f,.161f),
                    Level(1.064f,.197f,.153f),Level(1.102f,.195f,.149f));
                Loft(m,hide,0,36,.014f,Level(1.017f,.203f,.161f),Level(1.042f,.202f,.16f));
                foreach(int s in both)
                    Strand(m,port,.081f,.041f,V(0,1.013f,-.149f),V(.229f*s,1.237f,-.159f),
                        V(.29f*s,1.026f,-.275f),V(.033f*s,.986f,-.203f),14,.65f);
                m.Oval(V(-.051f,1.036f,.163f),V(.031f,.031f,.022f),bronze);
                for(int k=0;k<5;k++)
                {
                    float a=k*2*PI/5;
                    m.Oval(V(-.051f+.019f*Sin(a),1.036f+.019f*Cos(a),.184f),V(.01f,.01f,.004f),pearl);
                }
            }
            if(id==5)
            {
                // Jian's cloud collar, jade cord and free-hanging twin stole.
                var silk=C(0x417b77);
                Loft(m,silk,0,36,.015f,Level(1.442f,.145f,.131f),Level(1.488f,.12f,.094f),Level(1.547f,.073f,.071f));
                Loft(m,Color.Lerp(silk,ink,.48f),0,36,.01f,Level(1.517f,.097f,.088f),
                    Level(1.548f,.074f,.072f),Level(1.542f,.04f,.043f));
                for(int j=0;j<23;j++)
                {
                    float a=j/22f*2.82f-1.41f;
                    var p=V(.204f*Sin(a),1.448f-.245f*Cos(a),.194f*Cos(a));
                    m.Oval(p,Vector3.one*(j==11?.019f:.0131f),j%4==3?gold:C(0x536451),9,6);
                }
                var tails=new BayMesh();
                foreach(int s in both)
                {
                    Vector3 Border(float t,float u)=>V(s*(.026f+.041f*u+.023f*Sin(t*4)),-(.547f+.124f*s)*t,
                        .119f*t+.023f*Sin(t*4)+.011f*Sin(u*PI));
                    for(int j=1;j<=17;j++)
                    for(int i=1;i<=5;i++)
                    {
                        float u=i*.2f,t=j/17f,q=(j-1)/17f;
                        var col=i==5||j==16?gold:j==17?facing:silk;
                        tails.Face(Border(q,u-.2f),Border(t,u-.2f),Border(t,u),Border(q,u),col);
                    }
                    var toe=Border(1,.5f);
                    Jewel(tails,toe,V(.012f,.033f,.012f),jade);
                }
                flutter=tails.Finish("Tied cloud silk",actor,finish);
                flutter.localPosition=V(0,1.025f,.148f);
            }
            if(id==6)
            {
                // Kos carries nested weights and a roll
                // of trade receipts sewn into the side of the sash.
                var leather=C(0x4e2a2a);
                Loft(m,leather,0,36,.008f,Level(.948f,.207f,.161f),Level(1.032f,.196f,.157f),
                    Level(1.074f,.189f,.149f));
                for(int j=0;j<4;j++)
                {
                    var p=V(.011f+j*.041f,.971f,.163f-.007f*j*j);
                    m.Pole(p,p+Vector3.up*.093f,.018f,.019f,bronze,9,gold);
                    m.Pole(p+V(0,.093f,0),p+V(0,.103f,0),.012f,.012f,gold,9);
                    m.Oval(p+V(0,.046f,0),V(.026f,.022f,.022f),hide,10,5);
                }
                m.Pole(V(-.201f,.829f,.22f),V(-.161f,1.082f,.217f),.023f,.024f,linen,12);
                m.Pole(V(-.178f,.924f,.22f),V(-.174f,.946f,.22f),.026f,.026f,rust,12);
            }
            if(id==7)
            {
                // Sen's contrasting storm placket, shoulder tabs and clipped
                // insulated tester. The red and black leads tuck into a loop.
                var tape=C(0xf2a643);var trim=C(0x264454);
                foreach(int s in both)
                {
                    var q=Quaternion.Euler(0,0,-11*s);
                    m.Box(V(.147f*s,1.489f,.007f),V(.114f,.018f,.113f),trim,q);
                    m.Box(V(.172f*s,1.49f,.007f),V(.015f,.017f,.116f),tape,q);
                    m.Oval(V(.117f*s,1.504f,.007f),V(.01f,.006f,.01f),gold,8,4);
                }
                m.Box(V(.095f,1.256f,.165f),V(.099f,.138f,.042f),trim,Quaternion.Euler(0,0,-5));
                m.Box(V(.095f,1.284f,.188f),V(.071f,.042f,.01f),C(0x78b5a9));
                m.Pole(V(.095f,1.235f,.181f),V(.095f,1.235f,.2f),.023f,.021f,tape,14);
                foreach(int s in both)
                {
                    var p=V(.095f+s*.031f,1.19f,.181f);
                    Strand(m,s==1?rust:ink,.005f,.005f,p,p+V(.057f,-.175f,.023f),
                        V(.185f,1.206f,.152f),V(.138f,1.347f,.121f),15);
                }
            }
            if(id==9)
            {
                // Asha's travel collar and cross-body folio pick up the
                // explorer's warm scarf and the small clasp left at home.
                var teal=C(0x236568);
                Loft(m,linen,0,36,.014f,Level(1.384f,.115f,.142f),Level(1.413f,.143f,.153f),
                    Level(1.438f,.139f,.142f),Level(1.461f,.151f,.146f),Level(1.486f,.14f,.137f),
                    Level(1.498f,.119f,.12f),Level(1.526f,.116f,.117f),Level(1.546f,.08f,.082f),
                    Level(1.548f,.059f,.055f),Level(1.541f,.04f,.04f));
                Loft(m,Color.Lerp(linen,rust,.14f),0,36,.014f,Level(1.507f,.121f,.122f),Level(1.514f,.12f,.121f));
                Strand(m,linen,.039f,.018f,V(-.132f,1.454f,.019f),V(-.106f,1.351f,.229f),
                    V(-.055f,1.237f,.196f),V(-.109f,1.184f,.159f),16,.53f);
                for(int k=0;k<4;k++)
                    m.Oval(V(0,1.118f+.068f*k,.14f+.016f*Sin(k*.65f)),Vector3.one*.009f,gold,8,5);
                Strand(m,hide,.029f,.025f,V(-.153f,1.468f,.002f),V(-.104f,1.384f,.232f),V(.114f,1.059f,.226f),
                    V(.18f,.939f,.086f),15,.52f);
                var pocket=V(.156f,.898f,.148f);
                m.Box(pocket,V(.217f,.165f,.073f),teal,Quaternion.Euler(0,-13,0));
                m.Box(pocket+V(-.012f,.058f,.037f),V(.206f,.075f,.02f),hide,Quaternion.Euler(0,-13,0));
                Jewel(m,pocket+V(-.016f,.027f,.064f),V(.018f,.03f,.01f),gold);
            }
        }
    }
}
