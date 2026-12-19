using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        // Inlaid windows echo the thirteen petal points on the tower. A ring
        // of tracery peels back to reveal the older symbol in the chamber.
        static void Rose(BayMesh b,Vector3 p,float radius,Color color)
        {
            Vector3 outwards=Vector3.back;
            b.Pole(p,p+outwards*.12f,radius,radius,brass,40);
            b.Pole(p,p+outwards*.16f,radius*.92f,radius*.92f,ink,40);
            b.Pole(p,p+outwards*.19f,radius*.79f,radius*.79f,color,36);
            for(int i=0;i<13;i++)
            {
                var q=Quaternion.Euler(0,0,i*360f/13f);
                var center=p+outwards*.231f;
                var start=center+q*Up(radius*.28f);
                var outer=center+q*Up(radius*.88f);
                foreach(int s in signs)
                {
                    var bend=center+q*V(s*.126f*radius,radius*.643f,0);
                    b.Pole(start,bend,.018f*radius,.015f*radius,brass,5);
                    b.Pole(bend,outer,.015f*radius,.019f*radius,bone,5);
                }
                b.Box(outer,V(.06f,.06f,.04f)*radius,bone,q*Quaternion.Euler(0,0,45));
            }
            b.Pole(p+outwards*.21f,p+outwards*.26f,radius*.31f,radius*.29f,brass,18);
            b.Pole(p+outwards*.26f,p+outwards*.32f,radius*.22f,radius*.21f,ink,18);
            b.Oval(p+outwards*.31f,V(.137f*radius,.137f*radius,.061f),glow,10,5);
        }

        void Heritage(BayMesh b,BayMesh m)
        {
            var p=V(0,20.93f,-270.24f);
            b.Box(p+V(0,-2.35f,0),V(20.21f,.24f,.45f),sand);
            b.Box(p+V(0,-2.57f,0),V(20.66f,.18f,.73f),brass);
            m.Box(p+V(0,2.45f,0),V(19.1f,.21f,.42f),brass);
            Rose(m,p,2.27f,azur);
            foreach(int s in signs)
            {
                for(int i=0;i<3;i++)
                {
                    var sash=p+V(s*(3.39f+i*1.55f),-.44f,0);
                    float height=3.59f-.41f*i;
                    b.Box(sash,V(1.28f,height,.35f),brass);
                    b.Box(sash,V(1.08f,height-.227f,.38f),ink);
                    b.Box(sash,V(.12f,height-.153f,.45f),brass);
                    b.Box(sash,V(1.15f,.11f,.46f),brass);
                    m.Box(sash-V(0,0,.25f),V(.44f,.44f,.052f),jade,Quaternion.Euler(0,0,45));
                }
                // Front corner buttresses, silk heraldic streamers and gilded retainer.
                var corner=V(s*8.14f,14,-270.58f);
                b.Pole(corner-Up(.39f),corner+Up(9.86f),.69f,.43f,sand,8);
                b.Pole(corner+Up(9.63f),corner+Up(10.58f),.69f,.65f,brass,8);
                b.Pole(corner+Up(10.57f),corner+Up(14.11f),.81f,.032f,azur,8);
                m.Pole(corner+Up(9.16f),corner+Up(9.54f),.64f,.64f,bone,8);
                for(int k=0;k<5;k++)
                {
                    var v=corner+Up(.86f+1.59f*k);
                    m.Pole(v,v+Up(.165f),.716f,.716f,bone,8);
                }
                m.Box(corner+V(0,6.47f,-.79f),V(1.27f,5.23f,.08f),cabernet);
                m.Box(corner+V(0,6.41f,-.85f),V(.76f,.76f,.071f),brass,Quaternion.Euler(0,0,45));
            }
        }

        void Erasure(BayMesh m)
        {
            // A cut basalt panel filled with orbital arcs. Only the empty oval
            // cavities remain where portrait stones used to be.
            m.Box(V(0,5.1f,31.8f),V(18.87f,10.22f,.12f),dark);
            m.Box(V(0,5.07f,31.53f),V(5.48f,10.12f,.19f),ink);
            var center=V(0,3.36f,31.38f);
            Rose(m,center,2.32f,ink);
            for(int k=0;k<18;k++)
            {
                var mark=center+DialPoint(k*PI/9)*2.53f;
                m.Box(mark,V(.08f,.22f,.17f),glow,Quaternion.Euler(0,0,-k*20));
            }
            foreach(int s in signs)
            {
                m.Box(V(2.77f*s,5.11f,31.39f),V(.149f,10.24f,.19f),brass);
                m.Box(V(4.36f*s,.41f,31.41f),V(8.69f,.17f,.21f),cider);
                for(int k=0;k<6;k++)
                {
                    var c=V(s*(3.35f+k*1.019f),1.62f,31.47f);
                    m.Box(c,V(.98f,2.21f,.17f),jade*.66f);
                    m.Pole(c+V(0,-.97f,-.16f),c+V(0,.094f,-.16f),.43f,.21f,brass,7);
                    m.Oval(c+V(0,.45f,-.12f),V(.28f,.413f,.14f),dark,9,5,.082f);
                    for(int j=0;j<3;j++)
                        m.Box(c+V(.023f*j,.19f+.18f*j,-.28f),V(.55f,.047f,.049f),C(0x717a82),Quaternion.Euler(0,0,33+8*j));
                }
            }
        }

        void BedChart(BayMesh b,BayMesh m)
        {
            // The bedroom sketch records a true plan of the lake, fountain,
            // streets and thirteen-ray compass; it faces into the bedroom.
            var p=V(5,2.31f,9.53f);
            m.Box(p,V(4.43f,2.62f,.14f),oak);
            m.Box(p+V(0,0,.081f),V(4.31f,2.51f,.052f),brass);
            m.Box(p+V(0,0,.135f),V(4.17f,2.36f,.064f),bone);
            m.Box(p+V(0,0,.169f),V(3.96f,2.23f,.047f),C(0xc3b078));
            m.Oval(p+V(.96f,.11f,.2f),V(.49f,.621f,.013f),azur,17,8,.13f);
            int n=21;
            for(int j=0;j<n;j++)
            {
                Vector3 River(float i)=>p+V(i*.145f-1.46f,-.54f+Cos(i*.64f)*.056f,.208f);
                m.Pole(River(j),River(j+1),.028f,.028f,azur,5);
            }
            m.Box(p+V(-.294f,.01f,.248f),V(.046f,2.11f,.042f),bone);
            m.Box(p+V(.039f,.09f,.243f),V(.97f,.054f,.037f),bone);
            m.Box(p+V(-.294f,.09f,.276f),V(.159f,.159f,.053f),jade,Quaternion.Euler(0,0,45));
            m.Box(p+V(-.294f,.713f,.21f),V(.365f,.278f,.074f),ink);
            foreach(int s in signs)
            {
                for(int j=0;j<3;j++)
                {
                    var h=p+V(-.289f+s*.17f,-.337f+j*.144f,.213f);
                    m.Box(h,V(.16f,.109f,.049f),j==0 && s==1?cabernet:cider);
                }
                m.Box(p+V(-.294f+s*.219f,.718f,.212f),V(.114f,.39f,.055f),ink);
                Lantern(m,p+V(s*2.45f,.24f,.234f));
            }
            var compass=p+V(-1.39f,.487f,.23f);
            for(int j=0;j<13;j++)
            {
                var axis=DialPoint(j*2*PI/13);
                m.Pole(compass,compass+axis*(j%3==0?.436f:.239f),.023f,.013f,ink,5);
            }
            m.Pole(compass,compass+V(0,0,.087f),.096f,.075f,brass,11);
            var chest=V(6.83f,.43f,10.15f);
            b.Box(chest,V(1.61f,.81f,.88f),oak);
            m.Box(chest+Up(.36f),V(1.74f,.18f,.99f),cider);
            foreach(int s in signs)
                m.Box(chest+V(s*.593f,0,0),V(.087f,.96f,1.03f),brass);
            m.Box(chest+V(0,.21f,.504f),V(.211f,.31f,.063f),brass);
            var scroll=V(3.42f,.17f,9.97f);
            foreach(int s in signs)
            {
                var foot=scroll+V(.12f*s,0,.091f*s);
                m.Pole(foot-Up(.074f),foot+V(.143f*s,.89f,.06f),.11f,.12f,bone,8);
                m.Pole(foot+Up(.37f),foot+Up(.45f),.162f,.163f,cabernet,8);
            }
            b.Pole(scroll-Up(.154f),scroll+Up(.349f),.226f,.316f,jade,12);
            m.Pole(scroll+Up(.331f),scroll+Up(.395f),.33f,.339f,brass,12);
        }

        static void Quilt(BayMesh m,Vector3 bed)
        {
            // Each seam pulls down into the batting; the last rows fold over
            // the lip of the bed. The tassels hang from the actual hem.
            Vector3 Thread(int j,int i)
            {
                float across=(i-18)/18f;
                float puff=Sin((i+j)*PI/6)*Sin((i-j)*PI/6);
                float x=1.66f*across;
                float y=.94f+.042f*Abs(puff)-.026f*Cos(i*.707f)*Sin(j*.37f);
                float z=.521f-.118f*Min(j,15);
                if(j>15)
                {
                    float a=(Min(19,j)-15)*PI/8;
                    z-=.238f*Sin(a)+.019f*Cos(i*1.37f);
                    y-=.179f*(1-Cos(a))+.097f*Max(j-19,0);
                }
                y-=.132f*Pow(Abs(across),8);
                return bed+V(x,y,z);
            }
            for(int i=0;i<36;i++)
            {
                for(int j=0;j<23;j++)
                {
                    var a=Thread(j,i);var b=Thread(j,i+1);
                    var c=Thread(j+1,i+1);var d=Thread(j+1,i);
                    int motif=((i+j)/6+(i-j+24)/6)%2;
                    Color cloth=j==0||j==21?brass:j<2||j>19?ink:motif==0?azur:jade;
                    m.Face(a,b,c,d,cloth*(.927f+.071f*Cos(.41f*i+.83f*j)));
                }
                var tip=Thread(23,i);
                m.Pole(tip,tip-Up(.084f+.024f*Sin(i)),.013f,.016f,brass,5);
            }
            foreach(int s in signs)
            {
                m.Box(bed+V(.79f*s,1.274f,1.133f),V(1.45f,.44f,.071f),oak);
                m.Box(bed+V(.79f*s,1.274f,1.091f),V(1.27f,.31f,.039f),cider);
                for(int i=-2;i<=2;i++)
                    m.Box(bed+V(.79f*s+.195f*i,1.27f,1.057f),V(.106f,.106f,.035f),brass,Quaternion.Euler(0,0,45));
            }
        }

        static void BedPicture(BayMesh m)
        {
            var center=V(5,2.89f,19.49f);
            m.Box(center+V(0,0,.21f),V(3.28f,1.82f,.12f),oak);
            m.Box(center+V(0,0,.145f),V(3.15f,1.7f,.04f),brass);
            // A woodcut of the bridge under the same moon as the opening.
            for(int k=0;k<14;k++)
                m.Box(center+V(0,.722f-.111f*k,.081f),V(2.981f,.113f,.021f),
                   Color.Lerp(ink,C(0xee8f58),k/10f));
            m.Oval(center+V(.78f,.293f,.028f),V(.257f,.257f,.026f),glow,26,11);
            for(int n=0;n<2;n++)
            for(int i=0;i<47;i++)
            {
                Vector3 Ridge(int k)
                {
                    float x=k*.063f-1.48f;
                    float y=.13f*Sin(x*5+1.15f*n)+.154f*Cos(x*3.19f+n)+.027f*Sin(k*1.51f)-.16f*n;
                    return center+V(x,y,-.021f*n);
                }
                var a=Ridge(i);var b=Ridge(i+1);
                m.Face(a,b,V(b.x,center.y-.562f,b.z),V(a.x,center.y-.562f,a.z),n==0?azur:ink);
            }
            m.Box(center+V(0,-.62f,-.033f),V(2.974f,.31f,.011f),jade);
            for(int k=0;k<12;k++)
                m.Box(center+V(.767f+.049f*Sin(k),-.495f-.022f*k,-.05f),V(.11f+.094f*Cos(k*2),.012f,.009f),glow);
            for(int i=-1;i<=1;i++)
            {
                var basePoint=center+V(.94f*i,-.565f,-.076f);
                for(int k=0;k<16;k++)
                {
                    float theta=((k+.5f)/16-.5f)*PI;
                    var at=basePoint+DialPoint(theta)*.46f;
                    m.Box(at,V(.104f,.102f,.031f),sand,Quaternion.Euler(0,0,-Rad2Deg*theta));
                }
                m.Box(basePoint+Up(.512f),V(.943f,.056f,.032f),bone);
                foreach(int j in signs)
                {
                    m.Box(basePoint+V(.472f*j,.249f,0),V(.081f,.568f,.026f),sand);
                    m.Box(basePoint+V(.472f*j,.606f,0),V(.041f,.18f,.026f),bone);
                }
            }
        }
    }
}
