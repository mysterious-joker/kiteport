using UnityEngine;
using static BayMesh;
using static BayIsland;
using static UnityEngine.Mathf;
using static Words;

public sealed partial class Fernwake
{
    const int BellCut=4,AssemblyCut=5,DepartureCut=6;
    Transform constellations,mirror,slipway,springs,placedBook;
    readonly Transform[] ribs=new Transform[14];
    static readonly Vector3 mooring=AureliaLake+V(14,13,0);
    void MakeHomecoming()
    {
        var chart=new BayMesh();var sunbeam=C(0xffdd80);var glint=C(0x83ebff);
        for(int i=0;i<13;i++)
        {
            Vector3 PlaceStar(int k)=>V(27*Sin(k*2*PI/13),16*Cos(k*2*PI/13),0);
            Vector3 p=PlaceStar(i);
            chart.Oval(p,Vector3.one*(i==0?1:.43f),sunbeam,8,5);
            chart.Pole(p,PlaceStar(i+1),.052f,.042f,glint,5);
            chart.Pole(p,PlaceStar(i+5),.073f,.002f,sunbeam,5);
            for(int k=0;k<13;k++)chart.Oval(V(32*Cos(19*k+i),21*Sin(4*k+9*i),0),Vector3.one*(.067f+k*.009f),glint,5,4);
        }
        constellations=chart.Finish("The absent year",bay.root,lightInk,false,false);
        constellations.position=AureliaGate+V(0,58,6);
        mirror=Instantiate(constellations,bay.root);
        mirror.position=AureliaLake+Vector3.up*.17f;
        mirror.rotation=Quaternion.Euler(90,73,0);
        var pages=new BayMesh();
        for(int s=-1;s<=1;s+=2)
        {
            var q=Quaternion.Euler(0,0,s*6);
            pages.Box(V(s*.42f,.03f,0),V(.78f,.082f,1.04f),C(0x176386),q);
            for(int i=0;i<7;i++)
                pages.Box(V(s*.44f,.089f,.31f-i*.105f),V(.34f+.15f*Sin(i),.014f,.014f),sunbeam,q);
        }
        placedBook=pages.Finish("The last impression",bay.root,lightInk,false,false);
        placedBook.position=V(0,15.38f,-243);
        // Each rib is built separately. The illuminated tracery is also a structural member.
        slipway=new GameObject("Aurelia • assembly").transform;slipway.SetParent(bay.root,false);
        replyVessel.SetParent(slipway,false);
        for(int i=0;i<14;i++)
        {
            var hull=new BayMesh();var wire=new BayMesh();
            int k=i/2,s=(i%2==0?1:-1);
            Vector3 Spine(float u,float edge)
            {
                float a=(.025f+.52f*u)*PI;
                float sweep=.5f+.5f*Sin(u*PI);
                return V(s*(1.21f+(5.2f+.52f*k)*Sin(a)),(.72f+k*.36f)*Sin(PI*u)+.14f*k,
                    9-1.39f*k-(16-.59f*k)*u+edge*sweep*(1.89f-u));
            }
            for(int j=0;j<26;j++)
            {
                float a=j/26f,b=(j+1)/26f;
                Vector3 p=Spine(a,0),q=Spine(b,0),r=Spine(b,.74f),w=Spine(a,.74f);
                hull.Face(p,q,r,w,k%2==0?C(0xfff6d2):C(0xb7d9dd));
                hull.Face(w,r,q,p,C(0x2e6174));
                hull.Pole(p,q,.097f,.096f,C(0xcc8330),6);
                wire.Pole(w,r,.042f,.039f,k%2==0?glint:sunbeam,5);
            }
            ribs[i]=hull.Finish("Cistern rib "+i,slipway,bay.paint);
            wire.Finish("Conductive roots",ribs[i],lightInk,false,false);
        }
        var water=new BayMesh();
        for(int i=0;i<380;i++)
        {
            float h=Repeat(i*.31786f,1);
            Vector3 Drop(float v)=>Ring(2.39996f*i+v*2.19f)*(16+Sin(17*i)*5)*(1-.52f*v)+V(0,16*v,0);
            water.Pole(Drop(h),Drop(h+.034f),.085f,.009f,i%5==0?sunbeam:glint,5);
        }
        springs=water.Finish("Upstream",bay.root,lightInk,false,false);
        springs.position=mooring-Vector3.up*13;
        clockFold=Instantiate(seal,bay.root);
        clockFold.position=V(0,6.22f,-319.6f);
    }
    void FinaleTime()
    {
        bool sky=Stage==1 || Stage==2 || Stage==3;
        constellations.gameObject.SetActive(sky);
        mirror.gameObject.SetActive(sky);
        placedBook.gameObject.SetActive(Stage>=3);
        slipway.gameObject.SetActive(Stage>=5);
        springs.gameObject.SetActive(false);clockFold.gameObject.SetActive(false);
        if(Stage>=5)Rig(22,0);
    }
    void Rig(float t,float launch)
    {
        slipway.gameObject.SetActive(true);
        slipway.SetPositionAndRotation(mooring+V(19*launch,191*launch*launch+Sin(t*.47f)*.28f,110*launch),Quaternion.Euler(-63*launch,42-39*launch,8*Sin(PI*launch)));
        float keel=Ease(1,8,t);
        replyVessel.localPosition=V(0,-16*(1-keel),0);
        replyVessel.localScale=Vector3.one*Max(.001f,keel);
        springs.gameObject.SetActive(t<19);
        springs.rotation=Yaw(t*39);
        springs.localScale=V(1,Ease(0,6,t)*(1-Ease(15,19,t)),1);
        for(int i=0;i<14;i++)
        {
            float u=Ease(3+i*.8f,8+i*.8f,t);
            var part=ribs[i];int s=i%2==0?1:-1;
            part.localPosition=V(17*s*(1-u),-13*(1-u)+4*Sin(u*PI),0);
            part.localRotation=Quaternion.Euler(0,0,s*71*(1-u));
            part.localScale=Vector3.one*Max(.001f,u);
        }
    }
    void FinalFrame(float t)
    {
        if(film==BellCut)
        {
            SunAt(Lerp(Day,19.4f,Ease(7,13,t)));
            clockFold.gameObject.SetActive(t<5);
            clockFold.localScale=Vector3.one*(.03f+1.9f*(1-Ease(.2f,4,t)));
            if(t<5)Dolly(V(-1,6.38f,-322),V(-.25f,6.5f,-321),V(0,6.3f,-319.6f),t/5,46);
            else if(t<11)Dolly(V(8,16,-326),V(14,19,-320),V(14,19,-311),Ease(5,11,t),44);
            else if(t<16)Dolly(V(-53,33,-358),V(-68,43,-350),AureliaLake,Ease(11,16,t),55);
            else Dolly(V(0,31,-367),V(0,44,-334),V(0,48,-257),Ease(16,22,t),56);
        }
        else if(film==AssemblyCut)
        {
            SunAt(16.4f+3.8f*t/22);
            if(t==0)AureliaTime(0);
            Rig(t,0);
            float a=t*.142f;
            Vector3 p=mooring+V(41*Cos(a),7-12*Cos(a),-41*Sin(a));
            if(t<4)Dolly(V(-44,6.5f,-336),V(-46,7,-332),V(-56,5.52f,-329),Ease(0,4,t),55);
            else Dolly(p,p,mooring-Vector3.up*7*(1-Ease(0,9,t)),0,49);
        }
        else
        {
            SunAt(6.35f+.093f*t);
            float u=Ease(0,15,t);
            Rig(22,u);
            if(t<5)Dolly(V(-3,6,-391),V(0,20,-369),V(0,12,-299),Ease(0,5,t),56);
            else if(t<14)
                Dolly(V(-118,35,-361),V(-90,113,-337),slipway.position,Ease(5,14,t),53);
            else
            {
                eye.clearFlags=CameraClearFlags.SolidColor;
                eye.cullingMask=1<<OrbitLayer;
                eye.transform.SetPositionAndRotation(V(0,3200,0),Quaternion.identity);
                night.gameObject.SetActive(true);
                float pull=Ease(14,22,t);
                Galaxy(47+t,new Vector4(.17f-.22f*pull,-.15f+.17f*pull,1.5f-1.09f*pull,1),Vector4.zero);
            }
        }
    }
    readonly System.Collections.Generic.Dictionary<int,(float from,float until,string text)[]> subtitles=new();
    (float from,float until,string text)[] LastLines(int cut)
    {
        if(!subtitles.TryGetValue(cut,out var lines))subtitles[cut]=lines=FinalLines(cut);
        return lines;
    }
    (float from,float until,string text)[] FinalLines(int cut)
    {
        if(cut==BellCut)return new[]{(1f,4.8f,Pair("Even the petal waits.","连花瓣也停在了半空。")),(16f,21.7f,Pair("Oren    /    There was a whole year between those two notes.","奥伦    /    两声钟之间，竟隔了整整一年。"))};
        if(cut==AssemblyCut)return new[]{
            (0f,4f,Pair("Jian lifts the lake. The keepers of the Nile unseal their oldest metal.","简师父托起湖水，尼罗河的守护者启封远古金属。")),
            (4f,8f,Pair("Iru weaves air into the ribs. Tavi threads a living root through each one.","伊露把空气织入船肋，塔维让活根穿过每一根肋骨。")),
            (8f,12.5f,Pair("Sen lights the drive. The astronomers of Babylon lay in a course.","沈博士点燃引擎，巴比伦的星官定下航向。")),
            (16f,21f,Pair("Asha    /    A whole world, just to send one of us out into the dark.","阿莎    /    一整个世界，送我们中的一个人去往星海。"))};
        return new[]{(1f,4.9f,Pair("Oren    /    Take your time.","奥伦    /    慢慢来。")),(16f,21.5f,Pair("Neral    /    Home","尼拉尔    /    家园"))};
    }
}
