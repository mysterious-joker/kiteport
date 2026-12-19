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
    float orbit,tilt, desiredZoom=5.35f, sensitivity=1, cameraArm, swimAmount;
    Vector3 focus;
    bool flipped;
    Vector3 gesture;

    void StartGestures()
    {
#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
        try { nativeGestures=KitepadStart()!=0; }
        catch(System.DllNotFoundException){ Debug.Log("Using Unity scroll input"); }
#endif
        sensitivity=PlayerPrefs.GetFloat("SwipeRate",1);
        flipped=PlayerPrefs.GetInt("ReverseY",0)==1;
        SetMusicVolume(PlayerPrefs.GetFloat("Music",.8f));
        SetMuted(PlayerPrefs.GetInt("Silent",0)==1);
    }
    void OnApplicationQuit()
    {
        if(nativeGestures) KitepadStop();
        if(testRun || progress==null) return;
        Save();
        PlayerPrefs.SetFloat("SwipeRate",sensitivity);
        PlayerPrefs.SetInt("ReverseY",flipped?1:0);
        PlayerPrefs.SetFloat("Music",musicVolume);
        PlayerPrefs.SetInt("Silent",muted?1:0);
    }
    void Update()
    {
        float dt=Min(Time.deltaTime,.067f);
        if(nativeGestures) KitepadRead(out gesture.x,out gesture.y,out gesture.z);
        var k=Keyboard.current;
        if(!testRun && !sailing && k!=null) ReadControls(k);
        if(motor!=null)motor.mute=muted || page!=Page.Explore;
        if(page==Page.Menu && !testRun) return;
        time+=dt;
        Advance(dt/68);
        SetLight();
        bay.Greeting(Here);
        if(!Inside) bay.Tick(time);
        if(sailing) FerryRide(dt);
        else if(!testRun)
        {
            if(page==Page.Explore) Walk(k,dt);
            if(building && page==Page.Explore && k!=null) PlotInput(k);
        }
        else if(!swimming && !seated && ride==null) body.Move(Vector3.down*.12f);

        float speed=new Vector2(velocity.x,velocity.z).magnitude;
        bool grounded=sailing || body.isGrounded || swimming || !body.enabled;
        swimAmount=MoveTowards(swimAmount,swimming?1:0,dt*4);
        avatar.Pose(speed,grounded,dt,swimAmount,seated,climbing);
        float falls=Min((Here-V(-16,0,30)).magnitude,(Here-V(-1160,5,228)).magnitude*.52f);
        falls=Min(falls,(Here-V(30,20,490)).magnitude*.6f);
        float coast=Max(0,Here.y)*3.2f;
        if(Max(Abs(Here.x),Abs(Here.z))>184 && !swimming && !Afloat)coast*=2;
        UpdateSound(dt,Inside,swimming||wading,speed,coast,falls,daylight);
        Shader.SetGlobalVector("_ExplorerFoot",new Vector4(Here.x,Here.y,Here.z,grounded && !swimming?1:0));
        Shader.SetGlobalVector("_Swimmer",new Vector4(Here.x,Here.z,swimming||wading||Afloat?1:0,Afloat?Abs(mph):speed));
        Shader.SetGlobalVector("_Headlights",ride!=null && !Afloat ?
            new Vector4(Sin(Deg2Rad*heading),Cos(Deg2Rad*heading),1-daylight,Here.y) : Vector4.zero);
        Follow(dt);
        Weather(dt);
    }

    void ReadControls(Keyboard k)
    {
        if(k.escapeKey.wasPressedThisFrame)
        {
            if(building) SetBuild(false);
            else Show(page==Page.Explore?Page.Menu:Page.Explore);
            return;
        }
        if(k.mKey.wasPressedThisFrame && !Inside) Show(page==Page.Map?Page.Explore:Page.Map);
        if(k.iKey.wasPressedThisFrame) {shopNote=""; Show(page==Page.Bag?Page.Explore:Page.Bag);}
        if(page==Page.Ferryman && k.eKey.wasPressedThisFrame) {Board();return;}
        if(page!=Page.Explore) return;
        if(!Inside && !building && k.nKey.wasPressedThisFrame)
        {
            float goal=Day>=6 && Day<19 ? 21:8.5f;
            Advance(Repeat(goal-Day,24));Save();Notice(goal>15?"Nightfall":"Morning");
        }
        if(k.tabKey.wasPressedThisFrame) hud=!hud;
        if(k.hKey.wasPressedThisFrame && !Inside) Travel(2);
        if(TransportKeys(k))return;
        if(k.bKey.wasPressedThisFrame && !Inside && !swimming) SetBuild(!building);
        if(!building && k.eKey.wasPressedThisFrame) Interact();
    }

    void RotateView(float horizontal,float verticalSwipe,float magnify)
    {
        orbit+=Clamp(horizontal,-56,56)*sensitivity;
        tilt=Clamp(tilt+Clamp(verticalSwipe,-36,36)*(flipped?-1:1)*sensitivity,-23,65);
        desiredZoom=Clamp(desiredZoom-magnify,2.25f,10.5f);
        if(Inside) {orbit=Clamp(orbit,-38,38);tilt=Clamp(tilt,13,49);}
    }

    void Walk(Keyboard k,float dt)
    {
        Vector3 input=gesture;
        var mouse=Mouse.current;
        if(mouse!=null)
        {
            if(!nativeGestures)
            {
                var scroll=mouse.scroll.ReadValue();
                if(k!=null && (k.leftAltKey.isPressed||k.rightAltKey.isPressed)) input.z=scroll.y*.38f;
                else input=V(scroll.x*13,scroll.y*13,0);
            }
            if(mouse.rightButton.isPressed || (!building && mouse.leftButton.isPressed))
                input+=(Vector3)mouse.delta.ReadValue()*1.48f;
        }
        int Held(Key key)=>k!=null && k[key].isPressed?1:0;
        RotateView(input.x*.135f+(Held(Key.RightArrow)-Held(Key.LeftArrow))*122*dt,
            -input.y*.105f+(Held(Key.DownArrow)-Held(Key.UpArrow))*85*dt,
            input.z+dt*5*(Held(Key.Equals)-Held(Key.Minus)));
        if(ride!=null)
        {
            if(input.sqrMagnitude>.01f || Held(Key.LeftArrow)+Held(Key.RightArrow)>0) lookUntil=time+1.6f;
            if(time>lookUntil && Abs(mph)>.3f) orbit=LerpAngle(orbit,heading,1-Exp(-6*dt));
        }
        yaw=LerpAngle(yaw,orbit,1-Exp(-14*dt));
        pitch=Lerp(pitch,tilt,1-Exp(-14*dt));
        zoom=Lerp(zoom,desiredZoom,1-Exp(-12*dt));
        var axis=V(Held(Key.D)-Held(Key.A),0,Held(Key.W)-Held(Key.S));
        bool fast=Held(Key.LeftShift)+Held(Key.RightShift)>0;
        if(ride!=null){Drive(axis.z,axis.x,Held(Key.Space)>0,dt);return;}
        diveAxis=Held(Key.Space)-Held(Key.Q);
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
        float speed=swimming?(fast?8.3f:3.6f):Inside?3.2f:wading?2.6f:fast?(Energized?9.3f:7.2f):3.9f;
        velocity=Vector3.MoveTowards(velocity,direction*speed,(swimming?9:body.isGrounded?30:13)*dt);
        if(velocity.sqrMagnitude>.03f)
            body.transform.rotation=Quaternion.Slerp(body.transform.rotation,Quaternion.LookRotation(velocity),1-Exp(-15*dt));
        if(swimming)
        {
            // Near the surface the swimmer floats. Below the waves, release
            // the depth control to hover beside a ruin or animal.
            float error=-.87f+.041f*Sin(3.4f*time)-Here.y;
            float lift=diveAxis<0 || Here.y< -1.31f ? diveAxis*(fast?7.6f:4.3f) : Clamp(7*error,-1.7f,3);
            vertical=Lerp(vertical,lift,1-Exp(-11*dt));
            if(jump && Here.y> -1.32f && diveAxis>=0) {swimming=false;vertical=6.9f; Splash();}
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
        if(!Inside)
        {
            if(Here.y<-.72f && !swimming && vertical<=0)
            {
                swimming=true; vertical=-.45f;
                if(building) SetBuild(false);
                Splash();
            }
            if(swimming && Here.y>-.64f && body.isGrounded) swimming=false;
            wading=!swimming && Here.y<-.03f;
            if(Abs(Here.x)>Boundary || Abs(Here.z)>Boundary)
            {
                body.Move(V(Clamp(Here.x,-Boundary,Boundary)-Here.x,0,Clamp(Here.z,-Boundary,Boundary)-Here.z));
                Notice("Open ocean    /    Turn back toward land");
            }
            if(Here.y< -100)Travel(0);
        }
        var moved=Here-before;
        if(body.isGrounded && !swimming && !climbing)
        {
            stride+=new Vector2(moved.x,moved.z).magnitude;
            bool wood=Inside || (Abs(Here.y-1.02f)<.13f && (distanceToPier<8||distanceToFar<8));
            if(stride>(fast?1.48f:1.10f)){ stride=0;StepSound(wood); }
        }
    }

    void Follow(float dt)
    {
        float angle=building?Max(31,pitch):pitch;
        Quaternion look=Quaternion.Euler(angle,yaw,0);
        float reach=sailing?9.3f:Inside?Clamp(zoom+4.5f,7.4f,13):zoom;
        var center=Here+Vector3.up*(sailing?1.75f:Inside?1.1f:Lerp(1.62f,1.25f,swimAmount));
        if(ride!=null)
        {
            center=ride.position+V(0,Afloat?2.24f:1.45f,0);
            reach=zoom+(Afloat?5.7f:3.3f)+Abs(mph)*.031f;
        }
        else if(Inside) center=V(Here.x*.58f,RoomBase+1.15f,Here.z*.54f+.75f);
        else if(!sailing && !building)
        {
            var offset=look*Vector3.right*Min(1.03f,zoom*.21f);
            if(!Physics.SphereCast(center,.21f,offset.normalized,out _,offset.magnitude,WorldMask)) center+=offset;
        }
        focus=cameraReady?Vector3.Lerp(focus,center,1-Exp(-18*dt)):center;
        Vector3 back=look*Vector3.back;
        var triggers=sailing?QueryTriggerInteraction.Ignore:QueryTriggerInteraction.Collide;
        if(!Inside && Physics.SphereCast(focus,.21f,back,out var hit,reach,WorldMask,triggers))
            reach=Max(.48f,hit.distance-.12f);
        cameraArm=cameraReady&&reach>cameraArm?Lerp(cameraArm,reach,1-Exp(-7*dt)):reach;
        Vector3 eyePos=focus+back*cameraArm;
        if(swimming && Here.y< -1.45f)
            eyePos.y=Min(eyePos.y,-.22f);
        else eyePos.y=Max(eyePos.y,.36f);
        if(!Inside && angle<0 && !(swimming && Here.y< -1.45f))
        {
            // The waterline or ground may stop the camera descending. Let the
            // view continue to tilt so a swimmer can look up at a high skyline.
            float slope=Tan(-angle*Deg2Rad);
            var target=focus;
            target.y=Max(focus.y,eyePos.y+slope*Vector2.Distance(new Vector2(eyePos.x,eyePos.z),new Vector2(focus.x,focus.z)));
            eye.transform.SetPositionAndRotation(eyePos,Quaternion.LookRotation(target-eyePos));
            cameraReady=true;
            return;
        }
        if(Inside) eyePos.y=Max(eyePos.y,RoomBase+2.6f);
        eye.transform.SetPositionAndRotation(eyePos,Quaternion.LookRotation(focus-eyePos));
        cameraReady=true;
    }
}
