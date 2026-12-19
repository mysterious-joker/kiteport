using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

// The player fleet. The chassis moves on its suspension independently
// of the axles. Only the active car renders its high-detail interior.
sealed partial class BayCars
{
    public readonly Transform root, chassis;
    public readonly BoxCollider parked;
    public readonly float tyreRadius, halfLength, axle, halfWidth;
    public readonly Vector3 driver;
    public readonly string name;
    public readonly bool edition;
    public bool Sport { get; }
    public bool Trail { get; }
    public float track=>spec.id switch{3=>.818f,6=>.835f,1=>.82f,_=>spec.width-.14f};
    public float lift;

    readonly Transform[] wheels=new Transform[4];
    readonly Transform[] indicators=new Transform[2];
    readonly Material brake, lamps, paint, coat, optic;
    readonly BayMesh metal=new(), detail=new(), windows=new(), leds=new(), red=new();
    Transform canopy, cabin, wheel, needle;
    static readonly Color black=C(0x10131d), graphite=C(0x293342), carbon=C(0x181c26),
        chrome=C(0xe0ebf6), steel=C(0x7a8da1), ivory=C(0xf9e9c8), ice=C(0xb3f6ff),
        garnet=C(0xff183a), orange=C(0xff8e19), gilt=C(0xe0b571), glass=C(0x132540);
    readonly Color shell;
    readonly CoastCar spec;
    readonly Vector4[] lines;
    static readonly int[] sides={-1,1};
    // Longitudinal station, body half breadth, top centre, shoulder.
    static readonly Vector4[] sportLines={
        new(-2.285f,.762f,.79f,.79f),new(-2.198f,.942f,.817f,.827f),
        new(-1.909f,1.041f,.795f,.905f),new(-1.38f,1.097f,.77f,.965f),
        new(-1.012f,1.068f,.767f,.89f),new(-.601f,1.019f,.731f,.798f),
        new(.26f,.967f,.705f,.733f),new(.876f,1.019f,.7f,.79f),
        new(1.331f,1.079f,.607f,.839f),new(1.681f,1.033f,.551f,.776f),
        new(2.01f,.918f,.554f,.639f),new(2.24f,.73f,.486f,.5f),
        new(2.302f,.463f,.441f,.44f)};
    static readonly Vector4[] touringLines={
        new(-2.772f,.736f,.98f,.93f),new(-2.66f,.931f,1.01f,.96f),
        new(-2.291f,.996f,1.051f,1.008f),new(-1.642f,1.016f,1.07f,1.061f),
        new(-.87f,1.012f,1.065f,1.053f),new(.3f,1.003f,1.059f,1.041f),
        new(1.068f,1.011f,1.056f,1.034f),new(1.735f,1.012f,1.023f,1.005f),
        new(2.372f,.996f,.979f,.96f),new(2.675f,.953f,.953f,.94f),
        new(2.771f,.734f,.923f,.913f)};
    static Transform Child(Transform parent,string label)
    {
        var t=new GameObject(label).transform;
        t.SetParent(parent,false);return t;
    }

    public BayCars(BayIsland island,int kind,bool edition=false)
    {
        bool sport=Sport=kind==1;
        Trail=kind==3;
        spec=CoastCar.Fleet[kind];
        name=spec.Name;
        root=Child(island.root,name);
        chassis=Child(root,"Coachwork");
        tyreRadius=spec.radius;
        halfLength=spec.length;
        axle=spec.axle;
        halfWidth=spec.width;
        driver=kind>=4?V(-.416f,spec.canopy-(spec.Race?.175f:.228f),spec.Race?-.108f:.047f):Trail?V(-.456f,1.654f,.028f):sport?V(-.402f,.984f,-.11f):V(-.431f,1.342f,.071f);
        this.edition=edition;
        shell=C(edition?kind switch{4=>0x187649,6=>0x0d0c10,1=>0x7028c7,_=>spec.paint}:spec.paint);
        chassis.localScale=V(spec.width/(Trail?1.148f:sport?1.088f:spec.Race?1.07f:1.022f),
            Trail?.928f:1,kind==0?1.016f:Trail?.963f:sport?.968f:1f);
        lines=Trail?trailLines:Sport?sportLines:kind==0?touringLines:Stations();
        paint=island.paint;
        var shader=Resources.Load<Shader>("Coachwork");
        Material Finish(float kind,float power=1)
        {
            var mat=new Material(shader);
            mat.SetFloat("_Finish",kind);mat.SetFloat("_Power",power);
            return mat;
        }
        coat=Finish(0);if(kind==48)coat.SetFloat("_Thread",1);else if(edition)coat.SetFloat("_Thread",.3f);
        optic=Finish(1);brake=Finish(2);lamps=Finish(2,1.5f);
        parked=root.gameObject.AddComponent<BoxCollider>();
        parked.size=V(halfWidth*1.95f,Trail?2.09f:spec.canopy-.06f,halfLength*1.97f);
        parked.center=Vector3.up*(parked.size.y*.5f+.09f);
        parked.enabled=false;
        Shell();Cab();ContactShade();CutLines();
        if(kind>=4)Commission();else if(Trail)Summit();else if(sport){Aero();Performance();ButterflyDoors();}else GrandTourer();
        for(int i=0;i<4;i++)Wheel(i);
        metal.Finish("Enamel and polished trim",chassis,coat);
        detail.Finish("Body insets",chassis,paint);
        canopy=windows.Finish("Smoked windows",chassis,optic);
        leds.Finish("Running lights",chassis,lamps,false,false);
        red.Finish("Brake strips",chassis,brake,false,false);
        cabin=Child(chassis,"Interior");
        Interior();
        cabin.gameObject.SetActive(false);
        SetParked(false);
        // Mesh.Finish copied the vertex streams. Do not retain an extra managed
        // copy for each parked car, particularly when browsing many models.
        metal=detail=windows=leds=red=null;
        System.Array.Clear(panels,0,panels.Length);
        System.Array.Clear(panes,0,panes.Length);
    }

