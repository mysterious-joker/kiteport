using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;

// Each recovered leaf is permanent. The three lessons also save intermediate
// progress, so a traveller can leave a puzzle, explore and come back later.
public sealed partial class Fernwake
{
    static readonly (string place,string speaker,Vector3 at,int port)[] Stations={
        ("Aurelia","A voice in amber",BayIsland.AureliaClasp,16),
        ("Sun Kings’ tomb","The lock of three tides",V(623.7f,-15,578),1),
        ("Sporelight","Tavi   ·   Keeper of the vents",V(455.1f,12,-849),11),
        ("Pearl Sanctuary","Iru   ·   Tide pilot",V(-492.65f,-22,196),5),
        ("Petalfall","Sayo   ·   Bell founder",V(-431,9,-795),10),
        ("Court of Lanterns","Master Jian   ·   Weigher of clouds",V(939,215,-1156),8),
        ("Seven Wells","Kos   ·   Dealer in lost things",V(1253,9,109),12),
        ("Neon Mile","Dr Sen   ·   Night engineer",V(-970,5.12f,-526),7),
        ("Winterglass","Princess Vey   ·   Warden of the ice",V(624,32,1287),2),
        ("Sky observatory","Asha   ·   The last survey",V(1265,397,-980),8)
    };
    static readonly Vector3[] Roots={V(450.4f,12.8f,-840),V(455.5f,12.8f,-829),V(450.3f,12.8f,-817)};
    static readonly Vector3[] Currents={V(-490,-23,211),V(-482,-26,232),V(-490,-30,256)};
    static readonly Vector3[] Winds={V(1075,222,-1019),V(1075,228,-983),V(1075,235,-948)};
    const int CompleteBook=(1<<10)-1;
    int encounter=-1, sequence, reading, tracked=-1;
    bool margin,showGateHint;
    bool GatePuzzle=>page==Page.Talk && encounter==4 && !ReadLeaf(4);
    int RequiredMark=>encounter==4?BayIsland.GateStars(sequence):sequence==0?2:sequence==1?3:1;
    void HearGate()
    {
        if(!GatePuzzle)return;
        if((progress.gates & (1<<sequence))==0){
            progress.gates|=1<<sequence;
            LogEvent("gate."+sequence,10,0,new[]{"South → 3","Middle → 1","North → 2"}[sequence],new[]{"南 → 3","中 → 1","北 → 2"}[sequence]);
        }
        showGateHint=true;
        soundscape?.GateCall(RequiredMark);
    }
    string response="";
    float pulseAt=-100, flick, finaleAt=-100;
    bool ReadLeaf(int id)=>(progress.leaves&(1<<id))!=0;
    bool HaveFlight=>ReadLeaf(5);
    bool CanLift=>progress.liftLesson || HaveFlight;
    bool InStory=>page==Page.Inquiry || page==Page.Codex || page==Page.Book || page==Page.Talk;
    int LeafCount
    {
        get{int n=0;for(int i=0;i<10;i++)if(ReadLeaf(i))n++;return n;}
    }
    int NextLeaf
    {
        get{for(int i=0;i<10;i++)if(!ReadLeaf(i))return i;return 9;}
    }
    // Bells cast in Sayo's shop can take a pulse through the plinth in place of a tongue.
    static readonly Vector3 PilotBell=V(-494.1f,-30.96f,256.05f);
    bool NeedBell=>progress.divingLesson && progress.currentGate==3 && !TraceDone(5) && !ReadLeaf(3);
    string BellLead=>Words.Pair("Inside the last ring, turn west. Tap the workshop bell’s foundation with E.","游到最后一环，向西转。按 E 轻触工坊的钟座。");
    void TestPilotBell()
    {
        Observe(5,"The repair bell hangs above a stone post. No clapper.","修理间的钟立在石柱上，里面没有钟锤。");
        ShowInstrument(5,Words.Pair("Pearl workshop    /    Empty bell","珍珠工坊    /    无锤钟"),
            Words.Pair("The bronze is still. The loose beads on the post jump each time the nursery pump beats. Send the same pulse along the post?","铜钟一动不动。育儿室的水泵每振一下，石柱上的珠串就跳一下。试试沿石柱送出同样的脉冲？"),
            _=>{
                progress.tested|=1<<5;
                LogEvent("bell.post",5,0,"The pulse ran up the plinth. A bell without a tongue rang out. I should show Iru the casting mark.","脉冲沿石柱上行，无锤的钟响了。把铸印拿给伊露看看。");
                Save();Chime();
                ShowInstrument(5,Words.Pair("A bell without a tongue","无锤自鸣"),
                    Words.Pair("First the foot of the post, then the rim. The vibration shook silt from a sprig of cherry blossom stamped on the bronze. Show Iru.","先是柱脚，接着是钟沿。淤泥震落，铜上露出一枝樱花铸印。拿给伊露看看。"),null);
            },Words.Pair("Tap the stone base","轻叩石座"));
    }
    Vector3 Objective(int id)
    {
        if(id==9 && LeafCount==10)return HomeTarget;
        if(id==5 && !CanLift && progress.jianSent)return WindStone;
        if(id==8 && !ReadLeaf(8) && progress.expedition && progress.iceEvidence!=3)return (progress.iceEvidence&1)==0?Tracks:IceSeam;
        if(id==3 && NeedBell)return PilotBell;
        if(id==3 && ReadLeaf(3))return BayIsland.Mill;
        if(!ReadLeaf(id))
        {
            if(id==2 && progress.rootRequest)
                for(int i=0;i<3;i++)if((progress.blooms&(1<<i))==0)return Roots[i];
            if(id==3 && progress.divingLesson && progress.currentGate<3)return Currents[progress.currentGate];
            if(id==5 && progress.liftLesson && progress.windGate<3)return Winds[progress.windGate];
            if(id==7 && progress.reserveRequested && !progress.backup)return Relics[1].p;
        }
        return Stations[id].at;
    }
    int RegionStop(int id)=>id==7 && progress.reserveRequested && !progress.backup?3:Stations[id].port;
    string Destination(int id)
    {
        if(id==9 && LeafCount==10)return HomeTitle;
        if(id==5 && !CanLift && progress.jianSent)return "The Wind Has No Direction";
        if(id==8 && !ReadLeaf(8) && progress.expedition && progress.iceEvidence!=3)return Words.Pair("West ice mirror","西冰镜");
        if(id==3 && NeedBell)return Words.Pair("Bell plinth","工坊钟座");
        if(id==3 && ReadLeaf(3))return "Counterflow Falls";
        if(!ReadLeaf(id))
        {
            if(id==2 && progress.rootRequest && progress.blooms!=7)return Words.Pair("Vent ribbons","风口丝带");
            if(id==3 && progress.divingLesson && progress.currentGate<3)return "Current "+(progress.currentGate+1);
            if(id==5 && progress.liftLesson && progress.windGate<3)return "Wind ring "+(progress.windGate+1);
            if(id==7 && progress.reserveRequested && !progress.backup)return "Hanging Gardens";
        }
        return Stations[id].place;
    }
    string Lead(int id)
    {
        if(id==9 && LeafCount==10)return HomeClue;
        if(!ReadLeaf(0))return Words.Pair("Just north of Aurelia’s stone bridge, amber glints on the left of the road. Approach it and press E.","从奥蕾莉亚石桥往北走，路左有琥珀在闪光。靠近后按 E。");
        if(id==5 && !CanLift && progress.jianSent)return WindClue;
        if(id==8 && !ReadLeaf(8) && progress.expedition)return IceClue;
        if(ReadLeaf(id))return id==9?"Look for the last signal above the court.":"This stone is back in the binding.";

        return id switch {
            0=>"This stone is back in the binding.",
            1=>"Enter the largest pyramid from the south. By the three seals, press G to hear the order, then E.",
            2=>!progress.rootRequest?"Meet Tavi on the village path in Sporelight.":progress.blooms==7?Words.Pair("Take the three readings back to Tavi.","把三处记录带给塔维。"):Words.Pair("Release G beside each ribbon. Compare the direction of the air.","在每条丝带旁松开 G。对比气流方向。"),
            3=>!progress.divingLesson?Words.Pair("Swim inside Iru’s pilot house off the drowned avenue.","从沉没大道游进伊露的领航屋。"):progress.currentGate<3?"Swim through the three turquoise rings in order. Q dives, Space rises. Follow the depth marker.":NeedBell?BellLead:Words.Pair("Return to Iru inside the pilot house.","回领航屋找伊露。"),
            4=>"Read the stars on the three gates from south to north, then speak to Sayo at the shrine.",
            5=>(progress.leaves&31)!=31?"Restore both leaves of the first two chapters and learn the bells of Petalfall first.":!progress.liftLesson?"Meet Master Jian by the gate in the Court of Lanterns.":Words.Pair("Fly forward for five seconds, or follow the three teaching rings. Space rises, Q descends.","向前飞行五秒，或依次穿过三个教学光环。空格上升，Q 下降。"),
            6=>"Seek Kos in the central aisle of the Seven Wells bazaar. A true story is worth more than money here.",
            7=>progress.reserveRequested && !progress.backup?"At the top of the Hanging Gardens, cast G beside the tablets to restart the canal dynamo.":"Visit Dr Sen by the Neon Mile dynamo at night. Press N to change the hour.",
            8=>Words.Pair("Find Princess Vey at the throne in Winterglass. Bring testimony from Meridian and Seven Wells.","去霜镜王国的王座前找薇雅公主。带上子午港和七井城的证词。"),
            _=>"Restore the nine other leaves. Fly east from the cloud bell to the high observatory, 397 m above the sea."
        };
    }

