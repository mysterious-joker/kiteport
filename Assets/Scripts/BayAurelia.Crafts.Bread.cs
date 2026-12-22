using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        // The delivery loaf and the remains at Lin's are cut from the same
        // section. Along its length an off-centre split lifts a darker ear.
        internal static void SplitCrust(BayMesh m,Vector3 p,float length=.42f,bool sliced=false)
        {
            var prev=m.surface;
            m.surface=FinishID.Bread;
            var crumb=C(0xffdb91);var baked=C(0xbb5422);
            const int steps=22;
            Vector3 Skin(float t,int i)
            {
                float a=(i-11)*2*PI/steps;
                float width=Pow(Max(.0008f,Sin(t*PI)),.36f);
                float curve=.031f*Sin(8*t-.24f)+.027f*t;
                float rise=.174f*Cos(a)+.173f;
                float channel=Exp(-Pow((t-.5f)*2.4f,4));
                float split=channel*(i==11?-.044f:i==12?.038f:i==10?.008f:0);
                return V(t-.5f,(.015f+rise+split)*width,.247f*Sin(a)*width+curve)*length;
            }
            void Part(float start,float end,int rows,Vector3 origin,Quaternion roll,bool cutStart,bool cutEnd)
            {
                Vector3 Pt(float t,int i)=>origin+roll*Skin(t,i);
                for(int j=0;j<=rows;j++)
                for(int i=0;i<=steps;i++)
                {
                    float t=Lerp(start,end,(float)j/rows);
                    var point=Pt(t,i);
                    var along=(Pt(Min(t+.004f,1),i)-Pt(Max(t-.004f,0),i)).normalized;
                    var across=Pt(t,(i+1)%steps)-Pt(t,(i+steps-1)%steps);
                    float brown=i==11 && t>.095f && t<.912f?.85f:i==12?.02f:.13f+.075f*Sin(j*237+i*39);
                    var tint=Color.Lerp(baked,crumb,brown)*(.83f+Sin(PI*i/steps)*.26f);
                    int k=m.Point(point,Vector3.Cross(across,along).normalized,tint,
                        new Vector2(t*length,i*.028f),along);
                    if(i>0 && j>0)m.Quad(k-steps-2,k-steps-1,k,k-1);
                }
                void Cut(float t,int sign)
                {
                    var n=roll*Vector3.right*sign;
                    var centre=.5f*(Pt(t,0)+Pt(t,11));
                    int originK=m.Point(centre,n,crumb);
                    for(int i=0;i<=steps;i++)
                    {
                        var edge=Pt(t,i);
                        int j=m.Point(Vector3.Lerp(centre,edge,.9f),n,crumb*.96f);
                        m.Point(edge,n,baked);
                        if(i==0)continue;
                        if(sign>0){m.Tri(originK,j-2,j);m.Quad(j-2,j-1,j+1,j);}
                        else {m.Tri(originK,j,j-2);m.Quad(j,j+1,j-1,j-2);}
                    }
                    for(int i=0;i<11;i++)
                    {
                        var hole=Vector3.Lerp(centre,Pt(t,i*7%steps),.21f+.55f*Abs(Sin(7.3f*i)));
                        m.Oval(hole,V(.002f,.005f,.004f),C(0xc88644),5,3);
                    }
                }
                if(cutStart)Cut(start,-1);
                if(cutEnd)Cut(end,1);
            }
            Part(0,sliced?.69f:1,16,p,Quaternion.identity,false,sliced);
            if(sliced)for(int i=0;i<3;i++)
                Part(.69f+.094f*i,.784f+.094f*i,3,p+V(.013f*i+.012f,.005f,-.022f*i),Yaw(i*3),true,true);
            // The blade dragged the pale crumb up against the darker lip.
            // Follow the loaf's section rather than drawing on a flat plane.
            for(int i=0;i<3;i++)
            {
                const int j=7;
                float centre=sliced?.168f+.191f*i:.231f+i*.218f;

                Vector3 Cut(int k,float x)
                {
                    float t=centre+.035f*k;
                    float weight=1-Abs(k-1)*.433f;
                    var normal=V(0,.683f+.126f*k,-.772f+.2f*k).normalized;
                    return p+Skin(t+x*.026f*weight,j+k)+normal*(.01f+(x>0?.034f:.019f)*weight)*length;
                }
                for(int k=-1;k<=2;k++)
                {
                    m.Face(Cut(k,-1),Cut(k+1,-1),Cut(k+1,1),Cut(k,1),crumb*(1+.062f*k));
                    m.Face(Cut(k,1),Cut(k+1,1),Cut(k+1,1.38f)-Up(.012f*length),Cut(k,1.38f)-Up(.012f*length),baked*.79f);
                }
            }
            for(int i=0;i<55;i++)
            {
                float t=.08f+.81f*Repeat(.63f*i,.98f);
                if(sliced && t>.68f)continue;
                int j=(i%3!=0?6:13)+i%4;
                float r=.009f*length*(.8f+Abs(Sin(i*81)));
                m.Oval(p+Skin(t,j),V(.81f*r,.55f*r,r),i%3==0?baked*.75f:crumb*.95f,5,3);
            }
            m.surface=prev;
        }

        static void HearthBread(BayMesh m,Vector3 p,float size,int seed)
        {
            m.surface=FinishID.Bread;
            var wheat=Color.Lerp(C(0xb95b27),C(0xd7893e),.5f+.5f*Sin(81*seed));
            var q=Yaw(seed*57);
            Spin(m,p,q,wheat,13,(size*.72f,0),(size*.96f,size*.16f),(size,size*.32f),
                (size*.93f,size*.55f),(size*.61f,size*.76f),(size*.05f,size*.82f));
            for(int i=-1;i<=1;i++)
            {
                var baseC=p+q*V(i*.35f*size,.8f*size,-.026f);
                Bend(m,q*Vector3.right,C(0xf1ca84),size*.054f,5,4,t=>
                    baseC+q*V(.18f*size*(t-.5f),-size*(.045f*i*i+.33f*(t-.5f)*(t-.5f)),.85f*size*(t-.5f)));
            }
            m.surface=FinishID.Auto;
        }

        static void Hamper(BayMesh m,Vector3 basket,float size)
        {
            m.surface=FinishID.Linen;
            var q=Quaternion.identity;
            for(int k=0;k<8;k++)
                Bead(m,basket+Up(size*(.038f+.078f*k)),q,size*(.782f+.026f*k),.043f*size,
                    k%2==0?C(0xb67741):C(0xdbab6d),22);
            Bead(m,basket+Up(size*.624f),q,size*.981f,.053f*size,C(0xb8783d),24);
            for(int j=0;j<24;j++)
            {
                var d=Ring(2*PI*j/24);
                m.Pole(basket+d*size*.803f,basket+d*size*1.01f+Up(size*.625f),size*.033f,size*.032f,
                    j%2==0?C(0xcf9353):C(0xba7545),5);
            }
            m.Pole(basket,basket+Up(size*.14f),size*.81f,size*.8f,C(0x7b4e2c),16);
            Bend(m,Vector3.forward,C(0xd59e5d),size*.046f,18,6,
                t=>basket+V(Cos(PI*t),.6f+.97f*Sin(PI*t),0)*size);
            m.surface=FinishID.Auto;
        }

        void Bakehouse(Transform f,BayMesh m,BayMesh fine,Vector3 counter,float d)
        {
            var q=Quaternion.identity;
            var fireBrick=C(0xbd6644);
            var back=V(-.39f,0,d-1.79f);
            Block(f,back+V(0,2,.59f),V(3.83f,4,2.39f));
            m.surface=FinishID.Stone;
            Board(m,back+V(0,.42f,.76f),q,3.52f,.84f,1.58f,.05f,C(0x68473a));
            Board(m,back+V(0,.892f,.52f),q,3.91f,.17f,2.18f,.037f,C(0xae9380));
            m.Box(back+V(0,1.67f,1.2f),V(3.61f,1.41f,.73f),C(0x332220));
            m.Box(back+V(0,1.7f,.678f),V(2.48f,1.49f,.55f),C(0x231918));
            m.Box(back+V(0,1,.22f),V(2.37f,.057f,1.23f),C(0x4f3528));
            foreach(int s in signs)
            {
                for(int j=0;j<6;j++)
                    m.Box(back+V(1.434f*s,1.069f+j*.185f,.347f),V(.789f,.178f,.792f),fireBrick*(j%3==1?.94f:.78f));
                m.Box(back+V(s*1.55f,2.26f,.53f),V(.542f,1.3f,1.11f),fireBrick*.82f);
                m.Box(back+V(s*1.12f,1.22f,.13f),V(.41f,.48f,.77f),C(0x5c3226));
            }
            // The lintel carries the stack. Leave the opening clear under
            // the arch and pack the spandrels with reclaimed brick.
            m.Box(back+V(0,2.592f,.416f),V(3.324f,.394f,.784f),fireBrick*.79f);
            foreach(int side in signs)
                for(int j=0;j<5;j++)
                {
                    float y=1.915f+.157f*j;
                    float span=1.024f*Sqrt(Max(0,1-Pow((y-1.524f)/.925f,2)));
                    float w=1.523f-span;
                    m.Box(back+V((span+w*.5f)*side,y,.316f),V(w,.151f,.702f),fireBrick*(.79f+.051f*Sin(j*18)));
                }
            // Wedge-shaped firebricks. Intrados darkens at the crown.
            Vector3 Arch(float a,float scale,float z)=>back+V(1.015f*Cos(a)*scale,1.45f+.93f*Sin(a)*scale,z);
            for(int j=0;j<17;j++)
            {
                float a=(j+.013f)*PI/17,b=(j+.987f)*PI/17;
                var c=fireBrick*(.901f+.07f*Sin(j*36));
                m.Face(Arch(a,1,-.162f),Arch(b,1,-.162f),Arch(b,1.316f,-.162f),Arch(a,1.316f,-.162f),c);
                m.Face(Arch(a,1,.44f),Arch(b,1,.44f),Arch(b,1,-.162f),Arch(a,1,-.162f),c*.41f);
                m.Face(Arch(a,1.316f,-.162f),Arch(b,1.316f,-.162f),Arch(b,1.316f,.44f),Arch(a,1.316f,.44f),c*.81f);
                m.Face(Arch(a,1,-.166f),Arch(b,1,-.166f),Arch(b,1.09f,-.166f),Arch(a,1.09f,-.166f),c*(.8f-.46f*Sin(a)));
            }
            Board(m,back+V(0,2.86f,.64f),q,3.78f,.19f,1.57f,.04f,C(0xdfc29b));
            m.surface=FinishID.Plaster;
            m.Box(back+V(0,3.62f,.68f),V(2.36f,1.47f,1.4f),C(0xe7c89e));
            var flames=new BayMesh();flames.surface=FinishID.Glow;
            for(int k=0;k<21;k++)
            {
                var p=V(.56f*Sin(k*39),0,.18f*Cos(k*45));
                flames.Pole(p,p+V(.062f*Sin(k),.16f+.21f*Abs(Sin(k*7.6f)),0),.095f,.007f,
                    C(0xff721e),6,C(0xffdb6b));
                fine.Oval(back+V(0,1.032f,.144f)+p,V(.15f,.053f,.1f),C(0x4a3029),7,4);
                fine.Oval(back+V(.81f*Sin(k*7),.977f,-.441f+.06f*Cos(k)),V(.053f,.003f,.04f),C(0x62534d),6,3);
            }
            ovenFlame=flames.Finish("The last coals",f,warm,false,false);
            ovenFlame.localPosition=back+V(0,1.071f,.153f);
            m.surface=FinishID.Oak;
            foreach(int s in signs)
            {
                Vector3 rack=V(s*3.69f,0,d-.96f);
                Block(f,rack+Up(1.16f),V(2.05f,2.32f,.813f));
                foreach(int j in signs)
                foreach(int k in signs)
                {
                    var leg=rack+V(j*.94f,0,k*.31f);
                    m.Box(leg+Up(1.18f),V(.071f,2.36f,.073f),bentOak);
                }
                for(int i=0;i<5;i++)
                {
                    Vector3 shelf=rack+Up(.38f+.45f*i);
                    for(int k=0;k<6;k++)m.Box(shelf+V(0,0,.124f*(k-2.5f)),V(1.94f,.045f,.082f),cider);
                    if(i==0 || (i+s*2)%5==1)continue;
                    for(int j=0;j<4;j++)
                        if((i*13+j+5*s)%7!=0)HearthBread(m,shelf+V(.43f*(j-1.5f),.024f,.106f*Sin(j*7+i)),.17f+.03f*Cos(j*3),i*7+j+s);
                }
            }
            var bench=counter+Up(1.01f);
            fine.surface=FinishID.Oak;
            Board(fine,bench+V(-.52f,.022f,-.075f),q,1.62f,.045f,.73f,.02f,C(0xd39d61));
            for(int k=0;k<64;k++)
            {
                float a=k*2.4f,r=Sqrt(k/64f);
                fine.Oval(bench+V(-.6f+.65f*Cos(a)*r,.046f,-.071f+.32f*Sin(a)*r),
                    V(.035f*(1-.4f*r),.0015f,.018f),C(0xf1dfb8),5,3);
            }
            SplitCrust(fine,bench+V(-.87f,.046f,-.233f),.64f);
            SplitCrust(fine,bench+V(-.39f,.046f,.06f),.49f);
            fine.Pole(bench+V(-.066f,.092f,-.25f),bench+V(.221f,.092f,.112f),.046f,.046f,cider,12);
            fine.Pole(bench+V(-.169f,.092f,-.38f),bench+V(.322f,.092f,.242f),.02f,.02f,bentOak,10);
            Hamper(fine,bench+V(1.52f,0,-.12f),.342f);
            for(int i=0;i<3;i++)
            {
                var loaf=bench+V(1.52f,.177f,-.12f)+Ring(i*2.1f)*.139f;
                HearthBread(fine,loaf,.151f,i*17);
            }
            // Round proving bowl draped in a striped flour cloth.
            var bowl=bench+V(.779f,0,.127f);
            fine.surface=FinishID.Porcelain;
            Spin(fine,bowl,q,porcelain,20,(.096f,0),(.147f,.037f),(.228f,.141f),(.252f,.227f),(.255f,.238f));
            fine.surface=FinishID.Linen;
            Vector3 Cloth(int i,int j){
                float x=(i-8)*.044f,z=(j-8)*.044f;
                float r=Sqrt(x*x+z*z);
                float drop=Max(0,r-.234f);
                return bowl+V(x,.267f-.38f*r*r-drop+.012f*Sin(58*x+z*8),z);
            }
            for(int i=0;i<16;i++)
            for(int j=0;j<16;j++)
                fine.Face(Cloth(i,j),Cloth(i,j+1),Cloth(i+1,j+1),Cloth(i+1,j),i==2||i==13?ribbon:porcelain);
            m.surface=fine.surface=FinishID.Auto;
        }
    }
}
