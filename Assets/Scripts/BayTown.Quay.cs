using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    // The same flower and leaf construction as the hometown. Pocket-sized
    // trailing pelargoniums alternate with sea daisies and reed grasses.
    void QuayBed(BayMesh m,Vector3 p,float length,int seed)
    {
        var u=Vector3.up;var z=Vector3.forward;
        m.surface=FinishID.Oak;
        for(int j=-1;j<=1;j++)m.Box(p+j*.116f*u,V(.43f,.112f,length),j==0?chestnut:timber);
        m.Box(p+.17f*u,V(.482f,.053f,length+.05f),oak);
        m.surface=FinishID.Soil;
        m.Box(p+.2f*u,V(.4f,.027f,length-.04f),C(0x432d1e));
        foreach(int s in new[]{-1,1}){
            var strap=p+.401f*length*s*z;
            m.surface=FinishID.Iron;
            m.Box(strap,V(.45f,.332f,.046f),gunmetal);
            foreach(int h in new[]{-1,1})m.Oval(strap+V(-.23f,.094f*h,0),Vector3.one*.016f,alloy,6,4);}
        var tint=seed%3==1?C(0xe75042):seed%3==2?C(0xffc43d):C(0xe76181);
        m.surface=FinishID.Leaf;
        for(int j=0;j<8;j++){
            var stem=p+V(.107f*Sin(3.82f*j+seed),.21f,length*(j-3.5f)*.117f);
            for(int k=0;k<12;k++){
                float a=seed+j*3.428f+k*2.402f;
                var d=Ring(a);var hue=Color.Lerp(C(0x205448),C(0x9db346),.47f+.43f*Cos(a*7));
                BellTown.Blade(m,stem+.05f*d,.225f*d+u*(.11f+.127f*Sin(a*3)),.044f+.011f*Sin(a),hue,.25f,u-.28f*d);
            }
            for(int k=0;k<2;k++){
                var a=seed+j*3.55f+4*k;var tip=stem+.11f*Ring(a)+u*(.25f+.102f*Sin(a*4));
                m.Pole(stem,tip,.008f,.005f,C(0x638145),4);
                BellTown.Floret(m,tip,(Ring(a)+u*(.8f+.53f*Sin(a))).normalized,.075f+.015f*Sin(a),
                    (j+k)%4==0?chalk:tint,7,a);}
        }
        m.surface=FinishID.Auto;
    }

    void Lightwell(BayMesh m,Vector3 p,float z,float height)
    {
        var u=Vector3.up;
        m.surface=FinishID.Oak;
        var strut=V(23.16f,p.y+height,z);
        for(int j=0;j<4;j++)m.Box(strut+V(-.22f-j*.36f,0,0),V(.355f,.126f,5.96f),oak);
        for(int j=-2;j<=2;j++){
            var foot=strut+V(-.06f,-1.26f,j*1.37f);
            m.Pole(foot,foot+V(-1.38f,1.19f,0),.095f,.077f,chestnut);
            m.Box(foot+V(-.72f,1.122f,0),V(1.62f,.147f,.185f),chestnut);
            m.Box(foot+u*.6f,V(.162f,1.31f,.229f),chestnut);
            m.surface=FinishID.Brass;
            m.Oval(foot+V(-.079f,.2f,0),Vector3.one*.038f,alloy);
            m.surface=FinishID.Oak;
        }
        m.surface=FinishID.Iron;
        for(int s=-1;s<=1;s+=2)
            m.Box(strut+V(-.72f,.51f,s*2.92f),V(1.41f,1,.085f),verdigris);
        for(int j=-12;j<=12;j++){
            var q=strut+V(-1.41f,.07f,j*.24f);
            m.Pole(q,q+u*.923f,.02f,.02f,gunmetal,6);
            if(j%3==0)m.Oval(q+u*.49f,V(.047f,.102f,.047f),alloy,7,5);
        }
        m.Box(strut+V(-1.41f,1,0),V(.105f,.092f,5.96f),chestnut);
        foreach(int k in new[]{-1,1})QuayBed(m,strut+V(-1.65f,.68f,1.86f*k),1.68f,RoundToInt(z)+k);
        // Laundered canvas caught on the line, double folded at its lower edge.
        var end=strut+V(-1.65f,1.34f,0);
        m.Pole(end-Vector3.forward*1.2f,end+Vector3.forward*1.2f,.015f,.015f,timber);
        m.surface=FinishID.Linen;
        for(int j=0;j<25;j++){
            Vector3 Hem(int i,float t)=>end+V(-.038f*Sin(i*1.66f)-.126f*t,-(1.31f+.07f*Cos(i*.47f))*t,i*.064f-.8f);
            for(int k=0;k<6;k++){
                float h=k*.2f,h2=k==5?1.046f:h+.2f;
                var hue=k==5?claret:j%11==1?C(0xf2b16a):chalk;
                var normal=new Vector3(-1,0,.52f*Cos(1.66f*j)).normalized;
                int b=m.Point(Hem(j,h),normal,hue,h*.63f);
                m.Point(Hem(j+1,h),normal,hue,h*.63f);
                m.Point(Hem(j+1,h2),normal,hue,h2*.63f);
                m.Point(Hem(j,h2),normal,hue,h2*.63f);
                m.Quad(b,b+1,b+2,b+3);
            }
        }
        Block(root,strut+V(-.8f,-.036f,0),V(1.47f,.18f,5.95f));
        m.surface=FinishID.Auto;
    }
}

