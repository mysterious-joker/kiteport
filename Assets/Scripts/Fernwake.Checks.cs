using System.Collections;
using System.IO;
using UnityEngine;
using static BayMesh;

// A short opt-in check of the packaged game. This always uses an isolated temporary save.
public sealed partial class Fernwake
{
    IEnumerator CheckBay()
    {
        string folder=Path.Combine(Application.temporaryCachePath,"KiteportChecks");
        Directory.CreateDirectory(folder);
        Debug.Log("BAY ARTIFACTS "+folder);
        bool failed=false;
        void Expect(bool value,string label)
        {
            if(!value){ failed=true; Debug.LogError("BAY FAIL "+label); }
            else Debug.Log("BAY PASS "+label);
        }
        IEnumerator Photo(string name)
        {
            yield return null;
            yield return null;
            yield return new WaitForEndOfFrame();
            var image=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(folder,name+".png"),image.EncodeToPNG());
            Destroy(image);
        }
        for(int i=0;i<4;i++) yield return null;
        foreach(var shader in new[]{"Island","Lagoon","BaySky","Aurora","Spray"})
            Expect(Resources.Load<Shader>(shader).isSupported,shader+" shader");
        var bounds=new Bounds(Here,Vector3.zero);
        foreach(var renderer in avatar.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(renderer.bounds);
        Expect(bounds.size.y>1.25f && bounds.size.y<1.89f,"avatar height "+bounds.size.y);
        yield return Photo("Outlook");
        hud=false;
        yield return Photo("Bay");
        if(System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-bayMix"))
        {
            var recorder=eye.gameObject.AddComponent<BayMixCheck>();
            float start=Time.realtimeSinceStartup,nextStep=2;
            while(Time.realtimeSinceStartup-start<9.35f)
            {
                float now=Time.realtimeSinceStartup-start;
                if(now>=nextStep && nextStep<7)
                {
                    StepSound(nextStep>4.5f);
                    nextStep+=.43f;
                }
                yield return null;
            }
            Expect(recorder.Finish(Path.Combine(folder,"Mix.wav")),"game audio mix");
            Destroy(recorder);
        }
        var at=Here;
        for(int i=0;i<150;i++)
        {
            float z=at.z+.13f*(i+1);
            body.Move(V(BayIsland.Trail(z)-Here.x,-.095f,z-Here.z));
        }
        Expect(distanceToPier<3 && body.isGrounded && Here.y>.96f,"walk from overlook to pier");
        cameraReady=false;
        pitch=4;zoom=4.35f; hud=false;
        yield return Photo("Crossing");

        Show(Page.Ferryman);
        yield return Photo("Pip");
        Board();
        for(int i=0;i<46;i++) FerryRide(.1f);
        yield return Photo("Ferry");
        bool Visible() => !Physics.Linecast(Here+Vector3.up*1.25f,eye.transform.position,1,QueryTriggerInteraction.Collide);
        Expect(Visible(),"clear view of explorer aboard");
        for(int i=0;i<105 && sailing;i++) FerryRide(.1f);
        Expect(Vector3.Distance(Here,BayIsland.FarPier)<1 && !sailing,"ferry arrival");
        yield return Photo("Landing");
        Expect(Visible(),"clear view on the far dock");
        Place(BayIsland.FarPier,24);
        yaw=-141; pitch=3; zoom=3.3f;
        yield return Photo("Harbor");
        Board();
        for(int i=0;i<105 && sailing;i++) FerryRide(.1f);
        Expect(Vector3.Distance(Here,BayIsland.Pier)<1 && !sailing,"return trip");
        Expect(nativeGestures,"Mac gesture reader initialized");
        Place(BayIsland.Spawn,0);
        float savedRate=sensitivity;
        bool savedX=reverseX, savedY=reverseY;
        sensitivity=1;reverseX=reverseY=false;
        const float frame=1/30f;
        void Look(Vector3 fingers,bool reset=false)
        {
            SteerView(fingers,Vector3.zero,reset,frame);
            Follow(frame);
        }
        Look(V(40,0,0));
        Expect(eye.transform.forward.x>.07f && Mathf.Abs(pitch-6)<.001f,"right swipe turns the rendered view right");
        Look(V(0,60,.85f));
        Expect(eye.transform.forward.y>-.01f && desiredZoom<4,"up swipe raises view and pinch zooms");
        Look(V(-24,0,0));
        float stopped=yaw;
        var still=eye.transform.rotation;
        for(int i=0;i<45;i++)Look(Vector3.zero);
        Expect(stopped<3 && stopped>1 && yaw==stopped && Quaternion.Angle(still,eye.transform.rotation)<.05f,"immediate reversal and no drift after release");
        float holdPitch=pitch;
        Look(V(60,3,0));
        Expect(pitch==holdPitch,"nearly horizontal gesture holds horizon");
        reverseX=reverseY=true;
        float beforeYaw=yaw;
        Look(V(26,26,0));
        Expect(yaw<beforeYaw && pitch>holdPitch,"independent swipe direction controls");
        reverseX=reverseY=false;
        for(int i=0;i<16;i++)Look(V(0,44,0));
        Expect(Mathf.Abs(pitch+52)<.01f && eye.transform.forward.y>.77f &&
               eye.transform.position.y>Here.y,"ground clearance keeps skyward aim");
        Look(Vector3.zero,true);
        float turning=pitch;
        Look(V(0,24,0));
        Expect(!recentering && pitch<turning,"swipe cancels recenter immediately");

        Place(BayIsland.Spawn,0);
        desiredZoom=zoom=4.35f;
        Look(Vector3.zero);
        var wall=new GameObject("Camera test panel");
        wall.transform.position=Here+V(0,1.4f,-2.4f);
        wall.AddComponent<BoxCollider>().size=V(6,6,.2f);
        Physics.SyncTransforms();
        Look(Vector3.zero);
        float shortened=cameraArm;
        wall.SetActive(false);Destroy(wall);
        Physics.SyncTransforms();
        Look(Vector3.zero);
        Expect(shortened<2.35f && cameraArm>shortened && cameraArm<zoom && yaw==0,"camera eases back after obstruction");
        Place(V(-490,-1.29f,158),0);
        swimming=true;swimAmount=1;pitch=0;
        Look(Vector3.zero);
        var waterEye=eye.transform.position;
        body.Move(Vector3.down*.04f);
        Look(Vector3.zero);
        Expect(Vector3.Distance(waterEye,eye.transform.position)<.1f,"smooth waterline crossing");
        swimAmount=0;
        sensitivity=savedRate;
        reverseX=savedX;reverseY=savedY;
        var stone=bay.shorelineRock;
        Place(BayIsland.Ground(stone.x+2,stone.z),-90);
        for(int i=0;i<28;i++)Move(Vector3.left,false,false,1/30f);
        Expect(Here.x>stone.x+.73f,"shore boulder blocks explorer");

        Place(BayIsland.Ground(6,0),0);
        bool shallows=false;
        for(int i=0;i<102;i++)
        {
            Move(Vector3.forward,false,false,1/30f);
            shallows|=wading;
        }
        Expect(shallows && swimming && Here.z>7 && Here.y> -1.11f,"wade into deep water and float");
        yaw=-17; pitch=11;
        for(int i=0;i<10;i++) yield return null;
        yield return Photo("Swim");
        for(int i=0;i<120;i++)Move(Vector3.back,false,false,1/30f);
        Expect(!swimming && !wading && body.isGrounded && Here.y>0,"swim back to shore");
        Place(BayIsland.Stops[2],180);
        var site=BayIsland.Ground(13,-32);
        Expect(Build(0,site,0),"place bench");
        Expect(!Build(2,site,0),"block overlap");
        Expect(!IsPlot(BayIsland.Spawn),"protected panorama");
        var copy=JsonUtility.FromJson<SaveData>(File.ReadAllText(saveFile));
        Expect(copy.home.Count==1 && copy.home[0].position==site,"disk save round trip");
        Expect(Remove(copy.home[0].id) && progress.home.Count==0,"remove bench");
        Place(orchards[0]+Vector3.right,0);
        Interact();
        Expect(progress.fruit==3 && Orchard()<0,"harvest once per day");

        worldHours=12;
        for(int i=0;i<bay.doors.Length;i++)
        {
            Place(bay.doors[i],bay.facingDoor[i]);
            yield return null;
            Expect(Door()==i && body.isGrounded,"doorstep "+i);
            Interact();
            if(!Inside){ Expect(false,"enter "+i);continue; }
            for(int j=0;j<35;j++) Move(Vector3.forward,false,false,1/30f);
            Expect(room==i && NearCounter && body.isGrounded,"walk to service in "+BayIsland.Shops[i]);
            velocity=Vector3.zero;
            yield return Photo("Room"+i);
            Interact();
            Expect(page==Page.Shop,"action "+i);
            if(i==0){Trade(false);Expect(progress.coins==48 && progress.fruit==0,"sell fruit");}
            if(i<5){ Trade(true);Expect(Count(i)==1,"purchase "+i); }
            if(i==1){hud=true;yield return Photo("Shop");hud=false;}
            if(i==5){UseItem(1); Expect(progress.decor==1 && progress.bouquets==0,"decorate home");}
            Show(Page.Explore);
            if(i==6)
            {
                Place(V(-4.06f,RoomBase,-1.56f),0);
                Interact();
                Expect(seated && !body.enabled,"rest on sofa");
                yield return Photo("Seat");
                Interact();
                Expect(!seated && body.enabled,"stand from sofa");
                Place(V(0,RoomBase,.2f),180);
            }
            for(int j=0;j<48;j++)Move(Vector3.back,false,false,1/30f);
            Interact();
            Expect(!Inside && Door()==i,"return to door "+i);
            if(Inside)ExitRoom();
        }
        worldHours=23;
        EnterRoom(0);Expect(!Inside,"closed shop");
        Rest();Expect(Orchard()==-1 && progress.harvested.Count==0 && Open(0),"next morning and harvest reset");
        copy=JsonUtility.FromJson<SaveData>(File.ReadAllText(saveFile));
        Expect(copy.decor==1 && copy.books==1 && copy.coins==11 && copy.dayNumber==2,"persistent purchases and day");
        Travel(1);
        yield return Photo("Market");
        Travel(4);yaw=0;
        yield return Photo("Springs");
        Travel(5);pitch=1;
        yield return Photo("Blossom");
        for(int i=0;i<270;i++)Move(Vector3.back,false,false,1/30f);
        Expect(Here.z< -95 && !swimming,"walk across Blossom River");
        Travel(6);
        yield return Photo("Cape");
        Travel(7);
        yield return Photo("Strand");
        var grazer=bay.GrazerPosition(0);
        progress.fruit=1;
        Place(BayIsland.Ground(grazer.x,grazer.z-2.86f),0);
        Interact();
        Expect(progress.fruit==0 && bay.Eating(0,time),"feed hornback");
        yield return Photo("Herd");
        Travel(8);zoom=6;
        yield return Photo("Museum");
        for(int i=0;i<120;i++) Move(Vector3.forward,false,false,1/30f);
        Expect(Door()==7,"walk up museum steps");
        Place(BayIsland.FarPier,90);
        for(int i=0;i<142;i++) Move(Vector3.right,false,false,1/30f);
        Expect(Here.x>33.35f,"ferry landing to museum lane");
        Travel(0);hud=true; Show(Page.Map);
        yield return Photo("Map");
        Show(Page.Menu);
        yield return Photo("Menu");
        Show(Page.Explore);
        hud=false;
        string[] names={"Bay","Suns","Winter","Gardens","Bronze","Pearl","Meridian","Neon","Court","Climb","Petal","Grove","Wells","Keep","Elephants","Pass"};
        for(int i=1;i<Ports.Length;i++)
        {
            worldHours=i==7?20.7f:9.4f;
            Visit(i);
            Expect((Here-Ports[i].spot).sqrMagnitude<4 && (body.isGrounded || swimming),"atlas "+names[i]+" "+Here);
            yield return Photo(names[i]);
            if(i==2){worldHours=22;yield return Photo("Aurora");}
        }
        void RunMotor(float sec,float throttle=1,float angle=0)
        {
            if(ride==null)return;
            for(int i=0;i<sec*30;i++)Drive(throttle,angle,false,1/30f);
        }
        void Course(Vector3 p,float h,float sec,Vector3 dest,float radius,string label)
        {
            Dismount();Place(p,h);Mount(1);
            RunMotor(sec);
            Expect(ride!=null && (Here-dest).magnitude<radius,label+" "+Here);
            Dismount();
        }
        Place(V(-910,5.18f,-560),-90);
        worldHours=21;Mount(1);RunMotor(1.8f); pitch=1;
        yield return Photo("Manta");
        Dismount();
        worldHours=10;
        Visit(6);Mount(0);RunMotor(6);
        Expect(ride!=null && Here.z< -152,"Tern drives on main avenue "+Here);
        yield return Photo("Drive");
        RunMotor(.72f,1,1);
        Expect(heading>188,"steering");
        Look(V(55,0,0));
        float heldView=yaw;
        for(int i=0;i<80;i++)
        {
            time+=frame;
            if(ride!=null)Drive(0,0,false,frame);
            Look(Vector3.zero);
        }
        Expect(yaw==heldView && freeLook && Mathf.Abs(Mathf.DeltaAngle(yaw,heading))>1,"driver keeps chosen view beyond old timer");
        for(int i=0;i<36;i++)Look(Vector3.zero,i==0);
        Expect(!freeLook && Mathf.Abs(Mathf.DeltaAngle(yaw,heading))<.1f,"R returns to driving direction");
        Dismount();Expect(body.enabled && avatar.gameObject.activeSelf,"exit driver's seat");
        Course(V(-740,5.2f,-20),0,8,V(-740,9,337),8,"through Kestrel tunnel");
        Course(V(-740,9.2f,365),90,26,V(680,9,365),9,"bridge from city to desert");
        Course(V(935,9.2f,690),0,10,V(935,32,1165),9,"drive through ice wall");
        Course(V(-123,5.24f,-20),-90,12,V(-715,5,-20),10,"home bay to Meridian");
        Course(V(123,5.24f,-20),90,13,V(775,5,-20),10,"east causeway");
        Visit(15);Mount(1);
        foreach(var leg in BayIsland.Roads)
        {
            if(leg.a.x<835 || leg.a.z> -560 || leg.b.z> -600)continue;
            Vector3 to=leg.b-Here;
            heading=Mathf.Atan2(to.x,to.z)*Mathf.Rad2Deg;
            for(int i=0;i<520 && ride!=null && (Here-leg.b).sqrMagnitude>1.7f;i++)Drive(1,0,false,1/30f);
            Expect(ride!=null && (Here-leg.b).sqrMagnitude<2,"Glassback road to "+leg.b+" reached "+Here);
        }
        Dismount();
        Place(V(620,9.12f,365),0); pitch=-12; cameraReady=false;
        yield return Photo("Seal");
        Place(V(1075,215.12f,-1020),0);pitch=4; cameraReady=false;
        yield return Photo("Bridge");
        // Resting earlier in the checks changes the running speed. Stop
        // when we reach the bell, before continuing over the far cliff.
        for(int i=0;i<480 && Here.z< -925;i++)Move(Vector3.forward,true,false,1/30f);
        Expect(Here.z>= -925 && body.isGrounded && FieldPrompt(false).Contains("cloud bell"),"cross celestial bridge to bell "+Here);
        Place(V(935,9.13f,730),0);pitch=-17; cameraReady=false;
        yield return Photo("Divide");
        Visit(4);Mount(2);RunMotor(8);
        pitch=-6; cameraReady=false;
        yield return Photo("Yacht");
        RunMotor(6.4f);
        Expect(Afloat && Here.z>348,"sailing towards the guardian "+Here);
        yield return Photo("Boat");
        RunMotor(4);
        Expect(Afloat && Here.z>409,"sail under the guardian "+Here);
        Dismount();
        Visit(4);
        diveAxis=-1;
        for(int i=0;i<90;i++)Move(Vector3.zero,true,false,1/30f);
        Expect(swimming && Here.y< -20,"dive to the reefs "+Here);
        diveAxis=0;
        float depth=Here.y;
        for(int i=0;i<30;i++)Move(Vector3.zero,false,false,1/30f);
        Expect(Mathf.Abs(Here.y-depth)<1,"hover at depth");
        diveAxis=1;
        for(int i=0;i<125;i++)Move(Vector3.zero,true,false,1/30f);
        Expect(swimming && Here.y> -1.1f && Here.y<0,"resurface");
        diveAxis=0;
        Place(V(-1160,-.8f,190),0);swimming=true;
        pitch=-11; yield return Photo("Veil");
        for(int i=0;i<362;i++)Move(Vector3.forward,true,false,1/30f);
        Expect(Here.z>259 && !swimming,"behind the waterfall "+Here);
        pitch=-4; cameraReady=false;
        yield return Photo("Vault");
        Place(V(-490,-.8f,202),-90);swimming=true;Mount(2);
        RunMotor(85);
        Expect(Afloat && Here.x< -1770,"strait to western ocean "+Here);
        Dismount();
        Place(V(30,5.1f,411),0);
        for(int i=0;i<840;i++)Move(Vector3.forward,true,false,1/30f);
        Expect(Here.y>64 && Here.z>557,"climb hanging gardens "+Here);
        Place(V(286,12.1f,-1160),90);
        for(int i=0;i<3000;i++)Move(Vector3.right,true,false,1/30f);
        Expect(Here.x>880 && Here.y>214,"walk up incense steps "+Here);
        // Probe the landward face of the eastern highlands for a steep
        // section. The actual terrain collider is used for the handhold.
        bool foundGrip=false;
        for(int x=1480;x<1670 && !foundGrip;x+=2)
        {
            if(!Physics.Raycast(V(x,410,-910),Vector3.down,out var rock,480,1<<3) || rock.normal.y>.63f)continue;
            Place(rock.point,90);
            gripping=true;
            var uphill=Vector3.ProjectOnPlane(-rock.normal,Vector3.up).normalized;
            float initialY=Here.y;
            for(int n=0;n<16;n++)
            {
                Move(uphill,true,false,1/30f);
                foundGrip|=climbing && Here.y>initialY+.2f;
            }
        }
        Expect(foundGrip,"grip steep terrain");
        Place(V(620,7.1f,493),0);
        for(int i=0;i<407;i++)Move(Vector3.forward,true,false,1/30f);
        Expect(Here.z>581,"walk inside pyramid "+Here);
        yield return Photo("Tomb");
        worldHours=12;
        Place(V(-925,5.2f,-35),180);Interact();
        Expect(room==1,"Meridian merchant");
        ExitRoom();Expect(Here.x< -920 && Here.z< -33,"return to city");
        Place(V(581,32.2f,1128),-90);Interact();
        Expect(room==6,"Winterglass lodging");
        ExitRoom();Expect(Here.z>1120 && Here.y<33,"return to village");
        progress.coins=120;
        foreach(var seller in BayIsland.Traders)
        {
            Place(seller.at+Yaw(seller.facing)*Vector3.forward*1.7f,seller.facing+180);
            int oldCount=Count(seller.item);
            Interact();
            Expect(Count(seller.item)==oldCount+1,"open market trade "+seller.at);
        }
        for(int i=0;i<Relics.Length;i++)
        {
            Place(Relics[i].p,0);
            int coins=progress.coins;
            Interact();Interact();
            Expect(progress.coins==coins+12 && (progress.finds&(1<<i))!=0,"discovery once "+Relics[i].thing);
        }
        Expect(JsonUtility.FromJson<SaveData>(File.ReadAllText(saveFile)).finds==progress.finds,"discovery persistence");
        File.Delete(saveFile);
        Debug.Log(failed?"BAY CHECKS FAILED":"BAY CHECKS COMPLETE");
        Application.Quit(failed?1:0);
    }
}
