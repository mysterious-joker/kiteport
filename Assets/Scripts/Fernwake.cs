using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static BayMesh;

// The scene has one persistent camera, sun and volume. Runtime art is seeded per island.
public sealed partial class Fernwake : MonoBehaviour
{
    enum Page { Explore, Journal, Crew, Ferryman, Menu }
    Page page;
    Camera eye;
    Light sun;
    BayIsland bay;
    BayNetwork net;
    CharacterController body;
    ExplorerArt avatar;
    Vector3 velocity;
    float yaw, pitch, zoom=5.35f, vertical, stride, time, boatT;
    bool sailing, outbound, cameraReady;
    float Day => Repeat(9.5f+time/50,24);
    Vector3 Here => body.transform.position;
    Vector3 Aim => Yaw(yaw)*Vector3.forward;
    float distanceToPier => Vector3.Distance(Here,BayIsland.Pier);
    float distanceToFar => Vector3.Distance(Here,BayIsland.FarPier);
    readonly Dictionary<ulong,ExplorerArt> visitors=new();
    readonly List<ulong> gone=new();
    string message="";
    float messageUntil;
    int target;
    bool hud=true;
    bool testRun;

    void Awake()
    {
        testRun=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-bayCheck");
        QualitySettings.vSyncCount=0;
        Application.targetFrameRate=30;
        Application.runInBackground=true;
        eye=Camera.main;
        eye.fieldOfView=56;
        eye.nearClipPlane=.075f;
        eye.farClipPlane=365;
        eye.allowMSAA=true;
        sun=FindAnyObjectByType<Light>();
        sun.shadows=LightShadows.Soft;
        RenderSettings.sun=sun;
        RenderSettings.ambientMode=AmbientMode.Trilight;
        RenderSettings.skybox=new Material(Resources.Load<Shader>("BaySky"));
        RenderSettings.fog=true;
        RenderSettings.fogMode=FogMode.Exponential;
        RenderSettings.fogDensity=.0042f;
        SetLight();
        bay=new BayIsland(transform);
        var player=new GameObject("Explorer");
        player.layer=2;
        body=player.AddComponent<CharacterController>();
        body.center=V(0,.73f,0);
        body.height=1.46f;
        body.radius=.28f;
        body.slopeLimit=56;
        body.skinWidth=.038f;
        body.stepOffset=.34f;
        avatar=ExplorerArt.Create(player.transform);
        net=gameObject.AddComponent<BayNetwork>();
        PreparePlots();
        Place(BayIsland.Spawn,0);
        SetupSounds();
        TrackNext();
        if (testRun) StartCoroutine(CheckBay());
    }

    void OnApplicationFocus(bool focus)
    {
        Application.targetFrameRate=focus ? 30 : 10;
    }

    void SetLight()
    {
        float a=PI*(Day-6)/12;
        float sunUp=SmoothStep(0,1,InverseLerp(-.18f,.32f,Sin(a)));
        float dusk=sunUp*(1-SmoothStep(0,1,InverseLerp(.13f,.59f,Sin(a))));
        Vector3 dir=V(Cos(a),Max(.14f,Sin(a)),-.42f).normalized;
        sun.transform.rotation=Quaternion.LookRotation(-dir);
        sun.color=Color.Lerp(C(0xaecaff),Color.Lerp(C(0xfff1d5),C(0xffac70),dusk),sunUp);
        sun.intensity=Lerp(.22f,1.32f,sunUp);
        RenderSettings.ambientSkyColor=Color.Lerp(C(0x7587aa),C(0xcbe9ff),sunUp);
        RenderSettings.ambientEquatorColor=Color.Lerp(C(0x50688a),C(0xb0d1d3),sunUp);
        RenderSettings.ambientGroundColor=C(0xbf9b71);
        RenderSettings.fogColor=Color.Lerp(C(0x4b5c86),Color.Lerp(C(0xb7e5fa),C(0xffcba7),dusk),sunUp);
        var sky=Color.Lerp(C(0x122047),Color.Lerp(C(0x398cf3),C(0x9b80bd),dusk),sunUp).linear;
        Shader.SetGlobalVector("_Daylight",new Vector4(sky.r,sky.g,sky.b,Lerp(.27f,1,sunUp)));
        Shader.SetGlobalVector("_SunVector",dir);
        Shader.SetGlobalFloat("_LightLevel",Lerp(.34f,1,sunUp));
    }

    void Place(Vector3 p, float heading)
    {
        body.enabled=false;
        body.transform.SetPositionAndRotation(p+Vector3.up*.07f,Yaw(heading));
        velocity=Vector3.zero; vertical=-1;
        body.enabled=true;
        yaw=heading; pitch=6; cameraReady=false;
    }

