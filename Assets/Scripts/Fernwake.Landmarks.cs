using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    float raised,waterway,dialTurn,littleChest,greatChest,starBoat,panMiss,sunMiss,organAge=99;
    bool passenger,liftRunning,toTop;
    float liftAge,liftPos,homeSong=99,drawer;
    bool BothMelodies=>progress.barrelMemory && progress.organMemory;
    Vector3 boardingPoint;
    const float HoistSeconds=6.8f;
    bool NearTower=>Abs(Here.x-14)<5.02f && Here.z> -311 && Here.z< -299 &&
        Here.y>3.98f && Here.y<26.6f;
    bool Gold(int i)=>progress.paid.Contains(i==0?"boatwright.tools":"boatwright.gold");
    static float On(bool yes)=>yes?1:0;
    void RestoreLandmarks()
    {
        raised=On(progress.balanced);waterway=On(progress.riverLit);
        dialTurn=On(progress.treasuryOpen);starBoat=On(progress.nightBoat);
        littleChest=On(Gold(0));greatChest=On(Gold(1));panMiss=sunMiss=0;
        liftRunning=passenger=false;
        liftPos=On(progress.liftUp);
        drawer=On(BothMelodies);
        bay.ChoirDrawer(drawer);
        bay.ShowReadersSky(progress.librarySky);
        bay.CrownSluice(!progress.millClosed);
        bay.BelfryLift(liftPos,1);
        UpdateCrypt(0);
        bay.OpenSealDoor(ReadLeaf(1));
        Physics.SyncTransforms();
    }

    void UpdateCrypt(float dt)
    {
        raised=MoveTowards(raised,On(progress.balanced),dt*.52f);
        waterway=MoveTowards(waterway,On(progress.riverLit),dt*.22f);
        dialTurn=MoveTowards(dialTurn,On(progress.treasuryOpen),dt*.51f);
        starBoat=MoveTowards(starBoat,On(progress.nightBoat),dt*.38f);
        littleChest=MoveTowards(littleChest,On(Gold(0)),dt*1.53f);
        greatChest=MoveTowards(greatChest,On(Gold(1)),dt*1.53f);
        panMiss=MoveTowards(panMiss,0,dt*.69f);
        float level=progress.balanced?1-SmoothStep(0,1,raised*4):1+panMiss;
        sunMiss=MoveTowards(sunMiss,0,dt*.85f);
        bay.NightRiverPose(SmoothStep(0,1,raised),waterway,SmoothStep(0,1,dialTurn),
            littleChest,greatChest,starBoat,time,level,(sunMiss>0?90:18)*Sin(PI*Abs(sunMiss)));
    }

    void LandmarkTick(float dt)
    {
        if(BayIsland.DryVault(Here))UpdateCrypt(dt);
        if(organAge<4)
        {
            organAge+=dt;
            float Note(float at,float length)=>Ease(at,at+.09f,organAge)*(1-Ease(at+length,at+length+.19f,organAge));
            bay.FirstLightSong(Max(Note(0,.16f),Note(.43f,.16f),Note(.88f,1.73f)));
        }
        if(homeSong<4){homeSong+=dt;bay.MusicBarrel(Min(homeSong,4));}
        if(BothMelodies && drawer<1 && homeSong>1 && organAge>1)
        {
            drawer=MoveTowards(drawer,1,dt*.85f);
            bay.ChoirDrawer(SmoothStep(0,1,drawer));
        }
        if(!liftRunning)return;
        liftAge+=dt;
        float f=SmoothStep(0,1,InverseLerp(.69f,HoistSeconds-.65f,liftAge));
        liftPos=toTop?f:1-f;
        float open=1-Ease(0,.6f,liftAge)+Ease(HoistSeconds-.6f,HoistSeconds,liftAge);
        bay.BelfryLift(liftPos,open);
        if(passenger)
        {
            // Follow the actual hoist throughout the trip. Lateral alignment
            // only happens inside the cage, as the concertina doors close.
            var cabin=BayIsland.BelfryBase+Vector3.up*(.04f+liftPos*BayIsland.BelfryRise);
            body.transform.position=Vector3.Lerp(boardingPoint,cabin,Ease(0,.61f,liftAge));
        }
        if(liftAge<HoistSeconds)return;
        liftRunning=false;
        progress.liftUp=toTop;
        Physics.SyncTransforms();
        if(passenger)
        {
            passenger=false;body.enabled=true;
            body.Move(Vector3.down*.12f);
            vertical=fallDistance=0;
            if(toTop)LogEvent("clock.landing",16,0,"The old lift still works. A brass music roll is tucked into the south gallery.",
                "古钟楼的升降梯还能用。顶层南廊藏着一卷黄铜乐谱。");
            Notice(toTop?Pair("Bell gallery   ·   Exit towards the square","钟阁   ·   朝广场方向出梯"):
                Pair("Ground floor   ·   The square","一层   ·   广场"));
        }
        Chime();Save();
    }

    void RideCage(bool upper,bool board)
    {
        toTop=upper;passenger=board;liftRunning=true;liftAge=0;
        if(passenger)
        {
            boardingPoint=Here;body.enabled=false;velocity=Vector3.zero;
            fallDistance=vertical=0;
        }
        soundscape?.Hoist();
        Notice(board?Pair("The gates are closing. Watch the counterweight.","栅门正在合拢。看，配重在往反方向走。"):
            Pair("The lift is on its way.","升降梯正在赶来。"));
    }

    string Landmark(bool use)
    {
        if(ride!=null || flying || swimming || seated || Inside || sailing || building)return null;
        string Offer(string en,string zh,Action action)
        {
            if(use)action();
            return Pair("E    "+en,"E    "+zh);
        }
        if(At(BayIsland.Stacks(0,0,13.8f),2.63f))return Offer("Read the lending ledger","翻看旧借阅簿",LibraryLedger);
        if(At(BayIsland.Stacks(0,4,14.39f),2.49f))return Offer("Turn the star wheel","转动星盘",LibrarySky);
        if(At(BayIsland.Stacks(-4.86f,4,2.4f),2.13f))return Offer("Browse the returns","翻阅归还的书",LibraryReturns);
        if(At(V(3.38f,14.14f,-265),2.39f))
            return progress.millClosed?Offer("Raise the model gate","升起模型水闸",TurnSluice):Offer("Lower the model gate","放下模型水闸",TurnSluice);
        if(At(V(-3.38f,14.14f,-261),2.35f))return Offer("Read the council minutes","翻阅议事录",MinutesOfCouncil);
        if(At(V(-3.58f,14.14f,-253.5f),2.31f))return Offer("Examine the charter","细看城镇宪章",TownCharter);
        if(NearTower)
        {
            bool upper=Here.y>20;
            var deck=BayIsland.BelfryBase+Vector3.up*(upper?BayIsland.BelfryRise:0);
            var d=Here-deck;
            if(liftRunning && (passenger || Abs(d.x)<2 && Abs(d.z)<2.5f && Abs(d.y)<1))
                return toTop?Pair("Lift ascending","升降梯上行中"):Pair("Lift descending","升降梯下行中");
            if(Abs(d.y)<.45f && Abs(d.x)<.85f && d.z>-.91f && d.z<.94f && upper==progress.liftUp)
                return upper?Offer("Ride to the square","乘升降梯去广场",()=>RideCage(false,true)):
                    Offer("Ride up to the bell gallery","乘升降梯上钟阁",()=>RideCage(true,true));
            if(At(deck+BayIsland.BelfryCall,1.15f))
            {
                if(upper!=progress.liftUp)return Offer("Call the lift","拉铃呼叫升降梯",()=>RideCage(upper,false));
                return Pair("Step through the brass gates and press E","走进黄铜栅门，按 E 乘梯");
            }
            if(upper && At(deck+V(0,0,-4.85f),1.94f))
                return Offer("Wind the old music roll","转动黄铜乐谱",MusicRoll);
        }
        if(At(V(-14,4.14f,-297.55f),1.94f))
            return Offer("Play Asha’s refrain","弹奏阿莎的短歌",PlayRefrain);
        if(At(V(-14,4.14f,-302.16f),1.89f))
            return drawer>.95f?Offer("Unfold the concert programme","展开旧节目单",ReadProgramme):
                Offer("Inspect the brass drawer","查看黄铜暗格",ReadMarks);
        if(!BayIsland.DryVault(Here))return null;
        if(At(V(620,-15,586.56f),2.32f) && (progress.finds&1)!=0)
            return Offer("Read the king’s collar","查看法老颈饰",RoyalClue);
        if(At(V(617.25f,-15,603.53f),2.74f))
            return Offer("Examine the scales","检查金衡",BalanceLock);
        if(At(V(620,-15,604.21f),2.65f) && !progress.balanced)
            return Offer("Inspect the false wall","查看有接缝的石墙",BalanceLock);
        if(At(V(591.8f,-26,646.89f),3.57f))
            return Offer("Read the painted boat","查看彩绘渡船",CallNames);
        if(At(V(597,-26,646.52f),2.23f))
            return Offer("Boatwright’s wages","打开船匠的工钱箱",()=>OpenCoffer(0));
        if(At(V(623,-26,645.86f),2.72f) || At(V(628,-26,644),2.3f) && !progress.treasuryOpen)
            return Offer("Turn the sun disk","转动日轮",SunDial);
        if(At(V(669,-37,643.88f),2.59f))
            return Offer("Open the royal treasury","打开王室金匣",()=>OpenCoffer(1));
        if(At(V(674.14f,-37,644),2.24f))
            return Offer("Lift the tiny sail","升起小金船的帆",LaunchStarBoat);
        return null;
    }

    void ReadMarks()
    {
        var a=progress.barrelMemory?Pair("The clockwork pin has dropped.","钟楼的锁销已经落下。"):
            Pair("An engraving of a pinned cylinder at the top of the clock tower.","一只嵌满铜钉的滚筒，旁边刻着钟楼的塔顶。");
        var b=progress.organMemory?Pair("The organ pin has dropped.","风琴的锁销已经落下。"):
            Pair("A row of pipes like the ones behind the altar. There’s room to walk round either side.","一排长短不一的音管，和祭台后面的一模一样。从两侧都能绕过去。");
        Ask(Pair("A lock with two pins","暗格上的双锁销"),a+"  "+b,null);
    }
    void ReadProgramme()
    {
        var en="At my first concert I lost my place. Mum wrote on the back, “You were looking for me in the crowd. I was behind the organ, pumping the bellows. Every note you played, we played together.”";
        var zh="第一次上台，我弹到一半就忘了谱。节目单背面是妈妈的字。「我知道你一直在台下找我。那天给风琴踩风箱的人就是我呀。你弹的每一个音，都是我们俩一起奏的。」";
        LogEvent("chapel.letter",16,0,en,zh);Save();
        Ask(Pair("In Mum’s handwriting","妈妈的笔迹"),Pair(en,zh),null);
    }
    void MusicRoll()
    {
        if(homeSong<3)return;
        bool first=!progress.barrelMemory;
        progress.barrelMemory=true;
        homeSong=0;soundscape?.Air(false);
        LogEvent("clock.air",16,0,"Two short notes, one held. Mum’s tune is on a music roll above town. The last bar shows the rose window of First Light.",
            "两短一长，是妈妈的曲子。钟楼的黄铜乐谱末尾刻着初光礼拜堂的玫瑰窗。");
        Save();
        Notice(BothMelodies && first?Pair("The second pin fell. Check the drawer at the chapel altar.","第二根锁销落下了。去礼拜堂看看祭台上的暗格。"):
            Pair("♪   ♪   ━     Mum’s tune. A rose window marks the last bar.","♪   ♪   ━     妈妈的曲子。最后一小节刻着玫瑰窗。"));
    }
    void PlayRefrain()
    {
        if(organAge<3)return;
        organAge=0;soundscape?.Air(true);
        bool first=!progress.organMemory;
        progress.organMemory=true;
        LogEvent("chapel.air",16,0,"Two short notes, then one long. The organ lit the rose window in time with Mum’s goodnight.",
            "两短一长。管风琴唱起妈妈的晚安曲，玫瑰窗跟着旋律亮了起来。");
        Save();Notice(BothMelodies && first?
            Pair("♪   ♪   ━    A drawer slid out on the front of the altar.","♪   ♪   ━    尾音未落，祭台正面弹出一个小抽屉。"):
            Pair("♪   ♪   ━     The glass answers. Two brass pins glint on the altar.","♪   ♪   ━     花窗亮了。祭台上有两枚黄铜锁销。"));
    }
    void RoyalClue()
    {
        Ask(Pair("The collar of the Sun King","太阳王的金颈饰"),
            Pair("Beneath the gold I can read five names. None is the king’s. The last line reads, “Pay my boatwrights. Level the scales at the far end of my tomb.”",
                 "金饰下刻了五个人的名字，没有一个是法老。末行写着：“付清船匠的工钱。墓室尽头有座金衡，须让两盘齐平。”"),null);
    }
    void BalanceLock()
    {
        var who=Pair("The boatwrights’ scales","船匠的金衡");
        if(progress.balanced)
        {
            Ask(who,Pair("The pans are level. Beyond the raised wall the stair leads down to the river of the dead.",
                "两盘相平。石墙后面露出一段台阶，通往亡灵的河岸。"),null);return;
        }
        Ask(who,Pair("Three identical weights on the left. One on the right. The beam is tied to the wall. How many weights will you add to the right to bring the pans level?",
            "左盘有三枚金珠，右盘只有一枚，每枚一样重。横梁的链子连着石墙。要让金衡平稳，右盘还该放几枚？"),
            count=>{
                if(count!=1)
                {
                    panMiss=count==0?.42f:-1.77f;
                    Notice(count==0?Pair("The left pan is still heavier. Try one more.","左盘还是重些。再多放一枚试试。"):
                        Pair("The right pan sank too far. Count the weight already there.","右盘沉下去了。别忘了原来那一枚。"));return;
                }
                progress.balanced=true;panMiss=0;
                LogEvent("river.balance",1,0,"Equal weight raised a wall behind the king. Beyond it, a second stair descends to a sundial.",
                    "三枚对三枚。法老身后的石墙升起，暗道通往地下的日轮。");
                Save();soundscape?.SlideRock();Notice(Pair("Stone slides up. Follow the steps behind the tomb.","石墙升起。沿墓后石阶往下走。"));
            },Pair("Add one","放一枚"),Pair("Add two","放两枚"),Pair("Add three","放三枚"));
    }

    void CallNames()
    {
        var who=Pair("The five boatwrights","五位船匠");
        if(progress.riverLit)
        {
            Ask(who,Pair("The prow carries the red sun west. Follow the gold inlay back to the dial and set it to sunset.",
                "船首托着红日朝西。沿金线回到日轮，将它转向日落的方向。"),null);return;
        }
        Ask(who,Pair("The wall calls them servants. Beneath the hull I find five signatures. Neri, Baku, Tia, Seneb, Iset. “At sunset we take the king west. No one is left behind.”",
            "墙上只写着“仆役”，船底却还留着五个名字。内里、巴库、蒂娅、塞内布、伊赛特。“日落时，我们送王西行。一个人也不能落下。”"),answer=>{
                if(answer!=0)return;
                progress.riverLit=true;soundscape?.Air(false);
                LogEvent("river.crew",1,0,"The five spirits boarded together. The red sun at the prow points west. I can set the dial in the middle hall now.",
                    "我念出名字，五位亡灵一同登船。船头的红日指向西方。现在可以回中央厅转动日轮了。");
                Save();Notice(Pair("Five names. Five lights. The boat turns west at sunset.","五个名字，五点灯火。渡船向着落日西行。"));
            },Pair("Read their names aloud","念出五人的名字"),Pair("Leave quietly","悄悄离开"));
    }
    void SunDial()
    {
        var who=Pair("A sun beneath the sand","沙海下的太阳");
        if(progress.treasuryOpen){Ask(who,Pair("The eastern stair leads to the treasury.","沿东侧石阶往下就是金库。"),null);return;}
        if(!progress.riverLit)
        {
            Ask(who,Pair("Five unlit sockets surround the dial. The five blue lights beyond the west passage look just the right size. Look under their boat.",
                "日轮边有五盏熄灭的灯。西廊尽头正好有五点青光。去看看那里的船底。"),null);return;
        }
        Ask(who,Pair("The five lights have returned. A red disk slides along the rim. Where did the painters put the sun when the boat left?",
            "五盏灯都亮了。镶着红玉的日轮又能转动了。船出发时，船匠把太阳画在了哪一边？"),answer=>{
                if(answer!=2){sunMiss=answer==0?1:-1;Notice(Pair("The gate stays shut. The boat leaves at sunset.","石门纹丝不动。船匠说他们日落时才动身。"));return;}
                sunMiss=0;progress.treasuryOpen=true;
                LogEvent("river.west",1,0,"Setting the sun in the west opened the eastern gate. Below, I saw gold and a little boat.",
                    "日轮转向西方，东门开启。更深处有金光，还有一艘小船。");
                soundscape?.SlideRock();Save();Notice(Pair("The eastern gate rises. Take the lower stair.","东门升起。沿石阶去下一层。"));
            },Pair("East · sunrise","东 · 日出"),Pair("High noon","正午"),Pair("West · sunset","西 · 日落"));
    }
    void OpenCoffer(int i)
    {
        if(i==0 && !progress.riverLit)
        {Notice(Pair("Five unlit lamps. Read the boatwrights’ names at the boat.","五盏灯还没亮。去船边念出船匠的名字。"));return;}
        if(i==1 && !progress.treasuryOpen)return;
        if(!Credit(i==0?"boatwright.tools":"boatwright.gold",i==0?900:3600))
        {Notice(Pair("Only the gold lining remains.","只剩下贴金的衬板。"));return;}
        var en=i==0?"The boatwrights left me 900 coins for the crossing.":"I opened the king’s strongbox. 3,600 coins and a tiny sailboat on the far wall.";
        var zh=i==0?"船匠留下了900枚金币，答谢我送他们渡河。":"王室金匣里有3600枚金币。最里面的墙边还有艘小金船。";
        LogEvent(i==0?"river.wages":"river.gold",1,4,en,zh);Save();Chime();Notice(Pair(en,zh));
    }
    void LaunchStarBoat()
    {
        if(!progress.treasuryOpen)return;
        if(!progress.nightBoat)
        {
            progress.nightBoat=true;soundscape?.Air(true);
            LogEvent("river.skiff",1,0,"The tiny ship sailed without water. Under the sail someone scratched a little orange. Tangerine!",
                "小金船在没有水的地方启航。帆下还刻了一只小橘子。是橘子号！");Save();
        }
        Notice(Pair("A little orange under the sail. I know that boat!","帆下有一只小橘子。是橘子号！"));
    }
}