    void Track(int id,bool visit)
    {
        if(!ReadLeaf(0))id=0;
        if(id==8 && (!ReadLeaf(6)||!ReadLeaf(7)))id=!ReadLeaf(6)?6:7;
        if(id==5 && (progress.leaves&31)!=31 || id==9 && LeafCount<9)id=NextLeaf;
        if(visit)
        {
            if(id==0 || id==9 && LeafCount==10)Visit(16);
            else Visit(RegionStop(id));
        }
        pin=-1;tracked=id;Show(Page.Explore);
        Notice(Destination(id)+"    /    J   Read the clue");
    }
    void OpenBook(int id)
    {
        if(!ReadLeaf(0)){Notice(Words.Pair("The clasp is empty. Look for the glow by the bridge.","书扣里还没有石片。找找桥头的微光。"));return;}
        if(!ReadLeaf(id))id=FirstDisplayed();
        margin=false;
        reading=Clamp(id,0,9);
        flick=Time.unscaledTime;
        Show(Page.Book);
    }
    void Journal()
    {
        if(tracked==3 && ReadLeaf(3)){OpenBook(3);margin=true;return;}
        OpenBook(tracked>=0 && ReadLeaf(tracked)?tracked:LastLeaf());
    }
    void ReadStoryKeys(Keyboard k)
    {
        if(k.escapeKey.wasPressedThisFrame || k.jKey.wasPressedThisFrame){Show(Page.Explore);return;}
        if(page==Page.Book)
        {
            if(k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame)TurnStone(-1);
            if(k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame)TurnStone(1);
            if(k.enterKey.wasPressedThisFrame && margin)Track(3,false);
            else if(k.enterKey.wasPressedThisFrame && Charting)FollowLead();
            else if(k.enterKey.wasPressedThisFrame && LeafCount<10)Track(NextLeaf,false);
        }
        else
        {
            if(GatePuzzle && k.gKey.wasPressedThisFrame)HearGate();
            else if(k.digit1Key.wasPressedThisFrame || k.eKey.wasPressedThisFrame && Options().Length==1 && encounter!=7 && encounter!=9)Answer(0);
            else if(k.digit2Key.wasPressedThisFrame)Answer(1);
            else if(k.digit3Key.wasPressedThisFrame)Answer(2);
        }
    }
    int AtStation()
    {
        for(int i=0;i<Stations.Length;i++)
        {
            if(i>0 && !ReadLeaf(0))break;
            if(i==0 && ReadLeaf(0))continue;
            if((Here-Stations[i].at).sqrMagnitude<(i==0?12:22))return i;
        }
        return -1;
    }
    string StoryPrompt(bool use)
    {
        if(NeedBell && (Here-PilotBell).sqrMagnitude<25)
        {
            if(use)TestPilotBell();
            return Words.Pair("E    Inspect the bell post","E    查看钟座");
        }
        string investigation=InquiryPrompt(use);
        if(investigation.Length>0)return investigation;
        if(NearMill && !progress.frost && ReadLeaf(0))
        {
            if(use)Pulse();
            return "G   Listen to the return wheel";
        }
        if(!ReadLeaf(2) && progress.rootRequest)
            for(int i=0;i<3;i++)
                if((progress.blooms&1<<i)==0 && (Here-Roots[i]).sqrMagnitude<20)
                {
                    if(use)Pulse();
                    return "G   Wake the root flower";
                }
        int id=AtStation();
        if(id<0)return "";
        if(use)
        {
            if(id==1)LogEvent("speaker.1",1,1,"I knelt by the three seals.","我在三枚石印前蹲下。");
            else if(id>0)LogEvent("speaker."+id,Stations[id].port,1,"I spoke with "+Stations[id].speaker+".","我见到了"+Words.Zh(Stations[id].speaker)+"。");
            encounter=id; sequence=0; showGateHint=false; response="";
            Show(Page.Talk);
        }
        return id==0?"E   Inspect the fallen amber":"E   "+Stations[id].speaker;
    }
    void Restore(int id)
    {
        if(ReadLeaf(id))return;
        progress.leaves|=1<<id;
        if(id==0)LogEvent("asleep",16,0,"Asha’s clasp vibrated. Two quick taps and a long one. A loose plate on the bridge rattled back. I should touch it.","阿莎的书扣振了两短一长。桥上松动的铜片也响了。去摸摸看。");
        tracked=NextLeaf;
        pin=-1;
        progress.spirit=100;progress.surge=300;progress.surgeStone=id;
        LogEvent("leaf."+id,Stations[id].port,6,"I joined “"+Titles[id]+"” to the binding.","我拼回了《"+Words.Zh(Titles[id])+"》。");
        LearnStone(id);
        if(id!=0 && id!=9)ResolveStop(Stations[id].port);
        if(id%2==1 && (progress.leaves&(3<<(id-1)))==(3<<(id-1)))Credit("chapter."+id,5000);
        if(id%2==0 && ReadLeaf(id+1))Credit("chapter."+(id+1),5000);
        if(Charting){tracked=-1;pin=OpenStop;routePin=true;}
        Chime();Save();
        BeginPickup(id);

    }

