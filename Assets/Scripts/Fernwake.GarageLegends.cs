using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    // Seven permanent grants. Both home and the club can claim them, including
    // when a qualifying adventure predates this collection.
    bool FoundRelic(int index)=>(progress.finds & (1<<index))!=0;
    bool EgyptianFind=>Trades.digs[0]>=2;
    int ArtsKnown=>(CanWeave?1:0)+(CanRefract?1:0)+(FullFlight?1:0)+(CanFrost?1:0)
        +(CanEcho?1:0)+(TideBreathing?1:0)+(developerMode || ResolvedStop(9)?1:0)+(CanResonate?1:0)+(developerMode || progress.clockProof?1:0);
    int LocalLeads
    {
        get{int n=0;for(int i=0;i<21;i++)if(ResolvedStop(i))n++;return n;}
    }
    bool WonCar(int id)=>id switch
    {
        42=>progress.motorTrials==2,
        43=>FoundRelic(3) && progress.reefSong && ResolvedStop(5),
        44=>EgyptianFind && ReadLeaf(1),
        45=>progress.iceChoice!=0 && ReadLeaf(8) && ResolvedStop(19) && ResolvedStop(20),
        46=>FoundRelic(11) && ResolvedStop(11) && FoundRelic(12),
        47=>progress.clockProof,
        48=>LocalLeads==21 && LegendaryTreasures && ArtsKnown==9,
        _=>false
    };
    string AwardStatus(int id)
    {
        int count=0;foreach(int stage in Trades.digs)if(stage>=3 && stage!=8)count++;
        string checklist=LocalLeads+"/21   ·   "+count+"/3   ·   "+ArtsKnown+"/9";
        return id switch{
            42=>Pair("Visit the jade altar on foot, then find the cloud bell.   "+progress.motorTrials+"/2","步行前往玉坛，再找到云钟。   "+progress.motorTrials+"/2"),
            43=>Pair("Follow Iru, lift the pearl below the drowned avenue and help the wounded ray.","跟随伊露，取出沉街下的珍珠，帮助受伤的鳐鱼。"),
            44=>Pair("Open the sun lock and investigate the side gallery until you find its cache.","打开太阳石锁，调查侧廊并找到藏品。"),
            45=>Pair("Help Vey decide what to do. Solve the horn and the observatory in either order.","协助薇雅做出决定。破解号角和观星台，顺序不限。"),
            46=>Pair("Help the nursery. Compare the crystal in the grove with the star core to the east.","帮助育儿室。对照林中晶体与东边的星核。"),
            47=>Pair("Aurelia’s tower keeps its own time. Work with Oren.","奥蕾莉亚钟塔的时间自成一格。请教奥伦。"),
            _=>Pair("Local leads   ·   Relics settled   ·   Arts\n"+checklist+"\nCheck the mill, the reef and the tower.","各地线索   ·   藏品归属   ·   法术\n"+checklist+"\n别忘了风车、礁石和钟塔。")
        };
    }
    void AwardMotors()
    {
        bool granted=false;
        for(int i=42;i<CoastCar.Fleet.Length;i++)
        {
            if(OwnCar(i) || !WonCar(i))continue;
            progress.fleet.Add(i);granted=true;
            var spec=CoastCar.Fleet[i];
            LogEvent("award."+i,6,5,"A new commission awaits at the garage. "+spec.en+" is mine.","车库里有了新座驾。我获得了"+spec.zh+"。");
        }
        if(granted){Save();Chime();}
    }
    string CardinalTrial(bool use)
    {
        if(progress.motorTrials>=2 || !HaveFlight)return "";
        int i=progress.motorTrials;
        if(!At(Relics[5+i].p,4.15f) || !FoundRelic(5+i))return "";
        string task=i==0?Pair("E   A second engraving","E   暗藏的铭文"):Pair("E   Weigh a bell note","E   掂量钟音");
        if(use)Ask(Pair("Scales of a dragon","龙鳞"),
            i==0?Pair("A dragon coils around the jade. The clapper goes up as its rider descends. The second scale is carved into the cloud bell to the north.","玉龙盘绕，骑手降下，钟锤升起。第二片龙鳞刻在北方的云钟上。"):
            Pair("There is a stirrup under the bell and a heavy clapper at rest. Which part do you push down to lift the clapper?","钟下有道脚蹬，沉重的钟锤垂在上方。压下哪边才能抬起钟锤？"),
            k=>{
                if(k!=0 && i==0)return;
                if(k!=0){Notice(Pair("The clapper settles lower. Try the other end.","钟锤更低了。试试另一端。"));return;}
                progress.motorTrials=i+1;
                LogEvent("dragon."+i,8,2,i==0?"The second scale is on the cloud bell north of the jade altar.":"The clapper floated. A dragon key formed in my hand.",
                    i==0?"第二片龙鳞在玉坛北面的云钟上。":"钟锤悬起。我手中多了一枚龙形车钥匙。");
                Save();Chime();AwardMotors();
            },i==0?Pair("Trace the scale","拓下龙鳞"):Pair("Step on the stirrup","踩脚蹬"),i==0?Pair("Study later","稍后再看"):Pair("Pull the clapper","拉钟锤"));
        return task;
    }

    bool driftingCraft;
    float liftCharge,groundCooldown;
    bool PowerHeld=>testRun?trialPower:UnityEngine.InputSystem.Keyboard.current?.qKey.isPressed==true;
    bool ClockField=>ride && model==47 && !InTestDrive && PowerHeld;
    void PowerRibbon()
    {
        string text=model switch{
            42=>Pair("Q   Rise   /   "+CeilToInt(liftCharge)+" s","Q   上升   /   "+CeilToInt(liftCharge)+" 秒"),
            43 when driftingCraft=>Pair("Q   Dive     Shift   Rise     E   Swim","Q   下潜     Shift   上浮     E   游泳"),
            44 when At(Caches[0],320)=>Pair("Buried echo   ·   "+RoundToInt((Here-Caches[0]).magnitude)+" m","地下回声   ·   "+RoundToInt((Here-Caches[0]).magnitude)+" 米"),
            46=>Pair("Hold Q   /   Float","按住 Q   /   悬浮"),
            47=>Pair("Hold Q   /   Local slow motion","按住 Q   /   局部慢动作"),
            _=>""
        };
        if(text!="")Hint(text,height-138,530,mint);
    }
    bool PilotCraft(float throttle,float turn,bool brake,float dt)
    {
        bool sub=model==43;
        if(!sub && model!=42 && model!=46)return false;
        bool lift=PowerHeld;
        if(!driftingCraft)
        {
            if(sub)return false;
            if(!lift)
            {
                if((groundCooldown+=dt)>1.5f)liftCharge=Min(7,liftCharge+dt*2);
                return false;
            }
            if(liftCharge<=.1f || InTestDrive)return false;
            driftingCraft=true;groundCooldown=0;
        }
        var start=ride.position;
        float rise=0;
        bool ascend=testRun?trialAscend:UnityEngine.InputSystem.Keyboard.current?.leftShiftKey.isPressed==true;
        if(sub)rise=lift?-6:ascend?7:0;
        else
        {
            if(lift)liftCharge=Max(0,liftCharge-dt);
            rise=lift && liftCharge>0?(model==42?8:3):-6;
            // GroundAt adds only 1.18 m of headroom. Starting 2 m below the
            // chassis put the launch probe under the road on every flat street.
            if(model==46 && rise>0)
                rise=GroundAt(start,out var groundUnderCar)
                    ? Clamp((groundUnderCar.point.y+1.65f-start.y)*4,-3,3) : -3;
        }
        mph=MoveTowards(mph,brake?0:throttle*(sub?12:24),dt*(brake?24:14));
        steering=MoveTowards(steering,turn,7*dt);
        float h=heading+steering*dt*64;
        var rot=Yaw(h);
        var p=start;
        int count=Max(1,CeilToInt((Abs(mph)+Abs(rise))*dt/.2f));
        for(int step=0;step<count;step++)
        {
            var next=p+rot*V(0,rise*dt/count,mph*dt/count);
            if(sub)
            {
                // Surf is shallow at the stern before it is shallow at the centre.
                // Keep both ends above a sloping seabed while preserving the hull
                // check against rocks, jetties and submerged structures.
                next.y=Min(-.75f,next.y);
                float keel=next.y;
                for(int end=-1;end<=1;end+=2)
                {
                    Vector3 probe=next+rot*V(0,0,end*1.97f);
                    if(Physics.Raycast(probe+Vector3.up*1.02f,Vector3.down,out var bed,1.21f,1<<3)
                        && bed.normal.y>.64f && bed.point.y<0)
                        keel=Max(keel,bed.point.y+.075f);
                }
                next.y=keel;
            }
            bool ground=Physics.Raycast(next+Vector3.up*.63f,Vector3.down,out var floor,.91f,1<<3);
            if(ground && floor.point.y>=next.y-.08f)
            {
                if((!sub || floor.point.y>-.48f) && rise<=0 && SupportsCar(floor,model) && !Blocked(floor.point,rot,model))
                {
                    driftingCraft=false;heading=h;FitAxles(floor.point,dt,true);
                    body.transform.SetPositionAndRotation(floor.point,rot);
                    car.Pose(mph,0,wheelRoll,0,0,0,0,0,false,time);return true;
                }
                next.y=Max(next.y,floor.point.y+.1f);
            }
            if(!sub && next.y<-.58f && !BayIsland.DryVault(next)){driftingCraft=false;WashOut(next);return true;}
            if(Abs(next.x)>Boundary || Abs(next.z)>Boundary || Blocked(next,rot,model) ||
                Physics.CheckBox(next+Vector3.up*.75f,V(.91f,.55f,1.99f),rot,1<<3,QueryTriggerInteraction.Ignore))
            {mph=0;break;}
            p=next;heading=h;
        }
        ride.SetPositionAndRotation(p,Yaw(heading));
        body.transform.SetPositionAndRotation(p,Yaw(heading));
        car.Pose(mph,steering,wheelRoll,0,.58f,steering*4,0,0,false,time);
        MotorSound(throttle,brake,false,mph,dt);
        return true;
    }
}