    Vector3 Surface(float z,int band,int side)
    {
        int i=0;
        while(i<lines.Length-2 && z>lines[i+1].x)i++;
        var p=lines[Max(0,i-1)];var a=lines[i];var b=lines[i+1];var q=lines[Min(i+2,lines.Length-1)];
        float u=InverseLerp(a.x,b.x,z),v=1-u;
        Vector4 profile=a*(v*v*(1+2*u))+b*(u*u*(1+2*v))+
            ((b-p)*(v*v*u/(b.x-p.x))-(q-a)*(u*u*v/(q.x-a.x)))*(b.x-a.x);
        float w=profile.y,h=profile.z,c=profile.w;
        float clearance=tyreRadius+(Trail?.122f:.036f);
        float dz=Abs(z)-axle;
        float edge=Abs(dz)<clearance?tyreRadius+Sqrt(Max(0,clearance*clearance-dz*dz)):Trail?.381f:Sport?.146f:.185f;
        float belt=Max(edge+.037f,c-.081f);
        return band switch
        {
            0=>V(0,h,z),
            1=>V(w*side*(Trail?.384f:.48f),h*.94f+c*.06f-.007f,z),
            2=>V(w*side*.74f,h*.35f+c*.65f,z),
            3=>V(w*side*.885f,c,z),
            4=>V(w*side*.961f,c-.022f,z),
            5=>V(w*side,belt,z),
            6=>V(w*side*(Sport?.954f+.041f*Clamp01(Abs(z)):Trail?.958f+.034f*Clamp01(Abs(z)):.995f),Lerp(edge,belt,Trail?.78f:.56f),z),
            7=>V(w*side*(Trail?.977f:.969f),Lerp(edge,belt,.14f),z),
            _=>V(w*side*.97f,edge,z)
        };
    }

    public void Release()
    {
        root.gameObject.SetActive(false);
        foreach(var filter in root.GetComponentsInChildren<MeshFilter>(true))
            Object.Destroy(filter.sharedMesh);
        Object.Destroy(coat);Object.Destroy(optic);Object.Destroy(brake);Object.Destroy(lamps);
        Object.Destroy(root.gameObject);
    }

