using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;

// Each recovered leaf is permanent. The three lessons also save intermediate
// progress, so a traveller can leave a puzzle, explore and come back later.
public sealed partial class Fernwake
{
    static readonly (string place,string speaker,Vector3 at,int port)[] Stations={
        ("Fernwake Bay","A voice in amber",BayIsland.Ground(1.36f,-13.64f),0),
        ("Sun Kings’ tomb","The lock of three tides",V(623.7f,7,578),1),
        ("Sporelight","Tavi   ·   Keeper of the vents",V(455.1f,12,-849),11),
        ("Pearl Sanctuary","Iru   ·   Tide pilot",V(-490,-22,196),5),
        ("Petalfall","Sayo   ·   Bell founder",V(-431,9,-795),10),
        ("Court of Lanterns","Master Jian   ·   Weigher of clouds",V(939,215,-1156),8),
        ("Seven Wells","Kos   ·   Dealer in lost things",V(1253,9,109),12),
        ("Neon Mile","Dr Sen   ·   Night engineer",V(-970,5.12f,-526),7),
        ("Winterglass","Vey   ·   Warden of the ice",V(624,32,1287),2),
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
        showGateHint=true;
        soundscape?.GateCall(RequiredMark);
    }
    string response="";
    float pulseAt=-100, flick, finaleAt=-100;
    bool ReadLeaf(int id)=>(progress.leaves&(1<<id))!=0;
    bool HaveFlight=>ReadLeaf(5);
    bool CanLift=>progress.liftLesson || HaveFlight;
    bool InStory=>page==Page.Codex || page==Page.Book || page==Page.Talk;
    int LeafCount
    {
        get{int n=0;for(int i=0;i<10;i++)if(ReadLeaf(i))n++;return n;}
    }
    int NextLeaf
    {
        get{for(int i=0;i<10;i++)if(!ReadLeaf(i))return i;return 9;}
    }
    Vector3 Objective(int id)
    {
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
        if(id==3 && ReadLeaf(3))return "Counterflow Falls";
        if(!ReadLeaf(id))
        {
            if(id==2 && progress.rootRequest && progress.blooms!=7)return "Root flowers";
            if(id==3 && progress.divingLesson && progress.currentGate<3)return "Current "+(progress.currentGate+1);
            if(id==5 && progress.liftLesson && progress.windGate<3)return "Wind ring "+(progress.windGate+1);
            if(id==7 && progress.reserveRequested && !progress.backup)return "Hanging Gardens";
        }
        return Stations[id].place;
    }
    string Lead(int id)
    {
        if(ReadLeaf(id))return id==9?"Look for the last signal above the court.":"This stone is back in the binding.";
        if(id!=0 && !ReadLeaf(0))return "The rain left a piece of amber at the Fernwake overlook. Hold it near your mother's clasp.";
        return id switch {
            0=>"Something fell at the overlook. Approach the gold stone on the path and press E.",
            1=>"Enter the largest pyramid from the south. By the three seals, press G to hear the order, then E.",
            2=>!progress.rootRequest?"Meet Tavi on the village path in Sporelight.":progress.blooms==7?"The three vents are open. Return to Tavi.":"Stand near each of the three dim flowers on the path and press G. Follow the bearing.",
            3=>!progress.divingLesson?"Find the masked tide pilot above the sunken avenue.":progress.currentGate<3?"Swim through the three turquoise rings in order. Q dives, Space rises. Follow the depth marker.":"Return to Iru by the first arch.",
            4=>"Read the stars on the three gates from south to north, then speak to Sayo at the shrine.",
            5=>(progress.leaves&31)!=31?"Restore both leaves of the first two chapters and learn the bells of Petalfall first.":!progress.liftLesson?"Meet Master Jian by the gate in the Court of Lanterns.":"Press T to lift off at the cloud bridge. Use Space and Q to fly through all three rings in order.",
            6=>"Seek Kos in the central aisle of the Seven Wells bazaar. A true story is worth more than money here.",
            7=>progress.reserveRequested && !progress.backup?"At the top of the Hanging Gardens, cast G beside the tablets to restart the canal dynamo.":"Visit Dr Sen by the Neon Mile dynamo at night. Press N to change the hour.",
            8=>"Find Warden Vey at the ice throne. She will need proof of what happened in Meridian and Seven Wells.",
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
            if(id==0)Travel(0);
            else Visit(RegionStop(id));
        }
        pin=-1;tracked=id;Show(Page.Explore);
        Notice(Destination(id)+"    /    J   Read the clue");
    }
    void OpenBook(int id)
    {
        margin=false;
        reading=Clamp(id,0,9);
        flick=Time.unscaledTime;
        Show(Page.Book);
    }
    void Journal()
    {
        if(tracked==3 && ReadLeaf(3)){OpenBook(3);margin=true;return;}
        OpenBook(tracked>=0?tracked:NextLeaf);
    }
    void ReadStoryKeys(Keyboard k)
    {
        if(k.escapeKey.wasPressedThisFrame || k.jKey.wasPressedThisFrame){Show(Page.Explore);return;}
        if(page==Page.Book)
        {
            if(k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame)OpenBook((reading+9)%10);
            if(k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame)OpenBook((reading+1)%10);
            if(k.enterKey.wasPressedThisFrame && margin)Track(3,false);
            else if(k.enterKey.wasPressedThisFrame && LeafCount<10)Track(ReadLeaf(reading)?NextLeaf:reading,false);
        }
        else
        {
            if(GatePuzzle && k.gKey.wasPressedThisFrame)HearGate();
            else if(k.digit1Key.wasPressedThisFrame || k.eKey.wasPressedThisFrame)Answer(0);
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
            encounter=id; sequence=0; showGateHint=false; response="";
            Show(Page.Talk);
        }
        return id==0?"E   Inspect the fallen amber":"E   "+Stations[id].speaker;
    }
    void Restore(int id)
    {
        if(ReadLeaf(id))return;
        progress.leaves|=1<<id;
        tracked=progress.leaves==CompleteBook?-1:NextLeaf;
        pin=-1;
        Chime();Save();
        OpenBook(id);
        if(id==9)BeginFilm(3);
    }

