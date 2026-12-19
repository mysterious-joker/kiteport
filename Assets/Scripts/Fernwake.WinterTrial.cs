using System;
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using W=WinterVista;

public sealed partial class Fernwake
{
    IEnumerator WinterTrial(Action<bool,string> check,Func<string,IEnumerator> photo)
    {
        var save=progress;
        float look=yaw,angle=pitch,arm=desiredZoom,clock=worldHours,weatherNow=storm;
        var origin=Here;bool oldHud=hud,lang=Words.Chinese;
        progress=JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(progress));
        progress.resolved&=~((1<<19)|(1<<20)|(1<<17)|(1<<18));
        progress.frostNotes=progress.windWest=progress.windEast=progress.starWheel=0;
        progress.stagSafe=false;
        int money=progress.coins;
        RestoreIce();Physics.SyncTransforms();Words.Set(false);Show(Page.Explore);
        worldHours=10.54f;storm=.48f;hud=false;
        check(Resources.Load<Shader>("HollowIce").isSupported,"Hollow ice transmission");
        void View(Vector3 p,float facing,float down,float dist)
        {
            Place(p,facing);pitch=down;zoom=desiredZoom=dist;
            WinterTick(0);
        }
        View(W.Market+V(-2.1f,0,-1.57f),58,4,4.4f);
        yield return photo("SnowMarket");
        Interact();Decide(1);
        check(page==Page.Explore && progress.coins==money,"Snow market browsing costs nothing");
        View(W.Refuge+V(0,.08f,-1.93f),0,-1,3.59f);
        yield return photo("Mittens");
        Interact();check(page==Page.Inquiry && winter.details[3].activeInHierarchy &&
            !winter.details[2].activeInHierarchy,"Refuge and tea remain visible when market is culled");Decide(0);
        // First visit by the shore, without magic or the camp clue.
        View(V(305,32.17f,1449),0,49,7.7f);
        yield return photo("BorrowedStarsIce");
        View(IceEdge,0,14,4.5f);
        yield return photo("Fissure");
        for(int i=0;i<305 && Here.z<1462;i++)body.Move(V(0,-.17f,.18f));
        check(body.isGrounded && At(W.Chart,4) && Here.y<23,"Shore to observatory on foot "+Here);
        Interact();Decide(2);
        check(!ResolvedStop(20) && progress.starWheel==0,"A split reflection does not ring");
        Interact();Decide(0);Interact();Words.Set(true);
        check(page==Page.Inquiry && progress.starWheel==1,"Lake chart keeps orientation across language change");
        Decide(0);Interact();Decide(2);
        check(ResolvedStop(20) && !ResolvedStop(19),"Lake before glacier");
        for(int i=0;i<240;i++)WinterTick(.06f);
        check(winter.tones[12].gameObject.activeSelf && !winter.tones[0].gameObject.activeSelf,"Twelve bells and a dark seat");
        View(V(282,22.11f,1460),35,-9,4.3f);
        yield return photo("BellSeats");
        // Pass behind the instrument and take the warm western passage.
        for(int i=0;i<52;i++)body.Move(V(0,-.12f,.2f));
        for(int i=0;i<635 && Here.x>174;i++)body.Move(V(-.2f,-.115f,0));
        check(Here.y>31 && At(W.Spring,5),"Geothermal route from below the lake "+Here);
        progress.health=12;progress.spirit=5;Interact();
        check(progress.health>99 && progress.spirit>99,"Hidden spring restores both bars");
        View(W.Spring+V(-6,.14f,-2),67,3,2.5f);
        yield return photo("MineralSpring");
        View(W.Snare+V(2.16f,0,.51f),-139,-4,3.01f);
        yield return photo("Stag");
        Interact();Decide(0);check(!progress.stagSafe,"Stag remains if the line pulls tight");
        Interact();Decide(1);
        for(int i=0;i<510 && guideNode<3;i++)
        {
            LeadStag(.05f);
            Vector3 dir=winter.deer.position-Here;dir.y=0;
            if(dir.sqrMagnitude>3.2f)body.Move(.21f*dir.normalized-Vector3.up*.12f);
        }
        check(progress.stagSafe && At(W.Spring,6.72f) && !winter.rope.gameObject.activeSelf,"Rescued stag guides through the waterfall "+Here);
        Words.Set(false);
        View(V(1191,118.12f,1399),0,1,5);
        for(int i=0;i<950 && Here.z<1434;i++)body.Move(V(0,-.165f,.196f));
        check(Here.y>117 && Here.z>1432 && body.isGrounded,"East approach to glacier on foot "+Here);
        pitch=-22;cameraReady=false;zoom=desiredZoom=7;
        yield return photo("BellflowerArch");
        worldHours=22;
        View(W.Lookout+V(-2,0,-2),-26,-29,5);
        yield return photo("AuroraRidge");
        worldHours=10.54f;
        View(W.Horn+V(0,0,-2),0,4,2.8f);
        Interact();Decide(0);check(!ResolvedStop(19) && page==Page.Inquiry,"Mismatched vanes are reversible");Decide(0);
        View(W.Vane(0)+V(0,0,-2),0,-7,3.2f);
        Interact();Words.Set(true);Decide(0);
        Checkpoint();
        void Checkpoint()
        {
            var copy=JsonUtility.FromJson<SaveData>(System.IO.File.ReadAllText(saveFile));
            check(copy.windWest==2 && copy.windEast==0 && copy.starWheel==2 && copy.stagSafe,"West vane, stars and stag survive saving");
        }
        View(W.Vane(1)+V(0,0,-2),0,-12,3.57f);
        Interact();Decide(1);
        yield return photo("FrostFlowers");
        View(W.Horn+V(0,0,-2),0,2,2.56f);
        hud=true;Interact();yield return photo("ListeningHornCN");Decide(0);hud=false;
        check(ResolvedStop(19) && progress.coins==money+800,"Glacier matches cylinder");
        Interact();Decide(0);
        check(progress.coins==money+800,"Replaying a recording does not repeat a reward");
        for(int i=0;i<48;i++)WinterTick(.06f);
        View(W.Sled+V(.21f,0,1.35f),-90,9,5);
        Interact();check(Sledding,"Can board when the powder clears");
        for(int i=0;i<145 && Sledding;i++)Move(Vector3.zero,false,false,1/30f);
        yield return photo("Downhill");
        for(int i=0;i<1650 && Sledding;i++)Move(Vector3.zero,false,false,1/30f);
        check(!Sledding && Here.x<357 && body.isGrounded,"Sled to the eastern shore "+Here);
        if(Sledding)EndSled();
        // Test the reverse order and the optional spell route separately.
        progress.resolved=(progress.resolved|1<<17|1<<18)&~((1<<19)|(1<<20));
        progress.spirit=100;progress.surge=0;
        progress.windEast=progress.windWest=progress.starWheel=0;
        RestoreIce();
        for(int j=0;j<2;j++)
        {
            View(W.Vane(j)+V(0,0,-2),0,0,3);
            Interact();Decide(2);
        }
        View(W.Horn+V(0,0,-2),0,0,3);
        Interact();Decide(0);
        check(ResolvedStop(19) && !ResolvedStop(20),"Optional wind weaving, glacier before lake");
        View(W.Chart+V(0,.26f,-2),0,-7,3);
        Interact();Decide(1);Interact();Decide(2);
        check(ResolvedStop(20) && progress.spirit==64,"Optional refraction and spirit cost");
        yield return CrossingSurvey(check);
        save.resolved|=progress.resolved&((1<<19)|(1<<20));
        progress=save;
        RestoreIce();Show(Page.Explore);Words.Set(lang);
        worldHours=clock;storm=weatherNow;hud=oldHud;
        View(origin,look,angle,arm);Save();
    }
}