    void Shell()
    {
        float start=lines[0].x,end=lines[lines.Length-1].x;
        const int length=116, bands=9;
        foreach(int side in sides)
        {
            var door=Sport?panels[DoorIndex(side)]:null;
            for(int i=0;i<=length;i++)
            {
                float z=Lerp(start,end,i/(float)length);
                bool cockpit=spec.id>=4?z> BackScreen+.055f && z<FrontScreen-.026f:Trail?z> -2.04f && z<1.02f:Sport?z> -1.23f && z<.88f:z> -1.97f && z<1.02f;
                for(int j=0;j<bands;j++)
                {
                    var p=Surface(z,j,side);
                    Vector3 across=Surface(z,Min(8,j+1),side)-Surface(z,Max(0,j-1),side);
                    Vector3 along=Surface(z+.018f,j,side)-Surface(z-.018f,j,side);
                    Color hue=(spec.id==0 || spec.id==6) && j<=1?(spec.id==6?champagne:steel):Sport && j==7?graphite:shell;
                    var n=Vector3.Cross(along,across).normalized*side;
                    int id=metal.Point(p,n,hue);
                    // Duplicate the common edge vertices so the door closes
                    // flush with the body, including the normals in the paint.
                    bool panel=Sport && i>=40 && i<=79;
                    if(panel)
                    {
                        int k=door.Point(p,n,hue);
                        if(i>40 && j>=3)door.Quad(k-bands-1,k-bands,k,k-1);
                    }
                    if(i>0 && j>0 && !(cockpit && j<=2) && !(panel && i>40 && j>=3))
                        metal.Quad(id-bands-1,id-bands,id,id-1);
                }
            }
            foreach(float z in new[]{start,end})
            {
                    var hub=V(0,Trail?.39f:Sport?.15f:.187f,z);
                    for(int j=0;j<8;j++)
                        metal.Face(hub,Surface(z,j,side),Surface(z,j+1,side),hub,shell);
            }
            var sill=Trail?V(1.007f*side,.393f,0):Sport?V(.952f*side,.159f,0):V(.953f*side,.21f,0);
            detail.Box(sill,V(.087f,.093f,2*(axle-tyreRadius-.012f)),graphite);
            metal.Box(sill+V(.042f*side,.045f,0),V(.014f,.013f,2*(axle-tyreRadius-.038f)),Sport?steel:chrome);
            for(int a=-1;a<=1;a+=2)
            {
                float rad=tyreRadius+(Trail?.124f:.029f);
                for(int j=0;j<21;j++)
                {
                    Vector3 Edge(int n)=>V(side*(Trail?1.047f:Sport?1.045f:1.004f),tyreRadius+rad*Sin(n*PI/21),a*axle+rad*Cos(n*PI/21));
                    detail.Pole(Edge(j),Edge(j+1),Trail?.074f:.02f,Trail?.074f:.02f,graphite,8);
                }
            }
        }
        detail.Box(V(0,Trail?.39f:.179f,0),V(1.62f,.087f,halfLength*1.87f),black);
    }

    static void Beam(BayMesh m,Vector3 a,Vector3 b,float radius,Color c)
        =>m.Pole(a,b,radius,radius,c,7);