    void Pulse()
    {
        if(!ReadLeaf(0)){Track(0,false);return;}
        pulseAt=time;pulseOrigin=Here;
        Chime();
        if(!ReadLeaf(1) && (Here-Stations[1].at).sqrMagnitude<28*28)
        {
            progress.translated=true;Save();
            Notice("The stones sing in order    /    Reed     Tide     Star");return;
        }
        if(progress.rootRequest && !ReadLeaf(2))
        {
            for(int i=0;i<3;i++)
                if((progress.blooms&(1<<i))==0 && (Here-Roots[i]).sqrMagnitude<5*5)
                {
                    progress.blooms|=1<<i;
                    tracked=2;Save();
                    Notice(progress.blooms==7?"The canopy answers    /    Return to Tavi":"A flower opens    /    Follow the next thread");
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
        if(tracked<0 && LeafCount<10){tracked=NextLeaf;pin=-1;}
        Notice(tracked>=0?"Echo    /    "+Destination(tracked):"Echo    /    The air is full of voices");
    }

    void Answer(int pick)
    {
        int i=encounter;
        if(i<0 || i>=10 || pick<0 || pick>=Options().Length)return;
        if(ReadLeaf(i)){OpenBook(i);return;}
        response="";
        switch(i)
        {
            case 0: Restore(0);break;
            case 1:
            case 4:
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
                else {progress.rootRequest=true;Save();Track(2,false);}
                break;
            case 3:
                if(progress.currentGate==3)Restore(3);
                else {progress.divingLesson=true;Save();Track(3,false);}
                break;
            case 5:
                if((progress.leaves&31)!=31){Track(NextLeaf,false);return;}
                bool first=!progress.liftLesson;
                progress.liftLesson=true;Save();Track(5,false);
                if(first)BeginFilm(2,true);
                break;
            case 6:
                if(pick==0 && !ReadLeaf(2)){response="I can hear a lie, little one. Go and ask the keeper of Sporelight.";return;}
                if(pick==1 && progress.coins<18){response="Eighteen coins, or bring me Tavi's account of the roots.";return;}
                if(pick==1)progress.coins-=18;
                progress.bargains=pick+1;
                Restore(6);break;
            case 7:
                if(Day>=6 && Day<19){Show(Page.Explore);Notice("Press N for the night shift");return;}
                if(!progress.backup && pick==0){progress.reserveRequested=true;Save();Track(7,false);return;}
                progress.gridCut=!progress.backup;
                bay.powerCut=progress.gridCut;
                Restore(7);break;
            case 8:
                if(!ReadLeaf(6)||!ReadLeaf(7)){Track(!ReadLeaf(6)?6:7,false);return;}
                if(!progress.listened && pick==0){response="The Board has forged that seal before. Show me the scratch on your clasp.";return;}
                Restore(8);break;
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
            Notice(progress.currentGate==3?"Three currents joined    /    Return to Iru":$"Current   {progress.currentGate} of 3");
        }
        if(flying && progress.liftLesson && progress.windGate<3 &&
            (Here-Winds[progress.windGate]).sqrMagnitude<5.3f*5.3f)
        {
            progress.windGate++;tracked=5;Chime();Save();
            if(progress.windGate==3)Restore(5);
            else Notice(progress.windGate==1?"Lift mastered    /    Glide with W":"Glide mastered    /    Rise to the last ring");
        }
    }
}
