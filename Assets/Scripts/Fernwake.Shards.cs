using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    // One permanent id for each fragment, from fracture to first contact and restoration.
    static readonly float[] Touchdown={104.6f,95.7f,94.6f,88.6f,93.9f,97.4f,93.7f,92.4f,96.15f,98.7f};
    static Vector3 Impact(int i)=>i switch{
        1=>V(620,56,589),2=>V(451,15,-840),3=>V(-490,0,196),4=>V(-435,13,-807),
        5=>V(1075,235,-948),8=>V(444,32.3f,1231),_=>Stations[i].at+Vector3.up};
    readonly Transform[] stones=new Transform[10], ion=new Transform[10];
    Transform swirl;
    readonly Transform[] aura=new Transform[10];
    bool previewCast;
    void DustTrail()
    {
        int id=progress.surgeStone;
        for(int i=0;i<10;i++){
            bool active=Surging && i==id && ride==null && !seated && film==0 && !Sledding;
            if(active!=aura[i].gameObject.activeSelf)aura[i].gameObject.SetActive(active);
            if(active){
                aura[i].SetPositionAndRotation(Here+Vector3.up*(.87f+.09f*Sin(3*time)),Yaw(time*30));
                aura[i].localScale=Vector3.one*(.91f+.12f*Sin(1.7f*time));
            }
        }
    }
    Light shimmer;
    int joining;
    float takeStart,takeDuration,examined;
    Vector3 oldPoint;
    Quaternion oldAngle;
    float originalFov;
    void CarveStones()
    {
        Color bronze=C(0xe5b263),lapis=C(0x274654);
        for(int n=0;n<10;n++)
        {
            var m=new BayMesh();var jewel=new BayMesh();
            Color pulse=C(Dyes[n]);
            Vector3 Node(int k,float depth)
            {
                float a=k*PI/4+.17f*n, r=.197f+.039f*Sin(2.9f*k+1.3f*n);
                return V(r*Cos(a),r*Sin(a)*1.3f,depth);
            }
            for(int k=0;k<8;k++)
            {
                int next=(k+1)%8;
                var a=Node(k,-.032f);var b=Node(next,-.032f);
                m.Face(a,b,Node(next,.032f),Node(k,.032f),k%2==0?bronze:C(0xa4703d));
                for(int s=-1;s<=1;s+=2)
                {
                    var u=Node(k,.032f*s);var v=Node(next,.032f*s);var p=Vector3.forward*.041f*s;
                    if(s<0)m.Face(v,u,p,p,lapis);else m.Face(u,v,p,p,lapis);
                    m.Pole(u,v,.009f,.009f,bronze,5);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                Vector3 RingPoint(float a,float r)=>V(Cos(a)*r,Sin(a)*r,.042f*s);
                for(int j=0;j<27;j++)jewel.Pole(RingPoint(j*.23f,.105f),RingPoint((j+1)*.23f,.105f),.004f,.004f,bronze,4);
                for(int j=0;j<=n;j++)jewel.Oval(RingPoint(j*2*PI/(n+1),.106f),V(.016f,.016f,.013f),pulse,7,4);
                jewel.Pole(RingPoint(0,0),RingPoint(.72f,.15f),.011f,.01f,pulse);
                jewel.Pole(RingPoint(.72f,.15f),RingPoint(1.3f,.118f),.01f,.006f,pulse);
                jewel.Oval(RingPoint(0,0),V(.044f,.056f,.02f),pulse,10,5);
            }
            var stone=m.Finish("Stone "+(n+1),bay.root,bay.paint,false,false);
            jewel.Finish("Index",stone,lightInk,false,false);
            stones[n]=stone;
            var tail=new BayMesh();
            tail.Oval(Vector3.zero,Vector3.one*.32f,C(0xfff7cf),10,6);
            for(int j=0;j<4;j++)
            {
                var s=Ring(j*2.4f)*(.09f*j);
                tail.Pole(s,s+V(0,.04f*j,5+2*j),.17f-.023f*j,.003f,j==0?C(0xfff9b8):pulse,6);
            }
            var wisps=new BayMesh();
            for(int k=0;k<22;k++){
                var start=Ring(k*2.4f)*(.4f+.13f*Cos(14*k))+Vector3.up*Sin(31*k)*.68f;
                wisps.Pole(start,start+V(.004f,.03f+.021f*Cos(k),.008f),.009f,.001f,k%3==0?C(0xffedbc):pulse,5);
            }
            aura[n]=wisps.Finish("Light borrowed from the stone",bay.root,lightInk,false,false);
            aura[n].gameObject.SetActive(false);
            ion[n]=tail.Finish("Ablation",bay.root,lightInk,false,false);
        }
        var inlay=Instantiate(stones[0],actors[0]);
        inlay.localPosition=V(0,.4f,.065f);
        inlay.localScale=Vector3.one*1.22f;
        var flecks=new BayMesh();
        for(int k=0;k<54;k++){
            Vector3 p=Ring(k*2.39f)*(.29f+.36f*Abs(Sin(k*1.032f)))+Vector3.up*Sin(k*12.3f)*.65f;
            flecks.Oval(p,V(.009f,.023f,.011f),k%2==0?bronze:C(0x93f8ff),6,3);
        }
        swirl=flecks.Finish("Dust of the seam",bay.root,lightInk,false,false);
        shimmer=new GameObject("Reflected flame").AddComponent<Light>();
        shimmer.transform.SetParent(bay.root,false);shimmer.range=6;shimmer.shadows=LightShadows.None;
        HideStones();
    }
    void StoneLayer(int layer)
    {
        if(stones[0].gameObject.layer==layer)return;
        foreach(var piece in stones){
            piece.gameObject.layer=layer;
            piece.GetChild(0).gameObject.layer=layer;
        }
    }
    void HideStones()
    {
        if(!shimmer)return;
        StoneLayer(0);shimmer.enabled=false;
        swirl.gameObject.SetActive(false);
        for(int j=0;j<10;j++){stones[j].gameObject.SetActive(false);ion[j].gameObject.SetActive(false);}
    }
    void GlowAt(Vector3 point,int n,float intensity)
    {
        shimmer.enabled=true;shimmer.transform.position=point;
        shimmer.color=Color.Lerp(C(Dyes[n]),Color.white,.38f);shimmer.intensity=intensity;
    }
    Vector3 Descent(int i,float t)
    {
        var end=Impact(i);
        float u=Clamp01((t-85)/(Touchdown[i]-85));
        var origin=V(-1620,1020,406);
        // Curved trajectories share a direction until the pressure front. Two lift into the Court.
        float bend=Sin(u*PI);
        return Vector3.Lerp(origin,end,u)+V(260*bend,(i is 5 or 9?448:184)*bend,(i%2==0?32:-32)*bend);
    }
    void Firefall(float t)
    {
        StoneLayer(0);
        for(int i=0;i<10;i++)
        {
            var s=stones[i];
            bool on=t>=85 && t<Touchdown[i];
            s.gameObject.SetActive(on);ion[i].gameObject.SetActive(on);
            if(!on)continue;
            var p=Descent(i,t);
            float zoomFactor=Max(1,Vector3.Distance(p,eye.transform.position)*.018f);
            s.SetPositionAndRotation(p,Quaternion.Euler(22,102+t*130,31*t));
            s.localScale=Vector3.one*zoomFactor;
            ion[i].SetPositionAndRotation(p,Quaternion.LookRotation((Descent(i,t-.08f)-Descent(i,Max(85.01f,t))).normalized));
            ion[i].localScale=Vector3.one*zoomFactor*(1-Ease(Touchdown[i]-.4f,Touchdown[i],t));
        }
        if(t>102)GlowAt(Vector3.Lerp(Descent(0,t),Here+V(0,1.58f,1),Ease(104,105,t)),0,4*(1-Ease(105,107.8f,t)));
    }
    void Split(float t)
    {
        StoneLayer(OrbitLayer);
        float u=Ease(82.89f,85,t);
        for(int i=0;i<10;i++)
        {
            var s=stones[i];s.gameObject.SetActive(t>82.89f);
            var target=Impact(i);
            s.position=eye.transform.TransformPoint(V(.12f+u*target.x*.0016f,.03f+u*(target.z*.00085f-.15f),3.36f+u*(i*.2f-1.64f)));
            s.rotation=Quaternion.Euler(33*u*i,28*u*i,35*i);
            s.localScale=Vector3.one*(.51f+.13f*Sin(i*4));
        }
    }

    void BeginPickup(int index)
    {
        joining=index;
        Show(Page.Taking);Follow(.016f);
        oldPoint=eye.transform.position;oldAngle=eye.transform.rotation;originalFov=eye.fieldOfView;
        takeDuration=index==0||index==9?3.7f:ReadLeaf(index^1)?2.55f:1.45f;
        takeStart=Time.unscaledTime;
        if(index==0)actors[0].gameObject.SetActive(false);
        soundscape?.StoneChord(LeafCount);
        PickupFrame(0);
    }
    void PickupFrame(float u)
    {
        examined=u;
        var actor=body.transform;
        var basePoint=Here+Vector3.up*1.08f;
        var hand=basePoint+actor.forward*.52f+actor.right*.28f;
        float lift=Ease(0,.47f,u),join=Ease(.68f,1,u);
        float strength=1-join;
        var s=stones[joining];s.gameObject.SetActive(true);
        s.position=Vector3.Lerp(hand+V(0,-.93f+.95f*lift,0),basePoint,join);
        s.rotation=Quaternion.Euler(11*Sin(u*9),yaw+u*373,22*Sin(u*6));
        s.localScale=Vector3.one*(.64f*strength);
        avatar.Pose(0,true,.016f,0,false,false,0,flightBlend);
        avatar.ReachStone(Sin(PI*u));
        swirl.gameObject.SetActive(true);swirl.position=hand+Vector3.up*(u-.49f);
        swirl.rotation=Yaw(312*u);swirl.localScale=Vector3.one*Sin(PI*u)*(joining==3?1.55f:1);
        GlowAt(s.position+Vector3.up*.12f,joining,Sin(u*PI)*2.1f);
        Vector3 focus=(hand+basePoint)*.5f;
        Vector3 angle=(actor.forward-.64f*actor.right+Vector3.up*.18f).normalized;
        if(!Physics.SphereCast(focus,.14f,angle,out var hit,2.38f,WorldMask))
        {
            float blend=Ease(0,.23f,u)*(1-Ease(.79f,1,u));
            var offset=Vector3.Slerp(oldPoint-focus,angle*2.38f,blend);
            if(Physics.SphereCast(focus,.14f,offset.normalized,out var wall,offset.magnitude,WorldMask))
                offset=offset.normalized*Max(.25f,wall.distance-.04f);
            eye.transform.position=focus+offset;
            eye.transform.rotation=Quaternion.Slerp(oldAngle,Quaternion.LookRotation(-offset),Ease(0,.28f,blend));
        }
    }
    void FinishPickup()
    {
        if(page!=Page.Taking)return;
        HideStones();eye.transform.SetPositionAndRotation(oldPoint,oldAngle);eye.fieldOfView=originalFov;
        avatar.ReachStone(0);pulseAt=time;pulseOrigin=Here;
        OpenBook(joining);
    }
    void PickupTick(Keyboard k)
    {
        if(!LiveInput)return;
        float u=Clamp01((Time.unscaledTime-takeStart)/takeDuration);
        if(u>=1 || k!=null && (k.escapeKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame))FinishPickup();
        else PickupFrame(u);
    }
    void PickupHud()
    {
        float x=width/2-240,y=height-104;
        Plate(x,y,480,75,basalt);
        Text(x+16,y+6,446,28,Pair(Titles[joining]+"   /   "+LeafCount+" stones",Zh(Titles[joining])+"   /   "+LeafCount+" 块石片"),18,gilt,true,TextAnchor.MiddleCenter);
        Fill(new Rect(x+32,y+40,416,4),sea,2);
        Fill(new Rect(x+32,y+40,416*Ease(0,.67f,examined),4),C(0x6dccff),2);
        Text(x,y+47,480,23,Pair("Spirit restored    ·    5:00    /    Space   Skip","灵力充盈    ·    5:00    /    空格跳过"),13,patina,false,TextAnchor.MiddleCenter);
    }
}
