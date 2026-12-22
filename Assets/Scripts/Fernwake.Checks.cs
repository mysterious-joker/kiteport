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
        var args=System.Environment.GetCommandLineArgs();
        if(DeveloperTrial){
            yield return DeveloperChecks(Expect,Photo);
            Application.Quit(failed?1:0);
            yield break;
        }
        int survey=System.Array.IndexOf(args,"-shoreSheet");
        if(testRun && survey>0 && survey+1<args.Length){
            yield return ShoreSurvey(Expect,folder,args[survey+1]);
            Application.Quit(failed?1:0);yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bayPresence")>=0){
            yield return PresenceChecks(Expect,Photo);
            Application.Quit(failed?1:0);yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bayPortraitSet")>=0){
            yield return CastStudy(Expect,folder);
            Application.Quit(failed?1:0);yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bayStreet")>=0){
            yield return StreetReview(Expect,folder);
            Application.Quit(failed?1:0);yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bayLion")>=0)
        {
            yield return LionReview(Expect,Photo,folder);
            Debug.Log("LION FINISHED / words missing "+Words.Missing);
            Application.Quit(failed?1:0);yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bayTownReel")>=0)
        {
            yield return TownReel(folder);
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bayHeritage")>=0)
        {
            yield return HeritageWalk(Expect,Photo);
            Debug.Log("HERITAGE FINISHED / words missing "+Words.Missing);
            if(File.Exists(saveFile))File.Delete(saveFile);
            Application.Quit(failed?1:0);yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bayCrowd")>=0){
            yield return CrowdReview(true,Expect,Photo);Application.Quit(failed?1:0);yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bayKeys")>=0){
            yield return InputRoute(Expect,Photo);yield break;
        }
        bool lang=Words.Chinese;
        Expect(Application.productName=="Neral" && Words.Zh("Neral")=="尼拉尔","Neral title and localized planet name");
        Follow(.1f);welcome=true;Words.Set(false);yield return Photo("Title");
        Words.Set(true);yield return Photo("TitleCN");
        welcome=false;
        Expect(Words.Face.HasCharacter('霜') && Words.Face.HasCharacter('薇'),"CJK font covers royal names");
        if(Reel)
        {
            BeginFilm(Prologue);
            yield return PlayStudy(Photo,true);
            Expect(film==0 && progress.watched && LeafCount==0,"first play of opening returns to unclaimed clasp");
        }
        else
        {
            BeginFilm(Prologue);ProjectFilm(22);
            yield return Photo("GasCN");
            Words.Set(false);
            Expect(film==Prologue && filmTime==22 && LeafCount==0,"live language switch during film");
            float end=0;
            foreach(var cue in OpeningLines)
            {
                float cueTime=(cue.start+cue.end)*.5f;
                ProjectFilm(cueTime);
                Words.Set(false);
                yield return null;
                yield return new WaitForEndOfFrame();
                bool english=Words.T(cue.en)==cue.en;
                if(cue.start==74.5f)yield return Photo("AmberEN");
                Words.Set(true);
                yield return null;
                yield return new WaitForEndOfFrame();
                Expect(english && Words.T(cue.en)==cue.zh && filmTime==cueTime && cue.start>=end &&
                    cue.end<Duration && LeafCount==0,"caption EN/CN at "+cueTime);
                if(cue.start==74.5f)yield return Photo("AmberCN");
                end=cue.end;
            }
            Words.Set(false);
            ProjectFilm(107.9f);yield return Photo("StoneBridge");
            EndFilm();
        }
        Words.Set(lang);
        Expect(progress.fleet.Count==1 && OwnCar(3) && progress.carOne==3 && progress.carTwo==-1 && progress.carThree==-1 && LeafCount==0,"fresh adventure only owns the Jeep");
        progress.fleet.AddRange(new[]{0,1});progress.carOne=0;progress.carTwo=1;progress.carThree=3;
        Place(BayIsland.Spawn,0);
        for(int i=0;i<4;i++) yield return null;
        foreach(var shader in new[]{"Island","FirstLight","Lagoon","BaySky","Aurora","Spray","SkyVeil","Coachwork","Meridian","Lucent","Mistral","Impressions","Siderite","AmberTide","Parallax","MeridianReflection"})
            Expect(Resources.Load<Shader>(shader).isSupported,shader+" shader");
        var bounds=new Bounds(Here,Vector3.zero);
        foreach(var renderer in avatar.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(renderer.bounds);
        Expect(bounds.size.y>1.25f && bounds.size.y<1.89f,"avatar height "+bounds.size.y);
        BeginFilm(ReturnCut);
        Expect(film==0,"the reverse angle is sealed on a new save");
        BeginFilm(LessonCut);
        Expect(film==0,"a memory cannot give flight before training");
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
            var floor=bay.shopFloor[i];
            Place(bay.doors[i],bay.facingDoor[i]);pitch=3;zoom=desiredZoom=3.52f;
            yield return null;
            Expect(Door()==i && body.isGrounded,"doorstep "+i);
            var origin=Here;
            Interact();
            bool continuous=!Inside && (Here-origin).sqrMagnitude<.01f;
            void Step(Vector3 d)
            {
                var was=Here;
                MarketTime(frame);
                Physics.SyncTransforms();
                Move(d,i%2==1,false,frame);
                continuous&=body.enabled && bay.root.gameObject.activeInHierarchy &&
                    Mathf.Abs(Mathf.DeltaAngle(yaw,bay.facingDoor[i]))<.01f && (Here-was).sqrMagnitude<.21f;
            }
            for(int j=0;j<94 && floor.InverseTransformPoint(Here).z<-.08f;j++)Step(floor.forward);
            Expect(room==i && NearCounter && body.isGrounded,"walk to service in "+BayIsland.Shops[i]+" "+Here);
            velocity=Vector3.zero;
            yield return Photo("Room"+i);
            Interact();
            Expect(page==Page.Shop,"action "+i);
            if(i==0){Trade(false);Expect(progress.coins==1120 && progress.fruit==0,"sell fruit");}
            if(i<5){ Trade(true);Expect(Count(i)==1,"purchase "+i); }
            if(i==1){hud=true;yield return Photo("Shop");hud=false;}
            if(i==5){UseItem(1); Expect(progress.decor==1 && progress.bouquets==0,"decorate home");}
            Show(Page.Explore);
            if(i==6)
            {
                var from=Here;
                Place(bay.stock[i].TransformPoint(V(-4.06f,.03f,-1.79f)),bay.facingDoor[i]);
                Interact();
                Expect(seated && !body.enabled,"rest on sofa");
                yield return Photo("Seat");
                Interact();
                Expect(!seated && body.enabled,"stand from sofa");
                Place(from,bay.facingDoor[i]);
            }
            if(i==0||i==7)
            {
                yaw+=180;cameraReady=false;
                yield return Photo("DoorView"+i);
                yaw=bay.facingDoor[i];cameraReady=false;
            }
            for(int j=0;j<99 && Vector3.Dot(Here-origin,floor.forward)>.075f;j++)Step(-floor.forward);
            Expect(continuous && !Inside && Door()==i,"return to door "+i+" "+Here);
        }
        worldHours=23;
        Place(bay.doors[0],bay.facingDoor[0]);
        for(int k=0;k<34;k++)
        {
            MarketTime(frame);Physics.SyncTransforms();
            if(k>=21)Move(bay.shopFloor[0].forward,true,false,frame);
        }
        Expect(!Inside && ShopWelcome(0).Contains(Words.Pair("Closed","已打烊")),"closed shop");
        Rest();Expect(Orchard()==-1 && progress.harvested.Count==0 && Open(0),"next morning and harvest reset");
        copy=JsonUtility.FromJson<SaveData>(File.ReadAllText(saveFile));
        Expect(copy.decor==1 && copy.books==1 && copy.coins==380 && copy.dayNumber==2,"persistent purchases and day");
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
        for(int i=0;i<120 && Door()!=7;i++)Move(Vector3.forward,false,false,frame);
        Expect(Door()==7,"walk up museum steps");
        Place(BayIsland.FarPier,90);
        for(int i=0;i<142;i++) Move(Vector3.right,false,false,1/30f);
        Expect(Here.x>33.35f,"ferry landing to museum lane");
        Travel(0);hud=true; Show(Page.Map);
        yield return Photo("Map");Words.Set(true);yield return Photo("MapCN");Words.Set(lang);
        Show(Page.Menu);
        yield return Photo("Menu");Words.Set(true);yield return Photo("MenuCN");Words.Set(lang);
        Show(Page.Explore);
        hud=false;
        string[] names={"Bay","Suns","Winter","Gardens","Bronze","Pearl","Meridian","Neon","Court","Climb","Petal","Grove","Wells","Keep","Elephants","Pass","BridgeView","RowanLane","Canals","Bellflower","BorrowedStars"};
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
        Expect(ride!=null && Here.z< -152,"Saloon drives on main avenue "+Here);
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
        yield return ReviewSailing(Expect,Photo,folder);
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
        Expect(ParkedNearby()==1 && Here.x>832 && Here.x<835,"parked car blocks foot travel at top of stairs "+Here);
        for(int i=0;i<23;i++)Move(Vector3.forward,true,false,frame);
        for(int i=0;i<280;i++)Move(Vector3.right,true,false,frame);
        Expect(Here.x>880 && Here.y>214,"walk around car and finish incense steps "+Here);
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
        yield return BoutiqueChecks(Expect,Photo);
        yield return LodgeChecks(Expect,Photo);
        progress.coins=3000;
        foreach(var seller in BayIsland.Traders)
        {
            Place(seller.at+Yaw(seller.facing)*Vector3.forward*1.7f,seller.facing+180);
            int oldCount=Count(seller.item);
            Interact();
            Expect(Count(seller.item)==oldCount && page==Page.Inquiry,"inspect before market payment");
            Decide(1);
            Expect(Count(seller.item)==oldCount+1,"open market trade "+seller.at);
        }
        for(int i=0;i<Relics.Length;i++)
        {
            Place(Relics[i].p,0);
            int coins=progress.coins;
            Interact();
            bool lead=i is 1 or 2 or 7 or 8 or 12;
            if(lead){
                Expect(!ResolvedStop(MarkPorts[i]),"finding alone does not solve "+i);
                Decide(0);
                if(i==7){
                    for(int m=0;m<85;m++)bay.keep.Tick(time,1/30f,Here,Braked,Day);
                    Place(Lionwind.Origin+V(0,-9.85f,-4),0);Interact();
                }
                Decide(i is 7 or 12?0:1);
                if(i==1)Decide(1);
                Show(Page.Explore);
            }
            Interact();Show(Page.Explore);
            Expect(progress.coins==coins+(lead?400:300) && (progress.finds&(1<<i))!=0,"discovery once "+Relics[i].thing);
        }
        Expect(JsonUtility.FromJson<SaveData>(File.ReadAllText(saveFile)).finds==progress.finds,"discovery persistence");
        // The campaign is played against the same temporary save as the older
        // sandbox checks. Actions use the normal interact, dialogue and motor paths.
        void Meet(int id,Vector3 position,float facing=0)
        {
            Show(Page.Explore);
            Place(position,facing);
            if(id==3)swimming=true;
            Interact();
            Expect(page==Page.Talk && encounter==id,"meet "+Stations[id].speaker+" at "+Here);
        }
        void Bound(int id)
        {
            FinishPickup();
            Expect(ReadLeaf(id) && reading==id && page==Page.Book,"bind "+Titles[id]);
            Show(Page.Explore);
        }
        void SceneAt(Vector3 spot,float bearing,float tilt,float hour,float distance=5)
        {
            Show(Page.Explore);
            Place(spot,bearing);pitch=tilt;cameraReady=false;
            zoom=desiredZoom=distance;worldHours=hour;
        }
        Expect(BayIsland.Signal(0,true)==2 && BayIsland.Signal(12,true)==1 &&
               BayIsland.Signal(15,true)==0 && BayIsland.Signal(15,false)==0 &&
               BayIsland.Signal(18,false)==2,"intersection phases include amber and clearance");
        Expect(bay.TrafficWaiting>0 && bay.TrafficMoving>0,"signal queues while cross streets flow "+bay.TrafficWaiting+"/"+bay.TrafficMoving);
        SceneAt(V(-1638,5.2f,-465),-90,-1,17.4f);
        yield return Photo("Marina");
        SceneAt(V(-930,5.15f,-560),-90,-6,20);
        yield return Photo("Night");
        SceneAt(V(-970,5.14f,-560),0,-8,17);
        yield return Photo("Generator");
        SceneAt(V(-740,5.17f,-21),180,4,15);
        Mount(1);
        Expect(ride!=null && Here.y>=5.03f,"wheels rest on Meridian asphalt "+Here);
        yaw=heading+148;pitch=9;zoom=desiredZoom=2.35f;cameraReady=false;
        yield return CoachChecks(Expect,Photo);
        Mount(0);
        Expect(ride!=null && model==0 && !Afloat,"garage changes cars at rest");
        yaw=heading-146;pitch=10;zoom=desiredZoom=3.54f;cameraReady=false;
        yield return Photo("Royal");
        yaw=heading;pitch=3;
        ToggleCockpit();
        yield return Photo("Cabin");
        Expect(cockpit && eye.fieldOfView>70 && !car.parked.enabled,"driver viewpoint and near clip");
        ToggleCockpit();
        Dismount(true);
        Expect(ParkedNearby()==0 && garage[0].parked.enabled,"park beside a solid car");
        Interact();
        Expect(ride!=null && model==0,"re-enter parked car");
        Dismount();
        Travel(0);hud=true;
        Expect(!CanLift && !ReadLeaf(0),"existing sandbox can start the story");
        ToggleLift();
        Expect(!flying,"flight locked before training");
        Visit(16);
        var road=(BayIsland.AureliaClasp-BayIsland.AureliaSpawn).normalized;
        for(int i=0;i<84 && AtStation()<0;i++) Move(road,false,false,frame);
        Interact();
        Expect(page==Page.Talk && encounter==0,"discover clasp from bridge "+Here);
        yield return Photo("Clasp");
        Words.Set(true);yield return Photo("ClaspCN");
        Answer(0);PickupFrame(.47f);yield return Photo("Pickup");FinishPickup();flick=-10;
        yield return Photo("BookCN");Words.Set(false);
        yield return Photo("Book");
        Bound(0);
        Expect(!ResolvedStop(16),"bridge lead remains open");
        Place(FirstEcho,0);Interact();Decide(0);
        Expect(ResolvedStop(16),"bridge answered");
        hud=false;
        Meet(1,V(620,-14.88f,578),90);
        Answer(0);
        Expect(!ReadLeaf(1) && page==Page.Explore,"tomb needs translation");
        Pulse();Interact();Answer(0);
        Expect(progress.translated && sequence==0 && !ReadLeaf(1),"wrong seal can be retried");
        Answer(1);Answer(2);Answer(0);Bound(1);
        SceneAt(V(453,12.12f,-855),0,-13,21,7);
        yield return Photo("Rootlights");
        Meet(2,V(453,12.1f,-850),55);
        yield return Photo("Tavi");
        Answer(0);
        for(int i=0;i<3;i++)
        {
            Place(Roots[i]-Vector3.up*.68f,0);
            Pulse();
            Expect((progress.blooms&(1<<i))!=0,"wake flower "+i);
        }
        Meet(2,V(453,12.1f,-850));
        Answer(0);
        Expect(!ReadLeaf(2) && page==Page.Talk,"flowers alone do not complete Sporelight");
        Words.Set(true);yield return Photo("VentCN");
        Answer(1);Bound(2);Words.Set(false);
        SceneAt(V(454,12.1f,-812),0,-26,8,6);
        yield return Photo("Tree");
        for(int i=0;i<6;i++)
        {
            float face=i%2==0?-61:53;
            var inward=Yaw(face)*Vector3.forward;
            var door=BayIsland.CapDoor(i);
            Place(door-inward*2,face);
            for(int j=0;j<51;j++)Move(inward,false,false,frame);
            float into=Vector3.Dot(Here-door,inward);
            Expect(body.isGrounded && into>2.1f && into<6,"walk into mushroom "+i+" depth "+into);
            if(i==0){zoom=desiredZoom=2.5f;yield return Photo("Kitchen");}
            for(int j=0;j<66;j++)Move(inward,false,false,frame);
            Expect(Vector3.Dot(Here-door,inward)<9.55f,"back wall holds "+i);
            for(int j=0;j<124;j++)Move(-inward,false,false,frame);
            Expect(Vector3.Dot(Here-door,inward)<0,"leave mushroom "+i);
        }
        Meet(3,V(-490,-22,194));
        Answer(0);pitch=0;
        for(int i=0;i<3;i++)
        {
            var ring=Currents[i];
            for(int j=0;j<250 && progress.currentGate==i;j++)
            {
                var d=ring-Here;
                diveAxis=Mathf.Clamp(d.y,-1,1);
                Move(Vector3.ClampMagnitude(V(d.x,0,d.z),1),true,false,frame);
                CheckPassages();
            }
            Expect(progress.currentGate>i,"swim through ring "+i+" at "+Here);
            if(i==0)yield return Photo("Lesson");
        }
        diveAxis=0;
        for(int i=0;i<70 && (Here-PilotBell).sqrMagnitude>=19;i++){
            var d=PilotBell-Here;
            diveAxis=Mathf.Clamp(d.y,-1,1);
            Move(Vector3.ClampMagnitude(V(d.x,0,d.z),1),false,false,frame);
        }
        diveAxis=0;
        Expect(NeedBell && StoryPrompt(true).Length>0 && page==Page.Inquiry,"reach plinth from final current "+Here);
        if(page==Page.Inquiry){Decide(0);yield return Photo("BellPost");Show(Page.Explore);}
        Expect(TraceDone(5),"test the repair bell");
        Meet(3,V(-490,-22,194));
        Answer(0);Bound(3);
        Track(3,false);
        Expect(Objective(3)==BayIsland.Mill,"salt map points to the headwater");
        SceneAt(V(265,-.8f,797),2,-17,11,6);
        swimming=true;swimAmount=1;
        yield return Photo("Sluice");
        pitch=0;
        for(int j=0;j<65 && !NearMill;j++)Move(Vector3.forward,true,false,frame);
        Pulse();flick=-10;
        Expect(progress.frost && margin && page==Page.Book,"swim to the wheel and learn borrowed ice");
        yield return Photo("Salt");
        Show(Page.Explore);
        Pulse();
        for(int j=0;j<35;j++)
        {
            time+=frame;Move(Vector3.zero,false,false,frame);Melt();
        }
        Expect(iceCount==3 && frostPath[2].gameObject.activeSelf,"three successive stones over open water");
        Expect(!swimming && floe.gameObject.activeSelf && body.isGrounded && Here.y>.13f,"land on a frozen crest "+Here);
        pitch=16;swimAmount=0;cameraReady=false;
        yield return Photo("Floe");
        time+=18;
        Melt();
        for(int j=0;j<49;j++)Move(Vector3.zero,false,false,frame);
        Expect(swimming && !floe.gameObject.activeSelf,"return to swimming when the floe thaws");
        SceneAt(V(-403,9.18f,-823),12,-14,9);
        yield return Photo("Garden");
        Meet(5,V(937,215.15f,-1156),90);
        Expect(Conversation().Contains("Sayo") && !CanLift,"Jian points to the missing fifth leaf");
        Answer(0);
        Expect(tracked==4 && !CanLift,"Jian gives a bearing to Petalfall");
        Meet(4,V(-433.2f,9.14f,-795),90);
        HearGate();
        Expect(GatePuzzle && RequiredMark==3 && showGateHint,"first gate matches three stars");
        Answer(2);
        Expect(sequence==1 && RequiredMark==1 && showGateHint,"middle gate plays one strike after first answer");
        HearGate();
        yield return Photo("Sayo");
        Answer(1);
        Expect(sequence==1 && RequiredMark==1,"wrong answer keeps the current gate");
        bool hadMute=muted;SetMuted(true);
        Answer(0);HearGate();
        Expect(sequence==2 && RequiredMark==2 && showGateHint,"last gate remains readable with muted audio");
        SetMuted(hadMute);
        Answer(1);Bound(4);
        Meet(5,V(937,215.15f,-1156),90);
        Answer(0);
        Expect(!CanLift && progress.jianSent,"witness leads to a test before granting flight");
        Place(WindStone+V(0,.1f,-2.5f),0);pitch=-6;zoom=desiredZoom=2.6f;
        Interact();Decide(0);
        Save();Words.Set(true);ReadProgress();
        Expect(progress.vane==1 && !CanLift,"saved sideways current reloads in Chinese");
        Decide(0);
        for(int i=0;i<12;i++)yield return null;
        yield return Photo("Upstream");
        Decide(1);Decide(0);Expect(!CanLift,"wind is a reversible wrong answer");
        Decide(2);yield return Photo("Law");Words.Set(false);Decide(0);
        Expect(CanLift && !HaveFlight && film==LessonCut,"Jian teaches lift");
        yield return PlayStudy(Photo);
        Expect(flying && (Here-Winds[0]).magnitude<12,"first flight starts in control facing ring one");
        SceneAt(V(1075,215.13f,-1020),0,-9,11);
        ToggleLift();
        for(int i=0;i<3;i++)
        {
            for(int j=0;j<210 && progress.windGate==i;j++)
            {
                diveAxis=Mathf.Clamp(Winds[i].y-Here.y,-1,1);
                Fly(Here.z<Winds[i].z?Vector3.forward:Vector3.zero,false,frame);
                CheckPassages();
            }
            Expect(progress.windGate>i,"fly through ring "+i+" at "+Here);
            if(i==1)yield return Photo("Flight");
        }
        Bound(5);
        Expect(HaveFlight && flying,"full flight after last gate");
        int beforeTrade=progress.coins;
        string tradeBranch=File.ReadAllText(saveFile);
        Meet(6,V(1251,9.1f,108),90);Answer(1);
        Expect(ReadLeaf(6) && progress.coins==beforeTrade+400-18,"pay Kos in coin");
        progress=JsonUtility.FromJson<SaveData>(tradeBranch);
        Meet(6,V(1251,9.1f,108),90);
        Answer(0);Bound(6);
        Expect(progress.coins==beforeTrade+400 && progress.bargains==1,"account of the vents buys the page");
        SceneAt(V(-970,5.16f,-557),0,-8,11);
        for(int i=0;i<160 && AtStation()!=7;i++)Move(Vector3.forward,true,false,frame);
        Interact();
        Expect(page==Page.Talk && encounter==7,"walk to Dr Sen from Neon Mile "+Here);
        Answer(0);
        Expect(!ReadLeaf(7) && page==Page.Explore,"day shift refuses access");
        worldHours=21;
        Interact();
        string branch=File.ReadAllText(saveFile);
        Answer(1);
        Expect(bay.powerCut && ReadLeaf(7) && progress.gridCut,"cut supply branch");
        progress=JsonUtility.FromJson<SaveData>(branch);bay.powerCut=progress.gridCut;
        Meet(7,V(-970,5.16f,-529));Answer(0);
        Expect(!ReadLeaf(7) && RegionStop(7)==3 && Objective(7)==Relics[1].p,"canal power detour");
        Place(Relics[1].p,0);Pulse();
        Meet(7,V(-970,5.16f,-529));Answer(0);Bound(7);
        Expect(progress.backup && !bay.powerCut,"alternate supply keeps lights on");
        string originalIce=JsonUtility.ToJson(progress);
        Place(Tracks,0);Interact();Decide(0);
        Meet(8,V(622,32.1f,1287),90);Answer(0);
        Place(IceSeam,0);Pulse();Decide(0);
        Meet(8,V(622,32.1f,1287),90);Answer(1);Answer(0);
        Expect(progress.iceChoice==1 && ReadLeaf(8),"footprints first and protect the seal");
        progress=JsonUtility.FromJson<SaveData>(originalIce);
        Show(Page.Explore);
        Place(IceSeam,0);Pulse();Decide(0);
        Meet(8,V(622,32.1f,1287),90);
        yield return Photo("Expedition");
        Answer(0);
        Expect(!ReadLeaf(8) && progress.iceEvidence==2,"Vey retains early seam evidence");
        Place(Tracks,0);Interact();yield return Photo("Heel");Decide(0);
        Meet(8,V(622,32.1f,1287),90);Answer(0);
        Expect(!ReadLeaf(8) && sequence==0,"Vey challenges unproven theory");
        Answer(1);Words.Set(true);yield return Photo("VeyChoice");
        Expect(sequence==1 && !ReadLeaf(8),"language keeps Vey decision intact");
        Answer(1);Bound(8);Words.Set(false);
        yield return RoyalChecks(Expect,Photo);
        yield return PortraitTrial(Expect,Photo);
        yield return CrossingChecks(Expect,Photo);
        yield return WinterTrial(Expect,Photo);
        yield return VaultTrial(Expect,Photo);
        foreach(int p in new[]{0,6,9}){
            Show(Page.Explore);Place(GoalPoint(p)+Vector3.right*1.25f,0);Interact();
            if(p!=9)Decide(0);
            if(page==Page.Inquiry)Decide(p==9?0:1);
            Show(Page.Explore);
        }
        Expect(!Charting && progress.resolved==2097151,"All 21 story actions before home "+progress.resolved);
        Save();
        SceneAt(V(1075,215.1f,-925),90,0,16);
        ToggleLift();
        diveAxis=1;
        for(int i=0;i<300 && Here.y<421;i++)Fly(Vector3.zero,true,frame);
        diveAxis=0;
        Expect(Here.y>420 && flying,"ascend above clouds");
        var dest=Stations[9].at-Vector3.right*2.5f;
        for(int i=0;i<300;i++)
        {
            Vector3 d=dest-Here;
            d.y=0;
            if(d.sqrMagnitude<1)break;
            yaw=Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg;
            Fly(Vector3.forward,d.magnitude>22,frame);
            if(i==66){pitch=3;cameraReady=false;yield return Photo("Skyward");pitch=0;}
        }
        for(int i=0;i<30;i++)Fly(Vector3.zero,false,frame);
        ToggleLift();
        for(int i=0;i<150 && flying;i++)Fly(Vector3.zero,false,frame);
        Expect(!flying && Here.y>396 && (Stations[9].at-Here).magnitude<6,"land at high observatory "+Here);
        Interact();
        Expect(encounter==9 && page==Page.Talk,"reach Asha from the cloud bell without fast travel");
        Answer(0);
        Expect(progress.focused==1 && LeafCount==9,"focus the bearing before speaking to Asha");
        yield return Photo("Reply");
        string finalBranch=File.ReadAllText(saveFile);
        Answer(1);
        BeginFilm(ReturnCut);
        Expect(film==0 && progress.ending==2 && Inscription(9)=="" && !slipway.gameObject.activeSelf,"keep the line open without leaking the ending");
        progress=JsonUtility.FromJson<SaveData>(finalBranch);
        Show(Page.Explore);Interact();Answer(0);Bound(9);
        yield return LastChecks(Expect,Photo);
        Words.Set(lang);
        copy=JsonUtility.FromJson<SaveData>(File.ReadAllText(saveFile));
        Expect(copy.leaves==CompleteBook && copy.ending==1 && copy.windGate==3 && copy.currentGate==3 &&
            copy.blooms==7 && copy.frost && copy.backup && !copy.gridCut,"all ten leaves, lessons and ending persist");
        pitch=-25;cameraReady=false;
        yield return Photo("Observatory");
        // Probe remote meshes as well as the walkable paths above. This catches
        // accidental promotion of a solid landmark back to decoration.
        var contacts=bay.root.GetComponentsInChildren<MeshCollider>();
        foreach(string landmark in new[]{"Oasis boulders","Bay Museum rotunda","Harbor guardian • sun crown",
          "Harbor guardian • the beacon","Winterglass • western lip","Hollow mother • twisted heartwood",
          "Vent house • interior","Dappled cap","Coast road and key bridges","Causeway rails"})
        {
            bool solid=false;
            foreach(var mesh in contacts)
            {
                if(!mesh.name.Contains(landmark))continue;
                solid=mesh.enabled && mesh.sharedMesh && mesh.bounds.size.sqrMagnitude>1 && !mesh.isTrigger;
                if(solid)break;
            }
            Expect(solid,"solid landmark "+landmark);
        }
        Show(Page.Explore);Dismount();
        yield return DriveChecks(Expect,Photo);
        Show(Page.Explore);Dismount();
        yield return CityChecks(Expect,Photo);
        Show(Page.Explore);Dismount();
        yield return CourtChecks(Expect,Photo);
        Show(Page.Explore);Dismount();
        yield return GarageTrial(Expect,Photo);
        yield return Soundings(Expect,Photo);
        ImportTrial(Expect);
        yield return TradeTrial(Expect,Photo);
        yield return JourneyChecks(Expect,Photo);
        Expect(Words.Missing==0,"no missing translations on the route");
        Debug.Log("WORDS ACTIVE "+Words.Count+" MISSING "+Words.Missing);
        if(saveFile!=null)File.Delete(saveFile);
        Debug.Log(failed?"BAY CHECKS FAILED":"BAY CHECKS COMPLETE");
        Application.Quit(failed?1:0);
    }
}
