using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static BayMesh;

// The scene has one persistent camera, sun and volume. Runtime art is seeded per island.
// Route tables are immutable. The reset marker must survive the single-scene reload.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public sealed partial class Fernwake : MonoBehaviour
{
    enum Page { Explore, Map, Shop, Ferryman, Menu, Bag, Book, Talk, Coda, Codex, Inquiry, Garage, FieldLog, Help, Reset, LastChance, Recovery, Repose, Taking, Developer }
    Page page;
    Camera eye;
    Light sun;
    BayIsland bay;
    CharacterController body;
    ExplorerArt avatar;
    Vector3 velocity;
    float yaw, pitch, zoom=5.35f, vertical, stride, time, boatT;
    bool sailing, outbound, cameraReady;
    float worldHours=9.5f, daylight;
    int DayNumber => 1+FloorToInt(worldHours/24);
    float Day => Repeat(worldHours,24);
    Vector3 Here => body.transform.position;
    Vector3 Aim => Yaw(yaw)*Vector3.forward;
    float distanceToPier => Vector3.Distance(Here,BayIsland.Pier);
    float distanceToFar => Vector3.Distance(Here,BayIsland.FarPier);
    string message="";
    float messageUntil;

    bool hud=true;
    bool testRun;

    void Awake()
    {
        var args=System.Environment.GetCommandLineArgs();
        atelierChecks=System.Array.IndexOf(args,"-neralAtelierChecks")>=0;
        atelierPlay=!atelierChecks && System.Array.IndexOf(args,"-neralAtelier")>=0;
        // Test isolation must be active before loading language settings or opening a save.
        testRun=atelierPlay || atelierChecks || System.Array.IndexOf(args,"-bayCheck")>=0;
        QualitySettings.vSyncCount=0;
        Application.targetFrameRate=30;
        Application.runInBackground=testRun;
        eye=Camera.main;
        eye.fieldOfView=56;
        eye.nearClipPlane=.075f;
        eye.farClipPlane=1540;
        eye.allowMSAA=true;
        var distances=eye.layerCullDistances;
        distances[6]=580;
        eye.layerCullDistances=distances;
        sun=FindAnyObjectByType<Light>();
        sun.shadows=LightShadows.Soft;
        RenderSettings.sun=sun;
        RenderSettings.ambientMode=AmbientMode.Trilight;
        RenderSettings.skybox=new Material(Resources.Load<Shader>("BaySky"));
        RenderSettings.fog=true;
        RenderSettings.fogMode=FogMode.Exponential;
        RenderSettings.fogDensity=.00145f;
        SetLight();
        Words.Start(testRun,transform);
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

        PreparePlots();
        RestoreLandmarks();
        Place(Stage==5?BayIsland.AureliaBed:BayIsland.AureliaSpawn,Stage==5?90:0);
        pitch=3; zoom=desiredZoom=4.35f;
        if(progress.onStair && Stage!=5 && BayIsland.OnIncenseSteps(progress.stair))Place(progress.stair,progress.stairYaw);
        if(!testRun && progress.localResume && Stage!=5 && !progress.onStair)
            RestoreFoothold();
        SetupSounds();
        StartGestures();
        PrepareLife();
        Furnish();
        SetUpStory();
        PrepareAurelia();
        MakeWinter();
        MakeJourney();
        MakeTrade();
        for(int i=0;i<2;i++)bay.wavePlots[i].gameObject.SetActive((progress.samples&(1<<i))!=0);
        SetLight();
        if(atelierPlay || atelierChecks){StartAtelier();return;}
        if(returnToBridge){
            returnToBridge=false;
            Follow(.1f);welcome=true;StartJourney();
        }
        else if(!testRun){Follow(.1f);welcome=true;}
        if(ResetTrial)StartCoroutine(RestartCheck());
        else if(testRun)StartCoroutine(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bayPerf")>=0 ? Benchmark() : CheckBay());
    }

    void OnApplicationFocus(bool focus)
    {
        if(!focus){previewCast=false;ClearDeveloperPin();}
        Application.targetFrameRate=focus || testRun ? 30 : 10;
        if(nativeGestures)KitepadRead(out _,out _,out _);
        gesture=Vector3.zero;
    }

    void SetLight()
    {
        float a=PI*(Day-6)/12;
        float sunUp=SmoothStep(0,1,InverseLerp(-.18f,.32f,Sin(a)));
        daylight=sunUp;
        float dusk=sunUp*(1-SmoothStep(0,1,InverseLerp(.13f,.59f,Sin(a))));
        Vector3 dir=V(Cos(a),Max(.14f,Sin(a)),.33f).normalized;
        sun.transform.rotation=Quaternion.LookRotation(-dir);
        sun.color=Color.Lerp(C(0xaecaff),Color.Lerp(C(0xffedc6),C(0xffac70),dusk),sunUp);
        sun.intensity=Lerp(.22f,1.32f,sunUp);
        RenderSettings.ambientSkyColor=Color.Lerp(C(0x7587aa),C(0xcbe9ff),sunUp);
        RenderSettings.ambientEquatorColor=Color.Lerp(C(0x50688a),C(0xb0d1d3),sunUp);
        RenderSettings.ambientGroundColor=C(0xbf9b71);
        RenderSettings.fogColor=Color.Lerp(C(0x4b5c86),Color.Lerp(C(0xaddafb),C(0xffcba7),dusk),sunUp);
        var sky=Color.Lerp(C(0x122047),Color.Lerp(C(0x1d83e7),C(0x9b80bd),dusk),sunUp).linear;
        Shader.SetGlobalVector("_Daylight",new Vector4(sky.r,sky.g,sky.b,Lerp(.27f,1,sunUp)));
        Shader.SetGlobalVector("_SunVector",dir);
        Shader.SetGlobalFloat("_LightLevel",Lerp(.34f,1,sunUp));
    }

    void Place(Vector3 p, float heading)
    {
        atCasement=false;casementBlend=0;
        fallDistance=0;
        seated=false;
        body.enabled=false;
        body.transform.SetPositionAndRotation(p+Vector3.up*.07f,Yaw(heading));
        velocity=Vector3.zero; vertical=-1;messageUntil=0;
        body.enabled=true;
        body.Move(Vector3.down*.22f);
        swimming=wading=climbing=gripping=flying=false;
        // Relocation has no intermediate frames to blend through.
        // Discard an old swim stroke or bank before posing at the new stop.
        launchVertical=flightBlend=swimAmount=bankAngle=0;
        descending=false;
        foreach(var trail in slip)if(trail){trail.emitting=false;trail.Clear();}
        yaw=heading; pitch=6; ResetView();
    }

    void Board()
    {
        outbound=distanceToPier<distanceToFar;
        Show(Page.Explore);
        sailing=true; boatT=0;
        body.enabled=false;
        velocity=Vector3.zero; vertical=0;
        ResetView();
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
        // Keep the line from the bow to the camera clear of the canopy,
        // even as the ferry turns and the view catches up.
        ferryView=heading.eulerAngles.y+(outbound?-87:87);
        if(!cameraReady){yaw=ferryView;pitch=9;}
        else if(!freeLook && !recentering)yaw=LerpAngle(yaw,ferryView,1-Exp(-6*dt));
        if(boatT<1) return;
        sailing=false;
        bay.ferry.rotation=Quaternion.identity;
        Place((outbound?BayIsland.FarPier:BayIsland.Pier)+Vector3.right*.48f,outbound?45:180);
        if(outbound) pitch=-5;
        Notice(outbound?"Clocktower landing":"Otter Pier");
    }

    void Notice(string text){message=text;messageUntil=Time.unscaledTime+3.3f;}
    void Show(Page p)
    {
        if(page==Page.Developer || p==Page.Developer)ChangeDeveloperPage(p);
        if(page==Page.Codex && p!=Page.Codex)PutAway();
        if (building) SetBuild(false);
        if(page==Page.Talk && p!=Page.Talk)
        {
            if(encounter==4)soundscape?.GateCall(0);
            avatar.gameObject.SetActive(true);
        }
        previewCast=false;
        if(p==Page.FieldLog)hintLevel=0;
        page=p; GUIUtility.keyboardControl=0;
        if(p==Page.Talk)
        {
            avatar.gameObject.SetActive(false);
            Portrait();
        }
    }
}