    void Update()
    {
        float dt=Min(Time.deltaTime,.085f);
        time+=dt;
        SetLight();
        bay.Tick(time);
        var k=Keyboard.current;
        if(!testRun && !sailing && k!=null) ReadControls(k);
        if(sailing) FerryRide(dt);
        else if(!testRun)
        {
            Walk(page==Page.Explore?k:null,dt);
            if (building && page==Page.Explore && k!=null) PlotInput(k);
            StampNearby();
        }
        else body.Move(Vector3.down*.12f);
        float speed=new Vector2(velocity.x,velocity.z).magnitude;
        bool grounded=sailing || body.isGrounded || (!body.enabled);
        avatar.Pose(speed,grounded,dt);
        net.SubmitPose(Here,body.transform.eulerAngles.y,speed,grounded);
        MoveFriends(dt);
        Follow(dt);
    }

    void ReadControls(Keyboard k)
    {
        if(k.escapeKey.wasPressedThisFrame)
        {
            if(building) SetBuild(false);
            else Show(page==Page.Explore?Page.Menu:Page.Explore);
            return;
        }
        if(page==Page.Crew && GUIUtility.keyboardControl!=0) return;
        if(k.jKey.wasPressedThisFrame) Show(page==Page.Journal?Page.Explore:Page.Journal);
        if(k.mKey.wasPressedThisFrame) Show(page==Page.Crew?Page.Explore:Page.Crew);
        if(page==Page.Ferryman && k.eKey.wasPressedThisFrame) { Board(); return; }
        if(page!=Page.Explore) return;
        if(k.tabKey.wasPressedThisFrame) hud=!hud;
        if(k.hKey.wasPressedThisFrame) { Place(BayIsland.Stations[3],180); Notice("Hearth Meadow   /   B to build"); }
        if(k.bKey.wasPressedThisFrame) SetBuild(!building);
        if(!building && k.eKey.wasPressedThisFrame && (distanceToPier<3.8f || distanceToFar<4.1f))
            Show(Page.Ferryman);
    }

    void Walk(Keyboard k,float dt)
    {
        Vector2 axis=Vector2.zero;
        bool fast=false;
        if(k!=null)
        {
            var mouse=Mouse.current;
            if(mouse!=null)
            {
                if(mouse.rightButton.isPressed || (!building && mouse.leftButton.isPressed))
                {
                    var drag=mouse.delta.ReadValue();
                    yaw+=drag.x*.19f; pitch-=drag.y*.15f;
                }
                zoom=Clamp(zoom-Clamp(mouse.scroll.ReadValue().y,-1,1)*.42f,2.6f,9.8f);
            }
            int Held(Key key) => k[key].isPressed ? 1:0;
            yaw+=(Held(Key.RightArrow)-Held(Key.LeftArrow))*104*dt;
            pitch+=(Held(Key.DownArrow)-Held(Key.UpArrow))*58*dt;
            pitch=Clamp(pitch,-12,58);
            yaw=Repeat(yaw+180,360)-180;
            axis=new Vector2(Held(Key.D)-Held(Key.A),Held(Key.W)-Held(Key.S));
            fast=k.leftShiftKey.isPressed || k.rightShiftKey.isPressed;
            if(k.spaceKey.wasPressedThisFrame && body.isGrounded) vertical=6.25f;
        }
        Vector3 wish=Yaw(yaw)*V(axis.x,0,axis.y).normalized*(fast?6.7f:3.7f);
        velocity=Vector3.MoveTowards(velocity,wish,(body.isGrounded?30:12)*dt);
        if(velocity.sqrMagnitude>.03f)
            body.transform.rotation=Quaternion.Slerp(body.transform.rotation,Quaternion.LookRotation(velocity),1-Exp(-15*dt));
        vertical=body.isGrounded && vertical<0 ? -2.6f:Max(-18,vertical-19*dt);
        // Wading is fine, but avoid losing the explorer beneath a deep channel.
        bool onPier=Abs(Here.x+2.6f)<1.94f && Here.z> -1.8f && Here.z<8.5f ||
                     Abs(Here.z-24.1f)<1.96f && Here.x>13.97f && Here.x<24.5f;
        Vector3 next=Here+velocity*dt;
        if(!onPier && BayIsland.Height(next.x,next.z)<-.28f && Here.y<.13f)
        {
            if(BayIsland.Height(next.x,next.z)<BayIsland.Height(Here.x,Here.z))
                velocity=Vector3.zero;
        }
        body.Move((velocity+Vector3.up*vertical)*dt);
        if(Here.y<-.65f)
        {
            Place(Here.x>9?BayIsland.FarPier:BayIsland.Pier,180);
            Notice("Back on dry land");
        }
        if(body.isGrounded && velocity.sqrMagnitude>.1f)
        {
            stride+=velocity.magnitude*dt;
            if(stride>1.56f){ stride=0; StepSound(onPier); }
        }
    }