    void Cab()
    {
        float zFront=Trail?1.04f:Sport?1.045f:1.084f,zBack=Trail?-2.19f:Sport?-1.568f:-2.091f;
        float zA=Trail?.693f:Sport?.127f:.452f,zC=Trail?-2.04f:Sport?-.581f:-1.493f;
        float y=Trail?1.297f:Sport?.716f:1.053f,cap=Trail?1.969f:Sport?1.15f:1.599f;
        float w=Trail?.922f:Sport?.848f:.883f,top=Trail?.874f:Sport?.63f:.746f;
        Color roof=Trail||Sport?carbon:C(0x899eb3);
        if(spec.id>=4)
        {
            zA=spec.roofFront;zC=spec.roofBack;zBack=BackScreen;
            zFront=FrontScreen;
            y=Belt;cap=spec.canopy-.053f;top=spec.style switch{
                CoastCar.Profile.Box=>.896f,CoastCar.Profile.Range=>.856f,CoastCar.Profile.Hatch=>.818f,
                CoastCar.Profile.Bubble=>.531f,CoastCar.Profile.Wing=>.61f,CoastCar.Profile.Arc=>.65f,
                _=>spec.Race?.664f:.739f};
            w=spec.Utility?.916f:spec.Race?.824f:.886f;
            roof=spec.id==6?champagne:spec.id==15?ivory:spec.Race||spec.Electric||spec.id==24?carbon:shell;
        }
        Vector3 RoofPoint(float u,float v)=>V(top*u,cap+.042f*(1-u*u)+.015f*Sin(PI*v),
            Lerp(zA,zC,v)+.038f*(1-u*u)*(1-2*v));
        // A cambered screen with continuous normals prevents the long
        // streak of sun over the windscreen from breaking into facets.
        void Glass(bool front)
        {
            float h=front?y:y+.025f;
            float z=front?zFront:zBack;
            float back=front?0:1;
            float sign=front?1:-1;
            Vector3 Point(float u,float t)
            {
                var p=Vector3.Lerp(V(w*u,h,z),RoofPoint(u,back),t);
                p.z+=sign*(1-u*u)*(.044f*(1-t)+.024f*Sin(PI*t));
                return p;
            }
            const int n=24;
            for(int j=0;j<=5;j++)
            for(int i=0;i<=n;i++)
            {
                float t=j*.2f,u=i/12f-1;
                var nrm=Vector3.Cross(Point(u+.01f,t)-Point(u-.01f,t),
                    Point(u,t+.01f)-Point(u,t-.01f)).normalized*sign;
                int k=windows.Point(Point(u,t),nrm,glass);
                if(i>0 && j>0)windows.Quad(k-n-2,k-n-1,k,k-1);
                if(j==0 && i>0)
                {
                    var a=Point(u-1f/12,0);var b=Point(u,0);
                    Beam(metal,a,b,.014f,Sport?carbon:steel);
                    detail.Face(a,b,b-V(0,.134f,.058f*sign),a-V(0,.134f,.058f*sign),carbon);
                }
            }
        }
        Glass(true);Glass(false);
        for(int j=0;j<=9;j++)
        for(int i=0;i<=16;i++)
        {
            float u=i/8f-1,v=j/9f;
            var normal=Vector3.Cross(RoofPoint(u+.01f,v)-RoofPoint(u-.01f,v),
                RoofPoint(u,v+.01f)-RoofPoint(u,v-.01f)).normalized;
            int k=metal.Point(RoofPoint(u,v),normal,roof);
            if(i>0 && j>0)metal.Quad(k-18,k-17,k,k-1);
        }
        foreach(int s in sides)
        {
            Vector3 f=V(s*w,y,zFront),b=V(s*w,y+.02f,zBack);
            Vector3 a=RoofPoint(s,0),c=RoofPoint(s,1);
            var door=Sport?panels[DoorIndex(s)]:metal;
            if(Sport)
            {
                var join=V(w*s,y+.016f,-.704f);
                panes[DoorIndex(s)].Face(f,a,c,join,glass);
                windows.Face(join,c,b,join,glass);
                Beam(door,join,c,.024f,carbon);
                Beam(door,join,f,.023f,steel);
                Beam(metal,b,join,.019f,steel);
            }
            else
            {
                windows.Face(f,a,c,b,glass);
                Beam(metal,b,f,.019f,chrome);
                float post=spec.id==6?-.21f:spec.FourDoors?-.282f:Max(zC+.048f,-.724f);
                float u=InverseLerp(zA,zC,post);
                Beam(metal,V(s*w,y,post-.032f),Vector3.Lerp(a,c,u),spec.Race?.024f:.048f,black);
                if(spec.id==6||spec.id==27||Trail||spec.id==25||spec.id==32)
                {
                    var back=Vector3.Lerp(a,c,.932f);
                    var sill=Vector3.Lerp(f,b,.832f);
                    Beam(metal,sill,back,.022f,chrome);
                    Beam(metal,back,c,.023f,chrome);
                    Beam(metal,b,sill,.022f,chrome);
                    Beam(metal,f,a,.017f,chrome);
                }
            }
            Beam(metal,f,a,.042f,shell);
            Beam(metal,c,b,.078f,roof);
            Beam(metal,a,c,.038f,roof);
            Vector3 Mirror(float x,float h,float z)=>V(s*(1.11f+x),y+.13f+h,zFront-.185f+z);
            metal.Pole(Mirror(-.219f,-.132f,.041f),Mirror(-.105f,-.065f,0),.045f,.024f,graphite);
            Beam(metal,Mirror(-.105f,-.065f,0),Mirror(.023f,-.044f,0),.024f,graphite);
            detail.Oval(Mirror(0,-.012f,0),V(.151f,.067f,.104f),carbon,18,9);
            metal.Oval(Mirror(0,.018f,.003f),V(.157f,.058f,.111f),shell,18,9);
            metal.Oval(Mirror(0,0,-.071f),V(.14f,.063f,.043f),graphite,16,8);
            metal.Oval(Mirror(0,0,-.079f),V(.131f,.054f,.039f),steel,16,8);
            Beam(metal,Mirror(-.093f,-.012f,.092f),Mirror(.102f,-.012f,.09f),.011f,chrome);
        }
    }

