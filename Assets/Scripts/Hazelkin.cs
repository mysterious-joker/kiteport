using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

// Orchard households. A short stride, distinctly oversized leaf cowls and an
// occupation visible from across the stream. All limbs pivot in local space.
internal sealed class Hazelkin
{
    readonly Transform root,head,eyes;
    readonly Transform[] legs=new Transform[2],arms=new Transform[2];
    Vector3 last;
    float stride,pace;
    readonly int id;
    bool active;
    public Hazelkin(Transform parent,Material mat,string label,int id)
    {
        this.id=id;
        root=new GameObject(label).transform;root.SetParent(parent,false);
        root.localScale=Vector3.one*(1.01f+.096f*Sin(id*1.7f));
        Color coat=C((id%5) switch{0=>0xbf552b,1=>0x284c60,2=>0xb28132,3=>0x395949,_=>0x974445});
        Color skin=C((id%3) switch{0=>0xd9966e,1=>0xaa684f,_=>0xefba92});
        Color cap=C((id%4) switch{0=>0xe7ac38,1=>0xb35633,2=>0x40734e,_=>0x70639a});
        Color boots=C(0x513b32),linen=C(0xffdd99),hair=C(id%3==0?0x623b2d:id%3==1?0x322631:0xcc9e6b);
        Transform Joint(BayMesh m,Transform baseT,string name,Vector3 at){
            var part=m.Scenery(name,baseT,mat);part.localPosition=at;part.gameObject.layer=6;return part;
        }
        var b=new BayMesh();
        b.Pole(V(0,.33f,0),V(0,.72f,0),.199f,.135f,coat,16,coat*1.16f);
        b.Oval(V(0,.64f,0),V(.207f,.123f,.156f),coat,16,8);
        b.Pole(V(0,.42f,0),V(0,.47f,0),.201f,.191f,boots,18);
        b.Oval(V(0,.702f,0),V(.214f,.059f,.192f),linen,16);
        b.Oval(V(0,.62f,.16f),V(.044f,.056f,.024f),cap);
        // Dispatch tube, harvesting pannier or embroidered rain cape.
        if(id%3==0){
            b.Pole(V(-.18f,.42f,-.14f),V(.182f,.76f,-.184f),.073f,.071f,boots,12);
            b.Pole(V(.176f,.75f,-.184f),V(.202f,.78f,-.184f),.08f,.075f,linen,12);
            b.Pole(V(-.14f,.697f,.13f),V(.166f,.418f,.136f),.031f,.037f,boots);
        }else if(id%3==1){
            for(int k=0;k<9;k++)b.Pole(V(0,.39f+k*.034f,-.226f),V(0,.42f+k*.034f,-.226f),.125f+k*.007f,.131f+k*.007f,k%2==0?cap:linen,14);
            for(int k=0;k<6;k++)b.Oval(V(.104f*Cos(k),.69f+.051f*Sin(4*k),-.23f+.09f*Sin(k)),V(.065f,.089f,.056f),C(0x8eae53));
        }else for(int k=-4;k<=4;k++)b.Pole(V(k*.026f,.72f,-.096f),V(k*.06f,.282f+.04f*Sin(k),-.209f),.052f,.05f,cap*(.92f+.08f*Cos(k)));
        Joint(b,root,"House colours",Vector3.zero);
        b=new BayMesh();
        b.Oval(V(0,.135f,0),V(.196f,.219f,.184f),skin,24,14);
        b.Oval(V(0,.111f,.181f),V(.029f,.024f,.026f),skin*1.03f,10);
        b.Oval(V(0,.056f,.173f),V(.033f,.006f,.007f),C(0x7c3e34));
        b.Oval(V(0,.229f,-.043f),V(.207f,.172f,.195f),hair,16,9);
        var gaze=new BayMesh();
        for(int k=0;k<2;k++){
            float s=k*2-1;
            b.Pole(V(s*.146f,.122f,0),V(s*.262f,.237f,-.052f),.057f,.003f,skin,9);
            b.Oval(V(s*.167f,.217f,.083f),V(.048f,.088f,.065f),hair);
            b.Pole(V(s*.041f,.203f,.174f),V(s*.112f,.209f,.137f),.009f,.006f,hair);
            gaze.Oval(V(s*.077f,0,.162f),V(.027f,.037f,.016f),C(0x342521),12,8);
            gaze.Oval(V(s*.072f,.012f,.178f),Vector3.one*.008f,C(0xfff7d5));
            var foot=new BayMesh();
            foot.Pole(Vector3.zero,V(0,-.29f,0),.072f,.054f,boots,9);
            foot.Oval(V(0,-.284f,.039f),V(.075f,.074f,.122f),boots);
            foot.Pole(V(0,-.171f,0),V(0,-.15f,0),.069f,.072f,linen);
            legs[k]=Joint(foot,root,"Boot",V(s*.102f,.36f,0));
            var arm=new BayMesh();
            arm.Pole(Vector3.zero,V(.046f*s,-.237f,.023f),.078f,.063f,coat);
            arm.Oval(V(.045f*s,-.229f,.026f),V(.075f,.039f,.073f),linen);
            arm.Oval(V(.052f*s,-.269f,.049f),V(.056f,.075f,.052f),skin);
            arms[k]=Joint(arm,root,"Sleeve",V(.171f*s,.645f,0));
        }
        for(int k=0;k<14;k++){
            var d=Ring(k*PI/7);
            b.Oval(d*.185f+V(0,.305f+.028f*d.x,0),V(.09f,.048f,.09f),cap*(.9f+.09f*Sin(k)),10,5);
        }
        b.Pole(V(0,.31f,0),V(.04f,.489f,-.04f),.226f,.12f,cap,18);
        b.Pole(V(.04f,.487f,-.04f),V(.112f,.56f,-.134f),.12f,.012f,cap,14);
        b.Pole(V(-.137f,.307f,.138f),V(-.236f,.542f,.046f),.04f,.006f,linen,7);
        head=Joint(b,root,"Hazel hood",V(0,.738f,0));
        eyes=Joint(gaze,head,"Blink",V(0,.14f,0));
        var body=LivingBody.Attach(root,V(0,.56f,0),.224f,1.12f,1,true);
        body.gaze=head;body.human=true;
    }
    public void Act(Vector3 point,float yawDegrees,float seconds,float reach)
    {
        float dist=active?Vector3.Distance(last,point):0;
        if(dist<.2f)stride+=dist*8;
        pace=MoveTowards(pace,dist>.001f?1:0,Time.deltaTime*7);
        last=point;
        var look=Quaternion.Euler(0,yawDegrees,0);
        root.SetPositionAndRotation(point,active?Quaternion.RotateTowards(root.rotation,look,Time.deltaTime*260):look);
        active=true;
        var t=seconds+id*8.13f;
        head.localRotation=Quaternion.Euler(3*Sin(t*1.8f)+15*reach,Sin(t*.89f)*14,Sin(t*2)*3);
        eyes.localScale=V(1,.07f+.93f*Clamp01(Abs(Repeat(t,3.86f)-1.94f)*14),1);
        for(int j=0;j<2;j++){
            float a=(2*j-1)*Sin(stride)*pace;
            legs[j].localRotation=Quaternion.Euler(27*a,0,0);
            arms[j].localRotation=Quaternion.Euler(-12-a*24-61*reach+3*Sin(t*3),0,(j*2-1)*(7-19*reach));
        }
    }
}
