using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

// Positions for each model are in metres, in its own rest frame (+Z forward).
public static partial class BayCreatures
{
    const float Turn = 2 * PI;
    static Vector3 V(float x, float y, float z) => new Vector3(x,y,z);
    static Transform Child(Transform parent, string name)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        return t;
    }

    // One material and draw per actor. The upper part of the atlas is a set of
    // small shaded paint ramps. The lower part wraps continuously over the animal.
    sealed class Sculpt
    {
        public readonly Transform root;
        public readonly List<Transform> bones = new List<Transform>();
        readonly List<Vector3> points = new List<Vector3>();
        readonly List<Vector2> tex = new List<Vector2>();
        readonly List<BoneWeight> weights = new List<BoneWeight>();
        readonly List<int> indices = new List<int>();
        readonly List<int> paints = new List<int>();
        readonly bool patterned;
        public BoneWeight skin;
        public Sculpt(Transform parent, string name, bool patterned = false)
        {
            root = Child(parent,name);
            this.patterned = patterned;
            Bone("Centre",Vector3.zero);
            Bind(0);
        }

        public int Bone(string name, Vector3 pivot)
        {
            var t = Child(root,name);
            t.localPosition = pivot;
            bones.Add(t);
            return bones.Count - 1;
        }
        public void Bind(int a, int b = 0, float blend = 0)
        {
            blend = Clamp01(blend);
            skin = blend < .5f
                ? new BoneWeight { boneIndex0=a, boneIndex1=b, weight0=1-blend, weight1=blend }
                : new BoneWeight { boneIndex0=b, boneIndex1=a, weight0=blend, weight1=1-blend };
        }
        Vector2 Paint(int rgb, float light)
        {
            int p = paints.IndexOf(rgb);
            if (p<0) { p=paints.Count; paints.Add(rgb); }
            return new Vector2(.01f + .98f*Clamp01(light), (patterned?.5f:0) + (p+.5f)/128);
        }
        void Add(Vector3 point, Vector2 uv)
        {
            points.Add(point);
            tex.Add(uv);
            weights.Add(skin);
        }
        void Quad(int a, int b, int c, int d)
        {
            indices.Add(a); indices.Add(b); indices.Add(c);
            indices.Add(a); indices.Add(c); indices.Add(d);
        }
        // The two edges of a ring share vertices, including at the paint seam.
        public void Ring(Vector3 centre, Vector3 right, Vector3 top, int paint, float light, bool first, int n=20, float spine=-1)
        {
            int start = points.Count;
            for (int j=0; j<n; j++)
            {
                float a = Turn*j/n;
                Vector3 pos=centre + Sin(a)*right + Cos(a)*top;
                Add(pos,spine<0 ? Paint(paint,light) : new Vector2((.5f+1023*spine)/1024, (.5f+255*Abs(2f*j/n-1))/512));
                int k=start+j, next=start+(j+1)%n;
                if (!first) Quad(k-n,k,next,next-n);
            }
        }
        public void Orb(int c, Vector3 centre, float x, float y, float z, int n=16, Quaternion q=default)
        {
            if (q.Equals(default(Quaternion))) q=Quaternion.identity;
            int rows=n/2;
            for (int i=0;i<=rows;i++)
            {
                float a=PI*(i/(float)rows-.5f);
                float w=Max(.0001f,Cos(a));
                Ring(centre + q*V(0,y*Sin(a),0), q*V(x*w,0,0), q*V(0,0,-z*w), c,.52f+.45f*Sin(a), i==0,n);
            }
        }
        public void Tube(int color, float radius, Vector3 a, Vector3 b, float end=-1, int n=10)
        {
            Vector3 d=(b-a).normalized;
            Vector3 x=Vector3.Cross(d,Abs(d.y)>.95f ? Vector3.forward : Vector3.up).normalized;
            Vector3 y=Vector3.Cross(d,x);
            float r=end<0?radius:end;
            Ring(a,x*.0001f,y*.0001f,color,.25f,true,n);
            Ring(a,x*radius,y*radius,color,.4f,false,n);
            Ring(b,x*r,y*r,color,.76f,false,n);
            Ring(b,x*.0001f,y*.0001f,color,.8f,false,n);
        }
        public void Line(int color, float radius, params Vector3[] path)
        {
            Vector3 guide=Abs((path[1]-path[0]).normalized.y)>.9f?Vector3.right:Vector3.up;
            for(int i=0;i<path.Length;i++)
            {
                var d=(path[Min(i+1,path.Length-1)]-path[Max(i-1,0)]).normalized;
                var x=Vector3.Cross(guide,d).normalized;
                guide=Vector3.Cross(d,x);
                Ring(path[i],x*radius,guide*radius,color,.65f,i==0,8);
            }
        }
        public void Face(int color,Vector3 a,Vector3 b,Vector3 c,Vector3 d, float light=.6f)
        {
            int s=points.Count;
            Add(a,Paint(color,light-.08f)); Add(b,Paint(color,light));
            Add(c,Paint(color,light+.1f)); Add(d,Paint(color,light));
            Quad(s,s+1,s+2,s+3);
        }
        public void Box(int c,Vector3 p,float x,float y,float z)
        {
            var a=V(x*.5f,0,0); var b=V(0,y*.5f,0); var d=V(0,0,z*.5f);
            for(int i=-1;i<=1;i+=2)
            {
                Face(c,p+i*a-b-i*d,p+i*a+b-i*d,p+i*a+b+i*d,p+i*a-b+i*d);
                Face(c,p+i*b-a-i*d,p+i*b-a+i*d,p+i*b+a+i*d,p+i*b+a-i*d,.5f+i*.3f);
                Face(c,p+i*d-i*a-b,p+i*d+i*a-b,p+i*d+i*a+b,p+i*d-i*a+b);
            }
        }
        static Color Ink(int c) => new Color(((c>>16)&255)/255f,((c>>8)&255)/255f,(c&255)/255f);
        Texture2D Atlas()
        {
            int width=patterned?1024:32, height=patterned?512:128;
            var image=new Texture2D(width,height,TextureFormat.RGBA32,false) { name=root.name+" paint", wrapMode=TextureWrapMode.Clamp };
            var pixels=new Color32[width*height];
            if(patterned)
                for(int y=0;y<256;y++)
                    for(int x=0;x<1024;x++)
                        pixels[x+y*width]=Hide(x/1023f,y/255f);
            for(int p=0;p<paints.Count;p++)
                for(int x=0;x<width;x++)
                {
                    Color color=Ink(paints[p])*(.78f+.32f*x/(width-1));
                    color.a=1;
                    for(int i=0;i<height/128;i++)
                        pixels[x+width*((patterned?256:0)+p*(height/128)+i)]=color;
                }
            image.SetPixels32(pixels);
            image.Apply(false,true);
            return image;
        }
        // A sand-coloured throat, broken gilded chevrons and stippled scales.
        static Color Hide(float u,float v)
        {
            float t=u*(back.Length-1);
            float grain=Mathf.PerlinNoise(85*u,22*v)-.5f;
            float mottling=Mathf.PerlinNoise(25*u,5*v)-.5f;
            float h=v+.065f*grain+.08f*mottling;
            Color hide=Color.Lerp(Ink(0x408C8A),Ink(0x1D6569),(h-.38f)*2);
            hide=Color.Lerp(hide,Ink(0x739348),(h-.83f)*5);
            float boundary=.32f+.055f*Sin(t*.63f)+.12f*Clamp01((t-17)/2);
            float fold=Pow(.5f+.5f*Sin(390*u+3*v),8);
            Color sand=Color.Lerp(Ink(0xF2CA8B),Ink(0xC79261),fold*.52f);
            hide=Color.Lerp(sand,hide,SmoothStep(0,1,(h-boundary)*18));
            if(t<17.8f && v>.4f)
            {
                float arc=(t-6.6f + .075f*grain + .46f*Cos(7*v+.3f) + .2f*v)*1.48f;
                float band=Abs(Repeat(arc+.5f,1)-.5f);
                float width=Clamp01(1-Pow((v-.64f-.045f*Sin(t*5))/.21f,2))*(.15f+.045f*Cos(t*9));
                float opacity=Clamp01(1-Abs(t-7)*.13f)+.18f;
                hide=Color.Lerp(hide,Ink(0xF7C964),Clamp01((width-band)*35)*opacity);
            }
            float spots=SmoothStep(0,1,(grain-.23f)*16)*Clamp01((v-.42f)*6);
            hide=Color.Lerp(hide,Ink(0xFFDC78),spots);
            hide*=1+grain*.17f+mottling*.21f;
            hide.a=1;
            return hide;
        }

        public void Finish(BayCreatureMotion motion,Vector3 extraBounds)
        {
            var mesh=new Mesh { name=root.name };
            if(points.Count>65535) mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(points); mesh.SetUVs(0,tex); mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
            var poses=new Matrix4x4[bones.Count];
            for(int i=0;i<poses.Length;i++)
                poses[i]=Matrix4x4.Translate(-bones[i].localPosition);
            mesh.bindposes=poses; mesh.boneWeights=weights.ToArray();
            var mat=new Material(motion.actor==BayCreatureMotion.Actor.Spirit?Resources.Load<Shader>("BaySpirit"):Shader.Find("Universal Render Pipeline/Lit")) { name=root.name };
            var texture=Atlas();
            mat.SetTexture("_BaseMap",texture);
            mat.SetFloat("_Smoothness",.24f);
            var r=root.gameObject.AddComponent<SkinnedMeshRenderer>();
            r.sharedMesh=mesh;
            r.sharedMaterial=mat;
            r.bones=bones.ToArray(); r.rootBone=root;
            r.quality=SkinQuality.Bone2;
            Bounds b=mesh.bounds;
            b.Expand(extraBounds);
            r.localBounds=b;
            motion.Init(r,mat,mesh,texture);
        }
    }

    // Each section stores forward distance, elevation, half-width, and depth.
    static readonly Vector4[] back =
    {
        new(-9.7f,1.93f,.008f,.008f), new(-9.1f,2.24f,.125f,.13f),
        new(-7.6f,2.63f,.24f,.26f), new(-6.1f,2.86f,.4f,.45f),
        new(-4.7f,3.15f,.64f,.73f), new(-3.5f,3.42f,.94f,1.1f),
        new(-2.3f,3.65f,1.32f,1.63f), new(-1.2f,3.7f,1.55f,1.89f),
        new(-.05f,3.64f,1.62f,1.91f), new(1.1f,3.68f,1.48f,1.73f),
        new(2.06f,3.97f,1.17f,1.44f), new(2.94f,4.69f,.97f,1.1f),
        new(3.58f,5.63f,.8f,.89f), new(4.07f,6.8f,.675f,.76f),
        new(4.51f,8.03f,.55f,.63f), new(4.97f,9.15f,.455f,.54f),
        new(5.55f,9.97f,.405f,.46f), new(6.15f,10.31f,.415f,.43f),
        new(6.62f,10.39f,.53f,.54f), new(7.02f,10.36f,.52f,.50f),
        new(7.46f,10.28f,.43f,.38f), new(7.77f,10.27f,.31f,.315f),
        new(7.91f,10.27f,.005f,.007f)
    };
    static Vector4 CrossSection(float t)
    {
        int i=Clamp(FloorToInt(t),0,back.Length-2);
        Vector4 a=back[Max(i-1,0)], b=back[i], c=back[i+1], d=back[Min(i+2,back.Length-1)];
        float k=t-i;
        return b+.5f*k*(c-a+k*(2*a-5*b+4*c-d+k*(3*(b-c)-a+d)));
    }
    static readonly int[] sides={-1,1};
    static void SpineBind(Sculpt s,float t)
    {
        if (t<3) s.Bind(3,2,t/3);
        else if(t<6) s.Bind(2,1,(t-3)/3);
        else if(t<8) s.Bind(1,0,(t-6)/2);
        else if(t<11) s.Bind(0,4,(t-8)/3);
        else if(t<14) s.Bind(4,5,(t-11)/3);
        else s.Bind(5,6,(t-14)/3);
    }
    const int Sun=0xF8C856, Cream=0xFFEEBC, InkBrown=0x321E21, White=0xFFFDF1, Aqua=0x277978;
    public static Transform Dinosaur(Transform parent,float scale)
    {
        bool calf=scale<.7f;
        var s=new Sculpt(parent,calf?"Fernwake • calf":"Fernwake • matriarch",true);
        var motion=s.root.gameObject.AddComponent<BayCreatureMotion>();
        s.Bone("Haunch",V(0,3.7f,-1));
        s.Bone("Tail",V(0,3.4f,-3.5f));
        s.Bone("Tail tip",V(0,2.8f,-6));
        s.Bone("Withers",V(0,3.7f,1));
        s.Bone("Throat",V(0,5.8f,3.6f));
        s.Bone("Crown",V(0,10.25f,6.2f));
        var random=new System.Random(731);
        for(int i=0;i<=132;i++)
        {
            float t=i/6f;
            Vector4 v=CrossSection(t);
            Vector4 tangent=CrossSection(Min(22,t+.08f))-CrossSection(Max(0,t-.08f));
            var top=V(0,tangent.x,-tangent.y).normalized;
            var centre=V(0,v.y,v.x);
            SpineBind(s,t);
            s.Ring(centre,Vector3.right*v.z,top*v.w,0,0,i==0,44,t/22);
        }
        // Ring joins the preceding 44 vertices. Finish the skin before adding
        // the little scales so they cannot become part of the next cross section.
        for(int i=12;i<=105;i++)
        {
            float t=i/6f;
            Vector4 v=CrossSection(t);
            Vector4 tangent=CrossSection(t+.08f)-CrossSection(t-.08f);
            var top=V(0,tangent.x,-tangent.y).normalized;
            var centre=V(0,v.y,v.x);
            SpineBind(s,t);
            float size=(.063f+.095f*Exp(-.1f*(t-7)*(t-7)))*Clamp01(t-1.5f);
            Quaternion q=Quaternion.LookRotation(V(0,tangent.y,tangent.x),top);
            s.Orb(i%4==0?Sun:0x9FAF4C,centre+top*v.w,size*.78f,size*.72f,size*1.2f,8,q);
            if(i%2==1) continue;
            foreach(int sign in sides)
            {
                float angle=.21f+(float)random.NextDouble()*.63f;
                Vector3 p=centre+Cos(angle)*top*v.w+V(sign*v.z*Sin(angle),0,0);
                float r=size*(float)(.25+.4*random.NextDouble());
                s.Orb(i%6==0?0xF5D16A:0x75A772,p,r,r,r*1.35f,8,q);
            }
        }
        // Wrapping muzzle, curved lip and forward-looking, amber-ringed eyes.
        s.Bind(6);
        s.Orb(0xF4CE93,V(0,10.11f,7.29f),.47f,.275f,.62f,24);
        foreach(int sign in sides)
        {
            Vector3 eye=V(.486f*sign,10.52f,6.91f);
            s.Orb(Aqua,eye,.117f,.252f,.262f,20);
            s.Orb(0xFDE6A1,eye+V(.046f*sign,0,.016f),.104f,.192f,.187f,20);
            s.Orb(0x94501D,eye+V(.079f*sign,0,.027f),.093f,.161f,.159f,20);
            s.Orb(0x191B24,eye+V(.116f*sign,-.002f,.05f),.078f,.14f,.126f,20);
            s.Orb(White,eye+V(.184f*sign,.062f,.08f),.032f,.04f,.038f,12);
            s.Orb(InkBrown,V(.256f*sign,10.437f,7.737f),.056f,.052f,.086f,12);
            s.Line(0x6E412F,.018f,V(sign*.506f,10.211f,7.02f),V(sign*.476f,10.159f,7.27f),
                V(sign*.435f,10.144f,7.51f),V(sign*.31f,10.149f,7.75f),
                V(sign*.2f,10.153f,7.85f),V(0,10.165f,7.897f));
            for(int j=0;j<3;j++)
                s.Orb(Sun,V(sign*(.524f-.041f*j),10.46f+.04f*j,6.58f-.113f*j),.036f,.037f,.046f,10);
        }
        foreach(int front in sides)
            foreach(int sign in sides) DinosaurLeg(s,front,sign);
        s.root.localScale=Vector3.one*scale;
        s.Finish(motion,V(4,3,3));
        return s.root;
    }

    static void DinosaurLeg(Sculpt s,int front,int sign)
    {
        bool hind=front<0;
        float x=sign*(hind?1.03f:.98f), z=hind?-1.54f:1.59f;
        int thigh=s.Bone("Upper leg",V(x,3.68f,z));
        int joint=s.Bone(hind?"Knee":"Elbow",V(x,1.82f,z));
        int foot=s.Bone("Foot",V(x,0,z));
        int foam=s.Bone("Wash",V(x,0,z));
        float r=hind?1.08f:.95f;
        float bend=hind?1:-1;
        void Section(float y,float dz,float width,float depth,int color,float light,bool first=false)
        {
            if(y<1.65f) s.Bind(foot,joint,(y-.55f)/1.1f);
            else if(y<3.48f) s.Bind(joint,thigh,(y-1.65f)/1.83f);
            else s.Bind(thigh,0,(y-3.48f)/.9f);
            s.Ring(V(x*(1.1f-.032f*y),y,z+dz),V(r*width,0,0),V(0,0,-r*depth),color,light,first,28);
        }
        Section(.02f,0,.03f,.03f,0x544E44,.2f,true);
        Section(.025f,.03f,.55f,.6f,0x776645,.3f);
        Section(.15f,.03f,.63f,.7f,0x938869,.4f);
        Section(.32f,.03f,.62f,.69f,0x938869,.63f);
        Section(.56f,-.04f,.54f,.56f,0x6B8A76,.52f);
        Section(.84f,-.095f*bend,.525f,.54f,0x6B8A76,.48f);
        Section(1.18f,-.03f*bend,.525f,.54f,0x5F907F,.6f);
        Section(1.67f,.21f*bend,.6f,.63f,0x598A79,.65f);
        Section(1.89f,.25f*bend,.645f,.67f,0x588C7C,.7f);
        Section(2.13f,.25f*bend,.63f,.665f,0x49837C,.58f);
        Section(2.49f,.19f*bend,.65f,.73f,0x49837C,.65f);
        Section(2.98f,.11f*bend,.72f,.87f,0x41857D,.7f);
        Section(3.52f,0,.77f,.93f,0x408780,.59f);
        Section(3.97f,0,.7f,.89f,0x327C75,.71f);
        Section(4.33f,0,.55f,.7f,0x317373,.8f);
        Section(4.56f,0,.35f,.5f,0x316D70,.85f);
        Section(4.7f,0,.01f,.03f,0x316D70,.9f);
        s.Bind(foot);
        for(int i=-1;i<=1;i++)
            s.Orb(0xD6B47E,V(x*1.1f+i*.335f*r,.212f,z+(.673f-Abs(i)*.12f)*r),.18f*r,.18f,.15f*r);
        s.Bind(thigh,0,.35f);
        for(int i=0;i<3;i++)
        {
            Vector3 p=V(x*.98f+sign*r*(.712f-.04f*i),3.75f+.16f*i,z+(.41f-.31f*i));
            s.Orb(0xF1C16D,p,.068f,.088f+.025f*i,.105f+.025f*i,12);
        }
        s.Bind(foam);
        for(int i=0;i<44;i++)
        {
            float a=i*Turn/44;
            Vector3 dir=V(Sin(a),0,Cos(a));
            if(i%6!=0)
            {
                float radius=.87f+.08f*Sin(5*a);
                Vector3 next=V(Sin(a+.147f),0,Cos(a+.147f));
                float nextRadius=.87f+.08f*Sin(5*(a+.147f));
                var p=V(x,0,z);
                s.Face(0xDFFFF5,p+dir*radius,p+next*nextRadius,p+next*(nextRadius-.09f),p+dir*(radius-.066f),.95f);
            }
            if(i%3==0) s.Orb(0xEEFFF8,V(x,0,z)+dir*(.67f+.105f*Sin(7*a)),.1f,.085f+.07f*Cos(a*3),.114f,8);
        }
    }

    public static Transform Otter(Transform parent)
    {
        var s=new Sculpt(parent,"Dockmaster");
        var motion=s.root.gameObject.AddComponent<BayCreatureMotion>();
        motion.actor=BayCreatureMotion.Actor.Otter;
        const int fur=0x905136, chocolate=0x633729, chin=0xFFCF91, apron=0x37546E, leather=0xBA6831;
        int body=s.Bone("Breath",V(0,.25f,0));
        int head=s.Bone("Look",V(0,.96f,0));
        int blink=s.Bone("Blink",V(0,1.266f,.22f));
        int tail=s.Bone("Rudder",V(0,.28f,-.14f));
        foreach(int side in sides)
        {
            s.Orb(fur,V(.151f*side,.195f,0),.122f,.192f,.128f);
            s.Orb(chocolate,V(.155f*side,.068f,.068f),.129f,.07f,.172f);
            for(int toe=-1;toe<=1;toe++)
                s.Orb(0x72422E,V(.155f*side+.059f*toe,.054f,.203f),.041f,.045f,.056f,12);
        }
        s.Bind(tail);
        s.Orb(fur,V(0,.21f,-.34f),.144f,.12f,.32f,20,Quaternion.Euler(-17,0,0));
        s.Orb(chocolate,V(0,.09f,-.606f),.093f,.073f,.211f,16,Quaternion.Euler(-7,0,0));
        s.Bind(body);
        s.Orb(fur,V(0,.493f,0),.311f,.403f,.274f,28);
        s.Orb(Cream,V(0,.748f,0),.318f,.331f,.27f,28);
        s.Orb(chin,V(0,.994f,.026f),.22f,.23f,.201f,24);
        void Hem(float y,float width,float depth,int color,float light,bool first=false) =>
            s.Ring(V(0,y,.015f),V(width,0,0),V(0,0,-depth),color,light,first,36);
        Hem(.22f,.294f,.257f,apron,.23f,true);
        Hem(.238f,.344f,.293f,apron,.42f);
        Hem(.26f,.348f,.297f,apron,.85f);
        Hem(.284f,.343f,.293f,apron,.58f);
        Hem(.452f,.338f,.292f,apron,.8f);
        Hem(.635f,.329f,.28f,apron,.74f);
        Hem(.68f,.318f,.274f,apron,.5f);
        Hem(.68f,.333f,.284f,leather,.5f,true);
        Hem(.72f,.33f,.281f,leather,.9f);
        s.Box(apron,V(0,.786f,.252f),.384f,.168f,.064f);
        s.Box(0x55748C,V(0,.857f,.286f),.382f,.017f,.008f);
        s.Box(0x2A425C,V(0,.47f,.303f),.266f,.164f,.027f);
        s.Box(0x55748C,V(0,.546f,.321f),.273f,.021f,.013f);
        s.Orb(Sun,V(0,.7f,.305f),.055f,.036f,.024f);
        s.Line(leather,.016f,V(0,.698f,.326f),V(.035f,.631f,.331f),V(.026f,.558f,.34f));
        s.Line(leather,.014f,V(0,.698f,.326f),V(-.049f,.657f,.345f),V(-.058f,.61f,.347f));
        foreach(int side in sides)
        {
            float a=side;
            s.Line(apron,.034f,V(.137f*a,.84f,.254f),V(.161f*a,.957f,.191f),
                V(.191f*a,1.026f,.046f),V(.18f*a,1.002f,-.131f),V(.15f*a,.856f,-.237f),V(.121f*a,.69f,-.261f));
            s.Orb(Sun,V(.144f*a,.819f,.286f),.025f,.025f,.014f,12);
            s.Orb(Cream,V(.294f*a,.854f,0),.107f,.164f,.128f,20,Quaternion.Euler(0,0,36*a));
            s.Tube(0xE2AC76,.119f,V(.354f*a,.79f,.042f),V(.372f*a,.763f,.052f),.12f,20);
            s.Orb(fur,V(.36f*a,.699f,.121f),.09f,.095f,.155f,20,Quaternion.Euler(21,-18*a,0));
            s.Orb(chocolate,V(.3f*a,.646f,.223f),.091f,.091f,.09f);
            for(int j=0;j<3;j++)
                s.Orb(chocolate,V(.263f*a+.037f*j*a,.615f,.277f),.027f,.048f,.03f,12);
        }
        s.Bind(head);
        s.Orb(fur,V(0,1.19f,0),.341f,.292f,.282f,32);
        s.Orb(chin,V(0,1.104f,.087f),.295f,.18f,.246f,28);
        foreach(int side in sides)
        {
            float a=side;
            s.Orb(chocolate,V(.296f*a,1.32f,-.03f),.084f,.083f,.057f);
            s.Orb(0xD98164,V(.303f*a,1.32f,.004f),.052f,.054f,.031f);
            s.Orb(0xFFDBA3,V(.086f*a,1.16f,.261f),.137f,.099f,.108f,24);
            s.Orb(0xE99765,V(.224f*a,1.176f,.204f),.051f,.026f,.029f);
            s.Orb(0x663422,V(.157f*a,1.351f,.205f),.059f,.015f,.018f,12,Quaternion.Euler(0,0,-a*13));
            s.Line(chocolate,.008f,V(0,1.183f,.346f),V(.018f*a,1.127f,.348f),
                V(.06f*a,1.103f,.351f),V(.103f*a,1.107f,.352f),V(.133f*a,1.122f,.356f));
            for(int j=0;j<3;j++)
            {
                float y=1.181f-j*.026f;
                s.Orb(0xA06942,V((.114f+j*.012f)*a,y,.363f-j*.006f),.006f,.006f,.005f,8);
                s.Line(Cream,.0034f,V(.164f*a,y,.331f),V(.289f*a,y+.023f-j*.025f,.35f),
                    V((.418f-j*.026f)*a,y+.037f-j*.049f,.326f));
            }
            s.Bind(blink);
            s.Orb(0x42231A,V(.151f*a,1.268f,.235f),.048f,.058f,.036f,20);
            s.Orb(0x181622,V(.148f*a,1.272f,.252f),.036f,.045f,.031f);
            s.Orb(White,V(.138f*a,1.292f,.279f),.012f,.013f,.008f,12);
            s.Bind(head);
        }
        s.Orb(InkBrown,V(0,1.221f,.342f),.083f,.053f,.055f,20);
        s.Orb(0xD79C79,V(-.013f,1.248f,.387f),.03f,.009f,.008f,12);
        s.Finish(motion,V(.55f,.5f,.6f));
        return s.root;
    }

    public static Transform Ferry(Transform parent)
    {
        var s=new Sculpt(parent,"Fernwake ferry");
        var motion=s.root.gameObject.AddComponent<BayCreatureMotion>();
        motion.actor=BayCreatureMotion.Actor.Ferry;
        const int oak=0x925235, mahogany=0x623725, teak=0xC78145, brass=0xE6A648, orange=0xE95024;
        // Bow taper changes gradually from the keel to the sheer.
        Vector3 Hull(float a,float y,float width,float length)
        {
            float x=Sin(a), z=-Cos(a);
            return V(width*Sign(x)*Pow(Abs(x),.72f)*(1-.17f*z),y,length*Sign(z)*Pow(Abs(z),.78f));
        }
        void Strake(int color,float y,float y2,float w,float w2,float l,float l2)
        {
            for(int i=0;i<64;i++)
            {
                float a=i*Turn/64,b=(i+1)*Turn/64;
                s.Face(color,Hull(a,y,w,l),Hull(a,y2,w2,l2),Hull(b,y2,w2,l2),Hull(b,y,w,l));
            }
        }
        Strake(mahogany,-.61f,-.03f,1.16f,1.55f,2.91f,3.21f);
        Strake(Aqua,-.03f,.19f,1.55f,1.66f,3.21f,3.33f);
        Strake(Cream,.19f,.26f,1.66f,1.68f,3.33f,3.36f);
        Strake(Aqua,.26f,.43f,1.68f,1.715f,3.36f,3.41f);
        Strake(oak,.43f,.56f,1.715f,1.74f,3.41f,3.46f);
        Strake(mahogany,.56f,.6f,1.74f,1.78f,3.46f,3.51f);
        Strake(teak,.6f,.69f,1.78f,1.78f,3.51f,3.51f);
        Strake(brass,.69f,.7f,1.78f,1.71f,3.51f,3.45f);
        for(int i=0;i<32;i++)
        {
            float a=i*Turn/64,b=(i+1)*Turn/64;
            s.Face(i%2==0?teak:0xB56C39,Hull(a,.7f,1.71f,3.45f),Hull(-a,.7f,1.71f,3.45f),
                Hull(-b,.7f,1.71f,3.45f),Hull(b,.7f,1.71f,3.45f));
        }
        foreach(int side in sides)
        {
            float x=side*1.39f;
            // Benches and open boarding gaps beside the centre pillars.
            s.Box(mahogany,V(1.085f*side,.843f,-.26f),.35f,.285f,3.55f);
            for(int j=0;j<3;j++)
                s.Box(teak,V(side*(.894f+j*.185f),1.011f,-.26f),.179f,.081f,3.64f);
            for(int j=-1;j<=1;j++)
            {
                float z=j*1.85f-.19f;
                s.Box(oak,V(x,1.813f,z),.123f,2.23f,.123f);
                s.Box(mahogany,V(x,.85f,z),.183f,.302f,.183f);
                s.Box(Aqua,V(x,1.035f,z),.188f,.072f,.188f);
                s.Box(teak,V(x,2.695f,z),.185f,.115f,.185f);
                s.Tube(oak,.061f,V(x,2.395f,z),V(x-side*.47f,2.92f,z),.051f,8);
                s.Tube(oak,.056f,V(x,2.437f,z),V(x,2.88f,z+(j>0?-.402f:.402f)),.057f,8);
                s.Orb(brass,V(x+side*.071f,1.25f,z),.022f,.043f,.043f,10);
                if(side==-1) s.Box(oak,V(0,2.886f,z),2.88f,.12f,.119f);
            }
            s.Box(mahogany,V(x,2.817f,-.19f),.147f,.126f,4.39f);
            s.Box(oak,V(x,1.319f,-1.118f),.113f,.111f,1.95f);
            s.Box(oak,V(x,1.319f,1.333f),.113f,.111f,.795f);
            for(int j=0;j<4;j++) s.Box(oak,V(x,.974f,-.59f-.36f*j),.072f,.55f,.072f);
            s.Box(oak,V(x,1.018f,.961f),.095f,.645f,.095f);
            // Wrapped orange buoy, with a rope between the four bands.
            Vector3 centre=V(side*1.592f,1.039f,-1.242f);
            for(int j=0;j<48;j++)
            {
                int c=(j+2)%12<4?White:orange;
                for(int k=j;k<=j+1;k++)
                {
                    float a=k*Turn/48;
                    var d=V(0,Cos(a),Sin(a));
                    s.Ring(centre+d*.353f,Vector3.right*.112f,d*.112f,c,.7f,k==j,12);
                }
                float a0=j*Turn/48,a1=(j+1)*Turn/48;
                Vector3 Rope(float a)=>centre+V(0,Cos(a),Sin(a))*(.47f+.027f*Sin(4*a));
                s.Tube(Cream,.013f,Rope(a0),Rope(a1),.013f,6);
            }
            for(int i=0;i<2;i++)
            {
                Vector3 basePoint=V(.78f*side,.7f,i==0?-2.792f:2.434f);
                s.Tube(mahogany,.107f,basePoint,basePoint+Vector3.up*.43f);
                s.Tube(brass,.118f,basePoint+Vector3.up*.403f,basePoint+Vector3.up*.481f);
                for(int j=0;j<3;j++)
                    s.Tube(Cream,.12f,basePoint+Vector3.up*(.21f+j*.055f),basePoint+Vector3.up*(.252f+j*.055f));
            }
        }
        // Woven curved canopy, striped across the beam, scalloped along the eaves.
        Vector3 Canopy(float x,float z) => V(x,3.257f-.118f*x*x-.033f*z*z,z-.19f);
        for(int i=0;i<14;i++)
        {
            int c=i%2==1?0x318F89:0xFFE6AA;
            float z0=(i-7)*.33f,z1=z0+.33f;
            for(int j=-8;j<8;j++)
            {
                float x0=j*.22f,x1=x0+.22f;
                var a=Canopy(x0,z0); var b=Canopy(x0,z1); var d=Canopy(x1,z0); var e=Canopy(x1,z1);
                s.Face(c,a,b,e,d,.86f);
                s.Face(c,d,e,b,a,.35f);
                if(i==0 || i==13)
                {
                    var u=i==0?a:b; var v=i==0?d:e;
                    var drop=Vector3.down*.147f;
                    s.Face(c,u,v,v+drop,u+drop);
                    s.Face(c,v,u,u+drop,v+drop);
                }
            }
            foreach(int side in sides)
            {
                for(int j=0;j<6;j++)
                {
                    var a=Canopy(side*1.76f,z0+j*.055f);
                    var b=Canopy(side*1.76f,z0+(j+1)*.055f);
                    var d=a-Vector3.up*(.115f+.087f*Sin(PI*j/6));
                    var e=b-Vector3.up*(.115f+.087f*Sin(PI*(j+1)/6));
                    s.Face(c,a,b,e,d); s.Face(c,b,a,d,e);
                }
            }
        }
        s.Box(oak,V(0,3.261f,-.19f),.15f,.102f,2.06f);
        s.Tube(mahogany,.049f,V(0,3.26f,-.54f),V(0,3.976f,-.54f));
        s.Orb(brass,V(0,3.986f,-.54f),.084f,.08f,.084f);
        var tip=V(0,3.72f,-1.241f);
        s.Face(orange,V(0,3.617f,-.54f),tip,tip,V(0,3.918f,-.54f));
        s.Face(orange,V(0,3.918f,-.54f),tip,tip,V(0,3.617f,-.54f));
        s.Tube(mahogany,.027f,V(0,2.861f,1.665f),V(0,2.699f,1.665f));
        s.Tube(brass,.073f,V(0,2.699f,1.665f),V(0,2.506f,1.665f),.182f,20);
        s.Orb(mahogany,V(0,2.488f,1.665f),.047f,.054f,.047f);
        s.Finish(motion,V(.5f,.5f,.5f));
        return s.root;
    }
}

