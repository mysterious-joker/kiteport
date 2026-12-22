using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        // One smooth collision bed under the whole street. The crown of each stone
        // is 4–10 mm proud of the bed. Face normals roll over a softer worn edge.
        static void Flags(BayMesh b,Vector3 center,Quaternion q,float width,float length,bool pavement=false,bool far=false)
        {
            var old=b.surface;
            b.surface=FinishID.Paving;
            var random=new System.Random(17+RoundToInt(center.z*15+center.x*131));
            float Sample()=>(float)random.NextDouble();
            float first=-length*.5f,last=length*.5f;
            int row=0;
            while(first<last-.01f)
            {
                float pitch=far?.79f:pavement?.559f:.398f;
                float end=first+pitch*(.87f+.28f*Sample());
                if(end>last-.54f*pitch)end=last;
                float left=-width*.5f;
                while(left<width*.5f-.01f)
                {
                    float run=(far?1.5f:pavement?.84f:.703f)*(.81f+.38f*Sample());
                    if(left==-width*.5f && (row&1)!=0)run*=.593f;
                    float right=left+run;
                    if(right>width*.5f-.44f*run)right=width*.5f;
                    float x=(left+right)*.5f;
                    float track=Clamp01(1-Abs(x)/1.48f);
                    float crown=.0047f+.004f*(1-Pow(x*2/width,2))+.0017f*Sample();
                    Color color=Color.Lerp(pavement?C(0xc9b9a1):C(0xb69c82),pavement?C(0xead7b7):C(0xd7be99),Sample());
                    color*=.95f+.06f*Sample()+.026f*track;
                    // A few cooler recuts along the worn wheel ruts.
                    if(Sample()<.021f+.05f*track)color=Color.Lerp(color,C(0xbcb2a4),.72f);
                    float inset=.008f-.003f*track+.003f*Sample();
                    float r=(right-left)*.5f-.003f,t=(end-first)*.5f-.003f;
                    var basePoint=center+q*V(x,0,(first+end)*.5f);
                    int root=0;
                    for(int i=0;i<4;i++){
                        int a=i<2?-1:1, h=i==1||i==2?1:-1;
                        float sx=a*(r-.003f*Sample()), sz=h*(t-.002f*Sample());
                        var n=(Vector3.up+q*V(.012f*a,0,.016f*h)).normalized;
                        int k=b.Point(basePoint+q*V(sx-a*inset,crown,sz-h*inset),n,color);
                        if(i==0)root=k;
                        if(!far)b.Point(basePoint+q*V(sx,.0004f,sz),(n+q*V(.36f*a,0,.36f*h)).normalized,color*.819f);
                    }
                    if(far)b.Quad(root,root+1,root+2,root+3);
                    else{
                        b.Quad(root,root+2,root+4,root+6);
                        for(int i=0;i<4;i++){
                            int k=root+2*i,l=root+2*((i+1)%4);
                            b.Quad(k+1,l+1,l,k);
                        }
                    }
                    left=right;
                }
                row++;
                first=end;
            }
            b.surface=old;
        }

        static void Runoff(BayMesh b,int side)
        {
            var old=b.surface;
            b.surface=FinishID.Paving;
            var near=V(side*4.719f,4.055f,-367.11f);
            for(int j=0;j<38;j++)
            {
                var p=near+V(0,0,j+.5f);
                var c=Color.Lerp(C(0x846f57),C(0xafa18c),.5f+.43f*Sin(j*3.71f+side));
                b.Box(p-Up(.011f),V(.324f,.025f,.984f),c);
                b.Box(p+V(.235f*side,.009f,0),V(.184f,.037f,.99f),C(0xc8b297));
                b.Box(p+V(-.18f*side,.001f,0),V(.097f,.017f,.993f),C(0xc1ac8d));
                if(j%6==0){
                    b.surface=FinishID.Iron;
                    b.Box(p,V(.239f,.005f,.48f),C(0x2b2d28));
                    for(int i=-4;i<=4;i++)b.Box(p+V(0,.005f,.047f*i),V(.262f,.009f,.023f),C(0x5f594f));
                    foreach(int s in signs)b.Box(p+V(.114f*s,.006f,0),V(.028f,.009f,.46f),C(0x5f594f));
                    b.surface=FinishID.Paving;
                }
                // Moss lives below the kerb. Keep the traffic line clear.
                if(j%3!=1){
                    b.surface=FinishID.Soil;
                    for(int k=0;k<4;k++){
                        var moss=p+V(side*(.112f+.021f*Cos(k*3)),.002f,.26f+.059f*k);
                        b.Oval(moss,V(.036f,.011f,.055f),C(0x6d743b)*(1+.19f*Sin(j+k)),6,3,.17f);
                    }
                    b.surface=FinishID.Paving;
                }
            }
            b.surface=old;
        }

        static void DressedParapet(BayMesh b,Vector3 edge,float length)
        {
            var old=b.surface;
            b.surface=FinishID.Stone;
            for(int i=0;i<length;i++)
            {
                var p=edge+V(0,0,i+.5f-length*.5f);
                b.Box(p+Up(1.25f),V(.645f,.144f,.986f),C(0xe9d2b2)*(.95f+.036f*Sin(i)));
                for(int j=0;j<3;j++){
                    float shift=j==1?.5f:0;
                    if(j==1 && i==length-1)continue;
                    b.Box(p+V(0,.415f+.305f*j,shift),V(.509f,.292f,.986f),
                        Color.Lerp(C(0xc5a683),C(0xd7c2a2),.5f+.4f*Sin(i*3.488f-j)));
                }
            }
            b.surface=old;
        }
    }
}