public sealed partial class Fernwake
{
    readonly Figure[] quayCustomers=new Figure[3];
    float lastPostGust;
    void PostCrowd(float dt)
    {
        var at=V(15,9.77f,52);
        bool show=(Here-at).sqrMagnitude<78*78 && Day>=6.1f && Day<21;
        for(int j=0;j<3;j++){
            var guest=quayCustomers[j];
            if(!show){if(guest!=null && guest.actor.gameObject.activeSelf)guest.actor.gameObject.SetActive(false);continue;}
            // The parcel path keeps to the outside of the moving cart. Each
            // customer slows, turns to the counter, then returns at their own pace.
            float cycle=Repeat(time+6.56f*j,16.38f+j*1.38f);
            float walkIn=SmoothStep(0,1,InverseLerp(.3f,4.85f,cycle));
            float outAgain=SmoothStep(0,1,InverseLerp(9,14.22f,cycle));
            float u=walkIn-outAgain;
            float stall=j==0?12.87f:j==1?19.04f:23.12f;
            float side=j==2?-1:1;
            var p=V(stall-side*3.26f*(1-u),at.y,52.51f+1.08f*u*u);
            float gait=4*u*(1-u);
            float turn=SmoothStep(0,1,InverseLerp(8.62f,10,cycle));
            float look=side*(SmoothStep(83,0,u)-turn*166*(1-u));
            if(guest==null)guest=quayCustomers[j]=Neighbor(1+j*3,"Market",p,0,.91f+.03f*j);
            if(!guest.actor.gameObject.activeSelf)guest.actor.gameObject.SetActive(true);
            guest.actor.SetPositionAndRotation(p,Yaw(look));
            guest.Perform(dt,cycle>4.87f && cycle<7.88f,gait*.83f,true);
        }

        float phase=Repeat(time-9.5f,54);
        if(phase>=9.6f && lastPostGust<9.6f){
            float gain=1-InverseLerp(2,27,Vector3.Distance(Here,V(17.69f,11.93f,53.58f)));
            if(gain>0)soundscape?.PostBell(gain);}
        lastPostGust=phase;
    }
}
sealed partial class BayAudio
{
    AudioClip postBell;
    public void PostBell(float gain){
        if(muted)return;
        if(!postBell){
            var dry=Mono(1.55f);
            Mode(dry,0,1153,.25f,.233f);Mode(dry,.003f,2837,.109f,.13f);Mode(dry,.17f,1146,.075f,.31f);
            postBell=Sample("Turned brass • post awning",dry);}
        effects.PlayOneShot(postBell,.23f*gain);
    }
}
