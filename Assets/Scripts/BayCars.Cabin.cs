using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

sealed partial class BayCars
{
    readonly Transform[] segments=new Transform[21];
    int shownSpeed=-1;
    static readonly int[] numerals={0x3f,0x06,0x5b,0x4f,0x66,0x6d,0x7d,0x07,0x7f,0x6f};
    static readonly Vector3[] strokes={
        V(0,1,0),V(.5f,.5f,0),V(.5f,-.5f,0),V(0,-1,0),
        V(-.5f,-.5f,0),V(-.5f,.5f,0),V(0,0,0)
    };
    void Interior()
    {
        var leather=Sport?C(0x283042):C(0xc69266);
        var accents=Sport?C(0x31c8ff):ivory;
        var veneer=Sport?carbon:C(0x572c22);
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
            if(!Sport)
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
        m.Box(panel,V(.388f,.164f,.067f),graphite);
        m.Box(panel-V(0,0,.034f),V(.372f,.146f,.009f),black);
        // Tach and power reserve on either side of a live speed readout.
        for(int side=-1;side<=1;side+=2)
        {
            Vector3 center=panel+V(side*.113f,0,-.046f);
            m.Pole(center,center+V(0,0,.006f),.061f,.061f,carbon,28);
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
                Beam(glow,center,center+V(-.016f,.045f,-.003f),.0027f,orange);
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
            var chair=V(.415f*s,.38f,driver.z-.248f);
            m.Oval(chair+V(0,.306f,-.07f),V(.321f,.438f,.115f),leather,14,8);
            m.Oval(chair+V(0,.049f,.231f),V(.334f,.11f,.361f),leather,14,8);
            m.Oval(chair+V(0,Sport?.623f:.9f,-.09f),V(.196f,.16f,.106f),leather,13,7);
            for(int j=-3;j<=3;j++)
                Beam(m,chair+V(.052f*j,.104f,.041f),chair+V(.052f*j,.549f,.018f),.014f,leather*.81f);
            for(int d=-1;d<=1;d+=2)
            {
                var bolster=chair+V(.247f*d,.357f,.027f);
                m.Oval(bolster,V(.087f,.292f,.104f),leather,12,7);
                Beam(m,bolster+V(0,-.204f,.078f),bolster+V(0,.223f,.072f),.005f,accents);
            }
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
        m.Finish("Upholstery and dashboard",cabin,paint);
        trim.Finish("Satin controls",cabin,coat);
        glow.Finish("Dash lighting",cabin,lamps,false,false);
    }

    public void Cockpit(bool enabled)
    {
        canopy.gameObject.SetActive(!enabled);
        cabin.gameObject.SetActive(enabled);
    }

    public void SetParked(bool stop)
    {
        parked.enabled=stop;
        Cockpit(false);
        brake.SetFloat("_Power",stop?.16f:.54f);lamps.SetFloat("_Power",stop?.27f:1.5f);
        chassis.localRotation=Quaternion.identity;
        chassis.localPosition=Vector3.zero;
        foreach(var blink in indicators)blink.gameObject.SetActive(false);
    }

    public void Pose(float speed,float steer,float wheelRoll,float yawDegrees,float revs,
                     float lean,float squat,float bounce,bool braking,float clock)
    {
        chassis.localRotation=Quaternion.Euler(squat,0,lean);
        chassis.localPosition=Vector3.up*bounce;
        for(int i=0;i<4;i++)
            wheels[i].localRotation=Quaternion.Euler(wheelRoll,i<2?yawDegrees:0,0);
        brake.SetFloat("_Power",braking?4.6f:.51f);
        bool on=Repeat(clock, .74f)<.37f;
        for(int i=0;i<2;i++)
        {
            bool show=on && (i==0?steer<-.19f:steer>.19f);
            if(indicators[i].gameObject.activeSelf!=show)indicators[i].gameObject.SetActive(show);
        }
        if(!cabin.gameObject.activeSelf)return;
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