    void Aero()
    {
        // Flowing rear brow above a dark, inset vent with twin centre exhausts.
        metal.Box(V(0,.224f,-2.285f),V(1.58f,.12f,.12f),graphite);
        detail.Box(V(0,.541f,-2.302f),V(1.546f,.315f,.05f),black);
        for(int j=-14;j<=14;j++)
            detail.Box(V(j*.051f,.516f,-2.334f),V(.015f,.262f,.036f),graphite,Quaternion.Euler(0,0,12*Sign(j)));
        for(int j=-5;j<=5;j++)
            detail.Box(V(j*.131f,.174f,-2.269f),V(.024f,.14f,.2f),carbon,Quaternion.Euler(-11,0,0));
        for(int j=0;j<7;j++)
            detail.Box(V(0,.783f+j*.007f,-1.6f-j*.069f),V(1.206f,.022f,.043f),black,Quaternion.Euler(16,0,0));
        Plate(V(0,.268f,-2.351f),.8f,7,2,0,8);
        detail.Box(V(0,.293f,2.307f),V(.862f,.176f,.025f),black);
        for(int k=-10;k<=10;k++)
            detail.Box(V(.039f*k,.29f,2.321f),V(.009f,.132f,.012f),graphite);
        var crest=Surface(2.225f,0,1)+V(0,.008f,0);
        metal.Box(crest,V(.104f,.013f,.04f),graphite,Quaternion.Euler(22,0,0));
        Beam(metal,crest+V(-.031f,.009f,.01f),crest+V(.031f,.017f,-.01f),.008f,orange);
        foreach(int s in sides)
        {
            var pipe=V(s*.088f,.614f,-2.353f);
            metal.Pole(pipe+V(0,0,.094f),pipe,.094f,.091f,steel,22);
            detail.Oval(pipe,V(.078f,.078f,.019f),black,24,8);
            Vector3 Tail(float t)=>V(s*(.097f+.785f*t),.704f+.035f*Sin(t*PI)-.025f*t,
                -2.339f+.072f*Pow(t,5));
            for(int k=0;k<17;k++)
            {
                var p=Tail(k/17f);var q=Tail((k+1)/17f);
                Beam(detail,p,q,.041f,black);
                Beam(red,p-V(0,0,.038f),q-V(0,0,.038f),.017f,garnet);
                Beam(metal,p+V(0,.122f,.003f),q+V(0,.122f,.003f),.027f,shell);
                metal.Face(p+V(0,.122f,.003f),q+V(0,.122f,.003f),q+V(0,.095f,.22f),p+V(0,.095f,.22f),shell);
            }
            Beam(red,Tail(1)-V(0,0,.039f),Tail(1)-V(.143f*s,.135f,.096f),.017f,garnet);
            Nose(s);
            var door=panels[DoorIndex(s)];
            Vector3 vent=V(s*1.012f,.477f,-.812f);
            door.Face(vent+V(0,.236f,-.134f),vent+V(0,-.186f,.228f),
                vent+V(0,-.125f,.877f),vent+V(0,.121f,.569f),carbon);
            Beam(door,vent+V(.009f*s,.213f,-.116f),vent+V(-.006f*s,-.086f,.761f),.031f,steel);
            Beam(metal,V(s*.631f,.838f,-1.684f),V(s*.61f,1.173f,-.498f),.054f,shell);
            Beam(door,V(s*.974f,.683f,.481f),V(s*.992f,.604f,.124f),.016f,chrome);
        }
    }

    // Sweep the lens, lights and splitter along the same sections as the
    // fenders. This keeps the lower edges seated at shallow viewing angles.
    void Nose(int s)
    {
        Vector3 Skin(float z,float band)
        {
            int i=FloorToInt(band);
            return Vector3.Lerp(Surface(z,i,s),Surface(z,i+1,s),band-i);
        }
        Vector3 Lens(float t,float v)
        {
            float z=2.275f-.445f*t;
            float width=Pow(Max(0,Sin(PI*t)),.62f);
            float band=3.08f+.475f*t+v*width*(v<0?1.42f:1.76f);
            return Skin(z,band)+V(.012f*s,.011f,.014f);
        }
        const int n=24;
        for(int i=0;i<n;i++)
        {
            float a=i/(float)n,b=(i+1)/(float)n;
            for(int k=-7;k<7;k++)
                detail.Face(Lens(a,k/7f),Lens(b,k/7f),Lens(b,(k+1)/7f),Lens(a,(k+1)/7f),black);
            if(i>=2 && i<22)
                Beam(leds,Lens(a,-.71f),Lens(b,-.71f),.012f,ice);
            if(i>=2 && i<12)
                Beam(leds,Lens(a,.79f),Lens(b,.79f),.009f,ice);
            Vector3 Seam(float t)=>Skin(2.24f-1.304f*t,1.36f+.467f*t)+V(0,.003f,0);
            Beam(detail,Seam(a),Seam(b),.005f,graphite);
        }
        Beam(leds,Lens(.083f,-.71f),Lens(.083f,.79f),.012f,ice);
        for(int k=0;k<3;k++)
        {
            var projector=Lens(.29f+.128f*k,.05f);
            metal.Oval(projector,V(.038f,.022f,.031f),steel,12,6);
            leds.Oval(projector+V(.008f*s,.011f,.009f),V(.024f,.016f,.022f),Color.white,12,6);
            float z=1.397f+.086f*k;
            Beam(detail,Skin(z,2.1f),Skin(z+.038f,2.91f),.013f,carbon);
        }
        TurnLamp(s,Lens(.56f,.875f),V(.78f*s,.516f,-2.334f));

        Vector3 Lip(float x,float h,float reach)
        {
            // Locate the forward edge of each air duct on the flare.
            float a=1.708f,b=2.302f;
            for(int j=0;j<12;j++)
            {
                float m=(a+b)*.5f;
                if(Surface(m,5,1).x>x)a=m;else b=m;
            }
            return V(s*x,h,b+reach);
        }
        for(int i=0;i<28;i++)
        {
            float x=i*.034f,y=x+.034f;
            var p=Lip(x,.165f,.058f);var q=Lip(y,.165f,.058f);
            detail.Face(p,q,q-V(0,.045f,.018f),p-V(0,.045f,.018f),carbon);
            detail.Face(p,q,q-V(0,0,.19f),p-V(0,0,.19f),graphite);
            Beam(metal,p,q,.009f,steel);
        }
        Vector3 Duct(float t,float v)=>Lip(.453f+t*.472f,.203f+.075f*t*t+
            (.156f+.062f*Sin(PI*t))*v,.018f);
        for(int i=0;i<20;i++)
        {
            float a=i/20f,b=(i+1)/20f;
            detail.Face(Duct(a,0),Duct(b,0),Duct(b,1),Duct(a,1),black);
            for(int k=1;k<4;k++)
                Beam(detail,Duct(a,.246f*k),Duct(b,.246f*k),.01f,graphite);
            Beam(metal,Duct(a,0),Duct(b,0),.019f,shell);
            Beam(detail,Duct(a,1),Duct(b,1),.013f,carbon);
        }
        Beam(metal,Duct(.13f,.02f),Duct(0,1),.026f,shell);
        Beam(metal,Duct(.93f,.03f),Duct(.99f,.99f),.025f,shell);
    }