    void Pulse()
    {
        if(!ReadLeaf(0)){Track(0,false);return;}
        if(SurfaceSpell){BorrowHeat();return;}
        if(At(FirstEcho,2.65f)){BridgeMemory();return;}
        if(!SpendSpirit(6))return;
        if((Here-IceSeam).sqrMagnitude<24 && !ReadLeaf(8)){IceTrace(2);return;}
        pulseAt=time;pulseOrigin=Here;
        Chime();
        if(!ReadLeaf(1) && (Here-Stations[1].at).sqrMagnitude<28*28)
        {
            progress.translated=true;LogEvent("tomb",1,0,"The lock sang reed, tide, star.","石锁唱出芦苇、潮汐和星。");Save();
            Notice("The stones sing in order    /    Reed     Tide     Star");return;
        }
        if(progress.rootRequest && !ReadLeaf(2))
        {
            for(int i=0;i<3;i++)
                if((progress.blooms&(1<<i))==0 && (Here-Roots[i]).sqrMagnitude<5*5)
                {
                    progress.blooms|=1<<i;
                    LogEvent("vent."+i,11,0,FlowerLog(i),Words.Zh(FlowerLog(i)));
                    tracked=2;Save();
                    Notice(FlowerLog(i));
                    return;
                }
        }
        if(!progress.backup && (Here-Relics[1].p).sqrMagnitude<81)
        {
            progress.backup=true;
            if(!ReadLeaf(7))tracked=7;
            Save();Notice("Water turns the old dynamo    /    Meridian has reserve power");return;
        }
        if((Here-Relics[13].p).sqrMagnitude<81)
        {
            progress.listened=true; Save();Notice("A second voice says your mother's name. Vey knows it.");return;
        }
        if(BorrowHeat())return;
        if(tracked<0 && Charting){FollowLead();Notice(AimText());return;}
        if(tracked<0 && LeafCount<10){tracked=NextLeaf;pin=-1;}
        Notice(tracked>=0?"Echo    /    "+Destination(tracked):"Echo    /    The air is full of voices");
    }

