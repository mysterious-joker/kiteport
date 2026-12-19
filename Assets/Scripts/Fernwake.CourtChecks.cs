using System.Collections;
using UnityEngine;
using static BayMesh;

public sealed partial class Fernwake
{
    // An optional correspondence between Petalfall and the cloud registry.
    // Kept separate from the progression flags so revisiting is always safe.
    bool kettleSong{get=>progress.kettleSong;set=>progress.kettleSong=value;}
    bool matchedSeal{get=>progress.matchedSeal;set=>progress.matchedSeal=value;}
    static readonly Vector3 Registry=V(1038,215,-1107);

    string CourtPrompt(bool use)
    {
        string Say(string label,string line)
        {
            if(use){Notice(line);Chime();}
            return "E    "+label;
        }
        if(SpiritNear)return SpiritPrompt(use);
        if((Here-(BayIsland.TeaHouse+V(-1.91f,.3f,-.48f))).sqrMagnitude<8.1f)
        {
            if(use && !kettleSong){kettleSong=true;Save();}
            return Say("Share tea with En",matchedSeal?"En   /   My sister still sends the rain.":"En   /   Find my sister’s kettle seal in the north library.");
        }
        if((Here-Registry).sqrMagnitude<9)
        {
            if(use && kettleSong && !matchedSeal){matchedSeal=true;Save();}
            return Say("Unroll the rain register",matchedSeal?"A seal in steam   /   For En, a river every spring.":"One cup of rain sent below. One ounce of mountain lifted.");
        }
        if((Here-V(1035,215,-1213)).sqrMagnitude<21)
            return Say("Ask the peach seller","Even the fruit is weighed before it can leave the sky.");
        if((Here-V(1161,215,-1152)).sqrMagnitude<14)
            return Say("Listen to the regent","At dawn, we weigh the dreams the mountains had at night.");
        return "";
    }

    IEnumerator CourtChecks(System.Action<bool,string> expect,System.Func<string,IEnumerator> photo)
    {
        var start=Here;float facing=yaw,tilt=pitch,distance=zoom,hour=worldHours;
        bool oldSong=kettleSong,oldSeal=matchedSeal,oldHud=hud;
        Show(Page.Explore);hud=false;
        Place(CatHome+V(1.21f,0,-2.22f),-17);
        worldHours=12;SpiritTick(.1f);
        expect(!SpiritNear && lanternCat && lanternCat.gameObject.activeSelf,"The guide rests on the path in daylight");
        worldHours=22;SpiritTick(.1f);
        expect(SpiritNear && Resources.Load<Shader>("BaySpirit").isSupported,"Meet Yoru after sunset");
        yaw=-1;pitch=12;zoom=desiredZoom=2.25f;cameraReady=false;
        yield return photo("Yoru");
        expect(!string.IsNullOrEmpty(CourtPrompt(true)) && lanternStop==0,"Accept Yoru's invitation");
        for(int i=0;i<230;i++)SpiritTick(1f/30);
        var waits=lanternCat.transform.position;
        for(int i=0;i<30;i++)SpiritTick(1f/30);
        expect(lanternStop>0 && waits==lanternCat.transform.position,"Yoru waits for the player");
        for(int i=0;i<13 && lanternStop<LanternPath.Length;i++)
        {
            Place(lanternCat.transform.position+Vector3.back,-90);
            for(int j=0;j<122;j++)SpiritTick(1f/30);
        }
        expect(lanternStop==LanternPath.Length,"Yoru leads the player to the teahouse");
        Place(CatHome+V(0,.1f,-99),0);SpiritTick(.1f);
        var home=BayIsland.TeaHouse;
        Place(home+V(0,.11f,-9),0);
        zoom=desiredZoom=4.1f;pitch=-3;worldHours=17;
        bay.PetalfallDoors(Here,1);Physics.SyncTransforms();
        expect(Resources.Load<Shader>("BayHeavenCraft").isSupported,"Lacquer and lantern shader");
        var from=home+V(0,1.43f,-5.28f);
        var to=from+V(0,0,2);
        bool Blocked()=>Physics.Linecast(from,to,1<<6,QueryTriggerInteraction.Ignore);
        expect(Blocked(),"Closed screen blocks the teahouse entrance");
        yield return photo("TeaLane");
        for(int i=0;i<92;i++)
        {
            bay.PetalfallDoors(Here,1f/30);
            Physics.SyncTransforms();
            body.Move(V(0,-.063f,.1f));
        }
        expect(Here.z>home.z-.4f && Here.y>9.12f && body.isGrounded,"Walk onto veranda and across tatami "+Here);
        expect(CourtPrompt(true)!="" && kettleSong,"Hear En's kettle song");
        pitch=8;zoom=desiredZoom=3;cameraReady=false;
        yield return photo("Tatami");
        for(int i=0;i<95;i++)
        {
            bay.PetalfallDoors(Here,1f/30);
            Physics.SyncTransforms();
            body.Move(V(0,-.063f,-.1f));
        }
        bay.PetalfallDoors(Here,1);Physics.SyncTransforms();
        expect(Here.z<home.z-8 && Blocked(),"Walk out and let the screens close");
        Place(Registry,90);pitch=-12;zoom=desiredZoom=4;
        expect(CourtPrompt(true)!="" && matchedSeal,"Find the matching kettle seal at the registry");
        var loaded=JsonUtility.FromJson<SaveData>(System.IO.File.ReadAllText(saveFile));
        expect(loaded.samples==3 && loaded.kettleSong && loaded.matchedSeal && loaded.metYoru,
            "field journal remembers the laboratory and both ends of the tea correspondence");
        yield return photo("CloudRegistry");
        Place(V(1143,215.1f,-1160),90);pitch=-14;zoom=desiredZoom=7;
        yield return photo("Regent");
        kettleSong=oldSong;matchedSeal=oldSeal;hud=oldHud;worldHours=hour;
        Place(start,facing);pitch=tilt;zoom=desiredZoom=distance;
    }
}