    void Plate(Vector3 center,float size,params int[] digits)
    {
        metal.Box(center,V(.482f,.132f,.021f)*size,steel);
        detail.Box(center-V(0,0,.011f),V(.463f,.111f,.008f)*size,black);
        for(int i=0;i<digits.Length;i++)
        {
            var p=center+V((1.5f-i)*.081f*size,0,-.019f);
            for(int k=0;k<7;k++)
            {
                if((numerals[digits[i]]&(1<<k))==0)continue;
                bool flat=k==0||k==3||k==6;
                detail.Box(p+strokes[k]*(.037f*size),(flat?V(.043f,.01f,.007f):V(.01f,.038f,.007f))*size,ivory);
            }
        }
        foreach(int s in sides)
            metal.Oval(center+V(s*.205f*size,0,-.017f),V(.011f,.011f,.005f),chrome,8,4);
    }

    void GrandTourer()
    {
        // Vertical waterfall grille, restrained side fillets and raised centre bonnet.
        detail.Box(V(0,.616f,2.776f),V(.864f,.683f,.059f),black);
        // Narrow bright leading edges and dark sides keep the grille open
        // even from a three-quarter angle.
        for(int i=-8;i<=8;i++)
        {
            float x=.048f*i;
            float depth=2.832f-.014f*Pow(i/8f,2);
            detail.Box(V(x,.606f,2.808f),V(.017f,.626f,.02f),graphite);
            // Each rib has a bright rolled lip and a recessed sidewall.
            for(int j=0;j<5;j++)
            {
                Vector3 Reed(float a,float h)=>V(x+.009f*Sin(a),h,depth+.008f*Cos(a));
                float a=(j-2.5f)*PI/5,b=a+PI/5;
                metal.Face(Reed(a,.303f),Reed(b,.303f),Reed(b,.91f),Reed(a,.91f),j==0?steel:chrome);
            }
        }
        metal.Box(V(0,.944f,2.782f),V(.907f,.085f,.127f),chrome);
        for(int j=0;j<14;j++)
        {
            Vector3 Brow(float u)=>V(u*.4535f,.978f+.023f*(1-u*u),2.832f);
            float a=j/7f-1;
            Beam(metal,Brow(a),Brow(a+1f/7),.016f,chrome);
        }
        metal.Box(V(0,.277f,2.788f),V(.902f,.048f,.114f),chrome);
        detail.Box(V(0,.944f,2.851f),V(.082f,.084f,.014f),graphite);
        metal.Box(V(0,.944f,2.861f),V(.028f,.053f,.006f),gilt);
        metal.Pole(V(0,.959f,2.647f),V(0,1.056f,2.659f),.023f,.012f,chrome,8);
        metal.Box(V(0,.251f,-2.77f),V(1.624f,.049f,.103f),chrome);
        detail.Box(V(0,.602f,-2.787f),V(.587f,.189f,.048f),graphite);
        Plate(V(0,.602f,-2.818f),1,1,9,0,4);
        metal.Box(V(0,.774f,-2.784f),V(1.39f,.036f,.035f),chrome);
        Beam(metal,V(-.709f,.393f,-2.783f),V(.709f,.393f,-2.783f),.012f,steel);
        Beam(detail,V(-.701f,.418f,-2.783f),V(.701f,.418f,-2.783f),.008f,carbon);
        Beam(metal,V(-.7f,1.07f,-2.033f),V(.7f,1.07f,-2.033f),.012f,chrome);
        detail.Box(V(0,.888f,-2.786f),V(.086f,.126f,.022f),black);
        Beam(metal,V(0,.925f,-2.809f),V(0,.852f,-2.809f),.009f,gilt);
        red.Box(V(0,1.074f,-2.135f),V(.554f,.027f,.02f),garnet);
        foreach(int s in sides)
        {
            Beam(metal,V(s*.029f,.896f,-2.809f),V(0,.926f,-2.809f),.006f,gilt);
            Beam(metal,V(s*.029f,.896f,-2.809f),V(0,.851f,-2.809f),.006f,gilt);
            Beam(metal,V(s*.67f,.775f,-2.79f),V(s*.616f,.422f,-2.78f),.009f,steel);
            Beam(metal,V(s*.865f,.485f,-2.732f),V(s*.726f,.479f,-2.777f),.009f,chrome);
            Beam(red,V(s*.856f,.485f,-2.745f),V(s*.726f,.479f,-2.788f),.017f,garnet);
            metal.Pole(V(.433f*s,.295f,2.818f),V(.433f*s,.933f,2.811f),.024f,.026f,chrome,10);
            Beam(metal,V(0,1.045f,2.637f),V(.042f*s,1.115f,2.613f),.012f,chrome);
            var light=V(s*.712f,.83f,2.767f);
            metal.Box(light,V(.463f,.172f,.089f),shell);
            detail.Box(light+V(0,0,.021f),V(.439f,.148f,.057f),black);
            for(int k=0;k<4;k++)
            {
                float x=(k-1.5f)*.1f;
                var lens=light+V(x,-.015f,.053f);
                metal.Pole(lens,lens+V(0,0,.011f),.041f,.039f,steel,12);
                leds.Pole(lens+V(0,0,.012f),lens+V(0,0,.014f),.028f,.026f,ice,12);
                leds.Oval(lens+V(0,0,.018f),V(.019f,.019f,.008f),Color.white,8,6);
            }
            Beam(leds,light+V(-.2f*s,.045f,.054f),light+V(.179f*s,.052f,.055f),.01f,ice);
            Beam(leds,light+V(.179f*s,.052f,.055f),light+V(.203f*s,.024f,.05f),.01f,ice);
            Beam(metal,light+V(-.213f*s,.078f,.049f),light+V(.219f*s,.08f,.048f),.007f,chrome);
            Beam(metal,light+V(.219f*s,.08f,.048f),V(.991f*s,.921f,2.469f),.008f,chrome);
            detail.Box(light-V(0,.371f,0),V(.413f,.178f,.061f),carbon);
            metal.Box(light-V(0,.398f,-.037f),V(.405f,.022f,.019f),steel);
            for(int k=-1;k<=1;k++)
                detail.Box(light+V(0,-.36f+.041f*k,.032f),V(.394f,.009f,.014f),graphite);
            Beam(metal,V(.432f*s,.268f,2.809f),V(.882f*s,.27f,2.772f),.016f,chrome);
            Beam(metal,V(.882f*s,.27f,2.772f),V(.972f*s,.269f,2.462f),.016f,chrome);
            Beam(metal,V(.908f*s,.887f,2.781f),V(.992f*s,.91f,2.426f),.011f,chrome);
            for(int k=0;k<22;k++)
            {
                Vector3 Seam(float t)=>Surface(1.108f+t*1.54f,1,s)+V(.003f*s,.006f,0);
                Beam(metal,Seam(k/22f),Seam((k+1)/22f),.007f,steel);
            }
            var tail=V(.785f*s,.758f,-2.742f);
            metal.Box(tail,V(.226f,.297f,.118f),chrome);
            detail.Box(tail-V(0,0,.041f),V(.205f,.277f,.052f),C(0x6c071f));
            for(int k=-1;k<=1;k+=2)
            {
                red.Box(tail-V(k*.065f,0,.071f),V(.03f,.214f,.017f),garnet);
                red.Box(tail-V(0,.094f*k,.07f),V(.149f,.025f,.021f),garnet);
                Beam(metal,tail+V(k*.027f,.062f,-.076f),tail+V(k*.027f,-.062f,-.076f),.007f,chrome);
            }
            TurnLamp(s,light+V(.184f*s,-.062f,.046f),tail-V(0,.185f,.044f));
            for(int j=0;j<12;j++)
            {
                var a=Surface(.216f*j-1.458f,4,s);
                var b=Surface(.216f*(j+1)-1.458f,4,s);
                Beam(metal,a+V(.021f*s,.003f,0),b+V(.021f*s,.003f,0),.013f,gilt);
            }
            for(int k=-1;k<=1;k+=2)
                metal.Box(V(s*1.003f,.892f,-.364f+k*.162f),V(.051f,.038f,.226f),chrome);
            Beam(detail,V(s*1.004f,.274f,-.35f),V(s*1.023f,.99f,-.35f),.009f,carbon);
            var exhaust=V(.605f*s,.225f,-2.805f);
            metal.Box(exhaust,V(.277f,.112f,.124f),chrome);
            detail.Box(exhaust-V(0,0,.065f),V(.238f,.08f,.016f),black);
        }
    }

