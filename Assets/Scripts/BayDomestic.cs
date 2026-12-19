using UnityEngine;
using static UnityEngine.Mathf;

// Single skinned coat. Local +Z is the nose. Rest origin is the plane
// touching the four paw pads, not a volume centre or a levitation offset.
public static partial class BayCreatures
{
    public static BayCreatureMotion Cat(Transform parent)
    {
        const int coal=0x352621, cream=0xffeed8, fur=0xca662e, toast=0x81412b, pink=0xdc8370;
        var s=new Sculpt(parent,"Yoru • red tabby");
        var motion=s.root.gameObject.AddComponent<BayCreatureMotion>();
        motion.actor=BayCreatureMotion.Actor.Cat;
        s.Bone("Sacrum",V(0,.218f,-.147f));
        s.Bone("Breast",V(0,.238f,.128f));
        var head=V(0,.312f,.232f);
        s.Bone("Whiskers",head);
        s.Bone("Eyes",head+V(0,.009f,.067f));
        for(int i=0;i<=36;i++)
        {
            float a=i/36f;
            float z=Lerp(-.247f,.21f,a);
            float peak=Pow(Max(.00001f,1-Pow(Abs(2*a-1),3)),.44f);
            float shoulder=1-.15f*Exp(-Pow((a-.55f)*6,2));
            s.Bind(1,2,SmoothStep(0,1,InverseLerp(.25f,.78f,a)));
            s.Ring(V(0,.216f+.028f*a*a,z),Vector3.right*(.085f*shoulder*peak),
                Vector3.up*(.098f*peak),a>.884f?cream:(i%5==1?0xa45331:fur),.76f,i==0,24);
        }
        s.Bind(2,3,.26f);
        s.Tube(cream,.073f,V(0,.219f,.154f),head,.052f,20);
        s.Orb(cream,V(0,.213f,.155f),.07f,.062f,.065f,18);
        s.Bind(3);
        s.Orb(fur,head,.086f,.073f,.077f,28);
        s.Orb(cream,head+V(0,-.035f,.053f),.039f,.022f,.034f);
        for(int side=-1;side<=1;side+=2)
        {
            Vector3 P(float x,float y,float z)=>head+V(side*x,y,z);
            s.Bind(3);
            s.Orb(cream,P(.02f,-.022f,.074f),.026f,.019f,.022f);
            for(int j=0;j<3;j++)
            {
                s.Line(cream,.00087f,P(.033f,-.017f-.007f*j,.087f),P(.067f,-.017f-.009f*j,.094f),P(.117f,-.009f-.013f*j,.078f));
                s.Tube(toast,.0039f,P(.012f*j,.039f,.063f-.002f*j),P(.016f*j,.065f,.02f),.002f);
            }
            s.Tube(toast,.006f,P(.049f,-.029f,.051f),P(.084f,-.011f,.007f),.001f);
            s.Tube(toast,.006f,P(.062f,-.009f,.052f),P(.086f,.001f,.012f),.001f);
            s.Bind(4);
            var eye=P(.035f,.009f,.061f);
            s.Orb(coal,eye,.0203f,.0165f,.014f);
            s.Orb(0x8fc485,eye+V(-side*.002f,0,.003f),.0175f,.0144f,.014f);
            s.Orb(0x1c171c,eye+V(-side*.004f,0,.012f),.008f,.0135f,.007f);
            s.Orb(0xfff9e6,eye+V(-.005f,-.003f,.019f),.0026f,.0027f,.0012f,8);
            s.Orb(0xffffff,eye+V(.001f,.006f,.018f),.0042f,.0042f,.0013f,10);
            var baseEar=P(.05f,.042f,-.012f);
            int ear=s.Bone("Pinna",baseEar);
            s.Bind(ear);
            s.Tube(toast,.037f,baseEar,P(.077f,.12f,-.018f),.0047f,16);
            s.Tube(pink,.026f,baseEar+V(0,.007f,.018f),P(.076f,.109f,-.011f),.002f,12);
        }
        s.Bind(3);
        s.Orb(pink,head+V(0,-.011f,.096f),.013f,.008f,.006f,16);
        s.Line(coal,.001f,head+V(0,-.018f,.096f),head+V(0,-.031f,.094f));
        // Every ring has its own weights. In particular the lifted paw stays
        // connected to the wrist when the cat washes its face.
        void Link(int root,int tip,Vector3 from,Vector3 to,float radius,float end,int paint)
        {
            var direction=(to-from).normalized;
            var side=Vector3.right;
            var outwards=Vector3.Cross(direction,side);
            for(int j=0;j<=6;j++)
            {
                float u=j/6f;
                float r=Lerp(radius,end,u)*(1+.049f*Sin(PI*u));
                s.Bind(root,tip,u);
                s.Ring(Vector3.Lerp(from,to,u),side*r,outwards*r,paint,Lerp(.78f,.4f,u),j==0,14);
            }
        }
        for(int leg=0;leg<4;leg++)
        {
            float x=(leg%2==0?-.047f:.047f);
            bool fore=leg<2;
            var top=V(x,fore?.232f:.221f,fore?.137f:-.147f);
            var joint=V(x,fore?.103f:.087f,fore?.123f:-.211f);
            var paw=V(x,.021f,fore?.171f:-.126f);
            int a=s.Bone("Shoulder",top),b=s.Bone("Hock",joint),c=s.Bone("Pad",paw);
            s.Bind(a,fore?2:1,.47f);
            s.Orb(fur,top,.044f,.076f,.067f);
            Link(a,b,top,joint,fore?.039f:.052f,.023f,fur);
            s.Bind(b);
            s.Orb(toast,joint,.024f,.026f,.024f);
            Link(b,c,joint,paw-Vector3.forward*.016f,.021f,.017f,cream);
            s.Bind(c);
            s.Orb(cream,paw,.025f,.021f,.035f,14);
            for(int j=-1;j<=1;j++)s.Orb(cream,paw+V(.013f*j,-.006f,.022f-Abs(j)*.004f),.01f,.014f,.015f,8);
        }

        for(int j=0;j<=11;j++)
        {
            var point=V(0,.25f,-.206f-j*.035f);
            int bone=s.Bone("Brush "+j,point);
            float r=.023f-.008f*j/11;
            s.Bind(bone);
            s.Ring(point,Vector3.left*r,Vector3.up*r,j>9?cream:(j%3==1?toast:fur),.81f,j==0,12);
            if(j==11)s.Orb(cream,point,r,r,r,12);
        }
        s.Finish(motion,Vector3.one*1.36f);
        motion.PreparePawShade();
        return motion;
    }
}

