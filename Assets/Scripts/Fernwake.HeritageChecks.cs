using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    bool architectureCamera;
    IEnumerator HeritageWalk(Action<bool,string> check,Func<string,IEnumerator> photo)
    {
        welcome=false;hud=false;worldHours=11;Show(Page.Explore);SetLight();
        const float dt=1/40f;
        void StartAt(Vector3 p,float h)
        {
            Show(Page.Explore);Place(p,h);AureliaTime(.4f);Physics.SyncTransforms();
            pitch=9;zoom=desiredZoom=3.8f;cameraReady=false;Follow(dt);
        }
        void Step(Vector3 axis)
        {
            Move(axis,false,false,dt);
            bay.AureliaTick(Here,dt,time,Day,daylight,false,false,progress.leaves);
            Physics.SyncTransforms();
        }
        bool Walk(float x,float z,float tolerance=.23f)
        {
            Vector3 d=V(x-Here.x,0,z-Here.z);
            int budget=CeilToInt(d.magnitude*16)+22;
            while(budget-->0 && d.magnitude>tolerance)
            {
                Step(d.normalized);
                d=V(x-Here.x,0,z-Here.z);
            }
            if(d.magnitude>tolerance)Debug.LogWarning("STOPPED "+Here+" towards "+V(x,0,z));
            return d.magnitude<=tolerance;
        }
        void Settle(float seconds)
        {
            for(int i=0;i<seconds/dt;i++)LandmarkTick(dt);
            Physics.SyncTransforms();
        }
        IEnumerator View(string name,Vector3 from,Vector3 look,float angle=60)
        {
            bool visible=avatar.gameObject.activeSelf;
            avatar.gameObject.SetActive(false);
            architectureCamera=true;
            eye.transform.position=from;eye.transform.LookAt(look);
            eye.fieldOfView=angle;
            yield return photo(name);
            architectureCamera=false;avatar.gameObject.SetActive(visible);eye.fieldOfView=56;
            cameraReady=false;
        }
        bool Spiral(int sign)
        {
            for(int j=1;j<=140;j++)
            {
                var p=BayIsland.BelfryPoint(sign==1?j/140f:1-j/140f);
                if(sign==1 && j==71)
                {
                    Save();ReadProgress();RestoreLandmarks();
                    check(RestoreFoothold() && Abs(Here.y-15.18f)<.37f,"resume halfway up the stair "+Here);
                }
                if(!Walk(p.x,p.z,.20f) || Abs(Here.y-p.y)>.45f)
                {
                    Debug.LogWarning("Stair failed "+sign+" at "+j+" wanted "+p+" got "+Here);
                    return false;
                }
            }
            return true;
        }
        Words.Set(true);
        StartAt(V(610,7.12f,502.13f),0);
        pitch=14;yield return photo("GuardEntry");
        yield return View("GuardJoin",V(610,8.42f,500.1f),V(610,7,507));
        check(Walk(610,570) && !swimming && Here.y< -14,"second corridor descent "+Here);
        check(Walk(610,502) && Here.y>6.97f,"second corridor ascent "+Here);

        StartAt(V(620,7.16f,496),0);
        check(Walk(620,584) && !swimming && Here.y< -14,"market to burial hall "+Here);
        pitch=0;zoom=desiredZoom=3;cameraReady=false;yield return photo("RoyalApproach");
        yield return View("RoyalMask",V(617.34f,-10.49f,586.15f),V(620,-12.74f,590));
        yield return View("Coffin",V(623.3f,-11.01f,593.6f),V(620,-13.01f,590.83f),52);
        check(Walk(625.8f,584)&&Walk(625.8f,598)&&Walk(617.32f,602.69f),"around the royal dais "+Here);
        var money=progress.coins;
        Interact();Decide(0);check(!progress.balanced,"light side stays raised");
        Interact();hud=true;yield return photo("BalanceCN");Words.Set(false);
        yield return photo("BalanceEN");hud=false;Decide(1);Settle(2.4f);
        check(progress.balanced && Walk(620,603.27f) && Walk(620,644) && Abs(Here.y+26)<.24f,"scales to middle landing "+Here);
        yield return View("Hall",V(620,-23.98f,639.44f),V(620,-23.11f,650),72);
        check(Walk(592,644) && Walk(592,646.2f),"west passage "+Here);
        yield return View("FerryBefore",V(599,-22.25f,640),V(589,-23.75f,646),71);
        Interact();Decide(0);Settle(5);
        check(progress.riverLit,"read five names");yield return View("FerryAfter",V(593,-23.42f,643),V(590,-23.95f,649),69);
        check(Walk(597,646.21f),"reach wage box");Interact();Interact();Settle(1);
        check(progress.coins==money+900,"first chest pays once "+progress.coins);
        check(Walk(597,644)&&Walk(623,644.02f),"return to dial "+Here);
        yield return View("Dial",V(622.5f,-23.64f,645.18f),V(623,-24.83f,647));
        Interact();Decide(0);check(!progress.treasuryOpen,"sunrise is a retry");
        Interact();Decide(2);Settle(2.8f);
        check(progress.treasuryOpen && Walk(666,644) && Abs(Here.y+37)<.23f && !swimming,"descend to lowest level "+Here);
        check(Walk(669,643.59f),"approach king's chest");Interact();Settle(1.25f);
        check(progress.coins==money+4500,"treasury payout "+progress.coins);
        yield return View("Treasure",V(663,-33.72f,641.09f),V(671,-35.37f,645.55f),66);
        Save();ReadProgress();RestoreLandmarks();
        check(RestoreFoothold() && Abs(Here.y+37)<.21f,"reload inside treasury "+Here);
        Interact();check(progress.coins==money+4500 && Gold(0) && Gold(1),"two paid chest ids survive reload");
        check(Walk(674,643.6f),"reach miniature boat");Interact();Settle(3);
        check(progress.nightBoat,"night boat sails");
        yield return View("Skiff",V(667,-34.45f,647.28f),V(672,-33.66f,644));
        check(Walk(620,643.6f)&&Walk(620,601.22f)&&!swimming&&Here.y> -15.25f,"return through both open slabs "+Here);

        StartAt(V(14,4.17f,-314),0);
        yield return View("Tower",V(1,8.36f,-335),V(14,20,-304),68);
        check(Walk(14,-306),"walk into clock tower "+Here);
        Interact();check(page==Page.Inquiry && !passenger,"escapement reachable");Show(Page.Explore);
        yield return View("WindingHouse",V(14,5.9f,-309.7f),V(14,8.11f,-303),76);
        check(Walk(14,-304.26f),"enter lift "+Here);
        float hp=progress.health;
        Interact();Settle(3.4f);
        check(passenger && Here.y>13 && Here.y<18,"cage carries player midway "+Here);
        yield return photo("InsideLift");Settle(4.1f);
        check(!passenger && body.enabled && Abs(Here.y-26.18f)<.18f && progress.health==hp,"upper platform "+Here);
        Save();ReadProgress();RestoreLandmarks();
        check(progress.liftUp && RestoreFoothold() && Abs(Here.y-26.18f)<.25f,"saved cabin stays on top floor "+Here);
        check(Walk(14,-308.69f),"walk out of cage "+Here);
        Interact();Settle(.8f);check(homeSong<2,"turn pinned roll");
        yield return View("Belfry",V(14,27.61f,-309.64f),V(14,30.25f,-302),72);
        yield return View("Barrel",V(14.15f,27.6f,-307.87f),V(15.14f,27.24f,-309.35f));
        check(Walk(14,-304.25f),"reboard lift");Interact();Settle(7.2f);
        check(!passenger && Here.y<4.31f && progress.health==hp,"ride down "+Here);
        check(Walk(14,-308.88f)&&Walk(17.38f,-308.89f)&&Walk(17.38f,-304),"approach first winder "+Here);
        bool up=Spiral(1);check(up && Here.y>25.85f,"climb 140 spiral treads "+Here);
        if(up)
        {
            yield return View("Helix",V(15.71f,23.57f,-307.09f),V(12.28f,19.42f,-305.96f),78);
            check(Walk(10.62f,-307.67f)&&Walk(15.38f,-307.72f)&&Walk(15.38f,-306.07f),"walk to bell pull "+Here);
            Interact();Settle(7.3f);
            check(progress.liftUp && Here.y>26 && !passenger,"call the lift to the upper gallery");
            check(Walk(15.38f,-307.7f)&&Walk(10.62f,-307.73f)&&Walk(10.62f,-306.1f)&&Walk(10.62f,-304)&&Spiral(-1)&&Here.y<4.42f,"walk down spiral "+Here);
        }

        StartAt(V(-14,4.17f,-316),0);
        yield return View("FirstLight",V(-10.84f,7.93f,-330),V(-14,14.8f,-310),72);
        check(Walk(-14,-302.48f),"walk through chapel "+Here);
        yield return View("Nave",V(-14,6.3f,-309.5f),V(-14,9.6f,-296),71);
        yield return View("Rose",V(-14,6.9f,-298.1f),V(-14,10,-310.9f),68);
        check(Walk(-11.4f,-302.45f)&&Walk(-11.4f,-297.56f)&&Walk(-14,-297.56f),"walk around altar "+Here);
        Interact();Settle(1.01f);check(progress.organMemory && organAge<2,"organ and rose window");
        yield return View("Organ",V(-11.8f,6,-299.1f),V(-14,5.7f,-296.5f),66);
        check(Walk(-11.4f,-297.56f)&&Walk(-11.4f,-302.44f)&&Walk(-14,-302.45f),"walk back to the altar "+Here);
        Settle(2.9f);
        yield return View("Letter",V(-14.77f,5.78f,-302.43f),V(-14,5.02f,-301.02f),55);
        Interact();
        check(page==Page.Inquiry && drawer==1 && progress.records.Exists(r=>r.key=="chapel.letter"),"the two melodies unlock Mum’s note");
        Show(Page.Explore);
        check(Walk(-14,-314),"walk back to square "+Here);
        StartAt(BayIsland.AureliaWatch+Vector3.left*2.57f,90);
        Words.Set(true);hud=true;Interact();
        for(int i=0;i<16;i++)yield return null;
        yield return photo("Oren");
        check(SpeakingToResident && talkingTo==0,"watchmaker recognition");
        Show(Page.Explore);
        foreach(int j in new[]{1,2,3,4,5,6,7})
        {
            var pos=townfolk[j].actor.position;
            bool east=pos.x>0;
            StartAt(pos+Vector3.right*(east?-2.34f:2.34f),east?90:270);
            Interact();
            for(int i=0;i<12;i++)yield return null;
            check(SpeakingToResident && talkingTo==j,"neighbor conversation "+j+" "+Here);
            yield return photo("Neighbor"+j);
            Show(Page.Explore);
        }
        hud=false;
        StartAt(BayIsland.AureliaCat+Vector3.right,270);Interact();
        check((progress.goodbye&256)!=0,"pet Marmalade");
        yield return View("Marmalade",V(-4.7f,4.74f,-356.1f),V(-6,4.43f,-355),54);
        StartAt(V(-70,4.2f,-341),270);yield return View("Brood",V(-76,2.5f,-332),V(-80,.11f,-342),65);
        worldHours=5.32f;StartAt(V(4,4.14f,-351),90);
        yield return View("Bread",V(3.2f,5.19f,-349.6f),V(1,5.16f,-351.5f),52);
        // Traverse both buildings with normal movement, collision and pocket doors.
        worldHours=10.26f;SetLight();StartAt(V(-24,4.12f,-308),270);
        for(int k=0;k<Faces+1;k++)StreetTick(.04f);
        yield return View("LibraryFront",V(-20.65f,6.26f,-312.57f),V(-30,9.37f,-307.6f),74);
        check(Walk(-30.42f,-308),"library threshold "+Here);
        pitch=-8;cameraReady=false;Follow(dt);yield return photo("LibraryWalk");
        yield return View("ReadingRoom",V(-29.95f,5.92f,-308),V(-41,8.61f,-308),73);
        check(Walk(-30.54f,-305.31f)&&Walk(-34.87f,-305.31f)&&Walk(-35.06f,-308)&&Walk(-41.13f,-308),"reach lending desk "+Here);
        Interact();check(page==Page.Inquiry && progress.libraryLoan,"read the old lending card");
        hud=true;yield return photo("LendingCard");hud=false;Decide(0);
        check(Walk(-34.74f,-308)&&Walk(-34.74f,-305.29f)&&Walk(-30.61f,-305.29f)&&Walk(-30.64f,-302.65f)&&Walk(-41.36f,-302.65f)
            &&Abs(Here.y-8.14f)<.23f,"walk up gallery stair "+Here);
        pitch=12;heading=yaw=55;cameraReady=false;Follow(dt);yield return photo("LibraryLanding");
        yield return View("LibraryGallery",V(-41.22f,9.82f,-303.09f),V(-33.1f,7.31f,-310.53f),72);
        check(Walk(-41.62f,-308),"reach swan "+Here);
        Interact();Decide(0);check(!progress.librarySky,"retry the star dial");
        Interact();Decide(1);check(progress.librarySky,"unlock the swan");
        Step(Vector3.zero);Save();ReadProgress();RestoreLandmarks();
        check(RestoreFoothold() && Abs(Here.y-8.14f)<.23f && progress.librarySky,"reload on gallery floor "+Here);
        for(int i=0;i<25;i++)AureliaTime(.1f);
        yield return View("Planisphere",V(-38.13f,9.54f,-308.14f),V(-44.23f,10.54f,-308),63);
        check(Walk(-41.47f,-313.32f)&&Walk(-32.67f,-313.32f),"walk along upper stacks "+Here);
        Interact();check(page==Page.Inquiry && replies.Length==2,"choose a returned book");Decide(1);Decide(0);
        check(Walk(-41.4f,-313.26f)&&Walk(-41.45f,-302.67f)&&Walk(-30.42f,-302.67f)&&Walk(-30.43f,-308)&&Walk(-25,-308)
           &&Here.y<4.4f,"return to the library street "+Here);
        StartAt(V(0,4.12f,-302),0);
        yield return View("RoyalStair",V(2.52f,6.3f,-301),V(0,16.9f,-276),65);
        check(Walk(0,-285)&&Abs(Here.y-9.34f)<.31f&&Walk(0,-272)&&Walk(0,-265)&&Here.y>14,"royal stair and landing "+Here);
        for(int k=0;k<Faces+1;k++)StreetTick(.04f);
        pitch=-3;cameraReady=false;Follow(dt);yield return photo("HallWalk");
        yield return View("Council",V(.32f,16.2f,-269.09f),V(.74f,17.43f,-254.7f),72);
        check(Walk(1.63f,-265),"mill approach "+Here);Interact();
        check(progress.millClosed,"stop the waterwheel");
        yield return View("Waterwheel",V(1.98f,15.92f,-266.59f),V(3.42f,15.29f,-265),59);
        check(Walk(0,-265)&&Walk(0,-261)&&Walk(-1.65f,-261),"council register "+Here);
        Interact();check(page==Page.Inquiry && progress.records.Exists(r=>r.key=="hall.minutes"),"read minutes");Decide(0);
        Step(Vector3.zero);Save();ReadProgress();RestoreLandmarks();
        check(RestoreFoothold() && At(V(-1.45f,14.14f,-261),.6f) && progress.millClosed,"reload at register "+Here);
        check(Walk(0,-261)&&Walk(0,-254.88f),"walk the aisle "+Here);
        yield return View("Throne",V(.31f,16.09f,-259.23f),V(3.31f,16.68f,-254),62);
        check(Walk(-1.94f,-254.52f),"inspect charter "+Here);Interact();
        check(page==Page.Inquiry,"read charter");Decide(0);
        check(Walk(0,-254.62f)&&Walk(0,-269)&&Walk(0,-300)&&Here.y<4.42f,"leave palace on foot "+Here);
        Save();ReadProgress();RestoreLandmarks();
        check(progress.libraryLoan && progress.librarySky && progress.millClosed,"reopen the lending and council records");
        StartAt(V(.28f,4.11f,-324),0);
        for(int k=0;k<Faces+1;k++)StreetTick(.04f);
        yield return View("SwanCourt",V(2,6.13f,-325.11f),V(0,5.98f,-318),62);
        yield return View("SpringDetail",V(-2.24f,7.19f,-321.3f),V(0,5.53f,-318),63);
        worldHours=20;SetLight();StartAt(V(0,4.11f,-324),0);
        yield return View("AfterDark",V(2,6.13f,-325.11f),V(0,6.02f,-318),62);
        StartAt(V(-34,4.18f,-310),270);
        yield return View("ReadingNight",V(-30.56f,5.68f,-310.84f),V(-41,8.49f,-307.85f),69);
        // Sample one continuous town morning, including a full delivery,
        // both directions through the library door, and a stop at the stall.
        worldHours=9.5f;SetLight();StartAt(V(-17.5f,4.07f,-331),0);
        var shopping=rounds.Find(r=>r.local && r.slot==0);
        var reader=rounds.Find(r=>r.kind==Errand.Reader);
        bool picked=false,stopped=false,entered=false,passing=false;
        int crossings=0;
        var guest=reader.current;
        var blocked=new HashSet<int>();
        for(int i=0;i<1260;i++){
            worldHours=9.5f+i*.1f/68;
            StreetTick(.1f);AureliaTime(.1f);
            if(i%2==0){
                Physics.SyncTransforms();
                foreach(var path in rounds)
                {
                    if(!path.local || !path.Working(Day) || blocked.Contains(path.slot))continue;
                    var from=path.current+Vector3.up*.255f;
                    var to=path.current+Vector3.up*1.53f;
                    if(!Physics.CheckCapsule(from,to,.191f,WorldMask,QueryTriggerInteraction.Ignore))continue;
                    var hit=Physics.OverlapCapsule(from,to,.191f,WorldMask,QueryTriggerInteraction.Ignore)[0];
                    Debug.LogWarning("ROUTE CONTACT "+path.slot+" "+path.current+" "+hit.name+" "+hit.transform.parent);
                    blocked.Add(path.slot);
                }
            }
            if(shopping.returning && shopping.moving && !picked && shopping.current.z< -344 && shopping.current.z> -352)
            {
                picked=parcels[shopping.slot].activeInHierarchy;
                var p=shopping.current;
                yield return View("Shopper",p+V(1.5f,1.61f,3.65f),p+V(0,1.04f,0),44);
            }
            if(!shopping.moving && !shopping.returning)stopped|=!parcels[shopping.slot].activeSelf;
            if(i>0 && (guest.x+28.71f)*(reader.current.x+28.71f)<0)crossings++;
            if(reader.current.x< -34)entered=true;
            guest=reader.current;
            if(!passing && reader.moving && !reader.returning && reader.current.x< -29.6f && reader.current.x> -30.2f)
            {
                passing=true;
                check(castAt[3]==reader && walkers[3].actor.gameObject.activeInHierarchy,"same detailed reader at the threshold");
                yield return View("ReaderAtDoor",V(-32.32f,5.73f,-305.86f),V(-29.55f,5.34f,-308),66);
            }
        }
        check(blocked.Count==0,"twelve pedestrian routes clear of architecture");
        check(picked && stopped,"basket only after shopping");
        check(entered && passing && crossings>=2,"library reader round trip x"+crossings);
        worldHours=20;SetLight();StartAt(V(-14,4.19f,-305),0);
        yield return View("Compline",V(-14,5.88f,-309.1f),V(-14,8.91f,-296),76);
    }
}