    void TurnLamp(int s,Vector3 front,Vector3 rear)
    {
        var m=new BayMesh();
        m.Box(front,V(.092f,.037f,.043f),orange);
        m.Box(rear,V(.115f,.032f,.041f),orange);
        m.Box(V(s*1.112f,Trail?1.415f:Sport?.834f:spec.id>=4?Belt+.12f:1.173f,Trail?.959f:Sport?.964f:1.003f),V(.168f,.022f,.02f),orange);
        indicators[s>0?1:0]=m.Finish("Turn signal",chassis,lamps,false,false);
    }

    void Wheel(int index)
    {
        float s=index%2==0?-1:1;
        var m=new BayMesh();
        var alloy=new BayMesh();
        float r=tyreRadius;
        void Disc(float x,float width,float radius,Color col)
            =>m.Pole(V(s*x,0,0),V(s*(x+width),0,0),radius,radius,col,32);
        Disc(-.131f,.249f,r,carbon);
        Disc(.118f,.015f,r*.94f,black);
        Disc(.133f,.006f,r*.803f,steel);
        Disc(.139f,.003f,r*.744f,graphite);
        Disc(.142f,.004f,r*.56f,C(0x5f6974));
        if(Trail)Tread(m,s);
        if(spec.id==6)
        {
            Disc(.14f,.011f,r*.73f,chrome);
            Disc(.151f,.003f,r*.678f,steel);
            Disc(.155f,.004f,r*.57f,chrome);
            for(int k=0;k<22;k++)
            {
                float a=k*PI/11;
                m.Box(V(.158f*s,r*.656f*Cos(a),r*.656f*Sin(a)),V(.014f,.037f,.018f),black,Quaternion.Euler(a*Rad2Deg,0,0));
            }
        }
        int count=Trail?5:Sport?10:spec.id==6?12:spec.id>=4?6+spec.id%7:17;
        for(int i=0;i<count;i++)
        {
            float u=i*PI*2/count;
            Vector3 Spoke(float d,float a)=>V(.151f*s,d*r*Cos(a),d*r*Sin(a));
            Beam(alloy,Spoke(.127f,u),Spoke(.76f,u+.17f),Trail?.044f:Sport?.017f:.021f,Trail?steel:chrome);
            if(Trail)Beam(alloy,Spoke(.157f,u),Spoke(.76f,u-.112f),.033f,steel);
            if(Sport)Beam(alloy,Spoke(.39f,u+.06f),Spoke(.76f,u-.03f),.012f,steel);
            for(int k=-1;k<=1;k+=2)
                m.Oval(Spoke(.497f,u+k*.069f),V(.008f,.011f,.011f),black,5,3);
        }
        Disc(.148f,.024f,.089f,black);Disc(.172f,.006f,.052f,Sport?orange:gilt);
        if(!Trail && !Sport)
        {
            for(int i=0;i<42;i++)
            {
                Vector3 Rim(float t,float d)=>V(s*.146f,r*d*Cos(t*PI/21),r*d*Sin(t*PI/21));
                Beam(alloy,Rim(i,.77f),Rim(i+1,.77f),.011f,chrome);
                Beam(alloy,Rim(i,.272f),Rim(i+1,.272f),.008f,steel);
            }
            for(int i=0;i<6;i++)
            {
                var p=V(.17f*s,.072f*Cos(i*PI/3),.072f*Sin(i*PI/3));
                alloy.Pole(p,p+V(.008f*s,0,0),.008f,.008f,chrome,6);
            }
        }
        var hub=m.Finish("Wheel"+index,root,paint);
        hub.localPosition=V(track*s,r,axle*(index<2?1:-1));
        alloy.Finish("Forged spokes",hub,coat);
        wheels[index]=hub;
    }
}
