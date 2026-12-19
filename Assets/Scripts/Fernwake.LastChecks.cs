using System.Collections;
using System.IO;
using UnityEngine;
using static BayMesh;
using static BayIsland;
using static UnityEngine.Mathf;

public sealed partial class Fernwake
{
    IEnumerator TownWalk(System.Action<bool,string> check,System.Func<string,IEnumerator> photo,bool realtime)
    {
        const float dt=1/30f;
        var path=new Vector3[]{AureliaBed,V(-19,4,-353),V(-19,4,-358),V(-5,4,-358),V(0,4,-358),
            V(0,4,-337),V(10.49f,4,-337)};
        int before=progress.leaves;
        Transform oren=townfolk[0].actor;
        Place(path[0],-90);zoom=desiredZoom=2.7f;pitch=6;
        AureliaTime(dt);
        if(photo!=null)yield return photo("Bedroom");
        for(int lap=0;lap<2;lap++)
        {
            bool continuous=true;
            var samples=new System.Collections.Generic.List<float>(900);
            for(int n=1;n<path.Length*2-1;n++)
            {
                int index=n<path.Length?n:2*path.Length-2-n;
                Vector3 target=path[index];
                bool reached=false;
                for(int i=0;i<250;i++)
                {
                    Vector3 d=target-Here;d.y=0;
                    if(d.magnitude<.29f){reached=true;break;}
                    Vector3 old=Here;
                    yaw=MoveTowardsAngle(yaw,Atan2(d.x,d.z)*Rad2Deg,9);
                    Move(d.normalized,false,false,dt);
                    if(!realtime){AureliaTime(dt);Physics.SyncTransforms();Follow(dt);}
                    continuous&=(Here-old).sqrMagnitude<.24f && Here.y>3.85f && Here.y<4.55f && !Inside && !swimming;
                    if(realtime){yield return null;samples.Add(Time.unscaledDeltaTime*1000);}
                }
                if(!reached){check(false,"town path "+n+" blocked at "+Here+" heading for "+target);yield break;}
                if(n==6)
                {
                    check(bay.InAureliaRoom(Here) && At(oren.position,3.4f),"cross shop threshold on foot "+Here);
                    if(photo!=null && lap==0)
                    {
                        yield return photo("Clockshop");
                        yaw=-90;cameraReady=false;yield return photo("StreetFromShop");
                    }
                }
                if(n==4 && photo!=null && lap==0){yaw=0;cameraReady=false;yield return photo("Lane");}
            }
            check(continuous && At(AureliaBed,1) && progress.leaves==before && townfolk[0].actor==oren,
                "bedroom to watchmaker round trip "+lap+" "+Here);
            if(realtime)
            {
                samples.Sort();int count=samples.Count;
                Debug.Log($"TOWN {lap} {count} {samples[count/2]:F1} {samples[FloorToInt(count*.95f)]:F1} {samples[count-1]:F1} {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576}");
            }
        }
    }
    IEnumerator LastChecks(System.Action<bool,string> check,System.Func<string,IEnumerator> photo)
    {
        var former=Here;
        int previousLeads=progress.windLeads;
        for(int i=0;i<3;i++)
        {
            progress.windLeads=0;
            NeighborTalk(i==0?0:i==1?2:7);
            check(progress.windLeads==1<<i,"independent local testimony "+i);
            Show(Page.Explore);
        }
        progress.windLeads=previousLeads;
        int coins=progress.coins;
        worldHours=20.06f;hud=false;
        Place(V(-27,4,-331),0);pitch=-5;yield return photo("EveningMarket");
        Place(V(-54,3.8f,-333),-90);pitch=-10;yield return photo("LanternLake");
        worldHours=16.86f;Place(V(2,4,-338),0);pitch=4;yield return photo("AfterSchool");
        worldHours=12;hud=true;
        Words.Set(true);
        for(int i=0;i<10;i++)
        {
            OpenBook(i);flick=-10;
            yield return photo("StoneCN"+i);
        }
        Show(Page.Explore);Notes();evidence=true;
        turnTime=-10;yield return photo("EvidenceCN");Show(Page.Explore);
        for(int sectionIndex=1;sectionIndex<6;sectionIndex++)
        {
            Notes();TurnNotes(sectionIndex);turnTime=-10;
            yield return photo("JournalCN"+sectionIndex);
            Show(Page.Explore);
        }
        Words.Set(false);yield return TownWalk(check,photo,false);
        Show(Page.Explore);
        void Go(Vector3 p,float h=0)
        {
            Show(Page.Explore);Place(p,h);
            AureliaTime(.5f);Physics.SyncTransforms();
            Interact();
        }
        Go(AureliaWatch+Vector3.left*2.57f,90);
        Words.Set(true);yield return photo("WatchCN");
        Decide(0);
        Go(AureliaClock);Decide(0);Decide(0);
        check(progress.coins==coins && progress.clockRepair==1,"failed repair pays nothing");
        Go(AureliaClock);Decide(1);Decide(0);
        Go(AureliaWatch+Vector3.left*2.57f,90);Decide(0);
        Go(AureliaClock);comparisonAt-=3;yield return photo("Paired");
        Decide(0);check(!progress.clockProof,"comparison requires observing the slow hand");
        Decide(0);Decide(1);Decide(0);
        check(progress.coins==coins+500 && progress.clockProof,"repair once and compare synchronized watches");
        Go(AureliaFountain);
        check(film==BellCut && Stage==1,"thirteenth chime");
        ProjectFilm(7);yield return photo("Clock");
        ProjectFilm(19);yield return photo("Stars");EndFilm();
        Place(AureliaGate+Vector3.back*5,0);
        for(int n=0;n<260 && Here.z< -245.3f;n++)
        {
            Move(Vector3.forward,false,false,1/30f);
            AureliaTime(1/30f);Physics.SyncTransforms();
        }
        check(At(AureliaVault,3.2f) && !Inside && body.isGrounded,"walk through royal passage "+Here);
        yield return photo("LostYear");
        Interact();Decide(0);
        check(Stage==3 && !Revealed && film==0,"place book without auto-turning");
        Words.Set(false);yield return photo("Turn");
        Decide(0);check(Revealed && film==ReturnCut,"manual final page");
        if(film==ReturnCut)yield return PlayStudy(photo);
        Go(AureliaShore,-90);Decide(0);
        check(film==AssemblyCut,"assembly begins at lake");
        ProjectFilm(2);yield return photo("Gathering");
        ProjectFilm(10);yield return photo("Keel");
        ProjectFilm(20);yield return photo("Vessel");
        EndFilm();
        check(Stage==5 && Day>=20,"a quiet last night");
        Go(AureliaCat);Go(AureliaWatch+Vector3.left*2.57f,90);yield return photo("Farewell");Decide(0);
        check((progress.goodbye&257)==257,"farewell with Oren and Marmalade");
        Go(AureliaBed);Decide(0);
        check(film==0 && Stage==5,"decline departure");
        Go(AureliaBed);Decide(1);
        check(film==DepartureCut && File.Exists(saveFile+".last-night"),"last night preserved before launch");
        ProjectFilm(2);yield return photo("Dawn");
        ProjectFilm(9);yield return photo("Liftoff");
        ProjectFilm(20);yield return photo("Neral");EndFilm();
        welcome=false;ReadProgress();
        check(Stage==5 && LeafCount==10 && HaveFlight,"return after departure");
        Checkpoint();
        bool previousLanguage=Words.Chinese;
        Words.Set(!previousLanguage);ReadProgress();
        check(progress.bargains==1 && progress.iceChoice==2 && progress.clockProof && progress.goodbye==257 && Stage==5,"cross-language choice and farewell save");
        Words.Set(previousLanguage);
        Place(former,90);hud=false;
        if(File.Exists(saveFile+".last-night"))File.Delete(saveFile+".last-night");
    }
}
