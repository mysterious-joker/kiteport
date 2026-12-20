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
        // Eye-line coordinates. The polar radius in X, the bony width at
        // the angle of the jaw and the fold under the chin are independent.
        // Never scale the jaw to open a mouth.
        float Chin=>student?.091f:royal?.091f:elder?.124f:Villager?.109f+.006f*Cos(3*role):id switch{3=>.113f,4=>.107f,6=>.123f,7=>.114f,9=>.109f,_=>.116f};
        float Forehead=>student?.145f:royal?.142f:.14f;
        float MouthLine=>royal?.048f:Chin*.544f;
        float CheekWidth=>student?.102f:royal?.104f:!Villager && id==9?.092f:id==3?.096f:id==4?.091f:id==6&&!Villager?.1f:Villager?.093f+.005f*Sin(role*2.4f):.094f;
        float Width(float y)
        {
            float u=y/(y<0?Chin:Forehead);
            float round=Sqrt(Max(.00012f,1-u*u));
            if(y>=0)return CheekWidth*Pow(round,.96f);
            float chin=SmoothStep(0,1,InverseLerp(.26f,1,-u));
            float taper=royal?.184f:elder?.086f:id==6&&!Villager?.04f:Villager?.118f+.057f*Sin(role*2.34f):id==4?.218f:id==9?.205f:id==7?.157f:.144f;
            float cheek=royal?.057f:.029f;
            return CheekWidth*round*(1-taper*chin+cheek*Bump(y+.027f,0,.019f,1));
        }
        static float Bump(float x,float y,float w,float h)
        {
            x/=w;y/=h;
            return Exp(-x*x-y*y);
        }
        float Depth(float x,float y,float c)
        {
            float u=Abs(x);
            float v=y/(y<0?Chin:Forehead);
            float under=SmoothStep(0,1,InverseLerp(.29f,1,-v));
            float cap=Sqrt(Max(.00012f,1-v*v));
            float z=(royal?.011f:.007f)+.063f*under+c*(royal?.108f:.101f)*cap*(1-.46f*under);
            if(c<=0)return z;
            float s=(royal?.0074f:.0052f)*Bump(u-.052f,y+.025f,.029f,.021f)
                    -.0042f*Bump(u-.041f,y,.022f,.014f)
                    +.0021f*Bump(u-.039f,y-.025f,.029f,.011f)
                    +.0015f*Bump(u-.004f,y+MouthLine-.006f,.003f,.007f)
                    +.009f*Bump(u,y+MouthLine,.029f,.019f);
            float tip=royal?.0285f:.036f;
            float bridge=student?.009f:elder?.022f:royal?.0075f:id==4?.011f:.015f;
            s+=bridge*Bump(u,y+.016f,.010f,.032f)
               +(royal?.009f:elder?.018f:.0135f)*Bump(u,y+tip,.0115f,.009f)
               +(royal?.003f:.0054f)*Bump(u-.01f,y+tip+.002f,.006f,.005f);
            return z+s*SmoothStep(0,1,Clamp01(c*2));
        }
        Vector3 Cheek(float x,float y,float lift=0)
        {
            float v=x/Width(y);
            return V(x,y,Depth(x,y,Sqrt(Max(0,1-v*v)))+lift);
        }

        void Face(BayMesh m,BayMesh eyes,BayMesh lit)
        {
            int rings=royal?86:resident?58:Villager?39:52,steps=royal?112:resident?80:Villager?52:72;
            var blush=Color.Lerp(skin,id==2||aquatic?C(0x50ecdf):C(0xff737d),royal?.31f:.22f);
            var mark=Color.Lerp(skin,C(0x532739),.36f);
            var hairline=royal?C(0x754252):elder?C(0xa39b9b):hair;
            var lip=royal?C(0xdd8379):Color.Lerp(skin,rust,elder?.43f:.6f);
            Vector3 Surface(int i,float v)
            {
                float y=Lerp(-Chin+.00003f,Forehead-.00003f,i/(float)rings);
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
                hue=Color.Lerp(hue,mark,(royal?.09f:id==7?.43f:.25f)*Bump(x-.039f,y-.007f,.023f,.012f));
                hue*=.98f+.02f*Cos(a)-.11f*SmoothStep(0,1,InverseLerp(.042f,.088f,y));
                int k=m.Point(p,n,hue,.3f);
                if(i>0 && j>0)m.Quad(k-steps-2,k-steps-1,k,k-1);
            }
            foreach(int s in both)
            {
                Vector3 X(float x,float y,float z)=>V(x*s,y,z);
                Vector3 S(float x,float y,float lift=.001f)=>Cheek(s*x,y,lift);
                m.Oval(S(.0093f,royal?-.032f:-.041f),V(.0026f,.00127f,.0014f),Color.Lerp(mark,ink,.26f),9,5);
                m.Oval(X(CheekWidth-.002f,-.018f,0),V(.014f,.031f,.018f),skin,12,7);
                m.Oval(X(CheekWidth+.008f,-.016f,.01f),V(.006f,.018f,.011f),mark,10,6);
                if(!elder && !royal && !Villager)
                {
                    m.Pole(X(.101f,-.041f,.008f),X(.105f,-.074f,.012f),.0023f,.0018f,gold,5);
                    lit.Oval(X(.105f,-.074f,.012f),V(.005f,.009f,.005f),cloth,8,5);
                }
                float span=resident?student?.053f:elder?.043f:.047f+.003f*Cos(role):royal?.055f:elder?.039f:Villager?.043f+.0032f*Sin(role):id==7?.044f:.047f;
                Vector3 Lid(float t,float v,float lift=0)
                {
                    float curve=Max(0,Sin(PI*t));
                    if(royal)curve=Pow(curve,.806f);
                    float y=(t-.5f)*(royal?.0045f:elder?-.001f:id==4?.0065f:.004f)
                        +curve*v*(resident?student?.0168f:elder?.0094f:.0141f+.001f*Sin(role):elder?.0062f:royal?.0202f:id==7?.0109f:id==9?.014f:.0123f)*(v<0?.8f:1);
                    return S((royal?.016f:.018f)+span*t,y,.002f+curve*(.008f-.003f*v*v)+lift);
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
                    float Lash(float a)=>.00044f+Sin(PI*Pow(a,1.44f))*(royal?.0024f:elder?.00094f:.0017f);
                    eyes.Pole(Lid(t,1,.001f),Lid(u,1,.001f),Lash(t),Lash(u),ink,7);
                    eyes.Pole(Lid(t,-1),Lid(u,-1),.0009f,.0009f,mark,4);
                    if(royal || resident && role is 1 or 2 or 5 or 8 || !Villager && id is 3 or 4 or 7 or 9)
                    {
                        eyes.Pole(Lid(t,1.22f),Lid(u,1.22f),.00068f,.00068f,mark,4);
                        if(j>=12 && j%2==0)
                          eyes.Pole(Lid(t,1),Lid(t,1)+X(.002f+t*.003f,.003f,.0025f),.00083f,.00015f,ink,4);
                    }
                }
                var pupil=Lid(royal?.443f:.466f,.095f,.0017f);
                float r=resident?student?.0152f:elder?.0084f:.0125f:royal?.0172f:elder?.0061f:id==7?.0101f:id==9?.0126f:.0112f;
                // Iris curves around the surface together with the white.
                // A radial gradient, limbal ring and bright lower half keep
                // the eyes distinct at the ordinary conversation distance.
                for(int row=0;row<=5;row++)
                for(int j=0;j<=20;j++)
                {
                    float t=row/5f,a=j*.1f*PI;
                    float dx=Cos(a)*r*t,dy=Sin(a)*r*t;
                    var surface=S(Abs(pupil.x)+dx,pupil.y+dy,.0128f-.0027f*t*t);
                    var n=X(dx/r*.53f,dy/r*.62f,1).normalized;
                    var c=Color.Lerp(iris,royal?C(0x5ce7e9):id==7?C(0xe78841):pearl,(royal?.39f:.162f)*(1-Sin(a)));
                    c*=.9f-.21f*Sin(a)+.082f*Cos(10*a);
                    int k=pupilMesh.Point(surface,n,row==5?ink:row<=2?C(0x0d0d23):c,1);
                    if(j>0 && row>0)pupilMesh.Quad(k-22,k-21,k,k-1);
                }
                pupilMesh.Oval(pupil+V(-.37f*r,.36f*r,.0057f),V(.223f*r,.211f*r,.0013f),Color.white,8,5);
                pupilMesh.Oval(pupil+V(.285f*r,-.41f*r,.0034f),Vector3.one*(r*.107f),pearl,6,4);
                var browA=S(.017f,royal?.034f:elder?.019f:id==7?.025f:.024f,.002f);
                var browD=S(.074f,royal?.031f:.018f,.001f);
                Strand(browMesh,hairline,elder?.006f:royal?.003f:.0039f,.0005f,
                    browA,S(.031f,royal?.042f:.029f,.003f),S(.053f,royal?.043f:.033f,.007f),browD,13,.64f);
                if(royal || resident && role is 1 or 2 or 8 || id==9 && !Villager)
                {
                    for(int j=0;j<5;j++)
                    {
                        float x=.049f+.0043f*j;
                        m.Oval(S(x,-.032f-.0031f*Cos(7*j+s),.00068f),Vector3.one*((royal?.00113f:.00145f)+.00031f*Cos(j)),Color.Lerp(mark,skin,.21f),6,4);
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
                if(id==7||role==0||role==5||resident&&role==6)
                {
                    var frame=id==7?C(0x492638):gold;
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
                float t=i/16f-1,x=t*(royal?.020f:elder?.032f:.024f);
                float edge=1-t*t;
                float bow=(royal?.0021f:.0031f)+.0012f*Sin(Abs(t)*PI*2);
                float y=-MouthLine+(royal?.0032f:resident?.0038f:.002f)*t*t;
                var p=Cheek(x,y,.004f*edge+.001f);
                int k=m.Point(Cheek(x,y+bow*edge,.002f*edge+.0007f),V(0,.3f,1),lip,.3f);
                m.Point(p,V(0,-.45f,1),Color.Lerp(lip,ink,.35f),.3f);
                if(i>0)m.Quad(k-2,k-1,k+1,k);
                // Coordinates of mouth strip relative to upper margin.
                int a=mouthMesh.Point(p+V(0,MouthLine,.00009f),Vector3.forward,C(0x5c2636));
                mouthMesh.Point(p+V(0,MouthLine-.0022f*edge,.0002f),Vector3.forward,C(0x6b2539));
                mouthMesh.Point(p+V(0,MouthLine-.0044f*edge,.0008f),V(0,.35f,1),Color.Lerp(lip,pearl,.24f),.3f);
                mouthMesh.Point(Cheek(x,y-.0071f*edge,.001f)+V(0,MouthLine,0),V(0,-.7f,1),lip,.3f);
                if(i>0)for(int j=0;j<3;j++)mouthMesh.Quad(a-4+j,a-3+j,a+j+1,a+j);
            }
        }
    }
}
