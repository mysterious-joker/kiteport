using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        // Rolled petal with a folded midrib. Two-sided shading so a blossom in
        // the window is just as legible from the street as from the workbench.
        static void Sepal(BayMesh m,Vector3 p,Quaternion q,Color c,float length,float width,float cup,float curl)
        {
            Vector3 Pt(int j,int k)
            {
                float u=j*.333333f;
                float y=length*(cup*u+curl*u*u)+width*.26f*Abs(k)*Sin(u*PI);
                return p+q*V(k*width*(.061f+.9f*Sin(PI*u*.911f)),y,u*length);
            }
            for(int j=0;j<3;j++)
            for(int k=-1;k<=0;k++)
            {
                var a=Pt(j,k);var b=Pt(j+1,k);var d=Pt(j,k+1);var e=Pt(j+1,k+1);
                m.Face(a,b,e,d,c*(.79f+j*.125f));

            }
        }

        static void Cutting(BayMesh m,Vector3 start,Vector3 end,int kind,int seed)
        {
            m.surface=FinishID.Leaf;
            var leaf=C(0x467332);
            var stem=C(0x668541);
            m.Pole(start,end,.0064f,.0043f,stem,5);
            for(int i=0;i<2;i++)
                Sepal(m,Vector3.Lerp(start,end,.54f+i*.246f),Yaw(seed*73+155*i),leaf,.116f,.031f,.85f,-.63f);
            var q=Quaternion.FromToRotation(Vector3.up,(end-start).normalized)*Yaw(seed*23);
            var petal=kind==0?C(0xffeac6):kind==1?C(0xcc3748):kind==2?C(0xf69a83):C(0xc9a8db);
            if(kind==0)
            {
                for(int i=0;i<10;i++)
                    Sepal(m,end,q*Yaw(i*36),petal,.077f,.018f,.42f,-.588f+.095f*Sin(seed+i));
                m.Oval(end+Up(.009f),V(.025f,.014f,.025f),C(0xed992a),8,4);
            }
            else
            {
                bool bud=seed%4==1;
                for(int i=0;i<5;i++)
                {
                    var turn=q*Yaw(i*72);
                    Sepal(m,end,turn,petal,bud?.023f:.061f,bud?.019f:.041f,bud?4:1.94f,bud?-.42f:-1.075f);
                    if(!bud)Sepal(m,end+Up(.013f),turn*Yaw(36),petal*.88f,.036f,.031f,2.434f,-.888f);
                }
                m.Oval(end,V(.014f,.019f,.014f),leaf,6,4);
                m.Oval(end+Up(.047f),V(.017f,.027f,.017f),petal*.791f,7,4);
            }
        }

        void RueStudio(Transform f,BayMesh m,BayMesh fine,Vector3 counter,float depth)
        {
            var q=Quaternion.identity;
            var glass=new BayMesh();
            void Jar(Vector3 p,int id)
            {
                bool clear=id<=1;
                var vase=clear?glass:m;
                var dye=clear?C(0x95ccca):C(0xad5230);
                vase.surface=clear?FinishID.Auto:FinishID.Stone;
                Spin(vase,p,q,dye,20,(.079f,.002f),(.117f,.014f),(.136f,.123f),(.121f,.261f),
                    (.093f,.315f),(.103f,.336f),(.102f,.351f),(.091f,.353f),(.089f,.321f),(.107f,.273f));
                if(clear)
                {
                    Spin(glass,p,q,C(0x508eb4),20,(.108f,.022f),(.128f,.124f),(.119f,.201f),(.001f,.201f));
                    Bead(glass,p+Up(.201f),q,.126f,.004f,C(0xc8dbdd));
                }
                else
                {
                    m.Pole(p+Up(.27f),p+Up(.312f),.107f,.086f,C(0x382922),16);
                    Spin(m,p,q,C(0x753a26),20,(.079f,.002f),(.12f,.014f),(.138f,.113f));
                    Bead(m,p+Up(.111f),q,.137f,.003f,C(0xdaa383));
                }
                for(int i=0;i<8;i++)
                {
                    var dir=Ring(i*2.4f+id*1.83f);
                    float t=i*.1428f;
                    var to=p+Up(.864f-.233f*t)+dir*(.337f*t+.016f);
                    Cutting(fine,p-dir*(.087f*t)+Up(.021f),to,(id+i/3)%4,id*37+i);
                }
            }
            Jar(counter+V(1.51f,1.01f,.079f),0);
            foreach(int s in signs)
            {
                var bench=V(s*3.523f,0,1.201f);
                m.surface=FinishID.Oak;
                Table(f,m,bench,1.887f,.899f,.854f);
                Jar(bench+V(s*.431f,.856f,0),s<0?1:2);
                Jar(bench+V(-s*.438f,.856f,-.13f),s<0?4:5);
                var rear=V(3.326f*s,0,depth-1.72f);
                m.surface=FinishID.Oak;
                Table(f,m,rear,1.971f,1.18f,1.01f);
                Jar(rear+V(.44f,1.011f,0),2);
                Jar(rear+V(-.46f,1.011f,.137f),3);
            }
            var window=FineWork(glass,f,"Rue's cut glass",GlassPane);
            window.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;

            var tin=counter+V(-1.588f,1.011f,.045f);
            fine.surface=FinishID.Copper;
            var verdigris=C(0x557f75);
            Spin(fine,tin,q,verdigris,18,(.124f,0),(.16f,.011f),(.161f,.239f),(.117f,.304f),(.1f,.305f),(.101f,.258f));
            Bead(fine,tin+Up(.039f),q,.162f,.005f,brassBase);
            Bead(fine,tin+Up(.224f),q,.162f,.005f,brassBase);
            Bend(fine,Vector3.forward,verdigris,.015f,17,6,u=>tin+V(-.134f-.107f*Sin(u*PI),.154f+.118f*Cos(u*PI),0));
            Bend(fine,Vector3.right,verdigris,.017f,15,6,u=>tin+V(0,.253f+.264f*Sin(u*PI),.169f*Cos(u*PI)));
            var tip=tin+V(.462f,.36f,-.174f);
            fine.Pole(tin+V(.116f,.061f,0),tip,.048f,.019f,verdigris,11);
            fine.Pole(tip,tip+V(.063f,.059f,-.035f),.021f,.076f,brassBase,13);
            fine.surface=FinishID.Paper;
            var paper=counter+V(-.245f,1.019f,.06f);
            for(int i=0;i<4;i++)fine.Box(paper+Up(i*.003f),V(1.19f,.003f,.723f),C(0xd2995c)*(1+i*.075f),Yaw(i*3-6));
            for(int i=0;i<3;i++)
                Cutting(fine,paper+V(.39f,.025f,.05f-.03f*i),paper+V(-.411f,.071f,.206f-.144f*i),i,68+i);
            fine.surface=FinishID.Iron;
            foreach(int s in signs)
            {
                var hinge=counter+V(.75f,1.016f,-.093f);
                var turn=Yaw(s*17+12);
                fine.Pole(hinge+Up(s*.002f),hinge+turn*V(0,.001f,.174f),.014f,.001f,C(0x8b9696),7);
                fine.Pole(hinge,hinge-turn*V(0,0,.081f),.008f,.005f,ink,7);
                Bead(fine,hinge-turn*V(0,0,.121f),q,.042f,.007f,cabernet,11);
            }
            var ball=counter+V(.906f,1.011f,.218f);
            fine.surface=FinishID.Linen;
            fine.Pole(ball,ball+Up(.139f),.073f,.071f,biscuit,14);
            Bend(fine,Vector3.up,C(0xc89459),.006f,150,4,u=>ball+Up(.14f*u)+Ring(u*PI*21)*.072f);
            Bend(fine,Vector3.up,biscuit,.004f,21,4,u=>ball+V(.074f+.083f*Sin(u*PI),.009f,-.039f-u*.55f));
            fine.surface=FinishID.Leaf;
            for(int j=0;j<11;j++)
                Sepal(fine,counter+V(1.168f+.708f*Sin(j*14),.034f,-.968f+.4f*Cos(j*33)),Yaw(j*67),fern,.104f,.036f,.186f,-.226f);
            m.surface=fine.surface=FinishID.Auto;
        }
    }
}
