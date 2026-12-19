using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    // The port staff lend a class car. It never occupies a plinth or a personal key.
    int eventType,stageGate;
    float stageTime;
    Transform chevrons;
    CoastLeg[] stages;
    static readonly CoastLeg[] nightLoop={
        new(-1495,-830,"Follow Tide","沿潮汐街"),
        new(-1300,-830,"Left · Lido","左转 · 丽都大道"),
        new(-1300,-695,"North · Azure","向北 · 蔚蓝街"),
        new(-1300,-560,"Right · Neon Mile","右转 · 霓虹大道"),
        new(-1160,-560,"Straight · theatre","直行 · 剧院"),
        new(-1020,-560,"Straight · arcades","直行 · 拱廊"),
        new(-880,-560,"Right · Sunset","右转 · 日落大道"),
        new(-880,-695,"Right · Azure","右转 · 蔚蓝街"),
        new(-1020,-695,"Straight · Lumen","直行 · 流光大道"),
        new(-1160,-695,"Left · Beacon","左转 · 灯塔大道"),
        new(-1160,-830,"Right · Tide","右转 · 潮汐街"),
        new(-1300,-830,"West to Lido","向西 · 丽都"),
        new(-1440,-830,"Straight · Vista","直行 · 观景台"),
        new(-1495,-830,"Finish · stop","终点 · 停车")
    };
    static readonly CoastLeg[] handling={
        new(-1638,-118,"Right marker","右侧路标"),new(-1626,-168,"Left marker","左侧路标"),
        new(-1632,-213,"Through the centre","穿过中央"),
        new(-1626,-249,"Left marker","左侧路标"),new(-1639,-292,"Right marker","右侧路标"),
        new(-1640,-351,"Brake inside the flags","在旗帜间停稳")
    };
    static string EventName(int type)=>type switch{
        1=>Pair("Coastal sprint","海岸冲刺"),2=>Pair("Downtown night circuit","夜幕环城赛"),
        3=>Pair("Slalom school","绕桩训练"),_=>Pair("Coast Run","海岸试车")};
    int Purse(int type)
    {
        if(type==0)return progress.coastRuns==0?600:180;
        bool replay=progress.raceWins.Contains(type);
        return type==1?(replay?180:1500):type==2?(replay?380:2200):(replay?65:300);
    }
    void Dispatch()
    {
        int cash=Purse(0);
        Ask(Pair("Solana   /   Road club","索拉纳   /   汽车俱乐部"),
            Pair("Take your own car past the wheel and over both bridges. Park on the downtown roof. No time limit. Or borrow a car for a local event. Starting replaces the current run.",
            "驾驶自己的车经过摩天轮，驶过两座大桥，停在市中心屋顶车场。不限时。也可借车参加市内赛事。开始后会替换当前委托。"),
            i=>{if(i==0)coast=0;else if(i==1)EventMenu();else coast=-1;},
            Pair("Coast Run   +"+cash,"海岸试车   +"+cash),Pair("City events","城市赛事"),Pair("Cancel run","取消委托"));
    }
    void EventMenu()
    {
        string Label(int i)=>Pair(EventName(i)+"   +"+Purse(i),Zh(EventName(i))+"   +"+Purse(i));
        Ask(Pair("Street series","滨海赛事"),Pair("Free class loaner. Follow the flags, then stop at the last gate. Beat the pace clock for a personal best. Finish at your own pace for the same purse. E returns the car and retires.",
            "免费借用指定车辆。按顺序通过旗门，在最后一站停稳。可挑战计时纪录，慢慢开也能拿到同等奖金。按 E 还车退赛。"),
            i=>{
                int type=i+1;
                var car=CoastCar.Fleet[RaceCar(type)];int purse=Purse(type);
                string name=EventName(type);
                Ask(name,Pair(car.en+"   /   +" + purse+" coins. Closed city course. Leaving ends the attempt."+(type==2?" Advance to evening for this event.":""),
                    car.zh+"   /   +"+purse+" 金币。市区封路赛道，越界会结束赛事。"+(type==2?"将时间推进至夜晚。":"")),
                    answer=>{if(answer==0)StartRace(type);},Pair("Borrow & start","借车出发"),Pair("Back","返回"));
            },Label(1),Label(2),Label(3));
    }
    static int RaceCar(int type)=>type==1?1:type==2?19:15;
    static bool CityCourse(Vector3 p)=>p.y>1 && p.y<28 && p.z< -55 && p.z> -950 &&
        p.x> -1858 && p.x< -840 && (p.x>= -1680 || p.z< -655 && p.z> -875);
    void StartRace(int type)
    {
        if(ride || !At(KeysDesk,6) || type<1 || type>3)return;
        int id=RaceCar(type);
        Vector3 start=V(-1636,5.22f,-88);
        if(!RoadFloor(start,out var floor,id) || Blocked(floor.point,Yaw(180),id) || !HasFooting(floor.point,Yaw(180),id))
        {Notice(Pair("Start lane occupied. Move the parked car.","起点有车，请先移走。"));return;}
        if(type==2 && daylight>.28f)Advance(Repeat(20.75f-Day,24));
        loanStart=Here;loanYaw=yaw;
        model=id;loaner=new BayCars(bay,id);
        coast=-1;stageGate=0;stageTime=0;eventType=type;bay.CircuitTraffic(type);
        ride=loaner.root;loaner.SetParked(false);
        body.enabled=false;avatar.gameObject.SetActive(false);
        stages=type==3?handling:coastRun;
        if(type==2)
        {
            stages=new CoastLeg[9+nightLoop.Length];
            System.Array.Copy(coastRun,stages,9);nightLoop.CopyTo(stages,9);
        }
        StartDriveAt(floor.point,180,Yaw(180));StartMotor();
        if(!chevrons)
        {
            var flags=new BayMesh();
            foreach(int side in new[]{-1,1})
            {
                var p=V(side*1.04f,0,0);
                flags.Pole(p,p+Vector3.up*1.78f,.041f,.027f,C(0xfed16c));
                for(int n=0;n<5;n++)flags.Box(p+V(.22f*side,1.15f+n*.13f,0),V(.46f,.129f,.038f),n%2==0?C(0x293749):C(0xffedc4));
                flags.Pole(V(0,2.12f,0),V(.54f*side,2.64f,0),.098f,.098f,C(0xff9a35));
            }
            chevrons=flags.Finish("City trial • racing line",bay.root,bay.paint,false,false);
        }
        chevrons.gameObject.SetActive(true);FlagPosition();
    }
    void FlagPosition()
    {
        var leg=stages[stageGate].p;
        var line=leg-(stageGate==0?V(-1636,5,-88):stages[stageGate-1].p);
        line.y=0;
        if(Physics.Raycast(leg+Vector3.up*4,Vector3.down,out var ground,10,1<<3))leg=ground.point;
        chevrons.SetPositionAndRotation(leg,Quaternion.LookRotation(line.normalized));
        chevrons.localScale=V(eventType==3?4:12,1,1);
    }
    void RaceTick(float dt)
    {
        if(page!=Page.Explore)return;
        if(!CityCourse(Here)){EndRace(false);return;}
        stageTime+=dt;
        bool last=stageGate==stages.Length-1;
        if(!At(stages[stageGate].p,eventType==3?6:last?10:17))return;
        if(last){if(Abs(mph)<.51f)EndRace(true);return;}
        stageGate++;FlagPosition();Chime();
    }
    void EndRace(bool complete)
    {
        int id=eventType;
        if(id==0)return;
        if(cockpit)ToggleCockpit();
        StopMotor();chevrons.gameObject.SetActive(false);
        eventType=0;bay.CircuitTraffic(0);ride=null;loaner.Release();loaner=null;mph=steering=0;
        avatar.gameObject.SetActive(true);
        Place(loanStart,loanYaw);
        if(!complete){Notice(Pair("Retired   /   car returned, no charge","退赛    /    车辆已归还，免费"));return;}
        int purse=Purse(id);
        if(!progress.raceWins.Contains(id))progress.raceWins.Add(id);
        if(id==1 && (progress.motorBest<=0 || stageTime<progress.motorBest))progress.motorBest=stageTime;
        progress.coins=(int)System.Math.Min((long)progress.coins+purse,int.MaxValue);
        string label=EventName(id),clock=stageTime.ToString("0.0");
        LogEvent("circuit."+id,6,2,"Finished "+label+" at Solana.","在索拉纳完成"+Zh(label)+"。");
        Save();Chime();
        Notice(Pair(label+"   /   "+clock+" s   +"+purse+" coins",Zh(label)+"   /   "+clock+" 秒   +"+purse+" 金币"));
    }
    void RaceRibbon()
    {
        var target=stages[stageGate];
        var d=target.p-Here;
        float angle=DeltaAngle(heading,Atan2(d.x,d.z)*Rad2Deg);
        var direction=(Abs(angle)<16?"↑":Abs(angle)>154?"↺":angle>0?"→":"←")+RoundToInt(d.magnitude)+" m";
        float pace=eventType==1?(progress.motorBest>0?progress.motorBest:90):eventType==2?175:40;
        string tail="   "+(stageGate+1)+"/"+stages.Length+"   "+direction+"   "+stageTime.ToString("0.0")+" / "+pace.ToString("0.0")+" s";
        Hint(Pair(target.prompt+tail+"   E  Retire",Zh(target.prompt)+tail+"   E  退赛"),height-138,730,amber);
    }
}
