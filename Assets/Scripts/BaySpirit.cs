using UnityEngine;
using static UnityEngine.Mathf;

// The guardian shares the dinosaur's ring lofting and weighted bones. Its
// coat uses a small colour atlas and its five tails share one translucent mesh.
public static partial class BayCreatures
{
    const int Velvet=0x28417b, Dusk=0x14224e, Pearl=0xdceaff, Glow=0x3cfff4, Lilac=0xbc95fa;

    public static BayCreatureMotion Spirit(Transform parent)
    {
        var s=new Sculpt(parent,"Flying star • guardian of the cloud register");
        var motion=s.root.gameObject.AddComponent<BayCreatureMotion>();
        motion.actor=BayCreatureMotion.Actor.Spirit;
        int hips=s.Bone("Pelvis",V(0,.72f,-.54f));
        int chest=s.Bone("Withers",V(0,.81f,.48f));
        int head=s.Bone("Atlas",V(0,1.04f,.69f));
        int eyes=s.Bone("Blink",V(0,1.21f,1.1f));
        // Vertebral profile from sacrum through waist, rib cage and neck.
        Vector4[] line={
            new(-.91f,.72f,.018f,.02f),new(-.82f,.72f,.209f,.22f),
            new(-.62f,.72f,.29f,.32f),new(-.41f,.74f,.265f,.27f),
            new(-.21f,.74f,.219f,.226f),new(.05f,.715f,.239f,.276f),
            new(.33f,.712f,.299f,.367f),new(.51f,.752f,.319f,.386f),
            new(.62f,.852f,.291f,.342f),new(.71f,.961f,.249f,.271f),
            new(.82f,1.12f,.193f,.19f),new(.87f,1.17f,.049f,.05f)};
        for(int i=0;i<line.Length;i++)
        {
            var d=line[i];
            float t=InverseLerp(-.54f,.51f,d.x);
            if(i>7)s.Bind(chest,head,(i-7)*.25f);
            else s.Bind(hips,chest,t);
            var p=V(0,d.y,d.x);
            s.Ring(p,Vector3.right*d.z,Vector3.up*d.w,i>=8?Pearl:Velvet,.44f+.23f*Cos(i),i==0,24);
            if(i<2 || i>7)continue;
            foreach(int sign in sides)
            {
                var at=p+V(d.z*.85f*sign,d.w*.52f,0);
                s.Line(Glow,.017f,at,at+V(.12f*d.z*sign,-.28f*d.w,-.035f),
                    at+V(.155f*d.z*sign,-.53f*d.w,.011f));
                s.Orb(Pearl,at+V(-.056f*sign,.063f,0),.024f,.024f,.024f,8);
            }
        }
        s.Bind(head);
        // Flattened broad cheek bones flow into a much shorter muzzle.
        s.Orb(Velvet,V(0,1.209f,.874f),.391f,.344f,.324f,28);
        s.Orb(Pearl,V(0,1.012f,1.084f),.189f,.11f,.174f,16);
        s.Orb(Dusk,V(0,1.012f,1.23f),.097f,.02f,.026f,12);
        s.Orb(Glow,V(0,1.39f,1.142f),.047f,.097f,.041f,12);
        s.Orb(Sun,V(0,1.398f,1.18f),.024f,.041f,.018f,10);
        foreach(int sign in sides)
        {
            s.Bind(head);
            var cheek=V(.103f*sign,1.075f,1.134f);
            s.Orb(Pearl,cheek,.145f,.082f,.143f);
            for(int i=0;i<3;i++)
            {
                var at=cheek+V(.058f*sign,.031f*i-.035f,.109f);
                s.Line(Pearl,.0054f,at,at+V(.214f*sign,.017f*i-.039f,.047f),
                    at+V(.41f*sign,.068f*i-.091f,-.027f));
            }
            for(int i=0;i<4;i++)
            {
                var root=V(.29f*sign,1.152f-i*.05f,.858f);
                s.Tube(i==1?Glow:Pearl,.09f,root,root+V((.216f-.027f*i)*sign,-.08f,-.091f),.001f);
            }
            var eye=V(.178f*sign,1.238f,1.13f);
            var q=Quaternion.Euler(0,17*sign,13*sign);
            s.Bind(eyes);
            s.Orb(Dusk,eye,.139f,.107f,.058f,18,q);
            s.Orb(Glow,eye+q*V(0,.004f,.021f),.109f,.091f,.058f,18,q);
            s.Orb(Sun,eye+q*V(0,-.019f,.048f),.077f,.055f,.041f,16,q);
            s.Orb(Dusk,eye+q*V(0,0,.078f),.022f,.076f,.023f,14,q);
            s.Orb(White,eye+q*V(-.041f,.042f,.079f),.027f,.026f,.023f,10,q);
            var ear=V(.223f*sign,1.406f,.819f);
            s.Bind(s.Bone("Pinna",ear));
            for(int k=0;k<=7;k++)
            {
                float u=k/7f;
                var at=ear+V(.22f*sign*u,.451f*u,-.076f*u);
                s.Ring(at,Vector3.right*(.181f*(1-u)+.003f),Vector3.back*(.111f*(1-u)+.005f),
                    k<5?Dusk:Glow,.65f,k==0,14);
            }
            s.Face(Lilac,ear+V(-.122f,.046f,.101f),ear+V(.122f,.046f,.101f),
                ear+V(.19f*sign,.38f,-.024f),ear+V(.16f*sign,.34f,-.016f));
            s.Tube(Dusk,.022f,ear+V(.21f*sign,.387f,-.051f),ear+V(.29f*sign,.54f,-.116f),.001f);
        }
        s.Bind(head);
        s.Orb(0xe77496,V(0,1.123f,1.271f),.068f,.041f,.052f,12);
        s.Bind(chest);
        s.Orb(Sun,V(0,.82f,.849f),.113f,.119f,.094f);
        s.Orb(Glow,V(0,.82f,.921f),.067f,.081f,.051f);
        for(int i=0;i<4;i++)
        {
            int sign=i%2==0?-1:1;
            bool fore=i>=2;
            var a=V(.209f*sign,.76f,fore?.47f:-.54f);
            var b=a+V(.019f*sign,-.288f,fore?-.114f:.181f);
            var c=a+V(0,-.497f,fore?.021f:-.128f);
            var d=a+V(0,-.676f,fore?.075f:-.066f);
            int upper=s.Bone("Scapula",a),knee=s.Bone("Knee",b),heel=s.Bone("Hock",c),paw=s.Bone("Pad",d);
            for(int j=0;j<=12;j++)
            {
                float t=j/4f;
                var point=t<1?Vector3.Lerp(a,b,t):t<2?Vector3.Lerp(b,c,t-1):Vector3.Lerp(c,d,t-2);
                if(t<1)s.Bind(upper,knee,t);
                else if(t<2)s.Bind(knee,heel,t-1);
                else s.Bind(heel,paw,t-2);
                float w=Lerp(fore?.138f:.188f,.064f,SmoothStep(0,1,t*.54f));
                s.Ring(point,Vector3.right*w,Vector3.forward*w*1.13f,j>=9?Pearl:j==8?Glow:Velvet,.67f,j==0,12);
            }
            s.Bind(paw);
            s.Orb(Pearl,d+V(0,0,.043f),.091f,.079f,.134f,14);
            for(int j=-1;j<=1;j++)s.Orb(Glow,d+V(.041f*j,-.027f,.141f),.032f,.036f,.061f,10);
        }
        s.Finish(motion,Vector3.one*1.8f);
        var plumes=new BayMesh();
        for(int j=-2;j<=2;j++)
        for(int i=0;i<=30;i++)
        for(int k=0;k<=10;k++)
        {
            float a=k*Turn/10;
            var tint=Color.Lerp(BayMesh.C(Velvet),BayMesh.C(j%2==0?Glow:Lilac),i/30f);
            if(i==21 || i==23 || k==2)tint=BayMesh.C(Pearl);
            int last=plumes.Point(V(Cos(a),Sin(a),i/30f),V(k/10f,i/30f,j*.5f),tint,.59f);
            if(i>0 && k>0)plumes.Quad(last-12,last-11,last,last-1);
        }
        var mist=new Material(Resources.Load<Shader>("SkyVeil"));
        mist.SetFloat("_Mode",5);
        var tail=plumes.Finish("Five streams of moonlight",s.root,mist,false,false);
        tail.GetComponent<MeshFilter>().sharedMesh.bounds=new Bounds(V(0,1,-1.2f),V(5,4,4));
        s.root.gameObject.SetActive(false);
        return motion;
    }
}

