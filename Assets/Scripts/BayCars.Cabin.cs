using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

sealed partial class BayCars
{
    readonly Transform[] segments=new Transform[21];
    Transform inclinometer;
    int shownSpeed=-1;
    static readonly int[] numerals={0x3f,0x06,0x5b,0x4f,0x66,0x6d,0x7d,0x07,0x7f,0x6f};
    static readonly Vector3[] strokes={
        V(0,1,0),V(.5f,.5f,0),V(.5f,-.5f,0),V(0,-1,0),
        V(-.5f,-.5f,0),V(-.5f,.5f,0),V(0,0,0)
    };
    void Interior()
    {
        var leather=C(spec.hide);
        var accents=spec.id==6?C(0xffb3a7):spec.Electric?ice:Trail?C(0xffc163):Sport?C(0x31c8ff):ivory;
        var veneer=spec.id==6?C(0x402234):spec.Race?carbon:Trail?graphite:Sport?carbon:C(0x572c22);
        var m=new BayMesh();var trim=new BayMesh();var glow=new BayMesh();
        Vector3 Eye(float x,float y,float z)=>driver+V(x,y,z);
        float deck=driver.y-(Sport?.258f:.312f);
        // Curved, layered fascia. Broad highlights outside, thin light guides
        // inside, with room between the wheel and both instruments.
        Vector3 Edge(float x,float offset)=>V(x,deck+offset,driver.z+.695f+.175f*x*x);
        for(int i=0;i<38;i++)
        {
            float x=(i-19)*.046f,u=x+.046f;
            var a=Edge(x,0);var b=Edge(u,0);
            m.Face(a,b,b+V(0,-.351f,0),a+V(0,-.351f,0),leather);
            m.Face(a,b,b+V(0,.021f,.47f),a+V(0,.021f,.47f),graphite);
            var reveal=V(0,0,.002f);
            m.Face(Edge(x,-.11f)-reveal,Edge(u,-.11f)-reveal,Edge(u,-.216f)-reveal,Edge(x,-.216f)-reveal,veneer);
            Beam(glow,Edge(x,-.034f)-V(0,0,.005f),Edge(u,-.034f)-V(0,0,.005f),.004f,accents);
            Beam(trim,a,b,.006f,Sport?steel:chrome);
            for(int stitch=0;stitch<4;stitch++)
            {
                float v=x+.0115f*stitch;
                var thread=V(0,0,.003f);
                Beam(m,Edge(v,-.019f)-thread,Edge(v+.007f,-.019f)-thread,.0011f,
                    Trail?gilt:Sport?ice:ivory);
            }
            if(!Sport && !Trail)
            {
                for(int k=0;k<8;k++)
                {
                    float y=-.117f-.011f*k;
                    var rise=V(0,.003f*Sin(i*.9f+k),-.003f);
                    Beam(m,Edge(x,y)+rise,Edge(u,y)+rise,.0017f,C(0x673326));
                }
            }
        }
        for(int j=-2;j<=2;j++)
        {
            var vent=Edge(j*.368f,-.073f);
            if(j==-1)continue;
            trim.Pole(vent,vent-V(0,0,.049f),.047f,.045f,chrome,20);
            m.Pole(vent-V(0,0,.05f),vent-V(0,0,.057f),.039f,.039f,black,20);
            for(int k=-2;k<=2;k++)
            {
                float half=Sqrt(.00138f-.000179f*k*k);
                m.Box(vent-V(0,k*.0134f,.059f),V(half*2,.004f,.006f),steel);
            }
        }
        var panel=Eye(0,-.195f,.638f);
        m.Box(panel,V(.314f,.158f,.067f),graphite);
        m.Box(panel-V(0,0,.034f),V(.314f,.146f,.009f),black);
        Beam(trim,panel+V(-.124f,.074f,-.038f),panel+V(.124f,.074f,-.038f),.003f,steel);
        // Standing cluster shroud tapers into the stitched dash.
        m.Box(panel+V(0,-.11f,.073f),V(.34f,.119f,.159f),carbon,Quaternion.Euler(14,0,0));
        for(int j=-3;j<=3;j++)
            glow.Box(panel+V(.012f*j,.049f,-.041f),V(.008f,.004f,.003f),j<=1?accents:garnet);
        // Tach and power reserve on either side of a live speed readout.
        for(int side=-1;side<=1;side+=2)
        {
            // Three digits reach 50 mm off centre. Leave a further 14 mm
            // inside each bezel so a glance across the cabin stays legible.
            Vector3 center=panel+V(side*.147f,0,-.046f);
            m.Pole(center+V(0,0,.093f),center+V(0,0,.005f),.081f,.083f,graphite,40);
            m.Oval(center+V(0,0,.003f),V(.069f,.069f,.004f),black,40,8);
            for(int i=0;i<40;i++)
            {
                Vector3 Bezel(int k)=>center+V(.071f*Sin(k*PI/20),.071f*Cos(k*PI/20),-.001f);
                Beam(trim,Bezel(i),Bezel(i+1),.0035f,Trail?gilt:chrome);
            }
            glow.Box(center+V(0,-.031f,-.003f),V(.019f,.003f,.001f),accents);
            trim.Oval(center-V(0,0,.006f),V(.008f,.008f,.003f),steel,10,5);
            for(int i=0;i<=20;i++)
            {
                float t=(-132+13.2f*i)*Deg2Rad;
                Vector3 delta=V(Sin(t),Cos(t),0);
                Beam(glow,center+delta*.058f,center+delta*(i%5==0?.041f:.05f),i%5==0?.0026f:.0014f,
                    i>=17 && side<0?garnet:accents);
            }
            if(side<0)
            {
                var hand=new BayMesh();
                hand.Pole(Vector3.zero,V(0,.054f,0),.004f,.001f,orange,5);
                needle=hand.Finish("Rev counter",cabin,lamps,false,false);
                needle.localPosition=center-V(0,0,.005f);
            }
            else
            {
                Beam(glow,center-V(0,0,.003f),center+V(-.016f,.045f,-.003f),.0027f,orange);
                glow.Oval(center,V(.004f,.004f,.003f),ivory,8,4);
            }
        }
        for(int i=0;i<21;i++)
        {
            int k=i%7;
            var s=new BayMesh();
            bool horizontal=k==0 || k==3 || k==6;
            s.Box(Vector3.zero,horizontal?V(.026f,.004f,.001f):V(.004f,.026f,.001f),ice);
            var t=s.Finish("Speed readout",cabin,lamps,false,false);
            t.localPosition=panel+V((i/7-1)*.035f,0,-.048f)+strokes[k]*.026f;
            segments[i]=t;
        }
        var display=V(.087f,deck-.162f,driver.z+.64f);
        var screw=V(.132f,-.112f,-.042f);
        m.Box(display,V(.342f,.218f,.063f),black);
        m.Box(display-V(0,0,.036f),V(.321f,.188f,.007f),C(0x183a51));
        for(int j=-3;j<=3;j++)
        {
            for(int i=-1;i<=1;i++)
                m.Box(display+V(j*.044f,i*.05f,-.041f),V(.038f,.044f,.002f),C((j+i)%3!=0?0x153547:0x174954));
        }
        var from=display+V(-.13f,-.076f,-.044f);
        foreach(var d in new[]{V(.053f,.021f,0),V(.002f,.06f,0),V(.106f,.019f,0),V(.081f,.047f,0)})
        {
            Beam(glow,from,from+d,.0025f,ice);from+=d;
        }
        glow.Oval(from,V(.008f,.008f,.003f),orange,8,4);
        m.Box(display+V(0,-.175f,.022f),V(.359f,.131f,.14f),veneer);
        foreach(int s in sides)
        {
            var knob=display+Vector3.Scale(screw,V(s,1.4f,1));
            trim.Pole(knob,knob-V(0,0,.045f),.031f,.03f,chrome,14);
            m.Pole(knob-V(0,0,.045f),knob-V(0,0,.051f),.025f,.025f,graphite,14);
        }
        for(int i=-4;i<=4;i++)glow.Box(display+V(.02f*i,-.151f,-.055f),V(.014f,.006f,.004f),accents);

        foreach(int s in sides)
        {
            var chair=V(.415f*s,Trail?.665f:.38f,driver.z-.248f);
            m.Oval(chair+V(0,.306f,-.07f),V(.321f,.438f,.115f),leather,14,8);
            m.Oval(chair+V(0,.049f,.231f),V(.334f,.11f,.361f),leather,14,8);
            m.Oval(chair+V(0,spec.Race?.623f:Min(.9f,driver.y-.34f),-.09f),V(.196f,.16f,.106f),leather,13,7);
            for(int j=-3;j<=3;j++)
                Beam(m,chair+V(.052f*j,.104f,.041f),chair+V(.052f*j,.549f,.018f),.014f,leather*.81f);
            for(int d=-1;d<=1;d+=2)
            {
                var bolster=chair+V(.247f*d,.357f,.027f);
                m.Oval(bolster,V(.087f,.292f,.104f),leather,12,7);
                Beam(m,bolster+V(0,-.204f,.078f),bolster+V(0,.223f,.072f),.005f,accents);
            }
            if(spec.Race)continue;
            m.Box(V(s*.823f,deck-.202f,0),V(.079f,.465f,2.056f),leather);
            m.Box(V(s*.779f,deck-.131f,0),V(.059f,.121f,2.031f),veneer);
            glow.Box(V(s*.748f,deck-.176f,0),V(.008f,.005f,2.018f),accents);
            Beam(trim,V(s*.743f,deck-.084f,.261f),V(s*.743f,deck-.084f,.075f),.013f,chrome);
        }
        m.Box(V(0,.468f,0),V(.227f,.244f,1.738f),graphite);
        m.Box(V(0,.595f,0),V(.211f,.017f,1.714f),veneer);
        trim.Pole(V(0,.59f,.286f),V(0,.74f,.242f),.025f,.026f,chrome,14);
        m.Oval(V(0,.745f,.239f),V(.047f,.058f,.071f),leather,12,8);
        // Driver-adjusted curved wheel with a low rim so neither dial is hidden.
        var hub=Eye(0,-.379f,.452f);
        m.Pole(hub,hub+V(0,-.081f,.351f),.051f,.093f,black,10);
        var ring=new BayMesh();
        for(int j=0;j<42;j++)
        {
            Vector3 OnRing(int n)
            {
                float a=n*PI/21;
                return V(Sin(a)*.178f,Max(Sport?-.141f:-.178f,Cos(a)*.178f),0);
            }
            Beam(ring,OnRing(j),OnRing(j+1),.019f,
                Sport && j==0?ice:(!Sport && Cos(j*PI/21)>.64f?veneer:graphite));
            var seam=V(0,0,.019f);
            Beam(ring,OnRing(j)-seam,Vector3.Lerp(OnRing(j),OnRing(j+1),.59f)-seam,
                .0012f,Sport?ice:gilt);
        }
        foreach(int s in sides)
        {
            Beam(ring,V(s*.014f,0,0),V(s*.17f,.021f,0),.022f,steel);
            Beam(ring,V(s*.027f,-.038f,0),V(s*.065f,Sport?-.14f:-.164f,0),.015f,graphite);
            for(int k=0;k<3;k++)ring.Box(V(s*(.074f+k*.021f),.011f,-.023f),V(.014f,.012f,.005f),steel);
        }
        ring.Oval(Vector3.zero,V(.079f,.066f,.031f),graphite,20,8);
        ring.Oval(V(0,0,-.029f),V(.027f,.027f,.004f),chrome,12,4);
        ring.Oval(V(0,0,-.032f),V(.022f,.022f,.004f),Sport?ice:gilt,12,4);
        wheel=ring.Finish("Steering wheel",cabin,paint);
        wheel.localPosition=hub;
        if(Trail)
        {
            // Grab rail, toggles and an articulated artificial horizon.
            Beam(trim,Eye(.561f,-.416f,.574f),Eye(1.069f,-.416f,.574f),.023f,steel);
            for(int j=0;j<2;j++)
                Beam(trim,Eye(.561f+j*.508f,-.416f,.574f),Eye(.561f+j*.508f,-.391f,.766f),.024f,steel);
            for(int j=0;j<6;j++)
            {
                var key=Eye(.362f+j*.052f,-.569f,.537f);
                m.Box(key,V(.043f,.063f,.071f),carbon);
                Beam(trim,key,key-V(0,.021f,.052f),.01f,chrome);
                glow.Box(key+V(0,.022f,-.039f),V(.023f,.008f,.005f),j<2?orange:ivory);
            }
            var pod=Eye(.502f,-.257f,.803f);
            m.Pole(pod,pod+V(0,0,.126f),.094f,.103f,graphite,36);
            trim.Pole(pod,pod-V(0,0,.009f),.087f,.084f,chrome,36);
            m.Oval(pod-V(0,0,.01f),V(.079f,.079f,.006f),black,32,10);
            var level=new BayMesh();
            for(int i=0;i<28;i++)
            {
                Vector3 Arc(int k)=>V(.052f*Cos(k*PI/14),.052f*Sin(k*PI/14),0);
                level.Face(Vector3.zero,Arc(i),Arc(i+1),Vector3.zero,i<14?C(0x397391):C(0x813e25));
                Beam(glow,pod+Arc(i)*1.21f-V(0,0,.019f),pod+Arc(i)*(i%7==0?1.38f:1.29f)-V(0,0,.019f),
                    .0017f,ivory);
            }
            for(int j=-2;j<=2;j++)
                level.Box(V(0,j*.016f,-.002f),V(j==0?.097f:.029f,.002f,.003f),ivory);
            inclinometer=level.Finish("Slope gauge",cabin,lamps,false,false);
            inclinometer.localPosition=pod-V(0,0,.022f);
            glow.Box(pod-V(0,0,.028f),V(.035f,.005f,.004f),orange);
            foreach(int s in sides)
            {
                var top=V(.832f*s,1.826f,.726f);
                var end=V(.846f*s,1.497f,.896f);
                Beam(m,top,end,.021f,carbon);
                Beam(trim,top,top+V(.059f*s,0,.063f),.024f,steel);
                Beam(trim,end,end+V(.058f*s,0,.073f),.024f,steel);
            }
        }
        else if(Sport)
        {
            for(int j=-7;j<=7;j++)
            {
                var p=Eye(.023f*j,-.102f+.009f*Cos(.22f*j),.638f);
                glow.Box(p,V(.017f,.006f,.004f),Abs(j)>4?orange:ice);
            }
            foreach(int s in sides)
            {
                var lever=hub+V(.117f*s,.077f,.041f);
                trim.Box(lever,V(.043f,.154f,.012f),steel,Quaternion.Euler(-11,0,-17*s));
                glow.Box(lever+V(0,.051f,-.018f),V(.022f,.005f,.004f),ice);
                if(s>0)glow.Box(lever+V(0,.051f,-.019f),V(.005f,.021f,.004f),ice);
            }
        }
        else if(spec.id==0 || spec.id==6)
        {
            // The fine headliner follows the crown above the saloon seats.
            var stars=new System.Random(4937);
            m.Box(V(0,1.579f,-.507f),V(1.469f,.017f,1.906f),C(0x221e32));
            for(int j=0;j<358;j++)
            {
                float r=.0016f+.0029f*(float)stars.NextDouble();
                var p=V((float)stars.NextDouble()*1.422f-.711f,1.569f,
                    (float)stars.NextDouble()*1.863f-1.438f);
                glow.Oval(p,V(r,r*.66f,r),j%5==0?ice:ivory,6,3);
            }
            var clock=Eye(.488f,-.278f,.762f);
            trim.Pole(clock,clock-V(0,0,.06f),.063f,.063f,gilt,24);
            m.Pole(clock-V(0,0,.061f),clock-V(0,0,.064f),.055f,.055f,black,20);
            for(int i=0;i<12;i++)
            {
                float t=i*PI/6;
                glow.Oval(clock+V(.047f*Sin(t),.047f*Cos(t),-.066f),V(.003f,.003f,.003f),ivory,6,3);
            }
            Beam(trim,clock-V(0,0,.068f),clock+V(.026f,.032f,-.068f),.0027f,gilt);
            Beam(trim,clock-V(0,0,.068f),clock+V(-.027f,.012f,-.068f),.0027f,gilt);
        }
        if(spec.id==6)Salon(m,trim,glow,leather,veneer,accents);
        m.Finish("Upholstery and dashboard",cabin,paint);
        trim.Finish("Satin controls",cabin,coat);
        glow.Finish("Dash lighting",cabin,lamps,false,false);
    }

