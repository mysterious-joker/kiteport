using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    Material cameoPaint;
    Material Cameo=>cameoPaint?cameoPaint:cameoPaint=new Material(Resources.Load<Shader>("Cameo"));

    enum GuildFace { None, Mael, Soraya }
    sealed partial class Figure
    {
        readonly BayMesh pupilMesh=new(),mouthMesh=new(),browMesh=new();
        readonly Transform pupils,mouth,brows;
        readonly int role;
        readonly GuildFace keeper;
        readonly bool royal;
        readonly Material finish;
        float openness;
        bool Villager=>role>=0;
        bool Young=>student||royal;
        bool StrongJaw=>keeper!=GuildFace.Soraya && !Young && (Villager?role is 0 or 3 or 6 or 7:id is 2 or 5 or 6);
        float Identity=>keeper==GuildFace.Mael?1.61f:keeper==GuildFace.Soraya?5.27f:Villager?role*2.57f+(traveller?1.37f:resident?.79f:.18f):id*1.21f;
        // One anatomical space for the skin, the socket, eyelid contact and the lip seam.
        // Measurements in metres before the final costume/age scale. The origin is at eye height.
        float Chin=>keeper==GuildFace.Mael?.127f:keeper==GuildFace.Soraya?.118f:Young?.096f:elder?.132f:Villager?.120f+.007f*Cos(Identity):id switch{
            2=>.109f,3=>.12f,4=>.118f,6=>.13f,7=>.124f,9=>.119f,_=>.122f};
        float Forehead=>Young?.139f:.132f;
        float MouthLine=>Young?.0545f:Chin*.558f;
        float CheekWidth=>keeper==GuildFace.Mael?.081f:keeper==GuildFace.Soraya?.088f:Young?.091f:Villager?.0865f+.005f*Sin(Identity):id switch{
            2=>.091f,3=>.084f,4=>.087f,5=>.089f,6=>.095f,7=>.089f,9=>.085f,_=>.088f};
        float NoseTip=>keeper==GuildFace.Mael?.046f:keeper==GuildFace.Soraya?.042f:Young?.032f:elder?.048f:id==4?.039f:id==7?.043f:.043f+.0035f*Sin(Identity);
        float Socket=>Young?.0368f:.0359f+.0017f*Sin(Identity);
        float LipHalf=>Young?.0217f:elder?.0315f:id==7?.031f:.0263f+.0018f*Cos(Identity*3);
        static float Bump(float x,float y,float w,float h)
        {
            x/=w;y/=h;
            return Exp(-x*x-y*y);
        }
        // The mandibular angle persists below the cheekbone. A rounded, projecting
        // mental eminence returns beneath it. Rear cranium terminates higher at the nape.
        float Width(float y)
        {
            float radius=CheekWidth;
            if(y>=0){
                float u=Clamp01(y/Forehead);
                return radius*Sqrt(Max(.0001f,1-u*u))*(1+.099f*Sin(PI*u)-.037f*Bump(u-.145f,0,.145f,1));
            }
            float t=Clamp01(-y/Chin);
            float jaw=StrongJaw?.073f:Young?.042f:id==4?.149f:.119f+.02f*Cos(Identity);
            float taper=1-jaw*t*t;
            float rounds=(Young?.020f:.013f)*Sin(t*PI*2);
            return radius*(taper+rounds)*Pow(Max(.00001f,1-t*t*(Young?1:t)),Young?.493f:StrongJaw?.47f:.53f);
        }
        float Depth(float x,float y,float c)
        {
            float u=Abs(x), v=Clamp01(-y/Chin);
            float t=Clamp01(y/Forehead);
            float center=-.003f-.023f*t*t+.073f*SmoothStep(0,1,InverseLerp(.57f,1,v));
            if(c<=0)return center+c*.116f*Sqrt(Max(.00001f,1-t*t-v*v));
            float rim=.104f*Sqrt(Max(.0001f,1-t*t));
            // Forward offset of incisors, lower lip hollow and rolled chin.
            float face=rim+.003f*Sin(t*PI*2)-.003f*v-.011f*Pow(v,4)
                +(Young?.0007f:.0035f)*Bump(v-.878f,0,.12f,1)
                -(Young?.00037f:.0013f)*Bump(v-.712f,0,.08f,1)-.019f*Pow(v,20);
            float z=center+(face-center)*Pow(c,.994f+.079f*v);
            float lateral=u-Socket;
            float cheekbone=(Young?.0092f:.005f)*Bump(u-.049f,y+(Young?.031f:.023f),.032f,Young?.034f:.026f);
            float socket=-(elder?.0092f:Young?.004f:.0058f)*Bump(lateral,y-.003f,.022f,.015f);
            float brow=(StrongJaw?.006f:.0038f)*Bump(lateral,y-.02f,.025f,.012f);
            float hollow=(Young?0f:elder?-.0029f:-.0012f)*Bump(u-.061f,y+.057f,.017f,.022f);
            float philtrum=.00136f*Bump(u-.004f,y+MouthLine-.010f,.0027f,.008f);
            float muzzle=(Young?.0051f:.0062f)*Bump(u,y+MouthLine,.033f,.021f)
                -.00123f*Bump(u-LipHalf,y+MouthLine,.006f,.006f);
            float branch=.012f+.51f*Max(0,-y-NoseTip);
            float crease=-(elder?.0032f:Young?.00022f:.00115f)*Bump(u-branch-.005f,y+MouthLine-.007f,.0037f,.019f);
            float bridge=Young?.0077f:elder?.0182f:id==4?.0097f:id==7?.0132f:.0142f+.002f*Cos(Identity);
            float nose=bridge*Bump(u,y+NoseTip*.49f,.009f,.027f)
                +(Young?.0102f:elder?.0201f:id==4?.014f:.0175f)*Bump(u,y+NoseTip,.010f,.0097f)
                +(Young?.0047f:.0084f)*Bump(u-.0124f,y+NoseTip+.0032f,.0061f,.0062f)
                -.0035f*Bump(u-.008f,y+NoseTip+.0074f,.0041f,.0038f);
            float trough=-(elder?.0017f:Young?.00016f:.00075f)*Bump(lateral,y+.0121f+Abs(lateral)*.2f,.023f,.0042f);
            float variation=.0012f*Sin(Identity+3*x)*Bump(x-.045f,y+.038f,.021f,.051f);
            return z+(cheekbone+socket+brow+hollow+philtrum+muzzle+crease+nose+trough+variation)*SmoothStep(0,1,Clamp01(c*2.5f));
        }

        Vector3 Cheek(float x,float y,float lift=0)
        {
            float v=x/Width(y);
            return V(x,y,Depth(x,y,Sqrt(Max(0,1-v*v)))+lift);
        }

        void Face(BayMesh m,BayMesh gaze,BayMesh lit)
        {
            // Cache the surface before computing finite differences. This makes the
            // same nose and orbital topology practical for the rotating street cast.
            int rings=royal?100:resident?68:Villager?48:88;
            int steps=royal?100:resident?74:Villager?56:88;
            int stride=steps+1;
            var grid=new Vector3[(rings+1)*stride];
            for(int i=0;i<=rings;i++)
            {
                float y=Lerp(-Chin+.00002f,Forehead-.00002f,i/(float)rings);
                float width=Width(y);
                for(int j=0;j<=steps;j++)
                {
                    float v=2*PI*j/steps;
                    float a=v-.62f*Sin(v);
                    float x=width*Sin(a);
                    grid[i*stride+j]=V(x,y,Depth(x,y,Cos(a)));
                }
            }
            var blush=Color.Lerp(skin,id==2||aquatic?C(0x50ecdf):C(0xee656b),royal?.285f:.188f);
            var shadow=Color.Lerp(skin,C(0x492430),.59f);
            var lip=Color.Lerp(skin,C(0xaa464e),Young?.59f:StrongJaw?.44f:.68f);
            float mouthY=MouthLine;
            for(int i=0;i<=rings;i++)
            for(int j=0;j<=steps;j++)
            {
                int ix=i*stride+j;
                Vector3 p=grid[ix];
                var a=grid[j==steps?ix-steps+1:ix+1]-grid[j==0?ix+steps-1:ix-1];
                var b=grid[i==rings?ix:ix+stride]-grid[i==0?ix:ix-stride];
                var n=Vector3.Cross(a*100,b*100).normalized;
                float u=Abs(p.x),y=p.y;
                float flush=Bump(u-.049f,y+.032f,.021f,.016f)+.85f*Bump(u,y+NoseTip,.016f,.011f);
                float orbit=Bump(u-Socket,y-.004f,.023f,.012f);
                float fatigue=Bump(u-Socket,y+.011f,.021f,.007f);
                float occlusion=.27f*Bump(u,y+NoseTip+.008f,.016f,.004f)+.155f*Bump(u,y+mouthY+.011f,.019f,.004f);
                var hue=Color.Lerp(skin,blush,flush);
                hue=Color.Lerp(hue,shadow,orbit*(Young?.16f:elder?.61f:.37f)+fatigue*(id==7?.47f:elder?.38f:Young?.06f:.12f)+occlusion);
                hue*=.98f+.018f*n.z-.13f*SmoothStep(0,1,InverseLerp(.047f,.087f,y));
                hue*=1-.27f*SmoothStep(0,1,InverseLerp(.85f,1,-y/Chin));
                int k=m.Point(p,n,hue,.3f);
                if(i>0 && j>0)m.Quad(k-stride-1,k-stride,k,k-1);
            }
            foreach(int s in both)
            {
                Vector3 X(float x,float y,float z)=>V(x*s,y,z);
                Vector3 S(float x,float y,float lift=.001f)=>Cheek(s*x,y,lift);
                // Nostril shadow follows the underside of each sculpted ala.
                for(int i=0;i<=12;i++)
                {
                    float t=i/6f-1,x=.0094f+t*.0035f,y=-NoseTip-.0071f+t*.00096f;
                    int k=m.Point(S(x,y,.00075f),V(0,-.72f,.69f),shadow*.51f,.3f);
                    m.Point(S(x,y-(1-t*t)*.00165f,.00078f),V(0,-.85f,.51f),shadow*.42f,.3f);
                    if(i>0)m.Quad(k-2,k-1,k+1,k);
                }
                // Concha, tragus and the outer folded ridge, inclined toward the skull.
                m.Oval(X(CheekWidth-.001f,-.016f,.006f),V(.0128f,.033f,.016f),skin*.96f,13,9);
                m.Oval(X(CheekWidth+.007f,-.014f,.013f),V(.0048f,.019f,.009f),Color.Lerp(skin,shadow,.59f),11,7);
                Strand(m,skin,.0038f,.0024f,X(CheekWidth+.007f,-.031f,.009f),
                    X(CheekWidth+.025f,.021f,.013f),X(CheekWidth+.009f,.028f,.018f),X(CheekWidth-.002f,.003f,.018f),14);
                if(!elder && !royal && !Villager)
                {
                    m.Pole(X(CheekWidth+.007f,-.041f,.009f),X(CheekWidth+.012f,-.068f,.013f),.0017f,.0011f,gold,6);
                    lit.Oval(X(CheekWidth+.012f,-.068f,.013f),V(.0043f,.007f,.0043f),cloth,8,5);
                }
                if(keeper==GuildFace.Soraya && s==-1)
                    m.Oval(S(.034f,-.036f,.00041f),Vector3.one*.00141f,shadow*.52f,8,5);
                if(keeper==GuildFace.Mael)
                    for(int fleck=0;fleck<6;fleck++)
                        m.Oval(S(.047f+.0031f*fleck,-.023f+.005f*Sin(fleck*1.07f),.00025f),
                            Vector3.one*(.0007f+.00032f*Cos(fleck*2.07f)),Color.Lerp(skin,shadow,.58f),6,4);
                EyeAndBrow(m,gaze,s,shadow);
                if(Young || resident && role is 1 or 2 or 8 || id==9 && !Villager)
                    for(int i=0;i<11;i++){
                        float x=.033f+.029f*(.5f+.5f*Sin(i*3.7f+s*3));
                        float y=-.024f-.014f*(.5f+.5f*Cos(i*1.8f+s));
                        m.Oval(S(x,y,.00021f),Vector3.one*(.00059f+.00033f*Cos(i)),Color.Lerp(shadow,skin,.65f),5,3);
                    }
                if(elder || id==7 || !Villager && id==6)
                {
                    for(int j=0;j<3;j++){
                        float y=.03f+.008f*j;
                        var line=Color.Lerp(shadow,skin,.45f);
                        if(elder)Strand(m,line,.00041f,.0001f,S(0,y),S(.014f,y-.003f,.002f),S(.035f,y,.002f),S(.044f,y-.004f));
                        float u=.0017f*j;
                        Strand(m,line,.00058f,.00006f,S(.051f,-.003f),S(.056f,-u,.0017f),S(.061f,-u*2,.0017f),S(.067f,-u*4));
                    }
                }
                if(id==2||aquatic)
                    for(int j=0;j<4;j++)
                        lit.Oval(S(.041f+j*.008f,-.031f+j*.004f,.001f),Vector3.one*.00155f,jade,7,4);
                if(id==7||role==0||role==5||resident&&role==6)
                {
                    var frame=id==7?C(0x492638):gold;
                    for(int k=0;k<32;k++)
                    {
                        Vector3 Lens(int i)=>X(Socket+.028f*Cos(PI*i/16),.021f*Sin(PI*i/16)-.002f,.118f);
                        m.Pole(Lens(k),Lens(k+1),.00114f,.00114f,frame,6);
                    }
                    m.Pole(X(Socket+.028f,0,.118f),X(.097f,.018f,-.008f),.0017f,.0016f,frame,7);
                    m.Pole(X(Socket-.028f,.005f,.118f),X(0,.01f,.123f),.0014f,.0015f,frame,7);
                }
            }
            LipSeam(m,lip);
        }
    }
}
