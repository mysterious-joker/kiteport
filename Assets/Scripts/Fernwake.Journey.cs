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
        (16,"Fit Mum’s clasp to the amber by the bridge.","把妈妈的书扣嵌进桥边的琥珀。","The tower stayed still. The plate answered Asha’s bedtime rhythm. Check its twin above the ferry landing in Fernwake Bay.","塔钟没动。铜片应了阿莎哄我入睡的两短一长。去蕨湾渡口上方找另一块。"),
        (0,"Replay the gauge above the ferry landing.","回放渡口上方的记录仪。","The canal needle moved first. The ferry had no clapper. Follow the lift crest to the Hanging Gardens. The source is still unknown.","河渠针先动，船钟已卸锤。沿升水闸徽记去空中花园，源头仍不明。"),
        (3,"Send a pulse at the upper canal tablets.","在上渠石板发出脉冲。","Petals go down. A separate pipe lights uphill to Soraya’s regulator in Saffron Court. Remember the spare wheel.","花瓣顺流而下，另有暗管逆坡发光，通向藏红花庭索拉雅的调节器。记下备用轮。"),
        (18,"Try the calendar bowl south of Soraya’s hall.","试试索拉雅厅南的水历碗。","Seal the leak. Either fountain clears the image. The maker’s mark matches the south tomb gate on Sun Kings’ Road.","补漏。无论给集市降温还是浇柏树，倒影都清晰了。工匠印记与太阳王大道王陵南门相同。"),
        (1,"Enter the south passage and descend to the seal.","从南面墓道下到石锁。","Reed → Tide → Star, keys 2 → 3 → 1. Asha’s clasp shows sample R7. It made a cut branch sing in Mael’s Rowanweald workshop.","芦苇→潮汐→星辰，按 2→3→1。书扣里阿莎的标签写着，样品 R7 让花楸林梅尔工坊的断枝唱了起来。"),
        (17,"Test Mael’s harp south of the hall.","试试梅尔厅南的树琴。","Only contact restores sound. Warn the west or soothe the east. The other root gasps in Sporelight’s nursery. Check its inlet.","接触才复声。向西预警或向东送摇篮曲。另一根传来萤蕈林育儿室的喘息，快查进风口。"),
        (11,"Help Tavi compare all three vent ribbons.","帮塔维对照三个风口的丝带。","Clear the south intake. The north blows freely. Nursery lamps return. The collar stamp matches the Bronze Strait guardian.","清理南侧进气口，北侧排风通畅。育儿室灯亮了，铜箍上的标记和青铜海峡守像一样。"),
        (4,"Turn the north shore orrery beneath the guardian.","转动守像北岸的天球仪。","Turn the lens down. Three arches light on the drowned avenue. Follow the pilot sign to Iru at Pearl Sanctuary.","镜头朝下，淹没的街道亮起三座拱门。沿领航路牌去珍珠圣殿找伊露。"),
        (5,"Visit Iru and follow the currents past the nursery.","拜访伊露，顺着水流绕过育儿室。","The foundation carried the note without a clapper. The nursery is safe. Follow Sayo’s casting mark to Petalfall.","钟座传音，不用钟锤。育儿室安然无恙。循铸印去落樱乡找小夜。"),
        (10,"Read the shrine gates from south to north.","由南向北读神社门。","South → middle → north gives 3 → 1 → 2. Asha’s lullaby rings as the weight moves. Sayo’s cable leads to Incense Steps.","南→中→北是 3→1→2。配重一动，阿莎的摇篮曲响起。沿缆索去香云天阶。"),
        (9,"Balance the beam at the foot of the steps.","在阶下调平横梁。","Lighten the left. The upper stone descends by the same amount. Jian teaches this transfer at the Court of Lanterns. Take the stairs.","减轻左边，高处的石块等量下降。走阶梯上天灯宫，简师父能教我这种转移。"),
        (8,"Test the carved arrow at the falls. Bring leaves 1–5 to Jian.","试转瀑布边的石箭，带前五页见简师父。","Both fall along the arrow in still air. Lift the leaf. The receiver points to the glowing weight at Glassback Pass.","无风时两者都沿箭头落下。托起叶片。接收器指向琉脊山口发光的配重。"),
        (15,"Raise the test weight at the star core.","在星核处抬起试重。","A matching drop uncovers stamp ◇ II. The repair tag names Kos in Seven Wells.","落差相同，露出菱形双杠印。维修单署名七井城的科斯。"),
        (12,"Ask Kos about the repair tag.","拿维修单问科斯。","Tell Tavi’s story or pay 18. A second tap exposes a Board receiver. The antler seal leads to the Copper Plains herd carving.","讲塔维的故事或付18枚。第二下敲击暴露了理事会接收器。循鹿角货印去赤铜草原看兽群石刻。"),
        (14,"Align the herd rubbing north of camp.","在营地北侧对齐兽径拓片。","The worn trail follows a lost river all the way to outfall 07 on Port Meridian’s beach.","磨痕沿古河道一直延伸到子午港海滨的07号排口。"),
        (6,"Replay the flood at outfall 07 by the beach.","在海边07号排口回放洪水记录。","The drain was shut. The bypass fed the generator. Find Dr Sen on Neon Mile for the night shift.","排水闸关闭。旧升水旁管给发电机供能。去霓虹大道找值夜班的沈博士。"),
        (7,"Compare Sen’s hum with the isolated line.","对照沈博士隔离线路前后的记录。","The wheel keeps power on. Manual support means a brief outage. Either trace identifies Lionwind Keep’s mill.","备用轮维持供电，人工接手会短暂停电。两条记录都指向狮风堡风车。"),
        (13,"Brake the test mill at the sword. Follow the knocks below.","在剑旁停下试验风车，循着敲击声下楼。","Three knocks remain. Vey’s brother is on the tag. Take the Board’s spring accident report to Winterglass.","三下敲击还在，标签写着薇雅哥哥的名字。带理事会的春季事故报告去霜镜王国。"),
        (2,"Compare the report at the local west mirror with Vey.","和薇雅对照报告与本地西冰镜。","A voluntary winter descent, three knocks and the inner bolt prove he sealed himself in to protect the Choir. Take cylinder 17 to Bellflower Glacier.","冬季自愿下潜，三响后从内上闩。他留下保护和声众。带17号刻筒去铃花冰川。"),
        (19,"Play cylinder 17 at the camp horn.","在营地号角播放17号刻筒。","Set west 3 and east 2. Replay the horn. A runner track and red-eyed kite sketch lead to the Lake of Borrowed Stars.","西三东二，再试号角。雪橇痕和红眼鸢星图通向借星湖。"),
        (20,"Enter the shore fissure and turn the chart.","从岸边裂隙进去转动星盘。","Both eyes up. Twelve bells and a silent gap give the bearing. Focus the high observatory above the Court after all 21 leads.","双眼朝上。十二响后的空位给出方位。查清21条线索，回天灯宫上方观星台对焦。"),
    };
    static readonly (string q,string cn,string test,string testCn)[] Inquiries={
        ("Which bell answered? Try the loose brass plate.","谁在回应？试试松动的铜片。","Two quick taps and a long one. Watch Oren’s clapper.","两短一长。看奥伦的钟锤动没动。"),
        ("Which side felt the pulse first? Check the repair slip.","哪一侧先震动？看维修单。","Two pens share a clock. Follow the first stroke.","双针共用一只钟。看哪边先起笔。"),
        ("Why do the arrows disagree? Watch a petal.","箭头为何相反？看花瓣。","Compare the surface channel with the buried line.","对照明渠和暗线。"),
        ("Is the sky wrong? Find the saffron thread.","天象错了吗？找那缕藏红花丝。","Cover the crack. Compare the star with its reflection.","捂住裂缝，对照刻星与倒影。"),
        ("What did the lock play? Look at the clasp.","锁响了什么？看书扣。","Match the names on the three lit seals to the buttons.","对照三枚亮印和按钮上的名称。"),
        ("Is it the breeze? Lift the branch.","是风吗？抬起断枝。","Keep the wind constant. Touch wood to root.","风不变，再把树枝接回根上。"),
        ("Which end feeds the nursery? Salt alone can mislead.","哪头供气？不能只凭盐迹。","Find the weak inward pull. Warm air rises in the middle.","找吸力弱的一端。中间热气上升。"),
        ("Where did the street go? Fit the collar rubbing.","街道去哪了？对准铜箍拓片。","Follow the pearl beam below the surface.","沿珍珠光束往水下看。"),
        ("How does a silent bell ring? Watch the beads.","无锤钟怎么响？看珠串。","Swim through three streams. Send a pulse into the base.","穿过三道水流，给钟座送脉冲。"),
        ("Which numbers belong to the gates? Look above the beams.","门上是哪几个数？看梁上。","Count stars in each cluster. Mum’s tune is separate.","数每组星，妈妈的曲子是另一回事。"),
        ("Which side is low? Watch the left end.","哪边低？看左端。","Lighten the low side. Watch the remote receiver.","减轻下沉一侧，看远处接收器。"),
        ("Is it wind? Watch the pennant.","是风吗？看旗子。","Turn the arrow away from the writing. Watch the drop and pebble.","把箭头转离刻文，看水滴和石子。"),
        ("What moved in the caldera? Look below the collar.","火山口里什么动了？看箍环底下。","The ember drops as the weight rises. Turn the collar.","砝码升，余烬降。翻过箍环。"),
        ("Why does Kos ask about the vents? Listen twice.","科斯为什么问风口？再听一遍。","Tavi can vouch for the children. A token buys the same hearing.","塔维能为孩子作证。也可付象征性的费用。"),
        ("Did the herds reach the sea? Look for worn stone.","兽群到过海边吗？看磨损。","Match all three bends to a modern drain.","把三处河弯叠在现代排水图上。"),
        ("Which line powers the wards? Inspect the gate.","哪条线给病房供电？查闸门。","A shut gate stops one line. Follow the other uphill.","一道闸门关了，沿另一管追上坡。"),
        ("What will the wards lose? Check the backup wheel.","病房会失去什么？查备用轮。","The second beat survives isolation. Choose who carries the load.","隔离后第二道节拍仍在。决定谁来承担负荷。"),
        ("Which beat belongs to the mill? Watch the blade.","哪段节拍属于风车？看剑身。","Brake Relay L. Descend east of the sword. Compare the tag and the April report.","刹住 L 号风车，从剑东侧下楼。对照铭牌和四月的报告。"),
        ("Whose boots returned? Check the dated log.","谁穿靴子回来了？查有日期的日志。","Match the split heel to the companion. Listen for the inside bolt.","裂跟属于同伴，听内闩。"),
        ("What lies under the wind? Slow the frost bands.","风声下面是什么？慢放霜纹。","Count the two groups by compass direction.","按罗盘方位数两组花。"),
        ("Which way up? Find the kite’s eyes.","哪边朝上？找鸢的双眼。","Check the short wing against the mirror image.","用短翼排除镜像。"),
    };
    static int NumberFor(int port)=>Array.FindIndex(Journey,s=>s.port==port)+1;
    static string PlaceLabel(int port)=>port>=0 && port<Ports.Length?Pair(NumberFor(port).ToString("00")+"  "+Ports[port].name,NumberFor(port).ToString("00")+"  "+Zh(Ports[port].name)):Pair("Neral","尼拉尔");
    static readonly int[] MarkPorts={1,3,4,5,2,8,8,13,14,12,10,11,15,-1};
    static readonly Vector3 BayGauge=V(-3.7f,0,-16), TideGauge=V(-1644.5f,5.15f,-87), Weights=V(285,12.2f,-1155);
    bool CanWeave=>developerMode || ResolvedStop(17);
    bool CanRefract=>developerMode || ResolvedStop(18);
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
        if(OpenStop==16 && ReadLeaf(0))return Pair("Two short, one long. Mum’s bedtime signal! Touch the loose brass plate on the bridge with E.","两短一长，是妈妈的晚安暗号！按 E 触摸桥上松动的铜片。");
        if(OpenStop==13 && Braked)return Pair("East of the sword, enter the stair from the south. Descend, turn left twice and compare the glass with the dispatch.","从庭剑东侧楼梯的南端下楼，左转两次，比对刻片与公文。");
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
            16=>FirstEcho,0=>BayGaugeGround,6=>TideGauge,9=>Weights,19=>WinterVista.Horn,
            17 or 18=>Promise(port-17)==0?Instrument(port-17):Witness(port-17),
            13 when Braked && !ResolvedStop(13)=>GalleryWaypoint(),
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
        if(Charting && (!testRun || Array.IndexOf(Environment.GetCommandLineArgs(),"-bayKeys")>=0))FollowLead();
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
        progress.observed|=1<<port;
        progress.tested|=1<<port;
        Credit("lead."+port,400);
        LogEvent("proof."+port,port,2,beat.result,beat.resultZh);
        if(port==4)lanternStart=time;
        if(port==2)LogEvent("channel",2,2,progress.iceChoice==1?"We kept the chamber sealed. Vey reads to him at the ice.":"Vey and I opened a narrow line. She has the first watch.",progress.iceChoice==1?"我们维持封印，薇雅到冰上为他念故事。":"我们开了一条窄缝，由薇雅值第一班。");
        if(port==10)LogEvent("gate.order",10,0,"South → middle → north. 3 → 1 → 2. The counts are separate from the tune.","南→中→北。3→1→2。门上的星数和曲调是两回事。");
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
        progress=new SaveData{version=5,fleet=new List<int>{3},carOne=3,carTwo=-1,carThree=-1,coins=1000,hour=9.5f,dayNumber=1,health=100,spirit=100};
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
