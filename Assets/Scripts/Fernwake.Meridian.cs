using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    int marisFloor;
    int marisSamples=>progress.samples;
    float marisTravel;
    bool marisMoving,marisRider;
    const float GateTime=.68f, ExpressTime=8.4f;

    string CityPrompt(bool use)
    {
        if(Inside || ride!=null || flying || building || swimming)return "";
        if(Abs(Here.x+1654)<6 && Abs(Here.z+252)<11)return VolleyPrompt(use);
        var p=Here-BayIsland.Maris;
        bool upper=Abs(p.y-BayIsland.GalleryHeight)<1.36f;
        bool ground=Abs(p.y)<1.36f;
        if(Abs(p.x)<3.05f && p.z>7.4f && p.z<17)
        {
            if(marisMoving)return marisFloor==0?"Maris   /   Ascending to 22":"Maris   /   Descending to lobby";
            if(!upper && !ground)return "";
            bool onFloor=marisFloor==(upper?1:0);
            if(onFloor && p.z<11.65f)return "Walk into the lift    /    "+(upper?"Lobby":"22   Sky lounge");
            if(!onFloor && p.z>11)return "";
            if(use)
            {
                marisRider=onFloor;
                marisMoving=true;
                marisTravel=0;
                Chime();
            }
            return !onFloor?"E    Call the lift":upper?"E    Return to lobby":"E    Rise to the sky lounge";
        }
        if(ground)
        {
            if(Abs(p.x)<4 && p.z> -17 && p.z<7)
                return "Maris Hotel    /    Reception on the right    /    Lift straight ahead";
            if(Abs(p.x-10)<3.9f && p.z> -6.1f && p.z< -3.4f)
            {
                if(use)
                {
                    if(progress.coins<6)Notice("A night at Maris costs six coins");
                    else
                    {
                        progress.coins-=6;
                        Advance(24-Day+8.5f);
                        restedUntil=time+150;
                        Save();Chime();
                        Notice("Morning at Maris    /    Run faster for 150 seconds");
                    }
                }
                return "E    Stay until morning    /    6 coins";
            }
            var local=Here-BayIsland.Canna;
            if(Abs(local.x)<4 && local.z> -1.55f && local.z<1.55f)
            {
                if(use)
                {
                    if(Energized)Notice("Still energized    /    Come back later");
                    else if(progress.coins<2)Notice("The cane latte costs two coins");
                    else
                    {
                        progress.coins-=2;
                        restedUntil=time+180;
                        Save();Chime();Notice("Cane latte    /    Run faster for three minutes");
                    }
                }
                return Energized?"Canna    /    Already energized":"E    Cane latte    /    2 coins";
            }
        }
        if(upper)
        {
            if(Abs(p.x)<4 && p.z>5 && p.z<7.4f)
                return "Floor 22    /    Look for the instruments behind the lounge";
            if(p.x>5 && p.x<15 && p.z>0 && p.z<3.5f)
            {
                int sample=p.x<10?0:1;
                if(use)
                {
                    progress.samples|=1<<sample;Save();
                    bay.wavePlots[sample].gameObject.SetActive(true);
                    Chime();
                    Notice(marisSamples==3?"One note. The oldest basalt and the stone page ring together.":
                        sample==0?"Basalt    /    Three pulses. Compare the page on the right.":"Stone page    /    Three pulses. Test the old basalt on the left.");
                }
                return sample==0?"E    Sound the oldest basalt":"E    Sound the stone page";
            }
        }
        return "";
    }

    // A single car shuttles between the landings. Either landing can call it,
    // including a player who reaches the terrace under their own power.
    void CityTick(float dt)
    {
        if(rallyLive)VolleyTick(dt);
        if(!marisMoving)return;
        Vector3 offset=Here-bay.marisCar.position;
        if(!body.enabled || ride!=null || flying || offset.sqrMagnitude>28)marisRider=false;
        marisTravel+=dt;
        float rise=SmoothStep(0,1,InverseLerp(GateTime,GateTime+ExpressTime,marisTravel));
        float y=(marisFloor==0?rise:1-rise)*BayIsland.GalleryHeight;
        var floor=BayIsland.Maris+V(0,y+.064f,14);
        bay.LiftGate(marisFloor,1-SmoothStep(0,1,marisTravel/GateTime));
        bay.LiftGate(1-marisFloor,SmoothStep(0,1,(marisTravel-ExpressTime-GateTime)/GateTime));
        bay.marisCar.position=floor;
        if(marisRider)
        {
            // Keep the ride anchored through changes in platform velocity.
            // Preserve orbit, facing and freedom to walk around the cabin.
            body.transform.position=floor+V(Clamp(offset.x,-2.68f,2.68f),.065f,Clamp(offset.z,-2.26f,2.28f));
            vertical=-1;
        }
        Physics.SyncTransforms();
        if(marisRider)body.Move(Vector3.down*.14f);
        if(marisTravel<2*GateTime+ExpressTime)return;
        marisMoving=false;
        marisFloor=1-marisFloor;
        if(marisRider)
        {
            Chime();
            Notice(marisFloor==1?"Turn around    /    Floor 22    /    Sea terrace and research lounge":"Turn around    /    Lobby    /    Neon Mile");
        }
        marisRider=false;
    }

    IEnumerator CityChecks(System.Action<bool,string> expect,System.Func<string,IEnumerator> photo)
    {
        if(ride!=null)Dismount();
        if(Inside)ExitRoom();
        if(building)SetBuild(false);
        var p=BayIsland.Maris;
        var origin=Here;
        float facing=yaw,tilt=pitch,oldZoom=zoom;
        Show(Page.Explore);
        zoom=desiredZoom=5.3f;
        expect(Resources.Load<Shader>("MeridianReflection").isSupported,"Meridian wet-road shader");
        var oldHours=worldHours;
        float energy=restedUntil;
        int wallet=progress.coins;
        bool show=hud;
        hud=false;
        worldHours=18.64f;
        Place(p+V(0,.08f,-27),0);pitch=-11;cameraReady=false;
        yield return photo("SunsetRow");
        void WalkAcross(float z,int sign)
        {
            for(int i=0;i<500 && sign*(z-Here.z)>0;i++)
                Move(Vector3.forward*sign,false,false,1/30f);
        }
        WalkAcross(p.z-7,1);
        expect(Here.z>=p.z-7.15f,"enter Maris Hotel from Neon Mile "+Here);
        pitch=-6;cameraReady=false;
        yield return photo("MarisLobby");
        WalkAcross(p.z+14,1);
        CityPrompt(true);
        expect(marisRider,"board express lift "+Here);
        for(int i=0;i<303;i++)CityTick(1/30f);
        expect(marisFloor==1 && Abs(Here.y-p.y-BayIsland.GalleryHeight)<.25f,"lift carries rider up "+Here);
        WalkAcross(p.z+1.52f,-1);
        for(int i=0;i<110 && Here.x<p.x+12.5f;i++)
        {
            Move(Vector3.right,false,false,1/30f);
            if(Here.x>=p.x+7.46f && marisSamples==0)CityPrompt(true);
        }
        CityPrompt(true);
        expect(marisSamples==3,"compare basalt and book signals "+Here);
        Place(p+V(10,BayIsland.GalleryHeight,.22f),0);pitch=-8;
        yield return photo("SampleRoom");
        Place(p+V(-16,BayIsland.GalleryHeight,-10),-115);pitch=10;
        yield return photo("MarisSunset");
        Place(p+V(0,BayIsland.GalleryHeight,6),0);
        WalkAcross(p.z+14,1);
        CityPrompt(true);
        for(int i=0;i<303;i++)CityTick(1/30f);
        expect(marisFloor==0 && Abs(Here.y-p.y)<.25f,"lift returns rider to lobby "+Here);
        WalkAcross(p.z-18,-1);
        expect(Here.z<p.z-17.9f,"leave hotel on foot "+Here);
        Place(BayIsland.Canna+V(0,0,-20),0);pitch=-6;
        WalkAcross(BayIsland.Canna.z-.48f,1);
        restedUntil=0;progress.coins=5;
        CityPrompt(true);
        expect(Energized && progress.coins==3,"walk into Canna and order coffee "+Here);
        yield return photo("Canna");
        Place(BayIsland.SandCourt+V(0,.02f,-5.8f),0);
        VolleyPrompt(true);
        for(int j=0;j<87;j++)VolleyTick(1/30f);
        VolleyPrompt(true);
        expect(rallyLive && rallyReturns==1,"serve and return a beach volley");
        VolleyReset();
        restedUntil=energy;progress.coins=wallet;worldHours=oldHours;hud=show;
        Place(origin,facing);pitch=tilt;zoom=desiredZoom=oldZoom;
        Save();
    }
}
