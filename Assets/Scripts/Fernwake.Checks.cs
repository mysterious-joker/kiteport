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
        StampNearby();
        Expect((progress.stamps&1)==1,"pier stamp");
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
        Place(BayIsland.Stations[3],180);
        zoom=5.35f;
        var site=BayIsland.Ground(13,-32);
        int before=progress.home.Count;
        net.RequestBuild(0,site,0);
        Expect(progress.home.Count==before+1,"place bench");
        net.RequestBuild(2,site,0);
        Expect(progress.home.Count==before+1,"block overlap");
        Expect(!IsPlot(BayIsland.Spawn),"protected panorama");
        var copy=JsonUtility.FromJson<SaveData>(File.ReadAllText(saveFile));
        Expect(copy.home.Count==1 && copy.home[0].position==site && copy.stamps==1,"disk save round trip");
        SetBuild(true);
        if(UnityEngine.InputSystem.Keyboard.current!=null) PlotInput(UnityEngine.InputSystem.Keyboard.current);
        yield return Photo("Build");
        SetBuild(false);
        net.RequestRemove(copy.home[0].id);
        Expect(progress.home.Count==0,"remove bench");
        hud=true;Show(Page.Journal);
        yield return Photo("Journal");
        Show(Page.Crew);
        yield return Photo("Crew");
        Show(Page.Explore);

        // Exercise the real transport without launching a second copy of the game.
        var guest=gameObject.AddComponent<BayNetwork>();
        System.Collections.Generic.List<BayNetwork.Piece> received=null;
        guest.ApplySnapshot=pieces=>received=pieces;
        int port=UnityEngine.Random.Range(47200,48100);
        net.Host(port,true);
        Expect(net.IsHost,"host started on loopback");
        guest.SubmitPose(Here+Vector3.right,90,3,true);
        guest.Join("127.0.0.1:"+port);
        float until=Time.realtimeSinceStartup+5;
        while((!guest.Online || net.Remotes.Count!=1 || guest.Remotes.Count!=1) && Time.realtimeSinceStartup<until)
            yield return null;
        Expect(guest.Online && received?.Count==0 && net.Remotes.Count==1 && guest.Remotes.Count==1,"multiplayer join and reciprocal poses");
        if(guest.Online)
        {
            guest.RequestBuild(1,site,2);
            until=Time.realtimeSinceStartup+3;
            while((received==null || received.Count!=1) && Time.realtimeSinceStartup<until) yield return null;
            Expect(received?.Count==1 && progress.home.Count==1 && received[0].position==site,"guest placement reaches host and returns");
            if(received?.Count==1)
            {
                guest.RequestRemove(received[0].id);
                until=Time.realtimeSinceStartup+3;
                while(received.Count!=0 && Time.realtimeSinceStartup<until) yield return null;
                Expect(received.Count==0 && progress.home.Count==0,"guest removal reaches host and returns");
            }
        }
        guest.Leave();
        yield return null;
        net.Leave();
        yield return null;
        File.Delete(saveFile);
        Debug.Log(failed?"BAY CHECKS FAILED":"BAY CHECKS COMPLETE");
        Application.Quit(failed?1:0);
    }
}
