using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    Material cameoPaint;
    Material Cameo=>cameoPaint?cameoPaint:cameoPaint=new Material(Resources.Load<Shader>("Cameo"));

    sealed partial class Figure
    {
        readonly BayMesh pupilMesh=new(),mouthMesh=new(),browMesh=new();
        readonly Transform pupils,mouth,brows;
        readonly int role;
        readonly bool royal;
        readonly Material finish;
        float openness;
        bool Villager=>role>=0;

        // Work in metres with the origin between the pupils. The same surface
        // carries the eyelid margins, nose and lips, so the details continue to
        // meet the cheeks even under an oblique light or a side-on view.
        float Width(float y)
        {
            float cheek=royal?.092f:elder?.095f:id==6?.098f:.094f;
            float jaw=elder?.079f:id==6?.082f:royal?.065f:.067f;
            float oval=Sqrt(Max(.001f,1-Pow(y/(y<0?.125f:.138f),2)));
            float jawLine=SmoothStep(jaw*1.31f,cheek,InverseLerp(-.102f,-.02f,y));
            return (y<0?jawLine:cheek)*Pow(oval,y<0?.72f:.81f);
        }
        static float Bump(float x,float y,float w,float h)
        {
            x/=w;y/=h;
            return Exp(-x*x-y*y);
        }
        float Depth(float x,float y,float c)
        {
            float u=Abs(x);
            float chin=SmoothStep(0,1,InverseLerp(-.057f,-.124f,y));
            float t=Max(.001f,1-Pow(y/(y<0?.125f:.138f),2));
            float z=.007f+.061f*chin+c*.102f*Pow(t,y<0?.78f:.43f);
            if(c<=0)return z;
            // Flatter cheeks, recessed orbits, cheek arches, brow ridge,
            // philtrum and a continuous nose bridge with two soft alae.
            float s=.007f*Bump(u-.051f,y+.027f,.025f,.023f)
                   -.005f*Bump(u-.038f,y,.02f,.014f)
                   +.003f*Bump(u-.032f,y-.021f,.024f,.011f)
                   +.003f*Bump(u-.004f,y+.056f,.003f,.009f)
                   +.011f*Bump(u,y+.062f,.033f,.024f);
            float bridge=elder?.025f:royal?.016f:.02f;
            s+=bridge*Bump(u,y+.021f,.009f,.036f)
                +.018f*Bump(u,y+.034f,.011f,.01f)
                +.01f*Bump(u-.012f,y+.039f,.0065f,.007f);
            return z+s*SmoothStep(0,1,Clamp01(c*2));
        }
        Vector3 Cheek(float x,float y,float lift=0)
        {
            float v=x/Width(y);
            return V(x,y,Depth(x,y,Sqrt(Max(0,1-v*v)))+lift);
        }

        void Face(BayMesh m,BayMesh eyes,BayMesh lit)
        {
            int rings=royal?86:Villager?39:52,steps=royal?112:Villager?52:72;
            var blush=Color.Lerp(skin,id==2||aquatic?C(0x50ecdf):C(0xdf6468),.24f);
            var mark=Color.Lerp(skin,C(0x532739),.36f);
            var hairline=royal?C(0x513551):elder?C(0xa39b9b):hair;
            var lip=royal?C(0xca5468):Color.Lerp(skin,rust,elder?.43f:.6f);
            Vector3 Surface(int i,float v)
            {
                float y=Lerp(-.12497f,.13797f,i/(float)rings);
                // Spend extra samples on the central third of the face.
                float a=(v-.49f*Sin(v));
                float x=Width(y)*Sin(a);
                return V(x,y,Depth(x,y,Cos(a)));
            }
            for(int i=0;i<=rings;i++)
            for(int j=0;j<=steps;j++)
            {
                float a=2*PI*j/steps;
                var p=Surface(i,a);
                // Convert tangent lengths to centimetres before the cross
                // product. In metres, closely sampled skin patches dip below
                // Unity's normalisation threshold and lose their normals.
                var n=Vector3.Cross((Surface(i,a+.012f)-Surface(i,a-.012f))*100,
                    (Surface(i+1,a)-Surface(i-1,a))*100).normalized;
                float x=Abs(p.x), y=p.y;
                float tint=Bump(x-.056f,y+.033f,.023f,.017f)+.68f*Bump(x,y+.036f,.013f,.012f);
                var hue=Color.Lerp(skin,blush,tint);
                hue=Color.Lerp(hue,mark,.7f*Bump(x-.039f,y-.007f,.023f,.012f));
                hue*=.96f+.04f*Cos(a)-.16f*SmoothStep(0,1,InverseLerp(.042f,.088f,y));
                int k=m.Point(p,n,hue,.3f);
                if(i>0 && j>0)m.Quad(k-steps-2,k-steps-1,k,k-1);
            }
            foreach(int s in both)
            {
                Vector3 X(float x,float y,float z)=>V(x*s,y,z);
                Vector3 S(float x,float y,float lift=.001f)=>Cheek(s*x,y,lift);
                m.Oval(S(.0105f,-.043f),V(.0036f,.00155f,.002f),Color.Lerp(mark,ink,.37f),9,5);
                m.Oval(X(.092f,-.018f,0),V(.014f,.031f,.018f),skin,12,7);
                m.Oval(X(.102f,-.016f,.01f),V(.006f,.018f,.011f),mark,10,6);
                if(!elder && !royal && !Villager)
                {
                    m.Pole(X(.101f,-.041f,.008f),X(.105f,-.074f,.012f),.0023f,.0018f,gold,5);
                    lit.Oval(X(.105f,-.074f,.012f),V(.005f,.009f,.005f),cloth,8,5);
                }
                float span=royal?.043f:elder?.036f:.04f;
                Vector3 Lid(float t,float v,float lift=0)
                {
                    float curve=Sin(PI*t);
                    float y=(t-.5f)*(royal?.006f:.003f)
                        +curve*v*(elder?.0056f:royal?.0098f:.0082f)*(v<0?.8f:1);
                    return S(.018f+span*t,y,.002f+curve*(.008f-.003f*v*v)+lift);
                }
                const int count=16;
                for(int j=0;j<count;j++)
                {
                    float t=j/(float)count,u=(j+1)/(float)count;
                    int a=eyes.Point(Lid(t,-1),Vector3.forward,pearl);
                    eyes.Point(Lid(u,-1),Vector3.forward,pearl);
                    eyes.Point(Lid(u,0),Vector3.forward,Color.white);
                    eyes.Point(Lid(t,0),Vector3.forward,Color.white);
                    eyes.Point(Lid(u,1),Vector3.forward,C(0xb5adc9));
                    eyes.Point(Lid(t,1),Vector3.forward,C(0xb5adc9));
                    eyes.Quad(a,a+1,a+2,a+3);eyes.Quad(a+3,a+2,a+4,a+5);
                    eyes.Pole(Lid(t,1,.001f),Lid(u,1,.001f),.0016f,.0016f,ink,5);
                    eyes.Pole(Lid(t,-1),Lid(u,-1),.0009f,.0009f,mark,4);
                    if(royal)
                    {
                        eyes.Pole(Lid(t,1.46f),Lid(u,1.46f),.00068f,.00068f,mark,4);
                        if(j>9)
                          eyes.Pole(Lid(t,1),Lid(t,1)+X(.002f+t*.003f,.003f,.0025f),.00083f,.00015f,ink,4);
                    }
                }
                var pupil=Lid(.475f,.057f,.0017f);
                float r=royal?.0091f:elder?.0058f:.0078f;
                // Iris curves around the surface together with the white.
                // A radial gradient, limbal ring and bright lower half keep
                // the eyes distinct at the ordinary conversation distance.
                for(int row=0;row<=5;row++)
                for(int j=0;j<=20;j++)
                {
                    float t=row/5f,a=j*.1f*PI;
                    float dx=Cos(a)*r*t,dy=Sin(a)*r*t;
                    var surface=S(Abs(pupil.x)+dx,pupil.y+dy,.0124f-.003f*t*t);
                    var n=X(dx/r*.53f,dy/r*.62f,1).normalized;
                    var c=Color.Lerp(iris,royal?C(0x5ce7e9):pearl,(royal?.35f:.125f)*(1-Sin(a)));
                    int k=pupilMesh.Point(surface,n,row==5?ink:row<=2?C(0x181427):c,1);
                    if(j>0 && row>0)pupilMesh.Quad(k-22,k-21,k,k-1);
                }
                pupilMesh.Oval(pupil+V(-.0029f,.0029f,.0028f),V(.00152f,.00152f,.0009f),Color.white,8,5);
                pupilMesh.Oval(pupil+V(.0024f,-.0037f,.0023f),Vector3.one*.0011f,pearl,6,4);
                var browA=S(.017f,elder?.018f:.021f,.002f);
                var browD=S(.071f,royal?.021f:.018f,.001f);
                Strand(browMesh,hairline,elder?.006f:royal?.003f:.0039f,.0005f,
                    browA,S(.031f,.024f,.003f),S(.053f,.032f,.007f),browD,13,.64f);
                if(royal)
                {
                    for(int j=0;j<9;j++)
                    {
                        float x=.026f+.0047f*j;
                        m.Oval(S(x,-.021f-.0031f*Cos(31*j),.00048f),Vector3.one*(.0007f+.00045f*Cos(j)),mark,6,4);
                    }
                }
                if(elder)
                {
                    for(int j=0;j<3;j++)
                    {
                        float y=.037f+.009f*j;
                        Strand(m,mark,.00059f,.0001f,S(0,y),S(.017f,y-.003f,.002f),S(.036f,y,.002f),S(.05f,y-.002f));
                        Strand(m,mark,.00094f,.0003f,S(.024f,-.015f-j*.004f),
                            S(.051f,-.024f-j*.004f,.002f),S(.059f,-.012f,.003f),S(.074f,-.009f*j));
                    }
                    Strand(m,mark,.0014f,.0002f,S(.018f,-.044f),S(.032f,-.046f,.0015f),
                        S(.042f,-.064f,.002f),S(.04f,-.08f));
                }
                if(id==2||aquatic)
                    for(int j=0;j<4;j++)
                        lit.Oval(S(.041f+j*.009f,-.031f+j*.004f,.001f),Vector3.one*.0023f,jade,7,4);
                if(id==7||role==0||role==5)
                {
                    var frame=id==7?navy:gold;
                    for(int k=0;k<28;k++)
                    {
                        Vector3 Lens(int i)=>X(.041f+.031f*Cos(PI*i/14),.024f*Sin(PI*i/14),.119f);
                        m.Pole(Lens(k),Lens(k+1),.00197f,.00197f,frame,5);
                    }
                    m.Pole(X(.072f,0,.119f),X(.1f,.018f,-.008f),.0025f,.002f,frame,7);
                    m.Pole(X(.01f,.005f,.118f),X(0,.01f,.123f),.002f,.003f,frame,7);
                }
            }
            // The lower satin lip and the line inside it share a moving strip.
            // Animation stretches that strip, leaving its upper margin still.
            for(int i=0;i<=32;i++)
            {
                float t=i/16f-1,x=t*(elder?.032f:.028f);
                float edge=1-t*t;
                float bow=.004f+.002f*Sin(Abs(t)*PI*2);
                float y=-.066f+(royal?.0042f:.002f)*t*t;
                var p=Cheek(x,y,.004f*edge+.001f);
                int k=m.Point(Cheek(x,y+bow*edge,.002f*edge+.0007f),V(0,.3f,1),lip,.3f);
                m.Point(p,V(0,-.45f,1),Color.Lerp(lip,ink,.35f),.3f);
                if(i>0)m.Quad(k-2,k-1,k+1,k);
                // Coordinates of mouth strip relative to upper margin.
                int a=mouthMesh.Point(p+V(0,.066f,.00009f),Vector3.forward,C(0x5c2636));
                mouthMesh.Point(p+V(0,.066f-.0022f*edge,.0002f),Vector3.forward,C(0x6b2539));
                mouthMesh.Point(p+V(0,.066f-.0044f*edge,.0008f),V(0,.35f,1),Color.Lerp(lip,pearl,.24f),.3f);
                mouthMesh.Point(Cheek(x,y-.0071f*edge,.001f)+V(0,.066f,0),V(0,-.7f,1),lip,.3f);
                if(i>0)for(int j=0;j<3;j++)mouthMesh.Quad(a-4+j,a-3+j,a+j+1,a+j);
            }
        }
    }
}