sealed partial class BayAudio
{
    AudioClip pipes,barrel,grinding,hoist;
    public void Air(bool organ)
    {
        if(muted)return;
        if(!(organ?pipes:barrel))
        {
            var dry=Mono(3.96f);
            for(int j=0;j<3;j++)
            {
                float start=j==2?.88f:j*.43f;
                float hz=j==0?392:j==1?493.88f:587.33f;
                float life=j==2?1.12f:.174f;
                if(organ)
                {
                    Mode(dry,start,hz*.5f,.33f,life,.062f);
                    Mode(dry,start,hz*.501f,.25f,life,.086f);
                    Mode(dry,start,hz,.19f,life,.047f);
                    Mode(dry,start,hz*1.5f,.093f,life,.059f);
                    Mode(dry,start+.11f,hz*.25f,.18f,life,.12f);
                }
                else
                {
                    Mode(dry,start,hz,.43f,life);
                    Mode(dry,start,hz*2.014f,.127f,.16f);
                    Mode(dry,start,hz*4.15f,.062f,.052f);
                }
            }
            if(organ)pipes=Space("First Light • three notes",dry);
            else barrel=Space("Fine Time • the pinned cylinder",dry);
        }
        effects.PlayOneShot(organ?pipes:barrel,.33f);
    }
    public void SlideRock()
    {
        if(muted)return;
        if(!grinding)
        {
            var dry=Mono(2.65f);
            for(int j=0;j<22;j++)
            {
                Mode(dry,j*.08f,48+j%3*7,.15f,.093f,.042f);
                Mode(dry,j*.08f,127+j%4,.051f,.103f);
            }
            Mode(dry,1.87f,57,.61f,.33f);
            grinding=Space("Basalt on granite",dry);
        }
        effects.PlayOneShot(grinding,.39f);
    }
    public void Hoist()
    {
        if(muted)return;
        if(!hoist)
        {
            var dry=Mono(6.85f);
            for(int j=0;j<31;j++)
            {
                float t=.51f+j*.182f;
                Mode(dry,t,86,.14f,.125f,.048f);
                Mode(dry,t,741+j%3*183,.064f,.061f);
                Mode(dry,t,264,.072f,.091f);
            }
            hoist=Space("Winding drum",dry);
        }
        effects.PlayOneShot(hoist,.32f);
    }
}