    void Follow(float dt)
    {
        float angle=building ? Max(30,pitch) : pitch;
        Quaternion look=Quaternion.Euler(angle,yaw,0);
        Vector3 pivot=Here+Vector3.up*(sailing?1.8f:1.64f);
        float reach=sailing?8.8f:zoom;
        Vector3 back=look*Vector3.back;
        var triggers=sailing ? QueryTriggerInteraction.Ignore : QueryTriggerInteraction.Collide;
        if(Physics.SphereCast(pivot,.19f,back,out RaycastHit hit,reach,1,triggers))
            reach=Max(.67f,hit.distance-.1f);
        Vector3 eyePos=pivot+back*reach;
        eyePos.y=Max(eyePos.y, .54f);
        eye.transform.SetPositionAndRotation(cameraReady ? Vector3.Lerp(eye.transform.position,eyePos,1-Exp(-20*dt)):eyePos,look);
        cameraReady=true;
    }

    void MoveFriends(float dt)
    {
        foreach(var pair in net.Remotes)
        {
            var p=pair.Value;
            if(!visitors.TryGetValue(pair.Key,out var other))
            {
                var t=new GameObject("Visitor "+pair.Key).transform;
                t.position=p.position;
                other=ExplorerArt.Create(t);
                visitors.Add(pair.Key,other);
            }
            Transform tr=other.transform.parent;
            tr.position=Vector3.Lerp(tr.position,p.position,1-Exp(-17*dt));
            tr.rotation=Quaternion.Slerp(tr.rotation,Yaw(p.yaw),1-Exp(-17*dt));
            other.Pose(Time.unscaledTime-p.receivedAt>.3f?0:p.speed,p.grounded,dt);
        }
        gone.Clear();
        foreach(var v in visitors) if(!net.Remotes.ContainsKey(v.Key)) gone.Add(v.Key);
        foreach(ulong id in gone) { Destroy(visitors[id].transform.parent.gameObject); visitors.Remove(id); }
    }

    void Board()
    {
        outbound=distanceToPier<distanceToFar;
        Show(Page.Explore);
        sailing=true; boatT=0;
        body.enabled=false;
        velocity=Vector3.zero; vertical=0;
        cameraReady=false;
        Chime();
    }

    void FerryRide(float dt)
    {
        boatT=Min(1,boatT+dt/9.5f);
        float t=SmoothStep(0,1,boatT);
        if(!outbound) t=1-t;
        var a=BayIsland.Mooring; var b=BayIsland.FarMooring;
        // Both docks face north. Ease out alongside the pier, then follow the
        // deeper eastern channel with a tangent parallel to the arrival berth.
        var c=V(a.x,0,12.6f); var d=V(b.x,0,8.8f);
        var middle=Vector3.Lerp(c,d,t);
        var near=Vector3.Lerp(Vector3.Lerp(a,c,t),middle,t);
        var far=Vector3.Lerp(middle,Vector3.Lerp(d,b,t),t);
        Vector3 p=Vector3.Lerp(near,far,t);
        var heading=Quaternion.LookRotation((far-near)*(outbound?1:-1));
        bay.ferry.SetPositionAndRotation(p,heading);
        body.transform.SetPositionAndRotation(p+heading*V(0,.72f,2.58f),heading);
        yaw=heading.eulerAngles.y+(outbound?-72:72);
        pitch=9;
        if(boatT<1) return;
        sailing=false;
        bay.ferry.rotation=Quaternion.identity;
        Place((outbound?BayIsland.FarPier:BayIsland.Pier)+Vector3.right*.48f,outbound?45:180);
        if(outbound) pitch=-5;
        Notice(outbound?"Clocktower landing":"Otter Pier");
    }

    void TrackNext()
    {
        target=-1;
        for(int i=0;i<BayIsland.Stations.Length;i++)
            if((progress.stamps&(1<<i))==0) { target=i; break; }
    }

    void StampNearby()
    {
        for(int i=0;i<BayIsland.Stations.Length;i++)
        {
            int bit=1<<i;
            if((progress.stamps&bit)!=0 || Vector3.Distance(Here,BayIsland.Stations[i])>4.2f) continue;
            progress.stamps|=bit;
            if(i==target) TrackNext();
            Save(); Chime();
            Notice(progress.stamps==15?"All four stamps! Your bay journal is complete.":"Stamp collected   /   "+BayIsland.Names[i]);
        }
    }

    void Notice(string text){message=text;messageUntil=Time.unscaledTime+3.3f;}
    void Show(Page p)
    {
        if (building) SetBuild(false);
        page=p; GUIUtility.keyboardControl=0;
    }
}
