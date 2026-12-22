using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    [DllImport("Kitepad")] static extern int KitepadStart();
    [DllImport("Kitepad")] static extern void KitepadRead(out float x,out float y,out float z);
    [DllImport("Kitepad")] static extern void KitepadStop();
    bool nativeGestures, swimming,wading,gripping,climbing;
    float swimAmount;
    Vector3 gesture;

    void StartGestures()
    {
#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
        try { nativeGestures=KitepadStart()!=0; }
        catch(System.DllNotFoundException){ Debug.Log("Using Unity scroll input"); }
#endif
        sensitivity=PlayerPrefs.GetFloat("SwipeRate",1);
        reverseX=PlayerPrefs.GetInt("ReverseX",0)==1;
        reverseY=PlayerPrefs.GetInt("ReverseY",0)==1;
        SetMusicVolume(PlayerPrefs.GetFloat("Music",.8f));
        SetMuted(PlayerPrefs.GetInt("Silent",0)==1);
    }
    void OnApplicationQuit()
    {
        if(nativeGestures) KitepadStop();
        if(resetting)return;
        if(testRun || progress==null) return;
        Save();
        PlayerPrefs.SetFloat("SwipeRate",sensitivity);
        PlayerPrefs.SetInt("ReverseX",reverseX?1:0);
        PlayerPrefs.SetInt("ReverseY",reverseY?1:0);
        PlayerPrefs.SetFloat("Music",musicVolume);
        PlayerPrefs.SetInt("Silent",muted?1:0);
    }
    void Update()
    {
        float dt=Min(Time.deltaTime,.067f);
        if(resetting)return;
        if(atelierLens){castCloseup=atelierLens=false;eye.fieldOfView=56;}
        if(nativeGestures) KitepadRead(out gesture.x,out gesture.y,out gesture.z);
        var k=scriptedKeys??Keyboard.current;
        if(LiveInput && k!=null && (k.f2Key.wasPressedThisFrame || k.backquoteKey.wasPressedThisFrame))
        {
            Words.Set(!Words.Chinese);
            return;
        }
        if(welcome)
        {
            if(k!=null && k.enterKey.wasPressedThisFrame)StartJourney();
            return;
        }
        if(film!=0)
        {
            if(LiveInput)
            {
                if(k!=null && (k.escapeKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame))EndFilm();
                else ProjectFilm(filmTime+Min(.12f,Time.unscaledDeltaTime));
            }
            return;
        }
        if(page==Page.Taking){PickupTick(k);return;}
        if(page==Page.Repose || page==Page.Recovery){RecoveryTick(k);return;}
        bool playing=page==Page.Explore && !sailing;
        if(LiveInput && !sailing && k!=null && !passenger) ReadControls(k);
        if(page==Page.Taking || page==Page.Repose || page==Page.Recovery)return;
        if(page==Page.Garage){GarageView();return;}
        if(page==Page.FieldLog || page==Page.Help || page==Page.Reset || page==Page.LastChance || page==Page.Developer)return;
        if(film!=0)return;
        MuteMotors(muted || page!=Page.Explore);
        if(page==Page.Codex){PositionCover();return;}
        if(page==Page.Explore)UnposeCrowd();
        if(page!=Page.Menu){PersonTick(dt);AureliaTime(dt);LionLifeTick(time,dt);}
        if((page==Page.Menu || InStory) && LiveInput)
        {
            NeighborLens();
            return;
        }
        time+=dt;
        if(Stage!=5)Advance(dt/68);
        SetLight();
        bay.Greeting(Here);
        bay.Tick(time);
        LionTick(dt);
        if(sailing)
        {
            FerryRide(dt);
            if(sailing && LiveInput)ReadView(k,dt);
        }
        else if(passenger)
        {
            if(LiveInput)ReadView(k,dt);
        }
        else if(LiveInput)
        {
            if(page==Page.Explore) Walk(k,dt);
            if(building && page==Page.Explore && k!=null) PlotInput(k);
        }
        else if(walkingKeep)Move(keepAxis,quickKeep,false,dt);
        else if(!swimming && !seated && ride==null && !flying) body.Move(Vector3.down*.12f);

        if(LiveInput && playing && page==Page.Explore && !sailing && !passenger)ActivePlay(Time.unscaledDeltaTime);
        LandmarkTick(dt);
        WinterTick(dt); GarageTick(dt);
        CheckPassages();
        if(page==Page.Taking)return;
        StoryWorld(dt);
        MarketTime(dt);CityTick(dt);BoutiqueTick(dt);bay.LodgeTick(Here,dt);bay.PetalfallDoors(Here,dt);SpiritTick(dt);
        if(page==Page.Explore)ShareStreet(dt);
        float speed=new Vector2(velocity.x,velocity.z).magnitude;
        bool grounded=sailing || body.isGrounded || swimming || !body.enabled;
        swimAmount=MoveTowards(swimAmount,swimming?1:0,dt*4);
        avatar.Pose(speed,grounded,dt,swimAmount,seated||Sledding,climbing,vertical,flightBlend,bankAngle,breathing?SmoothStep(0,1,breathAge/1.6f):0,Afloat,steering);
        float falls=Min((Here-V(-16,0,30)).magnitude,(Here-V(-1160,5,228)).magnitude*.52f);
        falls=Min(falls,(Here-V(30,20,490)).magnitude*.6f);
        falls=Min(falls,(Here-BayIsland.Mill).magnitude*.41f);
        float coast=Max(0,Here.y)*3.2f;
        if(Max(Abs(Here.x),Abs(Here.z))>184 && !swimming && !Afloat)coast*=2;
        UpdateSound(dt,InPalace || Inside || InLodge || InBoutique || bay.InAureliaRoom(Here),swimming||wading,speed,coast,falls,daylight);
        Shader.SetGlobalVector("_ExplorerFoot",new Vector4(Here.x,Here.y,Here.z,grounded && !swimming?1:0));
        Shader.SetGlobalVector("_Swimmer",new Vector4(Here.x,Here.z,swimming||wading?1:0,speed));
        Shader.SetGlobalVector("_Headlights",ride!=null && !Afloat ?
            new Vector4(Sin(Deg2Rad*heading),Cos(Deg2Rad*heading),1-daylight,Here.y) : Vector4.zero);
        Follow(dt);
        if(atelierPlay || atelierChecks)AtelierPortrait(k);
        Weather(dt);
        DrawTracks();
    }

    void ReadControls(Keyboard k)
    {
        if(page==Page.Developer){DeveloperKeys(k);return;}
        if(page==Page.Menu && k.dKey.wasPressedThisFrame){Show(Page.Developer);return;}
        if(previewCast && k.escapeKey.wasPressedThisFrame){previewCast=false;return;}
        if(page==Page.Garage){GarageKeys(k);return;}
        if(NotesInput(k))return;
        if(Sledding && page==Page.Explore){if(k.spaceKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame)EndSled();return;}
        if(page==Page.Menu && ride!=null && !Afloat && k.uKey.wasPressedThisFrame)
        {
            Show(Page.Explore);RecoverCar();return;
        }
        if(page==Page.Coda)
        {
            if(k.escapeKey.wasPressedThisFrame || k.jKey.wasPressedThisFrame)Show(Page.Explore);
            return;
        }
        if(page==Page.Codex){NotesKeys(k);return;}
        if(page==Page.Inquiry){InquiryKey(k);return;}
        if(InStory){ReadStoryKeys(k);return;}
        if(page==Page.Explore && !building && k.lKey.wasPressedThisFrame){OpenLog();return;}
        if(k.jKey.wasPressedThisFrame && !building){Journal();return;}
        if(k.escapeKey.wasPressedThisFrame)
        {
            if(building) SetBuild(false);
            else Show(page==Page.Explore?Page.Menu:Page.Explore);
            return;
        }
        if(k.oKey.wasPressedThisFrame && page==Page.Explore && Lionwind.Near(Here))keepPlan=!keepPlan;
        if(k.mKey.wasPressedThisFrame) Show(page==Page.Map?Page.Explore:Page.Map);
        if(k.iKey.wasPressedThisFrame) {shopNote=""; Show(page==Page.Bag?Page.Explore:Page.Bag);}
        if(page==Page.Ferryman && k.eKey.wasPressedThisFrame) {Board();return;}
        if(page!=Page.Explore) return;
        if(!building && ride==null && k.pKey.wasPressedThisFrame){TradeBoard();return;}
        if(!building && ride==null && k.xKey.wasPressedThisFrame){CatchBreath();return;}
        if(!Inside && !building && k.nKey.wasPressedThisFrame)
        {
            float goal=Day>=6 && Day<19 ? 21:8.5f;
            Advance(Repeat(goal-Day,24));Save();Notice(goal>15?"Nightfall":"Morning");
        }
        if(k.tabKey.wasPressedThisFrame) hud=!hud;
        if(k.hKey.wasPressedThisFrame) Travel(2);
        if(!Inside && ride==null && !building)
        {
            if(k.gKey.wasPressedThisFrame)previewCast=true;
            if(previewCast && k.gKey.wasReleasedThisFrame){previewCast=false;Pulse();return;}
            if(k.tKey.wasPressedThisFrame)ToggleLift();
        }
        if(!flying && !seated && TransportKeys(k))return;
        if(k.bKey.wasPressedThisFrame && !Inside && !swimming && !flying) SetBuild(!building);
        if(!building && k.eKey.wasPressedThisFrame) Interact();
    }

    void Walk(Keyboard k,float dt)
    {
        int Held(Key key)=>k!=null && k[key].isPressed?1:0;
        var axis=V(Held(Key.D)-Held(Key.A),0,Held(Key.W)-Held(Key.S));
        bool fast=Held(Key.LeftShift)+Held(Key.RightShift)>0;
        if(ride!=null)
        {
            Drive(axis.z,axis.x,Held(Key.Space)>0,dt);
            ReadView(k,dt);
            return;
        }
        ReadView(k,dt);
        diveAxis=Held(Key.Space)-Held(Key.Q);
        if(flying){Fly(axis,fast,dt);return;}
        gripping=Held(Key.F)>0 && !building && !Inside;
        if(seated)
        {
            if(axis.sqrMagnitude>0 || Held(Key.Space)>0) Stand();
            return;
        }
        Move(Yaw(yaw)*axis.normalized,fast,k!=null&&k.spaceKey.wasPressedThisFrame,dt);
    }

    void Move(Vector3 direction,bool fast,bool jump,float dt)
    {
        if(SledRide(dt))return;
        float speed=swimming?(fast?(TideBreathing?13.2f:8.3f):3.6f):wading?2.6f:fast?(Energized?9.3f:7.2f):3.9f;
        if(swimming)velocity=Vector3.Lerp(velocity,direction*speed,1-Exp(-(direction.sqrMagnitude>.02f?5.4f:3.7f)*dt));
        else velocity=Vector3.MoveTowards(velocity,direction*speed,(body.isGrounded?30:13)*dt);
        if(velocity.sqrMagnitude>.03f)
            body.transform.rotation=Quaternion.Slerp(body.transform.rotation,Quaternion.LookRotation(velocity),1-Exp(-15*dt));
        if(swimming)
        {
            // Near the surface the swimmer floats. Below the waves, release
            // the depth control to hover beside a ruin or animal.
            float error=-.87f+.041f*Sin(3.4f*time)-Here.y;
            float lift=diveAxis<0 || Here.y< -1.31f ? diveAxis*(fast?7.6f:4.3f) : Clamp(7*error,-1.7f,3);
            if(Here.y< -1.7f && diveAxis==0 && direction.sqrMagnitude>0)
                lift-=Sin(Deg2Rad*pitch)*Vector3.Dot(direction,Aim)*speed*.81f;
            vertical=Lerp(vertical,lift,1-Exp(-10*dt));
            if(TideBreathing && Here.y< -1.7f && diveAxis>0)lift=Max(lift,fast?10.8f:6);
            if(jump && Here.y> -1.1f && diveAxis>=0) {swimming=false;vertical=6.9f; Splash();}
        }
        else if(jump && body.isGrounded) vertical=6.35f;
        else vertical=body.isGrounded && vertical<0 ? -3.7f:Max(-19,vertical-19*dt);
        // Climbing is limited to natural slopes. Houses, gates and trees
        // stay solid and cannot be climbed to bypass a locked entrance.
        climbing=gripping && !swimming && direction.sqrMagnitude>.2f &&
            Physics.Raycast(Here+V(0,.54f,0),direction,out var rockFace,1.17f,1<<3) &&
            rockFace.normal.y>.045f && rockFace.normal.y<.79f;
        if(climbing)
        {
            vertical=fast?5.1f:3.3f;
            velocity=direction*(fast?4:2.5f);
        }
        var before=Here;
        body.Move((velocity+Vector3.up*vertical)*dt);
        if(Lionwind.BelowFoundations(Here)){ReturnToKeep(yaw);return;}
        if(!Inside)
        {
            if(!BayIsland.DryVault(Here) && Here.y<-.72f && !swimming && vertical<=0)
            {
                swimming=true; vertical=Max(-3,vertical*.22f);
                Burst();
                if(building) SetBuild(false);
                Splash();
            }
            if(swimming && Here.y>-.64f && body.isGrounded){swimming=false;Burst();}
            wading=!swimming && !BayIsland.DryVault(Here) && Here.y<-.03f;
            if(Abs(Here.x)>Boundary || Abs(Here.z)>Boundary)
            {
                body.Move(V(Clamp(Here.x,-Boundary,Boundary)-Here.x,0,Clamp(Here.z,-Boundary,Boundary)-Here.z));
                Notice("Open ocean    /    Turn back toward land");
            }
            if(Here.y< -100)Travel(0);
        }
        AssessLanding(before.y,vertical,body.isGrounded);
        var moved=Here-before;
        if(body.isGrounded && !swimming && !climbing)
        {
            stride+=new Vector2(moved.x,moved.z).magnitude;
            bool wood=(Here.z>49 && Here.z<56 && Here.x>7 && Here.x<26 && Abs(Here.y-9.77f)<.3f) || InPalace || Inside || InLodge || InBoutique || bay.InAureliaRoom(Here) || (Abs(Here.y-1.02f)<.13f && (distanceToPier<8||distanceToFar<8));
            if(stride>(fast?1.48f:1.10f)){ stride=0;StepSound(wood);if(!wood)Footfall(); }
        }
    }
}