    public void Cockpit(bool enabled)
    {
        canopy.gameObject.SetActive(!enabled);
        if(Sport)foreach(var pane in sideGlass)pane.gameObject.SetActive(!enabled);
        cabin.gameObject.SetActive(enabled);
    }

    public void SetParked(bool stop)
    {
        doorCycle++;
        if(Sport)foreach(int s in sides)
        {
            var h=hinges[DoorIndex(s)];
            h.localPosition=HingeAt(s);
            h.localRotation=Quaternion.identity;
        }
        parked.enabled=stop;
        Cockpit(false);
        brake.SetFloat("_Power",stop?.16f:.54f);lamps.SetFloat("_Power",stop?.27f:1.5f);
        chassis.localRotation=Quaternion.identity;
        chassis.localPosition=Vector3.up*lift;
        if(foil)foil.localPosition=V(0,.861f,-2.219f);
        foreach(var blink in indicators)blink.gameObject.SetActive(false);
    }

    public void Pose(float speed,float steer,float wheelRoll,float yawDegrees,float revs,
                     float lean,float squat,float bounce,bool braking,float clock)
    {
        chassis.localRotation=Quaternion.Euler(squat,0,lean);
        chassis.localPosition=Vector3.up*(bounce+lift);
        if(foil)
        {
            float deployed=SmoothStep(0,1,InverseLerp(17,37,Abs(speed)));
            float angle=deployed*(braking?39:7);
            foil.localPosition=V(0,.861f+.169f*deployed,-2.219f);
            foil.localRotation=Quaternion.Slerp(foil.localRotation,Quaternion.Euler(angle,0,0),.23f);
        }
        for(int i=0;i<4;i++)
        {
            float lockAngle=i<2?yawDegrees:0;
            wheels[i].localRotation=Quaternion.Euler(wheelRoll,lockAngle,0);
            if(Sport)calipers[i].localRotation=Yaw(lockAngle);
        }
        brake.SetFloat("_Power",braking?4.6f:.51f);
        bool on=Repeat(clock, .74f)<.37f;
        for(int i=0;i<2;i++)
        {
            bool show=on && (i==0?steer<-.19f:steer>.19f);
            if(indicators[i].gameObject.activeSelf!=show)indicators[i].gameObject.SetActive(show);
        }
        if(!cabin.gameObject.activeSelf)return;
        if(inclinometer)
        {
            var up=chassis.InverseTransformDirection(Vector3.up);
            inclinometer.localRotation=Quaternion.Euler(0,0,-Atan2(up.x,up.y)*Rad2Deg);
            inclinometer.localPosition=driver+V(.502f,-.257f-.019f*up.z,.781f);
        }
        wheel.localRotation=Quaternion.Euler(-12,0,-steer*131);
        needle.localRotation=Quaternion.Euler(0,0,Lerp(132,-132,revs));
        int speedKmh=RoundToInt(Abs(speed)*3.6f);
        if(shownSpeed==speedKmh)return;
        shownSpeed=speedKmh;
        int tens=1;
        for(int pos=2;pos>=0;pos--)
        {
            int mask=speedKmh<tens && tens!=1?0:numerals[speedKmh/tens%10];
            for(int bit=0;bit<7;bit++)
                segments[7*pos+bit].gameObject.SetActive((mask&(1<<bit))!=0);
            tens*=10;
        }
    }
}
