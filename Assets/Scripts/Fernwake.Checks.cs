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
            yield return new WaitForEndOfFrame();
            var image=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(folder,name+".png"),image.EncodeToPNG());
            Destroy(image);
        }
        for(int i=0;i<4;i++) yield return null;
        foreach(var shader in new[]{"Island","Lagoon","BaySky"})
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
        RotateView(26,-8,1.25f);
        Expect(orbit==26 && tilt<6 && desiredZoom<zoom,"pan tilt and pinch");
        desiredZoom=zoom=4.35f;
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
        File.Delete(saveFile);
        Debug.Log(failed?"BAY CHECKS FAILED":"BAY CHECKS COMPLETE");
        Application.Quit(failed?1:0);
    }
}
