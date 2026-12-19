using System.Collections;
using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;
using static Words;

public sealed partial class Fernwake
{
    bool trialPower,trialAscend;
    // Exercise the movement controllers independently of campaign availability.
    // A temporary vehicle entitlement is not evidence that its quest was completed.
    IEnumerator TestCraft(System.Action<bool,string> check,System.Func<string,IEnumerator> photo)
    {
        if(!testRun)throw new System.InvalidOperationException();
        foreach(int id in new[]{42,46,43,44,45,48})
        {
            bool granted=OwnCar(id);
            if(!granted)progress.fleet.Add(id);
            if(id==43)Place(V(-1660,5.14f,-270),-90);else Place(V(-1636,5.17f,-84),180);
            Mount(id);
            check(ride && model==id,"mechanics fixture mounts "+id);
            if(ride && model==id)
            {
                float baseY=Here.y;
                if(id==42 || id==46){
                    trialPower=true;
                    for(int j=0;j<75 && ride;j++)Drive(0,0,false,1/60f);
                    trialPower=false;
                    check(driftingCraft && Here.y>baseY+1.3f && (id==42?Here.y>baseY+8:Here.y<baseY+1.72f),"rise and limit "+id+" "+Here);
                    yaw=129;pitch=12;cameraReady=false;
                    yield return photo(id==42?"DragonAltitude":"NebulaAltitude");
                    for(int j=0;j<154 && driftingCraft;j++)Drive(0,0,false,1/60f);
                    check(ride && !driftingCraft && Abs(Here.y-baseY)<.16f,"settle on the road "+id+" "+Here);
                }
                else if(id==43){
                    for(int j=0;j<360 && ride && !driftingCraft;j++)Drive(1,0,false,1/60f);
                    check(ride && driftingCraft && !swimming,"Poseidon enters surf "+Here);
                    for(int j=0;j<107 && driftingCraft;j++)Drive(1,0,false,1/60f);
                    trialPower=true;
                    for(int j=0;j<51 && driftingCraft;j++)Drive(0,0,true,1/60f);
                    trialPower=false;
                    check(ride && driftingCraft && Here.y< -3,"dive under power "+Here);
                    yield return photo("PoseidonDive");
                    trialAscend=true;
                    for(int j=0;j<25 && driftingCraft;j++)Drive(0,0,true,1/60f);
                    trialAscend=false;
                    float diveDepth=Here.y;
                    check(diveDepth< -1.2f && diveDepth> -4,"controlled powered ascent "+Here);
                    Dismount(true);
                    check(!ride && swimming && Here.y< -1.2f && Here.y> -4,"ascend, disembark into open water "+Here);
                }
                else{
                    for(int j=0;j<60 && ride;j++)Drive(1,0,false,1/60f);
                    check(ride && mph>5 && Here.z< -86,"road test "+id+" "+Here);
                }
                if(ride)Dismount();
                if(garage[id]!=null)garage[id].root.gameObject.SetActive(false);
            }
            if(!granted)progress.fleet.Remove(id);
        }
    }
    IEnumerator GarageTrial(System.Action<bool,string> check,System.Func<string,IEnumerator> photo)
    {
        Dismount();Show(Page.Explore);welcome=false;
        var origin=Here;
        float direction=yaw,oldPitch=pitch,oldZoom=desiredZoom,hours=worldHours;
        bool lang=Words.Chinese,overlay=hud;
        string prior=JsonUtility.ToJson(progress);
        Words.Set(false);hud=false;worldHours=8.7f;
        progress.fleet=new(){3};progress.carOne=3;progress.carTwo=progress.carThree=-1;
        NormalizeGarage();progress.coins=1000;
        check(OwnCar(3) && FindKey(3)==1 && FindKey(-1)==2 && !OwnCar(1),"only Jeep in a new garage");
        Place(V(-1636,5.17f,-84),180);
        Mount(progress.carTwo);
        check(!ride,"unassigned key does not summon a free car");
        Mount(3);yaw=146;pitch=7;cameraReady=false;
        yield return photo("CoastRear");
        yaw=29;pitch=3;cameraReady=false;
        yield return photo("CoastFront");
        Dismount();if(garage[3]!=null)garage[3].root.gameObject.SetActive(false);
        Place(V(-1624.63f,5.14f,-84.02f),74);pitch=-2;cameraReady=false;
        yield return photo("SolanaPatio");
        Place(V(-1622,5.14f,-88),90);
        for(int k=0;k<184;k++)Move(Vector3.right,false,false,.016f);
        check(Here.x> -1614,"walk into Solana breezeway "+Here);
        yaw=275;pitch=3;cameraReady=false;
        yield return photo("Breezeway");
        worldHours=19.21f;
        Place(V(-1634,5.139f,-176),135);pitch=0;cameraReady=false;
        yield return photo("CoastNight");
        worldHours=15.5f;storm=.96f;
        Place(V(-1633.4f,5.15f,-204),68);pitch=-7;cameraReady=false;
        yield return photo("CoastShower");
        storm=.05f;
        worldHours=10.3f;
        // Walk in from the forecourt rather than invoking the dealer menu remotely.
        Place(V(-1831.88f,5.21f,-755.93f),-113);GarageTick(.02f);Physics.SyncTransforms();
        yaw=-111;pitch=-6;zoom=desiredZoom=4.22f;cameraReady=false;
        yield return photo("StarlingStreet");
        Place(V(-1845,5.16f,-763),-90);GarageTick(.02f);Physics.SyncTransforms();
        for(int k=0;k<190;k++)Move(Vector3.left,false,false,.016f);
        check(InShowroom,"enter Starling dealership through the real doors "+Here);
        yaw=-86;pitch=2;cameraReady=false;zoom=desiredZoom=3.8f;
        yield return photo("Starling");
        yaw=90;pitch=1;cameraReady=false;
        yield return photo("ClubWindows");
        yaw=-90;
        GaragePrompt(true);
        check(page==Page.Garage,"inspect the fleet");
        if(page==Page.Garage)
        {
            PickCar(4);GetQuote();
            check(quote==-1 && !OwnCar(4) && progress.coins==1000,"reject insufficient funds");
            progress.coins=150000;
            GetQuote();PayDealer(false);check(!OwnCar(4) && progress.coins==150000,"cancel order");
            GetQuote();bool bought=PayDealer(true);GetQuote();
            check(bought && !PayDealer(true) && progress.coins==143500 && FindKey(4)==2,"purchase once and assign second key");
            PickCar(6);GetQuote();Words.Set(true);yield return photo("NocturneCN");
            check(PayDealer(true) && FindKey(6)==3 && progress.coins==115500,"Maybach purchases across language switch");
            inspect=2;yield return photo("NocturneRear");
            Words.Set(false);PickCar(1);GetQuote();
            check(PayDealer(true) && OwnCar(1) && FindKey(1)==0 && progress.coins==75500,"fourth purchase stays unassigned");
            GiveKey(1);Save();ReadProgress();
            check(FindKey(1)==1 && FindKey(3)==0 && OwnCar(3) && progress.coins==75500,"assigned keys and stored Jeep survive reload");
            PickCar(3);GiveKey(2);
            check(FindKey(3)==2 && FindKey(4)==0 && OwnCar(4),"stored vehicle can be assigned again");
            PickCar(33);
            check(!OwnCar(33) && OwnCar(1),"Spectre and papaya are 32 IDs apart");
            GetQuote();check(PayDealer(true) && progress.coins==7500,"buy the high-ID Spectre");
            GiveKey(3);Save();ReadProgress();
            check(OwnCar(6) && OwnCar(33) && FindKey(33)==3 && FindKey(1)==1 && progress.coins==7500,
                "IDs separated by 32 retain independent keys across reload");
            PickCar(42);GetQuote();check(quote<0 && !PayDealer(true) && !OwnCar(42),"earned car cannot be purchased");
            foreach(int sample in new[]{3,6,1,8,7,0,15,25,37,39,48})
            {
                PickCar(sample);
                foreach(int view in new[]{33,90,146})
                {
                    orbit=view;yield return photo("Motor"+sample+"-"+view);
                }
                if(sample==1 || sample==6 || sample==3 || sample==15 || sample==37)
                { inspect=1;yield return photo("Cockpit"+sample); }
            }
            PickCar(7);Ignition();yield return photo("StarlingFerrari");
            int owned=progress.fleet.Count;
            var before=Here;BeginDemo();
            check(InTestDrive && ride && !OwnCar(7),"loan a Ferrari with no transfer of title");
            if(InTestDrive)
            {
                for(int i=0;i<40;i++)Drive(1,0,false,.025f);
                check(Here.z< -781 && mph>5,"drive out of delivery bay "+Here);
                GarageTick(62);
                check(!ride && !InTestDrive && At(before,1) && owned==progress.fleet.Count && FindKey(3)==2,
                    "expired drive returns to the club with saved keys");
            }
            if(page==Page.Garage)CloseDealer();
            int keys=progress.fleet.Count,wallet=progress.coins;
            int completedDemos=0,eligible=0;
            foreach(int id in CoastCar.Order)
            {
                if(CoastCar.Fleet[id].Award && !OwnCar(id))continue;
                eligible++;
                GaragePrompt(true);
                if(page!=Page.Garage)break;
                PickCar(id);BeginDemo();
                if(!InTestDrive || model!=id || !ride)
                {
                    if(page==Page.Garage)CloseDealer();else if(InTestDrive)ReturnDemo();
                    break;
                }
                ToggleCockpit();
                for(int j=0;j<18;j++)Drive(1,j<9?.41f:-.41f,false,.033f);
                bool ok=mph>=4.5f && car.chassis && cockpit && motor.clip && motor.clip.length>.8f;
                if(id==6)yield return photo("NocturneRoad");
                if(id==14)WashOut(Here);else Dismount(true);
                if(ok && InShowroom && !InTestDrive && ride==null && !cockpit)completedDemos++;
            }
            check(completedDemos==eligible && eligible>=41 && keys==progress.fleet.Count && wallet==progress.coins,
                "drive, steer and inspect each cabin without changing ownership or money "+completedDemos);

        }
        Place(V(-12,4.15f,-363),0);GaragePrompt(true);
        if(page==Page.Garage)
        {
            PickCar(4);GiveKey(1);PickCar(1);GiveKey(1);
            check(FindKey(1)==1 && OwnCar(4) && !dealer,"home garage reassigns stored cars");
            PickCar(47);GiveKey(3);
            Save();ReadProgress();
            check(progress.clockProof && OwnCar(47) && FindKey(47)==3 && OwnCar(33) && !OwnCar(15),
                "paired-watch reward stored independently from MINI and retained after reload");
            CloseDealer();
            Place(V(-1636,5.17f,-84),180);Mount(CarKey(3));
            check(ride && model==47 && !InTestDrive,"summon earned Chronos with key 3");
            if(ride)
            {
                for(int j=0;j<36;j++)Drive(1,0,false,1f/30);
                check(mph>8 && Here.z< -89,"drive the awarded car down Solana");
                pitch=8;yaw=145;cameraReady=false;
                yield return photo("ChronosPilot");
                Dismount();
                if(garage[47]!=null)garage[47].root.gameObject.SetActive(false);
            }
        }
        else check(false,"open home garage");
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bayRaces")>=0)
            yield return TestCraft(check,photo);
        // Sample the civil engineering spline on the actual collision layers.
        // Also drive the causeway and the roof ramp with live wheel probes.
        int checkedRoad=0,blocked=0;
        Vector3 first=Vector3.zero;
        void Probe(float x,float z,float yaw,float h=5.16f)
        {
            checkedRoad++;
            if(GroundAt(V(x,h,z),out var ground) && !Blocked(ground.point,Quaternion.FromToRotation(Vector3.up,ground.normal)*Yaw(yaw),1))return;
            if(++blocked==1)first=V(x,h,z);
        }
        for(float z=-88;z> -695;z-=2.5f)
        {
            float x=-1632+5*Sin(.024f*z);
            if(Abs(z+560)<80)x=Lerp(-1657,x,SmoothStep(0,1,InverseLerp(32,80,Abs(z+560))));
            Probe(x,z,180);
        }
        for(int i=0;i<=90;i++)
        {
            float u=i/90f,arc=Pow(Sin(u*PI),2);
            float ht=5.16f+6.1f*arc*(1-SmoothStep(0,1,InverseLerp(.58f,.84f,u)))*InverseLerp(7/32f,15/32f,u);
            Probe(-1591-244*u,-695+10.6f*arc,270,ht);
            Probe(-1591-244*u,-830-10.6f*arc,90,ht);
        }
        for(int i=0;i<=54;i++)Probe(-1835+6*Sin(i*1.4f/9),-830+i*2.5f,180);
        for(int i=0;i<70;i++)Probe(-1591+i*2.6f,-830,90);
        Debug.Log("COAST PROBE "+checkedRoad+" obstacles "+blocked+" first "+first);
        check(blocked==0,"supercar lane clearance along both bridges and boulevards "+first);
        worldHours=17.5f;
        yield return FullCoastTrial(check,photo);
        yield return FullCoastTrial(check,photo,1);
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bayRaces")>=0)
        {
            yield return FullCoastTrial(check,photo,3);
            yield return FullCoastTrial(check,photo,2);
        }
        Place(KeysDesk-Vector3.right*1.05f,180);
        foreach(int type in new[]{2,3})
        {
            int wallet=progress.coins;
            GaragePrompt(true);Decide(1);Decide(type-1);Decide(0);
            check(eventType==type && ride && InTestDrive && model==RaceCar(type) &&
                System.Array.TrueForAll(stages,s=>CityCourse(s.p)) && !CityCourse(Ports[1].spot),
                "city route has no nonurban gate "+type);
            if(ride)Dismount(true);
            check(eventType==0 && !ride && progress.coins==wallet,"race retirement returns the loaner");
        }
        progress.leaves|=1<<5;
        yield return TraceCoast(check,false);
        yield return TraceCoast(check,true);
        worldHours=16.7f;
        Place(V(-1895,76,-682),124);
        flying=true;flightBlend=1;diveAxis=0;pitch=4;
        for(int i=0;i<94;i++)Fly(Vector3.forward,true,.02f);
        check(flying && Here.x> -1850,"fly above the showroom and canal "+Here);
        yaw=146;pitch=37;cameraReady=false;
        yield return photo("CoastAerial");
        coast=-1;progress=JsonUtility.FromJson<SaveData>(prior);dirtyJournal=true;
        worldHours=hours;Place(origin,direction);pitch=oldPitch;desiredZoom=zoom=oldZoom;
        Words.Set(lang);hud=overlay;Save();
    }
    // Drive the same route in sequence using only the steering, accelerator
    // and brake inputs. The speed envelope anticipates sharp turns and rails.
    static System.Collections.Generic.List<Vector3> RunSpline()
    {
        var route=new System.Collections.Generic.List<Vector3>();
        // y is a target speed here. Actual contact height comes from Drive.
        for(float z=-88;z> -678;z-=2.5f)
        {
            float x=-1632+5*Sin(.024f*z);
            if(Abs(z+560)<80)x=Lerp(-1657,x,SmoothStep(0,1,InverseLerp(32,80,Abs(z+560))));
            route.Add(V(x,z> -450?41:z> -491?23:z> -536?14:z> -575?21:z> -640?12:z> -667?18:8,z));
        }
        for(int k=1;k<9;k++)
        {
            float a=k*PI/16;
            route.Add(V(-1630-12*(1-Cos(a)),8,-676-14*Sin(a)));
        }
        for(int j=0;j<79;j++)
        {
            float u=(53+j*2.4f)/244;
            route.Add(V(-1591-244*u,j<4?10:j>69?7:j>62?13:j>56?22:52,-695+10.6f*Pow(Sin(PI*u),2)));
        }
        for(int i=53;i>=3;i--)
            route.Add(V(-1835+6*Sin(i*1.4f/9),i>47?9:i<11?8:16,-830+i*2.5f));
        for(int j=0;j<94;j++)
        {
            float u=(244-7-j*2.54f)/244;
            route.Add(V(-1591-244*u,j<5?9:53,-830-10.6f*Pow(Sin(PI*u),2)));
        }
        for(int x=-1591;x<=-1414;x+=3)route.Add(V(x,x< -1454?42:x< -1430?24:8,-830));
        for(int z=-835;z>=-932;z-=2)route.Add(V(-1409,z> -845?8:z> -913?17:6,z));
        return route;
    }