// Rest-frame offsets drive the skinned models while the world moves their roots.
// Each bone is a direct child of the actor, so steps need no world-space IK target.
public sealed partial class BayCreatureMotion : MonoBehaviour
{
    public enum Actor { Dinosaur, Otter, Ferry, Spirit, Cat }
    public Actor actor;
    Transform[] bones;
    Vector3[] rest;
    Material material;
    Mesh mesh;
    Texture2D texture;
    float phase,stepDistance;
    Vector3 previousRoot;
    bool planted;

    public void Init(SkinnedMeshRenderer rendererComponent, Material paint, Mesh shape, Texture2D image)
    {
        switch(actor){
            case Actor.Cat:
                LivingBody.Attach(transform,new Vector3(0,.21f,0),.116f,.57f).Add(new Vector3(0,.319f,.246f),.106f,.226f);break;
            case Actor.Otter:LivingBody.Attach(transform,new Vector3(0,.689f,0),.313f,1.34f,1);break;
            case Actor.Spirit:
                LivingBody.Attach(transform,new Vector3(0,.67f,0),.337f,1.58f)
                    .Add(new Vector3(0,1.07f,.83f),.242f,.71f,1);break;
            case Actor.Dinosaur:
                var giant=LivingBody.Attach(transform,new Vector3(0,3.59f,-.52f),1.66f,5.76f);
                giant.Add(new Vector3(0,5.27f,3.1f),.86f,2.89f,1);
                giant.Add(new Vector3(0,7.53f,4.32f),.59f,2.47f,1);
                giant.Add(new Vector3(0,9.16f,5.09f),.47f,1.83f,1);
                giant.Add(new Vector3(0,10.29f,6.77f),.511f,2.15f);
                giant.Add(new Vector3(0,2.86f,-5.4f),.476f,4.61f);break;
        }
        bones=rendererComponent.bones;
        rest=new Vector3[bones.Length];
        for(int i=0;i<bones.Length;i++) rest[i]=bones[i].localPosition;
        mesh=shape;
        texture=image;
        material=paint;
        phase=transform.localScale.x<.7f?1.77f:0;
        LateUpdate();
    }

