using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    // A pair of carved leaves. Each plate is cambered at the spine. The
    // groove on one page continues across its opposite when opened flat.
    const int OrbitLayer=27;
    Transform bind,prison,beam,folioL,folioR,night,fracture;
    Material cosmos,amberTide;
    Transform SkyPart(BayMesh m,Transform parent,Material material,string name)
    {
        var t=m.Finish(name,parent,material,false,false);
        t.gameObject.layer=OrbitLayer;
        return t;
    }
    void OrbitalArt()
    {
        if(night)return;
        cosmos=new Material(Resources.Load<Shader>("Parallax"));
        var metal=new Material(Resources.Load<Shader>("Siderite"));
        var plane=new BayMesh();
        plane.Face(V(-1,-1,0),V(1,-1,0),V(1,1,0),V(-1,1,0),Color.white);
        night=SkyPart(plane,eye.transform,cosmos,"The ancient sea of gas");
        night.localPosition=Vector3.forward*10;
        bind=new GameObject("The instrument").transform;
        bind.SetParent(eye.transform,false);
        Color basalt=C(0x172e43),gold=C(0xd49c45),jade=C(0x15d3ba),shell=C(0xf1e5bc);
        for(int s=-1;s<=1;s+=2)
        {
            var leaf=new BayMesh();
            Vector3 P(float x,float y,float h=0)=>V(x*s,y,-.115f-.085f*Exp(-6*x)-.035f*x*x-h);
            void Cut(float x,float y,float u,float v,float thickness,Color tint)
                =>leaf.Pole(P(x,y,.006f),P(u,v,.006f),thickness,thickness,tint,5);
            for(int l=0;l<6;l++)
            {
                float z=.13f-.032f*l;
                leaf.Box(V(.561f*s,0,z),V(1.075f,.001f+1.53f-.008f*l,.033f),l==0?gold:l%2==0?C(0x567179):basalt);
            }
            for(int j=0;j<22;j++)
            {
                float x=.04f+1.047f*j/22,b=x+1.047f/22;
                var a=P(x,-.74f);var d=P(b,-.74f);
                leaf.Face(a,d,P(b,.74f),P(x,.74f),basalt);
                foreach(float y in new[]{-.74f,.74f})
                {
                    leaf.Face(P(x,y),P(b,y),V(b*s,y,0),V(x*s,y,0),C(0x244354));
                    Cut(x,y,b,y,.021f,gold);
                }
            }
            foreach(float x in new[]{.04f,1.087f})
            {
                leaf.Face(P(x,-.74f),P(x,.74f),V(x*s,.74f,0),V(x*s,-.74f,0),basalt);
                Cut(x,-.74f,x,.74f,.022f,gold);
            }
            for(int k=0;k<52;k++)
            {
                float y=-.66f+k*.026f;
                Cut(.97f,y,k%3==0?1.052f:1.012f,y,.0036f,k%4==0?shell:gold);
            }
            for(int n=0;n<5;n++)
            {
                float r=.215f+n*.049f;
                for(int j=0;j<76;j++)
                {
                    float a=j*PI/38,b=a+PI/38;
                    if(n==3&&j%6==0)continue;
                    Cut(.508f+r*Sin(a),r*Cos(a),.508f+r*Sin(b),r*Cos(b),n==2?.007f:.003f,n==0?jade:gold);
                }
            }
            for(int j=0;j<12;j++)
            {
                float a=j*PI/6;
                Cut(.508f+.024f*Sin(a),.024f*Cos(a),.508f+.195f*Sin(a),.195f*Cos(a),.005f,gold);
                var p=P(.508f+Sin(a)*.316f,Cos(a)*.316f,.02f);
                leaf.Oval(p,Vector3.one*.021f,j%3==0?jade:shell,7,4);
            }
            leaf.Oval(P(.508f,0,.022f),V(.102f,.102f,.051f),gold,14,6);
            leaf.Oval(P(.508f,0,.055f),V(.081f,.081f,.063f),jade,8,4);
            for(int j=0;j<16;j++)
            {
                int side=j%2==0?-1:1;
                float x=.16f+(j/2)*.101f,y=side*.57f;
                Cut(x,y-.072f,x,y+.062f,.005f,gold);
                for(int k=0;k<3;k++)
                {
                    float v=y-.036f+k*.042f;
                    Cut(x-.02f,v,x+.041f,v+.02f*Sin(j+3*k),.004f,k==1?gold:shell);
                }
            }
            var board=SkyPart(leaf,bind,metal,"Engraved plate");
            if(s<0)folioL=board;else folioR=board;
        }
        var fitting=new BayMesh();
        fitting.Pole(V(0,-.84f,0),V(0,.84f,0),.077f,.077f,gold,14);
        for(int n=-2;n<=2;n++)
        {
            fitting.Box(V(0,n*.328f,-.198f),V(.224f,.061f,.066f),gold);
            fitting.Oval(V(0,n*.328f,-.242f),Vector3.one*.032f,jade,7,4);
        }
        SkyPart(fitting,bind,metal,"Five locks");
        var crystal=new BayMesh();
        crystal.Oval(Vector3.zero,V(1.52f,1.32f,.78f),C(0xff7706),78,39,.014f,.87f);
        for(int k=0;k<92;k++)
        {
            float a=k*2.39996f;
            var p=V(1.63f*Sin(a),.46f*Cos(a)+.2f*Sin(3*a),1.87f*Cos(a));
            crystal.Oval(p,Vector3.one*(.004f+.013f*Abs(Sin(a*2))),gold,5,3,0,.58f);
        }
        amberTide=new Material(Resources.Load<Shader>("AmberTide"));
        prison=SkyPart(crystal,bind,amberTide,"An amber tide");
        var rays=new BayMesh();
        for(int i=0;i<12;i++)
        {
            float r=.019f+i*.017f;
            rays.Pole(Vector3.zero,Vector3.forward,r,r*.5f,i<3?shell:C(0x63c9ff),10);
        }
        beam=SkyPart(rays,eye.transform,lightInk,"The prism");
        var shards=new BayMesh();
        for(int i=0;i<77;i++)
        {
            float a=i*2.39996f;
            var p=V(Sin(a),Cos(a),.42f*Cos(a*9))*(.43f+.5f*Abs(Sin(a*2.1f)));
            shards.Oval(p,Vector3.one*(.002f+.003f*Abs(Sin(a))),i%2==0?gold:jade,5,3);
        }
        fracture=SkyPart(shards,eye.transform,lightInk,"Dispersal");
        HideOrbit();
    }
    void HideOrbit()
    {
        if(!night)return;
        night.gameObject.SetActive(false);bind.gameObject.SetActive(false);
        beam.gameObject.SetActive(false);fracture.gameObject.SetActive(false);
    }
}