    IEnumerator TraceCoast(System.Action<bool,string> check,bool air)
    {
        var route=RunSpline();
        Place(V(route[0].x,air?104:5.19f,route[0].z),180);
        pitch=0;flying=air;diveAxis=0;glideLock=false;
        float dt=air?.035f:.048f;
        int at=0,still=0;
        for(int j=0;j<6700 && at<route.Count;j++)
        {
            var diff=route[at]-Here;diff.y=0;
            if(diff.magnitude<(air?11f:1.16f)){at++;continue;}
            yaw=Atan2(diff.x,diff.z)*Rad2Deg;
            var prev=Here;
            if(air)Fly(Vector3.forward,true,dt);else Move(diff.normalized,true,false,dt);
            still=(prev-Here).sqrMagnitude<.0004f?still+1:0;
            if(still>18)
            {
                if(Here.x> -1610 && Here.x< -1430 && still<142)bay.Tick(time+still*dt);
                else break;
            }
            if(j%431==0)yield return null;
        }
        check(at==route.Count && Here.y>(air?98:22),$"continuous {(air?"flight":"foot")} route {at}/{route.Count} at {Here}");
    }

    static System.Collections.Generic.List<Vector3> RaceLine(int type)
    {
        var path=RunSpline();
        if(type==0 || type==1)return path;
        if(type==2)
        {
            int turn=path.FindIndex(p=>p.x>= -1495 && p.z==-830);
            path.RemoveRange(turn,path.Count-turn);
        }
        else
        {
            path.Clear();
            path.Add(V(-1636,10,-88));
        }
        // Supply only steering and gas/brake commands. Waypoints here are
        // target speeds and centres for a driving probe, never player moves.
        var gates=type==3?handling:nightLoop;
        for(int i=0;i<gates.Length;i++)
        {
            var from=path[path.Count-1];
            var to=gates[i].p;to.y=from.y;
            float distance=Vector3.Distance(from,to);
            int n=Max(1,CeilToInt(distance/2.25f));
            for(int j=1;j<=n;j++)
            {
                var pos=Vector3.Lerp(from,to,j/(float)n);
                pos.y=type==3?10:(n-j<6 || j<6?8:26);
                if(i==gates.Length-1 && n-j<2)pos.y=0;
                path.Add(pos);
            }
        }
        return path;
    }
    IEnumerator FullCoastTrial(System.Action<bool,string> check,System.Func<string,IEnumerator> photo,int type=0)
    {
        bool sprint=type>0;
        var path=RaceLine(type);
        int last=path.Count-1,index=0,stall=0;
        float Distance(int i)
        {
            var diff=path[i]-Here;return Sqrt(diff.x*diff.x+diff.z*diff.z);
        }
        Place(KeysDesk-Vector3.right*1.05f,180);
        int wallet=progress.coins,prize=Purse(type);
        GaragePrompt(true);
        if(sprint)
        {
            Decide(1);Decide(type-1);Decide(0);
            check(eventType==type && InTestDrive && ride && System.Array.TrueForAll(stages,s=>CityCourse(s.p)),"urban trial on class loaner "+type);
            if(ride)yield return photo(type==1?"SprintStart":type==2?"NightStart":"SlalomStart");
        }
        else
        {
            Decide(0);check(coast==0,"accept drive from the roadside kiosk");
            // Walk across the sidewalk to the start.
            for(int i=0;i<175 && Here.x>path[0].x;i++)Move(Vector3.left,true,false,.015f);
            Mount(1);
        }
        int paid=progress.coastRuns;
        float peak=0,total=0;
        const float dt=.035f;
        bool first=true,second=true,third=true;
        int frames=0,slowTraffic=0;float trafficClock=time;
        for(int n=0;n<9600 && ride && (sprint?eventType==type:coast>=0);n++)
        {
            while(index<last && Distance(index+1)<Distance(index))index++;
            float goal=path[index].y;
            for(int j=index+1;j<=index+45;j++)
            {
                float cap=j<=last?path[j].y:0;
                goal=Min(goal,Sqrt(cap*cap+Max(0,34*(Distance(Min(last,j))-2))));
            }
            if(index>=last-3)goal=0;
            int target=index;
            while(target<last && Distance(target)<5.6f+mph*.36f)target++;
            var delta=path[target]-Here;
            float bearing=Atan2(delta.x,delta.z)*Rad2Deg;
            float error=DeltaAngle(heading,bearing);
            float curve=Min(Tan((type>1?37:36)*Deg2Rad)*Rad2Deg/(2*car.axle*(1+.027f*mph+.0017f*mph*mph)),
                CoastCar.Fleet[model].turn*Rad2Deg/Max(1,mph*mph));
            float turn=Clamp(1.9f*Sin(Clamp(error,-80,80)*Deg2Rad)*Rad2Deg/(Max(4,Distance(target))*curve),-1,1);
            Drive(goal>mph?1:0,turn,goal<mph-1 || goal==0,dt);frames++;
            if(!ride)break;
            peak=Max(peak,mph);total+=mph*dt;
            GarageTick(dt);
            stall=mph<1.5f?stall+1:0;
            if(stall>8)
            {
                if(Here.x> -1610 && Here.x< -840 && stall<800)
                {
                    // The cross traffic has its own clock. Give occupied lanes
                    // time to clear even in a time-compressed packaged test.
                    trafficClock=Max(trafficClock,time)+dt;bay.Tick(trafficClock);slowTraffic++;
                }
                else break;
            }
            if(sprint)
            {
                if(type>1 && first && index>last*.61f)
                {
                    first=false;yaw=heading;pitch=8;cameraReady=false;
                    yield return photo(type==2?"NightCircuit":"SlalomSchool");
                }
                if(n%500==0)yield return null;
                continue;
            }
            if(first && index>276 || !first && second && index>342 || !second && third && index>490)
            {
                string label=first?"CoastBridge":second?"CoastCanal":"CoastEast";
                if(first)first=false;else if(second)second=false;else third=false;
                yaw=heading+(label=="CoastCanal"?-44:label=="CoastEast"?0:169);pitch=label=="CoastBridge"?9:6;cameraReady=false;
                yield return photo(label);
            }
            else if(n%250==0)yield return null;
        }
        Debug.Log($"ROAD REPORT event {type} distance {total:F0} m simulated input {frames*dt:F2} s paid {progress.coins-wallet} repeat {Purse(type)} at {Here} station {index}/{last} blocked {slowTraffic}");
        if(sprint)
        {
            check(!ride && eventType==0 && progress.raceWins.Contains(type) && progress.coins==wallet+prize && (type!=1 || progress.motorBest>0),
                $"city trial {type} loaner {total:F0} m {stageTime:F1} s at {Here} gate {stageGate} paid {progress.coins-wallet}");
            if(ride)Dismount();
            yield break;
        }
        if(coast>=0)
        {
            foreach(var hit in Physics.OverlapSphere(Here+Yaw(heading)*Vector3.forward*2,3.7f,ObstacleMask))
                Debug.Log("ROUTE BLOCK "+hit.name+" parent "+hit.transform.parent+" "+hit.transform.position);
        }
        check(ride && peak>42 && progress.coastRuns==paid+1 && Here.y>22 && progress.coins==wallet+prize,
            $"continuous coastal drive {total:F0} m peak {peak*3.6f:F0} km/h control {index} gate {coast} at {Here}");
        yaw=205;pitch=17;cameraReady=false;
        yield return photo("CoastRoof");
        Dismount();if(garage[1]!=null)garage[1].root.gameObject.SetActive(false);
        coast=-1;
    }
}