public sealed partial class BayCreatureMotion
{
    float travel,lookAt,still,catPace;
    Mesh pawShade;
    Material pawPaint;
    Vector3[] quads;
    static Vector3 Corner(int i)=>new Vector3(i==1||i==2?1:-1,0,i<2?-1:1);
    public void PreparePawShade()
    {
        var m=new BayMesh();
        for(int n=0;n<5;n++)
        {
            for(int j=0;j<4;j++)
            {
                var d=Corner(j);
                m.Point(d,new Vector3(d.x,d.z,0),Color.black,n==4?.32f:.59f);
            }
            int k=4*n;
            m.Quad(k,k+1,k+2,k+3);
        }
        pawPaint=new Material(Resources.Load<Shader>("PawShade"));
        pawShade=m.Finish("Soft pad contact",transform,pawPaint,false,false).GetComponent<MeshFilter>().sharedMesh;
        pawShade.MarkDynamic();
        quads=new Vector3[20];
        CatPose(Time.time);
    }

    void Pad(int n,Vector3 at,float lift)
    {
        if(!pawShade)return;
        float f=Clamp01(1-lift*14);
        Vector3 normal=Vector3.up;
        if(Physics.Raycast(transform.TransformPoint(at)+Vector3.up*.15f,Vector3.down,out var hit,.31f,
            1|(1<<3)|(1<<6),QueryTriggerInteraction.Ignore))normal=transform.InverseTransformDirection(hit.normal);
        var q=Quaternion.FromToRotation(Vector3.up,normal);
        var r=n==4?new Vector3(.173f,0,.305f):new Vector3(.052f,0,.071f);
        for(int j=0;j<4;j++)
            quads[4*n+j]=at+Vector3.up*.007f+q*Vector3.Scale(Corner(j),r)*f;
    }
    static float Under(Vector3 p)
    {
        return Physics.Raycast(p+Vector3.up*.395f,Vector3.down,out var hit,.92f,
            1|(1<<3)|(1<<6),QueryTriggerInteraction.Ignore)?hit.point.y:p.y;
    }

    public void TrackCat(float speed,float angle,float dt)
    {
        var p=transform.position;
        p.y=Under(p);
        transform.position=p;
        travel=Repeat(travel+speed*dt*(2*PI/.57f),2*PI);
        catPace=MoveTowards(catPace,Clamp01(speed*1.24f),dt*8);
        lookAt=MoveTowardsAngle(lookAt,Clamp(Mathf.DeltaAngle(0,angle),-49,49),dt*132f);
        still=catPace>.05f?0:Repeat(still+dt,28);
    }