    void Answer(int pick)
    {
        int i=encounter;
        if(i<0 || i>=10 || pick<0 || pick>=Options().Length)return;
        if(ReadLeaf(i)){if(i==5 && pick==1) {Show(Page.Explore);BeginFilm(LessonCut);} else OpenBook(i);return;}
        response="";
        if(Investigate(i,pick))return;
        switch(i)
        {
            case 0: Restore(0);break;
            case 1:
            case 4:
                if(i==4 && !showGateHint)HearGate();
                if(i==1 && !progress.translated){Show(Page.Explore);Notice("Press G to translate the cartouche");return;}
                if(pick+1!=RequiredMark)
                {
                    response=i==1?"That seal stays dark. Try the same position again. The clasp reads Reed, Tide, Star.":
                        "Try that gate again. Choose the number of stars that matches the bell strikes.";
                    if(i==4)HearGate();
                }
                else if(++sequence==3)Restore(i);
                else if(i==4)HearGate();
                else response=sequence==1?"Reed is lit. Choose the second seal in the inscription.":"Reed and Tide are lit. Choose the last seal.";
                break;
            case 2:
                if(progress.blooms==7)Restore(2);
                else {progress.rootRequest=true;LogEvent("tavi",11,2,"I promised to trace the stale air.","我答应去找空气不流通的原因。");Save();Track(2,false);}
                break;
            case 3:
                if(NeedBell){Track(3,false);Notice(BellLead);}
                else if(progress.currentGate==3)Restore(3);
                else {progress.divingLesson=true;LogEvent("iru",5,2,"Iru offered to teach me the currents.","伊露答应教我辨认洋流。");Save();Track(3,false);}
                break;
            case 5:
                if((progress.leaves&31)!=31){Track(NextLeaf,false);return;}
                // Returning pupils resume at their own ring, including pre-0.6 saves.
                Track(5,false);
                break;
            case 6:
                if(pick==0 && !ReadLeaf(2)){response="I can hear a lie, little one. Go and ask the keeper of Sporelight.";return;}
                if(pick==1 && progress.coins<18){response="Eighteen coins, or bring me Tavi's account of the roots.";return;}
                if(pick==1)progress.coins-=18;
                progress.bargains=pick+1;
                LogEvent("receipt",12,0,pick==0?"Kos wrote his daughter’s name over the price. A second tap came from under his counter.":"The coin landed once. Something under Kos’s counter tapped back.",pick==0?"科斯把价钱涂成了女儿的名字。柜台下又响了一声。":"钱只落了一次，柜台下面却敲了一下。");
                Restore(6);break;
            case 7:
                if(Day>=6 && Day<19){Show(Page.Explore);Notice("Press N for the night shift");return;}
                if(!progress.backup && pick==0){progress.reserveRequested=true;Save();Track(7,false);return;}
                LogEvent("relay",7,0,"Sen isolated the coil. The second trace still reads L · Lionwind.","沈博士断开了线圈。第二道轨迹仍显示 L · 狮风堡。");
                progress.gridCut=!progress.backup;
                LogEvent("ward",7,2,progress.gridCut?"Seven minutes on hand pumps. Sen and I signed the interruption log.":"The reserve carried the load. Every ward kept its light.",progress.gridCut?"手泵工作七分钟。我和沈博士一起在停电记录上签名。":"备用轮接过负荷。每个病房的灯都没熄。");
                bay.powerCut=progress.gridCut;
                Restore(7);break;
            case 8:
                if(!ReadLeaf(6)||!ReadLeaf(7)){Track(!ReadLeaf(6)?6:7,false);return;}
                break;
            case 9:
                if(LeafCount<9){Track(NextLeaf,false);return;}
                progress.ending=pick+1;finaleAt=time;
                Restore(9);break;
        }
    }

    void CheckPassages()
    {
        if(Inside || ride!=null || page!=Page.Explore)return;
        if(swimming && progress.divingLesson && progress.currentGate<3 &&
            (Here-Currents[progress.currentGate]).sqrMagnitude<4.3f*4.3f)
        {
            progress.currentGate++;tracked=3;Chime();Save();
            Notice(progress.currentGate==3?BellLead:$"Current   {progress.currentGate} of 3");
        }
        if(flying && progress.liftLesson && !HaveFlight && !glideLock && LiveInput && velocity.sqrMagnitude>9)
        {
            lessonCruise+=Time.deltaTime;
            if(lessonCruise>=5){Restore(5);return;}
        }
        if(flying && progress.liftLesson && !HaveFlight && progress.windGate<3 &&
            (Here-Winds[progress.windGate]).sqrMagnitude<5.3f*5.3f)
        {
            progress.windGate++;tracked=5;Chime();Save();
            if(progress.windGate==3)Restore(5);
            else Notice(progress.windGate==1?"Lift mastered    /    Glide with W":"Glide mastered    /    Rise to the last ring");
        }
    }
}
