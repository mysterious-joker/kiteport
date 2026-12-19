using System.Collections;
using System.IO;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{

    // Exercise the destructive branch only on a newly created, disposable slot.
    IEnumerator JourneyChecks(Action<bool,string> check,Func<string,IEnumerator> photo)
    {
        if(!testRun)throw new InvalidOperationException();
        var previous=saveFile;
        var lang=Chinese;
        string file=Path.Combine(Application.temporaryCachePath,"fernwake-check-"+Guid.NewGuid().ToString("N")+".json");
        string legacy="{\"version\":3,\"coins\":62,\"dayNumber\":7,\"hour\":11.75,\"leaves\":63,\"finds\":1152,\"liftLesson\":true,\"windGate\":3,\"watched\":true,\"home\":[]}";
        File.WriteAllText(file,legacy);saveFile=file;
        Dismount();Show(Page.Explore);Place(BayIsland.AureliaSpawn,0);
        ReadProgress();worldHours=(progress.dayNumber-1)*24+progress.hour;
        check(HaveFlight && progress.fleet.Count==3 && OwnCar(0) && OwnCar(1) && OwnCar(3) && progress.carOne==0 && progress.carTwo==1 && progress.carThree==3 && LeafCount==6 &&
            progress.coins==5038 && DayNumber==7 && progress.records.Count>=7 && progress.records.TrueForAll(r=>r.day==0),"undated history, flight and previous three-car assignment");
        Save();Words.Set(false);ReadProgress();
        check(File.ReadAllText(file+".pre-0.7")==legacy && progress.version==5 && HaveFlight,"0.6 adventure archived unchanged");
        var bytes=File.ReadAllText(file);
        Show(Page.Reset);check(!ClearAdventure(),"reset requires second confirmation");CancelReset();
        check(File.ReadAllText(file)==bytes && page==Page.Menu,"declining leaves all bytes intact");
        Show(Page.Reset);Words.Set(true);yield return photo("StartOverCN");
        Show(Page.LastChance);yield return photo("ConfirmCN");
        check(ClearAdventure() && Chinese && !File.Exists(file) && !File.Exists(file+".pre-0.7") && progress.records.Count==0 &&
            !progress.watched && !CanLift && LeafCount==0 && OwnCar(3) && progress.fleet.Count==1 && progress.coins==1000 && progress.carTwo==-1 && progress.carThree==-1 &&
            NumberFor(16)==1 && (Here-BayIsland.AureliaSpawn).sqrMagnitude<.1f,"confirmed reset only clears disposable adventure and retains locale");
        tracked=pin=-1;routePin=false;hud=true;
        BeginFilm(Prologue);EndFilm();Journal();
        check(page==Page.Explore && LeafCount==0 && progress.watched,"no artifact before the first stone");
        Words.Set(false);FollowLead();ActivePlay(.1f);yield return photo("NewAdventure");
        Show(Page.Help);yield return photo("Help");Show(Page.Explore);
        Discover(20);Discover(19);Discover(20);
        Save();Words.Set(true);ReadProgress();
        int first=progress.records.FindIndex(r=>r.key=="visit.20");
        check(first>=0 && progress.records[first+1].key=="visit.19" && progress.records.FindLastIndex(r=>r.key=="visit.20")==first &&
            !ResolvedStop(20) && OpenStop==16,"lake then glacier persists before local evidence, in both languages");
        progress.spirit=3;
        Place(BayIsland.AureliaClasp+V(0,0,-1),0);Interact();Answer(0);ActivePlay(30);
        check(page==Page.Taking && progress.spirit==100 && progress.surge==300 && !CanLift,"restore before pickup movie, no future powers");
        FinishPickup();ActivePlay(30);yield return photo("FirstStoneCN");
        Words.Set(false);yield return photo("FirstStone");
        check(LeafCount==1 && progress.surge==300 && page==Page.Book,"surge still at 5:00 while reading");
        Show(Page.Explore);
        var beforeWait=JsonUtility.ToJson(progress);Place(BayIsland.AureliaSpawn+Vector3.forward*28,0);
        ActivePlay(301);Save();ReadProgress();Place(FirstEcho,0);TravelPrompt(true);
        check(!Surging && ResolvedStop(16) && progress.bridgeEcho,"leave and return after surge and reload");
        progress=JsonUtility.FromJson<SaveData>(beforeWait);
        Show(Page.Explore);Place(FirstEcho,0);TravelPrompt(true);ActivePlay(12);
        check(progress.bridgeEcho && page==Page.Inquiry && progress.surge==300,"bridge echo and paused conversation");
        Show(Page.Explore);ActivePlay(23.25f);
        Save();Words.Set(true);ReadProgress();Restore(0);
        check(progress.surge==276.75f && LeafCount==1 && progress.records.FindAll(r=>r.key=="leaf.0").Count==1,"duplicate pickup cannot extend surge across reload");
        OpenLog();ActivePlay(20);yield return photo("NotebookCN");Words.Set(false);yield return photo("Notebook");
        Show(Page.Map);ActivePlay(20);yield return photo("JourneyMap");
        townChart=true;yield return photo("TownChart");townChart=false;
        check(progress.surge==276.75f,"no journal or map time charged");
        Show(Page.Explore);DustTrail();yield return photo("Surge");Restore(1);FinishPickup();Show(Page.Explore);ActivePlay(299.75f);
        check(progress.surge==.25f && SpendSpirit(20) && progress.spirit==100,"refresh never stacks and leaves casts free");
        ActivePlay(.25f);check(!Surging && progress.spirit==100 && SpendSpirit(6) && progress.spirit==94,"expiry exactly at 300 active seconds");
        const float step=1f/30;
        void Drop(float metres){
            Place(BayIsland.AureliaSpawn+Vector3.up*metres,0);
            for(int i=0;i<160 && page==Page.Explore;i++){Move(Vector3.zero,false,false,step);if(body.isGrounded)break;}
        }
        Drop(2);check(progress.health==100,"step down safely");
        Drop(8);check(progress.health>0 && progress.health<100,"hard landing hurts");
        ActivePlay(step);float before=worldHours;
        BeginRest();ActivePlay(91);FinishRest();FinishRest();
        check(progress.health==100 && progress.spirit==100 && Abs(worldHours-before-.5f)<.01f,"rest advances one half hour once");
        Drop(28);check(page==Page.Recovery && progress.health==0 && progress.hasSafe,"plunge calls for recovery");
        if(page==Page.Recovery){
            yield return photo("EchoHome");SafeRecovery(false);
            check(progress.health==50 && At(BayIsland.AureliaSpawn,1) && LeafCount==2,"safe point and inventory");
        }
        Drop(28);SafeRecovery(true);
        check(progress.health==100 && At(BayIsland.AureliaBed,1) && Stage==0,"home recovery without thirteenth chime");
        for(int j=0;j<2;j++){Place(orchards07[j]+Vector3.right,0);FieldLife();TravelPrompt(true);TravelPrompt(true);}
        check(progress.apples==2 && progress.pears==2,"both fruits, one harvest a day");
        Place(RayBed,0);swimming=true;progress.spirit=1;TravelPrompt(true);Decide(0);
        check(progress.reefSong && progress.spirit==100,"rescue ray underwater");
        Place(BayIsland.AureliaSpawn+Vector3.up*14,0);progress.leaves|=32;
        progress.spirit=4;ToggleLift();check(!flying && progress.spirit==4,"insufficient launch reserve");progress.spirit=12;ToggleLift();check(flying && progress.spirit==9,"launch debit");progress.spirit=.01f;ActivePlay(.3f);
        float start=Here.y;diveAxis=1;
        Fly(Vector3.zero,true,step);ToggleLift();
        check(glideLock && descending && Here.y<=start,"no free ascent when empty");
        for(int j=0;j<250 && flying;j++)Fly(Vector3.zero,true,step);
        diveAxis=0;
        check(!flying && progress.health==100 && Here.y<5,"safe exhaustion landing");
        ActivePlay(11);check(progress.spirit==0,"no passive restoration");
        CatchBreath();ActivePlay(2);check(progress.spirit==0,"settle before breathing");
        ActivePlay(2);check(progress.spirit==6,"one echo after four seconds");
        ActivePlay(9);check(progress.spirit==12,"breathing caps at twelve");
        GoHome();check(At(BayIsland.AureliaBed,1),"free safe return home");
        File.Delete(file);saveFile=previous;Words.Set(lang);
    }
}
