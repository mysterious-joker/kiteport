using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // Crossing the curtain of water leads into a sheltered cathedral inside
    // the northern ridge. The floor and the beach are the same terrain mesh.
    void RainVault()
    {
        var roof=new BayMesh();var interior=new BayMesh();
        var forest=new BayMesh();var stream=new BayMesh();
        var basalt=C(0x3a354e);var moss=C(0x397348);var slate=C(0x4a6269);
        Vector3 P(float x,float y,float z)=>V(x-1160,y,z+240);
        for(int row=0;row<11;row++)
        for(int i=-6;i<=6;i++)
        {
            float x=i*10,z=8*row+7;
            float top=45+24*PerlinNoise(x*.024f,z*.031f)+23*row/10;
            float floor=24+17*PerlinNoise(x*.045f+21,z*.063f+38);
            if(row==10 || Abs(i)==6 || (row==0 && Abs(i)>1))floor=0;
            roof.Pole(P(x,floor,z),P(x,top,z),9,11,basalt,6,slate);
            roof.Oval(P(x,top,z),V(13,6,11),moss*R(.85f,1.35f),8,5,.23f);
            if(R()<.42f)Tree(forest,P(x,top+3,z),R(11,26),true);
            if(row==0)
            {
                for(int s=0;s<5;s++)
                {
                    var a=P(x+R(-6,6),top, -1);
                    forest.Pole(a,a+V(-1,-R(4,24),0),R(.26f,.61f),.11f,C(0x509243),5);
                }
                if(Abs(i)>1)continue;
                for(int sp=0;sp<17;sp++)
                {
                    float u=x+(sp-8)*.65f;
                    var src=P(u,top+4,0);
                    var lip=P(u+R(-1,1),top-5,-7);
                    var basePos=P(u+R(-2,2),-1,-14+R(-2,2));
                    Color c=Color.Lerp(C(0xb6f9ff),C(0x3bcdd7),R());
                    stream.Pole(src,lip,.71f,.56f,c,6);
                    stream.Pole(lip,basePos,.56f,.69f,c,5);
                    var fizz=basePos+V(0,1,0);
                    stream.Oval(fizz,V(2,R(.27f,.96f),3),Color.white,7,4,.36f);
                }
            }
            if(floor<1 || row==0)continue;
            interior.Pole(P(x,floor+2,z),P(x+R(-2,2),floor-R(3,15),z),R(.5f,3),.08f,slate,6,basalt);
            if(Abs(i)<2)continue;
            Vector3 foot=P(x,2.7f,z);
            Color crystal=Color.Lerp(C(0x3ffcff),C(0xb54dff),R());
            for(int sp=0;sp<5;sp++)
            {
                var point=foot+V(R(-3,3),R(3,12),R(-3,3));
                interior.Pole(foot,point,1.2f,.57f,C(0x392780),5,crystal);
                interior.Pole(point,point+V(0,2,0),.57f,.03f,crystal,5,Color.white);
            }
        }
        for(int j=0;j<8;j++)
        for(int s=-1;s<=1;s+=2)
        {
            var pos=P(s*8,3,14+j*8);
            interior.Pole(pos,pos+V(0,21,0),1.33f,1,C(0x282045),7);
            for(int k=0;k<5;k++)interior.Pole(pos+V(0,k*4+1,0),pos+V(0,k*4+1.25f,0),1.52f,1.49f,C(0x51ffef),7);
            for(int k=0;k<5;k++)Fern(forest,pos+V(s*R(3,7),0,R(-4,4)),R(1,3),false);
        }
        for(int j=2;j<38;j++)
            interior.Box(P(0,3,2*j+2),V(5,.19f,1.88f),Color.Lerp(slate,basalt,R()));
        for(int j=0;j<14;j++)
        {
            var dir=V(Sin(j*.4488f),Cos(j*.4488f),0);
            var p=P(0,9,79)+dir*6;
            interior.Box(p,V(2.4f,2.4f,3),j%2==0?C(0x31eede):C(0xffbc46),Quaternion.Euler(0,0,-j*360/14));
        }
        for(int i=0;i<97;i++)
        {
            float side=i%2==0?1:-1;
            var p=P(side*R(19,73),3,R(-8,3));
            p.y=Height(p.x,p.z);
            if(p.y<.5f)continue;
            if(i%4==0) Tree(forest,p,R(8,22),true);
            else Fern(forest,p,R(2,6),false);
        }
        roof.Finish("Rain vault • ridge",root,paint,true);
        interior.Finish("Rain vault • cloister",root,paint,true);
        forest.Finish("Rain vault • strangler figs",root,paint,false,false);
        stream.Finish("The Singing Veil",root,new Material(Resources.Load<Shader>("Spray")),false,false);
    }

    void Approaches()
    {
        // Arrange the understory around sight lines, leaving the middle of
        // each promenade clear. These small batches disappear at distance.
        void Verge(Vector3 start,int n,float width,float span,int colour,bool blossoms=false)
        {
            var m=new BayMesh();
            for(int j=0;j<n;j++)
            {
                var p=start+V((j%2==0?1:-1)*R(width,width+10),0,R(-7,span));
                if(start.x==453)
                {
                    bool indoors=false;
                    for(int i=0;i<6;i++)indoors|=(p-CapOrigin(i)).sqrMagnitude<34;
                    if(indoors)continue;
                }
                float size=R(.24f,1.26f);
                var c=Color.Lerp(C(colour),C(0x527643),R());
                m.Oval(p,V(.68f,.44f,.62f)*size,c,7,4,.26f,.45f);
                if(j%6==0)Fern(m,p,size*1.37f,false);
                for(int i=0;i<9;i++)
                {
                    var root=p+Ring(i*2.4f)*.8f;
                    var end=root+V(R(-.26f,.26f),R(.18f,.59f),R(-.26f,.26f));
                    m.Pole(root,end,.075f,.005f,c,3);
                    if(blossoms&&i%3==1)m.Oval(end,V(.136f,.114f,.136f),C(i%2==0?0xffccb5:0xfff3bf),5,3);
                }
            }
            // Keep the random stream unchanged in other regions. The
            // Copper verge was replaced by the procession in BayTrails.
            if(start.x!=-1270&&start.x!=453&&start.x!=-435)m.Finish("Border garden",root,paint,false,false).gameObject.layer=6;
        }
        Verge(V(453,12,-876),291,4.9f,101,0x30cda9,true);
        Verge(V(-435,9,-851),572,4.2f,84,0xe56093,true);
        Verge(V(-1446,14,511),312,6,91,0xded64a,true);
        Verge(V(-1270,16,-1410),246,4,50,0xf2bc53);
        Verge(V(1250,9,54),184,6,79,0x12b272,true);
        Verge(V(620,32,1054),169,14.2f,118,0x78aaa6);
        var copse=new BayMesh();
        for(int i=0;i<66;i++)
        {
            float x=620+(i%2==0?1:-1)*R(15,25),z=R(1040,1236);
            if(Abs(z-1090-Round((z-1090)/38)*38)<4)continue;
            var p=V(x,32,z);
            float h=R(5,15);
            Pine(copse,p,h);
            Needles(copse,p,h*1.04f,C(0x2b6474),true,6);
        }
        for(int i=0;i<33;i++)
        {
            var p=V(R(965,1085),0,R(472,577));
            p.y=Height(p.x,p.z);
            if(p.y>0 && p.y<7)Tree(copse,p,R(8,20),true);
        }
        var stones=new BayMesh();
        for(int i=0;i<44;i++)
        {
            Vector3 p=V(737,7,464)+Yaw(-39)*V((i%2==1?1:-1)*R(5.8f,28),0,R(-2,46));
            if(p.z>493)continue;
            if(i%7==0)Tree(copse,p,R(6,13),true);
            else
            {
                stones.Oval(p,V(1.7f,.73f,1.56f)*R(.5f,1.77f),C(0xcb844a),8,4,.3f);
                Fern(copse,p+V(0,.24f,0),R(.7f,2.4f),false);
            }
        }
        for(int s=-1;s<=1;s+=2)
        {
            for(int k=0;k<15;k++)
            {
                var at=V(519,0,413)+Yaw(29)*V(s*R(5,18),0,R(-2,14));
                var p=Ground(at.x,at.z);
                if(k==1)Tree(copse,p,12,true);
                else if(k%3==0)Fern(copse,p,R(.7f,1.4f),false);
                else stones.Oval(p,V(1.5f,.92f,1.4f)*R(.42f,1.3f),C(0xaa6d45),7,5,.29f);
            }
        }
        stones.Finish("Oasis boulders",root,paint,true);
        copse.Finish("Oasis and snow avenue",root,paint);
    }
}
