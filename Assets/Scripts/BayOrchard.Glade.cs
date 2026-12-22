using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // This cut is in the shared bed, including the sea chart, ground probes and
    // terrain collider. No second water plane, no overlaid shoreline.
    static float GladeGrade(float x,float z,float h)
    {
        float u=x-546,v=z+768;
        // The channel meanders over the bed. Preserve the graded central
        // swim line and the exact terrain sampled by the browser herd.
        float lateral=Line(Abs(v),3.2f,15);
        float south=v+Sin(.146f*u)*4.1f*lateral;
        float d=Sqrt(u*u+1.19f*south*south)+1.05f*Sin(v*.2f)+1.3f*Sin(.16f*u+.13f*v);
        d+=lateral*(2.36f*Sin(u*.24f-v*.31f)+1.81f*Cos(u*.54f+v*.136f));
        float bed=-2.45f+.22f*Sin(x*.26f)*Cos(z*.33f);
        float target=Lerp(bed,12,Line(d,16,50));
        // Low tongue of sand protruding from the north bank. The centre
        // channel remains open for the two skimmers and for swimming.
        float radius=Sqrt((x-542)*(x-542)+(z+753)*(z+753));
        float spur=Line(radius,8,14)*Sin(u*.36f)*1.6f;
        target=Max(target,Lerp(.69f,-2.6f,Line(radius+spur,7,13)));
        return Min(h,target);
    }

    sealed partial class CanopyWalk
    {
        readonly BayIsland bay;
        readonly Transform root;
        readonly Material surface, lamp, water;
        readonly System.Random seed=new(760428);
        float Pick(float a,float b)=>Lerp(a,b,(float)seed.NextDouble());
        readonly Color timber=C(0x603a29), oak=C(0x936240), straw=C(0xf5c565), cream=C(0xf8dfac),
            brass=C(0xcb893d), iron=C(0x332d30), leaf=C(0x397753), jade=C(0x285956), rock=C(0x656168);
        static Vector3 Up(float x)=>Vector3.up*x;
        static readonly int[] sides={-1,1};
        BayMesh frame=new(), close=new(), shine=new(), spray=new();
        Transform Batch(BayMesh m,string name,Material mat,bool far=false,bool shadows=true,bool solid=false)
        {
            var obj=m.Scenery(name,root,mat,solid,shadows);
            if(!far)obj.gameObject.layer=6;
            return obj;
        }
        void Flush(string label)
        {
            Batch(frame,label,surface,true);
            Batch(close,label+" • handwork",surface);
            Batch(shine,label+" • lights",lamp,false,false);
            Batch(spray,label+" • water",water,true,false);
            frame=new();close=new();shine=new();spray=new();
        }
        void Solid(Vector3 p,Vector3 size,Quaternion q=default)=>Block(root,p,size,q);
        public CanopyWalk(BayIsland owner,Material glow)
        {
            bay=owner;root=bay.root;surface=bay.OrchardPaint;lamp=glow;
            water=new Material(Resources.Load<Shader>("OrchardFalls"));
            Rowan();Flush("The saddle market");
            Pool();Flush("The rising river");
            TrialRoads();
            SixGardens();
            RainForest();
            MotherCanopy();
            PetalStreet();
            Windbreaks();
        }

        // Use precisely the same diagonal as Continent(), especially for
        // lilies and foot contact on gently sloping sand.
        static Vector3 Soil(float x,float z)
        {
            const float step=184f/40;
            float a=Floor(x/step)*step,b=Floor(z/step)*step;
            float u=(x-a)/step,v=(z-b)/step;
            float y=Height(a,b)*(1-Max(u,v))+Height(a+step,b+step)*Min(u,v);
            y+=(u>v?Height(a+step,b):Height(a,b+step))*Abs(u-v);
            return V(x,y,z);
        }
        void Frond(BayMesh m,Vector3 p,float a,float span,Color c,float lift,float drop)
        {
            var d=Ring(a);var across=Ring(a+PI*.5f);
            m.surface=FinishID.Leaf;
            const int n=9;
            for(int j=0;j<=n;j++)
            {
                float u=j/(float)n;
                var q=p+span*(d*u+Up(lift*u-drop*u*u));
                var normal=(Vector3.up+d*(2*drop*u-lift)).normalized;
                float width=span*(.004f+.214f*Pow(Max(0,Sin(PI*u)),.68f))*(j%3==0?.87f:1);
                var tone=Color.Lerp(c*.52f,c*1.12f,u);
                int k=m.Point(q-across*width+normal*width*.35f,(normal+across*.42f).normalized,tone,u*.56f);
                m.Point(q,normal,tone*1.13f,u*.56f);
                m.Point(q+across*width+normal*width*.37f,(normal-across*.42f).normalized,tone*.86f,u*.56f);
                if(j>0){m.Quad(k-3,k,k+1,k-2);m.Quad(k-2,k+1,k+2,k-1);}
            }
            // Complete the strip before emitting the midrib. Inserting a
            // cylinder between two rows broke the previous-row indices.
            if(span>1.28f){
                var a0=p;
                for(int j=1;j<=4;j++){
                    float u=.195f*j;
                    var a1=p+span*(d*u+Up(lift*u-drop*u*u));
                    m.Pole(a0,a1,span*(.009f-.006f*u),span*(.008f-.007f*u),C(0x9fb85d),4);
                    a0=a1;
                }
            }
        }
        // Seasonally flooded north bank supports low reeds and scrub beneath the flyway.
        static float ReedHeight(Vector3 p,float h)
        {
            float low=Patch(p.x,p.z,492,557,-760,-720,9);
            return Lerp(h,Min(h,Max(4f,(18f-p.y)*.68f)),low);
        }
        void Palm(Vector3 p,float h,int j)
        {
            h=ReedHeight(p,h);
            var d=Ring(j*4.29f);
            var q=p+d*h*.112f+Up(h);
            frame.surface=FinishID.Oak;
            Limb(frame,p-Up(.62f),Vector3.Lerp(p,q,.53f)+d*1.13f,q,.063f*h,.017f*h,C(0x704c3c),10,10);
            if(h>4)Solid(p+Up(h*.5f)+.056f*h*d,V(h*.051f,h,h*.051f),Quaternion.FromToRotation(Vector3.up,q-p));
            for(int k=0;k<13;k++)
            {
                float phase=k*2.4f+j;
                Frond(frame,q,phase,h*Pick(.29f,.47f),k==12||j%7==0?C(0xd57737):
                    Color.Lerp(jade,C(0xbcc757),Pick(.04f,.78f)),Pick(1.02f,1.55f),1.86f-k*.081f);
            }
            for(int k=0;k<5;k++)
            {
                var branch=Ring(k*2.4f+j);
                var knee=p+branch*h*.082f+Up(h*.111f);
                var toe=p+branch*h*.176f;
                Limb(frame,p+Up(h*.184f),knee,Soil(toe.x,toe.z)-Up(.28f),h*.031f,.08f,C(0x4f3930),5,6);
            }
        }
        void Ginger(Vector3 p,float height,int j)
        {
            for(int k=0;k<7;k++)
                Frond(close,p,k*2.4f+j,height*Pick(.5f,.97f),k==6?C(0xe58232):leaf*Pick(.64f,1.36f),1.18f+k*.18f,1.24f);
            var axis=Up(height*.97f)+Ring(j*2.41f)*.21f;
            close.Pole(p,p+axis*1.32f,.015f,.009f,jade,5);
            for(int k=0;k<10;k++)
            {
                var q=p+axis*(.78f+k*.046f);
                var point=q+(.163f-k*.009f)*Ring(k*2.37f)+Up(.157f);
                var c=Color.Lerp(C(0xb61f16),C(0xff9424),k*.104f);
                close.Pole(q,point,.053f,.007f,c,5,C(0xffca67));
                if(k==9)shine.Oval(point,Vector3.one*.032f,C(0xffed7c),5,3);
            }
        }

        // One mesh carries narrow falling ribbons, soft spray fans and
        // horizontal pools. UV.z selects the flow in OrchardFalls.
        void Cloth(Vector3 a,Vector3 b,Vector3 width,Color tone,int mode)
        {
            spray.surface=(FinishID)mode;
            int k=spray.Point(a-width,Vector3.up,tone,new Vector2(0,0),Vector3.right);
            spray.Point(a+width,Vector3.up,tone,new Vector2(1,0),Vector3.right);
            spray.Point(b+width,Vector3.up,tone,new Vector2(1,1),Vector3.right);
            spray.Point(b-width,Vector3.up,tone,new Vector2(0,1),Vector3.right);
            spray.Quad(k,k+1,k+2,k+3);
        }
        void Cascade(Vector3 spring,Vector3 toe,Vector3 width)
        {
            Cloth(spring,toe,width,C(0xa6e7d6),1);
            for(int k=0;k<6;k++)
            {
                var off=width*Pick(-.83f,.83f)+Ring(1.7f*k)*.091f;
                Cloth(spring+off,toe+off,Pick(.035f,.143f)*width,cream,1);
                var breeze=Ring(1.28f*k);
                Cloth(toe+off-Up(.62f),toe+off+Up(.6f+width.magnitude*.46f)+breeze*.47f,breeze*(width.magnitude+.34f),C(0xccffff),2);
            }
        }
    }
}