    public float PadSpread()
    {
        float maximum=0;
        for(int j=9;j<=18;j+=3)maximum=Max(maximum,Abs(bones[j].localPosition.y-.021f));
        return maximum;
    }

    public float PawError()
    {
        float e=0;
        for(int j=9;j<=18;j+=3)
        {
            var p=bones[j].position-Vector3.up*.021f;
            e=Max(e,Abs(Under(p)-p.y));
        }
        return e;
    }

    public void CatPose(float t)
    {
        float Rest(float a,float b)=>SmoothStep(0,1,still-a)*SmoothStep(0,1,b-still);
        float sit=Rest(.51f,12),wash=Rest(4.34f,10),stretch=Rest(12,16),curl=Rest(16.5f,27.8f);
        float lick=wash*(.5f+.5f*Sin(t*6));
        float lift=catPace*Cos(2*travel);
        var hip=new Vector3(0,.005f*lift-.112f*sit-.114f*curl+.019f*stretch,.06f*sit);
        var chest=new Vector3(0,-.006f*lift+.021f*sit-.131f*curl-.102f*stretch+.003f*Sin(3*t),-.056f*sit+.026f*stretch);
        var nod=chest+new Vector3(-.029f*wash-.062f*curl,.029f*sit-.075f*wash-.052f*curl-.012f*lick,.038f*stretch-.095f*curl);
        Pose(1,hip,-8*sit,5*catPace*Sin(travel));
        Pose(2,chest,-9*sit+13*stretch,-6*catPace*Sin(travel));
        Pose(3,nod,42*wash+14*lick+17*curl-8+2*Sin(t),lookAt*(1-wash-curl)-93*curl-12*wash,12*wash-23*curl);
        var h=bones[3];
        void Attach(int i,Quaternion q)
        {
            bones[i].SetLocalPositionAndRotation(h.localPosition+h.localRotation*(rest[i]-rest[3]),h.localRotation*q);
        }
        Attach(4,Quaternion.identity);
        bones[4].localScale=new Vector3(1,Lerp(1,.058f,Max(curl,Clamp01(1-17*Abs(Repeat(t,3.76f)-.28f)))),1);
        for(int i=5;i<=6;i++)Attach(i,Quaternion.Euler(0,(i==5?1:-1)*(4+18*Pow(Max(0,Sin(t*2+i)),15)),0));
        for(int k=0;k<4;k++)
        {
            int a=7+k*3;
            bool front=k<2;
            float step=travel+PI*(k%2)+(front?0:.84f*PI);
            var baseOffset=front?chest:hip;
            var paw=rest[a+2]+Vector3.forward*(.128f*catPace*Cos(step)+(front?.12f*stretch-.05f*sit:.137f*sit)+.05f*curl*(front?-1:1));
            var sample=transform.TransformPoint(paw);
            float ground=Clamp(Under(sample)-transform.position.y,-.26f,.26f);
            float elevation=.051f*catPace*Max(0,-Sin(step));
            paw.y=.021f+ground+elevation;
            Pad(k,new Vector3(paw.x,ground,paw.z),elevation+(k==0?.148f*wash:0));
            if(k==0)paw+=new Vector3(.001f,.148f,.124f)*wash;
            var offset=paw-rest[a+2];
            var joint=Vector3.Lerp(baseOffset,offset,.66f)+Vector3.forward*(front?-.023f:.027f)*catPace*Sin(step);
            if(k==0)joint+=new Vector3(-.013f,-.042f,-.026f)*wash;
            Pose(a,baseOffset);
            Pose(a+1,joint);
            Pose(a+2,offset);
        }
        if(pawShade)
        {
            Pad(4,Vector3.zero,0);
            pawShade.SetVertices(quads);
        }
        var p=rest[19]+hip;
        var dir=Vector3.back;
        for(int i=19;i<=30;i++)
        {
            float f=(i-19)/11f;
            float angle=Lerp(1.1f+1.58f*Sin(2.75f*f),-.71f+.87f*f,Max(sit,curl));
            float sweep=Sin(t*2.73f-3*f)*(.26f+.24f*f)+Max(sit,curl)*f*2.74f;
            sweep=Lerp(sweep,-3.14f*(1-Exp(-4*f)),curl);
            dir=new Vector3(Sin(sweep)*Cos(angle),Sin(angle),-Cos(angle)*Cos(sweep));
            bones[i].SetLocalPositionAndRotation(p,Quaternion.FromToRotation(Vector3.back,dir));
            p+=dir*.035f;
        }
    }
}