public sealed partial class BayCreatureMotion
{
    float stepClock,pace,attention;
    public void TrackSpirit(float speed,float turn,float dt)
    {
        pace=MoveTowards(pace,Clamp01(speed*1.2f),dt*6);
        stepClock+=speed*dt/1.29f;
        attention=Lerp(attention,Clamp(turn,-39,39),1-Exp(-dt*8));
    }

    void SpiritPose(float t)
    {
        float phaseAngle=stepClock*2*PI;
        float breath=.018f*Sin(t*2.7f);
        var hips=new Vector3(.033f*Sin(phaseAngle),pace*.048f*Cos(phaseAngle*2),0);
        var chest=new Vector3(-hips.x,breath-hips.y*.79f,0);
        Pose(1,hips,0,3*Sin(phaseAngle));
        Pose(2,chest,0,-4*Sin(phaseAngle));
        var head=Quaternion.Euler(-6+5*Sin(1.74f*t),attention+6*Sin(.89f*t),3*Sin(t));
        bones[3].SetLocalPositionAndRotation(rest[3]+chest,head);
        for(int i=4;i<=6;i++)
        {
            float flick=Pow(Max(0,Cos(t*2.91f+i*1.8f)),16);
            var q=i==4?head:head*Quaternion.Euler(16*flick,24*flick*(i==5?-1:1),0);
            bones[i].SetLocalPositionAndRotation(rest[3]+chest+head*(rest[i]-rest[3]),q);
        }
        bones[4].localScale=new Vector3(1,.065f+.935f*Clamp01(Abs(Repeat(t,4.1f)-2)*10),1);
        for(int i=0;i<4;i++)
        {
            float step=Repeat(stepClock+(i%2)*.5f+(i>=2?.68f:0),1);
            float swing=Clamp01((step-.58f)/.42f);
            float stride=(step<.58f?step/.58f:1-SmoothStep(0,1,swing));
            float lift=pace*.205f*Sin(PI*swing);
            var paw=new Vector3(0,lift,pace*(.5f-stride)*.75f);
            var at=i<2?hips:chest;
            int b=7+i*4;
            Pose(b,at);
            Pose(b+1,at*.67f+paw*.33f+Vector3.forward*lift*(i<2?.98f:-.64f));
            Pose(b+2,at*.19f+paw*.81f-Vector3.forward*lift*.32f);
            Pose(b+3,paw,21*lift);
        }
    }
}
