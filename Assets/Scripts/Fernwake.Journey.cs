using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    // Stable port ids are never reordered. Display order belongs only to the route.
    static readonly (int port,string task,string taskZh,string result,string resultZh)[] Journey={
        (16,"A light fell by the bridge. Fit the clasp into the amber on the left.","桥头落下一道光。把书扣嵌入路左的琥珀。","My clasp answered a bell that never moved. The tide carries the same beat.","书扣应了一记无声的钟。潮水里也有同样的节拍。"),
        (0,"At the old overlook, compare the echo of the quay bell with the wave marks.","在旧观景台，对照码头钟的回声和潮痕。","The sound came up the canal before the ferry left. Follow the water uphill.","渡船还没开，声音已从河渠传来。沿水流往上找。"),
        (3,"Read the canal tablets high in the gardens. Which way did the pulse travel?","读花园高处的水渠石板。脉冲从哪边传来？","A canal runs both ways in the ledger. A water astronomer keeps the other half.","账上的水渠流向相反。水历官保管着另一半记录。"),
        (18,"Compare the water calendar south of the hall with Soraya’s account. Settle the water dispute.","查看厅南的水历，与索拉雅的说法对照。解决分水争议。","Reflected stars can tell time. In the desert, the same marks face the sun.","水里的星星也能报时。沙漠里，同样的符号朝向太阳。"),
        (1,"Enter the great pyramid from the south. Read the echo at the lock, then test its order.","从南面进入大金字塔。在石锁前读回声，试出次序。","Rain fell beneath dry stone. Mael’s trees remember it.","干燥的岩层下竟下过雨。梅尔的树记得这场雨。"),
        (17,"Listen to the severed harp south of Mael’s hall. Decide which orchard gets the graft.","听梅尔厅南的断弦树琴，决定在哪片果园接枝。","The graft carried a note through the wood. Could roots carry air too?","接枝传来一声琴音。树根也能传递空气吗？"),
        (11,"Help Tavi trace the village’s breath. Compare all three vents before making a diagnosis.","帮塔维追查村庄的呼吸。比较三个风口再判断。","The houses breathe together. The old bronze harbor has the same pulse.","一村的屋子一同呼吸。青铜港也有一样的脉动。"),
        (4,"Go north under the bronze guardian. Turn the orrery on the north shore.","穿过青铜守像下方，转动北岸的天球仪。","The wheel points below the harbor. I should follow the submerged street.","星轮指向港底。该沿水下长街找找。"),
        (5,"Dive to Iru and learn the order of the three singing currents.","潜水找伊露，辨认三股会唱歌的水流。","Iru heard bells underwater. Sayo casts bells without tongues.","海底也有钟声。小夜铸的钟却没有钟舌。"),
        (10,"Read the gates south to north. Match Sayo’s three bells.","从南到北观察鸟居，配出小夜的三声钟。","A bell can ring when a mountain shifts. The high stair holds its weight.","山动钟鸣。高阶承受着山的重量。"),
        (9,"Find the counterweight at the foot of the great stair. Balance the two hanging stones.","找天阶下的配重。让两块悬石平衡。","The heavier weight rose. Jian calls this changing the rule of falling.","重石反而升起。简师父称之为改写下落的法则。"),
        (8,"Take five leaves to Jian. Investigate the inverted falls and complete the lesson above the bridge.","带五页石书去见简师父。调查逆流瀑布，在桥上完成修行。","My feet left the earth. From here I can see a star in the caldera.","我离开了地面。从这里能看见火山里的星。"),
        (15,"Follow the mountain road to the caldera. Inspect the star core at its centre.","沿山路去火山口，查看中央的星核。","A merchant’s stamp survives the heat. Kos may know who sold it.","高温下还留着商印。科斯也许知道卖家。"),
        (12,"Bargain with Kos in the centre of the bazaar. Listen to what he values.","在集市中央和科斯谈价，听听他真正珍惜什么。","The trader used a copper stamp. Its antlers match the plains carving.","商人的铜印上有鹿角，和草原石刻一样。"),
        (14,"Examine the carved herd trails at the totem north of camp.","调查营地北侧图腾上刻的兽径。","Herds once followed a vanished river to the coast. Its bed is a storm drain now.","兽群曾沿消失的河迁往海岸。河床如今成了排水道。"),
        (6,"Compare the flood marks at the beach road tide gauge with the old river trail.","在海滨路水尺前，对照洪痕和古河道。","The drains still run inland. An engineer on Neon Mile knows what they power.","水仍往内陆流。霓虹大道的工程师知道它为谁供电。"),
        (7,"Find Dr Sen at the generator after dark. Decide how to power the hospital.","天黑后去发电机旁找沈博士，决定医院的电力来源。","A record of the blackout reached the keep before it happened.","停电之前，记录已送到了城堡。"),
        (13,"Test the sword by the keep. Listen for the windmill’s echo in the blade.","试试堡前的剑，听剑身里风车的回声。","A winter distress call is trapped in the steel. Vey knows the signal.","钢里藏着冬日的求救声。薇雅认得这个暗号。"),
        (2,"Help Vey test the expedition report against tracks and sound in the ice.","帮薇雅用脚印和冰下的声音查证考察报告。","Ice remembers voices. A scratched cylinder on the glacier kept the wind.","冰记住了人声。冰川上有只刻筒留住了风。"),
        (19,"At the camp, match the listening horn’s pattern to the flowers. Follow the sled trail west.","在营地让冰花呼应听音筒的纹路，沿雪橇道向西。","A bell was hidden under the wind. The tracks go downhill to the lake.","风里藏着钟音。雪橇印通向山下湖边。"),
        (20,"Enter the shore fissure. Align the old chart to the stars in the ice.","从岸边冰隙进入，让古星盘与冰中星影重合。","Twelve voices and a gap. The last sight line points above the Court.","十二声后留着空位。最后一道视线指向天宫上方。"),
    };
    static int NumberFor(int port)=>Array.FindIndex(Journey,s=>s.port==port)+1;
    static string PlaceLabel(int port)=>port>=0 && port<Ports.Length?Pair(NumberFor(port).ToString("00")+"  "+Ports[port].name,NumberFor(port).ToString("00")+"  "+Zh(Ports[port].name)):Pair("Neral","尼拉尔");
    static readonly int[] MarkPorts={1,3,4,5,2,8,8,13,14,12,10,11,15,-1};
    static readonly Vector3 BayGauge=V(-3.7f,0,-16), TideGauge=V(-1644.5f,5.15f,-87), Weights=V(285,12.2f,-1155);
    bool CanWeave=>ResolvedStop(17);
    bool CanRefract=>ResolvedStop(18);
    bool ResolvedStop(int port)=>(progress.resolved&(1<<port))!=0;
    bool Seen(int port)=>(progress.reached&(1<<port))!=0;
    int OpenStop
    {
        get{foreach(var beat in Journey)if(!ResolvedStop(beat.port))return beat.port;return -1;}
    }
    int LeafFor(int port)=>Array.FindIndex(Stations,s=>s.port==port);
    bool Charting=>Stage==0 && OpenStop!=-1;
    string AimText()
    {
        if(!Charting)return LeafCount==10?HomeClue:Lead(NextLeaf);
        var beat=Journey[NumberFor(OpenStop)-1];
        int id=LeafFor(beat.port);
        if(id>=0 && (id==8 && progress.expedition || id==5 && progress.jianSent || id==7 && progress.reserveRequested || id==2 && progress.rootRequest || id==3 && progress.divingLesson))return Lead(id);
        return Pair(beat.task,beat.taskZh);
    }
    Vector3 GoalPoint(int port)
    {
        int id=LeafFor(port);
        if(id>=0 && !ReadLeaf(id))return Objective(id);
        return port switch{
            0=>BayGaugeGround,6=>TideGauge,9=>Weights,19=>WinterVista.Horn,
            17 or 18=>Promise(port-17)==0?Instrument(port-17):Witness(port-17),
            3 or 4 or 13 or 14 or 15=>Relics[Array.IndexOf(MarkPorts,port)].p,
            _=>Ports[port].spot};
    }
    Vector3 BayGaugeGround=>V(BayGauge.x,BayIsland.Height(BayGauge.x,BayGauge.z),BayGauge.z);
    bool routePin;
    void FollowLead()
    {
        Show(Page.Explore);
        if(Charting){tracked=-1;pin=OpenStop;routePin=true;}
        else Track(9,false);
    }
    void MakeJourney()
    {
        Pair("Bellflower Glacier","铃花冰川");Pair("Lake of Borrowed Stars","借星湖");
        CarveStones();
        MakeFieldTools();
        if(Charting && !testRun)FollowLead();
    }
    void Discover(int port)
    {
        if(port<0 || Seen(port))return;
        progress.reached|=1<<port;
        LogEvent("visit."+port,port,4,"I found "+Ports[port].name+".","我到了"+Zh(Ports[port].name)+"。");
    }
    void ResolveStop(int port)
    {
        if(port<0 || ResolvedStop(port))return;
        var beat=Journey[NumberFor(port)-1];
        Discover(port);
        progress.resolved|=1<<port;
        if(port is 0 or 6 or 9 or 17 or 18 or 19 or 20) progress.coins+=8;
        LogEvent("proof."+port,port,2,beat.result,beat.resultZh);
        if(port==17)LogEvent("weave",port,3,"Mael showed me how to steer a breeze through a hollow stem. I can try it on the ice.","梅尔教我让风穿过空心茎。去冰上试试吧。");
        if(port==18)LogEvent("prism",port,3,"Soraya taught me to bend starlight using a drop of water. Ice should work too.","索拉雅教我用水滴折射星光。冰也可以。");
        if(port==9)LogEvent("balance",port,3,"I shifted a stone’s weight without lifting it. What if I did that for myself?","我没抬起石头就改变了它的重量。我自己呢？");
        if(routePin || pin==port || pin<0 && tracked<0){pin=OpenStop;routePin=pin>=0;}
        if(!Charting && Stage==0 && LeafCount==9 && !ReadLeaf(9)){pin=-1;tracked=9;}
        Save();
    }

    [Serializable] sealed class Record
    {
        public string key,en,zh;
        public int category,port,day,minute;
    }
    bool dirtyJournal;
    void LogEvent(string key,int port,int category,string en,string zh)
    {
        if(progress.records.Exists(r=>r.key==key))return;
        progress.records.Add(new Record{key=key,port=port,category=category,en=en,zh=zh,
            day=DayNumber,minute=FloorToInt(Day*60)});
        dirtyJournal=true;
    }
    void Earlier(int port,string key,string en,string zh,int cat=2)
    {
        if(progress.records.Exists(r=>r.key==key))return;
        progress.records.Add(new Record{key=key,port=port,category=cat,en=en,zh=zh});
    }
    void NewAdventure()
    {
        progress=new SaveData{version=4,ownedCars=8,carOne=3,carTwo=-1,carThree=-1,coins=42,hour=9.5f,dayNumber=1,health=100,spirit=100};
    }
    void MigrateJourney()
    {
        progress.ownedCars=11;progress.carOne=0;progress.carTwo=1;progress.carThree=3;
        progress.health=progress.spirit=100;
        void Remember(int port)
        {
            if(port<0)return;
            progress.resolved|=1<<port;
            progress.reached|=1<<port;
        }
        for(int i=0;i<10;i++)if(ReadLeaf(i))
        {
            int p=Stations[i].port;Remember(p);
            Earlier(p,"leaf."+i,"Recovered “"+Titles[i]+"”.","已找回《"+Zh(Titles[i])+"》。",6);
        }
        if(HaveFlight)Earlier(8,"skill.5","I learned to fly with Jian.","我跟简师父学会了御空。",3);
        if(progress.frost)Earlier(2,"ice","I can raise ice over water.","我能在水面凝出冰路。",3);
        for(int i=0;i<Relics.Length;i++)if((progress.finds&(1<<i))!=0)
        {
            int p=MarkPorts[i];if(p==3||p==4||p==13||p==14||p==15)Remember(p);
            Earlier(p,"relic."+i,Relics[i].story,Zh(Relics[i].story),4);
        }
        if(progress.canopyPact>=2)Remember(17);
        if(progress.waterOath>=2)Remember(18);
        if(progress.clockRepair==2)Earlier(16,"tooth","I repaired the tower clock.","我修过塔钟。");
        if(progress.iceChoice!=0)Earlier(2,"seal",progress.iceChoice==1?"We kept the seal.":"We opened the channel.",progress.iceChoice==1?"我们保留了封印。":"我们打开了水道。");
        progress.version=4;
    }
    void JourneyTick()
    {
        if(!flying && !sailing && (swimming || body.isGrounded || ride!=null))
            for(int j=0;j<Ports.Length;j++)
                if(!Seen(j) && (Here-Ports[j].spot).sqrMagnitude<(j==4 || j==5?12*12:38*38)) Discover(j);
        if(dirtyJournal){dirtyJournal=false;Save();}
    }
}