    void OnDestroy()
    {
        if(pawShade)Destroy(pawShade);
        if(pawPaint)Destroy(pawPaint);
        if(mesh) Destroy(mesh);
        if(texture) Destroy(texture);
        if(material) Destroy(material);
    }

    void Pose(int index,Vector3 delta,float pitch=0,float yaw=0,float roll=0)
    {
        bones[index].SetLocalPositionAndRotation(rest[index]+delta,Quaternion.Euler(pitch,yaw,roll));
    }

    void LateUpdate()
    {
        if(bones==null) return;
        float t=Time.time;
        if(actor==Actor.Cat){CatPose(t);return;}
        if(actor==Actor.Spirit){SpiritPose(t);return;}
        if(actor==Actor.Ferry)
        {
            Pose(0,Vector3.up*(.046f*Sin(t*1.66f)),.57f*Sin(t*1.2f),0,.91f*Sin(t*1.43f));
            return;
        }
        if(actor==Actor.Otter)
        {
            var breath=Vector3.up*(.009f*Sin(t*2.68f));
            Pose(1,breath);
            float yaw=10*Sin(.85f*t)+4*Sin(1.57f*t);
            var rotation=Quaternion.Euler(-5+4*Sin(t*1.7f),yaw,3*Sin(t*1.35f));
            bones[2].SetLocalPositionAndRotation(rest[2]+breath,rotation);
            bones[3].SetLocalPositionAndRotation(rest[2]+breath+rotation*(rest[3]-rest[2]),rotation);
            float blink=Clamp01(Abs(Repeat(t,4.15f)-2.5f)*11);
            bones[3].localScale=new Vector3(1,.085f+.915f*blink,1);
            Pose(4,Vector3.zero,0,13*Sin(t*1.63f));
            return;
        }

        float size=Max(.1f,transform.lossyScale.y);
        // The calf takes shorter strides. Advance by actual ground distance
        // so the planted foot moves back at the speed of the root.
        float walked=Vector3.Distance(previousRoot,transform.position);
        if(planted && walked<1)stepDistance+=walked/(size*3);
        previousRoot=transform.position;planted=true;
        float stride=stepDistance+phase;
        float a=stride*2*PI;
        var sway=new Vector3(.083f*Sin(a),-.061f*Cos(2*a),0);
        Pose(0,sway,1.15f*Cos(a),0,-1.6f*Sin(a));
        Pose(1,sway,.9f*Sin(a),-2*Sin(a),0);
        Pose(2,sway+new Vector3(.29f*Sin(1.3f*t),.12f*Sin(a-.7f),0),2*Sin(a-.7f),-9*Sin(1.3f*t-.8f));
        Pose(3,sway+new Vector3(.79f*Sin(1.3f*t-1.2f),.2f*Sin(a-1.4f),0),3*Sin(a-1.4f),-13*Sin(1.3f*t-1.9f));
        Pose(4,sway,1.1f*Cos(a),1.4f*Sin(a));
        float look=Sin(t*.69f+phase);
        Pose(5,sway+new Vector3(.19f*look,.055f*Sin(a),.09f*Cos(a)),2*Cos(a),3*look);
        Pose(6,sway+new Vector3(.45f*look,.16f*Sin(a-.6f),.17f*Cos(a-.6f)),
            3*Cos(a-.8f)+4*Sin(.93f*t),10*look,2.5f*Sin(.85f*t));

        float waterLevel=-transform.position.y/size;
        for(int i=0;i<4;i++)
        {
            int b=7+i*4;
            // Lateral sequence walk. A foot supports the body through 62% of the
            // cycle, then eases forward in the air while the opposite foot bears weight.
            float step=Repeat(stride+(i%2)*.5f+(i>=2?.75f:0),1);
            float swing=Clamp01((step-.62f)/.38f);
            float progress=step<.62f?step/.62f:1-SmoothStep(0,1,swing);
            float lift=Sin(PI*swing);
            float z=(1-2*progress)*.93f;
            var foot=new Vector3(0,.41f*lift,z);
            Pose(b,sway+foot*.11f,-z*7);
            Pose(b+1,sway*.45f+foot*.52f+Vector3.forward*(i<2?.21f:-.24f)*lift,-z*13);
            Pose(b+2,foot,7*lift*Cos(PI*swing));
            float splash=1+.085f*Sin(2*a+i)+.16f*lift;
            Pose(b+3,new Vector3(0,waterLevel+.035f,z*.91f));
            bones[b+3].localScale=new Vector3(splash,1+lift*1.3f,splash);
        }
    }
}
